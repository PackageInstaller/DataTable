__reload_all = true
local System = require("System.System")
local readonly = System.readonly
local Text_Activity = readonly({
  Activity_100432_ActivityName = {
    Text = "Shaggai Hipnótico"
  },
  Activity_100432_ActivityTips = {
    Text = "<Title:Reglas del evento>\n· Durante el evento, los Guardianes del Secreto pueden usar equipos preestablecidos del sistema que incluyan a Clementine para experimentar niveles designados sin límite. \n· No se pueden ajustar los Despertados en la formación durante la experiencia de los niveles del evento. \n<Title:Recompensas del evento>\n· Después de completar el desafío del nivel por primera vez, se pueden reclamar recompensas de prueba en la interfaz del evento."
  },
  Activity_100433_ActivityName = {
    Text = "Obispo de Misericordia"
  },
  Activity_100433_ActivityTips = {
    Text = "<Title:Reglas del evento>\n Durante el evento \"Obispo de Misericordia\", los Guardianes pueden usar la formación preestablecida del sistema que incluye a Salvador para experimentar niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se puede ajustar el Cuerpo Despertado en la formación. \n<Title:Recompensas del evento>\n Tras completar el desafío de nivel por primera vez, puedes reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_116469_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_116470_ActivityName = {
    Text = "Noche del día polar"
  },
  Activity_116470_ActivityPlot = {
    Text = "Se cruzaron al final del destino; el reloj que había sido reiniciado ya era demasiado tarde, y solo ese corazón lleno de remordimiento juró iluminar toda la suciedad en la oscuridad."
  },
  Activity_116470_ActivityStageEndContent = {
    Text = "Evento finalizado, actualmente solo puedes participar en \"Bendición\""
  },
  Activity_116470_ActivityTips = {
    Text = "<Title:Resumen del evento>\n1. Durante el evento, los Gardian del secreto pueden conseguir las monedas de evento \"Visita de ofrenda\", \"Confesión ritual\" y \"Lealtad y ofrenda\" a través del modo de juego de tiempo limitado \"Sangre amarga de fusión\" y las \"Recompensas de logros\". \"Visita de ofrenda\", \"Confesión ritual\" y \"Lealtad y ofrenda\" pueden usarse para comprar objetos en \"Bendición\", incluida la Rueda del destino SR exclusiva del evento \"El Rostro del Divus\", el Núcleo de Lumen, el Núcleo Puro y más.\n2. Durante el evento, \"Mundo de Sueños Extraños: Más allá del horizonte·bajo\" estará disponible con acceso gratuito por tiempo limitado. ¡Completar los logros del evento también otorgará el avatar exclusivo del evento \"Por la Llave de Plata: Pollux\"!\n\n<Title:Duración del evento>\n1. Del 20 de octubre a las 9:00 al 3 de noviembre a las 9:00 (GMT+8), se puede participar en todos los modos de juego del evento.\n2. Del 3 de noviembre a las 9:00 al 10 de noviembre a las 9:00 (GMT+8), solo se podrá participar en \"Bendición\" y las Recompensas de logros.\n\n<Title:Sangre amarga de fusión>\n1. \"Sangre amarga de fusión\" consta de 7 fases; se abrirá automáticamente 1 fase cada día.\n2. Cada desafío consumirá 120 de Morfina, y superar un desafío otorgará moneda del evento.\n3. Tras superar una fase, se desbloqueará la función \"Reproducir\" para dicha fase. Ten en cuenta que usar la función \"Reproducir\" no otorgará Tasa de sincronización.\n4. Puedes usar la ayuda de Exalumnos para superar las fases con mayor facilidad.\n\n<Title:Vórtice de recuerdos>\n Tras el inicio del evento, recibirás automáticamente 60 de \"Visita de ofrenda\" cada hora, con un límite de almacenamiento de 25 horas.\n\n<Title:Bendición>\n1. \"Bendición\" cuenta con tres tiendas, con los siguientes horarios de apertura:\n\"lavar el cuerpo\": se abre a las 9:00 del 20 de octubre.\n\"Alma de confesión\": se abre a las 9:00 del 21 de octubre.\n\"Extraer el pecado\": se abre a las 9:00 del 22 de octubre.\n2. Cada canje consumirá 750 de \"Visita de ofrenda\"/\"Confesión ritual\"/\"Lealtad y ofrenda\", y se obtendrán al azar cinco recompensas de objetos del estudio.\n3. Las recompensas de objetos de cada estudio se dividen en \"Objeto especial\" y \"Objeto normal\". Al reiniciar, se puede restablecer la cantidad restante de \"Objeto especial\" al límite máximo, con las siguientes reglas específicas:\n(1) Para los 2 primeros reinicios: cuando no quede ningún \"Objeto especial\", el Gardian del secreto puede optar por reiniciar, lo que restablecerá la cantidad restante tanto de \"Objeto especial\" como de \"Objeto normal\" al límite máximo; o bien puede continuar canjeando. Cuando no quede ningún \"Objeto normal\", se deberá realizar un reinicio para poder seguir canjeando.\n(2) A partir del 3.er reinicio: solo se podrá reiniciar cuando no quede ningún \"Objeto normal\". El reinicio restablecerá la cantidad restante de \"Objeto normal\" al límite máximo, y el \"Objeto especial\" ya no se restablecerá.\n\n<Title:Bonificaciones del evento>\n1. Los Gardian del secreto que posean Despertados o Ruedas del destino específicos (no es necesario que estén en la alineación) pueden obtener bonificaciones de obtención adicionales de \"Visita de ofrenda\", \"Confesión ritual\" y \"Lealtad y ofrenda\" en las tareas de \"Sangre amarga de fusión\". Las bonificaciones específicas son las siguientes:\nDespertado \"Pollux\": Despertar Espiritual 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%.\nRueda del destino SSR \"Pólux\": Posición superpuesta 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%.\nRueda del destino SR \"El Rostro del Divus\": Posición superpuesta 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%.\n2. Las \"bonificaciones del evento\" de diferentes Despertados o Ruedas del destino se acumularán.\n3. Cabe destacar que las recompensas por superar por primera vez el desafío de la dificultad locura no se verán afectadas por las \"bonificaciones del evento\".\n\n<Title:Mundo de Sueños Extraños>\n1. Durante el evento, \"Mundo de Sueños Extraños: Más allá del horizonte·bajo\" se podrá desbloquear gratis.\n2. Tras finalizar el evento, se conservará el progreso de investigación de \"Mundo de Sueños Extraños: Más allá del horizonte·bajo\". Si completas eventos de investigación sin terminar durante el evento, también recibirás las recompensas de investigación correspondientes al periodo del evento. Si \"Mundo de Sueños Extraños: Más allá del horizonte·bajo\" no se desbloqueó durante el evento, se podrá seguir desbloqueando tras el evento consumiendo \"Punto de partida real\" *7.\n3. Independientemente de si fue durante el evento o no, superar \"Mundo de Sueños Extraños: Más allá del horizonte·bajo\" otorgará \"Posse: Corazón sagrado de llanto\"."
  },
  Activity_116470_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_116765_ActivityName = {
    Text = "Partida de Grabado"
  },
  Activity_116765_ActivityTips = {
    Text = "Reglas del evento: \n1. Los Guardianes del Secreto que completen las tareas designadas de la misión pueden reclamar recompensas en \"Partida Grabada\". \n2. Después de desbloquear el \"Archivo Premium\", se pueden obtener recompensas adicionales al completar las tareas. \n3. La compra de este \"Archivo Premium\" está limitada en el tiempo; una vez pasado el plazo, no se podrá volver a comprar. Se recomienda a los Guardianes del Secreto que realicen la compra antes del 3 de noviembre a las 9:00. \n4. Tenga en cuenta: el \"Archivo Premium\" desbloqueado en este evento solo es válido durante la duración de este evento. Se recomienda a los Guardianes del Secreto que consuman de manera racional."
  },
  Activity_116765_BannerText = {
    Text = "¡Evento especial de Crónica Temporal por tiempo limitado!"
  },
  Activity_116818_ActivityName = {
    Text = "Repetir el combate primordial"
  },
  Activity_116818_ActivityPlot = {
    Text = "\"Las Estrellas\" son Sus ojos, observando, o deberíamos decir monitoreando todo en el mundo.\nCrees que has escapado de Su mirada, pero la verdad es que——sigues en Su sueño.\n\"¡Te atrapé——\"\nEn el momento de capturarte, las estrellas emitieron un suspiro de satisfacción."
  },
  Activity_116818_ActivityStageEndContent = {
    Text = "Evento finalizado"
  },
  Activity_116818_ActivityTips = {
    Text = "<Title: Repetir el combate primordial>\n\"Repetir el combate primordial\" presenta 7 fases que no se pueden volver a desafiar y en las que te enfrentarás directamente a la Visión primigenia. Se abre una fase en cada uno de los dos primeros días, tres fases en el tercer día y una fase adicional cada día a partir de entonces.\nCada vez que derrotes a la correspondiente Visión primigenia de las estrellas, recibirás una recompensa.\nCada tipo de Visión primigenia de las estrellas tiene numerosos avatares. Cuando un Gardian del secreto derrota a cualquier tipo, su \"Recuento residual\" disminuye en 1. Una vez que el Recuento residual llega a cero, esa fase se cierra permanentemente.\nCada fase proporciona diferentes Reliquias, lo que te otorga poderosas bonificaciones.\nTodas las fases requieren un Asistente. Cada Gardian del secreto que sigas solo puede ayudarte una vez durante todo el evento. Usar un Asistente aumenta la recompensa final de Tasa de sincronización en un 50% adicional de la recompensa base.\nCada Despertado, Rueda del destino y Posse solo se puede desplegar una vez al día.\nLos Gardianes del secreto deben haber completado Operación de investigación 2-9 para participar en este evento.\n\n<Title: Compensación de nivel>\n¡\"Repetir el combate primordial\" incluye un sistema de Compensación de nivel para garantizar que todos los Gardianes del secreto puedan luchar codo con codo!\nLas reglas de compensación son las siguientes:\nEn el equipo de investigación, los cuerpos de Despertado por debajo del nivel 60 se compensarán al nivel 60 para el desafío.\nLos niveles de habilidad de Despertado por debajo de 5 se compensarán al nivel 5 para el desafío.\nLos niveles de \"Presagio de Locura\" de Despertado por debajo de 6 se compensarán al nivel 6 para el desafío.\nLos niveles de \"Afinidad Espiritual\" de Despertado por debajo de 5 se compensarán al nivel 5 para el desafío.\nSi tu nivel de Gardian del secreto está por debajo de 60, se compensará al nivel 60 para el desafío.\n\n<Title:Registro de la fuerza especial>\n1. El evento \"Registro de la fuerza especial: Estrellas aria\" se puede desbloquear gratis durante el periodo del evento.\n2. Tras finalizar el evento, se conservará tu progreso de investigación en \"Registro de la fuerza especial: Estrellas aria\". Aún puedes obtener recompensas del evento completando cualquier evento de investigación inconcluso. Si no desbloqueaste el Registro de la fuerza especial durante el evento, primero debes pasar \"Operación de investigación- Capítulo de las Estrellas- Capítulo cuatro\" y consumir 7 \"Punto de partida real\" para desbloquear \"Estrellas aria\".\n3. Ya sea durante el evento o después, pasar \"Registro de la fuerza especial: Estrellas aria\" te otorgará la \"Posse: Deseo de Reencuentro\"."
  },
  Activity_116818_BannerText = {
    Text = "¡Evento por tiempo limitado ya disponible!"
  },
  Activity_117836_ActivityName = {
    Text = "La Dama Carmesí"
  },
  Activity_117836_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"La Dama Carmesí\", los Guardianes pueden usar el equipo predefinido del sistema que contiene a Sorel para experimentar los niveles designados de forma ilimitada.\nLos Cuerpos Despertados en la Formación no se pueden ajustar durante los niveles del evento.\n<Title:Recompensas del evento>\nTras completar un desafío de nivel por primera vez, se puede reclamar una recompensa de demostración en la interfaz del evento."
  },
  Activity_117837_ActivityName = {
    Text = "Dama de las profundidades"
  },
  Activity_117837_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"La Dama de las Profundidades\", los Guardianes pueden usar el equipo preestablecido del sistema que contiene a Murphy para experimentar etapas designadas de forma indefinida.\nLos Cuerpos Despertados en la Formación no se pueden ajustar durante las etapas del evento.\n<Title:Recompensas del evento>\nTras completar el desafío de etapa por primera vez, se puede reclamar una recompensa de demostración en la interfaz del evento."
  },
  Activity_117838_ActivityName = {
    Text = "Divus · La pluma de Ónix"
  },
  Activity_117838_ActivityTips = {
    Text = "<Title:Reglas del evento>\n·Durante el evento de\"Hijo Santo · Pluma Negra\", los Guardianes del Secreto pueden usar equipos predefinidos que incluyan a Castor para experimentar niveles designados sin límite. \n·Durante la experiencia de los niveles del evento, no se puede ajustar el Despertado en la formación. \n<Title:Recompensas del evento>\n·Después de completar el desafío del nivel por primera vez, puedes reclamar recompensas de prueba en la interfaz del evento."
  },
  Activity_117839_ActivityName = {
    Text = "Llave del Umbral"
  },
  Activity_117839_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"Llave del Umbral\", los Guardianes pueden usar el equipo preestablecido del sistema que contiene a Tawil para experimentar etapas designadas de forma indefinida.\nLos Cuerpos Despertados en la Formación no se pueden ajustar durante las etapas del evento.\n<Title:Recompensas del evento>\nTras completar el desafío de etapa por primera vez, se puede reclamar una recompensa de demostración en la interfaz del evento."
  },
  Activity_119662_ActivityName = {
    Text = "La Flor de Lodo"
  },
  Activity_119662_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"La Flor de Lodo\", los Guardianes del secreto pueden usar equipos predefinidos del sistema que incluyen a Lily para experimentar niveles designados de forma ilimitada.\nAl jugar los niveles del evento, no se permiten ajustes en los Cuerpos Despertados de la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío del nivel por primera vez, los jugadores pueden reclamar recompensas de prueba en la interfaz del evento."
  },
  Activity_119663_ActivityName = {
    Text = "Aliento de la Fertilidad"
  },
  Activity_119663_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"Aliento de Fertilidad\", los Guardianes pueden usar equipos predefinidos del sistema que contienen a Thais para experimentar los niveles designados un número ilimitado de veces.\nAl jugar los niveles del evento, no se pueden realizar ajustes en los Cuerpos Despertados de la Formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito un desafío de nivel por primera vez, puedes reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_119664_ActivityName = {
    Text = "Divus · La pluma de Ónix"
  },
  Activity_119664_ActivityTips = {
    Text = "<Title:Reglas del evento>\n· Durante el periodo del evento\"Hijo Santo · Pluma Negra\", los Guardianes del secreto pueden utilizar equipos predefinidos del sistema que incluyan a Castor, y experimentar el nivel designado de manera ilimitada.\n· Al experimentar los niveles del evento, no se puede ajustar el Despertado en la formación.\n<Title:Recompensas del evento>\n· Después de completar el desafío del nivel por primera vez, se pueden reclamar recompensas de prueba en la interfaz del evento."
  },
  Activity_119693_ActivityName = {
    Text = "Por la Llave de Plata"
  },
  Activity_119693_ActivityPlot = {
    Text = "¡Después de completar la misión, puedes elegir uno de los siguientes Despertados limitados!"
  },
  Activity_119693_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento, cada guardián puede elegir 1 Despertado de entre 8 Despertados SSR limitados después de usar su habilidad de Posse 200 veces.\nLa lista incluye: Doll: Infierno, Clementine, Corposant, Castor, Doresain, Katie Gula, Pickman y Pollux.\nCuando el guardián elige un Despertado ya poseído, las copias subsiguientes (de la 2ª a la 16ª) se convertirán en 1 fragmento correspondiente del Despertado y 50 sedimentos fundamentales.\nA partir de la 17ª copia en adelante, el Despertado SSR limitado se convertirá en 2 Fragmentos de núcleo espiritual esencial, 6 Fragmentos de núcleo espiritual y 250 sedimentos fundamentales."
  },
  Activity_119693_BannerText = {
    Text = "Cuerpo Despertado limitado gratuito"
  },
  Activity_119694_ActivityName = {
    Text = "La guía de la estrella de la mañana"
  },
  Activity_119694_ActivityTips = {
    Text = "<Title:Reglas del evento>\n·Los Guardianes del Secreto pueden reclamar recompensas en \"La guía de la estrella de la mañana\" al completar las tareas designadas del archivo. \n·Después de desbloquear el \"Archivo Premium\", se pueden obtener recompensas adicionales al completar tareas. \n·La compra de este \"Archivo Premium\" tiene un límite de tiempo, y no se podrá comprar después de la fecha límite. Se recomienda a los Guardianes del Secreto que compren antes del 26 de enero a las 9:00 (GMT+8). \n·Por favor, ten en cuenta: el \"Archivo Premium\" desbloqueado en este evento solo es válido durante la duración de este evento. Se recomienda a los Guardianes del Secreto que consuman de manera racional."
  },
  Activity_119694_BannerText = {
    Text = "¡Evento especial de Crónica Temporal por tiempo limitado!"
  },
  Activity_119857_ActivityName = {
    Text = "El Señor Durmiente"
  },
  Activity_119857_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"El Señor Durmiente\", los Guardianes pueden usar equipos predefinidos del sistema que incluyen a Tulu para experimentar los niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se permite ajustar los Cuerpos Despertados en la Formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío de nivel por primera vez, los jugadores pueden reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_120495_ActivityName = {
    Text = "Ofrenda Conmemorativa de la Travesía · Capítulo de las Estrellas Ⅳ"
  },
  Activity_120495_ActivityPlot = {
    Text = "Un recuerdo sellado y archivado, un viaje registrado hacia el pasado. En los momentos de remembranza, no olvides ofrecer tu reverente Visitar."
  },
  Activity_120496_ActivityName = {
    Text = "Crónicas de la Reencarnación"
  },
  Activity_120496_ActivityTips = {
    Text = "Reglas del evento: \n1. Los Guardianes del secreto que completen las tareas designadas de las Crónicas de la Reencarnación pueden reclamar recompensas en \"Crónicas de la Reencarnación\". \n2. Las \"Crónicas de la Reencarnación\" están permanentemente abiertas. \n3. Después de desbloquear el Archivo Premium, se pueden reclamar recompensas adicionales al completar las tareas. \n4. Tenga en cuenta: el Archivo Premium desbloqueado en este evento solo es válido durante este evento. Se recomienda a los Guardianes del secreto que gasten de manera razonable."
  },
  Activity_120954_ActivityName = {
    Text = "Estrellas aria"
  },
  Activity_122195_ActivityName = {
    Text = "Sacrificio de la niebla"
  },
  Activity_122195_ActivityPlot = {
    Text = "La luz del amanecer disipa el sufrimiento de los devotos, y las estrellas actúan como un barco, llevando a hermanos y hermanas al reino elevado. \n Los corderos perdidos cantan y bailan en la puerta, mientras las velas estelares adornan el eterno tribunal divino. \n Pero la niebla detrás de la puerta ya ha llegado a la llamada, esa niebla engaña y confunde, solo para satisfacer su propia distorsionada curiosidad. \n Esa niebla bloqueará el \"amanecer\", cortando el camino hacia la liberación. \n Ella estará aquí, testificando el fin del mundo una vez más."
  },
  Activity_122195_ActivityStageEndContent = {
    Text = "Evento finalizado, solo disponible para participar en\"Cabaña de Mouchette\""
  },
  Activity_122195_ActivityTips = {
    Text = "<Title:Resumen del evento>\n1. Durante el evento, los Gardian del secreto pueden conseguir las monedas del evento \"Visión de la niebla\", \"Sueño de Niebla\" y \"Fuente de la Niebla\" a través del modo por tiempo limitado \"El yo perdido\" y las \"Recompensas de logros\". \"Visión de la niebla\", \"Sueño de Niebla\" y \"Fuente de la Niebla\" pueden usarse para comprar objetos en la \"Cabaña de Mouchette\", entre ellos la Rueda del destino SR exclusiva del evento \"Luz de la razón\", Núcleo de Lumen, Núcleo Puro y más. \n2. Durante el evento, \"Conexión multidimensional: Bautismo de Plata y Sangre\" se desbloqueará temporalmente de forma gratuita. ¡Completar los logros del evento también te otorgará el avatar exclusivo del evento \"Por la Llave de Plata: Mouchette\"!\n\n<Title:Duración del evento>\n1. Del 29 de diciembre a las 9:00 al 12 de enero a las 9:00 (GMT+8), se podrá acceder a todos los modos de juego del evento. \n2. Del 12 de enero a las 9:00 al 19 de enero a las 9:00 (GMT+8), solo estarán disponibles la \"Cabaña de Mouchette\" y las Recompensas de logros. \n\n<Title:El yo perdido>\n1. \"El yo perdido\" consta de 7 fases, y cada día se desbloqueará automáticamente 1 fase. \n2. Cada desafío consumirá 120 de Morfina, y completar los desafíos con éxito otorgará monedas del evento. \n3. Al superar una fase, se desbloqueará la función \"Reproducir\" para esa fase. Ten en cuenta que usar la función \"Reproducir\" no otorgará Tasa de sincronización. \n4. Puedes usar la asistencia de Exalumnos para superar las fases con mayor facilidad. \n\n<Title:Cabaña de Mouchette>\nHay tres tiendas en la \"Cabaña de Mouchette\", que abrirán en los siguientes horarios: \n \"Sala de materiales\": se abre a las 9:00 del 29 de diciembre. \n \"Cámara de sueños\": se abre a las 9:00 del 30 de diciembre. \n \"Sala de cultivo\": se abre a las 9:00 del 31 de diciembre. \nPuedes seleccionar objetos para comprarlos directamente en las tiendas. \n\n<Title:Bonificaciones del evento>\n1. Los Gardian del secreto que posean determinados Despertados o Ruedas del destino (no es necesario desplegarlos) pueden obtener bonificaciones de obtención adicionales de \"Visión de la niebla\", \"Sueño de Niebla\" y \"Fuente de la Niebla\" en las tareas de fase de \"El yo perdido\", con las siguientes bonificaciones específicas: \n Despertado \"Mouchette\": Despertar Espiritual 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%. \n Rueda del destino SSR \"Matanza hasta el fin del mundo\": Posición superpuesta 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%. \n Rueda del destino SR \"Luz de la razón\": Posición superpuesta 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%. \n2. Las \"Bonificaciones del evento\" de diferentes Despertados o Ruedas del destino se calculan de forma acumulativa. \n3. Cabe destacar que las recompensas de primer desafío completado en la dificultad locura no se verán afectadas por las \"Bonificaciones del evento\". \n\n<Title:Conexión multidimensional>\n1. Durante el evento, \"Conexión multidimensional: Bautismo de Plata y Sangre\" se puede desbloquear de forma gratuita. \n2. Tras finalizar el evento, se conservará el progreso de investigación de \"Conexión multidimensional: Bautismo de Plata y Sangre\". Completar eventos de investigación que no se hayan finalizado durante el periodo del evento también otorgará recompensas de investigación idénticas a las del evento. Si \"Conexión multidimensional: Bautismo de Plata y Sangre\" no se desbloqueó durante el evento, se podrá desbloquear tras el evento consumiendo \"Punto de partida real\" *3. \n3. Independientemente de si fue durante el evento o no, superar \"Conexión multidimensional: Bautismo de Plata y Sangre\" otorgará el \"Posse: Desde el Reino de la Bruma\"."
  },
  Activity_122195_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_122196_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_122520_ActivityName = {
    Text = "Sombra de la ciudad lluviosa·clon"
  },
  Activity_122520_ActivityPlot = {
    Text = "Un encuentro predestinado aguarda bajo la lluvia húmeda y brumosa. Conoces su nombre y su rostro, y su voz aún te arrulla hasta hacerte sentir en calma. \nPero recuerda—solo los dioses y los demonios están tan desesperados por satisfacer los deseos humanos. \nAdivina. ¿Cuál de ellos es ella?"
  },
  Activity_122520_ActivityStageEndContent = {
    Text = "El evento ha terminado. Ahora solo puedes participar en \"Tesoro de la bruja\"."
  },
  Activity_122520_ActivityTips = {
    Text = "<Title:Resumen del evento>\n1. Durante el evento, los Guardianes del secreto pueden recolectar la moneda del evento a través del modo de juego por tiempo limitado \"Tienda de la Bruja\" y las \"Recompensas de logros\". La moneda del evento se puede canjear en el \"Tesoro de la bruja\" por recompensas de objetos, incluyendo la Rueda del destino SR exclusiva del evento \"Sombrero de ala ancha de la bruja\", Piedra filosofal, Núcleo Puro, Núcleo de Lumen y más. \n2. Durante el evento, \"Registro de la fuerza especial: Sombra de Pueblo de Reini\" estará disponible gratis, ¡y completar los logros del evento también te recompensará con el avatar exclusivo del evento \"Por la Llave de Plata: Daffodil\"!\n\n<Title:Duración del evento>\n1. Del 12 de enero a las 9:00 al 26 de enero a las 9:00 (GMT+8), todo el contenido del evento estará disponible para participar. \n2. Del 26 de enero a las 9:00 al 2 de febrero a las 9:00 (GMT+8), solo el \"Tesoro de la bruja\" y las \"Recompensas de logros\" permanecerán disponibles, mientras que el resto del contenido habrá terminado y no se podrá participar en él. \n\n<Title:Tienda de la Bruja>\n1. \"Tienda de la Bruja\" consta de 5 niveles, desbloqueándose automáticamente un nivel cada 2 días. \n2. Cada desafío consumirá 120 puntos de Neuropéptido, y los desafíos superados recompensarán con moneda del evento. \n3. Tras completar un nivel, se desbloqueará la función \"Reproducir\" para dicho nivel. Ten en cuenta que: usar la función \"Reproducir\" no otorgará Tasa de sincronización. \n4. Puedes usar el Apoyo de Exalumnos para ayudarte a superar los niveles más fácilmente. \n\n<Title:Bonificación del evento>\n1. Los Guardianes del secreto que posean Despertados o Ruedas del destino específicos (no es necesario desplegarlos) pueden recibir bonificaciones de obtención adicionales para las recompensas de \"Cráneo de Bestia Pálida\", \"Cráneo de Bestia Sombría\" y \"Cráneo de la Bestia Carmesí\" en las misiones de la \"Tienda de la Bruja\", con las siguientes bonificaciones específicas: \n Despertado \"Daffodil\": Despertar 0/1/2/3 y superior, bonificación del 20%/30%/40%/50% \n Rueda SSR \"Colección más preciada\": Posición superpuesta 0/1/2/3 y superior, bonificación del 20%/30%/40%/50% \n Rueda SR \"Sombrero de ala ancha de la bruja\": Posición superpuesta 0/1/2/3 y superior, bonificación del 20%/30%/40%/50% \n2. Las \"Bonificaciones del evento\" de diferentes Despertados o Ruedas del destino se calculan de manera acumulativa. \n3. En particular, las recompensas por primera superación del desafío en dificultad locura no se verán afectadas por las \"Bonificaciones del evento\". \n\n<Title:Tesoro de la bruja>\n1. Hay tres \"Tesoros de la bruja\", con los siguientes horarios de apertura: \n \"Artículos de alivio\": Del 12 de enero a las 9:00 al 2 de febrero a las 9:00. \n \"Tesoros deslumbrantes\": Del 14 de enero a las 9:00 al 2 de febrero a las 9:00. \n \"Curiosidades coleccionables\": Del 16 de enero a las 9:00 al 2 de febrero a las 9:00. \n2. Cada canje consumirá 750 de \"Cráneo de Bestia Pálida\"/\"Cráneo de Bestia Sombría\"/\"Cráneo de la Bestia Carmesí\", otorgando al azar cinco recompensas de objetos del tesoro. \n3. Las recompensas de objetos de cada tesoro se dividen en \"Objeto especial\" y \"Objeto normal\". Durante los reinicios, la cantidad restante de las recompensas de objetos especificados puede restablecerse al límite máximo, con las siguientes reglas específicas: \n(1) Para los dos primeros reinicios: Cuando no quede ningún \"Objeto especial\", el Guardián del secreto puede optar por reiniciar. Tras reiniciar, las cantidades restantes tanto de \"Objeto especial\" como de \"Objeto normal\" se restablecerán al límite máximo; alternativamente, el Guardián del secreto puede elegir continuar canjeando, y cuando tampoco quede ningún \"Objeto normal\", se deberá realizar un reinicio para continuar canjeando. \n(2) A partir del tercer reinicio: Solo se puede realizar un reinicio cuando no quede ningún \"Objeto normal\", lo que restablecerá la cantidad restante de \"Objeto normal\" al límite máximo, mientras que \"Objeto especial\" ya no se reiniciará. \n\n<Title:Registro de la fuerza especial>\n1. Durante el evento, \"Registro de la fuerza especial: Sombra de Pueblo de Reini\" estará disponible gratis. \n2. Tras finalizar el evento, se conservará el progreso de investigación de \"Registro de la fuerza especial: Sombra de Pueblo de Reini\". Si no se desbloqueó \"Registro de la fuerza especial: Sombra de Pueblo de Reini\" durante el evento, aún se podrá desbloquear tras el evento consumiendo 7 \"Punto de partida real\". \n3. Independientemente de si es durante el evento o no, completar \"Registro de la fuerza especial: Sombra de Pueblo de Reini\" otorgará \"Llave: Apariencia real de la niebla gris\"."
  },
  Activity_122520_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_122521_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_122803_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_122803_ActivityPlot = {
    Text = "Después de la compra, \"Mouchette\" se puede activar\n<BlueQuality:Desarrollo de la personalidad +4, desbloquear sobreexaltar>"
  },
  Activity_122804_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_122804_ActivityPlot = {
    Text = "Después de la compra, \"Mouchette\" se puede activar<BlueQuality:Despertar Espiritual 3>"
  },
  Activity_122827_ActivityName = {
    Text = "La gracia de la cría"
  },
  Activity_122827_ActivityTips = {
    Text = "<Title:Descripción>\n·Durante el evento, los Guardianes del Secreto pueden reclamar recompensas correspondientes en \"La gracia de la cría\" después de completar los objetivos designados."
  },
  Activity_122827_BannerText = {
    Text = "¡Recibe gratis la ilusión de ropa!"
  },
  Activity_123150_ActivityName = {
    Text = "La Bruja Cazacraneos"
  },
  Activity_123150_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"La Bruja Cazacraneos\", los Guardianes del secreto pueden usar equipos predefinidos del sistema que incluyen a Daffodil para experimentar niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se permiten ajustes en los Cuerpos Despertados de la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío del nivel por primera vez, los jugadores pueden reclamar recompensas de prueba en la interfaz del evento."
  },
  Activity_123151_ActivityName = {
    Text = "El Señor de los Sepulcros"
  },
  Activity_123151_ActivityTips = {
    Text = "<Title:Reglas del evento>\n·Durante el evento \"Señor de los Huesos Enterrados\", los Guardianes del Secreto pueden usar equipos predefinidos que incluyan a Doresain para experimentar niveles designados sin límite. \n·Durante la experiencia en los niveles del evento, no se puede ajustar el Despertado en la formación. \n<Title:Recompensas del evento>\n·Después de completar el desafío del nivel por primera vez, se pueden reclamar recompensas de prueba en la interfaz del evento."
  },
  Activity_123152_ActivityName = {
    Text = "El Apóstol del Mar"
  },
  Activity_123152_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"El Apóstol del Mar\", los Guardianes pueden usar equipos predefinidos del sistema que incluyen a Miryam para experimentar los niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se permiten ajustes a los Cuerpos Despertados en la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío del nivel por primera vez, los jugadores pueden reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_123322_ActivityName = {
    Text = "Crónicas de la escarcha plateada"
  },
  Activity_123322_ActivityTips = {
    Text = "<Title:Reglas del evento>\n1. Los Guardianes del Secreto pueden reclamar recompensas en \"Crónicas de la escarcha plateada\" después de completar las tareas designadas. \n2. \"Crónicas de la escarcha plateada\" finalizará el 12 de enero a las 9:00 (GMT+8). \n3. Después de desbloquear \"Archivo Premium\", se pueden reclamar recompensas adicionales al completar las tareas. \n4. Atención: el \"Archivo Premium\" desbloqueado en este evento solo es válido durante este evento. Se recomienda a los Guardianes del Secreto que consuman de manera razonable."
  },
  Activity_123322_BannerText = {
    Text = "¡Evento especial de Crónica Temporal por tiempo limitado!"
  },
  Activity_123323_ActivityName = {
    Text = "Danza frenética de la oveja dorada"
  },
  Activity_123323_ActivityTips = {
    Text = "<Title:Reglas del evento>\n1. Los Guardianes del Secreto que completen las misiones designadas del archivo pueden reclamar recompensas en \"Danza frenética de la oveja dorada\".\n2. \"Danza frenética de la oveja dorada\" finalizará el 26 de enero a las 9:00 (GMT+8).\n3. Después de desbloquear el \"Archivo Premium\", se pueden obtener recompensas adicionales al completar misiones.\n4. Tenga en cuenta: el \"Archivo Premium\" desbloqueado en esta actividad solo será válido durante esta actividad. Por favor, los Guardianes del Secreto consuman de manera razonable."
  },
  Activity_123323_BannerText = {
    Text = "¡Evento especial de Crónica Temporal por tiempo limitado!"
  },
  Activity_124049_ActivityName = {
    Text = "Cerebro Corrupto"
  },
  Activity_124049_ActivityTips = {
    Text = "<Title:Reglas del evento>\n·Durante el evento \"Cerebro corrupto\", los guardianes pueden usar equipos predefinidos del sistema que incluyen \"Fusión · Dor\" para experimentar niveles designados sin límite. \n·Durante la experiencia del nivel del evento, no se puede ajustar el Despertado en la formación. \n<Title:Recompensas del evento>\n·Después de completar el desafío del nivel por primera vez, se puede reclamar la recompensa de prueba en la interfaz del evento."
  },
  Activity_124050_ActivityName = {
    Text = "El Apóstol del Mar"
  },
  Activity_124050_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"El Apóstol del Mar\", los Guardianes pueden usar equipos predefinidos del sistema que incluyen a Miryam para experimentar los niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se permiten ajustes a los Cuerpos Despertados en la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío del nivel por primera vez, los jugadores pueden reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_124052_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_124053_ActivityName = {
    Text = "La Reina de Espinas"
  },
  Activity_124053_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"La Reina de Espinas\", los Guardianes pueden usar equipos predefinidos del sistema que incluyen a Wanda para experimentar los niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se permiten ajustes a los Cuerpos Despertados en la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío del nivel por primera vez, los jugadores pueden reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_124800_ActivityName = {Text = "Mi turno"},
  Activity_124801_ActivityName = {
    Text = "Inversión de fase"
  },
  Activity_124801_ActivityPlot = {
    Text = "\"¡Quiero que todos jueguen a la Carta de Cartas Wanxiang!\"\nUn visitante de otro espacio-temporal entró en el espacio de Fase de Duelo debido a un accidente, transformándolo en algo muy diferente a su forma original.\nPara revertir el espacio nuevamente, los Guardianes del Secreto de diferentes espacios-temporales deben decidir quién es el más fuerte y desafiar a este visitante."
  },
  Activity_124801_ActivityTips = {
    Text = "<Title:Resumen del evento>\n1. Durante el evento, los Gardianes del secreto pueden participar en \"Fase de Duelo\" para completar logros en \"Recompensas de Logro\" y reclamar \"Bellota mágica\".\n2. La \"Bellota mágica\" se puede usar para reclamar abundantes recompensas en \"Maravillas de la ronda\", incluido el avatar exclusivo del evento \"Mi turno: Carta deCartas Wanxiang\", 10 emoticonos exclusivos del evento, así como \"Sueño fragmentado\", \"Sueños Residuales de las Estrellas\" y más.\n3. ¡Durante el evento, \"Conexión multidimensional: Mi turno\" estará disponible de forma gratuita!\n4. Durante el evento, a los Gardianes del secreto que hayan pasado \"Conexión multidimensional: Mi turno: Invitado de otro mundo\" se les sustituirá temporalmente el fondo de batalla de \"Fase de Duelo\" por \"Mi turno: Paisaje mental\".\n\n<Title: Recompensas de Logro>\n1. \"Recompensas de Logro\" incluye \"Prueba arcana\", \"Prueba de honor\" y \"Prueba del umbral\". Los Gardianes del secreto pueden completar objetivos de logros para reclamar \"Bellota mágica\".\n2. En los logros de \"Prueba arcana\", cada 3 Despertados enemigos derrotados otorgan 10 \"Bellota mágica\", hasta 50 veces. Cada 6 Exaltar desatados otorgan 10 \"Bellota mágica\", hasta 50 veces. Cada 20 cartas jugadas otorgan 10 \"Bellota mágica\", hasta 50 veces.\n3. Los Despertados, Ruedas del destino y Posses desbloqueados temporalmente mediante Tema principal contarán normalmente para el recuento de victorias y el recuento de cartas jugadas.\n\n<Title: Maravillas de la ronda>\n1. Los Gardianes del secreto pueden acumular \"Bellota mágica\" para reclamar las recompensas correspondientes. ¡Acumular 3600 \"Bellota mágica\" desbloquea todas las recompensas principales, y acumular 6000 \"Bellota mágica\" desbloquea todas las recompensas!\n2. Pasar \"Mi turno: Invitado de otro mundo\" desbloquea recompensas por acumular 100–900 \"Bellota mágica\", y pasar \"Mi turno: El momento de reversión de todo\" desbloquea recompensas por acumular 1000–6000 \"Bellota mágica\".\n\n<Title: Conexión multidimensional>\n1. Durante el evento, \"Conexión multidimensional: Mi turno\" estará disponible de forma gratuita.\n2. Tras finalizar el evento, se conservará el progreso de investigación de \"Conexión multidimensional: Mi turno\". Si no se desbloqueó \"Conexión multidimensional: Mi turno\" durante el evento, aún se puede desbloquear tras finalizar el evento gastando \"Punto de partida real\" *3.\n3. Independientemente de si es durante el periodo del evento o no, pasar \"Conexión multidimensional: Mi turno\" recompensará con \"Posse: La puerta de la taberna\".\n\n<Title:Duración del evento>\nEste evento solo está disponible del 16 de marzo a las 9:00 al 30 de marzo a las 9:00 (GMT+8). El evento finaliza después del 30 de marzo a las 9:00 (GMT+8). Gardianes del secreto, recuerden reclamar sus recompensas en \"Maravillas de la ronda\""
  },
  Activity_124801_BannerText = {
    Text = "¡Evento por tiempo limitado ya disponible!"
  },
  Activity_124801_UnlockConditionExplanation = {
    Text = "Completar \"Operación\" 3-2 · Normal Desbloqueado"
  },
  Activity_124834_ActivityName = {
    Text = "En nombre de la niebla"
  },
  Activity_124834_ActivityPlot = {
    Text = "Víspera del olvido × Secuencia de niebla\nInvitación especial de colaboración\n\n\"Mouchette, el grupo de investigación... oh no, ya no soy la vanguardia del grupo de investigación. Así que, permítanme reintroducirme—me llamo Mouchette, solo una chica encantadora~\""
  },
  Activity_124834_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"En nombre de la niebla\", al completar Capítulo Olvidado Cap. 1 \"Secretos del Este\", ¡puedes obtener gratis el nuevo Despertado SSR limitado \"Mouchette\"!\nCuando obtengas el mismo Despertado SSR de la 2ª a la 16ª vez, cada vez se convertirá en 1 fragmento correspondiente del Despertado y 50 sedimentos fundamentales; a partir de la 17ª vez y en adelante, el Despertado SSR limitado se convertirá en 2 Fragmentos de núcleo espiritual esencial, 6 Fragmentos de núcleo espiritual y 250 sedimentos fundamentales."
  },
  Activity_124834_BannerText = {
    Text = "Cuerpo Despertado limitado gratuito"
  },
  Activity_124981_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_124982_ActivityName = {
    Text = "Paciente esquizofrénico·Caos"
  },
  Activity_124982_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"Paciente Disociativo: Caos\", los Guardianes pueden usar equipos preestablecidos del sistema que contienen a \"24\" para experimentar niveles designados de forma ilimitada.\nAl jugar los niveles del evento, no se pueden realizar ajustes del Cuerpo Despertado en la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío de nivel por primera vez, puedes reclamar recompensas de demostración en la interfaz del evento."
  },
  Activity_124983_ActivityName = {
    Text = "Paciente esquizofrénico · Carne y sangre"
  },
  Activity_124983_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"Paciente esquizofrénico · Carne y sangre\", los Guardianes pueden usar equipos predefinidos del sistema que incluyen a \"24\" para experimentar los niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se permiten ajustes a los Cuerpos Despertados en la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío del nivel por primera vez, los jugadores pueden reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_124984_ActivityName = {
    Text = "Poema Anónimo"
  },
  Activity_124984_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"Poema Anónimo\", los Guardianes pueden usar equipos predefinidos del sistema que incluyen a Horla para experimentar los niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se permiten ajustes a los Cuerpos Despertados en la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío del nivel por primera vez, los jugadores pueden reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_124985_ActivityName = {
    Text = "Paciente esquizofrénico·mar profundo"
  },
  Activity_124985_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"Paciente esquizofrénico·mar profundo\", los Guardianes pueden usar equipos predefinidos del sistema que incluyen a \"24\" para experimentar los niveles designados de forma ilimitada.\nAl jugar los niveles del evento, no se pueden realizar ajustes a los Cuerpos Despertados en la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío del nivel por primera vez, puedes reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_124986_ActivityName = {
    Text = "Paciente esquizofrénico·Ultra"
  },
  Activity_124986_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"Paciente esquizofrénico·Ultra\", los Guardianes pueden usar equipos predefinidos del sistema que incluyen a \"24\" para experimentar los niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se permiten ajustes a los Cuerpos Despertados en la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío del nivel por primera vez, los jugadores pueden reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_124987_ActivityName = {
    Text = "Sanación múltiple · Réplica"
  },
  Activity_124987_ActivityPlot = {
    Text = "Hysteria, también conocida como histeria.\nEn su época, era sinónimo de muerte.\n\nAfortunadamente, los científicos e investigadores de mitag están igualmente locos: están decididos a resolver este problema"
  },
  Activity_124987_ActivityStageEndContent = {
    Text = "Evento finalizado, solo disponible \"Análisis de personalidad\""
  },
  Activity_124987_ActivityTips = {
    Text = "<Title:Introducción a la actividad>\n1. Durante el evento, los guardianes pueden recolectar la moneda del evento \"Puzle de Memoria\" a través de los modos de juego limitados \"Código de Memoria\", \"Acumulación Frenética\" y \"Recompensa de logro\". \"Puzle de Memoria\" se puede utilizar para comprar artículos en \"Análisis de personalidad\", incluyendo el SR limitado de la rueda del destino \"Voluntad del Pez Plateado\", Núcleo de Lumen, Núcleo Puro, etc. \n2. Durante el evento, \"Registro de la fuerza especial: Fisión Tranquila\" se desbloqueará de forma gratuita por tiempo limitado, y completar los logros del evento también otorgará un ícono exclusivo del evento \"Por la Llave de Plata: \"24\"\"!\n\n<Title:Tiempo de la actividad>\n1. Del 23 de febrero a las 9:00 al 9 de marzo a las 9:00 (GMT+8), todos los modos de juego están disponibles. \n2. Del 9 de marzo a las 9:00 al 16 de marzo a las 9:00 (GMT+8), solo se puede participar en \"Análisis de personalidad\" y recompensas de logro. \n\n<Title:Código de Memoria>\n1. \"Código de Memoria\" consta de 5 niveles, que se desbloquean automáticamente uno cada 2 días. \n2. Cada desafío consumirá 120 puntos de morfina, y el éxito del desafío otorgará moneda del evento. \n3. Después de completar un nivel, se desbloqueará la función de \"Reproducción\" de ese nivel. Tenga en cuenta: al usar la función de \"Reproducción\", no se obtendrá tasa de sincronización. \n4. Se puede usar la ayuda de la asociación de antiguos alumnos y \"Resonancia: Síndrome Disociativo\" para facilitar el paso de los niveles. \n\n<Title:Bonificación de racionalidad>\n1. Los guardianes que posean un Cuerpo Despertado específico o rueda del destino (no se requiere en el campo de batalla) pueden hacer que la recompensa de \"Puzle de Memoria\" en los niveles de \"Código de Memoria\" obtenga una bonificación adicional de caída, las bonificaciones específicas son las siguientes: \n· Cuerpo Despertado \"24\": Despertar Espiritual 0/1/2/3 y más, bonificación del 20%/30%/40%/50%. \n· Rueda del destino SSR \"Restitución de la forma alterada\": Posición superpuesta 0/1/2/3 y más, bonificación del 20%/30%/40%/50%. \n· Rueda del destino SR \"Voluntad del Pez Plateado\": Posición superpuesta 0/1/2/3 y más, bonificación del 20%/30%/40%/50%. \n2. La \"bonificación de racionalidad\" de diferentes Cuerpos Despertados o ruedas del destino se calcula de forma acumulativa. \n3. De manera especial, la recompensa del primer desafío en dificultad locura no se verá afectada por la \"bonificación de racionalidad\". \n\n<Title:Resonancia: Síndrome Disociativo>\n1. Los guardianes pueden obtener \"Corazón dividido\" completando logros de la actividad. \n2. Consumir \"Corazón dividido\" y activar \"Resonancia: Síndrome Disociativo\" otorgará las siguientes bonificaciones: \n(1) Haciendo que los guardianes sean más fuertes en los modos de juego \"Código de Memoria\" y \"Registro de la fuerza especial: Fisión Tranquila\", facilitando los desafíos. \n(2) Aumentar las recompensas obtenidas después de completar el desafío de \"Código de Memoria\". \n(3) Activar el modo de juego \"Acumulación Frenética\". \n\n<Title:Acumulación Frenética>\n1. Después de activar la resonancia \"Diagnóstico: Fisura de personalidad\", se obtendrán automáticamente 60 \"Puzzle de Memoria α\" cada hora, con un almacenamiento máximo de 25 horas. \n2. Después de activar la resonancia \"Conocimiento armonizado\", se obtendrán automáticamente 30 \"Puzzle de Memoria β\" cada hora, con un almacenamiento máximo de 25 horas. \n\n<Title:Registro de la fuerza especial>\n1. Durante el evento, \"Registro de la fuerza especial: Fisión Tranquila\" se desbloqueará de forma gratuita. \n2. Al finalizar el evento, el progreso de la investigación de \"Registro de la fuerza especial: Fisión Tranquila\" se conservará, y completar eventos de investigación que no se hayan completado durante el evento otorgará recompensas de investigación consistentes con las del evento. Si \"Registro de la fuerza especial: Fisión Tranquila\" no se desbloqueó durante el evento, aún se puede consumir \"Punto de partida real\" *7 para desbloquearlo después de que finalice el evento. \n3. Independientemente de si es durante el evento o no, al completar \"Registro de la fuerza especial: Fisión Tranquila\" se puede obtener \"Posse: Toda ella\". \n\n<Title:Compensación de réplica>\n1. Los guardianes que ya hayan desbloqueado \"Registro de la fuerza especial: Fisión Tranquila\" recibirán una compensación de \"Puzzle de Memoria α\" *700 al desbloquearlo nuevamente durante este evento de réplica. \n2. Los guardianes que ya hayan obtenido el ícono exclusivo del evento \"Por la Llave de Plata: \"24\"\" recibirán automáticamente \"Invitación del Ser Inmaterial\" *1 al obtenerlo nuevamente. \n3. Los guardianes que ya hayan obtenido el material de activación de resonancia \"Corazón dividido\" recibirán automáticamente \"Rosa Dorada\" *5000 por cada \"Corazón dividido\" adicional que obtengan. \n"
  },
  Activity_124987_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_124988_ActivityName = {
    Text = "La Segadora de Almas"
  },
  Activity_124988_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"La Segadora de Almas\", los Guardianes pueden usar equipos preestablecidos del sistema que incluyen a Helot: Catena para experimentar niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se permiten ajustes de los Cuerpos Despertados en la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío de nivel por primera vez, los jugadores pueden reclamar recompensas de demostración en la interfaz del evento."
  },
  Activity_125364_ActivityName = {
    Text = "Noticias antiguas de la ciudad marítima"
  },
  Activity_125364_ActivityPlot = {
    Text = "Poder, lujuria, y la intoxicación de la riqueza; sobre el altar donde yacen los cadáveres en la profunda mansión, el antiguo ser abre lentamente los ojos. \n Ah, pero esta no es una historia aterradora; Él \"te ama\", y \"te protegerá\" para siempre... Él desea darte todo lo \"mejor\"."
  },
  Activity_125364_ActivityStageEndContent = {
    Text = "Evento finalizado, actualmente solo puedes participar en \"La mansión abandonada\""
  },
  Activity_125364_ActivityTips = {
    Text = "<Title:Resumen del evento>\n1. Durante el evento, los Guardianes del secreto pueden recolectar la moneda del evento \"Dulce de pera\" a través del modo de juego por tiempo limitado \"Ninguna forma de la Diosa Misteriosa\" y las \"Recompensas de logros\". \"Dulce de pera\" se puede canjear por recompensas en \"La mansión abandonada\", incluyendo la Rueda del destino SR exclusiva del evento \"Cebo de magnolia\", Núcleo de Lumen, Núcleo Puro, Fragmentos de Piedra Sabia, Cristal de Mimesis y más.\n\n<Title:Ninguna forma de la Diosa Misteriosa>\n1. \"Ninguna forma de la Diosa Misteriosa\" consta de 9 fases de materiales en las que se puede combatir directamente sin explorar, abriéndose una fase cada día.\n2. Cada desafío consumirá 120 de Morfina, y los desafíos superados otorgarán materiales de cultivo y la moneda del evento.\n3. Tras superar una fase, se desbloqueará la función \"Reproducir\" para esa fase. Ten en cuenta que: Usar la función \"Reproducir\" no otorgará Tasa de sincronización.\n4. Puedes usar el Apoyo de Exalumnos para ayudarte a superar las fases más fácilmente.\n\n<Title:Bonificaciones del evento>\n1. Los Guardianes del secreto que posean Despertados o Ruedas del destino específicos (no es necesario desplegarlos) pueden obtener bonificaciones de obtención adicionales de \"Dulce de pera\" en las tareas de fase de \"Ninguna forma de la Diosa Misteriosa\" (incluyendo Reproducir). Las bonificaciones específicas son las siguientes: \n Despertado \"Xu\": Despertar Espiritual 0/1/2/3 y superior, bonificación del 20%/30%/40%/50%\n Rueda del destino SSR \"Fruncir el ceño en vano\": Posición superpuesta 0/1/2/3 y superior, bonificación del 20%/30%/40%/50%\n Rueda del destino SR \"Cebo de magnolia\": Posición superpuesta 0/1/2/3 y superior, bonificación del 20%/30%/40%/50%\n2. Las \"Bonificaciones del evento\" de diferentes Despertados o Ruedas del destino se calcularán de manera acumulativa.\n3. En particular, las recompensas del desafío por primera superación en dificultad locura no se verán afectadas por las bonificaciones mencionadas. \n\n<Title:La mansión abandonada>\n1. Cada \"Ofrenda\" consumirá 750 de \"Dulce de pera\" y otorgará al azar cinco recompensas de objetos de \"La mansión abandonada\". \n2. Las recompensas de objetos de \"La mansión abandonada\" se dividen en \"Objeto especial\" y \"Objeto normal\". Al reiniciar, la cantidad restante de recompensas de objetos especiales puede restablecerse al límite, con las siguientes reglas específicas: \n(1) Durante los primeros 5 reinicios: Cuando no quede ningún \"Objeto especial\", los Guardianes del secreto pueden elegir reiniciar, lo que restablecerá al límite las cantidades restantes de \"Objeto especial\" y \"Objeto normal\"; los Guardianes del secreto también pueden optar por continuar canjeando, y cuando no quede ningún \"Objeto normal\", se deberá realizar un reinicio para continuar canjeando. \n(2) A partir del 6.º reinicio: Solo se podrá realizar un reinicio cuando no quede ningún \"Objeto normal\", y dicho reinicio restablecerá al límite la cantidad restante de \"Objeto normal\", mientras que \"Objeto especial\" ya no se reiniciará. \n\n<Title:Inmersión en la conciencia>\n1. Durante el evento, \"Charla nocturna bajo el abanico\" se podrá desbloquear de forma gratuita.\n2. Tras finalizar el evento, se conservará el progreso de la investigación de \"Charla nocturna bajo el abanico\". Completar cualquier evento de investigación que no se haya terminado durante el evento seguirá otorgando las mismas recompensas de investigación que durante el evento. Si no se desbloqueó \"Charla nocturna bajo el abanico\" durante el evento, aún se podrá desbloquear después consumiendo 3 \"Punto de partida real\".\n3. Sin importar si fue durante el evento o no, superar \"Inmersión en la conciencia: Charla nocturna bajo el abanico\" te otorgará el \"Posse: Recuerdos de una casa antigua\".\n\n<Title:Duración del evento>\n1. Del 26 de enero a las 9:00 al 9 de febrero a las 9:00 (GMT+8), todo el contenido del resumen del evento estará disponible para participar. \n2. Del 9 de febrero a las 9:00 al 16 de febrero a las 9:00 (GMT+8), solo permanecerán disponibles \"La mansión abandonada\" y las \"Recompensas de logros\"; el resto del contenido habrá finalizado y no se podrá participar en él. \n3. Después del 16 de febrero a las 9:00 (GMT+8), cualquier \"Dulce de pera\" que no haya sido canjeado se convertirá a una tasa de 40 \"Rosa Dorada\". Por favor, revisa tu buzón para reclamarlos a tiempo."
  },
  Activity_125364_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_125366_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_125366_ActivityPlot = {
    Text = "Después de la compra, \"Xu\" se puede activar\n<BlueQuality: Desarrollo de la personalidad +4, desbloquear sobreexaltar>"
  },
  Activity_125367_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_125368_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_125368_ActivityPlot = {
    Text = "Después de la compra, \"Xu\" se puede activar<BlueQuality:Despertar Espiritual 3>"
  },
  Activity_126275_ActivityName = {
    Text = "Tejedor autoencadenado"
  },
  Activity_126275_ActivityPlot = {
    Text = "La rueda gira suavemente, hilando a través de los eones sin cesar. Danza a lo largo de los filamentos plateados, oh Gran Tejedora. Pues el destino es el escenario del que nunca podrás huir.\nJueza. Redentora. Señora. Cautiva...\nDesde el momento en que pisaste estas tablas, el papel que habías de Jugar ya no fue tuyo para elegir."
  },
  Activity_126275_ActivityStageEndContent = {
    Text = "El evento ha terminado. Actualmente, solo la \"Tienda de regalos del teatro\" está disponible."
  },
  Activity_126275_ActivityTips = {
    Text = "<Title:Descripción del evento>\nDurante el evento, el Guardián puede recolectar la moneda del evento \"Boleto de asiento de terciopelo\" a través de las mecánicas limitadas \"El escenario de los títeres\" y \"Recompensa de logro\". El \"Boleto de asiento de terciopelo\" se puede canjear en la \"Tienda de regalos del teatro\" por recompensas, incluyendo la rueda del destino SR limitada del evento \"Rota Fortunae\", Núcleo de Vacío, Núcleo Puro, Fragmentos de Piedra Sabia, Cristal de Mimesis, entre otros. \n\n<Title:El escenario de los títeres>\n1. \"El escenario de los títeres\" incluye 5 niveles, uno se abre cada 2 días. \n2. Cada desafío consumirá \"Morfina\" × 120, y al completar el desafío se obtendrán materiales de crianza y moneda del evento. \n3. Después de completar un nivel, se desbloqueará la función de \"Reproducir\" de ese nivel. Por favor, ten en cuenta: al usar la función de \"Reproducir\", no se obtendrá tasa de sincronización. \n4. Se puede usar asistencia en batalla de la asociación de exalumnos para ayudarte a completar los niveles más fácilmente. \n\n<Title:Aumento del evento>\n1. Si el Guardián tiene un Cuerpo Despertado o Rueda del destino específicos (no se requiere en el equipo), puede hacer que la recompensa de la misión del nivel \"El escenario de los títeres\" obtenga un aumento adicional en la caída del \"Boleto de asiento de terciopelo\" (incluyendo reproducir), los detalles del aumento son los siguientes: \n· Cuerpo Despertado \"Aracne\": Despertar Espiritual 0/1/2/3 y más, aumento del 20%/30%/40%/50%\n· Rueda del destino SSR \"Tejido Eterno\": Posición superpuesta 0/1/2/3 y más, aumento del 20%/30%/40%/50%\n· Rueda del destino SR \"Rota Fortunae\": Posición superpuesta 0/1/2/3 y más, aumento del 20%/30%/40%/50%\n2. Los \"aumentos de actividad\" de diferentes Cuerpos Despertados o Ruedas del destino se calculan de manera acumulativa. \n3. Especialmente, las recompensas del primer desafío en dificultad locura no se verán afectadas por los aumentos mencionados anteriormente. \n\n<Title:Tienda de regalos del teatro>\n1. Cada \"Intercambio de regalos\" consumirá 750 \"Boletos de asiento de terciopelo\", y se obtendrán aleatoriamente cinco recompensas de la \"Tienda de regalos del teatro\". \n2. Las recompensas de la \"Tienda de regalos del teatro\" se dividen en dos tipos: \"Objeto especial\" y \"Objeto normal\", al reiniciar puedes restablecer la cantidad restante de recompensas de objeto especial al límite, las reglas específicas son: \n(1) Primeras 5 reinicios: cuando no haya cantidad restante de \"objeto especial\", el Guardián puede elegir reiniciar, al reiniciar se restablecerán las cantidades restantes de \"objeto especial\" y \"objeto normal\" al límite; también puede optar por continuar intercambiando, cuando no haya cantidad restante de \"objeto normal\", se deberá reiniciar para continuar intercambiando. \n(2) A partir del 6º reinicio: solo se puede reiniciar cuando no haya cantidad restante de \"objeto normal\", el reinicio restablecerá la cantidad restante de \"objeto normal\" al límite, \"objeto especial\" no se reiniciará. \n\n<Title:Tiempo del evento>\n1. 20 de abril 9:00 – 18 de mayo 9:00 (GMT+8), todo el contenido del evento es participable. \n2. 18 de mayo 9:00 – 25 de mayo 9:00 (GMT+8), solo se mantendrán la \"Tienda de regalos del teatro\" y \"Recompensa de logro\". \n3. Después del 25 de mayo 9:00 (GMT+8), los \"Boletos de asiento de terciopelo\" no canjeados restantes se reciclarán a razón de cada canje de \"Rosa Dorada\" × 40, por favor, el Guardián preste atención a su correo."
  },
  Activity_126275_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_126365_ActivityName = {
    Text = "Crónica predestinada"
  },
  Activity_126365_ActivityTips = {
    Text = "Reglas del evento:\n1. Los Guardianes del secreto que completen las misiones designadas en los Archivos del Destino pueden reclamar recompensas.\n2. Las misiones están agrupadas, y un grupo se desbloquea diariamente después del inicio del evento.\n3. Después de desbloquear el Archivo de Peregrinación, se pueden reclamar recompensas adicionales al completar misiones.\n4. Tenga en cuenta: el Archivo Premium desbloqueado solo es válido durante este evento de Crónicas."
  },
  Activity_126366_ActivityName = {
    Text = "Ofrenda Conmemorativa de la Travesía · Capítulo de las Estrellas V"
  },
  Activity_126366_ActivityPlot = {
    Text = "Un recuerdo sellado y archivado, un viaje registrado hacia el pasado. En los momentos de remembranza, no olvides ofrecer tu reverente Visitar."
  },
  Activity_126492_ActivityName = {
    Text = "Antología de los antiguos países"
  },
  Activity_126492_ActivityTips = {
    Text = "<Title:Antología de los antiguos países>\n·Esta Crónica incluye 8 paquetes; el primer paquete se puede reclamar de forma gratuita.\n·Después de comprar la \"Antología de los antiguos países\", podrás reclamar inmediatamente el segundo paquete y desbloquear los paquetes 3 a 8 después de periodos de espera específicos.\n·Reclama hasta \"Plata\" *20,000, \"Núcleo de Lumen\" *30, \"modelo de bucle\", \"Horizonte de Prototipo\" y más. Si compras antes del 26 de enero a las 9:00, también recibirás el avatar exclusivo \"La verdadera forma del abanico\" y \"Invitación del Ser Inmaterial\" *10.\n·Las compras realizadas después de esa fecha no incluirán estas recompensas exclusivas por tiempo limitado. Después de la compra, la duración de la crónica se convierte en permanente y solo se cerrará al día siguiente de haber reclamado todos los paquetes.\n·La \"Antología de los antiguos países\" está disponible por tiempo limitado; por favor, completa tu compra antes del 23 de febrero a las 9:00."
  },
  Activity_126492_BannerText = {
    Text = "¡Evento especial de Crónica Temporal por tiempo limitado!"
  },
  Activity_129488_ActivityName = {
    Text = "Tren de placer acelerado"
  },
  Activity_129488_ActivityPlot = {
    Text = "En el tren, ruidos molestos y gruñidos salían constantemente de la suite. \n \"¡Salvador, se necesita apoyo en el tercer vagón!\" \n \"¡Wanda, manda a los enemigos que controlas hacia la parte trasera del tren, ya te están alcanzando!\" \n \"¡Ryker! ¡No coquetees más! ¡Apresúrate y ahuyenta a los tipos fuera de mi ventana!\" \n Mientras te encontrabas en un lío en el lujoso vagón, no te diste cuenta de que una pequeña figura ya se había colado sigilosamente en tu bolsillo. \n \"Hehe, así es como se pone interesante.\" \n \"He capturado unas buenas imágenes~ así que ahora— ¡es hora de que el pequeño 'N' entre en acción~!\""
  },
  Activity_129488_ActivityTips = {
    Text = "<Title:Introducción a la actividad>\nDurante el evento, los guardianes pueden obtener recompensas exclusivas a través de \"Marca de trayectoria larga\". Después de que finalice el evento, estas recompensas limitadas ya no estarán disponibles, por lo que se recomienda reclamarlas a tiempo.\nParticipar otorga compensaciones de nivel para tu equipo: los Despertados con nivel inferior a 60, nivel de habilidad inferior a 5, nivel de Presagio de Locura inferior a 6 o nivel de Afinidad Espiritual inferior a 5 serán compensados hasta estos mínimos. Los guardianes con nivel inferior a 60 también serán compensados hasta nivel 60 durante este desafío.\n\n<Title:Registro de la fuerza especial>\nDurante el evento, \"Registro de la fuerza especial: El tren hacia el Festival de la Oración por la Prosperidad\" estará disponible de forma gratuita.\nEl progreso se mantendrá después de que finalice el evento. Si no se desbloquea durante el periodo del evento, \"El tren hacia el Festival de la Oración por la Prosperidad\" aún se podrá desbloquear consumiendo \"Punto de partida real\"*7.\nCompletar \"El tren hacia el Festival de la Oración por la Prosperidad\" otorgará \"Posse: fuegos artificiales de fin de año\", independientemente del momento del evento.\n<Title:Tren de placer acelerado>\nUn desafío permanente basado en las reglas del \"Capítulo de las Estrellas\". ¡Enfrenta a varios jefes de investigación a través de encuentros dinámicos y aleatorios!\nEl límite de posesión de reliquias se amplía, permitiendo tener hasta 36 reliquias simultáneamente.\nLos guardianes ahora pueden poseer y potenciar poderosos efectos de \"Resonancia\" de 3 acciones de investigación diferentes a la vez.\nCada vez que se use el Cuerpo de Gnosis de Emergencia, se obtendrá un 20% menos de Puntos VIP en este desafío; planifica tus estrategias tácticas con precaución adicional.\nSe permite salir a mitad de camino para guardar el progreso, pero el estado del equipo no se sincronizará con mejoras externas. El progreso se conserva durante 7 días después de la última sesión; si no se reanuda dentro de este periodo, la partida se considerará abandonada.\n\n<Title:Lista VIP>\n1. Durante el periodo del evento, los registros en la \"Lista VIP\" se mantendrán, y se reiniciarán según el ciclo de la Actividad de la Academia después de que finalice el evento.\n2. La \"Lista VIP\" registrará a los guardianes que hayan tenido un excelente desempeño en los desafíos. Los guardianes que desafíen una vez durante cada periodo de Actividad de la Academia y obtengan exitosamente \"Puntos VIP\" serán incluidos en la \"Lista VIP\".\n3. La clasificación en la \"Lista VIP\" se basará en el máximo de \"Puntos VIP\" obtenidos en un solo desafío y el mínimo de \"Turnos\" utilizados. Se pueden realizar nuevos desafíos para mejorar la clasificación.\n\n<Title:Duración del evento>\n1. Del 9 de febrero a las 9:00 al 9 de marzo a las 9:00 (GMT+8), todos los contenidos del evento están disponibles para participar.\n2. Después del 9 de marzo a las 9:00 (GMT+8), el evento será archivado en \"Eco de la memoria\", y las recompensas en \"Marca de trayectoria larga\" ya no podrán ser reclamadas."
  },
  Activity_129488_BannerText = {
    Text = "¡Evento de juego especial completamente nuevo!"
  },
  Activity_129508_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_129509_ActivityName = {
    Text = "Pluma de buena fortuna del inicio del año"
  },
  Activity_129509_ActivityTips = {
    Text = "Reglas del evento:\n1. Los Guardián que inicien sesión diariamente pueden reclamar recompensas del día en \"Fragmentos de luz de principios de año\".\n2. Las recompensas se desbloquearán según el número de días acumulados de inicio de sesión y se restablecerán a las 9:00 (GMT+8) cada día."
  },
  Activity_129509_BannerText = {
    Text = "Iniciar sesión para recibir Núcleos de Plata y muchas recompensas"
  },
  Activity_129705_ActivityName = {
    Text = "Señor de la Explosión Ardiente"
  },
  Activity_129705_ActivityTips = {
    Text = "<Title:Reglas del evento>\n· Durante el evento \"Señor de la Explosión Ardiente\", los guardianes pueden usar equipos predefinidos que incluyen a Katie Gula para experimentar niveles específicos sin límite. \n· Al experimentar los niveles del evento, no se puede ajustar el Despertado en la formación. \n<Title:Recompensas del evento>\n· Después de completar el desafío del nivel por primera vez, se puede reclamar una recompensa de prueba en la interfaz del evento."
  },
  Activity_129706_ActivityName = {
    Text = "Obispo de Misericordia"
  },
  Activity_129706_ActivityTips = {
    Text = "<Title:Reglas del evento>\n Durante el evento \"Obispo de Misericordia\", los Guardianes pueden usar la formación preestablecida del sistema que incluye a Salvador para experimentar niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se puede ajustar el Cuerpo Despertado en la formación. \n<Title:Recompensas del evento>\n Tras completar el desafío de nivel por primera vez, puedes reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_130174_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_130175_ActivityName = {
    Text = "renacimiento al revés"
  },
  Activity_130175_ActivityPlot = {
    Text = "El mundo es demasiado solitario, el mundo es demasiado desolado. Por favor escucha, por favor sé testigo.\nLa carne que grita espera a través del largo silencio, esperando que los dientes de león florezcan en el desierto.\nEntonces se llenará de amor radiante, y se le concederá un nuevo nacido sanado una vez más."
  },
  Activity_130175_ActivityStageEndContent = {
    Text = "El evento ha Terminado. Actualmente, solo el \"Jardín de Dientes de León\" está disponible."
  },
  Activity_130175_ActivityTips = {
    Text = "<Title:Introducción de la actividad>\n1,Durante la actividad, los Guardianes pueden recolectar las monedas de actividad \"Polvo de Escama Pálida\", \"Polvo de Escama Roja\" y \"Polvo de Escama Brillante\" a través del modo de juego por tiempo limitado \"Notas del cuarto oscuro\" y las \"Recompensas de logro\", y canjear artículos en el \"Jardín de Dientes de León\", incluyendo la Rueda del destino SR de edición limitada \"Cuento de hadas en el barro\", Núcleo de Lumen, Núcleo Puro, entre otros.\n2,Durante la actividad, \"Conexión multidimensional: Semillas olvidadas de amor\" se desbloquea gratis por tiempo limitado. ¡Completar los logros de la actividad también te permitirá obtener el avatar de edición limitada \"Por la Llave de Plata: Saya\"!\n\n<Title:Período de la actividad>\n1,Del 30 de mayo a las 9:00 al 24 de agosto a las 9:00 (GMT+8), todos los modos de juego de la actividad estarán disponibles.\n2,Del 24 de agosto a las 9:00 al 31 de agosto a las 9:00 (GMT+8), solo se podrá participar en el \"Jardín de Dientes de León\" y las recompensas de logro.\n\n<Title:Notas del cuarto oscuro>\n1,\"Notas del cuarto oscuro\" contiene 7 niveles, y se abre automáticamente 1 por día.\n2,Cada desafío consumirá \"Morfina\" × 120; al superar el desafío se obtendrán monedas de actividad.\n3,Tras pasar un nivel, se desbloquea la función \"Repetir\" de dicho nivel. Nota: al usar la función \"Repetir\", no se puede obtener tasa de sincronización.\n4,Puedes usar la Asistencia en batalla de la asociación de exalumnos para ayudarte a pasar los niveles más fácilmente.\n\n<Title: Jardín de Dientes de León>\n1,El \"Jardín de Dientes de León\" cuenta con tres tiendas, con los siguientes horarios de apertura:\n·\"Jardín de Cría\": abre el 30 de mayo a las 9:00.\n·\"Jardín de Crecimiento\": abre el 31 de mayo a las 9:00.\n·\"Jardín en Flor\": abre el 1 de junio a las 9:00.\n2,Cada intercambio consumirá \"Polvo de Escama Pálida\"/\"Polvo de Escama Roja\"/\"Polvo de Escama Brillante\" × 750, y se obtendrán aleatoriamente cinco recompensas de objetos del \"Jardín de Dientes de León\".\n3,Las recompensas de objetos de cada \"Jardín de Dientes de León\" se dividen en \"Objeto especial\" y \"Objeto normal\". Al reiniciar, se puede restablecer la cantidad restante de recompensas de objetos especiales al límite máximo. Las reglas específicas son:\n(1) Primeros 2 reinicios: cuando el \"Objeto especial\" no tenga cantidad restante, el Guardián puede optar por reiniciar; tras el reinicio, la cantidad restante de \"Objeto especial\" y \"Objeto normal\" se restablecerá al límite máximo. También puede optar por continuar intercambiando; cuando el \"Objeto normal\" tampoco tenga cantidad restante, será necesario reiniciar para continuar intercambiando.\n(2) A partir del 3.er reinicio: solo se podrá reiniciar cuando el \"Objeto normal\" no tenga cantidad restante; el reinicio restablecerá la cantidad restante de \"Objeto normal\" al límite máximo, y el \"Objeto especial\" ya no se reiniciará.\n\n<Title:Bonificación de actividad>\n1,Si el Guardián posee ciertos Cuerpos Despertados o Ruedas del destino (no es necesario que estén en combate), los tres tipos de monedas de actividad en las recompensas de misiones de los niveles de \"Notas del cuarto oscuro\" obtendrán una bonificación adicional:\n·Cuerpo Despertado \"Saya\": Despertar Espiritual 0/1/2/3 o más, bonificación del 20%/30%/40%/50%.\n·Rueda del destino SSR \"Que el mundo se convierta en fragancia\": Posición superpuesta 0/1/2/3 o más, bonificación del 20%/30%/40%/50%.\n·Rueda del destino SR \"Cuento de hadas en el barro\": Posición superpuesta 0/1/2/3 o más, bonificación del 20%/30%/40%/50%.\n2,Múltiples \"Bonificaciones de actividad\" pueden acumularse. \n3,Nota: las recompensas del primer desafío superado en dificultad locura no se verán afectadas por la \"Bonificación de actividad\".\n\n<Title:Conexión multidimensional>\n1,Durante la actividad, \"Conexión multidimensional: Semillas olvidadas de amor\" se puede desbloquear gratis.\n2,Tras finalizar la actividad, el progreso de investigación se Retendrá; los eventos de investigación no completados durante la actividad podrán completarse después y seguirán otorgando las recompensas correspondientes. Si no se desbloqueó durante la actividad, aún se podrá desbloquear después consumiendo \"Punto de partida real\" × 3.\n3,Independientemente de si es durante la actividad o no, pasar \"Conexión multidimensional: Semillas olvidadas de amor\" permitirá obtener \"Posse: Dedicado al nuevo mundo\"."
  },
  Activity_130175_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_130176_ActivityName = {
    Text = "Ágape Floreciente"
  },
  Activity_130176_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"Ágape Floreciente,\" los Guardianes pueden usar la Formación preestablecida del sistema que contiene a Saya para experimentar los Niveles designados un número ilimitado de veces.\nAl experimentar los Niveles del evento, los Cuerpos Despertados en la Formación no se pueden ajustar.\n<Title:Recompensas del evento>\nTras completar un desafío de Nivel por primera vez, las recompensas de prueba se pueden reclamar en la interfaz del evento."
  },
  Activity_130408_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_130408_ActivityPlot = {
    Text = "Tras la compra, \"Saya\" puede activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_130409_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_130409_ActivityPlot = {
    Text = [[
Tras la compra, "Saya" puede activar
<BlueQuality:Desarrollo de la personalidad +4, Desbloquear Furia explosiva sobrecargada>]]
  },
  Activity_130921_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_130922_ActivityName = {Text = "Vórtice"},
  Activity_130922_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"remolino\", los Guardianes pueden usar la Formación predefinida del sistema que contiene a Mosk para experimentar los niveles designados un número ilimitado de veces.\nAl experimentar los niveles del evento, los Cuerpos Despertados en la Formación no se pueden ajustar.\n<Title:Recompensas del evento>\nTras completar un desafío de nivel por primera vez, se pueden reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_130923_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_130923_ActivityPlot = {
    Text = [[
Tras la compra, "Mosk" puede activar
<BlueQuality:Desarrollo de la personalidad +4, Desbloquear Furia explosiva sobrecargada>]]
  },
  Activity_130924_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_130924_ActivityPlot = {
    Text = "Tras la compra, \"Mosk\" puede activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_130925_ActivityName = {
    Text = "Llamada de Merskus"
  },
  Activity_130925_ActivityPlot = {
    Text = "En lo profundo del mar, el vórtice está devorando todo. \n El demonio bajo Mersk se abre de par en par, invitando equitativamente a todos los seres que se acercan. \n Gira día tras día, grita una y otra vez, llamando a la persona destinada que inevitablemente llegará. \n Ven, ven, las \"algas\" te entrelazarán, las \"rocas\" te acompañarán, en el fondo oscuro del mar, estás destinado a danzar con la calamidad. \n Y la calamidad también responderá a tu último deseo. \n Bienvenido a casa, el destinado que no pudo elegir."
  },
  Activity_130925_ActivityStageEndContent = {
    Text = "Evento finalizado, actualmente solo puedes participar en \"Tesoro de Mosk\""
  },
  Activity_130925_ActivityTips = {
    Text = "<Title:Resumen del evento>\n1. Durante el evento, los Guardianes del secreto pueden recolectar las monedas del evento \"Caracol marino No. 1\", \"Caracol marino II\" y \"Caracol marino III\" a través del modo por tiempo limitado \"Mosk y el mar\" y \"Logros\". \"Caracol marino No. 1\", \"Caracol marino II\" y \"Caracol marino III\" se pueden usar para comprar objetos en \"El tesoro de Mosk\", incluyendo la Rueda del destino SR exclusiva \"Locura encarcelada\", Núcleo de Lumen, Núcleo Puro y más.\n2. Durante el evento, \"Inmersión en la conciencia: Ya no más la orilla\" se desbloquea temporalmente de forma gratuita. ¡Completa los logros del evento para obtener también el avatar exclusivo \"Por la Llave de Plata: Mosk\"!\n\n<Title:Duración del evento>\n1. Del 9 de marzo a las 9:00 al 6 de abril a las 9:00 (GMT+8): Todos los modos de juego del evento estarán disponibles.\n2. Del 6 de abril a las 9:00 al 13 de abril a las 9:00 (GMT+8): Solo estarán disponibles \"El tesoro de Mosk\" y las recompensas de logros.\n\n<Title:Mosk y el mar>\n1. \"Mosk y el mar\" contiene 7 fases, desbloqueándose 1 fase automáticamente cada día.\n2. Cada desafío consume 120 de Morfina. Superar un desafío otorga monedas del evento.\n3. Tras superar una fase, se desbloqueará la función \"Reproducir\" para esa fase. Ten en cuenta que: No se puede obtener Tasa de sincronización al usar la función \"Reproducir\".\n4. Puedes usar el Apoyo de Exalumnos para ayudarte a superar las fases más fácilmente.\n\n<Title:El tesoro de Mosk>\n1. \"El tesoro de Mosk\" tiene tres tiendas, con los siguientes horarios de apertura:\n\"Cofre número uno\": Se abre a las 9:00 del 9 de marzo.\n\"Cofre dos\": Se abre a las 9:00 del 10 de marzo.\n\"Cofre número tres\": Se abre a las 9:00 del 11 de marzo.\n2. Cada canje consumirá 750 de \"Caracol marino No. 1\"/\"Caracol marino II\"/\"Caracol marino III\" para obtener aleatoriamente cinco recompensas de objetos de \"El tesoro de Mosk\".\n3. Las recompensas de objetos en cada \"El tesoro de Mosk\" se dividen en dos tipos: \"Objeto especial\" y \"Objeto normal\". Durante un reinicio, la cantidad restante de recompensas de Objeto especial puede restablecerse al límite. Las reglas específicas son las siguientes:\n(1) Primeros 2 reinicios: Cuando no quede cantidad restante de \"Objeto especial\", los Guardianes del secreto pueden elegir reiniciar, lo que restablecerá al límite las cantidades restantes tanto de \"Objeto especial\" como de \"Objeto normal\"; o pueden elegir continuar canjeando. Cuando \"Objeto normal\" tampoco tenga cantidad restante, se deberá realizar un reinicio para continuar canjeando.\n(2) A partir del 3.er reinicio: Solo se puede realizar un reinicio cuando no quede cantidad restante de \"Objeto normal\". El reinicio restablecerá al límite la cantidad restante de \"Objeto normal\", mientras que \"Objeto especial\" ya no se reiniciará.\n\n<Title:Bonificación del evento>\n1. Los Guardianes del secreto que posean Despertados o Ruedas del destino específicos (no es necesario desplegarlos) pueden obtener bonificaciones de obtención adicionales de \"Caracol marino No. 1\", \"Caracol marino II\" y \"Caracol marino III\" en las recompensas de misiones de fase de \"El tesoro de Mosk\". Las bonificaciones específicas son las siguientes:\nDespertado \"Mosk\": Despertar Espiritual 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%.\nRueda del destino SSR \"Edén distante\": Posición superpuesta 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%.\nRueda del destino SR \"Locura encarcelada\": Posición superpuesta 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%.\n2. La \"Bonificación del evento\" de diferentes Despertados o Ruedas del destino se calcula de forma acumulativa.\n3. En particular, las recompensas por primera superación de los desafíos en dificultad locura no se ven afectadas por la \"Bonificación del evento\".\n\n<Title:Inmersión en la conciencia>\n1. Durante el evento, \"Inmersión en la conciencia: Ya no más la orilla\" se puede desbloquear de forma gratuita.\n2. Tras finalizar el evento, se conservará el progreso de investigación de \"Inmersión en la conciencia: Ya no más la orilla\". Completar Eventos de investigación que no se hayan terminado durante el evento seguirá otorgando las mismas recompensas de investigación que durante el evento. Si no se desbloqueó \"Inmersión en la conciencia: Ya no más la orilla\" durante el evento, aún se podrá desbloquear tras finalizar el evento consumiendo 3 \"Punto de partida real\".\n3. Independientemente de si es durante el período del evento o no, superar \"Inmersión en la conciencia: Ya no más la orilla\" otorgará \"Posse: Inocencia ahogada\"."
  },
  Activity_130925_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_131090_ActivityName = {
    Text = "Banquete ardiente·Reedición"
  },
  Activity_131090_ActivityPlot = {
    Text = "Isaralu, la ciudad en el lago, supuestamente es el lugar de origen de wanda.\nEsta vez cruzarás la puerta del sueño, llegando a un antiguo grupo de torres llenas de campanas"
  },
  Activity_131090_ActivityStageEndContent = {
    Text = "La actividad ha terminado, actualmente solo puedes participar en \"el cofre del tesoro de wanda\""
  },
  Activity_131090_ActivityTips = {
    Text = "<Title:Resumen del evento>\n1. Durante el evento, los Gardianes del secreto pueden reunir las monedas del evento \"Os Tibia original\", \"Amónito de hojas redondas\" y \"Ruinas Espirales\" a través del modo de juego por tiempo limitado \"Banquete ardiente\" y \"Recompensas de Logro\". Las monedas del evento se pueden usar para comprar objetos en \"La Caja de Tesoros Extraordinarios de Wanda\", incluida la Rueda del destino SR exclusiva \"La mirada de Isarau\", Núcleo de Lumen, Núcleo Puro y más.\n2. Durante el evento, \"Inmersión en la conciencia: Banquete ardiente\" se desbloquea temporalmente de forma gratuita. ¡Completa logros del evento para ganar también el avatar exclusivo \"Por la Llave de Plata: Wanda\"!\n\n<Title:Duración del evento>\n1. Del 23 de marzo a las 9:00 al 20 de abril a las 9:00 (GMT+8): Toda la jugabilidad del evento está disponible.\n2. Del 20 de abril a las 9:00 al 27 de abril a las 9:00 (GMT+8): Solo \"La Caja de Tesoros Extraordinarios de Wanda\" y las Recompensas de Logro están disponibles.\n\n<Title:Ciudad en el lago>\n1. \"Ciudad en el lago\" tiene 7 fases, desbloqueándose automáticamente 1 fase cada día.\n2. Cada desafío consume 120 de Morfina. Completar con éxito un desafío recompensa con monedas del evento.\n3. Tras pasar una fase, se desbloquea la función \"Reproducir\" para esa fase. Ten en cuenta: No se puede obtener Tasa de sincronización al usar la función \"Reproducir\".\n4. Puedes usar el Apoyo de Exalumnos y \"Resonancia: Orden secreto\" para ayudarte a pasar las fases con mayor facilidad.\n\n<Title:Bonificación de tesoro>\n1. Los Gardianes del secreto que posean Despertados o Ruedas del destino específicos (no es necesario desplegarlos) pueden obtener bonificaciones adicionales de obtención de monedas del evento en las recompensas de misión de fase de \"Ciudad en el lago\". Las bonificaciones específicas son las siguientes:\nDespertado \"Wanda\": Despertar Espiritual 0/1/2/3 o superior, bonificación de 20%/30%/40%/50%.\nSSR Rueda del destino \"Edicto de la Reina\": Posición superpuesta 0/1/2/3 o superior, bonificación de 20%/30%/40%/50%.\nSR Rueda del destino \"La mirada de Isarau\": Posición superpuesta 0/1/2/3 o superior, bonificación de 20%/30%/40%/50%.\n2. La \"Bonificación de tesoro\" de diferentes Despertados o Ruedas del destino se calcula de forma acumulativa.\n3. En particular, las recompensas de primera superación de los desafíos de dificultad locura no se ven afectadas por la \"Bonificación de tesoro\".\n\n<Title:Resonancia: Orden secreto>\n1. Los Gardianes del secreto pueden obtener \"Corazón del placer\" completando logros del evento.\n2. Consumir \"Corazón del placer\" para activar \"Resonancia: Orden secreto\" puede hacer que los Gardianes del secreto sean más fuertes en \"Ciudad en el lago\", facilitando los desafíos; también puede otorgar a los Gardianes del secreto monedas del evento adicionales al pasar las fases.\n\n<Title:Inmersión en la conciencia>\n1. Durante el evento, \"Banquete ardiente\" se puede desbloquear gratis.\n2. Tras finalizar el evento, se conservará el progreso de investigación de \"Banquete ardiente\". Completar Eventos de investigación que no se hayan finalizado durante el evento seguirá otorgando las mismas recompensas de investigación que durante el evento. Si no se desbloqueó \"Banquete ardiente\" durante el evento, aún se puede desbloquear tras finalizar el evento consumiendo \"Punto de partida real\" *3.\n3. Independientemente de si es durante el periodo del evento o no, pasar \"Banquete ardiente\" recompensará con \"Posse: Fiesta de la decadencia\".\n\n<Title:Compensación de Actividad Despertar Clon>\n1. Los Gardianes del secreto que hayan desbloqueado previamente \"Inmersión en la conciencia: Banquete ardiente\" recibirán una compensación de \"Os Tibia original\" *300 al desbloquearlo de nuevo durante este evento de Actividad Despertar Clon.\n2. A los Gardianes del secreto que hayan obtenido previamente el avatar exclusivo \"Por la Llave de Plata: Wanda\" se les convertirá automáticamente en 1 \"Invitación del Ser Inmaterial\" al obtenerlo de nuevo.\n3. A los Gardianes del secreto que hayan obtenido previamente el material de activación de Resonancia \"Corazón del placer\", cada \"Corazón del placer\" adicional se les convertirá automáticamente en \"Rosa Dorada\" *5000."
  },
  Activity_131090_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_131091_ActivityName = {
    Text = "Fiesta Ardiente"
  },
  Activity_131370_ActivityName = {
    Text = "Ganador afortunado"
  },
  Activity_131370_ActivityTips = {
    Text = "<Title:Resumen del Evento>\n1. Tras completar las tareas designadas de las Crónicas del Guardián del Secreto, los Guardián pueden reclamar recompensas en \"Ganador afortunado\".\n2. \"Ganador afortunado\" finalizará el 6 de abril a las 9:00.\n3. Desbloquea \"Archivo Premium\" para reclamar recompensas adicionales al completar tareas.\n4. Ten en cuenta: El \"Archivo Premium\" desbloqueado en este evento solo es válido para este evento. Guardián, por favor consume de forma racional."
  },
  Activity_131370_BannerText = {
    Text = "¡Evento especial de Crónica Temporal por tiempo limitado!"
  },
  Activity_131849_ActivityName = {
    Text = "memoria eterna"
  },
  Activity_131849_ActivityTips = {
    Text = "<Title:memoria eterna>\n\nEsta Crónica Temporal contiene 8 paquetes de regalo. El primer paquete de regalo se puede reclamar directamente de forma gratuita, mientras que los paquetes de regalo 2–8 requieren comprar \"memoria eterna\" antes de poder reclamarlos.\n\nTras comprar \"memoria eterna,\" las recompensas del 2.º paquete de regalo se pueden reclamar inmediatamente; los paquetes de regalo posteriores requieren esperar un cierto tiempo antes de poder reclamarlos.\n\nComprar \"memoria eterna\" antes de las 9:00 del 30 de mayo también otorgará recompensas adicionales: ¡avatar exclusivo \"Bon Appetite\" e \"Invitación del Ser Inmaterial\" ×10! Comprar después de las 9:00 del 30 de mayo ya no otorgará las recompensas exclusivas por tiempo limitado.\n\nTen en cuenta: \"memoria eterna\" estará disponible para comprar hasta el 29 de junio, 9:00."
  },
  Activity_131849_BannerText = {
    Text = "¡Evento especial de Crónica Temporal por tiempo limitado!"
  },
  Activity_132331_ActivityName = {
    Text = "La Dama Carmesí"
  },
  Activity_132331_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"La Dama Carmesí\", los Guardianes pueden usar la Formación predefinida del sistema que incluye a \"Sorel\" para experimentar los Niveles designados un número ilimitado de veces.\nAl experimentar los Niveles del evento, los Cuerpos Despertados en la Formación no se pueden ajustar.\n<Title:Recompensas del evento>\nTras completar un desafío de Nivel por primera vez, puedes reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_132332_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_132333_ActivityName = {
    Text = "Resurrección del Rey de los Dioses"
  },
  Activity_132333_ActivityPlot = {
    Text = "En la oración de deseo infinito, Él despierta brevemente de su largo sueño y dirige una mirada real hacia este mundo aburrido.\nEn la vida eterna, esta mirada es muy breve."
  },
  Activity_132333_ActivityStageEndContent = {
    Text = "Evento finalizado, solo disponible \"Conocimiento del abismo marino\""
  },
  Activity_132333_ActivityTips = {
    Text = "<Title:Resumen del evento>\n1. Durante el evento, los Gardianes del secreto pueden reunir las monedas del evento \"Pensamientos cansados\", \"Pensamientos melancólicos\" y \"Pensamientos alegres\" a través del modo de juego por tiempo limitado \"Mirada del Mar Profundo\" y \"Recompensas de Logro\". Las monedas del evento se pueden usar para comprar objetos en \"Abismo del mar de la percepción\", incluida la Rueda del destino SR limitada del evento \"Trono de piedra azul\", Núcleo de Lumen, Núcleo Puro, Fragmentos de Piedra Sabia, Cristal de Mimesis y más.\n2. ¡Durante el evento, completar logros del evento también puede otorgarte el avatar limitado del evento \"Por la Llave de Plata: Tulu\", la Rueda del destino SR limitada del evento \"Trono de piedra azul\", Núcleo de plata y una gran cantidad de monedas del evento!\n\n<Title:Duración del evento>\n1. Del 6 de abril a las 9:00 al 4 de mayo a las 9:00 (GMT+8): Toda la jugabilidad del evento está disponible.\n2. Del 4 de mayo a las 9:00 al 11 de mayo a las 9:00 (GMT+8): Solo \"Abismo del mar de la percepción\" y las Recompensas de Logro están disponibles.\n\n<Title:Mirada del Mar Profundo>\n1. \"Mirada del Mar Profundo\" tiene 5 fases, desbloqueándose automáticamente 1 fase cada 2 días.\n2. Cada intento de desafío consume Morfina × 120. Completar con éxito un desafío otorgará monedas del evento.\n3. Tras pasar una fase, se desbloqueará la función \"Reproducir\" para esa fase. Ten en cuenta: No se puede obtener Tasa de sincronización al usar la función \"Reproducir\".\n4. Puedes usar el Apoyo de Exalumnos para ayudarte a pasar las fases con mayor facilidad.\n\n<Title:Bonificación de contemplación>\n1. Si un Gardian del secreto posee Despertados o Ruedas del destino específicos (no es necesario desplegarlos), la obtención de monedas del evento en las recompensas de misión de fase de \"Mirada del Mar Profundo\" puede recibir bonificaciones adicionales. Las bonificaciones específicas son las siguientes:\n: Despertado \"Tulu\": Despertar Espiritual 0/1/2/3 o superior, bonificación de 20%/30%/40%/50%.\n: Rueda del destino SSR \"Himno al Dios-Rey\": Posición superpuesta 0/1/2/3 o superior, bonificación de 20%/30%/40%/50%.\n: Rueda del destino SR \"Trono de piedra azul\": Posición superpuesta 0/1/2/3 o superior, bonificación de 20%/30%/40%/50%.\n2. La \"Bonificación de contemplación\" de diferentes Despertados o Ruedas del destino se calcula de forma acumulativa.\n3. En particular, las recompensas de primer desafío completado en dificultad locura no se verán afectadas por la \"Bonificación de contemplación\".\n\n<Title: Abismo del mar de la percepción>\n1. \"Abismo del mar de la percepción\" solo está disponible del 6 de abril a las 9:00 al 11 de mayo a las 9:00 (GMT+8).\n2. Tras el 11 de mayo a las 9:00 (GMT+8), cualquier \"Pensamientos cansados\", \"Pensamientos melancólicos\" y \"Pensamientos alegres\" restantes sin canjear se convertirán a una tasa de Rosa Dorada × 40 por cada moneda y se enviarán por correo. Recuerda revisar tu bandeja de entrada.\n\n<Title:Inmersión en la conciencia>\n1. Durante el evento, \"Inmersión en la conciencia: Día de la coronación\" se puede desbloquear gratis.\n2. Tras finalizar el evento, se conservará el progreso de investigación de \"Inmersión en la conciencia: Día de la coronación\". Completar cualquier Evento de investigación no finalizado durante el evento seguirá otorgando las mismas recompensas de investigación que durante el evento. Si \"Inmersión en la conciencia: Día de la coronación\" no se desbloqueó durante el evento, aún se puede desbloquear tras finalizar el evento consumiendo Punto de partida real × 3.\n3. Independientemente de si es durante el periodo del evento o no, pasar \"Inmersión en la conciencia: Día de la coronación\" te recompensará con \"Posse: Bendición de las estrellas\".\n\n<Title:Compensación de Actividad Despertar Clon>\n1. Los Gardianes del secreto que hayan desbloqueado previamente \"Inmersión en la conciencia: Día de la coronación\" recibirán Pensamientos cansados × 300 como compensación al desbloquearlo de nuevo durante este evento de Actividad Despertar Clon.\n2. A los Gardianes del secreto que hayan obtenido previamente el avatar limitado del evento \"Por la Llave de Plata: Tulu\" se les convertirá automáticamente en Invitación del Ser Inmaterial × 1 al obtenerlo de nuevo."
  },
  Activity_132333_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_132334_ActivityName = {
    Text = "El Señor Durmiente"
  },
  Activity_132334_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"El Señor Durmiente\", los Guardianes pueden usar la Formación predefinida del sistema que contiene a \"Tulu\" para experimentar los niveles designados un número ilimitado de veces.\nDurante los niveles de prueba, los Cuerpos Despertados en la Formación no se pueden ajustar.\n<Title:Recompensas del evento>\nTras completar el desafío de nivel por primera vez, se pueden reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_132688_ActivityName = {
    Text = "Cambio de comunicaciones"
  },
  Activity_132688_ActivityTips = {
    Text = "<Title:Introducción a la actividad>\n 1,Después de que el Guardián complete las tareas designadas de la actividad, podrá reclamar el \"Núcleo de Lumen\", el avatar limitado de la actividad \"Winkle·Terminal grande\", \"Erica·Terminal portátil\" y \"Colección de sellos: Guardián\". ¡Además, hay recompensas limitadas de la actividad como el nuevo traje de ilusión de 1 estrella \"Nautila·Eco de rosca\" y \"Helot·Momento de ruptura\"! \n 2,Esta actividad está disponible de forma permanente. Una vez completadas todas las tareas de la actividad y reclamadas todas las recompensas, la actividad finalizará y dejará de mostrarse a partir de las 9:00 del día siguiente (GMT+8).\n 3,Si anteriormente ya completaste las tareas \"Iniciar sesión con un dispositivo PC\" o \"Iniciar sesión con un dispositivo móvil\" en la función de recompensas de inicio de sesión, estas no se contabilizarán como completadas nuevamente aquí."
  },
  Activity_132908_ActivityName = {
    Text = "Texto temporal"
  },
  Activity_132908_ActivityTips = {
    Text = "Reglas del Evento:\n1. Tras completar las misiones designadas de las Crónicas del Guardián del Secreto, los Guardián pueden reclamar recompensas en \"Texto temporal\".\n2. Después de desbloquear \"Archivo Premium\", completar misiones otorgará recompensas adicionales.\n3. El \"Archivo Premium\" de este evento tiene un período de compra limitado. Ya no estará disponible para comprar después de la fecha límite. Por favor, compra a tu discreción antes del 20 de mayo a las 9:00.\n6. Ten en cuenta: El \"Archivo Premium\" desbloqueado en este evento solo es válido para este evento. Por favor, gasta con prudencia."
  },
  Activity_132908_BannerText = {
    Text = "¡Evento especial de Crónica Temporal por tiempo limitado!"
  },
  Activity_132934_ActivityName = {
    Text = "Beso de Gancho de la Sepultura"
  },
  Activity_132934_ActivityTips = {
    Text = "<Title:Introducción>\n·Durante el evento, los Guardianes pueden reclamar las recompensas correspondientes en \"Beso de Gancho de la Sepultura\" tras completar los objetivos designados."
  },
  Activity_132934_BannerText = {
    Text = "¡Recibe gratis la ilusión de ropa!"
  },
  Activity_133271_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_133272_ActivityName = {
    Text = "La Gran Conquista: Actividad Despertar Clon"
  },
  Activity_133272_ActivityPlot = {
    Text = "¡Una era gloriosa tal vez al final perezca, mas la voluntad de los grandes guerreros jamás desaparecerá! \n Las tumbas no pueden enterrarlos, las cadenas no pueden domarlos. \n Cuando surge un nuevo destino, deliciosas carnes asadas los aguardan al final del camino de conquista; los guerreros lanzan su acometida y reclaman como suyo el glorioso botín. \n ¡Cantemos al valor imperecedero, al sagrado imperio! \n ¡Roma! ¡Roma! \n \n"
  },
  Activity_133272_ActivityStageEndContent = {
    Text = "Evento finalizado, actualmente solo puedes participar en \"Ofrecer ofrenda\""
  },
  Activity_133272_ActivityTips = {
    Text = "<Title:Resumen del evento>\n1. Durante el evento, los Guardianes podrán recolectar la moneda de evento \"Delicioso asado de León\" a través de la jugabilidad por tiempo limitado \"Caza Divina\". \"Delicioso asado de León\" se puede usar en \"Ofrecer tributo\" para comprar objetos, incluyendo Núcleo de Vacío, Núcleo Puro, y más.\n2. Durante el evento, \"Mundo de Sueños Extraños: Conquista de la Cocina\" se desbloquea temporalmente de forma gratuita.\n\n<Title:Período del evento>\n1. 4 de mayo, 9:00 – 18 de mayo, 9:00 (GMT+8): Toda la jugabilidad del evento está disponible.\n2. 18 de mayo, 9:00 – 25 de mayo, 9:00 (GMT+8): Solo \"Ofrecer tributo\" y Recompensa de logro están disponibles.\n\n<Title:Caza Divina>\n1. \"Caza Divina\" contiene 5 niveles, con 1 nivel desbloqueándose automáticamente cada 2 días.\n2. Cada desafío consume Menophin × 120, y completar exitosamente un desafío recompensa moneda de evento.\n3. Después de pasar un nivel, se desbloqueará la función \"Recrear\" para ese nivel. Ten en cuenta: No se puede obtener Afinidad al usar la función \"Recrear\".\n4. Puedes usar la Asistencia en batalla de exalumnos para ayudarte a pasar los niveles más fácilmente.\n\n<Title: Ofrecer tributo>\nEn la tienda de \"Ofrecer tributo\", puedes usar la moneda de evento \"Delicioso asado de León\" para seleccionar y comprar objetos directamente.\n\n<Title:Mundo de Sueños Extraños>\n1. Durante el evento, \"Mundo de Sueños Extraños: Conquista de la Cocina\" se puede desbloquear de forma gratuita.\n2. Después de que el evento finalice, el progreso de investigación de \"Mundo de Sueños Extraños: Conquista de la Cocina\" se conservará. Completar cualquier Evento de investigación que haya quedado sin terminar durante el evento seguirá recompensando las mismas recompensas de investigación que durante el evento. Si \"Mundo de Sueños Extraños: Conquista de la Cocina\" no se desbloqueó durante el evento, aún se puede desbloquear después de que el evento finalice consumiendo \"Punto de partida real\" × 7.\n3. Independientemente de si es durante el período del evento, pasar \"Mundo de Sueños Extraños: Conquista de la Cocina\" recompensará \"Grupo: Resolución Voraz\"."
  },
  Activity_133272_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_133301_ActivityName = {
    Text = "L'Heure du Thé"
  },
  Activity_133301_ActivityTips = {
    Text = "<Title:Reglas del evento>\n1. Después de completar las tareas designadas de Crónicas del Guardián del Secreto, los Guardianes pueden reclamar recompensas en \"L'Heure du Thé\".\n2. \"L'Heure du Thé\" finalizará el 18 de mayo a las 9:00.\n3. Desbloquea \"Archivo Premium\" para reclamar recompensas adicionales al completar tareas.\n4. Ten en cuenta: El \"Archivo Premium\" desbloqueado en este evento solo es válido para este evento. Guardianes, por favor consuman de forma racional."
  },
  Activity_133301_BannerText = {
    Text = "¡Evento especial de Crónica Temporal por tiempo limitado!"
  },
  Activity_134393_ActivityName = {
    Text = "Ex Stellaris"
  },
  Activity_134393_ActivityPlot = {
    Text = "¡Inicia sesión diariamente para reclamar la Rueda del destino SSR conmemorativa de edición limitada \"Ex Stellaris,\" hasta 16 en total!"
  },
  Activity_134393_ActivityTips = {
    Text = "<Title:Reglas del evento>\n·Durante el evento, los Guardianes pueden iniciar sesión diariamente para reclamar la Rueda del destino SSR conmemorativa de edición limitada \"a las estrellas\" en \"a las estrellas,\" para un total de 16 reclamaciones.\n·Las recompensas se desbloquearán secuencialmente según los inicios de sesión acumulados del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_134393_BannerText = {
    Text = "Rueda del destino SSR limitada gratis"
  },
  Activity_138582_ActivityName = {
    Text = "Té de la Sakura"
  },
  Activity_138582_ActivityTips = {
    Text = "<Title:Reglas del evento>\n1. Después de completar misiones de archivo específicas, los Guardianes pueden reclamar recompensas en \"Té de la Sakura\".\n2. \"Té de la Sakura\" finalizará el 15 de junio a las 09:00.\n3. Después de desbloquear \"Archivo Premium\", se pueden reclamar recompensas adicionales al completar misiones.\n4. Ten en cuenta: El \"Archivo Premium\" desbloqueado en este evento solo es válido para este evento. Por favor, gasta con prudencia según tu criterio."
  },
  Activity_138582_BannerText = {
    Text = "¡Evento especial de Crónica Temporal por tiempo limitado!"
  },
  Activity_139116_ActivityName = {
    Text = "Cita Soñada"
  },
  Activity_139116_ActivityTips = {
    Text = "<Title:Reglas del evento>\n·Los Guardianes pueden reclamar recompensas de la \"Cita Soñada\" tras completar las tareas designadas.\n·Tras desbloquear el \"Archivo Premium,\" se pueden reclamar recompensas adicionales al completar las tareas.\n·Hay un límite de tiempo para comprar el \"Archivo Premium\" en esta ocasión. No se podrá comprar después de la fecha límite. Por favor, compra a tu discreción antes del 29 de junio, 9:00 (GMT+8).\n·Ten en cuenta: el \"Archivo Premium\" desbloqueado durante este evento solo es válido para este evento. Se aconseja a los Guardianes gastar con prudencia."
  },
  Activity_139116_BannerText = {
    Text = "¡Reclama un nuevo Cuerpo Despertado limitado gratis!"
  },
  Activity_139117_ActivityName = {
    Text = "Ofrenda Onírica"
  },
  Activity_139117_ActivityTips = {
    Text = "<Title:Introducción>\n·Durante el evento, tras completar objetivos específicos, los Guardianes podrán reclamar las recompensas correspondientes en \"Ofrenda Onírica\"."
  },
  Activity_139117_BannerText = {
    Text = "¡Reclama Sueños Residuales de las Estrellas gratis!"
  },
  Activity_139591_ActivityName = {
    Text = "¡Miagracias!"
  },
  Activity_139591_ActivityPlot = {
    Text = "\"Aviso de emergencia: Todo el personal y estudiantes, por favor cesen sus tareas actuales inmediatamente y ayuden a capturar a los sujetos de prueba escapados.\"\n\"Repito: Todo el personal y estudiantes, por favor cesen sus tareas actuales inmediatamente y ayuden a capturar a los escapados—¡Maldición! ¡Los gatos han entrado!\"\n\nPara cuando escuchaste la voz alarmada por el altavoz, todo el campus ya había sido engullido por pelaje negro, y todos estaban agitados intentando atrapar a estos pequeños alborotadores que escaparon del laboratorio.\nComo si buscaran venganza por el Festival de Oración por el Año, estos gatos negros convergían lenta y metódicamente hacia tu dormitorio.\n\nPero pensándolo bien... considerando la gran cantidad de Rosa Dorada y Plata que llevan consigo, es difícil decir si vienen por venganza o a devolver el favor.\nSin embargo, ten cuidado de no atraparlos en exceso."
  },
  Activity_139591_ActivityStageEndContent = {
    Text = "Evento finalizado"
  },
  Activity_139591_ActivityTips = {
    Text = "<Title: ¡Miagracias!>\n¡Miagracias! presenta 7 niveles únicos y no repetibles que deben ser desafiados directamente. Un nuevo nivel se desbloquea cada día.\nDerrotar al \"Gato Negro Dimensional\" correspondiente en cada desafío contribuye al progreso del evento. Las recompensas se pueden reclamar a través del \"Registro de Capturas del Gato\".\nCada \"Gato Negro Dimensional\" tiene numerosos duplicados—los desafíos se pueden intentar un número ilimitado de veces durante el evento y admiten auto–batalla.\nCada nivel proporciona diferentes Reliquias que otorgan poderosas bonificaciones.\nTodos los niveles requieren un Guardián de Asistencia en batalla. Durante el evento, cada Guardián con seguimiento mutuo solo puede proporcionarte asistencia en batalla una vez.\n\n\n<Title: Compensación de Nivel>\n¡Miagracias! incluye un sistema de compensación de nivel para que todos los Guardianes puedan luchar codo a codo.\nLas reglas de compensación son las siguientes:\nLos Cuerpos Despertados en tu equipo por debajo del nivel 60 serán compensados al nivel 60 durante la duración del desafío.\nLos Cuerpos Despertados en tu equipo con niveles de habilidad por debajo de 5 serán compensados al nivel de habilidad 5 durante la duración del desafío.\nLos Cuerpos Despertados en tu equipo con Presagio de Locura por debajo del nivel 6 serán compensados al nivel 6 durante la duración del desafío.\nLos Cuerpos Despertados en tu equipo con Afinidad Espiritual por debajo del nivel 5 serán compensados al nivel 5 durante la duración del desafío.\nLos Guardianes por debajo del nivel 60 serán compensados al nivel 60 durante la duración del desafío.\n\n<Title:Registro de Capturas del Gato Negro>\nDurante el evento, derrotar al \"Gato Negro Dimensional\" correspondiente acumula progreso de misión, permitiendo a los Guardianes reclamar recompensas a través del \"Registro de Capturas del Gato\". El Registro se divide en dos secciones: \"Registro de Capturas Personal\" y \"Registro de Capturas del Campus\". El \"Registro de Capturas Personal\" rastrea el progreso individual de cada Guardián. El \"Registro de Capturas del Campus\" rastrea el progreso combinado de todos los Guardianes en todo el campus.\n\n<Title:Clasificaciones de Captura>\nDurante el evento, los Guardianes pueden ver la \"Clasificación de Guardianes\" y la \"Clasificación de Apoyo\" en \"Clasificaciones de Captura\".\n\n<Title:Duración del Evento>\nLos Guardianes pueden acceder a la página del evento y unirse al desafío antes de las 9:00 AM del 15 de junio (GMT+8). No se admitirán nuevos Guardianes después de esta hora. Los Guardianes que ya se hayan unido pueden seguir participando si el evento aún no ha concluido.\nSi el \"Total de Capturas\" se alcanza antes de las 9:00 AM del 15 de junio (GMT+8), el evento terminará el 29 de junio a las 9:00 AM (GMT+8). Si el \"Total de Capturas\" no se alcanza para esa fecha, el evento terminará 14 días después de que se alcance el \"Total de Capturas\"."
  },
  Activity_139591_BannerText = {
    Text = "¡Evento por tiempo limitado ya disponible!"
  },
  Activity_139672_ActivityName = {
    Text = "¡Sin caramelos, haré travesuras!·clon"
  },
  Activity_139672_ActivityTips = {
    Text = "<Title:Introducción>\nLa luz inquietante de las velas, un animado banquete nocturno y la pequeña bruja que busca dulces hacen su gran entrada rodeados de fantasmas.\n«¡Manos arriba! Quiero todos vuestros caramelos masticables, chocolates, caramelos de leche, gominolas de fruta... En realidad, ¡entregadme hasta el último dulce!»\n«¿Dices que el algodón de azúcar es demasiado pegajoso para guardarlo? ¡Uf, dámelo! Me lo comeré ahora mismo».\n\n<Title:Reglas del evento>\n1. Durante el evento, participa en el sorteo de apariencias con «Caramelo de calabaza de sabor extraño» para obtener el atuendo de 4 estrellas de Murphy «Caso de robo de dulces».\n2. ¡El primer sorteo es gratis! Cada compra de «Caramelo de calabaza de sabor extraño» cuesta «Líquido de Origen de Núcleo de Plata» ×60, y del segundo al décimo sorteo se requiere «Caramelo de calabaza de sabor extraño» ×1/2/2/3/5/5/5/5/5, respectivamente.\n3. A partir del quinto sorteo, existe la posibilidad de obtener la apariencia de Despertado de 4 estrellas. La apariencia está garantizada en 10 sorteos.\n4. Los Guardianes del secreto que ya hayan obtenido el atuendo de 4 estrellas «Caso de robo de dulces» recibirán «Núcleo de Retroceso del Alma» en su lugar.\n5. Al terminar el evento, los «Caramelos de calabaza de sabor extraño» restantes se recogerán por correo y se reembolsarán al precio original en Líquido de Origen de Núcleo de Plata."
  },
  Activity_139672_BannerText = {
    Text = "¡Evento de sorteo de ilusión de vestimenta limitado por tiempo!"
  },
  Activity_139922_ActivityName = {
    Text = "Shaggai Hipnótico"
  },
  Activity_139922_ActivityTips = {
    Text = "<Title:Reglas de la actividad>\n·Durante el evento \"Hypno-Insecto\", los Guardianes del Secreto pueden utilizar equipos predefinidos del sistema que incluyen a Clementine para experimentar el nivel designado de manera ilimitada.\n·No se puede ajustar el Despertado en la formación durante la experiencia del nivel del evento.\n<Title:Recompensas del evento>\n·Después de completar el desafío del nivel por primera vez, se pueden reclamar recompensas de prueba en la interfaz del evento."
  },
  Activity_139923_ActivityName = {
    Text = "Sinfonía Inmaterial"
  },
  Activity_139923_ActivityPlot = {
    Text = "La sinfonía es un arte de tejido, donde las trayectorias de los instrumentos se entrelazan en un patrón.\nEn su red, cada nota tiene su función.\nEscucha, una sinfonía sublime está por comenzar"
  },
  Activity_139923_ActivityStageEndContent = {
    Text = "Evento finalizado, solo disponible \"Palacio del sueño\""
  },
  Activity_139923_ActivityTips = {
    Text = "<Title:Introducción del evento>\n1. Durante el evento, los Guardianes podrán recolectar la moneda de evento \"Canto heroico\" a través de la jugabilidad por tiempo limitado \"Sonido atronador\" y \"Recompensa de logro\". \"Canto heroico\" se puede intercambiar por generosas recompensas en \"Palacio del Sueño\", incluyendo la Rueda del destino SR limitada del evento \"Eterna Interpretación\", \"Núcleo Puro\", \"Núcleo de Lumen\", \"Fragmentos de Piedra Sabia\", \"Cristal de Mimesis\", y más.\n2. Durante el evento, completar las misiones de \"Recompensa de logro\" otorgará el avatar limitado del evento \"En el Nombre de la Llave de plata: Hameln\", la Rueda del destino SR limitada del evento \"Eterna Interpretación\", Plata, y una gran cantidad de moneda de evento \"Canto heroico\".\n\n<Title:Duración del evento>\n1. 15 de junio, 9:00 – 13 de julio, 9:00 (GMT+8): Todo el contenido del evento estará disponible.\n2. 13 de julio, 9:00 – 20 de julio, 9:00 (GMT+8): Solo \"Palacio del Sueño\" y \"Recompensa de logro\" permanecerán disponibles. Todo el resto del contenido habrá Terminado y no se podrá acceder.\n\n<Title: Sonido atronador>\n1. \"Sonido atronador\" contiene 9 Niveles, con 1 abriéndose automáticamente cada día.\n2. Cada intento de desafío cuesta Neurobrew × 120. Desafiar diferentes Niveles otorgará diferentes materiales así como la moneda de evento \"Canto heroico\".\n3. Los Niveles de este evento son Niveles de materiales de combate directo. ¡Después de pasarlos, se pueden repetir! Cada repetición cuesta Neurobrew × 120.\n4. Ten en cuenta: Al usar la función de repetición, no se puede obtener Tasa de Sincronización.\n\n<Title: Bonificación de Canto>\n1. Los Guardianes que posean Cuerpos Despertados o Ruedas del destino específicos (no es necesario desplegarlos) pueden recibir bonificaciones adicionales de \"Canto heroico\" en las recompensas de misión de Nivel de \"Sonido atronador\" (incluyendo repeticiones). Las bonificaciones específicas son las siguientes:\n·Cuerpo Despertado \"Hameln\": Despertar Espiritual 0/1/2/3 o superior, bonificación 20%/30%/40%/50%\n·Rueda del destino SSR \"Réquiem Eterno\": Posición superpuesta 0/1/2/3 o superior, bonificación 20%/30%/40%/50%\n·Rueda del destino SR \"Eterna Interpretación\": Posición superpuesta 0/1/2/3 o superior, bonificación 20%/30%/40%/50%\n2. La \"Bonificación de Canto\" de diferentes Cuerpos Despertados o Ruedas del destino se calcula de forma aditiva.\n3. Específicamente, las recompensas del primer desafío pasado en dificultad locura no se ven afectadas por la \"Bonificación de Canto\".\n\n<Title: Palacio del Sueño>\n1. \"Palacio del Sueño\" solo está abierto del 15 de junio, 9:00 al 13 de julio, 9:00 (GMT+8).\n2. Después del 20 de julio, 9:00 (GMT+8), los \"Canto heroico\" restantes no intercambiados se convertirán a razón de Rosa Dorada × 40 por unidad. Por favor, consulta tu correo."
  },
  Activity_139923_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_139924_ActivityName = {
    Text = "Intérprete Eterno"
  },
  Activity_139924_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"Intérprete Eterno\", los Guardianes pueden usar equipos preestablecidos del sistema que incluyen a Hameln para experimentar niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se permiten ajustes de los Cuerpos Despertados en la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío de nivel por primera vez, los jugadores pueden reclamar recompensas de prueba en la interfaz del evento."
  },
  Activity_139925_ActivityName = {
    Text = "Dama de las profundidades"
  },
  Activity_139925_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"La Dama de las Profundidades\", los Guardianes pueden usar el equipo preestablecido del sistema que contiene a Murphy para experimentar etapas designadas de forma indefinida.\nLos Cuerpos Despertados en la Formación no se pueden ajustar durante las etapas del evento.\n<Title:Recompensas del evento>\nTras completar el desafío de etapa por primera vez, se puede reclamar una recompensa de demostración en la interfaz del evento."
  },
  Activity_140080_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_140081_ActivityName = {
    Text = "Señor de la Explosión Ardiente"
  },
  Activity_140081_ActivityTips = {
    Text = "<Title:Reglas del evento>\n· Durante el evento \"Señor de la Explosión Ardiente\", los Guardianes del Secreto pueden usar equipos predefinidos que incluyen a Katie Gula para experimentar niveles designados sin límite. \n· Al experimentar los niveles del evento, no se puede ajustar a los Despertados en la formación. \n<Title:Recompensas del evento>\n· Después de completar el desafío del nivel por primera vez, se pueden reclamar recompensas de prueba en la interfaz del evento."
  },
  Activity_140082_ActivityName = {
    Text = "Mil Luces Descienden·clon"
  },
  Activity_140082_ActivityPlot = {
    Text = "Cantan alabanzas inolvidables, dando la bienvenida al Señor inmortal.\nÉl vendrá desde el cielo más alto con innumerables destellos, proclamando su gloria eterna.\nCuando Él llegue, una luz ámbar cubrirá el mundo.\nEste es el funeral que Él le ofrece al mundo."
  },
  Activity_140082_ActivityStageEndContent = {
    Text = "El evento ha Terminado. Actualmente, solo \"Base Oculta\" está disponible."
  },
  Activity_140082_ActivityTips = {
    Text = "<Title:Resumen del evento>\n1. Durante el evento, los Gardianes del secreto pueden reunir las monedas del evento Sello de la Riqueza, Sello de la Muerte y Sello de Guerra a través del modo de juego por tiempo limitado \"Caza de la Ceniza\", \"La Fiesta sin Altercados\" y Logros. Sello de la Riqueza, Sello de la Muerte y Sello de Guerra se pueden usar para comprar objetos en \"Base Oculta\", incluida la Rueda del destino SR limitada del evento \"Sol Impending\", Núcleo de Lumen, Núcleo Puro y más.\n2. Durante el evento, \"Día polar eterno\" se desbloqueará de forma gratuita por tiempo limitado. ¡Completa los logros del evento para obtener también el avatar limitado del evento \"Por la Llave de Plata: Katie Gula\"!\n\n<Title:Duración del evento>\n1. Del 7 de septiembre a las 9:00 al 5 de octubre a las 9:00 (GMT+8), toda la jugabilidad del evento está disponible.\n2. Del 5 de octubre a las 9:00 al 12 de octubre a las 9:00 (GMT+8), solo están disponibles \"Base Oculta\" y las Recompensas de Logro.\n\n<Title:Caza de la Ceniza>\n1. \"Caza de la Ceniza\" contiene 7 fases, desbloqueándose automáticamente 1 fase cada 1 día.\n2. Cada desafío consumirá \"Morfina\" ×120, y un desafío completado con éxito recompensará con moneda del evento.\n3. Tras pasar una fase, se desbloquea la función \"Reproducir\" para esa fase. Ten en cuenta: No se puede obtener Tasa de sincronización al usar la función \"Reproducir\".\n4. Puedes usar el Apoyo de Exalumnos para ayudarte a pasar las fases con mayor facilidad.\n\n<Title: Base Oculta>\n\"Base Oculta\" tiene tres tiendas, con los siguientes horarios de apertura:\n·\"Cofre de Tesoros\": abre a las 9:00 del 7 de septiembre.\n·\"Habitación de Comisiones\": abre a las 9:00 del 8 de septiembre.\n·\"Campamento de Guerra\": abre a las 9:00 del 9 de septiembre.\nPuedes seleccionar artículos en la tienda para comprarlos directamente.\n\n<Title:Bonificación del evento>\n1. Si un Gardian del secreto posee Despertados o Ruedas del destino específicos (no es necesario desplegarlos), el Sello de la Riqueza, Sello de la Muerte y Sello de Guerra en las recompensas de misión de fase de \"Caza de la Ceniza\" pueden recibir bonificaciones adicionales de obtención. Las bonificaciones específicas son las siguientes:\n·Despertado \"Katie Gula\": Despertar Espiritual 0/1/2/3 o superior, bonificación de 20%/30%/40%/50%.\n·Rueda del destino SSR \"Muerte ámbar\": Posición superpuesta 0/1/2/3 o superior, bonificación de 20%/30%/40%/50%.\n·Rueda del destino SR \"Sol Impending\": Posición superpuesta 0/1/2/3 o superior, bonificación de 20%/30%/40%/50%.\n2. La \"Bonificación del evento\" de diferentes Despertados o Ruedas del destino se calcula de forma acumulativa.\n3. En particular, las recompensas de primer desafío completado en dificultad locura no se verán afectadas por la \"Bonificación del evento\".\n\n<Title: La Fiesta sin Altercados>\n1. Obtén automáticamente 60 de Sello de la Riqueza por hora, con un almacenamiento máximo de 25 horas.\n\n<Title:Inmersión en la conciencia>\n1. Durante el evento, \"Día polar eterno\" se puede desbloquear gratis.\n2. Tras finalizar el evento, se conservará el progreso de investigación de \"Día polar eterno\". Aún se pueden obtener recompensas de investigación idénticas a las del evento al completar eventos de investigación que no se hayan finalizado durante el evento. Si no se desbloqueó \"Día polar eterno\" durante el evento, aún se puede desbloquear tras finalizar el evento consumiendo \"Punto de partida real\" ×3.\n3. Independientemente de si es durante el periodo del evento o no, pasar \"Inmersión en la conciencia: Día polar eterno\" te recompensará con \"Posse: Sol Eterno\"."
  },
  Activity_140082_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_140188_ActivityName = {
    Text = "Torrente de Enamoramiento"
  },
  Activity_140188_ActivityTips = {
    Text = "<Title:Introducción>\n·Durante el evento, después de que el Guardián haya extraído de forma acumulada una cantidad especificada de Líquido de Origen de Núcleo de Plata en \"Extracción de líquido fuente,\" se pueden reclamar las recompensas correspondientes en \"Torrente de Enamoramiento.\"\n·Ten en cuenta que el Líquido de Origen de Núcleo de Plata regalado en \"Extracción de líquido fuente\" no contará para la cantidad acumulada de extracción de Líquido de Origen de Núcleo de Plata del evento."
  },
  Activity_140188_BannerText = {
    Text = "¡Evento por tiempo limitado ya disponible!"
  },
  Activity_140462_ActivityName = {
    Text = "Prólogo de Todas las Cosas"
  },
  Activity_140462_ActivityTips = {
    Text = "<Title:Introducción>\n·Durante el evento, después de completar los objetivos especificados, los Guardián pueden reclamar las recompensas correspondientes en \"Prólogo de la Naturaleza.\""
  },
  Activity_140462_BannerText = {
    Text = "¡Recibe gratis la ilusión de ropa!"
  },
  Activity_140760_ActivityName = {Text = "Pólux"},
  Activity_140760_ActivityTips = {
    Text = "<Title:Reglas del evento>\n· Durante el evento «Pollux», los Guardianes pueden utilizar equipos preestablecidos del sistema que incluyan a Pollux para experimentar sin límite las misiones designadas.\n· Al jugar las misiones del evento, no se puede ajustar el orden de los personajes despiertos en el equipo.\n<Title:Recompensas del evento>\n· Al completar por primera vez una misión del evento, se podrá reclamar una recompensa de prueba en la interfaz del evento."
  },
  Activity_140761_ActivityName = {
    Text = "Mar de Ardora"
  },
  Activity_140761_ActivityTips = {
    Text = "<Title:Reglas del evento>\n·Durante el evento \"Luz Fría\", los Guardianes del Secreto pueden usar equipos preestablecidos del sistema que incluyan Corposant para experimentar niveles designados sin límite. \n·Al experimentar los niveles del evento, no se puede ajustar el Despertado en la formación. \n<Title:Recompensas del evento>\n·Después de completar el desafío del nivel por primera vez, se pueden reclamar recompensas de prueba en la interfaz del evento."
  },
  Activity_140762_ActivityName = {Text = "Mitsuka"},
  Activity_140762_ActivityTips = {
    Text = "<Title:Reglas del evento>\n· Durante el evento \"Princesa de los Mil Abanicos\", los Secret Keepers pueden usar equipos preestablecidos del sistema que incluyen a la Princesa de los Mil Abanicos para experimentar las etapas designadas un número ilimitado de veces.\n· Durante la experiencia en el evento, no es posible ajustar a los Despertados dentro del equipo.\n<Title:Recompensas del evento>\n· Tras completar el desafío de la etapa por primera vez, podrás reclamar la recompensa de prueba en la interfaz del evento."
  },
  Activity_140763_ActivityName = {
    Text = "Poema Anónimo"
  },
  Activity_140763_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"Poema Anónimo\", los Guardianes pueden usar equipos predefinidos del sistema que incluyen a Horla para experimentar los niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se permiten ajustes a los Cuerpos Despertados en la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío del nivel por primera vez, los jugadores pueden reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_140764_ActivityName = {
    Text = "El Señor de los Sepulcros"
  },
  Activity_140764_ActivityTips = {
    Text = "<Title:Reglas del evento>\n·Durante el evento \"Señor de los Huesos Enterrados\", los Guardianes del Secreto pueden utilizar equipos preestablecidos del sistema que incluyan a Doresain para experimentar niveles designados sin límite.\n·Durante la experiencia de los niveles del evento, no se puede ajustar el Despertado en la formación.\n<Title:Recompensas del evento>\n·Después de completar el desafío del nivel por primera vez, se pueden reclamar recompensas de prueba en la interfaz del evento."
  },
  Activity_141306_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_141306_ActivityPlot = {
    Text = "Tras la compra, \"Pontos\" puede activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_141307_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_141307_ActivityPlot = {
    Text = [[
Tras la compra, "Pontos" puede activar
<BlueQuality:Desarrollo de la personalidad +4, desbloquear Sobreexaltar>]]
  },
  Activity_141308_ActivityName = {
    Text = "Fuente del Abismo"
  },
  Activity_141308_ActivityTips = {
    Text = "<Title:Reglas del Evento>\nDurante el Evento \"Fuente del Abismo\", los Guardianes pueden usar la Formación predeterminada del sistema que incluye a Pontos para experimentar los Niveles designados de forma ilimitada.\nAl experimentar los Niveles del Evento, los Cuerpos Despertados en la Formación no pueden ajustarse.\n<Title:Recompensas del Evento>\nDespués de completar el desafío de un Nivel por primera vez, se podrán reclamar las recompensas de prueba en la interfaz del Evento."
  },
  Activity_141462_ActivityName = {
    Text = "El Señor Durmiente"
  },
  Activity_141462_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"El Señor Durmiente\", los Guardianes pueden usar equipos predefinidos del sistema que incluyen a Tulu para experimentar los niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se permite ajustar los Cuerpos Despertados en la Formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío de nivel por primera vez, los jugadores pueden reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_141464_ActivityName = {
    Text = "Mil puertas de la diosa Xuan"
  },
  Activity_141464_ActivityTips = {
    Text = "<Title:Reglas del evento>\n· Durante el evento \"Mil puertas de la diosa Xuan\", los Guardianes del secreto pueden usar equipos preestablecidos del sistema que incluyen a Xu para experimentar niveles designados sin límite. \n· Al experimentar niveles del evento, no se puede ajustar el Despertado en la formación. \n<Title:Recompensas del evento>\n· Después de completar el desafío del nivel por primera vez, se pueden reclamar recompensas de prueba en la interfaz del evento."
  },
  Activity_141466_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_141467_ActivityName = {
    Text = "Prisionero Espejado·clon"
  },
  Activity_141467_ActivityPlot = {
    Text = "Pájaro, pájaro, ¿por qué tienes grilletes rotos en los pies?\nPájaro, pájaro, ¿por qué lloras solo en lo alto del cielo?\nRompe las espinas, escapa de la jaula, vuelas con tus alas sobre el vasto mar de arena, pero tus tristes llamados no cesan. ¿Quién es, después de todo, el compañero leal que buscas? ¿Dónde está, después de todo, el hogar verdadero que anhelas?"
  },
  Activity_141467_ActivityStageEndContent = {
    Text = "Evento finalizado, actualmente solo disponible \"Avididad de conocimiento\""
  },
  Activity_141467_ActivityTips = {
    Text = "<Title:Introducción de la actividad>\n1,Durante la actividad, los Guardianes pueden recolectar las monedas de actividad \"Libro de sentido común\", \"Libro de matemáticas\" y \"Libro de literatura\" a través de los modos de juego por tiempo limitado \"Vuelo por el cielo azul\", \"Crucero Onírico\" y \"Recompensas de Logros\". Los \"Libro de sentido común\", \"Libro de matemáticas\" y \"Libro de literatura\" pueden usarse para comprar artículos en \"Deseo de conocimiento\", incluyendo la Rueda del destino SR de edición limitada \"Pluma Solitaria\", Núcleo de Lumen, Núcleo Puro, entre otros.\n2,Durante la actividad, \"Mundo de Sueños Extraños: Más allá del horizonte·Arriba\" se desbloqueará de forma gratuita por tiempo limitado. ¡Completar los logros de la actividad también te permitirá obtener el avatar de edición limitada \"Por la Llave de Plata: Castor\"!\n\n<Title:Período de la actividad>\n1,Del 5 de octubre 9:00 al 2 de noviembre 9:00 (GMT+8), se puede participar en todos los modos de juego de la actividad.\n2,Del 2 de noviembre 9:00 al 9 de noviembre 9:00 (GMT+8), solo se puede participar en \"Deseo de conocimiento\" y las Recompensas de Logros.\n\n<Title:Vuelo por el cielo azul>\n1,\"Vuelo por el cielo azul\" contiene 7 niveles, y se abre automáticamente 1 nivel cada día.\n2,Cada desafío consumirá \"Morfina\" × 120; si el desafío tiene éxito, se obtendrán monedas de actividad.\n3,Después de pasar un nivel, se desbloquea la función \"Repetir\" de ese nivel. Nota: al usar la función \"Repetir\", no se puede obtener Tasa de sincronización.\n4,Puedes usar la Asistencia en batalla de la asociación de exalumnos para ayudarte a pasar los niveles más fácilmente.\n\n<Title: Deseo de conocimiento>\n\"Deseo de conocimiento\" tiene tres tiendas, con los siguientes horarios de apertura:\n·\"Clases electivas generales\": abre el 5 de octubre a las 9:00.\n·\"Clase optativa de ciencias\": abre el 6 de octubre a las 9:00.\n·\"Clase optativa de literatura\": abre el 7 de octubre a las 9:00.\nEn la tienda puedes seleccionar artículos y comprarlos directamente.\n\n<Title:Bonificación de actividad>\n1,Si los Guardianes poseen ciertos Cuerpos Despertados o Ruedas del destino (no es necesario que estén en el equipo activo), pueden obtener bonificaciones adicionales de caída en las recompensas de misiones del nivel \"Vuelo por el cielo azul\" para \"Libro de sentido común\", \"Libro de matemáticas\" y \"Libro de literatura\". Las bonificaciones específicas son las siguientes:\n·Cuerpo Despertado \"Castor\": Despertar Espiritual 0/1/2/3 o más, bonificación 20%/30%/40%/50%.\n·Rueda del destino SSR \"Libertad Insoportable\": Posición superpuesta 0/1/2/3 o más, bonificación 20%/30%/40%/50%.\n·Rueda del destino SR \"Pluma Solitaria\": Posición superpuesta 0/1/2/3 o más, bonificación 20%/30%/40%/50%.\n2,La \"Bonificación de actividad\" de diferentes Cuerpos Despertados o Ruedas del destino se acumula de forma sumada.\n3,En particular, las recompensas del primer desafío superado en dificultad Locura no se verán afectadas por la \"Bonificación de actividad\".\n\n<Title: Crucero Onírico>\n1,Se obtienen automáticamente 60 \"Libro de sentido común\" por hora, con un máximo de almacenamiento de 25 horas.\n\n<Title:Mundo de Sueños Extraños>\n1,Durante la actividad, \"Mundo de Sueños Extraños: Más allá del horizonte·Arriba\" se puede desbloquear de forma gratuita.\n2,Después de que termine la actividad, el progreso de investigación de \"Mundo de Sueños Extraños: Más allá del horizonte·Arriba\" se conservará. Completar los eventos de investigación no completados durante la actividad también permitirá obtener las mismas recompensas de investigación que durante la actividad. Si no se desbloqueó \"Mundo de Sueños Extraños: Más allá del horizonte·Arriba\" durante la actividad, aún se puede desbloquear después de que termine consumiendo \"Punto de partida real\" × 7.\n3,Independientemente de si es durante la actividad o no, al pasar \"Mundo de Sueños Extraños: Más allá del horizonte·Arriba\" se puede obtener \"Posse: Desplazamiento del Destino\"."
  },
  Activity_141467_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_141509_ActivityName = {
    Text = "Diario de viaje secreto"
  },
  Activity_141509_ActivityTips = {
    Text = "<Title:Reglas de la actividad>\n1,Tras completar las misiones de archivo designadas, los Guardianes podrán reclamar recompensas en el \"Diario de viaje secreto\".\n2,El \"Diario de viaje secreto\" finalizará el 27 de julio a las 09:00.\n3,Tras desbloquear el \"Archivo Premium\", se podrán reclamar recompensas adicionales al completar las misiones.\n4,Tenga en cuenta: el \"Archivo Premium\" desbloqueado en esta actividad solo es válido para esta actividad. Los Guardianes deben consumir con moderación y responsabilidad."
  },
  Activity_141509_BannerText = {
    Text = "¡Evento especial de Crónica Temporal por tiempo limitado!"
  },
  Activity_141533_ActivityName = {
    Text = "Ebwynnos Evermore"
  },
  Activity_141533_ActivityPlot = {
    Text = "Riamos a carcajadas, celebremos hasta el amanecer.\nQue nuestras garras atraviesen la garganta del enemigo, y que los días mundanos se oxiden en el abismo.\nNunca más nos atraparán la vejez, la mediocridad ni la soledad.\nEste es Ebwynnos, donde somos eternamente felices, donde nos reunimos para siempre.\nNunca nos separaremos."
  },
  Activity_141533_ActivityStageEndContent = {
    Text = "El Evento ha Terminado; actualmente solo se puede participar en los \"Terrenos de Caza\""
  },
  Activity_141533_ActivityTips = {
    Text = "<Title:Introducción de la actividad>\n1,Durante la actividad, los Guardianes pueden recolectar las monedas de actividad \"Nueva \"Presa\" Fresca\", \"\"Presa\" Colosal\" y \"\"Presa\" Primordial\" a través de la actividad por tiempo limitado \"La Gran Cacería de la Casa\" y las \"Recompensas de Logros\", y canjearlas en \"Terrenos de Caza\" por productos, incluyendo la Rueda del destino SR de edición limitada \"La Brújula Errante\", Núcleo de Lumen, Núcleo Puro, entre otros.\n2,Durante la actividad, \"Inmersión en la conciencia: Ebwynnos Evermore\" estará disponible de forma gratuita por tiempo limitado. ¡Completar los logros de la actividad también permitirá obtener el avatar de edición limitada \"Por la Llave de Plata: Pontos\"!\n\n<Title:Período de la actividad>\n1,Del 29 de junio a las 9:00 al 27 de julio a las 9:00 (GMT+8), se puede participar en todas las actividades de juego.\n2,Del 27 de julio a las 9:00 al 3 de agosto a las 9:00 (GMT+8), solo se puede participar en \"Terrenos de Caza\" y las Recompensas de Logros.\n\n<Title:La Gran Cacería de la Casa>\n1,\"La Gran Cacería de la Casa\" contiene 7 Niveles, y se abre automáticamente 1 cada día.\n2,Cada desafío consumirá \"Morfina\" × 120; si el desafío tiene éxito, se obtendrán monedas de actividad.\n3,Tras Pasar un Nivel, se desbloquea la función \"Repetir\" de dicho Nivel. Tenga en cuenta: al usar la función \"Repetir\", no se puede obtener Tasa de sincronización.\n4,Puedes usar la Asistencia en batalla de la asociación de exalumnos para ayudarte a superar los Niveles con mayor facilidad.\n\n<Title: Terrenos de Caza>\n\"Terrenos de Caza\" cuenta con tres tiendas, con los siguientes horarios de apertura:\n·\"Hierro Frío\": Apertura el 29 de junio a las 9:00.\n·\"Fuego y Azufre\": Apertura el 30 de junio a las 9:00.\n·\"Hechicería\": Apertura el 1 de julio a las 9:00.\nEn las tiendas se pueden seleccionar productos para comprarlos directamente.\n\n<Title:Bonificación de la actividad>\n1,Si los Guardianes poseen ciertos Cuerpos Despertados o Ruedas del destino específicos (no es necesario que estén en el equipo activo), podrán obtener bonificaciones adicionales de caída de los tres tipos de monedas de actividad en las recompensas de misiones de los Niveles de \"La Gran Cacería de la Casa\":\n·Cuerpo Despertado \"Pontos\": Despertar Espiritual 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%.\n·Rueda del destino SSR \"Jaula Viviente\": Posición superpuesta 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%.\n·Rueda del destino SR \"La Brújula Errante\": Posición superpuesta 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%.\n2,Las \"Bonificaciones de la actividad\" de diferentes Cuerpos Despertados o Ruedas del destino se acumulan entre sí.\n3,En particular, las recompensas de la primera pasada en dificultad locura no se verán afectadas por la \"Bonificación de la actividad\".\n\n<Title:Inmersión en la conciencia>\n1,Durante la actividad, \"Inmersión en la conciencia: Ebwynnos Evermore\" puede desbloquearse de forma gratuita.\n2,Tras finalizar la actividad, el progreso de investigación se conservará; completar los Eventos de investigación no completados durante la actividad también permitirá obtener las recompensas correspondientes. Si no se desbloqueó durante la actividad, aún se podrá desbloquear consumiendo \"Punto de partida real\" × 3 después de que finalice la actividad.\n3,Independientemente de si se está en el período de la actividad o no, tras Pasar \"Inmersión en la conciencia: Ebwynnos Evermore\" siempre se podrá obtener la \"Posse: Hombre hueco\"."
  },
  Activity_141533_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_141534_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_141535_ActivityName = {
    Text = "El verano eterno bajo la luz del Sol Negro·clon"
  },
  Activity_141535_ActivityPlot = {
    Text = "Verano, playa, sol abrasador y muchos rostros conocidos.\nBajo la luz del sol negro, olvida todo y sumérgete en esta ilusión desbordante que satisface todos tus anhelos."
  },
  Activity_141535_ActivityTips = {
    Text = "<Title:Introducción de la actividad>\n1,Durante la actividad, ¡\"Mundo de Sueños Extraños: Adiós Nunca Jamás\" estará disponible de forma gratuita por tiempo limitado!\n2,Durante la actividad, al iniciar sesión acumulando 7 días se podrá obtener \"Núcleo de Lumen\" × 10 en \"Fiesta estival sin fin\"; el día 7 se podrá obtener adicionalmente el avatar de combate de edición limitada \"Voleibol 'Gran General'\".\n\n<Title:Período de la actividad>\n1,Del 6 de julio a las 9:00 al 20 de julio a las 9:00 (GMT+8), se puede participar en todas las actividades.\n\n<Title:Mundo de Sueños Extraños>\n1,Durante la actividad, \"Mundo de Sueños Extraños: Adiós Nunca Jamás\" puede desbloquearse de forma gratuita.\n2,Tras finalizar la actividad, el progreso de investigación de \"Mundo de Sueños Extraños: Adiós Nunca Jamás\" se conservará; completar los Eventos de investigación no completados durante la actividad también permitirá obtener las mismas recompensas de investigación que durante la actividad. Si no se desbloqueó \"Mundo de Sueños Extraños: Adiós Nunca Jamás\" durante la actividad, aún se podrá desbloquear consumiendo \"Punto de partida real\" × 7 después de que finalice la actividad.\n3,Independientemente de si se está en el período de la actividad o no, tras Pasar \"Mundo de Sueños Extraños: Adiós Nunca Jamás\" siempre se podrá obtener la \"Posse: Recuerdo del verano inmovilizado\"."
  },
  Activity_141535_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_141536_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_142866_ActivityName = {
    Text = "Origen Dama del Mar Profundo"
  },
  Activity_142866_ActivityTips = {
    Text = "<Title:Reglas del evento>\n· Durante el evento \"Dama del Mar Profundo Primordial\", los Secret Keepers pueden usar equipos preestablecidos que incluyan a \"Dama del Mar Profundo Primordial\" para experimentar las etapas designadas sin límite de veces.\n· Durante las etapas del evento, no se puede ajustar la formación de entidades despiertas dentro del equipo.\n<Title:Recompensas del evento>\n· Tras completar el desafío de la etapa por primera vez, podrás reclamar la recompensa de prueba en la interfaz del evento.\n"
  },
  Activity_142867_ActivityName = {
    Text = "La Bruja Cazacraneos"
  },
  Activity_142867_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"La Bruja Cazacraneos\", los Guardianes del secreto pueden usar equipos predefinidos del sistema que incluyen a Daffodil para experimentar niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se permiten ajustes en los Cuerpos Despertados de la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío del nivel por primera vez, los jugadores pueden reclamar recompensas de prueba en la interfaz del evento."
  },
  Activity_143933_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_144359_ActivityName = {
    Text = "Testigo de Todo"
  },
  Activity_144359_ActivityTips = {
    Text = "<Title:Descripción del evento>\n1. Después de completar las tareas designadas de Crónicas del Guardián del Secreto, los Guardianes pueden reclamar recompensas en \"Testigo de Todo\".\n2. \"Testigo de Todo\" finalizará el 24 de agosto a las 9:00.\n3. Desbloquea el \"Archivo Premium\" para reclamar recompensas adicionales al completar tareas.\n4. Ten en cuenta: El \"Archivo Premium\" desbloqueado en este evento solo es válido para este evento. Guardianes, por favor, consuman de forma racional."
  },
  Activity_144359_BannerText = {
    Text = "¡Evento especial de Crónica Temporal por tiempo limitado!"
  },
  Activity_145382_ActivityName = {
    Text = "Caída de la Ballena"
  },
  Activity_145382_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"Caída de la Ballena\", los Guardianes pueden usar alineaciones preestablecidas por el sistema que incluyen a \"Lotan: Cetarconte\" para experimentar las fases designadas un número ilimitado de veces.\n Al experimentar las fases del evento, los Despertados de la alineación no pueden ajustarse.\n<Title:Recompensas del evento>\nDespués de completar el desafío de la fase por primera vez, puedes reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_145383_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_145383_ActivityPlot = {
    Text = "Tras la compra, \"Lotan: Cetarconte\" puede activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_145384_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_145384_ActivityPlot = {
    Text = "Tras la compra, \"Lotan: Cetarconte\" puede activar\n<BlueQuality:Desarrollo de la personalidad +4, Desbloquear Exaltación Excesiva>"
  },
  Activity_145458_ActivityName = {
    Text = "El Juego del Leviatán"
  },
  Activity_145458_ActivityPlot = {
    Text = "Héroes codiciosos anhelan tronos inmortales, madres desesperadas buscan hijos resucitados, y magos enloquecidos tienen hambre de conocimiento prohibido—se arrodillan ante Él, suplicando con las mismas palabras que Él ha escuchado durante más de diez mil años.\nÉl les concede todo, solo para verlos perderlo todo. Ha sido testigo de cuatro mil brutales contiendas, y aun así permanece insaciable.\nEsta vez, las puertas de la arena se abren para ti. Ven, dile—¿qué es lo que deseas?\nDile en qué te diferencias de esas cuatro mil almas caídas."
  },
  Activity_145458_ActivityStageEndContent = {
    Text = "Evento finalizado, solo disponible \"Altar de la Arena\""
  },
  Activity_145458_ActivityTips = {
    Text = "<Title:Resumen del evento>\nDurante el evento, los Gardianes del secreto pueden reunir la moneda del evento \"Sacrificio Carmesí\" a través del modo de juego por tiempo limitado \"Codicia y Sed de Sangre\" y \"Logros\". \"Sacrificio Carmesí\" se puede canjear por recompensas en el \"Altar de la Arena\", incluida la Rueda del destino SR exclusiva \"Huesohambrienta Inmortal\", Núcleo de Lumen, Núcleo Puro, Fragmentos de Piedra Sabia, Cristal de Mimesis y más.\n\n<Title:Codicia y Sed de Sangre>\n1. \"Codicia y Sed de Sangre\" contiene 5 fases, desbloqueándose automáticamente 1 fase cada 2 días.\n2. Cada desafío consume 120 de Morfina. Completar con éxito un desafío recompensa con la moneda del evento \"Sacrificio Carmesí\".\n3. Tras pasar una fase, se desbloquea la función \"Reproducir\" para esa fase. Ten en cuenta: No se puede obtener Tasa de sincronización al usar la función \"Reproducir\".\n4. Puedes usar el Apoyo de Exalumnos para ayudarte a pasar las fases con mayor facilidad.\n\n<Title:Bonificación del evento>\n1. Los Gardianes del secreto que posean Despertados o Ruedas del destino específicos (no es necesario desplegarlos) pueden obtener bonificaciones adicionales de obtención de \"Sacrificio Carmesí\" en las recompensas de misión de fase de \"Codicia y Sed de Sangre\" (incluido Reproducir). Las bonificaciones específicas son las siguientes:\nDespertado \"Lotan: Cetarconte\": Despertar Espiritual 0/1/2/3 o superior, bonificación de 20%/30%/40%/50%.\nSSR Rueda del destino \"Cetus Occasus\": Posición superpuesta 0/1/2/3 o superior, bonificación de 20%/30%/40%/50%.\nSR Rueda del destino \"Huesohambrienta Inmortal\": Posición superpuesta 0/1/2/3 o superior, bonificación de 20%/30%/40%/50%.\n2. Las \"Bonificaciones del evento\" de diferentes Despertados o Ruedas del destino se calculan de forma acumulativa.\n3. En particular, las recompensas de primera superación de los desafíos de dificultad locura no se ven afectadas por las bonificaciones anteriores.\n\n<Title:Inmersión en la conciencia>\n1. Durante el evento, \"Inmersión en la conciencia: Hasta que Caiga el Cetus\" se puede desbloquear gratis.\n2. Tras finalizar el evento, se conservará el progreso de investigación de \"Inmersión en la conciencia: Hasta que Caiga el Cetus\". Completar Eventos de investigación que no se hayan finalizado durante el evento seguirá otorgando las mismas recompensas de investigación que durante el evento. Si no se desbloqueó \"Inmersión en la conciencia: Hasta que Caiga el Cetus\" durante el evento, aún se puede desbloquear tras finalizar el evento consumiendo \"Punto de partida real\" ×3.\n3. Independientemente de si es durante el periodo del evento o no, pasar \"Inmersión en la conciencia: Hasta que Caiga el Cetus\" recompensará con \"Posse: Tormenta Devoradora de Cetus\".\n\n<Title:Duración del evento>\n1. 27 de julio a las 9:00 - 24 de agosto a las 9:00 (GMT+8): Todo el contenido del Resumen del evento está disponible.\n2. 24 de agosto a las 9:00 - 31 de agosto a las 9:00 (GMT+8): Solo \"Altar de la Arena\" y las \"Recompensas de Logro\" permanecen disponibles; el resto del contenido ha terminado y ya no se puede acceder a él.\n3. Tras el 31 de agosto a las 9:00 (GMT+8), cualquier \"Sacrificio Carmesí\" restante sin canjear se convertirá a una tasa de 40 de Rosa Dorada por unidad. Por favor, revisen su correo, Gardianes del secreto."
  },
  Activity_145458_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_145459_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_145465_ActivityName = {
    Text = "Si todo sigue igual: Actividad Despertar Clon"
  },
  Activity_145465_ActivityPlot = {
    Text = "¿Alguna vez has imaginado cómo sería la vida de todos si la catástrofe no hubiera llegado? \n Tu poder para salvar el mundo ya no tiene lugar donde utilizarse, y cada día tienes que luchar por la vida cotidiana en el campus y ganar unos míseros créditos. En el patio ya no hay figuras entrenando para la batalla, en su lugar hay filas de carpas para actividades de clubes, junto con gritos de promoción y risas; cuando suena el timbre de salida, los estudiantes hambrientos se apresuran a llenar el comedor... \n Al tocar la puerta de las personas que te importan, ¿qué sonrisas verías?"
  },
  Activity_145465_ActivityStageEndContent = {
    Text = "【Si todo como siempre】Evento finalizado, actualmente solo puedes participar en \"Edificio de la Asociación de Estudiantes\""
  },
  Activity_145465_ActivityTips = {
    Text = "<Title:Descripción del evento>\n1. Durante el evento, puedes recolectar la moneda del evento \"Concha de especialidad costera\" a través del modo de juego de tiempo limitado \"Nada nuevo bajo la luz del sol\". Puedes usar las \"Conchas de especialidad costera\" para comprar objetos en el \"Edificio de la oficina del consejo estudiantil\", incluyendo Núcleo de Lumen, Núcleo Puro, Fragmentos de Piedra Sabia y más.\n2. Durante el evento, ¡\"Mundo de Sueños Extraños: Adiós, Nunca Jamás\" estará disponible para acceso gratuito por tiempo limitado!\n\n<Title:Duración del evento>\n1. 3 de agosto, 9:00 AM - 17 de agosto, 9:00 AM (GMT+8): todo el contenido del evento está disponible.\n2. 17 de agosto, 9:00 AM - 24 de agosto, 9:00 AM (GMT+8): solo puedes participar en el \"Edificio de la oficina del consejo estudiantil\" y reclamar Recompensas de Logros.\n\n<Title:Nada nuevo bajo la luz del sol>\n1. \"Nada nuevo bajo la luz del sol\" consta de 5 niveles, con uno que se abre automáticamente cada 2 días.\n2. Cada desafío consumirá 120 de Morfina, y los desafíos completados con éxito te otorgarán moneda del evento.\n3. Después de completar un nivel, se desbloqueará la función \"Repetir\" para ese nivel. Nota: Cuando uses la función \"Repetir\", no podrás obtener Tasa de sincronización.\n4. Puedes solicitar la ayuda de Exalumnos para facilitar la superación de los niveles.<Title:Edificio de la oficina del consejo estudiantil>\nEl \"Edificio de la oficina del consejo estudiantil\" tiene una tienda que abre el 3 de agosto a las 9:00 AM.\nEn la tienda, puedes seleccionar objetos para compra directa.\n\n<Title:Mundo de Sueños Extraños>\n1. Durante el evento, puedes desbloquear \"Mundo de Sueños Extraños: Adiós, Nunca Jamás\" de forma gratuita.\n2. Después de que el evento termine, tu progreso de investigación en \"Mundo de Sueños Extraños: Adiós, Nunca Jamás\" se conservará. Completar cualquier evento de investigación sin terminar del período del evento seguirá otorgándote recompensas de investigación consistentes con el período del evento. Si no desbloqueaste \"Mundo de Sueños Extraños: Adiós, Nunca Jamás\" durante el evento, aún puedes desbloquearlo después del evento consumiendo \"Punto de partida real\" *7.\n3. Independientemente de si es durante el evento o no, completar \"Mundo de Sueños Extraños: Adiós, Nunca Jamás\" te otorgará \"Posse: Momento de un Sueño Hermoso\"."
  },
  Activity_145465_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_145466_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_145717_ActivityName = {
    Text = "Luna Nueva y Nieve Profunda"
  },
  Activity_145717_ActivityPlot = {
    Text = "El séptuple rito de adoración, el triple juramento sagrado: lleva una fe devota en la hada de blanco puro y escala hasta donde el cielo y la nieve se encuentran, y ella concederá cada uno de tus deseos. Absolutamente todos. Cada alma tiene su propósito, y bajo cada propósito yace su propia mentira. Desentiérralos. Sácalos a la luz... antes de rendirte ante la superficie impecable de su relato. No te hundas en esta nieve profunda a su lado."
  },
  Activity_145717_ActivityStageEndContent = {
    Text = "El evento ha finalizado. Actualmente, solo están disponibles los \"Rituales del Hada\"."
  },
  Activity_145717_ActivityTips = {
    Text = "<Title:Resumen del evento>\n1. Durante el evento, los Gardianes del secreto pueden recolectar las monedas del evento \"Manzana Carmesí\", \"Manzana de Oro\" y \"Manzana de Caramelo\" a través del modo de juego de tiempo limitado \"Tesoros de Umapati\" y \"Logros\", y canjearlas por artículos en la \"Ceremonia del Hada\", incluyendo la Rueda del destino SR exclusiva \"Verdad hermosa\", Núcleo de Lumen, Núcleo Puro y más.\n2. ¡Completar los logros del evento durante el evento también puede recompensar el avatar exclusivo \"Por la Llave de Plata: Caraboo\"!\n\n<Title:Duración del evento>\n1. Agosto 24, 9:00 – Septiembre 21, 9:00 (GMT+8): Todo el modo de juego del evento está disponible.\n2. Septiembre 21, 9:00 – Septiembre 28, 9:00 (GMT+8): Solo están disponibles los \"Rituales del Hada\" y las recompensas de logros.\n<Title:Tesoros de Umapati>\n1. \"Tesoros de Umapati\" contiene 7 fases, con 1 fase desbloqueada automáticamente cada día.\n2. Cada desafío consume 120 Morfina. Completar un desafío con éxito recompensa con moneda del evento.\n3. Tras superar una fase, se desbloquea la función \"Reproducir\" para esa fase. Por favor, tenga en cuenta: la Tasa de sincronización no se puede obtener al usar la función \"Reproducir\".\n4. Puedes usar el Apoyo de Exalumnos para ayudarte a superar las fases más fácilmente.\n\n<Title: Rituales del Hada>\n1. \"Rituales del Hada\" tiene tres tiendas, con los siguientes horarios de apertura:\n\"Bendición de Nieve\": Abre a las 9:00 del 24 de agosto.\n\"Bendición de Escarcha\": Abre a las 9:00 del 25 de agosto.\n\"Bendición de Blancura\": Abre a las 9:00 del 26 de agosto.\n2. Cada \"Recibir Bendiciones\" consumirá 750 \"Manzana Carmesí\"/\"Manzana de Oro\"/\"Manzana de Caramelo\" para obtener aleatoriamente cinco recompensas de objetos de los \"Rituales del Hada\".\n3. Las recompensas de objetos en cada \"Rituales del Hada\" se dividen en dos tipos: \"Objeto especial\" y \"Objeto normal\". Durante un reinicio, la cantidad restante de recompensas de Objeto especial puede restablecerse al límite. Las reglas específicas son las siguientes:\n(1) Primeros 2 Reinicios: Cuando los \"Objetos especiales\" no tengan cantidad restante, los Gardianes del secreto pueden elegir reiniciar, lo que restablecerá las cantidades restantes tanto de \"Objetos especiales\" como de \"Objetos normales\" al límite; o pueden elegir continuar canjeando. Cuando los \"Objetos normales\" tampoco tengan cantidad restante, se debe realizar un reinicio para continuar canjeando.\n(2) A partir del 3er Reinicio: Solo se puede realizar un reinicio cuando los \"Objetos normales\" no tengan cantidad restante. El reinicio restaurará la cantidad restante de \"Objetos normales\" al límite, mientras que los \"Objetos especiales\" ya no se reiniciarán.\n\n<Title:Bonificación del evento>\n1. Los Gardianes del secreto que posean Despertados o Ruedas del destino específicos (no es necesario que estén desplegados) pueden obtener bonificaciones de botín adicionales para las tres monedas del evento en las recompensas de misiones de fase de \"Tesoros de Umapati\":\nDespertado \"Caraboo\": Despertar Espiritual 0/1/2/3 o superior, bonificación 20%/30%/40%/50%.\nRueda del destino SSR \"Engaño Meloso\": Posición superpuesta 0/1/2/3 o superior, bonificación 20%/30%/40%/50%.\nRueda del destino SR \"Verdad hermosa\": Posición superpuesta 0/1/2/3 o superior, bonificación 20%/30%/40%/50%.\n2. Múltiples \"Bonificaciones del evento\" pueden acumularse y calcularse juntas.\n3. Por favor, tenga en cuenta: Las recompensas de primera superación de los desafíos de dificultad Locura no se ven afectadas por la \"Bonificación del evento\"."
  },
  Activity_145717_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_146540_ActivityName = {
    Text = "Ofrenda Conmemorativa de la Travesía·Capítulo de las Estrellas VI"
  },
  Activity_146540_ActivityPlot = {
    Text = "Un recuerdo sellado y archivado, un viaje registrado hacia el pasado. En los momentos de remembranza, no olvides ofrecer tu reverente Visitar."
  },
  Activity_146541_ActivityName = {
    Text = "Archivos de Hiperbórea"
  },
  Activity_146541_ActivityTips = {
    Text = "Reglas del evento:\n1. Completa tareas para reclamar recompensas en Archivos de Hiperbórea\n2. Los Archivos de Hiperbórea permanecen accesibles de forma permanente\n3. Desbloquea el Archivo Premium para obtener recompensas adicionales al completar tareas\nNota: El Archivo Premium activado solo tiene efecto en este evento de Archivos."
  },
  Activity_147423_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_147423_ActivityPlot = {
    Text = "Tras la compra, \"Tinct: Vespera\" puede activar<BlueQuality:Despertar Espiritual 3>"
  },
  Activity_147424_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_147424_ActivityPlot = {
    Text = "Tras la compra, \"Tinct: Vespera\" puede activar\n<BlueQuality:Profundización de Personalidad +4, desbloquear Sobreexaltar>"
  },
  Activity_147425_ActivityName = {
    Text = "Texto temporal"
  },
  Activity_147425_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"Origen: Poder Real\", los Gardianes del secreto pueden usar equipos preestablecidos por el sistema que incluyan a Origen: Poder Real para experimentar los niveles designados un número ilimitado de veces.\nAl experimentar los niveles del evento, no se pueden realizar ajustes a los Despertados en la formación del equipo.\n<Title:Recompensas del evento>\nTras completar el desafío del nivel por primera vez, puedes reclamar las recompensas de demostración en la interfaz del evento."
  },
  Activity_147426_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_148119_ActivityName = {
    Text = "Tiempo Extracurricular"
  },
  Activity_148119_ActivityTips = {
    Text = "<Title:Resumen del evento>\n1. Tras completar las tareas designadas de Crónicas del Guardián del Secreto, los Gardianes del secreto pueden reclamar recompensas en \"Horas Extraescolares\".\n2. \"Horas Extraescolares\" finalizará el 21 de septiembre a las 9:00.\n3. Desbloquea el \"Archivo Premium\" para reclamar recompensas adicionales al completar tareas.\n4. Por favor, tenga en cuenta: El \"Archivo Premium\" desbloqueado en este evento solo es válido para este evento. Gardianes del secreto, por favor consuman de forma racional."
  },
  Activity_148119_BannerText = {
    Text = "¡Evento especial de Crónica Temporal por tiempo limitado!"
  },
  Activity_148887_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_148888_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_148888_ActivityPlot = {
    Text = "Tras la compra, \"Juramentado · Ogier\" puede activar\n<BlueQuality:Profundización de personalidad +4 y desbloquear Sobreexaltar>"
  },
  Activity_148889_ActivityName = {
    Text = "Caballero Sombraluto"
  },
  Activity_148889_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"Mournshadow Knight\", los Guardianes del secreto pueden usar un equipo predeterminado que incluye a \"Ogier: Oathbound\" para experimentar la fase de prueba tantas veces como deseen.\nDurante la fase de prueba, la alineación del equipo no se puede ajustar.\n<Title:Recompensas del evento>\nAl completar la prueba por primera vez, las recompensas de la prueba se pueden reclamar en la interfaz del evento."
  },
  Activity_148890_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_148890_ActivityPlot = {
    Text = "Tras la compra, \"Juramentado · Ogier\" puede activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_150852_ActivityName = {Text = "El Pintor"},
  Activity_150852_ActivityTips = {
    Text = "<Title:Reglas del evento>\n·Durante el evento \"El Pintor\", los Guardianes del Secreto pueden utilizar equipos preestablecidos del sistema que incluyan a Pickman para experimentar sin límite en los niveles designados.\n·Al experimentar en los niveles del evento, no se puede ajustar los Despertados en la formación.\n<Title:Recompensas del evento>\n·Después de completar el desafío del nivel por primera vez, se pueden reclamar recompensas de prueba en la interfaz del evento."
  },
  Activity_150860_ActivityName = {
    Text = "La Flor de Lodo"
  },
  Activity_150860_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"La Flor de Lodo\", los Guardianes del secreto pueden usar equipos predefinidos del sistema que incluyen a Lily para experimentar niveles designados de forma ilimitada.\nAl jugar los niveles del evento, no se permiten ajustes en los Cuerpos Despertados de la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío del nivel por primera vez, los jugadores pueden reclamar recompensas de prueba en la interfaz del evento."
  },
  Activity_151263_ActivityName = {
    Text = "Nacido en la oscuridad"
  },
  Activity_151263_ActivityTips = {
    Text = "<Title:Resumen del evento>\n1. Tras completar las tareas designadas de Crónicas del Guardián del Secreto, los Guardianes del secreto pueden reclamar recompensas en \"Born in Darkness\".\n2. \"Born in Darkness\" finalizará el 19 de octubre a las 9:00.\n3. Desbloquea \"Archivo Premium\" para reclamar recompensas adicionales al completar tareas.\n4. Ten en cuenta: El \"Archivo Premium\" desbloqueado en este evento solo es válido para este evento. Guardianes del secreto, por favor consuman con moderación."
  },
  Activity_151263_BannerText = {
    Text = "¡Evento especial de Crónica Temporal por tiempo limitado!"
  },
  Activity_151299_ActivityName = {
    Text = "La hora de la bruja escurridiza"
  },
  Activity_151299_ActivityTips = {
    Text = "<Title:Sneaky Witch O' Clock>\nEste evento de Crónicas del Guardián del Secreto cuenta con 8 paquetes de regalo; el primer paquete de regalo se puede reclamar de forma gratuita.\nTras comprar \"Sneaky Witch O' Clock\", podrás reclamar inmediatamente el 2.º paquete de regalo y desbloquear los paquetes 3-8 tras periodos de espera específicos.\n¡Compra antes del 19 de octubre a las 9:00 para recibir adicionalmente el avatar exclusivo \"Do Not Knock\" e \"Invitación del Ser Inmaterial\" ×10!\n\"Sneaky Witch O' Clock\" está disponible por tiempo limitado; por favor, completa tu compra antes del 16 de noviembre a las 9:00. Tras la compra, la fecha de finalización del evento de Crónicas del Guardián del Secreto se extenderá hasta el 23 de noviembre a las 9:00, ¡lo que dará a los Guardianes del secreto más tiempo para reclamar recompensas!"
  },
  Activity_151299_BannerText = {
    Text = "¡Evento especial de Crónica Temporal por tiempo limitado!"
  },
  Activity_151848_ActivityName = {
    Text = "La bruja sapo"
  },
  Activity_151848_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento «La bruja sapo», los Guardianes del secreto pueden usar un equipo predeterminado que incluye a Vivian para jugar la etapa de prueba tantas veces como quieran.\nLa formación del equipo no se puede ajustar durante la etapa de prueba.\n<Title:Recompensas del evento>\nAl completar la prueba por primera vez, podrás reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_151849_ActivityName = {
    Text = "Y no quedó ninguno"
  },
  Activity_151849_ActivityPlot = {
    Text = "En una acogedora casita del árbol, una bruja solitaria dormita dentro de su caldero. En ese caótico teatro de su mente, se está representando una obra bastante inusual."
  },
  Activity_151849_ActivityStageEndContent = {
    Text = "El evento ha terminado. Por ahora, solo está disponible el «Caldero de pociones»."
  },
  Activity_151849_ActivityTips = {
    Text = "<Title:Introducción al evento>\n1、Durante el evento, el Gardian del secreto puede obtener las monedas del evento \"Ficha de sapo funesto\", \"Ficha de sapo pálido\" y \"Ficha de la dama sapo\" mediante el modo limitado \"Noche de misterio y asesinato\" y \"Logros\", y canjear artículos en el \"Caldero de pociones\", incluidos el SR de Rueda del destino limitado \"Ella y su agujero en el árbol\", el Núcleo de Lumen, el Núcleo Puro, etc.\n2、Durante el evento, \"Inmersión en la conciencia: Los diarios de una princesa\" se desbloquea gratuitamente por tiempo limitado. ¡Completar los logros del evento también te dará el avatar limitado del evento \"Por la Llave de Plata: Vivian\"!\n\n<Title:Horario del evento>\n1、Del 19 de octubre a las 09:00 al 16 de noviembre a las 09:00 (GMT+8), todas las actividades de juego están disponibles.\n2、Del 16 de noviembre a las 09:00 al 23 de noviembre a las 09:00, solo se puede participar en el \"Caldero de pociones\" y en los Logros.\n\n<Title:Noche de misterio y asesinato>\n1、\"Noche de misterio y asesinato\" incluye 7 niveles; se abre automáticamente 1 nivel cada día.\n2、Cada intento consumirá \"Morfina\" × 120. Si el intento tiene éxito, obtendrás monedas del evento.\n3、Tras pasar un nivel, se desbloquea la función \"Reproducir\" de ese nivel. Ten en cuenta que, al usar \"Reproducir\", no se puede obtener la Tasa de sincronización.\n4、Puedes usar el Apoyo de Exalumnos para pasar los niveles con más facilidad.\n\n<Title:Caldero de pociones>\n1、El \"Caldero de pociones\" tiene tres tiendas, con los siguientes horarios de apertura:\n·\"Duelo mortal\": se abre el 19 de octubre a las 09:00.\n·\"Apuesta del mártir\": se abre el 20 de octubre a las 09:00.\n·\"Hasta que la muerte nos separe\": se abre el 21 de octubre a las 09:00.\n2、Cada vez que se realiza \"Elaborar poción\", se consumirán \"Ficha de sapo funesto\" / \"Ficha de sapo pálido\" / \"Ficha de la dama sapo\" × 750, y se obtendrán aleatoriamente cinco recompensas de objetos del \"Caldero de pociones\".\n3、Las recompensas de objetos de cada \"Caldero de pociones\" se dividen en \"Objeto especial\" y \"Objeto normal\". Al reiniciar, puedes restablecer la cantidad restante de los objetos especiales al límite máximo. Las reglas específicas son las siguientes:\n（1）Primeros 2 reinicios: cuando no quede cantidad restante de \"Objeto especial\", el Gardian del secreto puede elegir reiniciar; al hacerlo, la cantidad restante de \"Objeto especial\" y \"Objeto normal\" se restablecerá al límite máximo. También puede optar por seguir \"Elaborar poción\"; cuando tampoco quede cantidad restante de \"Objeto normal\", deberá reiniciar para poder seguir \"Elaborar poción\".\n（2）A partir del 3.er reinicio: solo se puede reiniciar cuando no quede cantidad restante de \"Objeto normal\". El reinicio restablecerá la cantidad restante de \"Objeto normal\" al límite máximo, y los \"Objeto especial\" ya no se restablecen.\n\n<Title:Bonificación del evento>\n1、El Gardian del secreto que posea un Despertado específico o una Rueda del destino específica (no es necesario que estén en el equipo) obtendrá una bonificación adicional de probabilidad de obtención de \"Ficha de sapo funesto\", \"Ficha de sapo pálido\" y \"Ficha de la dama sapo\" en las recompensas de tareas de los niveles de \"Noche de misterio y asesinato\". Las bonificaciones específicas son las siguientes:\n·Despertado \"Vivian\": Despertar Espiritual 0/1/2/3 o superior, bonificación de 20%/30%/40%/50%.\n·SSR Rueda del destino \"El enigma de la vidente\": Posición superpuesta 0/1/2/3 o superior, bonificación de 20%/30%/40%/50%.\n·SR Rueda del destino \"Ella y su agujero en el árbol\": Posición superpuesta 0/1/2/3 o superior, bonificación de 20%/30%/40%/50%.\n2、Las \"Bonificaciones del evento\" de distintos Despertados o Ruedas del destino se acumulan.\n3、En concreto, las recompensas del primer intento superado en la dificultad locura no se ven afectadas por la \"Bonificación del evento\".\n\n<Title:Inmersión en la conciencia>\n1、Durante el evento, \"Los diarios de una princesa\" puede desbloquearse gratuitamente.\n2、Tras el evento, el progreso de investigación de \"Los diarios de una princesa\" se conservará; también puedes completar después del evento los eventos de investigación que no se hayan terminado durante el evento y obtener las mismas recompensas de investigación. Si no se desbloqueó \"Los diarios de una princesa\" durante el evento, aún podrás desbloquearlo después consumiendo Punto de partida real × 3.\n3、Independientemente de si es durante el evento, al pasar \"Inmersión en la conciencia: Los diarios de una princesa\" podrás obtener la Posse \"Mal nacido de la noche\"."
  },
  Activity_151849_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_151850_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_151850_ActivityPlot = {
    Text = "Tras la compra, \"Vivian\" puede activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_151851_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_151852_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_151852_ActivityPlot = {
    Text = [[
Tras la compra, "Vivian" puede activar
<BlueQuality:Oleada de Psique +4, desbloquear Sobreexaltar>]]
  },
  Activity_152045_ActivityName = {
    Text = "Si la gloria se desvanece"
  },
  Activity_152045_ActivityPlot = {
    Text = "A lo largo de las eras, incontables poetas han cantado las alabanzas de los caballeros, tejiendo sus historias en baladas de ensueño.\nSin embargo, a algunos, desde el mismísimo comienzo de su viaje, se les negó por completo el derecho a soñar."
  },
  Activity_152045_ActivityStageEndContent = {
    Text = "El evento ha terminado. Actualmente, solo está disponible \"Fardo del buhonero\"."
  },
  Activity_152045_ActivityTips = {
    Text = "<Title:Resumen del evento>\nDurante el evento, los Gardianes del secreto pueden reunir la moneda del evento \"Medalla de los Antiguos\" a través del modo de juego por tiempo limitado \"Búsqueda del Grial\" y \"Logros\". La \"Medalla de los Antiguos\" se puede canjear por generosas recompensas en el \"Fardo del buhonero\", incluida la Rueda del destino SR exclusiva del evento \"Ensombrecido por el pasado\", \"Núcleo Puro\", \"Núcleo de Lumen\", \"Fragmentos de Piedra Sabia\", \"Cristal de Mimesis\" y más.\nDurante el evento, completar tareas en \"Logros\" otorga el avatar exclusivo del evento \"Por la Llave de Plata: Ogier: Juramentado\", la Rueda del destino SR exclusiva del evento \"Ensombrecido por el pasado\", Núcleo de plata y una gran cantidad de la moneda del evento \"Medalla de los Antiguos\".\n\n<Title:Duración del evento>\n21 de septiembre a las 9:00 - 19 de octubre a las 9:00 (GMT+8): Todo el contenido del evento está disponible.\n19 de octubre a las 9:00 - 26 de octubre a las 9:00 (GMT+8): Solo \"Fardo del buhonero\" y \"Logros\" permanecen disponibles; el resto del contenido ha terminado y ya no se puede acceder a él.\n\n<Title:Búsqueda del Grial>\n\"Búsqueda del Grial\" contiene 9 fases, desbloqueándose automáticamente 1 fase cada día.\nCada desafío consume 120 de Morfina. Desafiar diferentes fases otorga diferentes botines de materiales, así como la moneda del evento \"Medalla de los Antiguos\".\n¡Las fases del evento son fases de materiales de combate directo y se pueden Reproducir tras pasarlas! Cada \"Reproducir\" consume 120 de Morfina.\nTen en cuenta: No se puede obtener Tasa de sincronización al usar la función \"Reproducir\".\n\n<Title:Bonificación del evento>\nLos Gardianes del secreto que posean Despertados o Ruedas del destino específicos (no es necesario desplegarlos) pueden obtener bonificaciones adicionales de obtención de \"Medalla de los Antiguos\" en las recompensas de misión de fase de \"Búsqueda del Grial\" (incluido Reproducir). Las bonificaciones específicas son las siguientes: Despertado \"Ogier: Juramentado\": Despertar Espiritual 0/1/2/3 o superior, bonificación de 20%/30%/40%/50%. Rueda del destino SSR \"Siempre hacia el sol\": Posición superpuesta 0/1/2/3 o superior, bonificación de 20%/30%/40%/50%. Rueda del destino SR \"Ensombrecido por el pasado\": Posición superpuesta 0/1/2/3 o superior, bonificación de 20%/30%/40%/50%.\nLas \"Bonificaciones del evento\" de diferentes Despertados se calculan de forma acumulativa.\nEn particular, las recompensas de primera superación de los desafíos de dificultad locura no se ven afectadas por la \"Bonificación del evento\".\n\n<Title:Fardo del buhonero>\nEl \"Fardo del buhonero\" solo está disponible del 21 de septiembre a las 9:00 al 26 de octubre a las 9:00 (GMT+8).\nTras el 26 de octubre a las 9:00 (GMT+8), cualquier \"Medalla de los Antiguos\" restante sin canjear se convertirá a una tasa de 40 de Rosa Dorada por unidad. Por favor, revisen su correo, Gardianes del secreto."
  },
  Activity_152045_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_152381_ActivityName = {
    Text = "Texto temporal"
  },
  Activity_152381_ActivityTips = {
    Text = "<Title: Texto temporal>\n·Esta Crónica Temporal incluye 8 paquetes. El primero se puede reclamar gratis; para reclamar los paquetes del 2 al 8, hay que comprar «texto temporal».\n·Al comprar «texto temporal», se puede reclamar de inmediato la recompensa del segundo paquete; para reclamar los siguientes, habrá que esperar un tiempo determinado.\n·¡Si compras «texto temporal» antes del 30 de noviembre a las 9:00, también recibirás una recompensa adicional: el avatar exclusivo «texto temporal» y 10 «Invitaciones del Ser Inmaterial»!\n·La compra de «texto temporal» está disponible por tiempo limitado y no se podrá realizar una vez vencido el plazo. Guardianes del secreto, compren si lo desean antes del 4 de enero a las 9:00. Tras la compra, la Crónica Temporal se prolongará hasta el 11 de enero a las 9:00, ¡para que tengan más tiempo para reclamar las recompensas!"
  },
  Activity_152381_BannerText = {
    Text = "¡Evento especial de Crónica Temporal por tiempo limitado!"
  },
  Activity_152738_ActivityName = {
    Text = "Texto temporal"
  },
  Activity_152738_ActivityTips = {
    Text = "<Title:Reglas del evento>\n·Durante el evento «texto temporal», los Guardianes del secreto pueden usar el equipo preestablecido del sistema que incluye a Tai Sui para jugar un número ilimitado de veces los niveles designados.\n·No se puede modificar la Formación de Despertados al jugar los niveles del evento.\n<Title:Recompensas del evento>\n·Tras completar un desafío de nivel por primera vez, se pueden reclamar las recompensas de prueba en la pantalla del evento."
  },
  Activity_152813_ActivityName = {
    Text = "Texto temporal"
  },
  Activity_152813_ActivityPlot = {
    Text = "Texto temporal"
  },
  Activity_152813_ActivityStageEndContent = {
    Text = "El evento ha terminado. Solo sigue disponible la «Tienda de Canje del evento Taisui»."
  },
  Activity_152813_ActivityTips = {
    Text = "<Title:Introducción del evento>\n1、Durante el evento, los Guardianes del secreto pueden conseguir la moneda del evento «fichas del evento de Tai Sui» mediante la actividad de juego por tiempo limitado «actividad de juego de Tai Sui» y «Logros». Las «fichas del evento de Tai Sui» se pueden canjear por grandes recompensas en la «Tienda de Canje del evento de Tai Sui», entre ellas la Rueda del destino SR exclusiva del evento «Rueda del destino SR de Tai Sui», «Núcleo Puro», «Núcleo de Lumen», «Fragmentos de Piedra Sabia» y «Cristal de Mimesis».\n2、Durante el evento, al completar las tareas de «Logros», se pueden obtener el avatar exclusivo del evento «Por la Llave de Plata: Tai Sui», la Rueda del destino SR exclusiva del evento «Rueda del destino SR de Tai Sui», Núcleos de plata y muchas «fichas del evento de Tai Sui».\n\n<Title:Duración del evento>\n1、Del 25 de enero a las 9:00 al 22 de febrero a las 9:00 (GMT+8), se podrá participar en todo el contenido del evento.\n2、Del 22 de febrero a las 9:00 al 1 de marzo a las 9:00 (GMT+8), solo estarán disponibles la «Tienda de Canje del evento de Tai Sui» y «Logros»; el resto del contenido habrá terminado y no se podrá participar.\n\n<Title: Texto temporal>\n1、La «nombre de entrada de los niveles del evento de Tai Sui» incluye 9 niveles, de los cuales se desbloquea 1 automáticamente cada día.\n2、Cada desafío consume 120 de «Morfina». Además de obtener distintos materiales al completar diferentes niveles, también se conseguirán «fichas del evento de Tai Sui».\n3、Los niveles de este evento son niveles de materiales con combate directo. ¡Tras pasarlos, se pueden reproducir! Cada «Reproducir» consume 120 de «Morfina».\n4、Atención: al usar la función «Reproducir», no se obtiene Tasa de sincronización.\n\n<Title: Bonificaciones del evento>\n1、Tener determinados Despertados o Ruedas del destino (no es necesario incluirlos en la Formación) otorga una bonificación adicional a las «fichas del evento de Tai Sui» de las recompensas de misión de los niveles de la «nombre de entrada de los niveles del evento de Tai Sui» (también al reproducirlos). Las bonificaciones son las siguientes:\n·Despertado «Tai Sui»: con Despertar Espiritual 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%\n·Rueda del destino SSR «Arma exclusiva de Tai Sui»: con Posición superpuesta 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%\n·Rueda del destino SR «Rueda del destino SR de Tai Sui»: con Posición superpuesta 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%\n2、Las «bonificaciones del evento» de distintos Despertados se acumulan.\n3、En particular, la recompensa por superar por primera vez un desafío de dificultad locura no se ve afectada por las «bonificaciones del evento».\n\n<Title: Mochila de buhonero>\n1、La «Tienda de Canje del evento de Tai Sui» solo estará abierta del 25 de enero a las 9:00 al 1 de marzo a las 9:00 (GMT+8).\n2、Después del 1 de marzo a las 9:00 (GMT+8), las «fichas del evento de Tai Sui» que no se hayan canjeado se recuperarán a razón de 40 «Rosas Doradas» por ficha. Guardianes del secreto, revisen su correo."
  },
  Activity_152813_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_152953_ActivityName = {
    Text = "Anatomista del alma"
  },
  Activity_152953_ActivityTips = {
    Text = "<Title:Descripción del evento>\n1. Tras completar las tareas designadas de Crónicas del Guardián del Secreto, los Guardianes del secreto podrán reclamar recompensas en «Anatomista del alma».\n2. «Anatomista del alma» terminará el 16 de noviembre a las 9:00.\n3. Desbloquea «Archivo Premium» para reclamar recompensas adicionales al completar tareas.\n4. Ten en cuenta que el «Archivo Premium» desbloqueado en este evento solo será válido para este evento. Guardianes del secreto, usadlo con prudencia."
  },
  Activity_152953_BannerText = {
    Text = "¡Evento especial de Crónica Temporal por tiempo limitado!"
  },
  Activity_153012_ActivityName = {
    Text = "Lado oscuro del lienzo·clon"
  },
  Activity_153012_ActivityPlot = {
    Text = "Una explosión nuclear de color, un frenesí de formas. \n Un lienzo casi normal, cubierto por trazos de sangre, \n bajo la espátula, las almas en pena susurran temblorosas en el lado oscuro del lienzo. \n El arte más real y perfecto se oculta detrás de la locura y lo absurdo, \n solo la locura que rasga la superficie puede vislumbrar el interior del mundo."
  },
  Activity_153012_ActivityStageEndContent = {
    Text = "Evento finalizado, solo disponible \"Estudio de Pikman\""
  },
  Activity_153012_ActivityTips = {
    Text = "<Title:Descripción del evento>\n1. Durante el evento, los Guardianes del secreto pueden reunir las monedas del evento «Tinte de la verdad», «Tinte del sueño ilusorio» y «Infección de locura» mediante los modos de tiempo limitado «Mapa del más allá» y «Recompensas de logros». Podrán usarlas para comprar objetos en el «Estudio de Pikman», como el exclusivo Rueda del destino de SR del evento «Pincel ansioso», Núcleo de Lumen, Núcleo Puro y mucho más.\n2. Durante el evento, «Inmersión en la conciencia: Pintura de aberración» estará disponible gratis por tiempo limitado. ¡Completa los logros del evento para obtener también el avatar exclusivo «Por la Llave de Plata: Pickman»!\n\n<Title:Duración del evento>\n1. Del 2 de noviembre a las 9:00 al 30 de noviembre a las 9:00 (GMT+8), estarán disponibles todos los modos del evento.\n2. Del 30 de noviembre a las 9:00 al 7 de diciembre a las 9:00 (GMT+8), solo se podrá participar en el «Estudio de Pikman» y en las Recompensas de logros.\n\n<Title:Mapa del más allá>\n1. «Mapa del más allá» consta de 7 niveles; se desbloqueará automáticamente 1 nivel al día.\n2. Cada desafío consumirá 120 de Morfina y, al completarlo con éxito, otorgará monedas del evento.\n3. Al superar un nivel, se desbloqueará la función «Reproducir» de ese nivel. Ten en cuenta que usar la función «Reproducir» no otorgará Tasa de sincronización.\n4. Puedes recurrir a la ayuda de los Exalumnos para superar los niveles más fácilmente.\n\n<Title:Estudio de Pikman>\n1. El «Estudio de Pikman» tiene tres tiendas, que abrirán en los siguientes horarios:\n «Estudio de Realidad»: abre el 2 de noviembre a las 9:00.\n «Estudio de Sueños»: abre el 3 de noviembre a las 9:00.\n «Estudio de locura»: abre el 4 de noviembre a las 9:00.\n2. Cada canje consumirá 750 de «Tinte de la verdad»/«Tinte del sueño ilusorio»/«Infección de locura» y otorgará al azar cinco recompensas de objetos del estudio.\n3. Las recompensas de objetos de cada estudio se dividen en «Objeto especial» y «Objeto normal». Al reiniciar, se puede restaurar al máximo la cantidad restante de las recompensas de objetos especiales. Las reglas específicas son las siguientes:\n(1) En los dos primeros reinicios: cuando no queden objetos especiales, los Guardianes del secreto pueden elegir reiniciar, lo que restablecerá al máximo las cantidades restantes de «Objeto especial» y «Objeto normal»; también pueden seguir canjeando. Cuando no queden objetos normales, será necesario reiniciar para continuar canjeando.\n(2) A partir del tercer reinicio: solo se podrá reiniciar cuando no queden objetos normales. El reinicio restablecerá al máximo las cantidades restantes de objetos normales. Los objetos especiales ya no se reiniciarán.\n\n<Title:Bonificaciones del evento>\n1. Los Guardianes del secreto que posean a ciertos Despertados o Ruedas del destino (no es necesario tenerlos desplegados) podrán recibir bonificaciones adicionales de obtención de «Tinte de la verdad», «Tinte del sueño ilusorio» e «Infección de locura» en las recompensas de tareas de «Mapa del más allá». Las bonificaciones específicas son las siguientes:\nDespertado «Pickman»: Despertar Espiritual 0/1/2/3 o superior; bonificación del 20 %/30 %/40 %/50 %.\nRueda del destino SSR «Paradoja del Realismo»: Posición superpuesta 0/1/2/3 o superior; bonificación del 20 %/30 %/40 %/50 %.\nRueda del destino SR «Pincel ansioso»: Posición superpuesta 0/1/2/3 o superior; bonificación del 20 %/30 %/40 %/50 %.\n2. Las «Bonificaciones del evento» de distintos Despertados o Ruedas del destino se calculan de forma acumulativa.\n3. Ten en cuenta que las recompensas del primer desafío de dificultad locura no se verán afectadas por las «Bonificaciones del evento».\n\n<Title:Inmersión en la conciencia>\n1. Durante el evento, se podrá desbloquear gratis «Inmersión en la conciencia: Pintura de aberración».\n2. Al terminar el evento, se conservará el progreso de investigación de «Inmersión en la conciencia: Pintura de aberración». Completar los eventos de investigación que no se hayan terminado durante el evento seguirá otorgando las mismas recompensas de investigación que durante el evento. Si «Inmersión en la conciencia: Pintura de aberración» no se desbloqueó durante el evento, aún se podrá desbloquear después consumiendo 3 «Punto de partida real».\n3. Tanto durante el evento como después, al superar «Inmersión en la conciencia: Pintura de aberración», podrás obtener «Posse: Color de la ilusión»."
  },
  Activity_153012_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_153013_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_153830_ActivityName = {
    Text = "Texto temporal"
  },
  Activity_153830_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"Origen: Poder Real\", los Gardianes del secreto pueden usar equipos preestablecidos por el sistema que incluyan a Origen: Poder Real para experimentar los niveles designados un número ilimitado de veces.\nAl experimentar los niveles del evento, no se pueden realizar ajustes a los Despertados en la formación del equipo.\n<Title:Recompensas del evento>\nTras completar el desafío del nivel por primera vez, puedes reclamar las recompensas de demostración en la interfaz del evento."
  },
  Activity_153831_ActivityName = {
    Text = "Texto temporal"
  },
  Activity_153831_ActivityPlot = {
    Text = "Texto temporal"
  },
  Activity_153831_ActivityStageEndContent = {
    Text = "Evento finalizado, solo disponible \"Texto temporal\""
  },
  Activity_153831_ActivityTips = {
    Text = [[
<Title:Resumen del Evento>
Texto temporal]]
  },
  Activity_153831_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_153832_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_153832_ActivityPlot = {
    Text = "Tras la compra, \"Tulu: Soberano\" puede activar\\n<BlueQuality:Oleada psíquica +4>, desbloqueando la Exaltación excesiva"
  },
  Activity_153833_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_153833_ActivityPlot = {
    Text = "Tras la compra, \"Tulu: Soberano\" puede activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_153980_ActivityName = {
    Text = "Paquete de Actividad Despertar Clon"
  },
  Activity_15788_ActivityName = {
    Text = "Estética de la alquimia"
  },
  Activity_15788_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Estética de la alquimia\", después de que el Guardián pase \"Búsqueda de cupones de oro\", algunas recompensas de materiales se duplicarán, hasta 3 veces al día.\n2. Las oportunidades de recompensa doble no utilizadas durante el día se reiniciarán a las 9:00 (GMT+8) del día siguiente, así que recuerda usarlas a tiempo～"
  },
  Activity_15791_ActivityName = {
    Text = "Estallido de Conocimiento"
  },
  Activity_15791_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Estallido de Conocimiento\", después de que el Guardián pase \"Preparación y afilado\", algunas recompensas de materiales se duplicarán, hasta 3 veces al día.\n2. Las oportunidades de recompensa doble no utilizadas durante el día se reiniciarán a las 9:00 (GMT+8) del día siguiente, así que recuerda usarlas a tiempo～"
  },
  Activity_15793_ActivityName = {
    Text = "Sombra de la ciudad lluviosa"
  },
  Activity_15793_ActivityPlot = {
    Text = "Cada noche lluviosa viene acompañada de decepción y soledad.\nAlgunos pierden el amor, otros pierden la dignidad.\nY algunos pierden la cabeza."
  },
  Activity_15793_ActivityTips = {
    Text = "<Title:Condiciones de participación>\nCompleta la \"Operación de investigación\" 2–9 (Normal) para participar.\n<Title:Evento de investigación>\nDurante el período del evento, se lanzará diariamente un nuevo evento de investigación en \"Sombras del pueblo lluvioso\". Los Guardianes de Secretos pueden desbloquear e investigar sin consumir inventario. Al completar el evento de investigación, se pueden obtener recompensas como Núcleo Puro, Medalla de investigación y Experiencia del Guardián de Secretos.\nTras finalizar el evento, el progreso de investigación de \"Sombras del pueblo lluvioso\" se conservará. Los Guardianes de Secretos pueden consumir Perlas de erosión en el Registro de la fuerza especial para desbloquear investigaciones no completadas. Completar eventos de investigación pendientes durante el período del evento también otorgará recompensas consistentes con las del evento.<Title:Recompensas por tiempo limitado>\nLas recompensas por tiempo limitado estarán disponibles durante el evento. Los Guardianes de Secretos pueden obtener Núcleo Puro, Piedra filosofal y Plata tras superar \"Sombras del pueblo lluvioso\" (modo Normal) y completar los eventos de investigación de \"Sombras del pueblo lluvioso\". Las recompensas por tiempo limitado solo están disponibles durante el período del evento y no se pueden completar ni reclamar una vez finalizado."
  },
  Activity_15793_UnlockConditionExplanation = {
    Text = "Se desbloquea tras completar Trama principal 2–9: Normal"
  },
  Activity_15797_ActivityName = {
    Text = "El Señor Durmiente"
  },
  Activity_15797_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"El Señor Durmiente\", los Guardianes pueden usar equipos predefinidos del sistema que incluyen a Tulu para experimentar los niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se permite ajustar los Cuerpos Despertados en la Formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío de nivel por primera vez, los jugadores pueden reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_15805_ActivityName = {
    Text = "Viaje por la ciudad neblinosa"
  },
  Activity_15805_ActivityTips = {
    Text = "Reglas del evento:\n1. Completa tareas para reclamar recompensas en Viaje por la ciudad neblinosa\n2. Viaje por la ciudad neblinosa permanece accesible de forma permanente\n3. Desbloquea el Archivo Premium para obtener recompensas adicionales al completar tareas\nNota: El Archivo Premium activado solo tiene efecto en este evento de Crónicas."
  },
  Activity_15809_ActivityName = {
    Text = "Poblillo Estelar (Expirado)"
  },
  Activity_15809_ActivityTips = {
    Text = "Reglas del evento:\nDespués de que el Guardián complete las tareas designadas, las recompensas se podrán reclamar en \"Brote Estelar\"."
  },
  Activity_15818_ActivityName = {
    Text = "Escultor (Expirado)"
  },
  Activity_15818_ActivityTips = {
    Text = "Reglas del evento:\nUna vez que el Guardián de Secretos complete las tareas designadas, podrá reclamar las recompensas en \"La Escultora.\""
  },
  Activity_15821_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_15821_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_15825_ActivityName = {
    Text = "Poema sin nombre (Expirado)"
  },
  Activity_15825_ActivityTips = {
    Text = "Reglas del evento:\nUna vez que el Guardián de Secretos complete las tareas designadas, podrá reclamar las recompensas en \"Poema Anónimo.\""
  },
  Activity_15828_ActivityName = {
    Text = "Ceremonia de ingreso"
  },
  Activity_15828_ActivityTips = {
    Text = "\nReglas del Evento:\n1. Los Guardián pueden recoger recompensas en \"Ceremonia de ingreso\" cuando su Nivel de Guardián alcance 5/15/25/35/45/55. \n2. La Experiencia del Guardián de Secretos se puede obtener superando etapas de la historia principal e interludios."
  },
  Activity_20344_ActivityName = {
    Text = "Primera vez sin luz"
  },
  Activity_20344_ActivityTips = {
    Text = [[
Reglas del evento:
1. Completa tareas para reclamar recompensas en Primera vez sin luz
2. Primera vez sin luz permanece accesible de forma permanente]]
  },
  Activity_20683_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_20683_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", después de que el Guardián pase \"Residuo dimensional\", algunas recompensas de materiales se duplicarán, hasta 3 veces al día.\n2. Las oportunidades de recompensa doble no utilizadas durante el día se reiniciarán a las 9:00 (GMT+8) del día siguiente, así que recuerda usarlas a tiempo～"
  },
  Activity_20684_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_20684_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", después de que el Guardián pase \"Garganta de Schwarzschild\", algunas recompensas de materiales se duplicarán, hasta 3 veces al día.\n2. Las oportunidades de recompensa doble no utilizadas durante el día se reiniciarán a las 9:00 (GMT+8) del día siguiente, así que recuerda usarlas a tiempo～"
  },
  Activity_20685_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_20685_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", después de que el Guardián pase \"Residuo orgánico\", algunas recompensas de materiales se duplicarán, hasta 3 veces al día.\n2. Las oportunidades de recompensa doble no utilizadas durante el día se reiniciarán a las 9:00 (GMT+8) del día siguiente, así que recuerda usarlas a tiempo～"
  },
  Activity_20686_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_20686_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", después de que el Guardián pase \"Ruinas de Ponape\", algunas recompensas de materiales se duplicarán, hasta 3 veces al día.\n2. Las oportunidades de recompensa doble no utilizadas durante el día se reiniciarán a las 9:00 (GMT+8) del día siguiente, así que recuerda usarlas a tiempo～"
  },
  Activity_20687_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_20687_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", después de que el Guardián pase \"Cluster caótico\", algunas recompensas de materiales se duplicarán, hasta 3 veces al día.\n2. Las oportunidades de recompensa doble no utilizadas durante el día se reiniciarán a las 9:00 (GMT+8) del día siguiente, así que recuerda usarlas a tiempo～"
  },
  Activity_20688_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_20688_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", después de que el Guardián pase \"Nido de gusanos\", algunas recompensas de materiales se duplicarán, hasta 3 veces al día.\n2. Las oportunidades de recompensa doble no utilizadas durante el día se reiniciarán a las 9:00 (GMT+8) del día siguiente, así que recuerda usarlas a tiempo～"
  },
  Activity_20689_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_20689_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", después de que el Guardián pase \"Residuo de las Abejas\", algunas recompensas de materiales se duplicarán, hasta 3 veces al día.\n2. Las oportunidades de recompensa doble no utilizadas durante el día se reiniciarán a las 9:00 (GMT+8) del día siguiente, así que recuerda usarlas a tiempo～"
  },
  Activity_20690_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_20690_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", después de que el Guardián pase \"Residuo turbio\", algunas recompensas de materiales se duplicarán, hasta 3 veces al día.\n2. Las oportunidades de recompensa doble no utilizadas durante el día se reiniciarán a las 9:00 (GMT+8) del día siguiente, así que recuerda usarlas a tiempo～"
  },
  Activity_20691_ActivityName = {
    Text = "La Bruja Cazacraneos"
  },
  Activity_20691_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"La Bruja Cazacraneos\", los Guardianes del secreto pueden usar equipos predefinidos del sistema que incluyen a Daffodil para experimentar niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se permiten ajustes en los Cuerpos Despertados de la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío del nivel por primera vez, los jugadores pueden reclamar recompensas de prueba en la interfaz del evento."
  },
  Activity_21502_ActivityName = {
    Text = "El Apóstol del Mar"
  },
  Activity_21502_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"El Apóstol del Mar\", los Guardianes pueden usar equipos predefinidos del sistema que incluyen a Miryam para experimentar los niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se permiten ajustes a los Cuerpos Despertados en la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío del nivel por primera vez, los jugadores pueden reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_21781_ActivityName = {
    Text = "Estudio a elección"
  },
  Activity_21781_ActivityPlot = {
    Text = "¡Completa tareas y reclama 1 Cuerpo Despertado SSR de \"Estudio de dominio\" o una Rueda del destino de \"Fase de Rotación\"!"
  },
  Activity_21781_ActivityTips = {
    Text = "Reglas del evento:\n1. Acumular 50 Despertares, iniciar sesión durante 3 días e iniciar sesión durante 7 días otorgará recompensas de \"Parque prototípico\". \"Parque prototípico\" se puede usar en \"Suministros: Consumibles\". Al usarlo, podrás seleccionar 1 Cuerpo Despertado específico de \"Estudio de dominio\" para Despertar.\n2. Acumular 300 Despertares, 1000 Despertares e iniciar sesión durante 30 días otorgará recompensas de \"Libro de rotación\". \"Libro de rotación\" se puede usar en \"Suministros: Consumibles\". Al usarlo, podrás seleccionar 1 Rueda del destino específica de \"Fase de Rotación\" para obtener."
  },
  Activity_22367_ActivityName = {
    Text = "Estallido de Conocimiento"
  },
  Activity_22367_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Estallido de Conocimiento\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Preparación y afilado\", sin límite diario."
  },
  Activity_23671_ActivityName = {
    Text = "Duelo Profundo"
  },
  Activity_23671_ActivityPlot = {
    Text = "Durante el evento, la Experiencia del Guardián de Secretos obtenida por el Guardián de Secretos a través de \"Inmersión fantasmal\" y \"Fase de Duelo\" se duplicará, con un límite diario aumentado a 480 puntos."
  },
  Activity_23671_ActivityTips = {
    Text = "\nReglas del evento:\n1. Durante el evento \"Inmersión fantasmal y Fase de Duelo\", el Guardián de Secretos recibirá el doble de Experiencia del Guardián de Secretos en \"Inmersión fantasmal\" y \"Fase de Duelo,\" con un límite diario aumentado a 480 puntos. Si la asignatura principal también está desbloqueada, la Experiencia del Guardián de Secretos obtenida por esta vía se duplicará de nuevo, con un límite diario que se mantiene en 480 puntos.\n2. La Experiencia del Guardián de Secretos doble no utilizada durante el día se reiniciará a las 9:00 AM (GMT+8) del día siguiente, así que recuerda usarla a tiempo, Guardián de Secretos～"
  },
  Activity_23693_ActivityName = {
    Text = "Descendiente Pálido"
  },
  Activity_23693_ActivityPlot = {
    Text = "Cuenta la leyenda que bajo Londinium existe una única Puerta.\nConduce al dominio de la Señora Pálida..."
  },
  Activity_23693_ActivityTips = {
    Text = "<Title:Condiciones de participación>\nLa participación estará disponible tras completar el modo normal de la Inmersión en la conciencia \"El Deseo del Caballero\".\n<Title:Eventos de investigación>\nDurante el período del evento, se lanzará diariamente un nuevo evento de investigación en \"Descendiente Pálido\". Los Guardianes de Secretos pueden desbloquear y realizar investigaciones sin consumir inventario, y completar los eventos de investigación otorgará recompensas como Núcleos Puros, Medallas de investigación y Experiencia del Guardián de Secretos.\nTras finalizar el evento, el progreso de investigación en \"Descendiente Pálido\" se conservará. Los Guardianes de Secretos pueden desbloquear investigaciones bloqueadas en la Inmersión en la conciencia consumiendo Perlas de erosión, y completar eventos de investigación pendientes durante el período del evento también otorgará recompensas de investigación consistentes con las disponibles durante el evento.<Title:Recompensas por tiempo limitado>\nLas recompensas por tiempo limitado estarán disponibles durante el período del evento. Los Guardianes de Secretos pueden recibir las recompensas de Cierre negro y Plata tras completar el modo normal de \"Descendiente Pálido\" y finalizar sus eventos de investigación. Las recompensas por tiempo limitado solo están disponibles durante el evento y no se pueden completar ni reclamar una vez finalizado."
  },
  Activity_23693_UnlockConditionExplanation = {
    Text = "Pasa la Inmersión en la conciencia \"El Deseo del Caballero\" para desbloquear"
  },
  Activity_23723_ActivityName = {
    Text = "Tormenta inminente"
  },
  Activity_23723_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento, el Capítulo 5 de la Operación de investigación estará temporalmente cerrado. El Posse \"Obsesión eterna\" se podrá obtener temporalmente al pasar el Capítulo 4 de la Operación de investigación.\n2. Tras finalizar el evento, el Capítulo 5 de la Operación de investigación se reabrirá y el Posse \"Obsesión eterna\" volverá a requerir pasar el Capítulo 5 de la Operación de investigación.\n3. Además, todas las Recompensas de logro del Capítulo 5 obtenidas previamente, los Logros de Nivel, las recompensas de exploración y las Recompensas por completar se conservarán. Cuando se reabra (actualmente previsto para el 27 de diciembre), el progreso completado relacionado se mantendrá en la medida de lo posible, por lo que no será necesario repetirlo."
  },
  Activity_23870_ActivityName = {
    Text = "Fase de deducción"
  },
  Activity_23870_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento, completa las misiones del evento para recibir recompensas.\n2. Una vez finalizado el evento, las recompensas no reclamadas ya no podrán ser reclamadas. Guardianes de Secretos, recuerden reclamarlas a tiempo～"
  },
  Activity_23936_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_23936_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Residuo de las Abejas\", sin límite diario."
  },
  Activity_23937_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_23937_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% extra de recompensa de materiales (excluyendo Experiencia del Guardián de Secretos y Rosa Dorada) al investigar o Repetir en \"Cluster caótico\", sin límite diario."
  },
  Activity_23938_ActivityName = {
    Text = "Duelo Profundo"
  },
  Activity_23938_ActivityPlot = {
    Text = "Durante el evento, la Experiencia del Guardián de Secretos obtenida por el Guardián de Secretos a través de \"Inmersión fantasmal\" y \"Fase de Duelo\" se duplicará, con un límite diario aumentado a 480 puntos."
  },
  Activity_23938_ActivityTips = {
    Text = "\nReglas del evento:\n1. Durante el evento \"Inmersión fantasmal y Fase de Duelo\", el Guardián de Secretos recibirá el doble de Experiencia del Guardián de Secretos en \"Inmersión fantasmal\" y \"Fase de Duelo,\" con un límite diario aumentado a 480 puntos. Si la asignatura principal también está desbloqueada, la Experiencia del Guardián de Secretos obtenida por esta vía se duplicará de nuevo, con un límite diario que se mantiene en 480 puntos.\n2. La Experiencia del Guardián de Secretos doble no utilizada durante el día se reiniciará a las 9:00 AM (GMT+8) del día siguiente, así que recuerda usarla a tiempo, Guardián de Secretos～"
  },
  Activity_23939_ActivityName = {
    Text = "Duelo Profundo"
  },
  Activity_23939_ActivityPlot = {
    Text = "Durante el evento, la Experiencia del Guardián de Secretos obtenida por el Guardián de Secretos a través de \"Inmersión fantasmal\" y \"Fase de Duelo\" se duplicará, con un límite diario aumentado a 480 puntos."
  },
  Activity_23939_ActivityTips = {
    Text = "\nReglas del evento:\n1. Durante el evento \"Inmersión fantasmal y Fase de Duelo\", el Guardián de Secretos recibirá el doble de Experiencia del Guardián de Secretos en \"Inmersión fantasmal\" y \"Fase de Duelo,\" con un límite diario aumentado a 480 puntos. Si la asignatura principal también está desbloqueada, la Experiencia del Guardián de Secretos obtenida por esta vía se duplicará de nuevo, con un límite diario que se mantiene en 480 puntos.\n2. La Experiencia del Guardián de Secretos doble no utilizada durante el día se reiniciará a las 9:00 AM (GMT+8) del día siguiente, así que recuerda usarla a tiempo, Guardián de Secretos～"
  },
  Activity_23940_ActivityName = {
    Text = "Estallido de Conocimiento"
  },
  Activity_23940_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Estallido de Conocimiento\", después de que el Guardián pase \"Preparación y afilado\", algunas recompensas de materiales se duplicarán, hasta 3 veces al día.\n2. Las oportunidades de recompensa doble no utilizadas durante el día se reiniciarán a las 9:00 (GMT+8) del día siguiente, así que recuerda usarlas a tiempo～"
  },
  Activity_23941_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_23941_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% extra de recompensa de materiales (excluyendo Experiencia del Guardián de Secretos y Rosa Dorada) al investigar o Repetir en \"Garganta de Schwarzschild\", sin límite diario."
  },
  Activity_23942_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_23942_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", después de que el Guardián pase \"Nido de gusanos\", algunas recompensas de materiales se duplicarán, hasta 3 veces al día.\n2. Las oportunidades de recompensa doble no utilizadas durante el día se reiniciarán a las 9:00 (GMT+8) del día siguiente, así que recuerda usarlas a tiempo～"
  },
  Activity_23943_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_23943_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Residuo dimensional\", sin límite diario."
  },
  Activity_23944_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_23944_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Residuo orgánico\", sin límite diario."
  },
  Activity_23945_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_23945_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", después de que el Guardián pase \"Residuo turbio\", algunas recompensas de materiales se duplicarán, hasta 3 veces al día.\n2. Las oportunidades de recompensa doble no utilizadas durante el día se reiniciarán a las 9:00 (GMT+8) del día siguiente, así que recuerda usarlas a tiempo～"
  },
  Activity_23946_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_23946_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Residuo dimensional\", sin límite diario."
  },
  Activity_23947_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_23947_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Ruinas de Ponape\", sin límite diario."
  },
  Activity_23948_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_23948_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Cluster caótico\", sin límite diario."
  },
  Activity_23949_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_23949_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Residuo turbio\", sin límite diario."
  },
  Activity_23950_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_23950_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Residuo de las Abejas\", sin límite diario."
  },
  Activity_23951_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_23951_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Cluster caótico\", sin límite diario."
  },
  Activity_23953_ActivityName = {
    Text = "Duelo Profundo"
  },
  Activity_23953_ActivityPlot = {
    Text = "Durante el evento, la Experiencia del Guardián de Secretos obtenida por el Guardián de Secretos a través de \"Inmersión fantasmal\" y \"Fase de Duelo\" se duplicará, con un límite diario aumentado a 480 puntos."
  },
  Activity_23953_ActivityTips = {
    Text = "\nReglas del evento:\n1. Durante el evento \"Inmersión fantasmal y Fase de Duelo\", el Guardián de Secretos recibirá el doble de Experiencia del Guardián de Secretos en \"Inmersión fantasmal\" y \"Fase de Duelo,\" con un límite diario aumentado a 480 puntos. Si la asignatura principal también está desbloqueada, la Experiencia del Guardián de Secretos obtenida por esta vía se duplicará de nuevo, con un límite diario que se mantiene en 480 puntos.\n2. La Experiencia del Guardián de Secretos doble no utilizada durante el día se reiniciará a las 9:00 AM (GMT+8) del día siguiente, así que recuerda usarla a tiempo, Guardián de Secretos～"
  },
  Activity_23954_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_23954_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Cluster caótico\", sin límite diario."
  },
  Activity_23955_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_23955_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% extra de recompensa de materiales (excluyendo Experiencia del Guardián de Secretos y Rosa Dorada) al investigar o Repetir en \"Residuo de las Abejas\", sin límite diario."
  },
  Activity_23956_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_23956_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Ruinas de Ponape\", sin límite diario."
  },
  Activity_23957_ActivityName = {
    Text = "Estallido de Conocimiento"
  },
  Activity_23957_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Estallido de Conocimiento\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Preparación y afilado\", sin límite diario."
  },
  Activity_23958_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_23958_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Residuo orgánico\", sin límite diario."
  },
  Activity_23959_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_23959_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Garganta de Schwarzschild\", sin límite diario."
  },
  Activity_23960_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_23960_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Ruinas de Ponape\", sin límite diario."
  },
  Activity_23961_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_23961_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Cluster caótico\", sin límite diario."
  },
  Activity_23962_ActivityName = {
    Text = "Estallido de Conocimiento"
  },
  Activity_23962_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Estallido de Conocimiento\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Preparación y afilado\", sin límite diario."
  },
  Activity_23963_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_23963_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Residuo de las Abejas\", sin límite diario."
  },
  Activity_23964_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_23964_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Residuo dimensional\", sin límite diario."
  },
  Activity_23965_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_23965_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Cluster caótico\", sin límite diario."
  },
  Activity_23966_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_23966_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Residuo dimensional\", sin límite diario."
  },
  Activity_23967_ActivityName = {
    Text = "Duelo Profundo"
  },
  Activity_23967_ActivityPlot = {
    Text = "Durante el evento, la Experiencia del Guardián de Secretos obtenida por el Guardián de Secretos a través de \"Inmersión fantasmal\" y \"Fase de Duelo\" se duplicará, con un límite diario aumentado a 480 puntos."
  },
  Activity_23967_ActivityTips = {
    Text = "\nReglas del evento:\n1. Durante el evento \"Inmersión fantasmal y Fase de Duelo\", el Guardián de Secretos recibirá el doble de Experiencia del Guardián de Secretos en \"Inmersión fantasmal\" y \"Fase de Duelo,\" con un límite diario aumentado a 480 puntos. Si la asignatura principal también está desbloqueada, la Experiencia del Guardián de Secretos obtenida por esta vía se duplicará de nuevo, con un límite diario que se mantiene en 480 puntos.\n2. La Experiencia del Guardián de Secretos doble no utilizada durante el día se reiniciará a las 9:00 AM (GMT+8) del día siguiente, así que recuerda usarla a tiempo, Guardián de Secretos～"
  },
  Activity_23968_ActivityName = {
    Text = "Estallido de Conocimiento"
  },
  Activity_23968_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Estallido de Conocimiento\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Preparación y afilado\", sin límite diario."
  },
  Activity_23969_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_23969_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Garganta de Schwarzschild\", sin límite diario."
  },
  Activity_23970_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_23970_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Residuo de las Abejas\", sin límite diario."
  },
  Activity_23971_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_23971_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Residuo dimensional\", sin límite diario."
  },
  Activity_23972_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_23972_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Nido de gusanos\", sin límite diario."
  },
  Activity_23973_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_23973_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% extra de recompensa de materiales (excluyendo Experiencia del Guardián de Secretos y Rosa Dorada) al investigar o Repetir en \"Residuo turbio\", sin límite diario."
  },
  Activity_23974_ActivityName = {
    Text = "Estallido de Conocimiento"
  },
  Activity_23974_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Estallido de Conocimiento\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Preparación y afilado\", sin límite diario."
  },
  Activity_23975_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_23975_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", después de que el Guardián pase \"Residuo orgánico\", algunas recompensas de materiales se duplicarán, hasta 3 veces al día.\n2. Las oportunidades de recompensa doble no utilizadas durante el día se reiniciarán a las 9:00 (GMT+8) del día siguiente, así que recuerda usarlas a tiempo～"
  },
  Activity_23976_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_23976_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Residuo de las Abejas\", sin límite diario."
  },
  Activity_23977_ActivityName = {
    Text = "Estética de la alquimia"
  },
  Activity_23977_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Estética de la alquimia\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Búsqueda de cupones de oro\", sin límite diario."
  },
  Activity_23978_ActivityName = {
    Text = "Estallido de Conocimiento"
  },
  Activity_23978_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Estallido de Conocimiento\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Preparación y afilado\", sin límite diario."
  },
  Activity_23979_ActivityName = {
    Text = "Estética de la alquimia"
  },
  Activity_23979_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Estética de la alquimia\", después de que el Guardián pase \"Búsqueda de cupones de oro\", algunas recompensas de materiales se duplicarán, hasta 3 veces al día.\n2. Las oportunidades de recompensa doble no utilizadas durante el día se reiniciarán a las 9:00 (GMT+8) del día siguiente, así que recuerda usarlas a tiempo～"
  },
  Activity_23980_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_23980_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", después de que el Guardián pase \"Cluster caótico\", algunas recompensas de materiales se duplicarán, hasta 3 veces al día.\n2. Las oportunidades de recompensa doble no utilizadas durante el día se reiniciarán a las 9:00 (GMT+8) del día siguiente, así que recuerda usarlas a tiempo～"
  },
  Activity_23981_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_23981_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Residuo dimensional\", sin límite diario."
  },
  Activity_23982_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_23982_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Nido de gusanos\", sin límite diario."
  },
  Activity_23983_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_23983_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", después de que el Guardián pase \"Residuo dimensional\", algunas recompensas de materiales se duplicarán, hasta 3 veces al día.\n2. Las oportunidades de recompensa doble no utilizadas durante el día se reiniciarán a las 9:00 (GMT+8) del día siguiente, así que recuerda usarlas a tiempo～"
  },
  Activity_23984_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_23984_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Nido de gusanos\", sin límite diario."
  },
  Activity_23985_ActivityName = {
    Text = "Estallido de Conocimiento"
  },
  Activity_23985_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Estallido de Conocimiento\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Preparación y afilado\", sin límite diario."
  },
  Activity_23986_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_23986_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Residuo turbio\", sin límite diario."
  },
  Activity_23987_ActivityName = {
    Text = "Estallido de Conocimiento"
  },
  Activity_23987_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Estallido de Conocimiento\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Preparación y afilado\", sin límite diario."
  },
  Activity_23988_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_23988_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Residuo turbio\", sin límite diario."
  },
  Activity_23989_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_23989_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Nido de gusanos\", sin límite diario."
  },
  Activity_23990_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_23990_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Garganta de Schwarzschild\", sin límite diario."
  },
  Activity_23991_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_23991_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Nido de gusanos\", sin límite diario."
  },
  Activity_23992_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_23992_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Residuo de las Abejas\", sin límite diario."
  },
  Activity_23993_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_23993_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Residuo orgánico\", sin límite diario."
  },
  Activity_23994_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_23994_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Cluster caótico\", sin límite diario."
  },
  Activity_23995_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_23995_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Garganta de Schwarzschild\", sin límite diario."
  },
  Activity_23996_ActivityName = {
    Text = "Duelo Profundo"
  },
  Activity_23996_ActivityPlot = {
    Text = "Durante el evento, la Experiencia del Guardián de Secretos obtenida por el Guardián de Secretos a través de \"Inmersión fantasmal\" y \"Fase de Duelo\" se duplicará, con un límite diario aumentado a 480 puntos."
  },
  Activity_23996_ActivityTips = {
    Text = "\nReglas del evento:\n1. Durante el evento \"Inmersión fantasmal y Fase de Duelo\", el Guardián de Secretos recibirá el doble de Experiencia del Guardián de Secretos en \"Inmersión fantasmal\" y \"Fase de Duelo,\" con un límite diario aumentado a 480 puntos. Si la asignatura principal también está desbloqueada, la Experiencia del Guardián de Secretos obtenida por esta vía se duplicará de nuevo, con un límite diario que se mantiene en 480 puntos.\n2. La Experiencia del Guardián de Secretos doble no utilizada durante el día se reiniciará a las 9:00 AM (GMT+8) del día siguiente, así que recuerda usarla a tiempo, Guardián de Secretos～"
  },
  Activity_23997_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_23997_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Ruinas de Ponape\", sin límite diario."
  },
  Activity_23998_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_23998_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% extra de recompensa de materiales (excluyendo Experiencia del Guardián de Secretos y Rosa Dorada) al investigar o Repetir en \"Residuo orgánico\", sin límite diario."
  },
  Activity_23999_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_23999_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Garganta de Schwarzschild\", sin límite diario."
  },
  Activity_24000_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_24000_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Residuo de las Abejas\", sin límite diario."
  },
  Activity_24001_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_24001_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Cluster caótico\", sin límite diario."
  },
  Activity_24002_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_24002_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Residuo orgánico\", sin límite diario."
  },
  Activity_24003_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_24003_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Nido de gusanos\", sin límite diario."
  },
  Activity_24004_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_24004_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Residuo dimensional\", sin límite diario."
  },
  Activity_24005_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_24005_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Garganta de Schwarzschild\", sin límite diario."
  },
  Activity_24006_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_24006_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Ruinas de Ponape\", sin límite diario."
  },
  Activity_24007_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_24007_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", después de que el Guardián pase \"Ruinas de Ponape\", algunas recompensas de materiales se duplicarán, hasta 3 veces al día.\n2. Las oportunidades de recompensa doble no utilizadas durante el día se reiniciarán a las 9:00 (GMT+8) del día siguiente, así que recuerda usarlas a tiempo～"
  },
  Activity_24009_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_24009_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Residuo orgánico\", sin límite diario."
  },
  Activity_24010_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_24010_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Residuo turbio\", sin límite diario."
  },
  Activity_24011_ActivityName = {
    Text = "Estallido de Conocimiento"
  },
  Activity_24011_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Estallido de Conocimiento\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Preparación y afilado\", sin límite diario."
  },
  Activity_24012_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_24012_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Residuo orgánico\", sin límite diario."
  },
  Activity_24013_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_24013_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Garganta de Schwarzschild\", sin límite diario."
  },
  Activity_24014_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_24014_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Residuo turbio\", sin límite diario."
  },
  Activity_24015_ActivityName = {
    Text = "Estallido de Conocimiento"
  },
  Activity_24015_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Estallido de Conocimiento\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Preparación y afilado\", sin límite diario."
  },
  Activity_24016_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_24016_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Residuo de las Abejas\", sin límite diario."
  },
  Activity_24017_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_24017_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Garganta de Schwarzschild\", sin límite diario."
  },
  Activity_24018_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_24018_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Residuo turbio\", sin límite diario."
  },
  Activity_24019_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_24019_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", después de que el Guardián pase \"Residuo de las Abejas\", algunas recompensas de materiales se duplicarán, hasta 3 veces al día.\n2. Las oportunidades de recompensa doble no utilizadas durante el día se reiniciarán a las 9:00 (GMT+8) del día siguiente, así que recuerda usarlas a tiempo～"
  },
  Activity_24020_ActivityName = {
    Text = "Estallido de Conocimiento"
  },
  Activity_24020_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Estallido de Conocimiento\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Preparación y afilado\", sin límite diario."
  },
  Activity_24021_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_24021_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Ruinas de Ponape\", sin límite diario."
  },
  Activity_24022_ActivityName = {
    Text = "Estallido de Conocimiento"
  },
  Activity_24022_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Estallido de Conocimiento\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Preparación y afilado\", sin límite diario."
  },
  Activity_24023_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_24023_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", después de que el Guardián pase \"Garganta de Schwarzschild\", algunas recompensas de materiales se duplicarán, hasta 3 veces al día.\n2. Las oportunidades de recompensa doble no utilizadas durante el día se reiniciarán a las 9:00 (GMT+8) del día siguiente, así que recuerda usarlas a tiempo～"
  },
  Activity_24025_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_24025_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Ruinas de Ponape\", sin límite diario."
  },
  Activity_24026_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_24026_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% extra de recompensa de materiales (excluyendo Experiencia del Guardián de Secretos y Rosa Dorada) al investigar o Repetir en \"Nido de gusanos\", sin límite diario."
  },
  Activity_24027_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_24027_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Nido de gusanos\", sin límite diario."
  },
  Activity_24028_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_24028_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Residuo orgánico\", sin límite diario."
  },
  Activity_24029_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_24029_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Garganta de Schwarzschild\", sin límite diario."
  },
  Activity_24030_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_24030_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Residuo turbio\", sin límite diario."
  },
  Activity_24031_ActivityName = {
    Text = "Estallido de Conocimiento"
  },
  Activity_24031_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Estallido de Conocimiento\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Preparación y afilado\", sin límite diario."
  },
  Activity_24032_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_24032_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Residuo de las Abejas\", sin límite diario."
  },
  Activity_24033_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_24033_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Residuo orgánico\", sin límite diario."
  },
  Activity_24034_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_24034_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Ruinas de Ponape\", sin límite diario."
  },
  Activity_24035_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_24035_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Nido de gusanos\", sin límite diario."
  },
  Activity_24036_ActivityName = {
    Text = "Duelo Profundo"
  },
  Activity_24036_ActivityPlot = {
    Text = "Durante el evento, la Experiencia del Guardián de Secretos obtenida por el Guardián de Secretos a través de \"Inmersión fantasmal\" y \"Fase de Duelo\" se duplicará, con un límite diario aumentado a 480 puntos."
  },
  Activity_24036_ActivityTips = {
    Text = "\nReglas del evento:\n1. Durante el evento \"Inmersión fantasmal y Fase de Duelo\", el Guardián de Secretos recibirá el doble de Experiencia del Guardián de Secretos en \"Inmersión fantasmal\" y \"Fase de Duelo,\" con un límite diario aumentado a 480 puntos. Si la asignatura principal también está desbloqueada, la Experiencia del Guardián de Secretos obtenida por esta vía se duplicará de nuevo, con un límite diario que se mantiene en 480 puntos.\n2. La Experiencia del Guardián de Secretos doble no utilizada durante el día se reiniciará a las 9:00 AM (GMT+8) del día siguiente, así que recuerda usarla a tiempo, Guardián de Secretos～"
  },
  Activity_24037_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_24037_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% extra de recompensa de materiales (excluyendo Experiencia del Guardián de Secretos y Rosa Dorada) al investigar o Repetir en \"Residuo dimensional\", sin límite diario."
  },
  Activity_24038_ActivityName = {
    Text = "Duelo Profundo"
  },
  Activity_24038_ActivityPlot = {
    Text = "Durante el evento, la Experiencia del Guardián de Secretos obtenida por el Guardián de Secretos a través de \"Inmersión fantasmal\" y \"Fase de Duelo\" se duplicará, con un límite diario aumentado a 480 puntos."
  },
  Activity_24038_ActivityTips = {
    Text = "\nReglas del evento:\n1. Durante el evento \"Inmersión fantasmal y Fase de Duelo\", el Guardián de Secretos recibirá el doble de Experiencia del Guardián de Secretos en \"Inmersión fantasmal\" y \"Fase de Duelo,\" con un límite diario aumentado a 480 puntos. Si la asignatura principal también está desbloqueada, la Experiencia del Guardián de Secretos obtenida por esta vía se duplicará de nuevo, con un límite diario que se mantiene en 480 puntos.\n2. La Experiencia del Guardián de Secretos doble no utilizada durante el día se reiniciará a las 9:00 AM (GMT+8) del día siguiente, así que recuerda usarla a tiempo, Guardián de Secretos～"
  },
  Activity_24039_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_24039_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Nido de gusanos\", sin límite diario."
  },
  Activity_24040_ActivityName = {
    Text = "Estallido de Conocimiento"
  },
  Activity_24040_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Estallido de Conocimiento\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Preparación y afilado\", sin límite diario."
  },
  Activity_24041_ActivityName = {
    Text = "Estallido de Conocimiento"
  },
  Activity_24041_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Estallido de Conocimiento\", los Guardianes de Secretos recibirán un 50% extra de recompensa de Elixir de Gnosis al investigar o Repetir en \"Preparación y afilado\", sin límite diario."
  },
  Activity_24042_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_24042_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Residuo dimensional\", sin límite diario."
  },
  Activity_24043_ActivityName = {
    Text = "Estallido de Conocimiento"
  },
  Activity_24043_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Estallido de Conocimiento\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Preparación y afilado\", sin límite diario."
  },
  Activity_24044_ActivityName = {
    Text = "Estética de la alquimia"
  },
  Activity_24044_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Estética de la alquimia\", los Guardianes de Secretos recibirán un 50% extra de recompensa de Rosa Dorada al investigar o Repetir en \"Búsqueda de cupones de oro\", sin límite diario."
  },
  Activity_24045_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_24045_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Cluster caótico\", sin límite diario."
  },
  Activity_24046_ActivityName = {
    Text = "Estallido de Conocimiento"
  },
  Activity_24046_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Estallido de Conocimiento\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Preparación y afilado\", sin límite diario."
  },
  Activity_24047_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_24047_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% extra de recompensa de materiales (excluyendo Experiencia del Guardián de Secretos y Rosa Dorada) al investigar o Repetir en \"Ruinas de Ponape\", sin límite diario."
  },
  Activity_24049_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_24049_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Residuo orgánico\", sin límite diario."
  },
  Activity_24050_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_24050_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Ruinas de Ponape\", sin límite diario."
  },
  Activity_24051_ActivityName = {
    Text = "Entrenamiento Intensivo"
  },
  Activity_24051_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Entrenamiento Intensivo\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Cluster caótico\", sin límite diario."
  },
  Activity_24052_ActivityName = {
    Text = "Estallido de Conocimiento"
  },
  Activity_24052_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Estallido de Conocimiento\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Preparación y afilado\", sin límite diario."
  },
  Activity_24053_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_24053_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Residuo turbio\", sin límite diario."
  },
  Activity_24054_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_24054_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% extra de recompensa (excluyendo Experiencia del Guardián de Secretos) al investigar o Repetir en \"Residuo turbio\", sin límite diario."
  },
  Activity_24055_ActivityName = {
    Text = "Escena de ascenso"
  },
  Activity_24055_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Escena de ascenso\", los Guardianes de Secretos recibirán un 50% de recompensa extra (excluyendo Experiencia del Guardián de Secretos) al investigar o Reproducir en \"Residuo dimensional\", sin límite diario."
  },
  Activity_24194_ActivityName = {
    Text = "La Dama Carmesí"
  },
  Activity_24194_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"La Dama Carmesí\", los Guardianes pueden usar el equipo predefinido del sistema que contiene a Sorel para experimentar los niveles designados de forma ilimitada.\nLos Cuerpos Despertados en la Formación no se pueden ajustar durante los niveles del evento.\n<Title:Recompensas del evento>\nTras completar un desafío de nivel por primera vez, se puede reclamar una recompensa de demostración en la interfaz del evento."
  },
  Activity_24195_ActivityName = {
    Text = "La Flor de Lodo"
  },
  Activity_24195_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"La Flor de Lodo\", los Guardianes del secreto pueden usar equipos predefinidos del sistema que incluyen a Lily para experimentar niveles designados de forma ilimitada.\nAl jugar los niveles del evento, no se permiten ajustes en los Cuerpos Despertados de la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío del nivel por primera vez, los jugadores pueden reclamar recompensas de prueba en la interfaz del evento."
  },
  Activity_24992_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_24992_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_25011_ActivityName = {
    Text = "Un paso de distancia"
  },
  Activity_25011_ActivityPlot = {
    Text = "Das un paso adelante y cruzas a otro tiempo y espacio."
  },
  Activity_25011_ActivityTips = {
    Text = "<Title:Condiciones de participación>\nCompleta el modo Normal de la Inmersión en la conciencia \"El Deseo del Caballero\" para participar.\n<Title:Evento de investigación>\nDurante el período del evento, se lanzará diariamente un nuevo evento de investigación de \"Un paso de distancia\". Los Guardianes de Secretos pueden desbloquear e investigar sin consumir inventario. Al completar el evento de investigación, se pueden obtener recompensas como Núcleo Puro, Medalla de investigación y Experiencia del Guardián de Secretos.\nTras finalizar el evento, el progreso de investigación de \"Un paso de distancia\" se conservará, y los Guardianes de Secretos pueden consumir Perlas de erosión en la Inmersión en la conciencia para desbloquear investigaciones no completadas. Completar eventos de investigación pendientes durante el período del evento también otorgará recompensas consistentes con las del evento.<Title:Recompensas por tiempo limitado>\nLas recompensas por tiempo limitado estarán disponibles durante el evento. Los Guardianes de Secretos pueden obtener Dulce de la suerte y Plata tras superar \"Un paso de distancia\" en modo Normal y completar sus eventos de investigación. Las recompensas por tiempo limitado solo están disponibles durante el período del evento y no se pueden completar ni reclamar una vez finalizado."
  },
  Activity_25011_UnlockConditionExplanation = {
    Text = "Pasa la Inmersión en la conciencia \"El Deseo del Caballero\" para desbloquear"
  },
  Activity_25012_ActivityName = {
    Text = "Himno a la Rosa"
  },
  Activity_25012_ActivityPlot = {
    Text = "Damas y caballeros.\nLa noche tranquila ha comenzado, preparen sus bebidas.\nEs una historia larga, déjennos contarla lentamente"
  },
  Activity_25012_ActivityTips = {
    Text = "<Title:Condiciones de participación>\nCompleta la \"Operación de investigación\" 2–9 (Normal) para participar.\n<Title:Evento de investigación>\nDurante el período del evento, se lanzará diariamente un nuevo evento de investigación de \"Himno a la Rosa\". Los Guardianes de Secretos pueden desbloquear e investigar sin consumir inventario. Al completar el evento de investigación, se pueden obtener recompensas como Núcleo Puro, Medalla de investigación y Experiencia del Guardián de Secretos.\nTras finalizar el evento, el progreso de investigación de \"Himno a la Rosa\" se conservará, y los Guardianes de Secretos pueden consumir Perlas de erosión en el Registro de la fuerza especial para desbloquear investigaciones no completadas. Completar eventos de investigación pendientes durante el período del evento también otorgará recompensas consistentes con las del evento.<Title:Recompensas por tiempo limitado>\nLas recompensas por tiempo limitado estarán disponibles durante el evento. Los Guardianes de Secretos pueden obtener Núcleo Puro, Piedra filosofal y Plata tras superar \"Himno a la Rosa\" (modo Normal) y completar los eventos de investigación de \"Himno a la Rosa\". Las recompensas por tiempo limitado solo están disponibles durante el período del evento y no se pueden completar ni reclamar una vez finalizado."
  },
  Activity_25012_UnlockConditionExplanation = {
    Text = "Se desbloquea tras completar Trama principal 2–9: Normal"
  },
  Activity_34754_ActivityName = {
    Text = "La magia de la historia"
  },
  Activity_34754_ActivityTips = {
    Text = "<Title:Condiciones de participación>\nCompleta \"Operación de investigación\" 2–9 (Normal) para participar.\n<Title:Evento de investigación>\nDurante el período del evento, se lanzará diariamente un nuevo evento de investigación de \"La magia de la historia\". Los Guardián pueden desbloquear e investigar sin consumir inventario. Tras completar el evento de investigación, se pueden obtener recompensas como Núcleo Puro, Medalla de investigación y Experiencia del Guardián de Secretos.\nDespués de que termine el evento, el progreso de investigación de \"La magia de la historia\" se conservará. Los Guardián pueden consumir Perla de erosión en el Registro de la fuerza especial para desbloquear investigaciones sin completar. Completar eventos de investigación sin completar durante el período del evento también otorgará recompensas consistentes con las del evento.<Title:Recompensas por tiempo limitado>\nHabrá recompensas por tiempo limitado durante el evento. ¡Los Guardián pueden obtener Núcleo Puro, Piedra Filosofal y Plata tras superar \"La magia de la historia\" (modo Normal) y completar sus eventos de investigación! Las recompensas por tiempo limitado solo están disponibles durante el período del evento y no se pueden completar ni reclamar después de que termine el evento."
  },
  Activity_34755_ActivityName = {
    Text = "La magia de la historia"
  },
  Activity_34755_ActivityTips = {
    Text = "<Title:Resumen del evento>\n1. Durante el evento, el modo de juego \"Misterio del guion\" estará disponible por tiempo limitado, ¡y \"Registro de la fuerza especial: La magia de la historia\" se desbloqueará gratis!\n\n<Title:Misterio del guion>\n\"Misterio del guion\" contiene 9 niveles de dificultad, recomendados para niveles del 30 al 70. Los niveles de dificultad más altos se desbloquean tras completar los inferiores.\nCada desafío requiere consumir Morfina *60, y al completar cada fase obtendrás la moneda del evento \"Inspiración errante\". ¡Cuanto mayor sea la dificultad, más \"Inspiración errante\" podrás obtener!\n\"Inspiración errante\" se puede canjear por una gran cantidad de materiales de entrenamiento de Despertados en la \"Tienda de guiones mágicos\", y también se puede canjear por la Rueda del destino SR exclusiva del evento \"Magia de 35 mm\", que podría volver a publicarse o incluirse en los despertares permanentes en el futuro.\nDurante cada desafío, además del jefe, los enemigos, eventos y mapas pueden variar, ¡y pueden aparecer más Reliquias en los niveles!\nPuedes usar la ayuda de Exalumnos en \"Misterio del guion\".\n\n<Title:Resonancia y logros>\nAl consumir \"Corazón de la interpretación\" y activar \"Resonancia: Contraseña del director\", los Guardianes del secreto pueden volverse más fuertes en \"Misterio del guion\", facilitando los desafíos.\nLos Guardianes del secreto pueden obtener \"Corazón de la interpretación\" al conseguir logros del evento, y además, ¡también pueden recibir el avatar exclusivo del evento \"Por la Llave de Plata: Lily\" mediante estos logros!\n\n<Title:Registro de la fuerza especial>\nDurante el evento, se publicará diariamente un nuevo evento de Operación de investigación de \"La magia de la historia\", y los Guardianes del secreto podrán desbloquear Operaciones de investigación sin consumir recursos; al completar el evento de Operación de investigación, se obtendrán recompensas como Núcleo Puro, Medallas de investigación y Experiencia del Guardián de Secretos.\nUna vez finalizado el evento, se conservará el progreso de Operación de investigación de \"La magia de la historia\", y los Guardianes del secreto podrán usar Perla de erosión para desbloquear las Operaciones de investigación que aún no hayan completado. Completar las Operaciones de investigación que quedaron inconclusas durante el evento seguirá otorgando las mismas recompensas que durante el evento.\nSe publicarán recompensas de logros por tiempo limitado durante el evento. ¡Los Guardianes del secreto pueden recibir recompensas de Núcleo de plata en los logros del evento tras completar el modo regular de \"La magia de la historia\" y los eventos de Operación de investigación! Las recompensas de logros solo estarán disponibles durante el evento; no se podrán completar ni reclamar una vez finalizado el evento.\n"
  },
  Activity_34764_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34765_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34766_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34767_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34768_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34769_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34770_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34771_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34772_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34773_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34774_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34775_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34776_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34777_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34778_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34779_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34780_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34781_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34782_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34783_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34784_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34785_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34786_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34787_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34788_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34789_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34790_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34791_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34792_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34793_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34794_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34795_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34796_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34797_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34798_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34799_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34800_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34801_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34802_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34803_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34804_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34805_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34806_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34807_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34808_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34809_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34810_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34811_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34812_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34813_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34814_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34815_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34816_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34817_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34818_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34819_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34820_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34821_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34822_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34823_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34824_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34825_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34826_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34827_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_34828_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_35844_ActivityName = {
    Text = "Dama de las profundidades"
  },
  Activity_35844_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"La Dama de las Profundidades\", los Guardianes pueden usar el equipo preestablecido del sistema que contiene a Murphy para experimentar etapas designadas de forma indefinida.\nLos Cuerpos Despertados en la Formación no se pueden ajustar durante las etapas del evento.\n<Title:Recompensas del evento>\nTras completar el desafío de etapa por primera vez, se puede reclamar una recompensa de demostración en la interfaz del evento."
  },
  Activity_35983_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_35983_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_36841_ActivityName = {
    Text = "Todo sigue como siempre"
  },
  Activity_36841_ActivityPlot = {
    Text = "Este es un día simple y feliz para Aurita. Este es cada uno de sus días."
  },
  Activity_36841_ActivityTips = {
    Text = "<Title:Condiciones de participación>\nCompleta el modo Normal de la Inmersión en la conciencia \"El Deseo del Caballero\" para participar.\n<Title:Evento de investigación>\nDurante el período del evento, los Guardianes de Secretos pueden desbloquear e investigar sin consumir inventario. Al completar el evento de investigación, se pueden obtener recompensas como Núcleo Puro, Medalla de investigación y Experiencia del Guardián de Secretos.\nTras finalizar el evento, el progreso de investigación de \"Todo sigue como siempre\" se conservará. Los Guardianes de Secretos pueden consumir Perlas de erosión en la Inmersión en la conciencia para desbloquear investigaciones no completadas. Completar eventos de investigación pendientes durante el período del evento también otorgará recompensas consistentes con las del evento.<Title:Recompensas por tiempo limitado>\nLas recompensas por tiempo limitado estarán disponibles durante el evento. Los Guardianes de Secretos pueden obtener Cierre negro y Plata tras superar \"Todo sigue como siempre\" en modo Normal y completar los eventos de investigación de \"Todo sigue como siempre\". Las recompensas por tiempo limitado solo están disponibles durante el período del evento y no se pueden completar ni reclamar una vez finalizado."
  },
  Activity_36841_UnlockConditionExplanation = {
    Text = "Pasa la Inmersión en la conciencia \"El Deseo del Caballero\" para desbloquear"
  },
  Activity_36885_ActivityName = {
    Text = "Fiesta Ardiente"
  },
  Activity_36886_ActivityName = {
    Text = "La Reina de Espinas"
  },
  Activity_36886_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"La Reina de Espinas\", los Guardianes pueden usar equipos predefinidos del sistema que incluyen a Wanda para experimentar los niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se permiten ajustes a los Cuerpos Despertados en la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío del nivel por primera vez, los jugadores pueden reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_38716_ActivityName = {
    Text = "Investigación reiniciada"
  },
  Activity_38716_ActivityTips = {
    Text = "<Title:Introducción del evento>\nLos Guardianes pueden reclamar directamente las recompensas de \"Suministro de reinicio\" en las \"Recompensas de regreso a la escuela\".\nCompleta las tareas de entrenamiento designadas para recibir recompensas en el evento \"Investigación reiniciada\".\nCompletar todas las tareas de entrenamiento también otorgará recompensas adicionales."
  },
  Activity_38717_ActivityName = {
    Text = "Regreso a la escuela para registro"
  },
  Activity_38717_ActivityTips = {
    Text = "<Title:Resumen del evento>\nLos Gardianes del secreto pueden reclamar la recompensa de inicio de sesión diario en \"Informe de regreso a clases\" tras iniciar sesión cada día.\nLas recompensas se desbloquearán de forma secuencial según los inicios de sesión acumulados de los Gardianes del secreto, y las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_38805_ActivityName = {
    Text = "Fiesta Ardiente"
  },
  Activity_38805_ActivityPlot = {
    Text = "Isaralu, la ciudad en el lago, supuestamente es el lugar de origen de wanda.\nEsta vez cruzarás la puerta del sueño, llegando a un antiguo grupo de torres llenas de campanas"
  },
  Activity_38805_ActivityTips = {
    Text = "<Title:Resumen del evento>\n1. ¡Durante el evento, el modo de juego \"Banquete ardiente\" estará disponible por tiempo limitado, y \"Inmersión en la conciencia: Banquete ardiente\" se desbloqueará de forma gratuita!\n\n<Title:Ciudad en el lago>\n¡\"Ciudad en el lago\" contiene 7 fases, abriéndose 1 fase cada 2 días! Los enemigos y eventos de cada fase pueden cambiar al azar.\nTen en cuenta que el tipo, la cantidad y la proporción de mezcla de los materiales de recompensa de las fases pueden variar. Las fases que se abren antes tienen tipos de materiales más simples, mientras que las fases posteriores tienen tipos más diversos y cantidades totales mayores. ¡Elige tu estrategia según corresponda!\nCada fase incluye 7 niveles de dificultad, con niveles recomendados que van de 15~65. Todas las dificultades están desbloqueadas por defecto.\nCada desafío consume 120 de Morfina. Las dificultades más altas ofrecen mejores recompensas, así que elige la dificultad que mejor se adapte a ti.\nLos materiales obtenidos en las fases se pueden canjear en \"La Caja de Tesoros Extraordinarios de Wanda\" por una gran cantidad de materiales de desarrollo de Despertados, así como por el avatar exclusivo del evento \"Por la Llave de Plata: Wanda\".\nPuedes usar la ayuda de Exalumnos y \"Resonancia: Orden secreto\" para ayudarte a superar las fases más fácilmente.\n\n<Title:Resonancia y logros>\nConsumir \"Corazón del placer\" para activar \"Resonancia: Orden secreto\" puede hacer más fuerte al Gardian del secreto en \"Ciudad en el lago\" y facilitar los desafíos; también puede otorgar monedas adicionales del evento al completar las fases.\nLos Gardianes del secreto pueden obtener \"Corazón del placer\" al completar logros del evento o canjearlos en \"La Caja de Tesoros Extraordinarios de Wanda\".\n\n<Title:Inmersión en la conciencia>\nDurante el evento, \"Banquete ardiente\" se puede desbloquear de forma gratuita. Cada día se publicará un nuevo evento de Operación de investigación de \"Banquete ardiente\", y completar estos eventos otorga recompensas como Núcleo Puro, Medalla de investigación y Experiencia del Guardián de Secretos.\nTras finalizar el evento, se mantendrá el progreso de la Operación de investigación en \"Banquete ardiente\". Completar eventos de Operación de investigación incompletos tras el evento seguirá otorgando las mismas recompensas que durante el evento. Si \"Banquete ardiente\" no se desbloqueó durante el evento, aún se podrá desbloquear tras el evento consumiendo 3 \"Punto de partida real\".\nDurante el evento, estarán disponibles recompensas de logros por tiempo limitado. ¡Los Gardianes del secreto que completen eventos de Operación de investigación en \"Banquete ardiente\" podrán reclamar recompensas de Núcleo de plata en los logros del evento! Las recompensas de logros solo están disponibles durante el evento y no se pueden completar ni reclamar después."
  },
  Activity_41378_ActivityName = {
    Text = "Entrenamiento especial para desastres"
  },
  Activity_41378_ActivityTips = {
    Text = "Reglas del evento:\n1. Completa tareas para reclamar recompensas en Entrenamiento especial para desastres\n2. Entrenamiento especial para desastres permanece accesible de forma permanente\n3. Desbloquea el Archivo Premium para obtener recompensas adicionales al completar tareas\nNota: El Archivo Premium activado solo tiene efecto en este evento de Crónicas."
  },
  Activity_43569_ActivityName = {
    Text = "Viaje oceánico"
  },
  Activity_43569_ActivityTips = {
    Text = "Reglas del evento:\n1. Completa tareas para reclamar recompensas en Viaje oceánico\n2. Viaje oceánico permanece accesible de forma permanente\n3. Desbloquea el Archivo Premium para obtener recompensas adicionales al completar tareas\nNota: El Archivo Premium activado solo tiene efecto en este evento de Crónicas."
  },
  Activity_43570_ActivityName = {
    Text = "Viaje a la Ciudad de la Nieve"
  },
  Activity_43570_ActivityTips = {
    Text = "Reglas del evento:\n1. Completa tareas para reclamar recompensas en Viaje a la Ciudad de la Nieve\n2. Viaje a la Ciudad de la Nieve permanece accesible de forma permanente\n3. Desbloquea el Archivo Premium para obtener recompensas adicionales al completar tareas\nNota: El Archivo Premium activado solo tiene efecto en este evento de Crónicas."
  },
  Activity_43572_ActivityName = {
    Text = "Estética de la alquimia"
  },
  Activity_43572_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Estética de la alquimia\", los Guardianes de Secretos recibirán un 100% de bonificación extra (excluyendo Experiencia del Guardián de Secretos) al investigar o reproducir en \"Búsqueda de cupones de oro\", limitado a 6 veces por día."
  },
  Activity_43573_ActivityName = {
    Text = "Estética de la alquimia"
  },
  Activity_43573_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Estética de la alquimia\", los Guardianes de Secretos recibirán un 50% de bonificación extra de Rosa Dorada al investigar o reproducir en \"Búsqueda de cupones de oro\"."
  },
  Activity_43574_ActivityName = {
    Text = "Estética de la alquimia"
  },
  Activity_43574_ActivityTips = {
    Text = "Reglas del evento:\n1. Durante el evento \"Estética de la alquimia\", los Guardianes de Secretos recibirán un 50% de bonificación extra de Rosa Dorada al investigar o reproducir en \"Búsqueda de cupones de oro\"."
  },
  Activity_44273_ActivityName = {
    Text = "Pastor de Almas"
  },
  Activity_44273_ActivityPlot = {
    Text = "Él sufrió por ustedes, cargó con sus calamidades.\nPor su carne y sangre, fueron sanados;\npor su vida, fueron perdonados"
  },
  Activity_44273_ActivityTips = {
    Text = "<Title:Introducción a la actividad>\n1. Durante el evento, los Guardianes del Secreto pueden recoger la moneda de actividad \"Bono de venta benéfica\" a través de las jugadas limitadas \"Camino del Santuario\", \"La bondad de los ciudadanos\" y \"Recompensas de logro\". Los \"Bonos de venta benéfica\" se pueden cambiar por productos aleatorios en el \"Lugar de venta benéfica de la iglesia\", incluyendo la rueda del destino SR limitada \"El hombre en el espejo\", Núcleo Puro, Núcleo de Lumen, entre otros.\n2. Completar \"Registro de la fuerza especial: El color de la sangre\" otorga la nueva Posse \"El amanecer del milagro\". Durante el evento, \"Registro de la fuerza especial: El color de la sangre\" se desbloquea gratuitamente por tiempo limitado, y completar los logros de la actividad también otorga el avatar limitado \"Por la Llave de Plata: Salvador\"#!\n\n<Title:Camino del Santuario>\n1. \"Camino del Santuario\" consta de 5 niveles, los Guardianes del Secreto pueden desbloquear uno a uno completando los niveles 2/4/6/7/9 de \"Registro de la fuerza especial: El color de la sangre\".\n2. Cada nivel tiene 7 dificultades, con un nivel recomendado de 15 a 65, todas las dificultades están desbloqueadas por defecto. Los enemigos y eventos en cada nivel pueden cambiar aleatoriamente.\n3. Puedes usar el apoyo de la asociación de exalumnos y \"Resonancia: La bifurcación del alma\" para ayudarte a superar los niveles más fácilmente.\n4. Cada desafío requiere 120 Morfina, cuanto mayor sea la dificultad, más \"Bonos de venta benéfica\" obtendrás al completar el nivel. Además, los Guardianes del Secreto pueden elegir un desafío doble, consumiendo 240 Morfina, para obtener el doble de \"Bonos de venta benéfica\" y experiencia del Guardián.\n\n<Title:Aumento de Resplandor>\n1. Bajo la influencia de \"Resplandor del alma\", el despertado \"Salvador\", la rueda del destino SSR \"Tablilla Sagrada\" y la rueda del destino SR \"El hombre en el espejo\" pueden otorgar un aumento adicional en la caída de \"Bonos de venta benéfica\" en las recompensas de la misión del \"Camino del Santuario\", con los siguientes detalles:\n(1) Opción 1: El Guardián posee un despertado o rueda del destino específica (no se requiere que estén en el equipo)\n· Despertado \"Salvador\": Despertar 0/1/2/3 y más, aumento del 30%/40%/50%/60%.\n· Rueda del destino SSR \"Tablilla Sagrada\": Posición superpuesta 0/1/2/3 y más, aumento del 30%/40%/50%/60%.\n· Rueda del destino SR \"El hombre en el espejo\": Posición superpuesta 0/1/2/3 y más, aumento del 15%/20%/25%/30%.\n(2) Opción 2: Usar un despertado o rueda del destino específica para apoyo\n· Despertado \"Salvador\": aumento del 10%.\n· Rueda del destino SSR \"Tablilla Sagrada\": aumento del 10%.\n· Rueda del destino SR \"El hombre en el espejo\": aumento del 5%.\n2. Para el mismo despertado o rueda del destino, se activa el \"Aumento de Resplandor\" de la forma que más alto sea, no se acumula.\n3. El \"Aumento de Resplandor\" de diferentes despertados o ruedas del destino se calcula de manera acumulativa, siguiendo las reglas anteriores, el Guardián puede obtener un máximo del 150% de \"Aumento de Resplandor\"!\n\n<Title:Resonancia: La bifurcación del alma>\n1. Los Guardianes del Secreto pueden obtener \"Corazón de penitencia\" completando logros de la actividad.\n2. Consumir \"Corazón de penitencia\" para activar \"Resonancia: La bifurcación del alma\" otorga los siguientes aumentos:\n(1) Hacer que los Guardianes sean más fuertes en las jugadas de actividad \"Camino del Santuario\" y \"Registro de la fuerza especial: El color de la sangre\", facilitando los desafíos.\n(2) Aumentar la tasa de sincronización obtenida después de completar el desafío del \"Camino del Santuario\".\n(3) Activar la jugada de actividad \"La bondad de los ciudadanos\".\n\n<Title:La bondad de los ciudadanos>\n1. Después de activar la resonancia \"Forma fácil\", obtienes automáticamente 60 \"Bonos de venta benéfica\" cada hora, acumulándose hasta un máximo de 25 horas.\n2. Después de activar la resonancia \"Purgación, Purgación\", obtienes automáticamente 1800 Rosa Dorada adicionales cada hora.\n\n<Title:Lugar de venta benéfica de la iglesia>\n1. Los Guardianes del Secreto pueden usar \"Bonos de venta benéfica\" para cambiar aleatoriamente productos en las tiendas del \"Lugar de venta benéfica de la iglesia\", donde te esperan la rueda del destino SR limitada \"El hombre en el espejo\", Núcleo de Lumen y Núcleo Puro, entre otros productos~\n2. El lugar de venta benéfica cuenta con tres tiendas, con los siguientes horarios de apertura:\n· Tienda \"La tienda de la Sra. Grey\": Abierta inicialmente.\n· Tienda \"La venta mágica de Big John\": Abre el día 4 del evento.\n· Tienda \"Venta especial de Smith\": Abre el día 7 del evento.\n3. Los productos en diferentes tiendas son distintos, los Guardianes del Secreto pueden elegir productos para cambiar según sus necesidades.\n4. Cada tienda incluye productos especiales y productos comunes, cada cambio costará 600 \"Bonos de venta benéfica\", obteniendo aleatoriamente cinco productos de la tienda.\n5. Cuando todos los productos especiales de la tienda hayan sido cambiados, los Guardianes del Secreto pueden solicitar que la tienda reponga el inventario, o pueden optar por continuar cambiando. Cuando todos los productos de la tienda hayan sido cambiados, los Guardianes del Secreto deberán elegir reponer el inventario para continuar cambiando.\n6. Las primeras 2 reposiciones de cada tienda repondrán la cantidad restante de todos los productos de la tienda hasta el límite. A partir de la tercera reposición, solo se repondrán productos comunes, no se repondrán productos especiales. Después de reponer el inventario, las cantidades restantes de productos que no se han cambiado previamente no se conservarán, así que los Guardianes del Secreto deben pensarlo bien antes de elegir reponer el inventario~\n\n<Title:Registro de la fuerza especial>\n1. Durante el evento, el registro \"El color de la sangre\" se desbloqueará gratuitamente. Cada dos días se lanzará un nuevo evento de investigación de \"El color de la sangre\", completando el evento de investigación se pueden obtener Posse \"El amanecer del milagro\", Núcleo Puro, Medalla de investigación y experiencia del Guardián, entre otras recompensas de investigación.\n2. Después de que finalice el evento, el progreso de investigación de \"El color de la sangre\" se conservará, y completar los eventos de investigación no finalizados durante el evento también otorgará recompensas de investigación consistentes con las del evento. Si \"El color de la sangre\" no se desbloqueó durante el evento, se podrá desbloquear después del evento consumiendo \"Punto de partida real\" ×7.\n3. Durante el evento se lanzarán recompensas de logros limitadas, después de que los Guardianes del Secreto completen todos los eventos de investigación de \"El color de la sangre\", podrán reclamar el avatar \"Por la Llave de Plata: Salvador\" en los logros de la actividad. Las recompensas de logro solo estarán disponibles durante el evento, y no se podrán completar ni reclamar después de que finalice el evento.\n\n"
  },
  Activity_44626_ActivityName = {
    Text = "Pastor de Almas"
  },
  Activity_44705_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_44705_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_44706_ActivityName = {
    Text = "Obispo de Misericordia"
  },
  Activity_44706_ActivityTips = {
    Text = "<Title:Reglas del evento>\n Durante el evento \"Obispo de Misericordia\", los Guardianes pueden usar la formación preestablecida del sistema que incluye a Salvador para experimentar niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se puede ajustar el Cuerpo Despertado en la formación. \n<Title:Recompensas del evento>\n Tras completar el desafío de nivel por primera vez, puedes reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_44716_ActivityName = {
    Text = "El Señor Durmiente"
  },
  Activity_44716_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"El Señor Durmiente\", los Guardianes pueden usar equipos predefinidos del sistema que incluyen a Tulu para experimentar los niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se permite ajustar los Cuerpos Despertados en la Formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío de nivel por primera vez, los jugadores pueden reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_45664_ActivityName = {
    Text = "La caída del gigante"
  },
  Activity_45664_ActivityPlot = {
    Text = "El océano interminable, el sol abrasador, un héroe Filisteo exiliado y su único asistente.\nEsta es una historia sobre \"buscar\"."
  },
  Activity_45664_ActivityTips = {
    Text = "<Title:Condiciones de participación>\nCompleta el modo Normal de la Inmersión en la conciencia \"El Deseo del Caballero\" para participar.\n<Title:Evento de investigación>\nDurante el período del evento, los Guardianes de Secretos pueden desbloquear e investigar sin consumir inventario. Al completar el evento de investigación, se pueden obtener recompensas como Núcleo Puro, Medalla de investigación y Experiencia del Guardián de Secretos.\nDespués de que finalice el evento, el estado de desbloqueo y el progreso de investigación de \"La caída del gigante\" se conservarán. Completar los eventos de investigación no completados durante el período del evento también otorgará recompensas consistentes con las del evento; si no se desbloqueó durante el período del evento, se puede desbloquear después de que finalice el evento consumiendo Punto de partida real *3.<Title:Recompensas por tiempo limitado>\nLas recompensas por tiempo limitado estarán disponibles durante el evento. ¡Los Guardianes de Secretos pueden obtener recompensas de Cristal de dimensión y Plata después de completar el modo Normal de \"La caída del gigante\" y completar los eventos de investigación de \"La caída del gigante\"! Las recompensas por tiempo limitado solo están disponibles durante el período del evento y no se pueden completar ni reclamar después de que finalice el evento."
  },
  Activity_45664_UnlockConditionExplanation = {
    Text = "Pasa la Inmersión en la conciencia \"El Deseo del Caballero\" para desbloquear"
  },
  Activity_46167_ActivityName = {
    Text = "Paciente esquizofrénico·Caos"
  },
  Activity_46167_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"Paciente Disociativo: Caos\", los Guardianes pueden usar equipos preestablecidos del sistema que contienen a \"24\" para experimentar niveles designados de forma ilimitada.\nAl jugar los niveles del evento, no se pueden realizar ajustes del Cuerpo Despertado en la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío de nivel por primera vez, puedes reclamar recompensas de demostración en la interfaz del evento."
  },
  Activity_46168_ActivityName = {
    Text = "La Bruja Cazacraneos"
  },
  Activity_46168_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"La Bruja Cazacraneos\", los Guardianes del secreto pueden usar equipos predefinidos del sistema que incluyen a Daffodil para experimentar niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se permiten ajustes en los Cuerpos Despertados de la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío del nivel por primera vez, los jugadores pueden reclamar recompensas de prueba en la interfaz del evento."
  },
  Activity_46609_ActivityName = {
    Text = "Curación múltiple"
  },
  Activity_46609_ActivityPlot = {
    Text = "Hysteria, también conocida como histeria.\nEn su época, era sinónimo de muerte.\n\nAfortunadamente, los científicos e investigadores de mitag están igualmente locos: están decididos a resolver este problema"
  },
  Activity_46609_ActivityStageEndContent = {
    Text = "Evento finalizado, solo disponible \"Análisis de personalidad\""
  },
  Activity_46609_ActivityTips = {
    Text = "<Title:Descripción de la actividad>\n1. Durante el evento, los guardianes pueden recolectar la moneda del evento \"Puzle de Memoria\" a través de las mecánicas limitadas \"Codificación de Memoria\", \"Almacenamiento en el Límite\" y \"Recompensas de Logro\". \"Puzle de Memoria\" se puede utilizar para comprar artículos en \"Análisis de Personalidad\", incluyendo la rueda del destino SR exclusiva del evento \"Determinación del Bacalao Plateado\", Núcleo de Lumen, Núcleo Puro, Piedra Filosofal y materiales de cultivo abundantes. \n2. Completar \"Registro de la fuerza especial: Fisión Tranquila\" otorga la nueva llave \"Toda ella\". Durante el evento, \"Registro de la fuerza especial: Fisión Tranquila\" se desbloquea gratuitamente por tiempo limitado, y completar los logros del evento también otorga el avatar exclusivo del evento \"Por la Llave de Plata:\"24\"\"!\n\n<Title:Tiempo de la actividad>\n1. Del 27 de abril a las 9:00 al 18 de mayo a las 9:00 (GMT+8), todas las mecánicas del evento son accesibles, y \"Registro de la fuerza especial: Fisión Tranquila\" se desbloquea gratuitamente por tiempo limitado. \n2. Del 18 de mayo a las 9:00 al 25 de mayo a las 9:00 (GMT+8), solo se puede participar en \"Análisis de Personalidad\" y recompensas de logro, y \"Registro de la fuerza especial: Fisión Tranquila\" requiere consumir Punto de partida real×7 para desbloquear. \n\n<Title:Codificación de Memoria>\n1. \"Codificación de Memoria\" consta de 5 niveles, los guardianes pueden desbloquearlos uno por uno al completar los niveles 2/4/6/8/10 de \"Registro de la fuerza especial: Fisión Tranquila\". \n2. Cada nivel tiene 7 dificultades, el nivel recomendado es de 15 a 65, todas las dificultades están desbloqueadas por defecto. Los enemigos y eventos de cada nivel pueden cambiar de manera aleatoria. \n3. Se puede utilizar el apoyo de la Asociación de Exalumnos y \"Resonancia: Síndrome de Separación\" para facilitar el paso de los niveles. \n4. Cada intento consume 120 Morfina, cuanto mayor sea la dificultad, más \"Puzles de Memoria\" se obtienen al completar el nivel; además, los guardianes pueden optar por un desafío doble, consumiendo 240 Morfina, obteniendo el doble de \"Puzles de Memoria\" y experiencia del guardián. \n\n<Title:Bonificación Racional>\n1. Los guardianes que posean un despertar específico o rueda (no se requiere estar en el equipo) pueden hacer que la recompensa de \"Puzle de Memoria\" de la misión de \"Codificación de Memoria\" obtenga una bonificación adicional, las bonificaciones son las siguientes: \n· Despertar \"24\": Despertar 0/1/2/3 y superior, bonificación 15%/20%/25%/30%. \n· Despertar \"Daffodil\": Despertar 0/1/2/3 y superior, bonificación 15%/20%/25%/30%. \n· Rueda SSR \"Restitución de la forma alterada\": Superposición 0/1/2/3 y superior, bonificación 15%/20%/25%/30%. \n· Rueda SSR \"Reliquia Preciada\": Superposición 0/1/2/3 y superior, bonificación 15%/20%/25%/30%. \n· Rueda SR \"Determinación del Bacalao Plateado\": Superposición 0/1/2/3 y superior, bonificación 15%/20%/25%/30%. \n2. Las \"bonificaciones racionales\" de diferentes despertares o ruedas se calculan de manera acumulativa. \n\n<Title:Resonancia: Síndrome de Separación>\n1. Los guardianes pueden obtener \"Corazón dividido\" completando logros del evento. \n2. Consumir \"Corazón dividido\" para activar \"Resonancia: Síndrome de Separación\" proporciona las siguientes bonificaciones: \n(1) Hace que los guardianes sean más fuertes en las mecánicas del evento \"Codificación de Memoria\" y \"Registro de la fuerza especial: Fisión Tranquila\", facilitando los desafíos. \n(2) Mejora las recompensas obtenidas después de completar el desafío de \"Codificación de Memoria\". \n(3) Activa la mecánica del evento \"Almacenamiento en el Límite\". \n\n<Title: Almacenamiento en el Límite>\n· Después de activar la resonancia \"Diagnóstico: Fisura de personalidad\", se obtienen automáticamente 60 \"Puzles de Memoria α\" cada hora, con un máximo de 25 horas. \n\n<Title:Registro de la fuerza especial>\n1. Durante el evento, \"Registro de la fuerza especial: Fisión Tranquila\" se desbloquea gratuitamente. Cada 2 días se lanzará un nuevo evento de investigación \"Fisión Tranquila\", completando el evento de investigación se obtienen llaves \"Toda ella\", Núcleo Puro, Medalla de investigación y experiencia del guardián, entre otras recompensas de investigación. \n2. Después del evento, el progreso de investigación de \"Registro de la fuerza especial: Fisión Tranquila\" se mantendrá, y completar eventos de investigación no terminados durante el evento también otorgará recompensas de investigación consistentes con las del periodo del evento. Si \"Registro de la fuerza especial: Fisión Tranquila\" no se desbloqueó durante el evento, aún se puede desbloquear consumiendo \"Punto de partida real\"×7 después de que termine el evento. \n3. Durante el evento se lanzarán recompensas de logros limitadas, y los guardianes que completen todos los eventos de investigación de \"Registro de la fuerza especial: Fisión Tranquila\" podrán reclamar el avatar \"Por la Llave de Plata:\"24\"\" en los logros del evento. Las recompensas de logro solo estarán disponibles durante el evento, y no se podrán completar ni reclamar después de que termine. \n\n\n"
  },
  Activity_46609_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_47534_ActivityName = {
    Text = "Fisión Tranquila"
  },
  Activity_48136_ActivityName = {
    Text = "Paciente esquizofrénico·mar profundo"
  },
  Activity_48136_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"Paciente esquizofrénico·mar profundo\", los Guardianes pueden usar equipos predefinidos del sistema que incluyen a \"24\" para experimentar los niveles designados de forma ilimitada.\nAl jugar los niveles del evento, no se pueden realizar ajustes a los Cuerpos Despertados en la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío del nivel por primera vez, puedes reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_48137_ActivityName = {
    Text = "Paciente esquizofrénico · Carne y sangre"
  },
  Activity_48137_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"Paciente esquizofrénico · Carne y sangre\", los Guardianes pueden usar equipos predefinidos del sistema que incluyen a \"24\" para experimentar los niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se permiten ajustes a los Cuerpos Despertados en la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío del nivel por primera vez, los jugadores pueden reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_48138_ActivityName = {
    Text = "Paciente esquizofrénico·Ultra"
  },
  Activity_48138_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"Paciente esquizofrénico·Ultra\", los Guardianes pueden usar equipos predefinidos del sistema que incluyen a \"24\" para experimentar los niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se permiten ajustes a los Cuerpos Despertados en la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío del nivel por primera vez, los jugadores pueden reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_48719_ActivityName = {
    Text = "Olas de Deseo"
  },
  Activity_48719_ActivityPlot = {
    Text = "Los sueños son la revelación de deseos sumergidos. Quienes se demoran en ellos serán atrapados por las mareas del anhelo, convirtiéndose en apóstoles de la lujuria—a menos que..."
  },
  Activity_48719_ActivityStageEndContent = {
    Text = "El evento ha Terminado. Actualmente, solo \"Proliferación del Deseo\" está disponible."
  },
  Activity_48719_ActivityTips = {
    Text = "<Title:Descripción de la actividad>\n1. Durante el evento, los guardianes podrán recolectar la moneda de actividad \"semilla madre\" a través de las mecánicas temporales \"deseo desordenado\" y \"recompensas de logro\". Las \"semilla madre\" pueden intercambiarse por recompensas en \"brotes lujuriantes\", incluyendo núcleo luminoso, núcleo puro y abundantes materiales de desarrollo.\n2. Durante el evento, los guardianes que completen la \"misión de investigación\" 2-9·normal también podrán participar en \"locura reproductiva\", y no será necesario cumplir con el requisito de tasa de sincronización del despertador para desbloquear el \"evento de locura reproductiva\". Además, ¡la cantidad requerida de \"punto de partida real\" se reduce a solo 1!\n3. ¡Una misteriosa fuerza parece ayudarte a establecer una relación más profunda con los despertadores! Durante el evento, la tasa de sincronización obtenida por cualquier medio se duplicará.\n\n<Title:Duración del evento>\n1. Del 18 de mayo a las 9:00 al 3 de junio a las 9:00 (GMT+8), todas las actividades mencionadas en la descripción estarán disponibles.\n2. Del 3 de junio a las 9:00 al 10 de junio a las 9:00 (GMT+8), solo permanecerán disponibles \"brotes lujuriantes\" y \"recompensas de logro\", el resto de contenido finalizará y no podrá participarse.\n\n<Title:Deseo desordenado>\n1. \"Deseo desordenado\" incluye 10 etapas de materiales que no requieren exploración y pasan directamente a la batalla, abriéndose 1 por día.\n2. En estas etapas de materiales, despertarás a todos los despertadores directamente y obtendrás criaturas preestablecidas. Además, tras 6 rondas recibirás una vez la ayuda de Tais.\n3. Cada desafío consumirá 60 puntos de encefalina. Tras superar estas etapas de materiales de la actividad, se podrá realizar la recreación.\n4. Puedes usar el apoyo de los \"alumnos\" para facilitar el paso de las etapas.\n\n<Title:Bonificación de deseo>\n1. Si el guardián posee ciertos despertadores o ruedas de destino específicas (no es necesario tenerlos en combate), obtendrá una bonificación adicional en la cantidad de \"semilla madre\" obtenida en las recompensas de las etapas de \"deseo desordenado\" (incluyendo recreación). Los detalles son los siguientes:\n· Despertador \"Tais\": Despertar 0/1/2/3 o más, bonificación del 20%/30%/40%/50%\n· Rueda de destino SSR \"amamantamiento compasivo\": Apilamiento 0/1/2/3 o más, bonificación del 20%/30%/40%/50%\n· Rueda de destino SR \"beso ardiente\": Apilamiento 0/1/2/3 o más, bonificación del 20%/30%/40%/50%\n2. Las \"bonificaciones de deseo\" de diferentes despertadores o ruedas de destino se acumulan.\n\n<Title:Locura reproductiva>\n1. Tras superar la misión \"misión de investigación\" 7-3·normal, se desbloqueará el nuevo contenido especial \"locura reproductiva\".\n2. Con la llegada de la actividad \"brotes lujuriantes\", los despertadores han sido afectados por una fuerza misteriosa, cayendo en un estado de \"locura reproductiva\"... ¡Cuidado, guardianes!\n3. Cuando la tasa de sincronización del despertador alcance el nivel 10, se desbloqueará el \"evento de locura reproductiva\" de dicho despertador, consumiendo \"punto de partida real\"*7 para desbloquearlo. Al completarlo obtendrás \"núcleo puro\"*1.\n4. Durante la actividad \"brotes lujuriantes\" (antes del 3 de junio a las 9:00), las condiciones para participar se relajan a superar la \"misión de investigación\" 2-9·normal, y no será necesario cumplir con el requisito de tasa de sincronización del despertador para desbloquear el \"evento de locura reproductiva\". Además, ¡la cantidad requerida de \"punto de partida real\" se reduce a solo 1!\n\n<Title:Duplicado de sincronización>\n1. ¡Una misteriosa fuerza parece ayudarte a establecer una relación más profunda con los despertadores! Durante el evento, la tasa de sincronización obtenida por cualquier medio se duplicará.\n2. Se calculará de forma multiplicativa junto con otras bonificaciones de tasa de sincronización, como las bonificaciones por usar apoyo en combate.\n<Title:Recompensas de logro>\n1. Al completar todas las misiones podrás obtener las siguientes recompensas: núcleo plateado*800, gran cantidad de \"semilla madre\", rueda de destino SR limitada de la actividad \"beso ardiente\"*16 y avatar limitado \"en nombre de la llave plateada: Tais\".\n2. Incluye 16 misiones: superar cada etapa de \"deseo desordenado\" una vez, recrear un total de 10/20/30/40/50 veces en \"deseo desordenado\", completar todos los logros de la actividad.\n\n\n\n"
  },
  Activity_48719_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_48825_ActivityName = {
    Text = "Regalo de agradecimiento del gato de la escuela"
  },
  Activity_48825_ActivityPlot = {
    Text = "¡Los Guardianes pueden elegir 1 de los siguientes Cuerpos Despertados limitados para Despertar!"
  },
  Activity_48825_ActivityTips = {
    Text = "<Title:Descripción>\nDe no haber sido por tu entusiasta vigilancia, los Misaq podrían haber quedado enterrados para siempre en la larga noche. Ahora, hemos cumplido nuestra promesa, atravesado dificultades y alcanzado el momento del medio aniversario. Por ello, el gato de la escuela te presentará un regalo especial como muestra de agradecimiento por tu compañía durante todo este tiempo.\n\n<Title:Reglas del evento>\nDurante el evento, cada Guardián puede elegir 1 Cuerpo Despertado de entre 8 Cuerpos Despertados SSR limitados, incluyendo Tulu, Daffodil, Sorel, Lily, Murphy, Wanda, Salvador y \"24\".\nCuando un Guardián seleccione un Cuerpo Despertado ya despertado, se convertirá en el Fragmento correspondiente*1 y sedimento fundamental*50; si el nivel de Despertar Espiritual del Cuerpo Despertado correspondiente está al máximo, se convertirá en Fragmento de núcleo espiritual*1 y sedimento fundamental*150."
  },
  Activity_48825_BannerText = {
    Text = "Cuerpo Despertado limitado gratuito"
  },
  Activity_48826_ActivityName = {
    Text = "Anochecer y Amanecer"
  },
  Activity_48826_ActivityPlot = {
    Text = "¡Inicia sesión diariamente para reclamar la Rueda del destino SSR conmemorativa limitada \"Anochecer y Amanecer\", hasta 16 en total!"
  },
  Activity_48826_ActivityTips = {
    Text = "<Title:Introducción>\nEste es un poema dedicado a los jugadores, sobre ideales, sobre fe y sobre el tiempo compartido juntos. Que el corazón sincero nunca deje de latir, y que la Llave de plata guíe el camino hacia adelante.\n\n<Title:Reglas del evento>\nDurante el evento, los Guardianes pueden iniciar sesión diariamente para recibir la Rueda del destino SSR conmemorativa limitada \"Anochecer y Amanecer\" en \"Anochecer y Amanecer\", con un total de hasta 16 reclamaciones.\nLas recompensas se desbloquearán secuencialmente según los inicios de sesión diarios acumulados de los Guardianes, y las recompensas diarias de inicio de sesión se actualizarán a las 9 AM (GMT+8)."
  },
  Activity_48826_BannerText = {
    Text = "Rueda del destino SSR limitada gratis"
  },
  Activity_48827_ActivityName = {
    Text = "Núcleo de plata en el sombrero"
  },
  Activity_48827_ActivityPlot = {
    Text = "Según estadísticas incompletas, durante los últimos seis meses, el sombrero del Gato de la escuela ha sido acariciado miles de veces por los estudiantes, y muchas piezas diminutas e imperceptibles de Plata han caído al suelo sin ser notadas. Los conserjes están bastante preocupados por esto. La escuela ha recopilado y limpiado a fondo estas piezas de Plata, almacenándolas en objetos perdidos. Se aconseja a los propietarios que vengan a reclamarlas cuanto antes."
  },
  Activity_48827_ActivityTips = {
    Text = "<Title:Resumen>\nSegún estadísticas incompletas, durante los últimos seis meses, los estudiantes han tomado miles de fotos del sombrero del Gato de la escuela. Muchas piezas pequeñas e imperceptibles de Plata han caído al suelo y permanecen sin reclamar. Los conserjes encargados de la limpieza están bastante preocupados. La escuela ha recopilado estas piezas de Plata, las ha limpiado a fondo y las ha almacenado en objetos perdidos. Se solicita a los legítimos propietarios que se presenten a reclamarlas.\n\n<Title:Reglas del evento>\nDurante el evento, los Guardianes pueden iniciar sesión diariamente para reclamar 1000 de Plata en \"Núcleo de plata en el sombrero\", con un máximo de 5 reclamaciones.\nLas recompensas se desbloquearán secuencialmente según los inicios de sesión acumulados de los Guardianes, y las recompensas diarias de inicio de sesión se actualizarán a las 9 AM (GMT+8)."
  },
  Activity_48827_BannerText = {
    Text = "Inicia sesión para reclamar toneladas de Plata"
  },
  Activity_48849_ActivityName = {
    Text = "El Apóstol del Mar"
  },
  Activity_48849_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"El Apóstol del Mar\", los Guardianes pueden usar equipos predefinidos del sistema que incluyen a Miryam para experimentar los niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se permiten ajustes a los Cuerpos Despertados en la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío del nivel por primera vez, los jugadores pueden reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_48850_ActivityName = {
    Text = "Aliento de la Fertilidad"
  },
  Activity_48850_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"Aliento de Fertilidad\", los Guardianes pueden usar equipos predefinidos del sistema que contienen a Thais para experimentar los niveles designados un número ilimitado de veces.\nAl jugar los niveles del evento, no se pueden realizar ajustes en los Cuerpos Despertados de la Formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito un desafío de nivel por primera vez, puedes reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_48851_ActivityName = {
    Text = "Dama de las profundidades"
  },
  Activity_48851_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"La Dama de las Profundidades\", los Guardianes pueden usar el equipo preestablecido del sistema que contiene a Murphy para experimentar etapas designadas de forma indefinida.\nLos Cuerpos Despertados en la Formación no se pueden ajustar durante las etapas del evento.\n<Title:Recompensas del evento>\nTras completar el desafío de etapa por primera vez, se puede reclamar una recompensa de demostración en la interfaz del evento."
  },
  Activity_48852_ActivityName = {
    Text = "La Reina de Espinas"
  },
  Activity_48852_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"La Reina de Espinas\", los Guardianes pueden usar equipos predefinidos del sistema que incluyen a Wanda para experimentar los niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se permiten ajustes a los Cuerpos Despertados en la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío del nivel por primera vez, los jugadores pueden reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_48853_ActivityName = {
    Text = "Poema Anónimo"
  },
  Activity_48853_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"Poema Anónimo\", los Guardianes pueden usar equipos predefinidos del sistema que incluyen a Horla para experimentar los niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se permiten ajustes a los Cuerpos Despertados en la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío del nivel por primera vez, los jugadores pueden reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_48854_ActivityName = {
    Text = "El Detective Afortunado"
  },
  Activity_48854_ActivityTips = {
    Text = "<Title:Reglas del evento>\n Durante el evento \"El Detective Afortunado\", los Guardianes pueden usar formaciones preestablecidas del sistema que contienen a Ryker para experimentar etapas designadas de forma ilimitada.\nAl experimentar las etapas del evento, no se pueden ajustar los Cuerpos Despertados en la formación. \n<Title:Recompensas del evento>\n Tras completar con éxito el desafío de etapa por primera vez, puedes reclamar recompensas de prueba en la interfaz del evento."
  },
  Activity_48855_ActivityName = {
    Text = "La Flor de Lodo"
  },
  Activity_48855_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"La Flor de Lodo\", los Guardianes del secreto pueden usar equipos predefinidos del sistema que incluyen a Lily para experimentar niveles designados de forma ilimitada.\nAl jugar los niveles del evento, no se permiten ajustes en los Cuerpos Despertados de la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío del nivel por primera vez, los jugadores pueden reclamar recompensas de prueba en la interfaz del evento."
  },
  Activity_48856_ActivityName = {
    Text = "La Dama Carmesí"
  },
  Activity_48856_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"La Dama Carmesí\", los Guardianes pueden usar el equipo predefinido del sistema que contiene a Sorel para experimentar los niveles designados de forma ilimitada.\nLos Cuerpos Despertados en la Formación no se pueden ajustar durante los niveles del evento.\n<Title:Recompensas del evento>\nTras completar un desafío de nivel por primera vez, se puede reclamar una recompensa de demostración en la interfaz del evento."
  },
  Activity_49249_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_49249_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_49405_ActivityName = {
    Text = "Actividad de desbloqueo con descuento del evento de Confesión"
  },
  Activity_49406_ActivityName = {
    Text = "Actividad de Tasa de Sincronización Doble"
  },
  Activity_51127_ActivityName = {
    Text = "Historia magia·copia de luz"
  },
  Activity_51127_ActivityPlot = {
    Text = "Las tareas asignadas por la muñeca nunca son simples.\nIncluso si ella ha recordado varias veces a todos \"diviértanse\", ¿cómo puede el guardián no estar asustado al llevar por primera vez un grupo de despertadores a salir?\nPero, recuerda \"divertirse\""
  },
  Activity_51127_ActivityStageEndContent = {
    Text = "Evento finalizado, solo disponible \"Tienda de guiones mágicos\""
  },
  Activity_51127_ActivityTips = {
    Text = "<Title:Resumen del evento>\n1. ¡El evento de jugabilidad \"La magia de la historia\" regresa por tiempo limitado! ¡Los Guardianes pueden acceder a la \"Tienda de guiones mágicos\" y \"Recompensas de logros\" para obtener la Rueda del destino exclusiva del evento \"Magia de 35 mm\" y el avatar exclusivo del evento \"Por la Llave de Plata: Lily\" una vez más!\n2. Durante el evento, \"Operación Especial: La magia de la historia\" estará disponible con acceso gratuito por tiempo limitado.\n\n<Title:Duración del evento>\n1. Del 3 de junio, 9:00 al 17 de junio, 9:00 (GMT+8), se puede participar en todo el contenido de la introducción del evento.\n2. Del 17 de junio, 9:00 al 24 de junio, 9:00 (GMT+8), solo la \"Tienda de guiones mágicos\" y las \"Recompensas de logros\" permanecerán accesibles; el resto del contenido habrá terminado y no se podrá participar.\n\n<Title:Misterio del guion>\n1. \"Misterio del guion\" consta de 9 niveles de materiales, con un nivel desbloqueándose automáticamente cada día. Tras desbloquearse, debes pasar el nivel de Operación Especial anterior para desafiarlo.\n2. Cada desafío consume 60 puntos de Morfina. Los desafíos exitosos te recompensan con la moneda del evento \"Inspiración errante\" y materiales de cultivo. Pasar los niveles de materiales en este evento admite recreación.\n3. Puedes usar el apoyo de Alumni y \"Resonancia: valor de fase del Director\" para pasar los niveles más fácilmente.\n\n<Title:Bonificación de Inspiración>\n1. Los Guardianes con Cuerpos Despertados o Ruedas del destino específicos (no se requieren en la Formación) obtienen bonificaciones adicionales de obtención de \"Inspiración errante\" en las recompensas de tarea de \"Misterio del guion\" (incluyendo recreación). Las bonificaciones específicas son las siguientes:\nCuerpo Despertado \"Lily\": Despertar Espiritual 0/1/2/3 y superior, bonificación 20%/30%/40%/50%\nRueda del destino SSR \"Transgresión del Sufrimiento\": Acumulación 0/1/2/3 y superior, bonificación 20%/30%/40%/50%\nRueda del destino SR \"Magia de 35 mm\": Acumulación 0/1/2/3 y superior, bonificación 20%/30%/40%/50%\n2. Las \"Bonificaciones de Inspiración\" de diferentes Cuerpos Despertados o Ruedas del destino se acumulan.\n\n<Title:Resonancia: valor de fase del Director>\n1. Los Guardianes pueden adquirir \"Corazón de la interpretación\" completando logros del evento.\n2. Consumir \"Corazón de la interpretación\" para activar \"Resonancia: valor de fase del Director\" hace a los Guardianes más fuertes en la jugabilidad del evento \"Misterio del guion\" y \"Operación Especial: La magia de la historia,\" y mejora las recompensas de \"Inspiración errante\" y Tasa de sincronización obtenidas tras completar los desafíos de \"Misterio del guion\".\n\n<Title:Recompensas de logros>\n1. Completar tareas de logros otorga el avatar exclusivo del evento \"Por la Llave de Plata: Lily,\" la moneda del evento \"Inspiración errante,\" y Plata.\n2. Incluye 25 tareas: pasar cada nivel de \"Misterio del guion\" una vez, usar cada equipo de Reino para pasar \"Misterio del guion\" 1/2 veces, pasar cada evento de investigación en \"Operación Especial: La magia de la historia\" una vez, y completar todos los logros del evento.\n\n<Title:Operación Especial>\n1. Durante el evento, \"Operación Especial: La magia de la historia\" se puede desbloquear de forma gratuita.\n2. En \"Operación Especial: La magia de la historia,\" los Guardianes desafiarán usando una configuración de equipo especial que incluye el preset de historia \"Lily.\"\n\n<Title:Compensación de Renacimiento>\n1. Los Guardianes que previamente desbloquearon \"Operación Especial: La magia de la historia\" recibirán una compensación de \"Inspiración errante\" *1000 al volver a desbloquear durante este evento de Renacimiento.\nLos Guardianes que previamente obtuvieron el avatar exclusivo del evento \"Por la Llave de Plata: Lily\" convertirán automáticamente cualquier recompensa repetida en \"Inspiración errante\" *3000.\nLos Guardianes que previamente obtuvieron el material de activación de Resonancia \"Corazón de la interpretación\" convertirán automáticamente cada \"Corazón de la interpretación\" adicional obtenido en \"Rosa Dorada\" *5000.\n"
  },
  Activity_51127_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_51611_ActivityName = {
    Text = "La magia de la historia"
  },
  Activity_51611_ActivityTips = {
    Text = "<Title:Condiciones de participación>\nCompleta \"Operación de investigación\" 2–9 (Normal) para participar.\n<Title:Evento de investigación>\nDurante el período del evento, se lanzará diariamente un nuevo evento de investigación de \"La magia de la historia\". Los Guardián pueden desbloquear e investigar sin consumir inventario. Tras completar el evento de investigación, se pueden obtener recompensas como Núcleo Puro, Medalla de investigación y Experiencia del Guardián de Secretos.\nDespués de que termine el evento, el progreso de investigación de \"La magia de la historia\" se conservará. Los Guardián pueden consumir Perla de erosión en el Registro de la fuerza especial para desbloquear investigaciones sin completar. Completar eventos de investigación sin completar durante el período del evento también otorgará recompensas consistentes con las del evento.<Title:Recompensas por tiempo limitado>\nHabrá recompensas por tiempo limitado durante el evento. ¡Los Guardián pueden obtener Núcleo Puro, Piedra Filosofal y Plata tras superar \"La magia de la historia\" (modo Normal) y completar sus eventos de investigación! Las recompensas por tiempo limitado solo están disponibles durante el período del evento y no se pueden completar ni reclamar después de que termine el evento."
  },
  Activity_51888_ActivityName = {
    Text = "Profanación"
  },
  Activity_51905_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_51905_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_52040_ActivityName = {
    Text = "Ceremonia del Abismo"
  },
  Activity_52040_ActivityPlot = {
    Text = "En el reflejo del océano, el sueño del rey se desvanece y el reino de los dioses se corrompe.\nElla viene del sueño antiguo, hacia las ruinas del futuro.\nPregunta al abismo, pero el abismo guarda silencio.\nElla ofrece sacrificios al abismo, y solo se responde a sí misma"
  },
  Activity_52040_ActivityStageEndContent = {
    Text = "Evento finalizado, solo disponible \"Respuesta del abismo\""
  },
  Activity_52040_ActivityTips = {
    Text = "<Title:Resumen del evento>\n1. Durante el evento, los Gardianes del secreto pueden recolectar monedas del evento mediante los modos de juego por tiempo limitado \"Emergencia del Reino Divino\", \"Decreto del Rey\" y las \"Recompensas de logros\". La moneda del evento se puede usar en \"Respuesta abisal\" para obtener recompensas de objetos, incluida la Rueda del destino SR exclusiva del evento \"Llamada de las profundidades\", Piedra filosofal, Núcleo Puro y Núcleo de Lumen.\n2. Se podrá acceder gratuitamente a \"Mundo de Sueños Extraños: Profanación\" durante el evento.\n\n<Title:Duración del evento>\n1. Desde las 9:00 del 17 de junio hasta las 9:00 del 1 de julio (GMT+8), todo el contenido del evento estará disponible.\n2. Desde las 9:00 del 1 de julio hasta las 9:00 del 8 de julio (GMT+8), solo estarán disponibles \"Respuesta abisal\" y \"Recompensas de logros\"; el resto del contenido será inaccesible.\n\n<Title:Emergencia del Reino Divino>\n1. \"Emergencia del Reino Divino\" incluye 5 fases, desbloqueándose una cada 2 días.\n2. Cada desafío cuesta 120 de Morfina, y los desafíos superados otorgan las monedas del evento \"Lágrimas del Sacerdote\", \"Sangre del sacerdote\" y \"Médula del sacrificador\". Para obtener recompensas dobles, se requieren 240 de Morfina; y aunque las recompensas de misión se duplican, las recompensas de Tasa de sincronización permanecen sin cambios.\n3. Tras alcanzar el 100% de las \"Recompensas de logros\", desbloquearás la función \"Reproducir\" para las fases superadas. Cada \"Reproducir\" consume 120 de Morfina. Nota: no se obtiene Tasa de sincronización mediante \"Reproducir\".\n4. Puedes usar la ayuda de Exalumnos y \"Resonancia: Ceremonia Abisal\" para ayudarte a superar las fases.\n\n<Title:Bonificación de ofrenda>\n1. Ciertos Despertados o Ruedas del destino que posean los Gardianes del secreto (no es necesario desplegarlos) aumentan la tasa de obtención de \"Lágrimas del Sacerdote\", \"Sangre del sacerdote\" y \"Médula del sacrificador\" en \"Emergencia del Reino Divino\" (incluido al reproducir). Las bonificaciones son:\nDespertado \"Miryam\": Despertar Espiritual 0/1/2/3+; bonificación del 20%/30%/40%/50%\nRueda del destino SSR \"Poder devoto\": Refuerzo 0/1/2/3+; bonificación del 20%/30%/40%/50%\nRueda del destino SR \"Llamada de las profundidades\": Refuerzo 0/1/2/3+; bonificación del 20%/30%/40%/50%\n2. Las bonificaciones de diferentes Despertados o Ruedas del destino se acumulan.\n\n<Title:Resonancia: Ceremonia Abisal>\n1. Los Gardianes del secreto pueden obtener \"Fe\" al completar logros del evento.\n2. Usar \"Fe\" para activar \"Resonancia: Ceremonia Abisal\" otorga las siguientes bonificaciones:\n(1) Fortalece a los Gardianes del secreto en \"Emergencia del Reino Divino\" para facilitar los desafíos.\n(2) Aumenta las monedas del evento obtenidas en los desafíos de \"Emergencia del Reino Divino\".\n(3) Desbloquea el modo de juego del evento \"Decreto del Rey\".\n\n<Title:Decreto del Rey>\nActivar la resonancia \"Juicio del sacrificio\" otorga 60 \"Lágrimas del Sacerdote\" cada hora, acumulándose hasta por 25 horas.\n\n<Title:Respuesta abisal>\n1. \"Respuesta abisal\" cuenta con tres altares, que se desbloquean de la siguiente manera:\n\"Altar de las Lágrimas\": abre a las 9:00 del 17 de junio.\n\"Altar de la Sangre\": abre a las 9:00 del 19 de junio.\n\"Altar de las Almas\": abre a las 9:00 del 21 de junio.\n2. Cada ofrenda consume 500 \"Lágrimas del Sacerdote\"/\"Sangre del sacerdote\"/\"Médula del sacrificador\" y otorga cinco recompensas de objetos aleatorias del altar.\n3. Las recompensas de objetos de cada altar se clasifican en \"Bendiciones del Reino Divino\" y \"Recompensas mundanas\". Reiniciar puede reponer las cantidades de objetos especificados:\n(1) Primeros dos reinicios: cuando se agotan las \"Bendiciones del Reino Divino\", los Gardianes del secreto pueden optar por reiniciar, lo que repone las cantidades de \"Bendiciones del Reino Divino\" y \"Recompensas mundanas\"; se permite continuar realizando ofrendas hasta agotar las \"Recompensas mundanas\", momento en el que se requiere un reinicio para seguir realizando ofrendas.\n(2) A partir del tercer reinicio: solo se reponen las \"Recompensas mundanas\" al reiniciar, no las \"Bendiciones del Reino Divino\".\n\n<Title:Mundo de Sueños Extraños>\n1. \"Mundo de Sueños Extraños\" es un nuevo tipo de Operación de investigación, que enfatiza la representación textual por encima de las partidas de historia habituales.\n2. En \"Mundo de Sueños Extraños: Profanación\", te conectarás con el espíritu de Miryam para leer sus recuerdos, presenciando sus dificultades infantiles en Lemuria, su confusión y luchas motivadas por la fe, y su camino hasta convertirse en salvadora y destructora...\n3. \"Mundo de Sueños Extraños: Profanación\" será gratuito durante el evento. Se lanzarán nuevos eventos cada 2 días, y completarlo otorga Núcleo de plata y la Rueda del destino SR exclusiva del evento \"Llamada de las profundidades\" en las recompensas de logros, disponibles solo durante el evento.\n4. Tras el evento, se mantendrá el progreso de \"Mundo de Sueños Extraños: Profanación\". Si no se desbloqueó durante el evento, se podrá desbloquear tras el evento usando 7 \"Punto de partida real\".\n5. Independientemente del período del evento, completar \"Mundo de Sueños Extraños: Profanación\" otorga un \"Posse: Sacrificio marino\"."
  },
  Activity_52040_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_53727_ActivityName = {
    Text = "Día de regreso a la escuela"
  },
  Activity_53727_ActivityTips = {
    Text = "<Title:Introducción del evento>\nLas tareas del \"Día de regreso a la escuela\" se dividen en 4 grupos, desbloqueándose en el 1.º, 2.º, 3.º y 4.º día del evento.\nLos Guardianes pueden obtener \"Invitación de regreso a la escuela\" completando las tareas del \"Día de regreso a la escuela\".\nUsar la \"Invitación de regreso a la escuela\" permite a los Guardianes canjear generosas recompensas en la \"Tienda de regreso a la escuela\"."
  },
  Activity_53728_ActivityName = {
    Text = "Apoya el nuevo camino"
  },
  Activity_53728_ActivityTips = {
    Text = "<Title:Resumen del evento>\n Durante el evento \"Apoya el nuevo camino\", los Guardianes recibirán el doble de recompensas de Rosa Dorada y materiales tras completar \"Preparación y afilado\", \"Residuo turbio\", \"Residuo de las Abejas\", \"Residuo orgánico\", \"Residuo dimensional\", \"Cluster caótico\", \"Ruinas de Ponape\", \"Nido de gusanos\" y \"Garganta de Schwarzschild\". Se pueden disfrutar un total de 6 recompensas dobles cada día.\nLas oportunidades de recompensa doble no utilizadas durante el día se reiniciarán a las 9:00 AM (GMT+8) del día siguiente. ¡Guardianes, recuerden usarlas a tiempo!"
  },
  Activity_53729_ActivityName = {
    Text = "Regreso a la escuela para registro"
  },
  Activity_53729_ActivityTips = {
    Text = "<Title:Resumen del evento>\nLos Gardianes del secreto pueden reclamar la recompensa de inicio de sesión diario en \"Informe de regreso a clases\" tras iniciar sesión cada día.\nLas recompensas se desbloquearán de forma secuencial según los inicios de sesión acumulados de los Gardianes del secreto, y las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_53829_ActivityName = {
    Text = "Con el libro de la rosa"
  },
  Activity_53829_ActivityPlot = {
    Text = "Diamantes dorados, perlas brillantes... \nInnumerables adornos ostentosos le ganaron una ilusión de emperatriz. \nAhora, está decidida a mantener esa ilusión para siempre"
  },
  Activity_53829_ActivityStageEndContent = {
    Text = "Evento finalizado, solo disponible \"Festival dorado\""
  },
  Activity_53829_ActivityTips = {
    Text = "<Title:Descripción del evento>\n1. Durante el evento, los Guardianes pueden recolectar la moneda del evento \"Plumas de Invocación\" a través de las actividades limitadas \"Recuerdos de la Rosa\" y \"Recompensa de logro\". Las \"Plumas de Invocación\" se pueden canjear en la \"Celebración Dorada y Roja\" por recompensas abundantes, incluyendo la rueda de destino SR limitada del evento \"La Mirada Favorecida por Millones\", \"Núcleo Puro\", \"Núcleo de Lumen\", \"Fragmentos de Piedra Sabia\", \"Cristal de Mimesis\", entre otros. \n2. Durante el evento, completar las tareas de \"Recompensa de logro\" permitirá obtener el avatar limitado del evento \"En Nombre de la Rosa: Sorel\", la rueda de destino SR limitada \"La Mirada Favorecida por Millones\", Núcleo de plata y una gran cantidad de la moneda del evento \"Plumas de Invocación\". \n3. Durante el evento, \"Registro de la fuerza especial: Himno a la Rosa\" estará disponible de forma gratuita. \n\n<Title:Tiempo del evento>\n1. Del 1 de julio a las 9:00 - 15 de julio a las 9:00 (GMT+8), todos los contenidos del evento son accesibles. \n2. Del 15 de julio a las 9:00 - 22 de julio a las 9:00 (GMT+8), solo se mantendrán \"Celebración Dorada y Roja\" y \"Recompensa de logro\", los demás contenidos habrán finalizado y no estarán disponibles. \n\n<Title:Recuerdos de la Rosa>\n1. \"Recuerdos de la Rosa\" consta de 9 niveles, uno se abrirá automáticamente cada día. \n2. Cada desafío consumirá \"Morfina\" × 120. Al desafiar diferentes niveles, además de obtener diferentes materiales, también se obtendrá la moneda del evento \"Plumas de Invocación\". \n3. Los niveles de este evento son niveles de materiales de combate directo, y después de completarlos se pueden reproducir. Cada \"reproducción\" consume \"Morfina\" × 120. \n4. Tenga en cuenta: al usar la función \"reproducción\", no se obtendrá la tasa de sincronización. \n\n<Title:Bonificación de las Plumas>\n1. Los Guardianes que posean un Despertado o rueda de destino específica (no es necesario que estén en el equipo) pueden obtener una bonificación adicional de caída en las \"Plumas de Invocación\" de las recompensas de la tarea de \"Recuerdos de la Rosa\" (incluyendo reproducción), las bonificaciones son las siguientes: \n·Despertado \"Sorel\": Despertar 0/1/2/3 y más, bonificación 20%/30%/40%/50% \n·Rueda de destino SSR \"En Nombre de la Rosa\": Posición superpuesta 0/1/2/3 y más, bonificación 20%/30%/40%/50% \n·Rueda de destino SR \"La Mirada Favorecida por Millones\": Posición superpuesta 0/1/2/3 y más, bonificación 20%/30%/40%/50% \n2. Las \"bonificaciones de las Plumas\" de diferentes Despertados o ruedas de destino se suman de manera acumulativa. \n\n<Title:Registro de la fuerza especial>\n1. Durante el evento, los Guardianes que hayan desbloqueado previamente \"Registro de la fuerza especial: Himno a la Rosa\" recibirán una compensación de \"Plumas de Invocación\" × 600 al volver a desbloquearlo. \n2. En \"Registro de la fuerza especial: Himno a la Rosa\", los Guardianes utilizarán un equipo especial que incluye la configuración de la trama \"Sorel\" para los desafíos."
  },
  Activity_53829_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_54375_ActivityName = {
    Text = "Himno a la Rosa"
  },
  Activity_54375_ActivityPlot = {
    Text = "Damas y caballeros.\nLa noche tranquila ha comenzado, preparen sus bebidas.\nEs una historia larga, déjennos contarla lentamente"
  },
  Activity_54375_ActivityTips = {
    Text = "<Title:Condiciones de participación>\nCompleta la \"Operación de investigación\" 2–9 (Normal) para participar.\n<Title:Evento de investigación>\nDurante el período del evento, se lanzará diariamente un nuevo evento de investigación de \"Himno a la Rosa\". Los Guardianes de Secretos pueden desbloquear e investigar sin consumir inventario. Al completar el evento de investigación, se pueden obtener recompensas como Núcleo Puro, Medalla de investigación y Experiencia del Guardián de Secretos.\nTras finalizar el evento, el progreso de investigación de \"Himno a la Rosa\" se conservará, y los Guardianes de Secretos pueden consumir Perlas de erosión en el Registro de la fuerza especial para desbloquear investigaciones no completadas. Completar eventos de investigación pendientes durante el período del evento también otorgará recompensas consistentes con las del evento.<Title:Recompensas por tiempo limitado>\nLas recompensas por tiempo limitado estarán disponibles durante el evento. Los Guardianes de Secretos pueden obtener Núcleo Puro, Piedra filosofal y Plata tras superar \"Himno a la Rosa\" (modo Normal) y completar los eventos de investigación de \"Himno a la Rosa\". Las recompensas por tiempo limitado solo están disponibles durante el período del evento y no se pueden completar ni reclamar una vez finalizado."
  },
  Activity_54402_ActivityName = {
    Text = "Paciente esquizofrénico·Caos"
  },
  Activity_54402_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"Paciente Disociativo: Caos\", los Guardianes pueden usar equipos preestablecidos del sistema que contienen a \"24\" para experimentar niveles designados de forma ilimitada.\nAl jugar los niveles del evento, no se pueden realizar ajustes del Cuerpo Despertado en la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío de nivel por primera vez, puedes reclamar recompensas de demostración en la interfaz del evento."
  },
  Activity_54403_ActivityName = {
    Text = "Llave del Umbral"
  },
  Activity_54403_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"Llave del Umbral\", los Guardianes pueden usar el equipo preestablecido del sistema que contiene a Tawil para experimentar etapas designadas de forma indefinida.\nLos Cuerpos Despertados en la Formación no se pueden ajustar durante las etapas del evento.\n<Title:Recompensas del evento>\nTras completar el desafío de etapa por primera vez, se puede reclamar una recompensa de demostración en la interfaz del evento."
  },
  Activity_54404_ActivityName = {
    Text = "Obispo de Misericordia"
  },
  Activity_54404_ActivityTips = {
    Text = "<Title:Reglas del evento>\n Durante el evento \"Obispo de Misericordia\", los Guardianes pueden usar la formación preestablecida del sistema que incluye a Salvador para experimentar niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se puede ajustar el Cuerpo Despertado en la formación. \n<Title:Recompensas del evento>\n Tras completar el desafío de nivel por primera vez, puedes reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_54405_ActivityName = {
    Text = "Paciente esquizofrénico·Ultra"
  },
  Activity_54405_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"Paciente esquizofrénico·Ultra\", los Guardianes pueden usar equipos predefinidos del sistema que incluyen a \"24\" para experimentar los niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se permiten ajustes a los Cuerpos Despertados en la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío del nivel por primera vez, los jugadores pueden reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_54406_ActivityName = {
    Text = "El Apóstol del Mar"
  },
  Activity_54406_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"El Apóstol del Mar\", los Guardianes pueden usar equipos predefinidos del sistema que incluyen a Miryam para experimentar los niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se permiten ajustes a los Cuerpos Despertados en la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío del nivel por primera vez, los jugadores pueden reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_54407_ActivityName = {
    Text = "Intérprete Eterno"
  },
  Activity_54407_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"Intérprete Eterno\", los Guardianes pueden usar equipos preestablecidos del sistema que incluyen a Hameln para experimentar niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se permiten ajustes de los Cuerpos Despertados en la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío de nivel por primera vez, los jugadores pueden reclamar recompensas de prueba en la interfaz del evento."
  },
  Activity_54408_ActivityName = {
    Text = "La Segadora de Almas"
  },
  Activity_54408_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"La Segadora de Almas\", los Guardianes pueden usar equipos preestablecidos del sistema que incluyen a Helot: Catena para experimentar niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se permiten ajustes de los Cuerpos Despertados en la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío de nivel por primera vez, los jugadores pueden reclamar recompensas de demostración en la interfaz del evento."
  },
  Activity_54409_ActivityName = {
    Text = "Paciente esquizofrénico·mar profundo"
  },
  Activity_54409_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"Paciente esquizofrénico·mar profundo\", los Guardianes pueden usar equipos predefinidos del sistema que incluyen a \"24\" para experimentar los niveles designados de forma ilimitada.\nAl jugar los niveles del evento, no se pueden realizar ajustes a los Cuerpos Despertados en la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío del nivel por primera vez, puedes reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_54410_ActivityName = {
    Text = "Paciente esquizofrénico · Carne y sangre"
  },
  Activity_54410_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"Paciente esquizofrénico · Carne y sangre\", los Guardianes pueden usar equipos predefinidos del sistema que incluyen a \"24\" para experimentar los niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se permiten ajustes a los Cuerpos Despertados en la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío del nivel por primera vez, los jugadores pueden reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_54411_ActivityName = {
    Text = "Cerebro Corrupto"
  },
  Activity_54411_ActivityTips = {
    Text = "<Title:Reglas del evento>\n· Durante el evento \"Cerebro en putrefacción\", los guardianes pueden usar el equipo preestablecido que incluye \"Dol: Fusión\" para repetir las misiones designadas sin límite de veces.\n· Al jugar las misiones del evento, no se puede ajustar la formación de cuerpos despiertos en el equipo.\n<Title:Recompensas del evento>\n· Tras completar por primera vez el desafío de la misión, se podrá reclamar la recompensa de prueba en la interfaz del evento.\n\n."
  },
  Activity_54521_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_54521_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_54522_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_54522_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_54523_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_54523_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_54524_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_54524_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_54525_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_54525_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_54526_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_54526_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_54527_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_54527_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_54596_ActivityName = {
    Text = "Regalo de sabiduría"
  },
  Activity_54596_ActivityTips = {
    Text = "<Title:Descripción del evento>\n1. Después de que los Guardianes de Secretos completen las tareas designadas del evento, podrán reclamar recompensas abundantes como \"Parque prototípico\", \"Libro de rotación\", \"Horizonte de Prototipo\", \"modelo de bucle\", \"Núcleo de Retroceso del Alma\", \"Núcleo de Retroceso del Destino\", así como los cuerpos despertados y las ruedas del destino de la \"Capítulo Olvidado\" y \"Capítulo de las Estrellas\", además del marco de avatar exclusivo del evento \"Rectángulo Plateado\" y aceleración de la Experiencia del Guardián de Secretos, entre otras recompensas!\n2. Este evento estará disponible de forma permanente. Después de completar todas las tareas del evento y reclamar todas las recompensas, el evento finalizará y no se mostrará más después de las 9:00 (GMT+8) del día siguiente.\n\n<Title:Elogio Supremo>\n1. Completar las tareas designadas del evento puede otorgar el efecto \"Elogio Supremo\", lo que acelera la Experiencia del Guardián de Secretos, alcanzando hasta un 100%. Si hay múltiples efectos de \"Elogio Supremo\" activos, se tomará el efecto de aceleración más alto.\n2. Al desbloquear o recibir un efecto de \"Elogio Supremo\" de mayor nivel, se obtendrá inmediatamente experiencia adicional del Guardián de Secretos, según la proporción de aceleración y la cantidad total de experiencia del Guardián de Secretos que puede ser acelerada.\n3. Después de desbloquear \"Elogio Supremo\", cada vez que un Guardián de Secretos obtenga experiencia, también recibirá experiencia adicional correspondiente a la proporción de aceleración.\n4. Tenga en cuenta que la experiencia adicional del Guardián de Secretos proporcionada por \"Elogio Supremo\" no se incluirá en la cantidad total de experiencia del Guardián de Secretos que puede ser acelerada.\n5. Cantidad total de experiencia del Guardián de Secretos que puede ser acelerada actualmente: {s1}.\n6. Experiencia adicional del Guardián de Secretos acumulada por aceleración: {s2} ({s3}%)."
  },
  Activity_55110_ActivityName = {
    Text = "Antes de que la primavera se marchite"
  },
  Activity_55110_ActivityPlot = {
    Text = "Las risas de las jóvenes resuenan, reverberando en el jardín donde el fuego aún no ha comenzado a arder.\nDetente para admirar ese hermoso pasado, amigo mío.\nEscucha la primavera que no ha marchitado, narrando suavemente historias del pasado"
  },
  Activity_55110_ActivityStageEndContent = {
    Text = "Evento finalizado, solo disponible \"Invernadero de Colette\""
  },
  Activity_55110_ActivityTips = {
    Text = "<Title:Descripción de la actividad>\n1. Durante el evento, los Guardianes del Secreto pueden recolectar tres tipos de \"poemas\" a través de las actividades temporales \"Jardín de recuerdos\", \"Beso de la musa\" y \"Recompensas de logro\". Los \"poemas\" se pueden utilizar en \"La casa de flores de Colette\" para intercambiar y obtener recompensas de objetos, incluyendo la Rueda SR limitada \"Flores y poemas del pasado\", \"Núcleo Puro\", \"Núcleo de Lumen\", \"Fragmentos de Piedra Sabia\", \"Cristal de Mimesis\", entre otros. \n2. Durante el evento, \"Registro de la fuerza especial: Morada de la Rosa\" estará disponible de forma gratuita. \n\n<Title:Tiempo de la actividad>\n1. Del 15 de julio a las 9:00 al 29 de julio a las 9:00 (GMT+8), todos los contenidos del evento estarán disponibles. \n2. Del 29 de julio a las 9:00 al 5 de agosto a las 9:00 (GMT+8), solo estarán disponibles \"La casa de flores de Colette\" y \"Recompensas de logro\", el resto de contenidos finalizarán y no podrán participar. \n\n<Title:Jardín de recuerdos>\n1. \"Jardín de recuerdos\" consta de 5 niveles, uno se abrirá automáticamente cada 2 días. \n2. Cada desafío consumirá \"Morfina\" × 120, y al completar el desafío, se obtendrán monedas del evento \"poesía melancólica\", \"Poema de Lamento\" y \"Poema alegre\". \n3. Tras completar un nivel, se desbloqueará la función de \"Reproducción\" de ese nivel. Tenga en cuenta: al usar la función de \"Reproducción\", no se obtendrá tasa de sincronización. \n4. Se puede utilizar la ayuda de la Asociación de exalumnos y \"Resonancia: Elegía del jardín\" para facilitar la superación de los niveles. \n5. Dos días después de desbloquear el nivel, se activará la dificultad de locura de ese nivel. Completar la primera vez en dificultad de locura otorgará recompensas de moneda del evento significativas. \n6. Tenga en cuenta: los desafíos de dificultad de locura no consumen Morfina, no se pueden reproducir, y después de la primera superación, no se obtendrán más recompensas de moneda del evento en desafíos repetidos. \n\n<Title:Bonificación de poemas>\n1. Los Guardianes del Secreto que posean cuerpos despertados o Ruedas específicas (no se requiere que estén en el equipo) pueden hacer que las recompensas de las misiones en \"Jardín de recuerdos\" de \"poesía melancólica\", \"Poema de Lamento\" y \"Poema alegre\" obtengan bonificaciones adicionales de caída (incluyendo la reproducción), las bonificaciones son las siguientes: \n· Cuerpo despertado \"Horla\": Despertar 0/1/2/3 y superior, bonificación 20%/30%/40%/50% \n· Rueda SSR \"El Último Verso\": Sincronización 0/1/2/3 y superior, bonificación 20%/30%/40%/50% \n· Rueda SR \"Flores y poemas del pasado\": Sincronización 0/1/2/3 y superior, bonificación 20%/30%/40%/50% \n2. Las \"bonificaciones de poemas\" de diferentes cuerpos despertados o Ruedas se calcularán de manera acumulativa. \n3. Especialmente, las recompensas de la primera superación en dificultad de locura no se verán afectadas por las \"bonificaciones de poemas\". \n\n<Title:Resonancia: Elegía del jardín>\n1. Los Guardianes del Secreto pueden obtener \"Corazón de cenizas\" al completar logros del evento. \n2. Al consumir \"Corazón de cenizas\", se activa \"Resonancia: Elegía del jardín\", lo que proporciona las siguientes bonificaciones: \n(1) Permite a los Guardianes del Secreto ser más fuertes en la actividad \"Jardín de recuerdos\", haciendo que los desafíos sean más fáciles. \n(2) Aumenta la cantidad de moneda del evento obtenida después de completar los desafíos de \"Jardín de recuerdos\". \n(3) Activa la actividad \"Beso de la musa\". \n\n<Title:Beso de la musa>\n· Al activar la resonancia \"Todo crece\", se obtienen automáticamente 60 \"poesía melancólica\" por hora, con un máximo de 25 horas de almacenamiento. \n· Al activar la resonancia \"Intercambiar poemas por flores\", \"Beso de la musa\" puede obtener 60 \"Poema de Lamento\" adicionales por hora. \n\n<Title:La casa de flores de Colette>\n1. \"La casa de flores de Colette\" tiene tres jardines, los tiempos de apertura son los siguientes: \n· \"Jardín de lirios\": se abrirá el 15 de julio a las 9:00. \n· \"Jardín de campanillas\": se abrirá el 17 de julio a las 9:00. \n· \"Jardín de rosas\": se abrirá el 19 de julio a las 9:00. \n2. Cada intercambio consumirá 1000 \"poesía melancólica\"/\"Poema de Lamento\"/\"Poema alegre\", y se obtendrán aleatoriamente cinco recompensas de objetos del jardín. \n3. Las recompensas de objetos de cada jardín se dividen en \"objetos especiales\" y \"objetos normales\", al reiniciar se puede restablecer la cantidad restante de objetos especiales al límite, las reglas específicas son: \n(1) Primeras 2 reinicios: cuando no haya cantidad restante de \"objetos especiales\", el Guardián puede elegir reiniciar, el reinicio restablecerá la cantidad restante de \"objetos especiales\" y \"objetos normales\" al límite; también se puede elegir continuar intercambiando, cuando no haya cantidad restante de \"objetos normales\", se deberá reiniciar para poder continuar intercambiando. \n(2) A partir del tercer reinicio: solo se puede reiniciar cuando no haya cantidad restante de \"objetos normales\", el reinicio restablecerá la cantidad restante de \"objetos normales\" al límite, y \"objetos especiales\" no se reiniciarán. \n4. Después del 5 de agosto a las 9:00 (GMT+8), los \"poemas\" restantes no intercambiados se convertirán a razón de cada 200 por \"Rosa Dorada ×5000\", por favor, los Guardianes del Secreto estén atentos a su correo. \n\n<Title:Registro de la fuerza especial>\n1. Durante el evento, \"Registro de la fuerza especial: Morada de la Rosa\" estará disponible de forma gratuita. Cada 2 días se lanzará un nuevo evento, al completar \"Registro de la fuerza especial: Morada de la Rosa\" se pueden obtener \"Núcleo de plata\", Rueda SR limitada \"Flores y poemas del pasado\", y recompensas de logro, las recompensas de logro solo estarán disponibles durante el evento, después de finalizar el evento no se podrán completar ni reclamar. \n2. Después de finalizar el evento, el progreso de investigación de \"Registro de la fuerza especial: Morada de la Rosa\" se mantendrá, si no se desbloqueó \"Registro de la fuerza especial: Morada de la Rosa\" durante el evento, después de finalizar el evento aún se podrá consumir \"Punto de partida real\" ×7 para desbloquearlo. \n3. Independientemente de si fue durante el evento, al completar \"Registro de la fuerza especial: Morada de la Rosa\" se obtendrá \"Posse: Ofrenda de primavera\"."
  },
  Activity_55110_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_55457_ActivityName = {
    Text = "Fisión Tranquila"
  },
  Activity_56427_ActivityName = {
    Text = "Pastor de Almas: Réplica"
  },
  Activity_56427_ActivityPlot = {
    Text = "Él sufrió por ustedes, cargó con sus calamidades.\nPor su carne y sangre, fueron sanados;\npor su vida, fueron perdonados"
  },
  Activity_56427_ActivityStageEndContent = {
    Text = "La actividad ha terminado, actualmente solo puedes participar en \"venta benéfica de la iglesia\""
  },
  Activity_56427_ActivityTips = {
    Text = "<Title:Descripción de la actividad>\n1. Durante el evento, los Guardianes del Secreto pueden recolectar la moneda del evento \"Bono de venta benéfica\" a través de los modos limitados \"Camino del Santuario\", \"La bondad de los ciudadanos\" y \"Recompensas de logro\". Los \"Bonos de venta benéfica\" se pueden canjear en el \"Lugar de venta benéfica de la iglesia\" por productos aleatorios, incluyendo el SR de edición limitada \"El hombre en el espejo\", Núcleo Puro, Núcleo de Lumen, etc. \n2. Durante el evento, \"Registro de la fuerza especial: El color de la sangre\" estará disponible de forma gratuita. ¡Completar los logros del evento también otorgará el avatar de edición limitada \"Por la Llave de Plata: Salvador\"!\n\n<Title:Tiempo de la actividad>\n1. Desde el 26 de agosto a las 9:00 hasta el 9 de septiembre a las 9:00 (GMT+8), todos los contenidos del evento estarán disponibles. \n2. Desde el 9 de septiembre a las 9:00 hasta el 16 de septiembre a las 9:00 (GMT+8), solo permanecerán el \"Lugar de venta benéfica de la iglesia\" y \"Recompensas de logro\", otros contenidos habrán terminado y no estarán disponibles. \n\n<Title:Camino del Santuario>\n1. \"Camino del Santuario\" consta de 5 niveles, que se abrirán automáticamente uno cada 2 días. \n2. Cada desafío consumirá \"Morfina\" × 120, y al completar el desafío se obtendrá la moneda del evento \"Bono de venta benéfica\". \n3. Después de completar el nivel, se desbloqueará la función de \"Reproducción\" de ese nivel. Tenga en cuenta: al usar la función de \"Reproducción\", no se obtendrá la tasa de sincronización. \n4. Se puede utilizar el apoyo de la asociación de exalumnos y \"Resonancia: La bifurcación del alma\" para ayudar a superar los niveles más fácilmente. \n\n<Title:Bonificación de Resplandor>\n1. Bajo la influencia de \"Resplandor del alma\", los Guardianes del Secreto que tengan un Despertado o Rueda específica (no es necesario que estén en la batalla) pueden hacer que la recompensa de la tarea de \"Camino del Santuario\" contenga una bonificación adicional de \"Bono de venta benéfica\" (incluyendo Reproducción), las bonificaciones específicas son las siguientes: \n· Despertado \"Salvador\": Despertar 0/1/2/3 y más, bonificación 20%/30%/40%/50%. \n· Rueda SSR \"Tablilla Sagrada\": Superposición 0/1/2/3 y más, bonificación 20%/30%/40%/50%. \n· Rueda SR \"El hombre en el espejo\": Superposición 0/1/2/3 y más, bonificación 20%/30%/40%/50%. \n2. Las \"bonificaciones de resplandor\" de diferentes Despertados o Ruedas se contabilizan de manera acumulativa. \n3. Especialmente, las recompensas por completar el desafío de dificultad locura no se verán afectadas por las \"bonificaciones de resplandor\". \n\n<Title:Resonancia: La bifurcación del alma>\n1. Los Guardianes del Secreto pueden obtener \"Corazón de penitencia\" al completar los logros del evento. \n2. Al consumir \"Corazón de penitencia\" y activar \"Resonancia: La bifurcación del alma\", se pueden obtener las siguientes bonificaciones: \n(1) Hacer que los Guardianes del Secreto se vuelvan más fuertes en los modos de evento \"Camino del Santuario\" y \"Registro de la fuerza especial: El color de la sangre\", haciendo los desafíos más fáciles. \n(2) Aumentar la tasa de sincronización obtenida tras completar el desafío de \"Camino del Santuario\". \n(3) Activar el modo de evento \"La bondad de los ciudadanos\". \n\n<Title:La bondad de los ciudadanos>\n1. Al activar la resonancia \"Forma fácil\", se obtendrán automáticamente 60 \"Bonos de venta benéfica\" cada hora, acumulando un máximo de 25 horas. \n2. Al activar la resonancia \"Purgación, Purgación\", se obtendrán automáticamente 1800 Rosa Dorada adicionales cada hora. \n\n<Title: Lugar de venta benéfica de la iglesia>\n1. El \"Lugar de venta benéfica de la iglesia\" tiene tres tiendas, los horarios de apertura son los siguientes: \n· \"La tienda de la Sra. Grey\": se abrirá el 26 de agosto a las 9:00. \n· \"La venta mágica de Big John\": se abrirá el 29 de agosto a las 9:00. \n· \"Venta especial de Smith\": se abrirá el 1 de septiembre a las 9:00. \n2. Cada intercambio consumirá 1000 \"Bonos de venta benéfica\", y se obtendrán aleatoriamente cinco recompensas de la tienda. \n3. Las recompensas de los artículos de cada tienda se dividen en \"Objeto especial\" y \"Objeto normal\", al reiniciar se puede restablecer la cantidad restante de recompensas de objetos especiales a su límite, las reglas específicas son: \n(1) Primeras 2 reinicios: cuando no haya cantidad restante de \"Objeto especial\", el Guardián del Secreto puede elegir reiniciar, después del reinicio se restablecerán las cantidades restantes de \"Objeto especial\" y \"Objeto normal\" a su límite; también puede optar por continuar intercambiando, cuando no haya cantidad restante de \"Objeto normal\", debe reiniciar para continuar intercambiando. \n(2) A partir del tercer reinicio: solo se puede reiniciar cuando no haya cantidad restante de \"Objeto normal\", el reinicio restablecerá la cantidad restante de \"Objeto normal\" a su límite, \"Objeto especial\" no se reiniciará. \n4. Después del 16 de septiembre a las 9:00 (GMT+8), los \"Bonos de venta benéfica\" restantes no intercambiados se convertirán en \"Rosa Dorada×5000\" por cada 200, por favor, los Guardianes del Secreto presten atención a revisar su correo. \n\n<Title:Registro de la fuerza especial>\n1. Durante el evento, \"Registro de la fuerza especial: El color de la sangre\" estará disponible de forma gratuita. \n2. Después de que termine el evento, el progreso de la investigación de \"Registro de la fuerza especial: El color de la sangre\" se mantendrá, si no se desbloqueó \"Registro de la fuerza especial: El color de la sangre\" durante el evento, aún se podrá consumir \"Punto de partida real\" × 7 para desbloquearlo después de que termine el evento. \n3. Independientemente de si se realizó durante el evento, tras completar \"Registro de la fuerza especial: El color de la sangre\" se puede obtener \"Posse: El amanecer del milagro\". \n\n<Title:Compensación de reedición>\n1. Los Guardianes del Secreto que ya hayan desbloqueado \"Registro de la fuerza especial: El color de la sangre\" recibirán una compensación de \"Bonos de venta benéfica\" × 700 al desbloquearlo nuevamente durante este evento de reedición. \n2. Los Guardianes del Secreto que ya hayan obtenido el avatar de edición limitada \"Por la Llave de Plata: Salvador\", al obtenerlo nuevamente se convertirá automáticamente en \"Bonos de venta benéfica\" × 2000. \n3. Los Guardianes del Secreto que ya hayan obtenido el material de activación de resonancia \"Corazón de penitencia\", cada vez que obtengan 1 \"Corazón de penitencia\" adicional se convertirá automáticamente en \"Rosa Dorada\" × 5000. \n"
  },
  Activity_56427_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_56428_ActivityName = {
    Text = "Sacrificio abismal · Reproducción"
  },
  Activity_56428_ActivityPlot = {
    Text = "En el reflejo del océano, el sueño del rey se desvanece y el reino de los dioses se corrompe.\nElla viene del sueño antiguo, hacia las ruinas del futuro.\nPregunta al abismo, pero el abismo guarda silencio.\nElla ofrece sacrificios al abismo, y solo se responde a sí misma"
  },
  Activity_56428_ActivityStageEndContent = {
    Text = "Evento finalizado, solo disponible \"Respuesta del abismo\""
  },
  Activity_56428_ActivityTips = {
    Text = "<Title:Descripción general del evento>\n1. Durante el período del evento, los Gardianes del secreto pueden recolectar la moneda del evento a través de los modos de juego por tiempo limitado \"Nacimiento del Reino Divino\", \"Santuario del Rey Dios\" y las \"Recompensas de logros\". La moneda del evento se puede utilizar en \"Respuesta del Abismo\" para realizar ofrendas y obtener recompensas de objetos, incluida la Rueda del destino SR por tiempo limitado \"El Llamado del Mar Profundo\", Piedra filosofal, Núcleo Puro, Núcleo de Vacío y más.\n2. Durante el evento, \"Mundo de Sueños Extraños: Profanación\" estará disponible de forma gratuita. ¡Completar los logros del evento también otorgará el avatar por tiempo limitado \"Por la Llave de Plata: Miryam\"!\n\n<Title:Duración del evento>\n1. Del 4 de noviembre a las 9:00 al 18 de noviembre a las 9:00 (GMT+8), todo el contenido del evento estará disponible para participar.\n2. Del 18 de noviembre a las 9:00 al 25 de noviembre a las 9:00 (GMT+8), solo permanecerán \"Respuesta del Abismo\" y las \"Recompensas de logros\"; el resto del contenido habrá finalizado y no se podrá participar en él.\n\n<Title: Nacimiento del Reino Divino>\n1. \"Nacimiento del Reino Divino\" consta de 5 etapas, desbloqueándose automáticamente 1 etapa cada 2 días.\n2. Cada desafío consumirá 120 de Morfina, y los desafíos superados otorgarán moneda del evento.\n3. Tras completar una etapa, se desbloqueará la función \"Reproducir\" para esa etapa. Ten en cuenta que usar la función \"Reproducir\" no otorgará Tasa de sincronización.\n4. Puedes usar el apoyo de la Asociación de Exalumnos y \"Resonancia: Ofrenda del Abismo\" para ayudarte a superar las etapas con mayor facilidad.\n\n<Title: Beneficio del sacrificio>\n1. Los Gardianes del secreto con Despertados o Ruedas del destino específicos (no es necesario que estén en la alineación) pueden obtener bonificaciones de obtención adicionales de \"Lágrimas del Sacerdote\", \"Sangre del sacerdote\" y \"Médula del sacrificador\" en las recompensas de las tareas de etapa de \"Nacimiento del Reino Divino\" (incluido Reproducir), con las siguientes bonificaciones:\nDespertado \"Miryam\": Despertar Espiritual 0/1/2/3 y superior, bonificación del 20%/30%/40%/50%\nRueda del destino SSR \"Poder del piadoso\": Posición superpuesta 0/1/2/3 y superior, bonificación del 20%/30%/40%/50%\nRueda del destino SR \"El Llamado del Mar Profundo\": Posición superpuesta 0/1/2/3 y superior, bonificación del 20%/30%/40%/50%\n2. El \"Beneficio del sacrificio\" de diferentes Despertados o Ruedas del destino se calculará de forma acumulativa.\n3. Cabe destacar que la recompensa por completar el desafío por primera vez en dificultad locura no se verá afectada por el \"Beneficio del sacrificio\".\n\n<Title:Resonancia: Ofrenda del Abismo>\n1. Los Gardianes del secreto pueden obtener \"Corazón de devoción\" completando los logros del evento.\n2. Consumir \"Corazón de devoción\" activa \"Resonancia: Ofrenda del Abismo\", lo que otorga las siguientes bonificaciones:\n(1) Hace más fuertes a los Gardianes del secreto en el modo de juego del evento \"Nacimiento del Reino Divino\", facilitando los desafíos.\n(2) Aumenta la moneda del evento obtenida tras completar los desafíos de \"Nacimiento del Reino Divino\".\n(3) Activa el modo de juego del evento \"Santuario del Rey Dios\".\n\n<Title: Santuario del Rey Dios>\nTras activar la resonancia \"Prueba de sacrificio\", recibirás automáticamente 60 \"Lágrimas del Sacerdote\" por hora, con un almacenamiento máximo de 25 horas.\n\n<Title: Respuesta del Abismo>\n1. \"Respuesta del Abismo\" tiene tres altares, con los siguientes horarios de apertura:\n\"Altar de las Lágrimas\": del 4 de noviembre a las 9:00 ～ 25 de noviembre a las 9:00.\n\"Altar de la Sangre\": del 6 de noviembre a las 9:00 ～ 25 de noviembre a las 9:00.\n\"Altar de las Almas\": del 8 de noviembre a las 9:00 ～ 25 de noviembre a las 9:00.\n2. Cada ofrenda consumirá 1000 de \"Lágrimas del Sacerdote\"/\"Sangre del sacerdote\"/\"Médula del sacrificador\", otorgando al azar cinco recompensas de objetos del altar.\n3. Las recompensas de objetos de cada altar se clasifican en \"Objeto especial\" y \"Objeto normal\". Al restablecer, puedes restablecer la cantidad restante de recompensas de objetos designados al límite máximo, con las siguientes reglas específicas:\n(1) Para los primeros 2 restablecimientos: cuando los \"Objetos especiales\" no tengan cantidad restante, los Gardianes del secreto pueden optar por restablecer, lo que restablecerá las cantidades restantes de \"Objetos especiales\" y \"Objetos normales\" al límite máximo; también pueden optar por continuar ofreciendo objetos. Cuando los \"Objetos normales\" tampoco tengan cantidad restante, será necesario restablecer para continuar ofreciendo objetos.\n(2) A partir del 3.er restablecimiento: solo se puede realizar un restablecimiento cuando los \"Objetos normales\" no tengan cantidad restante, lo que restablecerá la cantidad restante de \"Objetos normales\" al límite máximo, y los \"Objetos especiales\" ya no se restablecerán.\n\n<Title: Mundo de Sueños Extraños>\n1. Durante el evento, \"Mundo de Sueños Extraños: Profanación\" estará disponible de forma gratuita.\n2. Una vez finalizado el evento, se conservará el progreso de investigación de \"Mundo de Sueños Extraños: Profanación\". Si no se desbloqueó \"Mundo de Sueños Extraños: Profanación\" durante el evento, aún se podrá desbloquear tras el evento consumiendo \"Punto de partida real\" *7.\n3. Independientemente de si es durante el evento o no, completar \"Mundo de Sueños Extraños: Profanación\" otorgará \"Posse: Festival de las Mareas\".\n\n<Title:Compensación de Actividad Despertar Clon>\n1. Los Gardianes del secreto que hayan desbloqueado previamente \"Mundo de Sueños Extraños: Profanación\" recibirán una compensación de \"Lágrimas del Sacerdote\" *700 al volver a desbloquearlo durante esta Actividad Despertar Clon.\n2. Para los Gardianes del secreto que hayan obtenido previamente el avatar por tiempo limitado \"Por la Llave de Plata: Miryam\", al obtenerlo de nuevo, se convertirá automáticamente en \"Lágrimas del Sacerdote\" *2000.\n3. Para los Gardianes del secreto que hayan obtenido previamente el material de activación de resonancia \"Corazón de devoción\", cada \"Corazón de devoción\" adicional se convertirá automáticamente en \"Rosa Dorada\" *5000."
  },
  Activity_56428_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_56429_ActivityName = {
    Text = "A medio paso de distancia"
  },
  Activity_56429_ActivityPlot = {
    Text = "Ella siempre va un paso por delante del mundo.\nUn paso, dos pasos—sus huellas iluminan el camino para todos.\nPero los necios olvidan con demasiada facilidad:\nLa distancia entre la genialidad y la locura\nes de apenas medio paso."
  },
  Activity_56429_ActivityStageEndContent = {
    Text = "El evento ha Terminado. Actualmente, solo \"Enseñanzas del Maestro\" está disponible."
  },
  Activity_56429_ActivityTips = {
    Text = "<Title:Descripción del evento>\nDurante el evento, los Guardianes pueden recolectar la moneda de evento \"Piezas de muñeca\" a través de las mecánicas limitadas \"Puerta de la Nada\" y \"Recompensas por Logros\". Las \"Piezas de muñeca\" pueden intercambiarse por recompensas en \"Enseñanzas del Maestro\", incluyendo la Rueda del destino SR exclusiva del evento \"Bastón del Pastor\", Núcleo de Lumen, Núcleo Puro, Fragmentos de Piedra Sabia, Cristal de Mimesis y otros.\n\n<Title:Puerta de la Nada>\n1. \"Puerta de la Nada\" contiene 9 misiones de materiales que no requieren exploración, solo combate directo, abriéndose 1 por día.\n2. Cada desafío consume 120 puntos de neuropéptido, y al tener éxito se obtienen materiales de entrenamiento y moneda de evento.\n3. Al completar una misión, se desbloquea su función \"Repetición\". Por favor, ten en cuenta: al usar la función \"Repetición\", no se obtiene tasa de sincronización.\n4. Puedes usar el apoyo de los Alumnis para ayudarte a pasar las misiones más fácilmente.\n\n<Title:Bonificación de Piezas de muñeca>\n1. Cuando los Guardianes posean ciertos Cuerpos Despertados o Ruedas del destino específicas (no es necesario tenerlos en batalla), las \"Piezas de muñeca\" obtenidas como recompensa en las misiones de \"Puerta de la Nada\" (incluyendo la repetición) recibirán bonificaciones adicionales de caída, como se detalla a continuación:\nCuerpo Despertado \"Doll: Infierno\": Despertar Espiritual 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%\nRueda del destino SSR \"Títere del Vacío\": Apilamiento 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%\nRueda del destino SR \"Bastón del Pastor\": Apilamiento 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%\n2. Las bonificaciones de \"Piezas de muñeca\" de diferentes Cuerpos Despertados o Ruedas del destino se aplican de forma acumulativa.\n3. Especialmente, las recompensas por primera vez en dificultad Locura no se ven afectadas por las bonificaciones mencionadas anteriormente.\n\n<Title:Enseñanzas del Maestro>\n1. Cada \"Intercambio de Piezas\" consumirá 750 \"Piezas de muñeca\", otorgando aleatoriamente cinco recompensas entre los artículos de \"Enseñanzas del Maestro\".\n2. Las recompensas de artículos en \"Enseñanzas del Maestro\" se dividen en dos tipos: \"Objeto especial\" y \"Objeto normal\". Al reiniciar, se puede restablecer la cantidad restante de recompensas de objetos especiales hasta el límite máximo. Las reglas específicas son las siguientes:\n(1) Primeros 5 reinicios: cuando ya no haya \"Objeto especial\" disponible, los Guardianes pueden elegir reiniciar, lo que restablecerá la cantidad restante de \"Objeto especial\" y \"Objeto normal\" hasta el límite máximo; también pueden optar por continuar intercambiando, y cuando ya no haya \"Objeto normal\" disponible, deberán reiniciar para poder seguir intercambiando.\n(2) A partir del sexto reinicio: solo se podrá reiniciar cuando ya no haya \"Objeto normal\" disponible, el reinicio restablecerá la cantidad restante de \"Objeto normal\" hasta el límite máximo, pero ya no se restablecerá el \"Objeto especial\".\n\n<Title:Duración del Evento>\n1. Del 17 de febrero 09:00 al 3 de marzo 09:00 (GMT+8), todo el contenido mencionado en la descripción del evento estará disponible.\n2. Del 3 de marzo 09:00 al 10 de marzo 09:00 (GMT+8), solo permanecerán disponibles \"Enseñanzas del Maestro\" y \"Recompensas por Logros\", el resto del contenido habrá finalizado y ya no será jugable.\n3. Después del 10 de marzo 09:00 (GMT+8), las \"Piezas de muñeca\" restantes que no hayan sido canjeadas se convertirán en \"Rosa Dorada*40\" por cada intercambio, por favor asegúrate de revisar tu correo."
  },
  Activity_56429_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_56430_ActivityName = {
    Text = "Sinfonía Inmaterial"
  },
  Activity_56430_ActivityPlot = {
    Text = "La sinfonía es un arte de tejido, donde las trayectorias de los instrumentos se entrelazan en un patrón.\nEn su red, cada nota tiene su función.\nEscucha, una sinfonía sublime está por comenzar"
  },
  Activity_56430_ActivityStageEndContent = {
    Text = "Evento finalizado, solo disponible \"Palacio del sueño\""
  },
  Activity_56430_ActivityTips = {
    Text = "<Title:Introducción a la actividad>\n1. Durante el evento, los Guardianes del Secreto pueden recolectar la moneda del evento \"Canto heroico\" a través de los modos limitados \"Sonido atronador\" y \"Recompensa de logro\". \"Canto heroico\" se puede canjear por recompensas abundantes en el \"Palacio del Sueño\", incluyendo la rueda de destino SR limitada del evento \"Presentación que nunca para\", \"Núcleo Puro\", \"Núcleo de Lumen\", \"Fragmentos de Piedra Sabia\", \"Cristal de Mimesis\", entre otros.\n2. Durante el evento, al completar las misiones de \"Recompensa de logro\" se puede obtener el avatar limitado del evento \"Por la Llave de Plata: Hameln\", la rueda de destino SR limitada del evento \"Presentación que nunca para\", Núcleo de plata y una gran cantidad de moneda del evento \"Canto heroico\".\n\n<Title:Tiempo de la actividad>\n1. Del 9 de septiembre a las 9:00 al 23 de septiembre a las 9:00 (GMT+8), todo el contenido del evento está disponible para participar.\n2. Del 23 de septiembre a las 9:00 al 30 de septiembre a las 9:00 (GMT+8), solo se mantendrán el \"Palacio del Sueño\" y \"Recompensa de logro\", el resto del contenido ha finalizado y no se puede participar.\n\n<Title: Sonido atronador>\n1. \"Sonido atronador\" consta de 9 niveles, uno se abrirá automáticamente cada día.\n2. Cada desafío consumirá \"Morfina\" × 120. Al desafiar diferentes niveles, además de obtener diferentes materiales, también se obtendrá la moneda del evento \"Canto heroico\".\n3. Los niveles de este evento son niveles de combate directo, ¡se pueden reproducir después de completarlos! Cada vez que se \"reproduce\" se consumirá \"Morfina\" × 120.\n4. Tenga en cuenta: al usar la función \"reproducir\", no se obtendrá la tasa de sincronización.\n\n<Title: Bonificación de la música>\n1. Los Guardianes del Secreto que posean ciertos Despertados o ruedas de destino (no es necesario que estén en el equipo) pueden hacer que la moneda \"Canto heroico\" en las recompensas de las misiones de los niveles de \"Sonido atronador\" obtengan una bonificación adicional (incluido en la reproducción), las bonificaciones específicas son las siguientes:\n· Despertado \"Hameln\": Despertar 0/1/2/3 y más, bonificación del 20%/30%/40%/50%\n· Rueda de destino SSR \"Réquiem Eterno\": Posición superpuesta 0/1/2/3 y más, bonificación del 20%/30%/40%/50%\n· Rueda de destino SR \"Presentación que nunca para\": Posición superpuesta 0/1/2/3 y más, bonificación del 20%/30%/40%/50%\n2. Las \"bonificaciones de música\" de diferentes Despertados o ruedas de destino se calcularán de manera acumulativa.\n3. Especialmente, las recompensas del primer desafío de dificultad locura no se verán afectadas por las \"bonificaciones de música\".\n\n<Title: Palacio del Sueño>\n1. \"Palacio del Sueño\" solo estará abierto del 9 de septiembre a las 9:00 al 30 de septiembre a las 9:00 (GMT+8).\n2. Después del 30 de septiembre a las 9:00 (GMT+8), la \"Canto heroico\" restante no canjeada se recuperará a razón de 40 \"Rosa Dorada\" por cada uno, los Guardianes del Secreto deben estar atentos a revisar su correo."
  },
  Activity_56430_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_56431_ActivityName = {
    Text = "Alineación de las estrellas"
  },
  Activity_56431_ActivityPlot = {
    Text = "El momento de la alineación de las estrellas está por llegar, las primeras vibraciones en su vientre se sienten como un tambor.\nLos pesares de las noches oscuras que la atormentaron durante años están a punto de llegar a su fin, acompañados por el llanto de inumerables creyentes.\nDesde su @1 oscuridad @2, la gran @3 descenderá al mundo"
  },
  Activity_56431_ActivityStageEndContent = {
    Text = "La actividad ha terminado, actualmente solo puedes participar en \"eclosión del embrión sagrado\""
  },
  Activity_56431_ActivityTips = {
    Text = "<Title:Descripción del evento>\n1. Durante el evento, los Guardianes del Secreto pueden recolectar tres tipos de \"Embrión\" a través de las mecánicas limitadas \"Útero Oscuro\" y \"Recompensa de logro\". Los \"Embriones\" se pueden canjear por recompensas de objetos en \"Eclosión del Feto Sagrado\", incluyendo la rueda del destino SR exclusiva del evento \"Sueño Bajo el Glaciar\", \"Núcleo Puro\", \"Núcleo de Lumen\", \"Fragmentos de Piedra Sabia\", \"Cristal de Mimesis\", entre otros.\n2. Durante el evento, completar las misiones de \"Recompensa de logro\" permitirá obtener el avatar exclusivo del evento \"Por la Llave de Plata: Goliath\", la rueda del destino SR exclusiva del evento \"Sueño Bajo el Glaciar\" y una gran cantidad de \"Embriones\".\n\n<Title:Tiempo del evento>\n1. Del 29 de julio a las 9:00 al 12 de agosto a las 9:00 (GMT+8), todos los contenidos del evento estarán disponibles para participar.\n2. Del 12 de agosto a las 9:00 al 19 de agosto a las 9:00 (GMT+8), solo estarán disponibles \"Eclosión del Feto Sagrado\" y \"Recompensa de logro\", los demás contenidos habrán finalizado y no se podrán participar.\n\n<Title: Útero Oscuro>\n1. \"Útero Oscuro\" contiene 7 niveles, uno se abrirá automáticamente cada día.\n2. Cada intento de desafío consumirá \"Morfina\" × 120, y al tener éxito en el desafío se obtendrán las monedas del evento \"Embrión ignorante\", \"Embrión sin deseo\" y \"Embrión insaciable\".\n3. Después de completar un nivel, se desbloqueará la función de \"Reproducir\" para ese nivel. Tenga en cuenta: al usar la función de \"Reproducir\", no se obtendrá la tasa de sincronización.\n4. Se puede utilizar la asistencia de la asociación de exalumnos para ayudarle a completar los niveles más fácilmente.\n5. Después de completar un nivel en cualquier dificultad, se desbloqueará la dificultad de locura para ese nivel. Completar la primera vez en la dificultad de locura otorgará una generosa recompensa de monedas del evento.\n6. Tenga en cuenta: el desafío de dificultad de locura no consume Morfina, no se puede reproducir, y después de la primera vez, los intentos repetidos no otorgarán más recompensas de monedas del evento.\n\n<Title: Bonificación de Embrión>\n1. Los Guardianes del Secreto que tengan un Despertado específico o una rueda del destino (no es necesario que estén en el equipo) pueden hacer que las recompensas de la misión del nivel \"Útero Oscuro\" de \"Embrión ignorante\", \"Embrión sin deseo\" y \"Embrión insaciable\" obtengan un aumento de caída adicional (incluyendo la reproducción), las bonificaciones específicas son las siguientes:\n· Despertado \"Murphy\": Despertar 0/1/2/3 y más, bonificación 20%/30%/40%/50%\n· Rueda del destino SSR \"Nacimiento Secreto\": Posición superpuesta 0/1/2/3 y más, bonificación 20%/30%/40%/50%\n· Rueda del destino SR \"Sueño Bajo el Glaciar\": Posición superpuesta 0/1/2/3 y más, bonificación 20%/30%/40%/50%\n2. Las \"bonificaciones de Embrión\" de diferentes Despertados o ruedas del destino se suman de forma acumulativa.\n3. Especialmente, las recompensas del primer desafío en la dificultad de locura no se verán afectadas por las \"bonificaciones de Embrión\".\n\n<Title: Eclosión del Feto Sagrado>\n1. \"Eclosión del Feto Sagrado\" solo estará abierta del 29 de julio a las 9:00 al 19 de agosto a las 9:00 (GMT+8).\n2. Después del 19 de agosto a las 9:00 (GMT+8), los \"Embriones\" restantes no canjeados se recuperarán a razón de 40 \"Rosa Dorada\" por cada uno, por favor, los Guardianes del Secreto revisen su correo."
  },
  Activity_56431_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_56432_ActivityName = {
    Text = "Cuando la montaña nevada se derrita"
  },
  Activity_56432_ActivityPlot = {
    Text = "La nieve y el hielo de Elworth nunca se deshacen, al igual que su odio. \n Cuando el futuro y el pasado entrelazan sus manos, el guerrero levantará su espada y cargará contra el destino en busca de venganza. \n Cuando ella se enfrente a las olas negras, eres su estandarte"
  },
  Activity_56432_ActivityStageEndContent = {
    Text = "Evento finalizado, solo disponible \"Boca de la montaña\""
  },
  Activity_56432_ActivityTips = {
    Text = "<Title:Introducción a la actividad>\n1. Durante el evento, los Guardianes del secreto pueden recolectar tres tipos de \"capullos\" a través de los modos limitados \"Ambición de la Bestia\" y \"Recompensas de logros\". Los \"capullos\" se pueden usar en \"Boca gigante de la montaña\" para intercambiar y obtener recompensas, incluidas la rueda SR limitada del evento \"Hasta la fusión de la montaña de nieve\", \"Núcleo Puro\", \"Núcleo de Lumen\", \"Fragmentos de Piedra Sabia\", \"Cristal de Mimesis\", entre otros. \n2. Durante el evento, \"Registro de la fuerza especial: El retorno de Elworth\" estará disponible de forma gratuita. \n\n<Title:Tiempo de la actividad>\n1. Del 7 de octubre a las 9:00 - 21 de octubre a las 9:00 (GMT+8), todos los contenidos del evento son accesibles. \n2. Del 21 de octubre a las 9:00 - 28 de octubre a las 9:00 (GMT+8), solo se mantendrán \"Boca gigante de la montaña\" y \"Recompensas de logros\", el resto de los contenidos habrá finalizado y no se podrá participar. \n\n<Title: Ambición de la Bestia>\n1. \"Ambición de la Bestia\" consta de 5 niveles, uno se abrirá automáticamente cada 2 días. \n2. Cada desafío consumirá \"Morfina\" × 120, y si el desafío es exitoso, se obtendrán monedas del evento \"Brote helado\", \"Brote de flor plateada con escarcha\" y \"Brote de sol\". \n3. Después de completar un nivel, se desbloqueará la función de \"Reproducción\" de ese nivel. Por favor, ten en cuenta: al usar la función de \"Reproducción\", no se podrá obtener tasa de sincronización. \n4. Puedes usar la ayuda de la asociación de exalumnos y \"Resonancia: Devorar montañas\" para facilitar el paso de los niveles. \n5. Al segundo día después de desbloquear un nivel, se desbloqueará la dificultad de locura de ese nivel. Completar la primera vez en dificultad de locura otorgará generosas recompensas en monedas del evento. \n6. Por favor, ten en cuenta: los desafíos de dificultad de locura no consumen Morfina, no se pueden reproducir, y después de completar la primera vez, repetir el desafío no otorgará más recompensas en monedas del evento. \n\n<Title: Bonificación de capullos>\n1. Los Guardianes del secreto que tengan un Despertado o una rueda específicos (no es necesario que estén en el equipo) pueden hacer que las recompensas de las misiones de los niveles de \"Ambición de la Bestia\" obtengan una bonificación adicional en la caída de \"Brote helado\", \"Brote de flor plateada con escarcha\" y \"Brote de sol\" (incluyendo la reproducción), las bonificaciones específicas son las siguientes: \n· Despertado \"Cadena de sangre · Helot\": Despertar 0/1/2/3 y más, bonificación del 20%/30%/40%/50% \n· Rueda SSR \"Sumergirse en Carmesí\": Posición 0/1/2/3 y más, bonificación del 20%/30%/40%/50% \n· Rueda SR \"Hasta la fusión de la montaña de nieve\": Posición 0/1/2/3 y más, bonificación del 20%/30%/40%/50% \n2. Las \"bonificaciones de capullos\" de diferentes Despertados o ruedas se calcularán de forma acumulativa. \n3. De manera especial, las recompensas por completar la primera vez en dificultad de locura no se verán afectadas por las \"bonificaciones de capullos\". \n\n<Title:Resonancia: Devorar montañas>\n1. Los Guardianes del secreto pueden obtener \"Corazón Devorador\" completando logros del evento. \n2. Al consumir \"Corazón Devorador\", se activa \"Resonancia: Devorar montañas\", lo que permite a los Guardianes del secreto volverse más fuertes en el modo de juego del evento \"Ambición de la Bestia\", haciendo los desafíos más fáciles. \n\n<Title: Boca gigante de la montaña>\n1. \"Boca gigante de la montaña\" tiene tres tiendas de intercambio, con los siguientes horarios de apertura: \n· \"Ambición devoradora\": se abre el 7 de octubre a las 9:00. \n· \"Espíritu de venganza\": se abre el 9 de octubre a las 9:00. \n· \"Esperanza de resurrección\": se abre el 11 de octubre a las 9:00. \n2. Cada intercambio consumirá 1000 \"Brote helado\"/\"Brote de flor plateada con escarcha\"/\"Brote de sol\", y se recibirán aleatoriamente cinco recompensas de la tienda de intercambio. \n3. Las recompensas de cada tienda de intercambio se dividen en dos tipos: \"Objetos especiales\" y \"Objetos normales\", y al reiniciar se puede restablecer la cantidad restante de los objetos especiales a su límite, las reglas específicas son: \n(1) Primeras 2 reinicios: cuando no haya cantidad restante de \"Objetos especiales\", el Guardián del secreto puede optar por reiniciar, y al reiniciar se restablecerán las cantidades restantes de \"Objetos especiales\" y \"Objetos normales\" a su límite; también puede optar por continuar intercambiando, cuando no haya cantidad restante de \"Objetos normales\", se debe reiniciar para continuar intercambiando. \n(2) A partir del tercer reinicio: solo se puede reiniciar cuando no haya cantidad restante de \"Objetos normales\", y el reinicio restablecerá la cantidad restante de \"Objetos normales\" a su límite, \"Objetos especiales\" no se reiniciarán. \n4. Después del 28 de octubre a las 9:00 (GMT+8), los \"capullos\" no intercambiados restantes se reciclarán a razón de 40 \"Rosa Dorada\" por cada uno, por favor, los Guardianes del secreto presten atención a revisar su correo. \n\n<Title: Registro de la fuerza especial>\n1. Durante el evento, \"Registro de la fuerza especial: El retorno de Elworth\" estará disponible de forma gratuita. Cada dos días se lanzará un nuevo evento, después de completar \"Registro de la fuerza especial: El retorno de Elworth\" se podrán obtener recompensas como Núcleo de plata, y la rueda SR limitada del evento \"Hasta la fusión de la montaña de nieve\" en las recompensas de logros, las recompensas de logros solo estarán disponibles durante el evento, y después de que finalice el evento no se podrá completar ni reclamar. \n2. Después de que finalice el evento, el progreso de la investigación de \"Registro de la fuerza especial: El retorno de Elworth\" se mantendrá, si durante el evento no se desbloqueó \"Registro de la fuerza especial: El retorno de Elworth\", después de que finalice el evento aún se podrá consumir \"Punto de partida real\" × 7 para desbloquear. \n3. Independientemente de si fue durante el evento o no, después de completar \"Registro de la fuerza especial: El retorno de Elworth\", se podrá obtener \"Posse: La resolución de las montañas\"."
  },
  Activity_56432_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_56433_ActivityName = {
    Text = "Manual del detective"
  },
  Activity_56433_ActivityPlot = {
    Text = "Un manual ordinario.\nRegistra las experiencias de un detective durante años.\nEspero que inspire a los jóvenes aspirantes a detectives"
  },
  Activity_56433_ActivityStageEndContent = {
    Text = "La actividad ha terminado, actualmente solo puedes participar en \"club de la buena suerte\""
  },
  Activity_56433_ActivityTips = {
    Text = "<Title:Descripción del evento>\n1. Durante el evento, los Guardianes del Secreto pueden recolectar la moneda del evento \"Ficha decisiva\" a través de las mecánicas limitadas \"Leyenda de la noche lunar\" y \"Recompensa de logro\". \"Ficha decisiva\" se puede canjear en \"Club de la Suerte\" por recompensas abundantes, incluyendo la rueda del destino SR exclusiva del evento \"Roulette del Destino\", \"Núcleo Puro\", \"Núcleo de Lumen\", \"Fragmentos de Piedra Sabia\", \"Cristal de Mimesis\", entre otros. \n2. Durante el evento, completar las tareas de \"Recompensa de logro\" otorgará el avatar exclusivo del evento \"Por la Llave de Plata: Ryker\", la rueda del destino SR exclusiva del evento \"Roulette del Destino\", núcleos de plata y una gran cantidad de moneda del evento \"Ficha decisiva\".\n3. Durante el evento, \"Registro de la fuerza especial: Buena caza!\" se abrirá de forma gratuita. \n\n<Title:Tiempo del evento>\n1. Del 12 de agosto a las 9:00 al 26 de agosto a las 9:00 (GMT+8), todo el contenido del evento estará disponible para participar. \n2. Del 26 de agosto a las 9:00 al 2 de septiembre a las 9:00 (GMT+8), solo se conservarán \"Club de la Suerte\" y \"Recompensa de logro\", el resto del contenido habrá finalizado y no estará disponible. \n\n<Title: Leyenda de la noche lunar>\n1. \"Leyenda de la noche lunar\" consta de 9 niveles, uno se abrirá automáticamente cada día. \n2. Cada desafío consumirá \"Morfina\" × 120. Al desafiar diferentes niveles, además de obtener diferentes materiales, también se obtendrá la moneda del evento \"Ficha decisiva\". \n3. Los niveles de este evento son niveles de combate directo, ¡se pueden reproducir después de completarlos! Cada vez que se \"reproduce\" se consumirá \"Morfina\" × 120. \n4. Por favor, ten en cuenta: al usar la función de \"reproducción\", no se obtendrá la tasa de sincronización. \n\n<Title: Bonificación de fichas>\n1. Los Guardianes del Secreto que posean ciertos Despertados o Ruedas del destino (no es necesario que estén en el equipo) pueden hacer que la recompensa de \"Ficha decisiva\" en las misiones de los niveles de \"Leyenda de la noche lunar\" obtenga una bonificación adicional (incluida la reproducción), la bonificación específica es la siguiente: \n· Despertado \"Ryker\": Despertar 0/1/2/3 y superior, bonificación 20%/30%/40%/50%\n· Rueda del destino SSR \"Hora de la Fortuna\": Posición superpuesta 0/1/2/3 y superior, bonificación 20%/30%/40%/50%\n· Rueda del destino SR \"Roulette del Destino\": Posición superpuesta 0/1/2/3 y superior, bonificación 20%/30%/40%/50%\n2. La \"bonificación de fichas\" de diferentes Despertados o Ruedas del destino se contabiliza de forma acumulativa. \n3. Especialmente, la recompensa del primer desafío de dificultad locura no se verá afectada por la \"bonificación de fichas\". \n\n<Title: Club de la Suerte>\n1. \"Club de la Suerte\" solo estará abierto del 12 de agosto a las 9:00 al 2 de septiembre a las 9:00 (GMT+8). \n2. Después del 2 de septiembre a las 9:00 (GMT+8), las \"Fichas decisivas\" no canjeadas restantes se recuperarán a una tasa de 40 \"Rosa Dorada\" por cada ficha canjeada, por favor, los Guardianes del Secreto deben estar atentos a su correo. \n\n<Title:Registro de la fuerza especial>\n1. En \"Registro de la fuerza especial: Buena caza!\", los Guardianes del Secreto utilizarán un equipo especial que incluye la historia predefinida \"Ryker\" para enfrentar desafíos. \n2. Completar \"Registro de la fuerza especial: Buena caza!\" otorgará la nueva llave \"Llave: El grito de un arma\"."
  },
  Activity_56433_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_56434_ActivityName = {
    Text = "Puerta de los Mil Fenómenos"
  },
  Activity_56434_ActivityPlot = {
    Text = "Nadie sabe cuánto tiempo ha permanecido en silenciosa guardia ante la Puerta de la Pobreza Extrema.\nNunca tuvo la intención de manifestarse en ningún mundo tangible, ni de ser arrastrada por ninguna corriente espacio–temporal.\nAllí, en la Puerta, permaneció imperturbable—\nHasta el momento en que sus ojos se encontraron con los tuyos."
  },
  Activity_56434_ActivityStageEndContent = {
    Text = "El evento ha Terminado. Actualmente, solo \"Eco\" está disponible."
  },
  Activity_56434_ActivityTips = {
    Text = "<Title:Descripción del evento>\n1. Durante el evento, los guardianes podrán recolectar la moneda de evento \"agujas finales\" a través de las actividades limitadas \"prueba final\" y \"recompensas por logros\". Las \"agujas finales\" podrán canjearse por generosas recompensas en \"eco\", incluyendo la rueda de destino SR exclusiva del evento \"puerta de la verdad\", núcleo inmaculado, núcleo luminoso, astillas de piedra preciosa y cristal de imitación, entre otros.\n2. Durante el evento, al completar las tareas de \"recompensas por logros\" podrás obtener el avatar exclusivo del evento \"en nombre de la llave plateada: Tavy\", la rueda de destino SR exclusiva del evento \"puerta de la verdad\", núcleo plateado y una gran cantidad de moneda de evento \"agujas finales\".\n\n<Title:Duración del evento>\n1. Del 18 de noviembre 9:00 al 2 de diciembre 9:00 (GMT+8), todas las actividades estarán disponibles.\n2. Del 2 de diciembre 9:00 al 9 de diciembre 9:00 (GMT+8), solo permanecerán \"eco\" y \"recompensas por logros\", el resto de contenidos finalizarán y ya no estarán disponibles.\n\n<Title:Prueba final>\n1. \"Prueba final\" contiene 9 etapas, se abre automáticamente 1 por día.\n2. Cada intento consumirá 120 puntos de neuropéptido. Al desafiar diferentes etapas, además de obtener distintas recompensas de materiales, también obtendrás la moneda de evento \"agujas finales\".\n3. Las etapas de este evento son misiones de materiales de combate directo y podrán repetirse tras completarlas. Cada \"repetición\" consumirá 120 puntos de neuropéptido.\n4. Por favor, tenga en cuenta: al usar la función \"repetición\" no se obtendrá tasa de sincronización.\n\n<Title:Bonificación de agujas finales>\n1. Si los guardianes poseen ciertos cuerpos de despertar o ruedas de destino específicas (no es necesario tenerlos activos), obtendrán una bonificación adicional de \"agujas finales\" en las recompensas de las etapas de \"prueba final\" (incluyendo la repetición). Las bonificaciones específicas son las siguientes:\n· Cuerpo de despertar \"Tavy\": con activación 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%.\n· Rueda de destino SSR \"rueda oculta\": con superposición 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%.\n· Rueda de destino SR \"puerta de la verdad\": con superposición 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%.\n2. Las bonificaciones de \"agujas finales\" de diferentes cuerpos de despertar o ruedas de destino se acumulan.\n3. Especialmente, las recompensas por primera vez en dificultad maníaca no se verán afectadas por la bonificación de \"agujas finales\".\n\n<Title:Eco>\n1. \"Eco\" solo estará disponible del 18 de noviembre 9:00 al 9 de diciembre 9:00 (GMT+8).\n2. Después del 9 de diciembre 9:00 (GMT+8), las \"agujas finales\" restantes serán recuperadas a razón de cada una canjeada por \"rosa dorada*40\". Por favor, recuerda revisar tu correo."
  },
  Activity_56434_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_56435_ActivityName = {
    Text = "Sanación múltiple · Réplica"
  },
  Activity_56435_ActivityPlot = {
    Text = "Hysteria, también conocida como histeria.\nEn su época, era sinónimo de muerte.\n\nAfortunadamente, los científicos e investigadores de mitag están igualmente locos: están decididos a resolver este problema"
  },
  Activity_56435_ActivityStageEndContent = {
    Text = "Evento finalizado, solo disponible \"Análisis de personalidad\""
  },
  Activity_56435_ActivityTips = {
    Text = "<Title:Descripción de la actividad>\n1. Durante el evento, los Guardianes del Secreto pueden recolectar la moneda del evento \"Puzles de Memoria\" a través de las modalidades temporales \"Código de Memoria\", \"Almacenamiento en el borde\" y \"Recompensa de logro\". Los \"Puzles de Memoria\" se pueden usar para comprar artículos en \"Análisis de personalidad\", incluyendo la rueda del destino SR exclusiva del evento \"Determinación del Bacalao Plateado\", Núcleo de Lumen, Núcleo Puro, entre otros.\n2. Durante el evento, el \"Registro de la fuerza especial: Fisión Tranquila\" se desbloqueará de forma gratuita por tiempo limitado, y completar los logros del evento también otorgará el avatar exclusivo del evento \"Por la Llave de Plata:\"24\"\"!\n\n<Title:Tiempo de la actividad>\n1. Del 21 de octubre a las 9:00 hasta el 4 de noviembre a las 9:00 (GMT+8), todas las modalidades del evento estarán disponibles para participar.\n2. Del 4 de noviembre a las 9:00 hasta el 11 de noviembre a las 9:00 (GMT+8), solo se podrá participar en \"Análisis de personalidad\" y en la recompensa de logro.\n\n<Title:Código de Memoria>\n1. \"Código de Memoria\" consta de 5 niveles, uno se desbloqueará automáticamente cada 2 días.\n2. Cada desafío consumirá \"Morfina\" × 120, y al completar el desafío se obtendrá moneda del evento.\n3. Después de completar un nivel, se desbloqueará la función de \"Reproducción\" de ese nivel. Tenga en cuenta: al utilizar la función \"Reproducción\", no se obtendrá tasa de sincronización.\n4. Se pueden usar aliados de la asociación y \"Resonancia: Síndrome de separación\" para ayudarte a superar los niveles más fácilmente.\n\n<Title:Bonificación de racionalidad>\n1. Los Guardianes del Secreto que posean un Despertado o rueda del destino específicos (no se requiere que estén en el campo de batalla) pueden obtener un aumento adicional en la caída de \"Puzles de Memoria\" en las recompensas de las misiones del nivel \"Código de Memoria\". Los aumentos específicos son los siguientes:\n· Despertado \"24\": Despertar 0/1/2/3 y más, bonificación del 20%/30%/40%/50%.\n· Rueda del destino SSR \"Restitución de la forma alterada\": Posicionamiento 0/1/2/3 y más, bonificación del 20%/30%/40%/50%.\n· Rueda del destino SR \"Determinación del Bacalao Plateado\": Posicionamiento 0/1/2/3 y más, bonificación del 20%/30%/40%/50%.\n2. Las \"bonificaciones de racionalidad\" de diferentes Despertados o ruedas del destino se suman. \n3. Especialmente, la recompensa del primer desafío de dificultad locura no se verá afectada por la \"bonificación de racionalidad\".\n\n<Title:Resonancia: Síndrome de separación>\n1. Los Guardianes del Secreto pueden obtener \"Corazón dividido\" al completar logros del evento.\n2. Consumir \"Corazón dividido\" y activar \"Resonancia: Síndrome de separación\" otorgará las siguientes bonificaciones:\n(1) Hará que los Guardianes sean más fuertes en las modalidades del evento \"Código de Memoria\" y \"Registro de la fuerza especial: Fisión Tranquila\", facilitando los desafíos.\n(2) Aumentará las recompensas obtenidas tras completar el desafío \"Código de Memoria\".\n(3) Activará la modalidad del evento \"Almacenamiento en el borde\".\n\n<Title: Almacenamiento en el borde>\n1. Tras activar la resonancia \"Diagnóstico: Fisura de personalidad\", se obtendrán automáticamente 60 \"Puzzle de Memoria α\" cada hora, con un máximo de 25 horas almacenadas.\n2. Tras activar la resonancia \"Conocimiento armonizado\", se obtendrán automáticamente 30 \"Puzzle de Memoria β\" cada hora, con un máximo de 25 horas almacenadas.\n\n<Title:Registro de la fuerza especial>\n1. Durante el evento, el \"Registro de la fuerza especial: Fisión Tranquila\" se podrá desbloquear de forma gratuita.\n2. Después de que finalice el evento, el progreso de investigación del \"Registro de la fuerza especial: Fisión Tranquila\" se mantendrá, y completar eventos de investigación no finalizados durante el evento otorgará recompensas de investigación consistentes con las del evento. Si no se desbloqueó el \"Registro de la fuerza especial: Fisión Tranquila\" durante el evento, aún se podrá consumir \"Punto de partida real\" × 7 para desbloquearlo después de que finalice el evento.\n3. Independientemente de si fue durante el evento o no, al completar el \"Registro de la fuerza especial: Fisión Tranquila\" se obtendrá \"Posse: Toda ella\".\n\n<Title:Compensación de recuperación>\n1. Los Guardianes del Secreto que ya hayan desbloqueado el \"Registro de la fuerza especial: Fisión Tranquila\" recibirán una compensación de \"Puzzle de Memoria α\" × 700 al desbloquearlo nuevamente durante este evento de recuperación.\n2. Los Guardianes del Secreto que ya hayan obtenido el avatar exclusivo del evento \"Por la Llave de Plata:\"24\"\" recibirán automáticamente \"Puzzle de Memoria α\" × 2000 al volver a obtenerlo.\n3. Los Guardianes del Secreto que ya hayan obtenido el material de activación de resonancia \"Corazón dividido\" recibirán automáticamente \"Rosa Dorada\" × 5000 por cada \"Corazón dividido\" adicional que obtengan.\n"
  },
  Activity_56435_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_56436_ActivityName = {
    Text = "Banquete ardiente·Reedición"
  },
  Activity_56436_ActivityPlot = {
    Text = "Isaralu, la ciudad en el lago, supuestamente es el lugar de origen de wanda.\nEsta vez cruzarás la puerta del sueño, llegando a un antiguo grupo de torres llenas de campanas"
  },
  Activity_56436_ActivityStageEndContent = {
    Text = "La actividad ha terminado, actualmente solo puedes participar en \"el cofre del tesoro de wanda\""
  },
  Activity_56436_ActivityTips = {
    Text = "<Title:Resumen del evento>\n1. Durante el evento, los Gardianes del secreto pueden recolectar las monedas del evento \"Tibia primigenia\", \"Amónito de hojas redondas\" y \"Ruinas Espirales\" a través del modo de juego por tiempo limitado \"Banquete ardiente\" y las \"Recompensas de logros\". Estas monedas se pueden usar en \"La Caja de Tesoros Extraordinarios de Wanda\" para comprar objetos, incluida la Rueda del destino SR exclusiva del evento \"La mirada de Isarau\", Núcleo de Lumen, Núcleo Puro, etc.\n2. Durante el evento, \"Inmersión en la conciencia: Banquete ardiente\" tendrá acceso gratuito por tiempo limitado, ¡y completar los logros del evento otorga el avatar exclusivo del evento \"Por la Llave de Plata: Wanda\"!\n\n<Title:Duración del evento>\n1. Desde las 9:00 del 23 de septiembre hasta las 9:00 del 7 de octubre (GMT+8), todos los modos de juego del evento estarán disponibles.\n2. Desde las 9:00 del 7 de octubre hasta las 9:00 del 14 de octubre (GMT+8), solo se podrá acceder a \"La Caja de Tesoros Extraordinarios de Wanda\" y a las recompensas de logros.\n\n<Title:Ciudad en el lago>\n1. Hay 7 fases en \"Ciudad en el lago\", y se desbloquea una automáticamente cada día.\n2. Cada desafío consume 120 de Morfina, y superarlo otorga monedas del evento.\n3. Tras superar una fase, se desbloquea la función \"Reproducir\" para esa fase. Nota: usar \"Reproducir\" no otorgará Tasa de sincronización.\n4. Puedes usar el apoyo de Exalumnos y \"Resonancia: Orden secreto\" para ayudarte a completar las fases más fácilmente.\n\n<Title:Bonificación preciosa>\n1. Poseer Despertados o Ruedas del destino específicos (no es necesario usarlos en batalla) otorga botines adicionales de monedas del evento en las fases de \"Ciudad en el lago\", con las siguientes bonificaciones específicas:\nDespertado \"Wanda\": niveles de Despertar Espiritual 0/1/2/3+, bonificaciones del 20%/30%/40%/50%.\nRueda del destino SSR \"Edicto de la Reina\": niveles de Posición superpuesta 0/1/2/3+, bonificaciones del 20%/30%/40%/50%.\nRueda del destino SR \"La mirada de Isarau\": niveles de Posición superpuesta 0/1/2/3+, bonificaciones del 20%/30%/40%/50%.\n2. Las \"Bonificaciones preciosas\" de diferentes Despertados o Ruedas del destino se acumulan en el cálculo.\n3. Ten en cuenta que la recompensa por completar por primera vez en la dificultad Locura no se ve afectada por las Bonificaciones preciosas.\n\n<Title:Resonancia: Orden secreto>\n1. Los Gardianes del secreto pueden obtener \"Corazón del placer\" al completar logros del evento.\n2. Usar \"Corazón del placer\" activa \"Resonancia: Orden secreto\", haciendo más fuertes a los Gardianes del secreto y otorgando monedas adicionales del evento en \"Ciudad en el lago\".\n\n<Title:Inmersión en la conciencia>\n1. Durante el evento, \"Banquete ardiente\" se podrá desbloquear de forma gratuita.\n2. Tras el evento, se mantendrá el progreso en \"Banquete ardiente\", y los eventos de investigación incompletos seguirán otorgando las mismas recompensas. Si \"Banquete ardiente\" no se desbloquea durante el evento, se podrá acceder más adelante consumiendo 3 \"Punto de partida real\".\n3. Completar \"Banquete ardiente\" otorga \"Posse: Fiesta de la decadencia\", independientemente del período del evento.\n\n<Title:Compensación de la Actividad Despertar Clon>\n1. Los Gardianes del secreto que hayan desbloqueado previamente \"Inmersión en la conciencia: Banquete ardiente\" recibirán 300 \"Tibia primigenia\" como compensación si se vuelve a desbloquear durante esta Actividad Despertar Clon.\n2. En el caso del avatar exclusivo del evento \"Por la Llave de Plata: Wanda\" obtenido anteriormente, los duplicados se convertirán en 2000 \"Tibia primigenia\".\n3. En el caso del material de activación de resonancia \"Corazón del placer\" obtenido anteriormente, cada excedente se convertirá en 5000 \"Rosa Dorada\"."
  },
  Activity_56436_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_56477_ActivityName = {
    Text = "Profanación"
  },
  Activity_56478_ActivityName = {
    Text = "Buena caza!"
  },
  Activity_56479_ActivityName = {
    Text = "Pastor de Almas"
  },
  Activity_56480_ActivityName = {
    Text = "Fiesta Ardiente"
  },
  Activity_56481_ActivityName = {
    Text = "Los regresantes de Elworth"
  },
  Activity_56482_ActivityName = {
    Text = "Fisión Tranquila"
  },
  Activity_59841_ActivityName = {
    Text = "Paquete de Crecimiento Supervalue (Abandonado)"
  },
  Activity_59841_ActivityPlot = {
    Text = [[
Tras la compra, "Daffodil" puede crecer hasta
<BlueQuality:Nv50>, <BlueQuality:Todas las habilidades Nv4>]]
  },
  Activity_59842_ActivityName = {
    Text = "Paquete de Crecimiento Supervalue (Abandonado)"
  },
  Activity_59842_ActivityPlot = {
    Text = [[
Tras la compra, "Wanda" puede crecer hasta
<BlueQuality:Nv50>, <BlueQuality:Todas las habilidades Nv4>]]
  },
  Activity_59843_ActivityName = {
    Text = "Paquete de Crecimiento Supervalue (Abandonado)"
  },
  Activity_59843_ActivityPlot = {
    Text = [[
Tras la compra, "Tulu" puede crecer hasta
<BlueQuality:Nv50>, <BlueQuality:Todas las habilidades Nv4>]]
  },
  Activity_59844_ActivityName = {
    Text = "Paquete de Crecimiento Supervalue (Abandonado)"
  },
  Activity_59844_ActivityPlot = {
    Text = [[
Tras la compra, "Thais" puede crecer hasta
<BlueQuality:Nv50>, <BlueQuality:Todas las habilidades Nv4>]]
  },
  Activity_59845_ActivityName = {
    Text = "Paquete de Crecimiento Supervalue (Abandonado)"
  },
  Activity_59845_ActivityPlot = {
    Text = [[
Tras la compra, "Miryam" puede crecer hasta
<BlueQuality:Nv50>, <BlueQuality:Todas las habilidades Nv4>]]
  },
  Activity_59846_ActivityName = {
    Text = "Paquete de Crecimiento Supervalue (Abandonado)"
  },
  Activity_59846_ActivityPlot = {
    Text = [[
Tras la compra, "Hameln" puede crecer hasta
<BlueQuality:Nv50>, <BlueQuality:Todas las habilidades Nv4>]]
  },
  Activity_59847_ActivityName = {
    Text = "Ofrenda Conmemorativa de la Travesía VIII"
  },
  Activity_59847_ActivityPlot = {
    Text = "Un recuerdo sellado y archivado, un viaje registrado hacia el pasado. En los momentos de remembranza, no olvides ofrecer tu reverente Visitar."
  },
  Activity_59848_ActivityName = {
    Text = "Ofrenda Conmemorativa de la Travesía III"
  },
  Activity_59848_ActivityPlot = {
    Text = "Un recuerdo sellado y archivado, un viaje registrado hacia el pasado. En los momentos de remembranza, no olvides ofrecer tu reverente Visitar."
  },
  Activity_59849_ActivityName = {
    Text = "Paquete de Crecimiento Supervalue (Abandonado)"
  },
  Activity_59849_ActivityPlot = {
    Text = [[
Tras la compra, "Helot: Catena" puede crecer hasta
<BlueQuality:Nv50>, <BlueQuality:Todas las habilidades Nv4>]]
  },
  Activity_59850_ActivityName = {
    Text = "Ofrenda Conmemorativa de la Travesía I"
  },
  Activity_59850_ActivityPlot = {
    Text = "Un recuerdo sellado y archivado, un viaje registrado hacia el pasado. En los momentos de remembranza, no olvides ofrecer tu reverente Visitar."
  },
  Activity_59851_ActivityName = {
    Text = "Ofrenda Conmemorativa de la Travesía: Precuela"
  },
  Activity_59851_ActivityPlot = {
    Text = "Un recuerdo sellado y archivado, un viaje registrado hacia el pasado. En los momentos de remembranza, no olvides ofrecer tu reverente Visitar."
  },
  Activity_59852_ActivityName = {
    Text = "Ofrenda Conmemorativa de la Travesía VII"
  },
  Activity_59852_ActivityPlot = {
    Text = "Un recuerdo sellado y archivado, un viaje registrado hacia el pasado. En los momentos de remembranza, no olvides ofrecer tu reverente Visitar."
  },
  Activity_59853_ActivityName = {
    Text = "Ofrenda Conmemorativa de la Travesía VI"
  },
  Activity_59853_ActivityPlot = {
    Text = "Un recuerdo sellado y archivado, un viaje registrado hacia el pasado. En los momentos de remembranza, no olvides ofrecer tu reverente Visitar."
  },
  Activity_59854_ActivityName = {
    Text = "Ofrenda Conmemorativa de la Travesía V"
  },
  Activity_59854_ActivityPlot = {
    Text = "Un recuerdo sellado y archivado, un viaje registrado hacia el pasado. En los momentos de remembranza, no olvides ofrecer tu reverente Visitar."
  },
  Activity_59855_ActivityName = {
    Text = "Ofrenda Conmemorativa de la Travesía IV"
  },
  Activity_59855_ActivityPlot = {
    Text = "Un recuerdo sellado y archivado, un viaje registrado hacia el pasado. En los momentos de remembranza, no olvides ofrecer tu reverente Visitar."
  },
  Activity_59856_ActivityName = {
    Text = "Paquete de Crecimiento Supervalue (Abandonado)"
  },
  Activity_59856_ActivityPlot = {
    Text = [[
Tras la compra, "Murphy" puede crecer hasta
<BlueQuality:Nv50>, <BlueQuality:Todas las habilidades Nv4>]]
  },
  Activity_59857_ActivityName = {
    Text = "Paquete de Crecimiento Supervalue (Abandonado)"
  },
  Activity_59857_ActivityPlot = {
    Text = [[
Tras la compra, "Ryker" puede crecer hasta
<BlueQuality:Nv50>, <BlueQuality:Todas las habilidades Nv4>]]
  },
  Activity_59858_ActivityName = {
    Text = "Ofrenda Conmemorativa de la Travesía II"
  },
  Activity_59858_ActivityPlot = {
    Text = "Un recuerdo sellado y archivado, un viaje registrado hacia el pasado. En los momentos de remembranza, no olvides ofrecer tu reverente Visitar."
  },
  Activity_59859_ActivityName = {
    Text = "Paquete de Crecimiento Supervalue (Abandonado)"
  },
  Activity_59859_ActivityPlot = {
    Text = [[
Tras la compra, "Sorel" puede crecer hasta
<BlueQuality:Nv50>, <BlueQuality:Todas las habilidades Nv4>]]
  },
  Activity_59860_ActivityName = {
    Text = "Paquete de Crecimiento Supervalue (Abandonado)"
  },
  Activity_59860_ActivityPlot = {
    Text = [[
Tras la compra, "Horla" puede crecer hasta
<BlueQuality:Nv50>, <BlueQuality:Todas las habilidades Nv4>]]
  },
  Activity_59861_ActivityName = {
    Text = "Paquete de Crecimiento Supervalue (Abandonado)"
  },
  Activity_59861_ActivityPlot = {
    Text = [[
Tras la compra, "Salvador" puede crecer hasta
<BlueQuality:Nv50>, <BlueQuality:Todas las habilidades Nv4>]]
  },
  Activity_59862_ActivityName = {
    Text = "Paquete de Crecimiento Supervalue (Abandonado)"
  },
  Activity_59862_ActivityPlot = {
    Text = [[
Tras la compra, "Tavi" puede crecer hasta
<BlueQuality:Nv50>, <BlueQuality:Todas las habilidades Nv4>]]
  },
  Activity_59863_ActivityName = {
    Text = "Paquete de Crecimiento Supervalue (Abandonado)"
  },
  Activity_59863_ActivityPlot = {
    Text = [[
Tras la compra, "Lily" puede crecer hasta
<BlueQuality:Nv50>, <BlueQuality:Todas las habilidades Nv4>]]
  },
  Activity_59864_ActivityName = {
    Text = "Paquete de Crecimiento Supervalue (Abandonado)"
  },
  Activity_59864_ActivityPlot = {
    Text = [[
Tras la compra, "24" puede crecer hasta
<BlueQuality:Nv50>, <BlueQuality:Todas las habilidades Nv4>]]
  },
  Activity_59865_ActivityName = {
    Text = "Paquete de Crecimiento Supervalue (Abandonado)"
  },
  Activity_59865_ActivityPlot = {
    Text = "Después de la compra, \"Fusión · Dor\" puede crecer hasta\n<BlueQuality:Nv50>, <BlueQuality:Todas las habilidades Nv4>"
  },
  Activity_61156_ActivityName = {
    Text = "Fin del viaje"
  },
  Activity_61156_ActivityTips = {
    Text = "Reglas del evento:\n1. Completa tareas para reclamar recompensas en Fin del viaje\n2. Fin del viaje permanece accesible de forma permanente\n3. Desbloquea el Archivo Premium para obtener recompensas adicionales al completar tareas\nNota: El Archivo Premium activado solo tiene efecto en este evento de Crónicas."
  },
  Activity_61369_ActivityName = {
    Text = "Progresión Rítmica"
  },
  Activity_61369_ActivityPlot = {
    Text = "¡Los Guardianes pueden elegir una de las siguientes Ruedas del destino limitadas para Despertar gratis!"
  },
  Activity_61369_ActivityTips = {
    Text = "<Title:Descripción>\nEn el misterioso Estanque Negro, donde nubes de intriga se arremolinan, la Rueda del destino gira una y otra vez. Guiadas por la música de Hameln, incontables melodías se armonizan en la Rueda de tu viaje. Que su ayuda te acompañe hasta la nota final de la sinfonía conclusiva.\n\n<Title:Reglas del evento>\nDurante el evento, inicia sesión un día para seleccionar y despertar una de las siguientes 12 Ruedas limitadas, incluyendo: Himno al Dios–Rey, Reliquia Preciada, En Nombre de la Rosa, Transgresión del Sufrimiento, Nacimiento Secreto, Edicto de la Reina, Tablilla Sagrada, Restitución de la forma alterada, El Poder de la Devoción, El Último Verso, Amparo Misericordioso y Hora de la Fortuna."
  },
  Activity_61369_BannerText = {
    Text = "Reclama una Rueda del destino limitada gratis"
  },
  Activity_61370_ActivityName = {
    Text = "Corazón de Plata Pura"
  },
  Activity_61370_ActivityPlot = {
    Text = "¡Inicia sesión diariamente para reclamar la Rueda del destino SSR conmemorativa de edición limitada \"Corazón de Plata Pura\", hasta 16 en total!"
  },
  Activity_61370_ActivityTips = {
    Text = "<Title:Introducción>\nSin importar cómo el mundo pueda ponerse patas arriba, mientras todos guarden su corazón de plata pura original, la historia inevitablemente volverá a repetirse, y una nueva vida renacerá sobre la tierra desolada.\n\n<Title:Reglas del evento>\nDurante el evento, los Guardianes pueden iniciar sesión diariamente para reclamar la Rueda del destino SSR de edición limitada \"Corazón de Plata Pura\", con un total de 16 reclamaciones.\nLas recompensas se desbloquearán en orden según los inicios de sesión acumulados de los Guardianes, y las recompensas diarias de inicio de sesión se actualizarán a las 9 AM (GMT+8)"
  },
  Activity_61370_BannerText = {
    Text = "Rueda del destino SSR limitada gratis"
  },
  Activity_61371_ActivityName = {
    Text = "Deseo de Seis Alas Desplegadas"
  },
  Activity_61371_ActivityPlot = {
    Text = "En medio de la agitación del Estanque Negro, la Plata de infinitas Dimensiones se dispersó por sus orillas a través de grietas dimensionales. Tawil las recogió cuidadosamente y las colocó en un rincón del Estanque Negro. Aunque esta Plata no puede detener la Propagación de la Disolución, los sentimientos y emociones que guardan en su interior brillarán con esplendor por siempre."
  },
  Activity_61371_ActivityTips = {
    Text = "<Title:Descripción>\nEn medio de la agitación del Estanque Negro, la Plata dispersa a través de grietas dimensionales desde infinitas Dimensiones yace junto al borde del Estanque Negro. Tawil las recoge cuidadosamente y las coloca en un rincón del Estanque Negro. Aunque esta Plata no puede detener la Propagación de la Disolución, los recuerdos y sentimientos que albergan siempre brillarán con esplendor.\n\n<Title:Reglas del evento>\nDurante el evento, los Guardianes pueden iniciar sesión diariamente para recibir 1000 de Plata durante la actividad, con un máximo de 6 reclamaciones.\n¡En el 7.º día acumulado de inicio de sesión, los Guardianes pueden reclamar directamente al Cuerpo Despertado limitado \"Tavi\"!\nLas recompensas se desbloquearán secuencialmente según los inicios de sesión diarios acumulados de los Guardianes, y las recompensas diarias de inicio de sesión se actualizarán a las 9 AM (GMT+8)."
  },
  Activity_61371_BannerText = {
    Text = "Inicia sesión para reclamar toneladas de Plata"
  },
  Activity_61482_ActivityName = {
    Text = "Regalo Conmemorativo de Ascenso V"
  },
  Activity_61482_ActivityPlot = {
    Text = "El camino se extiende largo, envuelto en la oscuridad de la Disolución.\nLa luz de la Llave de plata nos guiará a todos."
  },
  Activity_61483_ActivityName = {
    Text = "Regalo Conmemorativo de Ascenso IV"
  },
  Activity_61483_ActivityPlot = {
    Text = "El camino se extiende largo, envuelto en la oscuridad de la Disolución.\nLa luz de la Llave de plata nos guiará a todos."
  },
  Activity_61484_ActivityName = {
    Text = "Regalo Conmemorativo de Ascenso VII"
  },
  Activity_61484_ActivityPlot = {
    Text = "El camino se extiende largo, envuelto en la oscuridad de la Disolución.\nLa luz de la Llave de plata nos guiará a todos."
  },
  Activity_61485_ActivityName = {
    Text = "Regalo Conmemorativo de Ascenso VI"
  },
  Activity_61485_ActivityPlot = {
    Text = "El camino se extiende largo, envuelto en la oscuridad de la Disolución.\nLa luz de la Llave de plata nos guiará a todos."
  },
  Activity_61486_ActivityName = {
    Text = "Regalo Conmemorativo de Ascenso I"
  },
  Activity_61486_ActivityPlot = {
    Text = "El camino se extiende largo, envuelto en la oscuridad de la Disolución.\nLa luz de la Llave de plata nos guiará a todos."
  },
  Activity_61487_ActivityName = {
    Text = "Regalo Conmemorativo de Ascenso III"
  },
  Activity_61487_ActivityPlot = {
    Text = "El camino se extiende largo, envuelto en la oscuridad de la Disolución.\nLa luz de la Llave de plata nos guiará a todos."
  },
  Activity_61488_ActivityName = {
    Text = "Regalo Conmemorativo de Ascenso II"
  },
  Activity_61488_ActivityPlot = {
    Text = "El camino se extiende largo, envuelto en la oscuridad de la Disolución.\nLa luz de la Llave de plata nos guiará a todos."
  },
  Activity_61489_ActivityName = {
    Text = "Regalo Conmemorativo de Ascenso VIII"
  },
  Activity_61489_ActivityPlot = {
    Text = "El camino se extiende largo, envuelto en la oscuridad de la Disolución.\nLa luz de la Llave de plata nos guiará a todos."
  },
  Activity_61517_ActivityName = {
    Text = "Caja de Suministros de Investigación"
  },
  Activity_61517_ActivityPlot = {
    Text = "Investigación de suministros proporcionados por la Oficina Administrativa de Misaq. Refinados por Alistair a partir de los restos flotantes del Estanque Negro."
  },
  Activity_61546_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_61546_ActivityPlot = {
    Text = [[
Tras la compra, "Tulu" puede activar
<BlueQuality:Desarrollo de la personalidad +4, desbloquear Furia explosiva sobrecargada>]]
  },
  Activity_61547_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_61547_ActivityPlot = {
    Text = "Tras la compra, \"Horla\" podrá activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61548_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_61548_ActivityPlot = {
    Text = "Tras la compra, \"Faros\" puede activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61549_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_61549_ActivityPlot = {
    Text = [[
Tras la compra, "Alva" puede activar
<BlueQuality:Desarrollo de la personalidad +4, Desbloquear Furia explosiva sobrecargada>]]
  },
  Activity_61550_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_61550_ActivityPlot = {
    Text = [[
Tras la compra, "Jenkin" puede activar
<BlueQuality:Desarrollo de la personalidad +4, desbloquear Furia explosiva sobrecargada>]]
  },
  Activity_61551_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_61551_ActivityPlot = {
    Text = [[
Tras la compra, "Pandia" puede activar
<BlueQuality:Desarrollo de la personalidad +4, Desbloquear Furia explosiva sobrecargada>]]
  },
  Activity_61552_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_61552_ActivityPlot = {
    Text = "Tras la compra, \"Celeste\" puede activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61553_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_61553_ActivityPlot = {
    Text = "Tras la compra, \"24\" podrá activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61554_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_61554_ActivityPlot = {
    Text = "Tras la compra, \"Faint\" puede activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61555_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_61555_ActivityPlot = {
    Text = [[
Tras la compra, "Tinct" puede activar
<BlueQuality:Desarrollo de la personalidad +4, desbloquear Furia explosiva sobrecargada>]]
  },
  Activity_61556_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_61556_ActivityPlot = {
    Text = "Tras la compra, \"Casiah\" podrá activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61557_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_61557_ActivityPlot = {
    Text = "Tras la compra, \"Salvador\" podrá activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61558_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_61558_ActivityPlot = {
    Text = [[
Tras la compra, "Salvador" puede activar
<BlueQuality:Desarrollo de la personalidad +4, desbloquear Furia explosiva sobrecargada>]]
  },
  Activity_61559_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_61559_ActivityPlot = {
    Text = "Tras la compra, \"Thais\" podrá activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61560_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_61560_ActivityPlot = {
    Text = [[
Tras la compra, "Lily" puede activar
<BlueQuality:Desarrollo de la personalidad +4>, desbloqueando Furia explosiva sobrecargada]]
  },
  Activity_61561_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_61561_ActivityPlot = {
    Text = "Tras la compra, \"Goliath\" puede activar <BlueQuality:Despertar Espiritual> 3"
  },
  Activity_61562_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_61562_ActivityPlot = {
    Text = "Tras la compra, \"Lily\" podrá activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61563_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_61563_ActivityPlot = {
    Text = "Tras la compra, \"Sanga\" puede activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61564_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_61564_ActivityPlot = {
    Text = "Tras la compra, \"Daffodil\" podrá activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61565_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_61565_ActivityPlot = {
    Text = [[
Tras la compra, "Nautila" puede activar
<BlueQuality:Desarrollo de la personalidad +4, Desbloquear Furia explosiva sobrecargada>]]
  },
  Activity_61566_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_61566_ActivityPlot = {
    Text = "Tras la compra, \"Karen\" puede activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61567_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_61567_ActivityPlot = {
    Text = "Tras la compra, \"Alva\" puede activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61568_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_61568_ActivityPlot = {
    Text = "Tras la compra, \"Leigh\" puede activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61569_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_61569_ActivityPlot = {
    Text = "Tras la compra, \"Tulu\" podrá activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61570_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_61570_ActivityPlot = {
    Text = "Tras la compra, \"Caecus\" puede activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61571_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_61571_ActivityPlot = {
    Text = [[
Tras la compra, "Winkle" puede activar
<BlueQuality:Desarrollo de la personalidad +4, desbloquear Furia explosiva sobrecargada>]]
  },
  Activity_61572_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_61572_ActivityPlot = {
    Text = [[
Tras la compra, "Wanda" puede activar
<BlueQuality:Desarrollo de la personalidad +4, desbloquear Furia explosiva sobrecargada>]]
  },
  Activity_61573_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_61573_ActivityPlot = {
    Text = [[
Tras la compra, "Goliath" puede activar
<BlueQuality:Desarrollo de la personalidad +4, Desbloquear Furia explosiva sobrecargada>]]
  },
  Activity_61574_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_61574_ActivityPlot = {
    Text = "Tras la compra, \"Ryker\" podrá activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61575_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_61575_ActivityPlot = {
    Text = "Tras la compra, \"Nymphaea\" puede activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61576_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_61576_ActivityPlot = {
    Text = [[
Tras la compra, "Caecus" puede activar
<BlueQuality:Desarrollo de la personalidad +4>, desbloqueando Furia explosiva sobrecargada]]
  },
  Activity_61577_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_61577_ActivityPlot = {
    Text = "Tras la compra, \"Miryam\" podrá activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61578_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_61578_ActivityPlot = {
    Text = [[
Tras la compra, "Ryker" puede activar
<BlueQuality:Desarrollo de la personalidad +4, desbloquear Furia explosiva sobrecargada>]]
  },
  Activity_61579_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_61579_ActivityPlot = {
    Text = [[
Tras la compra, "Sanga" puede activar
<BlueQuality:Desarrollo de la personalidad +4, Desbloquear Furia explosiva sobrecargada>]]
  },
  Activity_61580_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_61580_ActivityPlot = {
    Text = "Tras la compra, \"Tinct\" podrá activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61581_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_61581_ActivityPlot = {
    Text = [[
Tras la compra, "Leigh" puede activar
<BlueQuality:Desarrollo de la personalidad +4, Desbloquear Furia explosiva sobrecargada>]]
  },
  Activity_61582_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_61582_ActivityPlot = {
    Text = "Tras la compra, \"Liz\" podrá activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61583_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_61583_ActivityPlot = {
    Text = [[
Tras la compra, "Shiro" puede activar
<BlueQuality:Desarrollo de la personalidad +4, Desbloquear Furia explosiva sobrecargada>]]
  },
  Activity_61584_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_61584_ActivityPlot = {
    Text = [[
Tras la compra, "Casiah" puede activar
<BlueQuality:Desarrollo de la personalidad +4, desbloqueando Furia explosiva sobrecargada>]]
  },
  Activity_61585_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_61585_ActivityPlot = {
    Text = [[
Tras la compra, "Faros" puede activar
<BlueQuality:Desarrollo de la personalidad +4, Desbloquear Furia explosiva sobrecargada>]]
  },
  Activity_61586_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_61586_ActivityPlot = {
    Text = [[
Tras la compra, "Agrippa" puede activar
<BlueQuality:Desarrollo de la personalidad +4, Desbloquear Furia explosiva sobrecargada>]]
  },
  Activity_61587_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_61587_ActivityPlot = {
    Text = "Tras la compra, \"Nautila\" puede activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61588_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_61588_ActivityPlot = {
    Text = [[
Tras la compra, "Daffodil" puede activar
<BlueQuality:Desarrollo de la personalidad +4, desbloquear Furia explosiva sobrecargada>]]
  },
  Activity_61589_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_61589_ActivityPlot = {
    Text = "Tras la compra, \"Hameln\" podrá activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61590_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_61590_ActivityPlot = {
    Text = [[
Tras la compra, "Liz" puede activar
<BlueQuality:Desarrollo de la personalidad +4, desbloqueando Furia explosiva sobrecargada>]]
  },
  Activity_61591_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_61591_ActivityPlot = {
    Text = [[
Tras la compra, "Miryam" puede activar
<BlueQuality:Desarrollo de la personalidad +4>, desbloqueando Furia explosiva sobrecargada]]
  },
  Activity_61592_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_61592_ActivityPlot = {
    Text = "Tras la compra, \"Wanda\" podrá activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61593_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_61593_ActivityPlot = {
    Text = [[
Tras la compra, "Karen" puede activar
<BlueQuality:Desarrollo de la personalidad +4, Desbloquear Furia explosiva sobrecargada>]]
  },
  Activity_61594_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_61594_ActivityPlot = {
    Text = "Tras la compra, \"Uvhash\" puede activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61595_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_61595_ActivityPlot = {
    Text = [[
Tras la compra, "Thais" puede activar
<BlueQuality:Desarrollo de la personalidad +4, desbloquear Furia explosiva sobrecargada>]]
  },
  Activity_61596_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_61596_ActivityPlot = {
    Text = [[
Tras la compra, "Uvhash" puede activar
<BlueQuality:Desarrollo de la personalidad +4, Desbloquear Furia explosiva sobrecargada>]]
  },
  Activity_61597_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_61597_ActivityPlot = {
    Text = [[
Tras la compra, "Hameln" puede activar
<BlueQuality:Desarrollo de la personalidad +4, desbloquear Furia explosiva sobrecargada>]]
  },
  Activity_61598_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_61598_ActivityPlot = {
    Text = "Tras la compra, \"Murphy\" podrá activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61599_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_61599_ActivityPlot = {
    Text = "Tras la compra, \"Sorel\" podrá activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61600_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_61600_ActivityPlot = {
    Text = [[
Tras la compra, "Sorel" puede activar
<BlueQuality:Desarrollo de la personalidad +4, desbloquear Furia explosiva sobrecargada>]]
  },
  Activity_61601_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_61601_ActivityPlot = {
    Text = "Tras la compra, \"Shiro\" puede activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61602_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_61602_ActivityPlot = {
    Text = [[
Tras la compra, "Horla" puede activar
<BlueQuality:Desarrollo de la personalidad +4, desbloquear Furia explosiva sobrecargada>]]
  },
  Activity_61603_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_61603_ActivityPlot = {
    Text = "Tras la compra, \"Tawil\" podrá activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61604_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_61604_ActivityPlot = {
    Text = [[
Tras la compra, ""24"" puede activar
<BlueQuality:Desarrollo de la personalidad +4, desbloquear Furia explosiva sobrecargada>]]
  },
  Activity_61605_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_61605_ActivityPlot = {
    Text = "Tras la compra, \"Agrippa\" puede activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61606_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_61606_ActivityPlot = {
    Text = "Tras la compra, \"Pandia\" puede activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61607_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_61607_ActivityPlot = {
    Text = [[
Tras la compra, "Helot: Catena" puede activar
<BlueQuality:Desarrollo de la personalidad +4, desbloquear Furia explosiva sobrecargada>]]
  },
  Activity_61608_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_61608_ActivityPlot = {
    Text = "Tras la compra, \"Jenkin\" podrá activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61609_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_61609_ActivityPlot = {
    Text = [[
Tras la compra, "Nymphaea" puede activar
<BlueQuality:Desarrollo de la personalidad +4, Desbloquear Furia explosiva sobrecargada>]]
  },
  Activity_61610_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_61610_ActivityPlot = {
    Text = "Tras la compra, \"Winkle\" podrá activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61611_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_61611_ActivityPlot = {
    Text = [[
Tras la compra, "Faint" puede activar
<BlueQuality:Desarrollo de la personalidad +4, desbloqueando Furia explosiva sobrecargada>]]
  },
  Activity_61612_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_61612_ActivityPlot = {
    Text = [[
Tras la compra, "Murphy" puede activar
<BlueQuality:Desarrollo de la personalidad +4, desbloquear Furia explosiva sobrecargada>]]
  },
  Activity_61613_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_61613_ActivityPlot = {
    Text = [[
Tras la compra, "Tavi" puede activar
<BlueQuality:Desarrollo de la personalidad +4, Desbloquear Furia explosiva sobrecargada>]]
  },
  Activity_61614_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_61614_ActivityPlot = {
    Text = "Tras la compra, \"Helot: Catena\" podrá activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_61615_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_61615_ActivityPlot = {
    Text = [[
Tras la compra, "Celeste" puede activar:
<BlueQuality:Desarrollo de la personalidad +4, Desbloquear Furia explosiva sobrecargada>]]
  },
  Activity_65387_ActivityName = {
    Text = "Disculpa del gato de la escuela"
  },
  Activity_65387_ActivityPlot = {
    Text = "Debido a recientes vulnerabilidades en las medidas de protección de la escuela, <Del:\"Texto temporal, Punto Rojo\"> los incidentes de Acoso de Fusión en el campus han ido en aumento, causando grandes inconvenientes a los estudiantes. Por ello, la administración escolar ha establecido múltiples puntos de suministro para distribuir materiales como compensación. (Dada la responsabilidad por la negligencia en la gestión de instalaciones, todos los materiales de suministro esta vez serán transportados íntegramente por el Gato de la escuela.)"
  },
  Activity_65387_ActivityTips = {
    Text = "<Title:Descripción>\nRecientemente, debido a fallos en las medidas de protección de la escuela, ha habido un número creciente de <Del>\"texto temporal, punto rojo\"> incidentes de Fusión perturbando el campus, causando grandes inconvenientes a los estudiantes. Por ello, la administración escolar ha establecido múltiples puntos de suministro para distribuir inventario como compensación. (Debido a la responsabilidad por errores en la gestión de instalaciones, la distribución de materiales será gestionada íntegramente por el gato de la escuela.)\n\n<Title:Reglas del evento>\nDurante el evento, los Guardianes pueden iniciar sesión diariamente para reclamar 500 de Plata de \"Disculpa del gato de la escuela\", con un máximo de 5 reclamaciones.\nLas recompensas se desbloquearán secuencialmente según los inicios de sesión diarios acumulados de los Guardianes, y las recompensas diarias de inicio de sesión se actualizarán a las 9 AM (GMT+8)."
  },
  Activity_65387_BannerText = {
    Text = "Inicia sesión para reclamar Plata"
  },
  Activity_65502_ActivityName = {
    Text = "Progresión Rítmica: Dueto"
  },
  Activity_65502_ActivityPlot = {
    Text = "¡Los Guardianes pueden elegir una de las siguientes Ruedas del destino limitadas para Despertar gratis!"
  },
  Activity_65502_ActivityTips = {
    Text = "<Title:Descripción>\nEn el misterioso Estanque Negro, donde nubes de intriga se arremolinan, la Rueda del destino gira una y otra vez. Guiadas por la música de Hameln, incontables melodías se armonizan en la Rueda de tu viaje. Que su ayuda te acompañe hasta la nota final de la sinfonía conclusiva.\n\n<Title:Reglas del evento>\nDurante el evento, inicia sesión un día para seleccionar y despertar una de las siguientes 12 Ruedas limitadas, incluyendo: Himno al Dios–Rey, Reliquia Preciada, En Nombre de la Rosa, Transgresión del Sufrimiento, Nacimiento Secreto, Edicto de la Reina, Tablilla Sagrada, Restitución de la forma alterada, El Poder de la Devoción, El Último Verso, Amparo Misericordioso y Hora de la Fortuna."
  },
  Activity_65502_BannerText = {
    Text = "Reclama una Rueda del destino limitada gratis"
  },
  Activity_65521_ActivityName = {
    Text = "Caja de Suministros de Investigación"
  },
  Activity_65521_ActivityPlot = {
    Text = "Investigación de suministros proporcionados por la Oficina Administrativa de Misaq. Refinados por Alistair a partir de los restos flotantes del Estanque Negro."
  },
  Activity_65949_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65949_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65950_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65950_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65951_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65951_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65952_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65952_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65953_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65953_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65954_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65954_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65955_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65955_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65956_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65956_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65957_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65957_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65958_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65958_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65959_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65959_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65960_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65960_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65961_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65961_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65962_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65962_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65963_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65963_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65964_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65964_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65965_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65965_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65966_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65966_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65967_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65967_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65968_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65968_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65969_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65969_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65970_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65970_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65971_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65971_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65972_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65972_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65973_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65973_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65974_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65974_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65975_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65975_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65976_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65976_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65977_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65977_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65978_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65978_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65979_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65979_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65980_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65980_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65981_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65981_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65982_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65982_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65983_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65983_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65984_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65984_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65985_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65985_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65986_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65986_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65987_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65987_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65988_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65988_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65989_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65989_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65990_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65990_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65991_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65991_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65992_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65992_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65993_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65993_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65994_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65994_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65995_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65995_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65996_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65996_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65997_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65997_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65998_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65998_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_65999_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_65999_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_66000_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_66000_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_66001_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_66001_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_66002_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_66002_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_66003_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_66003_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_66004_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_66004_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_66005_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_66005_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_66006_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_66006_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_66007_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_66007_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_66008_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_66008_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_66009_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_66009_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_66010_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_66010_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_66011_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_66011_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_66012_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_66012_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_66013_ActivityName = {
    Text = "Regalo de la Academia"
  },
  Activity_66013_ActivityTips = {
    Text = "Reglas del Evento:\n1. Los Guardián pueden reclamar recompensas de inicio de sesión diario en \"Regalo de la Academia\" después de iniciar sesión cada día.\n2. Las recompensas se desbloquearán secuencialmente según los días acumulados de inicio de sesión del Guardián. Las recompensas de inicio de sesión diario se actualizarán a las 9:00 (GMT+8)."
  },
  Activity_66375_ActivityName = {
    Text = "Batalla Final: Sombra Primordial"
  },
  Activity_66375_ActivityPlot = {
    Text = "Su mirada recorrió innumerables Dimensiones, y devolviendo la mirada había innumerables siluetas plateadas. \nSon pequeñas, Frágiles. Luchan por recordar, hasta que la muerte las reclama."
  },
  Activity_66375_ActivityStageEndContent = {
    Text = "Evento completado, continúa investigando"
  },
  Activity_66375_ActivityTips = {
    Text = "<Title: Confrontación contra lo Primordial>\n·\"Confrontación contra lo Primordial\" contiene 7 etapas que no se pueden recrear, desafíos directos contra las Visiones Primordiales; las 3 primeras se abren el primer día del evento y una cada 3 días posteriores.\n·Cada vez que superes a una Visión Primordial correspondiente, obtendrás su recompensa.\n·Cada tipo de Visión Primordial tiene muchas copias. Cada vez que cualquier Guardián venza a una de ellas, la \"Cantidad residual mundial\" de ese tipo de Visión Primordial disminuirá en 1. Cuando todas las copias de un tipo de Visión Primordial sean eliminadas, la etapa correspondiente se cerrará y no podrá ser desafiada nuevamente.\n·Todas las etapas están influenciadas por la \"Marea Negra de la Catástrofe Final\", pero cada etapa proporciona una reliquia diferente de \"Núcleo de Plata Pura\", que te brindará poderosos aumentos. Además, cada etapa también ofrece la reliquia \"Ojo de la Omnicencia\", que otorgará a Tavy 120 de locura al inicio de la batalla, aumentando en 50% todo el daño causado por Tavy, escudos y efectos de recuperación de vida.\n·Se debe seleccionar ayuda en todas las etapas. Durante todo el evento, cada Guardián que esté mutuamente interesado solo puede brindarte ayuda una vez. Debido al uso de ayuda, la recompensa real de afinidad aumentará un 50% sobre la base de la recompensa original.\n·El Guardián debe completar al menos la Operación de Investigación 2-9 para participar en este evento.\n\n<Title:Operación de Investigación: Epílogo>\n·Los cuerpos principales de cada tipo de Visión Primordial aún deben ser derrotados por ti mismo en las operaciones de investigación 9-5 a 9-11. Estas etapas especiales no tienen logros, no tienen estrellas, no cuentan con la ayuda de la reliquia \"Ojo de la Omnicencia\", tampoco se puede utilizar ayuda, y además son más difíciles.\n·Las etapas posteriores de \"Operación de Investigación: Epílogo\" se desbloquearán una vez finalizado el evento \"Confrontación contra lo Primordial\". Después de eliminar conjuntamente con otros Guardiánes todas las copias de cada tipo de Visión Primordial, podrás desbloquear anticipadamente las etapas correspondientes en las operaciones de investigación 9-5 a 9-11.\n\n."
  },
  Activity_66375_BannerText = {
    Text = "¡Evento por tiempo limitado ya disponible!"
  },
  Activity_66908_ActivityName = {
    Text = "Aliento de la Fertilidad"
  },
  Activity_66908_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"Aliento de Fertilidad\", los Guardianes pueden usar equipos predefinidos del sistema que contienen a Thais para experimentar los niveles designados un número ilimitado de veces.\nAl jugar los niveles del evento, no se pueden realizar ajustes en los Cuerpos Despertados de la Formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito un desafío de nivel por primera vez, puedes reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_67077_ActivityName = {
    Text = "Ofrenda Conmemorativa de la Travesía IX"
  },
  Activity_67077_ActivityPlot = {
    Text = "Un recuerdo sellado y archivado, un viaje registrado hacia el pasado. En los momentos de remembranza, no olvides ofrecer tu reverente Visitar."
  },
  Activity_67718_ActivityName = {
    Text = "Antes de que la primavera se marchite—Remake"
  },
  Activity_67718_ActivityPlot = {
    Text = "Las risas de las jóvenes resuenan, reverberando en el jardín donde el fuego aún no ha comenzado a arder.\nDetente para admirar ese hermoso pasado, amigo mío.\nEscucha la primavera que no ha marchitado, narrando suavemente historias del pasado"
  },
  Activity_67718_ActivityStageEndContent = {
    Text = "Evento finalizado, solo disponible \"Invernadero de Colette\""
  },
  Activity_67718_ActivityTips = {
    Text = "<Title:Introducción de la actividad>\n1,Durante la actividad, los Guardianes pueden recolectar tres tipos de \"poesía\" a través de los modos de juego por tiempo limitado \"Jardín de recuerdos\", \"Beso de la musa\" y \"Recompensas de Logros\". La \"poesía\" puede intercambiarse en \"La casa de flores de Colette\" para obtener recompensas de objetos, incluyendo la Rueda del destino SR de edición limitada \"Flores y Poemas del Pasado\", \"Núcleo Puro\", \"Núcleo de Lumen\", \"Fragmentos de Piedra Sabia\", \"Cristal de Mimesis\", entre otros.\n2,Durante la actividad, \"Registro de la fuerza especial: Morada de la Rosa\" estará disponible de forma gratuita.\n\n<Title:Período de la actividad>\n1,Del 10 de agosto 9:00 al 7 de septiembre 9:00 (GMT+8), se puede participar en todos los contenidos de la actividad.\n2,Del 7 de septiembre 9:00 al 14 de septiembre 9:00 (GMT+8), solo se conservan \"La casa de flores de Colette\" y las \"Recompensas de Logros\"; el resto del contenido ha Terminado y no se puede participar.\n\n<Title: Jardín de recuerdos>\n1,\"Jardín de recuerdos\" contiene 5 niveles, y se abre automáticamente 1 nivel cada 2 días.\n2,Cada desafío consumirá \"Morfina\" × 120; si el desafío tiene éxito, se obtendrán las monedas de actividad \"poesía melancólica\", \"Poema de Lamento\" y \"Poema alegre\".\n3,Después de pasar un nivel, se desbloquea la función \"Repetir\" de ese nivel. Nota: al usar la función \"Repetir\", no se puede obtener Tasa de sincronización.\n4,Puedes usar la Asistencia en batalla de la asociación de exalumnos y la \"Resonancia: Elegía del jardín\" para ayudarte a pasar los niveles más fácilmente.\n5,Al día siguiente del desbloqueo del nivel, se desbloquea la dificultad Locura de ese nivel. Completar el primer desafío en dificultad Locura otorgará generosas recompensas de monedas de actividad.\n6,Nota: el desafío en dificultad Locura no consume Morfina, no se puede Repetir, y tras el primer éxito, los desafíos repetidos no otorgarán más monedas de actividad.\n\n<Title: Bonificación de poesía>\n1,Si los Guardianes poseen ciertos Cuerpos Despertados o Ruedas del destino (no es necesario que estén en el equipo activo), pueden obtener bonificaciones adicionales de caída en las recompensas de misiones del nivel \"Jardín de recuerdos\" para \"poesía melancólica\", \"Poema de Lamento\" y \"Poema alegre\" (incluyendo Repetir). Las bonificaciones específicas son las siguientes:\n·Cuerpo Despertado \"Horla\": Despertar Espiritual 0/1/2/3 o más, bonificación 20%/30%/40%/50%\n·Rueda del destino SSR \"El Último Verso\": Posición superpuesta 0/1/2/3 o más, bonificación 20%/30%/40%/50%\n·Rueda del destino SR \"Flores y Poemas del Pasado\": Posición superpuesta 0/1/2/3 o más, bonificación 20%/30%/40%/50%\n2,La \"Bonificación de poesía\" de diferentes Cuerpos Despertados o Ruedas del destino se acumula de forma sumada.\n3,En particular, las recompensas del primer desafío superado en dificultad Locura no se verán afectadas por la \"Bonificación de poesía\".\n\n<Title:Resonancia: Elegía del jardín>\n1,Los Guardianes pueden obtener \"Corazón de cenizas\" completando los logros de la actividad.\n2,Consumiendo \"Corazón de cenizas\", se activa la \"Resonancia: Elegía del jardín\", lo que otorga las siguientes bonificaciones:\n(1) Hace que los Guardianes sean más fuertes en el modo de juego \"Jardín de recuerdos\", facilitando los desafíos.\n(2) Aumenta las monedas de actividad obtenidas al completar los desafíos de \"Jardín de recuerdos\".\n(3) Activa el modo de juego \"Beso de la musa\".\n\n<Title: Beso de la musa>\n·Después de activar la Resonancia \"Todo crece\", se obtienen automáticamente \"poesía melancólica\" × 60 por hora, con un máximo de almacenamiento de 25 horas.\n·Después de activar la Resonancia \"Intercambiar poemas por flores\", \"Beso de la musa\" puede obtener adicionalmente \"Poema de Lamento\" × 60 por hora.\n\n<Title: La casa de flores de Colette>\n1,\"La casa de flores de Colette\" tiene tres jardines de flores, con los siguientes horarios de apertura:\n·\"Jardín de iris\": abre el 10 de agosto a las 9:00.\n·\"Jardín de campanillas\": abre el 12 de agosto a las 9:00.\n·\"Jardín de rosas\": abre el 14 de agosto a las 9:00.\n2,Cada intercambio consumirá \"poesía melancólica\"/\"Poema de Lamento\"/\"Poema alegre\" × 750, y se obtendrán aleatoriamente cinco recompensas de objetos del jardín.\n3,Las recompensas de objetos de cada jardín se dividen en \"Objeto especial\" y \"Objeto normal\". Al reiniciar, se puede restablecer la cantidad restante de recompensas de Objeto especial al límite máximo. Las reglas específicas son:\n(1) Primeros 2 reinicios: cuando no queden \"Objeto especial\", los Guardianes pueden elegir reiniciar; tras el reinicio, la cantidad restante de \"Objeto especial\" y \"Objeto normal\" se restablecerá al límite máximo. También pueden elegir continuar intercambiando; cuando tampoco queden \"Objeto normal\", será necesario reiniciar para continuar intercambiando.\n(2) A partir del 3.er reinicio: solo se puede reiniciar cuando no queden \"Objeto normal\"; el reinicio restablecerá la cantidad restante de \"Objeto normal\" al límite máximo, y los \"Objeto especial\" ya no se reiniciarán.\n4,Después del 14 de septiembre a las 9:00 (GMT+8), la \"poesía\" Restante no intercambiada será recuperada a razón de \"Rosa Dorada\" × 40 por cada unidad canjeada. Los Guardianes deben revisar su correo.\n\n<Title: Registro de la fuerza especial>\n1,Durante la actividad, \"Registro de la fuerza especial: Morada de la Rosa\" estará disponible de forma gratuita. Cada 2 días se lanzarán nuevos eventos. Al pasar \"Registro de la fuerza especial: Morada de la Rosa\" se pueden obtener recompensas como Núcleo de plata y la Rueda del destino SR de edición limitada \"Flores y Poemas del Pasado\" en las Recompensas de Logros. Las Recompensas de Logros solo están disponibles durante la actividad y no se podrán completar ni reclamar una vez finalizada.\n2,Después de que termine la actividad, el progreso de investigación de \"Registro de la fuerza especial: Morada de la Rosa\" se conservará. Si no se desbloqueó \"Registro de la fuerza especial: Morada de la Rosa\" durante la actividad, aún se puede desbloquear después de que termine consumiendo \"Punto de partida real\" × 7.\n3,Independientemente de si es durante la actividad o no, al pasar \"Registro de la fuerza especial: Morada de la Rosa\" se puede obtener \"Posse: El verso de la primavera\"."
  },
  Activity_67718_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_67719_ActivityName = {
    Text = "Actividad de desbloqueo con descuento del evento de Confesión"
  },
  Activity_67721_ActivityName = {
    Text = "Antes de que la primavera se marchite—Remake"
  },
  Activity_67721_ActivityPlot = {
    Text = "Las risas de las jóvenes resuenan, reverberando en el jardín donde el fuego aún no ha comenzado a arder.\nDetente para admirar ese hermoso pasado, amigo mío.\nEscucha la primavera que no ha marchitado, narrando suavemente historias del pasado"
  },
  Activity_67721_ActivityStageEndContent = {
    Text = "Evento finalizado, solo disponible \"Invernadero de Colette\""
  },
  Activity_67721_ActivityTips = {
    Text = "<Title:Descripción del evento>\n1. Durante el evento, los Guardianes podrán recolectar tres tipos de \"poemas\" a través de las actividades limitadas \"Jardín de recuerdos\", \"Besos de la Musa\" y \"Recompensas por Logros\". Estos \"poemas\" podrán ser intercambiados en \"La Florería de Colette\" para obtener recompensas, incluyendo la Rueda del destino SR exclusiva del evento \"Flores y Poemas del Pasado\", Núcleo Puro, Núcleo de Lumen, Fragmentos de Piedra Sabia, Cristal de Mimesis, y más.\n2. Durante el evento, el \"Registro de la fuerza especial: Morada de la Rosa\" estará disponible gratuitamente.\n\n<Title:Duración del evento>\n1. Del 25 de agosto a las 9:00 al 8 de septiembre a las 9:00 (GMT+8), todas las actividades del evento estarán disponibles.\n2. Del 8 de septiembre a las 9:00 al 15 de septiembre a las 9:00 (GMT+8), solo permanecerán disponibles \"La Florería de Colette\" y \"Recompensas por Logros\". El resto de actividades finalizarán y no podrán ser accedidas.\n\n<Title:Jardín de recuerdos>\n1. \"Jardín de recuerdos\" contiene 5 niveles, los cuales se abrirán automáticamente cada 2 días.\n2. Cada intento consumirá 120 puntos de neuropéptido. Al superar con éxito el nivel obtendrás la moneda del evento \"poesía melancólica\", \"Poema de Lamento\" y \"Poema alegre\".\n3. Al completar un nivel se desbloqueará su función de \"Repetición\". Nota: al utilizar la función de \"Repetición\", no se obtendrá tasa de sincronización.\n4. Puedes utilizar el apoyo de los Alumnis y activar la \"Resonancia: Elegía del jardín\" para ayudarte a pasar los niveles más fácilmente.\n\n<Title:Bonificación de Poemas>\n1. Si los Guardianes poseen ciertos Cuerpos Despertados o Ruedas del destino específicas (no es necesario tenerlos activos), obtendrán bonificaciones adicionales en la caída de \"poesía melancólica\", \"Poema de Lamento\" y \"Poema alegre\" obtenidos en las misiones de \"Jardín de recuerdos\" (incluyendo la repetición). Las bonificaciones específicas son las siguientes:\n Cuerpo Despertado \"Horla\": Despertar Espiritual 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%\n Rueda del destino SSR \"El Último Verso\": Posición superpuesta 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%\n Rueda del destino SR \"Flores y Poemas del Pasado\": Posición superpuesta 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%\n2. Las bonificaciones de \"Bonificación de Poemas\" de diferentes Cuerpos Despertados o Ruedas del destino se acumulan.\n3. Especialmente, las recompensas por primera vez en dificultad locura no se verán afectadas por la \"Bonificación de Poemas\".\n\n<Title:Resonancia: Elegía del jardín>\n1. Los Guardianes pueden obtener \"Corazón de cenizas\" completando logros del evento.\n2. Al consumir \"Corazón de cenizas\", podrás activar la \"Resonancia: Elegía del jardín\", lo que te otorgará los siguientes beneficios:\n(1) Hará que los Guardianes sean más fuertes durante la actividad \"Jardín de recuerdos\", facilitando el paso de niveles.\n(2) Aumentará la cantidad de moneda del evento obtenida tras completar los desafíos de \"Jardín de recuerdos\".\n(3) Activará la actividad \"Besos de la Musa\".\n\n<Title:Besos de la Musa>\n Tras activar la resonancia \"Crecimiento de Todas las Cosas\", obtendrás automáticamente 60 \"poesía melancólica\" por hora, con un máximo de almacenamiento de 25 horas.\n Tras activar la resonancia \"Intercambiar poemas por flores\", \"Besos de la Musa\" otorgará adicionalmente 60 \"Poema de Lamento\" por hora.\n\n<Title:La Florería de Colette>\n1. \"La Florería de Colette\" cuenta con tres jardines, los cuales se activarán según el siguiente cronograma:\n \"Jardín de los Lirios\": se activará el 25 de agosto a las 9:00.\n \"Jardín de las Campanillas\": se activará el 27 de agosto a las 9:00.\n \"Rosaleda\": se activará el 29 de agosto a las 9:00.\n2. Cada intercambio consumirá 750 \"poesía melancólica\"/\"Poema de Lamento\"/\"Poema alegre\", otorgando aleatoriamente uno de cinco objetos del jardín.\n3. Las recompensas de cada jardín se dividen en \"Objeto especial\" y \"Objeto normal\". Al reiniciar, se restaurará la cantidad restante de \"Objeto especial\" hasta el límite máximo. Las reglas específicas son las siguientes:\n(1) Primeras 2 veces de reinicio: cuando ya no quede \"Objeto especial\", los Guardianes podrán elegir reiniciar, lo que restaurará la cantidad restante de \"Objeto especial\" y \"Objeto normal\" hasta el límite máximo; también pueden continuar intercambiando, y cuando ya no quede \"Objeto normal\", deberán reiniciar para continuar intercambiando.\n(2) A partir de la tercera vez de reinicio: solo podrá reiniciarse cuando ya no quede \"Objeto normal\", el reinicio restaurará la cantidad restante de \"Objeto normal\" hasta el límite máximo, pero ya no restaurará los \"Objeto especial\".\n4. Tras las 9:00 del 15 de septiembre (GMT+8), los \"poemas\" restantes que no hayan sido intercambiados serán convertidos automáticamente a razón de \"Rosa Dorada*40\". Por favor preste atención a revisar su correo.\n\n<Title:Registro de la fuerza especial>\n1. Durante el evento, el \"Registro de la fuerza especial: Morada de la Rosa\" estará disponible gratuitamente. Se añadirán nuevos eventos cada 2 días. Al completar el \"Registro de la fuerza especial: Morada de la Rosa\" podrás obtener Núcleo de plata y la Rueda del destino SR exclusiva del evento \"Flores y Poemas del Pasado\" entre otras recompensas en las recompensas por logros. Las recompensas por logros estarán disponibles únicamente durante el evento, y no podrán completarse ni reclamarse tras su finalización.\n2. Tras finalizar el evento, se mantendrá el progreso en \"Registro de la fuerza especial: Morada de la Rosa\". Si no lo desbloqueaste durante el evento, aún podrás desbloquearlo tras su finalización consumiendo 7 \"Punto de partida real\".\n3. Independientemente de si estás durante el evento o no, tras completar \"Registro de la fuerza especial: Morada de la Rosa\" siempre obtendrás \"Posse: Ofrenda a los dioses de Primavera\"."
  },
  Activity_67721_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_67723_ActivityName = {
    Text = "Actividad de desbloqueo con descuento del evento de Confesión"
  },
  Activity_67725_ActivityName = {
    Text = "Actividad de Tasa de Sincronización Doble"
  },
  Activity_67726_ActivityName = {
    Text = "Pastor de Almas: Réplica"
  },
  Activity_67726_ActivityPlot = {
    Text = "Él sufrió por ustedes, cargó con sus calamidades.\nPor su carne y sangre, fueron sanados;\npor su vida, fueron perdonados"
  },
  Activity_67726_ActivityStageEndContent = {
    Text = "La actividad ha terminado, actualmente solo puedes participar en \"venta benéfica de la iglesia\""
  },
  Activity_67726_ActivityTips = {
    Text = "<Title:Descripción del evento>\n1. Durante el evento, los guardianes podrán recolectar la moneda de evento \"Cupones de venta\" a través de las actividades limitadas \"Camino del Santuario\", \"La bondad de los ciudadanos\" y \"Recompensas por logros\". Los \"Cupones de venta\" podrán intercambiarse por artículos aleatorios en el \"Mercado de venta del Santuario\", incluyendo la rueda de destino SR exclusiva del evento \"Persona en el espejo\", Núcleo inmaculado, Núcleo luminoso, etc.\n2. Durante el evento, el \"Registro especial: El color de la sangre\" estará disponible de forma gratuita. ¡Al completar los logros del evento también podrás obtener el avatar exclusivo del evento \"Con la llave de plata: Salvador\"!\n\n<Title:Duración del evento>\n1. Del 24 de marzo 09:00 al 7 de abril 09:00 (GMT+8), todas las actividades estarán disponibles.\n2. Del 7 de abril 09:00 al 14 de abril 09:00 (GMT+8), solo permanecerán disponibles el \"Mercado de venta del Santuario\" y las \"Recompensas por logros\", las demás actividades finalizarán y no podrán participarse.\n\n<Title:Camino del Santuario>\n1. \"Camino del Santuario\" contiene 5 etapas, se abrirá 1 etapa cada 2 días.\n2. Cada intento consumirá 120 puntos de neuropéptido, al superar con éxito obtendrás la moneda de evento \"Cupones de venta\".\n3. Al superar una etapa, se desbloqueará la función \"Repetición\" de dicha etapa. Ten en cuenta: al usar la función \"Repetición\", no obtendrás porcentaje de sincronización.\n4. Puedes usar el apoyo de Alumnis y la \"Resonancia: Cruce de Estrellas\" para ayudarte a pasar las etapas más fácilmente.\n\n<Title:Resplandor de aumento>\n1. Bajo la influencia del \"Resplandor del alma\", si el guardián posee ciertos Despertados o Ruedas de destino específicas (no es necesario tenerlos en combate), podrá obtener un aumento adicional en la obtención de \"Cupones de venta\" en las recompensas de las misiones de las etapas de \"Camino del Santuario\" (incluyendo repetición), los aumentos específicos son los siguientes:\n· Despertado \"Salvador\": con 0/1/2/3 o más Despertar Espiritual, aumento del 20%/30%/40%/50%.\n· Rueda de destino SSR \"Tabla de palabras divinas\": con 0/1/2/3 o más duplicados, aumento del 20%/30%/40%/50%.\n· Rueda de destino SR \"Persona en el espejo\": con 0/1/2/3 o más duplicados, aumento del 20%/30%/40%/50%.\n2. Los aumentos por \"Resplandor\" de diferentes Despertados o Ruedas de destino se acumulan.\n3. Especialmente, las recompensas por primera vez en dificultad Locura no se verán afectadas por el \"Resplandor de aumento\".\n\n<Title:Resonancia: Cruce de Estrellas>\n1. Los guardianes podrán obtener \"Corazón de penitencia\" al completar logros del evento.\n2. Al consumir \"Corazón de penitencia\", podrás activar la \"Resonancia: Cruce de Estrellas\", obteniendo los siguientes beneficios:\n(1) Hace que el guardián sea más fuerte en las actividades del evento \"Camino del Santuario\" y \"Registro especial: El color de la sangre\", facilitando los desafíos.\n(2) Aumenta el porcentaje de sincronización obtenido al completar los desafíos de \"Camino del Santuario\".\n(3) Activa la actividad del evento \"La bondad de los ciudadanos\".\n\n<Title:La bondad de los ciudadanos>\n1. Tras activar la resonancia \"forma fácil\", obtendrás automáticamente 60 \"Cupones de venta\" por hora, con un máximo de almacenamiento de 25 horas.\n2. Tras activar la resonancia \"Expiación, expiación\", obtendrás automáticamente 1800 \"Rosas doradas\" por hora adicionales.\n\n<Title:Mercado de venta del Santuario>\n1. \"Mercado de venta del Santuario\" tiene tres tiendas, con los siguientes horarios de apertura:\n· \"La tienda de la Sra. Grey\": se abre el 24 de marzo a las 09:00.\n· \"Venta especial del Gran John\": se abre el 27 de marzo a las 09:00.\n· \"Venta especial de Smith\": se abre el 30 de marzo a las 09:00.\n2. Cada intercambio consumirá 750 \"Cupones de venta\", recibiendo aleatoriamente cinco artículos de recompensa de la tienda.\n3. Las recompensas de cada tienda se dividen en dos tipos: \"Objetos especiales\" y \"Objetos comunes\". Al reiniciar, se puede restablecer la cantidad restante de \"Objetos especiales\" hasta el límite máximo. Las reglas específicas son las siguientes:\n(1) Primeras 2 veces de reinicio: cuando ya no quede \"Objetos especiales\", el guardián podrá elegir reiniciar, lo que restablecerá la cantidad restante de \"Objetos especiales\" y \"Objetos comunes\" hasta el límite máximo; también puede elegir continuar intercambiando, y cuando ya no quede \"Objetos comunes\", deberá reiniciar para continuar intercambiando.\n(2) A partir de la tercera vez de reinicio: solo podrá reiniciar cuando ya no quede \"Objetos comunes\", el reinicio restablecerá la cantidad restante de \"Objetos comunes\" hasta el límite máximo, pero ya no se reiniciarán los \"Objetos especiales\".\n4. Después de las 09:00 del 14 de abril (GMT+8), los \"Cupones de venta\" restantes que no se hayan intercambiado se convertirán en \"Rosas doradas*40\" por cada uno, según la proporción establecida. Por favor, presta atención a revisar tu correo.\n\n<Title:Registro especial>\n1. Durante el evento, el \"Registro especial: El color de la sangre\" estará disponible de forma gratuita.\n2. Al finalizar el evento, se conservará el progreso del \"Registro especial: El color de la sangre\". Si no desbloqueaste el \"Registro especial: El color de la sangre\" durante el evento, aún podrás desbloquearlo después del evento consumiendo 7 \"Punto de partida real\".\n3. Independientemente de si es durante el evento o no, al superar el \"Registro especial: El color de la sangre\" siempre obtendrás \"Sello de llave: El amanecer del milagro\".\n\n<Title:Compensación por reedición>\n1. Los guardianes que ya hayan desbloqueado anteriormente el \"Registro especial: El color de la sangre\", al desbloquearlo nuevamente durante esta reedición del evento, recibirán una compensación de 700 \"Cupones de venta\".\n2. Los guardianes que ya hayan obtenido anteriormente el avatar exclusivo del evento \"Con la llave de plata: Salvador\", al obtenerlo nuevamente se convertirá automáticamente en 1 \"Invitación del Ser Inmaterial\".\n3. Los guardianes que ya hayan obtenido anteriormente el material de activación de resonancia \"Corazón de penitencia\", por cada \"Corazón de penitencia\" adicional que obtengan se convertirá automáticamente en 5000 \"Rosas doradas\".\n"
  },
  Activity_67726_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_67727_ActivityName = {
    Text = "Olas de Deseo·clon"
  },
  Activity_67727_ActivityPlot = {
    Text = "Los sueños son la revelación de deseos sumergidos. Quienes se demoran en ellos serán atrapados por las mareas del anhelo, convirtiéndose en apóstoles de la lujuria—a menos que..."
  },
  Activity_67727_ActivityStageEndContent = {
    Text = "El evento ha Terminado. Actualmente, solo \"Proliferación del Deseo\" está disponible."
  },
  Activity_67727_ActivityTips = {
    Text = "<Title:Descripción general del evento>\n1. Durante el evento, los Gardianes del secreto pueden recolectar la moneda del evento \"Semilla de la Madre\" a través del modo de juego por tiempo limitado \"Deseo caótico\" y las \"Recompensas de logros\". La \"Semilla de la Madre\" se puede intercambiar por recompensas en \"Deseo de cría\", incluida la Rueda del destino SR exclusiva del evento \"Despedida Ardiente con un Beso\", Núcleo de Lumen, Núcleo Puro, Fragmentos de Piedra Sabia, Cristal de Mimesis, etc.\n2. Durante el evento, el requisito de participación para \"Frenesí de cría\" se reduce a completar \"Operación de investigación\" 2-9 Normal. El requisito de Tasa de sincronización para los Despertados no es necesario para desbloquear el \"evento Frenesí de cría\". Además, ¡la cantidad requerida de \"Punto de partida real\" se ha reducido a solo 1!\n3. La llegada de un poder misterioso parece ayudarte a forjar lazos más profundos con los Despertados. ¡Durante el evento, la Tasa de sincronización obtenida por todos los medios se duplica!\n\n<Title:Deseo caótico>\n1. \"Deseo caótico\" incluye 10 etapas de materiales que no requieren exploración, solo combate, desbloqueándose 1 etapa cada día.\n2. En estas etapas de materiales, Despertarás directamente a todos los Despertados y obtendrás Reliquias preestablecidas. Además, después de 6 turnos, recibirás la ayuda de Thais una vez.\n3. Cada desafío consumirá 120 de Morfina, y los desafíos superados otorgarán materiales de mejora y moneda del evento.\n4. Tras completar una etapa, se desbloqueará la función \"Reproducir\" para esa etapa. Ten en cuenta que usar la función \"Reproducir\" no otorgará Tasa de sincronización.\n5. Puedes usar el apoyo de los Exalumnos para ayudarte a superar las etapas con mayor facilidad.\n\n<Title:Bonificación de codicia>\n1. Los Gardianes del secreto que posean Despertados o Ruedas del destino específicos (no se requiere que participen en batalla) pueden recibir una mejora adicional en la obtención de \"Semilla de la Madre\" en las recompensas de etapa de \"Deseo caótico\" (incluido Reproducir). Las mejoras específicas son las siguientes:\nDespertado \"Thais\": Despertar Espiritual 0/1/2/3 y superior, aumento del 20%/30%/40%/50%\nRueda del destino SSR \"Amparo Misericordioso\": Posición superpuesta 0/1/2/3 y superior, aumento del 20%/30%/40%/50%\nRueda del destino SR \"Despedida Ardiente con un Beso\": Posición superpuesta 0/1/2/3 y superior, aumento del 20%/30%/40%/50%\n2. La \"Bonificación de codicia\" de diferentes Despertados o Ruedas del destino se calcula de forma acumulativa.\n3. En particular, las recompensas por superar el desafío por primera vez en dificultad locura no se ven afectadas por la bonificación anterior.\n\n<Title:Deseo de cría>\n1. Cada \"Intercambio de semillas\" consumirá 1000 \"Semilla de la Madre\", obteniendo al azar cinco recompensas de objetos de \"Deseo de cría\".\n3. Las recompensas de objetos en \"Deseo de cría\" se dividen en \"Objeto especial\" y \"Objeto normal\". Al restablecer, la cantidad restante de recompensas de Objeto especial se puede restablecer al límite, con las siguientes reglas específicas:\n(1) Para los primeros 4 restablecimientos: cuando no queden \"Objetos especiales\", el Gardian del secreto puede optar por restablecer. El restablecimiento repondrá la cantidad restante de \"Objetos especiales\" y \"Objetos normales\" al límite. También puedes optar por continuar intercambiando. Cuando tampoco queden \"Objetos normales\", será necesario restablecer para continuar intercambiando.\n(2) A partir del 5.º restablecimiento: solo se puede restablecer cuando no queden \"Objetos normales\". El restablecimiento repondrá la cantidad restante de \"Objetos normales\" al límite, mientras que los \"Objetos especiales\" ya no se restablecerán.\n\n<Title:Duración del evento>\n1. Del 16 de diciembre a las 9:00 al 30 de diciembre a las 9:00 (GMT+8), todo el contenido de la descripción general del evento estará disponible para participar.\n2. Del 30 de diciembre a las 9:00 al 6 de enero a las 9:00 (GMT+8), solo permanecerán \"Deseo de cría\" y las \"Recompensas de logros\"; todo el resto del contenido concluirá y no se podrá participar en él.\n3. Después del 6 de enero a las 9:00 (GMT+8), cualquier \"Semilla de la Madre\" restante que no haya sido intercambiada se recuperará a una tasa de conversión de \"Rosa Dorada*40\" por semilla. Gardianes del secreto, por favor revisen su correo."
  },
  Activity_67727_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_67728_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_67729_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_67731_ActivityName = {
    Text = "Banquete ardiente·Reedición"
  },
  Activity_67731_ActivityPlot = {
    Text = "Isaralu, la ciudad en el lago, supuestamente es el lugar de origen de wanda.\nEsta vez cruzarás la puerta del sueño, llegando a un antiguo grupo de torres llenas de campanas"
  },
  Activity_67731_ActivityStageEndContent = {
    Text = "La actividad ha terminado, actualmente solo puedes participar en \"el cofre del tesoro de wanda\""
  },
  Activity_67731_ActivityTips = {
    Text = "<Title:Resumen del evento>\n1. Durante el evento, los Gardianes del secreto pueden recolectar las monedas del evento \"Tibia primigenia\", \"Amónito de hojas redondas\" y \"Ruinas Espirales\" a través del modo de juego por tiempo limitado \"Banquete ardiente\" y las \"Recompensas de logros\". Estas monedas se pueden usar en \"La Caja de Tesoros Extraordinarios de Wanda\" para comprar objetos, incluida la Rueda del destino SR exclusiva del evento \"La mirada de Isarau\", Núcleo de Lumen, Núcleo Puro, etc.\n2. Durante el evento, \"Inmersión en la conciencia: Banquete ardiente\" tendrá acceso gratuito por tiempo limitado, ¡y completar los logros del evento otorga el avatar exclusivo del evento \"Por la Llave de Plata: Wanda\"!\n\n<Title:Duración del evento>\n1. Desde las 9:00 del 23 de septiembre hasta las 9:00 del 7 de octubre (GMT+8), todos los modos de juego del evento estarán disponibles.\n2. Desde las 9:00 del 7 de octubre hasta las 9:00 del 14 de octubre (GMT+8), solo se podrá acceder a \"La Caja de Tesoros Extraordinarios de Wanda\" y a las recompensas de logros.\n\n<Title:Ciudad en el lago>\n1. Hay 7 fases en \"Ciudad en el lago\", y se desbloquea una automáticamente cada día.\n2. Cada desafío consume 120 de Morfina, y superarlo otorga monedas del evento.\n3. Tras superar una fase, se desbloquea la función \"Reproducir\" para esa fase. Nota: usar \"Reproducir\" no otorgará Tasa de sincronización.\n4. Puedes usar el apoyo de Exalumnos y \"Resonancia: Orden secreto\" para ayudarte a completar las fases más fácilmente.\n\n<Title:Bonificación preciosa>\n1. Poseer Despertados o Ruedas del destino específicos (no es necesario usarlos en batalla) otorga botines adicionales de monedas del evento en las fases de \"Ciudad en el lago\", con las siguientes bonificaciones específicas:\nDespertado \"Wanda\": niveles de Despertar Espiritual 0/1/2/3+, bonificaciones del 20%/30%/40%/50%.\nRueda del destino SSR \"Edicto de la Reina\": niveles de Posición superpuesta 0/1/2/3+, bonificaciones del 20%/30%/40%/50%.\nRueda del destino SR \"La mirada de Isarau\": niveles de Posición superpuesta 0/1/2/3+, bonificaciones del 20%/30%/40%/50%.\n2. Las \"Bonificaciones preciosas\" de diferentes Despertados o Ruedas del destino se acumulan en el cálculo.\n3. Ten en cuenta que la recompensa por completar por primera vez en la dificultad Locura no se ve afectada por las Bonificaciones preciosas.\n\n<Title:Resonancia: Orden secreto>\n1. Los Gardianes del secreto pueden obtener \"Corazón del placer\" al completar logros del evento.\n2. Usar \"Corazón del placer\" activa \"Resonancia: Orden secreto\", haciendo más fuertes a los Gardianes del secreto y otorgando monedas adicionales del evento en \"Ciudad en el lago\".\n\n<Title:Inmersión en la conciencia>\n1. Durante el evento, \"Banquete ardiente\" se podrá desbloquear de forma gratuita.\n2. Tras el evento, se mantendrá el progreso en \"Banquete ardiente\", y los eventos de investigación incompletos seguirán otorgando las mismas recompensas. Si \"Banquete ardiente\" no se desbloquea durante el evento, se podrá acceder más adelante consumiendo 3 \"Punto de partida real\".\n3. Completar \"Banquete ardiente\" otorga \"Posse: Fiesta de la decadencia\", independientemente del período del evento.\n\n<Title:Compensación de la Actividad Despertar Clon>\n1. Los Gardianes del secreto que hayan desbloqueado previamente \"Inmersión en la conciencia: Banquete ardiente\" recibirán 300 \"Tibia primigenia\" como compensación si se vuelve a desbloquear durante esta Actividad Despertar Clon.\n2. En el caso del avatar exclusivo del evento \"Por la Llave de Plata: Wanda\" obtenido anteriormente, los duplicados se convertirán en 2000 \"Tibia primigenia\".\n3. En el caso del material de activación de resonancia \"Corazón del placer\" obtenido anteriormente, cada excedente se convertirá en 5000 \"Rosa Dorada\"."
  },
  Activity_67731_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_67732_ActivityName = {
    Text = "Manual del gran detective·Replica"
  },
  Activity_67732_ActivityPlot = {
    Text = "Un manual ordinario.\nRegistra las experiencias de un detective durante años.\nEspero que inspire a los jóvenes aspirantes a detectives"
  },
  Activity_67732_ActivityStageEndContent = {
    Text = "La actividad ha terminado, actualmente solo puedes participar en \"club de la buena suerte\""
  },
  Activity_67732_ActivityTips = {
    Text = "<Title:Descripción del evento>\n1. Durante el evento, los Guardianes del Secreto pueden recolectar la moneda del evento \"Ficha decisiva\" a través de las mecánicas limitadas \"Leyenda de la noche lunar\" y \"Recompensa de logro\". \"Ficha decisiva\" se puede canjear en \"Club de la Suerte\" por recompensas abundantes, incluyendo la rueda del destino SR exclusiva del evento \"Roulette del Destino\", \"Núcleo Puro\", \"Núcleo de Lumen\", \"Fragmentos de Piedra Sabia\", \"Cristal de Mimesis\", entre otros. \n2. Durante el evento, completar las tareas de \"Recompensa de logro\" otorgará el avatar exclusivo del evento \"Por la Llave de Plata: Ryker\", la rueda del destino SR exclusiva del evento \"Roulette del Destino\", núcleos de plata y una gran cantidad de moneda del evento \"Ficha decisiva\".\n3. Durante el evento, \"Registro de la fuerza especial: Buena caza!\" se abrirá de forma gratuita. \n\n<Title:Tiempo del evento>\n1. Del 12 de agosto a las 9:00 al 26 de agosto a las 9:00 (GMT+8), todo el contenido del evento estará disponible para participar. \n2. Del 26 de agosto a las 9:00 al 2 de septiembre a las 9:00 (GMT+8), solo se conservarán \"Club de la Suerte\" y \"Recompensa de logro\", el resto del contenido habrá finalizado y no estará disponible. \n\n<Title: Leyenda de la noche lunar>\n1. \"Leyenda de la noche lunar\" consta de 9 niveles, uno se abrirá automáticamente cada día. \n2. Cada desafío consumirá \"Morfina\" × 120. Al desafiar diferentes niveles, además de obtener diferentes materiales, también se obtendrá la moneda del evento \"Ficha decisiva\". \n3. Los niveles de este evento son niveles de combate directo, ¡se pueden reproducir después de completarlos! Cada vez que se \"reproduce\" se consumirá \"Morfina\" × 120. \n4. Por favor, ten en cuenta: al usar la función de \"reproducción\", no se obtendrá la tasa de sincronización. \n\n<Title: Bonificación de fichas>\n1. Los Guardianes del Secreto que posean ciertos Despertados o Ruedas del destino (no es necesario que estén en el equipo) pueden hacer que la recompensa de \"Ficha decisiva\" en las misiones de los niveles de \"Leyenda de la noche lunar\" obtenga una bonificación adicional (incluida la reproducción), la bonificación específica es la siguiente: \n· Despertado \"Ryker\": Despertar 0/1/2/3 y superior, bonificación 20%/30%/40%/50%\n· Rueda del destino SSR \"Hora de la Fortuna\": Posición superpuesta 0/1/2/3 y superior, bonificación 20%/30%/40%/50%\n· Rueda del destino SR \"Roulette del Destino\": Posición superpuesta 0/1/2/3 y superior, bonificación 20%/30%/40%/50%\n2. La \"bonificación de fichas\" de diferentes Despertados o Ruedas del destino se contabiliza de forma acumulativa. \n3. Especialmente, la recompensa del primer desafío de dificultad locura no se verá afectada por la \"bonificación de fichas\". \n\n<Title: Club de la Suerte>\n1. \"Club de la Suerte\" solo estará abierto del 12 de agosto a las 9:00 al 2 de septiembre a las 9:00 (GMT+8). \n2. Después del 2 de septiembre a las 9:00 (GMT+8), las \"Fichas decisivas\" no canjeadas restantes se recuperarán a una tasa de 40 \"Rosa Dorada\" por cada ficha canjeada, por favor, los Guardianes del Secreto deben estar atentos a su correo. \n\n<Title:Registro de la fuerza especial>\n1. En \"Registro de la fuerza especial: Buena caza!\", los Guardianes del Secreto utilizarán un equipo especial que incluye la historia predefinida \"Ryker\" para enfrentar desafíos. \n2. Completar \"Registro de la fuerza especial: Buena caza!\" otorgará la nueva llave \"Llave: El grito de un arma\"."
  },
  Activity_67732_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_67733_ActivityName = {
    Text = "Sacrificio abismal · Reproducción"
  },
  Activity_67733_ActivityPlot = {
    Text = "En el reflejo del océano, el sueño del rey se desvanece y el reino de los dioses se corrompe.\nElla viene del sueño antiguo, hacia las ruinas del futuro.\nPregunta al abismo, pero el abismo guarda silencio.\nElla ofrece sacrificios al abismo, y solo se responde a sí misma"
  },
  Activity_67733_ActivityStageEndContent = {
    Text = "Evento finalizado, solo disponible \"Respuesta del abismo\""
  },
  Activity_67733_ActivityTips = {
    Text = "<Title:Resumen del evento>\n1. Durante el periodo del evento, los Gardian del secreto pueden conseguir moneda del evento a través de los modos de juego de tiempo limitado \"Nacimiento del Reino Divino\", \"Santuario del Rey Dios\" y las \"Recompensas de logros\". La moneda del evento se puede usar en \"Respuesta del Abismo\" para realizar ofrendas y obtener recompensas de objetos, incluida la Rueda del destino SR de tiempo limitado \"El Llamado del Mar Profundo\", Piedra filosofal, Núcleo Puro, Núcleo de Vacío y más.\n2. Durante el evento, \"Mundo de Sueños Extraños: Profanación\" estará disponible de forma gratuita. ¡Completar los logros del evento también otorgará el avatar de tiempo limitado \"Por la Llave de Plata: Miryam\"!\n\n<Title:Horario del evento>\n1. Del 28 de julio a las 9:00 al 18 de agosto a las 9:00 (GMT+8), se puede participar en todo el contenido del evento.\n2. Del 18 de agosto a las 9:00 al 25 de agosto a las 9:00 (GMT+8), solo permanecerán \"Respuesta del Abismo\" y las \"Recompensas de logros\"; el resto del contenido habrá terminado y no se podrá participar en él.\n\n<Title:Nacimiento del Reino Divino>\n1. \"Nacimiento del Reino Divino\" consta de 5 fases; se abrirá automáticamente 1 fase cada 2 días.\n2. Cada desafío consumirá 120 de Morfina, y superar los desafíos otorgará moneda del evento.\n3. Tras superar una fase, se desbloqueará la función \"Reproducir\" para dicha fase. Ten en cuenta que usar la función \"Reproducir\" no otorgará Tasa de sincronización.\n4. Puedes usar la ayuda de la Asociación de Exalumnos y \"Resonancia: Ofrenda abisal\" para ayudarte a superar las fases más fácilmente.\n\n<Title:Favor del sacrificio>\n1. Los Gardian del secreto con Despertados o Ruedas del destino específicos (no es necesario que estén en la alineación) pueden obtener bonificaciones adicionales de obtención de \"Lágrimas del Sacerdote\", \"Sangre del sacerdote\" y \"Médula del sacrificador\" en las recompensas de las tareas de las fases de \"Nacimiento del Reino Divino\" (incluido Reproducir), con las siguientes bonificaciones:\nDespertado \"Miryam\": Despertar Espiritual 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%\nRueda del destino SSR \"Poder del piadoso\": Posición superpuesta 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%\nRueda del destino SR \"El Llamado del Mar Profundo\": Posición superpuesta 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%\n2. El \"Favor del sacrificio\" de diferentes Despertados o Ruedas del destino se calculará de forma acumulativa.\n3. Cabe destacar que la recompensa por superar por primera vez el desafío de la dificultad locura no se verá afectada por el \"Favor del sacrificio\".\n\n<Title:Resonancia: Ofrenda abisal>\n1. Los Gardian del secreto pueden obtener \"Corazón de devoción\" al completar logros del evento.\n2. Consumir \"Corazón de devoción\" activa \"Resonancia: Ofrenda abisal\", lo que permite obtener las siguientes bonificaciones:\n(1) Vuelve más fuertes a los Gardian del secreto en el modo de juego del evento \"Nacimiento del Reino Divino\", facilitando los desafíos.\n(2) Aumenta la moneda de evento obtenida tras completar desafíos de \"Nacimiento del Reino Divino\".\n(3) Activa el modo de juego del evento \"Santuario del Rey Dios\".\n\n<Title:Santuario del Rey Dios>\nTras activar la resonancia \"Prueba de sacrificio\", recibirás automáticamente 60 de \"Lágrimas del Sacerdote\" por hora, con un límite de almacenamiento de 25 horas.\n\n<Title:Respuesta del Abismo>\n1. \"Respuesta del Abismo\" cuenta con tres altares, con los siguientes horarios de apertura:\n\"Altar de Lágrimas\": 28 de julio, 9:00 ～ 25 de agosto, 9:00.\n\"Altar de Sangre\": 30 de julio, 9:00 ～ 25 de agosto, 9:00.\n\"Altar de Almas\": 1 de agosto, 9:00 ～ 25 de agosto, 9:00.\n2. Cada ofrenda consumirá 1000 de \"Lágrimas del Sacerdote\"/\"Sangre del sacerdote\"/\"Médula del sacrificador\", y otorgará al azar cinco recompensas de objetos del altar.\n3. Las recompensas de objetos de cada altar se clasifican en \"Objeto especial\" y \"Objeto normal\". Al reiniciar, puedes restablecer la cantidad restante de las recompensas de objetos designadas al límite máximo, con las siguientes reglas específicas:\n(1) Para los 2 primeros reinicios: cuando el \"Objeto especial\" no tenga cantidad restante, los Gardian del secreto pueden optar por reiniciar, lo que restablecerá las cantidades restantes de \"Objeto especial\" y \"Objeto normal\" al límite máximo; también pueden optar por continuar ofreciendo objetos. Cuando el \"Objeto normal\" tampoco tenga cantidad restante, será necesario reiniciar para continuar ofreciendo objetos.\n(2) A partir del 3.er reinicio: solo se podrá reiniciar cuando el \"Objeto normal\" no tenga cantidad restante, lo que restablecerá la cantidad restante de \"Objeto normal\" al límite máximo, y el \"Objeto especial\" ya no se restablecerá.\n\n<Title:Mundo de Sueños Extraños>\n1. Durante el evento, \"Mundo de Sueños Extraños: Profanación\" estará disponible de forma gratuita.\n2. Tras finalizar el evento, se conservará el progreso de investigación de \"Mundo de Sueños Extraños: Profanación\". Si \"Mundo de Sueños Extraños: Profanación\" no se desbloqueó durante el evento, se podrá seguir desbloqueando tras el evento consumiendo \"Punto de partida real\" *7.\n3. Independientemente de si es durante el evento o no, superar \"Mundo de Sueños Extraños: Profanación\" otorgará \"Posse: Festival de las Mareas\".\n\n<Title:Compensación por repetición>\n1. Los Gardian del secreto que hayan desbloqueado previamente \"Mundo de Sueños Extraños: Profanación\" recibirán una compensación de \"Lágrimas del Sacerdote\" *700 al volver a desbloquearlo durante esta Actividad Despertar Clon.\n2. Para los Gardian del secreto que ya hayan obtenido el avatar de tiempo limitado \"Por la Llave de Plata: Miryam\", al obtenerlo de nuevo, se convertirá automáticamente en \"Invitación del Ser Inmaterial\" *1.\n3. Para los Gardian del secreto que ya hayan obtenido el material de activación de resonancia \"Corazón de devoción\", cada \"Corazón de devoción\" adicional se convertirá automáticamente en \"Rosa Dorada\" *5000.\n"
  },
  Activity_67733_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_67734_ActivityName = {
    Text = "Sinfonía Inmaterial·clon"
  },
  Activity_67734_ActivityPlot = {
    Text = "La sinfonía es un arte de tejido, donde las trayectorias de los instrumentos se entrelazan en un patrón.\nEn su red, cada nota tiene su función.\nEscucha, una sinfonía sublime está por comenzar"
  },
  Activity_67734_ActivityStageEndContent = {
    Text = "Evento finalizado, solo disponible \"Palacio del sueño\""
  },
  Activity_67734_ActivityTips = {
    Text = "<Title:Introducción a la actividad>\n1. Durante el evento, los Guardianes del Secreto pueden recolectar la moneda del evento \"Canto heroico\" a través de los modos limitados \"Sonido atronador\" y \"Recompensa de logro\". \"Canto heroico\" se puede canjear por recompensas abundantes en el \"Palacio del Sueño\", incluyendo la rueda de destino SR limitada del evento \"Presentación que nunca para\", \"Núcleo Puro\", \"Núcleo de Lumen\", \"Fragmentos de Piedra Sabia\", \"Cristal de Mimesis\", entre otros.\n2. Durante el evento, al completar las misiones de \"Recompensa de logro\" se puede obtener el avatar limitado del evento \"Por la Llave de Plata: Hameln\", la rueda de destino SR limitada del evento \"Presentación que nunca para\", Núcleo de plata y una gran cantidad de moneda del evento \"Canto heroico\".\n\n<Title:Tiempo de la actividad>\n1. Del 9 de septiembre a las 9:00 al 23 de septiembre a las 9:00 (GMT+8), todo el contenido del evento está disponible para participar.\n2. Del 23 de septiembre a las 9:00 al 30 de septiembre a las 9:00 (GMT+8), solo se mantendrán el \"Palacio del Sueño\" y \"Recompensa de logro\", el resto del contenido ha finalizado y no se puede participar.\n\n<Title: Sonido atronador>\n1. \"Sonido atronador\" consta de 9 niveles, uno se abrirá automáticamente cada día.\n2. Cada desafío consumirá \"Morfina\" × 120. Al desafiar diferentes niveles, además de obtener diferentes materiales, también se obtendrá la moneda del evento \"Canto heroico\".\n3. Los niveles de este evento son niveles de combate directo, ¡se pueden reproducir después de completarlos! Cada vez que se \"reproduce\" se consumirá \"Morfina\" × 120.\n4. Tenga en cuenta: al usar la función \"reproducir\", no se obtendrá la tasa de sincronización.\n\n<Title: Bonificación de la música>\n1. Los Guardianes del Secreto que posean ciertos Despertados o ruedas de destino (no es necesario que estén en el equipo) pueden hacer que la moneda \"Canto heroico\" en las recompensas de las misiones de los niveles de \"Sonido atronador\" obtengan una bonificación adicional (incluido en la reproducción), las bonificaciones específicas son las siguientes:\n· Despertado \"Hameln\": Despertar 0/1/2/3 y más, bonificación del 20%/30%/40%/50%\n· Rueda de destino SSR \"Réquiem Eterno\": Posición superpuesta 0/1/2/3 y más, bonificación del 20%/30%/40%/50%\n· Rueda de destino SR \"Presentación que nunca para\": Posición superpuesta 0/1/2/3 y más, bonificación del 20%/30%/40%/50%\n2. Las \"bonificaciones de música\" de diferentes Despertados o ruedas de destino se calcularán de manera acumulativa.\n3. Especialmente, las recompensas del primer desafío de dificultad locura no se verán afectadas por las \"bonificaciones de música\".\n\n<Title: Palacio del Sueño>\n1. \"Palacio del Sueño\" solo estará abierto del 9 de septiembre a las 9:00 al 30 de septiembre a las 9:00 (GMT+8).\n2. Después del 30 de septiembre a las 9:00 (GMT+8), la \"Canto heroico\" restante no canjeada se recuperará a razón de 40 \"Rosa Dorada\" por cada uno, los Guardianes del Secreto deben estar atentos a revisar su correo."
  },
  Activity_67734_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_67735_ActivityName = {
    Text = "Olas de Deseo·clon"
  },
  Activity_67735_ActivityPlot = {
    Text = "Los sueños son la revelación de deseos sumergidos. Quienes se demoran en ellos serán atrapados por las mareas del anhelo, convirtiéndose en apóstoles de la lujuria—a menos que..."
  },
  Activity_67735_ActivityStageEndContent = {
    Text = "El evento ha Terminado. Actualmente, solo \"Proliferación del Deseo\" está disponible."
  },
  Activity_67735_ActivityTips = {
    Text = "<Title:Resumen del evento>\n1. Durante el evento, los Gardian del secreto pueden conseguir la moneda del evento \"Núcleo de Abundancia\" a través del modo por tiempo limitado \"Deseo caótico\" y las \"Recompensas de logros\". El \"Núcleo de Abundancia\" se puede canjear por recompensas en \"Proliferación del Deseo\", entre ellas la Rueda del destino SR exclusiva del evento \"Despedida Ardiente con un Beso\", Núcleo de Lumen, Núcleo Puro, Fragmentos de Piedra Sabia y Cristal de Mimesis, entre otros. \n2. Durante el evento, los requisitos de participación para \"Frenesí de Reproducción\" se reducen a superar la Trama principal: 1-2: Normal, y no se requiere la Tasa de sincronización del Despertado para desbloquear el \"Evento de Frenesí de Reproducción\". Además, ¡la cantidad requerida de \"Punto de partida real\" se reduce a 1! \n3. Una fuerza misteriosa parece ayudarte a forjar un vínculo más profundo con los Despertados, ¡duplicando la Tasa de sincronización obtenida a través de cualquier medio durante el evento! \n\n<Title:Deseo caótico>\n1. \"Deseo caótico\" consta de 10 fases de materiales que no requieren exploración y presentan combate directo, con una fase que se abre cada día. \n2. En estas fases de materiales, todos los Despertados estarán despiertos y equipados con Reliquias predeterminadas. Además, tras 6 turnos, recibirás la ayuda de Thais una vez. \n3. Cada desafío consumirá 120 de Morfina, y completar los desafíos con éxito otorgará materiales y moneda del evento. \n4. Tras superar una fase, se desbloqueará la función \"Reproducir\" para esa fase. Ten en cuenta que usar la función \"Reproducir\" no otorgará Tasa de sincronización. \n5. Puedes usar apoyos para ayudarte a superar las fases con mayor facilidad. \n\n<Title:Bono de codicia>\n1. Los Gardian del secreto con determinados Despertados o Ruedas del destino (no es necesario desplegarlos) pueden recibir bonificaciones de obtención adicionales de \"Núcleo de Abundancia\" en las recompensas de las tareas de fase de \"Deseo caótico\" (incluida la función reproducir), con las siguientes bonificaciones específicas: \nDespertado \"Thais\": Despertar Espiritual 0/1/2/3 o superior, bonificación del 20%/30%/40%/50% \nRueda del destino SSR \"Amparo Misericordioso\": Posición superpuesta 0/1/2/3 o superior, bonificación del 20%/30%/40%/50% \nRueda del destino SR \"Despedida Ardiente con un Beso\": Posición superpuesta 0/1/2/3 o superior, bonificación del 20%/30%/40%/50% \n2. Los \"Bono de codicia\" de diferentes Despertados o Ruedas del destino se calculan de forma acumulativa. \n3. Cabe destacar que las recompensas de primer desafío completado en la dificultad locura no se verán afectadas por las bonificaciones anteriores. \n\n<Title:Proliferación del Deseo>\n1. Cada \"Intercambio de núcleo de semilla\" consumirá 750 \"Núcleo de Abundancia\" y otorgará al azar cinco recompensas de objetos de \"Proliferación del Deseo\". \n3. Las recompensas de objetos de \"Proliferación del Deseo\" se dividen en \"Objeto especial\" y \"Objeto normal\". Al reiniciar, la cantidad restante de recompensas de objetos especiales se puede restablecer al límite, con las siguientes reglas específicas: \n(1) Durante los primeros 4 reinicios: cuando no queden \"Objeto especial\", los Gardian del secreto pueden optar por reiniciar, lo que restablecerá las cantidades restantes de \"Objeto especial\" y \"Objeto normal\" al límite. También pueden optar por seguir canjeando; cuando no queden \"Objeto normal\", se deberá realizar un reinicio para poder seguir canjeando. \n(2) A partir del 5.º reinicio: solo se podrá realizar un reinicio cuando no queden \"Objeto normal\", lo que restablecerá las cantidades restantes de \"Objeto normal\" al límite; los \"Objeto especial\" no se reiniciarán. \n\n<Title:Duración del evento>\n1. Del 15 de diciembre a las 9:00 al 29 de diciembre a las 9:00 (GMT+8), se podrá participar en todo el contenido del resumen del evento. \n2. Del 29 de diciembre a las 9:00 al 5 de enero a las 9:00 (GMT+8), solo permanecerán \"Proliferación del Deseo\" y las \"Recompensas de logros\", y ya no se podrá participar en el resto del contenido. \n3. Después del 5 de enero a las 9:00 (GMT+8), cualquier \"Núcleo de Abundancia\" no canjeado se reciclará a razón de \"Rosa Dorada *40\" por canje; por favor, consulta tu correo para ver las notificaciones."
  },
  Activity_67735_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_67736_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_67737_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_67738_ActivityName = {
    Text = "Actividad de Tasa de Sincronización Doble"
  },
  Activity_67739_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_67741_ActivityName = {
    Text = "Magia de la historia·Reproducción"
  },
  Activity_67741_ActivityPlot = {
    Text = "Las tareas asignadas por la muñeca nunca son simples.\nIncluso si ella ha recordado varias veces a todos \"diviértanse\", ¿cómo puede el guardián no estar asustado al llevar por primera vez un grupo de despertadores a salir?\nPero, recuerda \"divertirse\""
  },
  Activity_67741_ActivityStageEndContent = {
    Text = "Evento finalizado, solo disponible \"Tienda de guiones mágicos\""
  },
  Activity_67741_ActivityTips = {
    Text = "<Title:Descripción de la actividad>\n1. La actividad recreada \"La magia de la historia\" estará disponible por tiempo limitado. Los Guardianes podrán obtener nuevamente la Rueda del destino limitada \"Magia de 35 mm\" y el avatar limitado \"Llave de plata: Lily\" a través de la \"Tienda de guiones mágicos\" y las \"Recompensas por logros\".\n2. Durante la actividad, los \"Registro de la fuerza especial: La magia de la historia\" se desbloquearán gratuitamente por tiempo limitado.\n\n<Title:Guiones enigmáticos>\n1. \"Guiones enigmáticos\" contiene 9 etapas de materiales, se abre automáticamente 1 por día.\n2. Cada desafío consumirá 120 puntos de neuropéptido, al tener éxito obtendrás moneda de evento.\n3. Al completar una etapa, se desbloqueará la función \"Repetición\" de dicha etapa. Tenga en cuenta: al usar la función \"Repetición\", no se obtendrá tasa de sincronización.\n4. Puedes usar el apoyo de Alumnis y \"Resonancia: valor de fase del director\" para ayudarte a pasar las etapas más fácilmente.\n\n<Title:Bonificación de inspiración>\n1. Los Guardianes que posean Cuerpos Despertados específicos o Ruedas del destino (no es necesario equiparlos) podrán obtener bonificaciones adicionales de \"Inspiración errante\" en las recompensas de las misiones de \"Guiones enigmáticos\" (incluyendo repetición), las bonificaciones específicas son las siguientes:\nCuerpo Despertado \"Lily\": Despertar Espiritual 0/1/2/3 o más, bonificación 20%/30%/40%/50%\nRueda del destino SSR \"Transgresión del Sufrimiento\": Apilamiento 0/1/2/3 o más, bonificación 20%/30%/40%/50%\nRueda del destino SR \"Magia de 35 mm\": Apilamiento 0/1/2/3 o más, bonificación 20%/30%/40%/50%\n2. Las \"Bonificaciones de inspiración\" de diferentes Cuerpos Despertados o Ruedas del destino se calcularán de forma acumulativa.\n3. Especialmente, las recompensas por primera vez en dificultad Locura no se verán afectadas por las bonificaciones anteriores.\n\n<Title:Resonancia: valor de fase del director>\n1. Los Guardianes pueden obtener \"Corazón de la interpretación\" completando los logros de la actividad.\n2. Al consumir \"Corazón de la interpretación\" y activar \"Resonancia: valor de fase del director\", los Guardianes serán más fuertes en las mecánicas de la actividad \"Guiones enigmáticos\" y \"Registro de la fuerza especial: La magia de la historia\".\n\n<Title:Compensación por recreación>\n1. Los Guardianes que ya hayan desbloqueado los \"Registro de la fuerza especial: La magia de la historia\" anteriormente recibirán una compensación de \"Inspiración errante\"*700 al re-desbloquearlos durante esta recreación.\nLos Guardianes que ya hayan obtenido anteriormente el avatar limitado \"Llave de plata: Lily\", se convertirá automáticamente en \"Inspiración errante\"*2000 al obtenerlo nuevamente.\nLos Guardianes que ya hayan obtenido anteriormente el material de activación de resonancia \"Corazón de la interpretación\", cada vez que obtengan 1 adicional de \"Corazón de la interpretación\" se convertirá automáticamente en \"Rosa Dorada\"*5000.\n\n<Title:Duración de la actividad>\n1. Del 13 de enero 9:00 al 27 de enero 9:00 (GMT+8), todo el contenido mencionado en la descripción de la actividad estará disponible.\n2. Del 27 de enero 9:00 al 3 de febrero 9:00 (GMT+8), solo se mantendrá la \"Tienda de guiones mágicos\" y las \"Recompensas por logros\", el resto del contenido finalizará y no estará disponible.\n3. Después del 3 de febrero 9:00 (GMT+8), la \"Inspiración errante\" restante que no haya sido canjeada se recuperará a razón de \"Rosa Dorada*40\" por cada intercambio, por favor revise su correo electrónico."
  },
  Activity_67741_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_67742_ActivityName = {
    Text = "Con el libro de rosa · Reencarnación"
  },
  Activity_67742_ActivityPlot = {
    Text = "Diamantes dorados, perlas brillantes... \nInnumerables adornos ostentosos le ganaron una ilusión de emperatriz. \nAhora, está decidida a mantener esa ilusión para siempre"
  },
  Activity_67742_ActivityStageEndContent = {
    Text = "Evento finalizado, solo disponible \"Festival dorado\""
  },
  Activity_67742_ActivityTips = {
    Text = "<Title:Descripción del evento>\n1. Durante el evento, los Guardianes podrán recolectar la moneda de evento \"Plumas de Espíritu\" a través de las actividades limitadas \"Memorias de Rosa\" y \"Recompensas por logros\". Las \"Plumas de Espíritu\" pueden canjearse por generosas recompensas en la \"Celebración de Oro y Carmesí\", incluyendo la Rueda del destino SR exclusiva del evento \"La Mirada Favorecida por Millones\", Núcleo Puro, Núcleo de Lumen, Fragmentos de Piedra Sabia y Cristal de Mimesis.\n2. Durante el evento, al completar las tareas de \"Recompensas por logros\" podrás obtener el avatar exclusivo del evento \"Llave de plata: Sorel\", la Rueda del destino SR exclusiva del evento \"La Mirada Favorecida por Millones\", Núcleo de plata y una gran cantidad de moneda de evento \"Plumas de Espíritu\".\n3. Durante el evento, se abrirá gratuitamente el \"Registro de la fuerza especial: Himno a la Rosa\".\n\n<Title:Memorias de Rosa>\n1. \"Memorias de Rosa\" contiene 9 etapas, las cuales se abren automáticamente una cada día.\n2. Cada intento consumirá 120 puntos de neuropéptido. Al desafiar diferentes etapas no solo obtendrás distintas recompensas, sino también moneda de evento \"Plumas de Espíritu\".\n3. Al completar una etapa, se desbloqueará su función de \"Repetición\". Por favor, ten en cuenta que al usar la función \"Repetición\" no se obtendrá tasa de sincronización.\n4. Puedes usar el apoyo de los Alumnis para ayudarte a pasar las etapas más fácilmente.\n\n<Title:Bonificación de plumas>\n1. Cuando los Guardianes posean ciertos Cuerpos Despertados o Ruedas del destino específicas (no es necesario tenerlas activas), podrán recibir bonificaciones adicionales en la obtención de \"Plumas de Espíritu\" como recompensa en las misiones de \"Memorias de Rosa\" (incluida la repetición). Las bonificaciones específicas son las siguientes:\nCuerpo Despertado \"Sorel\": Despertar Espiritual 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%\nRueda del destino SSR \"En Nombre de la Rosa\": Apilamiento 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%\nRueda del destino SR \"La Mirada Favorecida por Millones\": Apilamiento 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%\n2. Las bonificaciones de \"Bonificación de plumas\" de diferentes Cuerpos Despertados o Ruedas del destino se acumulan.\n3. Especialmente, las recompensas por primera vez en dificultad Locura no se verán afectadas por las bonificaciones mencionadas anteriormente.\n\n<Title:Compensación por repetición>\n1. Durante el evento, los Guardianes que ya hayan desbloqueado anteriormente el \"Registro de la fuerza especial: Himno a la Rosa\" recibirán una compensación de \"Plumas de Espíritu\"*700 al desbloquearlo nuevamente.\nLos Guardianes que ya hayan obtenido anteriormente el avatar exclusivo del evento \"Llave de plata: Sorel\" y lo obtengan nuevamente tendrán automáticamente la recompensa convertida en \"Plumas de Espíritu\"*2000.\n\n<Title:Duración del evento>\n1. Del 27 de enero a las 9:00 al 10 de febrero a las 9:00 (GMT+8), todas las actividades estarán disponibles.\n2. Del 10 de febrero a las 9:00 al 17 de febrero a las 9:00 (GMT+8), solo permanecerán disponibles la \"Celebración de Oro y Carmesí\" y las \"Recompensas por logros\", el resto de contenidos finalizarán y ya no estarán disponibles.\n3. Después del 17 de febrero a las 9:00 (GMT+8), las \"Plumas de Espíritu\" restantes que no hayan sido canjeadas se convertirán según la proporción de una \"Rosa Dorada*40\" por cada intercambio, por favor, presta atención a revisar tu correo."
  },
  Activity_67742_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_67743_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_67744_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_67744_ActivityPlot = {
    Text = "Damas y caballeros.\nLa noche tranquila ha comenzado, preparen sus bebidas.\nEs una historia larga, déjennos contarla lentamente"
  },
  Activity_67745_ActivityName = {
    Text = "Deshielo en la montaña nevada·Reproducción"
  },
  Activity_67745_ActivityPlot = {
    Text = "La nieve y el hielo de Elworth nunca se deshacen, al igual que su odio. \n Cuando el futuro y el pasado entrelazan sus manos, el guerrero levantará su espada y cargará contra el destino en busca de venganza. \n Cuando ella se enfrente a las olas negras, eres su estandarte"
  },
  Activity_67745_ActivityStageEndContent = {
    Text = "Evento finalizado, solo disponible \"Boca de la montaña\""
  },
  Activity_67745_ActivityTips = {
    Text = "<Title:Introducción de la actividad>\n1,Durante la actividad, los Guardianes pueden recolectar tres tipos de \"Brotes\" a través de la actividad por tiempo limitado \"Ambición de la Bestia\" y las \"Recompensas de Logros\". Los \"Brotes\" pueden canjearse en \"Boca gigante de la montaña\" para obtener recompensas de objetos, incluyendo la Rueda del destino SR de edición limitada \"Esperando del Deshielo\", \"Núcleo Puro\", \"Núcleo de Lumen\", \"Fragmentos de Piedra Sabia\", \"Cristal de Mimesis\", entre otros.\n2,Durante la actividad, el \"Registro de la fuerza especial: El retorno de Elworth\" estará disponible de forma gratuita.\n\n<Title:Período de la actividad>\n1,Del 13 de julio a las 9:00 al 10 de agosto a las 9:00 (GMT+8), se puede participar en todos los contenidos de la actividad.\n2,Del 10 de agosto a las 9:00 al 17 de agosto a las 9:00 (GMT+8), solo se conservarán \"Boca gigante de la montaña\" y \"Recompensas de Logros\"; el resto de los contenidos habrán Terminado y no se podrá participar en ellos.\n\n<Title: Ambición de la Bestia>\n1,\"Ambición de la Bestia\" contiene 5 Niveles, y se abre automáticamente 1 cada 2 días.\n2,Cada desafío consumirá \"Morfina\" × 120; si el desafío tiene éxito, se obtendrán las monedas de actividad \"Brote helado\", \"Brote de flor plateada con escarcha\" y \"Brote de sol\".\n3,Tras Pasar un Nivel, se desbloquea la función \"Repetir\" de dicho Nivel. Tenga en cuenta: al usar la función \"Repetir\", no se puede obtener Tasa de sincronización.\n4,Puedes usar la Asistencia en batalla de la asociación de exalumnos y la \"Resonancia: Devorar montañas\" para ayudarte a Pasar los Niveles con mayor facilidad.\n5,Tenga en cuenta: los desafíos en dificultad locura no consumen Morfina, no se pueden Repetir, y los desafíos repetidos tras la primera pasada no otorgarán más recompensas de monedas de actividad.\n\n<Title: Bonificación de Brotes>\n1,Si los Guardianes poseen ciertos Cuerpos Despertados o Ruedas del destino específicos (no es necesario que estén en el equipo activo), podrán obtener bonificaciones adicionales de caída de \"Brote helado\", \"Brote de flor plateada con escarcha\" y \"Brote de sol\" en las recompensas de misiones de los Niveles de \"Ambición de la Bestia\" (incluida la función Repetir). Las bonificaciones específicas son las siguientes:\n·Cuerpo Despertado \"Helot: Catena\": Despertar Espiritual 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%\n·Rueda del destino SSR \"Sumergirse en Carmesí\": Posición superpuesta 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%\n·Rueda del destino SR \"Esperando del Deshielo\": Posición superpuesta 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%\n2,Las \"Bonificaciones de Brotes\" de diferentes Cuerpos Despertados o Ruedas del destino se acumulan entre sí.\n3,En particular, las recompensas de la primera pasada en dificultad locura no se verán afectadas por la \"Bonificación de Brotes\".\n\n<Title:Resonancia: Devorar montañas>\n1,Los Guardianes pueden obtener el \"Corazón Devorador\" completando los logros de la actividad.\n2,Al consumir el \"Corazón Devorador\" y activar la \"Resonancia: Devorar montañas\", los Guardianes se volverán más poderosos en la actividad de juego \"Ambición de la Bestia\", haciendo los desafíos más sencillos.\n\n<Title: Boca gigante de la montaña>\n1,\"Boca gigante de la montaña\" cuenta con tres tiendas de canje, con los siguientes horarios de apertura:\n·\"Ambición devoradora\": Apertura el 13 de julio a las 9:00.\n·\"Espíritu de venganza\": Apertura el 15 de julio a las 9:00.\n·\"Esperanza de resurrección\": Apertura el 17 de julio a las 9:00.\n2,Cada canje consumirá \"Brote helado\"/\"Brote de flor plateada con escarcha\"/\"Brote de sol\" × 750, y se obtendrán aleatoriamente cinco recompensas de objetos de la tienda de canje.\n3,Las recompensas de objetos de cada tienda de canje se dividen en \"Objeto especial\" y \"Objeto normal\". Al reiniciar, se puede restablecer la cantidad Restante de recompensas de Objetos especiales al límite máximo. Las reglas específicas son:\n(1)Primeros 2 reinicios: Cuando los \"Objetos especiales\" no tengan cantidad Restante, los Guardianes pueden elegir reiniciar; tras el reinicio, la cantidad Restante de \"Objetos especiales\" y \"Objetos normales\" se restablecerá al límite máximo. También pueden optar por continuar canjeando; cuando los \"Objetos normales\" tampoco tengan cantidad Restante, será necesario reiniciar para continuar canjeando.\n(2)A partir del 3.er reinicio: Solo se podrá reiniciar cuando los \"Objetos normales\" no tengan cantidad Restante; el reinicio restablecerá la cantidad Restante de \"Objetos normales\" al límite máximo, y los \"Objetos especiales\" ya no se reiniciarán.\n4,Después de las 9:00 del 17 de agosto (GMT+8), los \"Brotes\" Restantes no canjeados serán recuperados a razón de \"Rosa Dorada\" × 40 por unidad. Los Guardianes deben revisar su correo.\n\n<Title: Registro de la fuerza especial>\n1,Durante la actividad, el \"Registro de la fuerza especial: El retorno de Elworth\" estará disponible de forma gratuita. Tras Pasar el \"Registro de la fuerza especial: El retorno de Elworth\", se podrán obtener recompensas como \"Núcleo de plata\" y la Rueda del destino SR de edición limitada \"Esperando del Deshielo\" en las Recompensas de Logros. Las Recompensas de Logros solo estarán disponibles durante el período de la actividad; una vez finalizada la actividad, no se podrán completar ni reclamar.\n2,Tras finalizar la actividad, el progreso de investigación del \"Registro de la fuerza especial: El retorno de Elworth\" se conservará. Si no se desbloqueó el \"Registro de la fuerza especial: El retorno de Elworth\" durante la actividad, aún se podrá desbloquear consumiendo \"Punto de partida real\" × 7 después de que finalice la actividad.\n3,Independientemente de si se está en el período de la actividad o no, tras Pasar el \"Registro de la fuerza especial: El retorno de Elworth\" siempre se podrá obtener la \"Posse: La resolución de las montañas\"."
  },
  Activity_67745_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_67746_ActivityName = {
    Text = "Puerta de los Mil Fenómenos·clon"
  },
  Activity_67746_ActivityPlot = {
    Text = "Nadie sabe cuánto tiempo ha permanecido en silenciosa guardia ante la Puerta de la Pobreza Extrema.\nNunca tuvo la intención de manifestarse en ningún mundo tangible, ni de ser arrastrada por ninguna corriente espacio–temporal.\nAllí, en la Puerta, permaneció imperturbable—\nHasta el momento en que sus ojos se encontraron con los tuyos."
  },
  Activity_67746_ActivityStageEndContent = {
    Text = "El evento ha Terminado. Actualmente, solo \"Eco\" está disponible."
  },
  Activity_67746_ActivityTips = {
    Text = "<Title:Descripción del evento>\n1. Durante el evento, los guardianes podrán recolectar la moneda del evento \"Puntero final\" a través de las actividades limitadas \"Test final\" y \"Recompensas por logros\". \"Puntero final\" podrá canjearse por generosas recompensas en \"Eco\", incluyendo la Rueda del destino SR exclusiva del evento \"Puerta de la Verdad\", Núcleo Puro, Núcleo de Lumen, Fragmentos de Piedra Sabia, Cristal de Mimesis, entre otros.\n2. Durante el evento, al completar las tareas de \"Recompensas por logros\" podrás obtener el avatar exclusivo del evento \"Por la Llave de Plata: \"Tavi\"\", la Rueda del destino SR exclusiva del evento \"Puerta de la Verdad\", Núcleo de plata y una gran cantidad de moneda del evento \"Puntero final\".\n\n<Title:Duración del evento>\n1. Del 3 de noviembre a las 9:00 hasta el 17 de noviembre a las 9:00 (GMT+8), todas las actividades estarán disponibles.\n2. Del 17 de noviembre a las 9:00 hasta el 24 de noviembre a las 9:00 (GMT+8), solo permanecerán disponibles \"Eco\" y \"Recompensas por logros\", el resto de contenidos finalizarán y no podrán ser accedidos.\n\n<Title:Test final>\n1. \"Test final\" contiene 9 etapas, se abre 1 automáticamente cada día.\n2. Cada desafío consumirá 120 puntos de neuropéptido, al desafiar diferentes etapas obtendrás caídas de materiales distintos, además de la moneda del evento \"Puntero final\".\n3. Las etapas de este evento son misiones de materiales de combate directo, ¡una vez superadas podrás repetirlas! Cada \"repetición\" consumirá 120 puntos de neuropéptido.\n4. Por favor, ten en cuenta: al usar la función \"repetición\" no se obtendrá tasa de sincronización.\n\n<Title:Bonificación de Puntero final>\n1. Si los guardianes poseen ciertos Cuerpos Despertados o Ruedas del destino específicas (no es necesario tenerlas activas), obtendrán una bonificación adicional de \"Puntero final\" en las recompensas de las misiones del \"Test final\" (incluyendo repeticiones). Las bonificaciones específicas son las siguientes:\n· Cuerpo Despertado \"\"Tavi\"\": con Despertar Espiritual 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%.\n· Rueda del destino SSR \"Rueda Oculta\": con Posición superpuesta 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%.\n· Rueda del destino SR \"Puerta de la Verdad\": con Posición superpuesta 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%.\n2. Las bonificaciones de \"Puntero final\" de diferentes Cuerpos Despertados o Ruedas del destino se acumulan.\n3. Especialmente, las recompensas por primera vez en dificultad locura no se verán afectadas por la bonificación de \"Puntero final\".\n\n<Title:Eco>\n1. \"Eco\" solo estará disponible del 3 de noviembre a las 9:00 hasta el 24 de noviembre a las 9:00 (GMT+8).\n2. Después del 24 de noviembre a las 9:00 (GMT+8), los \"Punteros finales\" restantes no canjeados se convertirán automáticamente a razón de \"Rosa Dorada*40\" por cada uno, por favor recuerda revisar tu correo para reclamarlos."
  },
  Activity_67746_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_67746_UnlockConditionExplanation = {
    Text = "Se desbloquea tras completar Trama principal 2–9: Normal"
  },
  Activity_67748_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_67749_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_68349_ActivityName = {
    Text = "Más allá de las estrellas · Preventa por tiempo limitado"
  },
  Activity_68349_ActivityTips = {
    Text = "<Title: Más allá de las estrellas · Precompra limitada>\n· La actividad de precompra limitada incluye 8 paquetes, el primero de los cuales puede reclamarse gratuitamente de inmediato. Los paquetes del 2 al 8 solo podrán reclamarse tras comprar \"Más allá de las estrellas · Precompra limitada\".\n· Tras comprar \"Más allá de las estrellas · Precompra limitada\", podrás reclamar inmediatamente la recompensa del segundo paquete; los paquetes siguientes deberán esperar un tiempo determinado antes de poder ser reclamados.\n· La compra de \"Más allá de las estrellas · Precompra limitada\" tiene límite de tiempo, y tras su vencimiento ya no podrá comprarse. Por favor, adquiérelo según convenga."
  },
  Activity_68374_ActivityName = {
    Text = "Caja de regalo del Festival de Invierno"
  },
  Activity_68374_ActivityPlot = {
    Text = "Una caja de regalo proporcionada por los Misaq para la celebración de la Fiesta de Solsticio. Ni el viento ni la escarcha pueden destruir la voluntad de los Misaq de resistir la Fusión. A la luz festiva del fuego, las almas que se apoyan mutuamente protegerán a todos los que se niegan a ceder ante el Destino."
  },
  Activity_68375_ActivityName = {
    Text = "Caja de regalo especial de aniversario"
  },
  Activity_68375_ActivityPlot = {
    Text = "Reformada por la Tecnología de núcleo de plata, Su mirada adopta nuevas formas para acompañarte. En cada momento del último año, ha estado contigo."
  },
  Activity_68405_ActivityName = {
    Text = "Resurrección del Rey de los Dioses"
  },
  Activity_68405_ActivityPlot = {
    Text = "En la oración de deseo infinito, Él despierta brevemente de su largo sueño y dirige una mirada real hacia este mundo aburrido.\nEn la vida eterna, esta mirada es muy breve."
  },
  Activity_68405_ActivityStageEndContent = {
    Text = "Evento finalizado, solo disponible \"Conocimiento del abismo marino\""
  },
  Activity_68405_ActivityTips = {
    Text = "<Title:Descripción de la actividad>\n1. Durante el evento, los guardianes pueden recolectar las monedas de evento \"pensamiento fatigado\", \"pensamiento triste\" y \"pensamiento alegre\" a través de las actividades limitadas \"mirada abismal\" y \"recompensas de logro\". Estas monedas pueden ser utilizadas en \"abismo consciente\" para comprar artículos, incluyendo la rueda de destino SR exclusiva del evento \"trono de piedra grisácea\", núcleo de luz, núcleo puro, astillas de piedra preciosa, cristal mimético, entre otros.\n2. Durante el evento, también podrás obtener recompensas al completar los logros de la actividad, incluyendo el avatar exclusivo del evento \"en nombre de la llave plateada: Turu\", la rueda de destino SR exclusiva del evento \"trono de piedra grisácea\", plata del núcleo y muchas monedas de evento.\n\n<Title:Duración del evento>\n1. Del 30 de diciembre a las 9:00 hasta el 13 de enero a las 9:00 (GMT+8), todas las actividades del evento estarán disponibles.\n2. Del 13 de enero a las 9:00 hasta el 20 de enero a las 9:00 (GMT+8), solo podrás participar en \"abismo consciente\" y las recompensas de logro.\n\n<Title:Mirada abismal>\n1. \"Mirada abismal\" tiene 5 niveles, cada 2 días se desbloqueará 1 nivel automáticamente.\n2. Cada intento consume 120 puntos de neuropep, si tienes éxito obtendrás monedas de evento.\n3. Una vez que completes un nivel, desbloquearás su función de \"repetición\". Ten en cuenta que al usar la función de \"repetición\" no obtendrás tasa de sincronización.\n4. Puedes usar el apoyo de los \"alumnos\" para ayudarte a pasar los niveles más fácilmente.\n\n<Title:Bonificación de pensamiento>\n1. Si el guardián posee ciertos cuerpos de despertar o ruedas de destino específicas (no es necesario tenerlas en batalla), obtendrá una bonificación adicional en las monedas de evento obtenidas en las recompensas de las misiones de \"mirada abismal\". Las bonificaciones específicas son las siguientes:\n· Cuerpo de despertar \"Turu\": afinación 0/1/2/3 o más, bonificación del 20%/30%/40%/50%.\n· Rueda de destino SSR \"Himno del rey divino\": superposición 0/1/2/3 o más, bonificación del 20%/30%/40%/50%.\n· Rueda de destino SR \"Trono de piedra grisácea\": superposición 0/1/2/3 o más, bonificación del 20%/30%/40%/50%.\n2. Las bonificaciones de \"bonificación de pensamiento\" de diferentes cuerpos de despertar o ruedas de destino se suman.\n3. Especialmente, las recompensas por primera vez en dificultad frenética no se ven afectadas por la \"bonificación de pensamiento\".\n\n<Title:Abismo consciente>\n1. \"Abismo consciente\" solo estará disponible del 30 de diciembre a las 9:00 al 20 de enero a las 9:00 (GMT+8).\n2. Después del 20 de enero a las 9:00 (GMT+8), los \"pensamiento fatigado\", \"pensamiento triste\" y \"pensamiento alegre\" restantes serán canjeados por \"billete de rosa dorada*40\" según la proporción de uno por cada moneda, por favor asegúrate de revisar tu correo."
  },
  Activity_68405_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_68406_ActivityName = {
    Text = "Enterrado en la memoria"
  },
  Activity_68406_ActivityPlot = {
    Text = "Las personas entierran profundamente en su memoria aquello que desean y usan una máscara ilusoria para adaptarse al mundo.  ¡Escucha! El grito de lo oculto tras la carne y la piel resuena en la niebla de la memoria.  Vacía tu mente, abandona la carne y recibe a tu yo verdadero.\n"
  },
  Activity_68406_ActivityStageEndContent = {
    Text = "Evento finalizado, actualmente solo disponible \"Consultorio de Neurología\""
  },
  Activity_68406_ActivityTips = {
    Text = "<Title:Resumen del evento>\n1. Durante el evento, los Gardian del secreto pueden conseguir moneda del evento a través del modo de juego de tiempo limitado \"Alivio del miedo\" y las \"Recompensas de logros\". La moneda del evento se puede canjear en la \"Sala de Terapia Neural\" por recompensas de objetos, incluida la Rueda del destino SR exclusiva del evento \"Péndulo Hipnótico\", Piedra filosofal, Núcleo Puro, Núcleo de Lumen y más.\n\n<Title:Duración del evento>\n1. Del 7 de abril a las 9:00 al 21 de abril a las 9:00 (GMT+8), se puede participar en todo el contenido del evento.\n2. Del 21 de abril a las 9:00 al 28 de abril a las 9:00 (GMT+8), solo permanecerán la \"Sala de Terapia Neural\" y las \"Recompensas de logros\"; todo el demás contenido habrá terminado y ya no se podrá acceder a él.\n\n<Title:Alivio del miedo>\n1. \"Alivio del miedo\" contiene 5 fases; se abrirá automáticamente 1 fase cada 2 días.\n2. Cada desafío consume 120 de Morfina, y tener éxito en el desafío otorga moneda del evento.\n3. Al superar una fase, se desbloquea la función \"Reproducir\" para dicha fase. Nota: usar la función \"Reproducir\" no otorga Tasa de sincronización.\n4. Se puede usar el apoyo de la Asociación de Exalumnos para ayudarte a superar las fases con mayor facilidad.\n\n<Title:Bonificación del evento>\n1. Los Gardian del secreto que posean Despertados o Ruedas del destino específicos (no es necesario desplegarlos) pueden obtener bonificaciones de obtención adicionales de \"Informes de diagnóstico\" en las misiones de las fases de \"Alivio del miedo\" (incluido Reproducir). Las bonificaciones específicas son las siguientes:\nDespertado \"Clementine\": Despertar Espiritual 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%\nRueda del destino SSR \"Angustia Velada\": Posición superpuesta 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%\nRueda del destino SR \"Péndulo Hipnótico\": Posición superpuesta 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%\n2. Las bonificaciones de \"Bonificación del evento\" de diferentes Despertados o Ruedas del destino se calculan de forma acumulativa.\n3. En especial, la recompensa por superar por primera vez el desafío de la dificultad locura no se verá afectada por la \"Bonificación del evento\".\n\n<Title:Sala de Terapia Neural>\n1. Cada \"Enviar informe\" consume 1000 \"Informes de diagnóstico\" y otorga al azar cinco recompensas de objetos de la \"Sala de Terapia Neural\".\n2. Las recompensas de objetos en la \"Sala de Terapia Neural\" se dividen en \"Objeto especial\" y \"Objeto normal\". Reiniciar permite restablecer la cantidad restante de recompensas de objetos especiales al límite superior. Las reglas específicas son:\n(1) Los primeros 5 reinicios: cuando no quede cantidad de \"Objeto especial\", los Gardian del secreto pueden optar por reiniciar, restableciendo la cantidad restante de \"Objeto especial\" y \"Objeto normal\" al límite; también pueden optar por continuar canjeando, y cuando no quede cantidad de \"Objeto normal\", será necesario reiniciar para continuar canjeando.\n(2) A partir del 6.º reinicio: los reinicios solo pueden ocurrir cuando no quede cantidad de \"Objeto normal\", restableciendo la cantidad restante de \"Objeto normal\" al límite; el \"Objeto especial\" no se restablecerá.\n3. Después del 28 de abril a las 9:00 (GMT+8), los \"Informes de diagnóstico\" restantes no canjeados se recuperarán a razón de cada uno por \"Rosa Dorada*40\". Gardian del secreto, asegúrate de revisar tu correo."
  },
  Activity_68406_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_68407_ActivityName = {
    Text = "Texto temporal"
  },
  Activity_68407_ActivityPlot = {
    Text = "Texto temporal"
  },
  Activity_68407_ActivityStageEndContent = {
    Text = "Evento finalizado, solo disponible \"Texto temporal\""
  },
  Activity_68407_ActivityTips = {
    Text = [[
<Title:Resumen del Evento>
Texto temporal]]
  },
  Activity_68407_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_68409_ActivityName = {
    Text = "Texto temporal"
  },
  Activity_68409_ActivityPlot = {
    Text = "Texto temporal"
  },
  Activity_68409_ActivityStageEndContent = {
    Text = "Evento finalizado, solo disponible \"Texto temporal\""
  },
  Activity_68409_ActivityTips = {
    Text = [[
<Title:Resumen del Evento>
Texto temporal]]
  },
  Activity_68409_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_68410_ActivityName = {
    Text = "Sombra de la ciudad lluviosa"
  },
  Activity_68410_ActivityPlot = {
    Text = "Un encuentro predestinado aguarda bajo la lluvia húmeda y brumosa. Conoces su nombre y su rostro, y su voz aún te arrulla hasta hacerte sentir en calma. \nPero recuerda—solo los dioses y los demonios están tan desesperados por satisfacer los deseos humanos. \nAdivina. ¿Cuál de ellos es ella?"
  },
  Activity_68410_ActivityStageEndContent = {
    Text = "El evento ha terminado. Ahora solo puedes participar en \"Tesoro de la bruja\"."
  },
  Activity_68410_ActivityTips = {
    Text = "<Title:Resumen del evento>\n1. Durante el evento, los Gardian del secreto pueden conseguir la moneda del evento a través de los modos de juego por tiempo limitado \"Tienda de la Bruja\" y \"Recompensas de logros\". La moneda del evento se puede usar en el \"Tesoro de la Bruja\" para canjearla por recompensas de objetos, entre los que se incluye la Rueda del destino SR limitada del evento \"Sombrero de Bruja de Ala Ancha\", Piedra filosofal, Núcleo Puro y Núcleo de lumen.\n2. Durante el evento, \"Registro de despacho especial: Sombra de Pueblo de Reini\" estará abierto de forma gratuita, ¡y completar los logros de la actividad también te permitirá obtener el avatar limitado del evento \"Por la Llave de Plata: Daffodil\"!\n\n<Title:Duración del evento>\n1. Desde las 9:00 del 24 de febrero hasta las 9:00 del 10 de marzo (GMT+8), todos los contenidos del evento estarán disponibles para participar.\n2. Desde las 9:00 del 10 de marzo hasta las 9:00 del 17 de marzo (GMT+8), solo el \"Tesoro de la Bruja\" y las \"Recompensas de logros\" seguirán disponibles; los demás contenidos habrán finalizado y no estarán disponibles.\n\n<Title:Tienda de la Bruja>\n1. \"Tienda de la Bruja\" contiene 5 niveles, y se abrirá 1 automáticamente cada 2 días.\n2. Cada desafío consume 120 de Morfina, y superar los desafíos con éxito otorgará moneda del evento.\n3. Tras superar el nivel, se desbloquea la función \"Revisitar\" de dicho nivel. Nota: Usar la función \"Revisitar\" no otorgará Tasa de sincronización.\n4. Puedes usar la ayuda de Exalumnos para superar los niveles más fácilmente.\n\n<Title:Bonificaciones del evento>\n1. Los Gardian del secreto que posean Despertados o Ruedas del destino específicos (no es necesario desplegarlos) pueden otorgar bonificaciones de obtención adicionales (incluido Revisitar) para \"Cráneo de Bestia Pálida\", \"Cráneo de Bestia Sombría\" y \"Cráneo de la Bestia Carmesí\" en las recompensas de misión de la \"Tienda de la Bruja\". Las bonificaciones específicas son las siguientes:\nDespertado \"Davendale\": Despertar Espiritual 0/1/2/3 o superior, bonificación: 20%/30%/40%/50%\nRueda del destino SSR \"Colección más preciada\": Posición de acumulación 0/1/2/3 o superior, bonificación: 20%/30%/40%/50%\nRueda del destino SR \"Sombrero de Bruja de Ala Ancha\": Posición de acumulación 0/1/2/3 o superior, bonificación: 20%/30%/40%/50%\n2. Las \"Bonificaciones del evento\" de diferentes Despertados o Ruedas del destino se calculan de forma acumulativa.\n3. Específicamente, las recompensas de primera superación de los desafíos en dificultad Locura no se verán afectadas por las \"Bonificaciones del evento\".\n\n<Title:Tesoro de la Bruja>\n1. Hay tres \"Tesoros de la Bruja\", que se abrirán en las siguientes fechas:\n\"Deleite del consuelo\": 9:00 del 24 de febrero ~ 9:00 del 17 de marzo.\n\"Secretos grandiosos\": 9:00 del 26 de febrero ~ 9:00 del 17 de marzo.\n\"Mercancías preciadas\": 9:00 del 28 de febrero ~ 9:00 del 17 de marzo.\n2. Cada canje consume 750 \"Cráneo de Bestia Pálida\"/\"Cráneo de Bestia Sombría\"/\"Cráneo de la Bestia Carmesí\", y se obtienen al azar cinco recompensas de objetos del tesoro.\n3. Las recompensas de objetos de cada tesoro se dividen en \"Objeto especial\" y \"Objeto normal\", y reiniciar permite restablecer al límite la cantidad restante de recompensas de objetos especificados. Las reglas específicas son:\n(1) Durante los primeros 2 reinicios: cuando no quede cantidad restante de \"Objeto especial\", los Gardian del secreto pueden optar por reiniciar, lo que restablecerá al límite la cantidad restante de \"Objeto especial\" y \"Objeto normal\"; también pueden optar por continuar canjeando. Cuando tampoco quede cantidad restante de \"Objeto normal\", será necesario reiniciar para continuar canjeando.\n(2) A partir del 3.er reinicio: solo se puede reiniciar cuando no quede cantidad restante de \"Objeto normal\", y se restablecerá al límite la cantidad restante de \"Objeto normal\"; \"Objeto especial\" ya no se reiniciará.\n\n<Title:Registro de despacho especial>\n1. Durante el evento, \"Registro de despacho especial: Sombra de Pueblo de Reini\" estará abierto de forma gratuita.\n2. Una vez finalizado el evento, se conservará el progreso de investigación de \"Registro de despacho especial: Sombra de Pueblo de Reini\". Si no se desbloqueó durante el evento, aún se podrá desbloquear después del evento consumiendo \"Punto de partida real\"*7.\n3. Independientemente de si es durante el evento o no, superar \"Registro de despacho especial: Sombra de Pueblo de Reini\" siempre otorgará \"Posse: Forma verdadera de la niebla\"."
  },
  Activity_68410_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_68411_ActivityName = {
    Text = "Texto temporal"
  },
  Activity_68411_ActivityPlot = {
    Text = "Texto temporal"
  },
  Activity_68411_ActivityStageEndContent = {
    Text = "Evento finalizado, solo disponible \"Texto temporal\""
  },
  Activity_68411_ActivityTips = {
    Text = [[
<Title:Resumen del Evento>
Texto temporal]]
  },
  Activity_68411_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_70438_ActivityName = {
    Text = "Uma Nya Nya Rate"
  },
  Activity_70438_ActivityPlot = {
    Text = "Se acerca el Festival de Oración Anual, y todos están enfocados en los preparativos de la celebración, nadie presta atención al rincón donde una mancha oscura comienza a moverse lentamente, y el pequeño prisionero se transforma en líquido escapando de su jaula.\nCon las grietas brillantes de las dimensiones, el pelotón negro comienza a dividirse... ¡una vasta mar de gatos negros está devorando todo el campus!\nAl principio quieres ignorarlo, sería mejor dejar que el personal escolar se encargara de este extraño incidente.\nPero al ver que dejan caer núcleos plateados y cupones dorados, cambias de opinión."
  },
  Activity_70438_ActivityTips = {
    Text = "<Title:Descripción del evento>\n¡El evento de juego \"Uma Nya Nya Rate\" está disponible por tiempo limitado! Durante el evento, los Guardianes pueden golpear a los gatos del campus en \"Danza Caótica de Gatos\" y obtener grandes cantidades de Núcleos de plata y vales de Rosa Dorada.\n\n<Title:Duración del evento>\nDel 24 de enero a las 9:00 al 5 de febrero a las 9:00 (GMT+8). Durante el evento, se pueden jugar las fases de \"Danza Caótica de Gatos\" desbloqueadas cada día. Las fases finalizadas no se pueden repetir.\n\n<Title:Danza Caótica de Gatos>\n1. \"Danza Caótica de Gatos\" tiene un total de 12 fases. Cada día se abren fases diferentes y las fases finalizadas no se pueden repetir.\n2. Cada desafío no consume Menophin, y al completar cada fase se obtendrán Núcleos Puros, Núcleos de plata y vales de Rosa Dorada.\n3. En estas fases no se puede utilizar la asistencia de Alumni.\n4. En las fases diarias, cada Despertado solo puede participar una vez.\n5. Las fases diarias requieren reinos específicos para los desafíos:\n24 de enero: Reino del Caos\n25 de enero: Reino del Aequor\n26 de enero: Reino de Caro\n27 de enero: Ultra Reino\n28 de enero: Sin restricciones\n29 de enero: Sin restricciones\n30 de enero: Reino del Caos y Reino del Aequor\n31 de enero: Reino de Caro y Ultra Reino\n1 de febrero: Reino del Caos y Reino de Caro\n2 de febrero: Reino del Aequor y Ultra Reino\n3 de febrero: Reino del Caos y Ultra Reino\n4 de febrero: Reino de Caro y Reino del Aequor"
  },
  Activity_70438_BannerText = {
    Text = "¡Evento por tiempo limitado ya disponible!"
  },
  Activity_71095_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_71095_ActivityTips = {
    Text = "<Title:Condiciones de participación>\nCompleta \"Operación de investigación\" 2–9 (Normal) para participar.\n<Title:Evento de investigación>\nDurante el período del evento, se lanzará diariamente un nuevo evento de investigación de \"La magia de la historia\". Los Guardián pueden desbloquear e investigar sin consumir inventario. Tras completar el evento de investigación, se pueden obtener recompensas como Núcleo Puro, Medalla de investigación y Experiencia del Guardián de Secretos.\nDespués de que termine el evento, el progreso de investigación de \"La magia de la historia\" se conservará. Los Guardián pueden consumir Perla de erosión en el Registro de la fuerza especial para desbloquear investigaciones sin completar. Completar eventos de investigación sin completar durante el período del evento también otorgará recompensas consistentes con las del evento.<Title:Recompensas por tiempo limitado>\nHabrá recompensas por tiempo limitado durante el evento. ¡Los Guardián pueden obtener Núcleo Puro, Piedra Filosofal y Plata tras superar \"La magia de la historia\" (modo Normal) y completar sus eventos de investigación! Las recompensas por tiempo limitado solo están disponibles durante el período del evento y no se pueden completar ni reclamar después de que termine el evento."
  },
  Activity_71097_ActivityName = {
    Text = "Texto temporal"
  },
  Activity_71097_ActivityPlot = {
    Text = "Texto temporal"
  },
  Activity_71097_ActivityStageEndContent = {
    Text = "Evento finalizado, solo disponible \"Texto temporal\""
  },
  Activity_71097_ActivityTips = {
    Text = [[
<Title:Resumen del Evento>
Texto temporal]]
  },
  Activity_71097_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_71098_ActivityName = {
    Text = "Medio paso de distancia · Réplica"
  },
  Activity_71098_ActivityPlot = {
    Text = "Ella siempre va un paso por delante del mundo.\nUn paso, dos pasos—sus huellas iluminan el camino para todos.\nPero los necios olvidan con demasiada facilidad:\nLa distancia entre la genialidad y la locura\nes de apenas medio paso."
  },
  Activity_71098_ActivityStageEndContent = {
    Text = "El evento ha Terminado. Actualmente, solo \"Enseñanzas del Maestro\" está disponible."
  },
  Activity_71098_ActivityTips = {
    Text = "<Title:Descripción del evento>\nDurante el evento, los Guardianes podrán recolectar la moneda de evento «Piezas de muñeca» a través de las actividades limitadas «Puerta de la Nada» y «Recompensas por Logros». Las «Piezas de muñeca» pueden intercambiarse por recompensas en «Enseñanzas del Maestro», incluyendo la rueda de destino SR exclusiva del evento «Bastón del Pastor», Núcleos de Lumen, Núcleo Puro, Fragmentos de Piedra Sabia, Cristales de Mimesis y otros.\n\n<Title:Puerta de la Nada>\n1. «Puerta de la Nada» contiene 9 misiones de materiales en las que no es necesario explorar, solo combatir, y se abre 1 por día.\n2. Cada desafío consume 120 puntos de neuropéptido, y al tener éxito se obtendrán materiales de entrenamiento y moneda de evento.\n3. Tras completar una misión, se desbloqueará su función «Repetición». Nota: al usar la función «Repetición», no se obtendrá tasa de sincronización.\n4. Puedes usar el apoyo de los Alumnis para ayudarte a pasar las misiones más fácilmente.\n\n<Title:Bonificación de Piezas de muñeca>\n1. Cuando los Guardianes posean ciertos Despertados o Ruedas de Destino específicos (no es necesario tenerlos en batalla), las «Piezas de muñeca» obtenidas en las misiones de «Puerta de la Nada» recibirán bonificaciones adicionales (incluyendo repetición), las bonificaciones específicas son las siguientes:\n· Cuerpo Despertado «Doll: Infierno»: con Despertar Espiritual 0/1/2/3 o más, bonificación del 20%/30%/40%/50%.\n· Rueda de Destino SSR «Títere del Vacío»: con Posición superpuesta 0/1/2/3 o más, bonificación del 20%/30%/40%/50%.\n· Rueda de Destino SR «Bastón del Pastor»: con Posición superpuesta 0/1/2/3 o más, bonificación del 20%/30%/40%/50%.\n2. Las bonificaciones de «Bonificación de Piezas de muñeca» de diferentes Despertados o Ruedas de Destino se suman.\n3. Especialmente, las recompensas por primera vez en dificultad Locura no se ven afectadas por las bonificaciones anteriores.\n\n<Title:Enseñanzas del Maestro>\n1. Cada «Intercambio de Piezas» consumirá 750 «Piezas de muñeca», y obtendrás aleatoriamente 5 recompensas entre los artículos de «Enseñanzas del Maestro».\n2. Las recompensas de «Enseñanzas del Maestro» se dividen en dos tipos: «Objeto especial» y «Objeto normal». Al reiniciar, la cantidad restante de «Objeto especial» se restablecerá al máximo. Las reglas específicas son las siguientes:\n(1) Primeros 5 reinicios: cuando ya no haya «Objeto especial» disponibles, el Guardián podrá elegir reiniciar, lo que restablecerá la cantidad restante de «Objeto especial» y «Objeto normal» al máximo; también puede elegir continuar intercambiando, y cuando ya no haya «Objeto normal» disponibles, deberá reiniciar para continuar intercambiando.\n(2) A partir del sexto reinicio: solo podrá reiniciar cuando ya no haya «Objeto normal» disponibles, el reinicio restablecerá la cantidad restante de «Objeto normal» al máximo, pero ya no se restablecerán los «Objeto especial».\n\n<Title:Duración del evento>\n1. Del 16 de junio a las 9:00 al 30 de junio a las 9:00 (GMT+8), todas las actividades mencionadas en la descripción del evento estarán disponibles.\n2. Del 30 de junio a las 9:00 al 7 de julio a las 9:00 (GMT+8), solo permanecerán disponibles «Enseñanzas del Maestro» y «Recompensas por Logros», el resto de actividades finalizarán y ya no podrán participarse.\n3. Tras las 9:00 del 7 de julio (GMT+8), las «Piezas de muñeca» no canjeadas se convertirán a razón de 40 Rosa Dorada por pieza. Por favor, asegúrate de revisar tu correo, Guardianes."
  },
  Activity_71098_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_71100_ActivityName = {
    Text = "Resurrección del Rey de los Dioses"
  },
  Activity_71100_ActivityPlot = {
    Text = "En la oración de deseo infinito, Él despierta brevemente de su largo sueño y dirige una mirada real hacia este mundo aburrido.\nEn la vida eterna, esta mirada es muy breve."
  },
  Activity_71100_ActivityStageEndContent = {
    Text = "Evento finalizado, solo disponible \"Conocimiento del abismo marino\""
  },
  Activity_71100_ActivityTips = {
    Text = "<Title:Descripción de la actividad>\n1. Durante la actividad, los guardianes podrán recolectar las monedas de evento \"Pensamientos cansados\", \"pensamiento triste\" y \"pensamiento alegre\" a través de las actividades limitadas \"mirada abismal\" y \"recompensas de logros\". Estas monedas pueden ser utilizadas en \"Abismo del mar de la percepción\" para comprar artículos, incluyendo la Rueda del destino SR exclusiva del evento \"trono de piedra verde\", Núcleo de Lumen, Núcleo Puro, Fragmentos de Piedra Sabia y Cristal de Mimesis, entre otros.\n2. Durante la actividad, también podrás obtener recompensas al completar logros de evento, incluyendo el avatar exclusivo \"con la Llave de plata: Caecus\", la Rueda del destino SR exclusiva \"trono de piedra verde\", Plata y muchas monedas de evento.\n\n<Title:Duración del evento>\n1. Del 30 de diciembre a las 9:00 hasta el 13 de enero a las 9:00 (GMT+8), todas las actividades del evento estarán disponibles.\n2. Del 13 de enero a las 9:00 hasta el 20 de enero a las 9:00 (GMT+8), solo estará disponible \"Abismo del mar de la percepción\" y las recompensas de logros.\n\n<Title:Mirada abismal>\n1. \"Mirada abismal\" tiene 5 etapas, las cuales se desbloquean automáticamente cada 2 días.\n2. Cada intento consume 120 éxtasis, y al superar la etapa obtendrás monedas de evento.\n3. Al completar una etapa, se desbloquea la función \"repetición\" de dicha etapa. Ten en cuenta que al usar la función \"repetición\" no se obtiene tasa de sincronización.\n4. Puedes usar el apoyo de los compañeros de la asociación de exalumnos para superar las etapas con mayor facilidad.\n\n<Title:Bonificación de pensamientos>\n1. Si el guardián posee ciertos Cuerpos Despertados o Ruedas del destino (no es necesario tenerlos activados), obtendrá una bonificación adicional en las monedas de evento obtenidas en las recompensas de las misiones de \"mirada abismal\". Las bonificaciones específicas son las siguientes:\nCuerpo Despertado \"Tulu\": Despertar Espiritual 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%.\nRueda del destino SSR \"Himno al Dios-Rey\": Apilamiento 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%.\nRueda del destino SR \"trono de piedra verde\": Apilamiento 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%.\n2. Las bonificaciones \"bonificación de pensamientos\" de diferentes Cuerpos Despertados o Ruedas del destino se suman.\n3. Especialmente, las recompensas por primera vez en dificultad Locura no se ven afectadas por la \"bonificación de pensamientos\".\n\n<Title:Abismo del mar de la percepción>\n1. \"Abismo del mar de la percepción\" solo estará disponible del 30 de diciembre a las 9:00 al 20 de enero a las 9:00 (GMT+8).\n2. Después del 20 de enero a las 9:00 (GMT+8), las monedas \"Pensamientos cansados\", \"pensamiento triste\" y \"pensamiento alegre\" restantes serán canjeadas a razón de \"Rosa Dorada *40 por canje\". Por favor, recuerda revisar tu correo."
  },
  Activity_71100_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_71101_ActivityName = {
    Text = "Texto temporal"
  },
  Activity_71101_ActivityPlot = {
    Text = "Texto temporal"
  },
  Activity_71101_ActivityStageEndContent = {
    Text = "Evento finalizado, solo disponible \"Texto temporal\""
  },
  Activity_71101_ActivityTips = {
    Text = [[
<Title:Resumen del Evento>
Texto temporal]]
  },
  Activity_71101_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_71102_ActivityName = {
    Text = "Magia de la historia·Reproducción"
  },
  Activity_71102_ActivityPlot = {
    Text = "Las tareas asignadas por la muñeca nunca son simples.\nIncluso si ella ha recordado varias veces a todos \"diviértanse\", ¿cómo puede el guardián no estar asustado al llevar por primera vez un grupo de despertadores a salir?\nPero, recuerda \"divertirse\""
  },
  Activity_71102_ActivityStageEndContent = {
    Text = "Evento finalizado, solo disponible \"Tienda de guiones mágicos\""
  },
  Activity_71102_ActivityTips = {
    Text = "<Title:Resumen del evento>\n1. ¡El evento de jugabilidad \"La magia de la historia\" regresa por tiempo limitado! ¡Los Guardianes pueden acceder a la \"Tienda de guiones mágicos\" y \"Recompensas de logros\" para obtener la Rueda del destino exclusiva del evento \"Magia de 35 mm\" y el avatar exclusivo del evento \"Por la Llave de Plata: Lily\" una vez más!\n2. Durante el evento, \"Operación Especial: La magia de la historia\" estará disponible con acceso gratuito por tiempo limitado.\n\n<Title:Duración del evento>\n1. Del 3 de junio, 9:00 al 17 de junio, 9:00 (GMT+8), se puede participar en todo el contenido de la introducción del evento.\n2. Del 17 de junio, 9:00 al 24 de junio, 9:00 (GMT+8), solo la \"Tienda de guiones mágicos\" y las \"Recompensas de logros\" permanecerán accesibles; el resto del contenido habrá terminado y no se podrá participar.\n\n<Title:Misterio del guion>\n1. \"Misterio del guion\" consta de 9 niveles de materiales, con un nivel desbloqueándose automáticamente cada día. Tras desbloquearse, debes pasar el nivel de Operación Especial anterior para desafiarlo.\n2. Cada desafío consume 60 puntos de Morfina. Los desafíos exitosos te recompensan con la moneda del evento \"Inspiración errante\" y materiales de cultivo. Pasar los niveles de materiales en este evento admite recreación.\n3. Puedes usar el apoyo de Alumni y \"Resonancia: valor de fase del Director\" para pasar los niveles más fácilmente.\n\n<Title:Bonificación de Inspiración>\n1. Los Guardianes con Cuerpos Despertados o Ruedas del destino específicos (no se requieren en la Formación) obtienen bonificaciones adicionales de obtención de \"Inspiración errante\" en las recompensas de tarea de \"Misterio del guion\" (incluyendo recreación). Las bonificaciones específicas son las siguientes:\nCuerpo Despertado \"Lily\": Despertar Espiritual 0/1/2/3 y superior, bonificación 20%/30%/40%/50%\nRueda del destino SSR \"Transgresión del Sufrimiento\": Acumulación 0/1/2/3 y superior, bonificación 20%/30%/40%/50%\nRueda del destino SR \"Magia de 35 mm\": Acumulación 0/1/2/3 y superior, bonificación 20%/30%/40%/50%\n2. Las \"Bonificaciones de Inspiración\" de diferentes Cuerpos Despertados o Ruedas del destino se acumulan.\n\n<Title:Resonancia: valor de fase del Director>\n1. Los Guardianes pueden adquirir \"Corazón de la interpretación\" completando logros del evento.\n2. Consumir \"Corazón de la interpretación\" para activar \"Resonancia: valor de fase del Director\" hace a los Guardianes más fuertes en la jugabilidad del evento \"Misterio del guion\" y \"Operación Especial: La magia de la historia,\" y mejora las recompensas de \"Inspiración errante\" y Tasa de sincronización obtenidas tras completar los desafíos de \"Misterio del guion\".\n\n<Title:Recompensas de logros>\n1. Completar tareas de logros otorga el avatar exclusivo del evento \"Por la Llave de Plata: Lily,\" la moneda del evento \"Inspiración errante,\" y Plata.\n2. Incluye 25 tareas: pasar cada nivel de \"Misterio del guion\" una vez, usar cada equipo de Reino para pasar \"Misterio del guion\" 1/2 veces, pasar cada evento de investigación en \"Operación Especial: La magia de la historia\" una vez, y completar todos los logros del evento.\n\n<Title:Operación Especial>\n1. Durante el evento, \"Operación Especial: La magia de la historia\" se puede desbloquear de forma gratuita.\n2. En \"Operación Especial: La magia de la historia,\" los Guardianes desafiarán usando una configuración de equipo especial que incluye el preset de historia \"Lily.\"\n\n<Title:Compensación de Renacimiento>\n1. Los Guardianes que previamente desbloquearon \"Operación Especial: La magia de la historia\" recibirán una compensación de \"Inspiración errante\" *1000 al volver a desbloquear durante este evento de Renacimiento.\nLos Guardianes que previamente obtuvieron el avatar exclusivo del evento \"Por la Llave de Plata: Lily\" convertirán automáticamente cualquier recompensa repetida en \"Inspiración errante\" *3000.\nLos Guardianes que previamente obtuvieron el material de activación de Resonancia \"Corazón de la interpretación\" convertirán automáticamente cada \"Corazón de la interpretación\" adicional obtenido en \"Rosa Dorada\" *5000.\n"
  },
  Activity_71102_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_71325_ActivityName = {
    Text = "Poema Anónimo"
  },
  Activity_71325_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"Poema Anónimo\", los Guardianes pueden usar equipos predefinidos del sistema que incluyen a Horla para experimentar los niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se permiten ajustes a los Cuerpos Despertados en la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío del nivel por primera vez, los jugadores pueden reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_71329_ActivityName = {
    Text = "La Flor de Lodo"
  },
  Activity_71329_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"La Flor de Lodo\", los Guardianes del secreto pueden usar equipos predefinidos del sistema que incluyen a Lily para experimentar niveles designados de forma ilimitada.\nAl jugar los niveles del evento, no se permiten ajustes en los Cuerpos Despertados de la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío del nivel por primera vez, los jugadores pueden reclamar recompensas de prueba en la interfaz del evento."
  },
  Activity_71743_ActivityName = {
    Text = "La Bruja Cazacraneos"
  },
  Activity_71743_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"La Bruja Cazacraneos\", los Guardianes del secreto pueden usar equipos predefinidos del sistema que incluyen a Daffodil para experimentar niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se permiten ajustes en los Cuerpos Despertados de la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío del nivel por primera vez, los jugadores pueden reclamar recompensas de prueba en la interfaz del evento."
  },
  Activity_71744_ActivityName = {
    Text = "Obispo de Misericordia"
  },
  Activity_71744_ActivityTips = {
    Text = "<Title:Reglas del evento>\n Durante el evento \"Obispo de Misericordia\", los Guardianes pueden usar la formación preestablecida del sistema que incluye a Salvador para experimentar niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se puede ajustar el Cuerpo Despertado en la formación. \n<Title:Recompensas del evento>\n Tras completar el desafío de nivel por primera vez, puedes reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_71745_ActivityName = {
    Text = "La Dama Carmesí"
  },
  Activity_71745_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"La Dama Carmesí\", los Guardianes pueden usar el equipo predefinido del sistema que contiene a Sorel para experimentar los niveles designados de forma ilimitada.\nLos Cuerpos Despertados en la Formación no se pueden ajustar durante los niveles del evento.\n<Title:Recompensas del evento>\nTras completar un desafío de nivel por primera vez, se puede reclamar una recompensa de demostración en la interfaz del evento."
  },
  Activity_71746_ActivityName = {
    Text = "Dama de las profundidades"
  },
  Activity_71746_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"La Dama de las Profundidades\", los Guardianes pueden usar el equipo preestablecido del sistema que contiene a Murphy para experimentar etapas designadas de forma indefinida.\nLos Cuerpos Despertados en la Formación no se pueden ajustar durante las etapas del evento.\n<Title:Recompensas del evento>\nTras completar el desafío de etapa por primera vez, se puede reclamar una recompensa de demostración en la interfaz del evento."
  },
  Activity_71747_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_71982_ActivityName = {
    Text = "Resonancia del Alma"
  },
  Activity_71982_ActivityPlot = {
    Text = "Llegas a la oficina del director, solo para descubrir que la sala está vacía. Parece que la carta era solo una broma.\nJusto cuando estás a punto de irte, vislumbras una exquisita caja de regalo en la esquina de tu campo de visión, con una nota adjunta — Para mi amado/a."
  },
  Activity_71983_ActivityName = {
    Text = "Vigilar el regalo del destino"
  },
  Activity_71983_ActivityPlot = {
    Text = "Un chasquido resuena en la silenciosa habitación. Cuando te acercas a investigar, la ventana abierta revela que el \"Invitado indeseado\" ya se ha marchado.\nLa cálida luz del sol cae sobre una caja de regalo adicional en el escritorio, cuya elegante caligrafía brilla con luz plateada — Que el Destino te Bendiga por siempre."
  },
  Activity_72101_ActivityName = {
    Text = "Inversión de fase"
  },
  Activity_72101_ActivityPlot = {
    Text = "\"¡Quiero que todos jueguen a la Carta de Cartas Wanxiang!\"\nUn visitante de otro espacio-temporal entró en el espacio de Fase de Duelo debido a un accidente, transformándolo en algo muy diferente a su forma original.\nPara revertir el espacio nuevamente, los Guardianes del Secreto de diferentes espacios-temporales deben decidir quién es el más fuerte y desafiar a este visitante."
  },
  Activity_72101_ActivityTips = {
    Text = "<Title:Resumen del evento>\n1. Durante el evento, los Gardian del secreto pueden completar logros en las \"Recompensas de logros\" participando en la \"Fase de Duelo\" y recibir \"Bellota mágica\".\n2. Las \"Bellota mágica\" se pueden canjear por jugosas recompensas en el \"Giro Espectacular\", incluidos el avatar exclusivo del evento \"Giro inverso: Carta universal\", 10 expresiones exclusivas del evento, \"Remanente destrozado\", \"Remanente estelar\", etc.\n3. ¡Durante el evento, \"Multienlace: Giro inverso\" estará abierto de forma gratuita!\n4. Durante el evento, para los Gardian del secreto que hayan superado \"Multienlace: Giro inverso: Visitantes de otro mundo\", el fondo de batalla de la \"Fase de Duelo\" se sustituirá temporalmente por \"Giro inverso: Espacio consciente\".\n\n<Title:Recompensas de logros>\n1. Las \"Recompensas de logros\" incluyen logros de victoria de \"Despertado\", logros de victoria de \"Rueda del destino\", logros de victoria de \"Posse\" y logros de jugar cartas; los Gardian del secreto pueden recibir \"Bellota mágica\" completando logros.\n2. En la \"Fase de Duelo\", usa Despertados de diferentes profesiones; cada 25 cartas jugadas ganarás 30 \"Bellota mágica\". El logro de \"jugar cartas\" de cada profesión se puede completar hasta 80 veces.\n3. Logros de \"Despertado\": cada \"Despertado\" puede ganar 10 \"Bellota mágica\" al completar 1/3/6/10 victorias en la \"Fase de Duelo\".\n4. Logros de \"Rueda del destino\": cada \"Rueda del destino\" puede ganar 10 \"Bellota mágica\" al completar 1/3/6 victorias en la \"Fase de Duelo\".\n5. Logros de \"Posse\": cada \"Posse\" puede ganar 10 \"Bellota mágica\" al completar 1/3/6 victorias en la \"Fase de Duelo\".\n6. Los \"Despertados\", \"Ruedas del destino\" y \"Posse\" desbloqueados temporalmente mediante temas centrales contabilizarán con normalidad las victorias y las cartas jugadas durante el evento, pero las recompensas correspondientes solo se podrán reclamar tras obtener el \"Despertado\", \"Rueda del destino\" o \"Posse\" respectivo.\n\n<Title:Giro Espectacular>\n1. Los Gardian del secreto acumulan \"Bellota mágica\" para recibir las recompensas correspondientes; acumular 2500 \"Bellota mágica\" otorga todas las recompensas centrales, ¡y acumular 5000 \"Bellota mágica\" te permite reclamar todas las recompensas!\n2. Tras superar \"Giro inverso: Visitantes de otro mundo\", se desbloquean las recompensas por acumular 100-900 \"Bellota mágica\", y tras superar \"Giro inverso: El momento de reversión del infinito\", se desbloquean las recompensas por acumular 1000-5000 \"Bellota mágica\".\n\n<Title:Multienlace>\n1. Durante el evento, \"Multienlace: Giro inverso\" estará abierto de forma gratuita.\n2. Durante el evento, \"Giro inverso: Voluntad absoluta\" requiere acumular 1000 \"Bellota mágica\" para desbloquearse.\n3. Tras el evento, se conservará el progreso de investigación de \"Multienlace: Giro inverso\". Si \"Multienlace: Giro inverso\" no se ha desbloqueado durante el evento, se podrá seguir desbloqueando tras el evento consumiendo \"Punto de partida real\" *3.\n4. Independientemente de si es durante el evento o no, superar \"Multienlace: Giro inverso\" otorga \"Posse: Puerta de la Taberna\".\n\n<Title:Duración del evento>\nEste evento solo estará disponible del 18 de marzo a las 9:00 al 1 de abril a las 9:00 (GMT+8). Tras el 1 de abril a las 9:00 (GMT+8), el evento finalizará. ¡Recuerda reclamar las recompensas en \"Giro Espectacular\" antes de que termine el evento!"
  },
  Activity_72101_BannerText = {
    Text = "¡Evento por tiempo limitado ya disponible!"
  },
  Activity_72101_UnlockConditionExplanation = {
    Text = "Completar \"Operación\" 3-2 · Normal Desbloqueado"
  },
  Activity_73680_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_73680_ActivityPlot = {
    Text = "Después de la compra, \"fusión·dor\" se puede activar\n<BlueQuality: Profundización de la personalidad +4, desbloquear sobreexaltación>"
  },
  Activity_73681_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_73681_ActivityPlot = {
    Text = "Después de la compra, \"Fusión·Dor\" se puede activar <BlueQuality:Iluminar 3>"
  },
  Activity_73879_ActivityName = {
    Text = "Alineación de las estrellas · Réplica"
  },
  Activity_73879_ActivityPlot = {
    Text = "El momento de la alineación de las estrellas está por llegar, las primeras vibraciones en su vientre se sienten como un tambor.\nLos pesares de las noches oscuras que la atormentaron durante años están a punto de llegar a su fin, acompañados por el llanto de inumerables creyentes.\nDesde su @1 oscuridad @2, la gran @3 descenderá al mundo"
  },
  Activity_73879_ActivityStageEndContent = {
    Text = "La actividad ha terminado, actualmente solo puedes participar en \"eclosión del embrión sagrado\""
  },
  Activity_73879_ActivityTips = {
    Text = "<Title:Descripción del evento>\n1. Durante el evento, los guardianes podrán recolectar tres tipos de \"embriones\" a través del modo temporal \"Útero oscuro\" y las \"Recompensas por logro\". Estos embriones podrán canjearse por recompensas en objetos dentro de \"Eclosión del feto sagrado\", incluyendo la rueda de destino SR exclusiva del evento \"Sueño bajo el glaciar\", núcleo puro, núcleo de luz, Fragmentos de La Sabia, cristal de mimetismo, entre otros.\n2. Durante el evento, completar las tareas de \"Recompensas por logro\" permitirá obtener el retrato exclusivo del evento \"En nombre de la llave plateada: Murphy\", la rueda de destino SR exclusiva del evento \"Sueño bajo el glaciar\" y una gran cantidad de \"embriones\".\n\n<Title:Duración del evento>\n1. Del 10 al 24 de marzo a las 9:00 (GMT+8), todas las actividades estarán disponibles.\n2. Del 24 de marzo a las 9:00 al 31 de marzo a las 9:00 (GMT+8), solo permanecerán disponibles \"Eclosión del feto sagrado\" y \"Recompensas por logro\", el resto de contenidos finalizarán y ya no serán accesibles.\n\n<Title:Útero oscuro>\n1. \"Útero oscuro\" contiene 7 etapas, abriéndose una automáticamente cada día.\n2. Cada desafío consumirá 120 puntos de neuropéptido, y al superarlo se obtendrán las monedas del evento \"Embriones sin conocimiento\", \"Embriones sin deseo\" y \"Embriones insaciables\".\n3. Al completar una etapa, se desbloqueará su función de \"Repetición\". Por favor, ten en cuenta que al usar la función \"Repetición\" no se obtendrá tasa de sincronización.\n4. Puedes usar la ayuda de los Alumnis para facilitar el paso de las etapas.\n5. Al completar cualquier dificultad de una etapa, se desbloqueará la dificultad \"Locura\". Al superar por primera vez la dificultad \"Locura\" se obtendrá una generosa recompensa en monedas del evento.\n6. Por favor, ten en cuenta que la dificultad \"Locura\" no consume neuropéptido, no permite repetición y al repetir el desafío tras el primer paso ya no se obtendrán recompensas en monedas del evento.\n\n<Title:Bonificación de embriones>\n1. Cuando los guardianes posean ciertos cuerpos despiertos o ruedas de destino (no es necesario tenerlos activados), se obtendrá una bonificación adicional en la obtención de \"Embriones sin conocimiento\", \"Embriones sin deseo\" y \"Embriones insaciables\" como recompensa en las misiones de las etapas de \"Útero oscuro\" (incluyendo la repetición). Las bonificaciones específicas son las siguientes:\n· Cuerpo despierto \"Murphy\": Despertar Espiritual 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%\n· Rueda de destino SSR \"Nacimiento secreto\": Superposición 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%\n· Rueda de destino SR \"Sueño bajo el glaciar\": Superposición 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%\n2. Las bonificaciones de \"Bonificación de embriones\" de distintos cuerpos despiertos o ruedas de destino se acumulan.\n3. Especialmente, las recompensas por primera superación de la dificultad \"Locura\" no se verán afectadas por la \"Bonificación de embriones\".\n\n<Title:Eclosión del feto sagrado>\n1. \"Eclosión del feto sagrado\" solo estará disponible del 10 al 31 de marzo a las 9:00 (GMT+8).\n2. Tras las 9:00 del 31 de marzo (GMT+8), los \"embriones\" restantes que no hayan sido canjeados se reciclarán a razón de \"Vale de Rosa Dorada*40\" por cada uno. Por favor, recuerda revisar tu correo para recibir la compensación."
  },
  Activity_73879_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_74213_ActivityName = {
    Text = "Homenaje al Recuerdo del Viaje · Cápítulo de las Estrellas I"
  },
  Activity_74213_ActivityPlot = {
    Text = "Un recuerdo sellado y archivado, un viaje registrado hacia el pasado. En los momentos de remembranza, no olvides ofrecer tu reverente Visitar."
  },
  Activity_74340_ActivityName = {Text = "Mi turno"},
  Activity_74364_ActivityName = {
    Text = "Manual del gran detective·Replica"
  },
  Activity_74364_ActivityPlot = {
    Text = "Un manual ordinario.\nRegistra las experiencias de un detective durante años.\nEspero que inspire a los jóvenes aspirantes a detectives"
  },
  Activity_74364_ActivityStageEndContent = {
    Text = "La actividad ha terminado, actualmente solo puedes participar en \"club de la buena suerte\""
  },
  Activity_74364_ActivityTips = {
    Text = "<Title:Descripción del evento>\n1. Durante el evento, los Guardianes podrán recolectar la moneda del evento \"Fichas decisivas\" a través de las actividades limitadas \"Leyenda de la noche lunar\" y \"Recompensas por logros\". Las \"Fichas decisivas\" podrán canjearse por generosas recompensas en el \"Club de la Suerte\", incluyendo la Rueda del destino SR exclusiva del evento \"Ruleta del Destino\", Núcleo Puro, Núcleo de Lumen, Fragmentos de Piedra Sabia y Cristal de Mimesis, etc.\n2. Durante el evento, completar las tareas de \"Recompensas por logros\" permitirá obtener el avatar exclusivo del evento \"Con la Llave de plata: Ryker\", la Rueda del destino SR exclusiva \"Ruleta del Destino\", Núcleo de plata y una gran cantidad de moneda del evento \"Fichas decisivas\".\n3. Durante el evento, \"Registro de la fuerza especial: Buena caza!\" estará disponible de forma gratuita.\n\n<Title:Duración del evento>\n1. Del 22 de septiembre a las 9:00 al 6 de octubre a las 9:00 (GMT+8): todas las actividades del evento estarán disponibles.\n2. Del 6 de octubre a las 9:00 al 13 de octubre a las 9:00 (GMT+8): solo permanecerán disponibles el \"Club de la Suerte\" y las \"Recompensas por logros\"; el resto de contenidos finalizarán y no estarán disponibles.\n\n<Title:Leyenda de la noche lunar>\n1. \"Leyenda de la noche lunar\" contiene 9 etapas, se abre 1 automáticamente cada día.\n2. Cada desafío consumirá 120 puntos de neuropéptido. Al desafiar diferentes etapas, además de obtener distintos materiales, también se obtendrán \"Fichas decisivas\".\n3. En esta ocasión, las etapas del evento son etapas de materiales de combate y podrán \"repetirse\" tras completarlas. Cada \"repetición\" consumirá 120 puntos de neuropéptido.\n4. Por favor, tenga en cuenta: al usar la función \"repetición\", no se obtendrá tasa de sincronización.\n\n<Title:Bonificación de fichas>\n1. Los Guardianes que posean ciertos Cuerpos Despertados o Ruedas del destino específicas (no es necesario tenerlos en batalla) podrán obtener una bonificación adicional de \"Fichas decisivas\" en las recompensas de las etapas de \"Leyenda de la noche lunar\" (incluyendo la repetición). Las bonificaciones específicas son las siguientes:\nCuerpo Despertado \"Ryker\": Despertar Espiritual 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%\nRueda del destino SSR \"Hora de la Fortuna\": Posición superpuesta 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%\nRueda del destino SR \"Ruleta del Destino\": Posición superpuesta 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%\n2. Las bonificaciones de \"Bonificación de fichas\" de diferentes Cuerpos Despertados o Ruedas del destino se aplicarán de forma acumulativa.\n3. Especialmente, las recompensas por primera vez al completar en dificultad locura no se verán afectadas por la \"Bonificación de fichas\".\n\n<Title:Club de la Suerte>\n1. \"Club de la Suerte\" solo estará disponible del 22 de septiembre a las 9:00 al 13 de octubre a las 9:00 (GMT+8).\n2. Tras las 9:00 del 13 de octubre (GMT+8), las \"Fichas decisivas\" restantes que no se hayan canjeado se reciclarán a razón de \"Rosa Dorada ×40\" por ficha. Por favor revise su correo.\n\n<Title:Registro de la fuerza especial>\n1. Durante el evento, \"Registro de la fuerza especial: Buena caza!\" estará disponible de forma gratuita.\n2. Tras finalizar el evento, se conservará el progreso de investigación de \"Registro de la fuerza especial: Buena caza!\". Si no se desbloqueó durante el evento, podrá desbloquearse consumiendo 7 \"Punto de partida real\".\n3. Independientemente de si es durante el evento o no, tras completar \"Registro de la fuerza especial: Buena caza!\" se obtendrá \"Posse: El grito de un arma\".\n\n<Title:Compensación por repetición>\n1. Los Guardianes que ya hayan desbloqueado anteriormente \"Registro de la fuerza especial: Buena caza!\" obtendrán una compensación de \"Fichas decisivas\" ×700 al desbloquearlo nuevamente durante este evento.\n2. Los Guardianes que ya hayan obtenido anteriormente el avatar exclusivo del evento \"Con la Llave de plata: Ryker\", al obtenerlo nuevamente se convertirá automáticamente en \"Invitación del invisible\" ×1."
  },
  Activity_74364_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_74365_ActivityName = {
    Text = "Buena caza!"
  },
  Activity_76217_ActivityName = {
    Text = "Viaje dimensional del nuevo siglo"
  },
  Activity_76217_ActivityTips = {
    Text = "Reglas del evento: \n1. Los Secret Keepers que completen las tareas designadas del viaje dimensional pueden reclamar recompensas en \"Siglo de Viaje Dimensional\". \n2. \"Siglo de Viaje Dimensional\" está siempre disponible. \n3. Al desbloquear el \"Viaje Avanzado\", podrás obtener recompensas adicionales al completar las misiones. \n4. Ten en cuenta: el \"Viaje Avanzado\" desbloqueado en este evento solo es válido durante este evento. Por favor, gestiona tus recursos con prudencia."
  },
  Activity_76218_ActivityName = {
    Text = "Llegada: Crónica"
  },
  Activity_76218_ActivityTips = {
    Text = "Reglas del evento: \n1. Los Secret Keepers que completen las tareas designadas pueden reclamar recompensas en \"Crónica de la Llegada\". \n2. \"Crónica de la Llegada\" está siempre disponible. \n3. Después de desbloquear \"Viaje Avanzado\", puedes obtener recompensas adicionales al completar las tareas. \n4. Ten en cuenta: El \"Viaje Avanzado\" desbloqueado en este evento solo es válido durante este evento. Por favor, realiza compras razonablemente según tus necesidades."
  },
  Activity_77970_ActivityName = {Text = "Pólux"},
  Activity_77970_ActivityTips = {
    Text = "<Title:Reglas del evento>\n· Durante el evento «Pollux», los Guardianes pueden utilizar equipos preestablecidos del sistema que incluyan a Pollux para experimentar sin límite las misiones designadas.\n· Al jugar las misiones del evento, no se puede ajustar el orden de los personajes despiertos en el equipo.\n<Title:Recompensas del evento>\n· Al completar por primera vez una misión del evento, se podrá reclamar una recompensa de prueba en la interfaz del evento."
  },
  Activity_77972_ActivityName = {
    Text = "Shaggai Hipnótico"
  },
  Activity_77972_ActivityTips = {
    Text = "<Title:Reglas del evento>\n· Durante el evento \"Insecto hipnótico\", los guardianes pueden utilizar equipos preestablecidos del sistema que incluyan a Clementine para repetir ilimitadamente las etapas designadas.\n· Durante la experiencia en las etapas del evento, no es posible ajustar la formación de los Cuerpos Despiertos.\n<Title:Recompensas del evento>\n· Al completar por primera vez el desafío de la etapa, se pueden reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_77974_ActivityName = {
    Text = "Mar de Ardora"
  },
  Activity_77974_ActivityTips = {
    Text = "<Title:Reglas del evento>\n· Durante el evento «Luz Fría», los Secret Keepers pueden utilizar equipos preestablecidos del sistema que incluyen a Kepeshiant para repetir de forma ilimitada los niveles designados.\n· Durante la experiencia de las misiones del evento, no es posible ajustar los Cuerpos Despiertos dentro del equipo.\n<Title:Recompensas del evento>\n· Al completar por primera vez el desafío de una misión, se podrá reclamar una recompensa de prueba desde la interfaz del evento.\n"
  },
  Activity_77977_ActivityName = {
    Text = "Blancanieves el Hada"
  },
  Activity_77977_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"Blancanieves el Hada\", los Gardianes del secreto pueden usar equipos preestablecidos por el sistema que incluyan a \"Caraboo\" para experimentar las fases designadas un número ilimitado de veces.\n Al experimentar las fases del evento, los Despertados del equipo no pueden ser ajustados.\n<Title:Recompensas del evento>\nTras completar el desafío de la fase por primera vez, puedes reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_77979_ActivityName = {
    Text = "Señor de la Explosión"
  },
  Activity_77979_ActivityTips = {
    Text = "<Title:Reglas del evento>\n· Durante el evento \"Señor de la Explosión\", los Guardianes pueden utilizar equipos predeterminados del sistema que incluyen a Katyura para experimentar niveles designados sin límite de veces.\n· Durante la experiencia en las misiones del evento, no se permite ajustar el Despertador dentro del equipo.\n<Title:Recompensas del evento>\n· Al completar el desafío de la misión por primera vez, podrás reclamar la recompensa de prueba en la interfaz del evento."
  },
  Activity_77980_ActivityName = {
    Text = "Tela Perpetua"
  },
  Activity_77980_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"Tela Perpetua\", los Guardianes del secreto pueden usar equipos predefinidos que incluyan a Aracne para experimentar los niveles designados sin límite de veces.\nAl experimentar los niveles del evento, no se puede ajustar los Despertados en la formación.\n<Title:Recompensas del evento>\nDespués de completar el desafío del nivel por primera vez, se pueden reclamar recompensas de prueba en la interfaz del evento."
  },
  Activity_77984_ActivityName = {Text = "El Pintor"},
  Activity_77984_ActivityTips = {
    Text = "<Title:Reglas del evento>\n· Durante el periodo de la actividad \"Pintor\", los Guardianes pueden utilizar equipos preestablecidos del sistema que incluyan a Pickman para experimentar niveles designados sin límite. \n· Al experimentar niveles de la actividad, no se pueden ajustar los Despertados en el equipo. \n<Title:Recompensas del evento>\n· Después de completar el desafío del nivel por primera vez, se pueden reclamar recompensas de prueba en la interfaz del evento."
  },
  Activity_78501_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_78501_ActivityPlot = {
    Text = "Después de la compra, \"faraón negro\" se puede activar\n<BlueQuality:Profundidad de personalidad +4, desbloquear sobreexaltación>"
  },
  Activity_78502_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_78502_ActivityPlot = {
    Text = "Después de la compra, \"Arachne\" puede activar\n<BlueQuality:Desarrollo de la personalidad +4, desbloquear sobreexaltar>"
  },
  Activity_78503_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_78503_ActivityPlot = {
    Text = "Después de la compra, \"Kepsant\" puede activar <BlueQuality:Iluminar 3>"
  },
  Activity_78505_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_78505_ActivityPlot = {
    Text = [[
Tras la compra, "Clementine" puede activar
<BlueQuality:Desarrollo de la personalidad +4, Desbloquear Furia explosiva sobrecargada>]]
  },
  Activity_78506_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_78506_ActivityPlot = {
    Text = "Después de la compra, \"Faraón Negro\" se puede activar <BlueQuality:Iluminar 3>"
  },
  Activity_78507_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_78507_ActivityPlot = {
    Text = "Después de la compra, \"Buitre\" se puede activar<BlueQuality:Iluminar 3>"
  },
  Activity_78508_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_78508_ActivityPlot = {
    Text = "Después de la compra, \"Afrogemon\" se puede activar <BlueQuality:Iluminar 3>"
  },
  Activity_78509_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_78509_ActivityPlot = {
    Text = "Después de la compra, \"Pólux\" se puede activar <BlueQuality:Iluminar 3>"
  },
  Activity_78511_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_78511_ActivityPlot = {
    Text = "Después de la compra, \"Karabu\" se puede activar\n<BlueQuality:Profundidad de personalidad +4, desbloquear sobreexaltación>"
  },
  Activity_78513_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_78513_ActivityPlot = {
    Text = "Después de la compra, \"Arachne\" puede activar <BlueQuality:Despertar Espiritual 3>"
  },
  Activity_78514_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_78514_ActivityPlot = {
    Text = "Después de la compra, \"Pickman\" se puede activar <BlueQuality:Iluminar 3>"
  },
  Activity_78515_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_78515_ActivityPlot = {
    Text = "Después de la compra, \"Pickman\" se puede activar\n<BlueQuality:Profundidad de personalidad +4, desbloquear sobreexaltación>"
  },
  Activity_78516_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_78516_ActivityPlot = {
    Text = "Después de la compra, \"Clementine\" se puede activar <BlueQuality:Iluminar 3>"
  },
  Activity_78517_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_78517_ActivityPlot = {
    Text = "Después de la compra, \"Kepsante\" se puede activar\n<BlueQuality:Profundidad de personalidad +4, desbloquear sobreexaltación>"
  },
  Activity_78518_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_78518_ActivityPlot = {
    Text = "Después de la compra, \"Buitre\" se puede activar\n<BlueQuality:Profundidad de personalidad +4, desbloquear sobreexaltación>"
  },
  Activity_78519_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_78519_ActivityPlot = {
    Text = "Después de la compra, \"Shartak\" se puede activar\n<BlueQuality:Profundidad de personalidad +4, desbloquear sobreexaltación>"
  },
  Activity_78521_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_78521_ActivityPlot = {
    Text = "Después de la compra, \"Pólux\" se puede activar\n<BlueQuality:Profundidad de personalidad +4, desbloquear sobreexaltación>"
  },
  Activity_78523_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_78523_ActivityPlot = {
    Text = "Después de la compra, \"Afrogemon\" se puede activar\n<BlueQuality:Profundidad de personalidad +4, desbloquear sobreexaltación>"
  },
  Activity_78524_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_78524_ActivityPlot = {
    Text = "Después de la compra, \"Lantigos\" se puede activar\n<BlueQuality:Profundidad de personalidad +4, desbloquear sobreexaltación>"
  },
  Activity_78525_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_78525_ActivityPlot = {
    Text = [[
Tras la compra, "Castor" puede activar
<BlueQuality:Desarrollo de la personalidad +4, Desbloquear Furia explosiva sobrecargada>]]
  },
  Activity_78526_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_78526_ActivityPlot = {
    Text = "Después de la compra, \"Catigura\" se puede activar <BlueQuality:Iluminar 3>"
  },
  Activity_78531_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_78531_ActivityPlot = {
    Text = "Después de la compra, \"Shathak\" se puede activar<BlueQuality:Iluminar 3>"
  },
  Activity_78532_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_78532_ActivityPlot = {
    Text = "Después de la compra, \"Karabu\" puede activar <BlueQuality:Iluminar 3>"
  },
  Activity_78533_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_78533_ActivityPlot = {
    Text = "Después de la compra, \"Castor\" se puede activar <BlueQuality:Iluminar 3>"
  },
  Activity_78534_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_78534_ActivityPlot = {
    Text = "Después de la compra, \"Lantigos\" se puede activar <BlueQuality:Iluminar 3>"
  },
  Activity_78536_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_78536_ActivityPlot = {
    Text = "Después de la compra, \"Catigura\" se puede activar\n<BlueQuality:Profundidad de personalidad +4, desbloquear sobreexaltación>"
  },
  Activity_78651_ActivityName = {
    Text = "Fisión Tranquila"
  },
  Activity_78652_ActivityName = {
    Text = "Sanación múltiple · Réplica"
  },
  Activity_78652_ActivityPlot = {
    Text = "Hysteria, también conocida como histeria.\nEn su época, era sinónimo de muerte.\n\nAfortunadamente, los científicos e investigadores de mitag están igualmente locos: están decididos a resolver este problema"
  },
  Activity_78652_ActivityStageEndContent = {
    Text = "Evento finalizado, solo disponible \"Análisis de personalidad\""
  },
  Activity_78652_ActivityTips = {
    Text = "<Title:Descripción del evento>\n1. Durante el evento, los guardianes podrán recolectar la moneda del evento \"Puzle de Memoria\" a través de las actividades por tiempo limitado \"Codificación de Memoria\", \"Almacenamiento Periférico\" y \"Recompensas de Logro\". Los \"Puzle de Memoria\" podrán ser utilizados en \"Análisis de Personalidad\" para comprar artículos, incluyendo la Rueda del destino limitada SR \"Determinación del Bacalao Plateado\", Núcleo Puro, Núcleo de Lumen y otros. \n2. Durante el evento, el \"Registro Especial: La Fisión Tranquila\" estará disponible gratuitamente por tiempo limitado. ¡Al completar los logros del evento también podrás obtener el avatar exclusivo \"En Nombre de la Llave de plata: '\"24\"'\"!\n\n<Title:Duración del evento>\n1. Del 21 de abril a las 9:00 al 5 de mayo a las 9:00 (GMT+8), todas las actividades del evento estarán disponibles. \n2. Del 5 de mayo a las 9:00 al 12 de mayo a las 9:00 (GMT+8), solo será posible participar en \"Análisis de Personalidad\" y en las recompensas de logro.\n\n<Title:Codificación de Memoria>\n1. \"Codificación de Memoria\" contiene 5 niveles, cada 2 días se desbloqueará automáticamente uno. \n2. Cada intento consumirá 120 puntos de neuropéptido, y al tener éxito en el desafío obtendrás moneda del evento. \n3. Una vez completado el nivel, se desbloqueará la función \"Repetición\" de dicho nivel. Ten en cuenta: al usar la función \"Repetición\", no se obtendrá tasa de sincronización. \n4. Puedes usar el apoyo de Alumnis y la \"Resonancia: Síndrome de Disociación\" para ayudarte a pasar los niveles más fácilmente.\n\n<Title:Bonificación Racional>\n1. Si el Guardián posee ciertos Cuerpos Despertados o Ruedas del destino (no es necesario tenerlos activados), obtendrá una bonificación adicional en los \"Puzle de Memoria\" que se obtienen como recompensa en las misiones de los niveles de \"Codificación de Memoria\". Las bonificaciones específicas son las siguientes: \nCuerpo Despertado \"\"24\"\": Despertar Espiritual 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%. \nRueda del destino SSR \"Restitución de la forma alterada\": Posición superpuesta 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%. \nRueda del destino SR \"Determinación del Bacalao Plateado\": Posición superpuesta 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%. \n2. Las \"Bonificaciones Racionales\" de diferentes Cuerpos Despertados o Ruedas del destino se aplican de forma acumulativa. \n3. Especialmente, las recompensas por primera vez en dificultad Locura no se ven afectadas por la \"Bonificación Racional\".\n\n<Title:Resonancia: Síndrome de Disociación>\n1. Los guardianes pueden obtener \"Corazón dividido\" completando logros del evento. \n2. Al consumir \"Corazón dividido\", puedes activar la \"Resonancia: Síndrome de Disociación\", lo que te permitirá obtener las siguientes bonificaciones: \n(1) Hace que el Guardián sea más fuerte en las actividades del evento \"Codificación de Memoria\" y \"Registro Especial: La Fisión Tranquila\", facilitando los desafíos. \n(2) Mejora las recompensas obtenidas tras completar los desafíos de \"Codificación de Memoria\". \n(3) Activa la actividad \"Almacenamiento Periférico\".\n\n<Title:Almacenamiento Periférico>\n1. Tras activar la resonancia \"Diagnóstico: Fisura de personalidad\", se obtienen automáticamente 60 \"Puzzle de Memoria α\" por hora, con un máximo de almacenamiento de 25 horas. \n2. Tras activar la resonancia \"Alineación Cognitiva\", se obtienen automáticamente 30 \"Puzzle de Memoria β\" por hora, con un máximo de almacenamiento de 25 horas.\n\n<Title:Registro Especial>\n1. Durante el evento, el \"Registro Especial: La Fisión Tranquila\" podrá desbloquearse gratuitamente. \n2. Al finalizar el evento, se conservará el progreso de investigación del \"Registro Especial: La Fisión Tranquila\", y tras completar los eventos de investigación no terminados durante el evento también podrás obtener las mismas recompensas que durante el evento. Si no desbloqueaste el \"Registro Especial: La Fisión Tranquila\" durante el evento, aún podrás desbloquearlo tras el evento consumiendo 7 \"Punto de partida real\". \n3. Independientemente de si es durante el evento o no, tras completar el \"Registro Especial: La Fisión Tranquila\" podrás obtener el \"Sello de Llave: Toda ella\".\n\n<Title:Compensación por Recuperación>\n1. Los guardianes que ya hayan desbloqueado anteriormente el \"Registro Especial: La Fisión Tranquila\" recibirán una compensación de 700 \"Puzzle de Memoria α\" al desbloquearlo nuevamente durante este evento de recuperación. \n2. Los guardianes que ya hayan obtenido anteriormente el avatar exclusivo del evento \"En Nombre de la Llave de plata: '\"24\"'\", al obtenerlo nuevamente se convertirá automáticamente en 1 \"Invitación del Ser Inmaterial\". \n3. Los guardianes que ya hayan obtenido anteriormente el material para activar la resonancia \"Corazón dividido\", por cada \"Corazón dividido\" adicional obtenido, se convertirá automáticamente en 5000 \"Rosa Dorada\".\n"
  },
  Activity_78652_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_78722_ActivityName = {
    Text = "Murmuró el insecto en la oscuridad · Preventa por tiempo limitado"
  },
  Activity_78722_ActivityTips = {
    Text = "<Title: Murmullo de Insectos en la Oscuridad: Precompra Temporal>\n·La actividad de precompra temporal incluye 8 paquetes, de los cuales el primero puede reclamarse directamente de forma gratuita; los paquetes del 2 al 8 solo podrán reclamarse tras adquirir \"Murmullo de Insectos en la Oscuridad: Precompra Temporal\".\n·Tras adquirir \"Murmullo de Insectos en la Oscuridad: Precompra Temporal\", podrás reclamar inmediatamente la recompensa del segundo paquete; los paquetes siguientes deberán esperar un determinado periodo de tiempo antes de poder ser reclamados.\n·La compra de \"Murmullo de Insectos en la Oscuridad: Precompra Temporal\" tiene una fecha límite; una vez vencida, ya no será posible adquirirla. Por favor, realiza la compra con prudencia antes del 7 de abril a las 9:00."
  },
  Activity_78776_ActivityName = {
    Text = "Origen Dama del Mar Profundo"
  },
  Activity_78776_ActivityTips = {
    Text = "<Title:Reglas del evento>\n· Durante el evento \"Dama del Mar Profundo Primordial\", los Secret Keepers pueden usar equipos preestablecidos que incluyan a \"Dama del Mar Profundo Primordial\" para experimentar las etapas designadas sin límite de veces.\n· Durante las etapas del evento, no se puede ajustar la formación de entidades despiertas dentro del equipo.\n<Title:Recompensas del evento>\n· Tras completar el desafío de la etapa por primera vez, podrás reclamar la recompensa de prueba en la interfaz del evento.\n"
  },
  Activity_78777_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_78777_ActivityPlot = {
    Text = "Después de la compra, \"Dama del Mar Profundo Primordial\" se puede activar <BlueQuality:Iluminar 3>"
  },
  Activity_78778_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_78778_ActivityPlot = {
    Text = "Después de la compra, \"Dama del Mar Profundo Primordial\" se puede activar\n<BlueQuality:Profundidad de personalidad +4, desbloquear sobreexaltación>"
  },
  Activity_78790_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_78791_ActivityName = {
    Text = "Deshielo en la montaña nevada·Reproducción"
  },
  Activity_78791_ActivityPlot = {
    Text = "La nieve y el hielo de Elworth nunca se deshacen, al igual que su odio. \n Cuando el futuro y el pasado entrelazan sus manos, el guerrero levantará su espada y cargará contra el destino en busca de venganza. \n Cuando ella se enfrente a las olas negras, eres su estandarte"
  },
  Activity_78791_ActivityStageEndContent = {
    Text = "Evento finalizado, solo disponible \"Boca de la montaña\""
  },
  Activity_78791_ActivityTips = {
    Text = "<Title:Descripción del evento>\n1. Durante el evento, los Guardianes pueden recolectar tres tipos de \"brotes\" a través del modo temporal \"Corazón de bestia\" y las recompensas por logros. Los \"brotes\" pueden ser utilizados para intercambiar objetos en \"Boca Gigante de la Montaña\", incluyendo la rueda de destino SR exclusiva del evento \"Espera hasta que la nieve de la montaña se derrita\", Núcleo Puro, Núcleo de Lumen, Fragmentos de Piedra Sabia y Cristal de Mimesis.\n2. Durante el evento, el \"Registro especial: El retorno de Elworth\" estará disponible gratuitamente.\n\n<Title:Duración del evento>\n1. Del 19 de mayo a las 9:00 al 2 de junio a las 9:00 (GMT+8), todos los contenidos del evento estarán disponibles.\n2. Del 2 de junio a las 9:00 al 9 de junio a las 9:00 (GMT+8), solo permanecerán disponibles \"Boca Gigante de la Montaña\" y las \"Recompensas por logros\", los demás contenidos finalizarán y no podrán ser accedidos.\n\n<Title:Corazón de bestia>\n1. \"Corazón de bestia\" contiene 5 niveles, cada 2 días se desbloqueará automáticamente uno.\n2. Cada desafío consumirá 120 puntos de neuropéptido, y al tener éxito obtendrás la moneda del evento \"Brote helado\", \"Brote de flor plateada con escarcha\" y \"Brote de sol\".\n3. Una vez completado un nivel, se desbloqueará la función \"Recrear\" de ese nivel. Nota: Al utilizar la función \"Recrear\", no se obtendrá tasa de sincronización.\n4. Puedes utilizar aliados de la hermandad y \"Resonancia: Devorar montañas\" para facilitar la finalización.\n5. Al segundo día después de desbloquear un nivel, se desbloqueará la dificultad Locura de dicho nivel. Completar por primera vez la dificultad Locura otorgará una generosa recompensa en moneda del evento.\n6. Nota: La dificultad Locura no consume neuropéptido, no se puede recrear, y tras completarla por primera vez, los desafíos repetidos no otorgarán más recompensas en moneda del evento.\n\n<Title:Bonificación de brotes>\n1. Si los Guardianes poseen ciertos Cuerpos Despertados o Ruedas de Destino específicas (no es necesario tenerlos activos), se obtendrá una bonificación adicional en la caída de \"Brote helado\", \"Brote de flor plateada con escarcha\" y \"Brote de sol\" en las recompensas de las misiones de \"Corazón de bestia\" (incluyendo la recreación). Los detalles son los siguientes:\n· Cuerpo Despertado \"Helot: Catena\": Despertar Espiritual 0/1/2/3 o más, bonificación del 20%/30%/40%/50%\n· Rueda de Destino SSR \"Hundirse en el Carmesí\": Posición superpuesta 0/1/2/3 o más, bonificación del 20%/30%/40%/50%\n· Rueda de Destino SR \"Espera hasta que la nieve de la montaña se derrita\": Posición superpuesta 0/1/2/3 o más, bonificación del 20%/30%/40%/50%\n2. Las bonificaciones de \"Bonificación de brotes\" de diferentes Cuerpos Despertados o Ruedas de Destino se acumulan.\n3. Especialmente, las recompensas por completar por primera vez la dificultad Locura no se ven afectadas por la \"Bonificación de brotes\".\n\n<Title:Resonancia: Devorar montañas>\n1. Los Guardianes pueden obtener \"Corazón devorador\" completando logros del evento.\n2. Al consumir \"Corazón devorador\", se activa la \"Resonancia: Devorar montañas\", lo que hará que los Guardianes sean más fuertes durante el modo \"Corazón de bestia\" y los desafíos sean más fáciles.\n\n<Title:Boca Gigante de la Montaña>\n1. \"Boca Gigante de la Montaña\" tiene tres tiendas de intercambio, con los siguientes horarios de apertura:\n·\"Ambición devoradora\": Se abre el 19 de mayo a las 9:00.\n·\"Intención de venganza\": Se abre el 21 de mayo a las 9:00.\n·\"Esperanza de resurrección\": Se abre el 23 de mayo a las 9:00.\n2. Cada intercambio consumirá 750 \"Brote helado\"/\"Brote de flor plateada con escarcha\"/\"Brote de sol\", y obtendrás aleatoriamente una de las cinco recompensas disponibles en la tienda.\n3. Las recompensas de cada tienda de intercambio se dividen en \"Objeto especial\" y \"Objeto normal\". Al reiniciar, se puede restablecer la cantidad restante de \"Objeto especial\" al límite máximo. Las reglas específicas son las siguientes:\n(1) Primeros 2 reinicios: Cuando ya no quede cantidad de \"Objeto especial\", los Guardianes pueden elegir reiniciar, lo que restablecerá la cantidad restante de \"Objeto especial\" y \"Objeto normal\" al límite máximo; también pueden continuar intercambiando, y cuando ya no quede cantidad de \"Objeto normal\", deberán reiniciar para continuar intercambiando.\n(2) A partir del tercer reinicio: Solo se podrá reiniciar cuando ya no quede cantidad de \"Objeto normal\", el reinicio restablecerá la cantidad restante de \"Objeto normal\" al límite máximo, pero los \"Objeto especial\" ya no se reiniciarán.\n4. Después del 9 de junio a las 9:00 (GMT+8), los \"brotes\" restantes que no se hayan intercambiado serán recuperados a razón de cada uno canjeado por \"Rosa Dorada*40\", por favor recuerda revisar tu correo.\n\n<Title:Registro especial>\n1. Durante el evento, el \"Registro especial: El retorno de Elworth\" estará disponible gratuitamente. Tras completar el \"Registro especial: El retorno de Elworth\", podrás obtener en las recompensas por logros la rueda de destino SR exclusiva del evento \"Espera hasta que la nieve de la montaña se derrita\" y otras recompensas. Las recompensas por logros solo estarán disponibles durante el evento, y tras finalizar no podrán completarse ni reclamarse.\n2. Tras finalizar el evento, se conservará el progreso del \"Registro especial: El retorno de Elworth\". Si no lo desbloqueaste durante el evento, aún podrás desbloquearlo consumiendo 7 \"Punto de partida real\".\n3. Independientemente de si estás en el periodo del evento o no, tras completar el \"Registro especial: El retorno de Elworth\" siempre obtendrás la \"Llave: Despertar de las montañas\"."
  },
  Activity_78791_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_79851_ActivityName = {
    Text = "Brillo plateado: Partida · Edición especial de primera vez"
  },
  Activity_79851_ActivityPlot = {
    Text = "El resplandor de Plata otorga sincera Bendición a cada viaje de los Guardianes nuevo nacido sanado. Que la Llave de Plata ilumine tu camino.\n*Tras la compra, se puede usar en \"Suministros – Consumibles.\""
  },
  Activity_80163_ActivityName = {
    Text = "Paciente esquizofrénico·Ultra"
  },
  Activity_80163_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"Paciente esquizofrénico·Ultra\", los Guardianes pueden usar equipos predefinidos del sistema que incluyen a \"24\" para experimentar los niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se permiten ajustes a los Cuerpos Despertados en la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío del nivel por primera vez, los jugadores pueden reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_80164_ActivityName = {
    Text = "Paciente esquizofrénico · Carne y sangre"
  },
  Activity_80164_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"Paciente esquizofrénico · Carne y sangre\", los Guardianes pueden usar equipos predefinidos del sistema que incluyen a \"24\" para experimentar los niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se permiten ajustes a los Cuerpos Despertados en la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío del nivel por primera vez, los jugadores pueden reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_80165_ActivityName = {
    Text = "Paciente esquizofrénico·mar profundo"
  },
  Activity_80165_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"Paciente esquizofrénico·mar profundo\", los Guardianes pueden usar equipos predefinidos del sistema que incluyen a \"24\" para experimentar los niveles designados de forma ilimitada.\nAl jugar los niveles del evento, no se pueden realizar ajustes a los Cuerpos Despertados en la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío del nivel por primera vez, puedes reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_80166_ActivityName = {
    Text = "Paciente esquizofrénico·Caos"
  },
  Activity_80166_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"Paciente Disociativo: Caos\", los Guardianes pueden usar equipos preestablecidos del sistema que contienen a \"24\" para experimentar niveles designados de forma ilimitada.\nAl jugar los niveles del evento, no se pueden realizar ajustes del Cuerpo Despertado en la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío de nivel por primera vez, puedes reclamar recompensas de demostración en la interfaz del evento."
  },
  Activity_80167_ActivityName = {
    Text = "La Segadora de Almas"
  },
  Activity_80167_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"La Segadora de Almas\", los Guardianes pueden usar equipos preestablecidos del sistema que incluyen a Helot: Catena para experimentar niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se permiten ajustes de los Cuerpos Despertados en la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío de nivel por primera vez, los jugadores pueden reclamar recompensas de demostración en la interfaz del evento."
  },
  Activity_80311_ActivityName = {
    Text = "Homenaje al Recuerdo del Viaje · Cápítulo de las Estrellas II"
  },
  Activity_80311_ActivityPlot = {
    Text = "Un recuerdo sellado y archivado, un viaje registrado hacia el pasado. En los momentos de remembranza, no olvides ofrecer tu reverente Visitar."
  },
  Activity_80312_ActivityName = {
    Text = "Viaje por el sanatorio"
  },
  Activity_80312_ActivityTips = {
    Text = "Reglas del evento:\n1. Los Secret Keepers que completen las tareas designadas del Viaje pueden reclamar recompensas en \"Viaje terapéutico\".\n2. \"Viaje terapéutico\" está siempre disponible.\n3. Después de desbloquear \"Viaje avanzado\", puedes obtener recompensas adicionales al completar misiones.\n4. Ten en cuenta: el \"Viaje avanzado\" desbloqueado en este evento solo es válido dentro de este evento. Por favor, los Secret Keepers consuman de manera racional."
  },
  Activity_81019_ActivityName = {
    Text = "Viaje extraño de purificación"
  },
  Activity_81019_ActivityPlot = {
    Text = "¿Quién atraviesa el Kadath soñado para limpiar la basura por el amo?  \n¡Es Karen~ es Karen!  \n¡Limpieza y fusión! ¡Ventilación de sueños! ¡Desinfección dimensional! ¡Voy a limpiar todo!  \nPues en cuanto a la limpieza, ¡yo, Karen, soy una profesional!  \n¡Amo, ¿quieres probarlo?! ¡Karen te enseñará sin reservas el arte de la limpieza!"
  },
  Activity_81019_ActivityTips = {
    Text = "<Title:Descripción del evento>\n1. Durante el evento, los Guardianes del Secreto pueden participar en \"Progreso de Limpieza\" y reclamar \"Herramientas de Limpieza\".\n2. Una vez acumuladas suficientes \"Herramientas de Limpieza\", se pueden reclamar recompensas ricas en \"Subsidio de Limpieza\", incluyendo el avatar exclusivo del evento \"Maestro de limpieza\", Núcleo de plata, Núcleo Puro, Fragmentos de Piedra Sabia, etc.\n\n<Title: Progreso de Limpieza>\n1. \"Progreso de Limpieza\" incluye varios tipos de tareas de limpieza diferentes, los Guardianes del Secreto pueden obtener \"Herramientas de Limpieza\" al completar las tareas de limpieza. ¡Después de completar todos los tipos de tareas de limpieza diariamente, habrá una recompensa adicional!\n2. Durante el evento, cada vez que se complete un tipo de tarea de limpieza por primera vez, se reproducirá una trama oculta.\n3. \"Progreso de Limpieza\" se restablecerá diariamente a las 9:00 (GMT+8) durante el evento.\n\n<Title: Subsidio de Limpieza>\n1. Los Guardianes del Secreto pueden reclamar recompensas correspondientes acumulando \"Herramientas de Limpieza\". Cada 1000 \"Herramientas de Limpieza\" se puede reclamar una generosa recompensa de suministros, y al acumular 10000 \"Herramientas de Limpieza\" se obtendrá el avatar exclusivo \"Maestro de limpieza\" del Viaje Maravilloso de Limpieza.\n\n<Title:Agradecimiento de Karen>\nDurante el evento, se puede firmar en \"Agradecimiento de Karen\" para recibir los regalos que Karen ha preparado para los Guardianes del Secreto.\n\n<Title:Tiempo del evento>\nEste evento estará abierto solo del 28 de abril a las 9:00 al 12 de mayo a las 9:00 (GMT+8). Después de las 9:00 (GMT+8) del 12 de mayo, el evento finalizará. ¡Recuerden reclamar las recompensas en \"Subsidio de Limpieza\""
  },
  Activity_81019_BannerText = {
    Text = "¡Evento por tiempo limitado ya disponible!"
  },
  Activity_81178_ActivityName = {
    Text = "Bajo la lluvia torrencial"
  },
  Activity_81178_ActivityPlot = {
    Text = "La lluvia torrencial caía del cielo sombrío, golpeando la superficie del mar con un repiqueteo implacable.\nRelámpagos despiadados rugían a voluntad, anunciando la llegada de un terror sin límites bajo las olas.\nEl magnífico Nautilus se mecía Frágil como un infante tambaleante entre las mareas crecientes.\nNadie sabía qué Destino les aguardaba, así como solo cuando el mar caprichoso Libera su ira uno comprende verdaderamente lo insignificante que es."
  },
  Activity_81178_ActivityStageEndContent = {
    Text = "El evento ha Terminado. Actualmente, solo \"Tesoros de la tripulación\" está disponible."
  },
  Activity_81178_ActivityTips = {
    Text = "<Title:Descripción del evento>\nDurante el evento, los Guardianes podrán recolectar la moneda del evento \"Bandera de señal\" a través de las actividades limitadas \"Perdido en las Profundidades\" y \"Recompensas por logros\". Con \"Bandera de señal\" podrás canjear recompensas en \"Tesoros de la tripulación\", incluyendo la Rueda del destino SR exclusiva del evento \"Navegante de los Mares\", Núcleo de Lumen, Núcleo Puro, Fragmentos de Piedra Sabia, Cristal de Mimesis y otros materiales.\n\n<Title:Perdido en las Profundidades>\n1. \"Perdido en las Profundidades\" contiene 9 etapas de materiales que no requieren exploración y directamente se inicia el combate, una etapa se abre cada día.\n2. Cada intento consume 120 puntos de neuropéptido, si tienes éxito en el desafío obtendrás materiales de entrenamiento y moneda del evento.\n3. Una vez que completes una etapa, desbloquearás la función \"Repetir\" de dicha etapa. Ten en cuenta: cuando uses la función \"Repetir\", no podrás obtener tasa de sincronización.\n4. Puedes usar el apoyo de Asistencia en batalla para ayudarte a pasar la etapa más fácilmente.\n\n<Title:Bonificación de bandera de señal>\n1. Si posees ciertos Cuerpos Despertados o Ruedas del destino específicas (no es necesario tenerlas en batalla), podrás obtener una bonificación adicional de \"Bandera de señal\" en las recompensas de las misiones de \"Perdido en las Profundidades\" (incluyendo repetición). Las bonificaciones específicas son las siguientes:\nCuerpo Despertado \"Corposant\": Despertar Espiritual 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%.\nRueda del destino SSR \"Guía del Fuego Sagrado\": Posición superpuesta 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%.\nRueda del destino SR \"Navegante de los Mares\": Posición superpuesta 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%.\n2. Las bonificaciones de \"Bandera de señal\" de diferentes Cuerpos Despertados o Ruedas del destino se aplican de forma acumulativa.\n3. Especialmente, las recompensas por primera vez en dificultad Locura no se verán afectadas por las bonificaciones mencionadas anteriormente.\n\n<Title:Tesoros de la tripulación>\n1. Cada \"Entregar banderas\" consumirá 750 \"Bandera de señal\" y obtendrás aleatoriamente cinco artículos de \"Tesoros de la tripulación\".\n2. Las recompensas de \"Tesoros de la tripulación\" se dividen en dos tipos: \"Objeto especial\" y \"Objeto normal\". Al reiniciar, puedes restablecer la cantidad restante de recompensas de \"Objeto especial\" al límite máximo. Las reglas específicas son las siguientes:\n(1) Primeros 5 reinicios: cuando ya no haya cantidad restante de \"Objeto especial\", el Guardián podrá elegir reiniciar, después del reinicio, la cantidad restante de \"Objeto especial\" y \"Objeto normal\" se restablecerá al límite máximo; también puedes elegir continuar canjeando, cuando ya no haya cantidad restante de \"Objeto normal\", deberás reiniciar para poder seguir canjeando.\n(2) A partir del sexto reinicio: solo podrás reiniciar cuando ya no haya cantidad restante de \"Objeto normal\", el reinicio restablecerá la cantidad restante de \"Objeto normal\" al límite máximo, los \"Objeto especial\" ya no se reiniciarán.\n\n<Title:Duración del evento>\n1. Del 5 de mayo a las 9:00 al 19 de mayo a las 9:00 (GMT+8), podrás participar en todo el contenido mencionado en la descripción del evento.\n2. Del 19 de mayo a las 9:00 al 26 de mayo a las 9:00 (GMT+8), solo permanecerán disponibles \"Tesoros de la tripulación\" y \"Recompensas por logros\", el resto del contenido habrá finalizado y ya no será accesible.\n3. Después del 26 de mayo a las 9:00 (GMT+8), las \"Bandera de señal\" restantes que no hayas canjeado se convertirán automáticamente en Rosa Dorada *40 por unidad, por favor presta atención a revisar tu correo."
  },
  Activity_81178_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_81179_ActivityName = {
    Text = "Última guía"
  },
  Activity_81771_ActivityName = {
    Text = "Sombra que observa el Reino de Dios"
  },
  Activity_81771_ActivityPlot = {
    Text = "Nadie ha contemplado la santa luz del Reino de Dios, pero a través de la verdad que ocasionalmente se revela, las personas pueden percibir su sombra. \nEstá allí, siempre ha estado allí, y serán incontables los fieles que lo harán descender verdaderamente. \nNo importa qué tan grave pecado deba ser el precio a pagar."
  },
  Activity_81771_ActivityStageEndContent = {
    Text = "Evento finalizado"
  },
  Activity_81771_ActivityTips = {
    Text = "<Title:Marea Inquieta>\n\"Marea Inquieta\" contiene 7 niveles. Los primeros 3 se abrirán el primer día del evento, y se abrirá 1 nivel cada 3 días después. ¡Cada nivel ofrece recompensas únicas y generosas!\nCada tipo de \"Marea Inquieta\" tiene una gran cantidad de grupos. Cada vez que cualquier guardián derrota exitosamente a un grupo de un tipo específico, la cantidad de grupos de ese tipo disminuirá en 1. Cuando se eliminen todos los grupos de un tipo específico, el nivel correspondiente se cerrará permanentemente.\nCada guardián puede repeler como máximo 20 veces los grupos de \"Marea Inquieta\" por día, con restablecimiento a las 9:00 (GMT+8) durante el periodo del evento.\nCada nivel proporciona diferentes Reliquias que otorgan poderosos aumentos.\nEn cada nivel es necesario elegir asistencia. Durante todo el evento, los guardianes que se sigan mutuamente solo podrán brindarte asistencia una vez.\nLos guardianes deberán completar la Operación de investigación 2-9 para poder participar en este evento.\n\n<Title:Compensación de nivel>\n\"Echar un vistazo a las sombras del Reino Divino: Marea Inquieta\" cuenta con un sistema de compensación de nivel, ¡para que todos los guardianes puedan unirse para resistir la invasión!\nLas reglas de compensación son las siguientes:\nEn el equipo de investigación, los Despertados con nivel inferior a 60 se compensarán hasta el nivel 60 en este desafío.\nEn el equipo de investigación, los Despertados cuyo nivel de habilidad sea inferior a 5 se compensarán hasta el nivel 5 en este desafío.\nEn el equipo de investigación, los Despertados cuyo nivel de \"Presagio de Locura\" sea inferior a 6 se compensarán hasta el nivel 6 en este desafío.\nEn el equipo de investigación, los Despertados cuyo nivel de \"Afinidad Espiritual\" sea inferior a 5 se compensarán hasta el nivel 5 en este desafío.\nSi el nivel del guardián es inferior a 60, se compensará hasta el nivel 60 en este desafío.\n\n<Title:Misión limitada>\nDurante el evento, completa la misión limitada repeliendo la Marea Inquieta 30 veces y obtén \"Vale de Ropa Fantástica Básico (Fase 1)\" *1.\nDurante el periodo del 26 de mayo a las 9:00 al 9 de junio a las 9:00 (GMT+8), podrás usar el \"Vale de Ropa Fantástica Básico (Fase 1)\" en la \"Tienda: Pedido de Skin\" para canjear skins básicas.\nPuedes conocer más formas de obtener el \"Vale de Ropa Fantástica Básico (Fase 1)\" en la comunidad y en los anuncios."
  },
  Activity_81771_BannerText = {
    Text = "¡Evento por tiempo limitado ya disponible!"
  },
  Activity_83305_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_83306_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_83307_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_83308_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_83309_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_83310_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_83311_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_83312_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_83313_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_83314_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_83315_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_83316_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_83317_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_83318_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_83319_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_83320_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_83321_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_83322_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_83323_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_83324_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_83325_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_83326_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_83327_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_83328_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_83329_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_83330_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_83331_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_83332_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_83333_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_83334_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_83335_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_83336_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_83337_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_83338_ActivityName = {
    Text = "Abismo de corrosión"
  },
  Activity_84175_ActivityName = {
    Text = "Viaje de ritmo"
  },
  Activity_84175_ActivityTips = {
    Text = "Reglas del evento:\n1. Reclama recompensas en Crónica Recursiva tras completar las tareas designadas.\n2. Las tareas están agrupadas y se desbloquea un grupo cada día tras comenzar el evento.\n3. Desbloquear Peregrinación Archivos otorga recompensas adicionales por completar tareas.\n4. Nota: Peregrinación Archivos activado solo surte efecto en este evento específico de Crónicas del Guardián del Secreto."
  },
  Activity_84176_ActivityName = {
    Text = "Viaje de la Cuerda del Tiempo"
  },
  Activity_84176_ActivityTips = {
    Text = "Reglas del evento:\n1. Reclama recompensas en Viaje Temporal tras completar las tareas designadas.\n2. Las tareas están agrupadas y se desbloquea un grupo cada día tras comenzar el evento.\n3. Desbloquear Archivo Premium otorga recompensas adicionales por completar tareas.\n4. Nota: Archivo Premium activado solo surte efecto en este evento específico de Crónicas del Guardián del Secreto."
  },
  Activity_89008_ActivityName = {
    Text = "Seguimiento resonante en la dimensión"
  },
  Activity_89008_ActivityPlot = {
    Text = "Ella ha atravesado incontables Dimensiones, incontables mundos, y experimentado incontables esperanzas y desesperaciones, pero nunca se detendrá. Porque sabe exactamente dónde está su destino — donde sea que tú estés."
  },
  Activity_89008_ActivityTips = {
    Text = "<Title:Breve introducción>\n1. Durante el evento, los Guardianes que inicien sesión diariamente pueden reclamar las recompensas de registro diario en \"Seguido a través de las dimensiones\".\n2. Las recompensas se desbloquearán según los días acumulados de inicio de sesión y se restablecerán a las 9:00 (GMT+8) cada día.\n\n<Title:Misión limitada>\nDurante el evento, si inicias sesión acumuladamente durante 7 días, podrás completar la misión limitada y recibir \"Vale de Ropa Fantástica Básico (Fase 1)\" *1.\nEntre las 9:00 del 26 de mayo y las 9:00 del 9 de junio (GMT+8), podrás usar el \"Vale de Ropa Fantástica Básico (Fase 1)\" en la \"Tienda: Trajes mágicos por encargo\" para canjear trajes mágicos sencillos.\nPara obtener más información sobre otras formas de conseguir el \"Vale de Ropa Fantástica Básico (Fase 1)\", visita la comunidad y consulta los anuncios."
  },
  Activity_89008_BannerText = {
    Text = "Iniciar sesión para recibir muchos Núcleos Inmaculados"
  },
  Activity_89576_ActivityName = {
    Text = "Que la esperanza vuelva a brotar"
  },
  Activity_89576_ActivityPlot = {
    Text = "Inicia sesión diariamente para recibir la rueda del destino SSR conmemorativa \"Renacimiento en la Tierra de la Nada\", ¡un total de 16!"
  },
  Activity_89576_ActivityTips = {
    Text = "<Title:Breve introducción>\nEl mundo se está desmoronando. En un mundo así, la desesperanza y el dolor son lo habitual. Debo acostumbrarme. Pero... aún hay calidez escondida en mi corazón, esperando a salir a la luz.\n\n<Title:Reglas del evento>\n· Durante el evento, los Secret Keepers podrán recibir diariamente la rueda del destino SSR conmemorativa «Renacimiento en la Tierra de la Nada» en «Que la esperanza germine una vez más» tras iniciar sesión, un total de 16 veces.\n· Las recompensas se desbloquearán según los días acumulados de inicio de sesión del Secret Keeper. Las recompensas diarias se renovarán a las 9:00 (GMT+8).\n\n."
  },
  Activity_89576_BannerText = {
    Text = "Rueda del destino SSR limitada gratis"
  },
  Activity_89729_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_89730_ActivityName = {
    Text = "Prisionero del espejo"
  },
  Activity_89730_ActivityPlot = {
    Text = "Pájaro, pájaro, ¿por qué tienes grilletes rotos en los pies?\nPájaro, pájaro, ¿por qué lloras solo en lo alto del cielo?\nRompe las espinas, escapa de la jaula, vuelas con tus alas sobre el vasto mar de arena, pero tus tristes llamados no cesan. ¿Quién es, después de todo, el compañero leal que buscas? ¿Dónde está, después de todo, el hogar verdadero que anhelas?"
  },
  Activity_89730_ActivityStageEndContent = {
    Text = "Evento finalizado, actualmente solo disponible \"Avididad de conocimiento\""
  },
  Activity_89730_ActivityTips = {
    Text = "<Title:Descripción del evento>\n1. Durante el evento, los Guardianes podrán recolectar la moneda de evento \"Libro del Conocimiento Común\", \"Libro del Conocimiento Matemático\" y \"Libro del Conocimiento Literario\" a través de las actividades limitadas \"Más allá del horizonte\", \"Recorrido Onírico\" y \"Recompensas de Logros\". Estas monedas podrán ser utilizadas en \"Deseo de conocimiento\" para adquirir artículos, incluyendo la rueda de destino SR exclusiva del evento \"Pluma Solitaria\", Núcleo de Lumen, Núcleo Puro, etc.\n2. Durante el evento, \"Mundo de Sueños Extraños: Más allá del horizonte - Parte 1\" estará disponible gratuitamente por tiempo limitado. ¡Al completar los logros del evento también podrás obtener el avatar exclusivo \"Con la Llave de plata: Castor\"!\n\n<Title:Duración del evento>\n1. Del 2 de junio a las 9:00 al 16 de junio a las 9:00 (GMT+8), todas las actividades del evento estarán disponibles.\n2. Del 16 de junio a las 9:00 al 23 de junio a las 9:00 (GMT+8), solo estará disponible \"Deseo de conocimiento\" y la recompensa de logros.\n\n<Title:Más allá del horizonte>\n1. \"Más allá del horizonte\" contiene 7 etapas, cada una se desbloqueará automáticamente un día después de la anterior.\n2. Cada intento consumirá 120 puntos de neuropéptido, y al superar con éxito la etapa obtendrás moneda de evento.\n3. Al completar una etapa, se desbloqueará su función de \"Repetición\". Ten en cuenta que al usar la función de \"Repetición\" no se obtendrá tasa de sincronización.\n4. Puedes utilizar aliados de los Alumnis para ayudarte a pasar las etapas más fácilmente.\n\n<Title:Deseo de conocimiento>\n\"Deseo de conocimiento\" cuenta con tres tiendas, con horarios de apertura como sigue:\n· \"Clases electivas generales\": se abre el 2 de junio a las 9:00.\n· \"Clase optativa de ciencias\": se abre el 4 de junio a las 9:00.\n· \"Clase optativa de literatura\": se abre el 6 de junio a las 9:00.\nEn las tiendas puedes seleccionar artículos y comprarlos directamente.\n\n<Title:Bonificaciones del evento>\n1. Si los Guardianes poseen ciertos Cuerpos Despertados o Ruedas de Destino específicas (no es necesario tenerlas en combate), obtendrán bonificaciones adicionales en la caída de \"Libro del Conocimiento Común\", \"Libro del Conocimiento Matemático\" y \"Libro del Conocimiento Literario\" en las recompensas de las misiones de \"Más allá del horizonte\". Las bonificaciones específicas son las siguientes:\n· Cuerpo Despertado \"Castor\": con Despertar Espiritual 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%.\n· Rueda de Destino SSR \"Libertad Insoportable\": con Posición superpuesta 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%.\n· Rueda de Destino SR \"Pluma Solitaria\": con Posición superpuesta 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%.\n2. Las bonificaciones de \"Bonificación del evento\" de diferentes Cuerpos Despertados o Ruedas de Destino se acumulan.\n3. Especialmente, las recompensas por primera vez en dificultad Locura no se verán afectadas por las \"Bonificaciones del evento\".\n\n<Title:Recorrido Onírico>\n1. Se obtienen automáticamente 60 \"Libros del Conocimiento Común\" cada hora, con un máximo de almacenamiento de 25 horas.\n\n<Title:Mundo de Sueños Extraños>\n1. Durante el evento, \"Mundo de Sueños Extraños: Más allá del horizonte - Parte 1\" estará disponible gratuitamente.\n2. Al finalizar el evento, se conservará el progreso en \"Mundo de Sueños Extraños: Más allá del horizonte - Parte 1\", y al completar eventos de investigación no terminados durante el evento también se obtendrán las mismas recompensas. Si no desbloqueaste \"Mundo de Sueños Extraños: Más allá del horizonte - Parte 1\" durante el evento, aún podrás desbloquearlo después del evento consumiendo 7 \"Punto de partida real\".\n3. Independientemente de si es durante o fuera del periodo del evento, al completar \"Mundo de Sueños Extraños: Más allá del horizonte - Parte 1\" obtendrás la insignia \"Llave: Burla del destino\"."
  },
  Activity_89730_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_89899_ActivityName = {
    Text = "Confección de ropa ilusoria"
  },
  Activity_89899_ActivityTips = {
    Text = "<Title:Descripción del evento>\n1. Durante el evento, los Secret Keepers pueden realizar sorteos utilizando el \"lente monocromático de ilusión\". La cantidad necesaria de \"lentes monocromáticos de ilusión\" aumentará con cada sorteo.\n2. La Ilusión de vestimenta de la llave plateada puede obtenerse a partir de la quinta tirada. Al completar 10 sorteos, se garantiza recibir la Ilusión de vestimenta de la llave plateada de ese periodo.\n3. Al finalizar el evento, si quedan \"lentes monocromáticos de ilusión\" restantes, se convertirán automáticamente en líquido fuente."
  },
  Activity_89899_BannerText = {
    Text = "¡Evento de sorteo limitado por tiempo!"
  },
  Activity_90052_ActivityName = {
    Text = "Cerebro Corrupto"
  },
  Activity_90052_ActivityTips = {
    Text = "<Title:Reglas del evento>\n· Durante el evento «Cerebro en putrefacción», los guardianes pueden utilizar equipos preestablecidos que incluyan a «Dol, la Fundida» para experimentar ilimitadas veces las misiones designadas.\n· Al jugar las misiones del evento, no se puede ajustar la formación de cuerpos despiertos en el equipo.\n<Title:Recompensas del evento>\n· Tras completar por primera vez el desafío de una misión, se podrá reclamar una recompensa de prueba en la interfaz del evento."
  },
  Activity_90493_ActivityName = {
    Text = "Entrenamiento de combate"
  },
  Activity_90493_ActivityTips = {
    Text = "Reglas del evento:\n1. Los Guardianes pueden aprender y practicar contenido de combate relevante en los Niveles correspondientes.\n2. Cuando los Guardianes Pasen los Niveles de entrenamiento práctico correspondientes, se pueden reclamar recompensas en \"Entrenamiento Práctico\"."
  },
  Activity_90861_ActivityName = {
    Text = "Destino conjugado"
  },
  Activity_90861_ActivityTips = {
    Text = "<Title:Destino conjugado>\nEsta Crónica Temporal contiene 8 paquetes de regalo. El primer paquete de regalo se puede reclamar gratis directamente, mientras que los paquetes de regalo 2–8 requieren comprar \"Destino conjugado\" antes de poder reclamarlos.\nDespués de comprar \"Destino conjugado\", las recompensas del 2.º paquete de regalo se pueden reclamar de inmediato; los paquetes de regalo siguientes requieren esperar un cierto período de tiempo antes de poder reclamarlos.\n¡Comprar \"Destino conjugado\" antes de las 9:00 del 20 de abril también otorgará recompensas adicionales: avatar exclusivo \"Tejedor del destino\" e \"Invitación del Ser Inmaterial\" ×10! Comprar después de las 9:00 del 20 de abril ya no otorgará las recompensas exclusivas por tiempo limitado.\nDespués de la compra, la duración de esta Crónica Temporal se volverá permanente, y el evento se cerrará el día después de que se hayan reclamado todos los paquetes de regalo.\n\"Destino conjugado\" estará disponible para comprar hasta las 9:00 del 18 de mayo."
  },
  Activity_90861_BannerText = {
    Text = "¡Evento especial de Crónica Temporal por tiempo limitado!"
  },
  Activity_90863_ActivityName = {
    Text = "Artesanía de Deseos Infinitos"
  },
  Activity_90863_ActivityTips = {
    Text = "<Title:Artesanía de Deseos Infinitos>\nEste evento de Crónicas del Guardián del Secreto incluye 8 paquetes de regalo; el primer paquete de regalo puede reclamarse de forma gratuita.\nDespués de adquirir \"Artesanía de Deseos Infinitos\", puedes reclamar inmediatamente el 2.º paquete de regalo y desbloquear los paquetes del 3 al 8 tras períodos de espera específicos.\n¡Compra antes del 24 de agosto a las 9:00 AM para recibir adicionalmente el avatar exclusivo \"Engaño en Movimiento\" e \"Invitación del Ser Inmaterial\" ×10!\nLas compras realizadas después de este momento no incluirán estas recompensas exclusivas de tiempo limitado. \"Artesanía de Deseos Infinitos\" está disponible por tiempo limitado; por favor, completa tu compra antes del 21 de septiembre a las 9:00 AM. Tras la compra, el tiempo de finalización del evento de Crónicas del Guardián del Secreto se extenderá hasta el 28 de septiembre a las 9:00 AM, ¡dando a todos los Guardianes tiempo suficiente para reclamar sus recompensas!"
  },
  Activity_90863_BannerText = {
    Text = "¡Evento especial de Crónica Temporal por tiempo limitado!"
  },
  Activity_90864_ActivityName = {
    Text = "Elegía del jardín de cráneos · Viaje del fin"
  },
  Activity_90864_ActivityTips = {
    Text = "<Title:Ossuario Antífona: Crónica Temporal>\n·Esta Crónica Temporal contiene 8 paquetes, de los cuales el primer paquete puede reclamarse directamente de forma gratuita; los paquetes del 2 al 8 solo podrán reclamarse tras adquirir \"Ossuario Antífona: Crónica Temporal\".\n·Tras adquirir \"Ossuario Antífona: Crónica Temporal\", podrás reclamar inmediatamente la recompensa del segundo paquete; los paquetes siguientes deberán esperar un periodo determinado antes de poder ser reclamados.\n·Si adquieres antes del 21 de julio a las 9:00 (GMT+8), también obtendrás el avatar exclusivo \"La mirada hambrienta de la noche eterna\" y \"Invitación del Ser Inmaterial\" ×10. Después de las 9:00 del 21 de julio, ya no se podrán obtener las recompensas exclusivas por tiempo limitado.\n·Disponible hasta: 18 de agosto a las 9:00 (GMT+8)."
  },
  Activity_90865_ActivityName = {
    Text = "Texto temporal"
  },
  Activity_90865_ActivityTips = {
    Text = "<Title:Movimiento fetal del abismo marino: Crónica Temporal>\n·Esta Crónica Temporal contiene 8 paquetes. El primer paquete puede reclamarse de forma gratuita.\n·Los paquetes del 2 al 8 solo podrán reclamarse tras comprar \"Movimiento fetal del abismo marino: Crónica Temporal\".\n·Tras la compra, podrás reclamar inmediatamente el segundo paquete. Los paquetes restantes podrán reclamarse después de periodos de espera específicos.\n·Para una bonificación exclusiva, compra antes del 17 de noviembre a las 9:00 para recibir el avatar \"Endecha del Aequor\" y 10 \"Invitación del Ser Inmaterial\". Esta oferta es limitada y no estará disponible después de la fecha límite.\n·Ten en cuenta: \"Movimiento fetal del abismo marino: Crónica Temporal\" solo está disponible por tiempo limitado y ya no podrá adquirirse después del 15 de diciembre a las 9:00."
  },
  Activity_91026_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_91027_ActivityName = {
    Text = "Gran conquista"
  },
  Activity_91027_ActivityPlot = {
    Text = "¡Una era gloriosa tal vez al final perezca, mas la voluntad de los grandes guerreros jamás desaparecerá! \n Las tumbas no pueden enterrarlos, las cadenas no pueden domarlos. \n Cuando surge un nuevo destino, deliciosas carnes asadas los aguardan al final del camino de conquista; los guerreros lanzan su acometida y reclaman como suyo el glorioso botín. \n ¡Cantemos al valor imperecedero, al sagrado imperio! \n ¡Roma! ¡Roma! \n \n"
  },
  Activity_91027_ActivityStageEndContent = {
    Text = "Evento finalizado, actualmente solo puedes participar en \"Ofrecer ofrenda\""
  },
  Activity_91027_ActivityTips = {
    Text = "<Title:Descripción del evento>\n1. Durante el evento, los Guardián pueden recolectar la moneda del evento \"Delicioso asado de León\" a través de la actividad temporal \"Caza Divina\". Con esta moneda podrás comprar artículos en la sección \"Ofrecer tributo\", incluyendo Núcleo de Lumen y Núcleo Puro.\n2. Durante el evento, \"Mundo de Sueños Extraños: Dominio Culinario\" se desbloqueará gratuitamente por tiempo limitado.\n\n<Title:Duración del evento>\n1. Del 30 de junio a las 9:00 al 21 de julio a las 9:00 (GMT+8), todas las actividades del evento estarán disponibles.\n2. Del 21 de julio a las 9:00 al 28 de julio a las 9:00 (GMT+8), solo estarán disponibles \"Ofrecer tributo\" y las recompensas por logros.\n\n<Title:Caza Divina>\n1. \"Caza Divina\" contiene 5 niveles, los cuales se abrirán automáticamente cada 2 días.\n2. Cada desafío consumirá 120 puntos de neuropéptido, y al superarlo obtendrás moneda del evento.\n3. Al completar un nivel se desbloqueará su función de \"Repetición\". Ten en cuenta que al usar la función \"Repetición\" no se obtendrá tasa de sincronización.\n4. Puedes usar el apoyo de los Alumnis para ayudarte a pasar los niveles más fácilmente.\n\n<Title:Ofrecer tributo> En la tienda \"Ofrecer tributo\" podrás usar la moneda del evento \"Delicioso asado de León\" para comprar directamente los artículos deseados.\n\n<Title:Mundo de Sueños Extraños>\n1. Durante el evento, \"Mundo de Sueños Extraños: Dominio Culinario\" podrá desbloquearse gratuitamente.\n2. Al finalizar el evento, se conservará el progreso de investigación de \"Mundo de Sueños Extraños: Dominio Culinario\", y podrás obtener recompensas de investigación iguales a las del periodo del evento al completar eventos de investigación no terminados durante el mismo. Si no desbloqueaste \"Mundo de Sueños Extraños: Dominio Culinario\" durante el evento, aún podrás desbloquearlo después del evento consumiendo 7 Punto de partida real.\n3. Independientemente de si es durante o fuera del periodo del evento, podrás obtener \"Posse: Resolución Voraz\" al completar \"Mundo de Sueños Extraños: Dominio Culinario\"."
  },
  Activity_91027_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_91112_ActivityName = {Text = "Mitsuka"},
  Activity_91112_ActivityTips = {
    Text = "<Title:Reglas del evento>\n· Durante el evento \"Princesa de los Mil Abanicos\", los Secret Keepers pueden usar equipos preestablecidos del sistema que incluyen a la Princesa de los Mil Abanicos para experimentar las etapas designadas un número ilimitado de veces.\n· Durante la experiencia en el evento, no es posible ajustar a los Despertados dentro del equipo.\n<Title:Recompensas del evento>\n· Tras completar el desafío de la etapa por primera vez, podrás reclamar la recompensa de prueba en la interfaz del evento."
  },
  Activity_91355_ActivityName = {
    Text = "Homenaje al Recuerdo del Viaje · Cápítulo de las Estrellas III"
  },
  Activity_91355_ActivityPlot = {
    Text = "Un recuerdo sellado y archivado, un viaje registrado hacia el pasado. En los momentos de remembranza, no olvides ofrecer tu reverente Visitar."
  },
  Activity_91356_ActivityName = {
    Text = "Crónicas de la Ciudad Perdida"
  },
  Activity_91356_ActivityTips = {
    Text = "Reglas del evento:\n1. Completa tareas para reclamar recompensas en Crónicas del Osario\n2. Crónicas del Osario permanece accesible de forma permanente\n3. Desbloquea el Archivo Premium para obtener recompensas adicionales al completar tareas\nNota: El Archivo Premium activado solo tiene efecto en este evento de Crónicas."
  },
  Activity_91719_ActivityName = {
    Text = "Vale de intercambio de moda Fase 2"
  },
  Activity_91719_ActivityPlot = {
    Text = "Vale de intercambio de moda Fase 2"
  },
  Activity_91719_ActivityTips = {
    Text = "<Title:Descripción del evento>\n1. Durante el evento, los Secret Keepers pueden obtener Vale de personalización de ropa sencilla - Ilusión a través de otras actividades"
  },
  Activity_91728_ActivityName = {
    Text = "El Apóstol del Mar"
  },
  Activity_91728_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"El Apóstol del Mar\", los Guardianes pueden usar equipos predefinidos del sistema que incluyen a Miryam para experimentar los niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se permiten ajustes a los Cuerpos Despertados en la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío del nivel por primera vez, los jugadores pueden reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_94858_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_94859_ActivityName = {
    Text = "Viaje estival"
  },
  Activity_94859_ActivityTips = {
    Text = "Reglas del evento: \n1. Los Secret Keepers que completen las tareas designadas pueden reclamar recompensas en \"Viaje de Verano\". \n2. Después de desbloquear \"Viaje Avanzado\", se pueden obtener recompensas adicionales al completar misiones. \n3. La compra de \"Viaje Avanzado\" tiene un límite de tiempo; una vez pasado el plazo, no se podrá comprar. Se recomienda a los Secret Keepers que compren antes del 6 de octubre a las 9:00. \n4. Tenga en cuenta: el \"Viaje Avanzado\" desbloqueado en esta actividad solo es válido durante la duración de esta actividad. Se recomienda a los Secret Keepers que consuman de manera razonable."
  },
  Activity_94859_BannerText = {
    Text = "¡Evento especial de Crónica Temporal por tiempo limitado!"
  },
  Activity_94860_ActivityName = {
    Text = "El verano eterno bajo la luz del Sol Negro"
  },
  Activity_94860_ActivityPlot = {
    Text = "Verano, playa, sol abrasador y muchos rostros conocidos.\nBajo la luz del sol negro, olvida todo y sumérgete en esta ilusión desbordante que satisface todos tus anhelos."
  },
  Activity_94860_ActivityTips = {
    Text = "<Title:Introducción al evento>\n1. Durante el evento, ¡el desbloqueo gratuito por tiempo limitado de \"Mundo de Sueños Extraños: Adiós Nunca Jamás\"!\n2. Durante el evento, al iniciar sesión acumulativamente durante 7 días, podrás obtener \"Núcleo de Lumen\"*10 en \"Fiesta estival sin fin\", y el día 7 recibirás un avatar de batalla exclusivo \"Voleibol 'Gran General'\".\n\n<Title:Tiempo del evento>\n1. Del 1 de septiembre a las 9:00 al 6 de octubre a las 9:00 (GMT+8), todos los eventos son participables.\n\n<Title:Mundo de Sueños Extraños>\n1. Durante el evento, \"Mundo de Sueños Extraños: Adiós Nunca Jamás\" se puede desbloquear gratuitamente.\n2. Al finalizar el evento, el progreso de la investigación de \"Mundo de Sueños Extraños: Adiós Nunca Jamás\" se mantendrá, y al completar los eventos de investigación no realizados durante el evento, se podrán obtener recompensas de investigación consistentes con las del período del evento. Si no se desbloqueó \"Mundo de Sueños Extraños: Adiós Nunca Jamás\" durante el evento, aún se podrá desbloquear después del evento consumiendo \"Punto de partida real\"*7.\n3. Independientemente de si se completó durante el evento, al terminar \"Mundo de Sueños Extraños: Adiós Nunca Jamás\" se puede obtener \"Posse: Recuerdo del verano inmovilizado\"."
  },
  Activity_94860_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_95190_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_95191_ActivityName = {
    Text = "La deslumbrante caída de luz de innumerables mundos"
  },
  Activity_95191_ActivityPlot = {
    Text = "Cantan alabanzas inolvidables, dando la bienvenida al Señor inmortal.\nÉl vendrá desde el cielo más alto con innumerables destellos, proclamando su gloria eterna.\nCuando Él llegue, una luz ámbar cubrirá el mundo.\nEste es el funeral que Él le ofrece al mundo."
  },
  Activity_95191_ActivityStageEndContent = {
    Text = "El evento ha Terminado. Actualmente, solo \"Base Oculta\" está disponible."
  },
  Activity_95191_ActivityTips = {
    Text = "<Title:Resumen del evento>\n1. Durante el periodo del evento, los Gardian del secreto pueden conseguir las monedas de evento Sello de la Riqueza, Sello de la Muerte y Sello de Guerra a través de los modos de juego de tiempo limitado \"Caza de la Ceniza\", \"La Fiesta sin Altercados\" y las \"Recompensas de logros\". Estas monedas pueden usarse para comprar objetos en \"Base Oculta\", incluida la Rueda del destino SR exclusiva del evento \"Sol Impending\", el Núcleo de Lumen, el Núcleo Puro y más.\n2. Durante el periodo del evento, \"Día polar eterno\" estará disponible de forma gratuita, ¡y completar los logros del evento también otorgará el avatar exclusivo del evento \"Por la Llave de Plata: Katie Gula\"!\n\n<Title:Duración del evento>\n1. Del 18 de agosto a las 9:00 al 1 de septiembre a las 9:00 (GMT+8), todos los modos de juego del evento estarán disponibles.\n2. Del 1 de septiembre a las 9:00 al 8 de septiembre a las 9:00 (GMT+8), solo estarán disponibles \"Base Oculta\" y las Recompensas de logros.\n\n<Title:Caza de la Ceniza>\n1. \"Caza de la Ceniza\" contiene 7 fases; se desbloqueará automáticamente 1 fase cada día.\n2. Cada desafío consume 120 de Morfina, y completarlo con éxito otorga moneda del evento.\n3. Al superar una fase, se desbloquea su función \"Reproducir\". Ten en cuenta que no se obtiene Tasa de sincronización al usar la función \"Reproducir\".\n4. Puedes usar la ayuda de Exalumnos para superar las fases con mayor facilidad.\n\n<Title:Base Oculta>\nHay tres tiendas en \"Base Oculta\", con los siguientes horarios de apertura:\nCofre de Tesoros: se abre a las 9:00 del 18 de agosto.\nHabitación de Comisiones: se abre a las 9:00 del 20 de agosto.\nCampamento de Guerra: se abre a las 9:00 del 22 de agosto.\nPuedes seleccionar y comprar directamente objetos en las tiendas.\n\n<Title:Bonificaciones del evento>\n1. Poseer a Despertados o Ruedas del destino específicos (no es necesario desplegarlos) otorga bonificaciones de obtención de Sello de la Riqueza, Sello de la Muerte y Sello de Guerra en las recompensas de las fases de \"Caza de la Ceniza\". Las bonificaciones específicas son las siguientes:\nDespertado \"Katie Gula\": Despertar Espiritual 0/1/2/3 o superior, otorga una bonificación del 20%/30%/40%/50%.\nRueda del destino SSR \"Muerte ámbar\": Posición superpuesta 0/1/2/3 o superior, otorga una bonificación del 20%/30%/40%/50%.\nRueda del destino SR \"Sol Impending\": Posición superpuesta 0/1/2/3 o superior, otorga una bonificación del 20%/30%/40%/50%.\n2. Las bonificaciones de diferentes Despertados o Ruedas del destino se acumulan.\n3. Nota especial: las recompensas de la primera victoria para la dificultad locura no se ven afectadas por las bonificaciones del evento.\n\n<Title:La Fiesta sin Altercados>\n1. Obtén automáticamente 60 de Sello de la Riqueza cada hora, con un almacenamiento máximo de 25 horas.\n\n<Title:Inmersión en la conciencia>\n1. Durante el evento, \"Día polar eterno\" se podrá desbloquear de forma gratuita.\n2. Tras finalizar el evento, se conservará el progreso de investigación de \"Día polar eterno\". Si completas eventos de investigación sin terminar tras el evento, también recibirás las mismas recompensas de investigación que durante el evento. Si \"Día polar eterno\" no se desbloqueó durante el evento, se podrá seguir desbloqueando consumiendo 3 Punto de partida real tras finalizar el evento.\n3. Independientemente de si es durante el evento o no, superar \"Inmersión en la conciencia: Día polar eterno\" otorga \"Posse: Sol Eterno\"."
  },
  Activity_95191_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_95492_ActivityName = {
    Text = "Recompensa del Rey"
  },
  Activity_95492_ActivityPlot = {
    Text = "Es un gobernante generoso, bondadoso y compasivo que reina sobre un reino de muerte. Bienvenido, extraño que aún no ha muerto, tu aroma exquisito y fragante ya ha ganado su favor. Acepta este regalo; las puertas de este castillo siempre estarán abiertas para ti."
  },
  Activity_95492_ActivityTips = {
    Text = "<Title:Descripción>\n1. Durante el evento, los Secret Keepers que inicien sesión diariamente pueden reclamar las recompensas del día en \"Recompensa del Rey\".\n2. Las recompensas se desbloquearán según los días acumulados de inicio de sesión y se restablecerán a las 9:00 (GMT+8) cada día.\n"
  },
  Activity_95492_BannerText = {
    Text = "Iniciar sesión para recibir muchos Núcleos Puros"
  },
  Activity_95977_ActivityName = {
    Text = "La estética de los no muertos"
  },
  Activity_95977_ActivityPlot = {
    Text = "La muerte, lejos de ser el final de la vida. \nNo temas a la muerte, querido huésped. \nEn el ritual festivo, junto con ese amable anfitrión, serás testigo de la estética que pertenece a los espíritus."
  },
  Activity_95977_ActivityStageEndContent = {
    Text = "Evento finalizado, actualmente solo disponible \"Salón del Castillo\""
  },
  Activity_95977_ActivityTips = {
    Text = "<Title:Descripción del evento>\nDurante el evento, los Guardián pueden recolectar monedas de evento a través de las actividades limitadas \"Fiesta de las Almas\" y \"Recompensas por logros\". Las monedas de evento pueden ser utilizadas en el \"Restaurante del Palacio Real\" para intercambiar y obtener recompensas de objetos, incluyendo la Rueda del destino SR exclusiva del evento \"Manjar Exquisito\", Piedra filosofal, Núcleo Puro, Núcleo de Lumen, entre otros.\n\n<Title:Duración del evento>\n1. Del 21 de julio 9:00 al 4 de Agosto 9:00 (GMT+8), todas las actividades estarán disponibles.\n2. Del 4 de Agosto 9:00 al 11 de Agosto 9:00 (GMT+8), solo permanecerán disponibles el \"Restaurante del Palacio Real\" y las \"Recompensas por logros\", el resto de contenidos finalizarán y no estarán disponibles.\n\n<Title:Fiesta de las Almas>\n1. \"Fiesta de las Almas\" contiene 5 misiones, se abrirá 1 cada 2 días.\n2. Cada desafío consumirá 120 puntos de neuropéptido, al vencer obtendrás monedas de evento.\n3. Al completar una misión se desbloqueará su función de \"Repetición\". Por favor, ten en cuenta: al usar la función de \"Repetición\" no se obtendrá tasa de sincronización.\n4. Puedes usar el apoyo de la Hermandad para ayudarte a pasar las misiones más fácilmente.\n\n<Title:Bonificaciones del evento>\n1. Si el Guardián posee ciertos Cuerpo Despertado o Rueda del destino específicas (no es necesario tenerlas activas), podrá obtener bonificaciones adicionales de caída de \"Huesos Podridos\" en las recompensas de las misiones de \"Fiesta de las Almas\" (incluyendo Repetición), las bonificaciones específicas son las siguientes:\nCuerpo Despertado \"Doresain\": Despertar Espiritual 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%\nRueda del destino SSR \"Beso del Descanso\": Posición superpuesta 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%\nRueda del destino SR \"Manjar Exquisito\": Posición superpuesta 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%\n2. Las \"Bonificaciones del evento\" de diferentes Cuerpo Despertado o Rueda del destino se aplican de forma acumulativa.\n3. Especialmente, las recompensas por primera vez en dificultad Locura no se verán afectadas por las \"Bonificaciones del evento\".\n\n<Title:Restaurante del Palacio Real>\n1. Cada \"envío de informe\" consumirá 750 \"Huesos Podridos\" y obtendrás aleatoriamente una de las cinco recompensas del \"Restaurante del Palacio Real\".\n2. Las recompensas de objetos del \"Restaurante del Palacio Real\" se dividen en dos tipos: \"Objeto especial\" y \"Objeto normal\". Al reiniciar se podrá restablecer la cantidad restante de recompensas de \"Objeto especial\" hasta el límite máximo, las reglas específicas son las siguientes:\n(1) Primeros 5 reinicios: cuando ya no quede cantidad disponible de \"Objeto especial\", el Guardián podrá elegir reiniciar, al hacerlo se restablecerá la cantidad disponible de \"Objeto especial\" y \"Objeto normal\" hasta el límite máximo; también puedes elegir continuar intercambiando, cuando ya no quede cantidad disponible de \"Objeto normal\", deberás reiniciar para poder seguir intercambiando.\n(2) A partir del sexto reinicio: solo podrás reiniciar cuando ya no quede cantidad disponible de \"Objeto normal\", al reiniciar se restablecerá la cantidad disponible de \"Objeto normal\" hasta el límite máximo, pero ya no se restablecerá la cantidad de \"Objeto especial\".\n3. Después de las 9:00 del 11 de Agosto (GMT+8), los \"Huesos Podridos\" restantes no canjeados serán reciclados según la proporción de \"Rosa Dorada*40\" por cada uno, por favor recuerda revisar tu correo."
  },
  Activity_95977_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_95978_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual I"
  },
  Activity_95978_ActivityPlot = {
    Text = "Después de la compra, \"Dursain\" se puede activar <BlueQuality:Iluminar 3>"
  },
  Activity_95979_ActivityName = {
    Text = "El Señor de los Sepulcros"
  },
  Activity_95979_ActivityTips = {
    Text = "<Title:Reglas del evento>\n· Durante el evento «Señor de las Tumbas», los Secret Keepers pueden utilizar equipos preestablecidos del sistema que incluyen a Dullahan para experimentar ilimitadamente las misiones designadas.\n· Durante la experiencia de las misiones del evento, no se pueden ajustar los Despertados en la formación.\n<Title:Recompensas del evento>\n· Tras completar por primera vez el desafío de la misión, se pueden reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_95980_ActivityName = {
    Text = "Caja de Regalo de Fijación de Núcleo Espiritual II"
  },
  Activity_95980_ActivityPlot = {
    Text = "Después de la compra, \"Duresein\" se puede activar\n<BlueQuality:Profundidad de personalidad +4, desbloquear sobreexaltación>"
  },
  Activity_96174_ActivityName = {
    Text = "El Detective Afortunado"
  },
  Activity_96174_ActivityTips = {
    Text = "<Title:Reglas del evento>\n Durante el evento \"El Detective Afortunado\", los Guardianes pueden usar formaciones preestablecidas del sistema que contienen a Ryker para experimentar etapas designadas de forma ilimitada.\nAl experimentar las etapas del evento, no se pueden ajustar los Cuerpos Despertados en la formación. \n<Title:Recompensas del evento>\n Tras completar con éxito el desafío de etapa por primera vez, puedes reclamar recompensas de prueba en la interfaz del evento."
  },
  Activity_96617_ActivityName = {
    Text = "Varios tonos de rojo arce"
  },
  Activity_96617_ActivityTips = {
    Text = "<Title:Reglas del evento>\n1. Los Secret Keepers que completen las misiones designadas del Archivo pueden reclamar recompensas en \"Varios tonos de rojo arce\".\n2. \"Varios tonos de rojo arce\" finalizará el 23 de marzo a las 9:00 (GMT+8).\n3. Después de desbloquear el \"Archivo Premium\", se pueden obtener recompensas adicionales al completar misiones.\n4. Tenga en cuenta: el \"Archivo Premium\" desbloqueado en esta actividad solo será válido durante esta actividad. Por favor, los Secret Keepers consuman de manera razonable y prudente."
  },
  Activity_96617_BannerText = {
    Text = "¡Evento especial de Crónica Temporal por tiempo limitado!"
  },
  Activity_96838_ActivityName = {
    Text = "Texto temporal"
  },
  Activity_96838_ActivityPlot = {
    Text = "Una explosión nuclear de color, un frenesí de formas. \n Un lienzo casi normal, cubierto por trazos de sangre, \n bajo la espátula, las almas en pena susurran temblorosas en el lado oscuro del lienzo. \n El arte más real y perfecto se oculta detrás de la locura y lo absurdo, \n solo la locura que rasga la superficie puede vislumbrar el interior del mundo."
  },
  Activity_96838_ActivityStageEndContent = {
    Text = "Evento finalizado, solo disponible \"Estudio de Pikman\""
  },
  Activity_96838_ActivityTips = {
    Text = "<Title:Resumen del evento>\n1. Durante el periodo del evento, los Gardian del secreto pueden conseguir las monedas de evento \"Tinte de la verdad\", \"Tinte del sueño ilusorio\" e \"Infección de locura\" a través del modo de juego de tiempo limitado \"Bizarre Sketch\" y las \"Recompensas de logros\". \"Tinte de la verdad\", \"Tinte del sueño ilusorio\" e \"Infección de locura\" pueden usarse para comprar objetos en el \"Estudio de Pikman\", incluida la Rueda del destino SR exclusiva del evento \"Pincel ansioso\", el Núcleo de Lumen, el Núcleo Puro y más.\n2. Durante el periodo del evento, \"Inmersión en la conciencia: Pintura de aberración\" estará disponible con acceso gratuito por tiempo limitado. ¡Completar los logros del evento también otorgará el avatar exclusivo del evento \"Por la Llave de Plata: Pickman\"!\n\n<Title:Duración del evento>\n1. Del 8 de septiembre a las 9:00 al 22 de septiembre a las 9:00 (GMT+8), se puede participar en todos los modos de juego del evento.\n2. Del 22 de septiembre a las 9:00 al 29 de septiembre a las 9:00 (GMT+8), solo se podrá participar en el \"Estudio de Pikman\" y las Recompensas de logros.\n\n<Title:Bizarre Sketch>\n1. \"Bizarre Sketch\" consta de 7 niveles; se desbloqueará automáticamente 1 nivel cada día.\n2. Cada desafío consumirá 120 de Morfina, y superar los desafíos otorgará moneda del evento.\n3. Tras superar un nivel, se desbloqueará la función \"Reproducir\" para dicho nivel. Ten en cuenta que usar la función \"Reproducir\" no otorgará Tasa de sincronización.\n4. Puedes usar la asistencia de Exalumnos para superar los niveles más fácilmente.\n\n<Title:Estudio de Pikman>\n1. El \"Estudio de Pikman\" cuenta con tres tiendas, que abren en los siguientes horarios:\n \"Estudio de Realidad\": se abre a las 9:00 del 8 de septiembre.\n \"Estudio de Sueños\": se abre a las 9:00 del 10 de septiembre.\n \"Estudio de locura\": se abre a las 9:00 del 12 de septiembre.\n2. Cada canje consumirá 750 de \"Tinte de la verdad\"/\"Tinte del sueño ilusorio\"/\"Infección de locura\", y otorgará al azar cinco recompensas de objetos del estudio.\n3. Las recompensas de objetos de cada estudio se dividen en \"Objeto especial\" y \"Objeto normal\". Durante los reinicios, la cantidad restante de recompensas de objetos especiales se puede restablecer al límite máximo, con las siguientes reglas específicas:\n(1) Para los dos primeros reinicios: cuando no quede ningún objeto especial, los Gardian del secreto pueden optar por reiniciar, lo que restablecerá la cantidad restante tanto de \"Objeto especial\" como de \"Objeto normal\" al límite máximo; también pueden optar por continuar canjeando. Cuando no quede ningún objeto normal, se deberá realizar un reinicio para poder seguir canjeando.\n(2) A partir del tercer reinicio: solo se podrá reiniciar cuando no quede ningún objeto normal, lo que restablecerá la cantidad restante de objetos normales al límite máximo. Los objetos especiales ya no se restablecerán.\n\n<Title:Bonificaciones del evento>\n1. Los Gardian del secreto que posean Despertados o Ruedas del destino específicos (no es necesario desplegarlos) pueden recibir bonificaciones de obtención adicionales de \"Tinte de la verdad\", \"Tinte del sueño ilusorio\" e \"Infección de locura\" en las recompensas de tareas de \"Bizarre Sketch\". Las bonificaciones específicas son las siguientes:\n Despertado \"Pickman\": Despertar Espiritual 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%.\n Rueda del destino SSR \"Paradoja del Realismo\": Posición superpuesta 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%.\n Rueda del destino SR \"Pincel ansioso\": Posición superpuesta 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%.\n2. Las \"Bonificaciones del evento\" de diferentes Despertados o Ruedas del destino se calculan de forma acumulativa.\n3. Cabe destacar que las recompensas por superar por primera vez el desafío de dificultad locura no se verán afectadas por las \"Bonificaciones del evento\".\n\n<Title:Inmersión en la conciencia>\n1. Durante el periodo del evento, \"Inmersión en la conciencia: Pintura de aberración\" se podrá desbloquear gratis.\n2. Tras finalizar el evento, se conservará el progreso de investigación de \"Inmersión en la conciencia: Pintura de aberración\". Si completas eventos de investigación que no se terminaron durante el evento, seguirás recibiendo las recompensas de investigación correspondientes a las del evento. Si \"Inmersión en la conciencia: Pintura de aberración\" no se desbloqueó durante el evento, se podrá seguir desbloqueando tras el evento consumiendo \"Punto de partida real\" *3.\n3. Independientemente de si es durante el evento o no, tras superar \"Inmersión en la conciencia: Pintura de aberración\", podrás obtener \"Posse: Color de la ilusión\"."
  },
  Activity_96838_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_96839_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_97190_ActivityName = {
    Text = "Viaje del Fénix de los Huesos"
  },
  Activity_97190_ActivityTips = {
    Text = "Reglas del evento: \n1. Los Secret Keepers que completen las tareas designadas del viaje pueden reclamar recompensas en \"Viaje del Descanso Final\". \n2. Después de desbloquear el \"Viaje Avanzado\", podrás recibir recompensas adicionales al completar las tareas. \n3. La compra del \"Viaje Avanzado\" en este evento tiene un límite de tiempo; una vez vencido, ya no será posible adquirirlo. Por favor, compra con criterio antes del 18 de agosto a las 9:00. \n4. Ten en cuenta: el \"Viaje Avanzado\" desbloqueado en este evento solo es válido durante el mismo. Por favor, consume con responsabilidad."
  },
  Activity_97190_BannerText = {
    Text = "¡Evento especial de Crónica Temporal por tiempo limitado!"
  },
  Activity_97297_ActivityName = {
    Text = "La Reina de Espinas"
  },
  Activity_97297_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"La Reina de Espinas\", los Guardianes pueden usar equipos predefinidos del sistema que incluyen a Wanda para experimentar los niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se permiten ajustes a los Cuerpos Despertados en la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío del nivel por primera vez, los jugadores pueden reclamar las recompensas de prueba en la interfaz del evento."
  },
  Activity_97672_ActivityName = {
    Text = "Ritual de sacrificio del nacimiento divino"
  },
  Activity_97672_ActivityPlot = {
    Text = "No es necesario lamentar más el pasado de este espléndido sacrificio.\nOfrece sangre y hueso, ofrece espíritu y carne, ofrece libertad, ofrece vida.\nElla está destinada a la suprema honor, está destinada a la agonía sin apoyo. Ella es la hija de Dios, ella es la madre de Dios.\nElla ha aceptado con agrado este destino aterrador y abominable."
  },
  Activity_97672_ActivityStageEndContent = {
    Text = "Evento finalizado, actualmente solo se puede participar en\"Siete días de creación\""
  },
  Activity_97672_ActivityTips = {
    Text = "<Title:Resumen del evento>\n1. Durante el evento, los Gardian del secreto pueden conseguir las monedas del evento \"Incienso calmante\", \"Aroma de pesadilla\" e \"Incienso atrapasueños\" a través del modo por tiempo limitado \"Siete días de creación\" y las \"Recompensas de logros\". \"Incienso calmante\", \"Aroma de pesadilla\" e \"Incienso atrapasueños\" se pueden usar para comprar objetos en la \"Cámara de la Madre divina\", entre ellos la Rueda del destino SR exclusiva del evento \"Toxina del anillo azul\", Núcleo de Lumen, Núcleo Puro y más. \n2. ¡Completar los logros del evento durante el evento también otorgará el avatar exclusivo del evento \"Por la Llave de Plata: Murphy: Falso Engendro\"!\n\n<Title:Duración del evento>\n1. Desde el 24 de noviembre a las 9:00 hasta el 15 de diciembre a las 9:00 (GMT+8), todos los modos de juego del evento estarán disponibles. \n2. Desde el 15 de diciembre a las 9:00 hasta el 22 de diciembre a las 9:00 (GMT+8), solo estarán disponibles la \"Cámara de la Madre divina\" y las Recompensas de logros. \n\n<Title:Siete días de creación>\n1. \"Siete días de creación\" incluye 7 fases, y cada día se abrirá automáticamente 1 fase. \n2. Cada desafío consumirá 120 puntos de Morfina, y completar los desafíos con éxito otorgará monedas del evento. \n3. Tras superar una fase, se desbloqueará la función \"Reproducir\" para esa fase. Nota: Usar la función \"Reproducir\" no otorgará Tasa de sincronización. \n4. Puedes usar la asistencia de Exalumnos para ayudarte a superar las fases con mayor facilidad. \n\n<Title:Fiesta de blasfemia>\n Tras el inicio del evento, recibirás automáticamente 60 de \"Incienso calmante\" cada hora, hasta un almacenamiento máximo de 25 horas. \n\n<Title:Cámara de la Madre divina>\n1. La \"Cámara de la Madre divina\" tiene tres tiendas con los siguientes horarios de apertura:\n\"Sueño Dulce de Caminos Diferentes\": abre a las 9:00 del 24 de noviembre.\n\"Sueño Profundo de Nacimiento Divino\": abre a las 9:00 del 25 de noviembre.\n\"Pesadilla sin esperanza\": abre a las 9:00 del 26 de noviembre. \n2. Cada ofrenda consumirá 750 de \"Incienso calmante\"/\"Aroma de pesadilla\"/\"Incienso atrapasueños\", otorgando al azar cinco recompensas de objetos de la cámara. \n3. Las recompensas de objetos de cada cámara se dividen en \"Objeto especial\" y \"Objeto normal\". Al reiniciar, puedes restablecer la cantidad restante de recompensas de objetos especiales al límite. Las reglas específicas son: \n(1) Para los primeros 2 reinicios: cuando no queden \"Objeto especial\", los Gardian del secreto pueden optar por reiniciar, lo que restablecerá al límite las cantidades restantes tanto de \"Objeto especial\" como de \"Objeto normal\". También pueden optar por seguir ofreciendo, pero cuando no queden \"Objeto normal\", se requiere un reinicio para continuar ofreciendo. \n(2) A partir del 3.er reinicio: solo se podrá realizar un reinicio cuando no queden \"Objeto normal\", lo que restablecerá al límite las cantidades restantes de \"Objeto normal\". Los \"Objeto especial\" ya no se reiniciarán. \n\n<Title:Bonificaciones del evento>\n1. Los Gardian del secreto que posean determinados Despertados o Ruedas del destino (no es necesario desplegarlos) pueden obtener bonificaciones de obtención adicionales de \"Incienso calmante\", \"Aroma de pesadilla\" e \"Incienso atrapasueños\" en las recompensas de tareas de fase de \"Siete días de creación\". Las bonificaciones específicas son las siguientes:\nDespertado \"Murphy: Falso Engendro\": Despertar Espiritual 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%.\nRueda del destino SSR \"Sueño en la Oscuridad\": Posición superpuesta 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%.\nRueda del destino SR \"Toxina del anillo azul\": Posición superpuesta 0/1/2/3 o superior, bonificación del 20%/30%/40%/50%. \n2. Las \"Bonificaciones del evento\" de diferentes Despertados o Ruedas del destino se calculan de forma acumulativa. \n3. Cabe destacar que las recompensas de primer desafío completado en la dificultad locura no se verán afectadas por las \"Bonificaciones del evento\"."
  },
  Activity_97672_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_97853_ActivityName = {
    Text = "Si todo sigue igual"
  },
  Activity_97853_ActivityPlot = {
    Text = "¿Alguna vez has imaginado cómo sería la vida de todos si la catástrofe no hubiera llegado? \n Tu poder para salvar el mundo ya no tiene lugar donde utilizarse, y cada día tienes que luchar por la vida cotidiana en el campus y ganar unos míseros créditos. En el patio ya no hay figuras entrenando para la batalla, en su lugar hay filas de carpas para actividades de clubes, junto con gritos de promoción y risas; cuando suena el timbre de salida, los estudiantes hambrientos se apresuran a llenar el comedor... \n Al tocar la puerta de las personas que te importan, ¿qué sonrisas verías?"
  },
  Activity_97853_ActivityStageEndContent = {
    Text = "[Si todo como siempre]Evento finalizado, actualmente solo puedes participar en \"Edificio de la Asociación de Estudiantes\""
  },
  Activity_97853_ActivityTips = {
    Text = "<Title:Descripción del evento>\n1. Durante el evento, los Guardianes pueden recolectar la moneda del evento \"Concha de especialidad costera\" a través de la mecánica temporal \"Nada nuevo bajo la luz del sol\". La \"Concha de especialidad costera\" se puede usar para comprar productos en \"Edificio de la oficina del consejo estudiantil\", incluyendo Núcleo de Lumen, Núcleo Puro, Fragmentos de Piedra Sabia, entre otros.\n2. Durante el evento, \"Mundo de Sueños Extraños: Adiós, Nunca Jamás\" se desbloqueará gratuitamente por tiempo limitado.\n\n<Title:Tiempo del evento>\n1. Del 6 de octubre a las 9:00 hasta el 20 de octubre a las 9:00 (GMT+8), se puede participar en todas las mecánicas del evento.\n2. Del 20 de octubre a las 9:00 hasta el 27 de octubre a las 9:00 (GMT+8), solo se puede participar en \"Edificio de la oficina del consejo estudiantil\" y en recompensas de logros.\n\n<Title:Nada nuevo bajo la luz del sol>\n1. \"Nada nuevo bajo la luz del sol\" consta de 5 niveles, uno se desbloqueará automáticamente cada 2 días.\n2. Cada desafío consumirá 120 puntos de neuropéptido, y al completar el desafío se obtendrá moneda del evento.\n3. Al completar un nivel, se desbloqueará la función de \"Repetir\" de ese nivel. Por favor, ten en cuenta: al usar la función \"Repetir\", no se podrá obtener la tasa de sincronización.\n4. Se puede usar el apoyo de Alumnis para ayudarte a superar los niveles más fácilmente.\n\n<Title:Bonificaciones de actividad>\n1. Desbloquea \"Archivo Premium\" en \"Viaje de Dibujo y Medición\" para activar una bonificación del 100% en la caída de \"Concha de especialidad costera\" (incluyendo repeticiones).\n\n<Title:Edificio de la oficina del consejo estudiantil>\nEl \"Edificio de la oficina del consejo estudiantil\" tiene una tienda, que abrirá el 6 de octubre a las 9:00.\nEn la tienda, puedes elegir productos y comprarlos directamente.\n\n<Title:Mundo de Sueños Extraños>\n1. Durante el evento, \"Mundo de Sueños Extraños: Adiós, Nunca Jamás\" se puede desbloquear gratuitamente.\n2. Al finalizar el evento, el progreso de la investigación de \"Mundo de Sueños Extraños: Adiós, Nunca Jamás\" se conservará. Al completar eventos de investigación no finalizados durante el evento, también se puede obtener recompensas de investigación consistentes con las del evento. Si \"Mundo de Sueños Extraños: Adiós, Nunca Jamás\" no se desbloqueó durante el evento, aún se puede desbloquear después del evento consumiendo \"Punto de partida real\" *7.\n3. Independientemente de si fue durante el evento o no, al completar \"Mundo de Sueños Extraños: Adiós, Nunca Jamás\" se puede obtener \"Posse: Momento de un Sueño Hermoso\"."
  },
  Activity_97853_BannerText = {
    Text = "¡Evento de juego limitado por tiempo!"
  },
  Activity_97854_ActivityName = {
    Text = "Evento de desbloqueo gratuito"
  },
  Activity_97950_ActivityName = {
    Text = "Crónica de Cartografía"
  },
  Activity_97950_ActivityPromotionalText1 = {
    Text = "Aumenta la recompensa de moneda de evento en un 100% en el nivel \"Nada nuevo bajo la luz del sol\""
  },
  Activity_97950_ActivityTips = {
    Text = "Reglas del evento:\n1. Los Secret Keepers que completen las tareas designadas pueden reclamar recompensas en \"Registro de Cartografía\".\n2. Después de desbloquear \"Viaje Avanzado\", podrán recibir recompensas adicionales al completar las tareas.\n3. La compra de \"Viaje Avanzado\" tiene un límite de tiempo, no se podrá comprar después de la fecha límite. Por favor, los Secret Keepers compren con prudencia antes del 17 de noviembre a las 9:00.\n4. Tenga en cuenta: el \"Viaje Avanzado\" desbloqueado en este evento solo estará disponible durante este evento. Los Secret Keepers deben consumir de manera responsable."
  },
  Activity_97950_BannerText = {
    Text = "¡Evento especial de Crónica Temporal por tiempo limitado!"
  },
  Activity_97995_ActivityName = {
    Text = "¡Sin caramelos, haré travesuras!"
  },
  Activity_97995_ActivityTips = {
    Text = "<Title:Descripción>\nUna extraña llama de vela, un bullicioso banquete nocturno, y una pequeña bruja cazadora de caramelos, aparece en grande rodeada de fantasmas.\n\"¡Manos arriba! Quiero todos sus caramelos de tofe, chocolate, caramelos de leche, gomitas de frutas... ¡En realidad, entreguen hasta el último caramelo!\"\n\"¿Dices que el algodón de azúcar es muy difícil de empacar? ¡Ugh, solo dámelo! Me lo comeré ahora mismo.\"\n\n<Title:Reglas del evento>\n1. Durante el evento, participa en la Lotería de Apariencias con \"Caramelo de calabaza de sabor extraño\" para obtener el nuevo atuendo de 4 estrellas de Murphy \"Caso de robo de dulces\".\n2. ¡La primera extracción es gratuita! Cada compra de \"Caramelo de calabaza de sabor extraño\" requiere \"Líquido de origen\" ×60, y las extracciones 2-10 requieren \"Caramelo de calabaza de sabor extraño\" ×1/2/2/3/5/5/5/5/5 respectivamente.\n3. A partir de la 5ª extracción, existe la posibilidad de obtener la Apariencia de Despertador de 4 estrellas. La Apariencia se garantiza en 10 extracciones.\n4. Al finalizar el evento, los \"Caramelo de calabaza de sabor extraño\" restantes se recolectarán por correo y se reembolsarán al precio original en \"Líquido de origen\"."
  },
  Activity_97995_BannerText = {
    Text = "¡Evento de sorteo de ilusión de vestimenta limitado por tiempo!"
  },
  Activity_98445_ActivityName = {
    Text = "Intérprete Eterno"
  },
  Activity_98445_ActivityTips = {
    Text = "<Title:Reglas del evento>\nDurante el evento \"Intérprete Eterno\", los Guardianes pueden usar equipos preestablecidos del sistema que incluyen a Hameln para experimentar niveles designados de forma ilimitada.\nAl experimentar los niveles del evento, no se permiten ajustes de los Cuerpos Despertados en la formación del equipo.\n<Title:Recompensas del evento>\nTras completar con éxito el desafío de nivel por primera vez, los jugadores pueden reclamar recompensas de prueba en la interfaz del evento."
  },
  Activity_98446_ActivityName = {
    Text = "Mar de Ardora"
  },
  Activity_98446_ActivityTips = {
    Text = "<Title:Reglas del evento>\n· Durante el evento \"Luz Fría\", los Secret Keepers pueden utilizar equipos preestablecidos del sistema que incluyen a Kepersant para repetir niveles designados sin límite de veces.\n· Durante las misiones del evento, no se permite ajustar a los Despertados en el equipo.\n<Title:Recompensas del evento>\n· Tras completar por primera vez el desafío de una misión, se podrá reclamar una recompensa de prueba en la interfaz del evento."
  },
  Activity_99296_ActivityName = {
    Text = "Tú y yo, al final nos reencontraremos"
  },
  Activity_99296_ActivityPlot = {
    Text = "Inicia sesión diariamente para recibir la rueda del destino SSR conmemorativa limitada\"Tú y yo, al final nos reencontraremos\", ¡un total de 16 se pueden reclamar!"
  },
  Activity_99296_ActivityTips = {
    Text = "<Title:Descripción>\nEsta es una poesía dedicada a los jugadores, sobre ideales, sobre creencias, sobre los momentos de avanzar juntos. Que el corazón sincero nunca deje de latir, que la llave de plata guíe el camino.\n\n<Title:Reglas del evento>\n·Durante el evento, los Guardianes del Secreto que inicien sesión diariamente pueden reclamar la Rueda del Destino SSR conmemorativa \"Tú y yo, al final nos reencontraremos\" en \"Tú y yo, al final nos reencontraremos\", con un total de 16 reclamaciones. \n·Las recompensas se desbloquearán según los días acumulados de inicio de sesión y se restablecerán a las 9:00 (GMT+8) cada día."
  },
  Activity_99296_BannerText = {
    Text = "Rueda del destino SSR limitada gratis"
  }
})
return Text_Activity
