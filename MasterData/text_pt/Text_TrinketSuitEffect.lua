__reload_all = true
local System = require("System.System")
local readonly = System.readonly
local Text_TrinketSuitEffect = readonly({
  TrinketSuitEffect_18335_Name = {
    Text = "Canto a abril"
  },
  TrinketSuitEffect_18335_SuitEffectDesc_1 = {
    Text = "Dano Crítico +7,2%"
  },
  TrinketSuitEffect_18335_SuitEffectDesc_2 = {
    Text = "<TeamUnique: Equipe Única>: No início do turno, se a vida total dos inimigos for maior que 75%, a Taxa de Crítico Temporária e o Dano crítico do portador aumentam em 35%."
  },
  TrinketSuitEffect_18336_Name = {
    Text = "Poema Circular (Incompleto)"
  },
  TrinketSuitEffect_18336_SuitEffectDesc_1 = {
    Text = "Resistência à Morte +16.8%"
  },
  TrinketSuitEffect_18336_SuitEffectDesc_2 = {
    Text = "Após o início do turno par, reduza o custo de aritmética de uma carta aleatória em 1"
  },
  TrinketSuitEffect_18337_Name = {
    Text = "Linha de retorno ao mar"
  },
  TrinketSuitEffect_18337_SuitEffectDesc_1 = {
    Text = "Maestria em Domínios +12"
  },
  TrinketSuitEffect_18337_SuitEffectDesc_2 = {
    Text = "<TeamUnique:Equipe Única>: No início da batalha, o Portador ganha FOR igual a 12% da sua própria Força de ataque. Se o Domínio atual for Mar Profundo, em vez disso, ganha o seguinte efeito: \"No início de cada turno, há uma chance de (50 + 0.25 × o Domínio de área da equipe)% de ganhar 1 capa de Reunião de tentáculos. Se essa chance exceder 100%, múltiplas capas podem ser obtidas. Essa chance é dobrada em Batalhas do Líder.\""
  },
  TrinketSuitEffect_18338_Name = {
    Text = "Coelho Amaldiçoado"
  },
  TrinketSuitEffect_18338_SuitEffectDesc_1 = {
    Text = "Maestria em Domínios +12"
  },
  TrinketSuitEffect_18338_SuitEffectDesc_2 = {
    Text = "O escudo e a recuperação de vida do portador aumentam em 12%"
  },
  TrinketSuitEffect_18339_Name = {Text = "Antinomia"},
  TrinketSuitEffect_18339_SuitEffectDesc_1 = {
    Text = "Nível de recarga de chave de prata +7.2"
  },
  TrinketSuitEffect_18339_SuitEffectDesc_2 = {
    Text = "<TeamUnique:Equipe Única>: O Aliemus Base do portador aumenta em +20. A Taxa de Crítico, Dano crítico, Escudo do personagem e Recuperar vida das Cartas de comando do portador aumentam em 20%."
  },
  TrinketSuitEffect_18340_Name = {
    Text = "Forma orgânica"
  },
  TrinketSuitEffect_18340_SuitEffectDesc_1 = {
    Text = "Sigilo Negro Caiu +3.6%"
  },
  TrinketSuitEffect_18340_SuitEffectDesc_2 = {
    Text = "<TeamUnique: Equipe Única>. No início da exploração, reduz até 100% de Resistência à Morte. Cada 1% reduzido aumenta a Fúria do portador em 0,15%."
  },
  TrinketSuitEffect_18341_Name = {
    Text = "Pulsação Escarlate"
  },
  TrinketSuitEffect_18341_SuitEffectDesc_1 = {
    Text = "Dano Crítico +7,2%"
  },
  TrinketSuitEffect_18341_SuitEffectDesc_2 = {
    Text = "Após liberar a chave, o portador ganha 30% de taxa crítica temporária"
  },
  TrinketSuitEffect_18342_Name = {
    Text = "Padrão Mystik SSR"
  },
  TrinketSuitEffect_18342_SuitEffectDesc_1 = {
    Text = "Resistência à Morte +16.8%"
  },
  TrinketSuitEffect_18342_SuitEffectDesc_2 = {
    Text = "O dano, cura e escudo causado pelo equipador aumentam em 15%"
  },
  TrinketSuitEffect_18343_Name = {
    Text = "Pacto padrão R"
  },
  TrinketSuitEffect_18343_SuitEffectDesc_1 = {
    Text = "Resistência à Morte +16.8%"
  },
  TrinketSuitEffect_18343_SuitEffectDesc_2 = {
    Text = "O dano, cura e escudo causado pelo equipador aumentam em 15%"
  },
  TrinketSuitEffect_18344_Name = {
    Text = "Descida Mecânica"
  },
  TrinketSuitEffect_18344_SuitEffectDesc_1 = {
    Text = "Maestria em Domínios +12"
  },
  TrinketSuitEffect_18344_SuitEffectDesc_2 = {
    Text = "No primeiro turno de cada batalha, ganha 1 ponto de aritmética; em batalhas contra chefes, ganha 1 ponto de aritmética a cada 4 turnos"
  },
  TrinketSuitEffect_18345_Name = {
    Text = "Cerimônia de Fotossíntese"
  },
  TrinketSuitEffect_18345_SuitEffectDesc_1 = {
    Text = "Dano potencializado +7.2%"
  },
  TrinketSuitEffect_18345_SuitEffectDesc_2 = {
    Text = "<TeamUnique: Equipe Única>: Após a Carta de comando do portador entrar no Espaço Hiperdimensional, a Fusão de embriões aumenta em +25~50. Quanto menor a vida atual, maior será o aumento da Fusão de embriões."
  },
  TrinketSuitEffect_18346_Name = {
    Text = "Reevolução"
  },
  TrinketSuitEffect_18346_SuitEffectDesc_1 = {
    Text = "Nível de recarga de loucura +2.4"
  },
  TrinketSuitEffect_18346_SuitEffectDesc_2 = {
    Text = "<TeamUnique:Equipe Única>: Ao começar a exploração, ganha 35 pontos de Fúria. Após usar a Fúria Explosiva nesta batalha, ao final de cada turno, ganha 2 pontos de Fúria. Esse efeito pode se acumular até 3 vezes."
  },
  TrinketSuitEffect_18347_Name = {
    Text = "Drenagem de Vitalidade"
  },
  TrinketSuitEffect_18347_SuitEffectDesc_1 = {
    Text = "Nível de recarga de chave de prata +7.2"
  },
  TrinketSuitEffect_18347_SuitEffectDesc_2 = {
    Text = "<TeamUnique: Equipe Única>: Ao final do turno, ganha Energia de chave equivalente a 200% da Recarregar Chave de Prata do portador. Se o Domínio atual for \"Carne e sangue\", o Efeito muda para: para cada 5 pontos de Recarregar Chave de Prata, Fusão de embriões +1."
  },
  TrinketSuitEffect_18348_Name = {
    Text = "Sonho da medicina"
  },
  TrinketSuitEffect_18348_SuitEffectDesc_1 = {
    Text = "Dano forte +4.8%"
  },
  TrinketSuitEffect_18348_SuitEffectDesc_2 = {
    Text = "<TeamUnique:Equipe Única>: Perde 8 Marcas Negras após o final da batalha. No início da batalha, embaralha uma cópia original de cada uma das Cartas de comando inatas do portador (exceto golpear e Defesa) no Mazo de robo."
  },
  TrinketSuitEffect_18349_Name = {Text = "Slime Doce"},
  TrinketSuitEffect_18349_SuitEffectDesc_1 = {
    Text = "Resistência à Morte +25.2%"
  },
  TrinketSuitEffect_18349_SuitEffectDesc_2 = {
    Text = "<TeamUnique:Equipe Única>. Se \"Aniquilação\" for desencadeada e a Postura de Tentáculo for alternada dentro de 1 turno, o Escudo do personagem, Recuperar e Dano Final do portador +25% neste turno, com um intervalo de 3 turnos."
  },
  TrinketSuitEffect_18350_Name = {
    Text = "Gato do teatro (incompleto)"
  },
  TrinketSuitEffect_18350_SuitEffectDesc_1 = {
    Text = "Resistência à Morte +16.8%"
  },
  TrinketSuitEffect_18350_SuitEffectDesc_2 = {
    Text = "Dano do portador em inimigos com mais de 75% de vida é sempre crítico"
  },
  TrinketSuitEffect_18351_Name = {
    Text = "Anel das 36 Salas"
  },
  TrinketSuitEffect_18351_SuitEffectDesc_1 = {
    Text = "Nível de recarga de loucura +2.4"
  },
  TrinketSuitEffect_18351_SuitEffectDesc_2 = {
    Text = "<TeamUnique: Equipe Única>. O limite de Energia de chave e o custo de Energia da Chave de Prata da Ordem de chave aumentam em +200. A Taxa de Crítico, Dano crítico, Escudo do personagem e Recuperar vida da Fúria Explosiva aumentam em +30%."
  },
  TrinketSuitEffect_18352_Name = {
    Text = "Gêmeos Distorcidos·Branco"
  },
  TrinketSuitEffect_18352_SuitEffectDesc_1 = {
    Text = "Resistência à Morte +16.8%"
  },
  TrinketSuitEffect_18352_SuitEffectDesc_2 = {
    Text = "Após o início do turno par, adicione a \"Defesa\" de um portador com <NothingnessIconKeywords:Nada> e <DepleteIconKeywords:Consumo> à mão."
  },
  TrinketSuitEffect_18353_Name = {
    Text = "Abraço Escarlate"
  },
  TrinketSuitEffect_18353_SuitEffectDesc_1 = {
    Text = "Taxa crítica +4,8%"
  },
  TrinketSuitEffect_18353_SuitEffectDesc_2 = {
    Text = "Ao causar dano, o equipador ganha 35 pontos de s-energia; se causar dano crítico, isso é alterado para 70 pontos de s-energia, podendo ser ativado no máximo 3 vezes por turno"
  },
  TrinketSuitEffect_18354_Name = {
    Text = "Pacto padrão SR"
  },
  TrinketSuitEffect_18354_SuitEffectDesc_1 = {
    Text = "Resistência à Morte +16.8%"
  },
  TrinketSuitEffect_18354_SuitEffectDesc_2 = {
    Text = "O dano, cura e escudo causado pelo equipador aumentam em 15%"
  },
  TrinketSuitEffect_18355_Name = {
    Text = "Apocalipse Imaculado"
  },
  TrinketSuitEffect_18355_SuitEffectDesc_1 = {
    Text = "Nível de recarga de chave de prata +7.2"
  },
  TrinketSuitEffect_18355_SuitEffectDesc_2 = {
    Text = "<TeamUnique: Equipe Única>: Após usar Ordem de chave, recupera Vida igual a 12% da Constituição do portador, aumentando conforme a proporção de Pontos de vida perdidos, até 24% da Constituição do portador."
  },
  TrinketSuitEffect_18356_Name = {
    Text = "Lobo das estepes"
  },
  TrinketSuitEffect_18356_SuitEffectDesc_1 = {
    Text = "Dano forte +4.8%"
  },
  TrinketSuitEffect_18356_SuitEffectDesc_2 = {
    Text = "O dano básico causado pelo portador aumenta em 20%, e o <IntoxicationIconKeywords:veneno> e <RetaliateIconKeywords:balcão> causados aumentam em 10%"
  },
  TrinketSuitEffect_18357_Name = {
    Text = "Festa Distante"
  },
  TrinketSuitEffect_18357_SuitEffectDesc_1 = {
    Text = "Sigilo Negro Caiu +3.6%"
  },
  TrinketSuitEffect_18357_SuitEffectDesc_2 = {
    Text = "Exploração começa e ganha 10 selos negros. O portador aumenta o escudo em 60% quando usa \"defesa\""
  },
  TrinketSuitEffect_18358_Name = {
    Text = "Gêmeos Distorcidos·preto"
  },
  TrinketSuitEffect_18358_SuitEffectDesc_1 = {
    Text = "Taxa crítica +4,8%"
  },
  TrinketSuitEffect_18358_SuitEffectDesc_2 = {
    Text = "No início dos turnos ímpares, adicione uma \"golpe\" do portador contendo <NothingnessIconKeywords:ilusão> e <DepleteIconKeywords:exausto> à mão"
  },
  TrinketSuitEffect_18359_Name = {
    Text = "Crisálida da jovem"
  },
  TrinketSuitEffect_18359_SuitEffectDesc_1 = {
    Text = "Taxa de Crítico +7.2%"
  },
  TrinketSuitEffect_18359_SuitEffectDesc_2 = {
    Text = "<TeamUnique:Equipe Única>. O portador ganha 8% de Dano Crítico Temporário para cada tentáculo após consumir um embrião pela primeira vez em cada turno, até 80%."
  },
  TrinketSuitEffect_18360_Name = {
    Text = "Sussurros do Cemitério"
  },
  TrinketSuitEffect_18360_SuitEffectDesc_1 = {
    Text = "Resistência à Morte +16.8%"
  },
  TrinketSuitEffect_18360_SuitEffectDesc_2 = {
    Text = "No início da fase, <DeathResistanceIconKeywords:resistência à morte> aumenta em 25%. Após ativar a resistência à morte, o portador ganha 50 pontos de loucura"
  },
  TrinketSuitEffect_99234_Name = {Text = "humus"},
  TrinketSuitEffect_99234_SuitEffectDesc_1 = {
    Text = "Texto temporário"
  },
  TrinketSuitEffect_99234_SuitEffectDesc_2 = {
    Text = "Texto temporário"
  },
  TrinketSuitEffect_99235_Name = {Text = "Ascensão"},
  TrinketSuitEffect_99235_SuitEffectDesc_1 = {
    Text = "Texto temporário"
  },
  TrinketSuitEffect_99235_SuitEffectDesc_2 = {
    Text = "Texto temporário"
  },
  TrinketSuitEffect_99236_Name = {Text = "Estige"},
  TrinketSuitEffect_99236_SuitEffectDesc_1 = {
    Text = "Texto temporário"
  },
  TrinketSuitEffect_99236_SuitEffectDesc_2 = {
    Text = "Texto temporário"
  }
})
return Text_TrinketSuitEffect
