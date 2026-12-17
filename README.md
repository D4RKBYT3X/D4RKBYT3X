<div align="center">

# XENON

**Launcher experimental para GTA VI em PCs com Intel Xeon**

XENON 0.7.7 · VODKA 0.7.6 · Windows x64 · Interface em português · Desenvolvido por **D4RKBYT3X**

[Baixar XENON](https://github.com/D4RKBYT3X/D4RKBYT3X/releases/tag/v0.7.7) · [Instalação](#instalação) · [Primeiro teste](#primeiro-teste) · [Histórico](CHANGELOG.md) · [Notas da versão](RELEASES.md)

</div>

---

O XENON reúne em uma interface as opções de vídeo, os controles e as métricas do VODKA. O projeto nasceu para investigar quedas de desempenho em processadores Intel Xeon E5 v3 e v4, especialmente ao dirigir em áreas movimentadas. A ideia é facilitar testes comparáveis e preservar uma configuração que já funciona.

> **Compatibilidade.** Este projeto independente usa o VODKA como motor externo. O jogo, os arquivos da Rockstar Games, os saves, os shaders do motor e as bibliotecas de terceiros não fazem parte da distribuição. Use apenas arquivos que você tenha autorização para utilizar.

## O que o launcher oferece

| Área | Recursos |
| --- | --- |
| Início | Seleção de perfil e meta de quadros, início do jogo e solicitação de saída com confirmação |
| Desempenho | FPS e tempo por quadro informados pelo motor, além da duração da sessão |
| Vídeo | Resolução, perfil nativo e perfis DLSS em hardware compatível |
| Controles | Referência de atalhos e acesso ao arquivo de mapeamento |
| Armazenamento | Seleção da pasta de cache e separação dos dados da instalação |
| Atualizações | Consulta automática ao GitHub ao abrir, verificação de assinatura e restauração da versão anterior |

## Requisitos e limites

| Componente | Referência |
| --- | --- |
| Sistema | Windows 10 ou 11 x64 e .NET Framework 4.8 para o launcher |
| CPU | x86-64-v3 com AVX2. Confirme o modelo específico do Xeon |
| GPU | Direct3D 12 com Shader Model 6.6, barreiras aprimoradas, Resource Binding Tier 3 e ondas de 32 pistas |
| Motor | VODKA 0.7.6, perfil Series S, com Direct3D 12 Agility SDK 1.620.2 |
| Recursos opcionais | DLSS requer GPU compatível e biblioteca própria. A geração de quadros exige suporte adicional |
| Armazenamento | Pasta local com permissão de escrita e espaço livre para cache e backups |

A máquina de referência usou Xeon E5-2680 v4, GeForce RTX 5060 e 32 GB de RAM. Essa configuração é um exemplo de teste. Ainda não há mínimo de RAM validado pelo XENON nem resultados suficientes para generalizar o desempenho para os Xeon v3. Consulte os [requisitos do VODKA](https://github.com/skuza-oss/vodka/blob/v0.7.6/README.md#requirements).

## Instalação

1. Faça uma cópia de segurança dos seus saves e use uma pasta de teste separada.
2. Prepare o [VODKA 0.7.6](https://github.com/skuza-oss/vodka/releases/tag/v0.7.6) seguindo as instruções do projeto original. Verifique a instalação do motor antes de adicionar o launcher.
3. Baixe o pacote do XENON na seção **Releases** deste repositório ou [compile o código](#compilação). Compare o SHA-256 do ZIP com o arquivo de verificação da mesma versão usando `Get-FileHash`.
4. Coloque `Xenon.exe` ao lado de `vodka.exe`. Mantenha `shader-replace` e `D3D12/D3D12Core.dll` na pasta do motor. Para usar DLSS, o launcher procura `DLSS-Teste/nvngx_dlss.dll`. Sem essa biblioteca, escolha **Nativo**.
5. Abra `Xenon.exe` e use **Configurações → Executável do jogo → Alterar** para selecionar a instalação compatível. Confira o caminho do cache e clique em **Jogar**.

Os arquivos `Xenon.xml`, `bindings.ini`, `Xenon.log`, `Dados` e `Cache` pertencem à instalação local. Não os envie em relatórios públicos. Se o launcher apresentar traços no lugar das métricas, aguarde uma amostra válida do motor.

## Atualizações do launcher

O **XENON 0.7.7** consulta o canal oficial `D4RKBYT3X/D4RKBYT3X` ao abrir, se o motor estiver fechado. Em **Configurações → Verificar atualizações**, você pode consultar manualmente, desativar a consulta automática ou restaurar o launcher anterior após uma atualização. A consulta acessa o GitHub sem enviar saves, logs ou informações de hardware. É possível jogar offline.

- **Primeira instalação** — Baixe [xenon.zip](https://github.com/D4RKBYT3X/D4RKBYT3X/releases/latest/download/xenon.zip) e extraia `Xenon.exe` ao lado do motor. Confira o hash na mesma release.
- **Quem instalou a primeira versão pública** — Feche o jogo. Em **Configurações → Verificar atualizações**, informe `D4RKBYT3X/D4RKBYT3X` uma vez e clique em **Verificar atualizações → Atualizar agora**. Se o Windows não conseguir conectar, use a instalação manual com o launcher fechado.
- **Próximas versões** — A janela mostra as novidades e o tamanho. Escolha **Atualizar agora** ou **Mais tarde**. A instalação verifica a assinatura RSA do manifesto e o SHA-256 do ZIP, guarda o executável anterior em `Atualizacoes` e reinicia o XENON.

O canal distribui apenas o launcher público. O VODKA, as bibliotecas gráficas, os controles, os saves e o cache permanecem separados. A versão experimental de desenvolvimento com motor integrado ao pacote usa outro formato e deve ficar separada.

## Monitoramento e memória

A tela inicial consulta os sensores da primeira GPU NVIDIA a cada três segundos enquanto está visível. A VRAM da placa inclui outros programas. O F9 do motor mede o uso do jogo. Sem NVML compatível, o launcher continua funcionando sem esses sensores.

O P99 mostra o tempo abaixo do qual ficaram 99% dos quadros no intervalo recente informado pelo motor. Valores altos podem indicar picos mesmo quando a média está próxima de 30 FPS. O indicador aparece quando há uma amostra recente.

Em **Configurações → Orçamento de VRAM**, comece em Automático. Os valores de 6,2 e 6,5 GiB passam 6342 e 6656 MiB ao VODKA na próxima partida. O motor considera também o orçamento do Windows e reserva uma margem. Não há garantia de FPS ou limite rígido de uso. Compare sempre a mesma rota.

## Primeiro teste

Comece em **1920 × 1080**, com **30 FPS** e **Equilibrado** se houver DLSS. Essa meta equivale a cerca de 33,3 ms por quadro. Um limite configurado não garante a taxa medida. Para comparar o desempenho real, deixe a geração de quadros desligada.

Depois do aquecimento do cache, percorra a mesma rota por um minuto, observe o tempo por quadro e o 1% low e repita alterando uma única opção. Inclua um trecho com tráfego. Uma cena parada pode esconder quedas que aparecem em movimento.

| Tecla | Durante a partida |
| --- | --- |
| F6 | Travar ou liberar o cursor |
| F8 | Alternar a centralização da câmera do veículo |
| F9 | Consultar desempenho e memória |
| F10 | Abrir configurações e controles do VODKA |

## Compilação

No Windows, com o compilador do .NET Framework e as bibliotecas WPF instalados, abra o PowerShell na raiz do código e execute:

```powershell
.\build.ps1
```

O resultado é `dist/Xenon.exe`. O código da interface e a arte vetorial estão em `src/Launcher.cs`. O verificador de atualizações fica em `src/Updates.cs`. O build não exige o jogo nem baixa dependências.

## Créditos e licença

**XENON** é desenvolvido por **D4RKBYT3X**. O código-fonte do [VODKA](https://github.com/skuza-oss/vodka) serviu de referência técnica para a implementação voltada à plataforma Intel Xeon. O launcher inicia o motor em um processo separado e configura suas opções.

Todos os créditos pelo VODKA pertencem ao desenvolvedor original **skuza** e aos respectivos colaboradores. Agradecemos pela publicação do código-fonte e pelo trabalho que tornou estes testes possíveis.

O código próprio do XENON é distribuído por D4RKBYT3X sob a [GNU GPL versão 3 ou posterior](LICENSE), sem garantia. O código correspondente à versão e o script de compilação estão na [tag da versão](https://github.com/D4RKBYT3X/D4RKBYT3X/tree/v0.7.7).

O VODKA declara [GPL-3.0-or-later](https://github.com/skuza-oss/vodka/blob/v0.7.6/README.md#license-and-credits). Consulte também a [licença original](https://github.com/skuza-oss/vodka/blob/v0.7.6/LICENSE). Cada dependência conserva suas condições próprias.

Projeto independente, sem vínculo oficial com Rockstar Games, Take-Two, Intel ou NVIDIA. As marcas pertencem aos respectivos titulares.
