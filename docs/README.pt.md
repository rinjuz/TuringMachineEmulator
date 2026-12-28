[English](../README.md) · [Русский](README.ru.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Español](README.es.md) · **Português** · [简体中文](README.zh.md) · [日本語](README.ja.md)

# Simulador de máquina de Turing

Aplicativo para Windows desenvolvido com C#, WinUI 3 e .NET 10. Acompanhe a cabeça de leitura e escrita em uma fita que cresce nos dois sentidos. Observe a transição ativa e volte um passo para entender o que mudou.

![Somar um · Escuro](screenshots/pt-increment.png)

## Primeiro programa

1. Execute `TuringMachineEmulator.exe` na pasta de publicação ou compile o projeto seguindo as instruções abaixo.
2. Escolha **Exemplos** → **Somar um**. A fita abre no passo 0 e no estado q0. Clique em **Reiniciar** para ver a entrada original `1011`.
3. Clique em **Passo** ou **Iniciar**. A cabeça encontra a extremidade direita e propaga o transporte para a esquerda. O resultado `1100` equivale a 12. **Voltar** restaura a fita, a posição da cabeça e o estado anterior.

Ajuste a velocidade de 0,5 a 32 transições por segundo. Clique em **+** para abrir uma máquina independente com fita, regras, velocidade e histórico próprios. As outras abas continuam em segundo plano.

## Exemplos

Cada exemplo combina uma fita em UTF-8 com um programa de transições editável.

| Exemplo | Entrada | Resultado | Arquivos |
| --- | --- | --- | --- |
| Somar um | `1011` | `1100` | [Fita](../Examples/01-Increment.txt) · [Regras](../Examples/01-Increment.tm) |
| Inverter bits | `01101` | `10010` | [Fita](../Examples/02-Invert.txt) · [Regras](../Examples/02-Invert.tm) |
| Soma unária | `111+11` | `11111` | [Fita](../Examples/03-Unary.txt) · [Regras](../Examples/03-Unary.tm) |
| Bit adicional | `111` | `1000` | [Fita](../Examples/04-Overflow.txt) · [Regras](../Examples/04-Overflow.tm) |
| Contador binário | `00000000` | `11111111` | [Fita](../Examples/05-Counter.txt) · [Regras](../Examples/05-Counter.tm) |

Adicione arquivos .txt e .tm de mesmo nome em Examples e reinicie o aplicativo. Use um arquivo [.titles](../Examples/01-Increment.titles) de mesmo nome para definir um título por linha (pt=Meu exemplo). Clique em **?** ao lado da engrenagem para abrir a ajuda em outra janela.

A tabela omite as células vazias nas extremidades. O contador percorre os 256 valores de um byte e para em `FF` sem voltar a zero. Leia cada valor em `add0` e o último em `HALT`. Um incremento pode exigir várias transições.

![Contador binário · FF · Claro](screenshots/pt-counter.png)

## Programe sua máquina

Crie dois arquivos com o mesmo nome base na mesma pasta. Use **Abrir fita…** para selecionar o arquivo `.txt`. Se o arquivo `.tm` correspondente não existir, a aba mantém o programa atual.

### Arquivo da fita

Salve as três células `101` em `flip.txt`.

```text
1
0
1
```

Cada linha contém um símbolo Unicode. Uma linha vazia ou `_` representa uma célula vazia. Espaços em branco e `#` são reservados. A cabeça começa na célula 0 e a fita cresce nos dois sentidos.

### Arquivo de transições

Salve este programa em `flip.tm`. Ele transforma `101` em `010`.

```text
q0 0 1 R q0    # Trocar zero por um
q0 1 0 R q0    # Trocar um por zero
q0 _ _ S HALT  # Parar na primeira célula vazia
```

Os cinco campos separados por espaços indicam o estado atual, o símbolo lido, o símbolo a escrever, o movimento e o próximo estado. Comentários opcionais começam com `#`. A máquina começa em `q0` e termina em `HALT`. Escrever `_` apaga a célula. `L` move a cabeça para a esquerda, `R` para a direita e `S` a mantém no lugar.

Cada par de estado e símbolo aceita uma única regra. Se ela faltar, a máquina para e mostra o motivo. Use **Abrir .tm** para carregar um programa ou **Editar** para alterar as regras. Aplicar alterações reinicia a fita e limpa o histórico.

## Salvar o resultado

Os exemplos originais ficam intactos. No modo **Na memória**, use **Salvar como…** antes de fechar a aba. No modo **Em arquivo**, a cópia é atualizada a cada passo, retrocesso ou reinício. O caminho aparece na aba.

**Salvar como…** exporta somente a fita a partir da célula registrada mais à esquerda. O programa, a posição da cabeça e o histórico ficam fora do arquivo.

## Configurações

Clique na engrenagem ao lado do título e escolha **Idioma**. Por padrão, **Idioma do Windows** acompanha o Windows e usa inglês se o idioma não estiver disponível. A escolha é salva e aplicada a todas as abas sem reiniciar as máquinas. As oito traduções ficam em [Locales](../Locales).

Em **Tema**, escolha **Tema do Windows**, **Claro** ou **Escuro**. O modo automático acompanha as mudanças do Windows. A escolha manual é mantida ao reabrir o aplicativo.

## Compilar e executar

No Windows, instale um SDK compatível com .NET 10, o SDK do Windows para 10.0.26100.0 e as ferramentas do WinUI. Abra [TuringMachineEmulator.slnx](../TuringMachineEmulator.slnx) no Visual Studio, selecione **x64** e execute o projeto.

Para publicar uma versão x64 autônoma, execute estes comandos do PowerShell na pasta do projeto.

```powershell
dotnet publish .\TuringMachineEmulator.csproj -c Release -p:Platform=x64 -p:PublishProfile=FolderProfile --self-contained true -o .\Publish
.\Publish\TuringMachineEmulator.exe
```

Distribua a pasta `Publish` inteira com bibliotecas, recursos e exemplos.

### Executar os testes

```powershell
dotnet run --project .\Checks\Checks.csproj
```

Os testes verificam os exemplos, a operação de desfazer, a exportação, as máquinas independentes, as regras inválidas, a escolha de idioma e os comentários traduzidos.
