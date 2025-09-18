using Microsoft.AspNetCore.Identity;

namespace LocadoraCarros.Models
{
    public class Locacao
    {
        public int LocacaoId { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public int ValorTotal { get; set; }
        public string Status { get; set; }
        public Veiculo? Veiculo { get; set; }
        public int VeiculoId { get; set; }
        public string UsuarioId { get; set; }
        public IdentityUser? Usuario { get; set; }
    }
}
