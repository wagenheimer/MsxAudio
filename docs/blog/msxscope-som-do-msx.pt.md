---
title: "O som do MSX: o chip SCC da Konami, os compositores e o player que virou base dos meus remakes"
date: "2026-12-14"
description: "AY-3-8910 e Konami SCC por dentro: como os chips fabricam aquele som, quem compôs os temas, por que King's Valley I e II me marcaram — e como o MSXScope virou a base dos meus remakes."
tags: "MSX, Konami SCC, AY-3-8910, Chiptune, King's Valley, .NET, MonoGame"
image: "https://raw.githubusercontent.com/wagenheimer/MsxAudio/main/docs/media/visualizer.gif"
views: 0
---

Quem cresceu com MSX reconhece o som antes de reconhecer a música: cinco vozes que respiram, fazem acordes, imitam metais e bateria. Esse som apareceu num cartucho da Konami em 1986, num chip chamado **SCC**, e é a razão de eu ter passado os últimos meses escrevendo um emulador, um player e três remakes. O player agora também tem **instalador com atualização automática**: você instala uma vez e as versões novas chegam sozinhas.

---

## O que o MSX tinha para tocar música

Todo MSX sai de fábrica com um **AY-3-8910** (na prática, o YM2149 da Yamaha). É o mesmo tipo de chip do ZX Spectrum, do Amstrad CPC e do Atari ST, e é simples:

| Recurso | O que faz |
| :--- | :--- |
| 3 canais de tom | Onda **quadrada**, só. Cada canal tem um divisor de frequência de 12 bits |
| 1 gerador de ruído | LFSR de 17 bits, 32 períodos. Serve para bumbo, caixa e sopro |
| 1 gerador de envelope | 8 formas, com período próprio, aplicável a qualquer canal |
| Volume | 4 bits por canal (16 níveis) ou controlado pelo envelope |
| Clock | 1.7897725 MHz (metade do clock de cor do VDP) |

A frequência de um canal é `f = clock / (16 × TP)`. Com 1.7897725 MHz, o divisor 254 dá A4 = 440 Hz.

Três quadradas e um chiado, sem memória para samples. Décadas antes do streaming, a solução era fingir: arpejo rapidíssimo no lugar de acorde, volume oscilando no lugar de vibrato, ruído filtrado no lugar de bateria.

```csharp
// "Acorde" em três quadradas: cada nota dura poucos milissegundos e o ouvido soma.
channelA.SetTonePeriod(PeriodFor(Note.A4));   // 440 Hz
channelB.SetTonePeriod(PeriodFor(Note.C5));   // 523 Hz
channelC.SetTonePeriod(PeriodFor(Note.E5));   // 659 Hz
```

Três vozes não dão para melodia, contracanto, baixo e acorde ao mesmo tempo. A Konami resolveu colocando mais um chip dentro do cartucho.

<div class="blog-callout info"><h4>Tabela de volume do AY</h4>
  <p>O YM2149 tem uma tabela de volume medida no chip real, com 16 níveis não lineares. É por isso que volume "8" não soa como metade de "15", e por isso emulador com tabela linear soa errado.</p></div>

---

## O SCC: um chip desenhado por um sound designer

O **K051649**, batizado de **SCC (Sound Creative Chip)**, foi concebido por **Kazuhiko "Piston" Uehara**, sound designer da Konami, e desenvolvido em parceria com a **Toshiba**. Ele não substitui o PSG: soma-se a ele. Um cartucho com SCC tem oito vozes, três quadradas do PSG e cinco do chip novo.

Em vez de onda quadrada, o SCC usa **tabela de onda**: cada canal lê 32 amostras de 8 bits de uma RAM dentro do chip e repete o ciclo. A frequência é a velocidade com que essa tabela é percorrida:

```
f = 3.579545 MHz / (32 × (período + 1))
```

Trocar as 32 amostras troca o timbre. É a diferença entre um oscilador e um sintetizador: dá para desenhar serra, pulso estreito, senoide, som metálico, e cada um dos cinco canais pode ter uma forma diferente ao mesmo tempo.

| | AY-3-8910 (PSG) | K051649 (SCC) |
| :--- | :--- | :--- |
| Canais | 3 + ruído | 5 |
| Forma de onda | Quadrada fixa | Wavetable de 32 amostras por canal |
| Volume | 4 bits + envelope | 4 bits por canal |
| Clock | 1.7897725 MHz | 3.579545 MHz |
| Ruído / envelope | Sim | **Não tem** |
| Extra | — | Registrador de teste com bit *deform*, que distorce o endereço da onda |
| Saída | Mono | Mono |

Sem ruído e sem envelope, percussão de SCC é sempre o PSG, ou arpejo rápido. E o chip não tem filtro, delay nem reverb: todo efeito das trilhas foi feito com **notas**.

O **SCC+ (K052539)** é a mesma parte sonora com um banco de memória no cartucho. Foi ele que permitiu jogos grandes como *Snatcher* e *Metal Gear 2* terem RAM e cinco vozes boas ao mesmo tempo.

![King's Valley I no espectro do MSXScope](https://raw.githubusercontent.com/wagenheimer/MsxAudio/main/docs/media/gif-kv1-spectrum.gif)

<div class="blog-callout info"><h4>Onde o chip mora</h4>
  <p>O PSG fica em duas portas de I/O (<code>0xA0</code>/<code>0xA1</code>). O SCC fica na <strong>memória do cartucho</strong>, tipicamente <code>0x9800</code>–<code>0x98FF</code>, com bancos no SCC+. Cada cartucho escolhe como expor o chip, e é por isso que extrair música exige rodar o jogo, não só ler registradores fixos.</p></div>

---

## Por que o SCC soa tão bem

Uma onda quadrada só tem harmônicos ímpares, e decai devagar: soa agressiva. Uma tabela de onda pode ter a proporção de harmônicos que você quiser, inclusive fundamental forte com harmônicos fracos, que é como instrumentos acústicos soam. O compositor desenha o espectro, não apenas a amplitude.

Com cinco vozes independentes dá para ter melodia, contracanto, baixo, acorde e arpejo simultâneos. No PSG, era escolher. E como a tabela pode ser reescrita a qualquer momento, dá para trocar a onda no meio da nota, varrer o volume, simular *vibrato* e *portamento*, e fazer arpejo de 50 Hz que o ouvido interpreta como acorde sustentado.

```csharp
// No SCC o timbre é dado: 32 bytes por canal. Aqui, uma serra suave.
for (int i = 0; i < 32; i++)
    scc.WriteWave(channel: 0, index: i, value: (sbyte)(2.0 * i / 31.0 - 1.0) * 120);
```

O eco é o truque mais interessante. Sem delay no hardware, os compositores da Konami repetiam a nota alguns ticks depois, num canal livre, com volume menor, e variavam o atraso para casar com o tempo da música. O eco de *Space Manbow* foi montado nota a nota.

---

## King's Valley: as duas trilhas que me fizeram escrever tudo isso

O MSXScope existe porque eu queria ouvir **a trilha do King's Valley II** sem depender de emulador aberto, com as cinco vozes do SCC no lugar e com a possibilidade de exportar. Depois de conseguir, quis a do primeiro também.

### King's Valley (1985)

O primeiro é MSX1 puro: PSG, três canais, sem SCC. A música é curta e funcional, do jeito que um jogo de 1985 era, mas os **jingles** ficaram na cabeça de uma geração: o som de pegar item, a porta que abre, a múmia que aparece, o fim de fase. São dois ou três segundos cada, e é impossível não reconhecer.

No meu remake, a regra foi tocar exatamente aqueles registradores. O jogo extrai a linha do tempo do PSG do cartucho do usuário e toca com o mesmo núcleo do player, sem sample e sem recriação. Quando a múmia aparece, sai o som original, porque é o som original.

### King's Valley II (1988)

O segundo é outra categoria. MSX2, cartucho com SCC, e uma trilha que usa as cinco vozes como se fosse uma banda: arpejos, flauta, baixo caminhante e um tema que não sai da cabeça. Para mim é o melhor exemplo do que o chip fazia de diferente, porque não é música "de chip": é música escrita para um chip que tinha timbre.

O detalhe que mais gosto é que o loop é curto. A faixa principal tem uns oito segundos de volta, e mesmo assim soa completa. Isso só funciona porque o SCC permite variação de timbre e volume dentro da repetição, então a segunda passada não soa igual à primeira.

![King's Valley II tocando no MSXScope](https://raw.githubusercontent.com/wagenheimer/MsxAudio/main/docs/media/gif-kv2-spectrum.gif)

![Biblioteca com packs do King's Valley](https://raw.githubusercontent.com/wagenheimer/MsxAudio/main/docs/media/tracks-packs.png)

### Por que os dois remakes

Refazer o primeiro em MSX1 e o segundo em MSX2 é uma forma de estudar os dois extremos do áudio do MSX: o PSG obrigando o compositor a escolher, e o SCC dando espaço para tudo. O player nasceu para inspecionar esse material; os remakes nasceram porque, depois de extrair tudo, a música pedia para ser jogada de novo.

<div class="blog-callout info"><h4>De onde vem o nome</h4>
  <p>O nome "King's Valley" vem da pirâmide do jogo, não de um lugar real. A Konami lançou o primeiro em 1985 e o segundo em 1988, e o segundo foi um dos últimos títulos MSX2 da empresa com SCC.</p></div>

---

## Quem escreveu essas músicas

O time era o **Konami Kukeiha Club**, o departamento de som da Konami, e os créditos dão a medida de quanta gente trabalhava num cartucho de MSX:

- **Nemesis 2 / Gradius 2** (1987): **Kinuyo Yamashita**, **Motoaki Furukawa** e **Masahiro Ikariko**. Yamashita é a mesma compositora de *Castlevania*.
- **Space Manbow** (1989): **Tsuyoshi Sekito** e **Yuji Takenouchi**. Sekito entrou na Konami em 1986, trabalhou em *Gradius 2* e teve composições recusadas ali; três anos depois assinou *Space Manbow* com Takenouchi.
- **Snatcher** (1988) e **SD Snatcher** (1990): **Masahiro Ikariko**. O cartucho trazia RAM extra e o SCC, e o jogo teve uma equipe de som maior que o normal. A versão MSX2 custava mais caro que a de PC-8801.
- **Metal Gear 2: Solid Snake** (1990): sete nomes nos créditos, **Masahiro Ikariko**, **Mutsuhiko Izumi**, **Yuko Kurahashi**, **Tomoya Tomita**, **Kazuhiko Uehara**, **Yuji Takenouchi** e **Tsuyoshi Sekito**.
- **King's Valley II**, **Salamander**, **Quarth**, **Parodius**, **Hai no Majutsushi**: arranjos do Kukeiha Club sobre temas de arcade, todos com SCC.

O SCC também saiu da Konami: a Compile usou o chip em *Aleste 2*, entre outros.

<div class="blog-callout info"><h4>Nemesis 2 não é Gradius</h4>
  <p>Apesar do nome, <em>Nemesis 2</em> (1987) é um jogo original feito para o MSX, não um porte do arcade. O Kukeiha Club compôs para o chip em vez de adaptar um tema que já existia.</p></div>

---

## Outros detalhes da época

- O SCC foi apresentado como "Sound Creative Chip" nos catálogos da Konami, e os cartuchos que o traziam estampavam o nome no rótulo. Era marketing, mas era verdade: o chip era o argumento de venda do cartucho.
- Antes do SCC existia o **MSX-Music** (YM2413, FM), opcional e caro, vendido como módulo. O SCC vinha dentro do cartucho e funcionava em qualquer MSX, sem instalar nada.
- O SCC não tem gerador de ruído. Toda percussão de uma trilha SCC vem do PSG ou de arpejo; em *Space Manbow*, isso obriga os dois chips a trabalharem juntos o tempo inteiro.
- A Konami lançou em 1992 o **SCC Memorial**, um CD com as trilhas do chip. As liner notes são hoje uma das melhores fontes sobre a época, inclusive para quem escreve emulador.
- O registrador 7 do PSG é o mixer: cada bit desliga um tom ou um canal de ruído. O chip liga com valor 0, ou seja, tom **e** ruído ligados nos três canais. O BIOS sempre escreve `0x38` antes de tocar. Nas minhas primeiras músicas de demonstração eu esqueci, e o resultado foi um assobio de banda larga por baixo de tudo. A correção está no commit `fix(scope): no more hiss in the demo songs`.
- A saída dos dois chips é mono, e a mixagem acontece dentro do cartucho. Todo estéreo em gravação de MSX foi inventado por quem gravou, inclusive por mim.

---

## Como o áudio do MSX funciona na prática

Um arquivo VGM, o formato que o MSXScope usa, é o log dessas escritas com marcas de tempo:

```
0xA0 0x00 0xFE      ; PSG: registrador 0 = 0xFE
0xA0 0x01 0x00      ; PSG: registrador 1 = 0x00  (período do canal A)
0xA0 0x08 0x0F      ; PSG: volume do canal A = máximo
0x61 0x82 0x03      ; espera 0x0382 amostras (20 ms)
```

Tocar música de MSX é emular os chips com precisão de ciclo e deixar as escritas acontecerem.

---

## Como o MSXScope foi feito

### Emulação validada contra o openMSX

O PSG usa o núcleo **emu2149**, o mesmo do VGMPlay, com a tabela de volume medida no chip. O SCC usa o núcleo do **MAME/libvgm** (k051649), com acumulador de fase de 16 bits e o reset de contador nas escritas de frequência. Os dois rodam de 4 a 8 vezes sobreamostrados e são decimados por um filtro FIR, que é o que evita o *aliasing* de emulador ruim. Comparando o espectro com gravações do openMSX, a correlação de forma espectral chega a **0,998**.

### Mixagem automática

O sinal cru é mono e seco. O MSXScope analisa as notas para descobrir o que cada canal está fazendo (melodia, baixo, arpejo, pad, percussão), dá nível e *pan* a cada papel, aplica *echo* no tempo da música e *reverb* curto, e passa tudo por compressor e limitador. O resultado toca em **-14 LUFS**, o padrão de streaming.

![Perfis de mixagem](https://raw.githubusercontent.com/wagenheimer/MsxAudio/main/docs/media/profiles.png)

São quatro perfis: `original` (como o chip soa), `stereo`, `remaster` e `auto`. O `auto` escolhe por música; o resto é fixo, para comparação justa entre gravações.

### Exportação

WAV, MP3 (LAME) e **MIDI**. O player detecta o tempo, converte frequências em notas e escreve um arquivo que abre no DAW. Uma trilha de 1986 vira material de trabalho.

![Wizard de exportação](https://raw.githubusercontent.com/wagenheimer/MsxAudio/main/docs/media/export-audio.png)

### Extração direto do cartucho

O caminho de referência é rodar o jogo no **openMSX** e capturar o que ele escreve nos chips. O embutido é mais interessante: um **MSX mínimo em C#** (Z80, VDP, PSG, mapper) executa o próprio driver de som do jogo e grava cada música. Sem amostragem e sem chute: são os registradores exatos do cartucho.

![Assistente de extração](https://raw.githubusercontent.com/wagenheimer/MsxAudio/main/docs/media/export-1-rom.png)

Cada extração vira um pacote **`.msxaudio`**: um ZIP com manifesto (jogo, versão, variante, SHA-1 do cartucho), os VGMs, os efeitos e os tempos de loop.

---

## O MSXScope por dentro

### Biblioteca compartilhada

A pasta `MSXMusic` (em `Música`, no perfil do usuário) é lida por todos os meus jogos e pelo player. Pacotes aparecem agrupados por jogo e variante, com contagem de músicas e efeitos. Dá para filtrar por ALL / MUSIC / SFX, dobrar e expandir packs, renomear faixas, apagar um efeito de um pacote (o arquivo é reescrito) e arrastar uma pasta para a janela.

Quem guarda música fora dali, como o King's Valley 1 no cache próprio do jogo em `%LOCALAPPDATA%\KingsValley1`, entra pelo botão FOLDERS (tecla **F6**): a pasta é varrida em toda abertura, e o player mantém só a geração mais recente de cada jogo, para a lista não multiplicar.

### Telas

Espectro para ver o que o chip está entregando em tempo real, piano roll para ver as notas de cada canal, e um piano tocável que usa os instrumentos da própria música. Clique e segure, e o som sai com o timbre daquele canal.

![Piano roll](https://raw.githubusercontent.com/wagenheimer/MsxAudio/main/docs/media/gif-kv1-roll.gif)

<p><strong>Vídeo:</strong> 69 segundos no player: King's Valley I e II, as demos, espectro, piano roll e piano. Também está no <a href="https://www.youtube.com/watch?v=zmDq3JBtpCM">YouTube</a>.</p>

<div class="video-responsive"><iframe src="https://www.youtube.com/embed/zmDq3JBtpCM" title="MSXScope - the MSX sound, Konami's SCC chip and a self-updating player" frameborder="0" allowfullscreen></iframe></div>

### Controle por canal

Faixas por canal com S (solo) e M (mute), atalhos `1` a `8` para os canais, `P` e `S` para desligar PSG ou SCC inteiro. É assim que se descobre, por exemplo, que aquela "guitarra" do King's Valley II é o canal 5 do SCC com uma tabela de 32 bytes.

![Boogie no piano do MSXScope](https://raw.githubusercontent.com/wagenheimer/MsxAudio/main/docs/media/gif-boogie-piano.gif)

### Reprodução

Loop, próximo, parar, **A-B loop** para estudar um trecho, salto clicando no mapa da música, próxima faixa automática e volume. O player lembra perfil, view, volume e tamanho de janela entre execuções.

### Gravação

GIF direto pelo encoder embutido (sem dependência externa) ou MP4 com áudio, usando o `ffmpeg` do sistema.

```bash
# gravar 30 s de MP4 com o áudio da música
MSXScope "tema.vgm" --record tema.mp4 --seconds 30

# só o áudio, sem abrir janela
MSXScope "tema.vgm" --audio-only tema.wav --profile remaster
```

### Instalador com atualização automática

No Windows, o MSXScope agora sai com instalador de verdade: `MSXScope-win-Setup.exe`, por usuário, sem prompt de administrador, com atalho no menu Iniciar e entrada em Configurações › Aplicativos. Ele não é um zip renomeado: usa Velopack e baixa **só a diferença** entre a versão instalada e a nova. A atualização de 1.4.0 para 1.4.1, por exemplo, veio em **120 KB** em vez dos 50 MB do pacote inteiro, em segundo plano, enquanto a música continua tocando. A tecla **U** instala e reinicia.

Três canais, mesma base de código:

| Canal | Arquivo | Atualização |
| :--- | :--- | :--- |
| Windows | `MSXScope-win-Setup.exe` (~50 MB, autocontido) | automática, delta |
| Linux | `MSXScope.AppImage` (~43 MB) | automática, delta |
| macOS | `.tar.gz` portátil | manual (binário ainda não assinado) |

Também está no winget (`winget install Wagenheimer.MSXScope`, depois `winget upgrade`) e no itch.io. Quem já tinha a versão antiga não precisa baixar nada de novo: o próprio player avisa e instala.

<div class="blog-callout success"><h4>Sem .NET instalado</h4>
  <p>O instalador leva o runtime junto. São ~50 MB, roda em Windows x64, e a partir da 1.4.1 também existe build para Linux (AppImage) e macOS (Intel e Apple silicon).</p></div>

<div class="blog-callout success"><h4>Cinco músicas para começar</h4>
  <p>Na primeira abertura o player instala em <code>MSXMusic/MSXScope Demo</code> três originais escritas para o PSG e o SCC e dois arranjos de domínio público (<em>Ode to Joy</em> e <em>Greensleeves</em>), tudo em CC0. Você não precisa de cartucho para ouvir o primeiro som.</p></div>

---

## A tecnologia virou base dos meus remakes

![Extraindo a trilha de um cartucho](https://raw.githubusercontent.com/wagenheimer/MsxAudio/main/docs/media/export-3-running.png)

| Projeto | Como usa o MsxAudio |
| :--- | :--- |
| **King's Valley I — Remake** | Referencia a biblioteca como submódulo fixado; extrai a linha do tempo do PSG do cartucho do usuário e toca com o mesmo núcleo do player |
| **King's Valley II — Remake (open source)** | Usa `MsxAudioEngine`/`MsxAudioPlayer` para música e efeitos, com buffers de 32 ms |
| **Antarctic Adventure — Remake** | Uma máquina MSX1 headless captura as escritas do PSG; o mesmo renderizador do player produz o áudio e publica o pacote na biblioteca compartilhada |
| **Penguin Adventure — Remake** | Mesma família, mesmo pipeline de áudio nativo |

Em todos, o áudio é o do cartucho, não uma recriação. O que muda é a apresentação. E como o player e os jogos compartilham a mesma pasta, o que o jogo extrai aparece no player, e vice-versa.

<div class="blog-callout info"><h4>Licenciamento</h4>
  <p>Nada de ROM ou música extraída é distribuído. Você usa o seu cartucho; o software só lê.</p></div>

---

## Onde ouvir

- **Windows:** instalador com atualização automática (`winget install Wagenheimer.MSXScope`)
- **Linux:** AppImage que se atualiza sozinho
- **macOS:** portátil, ainda sem assinatura de código
- **itch.io:** [wagenheimer.itch.io/msxscope](https://wagenheimer.itch.io/msxscope)
- **Código:** [github.com/wagenheimer/MsxAudio](https://github.com/wagenheimer/MsxAudio) (MIT)

Se você tem um MSX antigo aí, o cartucho ainda toca essa música. Agora também dá para ouvi-la em WAV, em MIDI, no piano roll, e nos remakes.
