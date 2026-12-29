using ClinicaPsicologia.Data;
using ClinicaPsicologia.Models;

namespace ClinicaPsicologia.Services;

/// <summary>Uma área de atendimento com a agenda dela.</summary>
public sealed record Consultorio(Segmento Segmento, AgendaService Agenda, IAgendaOnline Online);

/// <summary>
/// Entrega a agenda de cada área. A psicologia usa a agenda configurada no Program.cs (a clinica-api, quando há);
/// as outras existem só nesta demonstração e usam a agenda simulada.
/// </summary>
public sealed class Consultorios(TimeProvider relogio, AgendaService agenda, IAgendaOnline online)
{
    private readonly Dictionary<string, Consultorio> _abertos = new()
    {
        [Segmentos.Psicologia.Id] = new(Segmentos.Psicologia, agenda, online),
    };

    /// <summary>Área desconhecida volta para a primeira.</summary>
    public Consultorio Abrir(string? id)
    {
        var segmento = Segmentos.Todos.FirstOrDefault(s => s.Id == id) ?? Segmentos.Psicologia;
        if (_abertos.TryGetValue(segmento.Id, out var aberto))
            return aberto;

        var simulada = new AgendaService(relogio, new OcupacaoSimulada(), segmento.Servicos, segmento.Profissionais);
        return _abertos[segmento.Id] = new(segmento, simulada, new AgendaSimulada(simulada));
    }
}
