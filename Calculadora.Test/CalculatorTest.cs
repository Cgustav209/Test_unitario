namespace Calculadora.Test
{
    public class CalculatorTest
    {
        // Teste unitario para o metodo Sum da classe Calculator
        // Usando o framework XUnit para criar o teste

        // [Fact] indica que é um metodo de teste
        [Fact(DisplayName = "Dados numero validos, quando ha soma, retorna sucesso")]

        //Metodo convencional GWT
        //G = Given (Dado/Entregue)
        //W = When (Quando/Ação)
        //T = Then (Então/Resultado Esperado)
        public void DadosNumerosValidos_QuandoSoma_Retorna()
        {
            // Arrange - Configura dos dados de entrada e resultado esperado
            int primeiroNumero = 5;
            int segundoNumero = 10;
            int resultadoEsperado = 15;

            // Act - Chama o metodo a ser testado
            int resultadoAtual = Calculator.Sum(primeiroNumero, segundoNumero);

            // Assert: Verificao se o resultado atual corresponde ao resultado esperado
            Assert.Equal(resultadoEsperado, resultadoAtual);
        }
    }
}
