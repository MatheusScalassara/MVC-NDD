namespace MVC_NDD.Models
{
    public class DocumentosDefinitivos
    {
        public int Id { get; set; }
        public DateOnly DatadeCriacao { get; set; }
        public DateOnly DataDeUpload { get; set; }
        public string NomeDoArquivo { get; set; }
        public string CaminhoDoArquivo { get; set; }
        public string TipoDeArquivo { get; set; }
        public string ResponsavelPeloArquivo { get; set; }
        public string tempoDeArmazenamento { get; set; }
    }
}
