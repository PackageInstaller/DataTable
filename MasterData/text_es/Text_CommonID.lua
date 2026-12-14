__reload_all = true
local System = require("System.System")
local readonly = System.readonly
local Text_CommonID = readonly({
  CommonID_Account_Desc = {Text = "Cuenta"},
  CommonID_AchieveCommemorativeData_Dmg_Desc = {
    Text = "Máximo daño"
  },
  CommonID_AchieveCommemorativeData_Poison_Desc = {
    Text = "Máximo nivel"
  },
  CommonID_AchieveCommemorativeData_Time_Desc = {
    Text = "Tiempo de finalización"
  },
  CommonID_AchieveType0_Desc = {
    Text = "Todos los logros"
  },
  CommonID_AchieveType1_Desc = {
    Text = "Historia de crecimiento"
  },
  CommonID_AchieveType2_Desc = {
    Text = "Marca de investigación"
  },
  CommonID_AchieveType3_Desc = {
    Text = "Registro de combate"
  },
  CommonID_AchieveType4_Desc = {
    Text = "Vida de guardián del secreto"
  },
  CommonID_Add_State_Desc = {
    Text = "Añadir estado"
  },
  CommonID_All_Desc = {Text = "Todos"},
  CommonID_AnyAvgFirstTrigger_Desc = {
    Text = "Condición de misión: haber activado cualquier nodo de historia"
  },
  CommonID_AnyEntryInGroupUnlock_Desc = {
    Text = "Condición de misión: desbloquear cualquier entrada del bestiario en el grupo"
  },
  CommonID_AnyEventFirstTrigger_Desc = {
    Text = "Condición de misión: haber activado cualquier evento"
  },
  CommonID_AnyItemFirstGet_Desc = {
    Text = "Condición de misión: haber obtenido cualquier objeto"
  },
  CommonID_AnyNodeTypeFirstTrigger_Desc = {
    Text = "Condición de misión: haber activado cualquier tipo de nodo"
  },
  CommonID_AnyRelicFirstGet_Desc = {
    Text = "Condición de misión: haber obtenido cualquier creación"
  },
  CommonID_AnyStageFirstClear_Desc = {
    Text = "Condición de misión: completar cualquier nivel de la lista por primera vez"
  },
  CommonID_AppointTaskRewardAdd_Desc = {
    Text = "Recompensa aumentada por delegación"
  },
  CommonID_Attr_Promote_Desc = {
    Text = "Mejora de atributos"
  },
  CommonID_AwakerDied_Desc = {
    Text = "Despertado fallecido"
  },
  CommonID_AwakerMonster_Desc = {
    Text = "Líder del Despertar"
  },
  CommonID_BN_Desc = {
    Text = "Bengalí (alpha)"
  },
  CommonID_BanBattlePos_Desc = {
    Text = "No puede entrar en batalla"
  },
  CommonID_Battle_Desc = {Text = "Batalla"},
  CommonID_Blue_Desc = {Text = "Azul"},
  CommonID_Boss_Desc = {Text = "Líder"},
  CommonID_BundleShortcutKey_Desc = {
    Text = "Asignación de teclas"
  },
  CommonID_CN_Desc = {
    Text = "Chino simplificado"
  },
  CommonID_CardBorder_Desc = {
    Text = "Cosmético de carta"
  },
  CommonID_CardSlots_LevelUp_Desc = {
    Text = "Ranura de mejora"
  },
  CommonID_Card_AdvancedImagery_Desc = {
    Text = "Imágenes avanzadas"
  },
  CommonID_Card_AttachPost_Desc = {Text = "Perseguir"},
  CommonID_Card_Awake_Desc = {Text = "Activar"},
  CommonID_Card_Curse_Desc = {
    Text = "Carta de síntoma"
  },
  CommonID_Card_Defend_Desc = {
    Text = "Carta de defensa"
  },
  CommonID_Card_Developing_Desc = {
    Text = "En desarrollo"
  },
  CommonID_Card_Extend_Desc = {
    Text = "Carta derivada"
  },
  CommonID_Card_Fraud_Desc = {Text = "Fraude"},
  CommonID_Card_Imagery_Desc = {Text = "Imágenes"},
  CommonID_Card_Inscription_Desc = {
    Text = "Carta de glifo"
  },
  CommonID_Card_KeeperSkill_Desc = {
    Text = "Tarjeta de clave"
  },
  CommonID_Card_Potion_Desc = {
    Text = "Carta de poción"
  },
  CommonID_Card_Skill_Desc = {
    Text = "Carta de habilidad"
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
    Text = "Carta de la rueda del destino"
  },
  CommonID_CastSkillLevel_Desc = {
    Text = "Nivel de habilidad de hechizo"
  },
  CommonID_Challenge_Desc = {
    Text = "Investigación"
  },
  CommonID_Change_Skill_Desc = {
    Text = "Reemplazar habilidad"
  },
  CommonID_Chinese_Desc = {Text = "Chino"},
  CommonID_ChooseHandCard_Desc = {
    Text = "Elige carta en mano"
  },
  CommonID_ClickToQuit_Desc = {
    Text = "Haz clic para salir"
  },
  CommonID_ClickToView_Desc = {
    Text = "Haz clic para ver"
  },
  CommonID_Click_Desc = {
    Text = "Haz clic para saltar"
  },
  CommonID_Close_Desc = {Text = "Cerrar"},
  CommonID_ComingSoon_Desc = {
    Text = "Próximamente"
  },
  CommonID_CommonAttr_Desc = {
    Text = "Aumento de Atributos Generales"
  },
  CommonID_Common_Desc = {Text = "Normal"},
  CommonID_ContinuousSound_Desc = {
    Text = "Reproducir continuamente"
  },
  CommonID_CopperAchieve_Desc = {Text = "Cobre"},
  CommonID_CountingStart_Desc = {
    Text = "Inicio de la cuenta regresiva en mi turno"
  },
  CommonID_Custom_Desc = {
    Text = "Personalizar"
  },
  CommonID_DE_Desc = {
    Text = "Alemán (GPT beta)"
  },
  CommonID_DPS_Desc = {Text = "Ofensivo"},
  CommonID_DepressionHit_Desc = {
    Text = "Recibir golpe depresivo"
  },
  CommonID_DisableKeeperSkill_Desc = {
    Text = "Deshabilitar habilidades del protagonista"
  },
  CommonID_DisableTrinketSuitEffect_Desc = {
    Text = "Deshabilitar pacto"
  },
  CommonID_DisableWeapon_Desc = {
    Text = "Desactivar rueda del destino"
  },
  CommonID_Display_Desc = {Text = "Pantalla"},
  CommonID_DropdownList_Desc = {
    Text = "Lista desplegable"
  },
  CommonID_EN_Desc = {
    Text = "Inglés (GPT beta)"
  },
  CommonID_ES_Desc = {
    Text = "Español (GPT beta)"
  },
  CommonID_Elite_Desc = {Text = "Élite"},
  CommonID_EmojiType_10_Desc = {
    Text = "Pequeño Missaga"
  },
  CommonID_EmojiType_11_Desc = {Text = "Mi turno"},
  CommonID_EmojiType_12_Desc = {
    Text = "Rutina de Missaga"
  },
  CommonID_EmojiType_13_Desc = {
    Text = "Missaga Feliz"
  },
  CommonID_EmojiType_14_Desc = {
    Text = "Misaga Descontento"
  },
  CommonID_EmojiType_15_Desc = {
    Text = "Vida en el campus"
  },
  CommonID_EmojiType_16_Desc = {
    Text = "Un día de paz"
  },
  CommonID_EmojiType_17_Desc = {
    Text = "Tiempo libre"
  },
  CommonID_EmojiType_18_Desc = {Text = "Misaq"},
  CommonID_EmojiType_19_Desc = {
    Text = "Vacaciones de Misaq"
  },
  CommonID_EmojiType_1_Desc = {
    Text = "Missaga Suave"
  },
  CommonID_EmojiType_20_Desc = {
    Text = "Misaq del Festival de Invierno"
  },
  CommonID_EmojiType_21_Desc = {
    Text = "Fiesta de Jengibre"
  },
  CommonID_EmojiType_22_Desc = {
    Text = "Datos divertidos del campus"
  },
  CommonID_EmojiType_23_Desc = {
    Text = "Investigador de Misaq"
  },
  CommonID_EmojiType_24_Desc = {
    Text = "Interludio de Misaq"
  },
  CommonID_EmojiType_25_Desc = {
    Text = "Canción de Saya"
  },
  CommonID_EmojiType_2_Desc = {
    Text = "Noche previa de Tuan Tuan"
  },
  CommonID_EmojiType_3_Desc = {
    Text = "Las mil caras del mundo"
  },
  CommonID_EmojiType_4_Desc = {
    Text = "Noche antes de Q"
  },
  CommonID_EmojiType_5_Desc = {
    Text = "Comunicación de fase"
  },
  CommonID_EmojiType_6_Desc = {
    Text = "Brilla Missaga"
  },
  CommonID_EmojiType_7_Desc = {
    Text = "Loco Missaga"
  },
  CommonID_EmojiType_8_Desc = {
    Text = "Missaga Fácil"
  },
  CommonID_EmojiType_9_Desc = {
    Text = "Sabio Missaga"
  },
  CommonID_Enchant_Desc = {
    Text = "Inscripción"
  },
  CommonID_Entrance_Desc = {
    Text = "Entrada emergente"
  },
  CommonID_FALSE_Desc = {Text = "No"},
  CommonID_FR_Desc = {
    Text = "Francés (GPT beta)"
  },
  CommonID_Forged_Desc = {Text = "Refuerzo"},
  CommonID_FreeBattlePos_Desc = {
    Text = "Despliegue libre"
  },
  CommonID_FullScreen_Desc = {
    Text = "Pantalla completa"
  },
  CommonID_Gender_Boy_Desc = {Text = "Hombre"},
  CommonID_Gender_Girl_Desc = {Text = "Mujer"},
  CommonID_GetLikeLevel_Desc = {Text = "Función"},
  CommonID_GmaeVoice_Desc = {
    Text = "Voz del juego"
  },
  CommonID_GoldAchieve_Desc = {Text = "Oro"},
  CommonID_Hall_Desc = {Text = "Salón"},
  CommonID_HarvestAdd_Desc = {
    Text = "Recompensa aumentada en el hogar"
  },
  CommonID_HaveAwaker_Desc = {
    Text = "Condición de misión: poseer cualquier Despertado de la lista"
  },
  CommonID_HeadType_1_Desc = {
    Text = "Por la Llave de Plata"
  },
  CommonID_HeadType_2_Desc = {
    Text = "Archivo de Dandelion"
  },
  CommonID_HeadType_3_Desc = {
    Text = "Ayer que no desvanece"
  },
  CommonID_HeadType_4_Desc = {
    Text = "Colección de sellos"
  },
  CommonID_High_Desc = {Text = "Alta"},
  CommonID_Holy_Desc = {
    Text = "Sanctificación"
  },
  CommonID_ID_Desc = {
    Text = "Indonesio (GPT beta)"
  },
  CommonID_IT_Desc = {
    Text = "Italiano (alpha)"
  },
  CommonID_Image_Desc = {Text = "Imagen"},
  CommonID_Intent_AttackBuff_Desc = {
    Text = "Intención del monstruo atacar y fortalecer"
  },
  CommonID_Intent_AttackDebuffD09Skill2_Desc = {
    Text = "Intención del monstruo atacar y debilitar"
  },
  CommonID_Intent_AttackDebuff_Desc = {
    Text = "Intención del monstruo atacar y debilitar"
  },
  CommonID_Intent_AttackDefence_Desc = {
    Text = "El monstruo tiene la intención de atacar y defender"
  },
  CommonID_Intent_Attack_Desc = {
    Text = "Intención del monstruo atacar"
  },
  CommonID_Intent_Buff_Desc = {
    Text = "Intención del monstruo fortalecer"
  },
  CommonID_Intent_Burst2_Desc = {
    Text = "Intención del monstruo locura no atacar"
  },
  CommonID_Intent_Burst3_Desc = {
    Text = "El monstruo tiene la intención de una super locura"
  },
  CommonID_Intent_Burst4_Desc = {
    Text = "Intención del monstruo: liberar el desenlace"
  },
  CommonID_Intent_Burst_Desc = {
    Text = "Intención del monstruo locura"
  },
  CommonID_Intent_DCB022Buff_Desc = {
    Text = "Intención del monstruo fortalecer"
  },
  CommonID_Intent_DCB024Buff_Desc = {
    Text = "Intención del monstruo fortalecer"
  },
  CommonID_Intent_Debuff_Desc = {
    Text = "Intención del monstruo debilitar"
  },
  CommonID_Intent_DefenceBuff_Desc = {
    Text = "El monstruo tiene la intención de defenderse y fortalecer"
  },
  CommonID_Intent_DefenceDebuff_Desc = {
    Text = "El monstruo tiene la intención de defenderse y debilitar"
  },
  CommonID_Intent_Defence_Desc = {
    Text = "El monstruo tiene la intención de defenderse"
  },
  CommonID_Intent_Dizzy_Desc = {
    Text = "Intención del monstruo aturdir"
  },
  CommonID_Intent_HeavyAttackDCB02_Desc = {
    Text = "Intención del monstruo ataque fuerte"
  },
  CommonID_Intent_HeavyAttack_Desc = {
    Text = "Intención del monstruo ataque fuerte"
  },
  CommonID_Intent_StrongBuff_Desc = {
    Text = "Intención del monstruo fortalecer fuertemente"
  },
  CommonID_Intent_StrongDebuff_Desc = {
    Text = "Intención del monstruo debilitar fuertemente"
  },
  CommonID_Intent_Unknown1_Desc = {
    Text = "Intención del monstruo desconocida"
  },
  CommonID_Intent_Unknown2_Desc = {
    Text = "Intención del monstruo desconocida"
  },
  CommonID_Intent_Unknown3_Desc = {
    Text = "Intención del monstruo desconocida"
  },
  CommonID_Intent_Unknown4_Desc = {
    Text = "Intención del monstruo desconocida"
  },
  CommonID_Intent_Unknown5_Desc = {
    Text = "Intención del monstruo desconocida"
  },
  CommonID_Intent_Unknown6_Desc = {
    Text = "Intención del monstruo desconocida"
  },
  CommonID_Intent_Unknown_Desc = {
    Text = "Intención del monstruo desconocida"
  },
  CommonID_ItemManagement_Desc = {Text = "Objeto"},
  CommonID_JP_Desc = {
    Text = "Japonés (GPT beta)"
  },
  CommonID_KR_Desc = {
    Text = "Coreano (GPT beta)"
  },
  CommonID_Keeper_Skill_Desc = {
    Text = "Habilidades del protagonista"
  },
  CommonID_KeyType_1_Desc = {
    Text = "Capítulo Olvidado"
  },
  CommonID_KeyType_2_Desc = {
    Text = "Reino del Caos"
  },
  CommonID_KeyType_3_Desc = {
    Text = "Reino del mar profundo"
  },
  CommonID_KeyType_4_Desc = {
    Text = "Reino de carne y sangre"
  },
  CommonID_KeyType_5_Desc = {
    Text = "Reino ultra"
  },
  CommonID_Key_Desc = {Text = "Tecla"},
  CommonID_Language_Desc = {Text = "Idioma"},
  CommonID_LevelLimit_Promote_Desc = {
    Text = "Aumento del límite de nivel"
  },
  CommonID_Low_Desc = {Text = "Bajo"},
  CommonID_Management_Desc = {
    Text = "Ir a gestionar"
  },
  CommonID_ManiaHit_Desc = {
    Text = "Recibir golpe maníaco"
  },
  CommonID_MasterVolume_Desc = {
    Text = "Control total"
  },
  CommonID_MaterialsReturn_Desc = {
    Text = "Devolver recursos consumidos"
  },
  CommonID_MessagePush_Desc = {
    Text = "Notificación"
  },
  CommonID_Message_Desc = {Text = "Mensaje"},
  CommonID_Middle_Desc = {Text = "Medio"},
  CommonID_Modify_Desc = {
    Text = "Pulsa para modificar"
  },
  CommonID_MonsterGrade1_Desc = {
    Text = "Un grupo de monstruos menores"
  },
  CommonID_MonsterGrade2_Desc = {
    Text = "Monstruo de nivel 2"
  },
  CommonID_MotherTreeMonster_Desc = {
    Text = "El árbol madre"
  },
  CommonID_MultiplierXP_Desc = {
    Text = "Mejora de experiencia multiplicada"
  },
  CommonID_Mute_Desc = {Text = "Silencio"},
  CommonID_NotAwakerMonster_Desc = {
    Text = "Líder de los No Despertados"
  },
  CommonID_Open_Desc = {Text = "Abrir"},
  CommonID_OperationImpossible_Desc = {
    Text = "El jugador no puede realizar con éxito la operación (jugar una carta, estallido de locura) por varias razones (falta de aritmética, no ser su turno, estar sellado o petrificado, etc.)"
  },
  CommonID_OperationStop_Desc = {
    Text = "Se ha alcanzado el valor máximo acumulado para el tiempo de pensamiento durante el turno del jugador (configurado en la tabla de constantes)"
  },
  CommonID_Orange_Desc = {Text = "Oro"},
  CommonID_PT_Desc = {
    Text = "Portugués (GPT beta)"
  },
  CommonID_PVP_Desc = {
    Text = "Fase de Duelo"
  },
  CommonID_PassiveSkill_Desc = {
    Text = "Habilidad pasiva"
  },
  CommonID_PersonalProfile_Desc = {
    Text = "Archivo personal"
  },
  CommonID_PlayerEnter_Desc = {
    Text = "Al comenzar el juego, después de que los jugadores seleccionan sus cartas"
  },
  CommonID_PlayerFiles_Desc = {
    Text = "Archivo del Guardián"
  },
  CommonID_Potency_Desc = {
    Text = "Despertar Espiritual"
  },
  CommonID_Privacy_Desc = {Text = "Privacidad"},
  CommonID_Purple_Desc = {
    Text = "Péndulo crono"
  },
  CommonID_RU_Desc = {
    Text = "Ruso (GPT beta)"
  },
  CommonID_RedGlow_Desc = {
    Text = "Efecto de luz roja"
  },
  CommonID_Red_Desc = {Text = "Maldición"},
  CommonID_Redeem_Desc = {
    Text = "Ir a canjear"
  },
  CommonID_ReletedAwakerInEnemies_Desc = {
    Text = "Diálogo entre Despertados de mi facción y Despertados de la facción enemiga"
  },
  CommonID_Relic_Desc = {Text = "Reliquia"},
  CommonID_Repair_Desc = {
    Text = "Ir a reparar"
  },
  CommonID_ResNeedReduce_Desc = {
    Text = "Reducción de recursos necesarios"
  },
  CommonID_SUP_Desc = {Text = "Apoyo"},
  CommonID_SellCard_Desc = {
    Text = "Vender cartas"
  },
  CommonID_ShortcutKey_Desc = {
    Text = "Tecla rápida"
  },
  CommonID_SilverAchieve_Desc = {Text = "Plata"},
  CommonID_Sin_Desc = {
    Text = "Pecado original"
  },
  CommonID_SkillReady_Desc = {
    Text = "El momento en que la barra de locura se llena y se puede hacer clic para exaltar"
  },
  CommonID_Skill_LevelUp_Desc = {
    Text = "Subir habilidad"
  },
  CommonID_Slider_Desc = {
    Text = "Deslizador de valores"
  },
  CommonID_SlotCardLevel_Desc = {
    Text = "Nivel de Ranura Primordial"
  },
  CommonID_SoundBalance_Desc = {
    Text = "Equilibrio de voz"
  },
  CommonID_SpecificCommunicateTrig_Desc = {
    Text = "Condición de misión completada: Diálogo del comunicador activado"
  },
  CommonID_StageDropAdd_Desc = {
    Text = "Aumento de producción de mazmorra"
  },
  CommonID_StageGroupAllClear_Desc = {
    Text = "Condición de misión completada: Pasar los niveles dentro del intervalo especificado de un capítulo; si no se especifica ningún nivel, se debe superar el grupo de niveles completo\nParámetro 1: ID del grupo de niveles\nParámetro 2: Nivel.Secuencia"
  },
  CommonID_Switch_Desc = {
    Text = "Interruptor"
  },
  CommonID_System_Desc = {Text = "Sistema"},
  CommonID_TH_Desc = {
    Text = "Tailandés (GPT beta)"
  },
  CommonID_TRUE_Desc = {Text = "Sí"},
  CommonID_TR_Desc = {
    Text = "Turco (alpha)"
  },
  CommonID_TW_Desc = {
    Text = "Chino tradicional"
  },
  CommonID_T_Desc = {Text = "Defensivo"},
  CommonID_TaskCount_Desc = {Text = "Contar"},
  CommonID_TaskInProgress_Desc = {
    Text = "En progreso"
  },
  CommonID_TaweiMonster_Desc = {
    Text = "Oscura Tawil"
  },
  CommonID_Through1_Desc = {
    Text = "Habilidad pasiva 1"
  },
  CommonID_Through2_Desc = {
    Text = "Habilidad pasiva 2"
  },
  CommonID_Tips_Desc = {Text = "Sugerencia"},
  CommonID_TranslationLabel_Desc = {
    Text = "Marcador de progreso de traducción"
  },
  CommonID_Ulti_Skill_Desc = {Text = "Exaltar"},
  CommonID_UtlSkill_Promote_Desc = {
    Text = "Exaltación de locura extrema"
  },
  CommonID_VN_Desc = {
    Text = "Vietnamita (GPT beta)"
  },
  CommonID_VeryHigh_Desc = {Text = "Muy alto"},
  CommonID_VeryLow_Desc = {Text = "Muy bajo"},
  CommonID_View_Desc = {
    Text = "Ir a revisar"
  },
  CommonID_Voice_Desc = {Text = "Voz"},
  CommonID_Web_Desc = {
    Text = "Redirigir página web"
  },
  CommonID_White_Desc = {Text = "Plata"},
  CommonID_WindowNotFocusVoice_Desc = {
    Text = "Efecto de sonido cuando la ventana no está enfocada"
  },
  CommonID_Window_Desc = {Text = "Ventana"},
  CommonID_YellowGlow_Desc = {
    Text = "Efecto Luminoso Amarillo"
  }
})
return Text_CommonID
