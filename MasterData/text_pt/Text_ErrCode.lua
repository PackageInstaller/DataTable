__reload_all = true
local System = require("System.System")
local readonly = System.readonly
local Text_ErrCode = readonly({
  ErrCode_CMD_UNDEFINED_Desc = {
    Text = "Comando inexistente"
  },
  ErrCode_ERR_ACTIVITY_FINISH_Desc = {
    Text = "Evento encerrado"
  },
  ErrCode_ERR_ACTIVITY_LOGINDAILY_Desc = {
    Text = "Dias insuficientes de login, não pode reivindicar recompensa"
  },
  ErrCode_ERR_ACTIVITY_NOT_CONDITION_Desc = {
    Text = "Não atende aos requisitos para participar do evento"
  },
  ErrCode_ERR_ACTIVITY_NOT_FIND_Desc = {
    Text = "Evento inexistente"
  },
  ErrCode_ERR_ACTIVITY_NOT_HANDLE_CLASS_Desc = {
    Text = "Evento não desenvolvido"
  },
  ErrCode_ERR_ACTIVITY_NOT_OPEN_Desc = {
    Text = "Evento ainda não começou"
  },
  ErrCode_ERR_ACTIVITY_TASK_NOT_FINISH_Desc = {
    Text = "Missão do evento não concluída"
  },
  ErrCode_ERR_ACTIVITY_TRIALSTAGE_FAIL_Desc = {
    Text = "Evento de Teste, não é possível receber recompensas sem completar a fase"
  },
  ErrCode_ERR_ACTIVITY_TRIAL_NOT_STAGE_Desc = {
    Text = "Evento de Teste, fase não encontrada"
  },
  ErrCode_ERR_ASSISTED_ONCE_Desc = {
    Text = "Este Guardião do Segredo já ofereceu uma vez ajuda na batalha para você neste evento"
  },
  ErrCode_ERR_ASSIST_NEED_FOLLOW_EACHOTHER_Desc = {
    Text = "Neste evento, apenas Guardiões do Segredo que seguem uns aos outros podem oferecer ajuda em combate"
  },
  ErrCode_ERR_ASSIST_STAR_LIMIT_Desc = {
    Text = "O número de Guardiões do Segredo de Apoio de batalha comum atingiu o limite, por favor, ajuste a lista de Apoio de batalha comum"
  },
  ErrCode_ERR_AWAKER_NOT_ARRIVED_LEVEL_Desc = {
    Text = "Condições para aprimoramento de habilidade não atendidas"
  },
  ErrCode_ERR_AWAKER_NOT_BREAKLEVEL_Desc = {
    Text = "Nível de despertador insuficiente para a ascensão"
  },
  ErrCode_ERR_AWAKER_START_DROP_DATE_Desc = {
    Text = "O Despertado ainda não está disponível"
  },
  ErrCode_ERR_AWAKER_USED_Desc = {
    Text = "Despertado já foi usado"
  },
  ErrCode_ERR_AlREADY_BAN_Desc = {
    Text = "Não pode bloquear novamente"
  },
  ErrCode_ERR_BANNED_Desc = {
    Text = "Você foi adicionado à lista negra do outro, não pode operar"
  },
  ErrCode_ERR_BANNED_FOLLOW_LIKE_Desc = {
    Text = "Você foi adicionado à lista negra do outro, não pode seguir ou curtir"
  },
  ErrCode_ERR_BAN_FOLLOW_LIKE_Desc = {
    Text = "Você adicionou o outro à lista negra, não pode curtir ou seguir"
  },
  ErrCode_ERR_BAN_NUM_LIMIT_Desc = {
    Text = "Número máximo de bloqueios atingido"
  },
  ErrCode_ERR_BATTLE_CREATE_FAILED_Desc = {
    Text = "Falha na Criação da Batalha"
  },
  ErrCode_ERR_BATTLE_FINISH_Desc = {
    Text = "Batalha concluída"
  },
  ErrCode_ERR_BP_BUYLEVEL_NOT_ENOUGH_Desc = {
    Text = "Faltam moedas necessárias para comprar o nível do passe"
  },
  ErrCode_ERR_BP_FAIL_Desc = {
    Text = "Operação falhou"
  },
  ErrCode_ERR_BP_NOT_CONFIG_PRIZE_Desc = {
    Text = "Preços de privilégios de compra do passe não configurados"
  },
  ErrCode_ERR_BP_PRIVILEGELEVEL_MAX_Desc = {
    Text = "Nível de privilégios do passe atingido, não pode ser comprado novamente"
  },
  ErrCode_ERR_BP_PRIVILEGE_LEVEL_NOT_ENOUGH_Desc = {
    Text = "Nível de privilégio insuficiente para receber"
  },
  ErrCode_ERR_BP_REWARD_NOT_EXISTS_Desc = {
    Text = "Recompensa Inexistente"
  },
  ErrCode_ERR_BP_REWARD_RECEIVED_Desc = {
    Text = "Recompensa Recebida"
  },
  ErrCode_ERR_BUY_TICKET_NO_MONEY_Desc = {
    Text = "Líquido primordial de prata insuficiente"
  },
  ErrCode_ERR_BUY_TICKET_NO_TIMES_Desc = {
    Text = "Número de compras com comprovante insuficiente"
  },
  ErrCode_ERR_CANT_ENCHANCE_RELIC_Desc = {
    Text = "Criação não pode ser fortalecida"
  },
  ErrCode_ERR_CARD_MAX_LEVEL_Desc = {
    Text = "Este cartão atingiu o nível máximo e não pode ser fortalecido"
  },
  ErrCode_ERR_CARD_NOT_UPDRADE_Desc = {
    Text = "Este cartão não pode ser fortalecido"
  },
  ErrCode_ERR_CARD_REVIEW_CONTAINS_BLOCKED_WORD_Desc = {
    Text = "Contém palavras bloqueadas"
  },
  ErrCode_ERR_CARD_REVIEW_DUPLICATE_COMMENT_Desc = {
    Text = "Repetir comentário"
  },
  ErrCode_ERR_CARD_REVIEW_DUPLICATE_DELETE_Desc = {
    Text = "excluir repetidamente"
  },
  ErrCode_ERR_CARD_REVIEW_DUPLICATE_LIKE_Desc = {
    Text = "Curtir novamente"
  },
  ErrCode_ERR_CARD_REVIEW_DUPLICATE_UNLIKE_Desc = {
    Text = "Cancelar elogio repetido"
  },
  ErrCode_ERR_CARD_REVIEW_LENGTH_EXCEEDED_Desc = {
    Text = "Comprimento excede o limite"
  },
  ErrCode_ERR_CARD_REVIEW_LIKE_ALREADY_DELETED_Desc = {
    Text = "Comentário de elogio foi excluído"
  },
  ErrCode_ERR_CARD_REVIEW_TIMEOUT_Desc = {
    Text = "Tempo de comentário esgotado"
  },
  ErrCode_ERR_CARD_UPGRADE_NOT_NUMBER_Desc = {
    Text = "Sem tentativas para melhorar carta exclusiva"
  },
  ErrCode_ERR_CHALLENGE_NOT_FIND_PLOT_Desc = {
    Text = "Nenhuma linha de história de desafio de instância encontrada"
  },
  ErrCode_ERR_CHALLENGE_NOT_FIND_TASK_Desc = {
    Text = "Nenhuma linha de história de desafio de instância encontrada"
  },
  ErrCode_ERR_CHALLENGE_NOT_IN_STAGEGROUP_Desc = {
    Text = "Atualizando dados do Mergulho Fantasmal. Tente novamente mais tarde."
  },
  ErrCode_ERR_CHALLENGE_TASK_FINISH_Desc = {
    Text = "Desafio concluído, não é possível receber a recompensa novamente"
  },
  ErrCode_ERR_CHALLENGE_TASK_RUNING_Desc = {
    Text = "Desafio não concluído, não é possível receber a recompensa"
  },
  ErrCode_ERR_CHAPTER_PRIZE_CONDITION_Desc = {
    Text = "Recompensa do capítulo não atingiu a pontuação"
  },
  ErrCode_ERR_CHAPTER_PRIZE_FINISH_Desc = {
    Text = "Recompensa do capítulo recebida"
  },
  ErrCode_ERR_CHOOSE_GEAR_NOT_FIND_Desc = {
    Text = "Seleção do nó atual não encontrada"
  },
  ErrCode_ERR_CHREATE_ROLE_Desc = {
    Text = "Nome do personagem repetido"
  },
  ErrCode_ERR_CLIENT_DATA_Desc = {
    Text = "Erro de dados recebidos pelo cliente"
  },
  ErrCode_ERR_CLOSE_GEAR_NOT_FIND_Desc = {
    Text = "Fechado - Nó atual não encontrado"
  },
  ErrCode_ERR_CONFIG_Desc = {
    Text = "Erro na tabela de configuração"
  },
  ErrCode_ERR_COURSE_CREDIT_NOT_ENOUGH_Desc = {
    Text = "Não pode receber recompensa"
  },
  ErrCode_ERR_COURSE_MODULE_NOT_FINISH_Desc = {
    Text = "Recompensa não atingiu os requisitos"
  },
  ErrCode_ERR_COURSE_NOT_BARRIES_DATA_Desc = {
    Text = "Sem dados de pontuação da missão da fase"
  },
  ErrCode_ERR_COURSE_NOT_FIND_COPIES_Desc = {
    Text = "Sem pontos de tarefa para esta masmorra"
  },
  ErrCode_ERR_COURSE_NOT_FIND_MODULE_Desc = {
    Text = "Módulo da Tarefa não encontrado"
  },
  ErrCode_ERR_COURSE_NOT_FIND_TASK_Desc = {
    Text = "Missão não encontrada"
  },
  ErrCode_ERR_COURSE_NOT_FIND_UNIT_Desc = {
    Text = "Não encontrei dados de unidade do projeto"
  },
  ErrCode_ERR_COURSE_PRIZE_Desc = {
    Text = "Módulo enviado, não precisa reenviar"
  },
  ErrCode_ERR_COURSE_TASK_CONDITION_NOT_FINISH_Desc = {
    Text = "Submissão da missão não concluída"
  },
  ErrCode_ERR_COURSE_TASK_FINISH_Desc = {
    Text = "Missão concluída"
  },
  ErrCode_ERR_COURSE_UNIT_NOT_FINISH_Desc = {
    Text = "Tarefas do módulo não concluídas, não pode ser enviado"
  },
  ErrCode_ERR_CREATE_ROLE_CLOSE_Desc = {
    Text = "Registro de novos guardiões suspenso"
  },
  ErrCode_ERR_CREATE_ROLE_Desc = {
    Text = "Sem personagem, crie um"
  },
  ErrCode_ERR_CUSTOM_CMD_USE_LIMIT_Desc = {
    Text = "Limite de uso de instruções personalizadas atingido"
  },
  ErrCode_ERR_ENCHANCE_RELIC_EXIST_Desc = {
    Text = "Criação Aumentada"
  },
  ErrCode_ERR_ENERGY_STORE_MAX_Desc = {
    Text = "Menofim é suficiente, não precisa ser reabastecido"
  },
  ErrCode_ERR_ENHANCE_RELIC_Desc = {
    Text = "Atualmente o ritual não pode ser realizado"
  },
  ErrCode_ERR_EQUIP_NOT_FIND_Desc = {
    Text = "Acessório Inexistente"
  },
  ErrCode_ERR_EVENT_AREA_NOT_MATCH_Desc = {
    Text = "Erro na região do evento"
  },
  ErrCode_ERR_EVENT_CHOOSE_CARD_DATA_Desc = {
    Text = "A carta de seleção de evento não existe"
  },
  ErrCode_ERR_EVENT_CHOOSE_CARD_NUM_MAX_Desc = {
    Text = "O número de cartas de seleção de evento é excessivo"
  },
  ErrCode_ERR_EVENT_CHOOSE_RELIC_DATA_Desc = {
    Text = "Criação de evento selecionada não existe"
  },
  ErrCode_ERR_EVENT_CHOOSE_RELIC_NUM_MAX_Desc = {
    Text = "Número excessivo de criações de evento selecionadas"
  },
  ErrCode_ERR_EVENT_CONFIG_NOTYPE_Desc = {
    Text = "Tipo de evento da masmorra preenchido incorretamente na tabela de configuração"
  },
  ErrCode_ERR_EVENT_DATA_Desc = {
    Text = "Erro nos dados do evento"
  },
  ErrCode_ERR_EVENT_DROP_CARD_NO_REFRESH_NUM_Desc = {
    Text = "As cartas de queda de batalha não têm limite de uso"
  },
  ErrCode_ERR_EVENT_DROP_RELIC_NO_REFRESH_NUM_Desc = {
    Text = "Sem limite para atualizar criações caídas na batalha"
  },
  ErrCode_ERR_EVENT_FINISH_Desc = {
    Text = "Evento da masmorra concluído"
  },
  ErrCode_ERR_EVENT_NOT_FIND_Desc = {
    Text = "Evento da masmorra não existe"
  },
  ErrCode_ERR_EVENT_NOT_MONEY_ENOUGT_Desc = {
    Text = "Prata insuficiente para compra"
  },
  ErrCode_ERR_EVENT_NOT_NODE_Desc = {
    Text = "Evento não encontrou este nó"
  },
  ErrCode_ERR_EVENT_RANDOM_POND_Desc = {
    Text = "Sem dados no pool aleatório do evento"
  },
  ErrCode_ERR_EVENT_REST_FUNCLOCK_Desc = {
    Text = "A função do ponto de união foi bloqueada"
  },
  ErrCode_ERR_EVENT_REST_FUNC_SELECT_Desc = {
    Text = "Função do acampamento já escolhida, não pode ser selecionada novamente"
  },
  ErrCode_ERR_EVENT_REST_NOT_USENUM_Desc = {
    Text = "Função do acampamento sem usos restantes"
  },
  ErrCode_ERR_EVENT_SHOP_NOT_REFRESH_NUM_Desc = {
    Text = "Sem mais atualizações na loja de eventos"
  },
  ErrCode_ERR_EVENT_SHOP_NOT_REMOVECARD_Desc = {
    Text = "O número de vezes que a carta de comércio de evento foi deletado foi esgotado"
  },
  ErrCode_ERR_EVENT__CHOOSE_CARD_NUM_Desc = {
    Text = "A quantidade de cartas de seleção de evento é insuficiente"
  },
  ErrCode_ERR_EVENT__CHOOSE_RELIC_NUM_Desc = {
    Text = "Número insuficiente de criações de evento selecionadas"
  },
  ErrCode_ERR_EXCLUSIVECARD_CARD_CONFIG_NOT_FOUND_Desc = {
    Text = "Informação do cartão exclusivo não encontrada"
  },
  ErrCode_ERR_EXCLUSIVECARD_ROLE_NOT_FOUND_Desc = {
    Text = "Rota de upgrade sem ID de personagem"
  },
  ErrCode_ERR_EXCLUSIVE_CARD_INVALID_Desc = {
    Text = "Carta exclusiva não desbloqueada"
  },
  ErrCode_ERR_EXCLUSIVE_CARD_NOT_CHANGE_Desc = {
    Text = "Carta exclusiva sem mudanças, não pode trocar"
  },
  ErrCode_ERR_EXCLUSIVE_CARD_NOT_SWITCH_Desc = {
    Text = "Falha ao trocar carta exclusiva"
  },
  ErrCode_ERR_EXCLUSIVE_CARD_NOT_UPGRADE_SWITCH_Desc = {
    Text = "Carta exclusiva não melhorada, não pode trocar"
  },
  ErrCode_ERR_EXCLUSIVE_CARD_UUID_NOT_FOUND_Desc = {
    Text = "UUID do cartão exclusivo não encontrado"
  },
  ErrCode_ERR_EXPIRED_SUPPORTLIST_Desc = {
    Text = "O Awakened Ally não está mais disponível. Atualize a lista de Awakened Allies e selecione novamente."
  },
  ErrCode_ERR_FACTORY_COMPOSE_ITEM_LOCK_Desc = {
    Text = "Item de síntese não desbloqueado"
  },
  ErrCode_ERR_FACTORY_COMPOSE_NOT_CURRENCY_Desc = {
    Text = "Faltam moedas necessárias para a combinação do item"
  },
  ErrCode_ERR_FACTORY_COMPOSE_NOT_ITEMS_Desc = {
    Text = "Faltam outros itens necessários para a combinação do item"
  },
  ErrCode_ERR_FACTORY_EXIST_Desc = {
    Text = "Construção já existe, não pode ser construída novamente"
  },
  ErrCode_ERR_FACTORY_HAVE_ACTOR_Desc = {
    Text = "Posição já ocupada por um Despertado, não pode ser usada"
  },
  ErrCode_ERR_FACTORY_MAX_LEVEL_Desc = {
    Text = "Construção atingiu o nível máximo"
  },
  ErrCode_ERR_FACTORY_NOT_EXIST_Desc = {
    Text = "Construção não existe"
  },
  ErrCode_ERR_FACTORY_UPGRADE_CONDITION_Desc = {
    Text = "Condições insuficientes para subir/construir edifício"
  },
  ErrCode_ERR_FACTORY_UPGRADE_ITEMS_Desc = {
    Text = "Materiais necessários para atualização/edificação insuficientes"
  },
  ErrCode_ERR_GAIN_BATTLE_PRIZE_Desc = {
    Text = "Nenhum recompensa disponível para resgatar no nó atual"
  },
  ErrCode_ERR_GAMECOPY_CHALLENGETIMES_NOT_ENOUGH_Desc = {
    Text = "Sem tentativas de desafio"
  },
  ErrCode_ERR_GAMECOPY_ENERGY_NOT_ENOUGH_Desc = {
    Text = "Atualmente, sua vitalidade está muito baixa, você já está em estado de fraqueza"
  },
  ErrCode_ERR_GAMECOPY_MOPPING_LOCK_Desc = {
    Text = "Nível de exploração da masmorra 2 desbloqueado"
  },
  ErrCode_ERR_GAMECOPY_NOF_FINISH_Desc = {
    Text = "Após completar uma exploração, pode explorar instantaneamente"
  },
  ErrCode_ERR_GAMECOPY_NOT_Desc = {
    Text = "Erro na masmorra"
  },
  ErrCode_ERR_GAMECOPY_NOT_FIND_Desc = {
    Text = "Sem masmorras encontradas"
  },
  ErrCode_ERR_GEAR_BLOCK_Desc = {
    Text = "Nó não desbloqueado"
  },
  ErrCode_ERR_GEAR_FINISH_Desc = {
    Text = "Nó concluído"
  },
  ErrCode_ERR_GEAR_NOT_FINISH_Desc = {
    Text = "Nó não concluído"
  },
  ErrCode_ERR_GEAR_NOT_NEIGHBORING_Desc = {
    Text = "Nós não adjacentes"
  },
  ErrCode_ERR_GEAR_SHOP_NOT_NUM_Desc = {
    Text = "Atualizações da loja insuficientes"
  },
  ErrCode_ERR_HOME_PLAYERLEVEL_LOCK_Desc = {
    Text = "Nível do Jogador Insuficiente"
  },
  ErrCode_ERR_ILLEGAL_CHARACTER_Desc = {
    Text = "Resumo contém caracteres ilegais, por favor, insira novamente"
  },
  ErrCode_ERR_INOTHERBATTLE_Desc = {
    Text = "O oponente está investigando ou em outro modo de jogo"
  },
  ErrCode_ERR_INVALID_INDEX_Desc = {
    Text = "Índice Errado"
  },
  ErrCode_ERR_INVITE_EACH_Desc = {
    Text = "Você já é o convidador do outro"
  },
  ErrCode_ERR_INVITE_REPEAT_Desc = {
    Text = "Já possui um convidado"
  },
  ErrCode_ERR_IN_COPIES_Desc = {
    Text = "Erro de status da masmorra, faça login novamente"
  },
  ErrCode_ERR_IN_PVP_WATCH_Desc = {
    Text = "Você já está assistindo."
  },
  ErrCode_ERR_ITEM_BAG_FULL_Desc = {
    Text = "Mochila cheia"
  },
  ErrCode_ERR_ITEM_CHARGES_USEDUP_Desc = {
    Text = "Número máximo de compras atingido hoje"
  },
  ErrCode_ERR_ITEM_HAS_BEEN_EQUIP_Desc = {
    Text = "Item equipado"
  },
  ErrCode_ERR_ITEM_HAS_LOCKED_Desc = {
    Text = "Item bloqueado"
  },
  ErrCode_ERR_ITEM_HAS_UNLOCKED_Desc = {
    Text = "Item não bloqueado"
  },
  ErrCode_ERR_ITEM_MAX_STAGE_Desc = {
    Text = "Item no nível máximo"
  },
  ErrCode_ERR_ITEM_NOT_ENOUGH_Desc = {
    Text = "Item insuficiente"
  },
  ErrCode_ERR_ITEM_NOT_FIND_Desc = {
    Text = "Item não encontrado"
  },
  ErrCode_ERR_ITEM_NOT_MATCH_Desc = {
    Text = "Item incompatível"
  },
  ErrCode_ERR_ITEM_NOT_USE_Desc = {
    Text = "Item não utilizável"
  },
  ErrCode_ERR_ITEM_REPEAT_Desc = {
    Text = "Item duplicado"
  },
  ErrCode_ERR_ITEM_START_DROP_DATE_Desc = {
    Text = "A roda do destino ou a chave ainda não estão disponíveis"
  },
  ErrCode_ERR_ITEM_SUB_NUM_FAULT_Desc = {
    Text = "Quantidade de itens incorreta"
  },
  ErrCode_ERR_ITEM_UNUSABLE_Desc = {
    Text = "Item não utilizável"
  },
  ErrCode_ERR_LAST_GEAR_NOT_FIND_Desc = {
    Text = "Nó de gatilho anterior não encontrado"
  },
  ErrCode_ERR_LEAVE_NOT_CONDITION_Desc = {
    Text = "Energia insuficiente para ativar portal, precisa de {s1} energia"
  },
  ErrCode_ERR_LEVEL_MAX_Desc = {
    Text = "Nível máximo atingido"
  },
  ErrCode_ERR_LOCKED_Desc = {
    Text = "Não desbloqueado"
  },
  ErrCode_ERR_LOCK_COPIESAREA_Desc = {
    Text = "Área da masmorra ainda não desbloqueada"
  },
  ErrCode_ERR_LOCK_COPIESPLOTMOPPING_Desc = {
    Text = "Linha de enredo ainda não desbloqueada"
  },
  ErrCode_ERR_LOCK_COPIES_Desc = {
    Text = "Escolha masmorra não desbloqueada"
  },
  ErrCode_ERR_LOCK_SROTYLINE_Desc = {
    Text = "Escolha linha de história não desbloqueada"
  },
  ErrCode_ERR_LOGIN_SERVER_Desc = {
    Text = "Erro no servidor de login"
  },
  ErrCode_ERR_MAIL_ITEM_GAIN_Desc = {
    Text = "Anexo recebido"
  },
  ErrCode_ERR_MAIL_NOT_FIND_Desc = {
    Text = "E-mail não existe"
  },
  ErrCode_ERR_MATCH_FAIL_Desc = {
    Text = "Falha na correspondência"
  },
  ErrCode_ERR_MAXSUMMONLIMIT_Desc = {
    Text = "Já atingiu o número máximo de despertares!"
  },
  ErrCode_ERR_MONEYCHALLENGE_NOT_CHALLENGE_Desc = {
    Text = "Desafio de ouro não disponível"
  },
  ErrCode_ERR_MONEYCHALLENGE_NOT_CHOOSE_ROUSE_Desc = {
    Text = "Escolha o Despertado para a equipe"
  },
  ErrCode_ERR_MONEYCHALLENGE_NOT_CONDITION_Desc = {
    Text = "Desafio de ouro não desbloqueado - complete a missão de investigação designada"
  },
  ErrCode_ERR_NAME_CHANGE_COOLTIME_Desc = {
    Text = "O tempo para mudar o nome novamente ainda não chegou, por favor Esperar"
  },
  ErrCode_ERR_NAME_ILLEGAL_CHARACTER_Desc = {
    Text = "O nome contém caracteres ilegais, por favor insira novamente"
  },
  ErrCode_ERR_NAME_NOT_LENGTH_Desc = {
    Text = "O comprimento do nome é inválido, deve ter entre 2 e 4 caracteres"
  },
  ErrCode_ERR_NOTE_LENGTH_LIMIT_Desc = {
    Text = "Caracteres muito longos"
  },
  ErrCode_ERR_NOTE_LENGTH_SHORT_Desc = {
    Text = "Texto inserido muito curto"
  },
  ErrCode_ERR_NOT_ENOUGH_INTEGRAL_Desc = {
    Text = "Sem pontos suficientes"
  },
  ErrCode_ERR_NOT_HAVE_ITEM_Desc = {
    Text = "Você não tem este item"
  },
  ErrCode_ERR_NOT_IN_PVP_Desc = {
    Text = "O outro jogador saiu do PvP."
  },
  ErrCode_ERR_NOT_IN_PVP_WATCH_Desc = {
    Text = "Você não está mais assistindo."
  },
  ErrCode_ERR_NOT_MOVE_Desc = {
    Text = "Não pode se mover"
  },
  ErrCode_ERR_NOT_OPEN_Desc = {
    Text = "Função ainda não disponível"
  },
  ErrCode_ERR_NOT_PRIZE_CONDITION_Desc = {
    Text = "Recompensa não atende aos requisitos, não pode ser recebida"
  },
  ErrCode_ERR_NO_AWAKER_DETAIL_Desc = {
    Text = "Atualizando perfil, verifique novamente mais tarde"
  },
  ErrCode_ERR_NO_FRIEND_GAME_Desc = {
    Text = "Nenhum amistoso em andamento"
  },
  ErrCode_ERR_NO_TRINKET_Desc = {
    Text = "Nenhum pacto ocioso"
  },
  ErrCode_ERR_NPC_DATA_Desc = {
    Text = "Erro nos dados do NPC"
  },
  ErrCode_ERR_NPC_FINISH_Desc = {
    Text = "Npc já foi ativado"
  },
  ErrCode_ERR_NPC_NOT_FIND_Desc = {
    Text = "NPC não existe"
  },
  ErrCode_ERR_OFFLINE_Desc = {
    Text = "O oponente não está online"
  },
  ErrCode_ERR_PLAYERLEVEL_NOT_ENOUGH_Desc = {
    Text = "Nível do Jogador Insuficiente"
  },
  ErrCode_ERR_PLOTMOP_STARLIMIT_Desc = {
    Text = "Estrelas insuficientes na linha de enredo, não é possível varrer"
  },
  ErrCode_ERR_PLOTSAY_NOT_END_Desc = {
    Text = "Sem eventos de diálogo encontrados"
  },
  ErrCode_ERR_PLOT_BUY_TIMES_NOT_ENOUGH_Desc = {
    Text = "Tentativas de desafio da linha de enredo insuficientes"
  },
  ErrCode_ERR_PRIZE_GAIN_Desc = {
    Text = "Recompensa Recebida"
  },
  ErrCode_ERR_PRIZE_NOT_FIND_Desc = {
    Text = "Sem esta recompensa"
  },
  ErrCode_ERR_PUTENCHANT_FAIL_Desc = {
    Text = "Falha na Inserção de Runa"
  },
  ErrCode_ERR_PVPCOLLECT_NOT_FIND_Desc = {
    Text = "Não obteve coleção PVP"
  },
  ErrCode_ERR_PVPTEAM_NEED_KEEPERSKILL_Desc = {
    Text = "Faltam chaves para a equipe de traphase"
  },
  ErrCode_ERR_PVPTEAM_NEED_WEAPON_Desc = {
    Text = "Faltam rodas do destino para a equipe de traphase"
  },
  ErrCode_ERR_PVP_DRAFT_LOCK_Desc = {
    Text = "Condições para ativar o modo de seleção da roda não atendidas"
  },
  ErrCode_ERR_PVP_NOT_COOLTIME_Desc = {
    Text = "Desafio em cooldown"
  },
  ErrCode_ERR_PVP_NOT_COUNT_Desc = {
    Text = "Sem tentativas de desafio"
  },
  ErrCode_ERR_PVP_NOT_FIND_OTHER_Desc = {
    Text = "Sem oponentes para desafiar"
  },
  ErrCode_ERR_PVP_NOT_FIND_ROUSE_Desc = {
    Text = "Escolha o Despertado para a equipe"
  },
  ErrCode_ERR_PVP_OverWinTime_Desc = {
    Text = "Um dos dois já venceu duas vezes, não pode haver outra partida"
  },
  ErrCode_ERR_PVP_QUIT_Desc = {
    Text = "Adversário saiu"
  },
  ErrCode_ERR_PVP_ROOM_NOT_EXIST_Desc = {
    Text = "Combate de senha não existe ou está desatualizado"
  },
  ErrCode_ERR_RANK_OUT_OF_RANGE_Desc = {
    Text = "No momento, não é possível visualizar informações de classificação além da posição 2000."
  },
  ErrCode_ERR_RECHARGE_NOT_CONFIG_Desc = {
    Text = "Configuração de recarga não encontrada"
  },
  ErrCode_ERR_RECHARGE_NOT_FREE_Desc = {
    Text = "Recarga gratuita já feita, não pode recarregar novamente"
  },
  ErrCode_ERR_REFRESH_NUM_LIMIT_Desc = {
    Text = "Limite de atualizações de mercadorias atingido"
  },
  ErrCode_ERR_RELATION_Desc = {
    Text = "Não estão seguindo um ao outro"
  },
  ErrCode_ERR_RELIC_FULL_Desc = {
    Text = "Inventário cheio"
  },
  ErrCode_ERR_REQUEST_CD_Desc = {
    Text = "Pedidos muito frequentes, tente novamente mais tarde"
  },
  ErrCode_ERR_ROLE_ADVANCE_NOT_ITEM_Desc = {
    Text = "Materiais insuficientes para a elite"
  },
  ErrCode_ERR_ROLE_ADVANCE_NOT_MONEY_Desc = {
    Text = "Moeda insuficiente para upgrade do desperto"
  },
  ErrCode_ERR_ROLE_DATA_Desc = {
    Text = "Erro de dados do personagem"
  },
  ErrCode_ERR_ROLE_ENERGY_FULL_Desc = {
    Text = "A chegada do despertador está completa, não pode mais ser elevada"
  },
  ErrCode_ERR_ROLE_LEVEl_NOENOUGH_Desc = {
    Text = "Nível dos Despertos insuficiente"
  },
  ErrCode_ERR_ROLE_MAX_LEVEL_Desc = {
    Text = "Despertado atingiu o nível máximo, não pode evoluir"
  },
  ErrCode_ERR_ROLE_MONEY_NOT_ENOUGH_Desc = {
    Text = "Moeda insuficiente"
  },
  ErrCode_ERR_ROLE_NOT_ADVANCE_Desc = {
    Text = "O despertador já evoluiu para o nível máximo"
  },
  ErrCode_ERR_ROLE_NOT_ARRIVED_MAXLEVEL_Desc = {
    Text = "Não atingiu o nível máximo, não pode avançar"
  },
  ErrCode_ERR_ROLE_NOT_FIND_Desc = {
    Text = "Sem dados de despertos encontrados"
  },
  ErrCode_ERR_ROLE_NOT_SKILL_Desc = {
    Text = "Despertado não tem habilidades"
  },
  ErrCode_ERR_ROLE_NOT_SLOTDATA_Desc = {
    Text = "Sem informações de slots"
  },
  ErrCode_ERR_ROLE_POTENCY_MAX_Desc = {
    Text = "Potencial do Despertado atingiu o nível máximo"
  },
  ErrCode_ERR_ROLE_POTENCY_UPGRADE_NOT_ITEM_Desc = {
    Text = "Faltam itens para o nível de potencial do despertador"
  },
  ErrCode_ERR_ROLE_SKILL_LOCKED_Desc = {
    Text = "Habilidade do Despertado não desbloqueada"
  },
  ErrCode_ERR_ROLE_SKILL_MAX_Desc = {
    Text = "Habilidade no nível máximo"
  },
  ErrCode_ERR_ROLE_SKILL_UPGRADE_NOT_ITEM_Desc = {
    Text = "Item de aprimoramento de habilidade insuficiente"
  },
  ErrCode_ERR_ROLE_SKILL_UPGRADE_NOT_MONEY_Desc = {
    Text = "Moeda de aprimoramento de habilidade insuficiente"
  },
  ErrCode_ERR_ROLE_SLOT_MAX_LEVEL_Desc = {
    Text = "Nível máximo atingido"
  },
  ErrCode_ERR_ROLE_SLOT_UPGRADE_NOT_NUMBER_Desc = {
    Text = "Sem mais tentativas de upgrade manual"
  },
  ErrCode_ERR_ROLE_STAGE_Desc = {
    Text = "Avançado, não pode avançar novamente"
  },
  ErrCode_ERR_ROLE_UPLEVEL_NOT_ITEM_Desc = {
    Text = "Itens necessários para a ascensão do despertador são insuficientes"
  },
  ErrCode_ERR_ROLE_UPLEVEL_NOT_MONEY_Desc = {
    Text = "Moeda insuficiente para upgrade do desperto"
  },
  ErrCode_ERR_SCHOOL_NOT_MATCH_Desc = {
    Text = "Domínio não atende aos requisitos"
  },
  ErrCode_ERR_SCHOOL_TOWN_AWAKER_REQUIREMENT_Desc = {
    Text = "Combatentes na torre de domínio não atendem aos requisitos"
  },
  ErrCode_ERR_SCHOOL_TOWN_BATCH_MATCH_Desc = {
    Text = "O nível que você entrou não está entre os níveis abertos atualmente"
  },
  ErrCode_ERR_SCHOOL_TOWN_SAME_AWAKER_Desc = {
    Text = "Torres de domínio não podem levar mesmos combatentes"
  },
  ErrCode_ERR_SENIORMONEY_NOT_ENOUGH_Desc = {
    Text = "Núcleo Prateado insuficiente"
  },
  ErrCode_ERR_SERVER_CLOSED_Desc = {
    Text = "Manutenção do campus em andamento, aguarde a conclusão"
  },
  ErrCode_ERR_SERVER_NOT_START_Desc = {
    Text = "Serviço não iniciado"
  },
  ErrCode_ERR_SHOP_BUY_Desc = {
    Text = "Produto comprado"
  },
  ErrCode_ERR_SHOP_CUSTOM_CMD_Desc = {
    Text = "Atualmente não é possível realizar a detecção"
  },
  ErrCode_ERR_SHOP_GOODS_EXPIRE_Desc = {
    Text = "Produto expirado, não pode ser trocado"
  },
  ErrCode_ERR_SHOP_GOODS_NOT_ENGHOU_Desc = {
    Text = "O item à venda está fora de estoque"
  },
  ErrCode_ERR_SHOP_NOT_DATA_Desc = {
    Text = "Sem dados da loja"
  },
  ErrCode_ERR_SHOP_NOT_Desc = {
    Text = "Sem este tipo de loja"
  },
  ErrCode_ERR_SHOP_NOT_GOODS_Desc = {
    Text = "Sem este item à venda"
  },
  ErrCode_ERR_SHOP_NOT_GOODS_SELL_Desc = {
    Text = "Produto não disponível na loja"
  },
  ErrCode_ERR_SHOP_NOT_REFRESH_NUM_Desc = {
    Text = "Sem tentativas de atualização"
  },
  ErrCode_ERR_SHOP_NOT_SELL_Desc = {
    Text = "Produto não disponível na loja"
  },
  ErrCode_ERR_SHOP_REFRESH_Desc = {
    Text = "Atualização não disponível, não está em um nó de loja"
  },
  ErrCode_ERR_SOCIAL_NO_ROLE_Desc = {
    Text = "Este jogador não existe"
  },
  ErrCode_ERR_STAGE_GROUP_BAN_BY_TASK_Desc = {
    Text = "Todas as cópias desta Visão Primordial foram eliminadas"
  },
  ErrCode_ERR_STAGE_GROUP_TYPE_BAN_BY_DAILY_WIN_COUNT_Desc = {
    Text = "Limite de desafios diários por tipo de fase atingido"
  },
  ErrCode_ERR_SUMMON_CLICKTOOFAST_Desc = {
    Text = "Clique com muita frequência, tente novamente mais tarde"
  },
  ErrCode_ERR_SUMMON_NOT_OPEN_Desc = {
    Text = "Função de despertar não ativada"
  },
  ErrCode_ERR_TALENT_ACTIVE_CONDITION_Desc = {
    Text = "Condições de ativação insuficientes"
  },
  ErrCode_ERR_TALENT_ACTIVE_Desc = {
    Text = "Ressonância já ativada, não é necessário reativar"
  },
  ErrCode_ERR_TALENT_INIT_STATE_NOT_RESET_Desc = {
    Text = "Estado inicial da ressonância não pode ser redefinido"
  },
  ErrCode_ERR_TALENT_ITEM_NOT_ENOUGH_Desc = {
    Text = "Materiais de ressonância insuficientes"
  },
  ErrCode_ERR_TALENT_MAX_LEVEL_Desc = {
    Text = "Pontos de ressonância atingiram o nível máximo"
  },
  ErrCode_ERR_TALENT_NOT_COPIES_Desc = {
    Text = "Nenhuma ressonância encontrada na masmorra"
  },
  ErrCode_ERR_TALENT_NOT_FIND_Desc = {
    Text = "Sem dados de ressonância encontrados"
  },
  ErrCode_ERR_TALENT_NOT_FIND_LEVEL_Desc = {
    Text = "Nenhum dado de nível de ponto de ressonância encontrado"
  },
  ErrCode_ERR_TALENT_NOT_RESET_NUM_Desc = {
    Text = "Sem tentativas de reset"
  },
  ErrCode_ERR_TALENT_UNLOCK_Desc = {
    Text = "Efeito de produção do Despertado desbloqueado, não precisa desbloquear novamente"
  },
  ErrCode_ERR_TASKMODULE_PRIZE_NOT_GAIN_Desc = {
    Text = "Recompensa Recebida"
  },
  ErrCode_ERR_TASK_APPOINT_TASK_FINISH_Desc = {
    Text = "Missão delegada concluída, não pode ser revogada"
  },
  ErrCode_ERR_TASK_DELEGATE_NOT_COND_Desc = {
    Text = "Condições de delegação insuficientes"
  },
  ErrCode_ERR_TASK_FINISH_Desc = {
    Text = "Missão concluída"
  },
  ErrCode_ERR_TASK_NOT_FIND_Desc = {
    Text = "Nenhuma missão encontrada"
  },
  ErrCode_ERR_TASK_NOT_GAINPRIZE_Desc = {
    Text = "Missão não concluída, não é possível receber a recompensa"
  },
  ErrCode_ERR_TEAM_NAME_ILLEGLE_Desc = {
    Text = "Nome da equipe não pode conter caracteres não chineses ou não ingleses"
  },
  ErrCode_ERR_TEAM_NAME_TOO_LONG_Desc = {
    Text = "Nome da equipe não pode ter mais de 8 caracteres"
  },
  ErrCode_ERR_TEAM_NEED_4_AWAKER_Desc = {
    Text = "Necessário quatro Despertos na equipe para entrar na fase"
  },
  ErrCode_ERR_TEAM_NO_TEAM_Desc = {
    Text = "Configuração da equipe não encontrada"
  },
  ErrCode_ERR_TEAM_NO_WEAPON_SLOT_Desc = {
    Text = "Despertos da equipe sem Mandala configurada"
  },
  ErrCode_ERR_TEAM_SCHOOLMIX_Desc = {
    Text = "Erro na Formação da Equipe de Investigação"
  },
  ErrCode_ERR_TEAM_WEAPON_NOT_EXISTS_Desc = {
    Text = "Roda do destino inexistente"
  },
  ErrCode_ERR_TICKET_NOT_ENOUGH_Desc = {
    Text = "Prova insuficiente"
  },
  ErrCode_ERR_TOKEN_Desc = {
    Text = "Erro de Token de login"
  },
  ErrCode_ERR_TRIGGER_NOT_FIND_Desc = {
    Text = "Nó de gatilho atual não encontrado"
  },
  ErrCode_ERR_TRINKET_NOT_TRAINING_Desc = {
    Text = "Acessório Não Transcrito, Não Pode Substituir Atributos"
  },
  ErrCode_ERR_UNATTEN_FIRST_Desc = {
    Text = "Cancele o seguimento antes de bloquear"
  },
  ErrCode_ERR_UNIT_USED_ONCE_Desc = {
    Text = "O desperto, a roda do destino ou o selo já foram utilizados hoje nesta mecânica de jogo"
  },
  ErrCode_ERR_UNLOCK_SUB_PLOT_AVAILABLE_Desc = {
    Text = "Falha ao desbloquear missão secundária: missão disponível"
  },
  ErrCode_ERR_UNLOCK_SUB_PLOT_NOT_OPEN_Desc = {
    Text = "Falha ao desbloquear missão secundária: missão não iniciada"
  },
  ErrCode_ERR_UNLOCK_SUB_PLOT_NO_UNLOCKITEM_Desc = {
    Text = "Falha ao desbloquear missão secundária: item de desbloqueio não necessário"
  },
  ErrCode_ERR_UNLOCK_SUB_PLOT_UNLOCKED_Desc = {
    Text = "Falha ao desbloquear missão secundária: missão já desbloqueada"
  },
  ErrCode_ERR_VERSION_TOO_OLD_Desc = {
    Text = "Versão incompatível, por favor, atualize o cliente; se já atualizou, aguarde a manutenção do campus"
  },
  ErrCode_ERR_WATCH_FULL_Desc = {
    Text = "As vagas para espectadores do outro jogador estão lotadas."
  },
  ErrCode_ERR_WATCH_HIDE_Desc = {
    Text = "O outro jogador desativou o modo espectador."
  },
  ErrCode_ERR_WATCH_KICKED_Desc = {
    Text = "Você foi removido da lista de espectadores desta partida e não pode voltar."
  },
  ErrCode_FAILED_Desc = {Text = "Falha"},
  ErrCode_IS_CREATE_ROLE_Desc = {
    Text = "Personagem já existente, não precisa criar novamente"
  },
  ErrCode_SUCCESS_Desc = {
    Text = "Operação bem-sucedida"
  }
})
return Text_ErrCode
