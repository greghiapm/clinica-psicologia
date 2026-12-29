namespace ClinicaPsicologia.Models;

/// <summary>Conteúdo do site para uma área de atendimento. O agendamento é o mesmo em todas.</summary>
public sealed record Segmento
{
    public required string Id { get; init; }
    /// <summary>Nome no seletor do topo, ex.: "Fisioterapia".</summary>
    public required string Nome { get; init; }
    public required string Subtitulo { get; init; }
    public required string Titulo { get; init; }
    public required string Apresentacao { get; init; }
    public required string Botao { get; init; }
    public required string ServicosTexto { get; init; }
    public required string EquipeTexto { get; init; }
    public required Foto Foto { get; init; }
    public required IReadOnlyList<Servico> Servicos { get; init; }
    public required IReadOnlyList<Profissional> Profissionais { get; init; }
    public required IReadOnlyList<(string Nome, string Texto)> Etapas { get; init; }
    public required IReadOnlyList<(string Pergunta, string Resposta)> Perguntas { get; init; }
    /// <summary>Aviso de urgência no fim da página, quando a área pede um.</summary>
    public (string Destaque, string Texto)? Aviso { get; init; }
    /// <summary>O código de ética da fisioterapia restringe divulgar honorários fora do consultório.</summary>
    public bool MostraValor { get; init; } = true;
}

public sealed record Foto(string Arquivo, int Largura, int Altura, string Descricao, string Legenda, string Autor, string Endereco);
