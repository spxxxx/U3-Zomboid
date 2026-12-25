# Testes isolados do Marco 1

Execute na raiz do repositório, com Python 3, Mono (`mcs` e `mono`) instalados:

```text
python3 Tests/Marco1/run.py
```

O runner compila os componentes reais `SleekNearbyItemList`, `SleekNearbyItemRow`, o `ItemJar` original e métodos extraídos diretamente de `PlayerDashboardInventoryUI.cs`. Não mantém cópias paralelas dos métodos de produção. A saída compilada vai para uma pasta temporária, removida ao terminar.

As dependências do Unity, Glazier, armazenamento, física, seleção e rede são substituídas por doubles estreitos em `Doubles.cs`. A seleção usa o `onSelectedItem` original, mas `openSelection` é uma fronteira simulada. `checkAction`/`checkEquip` são fronteiras simuladas. Os testes não comprovam o comportamento real desses serviços, nem renderização, raycasts, rolagem, sons ou multiplayer.

Os 40 casos cobrem identidade por referência, ordem, altura, 24 linhas, remoção estável, clear repetido, enable/disable, callbacks, pedido de ícone sem override, quantidade/qualidade, primeiro arraste, centro em todas as rotações, restauração, tecla other, seleção, destinos originais, descarte, desaparecimento e fila FIFO. Os testes de 1349/1350 verificam apenas escolha de painel e extensão numérica do conteúdo, não visibilidade real.

Esta suíte **não é uma compilação do projeto no Unity** e **não é uma suíte EditMode/PlayMode**. Não mesclar a branch antes da compilação final e da validação manual no Unity 2022.3.62f3.
