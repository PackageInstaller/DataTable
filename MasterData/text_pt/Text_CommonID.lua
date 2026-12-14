__reload_all = true
local System = require("System.System")
local readonly = System.readonly
local Text_CommonID = readonly({
  CommonID_Account_Desc = {Text = "Conta"},
  CommonID_AchieveCommemorativeData_Dmg_Desc = {
    Text = "Dano máximo"
  },
  CommonID_AchieveCommemorativeData_Poison_Desc = {
    Text = "Nível máximo"
  },
  CommonID_AchieveCommemorativeData_Time_Desc = {
    Text = "Tempo de conclusão"
  },
  CommonID_AchieveType0_Desc = {
    Text = "Todas as conquistas"
  },
  CommonID_AchieveType1_Desc = {
    Text = "História de Crescimento"
  },
  CommonID_AchieveType2_Desc = {
    Text = "Marca de Investigação"
  },
  CommonID_AchieveType3_Desc = {
    Text = "Registro de combate"
  },
  CommonID_AchieveType4_Desc = {
    Text = "Carreira de Guardião do Segredo"
  },
  CommonID_Add_State_Desc = {
    Text = "Adicionar Estado"
  },
  CommonID_All_Desc = {Text = "Todos"},
  CommonID_AnyAvgFirstTrigger_Desc = {
    Text = "Condição de conclusão da missão: desencadear qualquer nó de enredo"
  },
  CommonID_AnyEntryInGroupUnlock_Desc = {
    Text = "Condição de conclusão da missão: desbloquear qualquer entrada do bestiário"
  },
  CommonID_AnyEventFirstTrigger_Desc = {
    Text = "Condição de conclusão da missão: desencadear qualquer evento"
  },
  CommonID_AnyItemFirstGet_Desc = {
    Text = "Condição de conclusão da missão: obter qualquer item"
  },
  CommonID_AnyNodeTypeFirstTrigger_Desc = {
    Text = "Condição de conclusão da missão: desencadear qualquer tipo de nó"
  },
  CommonID_AnyRelicFirstGet_Desc = {
    Text = "Condição de conclusão da missão: obter qualquer criação"
  },
  CommonID_AnyStageFirstClear_Desc = {
    Text = "Condição de conclusão da missão: completar qualquer nível da lista pela primeira vez"
  },
  CommonID_AppointTaskRewardAdd_Desc = {
    Text = "Recompensa adicional pela delegação"
  },
  CommonID_Attr_Promote_Desc = {
    Text = "Aumento de atributos"
  },
  CommonID_AwakerDied_Desc = {
    Text = "Despertador morto"
  },
  CommonID_AwakerMonster_Desc = {
    Text = "Chefe do corpo desperto"
  },
  CommonID_BN_Desc = {
    Text = "Bengali (alpha)"
  },
  CommonID_BanBattlePos_Desc = {
    Text = "Não pode ser usado em batalha"
  },
  CommonID_Battle_Desc = {Text = "Batalha"},
  CommonID_Blue_Desc = {Text = "Azul"},
  CommonID_Boss_Desc = {Text = "Líder"},
  CommonID_BundleShortcutKey_Desc = {
    Text = "Vinculação de teclas"
  },
  CommonID_CN_Desc = {
    Text = "Chinês Simplificado"
  },
  CommonID_CardBorder_Desc = {
    Text = "Cosmético de Carta"
  },
  CommonID_CardSlots_LevelUp_Desc = {
    Text = "Slot de upgrade"
  },
  CommonID_Card_AdvancedImagery_Desc = {
    Text = "Imagens avançadas"
  },
  CommonID_Card_AttachPost_Desc = {Text = "Perseguir"},
  CommonID_Card_Awake_Desc = {
    Text = "Despertar do Conhecimento Espiritual"
  },
  CommonID_Card_Curse_Desc = {
    Text = "Carta de sintoma"
  },
  CommonID_Card_Defend_Desc = {
    Text = "Carta de Defesa"
  },
  CommonID_Card_Developing_Desc = {
    Text = "Em desenvolvimento"
  },
  CommonID_Card_Extend_Desc = {
    Text = "Carta derivada"
  },
  CommonID_Card_Fraud_Desc = {Text = "Fraude"},
  CommonID_Card_Imagery_Desc = {Text = "Imagem"},
  CommonID_Card_Inscription_Desc = {
    Text = "Carta de glifo"
  },
  CommonID_Card_KeeperSkill_Desc = {
    Text = "Cartão de Chave"
  },
  CommonID_Card_Potion_Desc = {
    Text = "Carta de poção"
  },
  CommonID_Card_Skill_Desc = {
    Text = "Carta de habilidade"
  },
  CommonID_Card_StarSign_Desc = {
    Text = "Carta de asterismo"
  },
  CommonID_Card_State_Desc = {
    Text = "Carta de estado"
  },
  CommonID_Card_Strike_Desc = {
    Text = "Carta de golpe"
  },
  CommonID_Card_Weapon_Desc = {
    Text = "Carta da roda do destino"
  },
  CommonID_CastSkillLevel_Desc = {
    Text = "Nível de habilidade de feitiço"
  },
  CommonID_Challenge_Desc = {
    Text = "Investigação"
  },
  CommonID_Change_Skill_Desc = {
    Text = "Substituir habilidade"
  },
  CommonID_Chinese_Desc = {Text = "Chinês"},
  CommonID_ChooseHandCard_Desc = {
    Text = "Escolha carta na mão"
  },
  CommonID_ClickToQuit_Desc = {
    Text = "Clique para sair"
  },
  CommonID_ClickToView_Desc = {
    Text = "Clique para ver"
  },
  CommonID_Click_Desc = {
    Text = "Clique para ir"
  },
  CommonID_Close_Desc = {Text = "Fechar"},
  CommonID_ComingSoon_Desc = {Text = "Aguarde"},
  CommonID_CommonAttr_Desc = {
    Text = "Bônus de Atributo Geral"
  },
  CommonID_Common_Desc = {Text = "Comum"},
  CommonID_ContinuousSound_Desc = {
    Text = "Reprodução contínua"
  },
  CommonID_CopperAchieve_Desc = {Text = "Cobre"},
  CommonID_CountingStart_Desc = {
    Text = "Contagem regressiva iniciada durante o turno da equipe"
  },
  CommonID_Custom_Desc = {
    Text = "Personalizado"
  },
  CommonID_DE_Desc = {
    Text = "Alemão (GPT beta)"
  },
  CommonID_DPS_Desc = {Text = "Dano"},
  CommonID_DepressionHit_Desc = {
    Text = "Receber golpe depressão"
  },
  CommonID_DisableKeeperSkill_Desc = {
    Text = "Desativar habilidades do protagonista"
  },
  CommonID_DisableTrinketSuitEffect_Desc = {
    Text = "Pacto desativado"
  },
  CommonID_DisableWeapon_Desc = {
    Text = "Desativar Roda do destino"
  },
  CommonID_Display_Desc = {Text = "Tela"},
  CommonID_DropdownList_Desc = {
    Text = "Lista suspensa"
  },
  CommonID_EN_Desc = {
    Text = "Inglês (GPT beta)"
  },
  CommonID_ES_Desc = {
    Text = "Espanhol (GPT beta)"
  },
  CommonID_Elite_Desc = {Text = "Elite"},
  CommonID_EmojiType_10_Desc = {
    Text = "Mini Missaga"
  },
  CommonID_EmojiType_11_Desc = {
    Text = "Turno inverso"
  },
  CommonID_EmojiType_12_Desc = {
    Text = "Rotina de Missaga"
  },
  CommonID_EmojiType_13_Desc = {
    Text = "Feliz Missaga"
  },
  CommonID_EmojiType_14_Desc = {
    Text = "Triste Missaga"
  },
  CommonID_EmojiType_15_Desc = {
    Text = "Vida no Campus"
  },
  CommonID_EmojiType_16_Desc = {Text = "Dia de paz"},
  CommonID_EmojiType_17_Desc = {
    Text = "Tempo Livre"
  },
  CommonID_EmojiType_18_Desc = {
    Text = "Misaq do Coração"
  },
  CommonID_EmojiType_19_Desc = {
    Text = "Férias de Misaq"
  },
  CommonID_EmojiType_1_Desc = {
    Text = "Missaga Macia"
  },
  CommonID_EmojiType_20_Desc = {
    Text = "Misaq do Festival de Inverno"
  },
  CommonID_EmojiType_21_Desc = {
    Text = "Festa de Gengibre"
  },
  CommonID_EmojiType_22_Desc = {
    Text = "Fatos Divertidos do Campus"
  },
  CommonID_EmojiType_23_Desc = {
    Text = "Investigador de Misaq"
  },
  CommonID_EmojiType_24_Desc = {
    Text = "Peça interlúdio de Misaq"
  },
  CommonID_EmojiType_25_Desc = {
    Text = "Canção de Saya"
  },
  CommonID_EmojiType_2_Desc = {
    Text = "Noite anterior ao evento"
  },
  CommonID_EmojiType_3_Desc = {
    Text = "Aspectos do mundo"
  },
  CommonID_EmojiType_4_Desc = {
    Text = "Véspera do Q Esquecido"
  },
  CommonID_EmojiType_5_Desc = {
    Text = "Comunicação de Fase"
  },
  CommonID_EmojiType_6_Desc = {
    Text = "Brilhe Missaga"
  },
  CommonID_EmojiType_7_Desc = {
    Text = "Maluca Missaga"
  },
  CommonID_EmojiType_8_Desc = {
    Text = "Modo Fácil de Missaga"
  },
  CommonID_EmojiType_9_Desc = {
    Text = "Sabedoria Missaga"
  },
  CommonID_Enchant_Desc = {Text = "Gravura"},
  CommonID_Entrance_Desc = {
    Text = "Entrada de Pop-up"
  },
  CommonID_FALSE_Desc = {Text = "Não"},
  CommonID_FR_Desc = {
    Text = "Francês (GPT beta)"
  },
  CommonID_Forged_Desc = {Text = "Reforço"},
  CommonID_FreeBattlePos_Desc = {Text = "Luta livre"},
  CommonID_FullScreen_Desc = {Text = "Tela cheia"},
  CommonID_Gender_Boy_Desc = {Text = "Homem"},
  CommonID_Gender_Girl_Desc = {Text = "Mulher"},
  CommonID_GetLikeLevel_Desc = {Text = "Função"},
  CommonID_GmaeVoice_Desc = {
    Text = "Voz do jogo"
  },
  CommonID_GoldAchieve_Desc = {Text = "Ouro"},
  CommonID_Hall_Desc = {Text = "Salão"},
  CommonID_HarvestAdd_Desc = {
    Text = "Recompensa aumentada para o lar"
  },
  CommonID_HaveAwaker_Desc = {
    Text = "Condição de conclusão da missão: possuir qualquer Despertado da lista"
  },
  CommonID_HeadType_1_Desc = {
    Text = "Por nome da Chave de Prata"
  },
  CommonID_HeadType_2_Desc = {
    Text = "Foto do Arquivo Bobo"
  },
  CommonID_HeadType_3_Desc = {
    Text = "Ontem que não desvanece"
  },
  CommonID_HeadType_4_Desc = {
    Text = "Coleção de Selos"
  },
  CommonID_High_Desc = {Text = "Alto"},
  CommonID_Holy_Desc = {
    Text = "Sanctificação"
  },
  CommonID_ID_Desc = {
    Text = "Indonésio (GPT beta)"
  },
  CommonID_IT_Desc = {
    Text = "Italiano (alpha)"
  },
  CommonID_Image_Desc = {Text = "Imagem"},
  CommonID_Intent_AttackBuff_Desc = {
    Text = "Intenção do Monstro Atacar e Fortalecer"
  },
  CommonID_Intent_AttackDebuffD09Skill2_Desc = {
    Text = "Intenção do Monstro Atacar e Enfraquecer"
  },
  CommonID_Intent_AttackDebuff_Desc = {
    Text = "Intenção do Monstro Atacar e Enfraquecer"
  },
  CommonID_Intent_AttackDefence_Desc = {
    Text = "O monstro tem a intenção de atacar e defender"
  },
  CommonID_Intent_Attack_Desc = {
    Text = "Intenção do Monstro Atacar"
  },
  CommonID_Intent_Buff_Desc = {
    Text = "Intenção do Monstro Fortalecer"
  },
  CommonID_Intent_Burst2_Desc = {
    Text = "Intenção do Monstro Loucura Não-Ataque"
  },
  CommonID_Intent_Burst3_Desc = {
    Text = "O monstro tem a intenção de super loucura"
  },
  CommonID_Intent_Burst4_Desc = {
    Text = "Intenção do Monstro Lançar o Golpe Final"
  },
  CommonID_Intent_Burst_Desc = {
    Text = "Intenção do Monstro Loucura"
  },
  CommonID_Intent_DCB022Buff_Desc = {
    Text = "Intenção do Monstro Fortalecer"
  },
  CommonID_Intent_DCB024Buff_Desc = {
    Text = "Intenção do Monstro Fortalecer"
  },
  CommonID_Intent_Debuff_Desc = {
    Text = "Intenção do Monstro Enfraquecer"
  },
  CommonID_Intent_DefenceBuff_Desc = {
    Text = "O monstro tem a intenção de se defender e fortalecer"
  },
  CommonID_Intent_DefenceDebuff_Desc = {
    Text = "O monstro tem a intenção de se defender e enfraquecer"
  },
  CommonID_Intent_Defence_Desc = {
    Text = "O monstro tem a intenção de se defender"
  },
  CommonID_Intent_Dizzy_Desc = {
    Text = "Intenção do Monstro Atordoar"
  },
  CommonID_Intent_HeavyAttackDCB02_Desc = {
    Text = "Intenção do Monstro Ataque Pesado"
  },
  CommonID_Intent_HeavyAttack_Desc = {
    Text = "Intenção do Monstro Ataque Pesado"
  },
  CommonID_Intent_StrongBuff_Desc = {
    Text = "O monstro tem a intenção de fortalecer"
  },
  CommonID_Intent_StrongDebuff_Desc = {
    Text = "Intenção do Monstro Enfraquecimento Forte"
  },
  CommonID_Intent_Unknown1_Desc = {
    Text = "Intenção do Monstro Desconhecida"
  },
  CommonID_Intent_Unknown2_Desc = {
    Text = "Intenção do Monstro Desconhecida"
  },
  CommonID_Intent_Unknown3_Desc = {
    Text = "Intenção do Monstro Desconhecida"
  },
  CommonID_Intent_Unknown4_Desc = {
    Text = "Intenção do Monstro Desconhecida"
  },
  CommonID_Intent_Unknown5_Desc = {
    Text = "Intenção do Monstro Desconhecida"
  },
  CommonID_Intent_Unknown6_Desc = {
    Text = "Intenção do Monstro Desconhecida"
  },
  CommonID_Intent_Unknown_Desc = {
    Text = "Intenção do Monstro Desconhecida"
  },
  CommonID_ItemManagement_Desc = {Text = "Item"},
  CommonID_JP_Desc = {
    Text = "Japonês (GPT beta)"
  },
  CommonID_KR_Desc = {
    Text = "Coreano (GPT beta)"
  },
  CommonID_Keeper_Skill_Desc = {
    Text = "Habilidade do protagonista"
  },
  CommonID_KeyType_1_Desc = {
    Text = "Capítulo Esquecido"
  },
  CommonID_KeyType_2_Desc = {
    Text = "Domínio do Caos"
  },
  CommonID_KeyType_3_Desc = {
    Text = "Reino do mar profundo"
  },
  CommonID_KeyType_4_Desc = {
    Text = "Domínio de Carne e Sangue"
  },
  CommonID_KeyType_5_Desc = {
    Text = "Reino ultra"
  },
  CommonID_Key_Desc = {Text = "Tecla"},
  CommonID_Language_Desc = {Text = "Linguagem"},
  CommonID_LevelLimit_Promote_Desc = {
    Text = "Aumento do limite de nível"
  },
  CommonID_Low_Desc = {Text = "Baixo"},
  CommonID_Management_Desc = {
    Text = "Ir para Gerenciar"
  },
  CommonID_ManiaHit_Desc = {
    Text = "Receber golpe mania"
  },
  CommonID_MasterVolume_Desc = {
    Text = "Controle geral"
  },
  CommonID_MaterialsReturn_Desc = {
    Text = "Restaurar recursos consumidos"
  },
  CommonID_MessagePush_Desc = {
    Text = "Notificação"
  },
  CommonID_Message_Desc = {Text = "Mensagem"},
  CommonID_Middle_Desc = {Text = "Médio"},
  CommonID_Modify_Desc = {
    Text = "Clique para modificar"
  },
  CommonID_MonsterGrade1_Desc = {
    Text = "Um monstro pequeno"
  },
  CommonID_MonsterGrade2_Desc = {
    Text = "Monstro de Nível 2"
  },
  CommonID_MotherTreeMonster_Desc = {
    Text = "A árvore mãe"
  },
  CommonID_MultiplierXP_Desc = {
    Text = "Reforço de experiência em múltiplos níveis"
  },
  CommonID_Mute_Desc = {Text = "Silêncio"},
  CommonID_NotAwakerMonster_Desc = {
    Text = "Líder dos Não-Despertados"
  },
  CommonID_Open_Desc = {Text = "Abrir"},
  CommonID_OperationImpossible_Desc = {
    Text = "O jogador não consegue realizar a ação (jogar uma carta, ativar uma explosão de insanidade, etc.) por várias razões (falta de poder computacional, não ser o seu turno, estar selado ou petrificado, etc.)"
  },
  CommonID_OperationStop_Desc = {
    Text = "O tempo acumulado de pensamento durante o turno do nosso lado atingiu o valor máximo (configurado na tabela de constantes)"
  },
  CommonID_Orange_Desc = {Text = "Ouro"},
  CommonID_PT_Desc = {
    Text = "Português (GPT beta)"
  },
  CommonID_PVP_Desc = {
    Text = "Fase de Duelo"
  },
  CommonID_PassiveSkill_Desc = {
    Text = "Habilidade passiva"
  },
  CommonID_PersonalProfile_Desc = {
    Text = "Arquivo pessoal"
  },
  CommonID_PlayerEnter_Desc = {
    Text = "Jogo iniciado, após o jogador selecionar as cartas"
  },
  CommonID_PlayerFiles_Desc = {
    Text = "Arquivo do Guardião"
  },
  CommonID_Potency_Desc = {
    Text = "Despertar Espiritual"
  },
  CommonID_Privacy_Desc = {
    Text = "Privacidade"
  },
  CommonID_Purple_Desc = {
    Text = "Pêndulo crono"
  },
  CommonID_RU_Desc = {
    Text = "Russo (GPT beta)"
  },
  CommonID_RedGlow_Desc = {
    Text = "Efeito de Luz Vermelha"
  },
  CommonID_Red_Desc = {Text = "maldição"},
  CommonID_Redeem_Desc = {
    Text = "Ir para Trocar"
  },
  CommonID_ReletedAwakerInEnemies_Desc = {
    Text = "Diálogo entre Despertados do nosso lado e do lado inimigo"
  },
  CommonID_Relic_Desc = {Text = "Criação"},
  CommonID_Repair_Desc = {
    Text = "Ir para Reparar"
  },
  CommonID_ResNeedReduce_Desc = {
    Text = "Redução de recursos necessários"
  },
  CommonID_SUP_Desc = {Text = "Apoio"},
  CommonID_SellCard_Desc = {
    Text = "Vender cartas"
  },
  CommonID_ShortcutKey_Desc = {
    Text = "Tecla de atalho"
  },
  CommonID_SilverAchieve_Desc = {Text = "Prata"},
  CommonID_Sin_Desc = {
    Text = "Pecado original"
  },
  CommonID_SkillReady_Desc = {
    Text = "Instante em que a barra de insanidade está cheia e pode ser clicada para exaltar"
  },
  CommonID_Skill_LevelUp_Desc = {
    Text = "Subir habilidades"
  },
  CommonID_Slider_Desc = {
    Text = "Controle deslizante de valor"
  },
  CommonID_SlotCardLevel_Desc = {
    Text = "Nível de Slot Primordial"
  },
  CommonID_SoundBalance_Desc = {
    Text = "Equilíbrio de voz"
  },
  CommonID_SpecificCommunicateTrig_Desc = {
    Text = "Condição para completar a missão: Conversa com o transmissor designado ativada"
  },
  CommonID_StageDropAdd_Desc = {
    Text = "Aumento de produção na masmorra"
  },
  CommonID_StageGroupAllClear_Desc = {
    Text = "Condição de conclusão da missão: Concluir as fases dentro de um intervalo especificado de um capítulo; se nenhuma fase for especificada, todo o grupo de fases deve ser concluído\nParâmetro 1: ID do grupo de fases\nParâmetro 2: Fase.Sequência"
  },
  CommonID_Switch_Desc = {
    Text = "Interruptor"
  },
  CommonID_System_Desc = {Text = "Sistema"},
  CommonID_TH_Desc = {
    Text = "Tailandês (GPT beta)"
  },
  CommonID_TRUE_Desc = {Text = "Sim"},
  CommonID_TR_Desc = {
    Text = "Turco (alpha)"
  },
  CommonID_TW_Desc = {
    Text = "Chinês Tradicional"
  },
  CommonID_T_Desc = {Text = "Defensivo"},
  CommonID_TaskCount_Desc = {Text = "Contagem"},
  CommonID_TaskInProgress_Desc = {
    Text = "Em andamento"
  },
  CommonID_TaweiMonster_Desc = {
    Text = "Tawil obscura"
  },
  CommonID_Through1_Desc = {
    Text = "Habilidade passiva 1"
  },
  CommonID_Through2_Desc = {
    Text = "Habilidade passiva 2"
  },
  CommonID_Tips_Desc = {Text = "Dica"},
  CommonID_TranslationLabel_Desc = {
    Text = "Marcador de Progresso de Tradução"
  },
  CommonID_Ulti_Skill_Desc = {
    Text = "Fúria Explosiva"
  },
  CommonID_UtlSkill_Promote_Desc = {
    Text = "Explosão de loucura do limite"
  },
  CommonID_VN_Desc = {
    Text = "Vietnamita (GPT beta)"
  },
  CommonID_VeryHigh_Desc = {Text = "Muito alto"},
  CommonID_VeryLow_Desc = {
    Text = "Muito baixo"
  },
  CommonID_View_Desc = {
    Text = "Ir para Verificar"
  },
  CommonID_Voice_Desc = {Text = "Voz"},
  CommonID_Web_Desc = {
    Text = "Redirecionamento de Página"
  },
  CommonID_White_Desc = {Text = "Prata"},
  CommonID_WindowNotFocusVoice_Desc = {
    Text = "Efeitos sonoros da janela não focada"
  },
  CommonID_Window_Desc = {Text = "Janela"},
  CommonID_YellowGlow_Desc = {
    Text = "Efeito de Luz Amarela"
  }
})
return Text_CommonID
