namespace Calculadora
{
    public class Calculator
    {
        // Metodo para somar dois numeros inteiros
        // metodo statico para poder ser chamado sem instanciar a classe,como um metodo private mas menos seguro
        public static int Sum(int primeiroNumero, int segundoNumero)
        {
            // Condição para verificar se algum dos numeros é negativo
            if (primeiroNumero < 0 | segundoNumero < 0)
            { 
                return -1;
            }
            // Retorna a soma dos dois numeros inteiros
            return primeiroNumero + segundoNumero;
        }
    }
}