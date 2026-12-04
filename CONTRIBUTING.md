# Contributing to MsxAudio and MSXScope

🇧🇷 [Em português, logo abaixo](#em-português)

Thank you for wanting to help. This is a hobby project made out of love for the MSX, so every bug report,
measurement and pull request matters.

## The golden rule: no ROMs, no extracted data

**Never attach, upload, link or commit a cartridge ROM, a disk image, or anything extracted from one**
(graphics, tiles, room dumps, music, effects, `.msxaudio` packages, screenshots of raw dumps). That
includes issues, pull requests, Discussions and test fixtures. When a ROM matters, give its **SHA-1 and
size** instead; that identifies it exactly. Tests must build their data from synthetic bytes.

## Before you open an issue

- Search the existing issues first.
- For a bug, say what you did, what you expected and what happened, and include your OS and the version
  (release tag or commit).
- If extraction is involved, attach the generated `Report/index.html` details (as text) and the ROM's SHA-1,
  never the ROM.
- Memories, questions and "what about this other game?" belong in the
  [Discussions](https://github.com/wagenheimer/kings-valley-2/discussions), the shared corner for all the MSX projects.

## Build and test

```bash
git clone --recursive https://github.com/wagenheimer/MsxAudio.git
cd MsxAudio
dotnet test MsxAudio.slnx
```

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). Pull requests must keep the build
warning-free and the tests green on Windows, Linux and macOS (CI checks all three).

## Pull requests

- One topic per pull request, with a clear description of *why*.
- Commit messages follow [Conventional Commits](https://www.conventionalcommits.org/) (`fix:`, `feat:`, `docs:`...).
- Behavior that comes from the original hardware or cartridge needs **evidence**: the routine, the register,
  the measurement. "It looks right" is not enough; a wrong pixel that looks right is the worst kind of bug.
- New code comes with tests. Public pages and READMEs are kept in English and Brazilian Portuguese.
- By contributing you agree that your work is released under the project's [MIT license](LICENSE).

---

## Em português

Obrigado por querer ajudar! Este é um projeto de hobby, feito por amor ao MSX, e cada relato de bug, medição
ou pull request conta.

**A regra de ouro:** nunca anexe, envie, linke ou commite uma ROM, uma imagem de disco ou qualquer coisa extraída
dela (gráficos, salas, músicas, efeitos, pacotes `.msxaudio`). Isso vale para issues, pull requests,
Discussions e dados de teste. Quando a ROM importar, informe o **SHA-1 e o tamanho**. Os testes montam os dados
com bytes sintéticos.

- **Issues:** procure antes nas existentes; descreva o que fez, o que esperava e o que aconteceu, com sistema
  operacional e versão. Em extrações, mande o SHA-1 e o texto do `Report/index.html`, nunca a ROM.
- **Conversas e memórias** ficam nas [Discussions](https://github.com/wagenheimer/kings-valley-2/discussions),
  o cantinho compartilhado de todos os projetos MSX.
- **Build e testes:** `git clone --recursive`, depois `dotnet test MsxAudio.slnx` com o .NET 10 SDK. O CI roda em Windows,
  Linux e macOS e precisa ficar verde.
- **Pull requests:** um assunto por PR, mensagens no padrão Conventional Commits, evidência para todo
  comportamento que vem do hardware ou do cartucho, testes para código novo e páginas públicas em inglês e em
  português. Ao contribuir, você concorda com a [licença MIT](LICENSE) do projeto.
