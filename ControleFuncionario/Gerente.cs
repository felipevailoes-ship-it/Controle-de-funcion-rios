namespace MeuProjeto
{
    public class Gerente : Funcionario, ITrabalhador
    {
        public Gerente(int matricula, string nome, double salarioBase)
        {
            Matricula = matricula;
            Nome = nome;
            SalarioBase = salarioBase;
        }

        public void Trabalhar()
        {
            Console.WriteLine("O gerente está coordenando");
        }

        public override double CalcularSalario() => SalarioBase * 1.20;
        public override string Cargo() => "Gerente";

    }
}
