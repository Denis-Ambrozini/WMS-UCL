namespace WMS.Models
{
    public enum TriageStage
    {
        Recebimento, // Produto recebido no armazém
        Inspecao,    // Inspeção de qualidade e quantidade
        Alocacao,    // Alocação para local de armazenamento
        Concluido    // Triagem finalizada e produto armazenado
    }
}
