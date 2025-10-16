using System.ComponentModel.DataAnnotations;

namespace WMS.Models
{
    public enum TriageStage
    {
        [Display(Name = "Recebimento")]
        Recebimento, // Produto recebido no armazém
        [Display(Name = "Inspeção")]
        Inspecao,    // Inspeção de qualidade e quantidade
        [Display(Name = "Alocação")]
        Alocacao,    // Alocação para local de armazenamento
        [Display(Name = "Concluído")]
        Concluido    // Triagem finalizada e produto armazenado
    }
}
