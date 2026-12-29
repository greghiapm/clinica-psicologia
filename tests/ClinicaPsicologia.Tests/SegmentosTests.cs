using ClinicaPsicologia.Data;
using ClinicaPsicologia.Models;
using ClinicaPsicologia.Services;

namespace ClinicaPsicologia.Tests;

public class SegmentosTests
{
    private sealed class Relogio : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(2027, 1, 11, 9, 0, 0, TimeSpan.Zero);
        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
    }

    private static Consultorios Criar()
    {
        var agenda = new AgendaService(new Relogio(), new OcupacaoSimulada(), DadosClinica.Servicos, DadosClinica.Profissionais);
        return new Consultorios(new Relogio(), agenda, new AgendaSimulada(agenda));
    }

    public static TheoryData<string> Ids => [.. Segmentos.Todos.Select(s => s.Id)];

    [Theory]
    [MemberData(nameof(Ids))]
    public async Task Cada_servico_tem_profissional_e_horario(string id)
    {
        var c = Criar().Abrir(id);
        Assert.Equal(id, c.Segmento.Id);
        foreach (var s in c.Agenda.Servicos)
            Assert.NotEmpty(await c.Online.DisponibilidadeAsync(s.Id));
        foreach (var p in c.Agenda.Profissionais)
            Assert.All(p.ServicoIds, s => Assert.NotNull(c.Agenda.BuscarServico(s)));
    }

    [Fact]
    public void Area_desconhecida_abre_a_primeira_e_a_agenda_da_area_e_mantida()
    {
        var consultorios = Criar();
        Assert.Same(Segmentos.Psicologia, consultorios.Abrir("nao-existe").Segmento);
        Assert.Same(Segmentos.Psicologia, consultorios.Abrir(null).Segmento);
        Assert.Same(consultorios.Abrir("estetica"), consultorios.Abrir("estetica"));
    }

    [Fact]
    public void Fisioterapia_nao_mostra_valores() => Assert.False(Segmentos.Fisioterapia.MostraValor);

    [Fact]
    public void Google_agenda_e_lembrete_dizem_dia_e_hora_sem_o_tipo_de_atendimento()
    {
        var servico = DadosClinica.Servicos[0];
        var a = new Agendamento("ACL-1", servico, DadosClinica.Profissionais[0], new DateTime(2027, 1, 13, 23, 30, 0), Modalidade.Presencial, "Lia Souza & Cia");

        var google = Lembretes.GoogleAgenda(a);
        Assert.Contains("dates=20270113T233000/20270114T002000", google);
        Assert.Contains("ctz=America/Sao_Paulo", google);
        Assert.DoesNotContain(Uri.EscapeDataString(servico.Nome), google);

        Assert.Contains("Oi, Lia!", Lembretes.Mensagem(a));
        Assert.Contains("quarta-feira, 13 de janeiro às 23:30", Lembretes.Mensagem(a));
        Assert.DoesNotContain(servico.Nome, Lembretes.Mensagem(a));
        Assert.StartsWith("https://wa.me/?text=Oi%2C%20Lia", Lembretes.WhatsApp(a));
    }
}
