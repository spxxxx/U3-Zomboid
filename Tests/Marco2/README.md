# Testes isolados do Marco 2 — etapa 1

Execute na raiz do repositório, com Python 3, Mono (`mcs` e `mono`) instalados:

```text
python Tests/Marco2/run.py
```

O runner compila os componentes reais `SleekStorageItemList`, `SleekStorageItemRow` e o `ItemJar` original contra doubles estreitos em `Doubles.cs`. Não extrai métodos de `PlayerDashboardInventoryUI` e não liga a lista à tela.

As dependências do Unity e do Glazier são substituídas por esses doubles. A suíte cobre identidade por referência, ordem, altura, 24 linhas, add/remove/update/clear, habilitação e a apresentação de quantidade/qualidade. Não cobre arraste, soltura, troca, expositor, rede nem layout do painel.

Esta suíte **não é uma compilação do projeto no Unity** e **não é uma suíte EditMode/PlayMode**. Não comprova o funcionamento no jogo.
