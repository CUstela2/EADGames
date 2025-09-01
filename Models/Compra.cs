using System;

namespace LojaGames.Models
{
    public class Compra
    {
        public int Id { get; set; }
        public int IdCliente { get; set; }
        public int IdJogo { get; set; }
        public DateTime DataCompra { get; set; }
        public int Quantidade { get; set; }
    }
}
