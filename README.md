# FPS SpeedRun

Jogo de tiro em primeira pessoa desenvolvido em Unity, baseado na estrutura do FPS Microgame. Explore três fases, colete armas e elimine os inimigos para avançar até a conclusão.

## Fases

A campanha principal segue esta sequência:

1. **Cidade** (`Cidade`)
2. **SciFi** (`SciFi`)
3. **Lunar Landscape** (`LunarLandscape3D`)

Cada fase tem como objetivo eliminar todos os inimigos. As telas de vitória permitem reiniciar ou avançar para a próxima fase; a última fase leva à tela final.

## Recursos

- Movimento em primeira pessoa com pulo, corrida, agachamento e dash.
- Combate com mira, recarga e troca de armas.
- Armas base do FPS Microgame e variações com modelos personalizados, incluindo M4_8, Bennelli M4 e RGD-5.
- Coleta de armas e itens durante as fases.
- Inimigos com movimentação e combate, incluindo versões de ataque à distância, melee e chefe.
- Objetivos, HUD, indicador de vida e cronômetro.
- Trilha sonora associada às cenas.

## Controles

| Ação | Tecla ou botão |
|---|---|
| Mover | `W`, `A`, `S`, `D` |
| Olhar | Mouse |
| Atirar | Botão esquerdo do mouse |
| Mirar | Botão direito do mouse |
| Pular | `Espaço` |
| Correr | `Shift` esquerdo |
| Agachar | `C` |
| Dash | `Alt` esquerdo |
| Recarregar | `R` |
| Trocar de arma | `Q` / `E` ou roda do mouse |
| Selecionar arma | Teclas `1` a `9` |
| Menu | `P` ou `Tab` |

O projeto também possui ações mapeadas para controle compatível com o Input System do Unity.

## Como abrir o projeto

1. Instale o **Unity 6.3 LTS**, versão `6000.3.24f1`.
2. Clone ou baixe este repositório.
3. No Unity Hub, selecione **Add project from disk** e escolha a pasta do projeto.
4. Aguarde o Unity resolver e importar os pacotes.
5. Abra `Assets/FPS/Scenes/IntroMenu.unity` e pressione **Play**.

## Tecnologias

- Unity `6000.3.24f1`
- Universal Render Pipeline (URP)
- Unity Input System
- AI Navigation / NavMesh

## Cenas principais

- `IntroMenu`: menu inicial.
- `MenuDeFases`: seleção de fases.
- `Cidade`, `SciFi`, `LunarLandscape3D`: fases jogáveis.
- `WinScene`, `WinScene 1`, `WinSceneFinal`: telas de vitória.
- `LoseScene`: tela de derrota.

## Assets

O projeto reúne assets do FPS Microgame e pacotes adicionais de modelos, animações, cenários e efeitos visuais. Os assets de terceiros permanecem sujeitos aos termos de licença de seus respectivos pacotes.
