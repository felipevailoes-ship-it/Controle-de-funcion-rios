namespace MeuProjeto
{
    class Program
    {
        static void Main(string[] args)
        {

            Funcionario[] funcionarios = new Funcionario[3]
            {
                new Desenvolvedor(101, "João da Silva", 5000),
                new Gerente(102, "Maria Oliveira", 8000),
                new Estagiario(103, "Ana Santos", 1500, 120)
            };

            Console.WriteLine("Código   Nome            Cargo          Salário      Atividade");
            Console.WriteLine("--------------------------------------------------------------------------------");

            for (int i = 0; i < funcionarios.Length; i++)
            {

                Console.WriteLine($"{funcionarios[i].Matricula,-8} {funcionarios[i].Nome,-15} {funcionarios[i].Cargo(),-14} R$ {funcionarios[i].CalcularSalario(),9:N2}");
            }
        }
    }
}