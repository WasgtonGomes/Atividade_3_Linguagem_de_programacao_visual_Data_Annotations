using System.ComponentModel.DataAnnotations;

namespace Annotations.Models;

public class Aluno
{
    // [Display]: Define o texto amigável que aparecerá nas labels da View
    // [Required]: Torna o campo obrigatório
    // [StringLength]: Define tamanho máximo e mínimo para o texto
    [Display(Name = "Nome Completo")]
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    // [EmailAddress]: Valida se o formato digitado é um e-mail válido
    [Display(Name = "E-mail")]
    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "Informe um endereço de e-mail válido.")]
    public string Email { get; set; } = string.Empty;

    // [Range]: Define limites numéricos (mínimo e máximo)
    [Display(Name = "Idade")]
    [Required(ErrorMessage = "A idade é obrigatória.")]
    [Range(14, 100, ErrorMessage = "A idade deve estar entre 14 e 100 anos.")]
    public int? Idade { get; set; }

    // [DataType(DataType.Date)]: Indica que o campo deve renderizar como seletor de data no HTML5
    [Display(Name = "Data de Matrícula")]
    [Required(ErrorMessage = "A data de matrícula é obrigatória.")]
    [DataType(DataType.Date)]
    public DateTime? DataMatricula { get; set; }

    // [DataType(DataType.Password)]: Renderiza como campo de senha (<input type="password">)
    [Display(Name = "Senha de Acesso")]
    [Required(ErrorMessage = "A senha é obrigatória.")]
    [StringLength(20, MinimumLength = 6, ErrorMessage = "A senha deve ter entre 6 e 20 caracteres.")]
    [DataType(DataType.Password)]
    public string Senha { get; set; } = string.Empty;

    // [Compare]: Garante que este campo seja idêntico ao campo indicado (neste caso, "Senha")
    [Display(Name = "Confirmação de Senha")]
    [Required(ErrorMessage = "Confirme a senha.")]
    [Compare(nameof(Senha), ErrorMessage = "As senhas não conferem.")]
    [DataType(DataType.Password)]
    public string ConfirmarSenha { get; set; } = string.Empty;
}
