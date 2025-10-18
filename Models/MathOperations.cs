namespace CalculadoraApp.Models
{
    public static class MathOperations
    {
        public static double Suma(double a, double b) => a + b;
        public static double Resta(double a, double b) => a - b;
        public static double Multiplicacion(double a, double b) => a * b;
        public static double Division(double a, double b)
        {
            if (b == 0)
                throw new DivideByZeroException("División por cero.");
            return a / b;
        }
    }
}
