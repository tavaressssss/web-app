using System.ComponentModel.DataAnnotations;

public class PedidoFatura
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O título é obrigatório.")]
    public string Titulo { get; set; } = string.Empty;

    // --- DADOS DO CLIENTE ---
    [Required(ErrorMessage = "O nome do cliente é obrigatório.")]
    public string NomeCliente { get; set; } = string.Empty;

    [Required(ErrorMessage = "O email é obrigatório.")]
    [EmailAddress(ErrorMessage = "Insira um email válido.")]
    public string EmailCliente { get; set; } = string.Empty;

    [Required]
    public DateTime Data { get; set; } = DateTime.Now;

    [Required]
    public decimal ValorSemIva { get; set; }

    [Required]
    public decimal ValorComIva { get; set; }

    public string? UrlAnexo { get; set; }
}