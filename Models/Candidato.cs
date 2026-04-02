namespace EleicaoBrasilApi.Models
{
    public class Candidato
    {
        public int id {get; set;}

        public required string Nome {get; set;}

        public string? Partido {get; set;}
        
        public string ViceNome { get; set; } = string.Empty;
        public int Numero {get; set;}

    }
}