namespace LocadoraCarros.Models
{
    public class Veiculo
    {
        public int VeiculoId { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Ano { get; set; }
        public string Placa { get; set; }
        public int ValorDiaria { get; set; }
        public bool Disponivel { get; set; }
        public IEnumerable<Locacao>? Locacoes { get; set; } = new List<Locacao>();  
    }
}
