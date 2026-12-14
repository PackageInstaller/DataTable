__reload_all = true
local System = require("System.System")
local readonly = System.readonly
local Text_Task = readonly({
  Task_100331_Desc = {
    Text = "Complete 1 vitória nesta temporada"
  },
  Task_100331_Name = {Text = "1 vitória"},
  Task_100332_Desc = {
    Text = "Complete 10 vitórias nesta temporada"
  },
  Task_100332_Name = {
    Text = "10 vitórias"
  },
  Task_100333_Desc = {
    Text = "Complete 6 vitórias nesta temporada"
  },
  Task_100333_Name = {
    Text = "6 vitórias"
  },
  Task_100334_Desc = {
    Text = "Complete 3 vitórias nesta temporada"
  },
  Task_100334_Name = {
    Text = "3 vitórias"
  },
  Task_100523_Desc = {
    Text = "Completar a consciência errante \"Ilustração do Mundo Distorcido\""
  },
  Task_100523_Name = {
    Text = "Devaneio da Realidade"
  },
  Task_100576_Desc = {
    Text = "A cada 1 turno de batalha, a pontuação de investigação diminui 20 pontos."
  },
  Task_100576_Name = {
    Text = "ampulheta de tempo<size=20><color=#747474>Cada vez que passar 1 turno de batalha, a pontuação de investigação reduz em 20 pontos</color></size>"
  },
  Task_10143_Desc = {
    Text = "Concluir em 72 turnos"
  },
  Task_10143_Name = {
    Text = "Concluir em 72 turnos"
  },
  Task_10144_Desc = {
    Text = "Concluir em 79 turnos"
  },
  Task_10144_Name = {
    Text = "Concluir em 79 turnos"
  },
  Task_10145_Desc = {
    Text = "Concluir com menos de 40 movimentos"
  },
  Task_10145_Name = {
    Text = "Estratégia"
  },
  Task_10146_Desc = {
    Text = "≤ 1 sintoma ao concluir"
  },
  Task_10146_Name = {Text = "Revigorado"},
  Task_10147_Desc = {
    Text = "≤ 1 sintoma ao concluir"
  },
  Task_10147_Name = {Text = "Revigorado"},
  Task_10148_Desc = {
    Text = "Concluir em 31 turnos"
  },
  Task_10148_Name = {
    Text = "Concluir em 31 turnos"
  },
  Task_10149_Desc = {
    Text = "Concluir em 40 turnos"
  },
  Task_10149_Name = {
    Text = "Concluir em 40 turnos"
  },
  Task_10150_Desc = {
    Text = "Concluir em 47 turnos"
  },
  Task_10150_Name = {
    Text = "Concluir em 47 turnos"
  },
  Task_10151_Desc = {
    Text = "Concluir em 58 turnos"
  },
  Task_10151_Name = {
    Text = "Concluir em 58 turnos"
  },
  Task_10152_Desc = {
    Text = "Concluir em 65 turnos"
  },
  Task_10152_Name = {
    Text = "Concluir em 65 turnos"
  },
  Task_10153_Desc = {
    Text = "Elimine o Monstro Corrosivo"
  },
  Task_10153_Name = {Text = "Alvo"},
  Task_10154_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10154_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10155_Desc = {
    Text = "Complete em até 18 passos"
  },
  Task_10155_Name = {
    Text = "Estratégia"
  },
  Task_10156_Desc = {
    Text = "≤ 3 sintomas ao concluir"
  },
  Task_10156_Name = {Text = "Revigorado"},
  Task_10157_Desc = {
    Text = "Ter pelo menos 100 sigilos negros ao passar"
  },
  Task_10157_Name = {
    Text = "Usar na próxima rodada"
  },
  Task_10158_Desc = {
    Text = "Derrote pelo menos 2 despertadores do caos para completar"
  },
  Task_10158_Name = {
    Text = "Caos é a Escada"
  },
  Task_10159_Desc = {
    Text = "Vença a batalha final em até 8 turnos"
  },
  Task_10159_Name = {
    Text = "Acabe rápido"
  },
  Task_10160_Desc = {
    Text = "≥ 2 criações ao concluir"
  },
  Task_10160_Name = {
    Text = "Poder de Criação"
  },
  Task_10161_Desc = {
    Text = "Derrote pelo menos 2 despertadores do caos para completar"
  },
  Task_10161_Name = {
    Text = "Caos é a Escada"
  },
  Task_10162_Desc = {
    Text = "Despertar todos os Despertos ao concluir"
  },
  Task_10162_Name = {
    Text = "Chegada Final"
  },
  Task_10163_Desc = {
    Text = "≥ 4 criações ao concluir"
  },
  Task_10163_Name = {
    Text = "Poder de Criação"
  },
  Task_10164_Desc = {
    Text = "Passar fase"
  },
  Task_10164_Name = {
    Text = "Concluir fase"
  },
  Task_10165_Desc = {
    Text = "Alcançar nível 5 de afinidade com 8 ativadores"
  },
  Task_10165_Name = {
    Text = "Parceiro em sintonia IV"
  },
  Task_10166_Desc = {
    Text = "Sincronização com 12 corpos despertadores atingiu o nível 3"
  },
  Task_10166_Name = {
    Text = "Parceiro em sintonia V"
  },
  Task_10167_Desc = {
    Text = "Concluir com menos de 45 movimentos"
  },
  Task_10167_Name = {
    Text = "Estratégia"
  },
  Task_10168_Desc = {
    Text = "Concluir em 17 turnos"
  },
  Task_10168_Name = {
    Text = "Concluir em 17 turnos"
  },
  Task_10169_Desc = {
    Text = "Possui 20 Despertos"
  },
  Task_10169_Name = {
    Text = "Lutar lado a lado II"
  },
  Task_10170_Desc = {
    Text = "Possui 30 Despertos"
  },
  Task_10170_Name = {
    Text = "Lutar lado a lado III"
  },
  Task_10171_Desc = {
    Text = "Realizar 300 cerimônias de despertar"
  },
  Task_10171_Name = {
    Text = "Gênio Guardião de Segredos IV"
  },
  Task_10172_Desc = {
    Text = "Possui 10 Despertos"
  },
  Task_10172_Name = {
    Text = "Lutar lado a lado"
  },
  Task_10173_Desc = {
    Text = "Alcançar nível 5 de afinidade com 4 ativadores"
  },
  Task_10173_Name = {
    Text = "Parceiro em sintonia II"
  },
  Task_10174_Desc = {
    Text = "Recupere a carteira"
  },
  Task_10174_Name = {Text = "Alvo"},
  Task_10175_Desc = {
    Text = "Possui 40 Despertos"
  },
  Task_10175_Name = {
    Text = "Lutar lado a lado IV"
  },
  Task_10176_Desc = {
    Text = "Alcançar nível 3 de afinidade com 4 ativadores"
  },
  Task_10176_Name = {
    Text = "Parceiro em sintonia"
  },
  Task_10177_Desc = {
    Text = "Conclua 400 vezes Ruínas de Ponape"
  },
  Task_10177_Name = {
    Text = "Bênção de Bonaparte IV"
  },
  Task_10178_Desc = {
    Text = "Conclua 600 vezes Ruínas de Ponape"
  },
  Task_10178_Name = {
    Text = "Bênção de Bonaparte V"
  },
  Task_10179_Desc = {
    Text = "Conclua 50 vezes Covil dos Vermes"
  },
  Task_10179_Name = {
    Text = "Criador de Vermes"
  },
  Task_10180_Desc = {
    Text = "Conclua 100 vezes Covil dos Vermes"
  },
  Task_10180_Name = {
    Text = "Criador de Vermes II"
  },
  Task_10181_Desc = {
    Text = "Conclua 200 vezes Covil dos Vermes"
  },
  Task_10181_Name = {
    Text = "Criador de Vermes III"
  },
  Task_10182_Desc = {
    Text = "Conclua 400 vezes Covil dos Vermes"
  },
  Task_10182_Name = {
    Text = "Criador de Vermes IV"
  },
  Task_10183_Desc = {
    Text = "Conclua 600 vezes Covil dos Vermes"
  },
  Task_10183_Name = {
    Text = "Criador de Vermes V"
  },
  Task_10184_Desc = {
    Text = "Concluir 1 vez Existência Transcendental"
  },
  Task_10184_Name = {
    Text = "Sobre o Nascimento Secreto"
  },
  Task_10185_Desc = {
    Text = "Concluir 10 vezes Existência Transcendental"
  },
  Task_10185_Name = {
    Text = "Sobre o Nascimento Secreto II"
  },
  Task_10186_Desc = {
    Text = "Concluir 25 vezes Existência Transcendental"
  },
  Task_10186_Name = {
    Text = "Sobre o Nascimento Secreto III"
  },
  Task_10187_Desc = {
    Text = "Complete o capítulo 3 do evento de investigação \"Cuidado com os cães\""
  },
  Task_10187_Name = {
    Text = "Broto nascido nas estrelas"
  },
  Task_10188_Desc = {
    Text = "Passe por no máximo 6 batalhas"
  },
  Task_10188_Name = {
    Text = "Rompimento preciso"
  },
  Task_10189_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_10189_Name = {
    Text = "Segurança em Primeiro Lugar"
  },
  Task_10190_Desc = {
    Text = "≤ 1 sintoma ao concluir"
  },
  Task_10190_Name = {Text = "Revigorado"},
  Task_10191_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10191_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10192_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10192_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10193_Desc = {
    Text = "Encontre Jenkins"
  },
  Task_10193_Name = {Text = "Alvo"},
  Task_10194_Desc = {
    Text = "Concluir \"Refinamento de Poção\" na dificuldade I"
  },
  Task_10194_Name = {Text = "Missão 3"},
  Task_10195_Desc = {
    Text = "Completar 2 vezes a tarefa de envio"
  },
  Task_10195_Name = {Text = "Missão 2"},
  Task_10196_Desc = {
    Text = "Despertar acumulado 40 vezes"
  },
  Task_10196_Name = {Text = "Missão 1"},
  Task_10197_Desc = {
    Text = "Ressoar 5 vezes no Capítulo 1"
  },
  Task_10197_Name = {Text = "Missão 5"},
  Task_10198_Desc = {
    Text = "4 despertadores no nível 10"
  },
  Task_10198_Name = {Text = "Missão 4"},
  Task_10199_Desc = {
    Text = "Derrote pelo menos 2 despertadores do caos para completar"
  },
  Task_10199_Name = {
    Text = "Caos é a Escada"
  },
  Task_10200_Desc = {
    Text = "≤ 1 sintoma ao concluir"
  },
  Task_10200_Name = {Text = "Revigorado"},
  Task_10201_Desc = {
    Text = "Fugir da sala de energia"
  },
  Task_10201_Name = {Text = "Alvo"},
  Task_10202_Desc = {
    Text = "Ter pelo menos 8 cartões de oração ao passar"
  },
  Task_10202_Name = {
    Text = "Poder da oração"
  },
  Task_10203_Desc = {
    Text = "Derrote pelo menos 2 despertadores do caos para completar"
  },
  Task_10203_Name = {
    Text = "Caos é a Escada"
  },
  Task_10204_Desc = {
    Text = "Ir para o Local de Investigação"
  },
  Task_10204_Name = {Text = "Alvo"},
  Task_10205_Desc = {
    Text = "Vença a batalha final em até 8 turnos"
  },
  Task_10205_Name = {
    Text = "Acabe rápido"
  },
  Task_10206_Desc = {
    Text = "Derrote pelo menos 2 despertadores do caos para completar"
  },
  Task_10206_Name = {
    Text = "Caos é a Escada"
  },
  Task_10207_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_10207_Name = {
    Text = "Segurança em Primeiro Lugar"
  },
  Task_10208_Desc = {
    Text = "Concluir com menos de 35 movimentos"
  },
  Task_10208_Name = {
    Text = "Estratégia"
  },
  Task_10209_Desc = {
    Text = "≥ 4 criações ao concluir"
  },
  Task_10209_Name = {
    Text = "Poder de Criação"
  },
  Task_10210_Desc = {
    Text = "Gaste 180 menofim"
  },
  Task_10210_Name = {
    Text = "Consumir Energia"
  },
  Task_10211_Desc = {
    Text = "Livrar-se das crianças no caminho"
  },
  Task_10211_Name = {Text = "Alvo"},
  Task_10212_Desc = {
    Text = "Concluir todas as missões da fase para receber a recompensa"
  },
  Task_10212_Name = {
    Text = "Primeira Fase"
  },
  Task_10213_Desc = {
    Text = "Rastrear Dafdell através das dimensões"
  },
  Task_10213_Name = {Text = "Alvo"},
  Task_10215_Desc = {
    Text = "Vença a batalha final em 6 turnos"
  },
  Task_10215_Name = {
    Text = "Vença a batalha final em 6 turnos"
  },
  Task_10216_Desc = {
    Text = "Passar fase"
  },
  Task_10216_Name = {
    Text = "Concluir fase"
  },
  Task_10217_Desc = {
    Text = "Vença em 15 rodadas na batalha final com pressão inferior a 500"
  },
  Task_10217_Name = {
    Text = "Vença em 15 rodadas na batalha final com pressão abaixo de 500"
  },
  Task_10218_Desc = {
    Text = "Possui 4 Despertos de nível 20 da Carne"
  },
  Task_10218_Name = {
    Text = "Senhor da Carne II"
  },
  Task_10219_Desc = {
    Text = "Siga Murphy"
  },
  Task_10219_Name = {Text = "Alvo"},
  Task_10220_Desc = {
    Text = "Passar fase"
  },
  Task_10220_Name = {
    Text = "Concluir fase"
  },
  Task_10221_Desc = {
    Text = "Passar fase"
  },
  Task_10221_Name = {
    Text = "Concluir fase"
  },
  Task_10222_Desc = {
    Text = "Jogar 50 cartas acumuladas"
  },
  Task_10223_Desc = {
    Text = "Procurar pistas do Caçador de Crânios"
  },
  Task_10223_Name = {Text = "Alvo"},
  Task_10224_Desc = {
    Text = "Passar fase"
  },
  Task_10224_Name = {
    Text = "Concluir fase"
  },
  Task_10226_Desc = {
    Text = "Passar fase"
  },
  Task_10226_Name = {
    Text = "Concluir fase"
  },
  Task_10228_Desc = {
    Text = "Procurar o capitão"
  },
  Task_10228_Name = {Text = "Alvo"},
  Task_10229_Desc = {
    Text = "Passar fase"
  },
  Task_10229_Name = {
    Text = "Concluir fase"
  },
  Task_10230_Desc = {
    Text = "Aperte o \"cão infernal\""
  },
  Task_10230_Name = {Text = "Alvo"},
  Task_10231_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_10231_Name = {
    Text = "Acabe rápido"
  },
  Task_10232_Desc = {
    Text = "Passar fase"
  },
  Task_10232_Name = {
    Text = "Concluir fase"
  },
  Task_10233_Desc = {
    Text = "Passar fase"
  },
  Task_10233_Name = {
    Text = "Concluir fase"
  },
  Task_10234_Desc = {
    Text = "Passar fase"
  },
  Task_10234_Name = {
    Text = "Concluir fase"
  },
  Task_10235_Desc = {
    Text = "Investigue 60 vezes a Imagem Residual do Abismo"
  },
  Task_10235_Name = {
    Text = "Ruínas do Mar Profundo III"
  },
  Task_10236_Desc = {
    Text = "Investigue 30 vezes a Imagem Residual do Abismo"
  },
  Task_10236_Name = {
    Text = "Ruínas do Mar Profundo II"
  },
  Task_10237_Desc = {
    Text = "Investigue 120 vezes a Imagem Residual Turva"
  },
  Task_10237_Name = {
    Text = "Ruínas do Caos IV"
  },
  Task_10238_Desc = {
    Text = "Investigue 60 vezes a Imagem Residual Turva"
  },
  Task_10238_Name = {
    Text = "Ruínas do Caos III"
  },
  Task_10239_Desc = {
    Text = "Investigue 15 vezes a Imagem Residual do Abismo"
  },
  Task_10239_Name = {
    Text = "Ruínas do Mar Profundo"
  },
  Task_10240_Desc = {
    Text = "Investigue 240 vezes a Imagem Residual Turva"
  },
  Task_10240_Name = {
    Text = "Ruínas do Caos V"
  },
  Task_10241_Desc = {
    Text = "Conclua 600 vezes Refinamento de Reagentes"
  },
  Task_10241_Name = {
    Text = "Mestre de Modulação V"
  },
  Task_10242_Desc = {
    Text = "Conclua 400 vezes Refinamento de Reagentes"
  },
  Task_10242_Name = {
    Text = "Mestre de Modulação IV"
  },
  Task_10243_Desc = {
    Text = "Investigue 30 vezes a Imagem Residual Turva"
  },
  Task_10243_Name = {
    Text = "Ruínas do Caos II"
  },
  Task_10244_Desc = {
    Text = "Investigue 15 vezes a Imagem Residual Turva"
  },
  Task_10244_Name = {
    Text = "Ruínas do Caos"
  },
  Task_10245_Desc = {
    Text = "Proteger Jenkins"
  },
  Task_10245_Name = {Text = "Alvo"},
  Task_10246_Desc = {
    Text = "Louco que Bloqueia Mutação"
  },
  Task_10246_Name = {Text = "Alvo"},
  Task_10247_Desc = {
    Text = "Concluir todas as missões da fase para receber a recompensa"
  },
  Task_10247_Name = {
    Text = "Terceira Fase"
  },
  Task_10248_Desc = {
    Text = "Encontre uma ferramenta para abrir a escotilha"
  },
  Task_10248_Name = {Text = "Alvo"},
  Task_10249_Desc = {
    Text = "Fugir do perigo"
  },
  Task_10249_Name = {Text = "Alvo"},
  Task_10250_Desc = {
    Text = "No final da fase, passe por pelo menos 2 tipos de eventos"
  },
  Task_10250_Name = {
    Text = "Tipo de gatilho de nó"
  },
  Task_10251_Desc = {
    Text = "Concluir sem usar acampamento para recuperar vida"
  },
  Task_10251_Name = {
    Text = "Desafio Especial"
  },
  Task_10252_Desc = {
    Text = "Termine a batalha final com pelo menos 50% de vida restante"
  },
  Task_10252_Name = {
    Text = "Requisitos de vida na batalha final"
  },
  Task_10253_Desc = {
    Text = "Mínimo de 2 cartas de sintoma para completar"
  },
  Task_10253_Name = {
    Text = "Planejamento de deck"
  },
  Task_10254_Desc = {
    Text = "Máximo de 2 cartas de sintoma para completar"
  },
  Task_10254_Name = {
    Text = "Planejamento de deck"
  },
  Task_10255_Desc = {
    Text = "Complete com pelo menos 30 passos"
  },
  Task_10255_Name = {
    Text = "Planejamento de rotas"
  },
  Task_10256_Desc = {
    Text = "Complete com no máximo 25 passos"
  },
  Task_10256_Name = {
    Text = "Planejamento de rotas"
  },
  Task_10258_Desc = {
    Text = "Passar fase"
  },
  Task_10258_Name = {
    Text = "Concluir fase"
  },
  Task_10259_Desc = {
    Text = "Número de vezes que o estado foi removido por instrução (exemplo: fraqueza dissipada com sucesso duas vezes)"
  },
  Task_10259_Name = {
    Text = "Efeitos de batalha"
  },
  Task_10260_Desc = {
    Text = "Número de vezes que o estado foi adicionado por instrução (exemplo: fraqueza adicionada com sucesso uma vez)"
  },
  Task_10260_Name = {
    Text = "Efeitos de batalha"
  },
  Task_10265_Desc = {
    Text = "Repele o Caçador de Crânios"
  },
  Task_10265_Name = {Text = "Alvo"},
  Task_10266_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_10266_Name = {
    Text = "Segurança em Primeiro Lugar"
  },
  Task_10267_Desc = {
    Text = "Passe por no máximo 3 batalhas"
  },
  Task_10267_Name = {
    Text = "Rompimento preciso"
  },
  Task_10268_Desc = {
    Text = "Ter pelo menos 50 sigilos negros ao passar"
  },
  Task_10268_Name = {
    Text = "Usar na próxima rodada"
  },
  Task_10269_Desc = {
    Text = "≤ 1 sintoma ao concluir"
  },
  Task_10269_Name = {Text = "Revigorado"},
  Task_10270_Desc = {
    Text = "Ter pelo menos 8 cartões de oração ao passar"
  },
  Task_10270_Name = {
    Text = "Poder da oração"
  },
  Task_10271_Desc = {
    Text = "Complete em até 28 passos"
  },
  Task_10271_Name = {
    Text = "Estratégia"
  },
  Task_10272_Desc = {
    Text = "O total de batalhas resultou em 4 ou menos vezes de exaltação"
  },
  Task_10272_Name = {
    Text = "Calma e Elegância"
  },
  Task_10273_Desc = {
    Text = "Despertar todos os Despertos ao concluir"
  },
  Task_10273_Name = {
    Text = "Chegada Final"
  },
  Task_10274_Desc = {
    Text = "≥ 4 criações ao concluir"
  },
  Task_10274_Name = {
    Text = "Poder de Criação"
  },
  Task_10275_Desc = {
    Text = "Concluir em 73 turnos"
  },
  Task_10275_Name = {
    Text = "Concluir em 73 turnos"
  },
  Task_10276_Desc = {
    Text = "Entrar no Porão"
  },
  Task_10276_Name = {Text = "Alvo"},
  Task_10277_CompleteCondDesc = {
    Text = "Nível total do despacho >= {s1}"
  },
  Task_10277_Desc = {
    Text = "Sentar na biblioteca não te dará mais despertadores.\nParta, mova suas pernas e busque a chance de um em um milhão na natureza"
  },
  Task_10277_Name = {
    Text = "Missão de Investigação: Rastro de Mithril"
  },
  Task_10278_Desc = {
    Text = "≤ 1 sintoma ao concluir"
  },
  Task_10278_Name = {Text = "Revigorado"},
  Task_10279_Desc = {
    Text = "Concluir com menos de 45 movimentos"
  },
  Task_10279_Name = {
    Text = "Estratégia"
  },
  Task_10280_Desc = {
    Text = "Complete em até 30 passos"
  },
  Task_10280_Name = {
    Text = "Estratégia"
  },
  Task_10281_Desc = {
    Text = "Edifique um despertador do reino ultra para o estágio 2"
  },
  Task_10281_Name = {
    Text = "Domínio Superdimensional II"
  },
  Task_10282_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_10282_Name = {
    Text = "Segurança em Primeiro Lugar"
  },
  Task_10283_Desc = {
    Text = "Concluir todas as missões da fase para receber a recompensa"
  },
  Task_10283_Name = {
    Text = "Quinta fase"
  },
  Task_10284_Desc = {
    Text = "Vença a batalha final em 17 turnos"
  },
  Task_10284_Name = {
    Text = "Vença a batalha final em 17 turnos"
  },
  Task_10285_Desc = {
    Text = "Gaste 10000000 rosa dourada"
  },
  Task_10285_Name = {
    Text = "Esbanjar dinheiro V"
  },
  Task_10287_Desc = {
    Text = "Gaste 5000000 rosa dourada"
  },
  Task_10287_Name = {
    Text = "Esbanjar dinheiro IV"
  },
  Task_10288_Desc = {
    Text = "Vença a batalha final em 15 turnos"
  },
  Task_10288_Name = {
    Text = "Vença a batalha final em 15 turnos"
  },
  Task_10289_Desc = {
    Text = "Passe por no máximo 5 batalhas"
  },
  Task_10289_Name = {
    Text = "Rompimento preciso"
  },
  Task_10290_Desc = {
    Text = "Procurar vozes nos cantos"
  },
  Task_10290_Name = {Text = "Alvo"},
  Task_10292_Desc = {
    Text = "Login acumulado 90 dias"
  },
  Task_10292_Name = {
    Text = "Persistência"
  },
  Task_10293_Desc = {
    Text = "Login acumulado 60 dias"
  },
  Task_10293_Name = {
    Text = "Vindo do outro lado"
  },
  Task_10294_Desc = {
    Text = "Derrote pelo menos 2 despertadores do caos para completar"
  },
  Task_10294_Name = {
    Text = "Caos é a Escada"
  },
  Task_10295_Desc = {
    Text = "Livrar-se da mulher misteriosa"
  },
  Task_10295_Name = {Text = "Alvo"},
  Task_10297_Desc = {
    Text = "Derrote pelo menos 2 despertadores do caos para completar"
  },
  Task_10297_Name = {
    Text = "Caos é a Escada"
  },
  Task_10298_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_10298_Name = {
    Text = "Acabe rápido"
  },
  Task_10301_Desc = {
    Text = "Elimine o cão infernal"
  },
  Task_10301_Name = {Text = "Alvo"},
  Task_10302_CompleteCondDesc = {
    Text = "Nível total do despacho >= {s1}"
  },
  Task_10302_Desc = {
    Text = "Caos é a lei natural, ordem é uma ilusão humana"
  },
  Task_10302_Name = {
    Text = "Tarefa de pesquisa: Poema branco"
  },
  Task_10302_UnlockCondDesc = {
    Text = "Guardião desbloqueado no nível 25"
  },
  Task_10303_Desc = {
    Text = "Guardião atingiu o nível 35"
  },
  Task_10303_Name = {
    Text = "Treinamento do Guardião IV"
  },
  Task_10305_Desc = {
    Text = "Alcançar nível 3 de afinidade com 8 ativadores"
  },
  Task_10305_Name = {
    Text = "Parceiro em sintonia III"
  },
  Task_10307_Desc = {
    Text = "Passar por \"Domínio do Caos\" intervalo I"
  },
  Task_10307_Name = {Text = "Missão 5"},
  Task_10308_Desc = {
    Text = "Concluir qualquer teste de eco uma vez"
  },
  Task_10308_Name = {Text = "Missão 4"},
  Task_10309_Desc = {
    Text = "Concluir Dificuldade de Investigação de Cupom de Ouro I"
  },
  Task_10309_Name = {Text = "Missão 3"},
  Task_10310_Desc = {
    Text = "Eleve quatro despertos ao nível 20"
  },
  Task_10310_Name = {Text = "Missão 2"},
  Task_10311_Desc = {
    Text = "Concluir uma vez o mergulho fantasmal"
  },
  Task_10311_Name = {Text = "Missão 1"},
  Task_10313_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_10313_Name = {
    Text = "Segurança em Primeiro Lugar"
  },
  Task_10314_Desc = {
    Text = "Complete em até 30 passos"
  },
  Task_10314_Name = {
    Text = "Estratégia"
  },
  Task_10315_Desc = {
    Text = "Despertar todos os Despertos ao concluir"
  },
  Task_10315_Name = {
    Text = "Chegada Final"
  },
  Task_10316_Desc = {
    Text = "Derrote pelo menos 2 despertadores do caos para completar"
  },
  Task_10316_Name = {
    Text = "Caos é a Escada"
  },
  Task_10317_Desc = {
    Text = "≤ 3 sintomas ao concluir"
  },
  Task_10317_Name = {Text = "Revigorado"},
  Task_10318_Desc = {
    Text = "≥ 3 criações ao concluir"
  },
  Task_10318_Name = {
    Text = "Poder de Criação"
  },
  Task_10319_Desc = {
    Text = "Vença a batalha final em até 8 turnos"
  },
  Task_10319_Name = {
    Text = "Acabe rápido"
  },
  Task_10320_CompleteCondDesc = {
    Text = "Nível total do despacho >= {s1}"
  },
  Task_10320_Desc = {
    Text = "Coisas brilhantes não são necessariamente ouro, mas devem ser caras.\nDizem que mythag foi fundado por um grupo de alquimistas isolados, cujas ambições vão muito além de transformar pedra em ouro"
  },
  Task_10320_Name = {
    Text = "Tarefa de pesquisa: Notas de alquimia"
  },
  Task_10321_Desc = {
    Text = "Concluir com menos de 33 movimentos"
  },
  Task_10321_Name = {
    Text = "Estratégia"
  },
  Task_10322_Desc = {
    Text = "≥ 5 criações ao concluir"
  },
  Task_10322_Name = {
    Text = "Poder de Criação"
  },
  Task_10323_CompleteCondDesc = {
    Text = "Nível total do despacho >= {s1}"
  },
  Task_10323_Desc = {
    Text = "Em sentido estrito, despertadores também são uma forma de tecnologia de chip de prata.\nVocê deve se esforçar ao máximo para que eles não fiquem para trás"
  },
  Task_10323_Name = {
    Text = "Tarefa de pesquisa: Preparação de fórmulas"
  },
  Task_10324_Desc = {
    Text = "Repele o monstro deformado na sala do diretor"
  },
  Task_10324_Name = {Text = "Alvo"},
  Task_10325_Desc = {
    Text = "≥ 2 criações ao concluir"
  },
  Task_10325_Name = {
    Text = "Poder de Criação"
  },
  Task_10326_Desc = {
    Text = "Ter pelo menos 5 cartões de oração ao passar"
  },
  Task_10326_Name = {
    Text = "Poder da oração"
  },
  Task_10327_Desc = {
    Text = "≤ 2 sintomas ao concluir"
  },
  Task_10327_Name = {Text = "Revigorado"},
  Task_10328_Desc = {
    Text = "Passar fase"
  },
  Task_10328_Name = {
    Text = "Concluir fase"
  },
  Task_10329_Desc = {
    Text = "Passar fase"
  },
  Task_10329_Name = {
    Text = "Concluir fase"
  },
  Task_10330_Desc = {
    Text = "Complete em até 30 passos"
  },
  Task_10330_Name = {
    Text = "Estratégia"
  },
  Task_10331_Desc = {
    Text = "Passar fase"
  },
  Task_10331_Name = {
    Text = "Concluir fase"
  },
  Task_10332_Desc = {
    Text = "Vença a batalha final em 12 turnos"
  },
  Task_10332_Name = {
    Text = "Vença a batalha final em 12 turnos"
  },
  Task_10333_Desc = {
    Text = "Passar fase"
  },
  Task_10333_Name = {
    Text = "Concluir fase"
  },
  Task_10334_Desc = {
    Text = "Aumenta a habilidade do despertador em 3 vezes"
  },
  Task_10334_Name = {
    Text = "Entusiasta da arena (não ativado)"
  },
  Task_10335_Desc = {
    Text = "Concluir o reino sombrio VIII (incompleto)"
  },
  Task_10336_Desc = {
    Text = "Explorar os segredos do Asilo"
  },
  Task_10336_Name = {Text = "Alvo"},
  Task_10337_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10337_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10338_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10338_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10339_Desc = {
    Text = "Vença a batalha final em 7 turnos"
  },
  Task_10339_Name = {
    Text = "Vença a batalha final em 7 turnos"
  },
  Task_10340_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10340_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10341_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10341_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10342_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10342_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10343_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10343_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10344_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10344_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10345_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10345_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10346_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10346_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10347_Desc = {
    Text = "Edifique um despertador do reino ultra para o estágio 3"
  },
  Task_10347_Name = {
    Text = "Domínio Superdimensional III"
  },
  Task_10348_Desc = {
    Text = "Edifique um despertador do reino da carne para o estágio 3"
  },
  Task_10348_Name = {
    Text = "Maestria da Carne III"
  },
  Task_10349_Desc = {
    Text = "Edifique um despertador do reino do mar profundo para o estágio 3"
  },
  Task_10349_Name = {
    Text = "Domínio do Mar Profundo III"
  },
  Task_10350_Desc = {
    Text = "Edifique um despertador do reino do caos para o estágio 3"
  },
  Task_10350_Name = {
    Text = "Domínio do Caos III"
  },
  Task_10351_Desc = {
    Text = "Passar fase"
  },
  Task_10351_Name = {
    Text = "Concluir fase"
  },
  Task_10352_Desc = {
    Text = "Possui 4 Despertos de nível 40 da Carne"
  },
  Task_10352_Name = {
    Text = "Senhor da Carne IV"
  },
  Task_10353_Desc = {
    Text = "Passar fase"
  },
  Task_10353_Name = {
    Text = "Concluir fase"
  },
  Task_10354_Desc = {
    Text = "Passar fase"
  },
  Task_10354_Name = {
    Text = "Concluir fase"
  },
  Task_10355_Desc = {
    Text = "Passar fase"
  },
  Task_10355_Name = {
    Text = "Concluir fase"
  },
  Task_10356_Desc = {
    Text = "Alcance a Aigis"
  },
  Task_10356_Name = {Text = "Alvo"},
  Task_10357_Desc = {
    Text = "Passar fase"
  },
  Task_10357_Name = {
    Text = "Concluir fase"
  },
  Task_10358_Desc = {
    Text = "Vença a batalha final em 3 turnos"
  },
  Task_10358_Name = {
    Text = "Vença a batalha final em 3 turnos"
  },
  Task_10359_Desc = {
    Text = "Passar fase"
  },
  Task_10359_Name = {
    Text = "Concluir fase"
  },
  Task_10360_Desc = {
    Text = "Passar fase"
  },
  Task_10360_Name = {
    Text = "Concluir fase"
  },
  Task_10361_Desc = {
    Text = "Passar fase"
  },
  Task_10361_Name = {
    Text = "Concluir fase"
  },
  Task_10362_Desc = {
    Text = "Passar fase"
  },
  Task_10362_Name = {
    Text = "Concluir fase"
  },
  Task_10363_Desc = {
    Text = "Passar fase"
  },
  Task_10363_Name = {
    Text = "Concluir fase"
  },
  Task_10364_Desc = {
    Text = "Passar fase"
  },
  Task_10364_Name = {
    Text = "Concluir fase"
  },
  Task_10365_Desc = {
    Text = "Passar fase"
  },
  Task_10365_Name = {
    Text = "Concluir fase"
  },
  Task_10366_Desc = {
    Text = "Passar fase"
  },
  Task_10366_Name = {
    Text = "Concluir fase"
  },
  Task_10367_Desc = {
    Text = "Passar fase"
  },
  Task_10367_Name = {
    Text = "Concluir fase"
  },
  Task_10368_Desc = {
    Text = "Passar fase"
  },
  Task_10368_Name = {
    Text = "Concluir fase"
  },
  Task_10369_Desc = {
    Text = "Passar fase"
  },
  Task_10369_Name = {
    Text = "Concluir fase"
  },
  Task_10370_Desc = {
    Text = "Encontre 10 pontos de precipitação no Capítulo 2 da história principal \"@1@2\""
  },
  Task_10370_Desc2 = {
    Text = "Encontre 10 pontos de precipitação no Capítulo 2 da história principal \"Em Nome da Cera\""
  },
  Task_10370_Name2 = {
    Text = "Sussurros ocultos II"
  },
  Task_10371_Desc = {
    Text = "Encontre 9 pontos de precipitação no Capítulo 3 da história principal \"@1@2\""
  },
  Task_10371_Desc2 = {
    Text = "Encontre 9 pontos de análise do Capítulo 3 da linha principal \"Cuidado com os cães\""
  },
  Task_10371_Name2 = {
    Text = "Sussurros ocultos III"
  },
  Task_10372_Desc = {
    Text = "Completar 336 vezes a tarefa de envio"
  },
  Task_10372_Name = {
    Text = "Missão Especial V"
  },
  Task_10373_Desc = {
    Text = "Encontre 8 pontos de análise do Capítulo 1 da linha principal \"Segredo Oriental\""
  },
  Task_10373_Name = {
    Text = "Sussurros ocultos"
  },
  Task_10374_Desc = {
    Text = "Completar 84 tarefas de envio"
  },
  Task_10374_Name = {
    Text = "Missão Especial III"
  },
  Task_10375_Desc = {
    Text = "Completar 168 vezes a tarefa de envio"
  },
  Task_10375_Name = {
    Text = "Missão Especial IV"
  },
  Task_10376_Desc = {
    Text = "Completar 12 vezes a tarefa de envio"
  },
  Task_10376_Name = {
    Text = "Missão Especial"
  },
  Task_10377_Desc = {
    Text = "Completar 36 vezes a tarefa de envio"
  },
  Task_10377_Name = {
    Text = "Missão Especial II"
  },
  Task_10378_Desc = {
    Text = "Passar fase"
  },
  Task_10378_Name = {
    Text = "Concluir fase"
  },
  Task_10379_Desc = {
    Text = "Passar fase"
  },
  Task_10379_Name = {
    Text = "Concluir fase"
  },
  Task_10380_Desc = {
    Text = "Passar fase"
  },
  Task_10380_Name = {
    Text = "Concluir fase"
  },
  Task_10381_Desc = {
    Text = "Encontre 12 pontos de precipitação no Capítulo 4 da história principal \"@1@2\""
  },
  Task_10381_Desc2 = {
    Text = "Encontre 12 pontos de precipitação no Capítulo 4 da história principal \"No Silêncio\""
  },
  Task_10381_Name2 = {
    Text = "Sussurros ocultos IV"
  },
  Task_10382_Desc = {
    Text = "Possui 4 despertadores do mar profundo de nível 60"
  },
  Task_10382_Name = {
    Text = "Senhor do Mar Profundo VI"
  },
  Task_10384_Desc = {
    Text = "Acumule pelo menos 1000 de escudo em um turno na batalha final"
  },
  Task_10384_Name = {
    Text = "Defesa Excessiva"
  },
  Task_10385_Desc = {
    Text = "Atravessar o canal de consciência, rastrear Francis"
  },
  Task_10385_Name = {Text = "Alvo"},
  Task_10387_Desc = {
    Text = "Eliminar a mutação corrosiva"
  },
  Task_10387_Name = {Text = "Alvo"},
  Task_10388_Desc = {
    Text = "Leve Sarah para o porão"
  },
  Task_10388_Name = {Text = "Alvo"},
  Task_10390_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_10390_Name = {
    Text = "Acabe rápido"
  },
  Task_10391_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_10391_Name = {
    Text = "Acabe rápido"
  },
  Task_10392_Desc = {
    Text = "Fora do espaço dimensional e do olhar de \"Ele\""
  },
  Task_10392_Name = {Text = "Alvo"},
  Task_10394_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_10394_Name = {
    Text = "Acabe rápido"
  },
  Task_10395_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_10395_Name = {
    Text = "Acabe rápido"
  },
  Task_10396_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_10396_Name = {
    Text = "Acabe rápido"
  },
  Task_10397_Desc = {
    Text = "Despertar a distraída Lily"
  },
  Task_10397_Name = {Text = "Alvo"},
  Task_10404_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_10404_Name = {
    Text = "Acabe rápido"
  },
  Task_10405_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_10405_Name = {
    Text = "Acabe rápido"
  },
  Task_10406_Desc = {
    Text = "Derrote pelo menos 2 despertadores do caos para completar"
  },
  Task_10406_Name = {
    Text = "Caos é a Escada"
  },
  Task_10407_Desc = {
    Text = "Atravessar o metrô escuro"
  },
  Task_10407_Name = {Text = "Alvo"},
  Task_10409_Desc = {
    Text = "Fugir do manicômio"
  },
  Task_10409_Name = {Text = "Alvo"},
  Task_10413_Desc = {
    Text = "≥ 4 criações ao concluir"
  },
  Task_10413_Name = {
    Text = "Poder de Criação"
  },
  Task_10419_Desc = {
    Text = "Persiga Pandia"
  },
  Task_10419_Name = {Text = "Alvo"},
  Task_10420_Desc = {
    Text = "Concluir o evento de investigação\"No Silêncio\"em dificuldade difícil"
  },
  Task_10420_Name = {
    Text = "Mamãe, não dói · Difícil"
  },
  Task_10421_Desc = {
    Text = "Vença a batalha final em até 15 turnos"
  },
  Task_10421_Name = {
    Text = "Acabe rápido"
  },
  Task_10422_Desc = {
    Text = "Vença a batalha final em até 8 turnos"
  },
  Task_10422_Name = {
    Text = "Acabe rápido"
  },
  Task_10423_Desc = {
    Text = "Vença a batalha final em até 8 turnos"
  },
  Task_10423_Name = {
    Text = "Acabe rápido"
  },
  Task_10424_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_10424_Name = {
    Text = "Acabe rápido"
  },
  Task_10425_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_10425_Name = {
    Text = "Acabe rápido"
  },
  Task_10426_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_10426_Name = {
    Text = "Acabe rápido"
  },
  Task_10427_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_10427_Name = {
    Text = "Acabe rápido"
  },
  Task_10428_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_10428_Name = {
    Text = "Acabe rápido"
  },
  Task_10429_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_10429_Name = {
    Text = "Acabe rápido"
  },
  Task_10430_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_10430_Name = {
    Text = "Acabe rápido"
  },
  Task_10431_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_10431_Name = {
    Text = "Acabe rápido"
  },
  Task_10432_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_10432_Name = {
    Text = "Acabe rápido"
  },
  Task_10433_Desc = {
    Text = "Passe por no máximo 6 batalhas"
  },
  Task_10433_Name = {
    Text = "Rompimento preciso"
  },
  Task_10434_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_10434_Name = {
    Text = "Segurança em Primeiro Lugar"
  },
  Task_10435_Desc = {
    Text = "≤ 1 sintoma ao concluir"
  },
  Task_10435_Name = {Text = "Revigorado"},
  Task_10436_Desc = {
    Text = "Interromper o Pesquisador"
  },
  Task_10436_Name = {Text = "Alvo"},
  Task_10437_Desc = {
    Text = "Entrar no porão"
  },
  Task_10437_Name = {Text = "Alvo"},
  Task_10438_Desc = {
    Text = "Concluir em 24 turnos"
  },
  Task_10438_Name = {
    Text = "Concluir em 24 turnos"
  },
  Task_10439_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_10439_Name = {
    Text = "Acabe rápido"
  },
  Task_10440_Desc = {
    Text = "Derrote pelo menos 2 despertadores do caos para completar"
  },
  Task_10440_Name = {
    Text = "Caos é a Escada"
  },
  Task_10441_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_10441_Name = {
    Text = "Acabe rápido"
  },
  Task_10442_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_10442_Name = {
    Text = "Acabe rápido"
  },
  Task_10443_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_10443_Name = {
    Text = "Acabe rápido"
  },
  Task_10444_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_10444_Name = {
    Text = "Acabe rápido"
  },
  Task_10445_Desc = {
    Text = "Consumir um total de 1000 sigilo negro"
  },
  Task_10445_Name = {
    Text = "Invocação Negra III"
  },
  Task_10446_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_10446_Name = {
    Text = "Acabe rápido"
  },
  Task_10447_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_10447_Name = {
    Text = "Acabe rápido"
  },
  Task_10448_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_10448_Name = {
    Text = "Acabe rápido"
  },
  Task_10449_Desc = {
    Text = "Passar fase"
  },
  Task_10449_Name = {
    Text = "Concluir fase"
  },
  Task_10450_Desc = {
    Text = "Passar fase"
  },
  Task_10450_Name = {
    Text = "Concluir fase"
  },
  Task_10451_Desc = {
    Text = "Completar 600 vezes a tabuada proibida"
  },
  Task_10451_Name = {
    Text = "Gravador de pactos V"
  },
  Task_10452_Desc = {
    Text = "Completar 400 vezes a tabuada proibida"
  },
  Task_10452_Name = {
    Text = "Gravador de pactos IV"
  },
  Task_10453_Desc = {
    Text = "Completar 200 vezes a tabuada proibida"
  },
  Task_10453_Name = {
    Text = "Gravador de pactos III"
  },
  Task_10454_Desc = {
    Text = "Ativar efeito de conjunto de 6 peças de pacto secreto"
  },
  Task_10454_Name = {Text = "Missão 4"},
  Task_10455_Desc = {
    Text = "Completar 50 vezes a tabuada proibida"
  },
  Task_10455_Name = {
    Text = "Gravador de pactos"
  },
  Task_10456_Desc = {
    Text = "Concluir 50 vezes Existência Transcendental"
  },
  Task_10456_Name = {
    Text = "Sobre o Nascimento Secreto IV"
  },
  Task_10457_Desc = {
    Text = "Encontra Lotan"
  },
  Task_10457_Name = {Text = "Alvo"},
  Task_10458_Desc = {
    Text = "Passar fase"
  },
  Task_10458_Name = {
    Text = "Concluir fase"
  },
  Task_10459_Desc = {
    Text = "Passar fase"
  },
  Task_10459_Name = {
    Text = "Concluir fase"
  },
  Task_10460_Desc = {
    Text = "Passar fase"
  },
  Task_10460_Name = {
    Text = "Concluir fase"
  },
  Task_10461_Desc = {
    Text = "Passar fase"
  },
  Task_10461_Name = {
    Text = "Concluir fase"
  },
  Task_10462_Desc = {
    Text = "Passar fase"
  },
  Task_10462_Name = {
    Text = "Concluir fase"
  },
  Task_10463_Desc = {
    Text = "Passar fase"
  },
  Task_10463_Name = {
    Text = "Concluir fase"
  },
  Task_10464_Desc = {
    Text = "Passar fase"
  },
  Task_10464_Name = {
    Text = "Concluir fase"
  },
  Task_10465_Desc = {
    Text = "Passar fase"
  },
  Task_10465_Name = {
    Text = "Concluir fase"
  },
  Task_10466_Desc = {
    Text = "Passar fase"
  },
  Task_10466_Name = {
    Text = "Concluir fase"
  },
  Task_10467_Desc = {
    Text = "Passar fase"
  },
  Task_10467_Name = {
    Text = "Concluir fase"
  },
  Task_10468_Desc = {
    Text = "Passar fase"
  },
  Task_10468_Name = {
    Text = "Concluir fase"
  },
  Task_10469_Desc = {
    Text = "Passar fase"
  },
  Task_10469_Name = {
    Text = "Concluir fase"
  },
  Task_10470_Desc = {
    Text = "Passar fase"
  },
  Task_10470_Name = {
    Text = "Concluir fase"
  },
  Task_10471_Desc = {
    Text = "Passar fase"
  },
  Task_10471_Name = {
    Text = "Concluir fase"
  },
  Task_10472_Desc = {
    Text = "Concluir Capítulo Esquecido, Capítulo 2 \"Em nome das estátuas de cera\""
  },
  Task_10473_CompleteCondDesc = {
    Text = "Nível total do despacho >= {s1}"
  },
  Task_10473_Desc = {
    Text = [[
Rolam em um medo inconsciente.
Sem conhecimento, sem luz, sem nome]]
  },
  Task_10473_Name = {
    Text = "Tarefa de pesquisa: Poema vermelho"
  },
  Task_10473_UnlockCondDesc = {
    Text = "Guardião desbloqueado no nível 25"
  },
  Task_10474_Desc = {
    Text = "Passar fase"
  },
  Task_10474_Name = {
    Text = "Concluir fase"
  },
  Task_10475_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_10475_Name = {
    Text = "Acabe rápido"
  },
  Task_10476_Desc = {
    Text = "Conclua 400 vezes Busca de Cupons"
  },
  Task_10476_Name = {
    Text = "Garimpeiro IV"
  },
  Task_10477_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_10477_Name = {
    Text = "Segurança em Primeiro Lugar"
  },
  Task_10478_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_10478_Name = {
    Text = "Acabe rápido"
  },
  Task_10479_Desc = {
    Text = "Vença a batalha final em 10 turnos"
  },
  Task_10479_Name = {
    Text = "Vença a batalha final em 10 turnos"
  },
  Task_10480_Desc = {
    Text = "Passar fase"
  },
  Task_10480_Name = {
    Text = "Concluir fase"
  },
  Task_10481_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_10481_Name = {
    Text = "Acabe rápido"
  },
  Task_10482_Desc = {
    Text = "Conclua o Capítulo 4 da Linha Principal de Investigação \"No Silêncio\""
  },
  Task_10483_Desc = {
    Text = "Passar fase"
  },
  Task_10483_Name = {
    Text = "Concluir fase"
  },
  Task_10484_Desc = {
    Text = "Passar fase"
  },
  Task_10484_Name = {
    Text = "Concluir fase"
  },
  Task_10485_Desc = {
    Text = "Passar fase"
  },
  Task_10485_Name = {
    Text = "Concluir fase"
  },
  Task_10486_Desc = {
    Text = "Passar fase"
  },
  Task_10486_Name = {
    Text = "Concluir fase"
  },
  Task_10487_Desc = {
    Text = "Passar fase"
  },
  Task_10487_Name = {
    Text = "Concluir fase"
  },
  Task_10488_Desc = {
    Text = "Passar fase"
  },
  Task_10488_Name = {
    Text = "Concluir fase"
  },
  Task_10489_Desc = {
    Text = "Passar fase"
  },
  Task_10489_Name = {
    Text = "Concluir fase"
  },
  Task_10490_Desc = {
    Text = "Passar fase"
  },
  Task_10490_Name = {
    Text = "Concluir fase"
  },
  Task_10492_Desc = {
    Text = "Passar fase"
  },
  Task_10492_Name = {
    Text = "Concluir fase"
  },
  Task_10493_Desc = {
    Text = "Passar fase"
  },
  Task_10493_Name = {
    Text = "Concluir fase"
  },
  Task_10494_Desc = {
    Text = "Passar fase"
  },
  Task_10494_Name = {
    Text = "Concluir fase"
  },
  Task_10495_Desc = {
    Text = "Passar fase"
  },
  Task_10495_Name = {
    Text = "Concluir fase"
  },
  Task_10496_Desc = {
    Text = "Passar fase"
  },
  Task_10496_Name = {
    Text = "Concluir fase"
  },
  Task_10497_Desc = {
    Text = "Completar 30 vezes o mergulho fantasmal"
  },
  Task_10497_Name = {
    Text = "Submerso III"
  },
  Task_10498_Desc = {
    Text = "Completar 60 mergulhos fantasmais"
  },
  Task_10498_Name = {
    Text = "Submerso IV"
  },
  Task_10499_Desc = {
    Text = "Completar 1 vez o mergulho fantasmal"
  },
  Task_10499_Name = {Text = "Submerso"},
  Task_10500_Desc = {
    Text = "Completar 15 vezes o mergulho fantasmal"
  },
  Task_10500_Name = {
    Text = "Submerso II"
  },
  Task_10501_Desc = {
    Text = "Dano de 800 em um golpe"
  },
  Task_10501_Name = {
    Text = "Dano forte III"
  },
  Task_10502_Desc = {
    Text = "Dano de 1000 em um golpe"
  },
  Task_10502_Name = {
    Text = "Dano forte IV"
  },
  Task_10503_Desc = {
    Text = "Dano de 200 em um golpe"
  },
  Task_10503_Name = {Text = "Dano forte"},
  Task_10504_Desc = {
    Text = "Dano de 400 em um golpe"
  },
  Task_10504_Name = {
    Text = "Dano forte II"
  },
  Task_10505_Desc = {
    Text = "Dano de 5000 em um golpe"
  },
  Task_10505_Name = {
    Text = "Dano fatal V"
  },
  Task_10506_Desc = {
    Text = "Sobrecarregar o inimigo com 500 camadas de veneno"
  },
  Task_10506_Name = {
    Text = "Especialista em Toxicologia"
  },
  Task_10507_Desc = {
    Text = "Impedir Aigis"
  },
  Task_10507_Name = {Text = "Alvo"},
  Task_10510_Desc = {
    Text = "Em batalha específica X, cause mais de 1000 de dano em um turno (batalha de elite X)"
  },
  Task_10510_Name = {
    Text = "Carnaval de Terror"
  },
  Task_10511_Desc = {
    Text = "Em uma batalha de um tipo específico X, o número de vezes que a exaltar é usada por turno é maior ou igual a 5"
  },
  Task_10511_Name = {
    Text = "Frenesi em Cadeia"
  },
  Task_10512_Desc = {
    Text = "Concluir usando função de recuperação do acampamento no máximo 1 vez"
  },
  Task_10512_Name = {
    Text = "Casa Segura"
  },
  Task_10513_Desc = {
    Text = "Concluir com exploração do mapa do acampamento ≥ 80%"
  },
  Task_10513_Name = {
    Text = "Abrir os olhos"
  },
  Task_10514_Desc = {
    Text = "Quando o número de cartas do Tipo X for menor ou igual a 3 ao concluir"
  },
  Task_10514_Name = {
    Text = "Imune à vanguarda"
  },
  Task_10515_Desc = {
    Text = "Quando o número de cartas do Tipo X for maior ou igual a 3 ao concluir"
  },
  Task_10515_Name = {
    Text = "Notificação de Estado Crítico"
  },
  Task_10516_Desc = {
    Text = "Concluir com pelo menos 3 criações do tipo X (X ouro)"
  },
  Task_10516_Name = {Text = "Garimpeiro"},
  Task_10517_Desc = {
    Text = "Obter pelo menos 2 tipos de oração ao passar (inspiração e inspiração avançada contam como o mesmo)"
  },
  Task_10517_Name = {
    Text = "Colecionador de orações"
  },
  Task_10518_Desc = {
    Text = "Ter pelo menos 2 despertadores ao passar"
  },
  Task_10518_Name = {
    Text = "Momento do Despertar"
  },
  Task_10519_Desc = {
    Text = "Derrote pelo menos 2 despertadores do caos para completar"
  },
  Task_10519_Name = {
    Text = "Caos é a Escada"
  },
  Task_10520_Desc = {
    Text = "Recuar os crentes que iluminam o templo"
  },
  Task_10520_Name = {Text = "Alvo"},
  Task_10521_Desc = {
    Text = "Ganhe tempo para desenhar o círculo mágico"
  },
  Task_10521_Name = {Text = "Alvo"},
  Task_10523_Desc = {
    Text = "Aumente qualquer habilidade do despertador para o nível 3"
  },
  Task_10523_Name = {Text = "Missão 2"},
  Task_10524_Desc = {
    Text = "Concluir Capítulo Esquecido, Capítulo 1 \"Segredos do Leste\": Dificuldade"
  },
  Task_10524_Name = {Text = "Missão 3"},
  Task_10525_Desc = {
    Text = "Eleve quatro despertos ao nível 40"
  },
  Task_10525_Name = {Text = "Missão 1"},
  Task_10526_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_10526_Name = {
    Text = "Acabe rápido"
  },
  Task_10527_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_10527_Name = {
    Text = "Acabe rápido"
  },
  Task_10528_Desc = {
    Text = "Conclua 100 vezes Refinamento de Reagentes"
  },
  Task_10528_Name = {
    Text = "Gênio Farmacêutico II"
  },
  Task_10529_Desc = {
    Text = "Passar por \"Domínio do Caos\" intervalo VI"
  },
  Task_10529_Name = {Text = "Missão 5"},
  Task_10530_Desc = {
    Text = "Batalha decisiva em hilota"
  },
  Task_10530_Name = {Text = "Alvo"},
  Task_10531_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_10531_Name = {
    Text = "Acabe rápido"
  },
  Task_10532_Desc = {
    Text = "Conclua 200 vezes Busca de Cupons"
  },
  Task_10532_Name = {
    Text = "Garimpeiro III"
  },
  Task_10533_Desc = {
    Text = "Colaborar com a Doll para repelir os crentes que iluminam o templo"
  },
  Task_10533_Name = {Text = "Alvo"},
  Task_10534_Desc = {
    Text = "Conclua 50 vezes Busca de Cupons"
  },
  Task_10534_Name = {Text = "Garimpeiro"},
  Task_10535_Desc = {
    Text = "Conclua 100 vezes Busca de Cupons"
  },
  Task_10535_Name = {
    Text = "Garimpeiro II"
  },
  Task_10536_Desc = {
    Text = "Passar fase"
  },
  Task_10536_Name = {
    Text = "Concluir fase"
  },
  Task_10537_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_10537_Name = {
    Text = "Acabe rápido"
  },
  Task_10538_CompleteCondDesc = {
    Text = "Nível total do despacho >= {s1}"
  },
  Task_10538_Desc = {
    Text = "Às vezes, o impulso de destruir é o impulso de criar.\nPegue seu pincel, a arte não precisa de preparação"
  },
  Task_10538_Name = {
    Text = "Missão de Investigação: Dadaísmo"
  },
  Task_10538_UnlockCondDesc = {
    Text = "Concluir o evento de investigação 1-13 desbloqueado"
  },
  Task_10539_Desc = {
    Text = "Concluir todas as missões da fase para receber a recompensa"
  },
  Task_10539_Name = {
    Text = "Segunda fase"
  },
  Task_10540_Desc = {
    Text = "Concluir Capítulo Esquecido, Capítulo 1 \"Segredos do Leste\": Dificuldade"
  },
  Task_10544_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10544_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10545_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10545_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10546_Desc = {
    Text = "Login acumulado 2 dias"
  },
  Task_10546_Name = {
    Text = "Olá, Guardião dos Segredos"
  },
  Task_10547_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10547_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10548_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10548_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10549_Desc = {
    Text = "Passar por \"Domínio do Caos\" intervalo I"
  },
  Task_10550_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10550_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10552_Desc = {
    Text = "≥ 2 criações ao concluir"
  },
  Task_10552_Name = {
    Text = "Poder de Criação"
  },
  Task_10553_Desc = {
    Text = "Ter pelo menos 5 cartões de oração ao passar"
  },
  Task_10553_Name = {
    Text = "Poder da oração"
  },
  Task_10554_Desc = {
    Text = "≤ 2 sintomas ao concluir"
  },
  Task_10554_Name = {Text = "Revigorado"},
  Task_10555_Desc = {
    Text = "Pode ser reivindicado após concluir todas as missões deste capítulo"
  },
  Task_10555_Name = {
    Text = "Maestria em Domínios III"
  },
  Task_10556_Desc = {
    Text = "Concluir com menos de 33 movimentos"
  },
  Task_10556_Name = {
    Text = "Estratégia"
  },
  Task_10557_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10557_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10558_Desc = {
    Text = "Passe por no máximo 5 batalhas"
  },
  Task_10558_Name = {
    Text = "Rompimento preciso"
  },
  Task_10565_CompleteCondDesc = {
    Text = "Nível total do despacho >= {s1}"
  },
  Task_10565_Desc = {
    Text = "Seu instinto, razão e coração estão presos em um pequeno frasco de vidro.\nO mundo não lhe diz mais respeito"
  },
  Task_10565_Name = {
    Text = "Missão de Investigação: Dissociação Ativa"
  },
  Task_10565_UnlockCondDesc = {
    Text = "Concluir o evento de investigação 1-13 desbloqueado"
  },
  Task_10571_Desc = {
    Text = "Realizar 150 cerimônias de despertar"
  },
  Task_10571_Name = {
    Text = "Gênio Guardião de Segredos III"
  },
  Task_10572_Desc = {
    Text = "Realizar 100 cerimônias de despertar"
  },
  Task_10572_Name = {
    Text = "Gênio Guardião de Segredos II"
  },
  Task_10575_Desc = {
    Text = "Edifique um despertador do reino da carne para o estágio 5"
  },
  Task_10575_Name = {
    Text = "Maestria da Carne V"
  },
  Task_10576_Desc = {
    Text = "Edifique um despertador do reino do mar profundo para o estágio 5"
  },
  Task_10576_Name = {
    Text = "Domínio do Mar Profundo V"
  },
  Task_10577_Desc = {
    Text = "Realizar 50 cerimônias de despertar"
  },
  Task_10577_Name = {
    Text = "Gênio Guardião de Segredos"
  },
  Task_10578_Desc = {
    Text = "Edifique um despertador do reino ultra para o estágio 5"
  },
  Task_10578_Name = {
    Text = "Domínio Superdimensional V"
  },
  Task_10579_Desc = {
    Text = "Possui 12 contratos de nível 9"
  },
  Task_10579_Name = {
    Text = "Colecionador de pactos II"
  },
  Task_10580_Desc = {
    Text = "Possui 6 contratos de nível 6"
  },
  Task_10580_Name = {
    Text = "Colecionador de pactos"
  },
  Task_10581_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_10581_Name = {
    Text = "Acabe rápido"
  },
  Task_10582_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_10582_Name = {
    Text = "Acabe rápido"
  },
  Task_10583_Desc = {
    Text = "Rastreie os vestígios de Francis"
  },
  Task_10583_Name = {Text = "Alvo"},
  Task_10584_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_10584_Name = {
    Text = "Acabe rápido"
  },
  Task_10585_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_10585_Name = {
    Text = "Acabe rápido"
  },
  Task_10586_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_10586_Name = {
    Text = "Acabe rápido"
  },
  Task_10587_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_10587_Name = {
    Text = "Acabe rápido"
  },
  Task_10588_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_10588_Name = {
    Text = "Acabe rápido"
  },
  Task_10589_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_10589_Name = {
    Text = "Acabe rápido"
  },
  Task_10590_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_10590_Name = {
    Text = "Acabe rápido"
  },
  Task_10591_Desc = {
    Text = "≤ 3 sintomas ao concluir"
  },
  Task_10591_Name = {Text = "Revigorado"},
  Task_10592_Desc = {
    Text = "Reingresso no Asilo de Rai"
  },
  Task_10592_Name = {Text = "Alvo"},
  Task_10593_Desc = {
    Text = "Vença a batalha final em 15 turnos"
  },
  Task_10593_Name = {
    Text = "Vença a batalha final em 15 turnos"
  },
  Task_10595_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10595_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10596_Desc = {
    Text = "Fugir da tundra"
  },
  Task_10596_Name = {Text = "Alvo"},
  Task_10597_Desc = {
    Text = "Executar 3 tarefas"
  },
  Task_10597_Name = {
    Text = "Realizar delegação"
  },
  Task_10598_Desc = {
    Text = "Concluir em 38 turnos"
  },
  Task_10598_Name = {
    Text = "Concluir em 38 turnos"
  },
  Task_10599_Desc = {
    Text = "Gaste 2500000 rosa dourada"
  },
  Task_10599_Name = {
    Text = "Esbanjar dinheiro III"
  },
  Task_10600_Desc = {
    Text = "Login no jogo"
  },
  Task_10600_Name = {
    Text = "Login no jogo"
  },
  Task_10601_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10601_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10602_Desc = {
    Text = "Passar fase"
  },
  Task_10602_Name = {
    Text = "Concluir fase"
  },
  Task_10603_Desc = {
    Text = "Despertar todos os Despertos ao concluir"
  },
  Task_10603_Name = {
    Text = "Chegada Final"
  },
  Task_10604_Desc = {
    Text = "≥ 4 criações ao concluir"
  },
  Task_10604_Name = {
    Text = "Poder de Criação"
  },
  Task_10605_Desc = {
    Text = "Passar fase"
  },
  Task_10605_Name = {
    Text = "Concluir fase"
  },
  Task_10606_Desc = {
    Text = "≤ 1 sintoma ao concluir"
  },
  Task_10606_Name = {Text = "Revigorado"},
  Task_10607_Desc = {
    Text = "Ter pelo menos 8 cartões de oração ao passar"
  },
  Task_10607_Name = {
    Text = "Poder da oração"
  },
  Task_10608_Desc = {
    Text = "Guardião atingiu o nível 25"
  },
  Task_10608_Name = {
    Text = "Treinamento do Guardião III"
  },
  Task_10609_Desc = {
    Text = "O total de batalhas resultou em 4 ou menos vezes de exaltação"
  },
  Task_10609_Name = {
    Text = "Calma e Elegância"
  },
  Task_10610_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10610_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10611_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_10611_Name = {
    Text = "Segurança em Primeiro Lugar"
  },
  Task_10612_Desc = {
    Text = "Passe por no máximo 3 batalhas"
  },
  Task_10612_Name = {
    Text = "Rompimento preciso"
  },
  Task_10613_Desc = {
    Text = "Ter pelo menos 50 sigilos negros ao passar"
  },
  Task_10613_Name = {
    Text = "Usar na próxima rodada"
  },
  Task_10614_Desc = {
    Text = "Sincronização com 16 corpos despertadores atingiu o nível 3"
  },
  Task_10614_Name = {
    Text = "Parceiro em sintonia VII"
  },
  Task_10616_Desc = {
    Text = "Possui 4 despertadores do mar profundo de nível 40"
  },
  Task_10616_Name = {
    Text = "Senhor do Mar Profundo IV"
  },
  Task_10618_Desc = {
    Text = "Concluir em 48 turnos"
  },
  Task_10618_Name = {
    Text = "Concluir em 48 turnos"
  },
  Task_10619_Desc = {
    Text = "Concluir em 53 turnos"
  },
  Task_10619_Name = {
    Text = "Concluir em 53 turnos"
  },
  Task_10620_Desc = {
    Text = "Investigue 30 vezes a Imagem Residual Dimensional"
  },
  Task_10620_Name = {
    Text = "Ruínas Superdimensionais II"
  },
  Task_10621_Desc = {
    Text = "Investigue 60 vezes a Imagem Residual Dimensional"
  },
  Task_10621_Name = {
    Text = "Ruínas Superdimensionais III"
  },
  Task_10622_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10622_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10623_Desc = {
    Text = "Investigue 15 vezes a Imagem Residual Dimensional"
  },
  Task_10623_Name = {
    Text = "Ruínas Superdimensionais"
  },
  Task_10624_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10624_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10625_Desc = {
    Text = "Investigue 120 vezes a Imagem Residual Orgânica"
  },
  Task_10625_Name = {
    Text = "Ruínas de Carne IV"
  },
  Task_10626_Desc = {
    Text = "Investigue 15 vezes a Imagem Residual Orgânica"
  },
  Task_10626_Name = {
    Text = "Ruínas de Carne"
  },
  Task_10627_Desc = {
    Text = "Investigue 30 vezes a Imagem Residual Orgânica"
  },
  Task_10627_Name = {
    Text = "Ruínas de Carne II"
  },
  Task_10628_Desc = {
    Text = "Passe por no máximo 6 batalhas"
  },
  Task_10628_Name = {
    Text = "Rompimento preciso"
  },
  Task_10629_Desc = {
    Text = "Investigue 240 vezes a Imagem Residual do Abismo"
  },
  Task_10629_Name = {
    Text = "Ruínas do Mar Profundo V"
  },
  Task_10630_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10630_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10631_Desc = {
    Text = "Na batalha específica X (Normal), mate ≥ 3 monstros em um turno"
  },
  Task_10631_Name = {
    Text = "Hora da caça"
  },
  Task_10632_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10632_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10633_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10633_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10634_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10634_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10635_Desc = {
    Text = "≥ 5 criações ao concluir"
  },
  Task_10635_Name = {
    Text = "Poder de Criação"
  },
  Task_10636_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10636_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10637_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10637_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10638_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10638_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10639_Desc = {
    Text = "Concluir todas as missões da fase para receber a recompensa"
  },
  Task_10639_Name = {
    Text = "Quarta fase"
  },
  Task_10640_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10640_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10641_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10641_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10642_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10642_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10643_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10643_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10644_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10644_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10645_Desc = {
    Text = "Edifique um despertador do reino ultra para o estágio 1"
  },
  Task_10645_Name = {
    Text = "Domínio Superdimensional I"
  },
  Task_10646_Desc = {
    Text = "Passar fase"
  },
  Task_10646_Name = {
    Text = "Concluir fase"
  },
  Task_10647_Desc = {
    Text = "Edifique um despertador do reino do caos para o estágio 1"
  },
  Task_10647_Name = {
    Text = "Domínio do Caos I"
  },
  Task_10648_Desc = {
    Text = "Edifique um despertador do reino da carne para o estágio 1"
  },
  Task_10648_Name = {
    Text = "Maestria da Carne I"
  },
  Task_10649_Desc = {
    Text = "Edifique um despertador do reino do mar profundo para o estágio 1"
  },
  Task_10649_Name = {
    Text = "Domínio do Mar Profundo I"
  },
  Task_10650_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_10650_Name = {
    Text = "Segurança em Primeiro Lugar"
  },
  Task_10651_Desc = {
    Text = "Passar fase"
  },
  Task_10651_Name = {
    Text = "Concluir fase"
  },
  Task_10652_Desc = {
    Text = "Concluir o evento de investigação\"@1@2\""
  },
  Task_10652_Desc2 = {
    Text = "Concluir o evento de investigação\"Em Nome da Cera\""
  },
  Task_10652_Name2 = {
    Text = "Mistério na cera"
  },
  Task_10653_Desc = {
    Text = "Na investigação do evento \"segredo oriental\", houve ressonância 3 vezes"
  },
  Task_10653_Name = {
    Text = "Eco de gratidão"
  },
  Task_10654_Desc = {
    Text = "Login acumulado 30 dias"
  },
  Task_10654_Name = {Text = "Ativista"},
  Task_10656_Desc = {
    Text = "Concluir o reino sombrio VII (incompleto)"
  },
  Task_10656_Name = {
    Text = "A escultora"
  },
  Task_10658_Desc = {
    Text = "30 pontos por partida"
  },
  Task_10658_Name = {
    Text = "Vitória na batalha <size=20><color=#747474>30 pontos por partida</color></size>"
  },
  Task_10660_Desc = {Text = "Chiado"},
  Task_10660_Name = {
    Text = "Guinch guinch"
  },
  Task_10661_Desc = {
    Text = "Passar fase"
  },
  Task_10661_Name = {
    Text = "Concluir fase"
  },
  Task_10663_Desc = {
    Text = "Login acumulado 7 dias"
  },
  Task_10663_Name = {
    Text = "O pássaro madrugador pega a minhoca"
  },
  Task_10664_Desc = {
    Text = "Concluir com menos de 50 movimentos"
  },
  Task_10664_Name = {
    Text = "Estratégia"
  },
  Task_10665_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_10665_Name = {
    Text = "Segurança em Primeiro Lugar"
  },
  Task_10666_Desc = {
    Text = "Passe por no máximo 7 batalhas"
  },
  Task_10666_Name = {
    Text = "Rompimento preciso"
  },
  Task_10667_Desc = {
    Text = "Eleve quatro despertos ao nível 60"
  },
  Task_10667_Name = {Text = "Missão 1"},
  Task_10668_Desc = {
    Text = "Concluir 20 vezes Operação de Ataque/Defesa/Cooperação"
  },
  Task_10668_Name = {
    Text = "Livro de Material de Habilidade (não utilizado)"
  },
  Task_10669_Desc = {
    Text = "Conclua 10 vezes a fase principal de investigação"
  },
  Task_10669_Name = {
    Text = "Missão Principal (não ativada)"
  },
  Task_10670_Desc = {
    Text = "Concluir a fissura de sangue e carne I"
  },
  Task_10671_Desc = {
    Text = "No comércio, use um vale dourado de rosa para resgatar 3 vezes"
  },
  Task_10671_Name = {
    Text = "Compra com Moedas de Ouro"
  },
  Task_10672_Desc = {
    Text = "Curta 10 vezes os colegas"
  },
  Task_10672_Name = {
    Text = "Curtir amigo"
  },
  Task_10673_Desc = {
    Text = "Concluir 1 vez a Existência Transcendental"
  },
  Task_10673_Name = {
    Text = "BOSS Semanal"
  },
  Task_10674_Desc = {
    Text = "Participe de traphase 3 vezes"
  },
  Task_10674_Name = {
    Text = "PVP batalha"
  },
  Task_10675_Desc = {
    Text = "Conclua o teste semanal"
  },
  Task_10675_Name = {
    Text = "Prova semanal"
  },
  Task_10676_Desc = {
    Text = "Usar assistência 3 vezes"
  },
  Task_10676_Name = {
    Text = "Ajuda de amigo"
  },
  Task_10677_Desc = {
    Text = "Nesta semana, o total de pontos acumulados em mergulho fantasmal chegou a 1800"
  },
  Task_10677_Name = {
    Text = "Mergulho fantasmal"
  },
  Task_10678_Desc = {
    Text = "Ganhar 3 pontos para cada sigilo negro restante, máximo 600 pontos ao passar"
  },
  Task_10678_Name = {
    Text = "Marca negra <size=20><color=#747474> Ao terminar, cada marca negra restante vale 3 pontos, máximo 600 pontos</color></size>"
  },
  Task_10679_Desc = {
    Text = "Vença a batalha final em até 15 turnos"
  },
  Task_10679_Name = {
    Text = "Acabe rápido"
  },
  Task_10680_CompleteCondDesc = {
    Text = "Nível total do despacho >= {s1}"
  },
  Task_10680_Desc = {
    Text = "Dimensão, espaço, quântica... Talvez você nunca entenda o significado profundo dessas palavras.\nAssim como não entende a maioria das coisas que acontecem no mundo"
  },
  Task_10680_Name = {
    Text = "Tarefa de pesquisa: Poema roxo"
  },
  Task_10680_UnlockCondDesc = {
    Text = "Guardião desbloqueado no nível 25"
  },
  Task_10681_Desc = {
    Text = "Vida ≥ 80% ao concluir"
  },
  Task_10681_Name = {
    Text = "Segurança em Primeiro Lugar"
  },
  Task_10682_Desc = {
    Text = "Vença a batalha final em 25 turnos"
  },
  Task_10682_Name = {
    Text = "Vença a batalha final em 25 turnos"
  },
  Task_10683_Desc = {
    Text = "Edifique um despertador do reino do caos para o estágio 2"
  },
  Task_10683_Name = {
    Text = "Domínio do Caos II"
  },
  Task_10684_Desc = {
    Text = "Ressoe 8 vezes no evento de investigação \"@1@2\""
  },
  Task_10684_Desc2 = {
    Text = "Na investigação do evento \"cuidado com os cães\", houve ressonância 8 vezes"
  },
  Task_10684_Name2 = {
    Text = "Eco de Resiliência III"
  },
  Task_10685_Desc = {
    Text = "Derrote pelo menos 2 despertadores do caos para completar"
  },
  Task_10685_Name = {
    Text = "Caos é a Escada"
  },
  Task_10686_Desc = {
    Text = "≥ 3 criações ao concluir"
  },
  Task_10686_Name = {
    Text = "Poder de Criação"
  },
  Task_10687_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_10687_Name = {
    Text = "Segurança em Primeiro Lugar"
  },
  Task_10688_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_10688_Name = {
    Text = "Segurança em Primeiro Lugar"
  },
  Task_10689_Desc = {
    Text = "Complete em até 30 passos"
  },
  Task_10689_Name = {
    Text = "Estratégia"
  },
  Task_10690_Desc = {
    Text = "Despertar todos os Despertos ao concluir"
  },
  Task_10690_Name = {
    Text = "Chegada Final"
  },
  Task_10691_Desc = {
    Text = "Derrote pelo menos 2 despertadores do caos para completar"
  },
  Task_10691_Name = {
    Text = "Caos é a Escada"
  },
  Task_10692_Desc = {
    Text = "Derrote pelo menos 2 despertadores do caos para completar"
  },
  Task_10692_Name = {
    Text = "Caos é a Escada"
  },
  Task_10693_Desc = {
    Text = "Eliminar a fonte da mutação"
  },
  Task_10693_Name = {Text = "Alvo"},
  Task_10694_Desc = {
    Text = "Recuar os crentes que iluminam o templo"
  },
  Task_10694_Name = {Text = "Alvo"},
  Task_10695_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10695_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10696_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10696_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10698_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10698_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10706_Desc = {
    Text = "Fortalecer 1 vez o pacto (incompleto)"
  },
  Task_10706_Name = {
    Text = "Fortalecimento do adorno (não ativado)"
  },
  Task_10707_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_10707_Name = {
    Text = "Acabe rápido"
  },
  Task_10708_Desc = {
    Text = "Concluir com menos de 35 movimentos"
  },
  Task_10708_Name = {
    Text = "Estratégia"
  },
  Task_10710_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_10710_Name = {
    Text = "Acabe rápido"
  },
  Task_10713_Desc = {
    Text = "Edifique um despertador do reino do caos para o estágio 5"
  },
  Task_10713_Name = {
    Text = "Domínio do Caos V"
  },
  Task_10714_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_10714_Name = {
    Text = "Acabe rápido"
  },
  Task_10715_Desc = {
    Text = "Romper o cerco"
  },
  Task_10715_Name = {Text = "Alvo"},
  Task_10716_Desc = {
    Text = "Guardião atingiu o nível 5"
  },
  Task_10716_Name = {
    Text = "Treinamento do Guardião I"
  },
  Task_10717_Desc = {
    Text = "Acumule pelo menos 1500 de escudo em um turno na batalha final"
  },
  Task_10717_Name = {
    Text = "Defesa Excessiva"
  },
  Task_10720_Desc = {
    Text = "Passar por \"Domínio do Caos\" intervalo VII"
  },
  Task_10720_Name = {Text = "Missão 5"},
  Task_10721_Desc = {
    Text = "Fortaleça aleatoriamente 6 pactos para o nível 12"
  },
  Task_10721_Name = {Text = "Missão 4"},
  Task_10722_Desc = {
    Text = "Ter pelo menos 8 cartões de oração ao passar"
  },
  Task_10722_Name = {
    Text = "Poder da oração"
  },
  Task_10723_Desc = {
    Text = "O total de batalhas resultou em 4 ou menos vezes de exaltação"
  },
  Task_10723_Name = {
    Text = "Calma e Elegância"
  },
  Task_10724_Desc = {
    Text = "Aumente qualquer habilidade do despertador para o nível 4"
  },
  Task_10724_Name = {Text = "Missão 1"},
  Task_10725_Desc = {
    Text = "Acumule pelo menos 2000 de escudo em um turno na batalha final"
  },
  Task_10725_Name = {
    Text = "Defesa Excessiva"
  },
  Task_10727_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10727_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10728_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10728_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10729_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10729_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10733_CompleteCondDesc = {
    Text = "Nível total do despacho >= {s1}"
  },
  Task_10733_Desc = {
    Text = "Era a linguagem com que Deus escreveu o universo.\nAo ouvi-la, você ouve o infinito"
  },
  Task_10733_Name = {
    Text = "Missão de Investigação: Fragmentos Antigos"
  },
  Task_10733_UnlockCondDesc = {
    Text = "Concluir o evento de investigação 1-13 desbloqueado"
  },
  Task_10734_Desc = {
    Text = "Conclua 600 vezes Busca de Cupons"
  },
  Task_10734_Name = {
    Text = "Garimpeiro V"
  },
  Task_10735_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_10735_Name = {
    Text = "Acabe rápido"
  },
  Task_10736_CompleteCondDesc = {
    Text = "Nível total do despacho >= {s1}"
  },
  Task_10736_Desc = {
    Text = "Em sentido estrito, despertadores também são uma forma de tecnologia de chip de prata.\nVocê deve se esforçar ao máximo para que eles não fiquem para trás"
  },
  Task_10736_Name = {
    Text = "Tarefa de pesquisa: Preparação de fórmulas"
  },
  Task_10737_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10737_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10738_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_10738_Name = {
    Text = "Acabe rápido"
  },
  Task_10739_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10739_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10740_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10740_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10741_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_10741_Name = {
    Text = "Segurança em Primeiro Lugar"
  },
  Task_10742_Desc = {
    Text = "≥ 2 criações ao concluir"
  },
  Task_10742_Name = {
    Text = "Poder de Criação"
  },
  Task_10743_Desc = {
    Text = "Derrote pelo menos 2 despertadores do caos para completar"
  },
  Task_10743_Name = {
    Text = "Caos é a Escada"
  },
  Task_10744_Desc = {
    Text = "Passe por no máximo 5 batalhas"
  },
  Task_10744_Name = {
    Text = "Rompimento preciso"
  },
  Task_10745_Desc = {
    Text = "≤ 3 sintomas ao concluir"
  },
  Task_10745_Name = {Text = "Revigorado"},
  Task_10746_Desc = {
    Text = "Ter pelo menos 100 sigilos negros ao passar"
  },
  Task_10746_Name = {
    Text = "Usar na próxima rodada"
  },
  Task_10747_Desc = {
    Text = "Derrote pelo menos 2 despertadores do caos para completar"
  },
  Task_10747_Name = {
    Text = "Caos é a Escada"
  },
  Task_10748_Desc = {
    Text = "Despertar todos os Despertos ao concluir"
  },
  Task_10748_Name = {
    Text = "Chegada Final"
  },
  Task_10749_Desc = {
    Text = "≥ 4 criações ao concluir"
  },
  Task_10749_Name = {
    Text = "Poder de Criação"
  },
  Task_10750_Desc = {
    Text = "Passar fase"
  },
  Task_10750_Name = {
    Text = "Concluir fase"
  },
  Task_10751_Desc = {
    Text = "Concluir em 88 turnos"
  },
  Task_10751_Name = {
    Text = "Concluir em 88 turnos"
  },
  Task_10752_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_10752_Name = {
    Text = "Acabe rápido"
  },
  Task_10753_Desc = {
    Text = "Ressoe 3 vezes no evento de investigação \"@1@2\""
  },
  Task_10753_Desc2 = {
    Text = "Ressoe 3 vezes no evento de investigação \"Em Nome da Cera\""
  },
  Task_10753_Name2 = {
    Text = "Eco convulsivo"
  },
  Task_10754_Desc = {
    Text = "Ressoe 6 vezes no evento de investigação \"@1@2\""
  },
  Task_10754_Desc2 = {
    Text = "Ressoe 6 vezes no evento de investigação \"Em Nome da Cera\""
  },
  Task_10754_Name2 = {
    Text = "Eco convulsivo II"
  },
  Task_10755_Desc = {
    Text = "Ressoe 8 vezes no evento de investigação \"@1@2\""
  },
  Task_10755_Desc2 = {
    Text = "Ressoe 8 vezes no evento de investigação \"Em Nome da Cera\""
  },
  Task_10755_Name2 = {
    Text = "Eco convulsivo III"
  },
  Task_10756_Desc = {
    Text = "Ressoe 3 vezes no evento de investigação \"@1@2\""
  },
  Task_10756_Desc2 = {
    Text = "Na investigação do evento \"cuidado com os cães\", houve ressonância 3 vezes"
  },
  Task_10756_Name2 = {
    Text = "Eco de Resiliência"
  },
  Task_10757_Desc = {
    Text = "Ressoe 6 vezes no evento de investigação \"@1@2\""
  },
  Task_10757_Desc2 = {
    Text = "Na investigação do evento \"cuidado com os cães\", houve ressonância 6 vezes"
  },
  Task_10757_Name2 = {
    Text = "Eco de Resiliência II"
  },
  Task_10758_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_10758_Name = {
    Text = "Acabe rápido"
  },
  Task_10759_Desc = {
    Text = "Ressoe 10 vezes no evento de investigação \"@1@2\""
  },
  Task_10759_Desc2 = {
    Text = "Na investigação do evento \"cuidado com os cães\", houve ressonância 10 vezes"
  },
  Task_10759_Name2 = {
    Text = "Eco de Resiliência IV"
  },
  Task_10760_Desc = {
    Text = "Ressoe 3 vezes no evento de investigação \"@1@2\""
  },
  Task_10760_Desc2 = {
    Text = "Ressoe 3 vezes no evento de investigação \"No Silêncio\""
  },
  Task_10760_Name2 = {Text = "Eco da dor"},
  Task_10761_Desc = {
    Text = "Ressoe 6 vezes no evento de investigação \"@1@2\""
  },
  Task_10761_Desc2 = {
    Text = "Ressoe 6 vezes no evento de investigação \"No Silêncio\""
  },
  Task_10761_Name2 = {
    Text = "Eco da dor II"
  },
  Task_10762_Desc = {
    Text = "Ressoe 8 vezes no evento de investigação \"@1@2\""
  },
  Task_10762_Desc2 = {
    Text = "Ressoe 8 vezes no evento de investigação \"No Silêncio\""
  },
  Task_10762_Name2 = {
    Text = "Eco da dor III"
  },
  Task_10763_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_10763_Name = {
    Text = "Acabe rápido"
  },
  Task_10764_Desc = {
    Text = "Complete 1 vez o Abismo do Mar Profundo"
  },
  Task_10764_Name = {
    Text = "Escalada - Mar profundo"
  },
  Task_10765_Desc = {
    Text = "Vença a batalha final em até 15 turnos"
  },
  Task_10765_Name = {
    Text = "Acabe rápido"
  },
  Task_10766_Desc = {
    Text = "Passar fase"
  },
  Task_10766_Name = {
    Text = "Concluir fase"
  },
  Task_10767_Desc = {
    Text = "Passar fase"
  },
  Task_10767_Name = {
    Text = "Concluir fase"
  },
  Task_10768_Desc = {
    Text = "Possui 4 despertadores ultra de nível 10"
  },
  Task_10768_Name = {
    Text = "Mestre Superdimensional"
  },
  Task_10769_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_10769_Name = {
    Text = "Segurança em Primeiro Lugar"
  },
  Task_10770_Desc = {
    Text = "Pode ser reivindicado após concluir todas as missões deste capítulo"
  },
  Task_10770_Name = {
    Text = "Maestria em Domínios V"
  },
  Task_10771_Desc = {
    Text = "Complete 1 vez o Domínio do Caos"
  },
  Task_10771_Name = {
    Text = "Escalada - Caos"
  },
  Task_10772_Desc = {
    Text = "Complete a jornada transdimensional 1 vez"
  },
  Task_10772_Name = {
    Text = "Escalada - Dimensão"
  },
  Task_10773_Desc = {
    Text = "Complete a Poça de Carne 1 vez"
  },
  Task_10773_Name = {
    Text = "Escalada - Carne"
  },
  Task_10774_Desc = {
    Text = "Complete a Zona de Fusão 1 vez (pontos de treino 30)"
  },
  Task_10774_Name = {
    Text = "Zona de Desastre de Fusão"
  },
  Task_10775_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10775_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10776_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10776_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10777_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10777_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10778_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10778_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10779_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10779_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10780_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10780_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10781_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10781_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10782_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10782_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10783_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10783_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10784_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10784_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10785_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10785_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10786_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10786_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10787_CompleteCondDesc = {
    Text = "Nível total do despacho >= {s1}"
  },
  Task_10787_Desc = {
    Text = "Coisas brilhantes não são necessariamente ouro, mas devem ser caras.\nDizem que mythag foi fundado por um grupo de alquimistas isolados, cujas ambições vão muito além de transformar pedra em ouro"
  },
  Task_10787_Name = {
    Text = "Tarefa de pesquisa: Notas de alquimia"
  },
  Task_10789_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10789_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10790_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10790_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10791_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10791_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10792_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10792_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10793_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10793_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10794_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10794_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10795_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10795_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10796_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10796_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10797_Desc = {
    Text = "Derrote pelo menos 2 despertadores do caos para completar"
  },
  Task_10797_Name = {
    Text = "Caos é a Escada"
  },
  Task_10798_Desc = {
    Text = "Sobrecarregar o inimigo com 2000 camadas de veneno"
  },
  Task_10798_Name = {
    Text = "Especialista em Toxicologia III"
  },
  Task_10799_Desc = {
    Text = "Sobrecarregar o inimigo com 1000 camadas de veneno"
  },
  Task_10799_Name = {
    Text = "Especialista em Toxicologia II"
  },
  Task_10800_Desc = {
    Text = "Balcão, mate 4 inimigos e obtenha a vitória"
  },
  Task_10800_Name = {
    Text = "Legítima defesa"
  },
  Task_10801_Desc = {
    Text = "Sobrecarregar o inimigo com 5000 camadas de veneno"
  },
  Task_10801_Name = {
    Text = "Especialista em Toxicologia IV"
  },
  Task_10802_Desc = {
    Text = "Concluir masmorra com 30 cartas no baralho"
  },
  Task_10802_Name = {
    Text = "Colecionador de cartas"
  },
  Task_10803_Desc = {
    Text = "Mate 6 inimigos com dano crítico e vença"
  },
  Task_10803_Name = {
    Text = "Violência repentina"
  },
  Task_10804_Desc = {
    Text = "Descarte 30 cartas em uma batalha e vença"
  },
  Task_10804_Name = {
    Text = "Desprezo total"
  },
  Task_10805_Desc = {
    Text = "Concluir a masmorra com 8 cartas de sintoma no baralho"
  },
  Task_10805_Name = {Text = "Azarado"},
  Task_10806_Desc = {
    Text = "Um turno consome 10 de aritmética e você vence"
  },
  Task_10806_Name = {
    Text = "Planejamento perfeito"
  },
  Task_10807_Desc = {
    Text = "Concluir qualquer masmorra com 7 criações"
  },
  Task_10807_Name = {
    Text = "Colecionador de Criação"
  },
  Task_10808_Desc = {
    Text = "Aumente qualquer habilidade do despertador para o nível 5"
  },
  Task_10808_Name = {Text = "Missão 2"},
  Task_10809_Desc = {
    Text = "Edifique um despertador do reino do caos para o estágio 4"
  },
  Task_10809_Name = {
    Text = "Domínio do Caos IV"
  },
  Task_10810_Desc = {
    Text = "Completar 10 transcrições de pacto"
  },
  Task_10810_Name = {Text = "Missão 4"},
  Task_10811_Desc = {
    Text = "Passar por \"Domínio do Caos\" intervalo VIII"
  },
  Task_10811_Name = {Text = "Missão 5"},
  Task_10812_Desc = {
    Text = "Edifique um despertador do reino ultra para o estágio 4"
  },
  Task_10812_Name = {
    Text = "Domínio Superdimensional IV"
  },
  Task_10814_Desc = {
    Text = "Passar fase"
  },
  Task_10814_Name = {
    Text = "Concluir fase"
  },
  Task_10815_Desc = {
    Text = "Possuir no máximo 6 cartões de oração ao passar"
  },
  Task_10815_Name = {
    Text = "Supressão da oração"
  },
  Task_10817_Desc = {
    Text = "Conclua 50 vezes Refinamento de Reagentes"
  },
  Task_10817_Name = {
    Text = "Gênio Farmacêutico"
  },
  Task_10818_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10818_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10819_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10819_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10820_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10820_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10821_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10821_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10822_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10822_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10823_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10823_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10824_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10824_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10825_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_10825_Name = {
    Text = "Acabe rápido"
  },
  Task_10826_Desc = {
    Text = "Passar fase"
  },
  Task_10826_Name = {
    Text = "Concluir fase"
  },
  Task_10827_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10827_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10828_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_10828_Name = {
    Text = "Acabe rápido"
  },
  Task_10830_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10830_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10831_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10831_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10832_Desc = {
    Text = "Passar fase"
  },
  Task_10832_Name = {
    Text = "Concluir fase"
  },
  Task_10833_Desc = {
    Text = "Passar fase"
  },
  Task_10833_Name = {
    Text = "Concluir fase"
  },
  Task_10834_Desc = {
    Text = "Ter pelo menos 10 cartões de oração ao passar"
  },
  Task_10834_Name = {
    Text = "Poder da oração"
  },
  Task_10835_Desc = {
    Text = "Passar fase"
  },
  Task_10835_Name = {
    Text = "Concluir fase"
  },
  Task_10836_Desc = {
    Text = "Vença a batalha final em 20 turnos"
  },
  Task_10836_Name = {
    Text = "Vença a batalha final em 20 turnos"
  },
  Task_10839_Desc = {
    Text = "Concluir com menos de 50 movimentos"
  },
  Task_10839_Name = {
    Text = "Estratégia"
  },
  Task_10840_Desc = {
    Text = "Concluir em 43 turnos"
  },
  Task_10840_Name = {
    Text = "Concluir em 43 turnos"
  },
  Task_10842_Desc = {
    Text = "Complete a dificuldade difícil do evento de investigação \"Cuidado com os cães\""
  },
  Task_10842_Name = {
    Text = "A escultora"
  },
  Task_10844_Desc = {
    Text = "Edifique um despertador do reino do mar profundo para o estágio 2"
  },
  Task_10844_Name = {
    Text = "Domínio do Mar Profundo II"
  },
  Task_10845_Desc = {
    Text = "Passar fase"
  },
  Task_10845_Name = {
    Text = "Concluir fase"
  },
  Task_10848_Desc = {
    Text = "Complete em até 24 passos"
  },
  Task_10848_Name = {
    Text = "Estratégia"
  },
  Task_10852_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10852_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10853_Desc = {
    Text = "Passar fase"
  },
  Task_10853_Name = {
    Text = "Concluir fase"
  },
  Task_10854_Desc = {
    Text = "Passar fase"
  },
  Task_10854_Name = {
    Text = "Concluir fase"
  },
  Task_10855_Desc = {
    Text = "Passar fase"
  },
  Task_10855_Name = {
    Text = "Concluir fase"
  },
  Task_10857_Desc = {
    Text = "Passar fase"
  },
  Task_10857_Name = {
    Text = "Concluir fase"
  },
  Task_10858_Desc = {
    Text = "Passar fase"
  },
  Task_10858_Name = {
    Text = "Concluir fase"
  },
  Task_10859_Desc = {
    Text = "Passar fase"
  },
  Task_10859_Name = {
    Text = "Concluir fase"
  },
  Task_10860_Desc = {
    Text = "Passar fase"
  },
  Task_10860_Name = {
    Text = "Concluir fase"
  },
  Task_10861_Desc = {
    Text = "Passar fase"
  },
  Task_10861_Name = {
    Text = "Concluir fase"
  },
  Task_10862_Desc = {
    Text = "Passar fase"
  },
  Task_10862_Name = {
    Text = "Concluir fase"
  },
  Task_10863_Desc = {
    Text = "Passar fase"
  },
  Task_10863_Name = {
    Text = "Concluir fase"
  },
  Task_10864_Desc = {
    Text = "Passar fase"
  },
  Task_10864_Name = {
    Text = "Concluir fase"
  },
  Task_10865_Desc = {
    Text = "Realizar 100 cerimônias de despertar"
  },
  Task_10865_Name = {
    Text = "Comprar carta"
  },
  Task_10866_Desc = {
    Text = "Passar fase"
  },
  Task_10866_Name = {
    Text = "Concluir fase"
  },
  Task_10867_Desc = {
    Text = "Passar fase"
  },
  Task_10867_Name = {
    Text = "Concluir fase"
  },
  Task_10868_Desc = {
    Text = "Passar fase"
  },
  Task_10868_Name = {
    Text = "Concluir fase"
  },
  Task_10869_Desc = {
    Text = "O total de batalhas resultou em 4 ou menos vezes de exaltação"
  },
  Task_10869_Name = {
    Text = "Calma e Elegância"
  },
  Task_10870_Desc = {
    Text = "Atualizar a habilidade do Despertador 100 vezes"
  },
  Task_10870_Name = {
    Text = "Treinamento de Habilidade IV"
  },
  Task_10871_Desc = {
    Text = "Atualizar a habilidade do Despertador 200 vezes"
  },
  Task_10871_Name = {
    Text = "Treinamento de Habilidade V"
  },
  Task_10872_Desc = {
    Text = "Possui 4 despertadores ultra de nível 60"
  },
  Task_10872_Name = {
    Text = "Mestre Superdimensional VI"
  },
  Task_10873_Desc = {
    Text = "Atualizar a habilidade do Despertador 10 vezes"
  },
  Task_10873_Name = {
    Text = "Treinamento de Habilidade"
  },
  Task_10874_Desc = {
    Text = "Atualizar a habilidade do Despertador 20 vezes"
  },
  Task_10874_Name = {
    Text = "Treinamento de Habilidade II"
  },
  Task_10875_Desc = {
    Text = "Atualizar a habilidade do Despertador 50 vezes"
  },
  Task_10875_Name = {
    Text = "Treinamento de Habilidade III"
  },
  Task_10876_Desc = {
    Text = "Possui 4 despertadores ultra de nível 20"
  },
  Task_10876_Name = {
    Text = "Mestre Superdimensional II"
  },
  Task_10877_Desc = {
    Text = "Possui 4 despertadores ultra de nível 30"
  },
  Task_10877_Name = {
    Text = "Mestre Superdimensional III"
  },
  Task_10878_Desc = {
    Text = "Possui 4 despertadores ultra de nível 40"
  },
  Task_10878_Name = {
    Text = "Mestre Superdimensional IV"
  },
  Task_10879_Desc = {
    Text = "Possui 4 despertadores ultra de nível 50"
  },
  Task_10879_Name = {
    Text = "Mestre Superdimensional V"
  },
  Task_10880_Desc = {
    Text = "Concluir Capítulo Esquecido, Capítulo 2 \"Em nome das estátuas de cera\": Dificuldade"
  },
  Task_10880_Name = {Text = "Missão 3"},
  Task_10881_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_10881_Name = {
    Text = "Segurança em Primeiro Lugar"
  },
  Task_10882_Desc = {
    Text = "Concluir com menos de 35 movimentos"
  },
  Task_10882_Name = {
    Text = "Estratégia"
  },
  Task_10883_Desc = {
    Text = "Pode ser reivindicado após concluir todas as missões deste capítulo"
  },
  Task_10883_Name = {
    Text = "Maestria em Domínios II"
  },
  Task_10884_Desc = {
    Text = "Ter pelo menos 8 cartões de oração ao passar"
  },
  Task_10884_Name = {
    Text = "Poder da oração"
  },
  Task_10885_Desc = {
    Text = "Derrote pelo menos 2 despertadores do caos para completar"
  },
  Task_10885_Name = {
    Text = "Caos é a Escada"
  },
  Task_10886_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_10886_Name = {
    Text = "Segurança em Primeiro Lugar"
  },
  Task_10887_Desc = {
    Text = "Primeira batalha, mate aquelas crianças e recupere suas coisas"
  },
  Task_10887_Name = {
    Text = "Primeira batalha"
  },
  Task_10888_Desc = {
    Text = "Concluir com menos de 40 movimentos"
  },
  Task_10888_Name = {
    Text = "Estratégia"
  },
  Task_10889_Desc = {
    Text = "Possuir no máximo 6 cartões de oração ao passar"
  },
  Task_10889_Name = {
    Text = "Supressão da oração"
  },
  Task_10890_Desc = {
    Text = "Ter pelo menos 10 cartões de oração ao passar"
  },
  Task_10890_Name = {
    Text = "Poder da oração"
  },
  Task_10892_Desc = {
    Text = "Complete em até 28 passos"
  },
  Task_10892_Name = {
    Text = "Estratégia"
  },
  Task_10893_Desc = {
    Text = "Passar fase"
  },
  Task_10893_Name = {
    Text = "Concluir fase"
  },
  Task_10894_Desc = {
    Text = "Passar fase"
  },
  Task_10894_Name = {
    Text = "Concluir fase"
  },
  Task_10895_Desc = {
    Text = "Passar fase"
  },
  Task_10895_Name = {
    Text = "Concluir fase"
  },
  Task_10896_Desc = {
    Text = "Passar fase"
  },
  Task_10896_Name = {
    Text = "Concluir fase"
  },
  Task_10897_Desc = {
    Text = "Passar fase"
  },
  Task_10897_Name = {
    Text = "Concluir fase"
  },
  Task_10898_Desc = {
    Text = "Passar fase"
  },
  Task_10898_Name = {
    Text = "Concluir fase"
  },
  Task_10899_Desc = {
    Text = "Passar fase"
  },
  Task_10899_Name = {
    Text = "Concluir fase"
  },
  Task_10900_Desc = {
    Text = "Concluir com 1% de resistência à morte restante, obter 1 ponto, máximo 600 pontos"
  },
  Task_10900_Name = {
    Text = "Com destreza <size=20><color=#747474>1 ponto para cada 1% de resistência à morte restante ao concluir, até 600 pontos</color></size>"
  },
  Task_10901_Desc = {
    Text = "Passar fase"
  },
  Task_10901_Name = {
    Text = "Concluir fase"
  },
  Task_10902_Desc = {
    Text = "Passar fase"
  },
  Task_10902_Name = {
    Text = "Concluir fase"
  },
  Task_10904_Desc = {
    Text = "Vença a batalha final em até 8 turnos"
  },
  Task_10904_Name = {
    Text = "Acabe rápido"
  },
  Task_10905_Desc = {
    Text = "Lutar contra a escultura de cera subterrânea"
  },
  Task_10905_Name = {Text = "Alvo"},
  Task_10906_Desc = {
    Text = "≤ 3 sintomas ao concluir"
  },
  Task_10906_Name = {Text = "Revigorado"},
  Task_10907_Desc = {
    Text = "Passe por no máximo 7 batalhas"
  },
  Task_10907_Name = {
    Text = "Rompimento preciso"
  },
  Task_10908_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10908_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10909_Desc = {
    Text = "Guardião atingiu o nível 15"
  },
  Task_10909_Name = {
    Text = "Treinamento do Guardião II"
  },
  Task_10910_Desc = {
    Text = "Na investigação do evento \"segredo oriental\", houve ressonância 8 vezes"
  },
  Task_10910_Name = {
    Text = "Eco de gratidão III"
  },
  Task_10911_Desc = {
    Text = "Na investigação do evento \"névoa oriental\", houve ressonância 6 vezes"
  },
  Task_10911_Name = {
    Text = "Eco de gratidão II"
  },
  Task_10912_Desc = {
    Text = "Edifique um despertador do reino da carne para o estágio 2"
  },
  Task_10912_Name = {
    Text = "Maestria da Carne II"
  },
  Task_10913_Desc = {
    Text = "Guinch guinch, guinch guinch......!!"
  },
  Task_10913_Name = {
    Text = "Guinch guinch"
  },
  Task_10914_Desc = {
    Text = "Ir para a Sala do Curador"
  },
  Task_10914_Name = {Text = "Alvo"},
  Task_10915_Desc = {
    Text = "Sincronização com 12 corpos despertadores atingiu o nível 5"
  },
  Task_10915_Name = {
    Text = "Parceiro em sintonia VI"
  },
  Task_10916_Desc = {
    Text = "Complete o evento de investigação \"Segredo Oriental\""
  },
  Task_10916_Name = {
    Text = "Papel de Bala Dourado"
  },
  Task_10917_Desc = {
    Text = "Alcançar nível 5 de afinidade com 16 ativadores"
  },
  Task_10917_Name = {
    Text = "Parceiro em sintonia VIII"
  },
  Task_10918_Desc = {
    Text = "Concluir o evento de investigação\"@1@2\""
  },
  Task_10918_Desc2 = {
    Text = "Complete o evento de investigação \"Cuidado com os cães\""
  },
  Task_10918_Name2 = {
    Text = "Olho da Dimensão Transcendida"
  },
  Task_10919_Desc = {
    Text = "Passar fase"
  },
  Task_10919_Name = {
    Text = "Concluir fase"
  },
  Task_10920_Desc = {
    Text = "Passar fase"
  },
  Task_10920_Name = {
    Text = "Concluir fase"
  },
  Task_10921_Desc = {
    Text = "Passar fase"
  },
  Task_10921_Name = {
    Text = "Concluir fase"
  },
  Task_10922_Desc = {
    Text = "Conclua 200 vezes Ruínas de Ponape"
  },
  Task_10922_Name = {
    Text = "Bênção de Bonaparte III"
  },
  Task_10923_Desc = {
    Text = "Conclua 100 vezes Ruínas de Ponape"
  },
  Task_10923_Name = {
    Text = "Bênção de Bonaparte II"
  },
  Task_10924_Desc = {
    Text = "Conclua 400 vezes Aglomerado do Caos"
  },
  Task_10924_Name = {
    Text = "Teórico de enxame IV"
  },
  Task_10925_Desc = {
    Text = "Conclua 200 vezes Aglomerado do Caos"
  },
  Task_10925_Name = {
    Text = "Teórico de enxame III"
  },
  Task_10926_Desc = {
    Text = "Conclua 50 vezes Ruínas de Ponape"
  },
  Task_10926_Name = {
    Text = "Bênção de Bonaparte"
  },
  Task_10927_Desc = {
    Text = "Conclua 600 vezes Aglomerado do Caos"
  },
  Task_10927_Name = {
    Text = "Teórico de enxame V"
  },
  Task_10928_Desc = {
    Text = "Investigue 240 vezes a Imagem Residual Dimensional"
  },
  Task_10928_Name = {
    Text = "Ruínas Superdimensionais V"
  },
  Task_10929_Desc = {
    Text = "Investigue 120 vezes a Imagem Residual Dimensional"
  },
  Task_10929_Name = {
    Text = "Ruínas Superdimensionais IV"
  },
  Task_10931_Desc = {
    Text = "Conclua 50 vezes Aglomerado do Caos"
  },
  Task_10931_Name = {
    Text = "Teórico de enxame"
  },
  Task_10932_Desc = {
    Text = "Consumir um total de 2500 sigilo negro"
  },
  Task_10932_Name = {
    Text = "Invocação Negra IV"
  },
  Task_10933_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10933_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10934_CompleteCondDesc = {
    Text = "Nível total do despacho >= {s1}"
  },
  Task_10934_Desc = {
    Text = "Toda vida retorna ao mar.\nComo o fluxo incessante do tempo, é o começo do fim"
  },
  Task_10934_Name = {
    Text = "Tarefa de pesquisa: Poema azul"
  },
  Task_10934_UnlockCondDesc = {
    Text = "Guardião desbloqueado no nível 25"
  },
  Task_10935_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10935_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10936_Desc = {
    Text = "60 pontos por partida"
  },
  Task_10936_Name = {
    Text = "Derrote Elites <size=20><color=#747474>60 pontos por partida</color></size>"
  },
  Task_10938_Desc = {
    Text = "Possui 18 contratos de nível 12"
  },
  Task_10938_Name = {
    Text = "Colecionador de pactos III"
  },
  Task_10941_Desc = {
    Text = "Concluir com no máximo 1 carta de despertar, obter 100 pontos"
  },
  Task_10941_Name = {
    Text = "Ignorado  <size=20><color=#747474>Durante a conclusão, um despertador não pode ter mais de 1 cartão</color></size>"
  },
  Task_10944_Desc = {
    Text = "Possui 4 despertadores do mar profundo de nível 20"
  },
  Task_10944_Name = {
    Text = "Senhor do Mar Profundo II"
  },
  Task_10946_Desc = {
    Text = "Eleve quatro despertos ao nível 50"
  },
  Task_10946_Name = {Text = "Missão 2"},
  Task_10947_Desc = {
    Text = "Passar fase"
  },
  Task_10947_Name = {
    Text = "Alvo 1 aguardando embalagem"
  },
  Task_10948_Desc = {
    Text = "Manicômio de Investigação"
  },
  Task_10948_Name = {Text = "Alvo"},
  Task_10949_Desc = {
    Text = "≤ 1 sintoma ao concluir"
  },
  Task_10949_Name = {Text = "Revigorado"},
  Task_10951_Desc = {
    Text = "Concluir com 1% de vida restante, obter 1 ponto, máximo 100 pontos"
  },
  Task_10951_Name = {
    Text = "Vida restante <size=20><color=#747474>1 ponto por cada 1% de vida restante ao concluir, até 100 pontos</color></size>"
  },
  Task_10953_Desc = {
    Text = "Concluir Capítulo Esquecido, Capítulo 2 \"Em nome das estátuas de cera\": Dificuldade"
  },
  Task_10954_Desc = {
    Text = "\"Acalme\" as crianças irritadas"
  },
  Task_10954_Name = {Text = "Alvo"},
  Task_10955_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_10955_Name = {
    Text = "Acabe rápido"
  },
  Task_10956_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_10956_Name = {
    Text = "Acabe rápido"
  },
  Task_10957_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_10957_Name = {
    Text = "Acabe rápido"
  },
  Task_10958_Desc = {
    Text = "Passar fase"
  },
  Task_10958_Name = {
    Text = "Concluir fase"
  },
  Task_10959_Desc = {
    Text = "Concluir o reino sombrio III (incompleto)"
  },
  Task_10962_Desc = {
    Text = "Passar fase"
  },
  Task_10962_Name = {
    Text = "Concluir fase"
  },
  Task_10963_Desc = {
    Text = "Concluir com menos de 35 movimentos"
  },
  Task_10963_Name = {
    Text = "Estratégia"
  },
  Task_10964_Desc = {
    Text = "Passar fase"
  },
  Task_10964_Name = {
    Text = "Dica de alvo até 8 caracteres"
  },
  Task_10965_Desc = {
    Text = "Vença a batalha final em até 15 turnos"
  },
  Task_10965_Name = {
    Text = "Acabe rápido"
  },
  Task_10966_Desc = {
    Text = "Concluir com menos de 40 movimentos"
  },
  Task_10966_Name = {
    Text = "Estratégia"
  },
  Task_10969_Desc = {
    Text = "Vida ≥ 80% ao concluir"
  },
  Task_10969_Name = {
    Text = "Segurança em Primeiro Lugar"
  },
  Task_10970_Desc = {
    Text = "Edifique um despertador do reino do mar profundo para o estágio 4"
  },
  Task_10970_Name = {
    Text = "Domínio do Mar Profundo IV"
  },
  Task_10971_Desc = {
    Text = "Vença a batalha final em até 8 turnos"
  },
  Task_10971_Name = {
    Text = "Acabe rápido"
  },
  Task_10972_Desc = {
    Text = "Edifique um despertador do reino da carne para o estágio 4"
  },
  Task_10972_Name = {
    Text = "Maestria da Carne IV"
  },
  Task_10973_Desc = {
    Text = "Passe por no máximo 7 batalhas"
  },
  Task_10973_Name = {
    Text = "Rompimento preciso"
  },
  Task_10974_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10974_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10975_CompleteCondDesc = {
    Text = "Nível total do despacho >= {s1}"
  },
  Task_10975_Desc = {
    Text = "\"Ele transcreverá seu coração.\"\n\"É mesmo? Então deve estar cheio de cicatrizes.\""
  },
  Task_10975_Name = {
    Text = "Missão de Investigação: Terapia de Imagem"
  },
  Task_10975_UnlockCondDesc = {
    Text = "Concluir o evento de investigação 1-13 desbloqueado"
  },
  Task_10976_Desc = {
    Text = "Concluir Capítulo Esquecido, Capítulo 4 \"No Silêncio\": Dificuldade"
  },
  Task_10976_Name = {Text = "Missão 3"},
  Task_10977_Desc = {
    Text = "Concluir em 26 turnos"
  },
  Task_10977_Name = {
    Text = "Concluir em 26 turnos"
  },
  Task_10981_Desc = {
    Text = "Vença a batalha final em 5 turnos"
  },
  Task_10981_Name = {
    Text = "Vença a batalha final em 5 turnos"
  },
  Task_10982_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10982_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10983_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10983_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10984_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10984_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10985_Desc = {
    Text = "Investigue 60 vezes a Imagem Residual Orgânica"
  },
  Task_10985_Name = {
    Text = "Ruínas de Carne III"
  },
  Task_10986_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10986_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10987_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_10987_Name = {
    Text = "Aprovação perfeita"
  },
  Task_10988_Desc = {
    Text = "Passar fase"
  },
  Task_10988_Name = {
    Text = "Concluir fase"
  },
  Task_10989_Desc = {
    Text = "Passar fase"
  },
  Task_10989_Name = {
    Text = "Concluir fase"
  },
  Task_10991_Desc = {
    Text = "Passar fase"
  },
  Task_10991_Name = {
    Text = "Concluir fase"
  },
  Task_10992_Desc = {
    Text = "Passar fase"
  },
  Task_10992_Name = {
    Text = "Concluir fase"
  },
  Task_10993_Desc = {
    Text = "Cuidado com o que se esconde na escuridão"
  },
  Task_10993_Name = {Text = "Alvo"},
  Task_10994_Desc = {
    Text = "Passar fase"
  },
  Task_10994_Name = {
    Text = "Concluir fase"
  },
  Task_10995_Desc = {
    Text = "Passar fase"
  },
  Task_10995_Name = {
    Text = "Concluir fase"
  },
  Task_10997_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_10997_Name = {
    Text = "Segurança em Primeiro Lugar"
  },
  Task_10998_Desc = {
    Text = "Passe por no máximo 7 batalhas"
  },
  Task_10998_Name = {
    Text = "Rompimento preciso"
  },
  Task_10999_Desc = {
    Text = "Vença a batalha final em até 7 turnos"
  },
  Task_10999_Name = {
    Text = "Acabe rápido"
  },
  Task_11003_Desc = {
    Text = "≤ 1 sintoma ao concluir"
  },
  Task_11003_Name = {Text = "Revigorado"},
  Task_11004_Desc = {
    Text = "Auxiliar Lotan na perseguição aos inimigos"
  },
  Task_11004_Name = {Text = "Alvo"},
  Task_11005_Desc = {
    Text = "Investigue 120 vezes a Imagem Residual do Abismo"
  },
  Task_11005_Name = {
    Text = "Ruínas do Mar Profundo IV"
  },
  Task_11006_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_11006_Name = {
    Text = "Aprovação perfeita"
  },
  Task_11007_Desc = {
    Text = "Concluir o evento de investigação\"@1@2\""
  },
  Task_11007_Desc2 = {
    Text = "Concluir o evento de investigação\"No Silêncio\""
  },
  Task_11007_Name2 = {
    Text = "Mamãe, não dói"
  },
  Task_11008_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_11008_Name = {
    Text = "Aprovação perfeita"
  },
  Task_11009_Desc = {
    Text = "Passar fase"
  },
  Task_11009_Name = {
    Text = "Concluir fase"
  },
  Task_11010_Desc = {
    Text = "Acumular o consumo de 5000 sigilos negros"
  },
  Task_11010_Name = {
    Text = "Invocação Negra V"
  },
  Task_11011_Desc = {
    Text = "Concluir com vida restante ≥ 80%"
  },
  Task_11011_Name = {Text = "Moleza"},
  Task_11012_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_11012_Name = {
    Text = "Acabe rápido"
  },
  Task_11013_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_11013_Name = {
    Text = "Aprovação perfeita"
  },
  Task_11014_Desc = {
    Text = "Fortalecer o pacto 3 vezes"
  },
  Task_11014_Name = {
    Text = "Teste Temporal 2 (Não Ativado)"
  },
  Task_11015_Desc = {
    Text = "Despertar 3 vezes"
  },
  Task_11015_Name = {
    Text = "Teste Temporal 1 (Não Ativado)"
  },
  Task_11016_Desc = {
    Text = "Em combate específico X (elite), o número de camadas do estado de envenenamento (Y) deve ser maior ou igual a 20"
  },
  Task_11016_Name = {
    Text = "Dose Viciante"
  },
  Task_11017_Desc = {
    Text = "Acumule pelo menos 1500 de escudo em um turno na batalha final"
  },
  Task_11017_Name = {
    Text = "Defesa Excessiva"
  },
  Task_11018_Desc = {
    Text = "Acumular o consumo de 500 sigilos negros"
  },
  Task_11018_Name = {
    Text = "Invocação Negra II"
  },
  Task_11019_Desc = {
    Text = "Possui 4 despertadores do mar profundo de nível 30"
  },
  Task_11019_Name = {
    Text = "Senhor do Mar Profundo III"
  },
  Task_11020_Desc = {
    Text = "Passar fase"
  },
  Task_11020_Name = {
    Text = "Concluir fase"
  },
  Task_11021_Desc = {
    Text = "Possui 4 despertadores do mar profundo de nível 50"
  },
  Task_11021_Name = {
    Text = "Senhor do Mar Profundo V"
  },
  Task_11022_Desc = {
    Text = "Passar fase"
  },
  Task_11022_Name = {
    Text = "Concluir fase"
  },
  Task_11023_Desc = {
    Text = "Possui 4 Despertos de nível 50 da Carne"
  },
  Task_11023_Name = {
    Text = "Senhor da Carne V"
  },
  Task_11024_Desc = {
    Text = "Consumir um total de 250 sigilo negro"
  },
  Task_11024_Name = {
    Text = "Convocação Negra"
  },
  Task_11025_Desc = {
    Text = "Possui 4 despertadores do mar profundo de nível 10"
  },
  Task_11025_Name = {
    Text = "Senhor do mar profundo"
  },
  Task_11026_Desc = {
    Text = "Possui 4 Despertos de nível 60 da Carne"
  },
  Task_11026_Name = {
    Text = "Senhor da Carne VI"
  },
  Task_11027_Desc = {
    Text = "Em uma batalha de um tipo específico X, o número de cartas jogadas por turno é maior ou igual a 20"
  },
  Task_11027_Name = {
    Text = "Mestre das cartas"
  },
  Task_11029_Desc = {
    Text = "Ressoe 10 vezes no evento de investigação \"@1@2\""
  },
  Task_11029_Desc2 = {
    Text = "Ressoe 10 vezes no evento de investigação \"No Silêncio\""
  },
  Task_11029_Name2 = {
    Text = "Eco da dor IV"
  },
  Task_11030_Desc = {
    Text = "Ter pelo menos 8 cartões de oração ao passar"
  },
  Task_11030_Name = {
    Text = "Poder da oração"
  },
  Task_11031_Desc = {
    Text = "Passar fase"
  },
  Task_11031_Name = {
    Text = "Concluir fase"
  },
  Task_11032_Desc = {
    Text = "Em uma batalha específica X, o número de cartas adicionais puxadas por turno é maior ou igual a 5"
  },
  Task_11032_Name = {
    Text = "Descoberta acidental"
  },
  Task_11033_Desc = {
    Text = "Concluir o evento de investigação\"Em Nome da Cera\"em dificuldade difícil"
  },
  Task_11033_Name = {
    Text = "Mistério na cera·Difícil"
  },
  Task_11034_Desc = {
    Text = "Repele Dafdell"
  },
  Task_11034_Name = {Text = "Alvo"},
  Task_11035_Desc = {
    Text = "Na batalha específica X, acumule escudo ≥ 200 (Batalha de Elite X)"
  },
  Task_11035_Name = {
    Text = "Inquebrável"
  },
  Task_11036_Desc = {
    Text = "Complete a dificuldade difícil do evento de investigação \"Segredo Oriental\""
  },
  Task_11036_Name = {
    Text = "Névoa oriental·difícil"
  },
  Task_11038_Desc = {
    Text = "≤ 1 resistência à morte ao concluir"
  },
  Task_11038_Name = {
    Text = "Sem tempo para morrer"
  },
  Task_11041_Desc = {
    Text = "Vença a batalha final em até 8 turnos"
  },
  Task_11041_Name = {
    Text = "Acabe rápido"
  },
  Task_11042_Desc = {
    Text = "Procure celeste"
  },
  Task_11042_Name = {Text = "Alvo"},
  Task_11043_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_11043_Name = {
    Text = "Aprovação perfeita"
  },
  Task_11044_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_11044_Name = {
    Text = "Aprovação perfeita"
  },
  Task_11045_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_11045_Name = {
    Text = "Aprovação perfeita"
  },
  Task_11046_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_11046_Name = {
    Text = "Aprovação perfeita"
  },
  Task_11047_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_11047_Name = {
    Text = "Aprovação perfeita"
  },
  Task_11048_Desc = {
    Text = "Completar 100 vezes a tabuada proibida"
  },
  Task_11048_Name = {
    Text = "Gravador de pactos II"
  },
  Task_11050_Desc = {
    Text = "Passar fase"
  },
  Task_11050_Name = {
    Text = "Concluir fase"
  },
  Task_11052_Desc = {
    Text = "Investigue 240 vezes a Imagem Residual Orgânica"
  },
  Task_11052_Name = {
    Text = "Ruínas de Carne V"
  },
  Task_11053_Desc = {
    Text = "Vença a batalha final em 18 turnos"
  },
  Task_11053_Name = {
    Text = "Vença a batalha final em 18 turnos"
  },
  Task_11054_Desc = {
    Text = "Visite a cabana de Harriet"
  },
  Task_11054_Name = {Text = "Alvo"},
  Task_11057_Desc = {
    Text = "Concluir com menos de 40 movimentos"
  },
  Task_11057_Name = {
    Text = "Estratégia"
  },
  Task_11058_Desc = {
    Text = "≤ 1 sintoma ao concluir"
  },
  Task_11058_Name = {Text = "Revigorado"},
  Task_11059_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_11059_Name = {
    Text = "Acabe rápido"
  },
  Task_11060_Desc = {
    Text = "Conclua 100 vezes Aglomerado do Caos"
  },
  Task_11060_Name = {
    Text = "Teórico de enxame II"
  },
  Task_11061_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_11061_Name = {
    Text = "Acabe rápido"
  },
  Task_11062_Desc = {
    Text = "Alcance Murphy"
  },
  Task_11062_Name = {Text = "Alvo"},
  Task_11063_Desc = {
    Text = "Encontre a fonte do som"
  },
  Task_11063_Name = {Text = "Alvo"},
  Task_11064_Desc = {Text = "Obrigado"},
  Task_11064_Name = {Text = "Obrigado,"},
  Task_11065_Desc = {
    Text = "Repele Harriet"
  },
  Task_11065_Name = {Text = "Alvo"},
  Task_11066_Desc = {
    Text = "Não me esqueça"
  },
  Task_11066_Name = {
    Text = "Não me esqueça"
  },
  Task_11067_Desc = {
    Text = "Obrigado a vocês"
  },
  Task_11067_Name = {
    Text = "Obrigado a vocês"
  },
  Task_11068_Desc = {
    Text = "Vença a batalha final em até 15 turnos"
  },
  Task_11068_Name = {
    Text = "Acabe rápido"
  },
  Task_11069_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_11069_Name = {
    Text = "Aprovação perfeita"
  },
  Task_11070_Desc = {
    Text = "Total de 16 Turnos para Completar"
  },
  Task_11070_Name = {
    Text = "Total de 16 Turnos para Completar"
  },
  Task_11071_Desc = {
    Text = "Concluir em 21 turnos"
  },
  Task_11071_Name = {
    Text = "Concluir em 21 turnos"
  },
  Task_11072_Desc = {
    Text = "Total de 11 Turnos para Completar"
  },
  Task_11072_Name = {
    Text = "Total de 11 Turnos para Completar"
  },
  Task_11073_Desc = {
    Text = "Passar fase"
  },
  Task_11073_Name = {
    Text = "Concluir fase"
  },
  Task_11074_Desc = {
    Text = "Passar fase"
  },
  Task_11074_Name = {
    Text = "Concluir fase"
  },
  Task_11075_Desc = {
    Text = "Passar fase"
  },
  Task_11075_Name = {
    Text = "Concluir fase"
  },
  Task_11076_Desc = {
    Text = "Concluir em 31 turnos"
  },
  Task_11076_Name = {
    Text = "Concluir em 31 turnos"
  },
  Task_11077_Desc = {
    Text = "Possui 4 despertadores do caos de nível 50"
  },
  Task_11077_Name = {
    Text = "Senhor do Caos V"
  },
  Task_11078_Desc = {
    Text = "Possui 4 despertadores do caos de nível 40"
  },
  Task_11078_Name = {
    Text = "Senhor do Caos IV"
  },
  Task_11079_Desc = {
    Text = "Possui 4 Despertos de nível 10 da Carne"
  },
  Task_11079_Name = {
    Text = "Senhor da Carne"
  },
  Task_11080_Desc = {
    Text = "Possui 4 despertadores do caos de nível 60"
  },
  Task_11080_Name = {
    Text = "Senhor do Caos VI"
  },
  Task_11081_Desc = {
    Text = "Possui 4 despertadores do caos de nível 10"
  },
  Task_11081_Name = {
    Text = "Senhor do Caos"
  },
  Task_11082_Desc = {
    Text = "Possui 4 despertadores do caos de nível 30"
  },
  Task_11082_Name = {
    Text = "Senhor do Caos III"
  },
  Task_11083_Desc = {
    Text = "Possui 4 despertadores do caos de nível 20"
  },
  Task_11083_Name = {
    Text = "Senhor do Caos II"
  },
  Task_11084_Desc = {
    Text = "Ative 4 resistências à morte em uma batalha e vença"
  },
  Task_11084_Name = {
    Text = "Luta até a morte"
  },
  Task_11085_Desc = {
    Text = "Ataque o inimigo 15 vezes com tentáculos em um turno e vença a partida"
  },
  Task_11085_Name = {
    Text = "Mestre do vórtice"
  },
  Task_11086_Desc = {
    Text = "Ative 5 saltos e vença na rodada transdimensional"
  },
  Task_11086_Name = {
    Text = "Transcendental da dimensão"
  },
  Task_11087_Desc = {
    Text = "Devore 5 embriões em um turno e vença"
  },
  Task_11087_Name = {Text = "Faminto"},
  Task_11088_Desc = {
    Text = "Jogue 15 cartas em um turno e vença"
  },
  Task_11088_Name = {Text = "Minha vez"},
  Task_11089_Desc = {
    Text = "Jogue 6 cartas de sintomas em um turno e vença"
  },
  Task_11089_Name = {
    Text = "Paciente grave"
  },
  Task_11090_Desc = {
    Text = "Jogue 10 cartas de ataque em um turno e vença"
  },
  Task_11090_Name = {
    Text = "Golpe infinito"
  },
  Task_11091_Desc = {
    Text = "Ao vencer a batalha, a mão, a pilha de descarte e a pilha de cartas puxadas têm no máximo 8 cartas"
  },
  Task_11091_Name = {
    Text = "Bolsos vazios"
  },
  Task_11092_Desc = {
    Text = "Perseguição\"24\""
  },
  Task_11092_Name = {Text = "Alvo"},
  Task_11094_Desc = {
    Text = "Complete a dificuldade difícil do evento de investigação \"Cuidado com os cães\""
  },
  Task_11094_Name = {
    Text = "Olho Transdimensional·Difícil"
  },
  Task_11095_Desc = {
    Text = "Gaste 500000 rosa dourada"
  },
  Task_11095_Name = {
    Text = "Esbanjar dinheiro"
  },
  Task_11096_Desc = {
    Text = "Gaste 1000000 rosa dourada"
  },
  Task_11096_Name = {
    Text = "Esbanjar dinheiro II"
  },
  Task_11097_Desc = {
    Text = "Ao vencer a batalha contra o chefe, ganha 1200 pontos"
  },
  Task_11097_Name = {
    Text = "Derrote Chefes <size=20><color=#747474>1200 pontos por vitória</color></size>"
  },
  Task_11098_Desc = {
    Text = "Vença a batalha final em 9 turnos"
  },
  Task_11098_Name = {
    Text = "Vença a batalha final em 9 turnos"
  },
  Task_11099_Desc = {
    Text = "Voltar para o mestre"
  },
  Task_11099_Name = {Text = "Alvo"},
  Task_11100_Desc = {
    Text = "Explorar a origem do som"
  },
  Task_11100_Name = {Text = "Alvo"},
  Task_11101_Desc = {
    Text = "Vença a batalha final em até 8 turnos"
  },
  Task_11101_Name = {
    Text = "Acabe rápido"
  },
  Task_11102_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_11102_Name = {
    Text = "Aprovação perfeita"
  },
  Task_11103_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_11103_Name = {
    Text = "Aprovação perfeita"
  },
  Task_11104_Desc = {
    Text = "Vença a batalha final em até 15 turnos"
  },
  Task_11104_Name = {
    Text = "Acabe rápido"
  },
  Task_11105_Desc = {
    Text = "Passar fase"
  },
  Task_11105_Name = {
    Text = "Concluir fase"
  },
  Task_11106_Desc = {
    Text = "Possui 4 Despertos de nível 30 da Carne"
  },
  Task_11106_Name = {
    Text = "Senhor da Carne III"
  },
  Task_11107_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_11107_Name = {
    Text = "Aprovação perfeita"
  },
  Task_11108_Desc = {
    Text = "Encontre a estátua de cera \"Primavera\""
  },
  Task_11108_Name = {Text = "Alvo"},
  Task_11109_Desc = {
    Text = "Atravessar o convés"
  },
  Task_11109_Name = {Text = "Alvo"},
  Task_11111_Desc = {
    Text = "Passar fase"
  },
  Task_11111_Name = {
    Text = "Concluir fase"
  },
  Task_11112_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_11112_Name = {
    Text = "Acabe rápido"
  },
  Task_11113_Desc = {
    Text = "Alcance o Caçador de Crânios"
  },
  Task_11113_Name = {Text = "Alvo"},
  Task_11114_Desc = {
    Text = "Vença a batalha final em 8 turnos"
  },
  Task_11114_Name = {
    Text = "Vença a batalha final em 8 turnos"
  },
  Task_11115_Desc = {
    Text = "Concluir em 58 turnos"
  },
  Task_11115_Name = {
    Text = "Concluir em 58 turnos"
  },
  Task_11116_Desc = {
    Text = "Completar uma missão diária"
  },
  Task_11116_Name = {
    Text = "Desafio diário"
  },
  Task_11117_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_11117_Name = {
    Text = "Aprovação perfeita"
  },
  Task_11118_Desc = {
    Text = "Passar fase"
  },
  Task_11118_Name = {
    Text = "Concluir fase"
  },
  Task_11119_Desc = {
    Text = "Elimine o corpo dissoluto"
  },
  Task_11119_Name = {Text = "Alvo"},
  Task_11120_Desc = {
    Text = "Passar fase"
  },
  Task_11120_Name = {
    Text = "Concluir fase"
  },
  Task_11121_Desc = {
    Text = "Subir no barco salva-vidas"
  },
  Task_11121_Name = {Text = "Alvo"},
  Task_11122_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_11122_Name = {
    Text = "Acabe rápido"
  },
  Task_11123_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_11123_Name = {
    Text = "Acabe rápido"
  },
  Task_11124_Desc = {
    Text = "Passar fase"
  },
  Task_11124_Name = {
    Text = "Concluir fase"
  },
  Task_11125_Desc = {
    Text = "Pode ser reivindicado após concluir todas as missões deste capítulo"
  },
  Task_11125_Name = {
    Text = "Maestria em Domínios IV"
  },
  Task_11126_Desc = {
    Text = "Conclua 200 vezes Refinamento de Reagentes"
  },
  Task_11126_Name = {
    Text = "Mestre de Modulação III"
  },
  Task_11128_Desc = {
    Text = "Sem usar o Conhecimento de Emergência para passar"
  },
  Task_11128_Name = {
    Text = "Concluir o jogo com uma vida <size=20><color=#747474>Sem usar o Conhecimento de Emergência</color></size>"
  },
  Task_11129_Desc = {
    Text = "Voltar à recepção e encontrar Pandia"
  },
  Task_11129_Name = {Text = "Alvo"},
  Task_11130_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_11130_Name = {
    Text = "Aprovação perfeita"
  },
  Task_11135_Desc = {
    Text = "Fugir de miryam"
  },
  Task_11135_Name = {Text = "Alvo"},
  Task_11136_Desc = {
    Text = "Aumente a habilidade do despertador um total de 6 vezes"
  },
  Task_11136_Name = {Text = "Missão 4"},
  Task_11137_Desc = {
    Text = "Conclua 1 vez Existência Transcendental"
  },
  Task_11137_Name = {Text = "Missão 5"},
  Task_11138_Desc = {
    Text = "Realize 1 síntese de materiais na sala de alquimia"
  },
  Task_11138_Name = {Text = "Missão 1"},
  Task_11139_Desc = {
    Text = "Eleve quatro despertos ao nível 30"
  },
  Task_11139_Name = {Text = "Missão 2"},
  Task_11140_Desc = {
    Text = "Passar por \"Domínio do Caos\" intervalo IV"
  },
  Task_11140_Name = {Text = "Missão 3"},
  Task_11141_Desc = {
    Text = "Concluir em 39 turnos"
  },
  Task_11141_Name = {
    Text = "Concluir em 39 turnos"
  },
  Task_11142_Desc = {
    Text = "Concluir em 33 turnos"
  },
  Task_11142_Name = {
    Text = "Concluir em 33 turnos"
  },
  Task_11143_Desc = {
    Text = "Concluir em 54 turnos"
  },
  Task_11143_Name = {
    Text = "Concluir em 54 turnos"
  },
  Task_11144_Desc = {
    Text = "Concluir em 48 turnos"
  },
  Task_11144_Name = {
    Text = "Concluir em 48 turnos"
  },
  Task_11145_Desc = {
    Text = "Total de 14 Turnos para Completar"
  },
  Task_11145_Name = {
    Text = "Total de 14 Turnos para Completar"
  },
  Task_11146_Desc = {
    Text = "Concluir com menos de 50 movimentos"
  },
  Task_11146_Name = {
    Text = "Estratégia"
  },
  Task_11147_Desc = {
    Text = "Concluir em 26 turnos"
  },
  Task_11147_Name = {
    Text = "Concluir em 26 turnos"
  },
  Task_11148_Desc = {
    Text = "Concluir em 20 turnos"
  },
  Task_11148_Name = {
    Text = "Concluir em 20 turnos"
  },
  Task_11149_Desc = {
    Text = "Passar fase"
  },
  Task_11149_Name = {
    Text = "Concluir fase"
  },
  Task_11150_Desc = {
    Text = "Concluir em 66 turnos"
  },
  Task_11150_Name = {
    Text = "Concluir em 66 turnos"
  },
  Task_11151_Desc = {
    Text = "Concluir em 60 turnos"
  },
  Task_11151_Name = {
    Text = "Concluir em 60 turnos"
  },
  Task_11152_Desc = {
    Text = "Concluir todas as missões da fase para receber a recompensa"
  },
  Task_11152_Name = {Text = "Sexta fase"},
  Task_11153_Desc = {
    Text = "Pode ser reivindicado após concluir todas as missões deste capítulo"
  },
  Task_11153_Name = {
    Text = "Maestria em Domínios I"
  },
  Task_11154_Desc = {
    Text = "Passar fase"
  },
  Task_11154_Name = {
    Text = "Concluir fase"
  },
  Task_11155_Desc = {
    Text = "≤ 3 sintomas ao concluir"
  },
  Task_11155_Name = {Text = "Revigorado"},
  Task_11156_Desc = {
    Text = "Concluir Capítulo Esquecido, Capítulo 1 \"Segredos do Leste\""
  },
  Task_11157_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_11157_Name = {
    Text = "Aprovação perfeita"
  },
  Task_116471_Desc = {
    Text = "Use um Corpo Desperto do Domínio do Mar Profundo para vencer em \"Sangue amargo fundido\" duas vezes"
  },
  Task_116472_Desc = {
    Text = "Concluir qualquer dificuldade de \"Levantamento do vento\""
  },
  Task_116473_Desc = {
    Text = "Sangue amargo fundido · Concluir"
  },
  Task_116474_Desc = {
    Text = "Concluir \"Asas Gêmeas\" no nível de dificuldade Loucura"
  },
  Task_116475_Desc = {
    Text = "Concluir qualquer dificuldade de \"Conto de fadas de aventura\""
  },
  Task_116476_Desc = {
    Text = "Concluir \"Além do horizonte · Parte 2\" na Visão de Sonhos Estranhos"
  },
  Task_116477_Desc = {
    Text = "Use um Corpo Desperto do Ultra Domínio para vencer em \"Sangue amargo fundido\" uma vez"
  },
  Task_116478_Desc = {
    Text = "Concluir \"Veneno do Esquecimento\" em qualquer dificuldade"
  },
  Task_116479_Desc = {
    Text = "Concluir qualquer dificuldade de \"Era Inocente\""
  },
  Task_116480_Desc = {
    Text = "Use um Corpo Desperto do Domínio do Caos para vencer duas vezes em \"Sangue amargo fundido\""
  },
  Task_116481_Desc = {
    Text = "Completar todas as conquistas de \"Sangue Amargo Fundido · Concluir\""
  },
  Task_116482_Desc = {
    Text = "Concluir no nível de loucura de\"Era Inocente\""
  },
  Task_116483_Desc = {
    Text = "Concluir qualquer dificuldade de \"Despertar Silencioso\""
  },
  Task_116484_Desc = {
    Text = "Concluir qualquer dificuldade de \"Livro de contas antigo\""
  },
  Task_116485_Desc = {
    Text = "Concluir qualquer dificuldade de \"Livro de contas antigo\""
  },
  Task_116486_Desc = {
    Text = "Sangue amargo fundido · Loucura"
  },
  Task_116487_Desc = {
    Text = "Use um despertador do Corpo Desperto do Domínio do Mar Profundo para vencer em \"Sangue amargo fundido\" uma vez"
  },
  Task_116488_Desc = {
    Text = "Sangue amargo fundido · Domínio"
  },
  Task_116489_Desc = {
    Text = "Concluir qualquer dificuldade de \"Asas Gêmeas\""
  },
  Task_116490_Desc = {
    Text = "Concluir \"Veneno do Esquecimento\" em qualquer dificuldade"
  },
  Task_116491_Desc = {
    Text = "Concluir \"Conto de fadas de aventura\" na dificuldade de loucura"
  },
  Task_116492_Desc = {
    Text = "Concluir \"Livro de contas antigo\" no nível de dificuldade Loucura"
  },
  Task_116493_Desc = {
    Text = "Concluir \"Levantamento do vento\" em qualquer dificuldade"
  },
  Task_116494_Desc = {
    Text = "Concluir \"Despertar Silencioso\" na dificuldade de loucura"
  },
  Task_116495_Desc = {
    Text = "Concluir qualquer dificuldade de \"Conto de fadas de aventura\""
  },
  Task_116496_Desc = {
    Text = "Concluir qualquer dificuldade de \"Era Inocente\""
  },
  Task_116497_Desc = {
    Text = "Concluir \"Veneno do Esquecimento\" na dificuldade de loucura"
  },
  Task_116498_Desc = {
    Text = "Use um Corpo Desperto do Domínio da Carne e Sangue para vencer em \"Sangue amargo fundido\" duas vezes"
  },
  Task_116499_Desc = {
    Text = "Concluir \"Levantamento do vento\" na dificuldade de loucura"
  },
  Task_116500_Desc = {
    Text = "Use um Corpo Desperto do Domínio da Carne e Sangue para vencer em \"Sangue amargo fundido\" uma vez"
  },
  Task_116501_Desc = {
    Text = "Concluir qualquer dificuldade de \"Asas Gêmeas\""
  },
  Task_116502_Desc = {
    Text = "Concluir qualquer dificuldade de \"Despertar Silencioso\""
  },
  Task_116503_Desc = {
    Text = "Use o Corpo Desperto do Ultra Domínio para vencer em \"Sangue amargo fundido\" duas vezes"
  },
  Task_116504_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer uma vez em \"Sangue amargo fundido\""
  },
  Task_116767_Desc = {
    Text = "Concluir 1 vez a fase de teste do Pollux"
  },
  Task_116768_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_116769_Desc = {
    Text = "Concluir a Existência Transcendental 1 vez"
  },
  Task_116770_Desc = {
    Text = "Concluir a Existência Transcendental 1 vez"
  },
  Task_116771_Desc = {
    Text = "Completar 20 tarefas de envio"
  },
  Task_116772_Desc = {
    Text = "Conclua 2 semanas de provas semanais"
  },
  Task_116773_Desc = {
    Text = "Concluir 20 tarefas de envio"
  },
  Task_116774_Desc = {
    Text = "Completar 20 tarefas de envio"
  },
  Task_116775_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_116776_Desc = {
    Text = "Concluir 20 tarefas de envio"
  },
  Task_116777_Desc = {
    Text = "Consumir 1.500 pontos de Lingfétide"
  },
  Task_116778_Desc = {
    Text = "Consumir 1.500 pontos de Lingfétide"
  },
  Task_116779_Desc = {
    Text = "Despertar 30 vezes"
  },
  Task_116780_Desc = {
    Text = "Conclua 2 semanas de provas semanais"
  },
  Task_116781_Desc = {
    Text = "Despertar 30 vezes"
  },
  Task_116782_Desc = {
    Text = "Concluir 1 vez a fase de teste do Pollux"
  },
  Task_116793_Desc = {
    Text = "Complete 3 vitórias nesta temporada"
  },
  Task_116793_Name = {
    Text = "3 vitórias"
  },
  Task_116794_Desc = {
    Text = "Complete 1 vitória nesta temporada"
  },
  Task_116794_Name = {Text = "1 vitória"},
  Task_116795_Desc = {
    Text = "Complete 6 vitórias nesta temporada"
  },
  Task_116795_Name = {
    Text = "6 vitórias"
  },
  Task_116796_Desc = {
    Text = "Complete 10 vitórias nesta temporada"
  },
  Task_116796_Name = {
    Text = "10 vitórias"
  },
  Task_116809_Desc = {
    Text = "Completar Visão de Sonhos Estranhos \"Adeus, Terra do Nunca\""
  },
  Task_116809_Name = {
    Text = "Resquício sonoro do sonho bonito"
  },
  Task_116810_Desc = {
    Text = "Concluir Visão de Sonhos Estranhos \"Adeus, Terra do Nunca\" na dificuldade difícil"
  },
  Task_116810_Name = {
    Text = "Resquício sonoro do sonho·Dificuldade"
  },
  Task_116820_Name = {
    Text = "Derrote o BOSS 3 N vezes"
  },
  Task_116821_Name = {
    Text = "Derrote o BOSS 6 N vezes"
  },
  Task_116822_Name = {
    Text = "Matar todos os BOSS"
  },
  Task_116823_Name = {
    Text = "Derrote o BOSS 5 N vezes"
  },
  Task_116824_Name = {
    Text = "Derrote o BOSS 1 N vezes"
  },
  Task_116825_Name = {
    Text = "Derrote o BOSS 4 N vezes"
  },
  Task_116826_Name = {
    Text = "Derrote o BOSS 7 N vezes"
  },
  Task_116827_Name = {
    Text = "Derrote o BOSS 2 N vezes"
  },
  Task_116884_Desc = {
    Text = "Login acumulado 11 dias"
  },
  Task_116885_Desc = {
    Text = "Login acumulado 13 dias"
  },
  Task_116886_Desc = {
    Text = "Login acumulado 7 dias"
  },
  Task_116887_Desc = {
    Text = "Login acumulado 9 dias"
  },
  Task_116888_Desc = {
    Text = "Login acumulado 10 dias"
  },
  Task_116890_Desc = {
    Text = "Login acumulado 8 dias"
  },
  Task_116891_Desc = {
    Text = "Login acumulado 16 dias"
  },
  Task_116892_Desc = {
    Text = "Login acumulado 15 dias"
  },
  Task_116894_Desc = {
    Text = "Login acumulado 4 dias"
  },
  Task_116895_Desc = {
    Text = "Login acumulado 5 dias"
  },
  Task_116896_Desc = {
    Text = "Login acumulado 3 dias"
  },
  Task_116897_Desc = {
    Text = "Login acumulado 6 dias"
  },
  Task_116899_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_116900_Desc = {
    Text = "Login acumulado 14 dias"
  },
  Task_116901_Desc = {
    Text = "Login acumulado 2 dias"
  },
  Task_116903_Desc = {
    Text = "Login acumulado 12 dias"
  },
  Task_117156_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer em \"Cidade do Lago\" uma vez"
  },
  Task_117157_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer em \"Cidade do Lago\" uma vez"
  },
  Task_117158_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer em \"Cidade do Lago\" uma vez"
  },
  Task_117159_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer 1 vez em \"Cidade do Lago\""
  },
  Task_117304_Desc = {
    Text = "Complete 1 vitória nesta temporada"
  },
  Task_117304_Name = {Text = "1 vitória"},
  Task_117305_Desc = {
    Text = "Complete 6 vitórias nesta temporada"
  },
  Task_117305_Name = {
    Text = "6 vitórias"
  },
  Task_117306_Desc = {
    Text = "Complete 3 vitórias nesta temporada"
  },
  Task_117306_Name = {
    Text = "3 vitórias"
  },
  Task_117307_Desc = {
    Text = "Complete 10 vitórias nesta temporada"
  },
  Task_117307_Name = {
    Text = "10 vitórias"
  },
  Task_117487_Desc = {
    Text = "Concluir Visão de Sonhos Estranhos \"Adeus, Terra do Nunca\" na dificuldade difícil"
  },
  Task_117487_Name = {
    Text = "Nunca desistir · Dificuldade"
  },
  Task_117488_Desc = {
    Text = "Completar Visão de Sonhos Estranhos \"Adeus, Terra do Nunca\""
  },
  Task_117488_Name = {
    Text = "Nunca desistir"
  },
  Task_117489_Desc = {
    Text = "Completar \"Além do horizonte · baixo\" na Visão de Sonhos Estranhos"
  },
  Task_117489_Name = {
    Text = "Acima do céu azul"
  },
  Task_118481_Desc = {
    Text = "Leve Murphy"
  },
  Task_118481_Name = {Text = "Alvo"},
  Task_118482_Desc = {
    Text = "Invadir o local da cerimônia para resgatar Murphy"
  },
  Task_118482_Name = {Text = "Alvo"},
  Task_118483_Desc = {
    Text = "Reentrada no Paraíso"
  },
  Task_118483_Name = {Text = "Alvo"},
  Task_118484_Desc = {
    Text = "Revelando o véu do sonho"
  },
  Task_118484_Name = {Text = "Alvo"},
  Task_118485_Desc = {
    Text = "Observar a cerimônia de navegação"
  },
  Task_118485_Name = {Text = "Alvo"},
  Task_118486_Desc = {
    Text = "Enfrentando os peixes voadores no céu"
  },
  Task_118486_Name = {Text = "Alvo"},
  Task_118487_Desc = {
    Text = "Derrote os marinheiros que perseguem"
  },
  Task_118487_Name = {Text = "Alvo"},
  Task_118488_Desc = {
    Text = "Chegamos ao fim do caminho"
  },
  Task_118488_Name = {Text = "Alvo"},
  Task_118489_Desc = {
    Text = "Eliminar \"eu\""
  },
  Task_118489_Name = {Text = "Alvo"},
  Task_118490_Desc = {
    Text = "Salvar Murphy em meio ao caos"
  },
  Task_118490_Name = {Text = "Alvo"},
  Task_118787_Desc = {
    Text = "Canto do Feto Sagrado"
  },
  Task_118791_Desc = {
    Text = "Cadeia de Escuridão"
  },
  Task_118796_Desc = {
    Text = "Restos do Mar de Areia"
  },
  Task_118799_Desc = {
    Text = "Barco das Águas Escuras"
  },
  Task_118809_Desc = {
    Text = "Parede de Areia Desértica"
  },
  Task_118821_Desc = {
    Text = "O segredo das figuras de cera"
  },
  Task_118826_Desc = {
    Text = "Resíduo turvo"
  },
  Task_118835_Desc = {
    Text = "Resíduo das Profundezas"
  },
  Task_118837_Desc = {
    Text = "Museu de Cera Enlouquecido"
  },
  Task_118842_Desc = {
    Text = "Busca de cupons de ouro"
  },
  Task_118845_Desc = {
    Text = "Mar de Tempestade Exterior"
  },
  Task_118852_Desc = {
    Text = "Resíduo orgânico"
  },
  Task_118856_Desc = {
    Text = "Cidade Anômala"
  },
  Task_118860_Desc = {
    Text = "Lágrimas de boneca"
  },
  Task_118871_Desc = {
    Text = "Garganta de Schwarzschild"
  },
  Task_118873_Desc = {
    Text = "Ninho de Vermes"
  },
  Task_118877_Desc = {
    Text = "Preparação e tempera"
  },
  Task_118879_Desc = {
    Text = "Cluster caótico"
  },
  Task_118881_Desc = {
    Text = "Fissura Primordial"
  },
  Task_118892_Desc = {
    Text = "Grieta piadosa"
  },
  Task_118907_Desc = {
    Text = "Ruínas de Ponape"
  },
  Task_118913_Desc = {
    Text = "Sombra além dos limites"
  },
  Task_118915_Desc = {
    Text = "Maré do Poço Negro"
  },
  Task_118917_Desc = {
    Text = "Resíduo dimensional"
  },
  Task_118918_Desc = {
    Text = "Montanhas do Caos"
  },
  Task_118922_Desc = {
    Text = "Cidade da Névoa Monstruosa"
  },
  Task_118979_Desc = {
    Text = "Oponente à altura·Rodízio"
  },
  Task_118980_Desc = {
    Text = "Obter 20 vitórias sem usar \"<color=#ae6abb>Luminis</color>\" Corpo Desperto"
  },
  Task_118981_Desc = {
    Text = "Clique no seu ícone durante a batalha para enviar a expressão \"Olá\" ou \"Hi\" a 3 oponentes."
  },
  Task_118982_Desc = {
    Text = "Atingiu 500 pontos no modo de pré-configuração"
  },
  Task_118983_Desc = {
    Text = "Obter 20 vitórias sem usar o corpo desperto \"<color=#76bf9d>bênção</color>\""
  },
  Task_118984_Desc = {
    Text = "Alcançou 1000 pontos no modo de seleção da roda"
  },
  Task_118985_Desc = {
    Text = "Pontuação de 2500 alcançada no modo de seleção da roda"
  },
  Task_118986_Desc = {
    Text = "Concluir todas as conquistas de \"Iluminação de Fase\""
  },
  Task_118987_Desc = {
    Text = "Obter 20 vitórias sem usar o corpo desperto \"<color=#6a97c2>Guardião</color>\""
  },
  Task_118988_Desc = {
    Text = "Iluminação de Fase"
  },
  Task_118989_Desc = {
    Text = "Participe de uma batalha de traphase com 16 expressões de combate de uma só vez"
  },
  Task_118990_Desc = {
    Text = "Copiar a formação do oponente após o término da batalha da Fase de Duelo"
  },
  Task_118991_Desc = {
    Text = "Participar 1 vez no \"Modo de seleção da roda\""
  },
  Task_118992_Desc = {
    Text = "Alcançou 2000 pontos no modo de pré-configuração"
  },
  Task_118993_Desc = {
    Text = "Alcançou 2000 pontos no modo de seleção da roda"
  },
  Task_118994_Desc = {
    Text = "Atingiu 500 pontos no modo de seleção da roda"
  },
  Task_118995_Desc = {
    Text = "Após o fim da batalha na fase de duelo, jogue \"mais uma partida\" com o oponente."
  },
  Task_118996_Desc = {
    Text = "Alcançou 1000 pontos no modo de pré-configuração"
  },
  Task_118997_Desc = {
    Text = "Não usar o corpo desperto \"<color=#c26669>Conflito</color>\" para obter 20 vitórias"
  },
  Task_118998_Desc = {
    Text = "Elogios nos comentários das cartas dentro de \"Coleção\""
  },
  Task_118999_Desc = {
    Text = "Teste do Corpo Desperto na seção \"Coleção\" e derrote 1 \"gato preto familiar\""
  },
  Task_119000_Desc = {
    Text = "Alcançou 3000 pontos no modo de pré-configuração"
  },
  Task_119001_Desc = {
    Text = "Participar 1 vez no \"Modo de pré-configuração\""
  },
  Task_119002_Desc = {
    Text = "Alcançou 1500 pontos no modo de pré-configuração"
  },
  Task_119003_Desc = {
    Text = "No modo de seleção da roda, alcançou 3000 pontos"
  },
  Task_119004_Desc = {
    Text = "Alcançou 1500 pontos no modo de seleção da roda"
  },
  Task_119005_Desc = {
    Text = "Oponente à altura·Pré-formação"
  },
  Task_119006_Desc = {
    Text = "Assista à \"reprodução\" da \"fase de duelo\" nos \"registros de batalha\" do \"Arquivo do Guardião\""
  },
  Task_119007_Desc = {
    Text = "Participe 1 vez do \"Combate de senha\""
  },
  Task_119008_Desc = {
    Text = "Alcançou 2500 pontos no modo de pré-configuração"
  },
  Task_119009_Desc = {
    Text = "Não usar o Despertar de \"<color=#c3aa64>Estrela Infausta</color>\" para obter 20 vitórias"
  },
  Task_119010_Desc = {
    Text = "Discernimento Universal"
  },
  Task_119193_Desc = {
    Text = "Extrair um total de 68000 líquido de origem"
  },
  Task_119201_Desc = {
    Text = "Extrair um total de 54000 líquido de origem"
  },
  Task_119212_Desc = {
    Text = "Extrair um total de 42000 líquido de origem"
  },
  Task_119216_Desc = {
    Text = "Extrair um total de 48000 líquido de origem"
  },
  Task_119217_Desc = {
    Text = "Extrair um total de 36000 líquido de origem"
  },
  Task_119695_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_119696_Desc = {
    Text = "Concluir o Capítulo Esquecido 4 \"No Silêncio\""
  },
  Task_119697_Desc = {
    Text = "Concluir o Capítulo 4 da Crônica das Estrelas \"Paraíso\""
  },
  Task_119698_Desc = {
    Text = "Uso acumulado de 200 ordens de chave"
  },
  Task_119699_Desc = {
    Text = "Concluir o Capítulo Esquecido 7 \"Rio do Desejo\""
  },
  Task_120441_Desc = {
    Text = "Completar o Capítulo 7 da \"Operação de investigação\""
  },
  Task_120500_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_120501_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_120502_Desc = {
    Text = "Ressoe 2 vezes no evento de investigação \"@1@2\""
  },
  Task_120502_Desc2 = {
    Text = "Ressoe 2 vezes no evento de investigação \"Paraíso\""
  },
  Task_120502_Name2 = {
    Text = "Eco da Ilusão"
  },
  Task_120503_Desc = {
    Text = "Concluir o evento de investigação\"@1@2\""
  },
  Task_120503_Desc2 = {
    Text = "Concluir o evento de investigação \"Paraíso\""
  },
  Task_120503_Name2 = {
    Text = "Colapso do Paraíso"
  },
  Task_120504_Desc = {
    Text = "Concluir o Capítulo 4 do Capítulo das Estrelas 4-6"
  },
  Task_120505_Desc = {
    Text = "Concluir a investigação de eventos \"Paraíso\" em dificuldade difícil"
  },
  Task_120505_Name = {
    Text = "Colapso do Paraíso: Difícil"
  },
  Task_120506_Desc = {
    Text = "Ressoe 6 vezes no evento de investigação \"@1@2\""
  },
  Task_120506_Desc2 = {
    Text = "Ressoe 6 vezes na investigação do evento \"Paraíso\""
  },
  Task_120506_Name2 = {
    Text = "Eco da Ilusão III"
  },
  Task_120507_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_120508_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_120509_Desc = {
    Text = "Concluir Capítulo das Estrelas 4-10: Dificuldade"
  },
  Task_120510_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_120511_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_120512_Desc = {
    Text = "Concluir o Capítulo 4 do Capítulo das Estrelas 4-6"
  },
  Task_120514_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_120515_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_120516_Desc = {
    Text = "Concluir o Capítulo 4 do Capítulo das Estrelas, 4-5, na Dificuldade"
  },
  Task_120517_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_120518_Desc = {
    Text = "Concluir o Capítulo 4 do Capítulo das Estrelas, 4-5, na Dificuldade"
  },
  Task_120519_Desc = {
    Text = "Concluir Capítulo das Estrelas 4-16"
  },
  Task_120520_Desc = {
    Text = "Ressoe 7 vezes no evento de investigação \"@1@2\""
  },
  Task_120520_Desc2 = {
    Text = "Ressoe 7 vezes na investigação de eventos \"Paraíso\""
  },
  Task_120520_Name2 = {
    Text = "Eco da Ilusão IV"
  },
  Task_120521_Desc = {
    Text = "Concluir Capítulo das Estrelas 4-10: Dificuldade"
  },
  Task_120522_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_120523_Desc = {
    Text = "Ressoou 4 vezes no evento de investigação \"@1@2\""
  },
  Task_120523_Desc2 = {
    Text = "Ressoe 4 vezes na investigação de eventos \"Paraíso\""
  },
  Task_120523_Name2 = {
    Text = "Eco da Ilusão II"
  },
  Task_120524_Desc = {
    Text = "Concluir Capítulo das Estrelas 4-16"
  },
  Task_120535_Desc = {
    Text = "Concluir o Capítulo Esquecido 4 \"No Silêncio\""
  },
  Task_120536_Desc = {
    Text = "Concluir o Capítulo Esquecido 7 \"Rio do Desejo\""
  },
  Task_120537_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_120538_Desc = {
    Text = "Concluir o Capítulo 4 da Crônica das Estrelas \"Paraíso\""
  },
  Task_120549_Desc = {
    Text = "Lute até o final em 100 partidas na Fase de Duelo sem se render"
  },
  Task_120850_Desc = {
    Text = "Apenas use o Corpo Desperto do Domínio da Carne e Sangue para concluir 1 vez \"Mergulho Fantasmal\""
  },
  Task_120851_Desc = {
    Text = "Use o Domínio do Caos e o Corpo Desperto do Ultra Domínio para concluir 1 vez \"Mergulho Fantasmal\""
  },
  Task_120852_Desc = {
    Text = "Apenas use o Corpo Desperto do Domínio do Caos para concluir 1 vez \"Mergulho Fantasmal\""
  },
  Task_120855_Desc = {
    Text = "\"A maior pontuação em 'Mergulho Fantasmal' chegou a 1000\""
  },
  Task_120856_Desc = {
    Text = "Use o Domínio do Caos e o Corpo Desperto do Domínio da Carne e Sangue para concluir 1 vez \"Mergulho Fantasmal\""
  },
  Task_120857_Desc = {
    Text = "Apenas use um Corpo de Despertar do Caos para completar 5 vezes o \"Mergulho Fantasmal\" em dificuldade VI ou superior."
  },
  Task_120862_Desc = {
    Text = "Apenas use Corpo Desperto de Carne e Sangue para completar 5 vezes o Mergulho Fantasmal de dificuldade VI ou superior"
  },
  Task_120863_Desc = {
    Text = "Utilize Caos e Corpo Desperto nas Profundezas para completar 5 vezes o \"Mergulho Fantasmal\" de dificuldade VI ou superior"
  },
  Task_120864_Desc = {
    Text = "Usar Caos e Corpo de Despertar Hiperdimensional para completar 5 vezes o Mergulho Fantasmal de dificuldade VI ou superior"
  },
  Task_120865_Desc = {
    Text = "Use um despertador do Mar Profundo e do Ultra Domínio para concluir 1 vez \"Mergulho Fantasmal\""
  },
  Task_120867_Desc = {
    Text = "Usar Mar Profundo e Corpo Desperto de Carne e Sangue para completar 5 vezes o \"Mergulho Fantasmal\" de dificuldade VI ou superior"
  },
  Task_120868_Desc = {
    Text = "Sob o Pesadelo"
  },
  Task_120869_Desc = {
    Text = "Apenas use o Corpo de Despertar Hiperdimensional para completar 5 vezes o Mergulho Fantasmal de dificuldade VI ou superior"
  },
  Task_120870_Desc = {
    Text = "Usar Caos e Corpo Desperto de Carne e Sangue para completar 5 vezes o \"Mergulho Fantasmal\" de dificuldade VI ou superior"
  },
  Task_120871_Desc = {
    Text = "\"A Mergulho Fantasmal\" alcançou a pontuação máxima de 7000"
  },
  Task_120872_Desc = {
    Text = "Apenas use o Corpo Desperto do Domínio do Mar Profundo para concluir 1 vez \"Mergulho Fantasmal\""
  },
  Task_120873_Desc = {
    Text = "Apenas use o Corpo de Despertar nas Profundezas para completar 5 vezes o \"Mergulho Fantasmal\" de dificuldade VI ou superior."
  },
  Task_120876_Desc = {
    Text = "Navegação no Mar do Reino"
  },
  Task_120878_Desc = {
    Text = "\"Mergulho Fantasmal\" a pontuação máxima atingiu 6000"
  },
  Task_120879_Desc = {
    Text = "Utilize o Mar Profundo e o Corpo de Despertar Hiperdimensional para completar 5 vezes o Mergulho Fantasmal de dificuldade VI ou superior."
  },
  Task_120880_Desc = {
    Text = "Assistir 1 vez à reprise na \"Classificação\" de \"Mergulho Fantasmal\""
  },
  Task_120882_Desc = {
    Text = "Apenas use um Corpo Desperto do Ultra Domínio para concluir 1 vez \"Mergulho Fantasmal\""
  },
  Task_120883_Desc = {
    Text = "Use o Domínio do Caos e o Corpo Desperto do Domínio do Mar Profundo para concluir 1 vez \"Mergulho Fantasmal\""
  },
  Task_120884_Desc = {
    Text = "Utilize carne e sangue com corpo de despertar hiperdimensional para completar 5 vezes o mergulho fantasmal de dificuldade VI ou superior."
  },
  Task_120885_Desc = {
    Text = "Primeiro mergulho no mar dos sonhos"
  },
  Task_120889_Desc = {
    Text = "\"Pontuação máxima do 'Mergulho Fantasmal' alcança 5000\""
  },
  Task_120890_Desc = {
    Text = "Concluir 1 vez \"Mergulho Fantasmal\""
  },
  Task_120891_Desc = {
    Text = "Copie 1 vez a formação no \"Ranking\" de \"Mergulho Fantasmal\""
  },
  Task_120892_Desc = {
    Text = "\"A pontuação máxima de 'Mergulho Fantasmal' chegou a 2000\""
  },
  Task_120894_Desc = {
    Text = "\"O máximo de pontos em 'Mergulho Fantasmal' alcança 4000\""
  },
  Task_120895_Desc = {
    Text = "\"O máximo de pontos do 'Mergulho Fantasmal' atingiu 3000\""
  },
  Task_120966_Desc = {
    Text = "Complete 3 vitórias nesta temporada"
  },
  Task_120966_Name = {
    Text = "3 vitórias"
  },
  Task_120967_Desc = {
    Text = "Complete 6 vitórias nesta temporada"
  },
  Task_120967_Name = {
    Text = "6 vitórias"
  },
  Task_120968_Desc = {
    Text = "Complete 10 vitórias nesta temporada"
  },
  Task_120968_Name = {
    Text = "10 vitórias"
  },
  Task_120969_Desc = {
    Text = "Complete 1 vitória nesta temporada"
  },
  Task_120969_Name = {Text = "1 vitória"},
  Task_120994_Desc = {
    Text = "Elimine todas as cópias de \"Rebatalha Primal·Pré-lúdio Dissonante\""
  },
  Task_120994_Name = {
    Text = "Matar BOSS1"
  },
  Task_120995_Desc = {
    Text = "Elimine todas as cópias de \"Rebatalha Primal·Harmonia distorcida\""
  },
  Task_120995_Name = {
    Text = "Matar BOSS4"
  },
  Task_120996_Name = {
    Text = "Evento do Boss Mundial finalizado"
  },
  Task_120997_Desc = {
    Text = "Elimine todas as cópias de \"Rebatalha Primal·Sono Eterno\""
  },
  Task_120997_Name = {
    Text = "Derrote chefe 7"
  },
  Task_120998_Desc = {
    Text = "Elimine todas as cópias de \"Rebatalha Primal·Ritmo do Silêncio Mortal\""
  },
  Task_120998_Name = {
    Text = "Matar BOSS3"
  },
  Task_120999_Desc = {
    Text = "Elimine todas as cópias de \"Rebatalha Primal·Som Herege\""
  },
  Task_120999_Name = {
    Text = "Matar BOSS5"
  },
  Task_121000_Desc = {
    Text = "Elimine todas as cópias de \"Rebatalha Primal·Capítulo Final da Loucura\""
  },
  Task_121000_Name = {
    Text = "Derrote chefe 6"
  },
  Task_121001_Desc = {
    Text = "Elimine todas as cópias de \"Rebatalha Primal·Prelúdio Desordenado\""
  },
  Task_121001_Name = {
    Text = "Matar BOSS2"
  },
  Task_121033_Desc = {
    Text = "Despertar acumulado 30 vezes"
  },
  Task_121035_Desc = {
    Text = "Completar 20 tarefas de envio"
  },
  Task_121040_Desc = {
    Text = "Concluir 20 tarefas de envio"
  },
  Task_121041_Desc = {
    Text = "Completar 20 tarefas de envio"
  },
  Task_121042_Desc = {
    Text = "Consumir 1.500 pontos de Lingfétide"
  },
  Task_121044_Desc = {
    Text = "Concluir a Existência Transcendental 1 vez"
  },
  Task_121045_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_121046_Desc = {
    Text = "Concluir 1 vez a fase de teste de Mouchette"
  },
  Task_121047_Desc = {
    Text = "Despertar acumulado 30 vezes"
  },
  Task_121050_Desc = {
    Text = "Consumir 1.500 pontos de Lingfétide"
  },
  Task_121051_Desc = {
    Text = "Conclua 2 semanas de provas semanais"
  },
  Task_121053_Desc = {
    Text = "Conclua 2 semanas de provas semanais"
  },
  Task_121054_Desc = {
    Text = "Concluir 20 tarefas de envio"
  },
  Task_121058_Desc = {
    Text = "Concluir a Existência Transcendental 1 vez"
  },
  Task_121061_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_121062_Desc = {
    Text = "Concluir 1 vez a fase de teste de Mouchette"
  },
  Task_121206_Desc = {
    Text = "Extrair um total de 76000 líquido de origem"
  },
  Task_121207_Desc = {
    Text = "Extrair um total de 84000 líquido de origem"
  },
  Task_121208_Desc = {
    Text = "Extrair um total de 92000 líquido de origem"
  },
  Task_121233_Desc = {
    Text = "Obter uma classificação de três estrelas em \"Grieta piadosa IV\""
  },
  Task_121234_Desc = {
    Text = "Obter classificação de três estrelas em \"O segredo da estátua de cera II\""
  },
  Task_121235_Desc = {
    Text = "Obtenha três estrelas em \"Resíduo orgânico III\""
  },
  Task_121236_Desc = {
    Text = "Obter classificação de três estrelas em \"Lágrimas de Boneca V\""
  },
  Task_121237_Desc = {
    Text = "Obter uma classificação de três estrelas em \"Segredo da estátua de cera III\""
  },
  Task_121238_Desc = {
    Text = "Obtenha a classificação de três estrelas em \"Busca de Cupom de Ouro I\""
  },
  Task_121239_Desc = {
    Text = "Obter uma classificação de três estrelas em \"Sombra do Além IV\""
  },
  Task_121240_Desc = {
    Text = "Obtenha uma classificação de três estrelas em \"Aglomerado do Caos IV\""
  },
  Task_121241_Desc = {
    Text = "Obter uma classificação de três estrelas em \"Canto do Feto Sagrado II\""
  },
  Task_121242_Desc = {
    Text = "Obter uma classificação de três estrelas em \"Barco do Mar Sombrio III\""
  },
  Task_121243_Desc = {
    Text = "Obter uma classificação de três estrelas em \"Cadeia de Escuridão III\""
  },
  Task_121244_Desc = {
    Text = "Obter uma classificação de três estrelas em \"Resíduo das Profundezas V\""
  },
  Task_121245_Desc = {
    Text = "Obtenha uma classificação de três estrelas em \"Imagem residual dimensional I\""
  },
  Task_121246_Desc = {
    Text = "Obter uma pontuação de três estrelas em \"Montanhas do Caos II\""
  },
  Task_121247_Desc = {
    Text = "Obter classificação de três estrelas em \"Cidade da Névoa Estranha II\""
  },
  Task_121248_Desc = {
    Text = "Obtenha uma classificação de três estrelas em \"Ruínas de Ponape II\""
  },
  Task_121249_Desc = {
    Text = "Obtenha uma classificação de três estrelas em \"Resíduo orgânico II\""
  },
  Task_121250_Desc = {
    Text = "Obter três estrelas em \"Montanhas do Caos I\""
  },
  Task_121251_Desc = {
    Text = "Obtenha uma classificação de três estrelas em \"Imagem residual dimensional II\""
  },
  Task_121252_Desc = {
    Text = "Obtenha a classificação de três estrelas na \"Imagem Turva IV\""
  },
  Task_121253_Desc = {
    Text = "Obtenha uma classificação de três estrelas no \"Museu de Cera Maníaco II\""
  },
  Task_121254_Desc = {
    Text = "Obter três estrelas em \"Grieta piadosa I\""
  },
  Task_121255_Desc = {
    Text = "Obtenha a classificação de três estrelas em \"Cluster caótico I\""
  },
  Task_121256_Desc = {
    Text = "Obtenha a classificação de três estrelas em \"O segredo das figuras de cera IV\""
  },
  Task_121257_Desc = {
    Text = "Conquiste uma classificação de três estrelas em \"Covil dos Vermes I\""
  },
  Task_121258_Desc = {
    Text = "Obter uma pontuação de três estrelas em \"Muralha de areia I\""
  },
  Task_121259_Desc = {
    Text = "Obter classificação de três estrelas em \"Lágrimas de Boneca II\""
  },
  Task_121260_Desc = {
    Text = "Obter uma classificação de três estrelas em \"Grieta piadosa III\""
  },
  Task_121261_Desc = {
    Text = "Obter classificação de três estrelas em \"Sombra do Além III\""
  },
  Task_121262_Desc = {
    Text = "Obter classificação de três estrelas em \"Relíquias do Mar de Areia III\""
  },
  Task_121263_Desc = {
    Text = "Obtenha uma classificação de três estrelas em \"Aglomerado do Caos II\""
  },
  Task_121264_Desc = {
    Text = "Obtenha uma classificação de três estrelas em \"Cidade Anômala I\""
  },
  Task_121265_Desc = {
    Text = "Obter uma classificação de três estrelas em \"Resíduo das Profundezas I\""
  },
  Task_121266_Desc = {
    Text = "Obter uma classificação de três estrelas em \"Relíquias do Mar de Areia I\""
  },
  Task_121267_Desc = {
    Text = "Obtenha três estrelas no \"Museu de Cera Enlouquecido III\""
  },
  Task_121268_Desc = {
    Text = "Obter classificação de três estrelas em \"Resíduo das Profundezas IV\""
  },
  Task_121269_Desc = {
    Text = "Obtenha uma classificação de três estrelas em \"Garganta de Schwarz IV\""
  },
  Task_121270_Desc = {
    Text = "Obtenha uma classificação de três estrelas em \"Imagem residual dimensional III\""
  },
  Task_121271_Desc = {
    Text = "Obtenha classificação de três estrelas em \"Busca de Cupom de Ouro IV\""
  },
  Task_121272_Desc = {
    Text = "Obtenha uma classificação de três estrelas em \"Resíduo das Profundezas III\""
  },
  Task_121273_Desc = {
    Text = "Obtenha uma classificação de três estrelas em \"Preparação e tempera I\""
  },
  Task_121274_Desc = {
    Text = "Obter avaliação de três estrelas em \"O segredo das figuras de cera V\""
  },
  Task_121275_Desc = {
    Text = "Obter classificação de três estrelas em \"Relíquias do Mar de Areia II\""
  },
  Task_121276_Desc = {
    Text = "Obtenha uma classificação de três estrelas no \"Museu de Cera Maníaco I\""
  },
  Task_121277_Desc = {
    Text = "Obter uma classificação de três estrelas em \"Montanhas do Caos III\""
  },
  Task_121278_Desc = {
    Text = "Obtenha uma classificação de três estrelas em \"Preparação e tempera IV\""
  },
  Task_121279_Desc = {
    Text = "Obter classificação de três estrelas em \"Lágrimas de Boneca III\""
  },
  Task_121280_Desc = {
    Text = "Obter uma classificação de três estrelas em \"Resíduo orgânico V\""
  },
  Task_121281_Desc = {
    Text = "Obter classificação de três estrelas em \"Barco do Mar Sombrio I\""
  },
  Task_121282_Desc = {
    Text = "Obter uma classificação de três estrelas em \"Maré do Poço Negro II\""
  },
  Task_121283_Desc = {
    Text = "Obtenha uma classificação de três estrelas em \"Imagem turva III\""
  },
  Task_121284_Desc = {
    Text = "Obter uma classificação de três estrelas em \"Grieta piadosa II\""
  },
  Task_121285_Desc = {
    Text = "Obter classificação de três estrelas em \"Mar exterior da tempestade I\""
  },
  Task_121286_Desc = {
    Text = "Obter três estrelas em \"O segredo das figuras de cera I\""
  },
  Task_121287_Desc = {
    Text = "Obtenha uma classificação de três estrelas em \"Ruínas de Ponape III\""
  },
  Task_121288_Desc = {
    Text = "Obtenha uma classificação de três estrelas em \"Canto do Feto Sagrado III\""
  },
  Task_121289_Desc = {
    Text = "Obtenha uma classificação de três estrelas em \"Resíduo orgânico IV\""
  },
  Task_121290_Desc = {
    Text = "Obtenha uma classificação de três estrelas em \"Resíduo orgânico I\""
  },
  Task_121291_Desc = {
    Text = "Obter uma classificação de três estrelas em \"Sombra além dos limites II\""
  },
  Task_121292_Desc = {
    Text = "Obter uma classificação de três estrelas em \"Canto do Feto Sagrado I\""
  },
  Task_121293_Desc = {
    Text = "Obtenha uma classificação de três estrelas em \"Garganta de Schwarz III\""
  },
  Task_121294_Desc = {
    Text = "Obtenha uma classificação de três estrelas em \"Sombra do Além I\""
  },
  Task_121295_Desc = {
    Text = "Obtenha a classificação de três estrelas em \"Busca de Cupom de Ouro II\""
  },
  Task_121296_Desc = {
    Text = "Obtenha uma classificação de três estrelas em \"Refinar poções V\""
  },
  Task_121297_Desc = {
    Text = "Obter classificação de três estrelas em \"Cidade Anômala II\""
  },
  Task_121298_Desc = {
    Text = "Obtenha uma classificação de três estrelas em \"Preparação e tempera II\""
  },
  Task_121299_Desc = {
    Text = "Obtenha uma classificação de três estrelas em \"Garganta de Schwarz II\""
  },
  Task_121300_Desc = {
    Text = "Obtenha uma classificação de três estrelas em \"Busca de Cupom de Ouro V\""
  },
  Task_121301_Desc = {
    Text = "Conseguir a classificação de três estrelas em \"Cidade da Névoa Estranha III\""
  },
  Task_121302_Desc = {
    Text = "Obtenha uma classificação de três estrelas em \"Preparação e tempera III\""
  },
  Task_121303_Desc = {
    Text = "Obtenha classificação de três estrelas em \"Ruínas de Ponape IV\""
  },
  Task_121304_Desc = {
    Text = "Obtenha uma classificação de três estrelas em \"Aglomerado do Caos III\""
  },
  Task_121305_Desc = {
    Text = "Obter uma classificação de três estrelas em \"Cidade da Névoa Estranha I\""
  },
  Task_121306_Desc = {
    Text = "Obtenha uma classificação de três estrelas em \"Covil dos Vermes III\""
  },
  Task_121307_Desc = {
    Text = "Obter uma classificação de três estrelas em \"Resíduo das Profundezas II\""
  },
  Task_121308_Desc = {
    Text = "Obtenha uma classificação de três estrelas em \"Covil dos Vermes IV\""
  },
  Task_121309_Desc = {
    Text = "Obtenha uma classificação de três estrelas em \"Ruínas de Ponape I\""
  },
  Task_121310_Desc = {
    Text = "Obtenha uma classificação de três estrelas em \"Imagem turva II\""
  },
  Task_121311_Desc = {
    Text = "Obter uma classificação de três estrelas em \"Imagem residual dimensional V\""
  },
  Task_121312_Desc = {
    Text = "Obtenha a classificação por estrelas na \"Covil dos Vermes II\""
  },
  Task_121313_Desc = {
    Text = "Obter uma classificação de três estrelas em \"Cadeia de Escuridão II\""
  },
  Task_121314_Desc = {
    Text = "Obter uma classificação de três estrelas em \"Imagem residual dimensional IV\""
  },
  Task_121315_Desc = {
    Text = "Obtenha uma classificação de três estrelas em \"Imagem turva V\""
  },
  Task_121316_Desc = {
    Text = "Obter três estrelas em \"Cadeia de Escuridão IV\""
  },
  Task_121317_Desc = {
    Text = "Obter três estrelas em \"Cadeia de Escuridão I\""
  },
  Task_121318_Desc = {
    Text = "Obter classificação de três estrelas em \"Cidade Anômala III\""
  },
  Task_121319_Desc = {
    Text = "Obter classificação de três estrelas em \"Lágrimas de Boneca I\""
  },
  Task_121320_Desc = {
    Text = "Obter uma classificação de três estrelas em \"Barco do Mar Sombrio II\""
  },
  Task_121321_Desc = {
    Text = "Obtenha uma classificação de três estrelas em \"Busca de Cupon de Ouro III\""
  },
  Task_121322_Desc = {
    Text = "Obter três estrelas em \"Cadeia de Escuridão V\""
  },
  Task_121323_Desc = {
    Text = "Obter classificação de três estrelas em \"Lágrimas de Boneca IV\""
  },
  Task_121324_Desc = {
    Text = "Obter uma classificação de três estrelas em \"Maré do Poço Negro I\""
  },
  Task_121325_Desc = {
    Text = "Obtenha uma classificação de três estrelas em \"Imagem Turva I\""
  },
  Task_121326_Desc = {
    Text = "Obtenha uma classificação de três estrelas em \"Garganta de Schwarz I\""
  },
  Task_121327_Desc = {
    Text = "Obter classificação de três estrelas em \"Fenda Primordial I\""
  },
  Task_121331_Desc = {
    Text = "Conclua todas as missões de \"Primeiro Mergulho no Mar dos Sonhos\""
  },
  Task_121332_Desc = {
    Text = "Use o Corpo Desperto do Domínio Mar Profundo e Corpo Desperto do Domínio da Carne para concluir 1 vez \"Mergulho Fantasmal\""
  },
  Task_121333_Desc = {
    Text = "Use o Corpo Desperto do Carne e Sangue e do Domínio Ultra para concluir 1 vez \"Mergulho Fantasmal\""
  },
  Task_121834_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_121834_Name = {
    Text = "Aprovação perfeita"
  },
  Task_121835_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_121835_Name = {
    Text = "Aprovação perfeita"
  },
  Task_121836_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_121836_Name = {
    Text = "Aprovação perfeita"
  },
  Task_121837_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_121837_Name = {
    Text = "Aprovação perfeita"
  },
  Task_121838_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_121838_Name = {
    Text = "Aprovação perfeita"
  },
  Task_121839_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_121839_Name = {
    Text = "Aprovação perfeita"
  },
  Task_121840_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_121840_Name = {
    Text = "Aprovação perfeita"
  },
  Task_121841_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_121841_Name = {
    Text = "Aprovação perfeita"
  },
  Task_121842_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_121842_Name = {
    Text = "Aprovação perfeita"
  },
  Task_121843_Desc = {
    Text = "Aguente todas as maldições e derrote a \"Cortina do Paraíso\" em 15 turnos"
  },
  Task_121843_Name = {
    Text = "Colapso do Paraíso·Esconder"
  },
  Task_121844_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_121844_Name = {
    Text = "Aprovação perfeita"
  },
  Task_121897_Desc = {
    Text = "A cada 1 turno restante, ganha 20 pontos adicionais. (Turnos restantes atuais: {s1})"
  },
  Task_121897_Name = {
    Text = "ampulheta de tempo<size=20><color=#747474>Turno inicial de 50, ganha 20 pontos adicionais por cada turno restante.</color></size>"
  },
  Task_122110_Desc = {
    Text = "Primeira jogada diária, ganhe 500 pontos."
  },
  Task_122110_Name = {
    Text = "Pioneiro do Sonho<size=20><color=#747474>ganhe 500 pontos na primeira vez que jogar diariamente</color></size>"
  },
  Task_122197_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer uma vez em \"Eu perdido\""
  },
  Task_122198_Desc = {
    Text = "Concluir no nível de loucura \"Controlar os membros\""
  },
  Task_122199_Desc = {
    Text = "Concluir no nível de loucura \"Quebrar o coração\""
  },
  Task_122200_Desc = {
    Text = "Concluir qualquer dificuldade de \"Corte de apêndice\""
  },
  Task_122201_Desc = {
    Text = "Concluir qualquer dificuldade de \"Controle da fala\""
  },
  Task_122202_Desc = {
    Text = "Concluir qualquer dificuldade de \"Pensamento Instintivo\""
  },
  Task_122203_Desc = {
    Text = "Concluir no nível de loucura \"Liberação do eu verdadeiro\""
  },
  Task_122204_Desc = {
    Text = "Concluir \"Cobrir os olhos\" no nível de dificuldade Loucura"
  },
  Task_122205_Desc = {
    Text = "Concluir qualquer dificuldade de \"Quebrar o coração\""
  },
  Task_122206_Desc = {
    Text = "Concluir qualquer dificuldade de \"Controle da fala\""
  },
  Task_122207_Desc = {
    Text = "Concluir \"Corte de apêndice\" no nível de dificuldade Loucura"
  },
  Task_122208_Desc = {
    Text = "Concluir qualquer dificuldade de \"Pensamento Instintivo\""
  },
  Task_122209_Desc = {
    Text = "Use um despertador do Domínio Ultra para vencer uma vez em \"Eu perdido\""
  },
  Task_122210_Desc = {
    Text = "Concluir qualquer dificuldade de \"Controlar os membros\""
  },
  Task_122211_Desc = {
    Text = "Concluir qualquer dificuldade de \"Liberação do eu verdadeiro\""
  },
  Task_122212_Desc = {
    Text = "Concluir a Conexão Multidimensional \"O Batismo de Prata e Sangue\""
  },
  Task_122213_Desc = {
    Text = "Concluir todas as conquistas de \"Eu perdido · Concluir\""
  },
  Task_122214_Desc = {
    Text = "Concluir qualquer dificuldade de \"Cobrir os olhos\""
  },
  Task_122215_Desc = {
    Text = "Eu perdido · Domínio"
  },
  Task_122216_Desc = {
    Text = "Concluir no nível de loucura \"Pensamento Instintivo\""
  },
  Task_122217_Desc = {
    Text = "Concluir qualquer dificuldade de \"Controlar os membros\""
  },
  Task_122218_Desc = {
    Text = "Concluir qualquer dificuldade de \"Liberação do eu verdadeiro\""
  },
  Task_122219_Desc = {
    Text = "Eu perdido · Concluir"
  },
  Task_122220_Desc = {
    Text = "Use o despertador do Domínio da Carne e Sangue para vencer duas vezes em \"Eu perdido\""
  },
  Task_122221_Desc = {
    Text = "Eu perdido · Loucura"
  },
  Task_122222_Desc = {
    Text = "Concluir qualquer dificuldade de \"Cobrir os olhos\""
  },
  Task_122223_Desc = {
    Text = "Concluir no nível de loucura \"Controle da fala\""
  },
  Task_122224_Desc = {
    Text = "Concluir qualquer dificuldade de \"Corte de apêndice\""
  },
  Task_122225_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer uma vez em \"Eu perdido\""
  },
  Task_122226_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer duas vezes em \"Eu perdido\""
  },
  Task_122227_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer uma vez em \"Eu perdido\""
  },
  Task_122228_Desc = {
    Text = "Concluir qualquer dificuldade de \"Quebrar o coração\""
  },
  Task_122229_Desc = {
    Text = "Use um despertador do Domínio Ultra para vencer duas vezes em \"Eu perdido\""
  },
  Task_122230_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer duas vezes em \"Eu perdido\""
  },
  Task_122411_Desc = {
    Text = "Obtenha 250/500 pts quando 1/2 Corpos Despertos com Reforço semanal forem mobilizados. (Atualmente: {s1})"
  },
  Task_122411_Name = {
    Text = "Designação <size=20><color=#747474>obtenha 250/500 pts quando 1/2 Corpos Despertos com Reforço semanal forem mobilizados.</color></size>"
  },
  Task_122584_Name = {
    Text = "Matar todos os BOSS"
  },
  Task_122704_Desc = {
    Text = "A taxa de sincronização de Mouchette atingiu o nível 10"
  },
  Task_122808_Desc = {
    Text = "Obtenha Mouchette ao ativar 6"
  },
  Task_122808_Name = {
    Text = "Obtenha Mouchette ao ativar 6"
  },
  Task_122808_UnlockCondDesc = {
    Text = "Atividade @despertador Mouchette pacote de iluminação 2 Atividade"
  },
  Task_122809_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_122812_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_122816_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_122819_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_122824_Desc = {
    Text = "Obter Mouchette, Despertar Espiritual 2"
  },
  Task_122824_Name = {
    Text = "Ao obter Mouchette, iluminar 2"
  },
  Task_122824_UnlockCondDesc = {
    Text = "Atividade @despertador Mouchette pacote de iluminação 2 Atividade"
  },
  Task_122828_Desc = {
    Text = "Concluir a \"Operação de Investigação - Capítulo Esquecido - Terceiro Capítulo\" em modo de Dificuldade"
  },
  Task_122829_Desc = {
    Text = "Completar a \"Operação de Investigação - Capítulo Esquecido - Capítulo 1\" Dificuldade"
  },
  Task_122830_Desc = {
    Text = "Complete a dificuldade difícil do \"Operação de Investigação - Capítulo Esquecido - Sexto Capítulo\""
  },
  Task_122831_Desc = {
    Text = "Concluir a dificuldade do \"Operação de Investigação - Capítulo Esquecido - Capítulo 7\""
  },
  Task_122832_Desc = {
    Text = "Completar a \"Operação de Investigação - Capítulo Esquecido - Quarta Parte\" em modo Difícil"
  },
  Task_122833_Desc = {
    Text = "Concluir a \"Operação de Investigação - Capítulo Esquecido - Capítulo 2\" no modo de Dificuldade"
  },
  Task_122834_Desc = {
    Text = "Concluir \"Operação de Investigação - Capítulo Esquecido - Quinta Parte\" em modo difícil"
  },
  Task_123135_Desc = {
    Text = "Use o Corpo Desperto do Domínio do Caos para vencer em \"Loja da Bruxa\" duas vezes"
  },
  Task_123136_Desc = {
    Text = "Use o Corpo Desperto do Domínio do Mar Profundo para vencer em \"Loja da Bruxa\" duas vezes"
  },
  Task_123137_Desc = {
    Text = "Use um Corpo Desperto do Domínio da Carne e Sangue para vencer uma vez na \"Loja da Bruxa\""
  },
  Task_123138_Desc = {
    Text = "Use o Corpo Desperto do Ultra Domínio para vencer na \"Loja da Bruxa\" uma vez"
  },
  Task_123139_Desc = {
    Text = "Use o Corpo Desperto do Domínio do Caos para vencer em \"Loja da Bruxa\" uma vez"
  },
  Task_123140_Desc = {
    Text = "Use o Corpo Desperto do Domínio da Carne e Sangue para vencer em \"Loja da Bruxa\" duas vezes"
  },
  Task_123141_Desc = {
    Text = "Loja da Bruxa · Domínio"
  },
  Task_123142_Desc = {
    Text = "Use um Corpo Desperto do Domínio do Mar Profundo para vencer em \"Loja da Bruxa\" uma vez"
  },
  Task_123143_Desc = {
    Text = "Use o Corpo Desperto do Ultra Domínio para vencer em \"Loja da Bruxa\" duas vezes"
  },
  Task_123288_Desc = {
    Text = "Usar o Corpo Desperto do Ultra Domínio para vencer 2 vezes em \"Olhar do Mar Profundo\""
  },
  Task_123289_Desc = {
    Text = "Usar o Corpo Desperto do Domínio do Mar Profundo para vencer 2 vezes em \"Olhar do Mar Profundo\""
  },
  Task_123290_Desc = {
    Text = "Usar o Corpo Desperto do Domínio da Carne e Sangue para vencer 2 vezes em \"Olhar do Mar Profundo\""
  },
  Task_123291_Desc = {
    Text = "Use o Corpo Desperto do Domínio do Caos para vencer 2 vezes em \"Olhar do Mar Profundo\""
  },
  Task_123324_Desc = {
    Text = "Completar 20 tarefas de envio"
  },
  Task_123325_Desc = {
    Text = "Completar 20 tarefas de envio"
  },
  Task_123326_Desc = {
    Text = "Concluir 20 tarefas de envio"
  },
  Task_123327_Desc = {
    Text = "Concluir a Existência Transcendental 1 vez"
  },
  Task_123328_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_123329_Desc = {
    Text = "Concluir 20 tarefas de envio"
  },
  Task_123330_Desc = {
    Text = "Concluir 1 vez a fase do Téïs Demo"
  },
  Task_123331_Desc = {
    Text = "Consumir 1.500 pontos de Lingfétide"
  },
  Task_123332_Desc = {
    Text = "Despertar acumulado 30 vezes"
  },
  Task_123333_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_123334_Desc = {
    Text = "Concluir 1 vez a fase de Téïs Demo"
  },
  Task_123335_Desc = {
    Text = "Conclua 2 semanas de provas semanais"
  },
  Task_123336_Desc = {
    Text = "Conclua 2 semanas de provas semanais"
  },
  Task_123337_Desc = {
    Text = "Consumir 1.500 pontos de Lingfétide"
  },
  Task_123338_Desc = {
    Text = "Concluir a Existência Transcendental 1 vez"
  },
  Task_123339_Desc = {
    Text = "Despertar acumulado 30 vezes"
  },
  Task_123488_Desc = {
    Text = "Complete 3 vitórias nesta temporada"
  },
  Task_123488_Name = {
    Text = "3 vitórias"
  },
  Task_123489_Desc = {
    Text = "Complete 6 vitórias nesta temporada"
  },
  Task_123489_Name = {
    Text = "6 vitórias"
  },
  Task_123490_Desc = {
    Text = "Complete 10 vitórias nesta temporada"
  },
  Task_123490_Name = {
    Text = "10 vitórias"
  },
  Task_123491_Desc = {
    Text = "Complete 1 vitória nesta temporada"
  },
  Task_123491_Name = {Text = "1 vitória"},
  Task_123726_Name = {
    Text = "Reconcluir o 6º nível secundário normal de Mouchette"
  },
  Task_123878_Desc = {
    Text = "Vença 2 vezes em \"Ambição da Besta\" usando um Corpo Desperto do Domínio do Caos"
  },
  Task_123883_Desc = {
    Text = "Vença 2 vezes em \"Ambição da Besta\" usando um Corpo Desperto do Ultra Domínio"
  },
  Task_123885_Desc = {
    Text = "Vença 2 vezes em \"Ambição da Besta\" usando um Corpo Desperto do Domínio do Mar Profundo"
  },
  Task_123887_Desc = {
    Text = "Vença 2 vezes em \"Ambição da Besta\" usando um Corpo Desperto do Domínio da Carne e Sangue"
  },
  Task_124214_Desc = {
    Text = "Complete 3 vitórias nesta temporada"
  },
  Task_124214_Name = {
    Text = "3 vitórias"
  },
  Task_124215_Desc = {
    Text = "Complete 10 vitórias nesta temporada"
  },
  Task_124215_Name = {
    Text = "10 vitórias"
  },
  Task_124216_Desc = {
    Text = "Complete 1 vitória nesta temporada"
  },
  Task_124216_Name = {Text = "1 vitória"},
  Task_124217_Desc = {
    Text = "Complete 6 vitórias nesta temporada"
  },
  Task_124217_Name = {
    Text = "6 vitórias"
  },
  Task_124797_Desc = {
    Text = "Finalizar a conexão multidimensional \"Turno inverso\""
  },
  Task_124797_Name = {
    Text = "Reversão Universal"
  },
  Task_124798_Desc = {
    Text = "Completar a Conexão Multidimensional \"O Batismo de Prata e Sangue\" na dificuldade Difícil"
  },
  Task_124798_Name = {
    Text = "O futuro virá·Dificuldade"
  },
  Task_124799_Desc = {
    Text = "Completar a Conexão Multidimensional \"O Batismo de Prata e Sangue\""
  },
  Task_124799_Name = {
    Text = "O futuro virá"
  },
  Task_124835_Desc = {
    Text = "Concluir \"Operação de investigação - Capítulo Esquecido - Capítulo 1\""
  },
  Task_125386_Desc = {
    Text = "Concluir qualquer dificuldade de \"Desmembramento\""
  },
  Task_125387_Desc = {
    Text = "Concluir \"Sombra na Janela\" em qualquer dificuldade"
  },
  Task_125388_Desc = {
    Text = "Concluir qualquer dificuldade de \"Sucção\""
  },
  Task_125389_Desc = {
    Text = "Concluir no nível de loucura \"Rastro de Aroma\""
  },
  Task_125390_Desc = {
    Text = "Concluir qualquer dificuldade de \"Forma volumosa\""
  },
  Task_125391_Desc = {
    Text = "Use o Corpo Desperto do Domínio da Carne e Sangue para vencer em \"Senhora Misteriosa Sem Forma\" uma vez"
  },
  Task_125392_Desc = {
    Text = "Concluir a Navegação na consciência \"Conversa à sombra do leque\""
  },
  Task_125392_Name = {
    Text = "Céu em pânico, terra em pânico"
  },
  Task_125393_Desc = {
    Text = "Concluir qualquer dificuldade de \"Rastro de Aroma\""
  },
  Task_125394_Desc = {
    Text = "Concluir no nível de loucura de\"morte injusta\""
  },
  Task_125395_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_125396_Desc = {
    Text = "Use o Corpo Desperto do Domínio do Caos para vencer em \"Senhora Misteriosa Sem Forma\" duas vezes"
  },
  Task_125397_Desc = {
    Text = "Concluir no nível de loucura \"Amor e ódio coexistem\""
  },
  Task_125398_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_125399_Desc = {
    Text = "Concluir qualquer dificuldade de \"morte injusta\""
  },
  Task_125400_Desc = {
    Text = "Use o Corpo Desperto do Domínio do Caos para vencer em \"Senhora Misteriosa Sem Forma\" uma vez"
  },
  Task_125401_Desc = {
    Text = "Senhora Misteriosa Sem Forma · Concluir"
  },
  Task_125402_Desc = {
    Text = "Concluir qualquer dificuldade de \"Sucção\""
  },
  Task_125403_Desc = {
    Text = "Concluir \"Sombra na Janela\" em qualquer dificuldade"
  },
  Task_125404_Desc = {
    Text = "Concluir no nível de loucura \"Éden\""
  },
  Task_125406_Desc = {
    Text = "Use o Corpo Desperto do Domínio do Mar Profundo para vencer em \"Senhora Misteriosa Sem Forma\" uma vez"
  },
  Task_125407_Desc = {
    Text = "Concluir qualquer dificuldade de \"Éden\""
  },
  Task_125409_Desc = {
    Text = "Concluir qualquer dificuldade de \"Éden\""
  },
  Task_125410_Desc = {
    Text = "Use o Corpo Desperto do Domínio da Carne e Sangue para vencer em \"Senhora Misteriosa Sem Forma\" duas vezes"
  },
  Task_125411_Desc = {
    Text = "Use o Corpo Desperto do Domínio do Mar Profundo para vencer em \"Senhora Misteriosa Sem Forma\" duas vezes"
  },
  Task_125412_Desc = {
    Text = "Concluir qualquer dificuldade de \"Chupar\""
  },
  Task_125413_Desc = {
    Text = "Concluir \"Navegação na consciência: Conversa à sombra do leque\""
  },
  Task_125414_Desc = {
    Text = "Concluir qualquer dificuldade de \"Tecer\""
  },
  Task_125415_Desc = {
    Text = "A taxa de sincronização de Xu atingiu o nível 10"
  },
  Task_125416_Desc = {
    Text = "Use o Corpo Desperto do Ultra Domínio para vencer em \"Senhora Misteriosa Sem Forma\" duas vezes"
  },
  Task_125417_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_125418_Desc = {
    Text = "Obtenha Xu ao ativar 2"
  },
  Task_125418_Name = {
    Text = "Obtenha Xu ao ativar 2"
  },
  Task_125418_UnlockCondDesc = {
    Text = "Atividade @despertador Xu pacote de iluminação 2 Atividade"
  },
  Task_125419_Desc = {
    Text = "Concluir qualquer dificuldade de \"Amor e ódio coexistem\""
  },
  Task_125420_Desc = {
    Text = "Senhora Misteriosa Sem Forma · Domínio"
  },
  Task_125421_Desc = {
    Text = "Concluir no nível de loucura \"Sombra na Janela\""
  },
  Task_125422_Desc = {
    Text = "Concluir qualquer dificuldade de \"Amor e ódio coexistem\""
  },
  Task_125423_Desc = {
    Text = "Use o Corpo Desperto do Ultra Domínio para vencer em \"Senhora Misteriosa Sem Forma\" uma vez"
  },
  Task_125424_Desc = {
    Text = "Concluir qualquer dificuldade de \"Rastro de Aroma\""
  },
  Task_125425_Desc = {
    Text = "Concluir no nível de loucura de\"Forma volumosa\""
  },
  Task_125426_Desc = {
    Text = "Obtenha Xu ao ativar 6"
  },
  Task_125426_Name = {
    Text = "Obtenha Xu ao ativar 6"
  },
  Task_125426_UnlockCondDesc = {
    Text = "Atividade @despertador Xu pacote de iluminação 2 Atividade"
  },
  Task_125427_Desc = {
    Text = "Concluir qualquer dificuldade de \"Tecer\""
  },
  Task_125428_Desc = {
    Text = "Completar todas as conquistas de \"Senhora Misteriosa Sem Forma · Concluir\""
  },
  Task_125429_Desc = {
    Text = "Concluir qualquer dificuldade de \"Desmembramento\""
  },
  Task_125430_Desc = {
    Text = "Concluir \"Tecer\" no nível de dificuldade Loucura"
  },
  Task_125431_Desc = {
    Text = "Concluir qualquer dificuldade de \"Forma volumosa\""
  },
  Task_125432_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_125433_Desc = {
    Text = "Concluir qualquer dificuldade de \"morte injusta\""
  },
  Task_125434_Desc = {
    Text = "Senhora Misteriosa Sem Forma · Loucura"
  },
  Task_125435_Desc = {
    Text = "Concluir no nível de loucura de \"Desmembramento\""
  },
  Task_125500_Desc = {
    Text = "Complete 6 vitórias nesta temporada"
  },
  Task_125500_Name = {
    Text = "6 vitórias"
  },
  Task_125501_Desc = {
    Text = "Complete 10 vitórias nesta temporada"
  },
  Task_125501_Name = {
    Text = "10 vitórias"
  },
  Task_125502_Desc = {
    Text = "Complete 1 vitória nesta temporada"
  },
  Task_125502_Name = {Text = "1 vitória"},
  Task_125503_Desc = {
    Text = "Complete 3 vitórias nesta temporada"
  },
  Task_125503_Name = {
    Text = "3 vitórias"
  },
  Task_125686_Desc = {
    Text = "Fugir da perseguição"
  },
  Task_125686_Name = {Text = "Alvo"},
  Task_125687_Desc = {
    Text = "Sobreviver a uma emboscada"
  },
  Task_125687_Name = {Text = "Alvo"},
  Task_125688_Desc = {
    Text = "Recuperar o corpo da Liz"
  },
  Task_125688_Name = {Text = "Alvo"},
  Task_125689_Desc = {
    Text = "Fugir da armadilha de Arachne"
  },
  Task_125689_Name = {Text = "Alvo"},
  Task_125690_Desc = {
    Text = "Remover o selo dos três plásmidos"
  },
  Task_125690_Name = {Text = "Alvo"},
  Task_125691_Desc = {
    Text = "Enfrentar os inimigos na taverna"
  },
  Task_125691_Name = {Text = "Alvo"},
  Task_125692_Desc = {
    Text = "Elimine o mutante"
  },
  Task_125692_Name = {Text = "Alvo"},
  Task_125693_Desc = {
    Text = "Salve \"bondade\""
  },
  Task_125693_Name = {Text = "Alvo"},
  Task_125694_Desc = {
    Text = "Proteja Sorel"
  },
  Task_125694_Name = {Text = "Alvo"},
  Task_125695_Desc = {
    Text = "Vingança por \"Memórias\""
  },
  Task_125695_Name = {Text = "Alvo"},
  Task_125845_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_125845_Name = {
    Text = "Aprovação perfeita"
  },
  Task_125846_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_125846_Name = {
    Text = "Aprovação perfeita"
  },
  Task_125847_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_125847_Name = {
    Text = "Aprovação perfeita"
  },
  Task_125848_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_125848_Name = {
    Text = "Aprovação perfeita"
  },
  Task_125849_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_125849_Name = {
    Text = "Aprovação perfeita"
  },
  Task_125850_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_125850_Name = {
    Text = "Aprovação perfeita"
  },
  Task_125851_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_125851_Name = {
    Text = "Aprovação perfeita"
  },
  Task_125852_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_125852_Name = {
    Text = "Aprovação perfeita"
  },
  Task_125853_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_125853_Name = {
    Text = "Aprovação perfeita"
  },
  Task_125854_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_125854_Name = {
    Text = "Aprovação perfeita"
  },
  Task_126276_Desc = {
    Text = "Concluir \"Por favor, não dê spoilers\" na dificuldade de loucura"
  },
  Task_126277_Desc = {
    Text = "Palco da Marionete·Loucura"
  },
  Task_126279_Desc = {
    Text = "Com Corpos de despertar nas profundezas, vença uma vez no \"Palco da Marionete\""
  },
  Task_126280_Desc = {
    Text = "Palco da Marionete·Concluir"
  },
  Task_126281_Desc = {
    Text = "Concluir \"Queimar\" em qualquer dificuldade"
  },
  Task_126282_Desc = {
    Text = "Concluir \"Por favor, não dê spoilers\" em qualquer dificuldade"
  },
  Task_126285_Desc = {
    Text = "Concluir \"Entrada\" em qualquer dificuldade"
  },
  Task_126286_Desc = {
    Text = "Concluir \"Reverter, reverter\" em qualquer dificuldade"
  },
  Task_126288_Desc = {
    Text = "Concluir \"Arma na parede\" em qualquer dificuldade"
  },
  Task_126290_Desc = {
    Text = "Concluir \"Queimar\" na dificuldade de loucura"
  },
  Task_126292_Desc = {
    Text = "Concluir \"Arma na parede\" na dificuldade de loucura"
  },
  Task_126293_Desc = {
    Text = "Concluir \"Queimar\" em qualquer dificuldade"
  },
  Task_126294_Desc = {
    Text = "Conclua todas as conquistas de \"Palco da Marionete·Concluir\""
  },
  Task_126295_Desc = {
    Text = "Com Corpos de Despertar Hiperdimensional, vença uma vez no \"Palco da Marionete\""
  },
  Task_126296_Desc = {
    Text = "Concluir \"Reverter, reverter\" na dificuldade de loucura"
  },
  Task_126297_Desc = {
    Text = "Concluir \"Entrada\" na dificuldade de loucura"
  },
  Task_126298_Desc = {
    Text = "Palco da Marionete: Domínio"
  },
  Task_126299_Desc = {
    Text = "Com Corpos de despertar nas profundezas, vença duas vezes no \"Palco da Marionete\""
  },
  Task_126302_Desc = {
    Text = "Com Corpos de despertar do caos, vença duas vezes no \"Palco da Marionete\""
  },
  Task_126303_Desc = {
    Text = "Concluir \"Entrada\" em qualquer dificuldade"
  },
  Task_126304_Desc = {
    Text = "Com Corpos Despertos de Carne e Sangue, vença duas vezes no \"Palco da Marionete\""
  },
  Task_126305_Desc = {
    Text = "Concluir \"Por favor, não dê spoilers\" em qualquer dificuldade"
  },
  Task_126307_Desc = {
    Text = "Concluir \"Arma na parede\" em qualquer dificuldade"
  },
  Task_126309_Desc = {
    Text = "Com Corpos Despertos de Carne e Sangue, vença uma vez no \"Palco da Marionete\""
  },
  Task_126311_Desc = {
    Text = "Com Corpos de Despertar Hiperdimensional, vença duas vezes no \"Palco da Marionete\""
  },
  Task_126312_Desc = {
    Text = "Com Corpos de despertar do caos, vença uma vez no \"Palco da Marionete\""
  },
  Task_126313_Desc = {
    Text = "Concluir \"Reverter, reverter\" em qualquer dificuldade"
  },
  Task_126385_Desc = {
    Text = "Concluir Capítulo das Estrelas 5-11: Dificuldade"
  },
  Task_126386_Desc = {
    Text = "Concluir Capítulo das Estrelas 5-11: Dificuldade"
  },
  Task_126387_Desc = {
    Text = "Concluir Capítulo das Estrelas 5-7"
  },
  Task_126388_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_126390_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_126391_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_126392_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_126393_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_126394_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_126395_Desc = {
    Text = "Concluir Capítulo das Estrelas 5-16"
  },
  Task_126396_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_126397_Desc = {
    Text = "Concluir Capítulo das Estrelas 5-6: Dificuldade"
  },
  Task_126398_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_126399_Desc = {
    Text = "Concluir Capítulo das Estrelas 5-6: Dificuldade"
  },
  Task_126400_Desc = {
    Text = "Concluir Capítulo das Estrelas 5-7"
  },
  Task_126401_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_126402_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_126403_Desc = {
    Text = "Concluir Capítulo das Estrelas 5-16"
  },
  Task_126493_Desc = {
    Text = "Antologia de Antigos Reinos VII"
  },
  Task_126494_Desc = {
    Text = "Antologia de Antigos Reinos·Exclusivo por Tempo Limitado"
  },
  Task_126495_Desc = {
    Text = "Antologia de Antigos Reinos V"
  },
  Task_126496_Desc = {
    Text = "Antologia de Antigos Reinos I"
  },
  Task_126497_Desc = {
    Text = "Antologia de Antigos Reinos VI"
  },
  Task_126498_Desc = {
    Text = "Antologia de Antigos Reinos III"
  },
  Task_126499_Desc = {
    Text = "Antologia de Antigos Reinos IV"
  },
  Task_126500_Desc = {
    Text = "Antologia de Antigos Reinos·Grátis"
  },
  Task_126501_Desc = {
    Text = "Antologia de Antigos Reinos II"
  },
  Task_127071_Desc = {
    Text = "Complete 10 vitórias nesta temporada"
  },
  Task_127071_Name = {
    Text = "10 vitórias"
  },
  Task_127072_Desc = {
    Text = "Complete 3 vitórias nesta temporada"
  },
  Task_127072_Name = {
    Text = "3 vitórias"
  },
  Task_127073_Desc = {
    Text = "Complete 6 vitórias nesta temporada"
  },
  Task_127073_Name = {
    Text = "6 vitórias"
  },
  Task_127074_Desc = {
    Text = "Complete 1 vitória nesta temporada"
  },
  Task_127074_Name = {Text = "1 vitória"},
  Task_127094_Desc = {
    Text = "Aurita Despertar Espiritual alcança Desenvolvimento da personalidade 12"
  },
  Task_127095_Desc = {
    Text = "Origem Ramona Despertar Espiritual alcança Desenvolvimento da personalidade 12"
  },
  Task_127096_Desc = {
    Text = "Ramona Despertar Espiritual alcança Desenvolvimento da personalidade 12"
  },
  Task_127097_Desc = {
    Text = "Aigis Despertar Espiritual alcança Desenvolvimento da personalidade 12"
  },
  Task_127098_Desc = {
    Text = "Lotan Despertar Espiritual alcança Desenvolvimento da personalidade 12"
  },
  Task_127099_Desc = {
    Text = "Erica Despertar Espiritual alcança Desenvolvimento da personalidade 12"
  },
  Task_127100_Desc = {
    Text = "Doll Despertar Espiritual alcança Desenvolvimento da personalidade 12"
  },
  Task_127101_Desc = {
    Text = "Ogier Despertar Espiritual alcança Desenvolvimento da personalidade 12"
  },
  Task_129511_Desc = {
    Text = "Utilize uma equipe composta por 3 Corporações de Carne e Sangue e 1 Corpo de Despertar Hiperdimensional para concluir na Dificuldade ou dificuldade de loucura"
  },
  Task_129512_Desc = {
    Text = "Utilize uma equipe composta por 3 Corpos Despertos do Caos e 1 Corpo de Despertar Hiperdimensional para concluir na dificuldade Dificuldade ou Loucura"
  },
  Task_129513_Desc = {
    Text = "Marca de trilho longo·Dificuldade"
  },
  Task_129513_Name = {
    Text = "Marca de trilho longo·Dificuldade"
  },
  Task_129514_Desc = {
    Text = "Completar a terceira fase da dificuldade de loucura"
  },
  Task_129515_Desc = {
    Text = "Concluir a dificuldade ou dificuldade de loucura com uma equipe composta por 1 Carne e Sangue e 3 Corpos de Despertar Hiperdimensionais"
  },
  Task_129516_Desc = {
    Text = "Fase 3: Derrote \"Fusão · Dor\" em qualquer dificuldade"
  },
  Task_129517_Desc = {
    Text = "Fase 3: Derrote \"Cortina do Paraíso\" em qualquer dificuldade"
  },
  Task_129518_Desc = {
    Text = "Conclua todas as missões de \"Marca de trilho longo: Dificuldade\""
  },
  Task_129519_Desc = {
    Text = "Concluir qualquer dificuldade com uma equipe composta por 4 corpos de despertar hiperdimensionais"
  },
  Task_129520_Desc = {
    Text = "Concluir a segunda fase na dificuldade normal"
  },
  Task_129521_Desc = {
    Text = "Fase 2: Derrote \"Hidra\" em qualquer dificuldade"
  },
  Task_129522_Desc = {
    Text = "Use uma equipe composta por 4 Corpos Despertos de Carne e Sangue para concluir em qualquer dificuldade"
  },
  Task_129523_Desc = {
    Text = "Concluir em qualquer dificuldade com uma equipe composta por 2 Carne e Sangue e 2 Corpos de Despertar Hiperdimensionais"
  },
  Task_129524_Desc = {
    Text = "Usar uma equipe composta por 3 Corpos Despertos do Mar Profundo e 1 Corpo Desperto de Carne e Sangue para concluir na dificuldade Dificuldade ou Loucura"
  },
  Task_129525_Desc = {
    Text = "Concluir a primeira fase em dificuldade normal"
  },
  Task_129526_Desc = {
    Text = "Use uma equipe composta por 2 Corpos Despertos do Caos e 2 Corpos Despertos de Carne e Sangue para concluir em qualquer dificuldade"
  },
  Task_129527_Desc = {
    Text = "Use uma equipe composta por 3 Corpos Despertos do Caos e 1 Corpo Desperto de Carne e Sangue para concluir a dificuldade de Dificuldade ou de loucura"
  },
  Task_129528_Desc = {
    Text = "Conclua todas as missões de \"Registro ao longo do caminho·Alegria do Corredor\""
  },
  Task_129529_Desc = {
    Text = "Concluir a terceira fase na dificuldade normal"
  },
  Task_129530_Desc = {
    Text = "Use uma equipe composta por 3 corpos de caos e 1 corpo de despertar nas profundezas para concluir em dificuldade ou dificuldade de loucura"
  },
  Task_129531_Desc = {
    Text = "Fase 1: Derrote \"▼Ah▼▼ya\" em qualquer dificuldade"
  },
  Task_129532_Desc = {
    Text = "Concluir a segunda fase na dificuldade difícil"
  },
  Task_129533_Desc = {
    Text = "Completar a primeira fase na dificuldade de loucura"
  },
  Task_129534_Desc = {
    Text = "Registro ao longo do caminho · Memórias passadas"
  },
  Task_129534_Name = {
    Text = "Registro ao longo do caminho · Memórias do passado"
  },
  Task_129535_Desc = {
    Text = "Fase 3: Derrote \"Marioneta da Maré Corrompida\" em qualquer dificuldade"
  },
  Task_129536_Desc = {
    Text = "Registro ao longo do caminho·Alegria Galeria"
  },
  Task_129536_Name = {
    Text = "Registro ao longo do caminho·Alegria Corredor"
  },
  Task_129537_Desc = {
    Text = "Fase 3: Derrote \"Ultra @2 Chrysalis\" em qualquer dificuldade"
  },
  Task_129538_Desc = {
    Text = "Use uma equipe composta por 2 corpos despertos do Mar Profundo e 2 corpos despertos de Carne e Sangue para concluir em qualquer dificuldade"
  },
  Task_129539_Desc = {
    Text = "Fase 2: Derrote \"Árvore Mãe da Fertilidade\" em qualquer dificuldade"
  },
  Task_129540_Desc = {
    Text = "Fase 1: Derrote \"Chorão Joe▼\" em qualquer dificuldade"
  },
  Task_129541_Desc = {
    Text = "Use uma equipe composta por 2 corpos de despertar do caos e 2 corpos de despertar nas profundezas para concluir em qualquer dificuldade"
  },
  Task_129542_Desc = {
    Text = "Concluir a Terceira Fase na dificuldade difícil"
  },
  Task_129543_Desc = {
    Text = "Fase 1: Derrote \"consertar▼▼\" em qualquer dificuldade"
  },
  Task_129544_Desc = {
    Text = "Concluir a dificuldade ou dificuldade de loucura com uma equipe composta por 3 Corpos Despertos do Mar Profundo e 1 Corpo de Despertar Hiperdimensional"
  },
  Task_129545_Desc = {
    Text = "Completar a segunda fase da dificuldade de loucura"
  },
  Task_129546_Desc = {
    Text = "Fase 1: Derrote \"Cão Transdimensional\" em qualquer dificuldade"
  },
  Task_129547_Desc = {
    Text = "Fase 2: Derrote \"Conflito de Gêmeos\" em qualquer dificuldade"
  },
  Task_129548_Desc = {
    Text = "Use uma equipe composta por 1 Corpo Desperto do Mar Profundo e 3 Corpos Despertos de Carne e Sangue para concluir em dificuldade ou dificuldade de loucura"
  },
  Task_129549_Desc = {
    Text = "Use uma equipe composta por 2 Corpos Despertos do Caos e 2 Corpos de Despertar Hiperdimensional para concluir em qualquer dificuldade"
  },
  Task_129550_Desc = {
    Text = "Completar a primeira fase da dificuldade"
  },
  Task_129551_Desc = {
    Text = "Completar todas as tarefas de \"Marca de trilho longo·Comum\""
  },
  Task_129552_Desc = {
    Text = "Use uma equipe composta por 2 corpos despertos do Mar Profundo e 2 corpos de despertar hiperdimensionais para concluir em qualquer dificuldade"
  },
  Task_129553_Desc = {
    Text = "Marca de trilho longo·Comum"
  },
  Task_129553_Name = {
    Text = "Marca de trilho longo·Comum"
  },
  Task_129554_Desc = {
    Text = "Use uma equipe composta por 1 Corpo Desperto do Caos e 3 Corpos Despertos de Carne e Sangue para concluir na dificuldade de loucura ou dificuldade"
  },
  Task_129555_Desc = {
    Text = "Use uma equipe composta por 1 Caos e 3 Corpos de Despertar Hiperdimensionais para concluir em dificuldade ou dificuldade de loucura"
  },
  Task_129556_Desc = {
    Text = "Use uma equipe composta por 4 Corpos de Despertar nas Profundezas para concluir em qualquer dificuldade"
  },
  Task_129557_Desc = {
    Text = "Utilize uma equipe composta por 1 Caos e 3 Corpos de despertar nas profundezas para concluir em dificuldade ou dificuldade de loucura"
  },
  Task_129558_Desc = {
    Text = "Concluir dificuldade ou dificuldade de loucura com uma equipe composta por 1 Corpo Desperto do Mar Profundo e 3 Corpos de Despertar Hiperdimensional"
  },
  Task_129559_Desc = {
    Text = "Use uma equipe composta por 4 Corpos de despertar do caos para concluir em qualquer dificuldade"
  },
  Task_129560_Desc = {
    Text = "Conclua todas as missões de \"Registro ao longo do caminho·Memórias Passadas\""
  },
  Task_129561_Desc = {
    Text = "Fase 2: Derrote \"Criança Santa\" em qualquer dificuldade"
  },
  Task_129895_Desc = {
    Text = "Concluir Registro da força-tarefa \"Trem em direção ao Festival de Qisui\""
  },
  Task_129895_Name = {
    Text = "O som dos fogos de artifício marca o fim de um ano"
  },
  Task_130180_Desc = {
    Text = "Concluir Conexão multidimensional \"Sementes esquecidas de amor\""
  },
  Task_130181_Desc = {
    Text = "Concluir \"Bebida Noturna\" na dificuldade de loucura"
  },
  Task_130182_Desc = {
    Text = "Concluir \"Mesa de Jantar\" em qualquer dificuldade"
  },
  Task_130183_Desc = {
    Text = "Com Corpos de despertar nas profundezas, vença duas vezes em \"renascimento de cabeça para baixo\""
  },
  Task_130184_Desc = {
    Text = "Com Corpos Despertos de Carne e Sangue, vença uma vez em \"renascimento de cabeça para baixo\""
  },
  Task_130185_Desc = {
    Text = "Concluir \"Na Escola\" em qualquer dificuldade"
  },
  Task_130186_Desc = {
    Text = "Concluir \"O Hospital\" em qualquer dificuldade"
  },
  Task_130187_Desc = {
    Text = "Concluir \"Bebida Noturna\" em qualquer dificuldade"
  },
  Task_130188_Desc = {
    Text = "Concluir \"O Hospital\" na dificuldade de loucura"
  },
  Task_130189_Desc = {
    Text = "Com Corpos de despertar do caos, vença uma vez em \"renascimento de cabeça para baixo\""
  },
  Task_130190_Desc = {
    Text = "Com Corpos Despertos de Carne e Sangue, vença duas vezes em \"renascimento de cabeça para baixo\""
  },
  Task_130191_Desc = {
    Text = "Concluir \"O Poço\" na dificuldade de loucura"
  },
  Task_130192_Desc = {
    Text = "Com Corpos de Despertar Hiperdimensional, vença duas vezes em \"renascimento de cabeça para baixo\""
  },
  Task_130193_Desc = {
    Text = "Concluir \"Na Escola\" na dificuldade de loucura"
  },
  Task_130194_Desc = {
    Text = "Concluir \"Mesa de Jantar\" em qualquer dificuldade"
  },
  Task_130195_Desc = {
    Text = "Concluir \"Nosso Lar\" em qualquer dificuldade"
  },
  Task_130196_Desc = {
    Text = "Concluir \"Bebida Noturna\" em qualquer dificuldade"
  },
  Task_130197_Desc = {
    Text = "Concluir \"Neurotrauma\" em qualquer dificuldade"
  },
  Task_130198_Desc = {
    Text = "Com Corpos de despertar nas profundezas, vença uma vez em \"renascimento de cabeça para baixo\""
  },
  Task_130199_Desc = {
    Text = "Concluir \"Neurotrauma\" em qualquer dificuldade"
  },
  Task_130200_Desc = {
    Text = "Concluir \"O Poço\" em qualquer dificuldade"
  },
  Task_130201_Desc = {
    Text = "Concluir \"Nosso Lar\" em qualquer dificuldade"
  },
  Task_130202_Desc = {
    Text = "Concluir \"Na Escola\" em qualquer dificuldade"
  },
  Task_130203_Desc = {
    Text = "Concluir \"O Hospital\" em qualquer dificuldade"
  },
  Task_130204_Desc = {
    Text = "Concluir \"O Poço\" em qualquer dificuldade"
  },
  Task_130205_Desc = {
    Text = "Renascimento de cabeça para baixo·Loucura"
  },
  Task_130206_Desc = {
    Text = "Concluir \"Nosso Lar\" na dificuldade de loucura"
  },
  Task_130207_Desc = {
    Text = "Concluir \"Neurotrauma\" na dificuldade de loucura"
  },
  Task_130208_Desc = {
    Text = "Renascimento de cabeça para baixo: Domínio"
  },
  Task_130209_Desc = {
    Text = "Complete todas as conquistas de \"renascimento de cabeça para baixo·Concluir\""
  },
  Task_130210_Desc = {
    Text = "Renascimento de cabeça para baixo·Concluir"
  },
  Task_130211_Desc = {
    Text = "Com Corpos de Despertar Hiperdimensional, vença uma vez em \"renascimento de cabeça para baixo\""
  },
  Task_130212_Desc = {
    Text = "Concluir \"Mesa de Jantar\" na dificuldade de loucura"
  },
  Task_130213_Desc = {
    Text = "Com Corpos de despertar do caos, vença duas vezes em \"renascimento de cabeça para baixo\""
  },
  Task_130413_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_130414_Desc = {
    Text = "Obtenha Shaye ao ativar 2"
  },
  Task_130414_Name = {
    Text = "Obtenha Shaye ao ativar 2"
  },
  Task_130414_UnlockCondDesc = {
    Text = "Atividade @despertador shaye pacote de iluminação 2 Atividade"
  },
  Task_130416_Desc = {
    Text = "Obtenha Shaye ao ativar 6"
  },
  Task_130416_Name = {
    Text = "Obtenha Shaye ao ativar 6"
  },
  Task_130416_UnlockCondDesc = {
    Text = "Atividade @despertador shaye pacote de iluminação 2 Atividade"
  },
  Task_130424_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_130447_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_130448_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_130461_Desc = {
    Text = "A afinidade de Saya atingiu o nível 10"
  },
  Task_130555_Desc = {
    Text = "Complete 3 vitórias nesta temporada"
  },
  Task_130555_Name = {
    Text = "3 vitórias"
  },
  Task_130556_Desc = {
    Text = "Complete 10 vitórias nesta temporada"
  },
  Task_130556_Name = {
    Text = "10 vitórias"
  },
  Task_130557_Desc = {
    Text = "Complete 1 vitória nesta temporada"
  },
  Task_130557_Name = {Text = "1 vitória"},
  Task_130558_Desc = {
    Text = "Complete 6 vitórias nesta temporada"
  },
  Task_130558_Name = {
    Text = "6 vitórias"
  },
  Task_130950_Desc = {
    Text = "Concluir \"Grande·Vórtice\" no nível de dificuldade Loucura"
  },
  Task_130951_Desc = {
    Text = "Concluir a dificuldade de loucura de \"Dias Comuns\""
  },
  Task_130952_Desc = {
    Text = "Concluir qualquer dificuldade de \"Tempestade Estrondosa\""
  },
  Task_130953_Desc = {
    Text = "Completar o nível de dificuldade de loucura de \"Descoberta de Companheiros\""
  },
  Task_130954_Desc = {
    Text = "Mosk e Mar · Domínio"
  },
  Task_130956_Desc = {
    Text = "Conclua todas as conquistas de \"Mosk e o Mar · Concluir\""
  },
  Task_130957_Desc = {
    Text = "Concluir qualquer dificuldade de \"Grande·Vórtice\""
  },
  Task_130958_Desc = {
    Text = "Ao obter Mosk, despertar espiritual 6"
  },
  Task_130958_Name = {
    Text = "Ao obter Mosk, despertar espiritual 6"
  },
  Task_130958_UnlockCondDesc = {
    Text = "Atividade @despertador Mosk pacote de iluminação 2 Atividade"
  },
  Task_130959_Desc = {
    Text = "Concluir qualquer dificuldade de \"Grande·Vórtice\""
  },
  Task_130960_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_130961_Desc = {
    Text = "Mosk e Mar · Concluir"
  },
  Task_130962_Desc = {
    Text = "Concluir qualquer dificuldade de \"Caminho de Retorno\""
  },
  Task_130963_Desc = {
    Text = "Concluir a navegação na consciência \"Vício\""
  },
  Task_130964_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer duas vezes em \"Mosk e o Mar\""
  },
  Task_130965_Desc = {
    Text = "Concluir qualquer dificuldade de \"Dias Comuns\""
  },
  Task_130966_Desc = {
    Text = "Concluir qualquer dificuldade de \"Momento de Navegação\""
  },
  Task_130967_Desc = {
    Text = "Concluir qualquer dificuldade de \"Caminho de Retorno\""
  },
  Task_130968_Desc = {
    Text = "Concluir qualquer dificuldade de \"Descoberta do Companheiro\""
  },
  Task_130970_Desc = {
    Text = "Obtenha Mosk ao ativar 2"
  },
  Task_130970_Name = {
    Text = "Obtenha Mosk ao ativar 2"
  },
  Task_130970_UnlockCondDesc = {
    Text = "Atividade @despertador Mosk pacote de iluminação 2 Atividade"
  },
  Task_130971_Desc = {
    Text = "Use um despertador do Domínio da Carne e Sangue para vencer uma vez em \"Mosk e o Mar\""
  },
  Task_130972_Desc = {
    Text = "Concluir qualquer dificuldade de \"Tempestade Estrondosa\""
  },
  Task_130973_Desc = {
    Text = "Concluir \"Tesouro à Deriva\" na dificuldade de loucura"
  },
  Task_130974_Desc = {
    Text = "Concluir o nível de loucura de \"Momento de Saída para o Mar\""
  },
  Task_130975_Desc = {
    Text = "A taxa de sincronização de Mosk atingiu o nível 10"
  },
  Task_130976_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_130977_Desc = {
    Text = "Concluir qualquer dificuldade de \"Descoberta do Companheiro\""
  },
  Task_130978_Desc = {
    Text = "Use um Corpo Desperto do Domínio do Mar Profundo para vencer 1 vez em \"Mosk e Mar\""
  },
  Task_130979_Desc = {
    Text = "Concluir \"Tempestade Trovejante\" no nível de dificuldade de loucura"
  },
  Task_130980_Desc = {
    Text = "Use um Corpo Desperto do Domínio do Caos para vencer 1 vez em \"Mosk e o Mar\""
  },
  Task_130981_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_130982_Desc = {
    Text = "Concluir o nível de loucura de \"Caminho de Retorno\""
  },
  Task_130983_Desc = {
    Text = "Use um Corpo Desperto do Ultra Domínio para vencer em \"Mosk e o Mar\" duas vezes"
  },
  Task_130984_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_130985_Desc = {
    Text = "Concluir qualquer dificuldade de \"Momento de Navegação\""
  },
  Task_130986_Desc = {
    Text = "Use um Corpo Desperto do Domínio do Mar Profundo para vencer em \"Mosk e o Mar\" duas vezes"
  },
  Task_130987_Desc = {
    Text = "Use o Corpo Desperto do Domínio da Carne e Sangue para vencer em \"Mosk e o Mar\" duas vezes"
  },
  Task_130988_Desc = {
    Text = "Concluir qualquer dificuldade de \"Tesouro Flutuante\""
  },
  Task_130989_Desc = {
    Text = "Use um Corpo Desperto do Ultra Domínio para vencer 1 vez em \"Mosk e o Mar\""
  },
  Task_130990_Desc = {
    Text = "Concluir qualquer dificuldade de \"Dias Comuns\""
  },
  Task_130991_Desc = {
    Text = "Concluir qualquer dificuldade de \"Tesouro Flutuante\""
  },
  Task_130992_Desc = {
    Text = "Mosk e o Mar · Loucura"
  },
  Task_131106_Desc = {
    Text = "Impedir Nefraea"
  },
  Task_131106_Name = {Text = "Alvo"},
  Task_131172_Desc = {
    Text = "Destino Conjugado·Exclusivo por Tempo Limitado"
  },
  Task_131371_Desc = {
    Text = "Conclua 2 semanas de provas semanais"
  },
  Task_131372_Desc = {
    Text = "Despertar acumulado 30 vezes"
  },
  Task_131373_Desc = {
    Text = "Despertar acumulado 30 vezes"
  },
  Task_131374_Desc = {
    Text = "Consumir 1.500 pontos de Lingfétide"
  },
  Task_131375_Desc = {
    Text = "Conclua todas as tarefas de provas semanais em 1 semana"
  },
  Task_131376_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_131377_Desc = {
    Text = "Completar 20 tarefas de envio"
  },
  Task_131378_Desc = {
    Text = "Conclua todas as tarefas de provas semanais em 1 semana"
  },
  Task_131379_Desc = {
    Text = "Conclua 2 semanas de provas semanais"
  },
  Task_131380_Desc = {
    Text = "Completar 20 tarefas de envio"
  },
  Task_131381_Desc = {
    Text = "Concluir a Existência Transcendental 1 vez"
  },
  Task_131382_Desc = {
    Text = "Consumir 1.500 pontos de Lingfétide"
  },
  Task_131383_Desc = {
    Text = "Concluir a Existência Transcendental 1 vez"
  },
  Task_131384_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_131385_Desc = {
    Text = "Concluir 1 vez a fase de teste do Ryker"
  },
  Task_131386_Desc = {
    Text = "Concluir 1 vez a fase de teste do Ryker"
  },
  Task_131450_Desc = {
    Text = "Derrotar 60 Corpos Despertos na Fase de Duelo"
  },
  Task_131451_Desc = {
    Text = "Derrotar 36 corpos despertos na fase de duelo"
  },
  Task_131452_Desc = {
    Text = "No modo de pré-configuração, obtenha 10 vitórias"
  },
  Task_131453_Desc = {
    Text = "Jogue cartas 740 vezes na Fase de Duelo"
  },
  Task_131454_Desc = {
    Text = "Liberar Fúria Explosiva 108 vezes na Fase de Duelo"
  },
  Task_131455_Desc = {
    Text = "Liberar Fúria Explosiva 192 vezes na Fase de Duelo"
  },
  Task_131456_Desc = {
    Text = "Liberar Fúria Explosiva 60 vezes na Fase de Duelo"
  },
  Task_131457_Desc = {
    Text = "Derrotar 111 corpos despertos na fase de duelo"
  },
  Task_131458_Desc = {
    Text = "Jogue cartas 300 vezes na Fase de Duelo"
  },
  Task_131459_Desc = {
    Text = "Jogue cartas 480 vezes na fase de duelo"
  },
  Task_131460_Desc = {
    Text = "Jogue cartas 320 vezes na Fase de Duelo"
  },
  Task_131461_Desc = {
    Text = "Derrotar 6 Corpos Despertos na Fase de Duelo"
  },
  Task_131462_Desc = {
    Text = "Derrote 129 Corpos Despertos em uma Fase de Duelo"
  },
  Task_131463_Desc = {
    Text = "Liberar Fúria Explosiva 102 vezes na Fase de Duelo"
  },
  Task_131464_Desc = {
    Text = "Jogue 100 cartas na Fase de Duelo"
  },
  Task_131465_Desc = {
    Text = "Liberar Fúria Explosiva 66 vezes na Fase de Duelo"
  },
  Task_131466_Desc = {
    Text = "Derrote 12 Corpos Despertos em Fase de Duelo"
  },
  Task_131467_Desc = {
    Text = "Obtém 45 vitórias acumuladas na Fase de Duelo"
  },
  Task_131468_Desc = {
    Text = "Liberar Fúria Explosiva 54 vezes na Fase de Duelo"
  },
  Task_131469_Desc = {
    Text = "Liberar Fúria Explosiva 240 vezes na Fase de Duelo"
  },
  Task_131470_Desc = {
    Text = "Derrotar 99 corpos despertos na Fase de Duelo"
  },
  Task_131471_Desc = {
    Text = "Derrote 87 Corpos Despertos em uma Fase de Duelo"
  },
  Task_131472_Desc = {
    Text = "No modo de seleção da roda, mais uma partida e derrote o oponente 1 vez"
  },
  Task_131473_Desc = {
    Text = "Derrotar 30 Corpos Despertos em Fase de Duelo"
  },
  Task_131474_Desc = {
    Text = "No modo de pré-configuração, vitória contínua 1 vez em 2 partidas"
  },
  Task_131475_Desc = {
    Text = "No modo de seleção da roda, ganhe 2 vitórias"
  },
  Task_131476_Desc = {
    Text = "Liberar Fúria Explosiva 156 vezes na Fase de Duelo"
  },
  Task_131477_Desc = {
    Text = "No modo de seleção da roda, obtenha 6 vitórias"
  },
  Task_131478_Desc = {
    Text = "Jogue 160 vezes na fase de duelo"
  },
  Task_131479_Desc = {
    Text = "Derrotar 135 Corpos Despertos na Fase de Duelo"
  },
  Task_131480_Desc = {
    Text = "Jogue cartas 880 vezes na Fase de Duelo"
  },
  Task_131481_Desc = {
    Text = "Liberar Fúria Explosiva 132 vezes na Fase de Duelo"
  },
  Task_131482_Desc = {
    Text = "Liberar Fúria Explosiva 204 vezes na Fase de Duelo"
  },
  Task_131483_Desc = {
    Text = "No modo de pré-configuração, obteve 4 vitórias"
  },
  Task_131484_Desc = {
    Text = "Liberar Fúria Explosiva 144 vezes na Fase de Duelo"
  },
  Task_131485_Desc = {
    Text = "Jogue 240 vezes na Fase de Duelo"
  },
  Task_131486_Desc = {
    Text = "Jogue 940 vezes na Fase de Duelo"
  },
  Task_131487_Desc = {
    Text = "Liberar Fúria Explosiva 210 vezes na Fase de Duelo"
  },
  Task_131488_Desc = {
    Text = "Liberar Fúria Explosiva 174 vezes na Fase de Duelo"
  },
  Task_131489_Desc = {
    Text = "Derrotar 54 Corpos Despertos em Fase de Duelo"
  },
  Task_131490_Desc = {
    Text = "Derrote 21 corpos despertos em fase de duelo"
  },
  Task_131491_Desc = {
    Text = "Jogue a carta 180 vezes na fase de duelo"
  },
  Task_131492_Desc = {
    Text = "Prova de Distinção"
  },
  Task_131493_Desc = {
    Text = "Jogue cartas 400 vezes na Fase de Duelo"
  },
  Task_131494_Desc = {
    Text = "Derrotar 57 Corpos Despertos em uma Fase de Duelo"
  },
  Task_131495_Desc = {
    Text = "No modo de seleção da roda, obtenha 8 vitórias"
  },
  Task_131496_Desc = {
    Text = "Derrotar 81 Corpos Despertos em uma Fase de Duelo"
  },
  Task_131497_Desc = {
    Text = "Derrotar 93 corpos despertos na Fase de Duelo"
  },
  Task_131498_Desc = {
    Text = "Derrotar 120 Corpos Despertos na Fase de Duelo"
  },
  Task_131499_Desc = {
    Text = "Liberar a Fúria Explosiva 30 vezes na Fase de Duelo"
  },
  Task_131500_Desc = {
    Text = "Jogue cartas 220 vezes na fase de duelo"
  },
  Task_131501_Desc = {
    Text = "Liberar Fúria Explosiva 264 vezes na Fase de Duelo"
  },
  Task_131502_Desc = {
    Text = "Derrotar 102 Corpos Despertos na Fase de Duelo"
  },
  Task_131503_Desc = {
    Text = "Jogue cartas 140 vezes na Fase de Duelo"
  },
  Task_131504_Desc = {
    Text = "Liberar Fúria Explosiva 96 vezes na Fase de Duelo"
  },
  Task_131505_Desc = {
    Text = "No modo de pré-configuração, jogue mais uma partida e derrote o oponente 1 vez"
  },
  Task_131506_Desc = {
    Text = "Liberar Fúria Explosiva 78 vezes na Fase de Duelo"
  },
  Task_131507_Desc = {
    Text = "Jogue cartas 1000 vezes em Fase de Duelo"
  },
  Task_131508_Desc = {
    Text = "Liberar Fúria Explosiva 90 vezes na Fase de Duelo"
  },
  Task_131509_Desc = {
    Text = "Derrotar 132 Corpos Despertos em uma Fase de Duelo"
  },
  Task_131510_Desc = {
    Text = "Derrotar 126 corpos despertos em uma fase de duelo"
  },
  Task_131511_Desc = {
    Text = "Derrotar 9 corpos despertos na fase de duelo"
  },
  Task_131512_Desc = {
    Text = "Liberar Fúria Explosiva 168 vezes na Fase de Duelo"
  },
  Task_131513_Desc = {
    Text = "Liberar Fúria Explosiva 162 vezes na Fase de Duelo"
  },
  Task_131514_Desc = {
    Text = "Liberar Fúria Explosiva 222 vezes na Fase de Duelo"
  },
  Task_131515_Desc = {
    Text = "Prova de Limite"
  },
  Task_131516_Desc = {
    Text = "Jogue cartas 380 vezes na Fase de Duelo"
  },
  Task_131517_Desc = {
    Text = "Jogue cartas 660 vezes na Fase de Duelo"
  },
  Task_131518_Desc = {
    Text = "Liberar Fúria Explosiva 114 vezes na Fase de Duelo"
  },
  Task_131519_Desc = {
    Text = "Liberar Fúria Explosiva 120 vezes na Fase de Duelo"
  },
  Task_131520_Desc = {
    Text = "Derrotar 144 corpos despertos em uma fase de duelo"
  },
  Task_131521_Desc = {
    Text = "Derrote 24 Corpos Despertos em uma Fase de Duelo"
  },
  Task_131522_Desc = {
    Text = "Derrotar 42 corpos despertos na fase de duelo"
  },
  Task_131523_Desc = {
    Text = "Jogue cartas 460 vezes na Fase de Duelo"
  },
  Task_131524_Desc = {
    Text = "Liberar Fúria Explosiva 180 vezes na Fase de Duelo"
  },
  Task_131525_Desc = {
    Text = "Jogue cartas 520 vezes na Fase de Duelo"
  },
  Task_131526_Desc = {
    Text = "Jogue cartas 840 vezes na Fase de Duelo"
  },
  Task_131527_Desc = {
    Text = "Derrotar 69 corpos despertos em uma fase de duelo"
  },
  Task_131528_Desc = {
    Text = "Jogue cartas 720 vezes na Fase de Duelo"
  },
  Task_131529_Desc = {
    Text = "Derrotar 33 corpos despertos em uma fase de duelo"
  },
  Task_131530_Desc = {
    Text = "Derrotar 39 corpos despertos em uma fase de duelo"
  },
  Task_131531_Desc = {
    Text = "Jogue cartas 860 vezes na fase de duelo"
  },
  Task_131532_Desc = {
    Text = "Jogue cartas 560 vezes na Fase de Duelo"
  },
  Task_131533_Desc = {
    Text = "Jogar cartas 600 vezes na Fase de Duelo"
  },
  Task_131534_Desc = {
    Text = "Clique no ícone durante a Fase de Duelo para enviar qualquer expressão a 3 oponentes"
  },
  Task_131535_Desc = {
    Text = "Derrotar 66 corpos despertos em uma fase de duelo"
  },
  Task_131536_Desc = {
    Text = "Jogue cartas 200 vezes na Fase de Duelo"
  },
  Task_131537_Desc = {
    Text = "No modo de seleção da roda, obtenha 1 vitória"
  },
  Task_131538_Desc = {
    Text = "Liberar Fúria Explosiva 234 vezes na Fase de Duelo"
  },
  Task_131539_Desc = {
    Text = "Jogue cartas 820 vezes na Fase de Duelo"
  },
  Task_131540_Desc = {
    Text = "Liberar Fúria Explosiva 18 vezes na Fase de Duelo"
  },
  Task_131541_Desc = {
    Text = "Derrotar 63 corpos despertos em uma fase de duelo"
  },
  Task_131542_Desc = {
    Text = "Liberar Fúria Explosiva 258 vezes na Fase de Duelo"
  },
  Task_131543_Desc = {
    Text = "Após o fim da batalha na fase de duelo, elogie o oponente 1 vez"
  },
  Task_131544_Desc = {
    Text = "Obtém um total de 25 vitórias em Fase de Duelo"
  },
  Task_131545_Desc = {
    Text = "Derrotar 27 corpos despertos na fase de duelo"
  },
  Task_131546_Desc = {
    Text = "Derrotar 18 corpos despertos em fase de duelo"
  },
  Task_131547_Desc = {
    Text = "Derrote 150 Corpos Despertos na Fase de Duelo"
  },
  Task_131548_Desc = {
    Text = "Liberar Fúria Explosiva 48 vezes na Fase de Duelo"
  },
  Task_131549_Desc = {
    Text = "Jogar 20 vezes na Fase de Duelo"
  },
  Task_131550_Desc = {
    Text = "Liberar Fúria Explosiva 36 vezes na Fase de Duelo"
  },
  Task_131551_Desc = {
    Text = "Derrotar 15 corpos despertos em uma fase de duelo"
  },
  Task_131552_Desc = {
    Text = "Derrotar 84 Corpos Despertos em uma Fase de Duelo"
  },
  Task_131553_Desc = {
    Text = "Jogue cartas 280 vezes na Fase de Duelo"
  },
  Task_131554_Desc = {
    Text = "Liberar Fúria Explosiva 72 vezes na Fase de Duelo"
  },
  Task_131555_Desc = {
    Text = "Derrotar 108 corpos despertos em uma fase de duelo"
  },
  Task_131556_Desc = {
    Text = "Liberar Fúria Explosiva 246 vezes na Fase de Duelo"
  },
  Task_131557_Desc = {
    Text = "Jogue 700 cartas na Fase de Duelo"
  },
  Task_131558_Desc = {
    Text = "Obtenha um total de 35 vitórias na fase de duelo"
  },
  Task_131559_Desc = {
    Text = "Obtém 50 vitórias acumuladas na Fase de Duelo"
  },
  Task_131560_Desc = {
    Text = "Derrote 3 Corpos Despertos em Fase de Duelo"
  },
  Task_131561_Desc = {
    Text = "Derrotar 75 Corpos Despertos em uma Fase de Duelo"
  },
  Task_131562_Desc = {
    Text = "Derrotar 51 Corpos Despertos em uma Fase de Duelo"
  },
  Task_131563_Desc = {
    Text = "Jogue 120 vezes na Fase de Duelo"
  },
  Task_131564_Desc = {
    Text = "Derrotar 78 Corpos Despertos em uma Fase de Duelo"
  },
  Task_131565_Desc = {
    Text = "Derrote 138 corpos despertos em uma fase de duelo"
  },
  Task_131566_Desc = {
    Text = "Derrotar 90 Corpos Despertos em uma Fase de Duelo"
  },
  Task_131567_Desc = {
    Text = "Prova de Mistério"
  },
  Task_131568_Desc = {
    Text = "No modo de pré-configuração, obtenha 6 vitórias"
  },
  Task_131569_Desc = {
    Text = "No modo de pré-configuração, obtenha 8 vitórias"
  },
  Task_131570_Desc = {
    Text = "Derrote 117 corpos despertos na fase de duelo"
  },
  Task_131571_Desc = {
    Text = "Obtém um total de 40 vitórias na Fase de Duelo"
  },
  Task_131572_Desc = {
    Text = "Liberar Fúria Explosiva 126 vezes na Fase de Duelo"
  },
  Task_131573_Desc = {
    Text = "Jogue cartas 760 vezes na fase de duelo"
  },
  Task_131574_Desc = {
    Text = "Liberar Fúria Explosiva 270 vezes na Fase de Duelo"
  },
  Task_131575_Desc = {
    Text = "No modo de pré-configuração, obteve 1 vitória"
  },
  Task_131576_Desc = {
    Text = "Liberar Fúria Explosiva 84 vezes na Fase de Duelo"
  },
  Task_131577_Desc = {
    Text = "Liberar Fúria Explosiva 294 vezes em uma Fase de Duelo"
  },
  Task_131578_Desc = {
    Text = "Obtenha um total de 30 vitórias em Fase de Duelo"
  },
  Task_131579_Desc = {
    Text = "Jogue cartas 960 vezes na fase de duelo"
  },
  Task_131580_Desc = {
    Text = "Jogue cartas 260 vezes na Fase de Duelo"
  },
  Task_131581_Desc = {
    Text = "Liberar Fúria Explosiva 42 vezes na Fase de Duelo"
  },
  Task_131582_Desc = {
    Text = "Derrotar 96 corpos despertos na fase de duelo"
  },
  Task_131583_Desc = {
    Text = "Liberar Fúria Explosiva 228 vezes na Fase de Duelo"
  },
  Task_131584_Desc = {
    Text = "Jogue 40 vezes na Fase de Duelo"
  },
  Task_131585_Desc = {
    Text = "Jogue cartas 800 vezes na Fase de Duelo"
  },
  Task_131586_Desc = {
    Text = "Jogue cartas 580 vezes na Fase de Duelo"
  },
  Task_131587_Desc = {
    Text = "Liberar Fúria Explosiva 150 vezes na Fase de Duelo"
  },
  Task_131588_Desc = {
    Text = "Derrotar 114 corpos despertos em uma fase de duelo"
  },
  Task_131589_Desc = {
    Text = "Jogue a carta 780 vezes na Fase de Duelo"
  },
  Task_131590_Desc = {
    Text = "Liberar Fúria Explosiva 24 vezes na Fase de Duelo"
  },
  Task_131591_Desc = {
    Text = "Liberar Fúria Explosiva 216 vezes na Fase de Duelo"
  },
  Task_131592_Desc = {
    Text = "Liberar Fúria Explosiva 276 vezes na Fase de Duelo"
  },
  Task_131593_Desc = {
    Text = "Jogue cartas 500 vezes na fase de duelo"
  },
  Task_131594_Desc = {
    Text = "Derrotar 147 corpos despertos na fase de duelo"
  },
  Task_131595_Desc = {
    Text = "No modo de pré-configuração, ganhe 2 vitórias"
  },
  Task_131596_Desc = {
    Text = "Derrotar 72 corpos despertos na fase de duelo"
  },
  Task_131597_Desc = {
    Text = "Jogue cartas 640 vezes na Fase de Duelo"
  },
  Task_131598_Desc = {
    Text = "Derrotar 105 Corpos Despertos na Fase de Duelo"
  },
  Task_131599_Desc = {
    Text = "Liberar Fúria Explosiva 300 vezes na Fase de Duelo"
  },
  Task_131600_Desc = {
    Text = "Derrotar 48 Corpos Despertos em uma Fase de Duelo"
  },
  Task_131601_Desc = {
    Text = "Jogue cartas 920 vezes na Fase de Duelo"
  },
  Task_131602_Desc = {
    Text = "Jogue 60 vezes na fase de duelo"
  },
  Task_131603_Desc = {
    Text = "Jogue cartas 360 vezes na Fase de Duelo"
  },
  Task_131604_Desc = {
    Text = "Liberar Fúria Explosiva 282 vezes na Fase de Duelo"
  },
  Task_131605_Desc = {
    Text = "Jogue a carta 440 vezes na fase de duelo"
  },
  Task_131606_Desc = {
    Text = "Derrotar 123 corpos despertos na Fase de Duelo"
  },
  Task_131607_Desc = {
    Text = "Liberar Fúria Explosiva 198 vezes na Fase de Duelo"
  },
  Task_131608_Desc = {
    Text = "Jogue cartas 680 vezes na fase de duelo"
  },
  Task_131609_Desc = {
    Text = "Derrotar 45 Corpos Despertos em uma Fase de Duelo"
  },
  Task_131610_Desc = {
    Text = "No modo de seleção da roda, vitória contínua 2 vezes"
  },
  Task_131611_Desc = {
    Text = "Liberar Fúria Explosiva 186 vezes na Fase de Duelo"
  },
  Task_131612_Desc = {
    Text = "Liberar Fúria Explosiva 6 vezes na Fase de Duelo"
  },
  Task_131613_Desc = {
    Text = "Jogue cartas 620 vezes na Fase de Duelo"
  },
  Task_131614_Desc = {
    Text = "No modo de seleção da roda, vitória contínua 2 vezes 1 vez"
  },
  Task_131615_Desc = {
    Text = "Jogue 900 cartas na Fase de Duelo"
  },
  Task_131616_Desc = {
    Text = "Liberar Fúria Explosiva 252 vezes na Fase de Duelo"
  },
  Task_131617_Desc = {
    Text = "Jogue cartas 980 vezes na Fase de Duelo"
  },
  Task_131618_Desc = {
    Text = "Derrotar 141 corpos despertos na fase de duelo"
  },
  Task_131619_Desc = {
    Text = "Liberar Fúria Explosiva 288 vezes na Fase de Duelo"
  },
  Task_131620_Desc = {
    Text = "Jogue cartas 420 vezes na Fase de Duelo"
  },
  Task_131621_Desc = {
    Text = "No modo de seleção da roda, obtenha 10 vitórias"
  },
  Task_131622_Desc = {
    Text = "Jogue cartas 340 vezes na Fase de Duelo"
  },
  Task_131623_Desc = {
    Text = "No modo de seleção da roda, obteve 4 vitórias"
  },
  Task_131624_Desc = {
    Text = "Jogar 80 cartas na fase de duelo"
  },
  Task_131625_Desc = {
    Text = "No modo de pré-configuração, vitória contínua 2 vezes"
  },
  Task_131626_Desc = {
    Text = "Jogue cartas 540 vezes na Fase de Duelo"
  },
  Task_131627_Desc = {
    Text = "Liberar Fúria Explosiva 138 vezes na Fase de Duelo"
  },
  Task_131628_Desc = {
    Text = "Liberar Fúria Explosiva 12 vezes na Fase de Duelo"
  },
  Task_131768_Desc = {
    Text = "Completar a navegação na consciência \"vício\""
  },
  Task_131768_Name = {Text = "Piu!"},
  Task_131801_Name = {
    Text = "Reverter o evento de recriação do turno encerrado"
  },
  Task_131891_Desc = {
    Text = "Memória eterna: Exclusivo Limitado"
  },
  Task_131892_Desc = {
    Text = "Memória eterna V"
  },
  Task_131893_Desc = {
    Text = "Memória eterna VII"
  },
  Task_131894_Desc = {
    Text = "Memória eterna II"
  },
  Task_131895_Desc = {
    Text = "Memória eterna I"
  },
  Task_131896_Desc = {
    Text = "Memória eterna: Grátis"
  },
  Task_131897_Desc = {
    Text = "Memória eterna III"
  },
  Task_131898_Desc = {
    Text = "Memória eterna IV"
  },
  Task_131899_Desc = {
    Text = "Memória eterna VI"
  },
  Task_132335_Desc = {
    Text = "Concluir a Navegação na consciência \"Dia da Coroação\""
  },
  Task_132454_Desc = {
    Text = "Complete 10 vitórias nesta temporada"
  },
  Task_132454_Name = {
    Text = "10 vitórias"
  },
  Task_132455_Desc = {
    Text = "Complete 3 vitórias nesta temporada"
  },
  Task_132455_Name = {
    Text = "3 vitórias"
  },
  Task_132456_Desc = {
    Text = "Complete 6 vitórias nesta temporada"
  },
  Task_132456_Name = {
    Text = "6 vitórias"
  },
  Task_132457_Desc = {
    Text = "Complete 1 vitória nesta temporada"
  },
  Task_132457_Name = {Text = "1 vitória"},
  Task_132689_Desc = {
    Text = "Faça login em um dispositivo PC"
  },
  Task_132690_Desc = {
    Text = "Extraia Líquido de Origem de Núcleo de Prata uma vez pelo celular"
  },
  Task_132691_Desc = {
    Text = "Extraia Líquido de Origem de Núcleo de Prata uma vez pelo PC"
  },
  Task_132692_Desc = {
    Text = "Login em dispositivos móveis"
  },
  Task_132874_Desc = {
    Text = "Derrote um Líder da Fase 3"
  },
  Task_132875_Desc = {
    Text = "Vença 5 vezes"
  },
  Task_132876_Desc = {
    Text = "Vença 5 vezes"
  },
  Task_132877_Desc = {
    Text = "Concluir P-Dive 3 vezes"
  },
  Task_132909_Desc = {
    Text = "Concluir 1 vez a fase de teste de Arachne"
  },
  Task_132910_Desc = {
    Text = "Conclua 15 Envios"
  },
  Task_132911_Desc = {
    Text = "Conclua qualquer Missão de Temporada"
  },
  Task_132912_Desc = {
    Text = "Jogue um total de 300 cartas"
  },
  Task_132913_Desc = {
    Text = "Conclua qualquer Missão de Temporada"
  },
  Task_132914_Desc = {
    Text = "Despertar 30 vezes"
  },
  Task_132915_Desc = {
    Text = "Conclua 2 semanas de provas semanais"
  },
  Task_132916_Desc = {
    Text = "Concluir 1 vez a fase de teste de Arachne"
  },
  Task_132917_Desc = {
    Text = "Conclua 15 Envios"
  },
  Task_132918_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_132919_Desc = {
    Text = "Conclua 2 semanas de provas semanais"
  },
  Task_132920_Desc = {
    Text = "Atividade Semanal atinge 1000"
  },
  Task_132921_Desc = {
    Text = "Atividade Semanal atinge 1000"
  },
  Task_132922_Desc = {
    Text = "Jogue um total de 300 cartas"
  },
  Task_132923_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_132924_Desc = {
    Text = "Despertar 30 vezes"
  },
  Task_132928_Desc = {
    Text = "Concluir todas as tarefas acima"
  },
  Task_132929_Desc = {
    Text = "Consumir Lingfétide 1800 pontos"
  },
  Task_132930_Desc = {
    Text = "Completar todas as tarefas de prova semanal em 1 semana"
  },
  Task_132931_Desc = {
    Text = "Login acumulado de 1 dia"
  },
  Task_132932_Desc = {
    Text = "Completar 20 envios"
  },
  Task_132933_Desc = {
    Text = "Pontos de Treinamento da Zona Proibida de Catástrofe de Fusão atingiram 100"
  },
  Task_133297_Desc = {
    Text = "Concluir Visão de Sonhos Estranhos \"Conquista da Cozinha\""
  },
  Task_133297_Name = {
    Text = "Alegre-se! Enfureça-se! Chore!"
  },
  Task_133302_Desc = {
    Text = "Íons Ativos Refinados chegam a 1000"
  },
  Task_133303_Desc = {
    Text = "Usar assistência 3 vezes"
  },
  Task_133304_Desc = {
    Text = "Íons Ativos Refinados chegam a 1000"
  },
  Task_133305_Desc = {
    Text = "Jogue um total de 300 cartas"
  },
  Task_133306_Desc = {
    Text = "Conclua 2 semanas de provas semanais"
  },
  Task_133307_Desc = {
    Text = "Conclua 2 semanas de provas semanais"
  },
  Task_133308_Desc = {
    Text = "Jogue um total de 300 cartas"
  },
  Task_133309_Desc = {
    Text = "Despertar 30 vezes"
  },
  Task_133310_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_133311_Desc = {
    Text = "Complete qualquer Missão Sazonal"
  },
  Task_133312_Desc = {
    Text = "Despertar 30 vezes"
  },
  Task_133313_Desc = {
    Text = "Conclua 15 Envios"
  },
  Task_133314_Desc = {
    Text = "Complete qualquer Missão Sazonal"
  },
  Task_133315_Desc = {
    Text = "Usar assistência 3 vezes"
  },
  Task_133316_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_133317_Desc = {
    Text = "Conclua 15 Envios"
  },
  Task_133940_Desc = {
    Text = "Dê um Elogio a um ex-aluno"
  },
  Task_133940_Name = {
    Text = "Curtir amigo"
  },
  Task_133941_Desc = {
    Text = "Gaste 180 menofim"
  },
  Task_133941_Name = {
    Text = "Consumir Energia"
  },
  Task_133943_Desc = {
    Text = "Jogue 50 cartas"
  },
  Task_133943_Name = {
    Text = "Treinamento diário"
  },
  Task_133944_Desc = {
    Text = "Executar 3 tarefas"
  },
  Task_133944_Name = {
    Text = "Realizar delegação"
  },
  Task_133945_Desc = {
    Text = "Conclua 50 Transcrições do pacto"
  },
  Task_133945_Name = {
    Text = "Transcrição do pacto"
  },
  Task_133946_Desc = {
    Text = "Concluir 1 vez a Existência Transcendental"
  },
  Task_133946_Name = {
    Text = "BOSS Semanal"
  },
  Task_133947_Desc = {
    Text = "Realize 20 Cerimônias de Despertar"
  },
  Task_133947_Name = {
    Text = "Comprar carta"
  },
  Task_133948_Desc = {
    Text = "Consuma 1500 Lingfétide"
  },
  Task_133948_Name = {
    Text = "Consumir Energia"
  },
  Task_133949_Desc = {
    Text = "Consuma 1.000.000 Cupons de ouro rosa"
  },
  Task_133949_Name = {
    Text = "Esbanjar dinheiro"
  },
  Task_134074_Desc = {
    Text = "Concluir o evento de investigação\"@1@2\""
  },
  Task_134074_Desc2 = {
    Text = "Concluir a Investigação de eventos \"Teatro do Destino\""
  },
  Task_134074_Name2 = {
    Text = "O Protagonista Predestinado"
  },
  Task_134075_Desc = {
    Text = "Concluir a Investigação de eventos \"Teatro do Destino\" Dificuldade Difícil"
  },
  Task_134075_Name = {
    Text = "O Protagonista Predestinado · Difícil"
  },
  Task_134095_Desc = {
    Text = "Ressoe 3 vezes no evento de investigação \"@1@2\""
  },
  Task_134095_Desc2 = {
    Text = "Resonância 3 vezes na Investigação de eventos \"Teatro do Destino\""
  },
  Task_134095_Name2 = {
    Text = "Eco da Obediência"
  },
  Task_134096_Desc = {
    Text = "Ressoe 10 vezes no evento de investigação \"@1@2\""
  },
  Task_134096_Desc2 = {
    Text = "Resonância 10 vezes na Investigação de eventos \"Teatro do Destino\""
  },
  Task_134096_Name2 = {
    Text = "Eco da Obediência IV"
  },
  Task_134097_Desc = {
    Text = "Ressoe 9 vezes no evento de investigação \"@1@2\""
  },
  Task_134097_Desc2 = {
    Text = "Resonância 9 vezes na Investigação de eventos \"Teatro do Destino\""
  },
  Task_134097_Name2 = {
    Text = "Eco da Obediência III"
  },
  Task_134098_Desc = {
    Text = "Ressoe 6 vezes no evento de investigação \"@1@2\""
  },
  Task_134098_Desc2 = {
    Text = "Resonância 6 vezes na Investigação de eventos \"Teatro do Destino\""
  },
  Task_134098_Name2 = {
    Text = "Eco da Obediência II"
  },
  Task_134099_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_134099_Name = {
    Text = "Aprovação perfeita"
  },
  Task_134121_Desc = {
    Text = "Caraboo atinge Desenvolvimento da personalidade 12"
  },
  Task_134122_Desc = {
    Text = "Caecus atinge Desenvolvimento da personalidade 12"
  },
  Task_134123_Desc = {
    Text = "Faros atinge Desenvolvimento da personalidade 12"
  },
  Task_134124_Desc = {
    Text = "Mouchette atinge Desenvolvimento da personalidade 12"
  },
  Task_134125_Desc = {
    Text = "Saya atinge Desenvolvimento da personalidade 12"
  },
  Task_134127_Desc = {
    Text = "Thais atinge Desenvolvimento da personalidade 12"
  },
  Task_134129_Desc = {
    Text = "Helot atinge Desenvolvimento da personalidade 12"
  },
  Task_134130_Desc = {
    Text = "Tawil atinge Desenvolvimento da personalidade 12"
  },
  Task_134131_Desc = {
    Text = "Pollux atinge Desenvolvimento da personalidade 12"
  },
  Task_134132_Desc = {
    Text = "24 atinge Desenvolvimento da personalidade 12"
  },
  Task_134134_Desc = {
    Text = "Uvhash atinge Desenvolvimento da personalidade 12"
  },
  Task_134135_Desc = {
    Text = "Senhora das Profundezas da Origem atinge Desenvolvimento da personalidade 12"
  },
  Task_134136_Desc = {
    Text = "Doll: Inferno atinge Desenvolvimento da personalidade 12"
  },
  Task_134137_Desc = {
    Text = "Pickman atinge Desenvolvimento da personalidade 12"
  },
  Task_134138_Desc = {
    Text = "Pandia atinge Desenvolvimento da personalidade 12"
  },
  Task_134140_Desc = {
    Text = "Horla atinge Desenvolvimento da personalidade 12"
  },
  Task_134141_Desc = {
    Text = "Xu atinge Desenvolvimento da personalidade 12"
  },
  Task_134142_Desc = {
    Text = "Tinct atinge Desenvolvimento da personalidade 12"
  },
  Task_134143_Desc = {
    Text = "Katie Gula atinge Desenvolvimento da personalidade 12"
  },
  Task_134144_Desc = {
    Text = "Leigh atinge Desenvolvimento da personalidade 12"
  },
  Task_134145_Desc = {
    Text = "Murphy atinge Desenvolvimento da personalidade 12"
  },
  Task_134146_Desc = {
    Text = "Doresain atinge Desenvolvimento da personalidade 12"
  },
  Task_134148_Desc = {
    Text = "Corposant atinge Desenvolvimento da personalidade 12"
  },
  Task_134149_Desc = {
    Text = "Lily atinge Desenvolvimento da personalidade 12"
  },
  Task_134150_Desc = {
    Text = "Helot: Catena atinge Desenvolvimento da personalidade 12"
  },
  Task_134151_Desc = {
    Text = "Winkle atinge Desenvolvimento da personalidade 12"
  },
  Task_134152_Desc = {
    Text = "Hameln atinge Desenvolvimento da personalidade 12"
  },
  Task_134153_Desc = {
    Text = "Ryker atinge Desenvolvimento da personalidade 12"
  },
  Task_134154_Desc = {
    Text = "Sanga atinge Desenvolvimento da personalidade 12"
  },
  Task_134155_Desc = {
    Text = "Casiah atinge Desenvolvimento da personalidade 12"
  },
  Task_134156_Desc = {
    Text = "Castor atinge Desenvolvimento da personalidade 12"
  },
  Task_134157_Desc = {
    Text = "Mosk atinge Desenvolvimento da personalidade 12"
  },
  Task_134158_Desc = {
    Text = "Faint atinge Desenvolvimento da personalidade 12"
  },
  Task_134159_Desc = {
    Text = "Nautila atinge Desenvolvimento da personalidade 12"
  },
  Task_134160_Desc = {
    Text = "Agrippa atinge Desenvolvimento da personalidade 12"
  },
  Task_134161_Desc = {
    Text = "Jenkin atinge Desenvolvimento da personalidade 12"
  },
  Task_134162_Desc = {
    Text = "Salvador atinge Desenvolvimento da personalidade 12"
  },
  Task_134163_Desc = {
    Text = "Arachne alcançou o desenvolvimento da personalidade 12"
  },
  Task_134164_Desc = {
    Text = "Daffodil atinge Desenvolvimento da personalidade 12"
  },
  Task_134165_Desc = {
    Text = "Celeste atinge Desenvolvimento da personalidade 12"
  },
  Task_134166_Desc = {
    Text = "Sorel atinge Desenvolvimento da personalidade 12"
  },
  Task_134167_Desc = {
    Text = "Goliath atinge Desenvolvimento da personalidade 12"
  },
  Task_134168_Desc = {
    Text = "Tulu atinge Desenvolvimento da personalidade 12"
  },
  Task_134169_Desc = {
    Text = "Clementine atinge Desenvolvimento da personalidade 12"
  },
  Task_134170_Desc = {
    Text = "Karen atinge Desenvolvimento da personalidade 12"
  },
  Task_134171_Desc = {
    Text = "Nymphaea atinge Desenvolvimento da personalidade 12"
  },
  Task_134172_Desc = {
    Text = "Wanda atinge Desenvolvimento da personalidade 12"
  },
  Task_134173_Desc = {
    Text = "Liz atinge Desenvolvimento da personalidade 12"
  },
  Task_134174_Desc = {
    Text = "Alva atinge Desenvolvimento da personalidade 12"
  },
  Task_134175_Desc = {
    Text = "Miryam atinge Desenvolvimento da personalidade 12"
  },
  Task_134394_Desc = {
    Text = "Login acumulado 6 dias"
  },
  Task_134395_Desc = {
    Text = "Login acumulado 10 dias"
  },
  Task_134396_Desc = {
    Text = "Login acumulado 16 dias"
  },
  Task_134397_Desc = {
    Text = "Login acumulado 7 dias"
  },
  Task_134398_Desc = {
    Text = "Login acumulado 15 dias"
  },
  Task_134399_Desc = {
    Text = "Login acumulado 9 dias"
  },
  Task_134400_Desc = {
    Text = "Login acumulado 4 dias"
  },
  Task_134401_Desc = {
    Text = "Login acumulado 14 dias"
  },
  Task_134402_Desc = {
    Text = "Login acumulado 5 dias"
  },
  Task_134403_Desc = {
    Text = "Login acumulado 11 dias"
  },
  Task_134404_Desc = {
    Text = "Login acumulado 13 dias"
  },
  Task_134405_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_134406_Desc = {
    Text = "Login acumulado 2 dias"
  },
  Task_134407_Desc = {
    Text = "Login acumulado 3 dias"
  },
  Task_134408_Desc = {
    Text = "Login acumulado 8 dias"
  },
  Task_134409_Desc = {
    Text = "Login acumulado 12 dias"
  },
  Task_135038_Desc = {
    Text = "Login no jogo"
  },
  Task_135038_Name = {
    Text = "Login no jogo"
  },
  Task_137649_Desc = {
    Text = "Jogue 150 cartas nesta temporada"
  },
  Task_137650_Desc = {
    Text = "Jogue 150 cartas nesta temporada"
  },
  Task_138583_Desc = {
    Text = "Despertar 30 vezes"
  },
  Task_138584_Desc = {
    Text = "Complete qualquer Missão Sazonal"
  },
  Task_138585_Desc = {
    Text = "Jogue um total de 300 cartas"
  },
  Task_138586_Desc = {
    Text = "Usar assistência 3 vezes"
  },
  Task_138587_Desc = {
    Text = "Conclua 2 semanas de provas semanais"
  },
  Task_138588_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_138589_Desc = {
    Text = "Despertar 30 vezes"
  },
  Task_138590_Desc = {
    Text = "Conclua 15 Envios"
  },
  Task_138591_Desc = {
    Text = "Jogue um total de 300 cartas"
  },
  Task_138592_Desc = {
    Text = "Usar assistência 3 vezes"
  },
  Task_138593_Desc = {
    Text = "Íons Ativos Refinados chegam a 1000"
  },
  Task_138594_Desc = {
    Text = "Íons Ativos Refinados chegam a 1000"
  },
  Task_138595_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_138596_Desc = {
    Text = "Complete qualquer Missão Sazonal"
  },
  Task_138597_Desc = {
    Text = "Conclua 15 Envios"
  },
  Task_138598_Desc = {
    Text = "Conclua 2 semanas de provas semanais"
  },
  Task_138762_Desc = {
    Text = "Após receber \"Elegia que Transcende o Destino\", derrote Nefréia, a \"Rede da Traição\"."
  },
  Task_138762_Name = {
    Text = "Protagonista do Destino · Oculto"
  },
  Task_139118_Desc = {
    Text = "Concluir \"Conexão multidimensional – Sementes esquecidas de amor\""
  },
  Task_139119_Desc = {
    Text = "Concluir todas as tarefas acima"
  },
  Task_139121_Desc = {
    Text = "Despertar 1000 vezes"
  },
  Task_139123_Desc = {
    Text = "Despertar 250 vezes"
  },
  Task_139124_Desc = {
    Text = "Conectar-se por 1 dia"
  },
  Task_139125_Desc = {
    Text = "Concluir \"Operação de Investigação – Capítulo Esquecido – Capítulo 4\" Modo Normal"
  },
  Task_139126_Desc = {
    Text = "Despertar 500 vezes"
  },
  Task_139127_Desc = {
    Text = "Despertar 100 vezes"
  },
  Task_139600_Desc = {
    Text = "Capture 1000000 vezes no total"
  },
  Task_139614_Desc = {
    Text = "Capture 500000 vezes no total"
  },
  Task_139618_Desc = {
    Text = "Capturar 50 vezes no total"
  },
  Task_139619_Desc = {
    Text = "Capture 1000000 vezes no total"
  },
  Task_139626_Desc = {
    Text = "Capture 300000 vezes no total"
  },
  Task_139629_Desc = {
    Text = "Capture 700000 vezes no total"
  },
  Task_139646_Desc = {
    Text = "Registro de Captura do Campus"
  },
  Task_139649_Desc = {
    Text = "Capture 100000 vezes no total"
  },
  Task_139651_Desc = {
    Text = "Registro de Captura Pessoal"
  },
  Task_139652_Desc = {
    Text = "Capture 100 vezes no total"
  },
  Task_140087_Desc = {
    Text = "Concluir \"O Maior Gato\" 1 vez"
  },
  Task_140088_Desc = {
    Text = "Concluir \"Corrida do Ouro Negro\" 1 vez"
  },
  Task_140089_Desc = {
    Text = "Concluir \"Resistência à Prisão\" 10 vezes"
  },
  Task_140090_Desc = {
    Text = "Concluir \"Traga-os Todos!\" 5 vezes"
  },
  Task_140091_Desc = {
    Text = "Concluir \"Retorno com carga completa\" 5 vezes"
  },
  Task_140092_Desc = {
    Text = "Concluir \"Resistência à Prisão\" 1 vez"
  },
  Task_140093_Desc = {
    Text = "Concluir \"O Maior Gato\" 10 vezes"
  },
  Task_140094_Desc = {
    Text = "Concluir \"Primeiro Balde de Prata\" 5 vezes"
  },
  Task_140095_Desc = {
    Text = "Concluir \"Corrida do Ouro Negro\" 5 vezes"
  },
  Task_140096_Desc = {
    Text = "Concluir \"Primeiro Balde de Prata\" 1 vez"
  },
  Task_140097_Desc = {
    Text = "Concluir \"Retorno com carga completa\" 10 vezes"
  },
  Task_140098_Desc = {
    Text = "Concluir \"Resistência à Prisão\" 5 vezes"
  },
  Task_140099_Desc = {
    Text = "Concluir \"O Maior Gato\" 5 vezes"
  },
  Task_140100_Desc = {
    Text = "Concluir \"Retorno com carga completa\" 1 vez"
  },
  Task_140101_Desc = {
    Text = "Concluir \"Traga-os Todos!\" 10 vezes"
  },
  Task_140102_Desc = {
    Text = "Concluir \"faça de novo\" 1 vez"
  },
  Task_140103_Desc = {
    Text = "Concluir \"faça de novo\" 10 vezes"
  },
  Task_140104_Desc = {
    Text = "Concluir \"Primeiro Balde de Prata\" 10 vezes"
  },
  Task_140105_Desc = {
    Text = "Concluir \"Traga-os Todos!\" 1 vez"
  },
  Task_140106_Desc = {
    Text = "Concluir \"Corrida do Ouro Negro\" 10 vezes"
  },
  Task_140107_Desc = {
    Text = "Concluir \"faça de novo\" 5 vezes"
  },
  Task_140114_Desc = {
    Text = "Concluir \"Conexão multidimensional – Sementes esquecidas de amor\""
  },
  Task_140115_Desc = {
    Text = "Concluir todas as tarefas acima"
  },
  Task_140116_Desc = {
    Text = "Conectar-se por 1 dia"
  },
  Task_140117_Desc = {
    Text = "Concluir \"Operação de Investigação – Capítulo Esquecido – Capítulo 4\" Modo Normal"
  },
  Task_140189_Desc = {
    Text = "Extrair um total de 5000 primordial de prata"
  },
  Task_140190_Desc = {
    Text = "Extrair um total de 20000 primordial de prata"
  },
  Task_140191_Desc = {
    Text = "Extrair um total de 10000 primordial de prata"
  },
  Task_140192_Desc = {
    Text = "Extrair um total de 30000 primordial de prata"
  },
  Task_140306_Desc = {
    Text = "Concluir Conexão multidimensional \"Sementes esquecidas de amor\" na Dificuldade difícil"
  },
  Task_140306_Name = {
    Text = "O Destino do Errante · Dificuldade"
  },
  Task_140307_Desc = {
    Text = "Concluir Conexão multidimensional \"Sementes esquecidas de amor\""
  },
  Task_140307_Name = {
    Text = "O Destino do Errante"
  },
  Task_140463_Desc = {
    Text = "Jogue um total de 200 cartas"
  },
  Task_140464_Desc = {
    Text = "Completar 20 envios"
  },
  Task_140465_Desc = {
    Text = "Login acumulado de 1 dia"
  },
  Task_140466_Desc = {
    Text = "Íons Ativos Refinados chegam a 1000"
  },
  Task_140467_Desc = {
    Text = "Concluir todas as tarefas acima"
  },
  Task_140468_Desc = {
    Text = "Complete qualquer Missão Sazonal"
  },
  Task_141311_Desc = {
    Text = "Concluir a Navegação na consciência \"Ebwynnos Evermore\""
  },
  Task_141312_Desc = {
    Text = "Taxa de Sincronização de Pontos atingir nível 10"
  },
  Task_141313_Desc = {
    Text = "Vencer 1 vez em \"A Grande Caçada da Casa\" usando o Corpo Desperto do Ultra Domínio"
  },
  Task_141314_Desc = {
    Text = "Concluir \"Floresta Sombria\" na dificuldade de loucura"
  },
  Task_141315_Desc = {
    Text = "Concluir \"Hidromel e Mirra\" em qualquer dificuldade"
  },
  Task_141316_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_141317_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_141318_Desc = {
    Text = "Concluir \"Solilóquio\" em qualquer dificuldade"
  },
  Task_141319_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_141320_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_141321_Desc = {
    Text = "Vencer 2 vezes em \"A Grande Caçada da Casa\" usando o Corpo Desperto do Domínio da Carne e Sangue"
  },
  Task_141322_Desc = {
    Text = "Vencer 2 vezes em \"A Grande Caçada da Casa\" usando o Corpo Desperto do Domínio do Caos"
  },
  Task_141323_Desc = {
    Text = "Vencer 1 vez em \"A Grande Caçada da Casa\" usando o Corpo Desperto do Domínio do Mar Profundo"
  },
  Task_141324_Desc = {
    Text = "A Grande Caçada da Casa·Domínio"
  },
  Task_141325_Desc = {
    Text = "Concluir \"O Assobio\" na dificuldade de loucura"
  },
  Task_141326_Desc = {
    Text = "Concluir \"Jogo do Predador\" em qualquer dificuldade"
  },
  Task_141327_Desc = {
    Text = "Concluir \"Hidromel e Mirra\" em qualquer dificuldade"
  },
  Task_141328_Desc = {
    Text = "Concluir \"Floresta Sombria\" em qualquer dificuldade"
  },
  Task_141329_Desc = {
    Text = "A Grande Caçada da Casa·Loucura"
  },
  Task_141330_Desc = {
    Text = "Concluir \"Dualismo\" na dificuldade de loucura"
  },
  Task_141331_Desc = {
    Text = "Concluir \"Floresta Sombria\" em qualquer dificuldade"
  },
  Task_141332_Desc = {
    Text = "Concluir \"Hidromel e Mirra\" na dificuldade de loucura"
  },
  Task_141333_Desc = {
    Text = "Concluir \"Solilóquio\" na dificuldade de loucura"
  },
  Task_141335_Desc = {
    Text = "Concluir \"Costela e Cartilagem\" em qualquer dificuldade"
  },
  Task_141336_Desc = {
    Text = "Concluir \"Dualismo\" em qualquer dificuldade"
  },
  Task_141337_Desc = {
    Text = "Completar todas as Conquistas de \"A Grande Caçada da Casa·Concluir\""
  },
  Task_141338_Desc = {
    Text = "Obter Despertar Espiritual 6 ao adquirir Pontos"
  },
  Task_141338_Name = {
    Text = "Obter Despertar Espiritual 6 ao adquirir Pontos"
  },
  Task_141338_UnlockCondDesc = {
    Text = "Evento@Evento do Pacote de Despertar Espiritual 2 do Corpo Desperto Pontos"
  },
  Task_141339_Desc = {
    Text = "Concluir \"Costela e Cartilagem\" em qualquer dificuldade"
  },
  Task_141340_Desc = {
    Text = "Concluir \"Dualismo\" em qualquer dificuldade"
  },
  Task_141341_Desc = {
    Text = "A Grande Caçada da Casa·Concluir"
  },
  Task_141342_Desc = {
    Text = "Vencer 2 vezes em \"A Grande Caçada da Casa\" usando o Corpo Desperto do Domínio do Mar Profundo"
  },
  Task_141343_Desc = {
    Text = "Concluir \"O Assobio\" em qualquer dificuldade"
  },
  Task_141344_Desc = {
    Text = "Concluir \"Solilóquio\" em qualquer dificuldade"
  },
  Task_141345_Desc = {
    Text = "Vencer 2 vezes em \"A Grande Caçada da Casa\" usando o Corpo Desperto do Ultra Domínio"
  },
  Task_141346_Desc = {
    Text = "Vencer 1 vez em \"A Grande Caçada da Casa\" usando o Corpo Desperto do Domínio do Caos"
  },
  Task_141347_Desc = {
    Text = "Concluir \"Jogo do Predador\" na dificuldade de loucura"
  },
  Task_141348_Desc = {
    Text = "Concluir \"O Assobio\" em qualquer dificuldade"
  },
  Task_141349_Desc = {
    Text = "Vencer 1 vez em \"A Grande Caçada da Casa\" usando o Corpo Desperto do Domínio da Carne e Sangue"
  },
  Task_141350_Desc = {
    Text = "Pontos atingir Desenvolvimento da personalidade 12"
  },
  Task_141351_Desc = {
    Text = "Obter Despertar Espiritual 2 ao adquirir Pontos"
  },
  Task_141351_Name = {
    Text = "Obter Despertar Espiritual 2 ao adquirir Pontos"
  },
  Task_141351_UnlockCondDesc = {
    Text = "Evento@Evento do Pacote de Despertar Espiritual 2 do Corpo Desperto Pontos"
  },
  Task_141352_Desc = {
    Text = "Concluir \"Jogo do Predador\" em qualquer dificuldade"
  },
  Task_141353_Desc = {
    Text = "Concluir \"Costela e Cartilagem\" na dificuldade de loucura"
  },
  Task_141511_Desc = {
    Text = "Jogue um total de 300 cartas"
  },
  Task_141512_Desc = {
    Text = "Complete qualquer Missão Sazonal"
  },
  Task_141513_Desc = {
    Text = "Usar assistência 3 vezes"
  },
  Task_141514_Desc = {
    Text = "Conclua 15 Envios"
  },
  Task_141515_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_141516_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_141517_Desc = {
    Text = "Despertar 30 vezes"
  },
  Task_141518_Desc = {
    Text = "Complete qualquer Missão Sazonal"
  },
  Task_141519_Desc = {
    Text = "Usar assistência 3 vezes"
  },
  Task_141520_Desc = {
    Text = "Íons Ativos Refinados chegam a 1000"
  },
  Task_141521_Desc = {
    Text = "Conclua 2 semanas de provas semanais"
  },
  Task_141522_Desc = {
    Text = "Jogue um total de 300 cartas"
  },
  Task_141523_Desc = {
    Text = "Conclua 2 semanas de provas semanais"
  },
  Task_141524_Desc = {
    Text = "Despertar 30 vezes"
  },
  Task_141525_Desc = {
    Text = "Íons Ativos Refinados chegam a 1000"
  },
  Task_141526_Desc = {
    Text = "Conclua 15 Envios"
  },
  Task_141799_Desc = {
    Text = "Com Corpos de despertar nas profundezas, vença duas vezes em \"Tesouros de Umapati\""
  },
  Task_141800_Desc = {
    Text = "Com Corpos de Despertar Hiperdimensional, vença duas vezes em \"Tesouros de Umapati\""
  },
  Task_141801_Desc = {
    Text = "Concluir \"Fio\" em qualquer dificuldade"
  },
  Task_141802_Desc = {
    Text = "Com Corpos Despertos de Carne e Sangue, vença duas vezes em \"Tesouros de Umapati\""
  },
  Task_141803_Desc = {
    Text = "Complete todas as conquistas de \"Tesouros de Umapati: Concluir\""
  },
  Task_141804_Desc = {
    Text = "Com Corpos de despertar do caos, vença uma vez em \"Tesouros de Umapati\""
  },
  Task_141805_Desc = {
    Text = "Concluir \"Maçã\" em qualquer dificuldade"
  },
  Task_141806_Desc = {
    Text = "Concluir \"Espelho\" em qualquer dificuldade"
  },
  Task_141807_Desc = {
    Text = "Concluir \"Chave\" em qualquer dificuldade"
  },
  Task_141808_Desc = {
    Text = "Concluir no nível de loucura \"Espelho\""
  },
  Task_141809_Desc = {
    Text = "Concluir \"Coroa\" na dificuldade de loucura"
  },
  Task_141810_Desc = {
    Text = "Concluir \"Pena\" em qualquer dificuldade"
  },
  Task_141811_Desc = {
    Text = "Concluir \"Olhos\" em qualquer dificuldade"
  },
  Task_141812_Desc = {
    Text = "Concluir \"Fio\" na dificuldade de loucura"
  },
  Task_141813_Desc = {
    Text = "Concluir \"Maçã\" na dificuldade de loucura"
  },
  Task_141814_Desc = {
    Text = "Concluir \"Coroa\" em qualquer dificuldade"
  },
  Task_141815_Desc = {
    Text = "Com Corpos Despertos de Carne e Sangue, vença uma vez em \"Tesouros de Umapati\""
  },
  Task_141816_Desc = {
    Text = "Concluir \"Espelho\" em qualquer dificuldade"
  },
  Task_141817_Desc = {
    Text = "Concluir \"Pena\" na dificuldade de loucura"
  },
  Task_141818_Desc = {
    Text = "Concluir \"Pena\" em qualquer dificuldade"
  },
  Task_141819_Desc = {
    Text = "Tesouros de Umapati: Loucura"
  },
  Task_141820_Desc = {
    Text = "Tesouros de Umapati: Domínio"
  },
  Task_141821_Desc = {
    Text = "Concluir \"Olhos\" em qualquer dificuldade"
  },
  Task_141822_Desc = {
    Text = "Concluir \"Fio\" em qualquer dificuldade"
  },
  Task_141823_Desc = {
    Text = "Concluir \"Chave\" em qualquer dificuldade"
  },
  Task_141824_Desc = {
    Text = "Tesouros de Umapati: Concluir"
  },
  Task_141825_Desc = {
    Text = "Concluir \"Maçã\" em qualquer dificuldade"
  },
  Task_141826_Desc = {
    Text = "Com Corpos de Despertar Hiperdimensional, vença uma vez em \"Tesouros de Umapati\""
  },
  Task_141827_Desc = {
    Text = "Com Corpos de despertar nas profundezas, vença uma vez em \"Tesouros de Umapati\""
  },
  Task_141828_Desc = {
    Text = "Concluir \"Olhos\" na dificuldade de loucura"
  },
  Task_141829_Desc = {
    Text = "Com Corpos de despertar do caos, vença duas vezes em \"Tesouros de Umapati\""
  },
  Task_141830_Desc = {
    Text = "Concluir \"Chave\" na dificuldade de loucura"
  },
  Task_141831_Desc = {
    Text = "Concluir \"Coroa\" em qualquer dificuldade"
  },
  Task_141899_Desc = {
    Text = "Vincule um número de telefone ou e-mail em \"Central do Usuário - Completar Perfil\""
  },
  Task_143320_Desc = {
    Text = "Completar a Navegação na consciência \"Ebwynnos Evermore\" na Dificuldade: Difícil"
  },
  Task_143320_Name = {
    Text = "Uma Fresca Noite de Verão · Dificuldade"
  },
  Task_143321_Desc = {
    Text = "Completar a Navegação na consciência \"Ebwynnos Evermore\""
  },
  Task_143321_Name = {
    Text = "Uma Fresca Noite de Verão"
  },
  Task_143588_Desc = {
    Text = "Ficar em seu abraço..."
  },
  Task_143588_Name = {
    Text = "Ficar em seu abraço..."
  },
  Task_143589_Desc = {Text = "Ficar..."},
  Task_143589_Name = {Text = "Ficar..."},
  Task_143590_Desc = {
    Text = "Ficar em Ebwynnos"
  },
  Task_143590_Name = {
    Text = "Ficar em Ebwynnos"
  },
  Task_144311_Desc = {
    Text = "Obtenha 250/500/750/1000 pts quando 1/2/3/4 Corpos Despertos com Reforço semanal forem mobilizados. (Atualmente: {s1})"
  },
  Task_144311_Name = {
    Text = "Invocação do Abismo<size=20><color=#747474>Ao mobilizar 1/2/3/4 Corpos Despertos com Reforço, ganhe 250 / 500 / 750 / 1000 pontos </color></size>"
  },
  Task_144312_Desc = {
    Text = "Concluir Navegação na consciência \"Texto temporário\""
  },
  Task_144313_Desc = {
    Text = "Jornada em Busca do Santo Graal · Conclusão"
  },
  Task_144314_Desc = {
    Text = "Completar o nível de dificuldade \"Loucura\" de\"Texto temporário\""
  },
  Task_144316_Desc = {
    Text = "Completar o nível de dificuldade \"Loucura\" de\"Texto temporário\""
  },
  Task_144317_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_144318_Desc = {
    Text = "Jornada em Busca do Santo Graal · Domínio"
  },
  Task_144319_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_144321_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_144322_Desc = {
    Text = "Completar o nível de dificuldade \"Loucura\" de\"Texto temporário\""
  },
  Task_144323_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_144325_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_144326_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_144328_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_144329_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_144330_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_144331_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_144333_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_144334_Desc = {
    Text = "Completar o nível de dificuldade \"Loucura\" de\"Texto temporário\""
  },
  Task_144335_Desc = {
    Text = "Completar o nível de dificuldade \"Loucura\" de\"Texto temporário\""
  },
  Task_144337_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_144338_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_144339_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_144343_Desc = {
    Text = "Jornada em Busca do Santo Graal · Loucura"
  },
  Task_144344_Desc = {
    Text = "Completar o nível de dificuldade \"Loucura\" de\"Texto temporário\""
  },
  Task_144345_Desc = {
    Text = "Completar o nível de dificuldade \"Loucura\" de\"Texto temporário\""
  },
  Task_144360_Desc = {
    Text = "Jogue um total de 300 cartas"
  },
  Task_144361_Desc = {
    Text = "Complete qualquer Missão Sazonal"
  },
  Task_144362_Desc = {
    Text = "Conclua 2 semanas de provas semanais"
  },
  Task_144363_Desc = {
    Text = "Conclua 15 Envios"
  },
  Task_144364_Desc = {
    Text = "Íons Ativos Refinados chegam a 1000"
  },
  Task_144365_Desc = {
    Text = "Despertar 30 vezes"
  },
  Task_144366_Desc = {
    Text = "Conclua 2 semanas de provas semanais"
  },
  Task_144367_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_144368_Desc = {
    Text = "Complete qualquer Missão Sazonal"
  },
  Task_144369_Desc = {
    Text = "Conclua 15 Envios"
  },
  Task_144370_Desc = {
    Text = "Jogue um total de 300 cartas"
  },
  Task_144371_Desc = {
    Text = "Íons Ativos Refinados chegam a 1000"
  },
  Task_144372_Desc = {
    Text = "Despertar 30 vezes"
  },
  Task_144373_Desc = {
    Text = "Usar assistência 3 vezes"
  },
  Task_144374_Desc = {
    Text = "Usar assistência 3 vezes"
  },
  Task_144375_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_145388_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_145389_Desc = {
    Text = "Com Corpos Despertos do Domínio do Mar Profundo, vencer duas vezes em \"Ganância e Sede de Sangue\""
  },
  Task_145390_Desc = {
    Text = "Conclua \"A Oferenda\" em qualquer dificuldade"
  },
  Task_145392_Desc = {
    Text = "Ganância e Sede de Sangue: Concluir"
  },
  Task_145393_Desc = {
    Text = "Concluir \"Salão do Massacre\" na dificuldade de loucura"
  },
  Task_145394_Desc = {
    Text = "Concluir \"Coroa do Desejo\" em qualquer dificuldade"
  },
  Task_145395_Desc = {
    Text = "Concluir a Navegação na consciência \"Until the Whale Sky Falls\""
  },
  Task_145396_Desc = {
    Text = "Despertar Espiritual 6 ao obter Lotan: Cetarcon"
  },
  Task_145396_Name = {
    Text = "Despertar Espiritual 6 ao obter Lotan: Cetarcon"
  },
  Task_145396_UnlockCondDesc = {
    Text = "Evento @ Corpo Desperto Lotan: Cetarcon Pacote de Despertar Espiritual 2 Evento"
  },
  Task_145397_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_145398_Desc = {
    Text = "A Taxa de Sincronização de Lotan: Cetarcon atinge o Nível 10"
  },
  Task_145399_Desc = {
    Text = "Ganância e Sede de Sangue: Domínio"
  },
  Task_145400_Desc = {
    Text = "Conclua \"Fera Enjaulada\" em qualquer dificuldade"
  },
  Task_145401_Desc = {
    Text = "Conclua \"Salão do Massacre\" em qualquer dificuldade"
  },
  Task_145402_Desc = {
    Text = "Conclua \"Fera Enjaulada\" em qualquer dificuldade"
  },
  Task_145403_Desc = {
    Text = "Concluir \"Fera Enjaulada\" na dificuldade de loucura"
  },
  Task_145404_Desc = {
    Text = "Com Corpos Despertos do Ultra Domínio, vencer uma vez em \"Ganância e Sede de Sangue\""
  },
  Task_145405_Desc = {
    Text = "Com Corpos Despertos do Domínio do Caos, vencer duas vezes em \"Ganância e Sede de Sangue\""
  },
  Task_145406_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_145408_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_145409_Desc = {
    Text = "Concluir \"Coroa do Desejo\" em qualquer dificuldade"
  },
  Task_145410_Desc = {
    Text = "Completar todas as conquistas de \"Ganância e Sede de Sangue·Concluir\""
  },
  Task_145411_Desc = {
    Text = "Com Corpos Despertos de Carne e Sangue, vencer uma vez em \"Ganância e Sede de Sangue\""
  },
  Task_145412_Desc = {
    Text = "Com Corpos Despertos de Carne e Sangue, vencer duas vezes em \"Ganância e Sede de Sangue\""
  },
  Task_145413_Desc = {
    Text = "Conclua \"A Oferenda\" em qualquer dificuldade"
  },
  Task_145414_Desc = {
    Text = "Despertar Espiritual 2 ao obter Lotan: Cetarcon"
  },
  Task_145414_Name = {
    Text = "Despertar Espiritual 2 ao obter Lotan: Cetarcon"
  },
  Task_145414_UnlockCondDesc = {
    Text = "Evento @ Corpo Desperto Lotan: Cetarcon Pacote de Despertar Espiritual 2 Evento"
  },
  Task_145415_Desc = {
    Text = "Com Corpos Despertos do Domínio do Caos, vencer uma vez em \"Ganância e Sede de Sangue\""
  },
  Task_145416_Desc = {
    Text = "Com Corpos Despertos do Ultra Domínio, vencer duas vezes em \"Ganância e Sede de Sangue\""
  },
  Task_145417_Desc = {
    Text = "Concluir \"A Oferenda\" na dificuldade de loucura"
  },
  Task_145418_Desc = {
    Text = "Ganância e Sede de Sangue: Loucura"
  },
  Task_145419_Desc = {
    Text = "Concluir \"O Espelho Vazio\" na dificuldade de loucura"
  },
  Task_145420_Desc = {
    Text = "Conclua \"O Espelho Vazio\" em qualquer dificuldade"
  },
  Task_145421_Desc = {
    Text = "Concluir \"Coroa do Desejo\" na dificuldade de loucura"
  },
  Task_145423_Desc = {
    Text = "Com Corpos Despertos do Domínio do Mar Profundo, vencer uma vez em \"Ganância e Sede de Sangue\""
  },
  Task_145424_Desc = {
    Text = "Conclua \"O Espelho Vazio\" em qualquer dificuldade"
  },
  Task_145425_Desc = {
    Text = "Lotan: Cetarcon atinge o Desenvolvimento da personalidade 12"
  },
  Task_145426_Desc = {
    Text = "Conclua \"Salão do Massacre\" em qualquer dificuldade"
  },
  Task_145479_Desc = {
    Text = "Completar a Navegação na consciência \"Até a Queda do Cetus\""
  },
  Task_145479_Name = {
    Text = "Eu Sou a Tempestade"
  },
  Task_145578_Desc = {
    Text = "Miríade de Desejos: Limitado Exclusivo"
  },
  Task_146542_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_146543_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_146544_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_146545_Desc = {
    Text = "Concluir Capítulo das Estrelas 6-9"
  },
  Task_146546_Desc = {
    Text = "Conclua a Operação de investigação da Parte 2, Capítulo 6 \"Quando a Montanha Festeja\" na dificuldade Difícil"
  },
  Task_146547_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_146548_Desc = {
    Text = "Conclua a Operação de investigação da Parte 2, Capítulo 6 \"Quando a Montanha Festeja\" na dificuldade Difícil"
  },
  Task_146549_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_146550_Desc = {
    Text = "Concluir Capítulo das Estrelas 6-9"
  },
  Task_146552_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_146553_Desc = {
    Text = "Conclua a Operação de investigação da Parte 2, Capítulo 6 \"Quando a Montanha Festeja\""
  },
  Task_146554_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_146555_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_146556_Desc = {
    Text = "Concluir Capítulo das Estrelas 6-5: Dificuldade"
  },
  Task_146557_Desc = {
    Text = "Concluir Capítulo das Estrelas 6-5: Dificuldade"
  },
  Task_146558_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_146559_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_146560_Desc = {
    Text = "Conclua a Operação de investigação da Parte 2, Capítulo 6 \"Quando a Montanha Festeja\""
  },
  Task_147442_Desc = {
    Text = "Use o despertador do Domínio da Carne duas vezes em \"Texto Temporário\""
  },
  Task_147443_Desc = {
    Text = "Taxa de Sincronização de Tinct: Vespera atinge o Nível 10"
  },
  Task_147444_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer em \"Texto Temporário\" uma vez"
  },
  Task_147450_Desc = {
    Text = "Concluir Navegação na consciência \"Texto temporário\""
  },
  Task_147451_Desc = {
    Text = "Use um despertador do Ultra Domínio em \"Texto Temporário\" uma vez"
  },
  Task_147452_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer 1 vez em \"Texto Temporário\""
  },
  Task_147453_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer em \"Texto Temporário\" duas vezes"
  },
  Task_147454_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer em \"Texto Temporário\" uma vez"
  },
  Task_147456_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_147458_Desc = {
    Text = "Despertar Espiritual 2 ao obter Tinct: Vespera"
  },
  Task_147458_Name = {
    Text = "Despertar Espiritual 2 ao obter Tinct: Vespera"
  },
  Task_147458_UnlockCondDesc = {
    Text = "Atividade@Pacote de Despertar Espiritual do Corpo Desperto Tinct: Vespera 2 Atividade"
  },
  Task_147461_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_147465_Desc = {
    Text = "Despertar Espiritual 6 ao obter Tinct: Vespera"
  },
  Task_147465_Name = {
    Text = "Despertar Espiritual 6 ao obter Tinct: Vespera"
  },
  Task_147465_UnlockCondDesc = {
    Text = "Atividade@Pacote de Despertar Espiritual do Corpo Desperto Tinct: Vespera 2 Atividade"
  },
  Task_147471_Desc = {
    Text = "Tinct: Vespera atinge aprofundar de Personalidade 12"
  },
  Task_147472_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_147474_Desc = {
    Text = "Use um despertador do Domínio do Caos em \"Texto Temporário\" duas vezes"
  },
  Task_147475_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_147476_Desc = {
    Text = "Completar todas as conquistas de \"Texto Temporário · Finalizar\""
  },
  Task_147483_Desc = {
    Text = "Use o despertador do Ultra Domínio para vencer duas vezes em \"Texto Temporário\""
  },
  Task_147552_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_147553_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_147554_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_147555_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_147556_Desc = {
    Text = "Completar o nível de dificuldade \"Loucura\" de\"Texto temporário\""
  },
  Task_147557_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_147558_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_147559_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_147560_Desc = {
    Text = "Completar o nível de dificuldade \"Loucura\" de\"Texto temporário\""
  },
  Task_147561_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_147562_Desc = {
    Text = "Completar o nível de dificuldade \"Loucura\" de\"Texto temporário\""
  },
  Task_147563_Desc = {
    Text = "Texto Temporário·Loucura"
  },
  Task_147564_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_147565_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_147566_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_147567_Desc = {
    Text = "Completar o nível de dificuldade \"Loucura\" de\"Texto temporário\""
  },
  Task_147568_Desc = {
    Text = "Completar o nível de dificuldade \"Loucura\" de\"Texto temporário\""
  },
  Task_147569_Desc = {
    Text = "Texto Temporário·Domínio"
  },
  Task_147570_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_147571_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_147572_Desc = {
    Text = "Completar o nível de dificuldade \"Loucura\" de\"Texto temporário\""
  },
  Task_147573_Desc = {
    Text = "Completar o nível de dificuldade \"Loucura\" de\"Texto temporário\""
  },
  Task_147574_Desc = {
    Text = "Texto Temporário·Concluir"
  },
  Task_147575_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_147676_Desc = {
    Text = "Aumente o Nível do Guardião do segredo pela primeira vez"
  },
  Task_147676_Name = {
    Text = "A Primeira Lição"
  },
  Task_147677_Desc = {
    Text = "Aumente o Nível do Corpo Desperto pela primeira vez"
  },
  Task_147677_Name = {
    Text = "Espíritos Tomam Forma"
  },
  Task_147678_Desc = {
    Text = "Concluir a Investigação de eventos \"Dia de Matrícula\""
  },
  Task_147678_Name = {
    Text = "Uma Longa Noite pela Frente"
  },
  Task_147679_Desc = {
    Text = "Desperte pela primeira vez"
  },
  Task_147679_Name = {Text = "Do Além"},
  Task_147895_Desc = {
    Text = "Conclua a Trama Principal \"Quando a Montanha Festeja\" no Modo Difícil"
  },
  Task_147895_Name = {
    Text = "Repouso a 8.840 Metros: Dificuldade"
  },
  Task_147902_Desc = {
    Text = "Ressoe 9 vezes no evento de investigação \"@1@2\""
  },
  Task_147902_Desc2 = {
    Text = "Ressoe 9 vezes na Trama Principal \"Quando a Montanha Festeja\""
  },
  Task_147902_Name2 = {
    Text = "Rito Sétuplo dos Ingênuos IV"
  },
  Task_147905_Desc = {
    Text = "Ressoe 3 vezes no evento de investigação \"@1@2\""
  },
  Task_147905_Desc2 = {
    Text = "Ressoe 3 vezes na Trama Principal \"Quando a Montanha Festeja\""
  },
  Task_147905_Name2 = {
    Text = "Rito Sétuplo dos Ingênuos"
  },
  Task_147906_Desc = {
    Text = "Ressoe 7 vezes no evento de investigação \"@1@2\""
  },
  Task_147906_Desc2 = {
    Text = "Ressoar 9 vezes na Trama Principal \"Quando a Montanha Festeja\""
  },
  Task_147906_Name2 = {
    Text = "Rito Sétuplo dos Ingênuos III"
  },
  Task_147907_Desc = {
    Text = "Ressoar 5 vezes na Investigação de eventos \"@1@2\""
  },
  Task_147907_Desc2 = {
    Text = "Ressoar 6 vezes na Trama Principal \"Quando a Montanha Festeja\""
  },
  Task_147907_Name2 = {
    Text = "Rito Sétuplo dos Ingênuos II"
  },
  Task_147908_Desc = {
    Text = "Concluir o evento de investigação\"@1@2\""
  },
  Task_147908_Desc2 = {
    Text = "Conclua a Trama Principal \"Quando a Montanha Festeja\""
  },
  Task_147908_Name2 = {
    Text = "Repouso a 8.840 Metros"
  },
  Task_148121_Desc = {
    Text = "Conclua 15 Envios"
  },
  Task_148122_Desc = {
    Text = "Conclua 2 semanas de provas semanais"
  },
  Task_148123_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_148124_Desc = {
    Text = "Despertar 30 vezes"
  },
  Task_148125_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_148126_Desc = {
    Text = "Complete qualquer Missão Sazonal"
  },
  Task_148127_Desc = {
    Text = "Complete qualquer Missão Sazonal"
  },
  Task_148128_Desc = {
    Text = "Conclua 2 semanas de provas semanais"
  },
  Task_148129_Desc = {
    Text = "Despertar 30 vezes"
  },
  Task_148130_Desc = {
    Text = "Conclua 15 Envios"
  },
  Task_148131_Desc = {
    Text = "Usar assistência 3 vezes"
  },
  Task_148132_Desc = {
    Text = "Íons Ativos Refinados chegam a 1000"
  },
  Task_148133_Desc = {
    Text = "Usar assistência 3 vezes"
  },
  Task_148134_Desc = {
    Text = "Jogue um total de 300 cartas"
  },
  Task_148135_Desc = {
    Text = "Íons Ativos Refinados chegam a 1000"
  },
  Task_148136_Desc = {
    Text = "Jogue um total de 300 cartas"
  },
  Task_148901_Desc = {
    Text = "Use os Corpos Despertados do Domínio Transdimensional para vencer 1 vez em \"Jornada em Busca do Santo Graal\""
  },
  Task_148903_Desc = {
    Text = "Conclua \"Retorno à Luz\" na Dificuldade Loucura"
  },
  Task_148904_Desc = {
    Text = "Conclua \"O Cavaleiro Intangível\" em qualquer dificuldade"
  },
  Task_148905_Desc = {
    Text = "Conclua \"Confins do Ermo\" em qualquer dificuldade"
  },
  Task_148906_Desc = {
    Text = "Use os Corpos Despertados do Domínio de Carne para vencer 1 vez em \"Jornada em Busca do Santo Graal\""
  },
  Task_148907_Desc = {
    Text = "Conclua \"O Encontro Não Realizado\" na Dificuldade Loucura"
  },
  Task_148908_Desc = {
    Text = "Conclua \"O Cavaleiro Intangível\" na Dificuldade Loucura"
  },
  Task_148909_Desc = {
    Text = "Conclua \"Tentação da Sombra Demoníaca\" em qualquer dificuldade"
  },
  Task_148910_Desc = {
    Text = "Conclua \"Confins do Ermo\" na Dificuldade Loucura"
  },
  Task_148911_Desc = {
    Text = "Conclua \"Ossos Restantes da Guerra\" em qualquer dificuldade"
  },
  Task_148912_Desc = {
    Text = "Conclua \"Assento Perigoso\" em qualquer dificuldade"
  },
  Task_148913_Desc = {
    Text = "Conclua \"Ossos Restantes da Guerra\" na Dificuldade Loucura"
  },
  Task_148914_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_148915_Desc = {
    Text = "Conclua \"Torre Negra\" na Dificuldade Loucura"
  },
  Task_148916_Desc = {
    Text = "A Taxa de Sincronização de Ogier: Juramentado atinge o Nível 10"
  },
  Task_148917_Desc = {
    Text = "Conclua \"Torre Negra\" em qualquer dificuldade"
  },
  Task_148918_Desc = {
    Text = "Conclua \"Peregrinação ao Ressentimento\" na Dificuldade Loucura"
  },
  Task_148919_Desc = {
    Text = "Use os Corpos Despertados do Domínio do Mar Profundo para vencer 2 vezes em \"Jornada em Busca do Santo Graal\""
  },
  Task_148920_Desc = {
    Text = "Conclua \"Peregrinação ao Ressentimento\" em qualquer dificuldade"
  },
  Task_148921_Desc = {
    Text = "Conclua \"Confins do Ermo\" em qualquer dificuldade"
  },
  Task_148922_Desc = {
    Text = "Conclua \"O Encontro Não Realizado\" em qualquer dificuldade"
  },
  Task_148923_Desc = {
    Text = "Jornada em Busca do Santo Graal · Loucura"
  },
  Task_148924_Desc = {
    Text = "Despertar Espiritual 2 ao obter Ogier · Quebrador de Juramentos"
  },
  Task_148924_Name = {
    Text = "Despertar Espiritual 2 ao obter Ogier · Quebrador de Juramentos"
  },
  Task_148924_UnlockCondDesc = {
    Text = "Evento@Evento de Pacote de Despertar Espiritual 2 do Corpo Desperto Ogier · Quebrador de Juramentos"
  },
  Task_148926_Desc = {
    Text = "Conclua \"Tentação da Sombra Demoníaca\" em qualquer dificuldade"
  },
  Task_148927_Desc = {
    Text = "Conclua todas as conquistas de \"Jornada em Busca do Santo Graal · Conclusão\""
  },
  Task_148928_Desc = {
    Text = "Jornada em Busca do Santo Graal · Conclusão"
  },
  Task_148929_Desc = {
    Text = "Conclua \"Ossos Restantes da Guerra\" em qualquer dificuldade"
  },
  Task_148930_Desc = {
    Text = "Use os Corpos Despertados do Domínio Transdimensional para vencer 2 vezes em \"Jornada em Busca do Santo Graal\""
  },
  Task_148931_Desc = {
    Text = "Conclua \"Assento Perigoso\" na Dificuldade Loucura"
  },
  Task_148933_Desc = {
    Text = "Use os Corpos Despertados do Domínio do Mar Profundo para vencer 1 vez em \"Jornada em Busca do Santo Graal\""
  },
  Task_148934_Desc = {
    Text = "Conclua \"Retorno à Luz\" em qualquer dificuldade"
  },
  Task_148935_Desc = {
    Text = "Conclua \"O Encontro Não Realizado\" em qualquer dificuldade"
  },
  Task_148936_Desc = {
    Text = "Conclua \"Retorno à Luz\" em qualquer dificuldade"
  },
  Task_148937_Desc = {
    Text = "Conclua \"Assento Perigoso\" em qualquer dificuldade"
  },
  Task_148938_Desc = {
    Text = "Use os Corpos Despertados do Domínio do Caos para vencer 1 vez em \"Jornada em Busca do Santo Graal\""
  },
  Task_148939_Desc = {
    Text = "Use os Corpos Despertados do Domínio de Carne para vencer 2 vezes em \"Jornada em Busca do Santo Graal\""
  },
  Task_148940_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_148941_Desc = {
    Text = "Conclua \"Tentação da Sombra Demoníaca\" na Dificuldade Loucura"
  },
  Task_148942_Desc = {
    Text = "Concluir a Imersão na consciência \"Cinco Dias de Conversa\""
  },
  Task_148943_Desc = {
    Text = "Jornada em Busca do Santo Graal · Domínio"
  },
  Task_148944_Desc = {
    Text = "Conclua \"Torre Negra\" em qualquer dificuldade"
  },
  Task_148945_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_148946_Desc = {
    Text = "Conclua \"Peregrinação ao Ressentimento\" em qualquer dificuldade"
  },
  Task_148947_Desc = {
    Text = "Despertar Espiritual 6 ao obter Ogier · Quebrador de Juramentos"
  },
  Task_148947_Name = {
    Text = "Despertar Espiritual 6 ao obter Ogier · Quebrador de Juramentos"
  },
  Task_148947_UnlockCondDesc = {
    Text = "Evento@Evento de Pacote de Despertar Espiritual 2 do Corpo Desperto Ogier · Quebrador de Juramentos"
  },
  Task_148948_Desc = {
    Text = "Use os Corpos Despertados do Domínio do Caos para vencer 2 vezes em \"Jornada em Busca do Santo Graal\""
  },
  Task_148949_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_148950_Desc = {
    Text = "Conclua \"O Cavaleiro Intangível\" em qualquer dificuldade"
  },
  Task_149989_Desc = {
    Text = "Concluir Capítulo das Estrelas 6-1"
  },
  Task_149990_Desc = {
    Text = "Ogier: Juramentado atinge o Surge de Consciência 12"
  },
  Task_150430_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_150430_Name = {
    Text = "Aprovação perfeita"
  },
  Task_150431_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_150431_Name = {
    Text = "Aprovação perfeita"
  },
  Task_150432_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_150432_Name = {
    Text = "Aprovação perfeita"
  },
  Task_150433_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_150433_Name = {
    Text = "Aprovação perfeita"
  },
  Task_150434_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_150434_Name = {
    Text = "Aprovação perfeita"
  },
  Task_150435_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_150435_Name = {
    Text = "Aprovação perfeita"
  },
  Task_150436_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_150436_Name = {
    Text = "Aprovação perfeita"
  },
  Task_150437_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_150437_Name = {
    Text = "Aprovação perfeita"
  },
  Task_150438_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_150438_Name = {
    Text = "Aprovação perfeita"
  },
  Task_150439_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_150439_Name = {
    Text = "Aprovação perfeita"
  },
  Task_150525_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_150526_Desc = {
    Text = "Vida não inferior a 60% ao concluir"
  },
  Task_150612_Desc = {
    Text = "Com todos os seus tesouros gravemente danificados, derrote o \"Verme da Montanha\" em 15 turnos."
  },
  Task_150612_Name = {
    Text = "Alinhamento das Sete Estrelas·Oculto"
  },
  Task_150931_Name = {
    Text = "Reconcluir o Nível secundário Normal 5 de Ogier · Quebrador de Juramentos"
  },
  Task_151264_Desc = {
    Text = "Despertar 30 vezes"
  },
  Task_151265_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_151266_Desc = {
    Text = "Jogue um total de 300 cartas"
  },
  Task_151267_Desc = {
    Text = "Despertar 30 vezes"
  },
  Task_151268_Desc = {
    Text = "Usar assistência 3 vezes"
  },
  Task_151269_Desc = {
    Text = "Conclua 15 Envios"
  },
  Task_151270_Desc = {
    Text = "Conclua 2 semanas de provas semanais"
  },
  Task_151271_Desc = {
    Text = "Conclua 2 semanas de provas semanais"
  },
  Task_151272_Desc = {
    Text = "Usar assistência 3 vezes"
  },
  Task_151273_Desc = {
    Text = "Complete qualquer Missão Sazonal"
  },
  Task_151274_Desc = {
    Text = "Íons Ativos Refinados chegam a 1000"
  },
  Task_151275_Desc = {
    Text = "Conclua 15 Envios"
  },
  Task_151276_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_151277_Desc = {
    Text = "Íons Ativos Refinados chegam a 1000"
  },
  Task_151278_Desc = {
    Text = "Complete qualquer Missão Sazonal"
  },
  Task_151279_Desc = {
    Text = "Jogue um total de 300 cartas"
  },
  Task_151306_Desc = {
    Text = "Hora da Bruxa Sorrateira: Exclusivo Limitado"
  },
  Task_151307_Desc = {
    Text = "Hora da Bruxa Sorrateira VII"
  },
  Task_151308_Desc = {
    Text = "Hora da Bruxa Sorrateira II"
  },
  Task_151309_Desc = {
    Text = "Hora da Bruxa Sorrateira III"
  },
  Task_151311_Desc = {
    Text = "Hora da Bruxa Sorrateira I"
  },
  Task_151313_Desc = {
    Text = "Hora da Bruxa Sorrateira VI"
  },
  Task_151315_Desc = {
    Text = "Hora da Bruxa Sorrateira V"
  },
  Task_151318_Desc = {
    Text = "Hora da Bruxa Sorrateira IV"
  },
  Task_151321_Desc = {
    Text = "Hora da Bruxa Sorrateira: Grátis"
  },
  Task_151358_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_151469_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_151469_Name = {
    Text = "Aprovação perfeita"
  },
  Task_151470_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_151470_Name = {
    Text = "Aprovação perfeita"
  },
  Task_151471_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_151471_Name = {
    Text = "Aprovação perfeita"
  },
  Task_151472_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_151472_Name = {
    Text = "Aprovação perfeita"
  },
  Task_151473_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_151473_Name = {
    Text = "Aprovação perfeita"
  },
  Task_151474_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_151474_Name = {
    Text = "Aprovação perfeita"
  },
  Task_151475_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_151475_Name = {
    Text = "Aprovação perfeita"
  },
  Task_151476_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_151476_Name = {
    Text = "Aprovação perfeita"
  },
  Task_151477_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_151477_Name = {
    Text = "Aprovação perfeita"
  },
  Task_151478_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_151478_Name = {
    Text = "Aprovação perfeita"
  },
  Task_151857_Desc = {
    Text = "Concluir \"O Amanhecer Chegou\" em qualquer dificuldade"
  },
  Task_151858_Desc = {
    Text = "Concluir \"Os Assassinos\" em qualquer dificuldade"
  },
  Task_151859_Desc = {
    Text = "Concluir todas as tarefas de \"Noite de Mistério e Assassinato\""
  },
  Task_151860_Desc = {
    Text = "Concluir \"A Vidente\" em qualquer dificuldade"
  },
  Task_151861_Desc = {
    Text = "Concluir \"O Cavaleiro\" em qualquer dificuldade"
  },
  Task_151862_Desc = {
    Text = "Noite de Mistério e Assassinato·Concluir"
  },
  Task_151863_Desc = {
    Text = "Vencer 1 vez em \"Noite de Mistério e Assassinato\" com Corpos Despertos do Domínio da Carne e Sangue"
  },
  Task_151864_Desc = {
    Text = "Despertar Espiritual 6 ao obter Vivian"
  },
  Task_151864_Name = {
    Text = "Despertar Espiritual 6 ao obter Vivian"
  },
  Task_151864_UnlockCondDesc = {
    Text = "Evento@Evento de Pacote de Despertar Espiritual 2 do Corpo Desperto Vivian"
  },
  Task_151865_Desc = {
    Text = "Vencer 1 vez em \"Noite de Mistério e Assassinato\" com Corpos Despertos do Ultra"
  },
  Task_151866_Desc = {
    Text = "Concluir \"A Bruxa\" em qualquer dificuldade"
  },
  Task_151867_Desc = {
    Text = "Concluir \"A Vidente\" em qualquer dificuldade"
  },
  Task_151868_Desc = {
    Text = "Concluir \"O Amanhecer Chegou\" na dificuldade de loucura"
  },
  Task_151869_Desc = {
    Text = "Concluir \"O Cavaleiro\" na dificuldade de loucura"
  },
  Task_151870_Desc = {
    Text = "Concluir \"A Bruxa\" na dificuldade de loucura"
  },
  Task_151872_Desc = {
    Text = "Vencer 2 vezes em \"Noite de Mistério e Assassinato\" com Corpos Despertos do Domínio da Carne e Sangue"
  },
  Task_151874_Desc = {
    Text = "Noite de Mistério e Assassinato·Domínio"
  },
  Task_151875_Desc = {
    Text = "Concluir a Navegação na consciência \"Os Diários de uma Princesa\""
  },
  Task_151876_Desc = {
    Text = "Vencer 1 vez em \"Noite de Mistério e Assassinato\" com Corpos Despertos do Caos"
  },
  Task_151877_Desc = {
    Text = "Concluir \"O Caçador\" em qualquer dificuldade"
  },
  Task_151878_Desc = {
    Text = "Concluir \"A Noite Cai, Olhos Fechados\" na dificuldade de loucura"
  },
  Task_151879_Desc = {
    Text = "Concluir \"O Caçador\" em qualquer dificuldade"
  },
  Task_151880_Desc = {
    Text = "Concluir \"O Vidente\" na dificuldade de loucura"
  },
  Task_151881_Desc = {
    Text = "Despertar Espiritual 2 ao obter Vivian"
  },
  Task_151881_Name = {
    Text = "Despertar Espiritual 2 ao obter Vivian"
  },
  Task_151881_UnlockCondDesc = {
    Text = "Evento@Evento de Pacote de Despertar Espiritual 2 do Corpo Desperto Vivian"
  },
  Task_151882_Desc = {
    Text = "Vencer 2 vezes em \"Noite de Mistério e Assassinato\" com Corpos Despertos do Mar Profundo"
  },
  Task_151883_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_151884_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_151885_Desc = {
    Text = "Concluir \"Os Assassinos\" na dificuldade de loucura"
  },
  Task_151886_Desc = {
    Text = "Concluir \"A Noite Cai, Olhos Fechados\" em qualquer dificuldade"
  },
  Task_151887_Desc = {
    Text = "Concluir \"A Noite Cai, Olhos Fechados\" em qualquer dificuldade"
  },
  Task_151889_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_151890_Desc = {
    Text = "Concluir \"O Cavaleiro\" em qualquer dificuldade"
  },
  Task_151891_Desc = {
    Text = "Vencer 2 vezes em \"Noite de Mistério e Assassinato\" com Corpos Despertos do Caos"
  },
  Task_151892_Desc = {
    Text = "Vencer 2 vezes em \"Noite de Mistério e Assassinato\" com Corpos Despertos do Ultra"
  },
  Task_151893_Desc = {
    Text = "Concluir \"Os Assassinos\" em qualquer dificuldade"
  },
  Task_151894_Desc = {
    Text = "Concluir \"O Amanhecer Chegou\" em qualquer dificuldade"
  },
  Task_151895_Desc = {
    Text = "Concluir \"O Caçador\" na dificuldade de loucura"
  },
  Task_151896_Desc = {
    Text = "Vencer 1 vez em \"Noite de Mistério e Assassinato\" com Corpos Despertos do Mar Profundo"
  },
  Task_151897_Desc = {
    Text = "Noite de Mistério e Assassinato·Loucura"
  },
  Task_151898_Desc = {
    Text = "Concluir \"A Bruxa\" em qualquer dificuldade"
  },
  Task_151899_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_151900_Desc = {
    Text = "A Taxa de Sincronização de Vivian atinge o Nível 10"
  },
  Task_151901_Desc = {
    Text = "Vivian atinge o Aprofundamento de Personalidade 12"
  },
  Task_152047_Desc = {
    Text = "Matar o dragão"
  },
  Task_152047_Name = {Text = "Alvo"},
  Task_152048_Desc = {
    Text = "Conclua a Navegação na consciência \"O Pentamerão\""
  },
  Task_152048_Name = {
    Text = "O Retorno do Exílio"
  },
  Task_152049_Desc = {
    Text = "Conclua a Navegação na consciência \"O Pentamerão\": Dificuldade"
  },
  Task_152049_Name = {
    Text = "O Retorno do Exílio: Dificuldade"
  },
  Task_152382_Desc = {
    Text = "Texto temporário · Gratuito"
  },
  Task_152383_Desc = {
    Text = "Texto temporário III"
  },
  Task_152384_Desc = {
    Text = "Texto temporário VII"
  },
  Task_152385_Desc = {
    Text = "Texto temporário II"
  },
  Task_152386_Desc = {
    Text = "Texto temporário I"
  },
  Task_152387_Desc = {
    Text = "Texto temporário V"
  },
  Task_152388_Desc = {
    Text = "Texto temporário VI"
  },
  Task_152389_Desc = {
    Text = "Texto Temporário · Exclusivo por Tempo Limitado"
  },
  Task_152390_Desc = {
    Text = "Texto temporário IV"
  },
  Task_152741_Desc = {
    Text = "Completar o nível de dificuldade \"Loucura\" de\"Texto temporário\""
  },
  Task_152742_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer em \"Texto Temporário\" uma vez"
  },
  Task_152743_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer em \"Texto Temporário\" duas vezes"
  },
  Task_152744_Desc = {
    Text = "Use o despertador do Domínio da Carne duas vezes em \"Texto Temporário\""
  },
  Task_152745_Desc = {
    Text = "Use um despertador do Ultra Domínio em \"Texto Temporário\" uma vez"
  },
  Task_152746_Desc = {
    Text = "Use um despertador do Domínio do Caos em \"Texto Temporário\" duas vezes"
  },
  Task_152747_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer 1 vez em \"Texto Temporário\""
  },
  Task_152748_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_152749_Desc = {
    Text = "Completar todas as conquistas de \"Texto Temporário · Finalizar\""
  },
  Task_152750_Desc = {
    Text = "Completar o nível de dificuldade \"Loucura\" de\"Texto temporário\""
  },
  Task_152751_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_152752_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_152753_Desc = {
    Text = "Use o despertador do Ultra Domínio para vencer duas vezes em \"Texto Temporário\""
  },
  Task_152754_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_152755_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer em \"Texto Temporário\" uma vez"
  },
  Task_152910_Desc = {
    Text = "Vincule sua conta do Discord em \"Ex-Alunos - Comunidade\""
  },
  Task_152954_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_152955_Desc = {
    Text = "Complete qualquer Missão Sazonal"
  },
  Task_152956_Desc = {
    Text = "Íons Ativos Refinados chegam a 1000"
  },
  Task_152957_Desc = {
    Text = "Conclua 15 Envios"
  },
  Task_152958_Desc = {
    Text = "Complete qualquer Missão Sazonal"
  },
  Task_152959_Desc = {
    Text = "Despertar 30 vezes"
  },
  Task_152960_Desc = {
    Text = "Conclua 2 semanas de provas semanais"
  },
  Task_152961_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_152962_Desc = {
    Text = "Jogue um total de 300 cartas"
  },
  Task_152963_Desc = {
    Text = "Despertar 30 vezes"
  },
  Task_152964_Desc = {
    Text = "Jogue um total de 300 cartas"
  },
  Task_152965_Desc = {
    Text = "Usar assistência 3 vezes"
  },
  Task_152966_Desc = {
    Text = "Íons Ativos Refinados chegam a 1000"
  },
  Task_152967_Desc = {
    Text = "Usar assistência 3 vezes"
  },
  Task_152968_Desc = {
    Text = "Conclua 2 semanas de provas semanais"
  },
  Task_152969_Desc = {
    Text = "Conclua 15 Envios"
  },
  Task_153844_Desc = {
    Text = "Despertar Espiritual 2 ao obter Tulu: Soberano"
  },
  Task_153844_Name = {
    Text = "Despertar Espiritual 2 ao obter Tulu: Soberano"
  },
  Task_153844_UnlockCondDesc = {
    Text = "Event@Corpo Desperto Tulu: Soberano Pacote de Despertar Espiritual 2 Evento"
  },
  Task_153845_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_153846_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_153847_Desc = {
    Text = "Completar o nível de dificuldade \"Loucura\" de\"Texto temporário\""
  },
  Task_153848_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_153849_Desc = {
    Text = "Completar o nível de dificuldade \"Loucura\" de\"Texto temporário\""
  },
  Task_153850_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_153851_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer em \"Texto Temporário\" duas vezes"
  },
  Task_153852_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_153853_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer em \"Texto Temporário\" uma vez"
  },
  Task_153854_Desc = {
    Text = "Use um despertador do Domínio do Caos em \"Texto Temporário\" duas vezes"
  },
  Task_153855_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_153856_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_153857_Desc = {
    Text = "Tulu: Soberano alcança Surge de Psique 12"
  },
  Task_153858_Desc = {
    Text = "Completar o nível de dificuldade \"Loucura\" de\"Texto temporário\""
  },
  Task_153859_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer 1 vez em \"Texto Temporário\""
  },
  Task_153860_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer em \"Texto Temporário\" uma vez"
  },
  Task_153861_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_153862_Desc = {
    Text = "Use o despertador do Domínio da Carne duas vezes em \"Texto Temporário\""
  },
  Task_153863_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_153864_Desc = {
    Text = "Completar todas as conquistas de \"Texto Temporário · Finalizar\""
  },
  Task_153865_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_153866_Desc = {
    Text = "Completar o nível de dificuldade \"Loucura\" de\"Texto temporário\""
  },
  Task_153867_Desc = {
    Text = "A Taxa de Sincronização de Tulu: Soberano atinge o Nível 10"
  },
  Task_153868_Desc = {
    Text = "Texto Temporário·Loucura"
  },
  Task_153869_Desc = {
    Text = "Texto Temporário·Domínio"
  },
  Task_153870_Desc = {
    Text = "Despertar Espiritual 6 ao obter Tulu: Soberano"
  },
  Task_153870_Name = {
    Text = "Despertar Espiritual 6 ao obter Tulu: Soberano"
  },
  Task_153870_UnlockCondDesc = {
    Text = "Event@Corpo Desperto Tulu: Soberano Pacote de Despertar Espiritual 2 Evento"
  },
  Task_153871_Desc = {
    Text = "Use um despertador do Ultra Domínio em \"Texto Temporário\" uma vez"
  },
  Task_153872_Desc = {
    Text = "Use o despertador do Ultra Domínio para vencer duas vezes em \"Texto Temporário\""
  },
  Task_153873_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_153874_Desc = {
    Text = "Texto Temporário·Concluir"
  },
  Task_153875_Desc = {
    Text = "Completar o nível de dificuldade \"Loucura\" de\"Texto temporário\""
  },
  Task_153877_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_153878_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Texto temporário\""
  },
  Task_153880_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_153964_Desc = {
    Text = "Concluir Navegação na consciência \"Diário da Princesa\""
  },
  Task_153964_Name = {
    Text = "O Pior Chapéu do Mundo"
  },
  Task_19734_Desc = {
    Text = "Concluir a viagem ultra dimensional · fissura VI"
  },
  Task_19735_Desc = {
    Text = "Passar por \"Pântano de Carne\" - intervalo VIII"
  },
  Task_19736_Desc = {
    Text = "Concluir a viagem ultra dimensional · fissura IV"
  },
  Task_19737_Desc = {
    Text = "Passar por \"Pântano de Carne\" - intervalo II"
  },
  Task_19738_Desc = {
    Text = "Concluir a viagem ultra dimensional · fissura II"
  },
  Task_19739_Desc = {
    Text = "Passar por \"Pântano de Carne\" - intervalo VI"
  },
  Task_19740_Desc = {
    Text = "Armar armadilhas, executar \"Caça\""
  },
  Task_19740_Name = {Text = "Alvo"},
  Task_19741_Desc = {
    Text = "Concluir a viagem ultra dimensional · fissura VIII"
  },
  Task_19742_Desc = {
    Text = "Passar por \"Legado do Aequor\" - intervalo II"
  },
  Task_19743_Desc = {
    Text = "Passar por \"Domínio do Caos\" - intervalo II"
  },
  Task_19744_Desc = {
    Text = "Passar por \"Legado do Aequor\" - intervalo VI"
  },
  Task_19745_Desc = {
    Text = "Passar por \"Domínio do Caos\" - intervalo IV"
  },
  Task_19746_Desc = {
    Text = "Passar por \"Legado do Aequor\" - intervalo IV"
  },
  Task_19747_Desc = {
    Text = "Passar por \"Domínio do Caos\" - intervalo VI"
  },
  Task_19748_Desc = {
    Text = "Passar por \"Domínio do Caos\" - intervalo VIII"
  },
  Task_19749_Desc = {
    Text = "Passar por \"Legado do Aequor\" - intervalo VIII"
  },
  Task_19750_Desc = {
    Text = "Armar armadilhas, executar \"Caça\""
  },
  Task_19750_Name = {Text = "Alvo"},
  Task_19751_Desc = {
    Text = "Auxiliar Lotan na perseguição aos inimigos"
  },
  Task_19751_Name = {Text = "Alvo"},
  Task_19752_Desc = {
    Text = "Passar por \"Pântano de Carne\" - intervalo IV"
  },
  Task_20972_Desc = {
    Text = "Concluir a viagem ultra dimensional fissura I"
  },
  Task_20973_Desc = {
    Text = "Passar por \"Legado do Aequor\" intervalo I"
  },
  Task_20990_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_20990_Name = {
    Text = "Acabe rápido"
  },
  Task_20991_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_20991_Name = {
    Text = "Aprovação perfeita"
  },
  Task_20992_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_20992_Name = {
    Text = "Aprovação perfeita"
  },
  Task_20993_Desc = {
    Text = "Use aliemus pelo menos 4 vezes em 1 rodada na batalha final"
  },
  Task_20993_Name = {
    Text = "Magia Letal"
  },
  Task_20994_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_20994_Name = {
    Text = "Aprovação perfeita"
  },
  Task_20995_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_20995_Name = {
    Text = "Aprovação perfeita"
  },
  Task_20996_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_20996_Name = {
    Text = "Elegante e preciso"
  },
  Task_20997_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_20997_Name = {
    Text = "Acabe rápido"
  },
  Task_20998_Desc = {
    Text = "Puxe pelo menos 5 cartas extras em 1 rodada na batalha final"
  },
  Task_20998_Name = {
    Text = "Comprar carta!"
  },
  Task_20999_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_20999_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21000_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21000_Name = {
    Text = "Acabe rápido"
  },
  Task_21001_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21001_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21002_Desc = {
    Text = "Despertar todos os Despertos ao concluir"
  },
  Task_21002_Name = {
    Text = "Abraço infinito"
  },
  Task_21003_Desc = {
    Text = "Obtenha no mínimo 4 tipos diferentes de oração"
  },
  Task_21003_Name = {
    Text = "Marca Espiritual"
  },
  Task_21004_Desc = {
    Text = "Cause pelo menos 240 de dano em um turno na batalha de elite"
  },
  Task_21004_Name = {
    Text = "Ataque total"
  },
  Task_21005_Desc = {
    Text = "Não usar junções para recuperar vida ao passar"
  },
  Task_21005_Name = {
    Text = "Pessoa sem fogo"
  },
  Task_21006_Desc = {
    Text = "No máximo 3 cartas de sintoma ao passar"
  },
  Task_21006_Name = {
    Text = "Economia de energia"
  },
  Task_21007_Desc = {
    Text = "Levar pelo menos 1 relíquia amaldiçoada ao passar"
  },
  Task_21007_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_21008_Desc = {
    Text = "≤ 1 carta de sintoma ao concluir"
  },
  Task_21008_Name = {
    Text = "Economia de energia"
  },
  Task_21009_Desc = {
    Text = "Jogue pelo menos 4 cartas em 1 rodada na batalha final"
  },
  Task_21009_Name = {Text = "Minha vez"},
  Task_21010_Desc = {
    Text = "Exploração 100% completa"
  },
  Task_21010_Name = {
    Text = "Vista da Névoa"
  },
  Task_21011_Desc = {
    Text = "Concluir carregando pelo menos 5 criações"
  },
  Task_21011_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_21012_Desc = {
    Text = "Concluir carregando pelo menos 5 criações"
  },
  Task_21012_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_21013_Desc = {
    Text = "Concluir carregando pelo menos 5 criações"
  },
  Task_21013_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_21014_Desc = {
    Text = "Acumule pelo menos 50% da saúde máxima em escudo em 1 rodada na batalha final"
  },
  Task_21014_Name = {
    Text = "Corpo de Aço"
  },
  Task_21015_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21015_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21016_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_21016_Name = {
    Text = "Elegante e preciso"
  },
  Task_21017_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21017_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21018_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_21018_Name = {
    Text = "Elegante e preciso"
  },
  Task_21019_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_21019_Name = {
    Text = "Elegante e preciso"
  },
  Task_21020_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21020_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21021_Desc = {
    Text = "Vença a batalha final em até 15 turnos"
  },
  Task_21021_Name = {
    Text = "Acabe rápido"
  },
  Task_21022_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21022_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21023_Desc = {
    Text = "No máximo 2 cartas de sintoma ao passar"
  },
  Task_21023_Name = {
    Text = "Economia de energia"
  },
  Task_21024_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21024_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21025_Desc = {
    Text = "Use aliemus pelo menos 4 vezes em 1 rodada na batalha final"
  },
  Task_21025_Name = {
    Text = "Magia Letal"
  },
  Task_21026_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21026_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21027_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21027_Name = {
    Text = "Acabe rápido"
  },
  Task_21028_Desc = {
    Text = "Vença a batalha final em até 15 turnos"
  },
  Task_21028_Name = {
    Text = "Acabe rápido"
  },
  Task_21029_Desc = {
    Text = "Jogue pelo menos 6 cartas em 1 rodada na batalha final"
  },
  Task_21029_Name = {Text = "Minha vez"},
  Task_21030_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21030_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21032_Desc = {
    Text = "Cause pelo menos 40000 de dano em um turno na batalha final"
  },
  Task_21032_Name = {
    Text = "Ataque total"
  },
  Task_21033_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21033_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21034_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21034_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21035_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_21035_Name = {
    Text = "Acabe rápido"
  },
  Task_21036_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21036_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21037_Desc = {
    Text = "≤ 1 carta de sintoma ao concluir"
  },
  Task_21037_Name = {
    Text = "Economia de energia"
  },
  Task_21038_Desc = {
    Text = "Jogue pelo menos 4 cartas em 1 rodada na batalha final"
  },
  Task_21038_Name = {Text = "Minha vez"},
  Task_21039_Desc = {
    Text = "Exploração 100% completa"
  },
  Task_21039_Name = {
    Text = "Vista da Névoa"
  },
  Task_21040_Desc = {
    Text = "Concluir carregando pelo menos 5 criações"
  },
  Task_21040_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_21041_Desc = {
    Text = "Concluir carregando pelo menos 5 criações"
  },
  Task_21041_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_21042_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_21042_Name = {
    Text = "Elegante e preciso"
  },
  Task_21043_Desc = {
    Text = "Acumule pelo menos 50% da saúde máxima em escudo em 1 rodada na batalha final"
  },
  Task_21043_Name = {
    Text = "Corpo de Aço"
  },
  Task_21044_Desc = {
    Text = "Obtenha no mínimo 4 tipos diferentes de oração"
  },
  Task_21044_Name = {
    Text = "Marca Espiritual"
  },
  Task_21045_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_21045_Name = {
    Text = "Elegante e preciso"
  },
  Task_21046_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21046_Name = {
    Text = "Acabe rápido"
  },
  Task_21047_Desc = {
    Text = "Use aliemus pelo menos 4 vezes em 1 rodada na batalha final"
  },
  Task_21047_Name = {
    Text = "Magia Letal"
  },
  Task_21048_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21048_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21049_Desc = {
    Text = "≤ 1 carta de sintoma ao concluir"
  },
  Task_21049_Name = {
    Text = "Economia de energia"
  },
  Task_21050_Desc = {
    Text = "Despertar todos os Despertos ao concluir"
  },
  Task_21050_Name = {
    Text = "Abraço infinito"
  },
  Task_21051_Desc = {
    Text = "Concluir carregando pelo menos 2 criações"
  },
  Task_21051_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_21052_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21052_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21053_Desc = {
    Text = "Obtenha no mínimo 4 tipos diferentes de oração"
  },
  Task_21053_Name = {
    Text = "Marca Espiritual"
  },
  Task_21054_Desc = {
    Text = "Obtenha no mínimo 4 tipos diferentes de oração"
  },
  Task_21054_Name = {
    Text = "Marca Espiritual"
  },
  Task_21055_Desc = {
    Text = "Cause pelo menos 980 de dano em um turno na batalha de elite"
  },
  Task_21055_Name = {
    Text = "Ataque total"
  },
  Task_21056_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_21056_Name = {
    Text = "Elegante e preciso"
  },
  Task_21057_Desc = {
    Text = "No máximo 3 cartas de sintoma ao passar"
  },
  Task_21057_Name = {
    Text = "Economia de energia"
  },
  Task_21058_Desc = {
    Text = "Levar pelo menos 1 relíquia amaldiçoada ao passar"
  },
  Task_21058_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_21059_Desc = {
    Text = "Exploração 100% completa"
  },
  Task_21059_Name = {
    Text = "Vista da Névoa"
  },
  Task_21060_Desc = {
    Text = "Use pelo menos 3 vezes a exaltação durante uma rodada na batalha de elites"
  },
  Task_21060_Name = {
    Text = "Magia Letal"
  },
  Task_21061_Desc = {
    Text = "Puxe pelo menos 5 cartas extras em 1 rodada na batalha final"
  },
  Task_21061_Name = {
    Text = "Comprar carta!"
  },
  Task_21062_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_21062_Name = {
    Text = "Acabe rápido"
  },
  Task_21063_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21063_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21064_Desc = {
    Text = "Concluir carregando pelo menos 2 criações"
  },
  Task_21064_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_21065_Desc = {
    Text = "No máximo 2 cartas de sintoma ao passar"
  },
  Task_21065_Name = {
    Text = "Economia de energia"
  },
  Task_21066_Desc = {
    Text = "Obtenha no mínimo 3 tipos de oração"
  },
  Task_21066_Name = {
    Text = "Marca Espiritual"
  },
  Task_21067_Desc = {
    Text = "Ter pelo menos 2 despertadores ao passar"
  },
  Task_21067_Name = {
    Text = "Abraço infinito"
  },
  Task_21068_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_21068_Name = {
    Text = "Elegante e preciso"
  },
  Task_21069_Desc = {
    Text = "Levar pelo menos 1 relíquia amaldiçoada ao passar"
  },
  Task_21069_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_21070_Desc = {
    Text = "Jogue pelo menos 4 cartas em 1 rodada na batalha final"
  },
  Task_21070_Name = {Text = "Minha vez"},
  Task_21071_Desc = {
    Text = "Use aliemus pelo menos 3 vezes em 1 rodada na batalha final"
  },
  Task_21071_Name = {
    Text = "Magia Letal"
  },
  Task_21072_Desc = {
    Text = "No máximo 3 cartas de sintoma ao passar"
  },
  Task_21072_Name = {
    Text = "Economia de energia"
  },
  Task_21073_Desc = {
    Text = "≤ 1 carta de sintoma ao concluir"
  },
  Task_21073_Name = {
    Text = "Economia de energia"
  },
  Task_21074_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21074_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21075_Desc = {
    Text = "Possui 4 tipos diferentes de oração"
  },
  Task_21075_Name = {
    Text = "Marca Espiritual"
  },
  Task_21076_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21076_Name = {
    Text = "Acabe rápido"
  },
  Task_21077_Desc = {
    Text = "Jogue pelo menos 5 cartas em 1 rodada na batalha final"
  },
  Task_21077_Name = {Text = "Minha vez"},
  Task_21078_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21078_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21079_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21079_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21080_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21080_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21081_Desc = {
    Text = "Causar 350 pontos de dano em 1 rodada na batalha final"
  },
  Task_21081_Name = {
    Text = "Ataque total"
  },
  Task_21082_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21082_Name = {
    Text = "Acabe rápido"
  },
  Task_21083_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21083_Name = {
    Text = "Acabe rápido"
  },
  Task_21084_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21084_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21085_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21085_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21086_Desc = {
    Text = "No máximo 2 cartas de sintoma ao passar"
  },
  Task_21086_Name = {
    Text = "Economia de energia"
  },
  Task_21087_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21087_Name = {
    Text = "Acabe rápido"
  },
  Task_21088_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21088_Name = {
    Text = "Acabe rápido"
  },
  Task_21089_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21089_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21090_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21090_Name = {
    Text = "Acabe rápido"
  },
  Task_21091_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21091_Name = {
    Text = "Acabe rápido"
  },
  Task_21092_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21092_Name = {
    Text = "Acabe rápido"
  },
  Task_21093_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21093_Name = {
    Text = "Acabe rápido"
  },
  Task_21094_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21094_Name = {
    Text = "Acabe rápido"
  },
  Task_21095_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_21095_Name = {
    Text = "Acabe rápido"
  },
  Task_21096_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_21096_Name = {
    Text = "Acabe rápido"
  },
  Task_21097_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_21097_Name = {
    Text = "Acabe rápido"
  },
  Task_21098_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_21098_Name = {
    Text = "Acabe rápido"
  },
  Task_21099_Desc = {
    Text = "Levar pelo menos 1 relíquia amaldiçoada ao passar"
  },
  Task_21099_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_21100_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_21100_Name = {
    Text = "Elegante e preciso"
  },
  Task_21101_Desc = {
    Text = "Eliminar pelo menos 2 monstros em um turno de qualquer batalha"
  },
  Task_21101_Name = {Text = "Erradicar"},
  Task_21102_Desc = {
    Text = "Concluir carregando pelo menos 8 criações"
  },
  Task_21102_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_21103_Desc = {
    Text = "≤ 1 carta de sintoma ao concluir"
  },
  Task_21103_Name = {
    Text = "Economia de energia"
  },
  Task_21104_Desc = {
    Text = "Jogue pelo menos 5 cartas em 1 rodada na batalha final"
  },
  Task_21104_Name = {Text = "Minha vez"},
  Task_21105_Desc = {
    Text = "Cause pelo menos 300 de dano em um turno na batalha final"
  },
  Task_21105_Name = {
    Text = "Ataque total"
  },
  Task_21106_Desc = {
    Text = "Puxe pelo menos 3 cartas extras em 1 rodada na batalha final"
  },
  Task_21106_Name = {
    Text = "Comprar carta!"
  },
  Task_21107_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21107_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21108_Desc = {
    Text = "Cause pelo menos 96000 de dano em um turno na batalha final"
  },
  Task_21108_Name = {
    Text = "Ataque total"
  },
  Task_21110_Desc = {
    Text = "No máximo 2 cartas de sintoma ao passar"
  },
  Task_21110_Name = {
    Text = "Economia de energia"
  },
  Task_21111_Desc = {
    Text = "≤ 1 carta de sintoma ao concluir"
  },
  Task_21111_Name = {
    Text = "Economia de energia"
  },
  Task_21112_Desc = {
    Text = "Eliminar pelo menos 2 monstros em um turno de qualquer batalha"
  },
  Task_21112_Name = {Text = "Erradicar"},
  Task_21113_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21113_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21114_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21114_Name = {
    Text = "Acabe rápido"
  },
  Task_21115_Desc = {
    Text = "No máximo 2 cartas de sintoma ao passar"
  },
  Task_21115_Name = {
    Text = "Economia de energia"
  },
  Task_21116_Desc = {
    Text = "Vida ≥ 80% ao concluir"
  },
  Task_21116_Name = {
    Text = "Elegante e preciso"
  },
  Task_21117_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21117_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21118_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_21118_Name = {
    Text = "Acabe rápido"
  },
  Task_21119_Desc = {
    Text = "≤ 1 carta de sintoma ao concluir"
  },
  Task_21119_Name = {
    Text = "Economia de energia"
  },
  Task_21120_Desc = {
    Text = "Eliminar pelo menos 2 monstros em um turno de qualquer batalha"
  },
  Task_21120_Name = {Text = "Erradicar"},
  Task_21121_Desc = {
    Text = "No máximo 2 cartas de sintoma ao passar"
  },
  Task_21121_Name = {
    Text = "Economia de energia"
  },
  Task_21122_Desc = {
    Text = "Cause pelo menos 1600 de dano em um turno na batalha de elite"
  },
  Task_21122_Name = {
    Text = "Ataque total"
  },
  Task_21123_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21123_Name = {
    Text = "Acabe rápido"
  },
  Task_21124_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21124_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21125_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21125_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21126_Desc = {
    Text = "Use pelo menos 3 vezes a exaltação durante uma rodada na batalha de elites"
  },
  Task_21126_Name = {
    Text = "Magia Letal"
  },
  Task_21127_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_21127_Name = {
    Text = "Acabe rápido"
  },
  Task_21128_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21128_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21129_Desc = {
    Text = "≤ 1 carta de sintoma ao concluir"
  },
  Task_21129_Name = {
    Text = "Economia de energia"
  },
  Task_21130_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21130_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21131_Desc = {
    Text = "Despertar todos os Despertos ao concluir"
  },
  Task_21131_Name = {
    Text = "Abraço infinito"
  },
  Task_21132_Desc = {
    Text = "Cause pelo menos 6000 de dano em um turno na batalha final"
  },
  Task_21132_Name = {
    Text = "Ataque total"
  },
  Task_21133_Desc = {
    Text = "Puxe pelo menos 5 cartas extras em 1 rodada na batalha final"
  },
  Task_21133_Name = {
    Text = "Comprar carta!"
  },
  Task_21134_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21134_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21135_Desc = {
    Text = "Puxe pelo menos 4 cartas extras em 1 rodada na batalha final"
  },
  Task_21135_Name = {
    Text = "Comprar carta!"
  },
  Task_21136_Desc = {
    Text = "Vença a batalha final em até 15 turnos"
  },
  Task_21136_Name = {
    Text = "Acabe rápido"
  },
  Task_21137_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_21137_Name = {
    Text = "Acabe rápido"
  },
  Task_21138_Desc = {
    Text = "Cause pelo menos 1800 de dano em um turno na batalha de elite"
  },
  Task_21138_Name = {
    Text = "Ataque total"
  },
  Task_21139_Desc = {
    Text = "Levar pelo menos 1 relíquia amaldiçoada ao passar"
  },
  Task_21139_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_21140_Desc = {
    Text = "Jogue pelo menos 5 cartas em 1 rodada na batalha final"
  },
  Task_21140_Name = {Text = "Minha vez"},
  Task_21141_Desc = {
    Text = "Acumule pelo menos 65% da saúde máxima em escudo em 1 rodada na batalha final"
  },
  Task_21141_Name = {
    Text = "Corpo de Aço"
  },
  Task_21142_Desc = {
    Text = "No máximo 2 cartas de sintoma ao passar"
  },
  Task_21142_Name = {
    Text = "Economia de energia"
  },
  Task_21143_Desc = {
    Text = "Obtenha no mínimo 4 tipos diferentes de oração"
  },
  Task_21143_Name = {
    Text = "Marca Espiritual"
  },
  Task_21144_Desc = {
    Text = "Concluir carregando pelo menos 2 criações"
  },
  Task_21144_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_21145_Desc = {
    Text = "Recuperar vida sem usar junções no máximo 1 vez ao passar"
  },
  Task_21145_Name = {
    Text = "Pessoa sem fogo"
  },
  Task_21146_Desc = {
    Text = "Levar pelo menos 1 relíquia amaldiçoada ao passar"
  },
  Task_21146_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_21147_Desc = {
    Text = "No máximo 2 cartas de sintoma ao passar"
  },
  Task_21147_Name = {
    Text = "Economia de energia"
  },
  Task_21148_Desc = {
    Text = "Cause pelo menos 500 de dano em um turno na batalha de elite"
  },
  Task_21148_Name = {
    Text = "Ataque total"
  },
  Task_21149_Desc = {
    Text = "Eliminar pelo menos 2 monstros em um turno de qualquer batalha"
  },
  Task_21149_Name = {Text = "Erradicar"},
  Task_21150_Desc = {
    Text = "Despertar pelo menos 3 despertos"
  },
  Task_21150_Name = {
    Text = "Abraço infinito"
  },
  Task_21151_Desc = {
    Text = "Obtenha no mínimo 4 tipos diferentes de oração"
  },
  Task_21151_Name = {
    Text = "Marca Espiritual"
  },
  Task_21152_Desc = {
    Text = "Exploração 100% completa"
  },
  Task_21152_Name = {
    Text = "Vista da Névoa"
  },
  Task_21153_Desc = {
    Text = "Use aliemus pelo menos 4 vezes em 1 rodada na batalha final"
  },
  Task_21153_Name = {
    Text = "Magia Letal"
  },
  Task_21154_Desc = {
    Text = "No máximo 2 cartas de sintoma ao passar"
  },
  Task_21154_Name = {
    Text = "Economia de energia"
  },
  Task_21155_Desc = {
    Text = "Acumule pelo menos 60% da saúde máxima em escudo em 1 rodada na batalha final"
  },
  Task_21155_Name = {
    Text = "Corpo de Aço"
  },
  Task_21156_Desc = {
    Text = "Concluir carregando pelo menos 8 criações"
  },
  Task_21156_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_21157_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_21157_Name = {
    Text = "Elegante e preciso"
  },
  Task_21158_Desc = {
    Text = "Puxe pelo menos 4 cartas extras em 1 rodada na batalha final"
  },
  Task_21158_Name = {
    Text = "Comprar carta!"
  },
  Task_21159_Desc = {
    Text = "Cause pelo menos 5200 de dano em um turno na batalha final"
  },
  Task_21159_Name = {
    Text = "Ataque total"
  },
  Task_21160_Desc = {
    Text = "Puxe pelo menos 3 cartas extras em 1 rodada na batalha final"
  },
  Task_21160_Name = {
    Text = "Comprar carta!"
  },
  Task_21161_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21161_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21162_Desc = {
    Text = "Acumule pelo menos 65% da saúde máxima em escudo em 1 rodada na batalha final"
  },
  Task_21162_Name = {
    Text = "Corpo de Aço"
  },
  Task_21163_Desc = {
    Text = "No máximo 2 cartas de sintoma ao passar"
  },
  Task_21163_Name = {
    Text = "Economia de energia"
  },
  Task_21164_Desc = {
    Text = "Levar pelo menos 1 relíquia amaldiçoada ao passar"
  },
  Task_21164_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_21165_Desc = {
    Text = "Jogue pelo menos 4 cartas em 1 rodada na batalha final"
  },
  Task_21165_Name = {Text = "Minha vez"},
  Task_21166_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21166_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21167_Desc = {
    Text = "Possui 4 tipos diferentes de oração"
  },
  Task_21167_Name = {
    Text = "Marca Espiritual"
  },
  Task_21168_Desc = {
    Text = "Causar 120 pontos de dano em 1 rodada na batalha final"
  },
  Task_21168_Name = {
    Text = "Ataque total"
  },
  Task_21169_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_21169_Name = {
    Text = "Elegante e preciso"
  },
  Task_21170_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_21170_Name = {
    Text = "Elegante e preciso"
  },
  Task_21171_Desc = {
    Text = "Eliminar pelo menos 2 monstros em um turno de qualquer batalha"
  },
  Task_21171_Name = {Text = "Erradicar"},
  Task_21172_Desc = {
    Text = "Puxe pelo menos 3 cartas extras em 1 rodada na batalha final"
  },
  Task_21172_Name = {
    Text = "Comprar carta!"
  },
  Task_21173_Desc = {
    Text = "Despertar pelo menos 3 despertos"
  },
  Task_21173_Name = {
    Text = "Abraço infinito"
  },
  Task_21174_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_21174_Name = {
    Text = "Elegante e preciso"
  },
  Task_21176_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21176_Name = {
    Text = "Acabe rápido"
  },
  Task_21177_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21177_Name = {
    Text = "Acabe rápido"
  },
  Task_21178_Desc = {
    Text = "No máximo 2 cartas de sintoma ao passar"
  },
  Task_21178_Name = {
    Text = "Economia de energia"
  },
  Task_21179_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21179_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21180_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21180_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21181_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21181_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21182_Desc = {
    Text = "≤ 1 carta de sintoma ao concluir"
  },
  Task_21182_Name = {
    Text = "Economia de energia"
  },
  Task_21183_Desc = {
    Text = "No máximo 2 cartas de sintoma ao passar"
  },
  Task_21183_Name = {
    Text = "Economia de energia"
  },
  Task_21184_Desc = {
    Text = "Exploração 100% completa"
  },
  Task_21184_Name = {
    Text = "Vista da Névoa"
  },
  Task_21185_Desc = {
    Text = "Cause pelo menos 1000 de dano em um turno na batalha final"
  },
  Task_21185_Name = {
    Text = "Ataque total"
  },
  Task_21186_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21186_Name = {
    Text = "Acabe rápido"
  },
  Task_21187_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_21187_Name = {
    Text = "Acabe rápido"
  },
  Task_21188_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_21188_Name = {
    Text = "Acabe rápido"
  },
  Task_21189_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21189_Name = {
    Text = "Acabe rápido"
  },
  Task_21190_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21190_Name = {
    Text = "Acabe rápido"
  },
  Task_21191_Desc = {
    Text = "≤ 1 carta de sintoma ao concluir"
  },
  Task_21191_Name = {
    Text = "Economia de energia"
  },
  Task_21192_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_21192_Name = {
    Text = "Acabe rápido"
  },
  Task_21193_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_21193_Name = {
    Text = "Acabe rápido"
  },
  Task_21194_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_21194_Name = {
    Text = "Acabe rápido"
  },
  Task_21195_Desc = {
    Text = "Cause pelo menos 7300 de dano em um turno na batalha final"
  },
  Task_21195_Name = {
    Text = "Ataque total"
  },
  Task_21196_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_21196_Name = {
    Text = "Acabe rápido"
  },
  Task_21197_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_21197_Name = {
    Text = "Elegante e preciso"
  },
  Task_21198_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21198_Name = {
    Text = "Acabe rápido"
  },
  Task_21199_Desc = {
    Text = "Jogue pelo menos 4 cartas em 1 rodada na batalha final"
  },
  Task_21199_Name = {Text = "Minha vez"},
  Task_21200_Desc = {
    Text = "No máximo 3 cartas de sintoma ao passar"
  },
  Task_21200_Name = {
    Text = "Economia de energia"
  },
  Task_21201_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21201_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21202_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21202_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21203_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21203_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21204_Desc = {
    Text = "Concluir carregando pelo menos 2 criações"
  },
  Task_21204_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_21205_Desc = {
    Text = "No máximo 2 cartas de sintoma ao passar"
  },
  Task_21205_Name = {
    Text = "Economia de energia"
  },
  Task_21206_Desc = {
    Text = "Obtenha no mínimo 3 tipos de oração"
  },
  Task_21206_Name = {
    Text = "Marca Espiritual"
  },
  Task_21207_Desc = {
    Text = "Ter pelo menos 2 despertadores ao passar"
  },
  Task_21207_Name = {
    Text = "Abraço infinito"
  },
  Task_21208_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_21208_Name = {
    Text = "Elegante e preciso"
  },
  Task_21209_Desc = {
    Text = "Levar pelo menos 1 relíquia amaldiçoada ao passar"
  },
  Task_21209_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_21210_Desc = {
    Text = "Jogue pelo menos 4 cartas em 1 rodada na batalha final"
  },
  Task_21210_Name = {Text = "Minha vez"},
  Task_21211_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21211_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21212_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21212_Name = {
    Text = "Acabe rápido"
  },
  Task_21213_Desc = {
    Text = "Cause pelo menos 2500 de dano em um turno na batalha final"
  },
  Task_21213_Name = {
    Text = "Ataque total"
  },
  Task_21214_Desc = {
    Text = "Puxe pelo menos 5 cartas extras em 1 rodada na batalha final"
  },
  Task_21214_Name = {
    Text = "Comprar carta!"
  },
  Task_21215_Desc = {
    Text = "Jogue pelo menos 6 cartas em 1 rodada na batalha final"
  },
  Task_21215_Name = {Text = "Minha vez"},
  Task_21216_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_21216_Name = {
    Text = "Elegante e preciso"
  },
  Task_21217_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_21217_Name = {
    Text = "Elegante e preciso"
  },
  Task_21218_Desc = {
    Text = "Despertar todos os Despertos ao concluir"
  },
  Task_21218_Name = {
    Text = "Abraço infinito"
  },
  Task_21219_Desc = {
    Text = "Puxe pelo menos 3 cartas extras em 1 rodada na batalha final"
  },
  Task_21219_Name = {
    Text = "Comprar carta!"
  },
  Task_21220_Desc = {
    Text = "Despertar pelo menos 3 despertos"
  },
  Task_21220_Name = {
    Text = "Abraço infinito"
  },
  Task_21221_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_21221_Name = {
    Text = "Elegante e preciso"
  },
  Task_21222_Desc = {
    Text = "Levar pelo menos 1 relíquia amaldiçoada ao passar"
  },
  Task_21222_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_21223_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21223_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21224_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21224_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21225_Desc = {
    Text = "Eliminar pelo menos 2 monstros em um turno de qualquer batalha"
  },
  Task_21225_Name = {Text = "Erradicar"},
  Task_21226_Desc = {
    Text = "Concluir carregando pelo menos 2 criações"
  },
  Task_21226_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_21227_Desc = {
    Text = "Obtenha no mínimo 4 tipos diferentes de oração"
  },
  Task_21227_Name = {
    Text = "Marca Espiritual"
  },
  Task_21228_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21228_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21229_Desc = {
    Text = "Não usar junções para recuperar vida ao passar"
  },
  Task_21229_Name = {
    Text = "Pessoa sem fogo"
  },
  Task_21230_Desc = {
    Text = "Exploração 100% completa"
  },
  Task_21230_Name = {
    Text = "Vista da Névoa"
  },
  Task_21231_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21231_Name = {
    Text = "Acabe rápido"
  },
  Task_21232_Desc = {
    Text = "Recuperar vida sem usar junções no máximo 1 vez ao passar"
  },
  Task_21232_Name = {
    Text = "Pessoa sem fogo"
  },
  Task_21233_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21233_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21234_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21234_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21235_Desc = {
    Text = "Puxe pelo menos 4 cartas extras em 1 rodada na batalha final"
  },
  Task_21235_Name = {
    Text = "Comprar carta!"
  },
  Task_21236_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21236_Name = {
    Text = "Acabe rápido"
  },
  Task_21237_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21237_Name = {
    Text = "Acabe rápido"
  },
  Task_21238_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21238_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21239_Desc = {
    Text = "Use aliemus pelo menos 3 vezes em 1 rodada na batalha final"
  },
  Task_21239_Name = {
    Text = "Magia Letal"
  },
  Task_21240_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21240_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21241_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21241_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21242_Desc = {
    Text = "Vida ≥ 80% ao concluir"
  },
  Task_21242_Name = {
    Text = "Elegante e preciso"
  },
  Task_21243_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21243_Name = {
    Text = "Acabe rápido"
  },
  Task_21244_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21244_Name = {
    Text = "Acabe rápido"
  },
  Task_21245_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21245_Name = {
    Text = "Acabe rápido"
  },
  Task_21246_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21246_Name = {
    Text = "Acabe rápido"
  },
  Task_21247_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21247_Name = {
    Text = "Acabe rápido"
  },
  Task_21248_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21248_Name = {
    Text = "Acabe rápido"
  },
  Task_21249_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21249_Name = {
    Text = "Acabe rápido"
  },
  Task_21250_Desc = {
    Text = "Vença a batalha final em até 15 turnos"
  },
  Task_21250_Name = {
    Text = "Acabe rápido"
  },
  Task_21251_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21251_Name = {
    Text = "Acabe rápido"
  },
  Task_21252_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21252_Name = {
    Text = "Acabe rápido"
  },
  Task_21253_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21253_Name = {
    Text = "Acabe rápido"
  },
  Task_21254_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_21254_Name = {
    Text = "Elegante e preciso"
  },
  Task_21255_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21255_Name = {
    Text = "Acabe rápido"
  },
  Task_21256_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21256_Name = {
    Text = "Acabe rápido"
  },
  Task_21257_Desc = {
    Text = "Cause pelo menos 6000 de dano em um turno na batalha de elite"
  },
  Task_21257_Name = {
    Text = "Ataque total"
  },
  Task_21258_Desc = {
    Text = "Levar pelo menos 1 relíquia amaldiçoada ao passar"
  },
  Task_21258_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_21259_Desc = {
    Text = "Jogue pelo menos 5 cartas em 1 rodada na batalha final"
  },
  Task_21259_Name = {Text = "Minha vez"},
  Task_21260_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21260_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21261_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21261_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21262_Desc = {
    Text = "Obtenha no mínimo 4 tipos diferentes de oração"
  },
  Task_21262_Name = {
    Text = "Marca Espiritual"
  },
  Task_21263_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21263_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21264_Desc = {
    Text = "Concluir carregando pelo menos 2 criações"
  },
  Task_21264_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_21265_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21265_Name = {
    Text = "Acabe rápido"
  },
  Task_21266_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21266_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21267_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21267_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21268_Desc = {
    Text = "Despertar pelo menos 3 despertos"
  },
  Task_21268_Name = {
    Text = "Abraço infinito"
  },
  Task_21269_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21269_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21270_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21270_Name = {
    Text = "Acabe rápido"
  },
  Task_21271_Desc = {
    Text = "Concluir carregando pelo menos 5 criações"
  },
  Task_21271_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_21272_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21272_Name = {
    Text = "Acabe rápido"
  },
  Task_21273_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_21273_Name = {
    Text = "Acabe rápido"
  },
  Task_21274_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21274_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21275_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_21275_Name = {
    Text = "Acabe rápido"
  },
  Task_21276_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21276_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21277_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21277_Name = {
    Text = "Acabe rápido"
  },
  Task_21278_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21278_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21279_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21279_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21280_Desc = {
    Text = "Despertar todos os Despertos ao concluir"
  },
  Task_21280_Name = {
    Text = "Abraço infinito"
  },
  Task_21281_Desc = {
    Text = "No máximo 2 cartas de sintoma ao passar"
  },
  Task_21281_Name = {
    Text = "Economia de energia"
  },
  Task_21282_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21282_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21283_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21283_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21284_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21284_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21285_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21285_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21286_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21286_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21287_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21287_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21288_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21288_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21289_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21289_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21290_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21290_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21291_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21291_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21292_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21292_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21293_Desc = {
    Text = "Vença a batalha final em até 15 turnos"
  },
  Task_21293_Name = {
    Text = "Acabe rápido"
  },
  Task_21294_Desc = {
    Text = "Acumule pelo menos 60% da saúde máxima em escudo em 1 rodada na batalha final"
  },
  Task_21294_Name = {
    Text = "Corpo de Aço"
  },
  Task_21295_Desc = {
    Text = "Despertar todos os Despertos ao concluir"
  },
  Task_21295_Name = {
    Text = "Abraço infinito"
  },
  Task_21296_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_21296_Name = {
    Text = "Elegante e preciso"
  },
  Task_21297_Desc = {
    Text = "Puxe pelo menos 4 cartas extras em 1 rodada na batalha final"
  },
  Task_21297_Name = {
    Text = "Comprar carta!"
  },
  Task_21298_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_21298_Name = {
    Text = "Acabe rápido"
  },
  Task_21299_Desc = {
    Text = "Vença a batalha final em até 15 turnos"
  },
  Task_21299_Name = {
    Text = "Acabe rápido"
  },
  Task_21300_Desc = {
    Text = "Guinch guinch, guinch guinch......!!"
  },
  Task_21300_Name = {
    Text = "Guinch guinch"
  },
  Task_21301_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_21301_Name = {
    Text = "Aprovação perfeita"
  },
  Task_21401_Desc = {
    Text = "Jogue 50 cartas"
  },
  Task_21401_Name = {
    Text = "Treinamento diário"
  },
  Task_21794_Desc = {
    Text = "Login acumulado 3 dias"
  },
  Task_21795_Desc = {
    Text = "Login acumulado 7 dias"
  },
  Task_21821_Desc = {
    Text = "Pontuação inicial de 40, menos 5 pontos por turno após 3 turnos"
  },
  Task_21821_Name = {
    Text = "Turnos de elite <size=20><color=#747474>40 pontos iniciais, -5 pontos por turno após 3 turnos</color></size>"
  },
  Task_21822_Desc = {
    Text = "Pontuação inicial de 40, menos 2 pontos por passo após 40 passos ao concluir"
  },
  Task_21822_Name = {
    Text = "Passos acumulados  <size=20><color=#747474>40 pontos iniciais, -2 pontos por passo após 40</color></size>"
  },
  Task_21823_Desc = {
    Text = "Pontuação inicial de 600, menos 60 pontos por turno após 12 turnos"
  },
  Task_21823_Name = {
    Text = "Número de turnos na batalha final <size=20><color=#747474>600 pontos iniciais, -60 pontos por turno após 12 turnos</color></size>"
  },
  Task_21824_Desc = {
    Text = "Inicia com 30 pontos, perde 3 por turno após 2 turnos"
  },
  Task_21824_Name = {
    Text = "Turnos de Batalha <size=20><color=#747474>Início com 30 pontos, -3 pontos por turno após 2 turnos</color></size>"
  },
  Task_21907_Desc = {
    Text = "Despertar acumulado 50 vezes"
  },
  Task_21908_Desc = {
    Text = "Despertar acumulado 300 vezes"
  },
  Task_21914_Desc = {
    Text = "Nível de Investigação 40 Alcançado"
  },
  Task_21915_Desc = {
    Text = "Completar o Capítulo 1 da \"Opção de Investigação\""
  },
  Task_21916_Desc = {
    Text = "Nível de Investigação 30 Alcançado"
  },
  Task_21917_Desc = {
    Text = "Nível de Investigação 20 Alcançado"
  },
  Task_21918_Desc = {
    Text = "Nível de Investigação 50 Alcançado"
  },
  Task_22347_Desc = {
    Text = "Derrote uvhash"
  },
  Task_22347_Name = {Text = "Alvo"},
  Task_22348_Desc = {
    Text = "Augusto, controle seus impulsos"
  },
  Task_22348_Name = {Text = "Alvo"},
  Task_22349_Desc = {
    Text = "Proteger a Princesa"
  },
  Task_22349_Name = {Text = "Alvo"},
  Task_22350_Desc = {
    Text = "Pare Auguste"
  },
  Task_22350_Name = {Text = "Alvo"},
  Task_22351_Desc = {
    Text = "Encontre Agrippa"
  },
  Task_22351_Name = {Text = "Alvo"},
  Task_22352_Desc = {
    Text = "Evitar tempestades de areia"
  },
  Task_22352_Name = {Text = "Alvo"},
  Task_22353_Desc = {
    Text = "Proteja Erica"
  },
  Task_22353_Name = {Text = "Alvo"},
  Task_22354_Desc = {
    Text = "Encontre Erica"
  },
  Task_22354_Name = {Text = "Alvo"},
  Task_22355_Desc = {
    Text = "Acompanhe Uvhash"
  },
  Task_22355_Name = {Text = "Alvo"},
  Task_22356_Desc = {
    Text = "Repele os escravos furiosos"
  },
  Task_22356_Name = {Text = "Alvo"},
  Task_22358_Desc = {
    Text = "Escudo que sobrepõe 50% da vida máxima"
  },
  Task_22358_Name = {
    Text = "Proteção da Vida II"
  },
  Task_22359_Desc = {
    Text = "Escudo que sobrepõe 30% da vida máxima"
  },
  Task_22359_Name = {
    Text = "Proteção da Vida I"
  },
  Task_22380_Desc = {
    Text = "Encontre 10 pontos de precipitação no Capítulo 5 da história principal \"@1@2\""
  },
  Task_22380_Desc2 = {
    Text = "Encontre 10 pontos de precipitação no Capítulo 5 da história principal \"Olho da Tempestade\""
  },
  Task_22380_Name2 = {
    Text = "Sussurros ocultos V"
  },
  Task_22381_Desc = {
    Text = "Conclua 600 vezes Garganta de Schwarzschild"
  },
  Task_22381_Name = {
    Text = "Visão Curvada V"
  },
  Task_22382_Desc = {
    Text = "Conclua 100 vezes Garganta de Schwarzschild"
  },
  Task_22382_Name = {
    Text = "Visão Curvada II"
  },
  Task_22383_Desc = {
    Text = "Conclua 50 vezes Garganta de Schwarzschild"
  },
  Task_22383_Name = {
    Text = "Visão Curvada"
  },
  Task_22384_Desc = {
    Text = "Conclua 400 vezes Garganta de Schwarzschild"
  },
  Task_22384_Name = {
    Text = "Visão Curvada IV"
  },
  Task_22385_Desc = {
    Text = "Conclua 200 vezes Garganta de Schwarzschild"
  },
  Task_22385_Name = {
    Text = "Visão Curvada III"
  },
  Task_22387_Desc = {
    Text = "Concluir o evento de investigação\"@1@2\""
  },
  Task_22387_Desc2 = {
    Text = "Concluir o evento de investigação\"Olho da Tempestade\""
  },
  Task_22387_Name2 = {
    Text = "Triângulo Perdido"
  },
  Task_22388_Desc = {
    Text = "Ressoe 3 vezes no evento de investigação \"@1@2\""
  },
  Task_22388_Desc2 = {
    Text = "Ressoe 3 vezes no evento de investigação \"Olho da Tempestade\""
  },
  Task_22388_Name2 = {
    Text = "Eco do desespero"
  },
  Task_22389_Desc = {
    Text = "Concluir o evento de investigação\"Olho da Tempestade\"em dificuldade difícil"
  },
  Task_22389_Name = {
    Text = "Triângulo Perdido · Difícil"
  },
  Task_22390_Desc = {
    Text = "Ressoe 7 vezes no evento de investigação \"@1@2\""
  },
  Task_22390_Desc2 = {
    Text = "Ressoe 7 vezes no evento de investigação \"Olho da Tempestade\""
  },
  Task_22390_Name2 = {
    Text = "Eco do desespero III"
  },
  Task_22391_Desc = {
    Text = "Ressoe 6 vezes no evento de investigação \"@1@2\""
  },
  Task_22391_Desc2 = {
    Text = "Ressoe 6 vezes no evento de investigação \"Olho da Tempestade\""
  },
  Task_22391_Name2 = {
    Text = "Eco do desespero II"
  },
  Task_22392_Desc = {
    Text = "Ressoe 10 vezes no evento de investigação \"@1@2\""
  },
  Task_22392_Desc2 = {
    Text = "Ressoe 10 vezes no evento de investigação \"Olho da Tempestade\""
  },
  Task_22392_Name2 = {
    Text = "Eco do desespero IV"
  },
  Task_23613_Desc = {
    Text = "Procurar Dafodil"
  },
  Task_23613_Name = {Text = "Alvo"},
  Task_23614_Desc = {
    Text = "Ir para o Shopping"
  },
  Task_23614_Name = {Text = "Alvo"},
  Task_23615_Desc = {
    Text = "Conclua a filmagem"
  },
  Task_23615_Name = {Text = "Alvo"},
  Task_23616_Desc = {
    Text = "Voltar ao local do evento"
  },
  Task_23616_Name = {Text = "Alvo"},
  Task_23617_Desc = {
    Text = "Realizar filmagem"
  },
  Task_23617_Name = {Text = "Alvo"},
  Task_23618_Desc = {
    Text = "Saída para Coleta de Material"
  },
  Task_23618_Name = {Text = "Alvo"},
  Task_23619_Desc = {
    Text = "Repele o inimigo"
  },
  Task_23619_Name = {Text = "Alvo"},
  Task_23620_Desc = {
    Text = "Visite o Sanatório"
  },
  Task_23620_Name = {Text = "Alvo"},
  Task_23646_Desc = {
    Text = "Despertar acumulado 1000 vezes"
  },
  Task_23708_Desc = {
    Text = "Puxe 5 cartas extras em 1 rodada na batalha final, obtenha 100 pontos"
  },
  Task_23708_Name = {
    Text = "Mais uma vez, mais uma vez <size=20><color=#747474>Na batalha final, compre 5 cartas extras em um turno</color></size>"
  },
  Task_23709_Desc = {
    Text = "Obtém 5 relíquias de ouro, ganha 100 pontos"
  },
  Task_23709_Name = {
    Text = "Brilhante como ouro <size=20><color=#747474>obtenha 5 relíquias de ouro</color></size>"
  },
  Task_23710_Desc = {
    Text = "Obtém 2 relíquias amaldiçoadas, ganha 100 pontos"
  },
  Task_23710_Name = {
    Text = "Tesouro dos Estranhos  <size=20><color=#747474>Adquire 2 relíquias amaldiçoadas</color></size>"
  },
  Task_23711_Desc = {
    Text = "Jogue 7 cartas em 1 rodada na batalha final para obter 100 pontos"
  },
  Task_23711_Name = {
    Text = "Meu turno <size=20><color=#747474>Na batalha final, eu joguei 7 cartas em um turno</color></size>"
  },
  Task_23712_Desc = {
    Text = "Despertar 4 despertos, ganhe 100 pontos"
  },
  Task_23712_Name = {
    Text = "Momento do Despertar <size=20><color=#747474>Despertar 4 despertos</color></size>"
  },
  Task_23713_Desc = {
    Text = "Ganhe 3 aritméticas extras em 1 rodada na batalha final, obtenha 100 pontos"
  },
  Task_23713_Name = {
    Text = "Estratégia divina <size=20><color=#747474>ganha 3 pontos de aritmética a cada turno da batalha final</color></size>"
  },
  Task_23714_Desc = {
    Text = "Use pelo menos 3 vezes aliemus em 1 rodada na batalha final para obter 100 pontos"
  },
  Task_23714_Name = {
    Text = "Magia fatal  <size=20><color=#747474>Usar pelo menos 3 vezes a elevação de loucura em um turno final</color></size>"
  },
  Task_23715_Desc = {
    Text = "Obtém 11 orações, ganha 100 pontos"
  },
  Task_23715_Name = {
    Text = "Poder da oração <size=20><color=#747474>Obtenha 11 orações</color></size>"
  },
  Task_23716_Desc = {
    Text = "Causar dano equivalente a 50% da saúde máxima do chefe em 1 rodada na batalha final, obtenha 100 pontos"
  },
  Task_23716_Name = {
    Text = "A impureza da chegada <size=20><color=#747474>dano superior a 50% da vida máxima do chefe em um turno da batalha final</color></size>"
  },
  Task_23717_Desc = {
    Text = "Obtém 9 tipos diferentes de oraçōes, ganha 100 pontos"
  },
  Task_23717_Name = {
    Text = "Coleção de orações <size=20><color=#747474>Obtenha 9 orações diferentes</color></size>"
  },
  Task_23718_Desc = {
    Text = "Ganho de escudo equivalente a 80% da saúde máxima em 1 rodada na batalha final, obtenha 100 pontos"
  },
  Task_23718_Name = {
    Text = "Corpo de aço <size=20><color=#747474>obtenha um escudo de 80% da saúde máxima em uma rodada da batalha final</color></size>"
  },
  Task_23719_Desc = {
    Text = "Ter pelo menos 4 cartas de sintoma ao passar, ganhando 100 pontos"
  },
  Task_23719_Name = {
    Text = "Doença terminal  <size=20><color=#747474>Ao completar, o número de cartas de sintoma deve ser de pelo menos 4</color></size>"
  },
  Task_23720_Desc = {
    Text = "Use aliemus em todas as rodadas na batalha final, obtenha 100 pontos"
  },
  Task_23720_Name = {
    Text = "Performances aterrorizantes <size=20><color=#747474>batalha final usa loucura todos os turnos</color></size>"
  },
  Task_23721_Desc = {
    Text = "Obtenha 7 Criações, ganhe 100 pontos"
  },
  Task_23721_Name = {
    Text = "Retorno triunfante <size=20><color=#747474>Obter 7 criações</color></size>"
  },
  Task_23722_Desc = {
    Text = "Eliminar 4 inimigos em um turno de qualquer batalha, ganhe 100 pontos"
  },
  Task_23722_Name = {
    Text = "Imperdoável <size=20><color=#747474>Elimine 4 inimigos em um turno em qualquer batalha</color></size>"
  },
  Task_23789_Desc = {
    Text = "Login acumulado 30 dias"
  },
  Task_23868_Desc = {
    Text = "Obtém 5 vitórias em traphase"
  },
  Task_23868_Name = {
    Text = "Recompensa semanal"
  },
  Task_23869_Desc = {
    Text = "O nível do jogo de fase alcançou experiência sênior I"
  },
  Task_23873_Desc = {
    Text = "Causar dano equivalente a 30% da saúde máxima do chefe em 1 rodada na batalha final, obtenha 100 pontos"
  },
  Task_23873_Name = {
    Text = "A impureza da chegada <size=20><color=#747474>dano superior a 30% da vida máxima do chefe em um turno da batalha final</color></size>"
  },
  Task_23874_Desc = {
    Text = "Obtém 5 relíquias de ouro ou amaldiçoadas, ganha 100 pontos"
  },
  Task_23874_Name = {
    Text = "Bom ou ruim <size=20><color=#747474>ganhe 5 relíquias ou relíquias amaldiçoadas, ganhe 100 pontos</color></size>"
  },
  Task_23875_Desc = {
    Text = "Obtém 8 tipos diferentes de oraçōes, ganha 100 pontos"
  },
  Task_23875_Name = {
    Text = "Coleção de orações <size=20><color=#747474>Obtenha 8 orações diferentes</color></size>"
  },
  Task_23876_Desc = {
    Text = "Ganhe 10 orações, obtenha 100 pontos"
  },
  Task_23876_Name = {
    Text = "Poder da oração <size=20><color=#747474>Obtenha 10 orações</color></size>"
  },
  Task_23877_Desc = {
    Text = "Use pelo menos 4 vezes aliemus em 1 rodada na batalha final para obter 100 pontos"
  },
  Task_23877_Name = {
    Text = "Magia fatal  <size=20><color=#747474>Usar pelo menos 4 vezes a elevação de loucura em um turno final</color></size>"
  },
  Task_23878_Desc = {
    Text = "Eliminar 3 inimigos em um turno de qualquer batalha, ganhe 100 pontos"
  },
  Task_23878_Name = {
    Text = "Imperdoável <size=20><color=#747474>Elimine 3 inimigos em um turno em qualquer batalha</color></size>"
  },
  Task_23879_Desc = {
    Text = "Obtenha 8 Criações, ganhe 100 pontos"
  },
  Task_23879_Name = {
    Text = "Retorno triunfante <size=20><color=#747474>Obter 8 criações</color></size>"
  },
  Task_23885_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_23886_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_23887_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_23888_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_23889_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_23890_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_23891_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_23892_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_23893_Desc = {
    Text = "Concluir a Navegação na consciência \"Descendente Pálido\" em modo normal"
  },
  Task_23893_Name = {
    Text = "Recompensa de conclusão"
  },
  Task_23894_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_23895_Desc = {
    Text = "Conclua o Registro de Tarefa \"Sombra da Chuva\" em modo normal"
  },
  Task_23895_Name = {
    Text = "Recompensa de conclusão"
  },
  Task_23896_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_24139_Desc = {
    Text = "Concluir carregando pelo menos 5 criações"
  },
  Task_24139_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_24140_Desc = {
    Text = "Jogue pelo menos 6 cartas em 1 rodada na batalha final"
  },
  Task_24140_Name = {Text = "Minha vez"},
  Task_24141_Desc = {
    Text = "Concluir carregando pelo menos 5 criações"
  },
  Task_24141_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_24142_Desc = {
    Text = "Jogue pelo menos 6 cartas em 1 rodada na batalha final"
  },
  Task_24142_Name = {Text = "Minha vez"},
  Task_24177_Desc = {
    Text = "Fugir da sala de energia"
  },
  Task_24177_Name = {Text = "Alvo"},
  Task_24403_Desc = {
    Text = "Alcance a Carruagem Suspeita"
  },
  Task_24403_Name = {Text = "Alvo"},
  Task_24404_Desc = {
    Text = "Evitar o olhar de \"N\""
  },
  Task_24404_Name = {Text = "Alvo"},
  Task_24405_Desc = {
    Text = "Procure o convite de \"nome de rosa\""
  },
  Task_24405_Name = {Text = "Alvo"},
  Task_24406_Desc = {
    Text = "Entrando no domínio artificial, voltando ao dia do incidente"
  },
  Task_24406_Name = {Text = "Alvo"},
  Task_24407_Desc = {
    Text = "Capture o homem suspeito"
  },
  Task_24407_Name = {Text = "Alvo"},
  Task_24408_Desc = {
    Text = "Alcance a Dama Karen"
  },
  Task_24408_Name = {Text = "Alvo"},
  Task_24409_Desc = {
    Text = "Resista ao ataque da sombra misteriosa"
  },
  Task_24409_Name = {Text = "Alvo"},
  Task_24410_Desc = {
    Text = "Resista ao ataque da sombra mascarada"
  },
  Task_24410_Name = {Text = "Alvo"},
  Task_24411_Desc = {
    Text = "Capturar o Sr. Lambert"
  },
  Task_24411_Name = {Text = "Alvo"},
  Task_24412_Desc = {
    Text = "Repele o monstro corroído"
  },
  Task_24412_Name = {Text = "Alvo"},
  Task_24457_Desc = {
    Text = "Use pelo menos 3/4 vezes aliemus em 1 rodada na batalha final para obter 50/100 pontos"
  },
  Task_24457_Name = {
    Text = "Magia fatal<size=20><color=#747474>Usar pelo menos 3 vezes a elevação de loucura em um turno final</color></size>"
  },
  Task_24458_Desc = {
    Text = "Obtém 7/9/11 oraçōes, ganha 30/60/100 pontos"
  },
  Task_24458_Name = {
    Text = "Poder da oração <size=20><color=#747474>Obtenha 7 orações</color></size>"
  },
  Task_24459_Desc = {
    Text = "Obtém 4/5/6 relíquias de ouro, ganha 30/60/100 pontos"
  },
  Task_24459_Name = {
    Text = "Brilhante como ouro<size=20><color=#747474>obtenha 5 relíquias de ouro</color></size>"
  },
  Task_24460_Desc = {
    Text = "Obtém 4/5/6 relíquias de ouro, ganha 30/60/100 pontos"
  },
  Task_24460_Name = {
    Text = "Brilhante como ouro<size=20><color=#747474>obtenha 4 relíquias de ouro</color></size>"
  },
  Task_24461_Desc = {
    Text = "Obtém 4/5/6 relíquias de ouro ou amaldiçoadas, ganha 30/60/100 pontos"
  },
  Task_24461_Name = {
    Text = "Bom ou ruim <size=20><color=#747474>ganhe 6 relíquias ou relíquias amaldiçoadas</color></size>"
  },
  Task_24462_Desc = {
    Text = "Obtém 4/5/6 relíquias de ouro ou amaldiçoadas, ganha 30/60/100 pontos"
  },
  Task_24462_Name = {
    Text = "Bom ou ruim <size=20><color=#747474>ganhe 4 relíquias ou relíquias amaldiçoadas</color></size>"
  },
  Task_24463_Desc = {
    Text = "Obtém 4/5/6 relíquias de ouro ou amaldiçoadas, ganha 30/60/100 pontos"
  },
  Task_24463_Name = {
    Text = "Bom ou ruim <size=20><color=#747474>ganhe 5 relíquias ou relíquias amaldiçoadas</color></size>"
  },
  Task_24464_Desc = {
    Text = "Obtém 7/9/11 oraçōes, ganha 30/60/100 pontos"
  },
  Task_24464_Name = {
    Text = "Poder da oração <size=20><color=#747474>Obtenha 9 orações</color></size>"
  },
  Task_24465_Desc = {
    Text = "Despertar 3/4 despertos, ganhe 50/100 pontos"
  },
  Task_24465_Name = {
    Text = "Momento do Despertar<size=20><color=#747474>Despertar 3 despertos</color></size>"
  },
  Task_24466_Desc = {
    Text = "Jogue 5/7/9 cartas em 1 rodada na batalha final para obter 30/60/100 pontos"
  },
  Task_24466_Name = {
    Text = "Meu turno <size=20><color=#747474>Na batalha final, eu joguei 9 cartas em um turno</color></size>"
  },
  Task_24467_Desc = {
    Text = "Despertar 3/4 despertos, ganhe 50/100 pontos"
  },
  Task_24467_Name = {
    Text = "Momento do Despertar<size=20><color=#747474>Despertar 4 despertos</color></size>"
  },
  Task_24468_Desc = {
    Text = "Use pelo menos 3/4 vezes aliemus em 1 rodada na batalha final para obter 50/100 pontos"
  },
  Task_24468_Name = {
    Text = "Magia fatal<size=20><color=#747474>Usar pelo menos 4 vezes a elevação de loucura em um turno final</color></size>"
  },
  Task_24469_Desc = {
    Text = "Ganhe 2/3/4 aritméticas extras em 1 rodada na batalha final, obtenha 30/60/100 pontos"
  },
  Task_24469_Name = {
    Text = "Estratégia divina<size=20><color=#747474>ganha 2 pontos de aritmética a cada turno da batalha final</color></size>"
  },
  Task_24470_Desc = {
    Text = "Ganhe 2/3/4 aritméticas extras em 1 rodada na batalha final, obtenha 30/60/100 pontos"
  },
  Task_24470_Name = {
    Text = "Estratégia divina<size=20><color=#747474>ganha 3 pontos de aritmética a cada turno da batalha final</color></size>"
  },
  Task_24471_Desc = {
    Text = "Ter pelo menos 3/4 cartas de sintoma ao passar, ganhando 50/100 pontos"
  },
  Task_24471_Name = {
    Text = "Doença terminal<size=20><color=#747474>Ao completar, o número de cartas de sintoma deve ser de pelo menos 3</color></size>"
  },
  Task_24472_Desc = {
    Text = "Ter pelo menos 3/4 cartas de sintoma ao passar, ganhando 50/100 pontos"
  },
  Task_24472_Name = {
    Text = "Doença terminal<size=20><color=#747474>Ao completar, o número de cartas de sintoma deve ser de pelo menos 4</color></size>"
  },
  Task_24473_Desc = {
    Text = "Ganhe 2/3/4 aritméticas extras em 1 rodada na batalha final, obtenha 30/60/100 pontos"
  },
  Task_24473_Name = {
    Text = "Estratégia divina<size=20><color=#747474>ganha 4 pontos de aritmética a cada turno da batalha final</color></size>"
  },
  Task_24474_Desc = {
    Text = "Concluir com no máximo 2/1 cartas de despertar, obter 50/100 pontos"
  },
  Task_24474_Name = {
    Text = "Ignorado <size=20><color=#747474>Durante a conclusão, um despertador não pode ter mais de 2 cartões</color></size>"
  },
  Task_24475_Desc = {
    Text = "Use aliemus por 3/4/5 rodadas consecutivas, obtenha 30/60/100 pontos"
  },
  Task_24475_Name = {
    Text = "Performances aterrorizantes <size=20><color=#747474>batalha final usa loucura por 5 turnos consecutivos</color></size>"
  },
  Task_24476_Desc = {
    Text = "Concluir com no máximo 2/1 cartas de despertar, obter 50/100 pontos"
  },
  Task_24476_Name = {
    Text = "Ignorado <size=20><color=#747474>Durante a conclusão, um despertador não pode ter mais de 1 cartão</color></size>"
  },
  Task_24477_Desc = {
    Text = "Use aliemus por 3/4/5 rodadas consecutivas, obtenha 30/60/100 pontos"
  },
  Task_24477_Name = {
    Text = "Performances aterrorizantes <size=20><color=#747474>batalha final usa loucura por 4 turnos consecutivos</color></size>"
  },
  Task_24478_Desc = {
    Text = "Obtenha 6/7/8 Criações, ganhe 30/60/100 pontos"
  },
  Task_24478_Name = {
    Text = "Retorno triunfante <size=20><color=#747474>Obter 7 criações</color></size>"
  },
  Task_24479_Desc = {
    Text = "Obtenha 6/7/8 Criações, ganhe 30/60/100 pontos"
  },
  Task_24479_Name = {
    Text = "Retorno triunfante <size=20><color=#747474>Obter 6 criações</color></size>"
  },
  Task_24480_Desc = {
    Text = "Ganho de escudo equivalente a 25%/50%/75% da saúde máxima em 1 rodada na batalha final, obtenha 30/60/100 pontos"
  },
  Task_24480_Name = {
    Text = "Corpo de aço<size=20><color=#747474>obtenha um escudo de 25% da saúde máxima em uma rodada da batalha final</color></size>"
  },
  Task_24481_Desc = {
    Text = "Causar dano equivalente a 20%/30%/40% da saúde máxima do chefe em 1 rodada na batalha final, obtenha 30/60/100 pontos"
  },
  Task_24481_Name = {
    Text = "A impureza da chegada <size=20><color=#747474>dano superior a 30% da vida máxima do chefe em um turno da batalha final</color></size>"
  },
  Task_24482_Desc = {
    Text = "Obtenha 6/7/8 Criações, ganhe 30/60/100 pontos"
  },
  Task_24482_Name = {
    Text = "Retorno triunfante <size=20><color=#747474>Obter 8 criações</color></size>"
  },
  Task_24483_Desc = {
    Text = "Obtém 5/7/9 tipos diferentes de oraçōes, ganha 30/60/100 pontos"
  },
  Task_24483_Name = {
    Text = "Coleção de orações <size=20><color=#747474>Obtenha 9 orações diferentes</color></size>"
  },
  Task_24484_Desc = {
    Text = "Obtém 5/7/9 tipos diferentes de oraçōes, ganha 30/60/100 pontos"
  },
  Task_24484_Name = {
    Text = "Coleção de orações <size=20><color=#747474>Obtenha 5 orações diferentes</color></size>"
  },
  Task_24485_Desc = {
    Text = "Obtém 5/7/9 tipos diferentes de oraçōes, ganha 30/60/100 pontos"
  },
  Task_24485_Name = {
    Text = "Coleção de orações <size=20><color=#747474>Obtenha 7 orações diferentes</color></size>"
  },
  Task_24486_Desc = {
    Text = "Obtém 4/5/6 relíquias de ouro, ganha 30/60/100 pontos"
  },
  Task_24486_Name = {
    Text = "Brilhante como ouro<size=20><color=#747474>obtenha 6 relíquias de ouro</color></size>"
  },
  Task_24487_Desc = {
    Text = "Use aliemus por 3/4/5 rodadas consecutivas, obtenha 30/60/100 pontos"
  },
  Task_24487_Name = {
    Text = "Performances aterrorizantes <size=20><color=#747474>batalha final usa loucura por 3 turnos consecutivos</color></size>"
  },
  Task_24488_Desc = {
    Text = "Obtém 2/3 relíquias amaldiçoadas, ganha 50/100 pontos"
  },
  Task_24488_Name = {
    Text = "Tesouro dos Estranhos<size=20><color=#747474>Adquire 3 relíquias amaldiçoadas</color></size>"
  },
  Task_24489_Desc = {
    Text = "Obtém 2/3 relíquias amaldiçoadas, ganha 50/100 pontos"
  },
  Task_24489_Name = {
    Text = "Tesouro dos Estranhos<size=20><color=#747474>Adquire 2 relíquias amaldiçoadas</color></size>"
  },
  Task_24490_Desc = {
    Text = "Ganho de escudo equivalente a 25%/50%/75% da saúde máxima em 1 rodada na batalha final, obtenha 30/60/100 pontos"
  },
  Task_24490_Name = {
    Text = "Corpo de aço<size=20><color=#747474>obtenha um escudo de 50% da saúde máxima em uma rodada da batalha final</color></size>"
  },
  Task_24491_Desc = {
    Text = "Jogue 5/7/9 cartas em 1 rodada na batalha final para obter 30/60/100 pontos"
  },
  Task_24491_Name = {
    Text = "Meu turno <size=20><color=#747474>Na batalha final, eu joguei 7 cartas em um turno</color></size>"
  },
  Task_24492_Desc = {
    Text = "Obtém 7/9/11 oraçōes, ganha 30/60/100 pontos"
  },
  Task_24492_Name = {
    Text = "Poder da oração <size=20><color=#747474>Obtenha 11 orações</color></size>"
  },
  Task_24493_Desc = {
    Text = "Jogue 5/7/9 cartas em 1 rodada na batalha final para obter 30/60/100 pontos"
  },
  Task_24493_Name = {
    Text = "Meu turno <size=20><color=#747474>Na batalha final, eu joguei 5 cartas em um turno</color></size>"
  },
  Task_24494_Desc = {
    Text = "Causar dano equivalente a 20%/30%/40% da saúde máxima do chefe em 1 rodada na batalha final, obtenha 30/60/100 pontos"
  },
  Task_24494_Name = {
    Text = "A impureza da chegada <size=20><color=#747474>dano superior a 40% da vida máxima do chefe em um turno da batalha final</color></size>"
  },
  Task_24495_Desc = {
    Text = "Ganho de escudo equivalente a 25%/50%/75% da saúde máxima em 1 rodada na batalha final, obtenha 30/60/100 pontos"
  },
  Task_24495_Name = {
    Text = "Corpo de aço<size=20><color=#747474>obtenha um escudo de 75% da saúde máxima em uma rodada da batalha final</color></size>"
  },
  Task_24496_Desc = {
    Text = "Causar dano equivalente a 20%/30%/40% da saúde máxima do chefe em 1 rodada na batalha final, obtenha 30/60/100 pontos"
  },
  Task_24496_Name = {
    Text = "A impureza da chegada <size=20><color=#747474>dano superior a 20% da vida máxima do chefe em um turno da batalha final</color></size>"
  },
  Task_24497_Desc = {
    Text = "Eliminar 3/4 inimigos em um turno de qualquer batalha, ganhe 50/100 pontos"
  },
  Task_24497_Name = {
    Text = "Imperdoável<size=20><color=#747474>Elimine 4 inimigos em um turno de batalha</color></size>"
  },
  Task_24498_Desc = {
    Text = "Puxe 4/5/6 cartas extras em 1 rodada na batalha final, obtenha 30/60/100 pontos"
  },
  Task_24498_Name = {
    Text = "Mais uma vez, mais uma vez <size=20><color=#747474>Na batalha final, compre 5 cartas extras em um turno</color></size>"
  },
  Task_24499_Desc = {
    Text = "Puxe 4/5/6 cartas extras em 1 rodada na batalha final, obtenha 30/60/100 pontos"
  },
  Task_24499_Name = {
    Text = "Mais uma vez, mais uma vez <size=20><color=#747474>Na batalha final, compre 4 cartas extras em um turno</color></size>"
  },
  Task_24500_Desc = {
    Text = "Eliminar 3/4 inimigos em um turno de qualquer batalha, ganhe 50/100 pontos"
  },
  Task_24500_Name = {
    Text = "Imperdoável <size=20><color=#747474>Elimine 3 inimigos em um turno em qualquer batalha</color></size>"
  },
  Task_24501_Desc = {
    Text = "Puxe 4/5/6 cartas extras em 1 rodada na batalha final, obtenha 30/60/100 pontos"
  },
  Task_24501_Name = {
    Text = "Mais uma vez, mais uma vez <size=20><color=#747474>Na batalha final, compre 6 cartas extras em um turno</color></size>"
  },
  Task_24534_Desc = {
    Text = "Persiga Ramona"
  },
  Task_24534_Name = {Text = "Alvo"},
  Task_25013_Desc = {
    Text = "Conclua o Registro de Tarefa \"Louvor das Rosas\" em modo normal"
  },
  Task_25013_Name = {
    Text = "Recompensa de conclusão"
  },
  Task_25014_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_25015_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_25016_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_25017_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_25018_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_25019_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_25020_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_25021_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_25022_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_25023_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_25024_Desc = {
    Text = "Concluir a Navegação na consciência \"Um passo de distância\" em modo normal"
  },
  Task_25024_Name = {
    Text = "Recompensa de conclusão"
  },
  Task_25164_Desc = {
    Text = "Siga Ramona"
  },
  Task_25164_Name = {Text = "Alvo"},
  Task_25167_Desc = {
    Text = "Entrar na mansão misteriosa"
  },
  Task_25167_Name = {Text = "Alvo"},
  Task_25168_Desc = {
    Text = "Voltar ao camarote da Sra. Sorel"
  },
  Task_25168_Name = {Text = "Alvo"},
  Task_34729_Desc = {
    Text = "Mistério do roteiro · Dimensão"
  },
  Task_34731_Desc = {
    Text = "Mistério do roteiro · Caos"
  },
  Task_34734_Desc = {
    Text = "Registro da força-tarefa"
  },
  Task_34737_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_34740_Desc = {
    Text = "Mistério do roteiro · Mar profundo"
  },
  Task_34741_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_34742_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_34743_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_34744_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_34745_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_34746_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_34748_Desc = {
    Text = "Mistério do roteiro · Carne"
  },
  Task_34750_Desc = {
    Text = "Conclua todas as missões de \"Registro de Tarefa\""
  },
  Task_34942_Desc = {
    Text = "Use um despertador do Domínio do Caos para acumular 25 usos do comando-chave em \"Mistério do Roteiro\""
  },
  Task_34943_Desc = {
    Text = "No \"Mistério do Roteiro\", obtenha 50 \"embriões\""
  },
  Task_34944_Desc = {
    Text = "No \"Mistério do Roteiro\", entre em rodadas ultra 10 vezes"
  },
  Task_34945_Desc = {
    Text = "No \"Mistério do Roteiro\", use ataques de tentáculos 250 vezes"
  },
  Task_34946_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer uma vez em \"Mistério do Roteiro\""
  },
  Task_34947_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer 1 vez no \"Mistério do Roteiro\""
  },
  Task_34948_Desc = {
    Text = "No \"Mistério do Roteiro\", use ataques de tentáculos 100 vezes"
  },
  Task_34949_Desc = {
    Text = "No \"Mistério do Roteiro\", entre em rodadas ultra 5 vezes"
  },
  Task_34950_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer uma vez em \"Mistério do Roteiro\""
  },
  Task_34951_Desc = {
    Text = "No \"Mistério do Roteiro\", obtenha 15 \"embriões\""
  },
  Task_34952_Desc = {
    Text = "Use um despertador do Domínio do Caos para acumular 10 usos do comando-chave em \"Mistério do Roteiro\""
  },
  Task_34953_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer uma vez em \"Mistério do Roteiro\""
  },
  Task_35262_Desc = {
    Text = "Completar todas as tarefas do reino de \"mistério do roteiro\""
  },
  Task_35263_Desc = {
    Text = "Capítulo Final"
  },
  Task_35808_Desc = {
    Text = "Consumir um total de 500 rosa dourada"
  },
  Task_35808_Name = {
    Text = "Esbanjar dinheiro"
  },
  Task_36141_Desc = {
    Text = "Ressoe 6 vezes no evento de investigação \"@1@2\""
  },
  Task_36141_Desc2 = {
    Text = "Na investigação do evento \"estrelas distorcidas\", houve ressonância 6 vezes"
  },
  Task_36141_Name2 = {
    Text = "Eco do desejo II"
  },
  Task_36142_Desc = {
    Text = "Concluir o evento de investigação\"@1@2\""
  },
  Task_36142_Desc2 = {
    Text = "Complete o evento de investigação \"Estrelas distorcidas\""
  },
  Task_36142_Name2 = {
    Text = "Recusar chamada"
  },
  Task_36143_Desc = {
    Text = "Ressoe 3 vezes no evento de investigação \"@1@2\""
  },
  Task_36143_Desc2 = {
    Text = "Na investigação do evento \"estrelas distorcidas\", houve ressonância 3 vezes"
  },
  Task_36143_Name2 = {
    Text = "Eco do desejo"
  },
  Task_36144_Desc = {
    Text = "Complete a dificuldade difícil do evento de investigação \"Estrelas distorcidas\""
  },
  Task_36144_Name = {
    Text = "Recusar chamada - Difícil"
  },
  Task_36145_Desc = {
    Text = "Ressoe 8 vezes no evento de investigação \"@1@2\""
  },
  Task_36145_Desc2 = {
    Text = "Na investigação do evento \"estrelas distorcidas\", houve ressonância 8 vezes"
  },
  Task_36145_Name2 = {
    Text = "Eco do desejo III"
  },
  Task_36155_Desc = {
    Text = "Cobertura para o capitão pilotar"
  },
  Task_36155_Name = {Text = "Alvo"},
  Task_36156_Desc = {
    Text = "Entrando na sala de energia"
  },
  Task_36156_Name = {Text = "Alvo"},
  Task_36157_Desc = {
    Text = "Procurar companheiros"
  },
  Task_36157_Name = {Text = "Alvo"},
  Task_36158_Desc = {
    Text = "Resistir à ofensiva dos marinheiros"
  },
  Task_36158_Name = {Text = "Alvo"},
  Task_36159_Desc = {
    Text = "Aproximar-se do \"Santo Bebê\""
  },
  Task_36159_Name = {Text = "Alvo"},
  Task_36160_Desc = {
    Text = "Resistir ao ataque"
  },
  Task_36160_Name = {Text = "Alvo"},
  Task_36161_Desc = {
    Text = "Voltar à cabine"
  },
  Task_36161_Name = {Text = "Alvo"},
  Task_36162_Desc = {
    Text = "Repele o inimigo"
  },
  Task_36162_Name = {Text = "Alvo"},
  Task_36163_Desc = {
    Text = "Ir para a Cabine de Pilotagem"
  },
  Task_36163_Name = {Text = "Alvo"},
  Task_36164_Desc = {
    Text = "Ir para a Sala de Energia"
  },
  Task_36164_Name = {Text = "Alvo"},
  Task_36169_Desc = {
    Text = "Ir para a Praça"
  },
  Task_36169_Name = {Text = "Alvo"},
  Task_36316_Desc = {
    Text = "No máximo 2 cartas de sintoma ao passar"
  },
  Task_36316_Name = {
    Text = "Economia de energia"
  },
  Task_36317_Desc = {
    Text = "No máximo 2 cartas de sintoma ao passar"
  },
  Task_36317_Name = {
    Text = "Economia de energia"
  },
  Task_36359_Desc = {
    Text = "Encontre 10 pontos de precipitação no Capítulo 6 da história principal \"@1@2\""
  },
  Task_36359_Desc2 = {
    Text = "Encontre 10 pontos de análise do Capítulo 6 da linha principal \"Estrelas Distorcidas\""
  },
  Task_36359_Name2 = {
    Text = "Sussurros ocultos VI"
  },
  Task_36622_Desc = {
    Text = "Controle os aldeões mutantes"
  },
  Task_36622_Name = {Text = "Alvo"},
  Task_36623_Desc = {
    Text = "Ir para o Quarto de Wanda"
  },
  Task_36623_Name = {Text = "Alvo"},
  Task_36624_Desc = {
    Text = "Recuar do monstro de dissolução"
  },
  Task_36624_Name = {Text = "Alvo"},
  Task_36842_Desc = {
    Text = "Concluir a Navegação na consciência \"Tudo como sempre\" em modo normal"
  },
  Task_36842_Name = {
    Text = "Recompensa de conclusão"
  },
  Task_36864_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_36872_Desc = {
    Text = "Cada uso de um Conhecimento de Emergência reduz a pontuação de investigação em 30%"
  },
  Task_36872_Name = {
    Text = "Exaustão mental  <size=20><color=#747474>Cada uso do Conhecimento de Emergência reduz a pontuação da investigação em 30%</color></size>"
  },
  Task_38749_Desc = {
    Text = "Gaste 180 menofim"
  },
  Task_38750_Desc = {
    Text = "Usar assistência 3 vezes"
  },
  Task_38751_Desc = {
    Text = "Curta 10 vezes os colegas"
  },
  Task_38752_Desc = {
    Text = "Conclua o teste semanal"
  },
  Task_38753_Desc = {
    Text = "Executar 3 tarefas"
  },
  Task_38754_Desc = {
    Text = "Conclua todas as missões de treinamento"
  },
  Task_38755_Desc = {
    Text = "Vitória em mergulho fantasmal 1 vez"
  },
  Task_38814_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer 1 vez em \"Cidade do Lago\""
  },
  Task_38815_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer em \"Cidade do Lago\" cinco vezes"
  },
  Task_38816_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer em \"Cidade do Lago\" três vezes"
  },
  Task_38817_Desc = {
    Text = "Cidade no lago · Carne"
  },
  Task_38818_Desc = {
    Text = "Concluir qualquer Memória de \"Apocalipse\""
  },
  Task_38819_Desc = {
    Text = "Concluir qualquer Memória de \"Uma Memória\""
  },
  Task_38820_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer em \"Cidade do Lago\" cinco vezes"
  },
  Task_38821_Desc = {
    Text = "Use o despertador do Ultra Domínio para vencer em \"Cidade do Lago\" três vezes"
  },
  Task_38822_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer uma vez em \"Cidade do Lago\""
  },
  Task_38823_Desc = {
    Text = "Cidade no lago · Mar profundo"
  },
  Task_38824_Desc = {
    Text = "Concluir qualquer Memória de \"Freesia\""
  },
  Task_38825_Desc = {
    Text = "Concluir qualquer Memória de \"Poço\""
  },
  Task_38826_Desc = {
    Text = "Navegação na consciência"
  },
  Task_38827_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer em \"Cidade do Lago\" três vezes"
  },
  Task_38828_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer em \"Cidade do Lago\" cinco vezes"
  },
  Task_38829_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer em \"Cidade do Lago\" uma vez"
  },
  Task_38830_Desc = {
    Text = "Concluir qualquer Memória de \"Miragem\""
  },
  Task_38831_Desc = {
    Text = "Cidade no lago · Caos"
  },
  Task_38832_Desc = {
    Text = "Concluir qualquer Memória de \"Realidade\""
  },
  Task_38833_Desc = {
    Text = "Cidade no lago · Memórias"
  },
  Task_38834_Desc = {
    Text = "Concluir \"Cidade Dourada\" em qualquer memória"
  },
  Task_38835_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer em \"Cidade do Lago\" uma vez"
  },
  Task_38836_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer em \"Cidade do Lago\" cinco vezes"
  },
  Task_38837_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer em \"Cidade do Lago\" três vezes"
  },
  Task_38838_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_38839_Desc = {
    Text = "Cidade no lago · Transdimensional"
  },
  Task_38840_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_39279_Desc = {
    Text = "Cada uso de um Conhecimento de Emergência reduz a pontuação de investigação em 20%. (Vezes usadas: {s1})"
  },
  Task_39279_Name = {
    Text = "Resgate na ilusão <size=20><color=#747474>Usar 1 vez o conhecimento emergencial reduz a pontuação da investigação em 20% </color></size>"
  },
  Task_40465_Desc = {
    Text = "Acione resistência à morte 1/2/3 vezes, ganhe 100/300/500 pontos"
  },
  Task_40465_Name = {
    Text = "À Beira da Morte<size=20><color=#747474>Resistência à Morte 1 vez</color></size>"
  },
  Task_40466_Desc = {
    Text = "Acione resistência à morte 1/2/3 vezes, ganhe 100/300/500 pontos"
  },
  Task_40466_Name = {
    Text = "À Beira da Morte<size=20><color=#747474>Resistência à Morte 3 vezes ou mais</color></size>"
  },
  Task_40467_Desc = {
    Text = "Acione resistência à morte 1/2/3 vezes, ganhe 100/300/500 pontos"
  },
  Task_40467_Name = {
    Text = "À Beira da Morte<size=20><color=#747474>Resistência à Morte 2 vezes</color></size>"
  },
  Task_40468_Desc = {
    Text = "Possuir 5/6/7/8 Criações, ganhar 250/500/750/1000 pontos."
  },
  Task_40468_Name = {
    Text = "Coleção de Realidade<size=20><color=#747474>Possui 5 criações</color></size>"
  },
  Task_40469_Desc = {
    Text = "Possuir 5/6/7/8 Criações, ganhe 250/500/750/1000 pontos."
  },
  Task_40469_Name = {
    Text = "Coleção de Realidade<size=20><color=#747474>Possui 7 criações</color></size>"
  },
  Task_40470_Desc = {
    Text = "Possua 5/6/7/8 Criações, ganhe 250/500/750/1000 pontos."
  },
  Task_40470_Name = {
    Text = "Coleção de Realidade<size=20><color=#747474>Possui 6 criações</color></size>"
  },
  Task_40471_Desc = {
    Text = "Vença a Batalha final em ≤11/10/9/8 turnos (+250/+500/+750/+1.000 pts)"
  },
  Task_40471_Name = {
    Text = "Corrida do Sonho Profundo <size=20><color=#747474>Derrote o Chefe em ≤8 turnos</color></size>"
  },
  Task_40472_Desc = {
    Text = "Vença a Batalha final em ≤11/10/9/8 turnos (+250/+500/+750/+1.000 pts)"
  },
  Task_40472_Name = {
    Text = "Corrida do Sonho Profundo <size=20><color=#747474>Derrote o Chefe em ≤8 turnos</color></size>"
  },
  Task_40473_Desc = {
    Text = "Vença a Batalha final em ≤11/10/9/8 turnos (+250/+500/+750/+1.000 pts)"
  },
  Task_40473_Name = {
    Text = "Corrida do Sonho Profundo <size=20><color=#747474>Derrote o Chefe em ≤9 turnos</color></size>"
  },
  Task_40474_Desc = {
    Text = "Vença a Batalha final em ≤11/10/9/8 turnos (+250/+500/+750/+1.000 pts)"
  },
  Task_40474_Name = {
    Text = "Corrida do Sonho Profundo <size=20><color=#747474>Derrote o Chefe em ≤10 turnos</color></size>"
  },
  Task_40475_Desc = {
    Text = "Vença a Batalha final em ≤11/10/9/8 turnos (+250/+500/+750/+1.000 pts)"
  },
  Task_40475_Name = {
    Text = "Corrida do Sonho Profundo <size=20><color=#747474>Derrote o Chefe em ≤11 turnos</color></size>"
  },
  Task_40476_Desc = {
    Text = "Vença a batalha final, ganhe 1000 pontos"
  },
  Task_40476_Name = {
    Text = "Monumento do Sonho Final<size=20><color=#747474>Vitória na batalha contra o chefe</color></size>"
  },
  Task_41334_Desc = {
    Text = "Repele o chefe {s1}"
  },
  Task_41334_Name = {Text = "Alvo"},
  Task_41367_Desc = {
    Text = "Completar o Capítulo 3 da \"Opção de Investigação\""
  },
  Task_41368_Desc = {
    Text = "Completar o Capítulo 5 da \"Opção de Investigação\""
  },
  Task_41369_Desc = {
    Text = "Completar o Capítulo 4 da \"Opção de Investigação\""
  },
  Task_41370_Desc = {
    Text = "Completar o Capítulo 2 da \"Opção de Investigação\""
  },
  Task_41371_Desc = {
    Text = "Valor de Treinamento Especial atinge 325 pela primeira vez"
  },
  Task_41372_Desc = {
    Text = "Valor de Treinamento Especial atinge 350 pela primeira vez"
  },
  Task_41373_Desc = {
    Text = "Valor de Treinamento Especial atinge 225 pela primeira vez"
  },
  Task_41374_Desc = {
    Text = "Valor de Treinamento Especial atinge 300 pela primeira vez"
  },
  Task_41375_Desc = {
    Text = "Valor de Treinamento Especial atinge 100 pela primeira vez"
  },
  Task_41376_Desc = {
    Text = "Valor de Treinamento Especial atinge 150 pela primeira vez"
  },
  Task_41377_Desc = {
    Text = "Valor de Treinamento Especial atinge 50 pela primeira vez"
  },
  Task_41380_Desc = {
    Text = "Conclua todas as missões de memória acima"
  },
  Task_43476_Desc = {
    Text = "Guardião atingiu o nível 55"
  },
  Task_43476_Name = {
    Text = "Treinamento do Guardião IV"
  },
  Task_43477_Desc = {
    Text = "Guardião atingiu o nível 45"
  },
  Task_43477_Name = {
    Text = "Treinamento do Guardião III"
  },
  Task_43514_Desc = {
    Text = "Repele Glen e outros"
  },
  Task_43514_Name = {Text = "Alvo"},
  Task_43561_Desc = {
    Text = "Concluir Capítulo Esquecido, Capítulo 6 \"Estrelas Distorcidas\""
  },
  Task_43562_Desc = {
    Text = "Concluir Capítulo Esquecido, Capítulo 5 \"Olho da tempestade\""
  },
  Task_43563_Desc = {
    Text = "Concluir Capítulo Esquecido, Capítulo 3 \"Cuidado com cães agressivos\""
  },
  Task_43564_Desc = {
    Text = "Concluir Capítulo Esquecido, Capítulo 6 \"Estrelas Distorcidas\": Dificuldade"
  },
  Task_43565_Desc = {
    Text = "Concluir Capítulo Esquecido, Capítulo 4 \"No Silêncio\": Dificuldade"
  },
  Task_43566_Desc = {
    Text = "Concluir Capítulo Esquecido, Capítulo 3 \"Cuidado com cães agressivos\": Dificuldade"
  },
  Task_43567_Desc = {
    Text = "Concluir Capítulo Esquecido, Capítulo 5 \"Olho da tempestade\": Dificuldade"
  },
  Task_43568_Desc = {
    Text = "Concluir Capítulo Esquecido, Capítulo 4 \"No Silêncio\""
  },
  Task_43822_Desc = {
    Text = "Possui 1 Desperto de nível 80"
  },
  Task_43822_Name = {
    Text = "\"Poder Transcendente\" I"
  },
  Task_43824_Desc = {
    Text = "Dano de 250000 em um golpe"
  },
  Task_43824_Name = {
    Text = "A Dor Insuportável da Vida IV"
  },
  Task_43825_Desc = {
    Text = "Dano de 500000 em um golpe"
  },
  Task_43825_Name = {
    Text = "A Dor Insuportável da Vida V"
  },
  Task_43826_Desc = {
    Text = "Dano de 50000 em um golpe"
  },
  Task_43826_Name = {
    Text = "A Dor Insuportável da Vida II"
  },
  Task_43827_Desc = {
    Text = "Dano de 100000 em um golpe"
  },
  Task_43827_Name = {
    Text = "A Dor Insuportável da Vida III"
  },
  Task_43828_Desc = {
    Text = "Possui 3 Despertos de nível 80"
  },
  Task_43828_Name = {
    Text = "\"Poder Transcendente\" III"
  },
  Task_43829_Desc = {
    Text = "Possui 2 Despertos de nível 80"
  },
  Task_43829_Name = {
    Text = "\"Poder Transcendente\" II"
  },
  Task_43831_Desc = {
    Text = "Sobrecarregar o inimigo com 10000 camadas de veneno"
  },
  Task_43831_Name = {
    Text = "Veneno da Realidade I"
  },
  Task_43832_Desc = {
    Text = "Concluir Navegação na consciência \"Desejo do Cavaleiro\""
  },
  Task_43832_Name = {
    Text = "As Mil e Uma Noites"
  },
  Task_43833_Desc = {
    Text = "Concluir a Navegação na consciência \"Festa em chamas\""
  },
  Task_43833_Name = {
    Text = "Nada de novo sob a luz da lua"
  },
  Task_43834_Desc = {
    Text = "Conclua o Registro de Tarefa \"Louvor das Rosas\" em dificuldade difícil"
  },
  Task_43834_Name = {
    Text = "A Rosa Vermelha Não Silencia · Difícil"
  },
  Task_43835_Desc = {
    Text = "Conclua o Registro de Tarefa \"Magia da História\" em dificuldade difícil"
  },
  Task_43835_Name = {
    Text = "Infância Simples - Difícil"
  },
  Task_43836_Desc = {
    Text = "Conclua o Registro de Tarefa \"Magia da História\""
  },
  Task_43836_Name = {
    Text = "Infância Simples"
  },
  Task_43837_Desc = {
    Text = "Conclua o Registro de Tarefa \"Sombra da Chuva\" em dificuldade difícil"
  },
  Task_43837_Name = {
    Text = "Bruxa da Era · Difícil"
  },
  Task_43838_Desc = {
    Text = "Conclua o Registro de Tarefa \"Sombra da Chuva\""
  },
  Task_43838_Name = {
    Text = "Bruxa da Era"
  },
  Task_43839_Desc = {
    Text = "Conclua o Registro de Tarefa \"Louvor das Rosas\""
  },
  Task_43839_Name = {
    Text = "A Rosa Vermelha Não Silencia"
  },
  Task_43840_Desc = {
    Text = "Em uma batalha de traphase, 2000 vezes"
  },
  Task_43840_Name = {
    Text = "Sobreposição de Fase V"
  },
  Task_43843_Desc = {
    Text = "Desmontar uma Roda da Vida SSR"
  },
  Task_43843_Name = {
    Text = "Objetos externos"
  },
  Task_43844_Desc = {
    Text = "Acúmulo da roda do destino 700 vezes"
  },
  Task_43844_Name = {
    Text = "Futuro do Emaranhamento Quântico I"
  },
  Task_43845_Desc = {
    Text = "Atualizar a habilidade do Despertador 1000 vezes"
  },
  Task_43845_Name = {
    Text = "\"Mestre de Todas as Armas\" VIII"
  },
  Task_43846_Desc = {
    Text = "Atualizar a habilidade do Despertador 1100 vezes"
  },
  Task_43846_Name = {
    Text = "\"Mestre de Todas as Armas\" IX"
  },
  Task_43847_Desc = {
    Text = "Atualizar a habilidade do Despertador 1200 vezes"
  },
  Task_43847_Name = {
    Text = "\"Mestre de Todas as Armas\" X"
  },
  Task_43849_Desc = {
    Text = "Desmontar 100 Rodas do Destino"
  },
  Task_43849_Name = {
    Text = "Curiosidade valiosa"
  },
  Task_43850_Desc = {
    Text = "Desmontar 200 Rodas da Vida"
  },
  Task_43850_Name = {
    Text = "Prazer de desmembrar"
  },
  Task_43851_Desc = {
    Text = "Desmontar 300 Rodas da Vida"
  },
  Task_43851_Name = {
    Text = "O universo em uma casca de noz"
  },
  Task_43863_Desc = {
    Text = "Em uma batalha de traphase, 1000 vezes"
  },
  Task_43863_Name = {
    Text = "Sobreposição de Fase IV"
  },
  Task_43864_Desc = {
    Text = "Em uma batalha de traphase, 500 vezes"
  },
  Task_43864_Name = {
    Text = "Sobreposição de Fase III"
  },
  Task_43866_Desc = {
    Text = "Completar 100 vezes o mergulho fantasmal"
  },
  Task_43866_Name = {
    Text = "Aventura superficial"
  },
  Task_43867_Desc = {
    Text = "Em uma batalha de traphase, 250 vezes"
  },
  Task_43867_Name = {
    Text = "Sobreposição de Fase II"
  },
  Task_43868_Desc = {
    Text = "Em uma batalha de traphase, 100 vezes"
  },
  Task_43868_Name = {
    Text = "Sobreposição de Fase I"
  },
  Task_43869_Desc = {
    Text = "Alcançar nível 10 de afinidade com 40 ativadores"
  },
  Task_43869_Name = {
    Text = "Todos são minhas asas"
  },
  Task_43873_Desc = {
    Text = "Acúmulo da roda do destino 600 vezes"
  },
  Task_43873_Name = {
    Text = "Destino Cruzado VI"
  },
  Task_43874_Desc = {
    Text = "Acúmulo da roda do destino 500 vezes"
  },
  Task_43874_Name = {
    Text = "Destino Cruzado V"
  },
  Task_43875_Desc = {
    Text = "Acúmulo da roda do destino 400 vezes"
  },
  Task_43875_Name = {
    Text = "Destino Cruzado IV"
  },
  Task_43876_Desc = {
    Text = "Acúmulo da roda do destino 300 vezes"
  },
  Task_43876_Name = {
    Text = "Destino Cruzado III"
  },
  Task_43877_Desc = {
    Text = "Acúmulo da roda do destino 200 vezes"
  },
  Task_43877_Name = {
    Text = "Destino Cruzado II"
  },
  Task_43878_Desc = {
    Text = "Acúmulo da roda do destino 100 vezes"
  },
  Task_43878_Name = {
    Text = "Destino Cruzado I"
  },
  Task_43880_Desc = {
    Text = "O despertador ativou a iluminação 600 vezes"
  },
  Task_43880_Name = {
    Text = "Chamado do desconhecido"
  },
  Task_43881_Desc = {
    Text = "O despertador ativou a iluminação 500 vezes"
  },
  Task_43881_Name = {
    Text = "Fusão de alma e carne IV"
  },
  Task_43882_Desc = {
    Text = "O despertador ativou a iluminação 400 vezes"
  },
  Task_43882_Name = {
    Text = "Fusão de alma e carne III"
  },
  Task_43883_Desc = {
    Text = "Completar a consciência errante \"Escultura como uma Canção\" em dificuldade difícil"
  },
  Task_43883_Name = {
    Text = "O Segredo de Aleph · Difícil"
  },
  Task_43884_Desc = {
    Text = "Completar a consciência errante \"Sangue e Areia\" em dificuldade difícil"
  },
  Task_43884_Name = {
    Text = "Assim falou a besta·Difícil"
  },
  Task_43885_Desc = {
    Text = "Concluir a Navegação na consciência \"Um passo de distância\""
  },
  Task_43885_Name = {
    Text = "Mensageiro do Circuito"
  },
  Task_43886_Desc = {
    Text = "Concluir a Navegação na consciência \"Tudo como sempre\""
  },
  Task_43886_Name = {
    Text = "Cidades Invisíveis"
  },
  Task_43887_Desc = {
    Text = "Complete a dificuldade difícil da consciência do errante \"O desejo do cavaleiro\""
  },
  Task_43887_Name = {
    Text = "As Mil e Uma Noites · Difícil"
  },
  Task_43888_Desc = {
    Text = "Concluir a Navegação na consciência \"Festa em chamas\": Dificuldade"
  },
  Task_43888_Name = {
    Text = "Nada de novo sob a luz da lua - Difícil"
  },
  Task_43889_Desc = {
    Text = "Concluir Navegação na consciência \"Pahatan como uma canção\""
  },
  Task_43889_Name = {
    Text = "O Segredo de Aleph"
  },
  Task_43890_Desc = {
    Text = "Concluir Navegação na consciência \"Sangue e Areia\""
  },
  Task_43890_Name = {
    Text = "Assim falou a besta"
  },
  Task_43891_Desc = {
    Text = "Concluir Navegação na consciência \"Núcleo distorcido\""
  },
  Task_43891_Name = {
    Text = "Os autômatos sonham?"
  },
  Task_43892_Desc = {
    Text = "Concluir a Navegação na consciência \"Descendente Pálido\""
  },
  Task_43892_Name = {Text = "Meu Demian"},
  Task_43893_Desc = {
    Text = "Sobrecarregar o inimigo com 25000 camadas de veneno"
  },
  Task_43893_Name = {
    Text = "Veneno da Realidade II"
  },
  Task_43896_Desc = {
    Text = "Concluir a Navegação na consciência \"Um passo de distância\": Dificuldade"
  },
  Task_43896_Name = {
    Text = "Mensageiro do Circuito·Difícil"
  },
  Task_43897_Desc = {
    Text = "Realizar 10000 cerimônias de despertar"
  },
  Task_43897_Name = {
    Text = "Cantor da sabedoria espiritual"
  },
  Task_43898_Desc = {
    Text = "Completar a consciência errante \"Núcleo Distorcido\" em dificuldade difícil"
  },
  Task_43898_Name = {
    Text = "Os autômatos sonham?·Difícil"
  },
  Task_43899_Desc = {
    Text = "Consumir um total de 100000 sigilo negro"
  },
  Task_43899_Name = {
    Text = "Bem-vindo \"Luz\" IV"
  },
  Task_43900_Desc = {
    Text = "Acumular o consumo de 50000 sigilos negros"
  },
  Task_43900_Name = {
    Text = "Bem-vindo \"Luz\" III"
  },
  Task_43901_Desc = {
    Text = "Consumir um total de 25000 sigilo negro"
  },
  Task_43901_Name = {
    Text = "Bem-vindo \"Luz\" II"
  },
  Task_43902_Desc = {
    Text = "Consumir um total de 10000 sigilo negro"
  },
  Task_43902_Name = {
    Text = "Bem-vindo à \"Luz\" I"
  },
  Task_43903_Desc = {
    Text = "Possui 100 contratos de nível 12"
  },
  Task_43903_Name = {
    Text = "Guardião do tabu III"
  },
  Task_43904_Desc = {
    Text = "Possui 150 contratos de nível 12"
  },
  Task_43904_Name = {
    Text = "Guardião do tabu IV"
  },
  Task_43905_Desc = {
    Text = "Possui 25 contratos de nível 12"
  },
  Task_43905_Name = {
    Text = "Guardião do tabu I"
  },
  Task_43906_Desc = {
    Text = "Possui 50 contratos de nível 12"
  },
  Task_43906_Name = {
    Text = "Guardião do tabu II"
  },
  Task_43907_Desc = {
    Text = "Realizar 2500 cerimônias de despertar"
  },
  Task_43907_Name = {
    Text = "Cantor de Almas II"
  },
  Task_43908_Desc = {
    Text = "Realizar 5000 cerimônias de despertar"
  },
  Task_43908_Name = {
    Text = "Cantor de Almas III"
  },
  Task_43909_Desc = {
    Text = "Realizar 500 cerimônias de despertar"
  },
  Task_43909_Name = {
    Text = "Gênio Guardião de Segredos V"
  },
  Task_43910_Desc = {
    Text = "Realizar 1000 cerimônias de despertar"
  },
  Task_43910_Name = {
    Text = "Cantor de Almas I"
  },
  Task_43911_Desc = {
    Text = "Concluir a Navegação na consciência \"Descendente Pálido\": Dificuldade"
  },
  Task_43911_Name = {
    Text = "Meu Demian - Difícil"
  },
  Task_43916_Desc = {
    Text = "Trocar o avatar mais de 3 vezes em um dia"
  },
  Task_43916_Name = {
    Text = "Mestre dos Disfarces"
  },
  Task_43917_Desc = {
    Text = "Converse com a entidade despertada 100 vezes no dormitório"
  },
  Task_43917_Name = {
    Text = "Vamos encerrar a conversa por aqui hoje"
  },
  Task_43918_Desc = {
    Text = "Completar 250 transcrições de pacto"
  },
  Task_43918_Name = {
    Text = "Algo está errado"
  },
  Task_43919_Desc = {
    Text = "Completar 100 transcrições de pacto"
  },
  Task_43919_Name = {
    Text = "Escrever como um deus"
  },
  Task_43921_Desc = {
    Text = "Completar 500 transcrições de pacto"
  },
  Task_43921_Name = {
    Text = "Nova edição"
  },
  Task_43923_Desc = {
    Text = "Dano de 10000 em um golpe"
  },
  Task_43923_Name = {
    Text = "A Dor Insuportável da Vida I"
  },
  Task_43928_Desc = {
    Text = "Alcançar nível 10 de afinidade com 30 ativadores"
  },
  Task_43928_Name = {
    Text = "\"Análise do 'Amor'\""
  },
  Task_43930_Desc = {
    Text = "Sincronização com 16 corpos despertadores atingiu o nível 10"
  },
  Task_43930_Name = {
    Text = "Diálogo entre coração e espírito"
  },
  Task_43932_Desc = {
    Text = "Alcançar nível 10 de afinidade com 20 ativadores"
  },
  Task_43932_Name = {
    Text = "Leitor de Almas"
  },
  Task_43934_Desc = {
    Text = "Desbloquear a forma primordial de Ramona"
  },
  Task_43934_Name = {
    Text = "Ao lado da garota"
  },
  Task_43936_Desc = {
    Text = "Sincronização com 12 corpos despertadores atingiu o nível 10"
  },
  Task_43936_Name = {
    Text = "Bata suavemente na alma adormecida"
  },
  Task_43937_Desc = {
    Text = "Login acumulado 300 dias"
  },
  Task_43937_Name = {
    Text = "Uma determinação persistente"
  },
  Task_43938_Desc = {
    Text = "Login acumulado 365 dias"
  },
  Task_43938_Name = {
    Text = "Uma noite estrelada"
  },
  Task_43943_Desc = {
    Text = "Login acumulado 120 dias"
  },
  Task_43943_Name = {
    Text = "Uma manhã comum"
  },
  Task_43944_Desc = {
    Text = "Login acumulado 150 dias"
  },
  Task_43944_Name = {
    Text = "Um café simples"
  },
  Task_43945_Desc = {
    Text = "Login acumulado 180 dias"
  },
  Task_43945_Name = {
    Text = "Uma conversa simples"
  },
  Task_43946_Desc = {
    Text = "Login acumulado 240 dias"
  },
  Task_43946_Name = {
    Text = "Um coração ardente"
  },
  Task_43948_Desc = {
    Text = "Obtenha 30 tipos diferentes de Destinos"
  },
  Task_43948_Name = {
    Text = "Controlador do efêmero"
  },
  Task_43949_Desc = {
    Text = "Obtenha 20 tipos diferentes de Destinos"
  },
  Task_43949_Name = {
    Text = "Aprendiz do destino II"
  },
  Task_43950_Desc = {
    Text = "Obtenha 10 tipos diferentes de Destinos"
  },
  Task_43950_Name = {
    Text = "Aprendiz do destino I"
  },
  Task_43953_Desc = {
    Text = "Obtenha 40 tipos diferentes de Destinos"
  },
  Task_43953_Name = {
    Text = "Tecelão do Destino"
  },
  Task_43957_Desc = {
    Text = "Usar 1 vez assistência"
  },
  Task_43957_Name = {
    Text = "Amigos são a chave para sair"
  },
  Task_43958_Desc = {
    Text = "Modificar descrição"
  },
  Task_43958_Name = {
    Text = "Olá, mundo!"
  },
  Task_43959_Desc = {
    Text = "Recebeu 1000 curtidas"
  },
  Task_43959_Name = {
    Text = "Quando o elogio bate à porta"
  },
  Task_43961_Desc = {
    Text = "Curtir 100 vezes"
  },
  Task_43961_Name = {
    Text = "Um pequeno passo fora do coração"
  },
  Task_43962_Desc = {
    Text = "Curtir 50 vezes"
  },
  Task_43962_Name = {
    Text = "Tentativa insignificante"
  },
  Task_43964_Desc = {
    Text = "Seguir 100 ex-alunos"
  },
  Task_43964_Name = {
    Text = "Quando as Estrelas Brilham"
  },
  Task_43965_Desc = {
    Text = "Seguir 1 ex-aluno"
  },
  Task_43965_Name = {Text = "Seu nome?"},
  Task_43966_Desc = {
    Text = "Login acumulado 500 dias"
  },
  Task_43966_Name = {
    Text = "O sol de Kadath nasce como sempre"
  },
  Task_43967_Desc = {
    Text = "O despertador ativou a iluminação 60 vezes"
  },
  Task_43967_Name = {
    Text = "Encontro de alma e coração V"
  },
  Task_43968_Desc = {
    Text = "O despertador ativou a iluminação 100 vezes"
  },
  Task_43968_Name = {
    Text = "Esperando nas Sombras"
  },
  Task_43969_Desc = {
    Text = "O despertador ativou a iluminação 30 vezes"
  },
  Task_43969_Name = {
    Text = "Encontro de alma e coração III"
  },
  Task_43970_Desc = {
    Text = "O despertador ativou a iluminação 45 vezes"
  },
  Task_43970_Name = {
    Text = "Encontro de alma e coração IV"
  },
  Task_43972_Desc = {
    Text = "O despertador ativou a iluminação 15 vezes"
  },
  Task_43972_Name = {
    Text = "Encontro de alma e coração II"
  },
  Task_43973_Desc = {
    Text = "Possui 4 Despertos de nível 80"
  },
  Task_43973_Name = {
    Text = "\"Poder Transcendente\" IV"
  },
  Task_43975_Desc = {
    Text = "O despertador ativou a iluminação 200 vezes"
  },
  Task_43975_Name = {
    Text = "Fusão de alma e carne I"
  },
  Task_43976_Desc = {
    Text = "O despertador ativou a iluminação 300 vezes"
  },
  Task_43976_Name = {
    Text = "Fusão de alma e carne II"
  },
  Task_44231_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer no \"Caminho do Santuário\" uma vez"
  },
  Task_44232_Desc = {
    Text = "Use o despertador do Ultra Domínio para vencer no \"Caminho do Santuário\" três vezes"
  },
  Task_44233_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer duas vezes no \"Caminho do Santuário\""
  },
  Task_44234_Desc = {
    Text = "Concluir qualquer dificuldade de \"Disputa\""
  },
  Task_44235_Desc = {
    Text = "Concluir qualquer dificuldade de \"Paranoia\""
  },
  Task_44236_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer em \"Caminho do Santuário\" uma vez"
  },
  Task_44237_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer no \"Caminho do Santuário\" três vezes"
  },
  Task_44238_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer duas vezes no \"Caminho do Santuário\""
  },
  Task_44239_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer em \"Caminho do Santuário\" uma vez"
  },
  Task_44240_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer no \"Caminho do Santuário\" três vezes"
  },
  Task_44241_Desc = {
    Text = "\"Venda Mágica do Grande John\" compre 150 vezes"
  },
  Task_44242_Desc = {
    Text = "\"Venda Mágica do Grande John\" compre 200 vezes"
  },
  Task_44243_Desc = {
    Text = "\"Venda Mágica do Grande John\" compre 100 vezes"
  },
  Task_44244_Desc = {
    Text = "\"Loja da Sra. Grey\" compre 200 vezes"
  },
  Task_44245_Desc = {
    Text = "\"Loja da Sra. Grey\" compre 150 vezes"
  },
  Task_44246_Desc = {
    Text = "\"Loja da Sra. Grey\" compre 100 vezes"
  },
  Task_44247_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer no \"Caminho do Santuário\" três vezes"
  },
  Task_44248_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer duas vezes no \"Caminho do Santuário\""
  },
  Task_44249_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer uma vez no \"Caminho do Santuário\""
  },
  Task_44250_Desc = {
    Text = "Concluir qualquer dificuldade de \"Confissão\""
  },
  Task_44251_Desc = {
    Text = "Local de venda beneficente da igreja"
  },
  Task_44252_Desc = {
    Text = "Comprar 100 vezes na \"Venda Especial de Smith\""
  },
  Task_44253_Desc = {
    Text = "Comprar 200 vezes na \"Venda Especial de Smith\""
  },
  Task_44254_Desc = {
    Text = "Comprar 150 vezes na \"Venda Especial de Smith\""
  },
  Task_44255_Desc = {
    Text = "Caminho da igreja · Mar profundo"
  },
  Task_44256_Desc = {
    Text = "Caminho da igreja · Ultra"
  },
  Task_44257_Desc = {
    Text = "Caminho da igreja · Caos"
  },
  Task_44258_Desc = {
    Text = "Concluir qualquer dificuldade de \"Exigência\""
  },
  Task_44259_Desc = {
    Text = "Completar todos os níveis de \"Caminho da Igreja\" em qualquer dificuldade"
  },
  Task_44260_Desc = {
    Text = "Concluir qualquer dificuldade de \"Acusação\""
  },
  Task_44261_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer no \"Caminho do Santuário\" duas vezes"
  },
  Task_44262_Desc = {
    Text = "Caminho da igreja · Carne"
  },
  Task_44263_Desc = {
    Text = "Caminho da igreja · Crescimento"
  },
  Task_44264_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_44567_Desc = {
    Text = "Interromper Sofia"
  },
  Task_44567_Name = {Text = "Alvo"},
  Task_45665_Desc = {
    Text = "Concluir a Navegação na consciência \"A Queda do Gigante\" em modo normal"
  },
  Task_45665_Name = {
    Text = "Recompensa de conclusão"
  },
  Task_45666_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_46575_Desc = {
    Text = "Use um despertador do Ultra Domínio para concluir \"Memória Inconsciente\" em qualquer dificuldade"
  },
  Task_46576_Desc = {
    Text = "Concluir \"Espelho\" em qualquer dificuldade"
  },
  Task_46577_Desc = {
    Text = "Use um despertador do Reino da Carne para concluir \"Cérebro Reptiliano\" em qualquer dificuldade"
  },
  Task_46578_Desc = {
    Text = "Codificação de Memória·Carne"
  },
  Task_46579_Desc = {
    Text = "Concluir qualquer dificuldade de \"Cérebro de Réptil\""
  },
  Task_46580_Desc = {
    Text = "Use um despertador do Reino da Carne para concluir \"Memória Inconsciente\" em qualquer dificuldade"
  },
  Task_46581_Desc = {
    Text = "Codificação de Memória: Mar Profundo"
  },
  Task_46582_Desc = {
    Text = "Concluir qualquer dificuldade de \"Memória Inconsciente\""
  },
  Task_46583_Desc = {
    Text = "Use um despertador do Domínio do Caos para concluir \"Curva do Esquecimento\" em qualquer dificuldade"
  },
  Task_46584_Desc = {
    Text = "Use um despertador do Domínio do Caos para concluir \"Espelho\" em qualquer dificuldade"
  },
  Task_46585_Desc = {
    Text = "Use um despertador do Domínio do Caos para concluir \"Amígdala\" em qualquer dificuldade"
  },
  Task_46586_Desc = {
    Text = "Use um despertador do Domínio do Caos para concluir \"Cérebro Reptiliano\" em qualquer dificuldade"
  },
  Task_46587_Desc = {
    Text = "Use um despertador do Domínio do Caos para concluir \"Memória Inconsciente\" em qualquer dificuldade"
  },
  Task_46588_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para concluir a missão \"Espelho\" em qualquer dificuldade"
  },
  Task_46589_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para concluir a missão \"Curva do Esquecimento\" em qualquer dificuldade"
  },
  Task_46590_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para concluir \"Memória Inconsciente\" em qualquer dificuldade"
  },
  Task_46591_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para concluir \"Cérebro Reptiliano\" em qualquer dificuldade"
  },
  Task_46592_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para concluir \"Amígdala\" em qualquer dificuldade"
  },
  Task_46593_Desc = {
    Text = "Conclua todas as fases de qualquer dificuldade de \"Codificação de Memória·Concluído\""
  },
  Task_46594_Desc = {
    Text = "Concluir \"Curva do Esquecimento\" em qualquer dificuldade"
  },
  Task_46595_Desc = {
    Text = "Codificação de Memória: Caos"
  },
  Task_46596_Desc = {
    Text = "Concluir qualquer dificuldade de \"Amígdala\""
  },
  Task_46597_Desc = {
    Text = "Use um despertador do Ultra Domínio para concluir a missão \"Curva do Esquecimento\" em qualquer dificuldade"
  },
  Task_46598_Desc = {
    Text = "Use um despertador do Ultra Domínio para concluir \"Espelho\" em qualquer dificuldade"
  },
  Task_46599_Desc = {
    Text = "Use um despertador do Reino da Carne para concluir \"Curva do Esquecimento\" em qualquer dificuldade"
  },
  Task_46600_Desc = {
    Text = "Use um despertador do Reino da Carne para concluir \"Espelho\" em qualquer dificuldade"
  },
  Task_46601_Desc = {
    Text = "Use um despertador do Reino da Carne para concluir \"Amígdala\" em qualquer dificuldade"
  },
  Task_46602_Desc = {
    Text = "Codificação de Memória: Emergência"
  },
  Task_46603_Desc = {
    Text = "Use um despertador do Ultra Domínio para concluir \"Amígdala\" em qualquer dificuldade"
  },
  Task_46604_Desc = {
    Text = "Use um despertador do Ultra Domínio para concluir \"Cérebro Reptiliano\" em qualquer dificuldade"
  },
  Task_46605_Desc = {
    Text = "Codificação de Memória·Transdimensional"
  },
  Task_46624_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_46798_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_46798_Name = {Text = "200 pontos"},
  Task_46799_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_46799_Name = {Text = "450 pontos"},
  Task_46806_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_46806_Name = {Text = "50 pontos"},
  Task_46807_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_46807_Name = {Text = "100 pontos"},
  Task_46808_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_46808_Name = {Text = "150 pontos"},
  Task_46809_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_46809_Name = {
    Text = "1500 pontos"
  },
  Task_46810_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_46810_Name = {Text = "250 pontos"},
  Task_46811_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_46811_Name = {Text = "300 pontos"},
  Task_46812_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_46812_Name = {Text = "350 pontos"},
  Task_46821_Desc = {
    Text = "Complete 6 vitórias nesta temporada"
  },
  Task_46821_Name = {
    Text = "6 vitórias"
  },
  Task_46822_Desc = {
    Text = "Complete 3 vitórias nesta temporada"
  },
  Task_46822_Name = {
    Text = "3 vitórias"
  },
  Task_46823_Desc = {
    Text = "Complete 1 vitória nesta temporada"
  },
  Task_46823_Name = {Text = "1 vitória"},
  Task_46826_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_46826_Name = {
    Text = "1450 pontos"
  },
  Task_46827_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_46827_Name = {
    Text = "1400 pontos"
  },
  Task_46828_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_46828_Name = {
    Text = "1350 pontos"
  },
  Task_46829_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_46829_Name = {
    Text = "1300 pontos"
  },
  Task_46830_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_46830_Name = {
    Text = "1250 pontos"
  },
  Task_46831_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_46831_Name = {
    Text = "1200 pontos"
  },
  Task_46832_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_46832_Name = {
    Text = "1150 pontos"
  },
  Task_46833_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_46833_Name = {
    Text = "1100 pontos"
  },
  Task_46834_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_46834_Name = {
    Text = "1050 pontos"
  },
  Task_46835_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_46835_Name = {
    Text = "1000 pontos"
  },
  Task_46836_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_46836_Name = {Text = "600 pontos"},
  Task_46837_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_46837_Name = {Text = "650 pontos"},
  Task_46838_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_46838_Name = {Text = "500 pontos"},
  Task_46839_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_46839_Name = {Text = "550 pontos"},
  Task_46840_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_46840_Name = {Text = "800 pontos"},
  Task_46841_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_46841_Name = {Text = "850 pontos"},
  Task_46842_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_46842_Name = {Text = "700 pontos"},
  Task_46843_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_46843_Name = {Text = "750 pontos"},
  Task_46844_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_46844_Name = {Text = "900 pontos"},
  Task_46845_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_46845_Name = {Text = "950 pontos"},
  Task_46846_Desc = {
    Text = "Complete 10 vitórias nesta temporada"
  },
  Task_46846_Name = {
    Text = "10 vitórias"
  },
  Task_46847_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_46847_Name = {Text = "400 pontos"},
  Task_46850_Desc = {
    Text = "Complete 10 vitórias nesta temporada"
  },
  Task_46850_Name = {
    Text = "10 vitórias"
  },
  Task_46852_Desc = {
    Text = "Complete 3 vitórias nesta temporada"
  },
  Task_46852_Name = {
    Text = "3 vitórias"
  },
  Task_46853_Desc = {
    Text = "Complete 6 vitórias nesta temporada"
  },
  Task_46853_Name = {
    Text = "6 vitórias"
  },
  Task_46854_Desc = {
    Text = "Complete 1 vitória nesta temporada"
  },
  Task_46854_Name = {Text = "1 vitória"},
  Task_47794_Desc = {
    Text = "Passar por todos os intervalos do reino sombrio VII"
  },
  Task_47795_Desc = {
    Text = "Concluir todas as fissuras do reino sombrio I"
  },
  Task_47796_Desc = {
    Text = "Passar por todos os intervalos do reino sombrio III"
  },
  Task_47797_Desc = {
    Text = "Passar por todos os intervalos do reino sombrio V"
  },
  Task_47799_Desc = {
    Text = "Passar por todos os intervalos do reino sombrio IV"
  },
  Task_47800_Desc = {
    Text = "Passar por todos os intervalos do reino sombrio VI"
  },
  Task_47801_Desc = {
    Text = "Passar por todos os intervalos do reino sombrio VIII"
  },
  Task_47802_Desc = {
    Text = "Concluir todas as fissuras do reino sombrio II"
  },
  Task_48166_Desc = {
    Text = "Repele Rogers e outros"
  },
  Task_48166_Name = {Text = "Alvo"},
  Task_48167_Desc = {
    Text = "Derrote a Sombra \"24\""
  },
  Task_48167_Name = {Text = "Alvo"},
  Task_48733_CompleteCondDesc = {
    Text = "Nível total do despacho >= {s1}"
  },
  Task_48733_Desc = {
    Text = "O museu obtém suas relíquias dos escombros da igreja desmoronada e artefatos quebrados, e você obtém suas relíquias.\nCada um pega o que precisa"
  },
  Task_48733_Name = {
    Text = "Missão de Investigação: Panteísmo"
  },
  Task_48733_UnlockCondDesc = {
    Text = "Guardião desbloqueado no nível 40"
  },
  Task_48734_CompleteCondDesc = {
    Text = "Nível total do despacho >= {s1}"
  },
  Task_48734_Desc = {
    Text = "Esqueça seu conhecimento, esqueça seu objetivo.\nA verdade será revelada"
  },
  Task_48734_Name = {
    Text = "Missão de Investigação: Teoria A Priori"
  },
  Task_48734_UnlockCondDesc = {
    Text = "Guardião desbloqueado no nível 30"
  },
  Task_48735_CompleteCondDesc = {
    Text = "Nível total do despacho >= {s1}"
  },
  Task_48735_Desc = {
    Text = "A geografia é uma mentira dos poderosos.\nCuidado com as linhas de contorno"
  },
  Task_48735_Name = {
    Text = "Missão de Investigação: Pesquisa e Mapeamento"
  },
  Task_48735_UnlockCondDesc = {
    Text = "Guardião desbloqueado no nível 20"
  },
  Task_48736_CompleteCondDesc = {
    Text = "Nível total do despacho >= {s1}"
  },
  Task_48736_Desc = {
    Text = "Colher duas promessas não confiáveis e um sonho inesquecível"
  },
  Task_48736_Name = {
    Text = "Missão de investigação: Fantasma do Reino Secreto"
  },
  Task_48736_UnlockCondDesc = {
    Text = "Guardião desbloqueado no nível 50"
  },
  Task_48775_Desc = {
    Text = "A afinidade de Lily alcançou o nível 10"
  },
  Task_48776_Desc = {
    Text = "Aurita atingiu o nível 10 de afinidade"
  },
  Task_48777_Desc = {
    Text = "Desmaio alcança afinidade nível 10"
  },
  Task_48778_Desc = {
    Text = "Taxa de afinidade de Wanda atinge nível 10"
  },
  Task_48779_Desc = {
    Text = "O nível de afinidade de Jenkins atingiu 10"
  },
  Task_48780_Desc = {
    Text = "A afinidade de Ogier alcançou o nível 10"
  },
  Task_48781_Desc = {
    Text = "A afinidade de Liz alcançou o nível 10"
  },
  Task_48782_Desc = {
    Text = "A taxa de sintonia de Daphodala alcançou o nível 10"
  },
  Task_48783_Desc = {
    Text = "A afinidade de Doll alcançou o nível 10"
  },
  Task_48784_Desc = {
    Text = "A afinidade de Celeste alcançou o nível 10"
  },
  Task_48785_Desc = {
    Text = "Aigis alcançou nível 10 de afinidade"
  },
  Task_48786_Desc = {
    Text = "Murphy alcançou o nível 10 em afinidade"
  },
  Task_48787_Desc = {
    Text = "A afinidade de Sanga atingiu o nível 10"
  },
  Task_48788_Desc = {
    Text = "Uvhash alcançou o nível 10 de afinidade"
  },
  Task_48789_Desc = {
    Text = "Náutilo atinge um nível 10 de afinidade"
  },
  Task_48790_Desc = {
    Text = "\"24\" taxa de afinidade alcançou nível 10"
  },
  Task_48791_Desc = {
    Text = "Agrippa atinge o nível 10 de afinidade"
  },
  Task_48792_Desc = {
    Text = "A afinidade de faróis atingiu o nível 10"
  },
  Task_48793_Desc = {
    Text = "O afinidade do búzio atingiu o nível 10"
  },
  Task_48794_Desc = {
    Text = "A afinidade de Salvador alcançou nível 10"
  },
  Task_48795_Desc = {
    Text = "Hilota alcanzó el nivel 10 de afinidad"
  },
  Task_48796_Desc = {
    Text = "O coeficiente de afinidade de Erica alcançou o nível 10"
  },
  Task_48797_Desc = {
    Text = "Ramona alcançou o nível 10 de afinidade"
  },
  Task_48798_Desc = {
    Text = "A afinidade de Sorel atingiu o nível 10"
  },
  Task_48799_Desc = {
    Text = "A taxa de afinidade de Táias atingiu o nível 10"
  },
  Task_48800_Desc = {
    Text = "Goliath alcançou o nível 10 de afinidade"
  },
  Task_48801_Desc = {
    Text = "A taxa de afinidade de Leigh atinge o nível 10"
  },
  Task_48802_Desc = {
    Text = "Alva alcançou nível 10 de afinidade"
  },
  Task_48803_Desc = {
    Text = "A afinidade de Caecus atingiu o nível 10"
  },
  Task_48804_Desc = {
    Text = "A afinidade de Tulu alcançou o nível 10"
  },
  Task_48805_Desc = {
    Text = "A afinidade de Casiah atingiu o nível 10"
  },
  Task_48806_Desc = {
    Text = "A afinidade de Karen alcançou o nível 10"
  },
  Task_48807_Desc = {
    Text = "A afinidade de Pandia atinge o nível 10"
  },
  Task_48808_Desc = {
    Text = "Taxa de afinidade da Tinta atinge o nível 10"
  },
  Task_48809_Desc = {
    Text = "Nífea atingiu 10 níveis de afinidade"
  },
  Task_48810_Desc = {
    Text = "O grau de afinidade de Lotan alcançou o nível 10"
  },
  Task_48829_Desc = {
    Text = "Login acumulado 11 dias"
  },
  Task_48830_Desc = {
    Text = "Login acumulado 14 dias"
  },
  Task_48831_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_48832_Desc = {
    Text = "Login acumulado 16 dias"
  },
  Task_48833_Desc = {
    Text = "Login acumulado 12 dias"
  },
  Task_48834_Desc = {
    Text = "Login acumulado 13 dias"
  },
  Task_48835_Desc = {
    Text = "Login acumulado 10 dias"
  },
  Task_48836_Desc = {
    Text = "Login acumulado 5 dias"
  },
  Task_48837_Desc = {
    Text = "Login acumulado 6 dias"
  },
  Task_48838_Desc = {
    Text = "Login acumulado 7 dias"
  },
  Task_48839_Desc = {
    Text = "Login acumulado 2 dias"
  },
  Task_48840_Desc = {
    Text = "Login acumulado 3 dias"
  },
  Task_48841_Desc = {
    Text = "Login acumulado 8 dias"
  },
  Task_48842_Desc = {
    Text = "Login acumulado 9 dias"
  },
  Task_48843_Desc = {
    Text = "Login acumulado 15 dias"
  },
  Task_48844_Desc = {
    Text = "Login acumulado 4 dias"
  },
  Task_49241_Desc = {
    Text = "Complete 1 vitória nesta temporada"
  },
  Task_49241_Name = {Text = "1 vitória"},
  Task_49242_Desc = {
    Text = "Complete 3 vitórias nesta temporada"
  },
  Task_49242_Name = {
    Text = "3 vitórias"
  },
  Task_49243_Desc = {
    Text = "Complete 6 vitórias nesta temporada"
  },
  Task_49243_Name = {
    Text = "6 vitórias"
  },
  Task_49244_Desc = {
    Text = "Complete 10 vitórias nesta temporada"
  },
  Task_49244_Name = {
    Text = "10 vitórias"
  },
  Task_49245_Desc = {
    Text = "Complete 10 vitórias nesta temporada"
  },
  Task_49245_Name = {
    Text = "10 vitórias"
  },
  Task_49246_Desc = {
    Text = "Complete 1 vitória nesta temporada"
  },
  Task_49246_Name = {Text = "1 vitória"},
  Task_49247_Desc = {
    Text = "Complete 6 vitórias nesta temporada"
  },
  Task_49247_Name = {
    Text = "6 vitórias"
  },
  Task_49248_Desc = {
    Text = "Complete 3 vitórias nesta temporada"
  },
  Task_49248_Name = {
    Text = "3 vitórias"
  },
  Task_49262_Desc = {
    Text = "Vença a batalha final em 30 turnos"
  },
  Task_49262_Name = {
    Text = "Vença a batalha final em 30 turnos"
  },
  Task_49380_Desc = {
    Text = "Concluir qualquer dificuldade de \"Flor Renascente\""
  },
  Task_49381_Desc = {
    Text = "Desejo caótico · Repetição"
  },
  Task_49382_Desc = {
    Text = "Completar todas as conquistas de \"Desejo Caótico\""
  },
  Task_49383_Desc = {
    Text = "Desejo caótico · Conclusão"
  },
  Task_49384_Desc = {
    Text = "Concluir qualquer dificuldade de \"Reprodução Múltipla\""
  },
  Task_49385_Desc = {
    Text = "Concluir \"Fruto Caído\" em qualquer dificuldade"
  },
  Task_49386_Desc = {
    Text = "Reapareça 30 vezes em \"Desejo Caótico\""
  },
  Task_49387_Desc = {
    Text = "Concluir \"Néctar\" em qualquer dificuldade"
  },
  Task_49388_Desc = {
    Text = "Reapareça 10 vezes em \"Desejo Caótico\""
  },
  Task_49389_Desc = {
    Text = "Concluir qualquer dificuldade de \"Raízes Jovens\""
  },
  Task_49390_Desc = {
    Text = "Concluir qualquer dificuldade de \"Germinação\""
  },
  Task_49391_Desc = {
    Text = "Reapareça 20 vezes em \"Desejo Caótico\""
  },
  Task_49392_Desc = {
    Text = "Reapareça 50 vezes em \"Desejo Caótico\""
  },
  Task_49393_Desc = {
    Text = "Reapareça 40 vezes em \"Desejo Caótico\""
  },
  Task_49394_Desc = {
    Text = "Concluir \"Cálice\" em qualquer dificuldade"
  },
  Task_49395_Desc = {
    Text = "Concluir \"Óvulo\" em qualquer dificuldade"
  },
  Task_49396_Desc = {
    Text = "Concluir qualquer dificuldade de \"Polinização\""
  },
  Task_49397_Desc = {
    Text = "Concluir qualquer dificuldade de \"Anéis do Tempo\""
  },
  Task_49769_Desc = {
    Text = "Acumule pelo menos 50% da saúde máxima em escudo em 1 rodada na batalha final"
  },
  Task_49769_Name = {
    Text = "Corpo de Aço"
  },
  Task_49770_Desc = {
    Text = "Cause pelo menos 3000 de dano em um turno na batalha de elite"
  },
  Task_49770_Name = {
    Text = "Ataque total"
  },
  Task_49771_Desc = {
    Text = "Eliminar pelo menos 2 monstros em um turno de qualquer batalha"
  },
  Task_49771_Name = {Text = "Erradicar"},
  Task_49772_Desc = {
    Text = "Levar pelo menos 1 relíquia amaldiçoada ao passar"
  },
  Task_49772_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_49773_Desc = {
    Text = "Obtenha no mínimo 4 tipos diferentes de oração"
  },
  Task_49773_Name = {
    Text = "Marca Espiritual"
  },
  Task_49774_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_49774_Name = {
    Text = "Elegante e preciso"
  },
  Task_49775_Desc = {
    Text = "Jogue pelo menos 7 cartas em 1 rodada na batalha final"
  },
  Task_49775_Name = {Text = "Minha vez"},
  Task_49776_Desc = {
    Text = "Despertar todos os Despertos ao concluir"
  },
  Task_49776_Name = {
    Text = "Abraço infinito"
  },
  Task_49777_Desc = {
    Text = "No máximo 2 cartas de sintoma ao passar"
  },
  Task_49777_Name = {
    Text = "Economia de energia"
  },
  Task_49778_Desc = {
    Text = "Eliminar pelo menos 2 monstros em um turno de qualquer batalha"
  },
  Task_49778_Name = {Text = "Erradicar"},
  Task_49779_Desc = {
    Text = "Levar pelo menos 1 relíquia amaldiçoada ao passar"
  },
  Task_49779_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_49780_Desc = {
    Text = "Obtenha no mínimo 4 tipos diferentes de oração"
  },
  Task_49780_Name = {
    Text = "Marca Espiritual"
  },
  Task_49781_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_49781_Name = {
    Text = "Elegante e preciso"
  },
  Task_49782_Desc = {
    Text = "Jogue pelo menos 7 cartas em 1 rodada na batalha final"
  },
  Task_49782_Name = {Text = "Minha vez"},
  Task_49783_Desc = {
    Text = "Despertar todos os Despertos ao concluir"
  },
  Task_49783_Name = {
    Text = "Abraço infinito"
  },
  Task_49784_Desc = {
    Text = "No máximo 2 cartas de sintoma ao passar"
  },
  Task_49784_Name = {
    Text = "Economia de energia"
  },
  Task_49785_Desc = {
    Text = "Acumule pelo menos 50% da saúde máxima em escudo em 1 rodada na batalha final"
  },
  Task_49785_Name = {
    Text = "Corpo de Aço"
  },
  Task_49786_Desc = {
    Text = "Cause pelo menos 4500 de dano em um turno na batalha de elite"
  },
  Task_49786_Name = {
    Text = "Ataque total"
  },
  Task_49787_Desc = {
    Text = "Cause pelo menos 7300 de dano em um turno na batalha de elite"
  },
  Task_49787_Name = {
    Text = "Ataque total"
  },
  Task_49788_Desc = {
    Text = "Obtenha no mínimo 6 tipos diferentes de oração"
  },
  Task_49788_Name = {
    Text = "Marca Espiritual"
  },
  Task_49789_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_49789_Name = {
    Text = "Elegante e preciso"
  },
  Task_49790_Desc = {
    Text = "Concluir carregando pelo menos 7 criações"
  },
  Task_49790_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_49791_Desc = {
    Text = "Não usar junções para recuperar vida ao passar"
  },
  Task_49791_Name = {
    Text = "Pessoa sem fogo"
  },
  Task_49792_Desc = {
    Text = "Cause pelo menos 9000 de dano em um turno na batalha de elite"
  },
  Task_49792_Name = {
    Text = "Ataque total"
  },
  Task_49793_Desc = {
    Text = "Obtenha no mínimo 6 tipos diferentes de oração"
  },
  Task_49793_Name = {
    Text = "Marca Espiritual"
  },
  Task_49794_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_49794_Name = {
    Text = "Elegante e preciso"
  },
  Task_49795_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_49795_Name = {
    Text = "Acabe rápido"
  },
  Task_49796_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_49796_Name = {
    Text = "Acabe rápido"
  },
  Task_49797_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_49797_Name = {
    Text = "Acabe rápido"
  },
  Task_49798_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_49798_Name = {
    Text = "Acabe rápido"
  },
  Task_49799_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_49799_Name = {
    Text = "Acabe rápido"
  },
  Task_49800_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_49800_Name = {
    Text = "Acabe rápido"
  },
  Task_49801_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_49801_Name = {
    Text = "Acabe rápido"
  },
  Task_49802_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_49802_Name = {
    Text = "Acabe rápido"
  },
  Task_49803_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_49803_Name = {
    Text = "Acabe rápido"
  },
  Task_49804_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_49804_Name = {
    Text = "Aprovação perfeita"
  },
  Task_49805_Desc = {
    Text = "Concluir carregando pelo menos 7 criações"
  },
  Task_49805_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_49806_Desc = {
    Text = "Não usar junções para recuperar vida ao passar"
  },
  Task_49806_Name = {
    Text = "Pessoa sem fogo"
  },
  Task_49807_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_49807_Name = {
    Text = "Aprovação perfeita"
  },
  Task_49808_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_49808_Name = {
    Text = "Aprovação perfeita"
  },
  Task_49809_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_49809_Name = {
    Text = "Aprovação perfeita"
  },
  Task_49810_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_49810_Name = {
    Text = "Aprovação perfeita"
  },
  Task_49811_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_49811_Name = {
    Text = "Aprovação perfeita"
  },
  Task_49812_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_49812_Name = {
    Text = "Aprovação perfeita"
  },
  Task_49813_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_49813_Name = {
    Text = "Aprovação perfeita"
  },
  Task_49814_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_49814_Name = {
    Text = "Aprovação perfeita"
  },
  Task_49815_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_49815_Name = {
    Text = "Aprovação perfeita"
  },
  Task_49816_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_49816_Name = {
    Text = "Aprovação perfeita"
  },
  Task_49817_Desc = {
    Text = "No máximo 2 cartas de sintoma ao passar"
  },
  Task_49817_Name = {
    Text = "Economia de energia"
  },
  Task_49818_Desc = {
    Text = "Mate pelo menos 4 monstros em um turno na batalha final"
  },
  Task_49818_Name = {Text = "Erradicar"},
  Task_49819_Desc = {
    Text = "No máximo 2 cartas de sintoma ao passar"
  },
  Task_49819_Name = {
    Text = "Economia de energia"
  },
  Task_49820_Desc = {
    Text = "Mate pelo menos 4 monstros em um turno na batalha final"
  },
  Task_49820_Name = {Text = "Erradicar"},
  Task_49821_Desc = {
    Text = "Vença a batalha final em até 18 turnos"
  },
  Task_49821_Name = {
    Text = "Acabe rápido"
  },
  Task_49822_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_49822_Name = {
    Text = "Acabe rápido"
  },
  Task_49823_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_49823_Name = {
    Text = "Acabe rápido"
  },
  Task_49824_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_49824_Name = {
    Text = "Aprovação perfeita"
  },
  Task_49852_Desc = {
    Text = "Limpar o acampamento ameaçado por Núbia"
  },
  Task_49852_Name = {Text = "Alvo"},
  Task_49853_Desc = {
    Text = "Seguindo em frente, na parede de tempestade"
  },
  Task_49853_Name = {Text = "Alvo"},
  Task_49854_Desc = {
    Text = "Interrogar soldados Aram sobre a localização dos restos mortais"
  },
  Task_49854_Name = {Text = "Alvo"},
  Task_49855_Desc = {
    Text = "Procurar fonte de água"
  },
  Task_49855_Name = {Text = "Alvo"},
  Task_49856_Desc = {
    Text = "Derrote Casiah e recupere os restos"
  },
  Task_49856_Name = {Text = "Alvo"},
  Task_49857_Desc = {
    Text = "Lutando junto com Táias"
  },
  Task_49857_Name = {Text = "Alvo"},
  Task_49858_Desc = {
    Text = "Escapar das garras de casiah"
  },
  Task_49858_Name = {Text = "Alvo"},
  Task_49859_Desc = {
    Text = "Interromper o Ritual de Ressurreição da Árvore Mãe"
  },
  Task_49859_Name = {Text = "Alvo"},
  Task_49860_Desc = {
    Text = "Adentrar o Mar da Consciência da Árvore Mãe"
  },
  Task_49860_Name = {Text = "Alvo"},
  Task_49861_Desc = {
    Text = "Ajude os Aram a expulsar os nubianos"
  },
  Task_49861_Name = {Text = "Alvo"},
  Task_49862_Desc = {
    Text = "Procure os restos da árvore mãe"
  },
  Task_49862_Name = {Text = "Alvo"},
  Task_49863_Desc = {
    Text = "Derrote a Árvore Mãe"
  },
  Task_49863_Name = {Text = "Alvo"},
  Task_49879_Desc = {
    Text = "Afinidade de ciclo·Ramona chega ao nível 10"
  },
  Task_50033_Desc = {
    Text = "Ressoe 6 vezes no evento de investigação \"@1@2\""
  },
  Task_50033_Desc2 = {
    Text = "Ressoe 6 vezes no evento de investigação \"Rio do Desejo\""
  },
  Task_50033_Name2 = {
    Text = "Eco do delírio II"
  },
  Task_50034_Desc = {
    Text = "Ressoe 9 vezes no evento de investigação \"@1@2\""
  },
  Task_50034_Desc2 = {
    Text = "Ressoe 9 vezes no evento de investigação \"Rio do Desejo\""
  },
  Task_50034_Name2 = {
    Text = "Eco do delírio III"
  },
  Task_50035_Desc = {
    Text = "Encontre 12 pontos de precipitação no Capítulo 7 da história principal \"@1@2\""
  },
  Task_50035_Desc2 = {
    Text = "Encontre 12 pontos de precipitação no Capítulo 7 da história principal \"Rio do Desejo\""
  },
  Task_50035_Name2 = {
    Text = "Sussurros ocultos VII"
  },
  Task_50036_Desc = {
    Text = "Ressoe 3 vezes no evento de investigação \"@1@2\""
  },
  Task_50036_Desc2 = {
    Text = "Ressoe 3 vezes no evento de investigação \"Rio do Desejo\""
  },
  Task_50036_Name2 = {
    Text = "Eco do delírio"
  },
  Task_50037_Desc = {
    Text = "Concluir o evento de investigação\"@1@2\""
  },
  Task_50037_Desc2 = {
    Text = "Concluir o evento de investigação\"Rio do Desejo\""
  },
  Task_50037_Name2 = {
    Text = "Quando a Árvore Sagrada Queimar"
  },
  Task_50038_Desc = {
    Text = "Concluir o evento de investigação\"Rio do Desejo\"em dificuldade difícil"
  },
  Task_50038_Name = {
    Text = "Quando a Árvore Sagrada Queimar: Difícil"
  },
  Task_50039_Desc = {
    Text = "Ressoe 11 vezes no evento de investigação \"@1@2\""
  },
  Task_50039_Desc2 = {
    Text = "Ressoe 11 vezes no evento de investigação \"Rio do Desejo\""
  },
  Task_50039_Name2 = {
    Text = "Eco do delírio IV"
  },
  Task_51106_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer duas vezes em \"Mistério do Roteiro\""
  },
  Task_51107_Desc = {
    Text = "Conclua todas as missões de \"Roteiro - Mistério e Conclusão\""
  },
  Task_51108_Desc = {
    Text = "Concluir qualquer dificuldade de \"Rotação de Enredo\""
  },
  Task_51109_Desc = {
    Text = "Registro da força-tarefa"
  },
  Task_51109_Name = {
    Text = "[Abandonado]"
  },
  Task_51110_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer uma vez no \"Mistério do Roteiro\""
  },
  Task_51111_Desc = {
    Text = "Mistério do roteiro · Domínio"
  },
  Task_51112_Desc = {
    Text = "Use um despertador do Domínio do Caos no \"Mistério do Roteiro\" uma vez"
  },
  Task_51113_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer duas vezes no \"Mistério do Roteiro\""
  },
  Task_51114_Desc = {
    Text = "Concluir qualquer dificuldade de \"Catarsis\""
  },
  Task_51115_Desc = {
    Text = "Use um despertador do reino do caos para vencer 2 vezes no \"Mistério do Roteiro\""
  },
  Task_51116_Desc = {
    Text = "Concluir qualquer dificuldade de \"Comédia de Máscaras\""
  },
  Task_51117_Desc = {
    Text = "Concluir qualquer dificuldade de \"Três Unidades\""
  },
  Task_51118_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer uma vez no \"Mistério do Roteiro\""
  },
  Task_51119_Desc = {
    Text = "Concluir qualquer dificuldade de \"Teoria do Arco\""
  },
  Task_51120_Desc = {
    Text = "Concluir qualquer dificuldade de \"Pirâmide de Drama\""
  },
  Task_51121_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer uma vez no \"Mistério do Roteiro\""
  },
  Task_51122_Desc = {
    Text = "Concluir qualquer dificuldade de \"Quarta Parede do Drama\""
  },
  Task_51123_Desc = {
    Text = "Concluir \"Efeito de Estranhamento\" em qualquer dificuldade"
  },
  Task_51124_Desc = {
    Text = "Mistério do roteiro · Conclusão"
  },
  Task_51125_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer 2 vezes no \"Mistério do Roteiro\""
  },
  Task_51126_Desc = {
    Text = "Concluir \"Momento de Silêncio\" em qualquer dificuldade"
  },
  Task_51140_Desc = {
    Text = "Concluir Registro de Missão \"Magia da História\""
  },
  Task_51141_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_51141_Name = {
    Text = "<Yellow:Desativado>"
  },
  Task_51142_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_51142_Name = {
    Text = "[Desativado]"
  },
  Task_51143_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_51143_Name = {
    Text = "<Yellow:Desativado>"
  },
  Task_51144_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_51144_Name = {Text = "Abandonado"},
  Task_51145_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_51145_Name = {Text = "Obsoleto"},
  Task_51146_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_51146_Name = {Text = "Obsoleto"},
  Task_52280_Desc = {
    Text = "\"Altar de Erin\" oferece 100 recompensas por sacrifícios feitos"
  },
  Task_52281_Desc = {
    Text = "\"Altar de Erin\" oferece 200 recompensas por sacrifícios feitos"
  },
  Task_52282_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer duas vezes no Ritual das Profundezas"
  },
  Task_52283_Desc = {
    Text = "Sacrifício do Abismo·Concluir"
  },
  Task_52284_Desc = {
    Text = "Concluir \"Testemunha\" em qualquer dificuldade"
  },
  Task_52285_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer uma vez no Ritual das Profundezas"
  },
  Task_52286_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer duas vezes no Ritual das Profundezas"
  },
  Task_52287_Desc = {
    Text = "Concluir qualquer dificuldade de \"Fé\""
  },
  Task_52288_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer uma vez no Ritual das Profundezas"
  },
  Task_52289_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer uma vez no Ritual das Profundezas"
  },
  Task_52290_Desc = {
    Text = "Sacrifício do Abismo·Reino"
  },
  Task_52291_Desc = {
    Text = "Concluir a paisagem dos sonhos \"Profanação\""
  },
  Task_52292_Desc = {
    Text = "\"Altar de Sangue Escarlate\" oferece sacrifícios para obter 100 recompensas"
  },
  Task_52293_Desc = {
    Text = "\"Altar de Sangue Escarlate\" oferece sacrifícios para obter 200 recompensas"
  },
  Task_52294_Desc = {
    Text = "\"Altar da Alma\" oferece 200 recompensas para presentes"
  },
  Task_52295_Desc = {
    Text = "\"Altar da Alma\" oferece 100 recompensas para presentes"
  },
  Task_52296_Desc = {
    Text = "Concluir \"Questionamento\" em qualquer dificuldade"
  },
  Task_52297_Desc = {
    Text = "Vença \"Tremor\" em qualquer dificuldade"
  },
  Task_52298_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer duas vezes no Ritual das Profundezas"
  },
  Task_52299_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer uma vez no Ritual das Profundezas"
  },
  Task_52300_Desc = {
    Text = "Concluir em qualquer nível \"Chegada\""
  },
  Task_52301_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer duas vezes no Ritual das Profundezas"
  },
  Task_52302_Desc = {
    Text = "Resposta do Abismo"
  },
  Task_52303_Desc = {
    Text = "Completar todas as tarefas de \"Sacrifício do Abismo·Concluir\" e \"Resposta do Abismo\""
  },
  Task_53694_Desc = {
    Text = "Íons Ativos Refinados chegam a 1000"
  },
  Task_53695_Desc = {
    Text = "Complete um total de 20 tarefas"
  },
  Task_53696_Desc = {
    Text = "Registro de retorno à escola - Dia 1"
  },
  Task_53697_Desc = {
    Text = "Conquiste 3 vitórias usando despertadores do reino do caos"
  },
  Task_53698_Desc = {
    Text = "Na reunião dos alunos, curta 10 vezes para os outros"
  },
  Task_53699_Desc = {
    Text = "Registro de retorno à escola - Dia 6"
  },
  Task_53700_Desc = {
    Text = "Registro de retorno à escola - Dia 5"
  },
  Task_53701_Desc = {Text = "Quarto dia"},
  Task_53702_Desc = {
    Text = "Segundo dia"
  },
  Task_53703_Desc = {
    Text = "Terceiro dia"
  },
  Task_53704_Desc = {
    Text = "Primeiro dia"
  },
  Task_53705_Desc = {
    Text = "Conquiste 3 vitórias usando despertadores do reino ultra"
  },
  Task_53706_Desc = {
    Text = "Registro de retorno à escola - Dia 4"
  },
  Task_53707_Desc = {
    Text = "Conquiste 3 vitórias usando despertadores do Reino da Carne"
  },
  Task_53708_Desc = {
    Text = "Conquiste 3 vitórias usando despertadores do Domínio do Mar Profundo"
  },
  Task_53709_Desc = {
    Text = "Registro de retorno à escola - Dia 2"
  },
  Task_53710_Desc = {
    Text = "Conclua qualquer treinamento de Despertar"
  },
  Task_53711_Desc = {
    Text = "Consumir um total de 50000 rosa dourada"
  },
  Task_53712_Desc = {
    Text = "Consuma 1500 Lingfétide"
  },
  Task_53713_Desc = {
    Text = "Ganhe 500 Íons Ativos Refinados"
  },
  Task_53714_Desc = {
    Text = "Acumular o consumo de 50w rosas douradas"
  },
  Task_53715_Desc = {
    Text = "Realize um total de 20 cerimônias de despertar em qualquer atividade de despertar"
  },
  Task_53716_Desc = {
    Text = "Concluir uma vez no reino sombrio ou na existência transcendental"
  },
  Task_53717_Desc = {
    Text = "Usar assistência do despertar de um ex-aluno 10 vezes"
  },
  Task_53718_Desc = {
    Text = "Registro de retorno à escola - Dia 3"
  },
  Task_53719_Desc = {
    Text = "Usar assistência do despertar de um ex-aluno"
  },
  Task_53720_Desc = {
    Text = "Use 3 cupons de ouro na loja"
  },
  Task_53721_Desc = {
    Text = "Consuma 180 Lingfétide"
  },
  Task_53722_Desc = {
    Text = "Executar 3 tarefas"
  },
  Task_53723_Desc = {
    Text = "Registro de retorno à escola - Dia 7"
  },
  Task_53724_Desc = {
    Text = "Ganhe 1000 Íons Ativos Minimalistas"
  },
  Task_53725_Desc = {
    Text = "Complete 1 vez a fase de teste do Despertar"
  },
  Task_53726_Desc = {
    Text = "Realizar 1 despertar"
  },
  Task_53982_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer em \"Lembranças de Rosas\" uma vez"
  },
  Task_53983_Desc = {
    Text = "Concluir qualquer dificuldade de \"Jogo de Marionetes\""
  },
  Task_53984_Desc = {
    Text = "Concluir qualquer dificuldade de \"Olhar\""
  },
  Task_53985_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer em \"Lembranças de Rosas\" duas vezes"
  },
  Task_53986_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer em \"Lembranças de Rosas\" uma vez"
  },
  Task_53987_Desc = {
    Text = "Use um despertador do Domínio do Caos em \"Lembranças de Rosas\" duas vezes"
  },
  Task_53988_Desc = {
    Text = "Memórias da Rosa: Domínio"
  },
  Task_53989_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo em \"Lembranças de Rosas\" uma vez"
  },
  Task_53990_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer em \"Lembranças de Rosas\" duas vezes"
  },
  Task_53991_Desc = {
    Text = "Conclua todas as missões de \"Memórias da Rosa·Concluído\""
  },
  Task_53992_Desc = {
    Text = "Concluir qualquer dificuldade de \"Roteiro Inacabado\""
  },
  Task_53993_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer em \"Lembranças de Rosas\" uma vez"
  },
  Task_53994_Desc = {
    Text = "Concluir \"Espinho de Rosa\" em qualquer dificuldade"
  },
  Task_53995_Desc = {
    Text = "Memórias da Rosa: Conclusão"
  },
  Task_53996_Desc = {
    Text = "Use o despertador do Ultra Domínio para vencer em \"Lembranças de Rosas\" duas vezes"
  },
  Task_53997_Desc = {
    Text = "Concluir \"Tio Longas Pernas\" em qualquer dificuldade"
  },
  Task_53998_Desc = {
    Text = "Concluir qualquer dificuldade de \"Presente\""
  },
  Task_53999_Desc = {
    Text = "Concluir qualquer dificuldade de \"Finale\""
  },
  Task_54000_Desc = {
    Text = "Concluir \"Peixe na Panela\" em qualquer dificuldade"
  },
  Task_54001_Desc = {
    Text = "Concluir \"Rosto\" em qualquer dificuldade"
  },
  Task_54542_Desc = {
    Text = "Complete 1 vitória nesta temporada"
  },
  Task_54542_Name = {Text = "1 vitória"},
  Task_54543_Desc = {
    Text = "Complete 6 vitórias nesta temporada"
  },
  Task_54543_Name = {
    Text = "6 vitórias"
  },
  Task_54544_Desc = {
    Text = "Complete 3 vitórias nesta temporada"
  },
  Task_54544_Name = {
    Text = "3 vitórias"
  },
  Task_54545_Desc = {
    Text = "Complete 10 vitórias nesta temporada"
  },
  Task_54545_Name = {
    Text = "10 vitórias"
  },
  Task_54546_Desc = {
    Text = "Complete 1 vitória nesta temporada"
  },
  Task_54546_Name = {Text = "1 vitória"},
  Task_54547_Desc = {
    Text = "Complete 10 vitórias nesta temporada"
  },
  Task_54547_Name = {
    Text = "10 vitórias"
  },
  Task_54548_Desc = {
    Text = "Complete 10 vitórias nesta temporada"
  },
  Task_54548_Name = {
    Text = "10 vitórias"
  },
  Task_54549_Desc = {
    Text = "Complete 6 vitórias nesta temporada"
  },
  Task_54549_Name = {
    Text = "6 vitórias"
  },
  Task_54550_Desc = {
    Text = "Complete 1 vitória nesta temporada"
  },
  Task_54550_Name = {Text = "1 vitória"},
  Task_54551_Desc = {
    Text = "Complete 3 vitórias nesta temporada"
  },
  Task_54551_Name = {
    Text = "3 vitórias"
  },
  Task_54552_Desc = {
    Text = "Complete 6 vitórias nesta temporada"
  },
  Task_54552_Name = {
    Text = "6 vitórias"
  },
  Task_54553_Desc = {
    Text = "Complete 3 vitórias nesta temporada"
  },
  Task_54553_Name = {
    Text = "3 vitórias"
  },
  Task_54554_Desc = {
    Text = "Complete 6 vitórias nesta temporada"
  },
  Task_54554_Name = {
    Text = "6 vitórias"
  },
  Task_54555_Desc = {
    Text = "Complete 1 vitória nesta temporada"
  },
  Task_54555_Name = {Text = "1 vitória"},
  Task_54556_Desc = {
    Text = "Complete 10 vitórias nesta temporada"
  },
  Task_54556_Name = {
    Text = "10 vitórias"
  },
  Task_54557_Desc = {
    Text = "Complete 3 vitórias nesta temporada"
  },
  Task_54557_Name = {
    Text = "3 vitórias"
  },
  Task_54585_Desc = {
    Text = "Extrair um total de 1000 primordial de prata"
  },
  Task_54586_Desc = {
    Text = "Extrair um total de 3000 primordial de prata"
  },
  Task_54587_Desc = {
    Text = "Extrair um total de 6000 primordial de prata"
  },
  Task_54588_Desc = {
    Text = "Extrair um total de 10000 primordial de prata"
  },
  Task_54589_Desc = {
    Text = "Extrair um total de 30000 primordial de prata"
  },
  Task_54590_Desc = {
    Text = "Extrair um total de 60000 primordial de prata"
  },
  Task_54591_Desc = {
    Text = "Extrair um total de 100000 primordial de prata"
  },
  Task_55092_Desc = {
    Text = "Pode ser reivindicado após concluir todas as missões deste capítulo"
  },
  Task_55092_Name = {
    Text = "Maestria em Domínios VII"
  },
  Task_55093_Desc = {
    Text = "Pode ser reivindicado após concluir todas as missões deste capítulo"
  },
  Task_55093_Name = {
    Text = "Maestria em Domínios VI"
  },
  Task_55094_Desc = {
    Text = "Eleve três personagens da carne ao nível 60"
  },
  Task_55094_Name = {
    Text = "Maestria em Domínios VII"
  },
  Task_55095_Desc = {
    Text = "Eleve três personagens abissais ao nível 60"
  },
  Task_55095_Name = {
    Text = "Maestria em Domínios VII"
  },
  Task_55096_Desc = {
    Text = "Eleve três personagens do caos ao nível 60"
  },
  Task_55096_Name = {
    Text = "Maestria em Domínios VII"
  },
  Task_55097_Desc = {
    Text = "Pode ser reivindicado após concluir todas as missões deste capítulo"
  },
  Task_55097_Name = {
    Text = "Maestria em Domínios VIII"
  },
  Task_55098_Desc = {
    Text = "Eleve três personagens extradimensionais ao nível 60"
  },
  Task_55098_Name = {
    Text = "Maestria em Domínios VII"
  },
  Task_55099_Desc = {
    Text = "Eleve um personagem extradimensional ao nível 60"
  },
  Task_55099_Name = {
    Text = "Maestria em Domínios VI"
  },
  Task_55100_Desc = {
    Text = "Eleve um personagem do caos ao nível 60"
  },
  Task_55100_Name = {
    Text = "Maestria em Domínios VI"
  },
  Task_55101_Desc = {
    Text = "Eleve um personagem abissal ao nível 60"
  },
  Task_55101_Name = {
    Text = "Maestria em Domínios VI"
  },
  Task_55102_Desc = {
    Text = "Eleve um personagem da carne ao nível 60"
  },
  Task_55102_Name = {
    Text = "Maestria em Domínios VI"
  },
  Task_55103_Desc = {
    Text = "Eleve seis personagens extradimensionais ao nível 60"
  },
  Task_55103_Name = {
    Text = "Maestria em Domínios VIII"
  },
  Task_55104_Desc = {
    Text = "Eleve seis personagens abissais ao nível 60"
  },
  Task_55104_Name = {
    Text = "Maestria em Domínios VIII"
  },
  Task_55105_Desc = {
    Text = "Eleve seis personagens da carne ao nível 60"
  },
  Task_55105_Name = {
    Text = "Maestria em Domínios VIII"
  },
  Task_55106_Desc = {
    Text = "Eleve seis personagens do caos ao nível 60"
  },
  Task_55106_Name = {
    Text = "Maestria em Domínios VIII"
  },
  Task_55177_Desc = {
    Text = "Conclua todas as tarefas em \"Jardim de memórias: Concluir\""
  },
  Task_55178_Desc = {
    Text = "Memórias do jardim · Domínio"
  },
  Task_55179_Desc = {
    Text = "Casa de Flores da Colette"
  },
  Task_55180_Desc = {
    Text = "Use o despertador do Domínio do Caos para vencer duas vezes em \"Memórias do Jardim\""
  },
  Task_55181_Desc = {
    Text = "Concluir qualquer dificuldade de \"Pequeno Reino\""
  },
  Task_55182_Desc = {
    Text = "Use um despertador do Domínio do Caos em \"Memórias do Jardim\" uma vez"
  },
  Task_55183_Desc = {
    Text = "Memórias do jardim · Conclusão"
  },
  Task_55184_Desc = {
    Text = "Concluir qualquer dificuldade de \"Poema Florescente\""
  },
  Task_55185_Desc = {
    Text = "Troque poemas no \"jardim de rosas\" para receber 100 recompensas"
  },
  Task_55186_Desc = {
    Text = "Troque poemas no \"jardim de rosas\" para receber 200 recompensas"
  },
  Task_55187_Desc = {
    Text = "Concluir qualquer dificuldade de \"Cinzas\""
  },
  Task_55188_Desc = {
    Text = "Use o despertador do Domínio da Carne para vencer em \"Memórias do Jardim\" duas vezes"
  },
  Task_55189_Desc = {
    Text = "No \"canteiro de lírios\", trocar poemas para receber 200 recompensas"
  },
  Task_55190_Desc = {
    Text = "No \"canteiro de lírios\", trocar poemas para receber 100 recompensas"
  },
  Task_55191_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer uma vez em \"Memórias do Jardim\""
  },
  Task_55192_Desc = {
    Text = "Concluir Registro de Missão \"Morada das Rosas\""
  },
  Task_55193_Desc = {
    Text = "Concluir qualquer dificuldade de \"Mãos Dadas\""
  },
  Task_55194_Desc = {
    Text = "Concluir qualquer dificuldade de \"Primeira Rosa\""
  },
  Task_55195_Desc = {
    Text = "Troca de poemas em \"Jardim de Íris\", obtendo 200 vezes de retorno"
  },
  Task_55196_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer em \"Memórias do Jardim\" uma vez"
  },
  Task_55197_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer em \"Memórias do Jardim\" duas vezes"
  },
  Task_55198_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer em \"Memórias do Jardim\" duas vezes"
  },
  Task_55199_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer em \"Memórias do Jardim\" uma vez"
  },
  Task_55200_Desc = {
    Text = "Troca de poemas em \"Jardim de Íris\", obtendo 100 vezes de retorno"
  },
  Task_55426_Desc = {
    Text = "Derrote Colette"
  },
  Task_55426_Name = {Text = "Alvo"},
  Task_55852_Desc = {
    Text = "Eleve um desperto ao nível 70"
  },
  Task_55852_Name = {Text = "Missão 2"},
  Task_55853_Desc = {
    Text = "Concluir Capítulo Esquecido, Capítulo 7: Normal"
  },
  Task_55853_Name = {Text = "Missão 3"},
  Task_55854_Desc = {
    Text = "Eleve quatro despertos ao nível 62"
  },
  Task_55854_Name = {Text = "Missão 1"},
  Task_55855_Desc = {
    Text = "Qualquer despertador que iluminar alcance profundidade de personalidade 4"
  },
  Task_55855_Name = {Text = "Missão 4"},
  Task_55856_Desc = {
    Text = "Valor de treino de fusão atingiu 150"
  },
  Task_55856_Name = {Text = "Missão 5"},
  Task_55857_Desc = {
    Text = "Concluir todas as missões da fase para receber a recompensa"
  },
  Task_55857_Name = {
    Text = "Oitava fase"
  },
  Task_55858_Desc = {
    Text = "Concluir todas as missões da fase para receber a recompensa"
  },
  Task_55858_Name = {
    Text = "Sétima Fase"
  },
  Task_55859_Desc = {
    Text = "Eleve um desperto ao nível 62"
  },
  Task_55859_Name = {Text = "Missão 2"},
  Task_55860_Desc = {
    Text = "Concluir Capítulo Esquecido, Capítulo 6: Normal"
  },
  Task_55860_Name = {Text = "Missão 3"},
  Task_55861_Desc = {
    Text = "Aumente qualquer habilidade do despertador para o nível 6"
  },
  Task_55861_Name = {Text = "Missão 1"},
  Task_55862_Desc = {
    Text = "Ative qualquer talento de despertar uma vez"
  },
  Task_55862_Name = {Text = "Missão 4"},
  Task_55863_Desc = {
    Text = "Valor de treino de fusão atingiu 50"
  },
  Task_55863_Name = {Text = "Missão 5"},
  Task_56002_Desc = {
    Text = "Completar a consciência errante \"Queda do Gigante\" em dificuldade difícil"
  },
  Task_56002_Name = {
    Text = "Coragem Incomparável·Difícil"
  },
  Task_56003_Desc = {
    Text = "Completar a consciência errante \"Tudo como Sempre\" em dificuldade difícil"
  },
  Task_56003_Name = {
    Text = "Cidades Invisíveis·Difícil"
  },
  Task_56004_Desc = {
    Text = "Concluir a Navegação na consciência \"A Queda do Gigante\""
  },
  Task_56004_Name = {
    Text = "Coragem Incomparável"
  },
  Task_56005_Desc = {
    Text = "Conclua o Registro de Tarefa \"Fissão Tranquila\" em dificuldade difícil"
  },
  Task_56005_Name = {
    Text = "Voltar à nascente do rio · Difícil"
  },
  Task_56006_Desc = {
    Text = "Conclua o Registro de Tarefa \"Cor do Sangue\" em dificuldade difícil"
  },
  Task_56006_Name = {
    Text = "Misericórdia Eterna · Difícil"
  },
  Task_56007_Desc = {
    Text = "Conclua o Registro de Tarefa \"Fissão Tranquila\""
  },
  Task_56007_Name = {
    Text = "Voltar à nascente do rio"
  },
  Task_56008_Desc = {
    Text = "Conclua o Registro de Tarefa \"Cor do Sangue\""
  },
  Task_56008_Name = {
    Text = "Misericórdia Eterna"
  },
  Task_56009_Desc = {
    Text = "Completar \"Profanação\" no paisagem dos sonhos"
  },
  Task_56009_Name = {
    Text = "Fé distorcida"
  },
  Task_56103_Desc = {
    Text = "Sobrecarregar o inimigo com 50000 camadas de veneno"
  },
  Task_56103_Name = {
    Text = "Veneno da Realidade III"
  },
  Task_56104_Desc = {
    Text = "Sobrecarregar o inimigo com 100000 camadas de veneno"
  },
  Task_56104_Name = {
    Text = "Veneno da Realidade IV"
  },
  Task_56106_Desc = {
    Text = "Possui 6 Despertos de nível 80"
  },
  Task_56106_Name = {
    Text = "\"Poder Transcendente\" V"
  },
  Task_56107_Desc = {
    Text = "Completar \"Além do Horizonte - Parte 1\" na Paisagem dos Sonhos"
  },
  Task_56107_Name = {Text = "Queda"},
  Task_56108_Desc = {
    Text = "Completar 200 vezes o mergulho fantasmal"
  },
  Task_56108_Name = {
    Text = "Aventuras no coração dos sonhos"
  },
  Task_56109_Desc = {
    Text = "Completar 300 vezes o mergulho fantasmal"
  },
  Task_56109_Name = {
    Text = "Caminhante dos sonhos"
  },
  Task_56110_Desc = {
    Text = "Completar 500 vezes o mergulho fantasmal"
  },
  Task_56110_Name = {
    Text = "Mestre dos Sonhos"
  },
  Task_56111_Desc = {
    Text = "Possui 8 Despertos de nível 80"
  },
  Task_56111_Name = {
    Text = "\"Poder Transcendente\" VI"
  },
  Task_56112_Desc = {
    Text = "Possui 10 Despertos de nível 80"
  },
  Task_56112_Name = {
    Text = "\"Poder Transcendente\" VII"
  },
  Task_56113_Desc = {
    Text = "Alcançar nível 10 de afinidade com 8 ativadores"
  },
  Task_56113_Name = {
    Text = "Encontros sem conhecer"
  },
  Task_56115_Desc = {
    Text = "Síntese de materiais 11111 vezes"
  },
  Task_56115_Name = {
    Text = "O cadinho em alta velocidade entrou em Missaga"
  },
  Task_56116_Desc = {
    Text = "Possui 200 contratos de nível 12"
  },
  Task_56116_Name = {
    Text = "Guardião do tabu IV"
  },
  Task_56117_Desc = {
    Text = "Alcançar nível 10 de afinidade com 4 ativadores"
  },
  Task_56117_Name = {
    Text = "Parceiro em sintonia IX"
  },
  Task_56118_Desc = {
    Text = "Atualizar a habilidade do Despertador 400 vezes"
  },
  Task_56118_Name = {
    Text = "\"Mestre de Todas as Armas\" II"
  },
  Task_56120_Desc = {
    Text = "Possui 30 Despertos de nível 80"
  },
  Task_56120_Name = {
    Text = "Declaração de guerra à ilusão III"
  },
  Task_56121_Desc = {
    Text = "Possui 25 Despertos de nível 80"
  },
  Task_56121_Name = {
    Text = "Declaração de guerra à ilusão II"
  },
  Task_56122_Desc = {
    Text = "Possui 20 Despertos de nível 80"
  },
  Task_56122_Name = {
    Text = "Declaração de guerra à ilusão I"
  },
  Task_56123_Desc = {
    Text = "Possui 15 Despertos de nível 80"
  },
  Task_56123_Name = {
    Text = "\"Poder Transcendente\" VIII"
  },
  Task_56126_Desc = {
    Text = "Possui 40 Despertos de nível 80"
  },
  Task_56126_Name = {
    Text = "Declaração de guerra à ilusão V"
  },
  Task_56127_Desc = {
    Text = "Possui 35 Despertos de nível 80"
  },
  Task_56127_Name = {
    Text = "Declaração de guerra à ilusão IV"
  },
  Task_56128_Desc = {
    Text = "Consumir um total de 250000 sigilo negro"
  },
  Task_56128_Name = {
    Text = "Bem-vindo \"Luz\" V"
  },
  Task_56129_Desc = {
    Text = "Consumir um total de 1000000 sigilo negro"
  },
  Task_56129_Name = {
    Text = "Bem-vindo \"Luz\" VII"
  },
  Task_56130_Desc = {
    Text = "Consumir um total de 500000 sigilo negro"
  },
  Task_56130_Name = {
    Text = "Bem-vindo \"Luz\" VI"
  },
  Task_56131_Desc = {
    Text = "Atualizar a habilidade do Despertador 800 vezes"
  },
  Task_56131_Name = {
    Text = "\"Mestre de Todas as Armas\" VI"
  },
  Task_56132_Desc = {
    Text = "Atualizar a habilidade do Despertador 700 vezes"
  },
  Task_56132_Name = {
    Text = "\"Mestre de Todas as Armas\" V"
  },
  Task_56133_Desc = {
    Text = "Atualizar a habilidade do Despertador 600 vezes"
  },
  Task_56133_Name = {
    Text = "\"Mestre de Todas as Armas\" IV"
  },
  Task_56134_Desc = {
    Text = "Atualizar a habilidade do Despertador 500 vezes"
  },
  Task_56134_Name = {
    Text = "\"Mestre de Todas as Armas\" III"
  },
  Task_56135_Desc = {
    Text = "Completar 5000 transcrições de pacto"
  },
  Task_56135_Name = {
    Text = "Preto iridescente"
  },
  Task_56136_Desc = {
    Text = "Completar 2500 transcrições de pacto"
  },
  Task_56136_Name = {
    Text = "Coração volúvel"
  },
  Task_56137_Desc = {
    Text = "Completar 1000 transcrições de pacto"
  },
  Task_56137_Name = {
    Text = "Volte ao rascunho original!"
  },
  Task_56138_Desc = {
    Text = "Atualizar a habilidade do Despertador 900 vezes"
  },
  Task_56138_Name = {
    Text = "\"Mestre de Todas as Armas\" VII"
  },
  Task_56140_Desc = {
    Text = "Completar 10000 transcrições de pacto"
  },
  Task_56140_Name = {
    Text = "Demônio do Cliente"
  },
  Task_56156_Desc = {
    Text = "Acúmulo da roda do destino 800 vezes"
  },
  Task_56156_Name = {
    Text = "Futuro do Emaranhamento Quântico II"
  },
  Task_56157_Desc = {
    Text = "Acúmulo da roda do destino 900 vezes"
  },
  Task_56157_Name = {
    Text = "Futuro do Emaranhamento Quântico III"
  },
  Task_56161_Desc = {
    Text = "A afinidade de Horla alcançou o nível 10"
  },
  Task_56162_Desc = {
    Text = "Miryam alcançou o nível 10 de afinidade"
  },
  Task_56177_Desc = {
    Text = "Obtenha 80 tipos diferentes de Destinos"
  },
  Task_56177_Name = {
    Text = "Tecelão do Destino"
  },
  Task_56178_Desc = {
    Text = "Obtenha 70 tipos diferentes de Destinos"
  },
  Task_56178_Name = {
    Text = "Controlador do efêmero"
  },
  Task_56179_Desc = {
    Text = "Atualizar a habilidade do Despertador 300 vezes"
  },
  Task_56179_Name = {
    Text = "\"Mestre de Todas as Armas\" I"
  },
  Task_56180_Desc = {
    Text = "Acúmulo da roda do destino 1100 vezes"
  },
  Task_56180_Name = {
    Text = "Futuro do Emaranhamento Quântico V"
  },
  Task_56181_Desc = {
    Text = "Acúmulo da roda do destino 1200 vezes"
  },
  Task_56181_Name = {
    Text = "Futuro do Emaranhamento Quântico VI"
  },
  Task_56182_Desc = {
    Text = "Curtir 1000 vezes"
  },
  Task_56182_Name = {
    Text = "Bandido Social"
  },
  Task_56184_Desc = {
    Text = "Curtir 250 vezes"
  },
  Task_56184_Name = {
    Text = "Um grande passo para fora"
  },
  Task_56185_Desc = {
    Text = "Curtir 500 vezes"
  },
  Task_56185_Name = {
    Text = "Um grande passo em direção ao mundo"
  },
  Task_56186_Desc = {
    Text = "Desmontar 2000 Rodas da Vida"
  },
  Task_56186_Name = {
    Text = "Mestre do destino"
  },
  Task_56187_Desc = {
    Text = "Desmontar 1000 Rodas do Destino"
  },
  Task_56187_Name = {
    Text = "Agarre o destino pela garganta"
  },
  Task_56188_Desc = {
    Text = "Obtenha 60 tipos diferentes de Destinos"
  },
  Task_56188_Name = {
    Text = "Aprendiz do destino II"
  },
  Task_56189_Desc = {
    Text = "Obtenha 50 tipos diferentes de Destinos"
  },
  Task_56189_Name = {
    Text = "Aprendiz do destino I"
  },
  Task_56191_Desc = {
    Text = "Acúmulo da roda do destino 1000 vezes"
  },
  Task_56191_Name = {
    Text = "Futuro do Emaranhamento Quântico IV"
  },
  Task_56192_Desc = {
    Text = "Desmontar 500 Rodas da Vida"
  },
  Task_56192_Name = {
    Text = "Desafiar o destino"
  },
  Task_56349_Desc = {
    Text = "Recuar o chefe \"aigis\""
  },
  Task_56349_Name = {Text = "Alvo"},
  Task_56350_Desc = {
    Text = "Repele o chefe \"Dafdell\""
  },
  Task_56350_Name = {Text = "Alvo"},
  Task_56351_Desc = {
    Text = "Recuar o chefe \"leigh\""
  },
  Task_56351_Name = {Text = "Alvo"},
  Task_56352_Desc = {
    Text = "Recuar o chefe \"a horla\""
  },
  Task_56352_Name = {Text = "Alvo"},
  Task_56353_Desc = {
    Text = "Repele o chefe \"24\""
  },
  Task_56353_Name = {Text = "Alvo"},
  Task_56412_Desc = {
    Text = "Concluir qualquer dificuldade de \"Sua Chegada\""
  },
  Task_56413_Desc = {
    Text = "Concluir \"Executor\" em qualquer dificuldade"
  },
  Task_56414_Desc = {
    Text = "Útero Sombrio·Concluir"
  },
  Task_56415_Desc = {
    Text = "Concluir \"Mortalha\" em qualquer dificuldade"
  },
  Task_56416_Desc = {
    Text = "Útero Sombrio·Domínio"
  },
  Task_56417_Desc = {
    Text = "Concluir \"Hibernação\" em qualquer dificuldade"
  },
  Task_56420_Desc = {
    Text = "Concluir qualquer dificuldade de \"Massacre de Cordeiros\""
  },
  Task_56421_Desc = {
    Text = "Concluir qualquer dificuldade de \"Fenda Espaciotemporal\""
  },
  Task_56422_Desc = {
    Text = "Concluir \"Estrela Amarela\" em qualquer dificuldade"
  },
  Task_57121_Desc = {
    Text = "Completar o nível de loucura de\"massacre de cordeiro\""
  },
  Task_57122_Desc = {
    Text = "Completar o nível de loucura de\"executor\""
  },
  Task_57123_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer em \"Útero das Trevas\" duas vezes"
  },
  Task_57124_Desc = {
    Text = "Use o despertador do Ultra Domínio para vencer em \"Útero das Trevas\" duas vezes"
  },
  Task_57125_Desc = {
    Text = "Completar o nível de loucura de\"sua chegada\""
  },
  Task_57126_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer em \"Útero das Trevas\" uma vez"
  },
  Task_57127_Desc = {
    Text = "Completar o nível de loucura de\"fendas espaço-temporais\""
  },
  Task_57128_Desc = {
    Text = "Concluir no nível de loucura \"Estrela Amarela\""
  },
  Task_57129_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer em \"Útero das Trevas\" uma vez"
  },
  Task_57130_Desc = {
    Text = "Completar o nível de loucura de\"hibernação\""
  },
  Task_57131_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer duas vezes em \"Útero das Trevas\""
  },
  Task_57132_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer uma vez no \"Útero das Trevas\""
  },
  Task_57133_Desc = {
    Text = "Conclua todas as missões de \"Útero Negro·Concluído\" e \"Útero Negro·Domínio\""
  },
  Task_57134_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer duas vezes no \"Útero das Trevas\""
  },
  Task_57135_Desc = {
    Text = "Completar o nível de loucura de\"tela de sepultura\""
  },
  Task_57136_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer em \"Útero das Trevas\" uma vez"
  },
  Task_57137_Desc = {
    Text = "Útero Sombrio·Loucura"
  },
  Task_57369_Desc = {
    Text = "Concluir \"Galho\" em qualquer dificuldade"
  },
  Task_57370_Desc = {
    Text = "Lenda da noite lunar·Loucura"
  },
  Task_57371_Desc = {
    Text = "Concluir qualquer dificuldade de \"Mistério da Sala Fechada\""
  },
  Task_57372_Desc = {
    Text = "Lenda da noite lunar·Concluir"
  },
  Task_57373_Desc = {
    Text = "Completar o nível de loucura de\"transportando galho\""
  },
  Task_57374_Desc = {
    Text = "Concluir qualquer dificuldade de \"Corpo Sem Cabeça\""
  },
  Task_57375_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer em \"Lendas sob a lua\" duas vezes"
  },
  Task_57376_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer em \"Lendas sob a lua\" duas vezes"
  },
  Task_57377_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer em \"Lendas sob a lua\" uma vez"
  },
  Task_57378_Desc = {
    Text = "Vença a \"Visitante Indesejado\" na dificuldade de loucura"
  },
  Task_57379_Desc = {
    Text = "Completar o nível de loucura de\"corpo sem cabeça\""
  },
  Task_57380_Desc = {
    Text = "Completar todas as tarefas de \"Contos ao Luar·Concluir\""
  },
  Task_57381_Desc = {
    Text = "Completar o nível de loucura de\"dilema do quarto\""
  },
  Task_57382_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer em \"Lendas sob a lua\" uma vez"
  },
  Task_57383_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer em \"Lendas sob a lua\" duas vezes"
  },
  Task_57384_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo em \"Lendas sob a lua\" uma vez"
  },
  Task_57385_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer em \"Lendas sob a lua\" duas vezes"
  },
  Task_57386_Desc = {
    Text = "Concluir qualquer dificuldade de \"Sorte dos Medíocres\""
  },
  Task_57387_Desc = {
    Text = "Vença a \"Depoimento Ausente\" na dificuldade de loucura"
  },
  Task_57388_Desc = {
    Text = "Concluir qualquer dificuldade de \"Amigo Detetive\""
  },
  Task_57389_Desc = {
    Text = "Concluir qualquer dificuldade de \"Visitante Inesperado\""
  },
  Task_57390_Desc = {
    Text = "Use um despertador do Domínio do Caos em \"Lendas sob a lua\" uma vez"
  },
  Task_57391_Desc = {
    Text = "Lenda da noite lunar·Domínio"
  },
  Task_57392_Desc = {
    Text = "Vença \"Amigo Detetive\" na dificuldade de loucura"
  },
  Task_57393_Desc = {
    Text = "Concluir qualquer dificuldade de \"Confissão de Alibi\""
  },
  Task_57394_Desc = {
    Text = "Completar o nível de loucura de\"sortudo plebeu\""
  },
  Task_57404_Desc = {
    Text = "Concluir qualquer dificuldade de \"Epílogo\""
  },
  Task_57405_Desc = {
    Text = "Concluir qualquer dificuldade de \"Truque Reverso\""
  },
  Task_57406_Desc = {
    Text = "Completar o nível de loucura de\"pós-escrito\""
  },
  Task_57407_Desc = {
    Text = "Completar o nível de loucura de\"virada mística\""
  },
  Task_57409_Desc = {
    Text = "Concluir Registro de Missão \"Boa Caça!\""
  },
  Task_57570_Desc = {
    Text = "Concluir qualquer dificuldade de \"Truque Reverso\""
  },
  Task_57571_Desc = {
    Text = "Concluir qualquer dificuldade de \"Amigo Detetive\""
  },
  Task_57572_Desc = {
    Text = "Concluir qualquer dificuldade de \"Corpo Sem Cabeça\""
  },
  Task_57573_Desc = {
    Text = "Concluir qualquer dificuldade de \"Massacre de Cordeiros\""
  },
  Task_57574_Desc = {
    Text = "Concluir qualquer dificuldade de \"Confissão de Alibi\""
  },
  Task_57575_Desc = {
    Text = "Concluir \"Estrela Amarela\" em qualquer dificuldade"
  },
  Task_57576_Desc = {
    Text = "Concluir qualquer dificuldade de \"Sua Chegada\""
  },
  Task_57577_Desc = {
    Text = "Concluir \"Executor\" em qualquer dificuldade"
  },
  Task_57578_Desc = {
    Text = "Concluir qualquer dificuldade de \"Epílogo\""
  },
  Task_57579_Desc = {
    Text = "Concluir \"Mortalha\" em qualquer dificuldade"
  },
  Task_57580_Desc = {
    Text = "Concluir qualquer dificuldade de \"Visitante Inesperado\""
  },
  Task_57581_Desc = {
    Text = "Concluir \"Hibernação\" em qualquer dificuldade"
  },
  Task_57582_Desc = {
    Text = "Concluir qualquer dificuldade de \"Fenda Espaciotemporal\""
  },
  Task_57583_Desc = {
    Text = "Concluir \"Galho\" em qualquer dificuldade"
  },
  Task_57584_Desc = {
    Text = "Concluir qualquer dificuldade de \"Sorte dos Medíocres\""
  },
  Task_57585_Desc = {
    Text = "Concluir qualquer dificuldade de \"Mistério da Sala Fechada\""
  },
  Task_58104_Desc = {
    Text = "Concluir qualquer dificuldade de \"Confissão\""
  },
  Task_58107_Desc = {
    Text = "Concluir qualquer dificuldade de \"Acusação\""
  },
  Task_58109_Desc = {
    Text = "Vença \"Paranoia\" na dificuldade de loucura"
  },
  Task_58110_Desc = {
    Text = "Concluir qualquer dificuldade de \"Disputa\""
  },
  Task_58111_Desc = {
    Text = "Concluir qualquer dificuldade de \"Disputa\""
  },
  Task_58112_Desc = {
    Text = "Concluir qualquer dificuldade de \"Confissão\""
  },
  Task_58113_Desc = {
    Text = "Concluir qualquer dificuldade de \"Paranoia\""
  },
  Task_58114_Desc = {
    Text = "Completar o nível de loucura de\"confissão\""
  },
  Task_58115_Desc = {
    Text = "Concluir qualquer dificuldade de \"Exigência\""
  },
  Task_58118_Desc = {
    Text = "Completar o nível de loucura de\"acusação\""
  },
  Task_58119_Desc = {
    Text = "Completar o nível de loucura de\"sequestro\""
  },
  Task_58120_Desc = {
    Text = "Completar todos os níveis de \"Caminho da Igreja\" em qualquer dificuldade"
  },
  Task_58122_Desc = {
    Text = "Concluir qualquer dificuldade de \"Acusação\""
  },
  Task_58123_Desc = {
    Text = "Local de venda beneficente da igreja"
  },
  Task_58124_Desc = {
    Text = "Concluir qualquer dificuldade de \"Paranoia\""
  },
  Task_58126_Desc = {
    Text = "Concluir qualquer dificuldade de \"Exigência\""
  },
  Task_58128_Desc = {
    Text = "Caminho da igreja · Loucura"
  },
  Task_58130_Desc = {
    Text = "Caminho da igreja · Crescimento"
  },
  Task_58131_Desc = {
    Text = "Vença a \"Conflito\" na dificuldade de loucura"
  },
  Task_58132_Desc = {
    Text = "\"Venda Mágica do Grande John\" compre 100 vezes"
  },
  Task_58133_Desc = {
    Text = "\"Venda Mágica do Grande John\" compre 200 vezes"
  },
  Task_58134_Desc = {
    Text = "\"Loja da Sra. Grey\" compre 100 vezes"
  },
  Task_58135_Desc = {
    Text = "\"Loja da Sra. Grey\" compre 200 vezes"
  },
  Task_58136_Desc = {
    Text = "Comprar 200 vezes na \"Venda Especial de Smith\""
  },
  Task_58137_Desc = {
    Text = "Comprar 100 vezes na \"Venda Especial de Smith\""
  },
  Task_58138_Desc = {
    Text = "Concluir o evento de investigação\"{s1}\""
  },
  Task_58500_Desc = {
    Text = "Som tonante·Concluir"
  },
  Task_58501_Desc = {
    Text = "Completar o nível de loucura de\"orquestra\""
  },
  Task_58502_Desc = {
    Text = "Concluir qualquer dificuldade de \"Prelúdio\""
  },
  Task_58503_Desc = {
    Text = "Concluir qualquer dificuldade de \"Minueto\""
  },
  Task_58504_Desc = {
    Text = "Concluir qualquer dificuldade de \"Eco\""
  },
  Task_58505_Desc = {
    Text = "Concluir qualquer dificuldade de \"Finale\""
  },
  Task_58506_Desc = {
    Text = "Concluir qualquer dificuldade de \"Adagio\""
  },
  Task_58507_Desc = {
    Text = "Completar o nível de loucura de\"allegro\""
  },
  Task_58508_Desc = {
    Text = "Completar o nível de loucura de\"menuet\""
  },
  Task_58509_Desc = {
    Text = "Concluir qualquer dificuldade de \"Eco\""
  },
  Task_58510_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer 1 vez em \"Som Estrondoso\""
  },
  Task_58511_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer 2 vezes em \"Som Estrondoso\""
  },
  Task_58512_Desc = {
    Text = "Concluir \"Sonho Perdido\" em qualquer dificuldade"
  },
  Task_58513_Desc = {
    Text = "Som tonante·Domínio"
  },
  Task_58514_Desc = {
    Text = "Vença o \"Eco\" na dificuldade de loucura"
  },
  Task_58515_Desc = {
    Text = "Concluir qualquer dificuldade de \"Minueto\""
  },
  Task_58516_Desc = {
    Text = "Som tonante·Loucura"
  },
  Task_58517_Desc = {
    Text = "Concluir qualquer dificuldade de \"Allegro\""
  },
  Task_58518_Desc = {
    Text = "Completar o nível de loucura de\"abertura\""
  },
  Task_58519_Desc = {
    Text = "Concluir qualquer dificuldade de \"Orquestração\""
  },
  Task_58520_Desc = {
    Text = "Completar o nível de loucura de\"largo\""
  },
  Task_58521_Desc = {
    Text = "Concluir qualquer dificuldade de \"Adagio\""
  },
  Task_58522_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer em \"Som Trovejante\" duas vezes"
  },
  Task_58523_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer em \"Som Estrondoso\" uma vez"
  },
  Task_58524_Desc = {
    Text = "Concluir qualquer dificuldade de \"Queda do Pano\""
  },
  Task_58525_Desc = {
    Text = "Completar o nível de loucura de\"finale\""
  },
  Task_58526_Desc = {
    Text = "Concluir no nível de loucura \"Chamada dos Perdedores\""
  },
  Task_58527_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer em \"Som Estrondoso\" duas vezes"
  },
  Task_58528_Desc = {
    Text = "Use um despertador do Ultra Domínio em \"Som Estrondoso\" uma vez"
  },
  Task_58529_Desc = {
    Text = "Concluir qualquer dificuldade de \"Allegro\""
  },
  Task_58530_Desc = {
    Text = "Conclua todas as missões de \"Som Estrondoso·Concluído\""
  },
  Task_58531_Desc = {
    Text = "Concluir qualquer dificuldade de \"Prelúdio\""
  },
  Task_58532_Desc = {
    Text = "Concluir qualquer dificuldade de \"Queda do Pano\""
  },
  Task_58533_Desc = {
    Text = "Concluir qualquer dificuldade de \"Orquestração\""
  },
  Task_58534_Desc = {
    Text = "Concluir \"Sonho Perdido\" em qualquer dificuldade"
  },
  Task_58535_Desc = {
    Text = "Concluir qualquer dificuldade de \"Finale\""
  },
  Task_58536_Desc = {
    Text = "Completar o nível de loucura de\"cena final\""
  },
  Task_58537_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer em \"Som Estrondoso\" uma vez"
  },
  Task_58538_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer em \"Som Estrondoso\" duas vezes"
  },
  Task_58989_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_58989_Name = {
    Text = "Acabe rápido"
  },
  Task_58990_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_58990_Name = {
    Text = "Acabe rápido"
  },
  Task_58991_Desc = {
    Text = "Puxe pelo menos 5 cartas extras em 1 rodada na batalha final"
  },
  Task_58991_Name = {
    Text = "Comprar carta!"
  },
  Task_58992_Desc = {
    Text = "No máximo 2 cartas de sintoma ao passar"
  },
  Task_58992_Name = {
    Text = "Economia de energia"
  },
  Task_58993_Desc = {
    Text = "Obtenha no mínimo 4 tipos diferentes de oração"
  },
  Task_58993_Name = {
    Text = "Marca Espiritual"
  },
  Task_58994_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_58994_Name = {
    Text = "Acabe rápido"
  },
  Task_58995_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_58995_Name = {
    Text = "Acabe rápido"
  },
  Task_58996_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_58996_Name = {
    Text = "Acabe rápido"
  },
  Task_58997_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_58997_Name = {
    Text = "Acabe rápido"
  },
  Task_58998_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_58998_Name = {
    Text = "Acabe rápido"
  },
  Task_58999_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_58999_Name = {
    Text = "Acabe rápido"
  },
  Task_59000_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_59000_Name = {
    Text = "Acabe rápido"
  },
  Task_59001_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_59001_Name = {
    Text = "Aprovação perfeita"
  },
  Task_59002_Desc = {
    Text = "No máximo 3 cartas de sintoma ao passar"
  },
  Task_59002_Name = {
    Text = "Economia de energia"
  },
  Task_59003_Desc = {
    Text = "No máximo 2 cartas de sintoma ao passar"
  },
  Task_59003_Name = {
    Text = "Economia de energia"
  },
  Task_59004_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_59004_Name = {
    Text = "Aprovação perfeita"
  },
  Task_59005_Desc = {
    Text = "Concluir carregando pelo menos 8 criações"
  },
  Task_59005_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_59006_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_59006_Name = {
    Text = "Aprovação perfeita"
  },
  Task_59007_Desc = {
    Text = "Levar pelo menos 1 relíquia amaldiçoada ao passar"
  },
  Task_59007_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_59008_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_59008_Name = {
    Text = "Aprovação perfeita"
  },
  Task_59009_Desc = {
    Text = "Jogue pelo menos 6 cartas em 1 rodada na batalha final"
  },
  Task_59009_Name = {Text = "Minha vez"},
  Task_59010_Desc = {
    Text = "Acumule pelo menos 65% da saúde máxima em escudo em 1 rodada na batalha final"
  },
  Task_59010_Name = {
    Text = "Corpo de Aço"
  },
  Task_59011_Desc = {
    Text = "Jogue pelo menos 6 cartas em 1 rodada na batalha final"
  },
  Task_59011_Name = {Text = "Minha vez"},
  Task_59012_Desc = {
    Text = "Acumule pelo menos 65% da saúde máxima em escudo em 1 rodada na batalha final"
  },
  Task_59012_Name = {
    Text = "Corpo de Aço"
  },
  Task_59013_Desc = {
    Text = "Puxe pelo menos 5 cartas extras em 1 rodada na batalha final"
  },
  Task_59013_Name = {
    Text = "Comprar carta!"
  },
  Task_59014_Desc = {
    Text = "Cause pelo menos 20000 de dano em um turno na batalha final"
  },
  Task_59014_Name = {
    Text = "Ataque total"
  },
  Task_59015_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_59015_Name = {
    Text = "Elegante e preciso"
  },
  Task_59016_Desc = {
    Text = "Obtenha no mínimo 4 tipos diferentes de oração"
  },
  Task_59016_Name = {
    Text = "Marca Espiritual"
  },
  Task_59017_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_59017_Name = {
    Text = "Elegante e preciso"
  },
  Task_59018_Desc = {
    Text = "Levar pelo menos 1 relíquia amaldiçoada ao passar"
  },
  Task_59018_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_59019_Desc = {
    Text = "Despertar todos os Despertos ao concluir"
  },
  Task_59019_Name = {
    Text = "Abraço infinito"
  },
  Task_59020_Desc = {
    Text = "Concluir carregando pelo menos 2 criações"
  },
  Task_59020_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_59021_Desc = {
    Text = "Levar pelo menos 1 relíquia amaldiçoada ao passar"
  },
  Task_59021_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_59022_Desc = {
    Text = "No máximo 2 cartas de sintoma ao passar"
  },
  Task_59022_Name = {
    Text = "Economia de energia"
  },
  Task_59023_Desc = {
    Text = "Puxe pelo menos 4 cartas extras em 1 rodada na batalha final"
  },
  Task_59023_Name = {
    Text = "Comprar carta!"
  },
  Task_59024_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_59024_Name = {
    Text = "Aprovação perfeita"
  },
  Task_59025_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_59025_Name = {
    Text = "Aprovação perfeita"
  },
  Task_59026_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_59026_Name = {
    Text = "Aprovação perfeita"
  },
  Task_59027_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_59027_Name = {
    Text = "Aprovação perfeita"
  },
  Task_59028_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_59028_Name = {
    Text = "Aprovação perfeita"
  },
  Task_59029_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_59029_Name = {
    Text = "Aprovação perfeita"
  },
  Task_59030_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_59030_Name = {
    Text = "Aprovação perfeita"
  },
  Task_59031_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_59031_Name = {
    Text = "Aprovação perfeita"
  },
  Task_59032_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_59032_Name = {
    Text = "Aprovação perfeita"
  },
  Task_59033_Desc = {
    Text = "Despertar todos os Despertos ao concluir"
  },
  Task_59033_Name = {
    Text = "Abraço infinito"
  },
  Task_59034_Desc = {
    Text = "Concluir carregando pelo menos 2 criações"
  },
  Task_59034_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_59035_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_59035_Name = {
    Text = "Acabe rápido"
  },
  Task_59036_Desc = {
    Text = "Levar pelo menos 1 relíquia amaldiçoada ao passar"
  },
  Task_59036_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_59037_Desc = {
    Text = "Vença a batalha final em até 18 turnos"
  },
  Task_59037_Name = {
    Text = "Acabe rápido"
  },
  Task_59038_Desc = {
    Text = "Vença a batalha final em até 12 turnos"
  },
  Task_59038_Name = {
    Text = "Acabe rápido"
  },
  Task_59039_Desc = {
    Text = "Acumule pelo menos 60% da saúde máxima em escudo em 1 rodada na batalha final"
  },
  Task_59039_Name = {
    Text = "Corpo de Aço"
  },
  Task_59040_Desc = {
    Text = "Jogue pelo menos 5 cartas em 1 rodada na batalha final"
  },
  Task_59040_Name = {Text = "Minha vez"},
  Task_59041_Desc = {
    Text = "Acumule pelo menos 60% da saúde máxima em escudo em 1 rodada na batalha final"
  },
  Task_59041_Name = {
    Text = "Corpo de Aço"
  },
  Task_59042_Desc = {
    Text = "No máximo 3 cartas de sintoma ao passar"
  },
  Task_59042_Name = {
    Text = "Economia de energia"
  },
  Task_59043_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_59043_Name = {
    Text = "Elegante e preciso"
  },
  Task_59044_Desc = {
    Text = "Vença a batalha final em até 18 turnos"
  },
  Task_59044_Name = {
    Text = "Acabe rápido"
  },
  Task_59045_Desc = {
    Text = "Puxe pelo menos 4 cartas extras em 1 rodada na batalha final"
  },
  Task_59045_Name = {
    Text = "Comprar carta!"
  },
  Task_59046_Desc = {
    Text = "Concluir carregando pelo menos 8 criações"
  },
  Task_59046_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_59047_Desc = {
    Text = "Jogue pelo menos 5 cartas em 1 rodada na batalha final"
  },
  Task_59047_Name = {Text = "Minha vez"},
  Task_59048_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_59048_Name = {
    Text = "Elegante e preciso"
  },
  Task_59438_Desc = {
    Text = "Ryker reached affinity level 10"
  },
  Task_60163_Desc = {
    Text = "Concluir fase"
  },
  Task_60163_Name = {
    Text = "Concluir fase"
  },
  Task_60163_UnlockCondDesc = {
    Text = "Concluir fase 8-9 para desbloquear"
  },
  Task_60164_Desc = {
    Text = "Concluir fase"
  },
  Task_60164_Name = {
    Text = "Concluir fase"
  },
  Task_60164_UnlockCondDesc = {
    Text = "Concluir fase 8-11 para desbloquear"
  },
  Task_60165_Desc = {
    Text = "Concluir fase"
  },
  Task_60165_Name = {
    Text = "Concluir fase"
  },
  Task_60165_UnlockCondDesc = {
    Text = "Concluir fase 8-10 para desbloquear"
  },
  Task_60443_Desc = {
    Text = "Concluir Capítulo Esquecido, Capítulo 4 \"No Silêncio\""
  },
  Task_60444_Desc = {
    Text = "Valor de Treinamento Especial atinge 150 pela primeira vez"
  },
  Task_60445_Desc = {
    Text = "Valor de Treinamento Especial atinge 325 pela primeira vez"
  },
  Task_60446_Desc = {
    Text = "Valor de Treinamento Especial atinge 50 pela primeira vez"
  },
  Task_60447_Desc = {
    Text = "Valor de Treinamento Especial atinge 100 pela primeira vez"
  },
  Task_60448_Desc = {
    Text = "Concluir Capítulo Esquecido, Capítulo 4 \"No Silêncio\": Dificuldade"
  },
  Task_60449_Desc = {
    Text = "Valor de Treinamento Especial atinge 300 pela primeira vez"
  },
  Task_60450_Desc = {
    Text = "Concluir Capítulo Esquecido, Capítulo 2 \"Em nome das estátuas de cera\""
  },
  Task_60451_Desc = {
    Text = "Concluir Capítulo Esquecido, Capítulo 5 \"Olho da tempestade\": Dificuldade"
  },
  Task_60452_Desc = {
    Text = "Valor de Treinamento Especial atinge 225 pela primeira vez"
  },
  Task_60453_Desc = {
    Text = "Concluir Capítulo Esquecido, Capítulo 1 \"Segredos do Leste\""
  },
  Task_60454_Desc = {
    Text = "Concluir Capítulo Esquecido, Capítulo 6 \"Estrelas Distorcidas\": Dificuldade"
  },
  Task_60455_Desc = {
    Text = "Concluir Capítulo Esquecido, Capítulo 2 \"Em nome das estátuas de cera\": Dificuldade"
  },
  Task_60456_Desc = {
    Text = "Concluir Capítulo Esquecido, Capítulo 5 \"Olho da tempestade\""
  },
  Task_60457_Desc = {
    Text = "Concluir Capítulo Esquecido, Capítulo 3 \"Cuidado com cães agressivos\": Dificuldade"
  },
  Task_60458_Desc = {
    Text = "Concluir Capítulo Esquecido, Capítulo 1 \"Segredos do Leste\": Dificuldade"
  },
  Task_60459_Desc = {
    Text = "Concluir Capítulo Esquecido, Capítulo 3 \"Cuidado com cães agressivos\""
  },
  Task_60460_Desc = {
    Text = "Concluir Capítulo Esquecido, Capítulo 6 \"Estrelas Distorcidas\""
  },
  Task_60461_Desc = {
    Text = "Valor de Treinamento Especial atinge 350 pela primeira vez"
  },
  Task_60601_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60602_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60603_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60604_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60606_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60607_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60608_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60609_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60610_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60611_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60612_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60613_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60614_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60615_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60616_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60617_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60618_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60619_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60620_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60622_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60623_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60624_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60625_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60626_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60627_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60628_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60629_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60630_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60631_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60633_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60634_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60635_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60636_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60637_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60638_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60639_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60640_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60641_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60642_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60643_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60644_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60645_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60646_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60647_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60648_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60649_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60650_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60651_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60653_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60654_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60655_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60656_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60657_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60658_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60659_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60660_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60661_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60663_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60664_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60665_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60666_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60667_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60668_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60669_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60670_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60671_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60672_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60673_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60674_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60675_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60676_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60677_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60678_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60680_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60681_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60682_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60683_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60684_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60685_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60686_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60687_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60688_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60689_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60690_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60691_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60692_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60694_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60696_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60697_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60699_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60742_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60743_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60747_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60748_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60749_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60750_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60751_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60752_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60754_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60755_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60757_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60758_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60759_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60760_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60761_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60763_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60765_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60766_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60768_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60769_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60770_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60772_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60773_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60774_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60777_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60778_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60779_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60780_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60781_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60782_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60783_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60784_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60785_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60787_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60788_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60789_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60790_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60793_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60795_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60796_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60797_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60798_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60799_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60800_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60801_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60803_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60804_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60805_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_60829_Desc = {
    Text = "A afinidade de Hameln atinge o nível 10"
  },
  Task_61103_Desc = {
    Text = "Obtenha Doll"
  },
  Task_61103_Name = {
    Text = "Obtenha Doll"
  },
  Task_61104_Desc = {
    Text = "Obtenha hilota"
  },
  Task_61104_Name = {
    Text = "Obtenha hilota"
  },
  Task_61105_Desc = {
    Text = "Obtenha lily"
  },
  Task_61105_Name = {
    Text = "Obtenha lily"
  },
  Task_61106_Desc = {
    Text = "Obter Horla"
  },
  Task_61106_Name = {
    Text = "Obter Horla"
  },
  Task_61107_Desc = {
    Text = "Obter Miryam"
  },
  Task_61107_Name = {
    Text = "Obter Miryam"
  },
  Task_61108_Desc = {
    Text = "Obtenha ryker"
  },
  Task_61108_Name = {
    Text = "Obtenha ryker"
  },
  Task_61109_Desc = {
    Text = "Obtenha Sorel"
  },
  Task_61109_Name = {
    Text = "Obtenha Sorel"
  },
  Task_61110_Desc = {
    Text = "Obtenha Salvador"
  },
  Task_61110_Name = {
    Text = "Obtenha Salvador"
  },
  Task_61111_Desc = {
    Text = "Obter Wanda"
  },
  Task_61111_Name = {
    Text = "Obter Wanda"
  },
  Task_61112_Desc = {Text = "Obter Tulu"},
  Task_61112_Name = {Text = "Obter Tulu"},
  Task_61113_Desc = {
    Text = "Obtenha \"24\""
  },
  Task_61113_Name = {
    Text = "Obtenha \"24\""
  },
  Task_61114_Desc = {
    Text = "Obter Tawil"
  },
  Task_61114_Name = {
    Text = "Obter Tawil"
  },
  Task_61115_Desc = {
    Text = "Obtenha táias"
  },
  Task_61115_Name = {
    Text = "Obtenha táias"
  },
  Task_61116_Desc = {
    Text = "Obtém Hameln"
  },
  Task_61116_Name = {
    Text = "Obtém Hameln"
  },
  Task_61117_Desc = {
    Text = "Obtenha Daffodil"
  },
  Task_61117_Name = {
    Text = "Obtenha Daffodil"
  },
  Task_61118_Desc = {
    Text = "Obter Murphy"
  },
  Task_61118_Name = {
    Text = "Obter Murphy"
  },
  Task_61157_Desc = {
    Text = "Concluir Capítulo Esquecido 8 \"Sinfonia final\": Dificuldade"
  },
  Task_61158_Desc = {
    Text = "Concluir Capítulo Esquecido, Capítulo 7 \"Rio do Desejo\""
  },
  Task_61159_Desc = {
    Text = "Concluir Capítulo Esquecido, Capítulo 7 \"Rio do Desejo\": Dificuldade"
  },
  Task_61160_Desc = {
    Text = "Concluir Capítulo Esquecido 8 \"Sinfonia final\": Dificuldade"
  },
  Task_61161_Desc = {
    Text = "Concluir Capítulo Esquecido, Capítulo 8 \"Sinfonia final\""
  },
  Task_61162_Desc = {
    Text = "Concluir Capítulo Esquecido, Capítulo 7 \"Rio do Desejo\": Dificuldade"
  },
  Task_61163_Desc = {
    Text = "Concluir Capítulo Esquecido, Capítulo 7 \"Rio do Desejo\""
  },
  Task_61164_Desc = {
    Text = "Concluir Capítulo Esquecido, Capítulo 8 \"Sinfonia final\""
  },
  Task_61186_Desc = {
    Text = "Concluir qualquer dificuldade de \"Uma Memória\""
  },
  Task_61187_Desc = {
    Text = "Concluir \"Cidade Dourada\" em qualquer dificuldade"
  },
  Task_61188_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer 1 vez em \"Cidade do Lago\""
  },
  Task_61189_Desc = {
    Text = "Conclua todas as missões de \"Cidade no Lago·Concluir\""
  },
  Task_61190_Desc = {
    Text = "Concluir qualquer dificuldade de \"Apocalipse\""
  },
  Task_61191_Desc = {
    Text = "Completar o nível de loucura de\"realidade\""
  },
  Task_61192_Desc = {
    Text = "Concluir no nível de loucura \"Cidade Dourada\""
  },
  Task_61193_Desc = {
    Text = "Concluir qualquer dificuldade de \"Miragem\""
  },
  Task_61194_Desc = {
    Text = "Cidade no lago · Conclusão"
  },
  Task_61195_Desc = {
    Text = "Concluir qualquer dificuldade de \"Realidade\""
  },
  Task_61196_Desc = {
    Text = "Concluir qualquer dificuldade de \"Freesia\""
  },
  Task_61197_Desc = {
    Text = "Concluir qualquer dificuldade de \"Miragem\""
  },
  Task_61198_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer em \"Cidade do Lago\" uma vez"
  },
  Task_61199_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer em \"Cidade do Lago\" uma vez"
  },
  Task_61200_Desc = {
    Text = "Completar o nível de loucura de\"miragem\""
  },
  Task_61201_Desc = {
    Text = "Cidade no lago · Limite"
  },
  Task_61202_Desc = {
    Text = "Concluir \"Cidade Dourada\" em qualquer dificuldade"
  },
  Task_61203_Desc = {
    Text = "Concluir qualquer dificuldade de \"Apocalipse\""
  },
  Task_61204_Desc = {
    Text = "Concluir qualquer dificuldade de \"Poço\""
  },
  Task_61205_Desc = {
    Text = "Concluir qualquer dificuldade de \"Uma Memória\""
  },
  Task_61206_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer em \"Cidade do Lago\" uma vez"
  },
  Task_61207_Desc = {
    Text = "Completar o nível de loucura de\"pequena flor azul\""
  },
  Task_61208_Desc = {
    Text = "Completar o nível de loucura de\"apocalipse\""
  },
  Task_61209_Desc = {
    Text = "Concluir qualquer dificuldade de \"Poço\""
  },
  Task_61210_Desc = {
    Text = "Concluir qualquer dificuldade de \"Freesia\""
  },
  Task_61211_Desc = {
    Text = "Cidade no lago · Loucura"
  },
  Task_61212_Desc = {
    Text = "Concluir qualquer dificuldade de \"Realidade\""
  },
  Task_61213_Desc = {
    Text = "Vença a \"Uma Memória\" na dificuldade de loucura"
  },
  Task_61214_Desc = {
    Text = "Vença o \"Poço\" na dificuldade de loucura"
  },
  Task_61215_Desc = {
    Text = "Concluir o errante \"Banquete em Chamas\""
  },
  Task_61375_Desc = {
    Text = "Login acumulado 12 dias"
  },
  Task_61376_Desc = {
    Text = "Login acumulado 3 dias"
  },
  Task_61377_Desc = {
    Text = "Login acumulado 9 dias"
  },
  Task_61378_Desc = {
    Text = "Login acumulado 11 dias"
  },
  Task_61379_Desc = {
    Text = "Login acumulado 10 dias"
  },
  Task_61380_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_61381_Desc = {
    Text = "Login acumulado 4 dias"
  },
  Task_61382_Desc = {
    Text = "Login acumulado 15 dias"
  },
  Task_61383_Desc = {
    Text = "Login acumulado 14 dias"
  },
  Task_61384_Desc = {
    Text = "Login acumulado 5 dias"
  },
  Task_61385_Desc = {
    Text = "Login acumulado 8 dias"
  },
  Task_61386_Desc = {
    Text = "Login acumulado 2 dias"
  },
  Task_61387_Desc = {
    Text = "Login acumulado 13 dias"
  },
  Task_61388_Desc = {
    Text = "Login acumulado 6 dias"
  },
  Task_61389_Desc = {
    Text = "Login acumulado 16 dias"
  },
  Task_61390_Desc = {
    Text = "Login acumulado 7 dias"
  },
  Task_61394_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61395_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61396_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61397_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61398_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61399_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61400_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61401_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61402_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61403_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61404_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61405_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61407_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61408_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61409_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61410_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61411_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61412_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61413_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61414_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61415_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61416_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61417_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61418_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61419_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61420_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61421_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61422_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61425_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61426_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61427_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61428_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61430_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61431_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61432_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61433_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61434_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61435_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61436_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61438_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61439_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61440_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61441_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61442_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61443_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61444_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61445_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61446_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61447_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61448_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61449_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61450_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61451_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61452_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61453_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61455_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61456_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61457_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61458_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61459_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61460_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61461_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61462_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61463_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61464_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61465_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61466_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61468_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61469_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61470_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61471_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61472_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61473_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61474_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61475_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61476_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61477_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61478_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61479_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61481_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61519_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61520_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61521_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61522_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61523_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61524_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61525_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61526_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61527_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61528_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61616_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61617_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61620_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61621_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61622_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61623_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61626_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61627_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61628_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61629_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61631_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61633_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61634_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61636_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61637_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61639_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61640_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61642_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61643_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61644_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61645_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61648_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61649_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61650_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61652_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61653_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61654_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61655_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61657_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61659_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61660_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61661_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61662_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61665_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61666_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61668_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61669_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61671_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61672_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61673_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61675_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61676_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61678_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61679_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61681_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61682_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61684_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61685_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61687_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61688_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61690_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61691_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61693_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61694_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61696_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61697_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61699_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61700_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61701_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61702_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61704_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61705_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61706_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61707_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61709_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61710_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61712_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61713_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61716_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61717_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61719_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61720_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61722_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61723_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61725_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61726_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61727_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61729_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61731_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61733_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61734_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61735_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61736_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61739_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61740_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61743_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61744_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61748_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61749_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61750_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61751_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61753_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61754_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61756_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61757_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61758_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61759_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61762_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61763_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61765_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61766_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61767_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61769_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61770_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61771_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61772_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61774_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61777_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61778_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61781_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61782_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61783_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61784_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61785_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61788_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61789_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61791_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61792_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61794_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61795_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61796_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61797_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61798_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61801_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61802_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61804_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61805_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61807_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61808_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61810_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61811_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61814_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61815_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61816_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61817_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61819_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61820_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61821_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61824_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_61825_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_62002_Desc = {
    Text = "Completar o nível de loucura de\"ver montanha\""
  },
  Task_62003_Desc = {
    Text = "Concluir qualquer dificuldade de \"Brotação\""
  },
  Task_62004_Desc = {
    Text = "Ambição da Besta·Domínio"
  },
  Task_62005_Desc = {
    Text = "Concluir qualquer dificuldade de \"Noite Fria\""
  },
  Task_62006_Desc = {
    Text = "No evento \"Ambição Devastadora\", trocando brotos, obtenha 200 retribuições"
  },
  Task_62007_Desc = {
    Text = "No evento \"Ambição Devastadora\", trocando brotos, obtenha 100 retribuições"
  },
  Task_62008_Desc = {
    Text = "Completar o nível de loucura de\"noite fria\""
  },
  Task_62009_Desc = {
    Text = "Concluir qualquer dificuldade de \"Noite Fria\""
  },
  Task_62010_Desc = {
    Text = "Concluir \"Montanha\" em qualquer dificuldade"
  },
  Task_62011_Desc = {
    Text = "Concluir qualquer dificuldade de \"Batalha de Feras\""
  },
  Task_62012_Desc = {
    Text = "Concluir \"Montanha\" em qualquer dificuldade"
  },
  Task_62013_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer em \"Coragem da Fera\" uma vez"
  },
  Task_62014_Desc = {
    Text = "Boca Gigante da Montanha"
  },
  Task_62015_Desc = {
    Text = "Completar o nível de loucura de\"rompimento de solo\""
  },
  Task_62016_Desc = {
    Text = "Ambição da Besta·Loucura"
  },
  Task_62017_Desc = {
    Text = "Completar o nível de loucura de\"retorno\""
  },
  Task_62018_Desc = {
    Text = "Ambição da Besta·Conquista"
  },
  Task_62019_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer em \"Coragem da Fera\" uma vez"
  },
  Task_62020_Desc = {
    Text = "Troca de brotos em \"Esperança de Ressurreição\", obtendo 100 vezes de retorno"
  },
  Task_62021_Desc = {
    Text = "No evento \"Vontade de Vingança\", trocando brotos, obtenha 200 retribuições"
  },
  Task_62022_Desc = {
    Text = "No evento \"Vontade de Vingança\", trocando brotos, obtenha 100 retribuições"
  },
  Task_62023_Desc = {
    Text = "Conclua todas as missões de \"Coragem da Fera · Final\""
  },
  Task_62024_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer uma vez em \"Coragem da Fera\""
  },
  Task_62025_Desc = {
    Text = "Troca de brotos em \"Esperança de Ressurreição\", obtendo 200 vezes de retorno"
  },
  Task_62026_Desc = {
    Text = "Concluir qualquer dificuldade de \"Retorno\""
  },
  Task_62027_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer em \"Coragem da Fera\" uma vez"
  },
  Task_62028_Desc = {
    Text = "Concluir qualquer dificuldade de \"Batalha de Feras\""
  },
  Task_62029_Desc = {
    Text = "Completar o nível de loucura de\"batalha de feras\""
  },
  Task_62030_Desc = {
    Text = "Concluir qualquer dificuldade de \"Retorno\""
  },
  Task_62031_Desc = {
    Text = "Concluir qualquer dificuldade de \"Brotação\""
  },
  Task_62092_Desc = {
    Text = "Passar pelo documento especial \"O Regresso de Elworth\""
  },
  Task_62207_Desc = {
    Text = "Hilota do Catena de Sangue alcançou o nível 10 de afinidade"
  },
  Task_62209_Desc = {
    Text = "Fugir da montanha nevada"
  },
  Task_62209_Name = {Text = "Alvo"},
  Task_62231_Desc = {
    Text = "Obtenha ryker ao ativar 6"
  },
  Task_62231_Name = {
    Text = "Obtenha ryker ao ativar 6"
  },
  Task_62231_UnlockCondDesc = {
    Text = "Atividade @despertador ryker pacote de iluminação 2 Atividade"
  },
  Task_62232_Desc = {
    Text = "Obter Jenkin ativa a iluminação 2"
  },
  Task_62232_Name = {
    Text = "Obter Jenkin ativa a iluminação 2"
  },
  Task_62232_UnlockCondDesc = {
    Text = "Evento @Despertador de Jenkin, Pacote de Iluminação 1"
  },
  Task_62233_Desc = {
    Text = "Obter Jenkin ativa a iluminação 6"
  },
  Task_62233_Name = {
    Text = "Obter Jenkin ativa a iluminação 6"
  },
  Task_62233_UnlockCondDesc = {
    Text = "Evento @Despertador de Jenkin, Pacote de Iluminação 2"
  },
  Task_62234_Desc = {
    Text = "Obtém 2 níveis de iluminação ao obter Hameln"
  },
  Task_62234_Name = {
    Text = "Obtém 2 níveis de iluminação ao obter Hameln"
  },
  Task_62234_UnlockCondDesc = {
    Text = "Atividade @despertador hameln pacote de iluminação 1 Atividade"
  },
  Task_62235_Desc = {
    Text = "Obtenha wanda ao ativar 2"
  },
  Task_62235_Name = {
    Text = "Obtenha wanda ao ativar 2"
  },
  Task_62235_UnlockCondDesc = {
    Text = "Atividade @despertador wanda pacote de iluminação 1 Atividade"
  },
  Task_62236_Desc = {
    Text = "Ao obter Nínfea, iluminar 6"
  },
  Task_62236_Name = {
    Text = "Ao obter Nínfea, iluminar 6"
  },
  Task_62236_UnlockCondDesc = {
    Text = "Atividade @despertador nínfea pacote de iluminação 2 Atividade"
  },
  Task_62237_Desc = {
    Text = "Ao obter Horla, iluminar 2"
  },
  Task_62237_Name = {
    Text = "Ao obter Horla, iluminar 2"
  },
  Task_62237_UnlockCondDesc = {
    Text = "Atividade @despertador horla pacote de iluminação 1 Atividade"
  },
  Task_62238_Desc = {
    Text = "Obtenha wanda ao ativar 6"
  },
  Task_62238_Name = {
    Text = "Obtenha wanda ao ativar 6"
  },
  Task_62238_UnlockCondDesc = {
    Text = "Atividade @despertador wanda pacote de iluminação 2 Atividade"
  },
  Task_62239_Desc = {
    Text = "Obtém 2 níveis de iluminação ao obter Casiah"
  },
  Task_62239_Name = {
    Text = "Obtém 2 níveis de iluminação ao obter Casiah"
  },
  Task_62239_UnlockCondDesc = {
    Text = "Evento @ pacote de despertar Casiah 1"
  },
  Task_62240_Desc = {
    Text = "Obtenha faróis ao ativar 2"
  },
  Task_62240_Name = {
    Text = "Obtenha faróis ao ativar 2"
  },
  Task_62240_UnlockCondDesc = {
    Text = "Atividade @despertador faróis pacote de iluminação 1 Atividade"
  },
  Task_62241_Desc = {
    Text = "Obtém 6 níveis de iluminação ao obter Hameln"
  },
  Task_62241_Name = {
    Text = "Obtém 6 níveis de iluminação ao obter Hameln"
  },
  Task_62241_UnlockCondDesc = {
    Text = "Atividade @despertador hameln pacote de iluminação 2 Atividade"
  },
  Task_62242_Desc = {
    Text = "Obtenha tinta ao ativar 6"
  },
  Task_62242_Name = {
    Text = "Obtenha tinta ao ativar 6"
  },
  Task_62242_UnlockCondDesc = {
    Text = "Atividade @despertador tinta pacote de iluminação 2 Atividade"
  },
  Task_62243_Desc = {
    Text = "Obtenha golias ao ativar 6"
  },
  Task_62243_Name = {
    Text = "Obtenha golias ao ativar 6"
  },
  Task_62243_UnlockCondDesc = {
    Text = "Atividade @despertador golias pacote de iluminação 2 Atividade"
  },
  Task_62244_Desc = {
    Text = "Obtenha tinta ao ativar 2"
  },
  Task_62244_Name = {
    Text = "Obtenha tinta ao ativar 2"
  },
  Task_62244_UnlockCondDesc = {
    Text = "Atividade @despertador tinta pacote de iluminação 1 Atividade"
  },
  Task_62245_Desc = {
    Text = "Obter Leigh ativa a iluminação 6"
  },
  Task_62245_Name = {
    Text = "Obter Leigh ativa a iluminação 6"
  },
  Task_62245_UnlockCondDesc = {
    Text = "Evento @despertador leigh pacote de iluminação 2"
  },
  Task_62246_Desc = {
    Text = "Ao obter Tulu, iluminar 6"
  },
  Task_62246_Name = {
    Text = "Ao obter Tulu, iluminar 6"
  },
  Task_62246_UnlockCondDesc = {
    Text = "Atividade @despertador tulu pacote de iluminação 2 Atividade"
  },
  Task_62247_Desc = {
    Text = "Ao obter Uvhash, iluminar 2"
  },
  Task_62247_Name = {
    Text = "Ao obter Uvhash, iluminar 2"
  },
  Task_62247_UnlockCondDesc = {
    Text = "Atividade @despertador uvhash pacote de iluminação 1 Atividade"
  },
  Task_62248_Desc = {
    Text = "Ao obter Tulu, iluminar 2"
  },
  Task_62248_Name = {
    Text = "Ao obter Tulu, iluminar 2"
  },
  Task_62248_UnlockCondDesc = {
    Text = "Atividade @despertador tulu pacote de iluminação 1 Atividade"
  },
  Task_62249_Desc = {
    Text = "Obtenha lily ao ativar 6"
  },
  Task_62249_Name = {
    Text = "Obtenha lily ao ativar 6"
  },
  Task_62249_UnlockCondDesc = {
    Text = "Atividade @despertador lily pacote de iluminação 2 Atividade"
  },
  Task_62250_Desc = {
    Text = "Obtenha desmaio ao ativar 2"
  },
  Task_62250_Name = {
    Text = "Obtenha desmaio ao ativar 2"
  },
  Task_62250_UnlockCondDesc = {
    Text = "Evento @Despertador de Feynt, Pacote de Iluminação 1"
  },
  Task_62251_Desc = {
    Text = "Obter Narciso ativa a iluminação 6"
  },
  Task_62251_Name = {
    Text = "Obter Narciso ativa a iluminação 6"
  },
  Task_62251_UnlockCondDesc = {
    Text = "Evento @despertador narciso pacote de iluminação 2"
  },
  Task_62252_Desc = {
    Text = "Obter Agrippa ativa a iluminação 6"
  },
  Task_62252_Name = {
    Text = "Obter Agrippa ativa a iluminação 6"
  },
  Task_62252_UnlockCondDesc = {
    Text = "Evento @despertador agrippa pacote de iluminação 2"
  },
  Task_62253_Desc = {
    Text = "Obtenha pandia ao ativar 2"
  },
  Task_62253_Name = {
    Text = "Obtenha pandia ao ativar 2"
  },
  Task_62253_UnlockCondDesc = {
    Text = "Atividade @despertador pandia pacote de iluminação 1 Atividade"
  },
  Task_62254_Desc = {
    Text = "Obter Narciso ativa a iluminação 2"
  },
  Task_62254_Name = {
    Text = "Obter Narciso ativa a iluminação 2"
  },
  Task_62254_UnlockCondDesc = {
    Text = "Atividade@despertador narciso pacote de iluminação 1"
  },
  Task_62255_Desc = {
    Text = "Obtenha sorel ao ativar 2"
  },
  Task_62255_Name = {
    Text = "Obtenha sorel ao ativar 2"
  },
  Task_62255_UnlockCondDesc = {
    Text = "Atividade @despertador sorel pacote de iluminação 1 Atividade"
  },
  Task_62256_Desc = {
    Text = "Obtenha pandia ao ativar 6"
  },
  Task_62256_Name = {
    Text = "Obtenha pandia ao ativar 6"
  },
  Task_62256_UnlockCondDesc = {
    Text = "Atividade @despertador pandia pacote de iluminação 2 Atividade"
  },
  Task_62257_Desc = {
    Text = "Obtém 6 níveis de iluminação quando atinge \"24\""
  },
  Task_62257_Name = {
    Text = "Obtém 6 níveis de iluminação quando atinge \"24\""
  },
  Task_62257_UnlockCondDesc = {
    Text = "Evento @ pacote de despertar \"24\" de habilidade lâmpada 2"
  },
  Task_62258_Desc = {
    Text = "Obtenha liz ao ativar 2"
  },
  Task_62258_Name = {
    Text = "Obtenha liz ao ativar 2"
  },
  Task_62258_UnlockCondDesc = {
    Text = "Atividade @despertador liz pacote de iluminação 1 Atividade"
  },
  Task_62259_Desc = {
    Text = "Obtém 2 níveis de iluminação quando atinge \"24\""
  },
  Task_62259_Name = {
    Text = "Obtém 2 níveis de iluminação quando atinge \"24\""
  },
  Task_62259_UnlockCondDesc = {
    Text = "Evento @ pacote de despertar \"24\" de habilidade lâmpada 1"
  },
  Task_62260_Desc = {
    Text = "Obtenha liz ao ativar 6"
  },
  Task_62260_Name = {
    Text = "Obtenha liz ao ativar 6"
  },
  Task_62260_UnlockCondDesc = {
    Text = "Atividade @despertador liz pacote de iluminação 2 Atividade"
  },
  Task_62261_Desc = {
    Text = "Ao obter Hilota, iluminar 2"
  },
  Task_62261_Name = {
    Text = "Ao obter Hilota, iluminar 2"
  },
  Task_62261_UnlockCondDesc = {
    Text = "Atividade @despertador hilota pacote de iluminação 1 Atividade"
  },
  Task_62262_Desc = {
    Text = "Obtenha salvador ao ativar 2"
  },
  Task_62262_Name = {
    Text = "Obtenha salvador ao ativar 2"
  },
  Task_62262_UnlockCondDesc = {
    Text = "Evento @Despertador de Salvador, Pacote de Iluminação 1"
  },
  Task_62263_Desc = {
    Text = "Ao obter Hilota, iluminar 6"
  },
  Task_62263_Name = {
    Text = "Ao obter Hilota, iluminar 6"
  },
  Task_62263_UnlockCondDesc = {
    Text = "Atividade @despertador hilota pacote de iluminação 2 Atividade"
  },
  Task_62264_Desc = {
    Text = "Obter Salvador ativa a iluminação 6"
  },
  Task_62264_Name = {
    Text = "Obter Salvador ativa a iluminação 6"
  },
  Task_62264_UnlockCondDesc = {
    Text = "Evento @Despertador de Salvador, Pacote de Iluminação 2"
  },
  Task_62265_Desc = {
    Text = "Ao obter Nínfea, iluminar 2"
  },
  Task_62265_Name = {
    Text = "Ao obter Nínfea, iluminar 2"
  },
  Task_62265_UnlockCondDesc = {
    Text = "Atividade @despertador nínfea pacote de iluminação 1 Atividade"
  },
  Task_62266_Desc = {
    Text = "Ao obter Murphy, iluminar 2"
  },
  Task_62266_Name = {
    Text = "Ao obter Murphy, iluminar 2"
  },
  Task_62266_UnlockCondDesc = {
    Text = "Atividade @despertador murphy pacote de iluminação 1 Atividade"
  },
  Task_62267_Desc = {
    Text = "Obtenha ryker ao ativar 2"
  },
  Task_62267_Name = {
    Text = "Obtenha ryker ao ativar 2"
  },
  Task_62267_UnlockCondDesc = {
    Text = "Atividade @despertador ryker pacote de iluminação 1 Atividade"
  },
  Task_62268_Desc = {
    Text = "Ao obter Tawil, iluminar 6"
  },
  Task_62268_Name = {
    Text = "Ao obter Tawil, iluminar 6"
  },
  Task_62268_UnlockCondDesc = {
    Text = "Atividade @despertador tawil pacote de iluminação 2 Atividade"
  },
  Task_62269_Desc = {
    Text = "Obtenha faróis ao ativar 6"
  },
  Task_62269_Name = {
    Text = "Obtenha faróis ao ativar 6"
  },
  Task_62269_UnlockCondDesc = {
    Text = "Atividade @despertador faróis pacote de iluminação 2 Atividade"
  },
  Task_62270_Desc = {
    Text = "Ao obter Tawil, iluminar 2"
  },
  Task_62270_Name = {
    Text = "Ao obter Tawil, iluminar 2"
  },
  Task_62270_UnlockCondDesc = {
    Text = "Atividade @despertador tawil pacote de iluminação 1 Atividade"
  },
  Task_62271_Desc = {
    Text = "Obtenha desmaio ao ativar 6"
  },
  Task_62271_Name = {
    Text = "Obtenha desmaio ao ativar 6"
  },
  Task_62271_UnlockCondDesc = {
    Text = "Evento @Despertador de Feynt, Pacote de Iluminação 2"
  },
  Task_62272_Desc = {
    Text = "Obtenha sorel ao ativar 6"
  },
  Task_62272_Name = {
    Text = "Obtenha sorel ao ativar 6"
  },
  Task_62272_UnlockCondDesc = {
    Text = "Atividade @despertador sorel pacote de iluminação 2 Atividade"
  },
  Task_62273_Desc = {
    Text = "Obtenha sanga ao ativar 2"
  },
  Task_62273_Name = {
    Text = "Obtenha sanga ao ativar 2"
  },
  Task_62273_UnlockCondDesc = {
    Text = "Atividade @despertador sanga pacote de iluminação 1 Atividade"
  },
  Task_62274_Desc = {
    Text = "Obtenha golias ao ativar 2"
  },
  Task_62274_Name = {
    Text = "Obtenha golias ao ativar 2"
  },
  Task_62274_UnlockCondDesc = {
    Text = "Atividade @despertador golias pacote de iluminação 1 Atividade"
  },
  Task_62275_Desc = {
    Text = "Ao obter Miryam, iluminar 2"
  },
  Task_62275_Name = {
    Text = "Ao obter Miryam, iluminar 2"
  },
  Task_62275_UnlockCondDesc = {
    Text = "Atividade @despertador miryam pacote de iluminação 1 Atividade"
  },
  Task_62276_Desc = {
    Text = "Obtenha búzio ao ativar 6"
  },
  Task_62276_Name = {
    Text = "Obtenha búzio ao ativar 6"
  },
  Task_62276_UnlockCondDesc = {
    Text = "Atividade @despertador búzio pacote de iluminação 2 Atividade"
  },
  Task_62277_Desc = {
    Text = "Obtém 2 níveis de iluminação ao obter Caecus"
  },
  Task_62277_Name = {
    Text = "Obtém 2 níveis de iluminação ao obter Caecus"
  },
  Task_62277_UnlockCondDesc = {
    Text = "Evento @ pacote de despertar Caecus 1"
  },
  Task_62278_Desc = {
    Text = "Obtenha miryam ao ativar 6"
  },
  Task_62278_Name = {
    Text = "Obtenha miryam ao ativar 6"
  },
  Task_62278_UnlockCondDesc = {
    Text = "Atividade @despertador miryam pacote de iluminação 2 Atividade"
  },
  Task_62279_Desc = {
    Text = "Obtenha búzio ao ativar 2"
  },
  Task_62279_Name = {
    Text = "Obtenha búzio ao ativar 2"
  },
  Task_62279_UnlockCondDesc = {
    Text = "Atividade @despertador búzio pacote de iluminação 1 Atividade"
  },
  Task_62280_Desc = {
    Text = "Obtém 6 níveis de iluminação ao obter Caecus"
  },
  Task_62280_Name = {
    Text = "Obtém 6 níveis de iluminação ao obter Caecus"
  },
  Task_62280_UnlockCondDesc = {
    Text = "Evento @ pacote de despertar Caecus 2"
  },
  Task_62281_Desc = {
    Text = "Obter Náutilo ativa a iluminação 2"
  },
  Task_62281_Name = {
    Text = "Obter Náutilo ativa a iluminação 2"
  },
  Task_62281_UnlockCondDesc = {
    Text = "Atividade@despertador náutilo pacote de iluminação 1"
  },
  Task_62282_Desc = {
    Text = "Obter Leigh ativa a iluminação 2"
  },
  Task_62282_Name = {
    Text = "Obter Leigh ativa a iluminação 2"
  },
  Task_62282_UnlockCondDesc = {
    Text = "Evento @despertador leigh pacote de iluminação 1"
  },
  Task_62283_Desc = {
    Text = "Ao obter Celeste, iluminar 2"
  },
  Task_62283_Name = {
    Text = "Ao obter Celeste, iluminar 2"
  },
  Task_62283_UnlockCondDesc = {
    Text = "Atividade @despertador celeste pacote de iluminação 1 Atividade"
  },
  Task_62284_Desc = {
    Text = "Obtenha karen ao ativar 2"
  },
  Task_62284_Name = {
    Text = "Obtenha karen ao ativar 2"
  },
  Task_62284_UnlockCondDesc = {
    Text = "Atividade @despertador karen pacote de iluminação 1 Atividade"
  },
  Task_62285_Desc = {
    Text = "Obtenha sanga ao ativar 6"
  },
  Task_62285_Name = {
    Text = "Obtenha sanga ao ativar 6"
  },
  Task_62285_UnlockCondDesc = {
    Text = "Atividade @despertador sanga pacote de iluminação 2 Atividade"
  },
  Task_62286_Desc = {
    Text = "Ao obter Celeste, iluminar 6"
  },
  Task_62286_Name = {
    Text = "Ao obter Celeste, iluminar 6"
  },
  Task_62286_UnlockCondDesc = {
    Text = "Atividade @despertador celeste pacote de iluminação 2 Atividade"
  },
  Task_62287_Desc = {
    Text = "Obtenha karen ao ativar 6"
  },
  Task_62287_Name = {
    Text = "Obtenha karen ao ativar 6"
  },
  Task_62287_UnlockCondDesc = {
    Text = "Atividade @despertador karen pacote de iluminação 2 Atividade"
  },
  Task_62288_Desc = {
    Text = "Obter Náutilo ativa a iluminação 6"
  },
  Task_62288_Name = {
    Text = "Obter Náutilo ativa a iluminação 6"
  },
  Task_62288_UnlockCondDesc = {
    Text = "Atividade@despertador náutilo pacote de iluminação 2"
  },
  Task_62289_Desc = {
    Text = "Ao obter Murphy, iluminar 6"
  },
  Task_62289_Name = {
    Text = "Ao obter Murphy, iluminar 6"
  },
  Task_62289_UnlockCondDesc = {
    Text = "Atividade @despertador murphy pacote de iluminação 2 Atividade"
  },
  Task_62290_Desc = {
    Text = "Ao obter Horla, iluminar 6"
  },
  Task_62290_Name = {
    Text = "Ao obter Horla, iluminar 6"
  },
  Task_62290_UnlockCondDesc = {
    Text = "Atividade @despertador horla pacote de iluminação 2 Atividade"
  },
  Task_62291_Desc = {
    Text = "Obtenha táias ao ativar 2"
  },
  Task_62291_Name = {
    Text = "Obtenha táias ao ativar 2"
  },
  Task_62291_UnlockCondDesc = {
    Text = "Atividade @despertador táias pacote de iluminação 1 Atividade"
  },
  Task_62292_Desc = {
    Text = "Obtenha alva ao ativar 6"
  },
  Task_62292_Name = {
    Text = "Obtenha alva ao ativar 6"
  },
  Task_62292_UnlockCondDesc = {
    Text = "Atividade @despertador alva pacote de iluminação 2 Atividade"
  },
  Task_62293_Desc = {
    Text = "Obter Agrippa ativa a iluminação 2"
  },
  Task_62293_Name = {
    Text = "Obter Agrippa ativa a iluminação 2"
  },
  Task_62293_UnlockCondDesc = {
    Text = "Evento @despertador agrippa pacote de iluminação 1"
  },
  Task_62294_Desc = {
    Text = "Obtenha lily ao ativar 2"
  },
  Task_62294_Name = {
    Text = "Obtenha lily ao ativar 2"
  },
  Task_62294_UnlockCondDesc = {
    Text = "Atividade @despertador lily pacote de iluminação 1 Atividade"
  },
  Task_62295_Desc = {
    Text = "Obtenha táias ao ativar 6"
  },
  Task_62295_Name = {
    Text = "Obtenha táias ao ativar 6"
  },
  Task_62295_UnlockCondDesc = {
    Text = "Atividade @despertador táias pacote de iluminação 2 Atividade"
  },
  Task_62296_Desc = {
    Text = "Obtenha alva ao ativar 2"
  },
  Task_62296_Name = {
    Text = "Obtenha alva ao ativar 2"
  },
  Task_62296_UnlockCondDesc = {
    Text = "Atividade @despertador alva pacote de iluminação 1 Atividade"
  },
  Task_62297_Desc = {
    Text = "Ao obter Uvhash, iluminar 6"
  },
  Task_62297_Name = {
    Text = "Ao obter Uvhash, iluminar 6"
  },
  Task_62297_UnlockCondDesc = {
    Text = "Atividade @despertador uvhash pacote de iluminação 2 Atividade"
  },
  Task_62298_Desc = {
    Text = "Obtenha hilota ao ativar 2"
  },
  Task_62298_Name = {
    Text = "Obtenha hilota ao ativar 2"
  },
  Task_62298_UnlockCondDesc = {
    Text = "Atividade @despertador gênesis hilota pacote de iluminação 1 Atividade"
  },
  Task_62299_Desc = {
    Text = "Obtenha hilota ao ativar 6"
  },
  Task_62299_Name = {
    Text = "Obtenha hilota ao ativar 6"
  },
  Task_62299_UnlockCondDesc = {
    Text = "Atividade @despertador gênesis hilota pacote de iluminação 2 Atividade"
  },
  Task_62300_Desc = {
    Text = "Obtém 6 níveis de iluminação ao obter Casiah"
  },
  Task_62300_Name = {
    Text = "Obtém 6 níveis de iluminação ao obter Casiah"
  },
  Task_62300_UnlockCondDesc = {
    Text = "Evento @ pacote de despertar Casiah 2"
  },
  Task_62320_Desc = {
    Text = "Complete a dificuldade difícil do registro da tarefa \"O retornado de Elworth\""
  },
  Task_62320_Name = {
    Text = "Vida, rompendo a montanha · Difícil"
  },
  Task_62321_Desc = {
    Text = "Complete a dificuldade difícil do evento de investigação \"Sinfonia final\""
  },
  Task_62321_Name = {
    Text = "Batalha, em nome da Memória · Difícil"
  },
  Task_62322_Desc = {
    Text = "Concluir o evento de investigação\"@1@2\""
  },
  Task_62322_Desc2 = {
    Text = "Complete o evento de investigação \"Sinfonia final\""
  },
  Task_62322_Name2 = {
    Text = "Batalha, em nome da Memória"
  },
  Task_62323_Desc = {
    Text = "Ressoe 3 vezes no evento de investigação \"@1@2\""
  },
  Task_62323_Desc2 = {
    Text = "Ressoe 3 vezes no evento de investigação \"Sinfonia Final\""
  },
  Task_62323_Name2 = {
    Text = "Eco resiliente"
  },
  Task_62324_Desc = {
    Text = "Conclua o Registro de Tarefa \"Boa Caça!\""
  },
  Task_62324_Name = {
    Text = "Ironia do destino"
  },
  Task_62325_Desc = {
    Text = "Ressoe 9 vezes no evento de investigação \"@1@2\""
  },
  Task_62325_Desc2 = {
    Text = "Ressoe 9 vezes no evento de investigação \"Sinfonia Final\""
  },
  Task_62325_Name2 = {
    Text = "Eco resiliente III"
  },
  Task_62326_Desc = {
    Text = "Encontre 10 pontos de precipitação no Capítulo 8 da história principal \"@1@2\""
  },
  Task_62326_Desc2 = {
    Text = "Encontre 10 pontos de análise do Capítulo 8 da linha principal \"Sinfonia Final\""
  },
  Task_62326_Name2 = {
    Text = "Sussurros ocultos VIII"
  },
  Task_62327_Desc = {
    Text = "Complete o registro da tarefa \"O retornado de Elworth\""
  },
  Task_62327_Name = {
    Text = "Vida, rompendo a montanha"
  },
  Task_62328_Desc = {
    Text = "Conclua o Registro de Tarefa \"Boa Caça!\" em dificuldade difícil"
  },
  Task_62328_Name = {
    Text = "Ironia do destino: Difícil"
  },
  Task_62329_Desc = {
    Text = "Conclua o Registro de Tarefa \"Morada da Rosa\""
  },
  Task_62329_Name = {
    Text = "Perfume da flor e poesia"
  },
  Task_62330_Desc = {
    Text = "Ressoe 6 vezes no evento de investigação \"@1@2\""
  },
  Task_62330_Desc2 = {
    Text = "Ressoe 6 vezes no evento de investigação \"Sinfonia Final\""
  },
  Task_62330_Name2 = {
    Text = "Eco resiliente II"
  },
  Task_62331_Desc = {
    Text = "Ressoe 13 vezes no evento de investigação \"@1@2\""
  },
  Task_62331_Desc2 = {
    Text = "Ressoe 13 vezes no evento de investigação \"Sinfonia Final\""
  },
  Task_62331_Name2 = {
    Text = "Eco resiliente IV"
  },
  Task_62332_Desc = {
    Text = "Conclua o Registro de Tarefa \"Morada da Rosa\" em dificuldade difícil"
  },
  Task_62332_Name = {
    Text = "Perfume da flor e poesia · Difícil"
  },
  Task_62346_Desc = {
    Text = "Derrote \"A Lei do Esquecimento Completo\" sem a ajuda de Ramona"
  },
  Task_62346_Name = {
    Text = "Majestade Solitária"
  },
  Task_62371_Desc = {
    Text = "Com a assistência de Ramona, derrote \"O Início Esquecido\""
  },
  Task_62371_Name = {
    Text = "Segure minha mão, Guardião do Segredo"
  },
  Task_65510_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_65511_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_65512_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_65513_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_65514_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_65515_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_65516_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_65517_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_65518_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_65519_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_65722_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer em \"Codificação de Memória\" uma vez"
  },
  Task_65723_Desc = {
    Text = "Concluir \"Espelho\" em qualquer dificuldade"
  },
  Task_65724_Desc = {
    Text = "Use um despertador do Ultra Domínio em \"Codificação de Memória\" uma vez"
  },
  Task_65725_Desc = {
    Text = "Codificação de Memória·Conclusão"
  },
  Task_65726_Desc = {
    Text = "Codificação de Memória·Domínio"
  },
  Task_65727_Desc = {
    Text = "Completar o nível de loucura de\"amígdala\""
  },
  Task_65728_Desc = {
    Text = "Concluir no nível de loucura \"Curva do Esquecimento\""
  },
  Task_65729_Desc = {
    Text = "Use um despertador do Domínio do Caos em \"Codificação de Memória\" uma vez"
  },
  Task_65730_Desc = {
    Text = "Concluir qualquer dificuldade de \"Amígdala\""
  },
  Task_65731_Desc = {
    Text = "Concluir qualquer dificuldade de \"Amígdala\""
  },
  Task_65732_Desc = {
    Text = "Concluir \"Espelho\" em qualquer dificuldade"
  },
  Task_65733_Desc = {
    Text = "Concluir \"Curva do Esquecimento\" em qualquer dificuldade"
  },
  Task_65734_Desc = {
    Text = "Concluir qualquer dificuldade de \"Cérebro de Réptil\""
  },
  Task_65735_Desc = {
    Text = "Conclua todas as missões de \"Codificação de Memória·Concluído\""
  },
  Task_65736_Desc = {
    Text = "Concluir \"Curva do Esquecimento\" em qualquer dificuldade"
  },
  Task_65737_Desc = {
    Text = "Concluir qualquer dificuldade de \"Memória Inconsciente\""
  },
  Task_65738_Desc = {
    Text = "Concluir no nível de loucura \"Espelho\""
  },
  Task_65739_Desc = {
    Text = "Codificação de Memória·Loucura"
  },
  Task_65740_Desc = {
    Text = "Concluir qualquer dificuldade de \"Memória Inconsciente\""
  },
  Task_65741_Desc = {
    Text = "Passar pelo documento especial \"Fissura do silêncio\""
  },
  Task_65742_Desc = {
    Text = "Completar o nível de loucura de\"memória inconsciente\""
  },
  Task_65743_Desc = {
    Text = "Concluir qualquer dificuldade de \"Cérebro de Réptil\""
  },
  Task_65744_Desc = {
    Text = "Completar o nível de loucura de\"cérebro reptiliano\""
  },
  Task_65745_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo na \"Codificação de Memória\" uma vez"
  },
  Task_66015_Desc = {
    Text = "A afinidade de Tawil atinge o nível 10"
  },
  Task_66213_Desc = {
    Text = "O reino de Deus nasce · loucura"
  },
  Task_66214_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer em \"Nascimento do Reino Divino\" uma vez"
  },
  Task_66215_Desc = {
    Text = "Concluir \"Testemunha\" em qualquer dificuldade"
  },
  Task_66216_Desc = {
    Text = "Completar o nível de loucura de\"tremor\""
  },
  Task_66217_Desc = {
    Text = "Concluir em qualquer nível \"Chegada\""
  },
  Task_66218_Desc = {
    Text = "Completar o nível de loucura de\"fé inabalável\""
  },
  Task_66219_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer em \"Nascimento do Reino Divino\" uma vez"
  },
  Task_66220_Desc = {
    Text = "Concluir qualquer dificuldade de \"Fé\""
  },
  Task_66221_Desc = {
    Text = "Concluir \"Testemunha\" em qualquer dificuldade"
  },
  Task_66224_Desc = {
    Text = "Concluir \"Questionamento\" em qualquer dificuldade"
  },
  Task_66227_Desc = {
    Text = "Concluir a paisagem dos sonhos \"Profanação\""
  },
  Task_66228_Desc = {
    Text = "Conclua todas as missões de \"Nascimento do Reino Divino - Final\""
  },
  Task_66229_Desc = {
    Text = "Concluir no nível de loucura \"Testemunho\""
  },
  Task_66230_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer em \"Nascimento do Reino Divino\" uma vez"
  },
  Task_66231_Desc = {
    Text = "Concluir no nível de loucura \"Chegada\""
  },
  Task_66232_Desc = {
    Text = "O reino de Deus nasce · domínio"
  },
  Task_66233_Desc = {
    Text = "Vença \"Tremor\" em qualquer dificuldade"
  },
  Task_66235_Desc = {
    Text = "Concluir no nível de loucura \"Questionamento\""
  },
  Task_66236_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer em \"Nascimento do Reino Divino\" uma vez"
  },
  Task_66237_Desc = {
    Text = "Concluir em qualquer nível \"Chegada\""
  },
  Task_66238_Desc = {
    Text = "Vença \"Tremor\" em qualquer dificuldade"
  },
  Task_66240_Desc = {
    Text = "O reino de Deus nasce · triunfo"
  },
  Task_66241_Desc = {
    Text = "Concluir qualquer dificuldade de \"Fé\""
  },
  Task_66242_Desc = {
    Text = "Concluir \"Questionamento\" em qualquer dificuldade"
  },
  Task_66243_Desc = {
    Text = "Resposta do Abismo"
  },
  Task_66335_Desc = {
    Text = "Fugir da perseguição do comitê de censura"
  },
  Task_66335_Name = {Text = "Alvo"},
  Task_66336_Desc = {
    Text = "Impeça o Alarfante de informar"
  },
  Task_66336_Name = {Text = "Alvo"},
  Task_66337_Desc = {
    Text = "Quebrar o bloqueio do comitê de censura"
  },
  Task_66337_Name = {Text = "Alvo"},
  Task_66338_Desc = {
    Text = "Derrote táias"
  },
  Task_66338_Name = {Text = "Alvo"},
  Task_66339_Desc = {Text = "Derrota N"},
  Task_66339_Name = {Text = "Alvo"},
  Task_66340_Desc = {
    Text = "Impedir a invasão do comitê"
  },
  Task_66340_Name = {Text = "Alvo"},
  Task_66341_Desc = {
    Text = "Destruir as estátuas gêmeas"
  },
  Task_66341_Name = {Text = "Alvo"},
  Task_66342_Desc = {
    Text = "Resistir a Hameln"
  },
  Task_66342_Name = {Text = "Alvo"},
  Task_66343_Desc = {
    Text = "Encontra Tawil"
  },
  Task_66343_Name = {Text = "Alvo"},
  Task_66344_Desc = {
    Text = "Impedir Juliette"
  },
  Task_66344_Name = {Text = "Alvo"},
  Task_66422_Name = {
    Text = "Derrote o BOSS 1 N vezes"
  },
  Task_66423_Name = {
    Text = "Derrote o BOSS 2 N vezes"
  },
  Task_66424_Name = {
    Text = "Derrote o BOSS 3 N vezes"
  },
  Task_66425_Name = {
    Text = "Derrote o BOSS 4 N vezes"
  },
  Task_66426_Name = {
    Text = "Derrote o BOSS 5 N vezes"
  },
  Task_66428_Name = {
    Text = "Matar todos os BOSS"
  },
  Task_66580_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_66580_Name = {
    Text = "Aprovação perfeita"
  },
  Task_66581_Desc = {
    Text = "Concluir carregando pelo menos 8 criações"
  },
  Task_66581_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_66582_Desc = {
    Text = "Vença a Batalha Final em até 25 turnos"
  },
  Task_66582_Name = {
    Text = "Acabe rápido"
  },
  Task_66583_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_66583_Name = {
    Text = "Elegante e preciso"
  },
  Task_66584_Desc = {
    Text = "Concluir carregando pelo menos 8 criações"
  },
  Task_66584_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_66585_Desc = {
    Text = "Cause pelo menos 200000 de dano em uma rodada na batalha final"
  },
  Task_66585_Name = {
    Text = "Ataque total"
  },
  Task_66724_Desc = {
    Text = "Completar o nível de loucura de\"partida\""
  },
  Task_66725_Desc = {
    Text = "Concluir no nível de loucura \"Porta dos Mundos\""
  },
  Task_66726_Desc = {
    Text = "Completar o nível de loucura de\"porta do conhecimento e ação\""
  },
  Task_66727_Desc = {
    Text = "Completar o nível de qualquer dificuldade de\"porta do extremo\""
  },
  Task_66728_Desc = {
    Text = "Completar o nível de loucura de\"porta do certo e errado\""
  },
  Task_66729_Desc = {
    Text = "Completar o nível de qualquer dificuldade de\"porta da unificação\""
  },
  Task_66730_Desc = {
    Text = "Completar o nível de qualquer dificuldade de\"partida\""
  },
  Task_66731_Desc = {
    Text = "Completar o nível de qualquer dificuldade de\"porta do certo e errado\""
  },
  Task_66732_Desc = {
    Text = "Concluir no nível de loucura \"Dentro da Porta\""
  },
  Task_66733_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo no \"Teste Final\" uma vez"
  },
  Task_66734_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer no \"Teste Final\" duas vezes"
  },
  Task_66735_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer no \"Teste Final\" duas vezes"
  },
  Task_66736_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer em \"Teste Final\" uma vez"
  },
  Task_66737_Desc = {
    Text = "Completar o nível de qualquer dificuldade de\"porta do certo e errado\""
  },
  Task_66738_Desc = {
    Text = "Completar o nível de qualquer dificuldade de\"porta do conhecimento e ação\""
  },
  Task_66739_Desc = {
    Text = "Teste final · Loucura"
  },
  Task_66740_Desc = {
    Text = "Completar o nível de qualquer dificuldade de\"porta do conhecimento e ação\""
  },
  Task_66741_Desc = {
    Text = "Concluir em qualquer nível \"Porta dos Mundos\""
  },
  Task_66742_Desc = {
    Text = "Completar o nível de qualquer dificuldade de\"porta do extremo\""
  },
  Task_66743_Desc = {
    Text = "Concluir em qualquer nível \"Dentro da Porta\""
  },
  Task_66744_Desc = {
    Text = "Teste final · conclusão"
  },
  Task_66745_Desc = {
    Text = "Use o despertador do Domínio da Carne para vencer no \"Teste Final\" duas vezes"
  },
  Task_66746_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer no \"Teste Final\" uma vez"
  },
  Task_66747_Desc = {
    Text = "Completar o nível de loucura de\"porta da razão\""
  },
  Task_66748_Desc = {
    Text = "Completar o nível de loucura de\"porta da unificação\""
  },
  Task_66749_Desc = {
    Text = "Completar o nível de qualquer dificuldade de\"partida\""
  },
  Task_66750_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer no \"Teste Final\" duas vezes"
  },
  Task_66751_Desc = {
    Text = "Use um despertador do Domínio do Caos no \"Teste Final\" uma vez"
  },
  Task_66752_Desc = {
    Text = "Concluir em qualquer nível \"Dentro da Porta\""
  },
  Task_66753_Desc = {
    Text = "Completar o nível de qualquer dificuldade de\"porta da natureza\""
  },
  Task_66754_Desc = {
    Text = "Completar o nível de loucura de\"porta da natureza\""
  },
  Task_66755_Desc = {
    Text = "Completar o nível de loucura de\"porta do extremo\""
  },
  Task_66756_Desc = {
    Text = "Teste final · Reino"
  },
  Task_66757_Desc = {
    Text = "Completar todas as tarefas de \"Teste Final·Concluir\""
  },
  Task_66758_Desc = {
    Text = "Completar o nível de qualquer dificuldade de\"porta da razão\""
  },
  Task_66759_Desc = {
    Text = "Completar o nível de qualquer dificuldade de\"porta da natureza\""
  },
  Task_66760_Desc = {
    Text = "Concluir em qualquer nível \"Porta dos Mundos\""
  },
  Task_66761_Desc = {
    Text = "Completar o nível de qualquer dificuldade de\"porta da razão\""
  },
  Task_66762_Desc = {
    Text = "Completar o nível de qualquer dificuldade de\"porta da unificação\""
  },
  Task_67066_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_67067_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_67068_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_67069_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_67070_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_67071_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_67072_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_67073_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_67075_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_67076_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_67113_Desc = {
    Text = "Encontre 2 pontos de precipitação no Epílogo da história principal \"@1@2\""
  },
  Task_67113_Desc2 = {
    Text = "Encontre 2 pontos de extração do capítulo final \"Quando o longo sonho termina\" da história principal"
  },
  Task_67113_Name2 = {
    Text = "Sussurros ocultos IX"
  },
  Task_67114_Desc = {
    Text = "Complete a dificuldade difícil do evento de investigação \"Quando o sonho longo termina\""
  },
  Task_67114_Name = {
    Text = "Vigilância, até a morte・Difícil"
  },
  Task_67115_Desc = {
    Text = "Concluir o evento de investigação\"@1@2\""
  },
  Task_67115_Desc2 = {
    Text = "Complete o evento de investigação \"Quando o sonho longo termina\""
  },
  Task_67115_Name2 = {
    Text = "Vigilância, até a morte"
  },
  Task_67116_Desc = {
    Text = "Ressoe 3 vezes no evento de investigação \"@1@2\""
  },
  Task_67116_Desc2 = {
    Text = "Na investigação do evento \"o fim dos longos sonhos\", houve ressonância 3 vezes"
  },
  Task_67116_Name2 = {
    Text = "Eco do Extremo"
  },
  Task_67125_Name = {
    Text = "Derrote o BOSS 6 N vezes"
  },
  Task_67126_Name = {
    Text = "Derrote o BOSS 7 N vezes"
  },
  Task_67408_Desc = {
    Text = "Bloquear Tohuwabohu, fechar a porta"
  },
  Task_67408_Name = {Text = "Alvo"},
  Task_67409_Desc = {
    Text = "Encontra o traidor de Mythag"
  },
  Task_67409_Name = {Text = "Alvo"},
  Task_67410_Desc = {
    Text = "Bloquear Tohuwabohu"
  },
  Task_67410_Name = {Text = "Alvo"},
  Task_67411_Desc = {
    Text = "Despedindo-me dos ativadores"
  },
  Task_67411_Name = {Text = "Alvo"},
  Task_67827_Desc = {
    Text = "Submeta-se... submeta-se a esta eterna verdade do caos"
  },
  Task_67827_Name = {
    Text = "Submeta-se... submeta-se a esta eterna verdade do caos"
  },
  Task_67828_Desc = {
    Text = "Sua loucura é irresistível"
  },
  Task_67828_Name = {
    Text = "Sua loucura é irresistível"
  },
  Task_67829_Desc = {
    Text = "Sua majestade é inatingível"
  },
  Task_67829_Name = {
    Text = "Sua majestade é inatingível"
  },
  Task_67919_Desc = {
    Text = "Derrote todas as cópias de \"Sona-Nyl: Olhar da Loucura\" para desbloquear"
  },
  Task_67919_Name = {
    Text = "Derrote chefe 6"
  },
  Task_67920_Desc = {
    Text = "Desbloquear após eliminar todos os clones do \"Museu de Cera·Visão do Medo\""
  },
  Task_67920_Name = {
    Text = "Matar BOSS2"
  },
  Task_67921_Desc = {
    Text = "Desbloqueado ao eliminar todas as cópias de \"Sanatório·Olhar Sinistro\""
  },
  Task_67921_Name = {
    Text = "Matar BOSS4"
  },
  Task_67922_Desc = {
    Text = "Elimine todas as cópias de \"Brillpert, Visão Herética\" para desbloquear"
  },
  Task_67922_Name = {
    Text = "Matar BOSS5"
  },
  Task_67923_Desc = {
    Text = "Elimine todas as cópias de \"Asilo dos Pobres - Olhar do Lamento\" para desbloquear"
  },
  Task_67923_Name = {
    Text = "Matar BOSS1"
  },
  Task_67924_Desc = {
    Text = "Elimine todas as cópias de \"Lemvahi, Visão do Advento\" para desbloquear"
  },
  Task_67924_Name = {
    Text = "Derrote chefe 7"
  },
  Task_67925_Desc = {
    Text = "Elimine todas as cópias de \"Lai, Visão Afiada\" para desbloquear"
  },
  Task_67925_Name = {
    Text = "Matar BOSS3"
  },
  Task_67926_Name = {
    Text = "5 cópias de todas as Visões Primordiais são eliminadas"
  },
  Task_67927_Name = {
    Text = "2 cópias de todas as Visões Primordiais são eliminadas"
  },
  Task_67928_Name = {
    Text = "4 cópias de todas as Visões Primordiais são eliminadas"
  },
  Task_67929_Name = {
    Text = "6 cópias de todas as Visões Primordiais são eliminadas"
  },
  Task_67930_Name = {
    Text = "1 cópia de cada Visão Primordial é eliminada"
  },
  Task_67931_Name = {
    Text = "7 cópias de todas as Visões Primordiais são eliminadas"
  },
  Task_67932_Name = {
    Text = "3 cópias de todas as Visões Primordiais são eliminadas"
  },
  Task_68342_Desc = {
    Text = "Transcender as Estrelas III"
  },
  Task_68343_Desc = {
    Text = "Transcender as Estrelas V"
  },
  Task_68344_Desc = {
    Text = "Transcender as Estrelas VII"
  },
  Task_68345_Desc = {
    Text = "Transcender as Estrelas II"
  },
  Task_68346_Desc = {
    Text = "Transcender as Estrelas IV"
  },
  Task_68347_Desc = {
    Text = "Transcender as Estrelas I"
  },
  Task_68348_Desc = {
    Text = "Transcender as Estrelas Ⅵ"
  },
  Task_68365_Desc = {
    Text = "Transcender as Estrelas · Grátis"
  },
  Task_68377_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_68378_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_68379_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_68380_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_68382_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_68383_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_68384_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_68385_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_68386_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_68387_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_68388_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_68389_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_68390_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_68391_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_68392_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_68393_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_68394_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_68395_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_68396_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_68397_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_68418_Name = {
    Text = "Evento do Boss Mundial finalizado"
  },
  Task_68492_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer 1 vez em \"Olhar do Mar Profundo\""
  },
  Task_68493_Desc = {
    Text = "Completar o nível de loucura de\"Olho Divino\""
  },
  Task_68494_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer 1 vez em \"Olhar do Mar Profundo\""
  },
  Task_68495_Desc = {
    Text = "Concluir qualquer dificuldade de \"Fantasia Maravilhosa\""
  },
  Task_68496_Desc = {
    Text = "Completar o nível de loucura \"Fantasia Maravilhosa\""
  },
  Task_68497_Desc = {
    Text = "Concluir qualquer dificuldade de \"Destruição da Humanidade\""
  },
  Task_68498_Desc = {
    Text = "Completar o nível de loucura de \"Colapso da Humanidade\""
  },
  Task_68499_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer em \"Olhar do Mar Profundo\" uma vez"
  },
  Task_68500_Desc = {
    Text = "Concluir qualquer dificuldade de \"Olho Divino\""
  },
  Task_68501_Desc = {
    Text = "Concluir qualquer dificuldade de \"Destruição da Humanidade\""
  },
  Task_68502_Desc = {
    Text = "Concluir qualquer dificuldade de \"Saudade\""
  },
  Task_68503_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer uma vez em \"Olhar do Mar Profundo\""
  },
  Task_68504_Desc = {
    Text = "Mar Profundo - Olhar de Loucura"
  },
  Task_68505_Desc = {
    Text = "Concluir qualquer dificuldade de \"Fantasia Maravilhosa\""
  },
  Task_68506_Desc = {
    Text = "Concluir qualquer dificuldade de \"Reino da Decadência\""
  },
  Task_68507_Desc = {
    Text = "Olhar do Mar Profundo - Passar"
  },
  Task_68508_Desc = {
    Text = "Concluir qualquer dificuldade de \"Saudade\""
  },
  Task_68509_Desc = {
    Text = "Completar o nível de loucura de\"nostalgia\""
  },
  Task_68510_Desc = {
    Text = "Concluir qualquer dificuldade de \"Reino da Decadência\""
  },
  Task_68511_Desc = {
    Text = "Completar o nível de dificuldade \"Loucura\" de \"Reino da Decadência\""
  },
  Task_68512_Desc = {
    Text = "Olhar do Mar Profundo · Domínio"
  },
  Task_68513_Desc = {
    Text = "Conclua todas as missões de \"Olhar do Mar Profundo·Concluir\""
  },
  Task_68514_Desc = {
    Text = "Concluir qualquer dificuldade de \"Olho Divino\""
  },
  Task_68860_Desc = {
    Text = "Complete 1 vitória nesta temporada"
  },
  Task_68860_Name = {Text = "1 vitória"},
  Task_68861_Desc = {
    Text = "Complete 6 vitórias nesta temporada"
  },
  Task_68861_Name = {
    Text = "6 vitórias"
  },
  Task_68862_Desc = {
    Text = "Complete 3 vitórias nesta temporada"
  },
  Task_68862_Name = {
    Text = "3 vitórias"
  },
  Task_68863_Desc = {
    Text = "Complete 10 vitórias nesta temporada"
  },
  Task_68863_Name = {
    Text = "10 vitórias"
  },
  Task_68864_Desc = {
    Text = "Complete 3 vitórias nesta temporada"
  },
  Task_68864_Name = {
    Text = "3 vitórias"
  },
  Task_68865_Desc = {
    Text = "Complete 6 vitórias nesta temporada"
  },
  Task_68865_Name = {
    Text = "6 vitórias"
  },
  Task_68866_Desc = {
    Text = "Complete 1 vitória nesta temporada"
  },
  Task_68866_Name = {Text = "1 vitória"},
  Task_68867_Desc = {
    Text = "Complete 10 vitórias nesta temporada"
  },
  Task_68867_Name = {
    Text = "10 vitórias"
  },
  Task_69819_Desc = {
    Text = "Vença a Batalha Final em 35 turnos"
  },
  Task_69819_Name = {
    Text = "Vença a Batalha Final em 35 turnos"
  },
  Task_70112_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer uma vez em \"Paixão Turbulenta\""
  },
  Task_70113_Desc = {
    Text = "Concluir no nível de loucura \"Anéis do Tempo\""
  },
  Task_70114_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer 2 vezes em \"Paixão Turbulenta\""
  },
  Task_70115_Desc = {
    Text = "Concluir qualquer dificuldade de \"Raízes Jovens\""
  },
  Task_70116_Desc = {
    Text = "Concluir qualquer dificuldade de \"Polinização\""
  },
  Task_70117_Desc = {
    Text = "Concluir qualquer dificuldade de \"Raízes Jovens\""
  },
  Task_70118_Desc = {
    Text = "Concluir qualquer dificuldade de \"Germinação\""
  },
  Task_70119_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer 1 vez em \"Paixão Turbulenta\""
  },
  Task_70120_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer 2 vezes em \"Paixão Turbulenta\""
  },
  Task_70121_Desc = {
    Text = "Desejo Caótico: Loucura"
  },
  Task_70122_Desc = {
    Text = "Concluir \"Fruto Caído\" no nível de loucura"
  },
  Task_70123_Desc = {
    Text = "Desejo caótico · Reino"
  },
  Task_70124_Desc = {
    Text = "Completar o nível de loucura de \"Polinização\""
  },
  Task_70125_Desc = {
    Text = "Completar o nível de loucura de \"Cálice\""
  },
  Task_70126_Desc = {
    Text = "Concluir qualquer dificuldade de \"Flor Renascente\""
  },
  Task_70127_Desc = {
    Text = "Concluir qualquer dificuldade de \"Flor Renascente\""
  },
  Task_70128_Desc = {
    Text = "Concluir qualquer dificuldade de \"Germinação\""
  },
  Task_70129_Desc = {
    Text = "Concluir \"Néctar\" em qualquer dificuldade"
  },
  Task_70130_Desc = {
    Text = "Concluir qualquer dificuldade de \"Anéis do Tempo\""
  },
  Task_70131_Desc = {
    Text = "Concluir \"Óvulo\" em qualquer dificuldade"
  },
  Task_70132_Desc = {
    Text = "Concluir \"Fruto Caído\" em qualquer dificuldade"
  },
  Task_70133_Desc = {
    Text = "Concluir \"Óvulo\" no nível de loucura"
  },
  Task_70134_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer duas vezes em \"Paixão Turbulenta\""
  },
  Task_70135_Desc = {
    Text = "Concluir \"Cálice\" em qualquer dificuldade"
  },
  Task_70136_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer uma vez em \"Paixão Turbulenta\""
  },
  Task_70137_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer 2 vezes em \"Paixão Turbulenta\""
  },
  Task_70138_Desc = {
    Text = "Completar o nível de loucura\"Reprodução poliembrionária\""
  },
  Task_70139_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer uma vez em \"Paixão Turbulenta\""
  },
  Task_70140_Desc = {
    Text = "Concluir qualquer dificuldade de \"Reprodução Múltipla\""
  },
  Task_70141_Desc = {
    Text = "Concluir \"Néctar\" na dificuldade de loucura"
  },
  Task_70307_Desc = {
    Text = "Vença a Batalha Final em 40 turnos"
  },
  Task_70307_Name = {
    Text = "Vença a Batalha Final em 40 turnos"
  },
  Task_70446_Name = {
    Text = "Reconcluir 8-8"
  },
  Task_70447_Name = {
    Text = "Reconcluir 8-4"
  },
  Task_70448_Name = {
    Text = "Reconcluir o nível secundário Normal 12 de Lake"
  },
  Task_70449_Name = {
    Text = "Reconcluir o 3º nível secundário normal de Erica"
  },
  Task_70450_Name = {
    Text = "Reconcluir 3-14"
  },
  Task_70451_Name = {
    Text = "Reconcluir o nível secundário de Shana - Normal 4"
  },
  Task_70452_Name = {
    Text = "Reconcluir o nível secundário normal 9 de Horla"
  },
  Task_70453_Name = {
    Text = "Reconcluir o 4º nível secundário normal de Ogier"
  },
  Task_70454_Name = {
    Text = "Reconcluir 2-16"
  },
  Task_70455_Name = {
    Text = "Reconcluir 2-15"
  },
  Task_70456_Name = {
    Text = "Reconcluir o nível secundário normal 3 de Oreta"
  },
  Task_70457_Name = {
    Text = "Reconcluir o nível secundário normal 10 de \"24\""
  },
  Task_70458_Name = {
    Text = "Reconcluir o 10º nível secundário normal de Daphdell"
  },
  Task_70459_Name = {
    Text = "Reconcluir o nível secundário normal 5 de Agripa"
  },
  Task_70460_Name = {
    Text = "Reconcluir 6-8"
  },
  Task_70461_Name = {
    Text = "Reconcluir 8-14"
  },
  Task_70462_Name = {
    Text = "Reconcluir o nível secundário normal 13 de Sorel"
  },
  Task_70463_Name = {
    Text = "Reconcluir o 15º nível secundário normal de Miryam"
  },
  Task_70464_Name = {
    Text = "Reconcluir 8-7"
  },
  Task_70465_Name = {
    Text = "Reconcluir fase 7-2"
  },
  Task_70466_Name = {
    Text = "Reconcluir 7-3"
  },
  Task_70467_Name = {
    Text = "Reconcluir 7-1"
  },
  Task_70468_Name = {
    Text = "Reconcluir o capítulo 7 normal da história secundária de Lili"
  },
  Task_70469_Name = {
    Text = "Reconcluir o nível secundário normal 4 de Lamonna"
  },
  Task_70470_Name = {
    Text = "Reconcluir fase 1-8"
  },
  Task_70471_Name = {
    Text = "Reconcluir o nível secundário normal 9 de Benxi Luo"
  },
  Task_70472_Name = {
    Text = "Reconcluir 4-16"
  },
  Task_70473_Name = {
    Text = "Reconcluir 1-14"
  },
  Task_70474_Name = {
    Text = "Reconcluir fase 4-13"
  },
  Task_70475_Name = {
    Text = "Reconcluir 1-15"
  },
  Task_70476_Name = {
    Text = "Reconcluir 9-13"
  },
  Task_70477_Name = {
    Text = "Reconcluir 3-2"
  },
  Task_70478_Name = {
    Text = "Reconcluir 3-3"
  },
  Task_70479_Name = {
    Text = "Reconcluir o 4º nível secundário normal de Yuwahasi"
  },
  Task_70480_Name = {
    Text = "Reconcluir 6-15"
  },
  Task_70481_Name = {
    Text = "Reconcluir o nível secundário normal 3 de Gólias"
  },
  Task_70482_Name = {
    Text = "Reconcluir 5-12"
  },
  Task_70483_Name = {
    Text = "Reconcluir 6-10"
  },
  Task_70484_Name = {
    Text = "Reconcluir o nono nível secundário normal de Salvador"
  },
  Task_70485_Name = {
    Text = "Reconcluir o nível secundário normal 4 de Vanda"
  },
  Task_70941_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_70941_Name = {
    Text = "Acabe rápido"
  },
  Task_70942_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_70942_Name = {
    Text = "Elegante e preciso"
  },
  Task_70943_Desc = {
    Text = "Puxe pelo menos 5 cartas extras em 1 rodada na batalha final"
  },
  Task_70943_Name = {
    Text = "Comprar carta!"
  },
  Task_70944_Desc = {
    Text = "No máximo 2 cartas de sintoma ao passar"
  },
  Task_70944_Name = {
    Text = "Economia de energia"
  },
  Task_70945_Desc = {
    Text = "Obtenha pelo menos 1 oração"
  },
  Task_70945_Name = {
    Text = "Marca Espiritual"
  },
  Task_70946_Desc = {
    Text = "Concluir com vida ≥ 50%"
  },
  Task_70946_Name = {
    Text = "Elegante e preciso"
  },
  Task_70947_Desc = {
    Text = "Concluir carregando pelo menos 1 criação de ouro"
  },
  Task_70947_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_70948_Desc = {
    Text = "No máximo 2 cartas de sintoma ao passar"
  },
  Task_70948_Name = {
    Text = "Economia de energia"
  },
  Task_70949_Desc = {
    Text = "Concluir carregando pelo menos 2 criações"
  },
  Task_70949_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_70950_Desc = {
    Text = "Concluir carregando pelo menos 1 criação de ouro"
  },
  Task_70950_Name = {
    Text = "Tesouro Secreto dos Guerreiros"
  },
  Task_70951_Desc = {
    Text = "Jogue pelo menos 5 cartas em 1 rodada na batalha final"
  },
  Task_70951_Name = {Text = "Minha vez"},
  Task_70952_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_70952_Name = {
    Text = "Acabe rápido"
  },
  Task_70953_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_70953_Name = {
    Text = "Acabe rápido"
  },
  Task_70954_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_70954_Name = {
    Text = "Acabe rápido"
  },
  Task_70955_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_70955_Name = {
    Text = "Acabe rápido"
  },
  Task_70956_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_70956_Name = {
    Text = "Acabe rápido"
  },
  Task_70957_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_70957_Name = {
    Text = "Acabe rápido"
  },
  Task_70958_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_70958_Name = {
    Text = "Acabe rápido"
  },
  Task_70959_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_70959_Name = {
    Text = "Acabe rápido"
  },
  Task_70960_Desc = {
    Text = "Vença a batalha final em até 10 turnos"
  },
  Task_70960_Name = {
    Text = "Acabe rápido"
  },
  Task_71343_Desc = {
    Text = "Completar o nível de loucura de\"desastre furioso\""
  },
  Task_71344_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer 1 vez em \"Portão do Nada\""
  },
  Task_71345_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer em \"Portão do Nada\" duas vezes"
  },
  Task_71346_Desc = {
    Text = "Concluir qualquer dificuldade de \"Brilho Extinção\""
  },
  Task_71347_Desc = {
    Text = "Concluir qualquer dificuldade de \"Catástrofe\""
  },
  Task_71348_Desc = {
    Text = "Concluir qualquer dificuldade de \"Profecia do Caos\""
  },
  Task_71349_Desc = {
    Text = "Porta do Nada · Reino"
  },
  Task_71350_Desc = {
    Text = "Concluir qualquer dificuldade de \"Casa das Marionetes\""
  },
  Task_71351_Desc = {
    Text = "Concluir no nível de loucura \"Estrela\""
  },
  Task_71352_Desc = {
    Text = "Concluir qualquer dificuldade de \"Catástrofe\""
  },
  Task_71353_Desc = {
    Text = "Concluir qualquer dificuldade de \"Brilho Extinção\""
  },
  Task_71354_Desc = {
    Text = "Completar qualquer dificuldade de \"Festa Dançante\""
  },
  Task_71355_Desc = {
    Text = "Porta do Nada · Loucura"
  },
  Task_71356_Desc = {
    Text = "Concluir qualquer dificuldade de \"Linha de Marionetes\""
  },
  Task_71357_Desc = {
    Text = "Concluir qualquer dificuldade de \"Veneno da Realidade\""
  },
  Task_71358_Desc = {
    Text = "Completar o nível de loucura de\"Linha de Marionetes\""
  },
  Task_71359_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer em \"Portão do Nada\" duas vezes"
  },
  Task_71360_Desc = {
    Text = "Concluir qualquer dificuldade de \"Profecia do Caos\""
  },
  Task_71361_Desc = {
    Text = "Completar o nível de loucura de\"convite\""
  },
  Task_71362_Desc = {
    Text = "Use o despertador do Ultra Domínio para vencer em \"Portão do Nada\" duas vezes"
  },
  Task_71363_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer em \"Portão do Nada\" uma vez"
  },
  Task_71364_Desc = {
    Text = "Porta do Vazio · Concluir"
  },
  Task_71365_Desc = {
    Text = "Concluir todos os sucessos de \"Portão do Nada · Finalizar\""
  },
  Task_71366_Desc = {
    Text = "Concluir \"Brilho da Extinção\" no nível de loucura"
  },
  Task_71367_Desc = {
    Text = "Completar o nível de loucura\"Veneno Real\""
  },
  Task_71368_Desc = {
    Text = "Concluir qualquer dificuldade de \"Linha de Marionetes\""
  },
  Task_71369_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer em \"Portão do Nada\" uma vez"
  },
  Task_71370_Desc = {
    Text = "Completar o nível de loucura da\"Casa das Marionetes\""
  },
  Task_71373_Desc = {
    Text = "Concluir qualquer dificuldade de \"Estrela\""
  },
  Task_71374_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer em \"Portão do Nada\" duas vezes"
  },
  Task_71375_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer em \"Portão do Nada\" uma vez"
  },
  Task_71376_Desc = {
    Text = "Completar qualquer dificuldade de \"Festa Dançante\""
  },
  Task_71377_Desc = {
    Text = "Concluir qualquer dificuldade de \"Casa das Marionetes\""
  },
  Task_71378_Desc = {
    Text = "Concluir qualquer dificuldade de \"Estrela\""
  },
  Task_71379_Desc = {
    Text = "Concluir qualquer dificuldade de \"Convite\""
  },
  Task_71380_Desc = {
    Text = "Completar o nível de loucura da \"Profecia do Caos\""
  },
  Task_71381_Desc = {
    Text = "Completar o nível de loucura do\"Baile de Máscaras\""
  },
  Task_71382_Desc = {
    Text = "Concluir qualquer dificuldade de \"Veneno da Realidade\""
  },
  Task_71385_Desc = {
    Text = "Concluir qualquer dificuldade de \"Convite\""
  },
  Task_71757_Desc = {
    Text = "Completar o nível de loucura\"Comédia de Máscaras\""
  },
  Task_71758_Desc = {
    Text = "Concluir qualquer dificuldade de \"Rotação de Enredo\""
  },
  Task_71759_Desc = {
    Text = "Completar o nível de loucura\"Momento de Silêncio\""
  },
  Task_71760_Desc = {
    Text = "Concluir \"Momento de Silêncio\" em qualquer dificuldade"
  },
  Task_71761_Desc = {
    Text = "Completar o nível de loucura\"Catarse\""
  },
  Task_71762_Desc = {
    Text = "Concluir qualquer dificuldade de \"Teoria do Arco\""
  },
  Task_71763_Desc = {
    Text = "Completar o nível de loucura\"Rotação da Trama\""
  },
  Task_71764_Desc = {
    Text = "Completar o nível de loucura\"Efeito de Estranhamento\""
  },
  Task_71765_Desc = {
    Text = "Completar o nível de loucura\"Unidade de tempo, lugar e ação\""
  },
  Task_71766_Desc = {
    Text = "Concluir qualquer dificuldade de \"Três Unidades\""
  },
  Task_71767_Desc = {
    Text = "Concluir qualquer dificuldade de \"Catarsis\""
  },
  Task_71768_Desc = {
    Text = "Concluir qualquer dificuldade de \"Comédia de Máscaras\""
  },
  Task_71769_Desc = {
    Text = "Completar o nível de dificuldade \"Loucura\" de \"A Quarta Parede do Teatro\""
  },
  Task_71770_Desc = {
    Text = "Concluir qualquer dificuldade de \"Quarta Parede do Drama\""
  },
  Task_71771_Desc = {
    Text = "Concluir \"Efeito de Estranhamento\" em qualquer dificuldade"
  },
  Task_71772_Desc = {
    Text = "Completar o nível de loucura da\"Teoria do Arco Luminoso\""
  },
  Task_71773_Desc = {
    Text = "Completar o nível de loucura\"pirâmide teatral\""
  },
  Task_71774_Desc = {
    Text = "Concluir qualquer dificuldade de \"Pirâmide de Drama\""
  },
  Task_71775_Desc = {
    Text = "Mistério do roteiro: Loucura"
  },
  Task_71795_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_71795_Name = {
    Text = "2800 pontos"
  },
  Task_71796_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_71796_Name = {
    Text = "2700 pontos"
  },
  Task_71797_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_71797_Name = {
    Text = "2900 pontos"
  },
  Task_71798_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_71798_Name = {
    Text = "2600 pontos"
  },
  Task_71799_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_71799_Name = {
    Text = "2300 pontos"
  },
  Task_71800_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_71800_Name = {
    Text = "2400 pontos"
  },
  Task_71801_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_71801_Name = {
    Text = "2500 pontos"
  },
  Task_71802_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_71802_Name = {
    Text = "1900 pontos"
  },
  Task_71803_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_71803_Name = {
    Text = "2000 pontos"
  },
  Task_71804_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_71804_Name = {
    Text = "2100 pontos"
  },
  Task_71805_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_71805_Name = {
    Text = "2200 pontos"
  },
  Task_71806_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_71806_Name = {
    Text = "3000 pontos"
  },
  Task_71807_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_71807_Name = {
    Text = "1600 pontos"
  },
  Task_71808_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_71808_Name = {
    Text = "1700 pontos"
  },
  Task_71809_Desc = {
    Text = "Pontuação máxima de Xadrez"
  },
  Task_71809_Name = {
    Text = "1800 pontos"
  },
  Task_71819_Desc = {
    Text = "Concluir qualquer dificuldade de \"Finale\""
  },
  Task_71820_Desc = {
    Text = "Concluir \"Rosto\" em qualquer dificuldade"
  },
  Task_71821_Desc = {
    Text = "Concluir \"Tio Longas Pernas\" em qualquer dificuldade"
  },
  Task_71822_Desc = {
    Text = "Concluir qualquer dificuldade de \"Olhar\""
  },
  Task_71823_Desc = {
    Text = "Concluir qualquer dificuldade de \"Jogo de Marionetes\""
  },
  Task_71824_Desc = {
    Text = "Concluir qualquer dificuldade de \"Roteiro Inacabado\""
  },
  Task_71825_Desc = {
    Text = "Concluir \"Espinho de Rosa\" em qualquer dificuldade"
  },
  Task_71826_Desc = {
    Text = "Concluir \"Peixe na Panela\" em qualquer dificuldade"
  },
  Task_71827_Desc = {
    Text = "Concluir qualquer dificuldade de \"Presente\""
  },
  Task_71867_Desc = {
    Text = "Possuir 5/6/7/8 Criações, ganhe 250/500/750/1000 pontos."
  },
  Task_71867_Name = {
    Text = "Coleção de Realidade<size=20><color=#747474>Possui 8 criações</color></size>"
  },
  Task_71868_Desc = {
    Text = "Cada vez que usar a Memória Muscular, a pontuação da investigação diminui 20%."
  },
  Task_71868_Name = {
    Text = "Sonâmbulo<size=20><color=#747474>Cada vez que usar a Memória Muscular, a pontuação da investigação diminui 20%</color></size>"
  },
  Task_71934_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_71935_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_71936_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_71937_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_71939_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_71940_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_71941_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_71942_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_71943_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_71944_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_71945_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_71946_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_71947_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_71948_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_71949_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_71950_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_71952_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_71953_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_71954_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_71955_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_71977_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_71978_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_71980_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_71981_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_72038_Name = {
    Text = "Reconcluir o nível secundário normal 4 de Tulu"
  },
  Task_72039_Desc = {
    Text = "Completar o nível de loucura de\"olhar\""
  },
  Task_72040_Desc = {
    Text = "Completar o nível de loucura\"Peixe no Fundo da Panela\""
  },
  Task_72041_Desc = {
    Text = "Completar o nível de loucura do\"jogo de marionetes\""
  },
  Task_72042_Desc = {
    Text = "Completar o nível de loucura de\"presente\""
  },
  Task_72043_Desc = {
    Text = "Concluir Registro de Missão \"Memórias da Rosa\""
  },
  Task_72044_Desc = {
    Text = "Completar o nível de loucura do \"tio de pernas longas\""
  },
  Task_72045_Desc = {
    Text = "Completar o nível de dificuldade \"Loucura\" de\"Roteiro Inacabado\""
  },
  Task_72046_Desc = {
    Text = "Concluir \"Espinho de Rosa\" em qualquer dificuldade"
  },
  Task_72047_Desc = {
    Text = "Completar o nível de loucura de\"rosto\""
  },
  Task_72048_Desc = {
    Text = "Completar o nível de loucura de\"finale\""
  },
  Task_72049_Desc = {
    Text = "Memórias da Rosa · Loucura"
  },
  Task_72245_Desc = {
    Text = "Magia de Bolota Alcançada"
  },
  Task_72245_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento em que tudo muda\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72386_Desc = {
    Text = "bolota mágica alcançada"
  },
  Task_72386_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento em que tudo muda\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72387_Desc = {
    Text = "Magia de Bolota Alcançada"
  },
  Task_72387_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento em que tudo muda\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72389_Desc = {
    Text = "bolota mágica alcançada"
  },
  Task_72389_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento em que tudo muda\", deseja ir para \"Reverter o turno\"?"
  },
  Task_72390_Desc = {
    Text = "bolota mágica alcançada"
  },
  Task_72390_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento em que tudo muda\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72391_Desc = {
    Text = "bolota mágica alcançada"
  },
  Task_72391_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento em que tudo muda\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72392_Desc = {
    Text = "bolota mágica alcançada"
  },
  Task_72392_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento em que tudo muda\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72393_Desc = {
    Text = "Bolota Mágica alcançada"
  },
  Task_72393_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento em que tudo muda\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72394_Desc = {
    Text = "bolota mágica alcançada"
  },
  Task_72394_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento em que tudo muda\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72395_Desc = {
    Text = "bolota mágica alcançada"
  },
  Task_72395_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento em que tudo muda\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72396_Desc = {
    Text = "bolota mágica alcançada"
  },
  Task_72396_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento em que tudo muda\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72416_Desc = {
    Text = "bolota mágica alcançada"
  },
  Task_72416_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento em que tudo muda\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72420_Desc = {
    Text = "bolota mágica alcançada"
  },
  Task_72420_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento em que tudo muda\", deseja ir para \"Reverter o turno\"?"
  },
  Task_72540_Desc = {
    Text = "bolota mágica alcançada"
  },
  Task_72540_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento em que tudo muda\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72541_Desc = {
    Text = "bolota mágica alcançada"
  },
  Task_72541_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento em que tudo muda\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72542_Desc = {
    Text = "bolota mágica alcançada"
  },
  Task_72542_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento em que tudo muda\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72545_Desc = {
    Text = "\"bolota mágica alcançada\""
  },
  Task_72545_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento em que tudo muda\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72546_Desc = {
    Text = "bolota mágica alcançada"
  },
  Task_72546_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento em que tudo muda\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72547_Desc = {
    Text = "bolota mágica alcançada"
  },
  Task_72547_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento em que tudo muda\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72548_Desc = {
    Text = "bolota mágica alcançada"
  },
  Task_72548_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento em que tudo muda\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72549_Desc = {
    Text = "bolota mágica alcançada"
  },
  Task_72549_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento em que tudo muda\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72632_Desc = {
    Text = "bolota mágica alcançada"
  },
  Task_72632_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento de reverter todas as coisas\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72652_Desc = {
    Text = "bolota mágica alcançada"
  },
  Task_72652_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: Visitante de outro mundo\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72677_Desc = {
    Text = "Bolota Mágica alcançada"
  },
  Task_72677_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: Visitante de outro mundo\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72678_Desc = {
    Text = "bolota mágica alcançada"
  },
  Task_72678_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: Visitante de outro mundo\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72679_Desc = {
    Text = "bolota mágica alcançada"
  },
  Task_72679_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: Visitante de outro mundo\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72681_Desc = {
    Text = "bolota mágica alcançada"
  },
  Task_72681_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: Visitante de outro mundo\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72682_Desc = {
    Text = "bolota mágica alcançada"
  },
  Task_72682_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: Visitante de outro mundo\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72683_Desc = {
    Text = "bolota mágica alcançada"
  },
  Task_72683_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: Visitante de outro mundo\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72684_Desc = {
    Text = "bolota mágica alcançada"
  },
  Task_72684_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: Visitante de outro mundo\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72685_Desc = {
    Text = "bolota mágica alcançada"
  },
  Task_72685_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: Visitante de outro mundo\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72700_Desc = {
    Text = "bolota mágica alcançada"
  },
  Task_72700_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento em que tudo muda\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72701_Desc = {
    Text = "bolota mágica alcançada"
  },
  Task_72701_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento em que tudo muda\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72703_Desc = {
    Text = "bolota mágica alcançada"
  },
  Task_72703_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento em que tudo muda\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72704_Desc = {
    Text = "bolota mágica alcançada"
  },
  Task_72704_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento em que tudo muda\", deseja ir para \"Reverter o turno\"?"
  },
  Task_72705_Desc = {
    Text = "bolota mágica alcançada"
  },
  Task_72705_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento em que tudo muda\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72706_Desc = {
    Text = "bolota mágica alcançada"
  },
  Task_72706_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento em que tudo muda\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72707_Desc = {
    Text = "bolota mágica alcançada"
  },
  Task_72707_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento em que tudo muda\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72709_Desc = {
    Text = "bolota mágica alcançada"
  },
  Task_72709_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o Turno: O Momento em que Tudo se Reverte\". Deseja ir para \"Reverter o Turno\"?"
  },
  Task_72773_Desc = {
    Text = "Bolota Mágica alcançada"
  },
  Task_72773_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento em que tudo muda\", deseja ir para \"Reverter o turno\"?"
  },
  Task_72790_Desc = {
    Text = "Bolota Mágica alcançada"
  },
  Task_72790_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento em que tudo muda\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72798_Desc = {
    Text = "\"bolota mágica alcançada\""
  },
  Task_72798_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento de reverter todas as coisas\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72799_Desc = {
    Text = "Magia de Bolota Alcançada"
  },
  Task_72799_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento em que tudo muda\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72800_Desc = {
    Text = "\"bolota mágica alcançada\""
  },
  Task_72800_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento em que tudo muda\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72801_Desc = {
    Text = "Magia de Bolota Alcançada"
  },
  Task_72801_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento em que tudo muda\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72802_Desc = {
    Text = "bolota mágica alcançada"
  },
  Task_72802_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento em que tudo muda\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72803_Desc = {
    Text = "bolota mágica alcançada"
  },
  Task_72803_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento em que tudo muda\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72805_Desc = {
    Text = "bolota mágica alcançada"
  },
  Task_72805_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento em que tudo muda\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72806_Desc = {
    Text = "bolota mágica alcançada"
  },
  Task_72806_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento em que tudo muda\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72807_Desc = {
    Text = "Magia de Bolota Alcançada"
  },
  Task_72807_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento em que tudo muda\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_72957_Desc = {
    Text = "Usar \"Atravessar a Dor\" para obter 3 vitórias"
  },
  Task_72958_Desc = {
    Text = "Usar \"Corpo Mutante Devorador\" para obter 1 vitória"
  },
  Task_72959_Desc = {
    Text = "Usar \"Fusão do Núcleo\" para obter 3 vitórias"
  },
  Task_72961_Desc = {
    Text = "Usar \"Magia de 35 mm\" para obter 1 vitória"
  },
  Task_72963_Desc = {
    Text = "Usar \"Mandamento da Rainha\" para obter 3 vitórias"
  },
  Task_72965_Desc = {
    Text = "Usar o \"Olho de um Milhão de Graças\" para obter 1 vitória"
  },
  Task_72968_Desc = {
    Text = "Use \"Emergir\" para conseguir 1 vitória"
  },
  Task_72973_Desc = {
    Text = "Use \"Lily\" para obter 1 vitória"
  },
  Task_72975_Desc = {
    Text = "Usar \"O Sangue e a Areia Rugem\" para obter 3 vitórias"
  },
  Task_72976_Desc = {
    Text = "Usar \"Coleção Preciosa\" para obter 3 vitórias"
  },
  Task_72977_Desc = {
    Text = "Usar \"Roda Oculta\" para obter 3 vitórias"
  },
  Task_72978_Desc = {
    Text = "Usar \"Informação é Vida\" para obter 3 vitórias"
  },
  Task_72980_Desc = {
    Text = "Use \"Liz\" para obter 1 vitória"
  },
  Task_72982_Desc = {
    Text = "Usar \"Transcender a Morte\" para obter 3 vitórias"
  },
  Task_72983_Desc = {
    Text = "Usar \"Olhar para Trás à Beira do Lago\" para obter 1 vitória"
  },
  Task_72986_Desc = {
    Text = "Usar \"Lâmina do Gigante\" para obter 1 vitória"
  },
  Task_72989_Desc = {
    Text = "Usar \"Ogier\" para obter 3 vitórias"
  },
  Task_72990_Desc = {
    Text = "Usar \"Canção de Ninar Devoradora\" para obter 1 vitória"
  },
  Task_72992_Desc = {
    Text = "Usar \"Ponto Crítico\" para obter uma vitória"
  },
  Task_72993_Desc = {
    Text = "Usar \"Carta ao Amigo\" para obter 1 vitória"
  },
  Task_72994_Desc = {
    Text = "Usar \"Efêmera Eternidade\" para obter 1 vitória"
  },
  Task_72995_Desc = {
    Text = "Usar \"Morte da Coralina\" para obter 1 vitória"
  },
  Task_72997_Desc = {
    Text = "Usar \"Aurita\" para obter 3 vitórias"
  },
  Task_72999_Desc = {
    Text = "Usar \"Vitória com Rosas\" para obter 3 vitórias"
  },
  Task_73001_Desc = {
    Text = "Usar \"Mimo\" para obter 1 vitória"
  },
  Task_73003_Desc = {
    Text = "Usar \"Olhar de Isalaru\" para obter 3 vitórias"
  },
  Task_73004_Desc = {
    Text = "Usar \"Báculo do Lorde\" para obter 1 vitória"
  },
  Task_73006_Desc = {
    Text = "Usar \"Sorte no Tempo\" para obter 3 vitórias"
  },
  Task_73007_Desc = {
    Text = "Usar \"Agripa\" para obter 3 vitórias"
  },
  Task_73009_Desc = {
    Text = "Usar \"Até que a Montanha de Neve Derreta\" para obter 1 vitória"
  },
  Task_73011_Desc = {
    Text = "Usar \"Barreira do Coração\" para obter 1 vitória"
  },
  Task_73012_Desc = {
    Text = "Usar \"Miryam\" para obter 3 vitórias"
  },
  Task_73014_Desc = {
    Text = "Usar \"Hamlin\" para obter uma vitória"
  },
  Task_73015_Desc = {
    Text = "Usar \"Sonho do Mar\" para obter 3 vitórias"
  },
  Task_73016_Desc = {
    Text = "Usar \"Delírio\" para obter 1 vitória"
  },
  Task_73018_Desc = {
    Text = "Usar \"Magia Feliz\" para obter 1 vitória"
  },
  Task_73019_Desc = {
    Text = "Usar \"Maturação\" para obter 1 vitória"
  },
  Task_73021_Desc = {
    Text = "Usar \"O Coração Inicial de Prata Pura\" para obter uma vitória"
  },
  Task_73022_Desc = {
    Text = "Conquiste 1 vitória usando a \"Boneca\""
  },
  Task_73025_Desc = {
    Text = "Usar \"Sussurro\" para obter 1 vitória"
  },
  Task_73026_Desc = {
    Text = "Use \"Ativação\" para obter 1 vitória"
  },
  Task_73028_Desc = {
    Text = "Usar \"Daffodil\" para obter uma vitória"
  },
  Task_73030_Desc = {
    Text = "Obtenha 3 vitórias usando o \"Winkell\""
  },
  Task_73033_Desc = {
    Text = "Usar \"Afundar no Carmesim\" para obter 1 vitória"
  },
  Task_73037_Desc = {
    Text = "Usar \"Dia de Romper as Correntes\" para obter 3 vitórias"
  },
  Task_73039_Desc = {
    Text = "Usar \"Noite de Inverno\" para obter 1 vitória"
  },
  Task_73041_Desc = {
    Text = "Usar \"Nascimento Oculto\" para obter 1 vitória"
  },
  Task_73044_Desc = {
    Text = "Usar \"Ryker\" para obter 3 vitórias"
  },
  Task_73045_Desc = {
    Text = "Conquiste 1 vitória usando \"Fusão·Dor\""
  },
  Task_73047_Desc = {
    Text = "Usar \"Fynt\" para obter 1 vitória"
  },
  Task_73048_Desc = {
    Text = "Usar \"Táias\" para obter 3 vitórias"
  },
  Task_73050_Desc = {
    Text = "Usar \"Aigis\" para obter 3 vitórias"
  },
  Task_73051_Desc = {
    Text = "Use \"Aurita\" para obter 1 vitória"
  },
  Task_73052_Desc = {
    Text = "Usar \"Sanga\" para obter 1 vitória"
  },
  Task_73053_Desc = {
    Text = "Use \"Murphy\" para obter 1 vitória"
  },
  Task_73054_Desc = {
    Text = "Usar \"Tawil\" para obter 3 vitórias"
  },
  Task_73055_Desc = {
    Text = "Usar a \"Boneca\" para obter 3 vitórias"
  },
  Task_73056_Desc = {
    Text = "Usar \"Salvador\" para obter 1 vitória"
  },
  Task_73057_Desc = {
    Text = "Usar \"A Única Semente\" para obter 3 vitórias"
  },
  Task_73059_Desc = {
    Text = "Usar \"Determinação do Bacalhau de Prata\" para obter 3 vitórias"
  },
  Task_73061_Desc = {
    Text = "Usar \"Corte e Dano\" para obter 3 vitórias"
  },
  Task_73063_Desc = {
    Text = "Usar \"Amamentação Misericordiosa\" para obter 1 vitória"
  },
  Task_73064_Desc = {
    Text = "Usar \"Punição\" para obter 3 vitórias"
  },
  Task_73066_Desc = {
    Text = "Usar \"Roleta do Destino\" para obter 3 vitórias"
  },
  Task_73067_Desc = {
    Text = "Usar \"Pandia\" para obter 1 vitória"
  },
  Task_73068_Desc = {
    Text = "Usar \"Toda Ela\" para obter uma vitória"
  },
  Task_73070_Desc = {
    Text = "Usar \"A Tirania do Gigante\" para obter 3 vitórias"
  },
  Task_73073_Desc = {
    Text = "Usar \"Ramona\" para obter 3 vitórias"
  },
  Task_73074_Desc = {
    Text = "Usar \"Rima do Poema\" para obter 1 vitória"
  },
  Task_73075_Desc = {
    Text = "Usar \"Descendente Pálido\" para obter 3 vitórias"
  },
  Task_73077_Desc = {
    Text = "Usar \"Wanda\" para obter 1 vitória"
  },
  Task_73081_Desc = {
    Text = "Usar \"A Força da Devoção\" para obter uma vitória"
  },
  Task_73082_Desc = {
    Text = "Usar \"Memória Espiral\" para obter 1 vitória"
  },
  Task_73083_Desc = {
    Text = "Usar \"Relógio do Tempo Reverso\" para obter 3 vitórias"
  },
  Task_73085_Desc = {
    Text = "Usar \"Horla\" para obter 1 vitória"
  },
  Task_73086_Desc = {
    Text = "Usar \"Momento de Reencontro\" para obter 1 vitória"
  },
  Task_73087_Desc = {
    Text = "Usar \"Banquete Silencioso\" para obter 3 vitórias"
  },
  Task_73088_Desc = {
    Text = "Usar \"Na Tempestade\" para obter 1 vitória"
  },
  Task_73089_Desc = {
    Text = "Conquiste 1 vitória usando a Lotan"
  },
  Task_73090_Desc = {
    Text = "Usar \"Banquete Sangrento\" para obter 1 vitória"
  },
  Task_73095_Desc = {
    Text = "Use \"Karen\" para obter 1 vitória"
  },
  Task_73097_Desc = {
    Text = "Usar \"Flutuar no Mar dos Desejos\" para obter 1 vitória"
  },
  Task_73098_Desc = {
    Text = "Use \"Casiah\" para obter 1 vitória"
  },
  Task_73099_Desc = {
    Text = "Usar \"Sonho de Verão\" para obter 1 vitória"
  },
  Task_73100_Desc = {
    Text = "Usar \"Sorel\" para obter 3 vitórias"
  },
  Task_73102_Desc = {
    Text = "Usar \"Hino do Rei Divino\" para obter 1 vitória"
  },
  Task_73105_Desc = {
    Text = "Usar \"Intercâmbio Desigual\" para obter 3 vitórias"
  },
  Task_73107_Desc = {
    Text = "Usar \"Coração do Cavaleiro\" para obter 1 vitória"
  },
  Task_73109_Desc = {
    Text = "Usar \"Maldiço\" para obter 3 vitórias"
  },
  Task_73110_Desc = {
    Text = "Usar \"Salvador\" e obter 3 vitórias"
  },
  Task_73111_Desc = {
    Text = "Usar \"Fera Celestial\" para obter 3 vitórias"
  },
  Task_73117_Desc = {
    Text = "Usar \"Abraço Corrosivo\" para obter 1 vitória"
  },
  Task_73118_Desc = {
    Text = "Usar o \"Tesouro de Aurita\" para obter uma vitória"
  },
  Task_73120_Desc = {
    Text = "Usar \"Fábula de Taotie\" para obter uma vitória"
  },
  Task_73122_Desc = {
    Text = "Usar \"Roda em Torno de Ramona\" para obter 3 vitórias"
  },
  Task_73123_Desc = {
    Text = "Usar \"Último Juramento\" para obter 1 vitória"
  },
  Task_73124_Desc = {
    Text = "Use \"Exílio\" para obter 3 vitórias"
  },
  Task_73126_Desc = {
    Text = "Usar \"Cuidado\" para obter 1 vitória"
  },
  Task_73128_Desc = {
    Text = "Use \"Ganância\" para obter 3 vitórias"
  },
  Task_73129_Desc = {
    Text = "Usar \"Caecus\" para obter 1 vitória"
  },
  Task_73130_Desc = {
    Text = "Usar o \"Portão da Verdade\" para obter 3 vitórias"
  },
  Task_73131_Desc = {
    Text = "Usar \"Nome da Rosa\" para obter 1 vitória"
  },
  Task_73134_Desc = {
    Text = "Usar \"Erica\" para obter 3 vitórias"
  },
  Task_73136_Desc = {
    Text = "Usar \"Dissecação da Morte\" para obter 3 vitórias"
  },
  Task_73138_Desc = {
    Text = "Usar \"Tynkt\" para obter 3 vitórias"
  },
  Task_73139_Desc = {
    Text = "Usar \"Efêmera Eternidade\" para obter 3 vitórias"
  },
  Task_73140_Desc = {
    Text = "Usar \"Dever do Cargo\" para obter 3 vitórias"
  },
  Task_73141_Desc = {
    Text = "Usar \"Iluminação\" para obter 1 vitória"
  },
  Task_73144_Desc = {
    Text = "Usar \"Lâmina do Gigante\" para obter 3 vitórias"
  },
  Task_73147_Desc = {
    Text = "Usar \"A Performance Incessante\" para obter 3 vitórias"
  },
  Task_73148_Desc = {
    Text = "Usar \"Sono sob a Geleira\" para obter 3 vitórias"
  },
  Task_73150_Desc = {
    Text = "Usar \"Lily\" para obter 3 vitórias"
  },
  Task_73151_Desc = {
    Text = "Usar \"Vitória da Rosa\" para obter 1 vitória"
  },
  Task_73152_Desc = {
    Text = "Usar \"Rosto Verdadeiro da Névoa Cinza\" para obter 3 vitórias"
  },
  Task_73153_Desc = {
    Text = "Use \"Tulu\" para obter 1 vitória"
  },
  Task_73154_Desc = {
    Text = "Use \"Esperança\" para obter 1 vitória"
  },
  Task_73156_Desc = {
    Text = "Usar \"Leigh\" para obter 3 vitórias"
  },
  Task_73157_Desc = {
    Text = "Usar \"Mimo\" para obter 3 vitórias"
  },
  Task_73161_Desc = {
    Text = "Usar \"Ninfia\" para obter 3 vitórias"
  },
  Task_73162_Desc = {
    Text = "Conquiste 3 vitórias usando \"Fúria\""
  },
  Task_73165_Desc = {
    Text = "Usar \"Terra Inexistente\" para obter uma vitória"
  },
  Task_73166_Desc = {
    Text = "Usar \"Fálos\" para obter 3 vitórias"
  },
  Task_73167_Desc = {
    Text = "Use \"Hilota\" para obter 1 vitória"
  },
  Task_73170_Desc = {
    Text = "Usar \"Tulu\" para obter 3 vitórias"
  },
  Task_73172_Desc = {
    Text = "Usar \"Sucção\" para obter 3 vitórias"
  },
  Task_73173_Desc = {
    Text = "Usar \"Vela do Leme\" para obter 1 vitória"
  },
  Task_73174_Desc = {
    Text = "Usar \"Momento de Reencontro\" para obter 3 vitórias"
  },
  Task_73176_Desc = {
    Text = "Usar \"Celeste\" para obter uma vitória"
  },
  Task_73177_Desc = {
    Text = "Usar \"Shan\" para obter 3 vitórias"
  },
  Task_73178_Desc = {
    Text = "Usar \"Intuição\" para obter 1 vitória"
  },
  Task_73180_Desc = {
    Text = "Usar \"Réquiem Eterno\" para obter 3 vitórias"
  },
  Task_73181_Desc = {
    Text = "Usar \"Cálculo Impossível\" para obter 3 vitórias"
  },
  Task_73182_Desc = {
    Text = "Use \"Agripa\" para obter uma vitória"
  },
  Task_73183_Desc = {
    Text = "Usar \"Canção Aprisionada\" para obter 3 vitórias"
  },
  Task_73185_Desc = {
    Text = "Usar \"Noite Eterna e Aurora\" para obter 3 vitórias"
  },
  Task_73186_Desc = {
    Text = "Usar \"Espírito de Foco\" para obter 1 vitória"
  },
  Task_73189_Desc = {
    Text = "Usar \"Boneco que Cai no Vazio\" para obter 3 vitórias"
  },
  Task_73192_Desc = {
    Text = "Usar \"Espreita na Escuridão\" para obter 1 vitória"
  },
  Task_73193_Desc = {
    Text = "Usar \"Síndrome de Memória\" para obter 1 vitória"
  },
  Task_73197_Desc = {
    Text = "Usar \"Mão do Esquecimento\" para obter 3 vitórias"
  },
  Task_73200_Desc = {
    Text = "Usar \"Mochila de Aventura\" para obter 1 vitória"
  },
  Task_73204_Desc = {
    Text = "Usar \"Cadeia de Sangue: Hilota\" para obter 3 vitórias"
  },
  Task_73206_Desc = {
    Text = "Usar \"Canção de Ninar Devoradora\" para obter 3 vitórias"
  },
  Task_73208_Desc = {
    Text = "Conquiste 3 vitórias usando \"Fusão·Dor\""
  },
  Task_73209_Desc = {
    Text = "Usar \"Morte da Coralina\" para obter 3 vitórias"
  },
  Task_73210_Desc = {
    Text = "Use \"Ogier\" para obter 1 vitória"
  },
  Task_73212_Desc = {
    Text = "Usar \"Amamentação da Compaixão\" para obter 3 vitórias"
  },
  Task_73213_Desc = {
    Text = "Usar \"Ponto Crítico\" para obter 3 vitórias"
  },
  Task_73214_Desc = {
    Text = "Usar \"Carta ao Amigo\" para obter 3 vitórias"
  },
  Task_73216_Desc = {
    Text = "Usar \"Afundar no Carmesim\" para obter 3 vitórias"
  },
  Task_73217_Desc = {
    Text = "Usar \"Corte e Dano\" para obter 1 vitória"
  },
  Task_73218_Desc = {
    Text = "Usar \"Verdadeira Forma da Névoa Cinza\" para obter uma vitória"
  },
  Task_73219_Desc = {
    Text = "Usar \"Voz na Mente\" para obter 3 vitórias"
  },
  Task_73220_Desc = {
    Text = "Usar \"Báculo do Lorde\" para obter 3 vitórias"
  },
  Task_73222_Desc = {
    Text = "Usar \"Mão do Esquecimento\" para obter 1 vitória"
  },
  Task_73223_Desc = {
    Text = "Usar \"Jenkin\" para obter 3 vitórias"
  },
  Task_73224_Desc = {
    Text = "Usar \"Miryam\" para obter 1 vitória"
  },
  Task_73225_Desc = {
    Text = "Usar \"Sorte no Tempo\" para obter uma vitória"
  },
  Task_73227_Desc = {
    Text = "Usar \"Caminho da Perdição\" para obter 1 vitória"
  },
  Task_73228_Desc = {
    Text = "Use \"Alva\" para obter uma vitória"
  },
  Task_73229_Desc = {
    Text = "Usar \"Tábua das Palavras Divinas\" para obter 1 vitória"
  },
  Task_73232_Desc = {
    Text = "Use \"Emergir\" para obter 3 vitórias"
  },
  Task_73233_Desc = {
    Text = "Usar \"Uuhashi\" para obter 3 vitórias"
  },
  Task_73235_Desc = {
    Text = "Usar \"Magia de 35 mm\" para obter 3 vitórias"
  },
  Task_73236_Desc = {
    Text = "Usar \"Presente da Decadência\" para obter 1 vitória"
  },
  Task_73237_Desc = {
    Text = "Use \"Ganância\" para obter 1 vitória"
  },
  Task_73241_Desc = {
    Text = "Usar \"Terra Inexistente\" para obter 3 vitórias"
  },
  Task_73243_Desc = {
    Text = "Usar \"Liz\" para obter 3 vitórias"
  },
  Task_73246_Desc = {
    Text = "Usar \"Roda Oculta\" para obter 1 vitória"
  },
  Task_73249_Desc = {
    Text = "Usar \"Voz na Mente\" para obter 1 vitória"
  },
  Task_73250_Desc = {
    Text = "Use \"24\" para obter 1 vitória"
  },
  Task_73253_Desc = {
    Text = "Usar \"Vontade de Ferro\" para obter 3 vitórias"
  },
  Task_73254_Desc = {
    Text = "Usar \"Corpo Mutante Devorador\" para obter 3 vitórias"
  },
  Task_73257_Desc = {
    Text = "Usar \"Táias\" para obter uma vitória"
  },
  Task_73259_Desc = {
    Text = "Usar \"Fynt\" para obter 3 vitórias"
  },
  Task_73260_Desc = {
    Text = "Usar \"Tawil\" para obter 1 vitória"
  },
  Task_73262_Desc = {
    Text = "Obtenha 1 vitória usando \"Aigis\""
  },
  Task_73266_Desc = {
    Text = "Usar \"Determinação do Bacalhau de Prata\" para obter uma vitória"
  },
  Task_73267_Desc = {
    Text = "Use \"Lotan\" para conquistar 3 vitórias"
  },
  Task_73268_Desc = {
    Text = "Usar \"A Única Semente\" para obter 1 vitória"
  },
  Task_73269_Desc = {
    Text = "Usar \"Punição\" para obter uma vitória"
  },
  Task_73270_Desc = {
    Text = "Usar \"Barbatana da Dor\" para obter 1 vitória"
  },
  Task_73271_Desc = {
    Text = "Usar \"Sonho de Verão\" para obter 3 vitórias"
  },
  Task_73278_Desc = {
    Text = "Usar \"A Tirania do Gigante\" para obter uma vitória"
  },
  Task_73279_Desc = {
    Text = "Use \"Erica\" para obter 1 vitória"
  },
  Task_73280_Desc = {
    Text = "Use \"Exílio\" para obter 1 vitória"
  },
  Task_73281_Desc = {
    Text = "Use \"Sonho do Mar\" para obter 1 vitória"
  },
  Task_73282_Desc = {
    Text = "Usar \"Até que a Montanha de Neve Derreta\" para obter 3 vitórias"
  },
  Task_73284_Desc = {
    Text = "Usar \"Roleta do Destino\" para obter 1 vitória"
  },
  Task_73285_Desc = {
    Text = "Usar \"Portão da Verdade\" para obter 1 vitória"
  },
  Task_73286_Desc = {
    Text = "Usar \"Ramona\" para obter uma vitória"
  },
  Task_73287_Desc = {
    Text = "Usar \"Pandia\" para obter 3 vitórias"
  },
  Task_73288_Desc = {
    Text = "Usar \"Nome da Rosa\" para obter 3 vitórias"
  },
  Task_73289_Desc = {
    Text = "Usar \"Toda Ela\" para obter 3 vitórias"
  },
  Task_73290_Desc = {
    Text = "Usar \"Wanda\" para obter 3 vitórias"
  },
  Task_73292_Desc = {
    Text = "Usar \"Rima do Poema\" para obter 3 vitórias"
  },
  Task_73293_Desc = {
    Text = "Usar \"Descendente Pálido\" para obter 1 vitória"
  },
  Task_73294_Desc = {
    Text = "Usar \"Tynkt\" para obter 1 vitória"
  },
  Task_73296_Desc = {
    Text = "Usar \"Fusão do Núcleo\" para obter uma vitória"
  },
  Task_73297_Desc = {
    Text = "Usar \"Milagre Divino\" para obter 1 vitória"
  },
  Task_73298_Desc = {
    Text = "Usar \"O Sangue e a Areia Rugem\" para obter 1 vitória"
  },
  Task_73299_Desc = {
    Text = "Usar \"Jenkins\" para obter 1 vitória"
  },
  Task_73302_Desc = {
    Text = "Usar \"Sussurro\" para obter 3 vitórias"
  },
  Task_73303_Desc = {
    Text = "Usar \"O Mandamento da Rainha\" para obter uma vitória"
  },
  Task_73305_Desc = {
    Text = "Usar \"Maturação\" para obter 3 vitórias"
  },
  Task_73306_Desc = {
    Text = "Usar \"Atravessar a Dor\" para obter uma vitória"
  },
  Task_73309_Desc = {
    Text = "Usar \"Banquete Silencioso\" para obter 1 vitória"
  },
  Task_73311_Desc = {
    Text = "Usar \"Caminho da Perdição\" para obter 3 vitórias"
  },
  Task_73312_Desc = {
    Text = "Usar \"Gólias\" para obter 3 vitórias"
  },
  Task_73313_Desc = {
    Text = "Usar \"Fábula do Taotie\" para obter 3 vitórias"
  },
  Task_73314_Desc = {
    Text = "Obtenha 1 vitória utilizando o \"Búzio\""
  },
  Task_73315_Desc = {
    Text = "Usar \"Olho de um Milhão de Graças\" para obter 3 vitórias"
  },
  Task_73316_Desc = {
    Text = "Use \"Daffodil\" para obter 3 vitórias"
  },
  Task_73317_Desc = {
    Text = "Usar \"Informação é Vida\" para obter 1 vitória"
  },
  Task_73318_Desc = {
    Text = "Use \"Ryker\" para obter 1 vitória"
  },
  Task_73321_Desc = {
    Text = "Usar \"Horla\" para obter 3 vitórias"
  },
  Task_73322_Desc = {
    Text = "Usar \"Coleção Preciosíssima\" para obter 1 vitória"
  },
  Task_73323_Desc = {
    Text = "Usar \"Náutilo\" para obter 3 vitórias"
  },
  Task_73324_Desc = {
    Text = "Usar \"Olhar para Trás à Beira do Lago\" para obter 3 vitórias"
  },
  Task_73325_Desc = {
    Text = "Usar \"Transcender a Morte\" para obter uma vitória"
  },
  Task_73326_Desc = {
    Text = "Usar \"Noite de Inverno\" para obter 3 vitórias"
  },
  Task_73327_Desc = {
    Text = "Usar \"Mochila de Aventura\" para obter 3 vitórias"
  },
  Task_73328_Desc = {
    Text = "Usar \"Gólias\" para obter 1 vitória"
  },
  Task_73330_Desc = {
    Text = "Usar \"Maldiço\" para obter 1 vitória"
  },
  Task_73333_Desc = {
    Text = "Usar \"Cálculo Impossível\" para obter uma vitória"
  },
  Task_73334_Desc = {
    Text = "Usar \"Fera Celestial\" para obter uma vitória"
  },
  Task_73335_Desc = {
    Text = "Usar \"Milagre Divino\" para obter 3 vitórias"
  },
  Task_73338_Desc = {
    Text = "Usar \"Boneco que Cai no Nada\" para obter 1 vitória"
  },
  Task_73341_Desc = {
    Text = "Usar \"Murphy\" para obter 3 vitórias"
  },
  Task_73343_Desc = {
    Text = "Usar \"Noite Eterna e Aurora\" para obter 1 vitória"
  },
  Task_73345_Desc = {
    Text = "Usar \"Olhar de Isalaru\" para obter uma vitória"
  },
  Task_73346_Desc = {
    Text = "Usar \"Espírito de Foco\" para obter 3 vitórias"
  },
  Task_73349_Desc = {
    Text = "Usar \"Abraço Corrosivo\" para obter 3 vitórias"
  },
  Task_73352_Desc = {
    Text = "Usar \"Espreita na Escuridão\" para obter 3 vitórias"
  },
  Task_73353_Desc = {
    Text = "Usar \"Cuidado\" para obter 3 vitórias"
  },
  Task_73354_Desc = {
    Text = "Usar \"Náutilo\" para obter 1 vitória"
  },
  Task_73355_Desc = {
    Text = "Usar \"Roda em Torno de Ramona\" para obter 1 vitória"
  },
  Task_73356_Desc = {
    Text = "Usar \"Tesouro de Aurita\" para obter 3 vitórias"
  },
  Task_73357_Desc = {
    Text = "Usar \"Último Juramento\" para obter 3 vitórias"
  },
  Task_73359_Desc = {
    Text = "Usar \"Caecus\" para obter 3 vitórias"
  },
  Task_73360_Desc = {
    Text = "Usar \"Dissecação da Morte\" para obter 1 vitória"
  },
  Task_73362_Desc = {
    Text = "Usar \"Show de Magia Feliz\" para obter 3 vitórias"
  },
  Task_73363_Desc = {
    Text = "Usar \"Ninfia\" para obter uma vitória"
  },
  Task_73366_Desc = {
    Text = "Usar \"Relógio do Tempo Reverso\" para obter 1 vitória"
  },
  Task_73369_Desc = {
    Text = "Usar \"Delírio\" para obter 3 vitórias"
  },
  Task_73370_Desc = {
    Text = "Usar \"Hamlin\" para obter 3 vitórias"
  },
  Task_73372_Desc = {
    Text = "Usar \"O Coração Inicial de Prata Pura\" para obter 3 vitórias"
  },
  Task_73374_Desc = {
    Text = "Usar \"Karen\" para obter 3 vitórias"
  },
  Task_73377_Desc = {
    Text = "Usar \"Intercâmbio Desigual\" para obter 1 vitória"
  },
  Task_73379_Desc = {
    Text = "Usar \"Sorel\" para obter uma vitória"
  },
  Task_73380_Desc = {
    Text = "Usar \"Casiah\" para obter 3 vitórias"
  },
  Task_73382_Desc = {
    Text = "Usar \"Dia do Rompimento das Correntes\" para obter 1 vitória"
  },
  Task_73387_Desc = {
    Text = "Usar \"Nascimento Oculto\" para obter 3 vitórias"
  },
  Task_73388_Desc = {
    Text = "Usar \"Barreira do Coração\" para obter 3 vitórias"
  },
  Task_73390_Desc = {
    Text = "Usar \"Barbatana da Dor\" para obter 3 vitórias"
  },
  Task_73392_Desc = {
    Text = "Usar \"Uuhashi\" para obter 1 vitória"
  },
  Task_73394_Desc = {
    Text = "Usar \"Poder Devoto\" para obter 3 vitórias"
  },
  Task_73395_Desc = {
    Text = "Usar \"Cadeia de Sangue: Hilota\" para obter 1 vitória"
  },
  Task_73396_Desc = {
    Text = "Usar \"Tábua das Palavras Divinas\" para obter 3 vitórias"
  },
  Task_73400_Desc = {
    Text = "Usar \"Réquiem Eterno\" para obter 1 vitória"
  },
  Task_73404_Desc = {
    Text = "Use \"Homem no Espelho\" para obter 1 vitória"
  },
  Task_73405_Desc = {
    Text = "Usar \"Na Tempestade\" para obter 3 vitórias"
  },
  Task_73407_Desc = {
    Text = "Usar \"Presente da Decadência\" para obter 3 vitórias"
  },
  Task_73409_Desc = {
    Text = "Usar \"Celeste\" para obter 3 vitórias"
  },
  Task_73410_Desc = {
    Text = "Usar \"Intuição\" para obter 3 vitórias"
  },
  Task_73413_Desc = {
    Text = "Usar \"Canção Aprisionada\" para obter uma vitória"
  },
  Task_73417_Desc = {
    Text = "Usar \"Síndrome de Memória\" para obter 3 vitórias"
  },
  Task_73418_Desc = {
    Text = "Usar \"Homem no Espelho\" para conseguir 3 vitórias"
  },
  Task_73422_Desc = {
    Text = "Use \"24\" para obter 3 vitórias"
  },
  Task_73425_Desc = {
    Text = "Usar \"Vontade de Ferro\" para obter 1 vitória"
  },
  Task_73426_Desc = {
    Text = "Usar \"Alva\" para obter 3 vitórias"
  },
  Task_73427_Desc = {
    Text = "Usar \"Fúria\" para obter 1 vitória"
  },
  Task_73430_Desc = {
    Text = "Use \"Ativação\" para obter 3 vitórias"
  },
  Task_73431_Desc = {
    Text = "Usar \"A Performance Incessante\" para obter 1 vitória"
  },
  Task_73432_Desc = {
    Text = "Usar \"Dever do Cargo\" para obter 1 vitória"
  },
  Task_73433_Desc = {
    Text = "Usar \"Mingwu\" para obter 3 vitórias"
  },
  Task_73435_Desc = {
    Text = "Usar \"Memória Espiral\" para obter 3 vitórias"
  },
  Task_73437_Desc = {
    Text = "Use \"Esperança\" para obter 3 vitórias"
  },
  Task_73440_Desc = {
    Text = "Usar \"Sono sob a Geleira\" para obter 1 vitória"
  },
  Task_73442_Desc = {
    Text = "Usar \"Banquete Sangrento\" para obter 3 vitórias"
  },
  Task_73444_Desc = {
    Text = "Usar \"Flutuar no Mar dos Desejos\" para obter 3 vitórias"
  },
  Task_73445_Desc = {
    Text = "Use \"Leigh\" para obter 1 vitória"
  },
  Task_73451_Desc = {
    Text = "Usar \"Hilota\" para obter 3 vitórias"
  },
  Task_73453_Desc = {
    Text = "Usar \"Vela do Leme\" para obter 3 vitórias"
  },
  Task_73456_Desc = {
    Text = "Usar \"Falo\" para obter 1 vitória"
  },
  Task_73457_Desc = {
    Text = "Usar \"Coração do Cavaleiro\" para obter 3 vitórias"
  },
  Task_73459_Desc = {
    Text = "Usar \"Hino do Rei Divino\" para obter 3 vitórias"
  },
  Task_73462_Desc = {
    Text = "Use \"Sucção\" para obter 1 vitória"
  },
  Task_73584_Desc = {
    Text = "Complete 10 vitórias nesta temporada"
  },
  Task_73584_Name = {
    Text = "10 vitórias"
  },
  Task_73585_Desc = {
    Text = "Complete 1 vitória nesta temporada"
  },
  Task_73585_Name = {Text = "1 vitória"},
  Task_73586_Desc = {
    Text = "Complete 6 vitórias nesta temporada"
  },
  Task_73586_Name = {
    Text = "6 vitórias"
  },
  Task_73587_Desc = {
    Text = "Complete 3 vitórias nesta temporada"
  },
  Task_73587_Name = {
    Text = "3 vitórias"
  },
  Task_73588_Desc = {
    Text = "Bolota mágica alcançada"
  },
  Task_73588_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento de reverter todas as coisas\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_73589_Desc = {
    Text = "Bolota mágica alcançada"
  },
  Task_73589_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento de reverter todas as coisas\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_73590_Desc = {
    Text = "Bolota mágica alcançada"
  },
  Task_73590_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento de reverter todas as coisas\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_73591_Desc = {
    Text = "Bolota mágica alcançada"
  },
  Task_73591_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento de reverter todas as coisas\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_73592_Desc = {
    Text = "Bolota mágica alcançada"
  },
  Task_73592_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento de reverter todas as coisas\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_73593_Desc = {
    Text = "Bolota mágica alcançada"
  },
  Task_73593_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento de reverter todas as coisas\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_73594_Desc = {
    Text = "Bolota mágica alcançada"
  },
  Task_73594_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento de reverter todas as coisas\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_73595_Desc = {
    Text = "Bolota mágica alcançada"
  },
  Task_73595_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento de reverter todas as coisas\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_73596_Desc = {
    Text = "Bolota mágica alcançada"
  },
  Task_73596_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento de reverter todas as coisas\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_73597_Desc = {
    Text = "Bolota mágica alcançada"
  },
  Task_73597_UnlockCondDesc = {
    Text = "Desbloqueado após concluir \"Reverter o turno: O momento de reverter todas as coisas\". Deseja ir para \"Reverter o turno\"?"
  },
  Task_73672_Desc = {
    Text = "Obtenha a Dora Primordial ativando 2"
  },
  Task_73672_Name = {
    Text = "Obtenha a Dora Primordial ao ativar 2"
  },
  Task_73672_UnlockCondDesc = {
    Text = "Atividade @despertador gênesis Dora pacote de iluminação 1 Atividade"
  },
  Task_73673_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_73674_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_73676_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_73677_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_73679_Desc = {
    Text = "Obtenha a Dora Primordial ao ativar o nível 6"
  },
  Task_73679_Name = {
    Text = "Obtenha a Dora Primordial ativando 6"
  },
  Task_73679_UnlockCondDesc = {
    Text = "Atividade @despertador gênesis Dora pacote de iluminação 2 Atividade"
  },
  Task_73686_Desc = {
    Text = "Fusão · A taxa de afinidade de Daphodala atingiu o nível 10"
  },
  Task_73880_Desc = {
    Text = "Siga Fusão - Boneca para confirmar a \"resposta\""
  },
  Task_73880_Name = {Text = "Alvo"},
  Task_73881_Desc = {
    Text = "Suprimir Sarah durante seu processo de alienação"
  },
  Task_73881_Name = {Text = "Alvo"},
  Task_73882_Desc = {
    Text = "Derrotar a Fusão-Boneca B-68"
  },
  Task_73882_Name = {Text = "Alvo"},
  Task_73883_Desc = {
    Text = "Explore o mundo dimensional diante de você"
  },
  Task_73883_Name = {Text = "Alvo"},
  Task_73884_Desc = {
    Text = "Faça o Jenkins ficar em silêncio"
  },
  Task_73884_Name = {Text = "Alvo"},
  Task_73885_Desc = {
    Text = "Restrição Derretido·Boneca"
  },
  Task_73885_Name = {Text = "Alvo"},
  Task_73886_Desc = {
    Text = "Guarda da Torre do Sino"
  },
  Task_73886_Name = {Text = "Alvo"},
  Task_73887_Desc = {
    Text = "Limpe os mutantes do corredor do asilo"
  },
  Task_73887_Name = {Text = "Alvo"},
  Task_73888_Desc = {
    Text = "Resgatado de Juliette"
  },
  Task_73888_Name = {Text = "Alvo"},
  Task_73889_Desc = {
    Text = "Abra um caminho para a Igreja de Benções Eternas do Pai"
  },
  Task_73889_Name = {Text = "Alvo"},
  Task_74202_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_74203_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_74204_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_74205_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_74206_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_74207_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_74208_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_74210_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_74211_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_74212_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_74222_Desc = {
    Text = "Completar a consciência do errante \"Dia da Coroação\""
  },
  Task_74222_Name = {
    Text = "Realeza Eterna"
  },
  Task_74223_Desc = {
    Text = "Concluir o evento de investigação \"Retorno à Cidade da Névoa\" em dificuldade difícil"
  },
  Task_74223_Name = {
    Text = "Não se perca na noite cinzenta·Difícil"
  },
  Task_74224_Desc = {
    Text = "Ressoe 10 vezes no evento de investigação \"@1@2\""
  },
  Task_74224_Desc2 = {
    Text = "Resoou 10 vezes no evento de investigação \"Retorno à Cidade da Névoa\""
  },
  Task_74224_Name2 = {
    Text = "Eco do vazio IV"
  },
  Task_74225_Desc = {
    Text = "Concluir o evento de investigação\"@1@2\""
  },
  Task_74225_Desc2 = {
    Text = "Concluir o evento de investigação\"Retorno à Cidade da Névoa\""
  },
  Task_74225_Name2 = {
    Text = "Não se perca na noite cinzenta"
  },
  Task_74226_Desc = {
    Text = "Ressoe 3 vezes no evento de investigação \"@1@2\""
  },
  Task_74226_Desc2 = {
    Text = "Ressoe 3 vezes no evento de investigação \"Retorno à Cidade da Névoa\""
  },
  Task_74226_Name2 = {
    Text = "Eco do vazio"
  },
  Task_74227_Desc = {
    Text = "Ressoe 6 vezes no evento de investigação \"@1@2\""
  },
  Task_74227_Desc2 = {
    Text = "Ressoe 6 vezes no evento de investigação \"Retorno à Cidade da Névoa\""
  },
  Task_74227_Name2 = {
    Text = "Eco do vazio II"
  },
  Task_74228_Desc = {
    Text = "Ressoe 8 vezes no evento de investigação \"@1@2\""
  },
  Task_74228_Desc2 = {
    Text = "Resoou 8 vezes no evento de investigação \"Retorno à Cidade da Névoa\""
  },
  Task_74228_Name2 = {
    Text = "Eco do vazio III"
  },
  Task_74235_Desc = {
    Text = "Encontre Liz"
  },
  Task_74235_Name = {Text = "Alvo"},
  Task_74295_Desc = {
    Text = "Conclua O errante \"Paixão de volta à poeira\""
  },
  Task_74295_Name = {
    Text = "Dança da Chama Azul"
  },
  Task_74296_Desc = {
    Text = "Conclua o desafio \"Paixão de volta à poeira\" na dificuldade difícil"
  },
  Task_74296_Name = {
    Text = "Dança da Chama Azul·Difícil"
  },
  Task_74332_Name = {
    Text = "Reverter o fim da atividade do turno"
  },
  Task_74333_Desc = {
    Text = "Finalizar o Capítulo 2 da história \"Reverter o Turno\""
  },
  Task_74333_UnlockCondDesc = {
    Text = "Desbloqueado após receber\"Turno ímpar: Pontuação atingir 1200\""
  },
  Task_74334_Desc = {
    Text = "Finalizar o prólogo da história \"Reverter o turno\""
  },
  Task_74335_Desc = {
    Text = "Finalizar o capítulo 3 da história \"Reverter o turno\""
  },
  Task_74335_UnlockCondDesc = {
    Text = "Desbloqueado após receber\"Turno Ímpar: Pontuação de 2400\""
  },
  Task_74342_Desc = {
    Text = "Jogue 25 cartas com um personagem do tipo Guardião"
  },
  Task_74343_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 25 cartas"
  },
  Task_74344_Desc = {
    Text = "Use um personagem abençoado para jogar 25 cartas"
  },
  Task_74345_Desc = {
    Text = "Use um personagem de sabedoria para jogar 25 cartas"
  },
  Task_74346_Desc = {
    Text = "Jogue 25 cartas com um personagem da classe Luta"
  },
  Task_74375_Desc = {
    Text = "Jogue 1750 cartas com um personagem da classe Luta"
  },
  Task_74376_Desc = {
    Text = "Use um personagem abençoado para jogar 400 cartas"
  },
  Task_74377_Desc = {
    Text = "Jogue 1225 cartas com personagens da classe Intelecto"
  },
  Task_74378_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 1.125 cartas"
  },
  Task_74379_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 775 cartas"
  },
  Task_74380_Desc = {
    Text = "Use um personagem abençoado para jogar 1775 cartas"
  },
  Task_74381_Desc = {
    Text = "Jogue 775 cartas com um personagem da classe Luta"
  },
  Task_74382_Desc = {
    Text = "Jogue 700 cartas com personagens da classe Intellect"
  },
  Task_74383_Desc = {
    Text = "Jogue 1875 cartas com um personagem do tipo Guardião"
  },
  Task_74384_Desc = {
    Text = "Use um personagem abençoado para jogar 825 cartas"
  },
  Task_74385_Desc = {
    Text = "Jogue 1800 cartas com um personagem da classe de Combate"
  },
  Task_74386_Desc = {
    Text = "Jogue 1200 cartas com um personagem da classe Combate"
  },
  Task_74387_Desc = {
    Text = "Use um personagem abençoado para jogar 775 cartas"
  },
  Task_74388_Desc = {
    Text = "Jogue 525 cartas com personagens da classe Intellect"
  },
  Task_74389_Desc = {
    Text = "Jogue 1600 cartas com personagens da classe Intelecto"
  },
  Task_74390_Desc = {
    Text = "Use um personagem abençoado para jogar 675 cartas"
  },
  Task_74391_Desc = {
    Text = "Jogue 1975 cartas com um personagem da classe Combate"
  },
  Task_74392_Desc = {
    Text = "Jogue 1525 cartas com um personagem do tipo Guardião"
  },
  Task_74393_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 1.325 cartas"
  },
  Task_74394_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 1.550 cartas"
  },
  Task_74395_Desc = {
    Text = "Use um personagem abençoado para jogar 1125 cartas"
  },
  Task_74396_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 125 cartas"
  },
  Task_74397_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 1.600 cartas"
  },
  Task_74398_Desc = {
    Text = "Use um personagem abençoado para jogar 650 cartas"
  },
  Task_74399_Desc = {
    Text = "Use um personagem do tipo Estrela da Morte para jogar 325 cartas"
  },
  Task_74400_Desc = {
    Text = "Use um personagem abençoado para jogar 1325 cartas"
  },
  Task_74401_Desc = {
    Text = "Use um personagem abençoado para jogar 150 cartas"
  },
  Task_74402_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 50 cartas"
  },
  Task_74403_Desc = {
    Text = "Use um personagem abençoado para jogar 2000 cartas"
  },
  Task_74404_Desc = {
    Text = "Jogue 850 cartas com um personagem da classe Luta"
  },
  Task_74405_Desc = {
    Text = "Use um personagem abençoado para jogar 1150 cartas"
  },
  Task_74406_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 150 cartas"
  },
  Task_74407_Desc = {
    Text = "Jogue 550 cartas com um personagem do tipo Guardião"
  },
  Task_74408_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 800 cartas"
  },
  Task_74409_Desc = {
    Text = "Use um personagem da classe Luta para jogar 100 cartas"
  },
  Task_74410_Desc = {
    Text = "Jogue 1600 cartas com um personagem do tipo Guardião"
  },
  Task_74411_Desc = {
    Text = "Jogue 1300 cartas com personagens da classe Intelecto"
  },
  Task_74412_Desc = {
    Text = "Use um personagem abençoado para jogar 1850 cartas"
  },
  Task_74413_Desc = {
    Text = "Jogue 1525 cartas com personagens da classe Intellect"
  },
  Task_74414_Desc = {
    Text = "Jogue 1425 cartas com um personagem do tipo Guardião"
  },
  Task_74415_Desc = {
    Text = "Jogue 1275 cartas com um personagem do tipo Guardião"
  },
  Task_74416_Desc = {
    Text = "Jogue 925 cartas com um personagem da classe Intellect"
  },
  Task_74417_Desc = {
    Text = "Jogue 800 cartas com um personagem do tipo Guardião"
  },
  Task_74418_Desc = {
    Text = "Jogue 1625 cartas com personagens da classe Intelecto"
  },
  Task_74419_Desc = {
    Text = "Jogue 1775 cartas com personagens da classe Intellect"
  },
  Task_74420_Desc = {
    Text = "Use um personagem abençoado para jogar 1.100 cartas"
  },
  Task_74421_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 100 cartas"
  },
  Task_74422_Desc = {
    Text = "Jogue 1750 cartas com personagens da classe Intelecto"
  },
  Task_74423_Desc = {
    Text = "Jogue 1125 cartas com personagens da classe Intellect"
  },
  Task_74424_Desc = {
    Text = "Jogue 750 cartas com personagens da classe Intellect"
  },
  Task_74425_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 1.725 cartas"
  },
  Task_74426_Desc = {
    Text = "Jogue 1150 cartas com um personagem da classe Luta"
  },
  Task_74427_Desc = {
    Text = "Use um personagem da classe Sabedoria para jogar 175 cartas"
  },
  Task_74428_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 1.625 cartas"
  },
  Task_74429_Desc = {
    Text = "Use um personagem abençoado para jogar 425 cartas"
  },
  Task_74430_Desc = {
    Text = "Jogue 1700 cartas com personagens da classe Intelecto"
  },
  Task_74431_Desc = {
    Text = "Jogue 1325 cartas com um personagem da classe Luta"
  },
  Task_74432_Desc = {
    Text = "Use um personagem abençoado para jogar 1225 cartas"
  },
  Task_74433_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 225 cartas"
  },
  Task_74434_Desc = {
    Text = "Jogue 1875 cartas com um personagem da classe Combate"
  },
  Task_74435_Desc = {
    Text = "Jogue 725 cartas com um personagem da classe Intellect"
  },
  Task_74436_Desc = {
    Text = "Jogue 325 cartas com um personagem de Intellect"
  },
  Task_74437_Desc = {
    Text = "Jogue 1350 cartas com personagens da classe Intellect"
  },
  Task_74438_Desc = {
    Text = "Jogue 1725 cartas com um personagem do tipo Guardião"
  },
  Task_74439_Desc = {
    Text = "Jogue 1375 cartas com um personagem da classe Combate"
  },
  Task_74440_Desc = {
    Text = "Jogue 925 cartas com um personagem do tipo Guardião"
  },
  Task_74441_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 1.950 cartas"
  },
  Task_74442_Desc = {
    Text = "Jogue 450 cartas com um personagem da classe Luta"
  },
  Task_74443_Desc = {
    Text = "Jogue 175 cartas com um personagem do tipo Guardião"
  },
  Task_74444_Desc = {
    Text = "Jogue 1100 cartas com um personagem do tipo Guardião"
  },
  Task_74445_Desc = {
    Text = "Jogue 450 cartas com um personagem do tipo Guardião"
  },
  Task_74446_Desc = {
    Text = "Jogue 1225 cartas com um personagem da classe Combate"
  },
  Task_74447_Desc = {
    Text = "Jogue 1475 cartas com personagens da classe Intelecto"
  },
  Task_74448_Desc = {
    Text = "Jogue 1250 cartas com um personagem do tipo Guardião"
  },
  Task_74449_Desc = {
    Text = "Use um personagem da classe Intellect para jogar 100 cartas"
  },
  Task_74450_Desc = {
    Text = "Jogue 975 cartas com um personagem da classe de Combate"
  },
  Task_74451_Desc = {
    Text = "Use um personagem abençoado para jogar 800 cartas"
  },
  Task_74452_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 1.875 cartas"
  },
  Task_74453_Desc = {
    Text = "Jogue 900 cartas com um personagem da classe Luta"
  },
  Task_74454_Desc = {
    Text = "Jogue 1950 cartas com um personagem do tipo Guardião"
  },
  Task_74455_Desc = {
    Text = "Jogue 1000 cartas com um personagem do tipo Guardião"
  },
  Task_74456_Desc = {
    Text = "Jogue 1925 cartas com um personagem da classe Combate"
  },
  Task_74457_Desc = {
    Text = "Jogue 1825 cartas com personagens da classe Intelecto"
  },
  Task_74458_Desc = {
    Text = "Jogue 1725 cartas com um personagem da classe Luta"
  },
  Task_74459_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 1.500 cartas"
  },
  Task_74460_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 1.375 cartas"
  },
  Task_74461_Desc = {
    Text = "Jogue 350 cartas com um personagem do tipo Guardião"
  },
  Task_74462_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 1.975 cartas"
  },
  Task_74463_Desc = {
    Text = "Jogue 625 cartas com um personagem do tipo Guardião"
  },
  Task_74464_Desc = {
    Text = "Jogue 500 cartas com um personagem do tipo Guardião"
  },
  Task_74465_Desc = {
    Text = "Jogue 1200 cartas com personagens da classe Inteligência"
  },
  Task_74466_Desc = {
    Text = "Use um personagem da classe Intellect para jogar 775 cartas"
  },
  Task_74467_Desc = {
    Text = "Jogue 975 cartas com personagens da classe Intelecto"
  },
  Task_74468_Desc = {
    Text = "Jogue 1550 cartas com personagens da classe Intelecto"
  },
  Task_74469_Desc = {
    Text = "Jogue 2000 cartas com personagens da classe Intellect"
  },
  Task_74470_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 1.050 cartas"
  },
  Task_74471_Desc = {
    Text = "Jogue 1700 cartas com um personagem do tipo Guardião"
  },
  Task_74472_Desc = {
    Text = "Jogue 1500 cartas com um personagem da classe Combate"
  },
  Task_74473_Desc = {
    Text = "Use um personagem abençoado para jogar 75 cartas"
  },
  Task_74474_Desc = {
    Text = "Use um personagem abençoado para jogar 550 cartas"
  },
  Task_74475_Desc = {
    Text = "Use um personagem da classe Intellect para jogar 150 cartas"
  },
  Task_74476_Desc = {
    Text = "Jogue 1575 cartas com um personagem da classe Luta"
  },
  Task_74477_Desc = {
    Text = "Use um personagem de sabedoria para jogar 425 cartas"
  },
  Task_74478_Desc = {
    Text = "Jogue 950 cartas com um personagem do tipo Guardião"
  },
  Task_74479_Desc = {
    Text = "Jogue 700 cartas com um personagem do tipo Guardião"
  },
  Task_74480_Desc = {
    Text = "Jogue 1175 cartas com um personagem da classe Combate"
  },
  Task_74481_Desc = {
    Text = "Jogue 700 cartas com um personagem da classe Luta"
  },
  Task_74482_Desc = {
    Text = "Use um personagem abençoado para jogar 1275 cartas"
  },
  Task_74483_Desc = {
    Text = "Jogue 625 cartas com um personagem da classe Intellect"
  },
  Task_74484_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 275 cartas"
  },
  Task_74485_Desc = {
    Text = "Jogue 1575 cartas com um personagem do tipo Guardião"
  },
  Task_74486_Desc = {
    Text = "Jogue 1400 cartas com um personagem do tipo Guardião"
  },
  Task_74487_Desc = {
    Text = "Jogue 1675 cartas com um personagem da classe Luta"
  },
  Task_74488_Desc = {
    Text = "Jogue 1075 cartas com personagens da classe Intelecto"
  },
  Task_74489_Desc = {
    Text = "Jogue 325 cartas com um personagem do tipo Guardião"
  },
  Task_74490_Desc = {
    Text = "Use um personagem abençoado para jogar 1025 cartas"
  },
  Task_74491_Desc = {
    Text = "Jogue 1025 cartas com personagens da classe Intelecto"
  },
  Task_74492_Desc = {
    Text = "Use um personagem de Sabedoria para jogar 1050 cartas"
  },
  Task_74493_Desc = {
    Text = "Jogue 600 cartas com um personagem do tipo Guardião"
  },
  Task_74494_Desc = {
    Text = "Jogue 1900 cartas com personagens da classe Intellect"
  },
  Task_74495_Desc = {
    Text = "Jogue 125 cartas com um personagem do tipo Guardião"
  },
  Task_74496_Desc = {
    Text = "Jogue 200 cartas com um personagem da classe Intellect"
  },
  Task_74497_Desc = {
    Text = "Use um personagem abençoado para jogar 1575 cartas"
  },
  Task_74498_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 575 cartas"
  },
  Task_74499_Desc = {
    Text = "Jogue 800 cartas com um personagem da classe Luta"
  },
  Task_74500_Desc = {
    Text = "Jogue 1275 cartas com personagens da classe Intelecto"
  },
  Task_74501_Desc = {
    Text = "Jogue 1625 cartas com um personagem do tipo Guardião"
  },
  Task_74502_Desc = {
    Text = "Use um personagem abençoado para jogar 1900 cartas"
  },
  Task_74503_Desc = {
    Text = "Jogue 1100 cartas com um personagem da classe Combate"
  },
  Task_74504_Desc = {
    Text = "Jogue 150 cartas com um personagem da classe Luta"
  },
  Task_74505_Desc = {
    Text = "Use um personagem abençoado para jogar 50 cartas"
  },
  Task_74506_Desc = {
    Text = "Jogue 1025 cartas com um personagem da classe de Combate"
  },
  Task_74507_Desc = {
    Text = "Jogue 1900 cartas com um personagem da classe Luta"
  },
  Task_74508_Desc = {
    Text = "Jogue 675 cartas com um personagem da classe Luta"
  },
  Task_74509_Desc = {
    Text = "Jogue 1925 cartas com um personagem do tipo Guardião"
  },
  Task_74510_Desc = {
    Text = "Jogue 1850 cartas com personagens da classe Intelecto"
  },
  Task_74511_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 1.250 cartas"
  },
  Task_74512_Desc = {
    Text = "Jogue 1950 cartas com um personagem da classe Luta"
  },
  Task_74513_Desc = {
    Text = "Jogue 550 cartas com um personagem da classe de combate"
  },
  Task_74514_Desc = {
    Text = "Jogue 250 cartas com um personagem da classe Luta"
  },
  Task_74515_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 1.525 cartas"
  },
  Task_74516_Desc = {
    Text = "Jogue 75 cartas com um personagem do tipo Guardião"
  },
  Task_74517_Desc = {
    Text = "Jogue 1150 cartas com personagens da classe Intelecto"
  },
  Task_74518_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 825 cartas"
  },
  Task_74519_Desc = {
    Text = "Jogue 50 cartas com um personagem do tipo Guardião"
  },
  Task_74520_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 1.200 cartas"
  },
  Task_74521_Desc = {
    Text = "Jogue 1600 cartas com um personagem da classe Combate"
  },
  Task_74522_Desc = {
    Text = "Jogue 1125 cartas com um personagem da classe Luta"
  },
  Task_74523_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 1.425 cartas"
  },
  Task_74524_Desc = {
    Text = "Jogue 225 cartas com um personagem da classe de Combate"
  },
  Task_74525_Desc = {
    Text = "Jogue 375 cartas com um personagem da classe Intellect"
  },
  Task_74526_Desc = {
    Text = "Jogue 1475 cartas com um personagem do tipo Guardião"
  },
  Task_74527_Desc = {
    Text = "Jogue 100 cartas com um personagem do tipo Guardião"
  },
  Task_74528_Desc = {
    Text = "Jogue 375 cartas com um personagem da classe Luta"
  },
  Task_74529_Desc = {
    Text = "Jogue 1850 cartas com um personagem do tipo Guardião"
  },
  Task_74530_Desc = {
    Text = "Jogue 350 cartas com um personagem da classe Luta"
  },
  Task_74531_Desc = {
    Text = "Use um personagem abençoado para jogar 1.675 cartas"
  },
  Task_74532_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 675 cartas"
  },
  Task_74533_Desc = {
    Text = "Jogue 1650 cartas com personagens da classe Intelecto"
  },
  Task_74534_Desc = {
    Text = "Use um personagem de sabedoria para jogar 75 cartas"
  },
  Task_74535_Desc = {
    Text = "Jogue 50 cartas com um personagem da classe Luta"
  },
  Task_74536_Desc = {
    Text = "Jogue 875 cartas com um personagem da classe Luta"
  },
  Task_74537_Desc = {
    Text = "Jogue 1650 cartas com um personagem do tipo Guardião"
  },
  Task_74538_Desc = {
    Text = "Use um personagem abençoado para jogar 250 cartas"
  },
  Task_74539_Desc = {
    Text = "Use um personagem abençoado para jogar 100 cartas"
  },
  Task_74540_Desc = {
    Text = "Use um personagem abençoado para jogar 1075 cartas"
  },
  Task_74541_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 1.750 cartas"
  },
  Task_74542_Desc = {
    Text = "Jogue 750 cartas com um personagem da classe de Luta"
  },
  Task_74543_Desc = {
    Text = "Jogue 550 cartas com um personagem da classe Intellect"
  },
  Task_74544_Desc = {
    Text = "Jogue 1450 cartas com um personagem da classe Combate"
  },
  Task_74545_Desc = {
    Text = "Jogue 725 cartas com um personagem da classe Luta"
  },
  Task_74546_Desc = {
    Text = "Use um personagem da classe Intellect para jogar 600 cartas"
  },
  Task_74547_Desc = {
    Text = "Use um personagem abençoado para jogar 700 cartas"
  },
  Task_74548_Desc = {
    Text = "Jogue 1550 cartas com um personagem do tipo Guardião"
  },
  Task_74549_Desc = {
    Text = "Use um personagem abençoado para jogar 850 cartas"
  },
  Task_74550_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 1.450 cartas"
  },
  Task_74551_Desc = {
    Text = "Jogue 1625 cartas com um personagem da classe Combate"
  },
  Task_74552_Desc = {
    Text = "Jogue 200 cartas com um personagem da classe Luta"
  },
  Task_74553_Desc = {
    Text = "Use um personagem abençoado para jogar 1525 cartas"
  },
  Task_74554_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 525 cartas"
  },
  Task_74555_Desc = {
    Text = "Use um personagem abençoado para jogar 325 cartas"
  },
  Task_74556_Desc = {
    Text = "Jogue 1525 cartas com um personagem da classe Combate"
  },
  Task_74557_Desc = {
    Text = "Use um personagem do tipo Estrela da Morte para jogar 375 cartas"
  },
  Task_74558_Desc = {
    Text = "Use um personagem abençoado para jogar 1375 cartas"
  },
  Task_74559_Desc = {
    Text = "Use um personagem abençoado para jogar 300 cartas"
  },
  Task_74560_Desc = {
    Text = "Use um personagem abençoado para jogar 225 cartas"
  },
  Task_74561_Desc = {
    Text = "Jogue 1850 cartas com um personagem da classe Luta"
  },
  Task_74562_Desc = {
    Text = "Jogue 475 cartas com um personagem do tipo Guardião"
  },
  Task_74563_Desc = {
    Text = "Use um personagem abençoado para jogar 600 cartas"
  },
  Task_74564_Desc = {
    Text = "Jogue 1375 cartas com um personagem do tipo Guardião"
  },
  Task_74565_Desc = {
    Text = "Jogue 1450 cartas com um personagem do tipo Guardião"
  },
  Task_74566_Desc = {
    Text = "Jogue 300 cartas com um personagem do tipo Guardião"
  },
  Task_74567_Desc = {
    Text = "Jogue 950 cartas com personagens da classe Intelecto"
  },
  Task_74568_Desc = {
    Text = "Jogue 1200 cartas com um personagem do tipo Guardião"
  },
  Task_74569_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 1025 cartas"
  },
  Task_74570_Desc = {
    Text = "Use um personagem abençoado para jogar 950 cartas"
  },
  Task_74571_Desc = {
    Text = "Jogue 1350 cartas com um personagem da classe de Combate"
  },
  Task_74572_Desc = {
    Text = "Jogue 525 cartas com um personagem do tipo Guardião"
  },
  Task_74573_Desc = {
    Text = "Jogue 125 cartas com um personagem da classe Luta"
  },
  Task_74574_Desc = {
    Text = "Use um personagem abençoado para jogar 475 cartas"
  },
  Task_74575_Desc = {
    Text = "Jogue 350 cartas com um personagem da classe Intellect"
  },
  Task_74576_Desc = {
    Text = "Jogue 1175 cartas com personagens da classe Intelecto"
  },
  Task_74577_Desc = {
    Text = "Jogue 1250 cartas com personagens da classe Intelecto"
  },
  Task_74578_Desc = {
    Text = "Jogue 775 cartas com um personagem do tipo Guardião"
  },
  Task_74579_Desc = {
    Text = "Jogue 400 cartas com um personagem do tipo Guardião"
  },
  Task_74580_Desc = {
    Text = "Jogue 825 cartas com um personagem da classe Luta"
  },
  Task_74581_Desc = {
    Text = "Jogue 650 cartas com um personagem da classe Intellect"
  },
  Task_74582_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 1.575 cartas"
  },
  Task_74583_Desc = {
    Text = "Use um personagem abençoado para jogar 350 cartas"
  },
  Task_74584_Desc = {
    Text = "Jogue 1400 cartas com um personagem da classe Luta"
  },
  Task_74585_Desc = {
    Text = "Jogue 275 cartas com um personagem do tipo Guardião"
  },
  Task_74586_Desc = {
    Text = "Use um personagem abençoado para jogar 1500 cartas"
  },
  Task_74587_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 500 cartas"
  },
  Task_74588_Desc = {
    Text = "Jogue 1075 cartas com um personagem da classe Luta"
  },
  Task_74589_Desc = {
    Text = "Use um personagem abençoado para jogar 625 cartas"
  },
  Task_74590_Desc = {
    Text = "Jogue 575 cartas com um personagem da classe Luta"
  },
  Task_74591_Desc = {
    Text = "Use um personagem do tipo \"Estrela Má\" para jogar 850 cartas"
  },
  Task_74592_Desc = {
    Text = "Jogue 650 cartas com um personagem do tipo Guardião"
  },
  Task_74593_Desc = {
    Text = "Use um personagem abençoado para jogar 575 cartas"
  },
  Task_74594_Desc = {
    Text = "Use um personagem abençoado para jogar 375 cartas"
  },
  Task_74595_Desc = {
    Text = "Jogue 225 cartas com um personagem do tipo Guardião"
  },
  Task_74596_Desc = {
    Text = "Jogue 1875 cartas com personagens da classe Intelecto"
  },
  Task_74597_Desc = {
    Text = "Jogue 1075 cartas com um personagem do tipo Guardião"
  },
  Task_74598_Desc = {
    Text = "Jogue 1825 cartas com um personagem da classe Combate"
  },
  Task_74599_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 1.700 cartas"
  },
  Task_74600_Desc = {
    Text = "Jogue 150 cartas com um personagem do tipo Guardião"
  },
  Task_74601_Desc = {
    Text = "Jogue 1750 cartas com um personagem do tipo Guardião"
  },
  Task_74602_Desc = {
    Text = "Jogue 1975 cartas com um personagem do tipo Guardião"
  },
  Task_74603_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 750 cartas"
  },
  Task_74604_Desc = {
    Text = "Use um personagem abençoado para jogar 1750 cartas"
  },
  Task_74605_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 1.150 cartas"
  },
  Task_74606_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 1.475 cartas"
  },
  Task_74607_Desc = {
    Text = "Jogue 875 cartas com um personagem do tipo Guardião"
  },
  Task_74608_Desc = {
    Text = "Use um personagem do tipo Estrela da Morte para jogar 725 cartas"
  },
  Task_74609_Desc = {
    Text = "Use um personagem abençoado para jogar 1725 cartas"
  },
  Task_74610_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 1.800 cartas"
  },
  Task_74611_Desc = {
    Text = "Use um personagem abençoado para jogar 1050 cartas"
  },
  Task_74612_Desc = {
    Text = "Use um personagem abençoado para jogar 1.925 cartas"
  },
  Task_74613_Desc = {
    Text = "Use um personagem do tipo Estrela da Morte para jogar 925 cartas"
  },
  Task_74614_Desc = {
    Text = "Use um personagem de sabedoria para jogar 250 cartas"
  },
  Task_74615_Desc = {
    Text = "Jogue 900 cartas com personagens da classe Intellect"
  },
  Task_74616_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 350 cartas"
  },
  Task_74617_Desc = {
    Text = "Use um personagem abençoado para jogar 1350 cartas"
  },
  Task_74618_Desc = {
    Text = "Use um personagem abençoado para jogar 125 cartas"
  },
  Task_74619_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 1.775 cartas"
  },
  Task_74620_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 1925 cartas"
  },
  Task_74621_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 1.900 cartas"
  },
  Task_74622_Desc = {
    Text = "Jogue 875 cartas com personagens da classe Intellect"
  },
  Task_74623_Desc = {
    Text = "Jogue 250 cartas com um personagem do tipo Guardião"
  },
  Task_74624_Desc = {
    Text = "Jogue 900 cartas com um personagem do tipo Guardião"
  },
  Task_74625_Desc = {
    Text = "Jogue 675 cartas com um personagem do tipo Guardião"
  },
  Task_74626_Desc = {
    Text = "Jogue 1350 cartas com um personagem do tipo Guardião"
  },
  Task_74627_Desc = {
    Text = "Jogue 1450 cartas com personagens da classe Intelecto"
  },
  Task_74628_Desc = {
    Text = "Use um personagem abençoado para jogar 875 cartas"
  },
  Task_74629_Desc = {
    Text = "Jogue 1550 cartas com um personagem da classe Luta"
  },
  Task_74630_Desc = {
    Text = "Jogue 1000 cartas com personagens da classe Intelecto"
  },
  Task_74631_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 2.000 cartas"
  },
  Task_74632_Desc = {
    Text = "Jogue 675 cartas com um personagem da classe Intellect"
  },
  Task_74633_Desc = {
    Text = "Jogue 1025 cartas com um personagem do tipo Guardião"
  },
  Task_74634_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 1.300 cartas"
  },
  Task_74635_Desc = {
    Text = "Jogue 1800 cartas com personagens da classe Intelecto"
  },
  Task_74636_Desc = {
    Text = "Jogue 1825 cartas com um personagem do tipo Guardião"
  },
  Task_74637_Desc = {
    Text = "Jogue 1700 cartas com um personagem da classe Combate"
  },
  Task_74638_Desc = {
    Text = "Jogue 1000 cartas com um personagem da classe Combate"
  },
  Task_74639_Desc = {
    Text = "Use um personagem abençoado para jogar 275 cartas"
  },
  Task_74640_Desc = {
    Text = "Jogue 1100 cartas com personagens da classe Intelecto"
  },
  Task_74641_Desc = {
    Text = "Use um personagem abençoado para jogar 1800 cartas"
  },
  Task_74642_Desc = {
    Text = "Jogue 1475 cartas com um personagem da classe Luta"
  },
  Task_74643_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 1.225 cartas"
  },
  Task_74644_Desc = {
    Text = "Use um personagem abençoado para jogar 975 cartas"
  },
  Task_74645_Desc = {
    Text = "Jogue 400 cartas com um personagem da classe Luta"
  },
  Task_74646_Desc = {
    Text = "Jogue 800 cartas com personagens da classe Intellect"
  },
  Task_74647_Desc = {
    Text = "Jogue 1925 cartas com personagens da classe Intellect"
  },
  Task_74648_Desc = {
    Text = "Jogue 1375 cartas com personagens da classe Intellect"
  },
  Task_74649_Desc = {
    Text = "Jogue 400 cartas com personagens da classe Inteligência"
  },
  Task_74650_Desc = {
    Text = "Use um personagem abençoado para jogar 1000 cartas"
  },
  Task_74651_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 700 cartas"
  },
  Task_74652_Desc = {
    Text = "Use um personagem abençoado para jogar 1700 cartas"
  },
  Task_74653_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 1.075 cartas"
  },
  Task_74654_Desc = {
    Text = "Jogue 1050 cartas com um personagem da classe Luta"
  },
  Task_74655_Desc = {
    Text = "Jogue 175 cartas com um personagem da classe Luta"
  },
  Task_74656_Desc = {
    Text = "Jogue 300 cartas com um personagem da classe Intellect"
  },
  Task_74657_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 1.000 cartas"
  },
  Task_74658_Desc = {
    Text = "Jogue 825 cartas com personagens da classe Intelecto"
  },
  Task_74659_Desc = {
    Text = "Jogue 600 cartas com um personagem da classe Luta"
  },
  Task_74660_Desc = {
    Text = "Jogue 725 cartas com um personagem do tipo Guardião"
  },
  Task_74661_Desc = {
    Text = "Jogue 750 cartas com um personagem do tipo Guardião"
  },
  Task_74662_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 1.675 cartas"
  },
  Task_74663_Desc = {
    Text = "Use um personagem de sabedoria para jogar 1500 cartas"
  },
  Task_74664_Desc = {
    Text = "Jogue 375 cartas com um personagem do tipo Guardião"
  },
  Task_74665_Desc = {
    Text = "Jogue 1150 cartas com um personagem do tipo Guardião"
  },
  Task_74666_Desc = {
    Text = "Use um personagem de Sabedoria para jogar 275 cartas"
  },
  Task_74667_Desc = {
    Text = "Use um personagem abençoado para jogar 900 cartas"
  },
  Task_74668_Desc = {
    Text = "Jogue 475 cartas com um personagem da classe Intellect"
  },
  Task_74669_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 75 cartas"
  },
  Task_74670_Desc = {
    Text = "Use um personagem abençoado para jogar 175 cartas"
  },
  Task_74671_Desc = {
    Text = "Jogue 1775 cartas com um personagem do tipo Guardião"
  },
  Task_74672_Desc = {
    Text = "Jogue 575 cartas com personagens da classe Inteligência Espiritual"
  },
  Task_74673_Desc = {
    Text = "Jogue 500 cartas com um personagem da classe Luta"
  },
  Task_74674_Desc = {
    Text = "Jogue 1725 cartas com personagens da classe Intellect"
  },
  Task_74675_Desc = {
    Text = "Jogue 950 cartas com um personagem da classe de Luta"
  },
  Task_74676_Desc = {
    Text = "Jogue 1950 cartas com personagens da classe Intelecto"
  },
  Task_74677_Desc = {
    Text = "Jogue 1500 cartas com um personagem do tipo Guardião"
  },
  Task_74678_Desc = {
    Text = "Use um personagem abençoado para jogar 1975 cartas"
  },
  Task_74679_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 975 cartas"
  },
  Task_74680_Desc = {
    Text = "Jogue 1325 cartas com personagens da classe Intellect"
  },
  Task_74681_Desc = {
    Text = "Jogue 1775 cartas com um personagem da classe Combate"
  },
  Task_74682_Desc = {
    Text = "Use um personagem de sabedoria para jogar 125 cartas"
  },
  Task_74683_Desc = {
    Text = "Use um personagem abençoado para jogar 1550 cartas"
  },
  Task_74684_Desc = {
    Text = "Jogue 2000 cartas com um personagem da classe Combate"
  },
  Task_74685_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 1.275 cartas"
  },
  Task_74686_Desc = {
    Text = "Use um personagem abençoado para jogar 525 cartas"
  },
  Task_74687_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 550 cartas"
  },
  Task_74688_Desc = {
    Text = "Jogue 650 cartas com um personagem da classe Luta"
  },
  Task_74689_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 875 cartas"
  },
  Task_74690_Desc = {
    Text = "Use um personagem abençoado para jogar 1875 cartas"
  },
  Task_74691_Desc = {
    Text = "Jogue 1300 cartas com um personagem do tipo Guardião"
  },
  Task_74692_Desc = {
    Text = "Use um personagem do tipo Estrela da Sorte para jogar 1.100 cartas"
  },
  Task_74693_Desc = {
    Text = "Jogue 2000 cartas com um personagem do tipo Guardião"
  },
  Task_74694_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 1.850 cartas"
  },
  Task_74695_Desc = {
    Text = "Jogue 75 cartas com um personagem da classe Luta"
  },
  Task_74696_Desc = {
    Text = "Jogue 625 cartas com um personagem da classe Luta"
  },
  Task_74697_Desc = {
    Text = "Jogue 1425 cartas com um personagem da classe Combate"
  },
  Task_74698_Desc = {
    Text = "Jogue 1800 cartas com um personagem do tipo Guardião"
  },
  Task_74699_Desc = {
    Text = "Use um personagem de sabedoria para jogar 225 cartas"
  },
  Task_74700_Desc = {
    Text = "Use um personagem abençoado para jogar 725 cartas"
  },
  Task_74701_Desc = {
    Text = "Jogue 1175 cartas com um personagem do tipo Guardião"
  },
  Task_74702_Desc = {
    Text = "Jogue 450 cartas com personagens da classe Intellect"
  },
  Task_74703_Desc = {
    Text = "Use um personagem do tipo Guardião para jogar 575 cartas"
  },
  Task_74704_Desc = {
    Text = "Use um personagem abençoado para jogar 1625 cartas"
  },
  Task_74705_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 625 cartas"
  },
  Task_74706_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 1.350 cartas"
  },
  Task_74707_Desc = {
    Text = "Use um personagem abençoado para jogar 1650 cartas"
  },
  Task_74708_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 650 cartas"
  },
  Task_74709_Desc = {
    Text = "Jogue 200 cartas com um personagem do tipo Guardião"
  },
  Task_74710_Desc = {
    Text = "Jogue 1125 cartas com um personagem do tipo Guardião"
  },
  Task_74711_Desc = {
    Text = "Use um personagem da classe Sabedoria para jogar 50 cartas"
  },
  Task_74712_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 450 cartas"
  },
  Task_74713_Desc = {
    Text = "Use um personagem abençoado para jogar 1250 cartas"
  },
  Task_74714_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 250 cartas"
  },
  Task_74715_Desc = {
    Text = "Use um personagem abençoado para jogar 1450 cartas"
  },
  Task_74716_Desc = {
    Text = "Jogue 1675 cartas com personagens da classe Intelecto"
  },
  Task_74717_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 900 cartas"
  },
  Task_74718_Desc = {
    Text = "Jogue 500 cartas com um personagem da classe Intellect"
  },
  Task_74719_Desc = {
    Text = "Jogue 1325 cartas com um personagem do tipo Guardião"
  },
  Task_74720_Desc = {
    Text = "Use um personagem do tipo Estrela da Morte para jogar 425 cartas"
  },
  Task_74721_Desc = {
    Text = "Use um personagem abençoado para jogar 1.425 cartas"
  },
  Task_74722_Desc = {
    Text = "Jogue 1300 cartas com um personagem da classe de Combate"
  },
  Task_74723_Desc = {
    Text = "Use um personagem abençoado para jogar 925 cartas"
  },
  Task_74724_Desc = {
    Text = "Use um personagem abençoado para jogar 1825 cartas"
  },
  Task_74725_Desc = {
    Text = "Use um personagem abençoado para jogar 1175 cartas"
  },
  Task_74726_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 175 cartas"
  },
  Task_74727_Desc = {
    Text = "Use um personagem abençoado para jogar 750 cartas"
  },
  Task_74728_Desc = {
    Text = "Jogue 850 cartas com um personagem do tipo Guardião"
  },
  Task_74729_Desc = {
    Text = "Jogue 1650 cartas com um personagem da classe Combate"
  },
  Task_74730_Desc = {
    Text = "Jogue 1275 cartas com um personagem da classe Combate"
  },
  Task_74731_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 1.175 cartas"
  },
  Task_74732_Desc = {
    Text = "Jogue 1975 cartas com personagens da classe Intellect"
  },
  Task_74733_Desc = {
    Text = "Jogue 275 cartas com um personagem da classe de combate"
  },
  Task_74734_Desc = {
    Text = "Jogue 1425 cartas com personagens da classe Intelecto"
  },
  Task_74735_Desc = {
    Text = "Jogue 1900 cartas com um personagem do tipo Guardião"
  },
  Task_74736_Desc = {
    Text = "Use um personagem abençoado para jogar 1.600 cartas"
  },
  Task_74737_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 600 cartas"
  },
  Task_74738_Desc = {
    Text = "Jogue 1050 cartas com um personagem do tipo Guardião"
  },
  Task_74739_Desc = {
    Text = "Use um personagem do tipo Estrela da Sorte Negra para jogar 1.400 cartas"
  },
  Task_74740_Desc = {
    Text = "Use um personagem abençoado para jogar 200 cartas"
  },
  Task_74741_Desc = {
    Text = "Use um personagem abençoado para jogar 500 cartas"
  },
  Task_74742_Desc = {
    Text = "Jogue 1225 cartas com um personagem do tipo Guardião"
  },
  Task_74743_Desc = {
    Text = "Jogue 525 cartas com um personagem da classe Luta"
  },
  Task_74744_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 400 cartas"
  },
  Task_74745_Desc = {
    Text = "Use um personagem abençoado para jogar 1.400 cartas"
  },
  Task_74746_Desc = {
    Text = "Jogue 425 cartas com um personagem do tipo Guardião"
  },
  Task_74747_Desc = {
    Text = "Jogue 475 cartas com um personagem da classe de Combate"
  },
  Task_74748_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 475 cartas"
  },
  Task_74749_Desc = {
    Text = "Use um personagem abençoado para jogar 1475 cartas"
  },
  Task_74750_Desc = {
    Text = "Jogue 300 cartas com um personagem da classe Luta"
  },
  Task_74751_Desc = {
    Text = "Jogue 1575 cartas com personagens da classe Intellect"
  },
  Task_74752_Desc = {
    Text = "Jogue 1675 cartas com um personagem do tipo Guardião"
  },
  Task_74753_Desc = {
    Text = "Jogue 975 cartas com um personagem do tipo Guardião"
  },
  Task_74754_Desc = {
    Text = "Jogue 1250 cartas com um personagem da classe de Combate"
  },
  Task_74755_Desc = {
    Text = "Jogue 850 cartas com personagens da classe Intellect"
  },
  Task_74756_Desc = {
    Text = "Use um personagem abençoado para jogar 1200 cartas"
  },
  Task_74757_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 1.650 cartas"
  },
  Task_74758_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 200 cartas"
  },
  Task_74759_Desc = {
    Text = "Use um personagem abençoado para jogar 1950 cartas"
  },
  Task_74760_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 950 cartas"
  },
  Task_74761_Desc = {
    Text = "Use um personagem abençoado para jogar 450 cartas"
  },
  Task_74762_Desc = {
    Text = "Jogue 1400 cartas com personagens da classe Intelecto"
  },
  Task_74763_Desc = {
    Text = "Jogue 325 cartas com um personagem da classe Luta"
  },
  Task_74764_Desc = {
    Text = "Jogue 925 cartas com um personagem da classe de Combate"
  },
  Task_74765_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 1.825 cartas"
  },
  Task_74766_Desc = {
    Text = "Use um personagem do tipo Estrela Má para jogar 300 cartas"
  },
  Task_74767_Desc = {
    Text = "Use um personagem abençoado para jogar 1300 cartas"
  },
  Task_74768_Desc = {
    Text = "Jogue 425 cartas com um personagem da classe Luta"
  },
  Task_74769_Desc = {
    Text = "Jogue 825 cartas com um personagem do tipo Guardião"
  },
  Task_75738_Desc = {
    Text = "Concluir qualquer dificuldade de \"Corpo Sem Cabeça\""
  },
  Task_75739_Desc = {
    Text = "Concluir qualquer dificuldade de \"Retornar ao Mar Cinzento\""
  },
  Task_75740_Desc = {
    Text = "Concluir qualquer dificuldade de \"Demônio do Pântano\""
  },
  Task_75741_Desc = {
    Text = "Concluir qualquer dificuldade de \"Caçada na Noite Chuvosa\""
  },
  Task_75742_Desc = {
    Text = "Concluir qualquer dificuldade de \"Isso e Ela\""
  },
  Task_76237_Desc = {
    Text = "Concluir o Capítulo 1 do Capítulo das Estrelas, 1-5, na Dificuldade"
  },
  Task_76238_Desc = {
    Text = "Concluir o Capítulo Esquecido: Final \"O Fim de um Longo Sonho\""
  },
  Task_76239_Desc = {
    Text = "Concluir o Capítulo 1 do Capítulo das Estrelas 1-6"
  },
  Task_76240_Desc = {
    Text = "Concluir o Capítulo Esquecido: Final 9-3 na Dificuldade"
  },
  Task_76241_Desc = {
    Text = "Concluir o Capítulo Esquecido: Final \"O Fim de um Longo Sonho\" na Dificuldade"
  },
  Task_76242_Desc = {
    Text = "Concluir o Capítulo Esquecido: Final \"O Fim de um Longo Sonho\""
  },
  Task_76243_Desc = {
    Text = "Concluir o Capítulo 1 do Capítulo das Estrelas \"Retorno à Cidade Neblinosa\" na Dificuldade"
  },
  Task_76244_Desc = {
    Text = "Concluir o Capítulo 1 do Capítulo das Estrelas \"Retorno à Cidade Neblinosa\" na Dificuldade"
  },
  Task_76245_Desc = {
    Text = "Concluir o Capítulo Esquecido: Final 9-4"
  },
  Task_76246_Desc = {
    Text = "Concluir o Capítulo 1 do Capítulo das Estrelas 1-6"
  },
  Task_76247_Desc = {
    Text = "Concluir Capítulo das Estrelas 1-14"
  },
  Task_76248_Desc = {
    Text = "Concluir o Capítulo 1 do Capítulo das Estrelas, 1-5, na Dificuldade"
  },
  Task_76249_Desc = {
    Text = "Concluir o Capítulo Esquecido: Final \"O Fim de um Longo Sonho\" na Dificuldade"
  },
  Task_76250_Desc = {
    Text = "Concluir o Capítulo Esquecido: Final 9-3 na Dificuldade"
  },
  Task_76251_Desc = {
    Text = "Concluir o Capítulo Esquecido: Final 9-4"
  },
  Task_76252_Desc = {
    Text = "Concluir Capítulo das Estrelas 1-14"
  },
  Task_76339_Desc = {
    Text = "Concluir qualquer dificuldade de \"Volte ao Mar Cinzento\""
  },
  Task_76340_Desc = {
    Text = "Loja da Bruxa · Loucura"
  },
  Task_76341_Desc = {
    Text = "Completar o nível de loucura de\"Caçada na Noite Chuvosa\""
  },
  Task_76342_Desc = {
    Text = "Completar o nível de loucura\"Demônio do Pântano\""
  },
  Task_76343_Desc = {
    Text = "Concluir qualquer dificuldade de \"É isso e ela\""
  },
  Task_76344_Desc = {
    Text = "Tesouro da Bruxa"
  },
  Task_76345_Desc = {
    Text = "Troque e obtenha 300 itens em \"Tesouro Deslumbrante\""
  },
  Task_76346_Desc = {
    Text = "Troque e obtenha 150 itens em \"Tesouro Deslumbrante\""
  },
  Task_76347_Desc = {
    Text = "Completar o nível de loucura de\"corpo sem cabeça\""
  },
  Task_76348_Desc = {
    Text = "Concluir qualquer dificuldade de \"Caçada na Noite Chuvosa\""
  },
  Task_76349_Desc = {
    Text = "Completar o nível de loucura de \"Ela e Isso\""
  },
  Task_76350_Desc = {
    Text = "Completar o nível de loucura de\"Volte ao Mar Cinzento\""
  },
  Task_76351_Desc = {
    Text = "Obtenha 150 itens através do intercâmbio em \"Coleção Rara\""
  },
  Task_76352_Desc = {
    Text = "Concluir Registro de Missão: Sombra da Chuva"
  },
  Task_76353_Desc = {
    Text = "Concluir todas as tarefas de \"Loja da Bruxa - Completar\""
  },
  Task_76354_Desc = {
    Text = "Obtenha 300 itens na troca de \"Coleção Rara\""
  },
  Task_76355_Desc = {
    Text = "Concluir qualquer dificuldade de \"Demônio do Pântano\""
  },
  Task_76356_Desc = {
    Text = "Troque por 300 itens em \"Produto para aliviar preocupações\""
  },
  Task_76357_Desc = {
    Text = "Obtenha 150 itens trocando em \"Produto para aliviar preocupações\""
  },
  Task_76358_Desc = {
    Text = "Loja da Bruxa · Concluir"
  },
  Task_76359_Desc = {
    Text = "Concluir qualquer dificuldade de \"Corpo Sem Cabeça\""
  },
  Task_77674_Desc = {
    Text = "Complete 10 vitórias nesta temporada"
  },
  Task_77674_Name = {
    Text = "10 vitórias"
  },
  Task_77675_Desc = {
    Text = "Complete 1 vitória nesta temporada"
  },
  Task_77675_Name = {Text = "1 vitória"},
  Task_77676_Desc = {
    Text = "Complete 3 vitórias nesta temporada"
  },
  Task_77676_Name = {
    Text = "3 vitórias"
  },
  Task_77677_Desc = {
    Text = "Complete 6 vitórias nesta temporada"
  },
  Task_77677_Name = {
    Text = "6 vitórias"
  },
  Task_78106_Desc = {
    Text = "Usar \"Roda em Torno de Ramona\" para obter 6 vitórias"
  },
  Task_78107_Desc = {
    Text = "Usar \"Olhar de Isalaru\" para obter 6 vitórias"
  },
  Task_78108_Desc = {
    Text = "Usar \"Vontade de Ferro\" para obter 6 vitórias"
  },
  Task_78109_Desc = {
    Text = "Usar \"Erica\" para obter 10 vitórias"
  },
  Task_78112_Desc = {
    Text = "Use a \"Lily\" para obter 6 vitórias"
  },
  Task_78113_Desc = {
    Text = "Usar \"Sonho de Verão\" para obter 6 vitórias"
  },
  Task_78114_Desc = {
    Text = "Usar \"Toda Ela\" para obter 6 vitórias"
  },
  Task_78115_Desc = {
    Text = "Usar \"Corrente de Sangue: Hilota\" para obter 10 vitórias"
  },
  Task_78116_Desc = {
    Text = "Usar \"Ryker\" para obter 10 vitórias"
  },
  Task_78117_Desc = {
    Text = "Usar \"Ramona\" para obter 10 vitórias"
  },
  Task_78118_Desc = {
    Text = "Usar \"Ninfia\" para obter 6 vitórias"
  },
  Task_78119_Desc = {
    Text = "Usar \"Em Nome da Rosa\" para obter 6 vitórias"
  },
  Task_78120_Desc = {
    Text = "Usar \"Agripa\" para obter 6 vitórias"
  },
  Task_78122_Desc = {
    Text = "Usar \"Miryam\" para obter 6 vitórias"
  },
  Task_78123_Desc = {
    Text = "Conquiste 6 vitórias usando \"Liz\""
  },
  Task_78124_Desc = {
    Text = "Conquiste 6 vitórias usando \"Exílio\""
  },
  Task_78125_Desc = {
    Text = "Usar \"Mimo\" para obter 6 vitórias"
  },
  Task_78126_Desc = {
    Text = "Usar \"Homem no Espelho\" para obter 6 vitórias"
  },
  Task_78127_Desc = {
    Text = "Usar \"Dia de Romper as Correntes\" para obter 6 vitórias"
  },
  Task_78128_Desc = {
    Text = "Usar \"Caminho da Perdição\" para obter 6 vitórias"
  },
  Task_78129_Desc = {
    Text = "Usar \"Tynkt\" para obter 6 vitórias"
  },
  Task_78130_Desc = {
    Text = "Usar \"Momento de Reencontro\" para obter 6 vitórias"
  },
  Task_78131_Desc = {
    Text = "Usar \"Pandia\" para obter 6 vitórias"
  },
  Task_78132_Desc = {
    Text = "Usar \"Salvador\" para obter 10 vitórias"
  },
  Task_78133_Desc = {
    Text = "Usar \"Sonho do Mar\" para obter 6 vitórias"
  },
  Task_78134_Desc = {
    Text = "Usar \"Portão da Verdade\" para obter 6 vitórias"
  },
  Task_78135_Desc = {
    Text = "Conquiste 6 vitórias usando \"Fúria\""
  },
  Task_78137_Desc = {
    Text = "Usar \"Barbatana da Dor\" para obter 6 vitórias"
  },
  Task_78138_Desc = {
    Text = "Usar \"Hilota\" para obter 10 vitórias"
  },
  Task_78139_Desc = {
    Text = "Corpo Desperto"
  },
  Task_78140_Desc = {
    Text = "Use \"24\" para obter 6 vitórias"
  },
  Task_78141_Desc = {
    Text = "Usar \"Casiah\" para obter 6 vitórias"
  },
  Task_78142_Desc = {
    Text = "Conquiste 6 vitórias usando \"Tawil\""
  },
  Task_78143_Desc = {
    Text = "Usar \"Gólias\" para obter 6 vitórias"
  },
  Task_78144_Desc = {
    Text = "Use \"24\" para obter 10 vitórias"
  },
  Task_78145_Desc = {
    Text = "Usar \"Tábua das Palavras Divinas\" para obter 6 vitórias"
  },
  Task_78146_Desc = {
    Text = "Usar \"Réquiem Eterno\" para obter 6 vitórias"
  },
  Task_78147_Desc = {
    Text = "Use \"Punição\" para obter 6 vitórias"
  },
  Task_78148_Desc = {
    Text = "Usar \"Milagre\" para obter 6 vitórias"
  },
  Task_78149_Desc = {
    Text = "Usar \"Rima do Poema\" para obter 6 vitórias"
  },
  Task_78150_Desc = {
    Text = "Usar \"Boneco que Cai no Nada\" para obter 6 vitórias"
  },
  Task_78151_Desc = {
    Text = "Usar \"Banquete Silencioso\" para obter 6 vitórias"
  },
  Task_78152_Desc = {
    Text = "Usar \"Poder Devoto\" para obter 6 vitórias"
  },
  Task_78153_Desc = {
    Text = "Use \"Tulu\" para obter 10 vitórias"
  },
  Task_78154_Desc = {
    Text = "Usar \"Determinação do Bacalhau de Prata\" para obter 6 vitórias"
  },
  Task_78155_Desc = {
    Text = "Use \"Ganância\" para obter 6 vitórias"
  },
  Task_78159_Desc = {
    Text = "Usar \"Mingwu\" para obter 6 vitórias"
  },
  Task_78160_Desc = {
    Text = "Usar \"Rosto Verdadeiro da Névoa Cinza\" para obter 6 vitórias"
  },
  Task_78161_Desc = {
    Text = "Usar \"Banquete de Carne\" para obter 6 vitórias"
  },
  Task_78162_Desc = {
    Text = "Obtenha 6 vitórias usando o \"Winkell\""
  },
  Task_78163_Desc = {
    Text = "Usar o \"Olho de um Milhão de Graças\" para obter 6 vitórias"
  },
  Task_78164_Desc = {
    Text = "Use \"Sussurro\" para obter 6 vitórias"
  },
  Task_78166_Desc = {
    Text = "Conquiste 6 vitórias usando a \"Boneca\""
  },
  Task_78168_Desc = {
    Text = "Usar \"Agripa\" para obter 10 vitórias"
  },
  Task_78169_Desc = {
    Text = "Conquiste 10 vitórias utilizando a \"Lotan\""
  },
  Task_78170_Desc = {
    Text = "Usar \"Gólias\" para obter 10 vitórias"
  },
  Task_78171_Desc = {
    Text = "Usar \"Afundar no Carmesim\" para obter 6 vitórias"
  },
  Task_78172_Desc = {
    Text = "Usar \"Pandia\" para obter 10 vitórias"
  },
  Task_78173_Desc = {
    Text = "Usar \"Fábula de Taotie\" para obter 6 vitórias"
  },
  Task_78174_Desc = {
    Text = "Usar \"Roleta do Destino\" para obter 6 vitórias"
  },
  Task_78175_Desc = {
    Text = "Usar \"Corte e Dano\" para obter 6 vitórias"
  },
  Task_78176_Desc = {
    Text = "Usar \"Hino do Rei Divino\" para obter 6 vitórias"
  },
  Task_78177_Desc = {
    Text = "Conquiste 10 vitórias usando \"Fusão·Dor\""
  },
  Task_78178_Desc = {
    Text = "Conquiste 6 vitórias usando \"Leigh\""
  },
  Task_78179_Desc = {
    Text = "Roda do destino"
  },
  Task_78180_Desc = {
    Text = "Conquiste 6 vitórias usando \"Hilota\""
  },
  Task_78181_Desc = {
    Text = "Usar \"Noite de Inverno\" para obter 6 vitórias"
  },
  Task_78182_Desc = {
    Text = "Usar \"A Tirania do Gigante\" para obter 6 vitórias"
  },
  Task_78183_Desc = {
    Text = "Usar \"Daphdel\" para obter 10 vitórias"
  },
  Task_78184_Desc = {
    Text = "Usar \"Vela do Leme\" para obter 6 vitórias"
  },
  Task_78185_Desc = {
    Text = "Use \"Ryker\" para obter 6 vitórias"
  },
  Task_78186_Desc = {
    Text = "Usar \"Fynt\" para obter 6 vitórias"
  },
  Task_78187_Desc = {
    Text = "Usar \"Mão do Esquecimento\" para obter 6 vitórias"
  },
  Task_78188_Desc = {
    Text = "Usar \"Táias\" para obter 6 vitórias"
  },
  Task_78189_Desc = {
    Text = "Usar \"Ninfia\" para obter 10 vitórias"
  },
  Task_78190_Desc = {
    Text = "Use a \"Wanda\" para obter 6 vitórias"
  },
  Task_78192_Desc = {
    Text = "Usar \"Nodira\" para obter 6 vitórias"
  },
  Task_78193_Desc = {
    Text = "Usar \"Aigis\" para obter 6 vitórias"
  },
  Task_78194_Desc = {
    Text = "Usar \"Cálculo Impossível\" para obter 6 vitórias"
  },
  Task_78196_Desc = {
    Text = "Usar \"Mandamento da Rainha\" para obter 6 vitórias"
  },
  Task_78197_Desc = {
    Text = "Usar \"Aurita\" para obter 6 vitórias"
  },
  Task_78198_Desc = {
    Text = "Usar \"Roda em Torno de Ramona\" para obter 10 vitórias"
  },
  Task_78199_Desc = {
    Text = "Usar \"Espreita na Escuridão\" para obter 6 vitórias"
  },
  Task_78200_Desc = {
    Text = "Usar \"Corrente de Sangue: Hilota\" para obter 6 vitórias"
  },
  Task_78201_Desc = {
    Text = "Usar \"Atravessar a Dor\" para obter 6 vitórias"
  },
  Task_78202_Desc = {
    Text = "Usar \"Lâmina do Gigante\" para obter 6 vitórias"
  },
  Task_78203_Desc = {
    Text = "Usar \"Alva\" para obter 10 vitórias"
  },
  Task_78204_Desc = {
    Text = "Usar \"Ponto Crítico\" para obter 6 vitórias"
  },
  Task_78205_Desc = {
    Text = "Usar \"Morte da Coralina\" para obter 6 vitórias"
  },
  Task_78206_Desc = {
    Text = "Usar \"A Única Semente\" para obter 6 vitórias"
  },
  Task_78208_Desc = {
    Text = "Usar \"Canção de Ninar Devoradora\" para obter 6 vitórias"
  },
  Task_78209_Desc = {
    Text = "Usar \"Carta ao Amigo\" para obter 6 vitórias"
  },
  Task_78210_Desc = {
    Text = "Usar \"Foco Espiritual\" para obter 6 vitórias"
  },
  Task_78212_Desc = {
    Text = "Usar \"Síndrome de Memória\" para obter 6 vitórias"
  },
  Task_78213_Desc = {
    Text = "Usar \"Daphdel\" para obter 6 vitórias"
  },
  Task_78214_Desc = {
    Text = "Usar \"Esperar até a montanha de neve derreter\" para obter 6 vitórias"
  },
  Task_78216_Desc = {
    Text = "Use \"Esperança\" para obter 6 vitórias"
  },
  Task_78217_Desc = {
    Text = "Usar \"Noite Eterna e Aurora\" para obter 6 vitórias"
  },
  Task_78218_Desc = {
    Text = "Use \"Murphy\" para obter 10 vitórias"
  },
  Task_78219_Desc = {
    Text = "Usar \"Intercâmbio Desigual\" para obter 6 vitórias"
  },
  Task_78220_Desc = {
    Text = "Usar \"O Tesouro de Aurita\" para obter 6 vitórias"
  },
  Task_78221_Desc = {
    Text = "Usar \"Egis\" para obter 10 vitórias"
  },
  Task_78223_Desc = {
    Text = "Usar \"Báculo do Lorde\" para obter 6 vitórias"
  },
  Task_78224_Desc = {
    Text = "Usar \"Flutuar no Mar dos Desejos\" para obter 6 vitórias"
  },
  Task_78225_Desc = {
    Text = "Usar \"Uuhashi\" para obter 6 vitórias"
  },
  Task_78226_Desc = {
    Text = "Usar \"Miryam\" para obter 10 vitórias"
  },
  Task_78227_Desc = {
    Text = "Conquiste 6 vitórias usando a \"Ramona\""
  },
  Task_78228_Desc = {
    Text = "Usar \"Coração do Cavaleiro\" para obter 6 vitórias"
  },
  Task_78229_Desc = {
    Text = "Conquiste 6 vitórias usando \"Fusão·Dor\""
  },
  Task_78230_Desc = {
    Text = "Usar \"Coleção Preciosíssima\" para obter 6 vitórias"
  },
  Task_78231_Desc = {
    Text = "Usar \"Mochila de Aventura\" para obter 6 vitórias"
  },
  Task_78232_Desc = {
    Text = "Usar \"Cuidado\" para obter 6 vitórias"
  },
  Task_78233_Desc = {
    Text = "Usar \"Alva\" para obter 6 vitórias"
  },
  Task_78234_Desc = {
    Text = "Usar \"Último Juramento\" para obter 6 vitórias"
  },
  Task_78235_Desc = {
    Text = "Usar \"Horla\" para obter 6 vitórias"
  },
  Task_78236_Desc = {
    Text = "Usar \"Na Tempestade\" para obter 6 vitórias"
  },
  Task_78237_Desc = {
    Text = "Conquiste 10 vitórias usando a \"Boneca\""
  },
  Task_78238_Desc = {
    Text = "Usar \"Transcender a Morte\" para obter 6 vitórias"
  },
  Task_78239_Desc = {
    Text = "Usar \"Fera Celestial\" para obter 6 vitórias"
  },
  Task_78240_Desc = {
    Text = "Usar \"O Sangue e a Areia Rugem\" para obter 6 vitórias"
  },
  Task_78241_Desc = {
    Text = "Usar \"Olhar para Trás à Beira do Lago\" para obter 6 vitórias"
  },
  Task_78242_Desc = {
    Text = "Usar \"Jenkin\" para obter 10 vitórias"
  },
  Task_78243_Desc = {
    Text = "Ordem de chave"
  },
  Task_78244_Desc = {
    Text = "Usar \"Descendente Pálido\" para obter 6 vitórias"
  },
  Task_78245_Desc = {
    Text = "Usar \"Caecus\" para obter 6 vitórias"
  },
  Task_78246_Desc = {
    Text = "Usar \"Hamlin\" para obter 6 vitórias"
  },
  Task_78247_Desc = {
    Text = "Usar \"Horla\" para obter 10 vitórias"
  },
  Task_78248_Desc = {
    Text = "Usar \"Fusão do Núcleo\" para obter 6 vitórias"
  },
  Task_78249_Desc = {
    Text = "Usar \"Delírio\" para obter 6 vitórias"
  },
  Task_78250_Desc = {
    Text = "Usar \"Nascimento Oculto\" para obter 6 vitórias"
  },
  Task_78251_Desc = {
    Text = "Usar \"Aurita\" para obter 10 vitórias"
  },
  Task_78252_Desc = {
    Text = "Ao obter Murphy, iluminar 6"
  },
  Task_78253_Desc = {
    Text = "Usar \"O Coração Inicial de Prata Pura\" para obter 6 vitórias"
  },
  Task_78254_Desc = {
    Text = "Obter 6 vitórias usando o \"Tulu\""
  },
  Task_78255_Desc = {
    Text = "Use \"Shan\" e obtenha 6 vitórias"
  },
  Task_78256_Desc = {
    Text = "Conquiste 6 vitórias usando o \"Jenkin\""
  },
  Task_78257_Desc = {
    Text = "Usar \"Winkell\" para obter 10 vitórias"
  },
  Task_78258_Desc = {
    Text = "Use \"Wanda\" para obter 10 vitórias"
  },
  Task_78261_Desc = {
    Text = "Usar \"Relógio do Tempo Reverso\" para obter 6 vitórias"
  },
  Task_78262_Desc = {
    Text = "Usar \"Vitória da Rosa\" para obter 6 vitórias"
  },
  Task_78263_Desc = {
    Text = "Use \"Ogier\" to get 10 victories"
  },
  Task_78264_Desc = {
    Text = "Usar \"Falos\" para obter 6 vitórias"
  },
  Task_78265_Desc = {
    Text = "Usar \"Fynt\" para obter 10 vitórias"
  },
  Task_78266_Desc = {
    Text = "Usar \"Hamlin\" para obter 10 vitórias"
  },
  Task_78267_Desc = {
    Text = "Usar \"Amamentação Compassiva\" para obter 6 vitórias"
  },
  Task_78269_Desc = {
    Text = "Usar \"Dissecção da Morte\" para obter 6 vitórias"
  },
  Task_78270_Desc = {
    Text = "Use \"Maturação\" para obter 6 vitórias"
  },
  Task_78272_Desc = {
    Text = "Usar \"Informação é Vida\" para obter 6 vitórias"
  },
  Task_78273_Desc = {
    Text = "Usar \"Abraço Corrosivo\" para obter 6 vitórias"
  },
  Task_78274_Desc = {
    Text = "Usar \"Sanga\" para obter 10 vitórias"
  },
  Task_78275_Desc = {
    Text = "Usar \"Sono sob a Geleira\" para obter 6 vitórias"
  },
  Task_78276_Desc = {
    Text = "Usar \"Erica\" para obter 6 vitórias"
  },
  Task_78277_Desc = {
    Text = "Usar \"Roda Oculta\" para obter 6 vitórias"
  },
  Task_78278_Desc = {
    Text = "Usar \"Magia de 35 mm\" para obter 6 vitórias"
  },
  Task_78279_Desc = {
    Text = "Usar \"Voz na Mente\" para obter 6 vitórias"
  },
  Task_78280_Desc = {
    Text = "Usar \"Sorte no Tempo\" para obter 6 vitórias"
  },
  Task_78281_Desc = {
    Text = "Usar \"Karen\" para obter 10 vitórias"
  },
  Task_78282_Desc = {
    Text = "Usar \"Tawil\" para obter 10 vitórias"
  },
  Task_78283_Desc = {
    Text = "Usar \"Uuhashi\" para obter 10 vitórias"
  },
  Task_78284_Desc = {
    Text = "Conquiste 10 vitórias com a \"Liz\""
  },
  Task_78286_Desc = {
    Text = "Usar \"Barreira do Coração\" para obter 6 vitórias"
  },
  Task_78287_Desc = {
    Text = "Usar \"Casiah\" para obter 10 vitórias"
  },
  Task_78288_Desc = {
    Text = "Usar \"Corpo Mutante Devorador\" para obter 6 vitórias"
  },
  Task_78289_Desc = {
    Text = "Usar \"A Performance Incessante\" para obter 6 vitórias"
  },
  Task_78290_Desc = {
    Text = "Usar \"Maldiço\" para obter 6 vitórias"
  },
  Task_78291_Desc = {
    Text = "Usar \"Celeste\" para obter 10 vitórias"
  },
  Task_78292_Desc = {
    Text = "Usar \"Terra Inexistente\" para obter 6 vitórias"
  },
  Task_78294_Desc = {
    Text = "Usar \"Tynkt\" para obter 10 vitórias"
  },
  Task_78295_Desc = {
    Text = "Usar \"Falos\" para obter 10 vitórias"
  },
  Task_78296_Desc = {
    Text = "Usar \"Lily\" para obter 10 vitórias"
  },
  Task_78297_Desc = {
    Text = "Usar \"Efêmera Eternidade\" para obter 6 vitórias"
  },
  Task_78298_Desc = {
    Text = "Conquiste 6 vitórias usando \"Ativação\""
  },
  Task_78299_Desc = {
    Text = "Usar \"Nodira\" para obter 10 vitórias"
  },
  Task_78301_Desc = {
    Text = "Usar \"Salvador\" para obter 6 vitórias"
  },
  Task_78303_Desc = {
    Text = "Usar \"Sucção\" para obter 6 vitórias"
  },
  Task_78304_Desc = {
    Text = "Usar \"Kekes\" para obter 10 vitórias"
  },
  Task_78305_Desc = {
    Text = "Use \"Ogier\" para obter 6 vitórias"
  },
  Task_78306_Desc = {
    Text = "Usar \"Dever\" para obter 6 vitórias"
  },
  Task_78307_Desc = {
    Text = "Usar \"Sorel\" para conseguir 10 vitórias"
  },
  Task_78308_Desc = {
    Text = "Usar \"Show de Magia Feliz\" para obter 6 vitórias"
  },
  Task_78309_Desc = {
    Text = "Usar \"Intuição\" para obter 6 vitórias"
  },
  Task_78310_Desc = {
    Text = "Usar \"Celeste\" para obter 6 vitórias"
  },
  Task_78313_Desc = {
    Text = "Use \"Emergir\" para obter 6 vitórias"
  },
  Task_78314_Desc = {
    Text = "Usar \"Leigh\" para obter 10 vitórias"
  },
  Task_78315_Desc = {
    Text = "Usar \"Canção Aprisionada\" para obter 6 vitórias"
  },
  Task_78316_Desc = {
    Text = "Use \"Sorel\" para obter 6 vitórias"
  },
  Task_78317_Desc = {
    Text = "Usar \"Karen\" para conquistar 6 vitórias"
  },
  Task_78318_Desc = {
    Text = "Jogar Carta"
  },
  Task_78319_Desc = {
    Text = "Conquiste 6 vitórias usando \"Lotan\""
  },
  Task_78320_Desc = {
    Text = "Usar \"Presente da Decadência\" para obter 6 vitórias"
  },
  Task_78321_Desc = {
    Text = "Usar \"Táias\" para obter 10 vitórias"
  },
  Task_78322_Desc = {
    Text = "Usar \"Memória Espiral\" para obter 6 vitórias"
  },
  Task_78326_Desc = {
    Text = "A afinidade de Catigura atingiu o nível 10"
  },
  Task_78327_Desc = {
    Text = "A afinidade de Aforgamon atingiu o nível 10"
  },
  Task_78328_Desc = {
    Text = "A afinidade de Pólux atingiu o nível 10"
  },
  Task_78329_Desc = {
    Text = "A afinidade de Abutre atinge o nível 10"
  },
  Task_78332_Desc = {
    Text = "A afinidade de Lantigos alcançou o nível 10"
  },
  Task_78333_Desc = {
    Text = "A afinidade de Karab alcançou o nível 10"
  },
  Task_78334_Desc = {
    Text = "A afinidade de Kepersant atingiu o nível 10"
  },
  Task_78336_Desc = {
    Text = "A afinidade de Aracne alcançou o nível 10"
  },
  Task_78338_Desc = {
    Text = "A afinidade do Faraó Negro atinge o nível 10"
  },
  Task_78339_Desc = {
    Text = "A afinidade do pássaro Shantak atingiu o nível 10"
  },
  Task_78340_Desc = {
    Text = "A afinidade de Pickman atingiu o nível 10"
  },
  Task_78341_Desc = {
    Text = "A afinidade de Clementine atingiu o nível 10"
  },
  Task_78342_Desc = {
    Text = "A afinidade de Castor atingiu o nível 10"
  },
  Task_78366_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78367_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78368_Desc = {
    Text = "Ao obter o Pássaro Shartak, ative 6"
  },
  Task_78368_Name = {
    Text = "Ao obter o Pássaro Shartak, ativar o Espírito 6"
  },
  Task_78368_UnlockCondDesc = {
    Text = "Evento @Despertador Shatack, Pacote de Iluminação 2"
  },
  Task_78369_Desc = {
    Text = "Obtém 6 níveis de iluminação ao obter Catigura"
  },
  Task_78369_Name = {
    Text = "Obtém 6 níveis de iluminação ao obter Catigura"
  },
  Task_78369_UnlockCondDesc = {
    Text = "Evento @Despertador Catigura, Pacote de Iluminação 2"
  },
  Task_78370_Desc = {
    Text = "Ao obter o Pássaro Shartak, ativar 2 de iluminação"
  },
  Task_78370_Name = {
    Text = "Ao obter o Pássaro Shartak, ativar o espírito 2"
  },
  Task_78370_UnlockCondDesc = {
    Text = "Evento @Despertador Shatakk Ave Pacote de Iluminação 2"
  },
  Task_78371_Desc = {
    Text = "Obtém 2 níveis de iluminação ao obter Catigura"
  },
  Task_78371_Name = {
    Text = "Obtém 2 níveis de iluminação ao obter Catigura"
  },
  Task_78371_UnlockCondDesc = {
    Text = "Evento @Despertador Catigura, Pacote de Iluminação 2"
  },
  Task_78372_Desc = {
    Text = "Ao obter Pólux, iluminar 2"
  },
  Task_78372_Name = {
    Text = "Ao obter Pólux, iluminar 2"
  },
  Task_78372_UnlockCondDesc = {
    Text = "Evento @Despertador Pollux - Pacote de Iluminação 2"
  },
  Task_78373_Desc = {
    Text = "Obtenha Pólux ao ativar 6"
  },
  Task_78373_Name = {
    Text = "Obtenha Pólux ao ativar 6"
  },
  Task_78373_UnlockCondDesc = {
    Text = "Atividade @despertador Pollux pacote de iluminação 2 Atividade"
  },
  Task_78375_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78379_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78380_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78382_Desc = {
    Text = "Obtenha Aracne ativando o Nível 6"
  },
  Task_78382_Name = {
    Text = "Obtenha Aracne ativando o Nível 6"
  },
  Task_78382_UnlockCondDesc = {
    Text = "Evento @Despertador Aracne Pacote de Iluminação 2 Evento"
  },
  Task_78383_Desc = {
    Text = "Ative 2 para obter Aracne"
  },
  Task_78383_Name = {
    Text = "Obtenha Aracne e ative 2"
  },
  Task_78383_UnlockCondDesc = {
    Text = "Evento @Despertador Arachne, Pacote de Iluminação 2"
  },
  Task_78384_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78385_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78390_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78391_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78394_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78395_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78396_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78397_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78400_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78401_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78402_Desc = {
    Text = "Obtenha Pikman ao ativar 6"
  },
  Task_78402_Name = {
    Text = "Ao obter Pikman, iluminar 6"
  },
  Task_78402_UnlockCondDesc = {
    Text = "Atividade @despertador pickman pacote de iluminação 2 Atividade"
  },
  Task_78403_Desc = {
    Text = "Ao obter Pikman, iluminar 2"
  },
  Task_78403_Name = {
    Text = "Obtenha Pikman ao ativar 2"
  },
  Task_78403_UnlockCondDesc = {
    Text = "Atividade @despertador peckman pacote de iluminação 2 Atividade"
  },
  Task_78404_Desc = {
    Text = "Obter Castor ativa a iluminação 2"
  },
  Task_78404_Name = {
    Text = "Obter Castor ativa a iluminação 2"
  },
  Task_78404_UnlockCondDesc = {
    Text = "Evento @ pacote de despertar Castor 2"
  },
  Task_78405_Desc = {
    Text = "Obtenha Castor ao iluminar 6"
  },
  Task_78405_Name = {
    Text = "Obtenha Castor ao iluminar 6"
  },
  Task_78405_UnlockCondDesc = {
    Text = "Evento @ pacote de despertar Castor 2"
  },
  Task_78409_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78415_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78416_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78418_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78419_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78421_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78423_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78424_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78426_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78429_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78430_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78431_Desc = {
    Text = "Obtenha Calab ao ativar 2"
  },
  Task_78431_Name = {
    Text = "Obtenha Calab ao ativar 2"
  },
  Task_78431_UnlockCondDesc = {
    Text = "Atividade @despertador carab pacote de iluminação 2 Atividade"
  },
  Task_78432_Desc = {
    Text = "Obtenha Calab ao ativar a iluminação 6"
  },
  Task_78432_Name = {
    Text = "Obtenha Calab e ative o nível 6 de iluminação"
  },
  Task_78432_UnlockCondDesc = {
    Text = "Evento @ pacote de despertar Carab 2"
  },
  Task_78435_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78436_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78437_Desc = {
    Text = "Obtenha Afogamonte ao ativar o nível 2"
  },
  Task_78437_Name = {
    Text = "Ative 2 ao obter Yfogmon"
  },
  Task_78437_UnlockCondDesc = {
    Text = "Evento @Despertador Afogamon, Pacote de Iluminação 2"
  },
  Task_78438_Desc = {
    Text = "Obtenha a Clarimundo ao ativar 2"
  },
  Task_78438_Name = {
    Text = "Ative 2 para obter Clementine"
  },
  Task_78438_UnlockCondDesc = {
    Text = "Evento @Despertador Clementine, Pacote de Iluminação 2"
  },
  Task_78440_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78441_Desc = {
    Text = "Obtenha a Clarimundo ao ativar o nível 6"
  },
  Task_78441_Name = {
    Text = "Obtenha a Clarimundo ao ativar o nível 6"
  },
  Task_78441_UnlockCondDesc = {
    Text = "Evento @despertador Clementine pacote de iluminação 2 Evento"
  },
  Task_78446_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78447_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78449_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78450_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78451_Desc = {
    Text = "Obtenha faraó negro ao ativar 2"
  },
  Task_78451_Name = {
    Text = "Obtenha faraó negro ao ativar 2"
  },
  Task_78451_UnlockCondDesc = {
    Text = "Atividade @despertador faraó negro pacote de iluminação 2 Atividade"
  },
  Task_78453_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78458_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78459_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78460_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78466_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78468_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78470_Desc = {
    Text = "Obtenha faraó negro ao ativar 6"
  },
  Task_78470_Name = {
    Text = "Obtenha faraó negro ao ativar 6"
  },
  Task_78470_UnlockCondDesc = {
    Text = "Atividade @despertador faraó negro pacote de iluminação 2 Atividade"
  },
  Task_78476_Desc = {
    Text = "Obtém nível 6 de Iluminação ao obter Lantigos"
  },
  Task_78476_Name = {
    Text = "Obtém 6 níveis de iluminação ao obter Lantigos"
  },
  Task_78476_UnlockCondDesc = {
    Text = "Evento @Despertador de Lantigos, Pacote de Iluminação 2 Evento"
  },
  Task_78477_Desc = {
    Text = "Ao obter Lantigos, ativar 2 espíritos"
  },
  Task_78477_Name = {
    Text = "Obtém 2 níveis de iluminação ao obter Lantigos"
  },
  Task_78477_UnlockCondDesc = {
    Text = "Evento @Despertador de Lantigos, Pacote de Iluminação 2 Evento"
  },
  Task_78481_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78483_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78484_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78485_Desc = {
    Text = "Obtenha urubu ao ativar 2"
  },
  Task_78485_Name = {
    Text = "Obtenha urubu ao ativar 2"
  },
  Task_78485_UnlockCondDesc = {
    Text = "Evento @Despertador Abutre, Pacote de Iluminação 2"
  },
  Task_78486_Desc = {
    Text = "Obtenha urubu ao ativar 6"
  },
  Task_78486_Name = {
    Text = "Ao obter urubu, iluminar 6"
  },
  Task_78486_UnlockCondDesc = {
    Text = "Evento @Despertador Abutre, Pacote de Iluminação 2"
  },
  Task_78487_Desc = {
    Text = "Ative 6 para obter Yfogmon"
  },
  Task_78487_Name = {
    Text = "Ative 6 para obter Yfogmon"
  },
  Task_78487_UnlockCondDesc = {
    Text = "Evento @Despertador Avergamont, Pacote de Iluminação 2"
  },
  Task_78488_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78489_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78492_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78493_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78495_Desc = {
    Text = "Obter Kupersante ativa a iluminação 6"
  },
  Task_78495_Name = {
    Text = "Obtenha Kupersante ao ativar 6"
  },
  Task_78495_UnlockCondDesc = {
    Text = "Atividade @despertador Kpersang pacote de iluminação 2 Atividade"
  },
  Task_78496_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78497_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78499_Desc = {
    Text = "Obter Kupersante ativa a iluminação 2"
  },
  Task_78499_Name = {
    Text = "Ao obter Kupersante, iluminar 2"
  },
  Task_78499_UnlockCondDesc = {
    Text = "Atividade @despertador Kper Sanga pacote de iluminação 2 Atividade"
  },
  Task_78573_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78574_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78576_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78577_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78599_Desc = {
    Text = "Vença a Batalha Final em 13 turnos"
  },
  Task_78599_Name = {
    Text = "Vença a Batalha Final em 13 turnos"
  },
  Task_78600_Desc = {
    Text = "Vença a Batalha Final em 14 turnos"
  },
  Task_78600_Name = {
    Text = "Vença a Batalha Final em 14 turnos"
  },
  Task_78718_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer em \"Codificação de Memória\" duas vezes"
  },
  Task_78719_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer em \"Codificação de Memória\" duas vezes"
  },
  Task_78720_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo em \"Codificação de Memória\" duas vezes"
  },
  Task_78721_Desc = {
    Text = "Use o despertador do Ultra Domínio para vencer em \"Codificação de Memória\" duas vezes"
  },
  Task_78723_Desc = {
    Text = "Maré da Escuridão e Sons de Insetos II"
  },
  Task_78724_Desc = {
    Text = "Maré da Escuridão e Zumbido de Insetos I"
  },
  Task_78725_Desc = {
    Text = "Maré Sombria e Sons de Insetos VII"
  },
  Task_78726_Desc = {
    Text = "Maré Sombria e Sons de Insetos V"
  },
  Task_78727_Desc = {
    Text = "Maré Escura · Grátis"
  },
  Task_78728_Desc = {
    Text = "Maré Sombria e Sons de Insetos VI"
  },
  Task_78729_Desc = {
    Text = "Maré Sombria e Sons de Insetos III"
  },
  Task_78730_Desc = {
    Text = "Maré Sombria e Sons de Insetos IV"
  },
  Task_78763_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78764_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78766_Desc = {
    Text = "Obtenha a Gênesis Dama do Mar Profundo ao ativar 2"
  },
  Task_78766_Name = {
    Text = "Obtenha a Gênesis Dama do Mar Profundo ao ativar 2"
  },
  Task_78766_UnlockCondDesc = {
    Text = "Atividade @despertador gênesis Mar Profundo Lady pacote de iluminação 2 Atividade"
  },
  Task_78767_Desc = {
    Text = "Obtenha a Gênesis Dama do Mar Profundo ao ativar 6"
  },
  Task_78767_Name = {
    Text = "Obtenha a Gênesis Dama do Mar Profundo ao ativar nível 6"
  },
  Task_78767_UnlockCondDesc = {
    Text = "Atividade @despertador gênesis Dama do Mar Profundo pacote de iluminação 2 Atividade"
  },
  Task_78768_Desc = {
    Text = "O nível de afinidade da Dama do Mar Profundo atingiu o nível 10"
  },
  Task_78769_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_78770_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_79259_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_79259_Name = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_79283_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_79283_Name = {
    Text = "Aprovação perfeita"
  },
  Task_79284_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_79284_Name = {
    Text = "Aprovação perfeita"
  },
  Task_79285_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_79285_Name = {
    Text = "Aprovação perfeita"
  },
  Task_79286_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_79286_Name = {
    Text = "Aprovação perfeita"
  },
  Task_79287_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_79287_Name = {
    Text = "Aprovação perfeita"
  },
  Task_79288_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_79288_Name = {
    Text = "Aprovação perfeita"
  },
  Task_79289_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_79289_Name = {
    Text = "Aprovação perfeita"
  },
  Task_79290_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_79290_Name = {
    Text = "Aprovação perfeita"
  },
  Task_79291_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_79291_Name = {
    Text = "Aprovação perfeita"
  },
  Task_79292_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_79292_Name = {
    Text = "Aprovação perfeita"
  },
  Task_79304_Desc = {
    Text = "Usar \"Primeiro Encontro Imaculado\" para obter 1 vitória"
  },
  Task_79305_Desc = {
    Text = "Use \"Sol Caído\" para obter uma vitória"
  },
  Task_79306_Desc = {
    Text = "Usar \"Peste do Nada\" para obter 1 vitória"
  },
  Task_79307_Desc = {
    Text = "Usar \"Gire, Gire\" para obter 6 vitórias"
  },
  Task_79308_Desc = {
    Text = "Usar \"Sabedoria do Rato\" para obter uma vitória"
  },
  Task_79309_Desc = {
    Text = "Usar \"Primeiro Encontro Branco\" para obter 3 vitórias"
  },
  Task_79310_Desc = {
    Text = "Usar \"Beijo Ardente\" para obter 6 vitórias"
  },
  Task_79311_Desc = {
    Text = "Use \"Sol Caído\" para obter 3 vitórias"
  },
  Task_79312_Desc = {
    Text = "Usar \"Báculo do Pastor\" para obter 3 vitórias"
  },
  Task_79313_Desc = {
    Text = "Usar \"Ritual da Imortalidade\" para obter 1 vitória"
  },
  Task_79314_Desc = {
    Text = "Usar \"Sabedoria do Rato\" para obter 3 vitórias"
  },
  Task_79315_Desc = {
    Text = "Usar \"Despertar das Montanhas\" para obter 3 vitórias"
  },
  Task_79316_Desc = {
    Text = "Use \"Pequeno Desejo\" para obter 3 vitórias"
  },
  Task_79317_Desc = {
    Text = "Usar \"Nascimento da Alma\" para obter 1 vitória"
  },
  Task_79318_Desc = {
    Text = "Usar \"Chamado do Mar Profundo\" para obter 6 vitórias"
  },
  Task_79319_Desc = {
    Text = "Usar \"Banquete da Podridão\" para obter 6 vitórias"
  },
  Task_79320_Desc = {
    Text = "Usar \"Proteção das Estrelas\" para obter 3 vitórias"
  },
  Task_79321_Desc = {
    Text = "Usar \"Banquete da Podridão\" para obter 3 vitórias"
  },
  Task_79322_Desc = {
    Text = "Usar \"A Resposta da Porta\" para obter 1 vitória"
  },
  Task_79323_Desc = {
    Text = "Usar \"Báculo do Pastor\" para obter 6 vitórias"
  },
  Task_79324_Desc = {
    Text = "Usar \"Chamado do Mar Profundo\" para obter 1 vitória"
  },
  Task_79325_Desc = {
    Text = "Usar \"Chamado do Mar Profundo\" para obter 3 vitórias"
  },
  Task_79326_Desc = {
    Text = "Usar \"Peste do Nada\" para obter 3 vitórias"
  },
  Task_79327_Desc = {
    Text = "Usar \"Ode à Primavera\" para obter 6 vitórias"
  },
  Task_79328_Desc = {
    Text = "Usar \"Um Tiro\" para obter 1 vitória"
  },
  Task_79329_Desc = {
    Text = "Usar \"Ritual Imortal\" para obter 3 vitórias"
  },
  Task_79330_Desc = {
    Text = "Usar \"Porta da Taverna\" para obter 1 vitória"
  },
  Task_79331_Desc = {
    Text = "Usar \"Obsessão Eterna\" para obter 3 vitórias"
  },
  Task_79332_Desc = {
    Text = "Use \"Pequeno Desejo\" para obter 1 vitória"
  },
  Task_79333_Desc = {
    Text = "Usar \"A Resposta da Porta\" para obter 6 vitórias"
  },
  Task_79334_Desc = {
    Text = "Usar \"Trono de Pedra Azul\" para obter 6 vitórias"
  },
  Task_79335_Desc = {
    Text = "Usar \"Proteção das Estrelas\" para obter 1 vitória"
  },
  Task_79336_Desc = {
    Text = "Usar \"Despertar das Montanhas\" para obter 6 vitórias"
  },
  Task_79337_Desc = {
    Text = "Conquiste 6 vitórias usando \"Sol Caído\""
  },
  Task_79338_Desc = {
    Text = "Usar \"Primavera de Akut\" para obter 6 vitórias"
  },
  Task_79339_Desc = {
    Text = "Usar \"Sabedoria do Rato\" para obter 6 vitórias"
  },
  Task_79340_Desc = {
    Text = "Use \"Gula\" para obter 6 vitórias"
  },
  Task_79341_Desc = {
    Text = "Usar \"Ritual da Imortalidade\" para obter 6 vitórias"
  },
  Task_79342_Desc = {
    Text = "Usar \"Ritual do Mar\" para obter 6 vitórias"
  },
  Task_79343_Desc = {
    Text = "Usar \"Injeção de Proteção\" para obter uma vitória"
  },
  Task_79344_Desc = {
    Text = "Usar \"Injeção de Proteção\" para obter 3 vitórias"
  },
  Task_79345_Desc = {
    Text = "Usar \"Porta da Taverna\" para obter 3 vitórias"
  },
  Task_79346_Desc = {
    Text = "Usar \"Flores e Poemas do Passado\" para obter 3 vitórias"
  },
  Task_79347_Desc = {
    Text = "Usar \"Gire, Gire\" para obter 1 vitória"
  },
  Task_79348_Desc = {
    Text = "Usar \"Chapéu de Bruxa\" para obter 6 vitórias"
  },
  Task_79349_Desc = {
    Text = "Usar \"Porta de Retrocesso Transcendente\" para obter 3 vitórias"
  },
  Task_79350_Desc = {
    Text = "Usar \"Quarto Movimento\" para obter 6 vitórias"
  },
  Task_79351_Desc = {
    Text = "Usar \"Trono de Pedra Azul\" para obter 1 vitória"
  },
  Task_79352_Desc = {
    Text = "Usar \"Quarto Movimento\" para obter 1 vitória"
  },
  Task_79353_Desc = {
    Text = "Usar \"Porta da Taverna\" para obter 6 vitórias"
  },
  Task_79354_Desc = {
    Text = "Usar \"Peste do Nada\" para obter 6 vitórias"
  },
  Task_79355_Desc = {
    Text = "Usar \"Um Tiro\" para obter 6 vitórias"
  },
  Task_79356_Desc = {
    Text = "Usar \"Chapéu de Bruxa\" para obter 1 vitória"
  },
  Task_79357_Desc = {
    Text = "Usar \"Gire, Gire\" para obter 3 vitórias"
  },
  Task_79358_Desc = {
    Text = "Usar \"Banquete da Podridão\" para obter 1 vitória"
  },
  Task_79359_Desc = {
    Text = "Usar \"Trono de Pedra Azul\" para obter 3 vitórias"
  },
  Task_79360_Desc = {
    Text = "Usar \"Beijo Ardente\" para obter 3 vitórias"
  },
  Task_79361_Desc = {
    Text = "Usar \"Nascimento da Alma\" para obter 3 vitórias"
  },
  Task_79362_Desc = {
    Text = "Usar \"Obsessão Eterna\" para obter 1 vitória"
  },
  Task_79363_Desc = {
    Text = "Usar \"Porta de Retrocesso Transcendente\" para obter 1 vitória"
  },
  Task_79364_Desc = {
    Text = "Usar \"Beijo Ardente\" para obter 1 vitória"
  },
  Task_79365_Desc = {
    Text = "Usar \"Flores e Poemas do Passado\" para obter 6 vitórias"
  },
  Task_79366_Desc = {
    Text = "Usar \"Proteção das Estrelas\" para obter 6 vitórias"
  },
  Task_79367_Desc = {
    Text = "Usar \"Ode à Primavera\" para obter uma vitória"
  },
  Task_79368_Desc = {
    Text = "Usar \"Iluminação das Montanhas\" para obter 1 vitória"
  },
  Task_79369_Desc = {
    Text = "Usar \"Primavera de Akut\" para obter 3 vitórias"
  },
  Task_79370_Desc = {
    Text = "Usar \"Injeção de Proteção\" para obter 6 vitórias"
  },
  Task_79371_Desc = {
    Text = "Usar \"Chapéu de Bruxa\" para obter 3 vitórias"
  },
  Task_79372_Desc = {
    Text = "Usar o \"Ritual do Mar\" para obter 3 vitórias"
  },
  Task_79373_Desc = {
    Text = "Usar \"Atravessar a Porta de Retorno\" para obter 6 vitórias"
  },
  Task_79374_Desc = {
    Text = "Usar \"Primeiro Encontro Branco\" para obter 6 vitórias"
  },
  Task_79375_Desc = {
    Text = "Usar \"Pequeno Desejo\" para obter 6 vitórias"
  },
  Task_79376_Desc = {
    Text = "Use \"Gula\" para obter 3 vitórias"
  },
  Task_79377_Desc = {
    Text = "Usar \"Ritual do Mar\" para obter 1 vitória"
  },
  Task_79378_Desc = {
    Text = "Usar \"Quarto Movimento\" para obter 3 vitórias"
  },
  Task_79379_Desc = {
    Text = "Use \"Gula\" para obter 1 vitória"
  },
  Task_79380_Desc = {
    Text = "Usar \"A Resposta da Porta\" para obter 3 vitórias"
  },
  Task_79381_Desc = {
    Text = "Usar \"Flores e Poemas do Passado\" para obter 1 vitória"
  },
  Task_79382_Desc = {
    Text = "Usar \"Báculo do Pastor\" para obter 1 vitória"
  },
  Task_79383_Desc = {
    Text = "Usar \"Um Disparo\" para obter 3 vitórias"
  },
  Task_79384_Desc = {
    Text = "Usar \"Nascimento da Alma\" para obter 6 vitórias"
  },
  Task_79385_Desc = {
    Text = "Usar \"Primavera de Akut\" para obter uma vitória"
  },
  Task_79386_Desc = {
    Text = "Usar \"Obsessão Eterna\" para obter 6 vitórias"
  },
  Task_79387_Desc = {
    Text = "Usar \"Ode à Primavera\" para obter 3 vitórias"
  },
  Task_79483_Desc = {
    Text = "Cura do Medo · Domínio"
  },
  Task_79484_Desc = {
    Text = "Use duas vezes um despertador do Domínio do Mar Profundo na \"Cura do Medo\""
  },
  Task_79485_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer em \"Cura do Medo\" uma vez"
  },
  Task_79486_Desc = {
    Text = "Concluir qualquer dificuldade de \"Clínica de Memória\""
  },
  Task_79487_Desc = {
    Text = "Use o despertador do Ultra Domínio para vencer em \"Cura do Medo\" duas vezes"
  },
  Task_79488_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer em \"Cura do Medo\" uma vez"
  },
  Task_79489_Desc = {
    Text = "Completar o nível de loucura de\"renascimento\""
  },
  Task_79490_Desc = {
    Text = "Cura do Medo · Concluir Fase"
  },
  Task_79491_Desc = {
    Text = "Concluir qualquer dificuldade de \"Mariposa do Fogo\""
  },
  Task_79492_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer em \"Cura do Medo\" uma vez"
  },
  Task_79493_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer em \"Cura do Medo\" duas vezes"
  },
  Task_79494_Desc = {
    Text = "Concluir qualquer dificuldade de \"Renascimento\""
  },
  Task_79495_Desc = {
    Text = "Concluir \"Mundo em Chamas\" no modo de dificuldade Loucura"
  },
  Task_79496_Desc = {
    Text = "Completar o nível de loucura de\"hora do sonho invasor\""
  },
  Task_79497_Desc = {
    Text = "Concluir qualquer dificuldade de \"Clínica de Memória\""
  },
  Task_79498_Desc = {
    Text = "Concluir qualquer dificuldade de \"Mariposa do Fogo\""
  },
  Task_79499_Desc = {
    Text = "Concluir qualquer dificuldade de \"Mundo em Chamas\""
  },
  Task_79500_Desc = {
    Text = "Cura do Medo · Loucura"
  },
  Task_79501_Desc = {
    Text = "Concluir qualquer dificuldade de \"Mundo em Chamas\""
  },
  Task_79502_Desc = {
    Text = "Concluir qualquer dificuldade de \"Momento do Sonho Invasor\""
  },
  Task_79503_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer em \"Cura do Medo\" uma vez"
  },
  Task_79504_Desc = {
    Text = "Use duas vezes um despertador do Domínio do Caos na \"Cura do Medo\""
  },
  Task_79505_Desc = {
    Text = "Concluir qualquer dificuldade de \"Renascimento\""
  },
  Task_79506_Desc = {
    Text = "Completar o nível de loucura da\"Mariposa do fogo\""
  },
  Task_79507_Desc = {
    Text = "Completar todas as tarefas de \"Cura do Medo · Concluir\""
  },
  Task_79508_Desc = {
    Text = "Concluir qualquer dificuldade de \"Momento do Sonho Invasor\""
  },
  Task_79509_Desc = {
    Text = "Completar o nível de loucura da\"Clínica de Memória\""
  },
  Task_79747_Desc = {
    Text = "Obter Clementine"
  },
  Task_79747_Name = {
    Text = "Obter Clementine"
  },
  Task_80218_Desc = {
    Text = "Derrota o \"Morador\" que está bloqueando o caminho"
  },
  Task_80218_Name = {Text = "Alvo"},
  Task_80219_Desc = {
    Text = "Impedir o \"Ritual da Vida\""
  },
  Task_80219_Name = {Text = "Alvo"},
  Task_80220_Desc = {
    Text = "Projeção do universo @2 destruído"
  },
  Task_80220_Name = {Text = "Alvo"},
  Task_80221_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_80221_Name = {
    Text = "Aprovação perfeita"
  },
  Task_80222_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_80222_Name = {
    Text = "Aprovação perfeita"
  },
  Task_80223_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_80223_Name = {
    Text = "Aprovação perfeita"
  },
  Task_80224_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_80224_Name = {
    Text = "Aprovação perfeita"
  },
  Task_80225_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_80225_Name = {
    Text = "Aprovação perfeita"
  },
  Task_80226_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_80226_Name = {
    Text = "Aprovação perfeita"
  },
  Task_80227_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_80227_Name = {
    Text = "Aprovação perfeita"
  },
  Task_80228_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_80228_Name = {
    Text = "Aprovação perfeita"
  },
  Task_80229_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_80229_Name = {
    Text = "Aprovação perfeita"
  },
  Task_80230_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_80230_Name = {
    Text = "Aprovação perfeita"
  },
  Task_80231_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_80231_Name = {
    Text = "Aprovação perfeita"
  },
  Task_80232_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_80232_Name = {
    Text = "Aprovação perfeita"
  },
  Task_80233_Desc = {
    Text = "Confirmar \"Ramona\""
  },
  Task_80233_Name = {Text = "Alvo"},
  Task_80234_Desc = {
    Text = "Evite ser capturado pela patrulha"
  },
  Task_80234_Name = {Text = "Alvo"},
  Task_80235_Desc = {
    Text = "Desvencilhar-se das \"Clementines\""
  },
  Task_80235_Name = {Text = "Alvo"},
  Task_80236_Desc = {
    Text = "Ir para o consultório da Clementine"
  },
  Task_80236_Name = {Text = "Alvo"},
  Task_80237_Desc = {
    Text = "Volte para casa"
  },
  Task_80237_Name = {Text = "Alvo"},
  Task_80238_Desc = {
    Text = "Impedir a \"contenção\" de Herbert"
  },
  Task_80238_Name = {Text = "Alvo"},
  Task_80239_Desc = {
    Text = "Livrar-se da perseguição do doutor"
  },
  Task_80239_Name = {Text = "Alvo"},
  Task_80240_Desc = {
    Text = "Aprofunde-se na memória de Albino"
  },
  Task_80240_Name = {Text = "Alvo"},
  Task_80241_Desc = {
    Text = "Controle o paciente enfurecido"
  },
  Task_80241_Name = {Text = "Alvo"},
  Task_80286_Desc = {
    Text = "Concluir o Capítulo 2 do Capítulo das Estrelas 2-9"
  },
  Task_80287_Desc = {
    Text = "Concluir o Capítulo 2 do Capítulo das Estrelas, 2-6, na Dificuldade"
  },
  Task_80288_Desc = {
    Text = "Concluir o evento de investigação\"@1@2\""
  },
  Task_80288_Desc2 = {
    Text = "Concluir o evento de investigação\"Metamorfose\""
  },
  Task_80288_Name2 = {
    Text = "Ouça o zumbido do universo"
  },
  Task_80289_Desc = {
    Text = "Concluir o evento de investigação\"Metamorfose\"em dificuldade difícil"
  },
  Task_80289_Name = {
    Text = "Ouça o zumbido do universo·Difícil"
  },
  Task_80290_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_80291_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_80292_Desc = {
    Text = "Concluir Capítulo das Estrelas 2-18"
  },
  Task_80293_Desc = {
    Text = "Concluir o Capítulo 2 do Capítulo das Estrelas \"Metamorfose\" na Dificuldade"
  },
  Task_80294_Desc = {
    Text = "Concluir o Capítulo 2 do Capítulo das Estrelas, 2-6, na Dificuldade"
  },
  Task_80295_Desc = {
    Text = "Ressoe 9 vezes no evento de investigação \"@1@2\""
  },
  Task_80295_Desc2 = {
    Text = "Resonou 9 vezes no evento de investigação \"Metamorfose\""
  },
  Task_80295_Name2 = {
    Text = "Eco da evolução III"
  },
  Task_80296_Desc = {
    Text = "Ressoe 6 vezes no evento de investigação \"@1@2\""
  },
  Task_80296_Desc2 = {
    Text = "Resonou 6 vezes no evento de investigação \"Metamorfose\""
  },
  Task_80296_Name2 = {
    Text = "Eco da evolução II"
  },
  Task_80297_Desc = {
    Text = "Ressoe 3 vezes no evento de investigação \"@1@2\""
  },
  Task_80297_Desc2 = {
    Text = "Ressoe 3 vezes no evento de investigação \"Metamorfose\""
  },
  Task_80297_Name2 = {
    Text = "Eco da evolução"
  },
  Task_80298_Desc = {
    Text = "Concluir o Capítulo 2 do Capítulo das Estrelas 2-9"
  },
  Task_80299_Desc = {
    Text = "Ressoe 11 vezes no evento de investigação \"@1@2\""
  },
  Task_80299_Desc2 = {
    Text = "Resonou 11 vezes no evento de investigação \"Metamorfose\""
  },
  Task_80299_Name2 = {
    Text = "Eco da evolução IV"
  },
  Task_80300_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_80301_Desc = {
    Text = "Concluir Capítulo das Estrelas 2-18"
  },
  Task_80302_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_80303_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_80304_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_80305_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_80306_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_80307_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_80309_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_80310_Desc = {
    Text = "Concluir o Capítulo 2 do Capítulo das Estrelas \"Metamorfose\" na Dificuldade"
  },
  Task_80419_Name = {
    Text = "Reconcluir Crônica das Estrelas 2-18"
  },
  Task_80433_Desc = {
    Text = "Complete 10 vitórias nesta temporada"
  },
  Task_80433_Name = {
    Text = "10 vitórias"
  },
  Task_80434_Desc = {
    Text = "Complete 6 vitórias nesta temporada"
  },
  Task_80434_Name = {
    Text = "6 vitórias"
  },
  Task_80435_Desc = {
    Text = "Complete 3 vitórias nesta temporada"
  },
  Task_80435_Name = {
    Text = "3 vitórias"
  },
  Task_80436_Desc = {
    Text = "Complete 1 vitória nesta temporada"
  },
  Task_80436_Name = {Text = "1 vitória"},
  Task_80993_Desc = {
    Text = "Ferramentas de limpeza atingiram"
  },
  Task_80994_Desc = {
    Text = "Concluir qualquer missão 3"
  },
  Task_80994_Name = {
    Text = "Limpeza de hoje concluída!"
  },
  Task_80995_Desc = {
    Text = "Recompensa do evento"
  },
  Task_80996_Desc = {
    Text = "Ferramentas de limpeza atingiram"
  },
  Task_80997_Desc = {
    Text = "Gaste 100000 rosa dourada"
  },
  Task_80997_Name = {
    Text = "Organização da mochila"
  },
  Task_80998_Desc = {
    Text = "Ferramentas de limpeza atingiram"
  },
  Task_80999_Desc = {
    Text = "Ferramentas de limpeza atingiram"
  },
  Task_81000_Desc = {
    Text = "Login acumulado 6 dias"
  },
  Task_81001_Desc = {
    Text = "Concluir qualquer operação de investigação 1 vez"
  },
  Task_81001_Name = {
    Text = "Recordar e Limpar"
  },
  Task_81002_Desc = {
    Text = "Login acumulado 3 dias"
  },
  Task_81003_Desc = {
    Text = "Ferramentas de limpeza atingiram"
  },
  Task_81004_Desc = {
    Text = "Ferramentas de limpeza atingiram"
  },
  Task_81005_Desc = {
    Text = "Ferramentas de limpeza atingiram"
  },
  Task_81006_Desc = {
    Text = "Missão do Evento"
  },
  Task_81007_Desc = {
    Text = "Conclua 1 Traphase"
  },
  Task_81007_Name = {
    Text = "Desinfecção dimensional"
  },
  Task_81008_Desc = {
    Text = "Login acumulado 5 dias"
  },
  Task_81009_Desc = {
    Text = "Login acumulado 7 dias"
  },
  Task_81010_Desc = {
    Text = "Ferramentas de limpeza atingiram"
  },
  Task_81011_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_81012_Desc = {
    Text = "Login acumulado 4 dias"
  },
  Task_81013_Desc = {
    Text = "Login acumulado 2 dias"
  },
  Task_81014_Desc = {
    Text = "Ferramentas de limpeza atingiram"
  },
  Task_81015_Desc = {
    Text = "Ferramentas de limpeza atingiram"
  },
  Task_81016_Desc = {
    Text = "Consumir 180 Menofim nas Ruínas da Corrosão de Fusão"
  },
  Task_81016_Name = {
    Text = "Limpeza da Corrosão"
  },
  Task_81017_Desc = {
    Text = "7 dias de login"
  },
  Task_81018_Desc = {
    Text = "Concluir 1 vez o Mergulho Fantasmal"
  },
  Task_81018_Name = {
    Text = "Ventilação dos Sonhos"
  },
  Task_81083_Desc = {
    Text = "Mergulho no Mar Profundo · Loucura"
  },
  Task_81084_Desc = {
    Text = "Concluir qualquer dificuldade de \"Elegia Final\""
  },
  Task_81085_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer em \"Navegação no Mar Sombrio\" duas vezes"
  },
  Task_81086_Desc = {
    Text = "Concluir qualquer dificuldade de \"Bússola Desgastada\""
  },
  Task_81087_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer 1 vez em \"Navegação Misteriosa do Mar Profundo\""
  },
  Task_81088_Desc = {
    Text = "Concluir qualquer dificuldade de \"Elegia Final\""
  },
  Task_81089_Desc = {
    Text = "Completar o nível de dificuldade \"Loucura\" de «Manual do Navegador»"
  },
  Task_81090_Desc = {
    Text = "Completar o nível de loucura de \"Luz de Navegação\""
  },
  Task_81091_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer em \"Navegação Misteriosa do Mar Profundo\" duas vezes"
  },
  Task_81092_Desc = {
    Text = "Completar o nível de loucura do\"Sextante Antigo\""
  },
  Task_81093_Desc = {
    Text = "Conclua o percurso \"Última Navegação\" de O Errante"
  },
  Task_81094_Desc = {
    Text = "Concluir \"Bússola Desgastada\" no nível de dificuldade Loucura"
  },
  Task_81095_Desc = {
    Text = "Concluir qualquer dificuldade de \"Luz de Navegação\""
  },
  Task_81096_Desc = {
    Text = "Concluir qualquer dificuldade de \"Bússola Desgastada\""
  },
  Task_81097_Desc = {
    Text = "Conclua todas as conquistas de \"Navegação nas Profundezas - Finalizada\""
  },
  Task_81098_Desc = {
    Text = "Concluir qualquer dificuldade de \"Luz de Navegação\""
  },
  Task_81099_Desc = {
    Text = "Concluir \"Trajetória Estelar\" no nível de dificuldade Insano"
  },
  Task_81100_Desc = {
    Text = "Concluir qualquer dificuldade de \"Trajetória Estelar\""
  },
  Task_81101_Desc = {
    Text = "Concluir qualquer dificuldade de \"Bandeira de Sinalização\""
  },
  Task_81102_Desc = {
    Text = "Concluir qualquer dificuldade de \"Bandeira de Sinalização\""
  },
  Task_81103_Desc = {
    Text = "Concluir qualquer dificuldade de \"Sextante Antigo\""
  },
  Task_81104_Desc = {
    Text = "Concluir qualquer dificuldade de \"Carta Marítima Antiga\""
  },
  Task_81105_Desc = {
    Text = "Concluir \"Bandeira de Sinalização\" no nível de dificuldade insano"
  },
  Task_81106_Desc = {
    Text = "Concluir qualquer dificuldade de \"Manual do Navegador\""
  },
  Task_81107_Desc = {
    Text = "Concluir qualquer dificuldade de \"Manual do Navegador\""
  },
  Task_81108_Desc = {
    Text = "Concluir qualquer dificuldade de \"Disco Estelar Manchado\""
  },
  Task_81109_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer uma vez em \"Navegação Misteriosa do Mar Profundo\""
  },
  Task_81110_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer 1 vez em \"Navegação Misteriosa do Mar Profundo\""
  },
  Task_81111_Desc = {
    Text = "Completar o nível de loucura de\"Elegia Final\""
  },
  Task_81112_Desc = {
    Text = "Mistério do Mar Profundo · Conclusão"
  },
  Task_81113_Desc = {
    Text = "Concluir qualquer dificuldade de \"Trajetória Estelar\""
  },
  Task_81114_Desc = {
    Text = "Concluir qualquer dificuldade de \"Mapa Marítimo Antigo\""
  },
  Task_81115_Desc = {
    Text = "Concluir \"Mapa Antigo do Mar\" no nível de dificuldade \"Loucura\""
  },
  Task_81116_Desc = {
    Text = "Completar o nível de loucura \"Disco Estelar Manchado\""
  },
  Task_81117_Desc = {
    Text = "Concluir qualquer dificuldade de \"Sextante Antigo\""
  },
  Task_81118_Desc = {
    Text = "Concluir qualquer dificuldade de \"Disco Estelar Manchado\""
  },
  Task_81119_Desc = {
    Text = "Navegação nas Profundezas Misteriosas · Domínio"
  },
  Task_81120_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer duas vezes em \"Navegação Misteriosa do Mar Profundo\""
  },
  Task_81121_Desc = {
    Text = "Use o despertador do Domínio da Carne para vencer em \"Navegação no Mar Sombrio\" duas vezes"
  },
  Task_81122_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer uma vez em \"Navegação Misteriosa do Mar Profundo\""
  },
  Task_81481_Desc = {
    Text = "Derrotar a \"projeção do universo @2\" sem a ajuda de Roda em Torno de Ramona."
  },
  Task_81481_Name = {
    Text = "Ouça o zumbido do universo · Esconder"
  },
  Task_81772_Name = {
    Text = "Derrote o BOSS 1 N vezes"
  },
  Task_81773_Name = {
    Text = "Derrote o BOSS 7 N vezes"
  },
  Task_81774_Name = {
    Text = "Matar todos os BOSS"
  },
  Task_81775_Name = {
    Text = "Derrote o BOSS 3 N vezes"
  },
  Task_81776_Name = {
    Text = "Derrote o BOSS 2 N vezes"
  },
  Task_81777_Name = {
    Text = "Derrote o BOSS 6 N vezes"
  },
  Task_81778_Name = {
    Text = "Derrote o BOSS 4 N vezes"
  },
  Task_81779_Name = {
    Text = "Derrote o BOSS 5 N vezes"
  },
  Task_84111_Name = {
    Text = "Reconcluir o nível secundário normal 4 de Kupersante"
  },
  Task_84143_Desc = {
    Text = "Login acumulado 2 dias"
  },
  Task_84144_Desc = {
    Text = "Login acumulado 3 dias"
  },
  Task_84145_Desc = {
    Text = "Login acumulado 2 dias"
  },
  Task_84146_Desc = {
    Text = "Login acumulado 5 dias"
  },
  Task_84147_Desc = {
    Text = "Login acumulado 8 dias"
  },
  Task_84148_Desc = {
    Text = "Login acumulado 2 dias"
  },
  Task_84149_Desc = {
    Text = "Login acumulado 5 dias"
  },
  Task_84150_Desc = {
    Text = "Login acumulado 10 dias"
  },
  Task_84151_Desc = {
    Text = "Login acumulado 5 dias"
  },
  Task_84152_Desc = {
    Text = "Login acumulado 10 dias"
  },
  Task_84153_Desc = {
    Text = "Login acumulado 4 dias"
  },
  Task_84154_Desc = {
    Text = "Login acumulado 9 dias"
  },
  Task_84155_Desc = {
    Text = "Login acumulado 3 dias"
  },
  Task_84156_Desc = {
    Text = "Login acumulado 6 dias"
  },
  Task_84157_Desc = {
    Text = "Login acumulado 2 dias"
  },
  Task_84158_Desc = {
    Text = "Login acumulado 4 dias"
  },
  Task_84159_Desc = {
    Text = "Login acumulado 3 dias"
  },
  Task_84160_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_84161_Desc = {
    Text = "Login acumulado 7 dias"
  },
  Task_84162_Desc = {
    Text = "Login acumulado 5 dias"
  },
  Task_84163_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_84164_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_84165_Desc = {
    Text = "Login acumulado 8 dias"
  },
  Task_84166_Desc = {
    Text = "Login acumulado 7 dias"
  },
  Task_84167_Desc = {
    Text = "Login acumulado 4 dias"
  },
  Task_84168_Desc = {
    Text = "Login acumulado 6 dias"
  },
  Task_84169_Desc = {
    Text = "Login acumulado 4 dias"
  },
  Task_84170_Desc = {
    Text = "Login acumulado 9 dias"
  },
  Task_84171_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_84172_Desc = {
    Text = "Login acumulado 3 dias"
  },
  Task_84323_Desc = {
    Text = "Complete 3 vitórias nesta temporada"
  },
  Task_84323_Name = {
    Text = "3 vitórias"
  },
  Task_84324_Desc = {
    Text = "Complete 6 vitórias nesta temporada"
  },
  Task_84324_Name = {
    Text = "6 vitórias"
  },
  Task_84325_Desc = {
    Text = "Complete 1 vitória nesta temporada"
  },
  Task_84325_Name = {Text = "1 vitória"},
  Task_84326_Desc = {
    Text = "Complete 10 vitórias nesta temporada"
  },
  Task_84326_Name = {
    Text = "10 vitórias"
  },
  Task_84349_Desc = {
    Text = "Concluir a Navegação na consciência \"Última navegação\""
  },
  Task_84349_Name = {
    Text = "Perseguindo Estrelas e a Orientação do Abismo"
  },
  Task_88945_Desc = {
    Text = "Concluir qualquer dificuldade de \"Romper a jaula\""
  },
  Task_88946_Desc = {
    Text = "Concluir a fase \"Paisagem dos sonhos - Além do horizonte I\""
  },
  Task_88947_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer em \"Voo sobre o Céu Azul\" duas vezes"
  },
  Task_88948_Desc = {
    Text = "Concluir qualquer dificuldade de \"Jornada Solitária\""
  },
  Task_88949_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer em \"Voo sobre o Céu Azul\" uma vez"
  },
  Task_88950_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer em \"Voo sobre o Céu Azul\" uma vez"
  },
  Task_88951_Desc = {
    Text = "Concluir qualquer dificuldade de \"Mensageiro da Vela\""
  },
  Task_88952_Desc = {
    Text = "Completar o nível de loucura \"Romper a jaula\""
  },
  Task_88953_Desc = {
    Text = "Concluir qualquer dificuldade de \"Romper a jaula\""
  },
  Task_88954_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer em \"Voo sobre o Céu Azul\" uma vez"
  },
  Task_88955_Desc = {
    Text = "Concluir \"Liberdade e Morte\" no nível de dificuldade Loucura"
  },
  Task_88956_Desc = {
    Text = "Concluir qualquer dificuldade de \"Jornada Solitária\""
  },
  Task_88957_Desc = {
    Text = "Voo pelo céu azul · Loucura"
  },
  Task_88958_Desc = {
    Text = "Concluir qualquer dificuldade de \"Liberdade e Morte\""
  },
  Task_88959_Desc = {
    Text = "Concluir qualquer dificuldade de \"Liberdade e Morte\""
  },
  Task_88960_Desc = {
    Text = "Concluir qualquer dificuldade de \"Areia Infinita\""
  },
  Task_88961_Desc = {
    Text = "Completar todas as conquistas de \"Voo pelo céu azul · Finalizar\""
  },
  Task_88962_Desc = {
    Text = "Concluir qualquer dificuldade de \"Mensageiro da Vela\""
  },
  Task_88963_Desc = {
    Text = "Completar o nível de loucura de\"Areia Infinita\""
  },
  Task_88964_Desc = {
    Text = "Completar o nível de loucura de\"insano\""
  },
  Task_88965_Desc = {
    Text = "Completar o nível de loucura de\"sonho de ontem\""
  },
  Task_88966_Desc = {
    Text = "Completar o nível de dificuldade \"Loucura\" de\"Jornada Solitária\""
  },
  Task_88967_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer em \"Voo sobre o Céu Azul\" duas vezes"
  },
  Task_88968_Desc = {
    Text = "Concluir qualquer dificuldade de \"Sonho de Ontem\""
  },
  Task_88969_Desc = {
    Text = "Voo pelo céu azul · Reino"
  },
  Task_88970_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer em \"Voo sobre o Céu Azul\" duas vezes"
  },
  Task_88971_Desc = {
    Text = "Voo pelo céu azul · Concluir fase"
  },
  Task_88972_Desc = {
    Text = "Concluir qualquer dificuldade de \"Areia Infinita\""
  },
  Task_88973_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer em \"Voo sobre o Céu Azul\" uma vez"
  },
  Task_88974_Desc = {
    Text = "Concluir qualquer dificuldade de \"Tolo\""
  },
  Task_88975_Desc = {
    Text = "Concluir \"Mensageiro da Vela\" na dificuldade de loucura"
  },
  Task_88976_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer em \"Voo sobre o Céu Azul\" duas vezes"
  },
  Task_88977_Desc = {
    Text = "Concluir qualquer dificuldade de \"Sonho de Ontem\""
  },
  Task_88978_Desc = {
    Text = "Concluir qualquer dificuldade de \"Tolo\""
  },
  Task_89577_Desc = {
    Text = "Login acumulado 12 dias"
  },
  Task_89578_Desc = {
    Text = "Login acumulado 15 dias"
  },
  Task_89579_Desc = {
    Text = "Login acumulado 2 dias"
  },
  Task_89580_Desc = {
    Text = "Login acumulado 10 dias"
  },
  Task_89581_Desc = {
    Text = "Login acumulado 11 dias"
  },
  Task_89582_Desc = {
    Text = "Login acumulado 3 dias"
  },
  Task_89583_Desc = {
    Text = "Login acumulado 6 dias"
  },
  Task_89584_Desc = {
    Text = "Login acumulado 16 dias"
  },
  Task_89585_Desc = {
    Text = "Login acumulado 4 dias"
  },
  Task_89586_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_89587_Desc = {
    Text = "Login acumulado 7 dias"
  },
  Task_89588_Desc = {
    Text = "Login acumulado 14 dias"
  },
  Task_89589_Desc = {
    Text = "Login acumulado 8 dias"
  },
  Task_89590_Desc = {
    Text = "Login acumulado 5 dias"
  },
  Task_89591_Desc = {
    Text = "Login acumulado 13 dias"
  },
  Task_89592_Desc = {
    Text = "Login acumulado 9 dias"
  },
  Task_89844_Desc = {
    Text = "Despertar do pacto da trilha do destino pela primeira vez ({s1}/1)"
  },
  Task_89844_Name = {
    Text = "Concluir missão para receber Voucher de Roupa Fantasma"
  },
  Task_89845_Desc = {
    Text = "7 dias de login({s1}/7)"
  },
  Task_89845_Name = {
    Text = "Concluir missão para receber Voucher de Roupa Fantasma"
  },
  Task_89846_Desc = {
    Text = "Repelir o cardume de marés anômalas ({s1}/30)"
  },
  Task_89846_Name = {
    Text = "Concluir missão para receber Voucher de Roupa Fantasma"
  },
  Task_90036_Desc = {
    Text = "Complete 6 vitórias nesta temporada"
  },
  Task_90036_Name = {
    Text = "6 vitórias"
  },
  Task_90037_Desc = {
    Text = "Complete 3 vitórias nesta temporada"
  },
  Task_90037_Name = {
    Text = "3 vitórias"
  },
  Task_90038_Desc = {
    Text = "Complete 10 vitórias nesta temporada"
  },
  Task_90038_Name = {
    Text = "10 vitórias"
  },
  Task_90039_Desc = {
    Text = "Complete 1 vitória nesta temporada"
  },
  Task_90039_Name = {Text = "1 vitória"},
  Task_90495_Desc = {
    Text = "Concluir Ensino prático·Pensamentos do Caos"
  },
  Task_90495_Name = {
    Text = "Ideação do Caos"
  },
  Task_90866_Desc = {
    Text = "Texto temporário Ⅰ"
  },
  Task_90867_Desc = {
    Text = "Miríade de Desejos I"
  },
  Task_90869_Desc = {
    Text = "Elegia do Crânio VII"
  },
  Task_90871_Desc = {
    Text = "Destino Conjugado III"
  },
  Task_90872_Desc = {
    Text = "Elegia do Crânio I"
  },
  Task_90873_Desc = {
    Text = "Miríade de Desejos V"
  },
  Task_90874_Desc = {
    Text = "Texto temporário Ⅵ"
  },
  Task_90876_Desc = {
    Text = "Texto temporário · Gratuito"
  },
  Task_90877_Desc = {
    Text = "Elegia do Crânio – Grátis"
  },
  Task_90878_Desc = {
    Text = "Elegia do Crânio VI"
  },
  Task_90879_Desc = {
    Text = "Miríade de Desejos IV"
  },
  Task_90880_Desc = {
    Text = "Miríade de Desejos: Gratuito"
  },
  Task_90881_Desc = {
    Text = "Elegia do Crânio III"
  },
  Task_90882_Desc = {
    Text = "Caminho Conjugado II"
  },
  Task_90884_Desc = {
    Text = "Elegia do Crânio V"
  },
  Task_90887_Desc = {
    Text = "Caminho Conjugado VI"
  },
  Task_90888_Desc = {
    Text = "Destino ConjugadoIV"
  },
  Task_90889_Desc = {
    Text = "Elegia do Crânio IV"
  },
  Task_90890_Desc = {
    Text = "Destino Conjugado V"
  },
  Task_90891_Desc = {
    Text = "Caminho Conjugado I"
  },
  Task_90892_Desc = {
    Text = "Miríade de Desejos III"
  },
  Task_90893_Desc = {
    Text = "Texto temporário Ⅱ"
  },
  Task_90895_Desc = {
    Text = "Destinos ConjugadosVII"
  },
  Task_90896_Desc = {
    Text = "Elegia do Crânio II"
  },
  Task_90897_Desc = {
    Text = "Texto temporário Ⅶ"
  },
  Task_90898_Desc = {
    Text = "Texto temporário Ⅴ"
  },
  Task_90899_Desc = {
    Text = "Texto temporário Ⅳ"
  },
  Task_90900_Desc = {
    Text = "Miríade de Desejos VI"
  },
  Task_90901_Desc = {
    Text = "Caminho Conjugado·Grátis"
  },
  Task_90902_Desc = {
    Text = "Miríade de Desejos II"
  },
  Task_90903_Desc = {
    Text = "Texto temporário Ⅲ"
  },
  Task_90904_Desc = {
    Text = "Miríade de Desejos VII"
  },
  Task_91028_Desc = {
    Text = "Completar o nível de loucura\"Coroa do Guerreiro\""
  },
  Task_91029_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer em \"Caça Sagrada\" uma vez"
  },
  Task_91030_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer em \"Caça Sagrada\" uma vez"
  },
  Task_91031_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer em \"Caça Sagrada\" uma vez"
  },
  Task_91032_Desc = {
    Text = "Use o despertador do Domínio da Carne para vencer em \"Caça Sagrada\" duas vezes"
  },
  Task_91033_Desc = {
    Text = "Caça Sagrada · Conclusão"
  },
  Task_91034_Desc = {
    Text = "Concluir qualquer dificuldade de \"Caçador Feroz\""
  },
  Task_91035_Desc = {
    Text = "Caça Sagrada · Loucura"
  },
  Task_91036_Desc = {
    Text = "Concluir qualquer dificuldade de \"Corneta de Expedição\""
  },
  Task_91037_Desc = {
    Text = "Concluir qualquer dificuldade de \"Cooperação e Sabedoria\""
  },
  Task_91038_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer em \"Caça Sagrada\" duas vezes"
  },
  Task_91039_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer em \"Caça Sagrada\" duas vezes"
  },
  Task_91040_Desc = {
    Text = "Concluir a paisagem dos sonhos \"Diário da Cozinha\""
  },
  Task_91041_Desc = {
    Text = "Concluir qualquer dificuldade de \"Coroa do Guerreiro\""
  },
  Task_91042_Desc = {
    Text = "Concluir qualquer dificuldade de \"Coroa do Guerreiro\""
  },
  Task_91043_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer em \"Caçada Sagrada\" uma vez"
  },
  Task_91044_Desc = {
    Text = "Concluir qualquer dificuldade de \"Triunfo Glorioso\""
  },
  Task_91045_Desc = {
    Text = "Concluir qualquer dificuldade de \"Caçador Feroz\""
  },
  Task_91046_Desc = {
    Text = "Completar o nível de dificuldade insana de \"Cooperação e Sabedoria\""
  },
  Task_91047_Desc = {
    Text = "Concluir qualquer dificuldade de \"Corneta de Expedição\""
  },
  Task_91048_Desc = {
    Text = "Concluir qualquer dificuldade de \"Cooperação e Sabedoria\""
  },
  Task_91049_Desc = {
    Text = "Concluir qualquer dificuldade de \"Triunfo Glorioso\""
  },
  Task_91050_Desc = {
    Text = "Completar todas as conquistas de \"Caça Sagrada · Finalizar\""
  },
  Task_91051_Desc = {
    Text = "Completar o nível de loucura da\"Corneta de Expedição\""
  },
  Task_91052_Desc = {
    Text = "Completar o nível de loucura\"Triunfo Glorioso\""
  },
  Task_91053_Desc = {
    Text = "Caça Sagrada · Domínio"
  },
  Task_91054_Desc = {
    Text = "Completar o nível de loucura\"Caçador Feroz\""
  },
  Task_91055_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer em \"Caçada Sagrada\" duas vezes"
  },
  Task_91129_Desc = {
    Text = "Nível atingiu o nível 20"
  },
  Task_91131_Desc = {
    Text = "Nível atingiu o nível 5"
  },
  Task_91149_Desc = {
    Text = "Nível atingiu o nível 15"
  },
  Task_91154_Desc = {
    Text = "Nível atingiu o nível 10"
  },
  Task_91332_Desc = {
    Text = "Derrote Dulesain"
  },
  Task_91332_Name = {Text = "Alvo"},
  Task_91333_Desc = {
    Text = "Derrote os invasores"
  },
  Task_91333_Name = {Text = "Alvo"},
  Task_91334_Desc = {
    Text = "Derrote a \"Marionete da Maré da Corrosão\" e proteja a Cidade dos Ossos"
  },
  Task_91334_Name = {Text = "Alvo"},
  Task_91335_Desc = {
    Text = "Derrote o marinheiro"
  },
  Task_91335_Name = {Text = "Alvo"},
  Task_91336_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_91336_Name = {
    Text = "Aprovação perfeita"
  },
  Task_91337_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_91337_Name = {
    Text = "Aprovação perfeita"
  },
  Task_91338_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_91338_Name = {
    Text = "Aprovação perfeita"
  },
  Task_91339_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_91339_Name = {
    Text = "Aprovação perfeita"
  },
  Task_91340_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_91340_Name = {
    Text = "Aprovação perfeita"
  },
  Task_91341_Desc = {
    Text = "Destruir a \"obra\" de Pikman"
  },
  Task_91341_Name = {Text = "Alvo"},
  Task_91342_Desc = {
    Text = "Derrote o inimigo e adentre a Cidadela do Rei dos Ghouls"
  },
  Task_91342_Name = {Text = "Alvo"},
  Task_91343_Desc = {
    Text = "Livrar-se da perseguição do Ghoul"
  },
  Task_91343_Name = {Text = "Alvo"},
  Task_91344_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_91344_Name = {
    Text = "Aprovação perfeita"
  },
  Task_91345_Desc = {
    Text = "Derrote o corpo dissoluto"
  },
  Task_91345_Name = {Text = "Alvo"},
  Task_91346_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_91346_Name = {
    Text = "Aprovação perfeita"
  },
  Task_91347_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_91347_Name = {
    Text = "Aprovação perfeita"
  },
  Task_91348_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_91348_Name = {
    Text = "Aprovação perfeita"
  },
  Task_91349_Desc = {
    Text = "Repele Golias e destrói o círculo mágico"
  },
  Task_91349_Name = {Text = "Alvo"},
  Task_91350_Desc = {
    Text = "Não acione o conhecimento emergencial"
  },
  Task_91350_Name = {
    Text = "Aprovação perfeita"
  },
  Task_91351_Desc = {
    Text = "Derrote o mordomo Fran"
  },
  Task_91351_Name = {Text = "Alvo"},
  Task_91357_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_91358_Desc = {
    Text = "Concluir o Capítulo das Estrelas 3-5"
  },
  Task_91359_Desc = {
    Text = "Concluir o evento de investigação\"@1@2\""
  },
  Task_91359_Desc2 = {
    Text = "Concluir o evento de investigação\"Banquete\""
  },
  Task_91359_Name2 = {
    Text = "Compartilhando uma Refeição com Ossos e Espíritos"
  },
  Task_91360_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_91361_Desc = {
    Text = "Concluir a Fase 3-5 do Capítulo 3 do Capítulo das Estrelas, na Dificuldade: Difícil"
  },
  Task_91362_Desc = {
    Text = "Concluir o Capítulo 3 do Capítulo das Estrelas \"Satisfação\" na Dificuldade"
  },
  Task_91363_Desc = {
    Text = "Concluir o evento de investigação\"Banquete\"em dificuldade difícil"
  },
  Task_91363_Name = {
    Text = "Compartilhando uma Refeição com Ossos e Espíritos · Difícil"
  },
  Task_91364_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_91365_Desc = {
    Text = "Concluir o Capítulo 3 do Capítulo das Estrelas \"Satisfação\""
  },
  Task_91366_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_91367_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_91368_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_91370_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_91371_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_91372_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_91373_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_91379_Desc = {
    Text = "Concluir a Fase 3-5 do Capítulo 3 do Capítulo das Estrelas, na Dificuldade: Difícil"
  },
  Task_91380_Desc = {
    Text = "Concluir o Capítulo das Estrelas 3-5"
  },
  Task_91381_Desc = {
    Text = "Concluir o Capítulo 3 do Capítulo das Estrelas \"Satisfação\" na Dificuldade"
  },
  Task_91382_Desc = {
    Text = "Concluir o Capítulo 3 do Capítulo das Estrelas \"Satisfação\""
  },
  Task_91436_Desc = {
    Text = "Complete 1 vitória nesta temporada"
  },
  Task_91436_Name = {Text = "1 vitória"},
  Task_91437_Desc = {
    Text = "Complete 3 vitórias nesta temporada"
  },
  Task_91437_Name = {
    Text = "3 vitórias"
  },
  Task_91438_Desc = {
    Text = "Complete 6 vitórias nesta temporada"
  },
  Task_91438_Name = {
    Text = "6 vitórias"
  },
  Task_91439_Desc = {
    Text = "Complete 10 vitórias nesta temporada"
  },
  Task_91439_Name = {
    Text = "10 vitórias"
  },
  Task_91720_Desc = {
    Text = "7 dias de login ({s1}/7)"
  },
  Task_91720_Name = {
    Text = "Concluir missão para receber Voucher de Roupa Fantasma"
  },
  Task_91721_Desc = {
    Text = "Completar todos os níveis de loucura ({s1}/5)"
  },
  Task_91721_Name = {
    Text = "Concluir missão para receber Voucher de Roupa Fantasma"
  },
  Task_91786_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer em \"Nascimento do Reino Divino\" duas vezes"
  },
  Task_91787_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer 2 vezes em \"Nascimento do Reino Divino\""
  },
  Task_91788_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer em \"Nascimento do Reino Divino\" duas vezes"
  },
  Task_91789_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer em \"Nascimento do Reino Divino\" duas vezes"
  },
  Task_94489_Desc = {
    Text = "Eleve seis personagens do caos ao nível 80"
  },
  Task_94489_Name = {
    Text = "Maestria em Domínios X"
  },
  Task_94490_Desc = {
    Text = "Eleve seis personagens do Mar Profundo ao nível 70"
  },
  Task_94490_Name = {
    Text = "Maestria em Domínios IX"
  },
  Task_94491_Desc = {
    Text = "Eleve seis personagens extradimensionais ao nível 70"
  },
  Task_94491_Name = {
    Text = "Maestria em Domínios IX"
  },
  Task_94492_Desc = {
    Text = "Eleve seis personagens da carne ao nível 80"
  },
  Task_94492_Name = {
    Text = "Maestria em Domínios X"
  },
  Task_94493_Desc = {
    Text = "Eleve seis personagens do Mar Profundo ao nível 80"
  },
  Task_94493_Name = {
    Text = "Maestria em Domínios X"
  },
  Task_94494_Desc = {
    Text = "Eleve seis personagens da carne ao nível 70"
  },
  Task_94494_Name = {
    Text = "Maestria em Domínios IX"
  },
  Task_94495_Desc = {
    Text = "Eleve seis personagens do caos ao nível 70"
  },
  Task_94495_Name = {
    Text = "Maestria em Domínios IX"
  },
  Task_94496_Desc = {
    Text = "Eleve seis personagens extradimensionais ao nível 80"
  },
  Task_94496_Name = {
    Text = "Maestria em Domínios X"
  },
  Task_94497_Desc = {
    Text = "Pode ser reivindicado após concluir todas as missões deste capítulo"
  },
  Task_94497_Name = {
    Text = "Maestria em Domínios X"
  },
  Task_94498_Desc = {
    Text = "Pode ser reivindicado após concluir todas as missões deste capítulo"
  },
  Task_94498_Name = {
    Text = "Maestria em Domínios IX"
  },
  Task_94613_Desc = {
    Text = "Concluir Ensino prático · Domínio Ultra"
  },
  Task_94613_Name = {
    Text = "O Domínio Ultra"
  },
  Task_94614_Desc = {
    Text = "Concluir Ensino prático · Colônia de Carne e sangue"
  },
  Task_94614_Name = {
    Text = "Propagação da Carne e sangue"
  },
  Task_94615_Desc = {
    Text = "Concluir Ensino prático·Toque do Mar Profundo"
  },
  Task_94615_Name = {
    Text = "Toque do Mar Profundo"
  },
  Task_94699_Desc = {
    Text = "Elegia do Crânio - Exclusivo por Tempo Limitado"
  },
  Task_94861_Desc = {
    Text = "Consumir 1800 pontos de menofim"
  },
  Task_94863_Desc = {
    Text = "Despertar acumulado 100 vezes"
  },
  Task_94865_Desc = {
    Text = "Usar assistência 3 vezes"
  },
  Task_94867_Desc = {
    Text = "Valor de Treinamento Especial atinge 100 pela primeira vez"
  },
  Task_94871_Desc = {
    Text = "Conclua 1 vez o nível de teste de Catigura"
  },
  Task_94874_Desc = {
    Text = "Conclua 2 semanas de provas semanais"
  },
  Task_94876_Desc = {
    Text = "Consumir 1800 pontos de Menofim"
  },
  Task_94877_Desc = {
    Text = "Completar 20 tarefas de envio"
  },
  Task_94882_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_94885_Desc = {
    Text = "Conclua 2 semanas de provas semanais"
  },
  Task_94886_Desc = {
    Text = "Conclua 1 vez o nível de teste de Catigura"
  },
  Task_94888_Desc = {
    Text = "Usar assistência 3 vezes"
  },
  Task_94891_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_94895_Desc = {
    Text = "Valor de Treinamento Especial da Zona de Desastre de Fusão atinge 100"
  },
  Task_94898_Desc = {
    Text = "Despertar acumulado 100 vezes"
  },
  Task_94901_Desc = {
    Text = "Completar 20 tarefas de envio"
  },
  Task_95192_Desc = {
    Text = "Concluir \"Sol da Superfície\" no nível de dificuldade Loucura"
  },
  Task_95193_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer em \"Caçada à Cinza\" duas vezes"
  },
  Task_95194_Desc = {
    Text = "Concluir qualquer dificuldade de \"Mundo Silencioso\""
  },
  Task_95195_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer 1 vez em \"Caçada à Cinza\""
  },
  Task_95196_Desc = {
    Text = "Conclua o desafio \"O errante: Dia Eterno\""
  },
  Task_95197_Desc = {
    Text = "Concluir qualquer dificuldade de \"Alvo do Contrato\""
  },
  Task_95198_Desc = {
    Text = "Concluir \"Mundo Silencioso\" no nível de dificuldade Loucura"
  },
  Task_95199_Desc = {
    Text = "Concluir qualquer dificuldade de \"Alvo do Contrato\""
  },
  Task_95200_Desc = {
    Text = "Concluir qualquer dificuldade de \"Sol da Superfície\""
  },
  Task_95201_Desc = {
    Text = "Concluir qualquer dificuldade de \"Sentença Flamejante\""
  },
  Task_95202_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer uma vez em \"Caçada à Cinza\""
  },
  Task_95203_Desc = {
    Text = "Concluir qualquer dificuldade de \"Juramento Eterno\""
  },
  Task_95204_Desc = {
    Text = "Concluir qualquer dificuldade de \"Sentença Flamejante\""
  },
  Task_95205_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer 1 vez em \"Caçada à Cinza\""
  },
  Task_95206_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer em \"Caçada à Cinza\" duas vezes"
  },
  Task_95207_Desc = {
    Text = "Concluir qualquer dificuldade de \"Luz que Cobriu o Mundo\""
  },
  Task_95208_Desc = {
    Text = "Concluir qualquer dificuldade de \"Sol da Superfície\""
  },
  Task_95209_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer uma vez em \"Caçada à Cinza\""
  },
  Task_95210_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer em \"Caçada à Cinza\" duas vezes"
  },
  Task_95211_Desc = {
    Text = "Concluir \"Sentença Flamejante\" no nível de dificuldade Loucura"
  },
  Task_95212_Desc = {
    Text = "Caçada da Cinza Extinta · Loucura"
  },
  Task_95213_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer em \"Caçada à Cinza\" duas vezes"
  },
  Task_95214_Desc = {
    Text = "Concluir o nível de loucura de\"Alvo do Contrato\""
  },
  Task_95215_Desc = {
    Text = "Concluir qualquer dificuldade de \"Mundo Silencioso\""
  },
  Task_95216_Desc = {
    Text = "Concluir qualquer dificuldade de \"Luz que Cobriu o Mundo\""
  },
  Task_95217_Desc = {
    Text = "Caçada da Cinza Extinta · Domínio"
  },
  Task_95218_Desc = {
    Text = "Concluir qualquer dificuldade de \"Cântico do Purgatório\""
  },
  Task_95219_Desc = {
    Text = "Concluir qualquer dificuldade de \"Juramento Eterno\""
  },
  Task_95220_Desc = {
    Text = "Concluir \"Juramento Eterno\" no nível de dificuldade Loucura"
  },
  Task_95221_Desc = {
    Text = "Completar o nível de loucura\"Luz que Cobre o Mundo\""
  },
  Task_95222_Desc = {
    Text = "Concluir qualquer dificuldade de \"Cântico do Purgatório\""
  },
  Task_95223_Desc = {
    Text = "Completar todas as conquistas de \"Caçada da Cinza Extinta · Finalizar\""
  },
  Task_95224_Desc = {
    Text = "Completar o nível de loucura de\"Cântico do Purgatório\""
  },
  Task_95225_Desc = {
    Text = "Caçada da Cinza Extinta · Finalizar"
  },
  Task_95470_Desc = {Text = "Vencer N"},
  Task_95470_Name = {Text = "Alvo"},
  Task_95520_Desc = {
    Text = "Extrair um total de 16000 primordial de prata"
  },
  Task_95521_Desc = {
    Text = "Extrair um total de 25000 primordial de prata"
  },
  Task_95522_Desc = {
    Text = "Extrair um total de 13000 primordial de prata"
  },
  Task_95523_Desc = {
    Text = "Extrair um total de 8000 primordial de prata"
  },
  Task_95524_Desc = {
    Text = "Extrair um total de 2000 primordial de prata"
  },
  Task_95525_Desc = {
    Text = "Extrair um total de 20000 primordial de prata"
  },
  Task_95526_Desc = {
    Text = "Extrair um total de 4000 primordial de prata"
  },
  Task_95527_Desc = {
    Text = "Extrair um total de 5000 primordial de prata"
  },
  Task_95532_Desc = {
    Text = "Memórias do jardim · Loucura"
  },
  Task_95533_Desc = {
    Text = "Vencer \"Cinzas\" na dificuldade de loucura"
  },
  Task_95534_Desc = {
    Text = "Concluir \"Reino Minúsculo\" na dificuldade de loucura"
  },
  Task_95535_Desc = {
    Text = "Completar o nível de loucura\"Primeira Rosa\""
  },
  Task_95536_Desc = {
    Text = "Vencer o nível de loucura \"De mãos dadas\""
  },
  Task_95537_Desc = {
    Text = "Completar o nível de loucura de\"Poema em Flor\""
  },
  Task_95543_Desc = {
    Text = "Concluir qualquer dificuldade de \"Primeira Rosa\""
  },
  Task_95544_Desc = {
    Text = "Concluir qualquer dificuldade de \"Mãos Dadas\""
  },
  Task_95545_Desc = {
    Text = "Concluir qualquer dificuldade de \"Poema Florescente\""
  },
  Task_95546_Desc = {
    Text = "Concluir qualquer dificuldade de \"Cinzas\""
  },
  Task_95547_Desc = {
    Text = "Concluir qualquer dificuldade de \"Pequeno Reino\""
  },
  Task_95830_Desc = {
    Text = "Banquete de Almas · Domínio"
  },
  Task_95831_Desc = {
    Text = "Concluir \"Chama da Alma Perdida\" no nível de dificuldade Loucura"
  },
  Task_95832_Desc = {
    Text = "Concluir qualquer dificuldade de \"Perfumaria de Húmus\""
  },
  Task_95833_Desc = {
    Text = "Completar o nível de loucura\"Perfumaria de Húmus\""
  },
  Task_95834_Desc = {
    Text = "Concluir qualquer dificuldade de \"Ativar o caixão do sono profundo\""
  },
  Task_95835_Desc = {
    Text = "Use o despertador do Domínio da Carne para vencer em \"Festa Devoradora de Espíritos\" duas vezes"
  },
  Task_95836_Desc = {
    Text = "Obtenha Durexain ao ativar 2"
  },
  Task_95836_Name = {
    Text = "Obter Dursain ao iluminar 2"
  },
  Task_95836_UnlockCondDesc = {
    Text = "Atividade @despertador Dullerain pacote de iluminação 2 Atividade"
  },
  Task_95837_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_95838_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_95839_Desc = {
    Text = "Concluir qualquer dificuldade de \"Ativar o caixão do sono profundo\""
  },
  Task_95840_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer em \"Festa Devoradora de Espíritos\" uma vez"
  },
  Task_95841_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer em \"Festa Devoradora de Espíritos\" uma vez"
  },
  Task_95842_Desc = {
    Text = "Completar o nível de loucura\"Separação do sangue e da carne\""
  },
  Task_95843_Desc = {
    Text = "Concluir \"Banquete do Espírito\" na dificuldade de loucura"
  },
  Task_95844_Desc = {
    Text = "Concluir qualquer dificuldade de \"Chama da Morte que Aquece a Alma\""
  },
  Task_95845_Desc = {
    Text = "Concluir qualquer dificuldade de \"Chama da Morte que Aquece a Alma\""
  },
  Task_95846_Desc = {
    Text = "A afinidade de Dursain alcançou o nível 10"
  },
  Task_95847_Desc = {
    Text = "Banquete Espiritual · Concluído"
  },
  Task_95848_Desc = {
    Text = "Completar todas as tarefas de \"Banquete das Almas·Finalizar\""
  },
  Task_95849_Desc = {
    Text = "Completar o nível de loucura\"Ativar o caixão do sono profundo\""
  },
  Task_95850_Desc = {
    Text = "Obtenha Dulsayn ao ativar 6"
  },
  Task_95850_Name = {
    Text = "Obtenha Durexain ao ativar 6"
  },
  Task_95850_UnlockCondDesc = {
    Text = "Atividade @despertador Dullerain Pacote de Iluminação 2 Atividade"
  },
  Task_95853_Desc = {
    Text = "Concluir qualquer dificuldade de \"Separação do sangue e da carne\""
  },
  Task_95854_Desc = {
    Text = "Banquete de Almas · Loucura"
  },
  Task_95855_Desc = {
    Text = "Concluir qualquer dificuldade de \"Banquete Espiritual\""
  },
  Task_95856_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer em \"Festa Devoradora de Espíritos\" uma vez"
  },
  Task_95857_Desc = {
    Text = "Concluir qualquer dificuldade de \"Perfumaria de Húmus\""
  },
  Task_95858_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer em \"Festa Devoradora de Espíritos\" uma vez"
  },
  Task_95860_Desc = {
    Text = "Use o despertador do Ultra Domínio para vencer em \"Festa Devoradora de Espíritos\" duas vezes"
  },
  Task_95861_Desc = {
    Text = "Concluir qualquer dificuldade de \"Separação do sangue e da carne\""
  },
  Task_95862_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer em \"Festa Devoradora de Espíritos\" duas vezes"
  },
  Task_95863_Desc = {
    Text = "Concluir qualquer dificuldade de \"Banquete do Espírito\""
  },
  Task_95864_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer em \"Festa Devoradora de Espíritos\" duas vezes"
  },
  Task_95865_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_95866_UnlockCondDesc = {
    Text = "Por favor, obtenha o pacote anterior primeiro"
  },
  Task_96333_Desc = {
    Text = "Complete 10 vitórias nesta temporada"
  },
  Task_96333_Name = {
    Text = "10 vitórias"
  },
  Task_96334_Desc = {
    Text = "Complete 3 vitórias nesta temporada"
  },
  Task_96334_Name = {
    Text = "3 vitórias"
  },
  Task_96335_Desc = {
    Text = "Complete 6 vitórias nesta temporada"
  },
  Task_96335_Name = {
    Text = "6 vitórias"
  },
  Task_96336_Desc = {
    Text = "Complete 1 vitória nesta temporada"
  },
  Task_96336_Name = {Text = "1 vitória"},
  Task_96618_Desc = {
    Text = "Use 3 cupons de ouro na loja"
  },
  Task_96619_Desc = {
    Text = "Completar 20 tarefas de envio"
  },
  Task_96620_Desc = {
    Text = "Conclua 2 semanas de provas semanais"
  },
  Task_96621_Desc = {
    Text = "Concluir 1 vez a fase demo do \"24\" Caos"
  },
  Task_96622_Desc = {
    Text = "Conclua todas as tarefas de provas semanais em 2 semanas"
  },
  Task_96623_Desc = {
    Text = "Concluir a Existência Transcendental 1 vez"
  },
  Task_96624_Desc = {
    Text = "Login acumulado 15 dias"
  },
  Task_96625_Desc = {
    Text = "Completar 20 tarefas de envio"
  },
  Task_96626_Desc = {
    Text = "Conclua 2 semanas de provas semanais"
  },
  Task_96627_Desc = {
    Text = "Concluir a Existência Transcendental 1 vez"
  },
  Task_96628_Desc = {
    Text = "Consumir 1800 pontos de Menofim"
  },
  Task_96629_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_96630_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_96631_Desc = {
    Text = "Use 3 cupons de ouro na loja"
  },
  Task_96632_Desc = {
    Text = "Consumir 1800 pontos de Menofim"
  },
  Task_96633_Desc = {
    Text = "Concluir 1 vez a fase demo do \"24\" Caos"
  },
  Task_96840_Desc = {
    Text = "Rolo de dimensões alternativas · Conquista"
  },
  Task_96841_Desc = {
    Text = "Concluir qualquer dificuldade de \"Mudança do Inferno\""
  },
  Task_96842_Desc = {
    Text = "Concluir qualquer dificuldade de \"Dança do Touro Dourado\""
  },
  Task_96843_Desc = {
    Text = "Concluir qualquer dificuldade de \"A Fúria da Alma da Linha\""
  },
  Task_96844_Desc = {
    Text = "Completar o nível de loucura de\"Congelamento do Carnaval\""
  },
  Task_96845_Desc = {
    Text = "Completar o nível de loucura de\"Dança do Touro Dourado\""
  },
  Task_96846_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer em \"Rolo de Imagem do Outro Mundo\" duas vezes"
  },
  Task_96847_Desc = {
    Text = "Concluir qualquer dificuldade de \"Inspiração Invasora\""
  },
  Task_96848_Desc = {
    Text = "Completar o nível de loucura de\"Espalhamento Sangrento\""
  },
  Task_96849_Desc = {
    Text = "Concluir qualquer dificuldade de \"Propagação Sangrenta\""
  },
  Task_96850_Desc = {
    Text = "Concluir qualquer dificuldade de \"Dança do Touro Dourado\""
  },
  Task_96851_Desc = {
    Text = "Concluir qualquer dificuldade de \"Propagação Sangrenta\""
  },
  Task_96852_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer duas vezes em \"Rolo de Outro Mundo\""
  },
  Task_96853_Desc = {
    Text = "Completar todas as conquistas de \"Rolo de Imagem de Outro Mundo · Concluir\""
  },
  Task_96854_Desc = {
    Text = "Concluir qualquer dificuldade de \"A Fúria da Linha da Alma\""
  },
  Task_96855_Desc = {
    Text = "Concluir qualquer dificuldade de \"Congelamento da Festa\""
  },
  Task_96856_Desc = {
    Text = "Rolo do Outro Mundo · Reino"
  },
  Task_96857_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer em \"Rolo de Dimensão Alternativa\" duas vezes"
  },
  Task_96858_Desc = {
    Text = "Completar o nível de loucura de\"Linhas de Almas Devastadoras\""
  },
  Task_96859_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer em \"Rolo do Outro Mundo\" uma vez"
  },
  Task_96860_Desc = {
    Text = "Concluir qualquer dificuldade de \"Mudança do Inferno\""
  },
  Task_96861_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer uma vez em \"Rolo de Outro Mundo\""
  },
  Task_96862_Desc = {
    Text = "Concluir O errante \"Ilustração do Mundo Distorcido\""
  },
  Task_96863_Desc = {
    Text = "Concluir qualquer dificuldade de \"Empilhamento de pesadelos\""
  },
  Task_96864_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer 1 vez em \"Rolo de Mundo Paralelo\""
  },
  Task_96865_Desc = {
    Text = "Completar o nível de loucura de\"Inspiração Invasora\""
  },
  Task_96866_Desc = {
    Text = "Concluir qualquer dificuldade de \"Empilhamento de pesadelos\""
  },
  Task_96867_Desc = {
    Text = "Pergaminho do Outro Mundo · Loucura"
  },
  Task_96868_Desc = {
    Text = "Concluir qualquer dificuldade de \"Congelamento da Festa\""
  },
  Task_96869_Desc = {
    Text = "Concluir qualquer dificuldade de \"Infecção de Inspiração\""
  },
  Task_96870_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer em \"Rolo do Outro Mundo\" duas vezes"
  },
  Task_96871_Desc = {
    Text = "Completar o nível de loucura de\"Mudança do Inferno\""
  },
  Task_96872_Desc = {
    Text = "Completar o nível de loucura de\"Pilhas de Pesadelo\""
  },
  Task_96873_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer em \"Rolo de Dimensão Alternativa\" uma vez"
  },
  Task_97192_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_97193_Desc = {
    Text = "Completar 20 tarefas de envio"
  },
  Task_97194_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_97195_Desc = {
    Text = "Passe 1 vez no nível de teste do Dulesain"
  },
  Task_97196_Desc = {
    Text = "Conclua 2 semanas de provas semanais"
  },
  Task_97197_Desc = {
    Text = "Valor de Treinamento Especial da Zona de Desastre de Fusão atinge 100"
  },
  Task_97198_Desc = {
    Text = "Consumir 1800 pontos de Menofim"
  },
  Task_97199_Desc = {
    Text = "Concluir 1 vez a Existência Transcendental"
  },
  Task_97200_Desc = {
    Text = "Concluir 1 vez a Existência Transcendental"
  },
  Task_97201_Desc = {
    Text = "Consumir 1800 pontos de menofim"
  },
  Task_97202_Desc = {
    Text = "Concluir 3 vezes o treinamento diário"
  },
  Task_97203_Desc = {
    Text = "Passe 1 vez no nível de teste do Dulesain"
  },
  Task_97243_Desc = {
    Text = "Completar 20 tarefas de envio"
  },
  Task_97244_Desc = {
    Text = "Conclua 2 semanas de provas semanais"
  },
  Task_97245_Desc = {
    Text = "Valor de Treinamento Especial da Zona de Desastre de Fusão atingiu 100"
  },
  Task_97246_Desc = {
    Text = "Concluir o treinamento diário 3 vezes"
  },
  Task_97309_Desc = {
    Text = "Ressoe 6 vezes no evento de investigação \"@1@2\""
  },
  Task_97309_Desc2 = {
    Text = "Ressoe 6 vezes no evento de investigação \"Banquete\""
  },
  Task_97309_Name2 = {
    Text = "Eco da Gula III"
  },
  Task_97310_Desc = {
    Text = "Ressoe 9 vezes no evento de investigação \"@1@2\""
  },
  Task_97310_Desc2 = {
    Text = "Ressoe 9 vezes no evento de investigação \"Banquete\""
  },
  Task_97310_Name2 = {
    Text = "Eco da Gula IV"
  },
  Task_97311_Desc = {
    Text = "Ressoe 2 vezes no evento de investigação \"@1@2\""
  },
  Task_97311_Desc2 = {
    Text = "Ressoe 2 vezes no evento de investigação \"Banquete\""
  },
  Task_97311_Name2 = {
    Text = "Eco da Gula"
  },
  Task_97312_Desc = {
    Text = "Ressoou 4 vezes no evento de investigação \"@1@2\""
  },
  Task_97312_Desc2 = {
    Text = "Ressoe 4 vezes no evento de investigação \"Banquete\""
  },
  Task_97312_Name2 = {
    Text = "Eco da Gula II"
  },
  Task_97322_Desc = {
    Text = "Ao proteger perfeitamente o Véu dos Sonhos do Abismo, derrote a \"Marionete da Maré da Corrosão\"."
  },
  Task_97322_Name = {
    Text = "Uma promessa, uma vigília · Ocultar"
  },
  Task_97673_Desc = {
    Text = "Completar o nível de dificuldade \"Loucura\" de \"Quinto dia\""
  },
  Task_97674_Desc = {
    Text = "Completar o nível de dificuldade \"Loucura\" de \"Primeiro dia\""
  },
  Task_97675_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Segundo dia\""
  },
  Task_97676_Desc = {
    Text = "Texto temporário · Finalização"
  },
  Task_97677_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Sétimo dia\""
  },
  Task_97678_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer 1 vez em \"Texto Temporário\""
  },
  Task_97679_Desc = {
    Text = "Completar todas as conquistas de \"Texto Temporário · Finalizar\""
  },
  Task_97680_Desc = {
    Text = "Completar o nível de loucura de\"Segundo dia\""
  },
  Task_97681_Desc = {
    Text = "Completar o nível de dificuldade \"Loucura\" de\"Sétimo dia\""
  },
  Task_97682_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Sétimo dia\""
  },
  Task_97683_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Sexto dia\""
  },
  Task_97684_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Primeiro dia\""
  },
  Task_97685_Desc = {
    Text = "Completar o nível de dificuldade \"Loucura\" de \"Terceiro dia\""
  },
  Task_97686_Desc = {
    Text = "Use um despertador do Ultra Domínio em \"Texto Temporário\" uma vez"
  },
  Task_97687_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer em \"Texto Temporário\" uma vez"
  },
  Task_97688_Desc = {
    Text = "Completar o nível de dificuldade \"Loucura\" de \"Quarto dia\""
  },
  Task_97689_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Primeiro dia\""
  },
  Task_97690_Desc = {
    Text = "Use o despertador do Ultra Domínio para vencer duas vezes em \"Texto Temporário\""
  },
  Task_97691_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Quarto dia\""
  },
  Task_97692_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer em \"Texto Temporário\" uma vez"
  },
  Task_97693_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Terceiro dia\""
  },
  Task_97694_Desc = {
    Text = "Use um despertador do Domínio do Caos em \"Texto Temporário\" duas vezes"
  },
  Task_97695_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Sexto dia\""
  },
  Task_97696_Desc = {
    Text = "Use o despertador do Domínio da Carne duas vezes em \"Texto Temporário\""
  },
  Task_97697_Desc = {
    Text = "Completar o nível de loucura de\"Sexto dia\""
  },
  Task_97698_Desc = {
    Text = "Texto temporário · Loucura"
  },
  Task_97699_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Quarto dia\""
  },
  Task_97700_Desc = {
    Text = "Texto temporário · Domínio"
  },
  Task_97701_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer em \"Texto Temporário\" duas vezes"
  },
  Task_97702_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Segundo dia\""
  },
  Task_97703_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Terceiro dia\""
  },
  Task_97704_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Quinto dia\""
  },
  Task_97705_Desc = {
    Text = "Completar qualquer nível de dificuldade de\"Quinto dia\""
  },
  Task_97855_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer uma vez em \"Novidades sob a Luz do Sol\""
  },
  Task_97856_Desc = {
    Text = "Login acumulado 6 dias"
  },
  Task_97857_Desc = {
    Text = "Login acumulado 4 dias"
  },
  Task_97858_Desc = {
    Text = "Completar o nível de loucura de\"Jardim Poético\""
  },
  Task_97859_Desc = {
    Text = "Concluir \"Paisagem dos Sonhos: Adeus, Terra do Nunca\""
  },
  Task_97860_Desc = {
    Text = "Login acumulado 3 dias"
  },
  Task_97861_Desc = {
    Text = "Completar todas as conquistas de \"Novidades sob a Luz do Sol · Finalizar\""
  },
  Task_97862_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer duas vezes em \"Novidades sob a Luz do Sol\""
  },
  Task_97863_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer em \"Novidades Sob a Luz do Sol\" uma vez"
  },
  Task_97864_Desc = {
    Text = "Completar o nível de loucura de\"Revisitando o Passado\""
  },
  Task_97865_Desc = {
    Text = "Novas histórias sob a luz do sol · Conclusão"
  },
  Task_97866_Desc = {
    Text = "Novidades ao Sol · Reino"
  },
  Task_97867_Desc = {
    Text = "Completar o nível de loucura de\"Conto de Fadas Perfeito\""
  },
  Task_97868_Desc = {
    Text = "Concluir qualquer dificuldade de \"Jardim Poético\""
  },
  Task_97869_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer em \"Novidades sob a Luz do Sol\" uma vez"
  },
  Task_97870_Desc = {
    Text = "Concluir qualquer dificuldade de \"Sonho Mecânico\""
  },
  Task_97871_Desc = {
    Text = "Completar o nível de loucura de\"Enfrentando o Sol Negro\""
  },
  Task_97872_Desc = {
    Text = "Concluir qualquer dificuldade de \"Enfrentando o Sol Negro\""
  },
  Task_97873_Desc = {
    Text = "Concluir qualquer dificuldade de \"Conto de Fadas Perfeito\""
  },
  Task_97874_Desc = {
    Text = "Use um despertador do Domínio da Carne para vencer em \"Novidades sob a Luz do Sol\" duas vezes"
  },
  Task_97875_Desc = {
    Text = "Login acumulado 5 dias"
  },
  Task_97876_Desc = {
    Text = "Concluir qualquer dificuldade de \"Retorno ao Antigo Local\""
  },
  Task_97877_Desc = {
    Text = "Login acumulado 7 dias"
  },
  Task_97878_Desc = {
    Text = "Completar o nível de loucura de\"Sonho Mecânico\""
  },
  Task_97879_Desc = {
    Text = "Concluir qualquer dificuldade de \"Enfrentando o Sol Negro\""
  },
  Task_97880_Desc = {
    Text = "Login acumulado 2 dias"
  },
  Task_97881_Desc = {
    Text = "Concluir qualquer dificuldade de \"Conto de Fadas Perfeito\""
  },
  Task_97882_Desc = {
    Text = "Concluir qualquer dificuldade de \"Sonho Mecânico\""
  },
  Task_97883_Desc = {
    Text = "Use um despertador do Domínio do Caos para vencer uma vez em \"Novidades sob a Luz do Sol\""
  },
  Task_97884_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_97885_Desc = {
    Text = "Novidades sob a luz do sol · Loucura"
  },
  Task_97886_Desc = {
    Text = "7 dias de login"
  },
  Task_97887_Desc = {
    Text = "Use um despertador do Ultra Domínio para vencer em \"Novidades ao Sol\" duas vezes"
  },
  Task_97888_Desc = {
    Text = "Concluir qualquer dificuldade de \"Retorno ao Antigo Local\""
  },
  Task_97889_Desc = {
    Text = "Use um despertador do Domínio do Mar Profundo para vencer em \"Novidades ao Sol\" duas vezes"
  },
  Task_97890_Desc = {
    Text = "Concluir qualquer dificuldade de \"Jardim Poético\""
  },
  Task_97952_Desc = {
    Text = "Despertar acumulado 100 vezes"
  },
  Task_97953_Desc = {
    Text = "Completar um total de 20 tarefas de envio"
  },
  Task_97954_Desc = {
    Text = "Despertar acumulado 100 vezes"
  },
  Task_97955_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_97956_Desc = {
    Text = "Concluir 1 vez a Existência Transcendental"
  },
  Task_97957_Desc = {
    Text = "Consumir 1.500 pontos de Lingfétide"
  },
  Task_97958_Desc = {
    Text = "Concluir 20 tarefas de envio"
  },
  Task_97959_Desc = {
    Text = "Completar 20 tarefas de envio"
  },
  Task_97960_Desc = {
    Text = "Consumir 1.500 pontos de Lingfétide"
  },
  Task_97961_Desc = {
    Text = "Acumular 100.000 rosas douradas"
  },
  Task_97962_Desc = {
    Text = "Completar 20 tarefas de envio"
  },
  Task_97963_Desc = {
    Text = "Conclua 2 semanas de provas semanais"
  },
  Task_97964_Desc = {
    Text = "Conclua 2 semanas de provas semanais"
  },
  Task_97965_Desc = {
    Text = "Acumular 100.000 rosas douradas"
  },
  Task_97966_Desc = {
    Text = "Concluir a Existência Transcendental 1 vez"
  },
  Task_97967_Desc = {
    Text = "Login acumulado 1 dia"
  },
  Task_98151_Desc = {
    Text = "Texto Temporário · Exclusivo por Tempo Limitado"
  },
  Task_98347_Desc = {
    Text = "Complete 10 vitórias nesta temporada"
  },
  Task_98347_Name = {
    Text = "10 vitórias"
  },
  Task_98348_Desc = {
    Text = "Complete 3 vitórias nesta temporada"
  },
  Task_98348_Name = {
    Text = "3 vitórias"
  },
  Task_98349_Desc = {
    Text = "Complete 6 vitórias nesta temporada"
  },
  Task_98349_Name = {
    Text = "6 vitórias"
  },
  Task_98350_Desc = {
    Text = "Complete 1 vitória nesta temporada"
  },
  Task_98350_Name = {Text = "1 vitória"},
  Task_98505_Desc = {
    Text = "Completar a consciência errante \"Dia Eterno\""
  },
  Task_98505_Name = {
    Text = "Dia da Quebra do Prazer"
  },
  Task_98700_Desc = {
    Text = "Login acumulado 15 dias"
  },
  Task_98701_Desc = {
    Text = "Conclua todas as tarefas de provas semanais em 2 semanas"
  }
})
return Text_Task
