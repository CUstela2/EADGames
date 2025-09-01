using LojaGames.Models;
using LojaGames.Repositories;

namespace LojaGames.Services
{
    public class LojaService
    {
        private readonly JogoRepository _jogoRepo;
        private readonly ClienteRepository _clienteRepo;
        private readonly CompraRepository _compraRepo;

        public LojaService()
        {
            _jogoRepo = new JogoRepository();
            _clienteRepo = new ClienteRepository();
            _compraRepo = new CompraRepository();
        }

        public void Executar()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Loja de Games ===");
                Console.WriteLine("1 - Cadastrar Jogo");
                Console.WriteLine("2 - Cadastrar Cliente");
                Console.WriteLine("3 - Registrar Compra");
                Console.WriteLine("4 - Listar Jogos Mais Vendidos");
                Console.WriteLine("0 - Sair");
                Console.Write("Escolha uma opção: ");
                var opcao = Console.ReadLine();

                Console.Clear();

                switch (opcao)
                {
                    case "1":
                        CadastrarJogo();
                        break;
                    case "2":
                        CadastrarCliente();
                        break;
                    case "3":
                        RegistrarCompra();
                        break;
                    case "4":
                        ListarMaisVendidos();
                        break;
                    case "0":
                        Console.WriteLine("Saindo...");
                        return;
                    default:
                        Console.WriteLine("Opção inválida.");
                        break;
                }

                Console.WriteLine("\nPressione qualquer tecla para continuar...");
                Console.ReadKey();
            }
        }

        private void CadastrarJogo()
        {
            Console.WriteLine("Cadastro de Jogo");
            Console.Write("Nome: ");
            var nome = Console.ReadLine() ?? "";
            Console.Write("Plataforma: ");
            var plataforma = Console.ReadLine() ?? "";
            Console.Write("Preço: ");
            if (!decimal.TryParse(Console.ReadLine(), out var preco))
            {
                Console.WriteLine("Preço inválido!");
                return;
            }

            var jogo = new Jogo { Nome = nome, Plataforma = plataforma, Preco = preco };
            var id = _jogoRepo.Inserir(jogo);
            Console.WriteLine($"Jogo cadastrado com ID: {id}");
        }

        private void CadastrarCliente()
        {
            Console.WriteLine("Cadastro de Cliente");
            Console.Write("Nome: ");
            var nome = Console.ReadLine() ?? "";
            Console.Write("Email: ");
            var email = Console.ReadLine() ?? "";

            var cliente = new Cliente { Nome = nome, Email = email };
            var id = _clienteRepo.Inserir(cliente);
            Console.WriteLine($"Cliente cadastrado com ID: {id}");
        }

        private void RegistrarCompra()
        {
            Console.Write("ID do Cliente: ");
            if (!int.TryParse(Console.ReadLine(), out var idCliente))
            {
                Console.WriteLine("ID inválido.");
                return;
            }

            Console.Write("ID do Jogo: ");
            if (!int.TryParse(Console.ReadLine(), out var idJogo))
            {
                Console.WriteLine("ID inválido.");
                return;
            }

            Console.Write("Quantidade: ");
            if (!int.TryParse(Console.ReadLine(), out var quantidade))
            {
                Console.WriteLine("Quantidade inválida.");
                return;
            }

            var compra = new Compra
            {
                IdCliente = idCliente,
                IdJogo = idJogo,
                Quantidade = quantidade,
                DataCompra = DateTime.Now
            };

            var id = _compraRepo.Inserir(compra);
            Console.WriteLine($"Compra registrada com ID: {id}");
        }

        private void ListarMaisVendidos()
        {
            Console.WriteLine("Jogos mais vendidos:");
            var lista = _jogoRepo.ListarMaisVendidos();
            foreach (var jogo in lista)
            {
                Console.WriteLine($"ID: {jogo.Id} | {jogo.Nome} ({jogo.Plataforma}) - R$ {jogo.Preco}");
            }
        }
    }
}
