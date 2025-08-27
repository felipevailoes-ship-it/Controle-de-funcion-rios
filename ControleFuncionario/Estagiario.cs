namespace MeuProjeto
{
    public class Estagiario : Funcionario, ITrabalhador
    {
        public int HorasTrabalhadas { get; set; }
        private const int HORAS_BASE = 160;

        public Estagiario(int matricula, string nome, double salarioBase, int horasTrabalhadas)
        {
            Matricula = matricula;
            Nome = nome;
            SalarioBase = salarioBase;
            HorasTrabalhadas = horasTrabalhadas;
        }

        public void Trabalhar()
        {
            Console.WriteLine("O estagiário está rodando um delete database");
        }

        public override double CalcularSalario()
        {
            if (HorasTrabalhadas <= 0) return 0;
            if (HorasTrabalhadas >= HORAS_BASE) return SalarioBase;

            double proporcao = (double)HorasTrabalhadas / HORAS_BASE;
            return SalarioBase * proporcao;
        }

        public override string Cargo() => "Estagiário";


    }
}