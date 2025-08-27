namespace MeuProjeto
{
    public abstract class Funcionario
    {
        public int Matricula { get; set; }
        public string Nome { get; set; }
        protected double SalarioBase { get; set; }

        public abstract double CalcularSalario();
        public abstract string Cargo();
    }

}