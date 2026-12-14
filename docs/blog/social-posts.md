# Posts para redes sociais — MSXScope

Use only after the blog post is live at https://wagenheimer.com/blog/the-msx-sound-konami-scc-chip-and-the-msxscope

## X / Twitter (single post, 279 chars)

O som do MSX por dentro: o chip SCC da Konami, quem compôs (Kinuyo Yamashita, Tsuyoshi Sekito), por que King's Valley II soa como banda — e o MSXScope, agora com instalador e atualização automática.

https://wagenheimer.com/blog/the-msx-sound-konami-scc-chip-and-the-msxscope

## X / Twitter (thread, se preferir 3 posts)

1/3
O som do MSX não é nostalgia: é engenharia. Três quadradas do AY-3-8910 + cinco vozes wavetable do Konami SCC. Novo post técnico sobre como esses dois chips fabricam aquele som:
https://wagenheimer.com/blog/the-msx-sound-konami-scc-chip-and-the-msxscope

2/3
O SCC foi concebido por Kazuhiko "Piston" Uehara e feito com a Toshiba. 32 amostras por canal, sem ruído e sem envelope — o eco de Space Manbow foi montado nota a nota. Créditos: Kinuyo Yamashita, Tsuyoshi Sekito, Yuji Takenouchi, Masahiro Ikariko.

3/3
E o player: emulação validada contra o openMSX (correlação 0.998), extração direto do cartucho, export WAV/MP3/MIDI — agora com instalador que se atualiza sozinho (120 KB de delta) e winget.
https://github.com/wagenheimer/MsxAudio

## LinkedIn

Publiquei um texto técnico sobre o áudio do MSX — o que existe dentro do micro, o que a Konami colocou no cartucho e por que aquilo soa tão bem até hoje.

O MSX sai de fábrica com um AY-3-8910: três canais de onda quadrada, um gerador de ruído e um envelope. Em 1986 a Konami passou a incluir nos cartuchos um chip próprio, o SCC (K051649), com cinco canais de tabela de onda — 32 amostras de 8 bits por canal, reescritas em tempo real. O resultado são oito vozes simultâneas e a possibilidade de desenhar o timbre, não apenas a amplitude.

O post cobre:

• como os dois chips funcionam registrador por registrador (e por que o registrador 7 do PSG, o mixer, é o detalhe que quase todo emulador esquece);
• os truques de composição: arpejo de 50 Hz, volume como vibrato e o eco montado nota a nota;
• quem assinou as trilhas: Kinuyo Yamashita (Nemesis 2, também Castlevania), Tsuyoshi Sekito e Yuji Takenouchi (Space Manbow), Masahiro Ikariko (Snatcher, Metal Gear 2);
• King's Valley I (1985, PSG) e II (1988, SCC), as duas trilhas que me fizeram escrever o projeto;
• como o MSXScope foi feito: emulação validada contra o openMSX com correlação espectral de 0,998, extração executando o próprio driver de som do cartucho, mixagem automática em -14 LUFS e export para WAV, MP3 e MIDI.

O player agora tem instalador com atualização automática (delta de ~120 KB por versão, winget e AppImage no Linux) e é a base de áudio dos meus remakes de King's Valley I, King's Valley II, Antarctic Adventure e Penguin Adventure.

Texto completo: https://wagenheimer.com/blog/the-msx-sound-konami-scc-chip-and-the-msxscope
Código (MIT): https://github.com/wagenheimer/MsxAudio

#MSX #RetroComputing #GameAudio #Chiptune #dotnet #MonoGame
