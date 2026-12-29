using ClinicaPsicologia.Data;
using ClinicaPsicologia.Models;

namespace ClinicaPsicologia.Services;

/// <summary>
/// Evento para o Google Agenda e lembrete para o WhatsApp. Os dois dizem só clínica, dia e hora: o tipo de
/// atendimento é dado de saúde e não precisa aparecer na agenda nem na tela bloqueada do celular.
/// </summary>
public static class Lembretes
{
    /// <summary>Abre o Google Agenda com o evento preenchido; quem salva é a própria pessoa.</summary>
    public static string GoogleAgenda(Agendamento a) =>
        "https://calendar.google.com/calendar/render?action=TEMPLATE" +
        "&text=" + Uri.EscapeDataString($"Horário na {DadosClinica.Nome}") +
        "&dates=" + Carimbo(a.Inicio) + "/" + Carimbo(a.Inicio.AddMinutes(a.Servico.DuracaoMinutos)) +
        "&ctz=America/Sao_Paulo" +
        (a.Modalidade == Modalidade.Online ? "" : "&location=" + Uri.EscapeDataString(DadosClinica.Endereco)) +
        "&details=" + Uri.EscapeDataString($"Protocolo {a.Protocolo}. Demonstração: a clínica é fictícia.");

    public static string Mensagem(Agendamento a) =>
        $"Oi, {a.NomePaciente.Split(' ')[0]}! Lembrete da {DadosClinica.Nome}: seu horário é {Formatos.DataHoraLonga(a.Inicio)}, " +
        $"com {a.Profissional.Nome}. Responda SIM para confirmar ou me diga se precisa remarcar.";

    /// <summary>Sem número: nesta demonstração, quem clica escolhe para quem mandar.</summary>
    public static string WhatsApp(Agendamento a) => "https://wa.me/?text=" + Uri.EscapeDataString(Mensagem(a));

    private static string Carimbo(DateTime d) =>
        $"{d.Year:0000}{d.Month:00}{d.Day:00}T{d.Hour:00}{d.Minute:00}00";
}
