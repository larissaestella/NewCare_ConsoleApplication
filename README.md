# **New Care – Sistema de Registro de Atividades de Saúde**

Aplicação **console em C#** para registrar, consultar e analisar atividades relacionadas ao bem-estar diário, como exercícios físicos, hidratação e horas de sono.

---

## **Integrantes**

* **Gilson Dias Ramos Junior - RM552345**
* **Gustavo Bezerra Assumção - RM553076**
* **Jeferson Gabriel de Mendonça - RM553149**
* **Larissa Estella Gonçalves dos Santos - RM552695**

Vídeo explicativo: https://youtu.be/nH5HMVazWIs

---

## **Funcionalidades Principais**

### Adicionar Registro

O usuário escolhe:

* Exercícios físicos (minutos)
* Hidratação (litros ingeridos)
* Horas de sono (horas dormidas)

Em seguida, informa:

* Data da atividade realizada
* Valor correspondente

### Listar Registros

Exibe todos os registros cadastrados no formato:

```
1. Exercícios Físicos | Data: 27/11/2025 | Quantidade: 50 minutos
2. Hidratação         | Data: 28/11/2025 | Quantidade: 2 litros
3. Horas de Sono      | Data: 26/11/2025 | Quantidade: 5 horas
```

### Exibir Estatísticas

Mostra:

* Total de registros
* Soma dos valores
* Média geral
* Estatísticas por tipo de atividade

### Sair

Finaliza o programa.

---

## **Estrutura do Código**

* **Main()**
  Controla o menu e as opções do usuário.

* **Métodos**									
  Cada operação possui seu próprio método:

  * `AdicionarRegistro()`
  * `ListarRegistros()`
  * `ExibirEstatisticas()`

  Além disso, funções auxiliares garantem a validação correta das entradas:

  * `LerInteiro()`
  * `LerDoublePositivo()`
  * `LerData()`
  * `Pausar()`

* **Armazenamento interno com arrays**
  
  Os registros são mantidos em arrays paralelos:

  * `string[] tipos`
  * `DateTime[] datas`
  * `double[] valores`
	
  Um contador controla a quantidade de registros utilizados dentro dos arrays.

---
