# Wagenheimer.MsxAudio e MSXScope

🇺🇸 [Read in English](README.md) (o README completo, com a API, o formato e a extração em detalhes)

<img src="docs/media/icon.png" alt="MSXScope" width="112" align="right">

**Áudio de MSX para .NET, e um player de música de MSX para desktop.** Emulação dos dois chips do MSX (o **PSG
AY-3-8910** e o **SCC da Konami**), reprodução e gravação de VGM, um motor de streaming pronto para jogos com o
formato de biblioteca `.msxaudio`, um **mixer automático** que faz os chips antigos soarem modernos, **exportação
para WAV / MP3 / MIDI** e **extração da música direto da ROM do cartucho** (um MSX dentro do processo roda o
próprio driver de som do jogo).

O **MSXScope** é o player visual que vem junto: cada canal dos dois chips ao vivo, espectro, piano roll, um piano
tocável com os instrumentos da própria música, um assistente de três passos que extrai a trilha de uma ROM e
gravação em GIF/MP4. Abra um VGM ou um pacote `.msxaudio`, ou solte um cartucho na janela e deixe ele achar todas
as músicas.

**Por que eu fiz:** quando a computação foi para o PC, troquei a música do MSX da Konami pelo PC speaker, e até
hoje escuto essas trilhas. A história está no post
[MSXScope: a música da Konami, direto do cartucho](https://wagenheimer.com/pt/blog/msxscope-extract-music-from-msx-roms),
e todos os meus projetos MSX ficam em [msx.wagenheimer.com](https://msx.wagenheimer.com/pt/).

[![Build & test](https://github.com/wagenheimer/MsxAudio/actions/workflows/ci.yml/badge.svg)](https://github.com/wagenheimer/MsxAudio/actions/workflows/ci.yml)
[![Release](https://img.shields.io/github/v/release/wagenheimer/MsxAudio?label=MSXScope)](https://github.com/wagenheimer/MsxAudio/releases)
[![License](https://img.shields.io/github/license/wagenheimer/MsxAudio)](LICENSE)

<p align="center"><img src="docs/media/visualizer.gif" alt="O MSXScope tocando música extraída de um cartucho de King's Valley" width="900"></p>

<p align="center">
  <a href="https://github.com/wagenheimer/MsxAudio/releases/latest"><strong>Baixar o MSXScope</strong></a>
  &middot; <a href="https://msx.wagenheimer.com/MsxAudio/pt/">Site</a>
  &middot; Windows, Linux e macOS &middot; autocontido, não precisa instalar o .NET
</p>

## Baixar

O **MSXScope** sai para seis alvos, autocontido: Windows (x64, arm64) em `.zip`, Linux (x64, arm64) e macOS
(Intel, Apple Silicon) em `.tar.gz`, todos em [Releases](https://github.com/wagenheimer/MsxAudio/releases).

- **Windows (recomendado):** `MSXScope-win-Setup.exe` — instala por usuário (sem pedir administrador), cria o
  atalho no menu Iniciar e **se atualiza sozinho**: o player procura versões novas em segundo plano e a tecla
  **U** instala e reinicia (download delta, de poucas centenas de KB). Desinstalar em *Configurações › Aplicativos*.
- **winget:** `winget install Wagenheimer.MSXScope` (e depois `winget upgrade Wagenheimer.MSXScope`).
- **itch.io:** o mesmo instalador na [página do MSXScope](https://wagenheimer.itch.io/msxscope).
- **Portáteis** (`.zip`, `.tar.gz`) não se atualizam sozinhos: troque a pasta para atualizar. No macOS, o sistema
  pode pedir confirmação na primeira vez, porque o app não é assinado.
- Na primeira abertura, cinco músicas de demonstração são copiadas para `MSXMusic/MSXScope Demo` (três originais
  e dois arranjos de domínio público, em CC0 — veja [`samples/demo/LICENSE.txt`](samples/demo/LICENSE.txt)),
  então sempre há algo para tocar.
- Detalhes de instalação, atualização e desinstalação: [`docs/INSTALL.md`](docs/INSTALL.md); como uma versão é
  publicada: [`docs/PUBLISHING.md`](docs/PUBLISHING.md).

## Tirar a música de um cartucho

1. Abra o assistente de extração e escolha o cartucho (`.rom` ou `.zip`).
2. O MSXScope reconhece o jogo pelo SHA-1 e escolhe o perfil certo (King's Valley e todas as revisões de
   King's Valley II). Para outros jogos, a varredura automática procura a rotina de som ou grava a execução.
3. Aperte o botão: cada música vira um VGM dentro de um pacote `.msxaudio`, na pasta **Música/MSXMusic**, que os
   jogos e o player compartilham.

O extrator embutido não precisa do openMSX. Se você quiser o caminho de referência, o próprio player baixa o
openMSX para você. **Nenhuma ROM nem música extraída é distribuída:** você usa o seu cartucho.

**Jogos que guardam a própria cache** (o King's Valley 1 grava em `%LOCALAPPDATA%\KingsValley1`) não ficam
dentro de `MSXMusic`. Abra **FOLDERS** no painel da biblioteca (ou tecle **F6**) e adicione a pasta uma vez: ela
é varrida recursivamente em toda abertura, então novas extrações aparecem sozinhas (das gerações que o jogo
mantém, vale o pacote mais recente de cada jogo/versão).

## Usar a biblioteca

Os dois pacotes estão no NuGet:

```bash
dotnet add package Wagenheimer.MsxAudio            # o núcleo, em C# puro
dotnet add package Wagenheimer.MsxAudio.MonoGame  # a ponte opcional para MonoGame
```

Se preferir o código-fonte, use como submódulo Git, como fazem os dois King's Valley:

```bash
git submodule add https://github.com/wagenheimer/MsxAudio.git lib/MsxAudio
```

A API completa, o formato `.msxaudio`, os perfis de extração e a validação contra o openMSX estão no
[README em inglês](README.md#using-the-library).

## Compilar e testar

```bash
git clone https://github.com/wagenheimer/MsxAudio.git
cd MsxAudio
dotnet test MsxAudio.slnx      # 167 testes; 2 precisam de um cartucho local e são pulados sem ele
```

Quer ajudar? Leia o [CONTRIBUTING.md](CONTRIBUTING.md) (tem uma parte em português).

## Projetos relacionados

- [Remake do King's Valley II](https://github.com/wagenheimer/kings-valley-2): o jogo para o qual este motor foi feito.
- [Reconstrução do King's Valley I](https://github.com/wagenheimer/kings-valley-1): o original de 1985, refeito a partir do cartucho.
- [MsxGraphics](https://github.com/wagenheimer/MsxGraphics): a biblioteca irmã para o vídeo (TMS9918/V9938 e relatórios de extração).
- [Todos os projetos MSX](https://msx.wagenheimer.com/pt/): o hub com os sites dos projetos.

## Licença

MIT, e o player e a biblioteca são livres para usar, inclusive em jogos comerciais. Os jogos de MSX, sua arte e
sua música pertencem aos seus autores (a Konami, no caso do King's Valley e do Knightmare). O openMSX é GPL e
nunca vem embutido.
