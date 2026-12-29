using ClinicaPsicologia.Models;
using static ClinicaPsicologia.Data.DadosClinica;

namespace ClinicaPsicologia.Data;

/// <summary>As áreas que o modelo mostra. A primeira usa a clinica-api; as outras, a agenda simulada.</summary>
public static class Segmentos
{
    private static readonly DayOfWeek[] SegQuaSex = [DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Friday];
    private static readonly DayOfWeek[] TerQui = [DayOfWeek.Tuesday, DayOfWeek.Thursday];

    public static readonly Segmento Psicologia = new()
    {
        Id = "psicologia",
        Nome = "Psicologia",
        Subtitulo = "Clínica de Psicologia",
        Titulo = "Um lugar seguro para cuidar de você",
        Apresentacao = "Psicoterapia para adultos, casais e crianças, com escuta sem julgamentos e profissionais registrados no Conselho Regional de Psicologia. Sessões presenciais em Londrina ou por vídeo.",
        Botao = "Agendar primeira sessão",
        ServicosTexto = "Escolha o acompanhamento que faz sentido para o seu momento.",
        EquipeTexto = "Profissionais com abordagens diferentes, para encontrar quem combina com você.",
        Foto = new("img/poltrona.webp", 1024, 818,
            "Poltrona de madeira e tecido terracota junto a uma parede clara, em piso de madeira",
            "Foto da poltrona", "CastawayVintage", "https://www.flickr.com/photos/castawayvintage/5583977007"),
        Servicos = DadosClinica.Servicos,
        Profissionais = DadosClinica.Profissionais,
        Etapas =
        [
            ("Agende", "Escolha atendimento, profissional e horário aqui mesmo no site."),
            ("Primeira conversa", "Na primeira sessão você conta o que está vivendo e tira suas dúvidas."),
            ("Acompanhamento", "Vocês definem juntos a frequência e os objetivos do processo."),
        ],
        Perguntas = DadosClinica.Perguntas,
        Aviso = ("Precisa de ajuda agora?",
            "Em situação de crise, ligue 188 (CVV, 24 horas, gratuito) ou procure o pronto-socorro mais próximo. Em emergência, ligue 192 (SAMU)."),
    };

    public static readonly Segmento Fisioterapia = new()
    {
        Id = "fisioterapia",
        Nome = "Fisioterapia",
        Subtitulo = "Clínica de Fisioterapia",
        Titulo = "Volte a se mover com acompanhamento de perto",
        Apresentacao = "Avaliação, sessões individuais e pilates com fisioterapeutas registrados no CREFITO. Você marca pelo site e já sabe com quem vai se tratar.",
        Botao = "Agendar avaliação",
        ServicosTexto = "Se é a sua primeira vez aqui, comece pela avaliação. A recepção informa os valores ao confirmar.",
        EquipeTexto = "Cada pessoa é atendida pelo mesmo profissional do começo ao fim.",
        Foto = new("img/sala-fisioterapia.webp", 1024, 680,
            "Sala de fisioterapia ampla, com macas vermelhas e pôsteres de anatomia na parede",
            "Foto da sala", "Martin Thomas", "https://www.flickr.com/photos/martin_thomas/5613193258"),
        MostraValor = false,
        Servicos =
        [
            new("avaliacao-fisio", "Avaliação", "Conversa sobre a queixa, testes de movimento e plano de tratamento por escrito.", 60, 0m, PermiteOnline: false),
            new("sessao-fisio", "Sessão de fisioterapia", "Atendimento individual, com exercícios e terapia manual conforme o seu plano.", 50, 0m, PermiteOnline: false),
            new("pilates", "Pilates com fisioterapeuta", "Aula para até duas pessoas, nos aparelhos, com carga ajustada para cada uma.", 50, 0m, PermiteOnline: false),
            new("retorno-video", "Orientação por vídeo", "Revisão dos exercícios de casa para quem já se trata na clínica.", 30, 0m, PermiteOnline: true),
        ],
        Profissionais =
        [
            new("helena", "Helena Duarte", "CREFITO-8 00003-F", "Fisioterapeuta, coluna e postura",
                "Atende dor nas costas, no pescoço e nos ombros, e conduz as aulas de pilates.",
                ["avaliacao-fisio", "sessao-fisio", "pilates"],
                [..Semana(SegQuaSex, 8, 12), ..Semana(TerQui, 14, 19)]),
            new("caio", "Caio Bastos", "CREFITO-8 00004-F", "Fisioterapeuta, joelho, tornozelo e pós-cirúrgico",
                "Acompanha a recuperação de cirurgias e a volta ao esporte.",
                ["avaliacao-fisio", "sessao-fisio", "retorno-video"],
                [..Semana(TerQui, 8, 12), ..Semana(SegQuaSex, 14, 20)]),
        ],
        Etapas =
        [
            ("Agende a avaliação", "Escolha o profissional e o horário aqui mesmo no site."),
            ("Receba o plano", "Você sai da avaliação sabendo o que vai fazer, quantas vezes por semana e quando reavaliar."),
            ("Marque as sessões", "Volte ao site para reservar os próximos horários com o mesmo profissional."),
        ],
        Perguntas =
        [
            ("Preciso de encaminhamento médico?", "Para a avaliação, não. Se você tem pedido, exames ou laudos, traga no primeiro dia."),
            ("Que roupa devo usar?", "Uma que deixe a região tratada livre e permita se mexer. Há vestiário na clínica."),
            ("Vocês atendem por convênio?", "Os atendimentos são particulares. Emitimos recibo para você pedir reembolso ao seu plano de saúde."),
            ("Posso remarcar ou cancelar?", "Pode, sem custo, com pelo menos 24 horas de antecedência, pelo telefone ou WhatsApp."),
        ],
        Aviso = ("A dor veio de uma queda ou batida forte?",
            "Se há perda de força, dormência que aumenta ou febre, procure primeiro o pronto-socorro. Em emergência, ligue 192 (SAMU)."),
    };

    public static readonly Segmento Estetica = new()
    {
        Id = "estetica",
        Nome = "Estética",
        Subtitulo = "Clínica de Estética",
        Titulo = "Um horário só seu para cuidar da pele",
        Apresentacao = "Limpeza de pele, drenagem e massagem com hora marcada. Toda primeira visita começa com uma avaliação, para fazer só o que serve para você.",
        Botao = "Agendar horário",
        ServicosTexto = "Tempo e valor de cada atendimento, para você se programar.",
        EquipeTexto = "Você escolhe com quem quer ser atendida e pode voltar sempre com a mesma pessoa.",
        Foto = new("img/sala-estetica.webp", 1024, 683,
            "Sala clara com duas macas forradas de branco, janelas para um jardim e uma profissional de uniforme branco",
            "Foto da sala", "Steven Depolo", "https://www.flickr.com/photos/stevendepolo/3339318085"),
        Servicos =
        [
            new("limpeza", "Limpeza de pele", "Avaliação da pele, extração e máscara calmante.", 80, 160m, PermiteOnline: false),
            new("drenagem", "Drenagem linfática", "Massagem de toque leve e ritmo lento, no corpo inteiro.", 60, 150m, PermiteOnline: false),
            new("massagem", "Massagem relaxante", "Costas, pescoço, pernas e pés, com a pressão que você preferir.", 60, 150m, PermiteOnline: false),
            new("sobrancelha", "Design de sobrancelha", "Desenho com pinça e linha.", 30, 60m, PermiteOnline: false),
        ],
        Profissionais =
        [
            new("luiza", "Luiza Tavares", "Técnica em estética", "Pele e sobrancelha",
                "Faz a avaliação de pele e monta com você uma rotina simples para seguir em casa.",
                ["limpeza", "sobrancelha"],
                [..Semana(SegQuaSex, 9, 13), ..Semana(TerQui, 13, 19)]),
            new("sandra", "Sandra Meireles", "Tecnóloga em estética", "Massagem e drenagem",
                "Atende quem quer relaxar e quem precisa de drenagem, com indicação médica quando for o caso.",
                ["drenagem", "massagem"],
                [..Semana(TerQui, 9, 12), ..Semana(SegQuaSex, 13, 19), ..Semana([DayOfWeek.Saturday], 8, 12)]),
        ],
        Etapas =
        [
            ("Agende", "Escolha o atendimento, a profissional e o horário aqui mesmo no site."),
            ("Avaliação", "No começo da primeira visita você conta o que usa na pele, alergias e tratamentos de saúde."),
            ("Atendimento", "Você sai com as orientações para os dias seguintes."),
        ],
        Perguntas =
        [
            ("Estou grávida. Posso fazer?", "Depende do atendimento. Conte no campo de mensagem ao agendar, e a clínica confirma antes do seu horário."),
            ("Como devo ir para a limpeza de pele?", "Se puder, sem maquiagem. Leve o protetor solar que você usa, para sair com ele."),
            ("Vocês aplicam toxina ou preenchimento?", "Não. A clínica não faz procedimentos injetáveis."),
            ("Posso remarcar ou cancelar?", "Pode, sem custo, com pelo menos 24 horas de antecedência, pelo telefone ou WhatsApp."),
        ],
    };

    public static readonly IReadOnlyList<Segmento> Todos = [Psicologia, Fisioterapia, Estetica];
}
