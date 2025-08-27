namespace MeuProjeto
{
    public class Desenvolvedor : Funcionario, ITrabalhador
    {
        public Desenvolvedor(int matricula, string nome, double salarioBase)
        {
            Matricula = matricula;
            Nome = nome;
            SalarioBase = salarioBase;
        }

        public void Trabalhar()
        {
            Console.WriteLine("Desenvolvedor está programando");
        }
        public override double CalcularSalario() => SalarioBase;

        public override string Cargo() => "Desenvolvedor";


    }
}