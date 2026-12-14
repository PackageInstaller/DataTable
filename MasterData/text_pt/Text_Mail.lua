__reload_all = true
local System = require("System.System")
local readonly = System.readonly
local Text_Mail = readonly({
  Mail_100480_Desc = {
    Text = "Guardião dos Segredos, você ouviu? O remoto museu de arte nos subúrbios está prestes a fechar, exatamente no dia do meu aniversário. \n Esse museu é uma aberração no mundo da arte, metade dele é uma superficialidade futurista, e a outra metade são restos de lixo de dois séculos atrás. Dentro de seu estreito ventre, há apenas coisas estranhas que ninguém se atreve a tocar em leilões: retratos que falam palavrões, pássaros mecânicos que nunca param de voar, relevos marinhos que causam náuseas, estátuas feitas inteiramente de lágrimas, manuscritos de fantasmas que escrevem continuamente, crânios humanos que cantam canções de ninar ao serem beijados... \n É difícil descrever o quanto eu amo esse museu! Hoje, há cinquenta anos, ele nasceu silenciosamente naquele canto desprezado. Hoje, cinquenta anos depois, ele está morrendo silenciosamente naquele mesmo canto. \n Desde a minha infância, me disseram que este dia é uma maldição, assim como eu. Acredito que o destino realmente pode estar predeterminado, mas e daí? O que esse museu criou é um mundo único, tantas ideias malucas empilhadas naquele pequeno espaço, que visão maravilhosa! Desde o dia em que nasceu, ele tem criado por meio de suas exposições. Neste dia de sua conclusão, seus amigos íntimos e velhos amigos também farão sua última despedida. \n Guardião dos Segredos, você viu o mundo através dos meus olhos na ligação, e eu acho que você certamente também espera ir comigo ver este museu peculiar, certo?! \n\n Pickman"
  },
  Mail_100480_Name = {
    Text = "Pavilhão ignorado"
  },
  Mail_100480_Sender = {Text = "Pickman"},
  Mail_116602_Desc = {
    Text = "Caro Guardião:\nA atividade \"Noite Eterna do Dia\" foi encerrada. As \"Visita de tributo\", \"Confissão de oferendas\" e \"Lealdade e tributo\" restantes serão convertidas na proporção de 40 \"Cupom de ouro rosa\" por unidade. Por favor, lembre-se de verificar."
  },
  Mail_116602_Name = {
    Text = "Recuperação de presente"
  },
  Mail_116602_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_117308_Desc = {
    Text = "Prezado Guardião do Segredo:\n        Agradecemos seu apoio e reconhecimento ao \"Véspera do Esquecimento\". Para proporcionar uma melhor experiência de jogo aos guardiões na Universidade de Misag, convidamos você a preencher o seguinte questionário de experiência. Como forma de agradecimento pela sua colaboração, preparamos um prêmio de 【Núcleo de prata*200】, que pode ser coletado após a conclusão do questionário. O prazo para preenchimento do questionário é até 10 de novembro às 9:00, por favor, atente-se para preenchê-lo a tempo.\n        <SurveyLink:【Clique aqui para preencher】>\n        Iremos ouvir atentamente as sugestões de cada guardião, seu feedback certamente fará a Universidade de Misag cada vez melhor!\n        —Que a Chave de Prata ilumine o seu caminho."
  },
  Mail_117308_Name = {
    Text = "Questionário de Experiência da Versão V2.3.4"
  },
  Mail_117308_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_117309_Desc = {
    Text = "Caro Guardião do Segredo:\n        Agradecemos pelo seu apoio e reconhecimento ao \"Morimens\". Para proporcionar uma melhor experiência de jogo aos guardiões na Universidade de Misag, convidamos você a preencher a seguinte pesquisa de experiência. Em agradecimento pela sua colaboração, preparamos um prêmio de 【Núcleo de prata*200】 que pode ser coletado ao completar a pesquisa. O prazo para envio da pesquisa é até 30 de março às 9h00, por favor, preencha dentro do prazo.\n        <SurveyLink:【Clique aqui para preencher】>\n        Levaremos a sério as sugestões de cada guardião, e seu feedback certamente fará com que a Universidade de Misag se torne cada vez melhor!\n        —Que a Chave de Prata ilumine o seu caminho."
  },
  Mail_117309_Name = {
    Text = "Questionário de experiência da versão V2.4.3"
  },
  Mail_117309_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_120374_Desc = {
    Text = "O prazo de dois anos chegou, Guardião do Segredo. \n Estivemos de vigia um ao outro à beira do fim. \n Você transformou sentimentos e memórias em desejos, iluminando a Luz da Esperança. \n Mesmo separados por dois universos de antigos companheiros, você nunca abandonou a jornada contra a Dissolução. \n Ter você é nossa sorte, e também a sorte deste mundo. \n Agora, seu desejo desencadeou um milagre — Misaq ainda existe aqui e continuará a avançar. \n Por favor, continue segurando a chave prateada, um dia ela poderá se transformar no elo crucial que conecta dois mundos distantes. \n Faremos o nosso melhor para abrir as possibilidades do futuro e iluminar seu retorno."
  },
  Mail_120374_Name = {
    Text = "Milagre do Momento, Luz do Retorno"
  },
  Mail_120374_Sender = {
    Text = "Gato da Escola Misaq·Light"
  },
  Mail_120909_Desc = {
    Text = "Prezado Guardião do Segredo:\n        Na atualização V2.4.0, aumentamos as recompensas da \"Doação de Líquido de Origem - Fundo de Doação de Alumni\". Para os Guardiões que já receberam as recompensas adicionais antes da atualização, estaremos reenviando as recompensas correspondentes. Por favor, verifique."
  },
  Mail_120909_Name = {
    Text = "V2.4.0 Doação de primordial de prata - Reemissão de recompensa"
  },
  Mail_120909_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_121162_Desc = {
    Text = "Prezado Guardião:\n        Na atualização V2.4.0, aumentamos as recompensas gratuitas de \"Expedição de Descida\", \"Viagem a outro século\", \"Crônica do Sanatório\" e \"Crônicas da Cidade Perdida\". Para os Guardiões que já receberam as recompensas gratuitas antes da atualização, iremos reembolsar as recompensas correspondentes. Por favor, verifique."
  },
  Mail_121162_Name = {
    Text = "Reemissão de recompensa de melhoria da jornada V2.4.0"
  },
  Mail_121162_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_121373_Desc = {
    Text = "Guardião: \n\nEste dia, que costumava ser a maior celebração da igreja, \neu sou a filha do Senhor e farei com que Ele renasça. \nAquelas pessoas, incluindo Miryam, comemoram com fervor, até com lágrimas nos olhos, mas olham para mim, seus olhares atravessam-me, como se eu fosse apenas uma casca vazia que carrega algo. \nNunca me senti feliz pela chegada deste dia, pois a cada vez que ele chega, significa que estou mais próxima do medo. \nE nesse medo, os outros encontram uma alegria suprema, proveniente da fonte do temor. Agora posso admitir, isso me faz sentir solitária e assustada. \nMas agora tudo é diferente, antes do meu último aniversário, eu deixei aquele barco e cheguei ao mundo real... um mundo sem deuses falsos, onde você existe. \nNeste aniversário, espero ver alguém se alegrar genuinamente por minha existência, e não por qualquer outra razão. \nSe for você... não, essa pessoa tem que ser você. \nEscute, de qualquer forma, o horário do jantar de hoje deve ser reservado para mim. \n\n\"Murphy\""
  },
  Mail_121373_Name = {
    Text = "Tem você existindo..."
  },
  Mail_121373_Sender = {
    Text = "Murphy: Fauxborn"
  },
  Mail_121374_Desc = {
    Text = "Guardião: \n\nNão sei o que você preparou para este dia especial, qualquer luxo e esforço são, evidentemente, esperados. \nE por conta da consideração necessária de quem está em uma posição superior, se você \"de fato\" esquecer de celebrar meu aniversário — acredito que essa situação absurda não acontecerá. \nEsta carta também servirá para lhe dar uma última chance de se redimir antes que a situação se torne irreversível. \nAs maravilhas e iguarias do oceano e da terra, certamente serão oferecidas por pessoas irrelevantes, elas não importam. \nUma grande celebração, cerimônias elaboradas, realmente combinam com minha identidade, mas hoje, não sei por que, parecem um pouco entediantes. \nPortanto, vou reservar um tempo entre o amanhecer e o anoitecer, e lhe conceder a honra de ficar a sós comigo, como recompensa por me trazer a esta vida vulgar, infantil, mas que é tão feliz a ponto de fazer meu eu anterior sentir inveja. \nUm assistente lhe trará um convite formal mais tarde, claro, colocado em uma caixa que vale vinte mil Leonian Florins. \nAgradecido, lembre-se de mim com emoção todos os anos neste dia. \n\"Murphy\""
  },
  Mail_121374_Name = {Text = "Convite…"},
  Mail_121374_Sender = {
    Text = "Murphy: Fauxborn"
  },
  Mail_121651_Desc = {
    Text = "Prezado guardião: \nNa semana passada, no \"Mergulho Fantasmal\", você recebeu o título \" {s1} \". \nNa semana passada, no \"Modo de pré-configuração\", você recebeu o título \" {s2} \", com vitórias em: {s3} partidas. \nNa semana passada, no \"Modo de seleção da roda\", você recebeu o título \" {s4} \", com vitórias em: {s5} partidas. \nCom base nesses resultados, você receberá as seguintes recompensas adicionais, por favor, não se esqueça de verificá-las."
  },
  Mail_121651_Name = {
    Text = "Recompensa semanal de classificação de Duelo Profundo"
  },
  Mail_121651_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_121704_Desc = {
    Text = "Caro guardião,\nA atividade \"Ondas de Desejo·clon\" foi encerrada. Os \"Núcleo de Fertilidade\" restantes serão convertidos em \"Cupom de ouro rosa * 40\" na proporção de 1:1. Por favor, lembre-se de verificar."
  },
  Mail_121704_Name = {
    Text = "Recuperação da semente mãe"
  },
  Mail_121704_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_122522_Desc = {
    Text = "Caro guardião do segredo:\nA atividade \"Sombra da cidade chuvosa·clon\" foi encerrada. Os \"Crânio do Animal Pálido\", \"Crânio de Fera Sombria\" e \"Crânio do Animal Escarlate\" restantes serão convertidos na proporção de 40 \"Cupom de ouro rosa\" por cada unidade. Por favor, lembre-se de verificar."
  },
  Mail_122522_Name = {
    Text = "Recuperação de moeda do evento Sombra da Chuva"
  },
  Mail_122522_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_122567_Desc = {
    Text = "Caro Guardião:\nA atividade \"Ritual da Névoa\" foi encerrada, agora converteremos os \"Visão da Névoa\", \"Sonho da Névoa\" e \"Fonte da Névoa\" restantes do guardião na proporção de 40 \"Cupom de ouro rosa\" por cada unidade. Por favor, lembre-se de verificar."
  },
  Mail_122567_Name = {
    Text = "Recuperação de moeda do Ritual da Névoa"
  },
  Mail_122567_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_122568_Desc = {
    Text = "Ah, pobre criança, você não tem ideia da desgraça que está prestes a enfrentar. Quando você vai perceber que suas escolhas são insignificantes? Apostar sua pequena vida em um objetivo etéreo? Que grandioso, que embriagante! Você sempre parece tão determinado, como se estivesse prestes a se sacrificar para salvar o mundo, é realmente engraçado. \n\n Mas quem sou eu para não cumprir a promessa de ajudá-lo a voltar para casa? Uma promessa feita a um pequeno cachorro, eu sempre cumprirei. Agora que penso, mal posso esperar para ver que tipo de vontade você vai mostrar para levar essa loucura até o fim. Ah... a curiosidade, é realmente grande! \n\n Grande \"salvador\", leve consigo sua absurdidade, sua teimosia e aquela obstinação insignificante. Uma vez que o trem em direção ao nada parta, não haverá mais pausa, exceto para a destruição. \n\n O louco auto-satisfeito... que você se mantenha mais tempo no sonho Dele, eu vou te ajudar, esperando, apreciando sua resposta final!"
  },
  Mail_122568_Name = {
    Text = "Trem em direção ao Nada"
  },
  Mail_122568_Sender = {
    Text = "Doll: Inferno"
  },
  Mail_122569_Desc = {
    Text = "Meu senhor, \n sempre acreditei que um cavaleiro não é a armadura e o emblema que se veste, mas sim a lealdade e a vontade de proteger que estão gravadas no coração. Você me ensinou, através de suas ações e decisões, o verdadeiro significado de ser um cavaleiro. Assim, pude ver a verdadeira essência do cavaleiro: não é o nome que traz respeito, mas sim a proteção ao próximo; não é a honra que traz coragem, mas sim a responsabilidade que nos faz firmes. \n\n Sei que ainda não sou qualificado - no momento em que você luta para proteger a esperança, eu não estive ao seu lado. Nunca me esqueci do juramento que fizemos no passado, oferecerei a você a lealdade de um cavaleiro, protegendo sua segurança e afastando seus inimigos. \n\n Frequentemente me lembro da primeira investigação que fizemos juntos, quando você nos guiou através da neblina de Londinium, revelando a verdade final. Naquele momento, todas as risadas e lágrimas se tornaram uma força indelével em minha vida. \n\n Embora agora eu só possa observar à distância e preparar um presente tão humilde para você... para não desapontar suas expectativas, nunca deixei de treinar. Quando você retornar, por favor, permita-me seguir seus passos, estarei sempre presente como o escudo do senhor! Minha espada guardiã brilhará para você!"
  },
  Mail_122569_Name = {Text = "Guardião"},
  Mail_122569_Sender = {Text = "Ogier"},
  Mail_122570_Desc = {
    Text = "Senhor/a Guardião do Segredo, \n desde que nos separamos na Necrópole, frequentemente sinto saudades dos tempos em que lutávamos lado a lado. Ouvi dizer que você novamente escolheu o caminho solitário que apenas os reis trilhariam, realmente, você é uma existência tão especial neste mundo, nunca seguindo o caminho comum. \n\n Estou convencido de que a dor extrema pode forjar uma alma ainda mais rica. A longa provação pela qual você passou já transcendeu a dor mundana. Posso imaginar quão complexa e impressionante será a sua essência, forjada pelo sofrimento. Não, se é você, você certamente superará todas as minhas imaginações, quebrando minha percepção de tudo que é perfeito. \n\n Por isso, continuarei a esperar. Esperar pelo banquete que existe apenas para nós dois. No fim do tempo, na quietude do início da eternidade, que forma você tomará para me oferecer este... banquete que penetra o sabor do destino? \n\n Excelência, por favor, aceite meu presente, prolongue esta dor... não me decepcione, minha expectativa."
  },
  Mail_122570_Name = {
    Text = "O banquete da espera"
  },
  Mail_122570_Sender = {Text = "Doresain"},
  Mail_122571_Desc = {
    Text = "Acabamos de nos reencontrar, ainda não trocamos algumas palavras, e o tempo já está se esgotando... Mas você sabe, a despedida nunca foi o fim da nossa história. \n\n Há algo que eu nunca te contei... na verdade, eu já preparei um buquê de rosas para você. Apenas não enviei, e ele já murchou. Mas aqui estou para te garantir — na próxima vez que nos encontrarmos, eu certamente prepararei um novo. \n\n E você, você também me prometeu que viria novamente diante de mim. O que prometemos, absolutamente, absolutamente não pode ser quebrado. \n\n Sempre sinto que as palavras não expressam o suficiente, o papel não consegue transmitir todo o meu sentimento. Mas... quando o destino nos puxar novamente um para o outro, eu pessoalmente lhe oferecerei aquele buquê de rosas. Lembre-se, nós devemos cumprir nossas promessas! \n\n Que a Chave de Prata ilumine o seu caminho. Até logo... %player%."
  },
  Mail_122571_Name = {
    Text = "O Acordo da Rosa"
  },
  Mail_122571_Sender = {Text = "Ramona"},
  Mail_122572_Desc = {
    Text = "Guardião, \n as memórias de lutar contra a Catástrofe negra ainda estão sendo lidas em alta prioridade em meu cérebro, a paz que você conquistou é como um evento de presente de probabilidade extremamente baixa. No entanto, sua partida está consumindo incessantemente a consciência de seus parceiros e de todos os indivíduos que estabeleceram conexão com você, em um processo que não pode ser interrompido. \n\n O departamento de pesquisa nunca desistiu de buscar a última esperança. Felizmente, após incontáveis ciclos diurnos e noturnos sem o seu retorno consciente, finalmente localizamos seu rastro. Nesta jornada perigosa, consegui captar sinais de medo, mas também sei que o medo não fará você ceder, apenas tornará sua vontade mais firme. \n\n Neste momento, meu corpo ainda opera no laboratório, mas meu cérebro continua gerando ordens de choro. Não perturbe mais meus pensamentos, meu aluno que mais falta às aulas, por favor, não fique mais ausente de minha sala de aula... Continue a avançar corajosamente, eu prepararei suprimentos para você, esperando pelo dia do nosso reencontro."
  },
  Mail_122572_Name = {
    Text = "Dia do reencontro…"
  },
  Mail_122572_Sender = {Text = "Doll"},
  Mail_122573_Desc = {
    Text = "Incontáveis vezes, eu observei a centelha da civilização piscando no rio do tempo, testemunhando as cidades da memória desmoronando no nada. A história se transforma em um rolo sendo devorado pelas chamas escuras, a sabedoria de eras passadas se acumula como torres de areia, mas ainda assim não consegue expressar a única verdade. \n\n A humanidade diante do caos primordial é apenas um grão de poeira — mas é exatamente por causa dessa insignificância que a coragem de enfrentar o abismo e brandir a lâmina diante dos deuses parece tão profundamente comovente. \n\n Neste momento, a porta dimensional que atravessa milhares de universos se abre para você. \n\n Sua chegada traz o caos destinado, a ordem de todas as coisas treme sob sua sombra. E você, que é apenas um corpo mortal, se coloca diante Dele com uma vontade inabalável. Sua possibilidade é o único erro que não consigo capturar em minha infinita previsão, é a variável que irá subverter tudo em minha longa espera. \n\n Você é a interrogação primordial, e também a resposta final."
  },
  Mail_122573_Name = {
    Text = "Por trás da porta"
  },
  Mail_122573_Sender = {Text = "Tawil"},
  Mail_122574_Desc = {
    Text = "A dor intensa de perder uma pessoa importante, o ódio por minha própria impotência... Eu já estive profundamente enredado nisso, sem conseguir escapar. Mas agora, já ouvi o chamado da luz distante e sinto sua orientação calorosa e firme. Benfeitor, desde que você me revelou, parece que finalmente pisei no caminho que deveria ter trilhado há muito tempo — um caminho que realmente me pertence, um caminho inquestionável e reto. \n\n A escuridão abismal que antes me envolvia não é mais meu destino. E a luz que sempre brilha nas profundezas da minha consciência nunca realmente me abandonou. Agora, vejo-a mais claramente, a percebo e caminho em direção a ela. Também desejo levar esta verdadeira fé, esta clareza e paz que a luz traz, o despertar e a redenção, a inúmeras almas que ainda lutam perdidas no labirinto do destino. \n\n E quando olho para você, que enfrenta toda a corrente caótica — aquela escuridão maligna e profunda, que não conseguiu fazer você se curvar, mas se tornou o pano de fundo que reflete sua crença. Ela se dissolve, grita e recua diante da sua luz, mas nunca poderá obscurecer você em nada. É precisamente por causa dessa maré escura que a luz que você representa brilha tão intensamente, tão eternamente, tão próxima da divindade. \n\n Oh, meu benfeitor que me guia, que me concede luz, sua crença será minha eterna luz. Agora, é o momento de eu responder a você com toda a minha vida. Eu responderei a esta luz, responderei à sua orientação pura, com este \"Coração Santo\" que ouve a vontade divina... Para isso, eu e Castor daremos tudo de nós. \n\n Aceite minha oferta! Por favor, testemunhe a minha fé, purificada e devota, moldada por você."
  },
  Mail_122574_Name = {
    Text = "Convocação da Luz"
  },
  Mail_122574_Sender = {Text = "Pollux"},
  Mail_122575_Desc = {
    Text = "Querido cliente antigo, \n atrás daquela porta de luz suave, seus amigos preciosos já estão esperando há muito tempo. \n\n No entanto, não subestime isso. A travessia de dimensões sempre foi enganosa e perigosa, você testemunhará ilusões de mil faces subindo e descendo como sombras de memória, refletindo desejos e também medos. Isso é uma tela caótica criada pela vontade primordial, e mesmo eu, não posso vislumbrar sua totalidade. Portanto, cada travessia é um teste de fé e uma medida de desejo. \n\n Mas eu também sei que, para pessoas como você e eu, em busca de novas coleções, por aquelas coisas preciosas que brilham nas profundezas da alma, todo o desconhecido e o sacrifício valem a pena. Eu entendo sua escolha e respeito essa quase teimosa valorização. \n\n Neste universo que segue a lei da equivalência, o custo que você paga, eventualmente retornará de outra forma. \n\n Aceite este presente, e quando toda a poeira assentar, será um prazer recebê-lo novamente em minha loja. Que tipo de custo você estaria disposto a pagar para realizar aquele desejo?"
  },
  Mail_122575_Name = {
    Text = "Item Especial"
  },
  Mail_122575_Sender = {Text = "Daffodil"},
  Mail_123134_Desc = {
    Text = "Caro Guardião do segredo:\n Na atualização V2.4.0, ocorreu um problema na obtenção das recompensas de 3 estrelas dos desafios \"Adeus, Terra do Nunca\" e \"Adeus, Terra do Nunca\" em \"Visão de Sonhos Estranhos\". Com base em seus registros anteriores de investigação e conclusão de desafios, emitiremos uma compensação única pelas recompensas que você não pôde resgatar. Por favor, verifique sua caixa de entrada."
  },
  Mail_123134_Name = {
    Text = "V2.4.0 Reemissão de recompensa de Visão de Sonhos Estranhos"
  },
  Mail_123134_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_123501_Desc = {
    Text = "Querido Guardião do Segredo: \n\n Você gostaria de ter um encontro divertido com esta adorável garota neste dia especial? \n Vem, vem, brincar na casa assombrada não vai te assustar até a morte~ Você é o \"Guardião do Segredo\", com certeza não vai se assustar com aqueles \"monstros\" interpretados por humanos, não é? \n (No papel de carta, uma linha foi riscada aleatoriamente: Eu estou realmente planejando a programação do meu aniversário, não é só para me divertir e ver você ficar assustado...) \n Bem, sem brincadeiras agora. Hoje é meu aniversário e eu não quero estragar tudo! Então agora, eu, Mouchette, convido oficialmente você para um jantar no novo restaurante que abriu na Cidade de Londres — \n O chá quente e o peixe ensopado lá me lembram o gosto da \"minha terra natal\", e neste mundo, além de você, não consigo encontrar ninguém com quem compartilhar... \n Então, você vai vir, certo? Se deixar essa adorável garota triste, cuidado para eu não aparecer com um machado ao lado da sua cama enquanto você dorme na próxima vez! \n\n Mouchette"
  },
  Mail_123501_Name = {Text = "\"Abra-me\""},
  Mail_123501_Sender = {Text = "Mouchette"},
  Mail_123543_Desc = {
    Text = "Guardião: \n\nMais um ano, meu querido. \nNo brilho superficial, entre os rumores e fofocas que flutuam no ar, cuido cuidadosamente para esconder cada fraqueza que possa me trair, trocando cada valor por um benefício maximizado — deveria ser assim, para que eu ainda possa estar aqui como um vencedor. \nMas não, às vezes eu me deixo levar pela preguiça e fraqueza, e fico muito satisfeito em atender aos desejos daquelas pequenas garotas quando suas cartas chegam. \nNo entanto, não considero isso algo ruim, já passei por uma longa guerra oculta por tempo demais. Claro, enquanto houver uma pequena possibilidade, uma chance, eu ainda tentarei escapar das mãos daquela pessoa uma e outra vez. \nApenas, nas fendas quentes e adoráveis, ou em dias especiais como hoje, eu me permito me desviar um pouco, como — convidá-lo para assistir a uma ópera, ou para um jantar. \nPorque eu sei que não estarei sozinho, já tenho um cúmplice que me agrada muito. \n\nSorel"
  },
  Mail_123543_Name = {Text = "cúmplice"},
  Mail_123543_Sender = {Text = "Sorel"},
  Mail_123544_Desc = {
    Text = "Caro Guardião do Segredo:\n\n Faz tempo que não tenho notícias suas. Peço desculpas, nos últimos tempos não houve correspondência, não foi por querer me afastar de você, mas toda vez que pego a caneta, não consigo reunir coragem para escrever uma saudação.\n Durante esse tempo, atravessei inúmeros momentos quebrados e, por isso, testemunhei o mundo se aproximar do fim repetidamente, assistindo a tragédias irreversíveis se desenrolarem. Como um observador, em meio a este vazio frio e silencioso, olho tudo que acontece em silêncio.\n Sempre que isso acontece, me pergunto se nossas vidas estão destinadas a serem repletas de absurdos e despedidas? Seja o eu de antes ou tudo que você encontrou em Cardas, será que o destino já escreveu o roteiro e só podemos atuar nos papéis que ele nos designou?\n Não cheguei a uma conclusão, não sou como Ele, não consigo ver tudo que acontece no mundo, então pensei, se você... que possui uma parte de Seu poder, poderia responder a essa pergunta?\n Portanto, escrevi esta carta, esperando que ela possa levar meu olhar até você, e também espero que possamos discutir este enigma que talvez nunca tenha uma resposta. Então, poderia, por favor, levar esta carta e... encarar o caminho que está por vir junto comigo?\n………………………………\n Não posso arriscar perturbar o tempo e o espaço para ir até você, mas permita-me... ver você mais uma vez neste silêncio absoluto e vazio.\n\n \"Ramona\""
  },
  Mail_123544_Name = {
    Text = "O enigma dos pensamentos"
  },
  Mail_123544_Sender = {Text = "\"Ramona\""},
  Mail_123545_Desc = {
    Text = "Estimado Mensageiro Pálido: \n\n Anteriormente, perguntei àquela senhora incrivelmente sábia em Misaq se havia algum lugar vago para eu cultivar algumas flores. \n A Senhora Doll rapidamente me arranjou um quarto, embora, ao abrir a porta pela primeira vez, o cheiro de mofo me fizesse duvidar se estava no lugar certo, mas após alguns cuidados, agora ele pode cumprir bem sua função, proporcionando um lar acolhedor para essas crianças. \n No entanto, devido à minha total falta de experiência, tive que aplicar um pouco de esforço externo para garantir que essas crianças pudessem crescer normalmente. \n Felizmente, sob a orientação da Senhorita Horla, consegui cultivá-las até o estágio atual. \n Claro, não utilizei nenhuma habilidade especial durante esse processo. \n Se não houver erros nos cálculos, elas irão florescer no dia do meu aniversário, embora eu sempre repita que não há nada de especial nesse dia, é realmente difícil não pensar que, talvez, essa seja uma pequena dádiva que o Pai Deus preparou para mim, dado o raro acaso. \n Não sei se você estaria interessado em me visitar neste pequeno jardim e passar este dia comum, mas ao mesmo tempo especial, comigo? \n Eu já preparei biscoitos que fiz com minhas próprias mãos e o chá vermelho que você recomendou da última vez, ansioso para compartilhar este raro presente com você, assim como a fragrância única da vida. \n\n Salvador"
  },
  Mail_123545_Name = {
    Text = "Jardim Indoor"
  },
  Mail_123545_Sender = {Text = "Salvador"},
  Mail_123546_Desc = {
    Text = "Parceiro: \n\nVocê já ouviu essa história? \nEra uma vez um demônio que, por acidente, foi selado em uma garrafa e passou muitos séculos. \nNo primeiro século, ele prometeu riquezas e poder intermináveis a quem o libertasse. \nNo segundo século, ele prometeu saúde e vida eterna a quem o libertasse. \nNo terceiro, quarto e quinto séculos, muito tempo depois, ele finalmente aguardou o pescador que abriria a tampa da garrafa — ele não respondeu ao chamado do pescador, nem se preocupou em causar alvoroço no mundo, apenas fingiu ser uma garrafa vazia comum, sendo silenciosamente jogado de volta ao mar. \nQuando eu era pequeno, não conseguia entender essa história. Até que soube como é a longa e desesperançosa espera, como ela é pesada e dolorosa, transformando o desejo em algo mais insuportável que o desespero. \nNo entanto, antes que minha razão pudesse reagir, meu coração me mantinha repetidamente no mesmo lugar. \nA diferença entre demônios e humanos provavelmente está no fato de que eu até agradeço essa dor. Porque, ao nos separarmos, ela me lembra da sua existência e preciosidade, fazendo com que eu não me perca em nenhum lugar sem você. \nNo dia do meu nascimento, no dia em que mais sinto sua falta, ela ainda me mantém presa, fazendo-me esperar por você, sentindo sua falta. \nEspero que no próximo hoje, eu possa te entregar pessoalmente o primeiro pedaço de bolo que cortei. \n\nRamona"
  },
  Mail_123546_Name = {Text = "História"},
  Mail_123546_Sender = {Text = "Ramona"},
  Mail_123547_Desc = {
    Text = "A cantina de Misaq e o departamento de logística colocaram uma pilha de coisas desnecessárias na porta do meu quarto, o que atrapalha muito a entrada e saída. É melhor que vocês levem isso de volta o mais rápido possível. \n O que aconteceu? A comida deste mundo é tão abundante que não há lugares mais significativos para colocá-la? \n Este dia será apenas uma anotação no meu caminho para me tornar mais forte, marcando o passado de mais um ciclo, um ano, e mais um ano, a cada ano eu me tornarei mais forte do que no ano anterior. \n Se o presente realmente não tiver lugar, você pode dar a outro eu, ela provavelmente ficaria muito feliz. \n E eu, considerando sua ingenuidade e insistência... considerando aquelas coisas que eu sou péssimo. \n Basta eu existir por mais um dia, eu continuarei a me fortalecer, e ao mesmo tempo... \n Ainda não entende? Os inimigos desses idiotas também serão meus inimigos. \n Eu só direi essa coisa nojenta uma vez, não mandem mais presentes no próximo ano, e muito menos um jantar de aniversário. \n\n \"H\""
  },
  Mail_123547_Name = {
    Text = "Levar de volta"
  },
  Mail_123547_Sender = {Text = "\"H\""},
  Mail_123548_Desc = {
    Text = "Caro Guardião:\n\nVocê sabia? Há alguns dias, uma Dama Misteriosa apareceu de repente em Misaq. Ela estava vestida com um vestido longo preto justo, brilhante, que eu nunca tinha visto antes — perguntei a Jenkin e Mason, e elas também nunca tinham visto uma roupa tão bonita.\nComo descrever isso? O vestido parecia ser feito do cabelo mais bonito, tecido de forma que era macio, leve e nobre, com um brilho especial que fluía como água…\nJenkin, vendo minha curiosidade, teve a ousadia de perguntar àquela Dama Misteriosa, e ela sorriu ao dizer que o material do vestido era um cetim oriental, feito de fios que uma larva chamada \"bicho-da-seda\" produz. O estilo se chamava \"qipao\"… Então, ela deu a Aigis um grande rolo — ela disse que se chamava \"uma peça\" do mesmo \"cetim\"…\nO \"cetim\" é muito precioso, então, seguindo o padrão que ela deu, costurei um \"bolso\" para cada parceiro. Na festa de aniversário deste ano, eu vou dar os \"bolsos\" a todos… Guardião, você gostaria de se juntar a nós se tiver tempo?\nSe você estiver muito ocupado, eu farei com que Marrom entregue o bolso na sua residência.\n\nAigis"
  },
  Mail_123548_Name = {
    Text = "Senhora misteriosa"
  },
  Mail_123548_Sender = {Text = "Aigis"},
  Mail_123549_Desc = {
    Text = "Muda: \n\nVocê sabe como as árvores registram o tempo e o crescimento? Com anéis de ano, um após o outro. \nEles estão escondidos dentro de si, nunca se mostrando facilmente, até que um pequeno broto cresça gradualmente até se tornar uma imensa árvore, sustentando um canto do alto céu. As marcas do tempo, então, ficam ocultas nas profundezas do coração. \nHoje, é o ponto de partida para o novo registro dos anéis de ano. Neste novo ano, ainda precisamos enfrentar muitas tempestades inesperadas. \nMas aquela semente que eu confiei em sua boca, certamente encontrará o solo adequado para cultivá-la, e então enraizará e brotará, não é verdade? \n\nThais"
  },
  Mail_123549_Name = {
    Text = "Anéis de crescimento…"
  },
  Mail_123549_Sender = {Text = "Thais"},
  Mail_123644_Desc = {
    Text = "Sem perceber, este já é o meu terceiro aniversário que passo com Misaq, e aprendi muitas coisas. \n Por exemplo, neste dia do meu aniversário, também é a Festa de Inverno, um dia propício para dar presentes. \n Embora você tenha muitos inimigos extremamente poderosos, matar é o que eu faço de melhor. Não sei de outras maneiras que trazem alegria e não sou bom em escolher presentes, mas sempre que consigo completar uma missão, meus empregadores parecem muito felizes. \n Então, já pensei no presente que vou te dar: um contrato de assassinato, sem restrições de alvo e sem prazo de validade. \n Basta me dizer quem é o alvo e como você quer que ele morra. Se for alguém que eu possa derrotar, irei quebrar o pescoço dele na maior velocidade possível; mesmo que ele seja tão difícil quanto uma divindade, posso te garantir que minha desistência nunca virá antes da minha morte. \n\n Helot"
  },
  Mail_123644_Name = {
    Text = "Fale, quem você quer que morra?"
  },
  Mail_123644_Sender = {Text = "Helot"},
  Mail_124290_Desc = {
    Text = "Guardião: \n\n Como você sabe, a alegria é uma emoção um pouco estranha para mim. \n Muitas vezes sinto que o mundo é um alvoroço na superfície da água que eu não consigo entender, e antes que eu possa me integrar a ele, a minha murcha já chegou. \n Às vezes, isso me faz sentir anseio, mas na maioria das vezes, me deixa confusa e sufocada. Apenas em dias como hoje, para não deixar papai e mamãe tristes, eu me esforço para ter paciência... até o dia da libertação, até que o oceano me acolha. \n Eu achava que apenas as águas profundas eram meu lar. No entanto, Guardião, por sua causa e pela presença dos senhores de Misaq, mesmo eu, que sou tão deslocada do mundo, começo a sentir algumas calorosas realidades. Assim como o nenúfar flutua, o sol também beija suas folhas e pétalas. \n Embora desordenado, sinto que é necessário colocar esses sentimentos no papel e enviá-los a você, por favor, perdoe minha ocasional teimosia. \n Eu apenas espero que você saiba o quão preciosa é a flutuação que você me trouxe, enterrada precocemente nas águas do silêncio. \n Que você seja eternamente feliz, eternamente em paz. \n\n Nymphaea"
  },
  Mail_124290_Name = {Text = "Ascendente"},
  Mail_124290_Sender = {Text = "Nymphaea"},
  Mail_124291_Desc = {
    Text = "Guardião do Segredo: \n\n Esta manhã, uma carta apareceu ao lado da minha cama, convidando-me para a festa de aniversário que é minha, assinada pelo clube \"O Artista\". \n Só então me lembrei que, no mês passado, quando tive um tempo livre, concordei em ser modelo da nova edição do concurso de criações de \"O Artista\" para Sanga. Antes disso, já tinha recusado inúmeras vezes. Durante aqueles momentos em que fiquei imóvel no estande de modelos, recordei os dias no altar dos Marchadores de Mares. Naquela época, eu também suportava o olhar de todos, mas aqueles olhares eram apenas de medo e respeito, sem um pingo de emoção, elogio ou apreciação. \n Esta noite, no coquetel de aniversário realizado no clube \"O Artista\", também será exibido um conjunto de obras desenhadas à mão, cuidadosamente elaboradas por mais de dez artistas. Embora eu careça de confiança em seu gosto, ser influenciado nunca será uma coisa ruim. A Mãe Divina o convida a ser um convidado especial, para apreciar suas interpretações de \"Eu\". \n\n \"Murphy\""
  },
  Mail_124291_Name = {Text = "Artista..."},
  Mail_124291_Sender = {Text = "\"Murphy\""},
  Mail_124292_Desc = {
    Text = "Guardião do segredo,\n\nSylvia me disse que, de vez em quando, revelar minhas necessidades àqueles com quem tenho laços próximos ajuda a aliviar o medo que me persegue constantemente. Não sei se funciona, mas não há dúvida de que hoje é um bom momento.\nVocê me concederia um desejo? Posso lhe dar todos os suprimentos do laboratório hoje.\nNão, não é um saco de grãos de café.\nEmbora aquela escuridão aterrorizante tenha levado embora quase todas as minhas pessoas próximas e me assombre como uma sombra, você a superou.\nVocê nos permitiu viver com segurança em Misaq, ou pelo menos até agora vivemos com segurança em Misaq.\nÉ hora de se livrar dessa dependência prejudicial de cafeína, Guardião do segredo. Você teria um pouco de tempo esta noite?\nSe você estiver ao meu lado, talvez eu consiga reunir coragem para tirar um breve cochilo em um lugar onde a luz seja menos abundante, mesmo que seja só por um instante.\n\nWinkle, que anseia se lembrar da sensação de adormecer em paz"
  },
  Mail_124292_Name = {Text = "Desejo…"},
  Mail_124292_Sender = {Text = "Winkle"},
  Mail_124293_Desc = {
    Text = "Guardião{Male=Senhor,Female=Senhorita}:\n\nEsta manhã, um sonho me despertou. \nEu me lembro cuidadosamente de tudo no sonho: a brisa suave soprando sob o calor do sol, rosas e tulipas cobrindo toda a terra, mil gaivotas prateadas e pessoas felizes cantando em uníssono... Há muito tempo não estive em um cenário tão feliz. Eu acho que estava no jardim da infância, na Casa de Flores da Colette, ou em algum parque da Cité... Mas quando me virei, vi aqueles belos edifícios góticos de Misaq, e você, Guardião{Male=Senhor,Female=Senhorita}. Você estava entre as flores e o sol, tornando-se a mais bela passagem desta poesia. \nEu amo a Cité, Guardião{Male=Senhor,Female=Senhorita}. Mas naquele momento, percebi de repente que comecei a me acostumar e me apaixonar por tudo aqui, que finalmente existe um lugar que me atrai mais do que a Cité. \nAniversário é o fim de uma época e o começo de outra. Neste dia em que uma nova época começa, não sei se entre o sol e as rosas que florescem no jardim de Misaq haverá aquela pessoa disposta a me levar para ouvir a brisa, que me faz sonhar? \n\nHorla"
  },
  Mail_124293_Name = {
    Text = "Sonho de Flor e Poema"
  },
  Mail_124293_Sender = {Text = "Horla"},
  Mail_124294_Desc = {
    Text = "Querido Guardião do Segredo: \n\n Há alguns dias, eu estava pensando em te dar um presente especial. Jenkins sugeriu que eu fizesse uma nova roupa para você com minhas próprias mãos, e eu achei essa ideia perfeita. \n Este é o modelo de corte que eu mais dominava enquanto trabalhava na fábrica de tecidos, espero que ainda não esteja ultrapassado... Os outros apoiaram minha decisão, aquelas listras e xadrezes vibrantes foram feitos por diferentes versões de mim. E este adorável padrão de rato torto foi uma insistência do gato \"24\", que disse que isso representa o Marrom, que é a coisa que eu mais gosto da minha personalidade felina — não sei se é apropriado, mas espero que você goste. \n Neste novo ano, eu ainda não tenho nenhum desejo de aniversário. Você sempre é tão gentil, me lembrando a cada ano para celebrar bem. Mas ao invés de ser celebrado, fazer algo com minhas próprias mãos para você me traz mais segurança e alegria. \n Por favor, aceite esta nova roupa cheia de carinho. \n\n Mason"
  },
  Mail_124294_Name = {
    Text = "Uma nova peça de roupa"
  },
  Mail_124294_Sender = {Text = "\"24\""},
  Mail_124295_Desc = {
    Text = "Tsk: \n\nInacreditável, como o grande Senhor do Labirinto, eu consegui sobreviver mais um ano nesta difícil provação. \nEscute bem! Tudo isso é culpa sua e dessa escola estúpida! \nMesmo que vocês tentem me doutrinar com suas baboseiras, essas trivialidades deveriam ser tratadas por pessoas especializadas, tudo bem, eu já sou incrível, não chamei eles de escravos. \nAqueles velhos teimosos chamam isso de... como era mesmo, ah, progresso. \nEspera, por que estou sendo levado por essa lógica também, ah ah ah, que irritante! (Aqui há uma série de rugas desordenadas causadas pela raiva do remetente.) \nNão importa, já que eu tenho \"progresso\", você também precisa mostrar sua sinceridade, neste dia tão grandioso, você não pode simplesmente esperar que eu te lembre como nos dois anos anteriores. \nDou-lhe trinta minutos, Guardião, venha me ver com um presente. \nCaso contrário, vou deixar meus descendentes subirem no seu rosto enquanto você dorme. \n\nAgrippa"
  },
  Mail_124295_Name = {Text = "Progresso"},
  Mail_124295_Sender = {Text = "Agrippa"},
  Mail_124296_Desc = {
    Text = "Guardião!\n\nEu vi! Que cena maravilhosa! Tenho certeza de que não era um sonho! Eu estava lá, ao lado daquela magnífica escultura memorial no cemitério de Misaq, olhando para aquelas lápides sem palavras que se estendiam sem fim. Eu tinha certeza de que elas poderiam me proporcionar uma inspiração sem precedentes, mas não imaginei que me dariam muito mais do que eu esperava, zombando generosamente da minha imaginação estéril.\nEu vi os fantasmas daqueles investigadores, levantando-se juntos naquele lindo crepúsculo envolto em névoa. Não consegui ver seus rostos, mas vi seus movimentos - como uma dança elegante, mas também como um ritual misterioso. Eles estavam fazendo uma saudação em direção ao Lago Negro, em direção a Misaq e a você. Os artistas das modernas salões estão obcecados em retratar o indivíduo, frequentemente desprezando essas grandes cenas, mas eu nunca pensei assim. Fiquei imensamente feliz diante da dança dos ghouls, e hoje, essa cena me fez chorar.\nAcho que isso não pode ser apenas uma coincidência. Hoje, exatamente no meu aniversário, eles me mostraram sua grandiosa dança conjunta, e creio que eles querem que eu transmita algo. Eu não sou bom em nada além de pintura, mas isso já é suficiente, não é? \nO esboço dessa pintura já está pronto, Guardião, por favor, venha ver meu estúdio! As lendas dos investigadores que já não têm nome, seus anseios que desejam contar a você, estão todos na minha tela!\nEu não me atrevi a nomear esta pintura, acho que esse privilégio deve pertencer a você.\nP.S.: Eu realmente não estou indo desenterrar corpos, eu prometo a você!\n\nPickman"
  },
  Mail_124296_Name = {
    Text = "Desejo de longa data do Investigador"
  },
  Mail_124296_Sender = {Text = "Pickman"},
  Mail_124297_Desc = {
    Text = "Olá, Guardião do Segredo: \n\n Você está com medo, ou melhor dizendo — com medo e ao mesmo tempo esperando que eu, no dia do meu aniversário, traga algo em nome da celebração? \n A proximidade enganosa, uma noite de sensualidade repentina, ou um mundo ilusório e intoxicante? \n Ah, nada disso, mesmo eu, às vezes, falo de assuntos sérios e enfadonhos. \n Você deve saber muito bem que sou uma existência que se entrega ao prazer, mesmo que os edifícios estejam prestes a desabar. \n Amor e desejo não curam a maior doença do mundo, que é a monotonia, mas como um tempero que provoca poder e caos, são insuperáveis. \n Infelizmente, com o passar dos séculos, talvez eu tenha me aprofundado demais no estudo das peças de teatro, sempre haverá alguns tolos que abrem o coração e dizem que viram sua alma solitária e desamparada. \n Hã. \n Mesmo eu, que gosto de jogar, frequentemente sinto um certo enjoo. \n E você... por que se conecta comigo? Para controlar, para restringir, ou para se aproveitar? \n Para proteger mais coisas, você certamente precisa de mais poder, e o desejo por poder gera ambições maiores. Quando isso amadurecer, quando será engolido... é algo que me fascina só de pensar, disposta a passar mais e mais anos ao seu lado. \n Shhh, não precisa me contar a resposta. \n Neste dia a cada ano, roubar uma noite do seu sonho, saborear e ponderar se sua ambição está crescendo, se sua intenção está mudando, é o melhor presente de aniversário que eu poderia dar a mim mesma. \n Por favor, não se incomode. \n\n \"Mil Ventoinhas\""
  },
  Mail_124297_Name = {
    Text = "Noite agradável"
  },
  Mail_124297_Sender = {Text = "Xu"},
  Mail_124298_Desc = {
    Text = "Guardião: \n\n Treinamento, combate, patrulha, desde o momento em que entrei para servir no exército, já me acostumei a preencher todo o meu tempo com as necessidades coletivas. \n Depois, ao liderar os Arans na migração pelo deserto, essas responsabilidades se expandiram ainda mais, a ponto de se gravarem na minha mente como uma lei, de modo que ao chegar em Misaq, sempre priorizei a agenda coletiva em relação aos assuntos pessoais. \n Mas ao interagir com os outros, especialmente com você, percebi que, tanto como Corpo Desperto quanto como ser humano, todos nós precisamos de um tempo que é só nosso, para apreciar momentos com aqueles que são importantes. \n Porque essa relação preciosa ancla nossa existência no tempo e confere um significado verdadeiramente insubstituível à nossa vida. \n Embora possa parecer um pouco ousado, cancelei todos os compromissos coletivos de hoje e liberei um dia inteiro. \n Preciso apenas de algumas horas, não, mesmo que seja uma hora, ou alguns minutos, desde que você esteja disposto a dedicar um pouco do seu tempo pessoal a mim, isso se tornará o significado deste dia especial para mim. \n\n Alva"
  },
  Mail_124298_Name = {
    Text = "Tempo Privado"
  },
  Mail_124298_Sender = {Text = "Alva"},
  Mail_124299_Desc = {
    Text = "Pequeno: \n\n Um ano pode parecer longo para você, mas para os viajantes do Mar de Princípios, é apenas um punhado de água do mar que passa rapidamente em um oceano sem fim. Felizmente, dentro dessa água do mar, ainda há algumas gotas cristalinas que deixam uma impressão duradoura. \n O dia de desconto da loja de alívio de preocupações é, sem dúvida, a mais preciosa entre elas. Não apenas porque trará cupons de desconto, mas porque eu sei que neste dia, um cliente certamente virá a esta pequena loja. \n A conexão entre as pessoas é um negócio, e todo negócio é uma conexão entre pessoas. Cada cliente entra em sua pequena loja em um momento específico, e cada pequena loja recebe seus clientes em momentos específicos. Ao longo do tempo, vi inúmeras preciosidades, e no final, esses momentos infantis se tornam as coleções mais valiosas - são a razão da existência desse tempo longo. \n Neste ano, a coleção mais preciosa está guardada na vitrine, esperando silenciosamente por seu cliente. \n Venha mais cedo, pequeno. \n A loja de alívio de preocupações já fechou suas portas. Hoje, ela está aberta apenas para uma pessoa. \n\n Daffodil"
  },
  Mail_124299_Name = {
    Text = "Nova coleção"
  },
  Mail_124299_Sender = {Text = "Daffodil"},
  Mail_124300_Desc = {
    Text = "Guardião do Segredo: \n\n Não sei se você ainda se lembra do momento em que estivemos juntos diante da porta? Naquele dia, eu abri uma fenda na verdade para mostrar a você a realidade do universo. \n Surpreendentemente, enquanto você experimentava a eternidade de contemplar inúmeros mundos, eu senti uma emoção incompreensível em um instante fugaz. \n Frequentemente me pergunto qual era a sensação naquele momento e por que eu, que compreendo a verdade, teria uma experiência tão incompreensível. \n Pensei por muito tempo, e com base no sistema de referência do mundo real, era um tempo que poderia ser chamado de \"eternidade\". \n Durante esse tempo que parecia um pouco longo até mesmo para este universo relativo, percebi que isso poderia ser o milagre ainda não definido. \n Neste dia especial, quero convidá-lo a se conectar comigo, através do meu olhar, para observar algumas existências que eu nunca observei antes; desta vez, o que vamos observar... não será mais tudo o que já foi determinado. \n Vamos juntos buscar o futuro além da verdade. \n\n Tawil"
  },
  Mail_124300_Name = {
    Text = "Além da Verdade"
  },
  Mail_124300_Sender = {Text = "Tawil"},
  Mail_124301_Desc = {
    Text = "Guardião: \n\n Este ano, como nos anos anteriores, parei todas as outras atividades e fiquei sozinho, tentando reescrever e renovar aquelas memórias relacionadas à minha terra natal. \n Elas estão mais distantes de mim, mesmo que eu me force a me acostumar com este corpo humano, tentando de todas as maneiras recordar e reviver conhecimentos e experiências relacionadas ao oceano. Neste mundo que está desaparecendo gradualmente, esquecer ainda é muito mais fácil do que lembrar. \n O único consolo é que nós, viajantes que nos afastamos de Lemuria, ainda temos um lugar onde podemos parar, onde podemos seguir os desejos do nosso rei, seguindo em silêncio e esperando em silêncio. \n Sei bem tudo o que você sacrificou e deu por isso, não sei como expressar minha gratidão a você. Antes que este corpo retorne a Lemuria, se houver qualquer lugar onde eu possa ser útil, estou disposto a oferecer toda a minha luz por isso. \n\n Seu sincero Faros"
  },
  Mail_124301_Name = {Text = "Farol"},
  Mail_124301_Sender = {Text = "Faros"},
  Mail_124302_Desc = {
    Text = "Querido Guardião do Segredo: \n\n Desde o dia em que ingressei em Misaq, uma infinidade de regras me cercou. Não é permitido levar servos para passear no evento, não é permitido pisar no rosto dos estudantes na praça do campus, não é permitido realizar atividades em grupo no auditório... \n Os odiados zeladores de Misaq me aprisionaram, e essa não é a vida que uma rainha de Isara deveria ter. Eu deveria desfrutar de tudo o que mereço, de vinhos deliciosos, de costas macias, e de meus amados servos... Em meu aniversário, que deveria ser um dia de libertação, esses pensamentos naturalmente surgiram. \n A noite já está avançada, e minha paciência com trivialidades se esgotou. Não vou te enviar para uma tarefa de meia-noite, nem vou deixar que você adivinhe sozinho. Eu preciso que você fique ao meu lado. \n Venha agora para a minha mansão, não hesite, tire todas as suas roupas e títulos desnecessários. \n Esta noite, e em todas as noites futuras, você me pertence. \n\n Você pode considerar isso como sua primeira tarefa permanente. \n\n Wanda"
  },
  Mail_124302_Name = {Text = "regras"},
  Mail_124302_Sender = {Text = "Wanda"},
  Mail_124303_Desc = {
    Text = "Guardião: \n\n Tinct me disse que planejou uma viagem interestelar após seu aniversário com a renda de seu show pessoal e gostaria de me levar junto. Mas... se eu também for, ela com certeza se distrairá cuidando de mim. Não quero que a felicidade dela seja diminuída por minha causa. \n Ela ama tanto a luz da vida, fascinada pelas inúmeras cores e pelo fluxo das estrelas neste universo. Se me levar, provavelmente não poderá cantar tão livremente e contemplar como gostaria... \n Então... você poderia me ajudar a convencê-la? Por favor, deixe-a viajar sozinha, fazer shows em diferentes planetas, abraçar todas as paisagens que ela anseia... ou você poderia ir no meu lugar? Afinal, Tinct e eu somos muito gratos a você e queremos retribuir sua bondade... se você quiser... \n Só, por favor, não a informe que este é meu desejo. Não quero ser um obstáculo na jornada livre dela. \n\n Faint"
  },
  Mail_124303_Name = {
    Text = "Sobre Viagem"
  },
  Mail_124303_Sender = {Text = "Faint"},
  Mail_124304_Desc = {
    Text = "Benfeitor: \n\n Estes dias vivendo com Pollux em Misaig, tão tranquilos, tão brilhantes, parecem um sonho... \n Embora Pollux ainda mantenha aquelas cortesia, dizendo palavras elegantes e corretas, posso sentir claramente que ele está lentamente voltando a ser quem era antes. Aquela distância impressionante que pertence ao \"Filho Santo\" está se dissolvendo suavemente no cotidiano. Todas essas transformações gentis são graças a você. \n Muitas vezes me pergunto como posso retribuir essa bondade. Não sou tão habilidoso quanto Pollux, capaz de criar presentes que o surpreendam. O prazer de voar, você já experimentou comigo muitas vezes. Pensei em como compartilhar a alegria com você neste dia especial. \n Talvez... você gostaria das minhas penas? Dizem que elas têm uma suavidade que acalma o espírito. Então, se um dia você se sentir cansado ou apenas quiser um canto tranquilo, sinta-se à vontade para vir até mim. Minhas asas sempre estarão dispostas a se abaixar para você. \n\n Castor"
  },
  Mail_124304_Name = {Text = "Pena"},
  Mail_124304_Sender = {Text = "Castor"},
  Mail_124305_Desc = {
    Text = "Meu pequeno·prisioneiro: \n\n Ouvi dizer que Missaga está na moda com um jogo de interpretação de papéis, algo sobre bruxas, lobisomens... Tsc, não soa nada romântico~ Eu pensei em um jogo muito mais divertido! \n Assim, você faz o papel de prisioneiro e eu faço o papel de guarda. Quando eu agitar meu pequeno chicote, quero ouvir gemidos altos, ok~ A cera derretida escorrendo sobre seu corpo traz uma dor ardente e prazer... Ah, só de imaginar essa cena, já começo a me sentir doce~ \n Ah, você deve estar franzindo a testa ao ler isso, não é? Que desobediente~ Hoje é meu aniversário, sabia? Querido pequeno prisioneiro, você deve atender um pouquinho do meu desejo egoísta, certo? \n Se não der, então... que tal você ser o guarda e eu ser sua prisioneira? O que acha? Eu vou te satisfazer~ \n\n Pandia"
  },
  Mail_124305_Name = {
    Text = "Representação Cenográfica"
  },
  Mail_124305_Sender = {Text = "Pandia"},
  Mail_124306_Desc = {
    Text = "Guardião:\nBenfeitor, hoje é meu aniversário. Neste dia especial, quero lhe contar sobre minha situação atual: sob a orientação de Goliath e do professor Lotan, parece que... estou cada vez mais capaz de tocar o poder em meu sangue. Ele não está mais adormecido, mas, a cada prática, murmura e flui em meu corpo, sendo gradualmente liberado. \n\n\n\nNão consigo dizer exatamente quando completarei a metamorfose final e me tornarei um descendente mais puro do Mar Profundo. Talvez amanhã, talvez na próxima semana, talvez no próximo mês... Mas saiba que, não importa quão longo seja esse processo e quantas dificuldades eu enfrente, as palavras de encorajamento que você me disse, eu sempre... as guardo em minha memória. Vou continuar me esforçando. \n\nHá uma coisa pela qual eu preciso me desculpar, acabei de saber do escritório de correios de Misaq que, ao enviar dinheiro em espécie, é necessário pagar uma taxa adicional de 2 reais. \nPara cobrir a cota do ano passado, vou retirar mais uma quantia das minhas reservas. Elas não são fáceis para mim, mas o sangue do Mar Profundo tem promessas que devem ser cumpridas. \n\nCaecus"
  },
  Mail_124306_Name = {
    Text = "Taxa de serviço..."
  },
  Mail_124306_Sender = {Text = "Caecus"},
  Mail_124307_Desc = {
    Text = "Guardião: \n\nPreste atenção, esta noite, de qualquer forma, venha comigo à \"aquela loja\". \nAs roupas de disfarce já foram enviadas para você, é imprescindível, de jeito nenhum, que ninguém nos reconheça! \nOs doces limitados da \"aquela loja\" foram colocados à venda, aquele odioso sujeito que não se sabe de onde veio deve ter comprado um monte de gente, não podemos deixar que saibam o paradeiro desta senhorita. \nEmbora aquele sujeito tenha reservado todos os itens limitados de todas as confeitarias de Londinium para que eu não possa comprá-los, mas... hm hm. \nEsta senhorita já havia combinado com o chef da \"aquela loja\" para que ele retirasse do menu o melhor dos melhores. \nHmph, hoje vou fazer aquele sujeito saber que algumas coisas não podem ser resolvidas apenas com dinheiro. \nNa hora, vamos entrar sorrateiramente pela porta dos fundos, abrir a caixa de ferro que foi triplicadamente criptografada, e assim conseguiremos a edição limitada da edição limitada. \nComo recompensa, eu vou te dar um pedaço (riscar), metade do bolo! \nÀs onze horas desta noite, estarei no quarto esperando por você, você deve, com certeza, vir! Entendeu? \nTem que manter segredo, senão se as informações vazarem e aquele sujeito descobrir nosso paradeiro, tudo estará acabado! \n\nMurphy"
  },
  Mail_124307_Name = {
    Text = "Batalha de Roubo de Bolo"
  },
  Mail_124307_Sender = {Text = "Murphy"},
  Mail_124308_Desc = {
    Text = "Guardião: \n\n Lamento informar que o Teatro Londinium cancelou completamente a apresentação de magia do Grande Mágico Casiah, pelos seguintes motivos: preços dos ingressos excessivamente altos, o excesso de coisas estranhas que todos têm visto recentemente causando falta de interesse pela magia, o desaparecimento de espectadores em várias apresentações consecutivas, e a frequência com que a polícia encontra o dono do teatro pedindo ao Grande Mágico Casiah para suspender as apresentações e colaborar com a investigação, e assim por diante. \n Recentemente, devido a movimentos estranhos em Blackpool, minhas apresentações realmente tiveram algumas pequenas falhas, mas isso são coisas menores, porém o segundo ponto é absolutamente intolerável para o Grande Mágico Casiah! \n Refleti muito sobre isso e finalmente pensei em uma nova apresentação perfeita! Manipulação de cadáveres, ressurreição de mortos, viagens dimensionais, infecção emocional, tentáculos gigantes... tudo isso não é nada! Antes, influenciado pelo aquele maldito cão dimensional, o controle do tempo sempre foi um tabu neste setor, mas agora que aquele cão maligno foi selado, a carreira mágica do Grande Mágico Casiah vai alcançar um novo patamar! \n A apresentação está marcada para esta noite, completamente gratuita, e o lugar no centro da primeira fila já está reservado para o guardião, além de uma surpreendente interação que está esperando por você! Aproveite a honra de ser o primeiro espectador interativo do maior show de mágica da nova era! \n Para restaurar a glória do Grande Mágico Casiah! \n\n Casiah"
  },
  Mail_124308_Name = {
    Text = "Casiah, faça a mágica ser ótima novamente!"
  },
  Mail_124308_Sender = {Text = "Casiah"},
  Mail_124309_Desc = {
    Text = "Senhor: \n\nA irmã Sylvia veio me contar que, neste ano, no meu aniversário, elas vão me levar para andar na roda-gigante. \nLily já leu em um livro de desenho que a roda-gigante é uma roda muito, muito grande, e sentar nela permite que você gire devagar, devagar, até o céu, vendo os passarinhos voando ao redor, parece muito feliz. \nMas a irmã Sylvia disse que \"na verdade há algumas diferenças\". Lily não entende o que isso significa. \nEla também disse que o lugar da roda-gigante é muito alto, e é melhor eu levar um responsável. \nLily não entende o que é um responsável, mas ela quer viajar entre as nuvens com o senhor. \nDepois do almoço, eu e a irmã Sylvia vamos te esperar do lado de fora do dormitório. \n\nLily"
  },
  Mail_124309_Name = {
    Text = "Roda-gigante"
  },
  Mail_124309_Sender = {Text = "Lily"},
  Mail_124310_Desc = {
    Text = "Guardião (desta vez eu finalmente escrevi certo! Impressionante, não?):\n\n Chegou a hora de escrever essas coisas melosas novamente, já estou acostumado. Neste momento, eu e Marrom estamos nos perguntando o que vamos te oferecer para comer hoje!\n A comida de rua nos becos do Distrito Leste é, claro, deliciosa, mas hoje eu planejo levar você e Marrom para algo melhor — ou seja, aquelas coisas que vocês, do Zona Oeste, adoram.\n Por exemplo, aqueles pratos particulares cobertos de molhos e especiarias, com porções pequenas, pratos grandes e preços absurdos, é quase como roubo. Ao pensar nisso, sinto meu bolso começando a vazar, deve ser o dinheiro saindo, deixando suas marcas.\n Mas você é, além da irmã e do Marrom, a pessoa mais importante e querida para mim. Os habitantes do Distrito Leste não são mesquinhos com seus próprios, então hoje todas as despesas ficarão por minha conta e do Marrom.\n Não subestime a gente, nós ganhamos uma boa grana entregando leite, jornais, mensagens e outros serviços, pode ficar tranquilo!\n\n Seu bom parceiro, Jenkin, e Marrom"
  },
  Mail_124310_Name = {
    Text = "Hoje eu e Marrom pagamos a conta!"
  },
  Mail_124310_Sender = {Text = "Jenkin"},
  Mail_124311_Desc = {
    Text = "Caro Guardião do Segredo: \n\n Você já deve ter ouvido falar das grandes conquistas de Sylvia ao destruir completamente o cassino subterrâneo de Misaq, certo? Mas hoje é meu aniversário, e se não houver alguma atividade que faça a adrenalina disparar, não seria um desperdício de um dia tão especial? \n Depois de muita consideração, decidi convidá-lo como meu bom Watson para juntos pegarmos o ladrão da noite que recentemente se aventurou da Cité até aqui, roubando tesouros do Grande Museu. \n Enquanto estava tomando um drink no \"Bar Apollo\" fora da escola, ouvi acidentalmente eles se gabando de suas façanhas em roubar joias caras. O bartender não deu atenção, mas eu percebi: esmeraldas, safiras, diademas de diamante, exatamente como os itens roubados. Para não levantar suspeitas, marquei bem eles, pronto para pegá-los em flagrante quando voltarem para a base. \n Às sete da noite, na parada do trem especial de Misaq na porta da escola, não falte. \n\n Ryker"
  },
  Mail_124311_Name = {
    Text = "Plano de caça"
  },
  Mail_124311_Sender = {Text = "Ryker"},
  Mail_124312_Desc = {
    Text = "Guardião do Segredo: \n\nO tempo em Misaq parece passar de forma mais leve do que em qualquer outro lugar. Algumas palmas, alguns aplausos, e um ano já se foi. \nNeste ano, adquiri alguns novos hábitos. Antes, quando eu subia ao palco, mesmo que o teatro estivesse lotado, para mim parecia estar vazio. Eu dançava em um palco deserto, diante de um teatro vazio, e o único som que ecoava pelo mundo era o das minhas sapatilhas. E agora, sempre que a cortina se abre, eu vejo você. Milhares de assentos estão vazios, mas apenas você me observa. Em seu olhar, minha dança recuperou seu significado. \nUm ano se passou, sua dança ainda é tão desajeitada, mas aqueles olhares vibrantes na plateia conseguem facilmente transcender os passos comuns do palco. Aqueles olhares são um riacho, lavando meus passos cada vez mais comuns. Nessa dança conjunta entre dançarinos e espectadores, estou gradualmente me aproximando do templo que sempre busquei. Finalmente percebi que, para a dança, o público e o dançarino são igualmente importantes. \nPor vários meses, estive me preparando para uma dança. Ela foi concebida sob seu olhar, nasceu de sua silhueta. Agora, ela está pronta. \nAcredito que ela espera, esta noite, que você seja a primeira a testemunhá-la. \n\nLiz"
  },
  Mail_124312_Name = {
    Text = "Dançarino e Público"
  },
  Mail_124312_Sender = {Text = "Liz"},
  Mail_124313_Desc = {
    Text = "Guardião do Segredo: \n\n Graças à aceitação deste lugar, tive muitas conversas com o rei neste ano. Embora a Chegada do Reino Divino ainda esteja distante, o tempo em Lemuria parece estar se prolongando em Misaq. \n Você e o rei me disseram que a crença não deveria ser tudo na minha vida. Eu era teimoso, mas as experiências recentes parecem ter mudado minha mentalidade. Orar com muita frequência pode, talvez, incomodar meu Senhor. Além de um serviço devoto, meu Senhor pode também desejar que seus fiéis tenham uma vida superficial que lhes pertença. \n Compreendendo isso, tentei fazer algumas pequenas mudanças. Visitei todos os famosos confeiteiros de Londinium e pedi que me ensinassem os métodos de panificação. Eles têm alguns segredos não revelados, mas, com a bênção do meu Senhor, consegui que eles falassem. Ontem, fiz algumas tentativas pela primeira vez, e alguns fiéis me disseram que acharam o sabor muito bom, mas seu paladar é tão duvidoso quanto sua lealdade. \n Gostaria de convidá-lo a vir ao meu pátio hoje para experimentar. Confio em seu gosto e também em sua franqueza. Se não estiver bom, espero que você possa ser direto, e eu farei melhorias sérias. \n Agradeço muito. \n\n Miryam"
  },
  Mail_124313_Name = {
    Text = "Outra Especialidade"
  },
  Mail_124313_Sender = {Text = "Miryam"},
  Mail_124314_Desc = {
    Text = "Senhor/a Guardião do Segredo: \n\n Quanto ao significado da vida e da morte, suponho que você já esteja cansado de ouvir sobre isso, não é? Nas magníficas memórias dos mortos na Necrópole, a coisa mais importante que aprendi é que, em vez de buscar o significado de se alimentar, o que realmente importa é a comida diante da mesa. \n Nos tempos antigos da humanidade, nossos ancestrais já tinham explorado todos os significados da alimentação — paixão, desejo, prazer. Não se alimenta para viver, mas vive-se para se alimentar. Infelizmente, esses desejos primitivos e puros foram gradualmente esquecidos ao longo do tempo, e esse grupo tornou-se cada vez mais complexo. \n Portanto, nomeei o tema do banquete de hoje como \"Puro\". Neste dia cerimonial, todas as complexidades nos deixarão. Nesta mesa, haverá apenas pura e primitiva paixão e desejo, apenas degustadores e comida, apenas você e eu. \n Aceite meu convite mais sincero. Você não vai recusar, certo? \n\n Doresain"
  },
  Mail_124314_Name = {
    Text = "Banquete Puro"
  },
  Mail_124314_Sender = {Text = "Doresain"},
  Mail_124315_Desc = {
    Text = "Meu querido Guardião do Segredo: \n\n Meu coração parece estar crescendo... Eu sei que isso soa estranho para um Corpo Desperto, mas é diferente do que era antes. Como posso descrever isso para você? \n Não importa quão gentil e carinhosos aqueles bons homens sejam comigo, tentando me aquecer, após a partida do meu irmão, meu peito sempre esteve vazio. Quanto mais eu ando sob o sol, mais sou arranhada por aquele calor. Em vez disso, a escuridão e a umidade me trazem conforto, como se, enquanto eu permanecesse em um lugar frio, o amor severo e doloroso de meu irmão nunca tivesse partido. \n Mas agora, após esses anos de crescente intimidade com você, a cada vez que o vejo, a cada vez que aquela dor que você me presenteia atinge minha pele e se transmite aos meus ossos - ah, a felicidade dentro do meu peito cresce a cada dia. Desde que você me golpeie sem piedade, me insulte, me destrua, eu sei que sempre haverá um lugar neste mundo onde eu realmente posso pertencer. \n Essa felicidade pode durar até o próximo ano? E no ano seguinte? Se todos os desejos feitos no meu aniversário se realizassem, meu único desejo seria ser sempre olhada por você com desprezo, e sentir dor... mais e mais dor. Quando você erguer a mão, o primeiro sentimento que eu terei será aquele cheiro familiar, cruel e feliz. \n\n Muito, muito ansiosa para ser golpeada por você, Leigh"
  },
  Mail_124315_Name = {
    Text = "Meu coração"
  },
  Mail_124315_Sender = {Text = "Leigh"},
  Mail_124316_Desc = {
    Text = "Guardião\n\nEmbora eu queira saber como foram seus treinos recentes, fique tranquilo, hoje não estou aqui para pressioná-lo a treinar música.\nEsta manhã, fui ao estúdio de música como de costume, mas cheguei trinta e cinco minutos atrasado. Treinar música às sete da manhã é um hábito que mantenho há várias décadas, e hoje ele foi facilmente quebrado. O motivo foi que, ao passar pelo corredor da escola, ouvi o canto de um rouxinol.\nQuebrar um hábito mantido por anos não é fácil de aceitar, e para mim é ainda mais difícil. Estranhamente, não me senti decepcionado ou com raiva de mim mesmo como imaginei que faria. No início, senti um momento de pânico. Mas depois, tive que admitir que a melodia que ecoava em minha mente era agradável.\nLondinium sempre é despertado pelo canto dos rouxinóis, um som que ouço todos os dias, e é curioso que, após tantos anos, foi a primeira vez que prestei atenção a eles. Fiquei parado no corredor, ouvindo suas canções, e durante aqueles trinta e cinco minutos, senti que a mais sublime melodia do universo estava escondida em suas pequenas cordas vocais.\nTalvez a vida aqui torne as pessoas complacentes, ou talvez a atmosfera aqui as torne mais suaves. De qualquer forma, acho que isso deve ter a ver com você.\nAceitei essa mudança com alegria em apenas dez minutos. A vida, assim como a música, tem seu ritmo e suas mudanças eternas; no dia do nascimento, talvez esses pontos de mudança já estejam destinados a acontecer. Também quero agradecer a você, por me dar a oportunidade de parar e ouvir aquilo que eu costumava ignorar. Agradável, sem dúvida. Acho que este será o início de um novo movimento em minha vida musical.\nPor isso, quero convidá-lo para irmos juntos à floresta densa fora da escola ao cair da tarde. Os sons da natureza ao entardecer são diferentes dos da manhã, mas acredito que ambos serão novas inspirações em nossa vida musical.\n\nHameln"
  },
  Mail_124316_Name = {
    Text = "Som da Natureza"
  },
  Mail_124316_Sender = {Text = "Hameln"},
  Mail_124317_Desc = {
    Text = "Nobre: \n\n Acabei de ver o e-mail de aniversário que Faint escreveu para você... Como sempre, ela pensa nos outros, e entre irmãs nunca houve dívidas. Eu nunca a vi como um fardo, e sem a proteção dela, eu não teria a oportunidade de fazer uma turnê agora. \n Respeitado nobre, você sempre foi meu ouvinte mais importante. Então, desta vez, eu também preparei secretamente uma passagem para você - sinceramente o convido a embarcar conosco nesta jornada interestelar. Com você ao nosso lado, acredito que o fardo da minha irmã será aliviado. \n Além disso, fique tranquilo, durante a viagem não iremos perturbar seu tempo pessoal. Tanto eu quanto minha irmã esperamos que você possa desfrutar da viagem, sentindo livremente cada nebulosa e cada encontro desconhecido. \n\n Tinct"
  },
  Mail_124317_Name = {
    Text = "Convite de Viagem"
  },
  Mail_124317_Sender = {Text = "Tinct"},
  Mail_124318_Desc = {
    Text = "Guardião: \n\nO aniversário está se aproximando, mas meus pensamentos sempre voltam à Cité. Sinto falta especialmente das esculturas nas exposições de arte. Suas posturas silenciosas já bateram inúmeras vezes às portas da minha inspiração. \nPassando o dia todo no estúdio cercado por esculturas, sem a troca artística, há muito tempo me sinto entediado. Nesta época do ano passado, para comemorar meu aniversário, esculpi inúmeros bolos de escultura. O entusiasmo inicial, agora já se acalmou. \nAgora, com dificuldade de movimento, retornar à Cité se tornou um luxo. Se você tiver planos de ir investigar, poderia prestar atenção nas novas obras nas exposições de arte para mim? Desejo, através de seus olhos, tocar novamente aquela beleza artística diversificada e inclusiva. \nComo retribuição, estou disposto a criar uma nova escultura para você, chamada \"O Guardião na Cité\", o que acha? \n\nSanga"
  },
  Mail_124318_Name = {
    Text = "Saudade de Cité"
  },
  Mail_124318_Sender = {Text = "Sanga"},
  Mail_124770_Desc = {
    Text = "Guardião: \n\n Devido ao fato de que a cada ano meu acesso ao laboratório é cancelado, este dia se tornou especial de uma maneira nada agradável. Para não perder tempo com trivialidades ineficazes, fui ao arquivo. \n Lá, encontrei duas coisas: um caderno de tarefas, coberto de páginas em branco sem valor. \n O outro também era um caderno de tarefas, que me fez perceber que subestimei a vastidão do conhecimento, pois os processos de inferência e conclusões nele contidos me mostraram que existem coisas com um valor ainda mais baixo do que a inexistência. \n E ambos os cadernos têm o mesmo nome escrito: nosso grande Guardião de Misaq %player%. \n Erica me disse que você quer saber o que me dar de presente de aniversário. \n Você pode me dar uma resposta. \n Eu também gostaria de saber qual fato me surpreenderá mais. É a pura preguiça e descaso levados ao extremo, ou você realmente estudou durante todo um ano letivo, apenas para deixar esses resíduos acadêmicos na desesperança inútil? \n Se for a primeira opção, desde que haja uma justificativa adequada e que comprove que você dominou completamente o conhecimento ensinado em sala de aula, posso solicitar ao colégio a dispensa de tarefas para você. Claro, isso não significa que eu apoio essa indolência que pode torná-lo completamente preguiçoso, mas enquanto você conseguir passar nos meus testes, não sou o tipo de pessoa antiquada que se importa em dar alguns privilégios aos meus alunos. \n Se for a segunda opção, como seu primeiro guardião, acredite em mim, não importa quão difícil seja moldar você, sempre encontraremos uma técnica que eu domine para melhorar seu conhecimento excessivamente escasso, salvando-o do sofrimento da ignorância. \n Hoje à tarde, às quatro horas, estarei no arquivo para avaliar pessoalmente seu domínio do conhecimento da aula, não se atrase. \n\n Doll"
  },
  Mail_124770_Name = {
    Text = "Privilégio"
  },
  Mail_124770_Sender = {Text = "Doll"},
  Mail_124771_Desc = {
    Text = "Cachorrinho de Misaq: \n\n Este ano você também está preso naquelas rotinas repetitivas, causando problemas, salvando o mundo, fazendo amigos, aprendendo coisas novas, continuando a criar uma falsa aparência de que tudo está como de costume. \n Afinal, mesmo que você retire seu cérebro do corpo, e a luminis se desloque de uma dimensão para outra, isso não afeta sua corrida e agitação ridículas que são risíveis. \n É realmente barulhento e ocupado, querido cachorrinho. \n Você não acredita nesses fatos, você insiste em prolongar seu sofrimento, tornando o processo de aniquilação mais arrastado, qual é o seu objetivo? Você está apenas fazendo-se de tolo, ou os humanos realmente podem ser tão estúpidos assim? Mesmo que eu tenha realmente aberto o córtex cerebral do seu corpo, isso ainda permanece um mistério para mim. \n Parabéns, você realmente me fez vacilar, eu comecei a duvidar: se observar você me trouxe tanto prazer, então tudo ainda pode ser considerado sem sentido? \n Continue a orar de maneira sem sentido, como você é bom em fazer, não importa a quem você reze. \n Oro para que você possa sempre me manter preso, cachorrinho, assim eu e você podemos encontrar algum prazer em um mundo sem sentido. \n\n \"Dor\""
  },
  Mail_124771_Name = {Text = "Ore"},
  Mail_124771_Sender = {
    Text = "Doll: Inferno"
  },
  Mail_124772_Desc = {
    Text = "Parceiro: \n\nEscrever para você todos os anos no seu aniversário parece ter se tornado uma tradição. \nEu ainda me lembro do primeiro aniversário em que escrevi para você, quando meu pai concordou pela primeira vez que eu poderia planejar meu próprio aniversário. Eu te convidei para sair comigo e, depois disso, vivemos muitos primeiros momentos juntos. \nMuitas coisas mudaram desde então, mas pensando bem, parece que nada mudou; ainda estamos trilhando o caminho que escolhemos, e ainda temos um ao outro ao nosso lado, e você continua sendo o parceiro mais importante para mim. \nEntão, embora meu pai tenha acabado de trazer um bolo e me perguntado se eu gostaria de ir à festa que ele está organizando para mim esta noite, eu tenho outros planos. \nLondinium lançou um novo filme que está fazendo muito sucesso, mas a academia e a associação já confirmaram juntos que não há nenhuma reação espiritual nele. \nIsso significa que, de fato, é apenas uma obra \"comum\" muito impressionante. \nEu tenho dois ingressos, você pode presumir que não fui incomodar a Senhora Sorel, pois os ingressos são muito difíceis de conseguir. \nEntão, parceiro, você estaria disposto a me acompanhar neste tempo? Talvez possamos nos afastar temporariamente das situações excepcionais que lidamos todos os dias e passar uma \"noite comum\" juntos. \nE em cada amanhã que se seguir, quando acordarmos, não importa o que aconteça no mundo, eu enfrentarei isso com você. \n\nRamona"
  },
  Mail_124772_Sender = {Text = "Ramona"},
  Mail_124773_Desc = {
    Text = "Guardião: \n\n Graças à conexão especial entre eu e aquele eu, assim como ao link entre você e eu, mesmo sem estar sempre ao seu lado, eu tenho um leve conhecimento sobre seus movimentos no último ano. \n Você tem estado ativo em outro mundo, parece que ainda trouxe uma mudança chamada \"esperança\" para ele, mesmo olhando para cima no Poço Negro dia após dia, essa energia, como um brilho, também me aqueceu. \n Comecei a retomar minha rotina anterior, mas de uma forma diferente, agora não enfrento a aniquilação inevitável com uma mentalidade de luta em vão. Você me ensinou coisas novas, e antes do fim inevitável, o processo em que cada existência se esforça ao máximo para perdurar é a razão pela qual a civilização, a alma e a vontade têm significado. \n Não importa quão breve essa época seja para o mundo em que estou, continuarei tentando. Mesmo que seja apenas para ver novamente aqueles rostos familiares e conversar com eles, essa tentativa não é de forma alguma sem sentido. \n Até você parar, continuarei caminhando por este caminho, por favor, permita-me ser teimoso ao considerar isso como uma forma de estar ao seu lado, assim, talvez você possa, ao longo do caminho em constante movimento, ocasionalmente pensar que sempre há um eu aqui, fazendo o mesmo que você. \n\n \"Ramona\""
  },
  Mail_124773_Sender = {Text = "\"Ramona\""},
  Mail_124774_Desc = {
    Text = "Matar o alvo é simples, mas lidar com as consequências é complicado. \n Eu pretendia seguir a tradição do ano passado e ajudar você a matar alguém este ano. \n No entanto, notei que você não tem usado o último presente que lhe dei e, após uma reflexão cuidadosa, embora não saiba se isso seja a razão, percebi minha falha. \n Você pode ficar tranquilo, embora eu normalmente ofereça apenas serviços de matar inimigos para os empregadores do passado, para evitar vários tipos de problemas, também tenho muita experiência em destruir evidências. Mesmo que a pessoa que você deseja matar esteja sob a proteção de regras e ordens complicadas, você não precisa se preocupar, eu cuidarei de tudo. \n Eu prometo, ninguém conseguirá rastrear você. \n Depois de escolher a pessoa, basta me dizer o nome, não importa onde eu esteja, irei imediatamente ajudá-lo a resolver isso. \n Desejo a você um feliz feriado e espero que você se sinta feliz no dia do meu nascimento, Guardião. \n\n\n Helot"
  },
  Mail_124774_Name = {
    Text = "Aqueles que matam com frequência sabem\n..."
  },
  Mail_124774_Sender = {Text = "Helot"},
  Mail_124775_Desc = {
    Text = "Tudo bem, claramente vocês não estão preparados para parar com esse comportamento, e pelo que eu sei, eu já me acostumei com o \"costume de dar presentes\".\nMas um dia você vai se arrepender dessa bondade, acredite em mim.\nAgora que penso, isso pode ser uma das coisas que mais me arrependo, droga, eu nunca pensei que me arrependeria de matar alguém.\nNinguém sabe melhor do que eu que a chamada desculpa não tem valor algum, mas antes que esse dia chegue, farei o possível para compensar, apenas porque quero fazer isso.\nQuando você me odiar no futuro por causa dessa coisa, não precisa se sentir culpado por isso.\nEu aceitarei toda a sua ira.\n\nH"
  },
  Mail_124775_Name = {
    Text = "Você se arrependerá"
  },
  Mail_124775_Sender = {
    Text = "Helot: Catena"
  },
  Mail_124776_Desc = {
    Text = "Guardião: \n\n Chegou novamente o dia do nascimento, que deveria ser um dia de celebração pela vida, então sempre que este dia chega, sinto algumas emoções maravilhosas. \n Meu nascimento parece ser para perseguir a morte, e quando me distancio do tema da morte, a vida... ou melhor, a consciência continua a se estender por um momento. O que isso realmente significa para mim? \n Em vida, a dor e a culpa se entrelaçam de maneira tão inseparável com minha existência que parece que só com a chegada da morte a vida realmente me pertence pela primeira vez. \n No ano passado, este ano, ou talvez em cada ano futuro. Eu tive um tempo tão longo que quase parece infinito para experimentar, cada dia é semelhante ao dia anterior, mas também diferente. Quando a vida não está mais entrelaçada com dor e propósito, como será seu fim, ou o chamado fim, ainda chegará? \n Este tema é muito grande, eu não consigo entender completamente. \n Mas a emoção de querer registrar esses pensamentos estranhos é tão real, e sinto que a resposta parece tão óbvia. \n Pelo menos para mim, são esses momentos concretos e preciosos, não importa quão confusa minha mente esteja, não importa como eu tenha dificuldade em encontrar raízes, eu sei claramente para onde eles podem flutuar, onde podem ser aceitos, e eu mal posso esperar para revelá-los a você. \n Talvez no mesmo dia do próximo ano, eu encontre um significado mais autêntico, mas agora, eu espero poder, de forma egoísta, preservar essas pequenas dependências que somente você e eu conhecemos. \n Sim, Guardião, você e todos da Misaq são as raízes desconhecidas dentro de mim. \n Obrigado, como sempre, desejo que você seja eternamente feliz e eternamente em paz. \n\n Nymphaea"
  },
  Mail_124776_Name = {
    Text = "Sistema radicular"
  },
  Mail_124776_Sender = {Text = "Nymphaea"},
  Mail_124777_Desc = {
    Text = "Recentemente, Yu inventou uma nova forma de relaxamento - a sesta do Reino Divino. \n Diferente de uma sesta breve e apressada, durante a sesta do Reino Divino, Yu se afasta do longo Trono de Pedra Azul, constrói uma esfera que bloqueia os sons com o toque do pulso e preenche todo o espaço com água do mar especial. \n Essa água do mar não só pode emitir o aroma que Yu deseja e se transformar na paisagem que Yu quer ver, mas também pode suportar o corpo de Yu com a intensidade adequada de todas as direções. \n Portanto, independentemente da posição que Yu adote, pode experimentar essa sensação de estar envolto em um acolhedor e luxuoso edredom. \n Nesse momento, Yu pode relaxar a mente na fragrância que mais gosta, desfrutando da tranquilidade isolada do mundo, apoiando-se no travesseiro favorito de Yu e adormecendo em paz. \n Como o servo mais querido de Yu, considero que no dia do seu aniversário, nada seria mais apropriado do que compartilhar essa tranquilidade com você. Se você estiver interessado, pode vir ao local secreto que mencionei da última vez. Não se preocupe com sua segurança, Yu irá criar um espaço apenas para você, protegendo-o da influência dos sonhos que emanam de Yu. \n Não se esqueça de trazer seu travesseiro mais confortável. \n\n Tulu"
  },
  Mail_124777_Name = {
    Text = "Intervalo para o almoço"
  },
  Mail_124777_Sender = {Text = "Tulu"},
  Mail_124778_Desc = {
    Text = "Minha luz: \n\n Eu e Castor já nos adaptamos à vida em Misaq. Depois de escapar das intrigas sangrentas da igreja, sinto que estou recuperando meu antigo eu. \n Embora atualmente ainda seja inevitável misturar algumas sombras do \"Filho Santo\" nas minhas ações e palavras cotidianas, acredito que em breve poderei lavar completamente essa arrogância e distanciamento, mantendo apenas a humildade diante do divino e a determinação de seguir meu caminho. \n Mais cedo, recebi um presente inesperado, um livro lindamente encadernado, que fala sobre pessoas que voltam para casa e reencontram suas infâncias. Junto com ele, veio um bilhete que dizia: \"Desejo que você encontre logo seu eu original.\" \n Ao ler essa frase, memórias do passado afloram à mente — o carinho da comunidade de Misaq, sua orientação, e meu irmão... o abraço caloroso. \n Portanto, neste aniversário, gostaria de convidar todos da comunidade de Misaq para participar da festa de aniversário que estou organizando para mim e meu irmão. Sem a ajuda de todos, nunca teríamos a chance de recuperar aqueles momentos iniciais. \n Eu reservei um restaurante com as economias que acumulei recentemente. O chef de lá tem experiência com cozinhas de todo o mundo e acredito que cada um poderá saborear o gosto que mais lhe é familiar. \n\n Pollux"
  },
  Mail_124778_Name = {
    Text = "Recuperar a infância"
  },
  Mail_124778_Sender = {Text = "Pollux"},
  Mail_124779_Desc = {
    Text = "Decidi aceitar o convite da arena subterrânea nos arredores para participar de uma luta até a morte. \n Embora os dias no Clube de Trutas sejam bons, isso é muito monótono; todos os dias é apenas matar peixes. Talvez eu tenha realmente conquistado as trutas, mas conquistar trutas não é o mesmo que conquistar! \n O sangue de guerreiro dentro de mim está fervendo, sempre ansiando por uma batalha que faça o coração disparar, e agora, a oportunidade chegou. \n O careca que entrou em contato comigo disse que trouxe três pítons de Natai, dois ursos demoníacos, quatro crocodilos Serinas e um monte de criaturas estranhas que não consigo lembrar o nome, o que é suficiente para eu lutar a noite toda. \n Pedi especialmente para que a luta fosse marcada para hoje, para poder mostrar a você no meu aniversário — eu, Uvhash, o último guerreiro romano, conquistador de todas as feras do mundo! \n Hoje, o que vai cobrir o chão não serão mais os restos das trutas, mas sim sangue e os corpos de bestas exóticas! \n\n Uvhash"
  },
  Mail_124779_Name = {
    Text = "Conquistar a Besta"
  },
  Mail_124779_Sender = {Text = "Uvhash"},
  Mail_124780_Desc = {
    Text = "\"Cavaleiro da Chave Prata\":\n\nGuardião! Estava modificando o \"Fantasma\" agora há pouco, quando a Mosk de repente me trouxe um grande — pacote de peças, dizendo que era um presente de aniversário para mim, e só então me lembrei que hoje é meu aniversário!\nEntão, escrevi rapidamente uma carta para você, sério, como pude esquecer novamente hoje, claramente já escrevi... quantos bilhetes mesmo?\nMas isso não importa, o importante é que lembrei do que disse que faríamos no dia do meu aniversário — eu vou pilotar o \"Fantasma\" e levar você e a Mosk para dar uma volta de cem voltas em Londinium!\nEmbora a Mosk não entenda nada de mecânica, ela trouxe tantas peças que posso juntar todas as que preciso. Agora, o \"Fantasma\" modificado já é uma versão super reforçada (por enquanto)!\nEu dei um nome para essa aventura, chamei de A Aventura de Nautila, o Guardião do Segredo, Mosk e o \"Fantasma\", que tal? É bem direto e fácil de lembrar, assim eu não vou esquecer dessa aventura.\nHehe, estou muito ansioso, Guardião, espere só um pouquinho, \"Cavaleiro Fantasma\" Nautila e \"Cavaleiro Vórtice\" Mosk já estão chegando!\nEquipe de aventura do \"Fantasma\", avançar!\n\nNautila acelerando em direção a você"
  },
  Mail_124780_Name = {
    Text = "\"Ataque de Fantasma\"!"
  },
  Mail_124780_Sender = {Text = "Nautila"},
  Mail_124793_Desc = {
    Text = "Prezado e grande <Del:adorável> Guardião do Segredo {Male=Senhor,Female=Senhorita}:\n\nAhem, faz tempo que não nos falamos, nosso querido Guardião {Male=Senhor,Female=Senhorita} está com saudades de mim?~\nAgora você é uma grande celebridade em Misaq, todos os estudantes estão aprendendo sobre suas proezas heroicas, qualquer coisa que tenha uma mínima conexão com você pode ser vendida a preços exorbitantes no mercado negro!\nMas isso é normal, afinal, quem manda você ser a \"lenda viva\", o único Guardião do Segredo de Misaq? \nNeste ano, muitas coisas interessantes aconteceram em Misaq — Aurita fez amizade com alguns biscoitos de gengibre, o Professor Doll explodiu dezessete laboratórios para mudar o visual do seu cérebro, Castor foi enganado por Agrippa para ajudá-la em um exame, e o resultado foi pior do que se ela tivesse feito sozinha!\nAh, e aquele maldito ratinho, ele realmente roubou meu valioso filme, que era a forma de gato da Senhora \"24\" que eu consegui capturar com tanto esforço!\nAlém disso, há muitas outras coisas, eu organizei tudo isso e enviei como uma edição especial de ano novo do jornal da escola para você.\nO que? Você está curioso sobre como consegui entrar em contato com você? Hehe, isso é um segredo, não vou dizer que usei muitos segredos exclusivos para trocar com uma certa senhora que é claramente difícil de lidar!\nNeste novo ano, vamos nos esforçar juntos, feliz ano novo, %player%!\n\nHanna Peaslee"
  },
  Mail_124793_Name = {
    Text = "Edição Especial de Ano Novo"
  },
  Mail_124793_Sender = {
    Text = "Hanna Peaslee"
  },
  Mail_124794_Desc = {
    Text = "Mensageiro Pálido:\n\nCom a aproximação da Noite de Geada Prateada, permita-me oferecer primeiro minhas mais sinceras bênçãos.\n\nDa última vez em que visitei as crianças no Asilo de Lillian, algumas delas me perguntaram em segredo: 'O Mensageiro do Festival de Inverno realmente existe?'\nFiquei curioso sobre o motivo de pensarem assim; se bem me lembro, cada criança recebeu um presente do 'Mensageiro do Festival de Inverno' no ano passado. No fim das contas, as crianças me disseram: 'Eu vi aquele homem bonito entregando os presentes para a Matrona Diana, ele não se parecia em nada com o Mensageiro do Festival de Inverno!'\nPelo visto, Lorde Dexter foi visto pelas crianças enquanto entregava os presentes, levando a essas pequenas dúvidas.\n\nPor isso, para a Noite de Geada Prateada deste ano, preparei dois trajes bem tradicionais do Mensageiro do Festival de Inverno. Gostaria de convidar você, Mensageiro Pálido, a interpretar o papel de Mensageiro do Festival de Inverno comigo e entregar presentes a essas crianças.\nTenho certeza de que algumas crianças vão espiar à noite, lembrar da nossa imagem em mantos e gorros vermelhos e, depois, dizer a todos com entusiasmo no Dia do Mensageiro do Festival de Inverno: 'Eu vi o Mensageiro do Festival de Inverno!'\n\nTambém preparei um presente especial para você. Espero que goste.\nFeliz Solstício.\n\nSalvador"
  },
  Mail_124794_Name = {
    Text = "Mensageiro do Festival de Inverno"
  },
  Mail_124794_Sender = {Text = "Salvador"},
  Mail_124991_Desc = {
    Text = "Caro Guardião:\n\"Cura Múltipla·Réplicar\" a atividade de replicação foi concluída, agora os \"puzzles de memória\" restantes do Guardião serão recuperados na proporção de cada um trocado por \"Cupom de ouro rosa\" × 40, por favor, lembre-se de verificar."
  },
  Mail_124991_Name = {
    Text = "Recuperação de Quebra-cabeça de Memória"
  },
  Mail_124991_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_125448_Desc = {
    Text = "Caro guardião do segredo: \n A atividade \"Histórias antigas da Cidade do Mar\" foi concluída, agora converteremos os \"Doces de Pêra\" restantes do guardião na proporção de 40 \"Cupons de ouro rosa\" por cada unidade. Por favor, lembre-se de verificar."
  },
  Mail_125448_Name = {
    Text = "Recuperação de Doce de Pêra"
  },
  Mail_125448_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_126321_Desc = {
    Text = "Caro guardião do segredo:\nA atividade \"Tecelão Aprisionado\" foi encerrada. Os Bilhete de assento em veludo restantes foram convertidos na proporção de 40 \"Cupom de ouro rosa\" por cada unidade. Lembre-se de verificar."
  },
  Mail_126321_Name = {
    Text = "Conversão de Bilhete de assento em veludo"
  },
  Mail_126321_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_126934_Desc = {
    Text = "Guardião: \n\n Chegou novamente este dia especial. Ah, não se preocupe, este ano não vou te submeter a sugestões psicológicas, só quero convidar meu paciente mais especial para ir a um lugar e relaxar. \n Lá há uma floresta exuberante, águas cristalinas, cheias do aroma da natureza, que podem fazer você esquecer o cansaço da floresta de aço. Haverá também um tapete macio, uma lareira quente, luzes brilhantes, que ajudarão a aliviar a pressão do ritmo acelerado da cidade. \n Podemos passear, ler, conversar sobre tudo, e o que quer que você queira compartilhar, estarei feliz em ouvir. \n Ah, só de imaginar essa cena, meu coração já fica acelerado... \n Eu sei que, neste momento, você deve estar um pouco ansioso. Afinal, não posso garantir que não vou aproveitar suas doces memórias de dor. Mas você ainda virá, certo? \n Não apenas porque hoje é meu aniversário, mas também porque você precisa de mim, precisa compartilhar seus sentimentos, precisa da minha escuta. \n Bom menino, eu entendo, e estarei esperando por você. Venha, esqueça a rotina agitada e as pesadas responsabilidades, e aproveite este momento de paz. \n\n Clementine"
  },
  Mail_126934_Name = {
    Text = "Momento de Ning"
  },
  Mail_126934_Sender = {Text = "Clementine"},
  Mail_126935_Desc = {
    Text = "Mais um dia tedioso.\nJá tentei muitas coisas—banquetes filisteus tradicionais, jogar jogos infantis com aquelas gangues de Londinium—nada parece digno de celebrar o nascimento do Rei Gigante.\nNos velhos tempos, este dia significava folia e batalha. Eu reunia os guerreiros mais poderosos do acampamento para lutar e celebrar este grande dia com força e sangue.\nPaz. Uma paz entediante e sufocante. Entendo o anseio do seu povo por ela; nem todos têm o coração de um guerreiro. No entanto, não pense que essa falsa paz pode ofuscar a glória de Goliath, o Rei.\nUm dia, reconquistarei tudo o que era meu—minhas terras, minha riqueza, meu poder, a glória eterna dos Filisteus. E quando esse dia chegar, convidarei você, Guardião, para sentar à minha direita como meu convidado de maior honra, assistindo ao Rei Gigante reconquistar seu trono.\nEu estava prestes a encerrar este dia tedioso... até ouvir que aquelas gangues dispersas formaram uma aliança. Elas planejam \"emboscar\" o Rei Gigante no banquete desta noite.\nComparado às guerras dos Filisteus, é um mero jogo de criança. Ainda assim, nestes tempos sombrios de paz, acho tal espetáculo... revigorante.\nVenha testemunhar mais uma vez o poder de Goliath em batalha. Fique ao meu lado, ou fique contra mim. De qualquer forma.\nMas seja rápido. Se você chegar tarde demais, não haverá nada para ver além de seus cadáveres.\n\nGoliath"
  },
  Mail_126935_Name = {
    Text = "Programa de entretenimento"
  },
  Mail_126935_Sender = {Text = "Goliath"},
  Mail_126936_Desc = {
    Text = "Prezado Guardião do segredo,\n\nSaudações.\nPara melhor atender aos docentes e estudantes de Misaq, Erica passou por uma manutenção própria e uma atualização do sistema há alguns dias. Você foi especialmente selecionado como avaliador desta atualização. A avaliação será realizada presencialmente e exigirá que você avalie a funcionalidade do Módulo Emocional nº LY-S-761, recém-instalado no autômato Erica. O teste deve durar 90 minutos; planeje-se para evitar conflitos de horário.\n\nTarefas da avaliação:\n1. Converse com Erica de forma livre e aprofundada por pelo menos 15 minutos sobre o tema \"Aniversário\" para avaliar o alcance e a profundidade de sua compreensão emocional.\n2. Interaja com Erica em um cenário simulado de \"Dar um presente\" para avaliar a precisão, a flexibilidade e o nível de conforto de seu reconhecimento emocional e de suas respostas empáticas.\n3. Durante a segunda metade da sessão, mencione intencionalmente detalhes pessoais que Erica compartilhou antes (por exemplo, sua atitude ou percepção sobre aniversários) para testar se sua memória interativa de longo prazo e suas capacidades associativas estão funcionando normalmente.\n\nAo concluir as tarefas acima, diga: \"Erica, feliz aniversário\" para encerrar a avaliação. O autômato entrará então automaticamente no modo de envio de dados.\nAgradecemos sua participação. Ao final, Erica lhe dará um pequeno presente especial. Continue apoiando a atualização de Erica; sua assistente mais dedicada, Erica, estará sempre ao seu lado.\n\nErica"
  },
  Mail_126936_Name = {
    Text = "Avaliação de Upgrade de Aniversário"
  },
  Mail_126936_Sender = {Text = "Erica"},
  Mail_126937_Desc = {
    Text = "Hah, o que está acontecendo hoje? Por que, não importa onde eu vá, todos estão conscientemente me evitando? Mesmo antes de eu abrir a boca, já estão balançando as mãos, dizendo que estão se sentindo mal aqui, com dor ali, a ponto de eu não conseguir pedir um duelo. \n É raro que no \"aniversário\" eu não precise de razão alguma para brigar com os outros, assim, não seria igual a qualquer outro dia? \n Tsk, eu não deveria tê-los derrotado tão severamente no ano passado. Mas isso não é culpa minha, afinal, desde antes do nascimento deste planeta, eu venho aprimorando minha técnica de espada, é natural que pessoas comuns não consigam suportar. \n No entanto, você é diferente deles, você é o Guardião do Segredo! \n Então você sabe o que quero dizer, certo? Vamos nos encontrar no mesmo lugar do ano passado e ter uma luta justa. Desta vez, ninguém vai interromper nossa batalha. \n\n Lotan"
  },
  Mail_126937_Name = {
    Text = "O único oponente"
  },
  Mail_126937_Sender = {Text = "Lotan"},
  Mail_126938_Desc = {
    Text = "Meu mais querido e amado Mestre,\n\nFicou sabendo? A mansão do prefeito vai sediar um baile absolutamente extravagante esta noite! Todo cavalheiro e dama da cidade está morrendo de vontade de receber um convite.\nÉ claro que, como criada, Karen não está exatamente na lista de convidados. Mas você, o Guardião do segredo de Misaq — meu querido e amado Mestre —, merece todas as coisas belas do mundo, inclusive este baile!\nEntão me adiantei e aceitei o convite em seu nome! Também providenciei uma carruagem e cuidei de todos os detalhes. Tudo o que você precisa fazer é aparecer comigo na propriedade do prefeito~\nVou usar meu melhor vestido e minhas joias mais brilhantes — todos verão o quão capaz (e deslumbrante!) a maior criada do mundo realmente é! Vou te encher de orgulho!\nAh... quando você ler isto, eu já devo estar esperando do lado de fora da sua porta. A carruagem está aqui, os criados que vão entregar seus novos trajes e acessórios estão prontos... mas há apenas um probleminha: o pagamento ainda não foi feito...\nMas meu mestre mais bondoso e doce com certeza não se incomodaria com assuntos tão triviais, certo? O prefeito está nos esperando~\n\nSua criada mais fofa e radiante,\nKaren"
  },
  Mail_126938_Name = {
    Text = "Festa Luxuosa"
  },
  Mail_126938_Sender = {Text = "Karen"},
  Mail_126940_Desc = {
    Text = "Guardião, Guardião! Há alguns dias, Jenkin disse que encontrou um lugar muito parecido com a casa da Aurita, que parece se chamar água... Hum, Aurita esqueceu. \n De qualquer forma, Jenkin disse que lá teria golfinhos, peixinhos, aquários e muitas, muitas águas-vivas, e também disse que todas elas estariam dispostas a se tornar amigas da Aurita! \n Aurita gosta de amigos, Aurita quer muitos, muitos amigos, então Aurita quer convidar seus amigos favoritos, ou seja, o Guardião, para ir junto no aniversário. \n Vamos, arrume suas coisas e venha comigo, Aurita já não consegue esperar. \n\n Aurita, que quer conhecer muitos, muitos novos amigos"
  },
  Mail_126940_Name = {
    Text = "Novo amigo do aquário!"
  },
  Mail_126940_Sender = {Text = "Aurita"},
  Mail_126941_Desc = {
    Text = "Guardião do segredo,\n\nObrigada por caminhar comigo pela praia nas primeiras horas de hoje. As ondas quebrando, o céu estrelado e brilhante — trouxeram-me paz e me lembraram de... coisas de muito, muito tempo atrás.\nNaquela época, a tripulação era proibida de falar comigo, então na maior parte do tempo eu só podia contemplar o mar em constante mudança e as aves marinhas circulando no alto. Quando os marinheiros viam aqueles pássaros voando, inconscientemente faziam pedidos a mim.\nÀs vezes, eles desejavam se transformar em pássaros e voar para casa, de volta para perto de quem amavam; às vezes, rezavam para que a viagem terminasse logo e pudessem trocar a carga por riquezas; às vezes, sonhavam com romances ou em encontrar uma sereia lendária...\nMas, por mais variados que fossem os desejos, por volta da meia-noite todos se tornavam o mesmo: a vontade de ter um sono tranquilo. Nessas ocasiões, eu atendia às suas preces — abrandando o vento, acalmando as ondas.\nPor isso, Guardião do segredo, se achar difícil dormir, por favor não vagueie pela praia sozinho ao amanhecer. Venha me procurar.\nQuero compartilhar seus fardos, ser útil. E agora, conceder-lhe um sono tranquilo é o que posso fazer.\nEste também é... o \"desejo\" que fiz neste dia especial.\n\nCeleste"
  },
  Mail_126941_Name = {
    Text = "Desejo-lhe uma boa noite"
  },
  Mail_126941_Sender = {Text = "Celeste"},
  Mail_126942_Desc = {
    Text = "Ao Guardião do segredo da Universidade de Misag, meu sábio e benevolente senhor,\n\nSaudações!\nHesitei bastante antes de escrever isto, mas a honestidade é uma virtude que todo cavaleiro deve manter. Como seu cavaleiro juramentado, devo-lhe total lealdade, sem nada ocultar — por isso, preciso lhe dizer a verdade.\nNo meu aniversário, meu senhor, peço humildemente que venha ao meu quarto e leia para mim uma história de ninar.\nPor favor, permita-me... reclinar-me perto de você e adormecer em meio a esses contos belos e sonhadores que você conta.\nPara ser sincero, este era um dos meus desejos de infância. Mas o treinamento de cavaleiro não permite ociosidade, e há muito passei da idade para tais coisas, então enterrei esse desejo no fundo do meu ser e nunca falei sobre ele. Mas você... meu senhor, você é diferente. Não desejo esconder nada de você.\nMeu senhor, se achar isto impróprio, por favor me diga francamente. Jamais voltarei a falar de um pedido tão petulante e, em vez disso, redobrarei meus esforços no treinamento.\nAguardo sua resposta.\n\nOgier"
  },
  Mail_126942_Name = {
    Text = "O Pedido do Cavaleiro"
  },
  Mail_126942_Sender = {Text = "Ogier"},
  Mail_126943_Desc = {
    Text = "Pequena bola de carvão: \n\nHoje, Mosk, é seu aniversário! \nO amigo disse, aniversário, escrever uma carta, para a Pequena bola de carvão, a Pequena bola de carvão, virá, brincar! \nMosk, não sabe, escrever cartas. Mas, o amigo sabe! \nO amigo, ensina, Mosk. Mosk, feliz! \nNa verdade, Mosk, esqueceu, o aniversário. \nMas, Mosk, quer brincar com a Pequena bola de carvão! \nEntão, Mosk decidiu, hoje, é o aniversário! \nPequena bola de carvão, conchas, colecionar, douradas, brancas, tem todas~ \nVer a Pequena bola de carvão, feliz~ O amigo, cozinhar, gostoso~ \nPequena bola de carvão, lugar de sempre~ \nDeixou o amigo, fazer um banquete! Vamos comer juntos! \nMosk, te espero~ \n\nMosk"
  },
  Mail_126943_Name = {
    Text = "Aniversário! Venha brincar!"
  },
  Mail_126943_Sender = {Text = "Mosk"},
  Mail_126944_Desc = {
    Text = "Guardião: \n\nHá alguns dias, você mencionou que gostaria de fazer um desejo durante a chuva de meteoros, então eu organizei esta viagem especial. Obrigado por aceitar meu convite, eu estarei à beira-mar, como combinado, esperando sua chegada. \nPor favor, fique tranquilo, esta é uma viagem de curto prazo, e eu já verifiquei completamente as áreas ao redor, garantindo que eu o conduza em segurança até o local onde os meteoros cairão e ajudarei você a obter as pedras meteoríticas. \nAssim, você poderá tocar os meteoros com suas próprias mãos, e a essa curta distância, os meteoros certamente ouvirão seu desejo e o realizarão! Ser a pessoa que o ajudará a fazer seu desejo será uma das coisas mais especiais que já fiz, e me sinto honrado. \nMais uma vez, obrigado, é você quem me permitiu encontrar uma nova \"missão de pilotagem\" neste dia especial. Por favor, não se atrase, estarei esperando sua chegada. \n\nCorposant"
  },
  Mail_126944_Name = {
    Text = "Um desejo ao alcance"
  },
  Mail_126944_Sender = {Text = "Corposant"},
  Mail_129637_Desc = {
    Text = "Saudações.\n\nNão consigo me lembrar de quantas vezes passei pelos canteiros atrás da torre do sino, mas certa vez reparei por acaso no jardim de rosas que havia ali.\n\nDesde então, percorri este caminho muitas vezes — em momentos em que a Black Pool se agitava com inquietude, através de horas de morte e confronto, e pelas mudanças das marés temporais. Ainda assim, as rosas permaneciam lá, frias e silenciosas, como sempre estiveram.\n\nEsta visão despertou uma lembrança que não me pertence: um buquê de rosas que Ramona certa vez desejou lhe dar. Por essa razão, senti uma leve sensação de paz.\n\nEmbora estejamos separadas por dimensões, sempre acreditei que, não importa as dificuldades que você enfrente, você e aquela \"Ramona\" sempre permanecerão calmos e destemidos, encontrando uma forma de quebrar o impasse.\n\nAfinal, não importa como o mundo mude, as rosas sempre florescem a seu próprio tempo.\n\n\"Ramona\""
  },
  Mail_129637_Name = {
    Text = "Jardim de rosas…"
  },
  Mail_129637_Sender = {Text = "\"Ramona\""},
  Mail_129806_Desc = {
    Text = "Guardião: \n\nNa mansão da Cidade do Mar, as luzes já estão acesas. Não sei onde você está neste momento, quem está ao seu lado? \nNo início do ano, o dia mais importante do antigo país, uma festa que celebra a reunião e o novo nascimento. Este dia, eu já experimentei muitas vezes, mas nunca me senti entediada. O inverno rigoroso passou, tudo cresce, as pessoas estão tão ansiosas, esperando poder, assim como esta terra, deixar para trás todas as desgraças do passado e acolher um novo começo. \nEssas feridas antigas e desejos não são coisas que possam ser facilmente abandonadas. Deixar o velho para trás e receber o novo, que belo desejo... Talvez a dor cresça novamente, os desejos nunca desapareçam, mas esta noite, pelo menos esta noite, as pessoas levantarão seus copos em celebração, comemorando um novo mundo, um novo eu. \nAssim, na transição do velho ano para o novo, as pessoas recebem com fogos de artifício. \nEntre todas as coisas interessantes, os fogos de artifício são o meu amor verdadeiro. Todos olham para eles, vendo-os queimar, subir, florescer, como se estivessem olhando para um deus, admirando aquele brilho efêmero e incomparável. \nVocê já percebeu? Ao olhar para os fogos de artifício, o coração de cada pessoa é limpo. Eles esquecem o ódio, esquecem o sofrimento, esquecem toda a sujeira. O coração de todos se transforma em um lago tranquilo, na superfície imaculada do lago, apenas o belo reflexo dos fogos de artifício. \nShhh... não pergunte o que vem depois dos fogos de artifício. O novo nascimento pode ser um desejo extravagante, mas não deixe de valorizar sua floração. \nEntre todas as coisas indesejáveis, os fogos de artifício são a coisa mais pura. Esta noite, eu desejo oferecer a você a minha parte. \nLevante a cabeça, não pisque. Olhe aquelas estrelas brilhantes subindo, e quando os fogos de artifício florescerem, celebre um novo eu, Guardião. \n\n \"Mil Ventoinhas\""
  },
  Mail_129806_Name = {
    Text = "fogos de artifício"
  },
  Mail_129806_Sender = {Text = "Xu"},
  Mail_130223_Desc = {
    Text = "Estimado Guardião:\n A atividade \"renascimento de cabeça para baixo\" foi Concluído. O \"Pó de Escama Pálida\", \"Pó de Escama Vermelha\" e \"Pó de Escama Brilhante\" restantes do Guardião serão convertidos à proporção de \"Cupom de ouro rosa\" × 40 por unidade. Por favor, lembre-se de verificar o recebimento."
  },
  Mail_130223_Name = {
    Text = "Recuperação de Pó de Escama"
  },
  Mail_130223_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_131005_Desc = {
    Text = "Caro guardião do segredo: \n A atividade \"Chamada de Musk\" foi concluída. Agora converteremos os \"Conchas Número 1\", \"Conchas Número 2\" e \"Conchas Número 3\" restantes do guardião na proporção de 40 \"Cupons de Ouro Rosa\" por cada unidade. Por favor, lembre-se de verificar."
  },
  Mail_131005_Name = {
    Text = "Recuperação de caracol"
  },
  Mail_131005_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_131093_Desc = {
    Text = "Caro guardião do segredo:\nA atividade \"Festa Ardente·clon\" foi encerrada. Agora, converteremos os \"Os Tibia original\", \"Amónito de folhas arredondadas\" e \"Ruínas Espirais\" restantes do guardião na proporção de 40 \"Cupom de ouro rosa\" por cada unidade. Por favor, lembre-se de verificar."
  },
  Mail_131093_Name = {
    Text = "Recuperação de moeda da Festa em chamas"
  },
  Mail_131093_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_131767_Desc = {
    Text = "Eu @2! @3 sou @2 o Altíssimo @3 misto @4 e destruição @2! Clame @4...!\n\n Ai ai! Olhe o que você fez!!! Você tocou no tabu do Deus Altíssimo! Agora está feito, o sussurro d'Ele já ressoou em seu mundo, a calamidade negra começará a se espalhar a partir do seu comunicador, consumindo tudo ao seu redor...\nPobre coitado, sua imprudência realmente me deixa em apuros. Mas não precisa desanimar, por um golpe de sorte, você me encontrou — a grande fada da seita, o Eleito do Deus, o Executor do Deus Altíssimo, o herdeiro legítimo da grandiosa seita, o redentor do sofrimento, o amigo próximo do Rei dos Deuses! Eu sou a vontade do Deus da bondade e do amor, não suporto o sofrimento neste mundo, e usarei meu poder supremo para salvar cada pequeno travesso tolo.\nOh, esta fada viu seu olhar de provocação. Não se preocupe, o Deus da bondade ama a humanidade e nunca se importa com a tolice dos mortais. A desconfiança em relação ao Salvador é um caminho que todo fiel deve percorrer. Estas ofertas de boas-vindas são os presentes do Executor de Deus para você.\nAgora, o caminho iluminado já foi apontado: leve sua sinceridade até a catedral @2 na cidade @3, e ofereça sua lealdade ao Deus da bondade, e você obterá o poder tão desejado, libertando-se da maldição deste pesadelo. Claro, também será necessário oferecer sua riqueza. Não me entenda mal, o Deus da bondade nunca se importa com recompensas mundanas, mas seus fiéis também precisam de dinheiro para fazer as coisas. Não seja mesquinho com essas coisas banais, querido fiel, um centavo vale o que vale.\nClame o nome do Deus da bondade e aguarde o momento da Chegada do Milagre!\n\n Grande fada da seita, o Eleito do Deus"
  },
  Mail_131767_Name = {
    Text = "Por favor, não toque em @2"
  },
  Mail_131767_Sender = {Text = "Caraboo"},
  Mail_132339_Desc = {
    Text = "Prezado Guardião:\n\"Revolução do Rei Divino·Recriar\" atividade foi concluída, agora a quantidade restante de \"Pensamentos cansados\", \"Pensamentos melancólicos\", \"Pensamentos alegres\" será convertida na proporção de cada um trocando por \"Cupom de ouro rosa\" × 40, por favor, lembre-se de verificar."
  },
  Mail_132339_Name = {
    Text = "Recuperação de moeda do evento Reviver do Rei Divino"
  },
  Mail_132339_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_132458_Desc = {
    Text = "Caro Guardião:\n        Agradecemos pelo seu apoio e reconhecimento a \"Véspera do Esquecimento\". Para proporcionar uma melhor experiência de jogo aos Guardiões do segredo na Universidade de Misag, convidamos você a preencher o seguinte questionário de experiência. Como agradecimento pela sua colaboração, preparamos \"Núcleo de prata\" × 200 como recompensa; complete o questionário para recebê-lo. O prazo para preenchimento do questionário é até 17 de agosto às 9:00, por favor, preste atenção e preencha a tempo.\n        <SurveyLink:\"Clique aqui para preencher\">\n        Iremos ouvir atentamente as sugestões de cada Guardião, seu feedback certamente tornará a Universidade de Misag cada vez melhor!\n        — Que a Chave de Prata ilumine o seu caminho."
  },
  Mail_132458_Name = {
    Text = "Questionário de Pesquisa de Experiência de Versão V2.5.3"
  },
  Mail_132458_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_132578_Desc = {
    Text = "Caro Guardião:\nNa temporada \"{s1}\" de \"Hectic Skybound Rail\", você conquistou o título \"{s2}\".\nVocê receberá as seguintes recompensas bônus. Não se esqueça de resgatá-las."
  },
  Mail_132578_Name = {
    Text = "Recompensas de Temporada de \"Hectic Skybound Rail\""
  },
  Mail_132578_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_132579_Desc = {
    Text = "Caro Guardião:\nNa temporada \"{s1}\" de \"Fase de Duelo: Pré-formação\", você conquistou o título \"{s2}\".\nVocê receberá as seguintes recompensas bônus. Não se esqueça de resgatá-las."
  },
  Mail_132579_Name = {
    Text = "Recompensas de Temporada de \"Fase de Duelo: Pré-formação\""
  },
  Mail_132579_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_132580_Desc = {
    Text = "Caro Guardião:\nNa temporada \"{s1}\" de \"Mergulho Fantasmal\", você conquistou o título \"{s2}\".\nVocê receberá as seguintes recompensas bônus. Não se esqueça de resgatá-las."
  },
  Mail_132580_Name = {
    Text = "Recompensas de Temporada de \"Mergulho Fantasmal\""
  },
  Mail_132580_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_132581_Desc = {
    Text = "Caro Guardião:\nNa temporada \"{s1}\" de \"Fase de Duelo: Modo de seleção da roda\", você conquistou o título \"{s2}\".\nVocê receberá as seguintes recompensas bônus. Não se esqueça de resgatá-las."
  },
  Mail_132581_Name = {
    Text = "Recompensas de Temporada de \"Fase de Duelo: Modo de seleção da roda\""
  },
  Mail_132581_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_132605_Desc = {
    Text = "Piu Piu Piu, Piu Piu Piu Piu Piu!\n(Guardião, feliz Dia da Mentira!)\nPiu Piu Piu, Piu Piu!\n(Foto de identificação, para recordação!)\n\"Impressão de patas de lontra molhadas e desordenadas\"\n\"Uma grande quantidade de impressões borradas deixadas por falhas na cera de lacre\"\n                                                         — uma impressão de pata de lontra perfeitamente feita"
  },
  Mail_132605_Name = {
    Text = "Um pedaço de papel molhado"
  },
  Mail_132605_Sender = {Text = "Piu!"},
  Mail_133276_Desc = {
    Text = "Caro Guardião:\nO evento \"A Grande Conquista·clon\" terminou. Os itens restantes de \"Delicioso churrasco de Leão\" serão convertidos a uma taxa de 40 \"Cupom de ouro rosa\" por item. Não se esqueça de verificar suas recompensas."
  },
  Mail_133276_Name = {
    Text = "Recuperação de moeda do churrasco Leo delicioso"
  },
  Mail_133276_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_133703_Desc = {
    Text = "Prezado(a) Guardião:\n{s1} A versão foi concluída. O \"Núcleo Etéreo\" restante dos Guardiões do segredo foi automaticamente convertido na proporção de 1 \"Núcleo Etéreo\" por 1 \"Núcleo Imaculado\". Desta vez, foram convertidos \"Núcleo Imaculado\" × {s2}. Por favor, lembre-se de verificar."
  },
  Mail_133703_Name = {
    Text = "Aviso de Conversão do \"Núcleo do Vazio\""
  },
  Mail_133703_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_133704_Desc = {
    Text = "Prezado(a) Guardião:\n{s1} A versão está prestes a terminar. Pedimos que todos os Guardiões do segredo utilizem o \"Núcleo Etéreo\" restante a tempo. Após o término do Currículo deste período, o \"Núcleo Etéreo\" restante dos Guardiões será convertido na proporção de 1 \"Núcleo Etéreo\" por 1 \"Núcleo Imaculado\"."
  },
  Mail_133704_Name = {
    Text = "Aviso de Expiração do \"Núcleo do Vazio\""
  },
  Mail_133704_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_134024_Desc = {
    Text = "Caro Guardião:\nO \"Treinamento diário\" foi removido. As \"Credenciais de agente\" restantes serão convertidas a uma taxa de \"Cupom de ouro rosa\" × 10000 por credencial. Não se esqueça de verificar suas recompensas."
  },
  Mail_134024_Name = {
    Text = "Reciclagem de Credencial de agente"
  },
  Mail_134024_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_134067_Desc = {
    Text = "Guardião,\n\nHá algo especial que gostaria de discutir com você hoje.\nQuero apenas passear pela cidade, olhando casualmente para todo tipo de coisas interessantes, indo aonde eu quiser—passando um dia comum.\n\nEntão fui perguntar ao Escritório de Assuntos Acadêmicos. Disseram que, por razões de segurança, só posso sair do campus se você me acompanhar.\nTambém me disseram para não assustar ninguém, e para não colocar tudo que eu vejo na boca enquanto estiver fora. Que grosseria.\nBem, é assim que é. Então, poderíamos sair para um passeio juntos? Todos nós, todo mundo.\n\n...Por algum motivo, me ocorreu que sementes de dente-de-leão um dia cavalgarão o vento e partirão em uma jornada para onde quer que o destino as leve.\nTalvez seja amanhã, ou talvez não seja por muito, muito tempo.\nPensando nisso, fazer mais coisas juntos com todos enquanto ainda posso não parece tão ruim.\n\nEnfim, estarei esperando em frente ao dormitório. Por favor!\n\nSaya"
  },
  Mail_134067_Name = {Text = "Passeio..."},
  Mail_134067_Sender = {Text = "Saya"},
  Mail_134068_Desc = {
    Text = "Sinto que hoje é um dia especial. Mas os contornos das minhas memórias ainda estão tão embaçados.\nApenas o nome \"Saya\" mal me prende a este lugar.\n\nEste sentimento não é solidão, nem tristeza — nada tão vívido quanto isso. Se eu tivesse que lhe dar um nome... provavelmente seria \"vazio\".\nNada de nada. Infinitamente límpido e transparente. Uma passagem tranquila do tempo.\n\nSe um dia, sementes de dente-de-leão levadas pelo vento caíssem flutuando, puramente brancas e silenciosas, em todos os cantos deste mundo... então talvez eu finalmente pudesse sentir que este mundo é \"especial\".\n\nA névoa cinzenta que preenche Lentini, as nuvens vermelhas e ardentes que queimam ao pôr do sol, o céu para o qual você sempre olhava da praça da escola... tudo isso coberto por dentes-de-leão, transformado em branco puro. Transformado em uma cor que pertence a mim.\n\nPor isso... se você fosse me dar algo, não precisaria ser um presente. Apenas uma \"lembrança\" seria suficiente.\n\nEu, neste mundo puramente branco onde florescem dentes-de-leão, estou simplesmente, silenciosamente, aguardando a chegada daquele momento.\n\nQuando algum dia você olhar para o céu novamente a partir da praça,\npor favor, deixe que aquela penugem branca roçando o canto da sua visão se sobreponha, só um pouco, à figura de quem um dia falou com você."
  },
  Mail_134068_Name = {
    Text = "A promessa do dente-de-leão..."
  },
  Mail_134068_Sender = {Text = "Saya"},
  Mail_139809_Desc = {
    Text = "Caro Guardião:\n        Obrigado pelo seu apoio e reconhecimento de [Véspera do Esquecimento]. Para proporcionar aos Guardiões uma melhor experiência de jogo na Universidade de Misag, convidamos sinceramente você a preencher o seguinte questionário de pesquisa de experiência. Como forma de agradecimento pela sua cooperação, preparamos Núcleo de prata × 200 como recompensa, que pode ser resgatada após a conclusão do questionário. O prazo da pesquisa é 16 de maio às 9:00. Por favor, certifique-se de preenchê-lo a tempo.\n        <SurveyLink:[Clique aqui para preencher]>\n        Consideraremos cuidadosamente as sugestões de cada Guardião, e o seu feedback certamente ajudará a tornar a Universidade de Misag cada vez melhor!\n        —Que a Chave de Prata ilumine o seu caminho."
  },
  Mail_139809_Name = {
    Text = "Questionário de Experiência da Versão V2.5.0"
  },
  Mail_139809_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_139927_Desc = {
    Text = "Prezado Guardião:\nO evento \"Sinfonia Imaterial·clon\" foi Concluído. Seus \"Canto heroico\" restantes foram convertidos a uma taxa de 40 × Cupom de ouro rosa cada. Por favor, colete-os."
  },
  Mail_139927_Name = {
    Text = "Recuperação de Melodia Alta"
  },
  Mail_139927_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_140084_Desc = {
    Text = "Prezado(a) Guardião:\n\"Mil Raios Brilhantes Descem·clon\" Concluído, agora os Selo da Riqueza, Selo de Banquete de Sangue e Selo de Guerra restantes do Guardião serão convertidos na proporção de Cupom de ouro rosa × 40 por unidade. Por favor, lembre-se de verificar."
  },
  Mail_140084_Name = {
    Text = "Recuperação de munição"
  },
  Mail_140084_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_140478_Desc = {
    Text = "Prezado(a) Guardião(ã) dos Segredos:\n O evento \"Fonte do Amor\" já terminou. As recompensas não resgatadas durante o evento estão sendo enviadas a você. Por favor, verifique sua caixa de entrada."
  },
  Mail_140478_Name = {
    Text = "Reemissão de Recompensa da Corrente de Paixão"
  },
  Mail_140478_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_140690_Desc = {
    Text = "Caro Guardião: \nA atividade \"Até a Neve Derreter·clon\" foi encerrada. As moedas de atividade restantes do guardião — \"Brotinho congelado\", \"Brotinho de prata com geada\" e \"Botão de sol\" — serão convertidas na proporção de \"Cupom de ouro rosa * 40\" por cada unidade. Por favor, verifique e confirme o recebimento."
  },
  Mail_140690_Name = {
    Text = "Recuperação de botões"
  },
  Mail_140690_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_140751_Desc = {
    Text = "Prezado(a) Guardião:\n\"Antes que a primavera murche·clon\" Concluído, agora as Poesia Alegre, poesia melancólica e Poema de Arrependimento restantes do Guardião serão convertidas na proporção de Cupom de ouro rosa × 40 por unidade. Por favor, verifique."
  },
  Mail_140751_Name = {
    Text = "Reciclagem de Poesia"
  },
  Mail_140751_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_141372_Desc = {
    Text = "Prezado(a) Guardião:\n\"Ebwynnos Evermore\" Concluído, agora as \"Presa\" Fresca, \"Presa\" Colossal e \"Presa\" Primordial restantes do Guardião serão convertidas na proporção de Cupom de ouro rosa × 40 por unidade. Por favor, lembre-se de verificar."
  },
  Mail_141372_Name = {
    Text = "Recuperação de moeda Ebwynnos Evermore"
  },
  Mail_141372_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_141470_Desc = {
    Text = "Prezado(a) Guardião:\n\"Prisioneiro Espelho·clon\" Concluído, agora os Livro de senso comum, Livro de Matemática e Livro de literatura restantes do Guardião serão convertidos na proporção de Cupom de ouro rosa × 40 por unidade. Por favor, lembre-se de verificar."
  },
  Mail_141470_Name = {
    Text = "Recuperação de moeda do evento Prisioneiro da Imagem"
  },
  Mail_141470_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_141507_Desc = {
    Text = "Guardião: \n\nO dia do seu nascimento, para você, pode ser um dia importante, não é? \nPara mim, o peso de cada dia na teia do destino é igual. São outras histórias que conferem um significado especial a este dia. \nEu nasci neste dia, compreendi a profecia neste dia, recebi o fuso que tece o destino neste dia, e vi aqueles complexos fios do destino, e os pesadelos no final dos fios. \nPara o tecelão do destino, este dia é comum. Para os atores no palco, este dia é digno de celebração. E entre todas as identidades, a que mais me alegra é a de ser atriz. \nGuardião, hoje, as luzes do teatro do destino já se apagaram, apenas um palco brilha intensamente. Você mencionou que queria ver mais sobre os destinos que vivi. E agora, o que será apresentado neste palco é uma parte da minha própria história. \nEu não sei qual parte será apresentada. Eu vou levar as memórias ao palco, e ela escolherá, entre aqueles momentos intensos, uma parte que você mais espera ver, para ser apresentada esta noite. \nEssa história pode me causar dor, pode me envergonhar, mas isso não é importante, não é? Eu acho que, ocasionalmente, deixar o fuso tecer sozinho e ser um espectador puro é algo agradável. \nO único ingresso para esta apresentação já está em suas mãos. Venha com esta carta, Guardião. Esta noite, uma história que ninguém mais conhece, aguarda sua chegada. \n\nArachne"
  },
  Mail_141507_Name = {
    Text = "História Oculta"
  },
  Mail_141507_Sender = {Text = "Arachne"},
  Mail_141833_Desc = {
    Text = "Prezado(a) Guardião do segredo:\n\"Lua Nova e Neve Profunda\" foi Concluído. As \"Maçã Carmesim\", \"Maçãs de Ouro\" e \"Maçã Caramelada\" restantes do Guardião do segredo serão convertidas na proporção de Cupom de ouro rosa × 40 por unidade. Por favor, lembre-se de verificar."
  },
  Mail_141833_Name = {
    Text = "Reciclagem de Maçãs"
  },
  Mail_141833_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_141957_Desc = {
    Text = "Prezado(a) Guardião:\n        Obrigado pelo seu apoio e reconhecimento a \"Véspera do Esquecimento\". Para proporcionar uma melhor experiência de jogo ao Guardião na Universidade de Misag, convidamos você a preencher o seguinte questionário de pesquisa de experiência. Como agradecimento pela sua colaboração, preparamos \"Núcleo de prata\" × 200 como recompensa, que pode ser coletado após a conclusão do questionário. O prazo para preenchimento é 15 de fevereiro às 9:00. Por favor, preencha dentro do prazo.\n        <SurveyLink:[Clique aqui para preencher]>\n        Ouviremos atentamente as sugestões de cada Guardião, e o seu feedback certamente tornará a Universidade de Misag cada vez melhor!\n        — Que a Chave de Prata ilumine o seu caminho."
  },
  Mail_141957_Name = {
    Text = "Questionário de Pesquisa de Experiência da Versão V2.7.2"
  },
  Mail_141957_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_141958_Desc = {
    Text = "Prezado(a) Guardião:\n        Obrigado pelo seu apoio e reconhecimento a \"Véspera do Esquecimento\". Para proporcionar uma melhor experiência de jogo ao Guardião na Universidade de Misag, convidamos você a preencher o seguinte questionário de pesquisa de experiência. Como agradecimento pela sua colaboração, preparamos \"Núcleo de prata\" × 200 como recompensa, que pode ser coletado após a conclusão do questionário. O prazo para preenchimento é 21 de dezembro às 9:00. Por favor, preencha dentro do prazo.\n        <SurveyLink:[Clique aqui para preencher]>\n        Ouviremos atentamente as sugestões de cada Guardião, e o seu feedback certamente tornará a Universidade de Misag cada vez melhor!\n        — Que a Chave de Prata ilumine o seu caminho."
  },
  Mail_141958_Name = {
    Text = "Questionário de Pesquisa de Experiência da Versão V2.7.0"
  },
  Mail_141958_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_141959_Desc = {
    Text = "Prezado(a) Guardião:\n        Obrigado pelo seu apoio e reconhecimento a \"Véspera do Esquecimento\". Para proporcionar uma melhor experiência de jogo ao Guardião na Universidade de Misag, convidamos você a preencher o seguinte questionário de pesquisa de experiência. Como agradecimento pela sua colaboração, preparamos \"Núcleo de prata\" × 200 como recompensa, que pode ser coletado após a conclusão do questionário. O prazo para preenchimento é 18 de janeiro às 9:00. Por favor, preencha dentro do prazo.\n        <SurveyLink:[Clique aqui para preencher]>\n        Ouviremos atentamente as sugestões de cada Guardião, e o seu feedback certamente tornará a Universidade de Misag cada vez melhor!\n        — Que a Chave de Prata ilumine o seu caminho."
  },
  Mail_141959_Name = {
    Text = "Questionário de Pesquisa de Experiência da Versão V2.7.1"
  },
  Mail_141959_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_141960_Desc = {
    Text = "Prezado(a) Guardião:\n        Obrigado pelo seu apoio e reconhecimento a \"Véspera do Esquecimento\". Para proporcionar uma melhor experiência de jogo ao Guardião na Universidade de Misag, convidamos você a preencher o seguinte questionário de pesquisa de experiência. Como agradecimento pela sua colaboração, preparamos \"Núcleo de prata\" × 200 como recompensa, que pode ser coletado após a conclusão do questionário. O prazo para preenchimento é 15 de março às 9:00. Por favor, preencha dentro do prazo.\n        <SurveyLink:[Clique aqui para preencher]>\n        Ouviremos atentamente as sugestões de cada Guardião, e o seu feedback certamente tornará a Universidade de Misag cada vez melhor!\n        — Que a Chave de Prata ilumine o seu caminho."
  },
  Mail_141960_Name = {
    Text = "Questionário de Pesquisa de Experiência da Versão V2.7.3"
  },
  Mail_141960_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_141961_Desc = {
    Text = "Prezado(a) Guardião:\n        Obrigado pelo seu apoio e reconhecimento a \"Véspera do Esquecimento\". Para proporcionar uma melhor experiência de jogo ao Guardião na Universidade de Misag, convidamos você a preencher o seguinte questionário de pesquisa de experiência. Como agradecimento pela sua colaboração, preparamos \"Núcleo de prata\" × 200 como recompensa, que pode ser coletado após a conclusão do questionário. O prazo para preenchimento é 12 de abril às 9:00. Por favor, preencha dentro do prazo.\n        <SurveyLink:[Clique aqui para preencher]>\n        Ouviremos atentamente as sugestões de cada Guardião, e o seu feedback certamente tornará a Universidade de Misag cada vez melhor!\n        — Que a Chave de Prata ilumine o seu caminho."
  },
  Mail_141961_Name = {
    Text = "Questionário de Pesquisa de Experiência da Versão V2.7.4"
  },
  Mail_141961_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_141962_Desc = {
    Text = "Prezado(a) Guardião:\n        Obrigado pelo seu apoio e reconhecimento a \"Véspera do Esquecimento\". Para proporcionar uma melhor experiência de jogo ao Guardião na Universidade de Misag, convidamos você a preencher o seguinte questionário de pesquisa de experiência. Como agradecimento pela sua colaboração, preparamos \"Núcleo de prata\" × 200 como recompensa, que pode ser coletado após a conclusão do questionário. O prazo para preenchimento é 10 de maio às 9:00. Por favor, preencha dentro do prazo.\n        <SurveyLink:[Clique aqui para preencher]>\n        Ouviremos atentamente as sugestões de cada Guardião, e o seu feedback certamente tornará a Universidade de Misag cada vez melhor!\n        — Que a Chave de Prata ilumine o seu caminho."
  },
  Mail_141962_Name = {
    Text = "Questionário de Pesquisa de Experiência da Versão V2.7.5"
  },
  Mail_141962_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_142101_Desc = {
    Text = "Há quanto tempo, %player%:\n\nQuando você receber esta carta, eu já devo estar sobrevoando Yagruo. Todo ano neste mês, minha jornada de caça sempre se estende um pouco mais longe.\nNada é mais adequado como trilha sonora de aniversário do que os gritos e lamentos dos inimigos. Além disso, preparei gaiolas suficientes — Desde Que ainda haja tolos dispostos a venerar esses falsos deuses que não trazem nada além de sofrimento, sem qualquer Redenção, não importa onde estejam no mundo, farei com que percebam seus erros.\nÀs vezes, quando o pesadelo atravessa as nuvens e consigo ver a lua, alguns pensamentos absurdos realmente me passam pela mente por um instante.\nComo, por exemplo, quando esse tempo será forçado a parar de repente e de forma irresistível, assim como a vida desmoronou sem qualquer aviso.\nMas logo me faço rir de mim mesmo — no dia em que entrei nesse caminho, embarquei em uma jornada sem volta. Tenho certeza de que você entende o que quero dizer, pequeno(a). Neste mundo, não há ninguém em situação mais semelhante à sua e à minha.\nAmbos escolhemos algumas escolhas que não eram escolhas. A boa notícia é que ambos aproveitamos muito nossas escolhas.\nNo novo ano, Desde Que você sopre o apito de caça que lhe dei, ainda aparecerei ao seu lado a qualquer momento.\nClaro, salvo imprevistos, deixe-me primeiro aproveitar tranquilamente esta viagem. No mês que vem, trarei lembranças e algumas notícias novas para você.\nDesejo que tudo corra bem, desejo que seja feliz.\n\nSeu querido \"tio\""
  },
  Mail_142101_Name = {Text = "Notícias"},
  Mail_142101_Sender = {
    Text = "Seu querido \"tio\""
  },
  Mail_143935_Desc = {
    Text = "Prezado Guardião do segredo:\nO evento \"Texto temporário\" foi Concluído. Os \"Textos temporários\" restantes do Guardião do segredo serão convertidos à razão de 40 Cupons de ouro rosa por unidade. Lembre-se de conferir."
  },
  Mail_143935_Name = {
    Text = "Recuperação de texto temporário"
  },
  Mail_143935_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_145435_Desc = {
    Text = "Caro Guardião:\nO evento \"O Jogo do Leviatã\" chegou ao fim. Os \"Sacrifício Carmesim\" restantes foram convertidos à taxa de \"Cupom de ouro rosa\" × 40 por item. Lembre-se de verificar suas recompensas."
  },
  Mail_145435_Name = {
    Text = "Conversão de Sacrifício Carmesim"
  },
  Mail_145435_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_145468_Desc = {
    Text = "Caro Guardião:\nO evento \"Se tudo como de costume·clon\" chegou ao fim. As \"Conchas de produtos locais da praia\" restantes foram convertidas à taxa de \"Cupom de ouro rosa\" × 40 por item. Lembre-se de verificar suas recompensas."
  },
  Mail_145468_Name = {
    Text = "Recuperação de moeda do evento Delicioso churrasco Leo"
  },
  Mail_145468_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_147081_Desc = {
    Text = "Calendários são uma invenção tediosa. Nenhum dia difere do outro — hoje inclusive.\nPelo seu Calendário, hoje é o dia em que nasci. Embora \"nascer\" dificilmente seja a palavra certa para mim. Sou um fragmento arrancado do caos, uma lâmina forjada e afiada em incontáveis batalhas. Nenhum ventre me criou; fui moldado por cada oponente que cruzou espadas comigo. E você —\nvocê é o mais vital de todos eles.\nSua espécie preza dias como este. Banquetes, presentes, bons votos — não preciso de nada disso.\nPreciso apenas de uma batalha.\nVocê fez coisas notáveis nestes últimos dias. Mas sei que o que demonstrou está longe do seu limite.\nAo entardecer de hoje, no campo de treinamento. Traga sua arma; estarei esperando. Esqueça vitória ou derrota, vida ou morte. O embate sem reservas de nossas lâminas é o único presente que desejo.\nMostre-me do que um fragmento de @4 é verdadeiramente capaz.\nAcho que você vai me surpreender, meu \"oponente\"."
  },
  Mail_147081_Name = {
    Text = "Minha Única Expectativa"
  },
  Mail_147081_Sender = {
    Text = "Lotan: Cetarcon"
  },
  Mail_147535_Desc = {
    Text = "Caro guardião do segredo:\nA atividade \"Texto Temporário\" foi concluída, agora converteremos os \"Textos Temporários\" restantes do guardião na proporção de 40 \"Cupom de ouro rosa\" por cada unidade. Lembre-se de verificar."
  },
  Mail_147535_Name = {
    Text = "Recuperação de texto temporário"
  },
  Mail_147535_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_147798_Desc = {
    Text = "Prezado(a) Guardião do segredo:\n        Na atualização V2.6.0, corrigimos o problema da Recompensa oculta ausente na Operação de investigação H7-6 do Capítulo Esquecido. Como você já havia Concluído H7-6 antes da correção, enviaremos diretamente a Recompensa oculta que estava faltando. Por favor, verifique."
  },
  Mail_147798_Name = {
    Text = "Reenvio da Recompensa oculta de H7-6"
  },
  Mail_147798_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_147875_Desc = {
    Text = "Prezado(a) Guardião do segredo:\n        Na atualização V2.6.0, corrigimos o problema da Recompensa oculta ausente na Operação de investigação H7-9 do Capítulo Esquecido. Como você já havia Concluído H7-9 antes da correção, enviaremos diretamente a Recompensa oculta que estava faltando. Por favor, verifique."
  },
  Mail_147875_Name = {
    Text = "Reenvio da Recompensa oculta de H7-9"
  },
  Mail_147875_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_148080_Desc = {
    Text = "Prezado(a) Guardião do segredo:\n        Na atualização V2.6.0, aumentamos as recompensas das \"Especificações do Quarto Elegante\". Para os Guardiões do segredo que já haviam resgatado todas as recompensas adicionais antes da atualização, enviaremos as recompensas correspondentes. Por favor, verifique."
  },
  Mail_148080_Name = {
    Text = "Reenvio de Recompensas de Especificações do Quarto Elegante"
  },
  Mail_148080_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_148081_Desc = {
    Text = "Prezado(a) Guardião do segredo:\n        Na atualização V2.6.0, aumentamos as recompensas do \"Nível de Mergulho Profundo\". Para os Guardiões do segredo que já haviam resgatado todas as recompensas adicionais antes da atualização, enviaremos as recompensas correspondentes. Por favor, verifique."
  },
  Mail_148081_Name = {
    Text = "Reenvio de Recompensas de Nível de Mergulho Profundo"
  },
  Mail_148081_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_148082_Desc = {
    Text = "Prezado(a) Guardião do segredo:\n        Na atualização V2.6.0, aumentamos as recompensas do \"Nível de Rodízio\". Para os Guardiões do segredo que já haviam resgatado todas as recompensas adicionais antes da atualização, enviaremos as recompensas correspondentes. Por favor, verifique."
  },
  Mail_148082_Name = {
    Text = "Reenvio de Recompensas de Nível de Rodízio"
  },
  Mail_148082_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_148083_Desc = {
    Text = "Prezado(a) Guardião do segredo:\n        Na atualização V2.6.0, aumentamos as recompensas do \"Nível de Pré-formação\". Para os Guardiões do segredo que já haviam resgatado todas as recompensas adicionais antes da atualização, enviaremos as recompensas correspondentes. Por favor, verifique."
  },
  Mail_148083_Name = {
    Text = "Reenvio de Recompensas de Nível de Pré-formação"
  },
  Mail_148083_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_148476_Desc = {
    Text = "Prezado(a) Guardião do segredo:\n        As recompensas obtidas por compra em \"{s1}\" ainda não foram resgatadas. Estamos enviando as recompensas não resgatadas como anexo deste e-mail. Lembre-se de liberar espaço na mochila antes de resgatar."
  },
  Mail_148476_Name = {
    Text = "Recompensas não coletadas de \"{s1}\""
  },
  Mail_148476_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_148477_Desc = {
    Text = "Prezado(a) Guardião do segredo:\n        As recompensas obtidas em \"{s1}\" ainda não foram resgatadas. Estamos enviando as recompensas não resgatadas como anexo deste e-mail. Lembre-se de liberar espaço na mochila antes de resgatar."
  },
  Mail_148477_Name = {
    Text = "Recompensas não coletadas de \"{s1}\""
  },
  Mail_148477_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_148478_Desc = {
    Text = "Prezado(a) Guardião do segredo:\n        As recompensas obtidas no \"Currículo - Tema avançado\" do período {s1} ainda não foram resgatadas. Estamos enviando as recompensas não resgatadas como anexo deste e-mail. Lembre-se de liberar espaço na mochila antes de resgatar."
  },
  Mail_148478_Name = {
    Text = "Reenvio de Recompensas Não Resgatadas do Tema avançado do Currículo {s1}"
  },
  Mail_148478_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_148514_Desc = {
    Text = "Prezado(a) Guardião do segredo:\n        Na atualização da versão V1.4.3.5, adicionamos a Fase \"Novo rei\" na \"Visão de Sonhos Estranhos: Profanação\". Como alguns Guardiões do segredo não foram informados a tempo sobre essa atualização, acreditaram erroneamente que a \"Visão de Sonhos Estranhos: Profanação\" havia sido totalmente Concluída.\n        Por isso, na atualização da versão V2.6.2, já complementamos o progresso de conclusão da Fase \"Novo rei\" para os Guardiões do segredo que haviam Concluído as Fases posteriores ao \"Novo rei\" antes da atualização, e também enviamos simultaneamente as recompensas de primeira conclusão correspondentes. Por favor, verifique."
  },
  Mail_148514_Name = {
    Text = "Complemento de Progresso de \"Profanação\""
  },
  Mail_148514_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_148515_Desc = {
    Text = "Querido(a) Guardião do segredo:\n\nTa-da~ Surpreendente, não é? Este é o primeiro aniversário desta fada em Misaq, então—\nInacreditável! Nenhum e-mail promocional, nenhum Convite para culto, nem mesmo uma Profecia do fim dos tempos~\nMas não fique desapontado(a), esta fada naturalmente preparou algo mais precioso e melhor para os fiéis mais especiais.\nComo fada madrinha Onisciente e onipotente, é claro que consigo prever aquelas dúvidas e precauções que surgem naturalmente, e embora isso cause à esta fada uma leve tristeza, para difundir as bênçãos da seita, pequenos Sacrifícios são sempre inevitáveis.\nPortanto, pense bem antes de recusar, experimente, afinal não há nada a perder, e se for verdade? Não é mesmo?\nEsta é uma oportunidade que acontece apenas uma vez por ano e que não deve ser perdida de jeito nenhum~\nSem necessidade de qualquer Sacrifício, sem necessidade de qualquer promessa ou troca, basta compartilhar um doce chá da tarde com a fada madrinha, e você poderá descobrir quantos sentimentos sinceros estão enterrados sob o gelo e a neve.\nNão é uma proposta tentadora?\nObservação: Por favor, traga pelo menos 10, 100, 1000 Leonian Florin suficientes para pagar a conta, quanto mais, melhor.\n\nEsperando por você naquele estabelecimento que ambos conhecemos,\nCaraboo"
  },
  Mail_148515_Name = {
    Text = "☆☆☆E-mail de Super Benefícios☆☆☆"
  },
  Mail_148515_Sender = {Text = "Caraboo"},
  Mail_148959_Desc = {
    Text = "Caro Guardião do segredo:\nO evento \"Should Glory Fade\" terminou. As Medalhas Antigas restantes foram convertidas a uma taxa de \"Cupom de ouro rosa\" × 40 cada. Por favor, lembre-se de verificar suas recompensas."
  },
  Mail_148959_Name = {
    Text = "Conversão de Medalha Antiga"
  },
  Mail_148959_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_149949_Desc = {
    Text = "Esta carta circulou dez mil vezes pelos reinos dos vivos e dos mortos. NÃO A APAGUE!\n\nNa décima quinta noite do sétimo mês, o portão dos fantasmas se abre de par em par, o vento frio se levanta e as almas errantes voltam para casa.\nEu sou ███ de Hu City, no antigo Império de Panlong — Yizhi Yè, artesão de Zhizha, dobrador de efígies de papel e oferendas para os mortos, ao seu dispor!\n\nPelo decreto do Festival dos Fantasmas de Zhongyuan, portando o talismã-escrito de invocação de almas, lanço esta maldição sobre você esta noite. Quem quer que pouse os olhos nestas palavras: sua alma será inscrita no registro, seu nome já está marcado no livro.\n\nE se não for repassada a cinquenta almas do mundo dos vivos antes da Hora de Zi, quando a noite vira meia-noite, você certamente irá —\n\n...seus documentos vão corromper um instante antes de serem salvos...\n...seu chá de tapioca estará sempre três pérolas a menos...\n...seu Comunicador de Núcleo de prata ficará com 1% de bateria por toda a eternidade — carregue o quanto quiser, ele jamais encherá...\n\nSeja uma boa criança e faça o que lhe foi dito: a maldição se dissolverá sozinha, o talismã se queimará em cinzas, nenhum espírito vingativo seguirá seus passos, e sua lamparina da vida continuará a arder sem fim.\n\nENCAMINHE AGORA!! IMEDIATAMENTE!!!"
  },
  Mail_149949_Name = {
    Text = "APAGUE ISTO E VOCÊ VAI..."
  },
  Mail_149949_Sender = {Text = "Yizhi Yè"},
  Mail_149985_Desc = {
    Text = "Meu Senhor:\n\nPeço desculpas pela carta inesperada, espero não estar sendo inconveniente. Mas há sentimentos que só consigo compartilhar com o senhor.\nOntem à noite, tive um sonho que há muito não vinha — sonhei que voltava à minha antiga Nosso Lar. Tudo era tão familiar: as mãos gentis e generosas do meu pai, as canções campestres que a criada cantarolava enquanto Limpava, e aquela égua branca de pequeno porte que era minha... Eu pensava que tudo isso havia afundado no lodaçal da memória, mas revê-los no sonho trouxe o mesmo calor de sempre.\nAo acordar, vi pela janela os professores e alunos de Misaq passando e conversando descontraidamente. Uma cena tão serena e bela que, por um momento, pareceu não ser diferente do meu sonho. Além disso, percebi que aquela presença invisível que me acompanha estava estranhamente quieta desde esta manhã. Será que no dia do aniversário realmente acontecem coisas afortunadas?\nSe for assim, talvez eu possa ser um pouco gananciosa hoje......\nSei que as pessoas costumam fazer um pedido no dia do aniversário, como um desejo para o ano inteiro. Há muito deixei de ousar esperar os votos de alguém, mas há uma oportunidade que genuinamente desejo ter.\nAssim como o senhor me confiou sua confiança, não lhe esconderei nada. Por isso, permita-me revelar meu desejo ao senhor:\nSe da próxima vez o senhor tiver uma missão a cumprir, por favor, nomeie-me como sua Guarda e deixe-me acompanhá-lo.\nSeja como for, espero que, no momento em que o senhor mais precisar de ajuda, eu possa sempre ser a primeira a me colocar à sua frente, tornando-me seu Escudo mais sólido.\nEste é o desejo que faço para este ano.\n\nOgier"
  },
  Mail_149985_Name = {
    Text = "Desejo de Aniversário…"
  },
  Mail_149985_Sender = {
    Text = "Origem: Ogier"
  },
  Mail_151333_Desc = {
    Text = "Prezado Guardião do segredo:\nO evento \"Sem doces, sem travessuras!: Atividade Despertar Reedição\" terminou. Os itens restantes da loteria, \"Doce de Abóbora Estranha\", serão convertidos à taxa de \"Líquido de Origem de Núcleo de Prata concedido × 60\" por item. Confira suas recompensas, Guardião do segredo."
  },
  Mail_151333_Name = {
    Text = "Recuperação de Doce de Abóbora Estranha"
  },
  Mail_151333_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_151486_Desc = {
    Text = "Caro guardião do segredo:\nA atividade \"Cerimônia do Abismo·clon\" foi concluída, agora converteremos as \"Lágrimas do Sacerdote\", \"Sangue do adorador\" e \"Medula do Sacrificador\" restantes do guardião na proporção de 40 \"Cupom de ouro rosa\" por cada unidade. Lembre-se de verificar."
  },
  Mail_151486_Name = {
    Text = "Recuperação da moeda de evento do Sacrifício do Abismo"
  },
  Mail_151486_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_151908_Desc = {
    Text = "Prezado Guardião do segredo:\n O evento \"E Não Sobrou Nenhum\" foi concluído. As Fichas restantes do Guardião do segredo, a Ficha do Sapo Terrível, a Ficha do Sapo Pálido e a Ficha da Bela Sapa, serão convertidas na proporção de 40 Cupom de ouro rosa por ficha. Por favor, verifique o recebimento."
  },
  Mail_151908_Name = {
    Text = "Recuperação de fichas de sapo"
  },
  Mail_151908_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_152217_Desc = {
    Text = "Meu querido Pequeno Jasmim,\nA lua cheia voltou a surgir. Em minha terra natal, nenhuma outra lua do ano se compara a esta.\nO povo do Reino de Panlong acredita que a lua atinge sua plenitude máxima nesta noite. Por mais longe que tenham vagado, eles fazem a longa jornada de volta para casa, para junto de suas famílias.\nJá foi uma terra verdadeiramente maravilhosa. Eles ouviam o vento, a chuva, cada presságio dos céus. Acreditavam que todas as coisas tinham espíritos. Em seus contos, uma peônia em flor, uma pintura antiga que se tornou imortal, uma serpente que viveu por dezenas de milhares de anos cruzariam os vastos abismos entre o céu e a terra para vir e sussurrar palavras de amor a eles.\nO povo de Panlong nunca aceitaria que seu amor estivesse em lugar nenhum. Procurariam nos céus acima e no submundo abaixo; buscariam a imortalidade ou o renascimento; se transformariam em borboletas, ou em pares de patos-mandarins, ou em árvores crescendo lentamente no abraço uma da outra — fariam de tudo para ficarem juntos para sempre.\nEu nunca consegui compreender muito bem tamanho anseio no passado — <Italic:Tão brilhante a lua... mas, mesmo em seu ápice, ela há de minguar.>\nO mais belo da lua é que, em sua plenitude, ela já está à beira de minguar. Sem a despedida, não haveria alegria no reencontro. É a longa dor da separação que torna esses breves momentos juntos tão doces.\nAmores novos ou antigos — no fim, as pessoas são todas tão cansativamente iguais.\nSem sofrimento, o que tornaria o amor precioso?\nE, no entanto, o que desejo agora é... <Italic:Tão brilhante a lua... exatamente como brilhava nesta mesma época no ano passado.>\nAmantes, familiares, amigos mais queridos — no Reino de Panlong, insistimos em nunca nos separar daqueles que amamos, vida após vida, por toda a eternidade. É simplesmente como nós somos.\nE assim peguei minha caneta para lhe escrever esta bênção. Quanto ao que, exatamente, estou desejando...\nHehe...\nPequeno Jasmim, você sempre foi a pessoa mais inteligente de todas. Com certeza consegue ler nas entrelinhas?\nMas não se preocupe. Não há necessidade de incomodar a miríade de deuses e budas do Oriente, ou qualquer que seja o salvador que vocês têm no Ocidente. Eu mesma cuidarei para que meu Pequeno Jasmim e eu nunca nos separemos, nesta vida e em todas as vidas que virão.\nP.S.\nOs doces nestas terras estrangeiras sempre têm um sabor meio estranho. Hoje à noite, na Sem Sonhos, trarei ao meu Pequeno Jasmim algumas guloseimas... mais interessantes.\n\"Mil Ventoinhas\""
  },
  Mail_152217_Name = {
    Text = "Nesta data festiva"
  },
  Mail_152217_Sender = {
    Text = "\"Mil Ventoinhas\""
  },
  Mail_152221_Desc = {
    Text = "Doces doces doces doces doces!\nBlub~ Hoje é Dia de Todos os Santos! Doces! Dê para Aurita!\nDoces ou travessuras~ Blub blub~\nRápido, rápido, dê tudo o que for doce para Aurita~\nSenão a Aurita vai ficar soltando bolhas do seu lado o tempo todo: Blub blub blub blub—\nPor favor, por favor, por favorzinhoooo~"
  },
  Mail_152221_Name = {
    Text = "Sem doces, ou... ou..."
  },
  Mail_152221_Sender = {Text = "Aurita"},
  Mail_152222_Desc = {
    Text = "Hoje é a Festa de Inverno.\nSei que, neste dia, vocês, mortais, costumam se reunir com seus familiares ao redor do fogo, compartilhando sopa quente e sobremesas.\nQue cena tão cheia de calor! Quase me sinto comovida...\nInfelizmente, como todos os meus maridos anteriores faleceram tragicamente, esse tipo de calor é um tanto difícil para mim.\nPortanto, faço-lhe um solene Convite para vir ao meu castelo e passar a Festa de Inverno comigo.\nQuanto a pensar se aceitar meu convite seria desfeita com outros amigos — não se assuste! Já mandei \"convidar\" Ramona, William e os demais, que no momento estão devidamente acomodados no salão de banquetes.\nSe eles próprios queriam vir ou não... ora, uma ninharia, não vale a pena se aprofundar.\nO bom vinho já foi aquecido e os pratos estão prontos; faltam quarenta e cinco minutos para o banquete começar.\nQuarenta e quatro minutos.\nAtrasar-se seria uma terrível falta de educação."
  },
  Mail_152222_Name = {
    Text = "Um misterioso Convite…"
  },
  Mail_152222_Sender = {Text = "Wanda"},
  Mail_152323_Desc = {
    Text = "Calendários são uma invenção tediosa. Nenhum dia é diferente de outro — hoje incluso.\nPelo seu calendário, hoje é o dia em que nasci. Embora \"nascer\" dificilmente seja a palavra certa para mim. Sou um estilhaço arrancado do caos, uma lâmina forjada e afiada através de incontáveis batalhas. Nenhum ventre me gerou; fui moldado por cada oponente que já cruzou espadas comigo. E você —\nvocê é o mais vital de todos eles.\nA sua espécie preza por dias como este. Banquetes, presentes, votos de felicidades — não preciso de nada disso.\nPreciso apenas de uma batalha.\nVocê fez coisas notáveis nestes últimos dias. Mas sei que o que você mostrou está longe do seu limite.\nHoje ao entardecer, no campo de treinamento. Traga sua arma; estarei esperando. Esqueça vitória ou derrota, viver ou morrer. O choque irrestrito das nossas lâminas é o único presente que desejo.\nMostre-me do que um fragmento de @4 é verdadeiramente capaz.\nAcho que você vai me surpreender, meu \"oponente\"."
  },
  Mail_152323_Name = {
    Text = "Minha Única Expectativa"
  },
  Mail_152323_Sender = {Text = "Vivian"},
  Mail_152324_Desc = {
    Text = "Guardião do segredo:\n\nHá muito, muito tempo, neste mesmo dia a cada ano, todo o principado realizava celebrações para comemorar o festival da princesa. Quando eu ainda era uma criança, sentava-me no topo de um carro alegórico muito alto, ouvindo os aplausos dos súditos. Suas palavras transbordavam de um fervoroso afeto e de elogios exagerados por mim, muitos dos quais não correspondiam à criança pequena que eu realmente era.\nNaquela época, eu até me sentia um pouco cansada; cansada de lidar com aquelas bajulações e de atender às expectativas de todo o principado em relação à princesa.\nPensando nisso agora, quão arrogante eu era, a ponto de acreditar que esse afeto desprovido de motivo era algo natural e que não poderia me ser tirado.\nAté que os rumores da maldição da princesa bruxa se espalharam por todo o principado: o afeto se transformou em medo, os elogios viraram maldições, e então a guerra e a morte reduziram o principado a cinzas.\nSó então compreendi que aquilo não era algo que eu merecia por natureza, mas sim fruto da bondade que ainda não havia se esgotado nas pessoas.\nPor isso, a cerimônia de aniversário que todos em Misaq prepararam para mim, recriando aquele momento em minhas memórias, também é uma manifestação dessa bondade.\nSe for possível, espero que você também possa se juntar a este desfile de bondade. Pois um momento como este, imerso em uma breve Alegria, não voltará se for perdido.\n\nVivian"
  },
  Mail_152324_Name = {Text = "Desfile…"},
  Mail_152324_Sender = {Text = "Vivian"},
  Mail_153045_Desc = {
    Text = "Caro Guardião do segredo:\nO evento \"O Lado Sombrio da Tela·clon\" terminou. Os itens restantes \"Tingimento da Realidade\", \"Tinta do Sonho Fantasmal\" e \"Infecção de Loucura\" serão convertidos a uma taxa de \"Cupom de ouro rosa* 40\" por item. Por favor, lembre-se de verificar suas recompensas."
  },
  Mail_153045_Name = {
    Text = "Recuperação de corantes"
  },
  Mail_153045_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_153913_Desc = {
    Text = "Prezado Guardião do segredo:\nO evento \"Texto temporário\" foi Concluído. Os \"Textos temporários\" restantes do Guardião do segredo serão convertidos à razão de 40 Cupons de ouro rosa por unidade. Lembre-se de conferir."
  },
  Mail_153913_Name = {
    Text = "Recuperação de texto temporário"
  },
  Mail_153913_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_18019_Desc = {
    Text = "Caro Guardião do segredo,\nO sistema detectou uma ação de reembolso na conta atual. A equipe de produção deduziu a moeda virtual correspondente ao seu pedido de reembolso em {s1}. Se o saldo apresentar um valor negativo após a dedução, ele deverá ser restaurado para um valor positivo antes do uso normal.\nEm caso de dúvidas, entre em contato com o atendimento ao cliente."
  },
  Mail_18019_Name = {
    Text = "Notificação de processamento de reembolso"
  },
  Mail_18019_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_18020_Desc = {
    Text = "Olá, Guardião dos Segredos, a recompensa obtida em {s1} foi enviada como anexo de e-mail, pois sua mochila está cheia. Lembre-se de esvaziar a mochila e coletar a recompensa"
  },
  Mail_18020_Name = {
    Text = "Recompensas não coletadas"
  },
  Mail_18020_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_18021_Desc = {
    Text = "Prezado Guardião,\nO evento atual do Registro de temas terminará em {s1} [GMT+8]. As recompensas relacionadas a este Registro de temas não estarão mais disponíveis após o término do evento. Certifique-se de reivindicar suas recompensas antes que o evento termine."
  },
  Mail_18021_Name = {
    Text = "Lembrete para receber a recompensa de treinamento"
  },
  Mail_18021_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_18029_Desc = {
    Text = "Olá, Guardião, esta é a recompensa de ranking que você recebeu pelo seu desempenho em Mergulho Fantasmal"
  },
  Mail_18029_Name = {
    Text = "Recompensa de classificação de mergulho fantasmal"
  },
  Mail_18029_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_18031_Desc = {
    Text = "Caro Guardião: \n\n O caminho é longo e repleto de espinhos, e em tempos tão difíceis, precisamos mais do que nunca nos unir e avançar juntos. \n Anexo a esta carta está a suplementação de Lingfétide aprovada para hoje, por favor, aceite. \n Que a Chave de Prata ilumine o seu caminho. \n Nota: Esta suplementação aprovada foi totalmente distribuída, agradecemos seu esforço e dedicação. \n\n Departamento de Logística do Conselho Escolar de Misaq"
  },
  Mail_18031_Name = {
    Text = "Distribuição de suprimento na bainha"
  },
  Mail_18031_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_18034_Desc = {
    Text = "Olá, Guardião, você não coletou as recompensas acumuladas em Mergulho Fantasmal, agora estamos enviando suas recompensas como anexo de e-mail"
  },
  Mail_18034_Name = {
    Text = "Recompensas acumuladas de mergulho fantasmal não recebidas"
  },
  Mail_18034_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_18035_Desc = {
    Text = "Caro Guardião do Segredo:\n\nO caminho à frente é longo e cheio de espinhos. Em momentos tão difíceis, precisamos ainda mais de nossa colaboração mútua para avançarmos juntos.\nJunto a esta carta, envio o suprimento de Lingfétide aprovado para hoje, por favor, aceite-o.\nQue a Chave de Prata ilumine o seu caminho.\nAlém disso: seu suprimento aprovado restante é de {s1} dias, por favor, organize seu tempo de investigação de forma adequada.\n\nDepartamento de Logística do Conselho Escolar Misaq"
  },
  Mail_18035_Name = {
    Text = "Distribuição de suprimento na bainha"
  },
  Mail_18035_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_20231_Desc = {
    Text = "Querido guardião, a nova temporada da fase de traphase começou, seu rank foi redefinido de {s1} para {s2}. As recompensas do rank da nova temporada foram redefinidas, e você pode obter mais honra e recompensas ao subir de rank! {s3}\n{s4}"
  },
  Mail_20231_Name = {
    Text = "E-mail da temporada do jogo de fases"
  },
  Mail_20231_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_21453_Desc = {
    Text = "Querido Guardião do Segredo: \n\n Desculpe interromper, não sei como você tem estado ultimamente? \n Peço desculpas por incomodá-lo em meio à sua agitação, Jenkin e os outros prepararam uma pequena festa de aniversário para mim, pensei muito sobre isso e decidi eu mesma enviar este convite a você. \n A maioria das crianças órfãs acolhidas na oficina não consegue lembrar a data do seu nascimento, a senhorita Sara determinou o dia em que chegamos ao orfanato como nosso aniversário. Apenas eu sou diferente, a senhorita Sara disse que fui abandonada na porta da Casa de Pobres em uma noite de inverno extremamente fria, ela queria que minha vida não fosse mais fria e pálida, então escolheu um dia quente como meu aniversário. Portanto, este é um dia meu, um dia em que sou cuidada e amada. É um dia importante para mim, espero que o Guardião do Segredo também possa passar esse dia comigo, esse é um pequeno desejo meu. Claro, se não puder atender, não tem problema, pois o Guardião do Segredo tem muitas coisas a lidar, Aigis entende. \n Se este convite lhe causar qualquer incômodo, por favor, me avise e aceite minhas sinceras desculpas. Mas se, por acaso, você realmente conseguir encontrar um tempo, será muito, muito bem-vindo para participar das travessuras deles, pode ser que, quem sabe, seja muito divertido, afinal, foi Jenkin quem preparou. \n\n Aigis"
  },
  Mail_21453_Name = {
    Text = "Desculpe interromper"
  },
  Mail_21453_Sender = {Text = "Aigis"},
  Mail_21454_Desc = {
    Text = "Ei:\nEu nunca entendi, o que há para comemorar no dia do nascimento? Por que todo mundo faz tanto alvoroço?\nNo dia de ontem, um aluno veio perguntar a data do meu aniversário. Foi hilário, quando eu nasci, não havia conceito de tempo neste planeta, quanto mais de aniversário. Mas ela insistiu tanto que não sabia mais o que fazer, então eu disse a ela que \"era o momento do equilíbrio entre dia e noite\", e não sei como ela interpretou isso no final.\nEscrevo esta carta para lembrá-lo, após meia-noite desta noite, lembre-se de recolher as flores na porta do meu quarto, estão me deixando maluca!  \n\nLotan"
  },
  Mail_21454_Name = {Text = "As flores"},
  Mail_21454_Sender = {Text = "Lotan"},
  Mail_21455_Desc = {
    Text = "Erica trouxe uma grande sacola de café hoje, dizendo que era meu presente de aniversário, e comentou que dentro estava meu racionamento do ano inteiro. <Del: mas você está disposto? Se não>\n Se isso foi uma brincadeira de Dol ou de alguém, embora eu realmente relutasse, ainda poderia devolver... Afinal, é café! Se eu beber duas xícaras a menos, ficarei extremamente cansada, um ano sem beber? Você não vai acabar dormindo como Tulu. Não é que ele seja ruim, é só que coisas escuras aparecem à noite... De qualquer forma, se você precisar, pode levar o café de volta a qualquer momento, claro, se você deixá-lo aqui, <Del: eu também, então> eu acho que ficaria muito feliz. Assim, finalmente poderia realizar aquele experimento que tanto quero: extrair a cafeína e concentrá-la em um remédio que pode ser absorvido pela pele, colando-o em mim para me manter acordada, sempre acordada...  \n\n\nCom grande expectativa para realizar esse experimento, Wenkor"
  },
  Mail_21455_Name = {Text = "Café"},
  Mail_21455_Sender = {Text = "Winkle"},
  Mail_21456_Desc = {
    Text = "Aniversário?\nSe eu tiver que dizer, meu aniversário não é um dia bom. Centenas e milhares de vidas inocentes morrem nesse dia apenas para que eu \"nasça\" e depois mate mais pessoas.\nPortanto, não há nada a ser celebrado nesse dia. Mas eu entendo que vocês, humanos, são criaturas muito preocupadas com o \"sentido das cerimônias\", e eu tenho um pouco de dinheiro em mãos - não se preocupe, é o meu suado dinheiro ganho no clube de trutas, não é uma receita ilegal.\nAceite esse dinheiro e compre um presente para si mesmo, considere como uma celebração do meu aniversário.\n\nuvhash"
  },
  Mail_21456_Name = {
    Text = "Aniversário"
  },
  Mail_21456_Sender = {Text = "Uvhash"},
  Mail_21457_Desc = {
    Text = "Guardião:\n\nHá algum costume para celebrar aniversários no domínio de Mythag?\nMeu país natal na memória... realizava grandes cerimônias todo ano para comemorar o aniversário do rei.\nCom o passar do tempo, o \"aniversário\" ganhou um significado especial para todos.\nNo longínquo passado, todo aniversário, colegas e amigos viriam de longe até mim.\nA sensação de estar cercado por pessoas queridas... o calor de ser abraçado pelo sol... talvez seja a razão pela qual não consigo abandonar o passado.\nAh... divaguei, incomodei seu trabalho?\nPreparei alguns petiscos que costumava oferecer, e gostaria de compartilhá-los com você.\nSe você quiser, venha me encontrar após o jantar.\n\nFaróis"
  },
  Mail_21457_Name = {
    Text = "Luz imortal"
  },
  Mail_21457_Sender = {Text = "Faros"},
  Mail_21458_Desc = {
    Text = "Hoje é, de fato, um dia memorável: neste dia, o grande Senhor Golias, Rei dos Gigantes, chegou ao mundo; neste dia, o mar tremeu, e as estrelas perderam seu brilho.\nOuvi dizer que o campus não permite ostentação, então vamos realizar meu jantar de aniversário com um décimo do padrão habitual—dez leitões assados, cem espetos de polvo grelhado, e uma banda que toque baladas de Golias, ah, e que me tragam pelo menos uma dúzia de dançarinas...\nO que, tudo isso não é permitido?\nEntão serão só as dançarinas... Não preciso de uma dúzia, quatro ou cinco já é suficiente.\nO que, isso também não é permitido?!\nEsse padrão tão medíocre não combina com minha posição. Agora eu anuncio, o planejamento do jantar está cancelado!\n\nGolias"
  },
  Mail_21458_Name = {
    Text = "Plano do banquete"
  },
  Mail_21458_Sender = {Text = "Goliath"},
  Mail_21459_Desc = {
    Text = "Guardião——\n\nHoje, enquanto fazia treinamento de memória com a senhora Sylvia, ela perguntou sobre meu aniversário. Você também sabe, eu consigo esquecer a chave inglesa que acabei de largar em um instante, como posso lembrar de um aniversário! E o mais grave é que isso é algo que só eu sei, eu! Este aniversário não conta. \n\nMas o padre Salvador disse que a data exata não importa, o que importa é que eu celebre algo a cada dia, então decidi que hoje é meu aniversário! Já combinei com alguém (esqueci quem, não sou eu, certo, Guardião?) para fazer uma festa na porta da cantina, você tem que vir! \n\n\n\nEu definitivamente, definitivamente vou lembrar dessa data de aniversário, Nautila.\n\n\n\nUm bilhete que veio junto com a carta: \n\nAquela criança terminou de escrever a carta e saiu correndo, esquecendo a carta e alguns presentes que disse serem para você na mesa. \nEu anexei tudo no envelope, ansioso para te ver na festa esta noite. Fique tranquilo, vou lembrá-la de comparecer esta noite. \n\n——Sylvia"
  },
  Mail_21459_Name = {
    Text = "Meu aniversário decidido!"
  },
  Mail_21459_Sender = {Text = "Nautila"},
  Mail_21460_Desc = {
    Text = "Pequenino, \n\nNão há estrelas nem luas no Mar de Princípios, nem existem estações. Portanto, meu aniversário deveria ser registrado como [Unknown].\nNo entanto, hoje é de fato um dia importante, afinal, esta aparência é herdada de uma humana que tinha um [Desejo]. Ela adorava reuniões animadas, então abriu esta pequena loja, mas por causa de suas investigações, seu aniversário era frequentemente compartilhado apenas comigo. Para realizar seu último desejo, a Woe Boutique realizará um jantar à luz de velas hoje, convidando sinceramente todos os clientes fiéis a comparecer.\nÉ claro, a Woe Boutique também oferecerá um pequeno desconto para todos os visitantes, então não perca, Pequenino.\n\nDaffodil"
  },
  Mail_21460_Name = {
    Text = "Desejo humano"
  },
  Mail_21460_Sender = {Text = "Daffodil"},
  Mail_21461_Desc = {
    Text = "Quando me tiraram da minha família, minha mãe adotiva... a esposa do Governador quebrou em pedaços o caco de cerâmica com as informações do meu nascimento, despedaçando meu passado como Tiriano. Naturalmente, meu verdadeiro aniversário já não vale a pena mencionar.\nDepois que nos separamos em Rai, refleti... Se eu considerar a noite em que escapei do cativeiro e dei início à minha vingança como meu \"aniversário\", o que você acha?\nEmbora já não haja necessidade de comemorar um ano a mais de vida, não parece uma má ideia como lembrança da passagem do tempo."
  },
  Mail_21461_Name = {
    Text = "Data de nascimento"
  },
  Mail_21461_Sender = {Text = "Helot"},
  Mail_21462_Desc = {
    Text = "Teste, teste.\nCaro Guardião do Segredo, olá. Se você recebeu esta carta, significa que sua opinião é crucial para Erica e você foi selecionado para participar da avaliação e manutenção anual do módulo de linguagem do autômato Erica. Esta avaliação é em formato de perguntas curtas e não tomará muito do seu tempo, então não se preocupe.\nPergunta curta:\nVocê entendeu o conteúdo desta carta?\n\nPor favor, responda diretamente abaixo da pergunta e coloque a carta de volta no envelope.\nObrigado por participar.\n\nErica"
  },
  Mail_21462_Name = {
    Text = "Teste, teste"
  },
  Mail_21462_Sender = {Text = "Erica"},
  Mail_21463_Desc = {
    Text = "Guardião:\n\nVocê é uma das raras pessoas sóbrias nesta escola; seu olhar pode penetrar neste corpo imperfeito e ver o verdadeiro eu.\nUma pessoa como você deve ser capaz de explicar para aquelas crianças: eu não sou uma sereia, e esse corpo acabará, atravessando mares e montanhas, em busca da forma ideal.\n... Deixe pra lá, não quero te constranger. Mas, pelo menos hoje, não deixe que eles brinquem com minha cauda.\nHoje é um dia especial. Se você tiver tempo, gostaria de lhe contar algo pessoalmente.\n\nCaecus"
  },
  Mail_21463_Name = {
    Text = "Corpo Perfeito"
  },
  Mail_21463_Sender = {Text = "Caecus"},
  Mail_21464_Desc = {
    Text = "Guardião do Segredo:\n\nMeu aniversário no sentido mundano é o dia em que meu pai me adotou.\nEle sempre deu muita importância a esse dia, organizando grandes bailes todos os anos - dançar com espartilho é mais cansativo do que brandir uma espada três mil vezes.\nMas era a maneira dele de mostrar seu amor como pai, e eu não queria desapontar esse amor tão difícil de conquistar.\nMas este ano, ele finalmente concordou em me deixar planejar meu próprio aniversário. Talvez, aos olhos dele, eu não seja mais uma criança que precisa ser vigiada de perto.\nA propósito, você pode me acompanhar até o topo da torre do relógio? Conversar e sentir a brisa.\nOuvi dizer que esta noite haverá uma lua cheia.\n\nRamona"
  },
  Mail_21464_Name = {Text = "Lua cheia"},
  Mail_21464_Sender = {Text = "Ramona"},
  Mail_21465_Desc = {
    Text = "Querido, meu mais querido mestre:\nSim, hoje é o aniversário da Karen @1 anos (a idade da senhorita deve ser mantida em segredo)! \nPara isso, Karen preparou uma festa grandiosa incomparável e convidou todos os amiguinhos que podia~! Embora no final apenas Aurita, Ogier e Lily tenham confirmado sua presença...\nMas tudo bem, onde há pessoas, há festas, e onde há festas, há Karen! Para isso, Karen preparou um guisado de sapo \"modificado\", lesmas de turfa com alho e sopa de morcego ao curry; o mestre definitivamente deve experimentar~\n\nSó uma pergunta, o mestre certamente preparou um presente para Karen, certo? Lembre-se de que deve ser brilhante!\n\nSua eterna serva humilde,  \nKaren"
  },
  Mail_21465_Name = {Text = "Presente"},
  Mail_21465_Sender = {Text = "Karen"},
  Mail_21466_Desc = {
    Text = "Querido <Del:Guardião> West-Whelp:\nEsta é uma <Del:Conviteson Conviten Convite> enfim, é para você vir comer um bolo grátis e aproveitar para comemorar meu aniversário! Na verdade, também é para agradecer por ter me ajudado a encontrar minha irmã e me trazido para cá, dando a mim e ao Marrom um lugar seguro para ficarmos.\n(O Aigis me obrigou a escrever essas coisas, que são tão melosas. Entre nós, não precisamos disso, certo, Guardião?)\nEnfim, hoje à noite, no pátio atrás do seu dormitório, eu, o Marrom e o Aigis preparamos algumas coisas boas, esperando por você! Claro que, na verdade, foi principalmente o Aigis que fez tudo, ela cozinha muito bem, as senhoras da cozinha elogiam muito o seu talento. Se você não vier, com certeza vai se arrepender.\n\nSeus velhos companheiros Jenkin e Marrom"
  },
  Mail_21466_Name = {
    Text = "Querido do Oeste"
  },
  Mail_21466_Sender = {Text = "Jenkin"},
  Mail_21467_Desc = {
    Text = "Guardião do Segredo:\n\nDesde que os humanos viviam no reino dos deuses, já usávamos a dança para expressar nossos sentimentos — giros de alegria, passos de tristeza... Dizem que a história da dança é tão antiga quanto a história da humanidade, ela testemunhou nosso esplendor e também nosso declínio.\n\nEu já disse que nunca mais dançaria, mas... afinal, nasci para dançar. Então, só por hoje, você aceita dançar comigo? Ficar imerso nela, sentindo o ritmo mais profundo do corpo.\n\nVou esperar por você no estúdio de dança.\n\n\n\nLiz"
  },
  Mail_21467_Name = {
    Text = "Convite para dançar"
  },
  Mail_21467_Sender = {Text = "Liz"},
  Mail_21468_Desc = {
    Text = "Caro Guardião: \n\nAntes de me tornar um Despertador, eu sempre celebrava meu aniversário com meus camaradas de batalhão, trazendo bebida de fora do acampamento e nos escondendo nas tendas onde guardávamos os suprimentos, comemorando com o pão escuro da ração, e antes que os oficiais descobrissem, jogávamos as garrafas para fora, na grama. \n\nMas Mythag não é um exército; aqui podemos nos entregar à indulgência. Gostaria de saber se você aceitaria compartilhar comigo uma garrafa de boa bebida e celebrar junto comigo meu aniversário? \nSe você aceitar, suba até o terraço do dormitório quando a lua passar acima da torre do relógio esta noite. Você já reparou? Lá tem a melhor vista de toda Mythag. \n\n\n\nElva"
  },
  Mail_21468_Name = {
    Text = "Compartilhar vinho"
  },
  Mail_21468_Sender = {Text = "Alva"},
  Mail_21469_Desc = {
    Text = "Praia, praia, praia, praia! \nHã? A carta deve ter destinatário no início - que chato! O guardião nem escreve destinatário no bilhete colado na geladeira! \nHoje é o... eh... quantos anos mesmo da Aurita? De qualquer forma, é o aniversário da Aurita! \nEstas são as riquezas da Aurita! Tudo é seu! Leve Aurita para brincar na praia, por favor, por favor, por favor! \nConsidere isso um presente de aniversário para Aurita, tudo bem?~ \n\nAurita"
  },
  Mail_21469_Name = {Text = "Praia!"},
  Mail_21469_Sender = {Text = "Aurita"},
  Mail_21470_Desc = {
    Text = "Senhorita:\n\nNo passado, junto com minha irmã nas estrelas áridas, sempre nos abraçávamos, consumindo a energia da mesma planta, como uma lembrança do nosso nascimento.\nAquelas épocas eram amargas, mas agora, olhando para trás, sinto alegria e calor.\nHoje é mais um dia para relembrar nosso nascimento, se possível, eu poderia trocar um galho por uma canção?\nUm galho doce, que representa nosso passado e o futuro que tenho com você...\n\ntinta"
  },
  Mail_21470_Name = {
    Text = "Canção de Aniversário"
  },
  Mail_21470_Sender = {Text = "Tinct"},
  Mail_21471_Desc = {
    Text = "Sob a bênção do destino, guardião da universidade de Mythag, sábio e benevolente senhor:\nSaudações!\nRecentemente, vi um caminhão entrando e saindo do estábulo da escola, trazendo um cavalo de sangue quente. Lembrei-me de quando você disse que não tinha experiência em montar a cavalo durante nossa missão de investigação. Um potro de sangue quente é o mais dócil, perfeito para iniciantes.\nMontar um cavalo, perseguindo o amanhecer e o crepúsculo, é a parte mais agradável da minha memória. Se o senhor confiar em mim, gostaria de compartilhar essa alegria com você.\n\nOgier"
  },
  Mail_21471_Name = {
    Text = "Cavalo de sangue quente"
  },
  Mail_21471_Sender = {Text = "Ogier"},
  Mail_21472_Desc = {
    Text = "O antigo calendário difere muito do que é usado em Londinium hoje.\nEu nasci no quinto dia de estrela cheia do segundo mês de verão. A decisão de celebrar hoje é baseada em cálculos feitos pelo diretor do laboratório.\nQuando a antiga nação ainda existia, o Velho sumo sacerdote cuidava de tudo. Após grandes cerimônias, a nação inteira celebrava com um feriado de sete dias.\nEmbora não fosse meu desejo, eu não tinha motivo para impedir a propagação da alegria.\nHoje não é feriado em Misaq, e como Guardião, você não terá folgas regulares.\nMas se você solicitar um dia de folga para celebrar meu aniversário, duvido que a administração se oponha.\nDesfrute de uma tarde tranquila.\n\nTulu"
  },
  Mail_21472_Name = {Text = "Nascimento"},
  Mail_21472_Sender = {Text = "Tulu"},
  Mail_21473_Desc = {
    Text = "Guardião:\n\nAurita diz que os aniversariantes devem fazer um desejo.\nE eu, por acaso, sou uma pessoa que nunca faz desejos.\nPorque meus pensamentos sempre se realizam. Não é sorte, parece mais uma espécie de... orientação do destino?\nAssim como no mês passado, quando fui ao mar com Celeste, \"casualmente\" encontrei uma linda pedra fossilizada.\nOs moradores locais a chamam de \"lírio do mar\". Seu pulso é como uma roda de vento, navegando suavemente pela água, aproveitando relaxadamente o sol da tarde de verão.\nFrágil, belo. Ao vê-la, sua imagem surge naturalmente na minha mente.\nDesta vez, eu ainda não fiz um desejo —\nVocê com certeza vai gostar, certo?\n\nSanga"
  },
  Mail_21473_Name = {
    Text = "Lírio do mar"
  },
  Mail_21473_Sender = {Text = "Sanga"},
  Mail_21475_Desc = {
    Text = "Guardião:\n\nNo passado, quando navegava com Elton, ele preparava um banquete todo ano neste dia e queria que eu \"fizesse um desejo\".\nAntes de chegar aqui, eu não entendia o que era um \"desejo\". Agora, não sei que \"desejo\" eu poderia ter...\nTalvez, encontrar um \"desejo\" possa ser considerado um \"desejo\"?\n\nCeleste"
  },
  Mail_21475_Name = {Text = "Desejo"},
  Mail_21475_Sender = {Text = "Celeste"},
  Mail_21476_Desc = {
    Text = "Guardião:\n\nAurita me disse que você pode realizar todos os desejos feitos no aniversário, certo?\nIsso não pode ser verdade, não pode? Para realizar os desejos de todos, seria muito complicado para você.\nMas, se eu pudesse pedir um desejo... eu gostaria que Tinta tivesse um palco mais amplo.\nIsso seria difícil de realizar? Bem... que tal, \"no próximo ano, eu não terei mais aipo na minha mesa\", poderia ser? \n\nDesmaio"
  },
  Mail_21476_Name = {Text = "Desejo"},
  Mail_21476_Sender = {Text = "Faint"},
  Mail_21477_Desc = {
    Text = "Querido guardião:\n\nVou te contar um segredo: este aniversário na verdade é falso. Quanto ao meu verdadeiro mês e ano de nascimento... que se percam ao vento.\nApós ficar doente, meu irmão sempre pedia ao mordomo que secretamente preparasse um pequeno bolo para mim no dia do meu aniversário.\nSem canções de aniversário, sem bênçãos, como se fazer aniversário fosse uma coisa vergonhosa.\nAgora, tudo é diferente, posso andar sob a luz do sol, cantar alto e celebrar meu aniversário.\nEstas são apenas pequenas alegrias, mas me fazem sentir nostálgica.\nObrigado, guardião.\n\n(Claro, se você e todos puderem ser um pouco mais rudes, ainda mais rudes... seria perfeito.)\n\nLeigh"
  },
  Mail_21477_Name = {Text = "Um segredo"},
  Mail_21477_Sender = {Text = "Leigh"},
  Mail_21478_Desc = {
    Text = "Minha pequena prisioneira:\n\nFaz tanto tempo, tanto tempo, tanto tempo que não agito o chicote —\npreso nesta escola sem graça, preso no uniforme, o coração de Pandia coça, como se um travesso gatinho estivesse arranhando. Mas não só ninguém me entende, como os funcionários também fazem de tudo para me impedir de \"me divertir\" — é realmente demais!\nAh, hoje é um dia especial, perfeito para deixar meu chicote entrar em contato com pele suave, para ouvir o cântico da dor... Se você estiver livre hoje, por que não vem me encontrar para um bate-papo~?\n\nPandia"
  },
  Mail_21478_Name = {
    Text = "O som do chicote"
  },
  Mail_21478_Sender = {Text = "Pandia"},
  Mail_21479_Desc = {
    Text = "<Big:aniversário do grande mestre de magia Casiah, apenas hoje!>\n\nPara agradecer a todos os espectadores pelo apoio e incentivo ao longo dos anos, e retribuir a todos os espectadores por toda a felicidade dada no passado, o grande mestre de magia Casiah decidiu realizar uma apresentação especial de aniversário hoje às 20h no pátio da universidade de Mythag (ao lado da estátua de Philip)! Esta noite, você verá um palco mais deslumbrante do que nunca, uma apresentação mais emocionante e, o mais importante, uma mágica tão impressionante que fará você duvidar dos seus olhos! Mesmo o cérebro de Mythag ficará impressionado ao vivo, isso é uma promessa do mestre Casiah!\n\nOportunidade rara, apenas esta noite, e totalmente gratuita! O mestre Casiah não vai faltar!\n\n<Small:PS: Caso ocorra qualquer sintoma como debilidade mental ou tristeza durante ou após a apresentação, o mestre Casiah não se responsabiliza.>\n<Small:PPS: Qualquer promoção relacionada ao cérebro de Mythag estará sujeita à realidade na hora, o mestre Casiah reserva todos os direitos de interpretação sobre o programa e os efeitos do programa.>"
  },
  Mail_21479_Name = {
    Text = "A apresentação de aniversário do Grande Mágico Casiah!"
  },
  Mail_21479_Sender = {Text = "Casiah"},
  Mail_21480_Desc = {
    Text = "Ei, hoje é meu aniversário, e o presente?\nO que? Você esqueceu de preparar...? Hmph, eu já esperava que fosse assim.\nAqui, leve este calendário, está claramente escrito meu aniversário, meu dia de falecimento, o dia em que cheguei a Misaq, e as datas do Festival da Alegria, do Festival da Colheita... nós devemos comemorar todos esses feriados juntos, não se esqueça da próxima vez!\n\nSe você esquecer de novo... eu não sei o que fazer com você, hmph.\nDe qualquer forma, não se esqueça.\n\nAgrippa"
  },
  Mail_21480_Name = {Text = "Ei..."},
  Mail_21480_Sender = {Text = "Agrippa"},
  Mail_21481_Desc = {
    Text = "Guardião:\n\nEu realmente não queria escrever esta carta, mas a Erica parece ter um problema; antes que eu terminasse, o alarme dela não parava de tocar.\nPara mim, o aniversário é uma data sem significado; a taxa de sucesso dos experimentos não é maior do que em outros dias, e meu índice gnóstico não muda por causa dessa data. Mas Ramona insistiu que este dia fosse meu \"dia de descanso\" e restringiu meu acesso ao laboratório hoje.\nNão tenho para onde ir; por isso, hoje irei revisar todos os seus relatórios passados.\nPor favor, venha ao arquivo depois do jantar. Atenção, não tente levar qualquer bolo para o arquivo, os documentos em papel são muito frágiles.\n\nDoll"
  },
  Mail_21481_Name = {
    Text = "Depois do jantar"
  },
  Mail_21481_Sender = {Text = "Doll"},
  Mail_22435_Desc = {
    Text = "Caro guardião:  \nDecidi ler poemas no campus ao amanhecer porque achei que haveria menos pessoas nesse horário, tornando mais fácil mergulhar no mundo da poesia. Com o tempo, comecei a amar lentamente a luz suave da manhã, o orvalho cintilante e o canto melodioso dos pássaros.  \nO que eu não esperava é que muitos professores e alunos estavam me observando silenciosamente e formaram um clube de poesia em particular. Hoje é meu aniversário, e coincidentemente as flores-d'água do clube estão prestes a florescer. Aproveitando essa ocasião, eles planejam organizar um evento de apreciação de poesia, onde todos podemos apreciar a paisagem e ler poemas juntos no campus.  \nCom essa cena, espero que você possa vir e apreciá-la.  \nNínfea"
  },
  Mail_22435_Name = {
    Text = "Convite para Recital de Poesia"
  },
  Mail_22435_Sender = {Text = "Nymphaea"},
  Mail_23897_Desc = {
    Text = "Prezado Guardião:\n        Na atualização V1.0.21, ajustamos as recompensas do modo difícil das \"operações de investigação\", dos níveis normais e difíceis do combate \"o errante\", e das recompensas de passagem no reino sombrio nas fissuras I-IV. Os detalhes das mudanças podem ser encontrados no \"Aviso de Manutenção Online V1.0.21\".\n        Com base em seus registros anteriores de investigação e desafios completados, vamos enviar uma vez apenas as recompensas que você não conseguiu receber. Por favor, veja o anexo"
  },
  Mail_23897_Name = {
    Text = "Compensação de ajuste V1.0.21"
  },
  Mail_23897_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_24199_Desc = {
    Text = "Prezado Guardião:\n        Na atualização V1.0.24, reabrimos o quinto capítulo das \"operações de investigação\", que foi temporariamente fechado na V1.0.16. Em uma prática de equidade, vamos compensar de acordo com as mudanças de recompensas antes e depois do ajuste e na situação dos registros de cada guardião. De acordo com seus registros de investigação, sua compensação foi enviada ao anexo"
  },
  Mail_24199_Name = {
    Text = "Compensação de reabertura do capítulo 5 V1.0.24"
  },
  Mail_24199_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_24200_Desc = {
    Text = "Prezado Guardião:\n        Na atualização V1.0.24, reabrimos o quinto capítulo das \"operações de investigação\", que foi temporariamente fechado na V1.0.16. Em uma prática de equidade, vamos compensar com base nas mudanças de recompensas antes e depois do ajuste, e na situação dos registros de investigação de cada guardião. De acordo com seus registros de investigação, você não precisa de compensação desta vez"
  },
  Mail_24200_Name = {
    Text = "Compensação de reabertura do capítulo 5 V1.0.24"
  },
  Mail_24200_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_24202_Desc = {
    Text = "Estimado Guardião: \n        Agradecemos seu apoio e reconhecimento a [Véspera do Esquecimento]. Para proporcionar uma melhor experiência de jogo aos guardiões na Universidade de Misag, convidamos você a preencher o seguinte questionário de experiência. Como agradecimento pela sua colaboração, preparamos um Núcleo de prata × 200 como recompensa, que pode ser coletado após a conclusão do questionário. \n        <SurveyLink:[Clique aqui para preencher]>\n        Nós ouviremos atentamente as sugestões de cada Guardião, e seu feedback certamente fará com que a Universidade de Misag se torne cada vez melhor! \n        —— Que a Chave de Prata ilumine o seu caminho."
  },
  Mail_24202_Name = {
    Text = "Questionário de experiência da versão V1.0 parte inferior"
  },
  Mail_24202_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_24280_Desc = {
    Text = "Olá, guardião:\nNa classificação da investigação do mergulho fantasmal de ontem, você obteve o \"ranking {s1}\" na {s2} posição, com o título de investigação \" {s3}\", e abaixo estão as recompensas do ranking, por favor, lembre-se de coletá-las"
  },
  Mail_24280_Name = {
    Text = "Recompensa diária de mergulho fantasmal"
  },
  Mail_24280_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_24877_Desc = {
    Text = "Guardião do Segredo:\n\nTodos os meus aniversários são grandes salões, cheios de convidados e alegria.\nMas desta vez, tenho uma ideia diferente -\nDepois de tanto tempo como anfitriã, gostaria de experimentar ser convidada.\nSeja outro salão elegante ou um jantar caseiro, você decide, que tal?\nMas, se escolher outro salão, não convide a nobreza.\nEm um dia especial, não quero usar um sorriso falso.\n\n<Del:Lady Vermelha>Sorel"
  },
  Mail_24877_Name = {
    Text = "Você decide"
  },
  Mail_24877_Sender = {Text = "Sorel"},
  Mail_24878_Desc = {
    Text = "Mestre,\n\nHoje é o aniversário da Lily. Agrippa disse que queria \"fazer uma grande cena\".\nNo passado, mamãe e Lily celebravam aniversários de forma diferente. Mamãe colocava um chapéu pontudo em mim, e nós batíamos palmas e apagávamos as velas juntas.\nLily não sabe a maneira correta de celebrar. Por favor, dê suas ordens, Mestre.\n\nLily"
  },
  Mail_24878_Name = {
    Text = "Perturbação"
  },
  Mail_24878_Sender = {Text = "Lily"},
  Mail_25147_Desc = {
    Text = "Caro Guardião do segredo,\nNa atualização V1.1.0, as recompensas de pontos semanais do Mergulho Fantasmal foram substituídas pelo novo \"Julgamento Semanal\". Para garantir a justiça, compensaremos aqueles que desbloquearam o \"Mergulho Fantasmal\", mas não resgataram todas as recompensas de pontos semanais e entraram no jogo antes das 05:00 do dia 15 de janeiro, com as recompensas de pontos semanais não resgatadas. Por favor, verifique."
  },
  Mail_25147_Name = {
    Text = "V1.1.0 Recompensa de pontos compensatórios do mergulho fantasmal esta semana"
  },
  Mail_25147_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_25148_Desc = {
    Text = "Caro Guardião do segredo,\nNa atualização V1.1.0, a \"Recompensa Semanal\" da Fase de Duelo (beta) foi removida e substituída pelo \"Julgamento Semanal\", que compartilha o mesmo progresso e recompensas do \"Julgamento Semanal\" do Mergulho Fantasmal. Em prol da justiça, compensaremos os Guardiões do segredo que já haviam desbloqueado a \"Fase de Duelo (beta)\", mas não concluíram ou resgataram a \"Recompensa Semanal\" desta semana e entraram no jogo antes de 15 de janeiro, às 05:00 (UTC+8), com 1.000 Pérolas de Erosão. Por favor, verifique suas recompensas."
  },
  Mail_25148_Name = {
    Text = "V1.1.0 Recompensas compensatórias da traphase a cada semana"
  },
  Mail_25148_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_25414_Desc = {
    Text = "Caro guardião:\n\nO peso do dia do nascimento é diferente para cada um. Mas o aniversário do guardião é de grande importância para todo o Mythag.\nA Sra. Sylvie preparou um banquete de aniversário para você na área do dormitório, o Decano Czort e o nobre Dexter estarão presentes. Sabendo que sua fadiga espiritual ainda não se dissipou, já organizei o traje formal para você, pendurado no armário da porta, que você pode vestir antes da reunião.\nEstou honrada por passar este ano ao seu lado como parceira, e que o ano que vem também seja assim.\nQue a chave de prata guie seu caminho.\n\nP.S. O pequeno bolo personalizado já foi entregue à sua residência pela Erica.\n\nSua eterna parceira, Ramona"
  },
  Mail_25414_Name = {
    Text = "Dia do Nascimento"
  },
  Mail_25414_Sender = {Text = "Ramona"},
  Mail_34667_Desc = {
    Text = "Prezado @1@2:\n\nO mundo esqueceu seu nome.\nEntão eu o despertei, assim como você me despertou. Antes do fim chegar, você e eu caminhamos no mundo, testemunhamos, e depois lembramos e esquecemos.\nHoje é o seu dia de nascimento, a página que encontramos acidentalmente entre as fragmentadas lembranças que se perderam. Por isso, oferecemos suspiros e bênçãos.\nQuando o mundo recordar sua forma completa, o que você sentirá? Ou ainda assim permanecerá ignorante, inconsciente?\nEstou esperando sua resposta em um lugar que não existe.\n\n@2"
  },
  Mail_34667_Name = {
    Text = "Dia do Nascimento"
  },
  Mail_35231_Desc = {
    Text = "Estimado Guardião: \n        Agradecemos seu apoio e reconhecimento a [Véspera do Esquecimento]. Para proporcionar uma melhor experiência de jogo aos guardiões na Universidade de Misag, convidamos você a preencher o seguinte questionário de experiência. Como agradecimento pela sua colaboração, preparamos um Núcleo de prata × 200 como recompensa, que pode ser coletado após a conclusão do questionário. \n        <SurveyLink:[Clique aqui para preencher]>\n        Nós ouviremos atentamente as sugestões de cada Guardião, e seu feedback certamente fará com que a Universidade de Misag se torne cada vez melhor! \n        —— Que a Chave de Prata ilumine o seu caminho."
  },
  Mail_35231_Name = {
    Text = "Questionário de experiência da versão V1.1 parte superior"
  },
  Mail_35231_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_35956_Desc = {
    Text = "Caro Guardião:\n        Agradecemos seu apoio e reconhecimento ao [Esquecimento]. Para proporcionar uma melhor experiência de jogo aos guardiões na Universidade de Misag, convidamos você a preencher o seguinte questionário de experiência. Como forma de agradecimento pela sua colaboração, preparamos um Núcleo de prata × 200 como recompensa, que pode ser coletado ao completar o questionário. O prazo para preenchimento do questionário é até 22 de fevereiro às 5:00, por favor, atente-se para preenchê-lo a tempo.\n        <SurveyLink:[Clique aqui para preencher]>\n        Vamos ouvir atentamente as sugestões de cada Guardião, e seu feedback certamente fará a Universidade de Misag cada vez melhor!\n        — Que a Chave de Prata ilumine o seu caminho."
  },
  Mail_35956_Name = {
    Text = "Questionário de experiência da versão V1.1 parte inferior"
  },
  Mail_35956_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_36228_Desc = {
    Text = "Caro Guardião do Segredo: \n        Agradecemos pelo seu apoio e reconhecimento a \"Véspera do Esquecimento\". Para proporcionar uma melhor experiência de jogo aos guardiões na Universidade de Misag, convidamos você a preencher o seguinte questionário de experiência. Como agradecimento pela sua colaboração, preparamos \"Núcleo de prata\" × 200 como recompensa, que pode ser coletado ao completar o questionário. O prazo para preenchimento do questionário é até 17 de junho às 9:00, por favor, preencha-o a tempo. \n        <SurveyLink:\"Clique aqui para preencher\"> \n        Vamos ouvir atentamente as sugestões de cada guardião, seu feedback certamente fará com que a Universidade de Misag melhore cada vez mais! \n        — Que a Chave de Prata ilumine o seu caminho."
  },
  Mail_36228_Name = {
    Text = "Questionário de experiência da versão V1.4.1"
  },
  Mail_36228_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_36229_Desc = {
    Text = "Prezado Guardião do Segredo: \n        Agradecemos seu apoio e reconhecimento ao [Véspera do Esquecimento]. Para proporcionar uma melhor experiência de jogo para os Guardiões na Universidade de Misag, convidamos você a preencher o seguinte questionário de experiência. Como forma de agradecimento pela sua colaboração, preparamos um Núcleo de Prata × 200 como recompensa, que pode ser coletado ao completar o questionário. O prazo para envio do questionário é até 08 de julho às 9:00, por favor, preencha-o a tempo. \n        <SurveyLink:[Clique aqui para preencher]>\n        Vamos ouvir atentamente as sugestões de cada Guardião do Segredo, e seu feedback certamente fará a Universidade de Misag cada vez melhor! \n        — Que a Chave de Prata ilumine o seu caminho."
  },
  Mail_36229_Name = {
    Text = "Questionário de experiência da versão V1.4.3"
  },
  Mail_36229_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_36230_Desc = {
    Text = "Caro Guardião do Segredo: \n        Agradecemos pelo seu apoio e reconhecimento a \"Véspera do Esquecimento\". Para proporcionar uma melhor experiência de jogo para os guardiões na Universidade de Misag, convidamos você a preencher o seguinte questionário de experiência. Como forma de agradecimento pela sua colaboração, preparamos um prêmio de \"Núcleo de prata\" × 200, que poderá ser coletado ao completar o questionário. O prazo para preenchimento do questionário é até 2 de setembro às 9:00, por favor, preencha-o a tempo. \n        <SurveyLink:[Clique aqui para preencher]>\n        Vamos ouvir atentamente as sugestões de cada guardião do segredo, e seu feedback certamente fará com que a Universidade de Misag se torne cada vez melhor! \n        —— Que a Chave de Prata ilumine o seu caminho."
  },
  Mail_36230_Name = {
    Text = "Questionário de experiência da versão V1.5.3"
  },
  Mail_36230_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_36231_Desc = {
    Text = "Prezado Guardião:\n        Agradecemos seu apoio e reconhecimento por \"Véspera do Esquecimento\". Para proporcionar uma melhor experiência de jogo aos guardiões na Universidade de Misag, convidamos você a preencher o seguinte questionário de experiência. Como agradecimento pela sua colaboração, preparamos \"Núcleo de prata\" × 200 como recompensa, que poderá ser coletado ao concluir o questionário. O prazo para o questionário é até 05 de agosto às 9:00, por favor, preencha a tempo.\n        <SurveyLink:[Clique aqui para preencher]>\n        Vamos ouvir atentamente as sugestões de cada Guardião, seu feedback certamente fará a Universidade de Misag cada vez melhor!\n        —— Que a Chave de Prata ilumine o seu caminho."
  },
  Mail_36231_Name = {
    Text = "Questionário de experiência da versão V1.5.1"
  },
  Mail_36231_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_36232_Desc = {
    Text = "Caro Guardião: \n        Agradecemos seu apoio e reconhecimento em relação a \"Véspera do Esquecimento\". Para proporcionar uma melhor experiência de jogo aos guardiões na Universidade de Misag, convidamos você a preencher o seguinte questionário de experiência. Como forma de agradecimento pela sua colaboração, preparamos \"Núcleo de prata\" × 200 como recompensa, que poderá ser coletado ao completar o questionário. O prazo para preenchimento do questionário é até 18 de maio às 9:00, por favor, fique atento para preenchê-lo a tempo. \n        <SurveyLink:[Clique aqui para preencher]>\n        Vamos ouvir atentamente as sugestões de cada guardião do segredo, seu feedback certamente fará com que a Universidade de Misag se torne cada vez melhor! \n        — Que a Chave de Prata ilumine o seu caminho."
  },
  Mail_36232_Name = {
    Text = "Questionário de experiência da versão V1.3 parte inferior"
  },
  Mail_36232_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_36233_Desc = {
    Text = "Prezado Guardião do Segredo: \n        Agradecemos seu apoio e reconhecimento a [Véspera do Esquecimento]. Para proporcionar uma melhor experiência de jogo aos guardiões na Universidade de Misag, convidamos você a preencher o seguinte questionário de experiência. Como forma de agradecimento pela sua colaboração, preparamos um Núcleo de Prata × 200 como recompensa, que poderá ser coletado ao finalizar o questionário. O prazo para preenchimento do questionário é até 25 de abril às 9:00, por favor, preencha-o a tempo. \n        <SurveyLink:[Clique aqui para preencher]>\n        Estamos comprometidos em ouvir as sugestões de cada Guardião do Segredo, e seu feedback certamente fará com que a Universidade de Misag se torne cada vez melhor! \n        —— Que a Chave de Prata ilumine o seu caminho."
  },
  Mail_36233_Name = {
    Text = "Questionário de experiência da versão V1.3 parte superior"
  },
  Mail_36233_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_36234_Desc = {
    Text = "Caro Guardião do Segredo: \n        Agradecemos seu apoio e reconhecimento ao \"Esquecimento\". Para proporcionar uma melhor experiência de jogo aos guardiões na Universidade de Misag, convidamos você a preencher o seguinte questionário de experiência. Como forma de agradecimento pela sua colaboração, preparamos um prêmio de \"Núcleo de prata\" × 200, que poderá ser coletado ao concluir o questionário. O prazo para preenchimento do questionário é até 14 de março às 5:00, por favor, preencha-o a tempo. \n        <SurveyLink:[Clique aqui para preencher]>\n        Iremos ouvir atentamente as sugestões de cada guardião, e seu feedback certamente tornará a Universidade de Misag cada vez melhor! \n        —— Que a Chave de Prata ilumine o seu caminho."
  },
  Mail_36234_Name = {
    Text = "Questionário de experiência da versão V1.2 parte superior"
  },
  Mail_36234_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_36235_Desc = {
    Text = "Prezados Guardiões do Segredo: \n        Agradecemos pelo seu apoio e reconhecimento a \"Véspera do Esquecimento\". Para proporcionar uma melhor experiência de jogo na Universidade de Misag, convidamos você a preencher o seguinte questionário de experiência. Como agradecimento pela sua colaboração, preparamos \"Núcleo de prata\" × 200 como recompensa, que pode ser coletado ao finalizar o questionário. O prazo para preenchimento do questionário é até 4 de abril às 9:00, por favor, atente-se para preenchê-lo a tempo. \n        <SurveyLink:\"Clique aqui para preencher\"> \n        Nós ouviremos atentamente as sugestões de cada Guardião do Segredo, e seu feedback certamente fará com que a Universidade de Misag se torne cada vez melhor! \n        — Que a Chave de Prata ilumine o seu caminho."
  },
  Mail_36235_Name = {
    Text = "Questionário de experiência da versão V1.2 parte inferior"
  },
  Mail_36235_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_36865_Desc = {
    Text = "Caro Guardião do segredo,\nNa atualização V1.2.4, ajustamos as recompensas do Julgamento Semanal do \"Mergulho Fantasmal\" e não incluiremos mais \"Pérolas de Erosão\", \"Cristais de Mimese\" e \"Cupons de ouro rosa\" como recompensas. Para manter a justiça, compensaremos os Guardiões do segredo que desbloquearam o \"Mergulho Fantasmal\" antes da atualização, mas não resgataram totalmente as recompensas de julgamento desta semana, com as originais \"Pérolas de Erosão\", \"Cristais de Mimese\" e \"Cupons de ouro rosa\" não resgatados. Esta compensação estará disponível para aqueles que entrarem no jogo antes de 11 de março, às 05:00. Por favor, verifique suas recompensas."
  },
  Mail_36865_Name = {
    Text = "Compensação de ajuste de recompensa semanal de teste V1.2.4"
  },
  Mail_36865_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_36866_Desc = {
    Text = "Caro Guardião do segredo,\nNa atualização V1.2.4, concluir as fases da \"Navegação na consciência\" \"Sangue e Areia\", \"Núcleo distorcido\" e \"O Desejo do Cavaleiro\" no modo Normal desbloqueia novas Ordens de chave: \"Sangue e Areia Rugindo\", \"Breve eternidade\" e \"Último Juramento\". Para os Guardiões do segredo que concluíram esses capítulos no modo Normal antes da atualização, emitiremos a Ordem de chave correspondente como compensação. Por favor, verifique suas recompensas."
  },
  Mail_36866_Name = {
    Text = "V1.2.4 Reemissão da chave da consciência errante"
  },
  Mail_36866_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_36867_Desc = {
    Text = "Prezado Guardião do Segredo:\n        Na atualização V1.2.4, aumentamos a quantidade de materiais únicos de upgrade de habilidades e Cristais de Mimetização caídos em \"Existência Transcendental\". Para ser justo, estamos enviando Cristais de Mimetização equivalentes aos guardiões que já receberam as recompensas semanais de \"Existência Transcendental\". Por favor, verifique"
  },
  Mail_36867_Name = {
    Text = "Compensação de ajuste de recompensa de existência transcendental V1.2.4"
  },
  Mail_36867_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_36871_Desc = {
    Text = "Prezado guardião:\nCom base na dificuldade máxima que você completou no mergulho fantasmal de ontem, você receberá a seguinte recompensa, por favor, não se esqueça de verificar"
  },
  Mail_36871_Name = {
    Text = "Recompensa diária de Mergulho Onírico"
  },
  Mail_36871_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_39293_Desc = {
    Text = "Caro Guardião do segredo,\nNa atualização V1.2.7, concluir as fases da Navegação na consciência \"Pahatan como uma canção\", \"Descendente Pálido\" e \"Um passo de distância\" no modo Normal desbloqueia novas Ordens de chave: \"Abraço Erosivo\", \"Olhar retrospectivo à beira do lago\" e \"Cruzando a Porta do Rastreamento\". Para os Guardiões do segredo que concluíram esses capítulos no modo Normal antes da atualização, compensaremos com a Ordem de chave correspondente. Por favor, verifique suas recompensas."
  },
  Mail_39293_Name = {
    Text = "V1.2.7 Reemissão da chave da consciência errante"
  },
  Mail_39293_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_39548_Desc = {
    Text = "Querido Guardião dos Segredos:\n\nPara uma vida eterna, comemorar aniversários parece desnecessário. Comparado ao vasto rio do tempo, as memórias que vocês humanos chamam de inesquecíveis ou emocionantes parecem... insignificantes.\nMas vocês inventaram inúmeros feriados e celebrações para comemorar essas \"insignificâncias\" - claro, isso é uma das razões pelas quais os humanos me interessam. Vocês são realmente adoráveis.\nNo entanto, encontrar você claramente não pode ser contado entre esses momentos \"insignificantes\", porque você é diferente deles... e estou ansiosa para ver que tipo de tempestade essa \"diferença\" trará no futuro.\nBem, perdoe minha tagarelice... já que hoje é meu aniversário, peço para exercer meu \"direito de aniversariante\".\nQuanto ao que preciso que você faça, shh... não se apresse, o enigma está no meu quarto, venha sozinho à meia-noite.\n\nWanda"
  },
  Mail_39548_Name = {
    Text = "Direitos do aniversariante"
  },
  Mail_39548_Sender = {Text = "Wanda"},
  Mail_39549_Desc = {
    Text = "Hoje é o aniversário do Lorde Murphy - aniversário deve ter festa e celebração!\nO pessoal da administração fez um bom trabalho, mas eles não são muito bons em fazer surpresas, estavam escondendo as decorações do bolo no depósito de despertar - você não vai punir os funcionários, vai? Eles realmente fizeram um bom trabalho, só não esconderam bem a surpresa...\nVou parar por aqui, parece que alguém está me chamando - espero que não me cubram com papel crepom idiota.\nA propósito, você estará presente quando cortarmos o bolo?\n\nMurphy"
  },
  Mail_39549_Name = {
    Text = "Festa de Aniversário"
  },
  Mail_39549_Sender = {Text = "Murphy"},
  Mail_43571_Desc = {
    Text = "Prezado Guardião: \n        Na atualização V1.2.10, as missões do evento [Viagem pela Cidade Neblinosa] [Completar o Capítulo 1 da linha principal da investigação \"Segredos do Leste\" na dificuldade difícil] e [Completar o Capítulo 2 da linha principal da investigação \"Em nome das estátuas de cera\" na dificuldade difícil] tiveram a recompensa adicionada: [Núcleo de prata] × 1000. Para os Guardiões do segredo que já receberam as recompensas das missões acima antes da atualização, iremos enviar o correspondente núcleo de prata. Por favor, verifique."
  },
  Mail_43571_Name = {
    Text = "Recompensa de viagem à cidade da névoa V1.2.10"
  },
  Mail_43571_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_43821_Desc = {
    Text = "Caro guardião:  \n        Na atualização V1.3.0, as recompensas dos estágios 1/2/3/4/5/6 do \"relatório de missão\" agora incluem experiência do guardião 500/1000/1500/2000/2500/3000. Para os guardiões que já receberam todas as recompensas desses estágios antes da atualização, vamos recompensar com a experiência correspondente. Favor conferir"
  },
  Mail_43821_Name = {
    Text = "V1.3.0 Remissão de experiência do relatório de missão"
  },
  Mail_43821_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_44571_Desc = {
    Text = "Caro guardião:\nA atividade [Pastor das Almas] encerrará no dia 18 de abril às 9h[GMT+8]. Após o término da atividade, as portas correspondentes serão fechadas, incluindo o Caminho da Igreja e a Venda da Igreja, e os vouchers não utilizados desaparecerão automaticamente. Lembre-se de adquirir produtos na Venda da Igreja antes que a atividade termine"
  },
  Mail_44571_Name = {
    Text = "O evento Pastor das Almas está terminando"
  },
  Mail_44571_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_44690_Desc = {
    Text = "Olá, Guardião:  \nVocê atuou como um agente externo em Mergulho Fantasmal ontem, com o título de investigação \" {s1} \", aqui estão suas recompensas de ranking, por favor, lembre-se de reivindicá-las"
  },
  Mail_44690_Name = {
    Text = "Recompensa de classificação de representante de mergulho fantasmal"
  },
  Mail_44690_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_44831_Desc = {
    Text = "Caro Guardião do segredo,\nNa atualização V1.3.0, concluir as fases do Registro da força-tarefa \"Sombra da cidade chuvosa\", \"Hino à Rosa\" e \"A Magia da História\" no modo Normal desbloqueia novas Ordens de chave: \"Verdadeira aparência da Névoa Cinza\", \"Vitória da rosa\" e \"Sonho de Meio de Verão\". Para os Guardiões do segredo que concluíram esses capítulos no modo Normal antes da atualização, emitiremos a Ordem de chave correspondente como compensação. Por favor, verifique suas recompensas."
  },
  Mail_44831_Name = {
    Text = "Reemissão de chave de registro de expedição V1.3.0"
  },
  Mail_44831_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_44836_Desc = {
    Text = "Prezado Guardião do Segredo:\n        Na atualização V1.3.0, aumentamos as recompensas para 1 vitória e 3 vitórias nos desafios semanais de \"Mergulho Fantasmal\": \"Credencial de agente\" ×1. Para os Guardiões que já coletaram essas recompensas antes da atualização, enviaremos a quantidade correspondente de \"Credencial de agente\". Por favor, verifique."
  },
  Mail_44836_Name = {
    Text = "Reemissão de recompensa semanal de teste V1.3.0"
  },
  Mail_44836_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_44837_Desc = {
    Text = "Caro Mensageiro Pálido:\n\nHoje, algumas crianças trouxeram flores e bolos, e só então me lembrei que, há mais de cem anos, antes do calendário Holoceno, recebi a bênção do Pai e vim ao mundo. Foi há tanto tempo que as memórias da infância estão turvas, exceto pelo cheiro do incenso na Igreja de Bondosa, que ainda persiste em minha mente. Mesmo que a igreja ainda exista, a fórmula do incenso não será a mesma.\n\nDesculpe, não escrevi para lamentar o passado. Preparei um chá com os bolos trazidos pelas crianças e espero que você possa compartilhar comigo - não para celebrar meu aniversário, mas para celebrar cada dia da vida.\n\nQuando é seu aniversário? Por favor, me diga depois de uma xícara de chá.\n\n\n\nSalvador"
  },
  Mail_44837_Name = {
    Text = "Mensageiro pálido"
  },
  Mail_44837_Sender = {Text = "Salvador"},
  Mail_44843_Desc = {
    Text = "Prezado Guardião,\n Na atualização V1.3.0, removemos o privilégio do \"Tema principal\" que concedia o dobro de Experiência do Guardião de Segredos no \"Mergulho Fantasmal\" e na \"Fase de Duelo (beta)\". Como pedido de desculpas, forneceremos uma compensação diária de 240 de Experiência do Guardião de Segredos para aqueles que adquiriram o \"Tema principal\" atual até o final do Registro de temas deste período. Verifique suas recompensas."
  },
  Mail_44843_Name = {
    Text = "Reemissão de recompensa de questões principais V1.3.0"
  },
  Mail_44843_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_47305_Desc = {
    Text = "Prezado guardião:\nNo mergulho fantasmal de ontem, você completou a dificuldade máxima de\"{s1}\".\nNo traphase de ontem, você recebeu o título de\"{s2}\", sem vitórias.\nCom base em seus desempenhos, você receberá a seguinte recompensa de jóia d dissolução, por favor, não se esqueça de verificar"
  },
  Mail_47305_Name = {
    Text = "Recompensa da joia de dissolução por mergulho profundo"
  },
  Mail_47305_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_47306_Desc = {
    Text = "Prezado guardião:  \nNo Mergulho Fantasmal de ontem, você recebeu o título \" {s1} \".  \nNa Traphase de ontem, você recebeu o título \" {s2} \", sem nenhuma vitória.  \nCom base nesses resultados, você receberá as seguintes recompensas adicionais, por favor, lembre-se de coletá-las."
  },
  Mail_47306_Name = {
    Text = "Duelo de Imersão Profunda - Recompensa Extra"
  },
  Mail_47306_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_47307_Desc = {
    Text = "Prezado guardião:\nNo Mergulho Fantasmal de ontem, você recebeu o título \" {s1} \".\nNa Traphase de ontem, você recebeu o título \" {s2} \" e obteve vitórias.\nCom base nesses resultados, você receberá as seguintes recompensas adicionais, por favor, não se esqueça de verificá-las."
  },
  Mail_47307_Name = {
    Text = "Duelo de Imersão Profunda - Recompensa Extra"
  },
  Mail_47307_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_47308_Desc = {
    Text = "Prezado guardião:\nNo mergulho fantasmal de ontem, você completou a dificuldade máxima de\"{s1}\".\nNo traphase de ontem, você recebeu o título de\"{s2}\", e teve vitórias.\nCom base em seus desempenhos, você receberá a seguinte recompensa de jóia d dissolução, por favor, não se esqueça de verificar"
  },
  Mail_47308_Name = {
    Text = "Recompensa da joia de dissolução por mergulho profundo"
  },
  Mail_47308_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_48005_Desc = {
    Text = "Caro Guardião do Segredo: \n\nPeço desculpas pela intromissão, espero que minha caligrafia ruim não estrague seu bom humor, realmente não sou muito bom em escrever... \nEstou escrevendo esta carta para lhe dizer que parece que meu aniversário chegou. Para isso, fiz alguns biscoitos e espero que você também possa experimentá-los. \nPara ser sincero, não tenho certeza se esta data está correta. Após a infecção de dissolução, as marcas da minha existência estão desaparecendo pouco a pouco. A senhorita Doll me perguntou como é se ver esquecido por todos, de forma consciente. \nÉ difícil descrever... é como estar em uma escuridão total, à beira de um rio luminoso, onde as pessoas estão do outro lado do rio conversando e ocupadas, passando rapidamente por mim. Eu só posso observá-los, mas não consigo emitir um som. \nÉ uma sensação muito solitária. Felizmente, você não está entre essas pessoas. \nPelo menos você ainda se lembra da minha história, não é? \n\nAlém disso, os doze biscoitos estão anexados a esta carta. \n\nMason"
  },
  Mail_48005_Name = {
    Text = "Desculpe interromper"
  },
  Mail_48005_Sender = {Text = "\"24\""},
  Mail_48145_Desc = {
    Text = "Prezado Guardião do Segredo:\nO evento \"Cura Múltipla\" terminou. A moeda do evento \"Pedaços de Memória\" foi trocada por \"Análise de Personalidade\" de forma ilimitada. Por favor, verifique"
  },
  Mail_48145_Name = {
    Text = "Recuperação de Quebra-cabeça de Memória"
  },
  Mail_48145_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_48156_Desc = {
    Text = "Prezado guardião:  \nNo mergulho fantasmal de ontem, você recebeu o título\"{s1}\".  \nNa traphase de ontem, você não obteve vitórias.  \nCom base nesses resultados, você receberá as seguintes recompensas adicionais, por favor, lembre-se de coletá-las."
  },
  Mail_48156_Name = {
    Text = "Duelo de Imersão Profunda - Recompensa Extra"
  },
  Mail_48156_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_48157_Desc = {
    Text = "Prezado guardião:\nNo mergulho fantasmal de ontem, você completou a dificuldade máxima de\"{s1}\".\nNo traphase de ontem, você não teve vitórias.\nCom base em seus desempenhos, você receberá a seguinte recompensa de jóia d dissolução, por favor, não se esqueça de verificar"
  },
  Mail_48157_Name = {
    Text = "Recompensa da joia de dissolução por mergulho profundo"
  },
  Mail_48157_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_48914_Desc = {
    Text = "Prezado Guardião:\n        Agradecemos pelo seu apoio e reconhecimento a \"Véspera do Esquecimento\". Para proporcionar uma melhor experiência de jogo aos Guardiões do segredo na Universidade de Misag, convidamos você a preencher o seguinte questionário de experiência. Como agradecimento pela sua colaboração, preparamos \"Núcleo de prata\" × 200 como recompensa, que pode ser coletado após a conclusão do questionário. O prazo para envio do questionário é até 28 de outubro às 9:00, por favor, preencha dentro do prazo.\n        <SurveyLink:[Clique aqui para preencher]>\n        Vamos ouvir atentamente as sugestões de cada Guardião, seu feedback com certeza fará a Universidade de Misag cada vez melhor!\n        ——Que a Chave de Prata ilumine o seu caminho."
  },
  Mail_48914_Name = {
    Text = "Questionário de experiência da versão V1.6.3"
  },
  Mail_48914_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_48915_Desc = {
    Text = "Caro Guardião: \n        Agradecemos pelo seu apoio e reconhecimento ao \"Véspera do Esquecimento\". Para proporcionar uma melhor experiência de jogo aos guardiões na Universidade de Misag, convidamos você a preencher o seguinte questionário de experiência. Como forma de agradecimento pela sua colaboração, preparamos \"Núcleo de prata\" × 200 como recompensa, que poderá ser coletado ao completar o questionário. O prazo para preenchimento do questionário é até 30 de setembro às 9h00, por favor, preencha-o a tempo. \n        <SurveyLink:[Clique aqui para preencher]>\n        Iremos ouvir atentamente as sugestões de cada guardião; seu feedback certamente fará com que a Universidade de Misag melhore cada vez mais! \n        — Que a Chave de Prata ilumine o seu caminho."
  },
  Mail_48915_Name = {
    Text = "Questionário de experiência da versão V1.6.1"
  },
  Mail_48915_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_49931_Desc = {
    Text = "Caro guardião do segredo:\nA atividade \"Ondas de Desejo\" foi concluída, agora converteremos os \"Núcleos de Fertilidade\" restantes do guardião na proporção de 20 \"Cupons de ouro rosa\" por cada unidade. Por favor, lembre-se de verificar."
  },
  Mail_49931_Name = {
    Text = "Recuperação da semente mãe"
  },
  Mail_49931_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_50344_Desc = {
    Text = "Pequena Muda:\n\nO vento carrega seu perfume – está mais doce do que quando nos conhecemos.\nVocê cresceu em meu amor, nutrido até a maturidade... como abelhas e mel.\nHoje é um dia especial. Você virá me ver?\nEu esperei pacientemente por muito tempo, assim como você pediu... Não é hora de uma recompensa?\n\nThais"
  },
  Mail_50344_Name = {
    Text = "Doce como mel"
  },
  Mail_50344_Sender = {Text = "Thais"},
  Mail_51376_Desc = {
    Text = "Caro Guardião:\nA atividade \"Mágica da Story\" foi encerrada. Converteremos as \"Inspiração Errante\" restantes do guardião na proporção de \"Cupom de ouro rosa*60\" por cada unidade. Por favor, verifique."
  },
  Mail_51376_Name = {
    Text = "Recuperação de Inspiração Vaga"
  },
  Mail_51376_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_51777_Desc = {
    Text = "Caro Guardião:\n\"A Magia da História·clon\" atividade foi concluída, e agora as \"Inspirações Errantes\" restantes do Guardião serão convertidas na proporção de cada unidade trocada por um \"Cupom de ouro rosa\" × 25. Por favor, lembre-se de verificar."
  },
  Mail_51777_Name = {
    Text = "Recuperação de Inspiração Vaga"
  },
  Mail_51777_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_53149_Desc = {
    Text = "Já decidi dedicar todos os meus dias restantes àquela pessoa... como uma penitência por minhas tolices.\nA \"aniversário\" do meu ser superficial não vale a pena, é insignificante.\nHoje, como qualquer dia passado ou futuro, não faz diferença, vou continuar indo para a capela.\nMas, se você quiser que eu saia da capela hoje, como um convidado do Mythag, não irei desobedecer à vontade do anfitrião.\nSe você quiser testemunhar minhas orações, sinta-se à vontade para vir... sinceramente, ficarei honrado.\n\nMiryam"
  },
  Mail_53149_Name = {
    Text = "Um dia de prática"
  },
  Mail_53149_Sender = {Text = "Miryam"},
  Mail_53151_Desc = {
    Text = "Caro guardião do segredo:\nA atividade \"Cerimônia do Abismo\" foi concluída, agora converteremos as \"Lágrimas do Sacerdote\", \"Sangue do adorador\" e \"Medula do Sacrificador\" restantes do guardião na proporção de 2500 \"Cupom de ouro rosa\" para cada 100 unidades. Por favor, lembre-se de verificar."
  },
  Mail_53151_Name = {
    Text = "Recuperação da moeda de evento do Sacrifício do Abismo"
  },
  Mail_53151_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_53152_Desc = {
    Text = "Prezado Guardião do Segredo: \n O evento \"Pastor da Alma\" foi encerrado. Os \"Bônus de venda beneficente\" restantes foram convertidos na proporção de 5000 \"Cupom de ouro rosa\" a cada 120 unidades. Lembre-se de verificar."
  },
  Mail_53152_Name = {
    Text = "Recuperação de cupom de venda"
  },
  Mail_53152_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_53153_Desc = {
    Text = "Prezado Guardião do Segredo:\nO evento \"Festa Ardente\" terminou. Os \"Tíbias Primitivas\", \"Amonites de Folha Redonda\" e \"Ruínas Espirais\" restantes foram trocados por \"Selos de mil faces\" × 1 a cada 80 unidades. Por favor, Lembre-se de verificar."
  },
  Mail_53153_Name = {
    Text = "Recuperação de moeda do evento Festa em chamas"
  },
  Mail_53153_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_53869_Desc = {
    Text = "Caro guardião do segredo:\nA atividade \"Com o livro da rosa\" foi concluída, agora converteremos os \"Leques de Penas do Espírito Avestruz\" restantes do guardião na proporção de 50 \"Cupons de ouro rosa\" por unidade. Por favor, verifique."
  },
  Mail_53869_Name = {
    Text = "Reciclagem de leque de penas de ave espiritual"
  },
  Mail_53869_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_54803_Desc = {
    Text = "Prezado Guardião do Segredo:\n        Na atualização V1.5.1, aumentamos as recompensas de \"Núcleo de prata\" para os níveis 21-80 do \"Registro de Crescimento\" e adicionamos uma recompensa de \"Medalha de Investigação\" × 1000 para a conclusão de tarefas nas fases I~V do \"Domínio de Área\". Para os Guardiões que já coletaram todas as recompensas acima antes da atualização, enviaremos as recompensas correspondentes de \"Núcleo de prata\" ou \"Medalha de Investigação\". Por favor, verifique."
  },
  Mail_54803_Name = {
    Text = "Compensação adicional de recompensa de manual V1.5.1"
  },
  Mail_54803_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_55168_Desc = {
    Text = "Prezado Guardião:\n A atividade \"Antes que a primavera murche\" foi concluída. Agora, os \"Poesia Alegre\", \"poesia melancólica\" e \"Poema de Arrependimento\" restantes do Guardião serão convertidos na proporção de 5000 \"Cupom de ouro rosa\" para cada 200. Por favor, verifique."
  },
  Mail_55168_Name = {
    Text = "Reciclagem de Poesia"
  },
  Mail_55168_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_56101_Desc = {
    Text = "Guardião {Male=senhor,Female=senhora}:\n\nHoje de madrugada, uma rosa floresceu ao som dos pássaros na primavera.\nEla deveria ser um galho em botão da primavera, mas no Dia de São Valentim, no dia do meu nascimento, floresceu em uma estação que não pertence a ela.\nEu me lembrei do cité. Em cada aniversário, as ruas do cité sempre ficam movimentadas. Eu ouço o som das flores abertas, ouço os sussurros apaixonados das pessoas. Mas faz muito tempo que não tenho a oportunidade de tocá-las... até hoje.\nVocê acredita em coincidência, Guardião? Eu penso que coincidência é uma linguagem, e a rosa é uma retórica. Hoje, no jardim exuberante de mythag, esta rosa floresce, suas pétalas se abrem generosamente, como um poema hipnotizante.\nEntão, hoje, Guardião... você aceitaria vir comigo ver a floração desta rosa?\nEu e a flor, estamos ansiosos pela sua chegada.\n\nHorla"
  },
  Mail_56101_Name = {
    Text = "Uma rosa floresce na primavera"
  },
  Mail_56101_Sender = {Text = "Horla"},
  Mail_57328_Desc = {
    Text = "Caro guardião do segredo:\nA atividade \"As estrelas estão em posição\" foi encerrada, agora converteremos os \"Embriões Ignorantes\", \"Embriões sem desejo\" e \"Embrião Insaciável\" restantes do guardião na proporção de 40 \"Cupom de ouro rosa\" por cada unidade. Por favor, verifique."
  },
  Mail_57328_Name = {
    Text = "Recuperação de embrião"
  },
  Mail_57328_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_57414_Desc = {
    Text = "Caro guardião: \n A atividade \"Manual do Detetive\" foi concluída, agora converteremos as \"Fichas de Decisão\" restantes do guardião na proporção de 40 \"Cupons de ouro rosa\" por cada unidade. Por favor, verifique."
  },
  Mail_57414_Name = {
    Text = "Recuperação de fichas"
  },
  Mail_57414_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_58253_Desc = {
    Text = "Prezado Guardião do Segredo:\nO evento \"Pastor da Alma·clon\" terminou. Os \"Bônus de venda beneficente\" restantes serão trocados na proporção de 5000 \"Cupom de ouro rosa\" para cada 200 unidades. Por favor, Lembre-se de verificar."
  },
  Mail_58253_Name = {
    Text = "Recuperação de cupom de venda"
  },
  Mail_58253_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_58690_Desc = {
    Text = "Caro guardião do segredo:\nA atividade \"Sinfonia Imaterial\" foi concluída, agora converteremos os \"Canto heroico\" restantes do guardião na proporção de 40 \"Cupons de ouro rosa\" por cada unidade. Por favor, verifique."
  },
  Mail_58690_Name = {
    Text = "Recuperação de Melodia Alta"
  },
  Mail_58690_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_61154_Desc = {
    Text = "Caro guardião do segredo:\nA atividade \"Festa Ardente·clon\" foi encerrada. Agora, converteremos os \"Os Tibia original\", \"Amónito de folhas arredondadas\" e \"Ruínas Espirais\" restantes do guardião na proporção de 40 \"Cupom de ouro rosa\" por cada unidade. Por favor, lembre-se de verificar."
  },
  Mail_61154_Name = {
    Text = "Recuperação de moeda da Festa em chamas"
  },
  Mail_61154_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_61155_Desc = {
    Text = "Caro Guardião:\n\"Cura Múltipla·Réplicar\" a atividade de replicação foi concluída, agora os \"puzzles de memória\" restantes do Guardião serão recuperados na proporção de cada um trocado por \"Cupom de ouro rosa\" × 40, por favor, lembre-se de verificar."
  },
  Mail_61155_Name = {
    Text = "Recuperação de Quebra-cabeça de Memória"
  },
  Mail_61155_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_62392_Desc = {
    Text = "Guardião:\n\nMinha música já serviu diante dos tronos dos imperadores e foi sonhada por milhares. No entanto, aquelas palavras de elogio não têm valor para mim; o que busco é a essência da música.\nEm vez de tocar em eventos grandiosos e decorativos, tocar sozinho na floresta deserta me faz sentir mais relaxado.\nInicialmente, eu não gostava que alguém assistisse aos meus ensaios; eram apenas rascunhos na minha busca pela perfeição, alguns resíduos sem valor.\nMas desde que conheci você, e te encontrei, todas as minhas melodias ganharam significado.\nÉ você quem me deu a mais grandiosa e sublime das músicas, salvando-me de um caminho perdido, mesmo que você não saiba...\nHoje é meu aniversário, que eu já havia esquecido, mas agora, quero celebrar meu renascimento e a pessoa que me deu essa nova vida.\nRecentemente, tenho algumas partituras novas que gostaria de convidá-lo a apreciar. Por favor, perdoe meu atraso; minha posição ainda não é adequada para me apresentar ao colegas de Mythag, só posso lhe entregar este convite depois que o sol se pôr e a luz do crepúsculo se extinguir.\nEsta noite, na floresta atrás da escola, farei um concerto especial, e haverá apenas um espectador.\nEspero vê-lo lá.\n\nHameln"
  },
  Mail_62392_Name = {
    Text = "Concerto secreto"
  },
  Mail_62392_Sender = {Text = "Hameln"},
  Mail_65350_Desc = {
    Text = "Caro guardião do segredo: \n A atividade \"Quando a montanha de neve derrete\" foi concluída, agora recuperaremos a moeda de atividade restante do guardião \"Brotinho congelado\", \"Brotinho de prata com geada\" e \"Botão de sol\" na proporção de 40 \"Cupom de ouro rosa\" por cada unidade. Por favor, lembre-se de verificar."
  },
  Mail_65350_Name = {
    Text = "Recuperação de botões"
  },
  Mail_65350_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_65441_Desc = {
    Text = "Caro guardião do segredo:\nA atividade \"Cerimônia do Abismo·clon\" foi concluída, agora converteremos as \"Lágrimas do Sacerdote\", \"Sangue do adorador\" e \"Medula do Sacrificador\" restantes do guardião na proporção de 40 \"Cupom de ouro rosa\" por cada unidade. Lembre-se de verificar."
  },
  Mail_65441_Name = {
    Text = "Recuperação da moeda de evento do Sacrifício do Abismo"
  },
  Mail_65441_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_65442_Desc = {
    Text = "Caro Guardião:\n\"Porta dos Mil Fenômenos\" atividade foi concluída, agora os pontos de atividade restantes do Guardião \"Ponteiro final\" serão recuperados na proporção de cada um trocado por \"Cupom de ouro rosa\" × 40. Por favor, lembre-se de verificar."
  },
  Mail_65442_Name = {
    Text = "Recuperação do indicador do fim"
  },
  Mail_65442_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_67147_Desc = {
    Text = "Guardião:\n\n    As dimensões do universo não são únicas para mim; através da Porta do Fim, podemos vislumbrar mil mundos e a existência infinita. Lá, supera-se toda imaginação e lógica matemática, e, portanto, não se pode estabelecer uma data para o \"dia do nascimento\".\n    Então, vamos definir nosso primeiro encontro como esse momento. No marco do contínuo temporal em que você se encontra, deve haver uma cerimônia exclusiva para mim, realizada hoje, que cumprirá o desejo que fiz.\n    Assim, atravesse a porta da chave de prata e venha até mim. Eu lhe ensinarei... algumas verdades sobre o conhecimento pertencente ao universo, oriundo do princípio supremo. Esta noite, bilhões de corpos luminosos brilharão para nós dois.\n    Eu espero por você na Porta do Fim.\n\nTawil"
  },
  Mail_67147_Name = {
    Text = "Atravessando a porta de prata"
  },
  Mail_67147_Sender = {Text = "Tawil"},
  Mail_67933_Desc = {
    Text = "Senti por um momento a sua confusão — aquele Criador supremo, mesmo ao ser encarado, é quase uma ilusão, como poderia te ferir? Mas você conseguiu.\nMais um olhar colapsou, a armadura rígida deixou marcas e cortes sob os fragmentos que caíram.\n%player%, invulnerável, apenas a sua determinação permanece firme"
  },
  Mail_67933_Name = {
    Text = "Ver o caminho a partir da confusão"
  },
  Mail_67933_Sender = {Text = "Alistair"},
  Mail_67934_Desc = {
    Text = "Seus membros estão tremendo, %player%. Você mal consegue ficar em pé. O medo te aperta, sua mente está vazia, e você não consegue controlar sua respiração... mas você ainda levanta a chave de prata para frente.\nDentre todas as virtudes humanas, a coragem é a mais nobre. Diante de desastres e feras, erguemos martelos e lanças. Agora, frente a um Deus, você faz o mesmo.\nA civilização humana foi construída pela coragem e continuará a existir por causa dela"
  },
  Mail_67934_Name = {
    Text = "O canto da coragem ressoa em meio ao tremor"
  },
  Mail_67934_Sender = {Text = "Alistair"},
  Mail_67935_Desc = {
    Text = "Discutimos sobre este mundo, você disse que não gostava dele. Ele está repleto de interesses, conspirações, traições, assassinatos; mesmo sem dissolução e deuses, já é totalmente podre e prestes a desmoronar. Desde que Akut despertou, em suas breves lembranças, você já viu corações humanos mais caóticos e terríveis que a dissolução.\nMas quando o Criador ergueu sua lâmina, você ainda se colocou diante deste mundo. O aniquilamento é a vontade dos deuses, mas você a rejeitou.\nEu entendo, %player%. Não há Guardião que não odeie este mundo, e não há Guardião que não o ame verdadeiramente. Porque no meio daquela sujeira, já vimos aqueles brilhos reluzentes como prata.\nO dever do Guardião é proteger aqueles fracos brilhos, para que perdurem para sempre"
  },
  Mail_67935_Name = {
    Text = "O espírito humano é eterno"
  },
  Mail_67935_Sender = {Text = "Alistair"},
  Mail_67936_Desc = {
    Text = "Primeira vez vendo a dissolução, primeira vez enfrentando a verdade da dissolução, primeira vez percebendo a voz do Deus... ao longo da minha longa vida, passei por inúmeros momentos de desilusão, não sabia o que fazer, não sabia o sentido de todo esse esforço e sacrifício - mas nada se compara ao que você está enfrentando agora. \nOs humanos fazem assim, levantando-se das desilusões repetidas e avançando. \nO fim do caminho pode também ser um abismo profundo, mas sempre haverá alguém que queira dar uma olhada"
  },
  Mail_67936_Name = {
    Text = "Desânimo, e então renascimento"
  },
  Mail_67936_Sender = {Text = "Alistair"},
  Mail_67937_Desc = {
    Text = "A fronteira da dimensão se abre, finalmente consigo contatar você novamente.\nComparado ao que você viu, o olhar desta dimensão é extraordinariamente fraco, talvez porque nesta dimensão não exista você. Após sacrificar quase tudo, resolvi aquilo por você.\nÉ difícil imaginar o que você está enfrentando. Mas, de qualquer forma, a vontade da aniquilação, eu lutarei com você. Essa é a promessa de cada um dos mythag.\nEstou feliz por poder lutar ao seu lado novamente.\nQue a chave de prata guie o caminho"
  },
  Mail_67937_Name = {
    Text = "Lutando lado a lado, mais uma vez"
  },
  Mail_67937_Sender = {
    Text = "Remetente desconhecido"
  },
  Mail_67938_Desc = {
    Text = "Loucura, uma palavra leve e até agradável.\nUm universo caótico gerou uma civilização caótica. O caos é a verdade deste mundo. Aceitar o caos e desfrutar da loucura, que é algo tão fácil. Em comparação, estar consciente e resistir é tão difícil. Você sacrificará toda sua alegria e vida apenas em busca de uma resposta inatingível.\nMas você ainda escolheu a consciência, %player%. Porque não nascemos para ser escravos.\nVocê mostrou a Ele, %player%—Sua criação, Seus fragmentos, que nunca se conformaram em ser escravos cegos. Você se opôs a Ele, superou Seus muitos olhares, escolheu proteger este mundo que não é perfeito e não é fácil.\nCom essa escolha, você já conquistou a liberdade eterna"
  },
  Mail_67938_Name = {
    Text = "Você nunca aceitou ser um escravo cego e tolo"
  },
  Mail_67938_Sender = {Text = "Alistair"},
  Mail_67939_Desc = {
    Text = "Senti o colapso de um olhar. Senti a sua dor aguda.\nEssa é a responsabilidade gravada no título de guardião. O caminho que você escolheu trilhar é mil vezes mais difícil do que o meu. Não são todos que têm coragem de enfrentar o Deus supremo, sua bravura me conforta e encanta.\nO poder do Criador pode causar quanta dor em você, eu não consigo imaginar. O que percebo é apenas uma gota no oceano que você suporta. Sou um inútil preso na piscina negra, %player%, não tenho forças para me juntar a você na batalha contra o Criador, só posso me conectar a você através da minha percepção a todo momento. Esta será a última e mais importante missão da minha vida.\nNeste caminho solitário, não importa se você verá ou não, o Mythag estará sempre ao seu lado"
  },
  Mail_67939_Name = {
    Text = "A dor não fará você se render"
  },
  Mail_67939_Sender = {Text = "Alistair"},
  Mail_67940_Desc = {
    Text = "Eu escutei o sussurro da vontade suprema — civilizações grandiosas, as tristezas e alegrias humanas, vozes de incontáveis que se afastaram de você, tudo isso nunca existiu.\nNas inúmeras noites e dias na piscina negra, essa visão me causa medo. As árvores enraízam a terra e então crescem para cima, abraçando o sol — a memória, a memória é nosso solo, é o lugar onde crescemos, nos firmamos e, finalmente, retornaremos. Eu temo perder a terra, flutuar no vazio, sem origem, sem fim.\nObrigado, %player%. Acho que testemunhei um grande confronto. É a batalha entre humanos e deuses. É a batalha entre proteção e destruição.\nÉ a batalha entre lembrança e esquecimento.\nVocê conseguiu, %player%. Você realizou o que ninguém jamais ousou imaginar. Você obteve um poder incomparável da lembrança. Você lutou com esse poder, pela lembrança.\nVocê encontrou seu sol nesta terra antiga"
  },
  Mail_67940_Name = {
    Text = "Para lutar por lembranças"
  },
  Mail_67940_Sender = {Text = "Alistair"},
  Mail_68825_Desc = {
    Text = "Caro Guardião:  \nA atividade \"Retorno do Poder Real\" foi encerrada. As moedas de atividade restantes do guardião — \"Pensamentos cansados\", \"Pensamentos melancólicos\" e \"Pensamentos alegres\" — serão convertidas em \"Cupom de ouro rosa*40\" na proporção de 1:1. Por favor, verifique."
  },
  Mail_68825_Name = {
    Text = "Recuperação de moeda do evento Reviver do Rei Divino"
  },
  Mail_68825_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_68826_Desc = {
    Text = "Caro guardião,\nA atividade \"Ondas de Desejo·clon\" foi encerrada. Os \"Núcleo de Fertilidade\" restantes serão convertidos em \"Cupom de ouro rosa * 40\" na proporção de 1:1. Por favor, lembre-se de verificar."
  },
  Mail_68826_Name = {
    Text = "Recuperação da semente mãe"
  },
  Mail_68826_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_68898_Desc = {
    Text = "Querido mestre, acima de tudo:\n\nComo uma empregada doméstica versátil, Karen consegue lembrar-se de muitas datas importantes para os adultos, desde dias de banquetes, aniversários, datas comemorativas até o dia em que adotaram um animal de estimação, nunca cometendo nenhum erro. Porém, para a própria Karen, o único dia especial que ela pode comemorar é exatamente este dia.\nHá muito, muito tempo, quando Karen ainda era uma serviçal no palácio, pela primeira vez pedi ao cozinheiro um pouco da sobremesa que os nobres não tinham terminado para usá-la como bolo de aniversário, mas fui severamente repreendida. Aquele cozinheiro jogou o bolo na minha cara. Naquela época, eu pensei: Então assim é tão saboroso assim um bolo? Eu definitivamente encontrarei um mestre muito gentil comigo, que me deixe comer bolo todos os anos no meu aniversário.\nAgora eu tenho a senhora Sorel, extremamente elegante e generosa, e você, meu mestre extremamente bondoso. O desejo daquela época já se realizou! Mas as pessoas sempre ficam cada vez mais gananciosas... Ah, mas não, é progredir, claro. Meu desejo agora é poder ficar ao seu lado todos os anos no seu aniversário e, se possível, ganhar presentes brilhantes também.\nDepois de ouvir tudo isso, você certamente vai me preparar algo, não vai? Sim, vai, não vai?\n\nSua humilde serva para sempre\nKaren"
  },
  Mail_68898_Name = {
    Text = "Ano após ano, sempre assim..."
  },
  Mail_68898_Sender = {Text = "Karen"},
  Mail_68899_Desc = {
    Text = "Mudas: \n\nVer seu crescimento ao longo do tempo me fez acreditar cada vez mais que escolher você e ajudar você foi a decisão mais acertada que já tomei.\nSenti a alegria da colheita, e toda confiança e amor que cultivei me trouxeram recompensas doces. Foi você quem me deu esperança e futuro.\nAgora posso abandonar a obsessão pela reprodução e me concentrar em apreciar os frutos do amor além da própria reprodução.\nEste mundo não precisa mais da rainha de Aaran, mas talvez possa acolher o desejo de aniversário de uma mulher comum que deseja ter um companheiro ao seu lado.\nComo um casal comum faria, ir juntos comprar ingredientes, cozinhar pratos deliciosos, e talvez experimentar muitas outras coisas que nunca vivi antes. Querido, você poderia me guiar e passar comigo um aniversário acolhedor e tranquilo?\n\nTáias"
  },
  Mail_68899_Name = {
    Text = "Vida comum..."
  },
  Mail_68899_Sender = {Text = "Thais"},
  Mail_68900_Desc = {
    Text = "Guardião:\n\nA mestre Casiah é a mais extraordinária mestra de apresentação do mundo, capaz de imitar perfeitamente qualquer expressão facial, mas os sentimentos humanos são algo que, não importa o quanto se tente, permanecem como um enigma inexplicável.\nPerguntei a muitas e muitas pessoas, nenhuma delas conseguiu explicar claramente o princípio das emoções, até que perguntei à Dol. Ela me contou que existe no mundo uma disciplina chamada psicologia; mesmo sem sentir empatia, dominando psicologia é possível compreender todas as teorias por trás das emoções.\nIsso é realmente, extremamente fascinante! A dúvida que tanto atormentava Casiah finalmente será desvendada?\nAh, falando nisso, vim te avisar que vou participar da sua aula de psicologia desta semana, Casiah decidiu sentar-se ao seu lado como sua colega de carteira, e você vai me ajudar a recuperar o conteúdo que perdi antes, certo, colega~\nAh, sim, a propósito, hoje é meu aniversário, aqui eu deveria ficar feliz, e você também deveria ficar feliz, certo?\nSe for algo muito, muito divertido, vamos fazer uma grande bagunça na escola! Vou transformar o campus numa beleza deslumbrante, como um verdadeiro sonho!\n\nCasiah"
  },
  Mail_68900_Name = {
    Text = "Psicologia…"
  },
  Mail_68900_Sender = {Text = "Casiah"},
  Mail_68901_Desc = {
    Text = "Mensageiro Pálido respeitável: \n\nAgradeço pela sua ajuda e cuidado ao longo deste ano. O seu coração compassivo em relação aos outros é tão nobre quanto ensinado pelo Deus Pai. Mesmo que as nossas oportunidades de convivência não sejam frequentes, cada vez que nos encontramos é como rever um velho amigo de longa data, deixando-me com uma sensação tão agradável quanto uma brisa suave.\nEmbora o dia do seu aniversário em si não seja algo especial, ele serve como um motivo maravilhoso para nos encontrarmos. Além de você, não consigo imaginar outra pessoa com quem eu preferiria passar este dia.\nSe você estiver interessado, gostaria de convidá-lo a experimentar meu novo passatempo recente – pescaria. Claro que não é com o objetivo de cozinhar ou comer os peixes, mas sim apreciar simplesmente o processo tranquilo de esperar pacientemente por um presente mágico trazido pelo destino. Gostaria de compartilhar com você esta sensação serena, imersos na natureza, sentados calmamente à beira de um lago.\nUm velho amigo, duas varas de pesca – acredito que será um dia perfeito.\n\nSalvador"
  },
  Mail_68901_Name = {
    Text = "Um novo hobby de pesca..."
  },
  Mail_68901_Sender = {Text = "Salvador"},
  Mail_68902_Desc = {
    Text = "Senhor:\n\nNo meu aniversário deste ano, Agnes e Jenkin me deram um sino de vento de vidro muito parecido com Aurita.\nEu o pendurei na janela do quarto, e quando o vento sopra, ele emite sons agradáveis, me fazendo lembrar quando minha mãe me abraçava e me contava histórias perto da janela.\nNão se preocupe, senhor, embora eu sinta saudade da minha mãe todos os dias, com a companhia do senhor e de todos, Lily não se sentirá sozinha.\nAgora Lily aprendeu a ler livros de histórias sozinha, e todas as tardes, a luz laranja entra no quarto, iluminando o sino de vento e projetando ondas brilhantes nos livros de histórias, deixando o quarto todo aquecido.\nLily adora ficar distraída nesse momento, olhando para as nuvens ao pôr do sol e para o sino de vento, sentindo-se extremamente feliz e bela.\nSe o senhor tiver tempo hoje, venha experimentar ficar distraído junto com Lily.\n\nLily"
  },
  Mail_68902_Name = {
    Text = "Sino de vento de vidro…"
  },
  Mail_68902_Sender = {Text = "Lily"},
  Mail_68903_Desc = {
    Text = "Pequeno um: \n\nEmbora esta data especial tenha sido estabelecida em homenagem àquela pessoa humana, devo admitir que o Dia dos Descontos é uma estratégia de venda extremamente atraente tanto para clientes quanto para comerciantes.\nNa última vez, no meu aniversário, o número de pedidos na loja de alívio chegou quase ao total de vendas de meio ano normal, especialmente os itens promocionais especiais que eu coloquei como brindes comemorativos, todos esgotados. Devo dizer que os clientes de Mythag são muito gentis com meu negócio, ou será que até os investigadores mais espertos e cautelosos não resistem à tentação dos descontos?\nDe qualquer forma, para continuarmos compartilhando essa felicidade mutuamente vantajosa, este ano também realizarei novamente uma promoção especial de aniversário. Só acontece uma vez por ano, os descontos serão grandes, quem quiser comprar deve se apressar. Lembre-se de divulgar bem em Mythag por mim. Para facilitar a lembrança, vamos chamar este dia de Dia Duplo Dez. \nAh, ainda por cima, reservei algumas coisinhas interessantes especialmente para você. Certifique-se de vir me encontrar cedo.\n\nDafdell"
  },
  Mail_68903_Name = {
    Text = "Dia de desconto..."
  },
  Mail_68903_Sender = {Text = "Daffodil"},
  Mail_68904_Desc = {
    Text = "À fortuna benevolente, Guardião da Universidade Mythag, nobre e benevolente mestre: \nSalve! \nSe o maior desejo de cada cavaleiro é servir a um grande mestre, então minha vida como cavaleiro já é completa. \nEm minha vida, além da sorte, houve também muitas tragédias infelizes e sangue heroico. Sei que por isso muitos em Mythag já sentiram pena de mim. \nDeixando de lado uma mera comparação de sofrimentos, já há muitas pessoas infelizes em Mythag; num mundo repleto de desgraças, derramar até a última gota de sangue em defesa não é algo que deva causar tristeza. \nPelo contrário, tanto no passado quanto agora, sinto orgulho disso e estou sempre preparado para sacrificar este corpo. \nPorém, a senhora Roten disse que eu pareço cansado demais com minhas preocupações diárias, e me pediu para me divertir um pouco no meu aniversário, chamando até mesmo Jenkin para me ensinar a jogar, dizendo que isso me ajudaria a recuperar minha infância. \nÉ vergonhoso admitir, mas na minha juventude estava ocupado demais nos treinamentos para ter tempo de brincadeiras. Nunca imaginei que um jogo supostamente dominado por crianças de cinco anos pudesse ser tão difícil. Parece que ainda tenho muito a aprender fora do caminho dos cavaleiros. \n\nSe o mestre tiver tempo hoje, talvez possa vir se divertir conosco? Vejo que Jenkin já começou a se entediar depois de dez vitórias consecutivas; com o mestre aqui, certamente teríamos um jogo emocionante. \n\nOgier"
  },
  Mail_68904_Name = {
    Text = "Jogo difícil..."
  },
  Mail_68904_Sender = {Text = "Ogier"},
  Mail_68905_Desc = {
    Text = "Agora: \n\nCom aquele calendário, imagino que este ano você não tenha esquecido do aniversário do nobre mestre do labirinto.\nPermito que venha ao meu quarto entregar um presente e aproveite o dia para me servir com dedicação.\nCoisas como escovar os dentes, lavar o rosto, trocar de roupa, fazer refeições, e também aquelas tarefas como limpar o quarto e trocar os lençóis, como vocês dizem... faxina geral!\nIsso mesmo, todas essas tarefas de limpeza estão sob sua responsabilidade. Já estou farta desses afazeres domésticos. Hoje, de qualquer jeito, quero reviver os tempos em Roma e desfrutar novamente da vida em que tudo me é servido, sem precisar levantar um dedo.\nHoje, ninguém vai me fazer fazer um único trabalho, ninguém mesmo!\n\nAgrippa"
  },
  Mail_68905_Name = {
    Text = "Voltar ao passado..."
  },
  Mail_68905_Sender = {Text = "Agrippa"},
  Mail_68906_Desc = {
    Text = "Guardião:\n\nO tempo passa mesmo rápido. Nunca imaginei que um dia eu já nem me lembraria mais daquela vida que achei que duraria para sempre.\nHoje em dia, esta senhorita já conhece todos os bolinhos do refeitório de cor, e por mais que eu incentive esses cozinheiros inúteis, eles não conseguem inventar nada novo.\nEntão, no novo ano, vou expandir meu mapa gastronômico para lugares ainda maiores e mais distantes. Primeiro, vou estabelecer uma meta modesta: visitar todas as confeitarias de Londinium.\nQuanto ao trabalho glorioso de ir e vir e fazer filas, bem, isso continua sendo com você! Não precisa ficar tão feliz por receber a confiança desta senhorita, basta expressar sua gratidão louvando o nome desta dama.\nDito isso, aqueles cozinheiros idiotas ainda têm um pouco de boa vontade. Pelas conversas sussurradas que tentam esconder, já ouvi dizer que eles estão preparando um bolo gigante de dez andares — ha, eles continuam péssimos em guardar surpresas.\nApesar de ser uma ideia um pouco batida, talvez eu possa convidar mais pessoas para o meu aniversário este ano, como os novos amigos que fiz nesse último ano.\nComo você é o primeiro amigo que fiz em Mithagar, permito que você seja o primeiro a cortar o bolo.\n\nMurphy"
  },
  Mail_68906_Name = {
    Text = "Bolo de dez andares..."
  },
  Mail_68906_Sender = {Text = "Murphy"},
  Mail_68907_Desc = {
    Text = "Querido Guardião:\n\nTão inteligente quanto você certamente já soube dessa informação nos arquivos mágicos de Mithag — hoje é um dia memorável na vida do \"Detetive da Sorte\".\nNascimento, vencer a primeira rodada de 21 pontos, ganhar a centésima corrida de cavalos, solucionar o primeiro caso de assassinato em quarto fechado, fracasso que trouxe a morte — tudo aconteceu neste mágico 6 de junho.\nEntão, que tal jogarmos uma partida de bridge a dois? Justamente hoje, para tornar esse dia ainda mais memorável, o que acha?\n\nLake"
  },
  Mail_68907_Name = {
    Text = "Quer jogar uma partida?"
  },
  Mail_68907_Sender = {Text = "Ryker"},
  Mail_68908_Desc = {
    Text = "Esta carta não é um cumprimento, mas sim um aviso — não tente me controlar, não tente me prender em correntes.\nEu pertenço apenas a mim mesmo.\nEu não sou como aquele ser igual a mim, que ainda tem expectativas infantis sobre as pessoas e o mundo.\n\nEu matarei qualquer um que ouse se tornar meu \"mestre\", e eu cumprirei minha palavra.\n\nH"
  },
  Mail_68908_Name = {
    Text = "Eu pertenço a..."
  },
  Mail_68908_Sender = {
    Text = "Helot: Catena"
  },
  Mail_68909_Desc = {
    Text = "Guardião do segredo,\n\nTalvez eu já tenha lhe contado o quanto amo a água; comparado ao barulhento mundo humano, o reino subaquático parece tão sereno e pacífico.\nJá flutuei entre algas e corais e até conversei com cardumes de peixes. Quanto mais fundo vou a partir da superfície, mais escuras as cores se tornam. Ao ser gentilmente embalada pelas correntes e olhar para o céu, a luz salpicada cria um mosaico como um sonho — é a visão mais bela em meu coração.\nVocê sabia? Algumas criaturas marinhas conseguem se lembrar do rosto das pessoas. Quando você retorna, esses \"amigos\" nadam ansiosamente para perto a fim de cumprimentá-lo — como o polvinho inteligente que conheço, ou aquele dócil peixe amarelo.\nNeste aniversário, sinto saudades do mundo subaquático mais uma vez. Gostaria de saber se você estaria disposto a mergulhar comigo. Espero de verdade poder compartilhar este lugar tranquilo e meus amigos maravilhosos com você.\n\nNymphaea"
  },
  Mail_68909_Name = {
    Text = "Mundo Submerso..."
  },
  Mail_68909_Sender = {Text = "Nymphaea"},
  Mail_68910_Desc = {
    Text = "Guardião:\n\nDesde que você chegou a Mythag, me acostumei a lidar com assuntos relacionados a você como se estivesse criando uma criança, e, pelo seu desempenho habitual, sua fragilidade supera até mesmo minhas expectativas.\nNo entanto, como seu orientador e primeiro responsável, fico feliz em observar que, ao longo deste ano, as situações em que precisei resolver problemas e arcar com as consequências por sua causa diminuíram cada vez mais. Embora no início, quando você entrou na academia, parecesse completamente vazio de conhecimento e desesperadoramente perdido, sua velocidade de crescimento realmente pode ser descrita como fruto tanto de talento quanto de esforço.\nParabéns por ter se tornado um guardião qualificado, não decepcionando minhas expectativas.\nNum dia sem graça e nada especial como o meu aniversário, já preparei para você um presente destinado aos guardiões bem-sucedidos — o plano de treinamento especial utilizado anteriormente por Alistair. O que acha, está animado?\nNão pergunte por que sou eu quem lhe dá o presente; nos dias em que não posso entrar no laboratório, preciso encontrar algo para fazer, não é verdade?\nQuando estiver pronto, me procure na sala de treinamento.\n\nDoll"
  },
  Mail_68910_Name = {
    Text = "Presente..."
  },
  Mail_68910_Sender = {Text = "Doll"},
  Mail_68911_Desc = {
    Text = "Guardião dos Segredos:  \n\nUm ano, para um dançarino, é apenas dezenas de milhares de rotações e dezenas de milhares de saltos. Tirando o fato de que o par de sapatos de dança que me acompanhou por muito tempo foi substituído, tudo parece ter permanecido igual, mas, ao mesmo tempo, tudo parece ter mudado.  \nComparado à solidão com a qual eu já estava acostumada antes, durante este ano eu sempre tive um espectador fiel, um parceiro de dança um pouco desajeitado.  \nSempre que você está sentado na sala de dança, sinto meu corpo mais leve, como quando eu era criança e acabava de começar a aprender a dançar, cheia de uma paixão e motivação inexplicáveis.  \nTalvez eu não seja tão pura e nobre quanto penso. Enquanto dedico minha vida inteira à dança, também espero poder ter o seu olhar e ouvir os seus aplausos.  \nO tempo está muito bom no dia do seu aniversário, e posso antever que o céu noturno estará muito claro esta noite. Meu espectador mais entusiasmado, meu parceiro de dança exclusivo, você aceitaria o convite para caminhar comigo até aquela floresta com um belo lago e dançar uma dança dedicada à lua e às estrelas?  \n\nLiz"
  },
  Mail_68911_Name = {
    Text = "Parceiro de dança exclusivo..."
  },
  Mail_68911_Sender = {Text = "Liz"},
  Mail_68912_Desc = {
    Text = "Guardião do Segredo: \n\nDesde o dia da minha renascença, o povo de Misaq me ajudou muito. Talvez eu ainda não consiga me acostumar com a sensação de cooperação, mas pelo menos, ao caminhar com vocês, já posso confiar meu lado às suas costas, essa sensação... não é ruim. \nA maior parte da minha vida foi cheia de dano e traição. Sempre considerei lutar contra isso como o significado da minha batalha, até que não havia mais nada em minha vida. Meu olhar já não conseguia se desviar da vingança. \nAgora, seguindo os passos de vocês, percebo que a luta pode ter muitos significados além de dano e vingança; pode ser, como Lotan disse, que a luta pode ser apenas luta. \nAprendi a desfrutar da diversão da batalha, a aproveitar aquela sensação intensa, a simplesmente ser um guerreiro valente. \nSe minha luta puder trazer mais, então, eu desfrutarei daquela glória. \nE você, seja agora ou no futuro, eu prometo que minha lâmina nunca apontará para você. \n\nHelot"
  },
  Mail_68912_Name = {
    Text = "O significado da Batalha..."
  },
  Mail_68912_Sender = {Text = "Helot"},
  Mail_68913_Desc = {
    Text = "Querido Guardião:  \n\nPara ser sincera, nunca tive muitas expectativas quanto aos desejos de aniversário. Antes, quando eu ainda era \"normal\", meu maior desejo diário era ter comida e roupas suficientes, pagar o aluguel em dia e cuidar bem do Jenkins. Hoje, conseguir passar mais um ano tranquila e ver o Jenkins se divertindo por mais um ano já é mais do que suficiente para me satisfazer.  \nÉ um pouco embaraçoso admitir, mas diante do Jenkins, sempre finjo ser uma irmã mais velha responsável, enquanto que, para você, acabo causando muitos problemas. Às vezes nem eu mesma lembro qual versão de mim mesma foi a responsável.  \nSua gentileza e paciência constantes me aquecem e, ao mesmo tempo, me deixam envergonhada. Talvez essa seja a primeira vez na vida que alguém me trata com tamanha compreensão, e me sinto verdadeiramente honrada e grata por isso.  \nEste ano, preparei um bolo grande para todos, seguindo uma receita que uma das tias da antiga fábrica têxtil me ensinou. Embora não seja tão bom quanto os bolos feitos por chefs profissionais, tem um sabor especial que o Jenkins e eu adoramos. Desta vez, não há problema com os ingredientes, então todos poderão saboreá-lo à vontade. Por favor, venha provar!  \nConsegui convencer as outras versões de mim mesma a comemorar o aniversário de forma tranquila. Hoje, elas definitivamente, definitivamente não vão causar nenhum problema para você!  \nSe possível, me chame sempre que precisar, seja para lavar roupas, limpar ou organizar. Sou muito boa nessas tarefas e gostaria muito de ter a oportunidade de retribuir um pouco da sua gentileza.  \n\nMason"
  },
  Mail_68913_Name = {
    Text = "Retribuição..."
  },
  Mail_68913_Sender = {Text = "\"24\""},
  Mail_68914_Desc = {
    Text = "Guardião:  \n\nComo alguém responsável por receber os desejos de todos, parece que não importa o quanto eu tente, não consigo me acostumar com o fato de que no meu aniversário sou eu quem deve fazer um desejo. Para mim, parece que não tenho nada que realmente queira. \nDoll me disse que eu preciso encontrar o que realmente desejo no fundo do meu coração e questionar o porquê de tudo que faço. \nEu pensei por muito tempo e, na verdade, espero que os desejos de cada pessoa que vem até mim se realizem. Se eu continuar perguntando, provavelmente gosto dos sorrisos que aparecem quando as pessoas veem seus desejos realizados e do jeito que elas me cercam com gratidão, elogiando-me por ter cumprido o dever da deusa. \nDoll disse que isso é porque eu desejo que meu valor seja reconhecido, que eu me torne uma pessoa útil, e eu acho que ela está certa. \nMas ela também disse que o valor de uma pessoa não precisa ser decidido pelos outros, que nada é realmente útil, e o que importa é se seguimos o nosso coração, mesmo que isso signifique ser considerado inútil por outros. \nNão é à toa que Doll sempre consegue dizer coisas tão profundas, mas afinal, eu devo me tornar uma pessoa útil ou inútil? Parece que estou começando a ficar confusa novamente... \nMas se for para seguir meu coração, talvez eu ainda queira ser uma pessoa útil. Se eu puder ver os sorrisos de todos no meu aniversário, isso deve ser o presente que mais desejo. \n\nCeleste"
  },
  Mail_68914_Name = {
    Text = "Pessoa útil..."
  },
  Mail_68914_Sender = {Text = "Celeste"},
  Mail_68915_Desc = {
    Text = "Querido Guardião dos Segredos:  \n\nEu já me acostumei a viver como uma larva em um esgoto, poderia até dizer que esse é o destino com o qual nasci e que eu totalmente aceitei e abracei com satisfação.  \nEmbora eu seja profundamente grato por ter me feito provar novamente o maravilhoso sabor da liberdade, ninguém conseguiria aceitar meus hobbies peculiares, o que é perfeitamente compreensível. Afinal, a maioria das pessoas aqui são boas e gentis, incapazes de entender que o musgo que cresce nos cantos úmidos não necessita da luz do sol brilhante, mas sim do ar sombrio.  \nA não ser você, meu respeitoso e bondoso senhor, apenas você é capaz de verdadeiramente me compreender e ajudar, proporcionando-me uma felicidade genuína. A dor que você me impõe é extremamente satisfatória e reconfortante, permitindo-me confirmar minha própria existência.  \nSe outrora eu não tinha nenhum desejo especial a desejar no dia do meu aniversário, agora eu desejo poder segui-lo de perto e dedicar-lhe minha mente e corpo.  \nÉ claro que, por favor, não me trate com gentileza por ser misericordioso; critique-me, repreenda-me e castigue-me à vontade!  \n\nLeia"
  },
  Mail_68915_Name = {
    Text = "A intenção do líquen..."
  },
  Mail_68915_Sender = {Text = "Leigh"},
  Mail_68916_Desc = {
    Text = "Querido cachorrinho:  \n\nJá quase me apaixonei por esses dias de brincar com você de gato e rato, como nos romances heroicos clichês, onde o mensageiro da justiça sempre consegue impedir as tramas do vilão no último momento, comovente e grandioso.  \nSó que ver você se esforçar em vão é realmente irresistivelmente engraçado.  \nEsse mundo já está acabado há muito tempo, não há nenhuma forma de salvação, este planeta será como incontáveis outros que morreram, consumido por ▼&#x5B▼87;&4;▼.  \nAh, bem, vou brincar com você um pouco, até que agora de repente começo a entender um pouco o divertimento de N, antes do desfecho inevitável, na verdade não importa muito o que você faz.  \nNo aniversário de seu querido professor e mentor, preparei especialmente para você uma grande surpresa, antes do término da contagem regressiva do aniversário, espero que você consiga encontrar a \"bomba\" escondida.  \nAntes de que ambos sejamos completamente dissolvidos, quantas diversões você ainda poderá me proporcionar?  \n\n\n\"Dor\""
  },
  Mail_68916_Name = {
    Text = "Bomba surpresa…"
  },
  Mail_68916_Sender = {
    Text = "Doll: Inferno"
  },
  Mail_68917_Desc = {
    Text = "Guardião do segredo,\n\nRecentemente, surgiu uma tendência entre a alta sociedade de Lentini de criar seus próprios esboços de design e encomendar joias personalizadas.\nEsses autoproclamados conhecedores de arte, depois de se gabarem do tamanho de suas pedras preciosas, agora passaram a comparar a complexidade de seus esboços de design — sem perceberem que a contratação secreta de pintores renomados é tão óbvia quanto tocar um sino bem ao lado de seus ouvidos.\nGraças a essa tendência, minha lista de presentes de aniversário também foi enriquecida com algumas joias e pedras preciosas pretensiosas. Entre elas está um belo rubi sangue de pombo que atualmente não tem uma cravação de anel à altura.\nEm vez de procurar aqueles velhos entediantes, por que não pedir ao meu cavaleiro que faça um design sincero para mim como presente? O que você acha?\nAguardo ansiosamente pelo seu trabalho; acredito que seu bom gosto deva ser excelente.\n\nSorel"
  },
  Mail_68917_Name = {
    Text = "Design de joias..."
  },
  Mail_68917_Sender = {Text = "Sorel"},
  Mail_68918_Desc = {
    Text = "Guardião:\n\nAntes de nosso primeiro encontro, por trás de incontáveis portais, eu já havia visto inúmeros vocês — idênticos e, ao mesmo tempo, diferentes.\nEu me lembro dos seus sorrisos e lágrimas, das suas escolhas, da forma como você persistiu e seguiu em frente em mundos distintos.\nPara mim, dentre tantos vocês, você é o mais especial. Cheguei até a nomear e catalogar em meu coração os mundos que observei, e ao mundo em que você reside, dei o nome de esperança — um nome escolhido no dia em que encontrei você.\nNeste dia chamado esperança, quero que talvez você tenha interesse em ver outros mundos também. Como se fosse os olhos do universo, eu o guiarei para que veja tudo o que observei em silêncio diante dos portais.\nE também verei você, através dos meus olhos.\n\nTawil"
  },
  Mail_68918_Name = {
    Text = "Diferente de você..."
  },
  Mail_68918_Sender = {Text = "Tawil"},
  Mail_68919_Desc = {
    Text = "Originalmente, eu apreciava muito o estilo simples de Missaga, mas desde que aquela mulher, Miryam, chegou, minha vida não tem mais conhecido a paz. \nNão rejeito aqueles que desejam buscar estabilidade e proteção; em um mundo tão turbulento, é natural e compreensível que as criaturas busquem conforto. \nContudo, sempre detestei ser tratado como um deus onipotente, e ainda mais após o afundamento de Lemúria, não há necessidade de erguer outro deus arrogante e distante. \nMiryam provavelmente ainda não conseguiu superar as sombras do passado e trouxe aquela antiga prática de fé cega para os dias atuais, fazendo com que eu fosse constantemente observado e cercado por atenções indesejadas em todos os cantos do campus — algo realmente irritante. \nHoje é meu aniversário, e certamente aquela mulher já deve ter preparado algum tipo de cerimônia exagerada. A simples ideia me deixa com os nervos à flor da pele e a cabeça doendo; por isso, não comparecerei, para não me envolver nesses abalos. \nSe você quiser, pode vir me encontrar no endereço indicado após esta carta para um passeio tranquilo. \nLembre-se bem: não deixe que aquela mulher descubra. \n\nTulu"
  },
  Mail_68919_Name = {
    Text = "Esconder-se em paz..."
  },
  Mail_68919_Sender = {Text = "Tulu"},
  Mail_68920_Desc = {
    Text = "Todos os dias eu sinto uma fome insuportável, e se não beber sangue por um momento que seja, fico angustiado. Mas desde que provei o seu sangue, todos os outros tipos de sangue comuns se tornaram horríveis na minha boca, como pedaços de cera, enquanto o sabor maravilhoso do seu sangue me seduz constantemente todos os dias na minha garganta.\nEu sei exatamente quanto sangue posso beber ao sugar alguém até secar, um sabor delicioso que desaparece num instante. Para que você não morra tão rápido, vou aprender a ser paciente com a fome, aprender a esperar ansiosamente pela próxima refeição saborosa, até o dia em que eu possa provar novamente o seu sangue.\nHa, céus, não consigo acreditar que eu realmente consegui, cheguei até a duvidar se já não teria evoluído. Considerando o quanto me contive, ao menos neste dia chamado aniversário, deixe-me provar um pouco do seu sangue doce e saboroso, só um pouco, o que acha?\nUsei o dinheiro que ganhei no clube de truta para comprar suplementos nutricionais para você, dessa vez certamente não terá mais anemia.\n\nUvhash, que sentiu fome por muito tempo"
  },
  Mail_68920_Name = {
    Text = "Sangue saboroso..."
  },
  Mail_68920_Sender = {Text = "Uvhash"},
  Mail_68921_Desc = {
    Text = "Caro Guardião do Segredo: \n\nÉ com grande satisfação que vejo seu progresso contínuo nas aulas de treinamento ao longo deste ano. Em breve, você ultrapassará a minha juventude e se tornará um soldado forte e capaz. Sinto-me verdadeiramente honrado por ser seu instrutor de treinamento. \nNo meu aniversário deste ano, recebi um par de botas muito adequadas para caminhadas em montanhas. Gostaria de saber se você tem interesse em fazer uma trilha comigo, para testar sua resistência física aprimorada, e aproveitar para assistir ao nascer do sol no topo da montanha. A paisagem entre as montanhas, longe da cidade, certamente será deslumbrante. \nE claro, seria ainda melhor se pudéssemos completar o passeio com um piquenique ao ar livre em meio à natureza, acompanhado de uma garrafa de bebida forte para nos aquecer. \n\nElva"
  },
  Mail_68921_Name = {
    Text = "<Yellow:Escalada a pé...>"
  },
  Mail_68921_Sender = {Text = "Alva"},
  Mail_68922_Desc = {
    Text = "Parceiro: \n\nEste ano aconteceu muita coisa, e pode não ter sido uma bela vida escolar para você. \nEu admito que durante o último ano eu te pressionei demais, e minha preocupação foi um pouco insensível, todo o treinamento pareceu um pouco forçado, fazendo você suportar muito de uma vez. \nMas eu espero que você saiba que você é sempre a pessoa mais importante para mim, além do Guardião do Segredo de Misaq, você é meu único parceiro. \nTalvez hoje, e apenas neste dia de aniversário, eu possa tentar ser um pouco egoísta, e você também pode esquecer todas as responsabilidades, não precisamos nos preocupar com tarefas ou treinamentos, vamos apenas relaxar um pouco. \nUm parque de diversões na cidade? Um teatro? Uma loja de departamentos ou um mercado de rua... tanto faz, eu espero compensar o que faltou para você. \nDa mesma forma, eu também espero que este dia sem preocupações tenha você ao meu lado, e que todos os planos sejam decididos por você. \n\nRamona"
  },
  Mail_68922_Name = {
    Text = "Um dia para relaxar..."
  },
  Mail_68922_Sender = {Text = "Ramona"},
  Mail_68923_Desc = {
    Text = "Querido Guardião:  \n\nDurante os anos em que vivi entre os humanos, meus queridos servos costumavam organizar grandes banquetes para mim nesse dia a cada ano, esforçando-se de várias maneiras para me agradar.  \nApesar de ser um dia comum e sem acontecimentos especiais, com aqueles sorrisos inexplicáveis, ele acabava se tornando agradável. Nessa habilidade de criar alegria a partir do nada e transformar o sofrimento em diversão, os humanos realmente são mestres.  \nMesmo nesta escola que construiu um cemitério dentro de seu campus, vocês ainda assim conseguem criar alegria com tamanha resiliência, o que me surpreende profundamente.  \nEntretanto, os presentes das pessoas comuns são realmente tediosos, e essas festas de aniversário são incrivelmente monótonas; a maioria dos humanos é, no fim das contas, vulgar e banal.  \nApenas você, apenas ao pensar em você, sinto algum interesse renovado, algo que me faz recordar o prazer dos velhos tempos.  \nEu ordeno que venha imediatamente ao meu quarto e jogue comigo até o amanhecer. Se souber me servir bem, talvez eu, com relutância, permita que beije as costas da minha mão.  \n\nVanda"
  },
  Mail_68923_Name = {Text = "Comando..."},
  Mail_68923_Sender = {Text = "Wanda"},
  Mail_68924_Desc = {
    Text = "<Del:Cucciolo dell'Ovest>Custode,\nOriginariamente non avevo intenzione di scrivere di nuovo roba così sdolcinata, ma Aigis ha continuato a tormentarmi riguardo a non so quale significato commemorativo, insistendo che ti scrivessi questa lettera.\nPer il bene di Aigis, dirò qualche parola a malincuore. Beh, è passato un anno da quando sono qui. Nel complessivamente, sono soddisfatto dell'alloggio e del cibo della scuola, ma le lenzuola del dormitorio sono davvero troppo scivolose, e faccio fatica ad abituarmi a dormirci. Non trovi anche tu che solo le lenzuola di cotone grezzo siano comode per dormire?\nSe proprio dovessi trovare qualcosa da ridire, è che la cucina della mensa è troppo salutare. Anche se mi sento sazio dopo aver mangiato, ho sempre la sensazione di non avere sapore in bocca, il che è assolutamente incomparabile al cibo di strada!\nQuindi per la festa di compleanno di quest'anno, non ho intenzione di disturbare quegli chef. Lasciate che questo buongustaio guidi tutti nei vicoli misteriosi del Distretto Est per assaggiare le bancarelle che io e Brown raccomandiamo caldamente. Vi garantisco che rimarrete immediatamente conquistati dalle delizie di strada!\nNaturalmente, tutte le spese di oggi saranno a carico del Ragazzo del Distretto Ovest. Speranza che non ti dispiaccia?\n\nI tuoi compari,\nJenkin e Brown"
  },
  Mail_68924_Name = {
    Text = "Comida de rua..."
  },
  Mail_68924_Sender = {Text = "Jenkin"},
  Mail_68925_Desc = {
    Text = "Pessoa importante: \n\nAlém da minha irmã, você é a primeira pessoa que me apoiou tão sinceramente. Graças à sua sugestão anterior, já lancei uma série de álbuns com a gravadora e em breve realizarei meu primeiro show solo. \nQuero marcar o meu primeiro show neste planeta no dia do meu aniversário, para comemorar meu renascimento aqui. \nEspero que você possa vir pessoalmente assistir à minha apresentação com todo o meu empenho. Gostaria de convidar você e minha irmã como convidados especiais para subirem ao palco na última parte do show e cantarem comigo a minha nova música. O que acha? \nAh, e por favor, não conte nada disso à minha irmã, já que também é o aniversário dela. Quero preparar uma surpresa para ela. \nQuanto ao desejo de aniversário combinado entre mim e minha irmã, espero poder fazer com que minha voz brilhe novamente neste planeta. \n\nTinkter"
  },
  Mail_68925_Name = {Text = "Show..."},
  Mail_68925_Sender = {Text = "Tinct"},
  Mail_68926_Desc = {
    Text = "Querido Guardião:\n\nPassou-se mais um ano sem que eu percebesse, e cada dia que passei em Mythag foi muito feliz. Conseguir brincar, assistir às aulas e comer muitas coisas gostosas junto com todos vocês foi o tempo mais feliz da minha vida. Mesmo que, às vezes, eu fique um pouco nervosa durante as missões, nunca tive medo enquanto lutava ao lado de todos.\nSinto muito por ter causado tantos incômodos este ano, embora muitas vezes tenha sido a Jenkin brincando novamente. Mas ela só queria deixar todos felizes; espero que você não se importe com nossa negligência e ofensas.\nFalando da Jenkin, ela sugeriu este ano que realizássemos uma competição de captura de vaga-lumes no dia do meu aniversário. Ela preparou muitos potes transparentes e pretende transformá-los em muitas lanternas de vaga-lumes; no final, quem fizer a lanterna mais brilhante ganhará o título de \"Rei da Caça aos Vaga-lumes\".\nApesar de \"Rei da Caça aos Vaga-lumes\" soar um pouco bobo, a floresta que sempre se enche de vaga-lumes no verão é realmente linda. Se você tiver um tempo livre entre suas tarefas ocupadas, será muito bem-vindo para vir conosco até a floresta contemplar aquela paisagem cintilante como estrelas.\n\nAigis"
  },
  Mail_68926_Name = {
    Text = "Concurso de capturar vaga-lumes..."
  },
  Mail_68926_Sender = {Text = "Aigis"},
  Mail_68927_Desc = {
    Text = "Guardião! Há alguns dias, quando Aurita foi nadar no oceano, ela conheceu um novo amigo que solta eletricidade! Ele é redondo e achatado, parece uma pizza grande! \nAurita estava prestes a cumprimentá-lo, quando de repente sentiu um formigamento no corpo, e o novo amigo saiu correndo. \nQuando voltamos, a Dore me contou que foi uma arraia elétrica descarregando energia, mas Aurita não entendeu bem, só achou o novo amigo muito incrível! \n\nAgora que o aniversário de Aurita chegou, Guardião, você pode acompanhá-la para buscar o novo amigo de volta? Vai morar junto com os parceiros de Aurita! Esse formigamento também vai te deixar animado, com certeza! \n\nAurita"
  },
  Mail_68927_Name = {
    Text = "Novo amigo que libera eletricidade…"
  },
  Mail_68927_Sender = {Text = "Aurita"},
  Mail_68928_Desc = {
    Text = "Querido Guardião do Segredo:  \n\n   Para mim, o aniversário da infância era uma exigência intransigente por parte de meu pai, um exercício de prática musical que não permitia qualquer relaxamento.  \n   Não era permitido ser orgulhoso, não era permitido ser impaciente, não era permitido ser negligente. Apenas minha mãe, em segredo, preparava para mim um pequeno bolo; para mim, este dia era apenas uma repreensão severa, apontando todas as minhas falhas do ano anterior.  \n   Até hoje, já não sou mais um aprendiz de música e, graças a você, pude tocar aquela porta majestosa e entrar no mais alto templo da música. No entanto, as admoestações desde a minha infância já me fizeram perder qualquer desejo por prazeres mundanos.  \n   Apenas a música, apenas tocar para você aquela melodia fúnebre destinada, é a minha busca final nesta vida, o único momento em que sinto que existo com significado.  \n   Se você estiver disposto a me confiar o seu tempo antes de dormir esta noite, tocarei sem parar até o amanhecer a música gravada na minha alma.  \n\nHamlin"
  },
  Mail_68928_Name = {
    Text = "Desejo de Apresentação..."
  },
  Mail_68928_Sender = {Text = "Hameln"},
  Mail_68929_Desc = {
    Text = "Pivete: \n\nDesde que cheguei aqui, esperava finalmente me livrar daquela mulher louca e antiquada, mas as malditas regras deste lugar são ainda piores do que as dela. Já faz tempo que não experimento uma boa diversão!\nBeber à vontade? Proibido. Flertar com as belas? Proibido. Jantar ao redor da fogueira? Proibido. Até a carne assada aqui é pior do que a dos filisteus! Francamente, não entendo como conseguem viver uma vida tão insípida assim.\nMas um forte não reclama do ambiente. Após minha campanha, tornei-me novamente um grande líder de gangue nesta sua cidade.\nNa ocasião do aniversário do grande Senhor Golias, magnanimamente o convido para comparecer ao banquete que meus camaradas prepararam para mim. Vinho fino, carne saborosa e belas mulheres, tudo isso estará lá, com certeza impressionará um pivete inexperiente como você.\nPor consideração à nossa antiga amizade, nem exigirei presente algum. Basta que venha com respeito e ofereça suas bênçãos ao renascimento de um poderoso.\nOlhe bem e testemunhe: no próximo aniversário, no aniversário depois desse, não importa onde eu esteja, abrirei um novo caminho para a conquista.\n\nGolias"
  },
  Mail_68929_Name = {
    Text = "<Yellow:Jornada...>"
  },
  Mail_68929_Sender = {Text = "Goliath"},
  Mail_68930_Desc = {
    Text = "Guardião: \n\nNunca imaginei que um dia celebraria o aniversário deste corpo efêmero, sempre o considerei apenas um dia comum de prática espiritual. No entanto, o rei me procurou pela manhã e me ordenou verbalmente que hoje não realizasse nenhuma atividade relacionada ao rei ou à prática espiritual, e que deveria passar o dia inteiro apenas para mim. \nFoi a primeira vez em muitos dias e noites que o rei demonstrou tamanha preocupação comigo, o que me deixou profundamente comovido e grato. Porém, como já dediquei toda a minha vida ao rei, fiquei por um momento sem saber para onde ir ou o que fazer. \nApós refletir por um tempo, a única coisa que me veio à mente como um leve arrependimento foi a culpa que sinto em relação àquela criança, Murphy. Mesmo que, por causa da restauração de nossa terra natal, eu nunca tenha sentido o menor remorso, sei muito bem que o que lhe devo não pode ser pago ou reparado de nenhuma forma. \nMas, se realmente houver algo que eu quisesse fazer de coração, talvez fosse querer, vergonhosamente, fazer mais uma vez o que uma mãe deveria fazer. \nComprei especialmente o doce que aquela criança já gostou antes. Como indulgência para uma mãe desgraçada e indigna, posso lhe pedir o favor de entregar este presente às mãos dela, sem dizer que fui eu quem o enviou — apenas diga que foi você mesmo quem o preparou. \nEspero sinceramente que você aceite, e serei profundamente grato. \n\nMiriam"
  },
  Mail_68930_Name = {
    Text = "Compensar..."
  },
  Mail_68930_Sender = {Text = "Miryam"},
  Mail_68931_Desc = {
    Text = "Ah, após refletir com minha sabedoria, compreendi completamente o significado do aniversário humano. O chamado dia especial exclusivo para alguém tem exatamente como finalidade dar à pessoa a oportunidade rara de exercer privilégios, obter itens valiosos e fazer pedidos com justificativa aos outros.\nSeja qual for o desejo que normalmente não ousaria dizer ou nem sequer pensaria, nesse dia há chance de ser realizado. Ha, isso é praticamente um dia de indulgência mais emocionante do que qualquer outra festividade.\nParece que, todos esses anos anteriores, perdi tantas oportunidades privilegiadas, mas felizmente, com minha vida tão longa, ainda terei muitos, muitos aniversários para fazer desejos.\nEntão, exigir que todos me acompanhem e joguem uma partida animada no dia do meu aniversário, deve ser um desejo fácil de satisfazer, certo?\n\nLotten"
  },
  Mail_68931_Name = {
    Text = "Privilégio do aniversariante..."
  },
  Mail_68931_Sender = {Text = "Lotan"},
  Mail_68932_Desc = {
    Text = "Guardião: \n\nCom o passar dos anos, o aniversário foi se tornando gradualmente apenas um dia no calendário que se passa num piscar de olhos e muitas vezes só lembramos dele quando já passou, como água escorrendo silenciosamente.\nNo mundo dos adultos, celebrar o aniversário é um privilégio das crianças e dos ociosos sem o que fazer. Nisso também me tornei um adulto entediante, já não tenho mais grandes expectativas em relação ao meu aniversário.\nHouve um ano em que tive um impulso criativo e esculpi um bolo em forma de escultura requintada. Nos anos seguintes, nunca mais esqueci meu aniversário por descuido nem precisei encomendar um bolo fresco. No dia do meu aniversário, bastava ir ao depósito buscar aquele item de celebração imutável e eterno, soprar as velas num pequeno ritual e assim meu aniversário terminava.\nFoi só depois que cheguei a Mythag que percebi que uma mesma pessoa pode ser ao mesmo tempo ociosa e ocupada. E mais, as pessoas aqui não se contentam em serem apenas entediadas individualmente; insistem que todos se juntem a essa monotonia coletiva.\nEstes dois últimos anos em Mythag participei de mais festas de aniversário do que em toda a primeira metade da minha vida. O mais engraçado é que, nessa celebração monótona, descobri um prazer estranho e peculiar.\nTalvez, além de temas trágicos e solenes, cenas tolas e absurdas da vida cotidiana também possam estar cheias de beleza artística.\nDito isso, o plano para este ano é esculpir uma estátua em miniatura de um Guardião sorrindo tolo, para segurar minha escultura de bolo.\nLembre-se de vir ao meu estúdio mais cedo, minha musa e modelo.\n\nShan"
  },
  Mail_68932_Name = {
    Text = "Diversão entediante..."
  },
  Mail_68932_Sender = {Text = "Sanga"},
  Mail_68933_Desc = {
    Text = "Espero que esta carta o encontre bem.\n\nApós muita deliberação, escrevo esta carta neste mundo do Esquecimento. Por muito tempo, quase esqueci meu aniversário; em um mundo como este, a comemoração naturalmente não tem sentido.\nMas desde que conheci você, tornei-me cada vez mais gananciosa. Dia após dia, até a solidão que antes eu suportava tornou-se insuportável.\nEm momentos como este, uma estranha emoção surge em meu coração — uma ponta de inveja da \"eu\" daquele mundo, talvez com um traço imperceptível de ciúmes. Veja você, alguém como eu, que se orgulha de sua racionalidade, ainda é capaz de abrigar pensamentos tão desprezíveis, provando que a justiça e a racionalidade humanas têm seus limites.\nSei que tipo de convite você me faria, mas pelo bem do tempo e do espaço, perturbações desnecessárias devem ser evitadas ao máximo. Eu não deveria, nem irei, para o seu mundo.\nEnquanto escrevo isto, contemplo o universo, o lugar onde o Túnel se abre. Se, por acaso, você também estiver olhando para cima, pode-se dizer que estamos contemplando o mesmo céu estrelado.\nEspero que esta carta possa ocupar meu lugar, atravessando o tempo e o espaço, flutuando até a palma da sua mão, passando por seus olhos e lábios, para encontrá-lo, para apoiar-se em você.\nQuando você abraçar este Papel de Carta, imaginarei abraçar você deste lado do mundo.\n\nCom carinho,\na outra \"Ramona\""
  },
  Mail_68933_Name = {
    Text = "Vamos olhar juntos para longe..."
  },
  Mail_68933_Sender = {
    Text = "Ramona: Desgastada"
  },
  Mail_68934_Desc = {
    Text = "Meu pequeno prisioneiro:\n\nVocê sabe que, assim como diferentes animais têm dietas diferentes, as pessoas também têm necessidades diferentes de calor? Algumas se aquecem apenas vestindo uma roupa a mais, outras precisam de mãos quentes, de um abraço caloroso, e algumas precisam da temperatura exata em que a cera derrete.\nEsse calor escaldante e viscoso se grava em cada terminação nervosa, delineando claramente o caminho sinuoso das gotas de vela escorrendo, com uma dor suave e uma sensação arrepiante, só quando você não consegue evitar gritar de prazer é que sente plenamente sua própria existência.\nÀs vezes, eu me torno a vela, desfrutando a felicidade de deixar marcas; outras vezes, fico fascinada pela temperatura da vela, ansiando por esse calor doce e doloroso.\nO inverno em Mithras já chegou, ultimamente tenho sentido frio com frequência, e com ele, a solidão que o frio traz. Querido, você deve saber qual é o dia de hoje. Meu desejo é simples, certamente você, sendo tão gentil, vai querer me trazer um pouco de calor para afastar a solidão.\n\nPandia"
  },
  Mail_68934_Name = {
    Text = "<Yellow:Acolhimento Necessário>…"
  },
  Mail_68934_Sender = {Text = "Pandia"},
  Mail_68935_Desc = {
    Text = "Guardião do Segredo:\n\nEste ano, eu e Tinct fizemos um acordo mútuo: nossos desejos de aniversário devem ser apenas sobre nós mesmos, não podemos fazer desejos um pelo outro.\nEmbora tenha sido ela quem propôs esse acordo por birra, claramente isso também a deixou em apuros.\nNós dois estamos tão entrelaçados há tanto tempo que é difícil pensar de forma independente como as pessoas normais, mas renascer em uma nova vida cheia de ajuda e carinho, não há momento melhor para aprender a andar sozinho do que agora.\nApós uma cuidadosa consideração, já pensei no desejo que quero fazer este ano: fazer cinco novos amigos... não, melhor três. Afinal, mudar a si mesmo é algo que deve ser feito devagar e aos poucos.\nComo você é meu único e tão popular amigo atualmente, talvez você possa me ensinar alguns segredos sobre fazer amigos?\n\nFaint"
  },
  Mail_68935_Name = {
    Text = "Desejo de fazer amizades..."
  },
  Mail_68935_Sender = {Text = "Faint"},
  Mail_68936_Desc = {
    Text = "Guardião do Segredo: \n\nTodos os anos, no dia do meu aniversário, faço o mesmo desejo: a metamorfose do sangue perfeito. Na verdade, sempre soube que minha obsessão pelo sangue pode parecer teimosia, ridículo ou até mesmo patético e desprezível aos olhos dos outros.\nMas você é diferente. Em qualquer circunstância, sei que sempre vai me apoiar nessa jornada, mesmo que eu encontre obstáculos, caia ou volte de mãos vazias. Mesmo diante das risadas dos outros, você é a primeira pessoa a se importar comigo.\nTalvez nem você, nem ninguém, consiga compreender o que uma pessoa que foi oprimida e humilhada desde a infância carrega consigo. Mas não importa, todas as dificuldades desse caminho de transformação já se tornaram parte do meu corpo e minha nutrição, me sustentando para levantar e resistir continuamente.\nJá não sou mais aquele eu fraco da juventude. Não importa quantos desafios surgirem, seguirei firme até o fim.\nAté lá, por favor, me observe e aguarde meu sucesso.\nAh, a propósito, aqueles cinquenta que você me emprestou antes, eu disse que devolveria. Agora já economizei o suficiente, e ainda sobraram dois. Considere-os como um bônus e aceite-os junto com o restante.\n\nKeketh"
  },
  Mail_68936_Name = {
    Text = "Devolver o dinheiro..."
  },
  Mail_68936_Sender = {Text = "Caecus"},
  Mail_68937_Desc = {
    Text = "Prezado Guardião dos Segredos:  \n\nOlá, seja bem-vindo ao preenchimento do questionário anual de manutenção da boneca automática Erica. Vou coletar as experiências reais e os problemas encontrados por você no uso da Erica ao longo deste ano. Sua opinião é a direção para a constante melhoria da Erica.  \nA seguir, solicito gentilmente que você atribua notas às questões abaixo, de baixa a alta, agradeço muito pelo seu feedback.  \nFacilidade de uso: 1-5 pontos  \nVelocidade de resposta durante o uso: 1-5 pontos  \nGrau de compreensão das necessidades: 1-5 pontos  \nAtenção aos sentimentos do usuário: 1-5 pontos  \nPrecisão ao consultar informações: 1-5 pontos  \nPraticidade das soluções propostas: 1-5 pontos  \nPor fim, descreva brevemente os problemas que você encontrou ao usar a Erica e partes com as quais não ficou satisfeito. Esses problemas poderão ser corrigidos no futuro.  \nApós concluir o questionário, um pequeno presente comemorativo será entregue no seu quarto. No próximo ano, a Erica continuará ao seu lado como sua assistente mais dedicada. Agradeço novamente pelo uso. Adeus.  \n\nErica"
  },
  Mail_68937_Name = {
    Text = "Questionário de Investigação da Manutenção Anual..."
  },
  Mail_68937_Sender = {Text = "Erica"},
  Mail_68938_Desc = {
    Text = "Guardião do Segredo:  \n\nTodo ano, no dia do meu aniversário, passo o dia inteiro relembrando detalhadamente o passado em minha mente e escrevendo novamente o mesmo diário.  \nQuanto mais tempo passo longe da minha terra natal, mais turvas as memórias do passado parecem ficar — aqueles dias em que aguardávamos ansiosos pelo regresso de alguém guiado pela luz, aqueles dias em que olhávamos com reverência para a majestade do nosso rei... Tudo isso já não consigo recordar com clareza.  \nMas não quero esquecer, jamais vou esquecer. Mesmo que a espera seja interminável, mesmo que minha alma arda em chamas, essa luz não se apagará até o dia em que minha terra ancestral renasça. Naquele dia, serei o primeiro a responder ao chamado.  \nImaginei inúmeras vezes como seria nosso reencontro, mas nunca imaginei que seria aqui que veria novamente o rei e o sacerdote. Usando suas próprias palavras, se o lugar onde o coração encontra paz é o verdadeiro lar, então este lugar já pode ser considerado minha segunda pátria, e as anotações em meu diário, ao invés de meras memórias, tornaram-se agora novas experiências de cada dia.  \nNão preciso de nenhuma recompensa ou presente; poder segui-lo novamente é a maior felicidade que poderia desejar.  \nSe a luz deste corpo não puder iluminar o fundo do mar de minha terra natal, então que ela siga os passos do rei e, por enquanto, ilumine esta terra continental.  \n\nFalorth"
  },
  Mail_68938_Name = {
    Text = "Siga meu rei..."
  },
  Mail_68938_Sender = {Text = "Faros"},
  Mail_68939_Desc = {
    Text = "Guardião: \n\nParabéns a mim, parabéns a você, parabéns a Misaq, parabéns por termos sobrevivido mais um ano sob a perseguição do terror negro.\nHoje não é um simples aniversário, hoje é o dia da comemoração da minha sobrevivência, é o dia de louvar a minha vida resiliente.\nEstar vivo, essas duas palavras simples contêm tantas dificuldades, essa vitalidade ardente só pode ser comparada ao aroma do café quente, junte-se a seita do café, Guardião, vamos louvar a clareza, louvar cada um que está vivo.\n\nUm bilhete que veio junto com a carta:\nAh, aquele cara, Winkle, bebeu café demais, nervos excitados e cansaço extremo, desmaiou direto na mesa, já a coloquei na enfermaria, não se preocupe.\nMas antes de desmaiar, ela tirou um pacote de grãos de café raros e papel de carta e colocou juntos, parece que é para você, eu anexei junto com a carta, espero que quando ela acordar, não se arrependa.\nQuanto ao aniversário dela, talvez deixá-la descansar bem seja o melhor presente em vez de uma festa.\n——Sylvia"
  },
  Mail_68939_Name = {
    Text = "Elogiando a vida..."
  },
  Mail_68939_Sender = {Text = "Winkle"},
  Mail_68940_Desc = {
    Text = "Guardião: \n\nHahaha! Depois de eu insistir em gravar 12 lembretes em todos os cantos do quarto, escrevendo 36 bilhetes (ou talvez mais, mas não consigo encontrar), finalmente consegui lembrar que hoje é meu aniversário! \n Não esperava por isso, na verdade, eu mesmo só me lembrei disso esta manhã, mas tudo isso é graças ao meu esforço ao longo do ano, não quero perder um dia tão especial. \n Fiquei realmente feliz na última festa que tivemos juntos, especialmente com quem estava jogando certos jogos e comendo uma certa sobremesa... Deixe pra lá, o importante é que foi divertido! \n Quando eu era criança, minha mãe sempre me comprava um livro de histórias de aventura no meu aniversário, e nós dois nos deitávamos juntos antes de dormir, lendo e lendo, e eu sonhava com aventuras emocionantes. Embora eu rapidamente esquecesse ao acordar, aquela alegria ficava na minha mente, e eu acredito que sentimentos preciosos não serão esquecidos. \n Além disso, a falta de memória tem suas vantagens, embora eu não me lembre do que fiz na festa anterior, hoje posso experimentar tudo de novo, por favor, me traga de volta a alegria da última vez! \n\n Nautila, cheia de expectativas"
  },
  Mail_68940_Name = {
    Text = "Mais uma vez..."
  },
  Mail_68940_Sender = {Text = "Nautila"},
  Mail_68941_Desc = {
    Text = "Prezado Guardião do Segredo,\n       Na atualização V1.7.1, ocorreu uma perda anormal do estado desbloqueado do evento \"Helot: Catena\" no \"Frenesi de Reprodução\". Como você realizou novamente o desbloqueio após a perda do estado, estaremos reembolsando os \"Ponto de partida real*3\" consumidos na segunda tentativa de desbloqueio. Por favor, confira."
  },
  Mail_68941_Name = {
    Text = "Compensação de desbloqueio de reprodução frenética de Helot-catena"
  },
  Mail_68941_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_71330_Desc = {
    Text = "Caro Guardião:\nA atividade \"Um meio passo de distância\" foi encerrada. Converteremos as \"Peças de boneca\" restantes do guardião na proporção de 40 \"Cupom de ouro rosa\" por cada unidade. Por favor, verifique."
  },
  Mail_71330_Name = {
    Text = "Recuperação de peças do boneco"
  },
  Mail_71330_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_71331_Desc = {
    Text = "Caro Guardião:  \nA atividade \"Mágica da Story\" foi encerrada. As \"Inspiração Errante\" restantes do guardião foram convertidas na proporção de 1 unidade = \"Cupom de ouro rosa*40\". Por favor, verifique e confirme o recebimento."
  },
  Mail_71331_Name = {
    Text = "Recuperação de Inspiração Vaga"
  },
  Mail_71331_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_71332_Desc = {
    Text = "Caro Guardião:  \nA atividade \"Antes que a primavera murche\" foi encerrada. Os \"Poesia Alegre\", \"poesia melancólica\" e \"Poema de Arrependimento\" restantes do guardião foram convertidos na proporção de 1 unidade = \"Cupom de ouro rosa*40\". Por favor, verifique e confirme o recebimento."
  },
  Mail_71332_Name = {
    Text = "Reciclagem de Poesia"
  },
  Mail_71332_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_71848_Desc = {
    Text = "Caro Guardião:  \nA atividade \"Com o livro da rosa\" foi encerrada. Os \"Leque de Penas do Espírito Avestruz\" restantes do guardião serão convertidos na proporção de 1:40 em \"Cupom de ouro rosa\". Por favor, verifique."
  },
  Mail_71848_Name = {
    Text = "Reciclagem de leque de penas de ave espiritual"
  },
  Mail_71848_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_74020_Desc = {
    Text = "Caro Guardião:  \nA atividade \"As estrelas estão em posição·clon\" foi encerrada, agora converteremos os \"Embrião Ignorante\", \"Embrião sem desejo\" e \"Embrião Insaciável\" restantes do guardião na proporção de \"Cupom de ouro rosa *40\" por cada unidade. Por favor, verifique."
  },
  Mail_74020_Name = {
    Text = "Recuperação de embrião"
  },
  Mail_74020_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_74347_Desc = {
    Text = "Caro Guardião:  \nO evento \"Pastor da Alma·clon\" foi encerrado. Os \"Bônus de venda beneficente\" restantes serão convertidos na proporção de \"Cupom de ouro rosa*40\" por cada unidade. Por favor, verifique."
  },
  Mail_74347_Name = {
    Text = "Recuperação de cupom de venda"
  },
  Mail_74347_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_74841_Desc = {
    Text = "Parceiro:\n\nNo exato dia do ano passado, eu ainda estava longe de imaginar que, após um ano, eu teria que depositar esta carta em uma caixa de correio vazia.\nNaquela época, você havia acabado de ingressar em Mythag, não parecendo muito diferente de um aluno teimoso e preguiçoso. Mesmo agora, ao recordar, percebo que frequentemente fui excessivamente rígido com você e me importei demais com minha máscara de racionalidade e compostura.\nNa verdade, naquele dia do ano passado, comprei um buquê de flores. Fiquei diante da entrada da biblioteca, olhando por muito tempo para as rosas envoltas em uma fita vermelha e em papel de embrulho verde-escura, e no final as coloquei na cabeceira da minha cama.\nCom o passar do ano, as flores murcharam, mas a fita vermelha brilhante permaneceu amarrada à chave de prata K-0617, tão vibrante quanto nova.\nComo desejo, como desejo intensamente comprar outra dúzia de rosas, mas agora elas não teriam outro destino além de murcharem novamente na minha cabeceira.\nAcostumei-me a detalhar soluções para todos os problemas, e para mim, o sabor do arrependimento é algo tão novo e amargo.\nNo entanto, sempre mantive uma confiança quase cega de que sua alma nunca partiu, de que talvez você esteja apenas viajando temporariamente por algum canto do universo, mas que, no fim, retornará aqui, retornará ao meu lado.\nNão acredito que isso seja apenas um devaneio de um sonhador, pois cada vez que vou até a Piscina Negra contemplar seu rosto, ainda consigo sentir dentro de mim aquele calor suave que me conecta e ressoa com você.\nSempre acreditarei e ansiarei pelo dia do nosso reencontro, e no momento em que nossas mãos se entrelaçarem novamente, entregarei pessoalmente a você as rosas que hoje devo.\n\nRamona"
  },
  Mail_74841_Name = {Text = "Rosa…"},
  Mail_74841_Sender = {Text = "Ramona"},
  Mail_76410_Desc = {
    Text = "Caro Guardião:\nA atividade \"Sombra da cidade chuvosa\" foi encerrada. Os \"Crânio do Animal Pálido\", \"Crânio de Fera Sombria\" e \"Crânio do Animal Escarlate\" restantes serão convertidos na proporção de \"Cupom de ouro rosa*40\" por cada unidade. Por favor, verifique."
  },
  Mail_76410_Name = {
    Text = "Recuperação de moeda do evento Sombra da Chuva"
  },
  Mail_76410_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_78653_Desc = {
    Text = "Caro Guardião:\n\"Cura Múltipla·Réplicar\" a atividade de replicação foi concluída, agora os \"puzzles de memória\" restantes do Guardião serão recuperados na proporção de cada um trocado por \"Cupom de ouro rosa\" × 40, por favor, lembre-se de verificar."
  },
  Mail_78653_Name = {
    Text = "Recuperação de Quebra-cabeça de Memória"
  },
  Mail_78653_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_78792_Desc = {
    Text = "Caro Guardião: \nA atividade \"Até a Neve Derreter·clon\" foi encerrada. As moedas de atividade restantes do guardião — \"Brotinho congelado\", \"Brotinho de prata com geada\" e \"Botão de sol\" — serão convertidas na proporção de \"Cupom de ouro rosa * 40\" por cada unidade. Por favor, verifique e confirme o recebimento."
  },
  Mail_78792_Name = {
    Text = "Recuperação de botões"
  },
  Mail_78792_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_79390_Desc = {
    Text = "Caro Guardião, \n        Agradecemos pelo seu apoio e reconhecimento ao [Véspera do Esquecimento]. Para melhorar a experiência de jogo dos Guardiões na Universidade de Misag, convidamos sinceramente você a preencher a seguinte pesquisa de experiência. Como agradecimento pela sua colaboração, preparamos [Núcleo de prata*200] como recompensa, que você poderá reivindicar após concluir o questionário. O prazo para preenchimento termina em 17 de março às 9:00, por favor, não deixe para a última hora.\n       <SurveyLink:[Clique aqui para acessar]>\n        Levaremos em consideração seriamente cada sugestão dos Guardiões e seus comentários certamente farão a Universidade de Misag melhorar cada vez mais!\n        — Que a Chave de prata guie seu caminho."
  },
  Mail_79390_Name = {
    Text = "Questionário de Experiência da Versão V2.1.0"
  },
  Mail_79390_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_79646_Desc = {
    Text = "Caro Guardião:\nA atividade \"Enterrado na memória\" foi encerrada, agora converteremos os \"Relatório de diagnóstico\" restantes do guardião na proporção de Cupom de ouro rosa*40 por cada unidade. Por favor, verifique."
  },
  Mail_79646_Name = {
    Text = "Recuperação de moeda enterrada sob Memórias"
  },
  Mail_79646_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_80091_Desc = {
    Text = "Guardião do Segredo: \n\nQuando você ler esta carta, significa que a sugestão que plantei na sua mente já fez efeito. \nHaha, não precisa se preocupar. É apenas um pequeno hipnotismo que usei para garantir que meu jantar de aniversário aconteça sem problemas, não terá nenhum impacto real sobre você. \nAgora, você sentirá naturalmente vontade de ir às compras; siga esse desejo, vá até as lojas e escolha entre as vitrines repletas um presente que me agrade e entregue-o diretamente a mim. \nSei que você pode estar confuso agora, e reconheço que isso é compreensível, mas o aniversariante tem alguns privilégios, não é verdade? Estou fazendo isso apenas por medo de que você esqueça esta data especial. Afinal, você é meu convidado mais querido. \nNo final, estarei esperando pacientemente a sua visita — não esqueça do presente. \n\nClementine"
  },
  Mail_80091_Name = {
    Text = "Presente escolhido \"pessoalmente\""
  },
  Mail_80091_Sender = {Text = "Clementine"},
  Mail_81288_Desc = {
    Text = "Caro Guardião,\n        Agradecemos pelo seu apoio e reconhecimento ao \"Véspera do Esquecimento\". Para melhorar a experiência dos Guardiões na Universidade de Misag, convidamos você a preencher a seguinte pesquisa de experiência. Como agradecimento pela sua colaboração, preparamos \"Núcleo de prata*200\" como recompensa; basta completar o questionário para recebê-los. O prazo para conclusão do questionário é dia 14 de abril às 9:00, por favor, preencha a tempo.\n<SurveyLink:\"Clique aqui para preencher\">\nLevaremos em consideração seriamente cada sugestão dos Guardiões. Seu feedback certamente fará a Universidade de Misag melhorar cada vez mais!\n— Que a Chave de prata ilumine o seu caminho."
  },
  Mail_81288_Name = {
    Text = "Questionário de Experiência da Versão V2.2.0"
  },
  Mail_81288_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_81326_Desc = {
    Text = "Benfeitor:\n\nHoje é o único feriado do ano para mim e para Pólux.\nNa Igreja, não nos era permitido dar demasiada atenção ao significado pessoal; todo o nosso valor existia apenas no serviço eterno ao Portador da Luz, e diante dessa fé, qualquer outro feriado era apenas uma ilusão sem sentido.\nMas, mesmo assim, toda vez que o aniversário chegava, Pólux e eu ainda comemorávamos em segredo; escondíamos dos criados e preparávamos um presente o mais discreto possível um para o outro, esperando ansiosamente por esse dia.\nOs momentos de celebração do aniversário geralmente ocorriam à meia-noite — aquele era o único momento livre que tínhamos durante o dia todo. As mãos habilidosas e as ideias criativas de Pólux sempre faziam com que o presente dele superasse o meu; uma vez, ele chegou até a tecer uma flor desabrochada com as penas que tinha acumulado.\nNa verdade, não sou muito bom em preparar surpresas. Pólux sempre diz que minhas expressões já traem tudo muito antes, e o que possuo deve parecer ainda mais pobre e monótono aos seus olhos. Mesmo assim, hoje já pensei numa maneira excelente de compartilhar essa alegria com você.\n\nQuando à noite você ouvir três batidas na janela, não tenha medo, abra-a, e eu o levarei para experimentar a sensação das nuvens e do vento noturno.\n\nCastor"
  },
  Mail_81326_Name = {
    Text = "Passeio noturno..."
  },
  Mail_81326_Sender = {Text = "Castor"},
  Mail_84142_Desc = {
    Text = "Guardião do Segredo:  \n\nAntes da reunião, escrevi esta carta para formalmente convidá-lo e apresentar meu \"navegação de aniversário\".\nA primeira parada desta navegação é o rio Tâmisa. Vamos embarcar em um barco de carga transformado em restaurante móvel, enquanto navegamos, degustando abacaxi em conserva e rum. Esta é uma delícia que só é servida no aniversário da tripulação, espero que você goste.\nA segunda parada desta navegação é o mirante do porto. Fique tranquilo, já solicitei as permissões de observação à associação de balões de ar quente. Quando o balão subir aos céus e tivermos uma vista panorâmica de todo o canal de Londres, cortaremos o bolo juntos para comemorar.\nNo passado, as condições de navegação eram limitadas, e o chamado bolo de aniversário era apenas um modelo feito de carvalho e caramelo pelo carpinteiro, então eu também não conheço o sabor do bolo. Poder degustá-lo com você, além da beleza da comida, acredito que colherá ainda mais.\nA terceira parada, ou melhor, o terceiro segmento, é o mapa estelar personalizado. Marquei a posição dos astros no momento do meu nascimento no mapa náutico, e se você não se importar, gostaria de marcar a sua também. Este mapa náutico único será o presente mais valioso a ser guardado.\nNa verdade, ao escrever esta carta, tive algumas hesitações. Essas ações sem dúvida ultrapassam os limites do comum, mas hoje é um dia especial, e você é uma pessoa especial para mim, merecendo que eu quebre a rotina.\nPortanto, por favor, não recuse e compareça pontualmente.\n\nCorposant"
  },
  Mail_84142_Name = {
    Text = "\"Convite para Navegação\""
  },
  Mail_84142_Sender = {Text = "Corposant"},
  Mail_84355_Desc = {
    Text = "Caro Guardião:\nA atividade \"Balouçando na Chuva\" foi encerrada, agora converteremos as \"Bandeiras de Sinalização\" restantes do guardião na proporção de 40 \"Cupom de ouro rosa\" por cada unidade. Por favor, verifique."
  },
  Mail_84355_Name = {
    Text = "Recuperação de Bandeira de Sinalização"
  },
  Mail_84355_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_84410_Desc = {
    Text = "Prezado Guardião, \n        Agradecemos pelo seu apoio e reconhecimento ao [Véspera do Esquecimento]. Para oferecer uma melhor experiência de jogo aos Guardiões da Universidade de Misag, convidamo-lo cordialmente a preencher a seguinte pesquisa de experiência. Como agradecimento pela sua colaboração, preparamos [Núcleo de prata*200] como recompensa, que poderá ser resgatada após concluir o questionário. O prazo para preenchimento termina em 5 de maio às 9:00, por favor, não deixe para depois.\n       <SurveyLink:[Clique aqui para acessar]>\n        Levaremos em consideração atentamente cada sugestão dos Guardiões e suas opiniões certamente contribuirão para que a Universidade de Misag se torne cada vez melhor!\n        — Que a Chave de prata guie seu caminho."
  },
  Mail_84410_Name = {
    Text = "Questionário de experiência da versão V2.2.1"
  },
  Mail_84410_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_89744_Desc = {
    Text = "Prezado Guardião do Segredo:  \nNa atualização V2.2.2, aumentamos as recompensas de \"Doação de Líquido Fonte - Fundo de Doação de Alumni\". Para os Guardiões que já receberam todas as recompensas adicionais antes da atualização, enviaremos as recompensas correspondentes como recompensa retroativa. Por favor, verifique."
  },
  Mail_89744_Name = {
    Text = "V2.2.2 Doação de primordial de prata - Reemissão de recompensa"
  },
  Mail_89744_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_89902_Desc = {
    Text = "Prezado Guardião, \n        Agradecemos pelo seu apoio e reconhecimento ao [Véspera do Esquecimento]. Para melhorar a experiência dos Guardiões na Universidade de Misag, convidamo-lo gentilmente a preencher a seguinte pesquisa de experiência. Como agradecimento pela sua colaboração, preparamos [Núcleo de prata*200] como recompensa, que poderá ser resgatada após concluir o questionário. O prazo para preenchimento termina em 27 de maio às 9:00, por favor, não deixe para depois.\n       <SurveyLink:[Clique aqui para acessar]>\n        Levaremos em consideração cada sugestão dos Guardiões com atenção, e seu feedback certamente contribuirá para que a Universidade de Misag se torne cada vez melhor!\n        — Que a Chave de prata ilumine o seu caminho."
  },
  Mail_89902_Name = {
    Text = "Questionário de experiência da versão V2.2.1"
  },
  Mail_89902_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_89903_Desc = {
    Text = "Prezado(a) Guardião:\n        Obrigado pelo seu apoio e reconhecimento a \"Véspera do Esquecimento\". Para proporcionar uma melhor experiência de jogo ao Guardião na Universidade de Misag, convidamos você a preencher o seguinte questionário de pesquisa de experiência. Como agradecimento pela sua colaboração, preparamos \"Núcleo de prata\" × 200 como recompensa, que pode ser coletado após a conclusão do questionário. O prazo para preenchimento é 9 de novembro às 9:00. Por favor, preencha dentro do prazo.\n        <SurveyLink:[Clique aqui para preencher]>\n        Ouviremos atentamente as sugestões de cada Guardião, e o seu feedback certamente tornará a Universidade de Misag cada vez melhor!\n        — Que a Chave de Prata ilumine o seu caminho."
  },
  Mail_89903_Name = {
    Text = "Questionário de experiência da versão V2.6.2"
  },
  Mail_89903_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_89904_Desc = {
    Text = "Caro Guardião: \n        Agradecemos pelo seu apoio e reconhecimento ao \"Esquecimento\". Para proporcionar uma melhor experiência de jogo aos guardiões na Universidade de Misag, convidamos você a preencher o seguinte questionário de experiência. Como forma de agradecimento pela sua colaboração, preparamos um prêmio de \"Núcleo de prata\" × 200, que pode ser coletado ao concluir o questionário. O prazo para submissão do questionário é até 23 de fevereiro às 9:00, por favor, preencha-o a tempo. \n        <SurveyLink:\"Clique aqui para preencher\"> \n        Iremos ouvir atentamente as sugestões de cada Guardião, e seu feedback certamente fará a Universidade de Misag cada vez melhor! \n        — Que a Chave de Prata ilumine o seu caminho."
  },
  Mail_89904_Name = {
    Text = "Questionário de experiência da versão V2.4.2"
  },
  Mail_89904_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_89905_Desc = {
    Text = "Caro Guardião:\n        Agradecemos pelo seu apoio e reconhecimento ao [Morimens]. Para melhorar a experiência dos Guardiões na Universidade de Mythag, convidamos você a preencher a seguinte pesquisa de experiência. Como agradecimento pela sua colaboração, preparamos Prata × 200 como recompensa, que você poderá resgatar ao concluir o questionário. O prazo para preenchimento termina em 8 de junho às 9:00, por favor, não deixe para depois.\n        <SurveyLink:【Clique aqui para acessar】>\n        Levaremos em consideração cada sugestão dos Guardiões. Sua opinião certamente fará a Universidade de Mythag ficar cada vez melhor!\n        —Que a Chave de Prata ilumine o seu caminho."
  },
  Mail_89905_Name = {
    Text = "Questionário de Experiência da Versão V2.5.1"
  },
  Mail_89905_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_89906_Desc = {
    Text = "Caro Guardião:\n        Obrigado pelo seu apoio e reconhecimento ao \"Morimens\". Para melhorar a experiência de jogo dos Guardiões na Universidade Mythag, convidamo-lo sinceramente a preencher o seguinte questionário de experiência. Como agradecimento pela sua participação, preparamos 【200 Núcleos de Prata】 como recompensa, que poderá ser resgatada após concluir o questionário. O prazo para preenchimento termina no dia 22 de dezembro às 9:00, por favor, não deixe para a última hora.\n        <SurveyLink:【Clique aqui para acessar】>\n        Levaremos em consideração atentamente cada sugestão dos Guardiões. Seu feedback certamente fará a Universidade Mythag melhorar cada vez mais!\n        —Que a Chave de Prata ilumine o seu caminho."
  },
  Mail_89906_Name = {
    Text = "Questionário de Experiência da Versão V2.4.0"
  },
  Mail_89906_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_89907_Desc = {
    Text = "Prezado Guardião:\n        Agradecemos pelo seu apoio e reconhecimento ao \"Morimens\". Para oferecer uma melhor experiência de jogo aos Guardiões da Universidade de Mythag, convidamos sinceramente você a preencher a seguinte pesquisa de experiência. Como agradecimento pela sua colaboração, preparamos 【200 chips de prata】como recompensa, que poderão ser reivindicados após a conclusão do questionário. O prazo para preenchimento termina em 19 de janeiro às 9:00, por favor, não deixe para depois.\n        <SurveyLink:【Clique aqui para acessar】>\n        Levaremos a sério cada sugestão dos Guardiões. Seu feedback certamente fará a Universidade de Mythag melhorar cada vez mais!\n        —Que a Chave de Prata ilumine o seu caminho."
  },
  Mail_89907_Name = {
    Text = "Questionário de experiência da versão V2.4.1"
  },
  Mail_89907_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_89908_Desc = {
    Text = "Caro Guardião: \n        Agradecemos o seu apoio e reconhecimento ao [Morimens]. Para melhorar a experiência dos Guardiões na Universidade de Mythag, convidamos você a preencher o seguinte questionário de experiência. Como agradecimento pela sua participação, preparamos Prata × 200 como recompensa; basta completar o questionário para recebê-los. O prazo para conclusão do questionário é dia 20 de julho às 9:00, por favor, preencha a tempo. \n        <SurveyLink:[Clique aqui para preencher]>\n        Levaremos em consideração cuidadosamente cada sugestão dos Guardiões e seus comentários certamente farão a Universidade de Mythag melhorar cada vez mais! \n        —Que a Chave de Prata ilumine o seu caminho."
  },
  Mail_89908_Name = {
    Text = "Questionário de Experiência da Versão V2.5.2"
  },
  Mail_89908_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_89909_Desc = {
    Text = "Prezado Guardião:\n        Agradecemos pelo seu apoio e reconhecimento ao [Morimens]. Para oferecer a você, Guardião, uma melhor experiência no jogo da Universidade Mythag, convidamo-lo sinceramente a preencher a seguinte pesquisa de experiência. Como agradecimento pela sua colaboração, preparamos Prata × 200 como recompensa, que você poderá resgatar ao concluir o questionário. O prazo para preenchimento termina no dia 14 de setembro às 9:00, por favor, responda a tempo.\n        <SurveyLink:[Clique aqui para preencher]>\n        Levaremos a sério cada sugestão dos Guardiões. Seu feedback certamente fará a Universidade Mythag melhorar cada vez mais!\n        —Que a Chave de Prata ilumine o seu caminho."
  },
  Mail_89909_Name = {
    Text = "Questionário de Experiência da Versão V2.6.0"
  },
  Mail_89909_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_89910_Desc = {
    Text = "Caro Guardião, \n        Agradecemos pelo seu apoio e reconhecimento ao [Véspera do Esquecimento]. Para melhorar a experiência dos Guardiões na Universidade de Misag, convidamos você a preencher a seguinte pesquisa de experiência. Como agradecimento pela sua colaboração, preparamos [Núcleo de prata*200] como recompensa; basta completar o questionário para recebê-los. O prazo para conclusão do questionário é 23 de junho às 9:00, por favor, preencha a tempo.\n       <SurveyLink:[Clique aqui para preencher]>\n        Levaremos a sério cada sugestão dos Guardiões. Seu feedback certamente fará a Universidade de Misag melhorar cada vez mais!\n        — Que a Chave de prata ilumine o seu caminho."
  },
  Mail_89910_Name = {
    Text = "Questionário de Experiência da Versão V2.2.2"
  },
  Mail_89910_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_89911_Desc = {
    Text = "Caro Guardião,\n        Agradecemos seu apoio a \"Morimens\". Para oferecer uma melhor experiência aos Guardiões na Universidade de Mythag, convidamos você a preencher a seguinte pesquisa de experiência. Como agradecimento pela sua colaboração, preparamos 【200 Chips de Prata】 como recompensa; basta completar a pesquisa para recebê-los. O prazo para conclusão da pesquisa é 8 de setembro às 9:00; por favor, preencha-a a tempo.\n        <SurveyLink:【Clique aqui para acessar】>\n        Levaremos a sério cada sugestão dos Guardiões. Seu feedback certamente fará a Universidade de Mythag melhorar cada vez mais!\n        ——Que a chave de prata nos guie."
  },
  Mail_89911_Name = {
    Text = "Questionário de Experiência da Versão V2.3.1"
  },
  Mail_89911_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_89912_Desc = {
    Text = "Prezado Guardião,\n        Agradecemos pelo seu apoio a \"Morimens\". Para aprimorar a experiência dos Guardiões na Universidade de Mythag, convidamo-lo cordialmente a preencher o seguinte questionário de pesquisa. Em agradecimento à sua colaboração, preparamos 【200 chips de prata】 como recompensa — basta concluir o questionário para recebê-los. O prazo para preenchimento encerra-se em 11 de agosto às 9:00; pedimos que não deixe para última hora.\n        <SurveyLink:【Clique aqui para preencher】>\n        Ouviremos atentamente as sugestões de cada Guardião. Seu feedback certamente contribuirá para que a Universidade de Mythag continue melhorando cada vez mais!\n        ——Que a chave de prata guie seu caminho."
  },
  Mail_89912_Name = {
    Text = "Questionário de Experiência da Versão V2.3.0"
  },
  Mail_89912_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_89913_Desc = {
    Text = "Prezado Guardião,\nAgradecemos pelo seu apoio a \"Morimens\". Para melhorar a experiência de jogo dos Guardiões na Universidade de Mythag, convidamos você gentilmente a preencher a seguinte pesquisa de experiência. Como agradecimento pela sua colaboração, preparamos 【200 Chips de Prata】 como recompensa, que você poderá resgatar ao concluir o questionário. O prazo para preenchimento termina em 29 de setembro às 9:00, por favor, não deixe para depois.\n<SurveyLink:【Clique aqui para preencher a pesquisa】>\nLevaremos em consideração atentamente cada sugestão dos Guardiões. Seu feedback certamente fará a Universidade de Mythag melhorar cada vez mais!\n——Que a chave de prata guie seu caminho."
  },
  Mail_89913_Name = {
    Text = "Questionário de Experiência da Versão V2.3.2"
  },
  Mail_89913_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_89914_Desc = {
    Text = "Prezado Guardião: \n        Agradecemos pelo seu apoio e reconhecimento ao [Morimens]. Para oferecer uma melhor experiência de jogo aos Guardiões na Universidade de Mythag, convidamo-lo gentilmente a preencher a seguinte pesquisa de experiência. Como agradecimento pela sua colaboração, preparamos Prata × 200 como recompensa, que poderá ser resgatada após concluir o questionário. O prazo para preenchimento termina em 11 de maio às 9:00, por favor, não deixe para depois.\n        <SurveyLink:【Clique aqui para acessar】>\n        Levaremos a sério cada sugestão dos Guardiões. Seu feedback certamente fará a Universidade de Mythag melhorar cada vez mais!\n        —Que a Chave de Prata ilumine o seu caminho."
  },
  Mail_89914_Name = {
    Text = "Questionário de Experiência da Versão V2.5.0"
  },
  Mail_89914_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_89915_Desc = {
    Text = "Prezado Guardião:\n        Agradecemos pelo seu apoio e reconhecimento ao \"Morimens\". Para oferecer a você, Guardião, uma melhor experiência no jogo da Universidade Mythag, convidamos cordialmente que preencha a seguinte pesquisa de experiência. Como agradecimento pela sua colaboração, preparamos \"Prata\" × 200 como recompensa, que poderá ser resgatada após concluir o questionário. O prazo para preenchimento termina em 12 de outubro às 9:00, por favor, não deixe para depois.\n        <SurveyLink:【Clique aqui para acessar】>\n        Levaremos a sério cada sugestão dos Guardiões. Seu feedback certamente fará a Universidade Mythag cada vez melhor!\n        —Que a Chave de Prata ilumine o seu caminho."
  },
  Mail_89915_Name = {
    Text = "Questionário de Experiência da Versão V2.6.1"
  },
  Mail_89915_Sender = {
    Text = "Administração da Universidade de Missaga"
  },
  Mail_89997_Desc = {
    Text = "Caro Guardião:  \nA atividade \"Um meio passo de distância·clon\" foi encerrada, agora converteremos as \"Peças de boneca\" restantes do guardião na proporção de \"Cupom de ouro rosa *40\" por cada unidade. Por favor, verifique."
  },
  Mail_89997_Name = {
    Text = "Recuperação de peças do boneco"
  },
  Mail_89997_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_90000_Desc = {
    Text = "Prezado Guardião do Segredo:  \nDe acordo com o seu excelente desempenho em \"Sombras que Espreitam o Reino Divino: Maré Anormal\", você receberá a seguinte recompensa. Por favor, não se esqueça de verificar.\n\n."
  },
  Mail_90000_Name = {
    Text = "Reemissão de recompensa por voucher de design de Roupa Fantasma"
  },
  Mail_90000_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_90015_Desc = {
    Text = "Caro guardião,\nA atividade do 1.5º aniversário foi encerrada. Agora converteremos os \"Vale de Roupa Fantástica Simples (Fase 1)\" restantes do guardião na proporção de 1 \"Convite do Incorpóreo\" por unidade. Por favor, lembre-se de verificar."
  },
  Mail_90015_Name = {
    Text = "Recuperação de cupom de criação de Roupa Fantasma Simples (Fase 1)"
  },
  Mail_90015_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_90231_Desc = {
    Text = "Caro guardião,\nA atividade \"Prisioneiro do Espelho\" foi encerrada. Agora converteremos os \"Livros de senso comum\", \"Livros de Matemática\" e \"Livros de literatura\" restantes do guardião na proporção de 40 \"Cupom de ouro rosa\" por cada unidade. Por favor, lembre-se de verificar."
  },
  Mail_90231_Name = {
    Text = "Recuperação de moeda do evento Prisioneiro da Imagem"
  },
  Mail_90231_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_91725_Desc = {
    Text = "Caro guardião do segredo:\nA atividade \"Cerimônia do Abismo·clon\" foi concluída, agora converteremos as \"Lágrimas do Sacerdote\", \"Sangue do adorador\" e \"Medula do Sacrificador\" restantes do guardião na proporção de 40 \"Cupom de ouro rosa\" por cada unidade. Lembre-se de verificar."
  },
  Mail_91725_Name = {
    Text = "Recuperação da moeda de evento do Sacrifício do Abismo"
  },
  Mail_91725_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_94424_Desc = {
    Text = "Prezado Guardião:\nA atividade \"A Grande Conquista\" foi concluída, e agora as \"Delicioso churrasco de Leão\" restantes do Guardião serão convertidas na proporção de cada unidade trocada por \"Cupom de ouro rosa\" × 40. Por favor, lembre-se de verificar."
  },
  Mail_94424_Name = {
    Text = "Recuperação de moeda do churrasco Leo delicioso"
  },
  Mail_94424_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_94425_Desc = {
    Text = "Caro guardião,\nA atividade \"Grande Conquista\" foi encerrada. Agora converteremos os \"Vale de Desenho de Roupa Fantástica Minimalista (2ª Edição)\" restantes do guardião na proporção de 1 \"Convite do Incorpóreo\" por cada unidade. Por favor, lembre-se de verificar."
  },
  Mail_94425_Name = {
    Text = "Recuperação do Cupom de Roupa Fantasma Simplificada (Fase 2)"
  },
  Mail_94425_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_94503_Desc = {
    Text = "Minha luz orientadora:  \n\nDesde que Castor e eu chegamos aqui, seu cuidado conosco tem sido como nos conceder uma nova vida. Agradecemos profundamente o bolo de aniversário que você preparou com tanto carinho. Pedimos desculpas por termos confundido os dois pássaros que você desenhou no bolo com borboletas, mas realmente amamos esse presente. Foi a primeira vez que recebemos um presente de aniversário vindo de outra pessoa.  \nTambém recebemos um cartão de felicitações da escola, através do Diretor Czort. O envelope branco tinha um selo dourado e requintado, e dentro estavam escritas as mais belas e calorosas felicitações. Este é realmente um lugar acolhedor; nunca antes em nossas vidas experimentamos um momento tão feliz assim.  \nPor favor, venha celebrar conosco, Castor e eu, este aniversário. Este é um ritual que mantemos desde a nossa infância. Como nossos benfeitores, também preparamos um presente para você, uma coroa tecida com as penas que Castor perdeu.  \nOfereço-lhe esta humilde coroa, como símbolo de nossa profunda admiração. Prometo segui-lo(a) pelo resto da minha vida, trabalhando para realizar a grandiosa visão desta instituição e eliminar o verdadeiro mal e a escuridão.  \nJá faz muito tempo que não fazia algo assim, e Castor ainda brincou dizendo que minha habilidade não é mais tão boa quanto na infância. Espero que você não se importe.  \n\nPólux"
  },
  Mail_94503_Name = {
    Text = "Penacho da coroa..."
  },
  Mail_94503_Sender = {Text = "Pollux"},
  Mail_95382_Desc = {
    Text = "O adorável pequeno: \n\nPequeno, hoje é o dia da minha chegada. \nNão como uma bola de fogo que queima incessantemente, mas como o aniversário da garota chamada Kittygura. \nDe acordo com os costumes de minha vida anterior, neste dia teremos um grande banquete, desfrutando de vinho e carne assada à vontade. \nClaro, sempre há algum garoto travesso que não percebe o clima e provoca que estou mais velha, então eu os cumprimentei com um soco na cabeça. \nE agora, esta festa ganhou uma nova função, para nós relembrarmos os tempos passados. \nEste ano, planejo adicionar uma atividade, que é — caçar nosso pequeno! \nVocê sabe, estou ansiosa para te capturar em meu banquete, decorando-o com sua adorável expressão tímida, seu olhar sonolento e meio embriagado, e o aroma doce que emana de você. Isso será o melhor presente de aniversário que já recebi desde que nasci! \nAgora, já é tarde para começar a planejar a fuga, porque quando você ler esta carta... eu já estou à sua porta. \nNão tenha medo, pequeno, se tudo correr bem, você só ouvirá as melhores histórias e degustará os pratos mais deliciosos aqui. \nClaro, para a pequena criatura capturada, é normal que alguns imprevistos aconteçam, certo? \nVenha comigo, pequeno, sua bela noite está destinada a ser passada comigo. \n\nKittygura"
  },
  Mail_95382_Name = {
    Text = "Banquete do Tempo..."
  },
  Mail_95382_Sender = {Text = "Katie Gula"},
  Mail_95465_Desc = {
    Text = "Prezado Guardião:\n\"Manual do Detetive·clon\" atividade foi concluída, agora converteremos os \"Ficha decisiva\" restantes do Guardião na proporção de cada um trocando por \"Cupom de ouro rosa\" × 40, por favor, verifique."
  },
  Mail_95465_Name = {
    Text = "Recuperação de fichas"
  },
  Mail_95465_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_95875_Desc = {
    Text = "Caro guardião:\nA atividade \"Estética necrótica\" foi encerrada. Agora converteremos os \"Ossos Podres da Mão\" restantes do guardião na proporção de 40 \"Cupom de ouro rosa\" por cada unidade. Por favor, lembre-se de verificar."
  },
  Mail_95875_Name = {
    Text = "Recuperação de Mão em Decomposição"
  },
  Mail_95875_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_96012_Desc = {
    Text = "Caro guardião:\nA atividade \"A Queda da Luz Infinita\" foi encerrada. Agora converteremos os itens restantes do evento na proporção de 40 \"Cupom de ouro rosa\" por cada unidade. Por favor, lembre-se de verificar."
  },
  Mail_96012_Name = {
    Text = "Recuperação de munição"
  },
  Mail_96012_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_96323_Desc = {
    Text = "Senhor/a Guardião do Segredo: \n\nOs vivos celebram aniversários para encontrar significado em seus últimos dias. E eu apenas aproveito esta noite para tornar o aroma da morte ainda mais rico. \nAqueles que não lutam mais, que não têm mais obsessões, tiveram toda a sujeira de suas vidas lavada; seu arrependimento é como sal fino, que se dissolve entre as veias do sangue no momento exato do cozimento, criando um aroma úmido e suave. Seus ossos emitem um baixo estalo, a gordura que transborda de suas peles é delicada como a hortelã, e as palavras inacabadas em suas almas lentamente se libertam durante o cozimento, deixando um toque sutil de doçura. Eu já comecei a imaginar como você se tornaria uma coisa tranquila — o estalo crocante de sua pele se apertando diante do fogo, as emoções que se elevam entre carne e osso, a doce sensação de sua alma pura sendo gradualmente consumida... \nMas você é diferente. \nVocê ainda brilha, ainda pulsa, mas possui um aroma que nenhum morto pode igualar, hipnotizando todos ao seu redor. Você é o envelhecido que estou disposto a esperar; eu até espero que essa espera possa durar mais do que a eternidade. \nEm meio a esses inúmeros ciclos de anos, sua presença deu significado ao meu aniversário. Não é apenas sobre a maravilhosa refeição, mas também sobre a vida que ainda pulsa dentro de você. \n\nDoresain"
  },
  Mail_96323_Name = {
    Text = "Espera eterna..."
  },
  Mail_96323_Sender = {Text = "Dulesain"},
  Mail_97157_Desc = {
    Text = "Prezado Guardião:\n O evento \"Texto temporário\" foi concluído. Agora, as \"Tingimento da Realidade\", \"Tinta do Sonho Fantasmal\" e \"Infecção de Loucura\" restantes do Guardião serão convertidas na proporção de 40 \"Cupom de ouro rosa\" por unidade. Por favor, lembre-se de verificar."
  },
  Mail_97157_Name = {
    Text = "Recuperação de corantes"
  },
  Mail_97157_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_97707_Desc = {
    Text = "Caro guardião do segredo:\nA atividade \"Cerimônia de sacrifício do Nascimento Divino\" foi encerrada. Os \"Aromaterapia Calmante\", \"Aroma de Pesadelo\" e \"Aromaterapia dos Caçadores de Sonhos\" restantes serão convertidos na proporção de 40 \"Cupom de ouro rosa\" por cada unidade. Por favor, lembre-se de verificar."
  },
  Mail_97707_Name = {
    Text = "Recuperação de aromaterapia"
  },
  Mail_97707_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_97893_Desc = {
    Text = "Caro guardião:\nA atividade \"Se tudo como de costume\" foi encerrada. As \"Conchas de produtos locais da praia\" restantes serão convertidas na proporção de 40 \"Cupom de ouro rosa\" por cada unidade. Por favor, lembre-se de verificar."
  },
  Mail_97893_Name = {
    Text = "Recuperação de moeda do evento Delicioso churrasco Leo"
  },
  Mail_97893_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_97999_Desc = {
    Text = "Caro Guardião do Segredo:\nA atividade \"Sem doces, sem travessuras!\" foi encerrada. Os itens de sorteio restantes \"Doce de Abóbora Estranha\" serão convertidos na proporção de \"Líquido de Origem de Núcleo de Prata*60\" por unidade. Por favor, verifique suas recompensas, Guardião."
  },
  Mail_97999_Name = {
    Text = "Recuperação de Doce de Abóbora Estranha"
  },
  Mail_97999_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_98052_Desc = {
    Text = "Caro guardião:\nA atividade \"Porta dos Mil Fenômenos·clon\" foi encerrada. A moeda restante do evento \"Ponteiro final\" será recuperada e convertida em \"Cupom de ouro rosa\" na proporção de 1:40. Por favor, lembre-se de verificar."
  },
  Mail_98052_Name = {
    Text = "Recuperação do indicador do fim"
  },
  Mail_98052_Sender = {
    Text = "Conselho da Universidade de Missaga"
  },
  Mail_98182_Desc = {
    Text = "Caro guardião:\nNa atualização V2.3.1, realizamos a recuperação padronizada das partículas de Ressonância excedentes. As partículas de Ressonância excedentes serão recuperadas e convertidas em \"Cupom de ouro rosa*5000\" na proporção de 1:5000. Por favor, verifique."
  },
  Mail_98182_Name = {
    Text = "V2.3.1 Partículas de ressonância excedentes - Recompensa de recuperação reenviada"
  },
  Mail_98182_Sender = {
    Text = "Administração da Universidade de Missaga"
  }
})
return Text_Mail
