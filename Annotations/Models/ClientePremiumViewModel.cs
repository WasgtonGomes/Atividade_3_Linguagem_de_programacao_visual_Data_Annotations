using System;
using System.ComponentModel.DataAnnotations;

namespace Annotations.Models;

public class ClientePremiumViewModel
{
    // 1. NomeCompleto e 10. Display
    [Display(Name = "Nome Completo")]
    [Required(ErrorMessage = "O nome completo é obrigatório.")]
    [StringLength(100, MinimumLength = 5, ErrorMessage = "O nome deve ter entre 5 e 100 caracteres.")]
    public string NomeCompleto { get; set; } = string.Empty;

    // 2. DataNascimento e 10. Display
    [Display(Name = "Data de Nascimento")]
    [Required(ErrorMessage = "A data de nascimento é obrigatória.")]
    [DataType(DataType.Date, ErrorMessage = "Formato de data inválido.")]
    public DateTime DataNascimento { get; set; }

    // 3. Cpf e 10. Display (Formato aceito: 123.456.789-00 ou apenas 11 números)
    [Display(Name = "CPF")]
    [Required(ErrorMessage = "O CPF é obrigatório.")]
    [RegularExpression(@"^\d{3}\.\d{3}\.\d{3}-\d{2}$|^\d{11}$", ErrorMessage = "O CPF deve estar no formato 000.000.000-00 ou conter apenas 11 números.")]
    public string Cpf { get; set; } = string.Empty;

    // 4. TelefoneCelular e 10. Display
    [Display(Name = "Telefone Celular")]
    [Required(ErrorMessage = "O telefone celular é obrigatório.")]
    [Phone(ErrorMessage = "O número de telefone informado é inválido.")]
    public string TelefoneCelular { get; set; } = string.Empty;

    // 5. UrlPerfilLinkedIn e 10. Display (Opcional, mas valida se preenchido)
    [Display(Name = "URL do Perfil do LinkedIn")]
    [Url(ErrorMessage = "A URL informada não é válida.")]
    public string? UrlPerfilLinkedIn { get; set; }

    // 6. RendaMensal e 10. Display
    [Display(Name = "Renda Mensal")]
    [Required(ErrorMessage = "A renda mensal é obrigatória.")]
    [Range(3000.00, 1000000.00, ErrorMessage = "A renda mensal deve ser entre R$ 3.000,00 e R$ 1.000.000,00.")]
    [DataType(DataType.Currency)]
    public decimal RendaMensal { get; set; }

    // 7. NumeroCartaoCredito e 10. Display
    [Display(Name = "Número do Cartão de Crédito")]
    [Required(ErrorMessage = "O número do cartão de crédito é obrigatório.")]
    [CreditCard(ErrorMessage = "O número do cartão de crédito informado não é válido.")]
    public string NumeroCartaoCredito { get; set; } = string.Empty;

    // 8. SenhaAcesso e 10. Display
    [Display(Name = "Senha de Acesso")]
    [Required(ErrorMessage = "A senha de acesso é obrigatória.")]
    [DataType(DataType.Password)]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$", 
        ErrorMessage = "A senha deve ter pelo menos 8 caracteres, incluindo uma letra maiúscula, uma minúscula, um número e um caractere especial.")]
    public string SenhaAcesso { get; set; } = string.Empty;

    // 9. ConfirmarSenhaAcesso e 10. Display
    [Display(Name = "Confirmação da Senha")]
    [Required(ErrorMessage = "A confirmação da senha é obrigatória.")]
    [DataType(DataType.Password)]
    [Compare(nameof(SenhaAcesso), ErrorMessage = "A confirmação de senha não confere com a senha digitada.")]
    public string ConfirmarSenhaAcesso { get; set; } = string.Empty;
}
