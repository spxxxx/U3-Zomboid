# Marco 1 — lista visual de itens próximos

## Estado da entrega

Código preparado para revisão em branch separada, sem alteração de main. A aceitação final permanece pendente da compilação e validação no Unity 2022.3.62f3.

## Base e compilação inicial

- Base: `f16c3d3e50cbaf60e8c265bbaeda254e03ddbe4e`.
- O usuário confirmou esse hash para a cópia `D:\Test\U3-Zomboid` cujo log foi fornecido.
- `Editor-2.log`: Unity 2022.3.62f3, compilação de Assembly-CSharp com `ExitCode: 0` e `Tundra build success`; nenhum `error CS` ou `warning CS`.
- Problema preexistente: 3.141 ocorrências de `InternalDestroy called when gameObject is already null! Was it destroyed twice?`. Sua causa não foi determinada; não atribuir essas ocorrências ao Marco 1.
- O log não comprova build de executável nem teste multiplayer. Nenhuma credencial do log foi incluída na entrega.

## Arquivos de produção

- `Assets/Runtime/Assembly-CSharp/Unturned/Sleek/SleekNearbyItemList.cs` e `.meta`.
- `Assets/Runtime/Assembly-CSharp/Unturned/Sleek/SleekNearbyItemRow.cs` e `.meta`.
- `Assets/Runtime/Assembly-CSharp/Unturned/UI/Player/PlayerDashboardInventoryUI.cs`.

Apoio: `Tests/Marco1/run.py`, `Doubles.cs`, `Tests.cs`, `README.md` e este relatório. Os testes C# estão fora de Assets e não entram na compilação normal do Unity.

## Decisões

1. `AREA = 8`, `SLOTS = 2`: índice compatível `items[6]`, calculado no código pelas constantes originais.
2. A grade artificial `areaItems` permanece responsável por `page/x/y/rot`. Lista e linhas não reorganizam armazenamento.
3. Linhas de 40 px por referência de ItemJar, em ordem de chegada. Remoção estável e atualização da altura em add/remove/clear. A fila de chegadas passa a FIFO, inclusive entre lotes de 20.
4. Ícone redimensionado visualmente com proporção preservada, usando `SleekItemIcon.Refresh` sem override de textura. Nome e quantidade/qualidade seguem o critério original de SleekItem.
5. `items[]` preservado; a entrada AREA fica vazia e oculta para compatibilidade com os laços existentes. Não há fallback selecionável nesta entrega, nem opção de usuário.
6. `updateBoxAreas` seleciona lista ou grade por uma referência comum `ISleekElement`, preservando o restante do layout. As alterações de contagem recalculam a extensão dos painéis existentes mesmo sem crescimento da grade.
7. Entrada própria de arraste por referência válida; `dragSource = dragItem` é seguro porque ambos são SleekItem e os destinos consultam dragSource apenas como sentinela. O preview original continua com geometria de grade; pega central, rotação e restauração preservadas.
8. Seleção reutiliza `onSelectedItem` com as coordenadas internas. Tecla other e métodos originais de coleta, armazenamento e descarte preservados; as entradas da lista consomem o evento.
9. A tela, não a lista, possui uma superfície de clique de arraste atrás das linhas. Ela chama `onClickedDuringDrag`/`onRightClickedDuringDrag`, para manter o descarte em AREA também em IMGUI, sem criar rede ou transferência nos componentes novos.
10. Remoção cancela arraste e fecha menu contextual por referência antes de retirar o jar/linha. Uma varredura por quadro detecta destruição sem callback, mesmo sem chegadas pendentes, e invalida a referência ao interactable.
11. Callbacks de ItemManager continuam atribuídos com `=`, não `+=`. Nenhuma assinatura de ItemManager foi acrescentada. O limite original de 200 itens é checado antes de tentar expandir a grade artificial, evitando tentativas inúteis quando cheia; chegadas duplicadas não criam jars fantasmas.

## Verificações efetivamente executadas

- 40 testes C# isolados passaram, com Mono, compilando os componentes reais e métodos extraídos da tela contra doubles de dependências do jogo. A execução final não emitiu avisos do compilador.
- Sintaxe dos cinco arquivos C# da entrega verificada por parser C# (incluindo a tela completa).
- Revisão do diff: 20 métodos originais comparados byte a byte e mantidos intactos, incluindo open/close, startDrag/stopDrag, onGrabbedItem, onSelectedItem, onPlacedItem, onClickedDuringDrag, onRightClickedDuringDrag, updatePivot, refreshDraggedVisualPosition, updateDraggedItem, ações de contexto e eventos normais de inventário.
- Nenhuma alteração em SleekItem, SleekItems, Items, ItemJar, PlayerInventory, PlayerEquipment, ItemManager, servidor ou protocolo.
- Os testes com 24 linhas e 1349/1350 px verificam somente posições, altura, extensão numérica e escolha do painel com doubles. Não são testes visuais.

## Compilação posterior

**Não executada no Unity.** O ambiente de trabalho não possui o Unity nem suas referências de compilação. A compilação isolada do Mono não substitui a do projeto completo. É necessário importar a branch no Unity e enviar um novo log para comparar erros e avisos com a base.

## Aceite manual pendente

- Compilar em Unity 2022.3.62f3 e registrar hash e resultado. Comparar erros/avisos com a base; investigar separadamente o erro preexistente de destruição.
- Abrir/fechar/reabrir a tela, desconectar/reconectar e confirmar ausência de duplicação de linhas, callbacks e destruição dupla nova.
- Usar pelo menos 24 itens pequenos e alcançar a última linha pela rolagem original, em largura abaixo de 1350 e em 1350 ou acima; validar uGUI e IMGUI usados pelo projeto.
- Primeiro arraste da sessão vindo da lista, cancelar com botão direito, rotacionar nas quatro posições e verificar pega central e restauração do jar.
- Coletar para mãos, roupas, inventário e armazenamento; clicar com other à esquerda/direita; testar destinos ocupados e itens grandes/retangulares.
- Arrastar item próprio até AREA vazia e sobre linhas, verificando descarte e consumo de evento sem operação duplicada.
- Remover item próximo durante arraste, com menu contextual aberto e por limpeza de região; confirmar encerramento seguro e ausência de coleta de referência inválida.
- Verificar ícones, raridade, nomes longos, quantidade/qualidade, hitboxes e carregamento assíncrono de ícones ao remover/limpar.
- Confirmar comportamento original das demais grades, slots, fechamento ao andar, PlayerDashboardUI.active e INVENTORY_STOP.
- Validar multiplayer com dois jogadores disputando o mesmo drop. Nenhum teste multiplayer foi executado nesta entrega.

## Limitações e desvios

- A entrega não pode ser considerada aceita antes da compilação e dos testes reais no Unity. Não há comprovação de build de executável.
- A lista permanece sujeita à grade artificial e ao limite de 200 itens; não resolve encaixe de itens grandes, capacidade em kg ou novas mecânicas.
- Ordem inicial segue a ordem retornada pela busca original, não ordenação por distância ou nome; chegadas posteriores entram no fim.
- Redimensionamento da janela com a tela já aberta conserva o comportamento original; validar o breakpoint abrindo a tela em cada largura.
- Não foi introduzido fallback selecionável, pois era opcional; a grade oculta é apenas compatibilidade técnica.
- O comportamento visual de quantidade/qualidade não ganhou atualização por rede adicional, assim como a página AREA original. Validar mutações externas de drops no jogo.
- Cadáveres, móveis, múltiplos containers, hotbar e capacidade real em kg permanecem fora deste marco.
