__reload_all = true
local System = require("System.System")
local readonly = System.readonly
local Text_ErrCode = readonly({
  ErrCode_CMD_UNDEFINED_Desc = {
    Text = "Orden no existe"
  },
  ErrCode_ERR_ACTIVITY_FINISH_Desc = {
    Text = "Evento finalizado"
  },
  ErrCode_ERR_ACTIVITY_LOGINDAILY_Desc = {
    Text = "Días de inicio insuficientes, no se puede reclamar la recompensa"
  },
  ErrCode_ERR_ACTIVITY_NOT_CONDITION_Desc = {
    Text = "No cumples con los requisitos para participar en el evento"
  },
  ErrCode_ERR_ACTIVITY_NOT_FIND_Desc = {
    Text = "Evento no disponible"
  },
  ErrCode_ERR_ACTIVITY_NOT_HANDLE_CLASS_Desc = {
    Text = "Evento no desarrollado"
  },
  ErrCode_ERR_ACTIVITY_NOT_OPEN_Desc = {
    Text = "Evento no iniciado"
  },
  ErrCode_ERR_ACTIVITY_TASK_NOT_FINISH_Desc = {
    Text = "Tarea del evento no completada"
  },
  ErrCode_ERR_ACTIVITY_TRIALSTAGE_FAIL_Desc = {
    Text = "Evento de Prueba, no se pueden reclamar recompensas sin completar el nivel"
  },
  ErrCode_ERR_ACTIVITY_TRIAL_NOT_STAGE_Desc = {
    Text = "En el evento de prueba, no se encontró este nivel"
  },
  ErrCode_ERR_ASSISTED_ONCE_Desc = {
    Text = "Este Guardián del Secreto ya te ha brindado una vez su ayuda en esta actividad"
  },
  ErrCode_ERR_ASSIST_NEED_FOLLOW_EACHOTHER_Desc = {
    Text = "Esta actividad requiere que los Guardianes del Secreto se sigan mutuamente para poder brindar ayuda en la batalla"
  },
  ErrCode_ERR_ASSIST_STAR_LIMIT_Desc = {
    Text = "Se ha alcanzado el límite de los asistentes comunes del Guardián del Secreto, por favor ajusta la lista de asistentes comunes"
  },
  ErrCode_ERR_AWAKER_NOT_ARRIVED_LEVEL_Desc = {
    Text = "No se cumplen las condiciones para la mejora de habilidad"
  },
  ErrCode_ERR_AWAKER_NOT_BREAKLEVEL_Desc = {
    Text = "Nivel de elevación del despertador insuficiente"
  },
  ErrCode_ERR_AWAKER_START_DROP_DATE_Desc = {
    Text = "El Despertado aún no está disponible"
  },
  ErrCode_ERR_AWAKER_USED_Desc = {
    Text = "El Despertado ya ha sido usado"
  },
  ErrCode_ERR_AlREADY_BAN_Desc = {
    Text = "No se puede bloquear repetidamente"
  },
  ErrCode_ERR_BANNED_Desc = {
    Text = "Has sido bloqueado por el usuario, no puedes realizar ninguna acción"
  },
  ErrCode_ERR_BANNED_FOLLOW_LIKE_Desc = {
    Text = "Has sido bloqueado por el usuario, no puedes seguirlo ni darle me gusta"
  },
  ErrCode_ERR_BAN_FOLLOW_LIKE_Desc = {
    Text = "Has bloqueado al usuario, no puedes darle me gusta ni seguirlo"
  },
  ErrCode_ERR_BAN_NUM_LIMIT_Desc = {
    Text = "Límite de bloqueos alcanzado"
  },
  ErrCode_ERR_BATTLE_CREATE_FAILED_Desc = {
    Text = "Error al crear la batalla"
  },
  ErrCode_ERR_BATTLE_FINISH_Desc = {
    Text = "La batalla ha terminado"
  },
  ErrCode_ERR_BP_BUYLEVEL_NOT_ENOUGH_Desc = {
    Text = "No tienes suficiente moneda para comprar el nivel del pase"
  },
  ErrCode_ERR_BP_FAIL_Desc = {
    Text = "Operación fallida"
  },
  ErrCode_ERR_BP_NOT_CONFIG_PRIZE_Desc = {
    Text = "El pase no tiene privilegios de compra configurados"
  },
  ErrCode_ERR_BP_PRIVILEGELEVEL_MAX_Desc = {
    Text = "El nivel de privilegio del pase está completo, no se puede comprar nuevamente"
  },
  ErrCode_ERR_BP_PRIVILEGE_LEVEL_NOT_ENOUGH_Desc = {
    Text = "Nivel de privilegio insuficiente, no se puede reclamar"
  },
  ErrCode_ERR_BP_REWARD_NOT_EXISTS_Desc = {
    Text = "Recompensa no existe"
  },
  ErrCode_ERR_BP_REWARD_RECEIVED_Desc = {
    Text = "Recompensa recibida"
  },
  ErrCode_ERR_BUY_TICKET_NO_MONEY_Desc = {
    Text = "Líquido de núcleo de plata insuficiente"
  },
  ErrCode_ERR_BUY_TICKET_NO_TIMES_Desc = {
    Text = "Número de compras con comprobante insuficiente"
  },
  ErrCode_ERR_CANT_ENCHANCE_RELIC_Desc = {
    Text = "Creación no puede ser mejorada"
  },
  ErrCode_ERR_CARD_MAX_LEVEL_Desc = {
    Text = "Esta carta ha alcanzado el nivel máximo y no puede ser fortalecida"
  },
  ErrCode_ERR_CARD_NOT_UPDRADE_Desc = {
    Text = "Esta carta no puede ser fortalecida"
  },
  ErrCode_ERR_CARD_REVIEW_CONTAINS_BLOCKED_WORD_Desc = {
    Text = "Contiene palabras bloqueadas"
  },
  ErrCode_ERR_CARD_REVIEW_DUPLICATE_COMMENT_Desc = {
    Text = "Repetir comentario"
  },
  ErrCode_ERR_CARD_REVIEW_DUPLICATE_DELETE_Desc = {
    Text = "Repetir eliminación"
  },
  ErrCode_ERR_CARD_REVIEW_DUPLICATE_LIKE_Desc = {
    Text = "Repetir me gusta"
  },
  ErrCode_ERR_CARD_REVIEW_DUPLICATE_UNLIKE_Desc = {
    Text = "Repetir cancelar me gusta"
  },
  ErrCode_ERR_CARD_REVIEW_LENGTH_EXCEEDED_Desc = {
    Text = "Longitud excede el límite"
  },
  ErrCode_ERR_CARD_REVIEW_LIKE_ALREADY_DELETED_Desc = {
    Text = "Comentarios de me gusta eliminados"
  },
  ErrCode_ERR_CARD_REVIEW_TIMEOUT_Desc = {
    Text = "Tiempo agotado para comentarios"
  },
  ErrCode_ERR_CARD_UPGRADE_NOT_NUMBER_Desc = {
    Text = "Actualización de carta exclusiva, sin intentos"
  },
  ErrCode_ERR_CHALLENGE_NOT_FIND_PLOT_Desc = {
    Text = "Línea de trama del desafío de mazmorra no encontrada"
  },
  ErrCode_ERR_CHALLENGE_NOT_FIND_TASK_Desc = {
    Text = "Línea de trama del desafío de mazmorra no encontrada"
  },
  ErrCode_ERR_CHALLENGE_NOT_IN_STAGEGROUP_Desc = {
    Text = "Actualizando los datos de Inmersión fantasmal. Por favor, inténtalo de nuevo más tarde."
  },
  ErrCode_ERR_CHALLENGE_TASK_FINISH_Desc = {
    Text = "Desafío completado, no se puede reclamar la recompensa de nuevo"
  },
  ErrCode_ERR_CHALLENGE_TASK_RUNING_Desc = {
    Text = "Desafío no completado, no se puede reclamar la recompensa"
  },
  ErrCode_ERR_CHAPTER_PRIZE_CONDITION_Desc = {
    Text = "Recompensa de capítulo no alcanzó la puntuación"
  },
  ErrCode_ERR_CHAPTER_PRIZE_FINISH_Desc = {
    Text = "Recompensa de capítulo recibida"
  },
  ErrCode_ERR_CHOOSE_GEAR_NOT_FIND_Desc = {
    Text = "Seleccionar nodo actual no encontrado"
  },
  ErrCode_ERR_CHREATE_ROLE_Desc = {
    Text = "Nombre de personaje repetido"
  },
  ErrCode_ERR_CLIENT_DATA_Desc = {
    Text = "Error en los datos recibidos del cliente"
  },
  ErrCode_ERR_CLOSE_GEAR_NOT_FIND_Desc = {
    Text = "Cerrar nodo no encontrado"
  },
  ErrCode_ERR_CONFIG_Desc = {
    Text = "Error en la tabla de configuración"
  },
  ErrCode_ERR_COURSE_CREDIT_NOT_ENOUGH_Desc = {
    Text = "No se puede reclamar la recompensa"
  },
  ErrCode_ERR_COURSE_MODULE_NOT_FINISH_Desc = {
    Text = "Condiciones para recibir la recompensa no cumplidas"
  },
  ErrCode_ERR_COURSE_NOT_BARRIES_DATA_Desc = {
    Text = "Sin datos de puntuación de misión del nivel"
  },
  ErrCode_ERR_COURSE_NOT_FIND_COPIES_Desc = {
    Text = "No hay puntos de tema para esta mazmorra"
  },
  ErrCode_ERR_COURSE_NOT_FIND_MODULE_Desc = {
    Text = "Módulo de tarea no encontrado"
  },
  ErrCode_ERR_COURSE_NOT_FIND_TASK_Desc = {
    Text = "Misión no encontrada"
  },
  ErrCode_ERR_COURSE_NOT_FIND_UNIT_Desc = {
    Text = "No se encontraron datos de la unidad del tema"
  },
  ErrCode_ERR_COURSE_PRIZE_Desc = {
    Text = "Módulo enviado, no es necesario reenviar"
  },
  ErrCode_ERR_COURSE_TASK_CONDITION_NOT_FINISH_Desc = {
    Text = "Submisión no completada"
  },
  ErrCode_ERR_COURSE_TASK_FINISH_Desc = {
    Text = "Misión completada"
  },
  ErrCode_ERR_COURSE_UNIT_NOT_FINISH_Desc = {
    Text = "Las tareas del módulo no están completas, no se puede enviar"
  },
  ErrCode_ERR_CREATE_ROLE_CLOSE_Desc = {
    Text = "Registro de nuevos guardianes pausado"
  },
  ErrCode_ERR_CREATE_ROLE_Desc = {
    Text = "No hay personaje, se necesita crear uno"
  },
  ErrCode_ERR_CUSTOM_CMD_USE_LIMIT_Desc = {
    Text = "Se ha alcanzado el límite de uso de la instrucción personalizada"
  },
  ErrCode_ERR_ENCHANCE_RELIC_EXIST_Desc = {
    Text = "Creación fortalecida"
  },
  ErrCode_ERR_ENERGY_STORE_MAX_Desc = {
    Text = "Menofín suficiente, no necesita ser complementado"
  },
  ErrCode_ERR_ENHANCE_RELIC_Desc = {
    Text = "Actualmente no se puede realizar el ritual"
  },
  ErrCode_ERR_EQUIP_NOT_FIND_Desc = {
    Text = "Accesorio no existe"
  },
  ErrCode_ERR_EVENT_AREA_NOT_MATCH_Desc = {
    Text = "Error en el área del evento"
  },
  ErrCode_ERR_EVENT_CHOOSE_CARD_DATA_Desc = {
    Text = "La carta seleccionada del evento no existe"
  },
  ErrCode_ERR_EVENT_CHOOSE_CARD_NUM_MAX_Desc = {
    Text = "Demasiadas cartas seleccionadas del evento"
  },
  ErrCode_ERR_EVENT_CHOOSE_RELIC_DATA_Desc = {
    Text = "El objeto seleccionado del evento no existe"
  },
  ErrCode_ERR_EVENT_CHOOSE_RELIC_NUM_MAX_Desc = {
    Text = "Demasiados objetos seleccionados del evento"
  },
  ErrCode_ERR_EVENT_CONFIG_NOTYPE_Desc = {
    Text = "Error en el tipo de configuración del evento de mazmorra"
  },
  ErrCode_ERR_EVENT_DATA_Desc = {
    Text = "Error en los datos del evento"
  },
  ErrCode_ERR_EVENT_DROP_CARD_NO_REFRESH_NUM_Desc = {
    Text = "No hay límite de veces para refrescar cartas de caída en la batalla"
  },
  ErrCode_ERR_EVENT_DROP_RELIC_NO_REFRESH_NUM_Desc = {
    Text = "No hay límite de veces para refrescar reliquias de caída en la batalla"
  },
  ErrCode_ERR_EVENT_FINISH_Desc = {
    Text = "Evento de mazmorra completado"
  },
  ErrCode_ERR_EVENT_NOT_FIND_Desc = {
    Text = "Evento de mazmorra no existe"
  },
  ErrCode_ERR_EVENT_NOT_MONEY_ENOUGT_Desc = {
    Text = "No hay suficiente plata para comprar"
  },
  ErrCode_ERR_EVENT_NOT_NODE_Desc = {
    Text = "No se encontró este nodo del evento"
  },
  ErrCode_ERR_EVENT_RANDOM_POND_Desc = {
    Text = "No hay datos en la piscina aleatoria del evento"
  },
  ErrCode_ERR_EVENT_REST_FUNCLOCK_Desc = {
    Text = "La función de la intersección está bloqueada"
  },
  ErrCode_ERR_EVENT_REST_FUNC_SELECT_Desc = {
    Text = "La función del campamento ya ha sido seleccionada y no se puede volver a elegir"
  },
  ErrCode_ERR_EVENT_REST_NOT_USENUM_Desc = {
    Text = "No hay más usos disponibles para la función del campamento"
  },
  ErrCode_ERR_EVENT_SHOP_NOT_REFRESH_NUM_Desc = {
    Text = "No hay más refrescos en la tienda de eventos"
  },
  ErrCode_ERR_EVENT_SHOP_NOT_REMOVECARD_Desc = {
    Text = "No hay más eliminaciones de cartas en la tienda de eventos"
  },
  ErrCode_ERR_EVENT__CHOOSE_CARD_NUM_Desc = {
    Text = "Cantidad insuficiente de cartas seleccionadas del evento"
  },
  ErrCode_ERR_EVENT__CHOOSE_RELIC_NUM_Desc = {
    Text = "Cantidad insuficiente de objetos seleccionados del evento"
  },
  ErrCode_ERR_EXCLUSIVECARD_CARD_CONFIG_NOT_FOUND_Desc = {
    Text = "No se encuentra la información de la carta exclusiva"
  },
  ErrCode_ERR_EXCLUSIVECARD_ROLE_NOT_FOUND_Desc = {
    Text = "Ruta de mejora sin ID de personaje"
  },
  ErrCode_ERR_EXCLUSIVE_CARD_INVALID_Desc = {
    Text = "Carta exclusiva no desbloqueada"
  },
  ErrCode_ERR_EXCLUSIVE_CARD_NOT_CHANGE_Desc = {
    Text = "No se puede cambiar sin cambios en la carta exclusiva"
  },
  ErrCode_ERR_EXCLUSIVE_CARD_NOT_SWITCH_Desc = {
    Text = "Cambio de carta exclusiva fallido"
  },
  ErrCode_ERR_EXCLUSIVE_CARD_NOT_UPGRADE_SWITCH_Desc = {
    Text = "No se puede cambiar sin actualizar la carta exclusiva"
  },
  ErrCode_ERR_EXCLUSIVE_CARD_UUID_NOT_FOUND_Desc = {
    Text = "No se encuentra el uuid de la carta exclusiva"
  },
  ErrCode_ERR_EXPIRED_SUPPORTLIST_Desc = {
    Text = "El Despertado de asistencia en batalla ha dejado de ser válido. Por favor, actualiza la lista de asistencia y selecciona nuevamente un Despertado de asistencia en batalla."
  },
  ErrCode_ERR_FACTORY_COMPOSE_ITEM_LOCK_Desc = {
    Text = "Objeto de síntesis no desbloqueado"
  },
  ErrCode_ERR_FACTORY_COMPOSE_NOT_CURRENCY_Desc = {
    Text = "No hay suficiente moneda para sintetizar el objeto"
  },
  ErrCode_ERR_FACTORY_COMPOSE_NOT_ITEMS_Desc = {
    Text = "Faltan otros objetos necesarios para la síntesis"
  },
  ErrCode_ERR_FACTORY_EXIST_Desc = {
    Text = "Construcción ya existe, no se puede construir de nuevo"
  },
  ErrCode_ERR_FACTORY_HAVE_ACTOR_Desc = {
    Text = "Ubicación ocupada por un ser despierto, no se puede instalar"
  },
  ErrCode_ERR_FACTORY_MAX_LEVEL_Desc = {
    Text = "Construcción al nivel máximo"
  },
  ErrCode_ERR_FACTORY_NOT_EXIST_Desc = {
    Text = "Construcción no existe"
  },
  ErrCode_ERR_FACTORY_UPGRADE_CONDITION_Desc = {
    Text = "Condiciones insuficientes para subir de nivel/construir edificio"
  },
  ErrCode_ERR_FACTORY_UPGRADE_ITEMS_Desc = {
    Text = "Faltan objetos necesarios para subir de nivel/construir"
  },
  ErrCode_ERR_GAIN_BATTLE_PRIZE_Desc = {
    Text = "No hay recompensas disponibles en este nodo"
  },
  ErrCode_ERR_GAMECOPY_CHALLENGETIMES_NOT_ENOUGH_Desc = {
    Text = "No hay intentos de desafío"
  },
  ErrCode_ERR_GAMECOPY_ENERGY_NOT_ENOUGH_Desc = {
    Text = "Energía baja, estás en estado de debilidad"
  },
  ErrCode_ERR_GAMECOPY_MOPPING_LOCK_Desc = {
    Text = "Mazmorra desbloqueada al alcanzar nivel 2 de exploración"
  },
  ErrCode_ERR_GAMECOPY_NOF_FINISH_Desc = {
    Text = "Después de completar una exploración, puedes explorar instantáneamente"
  },
  ErrCode_ERR_GAMECOPY_NOT_Desc = {
    Text = "Error de mazmorra"
  },
  ErrCode_ERR_GAMECOPY_NOT_FIND_Desc = {
    Text = "No se encontró la mazmorra"
  },
  ErrCode_ERR_GEAR_BLOCK_Desc = {
    Text = "Nodo no desbloqueado"
  },
  ErrCode_ERR_GEAR_FINISH_Desc = {
    Text = "Nodo completado"
  },
  ErrCode_ERR_GEAR_NOT_FINISH_Desc = {
    Text = "Nodo incompleto"
  },
  ErrCode_ERR_GEAR_NOT_NEIGHBORING_Desc = {
    Text = "Nodo no adyacente"
  },
  ErrCode_ERR_GEAR_SHOP_NOT_NUM_Desc = {
    Text = "Recargas de tienda insuficientes"
  },
  ErrCode_ERR_HOME_PLAYERLEVEL_LOCK_Desc = {
    Text = "Nivel del jugador insuficiente"
  },
  ErrCode_ERR_ILLEGAL_CHARACTER_Desc = {
    Text = "La descripción contiene caracteres ilegales, por favor ingrese nuevamente"
  },
  ErrCode_ERR_INOTHERBATTLE_Desc = {
    Text = "El oponente está investigando u en otro modo de juego"
  },
  ErrCode_ERR_INVALID_INDEX_Desc = {
    Text = "Índice incorrecto"
  },
  ErrCode_ERR_INVITE_EACH_Desc = {
    Text = "Ya eres el invitador de la otra parte"
  },
  ErrCode_ERR_INVITE_REPEAT_Desc = {
    Text = "Ya tiene un invitador"
  },
  ErrCode_ERR_IN_COPIES_Desc = {
    Text = "Error de estado de mazmorra, por favor vuelve a iniciar sesión"
  },
  ErrCode_ERR_IN_PVP_WATCH_Desc = {
    Text = "Ya estás observando."
  },
  ErrCode_ERR_ITEM_BAG_FULL_Desc = {
    Text = "Mochila llena"
  },
  ErrCode_ERR_ITEM_CHARGES_USEDUP_Desc = {
    Text = "Límite de compras alcanzado hoy"
  },
  ErrCode_ERR_ITEM_HAS_BEEN_EQUIP_Desc = {
    Text = "Objeto equipado"
  },
  ErrCode_ERR_ITEM_HAS_LOCKED_Desc = {
    Text = "Objeto bloqueado"
  },
  ErrCode_ERR_ITEM_HAS_UNLOCKED_Desc = {
    Text = "Objeto no bloqueado"
  },
  ErrCode_ERR_ITEM_MAX_STAGE_Desc = {
    Text = "Objeto al máximo nivel"
  },
  ErrCode_ERR_ITEM_NOT_ENOUGH_Desc = {
    Text = "Objetos insuficientes"
  },
  ErrCode_ERR_ITEM_NOT_FIND_Desc = {
    Text = "Objeto no encontrado"
  },
  ErrCode_ERR_ITEM_NOT_MATCH_Desc = {
    Text = "Objeto no coincide"
  },
  ErrCode_ERR_ITEM_NOT_USE_Desc = {
    Text = "Objeto no utilizable"
  },
  ErrCode_ERR_ITEM_REPEAT_Desc = {
    Text = "Objeto duplicado"
  },
  ErrCode_ERR_ITEM_START_DROP_DATE_Desc = {
    Text = "La Rueda del Destino o la Llave aún no están disponibles"
  },
  ErrCode_ERR_ITEM_SUB_NUM_FAULT_Desc = {
    Text = "Cantidad de objetos incorrecta"
  },
  ErrCode_ERR_ITEM_UNUSABLE_Desc = {
    Text = "Objeto no utilizable"
  },
  ErrCode_ERR_LAST_GEAR_NOT_FIND_Desc = {
    Text = "Nodo de activación anterior no encontrado"
  },
  ErrCode_ERR_LEAVE_NOT_CONDITION_Desc = {
    Text = "Energía insuficiente para activar el portal, se necesitan {s1} puntos de energía"
  },
  ErrCode_ERR_LEVEL_MAX_Desc = {
    Text = "Nivel máximo alcanzado"
  },
  ErrCode_ERR_LOCKED_Desc = {
    Text = "No desbloqueado"
  },
  ErrCode_ERR_LOCK_COPIESAREA_Desc = {
    Text = "Área de mazmorra no desbloqueada"
  },
  ErrCode_ERR_LOCK_COPIESPLOTMOPPING_Desc = {
    Text = "Barrido de la línea de trama no desbloqueado"
  },
  ErrCode_ERR_LOCK_COPIES_Desc = {
    Text = "La mazmorra seleccionada no está desbloqueada"
  },
  ErrCode_ERR_LOCK_SROTYLINE_Desc = {
    Text = "La línea de historia seleccionada no está desbloqueada"
  },
  ErrCode_ERR_LOGIN_SERVER_Desc = {
    Text = "Error del servidor de inicio de sesión"
  },
  ErrCode_ERR_MAIL_ITEM_GAIN_Desc = {
    Text = "Adjunto recibido"
  },
  ErrCode_ERR_MAIL_NOT_FIND_Desc = {
    Text = "Correo no existe"
  },
  ErrCode_ERR_MATCH_FAIL_Desc = {
    Text = "Emparejamiento fallido"
  },
  ErrCode_ERR_MAXSUMMONLIMIT_Desc = {
    Text = "¡Se ha alcanzado el número máximo de despertares!"
  },
  ErrCode_ERR_MONEYCHALLENGE_NOT_CHALLENGE_Desc = {
    Text = "Desafío de oro designado no disponible"
  },
  ErrCode_ERR_MONEYCHALLENGE_NOT_CHOOSE_ROUSE_Desc = {
    Text = "Elige al Despertado que luchará"
  },
  ErrCode_ERR_MONEYCHALLENGE_NOT_CONDITION_Desc = {
    Text = "Desafío de oro designado no desbloqueado-por favor completa la misión de investigación designada"
  },
  ErrCode_ERR_NAME_CHANGE_COOLTIME_Desc = {
    Text = "Aún no ha llegado el momento para cambiar el nombre de nuevo, por favor espera"
  },
  ErrCode_ERR_NAME_ILLEGAL_CHARACTER_Desc = {
    Text = "El nombre contiene caracteres no válidos, por favor inténtalo de nuevo"
  },
  ErrCode_ERR_NAME_NOT_LENGTH_Desc = {
    Text = "La longitud del nombre no es válida, debe tener entre 2 y 4 caracteres"
  },
  ErrCode_ERR_NOTE_LENGTH_LIMIT_Desc = {
    Text = "Caracteres de Entrada Demasiado Largos"
  },
  ErrCode_ERR_NOTE_LENGTH_SHORT_Desc = {
    Text = "El texto introducido es demasiado corto"
  },
  ErrCode_ERR_NOT_ENOUGH_INTEGRAL_Desc = {
    Text = "No hay suficientes puntos"
  },
  ErrCode_ERR_NOT_HAVE_ITEM_Desc = {
    Text = "No tiene este objeto"
  },
  ErrCode_ERR_NOT_IN_PVP_Desc = {
    Text = "El otro jugador ha abandonado el PvP."
  },
  ErrCode_ERR_NOT_IN_PVP_WATCH_Desc = {
    Text = "Ya no estás observando."
  },
  ErrCode_ERR_NOT_MOVE_Desc = {
    Text = "No se puede mover"
  },
  ErrCode_ERR_NOT_OPEN_Desc = {
    Text = "Función no disponible"
  },
  ErrCode_ERR_NOT_PRIZE_CONDITION_Desc = {
    Text = "Condiciones no cumplidas, no se puede recibir la recompensa"
  },
  ErrCode_ERR_NO_AWAKER_DETAIL_Desc = {
    Text = "Actualizando el perfil, por favor, vuelve a comprobarlo más tarde"
  },
  ErrCode_ERR_NO_FRIEND_GAME_Desc = {
    Text = "No hay amistosos en curso"
  },
  ErrCode_ERR_NO_TRINKET_Desc = {
    Text = "No hay pactos inactivos"
  },
  ErrCode_ERR_NPC_DATA_Desc = {
    Text = "Error de datos del NPC"
  },
  ErrCode_ERR_NPC_FINISH_Desc = {
    Text = "NPC ya activado"
  },
  ErrCode_ERR_NPC_NOT_FIND_Desc = {
    Text = "NPC no existe"
  },
  ErrCode_ERR_OFFLINE_Desc = {
    Text = "El oponente no está en línea"
  },
  ErrCode_ERR_PLAYERLEVEL_NOT_ENOUGH_Desc = {
    Text = "Nivel del jugador insuficiente"
  },
  ErrCode_ERR_PLOTMOP_STARLIMIT_Desc = {
    Text = "Estrellas de la línea de trama insuficientes, no se puede barrer"
  },
  ErrCode_ERR_PLOTSAY_NOT_END_Desc = {
    Text = "No se encontraron eventos de diálogo de la trama"
  },
  ErrCode_ERR_PLOT_BUY_TIMES_NOT_ENOUGH_Desc = {
    Text = "Intentos de desafío de la línea de trama insuficientes"
  },
  ErrCode_ERR_PRIZE_GAIN_Desc = {
    Text = "Recompensa recibida"
  },
  ErrCode_ERR_PRIZE_NOT_FIND_Desc = {
    Text = "No hay esta recompensa"
  },
  ErrCode_ERR_PUTENCHANT_FAIL_Desc = {
    Text = "Error al incrustar runa"
  },
  ErrCode_ERR_PVPCOLLECT_NOT_FIND_Desc = {
    Text = "Colección PVP no obtenida"
  },
  ErrCode_ERR_PVPTEAM_NEED_KEEPERSKILL_Desc = {
    Text = "El equipo de traphase no tiene suficientes llaves de grupo"
  },
  ErrCode_ERR_PVPTEAM_NEED_WEAPON_Desc = {
    Text = "El equipo de traphase no tiene suficientes ruedas de destino"
  },
  ErrCode_ERR_PVP_DRAFT_LOCK_Desc = {
    Text = "Condiciones de desbloqueo del modo de selección de rueda no alcanzadas"
  },
  ErrCode_ERR_PVP_NOT_COOLTIME_Desc = {
    Text = "Desafío en enfriamiento"
  },
  ErrCode_ERR_PVP_NOT_COUNT_Desc = {
    Text = "No hay intentos de desafío"
  },
  ErrCode_ERR_PVP_NOT_FIND_OTHER_Desc = {
    Text = "No hay oponentes para desafiar"
  },
  ErrCode_ERR_PVP_NOT_FIND_ROUSE_Desc = {
    Text = "Elige al Despertado que luchará"
  },
  ErrCode_ERR_PVP_OverWinTime_Desc = {
    Text = "Uno de los dos ha ganado dos veces, no se puede jugar otra vez"
  },
  ErrCode_ERR_PVP_QUIT_Desc = {
    Text = "El oponente se ha retirado"
  },
  ErrCode_ERR_PVP_ROOM_NOT_EXIST_Desc = {
    Text = "La batalla de contraseñas no existe o ha caducado"
  },
  ErrCode_ERR_RANK_OUT_OF_RANGE_Desc = {
    Text = "Por el momento no se puede consultar la información de clasificación fuera del puesto 2000."
  },
  ErrCode_ERR_RECHARGE_NOT_CONFIG_Desc = {
    Text = "No hay tal configuración en la tabla de recarga"
  },
  ErrCode_ERR_RECHARGE_NOT_FREE_Desc = {
    Text = "Recarga gratuita ya realizada, no se puede recargar de nuevo"
  },
  ErrCode_ERR_REFRESH_NUM_LIMIT_Desc = {
    Text = "Se ha alcanzado el límite de refrescos de mercancía"
  },
  ErrCode_ERR_RELATION_Desc = {
    Text = "No hay seguimiento mutuo"
  },
  ErrCode_ERR_RELIC_FULL_Desc = {
    Text = "Inventario lleno"
  },
  ErrCode_ERR_REQUEST_CD_Desc = {
    Text = "Demasiadas solicitudes, inténtalo más tarde"
  },
  ErrCode_ERR_ROLE_ADVANCE_NOT_ITEM_Desc = {
    Text = "Materiales insuficientes para la élite"
  },
  ErrCode_ERR_ROLE_ADVANCE_NOT_MONEY_Desc = {
    Text = "Moneda insuficiente para mejorar al despertado"
  },
  ErrCode_ERR_ROLE_DATA_Desc = {
    Text = "Error en los datos del personaje"
  },
  ErrCode_ERR_ROLE_ENERGY_FULL_Desc = {
    Text = "El grado de llegada del despertador está lleno, no se puede continuar mejorando"
  },
  ErrCode_ERR_ROLE_LEVEl_NOENOUGH_Desc = {
    Text = "Nivel del Despertado insuficiente"
  },
  ErrCode_ERR_ROLE_MAX_LEVEL_Desc = {
    Text = "El Despertado ha alcanzado el nivel máximo, no puede subir más"
  },
  ErrCode_ERR_ROLE_MONEY_NOT_ENOUGH_Desc = {
    Text = "Fondos insuficientes"
  },
  ErrCode_ERR_ROLE_NOT_ADVANCE_Desc = {
    Text = "El despertador ha alcanzado el nivel más alto"
  },
  ErrCode_ERR_ROLE_NOT_ARRIVED_MAXLEVEL_Desc = {
    Text = "No has alcanzado el nivel máximo, no puedes avanzar"
  },
  ErrCode_ERR_ROLE_NOT_FIND_Desc = {
    Text = "No se encontraron datos de cuerpos despiertos"
  },
  ErrCode_ERR_ROLE_NOT_SKILL_Desc = {
    Text = "El Despertado no tiene habilidades"
  },
  ErrCode_ERR_ROLE_NOT_SLOTDATA_Desc = {
    Text = "No hay información de ranuras"
  },
  ErrCode_ERR_ROLE_POTENCY_MAX_Desc = {
    Text = "El potencial del Despertado ha alcanzado el nivel máximo"
  },
  ErrCode_ERR_ROLE_POTENCY_UPGRADE_NOT_ITEM_Desc = {
    Text = "Faltan objetos para mejorar el potencial del Despertado"
  },
  ErrCode_ERR_ROLE_SKILL_LOCKED_Desc = {
    Text = "Habilidad del Despertado no desbloqueada"
  },
  ErrCode_ERR_ROLE_SKILL_MAX_Desc = {
    Text = "Habilidad al máximo nivel"
  },
  ErrCode_ERR_ROLE_SKILL_UPGRADE_NOT_ITEM_Desc = {
    Text = "Objeto de mejora de habilidad insuficiente"
  },
  ErrCode_ERR_ROLE_SKILL_UPGRADE_NOT_MONEY_Desc = {
    Text = "Moneda de mejora de habilidad insuficiente"
  },
  ErrCode_ERR_ROLE_SLOT_MAX_LEVEL_Desc = {
    Text = "Nivel máximo alcanzado"
  },
  ErrCode_ERR_ROLE_SLOT_UPGRADE_NOT_NUMBER_Desc = {
    Text = "No hay más ranuras de actualización manual"
  },
  ErrCode_ERR_ROLE_STAGE_Desc = {
    Text = "Avanzado, no se puede avanzar de nuevo"
  },
  ErrCode_ERR_ROLE_UPLEVEL_NOT_ITEM_Desc = {
    Text = "Objetos insuficientes para mejorar al despertado"
  },
  ErrCode_ERR_ROLE_UPLEVEL_NOT_MONEY_Desc = {
    Text = "Moneda insuficiente para mejorar al despertado"
  },
  ErrCode_ERR_SCHOOL_NOT_MATCH_Desc = {
    Text = "El dominio no cumple con las condiciones"
  },
  ErrCode_ERR_SCHOOL_TOWN_AWAKER_REQUIREMENT_Desc = {
    Text = "Los despertados en la Torre del Dominio no cumplen con los requisitos"
  },
  ErrCode_ERR_SCHOOL_TOWN_BATCH_MATCH_Desc = {
    Text = "El nivel ingresado no está entre los niveles abiertos actualmente"
  },
  ErrCode_ERR_SCHOOL_TOWN_SAME_AWAKER_Desc = {
    Text = "No se pueden llevar los mismos despertados a la Torre del Dominio"
  },
  ErrCode_ERR_SENIORMONEY_NOT_ENOUGH_Desc = {
    Text = "Falta de núcleo de plata"
  },
  ErrCode_ERR_SERVER_CLOSED_Desc = {
    Text = "Mantenimiento del campus en curso, espere a que termine"
  },
  ErrCode_ERR_SERVER_NOT_START_Desc = {
    Text = "Servicio no iniciado"
  },
  ErrCode_ERR_SHOP_BUY_Desc = {
    Text = "Producto comprado"
  },
  ErrCode_ERR_SHOP_CUSTOM_CMD_Desc = {
    Text = "Actualmente no es posible realizar la detección"
  },
  ErrCode_ERR_SHOP_GOODS_EXPIRE_Desc = {
    Text = "Producto caducado, no canjeable"
  },
  ErrCode_ERR_SHOP_GOODS_NOT_ENGHOU_Desc = {
    Text = "El artículo en venta está agotado"
  },
  ErrCode_ERR_SHOP_NOT_DATA_Desc = {
    Text = "No hay datos de la tienda"
  },
  ErrCode_ERR_SHOP_NOT_Desc = {
    Text = "No hay este tipo de tienda"
  },
  ErrCode_ERR_SHOP_NOT_GOODS_Desc = {
    Text = "No hay este producto a la venta"
  },
  ErrCode_ERR_SHOP_NOT_GOODS_SELL_Desc = {
    Text = "Producto no disponible en la tienda"
  },
  ErrCode_ERR_SHOP_NOT_REFRESH_NUM_Desc = {
    Text = "No hay recargas disponibles"
  },
  ErrCode_ERR_SHOP_NOT_SELL_Desc = {
    Text = "Producto no disponible en la tienda"
  },
  ErrCode_ERR_SHOP_REFRESH_Desc = {
    Text = "Actualmente no estás en un nodo de tienda, no se puede actualizar"
  },
  ErrCode_ERR_SOCIAL_NO_ROLE_Desc = {
    Text = "Este jugador no existe"
  },
  ErrCode_ERR_STAGE_GROUP_BAN_BY_TASK_Desc = {
    Text = "Todos los clones de esta Visión Primordial han sido eliminados"
  },
  ErrCode_ERR_STAGE_GROUP_TYPE_BAN_BY_DAILY_WIN_COUNT_Desc = {
    Text = "Se ha alcanzado el límite de desafíos diarios por tipo de nivel"
  },
  ErrCode_ERR_SUMMON_CLICKTOOFAST_Desc = {
    Text = "Haz clic con demasiada frecuencia, inténtalo más tarde"
  },
  ErrCode_ERR_SUMMON_NOT_OPEN_Desc = {
    Text = "Función de Despertar no activada"
  },
  ErrCode_ERR_TALENT_ACTIVE_CONDITION_Desc = {
    Text = "Condiciones de activación insuficientes"
  },
  ErrCode_ERR_TALENT_ACTIVE_Desc = {
    Text = "Resonancia activada, no es necesario reactivarla"
  },
  ErrCode_ERR_TALENT_INIT_STATE_NOT_RESET_Desc = {
    Text = "El estado inicial de la resonancia no puede reiniciarse"
  },
  ErrCode_ERR_TALENT_ITEM_NOT_ENOUGH_Desc = {
    Text = "Materiales insuficientes para resonancia"
  },
  ErrCode_ERR_TALENT_MAX_LEVEL_Desc = {
    Text = "El punto de resonancia alcanzó el nivel máximo"
  },
  ErrCode_ERR_TALENT_NOT_COPIES_Desc = {
    Text = "No se encontró resonancia en la mazmorra"
  },
  ErrCode_ERR_TALENT_NOT_FIND_Desc = {
    Text = "No se encontraron datos de resonancia"
  },
  ErrCode_ERR_TALENT_NOT_FIND_LEVEL_Desc = {
    Text = "No se encontraron datos de nivel de punto de resonancia"
  },
  ErrCode_ERR_TALENT_NOT_RESET_NUM_Desc = {
    Text = "No hay reinicios"
  },
  ErrCode_ERR_TALENT_UNLOCK_Desc = {
    Text = "Efecto de producción del Despertado desbloqueado, no es necesario desbloquearlo de nuevo"
  },
  ErrCode_ERR_TASKMODULE_PRIZE_NOT_GAIN_Desc = {
    Text = "Recompensa recibida"
  },
  ErrCode_ERR_TASK_APPOINT_TASK_FINISH_Desc = {
    Text = "Misión delegada completada, no se puede revocar"
  },
  ErrCode_ERR_TASK_DELEGATE_NOT_COND_Desc = {
    Text = "Condiciones de delegación insuficientes"
  },
  ErrCode_ERR_TASK_FINISH_Desc = {
    Text = "Misión completada"
  },
  ErrCode_ERR_TASK_NOT_FIND_Desc = {
    Text = "Misión no encontrada"
  },
  ErrCode_ERR_TASK_NOT_GAINPRIZE_Desc = {
    Text = "Misión no completada, no se puede reclamar la recompensa"
  },
  ErrCode_ERR_TEAM_NAME_ILLEGLE_Desc = {
    Text = "El nombre del equipo no puede contener caracteres que no sean chinos o ingleses"
  },
  ErrCode_ERR_TEAM_NAME_TOO_LONG_Desc = {
    Text = "El nombre del equipo no puede tener más de 8 caracteres"
  },
  ErrCode_ERR_TEAM_NEED_4_AWAKER_Desc = {
    Text = "Se necesitan cuatro Despertados para entrar en el nivel"
  },
  ErrCode_ERR_TEAM_NO_TEAM_Desc = {
    Text = "No se encuentra la configuración del equipo"
  },
  ErrCode_ERR_TEAM_NO_WEAPON_SLOT_Desc = {
    Text = "Los Despertados del equipo no tienen Ruedas de Destino equipadas"
  },
  ErrCode_ERR_TEAM_SCHOOLMIX_Desc = {
    Text = "Error en la configuración del equipo de investigación"
  },
  ErrCode_ERR_TEAM_WEAPON_NOT_EXISTS_Desc = {
    Text = "Rueda del destino no existe"
  },
  ErrCode_ERR_TICKET_NOT_ENOUGH_Desc = {
    Text = "Pruebas insuficientes"
  },
  ErrCode_ERR_TOKEN_Desc = {
    Text = "Error de token de inicio de sesión"
  },
  ErrCode_ERR_TRIGGER_NOT_FIND_Desc = {
    Text = "Nodo de activación actual no encontrado"
  },
  ErrCode_ERR_TRINKET_NOT_TRAINING_Desc = {
    Text = "Accesorio no transcrito, no se puede cambiar atributo"
  },
  ErrCode_ERR_UNATTEN_FIRST_Desc = {
    Text = "Primero cancela el seguimiento antes de bloquear"
  },
  ErrCode_ERR_UNIT_USED_ONCE_Desc = {
    Text = "El Despertado, la Rueda del Destino o la Llave ya han sido utilizados hoy en este modo de juego."
  },
  ErrCode_ERR_UNLOCK_SUB_PLOT_AVAILABLE_Desc = {
    Text = "Desbloqueo de misión secundaria fallido: misión disponible"
  },
  ErrCode_ERR_UNLOCK_SUB_PLOT_NOT_OPEN_Desc = {
    Text = "Desbloqueo de misión secundaria fallido: misión no iniciada"
  },
  ErrCode_ERR_UNLOCK_SUB_PLOT_NO_UNLOCKITEM_Desc = {
    Text = "Desbloqueo de misión secundaria fallido: no se necesita desbloquear ítem"
  },
  ErrCode_ERR_UNLOCK_SUB_PLOT_UNLOCKED_Desc = {
    Text = "Desbloqueo de misión secundaria fallido: misión desbloqueada"
  },
  ErrCode_ERR_VERSION_TOO_OLD_Desc = {
    Text = "Versión no coincide, actualiza el cliente; si ya lo hiciste, espera a que termine el mantenimiento"
  },
  ErrCode_ERR_WATCH_FULL_Desc = {
    Text = "No quedan espacios para espectadores en la partida del otro jugador."
  },
  ErrCode_ERR_WATCH_HIDE_Desc = {
    Text = "El otro jugador ha desactivado la opción de ser observado."
  },
  ErrCode_ERR_WATCH_KICKED_Desc = {
    Text = "Te han expulsado de la observación de esta partida y no puedes volver a unirte."
  },
  ErrCode_FAILED_Desc = {Text = "Fracaso"},
  ErrCode_IS_CREATE_ROLE_Desc = {
    Text = "Personaje existente, no es necesario crear de nuevo"
  },
  ErrCode_SUCCESS_Desc = {
    Text = "Operación exitosa"
  }
})
return Text_ErrCode
