__reload_all = true
local System = require("System.System")
local readonly = System.readonly
local Text_Activity = readonly({
  Activity_100432_ActivityName = {
    Text = "Shaggai Hipnótico"
  },
  Activity_100432_ActivityTips = {
    Text = "<Title:Regras do evento>\n· Durante o evento \"Hypno-Inseto\", o Guardião pode usar equipes predefinidas do sistema que incluem Clementine para experimentar as fases designadas sem limites. \n· Ao experimentar as fases do evento, não é possível ajustar os Corpos Despertos na formação. \n<Title:Recompensas do evento>\n· Após completar o desafio da fase pela primeira vez, você pode receber recompensas de teste na interface do evento."
  },
  Activity_100433_ActivityName = {
    Text = "Bispo da Misericórdia"
  },
  Activity_100433_ActivityTips = {
    Text = "<Title:Regras do Evento>\n Durante o evento \"Bispo da Misericórdia\", os Guardiões do segredo podem usar a formação predefinida do sistema que inclui Salvador para experimentar fases designadas um número ilimitado de vezes.\nAo experimentar as fases do evento, os Corpos Despertos na formação não podem ser ajustados. \n<Title:Recompensas do Evento>\n Após completar o desafio da fase pela primeira vez, você pode reivindicar as recompensas de teste na interface do evento."
  },
  Activity_116469_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_116470_ActivityName = {
    Text = "Noite Eterna do Dia"
  },
  Activity_116470_ActivityPlot = {
    Text = "Eles se cruzaram no fim do destino, o relógio que foi reconfigurado já estava atrasado há muito tempo, apenas aquele coração arrependido prometeu iluminar toda a impureza na escuridão."
  },
  Activity_116470_ActivityStageEndContent = {
    Text = "Evento encerrado, apenas disponível para \"Cerimônia de Bênção\""
  },
  Activity_116470_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\n1. Durante o evento, os Guardiões do segredo podem coletar as moedas do evento \"Visita de tributo\", \"Confissão de oferendas\" e \"Lealdade e tributo\" através da jogabilidade por tempo limitado \"Sangue amargo fundido\" e das \"Recompensas de Conquistas\". \"Visita de tributo\", \"Confissão de oferendas\" e \"Lealdade e tributo\" podem ser usadas para comprar itens na \"Cerimônia de Bênção\", incluindo a Roda do destino SR exclusiva do evento \"Imagem do Filho Santo\", Núcleo de Lumen, Núcleo Imaculado e muito mais.\n2. Durante o evento, \"Visão de Sonhos Estranhos: Além do horizonte·baixo\" estará disponível para acesso gratuito por tempo limitado. Concluir as conquistas do evento também concederá o avatar exclusivo do evento \"Por nome da Chave de Prata: Pollux\"!\n\n<Title:Duração do Evento>\n1. De 20 de outubro, às 9:00, a 3 de novembro, às 9:00 (GMT+8), todas as jogabilidades do evento estarão disponíveis para participação.\n2. De 3 de novembro, às 9:00, a 10 de novembro, às 9:00 (GMT+8), apenas a \"Cerimônia de Bênção\" e as Recompensas de Conquistas estarão disponíveis para participação.\n\n<Title:Sangue amargo fundido>\n1. \"Sangue amargo fundido\" é composto por 7 fases, com 1 fase sendo desbloqueada automaticamente a cada dia.\n2. Cada desafio consumirá 120 Lingfétide, e a conclusão bem-sucedida concederá moedas do evento.\n3. Após concluir uma fase, a função \"Reproduzir\" dessa fase será desbloqueada. Atenção: usar a função \"Reproduzir\" não concederá Taxa de Sincronização.\n4. Você pode usar o suporte de Ex-Alunos para ajudá-lo a concluir as fases com mais facilidade.\n\n<Title: Vórtice das Memórias>\n Após o início do evento, você receberá automaticamente 60 \"Visita de tributo\" a cada hora, com um limite máximo de armazenamento de 25 horas.\n\n<Title:Cerimônia de Bênção>\n1. A \"Cerimônia de Bênção\" possui três lojas, com os seguintes horários de abertura:\n\"Lavar o corpo\": abre às 9:00 de 20 de outubro.\n\"Confissão da alma\": abre às 9:00 de 21 de outubro.\n\"Precipite os pecados\": abre às 9:00 de 22 de outubro.\n2. Cada troca consumirá 750 \"Visita de tributo\"/\"Confissão de oferendas\"/\"Lealdade e tributo\", concedendo aleatoriamente cinco recompensas de itens do ateliê.\n3. As recompensas de itens de cada ateliê são divididas em \"Item Especial\" e \"Item comum\". As redefinições podem restaurar a quantidade restante de \"Item Especial\" ao limite máximo, com as regras específicas a seguir:\n(1) Para as primeiras 2 redefinições: quando não restar nenhum \"Item Especial\", o Guardião do segredo pode optar por redefinir, o que restaurará as quantidades restantes de \"Item Especial\" e \"Item comum\" ao limite máximo; ou continuar trocando. Quando não restar nenhum \"Item comum\", uma redefinição deve ser realizada para continuar trocando.\n(2) A partir da 3ª redefinição: uma redefinição só pode ser realizada quando não restar nenhum \"Item comum\". A redefinição restaurará a quantidade restante de \"Item comum\" ao limite máximo, e o \"Item Especial\" não será mais redefinido.\n\n<Title:Bônus do Evento>\n1. Guardiões do segredo que possuírem Corpos Despertos ou Rodas do destino específicos (não é necessário que estejam na equipe) podem ganhar bônus de obtenção extras de \"Visita de tributo\", \"Confissão de oferendas\" e \"Lealdade e tributo\" nas tarefas de \"Sangue amargo fundido\". Os bônus específicos são os seguintes:\nCorpo Desperto \"Pollux\": Despertar Espiritual 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%.\nRoda do destino SSR \"Pólux\": Posição sobreposta 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%.\nRoda do destino SR \"Imagem do Filho Santo\": Posição sobreposta 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%.\n2. Os \"bônus do evento\" de diferentes Corpos Despertos ou Rodas do destino serão calculados de forma cumulativa.\n3. Notavelmente, as recompensas da primeira conclusão no desafio de dificuldade de loucura não serão afetadas pelos \"bônus do evento\".\n\n<Title:Visão de Sonhos Estranhos>\n1. Durante o evento, \"Visão de Sonhos Estranhos: Além do horizonte·baixo\" pode ser desbloqueado gratuitamente.\n2. Após o término do evento, o progresso de investigação de \"Visão de Sonhos Estranhos: Além do horizonte·baixo\" será mantido. Concluir eventos de investigação não finalizados durante o evento também concederá as mesmas recompensas de investigação do período do evento. Se \"Visão de Sonhos Estranhos: Além do horizonte·baixo\" não tiver sido desbloqueado durante o evento, ele ainda poderá ser desbloqueado após o evento consumindo \"Ponto de partida real\" *7.\n3. Independentemente de ser durante o evento ou não, concluir \"Visão de Sonhos Estranhos: Além do horizonte·baixo\" concederá \"Ordem de chave: Coração Santo de Choro\"."
  },
  Activity_116470_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_116765_ActivityName = {
    Text = "Partida gravada"
  },
  Activity_116765_ActivityTips = {
    Text = "Regras do evento:\n1. Após os Guardiões do Segredo completarem as tarefas designadas da jornada, podem coletar recompensas em \"Partida Marcada\".\n2. Após desbloquear o \"Arquivo Avançado\", é possível receber recompensas adicionais ao completar as tarefas.\n3. A compra do \"Arquivo Avançado\" desta vez tem um prazo limitado; após o vencimento, não será mais possível comprá-lo. Por favor, os Guardiões do Segredo considerem a compra até 3 de novembro às 9h.\n4. Atenção: o \"Arquivo Avançado\" desbloqueado nesta atividade só será válido enquanto a atividade estiver em vigor. Os Guardiões do Segredo devem consumir de forma racional."
  },
  Activity_116765_BannerText = {
    Text = "Jornada Especial da Atividade por Tempo Limitado!"
  },
  Activity_116818_ActivityName = {
    Text = "Rebatalha Primal"
  },
  Activity_116818_ActivityPlot = {
    Text = "\"As estrelas\" são os olhos Dele, substituindo Seu olhar, ou melhor, vigiando tudo no mundo. \n Você acha que escapou de Sua visão, mas a verdade é — você ainda está no sonho Dele. \n \"Peguei você —\" \n No momento em que você é capturado, as estrelas soltam um suspiro de satisfação."
  },
  Activity_116818_ActivityStageEndContent = {
    Text = "Evento encerrado"
  },
  Activity_116818_ActivityTips = {
    Text = "<Title: Rebatalha Primal>\n\"Rebatalha Primal\" apresenta 7 fases sem possibilidade de novo desafio que enfrentam diretamente a Visão Primordial. Uma fase é aberta nos dois primeiros dias respectivamente, três fases abrem no terceiro dia e uma fase adicional é desbloqueada a cada dia subsequente.\nCada vez que você derrotar a Visão Primordial das Estrelas correspondente, você receberá uma recompensa.\nCada tipo de Visão Primordial das Estrelas possui inúmeros Avatares. Quando qualquer tipo é derrotado por um Guardião do segredo, sua \"Contagem Residual\" diminui em 1. Assim que a Contagem Residual chegar a zero, a fase será fechada permanentemente.\nCada fase fornece Criações diferentes, concedendo bônus poderosos a você.\nTodas as fases exigem um Suporte. Cada Guardião do segredo que você segue só pode lhe prestar assistência uma vez durante todo o evento. Usar um Suporte aumenta a recompensa final de Taxa de Sincronização em um adicional de 50% da recompensa base.\nCada Corpo Desperto, Roda do destino e Ordem de chave só pode ser mobilizado uma vez por dia.\nOs Guardiões do segredo devem ter concluído a Operação de investigação 2-9 para participar deste evento.\n\n<Title: Compensação de Nível>\n\"Rebatalha Primal\" inclui um sistema de Compensação de Nível para garantir que todos os Guardiões do segredo possam lutar lado a lado!\nAs regras de compensação são as seguintes:\nNa equipe de investigação, os Corpos Despertos abaixo do nível 60 serão compensados para o Nível 60 durante o desafio.\nOs níveis de habilidade do Corpo Desperto abaixo de 5 serão compensados para o Nível 5 durante o desafio.\nOs níveis de \"Sinais Loucos\" do Corpo Desperto abaixo de 6 serão compensados para o Nível 6 durante o desafio.\nOs níveis de \"Adaptabilidade de forma espiritual\" do Corpo Desperto abaixo de 5 serão compensados para o Nível 5 durante o desafio.\nSe o seu nível de Guardião do segredo estiver abaixo de 60, ele será compensado para o Nível 60 durante o desafio.\n\n<Title:Registro da força-tarefa>\n1. O evento \"Registro da força-tarefa: Cântico das Estrelas\" pode ser desbloqueado gratuitamente durante o período do evento.\n2. Após o término do evento, o progresso da sua investigação em \"Registro da força-tarefa: Cântico das Estrelas\" será mantido. Você ainda poderá obter as recompensas do evento concluindo quaisquer investigações de eventos inacabadas. Se você não desbloqueou o Registro da força-tarefa durante o evento, deverá primeiro concluir \"Operação de investigação - Capítulo das Estrelas - Capítulo Quatro\" e consumir 7 \"Ponto de partida real\" para desbloquear \"Cântico das Estrelas\".\n3. Seja durante o evento ou após o término, concluir \"Registro da força-tarefa: Cântico das Estrelas\" concederá a \"Ordem de chave: Desejo de Reencontro\"."
  },
  Activity_116818_BannerText = {
    Text = "Evento Especial por Tempo Limitado!"
  },
  Activity_117836_ActivityName = {
    Text = "Madame de Vermelho"
  },
  Activity_117836_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Madame de Vermelho\", os Guardiões do segredo podem usar a formação predefinida do sistema contendo Sorel para experimentar fases designadas indefinidamente.\nOs Corpos Despertos na Formação não podem ser ajustados durante as fases do evento.\n<Title:Recompensas do Evento>\nApós completar o desafio de uma fase pela primeira vez, uma recompensa de teste pode ser reivindicada na interface do evento."
  },
  Activity_117837_ActivityName = {
    Text = "Senhora das profundezas"
  },
  Activity_117837_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Dama das Profundezas\", os Guardiões do segredo podem usar a formação predefinida do sistema contendo Murphy para experimentar fases designadas indefinidamente.\nOs Corpos Despertos na Formação não podem ser ajustados durante as fases do evento.\n<Title:Recompensas do Evento>\nApós completar o desafio de uma fase pela primeira vez, uma recompensa de teste pode ser reivindicada na interface do evento."
  },
  Activity_117838_ActivityName = {
    Text = "Divus: A Pluma de Ônix"
  },
  Activity_117838_ActivityTips = {
    Text = "<Title:Regras do evento>\n· Durante o evento \"Filho Santo · Pluma Negra\", os Guardiões do Segredo podem usar formações pré-definidas do sistema que incluem Castor para experimentar as fases designadas sem limite. \n· Ao experimentar as fases do evento, não é possível ajustar os Corpos Despertos na formação. \n<Title:Recompensas do evento>\n· Após completar o desafio da fase pela primeira vez, você poderá coletar recompensas de teste na interface do evento."
  },
  Activity_117839_ActivityName = {
    Text = "Chave da porta"
  },
  Activity_117839_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Chave da porta\", os Guardiões do segredo podem usar a formação predefinida do sistema contendo Tawil para experimentar fases designadas indefinidamente.\nOs Corpos Despertos na Formação não podem ser ajustados durante as fases do evento.\n<Title:Recompensas do Evento>\nApós completar o desafio de uma fase pela primeira vez, uma recompensa de teste pode ser reivindicada na interface do evento."
  },
  Activity_119662_ActivityName = {
    Text = "Flor de Lodo"
  },
  Activity_119662_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Flor de Lodo\", Guardiões do segredo podem usar equipes predefinidas pelo sistema que incluem Lily para experimentar níveis designados infinitamente.\nAo jogar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não são permitidos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, os jogadores podem reivindicar recompensas de teste na interface do evento."
  },
  Activity_119663_ActivityName = {
    Text = "Sopro da Fertilidade"
  },
  Activity_119663_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Sopro da Fertilidade\", os Guardiões do segredo podem usar formações predefinidas do sistema contendo Thais para experimentar fases designadas um número ilimitado de vezes.\nAo jogar as fases do evento, ajustes nos Corpos Despertos na formação não podem ser feitos.\n<Title:Recompensas do Evento>\nApós completar o desafio de uma fase com sucesso pela primeira vez, você pode reivindicar as recompensas de teste na interface do evento."
  },
  Activity_119664_ActivityName = {
    Text = "Divus: A Pluma de Ônix"
  },
  Activity_119664_ActivityTips = {
    Text = "<Title:Regras do evento>\n· Durante o evento \"Filho Santo · Pluma Negra\", os Guardiões do Segredo podem usar equipes pré-definidas do sistema que incluem Castor para experimentar os níveis designados infinitas vezes.\n· Durante a experiência dos níveis do evento, não é possível ajustar os Corpos Despertos na formação.\n<Title:Recompensas do evento>\n· Após completar o desafio do nível pela primeira vez, você pode coletar recompensas de teste na interface do evento."
  },
  Activity_119693_ActivityName = {
    Text = "Por nome da Chave de Prata"
  },
  Activity_119693_ActivityPlot = {
    Text = "Após concluir a missão, você pode escolher 1 Desperto entre os seguintes Despertos limitados!"
  },
  Activity_119693_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento, cada Guardião do Segredo pode escolher 1 Corpo Desperto entre 8 Corpos Despertos SSR limitados após usar 200 Ordens de Chave acumuladas.\nA lista inclui: Doll: Inferno, Clementine, Corposant, Castor, Doresain, Katie Gula, Pickman e Pollux.\nQuando o Guardião do Segredo escolhe um Corpo Desperto já possuído, cópias subsequentes (da 2ª à 16ª) se converterão em 1 Fragmento correspondente do Corpo Desperto e 50 sedimentos fundamentais.\nA partir da 17ª cópia em diante, o Corpo Desperto SSR limitado se converterá em 2 Fragmentos de núcleo espiritual essencial, 6 Fragmentos de núcleo espiritual e 250 sedimentos fundamentais."
  },
  Activity_119693_BannerText = {
    Text = "Corpo Desperto Limitado Grátis"
  },
  Activity_119694_ActivityName = {
    Text = "Orientação da Estrela da Manhã"
  },
  Activity_119694_ActivityTips = {
    Text = "<Title:Regras do Evento>\n·Os Guardiões do Segredo que completarem as missões designadas poderão coletar recompensas em \"Orientação da Estrela da Manhã\".\n·Após desbloquear o \"Arquivo Avançado\", recompensas extras poderão ser coletadas após completar as missões.\n·A compra do \"Arquivo Avançado\" tem um prazo limitado, e não poderá ser adquirida após o término. Os Guardiões do Segredo devem considerar a compra até 26 de janeiro às 9h (GMT+8).\n·Por favor, note: o \"Arquivo Avançado\" desbloqueado nesta atividade só é válido durante a duração desta atividade. Os Guardiões do Segredo devem consumir de forma racional e ponderada."
  },
  Activity_119694_BannerText = {
    Text = "Jornada Especial da Atividade por Tempo Limitado!"
  },
  Activity_119857_ActivityName = {
    Text = "Soberano do Sono"
  },
  Activity_119857_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"O Senhor Adormecido\", os Guardiões do segredo podem usar formações predefinidas do sistema que incluem Tulu para experimentar fases designadas indefinidamente.\nAo experimentar as fases do evento, ajustes nos Corpos Despertos na formação não são permitidos.\n<Title:Recompensas do Evento>\nApós completar o desafio da fase com sucesso pela primeira vez, os jogadores podem reivindicar as recompensas de teste na interface do evento."
  },
  Activity_120495_ActivityName = {
    Text = "Oferta Memorial de Jornada · Capítulo das EstrelasⅣ"
  },
  Activity_120495_ActivityPlot = {
    Text = "Um pedaço de memória selado e arquivado, uma jornada registrada no passado. Em momentos de lembrança, não se esqueça de oferecer sua reverente Visita."
  },
  Activity_120496_ActivityName = {
    Text = "Crônica do Ciclo"
  },
  Activity_120496_ActivityTips = {
    Text = "Regras do evento:\n1. Os Guardiões do Segredo que completarem as tarefas designadas da crônica podem coletar recompensas em \"Crônica do Ciclo\".\n2. A \"Crônica do Ciclo\" está aberta permanentemente.\n3. Após liberar o \"Arquivo Avançado\", é possível coletar recompensas extras após completar as missões.\n4. Atenção: o \"Arquivo Avançado\" desbloqueado neste evento só é válido durante este evento. Os Guardiões do Segredo devem consumir de forma consciente e racional."
  },
  Activity_120954_ActivityName = {
    Text = "Cântico das Estrelas"
  },
  Activity_122195_ActivityName = {
    Text = "Ritual da Névoa"
  },
  Activity_122195_ActivityPlot = {
    Text = "A luz da aurora dissolve os sofrimentos dos devotos, enquanto as estrelas servem como um navio, levando irmãos e irmãs ao domínio exaltado.\nO cordeiro perdido dança e canta no portão, adornado com velas-estrela na corte divina eterna.\nMas a névoa atrás da porta há muito veio em resposta ao chamado; essa névoa engana e ilude, apenas para satisfazer seus próprios caprichos distorcidos.\nAssim, ela sela a \"aurora\", bloqueando o caminho para a libertação.\nAqui, ela testemunhará mais um fim do mundo."
  },
  Activity_122195_ActivityStageEndContent = {
    Text = "O evento terminou. Atualmente, apenas \"Casa de Mouchette\" está disponível."
  },
  Activity_122195_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\n1. Durante o evento, os Guardiões do segredo podem coletar as moedas do evento \"Visão da Névoa\", \"Sonho da Névoa\" e \"Fonte\" da Névoa através do modo de jogo por tempo limitado \"Eu perdido\" e das \"Recompensas de Conquista\". \"Visão da Névoa\", \"Sonho da Névoa\" e \"Fonte\" da Névoa podem ser usadas para comprar itens na \"Casa de Mouchette\", incluindo a Roda do destino SR exclusiva do evento \"Lanterna da razão\", Núcleo de Lumen, Núcleo Imaculado e muito mais. \n2. Durante o evento, a \"Conexão multidimensional: O Batismo de Prata e Sangue\" será desbloqueada temporariamente de forma gratuita. Concluir as conquistas do evento também concederá o Avatar exclusivo do evento \"Por nome da Chave de Prata: Mouchette\"!\n\n<Title:Duração do Evento>\n1. 29 de dezembro às 9:00 – 12 de janeiro às 9:00 (GMT+8), toda a jogabilidade do evento estará disponível. \n2. 12 de janeiro às 9:00 – 19 de janeiro às 9:00 (GMT+8), apenas a \"Casa de Mouchette\" e as Recompensas de Conquista estarão disponíveis. \n\n<Title:Eu perdido>\n1. \"Eu perdido\" consiste em 7 fases, com 1 fase sendo desbloqueada automaticamente a cada dia. \n2. Cada desafio consumirá 120 de Lingfétide, e os desafios concluídos com sucesso concederão moedas do evento. \n3. Ao concluir uma fase, o recurso \"Reproduzir\" dessa fase será desbloqueado. Atenção: usar o recurso \"Reproduzir\" não concederá Taxa de Sincronização. \n4. Você pode usar a Ajuda dos Ex-Alunos para facilitar a conclusão das fases. \n\n<Title:Casa de Mouchette>\nExistem três lojas na \"Casa de Mouchette\", abrindo nos seguintes horários: \n \"Sala de Materiais\": Abre às 9:00 do dia 29 de dezembro. \n \"Sala de Sonhar\": Abre às 9:00 do dia 30 de dezembro. \n \"Sala de cultivo\": Abre às 9:00 do dia 31 de dezembro. \nVocê pode selecionar itens para compra direta nas lojas. \n\n<Title:Bônus do Evento>\n1. Guardiões do segredo que possuírem Corpos Despertos ou Rodas do destino específicos (não é necessário mobilizá-los) podem receber bônus de drop adicionais de \"Visão da Névoa\", \"Sonho da Névoa\" e \"Fonte\" da Névoa nas tarefas de fase de \"Eu perdido\", com os seguintes bônus específicos: \n Corpo Desperto \"Mouchette\": Despertar Espiritual 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%. \n Roda do destino SSR \"Carnificina até o fim do mundo\": Posição sobreposta 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%. \n Roda do destino SR \"Lanterna da razão\": Posição sobreposta 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%. \n2. Os \"Bônus do Evento\" de diferentes Corpos Despertos ou Rodas do destino são calculados de forma cumulativa. \n3. Vale ressaltar que as recompensas de primeira conclusão do desafio na dificuldade de loucura não serão afetadas pelos \"Bônus do Evento\". \n\n<Title:Enlace Multiversal>\n1. Durante o evento, o \"Enlace Multiversal: O Batismo de Prata e Sangue\" pode ser desbloqueado gratuitamente. \n2. Após o término do evento, o progresso de investigação de \"Enlace Multiversal: O Batismo de Prata e Sangue\" será mantido. Concluir a investigação de eventos que não foi concluída durante o período do evento ainda concederá recompensas de investigação consistentes com as do evento. Se o \"Enlace Multiversal: O Batismo de Prata e Sangue\" não foi desbloqueado durante o evento, ainda poderá ser desbloqueado após o término consumindo 3 \"Ponto de partida real\". \n3. Independentemente de ter sido durante o evento ou não, concluir o \"Enlace Multiversal: O Batismo de Prata e Sangue\" concederá a \"Ordem de chave: Vindo da Névoa\"."
  },
  Activity_122195_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_122196_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_122520_ActivityName = {
    Text = "Sombra da cidade chuvosa·clon"
  },
  Activity_122520_ActivityPlot = {
    Text = "Um encontro destinado espera na chuva úmida e nebulosa. Você conhece o nome dela e o rosto dela, e a voz dela ainda o embala em uma sensação de tranquilidade. \nMas lembre-se—apenas deuses e demônios são tão desesperados para satisfazer os desejos humanos. \nAdivinhe. Qual deles ela é?"
  },
  Activity_122520_ActivityStageEndContent = {
    Text = "O evento terminou. Agora você só pode participar do \"Tesouro da Bruxa\"."
  },
  Activity_122520_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\n1. Durante o evento, os Guardiões do segredo podem coletar moeda do evento através do modo de jogo por tempo limitado \"Loja da Bruxa\" e das \"Recompensas de Conquista\". A moeda do evento pode ser trocada no \"Tesouro da Bruxa\" por recompensas de itens, incluindo a Roda do destino SR exclusiva do evento \"Chapéu de Aba Larga da Bruxa\", Pedra Filosofal, Núcleo Imaculado, Núcleo de Lumen e muito mais. \n2. Durante o evento, o \"Registro da força-tarefa: Sombra da Cidade de Reni\" estará disponível gratuitamente, e concluir as conquistas do evento também concederá o avatar exclusivo do evento \"Por nome da Chave de Prata: Daffodil\"!\n\n<Title:Período do Evento>\n1. 12 de janeiro às 9:00 – 26 de janeiro às 9:00 (GMT+8), todo o conteúdo do evento estará disponível para participação. \n2. 26 de janeiro às 9:00 – 2 de fevereiro às 9:00 (GMT+8), apenas o \"Tesouro da Bruxa\" e as \"Recompensas de Conquista\" permanecerão disponíveis, enquanto os demais conteúdos terão sido encerrados e não poderão ser acessados. \n\n<Title:Loja da Bruxa>\n1. A \"Loja da Bruxa\" consiste em 5 fases, com uma fase sendo desbloqueada automaticamente a cada 2 dias. \n2. Cada desafio consumirá 120 pontos de Lingfétide, e os desafios concluídos com sucesso concederão moeda do evento. \n3. Após concluir uma fase, o recurso \"Reproduzir\" dessa fase será desbloqueado. Atenção: usar o recurso \"Reproduzir\" não concederá Taxa de Sincronização. \n4. Você pode usar a Ajuda dos Ex-Alunos para facilitar a conclusão das fases. \n\n<Title:Bônus do Evento>\n1. Guardiões do segredo que possuírem Corpos Despertos ou Rodas do destino específicos (não é necessário mobilizá-los) podem receber bônus de drop adicionais para recompensas de \"Crânio do Animal Pálido\", \"Crânio de Fera Sombria\" e \"Crânio do Animal Escarlate\" nas missões da \"Loja da Bruxa\", com os seguintes bônus específicos: \n Corpo Desperto \"Davendale\": Despertar 0/1/2/3 ou superior, bônus de 20%/30%/40%/50% \n Roda SSR \"Most Precious Collection\": Posição sobreposta 0/1/2/3 ou superior, bônus de 20%/30%/40%/50% \n Roda SR \"Chapéu de Aba Larga da Bruxa\": Posição sobreposta 0/1/2/3 ou superior, bônus de 20%/30%/40%/50% \n2. Os \"Bônus do Evento\" de diferentes Corpos Despertos ou Rodas do destino são calculados de forma cumulativa. \n3. Vale ressaltar que as recompensas de primeira conclusão do desafio na Dificuldade de Frenesi não serão afetadas pelos \"Bônus do Evento\". \n\n<Title:Tesouro da Bruxa>\n1. Existem três \"Tesouros da Bruxa\", com os seguintes horários de abertura: \n \"Itens de Alívio de Preocupações\": 12 de janeiro às 9:00 – 2 de fevereiro às 9:00. \n \"Tesouros Deslumbrantes\": 14 de janeiro às 9:00 – 2 de fevereiro às 9:00. \n \"Curiosidades Colecionáveis\": 16 de janeiro às 9:00 – 2 de fevereiro às 9:00. \n2. Cada troca consumirá 750 de \"Crânio do Animal Pálido\"/\"Crânio de Fera Sombria\"/\"Crânio do Animal Escarlate\", concedendo aleatoriamente cinco recompensas de itens do tesouro. \n3. As recompensas de itens de cada tesouro são divididas em \"Item Especial\" e \"Item comum\". Durante as redefinições, a quantidade restante das recompensas de itens especificados pode ser redefinida ao limite máximo, segundo as seguintes regras: \n(1) Para as primeiras duas redefinições: Quando não restarem mais \"Itens Especiais\", o Guardião do segredo pode optar por redefinir. Após a redefinição, as quantidades restantes tanto de \"Item Especial\" quanto de \"Item comum\" voltarão ao limite máximo; alternativamente, o Guardião do segredo pode optar por continuar trocando e, quando não restarem mais \"Itens comuns\", será obrigatório redefinir para prosseguir com as trocas. \n(2) A partir da terceira redefinição: Uma redefinição só poderá ser realizada quando não houver mais \"Itens comuns\" restantes, o que redefinirá a quantidade restante de \"Item comum\" ao limite máximo, enquanto os \"Itens Especiais\" não serão mais redefinidos. \n\n<Title:Registro da força-tarefa>\n1. Durante o evento, o \"Registro da força-tarefa: Sombra da Cidade de Reni\" estará disponível gratuitamente. \n2. Após o término do evento, o progresso de investigação do \"Registro da força-tarefa: Sombra da Cidade de Reni\" será mantido. Se o \"Registro da força-tarefa: Sombra da Cidade de Reni\" não foi desbloqueado durante o evento, ainda poderá ser desbloqueado após o término consumindo 7 \"Ponto de partida real\". \n3. Independentemente de ser durante o evento ou não, concluir o \"Registro da força-tarefa: Sombra da Cidade de Reni\" concederá a \"Chave: Verdadeira Face da Névoa Cinzenta\"."
  },
  Activity_122520_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_122521_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_122803_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_122803_ActivityPlot = {
    Text = "Após a compra, \"Mouchette\" pode ativar\n<BlueQuality: desenvolvimento da personalidade +4, desbloquear explosão superalimentada>"
  },
  Activity_122804_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_122804_ActivityPlot = {
    Text = "Após a compra, \"Mouchette\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_122827_ActivityName = {
    Text = "A Graça da Reprodução"
  },
  Activity_122827_ActivityTips = {
    Text = "<Title:Introdução>\n·Durante o evento, os Guardiões do Segredo podem coletar recompensas correspondentes em \"A Graça da Reprodução\" após completar os objetivos designados."
  },
  Activity_122827_BannerText = {
    Text = "Receba gratuitamente a Roupa Fantasma!"
  },
  Activity_123150_ActivityName = {
    Text = "Caçadora de Caveiras"
  },
  Activity_123150_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Caçadora de Crânios\", Guardiões do segredo podem usar equipes predefinidas pelo sistema que incluem Daffodil para experimentar níveis designados infinitamente.\nAo experimentar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não são permitidos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, os jogadores podem reivindicar recompensas de teste na interface do evento."
  },
  Activity_123151_ActivityName = {
    Text = "Senhor da Necrovia"
  },
  Activity_123151_ActivityTips = {
    Text = "<Title:Regras do Evento>\n· Durante o evento \"Senhor dos Ossos Enterrados\", os Guardiões do segredo podem usar equipes pré-definidas do sistema que incluem Doresain para experimentar níveis designados sem limite. \n· Durante a experiência nos níveis do evento, não é possível ajustar os Corpos Despertos na formação. \n<Title:Recompensas do Evento>\n· Após completar o desafio do nível pela primeira vez, é possível coletar recompensas de teste na interface do evento."
  },
  Activity_123152_ActivityName = {
    Text = "Apóstolo do Mar"
  },
  Activity_123152_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Apóstolo do Mar\", os Guardiões podem usar equipes predefinidas pelo sistema que incluem Miryam para experimentar níveis designados infinitamente.\nAo experimentar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não são permitidos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, os jogadores podem reivindicar recompensas de teste na interface do evento."
  },
  Activity_123322_ActivityName = {
    Text = "Jornada de Geada Prateada"
  },
  Activity_123322_ActivityTips = {
    Text = "<Title:Regras do evento>\n1. Após completar as missões designadas, os Guardiões do Segredo podem coletar recompensas na \"Jornada de Geada Prateada\".\n2. A \"Jornada de Geada Prateada\" terminará em 12 de janeiro às 9h (GMT+8).\n3. Após desbloquear o \"Arquivo Avançado\", você poderá receber recompensas extras ao completar as missões.\n4. Atenção: o \"Arquivo Avançado\" desbloqueado nesta atividade é válido apenas durante esta atividade. Por favor, guarde o seu consumo de forma sensata."
  },
  Activity_123322_BannerText = {
    Text = "Jornada Especial da Atividade por Tempo Limitado!"
  },
  Activity_123323_ActivityName = {
    Text = "Dança do Carneiro Dourado"
  },
  Activity_123323_ActivityTips = {
    Text = "<Title:Regras do Evento>\n1. Guardiões do segredo podem reivindicar recompensas em \"Dança do Carneiro Dourado\" após completar as tarefas designadas do diário.\n2. O evento \"Dança do Carneiro Dourado\" terminará em 26 de janeiro às 9:00 (GMT+8).\n3. Após desbloquear o \"Arquivo Avançado\", você pode reivindicar recompensas extras ao completar as tarefas.\n4. Atenção: O \"Arquivo Avançado\" desbloqueado neste evento é válido apenas durante este evento. Recomenda–se que os Guardiões do segredo consumam de forma sensata e racional."
  },
  Activity_123323_BannerText = {
    Text = "Jornada Especial da Atividade por Tempo Limitado!"
  },
  Activity_124049_ActivityName = {
    Text = "Cérebro Corrompido"
  },
  Activity_124049_ActivityTips = {
    Text = "<Title:Regras do evento>\n· Durante o evento \"Cérebro Corrompido\", os Guardiões do Segredo podem usar equipes predefinidas do sistema que incluem \"Fusão · Dor\" para experimentar infinitas vezes as fases designadas.\n· Durante a experiência das fases do evento, não é possível ajustar o Corpo Desperto na formação.\n<Title:Recompensas do evento>\n· Após completar o desafio da fase pela primeira vez, é possível receber recompensas de teste na interface do evento."
  },
  Activity_124050_ActivityName = {
    Text = "Apóstolo do Mar"
  },
  Activity_124050_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Apóstolo do Mar\", os Guardiões podem usar equipes predefinidas pelo sistema que incluem Miryam para experimentar níveis designados infinitamente.\nAo experimentar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não são permitidos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, os jogadores podem reivindicar recompensas de teste na interface do evento."
  },
  Activity_124052_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_124053_ActivityName = {
    Text = "Rainha de Espinhos"
  },
  Activity_124053_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Rainha de Espinhos\", Guardiões do segredo podem usar equipes predefinidas pelo sistema que incluem Wanda para experimentar níveis designados infinitamente.\nAo experimentar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não são permitidos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, os jogadores podem reivindicar recompensas de teste na interface do evento."
  },
  Activity_124800_ActivityName = {
    Text = "Turno inverso"
  },
  Activity_124801_ActivityName = {
    Text = "Inversão de fase"
  },
  Activity_124801_ActivityPlot = {
    Text = "\"Vou fazer com que todas as pessoas joguem Carta do Curso do Mundo!\"\nUm visitante de outras dimensões entrou acidentalmente no espaço de duelos da Traphase e o transformou em algo completamente diferente do original.\nPara reverter novamente o espaço, guardiões de diferentes dimensões decidirão quem é o mais forte e lançarão um desafio a esse visitante."
  },
  Activity_124801_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\n1. Durante o evento, os Guardiões do segredo podem participar da \"Fase de Duelo\" para concluir objetivos em \"Recompensas de Conquistas\" e resgatar \"bolotas mágicas\".\n2. As \"bolotas mágicas\" podem ser usadas para resgatar recompensas abundantes em \"Maravilhas do Turno\", incluindo o avatar exclusivo do evento \"Turno inverso: Carta do Mundo\", 10 gestos exclusivos do evento, bem como \"Sonho fragmentado\", \"Sonhos Residuais das Estrelas\" e muito mais.\n3. Durante o evento, \"Conexão Multidimensional: Turno inverso\" estará disponível gratuitamente!\n4. Durante o evento, para os Guardiões do segredo que concluíram \"Conexão Multidimensional: Turno inverso: Convidado de Outro Mundo\", o plano de fundo de batalha da \"Fase de Duelo\" será temporariamente substituído por \"Turno inverso: Paisagem Mental\".\n\n<Title: Recompensas de Conquistas>\n1. \"Recompensas de Conquistas\" inclui \"Prova Arcana\", \"Prova de Honra\" e \"Prova do Limiar\". Os Guardiões do segredo podem concluir os objetivos das conquistas para resgatar \"bolotas mágicas\".\n2. Nas conquistas de \"Prova Arcana\", a cada 3 Corpos Despertos inimigos derrotados ganha-se 10 \"bolotas mágicas\", até 50 vezes. A cada 6 Fúrias Explosivas disparadas ganha-se 10 \"bolotas mágicas\", até 50 vezes. A cada 20 Cartas disparadas ganha-se 10 \"bolotas mágicas\", até 50 vezes.\n3. Corpos Despertos, Rodas do Destino e Ordens de Chave desbloqueados temporariamente por meio do Tema principal contarão normalmente para as contagens de vitórias e de cartas disparadas.\n\n<Title: Maravilhas do Turno>\n1. Os Guardiões do segredo podem acumular \"bolotas mágicas\" para resgatar as recompensas correspondentes. Acumular 3.600 \"bolotas mágicas\" desbloqueia todas as recompensas principais, e acumular 6.000 \"bolotas mágicas\" desbloqueia todas as recompensas!\n2. Concluir \"Turno inverso: Convidado de Outro Mundo\" desbloqueia as recompensas de 100 a 900 \"bolotas mágicas\" acumuladas, e concluir \"Turno inverso: O momento de reversão de tudo\" desbloqueia as recompensas de 1.000 a 6.000 \"bolotas mágicas\" acumuladas.\n\n<Title: Conexão Multidimensional>\n1. Durante o evento, \"Conexão Multidimensional: Turno inverso\" estará disponível gratuitamente.\n2. Após o término do evento, o progresso da investigação de \"Conexão Multidimensional: Turno inverso\" será mantido. Se \"Conexão Multidimensional: Turno inverso\" não tiver sido desbloqueada durante o evento, ela ainda poderá ser desbloqueada após o término do evento gastando \"Ponto de partida real\" *3.\n3. Independentemente de ser durante o período do evento ou não, concluir \"Conexão Multidimensional: Turno inverso\" concederá a \"Ordem de chave: A porta da taverna\".\n\n<Title:Duração do Evento>\nEste evento está disponível apenas de 16 de março, às 9:00, a 30 de março, às 9:00 (GMT+8). O evento termina após as 9:00 do dia 30 de março (GMT+8). Guardiões do segredo, lembrem-se de resgatar suas recompensas em \"Maravilhas do Turno\""
  },
  Activity_124801_BannerText = {
    Text = "Evento Especial por Tempo Limitado!"
  },
  Activity_124801_UnlockConditionExplanation = {
    Text = "Concluir \"Faded Legacy\" 3-2: Normal para desbloquear"
  },
  Activity_124834_ActivityName = {
    Text = "Em Nome da Névoa"
  },
  Activity_124834_ActivityPlot = {
    Text = "Véspera do Esquecimento × Sequência da Névoa\nConvite Especial de Colaboração\n\"Meu nome é Mouchette, investigadora de... Ah, é verdade, não sou mais a vanguarda do Grupo de Investigação. Deixe-me me reapresentar—sou Mouchette, apenas uma garota doce e fofa.\""
  },
  Activity_124834_ActivityTips = {
    Text = "<Title:Regras do Evento>\nConclua o Capítulo Esquecido Cap. 1 \"Segredos do Leste\" durante o evento \"Em Nome da Névoa\" para reivindicar o novo Corpo Desperto SSR Limitado \"Mouchette\" gratuitamente!\nDa 2ª à 16ª vez obtendo o mesmo Corpo Desperto SSR, cada um será convertido em 1 Fragmento de Corpo Desperto correspondente e 50 sedimentos fundamentais; a partir da 17ª vez em diante, o Corpo Desperto SSR limitado será convertido em 2 Fragmentos de núcleo espiritual essenciais, 6 Fragmentos de núcleo espiritual e 250 sedimentos fundamentais."
  },
  Activity_124834_BannerText = {
    Text = "Corpo Desperto Limitado Grátis"
  },
  Activity_124981_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_124982_ActivityName = {
    Text = "Paciente esquizofrênico·Caos"
  },
  Activity_124982_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Paciente esquizofrênico·Caos\", os Guardiões podem usar equipes predefinidas pelo sistema contendo \"24\" para experimentar níveis designados um número ilimitado de vezes.\nAo jogar os níveis do evento, ajustes no Corpo Desperto na formação da equipe não podem ser feitos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio de um nível pela primeira vez, você pode reivindicar recompensas de demonstração na interface do evento."
  },
  Activity_124983_ActivityName = {
    Text = "Paciente esquizofrênico · Carne e sangue"
  },
  Activity_124983_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Paciente esquizofrênico · Carne e sangue\", Guardiões do segredo podem usar equipes predefinidas pelo sistema que incluem \"24\" para experimentar níveis designados infinitamente.\nAo experimentar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não são permitidos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, os jogadores podem reivindicar recompensas de teste na interface do evento."
  },
  Activity_124984_ActivityName = {
    Text = "Poema Sem Nome"
  },
  Activity_124984_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Poema Sem Nome\", os Guardiões podem usar equipes predefinidas pelo sistema que incluem Horla para experimentar níveis designados infinitamente.\nAo experimentar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não são permitidos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, os jogadores podem reivindicar recompensas de demonstração na interface do evento."
  },
  Activity_124985_ActivityName = {
    Text = "Paciente esquizofrênico·mar profundo"
  },
  Activity_124985_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Paciente esquizofrênico·mar profundo\", Guardiões do segredo podem usar equipes predefinidas pelo sistema que incluem \"24\" para experimentar níveis designados um número ilimitado de vezes.\nAo jogar os níveis do evento, ajustes no Corpo Desperto na formação da equipe não podem ser feitos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, você pode reivindicar recompensas de teste na interface do evento."
  },
  Activity_124986_ActivityName = {
    Text = "Paciente esquizofrênico·Ultra"
  },
  Activity_124986_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Paciente Fragmentado · Dimensão\", os Guardiões podem usar equipes predefinidas pelo sistema que incluem \"24\" para experimentar níveis designados infinitamente.\nAo experimentar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não são permitidos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, os jogadores podem reivindicar recompensas de teste na interface do evento."
  },
  Activity_124987_ActivityName = {
    Text = "Cura múltipla: Réplica"
  },
  Activity_124987_ActivityPlot = {
    Text = "Histeria. Chame de mania, chame de destruição da mente; nesta era, o diagnóstico é uma sentença de morte. Felizmente, os cientistas e investigadores da Misaq são possuídos por uma loucura própria: estão determinados a conquistar esse terror."
  },
  Activity_124987_ActivityStageEndContent = {
    Text = "O evento foi encerrado. Atualmente, apenas \"Análise de personalidade\" está disponível."
  },
  Activity_124987_ActivityTips = {
    Text = "<Title:Introdução ao Evento>\n1. Durante o evento, os Guardiões do Segredo podem coletar a moeda do evento \"Quebra-Cabeça da Memória\" através dos modos de jogo temporários \"Código de memória\", \"Acumulação Maníaca\" e \"Recompensa de Conquista\". \"Quebra-Cabeça da Memória\" pode ser usado para comprar itens na \"Análise de personalidade\", incluindo a Roda do Destino SR exclusiva do evento \"Determinação do Bacalhau Prateado\", Núcleo de Lumen, Núcleo Imaculado, entre outros. \n2. Durante o evento, \"Registro da força-tarefa: Fissão Tranquila\" será desbloqueado gratuitamente por tempo limitado. Completar conquistas do evento também concede o avatar exclusivo do evento \"Por nome da Chave de prata: '24'\"!\n\n<Title:Tempo do Evento>\n1. 23 de fevereiro às 9:00 - 9 de março às 9:00 (GMT+8), todos os modos de jogo estão disponíveis. \n2. 9 de março às 9:00 - 16 de março às 9:00 (GMT+8), apenas \"Análise de personalidade\" e Recompensa de Conquista estão disponíveis. \n\n<Title:Código de memória>\n1. \"Código de memória\" contém 5 fases, que serão desbloqueadas automaticamente a cada 2 dias. \n2. Cada desafio consumirá 120 pontos de Lingfétide, e um desafio bem-sucedido concederá a moeda do evento. \n3. Após completar a fase, a função de \"Reprodução\" daquela fase será desbloqueada. Observe: ao usar a função \"Reprodução\", a Taxa de Sincronização não será obtida. \n4. Você pode usar a ajuda da associação de ex-alunos e a \"Resonância: Síndrome Dissociativa\" para facilitar a passagem das fases. \n\n<Title:Aumento Racional>\n1. Os Guardiões do Segredo que possuem corpos despertos ou rodas do destino específicas (não é necessário estar em batalha) podem fazer com que o \"Quebra-Cabeça da Memória\" na recompensa das fases de \"Código de memória\" tenha um aumento extra na queda, conforme os detalhes a seguir: \n Corpo Desperto \"24\": Despertar Espiritual 0/1/2/3 ou mais, aumento de 20%/30%/40%/50%. \n Roda do Destino SSR \"Restituição do corpo deformado\": Nível de empilhamento 0/1/2/3 ou mais, aumento de 20%/30%/40%/50%. \n Roda do Destino SR \"Determinação do Bacalhau Prateado\": Nível de empilhamento 0/1/2/3 ou mais, aumento de 20%/30%/40%/50%. \n2. O \"Aumento Racional\" de diferentes corpos despertos ou rodas do destino será calculado de forma acumulativa. \n3. Notavelmente, a recompensa do desafio de primeira conclusão na dificuldade de loucura não será afetada pelo \"Aumento Racional\". \n\n<Title:Resonância: Síndrome Dissociativa>\n1. Os Guardiões do Segredo podem obter \"Coração dividido\" ao completar conquistas do evento. \n2. Consumindo \"Coração dividido\" para ativar a \"Resonância: Síndrome Dissociativa\", você pode obter os seguintes aumentos: \n(1) Fortalecer os Guardiões do Segredo nos modos de jogo \"Código de memória\" e \"Registro da força-tarefa: Fissão Tranquila\", tornando os desafios mais fáceis. \n(2) Aumentar as recompensas obtidas após completar os desafios de \"Código de memória\". \n(3) Ativar o modo de jogo \"Acumulação Maníaca\". \n\n<Title: Acumulação Maníaca>\n1. Após ativar a ressonância \"Diagnóstico: Esquizofrenia\", você receberá automaticamente 60 \"Puzzle de Memória α\" a cada hora, com um máximo de 25 horas de armazenamento. \n2. Após ativar a ressonância \"Conhecimento harmonizado\", você receberá automaticamente 30 \"Puzzle de Memória β\" a cada hora, com um máximo de 25 horas de armazenamento. \n\n<Title:Registro da força-tarefa>\n1. Durante o evento, \"Registro da força-tarefa: Fissão Tranquila\" pode ser desbloqueado gratuitamente. \n2. Após o término do evento, o progresso da investigação de \"Registro da força-tarefa: Fissão Tranquila\" será mantido, e completar eventos de investigação não concluídos durante o evento também concederá recompensas de investigação consistentes com as do evento. Se \"Registro da força-tarefa: Fissão Tranquila\" não foi desbloqueado durante o evento, ainda será possível desbloqueá-lo consumindo \"Ponto de partida real\" *7 após o término do evento. \n3. Independentemente de estar durante o evento ou não, após concluir \"Registro da força-tarefa: Fissão Tranquila\", você receberá a \"Ordem de Chave: Tudo dela\". \n\n<Title:Compensação de Réplica>\n1. Os Guardiões do Segredo que já desbloquearam \"Registro da força-tarefa: Fissão Tranquila\" receberão uma compensação de 700 \"Puzzle de Memória α\" ao desbloqueá-lo novamente durante este evento de réplica. \n2. Os Guardiões do Segredo que já obtiveram o avatar exclusivo do evento \"Por nome da Chave de prata: '24'\" receberão automaticamente 1 \"Convite do Incorpóreo\" ao obtê-lo novamente. \n3. Os Guardiões do Segredo que já obtiveram o material de ativação da ressonância \"Coração dividido\" receberão automaticamente 5000 \"Cupom de ouro rosa\" por cada \"Coração dividido\" extra obtido. \n"
  },
  Activity_124987_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_124988_ActivityName = {
    Text = "Ceifadora de Almas"
  },
  Activity_124988_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Ceifadora de Almas\", os Guardiões podem usar equipes predefinidas pelo sistema que incluem Helot: Catena para experimentar níveis designados infinitamente.\nAo experimentar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não são permitidos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, os jogadores podem reivindicar recompensas de demonstração na interface do evento."
  },
  Activity_125364_ActivityName = {
    Text = "Histórias antigas da Cidade do Mar"
  },
  Activity_125364_ActivityPlot = {
    Text = "Poder, luxúria e decadência dourada. Nas profundezas da mansão, sobre a mesa de oferendas coberta de corpos sem vida, o ser ancestral lentamente abriu Seus olhos.\nAh, mas esta não é uma história aterrorizante. Ela \"ama\" você, Ela irá \"proteger\" você para sempre... Ela pretende conceder todo o \"melhor\" a você."
  },
  Activity_125364_ActivityStageEndContent = {
    Text = "O evento terminou. Atualmente, apenas \"Casa abandonada\" está disponível."
  },
  Activity_125364_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\n1. Durante o evento, os Guardiões do segredo podem coletar a moeda do evento \"Doce de Pêra\" através do modo de jogo por tempo limitado \"Senhora Misteriosa Sem Forma\" e das \"Recompensas de Conquista\". O \"Doce de Pêra\" pode ser trocado por recompensas na \"Casa abandonada\", incluindo a Roda do destino SR exclusiva do evento \"Isca de Magnolia\", Núcleo de Lumen, Núcleo Imaculado, Fragmentos de Pedra Sábia, Cristal de Mimese e muito mais.\n\n<Title:Senhora Misteriosa Sem Forma>\n1. \"Senhora Misteriosa Sem Forma\" consiste em 9 fases de materiais que podem ser enfrentadas diretamente sem exploração, com uma fase abrindo a cada dia.\n2. Cada desafio consumirá 120 de Lingfétide, e os desafios concluídos com sucesso concederão materiais de aprimoramento e moeda do evento.\n3. Após concluir uma fase, o recurso \"Reproduzir\" dessa fase será desbloqueado. Atenção: usar o recurso \"Reproduzir\" não concederá Taxa de Sincronização.\n4. Você pode usar a Ajuda dos Ex-Alunos para facilitar a conclusão das fases.\n\n<Title:Bônus do Evento>\n1. Guardiões do segredo que possuírem Corpos Despertos ou Rodas do destino específicos (não é necessário mobilizá-los) podem receber bônus de drop adicionais de \"Doce de Pêra\" nas tarefas de fase de \"Senhora Misteriosa Sem Forma\" (incluindo Reproduzir). Os bônus específicos são os seguintes: \n Corpo Desperto \"Xu\": Despertar Espiritual 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\n Roda do destino SSR \"Franzir a testa em vão\": Posição sobreposta 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\n Roda do destino SR \"Isca de Magnolia\": Posição sobreposta 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\n2. Os \"Bônus do Evento\" de diferentes Corpos Despertos ou Rodas do destino serão calculados de forma cumulativa.\n3. Vale ressaltar que as recompensas de primeira conclusão de desafio na dificuldade de loucura não serão afetadas pelos bônus mencionados acima. \n\n<Title:Casa abandonada>\n1. Cada \"Oferenda\" consumirá 750 de \"Doce de Pêra\" e concederá aleatoriamente cinco recompensas de itens da \"Casa abandonada\". \n2. As recompensas de itens da \"Casa abandonada\" são divididas em \"Item Especial\" e \"Item comum\". Ao redefinir, a quantidade restante de recompensas de itens especiais pode ser redefinida ao limite, com as seguintes regras específicas: \n(1) Para as primeiras 5 redefinições: Quando não restarem mais \"Itens Especiais\", os Guardiões do segredo podem optar por redefinir, o que restaurará as quantidades restantes de \"Item Especial\" e \"Item comum\" ao limite; os Guardiões do segredo também podem optar por continuar trocando e, quando não restarem mais \"Itens comuns\", será obrigatório realizar uma redefinição para prosseguir com as trocas. \n(2) A partir da 6ª redefinição: Uma redefinição só poderá ser realizada quando não houver mais \"Itens comuns\" restantes, e ela restaurará a quantidade restante de \"Item comum\" ao limite, enquanto os \"Itens Especiais\" não serão mais redefinidos. \n\n<Title:Navegação na consciência>\n1. Durante o evento, \"Conversa à sombra do leque\" pode ser desbloqueada gratuitamente.\n2. Após o término do evento, o progresso de investigação de \"Conversa à sombra do leque\" será mantido. Concluir quaisquer investigações de eventos que não foram finalizadas durante o evento ainda concederá as mesmas recompensas de investigação do período do evento. Caso \"Conversa à sombra do leque\" não tenha sido desbloqueada durante o evento, ainda poderá ser desbloqueada após o término consumindo \"Ponto de partida real\" *3.\n3. Independentemente de ter sido durante o evento ou não, concluir \"Navegação na consciência: Conversa à sombra do leque\" concederá a \"Ordem de chave: Memórias da mansão\".\n\n<Title:Período do Evento>\n1. De 26 de janeiro às 9:00 a 9 de fevereiro às 9:00 (GMT+8), todo o conteúdo da visão geral do evento estará disponível para participação. \n2. De 9 de fevereiro às 9:00 a 16 de fevereiro às 9:00 (GMT+8), apenas a \"Casa abandonada\" e as \"Recompensas de Conquista\" permanecerão, com todo o restante finalizado e indisponível para participação. \n3. Após 16 de fevereiro às 9:00 (GMT+8), qualquer \"Doce de Pêra\" não trocado será convertido a uma taxa de 40 \"Cupom de ouro rosa\". Verifique sua caixa de correio para resgatá-los a tempo."
  },
  Activity_125364_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_125366_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_125366_ActivityPlot = {
    Text = "Após a compra, \"Xu\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4, Desbloquear Fúria Explosiva Sobrecarregada>"
  },
  Activity_125367_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_125368_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_125368_ActivityPlot = {
    Text = "Após a compra, \"Xu\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_126275_ActivityName = {
    Text = "Tecelão Aprisionado"
  },
  Activity_126275_ActivityPlot = {
    Text = "A roda gira suavemente, fiando através das eras sem cessar. Dance ao longo dos filamentos prateados, ó Grande Tecelã. Pois o destino é o palco do qual nunca poderás fugir.\nJuíza. Redentora. Senhora. Cativa...\nDesde o momento em que pisaste nestas tábuas, o papel que haverias de Disparar já não era teu para escolher."
  },
  Activity_126275_ActivityStageEndContent = {
    Text = "O evento terminou. Atualmente, apenas a \"Loja de Presentes do Teatro\" está disponível."
  },
  Activity_126275_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\nDurante o evento, os Guardiões do segredo podem coletar a moeda do evento \"Bilhete de assento em veludo\" através das jogabilidades por tempo limitado \"Palco da Marionete\" e \"Conquistas\". O \"Bilhete de assento em veludo\" pode ser trocado por recompensas na \"Loja de Presentes do Teatro,\" incluindo a exclusiva Roda do destino SR \"Roda de fiar do destino,\" Núcleo do Vazio, Núcleo Imaculado, Fragmentos de Pedra Sábia, Cristal de Mimese e mais.\n\n<Title:Palco da Marionete>\n1. O \"Palco da Marionete\" contém 5 fases, com 1 fase desbloqueada a cada 2 dias.\n2. Cada desafio custa \"Lingfétide\" × 120. Completar um desafio com sucesso recompensa materiais de cultivo e moeda do evento.\n3. Após completar uma fase, a função \"Recriar\" dessa fase é desbloqueada. Atenção: a Taxa de Sincronização não pode ser obtida ao usar a função \"Recriar\".\n4. Você pode usar o Apoio de batalha de Colegas para ajudá-lo a completar as fases mais facilmente.\n\n<Title:Bônus do Evento>\n1. Guardiões do segredo que possuírem Corpos Despertos ou Rodas do destino específicos (não é necessário que estejam posicionados) podem obter bônus adicionais de drop de \"Bilhete de assento em veludo\" nas recompensas de missão de fase do \"Palco da Marionete\" (incluindo Recriar). Os bônus específicos são os seguintes:\n·Corpo Desperto \"Arachne\": Despertar Espiritual 0/1/2/3 ou acima, bônus 20%/30%/40%/50%\n·Roda do destino SSR \"Rede da Tecelagem Eterna\": Nível de empilhamento 0/1/2/3 ou acima, bônus 20%/30%/40%/50%\n·Roda do destino SR \"Roda de fiar do destino\": Nível de empilhamento 0/1/2/3 ou acima, bônus 20%/30%/40%/50%\n2. O \"Bônus do Evento\" de diferentes Corpos Despertos ou Rodas do destino é calculado de forma acumulativa.\n3. Em particular, as recompensas de primeira conclusão dos desafios de dificuldade de loucura não são afetadas pelos bônus acima.\n\n<Title: Loja de Presentes do Teatro>\n1. Cada \"Troca de Presentes\" custa 750 \"Bilhete de assento em veludo\" e concede aleatoriamente cinco recompensas de itens da \"Loja de Presentes do Teatro\".\n2. As recompensas de itens na \"Loja de Presentes do Teatro\" são divididas em \"Item Especial\" e \"Item comum\". Um retroceder pode restaurar a quantidade restante das recompensas de Item Especial ao máximo. As regras específicas são as seguintes:\n(1) Primeiros 5 Retroceder: Quando os \"Item Especial\" não tiverem quantidade restante, os Guardiões do segredo podem optar por retroceder, o que redefinirá as quantidades restantes tanto dos \"Item Especial\" quanto dos \"Item comum\" ao limite; ou podem optar por continuar trocando. Quando os \"Item comum\" também não tiverem quantidade restante, é necessário realizar um retroceder para continuar trocando.\n(2) A partir do 6º Retroceder: O retroceder só pode ser realizado quando os \"Item comum\" não tiverem quantidade restante. O retroceder restaurará a quantidade restante dos \"Item comum\" ao limite, enquanto os \"Item Especial\" não serão mais redefinidos.\n\n<Title:Duração do Evento>\n1. 20 de abril, 9:00 – 18 de maio, 9:00 (GMT+8): Todas as jogabilidades do evento estão disponíveis.\n2. 4 de maio, 9:00 – 11 de maio, 9:00 (GMT+8): Apenas \"Loja de Presentes do Teatro\" e \"Conquistas\" estão disponíveis.\n3. Após 11 de maio, 9:00 (GMT+8): Quaisquer \"Bilhete de assento em veludo\" restantes não resgatados serão convertidos a uma taxa de \"Cupom de ouro rosa\" × 40 por bilhete. Lembre-se de verificar suas recompensas."
  },
  Activity_126275_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_126365_ActivityName = {
    Text = "Crônica do Destino"
  },
  Activity_126365_ActivityTips = {
    Text = "Regras do evento:\n1. Os Guardiões do Segredo que completarem as tarefas designadas poderão coletar recompensas em \"Arquivos Destinados\".\n2. As tarefas são agrupadas, com um grupo sendo desbloqueado diariamente após o início do evento.\n3. Após liberar o \"Arquivo de Peregrinação\", será possível coletar recompensas extras após completar as tarefas.\n4. Atenção: o \"Arquivo Avançado\" desbloqueado neste evento só é válido durante este evento de Arquivos."
  },
  Activity_126366_ActivityName = {
    Text = "Oferta Memorial de Jornada: Capítulo das Estrelas V"
  },
  Activity_126366_ActivityPlot = {
    Text = "Um pedaço de memória selado e arquivado, uma jornada registrada no passado. Em momentos de lembrança, não se esqueça de oferecer sua reverente Visita."
  },
  Activity_126492_ActivityName = {
    Text = "Antologia de Antigos Reinos"
  },
  Activity_126492_ActivityTips = {
    Text = "<Title: Antologia de Antigos Reinos>\n· Esta jornada por tempo limitado inclui 8 pacotes, dos quais o primeiro pode ser coletado gratuitamente, e os pacotes 2-8 precisam ser comprados para serem coletados após a compra da \"Antologia de Antigos Reinos\".\n· Após comprar a \"Antologia de Antigos Reinos\", você pode imediatamente coletar a recompensa do 2º pacote; os pacotes subsequentes precisam esperar um certo tempo antes de serem coletados.\n· Se a \"Antologia de Antigos Reinos\" for comprada antes de 26 de janeiro às 9:00, você também receberá recompensas adicionais: ícone exclusivo \"Forma Verdadeira do Leque\" e \"Convite do Incorpóreo\" ×10! Após 26 de janeiro às 9:00, não haverá recompensas exclusivas por tempo limitado ao comprar.\n· Após a compra, a duração desta jornada por tempo limitado se tornará permanente, e o evento será encerrado no dia seguinte após a coleta de todos os pacotes.\n· A compra da \"Antologia de Antigos Reinos\" tem um limite de tempo; após o prazo, não será mais possível comprar. Por favor, os Guardiões do Segredo devem considerar a compra até 23 de fevereiro às 9:00."
  },
  Activity_126492_BannerText = {
    Text = "Jornada Especial da Atividade por Tempo Limitado!"
  },
  Activity_129488_ActivityName = {
    Text = "Trem de Alegria Acelerado"
  },
  Activity_129488_ActivityPlot = {
    Text = "No trem, gritos irritados ecoavam continuamente da sala de luxo. \n \"Salvador, o terceiro vagão precisa de ajuda!\" \n \"Wanda, mande os inimigos que você controla para a parte de trás do trem, eles estão se aproximando!\" \n \"Ryker! Não flerte mais! Venha espantar o cara do meu lado da janela!\" \n Enquanto você, atolado nas preocupações da cabine de luxo, não percebeu que uma pequena figura já havia se infiltrado em seu bolso. \n \"Hehe, realmente é assim que fica interessante.\" \n \"Capturei uma boa imagem~ Então, a próxima — é hora da ajudante pequena 'N' aparecer~\""
  },
  Activity_129488_ActivityTips = {
    Text = "<Title:Introdução ao Evento>\nDurante o evento, os guardiões podem obter recompensas limitadas e ricas através da \"Marca de trilho longo\". Após o término do evento, as recompensas na \"Marca de trilho longo\" não poderão mais ser recebidas, por favor, guardiões, reivindiquem as recompensas limitadas a tempo.\nDurante o evento, participar da \"Partida do Trem\" resultará em compensação de nível: no grupo de investigação, os corpos despertos com nível abaixo de 60, nível de habilidade abaixo de 5, \"Sinais Loucos\" abaixo de 6 ou \"Adaptabilidade de forma espiritual\" abaixo de 5 serão compensados para esses mínimos nesta desafio. Se o nível do guardião for inferior a 60, será compensado para 60 durante este desafio.\n\n<Title:Registro da força-tarefa>\nDurante o evento, o \"Registro da força-tarefa: Trem em direção ao Festival de Qisui\" estará disponível gratuitamente.\nApós o término do evento, o progresso da investigação será mantido. Se o \"Trem em direção ao Festival de Qisui\" não for desbloqueado durante o evento, ainda será possível desbloqueá-lo após o término do evento consumindo \"Ponto de partida real\"*7.\nIndependentemente de estar ou não durante o evento, após concluir o \"Trem em direção ao Festival de Qisui\", será possível obter a \"Ordem de chave: Fogos de Artifício de Fim de Ano\".\n<Title:Trem de Alegria Acelerado>\nO \"Trem de Alegria Acelerado\" é um modo de desafio contínuo baseado nas regras do \"Capítulo das Estrelas\". Os guardiões enfrentarão continuamente os chefes finais que apareceram em várias ações de investigação em encontros aleatórios e dinâmicos!\nNo modo de jogo, o limite de posse de criação pode ser aumentado para até 36.\nDurante o desafio, é possível possuir e fortalecer simultaneamente 3 poderosos efeitos de \"Ressonância\" em ações de investigação.\nCada vez que o corpo de Gnosis de Emergência for usado, você ganhará 20% menos Pontos de Convidados VIP neste desafio; os guardiões devem planejar suas estratégias de ação com mais cautela.\nÉ permitido sair do jogo a qualquer momento e manter o progresso, mas o estado da equipe não será atualizado em sincronia com as mudanças externas de desenvolvimento. O progresso será mantido por no máximo 7 dias após o último desafio; se não houver continuidade no desafio durante o período de retenção, será considerado desistência do desafio e o progresso não será mais mantido.\n\n<Title:Lista VIP>\n1. Durante o evento, os registros na \"Lista VIP\" serão mantidos, e serão redefinidos de acordo com o ciclo da Atividade escolar após o término do evento.\n2. A \"Lista VIP\" registrará os guardiões que tiveram excelente desempenho nos desafios. Os guardiões que desafiarem uma vez durante cada período de Atividade escolar e obtiverem \"Pontos de Convidados VIP\" com sucesso serão incluídos na \"Lista VIP\".\n3. A classificação na \"Lista VIP\" será baseada no máximo de \"Pontos de Convidados VIP\" obtidos em um único desafio e no número mínimo de \"Turnos\" usados. É possível refazer desafios para melhorar a classificação.\n\n<Title:Tempo do Evento>\n1. 9 de fevereiro às 9:00 - 9 de março às 9:00 (GMT+8), todo o conteúdo do evento estará aberto para participação.\n2. Após 9 de março às 9:00 (GMT+8), o evento será arquivado no \"Fliperama\", e as recompensas na \"Marca de trilho longo\" não poderão mais ser recebidas."
  },
  Activity_129488_BannerText = {
    Text = "Evento especial de nova jogabilidade iniciado!"
  },
  Activity_129508_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_129509_ActivityName = {
    Text = "Asas de boa sorte do início do ano"
  },
  Activity_129509_ActivityTips = {
    Text = "Regras do evento:\n1. Após fazer login diariamente, os Guardiões do Segredo podem coletar recompensas do \"Luz do Novo Ano\".\n2. As recompensas serão desbloqueadas conforme o login acumulado, e o check-in diário será atualizado às 9h (GMT+8)."
  },
  Activity_129509_BannerText = {
    Text = "Check-in para receber Núcleos de Prata e muitas recompensas"
  },
  Activity_129705_ActivityName = {
    Text = "Senhor da Chama Explosiva"
  },
  Activity_129705_ActivityTips = {
    Text = "<Title:Regras do Evento>\n· Durante o evento \"Senhor da Chama Explosiva\", os Guardiões do Segredo podem usar equipes pré-definidas que incluem Katie Gula para experimentar os níveis designados sem limites. \n· Ao experimentar os níveis do evento, não é possível ajustar o Corpo Desperto na formação. \n<Title:Recompensas do Evento>\n· Após completar o desafio do nível pela primeira vez, é possível receber recompensas de teste na interface do evento."
  },
  Activity_129706_ActivityName = {
    Text = "Bispo da Misericórdia"
  },
  Activity_129706_ActivityTips = {
    Text = "<Title:Regras do Evento>\n Durante o evento \"Bispo da Misericórdia\", os Guardiões do segredo podem usar a formação predefinida do sistema que inclui Salvador para experimentar fases designadas um número ilimitado de vezes.\nAo experimentar as fases do evento, os Corpos Despertos na formação não podem ser ajustados. \n<Title:Recompensas do Evento>\n Após completar o desafio da fase pela primeira vez, você pode reivindicar as recompensas de teste na interface do evento."
  },
  Activity_130174_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_130175_ActivityName = {
    Text = "renascimento de cabeça para baixo"
  },
  Activity_130175_ActivityPlot = {
    Text = "O mundo é solitário demais, o mundo é desolado demais. Por favor, ouça, por favor, testemunhe.\nCarne gritante espera através do longo silêncio, esperando que dentes-de-leão floresçam no deserto.\nEntão será preenchido com amor radiante, e receberá novo nascido curado mais uma vez."
  },
  Activity_130175_ActivityStageEndContent = {
    Text = "O evento foi Concluído. Atualmente, apenas o \"Jardim de Dentes-de-Leão\" está disponível."
  },
  Activity_130175_ActivityTips = {
    Text = "<Title:Introdução da atividade>\n1, Durante a atividade, os Guardiões podem coletar as moedas de atividade \"Pó de Escama Pálida\",\"Pó de Escama Vermelha\" e \"Pó de Escama Brilhante\" através da atividade de jogo por tempo limitado \"Notas da câmara escura\" e das \"Recompensas de conquista\", e trocá-las no \"Jardim de Dentes-de-Leão\" por itens, incluindo a Roda do destino SR limitada \"Conto de fadas na lama\", Núcleo de Lumen, Núcleo Imaculado, entre outros.\n2, Durante a atividade,\"Conexão multidimensional: Sementes esquecidas de amor\" estará disponível para desbloqueio gratuito por tempo limitado, e completar as conquistas da atividade também permitirá obter o avatar limitado da atividade \"Por nome da Chave de Prata: Saya\"!\n\n<Title:Período da atividade>\n1, 30 de maio às 9:00 - 24 de agosto às 9:00(GMT+8), todas as atividades de jogo estarão disponíveis para participação.\n2, 24 de agosto às 9:00 - 31 de agosto às 9:00(GMT+8), apenas o \"Jardim de Dentes-de-Leão\" e as recompensas de conquista estarão disponíveis.\n\n<Title:Notas da câmara escura>\n1,\"Notas da câmara escura\" contém 7 fases, sendo 1 desbloqueada automaticamente por dia.\n2, Cada desafio consumirá\"Lingfétide\" × 120, e o sucesso no desafio renderá moedas de atividade.\n3, Após concluir uma fase, a função \"Recriar\" dessa fase será desbloqueada. Atenção: ao usar a função \"Recriar\", não será possível obter Taxa de Sincronização.\n4, Você pode usar o Apoio de batalha da associação de ex-alunos para ajudá-lo a passar pelas fases com mais facilidade.\n\n<Title: Jardim de Dentes-de-Leão>\n1, O \"Jardim de Dentes-de-Leão\" possui três lojas, com os seguintes horários de abertura:\n·\"Jardim de Cultivo\": abre às 9h do dia 30 de maio.\n·\"Jardim em Crescimento\": abre às 9h do dia 31 de maio.\n·\"Jardim em Flor\": abre às 9h do dia 1 de junho.\n2, Cada troca consumirá\"Pó de Escama Pálida\"/\"Pó de Escama Vermelha\"/\"Pó de Escama Brilhante\" × 750, obtendo aleatoriamente cinco recompensas de itens do \"Jardim de Dentes-de-Leão\".\n3, As recompensas de itens de cada \"Jardim de Dentes-de-Leão\" são divididas em \"Item Especial\" e \"Item comum\". Ao reiniciar, é possível restaurar a quantidade restante de Itens Especiais ao limite máximo. As regras específicas são:\n(1) Primeiras 2 reinicializações: quando os \"Itens Especiais\" não tiverem quantidade restante, o Guardião pode optar por reiniciar, restaurando a quantidade restante de \"Itens Especiais\" e \"Itens comuns\" ao limite máximo; também é possível continuar trocando, e quando os \"Itens comuns\" também não tiverem quantidade restante, será necessário reiniciar para continuar trocando.\n(2) A partir da 3ª reinicialização: só é possível reiniciar quando os \"Itens comuns\" não tiverem quantidade restante. A reinicialização restaurará a quantidade restante de \"Itens comuns\" ao limite máximo, e os \"Itens Especiais\" não serão mais reiniciados.\n\n<Title:Bônus de atividade>\n1, Quando o Guardião possuir determinados Corpos Despertos ou Rodas do destino(não é necessário colocá-los em campo), as recompensas das missões das fases de \"Notas da câmara escura\" receberão bônus adicionais na queda dos três tipos de moedas de atividade:\n·Corpo Desperto \"Saya\": Despertar Espiritual 0/1/2/3 ou mais, bônus de 20%/30%/40%/50%.\n·Roda do destino SSR \"Que o mundo se transforme em fragrância\": Nível de empilhamento 0/1/2/3 ou mais, bônus de 20%/30%/40%/50%.\n·Roda do destino SR \"Conto de fadas na lama\": Nível de empilhamento 0/1/2/3 ou mais, bônus de 20%/30%/40%/50%.\n2, Múltiplos \"Bônus de atividade\" podem ser acumulados. \n3, Atenção: as recompensas do primeiro desafio concluído na dificuldade de loucura não serão afetadas pelo \"Bônus de atividade\".\n\n<Title:Conexão multidimensional>\n1, Durante a atividade,\"Conexão multidimensional: Sementes esquecidas de amor\" pode ser desbloqueada gratuitamente.\n2, Após o término da atividade, o progresso da investigação será preservado, e os eventos de Investigação de eventos não concluídos durante a atividade poderão ser concluídos após o término da atividade para obter as recompensas correspondentes. Caso não tenha sido desbloqueado durante a atividade, ainda será possível desbloquear consumindo \"Ponto de partida real\" × 3 após o término da atividade.\n3, Independentemente de ser durante a atividade ou não, Concluir \"Conexão multidimensional: Sementes esquecidas de amor\" permitirá obter \"Ordem de chave: Dedicado ao novo mundo\"."
  },
  Activity_130175_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_130176_ActivityName = {
    Text = "Ágape Florescente"
  },
  Activity_130176_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Ágape Florescente\", os Guardiões do segredo podem usar a Formação predefinida pelo sistema contendo Saya para experimentar Fases designadas ilimitadamente.\nAo experimentar as Fases do evento, os Corpos Despertos na Formação não podem ser ajustados.\n<Title:Recompensas do Evento>\nApós concluir um desafio de Fase pela primeira vez, as recompensas de teste podem ser reivindicadas na interface do evento."
  },
  Activity_130408_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_130408_ActivityPlot = {
    Text = "Após a compra, \"Saya\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_130409_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_130409_ActivityPlot = {
    Text = "Após a compra, \"Saya\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4, Desbloquear Fúria Explosiva Sobrecarregada>"
  },
  Activity_130921_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_130922_ActivityName = {Text = "Vórtice"},
  Activity_130922_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"vórtice\", os Guardiões do segredo podem usar a formação predefinida do sistema contendo Mosk para experimentar fases designadas um número ilimitado de vezes.\nAo experimentar as fases do evento, os Corpos Despertos na formação não podem ser ajustados.\n<Title:Recompensas do Evento>\nApós completar o desafio de uma fase pela primeira vez, as recompensas de teste podem ser reivindicadas na interface do evento."
  },
  Activity_130923_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_130923_ActivityPlot = {
    Text = "Após a compra, \"Mosk\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4, Desbloquear Fúria Explosiva Sobrecarregada>"
  },
  Activity_130924_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_130924_ActivityPlot = {
    Text = "Após a compra, \"Mosk\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_130925_ActivityName = {
    Text = "Chamado de Musk"
  },
  Activity_130925_ActivityPlot = {
    Text = "No fundo do mar, o vórtice está devorando tudo. \n Os demônios sob Merscus abrem suas bocas enormes, convidando igualmente todos os seres que se aproximam. \n Ele gira dia após dia, gritando repetidamente, chamando a pessoa destinada que inevitavelmente chegará. \n Venha, venha, \"vegetação aquática\" irá enrolar você, \"recifes\" irão acompanhá-lo, nas profundezas escuras do mar, você está destinado a dançar com o desastre. \n E o desastre também responderá seu último pedido. \n Bem-vindo de volta, a pessoa destinada que não pode escolher."
  },
  Activity_130925_ActivityStageEndContent = {
    Text = "Evento encerrado, disponível apenas na \"Biblioteca de Mosk\""
  },
  Activity_130925_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\n1. Durante o evento, os Guardiões do segredo podem coletar as moedas do evento \"Caracol nº 1\", \"Caracol Marinho Nº 2\" e \"Concha do Mar III\" através da jogabilidade por tempo limitado \"Mosk e o mar\" e \"Conquista\". \"Caracol nº 1\", \"Caracol Marinho Nº 2\" e \"Concha do Mar III\" podem ser usados para comprar itens no \"Tesouro de Mosk\", incluindo a Roda do destino SR exclusiva \"Loucura aprisionada\", Núcleo de Lumen, Núcleo Imaculado e muito mais.\n2. Durante o evento, \"Navegação na consciência: No More the Shore\" fica desbloqueada temporariamente de graça. Conclua as conquistas do evento para obter também o avatar exclusivo \"Por nome da Chave de Prata: Mosk\"!\n\n<Title:Duração do Evento>\n1. 9 de março às 9:00 – 6 de abril às 9:00 (GMT+8): Toda a jogabilidade do evento estará disponível.\n2. 6 de abril às 9:00 – 13 de abril às 9:00 (GMT+8): Apenas o \"Tesouro de Mosk\" e as Recompensas de Conquista estarão disponíveis.\n\n<Title:Mosk e o mar>\n1. \"Mosk e o mar\" contém 7 fases, com 1 fase sendo desbloqueada automaticamente a cada dia.\n2. Cada desafio consome 120 de Lingfétide. Concluir o desafio com sucesso concede moedas do evento.\n3. Após concluir uma fase, a função \"Reproduzir\" dessa fase será desbloqueada. Atenção: a Taxa de Sincronização não pode ser obtida ao usar a função \"Reproduzir\".\n4. Você pode usar o Suporte dos Ex-Alunos para ajudar a passar das fases com mais facilidade.\n\n<Title:Tesouro de Mosk>\n1. O \"Tesouro de Mosk\" possui três lojas, com os seguintes horários de abertura:\n\"Baú Número Um\": Abre às 9:00 do dia 9 de março.\n\"Baú Número Dois\": Abre às 9:00 do dia 10 de março.\n\"Baú Número Três\": Abre às 9:00 do dia 11 de março.\n2. Cada troca consumirá 750 \"Caracol nº 1\"/\"Caracol Marinho Nº 2\"/\"Concha do Mar III\" para obter aleatoriamente cinco recompensas de itens do \"Tesouro de Mosk\".\n3. As recompensas de itens em cada \"Tesouro de Mosk\" são divididas em dois tipos: \"Item Especial\" e \"Item comum\". Durante uma redefinição, a quantidade restante das recompensas de Item Especial pode ser redefinida ao limite. As regras específicas são as seguintes:\n(1) Primeiras 2 Redefinições: Quando os \"Itens Especiais\" não tiverem quantidade restante, os Guardiões do segredo podem optar por redefinir, o que restaurará as quantidades restantes de \"Item Especial\" e \"Item comum\" ao limite; ou podem optar por continuar trocando. Quando os \"Itens comuns\" também acabarem, será necessário redefinir para continuar trocando.\n(2) A partir da 3ª Redefinição: A redefinição só poderá ser realizada quando os \"Itens comuns\" não tiverem quantidade restante. A redefinição restaurará a quantidade restante de \"Item comum\" ao limite, enquanto os \"Itens Especiais\" não serão mais redefinidos.\n\n<Title:Bônus do Evento>\n1. Guardiões do segredo que possuírem Corpos Despertos ou Rodas do destino específicos (não é necessário enviá-los para combate) podem receber bônus de drop adicionais para \"Caracol nº 1\", \"Caracol Marinho Nº 2\" e \"Concha do Mar III\" nas recompensas de missão das fases de \"Tesouro de Mosk\". Os bônus específicos são:\nCorpo Desperto \"Mosk\": Despertar Espiritual 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%.\nRoda do destino SSR \"Jardim do Éden distante\": Posição sobreposta 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%.\nRoda do destino SR \"Loucura aprisionada\": Posição sobreposta 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%.\n2. O \"Bônus do Evento\" de diferentes Corpos Despertos ou Rodas do destino é calculado de forma cumulativa.\n3. Em especial, as recompensas de primeira conclusão dos desafios de dificuldade de loucura não são afetadas pelo \"Bônus do Evento\".\n\n<Title:Navegação na consciência>\n1. Durante o evento, \"Navegação na consciência: No More the Shore\" pode ser desbloqueada gratuitamente.\n2. Após o término do evento, o progresso de investigação de \"Navegação na consciência: No More the Shore\" será mantido. Concluir a Investigação de eventos não finalizada durante o evento ainda concederá as mesmas recompensas de investigação de quando o evento estava ativo. Se \"Navegação na consciência: No More the Shore\" não tiver sido desbloqueada durante o evento, ela ainda poderá ser desbloqueada após o término consumindo 3 \"Ponto de partida real\".\n3. Independentemente de ser durante o período do evento ou não, concluir \"Navegação na consciência: No More the Shore\" concederá \"Ordem de chave: Inocência afogada\"."
  },
  Activity_130925_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_131090_ActivityName = {
    Text = "Festa em chamas: Reedição"
  },
  Activity_131090_ActivityPlot = {
    Text = "Isalrauh, a cidade no lago, supostamente é a terra natal de wanda.\nDesta vez você passará pela porta do sonho e chegará àquela antiga torre repleta de línguas de sino"
  },
  Activity_131090_ActivityStageEndContent = {
    Text = "O evento terminou, atualmente só é possível participar do\"Baú do tesouro de wanda\""
  },
  Activity_131090_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\n1. Durante o evento, os Guardiões do segredo podem coletar as moedas do evento \"Os Tibia original\", \"Amónito de folhas arredondadas\" e \"Ruínas Espirais\" por meio da jogabilidade por tempo limitado \"Festa em chamas\" e de \"Recompensas de Conquistas\". As moedas do evento podem ser usadas para comprar itens em \"A Caixa de Tesouros Exóticos de Wanda\", incluindo a Roda do destino SR exclusiva \"O olhar de Isarau\", Núcleo de Lumen, Núcleo Imaculado e mais.\n2. Durante o evento, \"Navegação na consciência: Festa em chamas\" é temporariamente desbloqueada de graça. Conclua as conquistas do evento para também obter o avatar exclusivo \"Por nome da Chave de Prata: Wanda\"!\n\n<Title:Duração do Evento>\n1. 23 de março, às 9:00 – 20 de abril, às 9:00 (GMT+8): Toda a jogabilidade do evento estará disponível.\n2. 20 de abril, às 9:00 – 27 de abril, às 9:00 (GMT+8): Apenas \"A Caixa de Tesouros Exóticos de Wanda\" e as Recompensas de Conquistas estarão disponíveis.\n\n<Title:Cidade no lago>\n1. \"Cidade no lago\" tem 7 fases, com 1 fase sendo desbloqueada automaticamente a cada dia.\n2. Cada desafio consome 120 Lingfétide. Concluir um desafio com sucesso concede moedas do evento.\n3. Após concluir uma fase, a função \"Reproduzir\" dessa fase é desbloqueada. Atenção: A Taxa de Sincronização não pode ser obtida ao usar a função \"Reproduzir\".\n4. Você pode usar o Suporte de Ex-Alunos e \"Ressonância: Ordem secreta\" para ajudá-lo a concluir as fases com mais facilidade.\n\n<Title:Bônus de Tesouro>\n1. Os Guardiões do segredo que possuírem Corpos Despertos ou Rodas do Destino específicos (não é necessário mobilizá-los) podem receber bônus de drop adicionais para as moedas do evento nas recompensas de missões de fase de \"Cidade no lago\". Os bônus específicos são os seguintes:\nCorpo Desperto \"Wanda\": Despertar Espiritual 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%.\nRoda do destino SSR \"Decreto da Rainha\": Posição sobreposta 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%.\nRoda do destino SR \"O olhar de Isarau\": Posição sobreposta 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%.\n2. O \"Bônus de Tesouro\" de diferentes Corpos Despertos ou Rodas do Destino é calculado de forma acumulativa.\n3. Em especial, as recompensas de primeira conclusão de desafios de dificuldade de loucura não são afetadas pelo \"Bônus de Tesouro\".\n\n<Title:Ressonância: Ordem secreta>\n1. Os Guardiões do segredo podem obter \"Coração do prazer\" ao concluir as conquistas do evento.\n2. Consumir \"Coração do prazer\" para ativar \"Ressonância: Ordem secreta\" pode fortalecer os Guardiões do segredo em \"Cidade no lago\", facilitando os desafios; isso também concederá aos Guardiões do segredo moedas adicionais do evento ao concluir fases.\n\n<Title:Navegação na consciência>\n1. Durante o evento, \"Festa em chamas\" pode ser desbloqueada gratuitamente.\n2. Após o término do evento, o progresso da investigação de \"Festa em chamas\" será mantido. Concluir Investigações de eventos que não foram finalizadas durante o evento ainda concederá as mesmas recompensas de investigação de quando o evento estava ativo. Se \"Festa em chamas\" não foi desbloqueada durante o evento, ela ainda poderá ser desbloqueada após o término consumindo \"Ponto de partida real\" *3.\n3. Independentemente de ser durante o período do evento ou não, concluir \"Festa em chamas\" concederá a \"Ordem de chave: Festim Podre\".\n\n<Title:Compensação de Reedição>\n1. Os Guardiões do segredo que tiverem desbloqueado anteriormente \"Navegação na consciência: Festa em chamas\" receberão uma compensação de \"Os Tibia original\" *300 ao desbloqueá-la novamente durante este evento de Atividade Despertar Reedição.\n2. Para os Guardiões do segredo que já tiverem obtido o avatar exclusivo \"Por nome da Chave de Prata: Wanda\", ele será convertido automaticamente em 1 \"Convite do invisível\" ao obtê-lo novamente.\n3. Para os Guardiões do segredo que já tiverem obtido o material de ativação de Ressonância \"Coração do prazer\", cada \"Coração do prazer\" excedente será automaticamente convertido em \"Cupom de ouro rosa\" *5000."
  },
  Activity_131090_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_131091_ActivityName = {
    Text = "Festa Ardente"
  },
  Activity_131370_ActivityName = {
    Text = "Vencedor sortudo"
  },
  Activity_131370_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\n1. Após completar as tarefas designadas do Diário do Guardião do Segredo, os Guardiões do segredo podem reivindicar recompensas em \"Vencedor sortudo\".\n2. \"Vencedor sortudo\" terminará em 6 de abril às 9:00.\n3. Desbloqueie o \"Arquivo Avançado\" para reivindicar recompensas extras ao completar tarefas.\n4. Atenção: O \"Arquivo Avançado\" desbloqueado neste evento é válido apenas para este evento. Guardiões do segredo, por favor consumam de forma racional."
  },
  Activity_131370_BannerText = {
    Text = "Jornada Especial da Atividade por Tempo Limitado!"
  },
  Activity_131849_ActivityName = {
    Text = "memória eterna"
  },
  Activity_131849_ActivityTips = {
    Text = "<Title:memória eterna>\n\nEsta Jornada por Tempo Limitado contém 8 pacotes de presente. O primeiro pacote de presente pode ser reivindicado gratuitamente, enquanto os pacotes 2–8 requerem a compra de \"memória eterna\" antes de poderem ser reivindicados.\n\nApós comprar \"memória eterna,\" as recompensas do 2º pacote de presente podem ser reivindicadas imediatamente; os pacotes subsequentes requerem esperar um certo período de tempo antes de poderem ser reivindicados.\n\nComprar \"memória eterna\" antes das 9:00 de 30 de maio também concederá recompensas adicionais: avatar exclusivo \"Bom Apetite\" e \"Convite do Incorpóreo\" ×10! Comprar após as 9:00 de 30 de maio não concederá mais as recompensas exclusivas por tempo limitado.\n\nAtenção: \"memória eterna\" estará disponível para compra até 29 de junho, 9:00."
  },
  Activity_131849_BannerText = {
    Text = "Jornada Especial da Atividade por Tempo Limitado!"
  },
  Activity_132331_ActivityName = {
    Text = "Madame de Vermelho"
  },
  Activity_132331_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Madame de Vermelho\", os Guardiões do segredo podem usar a formação predefinida do sistema que inclui \"Sorel\" para experimentar as Fases designadas um número ilimitado de vezes.\nAo experimentar as Fases do evento, os Corpos Despertos na formação não podem ser ajustados.\n<Title:Recompensas do Evento>\nApós completar o desafio de uma Fase pela primeira vez, você pode reivindicar as recompensas de teste na interface do evento."
  },
  Activity_132332_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_132333_ActivityName = {
    Text = "Revolução do Rei Divino"
  },
  Activity_132333_ActivityPlot = {
    Text = "Na oração de desejo infinito, Ele desperta brevemente de seu longo sono, lançando ao mundo entediante um vislumbre da verdade.\nNa vida eterna, esse vislumbre é tão efêmero.\n\n."
  },
  Activity_132333_ActivityStageEndContent = {
    Text = "Evento encerrado, disponível apenas para \"Poder do Abismo\""
  },
  Activity_132333_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\n1. Durante o evento, os Guardiões do segredo podem coletar as moedas do evento \"Pensamentos cansados\", \"Pensamentos melancólicos\" e \"Pensamentos alegres\" por meio da jogabilidade por tempo limitado \"Olhar do Mar Profundo\" e de \"Recompensas de Conquistas\". As moedas do evento podem ser usadas para comprar itens em \"Abismo do mar da percepção\", incluindo a Roda do destino SR limitada do evento \"Trono de Pedra Azul\", Núcleo de Lumen, Núcleo Imaculado, Fragmentos de Pedra Sábia, Cristal de Mimese e mais.\n2. Durante o evento, concluir as conquistas do evento também pode render a você o avatar limitado do evento \"Por nome da Chave de Prata: Tulu\", a Roda do destino SR limitada do evento \"Trono de Pedra Azul\", Núcleo de prata e uma grande quantidade de moedas do evento!\n\n<Title:Duração do Evento>\n1. 6 de abril, às 9:00 – 4 de maio, às 9:00 (GMT+8): Toda a jogabilidade do evento estará disponível.\n2. 4 de maio, às 9:00 – 11 de maio, às 9:00 (GMT+8): Apenas \"Abismo do mar da percepção\" e as Recompensas de Conquistas estarão disponíveis.\n\n<Title:Olhar do Mar Profundo>\n1. \"Olhar do Mar Profundo\" tem 5 fases, com 1 fase sendo desbloqueada automaticamente a cada 2 dias.\n2. Cada tentativa de desafio consome Lingfétide × 120. Concluir um desafio com sucesso renderá moedas do evento.\n3. Após concluir uma fase, a função \"Reproduzir\" dessa fase será desbloqueada. Atenção: A Taxa de Sincronização não pode ser obtida ao usar a função \"Reproduzir\".\n4. Você pode usar o Suporte de ex-alunos para ajudá-lo a concluir as fases com mais facilidade.\n\n<Title:Bônus de Contemplação>\n1. Se um Guardião do segredo possuir Corpos Despertos ou Rodas do Destino específicos (não é necessário mobilizá-los), os drops de moeda do evento nas recompensas de missões de fase de \"Olhar do Mar Profundo\" poderão receber bônus de drop adicionais. Os bônus específicos são os seguintes:\n: Corpo Desperto \"Tulu\": Despertar Espiritual 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%.\n: Roda do destino SSR \"Hino do Soberano\": Posição sobreposta 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%.\n: Roda do destino SR \"Trono de Pedra Azul\": Posição sobreposta 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%.\n2. O \"Bônus de Contemplação\" de diferentes Corpos Despertos ou Rodas do Destino é calculado de forma acumulativa.\n3. Em especial, as recompensas de primeira conclusão de desafio para a dificuldade de loucura não serão afetadas pelo \"Bônus de Contemplação\".\n\n<Title: Abismo do mar da percepção>\n1. \"Abismo do mar da percepção\" só está disponível de 6 de abril, às 9:00, até 11 de maio, às 9:00 (GMT+8).\n2. Após 11 de maio, às 9:00 (GMT+8), quaisquer unidades restantes não resgatadas de \"Pensamentos cansados\", \"Pensamentos melancólicos\" e \"Pensamentos alegres\" serão convertidas a uma taxa de Cupom de ouro rosa × 40 por moeda e enviadas via correio. Lembre-se de verificar sua caixa de entrada.\n\n<Title:Navegação na consciência>\n1. Durante o evento, \"Navegação na consciência: Dia da Coroação\" pode ser desbloqueada gratuitamente.\n2. Após o término do evento, o progresso de investigação de \"Navegação na consciência: Dia da Coroação\" será mantido. Concluir quaisquer Investigações de eventos não finalizadas durante o evento ainda concederá as mesmas recompensas de investigação de quando o evento estava ativo. Se \"Navegação na consciência: Dia da Coroação\" não foi desbloqueada durante o evento, ela ainda poderá ser desbloqueada após o término do evento consumindo Ponto de partida real × 3.\n3. Independentemente de ser durante o período do evento ou não, concluir \"Navegação na consciência: Dia da Coroação\" recompensará você com a \"Ordem de chave: Bênção das Estrelas\".\n\n<Title:Compensação de Reedição>\n1. Guardiões do segredo que desbloquearam anteriormente \"Navegação na consciência: Dia da Coroação\" receberão Pensamentos cansados × 300 como compensação ao desbloqueá-la novamente durante este evento de Atividade Despertar Reedição.\n2. Para os Guardiões do segredo que já obtiveram o avatar limitado do evento \"Por nome da Chave de Prata: Tulu\", ele será convertido automaticamente em Convite do invisível × 1 ao obtê-lo novamente."
  },
  Activity_132333_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_132334_ActivityName = {
    Text = "Soberano do Sono"
  },
  Activity_132334_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"O Senhor Adormecido\", os Guardiões do segredo podem usar a formação predefinida do sistema contendo \"Tulu\" para experimentar as fases designadas um número ilimitado de vezes.\nDurante as fases de teste, os Corpos Despertos na Formação não podem ser ajustados.\n<Title:Recompensas do Evento>\nApós completar o desafio da fase pela primeira vez, as recompensas de teste podem ser reivindicadas na interface do evento."
  },
  Activity_132688_ActivityName = {
    Text = "Mudança de Comunicações"
  },
  Activity_132688_ActivityTips = {
    Text = "<Title:Introdução da Atividade>\n 1, Após o Guardião concluir as tarefas designadas da atividade, poderá coletar o \"Núcleo de Lumen\", o avatar limitado da atividade \"Winkle·Terminal de Grande Porte\",\"Erica·Terminal Portátil\" e \"Coleção de Selos: Guardião\", além de recompensas limitadas da atividade como a nova Fantasia de 1 estrela \"Nautila·Reminiscência Involuta\",\"Helot·Momento de Quebra\" e muito mais! \n 2, Esta atividade é permanente. Após concluir todas as tarefas da atividade e coletar todas as recompensas, a atividade será encerrada e não será mais exibida após as 9:00 do dia seguinte(GMT+8).\n 3, Se as tarefas \"Fazer login usando PC\" ou \"Fazer login usando dispositivo móvel\" já foram concluídas anteriormente na função de recompensas de login, elas não serão contabilizadas novamente como concluídas aqui."
  },
  Activity_132908_ActivityName = {
    Text = "Texto temporário"
  },
  Activity_132908_ActivityTips = {
    Text = "Regras do Evento:\n1. Após completar as missões de Jornada designadas, os Guardiões do Segredo podem resgatar recompensas em\"Texto Temporário\".\n2. Após desbloquear a\"Jornada Avançada\", ao completar as missões, você poderá resgatar recompensas adicionais.\n3. A compra da\"Jornada Avançada\"desta vez possui prazo limitado e não poderá mais ser adquirida após o vencimento. Guardiões do Segredo, por favor realizem a compra antes de 20 de maio às 9:00.\n6. Atenção: a\"Jornada Avançada\"desbloqueada neste evento é válida apenas para este evento. Guardiões do Segredo, por favor consumam de forma racional."
  },
  Activity_132908_BannerText = {
    Text = "Jornada Especial da Atividade por Tempo Limitado!"
  },
  Activity_132934_ActivityName = {
    Text = "Beijo de Gancho do Funeral"
  },
  Activity_132934_ActivityTips = {
    Text = "<Title:Introdução>\n·Durante o evento, após o Guardião concluir os objetivos designados, poderá resgatar as recompensas correspondentes em \"Beijo de Gancho do Funeral\"."
  },
  Activity_132934_BannerText = {
    Text = "Receba gratuitamente a Roupa Fantasma!"
  },
  Activity_133271_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_133272_ActivityName = {
    Text = "A Grande Conquista: Atividade Despertar Reedição"
  },
  Activity_133272_ActivityPlot = {
    Text = "Uma grande era talvez acabe perecendo, mas a vontade destes bravos guerreiros jamais desaparecerá. \nLápides não podem enterrá-los, correntes não conseguem domá-los. \nQuando uma nova jornada surge, suculentas carnes assadas os aguardam ao final do caminho da conquista; os guerreiros avançam em carga, recolhendo como presa a glória que lhes é devida. \nCantemos então a esta coragem imortal, cantemos ao sagrado império! \nRoma! Roma!"
  },
  Activity_133272_ActivityStageEndContent = {
    Text = "Evento encerrado, disponível apenas para \"Oferecer tributo\""
  },
  Activity_133272_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\n1. Durante o evento, Guardiões do segredo podem coletar a moeda do evento \"Delicioso churrasco de Leão\" através da jogabilidade por tempo limitado \"Caça Divina.\" \"Delicioso churrasco de Leão\" pode ser usado em \"Oferecer tributo\" para comprar itens, incluindo Núcleo do Vazio, Núcleo Imaculado, e mais.\n2. Durante o evento, \"Visão de Sonhos Estranhos: Conquista da Cozinha\" está temporariamente desbloqueado gratuitamente.\n\n<Title:Período do Evento>\n1. 4 de Maio, 9:00 – 18 de Maio, 9:00 (GMT+8): Toda a jogabilidade do evento está disponível.\n2. 18 de Maio, 9:00 – 25 de Maio, 9:00 (GMT+8): Apenas \"Oferecer tributo\" e Recompensa de conquista estão disponíveis.\n\n<Title:Caça Divina>\n1. \"Caça Divina\" contém 5 fases, com 1 fase desbloqueada automaticamente a cada 2 dias.\n2. Cada desafio consome Menophin × 120, e completar um desafio com sucesso recompensa moeda do evento.\n3. Após concluir uma fase, a função \"Reencenar\" daquela fase será desbloqueada. Atenção: Afinidade não pode ser obtida ao usar a função \"Reencenar\".\n4. Você pode usar o Apoio de batalha de Ex-alunos para ajudá-lo a concluir fases mais facilmente.\n\n<Title: Oferecer tributo>\nNa loja \"Oferecer tributo,\" você pode usar a moeda do evento \"Delicioso churrasco de Leão\" para selecionar e comprar itens diretamente.\n\n<Title:Visão de Sonhos Estranhos>\n1. Durante o evento, \"Visão de Sonhos Estranhos: Conquista da Cozinha\" pode ser desbloqueado gratuitamente.\n2. Após o término do evento, o progresso de investigação de \"Visão de Sonhos Estranhos: Conquista da Cozinha\" será mantido. Completar quaisquer Investigação de eventos inacabadas durante o evento ainda recompensará as mesmas recompensas de investigação do evento. Se \"Visão de Sonhos Estranhos: Conquista da Cozinha\" não foi desbloqueado durante o evento, ainda pode ser desbloqueado após o término do evento consumindo \"Ponto de partida real\" × 7.\n3. Independentemente de ser durante o período do evento, concluir \"Visão de Sonhos Estranhos: Conquista da Cozinha\" recompensará \"Posse: Resolução Voraz.\""
  },
  Activity_133272_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_133301_ActivityName = {
    Text = "L'Heure du Thé"
  },
  Activity_133301_ActivityTips = {
    Text = "<Title:Regras do Evento>\n1. Após completar tarefas designadas do Diário do Guardião do Segredo, Guardiões do segredo podem reivindicar recompensas em \"L'Heure du Thé.\"\n2. \"L'Heure du Thé\" terminará em 18 de Maio às 9:00.\n3. Desbloqueie \"Arquivo Avançado\" para reivindicar recompensas extras ao completar tarefas.\n4. Atenção: O \"Arquivo Avançado\" desbloqueado neste evento é válido apenas para este evento. Guardiões do segredo, por favor, consumam racionalmente."
  },
  Activity_133301_BannerText = {
    Text = "Jornada Especial da Atividade por Tempo Limitado!"
  },
  Activity_134393_ActivityName = {
    Text = "Ex Stellaris"
  },
  Activity_134393_ActivityPlot = {
    Text = "Faça login diariamente para reivindicar a Roda do destino SSR comemorativa de tempo limitado \"Ex Stellaris,\" até 16 no total!"
  },
  Activity_134393_ActivityTips = {
    Text = "<Title:Regras do Evento>\n·Durante o evento, Guardiões do segredo podem fazer login diariamente para reivindicar a Roda do destino SSR comemorativa de tempo limitado \"Para as estrelas\" em \"Para as estrelas,\" totalizando 16 reivindicações.\n·As recompensas serão desbloqueadas sequencialmente com base nos logins acumulados do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_134393_BannerText = {
    Text = "Roda do destino SSR Limitada Grátis"
  },
  Activity_138582_ActivityName = {
    Text = "Corte das Flores"
  },
  Activity_138582_ActivityTips = {
    Text = "<Title:Regras do Evento>\n1. Após completar missões de arquivo especificadas, Guardiões do segredo podem reivindicar recompensas na \"Corte das Flores.\"\n2. \"Corte das Flores\" terminará em 15 de Junho, 09:00.\n3. Após desbloquear \"Arquivo Avançado,\" recompensas adicionais podem ser reivindicadas ao completar missões.\n4. Atenção: O \"Arquivo Avançado\" desbloqueado neste evento é válido apenas para este evento. Por favor, gaste com sabedoria a seu critério."
  },
  Activity_138582_BannerText = {
    Text = "Jornada Especial da Atividade por Tempo Limitado!"
  },
  Activity_139116_ActivityName = {
    Text = "Encontro Onírico"
  },
  Activity_139116_ActivityTips = {
    Text = "<Title:Regras do Evento>\n·Guardiões do segredo podem reivindicar recompensas do \"Encontro Onírico\" após concluir tarefas designadas.\n·Após desbloquear o \"Arquivo Avançado,\" recompensas adicionais podem ser reivindicadas ao concluir tarefas.\n·Há um limite de tempo para a compra do \"Arquivo Avançado\" desta vez. Não será possível comprá-lo após o prazo. Por favor, compre a seu critério antes de 29 de junho, 9:00 (GMT+8).\n·Atenção: O \"Arquivo Avançado\" desbloqueado durante este evento é válido apenas para este evento. Recomenda-se que os Guardiões do segredo gastem com sabedoria."
  },
  Activity_139116_BannerText = {
    Text = "Resgate um novo Corpo Desperto limitado de graça!"
  },
  Activity_139117_ActivityName = {
    Text = "Oferenda Onírica"
  },
  Activity_139117_ActivityTips = {
    Text = "<Title:Introdução>\n·Durante o evento, após concluir objetivos específicos, Guardiões do segredo podem reivindicar recompensas correspondentes em \"Oferenda Onírica.\""
  },
  Activity_139117_BannerText = {
    Text = "Resgate Sonhos Residuais das Estrelas grátis!"
  },
  Activity_139591_ActivityName = {
    Text = "Miau Obrigado!"
  },
  Activity_139591_ActivityPlot = {
    Text = "\"Aviso de emergência: Todos os professores e alunos, por favor, interrompam suas tarefas atuais imediatamente e ajudem a capturar os sujeitos de teste que escaparam.\"\n\"Repito: Todos os professores e alunos, por favor, interrompam suas tarefas atuais imediatamente e ajudem a capturar os que escaparam—Droga! Os gatos entraram!\"\n\nQuando você ouviu a voz em pânico pelo alto-falante, todo o campus já havia sido engolido por pelos negros, e todos estavam atrapalhados tentando capturar esses pequenos encrenqueiros que escaparam do laboratório.\nComo se buscando vingança pela Festa de Oração, esses gatos negros estavam lenta e metodicamente convergindo para o seu dormitório.\n\nMas, pensando bem... considerando a grande quantidade de Cupom de ouro rosa e Núcleo de prata que eles carregam, é difícil dizer se vieram para se vingar ou para retribuir o favor.\nMas cuidado para não capturá-los em excesso."
  },
  Activity_139591_ActivityStageEndContent = {
    Text = "Evento encerrado"
  },
  Activity_139591_ActivityTips = {
    Text = "<Title: Miau Obrigado!>\nMiau Obrigado! apresenta 7 fases únicas e não repetíveis que devem ser desafiadas diretamente. Uma nova fase é desbloqueada a cada dia.\nDerrotar o \"Gato Negro Dimensional\" correspondente em cada desafio contribui para o progresso do evento. As recompensas podem ser reivindicadas através do \"Registro de Captura de gato\".\nCada \"Gato Negro Dimensional\" possui inúmeras cópias—os desafios podem ser tentados ilimitadamente durante o evento e suportam batalha automática.\nCada fase fornece diferentes Criações que concedem bônus poderosos.\nTodas as fases requerem um Guardião de Apoio de batalha. Durante o evento, cada Guardião mutuamente seguido só pode fornecer apoio a você uma vez.\n\n\n<Title: Compensação de Nível>\nMiau Obrigado! inclui um sistema de compensação de nível para que todos os Guardiões do segredo possam lutar lado a lado!\nAs regras de compensação são as seguintes:\nCorpos Despertos na sua equipe abaixo do nível 60 serão compensados para o nível 60 durante o desafio.\nCorpos Despertos na sua equipe com níveis de habilidade abaixo de 5 serão compensados para o nível de habilidade 5 durante o desafio.\nCorpos Despertos na sua equipe com Sinais Loucos abaixo do nível 6 serão compensados para o nível 6 durante o desafio.\nCorpos Despertos na sua equipe com Adaptabilidade de forma espiritual abaixo do nível 5 serão compensados para o nível 5 durante o desafio.\nGuardiões do segredo abaixo do nível 60 serão compensados para o nível 60 durante o desafio.\n\n<Title:Registro de Captura de Gato Negro>\nDurante o evento, derrotar o \"Gato Negro Dimensional\" correspondente acumula progresso de missão, permitindo que os Guardiões do segredo reivindiquem recompensas através do \"Registro de Captura de gato\". O Registro é dividido em duas seções: \"Registro de Captura Pessoal\" e \"Registro de Captura do Campus\". O \"Registro de Captura Pessoal\" acompanha o progresso individual de cada Guardião. O \"Registro de Captura do Campus\" acompanha o progresso combinado de todos os Guardiões do segredo em todo o campus.\n\n<Title:Rankings de Captura>\nDurante o evento, os Guardiões do segredo podem visualizar o \"Ranking de Guardiões\" e o \"Ranking de Suporte\" em \"Rankings de Captura\".\n\n<Title:Duração do Evento>\nOs Guardiões do segredo podem acessar a página do evento e participar do desafio antes das 9:00 de 15 de junho (GMT+8). Nenhum novo Guardião será admitido após esse horário. Guardiões do segredo que já entraram podem continuar participando se o evento ainda não tiver sido concluído.\nSe a \"Contagem Total de Capturas\" for alcançada antes das 9:00 de 15 de junho (GMT+8), o evento terminará em 29 de junho às 9:00 (GMT+8). Se a \"Contagem Total de Capturas\" não for alcançada até essa data, o evento terminará 14 dias após a \"Contagem Total de Capturas\" ser atingida."
  },
  Activity_139591_BannerText = {
    Text = "Evento Especial por Tempo Limitado!"
  },
  Activity_139672_ActivityName = {
    Text = "Sem doces, sem travessuras!·clon"
  },
  Activity_139672_ActivityTips = {
    Text = "<Title:Introdução>\nLuz de velas sinistra, um banquete noturno animado, e a pequena bruxa em busca de doces faz sua grande entrada, cercada por fantasmas!\n\"Mãos ao alto! Quero todos os seus caramelos, chocolates, balas de leite, gomas de fruta... Na verdade, passe todos os doces que tiver!\"\n\"Diz que o algodão-doce é muito bagunçado para embalar? Aff, passa para cá! Vou comer agora mesmo.\"\n\n<Title:Regras do evento>\n1. Durante o evento, participe da Lotaria de Skins usando \"Doce de Abóbora Estranha\" para obter a roupa de 4 estrelas de Murphy, \"Roubo de doces\"!\n2. O primeiro sorteio é grátis! Cada compra de \"Doce de Abóbora Estranha\" custa \"Líquido de Origem de Núcleo de Prata\" ×60, e do 2º ao 10º sorteio serão necessários, respectivamente, \"Doce de Abóbora Estranha\" ×1/2/2/3/5/5/5/5/5.\n3. A partir do 5º sorteio, há uma chance de obter a Roupa do Corpo Desperto de 4 estrelas. A Roupa é garantida em 10 sorteios.\n4. Os Guardiões do segredo que já tiverem obtido a roupa de 4 estrelas \"Roubo de doces\" receberão \"Núcleo de Retorno da Alma\" em vez de \"Roubo de doces\".\n5. Após o fim do evento, os \"Doces de Abóbora Estranha\" restantes serão recolhidos por correio, e o valor original será reembolsado em Líquido de Origem de Núcleo de Prata."
  },
  Activity_139672_BannerText = {
    Text = "Evento de Fantasia por Tempo Limitado!"
  },
  Activity_139922_ActivityName = {
    Text = "Shaggai Hipnótico"
  },
  Activity_139922_ActivityTips = {
    Text = "<Title:Regras do evento>\n· Durante o evento \"Hypno-Inseto\", o Guardião pode usar equipes pré-definidas do sistema que incluem Clementine para experimentar infinitas vezes a fase designada. \n· Durante a experiência da fase do evento, não é possível ajustar os Corpos Despertos na formação. \n<Title:Recompensas do evento>\n· Após completar o desafio da fase pela primeira vez, é possível receber recompensas de teste na interface do evento."
  },
  Activity_139923_ActivityName = {
    Text = "Sinfonia Imaterial"
  },
  Activity_139923_ActivityPlot = {
    Text = "A sinfonia é uma arte de tecer, onde as trajetórias dos instrumentos se entrelaçam.\nEm sua teia, cada nota tem seu papel.\nOuça, uma sinfonia magnífica está prestes a começar"
  },
  Activity_139923_ActivityStageEndContent = {
    Text = "Evento encerrado, apenas disponível para \"Palácio do Sono\""
  },
  Activity_139923_ActivityTips = {
    Text = "<Title:Introdução do Evento>\n1. Durante o evento, Guardiões do segredo podem coletar a moeda do evento \"Canto heroico\" através da jogabilidade por tempo limitado \"Som tonante\" e \"Conquistas.\" \"Canto heroico\" pode ser trocado por recompensas generosas no \"Palácio do Sono,\" incluindo a Roda do destino SR limitada do evento \"Desempenho Sem Fim,\" \"Núcleo Imaculado,\" \"Núcleo de Lumen,\" \"Fragmentos de Pedra Sábia,\" \"Cristal de Mimese,\" e mais.\n2. Durante o evento, completar missões de \"Conquistas\" concederá o avatar limitado do evento \"Em Nome da Chave de prata: Hameln,\" a Roda do destino SR limitada do evento \"Desempenho Sem Fim,\" Prata, e uma grande quantidade de moeda do evento \"Canto heroico.\"\n\n<Title:Duração do Evento>\n1. 15 de Junho, 9:00 – 13 de Julho, 9:00 (GMT+8): Todo o conteúdo do evento está disponível.\n2. 13 de Julho, 9:00 – 20 de Julho, 9:00 (GMT+8): Apenas \"Palácio do Sono\" e \"Conquistas\" permanecerão disponíveis. Todo o restante do conteúdo estará Concluído e não poderá ser acessado.\n\n<Title: Som tonante>\n1. \"Som tonante\" contém 9 Fases, com 1 abrindo automaticamente a cada dia.\n2. Cada tentativa de desafio custa Neurobrew × 120. Desafiar diferentes Fases concederá diferentes drops de materiais, bem como a moeda do evento \"Canto heroico.\"\n3. As Fases deste evento são Fases de materiais de combate direto. Após concluí-las, podem ser repetidas! Cada repetição custa Neurobrew × 120.\n4. Atenção: Ao usar a função de repetição, a Taxa de Sincronização não pode ser obtida.\n\n<Title: Bônus de Ária>\n1. Guardiões do segredo que possuem Corpos Despertos ou Rodas do destino específicos (não é necessário posicioná-los) podem receber drops bônus de \"Canto heroico\" das recompensas de missão de Fase de \"Som tonante\" (incluindo repetições). Os bônus específicos são os seguintes:\n·Corpo Desperto \"Hameln\": Despertar Espiritual 0/1/2/3 ou acima, bônus 20%/30%/40%/50%\n·Roda do destino SSR \"Réquiem Eterno\": Nível de empilhamento 0/1/2/3 ou acima, bônus 20%/30%/40%/50%\n·Roda do destino SR \"Desempenho Sem Fim\": Nível de empilhamento 0/1/2/3 ou acima, bônus 20%/30%/40%/50%\n2. \"Bônus de Ária\" de diferentes Corpos Despertos ou Rodas do destino é calculado de forma aditiva.\n3. Especificamente, as recompensas de primeiro Concluir da dificuldade de loucura não são afetadas pelo \"Bônus de Ária.\"\n\n<Title: Palácio do Sono>\n1. \"Palácio do Sono\" está aberto apenas de 15 de Junho, 9:00 – 13 de Julho, 9:00 (GMT+8).\n2. Após 20 de Julho, 9:00 (GMT+8), \"Canto heroico\" restantes não trocados serão convertidos à taxa de Cupom de ouro rosa × 40 por unidade. Por favor, verifique seu correio."
  },
  Activity_139923_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_139924_ActivityName = {
    Text = "Intérprete Eterno"
  },
  Activity_139924_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Intérprete Eterno\", os Guardiões podem usar equipes predefinidas pelo sistema que incluem Hameln para experimentar níveis designados infinitamente.\nAo experimentar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não são permitidos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, os jogadores podem reivindicar recompensas de teste na interface do evento."
  },
  Activity_139925_ActivityName = {
    Text = "Senhora das profundezas"
  },
  Activity_139925_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Dama das Profundezas\", os Guardiões do segredo podem usar a formação predefinida do sistema contendo Murphy para experimentar fases designadas indefinidamente.\nOs Corpos Despertos na Formação não podem ser ajustados durante as fases do evento.\n<Title:Recompensas do Evento>\nApós completar o desafio de uma fase pela primeira vez, uma recompensa de teste pode ser reivindicada na interface do evento."
  },
  Activity_140080_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_140081_ActivityName = {
    Text = "Senhor da Chama Explosiva"
  },
  Activity_140081_ActivityTips = {
    Text = "<Title:Regras do evento>\n· Durante o evento \"Senhor da Chama Explosiva\", os Guardiões do segredo podem usar equipes pré-definidas que incluem Katie Gula para experimentar infinitas vezes as fases designadas.\n· Ao experimentar as fases do evento, não é possível ajustar o Corpo Desperto na formação.\n<Title:Recompensas do evento>\n· Após completar o desafio da fase pela primeira vez, é possível receber recompensas de teste na interface do evento."
  },
  Activity_140082_ActivityName = {
    Text = "Mil Raios Brilhantes Descem·clon"
  },
  Activity_140082_ActivityPlot = {
    Text = "Eles cantam uma canção de lembrança eterna, saudando o Senhor que jamais se apagará. \n Ele descerá do alto céu carregado de incontáveis luzes, proclamando a glória que jamais desaparecerá. \n No momento de Sua chegada, a luz âmbar cobrirá o mundo. \n Este é o funeral que Ele oferece ao mundo."
  },
  Activity_140082_ActivityStageEndContent = {
    Text = "O evento foi Concluído. Atualmente, apenas \"Base Secreta\" está disponível."
  },
  Activity_140082_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\n1. Durante o evento, os Guardiões do segredo podem coletar as moedas do evento Selo da Riqueza, Selo da Morte e Selo de Guerra por meio da jogabilidade por tempo limitado \"Caça à Cinza\", \"A Festa Sem Conflitos\" e Conquistas. Selo da Riqueza, Selo da Morte e Selo de Guerra podem ser usados para comprar itens na \"Base Secreta\", incluindo a Roda do destino SR limitada do evento \"Sol Iminente\", Núcleo de Lumen, Núcleo Imaculado e mais.\n2. Durante o evento, \"Dia Eterno e Imutável\" será desbloqueado gratuitamente por tempo limitado. Conclua conquistas do evento para obter também o avatar limitado do evento \"Por nome da Chave de Prata: Katie Gula\"!\n\n<Title:Duração do Evento>\n1. De 7 de setembro, às 9:00, a 5 de outubro, às 9:00 (GMT+8), toda a jogabilidade do evento estará disponível.\n2. De 5 de outubro, às 9:00, a 12 de outubro, às 9:00 (GMT+8), apenas \"Base Secreta\" e as Recompensas de Conquista estarão disponíveis.\n\n<Title:Caça à Cinza>\n1. \"Caça à Cinza\" contém 7 fases, com 1 fase sendo desbloqueada automaticamente a cada 1 dia.\n2. Cada desafio consumirá \"Lingfétide\" × 120, e a conclusão bem-sucedida recompensará com moedas do evento.\n3. Após concluir uma fase, a função \"Reproduzir\" para essa fase será desbloqueada. Atenção: A Taxa de Sincronização não pode ser obtida ao usar a função \"Reproduzir\".\n4. Você pode usar o Suporte de Ex-Alunos para ajudá-lo a concluir as fases com mais facilidade.\n\n<Title: Base Secreta>\nA \"Base Secreta\" possui três lojas, com horários de abertura da seguinte forma:\n·\"Cofre de Coleção\": Abre às 9:00 em 7 de setembro.\n·\"Sala de Comissões\": Abre às 9:00 em 8 de setembro.\n·\"Acampamento de Combate\": Abre às 9:00 em 9 de setembro.\nVocê pode selecionar itens na loja para comprá-los diretamente.\n\n<Title:Bônus do Evento>\n1. Se um Guardião do segredo possuir Corpos Despertos ou Rodas do Destino específicos (não é necessário mobilizá-los), o Selo da Riqueza, o Selo da Morte e o Selo de Guerra nas recompensas de missões de fase de \"Caça à Cinza\" poderão receber bônus de drop adicionais. Os bônus específicos são os seguintes:\n·Corpo Desperto \"Katie Gula\": Despertar Espiritual 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%.\n·Roda do destino SSR \"Morte âmbar\": Posição sobreposta 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%.\n·Roda do destino SR \"Sol Iminente\": Posição sobreposta 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%.\n2. O \"Bônus do Evento\" de diferentes Corpos Despertos ou Rodas do Destino é calculado de forma acumulativa.\n3. Em especial, as recompensas de primeira conclusão de desafio para a dificuldade de loucura não serão afetadas pelo \"Bônus do Evento\".\n\n<Title: A Festa Sem Conflitos>\n1. Obtenha automaticamente 60 Selo da Riqueza por hora, com capacidade máxima de armazenamento de 25 horas.\n\n<Title:Navegação na consciência>\n1. Durante o evento, \"Dia Eterno e Imutável\" pode ser desbloqueado gratuitamente.\n2. Após o término do evento, o progresso da investigação de \"Dia Eterno e Imutável\" será mantido. Recompensas de investigação condizentes com as do evento ainda poderão ser obtidas após concluir investigações de eventos que não foram finalizadas durante o evento. Se \"Dia Eterno e Imutável\" não foi desbloqueado durante o evento, ele ainda poderá ser desbloqueado após o término do evento consumindo \"Ponto de partida real\" × 3.\n3. Independentemente de ser durante o período do evento ou não, concluir \"Navegação na consciência: Dia Eterno e Imutável\" recompensará você com a \"Ordem de chave: Sol Incrível\"."
  },
  Activity_140082_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_140188_ActivityName = {
    Text = "Corrente de Paixão"
  },
  Activity_140188_ActivityTips = {
    Text = "<Title:Introdução>\n·Durante o evento, após o Guardião ter extraído cumulativamente uma quantidade especificada de Líquido de Origem de Núcleo de Prata em \"Extração de líquido fonte,\" as recompensas correspondentes podem ser reivindicadas em \"Corrente de Paixão.\"\n·Por favor, note que o Líquido de Origem de Núcleo de Prata presenteado em \"Extração de líquido fonte\" não será contabilizado na quantidade cumulativa de extração de Líquido de Origem de Núcleo de Prata do evento."
  },
  Activity_140188_BannerText = {
    Text = "Evento Especial por Tempo Limitado!"
  },
  Activity_140462_ActivityName = {
    Text = "Prólogo de Todas as Coisas"
  },
  Activity_140462_ActivityTips = {
    Text = "<Title:Introdução>\n·Durante o evento, após completar os objetivos especificados, os Guardiões do segredo podem reivindicar as recompensas correspondentes em \"Prólogo da Natureza.\""
  },
  Activity_140462_BannerText = {
    Text = "Receba gratuitamente a Roupa Fantasma!"
  },
  Activity_140760_ActivityName = {Text = "Pólux"},
  Activity_140760_ActivityTips = {
    Text = "<Title:Regras do evento>\n· Durante o evento \"Pólux\", os Guardiões do Segredo podem usar equipes predefinidas pelo sistema que incluam Pólux para experimentar ilimitadamente as fases designadas.\n· Ao experimentar as fases do evento, não é possível ajustar os Corpos Despertados na formação da equipe.\n<Title:Recompensas do evento>\n· Após completar o desafio da fase pela primeira vez, é possível coletar a recompensa de teste na interface do evento.\n"
  },
  Activity_140761_ActivityName = {
    Text = "Brilho de Mareel"
  },
  Activity_140761_ActivityTips = {
    Text = "<Title:Regras do evento>\n· Durante o evento \"Luz Fria\", os Guardiões do Segredo podem usar equipes pré-definidas do sistema que incluem Corposant para experimentar níveis designados sem limite. \n· Ao experimentar os níveis do evento, não é possível ajustar os Corpos Despertos na formação. \n<Title:Recompensas do evento>\n· Após completar o desafio do nível pela primeira vez, é possível coletar recompensas de teste na interface do evento."
  },
  Activity_140762_ActivityName = {Text = "Matsuka"},
  Activity_140762_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Monstro na Névoa\", os Guardiões do segredo podem usar formações predefinidas do sistema que incluem Mouchette para experimentar fases designadas um número ilimitado de vezes.\nAo experimentar as fases do evento, os Corpos Despertos na formação não podem ser ajustados.\n<Title:Recompensas do Evento>\nApós completar o desafio da fase pela primeira vez, você pode reivindicar as recompensas de teste na interface do evento."
  },
  Activity_140763_ActivityName = {
    Text = "Poema Sem Nome"
  },
  Activity_140763_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Poema Sem Nome\", os Guardiões podem usar equipes predefinidas pelo sistema que incluem Horla para experimentar níveis designados infinitamente.\nAo experimentar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não são permitidos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, os jogadores podem reivindicar recompensas de demonstração na interface do evento."
  },
  Activity_140764_ActivityName = {
    Text = "Senhor da Necrovia"
  },
  Activity_140764_ActivityTips = {
    Text = "<Title:Regras do evento>\n·Durante o evento \"Senhor dos Ossos Enterrados\", os Guardiões do Segredo podem usar equipes pré-definidas do sistema que incluem Doresain para experimentar os níveis designados sem limite. \n·Durante a experiência do nível do evento, não é possível ajustar os Corpos Despertos na Formação. \n<Title:Recompensas do evento>\n·Após completar o desafio do nível pela primeira vez, você pode coletar recompensas de teste na interface do evento."
  },
  Activity_141306_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_141306_ActivityPlot = {
    Text = "Após a compra, \"Pontos\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_141307_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_141307_ActivityPlot = {
    Text = "Após a compra, \"Pontos\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4, desbloquear Superexaltação>"
  },
  Activity_141308_ActivityName = {
    Text = "Fonte do Abismo"
  },
  Activity_141308_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Fonte do Abismo\", os Guardiões do segredo podem usar a Formação predefinida pelo sistema que inclui Pontos para experimentar as Fases designadas sem limite de vezes.\nAo experimentar as Fases do evento, os Corpos Despertos da Formação não podem ser ajustados.\n<Title:Recompensas do Evento>\nDepois de concluir o desafio de uma Fase pela primeira vez, as recompensas de demonstração podem ser recebidas na interface do evento."
  },
  Activity_141462_ActivityName = {
    Text = "Soberano do Sono"
  },
  Activity_141462_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"O Senhor Adormecido\", os Guardiões do segredo podem usar formações predefinidas do sistema que incluem Tulu para experimentar fases designadas indefinidamente.\nAo experimentar as fases do evento, ajustes nos Corpos Despertos na formação não são permitidos.\n<Title:Recompensas do Evento>\nApós completar o desafio da fase com sucesso pela primeira vez, os jogadores podem reivindicar as recompensas de teste na interface do evento."
  },
  Activity_141464_ActivityName = {
    Text = "Princesa dos Mil Ventos"
  },
  Activity_141464_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Princesa dos Mil Ventos\", os Guardiões do segredo podem usar formações predefinidas do sistema que incluem Xu para experimentar fases designadas um número ilimitado de vezes. \nAo experimentar as fases do evento, os Corpos Despertos na formação não podem ser ajustados. \n<Title:Recompensas do Evento>\nApós completar o desafio da fase com sucesso pela primeira vez, você pode reivindicar as recompensas de teste na interface do evento."
  },
  Activity_141466_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_141467_ActivityName = {
    Text = "Prisioneiro Espelho·clon"
  },
  Activity_141467_ActivityPlot = {
    Text = "Pássaro, pássaro, por que há algemas partidas em seus pés?\nPássaro, pássaro, por que você canta solitariamente nas alturas?\nLivre-se dos espinhos, fuja da gaiola, você voa sobre as areias infinitas, mas seu canto triste não cessa. Afinal, quem é o companheiro fiel que você procura? Afinal, onde fica a verdadeira terra natal que você busca?"
  },
  Activity_141467_ActivityStageEndContent = {
    Text = "Evento encerrado, disponível apenas para \"Desejo de Sabedoria\""
  },
  Activity_141467_ActivityTips = {
    Text = "<Title:Introdução da atividade>\n1, Durante o período da atividade, os Guardiões podem coletar as moedas da atividade \"Livro de senso comum\",\"Livro de Matemática\" e \"Livro de literatura\" através das mecânicas de tempo limitado \"Salto pelo Céu Azul\",\"Crucero Onírico\" e \"Recompensas de Conquista\".\"Livro de senso comum\",\"Livro de Matemática\" e \"Livro de literatura\" podem ser usados para comprar itens em \"Desejo de conhecimento\", incluindo a Roda do destino SR limitada da atividade \"Pena Solitária\", Núcleo de Lumen, Núcleo Imaculado, entre outros.\n2, Durante o período da atividade,\"Visão de Sonhos Estranhos: Além do horizonte·Cima\" será desbloqueado gratuitamente por tempo limitado. Ao completar as conquistas da atividade, você também poderá obter o avatar limitado da atividade \"Por nome da Chave de Prata: Castor\"!\n\n<Title:Período da atividade>\n1, 5 de outubro 9:00 - 2 de novembro 9:00(GMT+8), todas as mecânicas de atividade estão disponíveis.\n2, 2 de novembro 9:00 - 9 de novembro 9:00(GMT+8), apenas \"Desejo de conhecimento\" e as recompensas de conquista estão disponíveis.\n\n<Title:Salto pelo Céu Azul>\n1,\"Salto pelo Céu Azul\" contém 7 fases, com 1 fase desbloqueada automaticamente a cada 1 dia.\n2, Cada desafio consumirá\"Lingfétide\" × 120. Ao concluir o desafio com sucesso, você receberá moedas da atividade.\n3, Após concluir uma fase, a função \"Recriar\" dessa fase será desbloqueada. Atenção: ao usar a função \"Recriar\", não é possível obter Taxa de Sincronização.\n4, Você pode usar o Apoio de batalha da associação de ex-alunos para ajudá-lo a passar pelas fases com mais facilidade.\n\n<Title: Desejo de conhecimento>\n\"Desejo de conhecimento\" possui três lojas, com os seguintes horários de abertura:\n·\"Disciplinas eletivas gerais\": abre às 9h do dia 5 de outubro.\n·\"Classe optativa de ciências\": abre às 9h do dia 6 de outubro.\n·\"Classe optativa de literatura\": abre às 9h do dia 7 de outubro.\nNa loja, você pode selecionar os itens e comprá-los diretamente.\n\n<Title:Bônus da atividade>\n1, Se o Guardião possuir determinados Corpos Despertos ou Rodas do destino(não é necessário colocá-los em campo), as recompensas das missões de fase de \"Salto pelo Céu Azul\" referentes a \"Livro de senso comum\",\"Livro de Matemática\" e \"Livro de literatura\" receberão bônus de drop adicionais. Os bônus específicos são os seguintes:\n·Corpo Desperto \"Castor\": Despertar Espiritual 0/1/2/3 ou mais, bônus de 20%/30%/40%/50%.\n·Roda do destino SSR \"Liberdade Inquebrável\": Nível de empilhamento 0/1/2/3 ou mais, bônus de 20%/30%/40%/50%.\n·Roda do destino SR \"Pena Solitária\": Nível de empilhamento 0/1/2/3 ou mais, bônus de 20%/30%/40%/50%.\n2, O \"Bônus da atividade\" de diferentes Corpos Despertos ou Rodas do destino é calculado de forma acumulativa.\n3, Em especial, as recompensas do primeiro desafio concluído na dificuldade de loucura não serão afetadas pelo \"Bônus da atividade\".\n\n<Title: Crucero Onírico>\n1, A cada hora, você obtém automaticamente 60 \"Livro de senso comum\", com capacidade máxima de armazenamento de 25 horas.\n\n<Title:Visão de Sonhos Estranhos>\n1, Durante o período da atividade,\"Visão de Sonhos Estranhos: Além do horizonte·Cima\" pode ser desbloqueado gratuitamente.\n2, Após o término da atividade, o progresso de investigação de \"Visão de Sonhos Estranhos: Além do horizonte·Cima\" será preservado. Ao concluir as investigações de eventos não concluídas durante o período da atividade, você também poderá obter as mesmas recompensas de investigação do período da atividade. Se \"Visão de Sonhos Estranhos: Além do horizonte·Cima\" não foi desbloqueado durante o período da atividade, ainda será possível desbloqueá-lo após o término da atividade consumindo \"Ponto de partida real\" ×7.\n3, Independentemente de estar ou não no período da atividade, após concluir \"Visão de Sonhos Estranhos: Além do horizonte·Cima\", você poderá obter \"Ordem de chave: Desvio do Destino\"."
  },
  Activity_141467_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_141509_ActivityName = {
    Text = "Diário de Viagem Secreto"
  },
  Activity_141509_ActivityTips = {
    Text = "<Title:Regras da atividade>\n1, Após o Guardião concluir as missões de arquivo designadas, é possível receber recompensas em \"Diário de Viagem Secreto\".\n2,\"Diário de Viagem Secreto\" será encerrado em 27 de julho às 09:00.\n3, Após desbloquear o \"Arquivo Avançado\", é possível receber recompensas adicionais após concluir as missões.\n4, Atenção: o \"Arquivo Avançado\" desbloqueado nesta atividade só é válido para esta atividade. Os Guardiões devem consumir com moderação e bom senso."
  },
  Activity_141509_BannerText = {
    Text = "Jornada Especial da Atividade por Tempo Limitado!"
  },
  Activity_141533_ActivityName = {
    Text = "Ebwynnos Evermore"
  },
  Activity_141533_ActivityPlot = {
    Text = "Vamos rir em voz alta, vamos celebrar a noite toda.\nVamos cravar nossas garras na garganta dos inimigos, e deixar os dias comuns enferrujar no abismo.\nNunca mais seremos capturados pela velhice, pela mediocridade e pela solidão.\nEste é Ebwynnos, onde somos eternamente felizes, eternamente reunidos.\nNunca nos separaremos."
  },
  Activity_141533_ActivityStageEndContent = {
    Text = "Evento Concluído. Atualmente, apenas \"Terrenos de Caça\" está disponível."
  },
  Activity_141533_ActivityTips = {
    Text = "<Title:Introdução da atividade>\n1, Durante a atividade, os Guardiões podem coletar as moedas da atividade \"\" Presa \" Fresca\",\"\" Presa \" Colossal\" e \"\" Presa \" Primordial\" através do modo de jogo por tempo limitado \"A Grande Caçada da Casa\" e das \"Recompensas de Conquista\", e trocá-las em \"Terrenos de Caça\" por produtos, incluindo a Roda do destino SR limitada da atividade \"A Bússola Errante\", Núcleo de Lumen, Núcleo Imaculado, entre outros.\n2, Durante a atividade,\"Navegação na consciência: Ebwynnos Evermore\" estará disponível gratuitamente por tempo limitado. Ao completar as conquistas da atividade, também é possível obter o avatar limitado da atividade \"Por nome da Chave de Prata: Pontos\"!\n\n<Title:Período da atividade>\n1, 29 de junho, 9:00 - 27 de julho, 9:00(GMT+8), todos os modos de jogo da atividade estão disponíveis para participação.\n2, 27 de julho, 9:00 - 3 de agosto, 9:00(GMT+8), apenas \"Terrenos de Caça\" e Recompensas de Conquista estão disponíveis.\n\n<Title:A Grande Caçada da Casa>\n1,\"A Grande Caçada da Casa\" contém 7 Fases, sendo 1 desbloqueada automaticamente por dia.\n2, Cada desafio consumirá\"Lingfétide\" × 120. Ao concluir o desafio com sucesso, você obterá moedas da atividade.\n3, Após Concluir a Fase, a função \"Recriar\" dessa Fase será desbloqueada. Atenção: ao usar a função \"Recriar\", não é possível obter Taxa de Sincronização.\n4, Você pode usar o Apoio de batalha da associação de ex-alunos para ajudá-lo a passar as Fases com mais facilidade.\n\n<Title: Terrenos de Caça>\n\"Terrenos de Caça\" possui três lojas, com os seguintes horários de abertura:\n·\"Ferro Frio\": abre às 9h do dia 29 de junho.\n·\"Fogo e Enxofre\": abre às 9h do dia 30 de junho.\n·\"Feitiçaria\": abre às 9h do dia 1 de julho.\nNas lojas, é possível selecionar produtos e comprá-los diretamente.\n\n<Title:Bônus da atividade>\n1, Guardiões que possuam determinados Corpos Despertos ou Rodas do destino(não é necessário colocá-los em campo) podem obter bônus adicionais de queda das três moedas da atividade nas recompensas de missões de Fase de \"A Grande Caçada da Casa\":\n·Corpo Desperto \"Pontos\": Despertar Espiritual 0/1/2/3 ou mais, bônus de 20%/30%/40%/50%.\n·Roda do destino SSR \"Gaiola Viva\": Nível de empilhamento 0/1/2/3 ou mais, bônus de 20%/30%/40%/50%.\n·Roda do destino SR \"A Bússola Errante\": Nível de empilhamento 0/1/2/3 ou mais, bônus de 20%/30%/40%/50%.\n2, O \"Bônus da atividade\" de diferentes Corpos Despertos ou Rodas do destino é calculado de forma acumulada.\n3, Em especial, as recompensas da primeira conclusão do desafio de dificuldade de loucura não serão afetadas pelo \"Bônus da atividade\".\n\n<Title:Navegação na consciência>\n1, Durante a atividade,\"Navegação na consciência: Ebwynnos Evermore\" pode ser desbloqueada gratuitamente.\n2, Após o término da atividade, o progresso de investigação será Preservado. Os eventos de investigação não concluídos durante a atividade podem ser concluídos após a atividade e também renderão as recompensas correspondentes. Se não for desbloqueada durante a atividade, ainda será possível desbloqueá-la após o término da atividade consumindo \"Ponto de partida real\" × 3.\n3, Independentemente de estar ou não no período da atividade, após Concluir \"Navegação na consciência: Ebwynnos Evermore\", é possível obter \"Ordem de chave: Homem vazio\"."
  },
  Activity_141533_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_141534_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_141535_ActivityName = {
    Text = "Verão Eterno sob o Sol Negro·clon"
  },
  Activity_141535_ActivityPlot = {
    Text = "Verão, praia, sol brilhante e muitos rostos familiares.\nSob o brilho do Sol Negro, esqueça tudo e afunde-se nesta festa de sonhos que satisfaz todas as fantasias."
  },
  Activity_141535_ActivityTips = {
    Text = "<Title:Introdução da atividade>\n1, Durante a atividade,\"Visão de Sonhos Estranhos: Adeus, Terra do Nunca\" estará disponível gratuitamente por tempo limitado!\n2, Durante a atividade, ao fazer login por 7 dias acumulados, é possível obter \"Núcleo de Lumen\" × 10 em \"Festa de Verão sem Fim\". No 7º dia, é possível obter adicionalmente o avatar de batalha limitado \"Vôlei 'Grande General'\".\n\n<Title:Período da atividade>\n1, 6 de julho, 9:00 - 20 de julho, 9:00(GMT+8), todas as atividades estão disponíveis para participação.\n\n<Title:Visão de Sonhos Estranhos>\n1, Durante a atividade,\"Visão de Sonhos Estranhos: Adeus, Terra do Nunca\" pode ser desbloqueada gratuitamente.\n2, Após o término da atividade, o progresso de investigação de \"Visão de Sonhos Estranhos: Adeus, Terra do Nunca\" será Preservado. Ao concluir os eventos de investigação não concluídos durante a atividade, também é possível obter as mesmas recompensas de investigação do período da atividade. Se \"Visão de Sonhos Estranhos: Adeus, Terra do Nunca\" não for desbloqueada durante a atividade, ainda será possível desbloqueá-la após o término da atividade consumindo \"Ponto de partida real\" × 7.\n3, Independentemente de estar ou não no período da atividade, após Concluir \"Visão de Sonhos Estranhos: Adeus, Terra do Nunca\", é possível obter \"Ordem de chave: Verão Congelado - Recordação de Verão\"."
  },
  Activity_141535_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_141536_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_142866_ActivityName = {
    Text = "Gênesis Dama do Mar Profundo"
  },
  Activity_142866_ActivityTips = {
    Text = "<Title:Regras da Atividade>\n· Durante o período da atividade \"Lady do Mar Profundo Primordial\", os Guardiãs da Verdade poderão utilizar equipes predefinidas pelo sistema contendo a Lady do Mar Profundo Primordial para repetidamente experimentar as fases designadas.\n· Ao experimentar as fases da atividade, não será possível ajustar os Corpos Despertados dentro da formação da equipe.\n<Title:Recompensas da Atividade>\n· Após completar o desafio da fase pela primeira vez, será possível receber as recompensas de teste na interface da atividade."
  },
  Activity_142867_ActivityName = {
    Text = "Caçadora de Caveiras"
  },
  Activity_142867_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Caçadora de Crânios\", Guardiões do segredo podem usar equipes predefinidas pelo sistema que incluem Daffodil para experimentar níveis designados infinitamente.\nAo experimentar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não são permitidos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, os jogadores podem reivindicar recompensas de teste na interface do evento."
  },
  Activity_143933_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_144359_ActivityName = {
    Text = "Testemunha de Tudo"
  },
  Activity_144359_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\n1. Após completar as tarefas designadas do Diário do Guardião do Segredo, os Guardiões podem resgatar recompensas em \"Testemunha de Tudo\".\n2. \"Testemunha de Tudo\" encerrará em 24 de Agosto às 9:00.\n3. Desbloqueie o \"Arquivo Avançado\" para resgatar recompensas extras ao completar tarefas.\n4. Por favor, note: O \"Arquivo Avançado\" desbloqueado neste evento é válido apenas para este evento. Guardiões, por favor, consuma de forma racional."
  },
  Activity_144359_BannerText = {
    Text = "Jornada Especial da Atividade por Tempo Limitado!"
  },
  Activity_145382_ActivityName = {
    Text = "Queda da Baleia"
  },
  Activity_145382_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Queda da Baleia\", os Guardiões podem usar lineups predefinidos pelo sistema que incluem \"Lotan: Cetarchon\" para experimentar fases designadas um número ilimitado de vezes.\n Ao experimentar as fases do evento, os Corpos Despertos no lineup não podem ser ajustados.\n<Title:Recompensas do Evento>\nApós completar o desafio da fase pela primeira vez, você pode resgatar recompensas de teste na interface do evento."
  },
  Activity_145383_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_145383_ActivityPlot = {
    Text = "Após a compra, \"Lotan: Cetarchon\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_145384_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_145384_ActivityPlot = {
    Text = "Após a compra, \"Lotan: Cetarchon\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4, Desbloquear Superexaltação>"
  },
  Activity_145458_ActivityName = {
    Text = "O Jogo do Leviatã"
  },
  Activity_145458_ActivityPlot = {
    Text = "Heróis gananciosos cobiçam tronos imortais, mães desesperadas buscam filhos ressuscitados, e magos loucos têm fome de conhecimento proibido — eles se ajoelham diante dEle, suplicando com as mesmas palavras que Ele ouve há mais de dez mil anos.\nEle lhes concede tudo, apenas para vê-los perder tudo. Ele testemunhou quatro mil disputas brutais, mas permanece insaciável.\nDesta vez, os portões da arena se abrem para você. Venha, diga a Ele — o que é que você deseja?\nDiga a Ele como você difere daquelas quatro mil almas caídas."
  },
  Activity_145458_ActivityStageEndContent = {
    Text = "Evento encerrado, apenas disponível para \"Texto Temporário\""
  },
  Activity_145458_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\nDurante o evento, os Guardiões do segredo podem coletar a moeda do evento \"Sacrifício Carmesim\" por meio da jogabilidade por tempo limitado \"Ganância e Sede de Sangue\" e de \"Conquistas\". \"Sacrifício Carmesim\" pode ser trocado por recompensas no \"Altar da Arena\", incluindo a Roda do destino SR exclusiva \"Osso Faminto Imortal\", Núcleo de Lumen, Núcleo Imaculado, Fragmentos de Pedra Sábia, Cristal de Mimese e mais.\n\n<Title:Ganância e Sede de Sangue>\n1. \"Ganância e Sede de Sangue\" contém 5 fases, com 1 fase sendo desbloqueada automaticamente a cada 2 dias.\n2. Cada desafio consome 120 Lingfétide. Concluir um desafio com sucesso concede a moeda do evento \"Sacrifício Carmesim\".\n3. Após concluir uma fase, a função \"Reproduzir\" dessa fase é desbloqueada. Atenção: A Taxa de Sincronização não pode ser obtida ao usar a função \"Reproduzir\".\n4. Você pode usar o Suporte de Ex-Alunos para ajudá-lo a concluir as fases com mais facilidade.\n\n<Title:Bônus do Evento>\n1. Guardiões do segredo que possuírem Corpos Despertos ou Rodas do Destino específicos (não é necessário mobilizá-los) podem receber bônus de drop adicionais para \"Sacrifício Carmesim\" nas recompensas de missões de fase de \"Ganância e Sede de Sangue\" (incluindo Reproduzir). Os bônus específicos são os seguintes:\nCorpo Desperto \"Lotan: Cetarcon\": Despertar Espiritual 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%.\nRoda do destino SSR \"Cetus Occasus\": Posição sobreposta 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%.\nRoda do destino SR \"Osso Faminto Imortal\": Posição sobreposta 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%.\n2. Os \"Bônus do Evento\" de diferentes Corpos Despertos ou Rodas do Destino são calculados cumulativamente.\n3. Em especial, as recompensas de primeira conclusão para desafios de dificuldade de loucura não são afetadas pelos bônus acima.\n\n<Title:Navegação na consciência>\n1. Durante o evento, \"Navegação na consciência: Até a Queda do Cetus\" pode ser desbloqueada gratuitamente.\n2. Após o término do evento, o progresso de investigação de \"Navegação na consciência: Até a Queda do Cetus\" será mantido. Concluir Investigações de eventos que não foram finalizadas durante o evento ainda concederá as mesmas recompensas de investigação de quando o evento estava ativo. Se \"Navegação na consciência: Até a Queda do Cetus\" não foi desbloqueada durante o evento, ela ainda poderá ser desbloqueada após o término consumindo \"Ponto de partida real\" ×3.\n3. Independentemente de ser durante o período do evento ou não, concluir \"Navegação na consciência: Até a Queda do Cetus\" concederá a \"Ordem de chave: Tempestade Devoradora de Cetus\".\n\n<Title:Duração do Evento>\n1. 27 de julho, às 9:00 – 24 de agosto, às 9:00 (GMT+8): Todo o conteúdo da Visão Geral do Evento estará disponível.\n2. 24 de agosto, às 9:00 – 31 de agosto, às 9:00 (GMT+8): Apenas o \"Altar da Arena\" e as \"Recompensas de Conquistas\" permanecem disponíveis; todo o outro conteúdo foi encerrado e não pode mais ser acessado.\n3. Após 31 de agosto, às 9:00 (GMT+8), qualquer \"Sacrifício Carmesim\" restante não trocado será convertido a uma taxa de 40 Cupom de ouro rosa por unidade. Guardiões do segredo, por favor, verifiquem seu correio."
  },
  Activity_145458_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_145459_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_145465_ActivityName = {
    Text = "Se tudo como de costume: Atividade Despertar Reedição"
  },
  Activity_145465_ActivityPlot = {
    Text = "Você já imaginou como seria a vida de todos se o desastre nunca tivesse chegado? \n O poder que você tinha para salvar o mundo não tem mais lugar, e todos os dias você corre para a vida comum do campus e para ganhar créditos miseráveis. No campo de esportes, não há mais figuras treinando para a batalha, substituídas por fileiras de tendas de atividades de clubes, acompanhadas por gritos de recrutamento e brincadeiras; quando o sino da escola toca, os estudantes famintos imediatamente lotam o refeitório... \n Ao bater à porta das pessoas que você se preocupa, que sorrisos você verá?"
  },
  Activity_145465_ActivityStageEndContent = {
    Text = "Evento [Se Tudo Como de Costume] encerrado, atualmente só é possível participar de \"Prédio da Associação Estudantil\""
  },
  Activity_145465_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\n1. Durante o evento, você pode coletar a moeda do evento \"Conchas de produtos locais da praia\" através do gameplay de tempo limitado \"Nada de novo sob a luz do sol\". Você pode usar as \"Conchas de produtos locais da praia\" para comprar itens no \"Prédio do Diretório Estudantil\", incluindo Núcleo de Lumen, Núcleo Imaculado, Fragmentos de Pedra Sábia e mais.\n2. Durante o evento, \"Visão de Sonhos Estranhos: Adeus, Terra do Nunca\" estará disponível para acesso gratuito por tempo limitado!\n\n<Title:Duração do Evento>\n1. 3 de Agosto, 9:00 - 17 de Agosto, 9:00 (GMT+8): todo o gameplay do evento está disponível.\n2. 17 de Agosto, 9:00 - 24 de Agosto, 9:00 (GMT+8): você só pode participar do \"Prédio do Diretório Estudantil\" e resgatar Recompensas de Conquista.\n\n<Title:Nada de novo sob a luz do sol>\n1. \"Nada de novo sob a luz do sol\" consiste em 5 níveis, com um abrindo automaticamente a cada 2 dias.\n2. Cada desafio consumirá 120 Lingfétide, e desafios bem-sucedidos renderão moeda do evento para você.\n3. Após completar um nível, a função \"Reproduzir\" para aquele nível será desbloqueada. Nota: Ao usar a função \"Reproduzir\", você não pode obter Taxa de Sincronização.\n4. Você pode contar com a ajuda de Ex-Alunos para facilitar a passagem pelos níveis.<Title:Prédio do Diretório Estudantil>\nO \"Prédio do Diretório Estudantil\" tem uma loja que abre em 3 de Agosto às 9:00.\nNa loja, você pode selecionar itens para compra direta.\n\n<Title:Visão de Sonhos Estranhos>\n1. Durante o evento, você pode desbloquear \"Visão de Sonhos Estranhos: Adeus, Terra do Nunca\" gratuitamente.\n2. Após o término do evento, seu progresso de investigação em \"Visão de Sonhos Estranhos: Adeus, Terra do Nunca\" será mantido. Completar quaisquer Investigação de eventos não concluídas durante o período do evento ainda renderá recompensas de investigação consistentes com o período do evento para você. Se você não desbloqueou \"Visão de Sonhos Estranhos: Adeus, Terra do Nunca\" durante o evento, ainda poderá desbloqueá-lo após o evento consumindo \"Ponto de partida real\" *7.\n3. Independentemente de ser durante o evento ou não, completar \"Visão de Sonhos Estranhos: Adeus, Terra do Nunca\" concederá a você \"Ordem de chave: Momento de Sonho Bonito\"."
  },
  Activity_145465_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_145466_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_145717_ActivityName = {
    Text = "Lua Nova e Neve Profunda"
  },
  Activity_145717_ActivityPlot = {
    Text = "O sétuplo rito de adoração, o tríplice juramento sagrado — carregue uma fé devota na fada de branco puro e suba até onde o céu e a neve se encontram, e ela realizará cada um dos seus desejos. Cada um deles. Toda alma tem seu propósito, e por trás de cada propósito há sua própria mentira. Desenterre-os. Traga-os à luz... antes de se render à superfície impecável de sua narrativa. Não se afunde nesta neve profunda ao lado dela."
  },
  Activity_145717_ActivityStageEndContent = {
    Text = "O evento terminou. Atualmente, apenas \"Rituais da Fada\" está disponível."
  },
  Activity_145717_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\n1. Durante o evento, os Guardiões do segredo podem coletar as moedas do evento \"Maçã Carmesim\", \"Maçã de Ouro\" e \"Maçã Caramelada\" através da jogabilidade por tempo limitado \"Tesouros de Umapati\" e \"Conquistas\", e trocá-las por itens na \"Cerimônia da Fada\", incluindo a SR Roda do destino exclusiva \"Verdade serena\", Núcleo de Lumen, Núcleo Imaculado e muito mais.\n2. Completar conquistas do evento durante o evento também pode recompensar o avatar exclusivo \"Por nome da Chave de Prata: Caraboo\"!\n\n<Title:Duração do Evento>\n1. 24 de Agosto, 9:00 - 21 de Setembro, 9:00 (GMT+8): Toda a jogabilidade do evento está disponível.\n2. 21 de Setembro, 9:00 - 28 de Setembro, 9:00 (GMT+8): Apenas \"Rituais da Fada\" e recompensas de conquistas estão disponíveis.\n<Title:Tesouros de Umapati>\n1. \"Tesouros de Umapati\" contém 7 fases, com 1 fase desbloqueada automaticamente a cada dia.\n2. Cada desafio consome 120 Lingfétide. Completar um desafio com sucesso recompensa moeda do evento.\n3. Após concluir uma fase, a função \"Reproduzir\" para essa fase é desbloqueada. Atenção: a Taxa de Sincronização não pode ser obtida ao usar a função \"Reproduzir\".\n4. Você pode usar o Suporte de Ex-Alunos para ajudá-lo a concluir as fases com mais facilidade.\n\n<Title: Rituais da Fada>\n1. \"Rituais da Fada\" possui três lojas, com os horários de abertura a seguir:\n\"Bênção da Neve\": Abre às 9:00 do dia 24 de Agosto.\n\"Bênção da Geada\": Abre às 9:00 do dia 25 de Agosto.\n\"Bênção do Branco\": Abre às 9:00 do dia 26 de Agosto.\n2. Cada \"Receber Bênçãos\" consumirá 750 \"Maçã Carmesim\"/\"Maçã de Ouro\"/\"Maçã Caramelada\" para obter aleatoriamente cinco recompensas de itens dos \"Rituais da Fada\".\n3. As recompensas de itens em cada \"Rituais da Fada\" são divididas em dois tipos: \"Item Especial\" e \"Item comum\". Durante uma redefinição, a quantidade restante de recompensas de Item Especial pode ser redefinida ao limite. As regras específicas são as seguintes:\n(1) Primeiras 2 Redefinições: Quando os \"Itens Especiais\" não tiverem quantidade restante, os Guardiões do segredo podem optar por redefinir, o que redefinirá as quantidades restantes de \"Itens Especiais\" e \"Itens comuns\" ao limite; ou podem optar por continuar trocando. Quando os \"Itens comuns\" também não tiverem quantidade restante, uma redefinição deve ser realizada para continuar trocando.\n(2) A partir da 3ª Redefinição: Uma redefinição só pode ser realizada quando os \"Itens comuns\" não tiverem quantidade restante. A redefinição restaurará a quantidade restante de \"Itens comuns\" ao limite, enquanto os \"Itens Especiais\" não serão mais redefinidos.\n\n<Title:Bônus do Evento>\n1. Guardiões do segredo que possuem Corpos Despertos ou Rodas do destino específicos (não é necessário que estejam em campo) podem obter bônus de drop adicionais para as três moedas do evento nas recompensas de missão de fase de \"Tesouros de Umapati\":\nCorpo Desperto \"Caraboo\": Despertar Espiritual 0/1/2/3 ou acima, bônus de 20%/30%/40%/50%.\nSSR Roda do destino \"Mentira da Fruta Doce\": Posição sobreposta 0/1/2/3 ou acima, bônus de 20%/30%/40%/50%.\nSR Roda do destino \"Verdade serena\": Posição sobreposta 0/1/2/3 ou acima, bônus de 20%/30%/40%/50%.\n2. Múltiplos \"Bônus do Evento\" podem ser acumulados e calculados juntos.\n3. Atenção: As recompensas de primeira conclusão dos desafios de dificuldade de loucura não são afetadas pelo \"Bônus do Evento\"."
  },
  Activity_145717_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_146540_ActivityName = {
    Text = "Oferta Memorial de Jornada·Capítulo das Estrelas VI"
  },
  Activity_146540_ActivityPlot = {
    Text = "Um pedaço de memória selado e arquivado, uma jornada registrada no passado. Em momentos de lembrança, não se esqueça de oferecer sua reverente Visita."
  },
  Activity_146541_ActivityName = {
    Text = "Arquivos de Hiperbórea"
  },
  Activity_146541_ActivityTips = {
    Text = "Regras do Evento:\n1. Complete tarefas para reivindicar recompensas nos Arquivos de Hiperbórea\n2. Os Arquivos de Hiperbórea permanecem acessíveis permanentemente\n3. Desbloqueie o Arquivo Avançado para obter recompensas extras ao completar tarefas\nAtenção: O Arquivo Avançado ativado só tem efeito neste evento de Arquivos."
  },
  Activity_147423_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_147423_ActivityPlot = {
    Text = "Após a compra, \"Tinct: Vespera\" pode ativar<BlueQuality:Despertar Espiritual 3>"
  },
  Activity_147424_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_147424_ActivityPlot = {
    Text = "Após a compra, \"Tinct: Vespera\" pode ativar\n<BlueQuality:Aprofundamento de Personalidade +4, desbloquear Explosão Superalimentada>"
  },
  Activity_147425_ActivityName = {
    Text = "Texto temporário"
  },
  Activity_147425_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Origem: Poder Real\", os Guardiões do segredo podem usar equipes predefinidas pelo sistema que incluem Origem: Poder Real para experienciar níveis designados um número ilimitado de vezes.\nAo experienciar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não podem ser feitos.\n<Title:Recompensas do Evento>\nApós completar o desafio do nível pela primeira vez, você pode reivindicar as recompensas de demonstração na interface do evento."
  },
  Activity_147426_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_148119_ActivityName = {
    Text = "Tempo Extracurricular"
  },
  Activity_148119_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\n1. Após completar as tarefas designadas do Diário do Guardião do Segredo, os Guardiões do segredo podem reivindicar recompensas em \"Horas Após a Escola\".\n2. \"Horas Após a Escola\" encerrará em 21 de setembro às 9:00.\n3. Desbloqueie o \"Arquivo Avançado\" para reivindicar recompensas extras ao completar tarefas.\n4. Atenção: O \"Arquivo Avançado\" desbloqueado neste evento é válido apenas para este evento. Guardiões do segredo, por favor, consumam com moderação."
  },
  Activity_148119_BannerText = {
    Text = "Jornada Especial da Atividade por Tempo Limitado!"
  },
  Activity_148887_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_148888_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_148888_ActivityPlot = {
    Text = "Após a compra, \"Portador do Juramento · Ogier\" pode ativar\n<BlueQuality:Aprofundamento de Personalidade +4, desbloqueando a Explosão Superalimentada>"
  },
  Activity_148889_ActivityName = {
    Text = "Cavaleiro da Sombra Fúnebre"
  },
  Activity_148889_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Cavaleiro da Sombra Lamentosa\", os Guardiões do segredo podem usar uma equipe predefinida que inclui \"Ogier: Juramentado\" para experimentar o estágio de teste infinitamente.\nDurante o estágio de teste, a formação da equipe não pode ser ajustada.\n<Title:Recompensas do Evento>\nAo concluir o teste pela primeira vez, as recompensas do teste poderão ser resgatadas na interface do evento."
  },
  Activity_148890_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_148890_ActivityPlot = {
    Text = "Após a compra, \"Portador do Juramento · Ogier\" pode ativar o <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_150852_ActivityName = {Text = "O Pintor"},
  Activity_150852_ActivityTips = {
    Text = "<Title:Regras do evento>\n· Durante o evento \"O Artista\", os Guardiões do Segredo podem usar equipes pré-definidas do sistema que incluem Pickman para experimentar níveis designados sem limites. \n· Durante a experiência dos níveis do evento, não é possível ajustar os Corpos Despertos na Formação. \n<Title:Recompensas do evento>\n· Após completar o desafio do nível pela primeira vez, você pode coletar recompensas de teste na interface do evento."
  },
  Activity_150860_ActivityName = {
    Text = "Flor de Lodo"
  },
  Activity_150860_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Flor de Lodo\", Guardiões do segredo podem usar equipes predefinidas pelo sistema que incluem Lily para experimentar níveis designados infinitamente.\nAo jogar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não são permitidos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, os jogadores podem reivindicar recompensas de teste na interface do evento."
  },
  Activity_151263_ActivityName = {
    Text = "Nascido nas Trevas"
  },
  Activity_151263_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\n1. Após concluir as tarefas designadas do Diário do Guardião do Segredo, os Guardiões do segredo podem resgatar recompensas em \"Nascido nas Trevas\".\n2. \"Nascido nas Trevas\" terminará em 19 de outubro às 9:00.\n3. Desbloqueie o \"Arquivo Avançado\" para resgatar recompensas adicionais ao concluir tarefas.\n4. Atenção: O \"Arquivo Avançado\" desbloqueado neste evento é válido apenas para este evento. Guardiões do segredo, por favor, consumam com moderação."
  },
  Activity_151263_BannerText = {
    Text = "Jornada Especial da Atividade por Tempo Limitado!"
  },
  Activity_151299_ActivityName = {
    Text = "Hora da Bruxa Sorrateira"
  },
  Activity_151299_ActivityTips = {
    Text = "<Title:Hora da Bruxa Sorrateira>\nEste evento do Diário do Guardião do Segredo traz 8 pacotes de presentes; o primeiro pacote de presentes pode ser resgatado gratuitamente.\nApós comprar \"Hora da Bruxa Sorrateira\", você poderá resgatar imediatamente o 2º pacote de presentes e desbloquear os pacotes 3–8 após períodos de espera específicos.\nCompre antes de 19 de outubro, às 9:00, para receber adicionalmente o avatar exclusivo \"Não Bata\" e \"Convite do invisível\" ×10!\n\"Hora da Bruxa Sorrateira\" está disponível por tempo limitado; conclua sua compra antes de 16 de novembro, às 9:00. Após a compra, o término do evento do Diário do Guardião do Segredo será estendido para 23 de novembro, às 9:00, dando aos Guardiões do segredo mais tempo para resgatar as recompensas!"
  },
  Activity_151299_BannerText = {
    Text = "Jornada Especial da Atividade por Tempo Limitado!"
  },
  Activity_151848_ActivityName = {
    Text = "A Bruxa Sapo"
  },
  Activity_151848_ActivityTips = {
    Text = "<Title:Regras do evento>\nDurante o evento \"A Bruxa Sapo\", os Guardiões do segredo podem usar uma equipe predefinida que inclui Vivian para jogar a fase de teste quantas vezes quiserem.\nNão é possível alterar a formação da equipe durante a fase de teste.\n<Title:Recompensas do evento>\nAs recompensas do teste podem ser resgatadas na interface do evento após concluir o teste pela primeira vez."
  },
  Activity_151849_ActivityName = {
    Text = "E Não Sobrou Nenhum"
  },
  Activity_151849_ActivityPlot = {
    Text = "Numa aconchegante casinha na árvore, uma bruxa reclusa cochila dentro de seu caldeirão. Nesse teatro caótico de sua mente, uma peça bastante incomum está em cartaz."
  },
  Activity_151849_ActivityStageEndContent = {
    Text = "O evento terminou. No momento, apenas \"Caldeirão de Poções\" está disponível."
  },
  Activity_151849_ActivityTips = {
    Text = "<Title:Introdução ao evento>\n1. Durante o evento, o Guardião do segredo pode coletar as moedas do evento \"Ficha do Sapo Terrível\", \"Ficha do Sapo Pálido\" e \"Ficha da Bela Sapa\" pelo modo de jogo por tempo limitado \"Noite de Mistério e Assassinato\" e por \"Conquistas\", e trocar itens no \"Caldeirão de Poções\", incluindo a Roda do destino SR exclusiva do evento \"Ela e o Buraco na Árvore Dela\", Núcleo de Lumen, Núcleo Imaculado, entre outros.\n2. Durante o evento, \"Navegação na consciência: Os Diários de uma Princesa\" pode ser desbloqueado gratuitamente por tempo limitado. Ao concluir as conquistas do evento, você também poderá obter o avatar exclusivo do evento \"Por nome da Chave de Prata: Vivian\"!\n\n<Title:Período do evento>\n1. De 19 de outubro, 09:00, a 16 de novembro, 09:00 (GMT+8), todos os modos de atividade do evento podem ser jogados.\n2. De 16 de novembro, 09:00, a 23 de novembro, 09:00, apenas o \"Caldeirão de Poções\" e \"Conquistas\" podem ser acessados.\n\n<Title:Noite de Mistério e Assassinato>\n1. \"Noite de Mistério e Assassinato\" contém 7 fases, e 1 fase é aberta automaticamente a cada dia.\n2. Cada desafio consome \"Lingfétide\" × 120. Ao vencer o desafio, você recebe moedas do evento.\n3. Após concluir a fase, a função \"Reproduzir\" dessa fase é desbloqueada. Atenção: ao usar a função \"Reproduzir\", não é possível obter Taxa de Sincronização.\n4. Você pode usar Suporte de Ex-Alunos para tornar a passagem pelas fases mais fácil.\n\n<Title:Caldeirão de Poções>\n1. O \"Caldeirão de Poções\" possui três lojas, com os seguintes horários de abertura:\n·\"Duelo Mortal\": abre em 19 de outubro às 09:00.\n·\"Aposta do Mártir\": abre em 20 de outubro às 09:00.\n·\"Até que a Morte Nos Separe\": abre em 21 de outubro às 09:00.\n2. Cada \"Preparar Poção\" consome \"Ficha do Sapo Terrível\" / \"Ficha do Sapo Pálido\" / \"Ficha da Bela Sapa\" × 750 e concede aleatoriamente cinco recompensas de itens do \"Caldeirão de Poções\".\n3. As recompensas de itens de cada \"Caldeirão de Poções\" são divididas em \"Item Especial\" e \"Item comum\". Ao reiniciar, é possível restaurar a quantidade restante de recompensas de Item Especial até o limite máximo. As regras específicas são:\n（1）Primeiros 2 reinícios: quando não restar quantidade de \"Item Especial\", o Guardião do segredo pode optar por reiniciar; ao reiniciar, as quantidades restantes de \"Item Especial\" e \"Item comum\" são restauradas ao limite máximo. Também é possível optar por continuar \"Preparar Poção\"; quando também não restar quantidade de \"Item comum\", será necessário reiniciar para continuar \"Preparar Poção\".\n（2）A partir do 3º reinício: só é possível reiniciar quando não restar quantidade de \"Item comum\". O reinício restaura a quantidade restante de \"Item comum\" ao limite máximo, e \"Item Especial\" não é mais restaurado.\n\n<Title:Bônus do evento>\n1. Se o Guardião do segredo possuir determinado Corpo Desperto ou Roda do destino (não é necessário que estejam escalados), as \"Ficha do Sapo Terrível\", \"Ficha do Sapo Pálido\" e \"Ficha da Bela Sapa\" obtidas nas recompensas de tarefas das fases de \"Noite de Mistério e Assassinato\" recebem um bônus extra de drop, conforme segue:\n·Corpo Desperto \"Vivian\": Despertar Espiritual 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%.\n·Roda do destino SSR \"O Enigma da Vidente\": Posição sobreposta 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%.\n·Roda do destino SR \"Ela e o Buraco na Árvore Dela\": Posição sobreposta 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%.\n2. Os \"Bônus do evento\" de diferentes Corpos Despertos ou Rodas do destino são somados.\n3. Em especial, a recompensa de primeira conclusão do desafio de dificuldade de loucura não é afetada pelo \"Bônus do evento\".\n\n<Title:Navegação na consciência>\n1. Durante o evento, \"Os Diários de uma Princesa\" pode ser desbloqueado gratuitamente.\n2. Após o término do evento, o progresso de investigação de \"Os Diários de uma Princesa\" será preservado. Também é possível obter as mesmas recompensas de investigação do período do evento ao concluir os eventos de investigação não finalizados durante o evento. Se \"Os Diários de uma Princesa\" não tiver sido desbloqueado durante o evento, ainda será possível desbloqueá-lo após o término do evento consumindo \"Ponto de partida real\" × 3.\n3. Independentemente de estar ou não dentro do período do evento, ao concluir \"Navegação na consciência: Os Diários de uma Princesa\", você poderá obter a \"Ordem de chave: Mal Nascido da Noite\"."
  },
  Activity_151849_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_151850_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_151850_ActivityPlot = {
    Text = "Após a compra, \"Vivian\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_151851_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_151852_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_151852_ActivityPlot = {
    Text = "Após a compra, \"Vivian\" pode ativar\n<BlueQuality:Surto Psíquico +4, Desbloquear Explosão Superalimentada>"
  },
  Activity_152045_ActivityName = {
    Text = "Se a Glória Desvanecer"
  },
  Activity_152045_ActivityPlot = {
    Text = "Ao longo das eras, inúmeros poetas cantaram louvores aos cavaleiros, tecendo seus contos em baladas oníricas.\nNo entanto, alguns, desde o início de sua jornada, foram privados até mesmo do direito de sonhar."
  },
  Activity_152045_ActivityStageEndContent = {
    Text = "O evento terminou. Atualmente, apenas a \"Mochila do Mascate\" está disponível."
  },
  Activity_152045_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\nDurante o evento, os Guardiões do segredo podem coletar a moeda do evento \"Medalha Antiga\" por meio da jogabilidade por tempo limitado \"Busca pelo Graal\" e de \"Conquistas\". A \"Medalha Antiga\" pode ser trocada por recompensas generosas na \"Mochila do Mascate\", incluindo a Roda do destino SR exclusiva do evento \"À Sombra do Passado\", \"Núcleo Imaculado\", \"Núcleo de Lumen\", \"Fragmentos de Pedra Sábia\", \"Cristal de Mimese\" e muito mais.\nDurante o evento, concluir tarefas em \"Conquistas\" concede o avatar exclusivo do evento \"Por nome da Chave de Prata: Ogier: Oathbound\", a Roda do destino SR exclusiva do evento \"À Sombra do Passado\", Núcleo de prata e uma grande quantidade da moeda do evento \"Medalha Antiga\".\n\n<Title:Duração do Evento>\n21 de setembro, às 9:00 – 19 de outubro, às 9:00 (GMT+8): Todo o conteúdo do evento está disponível.\n19 de outubro, às 9:00 – 26 de outubro, às 9:00 (GMT+8): Apenas a \"Mochila do Mascate\" e \"Conquistas\" permanecem disponíveis; todo o restante do conteúdo foi encerrado e não pode mais ser acessado.\n\n<Title:Busca pelo Graal>\n\"Busca pelo Graal\" contém 9 fases, com 1 fase sendo desbloqueada automaticamente a cada dia.\nCada desafio consome 120 Lingfétide. Desafiar fases diferentes concede diferentes drops de materiais, além da moeda do evento \"Medalha Antiga\".\nAs fases de evento deste evento são fases de combate direto com materiais e podem ser Reproduzidas após a conclusão! Cada \"Reproduzir\" consome 120 Lingfétide.\nAtenção: A Taxa de Sincronização não pode ser obtida ao usar a função \"Reproduzir\".\n\n<Title:Bônus do Evento>\nOs Guardiões do segredo que possuírem Corpos Despertos ou Rodas do Destino específicos (não é necessário mobilizá-los) podem receber bônus de drop adicionais para \"Medalha Antiga\" nas recompensas de missões de fase de \"Busca pelo Graal\" (incluindo Reproduzir). Os bônus específicos são os seguintes: Corpo Desperto \"Ogier: Oathbound\": Despertar Espiritual 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%. Roda do destino SSR \"Sempre em Direção ao Sol\": Posição sobreposta 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%. Roda do destino SR \"À Sombra do Passado\": Posição sobreposta 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%.\nOs \"Bônus do Evento\" de diferentes Corpos Despertos são calculados de forma cumulativa.\nEm especial, as recompensas de primeira conclusão dos desafios de dificuldade de loucura não são afetadas pelo \"Bônus do Evento\".\n\n<Title:Mochila do Mascate>\nA \"Mochila do Mascate\" só estará disponível de 21 de setembro, às 9:00, até 26 de outubro, às 9:00 (GMT+8).\nApós 26 de outubro, às 9:00 (GMT+8), quaisquer unidades de \"Medalha Antiga\" restantes não trocadas serão convertidas a uma taxa de 40 Cupom de ouro rosa por unidade. Guardiões do segredo, por favor, verifiquem seu correio."
  },
  Activity_152045_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_152381_ActivityName = {
    Text = "Texto temporário"
  },
  Activity_152381_ActivityTips = {
    Text = "<Title: Texto temporário>\n·Esta Jornada por Tempo Limitado inclui 8 pacotes. O primeiro pode ser coletado gratuitamente, enquanto os pacotes de 2 a 8 só podem ser coletados após a compra de \"Texto temporário\".\n·Após comprar \"Texto temporário\", você poderá coletar imediatamente a recompensa do segundo pacote; será necessário esperar um determinado período para poder coletar cada um dos pacotes seguintes.\n·Ao comprar \"Texto temporário\" antes de 30 de novembro, às 9:00, você também receberá recompensas adicionais: avatar exclusivo \"Texto temporário\" e 10 \"Convites do invisível\"!\n·A compra de \"Texto temporário\" está sujeita a um prazo; após esse prazo, não será mais possível comprá-lo. Guardiões do segredo, considerem comprá-lo antes de 4 de janeiro, às 9:00. Após a compra, o fim desta Jornada por Tempo Limitado será prorrogado até 11 de janeiro, às 9:00, dando a todos os Guardiões do segredo mais tempo para coletar as recompensas!"
  },
  Activity_152381_BannerText = {
    Text = "Jornada Especial da Atividade por Tempo Limitado!"
  },
  Activity_152738_ActivityName = {
    Text = "Texto temporário"
  },
  Activity_152738_ActivityTips = {
    Text = "<Title:Regras da atividade>\n·Durante a atividade \"Texto temporário\", os Guardiões do segredo podem usar a equipe predefinida do sistema, que inclui Tai Sui, para jogar as fases designadas quantas vezes quiserem.\n·Não é possível alterar os Corpos Despertos da Formação ao jogar as fases da atividade.\n<Title:Recompensas da atividade>\n·Após concluir um desafio de fase pela primeira vez, você poderá coletar as recompensas de teste na tela da atividade."
  },
  Activity_152813_ActivityName = {
    Text = "Texto temporário"
  },
  Activity_152813_ActivityPlot = {
    Text = "Texto temporário"
  },
  Activity_152813_ActivityStageEndContent = {
    Text = "O evento terminou. Apenas a \"Loja de Trocas do Evento Taisui\" continua disponível."
  },
  Activity_152813_ActivityTips = {
    Text = "<Title:Apresentação da atividade>\n1, Durante a atividade, os Guardiões do segredo podem coletar a moeda da atividade \"Token do evento Tai Sui\" nos modos de jogo por tempo limitado \"Atividade de jogo do evento Tai Sui\" e em \"Conquistas\". Os \"Tokens do evento Tai Sui\" podem ser trocados por recompensas valiosas na \"Loja de Trocas do evento Tai Sui\", incluindo a Roda do destino SR limitada do evento \"Roda do destino SR de Tai Sui\", \"Núcleo Imaculado\", \"Núcleo de Lumen\", \"Fragmentos de Pedra Sábia\", \"Cristal de Mimese\" e muito mais.\n2, Durante a atividade, ao concluir as tarefas de \"Conquistas\", você poderá obter o avatar limitado do evento \"Por nome da Chave de Prata: Tai Sui\", a Roda do destino SR limitada do evento \"Roda do destino SR de Tai Sui\", Núcleos de prata e uma grande quantidade da moeda da atividade \"Token do evento Tai Sui\".\n\n<Title:Período da atividade>\n1, De 25 de janeiro, às 9:00, a 22 de fevereiro, às 9:00 (GMT+8), todo o conteúdo da atividade estará disponível.\n2, De 22 de fevereiro, às 9:00, a 1º de março, às 9:00 (GMT+8), somente a \"Loja de Trocas do evento Tai Sui\" e as \"Conquistas\" permanecerão disponíveis; todo o restante do conteúdo estará concluído e não poderá ser acessado.\n\n<Title: Texto temporário>\n1, A \"Entrada das fases do evento Tai Sui\" contém 9 fases, com uma sendo desbloqueada automaticamente por dia.\n2, Cada desafio consome \"Lingfétide\" × 120. Além de obter materiais diferentes ao desafiar fases diferentes, você também receberá a moeda da atividade \"Token do evento Tai Sui\".\n3, As fases desta atividade são fases de materiais com combate direto. Após concluir, elas podem ser reproduzidas! Cada \"Reproduzir\" consome \"Lingfétide\" × 120.\n4, Atenção: não é possível obter Taxa de Sincronização ao usar a função \"Reproduzir\".\n\n<Title: Bônus da atividade>\n1, Ter um Corpo Desperto ou uma Roda do destino específica (não é necessário colocá-los em formação) concede um bônus de drop adicional de \"Token do evento Tai Sui\" nas recompensas das tarefas das fases da \"Entrada das fases do evento Tai Sui\" (inclusive ao reproduzi-las). Os bônus são os seguintes:\n· Corpo Desperto \"Tai Sui\": Despertar Espiritual 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\n· Roda do destino SSR \"Arma exclusiva de Tai Sui\": Posição sobreposta 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\n· Roda do destino SR \"Roda do destino SR de Tai Sui\": Posição sobreposta 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\n2, Os \"Bônus da atividade\" de Corpos Despertos diferentes são cumulativos.\n3, Em especial, as recompensas por concluir pela primeira vez os desafios na dificuldade de loucura não são afetadas pelos \"Bônus da atividade\".\n\n<Title: Mochila do Mascate>\n1, A \"Loja de Trocas do evento Tai Sui\" ficará aberta somente de 25 de janeiro, às 9:00, a 1º de março, às 9:00 (GMT+8).\n2, Após 1º de março, às 9:00 (GMT+8), os \"Tokens do evento Tai Sui\" restantes que não tiverem sido trocados serão recolhidos à proporção de 40 \"Cupons de ouro rosa\" por token. Guardiões do segredo, não se esqueçam de verificar o correio."
  },
  Activity_152813_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_152953_ActivityName = {
    Text = "Anatomista da Alma"
  },
  Activity_152953_ActivityTips = {
    Text = "<Title:Visão geral do evento>\n1. Após concluir as tarefas designadas do Diário do Guardião do Segredo, os Guardiões do segredo podem resgatar recompensas em \"Anatomista da Alma\".\n2. \"Anatomista da Alma\" terminará em 16 de novembro, às 9:00.\n3. Desbloqueie o \"Arquivo Avançado\" para resgatar recompensas extras ao concluir tarefas.\n4. Atenção: o \"Arquivo Avançado\" desbloqueado neste evento só é válido durante este evento. Guardiões do segredo, usem-no com responsabilidade."
  },
  Activity_152953_BannerText = {
    Text = "Jornada Especial da Atividade por Tempo Limitado!"
  },
  Activity_153012_ActivityName = {
    Text = "O Lado Sombrio da Tela·clon"
  },
  Activity_153012_ActivityPlot = {
    Text = "Uma explosão nuclear de cores, uma loucura de formas. \n Uma tela quase normal, manchada por toques de sangue, \n sob a espátula, almas penadas tremem e sussurram no lado escuro da tela. \n A arte mais verdadeira e perfeita está escondida atrás da loucura e do absurdo, \n apenas a loucura que rasga a superfície pode revelar o interior do mundo."
  },
  Activity_153012_ActivityStageEndContent = {
    Text = "Evento encerrado, apenas disponível para \"Ateliê de Pikman\""
  },
  Activity_153012_ActivityTips = {
    Text = "<Title:Visão geral do evento>\n1. Durante o evento, os Guardiões do segredo podem obter as moedas do evento \"Tingimento da Realidade\", \"Tinta do Sonho Fantasmal\" e \"Infecção de Loucura\" por meio das atividades por tempo limitado \"Rolo do Outro Mundo\" e \"Recompensas de conquistas\". Elas podem ser usadas para comprar itens no \"Ateliê do Pikman\", incluindo a Roda do destino SR exclusiva do evento \"Pincel do desejo\", Núcleo de Lumen, Núcleo Imaculado e muito mais.\n2. Durante o evento, \"Navegação na consciência: Ilustração do Mundo Deformado\" fica disponível gratuitamente por tempo limitado. Ao concluir conquistas do evento, você também receberá o avatar exclusivo do evento \"Por nome da Chave de Prata: Pickman\"!\n\n<Title:Duração do evento>\n1. De 2 de novembro, às 9:00, a 30 de novembro, às 9:00 (GMT+8), todas as atividades do evento estarão disponíveis.\n2. De 30 de novembro, às 9:00, a 7 de dezembro, às 9:00 (GMT+8), apenas o \"Ateliê do Pikman\" e as Recompensas de conquistas estarão disponíveis.\n\n<Title:Rolo do Outro Mundo>\n1. O \"Rolo do Outro Mundo\" tem 7 fases, com 1 fase desbloqueada automaticamente por dia.\n2. Cada desafio consome 120 Lingfétide, e os desafios concluídos com sucesso concedem moedas do evento.\n3. Após concluir uma fase, a função \"Reproduzir\" dessa fase será desbloqueada. Atenção: usar a função \"Reproduzir\" não concede Taxa de Sincronização.\n4. Você pode contar com a assistência de Ex-Alunos para concluir as fases com mais facilidade.\n\n<Title:Ateliê do Pikman>\n1. O \"Ateliê do Pikman\" tem três lojas, que abrem nos seguintes horários:\n \"Ateliê da Realidade\": abre às 9:00 de 2 de novembro.\n \"Ateliê do Sonho Fantasmal\": abre às 9:00 de 3 de novembro.\n \"Ateliê da Loucura\": abre às 9:00 de 4 de novembro.\n2. Cada troca consome 750 \"Tingimento da Realidade\"/\"Tinta do Sonho Fantasmal\"/\"Infecção de Loucura\" e concede aleatoriamente cinco recompensas de itens do ateliê.\n3. As recompensas de itens de cada ateliê são divididas em \"Item Especial\" e \"Itens comuns\". Ao redefinir, a quantidade restante das recompensas de itens especiais pode ser restaurada ao limite máximo. As regras específicas são as seguintes:\n(1) Nas duas primeiras redefinições: quando não restarem itens especiais, os Guardiões do segredo podem optar por redefinir, restaurando as quantidades restantes de \"Item Especial\" e \"Itens comuns\" ao limite máximo, ou continuar trocando. Quando não restarem itens comuns, será necessário redefinir para continuar trocando.\n(2) A partir da terceira redefinição: só será possível redefinir quando não restarem itens comuns, restaurando a quantidade restante de itens comuns ao limite máximo. Os itens especiais não serão mais redefinidos.\n\n<Title:Bônus do evento>\n1. Os Guardiões do segredo que possuírem Corpos Despertos ou Rodas do destino específicos (não é necessário colocá-los em combate) receberão bônus adicionais de obtenção de \"Tingimento da Realidade\", \"Tinta do Sonho Fantasmal\" e \"Infecção de Loucura\" nas recompensas de tarefas de \"Rolo do Outro Mundo\". Os bônus específicos são os seguintes:\nCorpo Desperto \"Pickman\": Despertar Espiritual 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%.\nRoda do destino SSR \"Paradoxo do Realismo\": Posição sobreposta 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%.\nRoda do destino SR \"Pincel do desejo\": Posição sobreposta 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%.\n2. Os \"Bônus do evento\" de diferentes Corpos Despertos ou Rodas do destino são calculados de forma cumulativa.\n3. Observe que as recompensas por concluir pela primeira vez desafios de dificuldade de loucura não serão afetadas pelos \"Bônus do evento\".\n\n<Title:Navegação na consciência>\n1. Durante o evento, \"Navegação na consciência: Ilustração do Mundo Deformado\" pode ser desbloqueada gratuitamente.\n2. Após o fim do evento, o progresso da Operação de investigação de \"Navegação na consciência: Ilustração do Mundo Deformado\" será mantido. Concluir Investigações de eventos que não foram concluídas durante o evento ainda concederá as mesmas recompensas de investigação disponíveis durante o evento. Se \"Navegação na consciência: Ilustração do Mundo Deformado\" não tiver sido desbloqueada durante o evento, ainda será possível desbloqueá-la depois, consumindo \"Ponto de partida real\" *3.\n3. Independentemente de ser durante o evento ou não, após concluir \"Navegação na consciência: Ilustração do Mundo Deformado\", você poderá obter \"Ordem de chave: Cores do mundo ilusório\"."
  },
  Activity_153012_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_153013_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_153830_ActivityName = {
    Text = "Texto temporário"
  },
  Activity_153830_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Origem: Poder Real\", os Guardiões do segredo podem usar equipes predefinidas pelo sistema que incluem Origem: Poder Real para experienciar níveis designados um número ilimitado de vezes.\nAo experienciar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não podem ser feitos.\n<Title:Recompensas do Evento>\nApós completar o desafio do nível pela primeira vez, você pode reivindicar as recompensas de demonstração na interface do evento."
  },
  Activity_153831_ActivityName = {
    Text = "Texto temporário"
  },
  Activity_153831_ActivityPlot = {
    Text = "Texto temporário"
  },
  Activity_153831_ActivityStageEndContent = {
    Text = "Evento encerrado, apenas disponível para \"Texto Temporário\""
  },
  Activity_153831_ActivityTips = {
    Text = "<Title:Resumo do Evento>\nTexto Temporário"
  },
  Activity_153831_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_153832_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_153832_ActivityPlot = {
    Text = "Após a compra, \"Tulu: Soberano\" pode ativar\n<BlueQuality:Surto Psíquico +4>, desbloqueando a Fúria Explosiva excessiva"
  },
  Activity_153833_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_153833_ActivityPlot = {
    Text = "Após a compra, \"Tulu: Soberano\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_153980_ActivityName = {
    Text = "Pacote Atividade Despertar Reedição"
  },
  Activity_15788_ActivityName = {
    Text = "Estética da alquimia"
  },
  Activity_15788_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Estética da alquimia\", após o Guardião de Segredos concluir a \"Busca de cupons de ouro\", algumas recompensas de materiais serão dobradas, até 3 vezes por dia.\n2. As chances de recompensa dobrada não utilizadas no dia serão redefinidas às 9:00 (GMT+8) do dia seguinte, então lembre-se de usá-las a tempo～"
  },
  Activity_15791_ActivityName = {
    Text = "Eclodimento de Conhecimento"
  },
  Activity_15791_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Eclodimento de Conhecimento\", após o Guardião concluir a \"Preparação e tempera\", algumas recompensas de materiais serão dobradas, até 3 vezes por dia.\n2. As chances de recompensa dobrada não utilizadas no dia serão redefinidas às 9:00 (GMT+8) do dia seguinte, então lembre-se de usá-las a tempo～"
  },
  Activity_15793_ActivityName = {
    Text = "Sombra da cidade chuvosa"
  },
  Activity_15793_ActivityPlot = {
    Text = "Toda noite chuvosa é acompanhada de decepção e solidão.\nAlguns perdem o amor, outros perdem a dignidade.\nE alguns perdem a cabeça."
  },
  Activity_15793_ActivityTips = {
    Text = "<Title:Condições de Participação>\nConclua a \"Operação de investigação\" 2–9 (Normal) para participar.\n<Title:Investigação de eventos>\nDurante o período do evento, uma nova investigação de eventos em \"Sombras da Cidade da Chuva\" será lançada diariamente. Guardiões do segredo podem desbloquear e investigar sem consumir inventário. Após concluir a investigação de eventos, recompensas como Núcleo Imaculado, Medalha de investigação e Experiência do Guardião de Segredos podem ser obtidas.\nApós o término do evento, o progresso de investigação de \"Sombras da Cidade da Chuva\" será mantido. Guardiões do segredo podem consumir Perolas de Erosão no Registro da força-tarefa para desbloquear investigações não concluídas. Concluir investigações de eventos não concluídas durante o período do evento também concederá recompensas consistentes com as do evento.<Title:Recompensas por Tempo Limitado>\nRecompensas por tempo limitado estarão disponíveis durante o evento. Guardiões do segredo podem obter Núcleo Imaculado, pedra Filosofal e Prata após concluir \"Sombras da Cidade da Chuva\" (modo Normal) e completar investigações de eventos de \"Sombras da Cidade da Chuva\"! Recompensas por tempo limitado estão disponíveis apenas durante o período do evento e não podem ser concluídas ou reivindicadas após o término do evento."
  },
  Activity_15793_UnlockConditionExplanation = {
    Text = "Desbloqueia após completar a Trama Principal 2–9: Normal"
  },
  Activity_15797_ActivityName = {
    Text = "Soberano do Sono"
  },
  Activity_15797_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"O Senhor Adormecido\", os Guardiões do segredo podem usar formações predefinidas do sistema que incluem Tulu para experimentar fases designadas indefinidamente.\nAo experimentar as fases do evento, ajustes nos Corpos Despertos na formação não são permitidos.\n<Title:Recompensas do Evento>\nApós completar o desafio da fase com sucesso pela primeira vez, os jogadores podem reivindicar as recompensas de teste na interface do evento."
  },
  Activity_15805_ActivityName = {
    Text = "Viagem pela Cidade Neblinosa"
  },
  Activity_15805_ActivityTips = {
    Text = "Regras do Evento:\n1. Complete tarefas para reivindicar recompensas na Viagem pela Cidade Neblinosa\n2. A Viagem pela Cidade Neblinosa permanece acessível permanentemente\n3. Desbloqueie o Arquivo Avançado para ganhar recompensas extras ao completar tarefas\nAtenção: O Arquivo Avançado ativado só tem efeito neste evento de diário."
  },
  Activity_15809_ActivityName = {
    Text = "Brotinho Estelar (Expirado)"
  },
  Activity_15809_ActivityTips = {
    Text = "Regras do evento:\nApós o Guardião de Segredos completar as tarefas designadas, as recompensas podem ser resgatadas em \"Broto Nascido nas Estrelas\"."
  },
  Activity_15818_ActivityName = {
    Text = "Escultor (Expirado)"
  },
  Activity_15818_ActivityTips = {
    Text = "Regras do evento:\nApós o Guardião de Segredos completar as tarefas designadas, as recompensas podem ser resgatadas em \"A Escultora\"."
  },
  Activity_15821_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_15821_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_15825_ActivityName = {
    Text = "Poema sem nome (Expirado)"
  },
  Activity_15825_ActivityTips = {
    Text = "Regras do evento:\nApós o Guardião de Segredos completar as tarefas designadas, as recompensas podem ser resgatadas em \"Poema Sem Nome\"."
  },
  Activity_15828_ActivityName = {
    Text = "Cerimônia de entrada"
  },
  Activity_15828_ActivityTips = {
    Text = "\nRegras do Evento:\n1. Guardiões do segredo podem coletar recompensas na \"Cerimônia de entrada\" quando o Nível do Guardião atingir 5/15/25/35/45/55. \n2. Experiência do Guardião de Segredos pode ser obtida ao completar fases da história principal e interlúdios."
  },
  Activity_20344_ActivityName = {
    Text = "Primeira vez sem luz"
  },
  Activity_20344_ActivityTips = {
    Text = "Regras do Evento:\n1. Complete tarefas para reivindicar recompensas em Primeira vez sem luz\n2. Primeira vez sem luz permanece acessível permanentemente"
  },
  Activity_20683_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_20683_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", após o Guardião de Segredos concluir o \"Resíduo dimensional\", algumas recompensas de materiais serão dobradas, até 3 vezes por dia.\n2. As chances de recompensa dobrada não utilizadas no dia serão redefinidas às 9:00 (GMT+8) do dia seguinte, então lembre-se de usá-las a tempo～"
  },
  Activity_20684_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_20684_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", após o Guardião de Segredos concluir a \"Garganta de Schwarzschild\", algumas recompensas de materiais serão dobradas, até 3 vezes por dia.\n2. As chances de recompensa dobrada não utilizadas no dia serão redefinidas às 9:00 (GMT+8) do dia seguinte, então lembre-se de usá-las a tempo～"
  },
  Activity_20685_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_20685_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", após o Guardião de Segredos concluir o \"Resíduo orgânico\", algumas recompensas de materiais serão dobradas, até 3 vezes por dia.\n2. As chances de recompensa dobrada não utilizadas no dia serão redefinidas às 9:00 (GMT+8) do dia seguinte, então lembre-se de usá-las a tempo～"
  },
  Activity_20686_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_20686_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", após o Guardião de Segredos concluir as \"Ruínas de Ponape\", algumas recompensas de materiais serão dobradas, até 3 vezes por dia.\n2. As chances de recompensa dobrada não utilizadas no dia serão redefinidas às 9:00 (GMT+8) do dia seguinte, então lembre-se de usá-las a tempo～"
  },
  Activity_20687_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_20687_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", após o Guardião de Segredos concluir o \"Cluster caótico\", algumas recompensas de materiais serão dobradas, até 3 vezes por dia.\n2. As chances de recompensa dobrada não utilizadas no dia serão redefinidas às 9:00 (GMT+8) do dia seguinte, então lembre-se de usá-las a tempo～"
  },
  Activity_20688_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_20688_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", após o Guardião de Segredos concluir o \"Ninho de Vermes\", algumas recompensas de materiais serão dobradas, até 3 vezes por dia.\n2. As chances de recompensa dobrada não utilizadas no dia serão redefinidas às 9:00 (GMT+8) do dia seguinte, então lembre-se de usá-las a tempo～"
  },
  Activity_20689_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_20689_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", após o Guardião de Segredos concluir o \"Resíduo das Profundezas\", algumas recompensas de materiais serão dobradas, até 3 vezes por dia.\n2. As chances de recompensa dobrada não utilizadas no dia serão redefinidas às 9:00 (GMT+8) do dia seguinte, então lembre-se de usá-las a tempo～"
  },
  Activity_20690_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_20690_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", após o Guardião de Segredos concluir o \"Resíduo turvo\", algumas recompensas de materiais serão dobradas, até 3 vezes por dia.\n2. As chances de recompensa dobrada não utilizadas no dia serão redefinidas às 9:00 (GMT+8) do dia seguinte, então lembre-se de usá-las a tempo～"
  },
  Activity_20691_ActivityName = {
    Text = "Caçadora de Caveiras"
  },
  Activity_20691_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Caçadora de Crânios\", Guardiões do segredo podem usar equipes predefinidas pelo sistema que incluem Daffodil para experimentar níveis designados infinitamente.\nAo experimentar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não são permitidos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, os jogadores podem reivindicar recompensas de teste na interface do evento."
  },
  Activity_21502_ActivityName = {
    Text = "Apóstolo do Mar"
  },
  Activity_21502_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Apóstolo do Mar\", os Guardiões podem usar equipes predefinidas pelo sistema que incluem Miryam para experimentar níveis designados infinitamente.\nAo experimentar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não são permitidos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, os jogadores podem reivindicar recompensas de teste na interface do evento."
  },
  Activity_21781_ActivityName = {
    Text = "Estudo à escolha"
  },
  Activity_21781_ActivityPlot = {
    Text = "Complete tarefas, reivindique 1 Corpo Desperto SSR do \"Estudo de domínio\" ou Roda do destino da \"Fase de Rotação\"!"
  },
  Activity_21781_ActivityTips = {
    Text = "Regras do Evento:\n1. Acumular 50 Despertares, fazer login por 3 dias e fazer login por 7 dias concederá recompensas do \"Parque Prototípico\". O \"Parque Prototípico\" pode ser usado em \"Suprimentos: Consumíveis.\" Ao usar, você pode selecionar 1 Corpo Desperto específico do \"Estudo de domínio\" para Despertar.\n2. Acumular 300 Despertares, 1000 Despertares e fazer login por 30 dias concederá recompensas do \"Livro de rotação\". O \"Livro de rotação\" pode ser usado em \"Suprimentos: Consumíveis.\" Ao usar, você pode selecionar 1 Roda do destino específica da \"Fase de Rotação\" para obter."
  },
  Activity_22367_ActivityName = {
    Text = "Eclodimento de Conhecimento"
  },
  Activity_22367_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Eclodimento de Conhecimento\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Preparação e tempera\", sem limite diário."
  },
  Activity_23671_ActivityName = {
    Text = "Duelo Profundo"
  },
  Activity_23671_ActivityPlot = {
    Text = "Durante o evento, a Experiência do Guardião de Segredos obtida pelo Guardião de Segredos através do \"Mergulho Fantasmal\" e da \"Fase de Duelo\" será dobrada, com o limite diário aumentado para 480 pontos."
  },
  Activity_23671_ActivityTips = {
    Text = "\nRegras do evento:\n1. Durante o evento \"Mergulho Fantasmal e Fase de Duelo\", o Guardião de Segredos receberá o dobro de Experiência do Guardião de Segredos no \"Mergulho Fantasmal\" e na \"Fase de Duelo\", com o limite diário aumentado para 480 pontos. Se a disciplina principal também estiver desbloqueada, a Experiência do Guardião de Segredos obtida por essa via será dobrada novamente, com o limite diário permanecendo em 480 pontos.\n2. A Experiência do Guardião de Segredos dobrada não utilizada no dia será redefinida às 9:00 (GMT+8) do dia seguinte, então lembre-se de usá-la a tempo, Guardião de Segredos～"
  },
  Activity_23693_ActivityName = {
    Text = "Descendente Pálido"
  },
  Activity_23693_ActivityPlot = {
    Text = "Diz a lenda que sob Londinium existe uma única Porta.\nEla leva ao domínio da Senhora Pálida..."
  },
  Activity_23693_ActivityTips = {
    Text = "<Title:Condições de Participação>\nA participação estará disponível após concluir o modo normal da navegação na consciência \"O Desejo do Cavaleiro\".\n<Title:Investigações de eventos>\nDurante o período do evento, uma nova investigação de eventos será lançada diariamente em \"Descendente Pálido\". Guardiões do segredo podem desbloquear e conduzir investigações sem consumir inventário, e concluir investigações de eventos concederá recompensas como Núcleos Imaculados, Medalhas de investigação e Experiência do Guardião de Segredos.\nApós o término do evento, o progresso de investigação em \"Descendente Pálido\" será preservado. Guardiões do segredo podem desbloquear investigações bloqueadas na navegação na consciência consumindo Perolas de Erosão, e concluir investigações de eventos não finalizadas durante o período do evento também concederá recompensas de investigação consistentes com as disponíveis durante o evento.<Title:Recompensas por Tempo Limitado>\nRecompensas por tempo limitado estarão disponíveis durante o período do evento. Guardiões do segredo podem receber recompensas de Trava de cabeça Sombria e Prata após concluir o modo normal de \"Descendente Pálido\" e finalizar suas investigações de eventos! Recompensas por tempo limitado estão disponíveis apenas durante o evento e não podem ser concluídas ou reivindicadas após o término."
  },
  Activity_23693_UnlockConditionExplanation = {
    Text = "Conclua a Navegação na consciência \"O Desejo do Cavaleiro\" para desbloquear"
  },
  Activity_23723_ActivityName = {
    Text = "Tempestade iminente"
  },
  Activity_23723_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento, o Capítulo 5 da Operação de investigação estará temporariamente fechado. A Ordem de chave \"Obsessão Eterna\" poderá ser obtida temporariamente ao concluir o Capítulo 4 da Operação de investigação.\n2. Após o término do evento, o Capítulo 5 da Operação de investigação será reaberto, e a Ordem de chave \"Obsessão Eterna\" voltará a exigir a conclusão do Capítulo 5 da Operação de investigação.\n3. Além disso, todas as Recompensas de conquista do Capítulo 5, Conquistas de Fase, recompensas de exploração e Recompensas de conclusão obtidas anteriormente serão mantidas. Quando reabrir (atualmente previsto para 27 de dezembro), o progresso concluído relacionado será transferido na medida do possível, portanto não será necessário refazê-los."
  },
  Activity_23870_ActivityName = {
    Text = "Fase de dedução"
  },
  Activity_23870_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento, complete as missões do evento para receber recompensas.\n2. Após o término do evento, as recompensas do evento não resgatadas não poderão mais ser obtidas. Guardiões do segredo, lembrem-se de resgatá-las a tempo～"
  },
  Activity_23936_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_23936_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Resíduo das Profundezas\", sem limite diário."
  },
  Activity_23937_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_23937_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa de materiais (excluindo Experiência do Guardião de Segredos e Cupom de ouro rosa) ao investigar ou Recriar em \"Cluster caótico\", sem limite diário."
  },
  Activity_23938_ActivityName = {
    Text = "Duelo Profundo"
  },
  Activity_23938_ActivityPlot = {
    Text = "Durante o evento, a Experiência do Guardião de Segredos obtida pelo Guardião de Segredos através do \"Mergulho Fantasmal\" e da \"Fase de Duelo\" será dobrada, com o limite diário aumentado para 480 pontos."
  },
  Activity_23938_ActivityTips = {
    Text = "\nRegras do evento:\n1. Durante o evento \"Mergulho Fantasmal e Fase de Duelo\", o Guardião de Segredos receberá o dobro de Experiência do Guardião de Segredos no \"Mergulho Fantasmal\" e na \"Fase de Duelo\", com o limite diário aumentado para 480 pontos. Se a disciplina principal também estiver desbloqueada, a Experiência do Guardião de Segredos obtida por essa via será dobrada novamente, com o limite diário permanecendo em 480 pontos.\n2. A Experiência do Guardião de Segredos dobrada não utilizada no dia será redefinida às 9:00 (GMT+8) do dia seguinte, então lembre-se de usá-la a tempo, Guardião de Segredos～"
  },
  Activity_23939_ActivityName = {
    Text = "Duelo Profundo"
  },
  Activity_23939_ActivityPlot = {
    Text = "Durante o evento, a Experiência do Guardião de Segredos obtida pelo Guardião de Segredos através do \"Mergulho Fantasmal\" e da \"Fase de Duelo\" será dobrada, com o limite diário aumentado para 480 pontos."
  },
  Activity_23939_ActivityTips = {
    Text = "\nRegras do evento:\n1. Durante o evento \"Mergulho Fantasmal e Fase de Duelo\", o Guardião de Segredos receberá o dobro de Experiência do Guardião de Segredos no \"Mergulho Fantasmal\" e na \"Fase de Duelo\", com o limite diário aumentado para 480 pontos. Se a disciplina principal também estiver desbloqueada, a Experiência do Guardião de Segredos obtida por essa via será dobrada novamente, com o limite diário permanecendo em 480 pontos.\n2. A Experiência do Guardião de Segredos dobrada não utilizada no dia será redefinida às 9:00 (GMT+8) do dia seguinte, então lembre-se de usá-la a tempo, Guardião de Segredos～"
  },
  Activity_23940_ActivityName = {
    Text = "Eclodimento de Conhecimento"
  },
  Activity_23940_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Eclodimento de Conhecimento\", após o Guardião concluir a \"Preparação e tempera\", algumas recompensas de materiais serão dobradas, até 3 vezes por dia.\n2. As chances de recompensa dobrada não utilizadas no dia serão redefinidas às 9:00 (GMT+8) do dia seguinte, então lembre-se de usá-las a tempo～"
  },
  Activity_23941_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_23941_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa de materiais (excluindo Experiência do Guardião de Segredos e Cupom de ouro rosa) ao investigar ou Recriar em \"Garganta de Schwarzschild\", sem limite diário."
  },
  Activity_23942_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_23942_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", após o Guardião de Segredos concluir o \"Ninho de Vermes\", algumas recompensas de materiais serão dobradas, até 3 vezes por dia.\n2. As chances de recompensa dobrada não utilizadas no dia serão redefinidas às 9:00 (GMT+8) do dia seguinte, então lembre-se de usá-las a tempo～"
  },
  Activity_23943_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_23943_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Resíduo dimensional\", sem limite diário."
  },
  Activity_23944_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_23944_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Resíduo orgânico\", sem limite diário."
  },
  Activity_23945_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_23945_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", após o Guardião de Segredos concluir o \"Resíduo turvo\", algumas recompensas de materiais serão dobradas, até 3 vezes por dia.\n2. As chances de recompensa dobrada não utilizadas no dia serão redefinidas às 9:00 (GMT+8) do dia seguinte, então lembre-se de usá-las a tempo～"
  },
  Activity_23946_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_23946_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Resíduo dimensional\", sem limite diário."
  },
  Activity_23947_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_23947_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Ruínas de Ponape\", sem limite diário."
  },
  Activity_23948_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_23948_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Cluster caótico\", sem limite diário."
  },
  Activity_23949_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_23949_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Resíduo turvo\", sem limite diário."
  },
  Activity_23950_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_23950_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Resíduo das Profundezas\", sem limite diário."
  },
  Activity_23951_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_23951_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Cluster caótico\", sem limite diário."
  },
  Activity_23953_ActivityName = {
    Text = "Duelo Profundo"
  },
  Activity_23953_ActivityPlot = {
    Text = "Durante o evento, a Experiência do Guardião de Segredos obtida pelo Guardião de Segredos através do \"Mergulho Fantasmal\" e da \"Fase de Duelo\" será dobrada, com o limite diário aumentado para 480 pontos."
  },
  Activity_23953_ActivityTips = {
    Text = "\nRegras do evento:\n1. Durante o evento \"Mergulho Fantasmal e Fase de Duelo\", o Guardião de Segredos receberá o dobro de Experiência do Guardião de Segredos no \"Mergulho Fantasmal\" e na \"Fase de Duelo\", com o limite diário aumentado para 480 pontos. Se a disciplina principal também estiver desbloqueada, a Experiência do Guardião de Segredos obtida por essa via será dobrada novamente, com o limite diário permanecendo em 480 pontos.\n2. A Experiência do Guardião de Segredos dobrada não utilizada no dia será redefinida às 9:00 (GMT+8) do dia seguinte, então lembre-se de usá-la a tempo, Guardião de Segredos～"
  },
  Activity_23954_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_23954_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Cluster caótico\", sem limite diário."
  },
  Activity_23955_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_23955_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa de materiais (excluindo Experiência do Guardião de Segredos e Cupom de ouro rosa) ao investigar ou Recriar em \"Resíduo das Profundezas\", sem limite diário."
  },
  Activity_23956_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_23956_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Ruínas de Ponape\", sem limite diário."
  },
  Activity_23957_ActivityName = {
    Text = "Eclodimento de Conhecimento"
  },
  Activity_23957_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Eclodimento de Conhecimento\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Preparação e tempera\", sem limite diário."
  },
  Activity_23958_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_23958_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Resíduo orgânico\", sem limite diário."
  },
  Activity_23959_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_23959_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Garganta de Schwarzschild\", sem limite diário."
  },
  Activity_23960_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_23960_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Ruínas de Ponape\", sem limite diário."
  },
  Activity_23961_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_23961_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Cluster caótico\", sem limite diário."
  },
  Activity_23962_ActivityName = {
    Text = "Eclodimento de Conhecimento"
  },
  Activity_23962_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Eclodimento de Conhecimento\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Preparação e tempera\", sem limite diário."
  },
  Activity_23963_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_23963_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Resíduo das Profundezas\", sem limite diário."
  },
  Activity_23964_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_23964_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Resíduo dimensional\", sem limite diário."
  },
  Activity_23965_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_23965_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Cluster caótico\", sem limite diário."
  },
  Activity_23966_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_23966_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Resíduo dimensional\", sem limite diário."
  },
  Activity_23967_ActivityName = {
    Text = "Duelo Profundo"
  },
  Activity_23967_ActivityPlot = {
    Text = "Durante o evento, a Experiência do Guardião de Segredos obtida pelo Guardião de Segredos através do \"Mergulho Fantasmal\" e da \"Fase de Duelo\" será dobrada, com o limite diário aumentado para 480 pontos."
  },
  Activity_23967_ActivityTips = {
    Text = "\nRegras do evento:\n1. Durante o evento \"Mergulho Fantasmal e Fase de Duelo\", o Guardião de Segredos receberá o dobro de Experiência do Guardião de Segredos no \"Mergulho Fantasmal\" e na \"Fase de Duelo\", com o limite diário aumentado para 480 pontos. Se a disciplina principal também estiver desbloqueada, a Experiência do Guardião de Segredos obtida por essa via será dobrada novamente, com o limite diário permanecendo em 480 pontos.\n2. A Experiência do Guardião de Segredos dobrada não utilizada no dia será redefinida às 9:00 (GMT+8) do dia seguinte, então lembre-se de usá-la a tempo, Guardião de Segredos～"
  },
  Activity_23968_ActivityName = {
    Text = "Eclodimento de Conhecimento"
  },
  Activity_23968_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Eclodimento de Conhecimento\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Preparação e tempera\", sem limite diário."
  },
  Activity_23969_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_23969_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Garganta de Schwarzschild\", sem limite diário."
  },
  Activity_23970_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_23970_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Resíduo das Profundezas\", sem limite diário."
  },
  Activity_23971_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_23971_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Resíduo dimensional\", sem limite diário."
  },
  Activity_23972_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_23972_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Ninho de Vermes\", sem limite diário."
  },
  Activity_23973_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_23973_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa de materiais (excluindo Experiência do Guardião de Segredos e Cupom de ouro rosa) ao investigar ou Recriar em \"Resíduo turvo\", sem limite diário."
  },
  Activity_23974_ActivityName = {
    Text = "Eclodimento de Conhecimento"
  },
  Activity_23974_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Eclodimento de Conhecimento\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Preparação e tempera\", sem limite diário."
  },
  Activity_23975_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_23975_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", após o Guardião de Segredos concluir o \"Resíduo orgânico\", algumas recompensas de materiais serão dobradas, até 3 vezes por dia.\n2. As chances de recompensa dobrada não utilizadas no dia serão redefinidas às 9:00 (GMT+8) do dia seguinte, então lembre-se de usá-las a tempo～"
  },
  Activity_23976_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_23976_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Resíduo das Profundezas\", sem limite diário."
  },
  Activity_23977_ActivityName = {
    Text = "Estética da alquimia"
  },
  Activity_23977_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Estética da alquimia\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Busca de cupons de ouro\", sem limite diário."
  },
  Activity_23978_ActivityName = {
    Text = "Eclodimento de Conhecimento"
  },
  Activity_23978_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Eclodimento de Conhecimento\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Preparação e tempera\", sem limite diário."
  },
  Activity_23979_ActivityName = {
    Text = "Estética da alquimia"
  },
  Activity_23979_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Estética da alquimia\", após o Guardião de Segredos concluir a \"Busca de cupons de ouro\", algumas recompensas de materiais serão dobradas, até 3 vezes por dia.\n2. As chances de recompensa dobrada não utilizadas no dia serão redefinidas às 9:00 (GMT+8) do dia seguinte, então lembre-se de usá-las a tempo～"
  },
  Activity_23980_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_23980_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", após o Guardião de Segredos concluir o \"Cluster caótico\", algumas recompensas de materiais serão dobradas, até 3 vezes por dia.\n2. As chances de recompensa dobrada não utilizadas no dia serão redefinidas às 9:00 (GMT+8) do dia seguinte, então lembre-se de usá-las a tempo～"
  },
  Activity_23981_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_23981_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Resíduo dimensional\", sem limite diário."
  },
  Activity_23982_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_23982_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Ninho de Vermes\", sem limite diário."
  },
  Activity_23983_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_23983_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", após o Guardião de Segredos concluir o \"Resíduo dimensional\", algumas recompensas de materiais serão dobradas, até 3 vezes por dia.\n2. As chances de recompensa dobrada não utilizadas no dia serão redefinidas às 9:00 (GMT+8) do dia seguinte, então lembre-se de usá-las a tempo～"
  },
  Activity_23984_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_23984_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Ninho de Vermes\", sem limite diário."
  },
  Activity_23985_ActivityName = {
    Text = "Eclodimento de Conhecimento"
  },
  Activity_23985_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Eclodimento de Conhecimento\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Preparação e tempera\", sem limite diário."
  },
  Activity_23986_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_23986_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Resíduo turvo\", sem limite diário."
  },
  Activity_23987_ActivityName = {
    Text = "Eclodimento de Conhecimento"
  },
  Activity_23987_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Eclodimento de Conhecimento\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Preparação e tempera\", sem limite diário."
  },
  Activity_23988_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_23988_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Resíduo turvo\", sem limite diário."
  },
  Activity_23989_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_23989_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Ninho de Vermes\", sem limite diário."
  },
  Activity_23990_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_23990_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Garganta de Schwarzschild\", sem limite diário."
  },
  Activity_23991_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_23991_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Ninho de Vermes\", sem limite diário."
  },
  Activity_23992_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_23992_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Resíduo das Profundezas\", sem limite diário."
  },
  Activity_23993_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_23993_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Resíduo orgânico\", sem limite diário."
  },
  Activity_23994_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_23994_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Cluster caótico\", sem limite diário."
  },
  Activity_23995_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_23995_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Garganta de Schwarzschild\", sem limite diário."
  },
  Activity_23996_ActivityName = {
    Text = "Duelo Profundo"
  },
  Activity_23996_ActivityPlot = {
    Text = "Durante o evento, a Experiência do Guardião de Segredos obtida pelo Guardião de Segredos através do \"Mergulho Fantasmal\" e da \"Fase de Duelo\" será dobrada, com o limite diário aumentado para 480 pontos."
  },
  Activity_23996_ActivityTips = {
    Text = "\nRegras do evento:\n1. Durante o evento \"Mergulho Fantasmal e Fase de Duelo\", o Guardião de Segredos receberá o dobro de Experiência do Guardião de Segredos no \"Mergulho Fantasmal\" e na \"Fase de Duelo\", com o limite diário aumentado para 480 pontos. Se a disciplina principal também estiver desbloqueada, a Experiência do Guardião de Segredos obtida por essa via será dobrada novamente, com o limite diário permanecendo em 480 pontos.\n2. A Experiência do Guardião de Segredos dobrada não utilizada no dia será redefinida às 9:00 (GMT+8) do dia seguinte, então lembre-se de usá-la a tempo, Guardião de Segredos～"
  },
  Activity_23997_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_23997_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Ruínas de Ponape\", sem limite diário."
  },
  Activity_23998_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_23998_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa de materiais (excluindo Experiência do Guardião de Segredos e Cupom de ouro rosa) ao investigar ou Recriar em \"Resíduo orgânico\", sem limite diário."
  },
  Activity_23999_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_23999_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Garganta de Schwarzschild\", sem limite diário."
  },
  Activity_24000_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_24000_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Resíduo das Profundezas\", sem limite diário."
  },
  Activity_24001_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_24001_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Cluster caótico\", sem limite diário."
  },
  Activity_24002_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_24002_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Resíduo orgânico\", sem limite diário."
  },
  Activity_24003_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_24003_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Ninho de Vermes\", sem limite diário."
  },
  Activity_24004_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_24004_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Resíduo dimensional\", sem limite diário."
  },
  Activity_24005_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_24005_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Garganta de Schwarzschild\", sem limite diário."
  },
  Activity_24006_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_24006_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Ruínas de Ponape\", sem limite diário."
  },
  Activity_24007_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_24007_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", após o Guardião de Segredos concluir as \"Ruínas de Ponape\", algumas recompensas de materiais serão dobradas, até 3 vezes por dia.\n2. As chances de recompensa dobrada não utilizadas no dia serão redefinidas às 9:00 (GMT+8) do dia seguinte, então lembre-se de usá-las a tempo～"
  },
  Activity_24009_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_24009_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Resíduo orgânico\", sem limite diário."
  },
  Activity_24010_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_24010_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Resíduo turvo\", sem limite diário."
  },
  Activity_24011_ActivityName = {
    Text = "Eclodimento de Conhecimento"
  },
  Activity_24011_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Eclodimento de Conhecimento\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Preparação e tempera\", sem limite diário."
  },
  Activity_24012_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_24012_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Resíduo orgânico\", sem limite diário."
  },
  Activity_24013_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_24013_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Garganta de Schwarzschild\", sem limite diário."
  },
  Activity_24014_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_24014_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Resíduo turvo\", sem limite diário."
  },
  Activity_24015_ActivityName = {
    Text = "Eclodimento de Conhecimento"
  },
  Activity_24015_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Eclodimento de Conhecimento\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Preparação e tempera\", sem limite diário."
  },
  Activity_24016_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_24016_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Resíduo das Profundezas\", sem limite diário."
  },
  Activity_24017_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_24017_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Garganta de Schwarzschild\", sem limite diário."
  },
  Activity_24018_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_24018_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Resíduo turvo\", sem limite diário."
  },
  Activity_24019_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_24019_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", após o Guardião de Segredos concluir o \"Resíduo das Profundezas\", algumas recompensas de materiais serão dobradas, até 3 vezes por dia.\n2. As chances de recompensa dobrada não utilizadas no dia serão redefinidas às 9:00 (GMT+8) do dia seguinte, então lembre-se de usá-las a tempo～"
  },
  Activity_24020_ActivityName = {
    Text = "Eclodimento de Conhecimento"
  },
  Activity_24020_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Eclodimento de Conhecimento\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Preparação e tempera\", sem limite diário."
  },
  Activity_24021_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_24021_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Ruínas de Ponape\", sem limite diário."
  },
  Activity_24022_ActivityName = {
    Text = "Eclodimento de Conhecimento"
  },
  Activity_24022_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Eclodimento de Conhecimento\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Preparação e tempera\", sem limite diário."
  },
  Activity_24023_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_24023_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", após o Guardião de Segredos concluir a \"Garganta de Schwarzschild\", algumas recompensas de materiais serão dobradas, até 3 vezes por dia.\n2. As chances de recompensa dobrada não utilizadas no dia serão redefinidas às 9:00 (GMT+8) do dia seguinte, então lembre-se de usá-las a tempo～"
  },
  Activity_24025_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_24025_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Ruínas de Ponape\", sem limite diário."
  },
  Activity_24026_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_24026_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa de materiais (excluindo Experiência do Guardião de Segredos e Cupom de ouro rosa) ao investigar ou Recriar em \"Ninho de Vermes\", sem limite diário."
  },
  Activity_24027_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_24027_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Ninho de Vermes\", sem limite diário."
  },
  Activity_24028_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_24028_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Resíduo orgânico\", sem limite diário."
  },
  Activity_24029_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_24029_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Garganta de Schwarzschild\", sem limite diário."
  },
  Activity_24030_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_24030_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Resíduo turvo\", sem limite diário."
  },
  Activity_24031_ActivityName = {
    Text = "Eclodimento de Conhecimento"
  },
  Activity_24031_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Eclodimento de Conhecimento\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Preparação e tempera\", sem limite diário."
  },
  Activity_24032_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_24032_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Resíduo das Profundezas\", sem limite diário."
  },
  Activity_24033_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_24033_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Resíduo orgânico\", sem limite diário."
  },
  Activity_24034_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_24034_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Ruínas de Ponape\", sem limite diário."
  },
  Activity_24035_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_24035_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Ninho de Vermes\", sem limite diário."
  },
  Activity_24036_ActivityName = {
    Text = "Duelo Profundo"
  },
  Activity_24036_ActivityPlot = {
    Text = "Durante o evento, a Experiência do Guardião de Segredos obtida pelo Guardião de Segredos através do \"Mergulho Fantasmal\" e da \"Fase de Duelo\" será dobrada, com o limite diário aumentado para 480 pontos."
  },
  Activity_24036_ActivityTips = {
    Text = "\nRegras do evento:\n1. Durante o evento \"Mergulho Fantasmal e Fase de Duelo\", o Guardião de Segredos receberá o dobro de Experiência do Guardião de Segredos no \"Mergulho Fantasmal\" e na \"Fase de Duelo\", com o limite diário aumentado para 480 pontos. Se a disciplina principal também estiver desbloqueada, a Experiência do Guardião de Segredos obtida por essa via será dobrada novamente, com o limite diário permanecendo em 480 pontos.\n2. A Experiência do Guardião de Segredos dobrada não utilizada no dia será redefinida às 9:00 (GMT+8) do dia seguinte, então lembre-se de usá-la a tempo, Guardião de Segredos～"
  },
  Activity_24037_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_24037_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa de materiais (excluindo Experiência do Guardião de Segredos e Cupom de ouro rosa) ao investigar ou Recriar em \"Resíduo dimensional\", sem limite diário."
  },
  Activity_24038_ActivityName = {
    Text = "Duelo Profundo"
  },
  Activity_24038_ActivityPlot = {
    Text = "Durante o evento, a Experiência do Guardião de Segredos obtida pelo Guardião de Segredos através do \"Mergulho Fantasmal\" e da \"Fase de Duelo\" será dobrada, com o limite diário aumentado para 480 pontos."
  },
  Activity_24038_ActivityTips = {
    Text = "\nRegras do evento:\n1. Durante o evento \"Mergulho Fantasmal e Fase de Duelo\", o Guardião de Segredos receberá o dobro de Experiência do Guardião de Segredos no \"Mergulho Fantasmal\" e na \"Fase de Duelo\", com o limite diário aumentado para 480 pontos. Se a disciplina principal também estiver desbloqueada, a Experiência do Guardião de Segredos obtida por essa via será dobrada novamente, com o limite diário permanecendo em 480 pontos.\n2. A Experiência do Guardião de Segredos dobrada não utilizada no dia será redefinida às 9:00 (GMT+8) do dia seguinte, então lembre-se de usá-la a tempo, Guardião de Segredos～"
  },
  Activity_24039_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_24039_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Ninho de Vermes\", sem limite diário."
  },
  Activity_24040_ActivityName = {
    Text = "Eclodimento de Conhecimento"
  },
  Activity_24040_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Eclodimento de Conhecimento\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Preparação e tempera\", sem limite diário."
  },
  Activity_24041_ActivityName = {
    Text = "Eclodimento de Conhecimento"
  },
  Activity_24041_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Eclodimento de Conhecimento\", os Guardiões de Segredos receberão 50% a mais de recompensa de Elixir de Gnosis ao investigar ou Recriar em \"Preparação e tempera\", sem limite diário."
  },
  Activity_24042_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_24042_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Resíduo dimensional\", sem limite diário."
  },
  Activity_24043_ActivityName = {
    Text = "Eclodimento de Conhecimento"
  },
  Activity_24043_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Eclodimento de Conhecimento\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Preparação e tempera\", sem limite diário."
  },
  Activity_24044_ActivityName = {
    Text = "Estética da alquimia"
  },
  Activity_24044_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Estética da alquimia\", os Guardiões de Segredos receberão 50% a mais de recompensa de Cupom de ouro rosa ao investigar ou Recriar em \"Busca de cupons de ouro\", sem limite diário."
  },
  Activity_24045_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_24045_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Cluster caótico\", sem limite diário."
  },
  Activity_24046_ActivityName = {
    Text = "Eclodimento de Conhecimento"
  },
  Activity_24046_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Eclodimento de Conhecimento\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Preparação e tempera\", sem limite diário."
  },
  Activity_24047_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_24047_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa de materiais (excluindo Experiência do Guardião de Segredos e Cupom de ouro rosa) ao investigar ou Recriar em \"Ruínas de Ponape\", sem limite diário."
  },
  Activity_24049_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_24049_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Resíduo orgânico\", sem limite diário."
  },
  Activity_24050_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_24050_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Ruínas de Ponape\", sem limite diário."
  },
  Activity_24051_ActivityName = {
    Text = "Treinamento Intensivo"
  },
  Activity_24051_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Treinamento Intensivo\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Cluster caótico\", sem limite diário."
  },
  Activity_24052_ActivityName = {
    Text = "Eclodimento de Conhecimento"
  },
  Activity_24052_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Eclodimento de Conhecimento\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Preparação e tempera\", sem limite diário."
  },
  Activity_24053_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_24053_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Resíduo turvo\", sem limite diário."
  },
  Activity_24054_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_24054_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Resíduo turvo\", sem limite diário."
  },
  Activity_24055_ActivityName = {
    Text = "Cena de Ascensão"
  },
  Activity_24055_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Cena de Ascensão\", os Guardiões de Segredos receberão 50% a mais de recompensa (excluindo Experiência do Guardião de Segredos) ao investigar ou Recriar em \"Resíduo dimensional\", sem limite diário."
  },
  Activity_24194_ActivityName = {
    Text = "Madame de Vermelho"
  },
  Activity_24194_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Madame de Vermelho\", os Guardiões do segredo podem usar a formação predefinida do sistema contendo Sorel para experimentar fases designadas indefinidamente.\nOs Corpos Despertos na Formação não podem ser ajustados durante as fases do evento.\n<Title:Recompensas do Evento>\nApós completar o desafio de uma fase pela primeira vez, uma recompensa de teste pode ser reivindicada na interface do evento."
  },
  Activity_24195_ActivityName = {
    Text = "Flor de Lodo"
  },
  Activity_24195_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Flor de Lodo\", Guardiões do segredo podem usar equipes predefinidas pelo sistema que incluem Lily para experimentar níveis designados infinitamente.\nAo jogar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não são permitidos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, os jogadores podem reivindicar recompensas de teste na interface do evento."
  },
  Activity_24992_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_24992_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_25011_ActivityName = {
    Text = "Um passo de distância"
  },
  Activity_25011_ActivityPlot = {
    Text = "Você dá um passo à frente e cruza para outro tempo e espaço."
  },
  Activity_25011_ActivityTips = {
    Text = "<Title:Condições de Participação>\nConclua a navegação na consciência \"O Desejo do Cavaleiro\" modo Normal para participar.\n<Title:Investigação de eventos>\nDurante o período do evento, uma nova investigação de eventos de \"Um passo de distância\" será lançada diariamente. Guardiões do segredo podem desbloquear e investigar sem consumir inventário. Após concluir a investigação de eventos, recompensas como Núcleo Imaculado, Medalha de investigação e Experiência do Guardião de Segredos podem ser obtidas.\nApós o término do evento, o progresso de investigação de \"Um passo de distância\" será mantido, e Guardiões do segredo podem consumir Perolas de Erosão na navegação na consciência para desbloquear investigações não concluídas. Concluir investigações de eventos não concluídas durante o período do evento também concederá recompensas consistentes com as do evento.<Title:Recompensas por Tempo Limitado>\nRecompensas por tempo limitado estarão disponíveis durante o evento. Guardiões do segredo podem obter Doce da sorte e Prata após concluir \"Um passo de distância\" modo Normal e completar suas investigações de eventos! Recompensas por tempo limitado estão disponíveis apenas durante o período do evento e não podem ser concluídas ou reivindicadas após o término do evento."
  },
  Activity_25011_UnlockConditionExplanation = {
    Text = "Conclua a Navegação na consciência \"O Desejo do Cavaleiro\" para desbloquear"
  },
  Activity_25012_ActivityName = {
    Text = "Hino à Rosa"
  },
  Activity_25012_ActivityPlot = {
    Text = "Senhoras e senhores.\nA noite gentil abriu suas cortinas—preparem sua melhor bebida.\nEsta é uma longa história. Permitam-nos contá-la com calma."
  },
  Activity_25012_ActivityTips = {
    Text = "<Title:Condições de Participação>\nConclua a \"Operação de investigação\" 2–9 (Normal) para participar.\n<Title:Investigação de eventos>\nDurante o período do evento, uma nova investigação de eventos de \"Hino à Rosa\" será lançada diariamente. Guardiões do segredo podem desbloquear e investigar sem consumir inventário. Após concluir a investigação de eventos, recompensas como Núcleo Imaculado, Medalha de investigação e Experiência do Guardião de Segredos podem ser obtidas.\nApós o término do evento, o progresso de investigação de \"Hino à Rosa\" será mantido, e Guardiões do segredo podem consumir Perolas de Erosão no Registro da força-tarefa para desbloquear investigações não concluídas. Concluir investigações de eventos não concluídas durante o período do evento também concederá recompensas consistentes com as do evento.<Title:Recompensas por Tempo Limitado>\nRecompensas por tempo limitado estarão disponíveis durante o evento. Guardiões do segredo podem obter Núcleo Imaculado, pedra Filosofal e Prata após concluir \"Hino à Rosa\" (modo Normal) e completar investigações de eventos de \"Hino à Rosa\"! Recompensas por tempo limitado estão disponíveis apenas durante o período do evento e não podem ser concluídas ou reivindicadas após o término do evento."
  },
  Activity_25012_UnlockConditionExplanation = {
    Text = "Desbloqueia após completar a Trama Principal 2–9: Normal"
  },
  Activity_34754_ActivityName = {
    Text = "A Magia da História"
  },
  Activity_34754_ActivityTips = {
    Text = "<Title:Condições de Participação>\n・Complete \"operação\" 2-9·Normal para participar.\n<Title:Evento de Investigação>\n・Durante o evento, um novo evento de investigação na \"história magia\" será lançado todos os dias, os guardiões poderão desbloqueá-lo e investigá-lo sem exaustão de inventário. Ao completar eventos de investigação, é possível obter núcleo puro, distintivo de investigação e experiência do guardião, entre outras recompensas.\n・Após o evento, o progresso de investigação na \"história magia\" será mantido, e os guardiões podem gastar jóia d na investigação de desbloqueio de registos especiais para concluir eventos de investigação não finalizados durante o evento, obtendo as mesmas recompensas que durante o evento. <Title:Recompensas Limitadas>\n・Recompensas limitadas estarão disponíveis durante o evento. Os guardiões que completarem o modo normal \"história magia\" e os eventos de investigação \"história magia\" poderão obter núcleo puro, pedra filosofal e prata! As recompensas limitadas só estarão disponíveis durante o evento e serão inacessíveis após o término do evento"
  },
  Activity_34755_ActivityName = {
    Text = "A Magia da História"
  },
  Activity_34755_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\n1. Durante o evento, a jogabilidade de \"Misterio do roteiro\" estará disponível por tempo limitado, e \"Registro da força-tarefa: A Magia da História\" será desbloqueado gratuitamente!\n\n<Title:Misterio do roteiro>\n\"Misterio do roteiro\" contém 9 níveis de dificuldade, recomendados para os níveis 30 a 70. Níveis de dificuldade mais altos são desbloqueados após concluir os anteriores.\nCada desafio requer o consumo de Lingfétide *60, e concluir cada estágio concederá a você a moeda do evento \"Inspiração Errante\". Quanto maior a dificuldade, mais \"Inspiração Errante\" você poderá obter!\n\"Inspiração Errante\" pode ser trocada por uma grande quantidade de materiais de treinamento de Corpo Desperto na \"Loja de roteiros mágicos\", e também pode ser trocada pela Roda do destino SR exclusiva do evento \"Mágica 35mm\", que poderá ser relançada ou incluída em despertares permanentes no futuro.\nDurante cada desafio, além do chefe, os inimigos, eventos e mapas podem variar, e mais Criações podem aparecer nos níveis!\nVocê pode usar a assistência de Ex-Alunos em \"Misterio do roteiro\".\n\n<Title:Ressonância e Conquistas>\nAo consumir \"Coração da interpretação\" e ativar \"Ressonância: Senha do Diretor\", os Guardiões do segredo podem se tornar mais fortes em \"Misterio do roteiro\", facilitando os desafios.\nOs Guardiões do segredo podem obter \"Coração da interpretação\" ao alcançar objetivos do Evento e, além disso, também podem receber o avatar exclusivo do evento \"Por nome da Chave de Prata: Lily\" através dessas conquistas!\n\n<Title:Registro da força-tarefa>\nDurante o evento, um novo evento de Operação de investigação de \"A Magia da História\" será lançado diariamente, e os Guardiões do segredo podem desbloquear Operações de investigação sem consumir recursos; ao concluir o evento de Operação de investigação, recompensas como Núcleo Imaculado, Medalhas de investigação e Experiência do Guardião de Segredos serão obtidas.\nApós o término do evento, o progresso da Operação de investigação de \"A Magia da História\" será mantido, e os Guardiões do segredo poderão usar Perola de Erosão para desbloquear Operações de investigação que ainda não foram concluídas. Concluir Operações de investigação não finalizadas durante o evento ainda concederá as mesmas recompensas do período do evento.\nRecompensas de Conquistas por tempo limitado serão lançadas durante o evento. Os Guardiões do segredo podem receber recompensas de Núcleo de prata nas Conquistas do Evento após concluir o modo regular de \"A Magia da História\" e os eventos de Operação de investigação! As recompensas de Conquistas estarão disponíveis apenas durante o evento; elas não poderão ser concluídas ou resgatadas após o término do evento.\n"
  },
  Activity_34764_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34765_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34766_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34767_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34768_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34769_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34770_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34771_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34772_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34773_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34774_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34775_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34776_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34777_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34778_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34779_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34780_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34781_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34782_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34783_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34784_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34785_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34786_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34787_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34788_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34789_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34790_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34791_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34792_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34793_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34794_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34795_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34796_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34797_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34798_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34799_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34800_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34801_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34802_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34803_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34804_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34805_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34806_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34807_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34808_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34809_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34810_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34811_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34812_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34813_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34814_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34815_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34816_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34817_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34818_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34819_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34820_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34821_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34822_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34823_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34824_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34825_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34826_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34827_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_34828_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_35844_ActivityName = {
    Text = "Senhora das profundezas"
  },
  Activity_35844_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Dama das Profundezas\", os Guardiões do segredo podem usar a formação predefinida do sistema contendo Murphy para experimentar fases designadas indefinidamente.\nOs Corpos Despertos na Formação não podem ser ajustados durante as fases do evento.\n<Title:Recompensas do Evento>\nApós completar o desafio de uma fase pela primeira vez, uma recompensa de teste pode ser reivindicada na interface do evento."
  },
  Activity_35983_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_35983_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_36841_ActivityName = {
    Text = "Tudo como sempre"
  },
  Activity_36841_ActivityPlot = {
    Text = "Este é um dia simples e feliz para Aurita. Este é o dia a dia Dela."
  },
  Activity_36841_ActivityTips = {
    Text = "<Title:Condições de Participação>\nConclua a navegação na consciência \"O Desejo do Cavaleiro\" modo Normal para participar.\n<Title:Investigação de eventos>\nDurante o período do evento, Guardiões do segredo podem desbloquear e investigar sem consumir inventário. Após concluir a investigação de eventos, recompensas como Núcleo Imaculado, Medalha de investigação e Experiência do Guardião de Segredos podem ser obtidas.\nApós o término do evento, o progresso de investigação de \"Tudo como sempre\" será mantido. Guardiões do segredo podem consumir Perolas de Erosão na navegação na consciência para desbloquear investigações não concluídas. Concluir investigações de eventos não concluídas durante o período do evento também concederá recompensas consistentes com as do evento.<Title:Recompensas por Tempo Limitado>\nRecompensas por tempo limitado estarão disponíveis durante o evento. Guardiões do segredo podem obter Trinco preto e Prata após concluir \"Tudo como sempre\" modo Normal e completar investigações de eventos de \"Tudo como sempre\"! Recompensas por tempo limitado estão disponíveis apenas durante o período do evento e não podem ser concluídas ou reivindicadas após o término do evento."
  },
  Activity_36841_UnlockConditionExplanation = {
    Text = "Conclua a Navegação na consciência \"O Desejo do Cavaleiro\" para desbloquear"
  },
  Activity_36885_ActivityName = {
    Text = "Festa Ardente"
  },
  Activity_36886_ActivityName = {
    Text = "Rainha de Espinhos"
  },
  Activity_36886_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Rainha de Espinhos\", Guardiões do segredo podem usar equipes predefinidas pelo sistema que incluem Wanda para experimentar níveis designados infinitamente.\nAo experimentar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não são permitidos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, os jogadores podem reivindicar recompensas de teste na interface do evento."
  },
  Activity_38716_ActivityName = {
    Text = "Investigação reiniciada"
  },
  Activity_38716_ActivityTips = {
    Text = "<Title:Introdução do Evento>\nOs Guardiões do segredo podem reivindicar diretamente as recompensas de \"Suprimento de Reinício\" nas \"Recompensas de Volta às Aulas\".\nConclua as tarefas de treinamento designadas para receber recompensas no evento \"Investigação reiniciada\".\nConcluir todas as tarefas de treinamento também concederá recompensas adicionais."
  },
  Activity_38717_ActivityName = {
    Text = "Retorno à escola para registro"
  },
  Activity_38717_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\nOs Guardiões do segredo podem resgatar a recompensa diária de login em \"Relatório de Volta às Aulas\" após entrar no jogo a cada dia.\nAs recompensas serão desbloqueadas em sequência com base nos logins acumulados dos Guardiões do segredo, e as recompensas de login diário serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_38805_ActivityName = {
    Text = "Festa Ardente"
  },
  Activity_38805_ActivityPlot = {
    Text = "Isalrauh, a cidade no lago, supostamente é a terra natal de wanda.\nDesta vez você passará pela porta do sonho e chegará àquela antiga torre repleta de línguas de sino"
  },
  Activity_38805_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\n1. Durante o evento, a jogabilidade \"Festa em chamas\" estará disponível por tempo limitado, e \"Navegação na consciência: Festa em chamas\" será desbloqueada gratuitamente!\n\n<Title:Cidade no lago>\n\"Cidade no lago\" contém 7 fases, com 1 fase abrindo a cada 2 dias! Os inimigos e eventos em cada fase podem mudar aleatoriamente.\nObserve que o tipo, a quantidade e a proporção dos materiais de recompensa das fases podem variar. As fases abertas anteriormente têm tipos de materiais mais simples, enquanto as fases posteriores têm tipos mais diversos e quantidades totais maiores. Escolha sua estratégia de acordo!\nCada fase inclui 7 níveis de dificuldade, com níveis recomendados variando de 15 a 65. Todas as dificuldades estão desbloqueadas por padrão.\nCada desafio consome 120 de Lingfétide. Dificuldades mais altas oferecem recompensas melhores, então escolha a dificuldade que melhor se adapta a você.\nOs materiais obtidos nas fases podem ser trocados n\"A Caixa de Tesouros Exóticos de Wanda\" por uma grande quantidade de materiais de cultivo de Corpos Despertos, bem como pelo avatar exclusivo do evento \"Por nome da Chave de Prata: Wanda\".\nVocê pode usar a assistência de Ex-Alunos e a \"Ressonância: Ordem secreta\" para ajudar a passar pelas fases com mais facilidade.\n\n<Title:Ressonância e Conquistas>\nConsumir \"Coração do prazer\" para ativar a \"Ressonância: Ordem secreta\" pode tornar o Guardião do segredo mais forte em \"Cidade no lago\" e facilitar os desafios; também pode conceder moedas de evento adicionais ao concluir fases.\nOs Guardiões do segredo podem obter \"Coração do prazer\" concluindo conquistas do evento ou trocá-los n\"A Caixa de Tesouros Exóticos de Wanda\".\n\n<Title:Navegação na consciência>\nDurante o evento, \"Festa em chamas\" pode ser desbloqueada gratuitamente. A cada dia, um novo evento de operação de investigação de \"Festa em chamas\" será lançado, e concluir esses eventos concede recompensas como Núcleo Imaculado, Medalha de investigação e Experiência do Guardião de Segredos.\nApós o término do evento, o progresso da investigação em \"Festa em chamas\" será mantido. Concluir eventos de operação de investigação inacabados após o evento ainda concederá as mesmas recompensas de durante o evento. Se \"Festa em chamas\" não tiver sido desbloqueada durante o evento, ainda poderá ser desbloqueada após o evento consumindo 3 \"Ponto de partida real\".\nDurante o evento, recompensas de conquistas por tempo limitado estarão disponíveis. Guardiões do segredo que concluírem eventos de operação de investigação em \"Festa em chamas\" podem resgatar recompensas de Núcleo de prata nas conquistas do evento! As recompensas de conquistas estão disponíveis apenas durante o evento e não podem ser concluídas ou resgatadas depois."
  },
  Activity_41378_ActivityName = {
    Text = "Treinamento Especial para Desastres"
  },
  Activity_41378_ActivityTips = {
    Text = "Regras do Evento:\n1. Complete tarefas para reivindicar recompensas no Treinamento Especial para Desastres\n2. O Treinamento Especial para Desastres permanece acessível permanentemente\n3. Desbloqueie o Arquivo Avançado para ganhar recompensas extras ao completar tarefas\nAtenção: O Arquivo Avançado ativado só tem efeito neste evento de diário."
  },
  Activity_43569_ActivityName = {
    Text = "Viagem oceânica"
  },
  Activity_43569_ActivityTips = {
    Text = "Regras do Evento:\n1. Complete tarefas para reivindicar recompensas na Viagem oceânica\n2. A Viagem oceânica permanece acessível permanentemente\n3. Desbloqueie o Arquivo Avançado para ganhar recompensas extras ao completar tarefas\nAtenção: O Arquivo Avançado ativado só tem efeito neste evento de diário."
  },
  Activity_43570_ActivityName = {
    Text = "Viagem à Vila da Neve"
  },
  Activity_43570_ActivityTips = {
    Text = "Regras do Evento:\n1. Complete tarefas para reivindicar recompensas na Viagem à Vila da Neve\n2. A Viagem à Vila da Neve permanece acessível permanentemente\n3. Desbloqueie o Arquivo Avançado para ganhar recompensas extras ao completar tarefas\nAtenção: O Arquivo Avançado ativado só tem efeito neste evento de diário."
  },
  Activity_43572_ActivityName = {
    Text = "Estética da alquimia"
  },
  Activity_43572_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Estética da alquimia\", os Guardiões do segredo receberão um bônus extra de 100% (excluindo Experiência do Guardião de Segredos) ao investigar ou reencenar em \"Busca de cupons de ouro\", limitado a 6 vezes por dia."
  },
  Activity_43573_ActivityName = {
    Text = "Estética da alquimia"
  },
  Activity_43573_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Estética da alquimia\", os Guardiões do segredo receberão um bônus extra de 50% de Cupom de ouro rosa ao investigar ou reencenar em \"Busca de cupons de ouro\"."
  },
  Activity_43574_ActivityName = {
    Text = "Estética da alquimia"
  },
  Activity_43574_ActivityTips = {
    Text = "Regras do evento:\n1. Durante o evento \"Estética da alquimia\", os Guardiões do segredo receberão um bônus extra de 50% de Cupom de ouro rosa ao investigar ou reencenar em \"Busca de cupons de ouro\"."
  },
  Activity_44273_ActivityName = {
    Text = "Pastor das Almas"
  },
  Activity_44273_ActivityPlot = {
    Text = "Ele sofreu por você, suportou suas tribulações.\nAtravés da Carne e sangue que Ele sacrificou, você foi curado;\nAtravés da Vida que Ele deu, você foi perdoado."
  },
  Activity_44273_ActivityTips = {
    Text = "<Title:Descrição do Evento>\n1, Durante o evento, os Guardiões do Segredo podem coletar a moeda do evento \"Bônus de Venda Beneficente\" através de modos de jogo limitados \"Caminho do Santuário\", \"Bondade dos Cidadãos\" e \"Recompensa de Conquista\". Os \"Bônus de Venda Beneficente\" podem ser trocados por itens aleatórios na \"Venda Beneficente do Santuário\", incluindo a roda do destino SR exclusiva do evento \"Homem no Espelho\", Núcleo Imaculado, Núcleo de Lumen e outros. \n2, Completar \"Registro da Força-Tarefa: A Cor do Sangue\" concede a nova Ordem de Chave \"Chegada do Milagre\". Durante o evento, \"Registro da Força-Tarefa: A Cor do Sangue\" pode ser desbloqueado gratuitamente por tempo limitado, e completar as conquistas do evento também concede o avatar exclusivo do evento \"Por Nome da Chave de Prata: Salvador\"!\n\n<Title:Caminho do Santuário>\n1, \"Caminho do Santuário\" contém 5 fases, os Guardiões do Segredo podem desbloqueá-las completando as fases 2/4/6/7/9 de \"Registro da Força-Tarefa: A Cor do Sangue\". \n2, Cada fase possui 7 níveis de dificuldade, com níveis recomendados de 15 a 65, e todos os níveis de dificuldade estão desbloqueados por padrão. Os inimigos e eventos de cada fase podem mudar aleatoriamente. \n3, É possível usar a ajuda da Associação de Ex-Alunos e \"Ressonância: O Desvio da Alma\" para ajudar a passar pelas fases mais facilmente. \n4, Cada desafio requer 120 Lingfétide, quanto maior a dificuldade, mais \"Bônus de Venda Beneficente\" serão obtidos ao completar, além disso, os Guardiões do Segredo podem optar por um desafio em dobro, consumindo 240 Lingfétide, para ganhar o dobro de \"Bônus de Venda Beneficente\" e experiência de Guardião do Segredo. \n\n<Title:Bônus de Brilho>\n1, Sob a influência do \"Brilho da Alma\", o Corpo Desperto \"Salvador\", a roda do destino SSR \"Tábula das Escrituras\" e a roda do destino SR \"Homem no Espelho\" podem proporcionar um bônus extra nas recompensas de \"Bônus de Venda Beneficente\" nas missões das fases do \"Caminho do Santuário\". Os bônus específicos são os seguintes: \n(1) Método Um: O Guardião do Segredo possui um Corpo Desperto ou roda do destino específica (não é necessário estar em combate) \n· Corpo Desperto \"Salvador\": Despertar 0/1/2/3 ou mais, bônus de 30%/40%/50%/60%. \n· Roda do Destino SSR \"Tábula das Escrituras\": Sobreposição 0/1/2/3 ou mais, bônus de 30%/40%/50%/60%. \n· Roda do Destino SR \"Homem no Espelho\": Sobreposição 0/1/2/3 ou mais, bônus de 15%/20%/25%/30%. \n(2) Método Dois: Usar Corpo Desperto ou roda do destino específica para ajudar \n· Corpo Desperto \"Salvador\": bônus de 10%. \n· Roda do Destino SSR \"Tábula das Escrituras\": bônus de 10%. \n· Roda do Destino SR \"Homem no Espelho\": bônus de 5%. \n2, Para o mesmo Corpo Desperto ou roda do destino, o \"Bônus de Brilho\" será aplicado de acordo com a maneira que conceder o maior bônus, sem acumulação. \n3, O \"Bônus de Brilho\" de diferentes Corpos Despertos ou rodas do destino será calculado de forma acumulativa, seguindo as regras acima, o Guardião do Segredo pode obter no máximo 150% de \"Bônus de Brilho\"!\n\n<Title:Ressonância: O Desvio da Alma>\n1, Os Guardiões do Segredo podem obter \"Coração de Penitência\" completando as conquistas do evento. \n2, Consumindo \"Coração de Penitência\", ativar \"Ressonância: O Desvio da Alma\" pode conceder os seguintes bônus: \n(1) Permite que os Guardiões do Segredo se tornem mais fortes nos modos de jogo \"Caminho do Santuário\" e \"Registro da Força-Tarefa: A Cor do Sangue\", tornando os desafios mais fáceis. \n(2) Aumenta a taxa de sincronia obtida após completar o desafio do \"Caminho do Santuário\". \n(3) Ativa o modo de jogo \"Bondade dos Cidadãos\".\n\n<Title:Bondade dos Cidadãos>\n1, Após ativar a ressonância \"Forma Fácil\", ganha automaticamente 60 \"Bônus de Venda Beneficente\" a cada hora, armazenando até 25 horas. \n2, Após ativar a ressonância \"Redenção, Redenção\", ganha automaticamente 1800 cupons de ouro rosa a cada hora. \n\n<Title: Venda Beneficente do Santuário>\n1, Os Guardiões do Segredo podem usar \"Bônus de Venda Beneficente\" para trocar aleatoriamente por itens nas lojas da \"Venda Beneficente do Santuário\", incluindo a roda do destino SR exclusiva do evento \"Homem no Espelho\", Núcleo de Lumen e Núcleo Imaculado, entre outros itens esperando por você~ \n2, A Venda Beneficente do Santuário possui três lojas, com os seguintes horários de abertura: \n· Loja \"Loja da Sra. Grey\": aberta desde o início. \n· Loja \"Venda Mágica do Grande John\": aberta no 4º dia do evento. \n· Loja \"Venda especial de Smith\": aberta no 7º dia do evento. \n3, Os itens nas diferentes lojas são variados, os Guardiões do Segredo podem escolher os itens de acordo com suas necessidades. \n4, Cada loja contém itens especiais e comuns, cada troca consumirá 600 \"Bônus de Venda Beneficente\", ganhando aleatoriamente cinco itens da loja. \n5, Quando todos os itens especiais da loja forem trocados, os Guardiões do Segredo podem solicitar que a loja reabasteça os itens, ou optar por continuar trocando. Quando todos os itens da loja forem trocados, os Guardiões do Segredo devem escolher reabastecer os itens antes de continuar a troca. \n6, As duas primeiras vezes que a loja reabastecer os itens, a quantidade restante de todos os itens da loja será reabastecida ao limite, a partir da terceira vez de reabastecimento, os itens especiais não serão mais reabastecidos, apenas os itens comuns. Após reabastecer os itens, a quantidade restante dos itens que não foram trocados não será preservada, os Guardiões do Segredo devem pensar cuidadosamente antes de escolher reabastecer os itens~ \n\n<Title:Registro da Força-Tarefa>\n1, Durante o evento, o Registro da Força-Tarefa \"A Cor do Sangue\" pode ser desbloqueado gratuitamente. A cada 2 dias, um novo evento de investigação \"A Cor do Sangue\" será lançado, completando o evento de investigação pode conceder a Ordem de Chave \"Chegada do Milagre\", Núcleo Imaculado, Medalha de Investigação e experiência de Guardião do Segredo como recompensas de investigação. \n2, Após o término do evento, o progresso da investigação de \"A Cor do Sangue\" será preservado, completando os eventos de investigação que não foram concluídos durante o evento também concederá recompensas de investigação idênticas às do evento. Se \"A Cor do Sangue\" não foi desbloqueado durante o evento, ainda será possível consumir \"Ponto de Partida Real\" ×7 para desbloquear após o término do evento. \n3, Durante o evento, serão lançadas recompensas limitadas de conquistas, após os Guardiões do Segredo completarem todos os eventos de investigação de \"A Cor do Sangue\", poderão receber o avatar \"Por Nome da Chave de Prata: Salvador\" nas conquistas do evento! As recompensas de conquista estarão disponíveis apenas durante o evento, não podendo ser completadas ou recebidas após o término do evento. \n\n"
  },
  Activity_44626_ActivityName = {
    Text = "Pastor das Almas"
  },
  Activity_44705_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_44705_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_44706_ActivityName = {
    Text = "Bispo da Misericórdia"
  },
  Activity_44706_ActivityTips = {
    Text = "<Title:Regras do Evento>\n Durante o evento \"Bispo da Misericórdia\", os Guardiões do segredo podem usar a formação predefinida do sistema que inclui Salvador para experimentar fases designadas um número ilimitado de vezes.\nAo experimentar as fases do evento, os Corpos Despertos na formação não podem ser ajustados. \n<Title:Recompensas do Evento>\n Após completar o desafio da fase pela primeira vez, você pode reivindicar as recompensas de teste na interface do evento."
  },
  Activity_44716_ActivityName = {
    Text = "Soberano do Sono"
  },
  Activity_44716_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"O Senhor Adormecido\", os Guardiões do segredo podem usar formações predefinidas do sistema que incluem Tulu para experimentar fases designadas indefinidamente.\nAo experimentar as fases do evento, ajustes nos Corpos Despertos na formação não são permitidos.\n<Title:Recompensas do Evento>\nApós completar o desafio da fase com sucesso pela primeira vez, os jogadores podem reivindicar as recompensas de teste na interface do evento."
  },
  Activity_45664_ActivityName = {
    Text = "A Queda do Gigante"
  },
  Activity_45664_ActivityPlot = {
    Text = "O oceano infinito, o sol ardente, um herói Filisteu exilado e seu único acompanhante.\nEsta é uma história sobre \"busca.\""
  },
  Activity_45664_ActivityTips = {
    Text = "<Title:Condições de Participação>\nConclua a Navegação na consciência \"O Desejo do Cavaleiro\" modo Normal para participar.\n<Title:Investigação de eventos>\nDurante o período do evento, Guardiões do segredo podem desbloquear e investigar sem consumir inventário. Após concluir a investigação de eventos, recompensas como Núcleo Imaculado, Medalha de investigação e Experiência do Guardião de Segredos podem ser obtidas.\nApós o término do evento, o estado de desbloqueio e o progresso de investigação de \"A Queda do Gigante\" serão mantidos. Concluir investigações de eventos não concluídas durante o período do evento também concederá recompensas consistentes com as do evento; se não desbloqueado durante o período do evento, poderá ser desbloqueado após o término do evento consumindo Ponto de partida real *3.<Title:Recompensas por Tempo Limitado>\nRecompensas por tempo limitado estarão disponíveis durante o evento. Guardiões do segredo podem obter recompensas de Cristal de dimensão e Prata após concluir \"A Queda do Gigante\" modo Normal e completar investigações de eventos de \"A Queda do Gigante\"! Recompensas por tempo limitado estão disponíveis apenas durante o período do evento e não podem ser concluídas ou reivindicadas após o término do evento."
  },
  Activity_45664_UnlockConditionExplanation = {
    Text = "Conclua a Navegação na consciência \"O Desejo do Cavaleiro\" para desbloquear"
  },
  Activity_46167_ActivityName = {
    Text = "Paciente esquizofrênico·Caos"
  },
  Activity_46167_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Paciente esquizofrênico·Caos\", os Guardiões podem usar equipes predefinidas pelo sistema contendo \"24\" para experimentar níveis designados um número ilimitado de vezes.\nAo jogar os níveis do evento, ajustes no Corpo Desperto na formação da equipe não podem ser feitos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio de um nível pela primeira vez, você pode reivindicar recompensas de demonstração na interface do evento."
  },
  Activity_46168_ActivityName = {
    Text = "Caçadora de Caveiras"
  },
  Activity_46168_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Caçadora de Crânios\", Guardiões do segredo podem usar equipes predefinidas pelo sistema que incluem Daffodil para experimentar níveis designados infinitamente.\nAo experimentar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não são permitidos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, os jogadores podem reivindicar recompensas de teste na interface do evento."
  },
  Activity_46609_ActivityName = {
    Text = "Cura Múltipla"
  },
  Activity_46609_ActivityPlot = {
    Text = "Histeria. Chame de mania, chame de destruição da mente; nesta era, o diagnóstico é uma sentença de morte. Felizmente, os cientistas e investigadores da Misaq são possuídos por uma loucura própria: estão determinados a conquistar esse terror."
  },
  Activity_46609_ActivityStageEndContent = {
    Text = "O evento foi encerrado. Atualmente, apenas \"Análise de personalidade\" está disponível."
  },
  Activity_46609_ActivityTips = {
    Text = "<Title:Introdução ao Evento>\n1, Durante o evento, os Guardiões podem coletar a moeda do evento \"Puzzle de Memória\" através de modos limitados \"Código de Memória\", \"Armazenamento de Bordas\" e \"Recompensas de Conquista\". \"Puzzle de Memória\" pode ser usado para comprar itens na \"Análise de Personalidade\", incluindo a roda do destino SR exclusiva do evento \"Determinação do Bacalhau Prateado\", Núcleo de Lumen, Núcleo Imaculado, Pedra Filosofal e materiais de cultivo abundantes.\n2, Completar \"Registro da Força-Tarefa: Fissão Tranquila\" concede a nova Ordem de Chave \"Tudo dela\". Durante o evento, \"Registro da Força-Tarefa: Fissão Tranquila\" será desbloqueado gratuitamente por tempo limitado, e completar as conquistas do evento também concede o avatar exclusivo do evento \"Por nome da Chave de Prata: \"24\"#!\n\n<Title:Tempo do Evento>\n1, 27 de abril, 9:00 - 18 de maio, 9:00 (GMT+8), todos os modos do evento podem ser participados, \"Registro da Força-Tarefa: Fissão Tranquila\" será desbloqueado gratuitamente por tempo limitado.\n2, 18 de maio, 9:00 - 25 de maio, 9:00 (GMT+8), apenas \"Análise de Personalidade\" e Recompensas de Conquista podem ser participadas, \"Registro da Força-Tarefa: Fissão Tranquila\" requer 7 Pontos de Partida Real para desbloquear.\n\n<Title:Código de Memória>\n1, \"Código de Memória\" contém 5 fases, os Guardiões podem desbloquear uma a uma completando as fases 2/4/6/8/10 de \"Registro da Força-Tarefa: Fissão Tranquila\".\n2, Cada fase tem 7 dificuldades, com níveis recomendados de 15 a 65, todas as dificuldades estão desbloqueadas por padrão. Os inimigos e eventos de cada fase podem mudar aleatoriamente.\n3, Pode-se usar a assistência da Aliança de Antigos e \"Ressonância: Síndrome de Separação\" para ajudar a passar mais facilmente.\n4, Cada desafio consome 120 Lingfétide, quanto maior a dificuldade, mais \"Puzzle de Memória\" é obtido ao completar, além disso, os Guardiões podem escolher um desafio duplo, consumindo 240 Lingfétide, ganhando o dobro de \"Puzzle de Memória\" e experiência do Guardião.\n\n<Title:Aumento Racional>\n1, Guardiões que possuem corpos Despertados ou rodas do destino específicas (não é necessário estar em combate) podem fazer com que as recompensas da missão na fase \"Código de Memória\" tenham um aumento extra na queda de \"Puzzle de Memória\", os aumentos específicos são os seguintes:\n· Corpo Despertado \"24\": Despertar 0/1/2/3 ou mais, aumento de 15%/20%/25%/30%.\n· Corpo Despertado \"Daffodil\": Despertar 0/1/2/3 ou mais, aumento de 15%/20%/25%/30%.\n· Roda do Destino SSR \"Restituição do Corpo Deformado\": Sobreposição 0/1/2/3 ou mais, aumento de 15%/20%/25%/30%.\n· Roda do Destino SSR \"Raridade Preciosa\": Sobreposição 0/1/2/3 ou mais, aumento de 15%/20%/25%/30%.\n· Roda do Destino SR \"Determinação do Bacalhau Prateado\": Sobreposição 0/1/2/3 ou mais, aumento de 15%/20%/25%/30%.\n2, O \"Aumento Racional\" de diferentes corpos Despertados ou rodas do destino é calculado de forma acumulativa.\n\n<Title:Ressonância: Síndrome de Separação>\n1, Os Guardiões podem obter \"Coração Dividido\" completando conquistas do evento.\n2, Consumindo \"Coração Dividido\", ativando \"Ressonância: Síndrome de Separação\", é possível obter os seguintes aumentos:\n(1) Fazendo com que os Guardiões se tornem mais fortes nos modos de evento \"Código de Memória\" e \"Registro da Força-Tarefa: Fissão Tranquila\", tornando os desafios mais fáceis.\n(2) Aumenta as recompensas obtidas após completar o desafio \"Código de Memória\".\n(3) Ativa o modo de evento \"Armazenamento de Bordas\".\n\n<Title: Armazenamento de Bordas>\n· Após ativar a ressonância \"Diagnóstico: Esquizofrenia\", você recebe automaticamente 60 \"Puzzle de Memória α\" a cada hora, podendo armazenar no máximo por 25 horas.\n\n<Title:Registro da Força-Tarefa>\n1, Durante o evento, \"Registro da Força-Tarefa: Fissão Tranquila\" pode ser desbloqueado gratuitamente. A cada 2 dias, novos eventos de investigação \"Fissão Tranquila\" serão lançados, completando os eventos de investigação você pode obter a Ordem de Chave \"Tudo dela\", Núcleo Imaculado, Medalha de Investigação e experiência do Guardião como recompensas de investigação.\n2, Após o término do evento, o progresso da investigação de \"Registro da Força-Tarefa: Fissão Tranquila\" será mantido, completando eventos de investigação não concluídos durante o evento ainda será possível obter recompensas de investigação consistentes com o período do evento. Se \"Registro da Força-Tarefa: Fissão Tranquila\" não for desbloqueado durante o evento, ainda será possível desbloquear consumindo 7 Pontos de Partida Real após o término do evento.\n3, Durante o evento, recompensas de conquista limitadas serão lançadas, após completar todos os eventos de investigação de \"Registro da Força-Tarefa: Fissão Tranquila\", os Guardiões poderão receber o avatar \"Por nome da Chave de Prata: \"24\"\" nas conquistas do evento! As recompensas de conquista estarão disponíveis apenas durante o evento, não poderão ser completadas ou recebidas após o término do evento.\n\n\n"
  },
  Activity_46609_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_47534_ActivityName = {
    Text = "Fissão Tranquila"
  },
  Activity_48136_ActivityName = {
    Text = "Paciente esquizofrênico·mar profundo"
  },
  Activity_48136_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Paciente esquizofrênico·mar profundo\", Guardiões do segredo podem usar equipes predefinidas pelo sistema que incluem \"24\" para experimentar níveis designados um número ilimitado de vezes.\nAo jogar os níveis do evento, ajustes no Corpo Desperto na formação da equipe não podem ser feitos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, você pode reivindicar recompensas de teste na interface do evento."
  },
  Activity_48137_ActivityName = {
    Text = "Paciente esquizofrênico · Carne e sangue"
  },
  Activity_48137_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Paciente esquizofrênico · Carne e sangue\", Guardiões do segredo podem usar equipes predefinidas pelo sistema que incluem \"24\" para experimentar níveis designados infinitamente.\nAo experimentar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não são permitidos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, os jogadores podem reivindicar recompensas de teste na interface do evento."
  },
  Activity_48138_ActivityName = {
    Text = "Paciente esquizofrênico·Ultra"
  },
  Activity_48138_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Paciente Fragmentado · Dimensão\", os Guardiões podem usar equipes predefinidas pelo sistema que incluem \"24\" para experimentar níveis designados infinitamente.\nAo experimentar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não são permitidos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, os jogadores podem reivindicar recompensas de teste na interface do evento."
  },
  Activity_48719_ActivityName = {
    Text = "Ondas de Desejo"
  },
  Activity_48719_ActivityPlot = {
    Text = "Sonhos são a revelação de desejos submersos. Aqueles que neles permanecem serão enredados pelas marés de desejo, tornando-se apóstolos da luxúria—a menos que..."
  },
  Activity_48719_ActivityStageEndContent = {
    Text = "O evento foi Concluído. Atualmente, apenas \"Desejo Corrupto\" está disponível."
  },
  Activity_48719_ActivityTips = {
    Text = "<Title:Descrição do evento>\n1. Durante o evento, o guardião poderá coletar a moeda do evento \"Sementes Mães\" através da jogabilidade limitada \"Desejo caótico\" e das \"Recompensas de Conquista\". As \"Sementes Mães\" podem ser trocadas por recompensas em \"Proliferação de Desejos\", incluindo Núcleo de Lumen, Núcleo Imaculado e valiosos materiais de desenvolvimento.\n2. Durante o evento, os guardiões que completarem a \"Operação de Investigação\" 2-9·Normal também poderão participar do \"Frenesi Reprodutivo\", e não será necessário atender aos requisitos de taxa de sincronização dos Corpos Despertados para desbloquear o \"Evento de Frenesi Reprodutivo\", além disso, a quantidade necessária de \"Ponto de partida real\" será reduzida para apenas 1!\n3. A chegada de uma força misteriosa parece ajudar você a estabelecer uma relação mais profunda com os Corpos Despertados. Durante o evento, a taxa de sincronização obtida por todos os meios será dobrada!\n\n<Title:Período do evento>\n1. 18 de maio 9:00 - 3 de junho 9:00 (GMT+8), todo o conteúdo descrito na descrição do evento estará disponível.\n2. 3 de junho 9:00 - 10 de junho 9:00 (GMT+8), apenas \"Proliferação de Desejos\" e \"Recompensas de Conquista\" estarão disponíveis, os demais conteúdos terão sido encerrados e não estarão mais acessíveis.\n\n<Title:Desejo caótico>\n1. \"Desejo caótico\" contém 10 estágios de materiais nos quais não é necessário explorar, indo diretamente para a batalha, sendo liberado 1 por dia.\n2. Nestes estágios de materiais, você despertará diretamente todos os Corpos Despertados e receberá Relíquias pré-definidas, além disso, após o sexto turno, receberá uma vez a ajuda de Thais.\n3. Cada desafio consome 60 pontos de endorfina, e após concluir os estágios desta atividade, será possível recriá-los.\n4. Você poderá usar o apoio dos Alumni para facilitar a conclusão dos estágios.\n\n<Title:Benefício de Ganância>\n1. Quando o guardião possuir Corpos Despertados ou Rodas do destino específicas (não é necessário tê-los em combate), isso concederá um bônus adicional na quantidade de \"Sementes Mães\" obtidas nas recompensas das missões dos estágios de \"Desejo caótico\" (incluindo recriações), conforme segue:\nCorpo Desperto \"Thais\": Despertar Espiritual 0/1/2/3 ou mais, bônus de 20%/30%/40%/50%\nRoda de destino SSR \"Nutrição Misericordiosa\": Pilha 0/1/2/3 ou mais, bônus de 20%/30%/40%/50%\nRoda de destino SR \"Queimar Adeus\": Pilha 0/1/2/3 ou mais, bônus de 20%/30%/40%/50%\n2. Os \"Benefícios de Ganância\" de diferentes Corpos Despertados ou Rodas do destino são acumulativos.\n\n<Title:Frenesi Reprodutivo>\n1. Após concluir \"Operação de Investigação\" 7-3·Normal, será aberto o novo conteúdo especial de investigação \"Frenesi Reprodutivo\"!\n2. Com a chegada do evento \"Onda de Desejo\", os Corpos Despertados foram afetados por uma força misteriosa, caindo no estado de \"Frenesi Reprodutivo\"... Cuidem-se, guardiões!\n3. Quando a taxa de sincronização do Corpo Desperto atingir o nível 10, será possível desbloquear o \"Evento de Frenesi Reprodutivo\" deste Corpo Desperto, consumindo 7 \"Ponto de partida real\" para desbloquear, e ao completar você receberá 1 \"Núcleo Imaculado\"!\n4. Durante o evento \"Onda de Desejo\" (antes das 9:00 do dia 3 de junho), as condições para participação serão relaxadas para concluir a \"Operação de Investigação\" 2-9·Normal, e não será necessário atender aos requisitos de taxa de sincronização dos Corpos Despertados para desbloquear o \"Evento de Frenesi Reprodutivo\", além disso, a quantidade necessária de \"Ponto de partida real\" será reduzida para apenas 1!\n\n<Title:Sincronização Dobrada>\n1. A chegada de uma força misteriosa parece ajudar você a estabelecer uma relação mais profunda com os Corpos Despertados. Durante o evento, a taxa de sincronização obtida por todos os meios será dobrada!\n2. Será calculada de forma multiplicativa com outras bonificações de taxa de sincronização, como o bônus de sincronização por usar apoio.\n<Title:Recompensas de Conquista>\n1. Ao completar todas as missões, você receberá recompensas: Prata*800, grande quantidade de \"Sementes Mães\", Roda de destino SR exclusiva do evento \"Queimar Adeus\"*16 e avatar exclusivo do evento \"Em Nome da Chave de prata: Thais\".\n2. Contém 16 missões: Concluir cada estágio de \"Desejo caótico\" uma vez, recriar um total de 10/20/30/40/50 vezes em \"Desejo caótico\", completar todas as conquistas do evento.\n\n\n\n"
  },
  Activity_48719_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_48825_ActivityName = {
    Text = "Presente de Agradecimento do Gato da Escola"
  },
  Activity_48825_ActivityPlot = {
    Text = "Os Guardiões do segredo podem escolher 1 dos seguintes Corpos Despertos limitados para Despertar!"
  },
  Activity_48825_ActivityTips = {
    Text = "<Title:Visão Geral>\nSe não fosse pela sua vigilância entusiástica, Misaq poderia ter ficado para sempre enterrado na longa noite. Agora, cumprimos nossa promessa, atravessamos dificuldades e chegamos ao momento de meio aniversário. Por isso, o gato da escola lhe presenteará com um presente especial como forma de agradecimento pela sua companhia ao longo de todo esse tempo.\n\n<Title:Regras do Evento>\nDurante o evento, cada Guardião pode escolher 1 Corpo Desperto entre 8 Corpos Despertos SSR limitados, incluindo Tulu, Daffodil, Sorel, Lily, Murphy, Wanda, Salvador e \"24\".\nQuando um Guardião selecionar um Corpo Desperto já despertado, ele será convertido no Fragmento correspondente*1 e sedimento fundamental*50; se o nível de Despertar Espiritual do Corpo Desperto correspondente estiver completo, será convertido em Fragmento de núcleo espiritual*1 e sedimento fundamental*150."
  },
  Activity_48825_BannerText = {
    Text = "Corpo Desperto Limitado Grátis"
  },
  Activity_48826_ActivityName = {
    Text = "Amanhecer e Crepúsculo"
  },
  Activity_48826_ActivityPlot = {
    Text = "Faça login diariamente para reivindicar a Roda do destino SSR limitada comemorativa \"Amanhecer e Crepúsculo\", até 16 no total!"
  },
  Activity_48826_ActivityTips = {
    Text = "<Title:Introdução>\nEste é um poema dedicado aos jogadores, sobre ideais, sobre fé e sobre o tempo passado juntos. Que o coração sincero nunca deixe de bater, e que a Chave de prata guie o caminho adiante.\n\n<Title:Regras do Evento>\nDurante o evento, os Guardiões do segredo podem fazer login diariamente para receber a Roda do destino SSR limitada comemorativa \"Amanhecer e Crepúsculo\" em \"Amanhecer e Crepúsculo\", com um total de até 16 reivindicações.\nAs recompensas serão desbloqueadas sequencialmente com base nos logins diários acumulados dos Guardiões do segredo, e as recompensas diárias de login serão atualizadas às 9h (GMT+8)."
  },
  Activity_48826_BannerText = {
    Text = "Roda do destino SSR Limitada Grátis"
  },
  Activity_48827_ActivityName = {
    Text = "Núcleo de prata no chapéu"
  },
  Activity_48827_ActivityPlot = {
    Text = "De acordo com estatísticas incompletas, nos últimos seis meses, o chapéu do Gato da escola foi acariciado milhares de vezes pelos Estudantes, e muitos pedaços minúsculos e discretos de Prata caíram no chão sem serem notados. Os zeladores ficaram bastante incomodados com isso. A escola agora recolheu e limpou completamente esses pedaços de Prata, armazenando-os nos achados e perdidos. Os proprietários são aconselhados a comparecer para reivindicá-los prontamente."
  },
  Activity_48827_ActivityTips = {
    Text = "<Title:Visão geral>\nDe acordo com estatísticas incompletas, nos últimos seis meses, os estudantes tiraram milhares de fotos do chapéu do gato da escola. Muitos pedaços pequenos e discretos de Prata caíram no chão, mas permanecem sem dono. Os zeladores responsáveis pela limpeza estão bastante incomodados. A escola agora recolheu esses pedaços de Prata, limpou-os completamente e os armazenou nos achados e perdidos. Os legítimos proprietários são convidados a comparecer para reivindicá-los.\n\n<Title:Regras do Evento>\nDurante o evento, os Guardiões do segredo podem fazer login diariamente para reivindicar 1000 de Prata em \"Núcleo de prata no chapéu\", com um máximo de 5 reivindicações.\nAs recompensas serão desbloqueadas sequencialmente com base nos logins acumulados dos Guardiões do segredo, e as recompensas diárias de login serão atualizadas às 9h (GMT+8)."
  },
  Activity_48827_BannerText = {
    Text = "Faça login para reivindicar toneladas de Prata"
  },
  Activity_48849_ActivityName = {
    Text = "Apóstolo do Mar"
  },
  Activity_48849_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Apóstolo do Mar\", os Guardiões podem usar equipes predefinidas pelo sistema que incluem Miryam para experimentar níveis designados infinitamente.\nAo experimentar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não são permitidos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, os jogadores podem reivindicar recompensas de teste na interface do evento."
  },
  Activity_48850_ActivityName = {
    Text = "Sopro da Fertilidade"
  },
  Activity_48850_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Sopro da Fertilidade\", os Guardiões do segredo podem usar formações predefinidas do sistema contendo Thais para experimentar fases designadas um número ilimitado de vezes.\nAo jogar as fases do evento, ajustes nos Corpos Despertos na formação não podem ser feitos.\n<Title:Recompensas do Evento>\nApós completar o desafio de uma fase com sucesso pela primeira vez, você pode reivindicar as recompensas de teste na interface do evento."
  },
  Activity_48851_ActivityName = {
    Text = "Senhora das profundezas"
  },
  Activity_48851_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Dama das Profundezas\", os Guardiões do segredo podem usar a formação predefinida do sistema contendo Murphy para experimentar fases designadas indefinidamente.\nOs Corpos Despertos na Formação não podem ser ajustados durante as fases do evento.\n<Title:Recompensas do Evento>\nApós completar o desafio de uma fase pela primeira vez, uma recompensa de teste pode ser reivindicada na interface do evento."
  },
  Activity_48852_ActivityName = {
    Text = "Rainha de Espinhos"
  },
  Activity_48852_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Rainha de Espinhos\", Guardiões do segredo podem usar equipes predefinidas pelo sistema que incluem Wanda para experimentar níveis designados infinitamente.\nAo experimentar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não são permitidos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, os jogadores podem reivindicar recompensas de teste na interface do evento."
  },
  Activity_48853_ActivityName = {
    Text = "Poema Sem Nome"
  },
  Activity_48853_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Poema Sem Nome\", os Guardiões podem usar equipes predefinidas pelo sistema que incluem Horla para experimentar níveis designados infinitamente.\nAo experimentar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não são permitidos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, os jogadores podem reivindicar recompensas de demonstração na interface do evento."
  },
  Activity_48854_ActivityName = {
    Text = "Detetive Sortudo"
  },
  Activity_48854_ActivityTips = {
    Text = "<Title:Regras do Evento>\n Durante o evento \"Detetive Sortudo\", os Guardiões do segredo podem usar formações predefinidas do sistema contendo Ryker para experimentar fases designadas um número ilimitado de vezes.\nAo experimentar as fases do evento, os Corpos Despertos na formação não podem ser ajustados. \n<Title:Recompensas do Evento>\n Após completar o desafio da fase com sucesso pela primeira vez, você pode reivindicar as recompensas de teste na interface do evento."
  },
  Activity_48855_ActivityName = {
    Text = "Flor de Lodo"
  },
  Activity_48855_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Flor de Lodo\", Guardiões do segredo podem usar equipes predefinidas pelo sistema que incluem Lily para experimentar níveis designados infinitamente.\nAo jogar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não são permitidos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, os jogadores podem reivindicar recompensas de teste na interface do evento."
  },
  Activity_48856_ActivityName = {
    Text = "Madame de Vermelho"
  },
  Activity_48856_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Madame de Vermelho\", os Guardiões do segredo podem usar a formação predefinida do sistema contendo Sorel para experimentar fases designadas indefinidamente.\nOs Corpos Despertos na Formação não podem ser ajustados durante as fases do evento.\n<Title:Recompensas do Evento>\nApós completar o desafio de uma fase pela primeira vez, uma recompensa de teste pode ser reivindicada na interface do evento."
  },
  Activity_49249_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_49249_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_49405_ActivityName = {
    Text = "Atividade de Desbloqueio com Desconto do Evento de desabafo"
  },
  Activity_49406_ActivityName = {
    Text = "Atividade de Taxa de Sincronização em Dobro"
  },
  Activity_51127_ActivityName = {
    Text = "História magia·cópia de luz"
  },
  Activity_51127_ActivityPlot = {
    Text = "As tarefas atribuídas por Boneca nunca são simples. \nMesmo com várias lembranças para todos se \"divertirem\", como os guardiões poderiam não ficar assustados ao levar um grupo de despertadores pela primeira vez? \nMas, não se esqueça de \"divertir-se\""
  },
  Activity_51127_ActivityStageEndContent = {
    Text = "O evento terminou, atualmente só é possível participar da\"Loja de script mágico\""
  },
  Activity_51127_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\n1. O evento de jogabilidade \"A Magia da História\" está de volta por tempo limitado! Guardiões do segredo podem acessar a \"Loja de roteiros mágicos\" e \"Recompensas de Conquista\" para obter a Roda do destino exclusiva do evento \"Mágica 35mm\" e o avatar exclusivo do evento \"Por nome da Chave de Prata: Lily\" mais uma vez!\n2. Durante o evento, \"Operação Especial: A Magia da História\" estará disponível para acesso gratuito por tempo limitado.\n\n<Title:Período do Evento>\n1. De 3 de junho, 9:00 a 17 de junho, 9:00 (GMT+8), todo o conteúdo na introdução do evento pode ser participado.\n2. De 17 de junho, 9:00 a 24 de junho, 9:00 (GMT+8), apenas a \"Loja de roteiros mágicos\" e as \"Recompensas de Conquista\" permanecerão acessíveis; outros conteúdos terão sido encerrados e não poderão ser participados.\n\n<Title:Misterio do Roteiro>\n1. \"Misterio do roteiro\" consiste em 9 fases de material, com uma fase sendo desbloqueada automaticamente a cada dia. Após o desbloqueio, você deve concluir a fase de Operação Especial anterior para desafiá-la.\n2. Cada desafio consome 60 pontos de Lingfétide. Desafios bem-sucedidos recompensam você com a moeda do evento \"Inspiração Errante\" e materiais de cultivo. Concluir as fases de material neste evento suporta reencenação.\n3. Você pode usar o apoio de Alumni e \"Resonância: Valor de Fase do Diretor\" para ajudar a concluir as fases mais facilmente.\n\n<Title:Bônus de Inspiração>\n1. Guardiões do segredo com Corpos Despertos ou Rodas do destino específicos (não é necessário estar na Formação) ganham bônus adicionais de drop de \"Inspiração Errante\" nas recompensas de tarefa de \"Misterio do roteiro\" (incluindo reencenação). Os bônus específicos são os seguintes:\nCorpo Desperto \"Lily\": Despertar Espiritual 0/1/2/3 e acima, bônus 20%/30%/40%/50%\nRoda do destino SSR \"Graça Através da Dor\": Empilhamento 0/1/2/3 e acima, bônus 20%/30%/40%/50%\nRoda do destino SR \"Mágica 35mm\": Empilhamento 0/1/2/3 e acima, bônus 20%/30%/40%/50%\n2. Os \"Bônus de Inspiração\" de diferentes Corpos Despertos ou Rodas do destino são acumuláveis.\n\n<Title:Resonância: Valor de Fase do Diretor>\n1. Guardiões do segredo podem adquirir \"Coração da interpretação\" ao completar conquistas do evento.\n2. Consumir \"Coração da interpretação\" para ativar \"Resonância: Valor de Fase do Diretor\" torna os Guardiões do segredo mais fortes na jogabilidade do evento \"Misterio do roteiro\" e \"Operação Especial: A Magia da História,\" e aprimora as recompensas de \"Inspiração Errante\" e Taxa de Sincronização obtidas após concluir desafios de \"Misterio do roteiro\".\n\n<Title:Recompensas de Conquista>\n1. Completar tarefas de conquista concede o avatar exclusivo do evento \"Por nome da Chave de Prata: Lily,\" moeda do evento \"Inspiração Errante,\" e Núcleo de prata.\n2. Inclui 25 tarefas: concluir cada fase de \"Misterio do roteiro\" uma vez, usar cada equipe de Domínio para concluir \"Misterio do roteiro\" 1/2 vezes, concluir cada evento de investigação em \"Operação Especial: A Magia da História\" uma vez, e completar todas as conquistas do evento.\n\n<Title:Operação Especial>\n1. Durante o evento, \"Operação Especial: A Magia da História\" pode ser desbloqueada gratuitamente.\n2. Em \"Operação Especial: A Magia da História,\" os Guardiões do segredo desafiarão usando uma configuração de equipe especial que inclui o preset de história \"Lily.\"\n\n<Title:Compensação de Ressurreição>\n1. Guardiões do segredo que desbloquearam anteriormente \"Operação Especial: A Magia da História\" receberão uma compensação de \"Inspiração Errante\" *1000 ao desbloquear novamente durante este evento de ressurreição.\nGuardiões do segredo que obtiveram anteriormente o avatar exclusivo do evento \"Por nome da Chave de Prata: Lily\" terão quaisquer recompensas repetidas automaticamente convertidas em \"Inspiração Errante\" *3000.\nGuardiões do segredo que obtiveram anteriormente o material de ativação de Resonância \"Coração da interpretação\" terão cada \"Coração da interpretação\" adicional obtido automaticamente convertido em \"Cupom de ouro rosa\" *5000.\n"
  },
  Activity_51127_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_51611_ActivityName = {
    Text = "A Magia da História"
  },
  Activity_51611_ActivityTips = {
    Text = "<Title:Condições de Participação>\n・Complete \"operação\" 2-9·Normal para participar.\n<Title:Evento de Investigação>\n・Durante o evento, um novo evento de investigação na \"história magia\" será lançado todos os dias, os guardiões poderão desbloqueá-lo e investigá-lo sem exaustão de inventário. Ao completar eventos de investigação, é possível obter núcleo puro, distintivo de investigação e experiência do guardião, entre outras recompensas.\n・Após o evento, o progresso de investigação na \"história magia\" será mantido, e os guardiões podem gastar jóia d na investigação de desbloqueio de registos especiais para concluir eventos de investigação não finalizados durante o evento, obtendo as mesmas recompensas que durante o evento. <Title:Recompensas Limitadas>\n・Recompensas limitadas estarão disponíveis durante o evento. Os guardiões que completarem o modo normal \"história magia\" e os eventos de investigação \"história magia\" poderão obter núcleo puro, pedra filosofal e prata! As recompensas limitadas só estarão disponíveis durante o evento e serão inacessíveis após o término do evento"
  },
  Activity_51888_ActivityName = {
    Text = "Profanação"
  },
  Activity_51905_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_51905_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_52040_ActivityName = {
    Text = "Cerimônia do Abismo"
  },
  Activity_52040_ActivityPlot = {
    Text = "No reflexo do mar profundo, o sonho do rei se dissipa, o reino dos deuses apodrece.\nEla vem dos sonhos antigos, entra nas ruínas do futuro.\nEla pergunta ao abismo, o abismo permanece em silêncio.\nEla oferece ao abismo, e a resposta é ela mesma"
  },
  Activity_52040_ActivityStageEndContent = {
    Text = "Evento encerrado, apenas disponível para \"Resposta do Abismo\""
  },
  Activity_52040_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\n1. Durante o evento, os Guardiões do segredo podem coletar moedas do evento através das jogabilidades por tempo limitado \"Emergência do Reino Divino\", \"Decreto do Rei\" e \"Recompensas de Conquistas\". A moeda do evento pode ser usada em \"Resposta Abissal\" para obter recompensas em itens, incluindo a Roda do destino SR exclusiva do evento \"Chamado das Profundezas\", Pedra Filosofal, Núcleo Imaculado e Núcleo de Lumen.\n2. \"Visão de Sonhos Estranhos: Profanação\" estará acessível gratuitamente durante o evento.\n\n<Title:Duração do Evento>\n1. Das 9h de 17 de junho às 9h de 1 de julho (GMT+8), todo o conteúdo do evento estará disponível.\n2. Das 9h de 1 de julho às 9h de 8 de julho (GMT+8), apenas \"Resposta Abissal\" e \"Recompensas de Conquistas\" estarão disponíveis; outros conteúdos ficarão inacessíveis.\n\n<Title:Emergência do Reino Divino>\n1. \"Emergência do Reino Divino\" inclui 5 fases, desbloqueando uma a cada 2 dias.\n2. Cada desafio custa 120 de Lingfétide, e desafios bem-sucedidos concedem as moedas do evento \"Lágrimas do Sacerdote\", \"Sangue do adorador\" e \"Medula do Sacrificador\". Para recompensas em dobro, são necessários 240 de Lingfétide; enquanto as recompensas da missão dobram, as recompensas de Taxa de Sincronização permanecem inalteradas.\n3. Após alcançar 100% em \"Recompensas de Conquistas\", você desbloqueia a função \"Reproduzir\" para as fases concluídas. Cada \"Reproduzir\" consome 120 de Lingfétide. Observação: nenhuma Taxa de Sincronização é obtida através de \"Reproduzir\".\n4. Você pode usar a ajuda de Ex-Alunos e a \"Ressonância: Cerimônia Abissal\" para ajudar a concluir as fases.\n\n<Title:Bônus de Oferenda>\n1. Certos Corpos Despertos ou Rodas do destino (não precisam ser mobilizados) possuídos pelos Guardiões do segredo aumentam a taxa de drop de \"Lágrimas do Sacerdote\", \"Sangue do adorador\" e \"Medula do Sacrificador\" em \"Emergência do Reino Divino\" (incluindo reprodução). Os bônus são:\nCorpo Desperto \"Miryam\": Despertar Espiritual 0/1/2/3+; Bônus de 20%/30%/40%/50%\nRoda do destino SSR \"Poder Devoto\": Reforço 0/1/2/3+; Bônus de 20%/30%/40%/50%\nRoda do destino SR \"Chamado das Profundezas\": Reforço 0/1/2/3+; Bônus de 20%/30%/40%/50%\n2. Bônus de diferentes Corpos Despertos ou Rodas do destino se acumulam.\n\n<Title:Ressonância: Cerimônia Abissal>\n1. Os Guardiões do segredo podem obter \"Crença\" ao concluir conquistas do evento.\n2. Usar \"Crença\" para ativar \"Ressonância: Cerimônia Abissal\" concede os seguintes bônus:\n(1) Fortalece os Guardiões do segredo em \"Emergência do Reino Divino\" para facilitar os desafios.\n(2) Aumenta a moeda do evento obtida nos desafios de \"Emergência do Reino Divino\".\n(3) Desbloqueia a jogabilidade do evento \"Decreto do Rei\".\n\n<Title:Decreto do Rei>\nAtivar a ressonância \"Provação do Sacrifício\" concede 60 \"Lágrimas do Sacerdote\" a cada hora, acumulando até 25 horas.\n\n<Title:Resposta Abissal>\n1. \"Resposta Abissal\" apresenta três altares, desbloqueados da seguinte forma:\n\"Altar das Lágrimas\": Abre às 9h de 17 de junho.\n\"Altar do Sangue\": Abre às 9h de 19 de junho.\n\"Altar das Almas\": Abre às 9h de 21 de junho.\n2. Cada oferenda consome 500 \"Lágrimas do Sacerdote\"/\"Sangue do adorador\"/\"Medula do Sacrificador\" e concede cinco recompensas aleatórias de itens do altar.\n3. As recompensas em itens de cada altar são categorizadas em \"Bênçãos do Reino Divino\" e \"Recompensas Mundanas\". Redefinir pode reabastecer as quantidades dos itens especificados:\n(1) Duas primeiras redefinições: Quando as \"Bênçãos do Reino Divino\" se esgotarem, os Guardiões do segredo podem optar por redefinir, reabastecendo as quantidades de \"Bênçãos do Reino Divino\" e \"Recompensas Mundanas\"; continuar fazendo oferendas é permitido até que as \"Recompensas Mundanas\" se esgotem, exigindo uma redefinição para continuar as oferendas.\n(2) A partir da terceira redefinição: Apenas as \"Recompensas Mundanas\" são reabastecidas após a redefinição; as \"Bênçãos do Reino Divino\" não são.\n\n<Title:Visão de Sonhos Estranhos>\n1. \"Visão de Sonhos Estranhos\" é um novo tipo de operação de investigação, enfatizando a representação textual em vez de passagens de história convencionais.\n2. Em \"Visão de Sonhos Estranhos: Profanação\", você se conectará com o espírito de Miryam para ler suas memórias, testemunhando suas dificuldades de infância em Lemuria, sua confusão e lutas movidas pela fé, e seu caminho para se tornar uma salvadora e destruidora...\n3. \"Visão de Sonhos Estranhos: Profanação\" estará gratuita durante o evento. Novos eventos serão lançados a cada 2 dias, e concluí-la concede Núcleo de prata e a Roda do destino SR exclusiva do evento \"Chamado das Profundezas\" nas recompensas de conquistas, disponível apenas durante o evento.\n4. Após o evento, o progresso de \"Visão de Sonhos Estranhos: Profanação\" será mantido. Se não for desbloqueada durante o evento, poderá ser desbloqueada após o evento usando 7 \"Ponto de partida real\".\n5. Independentemente do período do evento, concluir \"Visão de Sonhos Estranhos: Profanação\" concede uma \"Ordem de chave: Sacrifício ao Mar\"."
  },
  Activity_52040_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_53727_ActivityName = {
    Text = "Dia de retorno à escola"
  },
  Activity_53727_ActivityTips = {
    Text = "<Title:Introdução do Evento>\nAs tarefas do \"Dia de retorno à escola\" são divididas em 4 grupos, desbloqueando no 1º, 2º, 3º e 4º dias do evento.\nOs Guardiões do segredo podem obter \"Convite de Volta às Aulas\" ao completar as tarefas do \"Dia de retorno à escola\".\nUsar o \"Convite de Volta às Aulas\" permite que os Guardiões do segredo resgatem recompensas generosas na \"Loja de volta às aulas\"."
  },
  Activity_53728_ActivityName = {
    Text = "Apoie a nova jornada"
  },
  Activity_53728_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\n Durante o evento \"Apoie a nova jornada\", os Guardiões do segredo receberão recompensas em dobro de Cupom de ouro rosa e materiais após concluir \"Preparação e tempera\", \"Resíduo turvo\", \"Resíduo das Profundezas\", \"Resíduo orgânico\", \"Resíduo dimensional\", \"Cluster caótico\", \"Ruínas de Ponape\", \"Ninho de Vermes\" e \"Garganta de Schwarzschild\". Um total de 6 recompensas em dobro pode ser aproveitado a cada dia.\nQuaisquer chances de recompensa em dobro não utilizadas no dia serão redefinidas às 9:00 (GMT+8) do dia seguinte. Guardiões do segredo, lembrem-se de usá-las a tempo!"
  },
  Activity_53729_ActivityName = {
    Text = "Retorno à escola para registro"
  },
  Activity_53729_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\nOs Guardiões do segredo podem resgatar a recompensa diária de login em \"Relatório de Volta às Aulas\" após entrar no jogo a cada dia.\nAs recompensas serão desbloqueadas em sequência com base nos logins acumulados dos Guardiões do segredo, e as recompensas de login diário serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_53829_ActivityName = {
    Text = "Com o livro da rosa"
  },
  Activity_53829_ActivityPlot = {
    Text = "Diamantes dourados, pérolas brilhantes... \nInúmeros adornos luxuosos lhe deram uma ilusão de imperatriz \nAgora, ela está determinada a manter essa ilusão para sempre"
  },
  Activity_53829_ActivityStageEndContent = {
    Text = "Evento encerrado, apenas disponível para \"Festival Dourado\""
  },
  Activity_53829_ActivityTips = {
    Text = "<Title:Descrição da Atividade>\n1, Durante o período da atividade, os guardiões do segredo podem coletar a moeda da atividade \"Leque de Penas do Espírito Avestruz\" através dos modos limitados \"Memórias de Rosas\" e \"Recompensa de Conquista\". O \"Leque de Penas do Espírito Avestruz\" pode ser trocado por recompensas generosas no \"Celebração Dourada e Vermelha\", incluindo a roda do destino SR limitada da atividade \"Milhões de Olhares Amorosos\", \"Núcleo Imaculado\", \"Núcleo de Lumen\", \"Fragmentos de Pedra Sábia\", \"Cristal de Mimese\" e outros. \n2, Durante o período da atividade, completar as missões da \"Recompensa de Conquista\" pode resultar em um ícone limitado da atividade \"Por nome da Chave de Prata: Sorel\", a roda do destino SR limitada \"Milhões de Olhares Amorosos\", Núcleo de Prata e uma grande quantidade de moeda da atividade \"Leque de Penas do Espírito Avestruz\". \n3, Durante o período da atividade, \"Registro da força-tarefa: Hino à Rosa\" será aberto gratuitamente. \n\n<Title:Tempo da Atividade>\n1, 1 de julho às 9:00 - 15 de julho às 9:00 (GMT+8), todos os conteúdos da atividade estarão disponíveis para participação. \n2, 15 de julho às 9:00 - 22 de julho às 9:00 (GMT+8), apenas \"Celebração Dourada e Vermelha\" e \"Recompensa de Conquista\" serão mantidos; outros conteúdos estarão concluídos e não poderão ser participados. \n\n<Title: Memórias de Rosas>\n1, \"Memórias de Rosas\" contém 9 fases, uma será automaticamente aberta a cada dia. \n2, Cada desafio consumirá \"Lingfétide\" × 120. Desafiar diferentes fases não apenas resultará em diferentes materiais, mas também concederá a moeda da atividade \"Leque de Penas do Espírito Avestruz\". \n3, As fases da atividade desta vez são fases de combate direto, e após a conclusão, poderão ser reproduzidas! Cada \"Reproduzir\" consumirá \"Lingfétide\" × 120. \n4, Atenção: ao usar a função \"Reproduzir\", a taxa de sincronização não será obtida. \n\n<Title:Bônus do Leque>\n1, Os guardiões do segredo que possuem corpos despertos ou rodas do destino específicos (não é necessário estar em campo) podem fazer com que a moeda \"Leque de Penas do Espírito Avestruz\" nas recompensas das missões da fase \"Memórias de Rosas\" receba um bônus de queda adicional (incluindo reprodução), os bônus específicos são os seguintes: \n· Corpo Desperto \"Sorel\": Despertar 0/1/2/3 e acima, bônus de 20%/30%/40%/50% \n· Roda do destino SSR \"Em Nome de Rosa\": Posição sobreposta 0/1/2/3 e acima, bônus de 20%/30%/40%/50% \n· Roda do destino SR \"Milhões de Olhares Amorosos\": Posição sobreposta 0/1/2/3 e acima, bônus de 20%/30%/40%/50% \n2, Os bônus do \"Leque\" de diferentes corpos despertos ou rodas do destino serão contabilizados de forma acumulativa. \n\n<Title:Registro da Força-Tarefa>\n1, Durante o período da atividade, os guardiões do segredo que já desbloquearam \"Registro da força-tarefa: Hino à Rosa\" anteriormente receberão uma compensação de \"Leque de Penas do Espírito Avestruz\" ×600 ao desbloquear novamente. \n2, No \"Registro da força-tarefa: Hino à Rosa\", os guardiões do segredo usarão uma formação especial que inclui a pré-configuração da trama \"Sorel\" para desafios."
  },
  Activity_53829_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_54375_ActivityName = {
    Text = "Hino à Rosa"
  },
  Activity_54375_ActivityPlot = {
    Text = "Senhoras e senhores.\nA noite gentil abriu suas cortinas—preparem sua melhor bebida.\nEsta é uma longa história. Permitam-nos contá-la com calma."
  },
  Activity_54375_ActivityTips = {
    Text = "<Title:Condições de Participação>\nConclua a \"Operação de investigação\" 2–9 (Normal) para participar.\n<Title:Investigação de eventos>\nDurante o período do evento, uma nova investigação de eventos de \"Hino à Rosa\" será lançada diariamente. Guardiões do segredo podem desbloquear e investigar sem consumir inventário. Após concluir a investigação de eventos, recompensas como Núcleo Imaculado, Medalha de investigação e Experiência do Guardião de Segredos podem ser obtidas.\nApós o término do evento, o progresso de investigação de \"Hino à Rosa\" será mantido, e Guardiões do segredo podem consumir Perolas de Erosão no Registro da força-tarefa para desbloquear investigações não concluídas. Concluir investigações de eventos não concluídas durante o período do evento também concederá recompensas consistentes com as do evento.<Title:Recompensas por Tempo Limitado>\nRecompensas por tempo limitado estarão disponíveis durante o evento. Guardiões do segredo podem obter Núcleo Imaculado, pedra Filosofal e Prata após concluir \"Hino à Rosa\" (modo Normal) e completar investigações de eventos de \"Hino à Rosa\"! Recompensas por tempo limitado estão disponíveis apenas durante o período do evento e não podem ser concluídas ou reivindicadas após o término do evento."
  },
  Activity_54402_ActivityName = {
    Text = "Paciente esquizofrênico·Caos"
  },
  Activity_54402_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Paciente esquizofrênico·Caos\", os Guardiões podem usar equipes predefinidas pelo sistema contendo \"24\" para experimentar níveis designados um número ilimitado de vezes.\nAo jogar os níveis do evento, ajustes no Corpo Desperto na formação da equipe não podem ser feitos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio de um nível pela primeira vez, você pode reivindicar recompensas de demonstração na interface do evento."
  },
  Activity_54403_ActivityName = {
    Text = "Chave da porta"
  },
  Activity_54403_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Chave da porta\", os Guardiões do segredo podem usar a formação predefinida do sistema contendo Tawil para experimentar fases designadas indefinidamente.\nOs Corpos Despertos na Formação não podem ser ajustados durante as fases do evento.\n<Title:Recompensas do Evento>\nApós completar o desafio de uma fase pela primeira vez, uma recompensa de teste pode ser reivindicada na interface do evento."
  },
  Activity_54404_ActivityName = {
    Text = "Bispo da Misericórdia"
  },
  Activity_54404_ActivityTips = {
    Text = "<Title:Regras do Evento>\n Durante o evento \"Bispo da Misericórdia\", os Guardiões do segredo podem usar a formação predefinida do sistema que inclui Salvador para experimentar fases designadas um número ilimitado de vezes.\nAo experimentar as fases do evento, os Corpos Despertos na formação não podem ser ajustados. \n<Title:Recompensas do Evento>\n Após completar o desafio da fase pela primeira vez, você pode reivindicar as recompensas de teste na interface do evento."
  },
  Activity_54405_ActivityName = {
    Text = "Paciente esquizofrênico·Ultra"
  },
  Activity_54405_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Paciente Fragmentado · Dimensão\", os Guardiões podem usar equipes predefinidas pelo sistema que incluem \"24\" para experimentar níveis designados infinitamente.\nAo experimentar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não são permitidos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, os jogadores podem reivindicar recompensas de teste na interface do evento."
  },
  Activity_54406_ActivityName = {
    Text = "Apóstolo do Mar"
  },
  Activity_54406_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Apóstolo do Mar\", os Guardiões podem usar equipes predefinidas pelo sistema que incluem Miryam para experimentar níveis designados infinitamente.\nAo experimentar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não são permitidos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, os jogadores podem reivindicar recompensas de teste na interface do evento."
  },
  Activity_54407_ActivityName = {
    Text = "Intérprete Eterno"
  },
  Activity_54407_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Intérprete Eterno\", os Guardiões podem usar equipes predefinidas pelo sistema que incluem Hameln para experimentar níveis designados infinitamente.\nAo experimentar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não são permitidos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, os jogadores podem reivindicar recompensas de teste na interface do evento."
  },
  Activity_54408_ActivityName = {
    Text = "Ceifadora de Almas"
  },
  Activity_54408_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Ceifadora de Almas\", os Guardiões podem usar equipes predefinidas pelo sistema que incluem Helot: Catena para experimentar níveis designados infinitamente.\nAo experimentar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não são permitidos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, os jogadores podem reivindicar recompensas de demonstração na interface do evento."
  },
  Activity_54409_ActivityName = {
    Text = "Paciente esquizofrênico·mar profundo"
  },
  Activity_54409_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Paciente esquizofrênico·mar profundo\", Guardiões do segredo podem usar equipes predefinidas pelo sistema que incluem \"24\" para experimentar níveis designados um número ilimitado de vezes.\nAo jogar os níveis do evento, ajustes no Corpo Desperto na formação da equipe não podem ser feitos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, você pode reivindicar recompensas de teste na interface do evento."
  },
  Activity_54410_ActivityName = {
    Text = "Paciente esquizofrênico · Carne e sangue"
  },
  Activity_54410_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Paciente esquizofrênico · Carne e sangue\", Guardiões do segredo podem usar equipes predefinidas pelo sistema que incluem \"24\" para experimentar níveis designados infinitamente.\nAo experimentar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não são permitidos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, os jogadores podem reivindicar recompensas de teste na interface do evento."
  },
  Activity_54411_ActivityName = {
    Text = "Cérebro Corrompido"
  },
  Activity_54411_ActivityTips = {
    Text = "<Title:Regras do evento>\n· Durante o evento \"Cérebro em decomposição\", o Guardião pode usar o esquadrão predefinido contendo \"Derretimento · Dore\" para experimentar infinitamente as fases designadas.\n· Ao experimentar as fases do evento, não é possível ajustar os corpos despertos no esquadrão.\n<Title:Recompensas do evento>\n· Após concluir o desafio da fase pela primeira vez, é possível coletar a recompensa de teste na interface do evento.\n\n."
  },
  Activity_54521_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_54521_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_54522_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_54522_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_54523_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_54523_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_54524_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_54524_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_54525_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_54525_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_54526_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_54526_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_54527_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_54527_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_54596_ActivityName = {
    Text = "Presente de Sabedoria"
  },
  Activity_54596_ActivityTips = {
    Text = "<Title:Introdução ao Evento>\n1, Após os Guardiões do Segredo completarem as tarefas designadas do evento, poderão receber recompensas abundantes como \"Parque Prototípico\", \"Livro de rotação\", \"Horizonte de Protótipo\", \"modelo de loop\", \"Núcleo de Retorno da Alma\", \"Núcleo de Retorno do Destino\", além de \"Capítulo Esquecido\" com corpos despertos e rodas do destino limitados, e \"Capítulo das Estrelas\" com corpos despertos e rodas do destino limitados, além de um quadro de avatar exclusivo do evento \"Retângulo Prateado\" e aceleração da Experiência do Guardião de Segredos!\n2, Este evento estará permanentemente aberto. Após completar todas as tarefas do evento e reivindicar as recompensas, o evento terminará no dia seguinte às 9:00 (GMT+8) e não será mais exibido.\n\n<Title:Elogio Supremo>\n1, Completar as tarefas designadas do evento pode conceder o efeito \"Elogio Supremo\", acelerando a Experiência do Guardião de Segredos, podendo chegar até 100%. Quando múltiplos efeitos \"Elogio Supremo\" estiverem ativos, o efeito de aceleração mais alto será considerado.\n2, Ao desbloquear ou obter um efeito \"Elogio Supremo\" de nível mais alto, a Experiência do Guardião de Segredos será imediatamente aumentada de acordo com a proporção de aceleração e o total de Experiência do Guardião de Segredos que pode ser acelerada.\n3, Após desbloquear o \"Elogio Supremo\", cada vez que o Guardião do Segredo ganha Experiência do Guardião de Segredos, receberá uma quantidade adicional de Experiência do Guardião de Segredos correspondente à proporção de aceleração.\n4, Por favor, note que a Experiência do Guardião de Segredos adicional trazida pelo \"Elogio Supremo\" não será incluída no total de Experiência do Guardião de Segredos que pode ser acelerada.\n5, Total atual de Experiência do Guardião de Segredos que pode ser acelerada: {s1}.\n6, Experiência do Guardião de Segredos adicional acumulada por aceleração: {s2} ({s3}%)."
  },
  Activity_55110_ActivityName = {
    Text = "Antes que a primavera murche"
  },
  Activity_55110_ActivityPlot = {
    Text = "As risadas das meninas ecoam no jardim ainda não em chamas.\nPausar para lembrar dos belos tempos passados, meu amigo.\nOuça a primavera que ainda não murchou, contando suavemente as histórias do passado"
  },
  Activity_55110_ActivityStageEndContent = {
    Text = "Evento encerrado, apenas disponível para \"Estufa de Colette\""
  },
  Activity_55110_ActivityTips = {
    Text = "<Title:Introdução ao Evento>\n1, Durante o evento, o Guardião pode coletar três tipos de \"poemas\" através das atividades limitadas \"Jardim de Memórias\", \"Beijo da Musa\" e \"Recompensa de Conquista\". Os \"poemas\" podem ser trocados na \"Casa de Flores da Colette\" para obter recompensas de itens, incluindo a Roda do Destino SR limitada ao evento \"Flores e Poemas do Passado\", \"Núcleo Imaculado\", \"Núcleo de Lumen\", \"Fragmentos de Pedra Sábia\", \"Cristal de Mimese\" e outros. \n2, Durante o evento, o \"Registro da Força-Tarefa: Morada da Rosa\" estará disponível gratuitamente. \n\n<Title:Período do Evento>\n1, 15 de julho, 9:00 - 29 de julho, 9:00 (GMT+8), todos os conteúdos do evento estão disponíveis para participação. \n2, 29 de julho, 9:00 - 5 de agosto, 9:00 (GMT+8), apenas a \"Casa de Flores da Colette\" e \"Recompensa de Conquista\" estarão disponíveis, todos os outros conteúdos terão terminado e não poderão ser participados. \n\n<Title: Jardim de Memórias>\n1, \"Jardim de Memórias\" contém 5 fases, cada uma se abrirá automaticamente a cada 2 dias. \n2, Cada desafio consumirá \"Lingfétide\" × 120, e ao completar com sucesso, o Guardião receberá a moeda do evento \"poesia melancólica\", \"Poema de Arrependimento\" e \"Poesia Alegre\". \n3, Após concluir a fase, a função \"Reproduzir\" será desbloqueada para essa fase. Observe: ao usar a função \"Reproduzir\", não será possível obter a Taxa de Sincronização. \n4, É possível usar a ajuda da associação de ex-alunos e \"Ressonância: Elegia do Jardim\" para facilitar a conclusão. \n5, No segundo dia após a fase ser desbloqueada, a dificuldade de loucura para essa fase será desbloqueada. Completar a primeira vez na dificuldade de loucura garantirá uma rica recompensa de moeda do evento. \n6, Observe: os desafios na dificuldade de loucura não consomem Lingfétide, não podem ser reproduzidos, e após a primeira conclusão, desafios repetidos não concederão mais recompensas de moeda do evento. \n\n<Title: Bônus de Poesia>\n1, O Guardião que possui um Corpo Desperto ou Roda do Destino específico (não é necessário estar em campo) pode fazer com que as recompensas das missões da fase \"Jardim de Memórias\" de \"poesia melancólica\", \"Poema de Arrependimento\" e \"Poesia Alegre\" obtenham um bônus de queda adicional (incluindo reprodução), os bônus específicos são os seguintes: \n· Corpo Desperto \"Horla\": Despertar 0/1/2/3 ou mais, bônus de 20%/30%/40%/50% \n· Roda do Destino SSR \"O Último Verso\": Sobreposição 0/1/2/3 ou mais, bônus de 20%/30%/40%/50% \n· Roda do Destino SR \"Flores e Poemas do Passado\": Sobreposição 0/1/2/3 ou mais, bônus de 20%/30%/40%/50% \n2, Diferentes Corpos Despertos ou Rodas do Destino têm o \"bônus de poesia\" calculado de forma acumulativa. \n3, Notavelmente, a recompensa do primeiro desafio na dificuldade de loucura não será afetada pelo \"bônus de poesia\". \n\n<Title:Ressonância: Elegia do Jardim>\n1, O Guardião pode obter \"Coração de Cinzas\" completando conquistas do evento. \n2, Consumindo \"Coração de Cinzas\", ativar \"Ressonância: Elegia do Jardim\" pode obter os seguintes bônus: \n(1) Fazendo o Guardião ficar mais forte na atividade \"Jardim de Memórias\", tornando os desafios mais fáceis. \n(2) Aumenta a moeda do evento obtida após completar o desafio \"Jardim de Memórias\". \n(3) Ativar a atividade \"Beijo da Musa\". \n\n<Title: Beijo da Musa>\n· Após ativar a ressonância \"Tudo cresce\", obtém automaticamente 60 \"poesia melancólica\" por hora, com um máximo de 25 horas armazenadas. \n· Após ativar a ressonância \"Trocar poema por flor\", \"Beijo da Musa\" pode obter 60 \"Poema de Arrependimento\" adicionais por hora. \n\n<Title: Casa de Flores da Colette>\n1, \"Casa de Flores da Colette\" tem três canteiros, os horários de abertura são os seguintes: \n· \"Canteiro de Íris\": Abre em 15 de julho às 9h. \n· \"Canteiro de Campânula\": Abre em 17 de julho às 9h. \n· \"Canteiro de Rosa\": Abre em 19 de julho às 9h. \n2, Cada troca consumirá 1000 \"poesia melancólica\"/\"Poema de Arrependimento\"/\"Poesia Alegre\", recebendo aleatoriamente cinco recompensas de itens do canteiro. \n3, As recompensas de itens de cada canteiro são divididas em \"itens especiais\" e \"itens comuns\", ao redefinir, é possível redefinir a quantidade restante de recompensas de itens especiais ao limite, as regras específicas são: \n(1) Nas duas primeiras redefinições: quando não houver quantidade restante de \"itens especiais\", o Guardião pode escolher redefinir; a redefinição restaurará a quantidade restante de \"itens especiais\" e \"itens comuns\" ao limite; também pode escolher continuar trocando, quando não houver quantidade restante de \"itens comuns\", será necessário redefinir para continuar trocando. \n(2) A partir da terceira redefinição: quando não houver quantidade restante de \"itens comuns\", será possível redefinir, a redefinição restaurará a quantidade restante de \"itens comuns\" ao limite, \"itens especiais\" não serão mais redefinidos. \n4, Após 5 de agosto, 9:00 (GMT+8), os \"poemas\" não trocados restantes serão recuperados na proporção de 200 por 5000 \"Cupom de ouro rosa\", por favor, o Guardião preste atenção ao verificar o e-mail. \n\n<Title: Registro da Força-Tarefa>\n1, Durante o evento, o \"Registro da Força-Tarefa: Morada da Rosa\" estará disponível gratuitamente. A cada 2 dias, novos eventos serão lançados, após concluir o \"Registro da Força-Tarefa: Morada da Rosa\", o Guardião poderá obter recompensas como Núcleo de Prata, Roda do Destino SR limitada ao evento \"Flores e Poemas do Passado\", entre outras, as recompensas de conquista estarão disponíveis apenas durante o evento, e não poderão ser completadas ou recebidas após o término do evento. \n2, Após o término do evento, o progresso da investigação do \"Registro da Força-Tarefa: Morada da Rosa\" será preservado, se não houver desbloqueio do \"Registro da Força-Tarefa: Morada da Rosa\" durante o evento, ainda será possível consumir \"Ponto de partida real\" ×7 para desbloquear após o término do evento. \n3, Independentemente de estar ou não durante o evento, após a conclusão do \"Registro da Força-Tarefa: Morada da Rosa\", o Guardião poderá obter \"Ordem de chave: Poema de oferenda da primavera\"."
  },
  Activity_55110_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_55457_ActivityName = {
    Text = "Fissão Tranquila"
  },
  Activity_56427_ActivityName = {
    Text = "Pastor das Almas: Reedição"
  },
  Activity_56427_ActivityPlot = {
    Text = "Ele sofreu por você, suportou suas tribulações.\nAtravés da Carne e sangue que Ele sacrificou, você foi curado;\nAtravés da Vida que Ele deu, você foi perdoado."
  },
  Activity_56427_ActivityStageEndContent = {
    Text = "O evento foi Concluído. Atualmente, apenas \"Local de venda beneficente da igreja\" está disponível."
  },
  Activity_56427_ActivityTips = {
    Text = "<Title:Descrição da Atividade>\n1. Durante o evento, o Guardião do Segredo pode coletar a moeda do evento \"Bônus de venda beneficente\" através das jogadas limitadas \"Caminho do Santuário\", \"Bondade dos Cidadãos\" e \"Recompensa de Conquista\". Os \"Bônus de venda beneficente\" podem ser trocados por itens aleatórios no \"Local de venda beneficente da igreja\", incluindo o SR Roda do destino limitado do evento \"Homem no espelho\", Núcleo Imaculado, Núcleo de Lumen, entre outros. \n2. Durante o evento, \"Registro da força-tarefa: A cor do sangue\" estará aberto gratuitamente. Completar as conquistas do evento também permitirá ganhar o ícone limitado do evento \"Por nome da Chave de Prata: Salvador\"!\n\n<Title:Período do Evento>\n1. De 26 de agosto às 9:00 até 9 de setembro às 9:00 (GMT+8), todos os conteúdos do evento estarão disponíveis para participação. \n2. De 9 de setembro às 9:00 até 16 de setembro às 9:00 (GMT+8), apenas o \"Local de venda beneficente da igreja\" e \"Recompensa de Conquista\" estarão disponíveis, enquanto os outros conteúdos estarão encerrados e não poderão ser acessados. \n\n<Title:Caminho do Santuário>\n1. O \"Caminho do Santuário\" contém 5 fases, sendo que uma nova fase será automaticamente desbloqueada a cada 2 dias. \n2. Cada tentativa de desafio consumirá \"Lingfétide\" × 120, e o sucesso no desafio resultará em \"Bônus de venda beneficente\". \n3. Após completar uma fase, a função de \"Reprodução\" dessa fase será desbloqueada. Atenção: Ao usar a função \"Reprodução\", não será possível obter a Taxa de Sincronização. \n4. Você pode usar a ajuda da associação de ex-alunos e \"Ressonância: O desvio da alma\" para facilitar sua passagem pelas fases. \n\n<Title:Aumento de Brilho>\n1. Sob a influência do \"Brilho da Alma\", o Guardião do Segredo que possui um corpo ou roda do destino específica (não é necessário estar em batalha) pode fazer com que os \"Bônus de venda beneficente\" nas recompensas das fases do \"Caminho do Santuário\" recebam um aumento de queda adicional (incluindo Reprodução). Os aumentos específicos são os seguintes: \n· Corpo Desperto \"Salvador\": Despertar 0/1/2/3 e acima, aumento de 20%/30%/40%/50%. \n· Roda do destino SSR \"Tábula das Escrituras\": sobreposição 0/1/2/3 e acima, aumento de 20%/30%/40%/50%. \n· Roda do destino SR \"Homem no espelho\": sobreposição 0/1/2/3 e acima, aumento de 20%/30%/40%/50%. \n2. Diferentes corpos ou rodas do destino têm seus \"Aumentos de Brilho\" calculados de forma acumulativa. \n3. Notavelmente, as recompensas de desafio da dificuldade de loucura não serão afetadas pelo \"Aumento de Brilho\". \n\n<Title:Ressonância: O desvio da alma>\n1. O Guardião do Segredo pode obter \"Coração de penitência\" ao completar as conquistas do evento. \n2. Consumindo \"Coração de penitência\", ative \"Ressonância: O desvio da alma\", podendo obter os seguintes aumentos: \n(1) Tornar o Guardião do Segredo mais forte nas jogadas do evento \"Caminho do Santuário\" e \"Registro da força-tarefa: A cor do sangue\", facilitando os desafios. \n(2) Aumentar a Taxa de Sincronização obtida após completar o desafio do \"Caminho do Santuário\". \n(3) Ativar a jogada do evento \"Bondade dos Cidadãos\". \n\n<Title:Bondade dos Cidadãos>\n1. Após ativar a ressonância \"Forma fácil\", você receberá automaticamente 60 \"Bônus de venda beneficente\" a cada hora, com um armazenamento máximo de 25 horas. \n2. Após ativar a ressonância \"Redenção, Redenção\", você receberá automaticamente 1800 Cupom de ouro rosa a cada hora. \n\n<Title: Local de venda beneficente da igreja>\n1. O \"Local de venda beneficente da igreja\" possui três lojas, com os horários de abertura a seguir: \n· \"Loja da Sra. Grey\": abre às 9:00 de 26 de agosto. \n· \"Venda Mágica do Grande John\": abre às 9:00 de 29 de agosto. \n· \"Venda especial de Smith\": abre às 9:00 de 1 de setembro. \n2. Cada troca consumirá 1000 \"Bônus de venda beneficente\", recebendo aleatoriamente cinco itens da loja como recompensa. \n3. As recompensas dos itens de cada loja são divididas em \"Item Especial\" e \"Item comum\", e ao reiniciar, poderá redefinir a quantidade restante das recompensas de itens especiais para o limite máximo. As regras específicas são: \n(1) Para as duas primeiras reinicializações: quando não houver mais itens especiais restantes, o Guardião do Segredo pode optar por reiniciar, o que irá redefinir as quantidades restantes dos itens especiais e comuns para o limite máximo; ou pode optar por continuar trocando, quando não houver mais itens comuns restantes, uma reinicialização será necessária para continuar trocando. \n(2) A partir da terceira reinicialização: somente quando não houver mais itens comuns restantes é que será possível reiniciar, e a reinicialização irá redefinir a quantidade restante dos itens comuns para o limite máximo, os itens especiais não serão mais redefinidos. \n4. Após 9 de setembro às 9:00 (GMT+8), os \"Bônus de venda beneficente\" não trocados restantes serão recuperados na proporção de 5000 Cupom de ouro rosa para cada 200 unidades, por favor, o Guardião do Segredo deve verificar o e-mail. \n\n<Title:Registro da força-tarefa>\n1. Durante o evento, \"Registro da força-tarefa: A cor do sangue\" estará aberto gratuitamente. \n2. Após o término do evento, o progresso da investigação do \"Registro da força-tarefa: A cor do sangue\" será mantido. Se não foi desbloqueado durante o evento, ainda será possível consumir \"Ponto de partida real\" × 7 para desbloquear após o término do evento. \n3. Independentemente de estar ou não durante o evento, após completar \"Registro da força-tarefa: A cor do sangue\", você receberá \"Ordem de chave: Chegada do Milagre\". \n\n<Title:Compensação de Reedição>\n1. Os Guardiões do Segredo que já desbloquearam \"Registro da força-tarefa: A cor do sangue\" receberão uma compensação de \"Bônus de venda beneficente\" × 700 durante este evento de reedição ao desbloqueá-lo novamente. \n2. Os Guardiões do Segredo que já obtiveram o ícone limitado do evento \"Por nome da Chave de Prata: Salvador\" ao obtê-lo novamente, serão automaticamente convertidos em \"Bônus de venda beneficente\" × 2000. \n3. Os Guardiões do Segredo que já obtiveram o material de ativação da ressonância \"Coração de penitência\", cada \"Coração de penitência\" adicional obtido será automaticamente convertido em \"Cupom de ouro rosa\" × 5000. \n"
  },
  Activity_56427_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_56428_ActivityName = {
    Text = "Sacrifício do Abismo·Reprodução"
  },
  Activity_56428_ActivityPlot = {
    Text = "No reflexo do mar profundo, o sonho do rei se dissipa, o reino dos deuses apodrece.\nEla vem dos sonhos antigos, entra nas ruínas do futuro.\nEla pergunta ao abismo, o abismo permanece em silêncio.\nEla oferece ao abismo, e a resposta é ela mesma"
  },
  Activity_56428_ActivityStageEndContent = {
    Text = "Evento encerrado, apenas disponível para \"Resposta do Abismo\""
  },
  Activity_56428_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\n1. Durante o período do evento, os Guardiões do segredo podem coletar a moeda do evento por meio dos modos por tempo limitado \"Nascimento do Reino Divino\", \"Santuario do Rei Deus\" e \"Recompensas de Conquista\". A moeda do evento pode ser usada em \"Resposta do Abismo\" para oferendas a fim de obter recompensas de itens, incluindo a Roda do destino SR por tempo limitado \"O Chamado do Mar Profundo\", Pedra Filosofal, Núcleo Imaculado, Núcleo do Vazio e mais.\n2. Durante o evento, \"Visão de Sonhos Estranhos: Profanação\" estará disponível gratuitamente. Concluir as conquistas do evento também concederá o avatar por tempo limitado \"Por nome da Chave de Prata: Miryam\"!\n\n<Title:Horário do Evento>\n1. De 4 de novembro, às 9:00, a 18 de novembro, às 9:00 (GMT+8), todos os conteúdos do evento estarão disponíveis para participação.\n2. De 18 de novembro, às 9:00, a 25 de novembro, às 9:00 (GMT+8), apenas \"Resposta do Abismo\" e \"Recompensas de Conquista\" permanecerão; os demais conteúdos estarão encerrados e indisponíveis.\n\n<Title: Nascimento do Reino Divino>\n1. \"Nascimento do Reino Divino\" consiste em 5 fases, com 1 fase abrindo automaticamente a cada 2 dias.\n2. Cada desafio consumirá 120 Lingfétide, e desafios concluídos com sucesso concederão moeda do evento.\n3. Após concluir uma fase, o recurso \"Reproduzir\" dessa fase será desbloqueado. Observação: usar o recurso \"Reproduzir\" não concederá Taxa de Sincronização.\n4. Você pode usar o suporte da Associação de Ex-Alunos e a \"Ressonância: Oferenda Abissal\" para ajudar a concluir as fases com mais facilidade.\n\n<Title: Bênção do Sacrifício>\n1. Guardiões do segredo com Corpos Despertos ou Rodas do destino específicos (não é necessário estarem na formação) podem ganhar bônus adicionais de drop para \"Lágrimas do Sacerdote\", \"Sangue do adorador\" e \"Medula do Sacrificador\" nas recompensas de tarefas de fase de \"Nascimento do Reino Divino\" (incluindo Reproduzir), com os seguintes bônus:\nCorpo Desperto \"Miryam\": Despertar Espiritual 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\nSSR Roda do destino \"Poder do piedoso\": Posição sobreposta 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\nSR Roda do destino \"O Chamado do Mar Profundo\": Posição sobreposta 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\n2. A \"Bênção do Sacrifício\" de diferentes Corpos Despertos ou Rodas do destino será calculada de forma cumulativa.\n3. Notavelmente, a recompensa de primeira conclusão de desafio na dificuldade de loucura não será afetada pela \"Bênção do Sacrifício\".\n\n<Title:Ressonância: Oferenda Abissal>\n1. Os Guardiões do segredo podem obter \"Coração Devoto\" ao concluir conquistas do evento.\n2. Consumir \"Coração Devoto\" ativa a \"Ressonância: Oferenda Abissal\", concedendo os seguintes bônus:\n(1) Torna os Guardiões do segredo mais fortes no modo de jogo do evento \"Nascimento do Reino Divino\", facilitando os desafios.\n(2) Aumenta a moeda do evento obtida após concluir os desafios de \"Nascimento do Reino Divino\".\n(3) Ativa o modo de jogo do evento \"Santuario do Rei Deus\".\n\n<Title: Santuario do Rei Deus>\nApós ativar a ressonância \"Prova de sacrifício\", você receberá automaticamente 60 \"Lágrimas do Sacerdote\" por hora, com armazenamento máximo de 25 horas.\n\n<Title: Resposta do Abismo>\n1. \"Resposta do Abismo\" possui três altares, com os seguintes horários de abertura:\n\"Altar das Lágrimas\": 4 de novembro, 9:00 ～ 25 de novembro, 9:00.\n\"Altar de Sangue\": 6 de novembro, 9:00 ～ 25 de novembro, 9:00.\n\"Altar das Almas\": 8 de novembro, 9:00 ～ 25 de novembro, 9:00.\n2. Cada oferenda consumirá 1000 \"Lágrimas do Sacerdote\"/\"Sangue do adorador\"/\"Medula do Sacrificador\", concedendo aleatoriamente cinco recompensas de itens do altar.\n3. As recompensas de itens de cada altar são categorizadas em \"Item Especial\" e \"Item comum\". Ao redefinir, você pode restaurar a quantidade restante das recompensas de itens designados ao limite máximo, com as seguintes regras específicas:\n(1) Nas 2 primeiras redefinições: quando \"Item Especial\" não tiver quantidade restante, os Guardiões do segredo podem optar por redefinir, o que restaurará as quantidades restantes de \"Item Especial\" e \"Item comum\" ao limite máximo; também podem optar por continuar oferecendo itens. Quando \"Item comum\" também não tiver quantidade restante, uma redefinição será necessária para continuar oferecendo itens.\n(2) A partir da 3ª redefinição: uma redefinição só poderá ser realizada quando \"Item comum\" não tiver quantidade restante, o que restaurará a quantidade restante de \"Item comum\" ao limite máximo, e \"Item Especial\" não será mais redefinido.\n\n<Title: Visão de Sonhos Estranhos>\n1. Durante o evento, \"Visão de Sonhos Estranhos: Profanação\" estará disponível gratuitamente.\n2. Após o término do evento, o progresso de investigação de \"Visão de Sonhos Estranhos: Profanação\" será mantido. Se \"Visão de Sonhos Estranhos: Profanação\" não tiver sido desbloqueado durante o evento, ainda poderá ser desbloqueado após o evento consumindo \"Ponto de partida real\" *7.\n3. Independentemente de ser durante o evento ou não, concluir \"Visão de Sonhos Estranhos: Profanação\" concederá \"Ordem de chave: Festa do Mar\".\n\n<Title:Compensação da Atividade Despertar Reedição>\n1. Os Guardiões do segredo que já tiverem desbloqueado anteriormente \"Visão de Sonhos Estranhos: Profanação\" receberão uma compensação de \"Lágrimas do Sacerdote\" *700 ao desbloquear novamente durante esta reedição do evento.\n2. Para os Guardiões do segredo que já tiverem obtido anteriormente o avatar por tempo limitado \"Por nome da Chave de Prata: Miryam\", ao obtê-lo novamente, ele será convertido automaticamente em \"Lágrimas do Sacerdote\" *2000.\n3. Para os Guardiões do segredo que já tiverem obtido anteriormente o material de ativação de ressonância \"Coração Devoto\", cada \"Coração Devoto\" adicional será convertido automaticamente em \"Cupom de ouro rosa\" *5000.\n"
  },
  Activity_56428_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_56429_ActivityName = {
    Text = "A meio passo"
  },
  Activity_56429_ActivityPlot = {
    Text = "Ela sempre está à frente do mundo.\nUm passo, dois passos—suas pegadas iluminam o caminho para todos.\nMas os tolos esquecem facilmente demais:\nA distância entre a genialidade e a loucura\né de apenas meio passo."
  },
  Activity_56429_ActivityStageEndContent = {
    Text = "O evento foi Concluído. Atualmente, apenas \"Ensino do Mestre\" está disponível."
  },
  Activity_56429_ActivityTips = {
    Text = "<Title:Descrição do evento>\nDurante o evento, o Guardião poderá coletar a moeda do evento \"Peças de Doll\" por meio das jogabilidades temporárias \"Porta do Nada\" e \"Recompensas de Conquista\". As \"Peças de Doll\" podem ser trocadas por recompensas em \"Ensino do Mestre\", incluindo a Roda do destino SR exclusiva do evento \"Cajado do Pastor\", Núcleo de Lumen, Núcleo Imaculado, Fragmentos de Pedra Sábia, Cristal de Mimese e outros.\n\n<Title:Porta do Nada>\n1. \"Porta do Nada\" contém 9 estágios de materiais nos quais não é necessário explorar, apenas lutar, e 1 estágio é aberto diariamente.\n2. Cada desafio consome 120 pontos de encefalina, e ao ter sucesso no desafio, você receberá materiais de desenvolvimento e moedas do evento.\n3. Após concluir um estágio, será desbloqueada a função \"Recriação\" desse estágio. Observe que, ao usar a função \"Recriação\", não será possível obter taxa de sincronização.\n4. Você pode usar o apoio da Alumni para facilitar a conclusão.\n\n<Title:Bônus de Peças de Doll>\n1. Quando o Guardião possuir Corpos Despertos ou Rodas do destino específicos (não é necessário colocá-los em combate), poderá obter bônus adicionais na quantidade de \"Peças de Doll\" nas recompensas das missões dos estágios de \"Porta do Nada\" (incluindo recriação). Os detalhes do bônus são os seguintes:\nCorpo Desperto \"Doll: Inferno\": Despertar Espiritual 0/1/2/3 ou mais, bônus de 20%/30%/40%/50%\nRoda do destino SSR \"Modelo Anatômico do Esquecimento\": Sobreposição 0/1/2/3 ou mais, bônus de 20%/30%/40%/50%\nRoda do destino SR \"Cajado do Pastor\": Sobreposição 0/1/2/3 ou mais, bônus de 20%/30%/40%/50%\n2. Os bônus de \"Peças de Doll\" de diferentes Corpos Despertos ou Rodas do destino são acumulativos.\n3. Especialmente, as recompensas da primeira conclusão no modo de dificuldade Loucura não são afetadas pelos bônus acima.\n\n<Title:Ensino do Mestre>\n1. Cada \"Troca de Peças\" consumirá 750 \"Peças de Doll\", aleatoriamente concedendo cinco recompensas de itens em \"Ensino do Mestre\".\n2. As recompensas de itens em \"Ensino do Mestre\" são divididas em dois tipos: \"Item Especial\" e \"Item comum\". Ao redefinir, é possível redefinir a quantidade restante de recompensas de \"Item Especial\" ao limite máximo. As regras específicas são as seguintes:\n(1) Primeiras 5 redefinições: quando não houver mais quantidade restante de \"Item Especial\", o Guardião poderá escolher redefinir, após o que a quantidade restante de \"Item Especial\" e \"Item comum\" será redefinida ao limite máximo; também poderá optar por continuar trocando, e quando não houver mais quantidade restante de \"Item comum\", será necessário redefinir para continuar trocando.\n(2) A partir da 6ª redefinição: somente será possível redefinir quando não houver mais quantidade restante de \"Item comum\", e a redefinição redefinirá a quantidade restante de \"Item comum\" ao limite máximo, enquanto os \"Item Especial\" não serão mais redefinidos.\n\n<Title:Tempo do evento>\n1. 17 de fevereiro 9:00 - 3 de março 9:00 (GMT+8), todas as atividades mencionadas na descrição estarão disponíveis.\n2. 3 de março 9:00 - 10 de março 9:00 (GMT+8), apenas \"Ensino do Mestre\" e \"Recompensas de Conquista\" permanecerão, enquanto outras atividades estarão encerradas.\n3. Após 10 de março 9:00 (GMT+8), as \"Peças de Doll\" não trocadas serão recolhidas na proporção de 40 \"Cupom de ouro rosa\" por cada unidade. Por favor, fique atento para verificar seu e-mail."
  },
  Activity_56429_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_56430_ActivityName = {
    Text = "Sinfonia Imaterial"
  },
  Activity_56430_ActivityPlot = {
    Text = "A sinfonia é uma arte de tecer, onde as trajetórias dos instrumentos se entrelaçam.\nEm sua teia, cada nota tem seu papel.\nOuça, uma sinfonia magnífica está prestes a começar"
  },
  Activity_56430_ActivityStageEndContent = {
    Text = "Evento encerrado, apenas disponível para \"Palácio do Sono\""
  },
  Activity_56430_ActivityTips = {
    Text = "<Title:Introdução do Evento>\n1. Durante o evento, os Guardiões do Segredo podem coletar a moeda do evento \"Canto heroico\" através das mecânicas limitadas \"Som tonante\" e \"Recompensa de conquista\". \"Canto heroico\" pode ser trocado por recompensas valiosas no \"Palácio do Sono\", incluindo a roda SR limitada do evento \"Apresentação que Nunca Para\", \"Núcleo Imaculado\", \"Núcleo de Lumen\", \"Fragmentos de Pedra Sábia\", \"Cristal de Mimese\", entre outros.\n2. Durante o evento, completar as missões da \"Recompensa de conquista\" pode resultar em um avatar limitado do evento \"Por nome da Chave de Prata: Hameln\", a roda SR limitada do evento \"Apresentação que Nunca Para\", núcleos de prata e uma grande quantidade da moeda do evento \"Canto heroico\".\n\n<Title:Tempo do Evento>\n1. De 9 de setembro às 9:00 até 23 de setembro às 9:00 (GMT+8), todos os conteúdos do evento estarão disponíveis para participação.\n2. De 23 de setembro às 9:00 até 30 de setembro às 9:00 (GMT+8), apenas o \"Palácio do Sono\" e \"Recompensa de conquista\" estarão disponíveis, todos os outros conteúdos terão terminado e não poderão ser participados.\n\n<Title: Som Tonante>\n1. \"Som tonante\" contém 9 fases, que são liberadas automaticamente uma por dia.\n2. Cada desafio consumirá \"Lingfétide\" × 120. Ao desafiar diferentes fases, além de obter diferentes materiais, também receberá a moeda do evento \"Canto heroico\".\n3. As fases deste evento são de combate direto, e podem ser reproduzidas após a conclusão! Cada \"Reprodução\" consome \"Lingfétide\" × 120.\n4. Atenção: ao usar a função \"Reprodução\", a taxa de sincronização não será obtida.\n\n<Title: Bônus do Canto>\n1. Os Guardiões do Segredo que possuírem corpos despertos ou rodas específicas (não é necessário que estejam em campo) podem obter um bônus extra na recompensa da moeda \"Canto heroico\" nas missões da fase \"Som tonante\" (incluindo reprodução), os bônus específicos são os seguintes:\n· Corpo Desperto \"Hameln\": Despertar 0/1/2/3 ou mais, bônus de 20%/30%/40%/50%\n· Roda SSR \"Réquiem Eterno\": Posição sobreposta 0/1/2/3 ou mais, bônus de 20%/30%/40%/50%\n· Roda SR \"Apresentação que Nunca Para\": Posição sobreposta 0/1/2/3 ou mais, bônus de 20%/30%/40%/50%\n2. Os \"Bônus do Canto\" de diferentes corpos despertos ou rodas são acumulativos.\n3. Especialmente, a recompensa do primeiro desafio na dificuldade de loucura não será afetada pelo \"Bônus do Canto\".\n\n<Title: Palácio do Sono>\n1. O \"Palácio do Sono\" estará aberto apenas de 9 de setembro às 9:00 até 30 de setembro às 9:00 (GMT+8).\n2. Após 30 de setembro às 9:00 (GMT+8), os \"Cantos heroicos\" restantes não trocados serão recuperados na proporção de 40 \"Cupons de ouro rosa\" por cada unidade, por favor, os Guardiões do Segredo devem verificar seus e-mails."
  },
  Activity_56430_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_56431_ActivityName = {
    Text = "Alinhamento das Estrelas"
  },
  Activity_56431_ActivityPlot = {
    Text = "O Momento da Posição Normal se aproxima, o Movimento fetal em seu interior pulsa como um tambor.\nOs pesadelos de escuridão que a atormentaram por anos culminam em um final que leva incontáveis Crentes às lágrimas.\nDe Sua@1 escuridão @2, o grande @3 chega ao mundo."
  },
  Activity_56431_ActivityStageEndContent = {
    Text = "O evento foi Concluído. Atualmente, apenas \"Eclosão do embrião sagrado\" está disponível."
  },
  Activity_56431_ActivityTips = {
    Text = "<Title:Introdução ao Evento>\n1. Durante o evento, os Guardiões do Segredo podem coletar três tipos de \"embriões\" através das jogabilidades limitadas \"Útero Escuro\" e \"Recompensas de Conquista\". Os \"embriões\" podem ser trocados por recompensas de itens em \"Eclosão do Feto Sagrado\", incluindo a roda do destino SR exclusiva do evento \"Dormir Sob a Geleira\", \"Núcleo Imaculado\", \"Núcleo de Lumen\", \"Fragmentos de Pedra Sábia\", \"Cristal de Mimese\" e outros. \n2. Durante o evento, completar as missões de \"Recompensas de Conquista\" pode recompensar com o avatar exclusivo do evento \"Por nome da Chave de Prata: Goliath\", a roda do destino SR exclusiva do evento \"Dormir Sob a Geleira\" e uma grande quantidade de \"embriões\".\n\n<Title:Tempo do Evento>\n1. De 29 de julho às 9:00 até 12 de agosto às 9:00 (GMT+8), todo o conteúdo do evento estará disponível para participação. \n2. De 12 de agosto às 9:00 até 19 de agosto às 9:00 (GMT+8), apenas \"Eclosão do Feto Sagrado\" e \"Recompensas de Conquista\" estarão disponíveis, os demais conteúdos já terão terminado e não poderão ser participados. \n\n<Title: Útero Escuro>\n1. O \"Útero Escuro\" contém 7 fases, sendo que uma nova fase será automaticamente aberta a cada dia. \n2. Cada desafio consumirá \"Lingfétide\" × 120. Ao completar um desafio com sucesso, o jogador receberá moeda do evento \"Embrião Ignorante\", \"Embrião sem desejo\" e \"Embrião Insaciável\".\n3. Após completar uma fase, a função de \"Reproduzir\" dessa fase será desbloqueada. Atenção: ao usar a função \"Reproduzir\", não será possível obter a Taxa de Sincronização. \n4. É possível usar a ajuda da associação de ex-alunos para facilitar a conclusão das fases. \n5. Após completar qualquer dificuldade da fase, a dificuldade de loucura dessa fase será desbloqueada. Completar a primeira passagem da dificuldade de loucura pode render recompensas valiosas em moeda do evento. \n6. Atenção: os desafios da dificuldade de loucura não consomem Lingfétide, não podem ser reproduzidos, e após a primeira passagem, desafios repetidos não renderão mais recompensas em moeda do evento. \n\n<Title: Bônus de Embrião>\n1. Os Guardiões do Segredo que possuírem corpos despertos ou rodas do destino específicos (não é necessário que estejam em batalha) podem fazer com que as recompensas das missões da fase \"Útero Escuro\", \"Embrião Ignorante\", \"Embrião sem desejo\" e \"Embrião Insaciável\" recebam um bônus extra de queda (incluindo a reprodução). Os bônus específicos são os seguintes: \n· Corpo Desperto \"Murphy\": Despertar 0/1/2/3 ou mais, bônus de 20%/30%/40%/50% \n· Roda do destino SSR \"Nascimento Encoberto\": Posição sobreposta 0/1/2/3 ou mais, bônus de 20%/30%/40%/50% \n· Roda do destino SR \"Dormir Sob a Geleira\": Posição sobreposta 0/1/2/3 ou mais, bônus de 20%/30%/40%/50% \n2. Os \"Bônus de Embrião\" de diferentes corpos despertos ou rodas do destino serão calculados de forma acumulativa. \n3. Notavelmente, as recompensas do primeiro desafio da dificuldade de loucura não serão afetadas pelos \"Bônus de Embrião\".\n\n<Title: Eclosão do Feto Sagrado>\n1. \"Eclosão do Feto Sagrado\" estará disponível apenas de 29 de julho às 9:00 até 19 de agosto às 9:00 (GMT+8). \n2. Após 19 de agosto às 9:00 (GMT+8), os \"embriões\" restantes não trocados serão recuperados a uma taxa de 40 \"Cupom de ouro rosa\" por cada embrião. Os Guardiões do Segredo devem prestar atenção ao verificar seus e-mails."
  },
  Activity_56431_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_56432_ActivityName = {
    Text = "Quando a montanha nevada derreter"
  },
  Activity_56432_ActivityPlot = {
    Text = "As neves de Elworth nunca derretem, assim como seu ódio.\nQuando as mãos do futuro e do passado se entrelaçam, o guerreiro levantará a espada, lançando um ataque de vingança contra o destino.\nQuando ela enfrenta as ondas negras, você é sua bandeira"
  },
  Activity_56432_ActivityStageEndContent = {
    Text = "Evento encerrado, apenas disponível para \"Boca da Montanha\""
  },
  Activity_56432_ActivityTips = {
    Text = "<Title:Introdução ao Evento>\n1. Durante o evento, os guardiões podem coletar três tipos de \"botões\" através das atividades limitadas \"Ambição da Besta\" e \"Recompensa de Conquista\". Os \"botões\" podem ser trocados na \"Boca Gigante da Montanha\" para obter recompensas de itens, incluindo a roda de destino SR limitada ao evento \"Até a fusão da montanha de neve\", \"Núcleo Imaculado\", \"Núcleo de Lumen\", \"Fragmentos de Pedra Sábia\", \"Cristal de Mimese\", entre outros. \n2. Durante o evento, \"Registro da força-tarefa: O Retornado de Elworth\" estará disponível gratuitamente. \n\n<Title:Tempo do Evento>\n1. 7 de Outubro, 9:00 - 21 de Outubro, 9:00 (GMT+8), todos os conteúdos do evento estarão disponíveis. \n2. 21 de Outubro, 9:00 - 28 de Outubro, 9:00 (GMT+8), apenas \"Boca Gigante da Montanha\" e \"Recompensa de Conquista\" estarão disponíveis, outros conteúdos estarão encerrados e não poderão ser participados. \n\n<Title: Ambição da Besta>\n1. \"Ambição da Besta\" contém 5 fases, uma nova fase será aberta automaticamente a cada 2 dias. \n2. Cada desafio consumirá \"Lingfétide\" × 120, e o sucesso no desafio concederá a moeda do evento \"Brotinho congelado\", \"Brotinho de prata com geada\" e \"Botão de sol\". \n3. Após concluir a fase, a função de \"Reproduzir\" da fase será desbloqueada. Atenção: ao usar a função \"Reproduzir\", não será possível obter a taxa de sincronização. \n4. Pode-se usar a ajuda da associação de ex-alunos e \"Ressonância: Devorar Montanhas\" para facilitar a conclusão da fase. \n5. No segundo dia após a fase ser desbloqueada, a dificuldade de loucura para essa fase será desbloqueada. Completar a primeira conclusão na dificuldade de loucura dará recompensas de moeda do evento generosas. \n6. Atenção: os desafios na dificuldade de loucura não consomem Lingfétide, não podem ser reproduzidos, e após a primeira conclusão, repetir o desafio não concederá mais recompensas de moeda do evento. \n\n<Title: Bônus de Botão>\n1. Guardiões que possuem um corpo desperto ou roda de destino específica (não requerendo estar em campo) podem fazer com que as recompensas das missões das fases de \"Ambição da Besta\" dos \"Brotinhos congelados\", \"Brotinhos de prata com geada\" e \"Botão de sol\" recebam um bônus extra de queda (incluindo reprodução), os bônus específicos são os seguintes: \n· Corpo Desperto \"Cadeia de Sangue\": Despertar 0/1/2/3 ou mais, bônus de 20%/30%/40%/50% \n· Roda de destino SSR \"Afogando-se em Carmesim\": Posição sobreposta 0/1/2/3 ou mais, bônus de 20%/30%/40%/50% \n· Roda de destino SR \"Até a fusão da montanha de neve\": Posição sobreposta 0/1/2/3 ou mais, bônus de 20%/30%/40%/50% \n2. Diferentes corpos despertos ou rodas de destino terão seus \"bônus de botão\" calculados de forma acumulativa. \n3. Especialmente, a recompensa do primeiro desafio na dificuldade de loucura não será afetada pelo \"bônus de botão\". \n\n<Title:Ressonância: Devorar Montanhas>\n1. Os guardiões podem obter \"Coração Devorador\" ao completar conquistas do evento. \n2. Consumindo \"Coração Devorador\", ativar \"Ressonância: Devorar Montanhas\" permitirá que os guardiões se tornem mais fortes nas atividades \"Ambição da Besta\", tornando os desafios mais fáceis. \n\n<Title: Boca Gigante da Montanha>\n1. \"Boca Gigante da Montanha\" tem três lojas de troca, os horários de abertura são os seguintes: \n· \"Ambição Devoradora\": 7 de Outubro, 9:00. \n· \"Espírito de Vingança\": 9 de Outubro, 9:00. \n· \"Esperança de Ressurreição\": 11 de Outubro, 9:00. \n2. Cada troca consumirá 1000 \"Brotinho congelado\"/\"Brotinho de prata com geada\"/\"Botão de sol\", ganhando aleatoriamente cinco itens de recompensa da loja de troca. \n3. As recompensas de itens de cada loja de troca são divididas em \"itens especiais\" e \"itens comuns\", ao redefinir, pode-se restaurar a quantidade restante de itens especiais ao limite, as regras específicas são: \n(1) Primeiras 2 redefinições: Quando \"itens especiais\" não tiverem mais quantidade restante, os guardiões podem optar por redefinir, após a redefinição, a quantidade restante de \"itens especiais\" e \"itens comuns\" será restaurada ao limite; também pode-se optar por continuar trocando, quando \"itens comuns\" também não tiverem mais quantidade restante, será necessário redefinir para continuar trocando. \n(2) A partir da 3ª redefinição: Quando \"itens comuns\" não tiverem mais quantidade restante, poderá ser feita a redefinição, a redefinição restaurará a quantidade restante de \"itens comuns\" ao limite, \"itens especiais\" não serão mais redefinidos. \n4. Após 28 de Outubro, 9:00 (GMT+8), os \"botões\" não trocados restantes serão recuperados na proporção de 40 \"Cupom de ouro rosa\" por cada um, os guardiões devem ficar atentos para checar o e-mail. \n\n<Title: Registro da força-tarefa>\n1. Durante o evento, \"Registro da força-tarefa: O Retornado de Elworth\" estará disponível gratuitamente. A cada 2 dias, novos eventos serão lançados, ao concluir \"Registro da força-tarefa: O Retornado de Elworth\", os guardiões poderão receber Núcleo de prata, a roda de destino SR limitada ao evento \"Até a fusão da montanha de neve\" como recompensas, as recompensas de conquista estarão disponíveis apenas durante o evento, e após o término do evento, não poderão ser completadas ou reivindicadas. \n2. Após o término do evento, o progresso de investigação de \"Registro da força-tarefa: O Retornado de Elworth\" será mantido, se o \"Registro da força-tarefa: O Retornado de Elworth\" não for desbloqueado durante o evento, ainda será possível consumir \"Ponto de partida real\" × 7 para desbloqueá-lo após o término do evento. \n3. Independentemente de estar durante o evento ou não, ao concluir \"Registro da força-tarefa: O Retornado de Elworth\", os guardiões poderão obter \"Ordem de chave: A Resolução das Montanhas\"."
  },
  Activity_56432_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_56433_ActivityName = {
    Text = "Manual do Detetive"
  },
  Activity_56433_ActivityPlot = {
    Text = "Um manual comum.\nRegistra as experiências de um detetive ao longo dos anos.\nEsperamos que inspire jovens aspirantes a detetive"
  },
  Activity_56433_ActivityStageEndContent = {
    Text = "O evento terminou, atualmente só é possível participar do\"Clube da boa sorte\""
  },
  Activity_56433_ActivityTips = {
    Text = "<Title:Introdução do Evento>\n1. Durante o evento, os Guardiões do Segredo podem coletar a moeda do evento \"Ficha decisiva\" através das jogabilidades limitadas \"Lenda da noite lunar\" e \"Recompensa de conquista\". As \"Fichas decisivas\" podem ser trocadas por recompensas generosas no \"Clube da Sorte\", incluindo a roda do destino SR exclusiva do evento \"Roulette do Destino\", \"Núcleo Imaculado\", \"Núcleo de Lumen\", \"Fragmentos de Pedra Sábia\", \"Cristal de Mimese\", entre outros.\n2. Durante o evento, completar as missões da \"Recompensa de conquista\" pode resultar em um avatar exclusivo do evento \"Por nome da Chave de Prata: Leik\", a roda do destino SR \"Roulette do Destino\", núcleos de prata e uma grande quantidade de moeda do evento \"Ficha decisiva\".\n3. Durante o evento, \"Registro da força-tarefa: Boa caça!\" estará aberto gratuitamente.\n\n<Title:Tempo do Evento>\n1. De 12 de agosto às 9:00 até 26 de agosto às 9:00 (GMT+8), todo o conteúdo do evento estará disponível para participação.\n2. De 26 de agosto às 9:00 até 2 de setembro às 9:00 (GMT+8), apenas o \"Clube da Sorte\" e a \"Recompensa de conquista\" estarão disponíveis, todo o restante estará encerrado e não poderá ser participado.\n\n<Title:Lenda da Noite Lunar>\n1. A \"Lenda da noite lunar\" contém 9 fases, uma nova fase será aberta automaticamente a cada dia.\n2. Cada desafio consumirá \"Lingfétide\" × 120. Ao desafiar diferentes fases, além de obter diferentes materiais, também receberá a moeda do evento \"Ficha decisiva\".\n3. As fases do evento consistem em combate direto, e podem ser reproduzidas após a conclusão! Cada \"Reprodução\" consumirá \"Lingfétide\" × 120.\n4. Atenção: ao usar a função \"Reproduzir\", não será possível obter a Taxa de Sincronização.\n\n<Title:Aumento de Fichas>\n1. Os Guardiões do Segredo que possuírem corpos despertos ou rodas do destino específicas (não é necessário que estejam em batalha) poderão obter um aumento extra nas \"Fichas decisivas\" das recompensas das fases da \"Lenda da noite lunar\" (incluindo reproduções), com os seguintes aumentos: \n· Corpo Desperto \"Leik\": Despertar 0/1/2/3 ou superior, aumento de 20%/30%/40%/50%\n· Roda do destino SSR \"Hora da Fortuna\": Posição sobreposta 0/1/2/3 ou superior, aumento de 20%/30%/40%/50%\n· Roda do destino SR \"Roulette do Destino\": Posição sobreposta 0/1/2/3 ou superior, aumento de 20%/30%/40%/50%\n2. O \"aumento de fichas\" de diferentes corpos despertos ou rodas do destino será contabilizado de forma acumulativa.\n3. Especialmente, as recompensas do desafio de primeira passagem na dificuldade de loucura não serão afetadas pelo \"aumento de fichas\".\n\n<Title:Clube da Sorte>\n1. O \"Clube da Sorte\" estará aberto apenas de 12 de agosto às 9:00 até 2 de setembro às 9:00 (GMT+8).\n2. Após 2 de setembro às 9:00 (GMT+8), as \"Fichas decisivas\" não trocadas serão recuperadas a uma taxa de 40 \"Cupom de ouro rosa\" por ficha. Os Guardiões do Segredo devem verificar seus e-mails.\n\n<Title:Registro da Força-Tarefa>\n1. Em \"Registro da força-tarefa: Boa caça!\", os Guardiões do Segredo usarão uma formação especial que inclui o personagem predefinido \"Leik\" para desafios.\n2. Completar \"Registro da força-tarefa: Boa caça!\" concederá uma nova Ordem de chave \"Ordem de chave: Um tiro\"."
  },
  Activity_56433_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_56434_ActivityName = {
    Text = "Porta dos Mil Fenômenos"
  },
  Activity_56434_ActivityPlot = {
    Text = "Ninguém sabe há quanto tempo ela monta guarda silenciosa na Porta da Extrema Pobreza.\nEla nunca pretendeu se manifestar em qualquer mundo tangível, nem ser arrastada por qualquer corrente espaço-temporal.\nLá, na Porta, ela permaneceu imperturbável—\nAté o momento em que seus olhos encontraram os seus."
  },
  Activity_56434_ActivityStageEndContent = {
    Text = "O evento foi Concluído. Atualmente, apenas \"Resonância\" está disponível."
  },
  Activity_56434_ActivityTips = {
    Text = "<Title:Atividade Introdução>\n1. Durante o evento, o guardião pode coletar a moeda de evento \"Ponteiro final\" através da jogabilidade limitada\"Teste final\"e\"Recompensas por Conquistas\". O \"Ponteiro final\" pode ser trocado por recompensas generosas em\"Eco\", incluindo a Roda do destino SR exclusiva do evento\"Porta da Verdade\", Núcleo Imaculado, Núcleo de Lumen, Fragmentos de Pedra Sábia e Cristal de Mimese.\n2. Durante o evento, completar as missões de\"Recompensas por Conquistas\"você poderá obter o avatar exclusivo do evento\"Em Nome da Chave de Prata: \"Tavi\"\", a Roda do destino SR exclusiva do evento\"Porta da Verdade\", Prata e uma grande quantidade da moeda de evento \"Ponteiro final\".\n\n<Title:Tempo do Evento>\n1. 18 de novembro 9:00 - 2 de dezembro 9:00 (GMT+8), todos os conteúdos do evento estarão disponíveis.\n2. 2 de dezembro 9:00 - 9 de dezembro 9:00 (GMT+8), apenas\"Eco\"e\"Recompensas por Conquistas\"permanecerão, os demais conteúdos terão terminado e não estarão mais disponíveis.\n\n<Title:Teste final>\n1.\"Teste final\"contém 9 estágios, 1 será aberto automaticamente por dia.\n2. Cada desafio consumirá 120 pontos de neuropéptideo, desafiar diferentes estágios além de obter diferentes recompensas de materiais, também dará a moeda de evento \"Ponteiro final\".\n3. Os estágios desta atividade são estágios de materiais de batalha direta, após completar você poderá recriar! Cada\"recriação\"consome 120 pontos de neuropéptideo.\n4. Por favor, note: ao usar a função\"Recriação\", não será possível obter taxa de sincronização.\n\n<Title:Bônus do Ponteiro final>\n1. Quando o guardião possuir Corpos Despertos ou Rodas do destino específicos (não é necessário estar em combate), poderá obter bônus adicionais na quantidade de \"Ponteiro final\" recebida nas recompensas das missões do estágio\"Teste final\"(incluindo recriação), os bônus específicos são os seguintes:\n· Corpo Desperto\"\"Tavi\"\": Despertar Espiritual 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\n· Roda do destino SSR\"Roda Invisível\": Nível de empilhamento 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\n· Roda do destino SR\"Porta da Verdade\": Nível de empilhamento 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\n2. Os bônus de \"Ponteiro final\" de diferentes Corpos Despertos ou Rodas do destino serão acumulados.\n3. Especialmente, as recompensas da primeira conclusão no modo Loucura não são afetadas pelo bônus do \"Ponteiro final\".\n\n<Title:Eco>\n1.\"Eco\"estará disponível apenas entre 18 de novembro 9:00 - 9 de dezembro 9:00 (GMT+8).\n2. Após 9 de dezembro 9:00 (GMT+8), os \"Ponteiros finais\" restantes que não foram trocados serão recuperados na proporção de \"Cupom de ouro rosa *40\" por cada unidade, por favor, verifique seu e-mail."
  },
  Activity_56434_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_56435_ActivityName = {
    Text = "Cura múltipla: Réplica"
  },
  Activity_56435_ActivityPlot = {
    Text = "Histeria. Chame de mania, chame de destruição da mente; nesta era, o diagnóstico é uma sentença de morte. Felizmente, os cientistas e investigadores da Misaq são possuídos por uma loucura própria: estão determinados a conquistar esse terror."
  },
  Activity_56435_ActivityStageEndContent = {
    Text = "O evento foi encerrado. Atualmente, apenas \"Análise de personalidade\" está disponível."
  },
  Activity_56435_ActivityTips = {
    Text = "<Title:Introdução ao Evento>\n1, Durante o evento, os guardiões podem coletar a moeda do evento \"Puzzle de Memória\" através dos modos limitados \"Codificação de Memória\", \"Armazenamento na Periferia\" e \"Recompensas de Conquista\". \"Puzzle de Memória\" pode ser usado para comprar itens na \"Análise de Personalidade\", incluindo a roda do destino SR exclusiva do evento \"Determinação do Bacalhau Prateado\", Núcleo de Lumen, Núcleo Imaculado, entre outros.\n2, Durante o evento, \"Registro da Força-Tarefa: Fissão Tranquila\" será desbloqueado gratuitamente por tempo limitado e completar as conquistas do evento também permitirá ganhar o avatar exclusivo do evento \"Por nome da Chave de Prata: '24' \"!\n\n<Title:Tempo do Evento>\n1, 21 de outubro às 9:00 - 4 de novembro às 9:00 (GMT+8), todos os modos do evento estarão disponíveis para participação.\n2, 4 de novembro às 9:00 - 11 de novembro às 9:00 (GMT+8), apenas \"Análise de Personalidade\" e Recompensas de Conquista estarão disponíveis.\n\n<Title:Codificação de Memória>\n1, \"Codificação de Memória\" contém 5 fases, uma nova fase será desbloqueada automaticamente a cada 2 dias.\n2, Cada desafio consumirá \"Lingfétide\" × 120, e o sucesso no desafio resultará em moeda do evento.\n3, Após concluir a fase, a função \"Reproduzir\" dessa fase será desbloqueada. Observe: ao usar a função \"Reproduzir\", não será possível obter a Taxa de Sincronização.\n4, Você pode usar ajudas da associação de ex-alunos e \"Ressonância: Síndrome de Separação\" para facilitar a sua passagem pelas fases.\n\n<Title:Aumento Racional>\n1, Guardiões que possuem um Corpo Desperto ou roda do destino específica (não precisam estar em campo) podem fazer com que a recompensa de \"Puzzle de Memória\" nas tarefas de \"Codificação de Memória\" receba um aumento adicional de queda, com os seguintes bônus:\n· Corpo Desperto \"24\": Despertar 0/1/2/3 e acima, bônus de 20%/30%/40%/50%.\n· Roda do destino SSR \"Restituição do Corpo Deformado\": Sobreposição 0/1/2/3 e acima, bônus de 20%/30%/40%/50%.\n· Roda do destino SR \"Determinação do Bacalhau Prateado\": Sobreposição 0/1/2/3 e acima, bônus de 20%/30%/40%/50%.\n2, Os \"Aumentos Racionais\" de diferentes Corpos Despertos ou rodas do destino são calculados de forma acumulativa.\n3, Notavelmente, a recompensa do desafio de primeira conclusão na dificuldade de loucura não será afetada pelos \"Aumentos Racionais\".\n\n<Title:Ressonância: Síndrome de Separação>\n1, Guardiões podem obter \"Coração Dividido\" completando conquistas do evento.\n2, Consumindo \"Coração Dividido\", a \"Ressonância: Síndrome de Separação\" pode ser ativada, fornecendo os seguintes bônus:\n(1) Aumenta a força dos guardiões nos modos do evento \"Codificação de Memória\" e \"Registro da Força-Tarefa: Fissão Tranquila\", tornando os desafios mais fáceis.\n(2) Aumenta as recompensas obtidas após completar o desafio de \"Codificação de Memória\".\n(3) Ativa o modo do evento \"Armazenamento na Periferia\".\n\n<Title: Armazenamento na Periferia>\n1, Após ativar a ressonância \"Diagnóstico: Esquizofrenia\", você receberá automaticamente 60 \"Puzzle de Memória α\" a cada hora, com um máximo de armazenamento de 25 horas.\n2, Após ativar a ressonância \"Conhecimento Harmonizado\", você receberá automaticamente 30 \"Puzzle de Memória β\" a cada hora, com um máximo de armazenamento de 25 horas.\n\n<Title:Registro da Força-Tarefa>\n1, Durante o evento, \"Registro da Força-Tarefa: Fissão Tranquila\" pode ser desbloqueado gratuitamente.\n2, Após o término do evento, o progresso da investigação de \"Registro da Força-Tarefa: Fissão Tranquila\" será mantido, e completar eventos de investigação não concluídos durante o evento permitirá ganhar recompensas de investigação consistentes com as do período do evento. Se \"Registro da Força-Tarefa: Fissão Tranquila\" não foi desbloqueado durante o evento, ainda será possível desbloqueá-lo consumindo \"Ponto de partida real\" × 7 após o término do evento.\n3, Independentemente de estar ou não durante o evento, após concluir \"Registro da Força-Tarefa: Fissão Tranquila\", você receberá \"Ordem de chave: Tudo dela\".\n\n<Title:Compensação de Réplica>\n1, Guardiões que já desbloquearam \"Registro da Força-Tarefa: Fissão Tranquila\" anteriormente receberão uma compensação de \"Puzzle de Memória α\" × 700 ao desbloqueá-lo novamente durante este evento de réplica.\n2, Guardiões que já obtiveram o avatar exclusivo do evento \"Por nome da Chave de Prata: '24'\" receberão automaticamente \"Puzzle de Memória α\" × 2000 ao obtê-lo novamente.\n3, Guardiões que já obtiveram o material de ativação de ressonância \"Coração Dividido\" receberão automaticamente \"Cupom de Ouro Rosa\" × 5000 ao obter um \"Coração Dividido\" adicional"
  },
  Activity_56435_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_56436_ActivityName = {
    Text = "Festa em chamas: Reedição"
  },
  Activity_56436_ActivityPlot = {
    Text = "Isalrauh, a cidade no lago, supostamente é a terra natal de wanda.\nDesta vez você passará pela porta do sonho e chegará àquela antiga torre repleta de línguas de sino"
  },
  Activity_56436_ActivityStageEndContent = {
    Text = "O evento terminou, atualmente só é possível participar do\"Baú do tesouro de wanda\""
  },
  Activity_56436_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\n1. Durante o evento, os Guardiões do segredo podem coletar as moedas do evento \"Canela Primitiva\", \"Amónito de folhas arredondadas\" e \"Ruínas Espirais\" através da jogabilidade por tempo limitado \"Festa em chamas\" e \"Recompensas de Conquistas\". Essas moedas podem ser usadas n\"A Caixa de Tesouros Exóticos de Wanda\" para comprar itens, incluindo a Roda do destino SR exclusiva do evento \"O olhar de Isarau\", Núcleo de Lumen, Núcleo Imaculado, etc.\n2. Durante o evento, \"Navegação na consciência: Festa em chamas\" terá acesso gratuito por tempo limitado, e concluir as conquistas do evento concede o avatar exclusivo do evento \"Por nome da Chave de Prata: Wanda\"!\n\n<Title:Horário do Evento>\n1. Das 9h de 23 de setembro às 9h de 7 de outubro (GMT+8), toda a jogabilidade do evento estará disponível.\n2. Das 9h de 7 de outubro às 9h de 14 de outubro (GMT+8), apenas \"A Caixa de Tesouros Exóticos de Wanda\" e as recompensas de conquistas estarão acessíveis.\n\n<Title:Cidade no lago>\n1. Existem 7 fases em \"Cidade no lago\", desbloqueando uma automaticamente a cada dia.\n2. Cada desafio consome 120 de Lingfétide, e desafios bem-sucedidos concedem moedas do evento.\n3. Após concluir uma fase, a função \"Reproduzir\" dessa fase é desbloqueada. Observação: usar \"Reproduzir\" não concederá Taxa de Sincronização.\n4. Você pode usar o suporte de Ex-Alunos e a \"Ressonância: Ordem secreta\" para ajudar a concluir as fases com mais facilidade.\n\n<Title:Bônus Precioso>\n1. Possuir Corpos Despertos ou Rodas do destino específicos (não é necessário usá-los em batalha) concede drops adicionais de moedas do evento nas fases de \"Cidade no lago\", com os seguintes bônus específicos:\nCorpo Desperto \"Wanda\": níveis de Despertar Espiritual 0/1/2/3+, bônus de 20%/30%/40%/50%.\nRoda do destino SSR \"Decreto da Rainha\": níveis de Posição sobreposta 0/1/2/3+, bônus de 20%/30%/40%/50%.\nRoda do destino SR \"O olhar de Isarau\": níveis de Posição sobreposta 0/1/2/3+, bônus de 20%/30%/40%/50%.\n2. Os \"Bônus Preciosos\" de diferentes Corpos Despertos ou Rodas do destino acumulam-se nos cálculos.\n3. Observação: a recompensa de primeira conclusão na dificuldade Loucura não é afetada pelos Bônus Preciosos.\n\n<Title:Ressonância: Ordem secreta>\n1. Os Guardiões do segredo podem obter \"Coração do prazer\" ao concluir conquistas do evento.\n2. Usar o \"Coração do prazer\" ativa a \"Ressonância: Ordem secreta\", tornando os Guardiões do segredo mais fortes e concedendo moedas de evento adicionais na \"Cidade no lago\".\n\n<Title:Navegação na consciência>\n1. Durante o evento, \"Festa em chamas\" poderá ser desbloqueada gratuitamente.\n2. Após o evento, o progresso em \"Festa em chamas\" será mantido, e os eventos de operação de investigação inacabados ainda fornecerão as mesmas recompensas. Se \"Festa em chamas\" não for desbloqueada durante o evento, poderá ser acessada posteriormente consumindo 3 \"Ponto de partida real\".\n3. A conclusão de \"Festa em chamas\" concede a \"Ordem de chave: Festim Podre\", independentemente do período do evento.\n\n<Title:Compensação da Atividade Despertar Reedição>\n1. Os Guardiões do segredo que já haviam desbloqueado anteriormente \"Navegação na consciência: Festa em chamas\" receberão 300 de \"Canela Primitiva\" como compensação se desbloquearem novamente durante esta reedição.\n2. Para o avatar exclusivo do evento obtido anteriormente \"Por nome da Chave de Prata: Wanda\", duplicatas serão convertidas em 2000 de \"Canela Primitiva\".\n3. Para o material de ativação de ressonância obtido anteriormente \"Coração do prazer\", cada unidade excedente será convertida em 5000 de \"Cupom de ouro rosa\"."
  },
  Activity_56436_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_56477_ActivityName = {
    Text = "Profanação"
  },
  Activity_56478_ActivityName = {Text = "Boa caça!"},
  Activity_56479_ActivityName = {
    Text = "Pastor das Almas"
  },
  Activity_56480_ActivityName = {
    Text = "Festa Ardente"
  },
  Activity_56481_ActivityName = {
    Text = "O retorno a Elworth"
  },
  Activity_56482_ActivityName = {
    Text = "Fissão Tranquila"
  },
  Activity_59841_ActivityName = {
    Text = "Pacote de Crescimento Supervalue (Descontinuado)"
  },
  Activity_59841_ActivityPlot = {
    Text = "Após a compra, \"Davendale\" pode crescer até\n<BlueQuality:Lv50>, <BlueQuality:Todas as Habilidades Lv4>"
  },
  Activity_59842_ActivityName = {
    Text = "Pacote de Crescimento Supervalue (Descontinuado)"
  },
  Activity_59842_ActivityPlot = {
    Text = "Após a compra, \"Wanda\" pode crescer até\n<BlueQuality:Lv50>, <BlueQuality:Todas as Habilidades Lv4>"
  },
  Activity_59843_ActivityName = {
    Text = "Pacote de Crescimento Supervalue (Descontinuado)"
  },
  Activity_59843_ActivityPlot = {
    Text = "Após a compra, \"Tulu\" pode crescer até\n<BlueQuality:Nv50>, <BlueQuality:Todas as Habilidades Nv4>"
  },
  Activity_59844_ActivityName = {
    Text = "Pacote de Crescimento Supervalue (Descontinuado)"
  },
  Activity_59844_ActivityPlot = {
    Text = "Após a compra, \"Thais\" pode crescer até\n<BlueQuality:Lv50>, <BlueQuality:Todas as Habilidades Lv4>"
  },
  Activity_59845_ActivityName = {
    Text = "Pacote de Crescimento Supervalue (Descontinuado)"
  },
  Activity_59845_ActivityPlot = {
    Text = "Após a compra, \"Miryam\" pode crescer até\n<BlueQuality:Lv50>, <BlueQuality:Todas as Habilidades Lv4>"
  },
  Activity_59846_ActivityName = {
    Text = "Pacote de Crescimento Supervalue (Descontinuado)"
  },
  Activity_59846_ActivityPlot = {
    Text = "Após a compra, \"Hameln\" pode crescer até\n<BlueQuality:Lv50>, <BlueQuality:Todas as Habilidades Lv4>"
  },
  Activity_59847_ActivityName = {
    Text = "Oferta Memorial de Jornada VIII"
  },
  Activity_59847_ActivityPlot = {
    Text = "Um pedaço de memória selado e arquivado, uma jornada registrada no passado. Em momentos de lembrança, não se esqueça de oferecer sua reverente Visita."
  },
  Activity_59848_ActivityName = {
    Text = "Oferta Memorial de Jornada III"
  },
  Activity_59848_ActivityPlot = {
    Text = "Um pedaço de memória selado e arquivado, uma jornada registrada no passado. Em momentos de lembrança, não se esqueça de oferecer sua reverente Visita."
  },
  Activity_59849_ActivityName = {
    Text = "Pacote de Crescimento Supervalue (Descontinuado)"
  },
  Activity_59849_ActivityPlot = {
    Text = "Após a compra, \"Helot: Catena\" pode crescer até\n<BlueQuality:Lv50>, <BlueQuality:Todas as Habilidades Lv4>"
  },
  Activity_59850_ActivityName = {
    Text = "Oferta Memorial de Jornada I"
  },
  Activity_59850_ActivityPlot = {
    Text = "Um pedaço de memória selado e arquivado, uma jornada registrada no passado. Em momentos de lembrança, não se esqueça de oferecer sua reverente Visita."
  },
  Activity_59851_ActivityName = {
    Text = "Oferta Memorial de Jornada: Prelúdio"
  },
  Activity_59851_ActivityPlot = {
    Text = "Um pedaço de memória selado e arquivado, uma jornada registrada no passado. Em momentos de lembrança, não se esqueça de oferecer sua reverente Visita."
  },
  Activity_59852_ActivityName = {
    Text = "Oferta Memorial de Jornada VII"
  },
  Activity_59852_ActivityPlot = {
    Text = "Um pedaço de memória selado e arquivado, uma jornada registrada no passado. Em momentos de lembrança, não se esqueça de oferecer sua reverente Visita."
  },
  Activity_59853_ActivityName = {
    Text = "Oferta Memorial de Jornada VI"
  },
  Activity_59853_ActivityPlot = {
    Text = "Um pedaço de memória selado e arquivado, uma jornada registrada no passado. Em momentos de lembrança, não se esqueça de oferecer sua reverente Visita."
  },
  Activity_59854_ActivityName = {
    Text = "Oferta Memorial de Jornada V"
  },
  Activity_59854_ActivityPlot = {
    Text = "Um pedaço de memória selado e arquivado, uma jornada registrada no passado. Em momentos de lembrança, não se esqueça de oferecer sua reverente Visita."
  },
  Activity_59855_ActivityName = {
    Text = "Oferta Memorial de JornadaIV"
  },
  Activity_59855_ActivityPlot = {
    Text = "Um pedaço de memória selado e arquivado, uma jornada registrada no passado. Em momentos de lembrança, não se esqueça de oferecer sua reverente Visita."
  },
  Activity_59856_ActivityName = {
    Text = "Pacote de Crescimento Supervalue (Descontinuado)"
  },
  Activity_59856_ActivityPlot = {
    Text = "Após a compra, \"Murphy\" pode crescer até\n<BlueQuality:Lv50>, <BlueQuality:Todas as Habilidades Lv4>"
  },
  Activity_59857_ActivityName = {
    Text = "Pacote de Crescimento Supervalue (Descontinuado)"
  },
  Activity_59857_ActivityPlot = {
    Text = "Após a compra, \"Ryker\" pode crescer até\n<BlueQuality:Lv50>, <BlueQuality:Todas as Habilidades Lv4>"
  },
  Activity_59858_ActivityName = {
    Text = "Oferta Memorial de Jornada II"
  },
  Activity_59858_ActivityPlot = {
    Text = "Um pedaço de memória selado e arquivado, uma jornada registrada no passado. Em momentos de lembrança, não se esqueça de oferecer sua reverente Visita."
  },
  Activity_59859_ActivityName = {
    Text = "Pacote de Crescimento Supervalue (Descontinuado)"
  },
  Activity_59859_ActivityPlot = {
    Text = "Após a compra, \"Sorel\" pode crescer até\n<BlueQuality:Lv50>, <BlueQuality:Todas as Habilidades Lv4>"
  },
  Activity_59860_ActivityName = {
    Text = "Pacote de Crescimento Supervalue (Descontinuado)"
  },
  Activity_59860_ActivityPlot = {
    Text = "Após a compra, \"Horla\" pode crescer até\n<BlueQuality:Lv50>, <BlueQuality:Todas as Habilidades Lv4>"
  },
  Activity_59861_ActivityName = {
    Text = "Pacote de Crescimento Supervalue (Descontinuado)"
  },
  Activity_59861_ActivityPlot = {
    Text = "Após a compra, \"Salvador\" pode crescer até\n<BlueQuality:Lv50>, <BlueQuality:Todas as Habilidades Lv4>"
  },
  Activity_59862_ActivityName = {
    Text = "Pacote de Crescimento Supervalue (Descontinuado)"
  },
  Activity_59862_ActivityPlot = {
    Text = "Após a compra, \"Tavi\" pode crescer até\n<BlueQuality:Lv50>, <BlueQuality:Todas as Habilidades Lv4>"
  },
  Activity_59863_ActivityName = {
    Text = "Pacote de Crescimento Supervalue (Descontinuado)"
  },
  Activity_59863_ActivityPlot = {
    Text = "Após a compra, \"Lily\" pode crescer até\n<BlueQuality:Lv50>, <BlueQuality:Todas as Habilidades Lv4>"
  },
  Activity_59864_ActivityName = {
    Text = "Pacote de Crescimento Supervalue (Descontinuado)"
  },
  Activity_59864_ActivityPlot = {
    Text = "Após a compra, \"24\" pode crescer até\n<BlueQuality:Lv50>, <BlueQuality:Todas as Habilidades Lv4>"
  },
  Activity_59865_ActivityName = {
    Text = "Pacote de Crescimento Supervalue (Descontinuado)"
  },
  Activity_59865_ActivityPlot = {
    Text = "Após a compra, \"Fusão · Dor\" pode crescer até\n<BlueQuality:Lv50>, <BlueQuality:Todas as Habilidades Lv4>"
  },
  Activity_61156_ActivityName = {
    Text = "Jornada Final"
  },
  Activity_61156_ActivityTips = {
    Text = "Regras do Evento:\n1. Complete tarefas para reivindicar recompensas na Jornada Final\n2. A Jornada Final permanece acessível permanentemente\n3. Desbloqueie o Arquivo Avançado para ganhar recompensas extras ao completar tarefas\nAtenção: O Arquivo Avançado ativado só tem efeito neste evento de diário."
  },
  Activity_61369_ActivityName = {
    Text = "Progressão Rítmica"
  },
  Activity_61369_ActivityPlot = {
    Text = "Os Guardiões do segredo podem escolher uma das seguintes Rodas do destino limitadas para Despertar gratuitamente!"
  },
  Activity_61369_ActivityTips = {
    Text = "<Title:Visão Geral>\nNo misterioso Lago Negro, onde nuvens de intriga se agitam, a Roda do destino gira repetidamente. Guiadas pela música de Hameln, incontáveis melodias se harmonizam na Roda da sua jornada. Que a ajuda delas o acompanhe até a nota final da sinfonia conclusiva.\n\n<Title:Regras do Evento>\nDurante o evento, faça login por um dia para selecionar e despertar uma das seguintes 12 Rodas limitadas, incluindo: Hino do Soberano, Raridade Preciosa, Em Nome de Rosa, Graça Através da Dor, Nascimento Encoberto, Decreto da Rainha, Tábula das Escrituras, Restituição do corpo deformado, Poder do Devoto, O Último Verso, Nutrição Misericordiosa e Hora da Fortuna."
  },
  Activity_61369_BannerText = {
    Text = "Reivindique uma Roda do destino limitada gratuitamente"
  },
  Activity_61370_ActivityName = {
    Text = "Coração de Prata"
  },
  Activity_61370_ActivityPlot = {
    Text = "Faça login diariamente para reivindicar a Roda do destino SSR comemorativa de edição limitada \"Coração de Prata Imaculada\", até 16 no total!"
  },
  Activity_61370_ActivityTips = {
    Text = "<Title:Introdução>\nNão importa como o mundo possa virar de cabeça para baixo, enquanto todos guardarem seu coração de prata puro e original, a história inevitavelmente se repetirá, e uma nova vida renascerá sobre a terra desolada.\n\n<Title:Regras do Evento>\nDurante o evento, os Guardiões do segredo podem fazer login diariamente para reivindicar a Roda do destino SSR de edição limitada \"Coração de Prata Imaculada\", com um total de 16 resgates.\nAs recompensas serão desbloqueadas em ordem de acordo com os logins acumulados dos Guardiões do segredo, e as recompensas de login diário serão atualizadas às 9h (GMT+8)"
  },
  Activity_61370_BannerText = {
    Text = "Roda do destino SSR Limitada Grátis"
  },
  Activity_61371_ActivityName = {
    Text = "Desejo das Seis Asas Desdobradas"
  },
  Activity_61371_ActivityPlot = {
    Text = "Em meio à turbulência do Lago Negro, Prata de infinitas Dimensões se espalhou ao longo de suas margens através de fendas dimensionais. Tawil cuidadosamente as recolheu e as colocou em um canto do Lago Negro. Embora essa Prata não possa deter a Propagação da Fusão, os sentimentos e emoções que ela guarda dentro de si brilharão intensamente para sempre."
  },
  Activity_61371_ActivityTips = {
    Text = "<Title:Visão Geral>\nEm meio à turbulência do Lago Negro, Prata dispersa através de fendas dimensionais de infinitas Dimensões jaz à beira do Lago Negro. Tawil cuidadosamente as recolhe e as coloca em um canto do Lago Negro. Embora essa Prata não possa deter a Propagação da Fusão, as memórias e sentimentos que ela abriga sempre brilharão intensamente.\n\n<Title:Regras do Evento>\nDurante o evento, os Guardiões do segredo podem fazer login diariamente para receber 1000 de Prata durante a atividade, com um máximo de 6 resgates.\nNo 7º dia de login acumulado, os Guardiões do segredo podem reivindicar diretamente o Corpo Desperto limitado \"Tavi\"!\nAs recompensas serão desbloqueadas sequencialmente com base nos logins diários acumulados dos Guardiões do segredo, e as recompensas de login diário serão atualizadas às 9h (GMT+8)."
  },
  Activity_61371_BannerText = {
    Text = "Faça login para reivindicar toneladas de Prata"
  },
  Activity_61482_ActivityName = {
    Text = "Presente Comemorativo de Promoção V"
  },
  Activity_61482_ActivityPlot = {
    Text = "O caminho se estende longo, envolto na escuridão da Fusão.\nA luz da Chave de prata nos guiará a todos."
  },
  Activity_61483_ActivityName = {
    Text = "Presente Comemorativo de Promoção IV"
  },
  Activity_61483_ActivityPlot = {
    Text = "O caminho se estende longo, envolto na escuridão da Fusão.\nA luz da Chave de prata nos guiará a todos."
  },
  Activity_61484_ActivityName = {
    Text = "Presente Comemorativo de Promoção VII"
  },
  Activity_61484_ActivityPlot = {
    Text = "O caminho se estende longo, envolto na escuridão da Fusão.\nA luz da Chave de prata nos guiará a todos."
  },
  Activity_61485_ActivityName = {
    Text = "Presente Comemorativo de Promoção VI"
  },
  Activity_61485_ActivityPlot = {
    Text = "O caminho se estende longo, envolto na escuridão da Fusão.\nA luz da Chave de prata nos guiará a todos."
  },
  Activity_61486_ActivityName = {
    Text = "Presente Comemorativo de Promoção I"
  },
  Activity_61486_ActivityPlot = {
    Text = "O caminho se estende longo, envolto na escuridão da Fusão.\nA luz da Chave de prata nos guiará a todos."
  },
  Activity_61487_ActivityName = {
    Text = "Presente Comemorativo de Promoção III"
  },
  Activity_61487_ActivityPlot = {
    Text = "O caminho se estende longo, envolto na escuridão da Fusão.\nA luz da Chave de prata nos guiará a todos."
  },
  Activity_61488_ActivityName = {
    Text = "Presente Comemorativo de PromoçãoII"
  },
  Activity_61488_ActivityPlot = {
    Text = "O caminho se estende longo, envolto na escuridão da Fusão.\nA luz da Chave de prata nos guiará a todos."
  },
  Activity_61489_ActivityName = {
    Text = "Presente Comemorativo de Promoção VIII"
  },
  Activity_61489_ActivityPlot = {
    Text = "O caminho se estende longo, envolto na escuridão da Fusão.\nA luz da Chave de prata nos guiará a todos."
  },
  Activity_61517_ActivityName = {
    Text = "Caixa de Suprimentos de Investigação"
  },
  Activity_61517_ActivityPlot = {
    Text = "Investigação de suprimentos fornecidos pelo Escritório Administrativo de Misaq. Refinados por Alistair a partir dos destroços do Lago Negro."
  },
  Activity_61546_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_61546_ActivityPlot = {
    Text = "Após a compra, \"Tulu\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4, Desbloquear Fúria Explosiva Sobrecarregada>"
  },
  Activity_61547_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_61547_ActivityPlot = {
    Text = "Após a compra, \"Horla\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61548_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_61548_ActivityPlot = {
    Text = "Após a compra, \"Faros\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61549_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_61549_ActivityPlot = {
    Text = "Após a compra, \"Alva\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4, Desbloquear Fúria Explosiva Sobrecarregada>"
  },
  Activity_61550_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_61550_ActivityPlot = {
    Text = "Após a compra, \"Jenkin\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4, Desbloquear Fúria Explosiva Sobrecarregada>"
  },
  Activity_61551_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_61551_ActivityPlot = {
    Text = "Após a compra, \"Pandia\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4, Desbloquear Fúria Explosiva Sobrecarregada>"
  },
  Activity_61552_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_61552_ActivityPlot = {
    Text = "Após a compra, \"Celeste\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61553_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_61553_ActivityPlot = {
    Text = "Após a compra, \"24\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61554_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_61554_ActivityPlot = {
    Text = "Após a compra, \"Faint\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61555_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_61555_ActivityPlot = {
    Text = "Após a compra, \"Tinct\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4, Desbloquear Fúria Explosiva Sobrecarregada>"
  },
  Activity_61556_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_61556_ActivityPlot = {
    Text = "Após a compra, \"Casiah\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61557_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_61557_ActivityPlot = {
    Text = "Após a compra, \"Salvador\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61558_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_61558_ActivityPlot = {
    Text = "Após a compra, \"Salvador\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4, Desbloquear Fúria Explosiva Sobrecarregada>"
  },
  Activity_61559_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_61559_ActivityPlot = {
    Text = "Após a compra, \"Thais\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61560_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_61560_ActivityPlot = {
    Text = "Após a compra, \"Lily\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4>, desbloqueando Fúria Explosiva Sobrecarregada"
  },
  Activity_61561_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_61561_ActivityPlot = {
    Text = "Após a compra, \"Goliath\" pode ativar <BlueQuality:Despertar Espiritual> 3"
  },
  Activity_61562_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_61562_ActivityPlot = {
    Text = "Após a compra, \"Lily\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61563_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_61563_ActivityPlot = {
    Text = "Após a compra, \"Sanga\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61564_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_61564_ActivityPlot = {
    Text = "Após a compra, \"Davendale\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61565_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_61565_ActivityPlot = {
    Text = "Após a compra, \"Nautila\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4, Desbloquear Fúria Explosiva Sobrecarregada>"
  },
  Activity_61566_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_61566_ActivityPlot = {
    Text = "Após a compra, \"Karen\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61567_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_61567_ActivityPlot = {
    Text = "Após a compra, \"Alva\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61568_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_61568_ActivityPlot = {
    Text = "Após a compra, \"Leigh\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61569_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_61569_ActivityPlot = {
    Text = "Após a compra, \"Tulu\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61570_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_61570_ActivityPlot = {
    Text = "Após a compra, \"Caecus\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61571_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_61571_ActivityPlot = {
    Text = "Após a compra, \"Winkle\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4, Desbloquear Fúria Explosiva Sobrecarregada>"
  },
  Activity_61572_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_61572_ActivityPlot = {
    Text = "Após a compra, \"Wanda\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4, Desbloquear Fúria Explosiva Sobrecarregada>"
  },
  Activity_61573_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_61573_ActivityPlot = {
    Text = "Após a compra, \"Goliath\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4, Desbloquear Fúria Explosiva Sobrecarregada>"
  },
  Activity_61574_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_61574_ActivityPlot = {
    Text = "Após a compra, \"Ryker\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61575_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_61575_ActivityPlot = {
    Text = "Após a compra, \"Nymphaea\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61576_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_61576_ActivityPlot = {
    Text = "Após a compra, \"Caecus\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4>, desbloqueando Fúria Explosiva Sobrecarregada"
  },
  Activity_61577_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_61577_ActivityPlot = {
    Text = "Após a compra, \"Miryam\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61578_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_61578_ActivityPlot = {
    Text = "Após a compra, \"Ryker\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4, Desbloquear Fúria Explosiva Sobrecarregada>"
  },
  Activity_61579_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_61579_ActivityPlot = {
    Text = "Após a compra, \"Sanga\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4, Desbloquear Fúria Explosiva Sobrecarregada>"
  },
  Activity_61580_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_61580_ActivityPlot = {
    Text = "Após a compra, \"Tinct\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61581_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_61581_ActivityPlot = {
    Text = "Após a compra, \"Leigh\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4, Desbloquear Fúria Explosiva Sobrecarregada>"
  },
  Activity_61582_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_61582_ActivityPlot = {
    Text = "Após a compra, \"Liz\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61583_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_61583_ActivityPlot = {
    Text = "Após a compra, \"Shiro\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4, Desbloquear Fúria Explosiva Sobrecarregada>"
  },
  Activity_61584_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_61584_ActivityPlot = {
    Text = "Após a compra, \"Casiah\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4, desbloqueando Fúria Explosiva Sobrecarregada>"
  },
  Activity_61585_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_61585_ActivityPlot = {
    Text = "Após a compra, \"Faros\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4, Desbloquear Fúria Explosiva Sobrecarregada>"
  },
  Activity_61586_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_61586_ActivityPlot = {
    Text = "Após a compra, \"Agrippa\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4, Desbloquear Fúria Explosiva Sobrecarregada>"
  },
  Activity_61587_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_61587_ActivityPlot = {
    Text = "Após a compra, \"Nautila\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61588_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_61588_ActivityPlot = {
    Text = "Após a compra, \"Davendale\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4, Desbloquear Fúria Explosiva Sobrecarregada>"
  },
  Activity_61589_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_61589_ActivityPlot = {
    Text = "Após a compra, \"Hameln\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61590_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_61590_ActivityPlot = {
    Text = "Após a compra, \"Liz\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4, desbloqueando Fúria Explosiva Sobrecarregada>"
  },
  Activity_61591_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_61591_ActivityPlot = {
    Text = "Após a compra, \"Miryam\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4>, desbloqueando Fúria Explosiva Sobrecarregada"
  },
  Activity_61592_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_61592_ActivityPlot = {
    Text = "Após a compra, \"Wanda\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61593_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_61593_ActivityPlot = {
    Text = "Após a compra, \"Karen\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4, Desbloquear Fúria Explosiva Sobrecarregada>"
  },
  Activity_61594_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_61594_ActivityPlot = {
    Text = "Após a compra, \"Uvhash\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61595_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_61595_ActivityPlot = {
    Text = "Após a compra, \"Thais\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4, Desbloquear Fúria Explosiva Sobrecarregada>"
  },
  Activity_61596_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_61596_ActivityPlot = {
    Text = "Após a compra, \"Uvhash\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4, Desbloquear Fúria Explosiva Sobrecarregada>"
  },
  Activity_61597_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_61597_ActivityPlot = {
    Text = "Após a compra, \"Hameln\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4, Desbloquear Fúria Explosiva Sobrecarregada>"
  },
  Activity_61598_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_61598_ActivityPlot = {
    Text = "Após a compra, \"Murphy\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61599_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_61599_ActivityPlot = {
    Text = "Após a compra, \"Sorel\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61600_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_61600_ActivityPlot = {
    Text = "Após a compra, \"Sorel\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4, Desbloquear Fúria Explosiva Sobrecarregada>"
  },
  Activity_61601_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_61601_ActivityPlot = {
    Text = "Após a compra, \"Shiro\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61602_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_61602_ActivityPlot = {
    Text = "Após a compra, \"Horla\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4, Desbloquear Fúria Explosiva Sobrecarregada>"
  },
  Activity_61603_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_61603_ActivityPlot = {
    Text = "Após a compra, \"Tavi\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61604_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_61604_ActivityPlot = {
    Text = "Após a compra, \"24\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4, Desbloquear Fúria Explosiva Sobrecarregada>"
  },
  Activity_61605_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_61605_ActivityPlot = {
    Text = "Após a compra, \"Agrippa\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61606_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_61606_ActivityPlot = {
    Text = "Após a compra, \"Pandia\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61607_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_61607_ActivityPlot = {
    Text = "Após a compra, \"Helot: Catena\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4, Desbloquear Fúria Explosiva Sobrecarregada>"
  },
  Activity_61608_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_61608_ActivityPlot = {
    Text = "Após a compra, \"Jenkin\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61609_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_61609_ActivityPlot = {
    Text = "Após a compra, \"Nymphaea\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4, Desbloquear Fúria Explosiva Sobrecarregada>"
  },
  Activity_61610_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_61610_ActivityPlot = {
    Text = "Após a compra, \"Winkle\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61611_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_61611_ActivityPlot = {
    Text = "Após a compra, \"Faint\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4, desbloqueando Fúria Explosiva Sobrecarregada>"
  },
  Activity_61612_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_61612_ActivityPlot = {
    Text = "Após a compra, \"Murphy\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4, Desbloquear Fúria Explosiva Sobrecarregada>"
  },
  Activity_61613_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_61613_ActivityPlot = {
    Text = "Após a compra, \"Tavi\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4, Desbloquear Fúria Explosiva Sobrecarregada>"
  },
  Activity_61614_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_61614_ActivityPlot = {
    Text = "Após a compra, \"Helot: Catena\" pode ativar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61615_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_61615_ActivityPlot = {
    Text = "Após a compra, \"Celeste\" pode ativar:\n<BlueQuality:Desenvolvimento da personalidade +4, Desbloquear Fúria Explosiva Sobrecarregada>"
  },
  Activity_65387_ActivityName = {
    Text = "Desculpa do Gato da Escola"
  },
  Activity_65387_ActivityPlot = {
    Text = "Devido a vulnerabilidades recentes nas medidas de proteção da escola, <Del:\"Texto temporário, Ponto Vermelho\"> incidentes de Invasão de Fusão no campus têm aumentado, causando grande inconveniência aos estudantes. Portanto, a administração da escola estabeleceu múltiplos pontos de abastecimento para distribuir materiais como compensação. (Dada a responsabilidade pela falha na gestão das instalações, todos os materiais de abastecimento desta vez serão transportados inteiramente pelo Gato da Escola.)"
  },
  Activity_65387_ActivityTips = {
    Text = "<Title:Visão Geral>\nRecentemente, devido a falhas nas medidas de proteção da escola, tem havido um número crescente de <Del>\"texto temporário, ponto vermelho\"> incidentes de Fusão perturbando o campus, causando grande inconveniência aos estudantes. Portanto, a administração da escola estabeleceu múltiplos pontos de abastecimento para distribuir o inventário como compensação. (Devido à responsabilidade por erros na gestão das instalações, a distribuição dos materiais será inteiramente realizada pelo gato da escola.)\n\n<Title:Regras do Evento>\nDurante o evento, os Guardiões do segredo podem fazer login diariamente para reivindicar 500 de Prata da \"Desculpa do Gato da Escola\", com um máximo de 5 resgates.\nAs recompensas serão desbloqueadas sequencialmente com base nos logins diários acumulados dos Guardiões do segredo, e as recompensas de login diário serão atualizadas às 9h (GMT+8)."
  },
  Activity_65387_BannerText = {
    Text = "Faça login para reivindicar Prata"
  },
  Activity_65502_ActivityName = {
    Text = "Progressão Rítmica: Dueto"
  },
  Activity_65502_ActivityPlot = {
    Text = "Os Guardiões do segredo podem escolher uma das seguintes Rodas do destino limitadas para Despertar gratuitamente!"
  },
  Activity_65502_ActivityTips = {
    Text = "<Title:Visão Geral>\nNo misterioso Lago Negro, onde nuvens de intriga se agitam, a Roda do destino gira repetidamente. Guiadas pela música de Hameln, incontáveis melodias se harmonizam na Roda da sua jornada. Que a ajuda delas o acompanhe até a nota final da sinfonia conclusiva.\n\n<Title:Regras do Evento>\nDurante o evento, faça login por um dia para selecionar e despertar uma das seguintes 12 Rodas limitadas, incluindo: Hino do Soberano, Raridade Preciosa, Em Nome de Rosa, Graça Através da Dor, Nascimento Encoberto, Decreto da Rainha, Tábula das Escrituras, Restituição do corpo deformado, Poder do Devoto, O Último Verso, Nutrição Misericordiosa e Hora da Fortuna."
  },
  Activity_65502_BannerText = {
    Text = "Reivindique uma Roda do destino limitada gratuitamente"
  },
  Activity_65521_ActivityName = {
    Text = "Caixa de Suprimentos de Investigação"
  },
  Activity_65521_ActivityPlot = {
    Text = "Investigação de suprimentos fornecidos pelo Escritório Administrativo de Misaq. Refinados por Alistair a partir dos destroços do Lago Negro."
  },
  Activity_65949_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65949_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65950_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65950_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65951_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65951_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65952_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65952_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65953_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65953_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65954_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65954_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65955_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65955_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65956_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65956_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65957_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65957_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65958_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65958_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65959_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65959_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65960_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65960_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65961_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65961_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65962_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65962_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65963_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65963_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65964_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65964_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65965_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65965_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65966_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65966_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65967_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65967_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65968_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65968_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65969_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65969_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65970_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65970_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65971_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65971_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65972_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65972_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65973_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65973_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65974_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65974_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65975_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65975_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65976_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65976_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65977_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65977_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65978_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65978_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65979_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65979_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65980_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65980_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65981_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65981_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65982_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65982_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65983_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65983_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65984_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65984_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65985_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65985_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65986_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65986_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65987_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65987_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65988_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65988_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65989_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65989_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65990_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65990_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65991_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65991_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65992_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65992_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65993_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65993_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65994_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65994_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65995_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65995_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65996_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65996_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65997_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65997_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65998_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65998_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_65999_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_65999_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_66000_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_66000_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_66001_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_66001_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_66002_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_66002_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_66003_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_66003_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_66004_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_66004_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_66005_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_66005_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_66006_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_66006_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_66007_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_66007_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_66008_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_66008_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_66009_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_66009_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_66010_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_66010_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_66011_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_66011_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_66012_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_66012_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_66013_ActivityName = {
    Text = "Presente da Academia"
  },
  Activity_66013_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem reivindicar recompensas diárias de login em \"Presente da Academia\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente com base nos dias acumulados de login do Guardião. As recompensas diárias de login serão atualizadas às 9:00 (GMT+8)."
  },
  Activity_66375_ActivityName = {
    Text = "Decisivo: Sombra primordial"
  },
  Activity_66375_ActivityPlot = {
    Text = "O seu olhar percorre inúmeras dimensões, e o que lhe encontra é uma multidão de sombras prateadas. \nEles são pequenos, frágil. Lutam para lembrar, até a morte"
  },
  Activity_66375_ActivityStageEndContent = {
    Text = "Evento concluído, continue investigando"
  },
  Activity_66375_ActivityTips = {
    Text = "<Title: Batalha contra o Primal>\n· A \"Batalha contra o Primal\" inclui 7 fases que não podem ser reproduzidas, desafiando diretamente a Visão Primordial. Nos primeiros dias do evento, as 3 primeiras fases estarão disponíveis, e depois, uma nova fase será desbloqueada a cada 3 dias. \n· Após vencer cada desafio contra a respectiva Visão Primordial, você receberá recompensas correspondentes. \n· Cada tipo de Visão Primordial possui muitos clones, e sempre que um determinado tipo de Visão Primordial for derrotado por qualquer Guardião do Segredo, a \"quantidade restante no mundo\" desse tipo de Visão Primordial diminuirá em 1. Quando todos os clones desse tipo forem eliminados, a fase correspondente será fechada e não poderá ser desafiada novamente. \n· Todas as fases são afetadas pela \"Fusão de desastres D-tide - Fim\", mas cada fase oferecerá diferentes Criações de \"Núcleo de Prata Pura\", que fornecerão grandes bônus. Além disso, cada fase também oferecerá Criações de \"Olho Onisciente\", que permitirão a Tawil ganhar 120 de Fúria no início da batalha, e aumentarão em 50% todo o dano causado, escudos e efeitos de recuperar vida de Tawil. \n· É necessário escolher um assistente para todas as fases; durante todo o evento, cada Guardião do Segredo que se seguir mutuamente só pode fornecer assistência uma vez. Devido ao uso de assistência, a recompensa real de Taxa de Sincronização será aumentada em 50% em relação à base. \n· Os Guardiões do Segredo precisam ter completado pelo menos a Operação de investigação 2-9 para participar deste evento. \n\n<Title:Operação de investigação: Capítulo Final>\n· O corpo de cada Visão Primordial ainda precisa ser derrotado por você mesmo nas fases 9-5 a 9-11 da Operação de investigação. Essas fases especiais não têm conquistas, não têm estrelas, não contam com a ajuda das Criações de \"Olho Onisciente\" e não podem usar assistência, além de serem mais difíceis. \n· Após o término da \"Batalha contra o Primal\", as fases subsequentes da \"Operação de investigação: Capítulo Final\" serão desbloqueadas. Após eliminar todos os clones de vários tipos de Visões Primordiais com outros Guardiões do Segredo, você poderá desbloquear antecipadamente as fases correspondentes nas Operações de investigação 9-5 a 9-11."
  },
  Activity_66375_BannerText = {
    Text = "Evento Especial por Tempo Limitado!"
  },
  Activity_66908_ActivityName = {
    Text = "Sopro da Fertilidade"
  },
  Activity_66908_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Sopro da Fertilidade\", os Guardiões do segredo podem usar formações predefinidas do sistema contendo Thais para experimentar fases designadas um número ilimitado de vezes.\nAo jogar as fases do evento, ajustes nos Corpos Despertos na formação não podem ser feitos.\n<Title:Recompensas do Evento>\nApós completar o desafio de uma fase com sucesso pela primeira vez, você pode reivindicar as recompensas de teste na interface do evento."
  },
  Activity_67077_ActivityName = {
    Text = "Oferta Memorial de Jornada IX"
  },
  Activity_67077_ActivityPlot = {
    Text = "Um pedaço de memória selado e arquivado, uma jornada registrada no passado. Em momentos de lembrança, não se esqueça de oferecer sua reverente Visita."
  },
  Activity_67718_ActivityName = {
    Text = "Antes que a primavera murche·Reprodução"
  },
  Activity_67718_ActivityPlot = {
    Text = "As risadas das meninas ecoam no jardim ainda não em chamas.\nPausar para lembrar dos belos tempos passados, meu amigo.\nOuça a primavera que ainda não murchou, contando suavemente as histórias do passado"
  },
  Activity_67718_ActivityStageEndContent = {
    Text = "Evento encerrado, apenas disponível para \"Estufa de Colette\""
  },
  Activity_67718_ActivityTips = {
    Text = "<Title:Introdução da atividade>\n1, Durante o período da atividade, os Guardiões podem coletar três tipos de \"Poesia\" através das mecânicas de tempo limitado \"Jardim de memórias\",\"Beijo da Musa\" e \"Recompensas de Conquista\". A \"Poesia\" pode ser trocada em \"Casa de Flores da Colette\" para obter recompensas de itens, incluindo a Roda do destino SR limitada da atividade \"Poética de Tempos Passados\",\"Núcleo Imaculado\",\"Núcleo de Lumen\",\"Fragmentos de Pedra Sábia\",\"Cristal de Mimese\", entre outros.\n2, Durante o período da atividade,\"Registro da força-tarefa: Morada da Rosa\" será aberto gratuitamente.\n\n<Title:Período da atividade>\n1, 10 de agosto 9:00 - 7 de setembro 9:00(GMT+8), todos os conteúdos da atividade estão disponíveis.\n2, 7 de setembro 9:00 - 14 de setembro 9:00(GMT+8), apenas \"Casa de Flores da Colette\" e \"Recompensas de Conquista\" são mantidos; os demais conteúdos já foram encerrados e não estão disponíveis.\n\n<Title: Jardim de memórias>\n1,\"Jardim de memórias\" contém 5 fases, com 1 fase desbloqueada automaticamente a cada 2 dias.\n2, Cada desafio consumirá\"Lingfétide\" × 120. Ao concluir o desafio com sucesso, você receberá as moedas da atividade \"poesia melancólica\",\"Poema de Arrependimento\" e \"Poesia Alegre\".\n3, Após concluir uma fase, a função \"Recriar\" dessa fase será desbloqueada. Atenção: ao usar a função \"Recriar\", não é possível obter Taxa de Sincronização.\n4, Você pode usar o Apoio de batalha da associação de ex-alunos e \"Resonância: Elegia do Jardim\" para ajudá-lo a concluir as fases com mais facilidade.\n5, No 2º dia após o desbloqueio da fase, a dificuldade de loucura dessa fase será desbloqueada. Ao concluir a dificuldade de loucura pela primeira vez, você receberá generosas recompensas de moedas da atividade.\n6, Atenção: o desafio na dificuldade de loucura não consome Lingfétide, não pode ser recriado, e após a primeira conclusão, repetir o desafio não gerará mais recompensas de moedas da atividade.\n\n<Title: Bônus de Poesia>\n1, Se o Guardião possuir determinados Corpos Despertos ou Rodas do destino(não é necessário colocá-los em campo), as recompensas das missões de fase de \"Jardim de memórias\" referentes a \"poesia melancólica\",\"Poema de Arrependimento\" e \"Poesia Alegre\" receberão bônus de drop adicionais(incluindo Recriar). Os bônus específicos são os seguintes:\n·Corpo Desperto \"Horla\": Despertar Espiritual 0/1/2/3 ou mais, bônus de 20%/30%/40%/50%\n·Roda do destino SSR \"O Último Verso\": Nível de empilhamento 0/1/2/3 ou mais, bônus de 20%/30%/40%/50%\n·Roda do destino SR \"Poética de Tempos Passados\": Nível de empilhamento 0/1/2/3 ou mais, bônus de 20%/30%/40%/50%\n2, O \"Bônus de Poesia\" de diferentes Corpos Despertos ou Rodas do destino é calculado de forma acumulativa.\n3, Em especial, as recompensas do primeiro desafio concluído na dificuldade de loucura não serão afetadas pelo \"Bônus de Poesia\".\n\n<Title:Resonância: Elegia do Jardim>\n1, Os Guardiões podem obter \"Coração de cinzas\" ao completar conquistas da atividade.\n2, Ao consumir \"Coração de cinzas\" para ativar \"Resonância: Elegia do Jardim\", você poderá obter os seguintes bônus:\n(1) Torna o Guardião mais forte na atividade de jogo \"Jardim de memórias\", tornando os desafios mais fáceis.\n(2) Aumenta as moedas da atividade obtidas ao concluir os desafios de \"Jardim de memórias\".\n(3) Ativa a atividade de jogo \"Beijo da Musa\".\n\n<Title: Beijo da Musa>\n·Após ativar a Resonância \"Tudo cresce\", a cada hora você obtém automaticamente \"poesia melancólica\" × 60, com capacidade máxima de armazenamento de 25 horas.\n·Após ativar a Resonância \"Trocar poema por flor\",\"Beijo da Musa\" pode obter adicionalmente \"Poema de Arrependimento\" × 60 por hora.\n\n<Title: Casa de Flores da Colette>\n1,\"Casa de Flores da Colette\" possui três canteiros de flores, com os seguintes horários de abertura:\n·\"Canteiro de Íris\": abre às 9h do dia 10 de agosto.\n·\"Canteiro de Balão\": abre às 9h do dia 12 de agosto.\n·\"Canteiro de Rosa\": abre às 9h do dia 14 de agosto.\n2, Cada troca consumirá\"poesia melancólica\"/\"Poema de Arrependimento\"/\"Poesia Alegre\" × 750, obtendo aleatoriamente cinco recompensas de itens do canteiro.\n3, As recompensas de itens de cada canteiro são divididas em \"Item Especial\" e \"Item comum\". Ao reiniciar, é possível restaurar a quantidade restante de recompensas de Item Especial ao limite máximo. As regras específicas são:\n(1) Primeiras 2 reinicializações: quando não houver mais \"Item Especial\" restante, o Guardião pode optar por reiniciar, restaurando a quantidade restante de \"Item Especial\" e \"Item comum\" ao limite máximo; ou pode optar por continuar trocando. Quando não houver mais \"Item comum\" restante, será necessário reiniciar para continuar trocando.\n(2) A partir da 3ª reinicialização: só é possível reiniciar quando não houver mais \"Item comum\" restante. A reinicialização restaurará a quantidade restante de \"Item comum\" ao limite máximo, e o \"Item Especial\" não será mais reiniciado.\n4, Após as 9:00(GMT+8) do dia 14 de setembro, as \"Poesias\" restantes não trocadas serão recolhidas na proporção de \"Cupom de ouro rosa\" × 40 por cada troca. Por favor, verifique o e-mail.\n\n<Title: Registro da força-tarefa>\n1, Durante o período da atividade,\"Registro da força-tarefa: Morada da Rosa\" será aberto gratuitamente. A cada 2 dias serão lançados novos eventos. Após concluir \"Registro da força-tarefa: Morada da Rosa\", você poderá obter Núcleo de prata, a Roda do destino SR limitada da atividade \"Poética de Tempos Passados\" e outras recompensas nas Recompensas de Conquista. As Recompensas de Conquista só estão disponíveis durante o período da atividade e não poderão ser concluídas ou recebidas após o término da atividade.\n2, Após o término da atividade, o progresso de investigação de \"Registro da força-tarefa: Morada da Rosa\" será preservado. Se \"Registro da força-tarefa: Morada da Rosa\" não foi desbloqueado durante o período da atividade, ainda será possível desbloqueá-lo após o término da atividade consumindo \"Ponto de partida real\" ×7.\n3, Independentemente de estar ou não no período da atividade, após concluir \"Registro da força-tarefa: Morada da Rosa\", você poderá obter \"Ordem de chave: Poema de oferenda da primavera\"."
  },
  Activity_67718_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_67719_ActivityName = {
    Text = "Atividade de Desbloqueio com Desconto do Evento de desabafo"
  },
  Activity_67721_ActivityName = {
    Text = "Antes que a primavera murche·Reprodução"
  },
  Activity_67721_ActivityPlot = {
    Text = "As risadas das meninas ecoam no jardim ainda não em chamas.\nPausar para lembrar dos belos tempos passados, meu amigo.\nOuça a primavera que ainda não murchou, contando suavemente as histórias do passado"
  },
  Activity_67721_ActivityStageEndContent = {
    Text = "Evento encerrado, apenas disponível para \"Estufa de Colette\""
  },
  Activity_67721_ActivityTips = {
    Text = "<Title:Descrição do evento>\n1. Durante o evento, os Guardiões do Segredo poderão coletar três tipos de \"Poemas\" através das atividades limitadas \"Jardim de memórias\", \"Beijo da Musa\" e \"Recompensas de Logro\". Os \"Poemas\" poderão ser trocados na \"Estufa de Colette\" para obter recompensas, incluindo a Roda do destino SR exclusiva do evento \"Poética de Tempos Passados\", Núcleo Imaculado, Núcleo de Lumen, Fragmentos de Pedra Sábia, Cristal de Mimese, entre outros.\n2. Durante o evento, o \"Registro da força-tarefa: Morada da Rosa\" estará disponível gratuitamente.\n\n<Title:Período do evento>\n1. 25 de agosto 9:00 - 8 de setembro 9:00 (GMT+8), todos os conteúdos do evento estarão disponíveis.\n2. 8 de setembro 9:00 - 15 de setembro 9:00 (GMT+8), apenas \"Estufa de Colette\" e \"Recompensas de Logro\" estarão disponíveis, os demais conteúdos terão terminado e não estarão mais acessíveis.\n\n<Title: Jardim de memórias>\n1. \"Jardim de memórias\" contém 5 estágios, cada um será liberado automaticamente a cada 2 dias.\n2. Cada desafio consome 120 pontos de neuropéptida, e ao vencer você receberá a moeda do evento \"poesia melancólica\", \"Poema de Arrependimento\" e \"Poesia Alegre\".\n3. Após concluir um estágio, será desbloqueada a função \"Recriar\" deste estágio. Atenção: ao usar a função \"Recriar\", não será possível obter taxa de sincronização.\n4. Você poderá usar o apoio da Alumni e a \"Resonância: Elegia do Jardim\" para facilitar a conclusão.\n\n<Title: Bônus de Poemas>\n1. Se o Guardião do Segredo possuir Corpos Despertos ou Rodas do destino específicas (não é necessário equipá-los), poderá obter bônus adicionais na quantidade de \"poesia melancólica\", \"Poema de Arrependimento\" e \"Poesia Alegre\" obtidos nas recompensas das missões dos estágios de \"Jardim de memórias\" (incluindo Recriar). Os bônus específicos são os seguintes:\n Corpo Desperto \"Horla\": Despertar Espiritual 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\n Roda do destino SSR \"O Último Verso\": Nível de empilhamento 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\n Roda do destino SR \"Poética de Tempos Passados\": Nível de empilhamento 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\n2. Os bônus de \"Bônus de Poemas\" de diferentes Corpos Despertos ou Rodas do destino são acumulativos.\n3. Especialmente, as recompensas da primeira conclusão em dificuldade Loucura não são afetadas pelo \"Bônus de Poemas\".\n\n<Title:Resonância: Elegia do Jardim>\n1. Os Guardiões do Segredo poderão obter \"Coração de cinzas\" ao completar logros do evento.\n2. Ao consumir \"Coração de cinzas\", você poderá ativar a \"Resonância: Elegia do Jardim\", obtendo os seguintes bônus:\n(1) Tornará o Guardião do Segredo mais forte na atividade \"Jardim de memórias\", facilitando os desafios.\n(2) Aumentará a quantidade de moedas do evento obtidas após concluir \"Jardim de memórias\".\n(3) Ativará a atividade \"Beijo da Musa\".\n\n<Title: Beijo da Musa>\n Após ativar a resonância \"O Crescimento de Todas as Coisas\", você receberá automaticamente 60 \"poesia melancólica\" por hora, com armazenamento máximo de 25 horas.\n Após ativar a resonância \"Trocar poema por flor\", \"Beijo da Musa\" receberá adicionalmente 60 \"Poema de Arrependimento\" por hora.\n\n<Title: Estufa de Colette>\n1. A \"Estufa de Colette\" possui três jardins, com os seguintes horários de abertura:\n Jardim de íris: Abre às 9h do dia 25 de agosto.\n Jardim de Balloon Flower: Abre às 9h do dia 27 de agosto.\n Jardim de Rosas: Abre às 9h do dia 29 de agosto.\n2. Cada troca consome 750 \"poesia melancólica\"/\"Poema de Arrependimento\"/\"Poesia Alegre\", e aleatoriamente você receberá uma das cinco recompensas dos jardins.\n3. As recompensas dos jardins são divididas em \"Item Especial\" e \"Item comum\". Ao redefinir, a quantidade restante dos \"Item Especial\" será redefinida para o limite máximo. As regras específicas são as seguintes:\n(1) Primeiras 2 redefinições: Quando não houver mais \"Item Especial\" restantes, o Guardião do Segredo poderá escolher redefinir, restaurando a quantidade restante de \"Item Especial\" e \"Item comum\" ao limite máximo; também poderá continuar trocando, e quando não houver mais \"Item comum\", será necessário redefinir para continuar trocando.\n(2) A partir da 3ª redefinição: Somente quando não houver mais \"Item comum\" restantes será possível redefinir, restaurando a quantidade restante de \"Item comum\" ao limite máximo, enquanto os \"Item Especial\" não serão mais redefinidos.\n4. Após as 9:00 (GMT+8) de 15 de setembro, os \"Poemas\" restantes não trocados serão convertidos automaticamente em \"Cupom de ouro rosa*40\" a uma taxa fixa. Por favor, verifique seu e-mail.\n\n<Title: Registro da força-tarefa>\n1. Durante o evento, o \"Registro da força-tarefa: Morada da Rosa\" estará disponível gratuitamente. Novos eventos serão lançados a cada 2 dias. Após concluir \"Registro da força-tarefa: Morada da Rosa\", você poderá obter Núcleo de prata e a Roda do destino SR exclusiva do evento \"Poética de Tempos Passados\" nas recompensas de logro. As recompensas de logro só estarão disponíveis durante o evento, e após seu término não será mais possível completar ou coletar.\n2. Após o término do evento, o progresso de investigação de \"Registro da força-tarefa: Morada da Rosa\" será mantido. Se você não desbloqueou \"Registro da força-tarefa: Morada da Rosa\" durante o evento, ainda poderá desbloqueá-lo após o término consumindo 7 \"Ponto de partida real\".\n3. Independentemente de estar durante o evento ou não, após concluir \"Registro da força-tarefa: Morada da Rosa\" você poderá obter \"Selos-Chave: Manutenção da Primavera\"."
  },
  Activity_67721_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_67723_ActivityName = {
    Text = "Atividade de Desbloqueio com Desconto do Evento de desabafo"
  },
  Activity_67725_ActivityName = {
    Text = "Atividade de Taxa de Sincronização em Dobro"
  },
  Activity_67726_ActivityName = {
    Text = "Pastor das Almas: Reedição"
  },
  Activity_67726_ActivityPlot = {
    Text = "Ele sofreu por você, suportou suas tribulações.\nAtravés da Carne e sangue que Ele sacrificou, você foi curado;\nAtravés da Vida que Ele deu, você foi perdoado."
  },
  Activity_67726_ActivityStageEndContent = {
    Text = "O evento foi Concluído. Atualmente, apenas \"Local de venda beneficente da igreja\" está disponível."
  },
  Activity_67726_ActivityTips = {
    Text = "<Title:Atividade Introdução>\n1. Durante o evento, os Guardiões podem coletar a moeda do evento \"Cupom de Venda\" através das jogabilidades limitadas \"Caminho do Santuário\", \"Bondade dos Cidadãos\" e \"Recompensa por Conquista\". Os \"Cupons de Venda\" podem ser trocados por itens aleatórios no \"Leilão do Santuário\", incluindo a roda de destino SR exclusiva do evento \"Homem no Espelho\", Núcleo Imaculado, Núcleo Luminoso, etc.\n2. Durante o evento, o \"Registro de Operações: Cor da Sangue\" ficará disponível gratuitamente. Completar as conquistas do evento também permitirá obter o avatar exclusivo do evento \"Em Nome da Chave de Prata: Salvador\"!\n\n<Title:Tempo do Evento>\n1. 24 de março 9:00 - 7 de abril 9:00 (GMT+8), todos os conteúdos do evento estarão disponíveis.\n2. 7 de abril 9:00 - 14 de abril 9:00 (GMT+8), apenas o \"Leilão do Santuário\" e a \"Recompensa por Conquista\" permanecerão, os demais conteúdos estarão encerrados e indisponíveis.\n\n<Title:Caminho do Santuário>\n1. \"Caminho do Santuário\" contém 5 estágios, cada um será liberado automaticamente a cada 2 dias.\n2. Cada tentativa consome 120 pontos de endorfina, e ao ter sucesso na tentativa, você receberá a moeda do evento \"Cupom de Venda\".\n3. Após concluir um estágio, será desbloqueada a função \"Recriação\" desse estágio. Por favor, note: ao usar a função \"Recriação\", não será possível obter taxa de sincronização.\n4. Você pode usar o apoio da \"Associação de Ex-Alunos\" e a \"Ressonância: O Desvio da Alma\" para facilitar sua passagem.\n\n<Title:Resplandor de Bônus>\n1. Sob o efeito do \"Resplandor da Alma\", se o Guardião possuir determinados Despertados ou Rodas de Destino (não é necessário colocá-los em combate), poderá obter um bônus adicional de \"Cupom de Venda\" nas recompensas das missões dos estágios do \"Caminho do Santuário\" (incluindo recriação). Os bônus específicos são os seguintes:\n· Despertado \"Salvador\": Iluminação 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%.\n· Roda de Destino SSR \"Tábua Divina\": Sobreposição 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%.\n· Roda de Destino SR \"Homem no Espelho\": Sobreposição 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%.\n2. Os bônus de \"Resplandor\" de diferentes Despertados ou Rodas de Destino são acumulativos.\n3. Especialmente, as recompensas da primeira vitória no modo frenético não são afetadas pelo \"Resplandor de Bônus\".\n\n<Title:Ressonância: O Desvio da Alma>\n1. Os Guardiões podem obter o \"Coração Arrependido\" completando as conquistas do evento.\n2. Consumindo o \"Coração Arrependido\" para ativar a \"Ressonância: O Desvio da Alma\", você poderá obter os seguintes bônus:\n(1) Tornar o Guardião mais forte nas jogabilidades do evento \"Caminho do Santuário\" e \"Registro de Operações: Cor da Sangue\", facilitando os desafios.\n(2) Aumentar a taxa de sincronização obtida após concluir os desafios do \"Caminho do Santuário\".\n(3) Ativar a jogabilidade do evento \"Bondade dos Cidadãos\".\n\n<Title:Bondade dos Cidadãos>\n1. Após ativar a ressonância \"Um Caminho Fácil\", você receberá automaticamente 60 \"Cupons de Venda\" por hora, com um máximo de armazenamento de 25 horas.\n2. Após ativar a ressonância \"Penitência, Penitência\", você receberá automaticamente 1800 \"Vouchers de Rosa\" por hora.\n\n<Title:Leilão do Santuário>\n1. Existem três lojas no \"Leilão do Santuário\", com os seguintes horários de abertura:\n· Loja da Sra. Gray: abre às 9h do dia 24 de março.\n· Leilão Mágico do Grande João: abre às 9h do dia 27 de março.\n· Leilão Especial do Smith: abre às 9h do dia 30 de março.\n2. Cada troca consome 750 \"Cupons de Venda\", aleatoriamente obtendo recompensas de cinco itens dentre os disponíveis na loja.\n3. Os itens recompensados em cada loja são divididos em duas categorias: \"Itens Especiais\" e \"Itens Normais\". Ao reiniciar, a quantidade restante dos Itens Especiais será redefinida para o limite máximo. As regras específicas são as seguintes:\n(1) Primeiras 2 reinicializações: quando não houver mais Itens Especiais disponíveis, o Guardião poderá escolher reiniciar, o que redefinirá a quantidade restante dos Itens Especiais e Normais para o limite máximo; ou pode continuar trocando, e quando também não houver mais Itens Normais disponíveis, será necessário reiniciar para continuar trocando.\n(2) A partir da 3ª reinicialização: só será possível reiniciar quando não houver mais Itens Normais disponíveis, e a reinicialização redefinirá a quantidade restante dos Itens Normais para o limite máximo, enquanto os Itens Especiais não serão mais reiniciados.\n4. Após as 9h (GMT+8) do dia 14 de abril, os \"Cupons de Venda\" restantes não trocados serão convertidos em \"Vouchers de Rosa*40\" na proporção de 1 por cada, por favor, lembre-se de verificar seu e-mail.\n\n<Title:Registro de Operações>\n1. Durante o evento, o \"Registro de Operações: Cor da Sangue\" estará disponível gratuitamente.\n2. Após o término do evento, o progresso de investigação do \"Registro de Operações: Cor da Sangue\" será mantido. Se você não desbloqueou o \"Registro de Operações: Cor da Sangue\" durante o evento, ainda poderá desbloqueá-lo após o término consumindo 7 \"Pontos de Realidade\".\n3. Independentemente de estar ou não durante o evento, ao concluir o \"Registro de Operações: Cor da Sangue\", você poderá obter o \"Sinal: Milagre Divino\".\n\n<Title:Compensação de Reedição>\n1. Os Guardiões que já desbloquearam o \"Registro de Operações: Cor da Sangue\" anteriormente receberão uma compensação de 700 \"Cupons de Venda\" ao desbloqueá-lo novamente durante esta reedição.\n2. Os Guardiões que já obtiveram anteriormente o avatar exclusivo do evento \"Em Nome da Chave de Prata: Salvador\", ao obtê-lo novamente, ele será automaticamente convertido em 1 \"Convite do Invisível\".\n3. Os Guardiões que já obtiveram anteriormente o material de ativação da ressonância \"Coração Arrependido\", ao obter 1 \"Coração Arrependido\" extra adicional, ele será automaticamente convertido em \"Vouchers de Rosa*5000\".\n"
  },
  Activity_67726_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_67727_ActivityName = {
    Text = "Ondas de Desejo·clon"
  },
  Activity_67727_ActivityPlot = {
    Text = "Sonhos são a revelação de desejos submersos. Aqueles que neles permanecem serão enredados pelas marés de desejo, tornando-se apóstolos da luxúria—a menos que..."
  },
  Activity_67727_ActivityStageEndContent = {
    Text = "O evento foi Concluído. Atualmente, apenas \"Desejo Corrupto\" está disponível."
  },
  Activity_67727_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\n1. Durante o evento, os Guardiões do segredo podem coletar a moeda do evento \"A Semente da Mãe\" por meio do modo por tempo limitado \"Desejo caótico\" e de \"Recompensas de Conquista\". \"A Semente da Mãe\" pode ser trocada por recompensas no \"Desejo de Reprodução\", incluindo a Roda do destino SR exclusiva do evento \"Beijo Ardente de Despedida\", Núcleo de Lumen, Núcleo Imaculado, Fragmentos de Pedra Sábia, Cristal de Mimese, etc.\n2. Durante o evento, o requisito de participação para \"Frenesi de Reprodução\" é reduzido para a conclusão de \"Operação de investigação\" 2-9 Normal. O requisito de Taxa de Sincronização para Corpos Despertos não é necessário para desbloquear o \"Evento Frenesi de Reprodução\". Além disso, a quantidade necessária de \"Ponto de partida real\" foi reduzida para apenas 1!\n3. A chegada de um poder misterioso parece ajudar você a formar laços mais profundos com os Corpos Despertos. Durante o evento, a Taxa de Sincronização obtida por todos os meios é dobrada!\n\n<Title:Desejo caótico>\n1. \"Desejo caótico\" inclui 10 fases de materiais que não requerem exploração, apenas batalha, com 1 fase sendo desbloqueada a cada dia.\n2. Nessas fases de materiais, você Despertará diretamente todos os Corpos Despertos e obterá Criações predefinidas. Além disso, após 6 rodadas, você receberá a ajuda de Thais uma vez.\n3. Cada desafio consumirá 120 Lingfétide, e desafios concluídos com sucesso concederão materiais de aprimoramento e moeda do evento.\n4. Após concluir uma fase, a função \"Reproduzir\" dessa fase é desbloqueada. Observação: usar a função \"Reproduzir\" não concederá Taxa de Sincronização.\n5. Você pode usar o suporte dos Ex-Alunos para ajudar a concluir as fases com mais facilidade.\n\n<Title:Bônus de Ganância>\n1. Guardiões do segredo que possuírem Corpos Despertos ou Rodas do destino específicos (não é obrigatório em batalha) podem receber um bônus adicional de drop de \"A Semente da Mãe\" nas recompensas de fase de \"Desejo caótico\" (incluindo Reproduzir). Os aprimoramentos específicos são os seguintes:\nCorpo Desperto \"Thais\": Despertar Espiritual 0/1/2/3 ou superior, aumento de 20%/30%/40%/50%\nSSR Roda do destino \"Nutrição Misericordiosa\": Posição sobreposta 0/1/2/3 ou superior, aumento de 20%/30%/40%/50%\nSR Roda do destino \"Beijo Ardente de Despedida\": Posição sobreposta 0/1/2/3 ou superior, aumento de 20%/30%/40%/50%\n2. O \"Bônus de Ganância\" de diferentes Corpos Despertos ou Rodas do destino é calculado de forma cumulativa.\n3. Especificamente, as recompensas de primeiro desafio na dificuldade de loucura não são afetadas pelo bônus acima.\n\n<Title:Desejo de Reprodução>\n1. Cada \"Troca de Sementes\" consumirá 1000 \"A Semente da Mãe\", obtendo aleatoriamente cinco recompensas de itens de \"Desejo de Reprodução\".\n3. As recompensas de itens em \"Desejo de Reprodução\" são divididas em \"Item Especial\" e \"Item comum\". Ao redefinir, a quantidade restante de recompensas de Itens Especiais pode ser redefinida ao limite, com as regras específicas sendo:\n(1) Nas 4 primeiras redefinições: quando não houver mais \"Item Especial\", o Guardião do segredo pode optar por redefinir. A redefinição restaurará a quantidade restante de \"Item Especial\" e \"Item comum\" ao limite. Você também pode optar por continuar trocando. Quando também não houver mais \"Item comum\", será necessário redefinir para continuar trocando.\n(2) A partir da 5ª redefinição: a redefinição só poderá ocorrer quando não houver mais \"Item comum\". A redefinição restaurará a quantidade restante de \"Item comum\" ao limite, enquanto \"Item Especial\" não será mais redefinido.\n\n<Title:Duração do Evento>\n1. De 16 de dezembro, às 9:00, a 30 de dezembro, às 9:00 (GMT+8), todo o conteúdo na visão geral do evento estará disponível para participação.\n2. De 30 de dezembro, às 9:00, a 6 de janeiro, às 9:00 (GMT+8), apenas \"Desejo de Reprodução\" e \"Recompensas de Conquista\" permanecerão; todos os outros conteúdos serão encerrados e não poderão ser acessados.\n3. Após 6 de janeiro, às 9:00 (GMT+8), quaisquer unidades restantes não trocadas de \"A Semente da Mãe\" serão recolhidas a uma taxa de conversão de \"Cupom de ouro rosa*40\" por semente. Guardiões do segredo, por favor, verifiquem seu correio."
  },
  Activity_67727_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_67728_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_67729_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_67731_ActivityName = {
    Text = "Festa em chamas: Reedição"
  },
  Activity_67731_ActivityPlot = {
    Text = "Isalrauh, a cidade no lago, supostamente é a terra natal de wanda.\nDesta vez você passará pela porta do sonho e chegará àquela antiga torre repleta de línguas de sino"
  },
  Activity_67731_ActivityStageEndContent = {
    Text = "O evento terminou, atualmente só é possível participar do\"Baú do tesouro de wanda\""
  },
  Activity_67731_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\n1. Durante o evento, os Guardiões do segredo podem coletar as moedas do evento \"Canela Primitiva\", \"Amónito de folhas arredondadas\" e \"Ruínas Espirais\" através da jogabilidade por tempo limitado \"Festa em chamas\" e \"Recompensas de Conquistas\". Essas moedas podem ser usadas n\"A Caixa de Tesouros Exóticos de Wanda\" para comprar itens, incluindo a Roda do destino SR exclusiva do evento \"O olhar de Isarau\", Núcleo de Lumen, Núcleo Imaculado, etc.\n2. Durante o evento, \"Navegação na consciência: Festa em chamas\" terá acesso gratuito por tempo limitado, e concluir as conquistas do evento concede o avatar exclusivo do evento \"Por nome da Chave de Prata: Wanda\"!\n\n<Title:Horário do Evento>\n1. Das 9h de 23 de setembro às 9h de 7 de outubro (GMT+8), toda a jogabilidade do evento estará disponível.\n2. Das 9h de 7 de outubro às 9h de 14 de outubro (GMT+8), apenas \"A Caixa de Tesouros Exóticos de Wanda\" e as recompensas de conquistas estarão acessíveis.\n\n<Title:Cidade no lago>\n1. Existem 7 fases em \"Cidade no lago\", desbloqueando uma automaticamente a cada dia.\n2. Cada desafio consome 120 de Lingfétide, e desafios bem-sucedidos concedem moedas do evento.\n3. Após concluir uma fase, a função \"Reproduzir\" dessa fase é desbloqueada. Observação: usar \"Reproduzir\" não concederá Taxa de Sincronização.\n4. Você pode usar o suporte de Ex-Alunos e a \"Ressonância: Ordem secreta\" para ajudar a concluir as fases com mais facilidade.\n\n<Title:Bônus Precioso>\n1. Possuir Corpos Despertos ou Rodas do destino específicos (não é necessário usá-los em batalha) concede drops adicionais de moedas do evento nas fases de \"Cidade no lago\", com os seguintes bônus específicos:\nCorpo Desperto \"Wanda\": níveis de Despertar Espiritual 0/1/2/3+, bônus de 20%/30%/40%/50%.\nRoda do destino SSR \"Decreto da Rainha\": níveis de Posição sobreposta 0/1/2/3+, bônus de 20%/30%/40%/50%.\nRoda do destino SR \"O olhar de Isarau\": níveis de Posição sobreposta 0/1/2/3+, bônus de 20%/30%/40%/50%.\n2. Os \"Bônus Preciosos\" de diferentes Corpos Despertos ou Rodas do destino acumulam-se nos cálculos.\n3. Observação: a recompensa de primeira conclusão na dificuldade Loucura não é afetada pelos Bônus Preciosos.\n\n<Title:Ressonância: Ordem secreta>\n1. Os Guardiões do segredo podem obter \"Coração do prazer\" ao concluir conquistas do evento.\n2. Usar o \"Coração do prazer\" ativa a \"Ressonância: Ordem secreta\", tornando os Guardiões do segredo mais fortes e concedendo moedas de evento adicionais na \"Cidade no lago\".\n\n<Title:Navegação na consciência>\n1. Durante o evento, \"Festa em chamas\" poderá ser desbloqueada gratuitamente.\n2. Após o evento, o progresso em \"Festa em chamas\" será mantido, e os eventos de operação de investigação inacabados ainda fornecerão as mesmas recompensas. Se \"Festa em chamas\" não for desbloqueada durante o evento, poderá ser acessada posteriormente consumindo 3 \"Ponto de partida real\".\n3. A conclusão de \"Festa em chamas\" concede a \"Ordem de chave: Festim Podre\", independentemente do período do evento.\n\n<Title:Compensação da Atividade Despertar Reedição>\n1. Os Guardiões do segredo que já haviam desbloqueado anteriormente \"Navegação na consciência: Festa em chamas\" receberão 300 de \"Canela Primitiva\" como compensação se desbloquearem novamente durante esta reedição.\n2. Para o avatar exclusivo do evento obtido anteriormente \"Por nome da Chave de Prata: Wanda\", duplicatas serão convertidas em 2000 de \"Canela Primitiva\".\n3. Para o material de ativação de ressonância obtido anteriormente \"Coração do prazer\", cada unidade excedente será convertida em 5000 de \"Cupom de ouro rosa\"."
  },
  Activity_67731_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_67732_ActivityName = {
    Text = "Manual do Detetive·Recuperação"
  },
  Activity_67732_ActivityPlot = {
    Text = "Um manual comum.\nRegistra as experiências de um detetive ao longo dos anos.\nEsperamos que inspire jovens aspirantes a detetive"
  },
  Activity_67732_ActivityStageEndContent = {
    Text = "O evento terminou, atualmente só é possível participar do\"Clube da boa sorte\""
  },
  Activity_67732_ActivityTips = {
    Text = "<Title:Introdução do Evento>\n1. Durante o evento, os Guardiões do Segredo podem coletar a moeda do evento \"Ficha decisiva\" através das jogabilidades limitadas \"Lenda da noite lunar\" e \"Recompensa de conquista\". As \"Fichas decisivas\" podem ser trocadas por recompensas generosas no \"Clube da Sorte\", incluindo a roda do destino SR exclusiva do evento \"Roulette do Destino\", \"Núcleo Imaculado\", \"Núcleo de Lumen\", \"Fragmentos de Pedra Sábia\", \"Cristal de Mimese\", entre outros.\n2. Durante o evento, completar as missões da \"Recompensa de conquista\" pode resultar em um avatar exclusivo do evento \"Por nome da Chave de Prata: Leik\", a roda do destino SR \"Roulette do Destino\", núcleos de prata e uma grande quantidade de moeda do evento \"Ficha decisiva\".\n3. Durante o evento, \"Registro da força-tarefa: Boa caça!\" estará aberto gratuitamente.\n\n<Title:Tempo do Evento>\n1. De 12 de agosto às 9:00 até 26 de agosto às 9:00 (GMT+8), todo o conteúdo do evento estará disponível para participação.\n2. De 26 de agosto às 9:00 até 2 de setembro às 9:00 (GMT+8), apenas o \"Clube da Sorte\" e a \"Recompensa de conquista\" estarão disponíveis, todo o restante estará encerrado e não poderá ser participado.\n\n<Title:Lenda da Noite Lunar>\n1. A \"Lenda da noite lunar\" contém 9 fases, uma nova fase será aberta automaticamente a cada dia.\n2. Cada desafio consumirá \"Lingfétide\" × 120. Ao desafiar diferentes fases, além de obter diferentes materiais, também receberá a moeda do evento \"Ficha decisiva\".\n3. As fases do evento consistem em combate direto, e podem ser reproduzidas após a conclusão! Cada \"Reprodução\" consumirá \"Lingfétide\" × 120.\n4. Atenção: ao usar a função \"Reproduzir\", não será possível obter a Taxa de Sincronização.\n\n<Title:Aumento de Fichas>\n1. Os Guardiões do Segredo que possuírem corpos despertos ou rodas do destino específicas (não é necessário que estejam em batalha) poderão obter um aumento extra nas \"Fichas decisivas\" das recompensas das fases da \"Lenda da noite lunar\" (incluindo reproduções), com os seguintes aumentos: \n· Corpo Desperto \"Leik\": Despertar 0/1/2/3 ou superior, aumento de 20%/30%/40%/50%\n· Roda do destino SSR \"Hora da Fortuna\": Posição sobreposta 0/1/2/3 ou superior, aumento de 20%/30%/40%/50%\n· Roda do destino SR \"Roulette do Destino\": Posição sobreposta 0/1/2/3 ou superior, aumento de 20%/30%/40%/50%\n2. O \"aumento de fichas\" de diferentes corpos despertos ou rodas do destino será contabilizado de forma acumulativa.\n3. Especialmente, as recompensas do desafio de primeira passagem na dificuldade de loucura não serão afetadas pelo \"aumento de fichas\".\n\n<Title:Clube da Sorte>\n1. O \"Clube da Sorte\" estará aberto apenas de 12 de agosto às 9:00 até 2 de setembro às 9:00 (GMT+8).\n2. Após 2 de setembro às 9:00 (GMT+8), as \"Fichas decisivas\" não trocadas serão recuperadas a uma taxa de 40 \"Cupom de ouro rosa\" por ficha. Os Guardiões do Segredo devem verificar seus e-mails.\n\n<Title:Registro da Força-Tarefa>\n1. Em \"Registro da força-tarefa: Boa caça!\", os Guardiões do Segredo usarão uma formação especial que inclui o personagem predefinido \"Leik\" para desafios.\n2. Completar \"Registro da força-tarefa: Boa caça!\" concederá uma nova Ordem de chave \"Ordem de chave: Um tiro\"."
  },
  Activity_67732_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_67733_ActivityName = {
    Text = "Sacrifício do Abismo·Reprodução"
  },
  Activity_67733_ActivityPlot = {
    Text = "No reflexo do mar profundo, o sonho do rei se dissipa, o reino dos deuses apodrece.\nEla vem dos sonhos antigos, entra nas ruínas do futuro.\nEla pergunta ao abismo, o abismo permanece em silêncio.\nEla oferece ao abismo, e a resposta é ela mesma"
  },
  Activity_67733_ActivityStageEndContent = {
    Text = "Evento encerrado, apenas disponível para \"Resposta do Abismo\""
  },
  Activity_67733_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\n1. Durante o período do evento, os Guardiões do segredo podem coletar moedas do evento através das jogabilidades por tempo limitado \"Nascimento do Reino Divino\", \"O decreto do rei\" e das \"Recompensas de Conquistas\". A moeda do evento pode ser usada em \"Resposta do Abismo\" para oferendas e obtenção de recompensas de itens, incluindo a Roda do destino SR por tempo limitado \"O Chamado do Mar Profundo\", Pedra Filosofal, Núcleo Imaculado, Núcleo do Vazio e muito mais.\n2. Durante o evento, \"Visão de Sonhos Estranhos: Profanação\" estará disponível gratuitamente. Concluir as conquistas do evento também concederá o avatar por tempo limitado \"Por nome da Chave de Prata: Miryam\"!\n\n<Title:Horário do Evento>\n1. De 28 de julho, às 9:00, a 18 de agosto, às 9:00 (GMT+8), todo o conteúdo do evento estará disponível para participação.\n2. De 18 de agosto, às 9:00, a 25 de agosto, às 9:00 (GMT+8), apenas \"Resposta do Abismo\" e as \"Recompensas de Conquistas\" permanecerão; outros conteúdos terão terminado e não poderão ser acessados.\n\n<Title: Nascimento do Reino Divino>\n1. \"Nascimento do Reino Divino\" consiste em 5 fases, com 1 fase abrindo automaticamente a cada 2 dias.\n2. Cada desafio consumirá 120 Lingfétide, e desafios bem-sucedidos concederão moedas do evento.\n3. Após concluir uma fase, o recurso \"Reproduzir\" dessa fase será desbloqueado. Atenção: usar o recurso \"Reproduzir\" não concederá Taxa de Sincronização.\n4. Você pode usar o suporte da Associação de Ex-Alunos e a \"Ressonância: Sacrifício Abissal\" para ajudá-lo a concluir as fases com mais facilidade.\n\n<Title: Bênção do Sacrifício>\n1. Guardiões do segredo com Corpos Despertos ou Rodas do destino específicos (não é necessário que estejam na equipe) podem ganhar bônus de obtenção extras de \"Lágrimas do Sacerdote\", \"Sangue do adorador\" e \"Medula do Sacrificador\" nas recompensas de tarefas de fase de \"Nascimento do Reino Divino\" (incluindo Reproduzir), com os seguintes bônus:\nCorpo Desperto \"Miryam\": Despertar Espiritual 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\nRoda do destino SSR \"Poder do piedoso\": Posição sobreposta 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\nRoda do destino SR \"O Chamado do Mar Profundo\": Posição sobreposta 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\n2. A \"Bênção do Sacrifício\" de diferentes Corpos Despertos ou Rodas do destino será calculada de forma cumulativa.\n3. Notavelmente, a recompensa do primeiro desafio concluído para a dificuldade de loucura não será afetada pela \"Bênção do Sacrifício\".\n\n<Title:Ressonância: Sacrifício Abissal>\n1. Os Guardiões do segredo podem obter \"Coração da Devoção\" ao concluir conquistas do evento.\n2. Consumir \"Coração da Devoção\" ativa a \"Ressonância: Sacrifício Abissal\", concedendo os seguintes bônus:\n(1) Torna os Guardiões do segredo mais fortes na jogabilidade do evento \"Nascimento do Reino Divino\", facilitando os desafios.\n(2) Aumenta a moeda do evento obtida após concluir os desafios de \"Nascimento do Reino Divino\".\n(3) Ativa a jogabilidade do evento \"O decreto do rei\".\n\n<Title: O decreto do rei>\nApós ativar a ressonância \"Prova de sacrifício\", você receberá automaticamente 60 \"Lágrimas do Sacerdote\" por hora, com um limite máximo de armazenamento de 25 horas.\n\n<Title: Resposta do Abismo>\n1. \"Resposta do Abismo\" possui três altares, com os seguintes horários de abertura:\n\"Altar das Lágrimas\": 28 de julho, 9:00 ~ 25 de agosto, 9:00.\n\"Altar do Sangue\": 30 de julho, 9:00 ~ 25 de agosto, 9:00.\n\"Altar das Almas\": 1 de agosto, 9:00 ~ 25 de agosto, 9:00.\n2. Cada oferenda consumirá 1.000 \"Lágrimas do Sacerdote\"/\"Sangue do adorador\"/\"Medula do Sacrificador\", concedendo aleatoriamente cinco recompensas de itens do altar.\n3. As recompensas de itens de cada altar são categorizadas como \"Item Especial\" e \"Item comum\". Ao redefinir, você pode redefinir a quantidade restante das recompensas de itens designados ao limite máximo, com as seguintes regras específicas:\n(1) Para as 2 primeiras redefinições: quando o \"Item Especial\" não tiver quantidade restante, os Guardiões do segredo podem optar por redefinir, o que redefinirá as quantidades restantes de \"Item Especial\" e \"Item comum\" ao limite máximo; também podem optar por continuar oferecendo itens. Quando o \"Item comum\" também não tiver quantidade restante, uma redefinição será necessária para continuar oferecendo itens.\n(2) A partir da 3ª redefinição: uma redefinição só pode ser realizada quando o \"Item comum\" não tiver quantidade restante, o que redefinirá a quantidade restante de \"Item comum\" ao limite máximo, e o \"Item Especial\" não será mais redefinido.\n\n<Title: Visão de Sonhos Estranhos>\n1. Durante o evento, \"Visão de Sonhos Estranhos: Profanação\" estará disponível gratuitamente.\n2. Após o término do evento, o progresso de investigação de \"Visão de Sonhos Estranhos: Profanação\" será mantido. Se \"Visão de Sonhos Estranhos: Profanação\" não tiver sido desbloqueado durante o evento, ele ainda poderá ser desbloqueado após o evento consumindo \"Ponto de partida real\" *7.\n3. Independentemente de ser durante o evento ou não, concluir \"Visão de Sonhos Estranhos: Profanação\" concederá \"Ordem de chave: Festa do Mar\".\n\n<Title:Compensação de Reedição>\n1. Guardiões do segredo que já haviam desbloqueado \"Visão de Sonhos Estranhos: Profanação\" receberão uma compensação de \"Lágrimas do Sacerdote\" *700 ao desbloqueá-lo novamente durante esta reedição do evento.\n2. Para os Guardiões do segredo que já haviam obtido o avatar por tempo limitado \"Por nome da Chave de Prata: Miryam\", ao obtê-lo novamente, ele será convertido automaticamente em \"Convite do invisível\" *1.\n3. Para os Guardiões do segredo que já haviam obtido o material de ativação de ressonância \"Coração da Devoção\", cada \"Coração da Devoção\" adicional será convertido automaticamente em \"Cupom de ouro rosa\" *5000.\n"
  },
  Activity_67733_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_67734_ActivityName = {
    Text = "Sinfonia invisível·reprodução"
  },
  Activity_67734_ActivityPlot = {
    Text = "A sinfonia é uma arte de tecer, onde as trajetórias dos instrumentos se entrelaçam.\nEm sua teia, cada nota tem seu papel.\nOuça, uma sinfonia magnífica está prestes a começar"
  },
  Activity_67734_ActivityStageEndContent = {
    Text = "Evento encerrado, apenas disponível para \"Palácio do Sono\""
  },
  Activity_67734_ActivityTips = {
    Text = "<Title:Introdução do Evento>\n1. Durante o evento, os Guardiões do Segredo podem coletar a moeda do evento \"Canto heroico\" através das mecânicas limitadas \"Som tonante\" e \"Recompensa de conquista\". \"Canto heroico\" pode ser trocado por recompensas valiosas no \"Palácio do Sono\", incluindo a roda SR limitada do evento \"Apresentação que Nunca Para\", \"Núcleo Imaculado\", \"Núcleo de Lumen\", \"Fragmentos de Pedra Sábia\", \"Cristal de Mimese\", entre outros.\n2. Durante o evento, completar as missões da \"Recompensa de conquista\" pode resultar em um avatar limitado do evento \"Por nome da Chave de Prata: Hameln\", a roda SR limitada do evento \"Apresentação que Nunca Para\", núcleos de prata e uma grande quantidade da moeda do evento \"Canto heroico\".\n\n<Title:Tempo do Evento>\n1. De 9 de setembro às 9:00 até 23 de setembro às 9:00 (GMT+8), todos os conteúdos do evento estarão disponíveis para participação.\n2. De 23 de setembro às 9:00 até 30 de setembro às 9:00 (GMT+8), apenas o \"Palácio do Sono\" e \"Recompensa de conquista\" estarão disponíveis, todos os outros conteúdos terão terminado e não poderão ser participados.\n\n<Title: Som Tonante>\n1. \"Som tonante\" contém 9 fases, que são liberadas automaticamente uma por dia.\n2. Cada desafio consumirá \"Lingfétide\" × 120. Ao desafiar diferentes fases, além de obter diferentes materiais, também receberá a moeda do evento \"Canto heroico\".\n3. As fases deste evento são de combate direto, e podem ser reproduzidas após a conclusão! Cada \"Reprodução\" consome \"Lingfétide\" × 120.\n4. Atenção: ao usar a função \"Reprodução\", a taxa de sincronização não será obtida.\n\n<Title: Bônus do Canto>\n1. Os Guardiões do Segredo que possuírem corpos despertos ou rodas específicas (não é necessário que estejam em campo) podem obter um bônus extra na recompensa da moeda \"Canto heroico\" nas missões da fase \"Som tonante\" (incluindo reprodução), os bônus específicos são os seguintes:\n· Corpo Desperto \"Hameln\": Despertar 0/1/2/3 ou mais, bônus de 20%/30%/40%/50%\n· Roda SSR \"Réquiem Eterno\": Posição sobreposta 0/1/2/3 ou mais, bônus de 20%/30%/40%/50%\n· Roda SR \"Apresentação que Nunca Para\": Posição sobreposta 0/1/2/3 ou mais, bônus de 20%/30%/40%/50%\n2. Os \"Bônus do Canto\" de diferentes corpos despertos ou rodas são acumulativos.\n3. Especialmente, a recompensa do primeiro desafio na dificuldade de loucura não será afetada pelo \"Bônus do Canto\".\n\n<Title: Palácio do Sono>\n1. O \"Palácio do Sono\" estará aberto apenas de 9 de setembro às 9:00 até 30 de setembro às 9:00 (GMT+8).\n2. Após 30 de setembro às 9:00 (GMT+8), os \"Cantos heroicos\" restantes não trocados serão recuperados na proporção de 40 \"Cupons de ouro rosa\" por cada unidade, por favor, os Guardiões do Segredo devem verificar seus e-mails."
  },
  Activity_67734_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_67735_ActivityName = {
    Text = "Ondas de Desejo·clon"
  },
  Activity_67735_ActivityPlot = {
    Text = "Sonhos são a revelação de desejos submersos. Aqueles que neles permanecem serão enredados pelas marés de desejo, tornando-se apóstolos da luxúria—a menos que..."
  },
  Activity_67735_ActivityStageEndContent = {
    Text = "O evento foi Concluído. Atualmente, apenas \"Desejo Corrupto\" está disponível."
  },
  Activity_67735_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\n1. Durante o evento, os Guardiões do segredo podem coletar a moeda do evento \"Núcleo de Abundância\" através da jogabilidade por tempo limitado \"Desejo caótico\" e das \"Recompensas de Conquista\". O \"Núcleo de Abundância\" pode ser trocado por recompensas em \"Desejo Corrupto\", incluindo a Roda do destino SR exclusiva do evento \"Beijo Ardente de Despedida\", Núcleo de Lumen, Núcleo Imaculado, Fragmentos de Pedra Sábia, Cristal de Mimese, entre outros. \n2. Durante o evento, os requisitos de participação para \"Frenesi de Reprodução\" foram reduzidos para a conclusão de Trama Principal: 1-2: Normal, e o requisito de Taxa de Sincronização do Corpo Desperto não é necessário para desbloquear o \"Evento de Frenesi de Reprodução\". Além disso, a quantidade necessária de \"Ponto de partida real\" foi reduzida para 1! \n3. Uma força misteriosa parece ajudar você a estabelecer uma conexão mais profunda com os Corpos Despertos, dobrando a Taxa de Sincronização obtida por todos os meios durante o evento! \n\n<Title:Desejo caótico>\n1. \"Desejo caótico\" consiste em 10 fases de materiais que não requerem exploração e trazem combate direto, abrindo uma fase por dia. \n2. Nessas fases de materiais, todos os Corpos Despertos estarão despertados e equipados com Criações predefinidas. Além disso, após 6 turnos, você receberá a ajuda de Thais uma vez. \n3. Cada desafio consumirá 120 de Lingfétide, e os desafios concluídos com sucesso concederão materiais e moeda do evento. \n4. Após concluir uma fase, a função \"Reproduzir\" dessa fase será desbloqueada. Atenção: usar a função \"Reproduzir\" não concederá Taxa de Sincronização. \n5. Você pode usar Suporte para ajudar a passar das fases com mais facilidade. \n\n<Title:Bônus de ganância>\n1. Guardiões do segredo com Corpos Despertos ou Rodas do destino específicos (não é necessário mobilizá-los) podem receber bônus de drop adicionais para \"Núcleo de Abundância\" nas recompensas de tarefas de fase de \"Desejo caótico\" (incluindo reproduzir), com os seguintes bônus específicos: \nCorpo Desperto \"Thais\": Despertar Espiritual 0/1/2/3 ou superior, bônus de 20%/30%/40%/50% \nRoda do destino SSR \"Nutrição Misericordiosa\": Posição sobreposta 0/1/2/3 ou superior, bônus de 20%/30%/40%/50% \nRoda do destino SR \"Beijo Ardente de Despedida\": Posição sobreposta 0/1/2/3 ou superior, bônus de 20%/30%/40%/50% \n2. Os \"Bônus de ganância\" de diferentes Corpos Despertos ou Rodas do destino são calculados de forma cumulativa. \n3. Vale ressaltar que as recompensas de desafio de primeira conclusão na dificuldade de loucura não serão afetadas pelos bônus acima. \n\n<Title:Desejo Corrupto>\n1. Cada \"Intercâmbio de Núcleos de Semente\" consumirá 750 de \"Núcleo de Abundância\" e concederá aleatoriamente cinco recompensas de itens de \"Desejo Corrupto\". \n3. As recompensas de itens de \"Desejo Corrupto\" são divididas em \"Item Especial\" e \"Item comum\". Ao redefinir, a quantidade restante das recompensas de itens especiais pode ser redefinida ao limite, de acordo com as seguintes regras: \n(1) Para as primeiras 4 redefinições: Quando não restarem mais \"Itens Especiais\", os Guardiões do segredo podem optar por redefinir, o que restaurará as quantidades restantes de \"Item Especial\" e \"Item comum\" ao limite. Eles também podem optar por continuar trocando; quando não restarem mais \"Itens comuns\", uma redefinição deverá ser realizada para continuar trocando. \n(2) Da 5ª redefinição em diante: Uma redefinição só poderá ser realizada quando não houver mais \"Itens comuns\" restantes, o que redefinirá as quantidades restantes de \"Item comum\" ao limite; os \"Itens Especiais\" não serão redefinidos. \n\n<Title:Duração do Evento>\n1. 15 de dezembro às 9:00 – 29 de dezembro às 9:00 (GMT+8), todo o conteúdo da visão geral do evento estará acessível. \n2. 29 de dezembro às 9:00 – 5 de janeiro às 9:00 (GMT+8), apenas \"Desejo Corrupto\" e \"Recompensas de Conquista\" permanecerão, e os demais conteúdos não estarão mais disponíveis para participação. \n3. Após 5 de janeiro às 9:00 (GMT+8), qualquer \"Núcleo de Abundância\" não trocado será convertido a uma taxa de \"Cupom de ouro rosa *40\" por troca; consulte seus e-mails para notificações."
  },
  Activity_67735_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_67736_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_67737_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_67738_ActivityName = {
    Text = "Atividade de Taxa de Sincronização em Dobro"
  },
  Activity_67739_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_67741_ActivityName = {
    Text = "A magia da história · Recriação"
  },
  Activity_67741_ActivityPlot = {
    Text = "As tarefas atribuídas por Boneca nunca são simples. \nMesmo com várias lembranças para todos se \"divertirem\", como os guardiões poderiam não ficar assustados ao levar um grupo de despertadores pela primeira vez? \nMas, não se esqueça de \"divertir-se\""
  },
  Activity_67741_ActivityStageEndContent = {
    Text = "O evento terminou, atualmente só é possível participar da\"Loja de script mágico\""
  },
  Activity_67741_ActivityTips = {
    Text = "<Title:Apresentação da Atividade>\n1. A atividade de jogabilidade \"A Magia da História\" será temporariamente reaberta, e os guardiões poderão obter novamente a Roda do destino limitada da atividade \"Mágica 35mm\" e o avatar limitado \"Em Nome da Chave de Prata: Lily\" por meio da \"Loja de roteiros mágicos\" e das \"Recompensas de Conquistas\"!\n2. Durante a atividade, o \"Registro Especial: A Magia da História\" será desbloqueado gratuitamente por tempo limitado.\n\n<Title:Enigmas do Roteiro>\n1. \"Enigmas do Roteiro\" contém 9 estágios de materiais, 1 estágio será automaticamente aberto por dia.\n2. Cada desafio consome 120 pontos de encefalina, ao ter sucesso no desafio você receberá moedas da atividade.\n3. Após concluir o estágio, a função \"Recriar\" deste estágio será desbloqueada. Por favor, note: ao usar a função \"Recriar\", não será possível obter taxa de sincronização.\n4. Você pode usar o auxílio do Alumni e do \"Resonância: Valor de Fase do Diretor\" para ajudá-lo a passar pelos estágios mais facilmente.\n\n<Title:Inspiração Adicional>\n1. Quando o guardião possuir Corpos Despertos ou Rodas do destino específicas (não é necessário equipá-los), poderá obter bônus adicionais de queda de \"Inspiração Errante\" nas recompensas das missões dos estágios de \"Enigmas do Roteiro\" (incluindo recriação), os bônus específicos são os seguintes:\n· Corpo Desperto \"Lily\": Despertar Espiritual 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\n· Roda do destino SSR \"Graça Através da Dor\": Nível de empilhamento 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\n· Roda do destino SR \"Mágica 35mm\": Nível de empilhamento 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\n2. Os bônus de \"Inspiração Adicional\" de diferentes Corpos Despertos ou Rodas do destino são acumulativos.\n3. Especialmente, as recompensas da primeira conclusão em dificuldade Loucura não serão afetadas pelos bônus acima.\n\n<Title:Resonância: Valor de Fase do Diretor>\n1. Os guardiões podem obter \"Coração da interpretação\" ao completar conquistas da atividade.\n2. Ao consumir \"Coração da interpretação\", ative a \"Resonância: Valor de Fase do Diretor\", isso deixará o guardião mais forte nas mecânicas da atividade \"Enigmas do Roteiro\" e \"Registro Especial: A Magia da História\".\n\n<Title:Compensação de Reedição>\n1. Os guardiões que já tenham desbloqueado o \"Registro Especial: A Magia da História\" anteriormente receberão uma compensação de \"Inspiração Errante\" *700 ao re-desbloqueá-lo durante esta reedição da atividade.\nOs guardiões que já tenham obtido anteriormente o avatar limitado da atividade \"Em Nome da Chave de Prata: Lily\" terão cada obtenção subsequente automaticamente convertida em \"Inspiração Errante\" *2000.\nOs guardiões que já tenham obtido materiais de ativação de resonância \"Coração da interpretação\" terão cada \"Coração da interpretação\" adicional obtido automaticamente convertido em \"Cupom de ouro rosa\" *5000.\n\n<Title:Tempo da Atividade>\n1. 13 de janeiro 9:00 - 27 de janeiro 9:00 (GMT+8), todo o conteúdo mencionado na apresentação da atividade estará disponível.\n2. 27 de janeiro 9:00 - 3 de fevereiro 9:00 (GMT+8), apenas a \"Loja de roteiros mágicos\" e as \"Recompensas de Conquistas\" permanecerão, o restante do conteúdo será encerrado e não estará mais disponível.\n3. Após 3 de fevereiro 9:00 (GMT+8), as \"Inspirações Errantes\" restantes que não forem resgatadas serão recuperadas na proporção de 40 \"Cupom de ouro rosa\" por cada unidade, por favor, os guardiões fiquem atentos para verificar os e-mails."
  },
  Activity_67741_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_67742_ActivityName = {
    Text = "Com o Livro das Rosas - Reedição"
  },
  Activity_67742_ActivityPlot = {
    Text = "Diamantes dourados, pérolas brilhantes... \nInúmeros adornos luxuosos lhe deram uma ilusão de imperatriz \nAgora, ela está determinada a manter essa ilusão para sempre"
  },
  Activity_67742_ActivityStageEndContent = {
    Text = "Evento encerrado, apenas disponível para \"Festival Dourado\""
  },
  Activity_67742_ActivityTips = {
    Text = "<Title:Atividade Introdução>\n1. Durante o evento, o Guardião poderá coletar a moeda da atividade \"Leque de Plumagem Espiritual\" através da jogabilidade limitada \"Memórias da Rosa\" e das \"Recompensas de Conquista\". Com ela, poderá trocar por recompensas generosas em \"Festival Carmesim\", incluindo a Roda do destino SR exclusiva da atividade \"Milhões de Olhares Amorosos\", Núcleo Imaculado, Núcleo de Lumen, Fragmentos de Pedra Sábia e Cristal de Mimese, entre outros.\n2. Durante o evento, ao completar as tarefas de \"Recompensas de Conquista\", você receberá o avatar exclusivo da atividade \"Em Nome da Chave de prata: Sorel\", a Roda do destino SR exclusiva \"Milhões de Olhares Amorosos\", Núcleo de prata e uma grande quantidade da moeda da atividade \"Leque de Plumagem Espiritual\".\n3. Durante o evento, o \"Registro da força-tarefa: Hino à Rosa\" será aberto gratuitamente.\n\n<Title:Memórias da Rosa>\n1. \"Memórias da Rosa\" contém 9 estágios, abrindo automaticamente 1 por dia.\n2. Cada desafio consome 120 pontos de encefalina. Ao desafiar diferentes estágios, além de obter diferentes materiais como recompensa, também receberá a moeda da atividade \"Leque de Plumagem Espiritual\".\n3. Após concluir um estágio, será desbloqueada a função \"Recriação\" deste estágio. Por favor, note: ao usar a função \"Recriação\", não será possível obter taxa de sincronização.\n4. Você pode usar o apoio da Alumni para ajudá-lo a passar os estágios mais facilmente.\n\n<Title:Bônus do Leque>\n1. Se o Guardião possuir Corpos Despertos ou Rodas do destino específicos (não é necessário colocá-los em combate), poderá obter bônus adicionais na quantidade de \"Leques de Plumagem Espiritual\" recebidos nas recompensas das missões dos estágios de \"Memórias da Rosa\" (incluindo a recriação). Os bônus específicos são os seguintes:\nCorpo Desperto \"Sorel\": Despertar Espiritual 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\nRoda do destino SSR \"Em Nome de Rosa\": Nível de Sobreposição 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\nRoda do destino SR \"Milhões de Olhares Amorosos\": Nível de Sobreposição 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\n2. Os bônus de \"Leque\" de diferentes Corpos Despertos ou Rodas do destino são acumulativos.\n3. Especialmente, as recompensas da primeira conclusão em dificuldade Loucura não são afetadas pelos bônus acima.\n\n<Title:Compensação de Reedição>\n1. Durante o evento, os Guardiões do segredo que já tenham desbloqueado anteriormente o \"Registro da força-tarefa: Hino à Rosa\" receberão uma compensação de 700 \"Leques de Plumagem Espiritual\" ao desbloqueá-lo novamente.\nOs Guardiões do segredo que já tenham obtido anteriormente o avatar exclusivo da atividade \"Em Nome da Chave de prata: Sorel\" converterão automaticamente a recompensa em 2000 \"Leques de Plumagem Espiritual\" caso a obtenham novamente.\n\n<Title:Tempo da Atividade>\n1. Das 9:00 de 27 de janeiro até as 9:00 de 10 de fevereiro (GMT+8), todos os conteúdos da atividade estarão disponíveis.\n2. Das 9:00 de 10 de fevereiro até as 9:00 de 17 de fevereiro (GMT+8), apenas estarão disponíveis o \"Festival Carmesim\" e as \"Recompensas de Conquista\", os demais conteúdos estarão encerrados e indisponíveis.\n3. Após as 9:00 de 17 de fevereiro (GMT+8), os \"Leques de Plumagem Espiritual\" restantes que não forem trocados serão recuperados na proporção de 40 \"Cupom de ouro rosa\" por cada unidade. Por favor, fique atento para verificar sua caixa de correio."
  },
  Activity_67742_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_67743_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_67744_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_67744_ActivityPlot = {
    Text = "Senhoras e senhores.\nA noite gentil abriu suas cortinas—preparem sua melhor bebida.\nEsta é uma longa história. Permitam-nos contá-la com calma."
  },
  Activity_67745_ActivityName = {
    Text = "Quando as montanhas nevadas derretem · Recriação"
  },
  Activity_67745_ActivityPlot = {
    Text = "As neves de Elworth nunca derretem, assim como seu ódio.\nQuando as mãos do futuro e do passado se entrelaçam, o guerreiro levantará a espada, lançando um ataque de vingança contra o destino.\nQuando ela enfrenta as ondas negras, você é sua bandeira"
  },
  Activity_67745_ActivityStageEndContent = {
    Text = "Evento encerrado, apenas disponível para \"Boca da Montanha\""
  },
  Activity_67745_ActivityTips = {
    Text = "<Title:Introdução da atividade>\n1, Durante a atividade, os Guardiões podem coletar três tipos de \"Brotinhos\" através do modo de jogo por tempo limitado \"Ambição da Besta\" e das \"Recompensas de Conquista\". Os \"Brotinhos\" podem ser trocados na \"Boca Gigante da Montanha\" por recompensas de itens, incluindo a Roda do destino SR limitada da atividade \"Até a Neve Derreter\",\"Núcleo Imaculado\",\"Núcleo de Lumen\",\"Fragmentos de Pedra Sábia\",\"Cristal de Mimese\", entre outros.\n2, Durante a atividade,\"Registro da força-tarefa: O Retornado de Elworth\" estará disponível gratuitamente.\n\n<Title:Período da atividade>\n1, 13 de julho, 9:00 - 10 de agosto, 9:00(GMT+8), todos os conteúdos da atividade estarão disponíveis.\n2, 10 de agosto, 9:00 - 17 de agosto, 9:00(GMT+8), apenas a \"Boca Gigante da Montanha\" e as \"Recompensas de Conquista\" serão mantidas; os demais conteúdos estarão Concluídos e não poderão ser participados.\n\n<Title: Ambição da Besta>\n1,\"Ambição da Besta\" contém 5 Fases, sendo 1 desbloqueada automaticamente a cada 2 dias.\n2, Cada desafio consumirá\"Lingfétide\" × 120. Ao concluir o desafio com sucesso, você obterá as moedas da atividade \"Brotinho congelado\",\"Brotinho de prata com geada\" e \"Botão de sol\".\n3, Após Concluir a Fase, a função \"Recriar\" dessa Fase será desbloqueada. Atenção: ao usar a função \"Recriar\", não é possível obter Taxa de Sincronização.\n4, Você pode usar o Apoio de batalha da associação de ex-alunos e a \"Resonância: Devorar montanhas\" para ajudá-lo a Concluir as Fases com mais facilidade.\n5, Atenção: os desafios de dificuldade de loucura não consomem Lingfétide, não podem ser Recriados, e desafios repetidos após a primeira conclusão não renderão mais recompensas de moedas da atividade.\n\n<Title: Bônus de Brotinhos>\n1, Guardiões que possuam determinados Corpos Despertos ou Rodas do destino(não é necessário colocá-los em campo) podem obter bônus adicionais de queda de \"Brotinho congelado\",\"Brotinho de prata com geada\" e \"Botão de sol\" nas recompensas de missões de Fase de \"Ambição da Besta\"(incluindo Recriar). Os bônus específicos são os seguintes:\n·Corpo Desperto \"Helot: Catena\": Despertar Espiritual 0/1/2/3 ou mais, bônus de 20%/30%/40%/50%\n·Roda do destino SSR \"Afogando-se em Carmesim\": Nível de empilhamento 0/1/2/3 ou mais, bônus de 20%/30%/40%/50%\n·Roda do destino SR \"Até a Neve Derreter\": Nível de empilhamento 0/1/2/3 ou mais, bônus de 20%/30%/40%/50%\n2, O \"Bônus de Brotinhos\" de diferentes Corpos Despertos ou Rodas do destino é calculado de forma acumulada.\n3, Em especial, as recompensas da primeira conclusão do desafio de dificuldade de loucura não serão afetadas pelo \"Bônus de Brotinhos\".\n\n<Title:Resonância: Devorar montanhas>\n1, Os Guardiões podem obter o \"Coração Devorador\" completando as conquistas da atividade.\n2, Ao consumir o \"Coração Devorador\" e ativar a \"Resonância: Devorar montanhas\", os Guardiões ficarão mais fortes no modo de jogo da atividade \"Ambição da Besta\", tornando os desafios mais fáceis.\n\n<Title: Boca Gigante da Montanha>\n1, A \"Boca Gigante da Montanha\" possui três lojas de troca, com os seguintes horários de abertura:\n·\"Ambição Devoradora\": abre às 9h do dia 13 de julho.\n·\"Espírito de Vingança\": abre às 9h do dia 15 de julho.\n·\"Esperança de ressurreição\": abre às 9h do dia 17 de julho.\n2, Cada troca consumirá\"Brotinho congelado\"/\"Brotinho de prata com geada\"/\"Botão de sol\" × 750, obtendo aleatoriamente cinco recompensas de itens da loja de troca.\n3, As recompensas de itens de cada loja de troca são divididas em \"Item Especial\" e \"Item comum\". Ao reiniciar, é possível redefinir a quantidade Restante de recompensas de Item Especial ao limite máximo. As regras específicas são:\n(1)Primeiras 2 reinicializações: quando não houver quantidade Restante de \"Item Especial\", o Guardião pode optar por reiniciar, redefinindo a quantidade Restante de \"Item Especial\" e \"Item comum\" ao limite máximo; também pode optar por continuar trocando. Quando não houver quantidade Restante de \"Item comum\", será necessário reiniciar para continuar trocando.\n(2)A partir da 3ª reinicialização: só é possível reiniciar quando não houver quantidade Restante de \"Item comum\". A reinicialização redefinirá a quantidade Restante de \"Item comum\" ao limite máximo, e o \"Item Especial\" não será mais reiniciado.\n4, Após as 9:00 do dia 17 de agosto(GMT+8), os \"Brotinhos\" Restantes não trocados serão recuperados na proporção de \"Cupom de ouro rosa\" × 40 por unidade. Os Guardiões devem verificar seus e-mails.\n\n<Title: Registro da força-tarefa>\n1, Durante a atividade,\"Registro da força-tarefa: O Retornado de Elworth\" estará disponível gratuitamente. Após Concluir \"Registro da força-tarefa: O Retornado de Elworth\", é possível obter \"Núcleo de prata\", a Roda do destino SR limitada da atividade \"Até a Neve Derreter\" e outras recompensas nas Recompensas de Conquista. As Recompensas de Conquista só estarão disponíveis durante o período da atividade e não poderão ser concluídas ou recebidas após o término da atividade.\n2, Após o término da atividade, o progresso de investigação de \"Registro da força-tarefa: O Retornado de Elworth\" será Preservado. Se \"Registro da força-tarefa: O Retornado de Elworth\" não for desbloqueado durante a atividade, ainda será possível desbloqueá-lo após o término da atividade consumindo \"Ponto de partida real\" × 7.\n3, Independentemente de estar ou não no período da atividade, após Concluir \"Registro da força-tarefa: O Retornado de Elworth\", é possível obter \"Ordem de chave: A Resolução das Montanhas\"."
  },
  Activity_67745_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_67746_ActivityName = {
    Text = "Porta dos Mil Fenômenos·reedição"
  },
  Activity_67746_ActivityPlot = {
    Text = "Ninguém sabe há quanto tempo ela monta guarda silenciosa na Porta da Extrema Pobreza.\nEla nunca pretendeu se manifestar em qualquer mundo tangível, nem ser arrastada por qualquer corrente espaço-temporal.\nLá, na Porta, ela permaneceu imperturbável—\nAté o momento em que seus olhos encontraram os seus."
  },
  Activity_67746_ActivityStageEndContent = {
    Text = "O evento foi Concluído. Atualmente, apenas \"Resonância\" está disponível."
  },
  Activity_67746_ActivityTips = {
    Text = "<Title:Descrição do evento>\n1. Durante o evento, o guardião pode coletar a moeda do evento \"Ponteiro final\" através da jogabilidade limitada \"Teste final\" e \"Recompensas de Conquista\", e o \"Ponteiro final\" pode ser trocado por recompensas generosas em \"Eco\", incluindo a roda de destino SR exclusiva do evento \"Porta da Verdade\", Núcleo Imaculado, Núcleo de Lumen, Fragmentos de Pedra Sábia, Cristal de Mimese e outros itens.\n2. Durante o evento, ao completar as tarefas de \"Recompensas de Conquista\", você poderá obter o avatar exclusivo do evento \"Por nome da Chave de Prata: \"Tavi\"\", a roda de destino SR exclusiva do evento \"Porta da Verdade\", Núcleo de prata e uma grande quantidade da moeda do evento \"Ponteiro final\".\n\n<Title:Tempo do evento>\n1. 3 de novembro 9:00 - 17 de novembro 9:00 (GMT+8), todo o conteúdo do evento estará disponível.\n2. 17 de novembro 9:00 - 24 de novembro 9:00 (GMT+8), apenas \"Eco\" e \"Recompensas de Conquista\" estarão disponíveis, todo o outro conteúdo terá terminado e não poderá mais ser acessado.\n\n<Title:Teste final>\n1. \"Teste final\" contém 9 estágios, sendo liberado automaticamente 1 por dia.\n2. Cada desafio consome 120 pontos de neuropeptídeo, e ao desafiar estágios diferentes, além de obter diferentes materiais como recompensa, também receberá a moeda do evento \"Ponteiro final\".\n3. Os estágios deste evento são estágios de materiais com batalhas diretas, podendo ser reproduzidos após serem concluídos! Cada \"Reproduzir\" consome 120 pontos de neuropeptídeo.\n4. Atente-se: ao usar a função \"Reproduzir\", não será possível obter afinidade.\n\n<Title:Bônus do Ponteiro final>\n1. Ao possuir Corpos Despertos ou rodas de destino específicos (não é necessário equipá-los), o guardião poderá obter um bônus adicional na quantidade de \"Ponteiro final\" recebida nas recompensas das missões do estágio \"Teste final\" (incluindo reprodução), conforme descrito a seguir:\nCorpo Desperto \"Tavi\": Despertar Espiritual 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\nRoda de destino SSR \"Roda Invisível\": Nível de empilhamento 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\nRoda de destino SR \"Porta da Verdade\": Nível de empilhamento 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\n2. Os bônus de \"Ponteiro final\" de diferentes Corpos Despertos ou rodas de destino são acumulativos.\n3. Especificamente, as recompensas da primeira conclusão em dificuldade de Loucura não são afetadas pelo bônus do \"Ponteiro final\".\n\n<Title:Eco>\n1. \"Eco\" estará disponível apenas entre 3 de novembro 9:00 - 24 de novembro 9:00 (GMT+8).\n2. Após as 9:00 de 24 de novembro (GMT+8), os \"Ponteiros finais\" restantes que não foram trocados serão recuperados na proporção de \"Cupom de ouro rosa *40\" por troca; por favor, verifique seu e-mail."
  },
  Activity_67746_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_67746_UnlockConditionExplanation = {
    Text = "Desbloqueia após completar a Trama Principal 2–9: Normal"
  },
  Activity_67748_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_67749_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_68349_ActivityName = {
    Text = "Transcender as Estrelas · Pré-venda por tempo limitado"
  },
  Activity_68349_ActivityTips = {
    Text = "<Title: Além das Estrelas · Pré-venda Limitada>\n· Esta atividade de pré-venda limitada inclui 8 pacotes, sendo o primeiro pacote disponível gratuitamente e os pacotes do 2 ao 8 disponíveis somente após a compra de \"Além das Estrelas · Pré-venda Limitada\".\n· Após comprar \"Além das Estrelas · Pré-venda Limitada\", você poderá receber imediatamente a recompensa do segundo pacote; os pacotes subsequentes só poderão ser resgatados após aguardar um determinado período de tempo.\n· A compra de \"Além das Estrelas · Pré-venda Limitada\" tem limite de tempo e não estará mais disponível após o término. Por favor, compre com moderação, Guardião."
  },
  Activity_68374_ActivityName = {
    Text = "Caixa de Presente do Festival de Inverno"
  },
  Activity_68374_ActivityPlot = {
    Text = "Uma caixa de presente fornecida por Misaq para a celebração da Festa de Inverno. Nem o vento nem a geada podem destruir a vontade de Misaq de resistir à Fusão. Na luz festiva das fogueiras, almas que se apoiam mutuamente abrigarão todos que se recusam a ceder ao Destino."
  },
  Activity_68375_ActivityName = {
    Text = "Caixa de Presente Especial de Aniversário"
  },
  Activity_68375_ActivityPlot = {
    Text = "Remodelado pela Tecnologia Silvercore, Seu olhar assume novas formas para acompanhá-lo. Em cada momento do último ano, Ele esteve com você."
  },
  Activity_68405_ActivityName = {
    Text = "Revolução do Rei Divino"
  },
  Activity_68405_ActivityPlot = {
    Text = "Na oração de desejo infinito, Ele desperta brevemente de seu longo sono, lançando ao mundo entediante um vislumbre da verdade.\nNa vida eterna, esse vislumbre é tão efêmero.\n\n."
  },
  Activity_68405_ActivityStageEndContent = {
    Text = "Evento encerrado, disponível apenas para \"Poder do Abismo\""
  },
  Activity_68405_ActivityTips = {
    Text = "<Title:Breve introdução do evento>\n1. Durante o evento, os guardiões poderão coletar moedas de evento \"Pensamento Exausto\",\"Pensamento Triste\" e \"Pensamento Alegre\" através das jogabilidades limitadas \"Encarar o Mar Profundo\" e \"Recompensas de Conquistas\". As moedas de evento poderão ser usadas em \"Abismo da Consciência\" para comprar itens, incluindo a Roda do destino SR exclusiva do evento \"Trono de Pedra Azul\", Núcleo de Lumen, Núcleo Imaculado, Fragmentos de Pedra Sábia e Cristal de Mimese, entre outros.\n2. Durante o evento, completar conquistas do evento também permitirá obter o avatar exclusivo do evento \"Em Nome da Chave de Prata: Tulu\", a Roda do destino SR exclusiva do evento \"Trono de Pedra Azul\", Prata e uma grande quantidade de moedas de evento!\n\n<Title:Período do evento>\n1. 30 de dezembro 9:00 - 13 de janeiro 9:00(GMT+8), todas as jogabilidades do evento estarão disponíveis.\n2. 13 de janeiro 9:00 - 20 de janeiro 9:00(GMT+8), apenas \"Abismo da Consciência\" e recompensas de conquistas estarão disponíveis.\n\n<Title:Encarar o Mar Profundo>\n1.\"Encarar o Mar Profundo\" possui 5 estágios, cada um será liberado automaticamente a cada 2 dias.\n2. Cada desafio consome 120 pontos de lipofenina, ao vencer o desafio você receberá moedas de evento.\n3. Após concluir um estágio, será desbloqueada a função \"Recriar\" daquele estágio. Por favor, note: ao usar a função \"Recriar\", não será possível obter taxa de sincronização.\n4. Você poderá usar o apoio da \"Alumni\" para ajudá-lo a passar de fase mais facilmente.\n\n<Title:Bônus de Pensamento>\n1. Quando o guardião possuir Corpos Despertos específicos ou Rodas do destino(não é necessário equipá-los), poderá obter bônus adicionais nas moedas de evento obtidas nas recompensas das missões dos estágios de \"Encarar o Mar Profundo\", os bônus específicos são os seguintes:\n· Corpo Desperto \"Tulu\": Despertar Espiritual 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%.\n· Roda do destino SSR \"Hino do Soberano\": Nível de empilhamento 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%.\n· Roda do destino SR \"Trono de Pedra Azul\": Nível de empilhamento 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%.\n2. Os \"Bônus de Pensamento\" de diferentes Corpos Despertos ou Rodas do destino serão acumulados.\n3. Especialmente, as recompensas da primeira conclusão em dificuldade Loucura não serão afetadas pelos \"Bônus de Pensamento\".\n\n<Title:Abismo da Consciência>\n1.\"Abismo da Consciência\" estará disponível apenas entre 30 de dezembro 9:00 - 20 de janeiro 9:00(GMT+8).\n2. Após 20 de janeiro 9:00(GMT+8), os \"Pensamentos Exaustos\",\"Pensamentos Tristes\" e \"Pensamentos Alegres\" restantes que não forem resgatados serão recolhidos de acordo com a proporção de cada moeda ser convertida em \"Cupom de ouro rosa*40\", por favor, os guardiões fiquem atentos para verificar os e-mails recebidos."
  },
  Activity_68405_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_68406_ActivityName = {
    Text = "Enterrado na memória"
  },
  Activity_68406_ActivityPlot = {
    Text = "As pessoas enterram seus desejos nas profundezas de suas memórias, vestindo máscaras ilusórias para apaziguar o mundo.\nEscute—os gritos daquilo que jaz oculto sob a Carne e sangue, Ecoando através das brumas da memória.\nEsvazie sua mente, despoje-se de sua Carne e sangue, e abrace seu eu real."
  },
  Activity_68406_ActivityStageEndContent = {
    Text = "O evento foi Concluído. Atualmente, apenas \"Sala de Tratamento Neurológico\" está disponível."
  },
  Activity_68406_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\n1. Durante o evento, os Guardiões do segredo podem coletar a moeda do evento através da jogabilidade por tempo limitado \"Alívio do Medo\" e das \"Recompensas de Conquistas\". A moeda do evento pode ser trocada na \"Sala de Terapia Neural\" por recompensas de itens, incluindo a Roda do destino SR exclusiva do evento \"Pêndulo Hipnótico\", Pedra Filosofal, Núcleo Imaculado, Núcleo de Lumen e muito mais.\n\n<Title:Duração do Evento>\n1. De 7 de abril, às 9:00, a 21 de abril, às 9:00 (GMT+8), todo o conteúdo do evento estará disponível para participação.\n2. De 21 de abril, às 9:00, a 28 de abril, às 9:00 (GMT+8), apenas a \"Sala de Terapia Neural\" e as \"Recompensas de Conquistas\" permanecerão; todos os outros conteúdos terão terminado e não estarão mais acessíveis.\n\n<Title:Alívio do Medo>\n1. \"Alívio do Medo\" contém 5 fases, com 1 fase abrindo automaticamente a cada 2 dias.\n2. Cada desafio consome 120 Lingfétide, e obter sucesso no desafio concede moedas do evento.\n3. Ao concluir uma fase, o recurso \"Reproduzir\" dessa fase é desbloqueado. Atenção: usar o recurso \"Reproduzir\" não concede Taxa de Sincronização.\n4. O suporte da Associação de Ex-Alunos pode ser usado para ajudá-lo a concluir as fases com mais facilidade.\n\n<Title:Bônus do Evento>\n1. Guardiões do segredo que possuírem Corpos Despertos ou Roda do destino específicos (sem necessidade de mobilização) podem obter bônus de obtenção extras para \"Relatórios de Diagnóstico\" nas missões de fase de \"Alívio do Medo\" (incluindo Reproduzir). Os bônus específicos são os seguintes:\nCorpo Desperto \"Clementine\": Despertar Espiritual 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\nRoda do destino SSR \"Angústia Velada\": Posição sobreposta 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\nRoda do destino SR \"Pêndulo Hipnótico\": Posição sobreposta 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\n2. Os bônus de diferentes Corpos Despertos ou Roda do destino \"Bônus do Evento\" são calculados de forma cumulativa.\n3. Especificamente, a recompensa de primeira conclusão para o desafio de dificuldade de loucura não será afetada pelo \"Bônus do Evento\".\n\n<Title:Sala de Terapia Neural>\n1. Cada \"Enviar relatório\" consome 1.000 \"Relatórios de Diagnóstico\" e concede aleatoriamente cinco recompensas de itens da \"Sala de Terapia Neural\".\n2. As recompensas de itens na \"Sala de Terapia Neural\" são divididas em \"Item Especial\" e \"Item comum\". A redefinição permite que a quantidade restante de recompensas de itens especiais seja restaurada ao limite superior. As regras específicas são:\n(1) As primeiras 5 redefinições: quando não restar nenhuma quantidade de \"Item Especial\", os Guardiões do segredo podem optar por redefinir, restaurando a quantidade restante de \"Item Especial\" e \"Item comum\" ao limite; também podem optar por continuar trocando e, quando não restar nenhuma quantidade de \"Item comum\", uma redefinição será necessária para continuar trocando.\n(2) A partir da 6ª redefinição: as redefinições só podem ocorrer quando não restar nenhuma quantidade de \"Item comum\", restaurando a quantidade restante de \"Item comum\" ao limite; o \"Item Especial\" não será redefinido.\n3. Após 28 de abril, às 9:00 (GMT+8), os \"Relatórios de Diagnóstico\" restantes não resgatados serão recolhidos na proporção de cada um por \"Cupom de ouro rosa*40\". Guardiões do segredo, certifiquem-se de verificar seu correio."
  },
  Activity_68406_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_68407_ActivityName = {
    Text = "Texto temporário"
  },
  Activity_68407_ActivityPlot = {
    Text = "Texto temporário"
  },
  Activity_68407_ActivityStageEndContent = {
    Text = "Evento encerrado, apenas disponível para \"Texto Temporário\""
  },
  Activity_68407_ActivityTips = {
    Text = "<Title:Resumo do Evento>\nTexto Temporário"
  },
  Activity_68407_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_68409_ActivityName = {
    Text = "Texto temporário"
  },
  Activity_68409_ActivityPlot = {
    Text = "Texto temporário"
  },
  Activity_68409_ActivityStageEndContent = {
    Text = "Evento encerrado, apenas disponível para \"Texto Temporário\""
  },
  Activity_68409_ActivityTips = {
    Text = "<Title:Resumo do Evento>\nTexto Temporário"
  },
  Activity_68409_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_68410_ActivityName = {
    Text = "Sombra da cidade chuvosa"
  },
  Activity_68410_ActivityPlot = {
    Text = "Um encontro destinado espera na chuva úmida e nebulosa. Você conhece o nome dela e o rosto dela, e a voz dela ainda o embala em uma sensação de tranquilidade. \nMas lembre-se—apenas deuses e demônios são tão desesperados para satisfazer os desejos humanos. \nAdivinhe. Qual deles ela é?"
  },
  Activity_68410_ActivityStageEndContent = {
    Text = "O evento terminou. Agora você só pode participar do \"Tesouro da Bruxa\"."
  },
  Activity_68410_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\n1. Durante o evento, os Guardiões do segredo podem coletar a moeda do evento por meio dos modos por tempo limitado \"Loja da Bruxa\" e \"Recompensas de Conquista\". A moeda do evento pode ser usada no \"Tesouro da Bruxa\" para realizar trocas e obter recompensas de itens, incluindo a Roda do destino SR limitada do evento \"Chapéu de Bruxa de Aba Larga\", Pedra Filosofal, Núcleo Imaculado e Núcleo de Lumen.\n2. Durante o evento, o \"Registro de Despacho Especial: Sombra da Cidade de Reni\" estará disponível gratuitamente, e a conclusão das conquistas do evento também concederá o avatar limitado do evento \"Por nome da Chave de Prata: Davendale\"!\n\n<Title:Duração do Evento>\n1. Das 9:00 de 24 de fevereiro às 9:00 de 10 de março (GMT+8), todos os conteúdos do evento estarão disponíveis para participação.\n2. Das 9:00 de 10 de março às 9:00 de 17 de março (GMT+8), apenas o \"Tesouro da Bruxa\" e as \"Recompensas de Conquista\" permanecerão disponíveis; os demais conteúdos estarão encerrados e indisponíveis.\n\n<Title:Loja da Bruxa>\n1. A \"Loja da Bruxa\" contém 5 fases, com 1 abrindo automaticamente a cada 2 dias.\n2. Cada desafio consome 120 Lingfétide, e desafios concluídos com sucesso concederão moeda do evento.\n3. Após concluir a fase, a função \"Revisitar\" dessa fase será desbloqueada. Observação: o uso da função \"Revisitar\" não concederá Taxa de Sincronização.\n4. Você pode usar a ajuda de Ex-Alunos para facilitar a conclusão das fases.\n\n<Title:Bônus do Evento>\n1. Guardiões do segredo que possuírem Corpos Despertos ou Rodas do destino específicos (não é necessário usá-los em batalha) podem conceder bônus adicionais de drop (incluindo em Revisitar) para \"Crânio do Animal Pálido\", \"Crânio de Fera Sombria\" e \"Crânio do Animal Escarlate\" nas recompensas de missões da \"Loja da Bruxa\". Os bônus específicos são os seguintes:\nCorpo Desperto \"Davendale\": Despertar Espiritual 0/1/2/3 ou superior, bônus: 20%/30%/40%/50%\nSSR Roda do destino \"Coleção Mais Preciosa\": Posição sobreposta 0/1/2/3 ou superior, bônus: 20%/30%/40%/50%\nSR Roda do destino \"Chapéu de Bruxa de Aba Larga\": Posição sobreposta 0/1/2/3 ou superior, bônus: 20%/30%/40%/50%\n2. Os \"Bônus do Evento\" de diferentes Corpos Despertos ou Rodas do destino são calculados de forma cumulativa.\n3. Especificamente, as recompensas de primeira conclusão em desafios na dificuldade de loucura não serão afetadas pelos \"Bônus do Evento\".\n\n<Title:Tesouro da Bruxa>\n1. Existem três \"Tesouros da Bruxa\", abrindo nos seguintes horários:\n\"Deleite do Conforto\": 9:00 de 24 de fevereiro ～ 9:00 de 17 de março.\n\"Segredos Grandiosos\": 9:00 de 26 de fevereiro ～ 9:00 de 17 de março.\n\"Mercadorias Preciosas\": 9:00 de 28 de fevereiro ～ 9:00 de 17 de março.\n2. Cada troca consome 750 \"Crânio do Animal Pálido\"/\"Crânio de Fera Sombria\"/\"Crânio do Animal Escarlate\", obtendo aleatoriamente cinco recompensas de itens do tesouro.\n3. As recompensas de itens de cada tesouro são divididas em \"Item Especial\" e \"Item comum\", e redefinir permite restaurar a quantidade restante dos itens especificados ao limite. As regras específicas são:\n(1) Nas 2 primeiras redefinições: quando não houver quantidade restante de \"Item Especial\", os Guardiões do segredo podem escolher redefinir, o que restaurará a quantidade restante de \"Item Especial\" e \"Item comum\" ao limite; eles também podem optar por continuar trocando. Quando \"Item comum\" também não tiver quantidade restante, redefinir será obrigatório para continuar trocando.\n(2) A partir da 3ª redefinição: a redefinição só poderá ser realizada quando não houver quantidade restante de \"Item comum\", restaurando a quantidade restante de \"Item comum\" ao limite; \"Item Especial\" não será mais redefinido.\n\n<Title:Registro de Despacho Especial>\n1. Durante o evento, o \"Registro de Despacho Especial: Sombra da Cidade de Reni\" estará disponível gratuitamente.\n2. Após o término do evento, o progresso de investigação de \"Registro de Despacho Especial: Sombra da Cidade de Reni\" será mantido. Se não for desbloqueado durante o evento, ainda poderá ser desbloqueado após o evento consumindo \"Ponto de partida real\"*7.\n3. Independentemente de ser durante o evento ou não, concluir o \"Registro de Despacho Especial: Sombra da Cidade de Reni\" sempre concederá \"Ordem de chave: Forma Verdadeira da Névoa\"."
  },
  Activity_68410_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_68411_ActivityName = {
    Text = "Texto temporário"
  },
  Activity_68411_ActivityPlot = {
    Text = "Texto temporário"
  },
  Activity_68411_ActivityStageEndContent = {
    Text = "Evento encerrado, apenas disponível para \"Texto Temporário\""
  },
  Activity_68411_ActivityTips = {
    Text = "<Title:Resumo do Evento>\nTexto Temporário"
  },
  Activity_68411_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_70438_ActivityName = {
    Text = "Uma Nya Nya Rate"
  },
  Activity_70438_ActivityPlot = {
    Text = "O Festival da Oração pela Colheita está chegando, e todos estão focados nos preparativos do evento, sem notar que, nos cantos, manchas negras estão se movendo silenciosamente e o pequeno prisioneiro se transformou em líquido para escapar da prisão.\nEnquanto a fenda dimensional cintila, a pelota preta começa a se dividir... uma vasta maré de gatos negros está engolindo o campus inteiro!\nVocê inicialmente pretendia ignorar isso, bastaria entregar esse evento estranho à administração escolar.\nMas ao ver que eles deixam cair núcleos de prata e vales de ouro, você mudou de ideia."
  },
  Activity_70438_ActivityTips = {
    Text = "<Title:Breve introdução ao evento>\nO evento de jogabilidade \"Uma Nya Nya Rate\" está disponível por tempo limitado! Durante o evento, os Guardiões do Segredo podem atacar gatos escolares em \"Batalha dos Gatos\" e ganhar muitos Núcleos de prata e Cupons de ouro rosa!\n\n<Title:Período do evento>\n24 de janeiro 9:00 - 5 de fevereiro 9:00 (GMT+8). Durante o evento, os jogadores podem participar diariamente das fases \"Batalha dos Gatos\" desbloqueadas no dia. As fases concluídas não estarão mais disponíveis.\n\n<Title:Batalha dos Gatos>\n1. Existem 12 fases no total em \"Batalha dos Gatos\". Diferentes fases estarão disponíveis em dias diferentes, e as fases já concluídas não estarão mais disponíveis.\n2. Cada desafio não consome Mithril, e após completar cada fase você receberá Núcleo Imaculado, Núcleos de prata e Cupons de ouro rosa.\n3. Nesta fase, não é possível usar o apoio da Alumni.\n4. Na fase do dia, cada corpo desperto só pode participar uma vez.\n5. As fases de cada dia devem ser desafiadas com o domínio especificado:\n24 de janeiro: Domínio do Caos\n25 de janeiro: Domínio do Mar Profundo\n26 de janeiro: Domínio da Carne\n27 de janeiro: Ultra Domínio\n28 de janeiro: Sem restrição\n29 de janeiro: Sem restrição\n30 de janeiro: Domínio do Caos e Domínio do Mar Profundo\n31 de janeiro: Domínio da Carne e Ultra Domínio\n1 de fevereiro: Domínio do Caos e Domínio da Carne\n2 de fevereiro: Domínio do Mar Profundo e Ultra Domínio\n3 de fevereiro: Domínio do Caos e Ultra Domínio\n4 de fevereiro: Domínio da Carne e Domínio do Mar Profundo"
  },
  Activity_70438_BannerText = {
    Text = "Evento Especial por Tempo Limitado!"
  },
  Activity_71095_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_71095_ActivityTips = {
    Text = "<Title:Condições de Participação>\n・Complete \"operação\" 2-9·Normal para participar.\n<Title:Evento de Investigação>\n・Durante o evento, um novo evento de investigação na \"história magia\" será lançado todos os dias, os guardiões poderão desbloqueá-lo e investigá-lo sem exaustão de inventário. Ao completar eventos de investigação, é possível obter núcleo puro, distintivo de investigação e experiência do guardião, entre outras recompensas.\n・Após o evento, o progresso de investigação na \"história magia\" será mantido, e os guardiões podem gastar jóia d na investigação de desbloqueio de registos especiais para concluir eventos de investigação não finalizados durante o evento, obtendo as mesmas recompensas que durante o evento. <Title:Recompensas Limitadas>\n・Recompensas limitadas estarão disponíveis durante o evento. Os guardiões que completarem o modo normal \"história magia\" e os eventos de investigação \"história magia\" poderão obter núcleo puro, pedra filosofal e prata! As recompensas limitadas só estarão disponíveis durante o evento e serão inacessíveis após o término do evento"
  },
  Activity_71097_ActivityName = {
    Text = "Texto temporário"
  },
  Activity_71097_ActivityPlot = {
    Text = "Texto temporário"
  },
  Activity_71097_ActivityStageEndContent = {
    Text = "Evento encerrado, apenas disponível para \"Texto Temporário\""
  },
  Activity_71097_ActivityTips = {
    Text = "<Title:Resumo do Evento>\nTexto Temporário"
  },
  Activity_71097_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_71098_ActivityName = {
    Text = "A meio passo · Recriação"
  },
  Activity_71098_ActivityPlot = {
    Text = "Ela sempre está à frente do mundo.\nUm passo, dois passos—suas pegadas iluminam o caminho para todos.\nMas os tolos esquecem facilmente demais:\nA distância entre a genialidade e a loucura\né de apenas meio passo."
  },
  Activity_71098_ActivityStageEndContent = {
    Text = "O evento foi Concluído. Atualmente, apenas \"Ensino do Mestre\" está disponível."
  },
  Activity_71098_ActivityTips = {
    Text = "<Title:Descrição do evento>\nDurante o evento, o Guardião pode coletar a moeda do evento \"Peças de Doll\" por meio das atividades limitadas \"Porta do Nada\" e \"Recompensas de Conquista\". As \"Peças de Doll\" podem ser trocadas por recompensas em \"Ensino do Mestre\", incluindo a Roda do destino SR exclusiva do evento \"Cajado do Pastor\", Núcleo de Lumen, Núcleo Imaculado, lascas de Pedra do Sábio, Cristal de Mimese e outros.\n\n<Title:Porta do Nada>\n1. \"Porta do Nada\" contém 9 estágios de materiais que não exigem exploração, apenas batalhas, e 1 estágio é aberto diariamente.\n2. Cada desafio consome 120 pontos de Menophin, e ao ter sucesso, você receberá materiais de desenvolvimento e moedas do evento.\n3. Após concluir um estágio, será desbloqueada a função \"Recriação\" desse estágio. Observe: ao usar a função \"Recriação\", não será possível obter taxa de sincronização.\n4. Você pode usar o apoio da Alumni para passar mais facilmente.\n\n<Title:Bônus de Peças de Doll>\n1. Quando o Guardião possuir Corpos Despertos ou Rodas do destino específicos (não é necessário estar em combate), poderá obter um bônus adicional na quantidade de \"Peças de Doll\" nas recompensas das missões dos estágios de \"Porta do Nada\" (incluindo Recriação). Os detalhes são os seguintes:\nCorpo Desperto \"Doll: Inferno\": Despertar Espiritual 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\nRoda do destino SSR \"Modelo Anatômico do Esquecimento\": Nível de empilhamento 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\nRoda do destino SR \"Cajado do Pastor\": Nível de empilhamento 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\n2. Os bônus de \"Peças de Doll\" de diferentes Corpos Despertos ou Rodas do destino são acumulados.\n3. Especialmente, as recompensas da primeira conclusão em dificuldade Loucura não são afetadas pelos bônus acima.\n\n<Title:Ensino do Mestre>\n1. Cada \"Troca de Peças\" consumirá 750 \"Peças de Doll\", aleatoriamente concedendo cinco recompensas dentre os itens em \"Ensino do Mestre\".\n2. As recompensas em \"Ensino do Mestre\" são divididas em dois tipos: \"Item Especial\" e \"Item comum\". Ao Retroceder, a quantidade restante de itens especiais será redefinida para o limite máximo. As regras detalhadas são as seguintes:\n(1) Primeiros 5 Retroceder: quando não houver mais \"Item Especial\" disponíveis, o Guardião pode escolher Retroceder, o que redefinirá a quantidade restante tanto de \"Item Especial\" quanto de \"Item comum\" para o limite máximo; ou pode optar por continuar trocando, e quando também não houver mais \"Item comum\" disponíveis, será necessário Retroceder para continuar trocando.\n(2) A partir do 6º Retroceder: só será possível Retroceder quando não houver mais \"Item comum\" disponíveis. Ao Retroceder, a quantidade restante de \"Item comum\" será redefinida para o limite máximo, enquanto os \"Item Especial\" não serão mais reiniciados.\n\n<Title:Período do evento>\n1. 16 de junho 9:00 - 30 de junho 9:00 (GMT+8), todas as atividades mencionadas na descrição do evento estarão disponíveis.\n2. 30 de junho 9:00 - 7 de julho 9:00 (GMT+8), apenas \"Ensino do Mestre\" e \"Recompensas de Conquista\" permanecerão disponíveis, enquanto todas as demais atividades serão encerradas.\n3. Após 7 de julho 9:00 (GMT+8), as \"Peças de Doll\" restantes não resgatadas serão recicladas na proporção de cada unidade por \"Cupom de ouro rosa*40\". Por favor, lembre-se de verificar seu e-mail."
  },
  Activity_71098_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_71100_ActivityName = {
    Text = "Revolução do Rei Divino"
  },
  Activity_71100_ActivityPlot = {
    Text = "Na oração de desejo infinito, Ele desperta brevemente de seu longo sono, lançando ao mundo entediante um vislumbre da verdade.\nNa vida eterna, esse vislumbre é tão efêmero.\n\n."
  },
  Activity_71100_ActivityStageEndContent = {
    Text = "Evento encerrado, disponível apenas para \"Poder do Abismo\""
  },
  Activity_71100_ActivityTips = {
    Text = "<Title:Atividade Introdução>\n1. Durante o evento, os guardiões podem coletar moedas de evento \"Pensamentos cansados\",\"Pensamento Triste\",\"Pensamento Alegre\" através das atividades limitadas \"Olhar do Mar Profundo\" e \"Recompensa de conquista\". As moedas de evento podem ser usadas para comprar itens em \"Abismo do mar da percepção\", incluindo a Roda do destino SR limitada \"Trono de Pedra Verde\", Núcleo de Lumen, Núcleo Imaculado, Fragmentos de Pedra Sábia, Cristal de Mimese, entre outros.\n2. Durante o evento, completar conquistas de evento também permite ganhar o avatar limitado \"Em Nome da Chave de prata: Caecus\", a Roda do destino SR limitada \"Trono de Pedra Verde\", Prata e uma grande quantidade de moedas de evento!\n\n<Title:Tempo do Evento>\n1. 30 de dezembro 9:00 - 13 de janeiro 9:00(GMT+8), todas as atividades do evento estarão disponíveis.\n2. 13 de janeiro 9:00 - 20 de janeiro 9:00(GMT+8), apenas \"Abismo do mar da percepção\" e \"Recompensa de conquista\" estarão disponíveis.\n\n<Title:Olhar do Mar Profundo>\n1.\"Olhar do Mar Profundo\" possui 5 estágios, cada 2 dias um novo estágio será automaticamente desbloqueado.\n2. Cada desafio consome 120 pontos de neuropéptideo, ao vencer o desafio você receberá moedas de evento.\n3. Após concluir um estágio, será desbloqueada a função \"Recriar\" deste estágio. Por favor, note: ao usar a função \"Recriar\" não será possível ganhar taxa de sincronização.\n4. Você pode usar o apoio dos Alumni para ajudá-lo a passar de fase mais facilmente.\n\n<Title:Bonus de Pensamento>\n1. Quando o guardião possuir Corpos Despertados ou Rodas do destino específicas(não é necessário colocá-las em batalha), poderá obter bônus adicional de moedas nas recompensas das fases de \"Olhar do Mar Profundo\", conforme a seguir:\nCorpo Desperto \"Tulu\": Despertar Espiritual 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%.\nRoda do destino SSR \"Hino do Soberano\": Pilhas 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%.\nRoda do destino SR \"Trono de Pedra Verde\": Pilhas 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%.\n2. Os \"Bônus de Pensamento\" de diferentes Corpos Despertados ou Rodas do destino são acumulativos.\n3. Especialmente, as recompensas da primeira conclusão em dificuldade Loucura não são afetadas pelos \"Bônus de Pensamento\".\n\n<Title:Abismo do mar da percepção>\n1.\"Abismo do mar da percepção\" estará disponível apenas entre 30 de dezembro 9:00 - 20 de janeiro 9:00(GMT+8).\n2. Após 20 de janeiro 9:00(GMT+8), os \"Pensamentos cansados\",\"Pensamentos Tristes\",\"Pensamentos Alegres\" não resgatados serão recolhidos de acordo com a proporção de cada \"Cupom de ouro rosa *40\", por favor, os guardiões fiquem atentos para verificar os e-mails."
  },
  Activity_71100_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_71101_ActivityName = {
    Text = "Texto temporário"
  },
  Activity_71101_ActivityPlot = {
    Text = "Texto temporário"
  },
  Activity_71101_ActivityStageEndContent = {
    Text = "Evento encerrado, apenas disponível para \"Texto Temporário\""
  },
  Activity_71101_ActivityTips = {
    Text = "<Title:Resumo do Evento>\nTexto Temporário"
  },
  Activity_71101_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_71102_ActivityName = {
    Text = "A magia da história · Recriação"
  },
  Activity_71102_ActivityPlot = {
    Text = "As tarefas atribuídas por Boneca nunca são simples. \nMesmo com várias lembranças para todos se \"divertirem\", como os guardiões poderiam não ficar assustados ao levar um grupo de despertadores pela primeira vez? \nMas, não se esqueça de \"divertir-se\""
  },
  Activity_71102_ActivityStageEndContent = {
    Text = "O evento terminou, atualmente só é possível participar da\"Loja de script mágico\""
  },
  Activity_71102_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\n1. O evento de jogabilidade \"A Magia da História\" está de volta por tempo limitado! Guardiões do segredo podem acessar a \"Loja de roteiros mágicos\" e \"Recompensas de Conquista\" para obter a Roda do destino exclusiva do evento \"Mágica 35mm\" e o avatar exclusivo do evento \"Por nome da Chave de Prata: Lily\" mais uma vez!\n2. Durante o evento, \"Operação Especial: A Magia da História\" estará disponível para acesso gratuito por tempo limitado.\n\n<Title:Período do Evento>\n1. De 3 de junho, 9:00 a 17 de junho, 9:00 (GMT+8), todo o conteúdo na introdução do evento pode ser participado.\n2. De 17 de junho, 9:00 a 24 de junho, 9:00 (GMT+8), apenas a \"Loja de roteiros mágicos\" e as \"Recompensas de Conquista\" permanecerão acessíveis; outros conteúdos terão sido encerrados e não poderão ser participados.\n\n<Title:Misterio do Roteiro>\n1. \"Misterio do roteiro\" consiste em 9 fases de material, com uma fase sendo desbloqueada automaticamente a cada dia. Após o desbloqueio, você deve concluir a fase de Operação Especial anterior para desafiá-la.\n2. Cada desafio consome 60 pontos de Lingfétide. Desafios bem-sucedidos recompensam você com a moeda do evento \"Inspiração Errante\" e materiais de cultivo. Concluir as fases de material neste evento suporta reencenação.\n3. Você pode usar o apoio de Alumni e \"Resonância: Valor de Fase do Diretor\" para ajudar a concluir as fases mais facilmente.\n\n<Title:Bônus de Inspiração>\n1. Guardiões do segredo com Corpos Despertos ou Rodas do destino específicos (não é necessário estar na Formação) ganham bônus adicionais de drop de \"Inspiração Errante\" nas recompensas de tarefa de \"Misterio do roteiro\" (incluindo reencenação). Os bônus específicos são os seguintes:\nCorpo Desperto \"Lily\": Despertar Espiritual 0/1/2/3 e acima, bônus 20%/30%/40%/50%\nRoda do destino SSR \"Graça Através da Dor\": Empilhamento 0/1/2/3 e acima, bônus 20%/30%/40%/50%\nRoda do destino SR \"Mágica 35mm\": Empilhamento 0/1/2/3 e acima, bônus 20%/30%/40%/50%\n2. Os \"Bônus de Inspiração\" de diferentes Corpos Despertos ou Rodas do destino são acumuláveis.\n\n<Title:Resonância: Valor de Fase do Diretor>\n1. Guardiões do segredo podem adquirir \"Coração da interpretação\" ao completar conquistas do evento.\n2. Consumir \"Coração da interpretação\" para ativar \"Resonância: Valor de Fase do Diretor\" torna os Guardiões do segredo mais fortes na jogabilidade do evento \"Misterio do roteiro\" e \"Operação Especial: A Magia da História,\" e aprimora as recompensas de \"Inspiração Errante\" e Taxa de Sincronização obtidas após concluir desafios de \"Misterio do roteiro\".\n\n<Title:Recompensas de Conquista>\n1. Completar tarefas de conquista concede o avatar exclusivo do evento \"Por nome da Chave de Prata: Lily,\" moeda do evento \"Inspiração Errante,\" e Núcleo de prata.\n2. Inclui 25 tarefas: concluir cada fase de \"Misterio do roteiro\" uma vez, usar cada equipe de Domínio para concluir \"Misterio do roteiro\" 1/2 vezes, concluir cada evento de investigação em \"Operação Especial: A Magia da História\" uma vez, e completar todas as conquistas do evento.\n\n<Title:Operação Especial>\n1. Durante o evento, \"Operação Especial: A Magia da História\" pode ser desbloqueada gratuitamente.\n2. Em \"Operação Especial: A Magia da História,\" os Guardiões do segredo desafiarão usando uma configuração de equipe especial que inclui o preset de história \"Lily.\"\n\n<Title:Compensação de Ressurreição>\n1. Guardiões do segredo que desbloquearam anteriormente \"Operação Especial: A Magia da História\" receberão uma compensação de \"Inspiração Errante\" *1000 ao desbloquear novamente durante este evento de ressurreição.\nGuardiões do segredo que obtiveram anteriormente o avatar exclusivo do evento \"Por nome da Chave de Prata: Lily\" terão quaisquer recompensas repetidas automaticamente convertidas em \"Inspiração Errante\" *3000.\nGuardiões do segredo que obtiveram anteriormente o material de ativação de Resonância \"Coração da interpretação\" terão cada \"Coração da interpretação\" adicional obtido automaticamente convertido em \"Cupom de ouro rosa\" *5000.\n"
  },
  Activity_71102_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_71325_ActivityName = {
    Text = "Poema Sem Nome"
  },
  Activity_71325_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Poema Sem Nome\", os Guardiões podem usar equipes predefinidas pelo sistema que incluem Horla para experimentar níveis designados infinitamente.\nAo experimentar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não são permitidos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, os jogadores podem reivindicar recompensas de demonstração na interface do evento."
  },
  Activity_71329_ActivityName = {
    Text = "Flor de Lodo"
  },
  Activity_71329_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Flor de Lodo\", Guardiões do segredo podem usar equipes predefinidas pelo sistema que incluem Lily para experimentar níveis designados infinitamente.\nAo jogar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não são permitidos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, os jogadores podem reivindicar recompensas de teste na interface do evento."
  },
  Activity_71743_ActivityName = {
    Text = "Caçadora de Caveiras"
  },
  Activity_71743_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Caçadora de Crânios\", Guardiões do segredo podem usar equipes predefinidas pelo sistema que incluem Daffodil para experimentar níveis designados infinitamente.\nAo experimentar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não são permitidos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, os jogadores podem reivindicar recompensas de teste na interface do evento."
  },
  Activity_71744_ActivityName = {
    Text = "Bispo da Misericórdia"
  },
  Activity_71744_ActivityTips = {
    Text = "<Title:Regras do Evento>\n Durante o evento \"Bispo da Misericórdia\", os Guardiões do segredo podem usar a formação predefinida do sistema que inclui Salvador para experimentar fases designadas um número ilimitado de vezes.\nAo experimentar as fases do evento, os Corpos Despertos na formação não podem ser ajustados. \n<Title:Recompensas do Evento>\n Após completar o desafio da fase pela primeira vez, você pode reivindicar as recompensas de teste na interface do evento."
  },
  Activity_71745_ActivityName = {
    Text = "Madame de Vermelho"
  },
  Activity_71745_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Madame de Vermelho\", os Guardiões do segredo podem usar a formação predefinida do sistema contendo Sorel para experimentar fases designadas indefinidamente.\nOs Corpos Despertos na Formação não podem ser ajustados durante as fases do evento.\n<Title:Recompensas do Evento>\nApós completar o desafio de uma fase pela primeira vez, uma recompensa de teste pode ser reivindicada na interface do evento."
  },
  Activity_71746_ActivityName = {
    Text = "Senhora das profundezas"
  },
  Activity_71746_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Dama das Profundezas\", os Guardiões do segredo podem usar a formação predefinida do sistema contendo Murphy para experimentar fases designadas indefinidamente.\nOs Corpos Despertos na Formação não podem ser ajustados durante as fases do evento.\n<Title:Recompensas do Evento>\nApós completar o desafio de uma fase pela primeira vez, uma recompensa de teste pode ser reivindicada na interface do evento."
  },
  Activity_71747_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_71982_ActivityName = {
    Text = "Presente da Ressonância Espiritual"
  },
  Activity_71982_ActivityPlot = {
    Text = "Você chega ao escritório do diretor, apenas para descoberta de que a sala está vazia. Parece que a carta era apenas uma brincadeira.\nAssim que você está prestes a sair, vislumbra uma caixa de presente requintada no canto da sua visão, com um bilhete anexado — Para meu amado."
  },
  Activity_71983_ActivityName = {
    Text = "Espiando o Presente do Destino"
  },
  Activity_71983_ActivityPlot = {
    Text = "Um som de clique ecoa pela sala silenciosa. Quando você se aproxima para investigar, a janela aberta revela que o \"Visitante indesejado\" já partiu.\nA luz quente do sol incide sobre uma caixa de presente extra na mesa, sua caligrafia elegante brilhando com luz prateada — Que o Destino eternamente abençoe você."
  },
  Activity_72101_ActivityName = {
    Text = "Reversão de Fase"
  },
  Activity_72101_ActivityPlot = {
    Text = "\"Vou fazer com que todas as pessoas joguem Carta do Curso do Mundo!\"\nUm visitante de outras dimensões entrou acidentalmente no espaço de duelos da Traphase e o transformou em algo completamente diferente do original.\nPara reverter novamente o espaço, guardiões de diferentes dimensões decidirão quem é o mais forte e lançarão um desafio a esse visitante."
  },
  Activity_72101_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\n1. Durante o evento, os Guardiões do segredo podem concluir conquistas em \"Recompensas de Conquistas\" participando da \"Fase de Duelo\" e receber \"bolotas mágicas\".\n2. \"bolotas mágicas\" podem ser trocadas por ricas recompensas no \"Espetáculo da Virada\", incluindo o avatar exclusivo do evento \"Virada Inversa: Carta Universal\", 10 expressões exclusivas do evento, \"Remanente Fragmentado\", \"Remanente Estelar\", etc.\n3. Durante o evento, \"Multiconexão: Virada Inversa\" estará aberto gratuitamente!\n4. Durante o evento, para os Guardiões do segredo que concluíram \"Multiconexão: Virada Inversa: Visitantes de Outro Mundo\", o plano de fundo de batalha da \"Fase de Duelo\" será temporariamente substituído por \"Virada Inversa: Espaço Consciente\".\n\n<Title:Recompensas de Conquistas>\n1. As \"Recompensas de Conquistas\" incluem conquistas de vitória de \"Corpo Desperto\", conquistas de vitória de \"Roda do destino\", conquistas de vitória de \"Ordem de chave\" e conquistas de jogar cartas; os Guardiões do segredo podem receber \"bolotas mágicas\" ao concluir conquistas.\n2. Na \"Fase de Duelo\", use Corpos Despertos de diferentes profissões: a cada 25 cartas jogadas, você ganhará 30 \"bolotas mágicas\". A conquista de \"jogar cartas\" de cada profissão pode ser concluída até 80 vezes.\n3. Conquistas de \"Corpo Desperto\": cada \"Corpo Desperto\" pode render 10 \"bolotas mágicas\" ao completar 1/3/6/10 vitórias na \"Fase de Duelo\".\n4. Conquistas de \"Roda do destino\": cada \"Roda do destino\" pode render 10 \"bolotas mágicas\" ao completar 1/3/6 vitórias na \"Fase de Duelo\".\n5. Conquistas de \"Ordem de chave\": cada \"Ordem de chave\" pode render 10 \"bolotas mágicas\" ao completar 1/3/6 vitórias na \"Fase de Duelo\".\n6. \"Corpos Despertos\", \"Rodas do destino\" e \"Ordens de chave\" temporariamente desbloqueados por temas centrais contarão normalmente as vitórias e as cartas jogadas durante o evento, mas as recompensas correspondentes só poderão ser resgatadas após obter o respectivo \"Corpo Desperto\", \"Roda do destino\" ou \"Ordem de chave\".\n\n<Title:Espetáculo da Virada>\n1. Os Guardiões do segredo acumulam \"bolotas mágicas\" para receber as recompensas correspondentes; acumular 2.500 \"bolotas mágicas\" concede todas as recompensas principais, e acumular 5.000 \"bolotas mágicas\" permite resgatar todas as recompensas!\n2. Após concluir \"Virada Inversa: Visitantes de Outro Mundo\", as recompensas por acumular de 100 a 900 \"bolotas mágicas\" são desbloqueadas, e após concluir \"Virada Inversa: O Momento da Reversão do Infinito\", as recompensas por acumular de 1.000 a 5.000 \"bolotas mágicas\" são desbloqueadas.\n\n<Title:Multiconexão>\n1. Durante o evento, \"Multiconexão: Virada Inversa\" estará aberto gratuitamente.\n2. Durante o evento, \"Virada Inversa: Vontade Absoluta\" requer acumular 1.000 \"bolotas mágicas\" para desbloquear.\n3. Após o evento, o progresso de investigação de \"Multiconexão: Virada Inversa\" será mantido. Se \"Multiconexão: Virada Inversa\" não tiver sido desbloqueado durante o evento, ele ainda poderá ser desbloqueado após o evento consumindo \"Ponto de partida real\" *3.\n4. Independentemente de ser durante o evento ou não, concluir \"Multiconexão: Virada Inversa\" concede \"Ordem de chave: Portão da Taverna\".\n\n<Title:Duração do Evento>\nEste evento estará aberto apenas de 18 de março, às 9:00, a 1 de abril, às 9:00 (GMT+8). Após 1 de abril, às 9:00 (GMT+8), o evento terminará. Lembre-se de resgatar as recompensas no \"Espetáculo da Virada\" antes que o evento termine!"
  },
  Activity_72101_BannerText = {
    Text = "Evento Especial por Tempo Limitado!"
  },
  Activity_72101_UnlockConditionExplanation = {
    Text = "Concluir \"Faded Legacy\" 3-2: Normal para desbloquear"
  },
  Activity_73680_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_73680_ActivityPlot = {
    Text = "Após a compra, \"Fusão·Dora\" pode ativar\n<BlueQuality:aprofundamento da personalidade +4, desbloquear superexaltação>"
  },
  Activity_73681_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_73681_ActivityPlot = {
    Text = "Após a compra, \"Derretimento·Dora\" pode ativar <BlueQuality:iluminar 3>"
  },
  Activity_73879_ActivityName = {
    Text = "Alinhamento das Estrelas · Reproduzido"
  },
  Activity_73879_ActivityPlot = {
    Text = "O Momento da Posição Normal se aproxima, o Movimento fetal em seu interior pulsa como um tambor.\nOs pesadelos de escuridão que a atormentaram por anos culminam em um final que leva incontáveis Crentes às lágrimas.\nDe Sua@1 escuridão @2, o grande @3 chega ao mundo."
  },
  Activity_73879_ActivityStageEndContent = {
    Text = "O evento foi Concluído. Atualmente, apenas \"Eclosão do embrião sagrado\" está disponível."
  },
  Activity_73879_ActivityTips = {
    Text = "<Title:Descrição do evento>\n1. Durante o evento, o Guardião pode coletar três tipos de \"embriões\" através da jogatina limitada \"Útero das Trevas\" e das \"Recompensas de Conquistas\". Os \"embriões\" podem ser trocados por recompensas de itens na \"Incução do Embrião Sagrado\", incluindo a Roda do destino SR exclusiva do evento \"Sono sob os Glaciares\", Núcleo Imaculado, Núcleo de Lumen, Fragmentos de Pedra Sábia, Cristal de Mimese, entre outros.\n2. Durante o evento, completar as tarefas das \"Recompensas de Conquistas\" permitirá obter o avatar exclusivo do evento \"Em Nome da Chave de Prata: Murphy\", a Roda do destino SR exclusiva do evento \"Sono sob os Glaciares\" e uma grande quantidade de \"embriões\".\n\n<Title:Período do evento>\n1. De 10 de março às 9:00 até 24 de março às 9:00 (GMT+8), todos os conteúdos do evento estarão disponíveis.\n2. De 24 de março às 9:00 até 31 de março às 9:00 (GMT+8), apenas \"Incução do Embrião Sagrado\" e \"Recompensas de Conquistas\" permanecerão, os demais conteúdos estarão encerrados e indisponíveis.\n\n<Title:Útero das Trevas>\n1. \"Útero das Trevas\" contém 7 estágios, sendo liberado automaticamente 1 por dia.\n2. Cada desafio consome 120 pontos de encefalina, e ao vencer, você receberá a moeda do evento \"Embrião da Ignorância\", \"Embrião da Abstinência\" e \"Embrião da Ganância\".\n3. Após completar um estágio, será desbloqueada a função \"Recriação\" desse estágio. Por favor, note: ao usar a função \"Recriação\", não será possível obter taxa de sincronização.\n4. Você pode usar o apoio da Alumni para facilitar a passagem do estágio.\n5. Após completar qualquer dificuldade do estágio, será desbloqueada a dificuldade Loucura. Completar pela primeira vez a dificuldade Loucura permitirá obter uma recompensa generosa em moeda do evento.\n6. Por favor, note: a dificuldade Loucura não consome encefalina, não pode ser recriada e após a primeira conclusão, repetir o desafio não dará mais recompensas em moeda do evento.\n\n<Title:Bônus de Embriões>\n1. Se o Guardião possuir Corpos Despertos específicos ou Rodas do destino (não é necessário colocá-los em combate), poderá obter bônus adicionais na quantidade de \"Embrião da Ignorância\", \"Embrião da Abstinência\" e \"Embrião da Ganância\" obtidos nas recompensas das missões dos estágios de \"Útero das Trevas\" (incluindo recriação). Os bônus específicos são os seguintes:\nCorpo Desperto \"Murphy\": com Despertar Espiritual 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\nRoda do destino SSR \"Nascimento Oculto\": com empilhamento 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\nRoda do destino SR \"Sono sob os Glaciares\": com empilhamento 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\n2. Os bônus de embriões de Corpos Despertos ou Rodas do destino diferentes são acumulativos.\n3. Especialmente, as recompensas da primeira conclusão dos desafios na dificuldade Loucura não são afetadas pelo \"Bônus de Embriões\".\n\n<Title:Incução do Embrião Sagrado>\n1. \"Incução do Embrião Sagrado\" estará disponível apenas de 10 de março às 9:00 até 31 de março às 9:00 (GMT+8).\n2. Após as 9:00 de 31 de março (GMT+8), os \"embriões\" restantes que não forem trocados serão reciclados e convertidos em \"Voucher de Cupom de ouro rosa*40\" cada um. Por favor, lembre-se de verificar seu e-mail para receber a recompensa."
  },
  Activity_73879_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_74213_ActivityName = {
    Text = "Homenagem à Jornada · Crônica das Estrelas I"
  },
  Activity_74213_ActivityPlot = {
    Text = "Um pedaço de memória selado e arquivado, uma jornada registrada no passado. Em momentos de lembrança, não se esqueça de oferecer sua reverente Visita."
  },
  Activity_74340_ActivityName = {
    Text = "Turno inverso"
  },
  Activity_74364_ActivityName = {
    Text = "Manual do Detetive·Recuperação"
  },
  Activity_74364_ActivityPlot = {
    Text = "Um manual comum.\nRegistra as experiências de um detetive ao longo dos anos.\nEsperamos que inspire jovens aspirantes a detetive"
  },
  Activity_74364_ActivityStageEndContent = {
    Text = "O evento terminou, atualmente só é possível participar do\"Clube da boa sorte\""
  },
  Activity_74364_ActivityTips = {
    Text = "<Title:Breve introdução do evento>\n1. Durante o evento, os Guardiões do Segredo poderão coletar a moeda do evento \"Ficha decisiva\" através das atividades limitadas \"Lenda da noite lunar\" e \"Recompensas por conquistas\". As \"Fichas decisivas\" poderão ser trocadas por recompensas generosas no \"Clube da Sorte\", incluindo a Roda do Destino SR exclusiva do evento \"Roleta do Destino\", Núcleo Imaculado, Núcleo de Lumen, Fragmentos de Pedra Sábia, Cristal de Mimese e outros itens.\n2. Durante o evento, ao completar as tarefas em \"Recompensas por conquistas\", você poderá obter o avatar exclusivo do evento \"Em nome da Chave de prata: Ryker\", a Roda do Destino SR exclusiva do evento \"Roleta do Destino\", Núcleo de prata e uma grande quantidade da moeda do evento \"Ficha decisiva\".\n3. Durante o evento, o \"Registro Especial: Boa caça!\" estará disponível gratuitamente.\n\n<Title:Data do evento>\n1. De 22 de setembro às 9:00 até 6 de outubro às 9:00 (GMT+8), todos os conteúdos do evento estarão disponíveis.\n2. De 6 de outubro às 9:00 até 13 de outubro às 9:00 (GMT+8), apenas \"Clube da Sorte\" e \"Recompensas por conquistas\" permanecerão, os demais conteúdos estarão encerrados e indisponíveis.\n\n<Title:Lenda da noite lunar>\n1. \"Lenda da noite lunar\" contém 9 estágios, sendo liberado 1 estágio automaticamente por dia.\n2. Cada desafio consome 120 pontos de Menophin. Ao desafiar diferentes estágios, além de obter diferentes materiais, também concederá a moeda do evento \"Ficha decisiva\".\n3. Os estágios desta atividade são missões de combate direto, e após completá-los, poderão ser refeitos! Cada \"repetição\" consome 120 pontos de Menophin.\n4. Atenção: Ao usar a função \"repetição\", não será possível obter taxa de sincronização.\n\n<Title:Bônus de fichas>\n1. Os Guardiões do Segredo que possuírem Corpos Despertos ou Rodas do Destino específicos (não é necessário utilizá-los na batalha) poderão obter bônus adicionais de \"Ficha decisiva\" nas recompensas das missões dos estágios de \"Lenda da noite lunar\" (incluindo repetições). Os bônus específicos são os seguintes:\nCorpo Desperto \"Ryker\": Despertar Espiritual 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\nRoda do Destino SSR \"Hora da Fortuna\": Nível de empilhamento 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\nRoda do Destino SR \"Roleta do Destino\": Nível de empilhamento 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\n2. Os bônus de \"bônus de fichas\" de diferentes Corpos Despertos ou Rodas do Destino são acumulativos.\n3. Especialmente, as recompensas da primeira conclusão em dificuldade de loucura não serão afetadas pelo \"bônus de fichas\".\n\n<Title:Clube da Sorte>\n1. \"Clube da Sorte\" estará disponível apenas entre 22 de setembro às 9:00 e 13 de outubro às 9:00 (GMT+8).\n2. Após as 9:00 de 13 de outubro (GMT+8), as \"Fichas decisivas\" restantes que não forem trocadas serão recicladas na proporção de cada ficha convertida em \"Cupom de ouro rosa ×40\", por favor, os Guardiões do Segredo fiquem atentos para verificar no e-mail.\n\n<Title:Registro Especial>\n1. Durante o evento, o \"Registro Especial: Boa caça!\" estará disponível gratuitamente.\n2. Após o término do evento, o progresso do \"Registro Especial: Boa caça!\" será mantido. Caso não tenha sido desbloqueado durante o evento, ainda será possível desbloqueá-lo após o término consumindo \"Ponto de partida real\" ×7.\n3. Independentemente de estar no período do evento ou não, ao concluir o \"Registro Especial: Boa caça!\" você poderá obter \"Chave: Um tiro\".\n\n<Title:Compensação por reedição>\n1. Os Guardiões do Segredo que já desbloquearam anteriormente o \"Registro Especial: Boa caça!\" receberão uma compensação de \"Fichas decisivas\" ×700 ao desbloqueá-lo novamente durante esta reedição.\n2. Os Guardiões do Segredo que já possuírem o avatar exclusivo do evento \"Em nome da Chave de prata: Ryker\" e o receberem novamente terão automaticamente convertido em \"Convite do Incorpóreo\" ×1."
  },
  Activity_74364_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_74365_ActivityName = {Text = "Boa caça!"},
  Activity_76217_ActivityName = {
    Text = "Viagem para uma Era Alternativa"
  },
  Activity_76217_ActivityTips = {
    Text = "Regras do evento: \n1. Após completar as missões designadas da jornada, os Guardiões do Segredo podem coletar recompensas em \"Viagem para uma Era Alternativa\". \n2. \"Viagem para uma Era Alternativa\" está permanentemente disponível. \n3. Após desbloquear a \"Jornada Avançada\", é possível coletar recompensas adicionais ao completar missões. \n4. Atenção: A \"Jornada Avançada\" desbloqueada neste evento só é válida durante este evento. Peça aos Guardiões do Segredo que consumam com moderação e racionalidade."
  },
  Activity_76218_ActivityName = {
    Text = "Crônica da Chegada"
  },
  Activity_76218_ActivityTips = {
    Text = "Regras do evento:\n1. Após completar as missões especificadas na \"Crônica da Chegada\", os Guardiões do Segredo podem coletar recompensas em \"Crônica da Chegada\".\n2. \"Crônica da Chegada\" está permanentemente disponível.\n3. Após desbloquear a \"Crônica Avançada\", é possível coletar recompensas adicionais ao completar missões.\n4. Atenção: A \"Crônica Avançada\" desbloqueada neste evento só é válida durante este evento. Os Guardiões do Segredo devem consumir com moderação e racionalidade."
  },
  Activity_77970_ActivityName = {Text = "Pólux"},
  Activity_77970_ActivityTips = {
    Text = "<Title:Regras do evento>\n· Durante o evento \"Pólux\", os Guardiões do Segredo podem usar equipes predefinidas pelo sistema que incluam Pólux para experimentar ilimitadamente as fases designadas.\n· Ao experimentar as fases do evento, não é possível ajustar os Corpos Despertados na formação da equipe.\n<Title:Recompensas do evento>\n· Após completar o desafio da fase pela primeira vez, é possível coletar a recompensa de teste na interface do evento.\n"
  },
  Activity_77972_ActivityName = {
    Text = "Shaggai Hipnótico"
  },
  Activity_77972_ActivityTips = {
    Text = "<Title:Regras do evento>\n· Durante o evento \"Inseto Hipnótico\", o Guardião poderá utilizar equipes predefinidas pelo sistema contendo Clemantine para experimentar infinitamente as fases designadas.\n· Ao experimentar as fases do evento, não será possível ajustar os Corpos Despertados na equipe.\n<Title:Recompensas do evento>\n· Após completar o desafio da fase pela primeira vez, será possível receber as recompensas de teste na interface do evento.\n"
  },
  Activity_77974_ActivityName = {
    Text = "Brilho de Mareel"
  },
  Activity_77974_ActivityTips = {
    Text = "<Title:Regras do evento>\n· Durante o evento \"Luz Fria\", os Guardiões poderão usar equipes predefinidas pelo sistema contendo Kepeshiant para experimentar ilimitadamente as fases designadas.\n· Durante a experiência nas fases do evento, não será possível ajustar os Corpos Despertados na formação.\n<Title:Recompensas do evento>\n· Após completar o desafio da fase pela primeira vez, será possível coletar recompensas de teste na interface do evento."
  },
  Activity_77977_ActivityName = {
    Text = "Branca de Neve, a Fada"
  },
  Activity_77977_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Branca de Neve a Fada\", os Guardiões do segredo podem usar formações predefinidas pelo sistema que incluem \"Caraboo\" para experienciar fases designadas um número ilimitado de vezes.\n Ao experienciar as fases do evento, os Corpos Despertos na formação não podem ser ajustados.\n<Title:Recompensas do Evento>\nApós completar o desafio da fase pela primeira vez, você pode reivindicar as recompensas de teste na interface do evento."
  },
  Activity_77979_ActivityName = {
    Text = "Mestre da Explosão"
  },
  Activity_77979_ActivityTips = {
    Text = "<Title:Regras do evento>\n· Durante o evento \"Senhor da Explosão\", o Guardião pode usar equipes predefinidas pelo sistema contendo Kittygra para jogar repetidamente as fases designadas.\n· Ao participar das fases do evento, não é possível ajustar os Corpos Despertados na equipe.\n<Title:Recompensas do evento>\n· Após completar o desafio da fase pela primeira vez, é possível coletar a recompensa de teste na interface do evento."
  },
  Activity_77980_ActivityName = {
    Text = "Teia Eterna"
  },
  Activity_77980_ActivityTips = {
    Text = "<Title:Regras do evento>\nDurante o evento \"Tela Perpetua\", os Guardiões podem usar equipes predefinidas pelo sistema contendo Arachne para experimentar ilimitadamente as fases designadas.\nAo experimentar as fases do evento, não é possível ajustar os Corpos Despertados dentro da equipe.\n<Title:Recompensas do evento>\nApós completar o desafio da fase pela primeira vez, é possível coletar recompensas de teste na interface do evento."
  },
  Activity_77984_ActivityName = {Text = "O Pintor"},
  Activity_77984_ActivityTips = {
    Text = "<Title:Regras do Evento>\n· Durante o evento \"Pintor\", os Guardiões do Segredo podem usar equipes pré-definidas que incluem o Pikman para experimentar níveis designados sem limite. \n· Ao experimentar os níveis do evento, não é possível ajustar os Despertados na formação. \n<Title:Recompensas do Evento>\n· Após completar o desafio do nível pela primeira vez, você pode coletar recompensas de teste na interface do evento."
  },
  Activity_78501_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_78501_ActivityPlot = {
    Text = "Após a compra, \"Faraó Negro\" pode ativar\n<BlueQuality:aprofundamento da personalidade +4, desbloquear superexaltação>"
  },
  Activity_78502_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_78502_ActivityPlot = {
    Text = "Após a compra, \"Aracne\" pode ativar\n<BlueQuality: aprofundamento da personalidade +4, desbloquear superexaltação>"
  },
  Activity_78503_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_78503_ActivityPlot = {
    Text = "Após a compra, \"Kepsante\" pode ativar <BlueQuality:iluminar 3>"
  },
  Activity_78505_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_78505_ActivityPlot = {
    Text = "Após a compra, \"Clementine\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4, Desbloquear Fúria Explosiva Sobrecarregada>"
  },
  Activity_78506_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_78506_ActivityPlot = {
    Text = "Após a compra, \"Faraó Negro\" pode ativar <BlueQuality:iluminar 3>"
  },
  Activity_78507_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_78507_ActivityPlot = {
    Text = "Após a compra, \"Abutre\" pode ativar <BlueQuality:iluminar 3>"
  },
  Activity_78508_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_78508_ActivityPlot = {
    Text = "Após a compra, \"Afogamon\" pode ativar <BlueQuality:iluminar 3>"
  },
  Activity_78509_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_78509_ActivityPlot = {
    Text = "Após a compra, \"Pólux\" pode ativar <BlueQuality:iluminar 3>"
  },
  Activity_78511_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_78511_ActivityPlot = {
    Text = "Após a compra, \"Karabu\" pode ativar\n<BlueQuality:aprofundamento da personalidade +4, desbloquear superexaltação>"
  },
  Activity_78513_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_78513_ActivityPlot = {
    Text = "Após a compra, \"Aracne\" pode ativar <BlueQuality:iluminar 3>"
  },
  Activity_78514_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_78514_ActivityPlot = {
    Text = "Após a compra, \"Pickman\" pode ativar <BlueQuality:iluminar 3>"
  },
  Activity_78515_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_78515_ActivityPlot = {
    Text = "Após a compra, \"Pickman\" pode ativar\n<BlueQuality:aprofundamento da personalidade +4, desbloquear superexaltação>"
  },
  Activity_78516_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_78516_ActivityPlot = {
    Text = "Após a compra, \"Clementine\" pode ativar <BlueQuality:iluminar 3>"
  },
  Activity_78517_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_78517_ActivityPlot = {
    Text = "Após a compra, \"Kepsante\" pode ativar\n<BlueQuality:aprofundamento da personalidade +4, desbloquear superexaltação>"
  },
  Activity_78518_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_78518_ActivityPlot = {
    Text = "Após a compra, \"Abutre\" pode ativar\n<BlueQuality:aprofundamento da personalidade +4, desbloquear superexaltação>"
  },
  Activity_78519_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_78519_ActivityPlot = {
    Text = "Após a compra, \"Shartak\" pode ativar\n<BlueQuality:aprofundamento da personalidade +4, desbloquear superexaltação>"
  },
  Activity_78521_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_78521_ActivityPlot = {
    Text = "Após a compra, \"Pólux\" pode ser ativado\n<BlueQuality:aprofundamento da personalidade +4, desbloquear superexaltação>"
  },
  Activity_78523_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_78523_ActivityPlot = {
    Text = "Após a compra, \"Afogamon\" pode ativar\n<BlueQuality: aprofundamento da personalidade +4, desbloquear superexaltação>"
  },
  Activity_78524_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_78524_ActivityPlot = {
    Text = "Após a compra, \"Lantigos\" pode ser ativado\n<BlueQuality:aprofundamento da personalidade +4, desbloquear superexaltação>"
  },
  Activity_78525_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_78525_ActivityPlot = {
    Text = "Após a compra, \"Castor\" pode ativar\n<BlueQuality:Desenvolvimento da personalidade +4, Desbloquear Fúria Explosiva Sobrecarregada>"
  },
  Activity_78526_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_78526_ActivityPlot = {
    Text = "Após a compra, \"Katygra\" pode ativar <BlueQuality:iluminar 3>"
  },
  Activity_78531_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_78531_ActivityPlot = {
    Text = "Após a compra, \"Shathak\" pode ativar <BlueQuality:iluminar 3>"
  },
  Activity_78532_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_78532_ActivityPlot = {
    Text = "Após a compra, \"Karabu\" pode ativar <BlueQuality:iluminar 3>"
  },
  Activity_78533_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_78533_ActivityPlot = {
    Text = "Após a compra, \"Castor\" pode ativar <BlueQuality:iluminar 3>"
  },
  Activity_78534_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_78534_ActivityPlot = {
    Text = "Após a compra, \"Lantigos\" pode ativar <BlueQuality:iluminar 3>"
  },
  Activity_78536_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_78536_ActivityPlot = {
    Text = "Após a compra, \"Catigura\" pode ativar\n<BlueQuality:aprofundamento da personalidade +4, desbloquear superexaltação>"
  },
  Activity_78651_ActivityName = {
    Text = "Fissão Tranquila"
  },
  Activity_78652_ActivityName = {
    Text = "Cura múltipla: Réplica"
  },
  Activity_78652_ActivityPlot = {
    Text = "Histeria. Chame de mania, chame de destruição da mente; nesta era, o diagnóstico é uma sentença de morte. Felizmente, os cientistas e investigadores da Misaq são possuídos por uma loucura própria: estão determinados a conquistar esse terror."
  },
  Activity_78652_ActivityStageEndContent = {
    Text = "O evento foi encerrado. Atualmente, apenas \"Análise de personalidade\" está disponível."
  },
  Activity_78652_ActivityTips = {
    Text = "<Title:Descrição do evento>\n1. Durante o evento, o Guardião do Segredo poderá coletar a moeda do evento \"Quebra-Cabeça da Memória\" através das atividades limitadas \"Codificação de Memória\", \"Armazenamento de Borda\" e \"Recompensas por Conquista\". Os \"Quebra-Cabeça da Memória\" podem ser usados para comprar itens na \"Análise de Personalidade\", incluindo a Roda do destino SR exclusiva do evento \"Determinação do Bacalhau Prateado\", Núcleo Imaculado e Núcleo de Lumen, entre outros.\n2. Durante o evento, o \"Registro de Operações: Fissão Tranquila\" estará disponível gratuitamente por tempo limitado. Completar os logros do evento também permitirá obter o avatar exclusivo do evento \"Em Nome da Chave de prata: '24'\".\n\n<Title:Período do evento>\n1. 21 de abril 9:00 - 5 de maio 9:00 (GMT+8), todas as atividades do evento estarão disponíveis.\n2. 5 de maio 9:00 - 12 de maio 9:00 (GMT+8), apenas a \"Análise de Personalidade\" e as recompensas por conquista estarão disponíveis.\n\n<Title:Codificação de Memória>\n1. \"Codificação de Memória\" contém 5 estágios, cada um será aberto automaticamente a cada 2 dias.\n2. Cada tentativa consome 120 pontos de Phez, e ao ter sucesso na tentativa, você receberá moedas do evento.\n3. Após concluir um estágio, será desbloqueada a função \"Recriar\" deste estágio. Por favor, note: ao usar a função \"Recriar\", não será possível obter taxa de sincronização.\n4. Você pode usar o apoio da Alumni e a \"Ressonância: Síndrome de Separação\" para ajudá-lo a passar de fase mais facilmente.\n\n<Title:Bonificação Racional>\n1. Se o Guardião do Segredo possuir um Corpo Desperto ou uma Roda do destino específicos (não é necessário estar em combate), poderá obter uma bonificação adicional de queda de \"Quebra-Cabeça da Memória\" nas recompensas das missões dos estágios de \"Codificação de Memória\", conforme descrito a seguir:\nCorpo Desperto \"24\": Despertar Espiritual 0/1/2/3 ou superior, bonificação de 20%/30%/40%/50%.\nRoda do destino SSR \"Restituição do corpo deformado\": Nível de empilhamento 0/1/2/3 ou superior, bonificação de 20%/30%/40%/50%.\nRoda do destino SR \"Determinação do Bacalhau Prateado\": Nível de empilhamento 0/1/2/3 ou superior, bonificação de 20%/30%/40%/50%.\n2. As \"Bonificações Racionais\" de diferentes Corpos Despertos ou Rodas do destino são acumulativas.\n3. Especialmente, as recompensas da primeira conclusão em dificuldade Loucura não são afetadas pela \"Bonificação Racional\".\n\n<Title:Ressonância: Síndrome de Separação>\n1. O Guardião do Segredo pode obter \"Coração dividido\" completando os logros do evento.\n2. Consumindo \"Coração dividido\" para ativar a \"Ressonância: Síndrome de Separação\", você poderá obter os seguintes bônus:\n(1) Tornará o Guardião do Segredo mais forte nas atividades do evento \"Codificação de Memória\" e \"Registro de Operações: Fissão Tranquila\", tornando os desafios mais fáceis.\n(2) Aumentará as recompensas obtidas após completar os desafios de \"Codificação de Memória\".\n(3) Ativará a atividade \"Armazenamento de Borda\".\n\n<Title:Armazenamento de Borda>\n1. Após ativar a ressonância \"Diagnóstico: Esquizofrenia\", você ganhará automaticamente 60 \"Puzzle de Memória α\" por hora, com um máximo de 25 horas armazenáveis.\n2. Após ativar a ressonância \"Sincronização Cognitiva\", você ganhará automaticamente 30 \"Puzzle de Memória β\" por hora, com um máximo de 25 horas armazenáveis.\n\n<Title:Registro de Operações>\n1. Durante o evento, o \"Registro de Operações: Fissão Tranquila\" poderá ser desbloqueado gratuitamente.\n2. Após o término do evento, o progresso do \"Registro de Operações: Fissão Tranquila\" será mantido, e você ainda poderá obter as mesmas recompensas ao completar eventos de investigação não concluídos durante o evento. Se você não desbloqueou o \"Registro de Operações: Fissão Tranquila\" durante o evento, ainda poderá desbloqueá-lo após o término consumindo 7 \"Ponto de partida real\".\n3. Independentemente de estar durante o evento ou não, ao concluir o \"Registro de Operações: Fissão Tranquila\", você poderá obter o \"Sinal: Tudo dela\".\n\n<Title:Compensação de Reedição>\n1. Guardiões do Segredo que já desbloquearam anteriormente o \"Registro de Operações: Fissão Tranquila\" receberão uma compensação de 700 \"Puzzle de Memória α\" ao desbloqueá-lo novamente durante este evento de reedição.\n2. Guardiões do Segredo que já possuem o avatar exclusivo do evento \"Em Nome da Chave de prata: '24'\", ao obtê-lo novamente ele será automaticamente convertido em 1 \"Convite do Incorpóreo\".\n3. Guardiões do Segredo que já possuem o material para ativar a ressonância \"Coração dividido\", cada \"Coração dividido\" adicional será automaticamente convertido em 5000 \"Cupom de ouro rosa\".\n"
  },
  Activity_78652_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_78722_ActivityName = {
    Text = "Maré Sombria e Sons de Insetos · Pré-venda por tempo limitado"
  },
  Activity_78722_ActivityTips = {
    Text = "<Title: Segredo dos Insetos nas Marés Escuras - Pré-venda Temporária>\n·Esta campanha de pré-venda temporária inclui 8 pacotes, sendo o primeiro gratuito e os pacotes de 2 a 8 disponíveis somente após a compra de \"Segredo dos Insetos nas Marés Escuras - Pré-venda Temporária\".\n·Após adquirir \"Segredo dos Insetos nas Marés Escuras - Pré-venda Temporária\", você poderá receber imediatamente a recompensa do segundo pacote; os pacotes subsequentes só poderão ser resgatados após esperar um determinado período de tempo.\n·A compra de \"Segredo dos Insetos nas Marés Escuras - Pré-venda Temporária\" tem limite de tempo e não será mais possível adquiri-la após o prazo. Por favor, compre com antecedência, agente secreto, antes das 9:00 do dia 7 de abril."
  },
  Activity_78776_ActivityName = {
    Text = "Gênesis Dama do Mar Profundo"
  },
  Activity_78776_ActivityTips = {
    Text = "<Title:Regras da Atividade>\n· Durante o período da atividade \"Lady do Mar Profundo Primordial\", os Guardiãs da Verdade poderão utilizar equipes predefinidas pelo sistema contendo a Lady do Mar Profundo Primordial para repetidamente experimentar as fases designadas.\n· Ao experimentar as fases da atividade, não será possível ajustar os Corpos Despertados dentro da formação da equipe.\n<Title:Recompensas da Atividade>\n· Após completar o desafio da fase pela primeira vez, será possível receber as recompensas de teste na interface da atividade."
  },
  Activity_78777_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_78777_ActivityPlot = {
    Text = "Após a compra, \"Dama do Mar Profundo Primordial\" pode ativar <BlueQuality:iluminar 3>"
  },
  Activity_78778_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_78778_ActivityPlot = {
    Text = "Após a compra, \"Dama do Mar Profundo Primordial\" pode ativar\n<BlueQuality:aprofundamento da personalidade +4, desbloquear superexaltação>"
  },
  Activity_78790_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_78791_ActivityName = {
    Text = "Quando as montanhas nevadas derretem · Recriação"
  },
  Activity_78791_ActivityPlot = {
    Text = "As neves de Elworth nunca derretem, assim como seu ódio.\nQuando as mãos do futuro e do passado se entrelaçam, o guerreiro levantará a espada, lançando um ataque de vingança contra o destino.\nQuando ela enfrenta as ondas negras, você é sua bandeira"
  },
  Activity_78791_ActivityStageEndContent = {
    Text = "Evento encerrado, apenas disponível para \"Boca da Montanha\""
  },
  Activity_78791_ActivityTips = {
    Text = "<Title:Descrição do evento>\n1. Durante a atividade, o Guardião do Segredo pode coletar três tipos de \"Botões de Flor\" através da jogabilidade limitada \"Coração da Fera\" e \"Recompensas de Conquista\". Os \"Botões de Flor\" podem ser trocados em \"Boca Gigante da Montanha\" para obter recompensas de itens, incluindo a roda de destino SR exclusiva da atividade \"Espera até a Montanha de Neve Derreter\", Núcleo Imaculado, Núcleo de Lumen, Fragmentos de Pedra Sábia e Cristal de Mimese, entre outros.\n2. Durante a atividade, o \"Registro Especial: O Retornado de Elworth\" estará disponível gratuitamente.\n\n<Title:Período da Atividade>\n1. De 19 de maio 9:00 até 2 de junho 9:00 (GMT+8), todo o conteúdo da atividade estará disponível.\n2. De 2 de junho 9:00 até 9 de junho 9:00 (GMT+8), apenas \"Boca Gigante da Montanha\" e \"Recompensas de Conquista\" estarão disponíveis, os demais conteúdos terão terminado e não poderão mais ser acessados.\n\n<Title:Coração da Fera>\n1. \"Coração da Fera\" contém 5 estágios, cada um será liberado automaticamente a cada 2 dias.\n2. Cada desafio consome 120 pontos de lipoferrina, e ao ter sucesso no desafio você receberá a moeda da atividade \"Brotinho congelado\", \"Brotinho de prata com geada\" e \"Botão de sol\".\n3. Após concluir um estágio, será desbloqueada a função \"Recriar\" deste estágio. Por favor, note: ao usar a função \"Recriar\", não será possível obter taxa de sincronização.\n4. Você pode usar o apoio dos Alumni e o \"Ressonância: Montanha Devoradora\" para ajudá-lo a passar pelos estágios com mais facilidade.\n5. No segundo dia após o estágio ser desbloqueado, será liberada a dificuldade Loucura deste estágio. Ao completar pela primeira vez a dificuldade Loucura, você receberá uma recompensa generosa em moedas da atividade.\n6. Por favor, note: os desafios na dificuldade Loucura não consomem lipoferrina, não podem ser recriados e após a primeira conclusão, os desafios repetidos não darão mais recompensas em moedas da atividade.\n\n<Title:Bônus de Botões de Flor>\n1. Se o Guardião do Segredo possuir um determinado Corpo Desperto ou Roda do destino (não é necessário equipar), poderá obter um bônus adicional na recompensa de missões do estágio \"Coração da Fera\" para \"Brotinho congelado\", \"Brotinho de prata com geada\" e \"Botão de sol\" (incluindo recriação), conforme segue:\nCorpo Desperto \"Helot: Catena\": Despertar Espiritual 0/1/2/3 ou mais, bônus de 20%/30%/40%/50%\nRoda do destino SSR \"Afundar no Carmesim\": Nível de empilhamento 0/1/2/3 ou mais, bônus de 20%/30%/40%/50%\nRoda do destino SR \"Espera até a Montanha de Neve Derreter\": Nível de empilhamento 0/1/2/3 ou mais, bônus de 20%/30%/40%/50%\n2. Os bônus de \"Bônus de Botões de Flor\" de diferentes Corpos Despertos ou Rodas do destino são acumulativos.\n3. Especialmente, as recompensas do primeiro desafio na dificuldade Loucura não são afetadas pelo \"Bônus de Botões de Flor\".\n\n<Title:Ressonância: Montanha Devoradora>\n1. O Guardião do Segredo pode obter \"Coração dividido\" completando os logros da atividade.\n2. Consumindo o \"Coração dividido\", ative a \"Ressonância: Montanha Devoradora\", permitindo que o Guardião do Segredo fique mais forte na jogabilidade da atividade \"Coração da Fera\" e os desafios sejam mais fáceis.\n\n<Title:Boca Gigante da Montanha>\n1. \"Boca Gigante da Montanha\" possui um total de três lojas de troca, os horários de início são os seguintes:\n\"Ambição Devoradora\" começa às 9h do dia 19 de maio.\n\"Intenção de Vingança\" começa às 9h do dia 21 de maio.\n\"Esperança de Renascimento\" começa às 9h do dia 23 de maio.\n2. Cada troca consome 750 \"Brotinho congelado\"/\"Brotinho de prata com geada\"/\"Botão de sol\", e aleatoriamente recebe cinco recompensas de itens dentro da loja.\n3. As recompensas de itens em cada loja de troca são divididas em \"Item Especial\" e \"Item comum\". Ao reiniciar, a quantidade restante dos Itens Especiais pode ser redefinida para o limite máximo. As regras específicas são as seguintes:\n(1) Primeiras 2 reinicializações: quando não houver mais Itens Especiais disponíveis, o Guardião do Segredo pode escolher reiniciar, após o que a quantidade restante dos Itens Especiais e dos Itens Comuns será redefinida para o limite máximo; também pode optar por continuar trocando, e quando não houver mais Itens Comuns disponíveis, será necessário reiniciar para continuar trocando.\n(2) A partir da 3ª reinicialização: só será possível reiniciar quando não houver mais Itens Comuns disponíveis, a reinicialização redefinirá a quantidade restante dos Itens Comuns para o limite máximo, os Itens Especiais não serão mais reiniciados.\n4. Após as 9:00 de 9 de junho (GMT+8), os \"Botões de Flor\" restantes não trocados serão recuperados na proporção de cada troca convertida em \"Cupom de ouro rosa*40\". Por favor, fique atento para verificar seu e-mail.\n\n<Title:Registro Especial>\n1. Durante a atividade, o \"Registro Especial: O Retornado de Elworth\" estará disponível gratuitamente. Após concluir o \"Registro Especial: O Retornado de Elworth\", você poderá obter na recompensa de conquista a Roda do destino SR exclusiva da atividade \"Espera até a Montanha de Neve Derreter\" e outras recompensas. As recompensas de conquista estarão disponíveis apenas durante a atividade, após o término não será possível completar ou coletar.\n2. Após o término da atividade, o progresso do \"Registro Especial: O Retornado de Elworth\" será mantido. Se você não desbloqueou o \"Registro Especial: O Retornado de Elworth\" durante a atividade, ainda poderá desbloqueá-lo após o término consumindo 7 \"Ponto de partida real\".\n3. Independentemente de estar durante ou não a atividade, após concluir o \"Registro Especial: O Retornado de Elworth\", você poderá obter o \"Sinal: Iluminação das Montanhas\"."
  },
  Activity_78791_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_79851_ActivityName = {
    Text = "Resplendor Prateado: Partida - Edição Especial"
  },
  Activity_79851_ActivityPlot = {
    Text = "A radiância de Prata concede Bênçãos sinceras à jornada de cada Guardião de novo nascido curado. Que a Chave de Prata ilumine o seu caminho.\n*Após a compra, pode ser usado em \"Suprimentos – Consumíveis.\""
  },
  Activity_80163_ActivityName = {
    Text = "Paciente esquizofrênico·Ultra"
  },
  Activity_80163_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Paciente Fragmentado · Dimensão\", os Guardiões podem usar equipes predefinidas pelo sistema que incluem \"24\" para experimentar níveis designados infinitamente.\nAo experimentar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não são permitidos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, os jogadores podem reivindicar recompensas de teste na interface do evento."
  },
  Activity_80164_ActivityName = {
    Text = "Paciente esquizofrênico · Carne e sangue"
  },
  Activity_80164_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Paciente esquizofrênico · Carne e sangue\", Guardiões do segredo podem usar equipes predefinidas pelo sistema que incluem \"24\" para experimentar níveis designados infinitamente.\nAo experimentar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não são permitidos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, os jogadores podem reivindicar recompensas de teste na interface do evento."
  },
  Activity_80165_ActivityName = {
    Text = "Paciente esquizofrênico·mar profundo"
  },
  Activity_80165_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Paciente esquizofrênico·mar profundo\", Guardiões do segredo podem usar equipes predefinidas pelo sistema que incluem \"24\" para experimentar níveis designados um número ilimitado de vezes.\nAo jogar os níveis do evento, ajustes no Corpo Desperto na formação da equipe não podem ser feitos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, você pode reivindicar recompensas de teste na interface do evento."
  },
  Activity_80166_ActivityName = {
    Text = "Paciente esquizofrênico·Caos"
  },
  Activity_80166_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Paciente esquizofrênico·Caos\", os Guardiões podem usar equipes predefinidas pelo sistema contendo \"24\" para experimentar níveis designados um número ilimitado de vezes.\nAo jogar os níveis do evento, ajustes no Corpo Desperto na formação da equipe não podem ser feitos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio de um nível pela primeira vez, você pode reivindicar recompensas de demonstração na interface do evento."
  },
  Activity_80167_ActivityName = {
    Text = "Ceifadora de Almas"
  },
  Activity_80167_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Ceifadora de Almas\", os Guardiões podem usar equipes predefinidas pelo sistema que incluem Helot: Catena para experimentar níveis designados infinitamente.\nAo experimentar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não são permitidos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, os jogadores podem reivindicar recompensas de demonstração na interface do evento."
  },
  Activity_80311_ActivityName = {
    Text = "Homenagem à Jornada · Crônica das Estrelas II"
  },
  Activity_80311_ActivityPlot = {
    Text = "Um pedaço de memória selado e arquivado, uma jornada registrada no passado. Em momentos de lembrança, não se esqueça de oferecer sua reverente Visita."
  },
  Activity_80312_ActivityName = {
    Text = "Jornada de Recuperação"
  },
  Activity_80312_ActivityTips = {
    Text = "Regras do evento:\n1. Após completar as missões designadas da \"Viagem Terapêutica\", os Guardiões do Segredo podem coletar recompensas em \"Viagem Terapêutica\".\n2. \"Viagem Terapêutica\" está permanentemente disponível.\n3. Após desbloquear a \"Viagem Avançada\", é possível coletar recompensas adicionais ao completar missões.\n4. Aviso: A \"Viagem Avançada\" desbloqueada neste evento só é válida durante este evento. Os Guardiões do Segredo devem consumir com moderação e consciência."
  },
  Activity_81019_ActivityName = {
    Text = "Viagem Extraordinária de Limpeza"
  },
  Activity_81019_ActivityPlot = {
    Text = "Quem percorre a onírica Cardas, limpando o lixo para seu mestre?\nÉ a Karen～ É a Karen!\nLimpar a Fusão～ Ventilação dos Sonhos～ Desinfecção dimensional～ Deixando tudo brilhando de limpo～\nAfinal, quando se trata de limpeza, eu, Karen, sou profissional!\nGostaria de tentar, Mestre? Vou te ensinar tudo o que sei sobre limpeza, sem esconder nada!"
  },
  Activity_81019_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\n1. Durante o evento, Guardiões do segredo podem participar do \"Progresso de Limpeza\" e coletar \"Ferramentas de Limpeza\".\n2. Quando as \"Ferramentas de Limpeza\" acumularem até uma certa quantidade, recompensas generosas podem ser resgatadas em \"Subsídio Antipoeira\", incluindo o avatar exclusivo do evento \"Mestre de Limpeza\", Prata, Núcleo Imaculado, Fragmentos de Pedra Sábia e mais.\n\n<Title: Progresso de Limpeza>\n1. \"Progresso de Limpeza\" contém múltiplos tipos de missões de Limpeza. Guardiões do segredo podem completar missões de Limpeza para coletar \"Ferramentas de Limpeza\". Uma recompensa adicional está disponível após completar todos os tipos de missões de Limpeza a cada dia!\n2. Durante o evento, uma Trama oculta será reproduzida cada vez que um novo tipo de missão de Limpeza for completado pela primeira vez.\n3. O \"Progresso de Limpeza\" será Atualizado e reiniciado diariamente às 9:00 (GMT+8) durante o evento.\n\n<Title: Subsídio Antipoeira>\n1. Guardiões do segredo podem resgatar recompensas correspondentes ao acumular \"Ferramentas de Limpeza\". Recompensas generosas de materiais podem ser resgatadas a cada 1.000 \"Ferramentas de Limpeza\" acumuladas. Acumular um total de 10.000 \"Ferramentas de Limpeza\" concederá o avatar exclusivo da Viagem Maravilhosa de Limpeza \"Mestre de Limpeza\".\n\n<Title:O presente de agradecimento de Karen>\nDurante o evento, você pode fazer check-in em \"O presente de agradecimento de Karen\" para receber os presentes que Karen preparou para os Guardiões do segredo!\n\n<Title:Duração do Evento>\nEste evento está disponível apenas de 28 de abril, 9:00 - 12 de maio, 9:00 (GMT+8). O evento terminará após 12 de maio, 9:00 (GMT+8). Lembrem-se de resgatar as recompensas em \"Subsídio Antipoeira\", Guardiões do segredo!"
  },
  Activity_81019_BannerText = {
    Text = "Evento Especial por Tempo Limitado!"
  },
  Activity_81178_ActivityName = {
    Text = "Na chuva torrencial, balançando suavemente"
  },
  Activity_81178_ActivityPlot = {
    Text = "Uma chuva torrencial despencava do céu sombrio, açoitando a superfície do mar com um estrépito implacável.\nRelâmpagos impiedosos rugiam à vontade, anunciando a chegada de um terror sem limites sob as ondas.\nO magnífico Nautilus balançava Frágil como um infante titubante em meio às marés revoltas.\nNinguém sabia que Destino os aguardava, assim como é somente quando o mar caprichoso Libera sua raiva que se compreende verdadeiramente quão insignificante se é."
  },
  Activity_81178_ActivityStageEndContent = {
    Text = "O evento foi Concluído. Atualmente, apenas \"Tesouros da Tripulação\" está disponível."
  },
  Activity_81178_ActivityTips = {
    Text = "<Title:Descrição do evento>\nDurante o evento, o Guardião poderá coletar a moeda do evento \"Bandeira de Sinalização\" através das jogabilidades temporárias \"Perdido nas Profundezas\" e \"Recompensas de Conquistas\". As \"Bandeiras de Sinalização\" poderão ser trocadas por recompensas em \"Tesouros da Tripulação\", incluindo a Roda do destino SR exclusiva do evento \"Navegador no Mar\", Núcleo de Lumen, Núcleo Imaculado, Fragmentos de Pedra Sábia, Cristal de Mimese e outros.\n\n<Title:Perdido nas Profundezas>\n1. \"Perdido nas Profundezas\" contém 9 estágios de materiais que não exigem exploração e vão direto para a batalha, sendo aberto 1 estágio por dia.\n2. Cada desafio consome 120 pontos de lipídeo, e ao vencer o desafio você receberá materiais de desenvolvimento e moedas do evento.\n3. Após concluir um estágio, será desbloqueada a função \"Recriar\" deste estágio. Por favor, note: ao usar a função \"Recriar\", não será possível obter taxa de sincronização.\n4. Você poderá usar o Apoio de batalha para ajudá-lo a passar os estágios mais facilmente.\n\n<Title:Bônus de Bandeira de Sinalização>\n1. Quando o Guardião possuir Corpos Despertos ou Rodas do destino específicas (não é necessário colocá-los em combate), poderá obter bônus adicionais na quantidade de \"Bandeiras de Sinalização\" obtidas nas recompensas das missões dos estágios de \"Perdido nas Profundezas\" (incluindo recriação). Os bônus específicos são os seguintes:\nCorpo Desperto \"Corposant\": Despertar Espiritual 0/1/2/3 ou mais, bônus de 20%/30%/40%/50%\nRoda do destino SSR \"Navegador Flamenjante\": Nível de empilhamento 0/1/2/3 ou mais, bônus de 20%/30%/40%/50%\nRoda do destino SR \"Navegador no Mar\": Nível de empilhamento 0/1/2/3 ou mais, bônus de 20%/30%/40%/50%\n2. Os bônus de \"Bandeira de Sinalização\" de diferentes Corpos Despertos ou Rodas do destino são acumulativos.\n3. Especialmente, as recompensas da primeira conclusão em dificuldade Loucura não serão afetadas pelos bônus acima.\n\n<Title:Tesouros da Tripulação>\n1. Cada \"Entregar as Bandeiras\" consumirá 750 \"Bandeiras de Sinalização\", aleatoriamente obtendo cinco recompensas dentre os itens de \"Tesouros da Tripulação\".\n2. As recompensas em itens de \"Tesouros da Tripulação\" são divididas em dois tipos: \"Item Especial\" e \"Item comum\". Ao reiniciar, a quantidade restante dos \"Itens Especiais\" poderá ser redefinida para o limite máximo. As regras específicas são as seguintes:\n(1) Primeiras 5 reinicializações: quando não houver mais quantidade restante dos \"Itens Especiais\", o Guardião poderá escolher reiniciar, após o que a quantidade restante dos \"Itens Especiais\" e dos \"Itens Comuns\" será redefinida para o limite máximo; também poderá optar por continuar trocando, e quando não houver mais quantidade restante dos \"Itens Comuns\", será necessário reiniciar para continuar trocando.\n(2) A partir da 6ª reinicialização: só será possível reiniciar quando não houver mais quantidade restante dos \"Itens Comuns\", e ao reiniciar a quantidade restante dos \"Itens Comuns\" será redefinida para o limite máximo, enquanto os \"Itens Especiais\" não serão mais reiniciados.\n\n<Title:Tempo do evento>\n1. De 09:00 de 5 de maio até 09:00 de 19 de maio (GMT+8), todos os conteúdos mencionados na descrição do evento estarão disponíveis.\n2. De 09:00 de 19 de maio até 09:00 de 26 de maio (GMT+8), apenas \"Tesouros da Tripulação\" e \"Recompensas de Conquistas\" permanecerão disponíveis, enquanto os demais conteúdos terão terminado e não poderão mais ser acessados.\n3. Após 09:00 de 26 de maio (GMT+8), as \"Bandeiras de Sinalização\" restantes que não foram resgatadas serão recicladas na proporção de 40 Cupom de ouro rosa por bandeira. Por favor, preste atenção para verificar seu e-mail."
  },
  Activity_81178_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_81179_ActivityName = {
    Text = "Última Navegação"
  },
  Activity_81771_ActivityName = {
    Text = "A sombra que espreita o Reino Divino"
  },
  Activity_81771_ActivityPlot = {
    Text = "Ninguém vislumbrou a santíssima luz do Reino Divino, mas através da verdade acidentalmente revelada, as pessoas conseguem perceber a sombra do Reino Divino.\nEle está ali, sempre esteve ali, e incontáveis devotos farão com que ele realmente desça.\nNão importa quão graves pecados devam ser cometidos como preço."
  },
  Activity_81771_ActivityStageEndContent = {
    Text = "Evento encerrado"
  },
  Activity_81771_ActivityTips = {
    Text = "<Title:Maré Inquieta>\n\"Maré Inquieta\" contém 7 estágios. Os 3 primeiros estarão disponíveis no primeiro dia do evento, e a cada 3 dias será aberto 1 novo estágio. Cada estágio oferece recompensas diferentes e generosas!\nCada tipo de \"Maré Inquieta\" possui muitos grupos. Sempre que um grupo de um certo tipo for derrotado por qualquer Guardião, a quantidade de grupos desse tipo será reduzida em 1. Quando todos os grupos desse tipo forem eliminados, o estágio correspondente será encerrado permanentemente.\nCada Guardião pode repelir no máximo 20 vezes os grupos de \"Maré Inquieta\" por dia, e o número será redefinido diariamente às 9:00 (GMT+8) durante o período do evento.\nCada estágio oferece Relíquias diferentes, que fornecerão poderosos aumentos.\nTodos os estágios exigem escolher um companheiro de apoio. Durante todo o evento, cada Guardião que esteja mutuamente seguindo poderá oferecer apoio somente uma vez.\nO Guardião precisa ter concluído pelo menos a Operação de Investigação 2-9 para participar deste evento.\n\n<Title:Compensação de Nível>\nEm \"Dar uma espiada nas sombras do Reino Divino: Maré Inquieta\", existe um mecanismo de compensação de nível, para que todos os Guardiões possam juntos resistir à invasão!\nAs regras da compensação de nível são as seguintes:\nNa equipe de investigação, se o nível de um desperto for inferior a 60, ele será compensado para o nível 60 durante este desafio.\nNa equipe de investigação, se o nível de habilidade de um desperto for inferior a 5, ele será compensado para o nível 5 durante este desafio.\nNa equipe de investigação, se o nível de \"Presságio de Loucura\" de um desperto for inferior a 6, ele será compensado para o nível 6 durante este desafio.\nNa equipe de investigação, se o nível de \"Afinidade Espiritual\" de um desperto for inferior a 5, ele será compensado para o nível 5 durante este desafio.\nSe o nível do Guardião for inferior a 60, ele será compensado para o nível 60 durante este desafio.\n\n<Title:Missão Temporária>\nDurante o evento, ao acumular 30 vitórias contra a \"Maré Inquieta\", você concluirá a missão temporária e receberá 1 \"Vale de Roupa Fantástica Simples (1ª fase)\"!\nEntre 9:00 de 26 de maio a 9:00 de 9 de junho (GMT+8), você poderá usar o \"Vale de Roupa Fantástica Simples (1ª fase)\" na \"Loja: Encomenda de Traje\" para resgatar trajes simples.\nMais formas de obter o \"Vale de Roupa Fantástica Simples (1ª fase)\" podem ser encontradas na comunidade e nos anúncios."
  },
  Activity_81771_BannerText = {
    Text = "Evento Especial por Tempo Limitado!"
  },
  Activity_83305_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_83306_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_83307_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_83308_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_83309_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_83310_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_83311_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_83312_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_83313_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_83314_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_83315_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_83316_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_83317_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_83318_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_83319_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_83320_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_83321_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_83322_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_83323_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_83324_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_83325_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_83326_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_83327_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_83328_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_83329_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_83330_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_83331_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_83332_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_83333_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_83334_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_83335_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_83336_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_83337_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_83338_ActivityName = {
    Text = "Abismo de corrosão"
  },
  Activity_84175_ActivityName = {
    Text = "Ritmo da Jornada"
  },
  Activity_84175_ActivityTips = {
    Text = "Regras do Evento:\n1. Resgate recompensas em Crônica Recursiva ao concluir as tarefas designadas.\n2. As tarefas são agrupadas, com um grupo sendo desbloqueado diariamente após o início do evento.\n3. Desbloquear Peregrinação Arquivos concede recompensas adicionais pela conclusão de tarefas.\n4. Observação: A ativação de Peregrinação Arquivos só tem efeito neste único evento de Diário do Guardião do Segredo."
  },
  Activity_84176_ActivityName = {
    Text = "Jornada do Fio Temporal"
  },
  Activity_84176_ActivityTips = {
    Text = "Regras do Evento:\n1. Resgate recompensas em Viagem Temporal ao concluir as tarefas designadas.\n2. As tarefas são agrupadas, com um grupo sendo desbloqueado diariamente após o início do evento.\n3. Desbloquear Arquivo Avançado concede recompensas adicionais pela conclusão de tarefas.\n4. Observação: A ativação de Arquivo Avançado só tem efeito neste único evento de Diário do Guardião do Segredo."
  },
  Activity_89008_ActivityName = {
    Text = "Seguir dimensões em eco"
  },
  Activity_89008_ActivityPlot = {
    Text = "Ela atravessou incontáveis Dimensões, incontáveis mundos, e vivenciou incontáveis esperanças e desesperos, mas ela nunca vai parar. Porque ela sabe exatamente onde está seu destino — onde quer que você esteja."
  },
  Activity_89008_ActivityTips = {
    Text = "<Title:Resumo>\n1. Durante o evento, os Guardiões podem receber as recompensas diárias de login em \"Seguindo através das dimensões\" após fazer login a cada dia.\n2. As recompensas serão desbloqueadas sequencialmente conforme o número de dias de login acumulados dos Guardiões, e o check-in diário será resetado às 9h (GMT+8).\n\n<Title:Tarefas Temporárias>\nDurante o evento, ao fazer login acumulado por 7 dias, você poderá completar uma tarefa temporária e ganhar \"Vale de Roupa Fantástica Simples (1ª fase)\" *1!\nEntre 26 de maio às 9:00 e 9 de junho às 9:00 (GMT+8), você poderá usar o \"Vale de Roupa Fantástica Simples (1ª fase)\" em \"Loja: Pedidos de Traje Ilusório\" para resgatar trajes ilusórios simples.\nMais formas de obter o \"Vale de Roupa Fantástica Simples (1ª fase)\" podem ser encontradas nas comunidades e anúncios."
  },
  Activity_89008_BannerText = {
    Text = "Check-in para receber muitos Núcleos Imaculados"
  },
  Activity_89576_ActivityName = {
    Text = "Que a esperança germine novamente"
  },
  Activity_89576_ActivityPlot = {
    Text = "Faça login diariamente para receber a Roda do Destino SSR comemorativa \"Renascido na Terra em Ruínas\", totalizando 16 unidades!"
  },
  Activity_89576_ActivityTips = {
    Text = "<Title:Resumo>\nO mundo está em colapso. Neste mundo, o desespero é a norma, a dor é a norma. Eu devo me acostumar. Mas... ainda há calor escondido em meu coração, esperando romper o peito e emergir.\n\n<Title:Regras do evento>\n· Durante o evento, após fazer login diariamente, o Guardião do Segredo pode receber em \"Que a Esperança Renasça\" a Roda do Destino SSR comemorativa \"Renascido na Terra em Ruínas\", totalizando 16 recompensas no total.\n· As recompensas serão desbloqueadas de acordo com o login cumulativo do Guardião do Segredo, e as recompensas diárias serão atualizadas às 9h (GMT+8).\n\n."
  },
  Activity_89576_BannerText = {
    Text = "Roda do destino SSR Limitada Grátis"
  },
  Activity_89729_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_89730_ActivityName = {
    Text = "Prisioneiro da Imagem"
  },
  Activity_89730_ActivityPlot = {
    Text = "Pássaro, pássaro, por que há algemas partidas em seus pés?\nPássaro, pássaro, por que você canta solitariamente nas alturas?\nLivre-se dos espinhos, fuja da gaiola, você voa sobre as areias infinitas, mas seu canto triste não cessa. Afinal, quem é o companheiro fiel que você procura? Afinal, onde fica a verdadeira terra natal que você busca?"
  },
  Activity_89730_ActivityStageEndContent = {
    Text = "Evento encerrado, disponível apenas para \"Desejo de Sabedoria\""
  },
  Activity_89730_ActivityTips = {
    Text = "<Title:Descrição do evento>\n1. Durante o evento, o Guardião pode coletar moedas de evento \"Livro de Conhecimento Comum\", \"Livro de Conhecimento Matemático\" e \"Livro de Conhecimento Literário\" através das atividades limitadas \"Além do horizonte\", \"Navegação nos Sonhos\" e \"Recompensas por Conquistas\". As moedas mencionadas podem ser utilizadas na loja \"Desejo de conhecimento\" para adquirir itens, incluindo a Roda do destino SR exclusiva do evento \"Pena Solitária\", Núcleo de Lumen, Núcleo Imaculado, etc.\n2. Durante o evento, o capítulo \"Visão de Sonhos Estranhos: Além do horizonte Parte um\" estará disponível gratuitamente por tempo limitado. Completar as conquistas do evento também permitirá obter o avatar exclusivo \"Com a Chave de prata: Castor\"!\n\n<Title:Período do evento>\n1. 2 de junho 9:00 - 16 de junho 9:00 (GMT+8), todas as atividades do evento estarão disponíveis.\n2. 16 de junho 9:00 - 23 de junho 9:00 (GMT+8), apenas a loja \"Desejo de conhecimento\" e as recompensas por conquistas estarão disponíveis.\n\n<Title:Além do horizonte>\n1. \"Além do horizonte\" possui 7 estágios, um novo estágio será liberado automaticamente a cada 1 dia.\n2. Cada tentativa consome 120 pontos de Menophin, e ao ter sucesso na batalha, você receberá moedas de evento.\n3. Após concluir um estágio, será desbloqueada a função \"Recriar\" deste estágio. Por favor, note: ao utilizar a função \"Recriar\", não será possível obter taxa de sincronização.\n4. Você pode utilizar o apoio dos Alumni para facilitar a passagem.\n\n<Title:Desejo de conhecimento>\nExistem três lojas em \"Desejo de conhecimento\", os horários de abertura são os seguintes:\n\"Disciplinas eletivas gerais\": aberto às 9:00 do dia 2 de junho.\n\"Classe optativa de ciências\": aberto às 9:00 do dia 4 de junho.\n\"Classe optativa de literatura\": aberto às 9:00 do dia 6 de junho.\nDentro das lojas, você pode selecionar os itens desejados e comprá-los diretamente.\n\n<Title:Bonificação do evento>\n1. Se o Guardião possuir Corpos Despertos ou Rodas do destino específicas (não é necessário equipá-los), poderá obter bônus adicional nas recompensas das missões dos estágios \"Além do horizonte\", incluindo \"Livro de Conhecimento Comum\", \"Livro de Conhecimento Matemático\" e \"Livro de Conhecimento Literário\". Os detalhes do bônus são os seguintes:\nCorpo Desperto \"Castor\": com Despertar Espiritual em 0/1/2/3 ou mais, o bônus será de 20%/30%/40%/50%.\nRoda do destino SSR \"Liberdade Inquebrável\": com Nível de empilhamento em 0/1/2/3 ou mais, o bônus será de 20%/30%/40%/50%.\nRoda do destino SR \"Pena Solitária\": com Nível de empilhamento em 0/1/2/3 ou mais, o bônus será de 20%/30%/40%/50%.\n2. Os bônus de diferentes Corpos Despertos ou Rodas do destino são acumulativos.\n3. Especialmente, as recompensas da primeira conclusão em dificuldade Loucura não são afetadas pelos bônus do evento.\n\n<Title:Navegação nos Sonhos>\n1. A cada hora você receberá automaticamente 60 \"Livros de Conhecimento Comum\", podendo acumular no máximo 25 horas.\n\n<Title:Visão de Sonhos Estranhos>\n1. Durante o evento, o capítulo \"Visão de Sonhos Estranhos: Além do horizonte Parte um\" estará disponível gratuitamente.\n2. Após o término do evento, o progresso de investigação do capítulo \"Visão de Sonhos Estranhos: Além do horizonte Parte um\" será mantido. Após o término do evento, mesmo que não tenha concluído todos os eventos de investigação durante o evento, você ainda poderá obter recompensas de investigação idênticas às do período do evento. Caso não tenha desbloqueado o capítulo \"Visão de Sonhos Estranhos: Além do horizonte Parte um\" durante o evento, ainda será possível desbloqueá-lo após o término do evento consumindo \"Ponto de partida real\" *7.\n3. Independentemente de ter sido desbloqueado durante o evento ou não, ao concluir o capítulo \"Visão de Sonhos Estranhos: Além do horizonte Parte um\", você poderá obter \"Chave: Desvio do Destino\"."
  },
  Activity_89730_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_89899_ActivityName = {
    Text = "Costura de Roupa Fantasma"
  },
  Activity_89899_ActivityTips = {
    Text = "<Title:Breve introdução do evento>\n1. Durante o evento, os Guardiões do Segredo poderão realizar extrações utilizando o \"Espelho Único de Visão Fantasma\". A quantidade necessária de \"Espelhos Únicos de Visão Fantasma\" aumentará a cada extração.\n2. A Roupa Fantasma da Chave de Prata poderá ser obtida a partir da 5ª extração. Ao completar 10 extrações, garantirá receber a Roupa Fantasma da Chave de Prata desta edição.\n3. Após o término do evento, caso ainda reste algum \"Espelho Único de Visão Fantasma\", ele será automaticamente convertido em líquido de origem.\n\n."
  },
  Activity_89899_BannerText = {
    Text = "Evento de Jogo por Tempo Limitado!"
  },
  Activity_90052_ActivityName = {
    Text = "Cérebro Corrompido"
  },
  Activity_90052_ActivityTips = {
    Text = "<Title:Regras do evento>\n· Durante o evento \"Cérebro em decomposição\", os guardiões poderão utilizar equipes predefinidas contendo \"Dol - Fusão\" para experimentar ilimitadamente as fases designadas.\n· Ao experimentar as fases do evento, não será possível ajustar os corpos despertos na equipe.\n<Title:Recompensas do evento>\n· Após concluir o desafio da fase pela primeira vez, será possível coletar a recompensa de teste na interface do evento."
  },
  Activity_90493_ActivityName = {
    Text = "Treino de Combate"
  },
  Activity_90493_ActivityTips = {
    Text = "Regras do Evento:\n1. Guardiões do segredo podem aprender e praticar conteúdo de combate relevante nas Fases correspondentes.\n2. Quando os Guardiões do segredo Concluírem as Fases de treinamento prático correspondentes, recompensas podem ser reivindicadas em \"Treinamento Prático.\""
  },
  Activity_90861_ActivityName = {
    Text = "Caminho Conjugado do Destino"
  },
  Activity_90861_ActivityTips = {
    Text = "<Title: Caminho Conjugado do Destino>\n·Esta Jornada por Tempo Limitado contém 8 pacotes, dos quais o primeiro pode ser coletado gratuitamente. Os pacotes 2 a 8 precisam ser adquiridos após a compra de \"Caminho Conjugado do Destino\".\n·Após a compra de \"Caminho Conjugado do Destino\", você pode imediatamente coletar a recompensa do segundo pacote; os pacotes subsequentes precisam esperar um certo tempo antes de serem coletados.\n·Ao comprar \"Caminho Conjugado do Destino\" antes das 9:00 do dia 20 de abril, você também receberá recompensas adicionais: ícone exclusivo \"Tecelão do Destino\" e \"Convite do Incorpóreo\" ×10! Compras feitas após as 9:00 do dia 20 de abril não receberão recompensas exclusivas limitadas.\n·Após a compra, a duração desta Jornada por Tempo Limitado se tornará permanente, e o evento será encerrado no dia seguinte após a coleta de todos os pacotes.\n·A compra de \"Caminho Conjugado do Destino\" tem um limite de tempo, e após o prazo, não será mais possível adquirir. Por favor, o Guardião deve comprar com cautela antes das 9:00 do dia 18 de maio."
  },
  Activity_90861_BannerText = {
    Text = "Jornada Especial da Atividade por Tempo Limitado!"
  },
  Activity_90863_ActivityName = {
    Text = "Miríade de Desejos"
  },
  Activity_90863_ActivityTips = {
    Text = "<Title:Miríade de Desejos>\nEste evento do Diário do Guardião do Segredo vem com 8 pacotes de presentes; o primeiro pacote pode ser resgatado gratuitamente.\nApós adquirir \"Miríade de Desejos\", você pode resgatar imediatamente o 2º pacote de presentes e desbloquear os pacotes 3–8 após períodos de espera específicos.\nCompre antes de 24 de Agosto às 9:00 para receber adicionalmente o avatar exclusivo \"Ardil em Movimento\" e \"Convite do Incorpóreo\" ×10!\nCompras feitas após este horário não incluirão essas recompensas exclusivas de tempo limitado. \"Miríade de Desejos\" está disponível por tempo limitado; por favor, conclua sua compra antes de 21 de Setembro às 9:00. Após a compra, o horário de término do evento do Diário do Guardião do Segredo será estendido para 28 de Setembro às 9:00, dando a todos os Guardiões tempo suficiente para resgatar suas recompensas!"
  },
  Activity_90863_BannerText = {
    Text = "Jornada Especial da Atividade por Tempo Limitado!"
  },
  Activity_90864_ActivityName = {
    Text = "Elegia do Crânio · Jornada por Tempo Limitado"
  },
  Activity_90864_ActivityTips = {
    Text = "<Title:Antífona do Ossuário: Jornada por Tempo Limitado>\nEsta Jornada por Tempo Limitado contém 8 pacotes. O primeiro pode ser resgatado gratuitamente, já os pacotes de 2 a 8 só poderão ser resgatados após a compra de \"Antífona do Ossuário: Jornada por Tempo Limitado\".\nApós comprar \"Antífona do Ossuário: Jornada por Tempo Limitado\", você poderá imediatamente resgatar a recompensa do segundo pacote; os pacotes subsequentes só poderão ser resgatados após esperar um determinado período de tempo.\nSe comprar antes das 9:00 de 21 de julho (GMT+8), você também receberá recompensas extras: o avatar exclusivo \"O olhar faminto da noite eterna\" e 10 \"Convite do Incorpóreo\"! Após as 9:00 de 21 de julho, a compra não dará mais direito às recompensas exclusivas por tempo limitado.\nDisponível até: 18 de agosto 9:00 (GMT+8)."
  },
  Activity_90865_ActivityName = {
    Text = "Texto temporário"
  },
  Activity_90865_ActivityTips = {
    Text = "<Title:Movimento fetal do abismo marinho: Jornada por Tempo Limitado>\nEsta Jornada por Tempo Limitado contém 8 pacotes. O primeiro pode ser recebido gratuitamente.\nOs pacotes de 2 a 8 só poderão ser recebidos após a compra de \"Movimento fetal do abismo marinho: Jornada por Tempo Limitado\".\nApós comprar, você poderá receber imediatamente a recompensa do segundo pacote. Os pacotes subsequentes só poderão ser recebidos após esperar um determinado período de tempo.\nPara um bônus exclusivo, compre antes das 9:00 de 17 de novembro para receber o avatar \"Canção de Adeus do Mar Profundo\" e 10 \"Convite do Incorpóreo\". Esta oferta é limitada e não estará disponível após o prazo.\nAtenção: a \"Movimento fetal do abismo marinho: Jornada por Tempo Limitado\" tem limite de tempo e não poderá mais ser comprada após as 9:00 de 15 de dezembro."
  },
  Activity_91026_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_91027_ActivityName = {
    Text = "Grande conquista"
  },
  Activity_91027_ActivityPlot = {
    Text = "Uma grande era talvez acabe perecendo, mas a vontade destes bravos guerreiros jamais desaparecerá. \nLápides não podem enterrá-los, correntes não conseguem domá-los. \nQuando uma nova jornada surge, suculentas carnes assadas os aguardam ao final do caminho da conquista; os guerreiros avançam em carga, recolhendo como presa a glória que lhes é devida. \nCantemos então a esta coragem imortal, cantemos ao sagrado império! \nRoma! Roma!"
  },
  Activity_91027_ActivityStageEndContent = {
    Text = "Evento encerrado, disponível apenas para \"Oferecer tributo\""
  },
  Activity_91027_ActivityTips = {
    Text = "<Title:Resumo do Evento>\n1. Durante o evento, os Guardiões poderão coletar a moeda do evento \"Delicioso churrasco de Leão\" através da atividade limitada \"Caça Divina\". Esta moeda pode ser usada para comprar itens em \"Oferecer tributo\", incluindo Núcleo de Lumen, Núcleo Imaculado, entre outros.\n2. Durante o evento, \"Visão de Sonhos Estranhos: Domínio Culinário\" será desbloqueado gratuitamente.\n\n<Title:Período do Evento>\n1. De 30 de junho às 9:00 até 21 de julho às 9:00 (GMT+8), todas as atividades do evento estarão disponíveis.\n2. De 21 de julho às 9:00 até 28 de julho às 9:00 (GMT+8), somente estarão disponíveis \"Oferecer tributo\" e recompensas por conquistas.\n\n<Title:Caça Divina>\n1. \"Caça Divina\" possui 5 estágios, cada um será aberto automaticamente a cada 2 dias.\n2. Cada desafio consome 120 pontos de Menophin, e ao vencer o desafio você receberá moedas do evento.\n3. Após concluir um estágio, será desbloqueada a função \"Reencenação\" desse estágio. Por favor, observe: ao utilizar a função \"Reencenação\", não será possível ganhar taxa de sincronização.\n4. Você poderá usar o apoio dos Alumni para ajudá-lo a passar de fase mais facilmente.\n\n<Title:Oferecer tributo> Na loja do evento será possível utilizar a moeda do evento \"Delicioso churrasco de Leão\" para escolher e comprar diretamente os itens desejados.\n\n<Title:Visão de Sonhos Estranhos>\n1. Durante o evento, \"Visão de Sonhos Estranhos: Domínio Culinário\" poderá ser desbloqueado gratuitamente.\n2. Após o término do evento, o progresso da investigação de \"Visão de Sonhos Estranhos: Domínio Culinário\" será mantido, e ao completar eventos investigativos não finalizados durante o evento, ainda será possível obter recompensas de investigação idênticas às do período do evento. Caso \"Visão de Sonhos Estranhos: Domínio Culinário\" não tenha sido desbloqueado durante o evento, ainda será possível desbloqueá-lo após o término mediante consumo de \"Ponto de partida real\" ×7.\n3. Independentemente de estar durante ou não o evento, ao concluir \"Visão de Sonhos Estranhos: Domínio Culinário\" será possível obter \"Chave: Resolução Voraz\"."
  },
  Activity_91027_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_91112_ActivityName = {Text = "Matsuka"},
  Activity_91112_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Monstro na Névoa\", os Guardiões do segredo podem usar formações predefinidas do sistema que incluem Mouchette para experimentar fases designadas um número ilimitado de vezes.\nAo experimentar as fases do evento, os Corpos Despertos na formação não podem ser ajustados.\n<Title:Recompensas do Evento>\nApós completar o desafio da fase pela primeira vez, você pode reivindicar as recompensas de teste na interface do evento."
  },
  Activity_91355_ActivityName = {
    Text = "Homenagem à Jornada · Crônica das Estrelas III"
  },
  Activity_91355_ActivityPlot = {
    Text = "Um pedaço de memória selado e arquivado, uma jornada registrada no passado. Em momentos de lembrança, não se esqueça de oferecer sua reverente Visita."
  },
  Activity_91356_ActivityName = {
    Text = "Crônicas da Cidade Perdida"
  },
  Activity_91356_ActivityTips = {
    Text = "Regras do Evento:\n1. Complete tarefas para reivindicar recompensas no Diário do Ossuário\n2. O Diário do Ossuário permanece acessível permanentemente\n3. Desbloqueie o Arquivo Avançado para ganhar recompensas extras ao completar tarefas\nAtenção: O Arquivo Avançado ativado só tem efeito neste evento de diário."
  },
  Activity_91719_ActivityName = {
    Text = "Cupom de Troca de Moda - Fase 2"
  },
  Activity_91719_ActivityPlot = {
    Text = "Cupom de Troca de Moda - Fase 2"
  },
  Activity_91719_ActivityTips = {
    Text = "<Title:Breve introdução do evento>\n1. Durante o evento, os Guardiões do Segredo poderão obter Vouchers de Fantasma Simples através de outros eventos"
  },
  Activity_91728_ActivityName = {
    Text = "Apóstolo do Mar"
  },
  Activity_91728_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Apóstolo do Mar\", os Guardiões podem usar equipes predefinidas pelo sistema que incluem Miryam para experimentar níveis designados infinitamente.\nAo experimentar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não são permitidos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, os jogadores podem reivindicar recompensas de teste na interface do evento."
  },
  Activity_94858_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_94859_ActivityName = {
    Text = "Jornada de Verão"
  },
  Activity_94859_ActivityTips = {
    Text = "Regras do evento: \n1. Após completar as missões designadas, os Guardiões do Segredo podem coletar recompensas em \"Viagem de Verão\". \n2. Após desbloquear \"Jornada Avançada\", recompensas adicionais podem ser coletadas após completar as missões. \n3. A compra da \"Jornada Avançada\" tem um prazo limitado; após o prazo, não será mais possível comprar. Os Guardiões do Segredo devem considerar a compra até 6 de outubro às 9h. \n4. Atenção: a \"Jornada Avançada\" desbloqueada neste evento só é válida durante a vigência deste evento. Os Guardiões do Segredo devem consumir de forma consciente e racional."
  },
  Activity_94859_BannerText = {
    Text = "Operação Especial por Tempo Limitado!"
  },
  Activity_94860_ActivityName = {
    Text = "Verão Eterno sob o Sol Negro"
  },
  Activity_94860_ActivityPlot = {
    Text = "Verão, praia, sol brilhante e muitos rostos familiares.\nSob o brilho do Sol Negro, esqueça tudo e afunde-se nesta festa de sonhos que satisfaz todas as fantasias."
  },
  Activity_94860_ActivityTips = {
    Text = "<Title:Introdução ao Evento>\n1. Durante o evento, \"Visão de Sonhos Estranhos: Adeus, Terra do Nunca\" será desbloqueado gratuitamente por tempo limitado!\n2. Durante o evento, ao fazer login acumulado por 7 dias, você poderá obter \"Núcleo de Lumen\"*10 em \"Festa de Verão sem Fim\", e no 7º dia, receberá adicionalmente um avatar de batalha exclusivo \"Voleibol 'General'\".\n\n<Title:Período do Evento>\n1. De 1º de setembro às 9:00 até 6 de outubro às 9:00 (GMT+8), todos os eventos estarão disponíveis para participação.\n\n<Title:Visão de Sonhos Estranhos>\n1. Durante o evento, \"Visão de Sonhos Estranhos: Adeus, Terra do Nunca\" pode ser desbloqueado gratuitamente.\n2. Após o término do evento, o progresso de investigação de \"Visão de Sonhos Estranhos: Adeus, Terra do Nunca\" será mantido, e você poderá obter recompensas de investigação consistentes com o período do evento ao completar eventos de investigação não finalizados durante o evento. Se \"Visão de Sonhos Estranhos: Adeus, Terra do Nunca\" não for desbloqueado durante o evento, será possível desbloqueá-lo após o término do evento consumindo \"Ponto de partida real\"*7.\n3. Independentemente de ter participado do evento ou não, ao concluir \"Visão de Sonhos Estranhos: Adeus, Terra do Nunca\", você receberá \"Comando: Verão Congelado - Recordação de Verão\"."
  },
  Activity_94860_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_95190_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_95191_ActivityName = {
    Text = "A luz ofuscante da chegada de mil mundos"
  },
  Activity_95191_ActivityPlot = {
    Text = "Eles cantam uma canção de lembrança eterna, saudando o Senhor que jamais se apagará. \n Ele descerá do alto céu carregado de incontáveis luzes, proclamando a glória que jamais desaparecerá. \n No momento de Sua chegada, a luz âmbar cobrirá o mundo. \n Este é o funeral que Ele oferece ao mundo."
  },
  Activity_95191_ActivityStageEndContent = {
    Text = "O evento foi Concluído. Atualmente, apenas \"Base Secreta\" está disponível."
  },
  Activity_95191_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\n1. Durante o período do evento, os Guardiões do segredo podem coletar as moedas do evento Selo da Riqueza, Selo da Morte e Selo de Guerra através das jogabilidades por tempo limitado \"Caça à Cinza\", \"A Festa Sem Conflitos\" e das \"Recompensas de Conquistas\". Essas moedas podem ser usadas para comprar itens em \"Base Secreta\", incluindo a Roda do destino SR exclusiva do evento \"Sol Iminente\", Núcleo de Lumen, Núcleo Imaculado e muito mais.\n2. Durante o período do evento, \"Dia Eterno e Imutável\" estará disponível gratuitamente, e concluir as conquistas do evento também concederá o avatar exclusivo do evento \"Por nome da Chave de Prata: Katie Gula\"!\n\n<Title:Duração do Evento>\n1. De 18 de agosto, às 9:00, a 1 de setembro, às 9:00 (GMT+8), todas as jogabilidades do evento estarão disponíveis.\n2. De 1 de setembro, às 9:00, a 8 de setembro, às 9:00 (GMT+8), apenas a \"Base Secreta\" e as Recompensas de Conquistas estarão disponíveis.\n\n<Title:Caça à Cinza>\n1. \"Caça à Cinza\" contém 7 fases, com 1 fase sendo desbloqueada automaticamente a cada dia.\n2. Cada desafio consome 120 Lingfétide, e a conclusão bem-sucedida concede moedas do evento.\n3. Ao concluir uma fase, a função \"Reproduzir\" dela é desbloqueada. Atenção: nenhuma Taxa de Sincronização é obtida ao usar a função \"Reproduzir\".\n4. Você pode usar Ex-Alunos para assistência para facilitar a conclusão.\n\n<Title:Base Secreta>\nExistem três lojas na \"Base Secreta\", com os seguintes horários de abertura:\nCofre de Coleção: abre às 9:00 de 18 de agosto.\nSala de Comissões: abre às 9:00 de 20 de agosto.\nAcampamento de Combate: abre às 9:00 de 22 de agosto.\nVocê pode selecionar e comprar itens diretamente nas lojas.\n\n<Title:Bônus do Evento>\n1. Possuir um Corpo Desperto ou Roda do destino específico (não é necessário que esteja mobilizado) concede obtenções extras de Selo da Riqueza, Selo da Morte e Selo de Guerra nas recompensas de fase de \"Caça à Cinza\". Os bônus específicos são os seguintes:\nCorpo Desperto \"Katie Gula\": Despertar Espiritual 0/1/2/3 ou superior, concede bônus de 20%/30%/40%/50%.\nRoda do destino SSR \"Morte âmbar\": Posição sobreposta 0/1/2/3 ou superior, concede bônus de 20%/30%/40%/50%.\nRoda do destino SR \"Sol Iminente\": Posição sobreposta 0/1/2/3 ou superior, concede bônus de 20%/30%/40%/50%.\n2. Os bônus de diferentes Corpos Despertos ou Rodas do destino se acumulam.\n3. Nota especial: as recompensas de primeira conclusão para a dificuldade de loucura não são afetadas pelos bônus do evento.\n\n<Title:A Festa Sem Conflitos>\n1. Obtenha automaticamente 60 Selo da Riqueza a cada hora, com um limite máximo de armazenamento de 25 horas.\n\n<Title:Navegação na consciência>\n1. Durante o evento, \"Dia Eterno e Imutável\" pode ser desbloqueado gratuitamente.\n2. Após o término do evento, o progresso de investigação de \"Dia Eterno e Imutável\" será mantido. Concluir eventos de investigação inacabados após o evento também concederá as mesmas recompensas de investigação que durante o evento. Se \"Dia Eterno e Imutável\" não tiver sido desbloqueado durante o evento, ele ainda poderá ser desbloqueado consumindo 3 Ponto de partida real após o evento.\n3. Independentemente de ser durante o evento ou não, concluir \"Navegação na consciência: Dia Eterno e Imutável\" concede a \"Ordem de chave: Sol Incrível\"."
  },
  Activity_95191_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_95492_ActivityName = {
    Text = "Recompensa do Rei"
  },
  Activity_95492_ActivityPlot = {
    Text = "Ele é um governante generoso, bondoso e misericordioso, que reina sobre um reino de morte. Bem-vindo, estranho que ainda não morreu, o aroma doce e agradável que emana de você já conquistou sua graça, então aceite esta recompensa, os portões deste castelo estarão sempre abertos para você."
  },
  Activity_95492_ActivityTips = {
    Text = "<Title:Descrição>\n1. Durante o evento, os Guardiões do Segredo podem coletar diariamente as recompensas de check-in em \"Recompensa do Monarca\".\n2. As recompensas serão desbloqueadas conforme o login acumulado dos Guardiões do Segredo, e o check-in diário será resetado às 9h (GMT+8).\n"
  },
  Activity_95492_BannerText = {
    Text = "Check-in para receber muitos Núcleos Imaculados"
  },
  Activity_95977_ActivityName = {
    Text = "A Estética dos Mortos-Vivos"
  },
  Activity_95977_ActivityPlot = {
    Text = "A morte está longe de ser o fim da vida. \nNão tema a morte, querido convidado. \nNo festival jubiloso, você estará ao lado daquela gentil senhora, testemunhando juntos a estética dos espíritos desencarnados."
  },
  Activity_95977_ActivityStageEndContent = {
    Text = "Evento encerrado, disponível apenas no \"Restaurante da Residência Real\""
  },
  Activity_95977_ActivityTips = {
    Text = "<Title:Descrição do Evento>\nDurante o evento, os Guardiões do segredo poderão coletar moedas de evento através das atividades limitadas \"Festa das Almas\" e \"Recompensas por Conquistas\". As moedas de evento poderão ser trocadas no \"Restaurante do Palácio Real\" para obter recompensas, incluindo a Roda do destino SR exclusiva do evento \"Iguaria Macabra\", Pedra Filosofal, Núcleo Imaculado, Núcleo de Lumen, entre outros.\n\n<Title:Data do Evento>\n1. 21 de julho 9:00 - 4 de agosto 9:00 (GMT+8), todas as atividades estarão disponíveis.\n2. 4 de agosto 9:00 - 11 de agosto 9:00 (GMT+8), apenas \"Restaurante do Palácio Real\" e \"Recompensas por Conquistas\" permanecerão, os demais conteúdos estarão encerrados e indisponíveis.\n\n<Title:Festa das Almas>\n1. \"Festa das Almas\" contém 5 estágios, cada um será aberto automaticamente a cada 2 dias.\n2. Cada desafio consome 120 pontos de Menophin, ao vencer o desafio você receberá moedas de evento.\n3. Após concluir um estágio, será desbloqueada a função \"Recriar\" deste estágio. Por favor, observe: ao usar a função \"Recriar\", não será possível obter taxa de sincronização.\n4. Você poderá usar o apoio da Alumni para ajudá-lo a passar os estágios mais facilmente.\n\n<Title:Bônus do Evento>\n1. Quando o Guardião possuir um determinado Corpo Desperto ou Roda do destino específico (não é necessário equipar), poderá obter bônus adicional na taxa de queda de \"Ossos Podres da Mão\" nas recompensas das missões dos estágios de \"Festa das Almas\" (incluindo Recriar), conforme a seguir:\nCorpo Desperto \"Doresain\": Despertar Espiritual 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\nRoda do destino SSR \"Beijo do Repouso\": Nível de empilhamento 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\nRoda do destino SR \"Iguaria Macabra\": Nível de empilhamento 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%\n2. Os bônus do evento de diferentes Corpos Despertos ou Rodas do destino serão acumulados.\n3. Especialmente, as recompensas da primeira conclusão em dificuldade Loucura não serão afetadas pelos bônus do evento.\n\n<Title:Restaurante do Palácio Real>\n1. Cada \"Enviar Relatório\" consumirá 750 \"Ossos Podres da Mão\" e aleatoriamente receberá uma das cinco recompensas disponíveis no \"Restaurante do Palácio Real\".\n2. As recompensas do \"Restaurante do Palácio Real\" são divididas em \"Item Especial\" e \"Item comum\". Ao Retroceder, a quantidade restante de itens especiais será redefinida para o limite máximo. As regras específicas são as seguintes:\n(1) Primeiros 5 Retroceder: quando não houver mais \"Item Especial\" restantes, o Guardião poderá escolher Retroceder, após o que a quantidade restante de \"Item Especial\" e \"Item comum\" será redefinida para o limite máximo; também poderá optar por continuar trocando, quando não houver mais \"Item comum\" restantes, será necessário Retroceder para continuar trocando.\n(2) A partir do 6º Retroceder: só será possível Retroceder quando não houver mais \"Item comum\" restantes, após Retroceder a quantidade restante de \"Item comum\" será redefinida para o limite máximo, \"Item Especial\" não serão mais reiniciados.\n3. Após 9:00 de 11 de agosto (GMT+8), os \"Ossos Podres da Mão\" não resgatados restantes serão convertidos na proporção de \"Cupom de ouro rosa*40\" por cada unidade, por favor, verifique seu correio."
  },
  Activity_95977_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_95978_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual I"
  },
  Activity_95978_ActivityPlot = {
    Text = "Após a compra, \"Dulesain\" pode ativar <BlueQuality:iluminar 3>"
  },
  Activity_95979_ActivityName = {
    Text = "Senhor da Necrovia"
  },
  Activity_95979_ActivityTips = {
    Text = "<Title:Regras do evento>\n· Durante o evento \"Senhor dos Ossos\", o Guardião pode usar equipes predefinidas pelo sistema que incluam o personagem Dulsein para repetir infinitamente as fases designadas.\n· Durante a experiência nas fases do evento, não será possível ajustar os Despertados na equipe.\n<Title:Recompensas do evento>\n· Após completar o desafio da fase pela primeira vez, será possível coletar a recompensa de teste na interface do evento."
  },
  Activity_95980_ActivityName = {
    Text = "Caixa de Presente de Fixação de Núcleo Espiritual II"
  },
  Activity_95980_ActivityPlot = {
    Text = "Após a compra, \"Duresein\" pode ativar\n<BlueQuality:aprofundamento da personalidade +4, desbloquear superexaltação>"
  },
  Activity_96174_ActivityName = {
    Text = "Detetive Sortudo"
  },
  Activity_96174_ActivityTips = {
    Text = "<Title:Regras do Evento>\n Durante o evento \"Detetive Sortudo\", os Guardiões do segredo podem usar formações predefinidas do sistema contendo Ryker para experimentar fases designadas um número ilimitado de vezes.\nAo experimentar as fases do evento, os Corpos Despertos na formação não podem ser ajustados. \n<Title:Recompensas do Evento>\n Após completar o desafio da fase com sucesso pela primeira vez, você pode reivindicar as recompensas de teste na interface do evento."
  },
  Activity_96617_ActivityName = {
    Text = "Várias vezes o bordo fica vermelho"
  },
  Activity_96617_ActivityTips = {
    Text = "<Title:Regras do Evento>\n1. Guardiões do segredo podem reivindicar recompensas em \"Várias vezes o bordo fica vermelho\" após completar as tarefas designadas. \n2. O evento \"Várias vezes o bordo fica vermelho\" terminará em 23 de março às 21:00 (GMT+8). \n3. Após desbloquear o \"Arquivo Avançado\", recompensas adicionais podem ser reivindicadas após completar as tarefas.\n4. Atenção: O \"Arquivo Avançado\" desbloqueado neste evento é válido apenas para este evento. Recomenda–se que os Guardiões do segredo consumam de forma racional."
  },
  Activity_96617_BannerText = {
    Text = "Jornada Especial da Atividade por Tempo Limitado!"
  },
  Activity_96838_ActivityName = {
    Text = "Texto temporário"
  },
  Activity_96838_ActivityPlot = {
    Text = "Uma explosão nuclear de cores, uma loucura de formas. \n Uma tela quase normal, manchada por toques de sangue, \n sob a espátula, almas penadas tremem e sussurram no lado escuro da tela. \n A arte mais verdadeira e perfeita está escondida atrás da loucura e do absurdo, \n apenas a loucura que rasga a superfície pode revelar o interior do mundo."
  },
  Activity_96838_ActivityStageEndContent = {
    Text = "Evento encerrado, apenas disponível para \"Ateliê de Pikman\""
  },
  Activity_96838_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\n1. Durante o período do evento, os Guardiões do segredo podem coletar as moedas do evento \"Tingimento da Realidade\", \"Tinta do Sonho Fantasmal\" e \"Infecção de Loucura\" através da jogabilidade por tempo limitado \"Esboço Bizarro\" e das \"Recompensas de Conquistas\". \"Tingimento da Realidade\", \"Tinta do Sonho Fantasmal\" e \"Infecção de Loucura\" podem ser usadas para comprar itens no \"Ateliê do Pikman\", incluindo a Roda do destino SR exclusiva do evento \"Pincel do desejo\", Núcleo de Lumen, Núcleo Imaculado e muito mais.\n2. Durante o período do evento, \"Navegação na consciência: Ilustração do Mundo Deformado\" estará disponível para acesso gratuito por tempo limitado. Concluir as conquistas do evento também concederá o avatar exclusivo do evento \"Por nome da Chave de Prata: Pickman\"!\n\n<Title:Duração do Evento>\n1. De 8 de setembro, às 9:00, a 22 de setembro, às 9:00 (GMT+8), todas as jogabilidades do evento estarão disponíveis para participação.\n2. De 22 de setembro, às 9:00, a 29 de setembro, às 9:00 (GMT+8), apenas o \"Ateliê do Pikman\" e as Recompensas de Conquistas estarão disponíveis para participação.\n\n<Title:Esboço Bizarro>\n1. \"Esboço Bizarro\" consiste em 7 níveis, com 1 nível sendo desbloqueado automaticamente a cada dia.\n2. Cada desafio consumirá 120 Lingfétide, e os desafios bem-sucedidos recompensarão com moedas do evento.\n3. Após concluir um nível, a função \"Reproduzir\" desse nível será desbloqueada. Atenção: usar a função \"Reproduzir\" não concederá Taxa de Sincronização.\n4. Você pode usar a assistência de Ex-Alunos para ajudá-lo a concluir os níveis com mais facilidade.\n\n<Title:Ateliê do Pikman>\n1. O \"Ateliê do Pikman\" possui três lojas, que abrem nos seguintes horários:\n \"Ateliê da Realidade\": abre às 9:00 do dia 8 de setembro.\n \"Ateliê do Sonho Fantasmal\": abre às 9:00 do dia 10 de setembro.\n \"Ateliê da Loucura\": abre às 9:00 do dia 12 de setembro.\n2. Cada troca consumirá 750 \"Tingimento da Realidade\"/\"Tinta do Sonho Fantasmal\"/\"Infecção de Loucura\", concedendo aleatoriamente cinco recompensas de itens do ateliê.\n3. As recompensas de itens de cada ateliê são divididas em \"Item Especial\" e \"Item comum\". Durante as redefinições, a quantidade restante de recompensas de itens especiais pode ser redefinida para o limite máximo, com as seguintes regras específicas:\n(1) Para as duas primeiras redefinições: quando não restar nenhum item especial, os Guardiões do segredo podem optar por redefinir, o que redefinirá as quantidades restantes de \"Item Especial\" e \"Item comum\" para o limite máximo; eles também podem optar por continuar trocando. Quando não restar nenhum item comum, uma redefinição deve ser realizada para continuar trocando.\n(2) A partir da terceira redefinição: uma redefinição só pode ser realizada quando não restar nenhum item comum, o que redefinirá as quantidades restantes de itens comuns para o limite máximo. Os itens especiais não serão mais redefinidos.\n\n<Title:Bônus do Evento>\n1. Os Guardiões do segredo que possuírem Corpos Despertos ou Rodas do destino específicos (não é necessário que estejam mobilizados) podem receber bônus de obtenção adicionais de \"Tingimento da Realidade\", \"Tinta do Sonho Fantasmal\" e \"Infecção de Loucura\" nas recompensas das tarefas de \"Esboço Bizarro\". Os bônus específicos são os seguintes:\n Corpo Desperto \"Pickman\": Despertar Espiritual 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%.\n Roda do destino SSR \"Paradoxo do Realismo\": Posição sobreposta 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%.\n Roda do destino SR \"Pincel do desejo\": Posição sobreposta 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%.\n2. Os \"Bônus do Evento\" de diferentes Corpos Despertos ou Rodas do destino são calculados de forma cumulativa.\n3. Notavelmente, as recompensas do desafio de primeira conclusão para a dificuldade de loucura não serão afetadas pelos \"Bônus do Evento\".\n\n<Title:Navegação na consciência>\n1. Durante o período do evento, \"Navegação na consciência: Ilustração do Mundo Deformado\" pode ser desbloqueado gratuitamente.\n2. Após o término do evento, o progresso de investigação de \"Navegação na consciência: Ilustração do Mundo Deformado\" será mantido. Concluir eventos de investigação que não foram finalizados durante o evento ainda concederá recompensas de investigação consistentes com as do evento. Se \"Navegação na consciência: Ilustração do Mundo Deformado\" não tiver sido desbloqueado durante o evento, ainda poderá ser desbloqueado após o evento consumindo \"Ponto de partida real\" *3.\n3. Independentemente de ser durante o evento ou não, após concluir \"Navegação na consciência: Ilustração do Mundo Deformado\", você poderá obter \"Ordem de chave: Cores do mundo ilusório\"."
  },
  Activity_96838_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_96839_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_97190_ActivityName = {
    Text = "Jornada do Requiem dos Ossos"
  },
  Activity_97190_ActivityTips = {
    Text = "Regras da atividade: \n1. Após o Investigador completar as missões designadas da Jornada, poderá receber recompensas na \"Jornada do Sepultamento\". \n2. Após desbloquear a \"Jornada Avançada\", poderá receber recompensas adicionais ao completar missões. \n3. A compra da \"Jornada Avançada\" desta vez tem limite de tempo; após o prazo, não será mais possível adquiri-la. Por favor, Investigadores, comprem conforme necessário antes das 9:00 do dia 18 de agosto. \n4. Por favor, estejam atentos: a \"Jornada Avançada\" desbloqueada neste evento será válida apenas durante este evento. Recomenda-se aos Investigadores que consumam com moderação."
  },
  Activity_97190_BannerText = {
    Text = "Jornada Especial da Atividade por Tempo Limitado!"
  },
  Activity_97297_ActivityName = {
    Text = "Rainha de Espinhos"
  },
  Activity_97297_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Rainha de Espinhos\", Guardiões do segredo podem usar equipes predefinidas pelo sistema que incluem Wanda para experimentar níveis designados infinitamente.\nAo experimentar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não são permitidos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, os jogadores podem reivindicar recompensas de teste na interface do evento."
  },
  Activity_97672_ActivityName = {
    Text = "Cerimônia de sacrifício do Nascimento Divino"
  },
  Activity_97672_ActivityPlot = {
    Text = "Não chore pelo passado deste sacrifício magnífico.\nOfereça sangue e osso. Ofereça espírito e carne.\nOfereça sua liberdade. Ofereça sua vida.\nEla está destinada a uma glória sem medida, e a uma agonia insuportável.\nEla é a Filha de Deus. Ela é a Mãe de Deus.\nE este destino terrível e repugnante—ela o aceitou de bom grado."
  },
  Activity_97672_ActivityStageEndContent = {
    Text = "Evento encerrado, atualmente só é possível participar de \"Sete dias de criação\""
  },
  Activity_97672_ActivityTips = {
    Text = "<Title:Visão Geral do Evento>\n1. Durante o evento, os Guardiões do segredo podem coletar as moedas do evento \"Aromaterapia Calmante\", \"Aroma de Pesadelo\" e \"Aromaterapia dos Caçadores de Sonhos\" através do modo de jogo por tempo limitado \"Sete dias de criação\" e das \"Recompensas de Conquista\". \"Aromaterapia Calmante\", \"Aroma de Pesadelo\" e \"Aromaterapia dos Caçadores de Sonhos\" podem ser usadas para comprar itens no \"Quarto da Mãe Divina\", incluindo a Roda do destino SR exclusiva do evento \"Toxina do Anel Azul\", Núcleo de Lumen, Núcleo Imaculado e muito mais. \n2. Concluir as conquistas do evento durante o período também concederá o avatar exclusivo do evento \"Por nome da Chave de Prata: Murphy: Fauxborn\"!\n\n<Title:Duração do Evento>\n1. De 24 de novembro às 9:00 a 15 de dezembro às 9:00 (GMT+8), toda a jogabilidade do evento estará disponível. \n2. De 15 de dezembro às 9:00 a 22 de dezembro às 9:00 (GMT+8), apenas o \"Quarto da Mãe Divina\" e as Recompensas de Conquista estarão disponíveis. \n\n<Title:Sete dias de criação>\n1. \"Sete dias de criação\" inclui 7 fases, com 1 fase abrindo automaticamente a cada dia. \n2. Cada desafio consumirá 120 pontos de Lingfétide, e os desafios bem-sucedidos concederão moeda do evento. \n3. Após concluir uma fase, a função \"Reproduzir\" dessa fase será desbloqueada. Observação: usar a função \"Reproduzir\" não concederá Taxa de Sincronização. \n4. Você pode usar a ajuda dos Ex-Alunos para facilitar a conclusão das fases. \n\n<Title:Profanação de Oração Desenfreada>\n Após o início do evento, você receberá automaticamente 60 \"Aromaterapia Calmante\" a cada hora, com armazenamento máximo de até 25 horas. \n\n<Title:Quarto da Mãe Divina>\n1. O \"Quarto da Mãe Divina\" possui três lojas com os seguintes horários de abertura:\n\"Sonho Doce de Caminho Estranho\": Abre às 9:00 do dia 24 de novembro.\n\"Nascimento do Deus Profundo\": Abre às 9:00 do dia 25 de novembro.\n\"Pesadelo sem esperança\": Abre às 9:00 do dia 26 de novembro. \n2. Cada oferenda consumirá 750 de \"Aromaterapia Calmante\"/\"Aroma de Pesadelo\"/\"Aromaterapia dos Caçadores de Sonhos\", concedendo aleatoriamente cinco recompensas de itens do quarto. \n3. As recompensas de itens de cada quarto são divididas em \"Item Especial\" e \"Item comum\". Ao redefinir, você pode restaurar a quantidade restante de recompensas de itens especiais ao limite. As regras específicas são: \n(1) Para as primeiras 2 redefinições: Quando não restarem \"Itens Especiais\", os Guardiões do segredo podem optar por redefinir, o que restaurará as quantidades restantes de \"Item Especial\" e \"Item comum\" ao limite. Também podem optar por continuar oferecendo, mas quando não restarem mais \"Itens comuns\", uma redefinição será necessária para prosseguir. \n(2) A partir da 3ª redefinição: Uma redefinição só poderá ser realizada quando não restarem mais \"Itens comuns\", o que restaurará as quantidades restantes de \"Item comum\" ao limite. Os \"Itens Especiais\" não serão mais redefinidos. \n\n<Title:Bônus do Evento>\n1. Guardiões do segredo que possuírem Corpos Despertos ou Rodas do destino específicos (não é necessário mobilizá-los) podem receber bônus de drop adicionais de \"Aromaterapia Calmante\", \"Aroma de Pesadelo\" e \"Aromaterapia dos Caçadores de Sonhos\" nas recompensas de tarefas das fases de \"Sete dias de criação\". Os bônus específicos são os seguintes:\nCorpo Desperto \"Murphy: Fauxborn\": Despertar Espiritual 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%.\nRoda do destino SSR \"Descanso na Escuridão\": Posição sobreposta 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%.\nRoda do destino SR \"Toxina do Anel Azul\": Posição sobreposta 0/1/2/3 ou superior, bônus de 20%/30%/40%/50%. \n2. Os \"Bônus do Evento\" de diferentes Corpos Despertos ou Rodas do destino são calculados de forma cumulativa. \n3. Vale ressaltar que as recompensas de primeira conclusão do desafio na dificuldade de loucura não serão afetadas pelos \"Bônus do Evento\"."
  },
  Activity_97672_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_97853_ActivityName = {
    Text = "Se tudo como de costume"
  },
  Activity_97853_ActivityPlot = {
    Text = "Você já imaginou como seria a vida de todos se o desastre nunca tivesse chegado? \n O poder que você tinha para salvar o mundo não tem mais lugar, e todos os dias você corre para a vida comum do campus e para ganhar créditos miseráveis. No campo de esportes, não há mais figuras treinando para a batalha, substituídas por fileiras de tendas de atividades de clubes, acompanhadas por gritos de recrutamento e brincadeiras; quando o sino da escola toca, os estudantes famintos imediatamente lotam o refeitório... \n Ao bater à porta das pessoas que você se preocupa, que sorrisos você verá?"
  },
  Activity_97853_ActivityStageEndContent = {
    Text = "Evento [Se Tudo Como de Costume] encerrado, atualmente só é possível participar de [Prédio da Associação Estudantil]"
  },
  Activity_97853_ActivityTips = {
    Text = "<Title:Resumo do Evento>\n1. Durante o evento, os Guardiões do Segredo podem coletar a moeda do evento \"Conchas de produtos locais da praia\" através da atividade temporária \"Nada de novo sob a luz do sol\". A \"Conchas de produtos locais da praia\" pode ser usada para comprar itens no \"Prédio do Diretório Estudantil\", incluindo Núcleo de Lumen, Núcleo Imaculado, Fragmentos de Pedra Sábia, entre outros. \n2. Durante o evento, \"Visão de Sonhos Estranhos: Adeus, Terra do Nunca\" será desbloqueado gratuitamente por tempo limitado!\n\n<Title:Período do Evento>\n1. De 6 de outubro, 9:00 - 20 de outubro, 9:00 (GMT+8), todas as atividades do evento podem ser participadas. \n2. De 20 de outubro, 9:00 - 27 de outubro, 9:00 (GMT+8), apenas o \"Prédio do Diretório Estudantil\" e recompensas de conquistas estarão disponíveis. \n\n<Title:Nada de novo sob a luz do sol>\n1. \"Nada de novo sob a luz do sol\" contém 5 estágios, com 1 novo sendo desbloqueado automaticamente a cada 2 dias. \n2. Cada desafio consumirá 120 pontos de Menophin, e ao completar o desafio, você ganhará a moeda do evento. \n3. Após completar um estágio, a função \"Repetir\" desse estágio será desbloqueada. Por favor, note: ao usar a função \"Repetir\", a taxa de sincronia não será obtida. \n4. Você pode usar a ajuda da Associação de Alumni para facilitar a conclusão dos desafios. \n\n<Title:Bônus de Atividade>\n1. Desbloqueie \"Arquivo Avançado\" na \"Jornada de Desenho e Medição\" para ativar um bônus de 100% de drop de \"Conchas de produtos locais da praia\" (incluindo repetições)\n\n<Title:Prédio do Diretório Estudantil>\nO \"Prédio do Diretório Estudantil\" tem uma loja que abrirá em 6 de outubro às 9:00. \nNa loja, você pode escolher os itens para comprar diretamente. \n\n<Title:Visão de Sonhos Estranhos>\n1. Durante o evento, \"Visão de Sonhos Estranhos: Adeus, Terra do Nunca\" poderá ser desbloqueado gratuitamente. \n2. Após o término do evento, o progresso de investigação de \"Visão de Sonhos Estranhos: Adeus, Terra do Nunca\" será mantido. Completar eventos de investigação não finalizados durante o evento também permitirá receber recompensas de investigação equivalentes às do período do evento. Se \"Visão de Sonhos Estranhos: Adeus, Terra do Nunca\" não foi desbloqueada durante o evento, ainda será possível desbloqueá-la após o término do evento consumindo \"Ponto de partida real\" * 7. \n3. Independentemente de estar ou não durante o evento, após completar \"Visão de Sonhos Estranhos: Adeus, Terra do Nunca\", você receberá a \"Chave: Momento de Sonho Bonito\"."
  },
  Activity_97853_BannerText = {
    Text = "Evento por tempo limitado disponível!"
  },
  Activity_97854_ActivityName = {
    Text = "Evento de Desbloqueio Gratuito"
  },
  Activity_97950_ActivityName = {
    Text = "Jornada de Pesquisa e Mapeamento"
  },
  Activity_97950_ActivityPromotionalText1 = {
    Text = "Aumentar a recompensa em moeda do evento na fase \"Nada de novo sob a luz do sol\" em 100%"
  },
  Activity_97950_ActivityTips = {
    Text = "Regras do evento: \n1. Após completar as tarefas designadas, os Guardiões do Segredo podem coletar recompensas em \"Registro de Mapeamento\". \n2. Após desbloquear \"Jornada Avançada\", recompensas extras podem ser obtidas após completar as missões. \n3. A compra da \"Jornada Avançada\" deste evento tem um tempo limitado, após o qual não será mais possível comprá-la. Por favor, os Guardiões do Segredo devem considerar a compra até às 9:00 do dia 17 de novembro. \n4. Atenção: a \"Jornada Avançada\" desbloqueada neste evento é válida apenas durante o evento. Os Guardiões do Segredo devem consumir de forma racional."
  },
  Activity_97950_BannerText = {
    Text = "Jornada Especial de Evento com Duração Limitada!"
  },
  Activity_97995_ActivityName = {
    Text = "Sem doces, sem travessuras!"
  },
  Activity_97995_ActivityTips = {
    Text = "<Title:Introdução>\nChamas de vela estranhas, uma festa animada, a pequena bruxa caçadora de doces faz uma grandiosa aparição cercada por fantasmas!\n\"Assalto! Coloque todos os seus doces - caramelo, chocolate, balas de leite, gomas de fruta... cough! Enfim, coloque todos os doces para mim!\"\n\"Você diz que é difícil guardar algodão doce? Ugh... me dê, eu vou eliminá-los agora mesmo!\"\n\n<Title:Regras do Evento>\n1. Durante o evento, os Guardiões do Segredo podem participar do Sorteio de Skins com o \"Doce de Abóbora Estranha\" para obter a nova roupa 4 estrelas do Murphy \"Roubo de Doces\"!\n2. O primeiro sorteio é grátis! Cada compra de \"Doce de Abóbora Estranha\" requer \"Líquido de origem\" ×60, e do 2º ao 10º sorteio precisa de \"Doce de Abóbora Estranha\" ×1/2/2/3/5/5/5/5/5, respectivamente.\n3. A partir do 5º sorteio, há uma chance de obter a Roupa Fantasma 4 estrelas, que é garantida em 10 sorteios.\n4. Após o término do evento, os \"Doces de Abóbora Estranha\" restantes serão coletados por e-mail e devolvidos pelo preço original em \"Líquido de origem\"."
  },
  Activity_97995_BannerText = {
    Text = "Evento de Fantasia por Tempo Limitado!"
  },
  Activity_98445_ActivityName = {
    Text = "Intérprete Eterno"
  },
  Activity_98445_ActivityTips = {
    Text = "<Title:Regras do Evento>\nDurante o evento \"Intérprete Eterno\", os Guardiões podem usar equipes predefinidas pelo sistema que incluem Hameln para experimentar níveis designados infinitamente.\nAo experimentar os níveis do evento, ajustes nos Corpos Despertos na formação da equipe não são permitidos.\n<Title:Recompensas do Evento>\nApós completar com sucesso o desafio do nível pela primeira vez, os jogadores podem reivindicar recompensas de teste na interface do evento."
  },
  Activity_98446_ActivityName = {
    Text = "Brilho de Mareel"
  },
  Activity_98446_ActivityTips = {
    Text = "<Title:Regras do evento>\n· Durante o evento \"Luz Fria\", os Guardiões podem usar equipes pré-configuradas do sistema contendo Kephasant para repetir ilimitadamente as fases designadas.\n· Ao participar das fases do evento, não será possível ajustar os Despertados na formação da equipe.\n<Title:Recompensas do evento>\n· Após completar o desafio da fase pela primeira vez, será possível coletar a recompensa de teste na interface do evento."
  },
  Activity_99296_ActivityName = {
    Text = "Nós, finalmente, nos reencontraremos"
  },
  Activity_99296_ActivityPlot = {
    Text = "Faça login diariamente para receber a Roda do Destino SSR comemorativa \"Nós, finalmente, nos reencontraremos\", totalizando 16 unidades!"
  },
  Activity_99296_ActivityTips = {
    Text = "<Title:Descrição>\nEsta é uma poesia dedicada aos jogadores, sobre ideais, sobre crenças, sobre os tempos de caminhar juntos. Que o coração sincero nunca pare de bater, que a Chave de Prata guie o caminho. \n\n<Title:Regras do evento>\n·Durante o evento, os Guardiões do Segredo podem coletar diariamente a Roda do Destino SSR exclusiva \"Nós, finalmente, nos reencontraremos\" em \"Nós, finalmente, nos reencontraremos\", totalizando 16 coletas. \n·As recompensas serão desbloqueadas conforme o login acumulado dos Guardiões do Segredo, e o check-in diário será resetado às 9h (GMT+8)."
  },
  Activity_99296_BannerText = {
    Text = "Roda do destino SSR Limitada Grátis"
  }
})
return Text_Activity
