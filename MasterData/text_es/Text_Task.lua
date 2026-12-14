__reload_all = true
local System = require("System.System")
local readonly = System.readonly
local Text_Task = readonly({
  Task_100331_Desc = {
    Text = "Logra 1 victoria en esta temporada"
  },
  Task_100331_Name = {Text = "1 victoria"},
  Task_100332_Desc = {
    Text = "Logra 10 victorias en esta temporada"
  },
  Task_100332_Name = {
    Text = "10 victorias"
  },
  Task_100333_Desc = {
    Text = "Logra 6 victorias en esta temporada"
  },
  Task_100333_Name = {
    Text = "6 victorias"
  },
  Task_100334_Desc = {
    Text = "Logra 3 victorias en esta temporada"
  },
  Task_100334_Name = {
    Text = "3 victorias"
  },
  Task_100523_Desc = {
    Text = "Completar el errante \"Pintura de aberración\""
  },
  Task_100523_Name = {
    Text = "Rapsodia de la realidad"
  },
  Task_100576_Desc = {
    Text = "Cada vez que se experimenta 1 ronda de batalla, la puntuación de investigación disminuye en 20 puntos."
  },
  Task_100576_Name = {
    Text = "Reloj de arena temporal<size=20><color=#747474>Cada vez que experimentas 1 turno de batalla, la puntuación de investigación disminuye en 20 puntos</color></size>"
  },
  Task_10143_Desc = {
    Text = "Completa en 72 turnos"
  },
  Task_10143_Name = {
    Text = "Completa en 72 turnos"
  },
  Task_10144_Desc = {
    Text = "Completa en 79 turnos"
  },
  Task_10144_Name = {
    Text = "Completa en 79 turnos"
  },
  Task_10145_Desc = {
    Text = "Pasar nivel en menos de 40 movimientos"
  },
  Task_10145_Name = {Text = "Estrategia"},
  Task_10146_Desc = {
    Text = "No más de 1 síntoma al completar"
  },
  Task_10146_Name = {
    Text = "Refrescante"
  },
  Task_10147_Desc = {
    Text = "No más de 1 síntoma al completar"
  },
  Task_10147_Name = {
    Text = "Refrescante"
  },
  Task_10148_Desc = {
    Text = "Completa en 31 turnos"
  },
  Task_10148_Name = {
    Text = "Completa en 31 turnos"
  },
  Task_10149_Desc = {
    Text = "Completa en 40 turnos"
  },
  Task_10149_Name = {
    Text = "Completa en 40 turnos"
  },
  Task_10150_Desc = {
    Text = "Completa en 47 turnos"
  },
  Task_10150_Name = {
    Text = "Completa en 47 turnos"
  },
  Task_10151_Desc = {
    Text = "Completa en 58 turnos"
  },
  Task_10151_Name = {
    Text = "Completa en 58 turnos"
  },
  Task_10152_Desc = {
    Text = "Completa en 65 turnos"
  },
  Task_10152_Name = {
    Text = "Completa en 65 turnos"
  },
  Task_10153_Desc = {
    Text = "Eliminar al monstruo corrosivo"
  },
  Task_10153_Name = {Text = "Objetivo"},
  Task_10154_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10154_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10155_Desc = {
    Text = "Pasar sin moverse más de 18 pasos"
  },
  Task_10155_Name = {Text = "Estrategia"},
  Task_10156_Desc = {
    Text = "No más de 3 síntomas al completar"
  },
  Task_10156_Name = {
    Text = "Refrescante"
  },
  Task_10157_Desc = {
    Text = "Tener al menos 100 sigilos negros durante la superación"
  },
  Task_10157_Name = {
    Text = "Usar en la próxima ronda"
  },
  Task_10158_Desc = {
    Text = "Luchar contra al menos 2 despertadores del caos"
  },
  Task_10158_Name = {
    Text = "El Caos es la escalera"
  },
  Task_10159_Desc = {
    Text = "Gana la batalla final en 8 turnos o menos"
  },
  Task_10159_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10160_Desc = {
    Text = "Al menos 2 creaciones al completar"
  },
  Task_10160_Name = {
    Text = "Poder de creación"
  },
  Task_10161_Desc = {
    Text = "Luchar contra al menos 2 despertadores del caos"
  },
  Task_10161_Name = {
    Text = "El Caos es la escalera"
  },
  Task_10162_Desc = {
    Text = "Despertar todos los despertadores durante la superación"
  },
  Task_10162_Name = {
    Text = "Llegada final"
  },
  Task_10163_Desc = {
    Text = "Al menos 4 creaciones al completar"
  },
  Task_10163_Name = {
    Text = "Poder de creación"
  },
  Task_10164_Desc = {
    Text = "Pasar nivel"
  },
  Task_10164_Name = {
    Text = "Completa el nivel"
  },
  Task_10165_Desc = {
    Text = "La tasa de sintonización con 8 despertadores alcanza el nivel 5"
  },
  Task_10165_Name = {
    Text = "Compañero en sintonía IV"
  },
  Task_10166_Desc = {
    Text = "La tasa de sintonización con 12 despertadores alcanza el nivel 3"
  },
  Task_10166_Name = {
    Text = "Compañero en sintonía V"
  },
  Task_10167_Desc = {
    Text = "Pasar nivel en menos de 45 movimientos"
  },
  Task_10167_Name = {Text = "Estrategia"},
  Task_10168_Desc = {
    Text = "Completa en 17 turnos"
  },
  Task_10168_Name = {
    Text = "Completa en 17 turnos"
  },
  Task_10169_Desc = {
    Text = "Posee 20 entidades despertadas"
  },
  Task_10169_Name = {
    Text = "Luchar juntos II"
  },
  Task_10170_Desc = {
    Text = "Posee 30 entidades despertadas"
  },
  Task_10170_Name = {
    Text = "Luchar juntos III"
  },
  Task_10171_Desc = {
    Text = "Realiza 300 ceremonias de despertar"
  },
  Task_10171_Name = {
    Text = "El genio guardián de secretos IV"
  },
  Task_10172_Desc = {
    Text = "Posee 10 entidades despertadas"
  },
  Task_10172_Name = {
    Text = "Luchar juntos"
  },
  Task_10173_Desc = {
    Text = "La tasa de sintonización con 4 despertadores alcanza el nivel 5"
  },
  Task_10173_Name = {
    Text = "Compañero en sintonía II"
  },
  Task_10174_Desc = {
    Text = "Recupera la cartera"
  },
  Task_10174_Name = {Text = "Objetivo"},
  Task_10175_Desc = {
    Text = "Posee 40 entidades despertadas"
  },
  Task_10175_Name = {
    Text = "Luchar juntos IV"
  },
  Task_10176_Desc = {
    Text = "La tasa de sintonización con 4 despertadores alcanza el nivel 3"
  },
  Task_10176_Name = {
    Text = "Compañero en sintonía"
  },
  Task_10177_Desc = {
    Text = "Completar 400 veces Ruinas de Ponape"
  },
  Task_10177_Name = {
    Text = "Bendición de Bonaparte IV"
  },
  Task_10178_Desc = {
    Text = "Completar 600 veces Ruinas de Ponape"
  },
  Task_10178_Name = {
    Text = "Bendición de Bonaparte V"
  },
  Task_10179_Desc = {
    Text = "Completar 50 veces Nido de Gusanos"
  },
  Task_10179_Name = {
    Text = "Criador de gusanos"
  },
  Task_10180_Desc = {
    Text = "Completar 100 veces Nido de Gusanos"
  },
  Task_10180_Name = {
    Text = "Criador de gusanos II"
  },
  Task_10181_Desc = {
    Text = "Completar 200 veces Nido de Gusanos"
  },
  Task_10181_Name = {
    Text = "Criador de gusanos III"
  },
  Task_10182_Desc = {
    Text = "Completar 400 veces Nido de Gusanos"
  },
  Task_10182_Name = {
    Text = "Criador de gusanos IV"
  },
  Task_10183_Desc = {
    Text = "Completar 600 veces Nido de Gusanos"
  },
  Task_10183_Name = {
    Text = "Criador de gusanos V"
  },
  Task_10184_Desc = {
    Text = "Pasar 1 vez Existencia Trascendental"
  },
  Task_10184_Name = {
    Text = "Sobre el Nacimiento Secreto"
  },
  Task_10185_Desc = {
    Text = "Pasar 10 veces Existencia Trascendental"
  },
  Task_10185_Name = {
    Text = "Sobre el Nacimiento Secreto II"
  },
  Task_10186_Desc = {
    Text = "Pasar 25 veces Existencia Trascendental"
  },
  Task_10186_Name = {
    Text = "Sobre el Nacimiento Secreto III"
  },
  Task_10187_Desc = {
    Text = "Completa la investigación del evento Capítulo 3 \"Cuidado con los perros\""
  },
  Task_10187_Name = {
    Text = "Brote estelar"
  },
  Task_10188_Desc = {
    Text = "Completa con un máximo de 6 batallas"
  },
  Task_10188_Name = {
    Text = "Ruptura precisa"
  },
  Task_10189_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_10189_Name = {
    Text = "Seguridad primero"
  },
  Task_10190_Desc = {
    Text = "No más de 1 síntoma al completar"
  },
  Task_10190_Name = {
    Text = "Refrescante"
  },
  Task_10191_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10191_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10192_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10192_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10193_Desc = {
    Text = "Encuentra a Jenkins"
  },
  Task_10193_Name = {Text = "Objetivo"},
  Task_10194_Desc = {
    Text = "Completa la dificultad I de Refinamiento de Poción"
  },
  Task_10194_Name = {Text = "Misión 3"},
  Task_10195_Desc = {
    Text = "Completar 2 tareas de asignaciones"
  },
  Task_10195_Name = {Text = "Misión 2"},
  Task_10196_Desc = {
    Text = "Despertar acumulado 40 veces"
  },
  Task_10196_Name = {Text = "Misión 1"},
  Task_10197_Desc = {
    Text = "Resonar 5 veces en el Capítulo 1"
  },
  Task_10197_Name = {Text = "Misión 5"},
  Task_10198_Desc = {
    Text = "4 despertadores al nivel 10"
  },
  Task_10198_Name = {Text = "Misión 4"},
  Task_10199_Desc = {
    Text = "Luchar contra al menos 2 despertadores del caos"
  },
  Task_10199_Name = {
    Text = "El Caos es la escalera"
  },
  Task_10200_Desc = {
    Text = "No más de 1 síntoma al completar"
  },
  Task_10200_Name = {
    Text = "Refrescante"
  },
  Task_10201_Desc = {
    Text = "Escapar de la sala de poder"
  },
  Task_10201_Name = {Text = "Objetivo"},
  Task_10202_Desc = {
    Text = "Tener al menos 8 cartas de plegaria durante la superación"
  },
  Task_10202_Name = {
    Text = "Poder del sello"
  },
  Task_10203_Desc = {
    Text = "Luchar contra al menos 2 despertadores del caos"
  },
  Task_10203_Name = {
    Text = "El Caos es la escalera"
  },
  Task_10204_Desc = {
    Text = "Ir al lugar de investigación"
  },
  Task_10204_Name = {Text = "Objetivo"},
  Task_10205_Desc = {
    Text = "Gana la batalla final en 8 turnos o menos"
  },
  Task_10205_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10206_Desc = {
    Text = "Luchar contra al menos 2 despertadores del caos"
  },
  Task_10206_Name = {
    Text = "El Caos es la escalera"
  },
  Task_10207_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_10207_Name = {
    Text = "Seguridad primero"
  },
  Task_10208_Desc = {
    Text = "Pasar nivel en menos de 35 movimientos"
  },
  Task_10208_Name = {Text = "Estrategia"},
  Task_10209_Desc = {
    Text = "Al menos 4 creaciones al completar"
  },
  Task_10209_Name = {
    Text = "Poder de creación"
  },
  Task_10210_Desc = {
    Text = "Consume 180 menofín"
  },
  Task_10210_Name = {
    Text = "Consumir energía"
  },
  Task_10211_Desc = {
    Text = "Deshazte de los niños que bloquean el camino"
  },
  Task_10211_Name = {Text = "Objetivo"},
  Task_10212_Desc = {
    Text = "Completa todas las misiones de la fase para recibir la recompensa"
  },
  Task_10212_Name = {
    Text = "Primera fase"
  },
  Task_10213_Desc = {
    Text = "Seguir a Daphdel a través de dimensiones"
  },
  Task_10213_Name = {Text = "Objetivo"},
  Task_10215_Desc = {
    Text = "Gana la batalla final en 6 turnos"
  },
  Task_10215_Name = {
    Text = "Gana la batalla final en 6 turnos"
  },
  Task_10216_Desc = {
    Text = "Pasar nivel"
  },
  Task_10216_Name = {
    Text = "Completa el nivel"
  },
  Task_10217_Desc = {
    Text = "La batalla final se gana en 15 rondas, y la presión es menor de 500"
  },
  Task_10217_Name = {
    Text = "Ganar en la batalla final en 15 rondas con un estrés de 500"
  },
  Task_10218_Desc = {
    Text = "Posee 4 entidades de nivel 20 de Despertar Carnal"
  },
  Task_10218_Name = {
    Text = "Señor de la carne II"
  },
  Task_10219_Desc = {
    Text = "Sigue a Murphy"
  },
  Task_10219_Name = {Text = "Objetivo"},
  Task_10220_Desc = {
    Text = "Pasar nivel"
  },
  Task_10220_Name = {
    Text = "Completa el nivel"
  },
  Task_10221_Desc = {
    Text = "Pasar nivel"
  },
  Task_10221_Name = {
    Text = "Completa el nivel"
  },
  Task_10222_Desc = {
    Text = "Jugar 50 cartas acumuladas"
  },
  Task_10223_Desc = {
    Text = "Buscar pistas del Cazador de Cráneos"
  },
  Task_10223_Name = {Text = "Objetivo"},
  Task_10224_Desc = {
    Text = "Pasar nivel"
  },
  Task_10224_Name = {
    Text = "Completa el nivel"
  },
  Task_10226_Desc = {
    Text = "Pasar nivel"
  },
  Task_10226_Name = {
    Text = "Completa el nivel"
  },
  Task_10228_Desc = {
    Text = "Buscar al capitán"
  },
  Task_10228_Name = {Text = "Objetivo"},
  Task_10229_Desc = {
    Text = "Pasar nivel"
  },
  Task_10229_Name = {
    Text = "Completa el nivel"
  },
  Task_10230_Desc = {
    Text = "Perseguir al\"sabueso infernal\""
  },
  Task_10230_Name = {Text = "Objetivo"},
  Task_10231_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_10231_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10232_Desc = {
    Text = "Pasar nivel"
  },
  Task_10232_Name = {
    Text = "Completa el nivel"
  },
  Task_10233_Desc = {
    Text = "Pasar nivel"
  },
  Task_10233_Name = {
    Text = "Completa el nivel"
  },
  Task_10234_Desc = {
    Text = "Pasar nivel"
  },
  Task_10234_Name = {
    Text = "Completa el nivel"
  },
  Task_10235_Desc = {
    Text = "Investiga 60 veces la Residual Abisal"
  },
  Task_10235_Name = {
    Text = "Ruinas del océano III"
  },
  Task_10236_Desc = {
    Text = "Investiga 30 veces la Residual Abisal"
  },
  Task_10236_Name = {
    Text = "Ruinas del océano II"
  },
  Task_10237_Desc = {
    Text = "Investiga 120 veces la Residual Turbia"
  },
  Task_10237_Name = {
    Text = "Ruinas del Caos IV"
  },
  Task_10238_Desc = {
    Text = "Investiga 60 veces la Residual Turbia"
  },
  Task_10238_Name = {
    Text = "Ruinas del Caos III"
  },
  Task_10239_Desc = {
    Text = "Investiga 15 veces la Residual Abisal"
  },
  Task_10239_Name = {
    Text = "Ruinas del océano"
  },
  Task_10240_Desc = {
    Text = "Investiga 240 veces la Residual Turbia"
  },
  Task_10240_Name = {
    Text = "Ruinas del Caos V"
  },
  Task_10241_Desc = {
    Text = "Completar 600 veces Refinamiento de Preparados"
  },
  Task_10241_Name = {
    Text = "Maestro de Modulación V"
  },
  Task_10242_Desc = {
    Text = "Completar 400 veces Refinamiento de Preparados"
  },
  Task_10242_Name = {
    Text = "Maestro de Modulación IV"
  },
  Task_10243_Desc = {
    Text = "Investiga 30 veces la Residual Turbia"
  },
  Task_10243_Name = {
    Text = "Ruinas del Caos II"
  },
  Task_10244_Desc = {
    Text = "Investiga 15 veces la Residual Turbia"
  },
  Task_10244_Name = {
    Text = "Ruinas del Caos"
  },
  Task_10245_Desc = {
    Text = "Proteger a Jenkins"
  },
  Task_10245_Name = {Text = "Objetivo"},
  Task_10246_Desc = {
    Text = "Loco que detiene mutaciones"
  },
  Task_10246_Name = {Text = "Objetivo"},
  Task_10247_Desc = {
    Text = "Completa todas las misiones de la fase para recibir la recompensa"
  },
  Task_10247_Name = {
    Text = "Tercera fase"
  },
  Task_10248_Desc = {
    Text = "Encuentra una herramienta para abrir la trampilla"
  },
  Task_10248_Name = {Text = "Objetivo"},
  Task_10249_Desc = {
    Text = "Escapar del peligro"
  },
  Task_10249_Name = {Text = "Objetivo"},
  Task_10250_Desc = {
    Text = "Al finalizar el nivel, pasa al menos 2 nodos de tipo evento"
  },
  Task_10250_Name = {
    Text = "Tipo de activación de nodo"
  },
  Task_10251_Desc = {
    Text = "Completa sin usar el campamento para recuperar vida"
  },
  Task_10251_Name = {
    Text = "Desafío especial"
  },
  Task_10252_Desc = {
    Text = "Termina la batalla final con al menos el 50% de vida"
  },
  Task_10252_Name = {
    Text = "Requisitos de vida en la batalla final"
  },
  Task_10253_Desc = {
    Text = "Mínimo 2 cartas de síntomas para completar"
  },
  Task_10253_Name = {
    Text = "Planificación de barajas"
  },
  Task_10254_Desc = {
    Text = "Máximo 2 cartas de síntomas para completar"
  },
  Task_10254_Name = {
    Text = "Planificación de barajas"
  },
  Task_10255_Desc = {
    Text = "Completa con al menos 30 pasos"
  },
  Task_10255_Name = {
    Text = "Planificación de rutas"
  },
  Task_10256_Desc = {
    Text = "Completa con no más de 25 pasos"
  },
  Task_10256_Name = {
    Text = "Planificación de rutas"
  },
  Task_10258_Desc = {
    Text = "Pasar nivel"
  },
  Task_10258_Name = {
    Text = "Completa el nivel"
  },
  Task_10259_Desc = {
    Text = "Estado Eliminado por Comando Veces (Ejemplo: Dispersado con Éxito dos veces Efecto de Debilidad)"
  },
  Task_10259_Name = {
    Text = "Efectos de batalla"
  },
  Task_10260_Desc = {
    Text = "Estado Añadido por Comando Veces (Ejemplo: Añadido con Éxito una vez Efecto de Debilidad)"
  },
  Task_10260_Name = {
    Text = "Efectos de batalla"
  },
  Task_10265_Desc = {
    Text = "Rechaza a los cazadores de cráneos"
  },
  Task_10265_Name = {Text = "Objetivo"},
  Task_10266_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_10266_Name = {
    Text = "Seguridad primero"
  },
  Task_10267_Desc = {
    Text = "Completa con un máximo de 3 batallas"
  },
  Task_10267_Name = {
    Text = "Ruptura precisa"
  },
  Task_10268_Desc = {
    Text = "Tener al menos 50 sigilos negros durante la superación"
  },
  Task_10268_Name = {
    Text = "Usar en la próxima ronda"
  },
  Task_10269_Desc = {
    Text = "No más de 1 síntoma al completar"
  },
  Task_10269_Name = {
    Text = "Refrescante"
  },
  Task_10270_Desc = {
    Text = "Tener al menos 8 cartas de plegaria durante la superación"
  },
  Task_10270_Name = {
    Text = "Poder del sello"
  },
  Task_10271_Desc = {
    Text = "Pasar sin moverse más de 28 pasos"
  },
  Task_10271_Name = {Text = "Estrategia"},
  Task_10272_Desc = {
    Text = "El total de combates tiene 4 o menos veces de explosión de locura para completar"
  },
  Task_10272_Name = {
    Text = "Calma y elegancia"
  },
  Task_10273_Desc = {
    Text = "Despertar todos los despertadores durante la superación"
  },
  Task_10273_Name = {
    Text = "Llegada final"
  },
  Task_10274_Desc = {
    Text = "Al menos 4 creaciones al completar"
  },
  Task_10274_Name = {
    Text = "Poder de creación"
  },
  Task_10275_Desc = {
    Text = "Completa en 73 turnos"
  },
  Task_10275_Name = {
    Text = "Completa en 73 turnos"
  },
  Task_10276_Desc = {
    Text = "Adentrarse en la bodega"
  },
  Task_10276_Name = {Text = "Objetivo"},
  Task_10277_CompleteCondDesc = {
    Text = "Nivel total de despacho>={s1}"
  },
  Task_10277_Desc = {
    Text = "Sentarse en la biblioteca no te dará más despertadores.\nSal, busca esa posibilidad en la naturaleza"
  },
  Task_10277_Name = {
    Text = "Misión de investigación: Rastro de mithril"
  },
  Task_10278_Desc = {
    Text = "No más de 1 síntoma al completar"
  },
  Task_10278_Name = {
    Text = "Refrescante"
  },
  Task_10279_Desc = {
    Text = "Pasar nivel en menos de 45 movimientos"
  },
  Task_10279_Name = {Text = "Estrategia"},
  Task_10280_Desc = {
    Text = "Pasar sin moverse más de 30 pasos"
  },
  Task_10280_Name = {Text = "Estrategia"},
  Task_10281_Desc = {
    Text = "Eleva 1 despertador del reino ultra a nivel 2"
  },
  Task_10281_Name = {
    Text = "Maestría transdimensional II"
  },
  Task_10282_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_10282_Name = {
    Text = "Seguridad primero"
  },
  Task_10283_Desc = {
    Text = "Completa todas las misiones de la fase para recibir la recompensa"
  },
  Task_10283_Name = {
    Text = "Quinta fase"
  },
  Task_10284_Desc = {
    Text = "Gana la batalla final en 17 turnos"
  },
  Task_10284_Name = {
    Text = "Gana la batalla final en 17 turnos"
  },
  Task_10285_Desc = {
    Text = "Consume 10000000 rosas doradas"
  },
  Task_10285_Name = {
    Text = "Derrochar V"
  },
  Task_10287_Desc = {
    Text = "Consume 5000000 rosas doradas"
  },
  Task_10287_Name = {
    Text = "Derrochar IV"
  },
  Task_10288_Desc = {
    Text = "Gana la batalla final en 15 turnos"
  },
  Task_10288_Name = {
    Text = "Gana la batalla final en 15 turnos"
  },
  Task_10289_Desc = {
    Text = "Completa con un máximo de 5 batallas"
  },
  Task_10289_Name = {
    Text = "Ruptura precisa"
  },
  Task_10290_Desc = {
    Text = "Buscar voces en los rincones"
  },
  Task_10290_Name = {Text = "Objetivo"},
  Task_10292_Desc = {
    Text = "Inicio de sesión acumulado 90 días"
  },
  Task_10292_Name = {
    Text = "Perseverancia"
  },
  Task_10293_Desc = {
    Text = "Inicio de sesión acumulado 60 días"
  },
  Task_10293_Name = {
    Text = "Desde el otro lado"
  },
  Task_10294_Desc = {
    Text = "Luchar contra al menos 2 despertadores del caos"
  },
  Task_10294_Name = {
    Text = "El Caos es la escalera"
  },
  Task_10295_Desc = {
    Text = "Deshazte de la mujer misteriosa"
  },
  Task_10295_Name = {Text = "Objetivo"},
  Task_10297_Desc = {
    Text = "Luchar contra al menos 2 despertadores del caos"
  },
  Task_10297_Name = {
    Text = "El Caos es la escalera"
  },
  Task_10298_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_10298_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10301_Desc = {
    Text = "Eliminar sabuesos infernales"
  },
  Task_10301_Name = {Text = "Objetivo"},
  Task_10302_CompleteCondDesc = {
    Text = "Nivel total de despacho>={s1}"
  },
  Task_10302_Desc = {
    Text = "El Caos es la ley natural, el orden es una ilusión humana"
  },
  Task_10302_Name = {
    Text = "Tarea de investigación: Poema blanco"
  },
  Task_10302_UnlockCondDesc = {
    Text = "Guardián disponible a nivel 25"
  },
  Task_10303_Desc = {
    Text = "El Guardián del Secreto alcanzó el nivel 35"
  },
  Task_10303_Name = {
    Text = "Prueba del Guardián del Secreto IV"
  },
  Task_10305_Desc = {
    Text = "La tasa de sintonización con 8 despertadores alcanza el nivel 3"
  },
  Task_10305_Name = {
    Text = "Compañero en sintonía III"
  },
  Task_10307_Desc = {
    Text = "Superar el dominio del caos fisura I"
  },
  Task_10307_Name = {Text = "Misión 5"},
  Task_10308_Desc = {
    Text = "Completa cualquier prueba de eco una vez"
  },
  Task_10308_Name = {Text = "Misión 4"},
  Task_10309_Desc = {
    Text = "Completa Dificultad de Búsqueda de Oro I"
  },
  Task_10309_Name = {Text = "Misión 3"},
  Task_10310_Desc = {
    Text = "Sube 4 despertados a nivel 20"
  },
  Task_10310_Name = {Text = "Misión 2"},
  Task_10311_Desc = {
    Text = "Completar una vez la inmersión fantasmal"
  },
  Task_10311_Name = {Text = "Misión 1"},
  Task_10313_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_10313_Name = {
    Text = "Seguridad primero"
  },
  Task_10314_Desc = {
    Text = "Pasar sin moverse más de 30 pasos"
  },
  Task_10314_Name = {Text = "Estrategia"},
  Task_10315_Desc = {
    Text = "Despertar todos los despertadores durante la superación"
  },
  Task_10315_Name = {
    Text = "Llegada final"
  },
  Task_10316_Desc = {
    Text = "Luchar contra al menos 2 despertadores del caos"
  },
  Task_10316_Name = {
    Text = "El Caos es la escalera"
  },
  Task_10317_Desc = {
    Text = "No más de 3 síntomas al completar"
  },
  Task_10317_Name = {
    Text = "Refrescante"
  },
  Task_10318_Desc = {
    Text = "Al menos 3 creaciones al completar"
  },
  Task_10318_Name = {
    Text = "Poder de creación"
  },
  Task_10319_Desc = {
    Text = "Gana la batalla final en 8 turnos o menos"
  },
  Task_10319_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10320_CompleteCondDesc = {
    Text = "Nivel total de despacho>={s1}"
  },
  Task_10320_Desc = {
    Text = "Las cosas brillantes no son necesariamente oro, pero definitivamente tienen un alto precio.\nSe dice que Mitag fue fundada por un grupo de alquimistas apartados, cuya ambición va mucho más allá de convertir piedras en oro"
  },
  Task_10320_Name = {
    Text = "Tarea de investigación: Notas de alquimia"
  },
  Task_10321_Desc = {
    Text = "Pasar nivel en menos de 33 movimientos"
  },
  Task_10321_Name = {Text = "Estrategia"},
  Task_10322_Desc = {
    Text = "Al menos 5 creaciones al completar"
  },
  Task_10322_Name = {
    Text = "Poder de creación"
  },
  Task_10323_CompleteCondDesc = {
    Text = "Nivel total de despacho>={s1}"
  },
  Task_10323_Desc = {
    Text = "En términos estrictos, los despertadores son también una forma de tecnología de ficha de plata.\nDebes esforzarte al máximo para evitar que se queden atrás"
  },
  Task_10323_Name = {
    Text = "Tarea de investigación: Preparación de pociones"
  },
  Task_10324_Desc = {
    Text = "Rechaza a los monstruos deformes en la oficina del decano"
  },
  Task_10324_Name = {Text = "Objetivo"},
  Task_10325_Desc = {
    Text = "Al menos 2 creaciones al completar"
  },
  Task_10325_Name = {
    Text = "Poder de creación"
  },
  Task_10326_Desc = {
    Text = "Tener al menos 5 cartas de plegaria durante la superación"
  },
  Task_10326_Name = {
    Text = "Poder del sello"
  },
  Task_10327_Desc = {
    Text = "No más de 2 síntomas al completar"
  },
  Task_10327_Name = {
    Text = "Refrescante"
  },
  Task_10328_Desc = {
    Text = "Pasar nivel"
  },
  Task_10328_Name = {
    Text = "Completa el nivel"
  },
  Task_10329_Desc = {
    Text = "Pasar nivel"
  },
  Task_10329_Name = {
    Text = "Completa el nivel"
  },
  Task_10330_Desc = {
    Text = "Pasar sin moverse más de 30 pasos"
  },
  Task_10330_Name = {Text = "Estrategia"},
  Task_10331_Desc = {
    Text = "Pasar nivel"
  },
  Task_10331_Name = {
    Text = "Completa el nivel"
  },
  Task_10332_Desc = {
    Text = "Gana la batalla final en 12 turnos"
  },
  Task_10332_Name = {
    Text = "Gana la batalla final en 12 turnos"
  },
  Task_10333_Desc = {
    Text = "Pasar nivel"
  },
  Task_10333_Name = {
    Text = "Completa el nivel"
  },
  Task_10334_Desc = {
    Text = "Mejora las habilidades del despertador 3 veces"
  },
  Task_10334_Name = {
    Text = "Aficionado a la arena (no habilitado)"
  },
  Task_10335_Desc = {
    Text = "Completar el reino oscuro VIII (incompleto)"
  },
  Task_10336_Desc = {
    Text = "Explorar los secretos del manicomio"
  },
  Task_10336_Name = {Text = "Objetivo"},
  Task_10337_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10337_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10338_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10338_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10339_Desc = {
    Text = "Gana la batalla final en 7 turnos"
  },
  Task_10339_Name = {
    Text = "Gana la batalla final en 7 turnos"
  },
  Task_10340_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10340_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10341_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10341_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10342_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10342_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10343_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10343_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10344_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10344_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10345_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10345_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10346_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10346_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10347_Desc = {
    Text = "Eleva 1 despertador del reino ultra a nivel 3"
  },
  Task_10347_Name = {
    Text = "Maestría transdimensional III"
  },
  Task_10348_Desc = {
    Text = "Eleva 1 despertador del reino de la carne a nivel 3"
  },
  Task_10348_Name = {
    Text = "Maestría de carne III"
  },
  Task_10349_Desc = {
    Text = "Eleva 1 despertador del reino del mar profundo a nivel 3"
  },
  Task_10349_Name = {
    Text = "Maestría del océano III"
  },
  Task_10350_Desc = {
    Text = "Eleva 1 despertador del reino del caos a nivel 3"
  },
  Task_10350_Name = {
    Text = "Maestría del Caos III"
  },
  Task_10351_Desc = {
    Text = "Pasar nivel"
  },
  Task_10351_Name = {
    Text = "Completa el nivel"
  },
  Task_10352_Desc = {
    Text = "Posee 4 entidades de nivel 40 de Despertar Carnal"
  },
  Task_10352_Name = {
    Text = "Señor de la carne IV"
  },
  Task_10353_Desc = {
    Text = "Pasar nivel"
  },
  Task_10353_Name = {
    Text = "Completa el nivel"
  },
  Task_10354_Desc = {
    Text = "Pasar nivel"
  },
  Task_10354_Name = {
    Text = "Completa el nivel"
  },
  Task_10355_Desc = {
    Text = "Pasar nivel"
  },
  Task_10355_Name = {
    Text = "Completa el nivel"
  },
  Task_10356_Desc = {
    Text = "Perseguir a Aigis"
  },
  Task_10356_Name = {Text = "Objetivo"},
  Task_10357_Desc = {
    Text = "Pasar nivel"
  },
  Task_10357_Name = {
    Text = "Completa el nivel"
  },
  Task_10358_Desc = {
    Text = "Gana la batalla final en 3 turnos"
  },
  Task_10358_Name = {
    Text = "Gana la batalla final en 3 turnos"
  },
  Task_10359_Desc = {
    Text = "Pasar nivel"
  },
  Task_10359_Name = {
    Text = "Completa el nivel"
  },
  Task_10360_Desc = {
    Text = "Pasar nivel"
  },
  Task_10360_Name = {
    Text = "Completa el nivel"
  },
  Task_10361_Desc = {
    Text = "Pasar nivel"
  },
  Task_10361_Name = {
    Text = "Completa el nivel"
  },
  Task_10362_Desc = {
    Text = "Pasar nivel"
  },
  Task_10362_Name = {
    Text = "Completa el nivel"
  },
  Task_10363_Desc = {
    Text = "Pasar nivel"
  },
  Task_10363_Name = {
    Text = "Completa el nivel"
  },
  Task_10364_Desc = {
    Text = "Pasar nivel"
  },
  Task_10364_Name = {
    Text = "Completa el nivel"
  },
  Task_10365_Desc = {
    Text = "Pasar nivel"
  },
  Task_10365_Name = {
    Text = "Completa el nivel"
  },
  Task_10366_Desc = {
    Text = "Pasar nivel"
  },
  Task_10366_Name = {
    Text = "Completa el nivel"
  },
  Task_10367_Desc = {
    Text = "Pasar nivel"
  },
  Task_10367_Name = {
    Text = "Completa el nivel"
  },
  Task_10368_Desc = {
    Text = "Pasar nivel"
  },
  Task_10368_Name = {
    Text = "Completa el nivel"
  },
  Task_10369_Desc = {
    Text = "Pasar nivel"
  },
  Task_10369_Name = {
    Text = "Completa el nivel"
  },
  Task_10370_Desc = {
    Text = "Encuentra 10 puntos de precipitación en el Capítulo 2 de la historia principal\"@1@2\""
  },
  Task_10370_Desc2 = {
    Text = "Encuentra 10 puntos de precipitación en el Capítulo 2 de la historia principal\"En nombre de la cera\""
  },
  Task_10370_Name2 = {
    Text = "Susurros ocultos II"
  },
  Task_10371_Desc = {
    Text = "Encuentra 9 puntos de precipitación en el Capítulo 3 de la historia principal\"@1@2\""
  },
  Task_10371_Desc2 = {
    Text = "Encontrar 9 puntos de extracción del capítulo 3 de la línea principal \"cuidado con los perros\""
  },
  Task_10371_Name2 = {
    Text = "Susurros ocultos III"
  },
  Task_10372_Desc = {
    Text = "Completar 336 tareas de asignaciones"
  },
  Task_10372_Name = {
    Text = "Misión especial V"
  },
  Task_10373_Desc = {
    Text = "Encontrar 8 puntos de extracción del capítulo 1 de la línea principal \"secreto oriental\""
  },
  Task_10373_Name = {
    Text = "Susurros ocultos"
  },
  Task_10374_Desc = {
    Text = "Completar 84 tareas de asignaciones"
  },
  Task_10374_Name = {
    Text = "Misión especial III"
  },
  Task_10375_Desc = {
    Text = "Completar 168 tareas de asignaciones"
  },
  Task_10375_Name = {
    Text = "Misión especial IV"
  },
  Task_10376_Desc = {
    Text = "Completar 12 tareas de asignaciones"
  },
  Task_10376_Name = {
    Text = "Misión especial"
  },
  Task_10377_Desc = {
    Text = "Completar 36 tareas de asignaciones"
  },
  Task_10377_Name = {
    Text = "Misión especial II"
  },
  Task_10378_Desc = {
    Text = "Pasar nivel"
  },
  Task_10378_Name = {
    Text = "Completa el nivel"
  },
  Task_10379_Desc = {
    Text = "Pasar nivel"
  },
  Task_10379_Name = {
    Text = "Completa el nivel"
  },
  Task_10380_Desc = {
    Text = "Pasar nivel"
  },
  Task_10380_Name = {
    Text = "Completa el nivel"
  },
  Task_10381_Desc = {
    Text = "Encuentra 12 puntos de precipitación en el Capítulo 4 de la historia principal\"@1@2\""
  },
  Task_10381_Desc2 = {
    Text = "Encuentra 12 puntos de precipitación en el Capítulo 4 de la historia principal\"En el silencio\""
  },
  Task_10381_Name2 = {
    Text = "Susurros ocultos IV"
  },
  Task_10382_Desc = {
    Text = "Poseer 4 despertadores de nivel 60 del mar profundo"
  },
  Task_10382_Name = {
    Text = "Señor del mar profundo VI"
  },
  Task_10384_Desc = {
    Text = "En la batalla final, acumula un escudo mayor o igual a 1000 en una sola ronda"
  },
  Task_10384_Name = {
    Text = "Defensa Excesiva"
  },
  Task_10385_Desc = {
    Text = "Cruza el canal de conciencia, persigue a Francis"
  },
  Task_10385_Name = {Text = "Objetivo"},
  Task_10387_Desc = {
    Text = "Eliminar la mutación corrosiva"
  },
  Task_10387_Name = {Text = "Objetivo"},
  Task_10388_Desc = {
    Text = "Lleva a Sarah al sótano"
  },
  Task_10388_Name = {Text = "Objetivo"},
  Task_10390_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_10390_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10391_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_10391_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10392_Desc = {
    Text = "Fuera del espacio dimensional y de la mirada de \"Él\""
  },
  Task_10392_Name = {Text = "Objetivo"},
  Task_10394_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_10394_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10395_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_10395_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10396_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_10396_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10397_Desc = {
    Text = "Despertar a Lily perdida"
  },
  Task_10397_Name = {Text = "Objetivo"},
  Task_10404_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_10404_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10405_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_10405_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10406_Desc = {
    Text = "Luchar contra al menos 2 despertadores del caos"
  },
  Task_10406_Name = {
    Text = "El Caos es la escalera"
  },
  Task_10407_Desc = {
    Text = "Atravesar el metro oscuro"
  },
  Task_10407_Name = {Text = "Objetivo"},
  Task_10409_Desc = {
    Text = "Escapar del manicomio"
  },
  Task_10409_Name = {Text = "Objetivo"},
  Task_10410_Name = {
    Text = "Al igual que el día de la Ceremonia de Concesión de Llaves, tomaste la mano de Ramona."
  },
  Task_10411_Name = {
    Text = "En la cima florecen los árboles de fuego y las flores doradas."
  },
  Task_10413_Desc = {
    Text = "Al menos 4 creaciones al completar"
  },
  Task_10413_Name = {
    Text = "Poder de creación"
  },
  Task_10416_Name = {
    Text = "En un instante, innumerables proyectiles de fuegos artificiales se dispararon hacia el cielo."
  },
  Task_10419_Desc = {
    Text = "Perseguir a Pandia"
  },
  Task_10419_Name = {Text = "Objetivo"},
  Task_10420_Desc = {
    Text = "Completa el evento de investigación\"En el Silencio\"en dificultad difícil"
  },
  Task_10420_Name = {
    Text = "Mamá, no me duele·difícil"
  },
  Task_10421_Desc = {
    Text = "Gana la batalla final en 15 turnos o menos"
  },
  Task_10421_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10422_Desc = {
    Text = "Gana la batalla final en 8 turnos o menos"
  },
  Task_10422_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10423_Desc = {
    Text = "Gana la batalla final en 8 turnos o menos"
  },
  Task_10423_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10424_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_10424_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10425_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_10425_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10426_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_10426_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10427_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_10427_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10428_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_10428_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10429_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_10429_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10430_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_10430_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10431_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_10431_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10432_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_10432_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10433_Desc = {
    Text = "Completa con un máximo de 6 batallas"
  },
  Task_10433_Name = {
    Text = "Ruptura precisa"
  },
  Task_10434_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_10434_Name = {
    Text = "Seguridad primero"
  },
  Task_10435_Desc = {
    Text = "No más de 1 síntoma al completar"
  },
  Task_10435_Name = {
    Text = "Refrescante"
  },
  Task_10436_Desc = {
    Text = "Detener al investigador"
  },
  Task_10436_Name = {Text = "Objetivo"},
  Task_10437_Desc = {
    Text = "Entrar en el sótano"
  },
  Task_10437_Name = {Text = "Objetivo"},
  Task_10438_Desc = {
    Text = "Completa en 24 turnos"
  },
  Task_10438_Name = {
    Text = "Completa en 24 turnos"
  },
  Task_10439_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_10439_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10440_Desc = {
    Text = "Luchar contra al menos 2 despertadores del caos"
  },
  Task_10440_Name = {
    Text = "El Caos es la escalera"
  },
  Task_10441_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_10441_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10442_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_10442_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10443_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_10443_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10444_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_10444_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10445_Desc = {
    Text = "Se han consumido un total de 1000 sellos negros"
  },
  Task_10445_Name = {
    Text = "Invocación Negra III"
  },
  Task_10446_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_10446_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10447_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_10447_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10448_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_10448_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10449_Desc = {
    Text = "Pasar nivel"
  },
  Task_10449_Name = {
    Text = "Completa el nivel"
  },
  Task_10450_Desc = {
    Text = "Pasar nivel"
  },
  Task_10450_Name = {
    Text = "Completa el nivel"
  },
  Task_10451_Desc = {
    Text = "Completar 600 recopilaciones de tabú"
  },
  Task_10451_Name = {
    Text = "Grabador de pactos V"
  },
  Task_10452_Desc = {
    Text = "Completar 400 recopilaciones de tabú"
  },
  Task_10452_Name = {
    Text = "Grabador de pactos IV"
  },
  Task_10453_Desc = {
    Text = "Completar 200 recopilaciones de tabú"
  },
  Task_10453_Name = {
    Text = "Grabador de pactos III"
  },
  Task_10454_Desc = {
    Text = "Activa el efecto del conjunto de 6 piezas del pacto secreto"
  },
  Task_10454_Name = {Text = "Misión 4"},
  Task_10455_Desc = {
    Text = "Completar 50 recopilaciones de tabú"
  },
  Task_10455_Name = {
    Text = "Grabador de pactos"
  },
  Task_10456_Desc = {
    Text = "Pasar 50 veces Existencia Trascendental"
  },
  Task_10456_Name = {
    Text = "Sobre el Nacimiento Secreto IV"
  },
  Task_10457_Desc = {
    Text = "Encontrar a Lotan"
  },
  Task_10457_Name = {Text = "Objetivo"},
  Task_10458_Desc = {
    Text = "Pasar nivel"
  },
  Task_10458_Name = {
    Text = "Completa el nivel"
  },
  Task_10459_Desc = {
    Text = "Pasar nivel"
  },
  Task_10459_Name = {
    Text = "Completa el nivel"
  },
  Task_10460_Desc = {
    Text = "Pasar nivel"
  },
  Task_10460_Name = {
    Text = "Completa el nivel"
  },
  Task_10461_Desc = {
    Text = "Pasar nivel"
  },
  Task_10461_Name = {
    Text = "Completa el nivel"
  },
  Task_10462_Desc = {
    Text = "Pasar nivel"
  },
  Task_10462_Name = {
    Text = "Completa el nivel"
  },
  Task_10463_Desc = {
    Text = "Pasar nivel"
  },
  Task_10463_Name = {
    Text = "Completa el nivel"
  },
  Task_10464_Desc = {
    Text = "Pasar nivel"
  },
  Task_10464_Name = {
    Text = "Completa el nivel"
  },
  Task_10465_Desc = {
    Text = "Pasar nivel"
  },
  Task_10465_Name = {
    Text = "Completa el nivel"
  },
  Task_10466_Desc = {
    Text = "Pasar nivel"
  },
  Task_10466_Name = {
    Text = "Completa el nivel"
  },
  Task_10467_Desc = {
    Text = "Pasar nivel"
  },
  Task_10467_Name = {
    Text = "Completa el nivel"
  },
  Task_10468_Desc = {
    Text = "Pasar nivel"
  },
  Task_10468_Name = {
    Text = "Completa el nivel"
  },
  Task_10469_Desc = {
    Text = "Pasar nivel"
  },
  Task_10469_Name = {
    Text = "Completa el nivel"
  },
  Task_10470_Desc = {
    Text = "Pasar nivel"
  },
  Task_10470_Name = {
    Text = "Completa el nivel"
  },
  Task_10471_Desc = {
    Text = "Pasar nivel"
  },
  Task_10471_Name = {
    Text = "Completa el nivel"
  },
  Task_10472_Desc = {
    Text = "Pasar Capítulo Olvidado, capítulo 2 «En nombre de las estatuas de cera»"
  },
  Task_10473_CompleteCondDesc = {
    Text = "Nivel total de despacho>={s1}"
  },
  Task_10473_Desc = {
    Text = [[
Ruedan en un miedo inconsciente. 
Sin conocimiento, sin luz, sin nombre]]
  },
  Task_10473_Name = {
    Text = "Tarea de investigación: Poema escarlata"
  },
  Task_10473_UnlockCondDesc = {
    Text = "Guardián disponible a nivel 25"
  },
  Task_10474_Desc = {
    Text = "Pasar nivel"
  },
  Task_10474_Name = {
    Text = "Completa el nivel"
  },
  Task_10475_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_10475_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10476_Desc = {
    Text = "Completar 400 veces Búsqueda de Cupones"
  },
  Task_10476_Name = {
    Text = "Buscador de oro IV"
  },
  Task_10477_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_10477_Name = {
    Text = "Seguridad primero"
  },
  Task_10478_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_10478_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10479_Desc = {
    Text = "Gana la batalla final en 10 turnos"
  },
  Task_10479_Name = {
    Text = "Gana la batalla final en 10 turnos"
  },
  Task_10480_Desc = {
    Text = "Pasar nivel"
  },
  Task_10480_Name = {
    Text = "Completa el nivel"
  },
  Task_10481_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_10481_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10482_Desc = {
    Text = "Completa el capítulo 4 de la investigación principal \"En el Silencio\""
  },
  Task_10483_Desc = {
    Text = "Pasar nivel"
  },
  Task_10483_Name = {
    Text = "Completa el nivel"
  },
  Task_10484_Desc = {
    Text = "Pasar nivel"
  },
  Task_10484_Name = {
    Text = "Completa el nivel"
  },
  Task_10485_Desc = {
    Text = "Pasar nivel"
  },
  Task_10485_Name = {
    Text = "Completa el nivel"
  },
  Task_10486_Desc = {
    Text = "Pasar nivel"
  },
  Task_10486_Name = {
    Text = "Completa el nivel"
  },
  Task_10487_Desc = {
    Text = "Pasar nivel"
  },
  Task_10487_Name = {
    Text = "Completa el nivel"
  },
  Task_10488_Desc = {
    Text = "Pasar nivel"
  },
  Task_10488_Name = {
    Text = "Completa el nivel"
  },
  Task_10489_Desc = {
    Text = "Pasar nivel"
  },
  Task_10489_Name = {
    Text = "Completa el nivel"
  },
  Task_10490_Desc = {
    Text = "Pasar nivel"
  },
  Task_10490_Name = {
    Text = "Completa el nivel"
  },
  Task_10492_Desc = {
    Text = "Pasar nivel"
  },
  Task_10492_Name = {
    Text = "Completa el nivel"
  },
  Task_10493_Desc = {
    Text = "Pasar nivel"
  },
  Task_10493_Name = {
    Text = "Completa el nivel"
  },
  Task_10494_Desc = {
    Text = "Pasar nivel"
  },
  Task_10494_Name = {
    Text = "Completa el nivel"
  },
  Task_10495_Desc = {
    Text = "Pasar nivel"
  },
  Task_10495_Name = {
    Text = "Completa el nivel"
  },
  Task_10496_Desc = {
    Text = "Pasar nivel"
  },
  Task_10496_Name = {
    Text = "Completa el nivel"
  },
  Task_10497_Desc = {
    Text = "Completar 30 inmersiones fantasmal"
  },
  Task_10497_Name = {
    Text = "Buceador III"
  },
  Task_10498_Desc = {
    Text = "Completar 60 inmersiones fantasmal"
  },
  Task_10498_Name = {
    Text = "Buceador IV"
  },
  Task_10499_Desc = {
    Text = "Completar 1 inmersión fantasmal"
  },
  Task_10499_Name = {Text = "Buceador"},
  Task_10500_Desc = {
    Text = "Completar 15 inmersiones fantasmal"
  },
  Task_10500_Name = {
    Text = "Buceador II"
  },
  Task_10501_Desc = {
    Text = "Un daño de 800"
  },
  Task_10501_Name = {
    Text = "Daño fuerteIII"
  },
  Task_10502_Desc = {
    Text = "Un daño de 1000"
  },
  Task_10502_Name = {
    Text = "Daño fuerteIV"
  },
  Task_10503_Desc = {
    Text = "Un daño de 200"
  },
  Task_10503_Name = {
    Text = "Daño fuerte"
  },
  Task_10504_Desc = {
    Text = "Un daño de 400"
  },
  Task_10504_Name = {
    Text = "Daño fuerteII"
  },
  Task_10505_Desc = {
    Text = "Un daño de 5000"
  },
  Task_10505_Name = {
    Text = "Daño fatal V"
  },
  Task_10506_Desc = {
    Text = "Aplica 500 capas de veneno al enemigo"
  },
  Task_10506_Name = {
    Text = "Experto en toxicología"
  },
  Task_10507_Desc = {
    Text = "Detén a Aigis"
  },
  Task_10507_Name = {Text = "Objetivo"},
  Task_10510_Desc = {
    Text = "En la batalla específica X, inflige 1000 o más de daño en un turno (batalla de élite X)"
  },
  Task_10510_Name = {
    Text = "Carnaval de Escalofríos"
  },
  Task_10511_Desc = {
    Text = "En la batalla de tipo específico X, utilizar la explosión de locura 5 veces o más en una ronda"
  },
  Task_10511_Name = {
    Text = "Frenesí en cadena"
  },
  Task_10512_Desc = {
    Text = "Completa usando la función de campamento no más de 1 vez"
  },
  Task_10512_Name = {
    Text = "Casa segura"
  },
  Task_10513_Desc = {
    Text = "Completa con al menos 80% de exploración del mapa del campamento"
  },
  Task_10513_Name = {Text = "Asombroso"},
  Task_10514_Desc = {
    Text = "Cuando la cantidad de cartas de Tipo X sea menor o igual a 3 al completar"
  },
  Task_10514_Name = {
    Text = "Inmunidad a vanguardia"
  },
  Task_10515_Desc = {
    Text = "Cuando la cantidad de cartas de Tipo X sea mayor o igual a 3 al completar"
  },
  Task_10515_Name = {
    Text = "Notificación de estado crítico"
  },
  Task_10516_Desc = {
    Text = "Completa con al menos 3 creaciones del tipo X (X dorado)"
  },
  Task_10516_Name = {
    Text = "Buscador de oro"
  },
  Task_10517_Desc = {
    Text = "Obtener al menos 2 tipos de plegaria durante la superación (inspiración y alta inspiración son equivalentes)"
  },
  Task_10517_Name = {
    Text = "Coleccionista de marcas"
  },
  Task_10518_Desc = {
    Text = "Tener al menos 2 despertadores durante la superación"
  },
  Task_10518_Name = {
    Text = "Momento de despertar"
  },
  Task_10519_Desc = {
    Text = "Luchar contra al menos 2 despertadores del caos"
  },
  Task_10519_Name = {
    Text = "El Caos es la escalera"
  },
  Task_10520_Desc = {
    Text = "Repele a los creyentes de la luz del templo que atacan"
  },
  Task_10520_Name = {Text = "Objetivo"},
  Task_10521_Desc = {
    Text = "Gana tiempo para dibujar el círculo mágico"
  },
  Task_10521_Name = {Text = "Objetivo"},
  Task_10523_Desc = {
    Text = "Aumenta cualquier habilidad de despertador hasta el nivel 3"
  },
  Task_10523_Name = {Text = "Misión 2"},
  Task_10524_Desc = {
    Text = "Pasar Capítulo Olvidado, capítulo 1 «Secretos del Este»: Dificultad"
  },
  Task_10524_Name = {Text = "Misión 3"},
  Task_10525_Desc = {
    Text = "Sube 4 despertados a nivel 40"
  },
  Task_10525_Name = {Text = "Misión 1"},
  Task_10526_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_10526_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10527_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_10527_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10528_Desc = {
    Text = "Completar 100 veces Refinamiento de Preparados"
  },
  Task_10528_Name = {
    Text = "El genio farmacéutico II"
  },
  Task_10529_Desc = {
    Text = "Superar el dominio del caos fisura VI"
  },
  Task_10529_Name = {Text = "Misión 5"},
  Task_10530_Desc = {
    Text = "El duelo contra Helot"
  },
  Task_10530_Name = {Text = "Objetivo"},
  Task_10531_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_10531_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10532_Desc = {
    Text = "Completar 200 veces Búsqueda de Cupones"
  },
  Task_10532_Name = {
    Text = "Buscador de oro III"
  },
  Task_10533_Desc = {
    Text = "Colaborar con muñeca para repeler a los creyentes de la luz del templo"
  },
  Task_10533_Name = {Text = "Objetivo"},
  Task_10534_Desc = {
    Text = "Completar 50 veces Búsqueda de Cupones"
  },
  Task_10534_Name = {
    Text = "Buscador de oro"
  },
  Task_10535_Desc = {
    Text = "Completar 100 veces Búsqueda de Cupones"
  },
  Task_10535_Name = {
    Text = "Buscador de oro II"
  },
  Task_10536_Desc = {
    Text = "Pasar nivel"
  },
  Task_10536_Name = {
    Text = "Completa el nivel"
  },
  Task_10537_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_10537_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10538_CompleteCondDesc = {
    Text = "Nivel total de despacho>={s1}"
  },
  Task_10538_Desc = {
    Text = "A veces, el impulso de destruir es el impulso de crear.\nToma tu pincel, el arte no necesita preparación"
  },
  Task_10538_Name = {
    Text = "Misión de investigación: Dadaísmo"
  },
  Task_10538_UnlockCondDesc = {
    Text = "Completa el evento de investigación 1-13 desbloqueado"
  },
  Task_10539_Desc = {
    Text = "Completa todas las misiones de la fase para recibir la recompensa"
  },
  Task_10539_Name = {
    Text = "Segunda fase"
  },
  Task_10540_Desc = {
    Text = "Pasar Capítulo Olvidado, capítulo 1 «Secretos del Este»: Dificultad"
  },
  Task_10544_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10544_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10545_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10545_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10546_Desc = {
    Text = "Inicio de sesión acumulado 2 días"
  },
  Task_10546_Name = {
    Text = "Hola, Guardián del Secreto"
  },
  Task_10547_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10547_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10548_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10548_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10549_Desc = {
    Text = "Superar el dominio del caos fisura I"
  },
  Task_10550_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10550_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10552_Desc = {
    Text = "Al menos 2 creaciones al completar"
  },
  Task_10552_Name = {
    Text = "Poder de creación"
  },
  Task_10553_Desc = {
    Text = "Tener al menos 5 cartas de plegaria durante la superación"
  },
  Task_10553_Name = {
    Text = "Poder del sello"
  },
  Task_10554_Desc = {
    Text = "No más de 2 síntomas al completar"
  },
  Task_10554_Name = {
    Text = "Refrescante"
  },
  Task_10555_Desc = {
    Text = "Reclama después de completar todas las misiones del capítulo"
  },
  Task_10555_Name = {
    Text = "Maestría en dominios III"
  },
  Task_10556_Desc = {
    Text = "Pasar nivel en menos de 33 movimientos"
  },
  Task_10556_Name = {Text = "Estrategia"},
  Task_10557_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10557_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10558_Desc = {
    Text = "Completa con un máximo de 5 batallas"
  },
  Task_10558_Name = {
    Text = "Ruptura precisa"
  },
  Task_10565_CompleteCondDesc = {
    Text = "Nivel total de despacho>={s1}"
  },
  Task_10565_Desc = {
    Text = "Sus instintos, razón y corazón estaban encerrados en una pequeña botella de vidrio.\nEl mundo ya no le importaba"
  },
  Task_10565_Name = {
    Text = "Misión de investigación: Disociación activa"
  },
  Task_10565_UnlockCondDesc = {
    Text = "Completa el evento de investigación 1-13 desbloqueado"
  },
  Task_10571_Desc = {
    Text = "Realiza 150 ceremonias de despertar"
  },
  Task_10571_Name = {
    Text = "El genio guardián de secretos III"
  },
  Task_10572_Desc = {
    Text = "Realizar 100 ceremonias de despertar"
  },
  Task_10572_Name = {
    Text = "El genio guardián de secretos II"
  },
  Task_10575_Desc = {
    Text = "Eleva 1 despertador del reino de la carne a nivel 5"
  },
  Task_10575_Name = {
    Text = "Maestría de carne V"
  },
  Task_10576_Desc = {
    Text = "Eleva 1 despertador del reino del mar profundo a nivel 5"
  },
  Task_10576_Name = {
    Text = "Maestría del océano V"
  },
  Task_10577_Desc = {
    Text = "Realiza 50 ceremonias de despertar"
  },
  Task_10577_Name = {
    Text = "El genio guardián de secretos"
  },
  Task_10578_Desc = {
    Text = "Eleva 1 despertador del reino ultra a nivel 5"
  },
  Task_10578_Name = {
    Text = "Maestría transdimensional V"
  },
  Task_10579_Desc = {
    Text = "Posee 12 contratos de nivel 9"
  },
  Task_10579_Name = {
    Text = "Coleccionista de pactos II"
  },
  Task_10580_Desc = {
    Text = "Poseer 6 pactos de nivel 6"
  },
  Task_10580_Name = {
    Text = "Coleccionista de pactos"
  },
  Task_10581_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_10581_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10582_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_10582_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10583_Desc = {
    Text = "Rastrear los restos de Francis"
  },
  Task_10583_Name = {Text = "Objetivo"},
  Task_10584_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_10584_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10585_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_10585_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10586_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_10586_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10587_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_10587_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10588_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_10588_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10589_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_10589_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10590_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_10590_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10591_Desc = {
    Text = "No más de 3 síntomas al completar"
  },
  Task_10591_Name = {
    Text = "Refrescante"
  },
  Task_10592_Desc = {
    Text = "Reingreso al manicomio de Rai"
  },
  Task_10592_Name = {Text = "Objetivo"},
  Task_10593_Desc = {
    Text = "Gana la batalla final en 15 turnos"
  },
  Task_10593_Name = {
    Text = "Gana la batalla final en 15 turnos"
  },
  Task_10595_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10595_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10596_Desc = {
    Text = "Escapar de la tundra"
  },
  Task_10596_Name = {Text = "Objetivo"},
  Task_10597_Desc = {
    Text = "Ejecutar 3 asignaciones"
  },
  Task_10597_Name = {Text = "Asignar"},
  Task_10598_Desc = {
    Text = "Completa en 38 turnos"
  },
  Task_10598_Name = {
    Text = "Completa en 38 turnos"
  },
  Task_10599_Desc = {
    Text = "Consume 2500000 rosas doradas"
  },
  Task_10599_Name = {
    Text = "Derrochar III"
  },
  Task_10600_Desc = {
    Text = "Iniciar sesión en el juego"
  },
  Task_10600_Name = {
    Text = "Iniciar sesión en el juego"
  },
  Task_10601_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10601_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10602_Desc = {
    Text = "Pasar nivel"
  },
  Task_10602_Name = {
    Text = "Completa el nivel"
  },
  Task_10603_Desc = {
    Text = "Despertar todos los despertadores durante la superación"
  },
  Task_10603_Name = {
    Text = "Llegada final"
  },
  Task_10604_Desc = {
    Text = "Al menos 4 creaciones al completar"
  },
  Task_10604_Name = {
    Text = "Poder de creación"
  },
  Task_10605_Desc = {
    Text = "Pasar nivel"
  },
  Task_10605_Name = {
    Text = "Completa el nivel"
  },
  Task_10606_Desc = {
    Text = "No más de 1 síntoma al completar"
  },
  Task_10606_Name = {
    Text = "Refrescante"
  },
  Task_10607_Desc = {
    Text = "Tener al menos 8 cartas de plegaria durante la superación"
  },
  Task_10607_Name = {
    Text = "Poder del sello"
  },
  Task_10608_Desc = {
    Text = "El Guardián del Secreto alcanzó el nivel 25"
  },
  Task_10608_Name = {
    Text = "Prueba del Guardián del Secreto III"
  },
  Task_10609_Desc = {
    Text = "El total de combates tiene 4 o menos veces de explosión de locura para completar"
  },
  Task_10609_Name = {
    Text = "Calma y elegancia"
  },
  Task_10610_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10610_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10611_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_10611_Name = {
    Text = "Seguridad primero"
  },
  Task_10612_Desc = {
    Text = "Completa con un máximo de 3 batallas"
  },
  Task_10612_Name = {
    Text = "Ruptura precisa"
  },
  Task_10613_Desc = {
    Text = "Tener al menos 50 sigilos negros durante la superación"
  },
  Task_10613_Name = {
    Text = "Usar en la próxima ronda"
  },
  Task_10614_Desc = {
    Text = "La tasa de sintonización con 16 despertadores alcanza el nivel 3"
  },
  Task_10614_Name = {
    Text = "Compañero en sintonía VII"
  },
  Task_10616_Desc = {
    Text = "Poseer 4 despertadores de nivel 40 del mar profundo"
  },
  Task_10616_Name = {
    Text = "Señor del mar profundo IV"
  },
  Task_10618_Desc = {
    Text = "Completa en 48 turnos"
  },
  Task_10618_Name = {
    Text = "Completa en 48 turnos"
  },
  Task_10619_Desc = {
    Text = "Completa en 53 turnos"
  },
  Task_10619_Name = {
    Text = "Completa en 53 turnos"
  },
  Task_10620_Desc = {
    Text = "Investiga 30 veces la Residual Dimensional"
  },
  Task_10620_Name = {
    Text = "Ruinas transdimensionales II"
  },
  Task_10621_Desc = {
    Text = "Investiga 60 veces la Residual Dimensional"
  },
  Task_10621_Name = {
    Text = "Ruinas transdimensionales III"
  },
  Task_10622_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10622_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10623_Desc = {
    Text = "Investiga 15 veces la Residual Dimensional"
  },
  Task_10623_Name = {
    Text = "Ruinas transdimensionales"
  },
  Task_10624_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10624_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10625_Desc = {
    Text = "Investiga 120 veces la Residual Orgánica"
  },
  Task_10625_Name = {
    Text = "Ruinas de carne IV"
  },
  Task_10626_Desc = {
    Text = "Investiga 15 veces la Residual Orgánica"
  },
  Task_10626_Name = {
    Text = "Ruinas de carne"
  },
  Task_10627_Desc = {
    Text = "Investiga 30 veces la Residual Orgánica"
  },
  Task_10627_Name = {
    Text = "Ruinas de carne II"
  },
  Task_10628_Desc = {
    Text = "Completa con un máximo de 6 batallas"
  },
  Task_10628_Name = {
    Text = "Ruptura precisa"
  },
  Task_10629_Desc = {
    Text = "Investiga 240 veces la Residual Abisal"
  },
  Task_10629_Name = {
    Text = "Ruinas del océano V"
  },
  Task_10630_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10630_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10631_Desc = {
    Text = "En la batalla específica X (normal), mata a al menos 3 monstruos en un turno"
  },
  Task_10631_Name = {
    Text = "Momento de caza"
  },
  Task_10632_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10632_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10633_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10633_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10634_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10634_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10635_Desc = {
    Text = "Al menos 5 creaciones al completar"
  },
  Task_10635_Name = {
    Text = "Poder de creación"
  },
  Task_10636_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10636_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10637_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10637_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10638_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10638_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10639_Desc = {
    Text = "Completa todas las misiones de la fase para recibir la recompensa"
  },
  Task_10639_Name = {
    Text = "Cuarta fase"
  },
  Task_10640_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10640_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10641_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10641_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10642_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10642_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10643_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10643_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10644_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10644_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10645_Desc = {
    Text = "Eleva 1 despertador del reino ultra a nivel 1"
  },
  Task_10645_Name = {
    Text = "Maestría transdimensional I"
  },
  Task_10646_Desc = {
    Text = "Pasar nivel"
  },
  Task_10646_Name = {
    Text = "Completa el nivel"
  },
  Task_10647_Desc = {
    Text = "Eleva 1 despertador del reino del caos a nivel 1"
  },
  Task_10647_Name = {
    Text = "Maestría del Caos I"
  },
  Task_10648_Desc = {
    Text = "Eleva 1 despertador del reino de la carne a nivel 1"
  },
  Task_10648_Name = {
    Text = "Maestría de carne I"
  },
  Task_10649_Desc = {
    Text = "Eleva 1 despertador del reino del mar profundo a nivel 1"
  },
  Task_10649_Name = {
    Text = "Maestría del océano I"
  },
  Task_10650_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_10650_Name = {
    Text = "Seguridad primero"
  },
  Task_10651_Desc = {
    Text = "Pasar nivel"
  },
  Task_10651_Name = {
    Text = "Completa el nivel"
  },
  Task_10652_Desc = {
    Text = "Completa el evento de investigación\"@1@2\""
  },
  Task_10652_Desc2 = {
    Text = "Completa el evento de investigación\"En Nombre de la Cera\""
  },
  Task_10652_Name2 = {
    Text = "Enigma de cera"
  },
  Task_10653_Desc = {
    Text = "En la investigación del evento\"secreto oriental\"se resonó 3 veces"
  },
  Task_10653_Name = {
    Text = "Eco de gratitud"
  },
  Task_10654_Desc = {
    Text = "Inicio de sesión acumulado 30 días"
  },
  Task_10654_Name = {Text = "Activista"},
  Task_10656_Desc = {
    Text = "Completar el reino oscuro VII (incompleto)"
  },
  Task_10656_Name = {
    Text = "La escultora"
  },
  Task_10658_Desc = {
    Text = "30 puntos por partida"
  },
  Task_10658_Name = {
    Text = "Victoria en la batalla  <size=20><color=#747474>30 puntos por partida</color></size>"
  },
  Task_10660_Desc = {Text = "Chirrido"},
  Task_10660_Name = {Text = "Chirridos"},
  Task_10661_Desc = {
    Text = "Pasar nivel"
  },
  Task_10661_Name = {
    Text = "Completa el nivel"
  },
  Task_10663_Desc = {
    Text = "Inicio de sesión acumulado 7 días"
  },
  Task_10663_Name = {
    Text = "A quien madruga, Dios le ayuda"
  },
  Task_10664_Desc = {
    Text = "Pasar nivel en menos de 50 movimientos"
  },
  Task_10664_Name = {Text = "Estrategia"},
  Task_10665_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_10665_Name = {
    Text = "Seguridad primero"
  },
  Task_10666_Desc = {
    Text = "Completa con un máximo de 7 batallas"
  },
  Task_10666_Name = {
    Text = "Ruptura precisa"
  },
  Task_10667_Desc = {
    Text = "Sube 4 despertados a nivel 60"
  },
  Task_10667_Name = {Text = "Misión 1"},
  Task_10668_Desc = {
    Text = "Completa 20 veces la operación de ataque/defensa/colaboración"
  },
  Task_10668_Name = {
    Text = "Material de habilidad (no activado)"
  },
  Task_10669_Desc = {
    Text = "Completa 10 veces la etapa de investigación principal"
  },
  Task_10669_Name = {
    Text = "Nivel principal (no habilitado)"
  },
  Task_10670_Desc = {
    Text = "Superar el pantano de caro fisura I"
  },
  Task_10671_Desc = {
    Text = "En la tienda, canjea 3 veces la rosa dorada"
  },
  Task_10671_Name = {
    Text = "Compra con monedas de oro"
  },
  Task_10672_Desc = {
    Text = "Dale 10 likes a los exalumnos"
  },
  Task_10672_Name = {
    Text = "Me gusta de amigos"
  },
  Task_10673_Desc = {
    Text = "Completa una existencia trascendental"
  },
  Task_10673_Name = {
    Text = "Jefe semanal"
  },
  Task_10674_Desc = {
    Text = "Participa en el traphase 3 veces"
  },
  Task_10674_Name = {Text = "Lucha PvP"},
  Task_10675_Desc = {
    Text = "Completa la prueba semanal"
  },
  Task_10675_Name = {
    Text = "Pruebas semanales"
  },
  Task_10676_Desc = {
    Text = "Usar asistencia 3 veces"
  },
  Task_10676_Name = {
    Text = "Apoyo de amigos"
  },
  Task_10677_Desc = {
    Text = "Los puntos acumulados en la inmersión fantasmal de esta semana alcanzan 1800"
  },
  Task_10677_Name = {
    Text = "Inmersión fantasmal"
  },
  Task_10678_Desc = {
    Text = "Por cada sigilo negro restante, recibir 3 puntos, máximo 600 puntos durante la superación"
  },
  Task_10678_Name = {
    Text = "Marca negra  <size=20><color=#747474>Se obtienen 3 puntos por cada 1 marca negra restante al final, con un máximo de 600 puntos</color></size>"
  },
  Task_10679_Desc = {
    Text = "Gana la batalla final en 15 turnos o menos"
  },
  Task_10679_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10680_CompleteCondDesc = {
    Text = "Nivel total de despacho>={s1}"
  },
  Task_10680_Desc = {
    Text = "Dimensión, espacio, cuántico... Tal vez nunca entiendas el profundo significado detrás de estas palabras.\nComo no entiendes la mayoría de las cosas que suceden en este mundo"
  },
  Task_10680_Name = {
    Text = "Tarea de investigación: Poema púrpura"
  },
  Task_10680_UnlockCondDesc = {
    Text = "Guardián disponible a nivel 25"
  },
  Task_10681_Desc = {
    Text = "Vida no menor al 80% al completar"
  },
  Task_10681_Name = {
    Text = "Seguridad primero"
  },
  Task_10682_Desc = {
    Text = "Gana la batalla final en 25 turnos"
  },
  Task_10682_Name = {
    Text = "Gana la batalla final en 25 turnos"
  },
  Task_10683_Desc = {
    Text = "Eleva 1 despertador del reino del caos a nivel 2"
  },
  Task_10683_Name = {
    Text = "Maestría del Caos II"
  },
  Task_10684_Desc = {
    Text = "Resonancia 8 veces en el evento de investigación \"@1@2\""
  },
  Task_10684_Desc2 = {
    Text = "En la investigación del evento\"cuidado con los perros\"se resonó 8 veces"
  },
  Task_10684_Name2 = {
    Text = "Eco paciente III"
  },
  Task_10685_Desc = {
    Text = "Luchar contra al menos 2 despertadores del caos"
  },
  Task_10685_Name = {
    Text = "El Caos es la escalera"
  },
  Task_10686_Desc = {
    Text = "Al menos 3 creaciones al completar"
  },
  Task_10686_Name = {
    Text = "Poder de creación"
  },
  Task_10687_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_10687_Name = {
    Text = "Seguridad primero"
  },
  Task_10688_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_10688_Name = {
    Text = "Seguridad primero"
  },
  Task_10689_Desc = {
    Text = "Pasar sin moverse más de 30 pasos"
  },
  Task_10689_Name = {Text = "Estrategia"},
  Task_10690_Desc = {
    Text = "Despertar todos los despertadores durante la superación"
  },
  Task_10690_Name = {
    Text = "Llegada final"
  },
  Task_10691_Desc = {
    Text = "Luchar contra al menos 2 despertadores del caos"
  },
  Task_10691_Name = {
    Text = "El Caos es la escalera"
  },
  Task_10692_Desc = {
    Text = "Luchar contra al menos 2 despertadores del caos"
  },
  Task_10692_Name = {
    Text = "El Caos es la escalera"
  },
  Task_10693_Desc = {
    Text = "Eliminar la fuente de la mutación"
  },
  Task_10693_Name = {Text = "Objetivo"},
  Task_10694_Desc = {
    Text = "Repele a los creyentes de la luz del templo que atacan"
  },
  Task_10694_Name = {Text = "Objetivo"},
  Task_10695_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10695_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10696_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10696_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10698_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10698_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10706_Desc = {
    Text = "Fortalecer 1 vez el pacto (incompleto)"
  },
  Task_10706_Name = {
    Text = "Mejora de adornos (no activado)"
  },
  Task_10707_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_10707_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10708_Desc = {
    Text = "Pasar nivel en menos de 35 movimientos"
  },
  Task_10708_Name = {Text = "Estrategia"},
  Task_10710_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_10710_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10713_Desc = {
    Text = "Eleva 1 despertador del reino del caos a nivel 5"
  },
  Task_10713_Name = {
    Text = "Maestría del Caos V"
  },
  Task_10714_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_10714_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10715_Desc = {
    Text = "Romper el cerco"
  },
  Task_10715_Name = {Text = "Objetivo"},
  Task_10716_Desc = {
    Text = "El Guardián del Secreto alcanzó el nivel 5"
  },
  Task_10716_Name = {
    Text = "Prueba del Guardián del Secreto I"
  },
  Task_10717_Desc = {
    Text = "En la batalla final, acumula un escudo mayor o igual a 1500 en una sola ronda"
  },
  Task_10717_Name = {
    Text = "Defensa Excesiva"
  },
  Task_10720_Desc = {
    Text = "Superar el dominio del caos fisura VII"
  },
  Task_10720_Name = {Text = "Misión 5"},
  Task_10721_Desc = {
    Text = "Fortalece cualquier 6 pactos hasta el nivel 12"
  },
  Task_10721_Name = {Text = "Misión 4"},
  Task_10722_Desc = {
    Text = "Tener al menos 8 cartas de plegaria durante la superación"
  },
  Task_10722_Name = {
    Text = "Poder del sello"
  },
  Task_10723_Desc = {
    Text = "El total de combates tiene 4 o menos veces de explosión de locura para completar"
  },
  Task_10723_Name = {
    Text = "Calma y elegancia"
  },
  Task_10724_Desc = {
    Text = "Aumenta cualquier habilidad de despertador hasta el nivel 4"
  },
  Task_10724_Name = {Text = "Misión 1"},
  Task_10725_Desc = {
    Text = "En la batalla final, acumula un escudo mayor o igual a 2000 en una sola ronda"
  },
  Task_10725_Name = {
    Text = "Defensa Excesiva"
  },
  Task_10727_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10727_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10728_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10728_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10729_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10729_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10733_CompleteCondDesc = {
    Text = "Nivel total de despacho>={s1}"
  },
  Task_10733_Desc = {
    Text = "Era el lenguaje con el que Dios escribió el universo.\nCuando lo escuchas, escuchas el infinito"
  },
  Task_10733_Name = {
    Text = "Misión de investigación: Fragmentos antiguos"
  },
  Task_10733_UnlockCondDesc = {
    Text = "Completa el evento de investigación 1-13 desbloqueado"
  },
  Task_10734_Desc = {
    Text = "Completar 600 veces Búsqueda de Cupones"
  },
  Task_10734_Name = {
    Text = "Buscador de oro V"
  },
  Task_10735_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_10735_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10736_CompleteCondDesc = {
    Text = "Nivel total de despacho>={s1}"
  },
  Task_10736_Desc = {
    Text = "En términos estrictos, los despertadores son también una forma de tecnología de ficha de plata.\nDebes esforzarte al máximo para evitar que se queden atrás"
  },
  Task_10736_Name = {
    Text = "Tarea de investigación: Preparación de pociones"
  },
  Task_10737_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10737_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10738_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_10738_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10739_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10739_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10740_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10740_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10741_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_10741_Name = {
    Text = "Seguridad primero"
  },
  Task_10742_Desc = {
    Text = "Al menos 2 creaciones al completar"
  },
  Task_10742_Name = {
    Text = "Poder de creación"
  },
  Task_10743_Desc = {
    Text = "Luchar contra al menos 2 despertadores del caos"
  },
  Task_10743_Name = {
    Text = "El Caos es la escalera"
  },
  Task_10744_Desc = {
    Text = "Completa con un máximo de 5 batallas"
  },
  Task_10744_Name = {
    Text = "Ruptura precisa"
  },
  Task_10745_Desc = {
    Text = "No más de 3 síntomas al completar"
  },
  Task_10745_Name = {
    Text = "Refrescante"
  },
  Task_10746_Desc = {
    Text = "Tener al menos 100 sigilos negros durante la superación"
  },
  Task_10746_Name = {
    Text = "Usar en la próxima ronda"
  },
  Task_10747_Desc = {
    Text = "Luchar contra al menos 2 despertadores del caos"
  },
  Task_10747_Name = {
    Text = "El Caos es la escalera"
  },
  Task_10748_Desc = {
    Text = "Despertar todos los despertadores durante la superación"
  },
  Task_10748_Name = {
    Text = "Llegada final"
  },
  Task_10749_Desc = {
    Text = "Al menos 4 creaciones al completar"
  },
  Task_10749_Name = {
    Text = "Poder de creación"
  },
  Task_10750_Desc = {
    Text = "Pasar nivel"
  },
  Task_10750_Name = {
    Text = "Completa el nivel"
  },
  Task_10751_Desc = {
    Text = "Completa en 88 turnos"
  },
  Task_10751_Name = {
    Text = "Completa en 88 turnos"
  },
  Task_10752_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_10752_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10753_Desc = {
    Text = "Resonancia 3 veces en el evento de investigación \"@1@2\""
  },
  Task_10753_Desc2 = {
    Text = "En el evento de investigación \"En Nombre de la Cera\" resuena 3 veces"
  },
  Task_10753_Name2 = {
    Text = "Eco convulso"
  },
  Task_10754_Desc = {
    Text = "Resonancia 6 veces en el evento de investigación \"@1@2\""
  },
  Task_10754_Desc2 = {
    Text = "En el evento de investigación \"En Nombre de la Cera\" resuena 6 veces"
  },
  Task_10754_Name2 = {
    Text = "Eco convulso II"
  },
  Task_10755_Desc = {
    Text = "Resonancia 8 veces en el evento de investigación \"@1@2\""
  },
  Task_10755_Desc2 = {
    Text = "En el evento de investigación \"En Nombre de la Cera\" resuena 8 veces"
  },
  Task_10755_Name2 = {
    Text = "Eco convulso III"
  },
  Task_10756_Desc = {
    Text = "Resonancia 3 veces en el evento de investigación \"@1@2\""
  },
  Task_10756_Desc2 = {
    Text = "En la investigación del evento\"cuidado con los perros\"se resonó 3 veces"
  },
  Task_10756_Name2 = {
    Text = "Eco paciente"
  },
  Task_10757_Desc = {
    Text = "Resonancia 6 veces en el evento de investigación \"@1@2\""
  },
  Task_10757_Desc2 = {
    Text = "En la investigación del evento\"cuidado con los perros\"se resonó 6 veces"
  },
  Task_10757_Name2 = {
    Text = "Eco paciente II"
  },
  Task_10758_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_10758_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10759_Desc = {
    Text = "Resonancia 10 veces en el evento de investigación \"@1@2\""
  },
  Task_10759_Desc2 = {
    Text = "En la investigación del evento\"cuidado con los perros\"se resonó 10 veces"
  },
  Task_10759_Name2 = {
    Text = "Eco paciente IV"
  },
  Task_10760_Desc = {
    Text = "Resonancia 3 veces en el evento de investigación \"@1@2\""
  },
  Task_10760_Desc2 = {
    Text = "Resonancia 3 veces en el evento de investigación \"En el Silencio\""
  },
  Task_10760_Name2 = {
    Text = "Eco de dolor"
  },
  Task_10761_Desc = {
    Text = "Resonancia 6 veces en el evento de investigación \"@1@2\""
  },
  Task_10761_Desc2 = {
    Text = "En el evento de investigación \"En el Silencio\" resuena 6 veces"
  },
  Task_10761_Name2 = {
    Text = "Eco de dolor II"
  },
  Task_10762_Desc = {
    Text = "Resonancia 8 veces en el evento de investigación \"@1@2\""
  },
  Task_10762_Desc2 = {
    Text = "En el evento de investigación \"En el Silencio\" resuena 8 veces"
  },
  Task_10762_Name2 = {
    Text = "Eco de dolor III"
  },
  Task_10763_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_10763_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10764_Desc = {
    Text = "Completa 1 vez en las Profundidades del Mar"
  },
  Task_10764_Name = {
    Text = "Escalada de torre - Mar profundo"
  },
  Task_10765_Desc = {
    Text = "Gana la batalla final en 15 turnos o menos"
  },
  Task_10765_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10766_Desc = {
    Text = "Pasar nivel"
  },
  Task_10766_Name = {
    Text = "Completa el nivel"
  },
  Task_10767_Desc = {
    Text = "Pasar nivel"
  },
  Task_10767_Name = {
    Text = "Completa el nivel"
  },
  Task_10768_Desc = {
    Text = "Poseer 4 despertadores de nivel 10 ultra"
  },
  Task_10768_Name = {
    Text = "Maestro transdimensional"
  },
  Task_10769_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_10769_Name = {
    Text = "Seguridad primero"
  },
  Task_10770_Desc = {
    Text = "Reclama después de completar todas las misiones del capítulo"
  },
  Task_10770_Name = {
    Text = "Maestría en dominios V"
  },
  Task_10771_Desc = {
    Text = "Completa 1 vez en el Dominio del Caos"
  },
  Task_10771_Name = {
    Text = "Escalada de torre - Caos"
  },
  Task_10772_Desc = {
    Text = "Completa el viaje transdimensional 1 vez"
  },
  Task_10772_Name = {
    Text = "Escalada de torre - Dimensión"
  },
  Task_10773_Desc = {
    Text = "Pasar una vez el Pantano de Carne"
  },
  Task_10773_Name = {
    Text = "Escalada de torre - Carne"
  },
  Task_10774_Desc = {
    Text = "Pasar una vez la Zona de Desastre (puntos de entrenamiento alcanzan 30)"
  },
  Task_10774_Name = {
    Text = "Zona de Desastre"
  },
  Task_10775_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10775_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10776_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10776_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10777_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10777_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10778_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10778_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10779_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10779_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10780_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10780_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10781_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10781_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10782_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10782_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10783_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10783_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10784_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10784_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10785_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10785_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10786_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10786_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10787_CompleteCondDesc = {
    Text = "Nivel total de despacho>={s1}"
  },
  Task_10787_Desc = {
    Text = "Las cosas brillantes no son necesariamente oro, pero definitivamente tienen un alto precio.\nSe dice que Mitag fue fundada por un grupo de alquimistas apartados, cuya ambición va mucho más allá de convertir piedras en oro"
  },
  Task_10787_Name = {
    Text = "Tarea de investigación: Notas de alquimia"
  },
  Task_10789_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10789_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10790_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10790_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10791_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10791_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10792_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10792_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10793_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10793_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10794_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10794_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10795_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10795_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10796_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10796_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10797_Desc = {
    Text = "Luchar contra al menos 2 despertadores del caos"
  },
  Task_10797_Name = {
    Text = "El Caos es la escalera"
  },
  Task_10798_Desc = {
    Text = "Aplica 2000 capas de veneno al enemigo"
  },
  Task_10798_Name = {
    Text = "Experto en toxicología III"
  },
  Task_10799_Desc = {
    Text = "Aplica 1000 capas de veneno al enemigo"
  },
  Task_10799_Name = {
    Text = "Experto en toxicología II"
  },
  Task_10800_Desc = {
    Text = "Contraataca y mata a 4 enemigos para obtener la victoria"
  },
  Task_10800_Name = {
    Text = "Defensa propia"
  },
  Task_10801_Desc = {
    Text = "Aplica 5000 capas de veneno al enemigo"
  },
  Task_10801_Name = {
    Text = "Experto en toxicología IV"
  },
  Task_10802_Desc = {
    Text = "Completa la mazmorra con 30 cartas en el mazo"
  },
  Task_10802_Name = {
    Text = "Coleccionista de cartas"
  },
  Task_10803_Desc = {
    Text = "Mata a 6 enemigos con daño crítico y gana"
  },
  Task_10803_Name = {
    Text = "Violencia repentina"
  },
  Task_10804_Desc = {
    Text = "Descarta 30 cartas en una batalla y gana"
  },
  Task_10804_Name = {
    Text = "Despreciar todo"
  },
  Task_10805_Desc = {
    Text = "Durante la misión, tener 8 cartas de síntoma en el mazo"
  },
  Task_10805_Name = {Text = "Maldito"},
  Task_10806_Desc = {
    Text = "Un turno consume 10 de aritmética y resultas victorioso"
  },
  Task_10806_Name = {
    Text = "Plan perfecto"
  },
  Task_10807_Desc = {
    Text = "Completa cualquier mazmorra con 7 creaciones"
  },
  Task_10807_Name = {
    Text = "Coleccionista de creación"
  },
  Task_10808_Desc = {
    Text = "Aumenta cualquier habilidad de despertador hasta el nivel 5"
  },
  Task_10808_Name = {Text = "Misión 2"},
  Task_10809_Desc = {
    Text = "Eleva 1 despertador del reino del caos a nivel 4"
  },
  Task_10809_Name = {
    Text = "Maestría del Caos IV"
  },
  Task_10810_Desc = {
    Text = "Completar la transcripción del pacto 10 veces"
  },
  Task_10810_Name = {Text = "Misión 4"},
  Task_10811_Desc = {
    Text = "Superar el dominio del caos fisura VIII"
  },
  Task_10811_Name = {Text = "Misión 5"},
  Task_10812_Desc = {
    Text = "Eleva 1 despertador del reino ultra a nivel 4"
  },
  Task_10812_Name = {
    Text = "Maestría transdimensional IV"
  },
  Task_10814_Desc = {
    Text = "Pasar nivel"
  },
  Task_10814_Name = {
    Text = "Completa el nivel"
  },
  Task_10815_Desc = {
    Text = "Tener un máximo de 6 cartas de plegaria durante la superación"
  },
  Task_10815_Name = {
    Text = "Supresión de marcas"
  },
  Task_10817_Desc = {
    Text = "Completar 50 veces Refinamiento de Preparados"
  },
  Task_10817_Name = {
    Text = "El genio farmacéutico"
  },
  Task_10818_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10818_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10819_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10819_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10820_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10820_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10821_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10821_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10822_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10822_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10823_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10823_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10824_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10824_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10825_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_10825_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10826_Desc = {
    Text = "Pasar nivel"
  },
  Task_10826_Name = {
    Text = "Completa el nivel"
  },
  Task_10827_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10827_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10828_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_10828_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10830_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10830_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10831_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10831_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10832_Desc = {
    Text = "Pasar nivel"
  },
  Task_10832_Name = {
    Text = "Completa el nivel"
  },
  Task_10833_Desc = {
    Text = "Pasar nivel"
  },
  Task_10833_Name = {
    Text = "Completa el nivel"
  },
  Task_10834_Desc = {
    Text = "Tener al menos 10 cartas de plegaria durante la superación"
  },
  Task_10834_Name = {
    Text = "Poder del sello"
  },
  Task_10835_Desc = {
    Text = "Pasar nivel"
  },
  Task_10835_Name = {
    Text = "Completa el nivel"
  },
  Task_10836_Desc = {
    Text = "Gana la batalla final en 20 turnos"
  },
  Task_10836_Name = {
    Text = "Gana la batalla final en 20 turnos"
  },
  Task_10839_Desc = {
    Text = "Pasar nivel en menos de 50 movimientos"
  },
  Task_10839_Name = {Text = "Estrategia"},
  Task_10840_Desc = {
    Text = "Completa en 43 turnos"
  },
  Task_10840_Name = {
    Text = "Completa en 43 turnos"
  },
  Task_10842_Desc = {
    Text = "Completar el evento de investigación \"Cuidado con los perros\" dificultad difícil"
  },
  Task_10842_Name = {
    Text = "La escultora"
  },
  Task_10844_Desc = {
    Text = "Eleva 1 despertador del reino del mar profundo a nivel 2"
  },
  Task_10844_Name = {
    Text = "Maestría del océano II"
  },
  Task_10845_Desc = {
    Text = "Pasar nivel"
  },
  Task_10845_Name = {
    Text = "Completa el nivel"
  },
  Task_10848_Desc = {
    Text = "Pasar sin moverse más de 24 pasos"
  },
  Task_10848_Name = {Text = "Estrategia"},
  Task_10852_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10852_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10853_Desc = {
    Text = "Pasar nivel"
  },
  Task_10853_Name = {
    Text = "Completa el nivel"
  },
  Task_10854_Desc = {
    Text = "Pasar nivel"
  },
  Task_10854_Name = {
    Text = "Completa el nivel"
  },
  Task_10855_Desc = {
    Text = "Pasar nivel"
  },
  Task_10855_Name = {
    Text = "Completa el nivel"
  },
  Task_10857_Desc = {
    Text = "Pasar nivel"
  },
  Task_10857_Name = {
    Text = "Completa el nivel"
  },
  Task_10858_Desc = {
    Text = "Pasar nivel"
  },
  Task_10858_Name = {
    Text = "Completa el nivel"
  },
  Task_10859_Desc = {
    Text = "Pasar nivel"
  },
  Task_10859_Name = {
    Text = "Completa el nivel"
  },
  Task_10860_Desc = {
    Text = "Pasar nivel"
  },
  Task_10860_Name = {
    Text = "Completa el nivel"
  },
  Task_10861_Desc = {
    Text = "Pasar nivel"
  },
  Task_10861_Name = {
    Text = "Completa el nivel"
  },
  Task_10862_Desc = {
    Text = "Pasar nivel"
  },
  Task_10862_Name = {
    Text = "Completa el nivel"
  },
  Task_10863_Desc = {
    Text = "Pasar nivel"
  },
  Task_10863_Name = {
    Text = "Completa el nivel"
  },
  Task_10864_Desc = {
    Text = "Pasar nivel"
  },
  Task_10864_Name = {
    Text = "Completa el nivel"
  },
  Task_10865_Desc = {
    Text = "Se han realizado un total de 100 ceremonias de despertar"
  },
  Task_10865_Name = {
    Text = "Robar carta"
  },
  Task_10866_Desc = {
    Text = "Pasar nivel"
  },
  Task_10866_Name = {
    Text = "Completa el nivel"
  },
  Task_10867_Desc = {
    Text = "Pasar nivel"
  },
  Task_10867_Name = {
    Text = "Completa el nivel"
  },
  Task_10868_Desc = {
    Text = "Pasar nivel"
  },
  Task_10868_Name = {
    Text = "Completa el nivel"
  },
  Task_10869_Desc = {
    Text = "El total de combates tiene 4 o menos veces de explosión de locura para completar"
  },
  Task_10869_Name = {
    Text = "Calma y elegancia"
  },
  Task_10870_Desc = {
    Text = "Mejorar la habilidad del despertador 100 veces"
  },
  Task_10870_Name = {
    Text = "Entrenamiento de habilidades IV"
  },
  Task_10871_Desc = {
    Text = "Mejorar la habilidad del despertador 200 veces"
  },
  Task_10871_Name = {
    Text = "Entrenamiento de habilidades V"
  },
  Task_10872_Desc = {
    Text = "Poseer 4 despertadores de nivel 60 ultra"
  },
  Task_10872_Name = {
    Text = "Maestro transdimensional VI"
  },
  Task_10873_Desc = {
    Text = "Mejorar la habilidad del despertador 10 veces"
  },
  Task_10873_Name = {
    Text = "Entrenamiento de habilidades"
  },
  Task_10874_Desc = {
    Text = "Mejorar la habilidad del despertador 20 veces"
  },
  Task_10874_Name = {
    Text = "Entrenamiento de habilidades II"
  },
  Task_10875_Desc = {
    Text = "Mejorar la habilidad del despertador 50 veces"
  },
  Task_10875_Name = {
    Text = "Entrenamiento de habilidades III"
  },
  Task_10876_Desc = {
    Text = "Poseer 4 despertadores de nivel 20 ultra"
  },
  Task_10876_Name = {
    Text = "Maestro transdimensional II"
  },
  Task_10877_Desc = {
    Text = "Poseer 4 despertadores de nivel 30 ultra"
  },
  Task_10877_Name = {
    Text = "Maestro transdimensional III"
  },
  Task_10878_Desc = {
    Text = "Poseer 4 despertadores de nivel 40 ultra"
  },
  Task_10878_Name = {
    Text = "Maestro transdimensional IV"
  },
  Task_10879_Desc = {
    Text = "Poseer 4 despertadores de nivel 50 ultra"
  },
  Task_10879_Name = {
    Text = "Maestro transdimensional V"
  },
  Task_10880_Desc = {
    Text = "Pasar Capítulo Olvidado, capítulo 2 «En nombre de las estatuas de cera»: Dificultad"
  },
  Task_10880_Name = {Text = "Misión 3"},
  Task_10881_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_10881_Name = {
    Text = "Seguridad primero"
  },
  Task_10882_Desc = {
    Text = "Pasar nivel en menos de 35 movimientos"
  },
  Task_10882_Name = {Text = "Estrategia"},
  Task_10883_Desc = {
    Text = "Reclama después de completar todas las misiones del capítulo"
  },
  Task_10883_Name = {
    Text = "Maestría en dominios II"
  },
  Task_10884_Desc = {
    Text = "Tener al menos 8 cartas de plegaria durante la superación"
  },
  Task_10884_Name = {
    Text = "Poder del sello"
  },
  Task_10885_Desc = {
    Text = "Luchar contra al menos 2 despertadores del caos"
  },
  Task_10885_Name = {
    Text = "El Caos es la escalera"
  },
  Task_10886_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_10886_Name = {
    Text = "Seguridad primero"
  },
  Task_10887_Desc = {
    Text = "Primera batalla completada, mata a esos niños y recupera tus cosas"
  },
  Task_10887_Name = {
    Text = "Primera batalla completada"
  },
  Task_10888_Desc = {
    Text = "Pasar nivel en menos de 40 movimientos"
  },
  Task_10888_Name = {Text = "Estrategia"},
  Task_10889_Desc = {
    Text = "Tener un máximo de 6 cartas de plegaria durante la superación"
  },
  Task_10889_Name = {
    Text = "Supresión de marcas"
  },
  Task_10890_Desc = {
    Text = "Tener al menos 10 cartas de plegaria durante la superación"
  },
  Task_10890_Name = {
    Text = "Poder del sello"
  },
  Task_10892_Desc = {
    Text = "Pasar sin moverse más de 28 pasos"
  },
  Task_10892_Name = {Text = "Estrategia"},
  Task_10893_Desc = {
    Text = "Pasar nivel"
  },
  Task_10893_Name = {
    Text = "Completa el nivel"
  },
  Task_10894_Desc = {
    Text = "Pasar nivel"
  },
  Task_10894_Name = {
    Text = "Completa el nivel"
  },
  Task_10895_Desc = {
    Text = "Pasar nivel"
  },
  Task_10895_Name = {
    Text = "Completa el nivel"
  },
  Task_10896_Desc = {
    Text = "Pasar nivel"
  },
  Task_10896_Name = {
    Text = "Completa el nivel"
  },
  Task_10897_Desc = {
    Text = "Pasar nivel"
  },
  Task_10897_Name = {
    Text = "Completa el nivel"
  },
  Task_10898_Desc = {
    Text = "Pasar nivel"
  },
  Task_10898_Name = {
    Text = "Completa el nivel"
  },
  Task_10899_Desc = {
    Text = "Pasar nivel"
  },
  Task_10899_Name = {
    Text = "Completa el nivel"
  },
  Task_10900_Desc = {
    Text = "Completa con 1% de resistencia a la muerte restante, obtén 1 punto, máximo 600 puntos"
  },
  Task_10900_Name = {
    Text = "Con destreza <size=20><color=#747474>1 punto por cada 1% de resistencia a la muerte restante al completar, hasta 600 puntos</color></size>"
  },
  Task_10901_Desc = {
    Text = "Pasar nivel"
  },
  Task_10901_Name = {
    Text = "Completa el nivel"
  },
  Task_10902_Desc = {
    Text = "Pasar nivel"
  },
  Task_10902_Name = {
    Text = "Completa el nivel"
  },
  Task_10904_Desc = {
    Text = "Gana la batalla final en 8 turnos o menos"
  },
  Task_10904_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10905_Desc = {
    Text = "Lucha contra las esculturas de cera en el subsuelo"
  },
  Task_10905_Name = {Text = "Objetivo"},
  Task_10906_Desc = {
    Text = "No más de 3 síntomas al completar"
  },
  Task_10906_Name = {
    Text = "Refrescante"
  },
  Task_10907_Desc = {
    Text = "Completa con un máximo de 7 batallas"
  },
  Task_10907_Name = {
    Text = "Ruptura precisa"
  },
  Task_10908_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10908_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10909_Desc = {
    Text = "El Guardián del Secreto alcanzó el nivel 15"
  },
  Task_10909_Name = {
    Text = "Prueba del Guardián del Secreto II"
  },
  Task_10910_Desc = {
    Text = "En la investigación del evento\"secreto oriental\"se resonó 8 veces"
  },
  Task_10910_Name = {
    Text = "Eco de gratitud III"
  },
  Task_10911_Desc = {
    Text = "En la investigación del evento\"niebla oriental\"se resonó 6 veces"
  },
  Task_10911_Name = {
    Text = "Eco de gratitud II"
  },
  Task_10912_Desc = {
    Text = "Eleva 1 despertador del reino de la carne a nivel 2"
  },
  Task_10912_Name = {
    Text = "Maestría de carne II"
  },
  Task_10913_Desc = {
    Text = "Chirridos, Chirridos"
  },
  Task_10913_Name = {Text = "Chirridos"},
  Task_10914_Desc = {
    Text = "Ir a la oficina del director"
  },
  Task_10914_Name = {Text = "Objetivo"},
  Task_10915_Desc = {
    Text = "La tasa de sintonización con 12 despertadores alcanza el nivel 5"
  },
  Task_10915_Name = {
    Text = "Compañero en sintonía VI"
  },
  Task_10916_Desc = {
    Text = "Completar el evento de investigación \"Secreto oriental\""
  },
  Task_10916_Name = {
    Text = "Papel dorado"
  },
  Task_10917_Desc = {
    Text = "La tasa de sintonización con 16 despertadores alcanza el nivel 5"
  },
  Task_10917_Name = {
    Text = "Compañero en sintonía VIII"
  },
  Task_10918_Desc = {
    Text = "Completa el evento de investigación\"@1@2\""
  },
  Task_10918_Desc2 = {
    Text = "Completar el evento de investigación \"Cuidado con los perros\""
  },
  Task_10918_Name2 = {
    Text = "Ojo transdimensional"
  },
  Task_10919_Desc = {
    Text = "Pasar nivel"
  },
  Task_10919_Name = {
    Text = "Completa el nivel"
  },
  Task_10920_Desc = {
    Text = "Pasar nivel"
  },
  Task_10920_Name = {
    Text = "Completa el nivel"
  },
  Task_10921_Desc = {
    Text = "Pasar nivel"
  },
  Task_10921_Name = {
    Text = "Completa el nivel"
  },
  Task_10922_Desc = {
    Text = "Completar 200 veces Ruinas de Ponape"
  },
  Task_10922_Name = {
    Text = "Bendición de Bonaparte III"
  },
  Task_10923_Desc = {
    Text = "Completar 100 veces Ruinas de Ponape"
  },
  Task_10923_Name = {
    Text = "Bendición de Bonaparte II"
  },
  Task_10924_Desc = {
    Text = "Completar 400 veces Clúster del Caos"
  },
  Task_10924_Name = {
    Text = "Teórico de enjambres IV"
  },
  Task_10925_Desc = {
    Text = "Completar 200 veces Clúster del Caos"
  },
  Task_10925_Name = {
    Text = "Teórico de enjambres III"
  },
  Task_10926_Desc = {
    Text = "Completar 50 veces Ruinas de Ponape"
  },
  Task_10926_Name = {
    Text = "Bendición de Bonaparte"
  },
  Task_10927_Desc = {
    Text = "Completar 600 veces Clúster del Caos"
  },
  Task_10927_Name = {
    Text = "Teórico de enjambres V"
  },
  Task_10928_Desc = {
    Text = "Investiga 240 veces la Residual Dimensional"
  },
  Task_10928_Name = {
    Text = "Ruinas transdimensionales V"
  },
  Task_10929_Desc = {
    Text = "Investiga 120 veces la Residual Dimensional"
  },
  Task_10929_Name = {
    Text = "Ruinas transdimensionales IV"
  },
  Task_10931_Desc = {
    Text = "Completar 50 veces Clúster del Caos"
  },
  Task_10931_Name = {
    Text = "Teórico de enjambres"
  },
  Task_10932_Desc = {
    Text = "Se han consumido un total de 2500 sellos negros"
  },
  Task_10932_Name = {
    Text = "Invocación Negra IV"
  },
  Task_10933_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10933_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10934_CompleteCondDesc = {
    Text = "Nivel total de despacho>={s1}"
  },
  Task_10934_Desc = {
    Text = [[
Toda vida finalmente regresa al mar.
Como el flujo interminable del tiempo, es el comienzo del fin]]
  },
  Task_10934_Name = {
    Text = "Tarea de investigación: Poema azul"
  },
  Task_10934_UnlockCondDesc = {
    Text = "Guardián disponible a nivel 25"
  },
  Task_10935_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10935_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10936_Desc = {
    Text = "60 puntos por partida"
  },
  Task_10936_Name = {
    Text = "Vence a un élite  <size=20><color=#747474>60 puntos por partida</color></size>"
  },
  Task_10938_Desc = {
    Text = "Posee 18 contratos de nivel 12"
  },
  Task_10938_Name = {
    Text = "Coleccionista de pactos III"
  },
  Task_10941_Desc = {
    Text = "Completa con no más de 1 carta de despertar, obtén 100 puntos"
  },
  Task_10941_Name = {
    Text = "Ignorado <size=20><color=#747474>Al completar, un despertado no tiene más de 1 carta</color></size>"
  },
  Task_10944_Desc = {
    Text = "Poseer 4 despertadores de nivel 20 del mar profundo"
  },
  Task_10944_Name = {
    Text = "Señor del mar profundo II"
  },
  Task_10946_Desc = {
    Text = "Sube 4 despertados a nivel 50"
  },
  Task_10946_Name = {Text = "Misión 2"},
  Task_10947_Desc = {
    Text = "Pasar nivel"
  },
  Task_10947_Name = {
    Text = "Objetivo 1 pendiente de redacción"
  },
  Task_10948_Desc = {
    Text = "Manicomio de investigación"
  },
  Task_10948_Name = {Text = "Objetivo"},
  Task_10949_Desc = {
    Text = "No más de 1 síntoma al completar"
  },
  Task_10949_Name = {
    Text = "Refrescante"
  },
  Task_10951_Desc = {
    Text = "Completa con 1% de vida restante, obtén 1 punto, máximo 100 puntos"
  },
  Task_10951_Name = {
    Text = "Vida restante  <size=20><color=#747474>Por cada 1% de vida restante al completar, obtienes 1 punto, hasta 100 puntos</color></size>"
  },
  Task_10953_Desc = {
    Text = "Pasar Capítulo Olvidado, capítulo 2 «En nombre de las estatuas de cera»: Dificultad"
  },
  Task_10954_Desc = {
    Text = "\"Calma\" a los niños enojados"
  },
  Task_10954_Name = {Text = "Objetivo"},
  Task_10955_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_10955_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10956_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_10956_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10957_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_10957_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10958_Desc = {
    Text = "Pasar nivel"
  },
  Task_10958_Name = {
    Text = "Completa el nivel"
  },
  Task_10959_Desc = {
    Text = "Completar el reino oscuro III (incompleto)"
  },
  Task_10962_Desc = {
    Text = "Pasar nivel"
  },
  Task_10962_Name = {
    Text = "Completa el nivel"
  },
  Task_10963_Desc = {
    Text = "Pasar nivel en menos de 35 movimientos"
  },
  Task_10963_Name = {Text = "Estrategia"},
  Task_10964_Desc = {
    Text = "Pasar nivel"
  },
  Task_10964_Name = {
    Text = "Consejo objetivo máx. 8 caracteres"
  },
  Task_10965_Desc = {
    Text = "Gana la batalla final en 15 turnos o menos"
  },
  Task_10965_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10966_Desc = {
    Text = "Pasar nivel en menos de 40 movimientos"
  },
  Task_10966_Name = {Text = "Estrategia"},
  Task_10969_Desc = {
    Text = "Vida no menor al 80% al completar"
  },
  Task_10969_Name = {
    Text = "Seguridad primero"
  },
  Task_10970_Desc = {
    Text = "Eleva 1 despertador del reino del mar profundo a nivel 4"
  },
  Task_10970_Name = {
    Text = "Maestría del océano IV"
  },
  Task_10971_Desc = {
    Text = "Gana la batalla final en 8 turnos o menos"
  },
  Task_10971_Name = {
    Text = "Rápido y decisivo"
  },
  Task_10972_Desc = {
    Text = "Eleva 1 despertador del reino de la carne a nivel 4"
  },
  Task_10972_Name = {
    Text = "Maestría de carne IV"
  },
  Task_10973_Desc = {
    Text = "Completa con un máximo de 7 batallas"
  },
  Task_10973_Name = {
    Text = "Ruptura precisa"
  },
  Task_10974_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10974_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10975_CompleteCondDesc = {
    Text = "Nivel total de despacho>={s1}"
  },
  Task_10975_Desc = {
    Text = "\"Transcribirá tu corazón.\"\n\"¿Sí? Entonces debe estar lleno de cicatrices.\""
  },
  Task_10975_Name = {
    Text = "Misión de investigación: Terapia de imágenes"
  },
  Task_10975_UnlockCondDesc = {
    Text = "Completa el evento de investigación 1-13 desbloqueado"
  },
  Task_10976_Desc = {
    Text = "Pasar Capítulo Olvidado, capítulo 4 «En el Silencio»: Dificultad"
  },
  Task_10976_Name = {Text = "Misión 3"},
  Task_10977_Desc = {
    Text = "Completa en 26 turnos"
  },
  Task_10977_Name = {
    Text = "Completa en 26 turnos"
  },
  Task_10981_Desc = {
    Text = "Gana la batalla final en 5 turnos"
  },
  Task_10981_Name = {
    Text = "Gana la batalla final en 5 turnos"
  },
  Task_10982_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10982_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10983_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10983_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10984_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10984_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10985_Desc = {
    Text = "Investiga 60 veces la Residual Orgánica"
  },
  Task_10985_Name = {
    Text = "Ruinas de carne III"
  },
  Task_10986_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10986_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10987_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_10987_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_10988_Desc = {
    Text = "Pasar nivel"
  },
  Task_10988_Name = {
    Text = "Completa el nivel"
  },
  Task_10989_Desc = {
    Text = "Pasar nivel"
  },
  Task_10989_Name = {
    Text = "Completa el nivel"
  },
  Task_10991_Desc = {
    Text = "Pasar nivel"
  },
  Task_10991_Name = {
    Text = "Completa el nivel"
  },
  Task_10992_Desc = {
    Text = "Pasar nivel"
  },
  Task_10992_Name = {
    Text = "Completa el nivel"
  },
  Task_10993_Desc = {
    Text = "Cuidado con lo que acecha en la oscuridad"
  },
  Task_10993_Name = {Text = "Objetivo"},
  Task_10994_Desc = {
    Text = "Pasar nivel"
  },
  Task_10994_Name = {
    Text = "Completa el nivel"
  },
  Task_10995_Desc = {
    Text = "Pasar nivel"
  },
  Task_10995_Name = {
    Text = "Completa el nivel"
  },
  Task_10997_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_10997_Name = {
    Text = "Seguridad primero"
  },
  Task_10998_Desc = {
    Text = "Completa con un máximo de 7 batallas"
  },
  Task_10998_Name = {
    Text = "Ruptura precisa"
  },
  Task_10999_Desc = {
    Text = "Gana la batalla final en 7 turnos o menos"
  },
  Task_10999_Name = {
    Text = "Rápido y decisivo"
  },
  Task_11003_Desc = {
    Text = "No más de 1 síntoma al completar"
  },
  Task_11003_Name = {
    Text = "Refrescante"
  },
  Task_11004_Desc = {
    Text = "Ayudar a Lotan a perseguir al enemigo"
  },
  Task_11004_Name = {Text = "Objetivo"},
  Task_11005_Desc = {
    Text = "Investiga 120 veces la Residual Abisal"
  },
  Task_11005_Name = {
    Text = "Ruinas del océano IV"
  },
  Task_11006_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_11006_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_11007_Desc = {
    Text = "Completa el evento de investigación\"@1@2\""
  },
  Task_11007_Desc2 = {
    Text = "Completa el evento de investigación\"En el Silencio\""
  },
  Task_11007_Name2 = {
    Text = "Mamá, no me duele"
  },
  Task_11008_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_11008_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_11009_Desc = {
    Text = "Pasar nivel"
  },
  Task_11009_Name = {
    Text = "Completa el nivel"
  },
  Task_11010_Desc = {
    Text = "Se han consumido un total de 5000 sellos negros"
  },
  Task_11010_Name = {
    Text = "Invocación Negra V"
  },
  Task_11011_Desc = {
    Text = "Completa con al menos 80% de vida restante"
  },
  Task_11011_Name = {Text = "Pan comido"},
  Task_11012_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_11012_Name = {
    Text = "Rápido y decisivo"
  },
  Task_11013_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_11013_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_11014_Desc = {
    Text = "Fortalecer el pacto 3 veces"
  },
  Task_11014_Name = {
    Text = "Prueba temporal 2 (no utilizada)"
  },
  Task_11015_Desc = {
    Text = "Subir de nivel Despertar 3 veces"
  },
  Task_11015_Name = {
    Text = "Prueba temporal 1 (no utilizada)"
  },
  Task_11016_Desc = {
    Text = "En la batalla específica X (élite), el número de capas de estado de veneno (Y) que se añaden es igual o mayor a 20"
  },
  Task_11016_Name = {
    Text = "Dosis adictiva"
  },
  Task_11017_Desc = {
    Text = "En la batalla final, acumula un escudo mayor o igual a 1500 en una sola ronda"
  },
  Task_11017_Name = {
    Text = "Defensa Excesiva"
  },
  Task_11018_Desc = {
    Text = "Se han consumido un total de 500 sellos negros"
  },
  Task_11018_Name = {
    Text = "Invocación Negra II"
  },
  Task_11019_Desc = {
    Text = "Poseer 4 despertadores de nivel 30 del mar profundo"
  },
  Task_11019_Name = {
    Text = "Señor del mar profundo III"
  },
  Task_11020_Desc = {
    Text = "Pasar nivel"
  },
  Task_11020_Name = {
    Text = "Completa el nivel"
  },
  Task_11021_Desc = {
    Text = "Poseer 4 despertadores de nivel 50 del mar profundo"
  },
  Task_11021_Name = {
    Text = "Señor del mar profundo V"
  },
  Task_11022_Desc = {
    Text = "Pasar nivel"
  },
  Task_11022_Name = {
    Text = "Completa el nivel"
  },
  Task_11023_Desc = {
    Text = "Posee 4 entidades de nivel 50 de Despertar Carnal"
  },
  Task_11023_Name = {
    Text = "Señor de la carne V"
  },
  Task_11024_Desc = {
    Text = "Se han consumido un total de 250 sellos negros"
  },
  Task_11024_Name = {
    Text = "Invocación negra"
  },
  Task_11025_Desc = {
    Text = "Poseer 4 despertadores de nivel 10 del mar profundo"
  },
  Task_11025_Name = {
    Text = "Señor del mar profundo"
  },
  Task_11026_Desc = {
    Text = "Posee 4 entidades de nivel 60 de Despertar Carnal"
  },
  Task_11026_Name = {
    Text = "Señor de la carne VI"
  },
  Task_11027_Desc = {
    Text = "En la batalla específica X, juega 20 o más cartas en un turno"
  },
  Task_11027_Name = {
    Text = "Maestro de cartas"
  },
  Task_11029_Desc = {
    Text = "Resonancia 10 veces en el evento de investigación \"@1@2\""
  },
  Task_11029_Desc2 = {
    Text = "Resonancia 10 veces en el evento de investigación \"En el Silencio\""
  },
  Task_11029_Name2 = {
    Text = "Eco de dolor IV"
  },
  Task_11030_Desc = {
    Text = "Tener al menos 8 cartas de plegaria durante la superación"
  },
  Task_11030_Name = {
    Text = "Poder del sello"
  },
  Task_11031_Desc = {
    Text = "Pasar nivel"
  },
  Task_11031_Name = {
    Text = "Completa el nivel"
  },
  Task_11032_Desc = {
    Text = "En la batalla específica X, roba 5 o más cartas en un turno"
  },
  Task_11032_Name = {
    Text = "Manos hábiles por casualidad"
  },
  Task_11033_Desc = {
    Text = "Completa el evento de investigación\"En Nombre de la Cera\"en dificultad difícil"
  },
  Task_11033_Name = {
    Text = "Enigma de cera: Difícil"
  },
  Task_11034_Desc = {
    Text = "Rechaza a Dafdell"
  },
  Task_11034_Name = {Text = "Objetivo"},
  Task_11035_Desc = {
    Text = "En la batalla específica X, acumular escudo igual o mayor a 200 (X élite)"
  },
  Task_11035_Name = {
    Text = "Inquebrantable"
  },
  Task_11036_Desc = {
    Text = "Completar el evento de investigación \"Secreto oriental\" dificultad difícil"
  },
  Task_11036_Name = {
    Text = "Niebla oriental·Difícil"
  },
  Task_11038_Desc = {
    Text = "No más de 1 resistencia a la muerte al completar"
  },
  Task_11038_Name = {
    Text = "Sin tiempo para morir"
  },
  Task_11041_Desc = {
    Text = "Gana la batalla final en 8 turnos o menos"
  },
  Task_11041_Name = {
    Text = "Rápido y decisivo"
  },
  Task_11042_Desc = {
    Text = "Buscar a celeste"
  },
  Task_11042_Name = {Text = "Objetivo"},
  Task_11043_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_11043_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_11044_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_11044_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_11045_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_11045_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_11046_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_11046_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_11047_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_11047_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_11048_Desc = {
    Text = "Completar 100 recopilaciones de tabú"
  },
  Task_11048_Name = {
    Text = "Grabador de pactos II"
  },
  Task_11050_Desc = {
    Text = "Pasar nivel"
  },
  Task_11050_Name = {
    Text = "Completa el nivel"
  },
  Task_11052_Desc = {
    Text = "Investiga 240 veces la Residual Orgánica"
  },
  Task_11052_Name = {
    Text = "Ruinas de carne V"
  },
  Task_11053_Desc = {
    Text = "Gana la batalla final en 18 turnos"
  },
  Task_11053_Name = {
    Text = "Gana la batalla final en 18 turnos"
  },
  Task_11054_Desc = {
    Text = "Visita la cabaña de Harriet"
  },
  Task_11054_Name = {Text = "Objetivo"},
  Task_11057_Desc = {
    Text = "Pasar nivel en menos de 40 movimientos"
  },
  Task_11057_Name = {Text = "Estrategia"},
  Task_11058_Desc = {
    Text = "No más de 1 síntoma al completar"
  },
  Task_11058_Name = {
    Text = "Refrescante"
  },
  Task_11059_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_11059_Name = {
    Text = "Rápido y decisivo"
  },
  Task_11060_Desc = {
    Text = "Completar 100 veces Clúster del Caos"
  },
  Task_11060_Name = {
    Text = "Teórico de enjambres II"
  },
  Task_11061_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_11061_Name = {
    Text = "Rápido y decisivo"
  },
  Task_11062_Desc = {
    Text = "Alcanza a Murphy"
  },
  Task_11062_Name = {Text = "Objetivo"},
  Task_11063_Desc = {
    Text = "Encuentra la fuente del sonido"
  },
  Task_11063_Name = {Text = "Objetivo"},
  Task_11064_Desc = {Text = "Gracias"},
  Task_11064_Name = {Text = "Gracias,"},
  Task_11065_Desc = {
    Text = "Rechaza a Harriet"
  },
  Task_11065_Name = {Text = "Objetivo"},
  Task_11066_Desc = {
    Text = "No me olvides"
  },
  Task_11066_Name = {
    Text = "No me olvides"
  },
  Task_11067_Desc = {
    Text = "Gracias a ustedes"
  },
  Task_11067_Name = {
    Text = "Gracias a ustedes"
  },
  Task_11068_Desc = {
    Text = "Gana la batalla final en 15 turnos o menos"
  },
  Task_11068_Name = {
    Text = "Rápido y decisivo"
  },
  Task_11069_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_11069_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_11070_Desc = {
    Text = "Total de rondas completadas en 16 rondas"
  },
  Task_11070_Name = {
    Text = "Total de rondas completadas en 16 rondas"
  },
  Task_11071_Desc = {
    Text = "Completa en 21 turnos"
  },
  Task_11071_Name = {
    Text = "Completa en 21 turnos"
  },
  Task_11072_Desc = {
    Text = "Total de rondas completadas en 11 rondas"
  },
  Task_11072_Name = {
    Text = "Total de rondas completadas en 11 rondas"
  },
  Task_11073_Desc = {
    Text = "Pasar nivel"
  },
  Task_11073_Name = {
    Text = "Completa el nivel"
  },
  Task_11074_Desc = {
    Text = "Pasar nivel"
  },
  Task_11074_Name = {
    Text = "Completa el nivel"
  },
  Task_11075_Desc = {
    Text = "Pasar nivel"
  },
  Task_11075_Name = {
    Text = "Completa el nivel"
  },
  Task_11076_Desc = {
    Text = "Completa en 31 turnos"
  },
  Task_11076_Name = {
    Text = "Completa en 31 turnos"
  },
  Task_11077_Desc = {
    Text = "Poseer 4 despertadores de nivel 50 del caos"
  },
  Task_11077_Name = {
    Text = "Señor del Caos V"
  },
  Task_11078_Desc = {
    Text = "Poseer 4 despertadores de nivel 40 del caos"
  },
  Task_11078_Name = {
    Text = "Señor del Caos IV"
  },
  Task_11079_Desc = {
    Text = "Posee 4 entidades de nivel 10 de Despertar Carnal"
  },
  Task_11079_Name = {
    Text = "Señor de la carne"
  },
  Task_11080_Desc = {
    Text = "Poseer 4 despertadores de nivel 60 del caos"
  },
  Task_11080_Name = {
    Text = "Señor del Caos VI"
  },
  Task_11081_Desc = {
    Text = "Poseer 4 despertadores de nivel 10 del caos"
  },
  Task_11081_Name = {
    Text = "Señor del Caos"
  },
  Task_11082_Desc = {
    Text = "Poseer 4 despertadores de nivel 30 del caos"
  },
  Task_11082_Name = {
    Text = "Señor del Caos III"
  },
  Task_11083_Desc = {
    Text = "Poseer 4 despertadores de nivel 20 del caos"
  },
  Task_11083_Name = {
    Text = "Señor del Caos II"
  },
  Task_11084_Desc = {
    Text = "Activa 4 veces la resistencia a la muerte en una batalla y gana"
  },
  Task_11084_Name = {
    Text = "Lucha hasta la muerte"
  },
  Task_11085_Desc = {
    Text = "Ataca al enemigo 15 veces con tentáculos en un turno y gana la partida"
  },
  Task_11085_Name = {
    Text = "Señor de la disolución"
  },
  Task_11086_Desc = {
    Text = "En el turno transdimensional, activa 5 saltos y gana"
  },
  Task_11086_Name = {
    Text = "Saltador de dimensión"
  },
  Task_11087_Desc = {
    Text = "Devora 5 embriones en un turno y gana"
  },
  Task_11087_Name = {Text = "Hambriento"},
  Task_11088_Desc = {
    Text = "Juega 15 cartas en un turno y gana"
  },
  Task_11088_Name = {Text = "Mi turno"},
  Task_11089_Desc = {
    Text = "Juega 6 cartas de síntomas en un turno y gana"
  },
  Task_11089_Name = {
    Text = "Paciente crítico"
  },
  Task_11090_Desc = {
    Text = "Juega 10 cartas de ataque en un turno y gana"
  },
  Task_11090_Name = {
    Text = "Golpe infinito"
  },
  Task_11091_Desc = {
    Text = "Al ganar la batalla, en tu mano, el montón de descarte y el montón de robar, tendrás un total de 8 cartas o menos"
  },
  Task_11091_Name = {
    Text = "Bolsillos vacíos"
  },
  Task_11092_Desc = {
    Text = "Persecución \"24\""
  },
  Task_11092_Name = {Text = "Objetivo"},
  Task_11094_Desc = {
    Text = "Completar el evento de investigación \"Cuidado con los perros\" dificultad difícil"
  },
  Task_11094_Name = {
    Text = "Ojo más allá de la dimensión·Difícil"
  },
  Task_11095_Desc = {
    Text = "Consume 500000 rosas doradas"
  },
  Task_11095_Name = {Text = "Derrochar"},
  Task_11096_Desc = {
    Text = "Consume 1000000 rosas doradas"
  },
  Task_11096_Name = {
    Text = "Derrochar II"
  },
  Task_11097_Desc = {
    Text = "Al ganar el combate contra el jefe, se obtienen 1200 puntos"
  },
  Task_11097_Name = {
    Text = "Vence a un jefe  <size=20><color=#747474>1200 puntos por victoria</color></size>"
  },
  Task_11098_Desc = {
    Text = "Gana la batalla final en 9 turnos"
  },
  Task_11098_Name = {
    Text = "Gana la batalla final en 9 turnos"
  },
  Task_11099_Desc = {
    Text = "Volver al lado del maestro"
  },
  Task_11099_Name = {Text = "Objetivo"},
  Task_11100_Desc = {
    Text = "Buscar la fuente del sonido"
  },
  Task_11100_Name = {Text = "Objetivo"},
  Task_11101_Desc = {
    Text = "Gana la batalla final en 8 turnos o menos"
  },
  Task_11101_Name = {
    Text = "Rápido y decisivo"
  },
  Task_11102_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_11102_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_11103_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_11103_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_11104_Desc = {
    Text = "Gana la batalla final en 15 turnos o menos"
  },
  Task_11104_Name = {
    Text = "Rápido y decisivo"
  },
  Task_11105_Desc = {
    Text = "Pasar nivel"
  },
  Task_11105_Name = {
    Text = "Completa el nivel"
  },
  Task_11106_Desc = {
    Text = "Posee 4 entidades de nivel 30 de Despertar Carnal"
  },
  Task_11106_Name = {
    Text = "Señor de la carne III"
  },
  Task_11107_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_11107_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_11108_Desc = {
    Text = "Encuentra la estatua de cera \"Primavera\""
  },
  Task_11108_Name = {Text = "Objetivo"},
  Task_11109_Desc = {
    Text = "Atravesar la cubierta"
  },
  Task_11109_Name = {Text = "Objetivo"},
  Task_11111_Desc = {
    Text = "Pasar nivel"
  },
  Task_11111_Name = {
    Text = "Completa el nivel"
  },
  Task_11112_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_11112_Name = {
    Text = "Rápido y decisivo"
  },
  Task_11113_Desc = {
    Text = "Perseguir al Cazador de Cabezas"
  },
  Task_11113_Name = {Text = "Objetivo"},
  Task_11114_Desc = {
    Text = "Gana la batalla final en 8 turnos"
  },
  Task_11114_Name = {
    Text = "Gana la batalla final en 8 turnos"
  },
  Task_11115_Desc = {
    Text = "Completa en 58 turnos"
  },
  Task_11115_Name = {
    Text = "Completa en 58 turnos"
  },
  Task_11116_Desc = {
    Text = "Completar una misión diaria"
  },
  Task_11116_Name = {
    Text = "Desafíos diarios"
  },
  Task_11117_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_11117_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_11118_Desc = {
    Text = "Pasar nivel"
  },
  Task_11118_Name = {
    Text = "Completa el nivel"
  },
  Task_11119_Desc = {
    Text = "Eliminar cuerpos disueltos"
  },
  Task_11119_Name = {Text = "Objetivo"},
  Task_11120_Desc = {
    Text = "Pasar nivel"
  },
  Task_11120_Name = {
    Text = "Completa el nivel"
  },
  Task_11121_Desc = {
    Text = "Subir al bote salvavidas"
  },
  Task_11121_Name = {Text = "Objetivo"},
  Task_11122_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_11122_Name = {
    Text = "Rápido y decisivo"
  },
  Task_11123_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_11123_Name = {
    Text = "Rápido y decisivo"
  },
  Task_11124_Desc = {
    Text = "Pasar nivel"
  },
  Task_11124_Name = {
    Text = "Completa el nivel"
  },
  Task_11125_Desc = {
    Text = "Reclama después de completar todas las misiones del capítulo"
  },
  Task_11125_Name = {
    Text = "Maestría en dominios IV"
  },
  Task_11126_Desc = {
    Text = "Completar 200 veces Refinamiento de Preparados"
  },
  Task_11126_Name = {
    Text = "Maestro de Modulación III"
  },
  Task_11128_Desc = {
    Text = "Pasar sin usar el conocimiento de emergencia"
  },
  Task_11128_Name = {
    Text = "Una vida completada <size=20><color=#747474>Sin usar conocimiento de emergencia</color></size>"
  },
  Task_11129_Desc = {
    Text = "Volver a la recepción y encontrar a Pandia"
  },
  Task_11129_Name = {Text = "Objetivo"},
  Task_11130_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_11130_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_11135_Desc = {
    Text = "Escapar de Miriam"
  },
  Task_11135_Name = {Text = "Objetivo"},
  Task_11136_Desc = {
    Text = "Se han mejorado las habilidades del despertador un total de 6 veces"
  },
  Task_11136_Name = {Text = "Misión 4"},
  Task_11137_Desc = {
    Text = "Completar 1 vez Existencia Trascendental"
  },
  Task_11137_Name = {Text = "Misión 5"},
  Task_11138_Desc = {
    Text = "Realiza 1 síntesis de material en la alquimia"
  },
  Task_11138_Name = {Text = "Misión 1"},
  Task_11139_Desc = {
    Text = "Sube 4 despertados a nivel 30"
  },
  Task_11139_Name = {Text = "Misión 2"},
  Task_11140_Desc = {
    Text = "Superar el dominio del caos fisura IV"
  },
  Task_11140_Name = {Text = "Misión 3"},
  Task_11141_Desc = {
    Text = "Completa en 39 turnos"
  },
  Task_11141_Name = {
    Text = "Completa en 39 turnos"
  },
  Task_11142_Desc = {
    Text = "Completa en 33 turnos"
  },
  Task_11142_Name = {
    Text = "Completa en 33 turnos"
  },
  Task_11143_Desc = {
    Text = "Completa en 54 turnos"
  },
  Task_11143_Name = {
    Text = "Completa en 54 turnos"
  },
  Task_11144_Desc = {
    Text = "Completa en 48 turnos"
  },
  Task_11144_Name = {
    Text = "Completa en 48 turnos"
  },
  Task_11145_Desc = {
    Text = "Total de rondas completadas en 14 rondas"
  },
  Task_11145_Name = {
    Text = "Total de rondas completadas en 14 rondas"
  },
  Task_11146_Desc = {
    Text = "Pasar nivel en menos de 50 movimientos"
  },
  Task_11146_Name = {Text = "Estrategia"},
  Task_11147_Desc = {
    Text = "Completa en 26 turnos"
  },
  Task_11147_Name = {
    Text = "Completa en 26 turnos"
  },
  Task_11148_Desc = {
    Text = "Completa en 20 turnos"
  },
  Task_11148_Name = {
    Text = "Completa en 20 turnos"
  },
  Task_11149_Desc = {
    Text = "Pasar nivel"
  },
  Task_11149_Name = {
    Text = "Completa el nivel"
  },
  Task_11150_Desc = {
    Text = "Completa en 66 turnos"
  },
  Task_11150_Name = {
    Text = "Completa en 66 turnos"
  },
  Task_11151_Desc = {
    Text = "Completa en 60 turnos"
  },
  Task_11151_Name = {
    Text = "Completa en 60 turnos"
  },
  Task_11152_Desc = {
    Text = "Completa todas las misiones de la fase para recibir la recompensa"
  },
  Task_11152_Name = {Text = "Sexta fase"},
  Task_11153_Desc = {
    Text = "Reclama después de completar todas las misiones del capítulo"
  },
  Task_11153_Name = {
    Text = "Maestría en dominios I"
  },
  Task_11154_Desc = {
    Text = "Pasar nivel"
  },
  Task_11154_Name = {
    Text = "Completa el nivel"
  },
  Task_11155_Desc = {
    Text = "No más de 3 síntomas al completar"
  },
  Task_11155_Name = {
    Text = "Refrescante"
  },
  Task_11156_Desc = {
    Text = "Pasar Capítulo Olvidado, capítulo 1 «Secretos del Este»"
  },
  Task_11157_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_11157_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_116471_Desc = {
    Text = "Usa un Despertado del Reino Aequor para ganar 2 veces en \"Sangre amarga de fusión\""
  },
  Task_116472_Desc = {
    Text = "Pasar cualquier dificultad de \"Levantamiento del viento\""
  },
  Task_116473_Desc = {
    Text = "Sangre amarga de fusión·Superar"
  },
  Task_116474_Desc = {
    Text = "Pasar \"Alas gemelas\" en dificultad locura"
  },
  Task_116475_Desc = {
    Text = "Pasar cualquier dificultad de \"Cuento de hadas de aventura\""
  },
  Task_116476_Desc = {
    Text = "Pasar \"Mundo de Sueños Extraños: Más allá del horizonte·bajo\""
  },
  Task_116477_Desc = {
    Text = "Usa un Despertado Ultra Reino para ganar 1 vez en \"Sangre amarga de fusión\""
  },
  Task_116478_Desc = {
    Text = "Pasar cualquier dificultad de \"Veneno del olvido\""
  },
  Task_116479_Desc = {
    Text = "Pasar cualquier dificultad de \"Era de la inocencia\""
  },
  Task_116480_Desc = {
    Text = "Usa un Cuerpo Despertado del Reino del Caos para ganar 2 veces en \"Sangre amarga de fusión\""
  },
  Task_116481_Desc = {
    Text = "Completar todos los logros de \"Sangre amarga de fusión·Superar\""
  },
  Task_116482_Desc = {
    Text = "Pasar \"Era de la inocencia\" en dificultad locura"
  },
  Task_116483_Desc = {
    Text = "Pasar cualquier dificultad de \"Despertar silencioso\""
  },
  Task_116484_Desc = {
    Text = "Pasar cualquier dificultad de \"Libro de cuentas antiguo\""
  },
  Task_116485_Desc = {
    Text = "Pasar cualquier dificultad de \"Libro de cuentas antiguo\""
  },
  Task_116486_Desc = {
    Text = "Sangre amarga de fusión·Locura"
  },
  Task_116487_Desc = {
    Text = "Usa un Despertado del Reino Aequor para ganar 1 vez en \"Sangre amarga de fusión\""
  },
  Task_116488_Desc = {
    Text = "Sangre amarga de fusión·Reino"
  },
  Task_116489_Desc = {
    Text = "Pasar cualquier dificultad de \"Alas gemelas\""
  },
  Task_116490_Desc = {
    Text = "Pasar cualquier dificultad de \"Veneno del olvido\""
  },
  Task_116491_Desc = {
    Text = "Pasar \"Cuento de hadas de aventura\" en dificultad locura"
  },
  Task_116492_Desc = {
    Text = "Pasar \"Libro de cuentas antiguo\" en dificultad locura"
  },
  Task_116493_Desc = {
    Text = "Pasar cualquier dificultad de \"Levantamiento del viento\""
  },
  Task_116494_Desc = {
    Text = "Pasar \"Despertar silencioso\" en dificultad locura"
  },
  Task_116495_Desc = {
    Text = "Pasar cualquier dificultad de \"Cuento de hadas de aventura\""
  },
  Task_116496_Desc = {
    Text = "Pasar cualquier dificultad de \"Era de la inocencia\""
  },
  Task_116497_Desc = {
    Text = "Pasar \"Veneno del olvido\" en dificultad locura"
  },
  Task_116498_Desc = {
    Text = "Usa un Despertado de Carne y sangre para ganar 2 veces en \"Sangre amarga de fusión\""
  },
  Task_116499_Desc = {
    Text = "Pasar \"Levantamiento del viento\" en dificultad locura"
  },
  Task_116500_Desc = {
    Text = "Usa un Despertado de Carne y sangre para ganar 1 vez en \"Sangre amarga de fusión\""
  },
  Task_116501_Desc = {
    Text = "Pasar cualquier dificultad de \"Alas gemelas\""
  },
  Task_116502_Desc = {
    Text = "Pasar cualquier dificultad de \"Despertar silencioso\""
  },
  Task_116503_Desc = {
    Text = "Usa un Despertado Ultra Reino para ganar 2 veces en \"Sangre amarga de fusión\""
  },
  Task_116504_Desc = {
    Text = "Usa un Cuerpo Despertado del Reino del Caos para ganar 1 vez en \"Sangre amarga de fusión\""
  },
  Task_116767_Desc = {
    Text = "Pasar 1 vez el nivel de prueba de Pólux"
  },
  Task_116768_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_116769_Desc = {
    Text = "Pasar 1 vez por Existencia Trascendental"
  },
  Task_116770_Desc = {
    Text = "Pasar 1 vez por Existencia Trascendental"
  },
  Task_116771_Desc = {
    Text = "Completar 20 envíos"
  },
  Task_116772_Desc = {
    Text = "Completar 2 pruebas semanales"
  },
  Task_116773_Desc = {
    Text = "Completar 20 asignaciones"
  },
  Task_116774_Desc = {
    Text = "Completar 20 envíos"
  },
  Task_116775_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_116776_Desc = {
    Text = "Completar 20 asignaciones"
  },
  Task_116777_Desc = {
    Text = "Consumir 1500 puntos de Morfina"
  },
  Task_116778_Desc = {
    Text = "Consumir 1500 puntos de Morfina"
  },
  Task_116779_Desc = {
    Text = "Despertar 30 veces"
  },
  Task_116780_Desc = {
    Text = "Completar 2 pruebas semanales"
  },
  Task_116781_Desc = {
    Text = "Despertar 30 veces"
  },
  Task_116782_Desc = {
    Text = "Pasar 1 vez el nivel de prueba de Pollux"
  },
  Task_116793_Desc = {
    Text = "Logra 3 victorias en esta temporada"
  },
  Task_116793_Name = {
    Text = "3 victorias"
  },
  Task_116794_Desc = {
    Text = "Logra 1 victoria en esta temporada"
  },
  Task_116794_Name = {Text = "1 victoria"},
  Task_116795_Desc = {
    Text = "Logra 6 victorias en esta temporada"
  },
  Task_116795_Name = {
    Text = "6 victorias"
  },
  Task_116796_Desc = {
    Text = "Logra 10 victorias en esta temporada"
  },
  Task_116796_Name = {
    Text = "10 victorias"
  },
  Task_116809_Desc = {
    Text = "Completar Mundo de Sueños Extraños\"Adiós, Nunca Jamás\""
  },
  Task_116809_Name = {
    Text = "Resonancia de un sueño hermoso"
  },
  Task_116810_Desc = {
    Text = "Completar Mundo de Sueños Extraños\"Adiós, Nunca Jamás\" dificultad difícil"
  },
  Task_116810_Name = {
    Text = "Resonancia de un sueño hermoso·Dificultad"
  },
  Task_116820_Name = {
    Text = "Derrota al BOSS 3 N veces"
  },
  Task_116821_Name = {
    Text = "Derrota al BOSS 6 N veces"
  },
  Task_116822_Name = {
    Text = "Matar a todos los BOSS"
  },
  Task_116823_Name = {
    Text = "Derrota al BOSS 5 N veces"
  },
  Task_116824_Name = {
    Text = "Derrota al BOSS 1 N veces"
  },
  Task_116825_Name = {
    Text = "Derrota al BOSS 4 N veces"
  },
  Task_116826_Name = {
    Text = "Derrota al BOSS 7 N veces"
  },
  Task_116827_Name = {
    Text = "Derrota al BOSS 2 N veces"
  },
  Task_116884_Desc = {
    Text = "Inicio de sesión acumulado 11 días"
  },
  Task_116885_Desc = {
    Text = "Inicio de sesión acumulado 13 días"
  },
  Task_116886_Desc = {
    Text = "Inicio de sesión acumulado 7 días"
  },
  Task_116887_Desc = {
    Text = "Inicio de sesión acumulado 9 días"
  },
  Task_116888_Desc = {
    Text = "Inicio de sesión acumulado 10 días"
  },
  Task_116890_Desc = {
    Text = "Inicio de sesión acumulado 8 días"
  },
  Task_116891_Desc = {
    Text = "Inicio de sesión acumulado 16 días"
  },
  Task_116892_Desc = {
    Text = "Inicio de sesión acumulado 15 días"
  },
  Task_116894_Desc = {
    Text = "Inicio de sesión acumulado 4 días"
  },
  Task_116895_Desc = {
    Text = "Inicio de sesión acumulado 5 días"
  },
  Task_116896_Desc = {
    Text = "Inicio de sesión acumulado 3 días"
  },
  Task_116897_Desc = {
    Text = "Inicio de sesión acumulado 6 días"
  },
  Task_116899_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_116900_Desc = {
    Text = "Inicio de sesión acumulado 14 días"
  },
  Task_116901_Desc = {
    Text = "Inicio de sesión acumulado 2 días"
  },
  Task_116903_Desc = {
    Text = "Inicio de sesión acumulado 12 días"
  },
  Task_117156_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 1 vez en \"Ciudad en el lago\""
  },
  Task_117157_Desc = {
    Text = "Usa un Despertado de Carne y sangre para ganar 1 vez en \"Ciudad en el lago\""
  },
  Task_117158_Desc = {
    Text = "Usa un Despertado Ultra Reino para ganar 1 vez en \"Ciudad en el lago\""
  },
  Task_117159_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 1 vez en \"Ciudad en el lago\""
  },
  Task_117304_Desc = {
    Text = "Logra 1 victoria en esta temporada"
  },
  Task_117304_Name = {Text = "1 victoria"},
  Task_117305_Desc = {
    Text = "Logra 6 victorias en esta temporada"
  },
  Task_117305_Name = {
    Text = "6 victorias"
  },
  Task_117306_Desc = {
    Text = "Logra 3 victorias en esta temporada"
  },
  Task_117306_Name = {
    Text = "3 victorias"
  },
  Task_117307_Desc = {
    Text = "Logra 10 victorias en esta temporada"
  },
  Task_117307_Name = {
    Text = "10 victorias"
  },
  Task_117487_Desc = {
    Text = "Completar Mundo de Sueños Extraños\"Adiós, Nunca Jamás\"dificultad difícil"
  },
  Task_117487_Name = {
    Text = "Nunca rendirse · Dificultad"
  },
  Task_117488_Desc = {
    Text = "Completar Mundo de Sueños Extraños\"Adiós Nunca Jamás\""
  },
  Task_117488_Name = {
    Text = "Nunca rendirse"
  },
  Task_117489_Desc = {
    Text = "Completar \"Mundo de Sueños Extraños: Más allá del horizonte · bajo\""
  },
  Task_117489_Name = {
    Text = "Sobre el cielo azul"
  },
  Task_118481_Desc = {
    Text = "Llévate a Murphy"
  },
  Task_118481_Name = {Text = "Objetivo"},
  Task_118482_Desc = {
    Text = "Irromper en el ritual para rescatar a Murphy"
  },
  Task_118482_Name = {Text = "Objetivo"},
  Task_118483_Desc = {
    Text = "Reingresar al paraíso"
  },
  Task_118483_Name = {Text = "Objetivo"},
  Task_118484_Desc = {
    Text = "Descubriendo el velo del sueño"
  },
  Task_118484_Name = {Text = "Objetivo"},
  Task_118485_Desc = {
    Text = "Observar la ceremonia de navegación"
  },
  Task_118485_Name = {Text = "Objetivo"},
  Task_118486_Desc = {
    Text = "¡Enfrenta las plumas volantes"
  },
  Task_118486_Name = {Text = "Objetivo"},
  Task_118487_Desc = {
    Text = "Repeler al marinero que persigue"
  },
  Task_118487_Name = {Text = "Objetivo"},
  Task_118488_Desc = {
    Text = "Llegar al final del camino"
  },
  Task_118488_Name = {Text = "Objetivo"},
  Task_118489_Desc = {
    Text = "Eliminar\"yo\""
  },
  Task_118489_Name = {Text = "Objetivo"},
  Task_118490_Desc = {
    Text = "Rescatar a Murphy en medio del caos"
  },
  Task_118490_Name = {Text = "Objetivo"},
  Task_118787_Desc = {
    Text = "Canto del Feto Sagrado"
  },
  Task_118791_Desc = {
    Text = "Cadena de oscuridad"
  },
  Task_118796_Desc = {
    Text = "Restos del mar de arena"
  },
  Task_118799_Desc = {
    Text = "Barco de las Aguas Oscuras"
  },
  Task_118809_Desc = {
    Text = "Pared de Arena Desértica"
  },
  Task_118821_Desc = {
    Text = "El secreto de las figuras de cera"
  },
  Task_118826_Desc = {
    Text = "Residuo turbio"
  },
  Task_118835_Desc = {
    Text = "Residuo de las Abejas"
  },
  Task_118837_Desc = {
    Text = "Museo de Cera Enloquecido"
  },
  Task_118842_Desc = {
    Text = "Búsqueda de cupones de oro"
  },
  Task_118845_Desc = {
    Text = "Mar de la Tormenta Exterior"
  },
  Task_118852_Desc = {
    Text = "Residuo orgánico"
  },
  Task_118856_Desc = {
    Text = "Ciudad Anómala"
  },
  Task_118860_Desc = {
    Text = "Lágrimas de muñeca"
  },
  Task_118871_Desc = {
    Text = "Garganta de Schwarzschild"
  },
  Task_118873_Desc = {
    Text = "Nido de gusanos"
  },
  Task_118877_Desc = {
    Text = "Preparación y afilado"
  },
  Task_118879_Desc = {
    Text = "Cluster caótico"
  },
  Task_118881_Desc = {
    Text = "Fisura primordial"
  },
  Task_118892_Desc = {
    Text = "Grieta piadosa"
  },
  Task_118907_Desc = {
    Text = "Ruinas de Ponape"
  },
  Task_118913_Desc = {
    Text = "Sombra más allá de los límites"
  },
  Task_118915_Desc = {
    Text = "Marea del Pozo Negro"
  },
  Task_118917_Desc = {
    Text = "Residuo dimensional"
  },
  Task_118918_Desc = {
    Text = "Montañas del Desorden"
  },
  Task_118922_Desc = {
    Text = "Ciudad de la Niebla Extraña"
  },
  Task_118979_Desc = {
    Text = "Oponente en ajedrez·Selección de rueda"
  },
  Task_118980_Desc = {
    Text = "Gana 20 partidas sin usar el Despertador \"<color=#ae6abb>Luminis</color>\""
  },
  Task_118981_Desc = {
    Text = "En la batalla, haz clic en el avatar para enviar la expresión \"Hola\" o \"Hi\" a 3 oponentes."
  },
  Task_118982_Desc = {
    Text = "Alcanzó 500 puntos en el modo de pregrupo"
  },
  Task_118983_Desc = {
    Text = "Gana 20 partidas sin utilizar el Despertado \"<color=#76bf9d>bendición</color>\""
  },
  Task_118984_Desc = {
    Text = "Se alcanzaron 1000 puntos en el modo de selección de rueda"
  },
  Task_118985_Desc = {
    Text = "Alcanza 2500 puntos en el modo de selección de rueda"
  },
  Task_118986_Desc = {
    Text = "Completar todos los logros de \"Iluminación de Fase\""
  },
  Task_118987_Desc = {
    Text = "Gana 20 partidas sin usar el Despertado \"<color=#6a97c2>Guardián</color>\""
  },
  Task_118988_Desc = {
    Text = "Iluminación de fase"
  },
  Task_118989_Desc = {
    Text = "Llevar 16 expresiones para participar en la batalla de traphase en una única instancia de \"Expresión de combate\""
  },
  Task_118990_Desc = {
    Text = "Replicar la formación del oponente después de la batalla de Fase de Duelo"
  },
  Task_118991_Desc = {
    Text = "Participa 1 vez en el \"Modo de selección de rueda\""
  },
  Task_118992_Desc = {
    Text = "En el modo de pregrupo se alcanzaron 2000 puntos"
  },
  Task_118993_Desc = {
    Text = "Se alcanzaron 2000 puntos en el modo de selección de rueda"
  },
  Task_118994_Desc = {
    Text = "Se alcanzaron 500 puntos en el modo de selección de rueda"
  },
  Task_118995_Desc = {
    Text = "Después de terminar la batalla en la Fase de Duelo, jugar otra partida con el oponente."
  },
  Task_118996_Desc = {
    Text = "En el modo de pregrupo se alcanzaron 1000 puntos"
  },
  Task_118997_Desc = {
    Text = "Gana 20 partidas sin utilizar el Despertador \"<color=#c26669>combate</color>\""
  },
  Task_118998_Desc = {
    Text = "Como comentarios de cartas dentro de \"Colección\" me gusta"
  },
  Task_118999_Desc = {
    Text = "Prueba del Despertado en la colección y derrota a 1 gato negro familiar."
  },
  Task_119000_Desc = {
    Text = "En el modo de pregrupo se alcanzaron 3000 puntos"
  },
  Task_119001_Desc = {
    Text = "Participar 1 vez en el \"Modo de pregrupo\""
  },
  Task_119002_Desc = {
    Text = "Alcanzar 1500 puntos en el modo de pregrupo"
  },
  Task_119003_Desc = {
    Text = "Se alcanzaron 3000 puntos en el modo de selección de rueda"
  },
  Task_119004_Desc = {
    Text = "Se alcanzaron 1500 puntos en el modo de selección de rueda"
  },
  Task_119005_Desc = {
    Text = "Oponente·Pregrupo"
  },
  Task_119006_Desc = {
    Text = "Ve la repetición de la fase de duelo en los \"Registros de batalla\" del \"Archivo del Guardián\""
  },
  Task_119007_Desc = {
    Text = "Participar 1 vez en la\"Batalla de contraseñas\""
  },
  Task_119008_Desc = {
    Text = "Alcanzó 2500 puntos en el modo de pregrupo"
  },
  Task_119009_Desc = {
    Text = "Gana 20 partidas sin utilizar el Despertador \"<color=#c3aa64>Estrella Infausta</color>\""
  },
  Task_119010_Desc = {
    Text = "Inspiración de fenómenos"
  },
  Task_119193_Desc = {
    Text = "Se han extraído un total de 68000 líquido de origen"
  },
  Task_119201_Desc = {
    Text = "Se han extraído un total de 54000 líquido de origen"
  },
  Task_119212_Desc = {
    Text = "Se han extraído un total de 42000 líquido de origen"
  },
  Task_119216_Desc = {
    Text = "Se han extraído un total de 48000 líquido de origen"
  },
  Task_119217_Desc = {
    Text = "Se han extraído un total de 36000 líquido de origen"
  },
  Task_119695_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_119696_Desc = {
    Text = "Pasar el Capítulo Olvidado 4 \"En el Silencio\""
  },
  Task_119697_Desc = {
    Text = "Completa el Capítulo 4 del Cápítulo de las Estrellas\"Paraíso\""
  },
  Task_119698_Desc = {
    Text = "Uso acumulado de 200 veces la Posse"
  },
  Task_119699_Desc = {
    Text = "Pasar Capítulo 7\"Río del Deseo\"del Capítulo Olvidado"
  },
  Task_120441_Desc = {
    Text = "Completar el capítulo 7 de \"Operación de investigación\""
  },
  Task_120500_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_120501_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_120502_Desc = {
    Text = "Resuena 2 veces en el evento de investigación \"@1@2\""
  },
  Task_120502_Desc2 = {
    Text = "Resonancia 2 veces en el evento de investigación \"Paraíso\""
  },
  Task_120502_Name2 = {
    Text = "Eco ilusorio"
  },
  Task_120503_Desc = {
    Text = "Completa el evento de investigación\"@1@2\""
  },
  Task_120503_Desc2 = {
    Text = "Completa el evento de investigación\"Paraíso\""
  },
  Task_120503_Name2 = {
    Text = "Colapso del paraíso"
  },
  Task_120504_Desc = {
    Text = "Pasar el Capítulo 4-6 del Capítulo de las Estrellas"
  },
  Task_120505_Desc = {
    Text = "Completa el evento de investigación\"Paraíso\"en dificultad difícil"
  },
  Task_120505_Name = {
    Text = "Colapso del paraíso · Difícil"
  },
  Task_120506_Desc = {
    Text = "Resonancia 6 veces en el evento de investigación \"@1@2\""
  },
  Task_120506_Desc2 = {
    Text = "Resonancia 6 veces en el evento de investigación \"Paraíso\""
  },
  Task_120506_Name2 = {
    Text = "Eco ilusorio III"
  },
  Task_120507_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_120508_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_120509_Desc = {
    Text = "Pasar el Capítulo 4 del Capítulo de las Estrellas \"Paraíso\" en dificultad"
  },
  Task_120510_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_120511_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_120512_Desc = {
    Text = "Pasar el Capítulo 4-6 del Capítulo de las Estrellas"
  },
  Task_120514_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_120515_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_120516_Desc = {
    Text = "Pasar el Capítulo 4-5 del Capítulo de las Estrellas en dificultad"
  },
  Task_120517_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_120518_Desc = {
    Text = "Pasar el Capítulo 4-5 del Capítulo de las Estrellas en dificultad"
  },
  Task_120519_Desc = {
    Text = "Pasar el Capítulo 4 del Capítulo de las Estrellas \"Paraíso.\""
  },
  Task_120520_Desc = {
    Text = "Resonancia 7 veces en el evento de investigación \"@1@2\""
  },
  Task_120520_Desc2 = {
    Text = "Resonancia 7 veces en el evento de investigación\"Paraíso\""
  },
  Task_120520_Name2 = {
    Text = "Eco ilusorio IV"
  },
  Task_120521_Desc = {
    Text = "Pasar el Capítulo 4 del Capítulo de las Estrellas \"Paraíso\" en dificultad"
  },
  Task_120522_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_120523_Desc = {
    Text = "Resonancia 4 veces en el evento de investigación \"@1@2\""
  },
  Task_120523_Desc2 = {
    Text = "Resonancia 4 veces en el evento de investigación \"Paraíso\""
  },
  Task_120523_Name2 = {
    Text = "Eco ilusorio II"
  },
  Task_120524_Desc = {
    Text = "Pasar el Capítulo 4 del Capítulo de las Estrellas \"Paraíso.\""
  },
  Task_120535_Desc = {
    Text = "Pasar el Capítulo Olvidado 4 \"En el Silencio\""
  },
  Task_120536_Desc = {
    Text = "Pasar Capítulo 7\"Río del Deseo\"del Capítulo Olvidado"
  },
  Task_120537_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_120538_Desc = {
    Text = "Completa el Capítulo 4 del Cápítulo de las Estrellas\"Paraíso\""
  },
  Task_120549_Desc = {
    Text = "Lucha hasta los últimos 100 combates en Fase de Duelo sin rendirte"
  },
  Task_120850_Desc = {
    Text = "Usa solo un Despertado de Carne y sangre para pasar 1 vez en \"Inmersión fantasmal\""
  },
  Task_120851_Desc = {
    Text = "Usa el Despertado del Reino del Caos y el Despertado Ultra para pasar 1 vez en \"Inmersión fantasmal\""
  },
  Task_120852_Desc = {
    Text = "Usa solo el Cuerpo Despertado del Reino del Caos para pasar 1 vez\"Inmersión fantasmal\""
  },
  Task_120855_Desc = {
    Text = "\"Inmersión Fantasmal\"la puntuación más alta alcanza 1000"
  },
  Task_120856_Desc = {
    Text = "Usa un Despertado del Caos y un Despertado de Carne y sangre para pasar 1 vez\"Inmersión fantasmal\""
  },
  Task_120857_Desc = {
    Text = "Usa solo el Cuerpo de despertar del caos para completar 5 veces la \"Inmersión fantasmal\" en dificultad VI o superior."
  },
  Task_120862_Desc = {
    Text = "Solo utiliza Cuerpo Despierto de Carne y Sangre para completar 5 veces la Inmersión fantasmal de dificultad VI o superior."
  },
  Task_120863_Desc = {
    Text = "Usar Caos y Cuerpo de despertar en las profundidades para completar 5 veces la\"Inmersión fantasmal\"de dificultad VI o superior"
  },
  Task_120864_Desc = {
    Text = "Usar Caos y Cuerpo de Despertar Hiperdimensional para completar 5 inmersiones fantasmal de dificultad VI o superior."
  },
  Task_120865_Desc = {
    Text = "Usa un despertador del Reino Aequor y del Reino Ultra para pasar 1 vez en \"Inmersión fantasmal\""
  },
  Task_120867_Desc = {
    Text = "Usar Aequor y Cuerpo Despierto de Carne y Sangre para completar 5 veces la Inmersión fantasmal de dificultad VI o superior"
  },
  Task_120868_Desc = {
    Text = "Bajo la pesadilla"
  },
  Task_120869_Desc = {
    Text = "Completa 5 veces la\"Inmersión fantasmal\"de dificultad VI o superior solo usando el Cuerpo de Despertar Hiperdimensional."
  },
  Task_120870_Desc = {
    Text = "Usar Caos y Cuerpo Despierto de Carne y Sangre para completar 5 veces la\"Inmersión fantasmal\"de dificultad VI o superior"
  },
  Task_120871_Desc = {
    Text = "\"Inmersión fantasmal\"la puntuación más alta alcanza 7000"
  },
  Task_120872_Desc = {
    Text = "Usa solo el Despertado del Reino Aequor para pasar 1 vez en \"Inmersión fantasmal\""
  },
  Task_120873_Desc = {
    Text = "Usa solo el Cuerpo de despertar en las profundidades para completar 5 veces la \"Inmersión fantasmal\" de dificultad VI o superior."
  },
  Task_120876_Desc = {
    Text = "Crucero por el Reino del Mar"
  },
  Task_120878_Desc = {
    Text = "\"Inmersión fantasmal\"la puntuación más alta alcanza 6000"
  },
  Task_120879_Desc = {
    Text = "Usar Aequor y Cuerpo de Despertar Hiperdimensional para completar 5 veces la Inmersión fantasmal de dificultad VI o superior."
  },
  Task_120880_Desc = {
    Text = "Ver 1 vez la repetición en la sección de \"Ranking\" de \"Inmersión fantasmal\""
  },
  Task_120882_Desc = {
    Text = "Usa solo el Despertado del Ultra Reino para pasar 1 vez \"Inmersión fantasmal\""
  },
  Task_120883_Desc = {
    Text = "Usa el Despertado del Reino del Caos y el Despertado del Reino Aequor para pasar 1 vez en \"Inmersión fantasmal\""
  },
  Task_120884_Desc = {
    Text = "Completar 5 inmersiones fantasmal de dificultad VI o superior utilizando carne y sangre y cuerpo de despertar hiperdimensional"
  },
  Task_120885_Desc = {
    Text = "Entrada en el mar de sueños"
  },
  Task_120889_Desc = {
    Text = "\"Inmersión Fantasmal\"la puntuación más alta alcanza 5000"
  },
  Task_120890_Desc = {
    Text = "Pasar 1 vez\"Inmersión fantasmal\""
  },
  Task_120891_Desc = {
    Text = "Copiar 1 vez la formación en la\"clasificación\"de\"Inmersión fantasmal\""
  },
  Task_120892_Desc = {
    Text = "\"Inmersión fantasmal\"el récord máximo alcanza 2000"
  },
  Task_120894_Desc = {
    Text = "\"Inmersión fantasmal\"la puntuación más alta alcanza 4000"
  },
  Task_120895_Desc = {
    Text = "\"Inmersión fantasmal\"la puntuación más alta alcanza 3000"
  },
  Task_120966_Desc = {
    Text = "Logra 3 victorias en esta temporada"
  },
  Task_120966_Name = {
    Text = "3 victorias"
  },
  Task_120967_Desc = {
    Text = "Logra 6 victorias en esta temporada"
  },
  Task_120967_Name = {
    Text = "6 victorias"
  },
  Task_120968_Desc = {
    Text = "Logra 10 victorias en esta temporada"
  },
  Task_120968_Name = {
    Text = "10 victorias"
  },
  Task_120969_Desc = {
    Text = "Logra 1 victoria en esta temporada"
  },
  Task_120969_Name = {Text = "1 victoria"},
  Task_120994_Desc = {
    Text = "Eliminar todos los clones de\"Repetir el combate primordial·Obertura disonante\""
  },
  Task_120994_Name = {
    Text = "Matar BOSS1"
  },
  Task_120995_Desc = {
    Text = "Eliminar todos los clones de\"Repetir el combate primordial·Armonía Invertida\""
  },
  Task_120995_Name = {
    Text = "Matar BOSS4"
  },
  Task_120996_Name = {
    Text = "Evento de BOSS mundial finalizado"
  },
  Task_120997_Desc = {
    Text = "Eliminar todos los clones de\"Repetir el combate primordial·Sueño eterno\""
  },
  Task_120997_Name = {
    Text = "Mata a jefe 7"
  },
  Task_120998_Desc = {
    Text = "Eliminar todos los clones de\"Repetir el combate primordial·Ritmo de silencio mortal\""
  },
  Task_120998_Name = {
    Text = "Matar BOSS3"
  },
  Task_120999_Desc = {
    Text = "Eliminar todas las proyecciones de\"Repetir el combate primordial·Sonido de Herejía\""
  },
  Task_120999_Name = {
    Text = "Matar BOSS5"
  },
  Task_121000_Desc = {
    Text = "Elimina todos los clones de\"Repetir el combate primordial·Capítulo final de locura\""
  },
  Task_121000_Name = {
    Text = "Mata a jefe 6"
  },
  Task_121001_Desc = {
    Text = "Eliminar todos los clones de \"Repetir el combate primordial·Preludio desordenado\""
  },
  Task_121001_Name = {
    Text = "Matar BOSS2"
  },
  Task_121033_Desc = {
    Text = "Despertar acumulado 30 veces"
  },
  Task_121035_Desc = {
    Text = "Completar 20 envíos"
  },
  Task_121040_Desc = {
    Text = "Completar 20 asignaciones"
  },
  Task_121041_Desc = {
    Text = "Completar 20 envíos"
  },
  Task_121042_Desc = {
    Text = "Consumir 1500 puntos de Morfina"
  },
  Task_121044_Desc = {
    Text = "Pasar 1 vez por Existencia Trascendental"
  },
  Task_121045_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_121046_Desc = {
    Text = "Pasar 1 vez el nivel de prueba de Mouchette"
  },
  Task_121047_Desc = {
    Text = "Despertar acumulado 30 veces"
  },
  Task_121050_Desc = {
    Text = "Consumir 1500 puntos de Morfina"
  },
  Task_121051_Desc = {
    Text = "Completar 2 pruebas semanales"
  },
  Task_121053_Desc = {
    Text = "Completar 2 pruebas semanales"
  },
  Task_121054_Desc = {
    Text = "Completar 20 asignaciones"
  },
  Task_121058_Desc = {
    Text = "Pasar 1 vez por Existencia Trascendental"
  },
  Task_121061_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_121062_Desc = {
    Text = "Pasar 1 vez el nivel de prueba de Mouchette"
  },
  Task_121206_Desc = {
    Text = "Se han extraído un total de 76000 líquido de origen"
  },
  Task_121207_Desc = {
    Text = "Se han extraído un total de 84000 líquido de origen"
  },
  Task_121208_Desc = {
    Text = "Se han extraído un total de 92000 líquido de origen"
  },
  Task_121233_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"Agarre devoto IV\""
  },
  Task_121234_Desc = {
    Text = "Obtén una calificación de tres estrellas en\"Secreto de la figura de cera II\""
  },
  Task_121235_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"Resonancia orgánica III\""
  },
  Task_121236_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"Lágrimas de muñeca V\""
  },
  Task_121237_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"Secreto de la figura de cera III\""
  },
  Task_121238_Desc = {
    Text = "Obtener una calificación de tres estrellas en \"Búsqueda de cupones de oro I\""
  },
  Task_121239_Desc = {
    Text = "Logra una calificación de tres estrellas en\"Sombra del exterior IV\""
  },
  Task_121240_Desc = {
    Text = "Logra una calificación de tres estrellas en\"Enjambre del Caos IV\""
  },
  Task_121241_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"Canto del Feto Sagrado II\""
  },
  Task_121242_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"Barco del mar oscuro III\""
  },
  Task_121243_Desc = {
    Text = "Alcanza una calificación de tres estrellas en\"Cadena de oscuridad III\""
  },
  Task_121244_Desc = {
    Text = "Gana una calificación de tres estrellas en\"Residuo de las Abejas V\""
  },
  Task_121245_Desc = {
    Text = "Obtener una calificación de tres estrellas en\"Residuo dimensional I\""
  },
  Task_121246_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"Montañas del Caos II\""
  },
  Task_121247_Desc = {
    Text = "Alcanza una calificación de tres estrellas en\"Ciudad de la Niebla Extraña II\""
  },
  Task_121248_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"Ruinas de Ponape Ⅱ\""
  },
  Task_121249_Desc = {
    Text = "Obtén una calificación de tres estrellas en\"Resonancia orgánica II\""
  },
  Task_121250_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"Montañas del Desorden I\""
  },
  Task_121251_Desc = {
    Text = "Obtén una calificación de tres estrellas en\"Residuo Dimensional II\""
  },
  Task_121252_Desc = {
    Text = "Logra una calificación de tres estrellas en\"Residuo Turbio Ⅳ\""
  },
  Task_121253_Desc = {
    Text = "Alcanza una calificación de tres estrellas en\"Museo de cera maníaco II\""
  },
  Task_121254_Desc = {
    Text = "Gana una calificación de tres estrellas en\"Agarre devoto I\""
  },
  Task_121255_Desc = {
    Text = "Obtener una calificación de tres estrellas en el \"Enjambre del Caos I\""
  },
  Task_121256_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"El secreto de las figuras de cera IV\""
  },
  Task_121257_Desc = {
    Text = "Consigue una calificación de tres estrellas en \"La madriguera de gusanos I\""
  },
  Task_121258_Desc = {
    Text = "Gana una calificación de tres estrellas en\"Muro de Arena I\""
  },
  Task_121259_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"Lágrimas de muñeca II\""
  },
  Task_121260_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"Grieta piadosa Ⅲ\""
  },
  Task_121261_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"Sombra del exterior III\""
  },
  Task_121262_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"Restos del mar de arena Ⅲ\""
  },
  Task_121263_Desc = {
    Text = "Alcanza una calificación de tres estrellas en\"Enjambre del Caos II\""
  },
  Task_121264_Desc = {
    Text = "Obtén una calificación de tres estrellas en\"Ciudad Anómala I\""
  },
  Task_121265_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"Eco del Abismo I\""
  },
  Task_121266_Desc = {
    Text = "Gana una calificación de tres estrellas en\"Restos del mar de arena I\""
  },
  Task_121267_Desc = {
    Text = "Alcanza una calificación de tres estrellas en\"Museo de Cera Enloquecido Ⅲ\""
  },
  Task_121268_Desc = {
    Text = "Gana una calificación de tres estrellas en\"Eco del Abismo Ⅳ\""
  },
  Task_121269_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"Garganta de Schwarz IV\""
  },
  Task_121270_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"Residuo dimensional Ⅲ\""
  },
  Task_121271_Desc = {
    Text = "Consigue una calificación de tres estrellas en \"Búsqueda de cupones dorados IV\""
  },
  Task_121272_Desc = {
    Text = "Gana una calificación de tres estrellas en\"Eco del Abismo III\""
  },
  Task_121273_Desc = {
    Text = "Obtener una calificación de tres estrellas en\"Refinar pociones I\""
  },
  Task_121274_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"Secreto de la figura de cera V\""
  },
  Task_121275_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"Restos del mar de arena II\""
  },
  Task_121276_Desc = {
    Text = "Obtener una calificación de tres estrellas en \"Museo de cera maníaco I\""
  },
  Task_121277_Desc = {
    Text = "Alcanza una calificación de tres estrellas en\"Montañas del Caos III\""
  },
  Task_121278_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"Refinar pociones IV\""
  },
  Task_121279_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"Lágrimas de muñeca Ⅲ\""
  },
  Task_121280_Desc = {
    Text = "Obtén una calificación de tres estrellas en\"Residuo orgánico V\""
  },
  Task_121281_Desc = {
    Text = "Consigue una calificación de tres estrellas en \"Barco de las Aguas Oscuras I\""
  },
  Task_121282_Desc = {
    Text = "Alcanza una calificación de tres estrellas en \"Marea del Pozo Negro II\""
  },
  Task_121283_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"Residuo turbio III\""
  },
  Task_121284_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"Agarre devoto II\""
  },
  Task_121285_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"Mar exterior de la tormenta I\""
  },
  Task_121286_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"El secreto de las figuras de cera I\""
  },
  Task_121287_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"Ruinas de Ponape III\""
  },
  Task_121288_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"Canto del Feto Sagrado Ⅲ\""
  },
  Task_121289_Desc = {
    Text = "Obtén una calificación de tres estrellas en\"Residuo orgánico IV\""
  },
  Task_121290_Desc = {
    Text = "Obtener una calificación de tres estrellas en\"Residuo orgánico I\""
  },
  Task_121291_Desc = {
    Text = "Consigue una calificación de tres estrellas en \"Sombra del exterior II\""
  },
  Task_121292_Desc = {
    Text = "Obtener una calificación de tres estrellas en\"Canto del Feto Sagrado I\""
  },
  Task_121293_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"Garganta de Schwarz III\""
  },
  Task_121294_Desc = {
    Text = "Consigue una calificación de tres estrellas en \"Sombra del exterior I\""
  },
  Task_121295_Desc = {
    Text = "Obtener una calificación de tres estrellas en\"Búsqueda de cupones de oro II\""
  },
  Task_121296_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"Preparación y afilado V\""
  },
  Task_121297_Desc = {
    Text = "Alcanza una calificación de tres estrellas en\"Ciudad Anómala II\""
  },
  Task_121298_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"Preparación y afiladoⅡ\""
  },
  Task_121299_Desc = {
    Text = "Obtén una calificación de tres estrellas en\"Garganta de Schwarzschild II\""
  },
  Task_121300_Desc = {
    Text = "Obtener una calificación de tres estrellas en \"Búsqueda de cupones dorados V\""
  },
  Task_121301_Desc = {
    Text = "Alcanza una calificación de tres estrellas en\"Ciudad de la niebla extraña III\""
  },
  Task_121302_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"Refinar pociones III\""
  },
  Task_121303_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"Ruinas de Ponape IV\""
  },
  Task_121304_Desc = {
    Text = "Gana una calificación de tres estrellas en\"Enjambre del Caos III\""
  },
  Task_121305_Desc = {
    Text = "Consigue una calificación de tres estrellas en \"Ciudad de la niebla extraña I\""
  },
  Task_121306_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"Nido de gusanosⅢ\""
  },
  Task_121307_Desc = {
    Text = "Obtén una calificación de tres estrellas en\"Eco del Abismo II\""
  },
  Task_121308_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"Nido de gusanosⅣ\""
  },
  Task_121309_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"Ruinas de Ponape I\""
  },
  Task_121310_Desc = {
    Text = "Obtén una calificación de tres estrellas en\"Residuo turbio Ⅱ\""
  },
  Task_121311_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"Residuo dimensional V\""
  },
  Task_121312_Desc = {
    Text = "Obtén una calificación de tres estrellas en\"Nido de gusanos II\""
  },
  Task_121313_Desc = {
    Text = "Obtén una calificación de tres estrellas en\"Cadena de oscuridadⅡ\""
  },
  Task_121314_Desc = {
    Text = "Logra una calificación de tres estrellas en\"Residuo Dimensional Ⅳ\""
  },
  Task_121315_Desc = {
    Text = "Obtén una calificación de tres estrellas en\"Residuo turbio V\""
  },
  Task_121316_Desc = {
    Text = "Logra una calificación de tres estrellas en\"Cadena de oscuridadⅣ\""
  },
  Task_121317_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"Cadena negra I\""
  },
  Task_121318_Desc = {
    Text = "Alcanza una calificación de tres estrellas en\"Ciudad Anómala III\""
  },
  Task_121319_Desc = {
    Text = "Gana una calificación de tres estrellas en\"Lágrimas de muñeca I\""
  },
  Task_121320_Desc = {
    Text = "Alcanza una calificación de tres estrellas en\"Barco de las Aguas Oscuras II\""
  },
  Task_121321_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"Búsqueda de cupones dorados III\""
  },
  Task_121322_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"Cadena negra V\""
  },
  Task_121323_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"Lágrimas de muñeca IV\""
  },
  Task_121324_Desc = {
    Text = "Consigue una calificación de tres estrellas en \"Marea del Pozo Negro I\""
  },
  Task_121325_Desc = {
    Text = "Obtén una calificación de tres estrellas en\"Residuo turbio I\""
  },
  Task_121326_Desc = {
    Text = "Obtener una calificación de tres estrellas en \"Garganta de Schwarzschild I\""
  },
  Task_121327_Desc = {
    Text = "Consigue una calificación de tres estrellas en\"Fisura Primordial I\""
  },
  Task_121331_Desc = {
    Text = "Completar todas las misiones de \"Primer ingreso al mar de sueños\""
  },
  Task_121332_Desc = {
    Text = "Usa el Despertado del Reino Aequor y del Reino de Carne y sangre para pasar 1 vez en \"Inmersión fantasmal\""
  },
  Task_121333_Desc = {
    Text = "Usa el Despertado del Reino de Carne y Sangre y el Despertado Ultra Reino para pasar 1 vez\"Inmersión fantasmal\""
  },
  Task_121834_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_121834_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_121835_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_121835_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_121836_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_121836_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_121837_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_121837_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_121838_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_121838_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_121839_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_121839_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_121840_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_121840_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_121841_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_121841_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_121842_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_121842_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_121843_Desc = {
    Text = "Aguanta todas las Maldiciones y derrota al \"Velo del paraíso\" en 15 turnos"
  },
  Task_121843_Name = {
    Text = "Colapso del paraíso·Ocultar"
  },
  Task_121844_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_121844_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_121897_Desc = {
    Text = "Gana 20 puntos adicionales por cada turno restante. (Turnos restantes actuales: {s1})"
  },
  Task_121897_Name = {
    Text = "Reloj de arena temporal<size=20><color=#747474>Turno inicial de 50, por cada turno restante obtienes 20 puntos adicionales.</color></size>"
  },
  Task_122110_Desc = {
    Text = "Gana 500 puntos al jugar por primera vez cada día."
  },
  Task_122110_Name = {
    Text = "Pionero del Sueño<size=20><color=#747474>Gana 500 puntos al jugar por primera vez cada día</color></size>"
  },
  Task_122197_Desc = {
    Text = "Usa un Cuerpo Despertado del Reino del Caos para ganar 1 vez en \"El yo perdido\""
  },
  Task_122198_Desc = {
    Text = "Pasar \"Dominio sobre las extremidades\" en dificultad locura"
  },
  Task_122199_Desc = {
    Text = "Pasar \"Destrozar el corazón\" en dificultad locura"
  },
  Task_122200_Desc = {
    Text = "Pasar cualquier dificultad de \"Corte de apéndice\""
  },
  Task_122201_Desc = {
    Text = "Pasar cualquier dificultad de \"Control del habla\""
  },
  Task_122202_Desc = {
    Text = "Pasar cualquier dificultad de \"Pensamiento Instintivo\""
  },
  Task_122203_Desc = {
    Text = "Pasar \"Liberación del verdadero yo\" en dificultad locura"
  },
  Task_122204_Desc = {
    Text = "Pasar \"Cubrir los ojos\" en dificultad locura"
  },
  Task_122205_Desc = {
    Text = "Pasar cualquier dificultad de \"Destrozar el corazón\""
  },
  Task_122206_Desc = {
    Text = "Pasar cualquier dificultad de \"Control del habla\""
  },
  Task_122207_Desc = {
    Text = "Pasar \"Corte de apéndice\" en dificultad locura"
  },
  Task_122208_Desc = {
    Text = "Pasar cualquier dificultad de \"Pensamiento Instintivo\""
  },
  Task_122209_Desc = {
    Text = "Usa un Despertado del Reino Ultra para ganar 1 vez en \"El yo perdido\""
  },
  Task_122210_Desc = {
    Text = "Pasar cualquier dificultad de \"Dominio sobre las extremidades\""
  },
  Task_122211_Desc = {
    Text = "Pasar cualquier dificultad de \"Liberación del verdadero yo\""
  },
  Task_122212_Desc = {
    Text = "Pasar Conexión Multidimensional\"El Bautismo de Plata y Sangre\""
  },
  Task_122213_Desc = {
    Text = "Completar todos los logros de \"El yo perdido·Superar\""
  },
  Task_122214_Desc = {
    Text = "Pasar cualquier dificultad de \"Cubrir los ojos\""
  },
  Task_122215_Desc = {
    Text = "El yo perdido·Reino"
  },
  Task_122216_Desc = {
    Text = "Pasar \"Pensamiento Instintivo\" en dificultad locura"
  },
  Task_122217_Desc = {
    Text = "Pasar cualquier dificultad de \"Dominio sobre las extremidades\""
  },
  Task_122218_Desc = {
    Text = "Pasar cualquier dificultad de \"Liberación del verdadero yo\""
  },
  Task_122219_Desc = {
    Text = "El yo perdido·Superar"
  },
  Task_122220_Desc = {
    Text = "Usa un Despertado de Carne y sangre para ganar 2 veces en \"El yo perdido\""
  },
  Task_122221_Desc = {
    Text = "El yo perdido·Locura"
  },
  Task_122222_Desc = {
    Text = "Pasar cualquier dificultad de \"Cubrir los ojos\""
  },
  Task_122223_Desc = {
    Text = "Pasar \"Control del habla\" en dificultad locura"
  },
  Task_122224_Desc = {
    Text = "Pasar cualquier dificultad de \"Corte de apéndice\""
  },
  Task_122225_Desc = {
    Text = "Usa un Despertado del Reino Aequor para ganar 1 vez en \"El yo perdido\""
  },
  Task_122226_Desc = {
    Text = "Usa un Despertado del Reino Aequor para ganar 2 veces en \"El yo perdido\""
  },
  Task_122227_Desc = {
    Text = "Usa un Despertado de Carne y sangre para ganar 1 vez en \"El yo perdido\""
  },
  Task_122228_Desc = {
    Text = "Pasar cualquier dificultad de \"Destrozar el corazón\""
  },
  Task_122229_Desc = {
    Text = "Usa un Despertado Ultra Reino para ganar 2 veces en \"El yo perdido\""
  },
  Task_122230_Desc = {
    Text = "Usa un Cuerpo Despertado del Reino del Caos para ganar 2 veces en \"El yo perdido\""
  },
  Task_122411_Desc = {
    Text = "Obtén 250/500 pts al desplegar 1/2 Despertados con refuerzo semanal. (Actualmente: {s1})"
  },
  Task_122411_Name = {
    Text = "Designación <size=20><color=#747474>obtén 250/500 pts al desplegar 1/2 Despertados con refuerzo semanal.</color></size>"
  },
  Task_122584_Name = {
    Text = "Matar a todos los BOSS"
  },
  Task_122704_Desc = {
    Text = "La afinidad de Mouchette alcanza el nivel 10"
  },
  Task_122808_Desc = {
    Text = "Obtener Mouchette cuando iluminar 6"
  },
  Task_122808_Name = {
    Text = "Despierta Espiritual 6 al obtener a Mouchette"
  },
  Task_122808_UnlockCondDesc = {
    Text = "Actividad @despertador Mouchette Paquete de Iluminación 2"
  },
  Task_122809_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_122812_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_122816_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_122819_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_122824_Desc = {
    Text = "Despertar Espiritual 2 al obtener a Mouchette"
  },
  Task_122824_Name = {
    Text = "Obtener Mouchette cuando iluminar 2"
  },
  Task_122824_UnlockCondDesc = {
    Text = "Actividad @despertador Mouchette Paquete de Iluminación 2"
  },
  Task_122828_Desc = {
    Text = "Completar\"Operación de investigación-Capítulo Olvidado-Capítulo 3\"en dificultad difícil"
  },
  Task_122829_Desc = {
    Text = "Completar\"Operación de investigación-Capítulo Olvidado-Capítulo 1\"Modo difícil"
  },
  Task_122830_Desc = {
    Text = "Completa\"Operación de investigación-Capítulo Olvidado-Capítulo 6\"dificultad"
  },
  Task_122831_Desc = {
    Text = "Completa\"Operación de investigación-Capítulo Olvidado-Capítulo 7\"en dificultad difícil"
  },
  Task_122832_Desc = {
    Text = "Completa el capítulo 4 de la \"Operación de investigación-Capítulo Olvidado\" en dificultad difícil"
  },
  Task_122833_Desc = {
    Text = "Completar la dificultad del capítulo 2 de\"Operación de investigación-Capítulo Olvidado\""
  },
  Task_122834_Desc = {
    Text = "Completar\"Operación de investigación-Capítulo Olvidado-Capítulo 5\"dificultad"
  },
  Task_123135_Desc = {
    Text = "Usa un Cuerpo Despertado del Reino del Caos para ganar 2 veces en \"Tienda de la Bruja\""
  },
  Task_123136_Desc = {
    Text = "Usa un Despertado del Reino Aequor para ganar 2 veces en \"Tienda de la Bruja\""
  },
  Task_123137_Desc = {
    Text = "Usa un Despertado de Carne y sangre para ganar 1 vez en \"Tienda de la Bruja\""
  },
  Task_123138_Desc = {
    Text = "Usa un Despertado del Reino Ultra para ganar 1 vez en \"Tienda de la Bruja\""
  },
  Task_123139_Desc = {
    Text = "Usa un Cuerpo Despertado del Reino del Caos para ganar 1 vez en \"Tienda de la Bruja\""
  },
  Task_123140_Desc = {
    Text = "Usa un Despertado de Carne y sangre para ganar 2 veces en \"Tienda de la Bruja\""
  },
  Task_123141_Desc = {
    Text = "Tienda de la Bruja·Reino"
  },
  Task_123142_Desc = {
    Text = "Usa un Despertado del Reino Aequor para ganar 1 vez en \"Tienda de la Bruja\""
  },
  Task_123143_Desc = {
    Text = "Usa un Despertado Ultra Reino para ganar 2 veces en \"Tienda de la Bruja\""
  },
  Task_123288_Desc = {
    Text = "Usar Despertado Ultra Reino para ganar 2 veces en \"Mirada del Mar Profundo\""
  },
  Task_123289_Desc = {
    Text = "Usar Despertado del Reino Aequor para ganar 2 veces en \"Mirada del Mar Profundo\""
  },
  Task_123290_Desc = {
    Text = "Usar el Despertado de Carne y sangre para ganar 2 veces en \"Mirada del Mar Profundo\""
  },
  Task_123291_Desc = {
    Text = "Usar el Cuerpo Despertado del Reino del Caos para ganar 2 veces en \"Mirada del Mar Profundo\""
  },
  Task_123324_Desc = {
    Text = "Completar 20 envíos"
  },
  Task_123325_Desc = {
    Text = "Completar 20 envíos"
  },
  Task_123326_Desc = {
    Text = "Completar 20 asignaciones"
  },
  Task_123327_Desc = {
    Text = "Pasar 1 vez por Existencia Trascendental"
  },
  Task_123328_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_123329_Desc = {
    Text = "Completar 20 asignaciones"
  },
  Task_123330_Desc = {
    Text = "Pasar 1 vez el nivel de Téïs Demo"
  },
  Task_123331_Desc = {
    Text = "Consumir 1500 puntos de Morfina"
  },
  Task_123332_Desc = {
    Text = "Despertar acumulado 30 veces"
  },
  Task_123333_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_123334_Desc = {
    Text = "Pasar 1 vez el nivel de Téïs Demo"
  },
  Task_123335_Desc = {
    Text = "Completar 2 pruebas semanales"
  },
  Task_123336_Desc = {
    Text = "Completar 2 pruebas semanales"
  },
  Task_123337_Desc = {
    Text = "Consumir 1500 puntos de Morfina"
  },
  Task_123338_Desc = {
    Text = "Pasar 1 vez por Existencia Trascendental"
  },
  Task_123339_Desc = {
    Text = "Despertar acumulado 30 veces"
  },
  Task_123488_Desc = {
    Text = "Logra 3 victorias en esta temporada"
  },
  Task_123488_Name = {
    Text = "3 victorias"
  },
  Task_123489_Desc = {
    Text = "Logra 6 victorias en esta temporada"
  },
  Task_123489_Name = {
    Text = "6 victorias"
  },
  Task_123490_Desc = {
    Text = "Logra 10 victorias en esta temporada"
  },
  Task_123490_Name = {
    Text = "10 victorias"
  },
  Task_123491_Desc = {
    Text = "Logra 1 victoria en esta temporada"
  },
  Task_123491_Name = {Text = "1 victoria"},
  Task_123726_Name = {
    Text = "Reiniciar el nivel secundario normal 6 de Mouchette"
  },
  Task_123878_Desc = {
    Text = "Gana 2 veces en \"Ambición de la Bestia\" usando un Cuerpo Despertado del Reino del Caos"
  },
  Task_123883_Desc = {
    Text = "Gana 2 veces en \"Ambición de la Bestia\" usando un Despertado Ultra Reino"
  },
  Task_123885_Desc = {
    Text = "Gana 2 veces en \"Ambición de la Bestia\" usando un Despertado del Reino Aequor"
  },
  Task_123887_Desc = {
    Text = "Gana 2 veces en \"Ambición de la Bestia\" usando un Despertado de Carne y sangre"
  },
  Task_124214_Desc = {
    Text = "Logra 3 victorias en esta temporada"
  },
  Task_124214_Name = {
    Text = "3 victorias"
  },
  Task_124215_Desc = {
    Text = "Logra 10 victorias en esta temporada"
  },
  Task_124215_Name = {
    Text = "10 victorias"
  },
  Task_124216_Desc = {
    Text = "Logra 1 victoria en esta temporada"
  },
  Task_124216_Name = {Text = "1 victoria"},
  Task_124217_Desc = {
    Text = "Logra 6 victorias en esta temporada"
  },
  Task_124217_Name = {
    Text = "6 victorias"
  },
  Task_124797_Desc = {
    Text = "Completar la conexión multidimensional\"Mi turno\""
  },
  Task_124797_Name = {
    Text = "Inversión deWanxiang"
  },
  Task_124798_Desc = {
    Text = "Completar la Conexión Multidimensional\"El Bautismo de Plata y Sangre\"en dificultad difícil"
  },
  Task_124798_Name = {
    Text = "El futuro vendrá·Dificultad"
  },
  Task_124799_Desc = {
    Text = "Completar la Conexión Multidimensional\"El Bautismo de Plata y Sangre\""
  },
  Task_124799_Name = {
    Text = "El futuro vendrá"
  },
  Task_124835_Desc = {
    Text = "Pasar\"Operación de investigación-Capítulo Olvidado-Capítulo 1\""
  },
  Task_125386_Desc = {
    Text = "Pasar cualquier dificultad de \"Descomposición del cadáver\""
  },
  Task_125387_Desc = {
    Text = "Pasar cualquier dificultad de \"Sombra detrás de la ventana\""
  },
  Task_125388_Desc = {
    Text = "Pasar cualquier dificultad de \"Chupar\""
  },
  Task_125389_Desc = {
    Text = "Pasar \"Aroma persistente\" en dificultad locura"
  },
  Task_125390_Desc = {
    Text = "Pasar cualquier dificultad de \"Multitud\""
  },
  Task_125391_Desc = {
    Text = "Usa un Despertado de Carne y sangre para ganar 1 vez en \"Ninguna forma de la Diosa Misteriosa\""
  },
  Task_125392_Desc = {
    Text = "Completar la Inmersión en la conciencia\"Charla nocturna bajo el abanico\""
  },
  Task_125392_Name = {
    Text = "Cielo temeroso, tierra temerosa"
  },
  Task_125393_Desc = {
    Text = "Pasar cualquier dificultad de \"Aroma persistente\""
  },
  Task_125394_Desc = {
    Text = "Pasar \"Muerto en vano\" en dificultad locura"
  },
  Task_125395_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_125396_Desc = {
    Text = "Usa un Cuerpo Despertado del Reino del Caos para ganar 2 veces en \"Ninguna forma de la Diosa Misteriosa\""
  },
  Task_125397_Desc = {
    Text = "Pasar \"Odio y amor se generan mutuamente\" en dificultad locura"
  },
  Task_125398_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_125399_Desc = {
    Text = "Pasar cualquier dificultad de \"Muerto en vano\""
  },
  Task_125400_Desc = {
    Text = "Usa un Cuerpo Despertado del Reino del Caos para ganar 1 vez en \"Ninguna forma de la Diosa Misteriosa\""
  },
  Task_125401_Desc = {
    Text = "Ninguna forma de la Diosa Misteriosa·Superar"
  },
  Task_125402_Desc = {
    Text = "Pasar cualquier dificultad de \"Chupar\""
  },
  Task_125403_Desc = {
    Text = "Pasar cualquier dificultad de \"Sombra detrás de la ventana\""
  },
  Task_125404_Desc = {
    Text = "Pasar \"Éxtasis\" en dificultad locura"
  },
  Task_125406_Desc = {
    Text = "Usa un Despertado del Reino Aequor para ganar 1 vez en \"Ninguna forma de la Diosa Misteriosa\""
  },
  Task_125407_Desc = {
    Text = "Pasar cualquier dificultad de \"Éxtasis\""
  },
  Task_125409_Desc = {
    Text = "Pasar cualquier dificultad de \"Éxtasis\""
  },
  Task_125410_Desc = {
    Text = "Usa un Despertado de Carne y sangre para ganar 2 veces en \"Ninguna forma de la Diosa Misteriosa\""
  },
  Task_125411_Desc = {
    Text = "Usa un Despertado del Reino Aequor para ganar 2 veces en \"Ninguna forma de la Diosa Misteriosa\""
  },
  Task_125412_Desc = {
    Text = "Pasar \"Chupar\" en dificultad locura"
  },
  Task_125413_Desc = {
    Text = "Pasar\"Inmersión en la conciencia: Charla nocturna bajo el abanico\""
  },
  Task_125414_Desc = {
    Text = "Pasar cualquier dificultad de \"Tejer\""
  },
  Task_125415_Desc = {
    Text = "La tasa de sincronización de Xu alcanza el nivel 10"
  },
  Task_125416_Desc = {
    Text = "Usa un Despertado del Reino Ultra para ganar 2 veces en \"Ninguna forma de la Diosa Misteriosa\""
  },
  Task_125417_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_125418_Desc = {
    Text = "Despertar Espiritual 2 al obtener a Xu"
  },
  Task_125418_Name = {
    Text = "Despertar Espiritual 2 al obtener a Xu"
  },
  Task_125418_UnlockCondDesc = {
    Text = "Actividad @despertador Xu Paquete de Iluminación 2"
  },
  Task_125419_Desc = {
    Text = "Pasar cualquier dificultad de \"Odio y amor se generan mutuamente\""
  },
  Task_125420_Desc = {
    Text = "Ninguna forma de la Diosa Misteriosa·Reino"
  },
  Task_125421_Desc = {
    Text = "Pasar en dificultad locura de \"Sombra detrás de la ventana\""
  },
  Task_125422_Desc = {
    Text = "Pasar cualquier dificultad de \"Odio y amor se generan mutuamente\""
  },
  Task_125423_Desc = {
    Text = "Usa un Despertado del Reino Ultra para ganar 1 vez en \"Ninguna forma de la Diosa Misteriosa\""
  },
  Task_125424_Desc = {
    Text = "Pasar cualquier dificultad de \"Aroma persistente\""
  },
  Task_125425_Desc = {
    Text = "Superar \"La multitud\" en dificultad locura"
  },
  Task_125426_Desc = {
    Text = "Despierta 6 al obtener a Xu"
  },
  Task_125426_Name = {
    Text = "Despertar Espiritual 6 al obtener a Xu"
  },
  Task_125426_UnlockCondDesc = {
    Text = "Actividad @despertador Xu Paquete de Iluminación 2"
  },
  Task_125427_Desc = {
    Text = "Pasar cualquier dificultad de \"Tejer\""
  },
  Task_125428_Desc = {
    Text = "Completar todos los logros de \"Ninguna forma de la Diosa Misteriosa·Superar\""
  },
  Task_125429_Desc = {
    Text = "Pasar cualquier dificultad de \"Descomposición del cadáver\""
  },
  Task_125430_Desc = {
    Text = "Pasar \"Tejer\" en dificultad locura"
  },
  Task_125431_Desc = {
    Text = "Pasar cualquier dificultad de \"Multitud\""
  },
  Task_125432_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_125433_Desc = {
    Text = "Pasar \"Muerto en vano\" en cualquier dificultad"
  },
  Task_125434_Desc = {
    Text = "Ninguna forma de la Diosa Misteriosa·Locura"
  },
  Task_125435_Desc = {
    Text = "Pasar \"Descomposición del cadáver\" en dificultad locura"
  },
  Task_125500_Desc = {
    Text = "Logra 6 victorias en esta temporada"
  },
  Task_125500_Name = {
    Text = "6 victorias"
  },
  Task_125501_Desc = {
    Text = "Logra 10 victorias en esta temporada"
  },
  Task_125501_Name = {
    Text = "10 victorias"
  },
  Task_125502_Desc = {
    Text = "Logra 1 victoria en esta temporada"
  },
  Task_125502_Name = {Text = "1 victoria"},
  Task_125503_Desc = {
    Text = "Logra 3 victorias en esta temporada"
  },
  Task_125503_Name = {
    Text = "3 victorias"
  },
  Task_125686_Desc = {
    Text = "Escapar de la persecución"
  },
  Task_125686_Name = {Text = "Objetivo"},
  Task_125687_Desc = {
    Text = "Sobrevivir a una emboscada"
  },
  Task_125687_Name = {Text = "Objetivo"},
  Task_125688_Desc = {
    Text = "Recuperar el cuerpo de Liz"
  },
  Task_125688_Name = {Text = "Objetivo"},
  Task_125689_Desc = {
    Text = "Escapar de la trampa de Arachne"
  },
  Task_125689_Name = {Text = "Objetivo"},
  Task_125690_Desc = {
    Text = "Levantar el sellado de los tres plásmidos"
  },
  Task_125690_Name = {Text = "Objetivo"},
  Task_125691_Desc = {
    Text = "Enfrentar a los enemigos en el bar"
  },
  Task_125691_Name = {Text = "Objetivo"},
  Task_125692_Desc = {
    Text = "Eliminar mutantes"
  },
  Task_125692_Name = {Text = "Objetivo"},
  Task_125693_Desc = {
    Text = "Salva a\"buena persona\""
  },
  Task_125693_Name = {Text = "Objetivo"},
  Task_125694_Desc = {
    Text = "Proteger a Sorel"
  },
  Task_125694_Name = {Text = "Objetivo"},
  Task_125695_Desc = {
    Text = "Venganza por \"Recordar\""
  },
  Task_125695_Name = {Text = "Objetivo"},
  Task_125845_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_125845_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_125846_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_125846_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_125847_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_125847_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_125848_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_125848_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_125849_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_125849_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_125850_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_125850_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_125851_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_125851_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_125852_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_125852_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_125853_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_125853_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_125854_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_125854_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_126276_Desc = {
    Text = "Supera \"Por favor, no hagas spoilers\" en dificultad locura"
  },
  Task_126277_Desc = {
    Text = "El escenario de los títeres·Locura"
  },
  Task_126279_Desc = {
    Text = "Con Cuerpos de despertar en las profundidades, gana una vez en \"El escenario de los títeres\""
  },
  Task_126280_Desc = {
    Text = "El escenario de los títeres·Superar"
  },
  Task_126281_Desc = {
    Text = "Supera \"Quemar\" en cualquier dificultad"
  },
  Task_126282_Desc = {
    Text = "Supera \"Por favor, no hagas spoilers\" en cualquier dificultad"
  },
  Task_126285_Desc = {
    Text = "Supera \"Entrada\" en cualquier dificultad"
  },
  Task_126286_Desc = {
    Text = "Supera \"Inversión, Inversión\" en cualquier dificultad"
  },
  Task_126288_Desc = {
    Text = "Supera \"Pared con un arma\" en cualquier dificultad"
  },
  Task_126290_Desc = {
    Text = "Supera \"Quemar\" en dificultad locura"
  },
  Task_126292_Desc = {
    Text = "Supera \"Pared con un arma\" en dificultad locura"
  },
  Task_126293_Desc = {
    Text = "Supera \"Quemar\" en cualquier dificultad"
  },
  Task_126294_Desc = {
    Text = "Completa todos los logros de \"El escenario de los títeres·Superar\""
  },
  Task_126295_Desc = {
    Text = "Con Cuerpos de Despertar Hiperdimensionales, gana una vez en \"El escenario de los títeres\""
  },
  Task_126296_Desc = {
    Text = "Supera \"Inversión, Inversión\" en dificultad locura"
  },
  Task_126297_Desc = {
    Text = "Supera \"Entrada\" en dificultad locura"
  },
  Task_126298_Desc = {
    Text = "El escenario de los títeres: Reino"
  },
  Task_126299_Desc = {
    Text = "Con Cuerpos de despertar en las profundidades, gana dos veces en \"El escenario de los títeres\""
  },
  Task_126302_Desc = {
    Text = "Con Cuerpos de despertar del caos, gana dos veces en \"El escenario de los títeres\""
  },
  Task_126303_Desc = {
    Text = "Supera \"Entrada\" en cualquier dificultad"
  },
  Task_126304_Desc = {
    Text = "Con Cuerpos Despiertos de Carne y Sangre, gana dos veces en \"El escenario de los títeres\""
  },
  Task_126305_Desc = {
    Text = "Supera \"Por favor, no hagas spoilers\" en cualquier dificultad"
  },
  Task_126307_Desc = {
    Text = "Supera \"Pared con un arma\" en cualquier dificultad"
  },
  Task_126309_Desc = {
    Text = "Con Cuerpos Despiertos de Carne y Sangre, gana una vez en \"El escenario de los títeres\""
  },
  Task_126311_Desc = {
    Text = "Con Cuerpos de Despertar Hiperdimensionales, gana dos veces en \"El escenario de los títeres\""
  },
  Task_126312_Desc = {
    Text = "Con Cuerpos de despertar del caos, gana una vez en \"El escenario de los títeres\""
  },
  Task_126313_Desc = {
    Text = "Supera \"Inversión, Inversión\" en cualquier dificultad"
  },
  Task_126385_Desc = {
    Text = "Completa Capítulo de las Estrellas 5-11: Dificultad"
  },
  Task_126386_Desc = {
    Text = "Completa Capítulo de las Estrellas 5-11: Dificultad"
  },
  Task_126387_Desc = {
    Text = "Pasar el Capítulo 5-7 del Capítulo de las Estrellas"
  },
  Task_126388_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_126390_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_126391_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_126392_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_126393_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_126394_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_126395_Desc = {
    Text = "Completa Capítulo de las Estrellas 5-16"
  },
  Task_126396_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_126397_Desc = {
    Text = "Pasar el Capítulo 5-6 del Capítulo de las Estrellas en dificultad"
  },
  Task_126398_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_126399_Desc = {
    Text = "Pasar el Capítulo 5-6 del Capítulo de las Estrellas en dificultad"
  },
  Task_126400_Desc = {
    Text = "Pasar el Capítulo 5-7 del Capítulo de las Estrellas"
  },
  Task_126401_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_126402_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_126403_Desc = {
    Text = "Completa Capítulo de las Estrellas 5-16"
  },
  Task_126493_Desc = {
    Text = "Antología de los antiguos paísesⅦ"
  },
  Task_126494_Desc = {
    Text = "Antología de los antiguos países·Exclusivo temporal"
  },
  Task_126495_Desc = {
    Text = "Antología de los antiguos paísesⅤ"
  },
  Task_126496_Desc = {
    Text = "Antología de los antiguos paísesⅠ"
  },
  Task_126497_Desc = {
    Text = "Antología de los antiguos paísesⅥ"
  },
  Task_126498_Desc = {
    Text = "Antología de los antiguos paísesⅢ"
  },
  Task_126499_Desc = {
    Text = "Antología de los antiguos paísesⅣ"
  },
  Task_126500_Desc = {
    Text = "Antología de los antiguos países·Gratis"
  },
  Task_126501_Desc = {
    Text = "Antología de los antiguos paísesⅡ"
  },
  Task_127071_Desc = {
    Text = "Logra 10 victorias en esta temporada"
  },
  Task_127071_Name = {
    Text = "10 victorias"
  },
  Task_127072_Desc = {
    Text = "Logra 3 victorias en esta temporada"
  },
  Task_127072_Name = {
    Text = "3 victorias"
  },
  Task_127073_Desc = {
    Text = "Logra 6 victorias en esta temporada"
  },
  Task_127073_Name = {
    Text = "6 victorias"
  },
  Task_127074_Desc = {
    Text = "Logra 1 victoria en esta temporada"
  },
  Task_127074_Name = {Text = "1 victoria"},
  Task_127094_Desc = {
    Text = "Aurita despierta espiritual y alcanza el desarrollo de la personalidad 12"
  },
  Task_127095_Desc = {
    Text = "Origen Ramona despierta espiritual y alcanza el desarrollo de la personalidad 12"
  },
  Task_127096_Desc = {
    Text = "Ramona despierta espiritual y alcanza el desarrollo de la personalidad 12"
  },
  Task_127097_Desc = {
    Text = "Aigis despierta espiritual y alcanza el desarrollo de la personalidad 12"
  },
  Task_127098_Desc = {
    Text = "El despertar espiritual de Lotan alcanza el desarrollo de la personalidad 12"
  },
  Task_127099_Desc = {
    Text = "Erica despierta espiritual y alcanza el desarrollo de la personalidad 12"
  },
  Task_127100_Desc = {
    Text = "Doll despierta espiritual y alcanza el desarrollo de la personalidad 12"
  },
  Task_127101_Desc = {
    Text = "Ogier despierta espiritual y alcanza el desarrollo de la personalidad 12"
  },
  Task_129511_Desc = {
    Text = "Usar un equipo compuesto por 3 Carne y sangre y 1 Cuerpo de Despertar Hiperdimensional para pasar en dificultad o locura"
  },
  Task_129512_Desc = {
    Text = "Usar un equipo compuesto por 3 Despertados del Caos y 1 Cuerpo de Despertar Hiperdimensional para pasar en dificultad o locura"
  },
  Task_129513_Desc = {
    Text = "Marca de trayectoria larga·Dificultad"
  },
  Task_129513_Name = {
    Text = "Marca de trayectoria larga·Dificultad"
  },
  Task_129514_Desc = {
    Text = "Completar la tercera fase en dificultad locura"
  },
  Task_129515_Desc = {
    Text = "Usar un equipo compuesto por 1 Carne y sangre y 3 Cuerpos de Despertar Hiperdimensional para pasar en dificultad o locura"
  },
  Task_129516_Desc = {
    Text = "Fase 3: Derrota a \"Fusión · Dor\" en cualquier dificultad"
  },
  Task_129517_Desc = {
    Text = "Fase 3: Derrotar a \"Velo del Paraíso\" en cualquier dificultad"
  },
  Task_129518_Desc = {
    Text = "Completar todas las tareas de \"Marca de trayectoria larga: Dificultad\""
  },
  Task_129519_Desc = {
    Text = "Usa un equipo compuesto por 4 Despertados de nivel Ultra para pasar cualquier dificultad"
  },
  Task_129520_Desc = {
    Text = "Completar la segunda fase en dificultad normal"
  },
  Task_129521_Desc = {
    Text = "Fase 2: Derrota a \"Hidra\" en cualquier dificultad"
  },
  Task_129522_Desc = {
    Text = "Usar un equipo compuesto por 4 Cuerpos Despiertos de Carne y Sangre para pasar cualquier nivel"
  },
  Task_129523_Desc = {
    Text = "Pasar cualquier dificultad con un equipo compuesto por 2 Despertados de Carne y Sangre y 2 Cuerpos de Despertar Hiperdimensional"
  },
  Task_129524_Desc = {
    Text = "Usar un equipo compuesto por 3 Aequor y 1 Cuerpo Despierto de Carne y Sangre para pasar en dificultad difícil o locura"
  },
  Task_129525_Desc = {
    Text = "Completar la primera fase en dificultad normal"
  },
  Task_129526_Desc = {
    Text = "Usa un equipo compuesto por 2 Despertados del Caos y 2 Cuerpos Despiertos de Carne y Sangre para completar en cualquier dificultad"
  },
  Task_129527_Desc = {
    Text = "Usar un equipo compuesto por 3 Despertados del Caos y 1 Cuerpo Despierto de Carne y Sangre para pasar en dificultad o locura"
  },
  Task_129528_Desc = {
    Text = "Completa todas las misiones de \"Tomar fotos en el camino·Alegría en el pasillo\""
  },
  Task_129529_Desc = {
    Text = "Completar la tercera fase en dificultad normal"
  },
  Task_129530_Desc = {
    Text = "Pasar en dificultad o locura con un equipo compuesto por 3 Despertados del Caos y 1 Cuerpo de despertar en las profundidades"
  },
  Task_129531_Desc = {
    Text = "Fase 1: Derrota a \"▼Ah▼▼ya\" en cualquier dificultad"
  },
  Task_129532_Desc = {
    Text = "Completar la segunda fase en dificultad difícil"
  },
  Task_129533_Desc = {
    Text = "Completar la primera fase de dificultad locura"
  },
  Task_129534_Desc = {
    Text = "Tomar fotos en el camino·Recuerdos del pasado"
  },
  Task_129534_Name = {
    Text = "Tomar fotos en el camino·Recuerdos del pasado"
  },
  Task_129535_Desc = {
    Text = "Fase 3: Derrota a \"Marioneta de la Marea Putrefacta\" en cualquier dificultad"
  },
  Task_129536_Desc = {
    Text = "Tomar fotos en el camino·Alegría"
  },
  Task_129536_Name = {
    Text = "Tomar fotos en el camino·Galería de alegría"
  },
  Task_129537_Desc = {
    Text = "Fase 3: Derrota a \"Ultra @2 Chrysalis\" en cualquier dificultad"
  },
  Task_129538_Desc = {
    Text = "Usa un equipo compuesto por 2 Despertados de Aequor y 2 Cuerpos Despiertos de Carne y Sangre para pasar en cualquier dificultad"
  },
  Task_129539_Desc = {
    Text = "Fase 2: Derrota al Árbol Madre de Fertilidad en cualquier dificultad"
  },
  Task_129540_Desc = {
    Text = "Fase 1: Derrota a \"Joe Llorón▼\" en cualquier dificultad"
  },
  Task_129541_Desc = {
    Text = "Usa un equipo compuesto por 2 despertados del caos y 2 despertados de las profundidades para pasar en cualquier dificultad"
  },
  Task_129542_Desc = {
    Text = "Completar la tercera fase en dificultad difícil"
  },
  Task_129543_Desc = {
    Text = "Fase 1: Derrota a \"reparar▼▼\" en cualquier dificultad"
  },
  Task_129544_Desc = {
    Text = "Usar un equipo compuesto por 3 Despertados de Aequor y 1 Cuerpo de Despertar Hiperdimensional para pasar en dificultad difícil o locura"
  },
  Task_129545_Desc = {
    Text = "Completar la segunda fase en dificultad locura"
  },
  Task_129546_Desc = {
    Text = "Fase 1: Derrota a \"Perro Trasversor de Dimensiones\" en cualquier dificultad"
  },
  Task_129547_Desc = {
    Text = "Fase 2: Derrota a \"Conflito de Gemelos\" en cualquier dificultad"
  },
  Task_129548_Desc = {
    Text = "Usar un equipo compuesto por 1 Aequor y 3 Cuerpos Despiertos de Carne y Sangre para pasar en dificultad difícil o locura"
  },
  Task_129549_Desc = {
    Text = "Usa un equipo compuesto por 2 Despertados del Caos y 2 Cuerpos de Despertar Hiperdimensional para completar en cualquier dificultad"
  },
  Task_129550_Desc = {
    Text = "Completar la primera fase en dificultad difícil"
  },
  Task_129551_Desc = {
    Text = "Completar todas las misiones de \"Marca de trayectoria larga: Normal\""
  },
  Task_129552_Desc = {
    Text = "Usa un equipo compuesto por 2 Despertados de Aequor y 2 Despertados de Ultra para pasar en cualquier dificultad"
  },
  Task_129553_Desc = {
    Text = "Marca de trayectoria larga·Normal"
  },
  Task_129553_Name = {
    Text = "Marca de trayectoria larga·Normal"
  },
  Task_129554_Desc = {
    Text = "Utilizar un equipo compuesto por 1 Despertado del Caos y 3 Cuerpos Despiertos de Carne y Sangre para pasar en dificultad o locura"
  },
  Task_129555_Desc = {
    Text = "Usar un equipo compuesto por 1 Caos y 3 Cuerpos de Despertar Hiperdimensional para pasar en dificultad Dificultad o dificultad locura"
  },
  Task_129556_Desc = {
    Text = "Usa un equipo compuesto por 4 Despertados del Aequor para pasar en cualquier dificultad"
  },
  Task_129557_Desc = {
    Text = "Usar un equipo compuesto por 1 Caos y 3 Cuerpos de despertar en las profundidades para pasar en dificultad difícil o locura"
  },
  Task_129558_Desc = {
    Text = "Usar un equipo compuesto por 1 Aequor y 3 Cuerpos de Despertar Hiperdimensional para pasar en dificultad difícil o locura"
  },
  Task_129559_Desc = {
    Text = "Usar un equipo compuesto por 4 Cuerpos de despertar del caos para pasar en cualquier dificultad"
  },
  Task_129560_Desc = {
    Text = "Completa todas las misiones de \"Tomar fotos en el camino·Recuerdos del pasado\""
  },
  Task_129561_Desc = {
    Text = "Fase 2: Derrota a \"Niño Santo\" en cualquier dificultad"
  },
  Task_129895_Desc = {
    Text = "Pasar el Registro de la Fuerza Especial \"El tren hacia el Festival de la Oración por la Prosperidad\""
  },
  Task_129895_Name = {
    Text = "En el sonido de los petardos, un año se va"
  },
  Task_130180_Desc = {
    Text = "Pasar Conexión multidimensional \"Semillas olvidadas de amor\""
  },
  Task_130181_Desc = {
    Text = "Pasar \"Última Copa\" en dificultad locura"
  },
  Task_130182_Desc = {
    Text = "Pasar \"Mesa de Comedor\" en cualquier dificultad"
  },
  Task_130183_Desc = {
    Text = "Con Cuerpos de despertar en las profundidades, gana dos veces en \"renacimiento al revés\""
  },
  Task_130184_Desc = {
    Text = "Con Cuerpos Despiertos de Carne y Sangre, gana una vez en \"renacimiento al revés\""
  },
  Task_130185_Desc = {
    Text = "Pasar \"En la Escuela\" en cualquier dificultad"
  },
  Task_130186_Desc = {
    Text = "Supera \"El Hospital\" en cualquier dificultad"
  },
  Task_130187_Desc = {
    Text = "Pasar \"Última Copa\" en cualquier dificultad"
  },
  Task_130188_Desc = {
    Text = "Supera \"El Hospital\" en dificultad locura"
  },
  Task_130189_Desc = {
    Text = "Con Cuerpos de despertar del caos, gana una vez en \"renacimiento al revés\""
  },
  Task_130190_Desc = {
    Text = "Con Cuerpos Despiertos de Carne y Sangre, gana dos veces en \"renacimiento al revés\""
  },
  Task_130191_Desc = {
    Text = "Pasar \"El Pozo\" en dificultad locura"
  },
  Task_130192_Desc = {
    Text = "Con Cuerpos de Despertar Hiperdimensionales, gana dos veces en \"renacimiento al revés\""
  },
  Task_130193_Desc = {
    Text = "Pasar \"En la Escuela\" en dificultad locura"
  },
  Task_130194_Desc = {
    Text = "Pasar \"Mesa de Comedor\" en cualquier dificultad"
  },
  Task_130195_Desc = {
    Text = "Supera \"Nuestro Hogar\" en cualquier dificultad"
  },
  Task_130196_Desc = {
    Text = "Pasar \"Última Copa\" en cualquier dificultad"
  },
  Task_130197_Desc = {
    Text = "Pasar \"Neurotrauma\" en cualquier dificultad"
  },
  Task_130198_Desc = {
    Text = "Con Cuerpos de despertar en las profundidades, gana una vez en \"renacimiento al revés\""
  },
  Task_130199_Desc = {
    Text = "Pasar \"Neurotrauma\" en cualquier dificultad"
  },
  Task_130200_Desc = {
    Text = "Pasar \"El Pozo\" en cualquier dificultad"
  },
  Task_130201_Desc = {
    Text = "Supera \"Nuestro Hogar\" en cualquier dificultad"
  },
  Task_130202_Desc = {
    Text = "Pasar \"En la Escuela\" en cualquier dificultad"
  },
  Task_130203_Desc = {
    Text = "Supera \"El Hospital\" en cualquier dificultad"
  },
  Task_130204_Desc = {
    Text = "Pasar \"El Pozo\" en cualquier dificultad"
  },
  Task_130205_Desc = {
    Text = "Renacimiento al revés·Locura"
  },
  Task_130206_Desc = {
    Text = "Supera \"Nuestro Hogar\" en dificultad locura"
  },
  Task_130207_Desc = {
    Text = "Pasar \"Neurotrauma\" en dificultad locura"
  },
  Task_130208_Desc = {
    Text = "Renacimiento al revés: Reino"
  },
  Task_130209_Desc = {
    Text = "Completa todos los logros de \"renacimiento al revés·Superar\""
  },
  Task_130210_Desc = {
    Text = "Renacimiento al revés·Superar"
  },
  Task_130211_Desc = {
    Text = "Con Cuerpos de Despertar Hiperdimensionales, gana una vez en \"renacimiento al revés\""
  },
  Task_130212_Desc = {
    Text = "Pasar \"Mesa de Comedor\" en dificultad locura"
  },
  Task_130213_Desc = {
    Text = "Con Cuerpos de despertar del caos, gana dos veces en \"renacimiento al revés\""
  },
  Task_130413_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_130414_Desc = {
    Text = "Obtener Saya cuando iluminar 2"
  },
  Task_130414_Name = {
    Text = "Obtener Saya cuando iluminar 2"
  },
  Task_130414_UnlockCondDesc = {
    Text = "Actividad @despertador Saya Paquete de Iluminación 2"
  },
  Task_130416_Desc = {
    Text = "Despierta 6 al obtener a Saya"
  },
  Task_130416_Name = {
    Text = "Despierta 6 al obtener a Saya"
  },
  Task_130416_UnlockCondDesc = {
    Text = "Actividad @despertador Saya Paquete de Iluminación 2"
  },
  Task_130424_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_130447_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_130448_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_130461_Desc = {
    Text = "La tasa de sincronización de Shaye alcanza el nivel 10"
  },
  Task_130555_Desc = {
    Text = "Logra 3 victorias en esta temporada"
  },
  Task_130555_Name = {
    Text = "3 victorias"
  },
  Task_130556_Desc = {
    Text = "Logra 10 victorias en esta temporada"
  },
  Task_130556_Name = {
    Text = "10 victorias"
  },
  Task_130557_Desc = {
    Text = "Logra 1 victoria en esta temporada"
  },
  Task_130557_Name = {Text = "1 victoria"},
  Task_130558_Desc = {
    Text = "Logra 6 victorias en esta temporada"
  },
  Task_130558_Name = {
    Text = "6 victorias"
  },
  Task_130950_Desc = {
    Text = "Pasar \"Gran·Remolino·Vórtice\" en dificultad locura"
  },
  Task_130951_Desc = {
    Text = "Pasar \"Días ordinarios\" en dificultad locura"
  },
  Task_130952_Desc = {
    Text = "Pasar cualquier dificultad de \"Tormenta de Trueno\""
  },
  Task_130953_Desc = {
    Text = "Pasar \"Descubrimiento de compañero\" en dificultad locura"
  },
  Task_130954_Desc = {
    Text = "Mosk y el mar · Reino"
  },
  Task_130956_Desc = {
    Text = "Completar todos los logros de \"Mosk y el mar·Superar\""
  },
  Task_130957_Desc = {
    Text = "Pasar cualquier dificultad de \"Gran·Remolino\""
  },
  Task_130958_Desc = {
    Text = "Obtener Mosk cuando iluminar 6"
  },
  Task_130958_Name = {
    Text = "Obtener Mosk cuando iluminar 6"
  },
  Task_130958_UnlockCondDesc = {
    Text = "Actividad @despertador Mosk Paquete de Iluminación 2"
  },
  Task_130959_Desc = {
    Text = "Pasar cualquier dificultad de \"Gran·Remolino\""
  },
  Task_130960_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_130961_Desc = {
    Text = "Mosk y el Mar · Superar"
  },
  Task_130962_Desc = {
    Text = "Pasar cualquier dificultad de \"Camino de regreso\""
  },
  Task_130963_Desc = {
    Text = "Pasar la Inmersión en la conciencia\"Adicción\""
  },
  Task_130964_Desc = {
    Text = "Usa un Cuerpo Despertado del Reino del Caos para ganar 2 veces en \"Mosk y Mar\""
  },
  Task_130965_Desc = {
    Text = "Pasar\"Un día ordinario\"en cualquier dificultad"
  },
  Task_130966_Desc = {
    Text = "Pasar cualquier dificultad de \"Momento de zarpar\""
  },
  Task_130967_Desc = {
    Text = "Pasar cualquier dificultad de \"Camino de regreso\""
  },
  Task_130968_Desc = {
    Text = "Pasar cualquier dificultad de \"Descubrimiento de Compañeros\""
  },
  Task_130970_Desc = {
    Text = "Despertar Espiritual 2 al obtener a Mosk"
  },
  Task_130970_Name = {
    Text = "Despertar Espiritual 2 al obtener a Mosk"
  },
  Task_130970_UnlockCondDesc = {
    Text = "Actividad @despertador Mosk Paquete de Iluminación 2"
  },
  Task_130971_Desc = {
    Text = "Usa un Despertado de Carne y sangre para ganar 1 vez en \"Mosk y mar\""
  },
  Task_130972_Desc = {
    Text = "Pasar cualquier dificultad de \"Tormenta de Trueno\""
  },
  Task_130973_Desc = {
    Text = "Pasar \"Tesoro a la deriva\" en dificultad locura"
  },
  Task_130974_Desc = {
    Text = "Pasar \"Momento de salida al mar\" en dificultad locura"
  },
  Task_130975_Desc = {
    Text = "La tasa de sincronización de Mosk alcanza el nivel 10"
  },
  Task_130976_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_130977_Desc = {
    Text = "Pasar cualquier dificultad de \"Descubrimiento de Compañeros\""
  },
  Task_130978_Desc = {
    Text = "Usa un Despertado del Reino Aequor para ganar 1 vez en \"Mosk y el mar\""
  },
  Task_130979_Desc = {
    Text = "Pasar \"Tormenta retumbante\" en dificultad locura"
  },
  Task_130980_Desc = {
    Text = "Usa un Cuerpo Despertado del Reino del Caos para ganar 1 vez en \"Mosk y el mar\""
  },
  Task_130981_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_130982_Desc = {
    Text = "Pasar \"Camino de regreso\" en dificultad locura"
  },
  Task_130983_Desc = {
    Text = "Usa un Despertado Ultra Reino para ganar 2 veces en \"Mosk y Mar\""
  },
  Task_130984_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_130985_Desc = {
    Text = "Pasar cualquier dificultad de \"Momento de zarpar\""
  },
  Task_130986_Desc = {
    Text = "Usa un Despertado del Reino Aequor para ganar 2 veces en \"Mosk y mar\""
  },
  Task_130987_Desc = {
    Text = "Usa un Despertado de Carne y sangre para ganar 2 veces en \"Mosk y mar\""
  },
  Task_130988_Desc = {
    Text = "Pasar cualquier dificultad de \"Tesoros a la deriva\""
  },
  Task_130989_Desc = {
    Text = "Usa un Despertado Ultra Reino para ganar 1 vez en \"Mosk y el Mar\""
  },
  Task_130990_Desc = {
    Text = "Pasar\"Un día ordinario\"en cualquier dificultad"
  },
  Task_130991_Desc = {
    Text = "Pasar cualquier dificultad de \"Tesoros a la deriva\""
  },
  Task_130992_Desc = {
    Text = "Mosk y el mar·Locura"
  },
  Task_131106_Desc = {
    Text = "Detener Nefruri"
  },
  Task_131106_Name = {Text = "Objetivo"},
  Task_131172_Desc = {
    Text = "Destino Conjugado·Exclusivo temporal"
  },
  Task_131371_Desc = {
    Text = "Completar 2 pruebas semanales"
  },
  Task_131372_Desc = {
    Text = "Despertar acumulado 30 veces"
  },
  Task_131373_Desc = {
    Text = "Despertar acumulado 30 veces"
  },
  Task_131374_Desc = {
    Text = "Consumir 1500 puntos de Morfina"
  },
  Task_131375_Desc = {
    Text = "Completa todas las tareas de la Prueba Semanal de 1 semana"
  },
  Task_131376_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_131377_Desc = {
    Text = "Completar 20 envíos"
  },
  Task_131378_Desc = {
    Text = "Completa todas las tareas de la Prueba Semanal de 1 semana"
  },
  Task_131379_Desc = {
    Text = "Completar 2 pruebas semanales"
  },
  Task_131380_Desc = {
    Text = "Completar 20 envíos"
  },
  Task_131381_Desc = {
    Text = "Pasar 1 vez por Existencia Trascendental"
  },
  Task_131382_Desc = {
    Text = "Consumir 1500 puntos de Morfina"
  },
  Task_131383_Desc = {
    Text = "Pasar 1 vez por Existencia Trascendental"
  },
  Task_131384_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_131385_Desc = {
    Text = "Pasar 1 vez el nivel de prueba de Ryker"
  },
  Task_131386_Desc = {
    Text = "Pasar 1 vez el nivel de prueba de Ryker"
  },
  Task_131450_Desc = {
    Text = "Derrota a 60 despertados en la fase de duelo"
  },
  Task_131451_Desc = {
    Text = "Derrota a 36 despertados en la fase de duelo"
  },
  Task_131452_Desc = {
    Text = "En el modo de pregrupo, consigue 10 victorias"
  },
  Task_131453_Desc = {
    Text = "Jugar 740 veces en la Fase de Duelo"
  },
  Task_131454_Desc = {
    Text = "Liberar Exaltar 108 veces en Fase de Duelo"
  },
  Task_131455_Desc = {
    Text = "Liberar Exaltar 192 veces en Fase de Duelo"
  },
  Task_131456_Desc = {
    Text = "Liberar la exaltación 60 veces en la fase de duelo"
  },
  Task_131457_Desc = {
    Text = "Derrotar a 111 Despertados en la Fase de Duelo"
  },
  Task_131458_Desc = {
    Text = "Jugar 300 veces en la fase de duelo"
  },
  Task_131459_Desc = {
    Text = "Juega 480 cartas en la fase de duelo"
  },
  Task_131460_Desc = {
    Text = "Jugar 320 veces en la Fase de Duelo"
  },
  Task_131461_Desc = {
    Text = "Derrota a 6 Despertados en la Fase de Duelo"
  },
  Task_131462_Desc = {
    Text = "Derrota a 129 Despertados en la Fase de Duelo"
  },
  Task_131463_Desc = {
    Text = "Liberar la exaltación 102 veces en la fase de duelo"
  },
  Task_131464_Desc = {
    Text = "Jugar cartas 100 veces en la fase de duelo"
  },
  Task_131465_Desc = {
    Text = "Liberar la exaltación 66 veces en la fase de duelo"
  },
  Task_131466_Desc = {
    Text = "Derrota a 12 Despertados en la Fase de Duelo"
  },
  Task_131467_Desc = {
    Text = "Obtén un total de 45 victorias en la fase de duelo"
  },
  Task_131468_Desc = {
    Text = "Liberar Exaltar 54 veces en la Fase de Duelo"
  },
  Task_131469_Desc = {
    Text = "Liberar exaltar 240 veces en la fase de duelo"
  },
  Task_131470_Desc = {
    Text = "Derrota a 99 Despertados en la Fase de Duelo"
  },
  Task_131471_Desc = {
    Text = "Derrota a 87 despertados en la fase de duelo"
  },
  Task_131472_Desc = {
    Text = "En el modo de selección de rueda, juega otra partida y derrota al oponente 1 vez"
  },
  Task_131473_Desc = {
    Text = "Derrota a 30 Despertados en la Fase de Duelo"
  },
  Task_131474_Desc = {
    Text = "En modo de pregrupo, 1 vez con dos victorias consecutivas"
  },
  Task_131475_Desc = {
    Text = "En el modo de selección de rueda, obtén 2 victorias"
  },
  Task_131476_Desc = {
    Text = "Liberar Exaltar 156 veces en Fase de Duelo"
  },
  Task_131477_Desc = {
    Text = "En el modo de selección de rueda, logra 6 victorias"
  },
  Task_131478_Desc = {
    Text = "Jugar 160 veces en la fase de duelo"
  },
  Task_131479_Desc = {
    Text = "Derrota a 135 Despertados en la Fase de Duelo"
  },
  Task_131480_Desc = {
    Text = "Jugar 880 veces en la fase de duelo"
  },
  Task_131481_Desc = {
    Text = "Liberar exaltación 132 veces en la fase de duelo"
  },
  Task_131482_Desc = {
    Text = "Liberar exaltar 204 veces en la fase de duelo"
  },
  Task_131483_Desc = {
    Text = "En el modo de pregrupo, obtén 4 victorias"
  },
  Task_131484_Desc = {
    Text = "Liberar Exaltar 144 veces en la Fase de Duelo"
  },
  Task_131485_Desc = {
    Text = "Jugar 240 veces en Fase de Duelo"
  },
  Task_131486_Desc = {
    Text = "Jugar 940 veces en la fase de duelo"
  },
  Task_131487_Desc = {
    Text = "Liberar la exaltación 210 veces en la fase de duelo"
  },
  Task_131488_Desc = {
    Text = "Liberar Exaltar 174 veces en la Fase de Duelo"
  },
  Task_131489_Desc = {
    Text = "Derrota a 54 Despertados en la Fase de Duelo"
  },
  Task_131490_Desc = {
    Text = "Derrota a 21 Despertados en la Fase de Duelo"
  },
  Task_131491_Desc = {
    Text = "Jugar 180 cartas en Fase de Duelo"
  },
  Task_131492_Desc = {
    Text = "Prueba de Nobleza"
  },
  Task_131493_Desc = {
    Text = "Jugar 400 veces en la Fase de Duelo"
  },
  Task_131494_Desc = {
    Text = "Derrota a 57 Despertados en la Fase de Duelo"
  },
  Task_131495_Desc = {
    Text = "En el modo de selección de rueda, obtén 8 victorias"
  },
  Task_131496_Desc = {
    Text = "Derrota a 81 Despertados en la Fase de Duelo"
  },
  Task_131497_Desc = {
    Text = "Derrotar a 93 Despertados en la Fase de Duelo"
  },
  Task_131498_Desc = {
    Text = "Derrota a 120 Despertados en la Fase de Duelo"
  },
  Task_131499_Desc = {
    Text = "Liberar la exaltación 30 veces en la fase de duelo"
  },
  Task_131500_Desc = {
    Text = "Jugar 220 veces en la fase de duelo"
  },
  Task_131501_Desc = {
    Text = "Liberar Exaltar 264 veces en Fase de Duelo"
  },
  Task_131502_Desc = {
    Text = "Derrota a 102 Despertados en la Fase de Duelo"
  },
  Task_131503_Desc = {
    Text = "Juega 140 veces en Fase de Duelo"
  },
  Task_131504_Desc = {
    Text = "Liberar exaltación 96 veces en la fase de duelo"
  },
  Task_131505_Desc = {
    Text = "En el modo de pregrupo, juega otra partida y derrota al oponente 1 vez"
  },
  Task_131506_Desc = {
    Text = "Liberar la exaltación 78 veces en la fase de duelo"
  },
  Task_131507_Desc = {
    Text = "Jugar 1000 cartas en la fase de duelo"
  },
  Task_131508_Desc = {
    Text = "Liberar Exaltar 90 veces en la Fase de Duelo"
  },
  Task_131509_Desc = {
    Text = "Derrota a 132 Despertados en la Fase de Duelo"
  },
  Task_131510_Desc = {
    Text = "Derrota a 126 despertados en la fase de duelo"
  },
  Task_131511_Desc = {
    Text = "Derrota a 9 Despertados en la Fase de Duelo"
  },
  Task_131512_Desc = {
    Text = "Liberar Exaltar 168 veces en Fase de Duelo"
  },
  Task_131513_Desc = {
    Text = "Liberar Exaltar 162 veces en la Fase de Duelo"
  },
  Task_131514_Desc = {
    Text = "Liberar Exaltar 222 veces en la Fase de Duelo"
  },
  Task_131515_Desc = {
    Text = "Prueba de umbral"
  },
  Task_131516_Desc = {
    Text = "Jugar 380 veces en la fase de duelo"
  },
  Task_131517_Desc = {
    Text = "Jugar 660 veces en la fase de duelo"
  },
  Task_131518_Desc = {
    Text = "Liberar exaltar 114 veces en la fase de duelo"
  },
  Task_131519_Desc = {
    Text = "Liberar exaltación 120 veces en la fase de duelo"
  },
  Task_131520_Desc = {
    Text = "Derrotar a 144 Despertados en la Fase de Duelo"
  },
  Task_131521_Desc = {
    Text = "Derrota a 24 Despertados en la Fase de Duelo"
  },
  Task_131522_Desc = {
    Text = "Derrota a 42 Despertados en la Fase de Duelo"
  },
  Task_131523_Desc = {
    Text = "Jugar 460 veces en Fase de Duelo"
  },
  Task_131524_Desc = {
    Text = "Liberar exaltación 180 veces en la fase de duelo"
  },
  Task_131525_Desc = {
    Text = "Jugar 520 veces en la Fase de Duelo"
  },
  Task_131526_Desc = {
    Text = "Jugar 840 veces en la fase de duelo"
  },
  Task_131527_Desc = {
    Text = "Derrota a 69 despertados en la fase de duelo"
  },
  Task_131528_Desc = {
    Text = "Jugar 720 veces en la Fase de Duelo"
  },
  Task_131529_Desc = {
    Text = "Derrotar a 33 despertadores en la fase de duelo"
  },
  Task_131530_Desc = {
    Text = "Derrota a 39 Despertados en la Fase de Duelo"
  },
  Task_131531_Desc = {
    Text = "Jugar 860 veces en la Fase de Duelo"
  },
  Task_131532_Desc = {
    Text = "Juega 560 cartas en la fase de duelo"
  },
  Task_131533_Desc = {
    Text = "Jugar 600 veces en la Fase de Duelo"
  },
  Task_131534_Desc = {
    Text = "Haz clic en los avatares en la Fase de Duelo para enviar cualquier expresión a 3 oponentes"
  },
  Task_131535_Desc = {
    Text = "Derrota a 66 despertados en la fase de duelo"
  },
  Task_131536_Desc = {
    Text = "Jugar 200 veces en la Fase de Duelo"
  },
  Task_131537_Desc = {
    Text = "En modo de selección de rueda, logra 1 victoria"
  },
  Task_131538_Desc = {
    Text = "Liberar Exaltar 234 veces en la Fase de Duelo"
  },
  Task_131539_Desc = {
    Text = "Jugar 820 cartas en la fase de duelo"
  },
  Task_131540_Desc = {
    Text = "Liberar la exaltación 18 veces en la fase de duelo"
  },
  Task_131541_Desc = {
    Text = "Derrota a 63 despertados en la fase de duelo"
  },
  Task_131542_Desc = {
    Text = "Liberar Exaltar 258 veces en Fase de Duelo"
  },
  Task_131543_Desc = {
    Text = "¡Genial al oponente 1 vez después de terminar la confrontación de Fase de Duelo"
  },
  Task_131544_Desc = {
    Text = "Obtén un total de 25 victorias en la fase de duelo"
  },
  Task_131545_Desc = {
    Text = "Derrota a 27 Despertados en la Fase de Duelo"
  },
  Task_131546_Desc = {
    Text = "Derrota a 18 Despertados en la Fase de Duelo"
  },
  Task_131547_Desc = {
    Text = "Derrotar a 150 Despertados en la Fase de Duelo"
  },
  Task_131548_Desc = {
    Text = "Liberar la exaltación 48 veces en la fase de duelo"
  },
  Task_131549_Desc = {
    Text = "Juega 20 veces en la fase de duelo"
  },
  Task_131550_Desc = {
    Text = "Liberar 36 exaltaciones en la fase de duelo"
  },
  Task_131551_Desc = {
    Text = "Derrota a 15 Despertados en la Fase de Duelo"
  },
  Task_131552_Desc = {
    Text = "Derrota a 84 Despertados en la Fase de Duelo"
  },
  Task_131553_Desc = {
    Text = "Jugar 280 veces en la fase de duelo"
  },
  Task_131554_Desc = {
    Text = "Liberar la exaltación 72 veces en la fase de duelo"
  },
  Task_131555_Desc = {
    Text = "Derrotar a 108 Despertados en la Fase de Duelo"
  },
  Task_131556_Desc = {
    Text = "Liberar Exaltar 246 veces en Fase de Duelo"
  },
  Task_131557_Desc = {
    Text = "Jugar 700 cartas en la fase de duelo"
  },
  Task_131558_Desc = {
    Text = "Obtén 35 victorias acumuladas en la fase de duelo"
  },
  Task_131559_Desc = {
    Text = "Obtén un total de 50 victorias en Fase de Duelo"
  },
  Task_131560_Desc = {
    Text = "Derrota a 3 despertadores en la fase de duelo"
  },
  Task_131561_Desc = {
    Text = "Derrota a 75 despertados en la fase de duelo"
  },
  Task_131562_Desc = {
    Text = "Derrota a 51 Despertados en la Fase de Duelo"
  },
  Task_131563_Desc = {
    Text = "Jugar 120 cartas en la fase de duelo"
  },
  Task_131564_Desc = {
    Text = "Derrota a 78 Despertados en la Fase de Duelo"
  },
  Task_131565_Desc = {
    Text = "Derrotar a 138 Despertados en la Fase de Duelo"
  },
  Task_131566_Desc = {
    Text = "Derrota a 90 despertados en la fase de duelo"
  },
  Task_131567_Desc = {
    Text = "Prueba de secretos"
  },
  Task_131568_Desc = {
    Text = "En el modo de pregrupo, logra 6 victorias"
  },
  Task_131569_Desc = {
    Text = "En el modo de pregrupo, obtén 8 victorias"
  },
  Task_131570_Desc = {
    Text = "Derrota a 117 Despertados en la Fase de Duelo"
  },
  Task_131571_Desc = {
    Text = "Obtén un total de 40 victorias en Fase de Duelo"
  },
  Task_131572_Desc = {
    Text = "Liberar exaltación 126 veces en la fase de duelo"
  },
  Task_131573_Desc = {
    Text = "Jugar 760 veces en la fase de duelo"
  },
  Task_131574_Desc = {
    Text = "Liberar exaltación 270 veces en la fase de duelo"
  },
  Task_131575_Desc = {
    Text = "En el modo de pregrupo, logra 1 victoria"
  },
  Task_131576_Desc = {
    Text = "Liberar la exaltación 84 veces en la fase de duelo"
  },
  Task_131577_Desc = {
    Text = "Liberar la exaltación 294 veces en la fase de duelo"
  },
  Task_131578_Desc = {
    Text = "Obtén un total de 30 victorias en la fase de duelo"
  },
  Task_131579_Desc = {
    Text = "Jugar 960 cartas en la Fase de Duelo"
  },
  Task_131580_Desc = {
    Text = "Jugar 260 veces en la fase de duelo"
  },
  Task_131581_Desc = {
    Text = "Liberar Exaltar 42 veces en la Fase de Duelo"
  },
  Task_131582_Desc = {
    Text = "Derrota a 96 despertados en la fase de duelo"
  },
  Task_131583_Desc = {
    Text = "Liberar la exaltación 228 veces en la fase de duelo"
  },
  Task_131584_Desc = {
    Text = "Juega 40 cartas en la fase de duelo"
  },
  Task_131585_Desc = {
    Text = "Jugar 800 veces en la Fase de Duelo"
  },
  Task_131586_Desc = {
    Text = "Juega 580 veces en la Fase de Duelo"
  },
  Task_131587_Desc = {
    Text = "En la fase de duelo, libera el estallido de locura 150 veces"
  },
  Task_131588_Desc = {
    Text = "Derrota a 114 Despertados en la Fase de Duelo"
  },
  Task_131589_Desc = {
    Text = "Jugar 780 veces en la fase de duelo"
  },
  Task_131590_Desc = {
    Text = "Liberar Exaltar 24 veces en la Fase de Duelo"
  },
  Task_131591_Desc = {
    Text = "Liberar la explosión de alienación 216 veces en la fase de duelo"
  },
  Task_131592_Desc = {
    Text = "Liberar exaltación 276 veces en la fase de duelo"
  },
  Task_131593_Desc = {
    Text = "Jugar 500 veces en la Fase de Duelo"
  },
  Task_131594_Desc = {
    Text = "Derrotar a 147 Despertados en la Fase de Duelo"
  },
  Task_131595_Desc = {
    Text = "En el modo de pregrupo, obtén 2 victorias"
  },
  Task_131596_Desc = {
    Text = "Derrota a 72 despertados en la fase de duelo"
  },
  Task_131597_Desc = {
    Text = "Jugar 640 veces en Fase de Duelo"
  },
  Task_131598_Desc = {
    Text = "Derrota a 105 Despertados en la Fase de Duelo"
  },
  Task_131599_Desc = {
    Text = "Liberar explosión de alienación 300 veces en la fase de duelo"
  },
  Task_131600_Desc = {
    Text = "Derrota a 48 Despertados en la Fase de Duelo"
  },
  Task_131601_Desc = {
    Text = "Jugar 920 veces en la fase de duelo"
  },
  Task_131602_Desc = {
    Text = "Juega 60 cartas en Fase de Duelo"
  },
  Task_131603_Desc = {
    Text = "Jugar 360 cartas en fase de duelo"
  },
  Task_131604_Desc = {
    Text = "Liberar la exaltación 282 veces en la fase de duelo"
  },
  Task_131605_Desc = {
    Text = "Jugar 440 veces en la fase de duelo"
  },
  Task_131606_Desc = {
    Text = "Derrotar a 123 Despertados en la Fase de Duelo"
  },
  Task_131607_Desc = {
    Text = "Liberar Exaltar 198 veces en la Fase de Duelo"
  },
  Task_131608_Desc = {
    Text = "Jugar 680 veces en la Fase de Duelo"
  },
  Task_131609_Desc = {
    Text = "Derrota a 45 despertados en la fase de duelo"
  },
  Task_131610_Desc = {
    Text = "En el modo de selección de rueda, gana 2 veces de manera consecutiva"
  },
  Task_131611_Desc = {
    Text = "Liberar Exaltar 186 veces en la Fase de Duelo"
  },
  Task_131612_Desc = {
    Text = "Liberar exaltar 6 veces en la fase de duelo"
  },
  Task_131613_Desc = {
    Text = "Jugar 620 veces en la Fase de Duelo"
  },
  Task_131614_Desc = {
    Text = "En modo de selección de rueda, gana 2 veces consecutivas 1 vez"
  },
  Task_131615_Desc = {
    Text = "Jugar 900 veces en la Fase de Duelo"
  },
  Task_131616_Desc = {
    Text = "Liberar Exaltar 252 veces en la Fase de Duelo"
  },
  Task_131617_Desc = {
    Text = "Jugar 980 cartas en la fase de duelo"
  },
  Task_131618_Desc = {
    Text = "Derrota a 141 Despertados en la Fase de Duelo"
  },
  Task_131619_Desc = {
    Text = "Liberar Exaltar 288 veces en Fase de Duelo"
  },
  Task_131620_Desc = {
    Text = "Jugar 420 cartas en la fase de duelo"
  },
  Task_131621_Desc = {
    Text = "En el modo de selección de rueda, consigue 10 victorias"
  },
  Task_131622_Desc = {
    Text = "Jugar 340 cartas en la fase de duelo"
  },
  Task_131623_Desc = {
    Text = "En el modo de selección de rueda, obtén 4 victorias"
  },
  Task_131624_Desc = {
    Text = "Juega 80 veces en la fase de duelo"
  },
  Task_131625_Desc = {
    Text = "En el modo de pregrupo, logra 2 victorias consecutivas"
  },
  Task_131626_Desc = {
    Text = "Jugar 540 veces en la Fase de Duelo"
  },
  Task_131627_Desc = {
    Text = "Liberar Exaltar 138 veces en la Fase de Duelo"
  },
  Task_131628_Desc = {
    Text = "Liberar exaltación 12 veces en la fase de duelo"
  },
  Task_131768_Desc = {
    Text = "Completar Inmersión en la conciencia\"Adicción\""
  },
  Task_131768_Name = {Text = "¡Pío!"},
  Task_131801_Name = {
    Text = "La actividad de réplica de Mi turno ha finalizado"
  },
  Task_131891_Desc = {
    Text = "Memoria eterna: Exclusivo Limitado"
  },
  Task_131892_Desc = {
    Text = "Memoria eterna V"
  },
  Task_131893_Desc = {
    Text = "Memoria eterna VII"
  },
  Task_131894_Desc = {
    Text = "Memoria eterna II"
  },
  Task_131895_Desc = {
    Text = "Memoria eterna I"
  },
  Task_131896_Desc = {
    Text = "Memoria eterna: Gratis"
  },
  Task_131897_Desc = {
    Text = "Memoria eterna III"
  },
  Task_131898_Desc = {
    Text = "Memoria eterna IV"
  },
  Task_131899_Desc = {
    Text = "Memoria eterna VI"
  },
  Task_132335_Desc = {
    Text = "Pasar Inmersión en la conciencia \"Día de la coronación\""
  },
  Task_132454_Desc = {
    Text = "Logra 10 victorias en esta temporada"
  },
  Task_132454_Name = {
    Text = "10 victorias"
  },
  Task_132455_Desc = {
    Text = "Logra 3 victorias en esta temporada"
  },
  Task_132455_Name = {
    Text = "3 victorias"
  },
  Task_132456_Desc = {
    Text = "Logra 6 victorias en esta temporada"
  },
  Task_132456_Name = {
    Text = "6 victorias"
  },
  Task_132457_Desc = {
    Text = "Logra 1 victoria en esta temporada"
  },
  Task_132457_Name = {Text = "1 victoria"},
  Task_132689_Desc = {
    Text = "Iniciar sesión en un dispositivo PC"
  },
  Task_132690_Desc = {
    Text = "Extrae Líquido de Origen de Núcleo de Plata una vez a través de Móvil"
  },
  Task_132691_Desc = {
    Text = "Extrae Líquido de Origen de Núcleo de Plata una vez a través de PC"
  },
  Task_132692_Desc = {
    Text = "Iniciar sesión en dispositivos móviles"
  },
  Task_132874_Desc = {
    Text = "Derrota a un Líder de Fase 3"
  },
  Task_132875_Desc = {
    Text = "Gana 5 veces"
  },
  Task_132876_Desc = {
    Text = "Gana 5 veces"
  },
  Task_132877_Desc = {
    Text = "Supera P-Dive 3 veces"
  },
  Task_132909_Desc = {
    Text = "Pasar 1 vez el nivel de prueba de Arachne"
  },
  Task_132910_Desc = {
    Text = "Completa 15 Envíos"
  },
  Task_132911_Desc = {
    Text = "Completa cualquier misión de temporada"
  },
  Task_132912_Desc = {
    Text = "Juega un total de 300 cartas"
  },
  Task_132913_Desc = {
    Text = "Completa cualquier misión de temporada"
  },
  Task_132914_Desc = {
    Text = "Despertar 30 veces"
  },
  Task_132915_Desc = {
    Text = "Completar 2 pruebas semanales"
  },
  Task_132916_Desc = {
    Text = "Pasar 1 vez el nivel de prueba de Arachne"
  },
  Task_132917_Desc = {
    Text = "Completa 15 Envíos"
  },
  Task_132918_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_132919_Desc = {
    Text = "Completar 2 pruebas semanales"
  },
  Task_132920_Desc = {
    Text = "La actividad Semanal alcanza 1000"
  },
  Task_132921_Desc = {
    Text = "La actividad Semanal alcanza 1000"
  },
  Task_132922_Desc = {
    Text = "Juega un total de 300 cartas"
  },
  Task_132923_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_132924_Desc = {
    Text = "Despertar 30 veces"
  },
  Task_132928_Desc = {
    Text = "Completar todas las tareas anteriores"
  },
  Task_132929_Desc = {
    Text = "Consumir Morfina 1800 puntos"
  },
  Task_132930_Desc = {
    Text = "Completar todas las tareas de prueba semanales de 1 semana"
  },
  Task_132931_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_132932_Desc = {
    Text = "Completar 20 envíos"
  },
  Task_132933_Desc = {
    Text = "Los Puntos de Entrenamiento de la Zona Prohibida de Catástrofe de Fusión alcanzan 100"
  },
  Task_133297_Desc = {
    Text = "Supera el Mundo de Sueños Extraños \"Conquista de la Cocina\""
  },
  Task_133297_Name = {
    Text = "¡Regocíjate! ¡Enfurécete! ¡Llora!"
  },
  Task_133302_Desc = {
    Text = "Los iones activos refinados alcanzan 1000"
  },
  Task_133303_Desc = {
    Text = "Usar asistencia 3 veces"
  },
  Task_133304_Desc = {
    Text = "Los iones activos refinados alcanzan 1000"
  },
  Task_133305_Desc = {
    Text = "Juega un total de 300 cartas"
  },
  Task_133306_Desc = {
    Text = "Completar 2 pruebas semanales"
  },
  Task_133307_Desc = {
    Text = "Completar 2 pruebas semanales"
  },
  Task_133308_Desc = {
    Text = "Juega un total de 300 cartas"
  },
  Task_133309_Desc = {
    Text = "Despertar 30 veces"
  },
  Task_133310_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_133311_Desc = {
    Text = "Completa cualquier misión de temporada"
  },
  Task_133312_Desc = {
    Text = "Despertar 30 veces"
  },
  Task_133313_Desc = {
    Text = "Completa 15 Envíos"
  },
  Task_133314_Desc = {
    Text = "Completa cualquier misión de temporada"
  },
  Task_133315_Desc = {
    Text = "Usar asistencia 3 veces"
  },
  Task_133316_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_133317_Desc = {
    Text = "Completa 15 Envíos"
  },
  Task_133940_Desc = {
    Text = "Da un Elogio a un Alumno una vez"
  },
  Task_133940_Name = {
    Text = "Me gusta de amigos"
  },
  Task_133941_Desc = {
    Text = "Consume 180 menofín"
  },
  Task_133941_Name = {
    Text = "Consumir energía"
  },
  Task_133943_Desc = {
    Text = "Juega 50 cartas"
  },
  Task_133943_Name = {
    Text = "Entrenamiento diario"
  },
  Task_133944_Desc = {
    Text = "Ejecutar 3 asignaciones"
  },
  Task_133944_Name = {Text = "Asignar"},
  Task_133945_Desc = {
    Text = "Completa 50 Transcripciones del pacto"
  },
  Task_133945_Name = {
    Text = "Transcripción del pacto"
  },
  Task_133946_Desc = {
    Text = "Completa una existencia trascendental"
  },
  Task_133946_Name = {
    Text = "Jefe semanal"
  },
  Task_133947_Desc = {
    Text = "Realiza 20 Ceremonias de Despertar"
  },
  Task_133947_Name = {
    Text = "Robar carta"
  },
  Task_133948_Desc = {
    Text = "Consume 1500 Morfina"
  },
  Task_133948_Name = {
    Text = "Consumir energía"
  },
  Task_133949_Desc = {
    Text = "Consume 1 000 000 Rosa Dorada"
  },
  Task_133949_Name = {Text = "Derrochar"},
  Task_134074_Desc = {
    Text = "Completa el evento de investigación\"@1@2\""
  },
  Task_134074_Desc2 = {
    Text = "Completar el evento de investigación \"Teatro del Tejido del Destino\""
  },
  Task_134074_Name2 = {
    Text = "Protagonista del destino"
  },
  Task_134075_Desc = {
    Text = "Completar el evento de investigación \"Teatro del Tejido del Destino\" en dificultad difícil"
  },
  Task_134075_Name = {
    Text = "Protagonista del destino · Difícil"
  },
  Task_134095_Desc = {
    Text = "Resonancia 3 veces en el evento de investigación \"@1@2\""
  },
  Task_134095_Desc2 = {
    Text = "Resonancia 3 veces en el evento de investigación \"Teatro del Tejido del Destino\""
  },
  Task_134095_Name2 = {
    Text = "Eco de obediencia"
  },
  Task_134096_Desc = {
    Text = "Resonancia 10 veces en el evento de investigación \"@1@2\""
  },
  Task_134096_Desc2 = {
    Text = "Resonancia 10 veces en el evento de investigación \"Teatro del Tejido del Destino\""
  },
  Task_134096_Name2 = {
    Text = "Eco de obediencia IV"
  },
  Task_134097_Desc = {
    Text = "Resonancia 9 veces en el evento de investigación \"@1@2\""
  },
  Task_134097_Desc2 = {
    Text = "Resonancia 9 veces en el evento de investigación \"Teatro del Tejido del Destino\""
  },
  Task_134097_Name2 = {
    Text = "Eco de obediencia III"
  },
  Task_134098_Desc = {
    Text = "Resonancia 6 veces en el evento de investigación \"@1@2\""
  },
  Task_134098_Desc2 = {
    Text = "Resonancia 6 veces en el evento de investigación \"Teatro del Tejido del Destino\""
  },
  Task_134098_Name2 = {
    Text = "Eco de obediencia II"
  },
  Task_134099_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_134099_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_134121_Desc = {
    Text = "Caraboo alcanza Desarrollo de la personalidad 12"
  },
  Task_134122_Desc = {
    Text = "Caecus alcanza Desarrollo de la personalidad 12"
  },
  Task_134123_Desc = {
    Text = "Faros alcanza Desarrollo de la personalidad 12"
  },
  Task_134124_Desc = {
    Text = "Mouchette alcanza Desarrollo de la personalidad 12"
  },
  Task_134125_Desc = {
    Text = "Saya alcanza Desarrollo de la personalidad 12"
  },
  Task_134127_Desc = {
    Text = "Thais alcanza Desarrollo de la personalidad 12"
  },
  Task_134129_Desc = {
    Text = "Helot alcanza Desarrollo de la personalidad 12"
  },
  Task_134130_Desc = {
    Text = "Tawil alcanza Desarrollo de la personalidad 12"
  },
  Task_134131_Desc = {
    Text = "Pollux alcanza Desarrollo de la personalidad 12"
  },
  Task_134132_Desc = {
    Text = "24\" alcanza Desarrollo de la personalidad 12"
  },
  Task_134134_Desc = {
    Text = "Uvhash alcanza Desarrollo de la personalidad 12"
  },
  Task_134135_Desc = {
    Text = "Dama de las profundidades del Origen alcanza Desarrollo de la personalidad 12"
  },
  Task_134136_Desc = {
    Text = "Doll: Infierno alcanza Desarrollo de la personalidad 12"
  },
  Task_134137_Desc = {
    Text = "Pickman alcanza Desarrollo de la personalidad 12"
  },
  Task_134138_Desc = {
    Text = "Pandia alcanza Desarrollo de la personalidad 12"
  },
  Task_134140_Desc = {
    Text = "Horla alcanza Desarrollo de la personalidad 12"
  },
  Task_134141_Desc = {
    Text = "Xu alcanza Desarrollo de la personalidad 12"
  },
  Task_134142_Desc = {
    Text = "Tinct alcanza Desarrollo de la personalidad 12"
  },
  Task_134143_Desc = {
    Text = "Katie Gula alcanza Desarrollo de la personalidad 12"
  },
  Task_134144_Desc = {
    Text = "Leigh alcanza Desarrollo de la personalidad 12"
  },
  Task_134145_Desc = {
    Text = "Murphy alcanza Desarrollo de la personalidad 12"
  },
  Task_134146_Desc = {
    Text = "Doresain alcanza Desarrollo de la personalidad 12"
  },
  Task_134148_Desc = {
    Text = "Corposant alcanza Desarrollo de la personalidad 12"
  },
  Task_134149_Desc = {
    Text = "Lily alcanza Desarrollo de la personalidad 12"
  },
  Task_134150_Desc = {
    Text = "Helot: Catena alcanza Desarrollo de la personalidad 12"
  },
  Task_134151_Desc = {
    Text = "Winkle alcanza Desarrollo de la personalidad 12"
  },
  Task_134152_Desc = {
    Text = "Hameln alcanza Desarrollo de la personalidad 12"
  },
  Task_134153_Desc = {
    Text = "Ryker alcanza Desarrollo de la personalidad 12"
  },
  Task_134154_Desc = {
    Text = "Sanga alcanza Desarrollo de la personalidad 12"
  },
  Task_134155_Desc = {
    Text = "Casiah alcanza Desarrollo de la personalidad 12"
  },
  Task_134156_Desc = {
    Text = "Castor alcanza Desarrollo de la personalidad 12"
  },
  Task_134157_Desc = {
    Text = "Mosk alcanza Desarrollo de la personalidad 12"
  },
  Task_134158_Desc = {
    Text = "Faint alcanza Desarrollo de la personalidad 12"
  },
  Task_134159_Desc = {
    Text = "Nautila alcanza Desarrollo de la personalidad 12"
  },
  Task_134160_Desc = {
    Text = "Agrippa alcanza Desarrollo de la personalidad 12"
  },
  Task_134161_Desc = {
    Text = "Jenkin alcanza Desarrollo de la personalidad 12"
  },
  Task_134162_Desc = {
    Text = "Salvador alcanza Desarrollo de la personalidad 12"
  },
  Task_134163_Desc = {
    Text = "Arachne alcanza el desarrollo de la personalidad 12"
  },
  Task_134164_Desc = {
    Text = "Daffodil alcanza Desarrollo de la personalidad 12"
  },
  Task_134165_Desc = {
    Text = "Celeste alcanza Desarrollo de la personalidad 12"
  },
  Task_134166_Desc = {
    Text = "Sorel alcanza Desarrollo de la personalidad 12"
  },
  Task_134167_Desc = {
    Text = "Goliath alcanza Desarrollo de la personalidad 12"
  },
  Task_134168_Desc = {
    Text = "Tulu alcanza Desarrollo de la personalidad 12"
  },
  Task_134169_Desc = {
    Text = "Clementine alcanza Desarrollo de la personalidad 12"
  },
  Task_134170_Desc = {
    Text = "Karen alcanza Desarrollo de la personalidad 12"
  },
  Task_134171_Desc = {
    Text = "Nymphaea alcanza Desarrollo de la personalidad 12"
  },
  Task_134172_Desc = {
    Text = "Wanda alcanza Desarrollo de la personalidad 12"
  },
  Task_134173_Desc = {
    Text = "Liz alcanza Desarrollo de la personalidad 12"
  },
  Task_134174_Desc = {
    Text = "Alva alcanza Desarrollo de la personalidad 12"
  },
  Task_134175_Desc = {
    Text = "Miryam alcanza Desarrollo de la personalidad 12"
  },
  Task_134394_Desc = {
    Text = "Inicio de sesión acumulado 6 días"
  },
  Task_134395_Desc = {
    Text = "Inicio de sesión acumulado 10 días"
  },
  Task_134396_Desc = {
    Text = "Inicio de sesión acumulado 16 días"
  },
  Task_134397_Desc = {
    Text = "Inicio de sesión acumulado 7 días"
  },
  Task_134398_Desc = {
    Text = "Inicio de sesión acumulado 15 días"
  },
  Task_134399_Desc = {
    Text = "Inicio de sesión acumulado 9 días"
  },
  Task_134400_Desc = {
    Text = "Inicio de sesión acumulado 4 días"
  },
  Task_134401_Desc = {
    Text = "Inicio de sesión acumulado 14 días"
  },
  Task_134402_Desc = {
    Text = "Inicio de sesión acumulado 5 días"
  },
  Task_134403_Desc = {
    Text = "Inicio de sesión acumulado 11 días"
  },
  Task_134404_Desc = {
    Text = "Inicio de sesión acumulado 13 días"
  },
  Task_134405_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_134406_Desc = {
    Text = "Inicio de sesión acumulado 2 días"
  },
  Task_134407_Desc = {
    Text = "Inicio de sesión acumulado 3 días"
  },
  Task_134408_Desc = {
    Text = "Inicio de sesión acumulado 8 días"
  },
  Task_134409_Desc = {
    Text = "Inicio de sesión acumulado 12 días"
  },
  Task_135038_Desc = {
    Text = "Iniciar sesión en el juego"
  },
  Task_135038_Name = {
    Text = "Iniciar sesión en el juego"
  },
  Task_137649_Desc = {
    Text = "Juega 150 cartas en esta temporada"
  },
  Task_137650_Desc = {
    Text = "Juega 150 cartas en esta temporada"
  },
  Task_138583_Desc = {
    Text = "Despertar 30 veces"
  },
  Task_138584_Desc = {
    Text = "Completa cualquier misión de temporada"
  },
  Task_138585_Desc = {
    Text = "Juega un total de 300 cartas"
  },
  Task_138586_Desc = {
    Text = "Usar asistencia 3 veces"
  },
  Task_138587_Desc = {
    Text = "Completar 2 pruebas semanales"
  },
  Task_138588_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_138589_Desc = {
    Text = "Despertar 30 veces"
  },
  Task_138590_Desc = {
    Text = "Completa 15 Envíos"
  },
  Task_138591_Desc = {
    Text = "Juega un total de 300 cartas"
  },
  Task_138592_Desc = {
    Text = "Usar asistencia 3 veces"
  },
  Task_138593_Desc = {
    Text = "Los iones activos refinados alcanzan 1000"
  },
  Task_138594_Desc = {
    Text = "Los iones activos refinados alcanzan 1000"
  },
  Task_138595_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_138596_Desc = {
    Text = "Completa cualquier misión de temporada"
  },
  Task_138597_Desc = {
    Text = "Completa 15 Envíos"
  },
  Task_138598_Desc = {
    Text = "Completar 2 pruebas semanales"
  },
  Task_138762_Desc = {
    Text = "Tras recibir \"Elegía que trasciende el destino\", derrota a Nevreya,\"la Red del Abandono\"."
  },
  Task_138762_Name = {
    Text = "Protagonista del destino·Oculto"
  },
  Task_139118_Desc = {
    Text = "Supera \"Conexión multidimensional – Semillas olvidadas de amor\""
  },
  Task_139119_Desc = {
    Text = "Completar todas las tareas anteriores"
  },
  Task_139121_Desc = {
    Text = "Despertar 1000 veces"
  },
  Task_139123_Desc = {
    Text = "Despertar 250 veces"
  },
  Task_139124_Desc = {
    Text = "Iniciar sesión durante 1 día"
  },
  Task_139125_Desc = {
    Text = "Pasar \"Operación de investigación – Capítulo Olvidado – Capítulo 4\" Modo Normal"
  },
  Task_139126_Desc = {
    Text = "Despertar 500 veces"
  },
  Task_139127_Desc = {
    Text = "Despertar 100 veces"
  },
  Task_139600_Desc = {
    Text = "Captura 1000000 veces en total"
  },
  Task_139614_Desc = {
    Text = "Captura 500000 veces en total"
  },
  Task_139618_Desc = {
    Text = "Captura 50 veces en total"
  },
  Task_139619_Desc = {
    Text = "Captura 1000000 veces en total"
  },
  Task_139626_Desc = {
    Text = "Captura 300000 veces en total"
  },
  Task_139629_Desc = {
    Text = "Captura 700000 veces en total"
  },
  Task_139646_Desc = {
    Text = "Registro de Capturas del Campus"
  },
  Task_139649_Desc = {
    Text = "Captura 100000 veces en total"
  },
  Task_139651_Desc = {
    Text = "Registro de Capturas Personal"
  },
  Task_139652_Desc = {
    Text = "Captura 100 veces en total"
  },
  Task_140087_Desc = {
    Text = "Pasar \"El Gato Más Grande\" 1 vez"
  },
  Task_140088_Desc = {
    Text = "Supera \"Fiebre del Oro Negro\" 1 vez"
  },
  Task_140089_Desc = {
    Text = "Pasar \"Resistencia al Arresto\" 10 veces"
  },
  Task_140090_Desc = {
    Text = "Pasar \"¡Atrápalos a Todos!\" 5 veces"
  },
  Task_140091_Desc = {
    Text = "Pasar \"Regresar con carga completa\" 5 veces"
  },
  Task_140092_Desc = {
    Text = "Pasar \"Resistencia al Arresto\" 1 vez"
  },
  Task_140093_Desc = {
    Text = "Pasar \"El Gato Más Grande\" 10 veces"
  },
  Task_140094_Desc = {
    Text = "Pasar \"Primer Cubo de Plata\" 5 veces"
  },
  Task_140095_Desc = {
    Text = "Supera \"Fiebre del Oro Negro\" 5 veces"
  },
  Task_140096_Desc = {
    Text = "Pasar \"Primer Cubo de Plata\" 1 vez"
  },
  Task_140097_Desc = {
    Text = "Pasar \"Regresar con carga completa\" 10 veces"
  },
  Task_140098_Desc = {
    Text = "Pasar \"Resistencia al Arresto\" 5 veces"
  },
  Task_140099_Desc = {
    Text = "Pasar \"El Gato Más Grande\" 5 veces"
  },
  Task_140100_Desc = {
    Text = "Pasar \"Regresar con carga completa\" 1 vez"
  },
  Task_140101_Desc = {
    Text = "Pasar \"¡Atrápalos a Todos!\" 10 veces"
  },
  Task_140102_Desc = {
    Text = "Pasar \"hazlo de nuevo\" 1 vez"
  },
  Task_140103_Desc = {
    Text = "Pasar \"hazlo de nuevo\" 10 veces"
  },
  Task_140104_Desc = {
    Text = "Pasar \"Primer Cubo de Plata\" 10 veces"
  },
  Task_140105_Desc = {
    Text = "Pasar \"¡Atrápalos a Todos!\" 1 vez"
  },
  Task_140106_Desc = {
    Text = "Pasar \"Fiebre del Oro Negro\" 10 veces"
  },
  Task_140107_Desc = {
    Text = "Pasar \"hazlo de nuevo\" 5 veces"
  },
  Task_140114_Desc = {
    Text = "Supera \"Conexión multidimensional – Semillas olvidadas de amor\""
  },
  Task_140115_Desc = {
    Text = "Completar todas las tareas anteriores"
  },
  Task_140116_Desc = {
    Text = "Iniciar sesión durante 1 día"
  },
  Task_140117_Desc = {
    Text = "Pasar \"Operación de investigación – Capítulo Olvidado – Capítulo 4\" Modo Normal"
  },
  Task_140189_Desc = {
    Text = "Se han extraído un total de 5000 prime de plata"
  },
  Task_140190_Desc = {
    Text = "Se han extraído un total de 20000 prime de plata"
  },
  Task_140191_Desc = {
    Text = "Se han extraído un total de 10000 prime de plata"
  },
  Task_140192_Desc = {
    Text = "Se han extraído un total de 30000 prime de plata"
  },
  Task_140306_Desc = {
    Text = "Pasar Conexión multidimensional \"Semillas olvidadas de amor\" en Dificultad alta"
  },
  Task_140306_Name = {
    Text = "El destino del errante · Dificultad"
  },
  Task_140307_Desc = {
    Text = "Pasar Conexión multidimensional \"Semillas olvidadas de amor\""
  },
  Task_140307_Name = {
    Text = "El destino del errante"
  },
  Task_140463_Desc = {
    Text = "Juega un total de 200 cartas"
  },
  Task_140464_Desc = {
    Text = "Completar 20 envíos"
  },
  Task_140465_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_140466_Desc = {
    Text = "Los iones activos refinados alcanzan 1000"
  },
  Task_140467_Desc = {
    Text = "Completar todas las tareas anteriores"
  },
  Task_140468_Desc = {
    Text = "Completa cualquier misión de temporada"
  },
  Task_141311_Desc = {
    Text = "Pasar la Inmersión en la conciencia \"Ebwynnos Evermore\""
  },
  Task_141312_Desc = {
    Text = "La Tasa de sincronización de Pontos alcanza el nivel 10"
  },
  Task_141313_Desc = {
    Text = "Ganar 1 vez en \"La Gran Cacería de la Casa\" usando un Despertado Ultra Reino"
  },
  Task_141314_Desc = {
    Text = "Pasar \"Bosque Oscuro\" en dificultad locura"
  },
  Task_141315_Desc = {
    Text = "Pasar \"Hidromiel y Mirra\" en cualquier dificultad"
  },
  Task_141316_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_141317_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_141318_Desc = {
    Text = "Pasar \"Soliloquio\" en cualquier dificultad"
  },
  Task_141319_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_141320_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_141321_Desc = {
    Text = "Ganar 2 veces en \"La Gran Cacería de la Casa\" usando un Despertado de Carne y sangre"
  },
  Task_141322_Desc = {
    Text = "Ganar 2 veces en \"La Gran Cacería de la Casa\" usando un Cuerpo Despertado del Reino del Caos"
  },
  Task_141323_Desc = {
    Text = "Ganar 1 vez en \"La Gran Cacería de la Casa\" usando un Despertado del Reino Aequor"
  },
  Task_141324_Desc = {
    Text = "La Gran Cacería de la Casa·Reino"
  },
  Task_141325_Desc = {
    Text = "Pasar \"El Silbato\" en dificultad locura"
  },
  Task_141326_Desc = {
    Text = "Pasar \"Juego del Depredador\" en cualquier dificultad"
  },
  Task_141327_Desc = {
    Text = "Pasar \"Hidromiel y Mirra\" en cualquier dificultad"
  },
  Task_141328_Desc = {
    Text = "Pasar \"Bosque Oscuro\" en cualquier dificultad"
  },
  Task_141329_Desc = {
    Text = "La Gran Cacería de la Casa·Locura"
  },
  Task_141330_Desc = {
    Text = "Pasar \"Dualismo\" en dificultad locura"
  },
  Task_141331_Desc = {
    Text = "Pasar \"Bosque Oscuro\" en cualquier dificultad"
  },
  Task_141332_Desc = {
    Text = "Pasar \"Hidromiel y Mirra\" en dificultad locura"
  },
  Task_141333_Desc = {
    Text = "Pasar \"Soliloquio\" en dificultad locura"
  },
  Task_141335_Desc = {
    Text = "Pasar \"Costilla y Cartílago\" en cualquier dificultad"
  },
  Task_141336_Desc = {
    Text = "Pasar \"Dualismo\" en cualquier dificultad"
  },
  Task_141337_Desc = {
    Text = "Completar todos los Logros de \"La Gran Cacería de la Casa·Superar\""
  },
  Task_141338_Desc = {
    Text = "Obtener Despertar Espiritual 6 al conseguir a Pontos"
  },
  Task_141338_Name = {
    Text = "Obtener Despertar Espiritual 6 al conseguir a Pontos"
  },
  Task_141338_UnlockCondDesc = {
    Text = "Evento@Evento del paquete de Despertar Espiritual 2 del Despertado Pontos"
  },
  Task_141339_Desc = {
    Text = "Pasar \"Costilla y Cartílago\" en cualquier dificultad"
  },
  Task_141340_Desc = {
    Text = "Pasar \"Dualismo\" en cualquier dificultad"
  },
  Task_141341_Desc = {
    Text = "La Gran Cacería de la Casa·Superar"
  },
  Task_141342_Desc = {
    Text = "Ganar 2 veces en \"La Gran Cacería de la Casa\" usando un Despertado del Reino Aequor"
  },
  Task_141343_Desc = {
    Text = "Pasar \"El Silbato\" en cualquier dificultad"
  },
  Task_141344_Desc = {
    Text = "Pasar \"Soliloquio\" en cualquier dificultad"
  },
  Task_141345_Desc = {
    Text = "Ganar 2 veces en \"La Gran Cacería de la Casa\" usando un Despertado Ultra Reino"
  },
  Task_141346_Desc = {
    Text = "Ganar 1 vez en \"La Gran Cacería de la Casa\" usando un Cuerpo Despertado del Reino del Caos"
  },
  Task_141347_Desc = {
    Text = "Pasar \"Juego del Depredador\" en dificultad locura"
  },
  Task_141348_Desc = {
    Text = "Pasar \"El Silbato\" en cualquier dificultad"
  },
  Task_141349_Desc = {
    Text = "Ganar 1 vez en \"La Gran Cacería de la Casa\" usando un Despertado de Carne y sangre"
  },
  Task_141350_Desc = {
    Text = "Pontos alcanza el Desarrollo de la personalidad 12"
  },
  Task_141351_Desc = {
    Text = "Obtener Despertar Espiritual 2 al conseguir a Pontos"
  },
  Task_141351_Name = {
    Text = "Obtener Despertar Espiritual 2 al conseguir a Pontos"
  },
  Task_141351_UnlockCondDesc = {
    Text = "Evento@Evento del paquete de Despertar Espiritual 2 del Despertado Pontos"
  },
  Task_141352_Desc = {
    Text = "Pasar \"Juego del Depredador\" en cualquier dificultad"
  },
  Task_141353_Desc = {
    Text = "Pasar \"Costilla y Cartílago\" en dificultad locura"
  },
  Task_141511_Desc = {
    Text = "Juega un total de 300 cartas"
  },
  Task_141512_Desc = {
    Text = "Completa cualquier misión de temporada"
  },
  Task_141513_Desc = {
    Text = "Usar asistencia 3 veces"
  },
  Task_141514_Desc = {
    Text = "Completa 15 Envíos"
  },
  Task_141515_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_141516_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_141517_Desc = {
    Text = "Despertar 30 veces"
  },
  Task_141518_Desc = {
    Text = "Completa cualquier misión de temporada"
  },
  Task_141519_Desc = {
    Text = "Usar asistencia 3 veces"
  },
  Task_141520_Desc = {
    Text = "Los iones activos refinados alcanzan 1000"
  },
  Task_141521_Desc = {
    Text = "Completar 2 pruebas semanales"
  },
  Task_141522_Desc = {
    Text = "Juega un total de 300 cartas"
  },
  Task_141523_Desc = {
    Text = "Completar 2 pruebas semanales"
  },
  Task_141524_Desc = {
    Text = "Despertar 30 veces"
  },
  Task_141525_Desc = {
    Text = "Los iones activos refinados alcanzan 1000"
  },
  Task_141526_Desc = {
    Text = "Completa 15 Envíos"
  },
  Task_141799_Desc = {
    Text = "Con Cuerpos de despertar en las profundidades, ganar dos veces en \"Tesoros de Umapati\""
  },
  Task_141800_Desc = {
    Text = "Con Despertados Ultra Reino, gana dos veces en \"Tesoros de Umapati\""
  },
  Task_141801_Desc = {
    Text = "Superar \"Hilo\" en cualquier dificultad"
  },
  Task_141802_Desc = {
    Text = "Con Cuerpos Despiertos de Carne y Sangre, ganar dos veces en \"Tesoros de Umapati\""
  },
  Task_141803_Desc = {
    Text = "Completar todos los logros de \"Tesoros de Umapati·Superar\""
  },
  Task_141804_Desc = {
    Text = "Con Cuerpos de despertar del caos, ganar una vez en \"Tesoros de Umapati\""
  },
  Task_141805_Desc = {
    Text = "Superar \"Manzana\" en cualquier dificultad"
  },
  Task_141806_Desc = {
    Text = "Completa \"Espejo\" en cualquier dificultad"
  },
  Task_141807_Desc = {
    Text = "Superar \"Llave\" en cualquier dificultad"
  },
  Task_141808_Desc = {
    Text = "Completar \"Espejo\" en dificultad locura"
  },
  Task_141809_Desc = {
    Text = "Pasar \"Corona\" en dificultad locura"
  },
  Task_141810_Desc = {
    Text = "Superar \"Pluma\" en cualquier dificultad"
  },
  Task_141811_Desc = {
    Text = "Superar \"Ojo\" en cualquier dificultad"
  },
  Task_141812_Desc = {
    Text = "Pasar \"Hilo\" en dificultad locura"
  },
  Task_141813_Desc = {
    Text = "Pasar \"Manzana\" en dificultad locura"
  },
  Task_141814_Desc = {
    Text = "Superar \"Corona\" en cualquier dificultad"
  },
  Task_141815_Desc = {
    Text = "Con Cuerpos Despiertos de Carne y Sangre, ganar una vez en \"Tesoros de Umapati\""
  },
  Task_141816_Desc = {
    Text = "Completa \"Espejo\" en cualquier dificultad"
  },
  Task_141817_Desc = {
    Text = "Pasar \"Pluma\" en dificultad locura"
  },
  Task_141818_Desc = {
    Text = "Superar \"Pluma\" en cualquier dificultad"
  },
  Task_141819_Desc = {
    Text = "Tesoros de Umapati·Locura"
  },
  Task_141820_Desc = {
    Text = "Tesoros de Umapati: Reino"
  },
  Task_141821_Desc = {
    Text = "Superar \"Ojo\" en cualquier dificultad"
  },
  Task_141822_Desc = {
    Text = "Superar \"Hilo\" en cualquier dificultad"
  },
  Task_141823_Desc = {
    Text = "Superar \"Llave\" en cualquier dificultad"
  },
  Task_141824_Desc = {
    Text = "Tesoros de Umapati·Superar"
  },
  Task_141825_Desc = {
    Text = "Superar \"Manzana\" en cualquier dificultad"
  },
  Task_141826_Desc = {
    Text = "Con Cuerpos de Despertar Hiperdimensional, ganar una vez en \"Tesoros de Umapati\""
  },
  Task_141827_Desc = {
    Text = "Con Cuerpos de despertar en las profundidades, ganar una vez en \"Tesoros de Umapati\""
  },
  Task_141828_Desc = {
    Text = "Pasar \"Ojos\" en dificultad locura"
  },
  Task_141829_Desc = {
    Text = "Con Cuerpos de despertar del caos, ganar dos veces en \"Tesoros de Umapati\""
  },
  Task_141830_Desc = {
    Text = "Pasar \"Llave\" en dificultad locura"
  },
  Task_141831_Desc = {
    Text = "Superar \"Corona\" en cualquier dificultad"
  },
  Task_141899_Desc = {
    Text = "Vincula tu número de teléfono o correo electrónico en \"Centro de usuario - Completar perfil\""
  },
  Task_143320_Desc = {
    Text = "Pasar la Inmersión en la conciencia \"Ebwynnos Evermore\" en dificultad difícil"
  },
  Task_143320_Name = {
    Text = "Una fresca noche de verano · Dificultad"
  },
  Task_143321_Desc = {
    Text = "Pasar la Inmersión en la conciencia \"Ebwynnos Evermore\""
  },
  Task_143321_Name = {
    Text = "Una fresca noche de verano"
  },
  Task_143588_Desc = {
    Text = "Quedarse en su abrazo..."
  },
  Task_143588_Name = {
    Text = "Quedarse en su abrazo..."
  },
  Task_143589_Desc = {
    Text = "Quedarse..."
  },
  Task_143589_Name = {
    Text = "Quedarse..."
  },
  Task_143590_Desc = {
    Text = "Quedarse en Ebwynnos"
  },
  Task_143590_Name = {
    Text = "Quedarse en Ebwynnos"
  },
  Task_144311_Desc = {
    Text = "Obtén 250/500/750/1000 pts al desplegar 1/2/3/4 Despertados con refuerzo semanal. (Actualmente: {s1})"
  },
  Task_144311_Name = {
    Text = "Invocación del Abismo<size=20><color=#747474>Al desplegar 1/2/3/4 Despertados con refuerzo, obtén 250 / 500 / 750 / 1000 puntos </color></size>"
  },
  Task_144312_Desc = {
    Text = "Pasar Inmersión en la conciencia\"Texto temporal\""
  },
  Task_144313_Desc = {
    Text = "Búsqueda del Santo Grial·Superar"
  },
  Task_144314_Desc = {
    Text = "Completar \"Texto provisional\" en dificultad locura"
  },
  Task_144316_Desc = {
    Text = "Completar \"Texto provisional\" en dificultad locura"
  },
  Task_144317_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_144318_Desc = {
    Text = "Búsqueda del Santo Grial·Reino"
  },
  Task_144319_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_144321_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_144322_Desc = {
    Text = "Completar \"Texto provisional\" en dificultad locura"
  },
  Task_144323_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_144325_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_144326_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_144328_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_144329_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_144330_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_144331_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_144333_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_144334_Desc = {
    Text = "Completar \"Texto provisional\" en dificultad locura"
  },
  Task_144335_Desc = {
    Text = "Completar \"Texto provisional\" en dificultad locura"
  },
  Task_144337_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_144338_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_144339_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_144343_Desc = {
    Text = "Búsqueda del Santo Grial·Locura"
  },
  Task_144344_Desc = {
    Text = "Completar \"Texto provisional\" en dificultad locura"
  },
  Task_144345_Desc = {
    Text = "Completar \"Texto provisional\" en dificultad locura"
  },
  Task_144360_Desc = {
    Text = "Juega un total de 300 cartas"
  },
  Task_144361_Desc = {
    Text = "Completa cualquier misión de temporada"
  },
  Task_144362_Desc = {
    Text = "Completar 2 pruebas semanales"
  },
  Task_144363_Desc = {
    Text = "Completa 15 Envíos"
  },
  Task_144364_Desc = {
    Text = "Los iones activos refinados alcanzan 1000"
  },
  Task_144365_Desc = {
    Text = "Despertar 30 veces"
  },
  Task_144366_Desc = {
    Text = "Completar 2 pruebas semanales"
  },
  Task_144367_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_144368_Desc = {
    Text = "Completa cualquier misión de temporada"
  },
  Task_144369_Desc = {
    Text = "Completa 15 Envíos"
  },
  Task_144370_Desc = {
    Text = "Juega un total de 300 cartas"
  },
  Task_144371_Desc = {
    Text = "Los iones activos refinados alcanzan 1000"
  },
  Task_144372_Desc = {
    Text = "Despertar 30 veces"
  },
  Task_144373_Desc = {
    Text = "Usar asistencia 3 veces"
  },
  Task_144374_Desc = {
    Text = "Usar asistencia 3 veces"
  },
  Task_144375_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_145388_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_145389_Desc = {
    Text = "Con Cuerpos Despertados del Reino Aequor, ganar dos veces en \"Codicia y Sed de Sangre\""
  },
  Task_145390_Desc = {
    Text = "Pasa \"La Ofrenda\" en cualquier dificultad"
  },
  Task_145392_Desc = {
    Text = "Codicia y Sed de Sangre·Superar"
  },
  Task_145393_Desc = {
    Text = "Pasar \"Sala de la Masacre\" en dificultad locura"
  },
  Task_145394_Desc = {
    Text = "Pasar \"Corona del Deseo\" en cualquier dificultad"
  },
  Task_145395_Desc = {
    Text = "Pasar la Inmersión en la conciencia \"Until the Whale Sky Falls\""
  },
  Task_145396_Desc = {
    Text = "Despertar Espiritual 6 al obtener Lotan: Cetarconte"
  },
  Task_145396_Name = {
    Text = "Despertar Espiritual 6 al obtener Lotan: Cetarconte"
  },
  Task_145396_UnlockCondDesc = {
    Text = "Evento @ Cuerpo Despertado Lotan: Cetarconte Paquete de Despertar Espiritual 2 Evento"
  },
  Task_145397_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_145398_Desc = {
    Text = "La Tasa de sincronización de Lotan: Cetarconte alcanza el Nivel 10"
  },
  Task_145399_Desc = {
    Text = "Codicia y Sed de Sangre: Reino"
  },
  Task_145400_Desc = {
    Text = "Pasa \"Bestia Enjaulada\" en cualquier dificultad"
  },
  Task_145401_Desc = {
    Text = "Pasa \"Sala de la Masacre\" en cualquier dificultad"
  },
  Task_145402_Desc = {
    Text = "Pasa \"Bestia Enjaulada\" en cualquier dificultad"
  },
  Task_145403_Desc = {
    Text = "Pasar \"Bestia Enjaulada\" en dificultad locura"
  },
  Task_145404_Desc = {
    Text = "Con Cuerpos de Despertar Hiperdimensional, ganar una vez en \"Codicia y Sed de Sangre\""
  },
  Task_145405_Desc = {
    Text = "Con Cuerpos Despertados del Reino del Caos, ganar dos veces en \"Codicia y Sed de Sangre\""
  },
  Task_145406_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_145408_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_145409_Desc = {
    Text = "Pasar \"Corona del Deseo\" en cualquier dificultad"
  },
  Task_145410_Desc = {
    Text = "Completar todos los logros de \"Codicia y Sed de Sangre·Superar\""
  },
  Task_145411_Desc = {
    Text = "Con Cuerpos Despiertos de Carne y Sangre, ganar una vez en \"Codicia y Sed de Sangre\""
  },
  Task_145412_Desc = {
    Text = "Con Cuerpos Despiertos de Carne y Sangre, ganar dos veces en \"Codicia y Sed de Sangre\""
  },
  Task_145413_Desc = {
    Text = "Pasa \"La Ofrenda\" en cualquier dificultad"
  },
  Task_145414_Desc = {
    Text = "Despertar Espiritual 2 al obtener Lotan: Cetarconte"
  },
  Task_145414_Name = {
    Text = "Despertar Espiritual 2 al obtener Lotan: Cetarconte"
  },
  Task_145414_UnlockCondDesc = {
    Text = "Evento @ Cuerpo Despertado Lotan: Cetarconte Paquete de Despertar Espiritual 2 Evento"
  },
  Task_145415_Desc = {
    Text = "Con Cuerpos Despertados del Reino del Caos, ganar una vez en \"Codicia y Sed de Sangre\""
  },
  Task_145416_Desc = {
    Text = "Con Cuerpos de Despertar Hiperdimensional, ganar dos veces en \"Codicia y Sed de Sangre\""
  },
  Task_145417_Desc = {
    Text = "Pasar \"La Ofrenda\" en dificultad locura"
  },
  Task_145418_Desc = {
    Text = "Codicia y Sed de Sangre·Locura"
  },
  Task_145419_Desc = {
    Text = "Pasar \"El Espejo Vacío\" en dificultad locura"
  },
  Task_145420_Desc = {
    Text = "Pasa \"El Espejo Vacío\" en cualquier dificultad"
  },
  Task_145421_Desc = {
    Text = "Pasar \"Corona del Deseo\" en dificultad locura"
  },
  Task_145423_Desc = {
    Text = "Con Cuerpos Despertados del Reino Aequor, ganar una vez en \"Codicia y Sed de Sangre\""
  },
  Task_145424_Desc = {
    Text = "Pasa \"El Espejo Vacío\" en cualquier dificultad"
  },
  Task_145425_Desc = {
    Text = "Lotan: Cetarconte alcanza el Desarrollo de la personalidad 12"
  },
  Task_145426_Desc = {
    Text = "Pasa \"Sala de la Masacre\" en cualquier dificultad"
  },
  Task_145479_Desc = {
    Text = "Pasar la Inmersión en la conciencia \"Hasta que Caiga el Cetus\""
  },
  Task_145479_Name = {
    Text = "Yo Soy la Tormenta"
  },
  Task_145578_Desc = {
    Text = "Artesanía de Deseos Infinitos: Exclusivo Limitado"
  },
  Task_146542_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_146543_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_146544_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_146545_Desc = {
    Text = "Pasar el Capítulo de las Estrellas 6-9"
  },
  Task_146546_Desc = {
    Text = "Completa la parte 2, capítulo 6 de la Operación de investigación: \"Cuando la Montaña Festeja\" en dificultad Dificultad"
  },
  Task_146547_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_146548_Desc = {
    Text = "Completa la parte 2, capítulo 6 de la Operación de investigación: \"Cuando la Montaña Festeja\" en dificultad Dificultad"
  },
  Task_146549_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_146550_Desc = {
    Text = "Pasar el Capítulo de las Estrellas 6-9"
  },
  Task_146552_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_146553_Desc = {
    Text = "Completa la parte 2, capítulo 6 de la Operación de investigación: \"Cuando la Montaña Festeja\""
  },
  Task_146554_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_146555_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_146556_Desc = {
    Text = "Pasar el Capítulo de las Estrellas 6-5: Dificultad"
  },
  Task_146557_Desc = {
    Text = "Pasar el Capítulo de las Estrellas 6-5: Dificultad"
  },
  Task_146558_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_146559_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_146560_Desc = {
    Text = "Completa la parte 2, capítulo 6 de la Operación de investigación: \"Cuando la Montaña Festeja\""
  },
  Task_147442_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 2 veces en \"Texto Temporal\""
  },
  Task_147443_Desc = {
    Text = "La Tasa de sincronización de Tinct: Vespera alcanza el Nivel 10"
  },
  Task_147444_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 1 vez en \"Texto Temporal\""
  },
  Task_147450_Desc = {
    Text = "Pasar Inmersión en la conciencia\"Texto temporal\""
  },
  Task_147451_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 1 vez en \"Texto Temporal\""
  },
  Task_147452_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 1 vez en \"Texto temporal\""
  },
  Task_147453_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 2 veces en \"Texto Temporal\""
  },
  Task_147454_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 1 vez en \"Texto Temporal\""
  },
  Task_147456_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_147458_Desc = {
    Text = "Despertar Espiritual 2 al obtener Tinct: Vespera"
  },
  Task_147458_Name = {
    Text = "Despertar Espiritual 2 al obtener Tinct: Vespera"
  },
  Task_147458_UnlockCondDesc = {
    Text = "Actividad@Paquete de Despertar Espiritual 2 del Despertado Tinct: Vespera"
  },
  Task_147461_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_147465_Desc = {
    Text = "Despertar Espiritual 6 al obtener Tinct: Vespera"
  },
  Task_147465_Name = {
    Text = "Despertar Espiritual 6 al obtener Tinct: Vespera"
  },
  Task_147465_UnlockCondDesc = {
    Text = "Actividad@Paquete de Despertar Espiritual 2 del Despertado Tinct: Vespera"
  },
  Task_147471_Desc = {
    Text = "Tinct: Vespera alcanza profundizar de personalidad 12"
  },
  Task_147472_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_147474_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 2 veces en \"Texto Temporal\""
  },
  Task_147475_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_147476_Desc = {
    Text = "Completar todos los logros de \"Texto temporal·Superar el nivel\""
  },
  Task_147483_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 2 veces en \"Texto Temporal\""
  },
  Task_147552_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_147553_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_147554_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_147555_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_147556_Desc = {
    Text = "Completar \"Texto provisional\" en dificultad locura"
  },
  Task_147557_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_147558_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_147559_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_147560_Desc = {
    Text = "Completar \"Texto provisional\" en dificultad locura"
  },
  Task_147561_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_147562_Desc = {
    Text = "Completar \"Texto provisional\" en dificultad locura"
  },
  Task_147563_Desc = {
    Text = "Texto temporal·Locura"
  },
  Task_147564_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_147565_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_147566_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_147567_Desc = {
    Text = "Completar \"Texto provisional\" en dificultad locura"
  },
  Task_147568_Desc = {
    Text = "Completar \"Texto provisional\" en dificultad locura"
  },
  Task_147569_Desc = {
    Text = "Texto temporal·Reino"
  },
  Task_147570_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_147571_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_147572_Desc = {
    Text = "Completar \"Texto provisional\" en dificultad locura"
  },
  Task_147573_Desc = {
    Text = "Completar \"Texto provisional\" en dificultad locura"
  },
  Task_147574_Desc = {
    Text = "Texto temporal·Superar"
  },
  Task_147575_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_147676_Desc = {
    Text = "Sube el Nivel de Gardian del secreto por primera vez"
  },
  Task_147676_Name = {
    Text = "La primera lección"
  },
  Task_147677_Desc = {
    Text = "Sube el Nivel de Despertado por primera vez"
  },
  Task_147677_Name = {
    Text = "Los espíritus toman forma"
  },
  Task_147678_Desc = {
    Text = "Completar el Evento de investigación \"Día de ingreso\""
  },
  Task_147678_Name = {
    Text = "Una larga noche por delante"
  },
  Task_147679_Desc = {
    Text = "Despierta por primera vez"
  },
  Task_147679_Name = {
    Text = "Desde el más allá"
  },
  Task_147895_Desc = {
    Text = "Completa la Trama Principal \"Cuando la Montaña Festeja\" en Modo Dificultad"
  },
  Task_147895_Name = {
    Text = "Reposo a 8.840 Metros: Dificultad"
  },
  Task_147902_Desc = {
    Text = "Resonancia 9 veces en el evento de investigación \"@1@2\""
  },
  Task_147902_Desc2 = {
    Text = "Resuena 9 veces en la Trama Principal \"Cuando la Montaña Festeja\""
  },
  Task_147902_Name2 = {
    Text = "Rito Séptuple del Inocente IV"
  },
  Task_147905_Desc = {
    Text = "Resonancia 3 veces en el evento de investigación \"@1@2\""
  },
  Task_147905_Desc2 = {
    Text = "Resuena 3 veces en la Trama Principal \"Cuando la Montaña Festeja\""
  },
  Task_147905_Name2 = {
    Text = "Rito Séptuple del Inocente"
  },
  Task_147906_Desc = {
    Text = "Resonancia 7 veces en el evento de investigación \"@1@2\""
  },
  Task_147906_Desc2 = {
    Text = "Resuena 9 veces en la Trama principal \"Cuando la Montaña Festeja\""
  },
  Task_147906_Name2 = {
    Text = "Rito Séptuple del Inocente III"
  },
  Task_147907_Desc = {
    Text = "Resuena 5 veces en el Evento de investigación \"@1@2\""
  },
  Task_147907_Desc2 = {
    Text = "Resuena 6 veces en la Trama principal \"Cuando la Montaña Festeja\""
  },
  Task_147907_Name2 = {
    Text = "Rito Séptuple del Inocente II"
  },
  Task_147908_Desc = {
    Text = "Completa el evento de investigación\"@1@2\""
  },
  Task_147908_Desc2 = {
    Text = "Completa la Trama Principal \"Cuando la Montaña Festeja\""
  },
  Task_147908_Name2 = {
    Text = "Reposo a 8.840 Metros"
  },
  Task_148121_Desc = {
    Text = "Completa 15 Envíos"
  },
  Task_148122_Desc = {
    Text = "Completar 2 pruebas semanales"
  },
  Task_148123_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_148124_Desc = {
    Text = "Despertar 30 veces"
  },
  Task_148125_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_148126_Desc = {
    Text = "Completa cualquier misión de temporada"
  },
  Task_148127_Desc = {
    Text = "Completa cualquier misión de temporada"
  },
  Task_148128_Desc = {
    Text = "Completar 2 pruebas semanales"
  },
  Task_148129_Desc = {
    Text = "Despertar 30 veces"
  },
  Task_148130_Desc = {
    Text = "Completa 15 Envíos"
  },
  Task_148131_Desc = {
    Text = "Usar asistencia 3 veces"
  },
  Task_148132_Desc = {
    Text = "Los iones activos refinados alcanzan 1000"
  },
  Task_148133_Desc = {
    Text = "Usar asistencia 3 veces"
  },
  Task_148134_Desc = {
    Text = "Juega un total de 300 cartas"
  },
  Task_148135_Desc = {
    Text = "Los iones activos refinados alcanzan 1000"
  },
  Task_148136_Desc = {
    Text = "Juega un total de 300 cartas"
  },
  Task_148901_Desc = {
    Text = "Usa un Despertado del Reino Ultra para ganar 1 vez en \"Búsqueda del Santo Grial\""
  },
  Task_148903_Desc = {
    Text = "Pasa \"Regreso a la luz\" en dificultad locura"
  },
  Task_148904_Desc = {
    Text = "Pasa \"El caballero invisible\" en cualquier dificultad"
  },
  Task_148905_Desc = {
    Text = "Pasa \"El fin del páramo\" en cualquier dificultad"
  },
  Task_148906_Desc = {
    Text = "Usa un Despertado del Reino Caro para ganar 1 vez en \"Búsqueda del Santo Grial\""
  },
  Task_148907_Desc = {
    Text = "Pasa \"La cita incumplida\" en dificultad locura"
  },
  Task_148908_Desc = {
    Text = "Pasa \"El caballero invisible\" en dificultad locura"
  },
  Task_148909_Desc = {
    Text = "Pasa \"La tentación de la sombra maligna\" en cualquier dificultad"
  },
  Task_148910_Desc = {
    Text = "Pasa \"El fin del páramo\" en dificultad locura"
  },
  Task_148911_Desc = {
    Text = "Pasa \"Huesos secos de la batalla\" en cualquier dificultad"
  },
  Task_148912_Desc = {
    Text = "Pasa \"Asiento peligroso\" en cualquier dificultad"
  },
  Task_148913_Desc = {
    Text = "Pasa \"Huesos secos de la batalla\" en dificultad locura"
  },
  Task_148914_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_148915_Desc = {
    Text = "Pasa \"Torre oscura\" en dificultad locura"
  },
  Task_148916_Desc = {
    Text = "La Tasa de sincronización de Ogier: Juramentado alcanza el Nivel 10"
  },
  Task_148917_Desc = {
    Text = "Pasa \"Torre oscura\" en cualquier dificultad"
  },
  Task_148918_Desc = {
    Text = "Pasa \"Peregrinaje al rencor\" en dificultad locura"
  },
  Task_148919_Desc = {
    Text = "Usa un Despertado del Reino Aequor para ganar 2 veces en \"Búsqueda del Santo Grial\""
  },
  Task_148920_Desc = {
    Text = "Pasa \"Peregrinaje al rencor\" en cualquier dificultad"
  },
  Task_148921_Desc = {
    Text = "Pasa \"El fin del páramo\" en cualquier dificultad"
  },
  Task_148922_Desc = {
    Text = "Pasa \"La cita incumplida\" en cualquier dificultad"
  },
  Task_148923_Desc = {
    Text = "Búsqueda del Santo Grial·Locura"
  },
  Task_148924_Desc = {
    Text = "Despertar Espiritual 2 al obtener a Ogier · Juramentado"
  },
  Task_148924_Name = {
    Text = "Despertar Espiritual 2 al obtener a Ogier · Juramentado"
  },
  Task_148924_UnlockCondDesc = {
    Text = "Evento@Evento del paquete 2 de Despertar Espiritual del Despertado Ogier · Juramentado"
  },
  Task_148926_Desc = {
    Text = "Pasa \"La tentación de la sombra maligna\" en cualquier dificultad"
  },
  Task_148927_Desc = {
    Text = "Completa todos los logros de \"Búsqueda del Santo Grial·Superar\""
  },
  Task_148928_Desc = {
    Text = "Búsqueda del Santo Grial·Superar"
  },
  Task_148929_Desc = {
    Text = "Pasa \"Huesos secos de la batalla\" en cualquier dificultad"
  },
  Task_148930_Desc = {
    Text = "Usa un Despertado del Reino Ultra para ganar 2 veces en \"Búsqueda del Santo Grial\""
  },
  Task_148931_Desc = {
    Text = "Pasa \"Asiento peligroso\" en dificultad locura"
  },
  Task_148933_Desc = {
    Text = "Usa un Despertado del Reino Aequor para ganar 1 vez en \"Búsqueda del Santo Grial\""
  },
  Task_148934_Desc = {
    Text = "Pasa \"Regreso a la luz\" en cualquier dificultad"
  },
  Task_148935_Desc = {
    Text = "Pasa \"La cita incumplida\" en cualquier dificultad"
  },
  Task_148936_Desc = {
    Text = "Pasa \"Regreso a la luz\" en cualquier dificultad"
  },
  Task_148937_Desc = {
    Text = "Pasa \"Asiento peligroso\" en cualquier dificultad"
  },
  Task_148938_Desc = {
    Text = "Usa un Despertado del Reino del Caos para ganar 1 vez en \"Búsqueda del Santo Grial\""
  },
  Task_148939_Desc = {
    Text = "Usa un Despertado del Reino Caro para ganar 2 veces en \"Búsqueda del Santo Grial\""
  },
  Task_148940_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_148941_Desc = {
    Text = "Pasa \"La tentación de la sombra maligna\" en dificultad locura"
  },
  Task_148942_Desc = {
    Text = "Pasar la Inmersión en la conciencia \"Cinco días de charla\""
  },
  Task_148943_Desc = {
    Text = "Búsqueda del Santo Grial·Reino"
  },
  Task_148944_Desc = {
    Text = "Pasa \"Torre oscura\" en cualquier dificultad"
  },
  Task_148945_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_148946_Desc = {
    Text = "Pasa \"Peregrinaje al rencor\" en cualquier dificultad"
  },
  Task_148947_Desc = {
    Text = "Despertar Espiritual 6 al obtener a Ogier · Juramentado"
  },
  Task_148947_Name = {
    Text = "Despertar Espiritual 6 al obtener a Ogier · Juramentado"
  },
  Task_148947_UnlockCondDesc = {
    Text = "Evento@Evento del paquete 2 de Despertar Espiritual del Despertado Ogier · Juramentado"
  },
  Task_148948_Desc = {
    Text = "Usa un Despertado del Reino del Caos para ganar 2 veces en \"Búsqueda del Santo Grial\""
  },
  Task_148949_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_148950_Desc = {
    Text = "Pasa \"El caballero invisible\" en cualquier dificultad"
  },
  Task_149989_Desc = {
    Text = "Pasar Capítulo de las Estrellas 6-1"
  },
  Task_149990_Desc = {
    Text = "Ogier: Juramentado alcanza el Surge de conciencia 12"
  },
  Task_150430_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_150430_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_150431_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_150431_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_150432_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_150432_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_150433_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_150433_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_150434_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_150434_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_150435_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_150435_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_150436_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_150436_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_150437_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_150437_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_150438_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_150438_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_150439_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_150439_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_150525_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_150526_Desc = {
    Text = "PV no inferiores al 60% al pasar"
  },
  Task_150612_Desc = {
    Text = "Derrota al \"Gusano de la Montaña\" en 15 turnos mientras todos sus tesoros están en Estado de daño grave."
  },
  Task_150612_Name = {
    Text = "Alineación de las Siete Estrellas·Oculto"
  },
  Task_150931_Name = {
    Text = "Reiniciar el nivel de la misión secundaria Normal 5 de Ogier · Juramentado"
  },
  Task_151264_Desc = {
    Text = "Despertar 30 veces"
  },
  Task_151265_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_151266_Desc = {
    Text = "Juega un total de 300 cartas"
  },
  Task_151267_Desc = {
    Text = "Despertar 30 veces"
  },
  Task_151268_Desc = {
    Text = "Usar asistencia 3 veces"
  },
  Task_151269_Desc = {
    Text = "Completa 15 Envíos"
  },
  Task_151270_Desc = {
    Text = "Completar 2 pruebas semanales"
  },
  Task_151271_Desc = {
    Text = "Completar 2 pruebas semanales"
  },
  Task_151272_Desc = {
    Text = "Usar asistencia 3 veces"
  },
  Task_151273_Desc = {
    Text = "Completa cualquier misión de temporada"
  },
  Task_151274_Desc = {
    Text = "Los iones activos refinados alcanzan 1000"
  },
  Task_151275_Desc = {
    Text = "Completa 15 Envíos"
  },
  Task_151276_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_151277_Desc = {
    Text = "Los iones activos refinados alcanzan 1000"
  },
  Task_151278_Desc = {
    Text = "Completa cualquier misión de temporada"
  },
  Task_151279_Desc = {
    Text = "Juega un total de 300 cartas"
  },
  Task_151306_Desc = {
    Text = "Hora de la bruja furtiva: Exclusivo limitado"
  },
  Task_151307_Desc = {
    Text = "Hora de la bruja furtiva VII"
  },
  Task_151308_Desc = {
    Text = "Hora de la bruja furtiva II"
  },
  Task_151309_Desc = {
    Text = "Hora de la bruja furtiva III"
  },
  Task_151311_Desc = {
    Text = "Hora de la bruja furtiva I"
  },
  Task_151313_Desc = {
    Text = "Hora de la bruja furtiva VI"
  },
  Task_151315_Desc = {
    Text = "Hora de la bruja furtiva V"
  },
  Task_151318_Desc = {
    Text = "Hora de la bruja furtiva IV"
  },
  Task_151321_Desc = {
    Text = "Hora de la bruja furtiva: Gratis"
  },
  Task_151358_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_151469_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_151469_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_151470_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_151470_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_151471_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_151471_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_151472_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_151472_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_151473_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_151473_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_151474_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_151474_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_151475_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_151475_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_151476_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_151476_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_151477_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_151477_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_151478_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_151478_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_151857_Desc = {
    Text = "Pasar \"Ha llegado el amanecer\" en cualquier dificultad"
  },
  Task_151858_Desc = {
    Text = "Pasar \"Los asesinos\" en cualquier dificultad"
  },
  Task_151859_Desc = {
    Text = "Completar todos los logros de \"Noche de misterio y asesinato·Superar\""
  },
  Task_151860_Desc = {
    Text = "Pasar \"El vidente\" en cualquier dificultad"
  },
  Task_151861_Desc = {
    Text = "Pasar \"El caballero\" en cualquier dificultad"
  },
  Task_151862_Desc = {
    Text = "Noche de misterio y asesinato·Superar"
  },
  Task_151863_Desc = {
    Text = "Con Despertados de Carne y sangre, gana 1 vez en \"Noche de asesinato misterioso\""
  },
  Task_151864_Desc = {
    Text = "Despertar Espiritual 6 al obtener a Vivian"
  },
  Task_151864_Name = {
    Text = "Despertar Espiritual 6 al obtener a Vivian"
  },
  Task_151864_UnlockCondDesc = {
    Text = "Evento@Evento del paquete 2 de Despertar Espiritual de la Despertada Vivian"
  },
  Task_151865_Desc = {
    Text = "Ganar 1 vez en \"Noche de misterio y asesinato\" usando un Despertado Ultra Reino"
  },
  Task_151866_Desc = {
    Text = "Pasar \"La bruja\" en cualquier dificultad"
  },
  Task_151867_Desc = {
    Text = "Pasar \"El vidente\" en cualquier dificultad"
  },
  Task_151868_Desc = {
    Text = "Pasa \"Ha llegado el amanecer\" en dificultad locura"
  },
  Task_151869_Desc = {
    Text = "Pasa \"El caballero\" en dificultad locura"
  },
  Task_151870_Desc = {
    Text = "Pasa \"La bruja\" en dificultad locura"
  },
  Task_151872_Desc = {
    Text = "Con Despertados de Carne y sangre, gana 2 veces en \"Noche de asesinato misterioso\""
  },
  Task_151874_Desc = {
    Text = "Noche de misterio y asesinato·Reino"
  },
  Task_151875_Desc = {
    Text = "Pasar Inmersión en la conciencia \"Los diarios de una princesa\""
  },
  Task_151876_Desc = {
    Text = "Ganar 1 vez en \"Noche de misterio y asesinato\" usando un Cuerpo Despertado del Reino del Caos"
  },
  Task_151877_Desc = {
    Text = "Pasar \"El cazador\" en cualquier dificultad"
  },
  Task_151878_Desc = {
    Text = "Pasa \"Cae la noche, ojos cerrados\" en dificultad locura"
  },
  Task_151879_Desc = {
    Text = "Pasar \"El cazador\" en cualquier dificultad"
  },
  Task_151880_Desc = {
    Text = "Pasa \"El vidente\" en dificultad locura"
  },
  Task_151881_Desc = {
    Text = "Despertar Espiritual 2 al obtener a Vivian"
  },
  Task_151881_Name = {
    Text = "Despertar Espiritual 2 al obtener a Vivian"
  },
  Task_151881_UnlockCondDesc = {
    Text = "Evento@Evento del paquete 2 de Despertar Espiritual de la Despertada Vivian"
  },
  Task_151882_Desc = {
    Text = "Ganar 2 veces en \"Noche de misterio y asesinato\" usando un Despertado del Reino Aequor"
  },
  Task_151883_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_151884_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_151885_Desc = {
    Text = "Pasa \"Los asesinos\" en dificultad locura"
  },
  Task_151886_Desc = {
    Text = "Pasar \"La noche cae, ojos cerrados\" en cualquier dificultad"
  },
  Task_151887_Desc = {
    Text = "Pasar \"La noche cae, ojos cerrados\" en cualquier dificultad"
  },
  Task_151889_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_151890_Desc = {
    Text = "Pasar \"El caballero\" en cualquier dificultad"
  },
  Task_151891_Desc = {
    Text = "Ganar 2 veces en \"Noche de misterio y asesinato\" usando un Cuerpo Despertado del Reino del Caos"
  },
  Task_151892_Desc = {
    Text = "Ganar 2 veces en \"Noche de misterio y asesinato\" usando un Despertado Ultra Reino"
  },
  Task_151893_Desc = {
    Text = "Pasar \"Los asesinos\" en cualquier dificultad"
  },
  Task_151894_Desc = {
    Text = "Pasar \"Ha llegado el amanecer\" en cualquier dificultad"
  },
  Task_151895_Desc = {
    Text = "Pasa \"El cazador\" en dificultad locura"
  },
  Task_151896_Desc = {
    Text = "Ganar 1 vez en \"Noche de misterio y asesinato\" usando un Despertado del Reino Aequor"
  },
  Task_151897_Desc = {
    Text = "Noche de misterio y asesinato·Locura"
  },
  Task_151898_Desc = {
    Text = "Pasar \"La bruja\" en cualquier dificultad"
  },
  Task_151899_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_151900_Desc = {
    Text = "La tasa de sincronización de Vivian alcanza el nivel 10"
  },
  Task_151901_Desc = {
    Text = "Vivian alcanza la profundización de personalidad 12"
  },
  Task_152047_Desc = {
    Text = "Matar al dragón"
  },
  Task_152047_Name = {Text = "Objetivo"},
  Task_152048_Desc = {
    Text = "Completa la Inmersión en la conciencia \"El Pentamerón\""
  },
  Task_152048_Name = {
    Text = "El regreso del exilio"
  },
  Task_152049_Desc = {
    Text = "Completa la Inmersión en la conciencia \"El Pentamerón\": Dificultad"
  },
  Task_152049_Name = {
    Text = "El regreso del exilio: Dificultad"
  },
  Task_152382_Desc = {
    Text = "Texto temporal · Gratuito"
  },
  Task_152383_Desc = {
    Text = "Texto temporal III"
  },
  Task_152384_Desc = {
    Text = "Texto temporal VII"
  },
  Task_152385_Desc = {
    Text = "Texto temporal II"
  },
  Task_152386_Desc = {
    Text = "Texto temporal I"
  },
  Task_152387_Desc = {
    Text = "Texto temporal V"
  },
  Task_152388_Desc = {
    Text = "Texto temporal VI"
  },
  Task_152389_Desc = {
    Text = "Texto temporal·Exclusivo temporal"
  },
  Task_152390_Desc = {
    Text = "Texto temporal IV"
  },
  Task_152741_Desc = {
    Text = "Completar \"Texto provisional\" en dificultad locura"
  },
  Task_152742_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 1 vez en \"Texto Temporal\""
  },
  Task_152743_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 2 veces en \"Texto Temporal\""
  },
  Task_152744_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 2 veces en \"Texto Temporal\""
  },
  Task_152745_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 1 vez en \"Texto Temporal\""
  },
  Task_152746_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 2 veces en \"Texto Temporal\""
  },
  Task_152747_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 1 vez en \"Texto temporal\""
  },
  Task_152748_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_152749_Desc = {
    Text = "Completar todos los logros de \"Texto temporal·Superar el nivel\""
  },
  Task_152750_Desc = {
    Text = "Completar \"Texto provisional\" en dificultad locura"
  },
  Task_152751_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_152752_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_152753_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 2 veces en \"Texto Temporal\""
  },
  Task_152754_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_152755_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 1 vez en \"Texto Temporal\""
  },
  Task_152910_Desc = {
    Text = "Vincula tu cuenta de Discord en \"Exalumnos - Comunidad\""
  },
  Task_152954_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_152955_Desc = {
    Text = "Completa cualquier misión de temporada"
  },
  Task_152956_Desc = {
    Text = "Los iones activos refinados alcanzan 1000"
  },
  Task_152957_Desc = {
    Text = "Completa 15 Envíos"
  },
  Task_152958_Desc = {
    Text = "Completa cualquier misión de temporada"
  },
  Task_152959_Desc = {
    Text = "Despertar 30 veces"
  },
  Task_152960_Desc = {
    Text = "Completar 2 pruebas semanales"
  },
  Task_152961_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_152962_Desc = {
    Text = "Juega un total de 300 cartas"
  },
  Task_152963_Desc = {
    Text = "Despertar 30 veces"
  },
  Task_152964_Desc = {
    Text = "Juega un total de 300 cartas"
  },
  Task_152965_Desc = {
    Text = "Usar asistencia 3 veces"
  },
  Task_152966_Desc = {
    Text = "Los iones activos refinados alcanzan 1000"
  },
  Task_152967_Desc = {
    Text = "Usar asistencia 3 veces"
  },
  Task_152968_Desc = {
    Text = "Completar 2 pruebas semanales"
  },
  Task_152969_Desc = {
    Text = "Completa 15 Envíos"
  },
  Task_153844_Desc = {
    Text = "Despertar Espiritual 2 al obtener Tulu: Soberano"
  },
  Task_153844_Name = {
    Text = "Despertar Espiritual 2 al obtener Tulu: Soberano"
  },
  Task_153844_UnlockCondDesc = {
    Text = "Evento@Despertado Tulu: Soberano Despertar Espiritual Paquete 2 Evento"
  },
  Task_153845_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_153846_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_153847_Desc = {
    Text = "Completar \"Texto provisional\" en dificultad locura"
  },
  Task_153848_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_153849_Desc = {
    Text = "Completar \"Texto provisional\" en dificultad locura"
  },
  Task_153850_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_153851_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 2 veces en \"Texto Temporal\""
  },
  Task_153852_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_153853_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 1 vez en \"Texto Temporal\""
  },
  Task_153854_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 2 veces en \"Texto Temporal\""
  },
  Task_153855_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_153856_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_153857_Desc = {
    Text = "Tulu: Soberano alcanza Psyche Surge 12"
  },
  Task_153858_Desc = {
    Text = "Completar \"Texto provisional\" en dificultad locura"
  },
  Task_153859_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 1 vez en \"Texto temporal\""
  },
  Task_153860_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 1 vez en \"Texto Temporal\""
  },
  Task_153861_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_153862_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 2 veces en \"Texto Temporal\""
  },
  Task_153863_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_153864_Desc = {
    Text = "Completar todos los logros de \"Texto temporal·Superar el nivel\""
  },
  Task_153865_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_153866_Desc = {
    Text = "Completar \"Texto provisional\" en dificultad locura"
  },
  Task_153867_Desc = {
    Text = "La Tasa de sincronización de Tulu: Soberano alcanza el Nivel 10"
  },
  Task_153868_Desc = {
    Text = "Texto temporal·Locura"
  },
  Task_153869_Desc = {
    Text = "Texto temporal·Reino"
  },
  Task_153870_Desc = {
    Text = "Despertar Espiritual 6 al obtener Tulu: Soberano"
  },
  Task_153870_Name = {
    Text = "Despertar Espiritual 6 al obtener Tulu: Soberano"
  },
  Task_153870_UnlockCondDesc = {
    Text = "Evento@Despertado Tulu: Soberano Despertar Espiritual Paquete 2 Evento"
  },
  Task_153871_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 1 vez en \"Texto Temporal\""
  },
  Task_153872_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 2 veces en \"Texto Temporal\""
  },
  Task_153873_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_153874_Desc = {
    Text = "Texto temporal·Superar"
  },
  Task_153875_Desc = {
    Text = "Completar \"Texto provisional\" en dificultad locura"
  },
  Task_153877_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_153878_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_153880_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_153964_Desc = {
    Text = "Pasar Inmersión en la conciencia \"Princess Diary\""
  },
  Task_153964_Name = {
    Text = "El peor sombrero del mundo"
  },
  Task_19734_Desc = {
    Text = "Completar el viaje ultra-dimensional: fisura VI"
  },
  Task_19735_Desc = {
    Text = "Superar el pantano de caro·fisura VIII"
  },
  Task_19736_Desc = {
    Text = "Completar el viaje ultra-dimensional: fisura IV"
  },
  Task_19737_Desc = {
    Text = "Superar el pantano de caro·fisura II"
  },
  Task_19738_Desc = {
    Text = "Completar el viaje ultra-dimensional: fisura II"
  },
  Task_19739_Desc = {
    Text = "Superar el pantano de caro·fisura VI"
  },
  Task_19740_Desc = {
    Text = "Colocar trampa, ejecutar \"Caza\""
  },
  Task_19740_Name = {Text = "Objetivo"},
  Task_19741_Desc = {
    Text = "Completar el viaje ultra-dimensional: fisura VIII"
  },
  Task_19742_Desc = {
    Text = "Superar la herencia del aequor·fisura II"
  },
  Task_19743_Desc = {
    Text = "Superar el dominio del caos·fisura II"
  },
  Task_19744_Desc = {
    Text = "Superar la herencia del aequor·fisura VI"
  },
  Task_19745_Desc = {
    Text = "Superar el dominio del caos·fisura IV"
  },
  Task_19746_Desc = {
    Text = "Superar la herencia del aequor·fisura IV"
  },
  Task_19747_Desc = {
    Text = "Superar el dominio del caos·fisura VI"
  },
  Task_19748_Desc = {
    Text = "Superar el dominio del caos·fisura VIII"
  },
  Task_19749_Desc = {
    Text = "Superar la herencia del aequor·fisura VIII"
  },
  Task_19750_Desc = {
    Text = "Colocar trampa, ejecutar \"Caza\""
  },
  Task_19750_Name = {Text = "Objetivo"},
  Task_19751_Desc = {
    Text = "Ayudar a Lotan a perseguir al enemigo"
  },
  Task_19751_Name = {Text = "Objetivo"},
  Task_19752_Desc = {
    Text = "Superar el pantano de caro·fisura IV"
  },
  Task_20972_Desc = {
    Text = "Completar el viaje ultra-dimensional fisura I"
  },
  Task_20973_Desc = {
    Text = "Superar la herencia del aequor fisura I"
  },
  Task_20990_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_20990_Name = {
    Text = "Rápido y decisivo"
  },
  Task_20991_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_20991_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_20992_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_20992_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_20993_Desc = {
    Text = "En la batalla final, realiza al menos 4 estallidos de locura en una ronda"
  },
  Task_20993_Name = {
    Text = "Magia letal"
  },
  Task_20994_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_20994_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_20995_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_20995_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_20996_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_20996_Name = {
    Text = "Elegante y preciso"
  },
  Task_20997_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_20997_Name = {
    Text = "Rápido y decisivo"
  },
  Task_20998_Desc = {
    Text = "En la batalla final, roba al menos 5 cartas adicionales en una ronda"
  },
  Task_20998_Name = {
    Text = "¡Roba carta!"
  },
  Task_20999_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_20999_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21000_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21000_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21001_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21001_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21002_Desc = {
    Text = "Despertar todos los despertadores durante la superación"
  },
  Task_21002_Name = {
    Text = "Abrazo infinito"
  },
  Task_21003_Desc = {
    Text = "Obtén al menos 4 tipos diferentes de plegaria"
  },
  Task_21003_Name = {
    Text = "Marca del Alma"
  },
  Task_21004_Desc = {
    Text = "En una ronda de combate de élite, causa al menos 240 puntos de daño"
  },
  Task_21004_Name = {
    Text = "Golpe total"
  },
  Task_21005_Desc = {
    Text = "No utilizar intersecciones para recuperar vida durante la superación"
  },
  Task_21005_Name = {
    Text = "Persona sin fuego"
  },
  Task_21006_Desc = {
    Text = "No tener más de 3 cartas de síntoma durante la superación"
  },
  Task_21006_Name = {
    Text = "Ahorro de energía"
  },
  Task_21007_Desc = {
    Text = "Llevar al menos 1 reliquia maldita durante la superación"
  },
  Task_21007_Name = {
    Text = "Tesoros Secretos"
  },
  Task_21008_Desc = {
    Text = "No más de 1 carta de síntoma al completar"
  },
  Task_21008_Name = {
    Text = "Ahorro de energía"
  },
  Task_21009_Desc = {
    Text = "En la batalla final, juega al menos 4 cartas en una ronda"
  },
  Task_21009_Name = {Text = "Mi turno"},
  Task_21010_Desc = {
    Text = "Exploración al 100%"
  },
  Task_21010_Name = {
    Text = "Mirar el dominio de la niebla"
  },
  Task_21011_Desc = {
    Text = "Completa llevando al menos 5 creaciones"
  },
  Task_21011_Name = {
    Text = "Tesoros Secretos"
  },
  Task_21012_Desc = {
    Text = "Completa llevando al menos 5 creaciones"
  },
  Task_21012_Name = {
    Text = "Tesoros Secretos"
  },
  Task_21013_Desc = {
    Text = "Completa llevando al menos 5 creaciones"
  },
  Task_21013_Name = {
    Text = "Tesoros Secretos"
  },
  Task_21014_Desc = {
    Text = "En la batalla final, acumula al menos un escudo del 50% de la salud máxima en una ronda"
  },
  Task_21014_Name = {
    Text = "Cuerpo de acero"
  },
  Task_21015_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21015_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21016_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_21016_Name = {
    Text = "Elegante y preciso"
  },
  Task_21017_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21017_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21018_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_21018_Name = {
    Text = "Elegante y preciso"
  },
  Task_21019_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_21019_Name = {
    Text = "Elegante y preciso"
  },
  Task_21020_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21020_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21021_Desc = {
    Text = "Gana la batalla final en 15 turnos o menos"
  },
  Task_21021_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21022_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21022_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21023_Desc = {
    Text = "No tener más de 2 cartas de síntoma durante la superación"
  },
  Task_21023_Name = {
    Text = "Ahorro de energía"
  },
  Task_21024_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21024_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21025_Desc = {
    Text = "En la batalla final, realiza al menos 4 estallidos de locura en una ronda"
  },
  Task_21025_Name = {
    Text = "Magia letal"
  },
  Task_21026_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21026_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21027_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21027_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21028_Desc = {
    Text = "Gana la batalla final en 15 turnos o menos"
  },
  Task_21028_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21029_Desc = {
    Text = "En la batalla final, juega al menos 6 cartas en una ronda"
  },
  Task_21029_Name = {Text = "Mi turno"},
  Task_21030_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21030_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21032_Desc = {
    Text = "En la batalla final, causa al menos 40000 puntos de daño en una ronda"
  },
  Task_21032_Name = {
    Text = "Golpe total"
  },
  Task_21033_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21033_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21034_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21034_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21035_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_21035_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21036_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21036_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21037_Desc = {
    Text = "No más de 1 carta de síntoma al completar"
  },
  Task_21037_Name = {
    Text = "Ahorro de energía"
  },
  Task_21038_Desc = {
    Text = "En la batalla final, juega al menos 4 cartas en una ronda"
  },
  Task_21038_Name = {Text = "Mi turno"},
  Task_21039_Desc = {
    Text = "Exploración al 100%"
  },
  Task_21039_Name = {
    Text = "Mirar el dominio de la niebla"
  },
  Task_21040_Desc = {
    Text = "Completa llevando al menos 5 creaciones"
  },
  Task_21040_Name = {
    Text = "Tesoros Secretos"
  },
  Task_21041_Desc = {
    Text = "Completa llevando al menos 5 creaciones"
  },
  Task_21041_Name = {
    Text = "Tesoros Secretos"
  },
  Task_21042_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_21042_Name = {
    Text = "Elegante y preciso"
  },
  Task_21043_Desc = {
    Text = "En la batalla final, acumula al menos un escudo del 50% de la salud máxima en una ronda"
  },
  Task_21043_Name = {
    Text = "Cuerpo de acero"
  },
  Task_21044_Desc = {
    Text = "Obtén al menos 4 tipos diferentes de plegaria"
  },
  Task_21044_Name = {
    Text = "Marca del Alma"
  },
  Task_21045_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_21045_Name = {
    Text = "Elegante y preciso"
  },
  Task_21046_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21046_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21047_Desc = {
    Text = "En la batalla final, realiza al menos 4 estallidos de locura en una ronda"
  },
  Task_21047_Name = {
    Text = "Magia letal"
  },
  Task_21048_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21048_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21049_Desc = {
    Text = "No más de 1 carta de síntoma al completar"
  },
  Task_21049_Name = {
    Text = "Ahorro de energía"
  },
  Task_21050_Desc = {
    Text = "Despertar todos los despertadores durante la superación"
  },
  Task_21050_Name = {
    Text = "Abrazo infinito"
  },
  Task_21051_Desc = {
    Text = "Completa llevando al menos 2 creaciones"
  },
  Task_21051_Name = {
    Text = "Tesoros Secretos"
  },
  Task_21052_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21052_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21053_Desc = {
    Text = "Obtén al menos 4 tipos diferentes de plegaria"
  },
  Task_21053_Name = {
    Text = "Marca del Alma"
  },
  Task_21054_Desc = {
    Text = "Obtén al menos 4 tipos diferentes de plegaria"
  },
  Task_21054_Name = {
    Text = "Marca del Alma"
  },
  Task_21055_Desc = {
    Text = "En una ronda de combate de élite, causa al menos 980 puntos de daño"
  },
  Task_21055_Name = {
    Text = "Golpe total"
  },
  Task_21056_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_21056_Name = {
    Text = "Elegante y preciso"
  },
  Task_21057_Desc = {
    Text = "No tener más de 3 cartas de síntoma durante la superación"
  },
  Task_21057_Name = {
    Text = "Ahorro de energía"
  },
  Task_21058_Desc = {
    Text = "Llevar al menos 1 reliquia maldita durante la superación"
  },
  Task_21058_Name = {
    Text = "Tesoros Secretos"
  },
  Task_21059_Desc = {
    Text = "Exploración al 100%"
  },
  Task_21059_Name = {
    Text = "Mirar el dominio de la niebla"
  },
  Task_21060_Desc = {
    Text = "En una batalla de élite, usa al menos 3 veces el exaltar en un turno"
  },
  Task_21060_Name = {
    Text = "Magia letal"
  },
  Task_21061_Desc = {
    Text = "En la batalla final, roba al menos 5 cartas adicionales en una ronda"
  },
  Task_21061_Name = {
    Text = "¡Roba carta!"
  },
  Task_21062_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_21062_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21063_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21063_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21064_Desc = {
    Text = "Completa llevando al menos 2 creaciones"
  },
  Task_21064_Name = {
    Text = "Tesoros Secretos"
  },
  Task_21065_Desc = {
    Text = "No tener más de 2 cartas de síntoma durante la superación"
  },
  Task_21065_Name = {
    Text = "Ahorro de energía"
  },
  Task_21066_Desc = {
    Text = "Obtén al menos 3 tipos de plegaria"
  },
  Task_21066_Name = {
    Text = "Marca del Alma"
  },
  Task_21067_Desc = {
    Text = "Tener al menos 2 despertadores durante la superación"
  },
  Task_21067_Name = {
    Text = "Abrazo infinito"
  },
  Task_21068_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_21068_Name = {
    Text = "Elegante y preciso"
  },
  Task_21069_Desc = {
    Text = "Llevar al menos 1 reliquia maldita durante la superación"
  },
  Task_21069_Name = {
    Text = "Tesoros Secretos"
  },
  Task_21070_Desc = {
    Text = "En la batalla final, juega al menos 4 cartas en una ronda"
  },
  Task_21070_Name = {Text = "Mi turno"},
  Task_21071_Desc = {
    Text = "En la batalla final, realiza al menos 3 estallidos de locura en una ronda"
  },
  Task_21071_Name = {
    Text = "Magia letal"
  },
  Task_21072_Desc = {
    Text = "No tener más de 3 cartas de síntoma durante la superación"
  },
  Task_21072_Name = {
    Text = "Ahorro de energía"
  },
  Task_21073_Desc = {
    Text = "No más de 1 carta de síntoma al completar"
  },
  Task_21073_Name = {
    Text = "Ahorro de energía"
  },
  Task_21074_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21074_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21075_Desc = {
    Text = "Poseer 4 tipos diferentes de plegarias"
  },
  Task_21075_Name = {
    Text = "Marca del Alma"
  },
  Task_21076_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21076_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21077_Desc = {
    Text = "En la batalla final, juega al menos 5 cartas en una ronda"
  },
  Task_21077_Name = {Text = "Mi turno"},
  Task_21078_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21078_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21079_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21079_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21080_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21080_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21081_Desc = {
    Text = "En la batalla final, causa 350 puntos de daño en una ronda"
  },
  Task_21081_Name = {
    Text = "Golpe total"
  },
  Task_21082_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21082_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21083_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21083_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21084_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21084_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21085_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21085_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21086_Desc = {
    Text = "No tener más de 2 cartas de síntoma durante la superación"
  },
  Task_21086_Name = {
    Text = "Ahorro de energía"
  },
  Task_21087_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21087_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21088_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21088_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21089_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21089_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21090_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21090_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21091_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21091_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21092_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21092_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21093_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21093_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21094_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21094_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21095_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_21095_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21096_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_21096_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21097_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_21097_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21098_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_21098_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21099_Desc = {
    Text = "Llevar al menos 1 reliquia maldita durante la superación"
  },
  Task_21099_Name = {
    Text = "Tesoros Secretos"
  },
  Task_21100_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_21100_Name = {
    Text = "Elegante y preciso"
  },
  Task_21101_Desc = {
    Text = "En cualquier combate, mata al menos a 2 monstruos en un turno"
  },
  Task_21101_Name = {Text = "Erradicar"},
  Task_21102_Desc = {
    Text = "Completa llevando al menos 8 creaciones"
  },
  Task_21102_Name = {
    Text = "Tesoros Secretos"
  },
  Task_21103_Desc = {
    Text = "No más de 1 carta de síntoma al completar"
  },
  Task_21103_Name = {
    Text = "Ahorro de energía"
  },
  Task_21104_Desc = {
    Text = "En la batalla final, juega al menos 5 cartas en una ronda"
  },
  Task_21104_Name = {Text = "Mi turno"},
  Task_21105_Desc = {
    Text = "En la batalla final, causa al menos 300 puntos de daño en una ronda"
  },
  Task_21105_Name = {
    Text = "Golpe total"
  },
  Task_21106_Desc = {
    Text = "En la batalla final, roba al menos 3 cartas adicionales en una ronda"
  },
  Task_21106_Name = {
    Text = "¡Roba carta!"
  },
  Task_21107_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21107_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21108_Desc = {
    Text = "En la batalla final, causa al menos 96000 puntos de daño en una ronda"
  },
  Task_21108_Name = {
    Text = "Golpe total"
  },
  Task_21110_Desc = {
    Text = "No tener más de 2 cartas de síntoma durante la superación"
  },
  Task_21110_Name = {
    Text = "Ahorro de energía"
  },
  Task_21111_Desc = {
    Text = "No más de 1 carta de síntoma al completar"
  },
  Task_21111_Name = {
    Text = "Ahorro de energía"
  },
  Task_21112_Desc = {
    Text = "En cualquier combate, mata al menos a 2 criaturas en un turno"
  },
  Task_21112_Name = {Text = "Erradicar"},
  Task_21113_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21113_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21114_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21114_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21115_Desc = {
    Text = "No tener más de 2 cartas de síntoma durante la superación"
  },
  Task_21115_Name = {
    Text = "Ahorro de energía"
  },
  Task_21116_Desc = {
    Text = "Vida no menor al 80% al completar"
  },
  Task_21116_Name = {
    Text = "Elegante y preciso"
  },
  Task_21117_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21117_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21118_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_21118_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21119_Desc = {
    Text = "No más de 1 carta de síntoma al completar"
  },
  Task_21119_Name = {
    Text = "Ahorro de energía"
  },
  Task_21120_Desc = {
    Text = "En cualquier combate, mata al menos a 2 criaturas en un turno"
  },
  Task_21120_Name = {Text = "Erradicar"},
  Task_21121_Desc = {
    Text = "No tener más de 2 cartas de síntoma durante la superación"
  },
  Task_21121_Name = {
    Text = "Ahorro de energía"
  },
  Task_21122_Desc = {
    Text = "En una ronda de combate de élite, causa al menos 1600 puntos de daño"
  },
  Task_21122_Name = {
    Text = "Golpe total"
  },
  Task_21123_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21123_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21124_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21124_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21125_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21125_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21126_Desc = {
    Text = "En una batalla de élite, usa al menos 3 veces el exaltar en un turno"
  },
  Task_21126_Name = {
    Text = "Magia letal"
  },
  Task_21127_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_21127_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21128_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21128_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21129_Desc = {
    Text = "No más de 1 carta de síntoma al completar"
  },
  Task_21129_Name = {
    Text = "Ahorro de energía"
  },
  Task_21130_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21130_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21131_Desc = {
    Text = "Despertar todos los despertadores durante la superación"
  },
  Task_21131_Name = {
    Text = "Abrazo infinito"
  },
  Task_21132_Desc = {
    Text = "En la batalla final, causa al menos 6000 puntos de daño en una ronda"
  },
  Task_21132_Name = {
    Text = "Golpe total"
  },
  Task_21133_Desc = {
    Text = "En la batalla final, roba al menos 5 cartas adicionales en una ronda"
  },
  Task_21133_Name = {
    Text = "¡Roba carta!"
  },
  Task_21134_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21134_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21135_Desc = {
    Text = "En la batalla final, roba al menos 4 cartas adicionales en una ronda"
  },
  Task_21135_Name = {
    Text = "¡Roba carta!"
  },
  Task_21136_Desc = {
    Text = "Gana la batalla final en 15 turnos o menos"
  },
  Task_21136_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21137_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_21137_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21138_Desc = {
    Text = "En una ronda de combate de élite, causa al menos 1800 puntos de daño"
  },
  Task_21138_Name = {
    Text = "Golpe total"
  },
  Task_21139_Desc = {
    Text = "Llevar al menos 1 reliquia maldita durante la superación"
  },
  Task_21139_Name = {
    Text = "Tesoros Secretos"
  },
  Task_21140_Desc = {
    Text = "En la batalla final, juega al menos 5 cartas en una ronda"
  },
  Task_21140_Name = {Text = "Mi turno"},
  Task_21141_Desc = {
    Text = "En la batalla final, acumula al menos un escudo del 65% de la salud máxima en una ronda"
  },
  Task_21141_Name = {
    Text = "Cuerpo de acero"
  },
  Task_21142_Desc = {
    Text = "No tener más de 2 cartas de síntoma durante la superación"
  },
  Task_21142_Name = {
    Text = "Ahorro de energía"
  },
  Task_21143_Desc = {
    Text = "Obtén al menos 4 tipos diferentes de plegaria"
  },
  Task_21143_Name = {
    Text = "Marca del Alma"
  },
  Task_21144_Desc = {
    Text = "Completa llevando al menos 2 creaciones"
  },
  Task_21144_Name = {
    Text = "Tesoros Secretos"
  },
  Task_21145_Desc = {
    Text = "Usar intersecciones para recuperar vida no más de 1 vez durante la superación"
  },
  Task_21145_Name = {
    Text = "Persona sin fuego"
  },
  Task_21146_Desc = {
    Text = "Llevar al menos 1 reliquia maldita durante la superación"
  },
  Task_21146_Name = {
    Text = "Tesoros Secretos"
  },
  Task_21147_Desc = {
    Text = "No tener más de 2 cartas de síntoma durante la superación"
  },
  Task_21147_Name = {
    Text = "Ahorro de energía"
  },
  Task_21148_Desc = {
    Text = "En una ronda de combate de élite, causa al menos 500 puntos de daño"
  },
  Task_21148_Name = {
    Text = "Golpe total"
  },
  Task_21149_Desc = {
    Text = "En cualquier combate, mata al menos a 2 criaturas en un turno"
  },
  Task_21149_Name = {Text = "Erradicar"},
  Task_21150_Desc = {
    Text = "Despertar al menos 3 despertadores"
  },
  Task_21150_Name = {
    Text = "Abrazo infinito"
  },
  Task_21151_Desc = {
    Text = "Obtén al menos 4 tipos diferentes de plegaria"
  },
  Task_21151_Name = {
    Text = "Marca del Alma"
  },
  Task_21152_Desc = {
    Text = "Exploración al 100%"
  },
  Task_21152_Name = {
    Text = "Mirar el dominio de la niebla"
  },
  Task_21153_Desc = {
    Text = "En la batalla final, realiza al menos 4 estallidos de locura en una ronda"
  },
  Task_21153_Name = {
    Text = "Magia letal"
  },
  Task_21154_Desc = {
    Text = "No tener más de 2 cartas de síntoma durante la superación"
  },
  Task_21154_Name = {
    Text = "Ahorro de energía"
  },
  Task_21155_Desc = {
    Text = "En la batalla final, acumula al menos un escudo del 60% de la salud máxima en una ronda"
  },
  Task_21155_Name = {
    Text = "Cuerpo de acero"
  },
  Task_21156_Desc = {
    Text = "Completa llevando al menos 8 creaciones"
  },
  Task_21156_Name = {
    Text = "Tesoros Secretos"
  },
  Task_21157_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_21157_Name = {
    Text = "Elegante y preciso"
  },
  Task_21158_Desc = {
    Text = "En la batalla final, roba al menos 4 cartas adicionales en una ronda"
  },
  Task_21158_Name = {
    Text = "¡Roba carta!"
  },
  Task_21159_Desc = {
    Text = "En la batalla final, causa al menos 5200 puntos de daño en una ronda"
  },
  Task_21159_Name = {
    Text = "Golpe total"
  },
  Task_21160_Desc = {
    Text = "En la batalla final, roba al menos 3 cartas adicionales en una ronda"
  },
  Task_21160_Name = {
    Text = "¡Roba carta!"
  },
  Task_21161_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21161_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21162_Desc = {
    Text = "En la batalla final, acumula al menos un escudo del 65% de la salud máxima en una ronda"
  },
  Task_21162_Name = {
    Text = "Cuerpo de acero"
  },
  Task_21163_Desc = {
    Text = "No tener más de 2 cartas de síntoma durante la superación"
  },
  Task_21163_Name = {
    Text = "Ahorro de energía"
  },
  Task_21164_Desc = {
    Text = "Llevar al menos 1 reliquia maldita durante la superación"
  },
  Task_21164_Name = {
    Text = "Tesoros Secretos"
  },
  Task_21165_Desc = {
    Text = "En la batalla final, juega al menos 4 cartas en una ronda"
  },
  Task_21165_Name = {Text = "Mi turno"},
  Task_21166_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21166_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21167_Desc = {
    Text = "Poseer 4 tipos diferentes de plegarias"
  },
  Task_21167_Name = {
    Text = "Marca del Alma"
  },
  Task_21168_Desc = {
    Text = "En la batalla final, causa 120 puntos de daño en una ronda"
  },
  Task_21168_Name = {
    Text = "Golpe total"
  },
  Task_21169_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_21169_Name = {
    Text = "Elegante y preciso"
  },
  Task_21170_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_21170_Name = {
    Text = "Elegante y preciso"
  },
  Task_21171_Desc = {
    Text = "En cualquier combate, mata al menos a 2 monstruos en un turno"
  },
  Task_21171_Name = {Text = "Erradicar"},
  Task_21172_Desc = {
    Text = "En la batalla final, roba al menos 3 cartas adicionales en una ronda"
  },
  Task_21172_Name = {
    Text = "¡Roba carta!"
  },
  Task_21173_Desc = {
    Text = "Despertar al menos 3 despertadores"
  },
  Task_21173_Name = {
    Text = "Abrazo infinito"
  },
  Task_21174_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_21174_Name = {
    Text = "Elegante y preciso"
  },
  Task_21176_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21176_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21177_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21177_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21178_Desc = {
    Text = "No tener más de 2 cartas de síntoma durante la superación"
  },
  Task_21178_Name = {
    Text = "Ahorro de energía"
  },
  Task_21179_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21179_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21180_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21180_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21181_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21181_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21182_Desc = {
    Text = "No más de 1 carta de síntoma al completar"
  },
  Task_21182_Name = {
    Text = "Ahorro de energía"
  },
  Task_21183_Desc = {
    Text = "No tener más de 2 cartas de síntoma durante la superación"
  },
  Task_21183_Name = {
    Text = "Ahorro de energía"
  },
  Task_21184_Desc = {
    Text = "Exploración al 100%"
  },
  Task_21184_Name = {
    Text = "Mirar el dominio de la niebla"
  },
  Task_21185_Desc = {
    Text = "En la batalla final, causa al menos 1000 puntos de daño en una ronda"
  },
  Task_21185_Name = {
    Text = "Golpe total"
  },
  Task_21186_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21186_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21187_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_21187_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21188_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_21188_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21189_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21189_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21190_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21190_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21191_Desc = {
    Text = "No más de 1 carta de síntoma al completar"
  },
  Task_21191_Name = {
    Text = "Ahorro de energía"
  },
  Task_21192_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_21192_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21193_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_21193_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21194_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_21194_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21195_Desc = {
    Text = "En la batalla final, causa al menos 7300 puntos de daño en una ronda"
  },
  Task_21195_Name = {
    Text = "Golpe total"
  },
  Task_21196_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_21196_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21197_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_21197_Name = {
    Text = "Elegante y preciso"
  },
  Task_21198_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21198_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21199_Desc = {
    Text = "En la batalla final, juega al menos 4 cartas en una ronda"
  },
  Task_21199_Name = {Text = "Mi turno"},
  Task_21200_Desc = {
    Text = "No tener más de 3 cartas de síntoma durante la superación"
  },
  Task_21200_Name = {
    Text = "Ahorro de energía"
  },
  Task_21201_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21201_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21202_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21202_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21203_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21203_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21204_Desc = {
    Text = "Completa llevando al menos 2 creaciones"
  },
  Task_21204_Name = {
    Text = "Tesoros Secretos"
  },
  Task_21205_Desc = {
    Text = "No tener más de 2 cartas de síntoma durante la superación"
  },
  Task_21205_Name = {
    Text = "Ahorro de energía"
  },
  Task_21206_Desc = {
    Text = "Obtén al menos 3 tipos de plegaria"
  },
  Task_21206_Name = {
    Text = "Marca del Alma"
  },
  Task_21207_Desc = {
    Text = "Tener al menos 2 despertadores durante la superación"
  },
  Task_21207_Name = {
    Text = "Abrazo infinito"
  },
  Task_21208_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_21208_Name = {
    Text = "Elegante y preciso"
  },
  Task_21209_Desc = {
    Text = "Llevar al menos 1 reliquia maldita durante la superación"
  },
  Task_21209_Name = {
    Text = "Tesoros Secretos"
  },
  Task_21210_Desc = {
    Text = "En la batalla final, juega al menos 4 cartas en una ronda"
  },
  Task_21210_Name = {Text = "Mi turno"},
  Task_21211_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21211_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21212_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21212_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21213_Desc = {
    Text = "En la batalla final, causa al menos 2500 puntos de daño en una ronda"
  },
  Task_21213_Name = {
    Text = "Golpe total"
  },
  Task_21214_Desc = {
    Text = "En la batalla final, roba al menos 5 cartas adicionales en una ronda"
  },
  Task_21214_Name = {
    Text = "¡Roba carta!"
  },
  Task_21215_Desc = {
    Text = "En la batalla final, juega al menos 6 cartas en una ronda"
  },
  Task_21215_Name = {Text = "Mi turno"},
  Task_21216_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_21216_Name = {
    Text = "Elegante y preciso"
  },
  Task_21217_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_21217_Name = {
    Text = "Elegante y preciso"
  },
  Task_21218_Desc = {
    Text = "Despertar todos los despertadores durante la superación"
  },
  Task_21218_Name = {
    Text = "Abrazo infinito"
  },
  Task_21219_Desc = {
    Text = "En la batalla final, roba al menos 3 cartas adicionales en una ronda"
  },
  Task_21219_Name = {
    Text = "¡Roba carta!"
  },
  Task_21220_Desc = {
    Text = "Despertar al menos 3 despertadores"
  },
  Task_21220_Name = {
    Text = "Abrazo infinito"
  },
  Task_21221_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_21221_Name = {
    Text = "Elegante y preciso"
  },
  Task_21222_Desc = {
    Text = "Llevar al menos 1 reliquia maldita durante la superación"
  },
  Task_21222_Name = {
    Text = "Tesoros Secretos"
  },
  Task_21223_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21223_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21224_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21224_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21225_Desc = {
    Text = "En cualquier combate, mata al menos a 2 criaturas en un turno"
  },
  Task_21225_Name = {Text = "Erradicar"},
  Task_21226_Desc = {
    Text = "Completa llevando al menos 2 creaciones"
  },
  Task_21226_Name = {
    Text = "Tesoros Secretos"
  },
  Task_21227_Desc = {
    Text = "Obtén al menos 4 tipos diferentes de plegaria"
  },
  Task_21227_Name = {
    Text = "Marca del Alma"
  },
  Task_21228_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21228_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21229_Desc = {
    Text = "No utilizar intersecciones para recuperar vida durante la superación"
  },
  Task_21229_Name = {
    Text = "Persona sin fuego"
  },
  Task_21230_Desc = {
    Text = "Exploración al 100%"
  },
  Task_21230_Name = {
    Text = "Mirar el dominio de la niebla"
  },
  Task_21231_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21231_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21232_Desc = {
    Text = "Usar intersecciones para recuperar vida no más de 1 vez durante la superación"
  },
  Task_21232_Name = {
    Text = "Persona sin fuego"
  },
  Task_21233_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21233_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21234_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21234_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21235_Desc = {
    Text = "En la batalla final, roba al menos 4 cartas adicionales en una ronda"
  },
  Task_21235_Name = {
    Text = "¡Roba carta!"
  },
  Task_21236_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21236_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21237_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21237_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21238_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21238_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21239_Desc = {
    Text = "En la batalla final, realiza al menos 3 estallidos de locura en una ronda"
  },
  Task_21239_Name = {
    Text = "Magia letal"
  },
  Task_21240_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21240_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21241_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21241_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21242_Desc = {
    Text = "Vida no menor al 80% al completar"
  },
  Task_21242_Name = {
    Text = "Elegante y preciso"
  },
  Task_21243_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21243_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21244_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21244_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21245_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21245_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21246_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21246_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21247_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21247_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21248_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21248_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21249_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21249_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21250_Desc = {
    Text = "Gana la batalla final en 15 turnos o menos"
  },
  Task_21250_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21251_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21251_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21252_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21252_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21253_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21253_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21254_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_21254_Name = {
    Text = "Elegante y preciso"
  },
  Task_21255_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21255_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21256_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21256_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21257_Desc = {
    Text = "En una ronda de combate de élite, causa al menos 6000 puntos de daño"
  },
  Task_21257_Name = {
    Text = "Golpe total"
  },
  Task_21258_Desc = {
    Text = "Llevar al menos 1 reliquia maldita durante la superación"
  },
  Task_21258_Name = {
    Text = "Tesoros Secretos"
  },
  Task_21259_Desc = {
    Text = "En la batalla final, juega al menos 5 cartas en una ronda"
  },
  Task_21259_Name = {Text = "Mi turno"},
  Task_21260_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21260_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21261_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21261_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21262_Desc = {
    Text = "Obtén al menos 4 tipos diferentes de plegaria"
  },
  Task_21262_Name = {
    Text = "Marca del Alma"
  },
  Task_21263_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21263_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21264_Desc = {
    Text = "Completa llevando al menos 2 creaciones"
  },
  Task_21264_Name = {
    Text = "Tesoros Secretos"
  },
  Task_21265_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21265_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21266_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21266_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21267_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21267_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21268_Desc = {
    Text = "Despertar al menos 3 despertadores"
  },
  Task_21268_Name = {
    Text = "Abrazo infinito"
  },
  Task_21269_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21269_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21270_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21270_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21271_Desc = {
    Text = "Completa llevando al menos 5 creaciones"
  },
  Task_21271_Name = {
    Text = "Tesoros Secretos"
  },
  Task_21272_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21272_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21273_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_21273_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21274_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21274_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21275_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_21275_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21276_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21276_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21277_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21277_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21278_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21278_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21279_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21279_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21280_Desc = {
    Text = "Despertar todos los despertadores durante la superación"
  },
  Task_21280_Name = {
    Text = "Abrazo infinito"
  },
  Task_21281_Desc = {
    Text = "No tener más de 2 cartas de síntoma durante la superación"
  },
  Task_21281_Name = {
    Text = "Ahorro de energía"
  },
  Task_21282_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21282_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21283_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21283_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21284_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21284_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21285_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21285_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21286_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21286_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21287_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21287_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21288_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21288_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21289_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21289_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21290_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21290_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21291_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21291_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21292_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21292_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21293_Desc = {
    Text = "Gana la batalla final en 15 turnos o menos"
  },
  Task_21293_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21294_Desc = {
    Text = "En la batalla final, acumula al menos un escudo del 60% de la salud máxima en una ronda"
  },
  Task_21294_Name = {
    Text = "Cuerpo de acero"
  },
  Task_21295_Desc = {
    Text = "Despertar todos los despertadores durante la superación"
  },
  Task_21295_Name = {
    Text = "Abrazo infinito"
  },
  Task_21296_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_21296_Name = {
    Text = "Elegante y preciso"
  },
  Task_21297_Desc = {
    Text = "En la batalla final, roba al menos 4 cartas adicionales en una ronda"
  },
  Task_21297_Name = {
    Text = "¡Roba carta!"
  },
  Task_21298_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_21298_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21299_Desc = {
    Text = "Gana la batalla final en 15 turnos o menos"
  },
  Task_21299_Name = {
    Text = "Rápido y decisivo"
  },
  Task_21300_Desc = {
    Text = "Chirridos, Chirridos"
  },
  Task_21300_Name = {Text = "Chirridos"},
  Task_21301_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_21301_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_21401_Desc = {
    Text = "Juega 50 cartas"
  },
  Task_21401_Name = {
    Text = "Entrenamiento diario"
  },
  Task_21794_Desc = {
    Text = "Inicio de sesión acumulado 3 días"
  },
  Task_21795_Desc = {
    Text = "Inicio de sesión acumulado 7 días"
  },
  Task_21821_Desc = {
    Text = "Inicio con 40 puntos, después de 3 turnos, se restan 5 puntos por turno"
  },
  Task_21821_Name = {
    Text = "Ronda de élite <size=20><color=#747474>40 puntos iniciales, -5 puntos por ronda después de 3 rondas</color></size>"
  },
  Task_21822_Desc = {
    Text = "Inicio con 40 puntos, se restan 2 puntos por cada paso después de 40 pasos al completar"
  },
  Task_21822_Name = {
    Text = "Pasos acumulados <size=20><color=#747474>40 puntos iniciales, -2 puntos por cada paso después de 40 al completar</color></size>"
  },
  Task_21823_Desc = {
    Text = "Inicio con 600 puntos, después de 12 turnos, se restan 60 puntos por turno"
  },
  Task_21823_Name = {
    Text = "Número de turnos en la batalla final <size=20><color=#747474>600 puntos iniciales, -60 puntos por cada turno después de 12</color></size>"
  },
  Task_21824_Desc = {
    Text = "30 puntos iniciales por partida, después de 2 turnos, -3 puntos por turno"
  },
  Task_21824_Name = {
    Text = "Número de rondas de batalla  <size=20><color=#747474>Cada inicio tiene 30 minutos, después de 2 rondas, cada ronda pierde 3 minutos</color></size>"
  },
  Task_21907_Desc = {
    Text = "Despertar acumulado 50 veces"
  },
  Task_21908_Desc = {
    Text = "Despertar acumulado 300 veces"
  },
  Task_21914_Desc = {
    Text = "Nivel de investigación 40 alcanzado"
  },
  Task_21915_Desc = {
    Text = "Completar el capítulo 1 de \"operación\""
  },
  Task_21916_Desc = {
    Text = "Nivel de investigación 30 alcanzado"
  },
  Task_21917_Desc = {
    Text = "Nivel de investigación 20 alcanzado"
  },
  Task_21918_Desc = {
    Text = "Nivel de investigación 50 alcanzado"
  },
  Task_22347_Desc = {
    Text = "Derrota a Uvhash"
  },
  Task_22347_Name = {Text = "Objetivo"},
  Task_22348_Desc = {
    Text = "Augusto, controla tus impulsos"
  },
  Task_22348_Name = {Text = "Objetivo"},
  Task_22349_Desc = {
    Text = "Protección de la princesa"
  },
  Task_22349_Name = {Text = "Objetivo"},
  Task_22350_Desc = {
    Text = "Detén a August"
  },
  Task_22350_Name = {Text = "Objetivo"},
  Task_22351_Desc = {
    Text = "Encontrar a Agrippa"
  },
  Task_22351_Name = {Text = "Objetivo"},
  Task_22352_Desc = {
    Text = "Evitar la tormenta de arena"
  },
  Task_22352_Name = {Text = "Objetivo"},
  Task_22353_Desc = {
    Text = "Proteger a Erica"
  },
  Task_22353_Name = {Text = "Objetivo"},
  Task_22354_Desc = {
    Text = "Encontrar a Erica"
  },
  Task_22354_Name = {Text = "Objetivo"},
  Task_22355_Desc = {
    Text = "Sigue a uvhash"
  },
  Task_22355_Name = {Text = "Objetivo"},
  Task_22356_Desc = {
    Text = "Rechaza a los esclavos enfurecidos"
  },
  Task_22356_Name = {Text = "Objetivo"},
  Task_22358_Desc = {
    Text = "Escudo que acumula el 50% de vida máxima"
  },
  Task_22358_Name = {
    Text = "Protección de vida II"
  },
  Task_22359_Desc = {
    Text = "Escudo que acumula el 30% de vida máxima"
  },
  Task_22359_Name = {
    Text = "Protección de vida I"
  },
  Task_22380_Desc = {
    Text = "Encuentra 10 puntos de precipitación en el Capítulo 5 de la historia principal\"@1@2\""
  },
  Task_22380_Desc2 = {
    Text = "Encontrar 10 puntos de extracción del capítulo 5 de la línea principal \"ojo de tormenta\""
  },
  Task_22380_Name2 = {
    Text = "Susurros ocultos V"
  },
  Task_22381_Desc = {
    Text = "Completar 600 veces Garganta de Schwarzschild"
  },
  Task_22381_Name = {
    Text = "Visión Curvada V"
  },
  Task_22382_Desc = {
    Text = "Completar 100 veces Garganta de Schwarzschild"
  },
  Task_22382_Name = {
    Text = "Visión Curvada II"
  },
  Task_22383_Desc = {
    Text = "Completar 50 veces Garganta de Schwarzschild"
  },
  Task_22383_Name = {
    Text = "Visión Curvada"
  },
  Task_22384_Desc = {
    Text = "Completar 400 veces Garganta de Schwarzschild"
  },
  Task_22384_Name = {
    Text = "Visión Curvada IV"
  },
  Task_22385_Desc = {
    Text = "Completar 200 veces Garganta de Schwarzschild"
  },
  Task_22385_Name = {
    Text = "Visión Curvada III"
  },
  Task_22387_Desc = {
    Text = "Completa el evento de investigación\"@1@2\""
  },
  Task_22387_Desc2 = {
    Text = "Completar el evento de investigación \"Ojo de tormenta\""
  },
  Task_22387_Name2 = {
    Text = "Triángulo perdido"
  },
  Task_22388_Desc = {
    Text = "Resonancia 3 veces en el evento de investigación \"@1@2\""
  },
  Task_22388_Desc2 = {
    Text = "En la investigación del evento\"ojo de tormenta\"se resonó 3 veces"
  },
  Task_22388_Name2 = {
    Text = "Eco de desesperación"
  },
  Task_22389_Desc = {
    Text = "Completa la investigación del evento \"Ojo de tormenta\" en dificultad difícil"
  },
  Task_22389_Name = {
    Text = "Triángulo perdido · Difícil"
  },
  Task_22390_Desc = {
    Text = "Resonancia 7 veces en el evento de investigación \"@1@2\""
  },
  Task_22390_Desc2 = {
    Text = "En la investigación del evento\"ojo de tormenta\"se resonó 7 veces"
  },
  Task_22390_Name2 = {
    Text = "Eco de desesperación III"
  },
  Task_22391_Desc = {
    Text = "Resonancia 6 veces en el evento de investigación \"@1@2\""
  },
  Task_22391_Desc2 = {
    Text = "En la investigación del evento\"ojo de tormenta\"se resonó 6 veces"
  },
  Task_22391_Name2 = {
    Text = "Eco de desesperación II"
  },
  Task_22392_Desc = {
    Text = "Resonancia 10 veces en el evento de investigación \"@1@2\""
  },
  Task_22392_Desc2 = {
    Text = "En la investigación del evento\"ojo de tormenta\"se resonó 10 veces"
  },
  Task_22392_Name2 = {
    Text = "Eco de desesperación IV"
  },
  Task_23613_Desc = {
    Text = "Buscar a Dafdail"
  },
  Task_23613_Name = {Text = "Objetivo"},
  Task_23614_Desc = {
    Text = "Ir a los grandes almacenes"
  },
  Task_23614_Name = {Text = "Objetivo"},
  Task_23615_Desc = {
    Text = "Completa la filmación"
  },
  Task_23615_Name = {Text = "Objetivo"},
  Task_23616_Desc = {
    Text = "Volver al área de eventos"
  },
  Task_23616_Name = {Text = "Objetivo"},
  Task_23617_Desc = {
    Text = "Tomar fotos"
  },
  Task_23617_Name = {Text = "Objetivo"},
  Task_23618_Desc = {
    Text = "Recolección de materiales"
  },
  Task_23618_Name = {Text = "Objetivo"},
  Task_23619_Desc = {
    Text = "Rechaza a los enemigos"
  },
  Task_23619_Name = {Text = "Objetivo"},
  Task_23620_Desc = {
    Text = "Visitar el sanatorio"
  },
  Task_23620_Name = {Text = "Objetivo"},
  Task_23646_Desc = {
    Text = "Despertar acumulado 1000 veces"
  },
  Task_23708_Desc = {
    Text = "En la batalla final, roba 5 cartas adicionales en una ronda y obtén 100 puntos"
  },
  Task_23708_Name = {
    Text = "Otra vez, otra vez <size=20><color=#747474>En la batalla final, roba 5 cartas adicionales en un turno</color></size>"
  },
  Task_23709_Desc = {
    Text = "Obtén 5 reliquias de oro y 100 puntos"
  },
  Task_23709_Name = {
    Text = "Brillante oro <size=20><color=#747474>obtenidos 5 reliquias de oro</color></size>"
  },
  Task_23710_Desc = {
    Text = "Obtén 2 reliquias malditas y 100 puntos"
  },
  Task_23710_Name = {
    Text = "Tesoro secreto <size=20><color=#747474>Obtén 2 reliquias malditas</color></size>"
  },
  Task_23711_Desc = {
    Text = "En la batalla final, juega 7 cartas en una ronda y obtén 100 puntos"
  },
  Task_23711_Name = {
    Text = "Mi turno <size=20><color=#747474>Juega 7 cartas en un turno en la batalla final</color></size>"
  },
  Task_23712_Desc = {
    Text = "Despertar 4 despertadores, obtén 100 puntos"
  },
  Task_23712_Name = {
    Text = "Momento de despertar <size=20><color=#747474>Despierta 4 entidades</color></size>"
  },
  Task_23713_Desc = {
    Text = "En la batalla final, obtén 3 aritméticas adicionales en una ronda y obtén 100 puntos"
  },
  Task_23713_Name = {
    Text = "El ingenio divino <size=20><color=#747474>gana 3 puntos de aritmética adicional en una ronda de la batalla final</color></size>"
  },
  Task_23714_Desc = {
    Text = "En la batalla final, utiliza al menos 3 veces el estallido de locura en una ronda y obtén 100 puntos"
  },
  Task_23714_Name = {
    Text = "Hechizo fatal <size=20><color=#747474>Usar al menos 3 veces \"exaltar\" en la batalla final en un turno</color></size>"
  },
  Task_23715_Desc = {
    Text = "Obtén 11 plegarias y 100 puntos"
  },
  Task_23715_Name = {
    Text = "Poder del sello <size=20><color=#747474>Obtén 11 sellos</color></size>"
  },
  Task_23716_Desc = {
    Text = "En la batalla final, causa daño del 50% de la salud máxima del jefe en una ronda y obtén 100 puntos"
  },
  Task_23716_Name = {
    Text = "Suciedad de llegada <size=20><color=#747474>Infligir más del 50% de la vida máxima del jefe en una ronda de la batalla final</color></size>"
  },
  Task_23717_Desc = {
    Text = "Obtén 9 tipos diferentes de plegarias y 100 puntos"
  },
  Task_23717_Name = {
    Text = "Colección de marcas <size=20><color=#747474>Obtén 9 marcas diferentes</color></size>"
  },
  Task_23718_Desc = {
    Text = "En la batalla final, acumula un escudo del 80% de la salud máxima en una ronda y obtén 100 puntos"
  },
  Task_23718_Name = {
    Text = "Cuerpo de acero  <size=20><color=#747474>Escudo del 80% de salud máxima en una ronda de la batalla final</color></size>"
  },
  Task_23719_Desc = {
    Text = "Tener al menos 4 cartas de síntoma durante la superación para obtener 100 puntos"
  },
  Task_23719_Name = {
    Text = "Enfermedad terminal <size=20><color=#747474>El número de cartas de síntomas al finalizar la partida no debe ser menos de 4</color></size>"
  },
  Task_23720_Desc = {
    Text = "En la batalla final, utiliza el estallido de locura en cada ronda y obtén 100 puntos"
  },
  Task_23720_Name = {
    Text = "Espectáculo aterrador  <size=20><color=#747474>La batalla final usa locura explosiva cada ronda</color></size>"
  },
  Task_23721_Desc = {
    Text = "Obtener 7 creaciones, se obtienen 100 puntos"
  },
  Task_23721_Name = {
    Text = "Regreso con las manos llenas <size=20><color=#747474>Obtén 7 creaciones</color></size>"
  },
  Task_23722_Desc = {
    Text = "En cualquier combate, elimina a 4 enemigos en un turno y recibe 100 puntos"
  },
  Task_23722_Name = {
    Text = "Imperdonable  <size=20><color=#747474>Elimina 4 enemigos en un turno en cualquier batalla</color></size>"
  },
  Task_23789_Desc = {
    Text = "Inicio de sesión acumulado 30 días"
  },
  Task_23868_Desc = {
    Text = "Obtén 5 victorias en partidas de traphase"
  },
  Task_23868_Name = {
    Text = "Recompensas semanales"
  },
  Task_23869_Desc = {
    Text = "Tus rangos en traphase han alcanzado el nivel experto I"
  },
  Task_23873_Desc = {
    Text = "En la batalla final, causa daño del 30% de la salud máxima del jefe en una ronda y obtén 100 puntos"
  },
  Task_23873_Name = {
    Text = "Suciedad de llegada <size=20><color=#747474>Infligir más del 30% de la vida máxima del jefe en una ronda de la batalla final</color></size>"
  },
  Task_23874_Desc = {
    Text = "Obtén 5 reliquias de oro o malditas y 100 puntos"
  },
  Task_23874_Name = {
    Text = "Sea bueno o malo <size=20><color=#747474>obtén 5 reliquias o reliquias malditas, obtén 100 puntos</color></size>"
  },
  Task_23875_Desc = {
    Text = "Obtén 8 tipos diferentes de plegarias y 100 puntos"
  },
  Task_23875_Name = {
    Text = "Colección de marcas <size=20><color=#747474>Obtén 8 marcas diferentes</color></size>"
  },
  Task_23876_Desc = {
    Text = "Obtén 10 plegarias y 100 puntos"
  },
  Task_23876_Name = {
    Text = "Poder del sello <size=20><color=#747474>Obtén 10 sellos</color></size>"
  },
  Task_23877_Desc = {
    Text = "En la batalla final, utiliza al menos 4 veces el estallido de locura en una ronda y obtén 100 puntos"
  },
  Task_23877_Name = {
    Text = "Hechizo fatal <size=20><color=#747474>Usar al menos 4 veces \"exaltar\" en la batalla final en un turno</color></size>"
  },
  Task_23878_Desc = {
    Text = "En cualquier combate, elimina a 3 enemigos en un turno y recibe 100 puntos"
  },
  Task_23878_Name = {
    Text = "Imperdonable  <size=20><color=#747474>Elimina 3 enemigos en un turno en cualquier batalla</color></size>"
  },
  Task_23879_Desc = {
    Text = "Obtener 8 creaciones, se obtienen 100 puntos"
  },
  Task_23879_Name = {
    Text = "Regreso con las manos llenas <size=20><color=#747474>Obtén 8 creaciones</color></size>"
  },
  Task_23885_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_23886_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_23887_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_23888_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_23889_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_23890_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_23891_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_23892_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_23893_Desc = {
    Text = "Pasar la Inmersión en la conciencia \"Descendiente Pálido\": Normal"
  },
  Task_23893_Name = {
    Text = "Recompensa por completar"
  },
  Task_23894_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_23895_Desc = {
    Text = "Completa \"Sombra Fantasmal de la Ciudad Lluviosa\" en modo normal en el Registro de Despliegue"
  },
  Task_23895_Name = {
    Text = "Recompensa por completar"
  },
  Task_23896_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_24139_Desc = {
    Text = "Completa llevando al menos 5 creaciones"
  },
  Task_24139_Name = {
    Text = "Tesoros Secretos"
  },
  Task_24140_Desc = {
    Text = "En la batalla final, juega al menos 6 cartas en una ronda"
  },
  Task_24140_Name = {Text = "Mi turno"},
  Task_24141_Desc = {
    Text = "Completa llevando al menos 5 creaciones"
  },
  Task_24141_Name = {
    Text = "Tesoros Secretos"
  },
  Task_24142_Desc = {
    Text = "En la batalla final, juega al menos 6 cartas en una ronda"
  },
  Task_24142_Name = {Text = "Mi turno"},
  Task_24177_Desc = {
    Text = "Escapar de la sala de poder"
  },
  Task_24177_Name = {Text = "Objetivo"},
  Task_24403_Desc = {
    Text = "Alcanza el carruaje sospechoso"
  },
  Task_24403_Name = {Text = "Objetivo"},
  Task_24404_Desc = {
    Text = "Evitar la mirada de \"N\""
  },
  Task_24404_Name = {Text = "Objetivo"},
  Task_24405_Desc = {
    Text = "Buscar la invitación de \"nombre de rosa\""
  },
  Task_24405_Name = {Text = "Objetivo"},
  Task_24406_Desc = {
    Text = "Entrar al dominio artificial, volver al día del incidente"
  },
  Task_24406_Name = {Text = "Objetivo"},
  Task_24407_Desc = {
    Text = "Atrapa al hombre sospechoso"
  },
  Task_24407_Name = {Text = "Objetivo"},
  Task_24408_Desc = {
    Text = "Alcanza a la doncella Karen"
  },
  Task_24408_Name = {Text = "Objetivo"},
  Task_24409_Desc = {
    Text = "Defiende contra el ataque de la sombra misteriosa"
  },
  Task_24409_Name = {Text = "Objetivo"},
  Task_24410_Desc = {
    Text = "Defiende contra el ataque de la sombra enmascarada"
  },
  Task_24410_Name = {Text = "Objetivo"},
  Task_24411_Desc = {
    Text = "Captura al Sr. Lambert"
  },
  Task_24411_Name = {Text = "Objetivo"},
  Task_24412_Desc = {
    Text = "Rechaza a los monstruos corroídos"
  },
  Task_24412_Name = {Text = "Objetivo"},
  Task_24457_Desc = {
    Text = "En la batalla final, utiliza al menos 3/4 veces el estallido de locura en una ronda y obtén 50/100 puntos"
  },
  Task_24457_Name = {
    Text = "Hechizo fatal<size=20><color=#747474>Usar al menos 3 veces \"exaltar\" en la batalla final en un turno</color></size>"
  },
  Task_24458_Desc = {
    Text = "Obtén 7/9/11 plegarias y 30/60/100 puntos"
  },
  Task_24458_Name = {
    Text = "Poder de la marca <size=20><color=#747474>Obtén 7 marcas</color></size>"
  },
  Task_24459_Desc = {
    Text = "Obtén 4/5/6 reliquias de oro y 30/60/100 puntos"
  },
  Task_24459_Name = {
    Text = "Brillante oro <size=20><color=#747474>obtenidos 5 reliquias de oro</color></size>"
  },
  Task_24460_Desc = {
    Text = "Obtén 4/5/6 reliquias de oro y 30/60/100 puntos"
  },
  Task_24460_Name = {
    Text = "Brillante oro <size=20><color=#747474>obtenidos 4 reliquias de oro</color></size>"
  },
  Task_24461_Desc = {
    Text = "Obtén 4/5/6 reliquias de oro o malditas y 30/60/100 puntos"
  },
  Task_24461_Name = {
    Text = "Sea bueno o malo<size=20><color=#747474>obtén 6 reliquias o reliquias malditas</color></size>"
  },
  Task_24462_Desc = {
    Text = "Obtén 4/5/6 reliquias de oro o malditas y 30/60/100 puntos"
  },
  Task_24462_Name = {
    Text = "Sea bueno o malo<size=20><color=#747474>obtén 4 reliquias o reliquias malditas</color></size>"
  },
  Task_24463_Desc = {
    Text = "Obtén 4/5/6 reliquias de oro o malditas y 30/60/100 puntos"
  },
  Task_24463_Name = {
    Text = "Sea bueno o malo<size=20><color=#747474>obtén 5 reliquias o reliquias malditas</color></size>"
  },
  Task_24464_Desc = {
    Text = "Obtén 7/9/11 plegarias y 30/60/100 puntos"
  },
  Task_24464_Name = {
    Text = "Poder de la marca <size=20><color=#747474>Obtén 9 marcas</color></size>"
  },
  Task_24465_Desc = {
    Text = "Despertar 3/4 despertadores, obtén 50/100 puntos"
  },
  Task_24465_Name = {
    Text = "Momento de despertar <size=20><color=#747474>Despierta 3 entidades</color></size>"
  },
  Task_24466_Desc = {
    Text = "En la batalla final, juega 5/7/9 cartas en una ronda y obtén 30/60/100 puntos"
  },
  Task_24466_Name = {
    Text = "Mi turno <size=20><color=#747474>Juega 9 cartas en un turno en la batalla final</color></size>"
  },
  Task_24467_Desc = {
    Text = "Despertar 3/4 despertadores, obtén 50/100 puntos"
  },
  Task_24467_Name = {
    Text = "Momento de despertar <size=20><color=#747474>Despierta 4 entidades</color></size>"
  },
  Task_24468_Desc = {
    Text = "En la batalla final, utiliza al menos 3/4 veces el estallido de locura en una ronda y obtén 50/100 puntos"
  },
  Task_24468_Name = {
    Text = "Hechizo fatal<size=20><color=#747474>Usar al menos 4 veces \"exaltar\" en la batalla final en un turno</color></size>"
  },
  Task_24469_Desc = {
    Text = "En la batalla final, obtén 2/3/4 aritméticas adicionales en una ronda y obtén 30/60/100 puntos"
  },
  Task_24469_Name = {
    Text = "El ingenio divino<size=20><color=#747474>gana 2 puntos de aritmética adicional en una ronda de la batalla final</color></size>"
  },
  Task_24470_Desc = {
    Text = "En la batalla final, obtén 2/3/4 aritméticas adicionales en una ronda y obtén 30/60/100 puntos"
  },
  Task_24470_Name = {
    Text = "El ingenio divino<size=20><color=#747474>gana 3 puntos de aritmética adicional en una ronda de la batalla final</color></size>"
  },
  Task_24471_Desc = {
    Text = "Tener al menos 3/4 cartas de síntoma durante la superación para obtener 50/100 puntos"
  },
  Task_24471_Name = {
    Text = "Enfermedad terminal<size=20><color=#747474>El número de cartas de síntomas al finalizar la partida no debe ser menos de 3</color></size>"
  },
  Task_24472_Desc = {
    Text = "Tener al menos 3/4 cartas de síntoma durante la superación para obtener 50/100 puntos"
  },
  Task_24472_Name = {
    Text = "Enfermedad terminal<size=20><color=#747474>El número de cartas de síntomas al finalizar la partida no debe ser menos de 4</color></size>"
  },
  Task_24473_Desc = {
    Text = "En la batalla final, obtén 2/3/4 aritméticas adicionales en una ronda y obtén 30/60/100 puntos"
  },
  Task_24473_Name = {
    Text = "El ingenio divino<size=20><color=#747474>gana 4 puntos de aritmética adicional en una ronda de la batalla final</color></size>"
  },
  Task_24474_Desc = {
    Text = "Completa con no más de 2/1 cartas de despertar, obtén 50/100 puntos"
  },
  Task_24474_Name = {
    Text = "Ignorado <size=20><color=#747474>Al completar, un despertado no tiene más de 2 cartas</color></size>"
  },
  Task_24475_Desc = {
    Text = "En la batalla final, utiliza el estallido de locura en 3/4/5 rondas consecutivas y obtén 30/60/100 puntos"
  },
  Task_24475_Name = {
    Text = "Espectáculo aterrador<size=20><color=#747474>La batalla final usa locura explosiva durante 5 rondas consecutivas</color></size>"
  },
  Task_24476_Desc = {
    Text = "Completa con no más de 2/1 cartas de despertar, obtén 50/100 puntos"
  },
  Task_24476_Name = {
    Text = "Ignorado <size=20><color=#747474>Al completar, un despertado no tiene más de 1 carta</color></size>"
  },
  Task_24477_Desc = {
    Text = "En la batalla final, utiliza el estallido de locura en 3/4/5 rondas consecutivas y obtén 30/60/100 puntos"
  },
  Task_24477_Name = {
    Text = "Espectáculo aterrador<size=20><color=#747474>La batalla final usa locura explosiva durante 4 rondas consecutivas</color></size>"
  },
  Task_24478_Desc = {
    Text = "Obtener 6/7/8 creaciones, se obtienen 30/60/100 puntos"
  },
  Task_24478_Name = {
    Text = "Regreso con las manos llenas <size=20><color=#747474>Obtén 7 creaciones</color></size>"
  },
  Task_24479_Desc = {
    Text = "Obtener 6/7/8 creaciones, se obtienen 30/60/100 puntos"
  },
  Task_24479_Name = {
    Text = "Regreso con las manos llenas <size=20><color=#747474>Obtén 6 creaciones</color></size>"
  },
  Task_24480_Desc = {
    Text = "En la batalla final, acumula un escudo del 25%/50%/75% de la salud máxima en una ronda y obtén 30/60/100 puntos"
  },
  Task_24480_Name = {
    Text = "Cuerpo de acero<size=20><color=#747474>Escudo del 25% de salud máxima en una ronda de la batalla final</color></size>"
  },
  Task_24481_Desc = {
    Text = "En la batalla final, causa daño del 20%/30%/40% de la salud máxima del jefe en una ronda y obtén 30/60/100 puntos"
  },
  Task_24481_Name = {
    Text = "Suciedad de llegada<size=20><color=#747474>Infligir más del 30% de la vida máxima del jefe en una ronda de la batalla final</color></size>"
  },
  Task_24482_Desc = {
    Text = "Obtener 6/7/8 creaciones, se obtienen 30/60/100 puntos"
  },
  Task_24482_Name = {
    Text = "Regreso con las manos llenas <size=20><color=#747474>Obtén 8 creaciones</color></size>"
  },
  Task_24483_Desc = {
    Text = "Obtén 5/7/9 tipos diferentes de plegarias y 30/60/100 puntos"
  },
  Task_24483_Name = {
    Text = "Colección de marcas <size=20><color=#747474>Obtén 9 marcas diferentes</color></size>"
  },
  Task_24484_Desc = {
    Text = "Obtén 5/7/9 tipos diferentes de plegarias y 30/60/100 puntos"
  },
  Task_24484_Name = {
    Text = "Colección de marcas <size=20><color=#747474>Obtén 5 marcas diferentes</color></size>"
  },
  Task_24485_Desc = {
    Text = "Obtén 5/7/9 tipos diferentes de plegarias y 30/60/100 puntos"
  },
  Task_24485_Name = {
    Text = "Colección de marcas <size=20><color=#747474>Obtén 7 marcas diferentes</color></size>"
  },
  Task_24486_Desc = {
    Text = "Obtén 4/5/6 reliquias de oro y 30/60/100 puntos"
  },
  Task_24486_Name = {
    Text = "Brillante oro <size=20><color=#747474>obtenidos 6 reliquias de oro</color></size>"
  },
  Task_24487_Desc = {
    Text = "En la batalla final, utiliza el estallido de locura en 3/4/5 rondas consecutivas y obtén 30/60/100 puntos"
  },
  Task_24487_Name = {
    Text = "Espectáculo aterrador<size=20><color=#747474>La batalla final usa locura explosiva durante 3 rondas consecutivas</color></size>"
  },
  Task_24488_Desc = {
    Text = "Obtén 2/3 reliquias malditas y 50/100 puntos"
  },
  Task_24488_Name = {
    Text = "Tesoro secreto<size=20><color=#747474>Obtén 3 reliquias malditas</color></size>"
  },
  Task_24489_Desc = {
    Text = "Obtén 2/3 reliquias malditas y 50/100 puntos"
  },
  Task_24489_Name = {
    Text = "Tesoro secreto<size=20><color=#747474>Obtén 2 reliquias malditas</color></size>"
  },
  Task_24490_Desc = {
    Text = "En la batalla final, acumula un escudo del 25%/50%/75% de la salud máxima en una ronda y obtén 30/60/100 puntos"
  },
  Task_24490_Name = {
    Text = "Cuerpo de acero<size=20><color=#747474>Escudo del 50% de salud máxima en una ronda de la batalla final</color></size>"
  },
  Task_24491_Desc = {
    Text = "En la batalla final, juega 5/7/9 cartas en una ronda y obtén 30/60/100 puntos"
  },
  Task_24491_Name = {
    Text = "Mi turno <size=20><color=#747474>Juega 7 cartas en un turno en la batalla final</color></size>"
  },
  Task_24492_Desc = {
    Text = "Obtén 7/9/11 plegarias y 30/60/100 puntos"
  },
  Task_24492_Name = {
    Text = "Poder de la marca <size=20><color=#747474>Obtén 11 marcas</color></size>"
  },
  Task_24493_Desc = {
    Text = "En la batalla final, juega 5/7/9 cartas en una ronda y obtén 30/60/100 puntos"
  },
  Task_24493_Name = {
    Text = "Mi turno <size=20><color=#747474>Juega 5 cartas en un turno en la batalla final</color></size>"
  },
  Task_24494_Desc = {
    Text = "En la batalla final, causa daño del 20%/30%/40% de la salud máxima del jefe en una ronda y obtén 30/60/100 puntos"
  },
  Task_24494_Name = {
    Text = "Suciedad de llegada<size=20><color=#747474>Infligir más del 40% de la vida máxima del jefe en una ronda de la batalla final</color></size>"
  },
  Task_24495_Desc = {
    Text = "En la batalla final, acumula un escudo del 25%/50%/75% de la salud máxima en una ronda y obtén 30/60/100 puntos"
  },
  Task_24495_Name = {
    Text = "Cuerpo de acero<size=20><color=#747474>Escudo del 75% de salud máxima en una ronda de la batalla final</color></size>"
  },
  Task_24496_Desc = {
    Text = "En la batalla final, causa daño del 20%/30%/40% de la salud máxima del jefe en una ronda y obtén 30/60/100 puntos"
  },
  Task_24496_Name = {
    Text = "Suciedad de llegada<size=20><color=#747474>Infligir más del 20% de la vida máxima del jefe en una ronda de la batalla final</color></size>"
  },
  Task_24497_Desc = {
    Text = "En cualquier combate, elimina de 3/4 enemigos en un turno y recibe 50/100 puntos"
  },
  Task_24497_Name = {
    Text = "No se puede perdonar<size=20><color=#747474>eliminar 4 enemigos en un solo turno de combate</color></size>"
  },
  Task_24498_Desc = {
    Text = "En la batalla final, roba 4/5/6 cartas adicionales en una ronda y obtén 30/60/100 puntos"
  },
  Task_24498_Name = {
    Text = "Otra vez, otra vez <size=20><color=#747474>En la batalla final, roba 5 cartas adicionales en un turno</color></size>"
  },
  Task_24499_Desc = {
    Text = "En la batalla final, roba 4/5/6 cartas adicionales en una ronda y obtén 30/60/100 puntos"
  },
  Task_24499_Name = {
    Text = "Otra vez, otra vez <size=20><color=#747474>En la batalla final, roba 4 cartas adicionales en un turno</color></size>"
  },
  Task_24500_Desc = {
    Text = "En cualquier combate, elimina de 3/4 enemigos en un turno y recibe 50/100 puntos"
  },
  Task_24500_Name = {
    Text = "Imperdonable<size=20><color=#747474>Elimina 3 enemigos en un turno en cualquier batalla</color></size>"
  },
  Task_24501_Desc = {
    Text = "En la batalla final, roba 4/5/6 cartas adicionales en una ronda y obtén 30/60/100 puntos"
  },
  Task_24501_Name = {
    Text = "Otra vez, otra vez <size=20><color=#747474>En la batalla final, roba 6 cartas adicionales en un turno</color></size>"
  },
  Task_24534_Desc = {
    Text = "Perseguir a Ramona"
  },
  Task_24534_Name = {Text = "Objetivo"},
  Task_25013_Desc = {
    Text = "Completa \"Oda a la Rosa\" en modo normal en el Registro de Despliegue"
  },
  Task_25013_Name = {
    Text = "Recompensa por completar"
  },
  Task_25014_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_25015_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_25016_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_25017_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_25018_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_25019_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_25020_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_25021_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_25022_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_25023_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_25024_Desc = {
    Text = "Pasar la Inmersión en la conciencia \"Un paso de distancia\": Normal"
  },
  Task_25024_Name = {
    Text = "Recompensa por completar"
  },
  Task_25164_Desc = {
    Text = "Sigue a Ramona"
  },
  Task_25164_Name = {Text = "Objetivo"},
  Task_25167_Desc = {
    Text = "Entrar en la mansión misteriosa"
  },
  Task_25167_Name = {Text = "Objetivo"},
  Task_25168_Desc = {
    Text = "Volver al palco de la señora Sorel"
  },
  Task_25168_Name = {Text = "Objetivo"},
  Task_34729_Desc = {
    Text = "Misterio de los guiones · Ultra"
  },
  Task_34731_Desc = {
    Text = "Misterio de los guiones · Caos"
  },
  Task_34734_Desc = {
    Text = "Registro de la fuerza especial"
  },
  Task_34737_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_34740_Desc = {
    Text = "Misterio de los guiones · Profundidades"
  },
  Task_34741_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_34742_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_34743_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_34744_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_34745_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_34746_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_34748_Desc = {
    Text = "Misterio de los guiones · Caro"
  },
  Task_34750_Desc = {
    Text = "Completar todas las misiones de \"Registro de la Fuerza Especial\""
  },
  Task_34942_Desc = {
    Text = "Usa un despertador del reino del caos para usar 25 veces la llave en \"Misterio de los Guiones\""
  },
  Task_34943_Desc = {
    Text = "En \"Misterio de los Guiones\", acumula 50 cartas de \"embrión\""
  },
  Task_34944_Desc = {
    Text = "En \"Misterio de los Guiones\", entra en 10 rondas ultradimensionales"
  },
  Task_34945_Desc = {
    Text = "En \"Misterio de los Guiones\", acumula 250 ataques con tentáculos"
  },
  Task_34946_Desc = {
    Text = "Usa un Despertador del Reino de la Carne para ganar 1 vez en \"Misterio de los Guiones\""
  },
  Task_34947_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 1 vez en \"Misterio de los Guiones\""
  },
  Task_34948_Desc = {
    Text = "En \"Misterio de los Guiones\", acumula 100 ataques con tentáculos"
  },
  Task_34949_Desc = {
    Text = "En \"Misterio de los Guiones\", entra en 5 rondas ultradimensionales"
  },
  Task_34950_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 1 vez en \"Misterio de los Guiones\""
  },
  Task_34951_Desc = {
    Text = "En \"Misterio de los Guiones\", acumula 15 cartas de \"embrión\""
  },
  Task_34952_Desc = {
    Text = "Usa un despertador del reino del caos para usar la llave 10 veces en \"Misterio de los Guiones\""
  },
  Task_34953_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 1 vez en \"Misterio de los Guiones\""
  },
  Task_35262_Desc = {
    Text = "Completar todas las tareas del reino en \"misterio de los guiones\""
  },
  Task_35263_Desc = {
    Text = "Capítulo final"
  },
  Task_35808_Desc = {
    Text = "Se han consumido un total de 500 millones de rosas doradas"
  },
  Task_35808_Name = {Text = "Derrochar"},
  Task_36141_Desc = {
    Text = "Resonancia 6 veces en el evento de investigación \"@1@2\""
  },
  Task_36141_Desc2 = {
    Text = "En la investigación del evento\"estrellas retorcidas\"se resonó 6 veces"
  },
  Task_36141_Name2 = {
    Text = "Eco ansioso II"
  },
  Task_36142_Desc = {
    Text = "Completa el evento de investigación\"@1@2\""
  },
  Task_36142_Desc2 = {
    Text = "Completar el evento de investigación \"Estrellas retorcidas\""
  },
  Task_36142_Name2 = {
    Text = "Rechazar llamada"
  },
  Task_36143_Desc = {
    Text = "Resonancia 3 veces en el evento de investigación \"@1@2\""
  },
  Task_36143_Desc2 = {
    Text = "En la investigación del evento\"estrellas retorcidas\"se resonó 3 veces"
  },
  Task_36143_Name2 = {
    Text = "Eco ansioso"
  },
  Task_36144_Desc = {
    Text = "Completar el evento de investigación \"Estrellas retorcidas\" dificultad difícil"
  },
  Task_36144_Name = {
    Text = "Rechazar llamada·Difícil"
  },
  Task_36145_Desc = {
    Text = "Resonancia 8 veces en el evento de investigación \"@1@2\""
  },
  Task_36145_Desc2 = {
    Text = "En la investigación del evento\"estrellas retorcidas\"se resonó 8 veces"
  },
  Task_36145_Name2 = {
    Text = "Eco ansioso III"
  },
  Task_36155_Desc = {
    Text = "Cubrir al capitán mientras conduce"
  },
  Task_36155_Name = {Text = "Objetivo"},
  Task_36156_Desc = {
    Text = "Entrar a la sala de poder"
  },
  Task_36156_Name = {Text = "Objetivo"},
  Task_36157_Desc = {
    Text = "Buscar compañeros"
  },
  Task_36157_Name = {Text = "Objetivo"},
  Task_36158_Desc = {
    Text = "Resistir la ofensiva de marineros"
  },
  Task_36158_Name = {Text = "Objetivo"},
  Task_36159_Desc = {
    Text = "Acércate al \"Santo Niño\""
  },
  Task_36159_Name = {Text = "Objetivo"},
  Task_36160_Desc = {
    Text = "Resistir ataque"
  },
  Task_36160_Name = {Text = "Objetivo"},
  Task_36161_Desc = {
    Text = "Volver a la cabina"
  },
  Task_36161_Name = {Text = "Objetivo"},
  Task_36162_Desc = {
    Text = "Rechaza a los enemigos"
  },
  Task_36162_Name = {Text = "Objetivo"},
  Task_36163_Desc = {
    Text = "Ir a la cabina"
  },
  Task_36163_Name = {Text = "Objetivo"},
  Task_36164_Desc = {
    Text = "Dirígete a la sala de poder"
  },
  Task_36164_Name = {Text = "Objetivo"},
  Task_36169_Desc = {
    Text = "Ir a la plaza"
  },
  Task_36169_Name = {Text = "Objetivo"},
  Task_36316_Desc = {
    Text = "No tener más de 2 cartas de síntoma durante la superación"
  },
  Task_36316_Name = {
    Text = "Ahorro de energía"
  },
  Task_36317_Desc = {
    Text = "No tener más de 2 cartas de síntoma durante la superación"
  },
  Task_36317_Name = {
    Text = "Ahorro de energía"
  },
  Task_36359_Desc = {
    Text = "Encuentra 10 puntos de precipitación en el Capítulo 6 de la historia principal\"@1@2\""
  },
  Task_36359_Desc2 = {
    Text = "Encontrar 10 puntos de extracción del capítulo 6 de la línea principal \"estrellas retorcidas\""
  },
  Task_36359_Name2 = {
    Text = "Susurros ocultos VI"
  },
  Task_36622_Desc = {
    Text = "Controla a los aldeanos mutados"
  },
  Task_36622_Name = {Text = "Objetivo"},
  Task_36623_Desc = {
    Text = "Ir al dormitorio de Wanda"
  },
  Task_36623_Name = {Text = "Objetivo"},
  Task_36624_Desc = {
    Text = "Repele a los monstruos de disolución"
  },
  Task_36624_Name = {Text = "Objetivo"},
  Task_36842_Desc = {
    Text = "Pasar la Inmersión en la conciencia \"Todo sigue como siempre\": Normal"
  },
  Task_36842_Name = {
    Text = "Recompensa por completar"
  },
  Task_36864_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_36872_Desc = {
    Text = "Cada vez que usas un conocimiento de emergencia, la puntuación de investigación disminuye un 30%"
  },
  Task_36872_Name = {
    Text = "Sobrecarga mental <size=20><color=#747474>Cada uso de la emergencia reduce la puntuación de investigación en un 30%</color></size>"
  },
  Task_38749_Desc = {
    Text = "Consume 180 menofín"
  },
  Task_38750_Desc = {
    Text = "Usar asistencia 3 veces"
  },
  Task_38751_Desc = {
    Text = "Dale 10 likes a los exalumnos"
  },
  Task_38752_Desc = {
    Text = "Completa la prueba semanal"
  },
  Task_38753_Desc = {
    Text = "Ejecutar 3 asignaciones"
  },
  Task_38754_Desc = {
    Text = "Completa todas las misiones de entrenamiento"
  },
  Task_38755_Desc = {
    Text = "Inmersión Fantasmal, 1 victoria"
  },
  Task_38814_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 1 vez en \"Ciudad en el lago\""
  },
  Task_38815_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 5 veces en \"Ciudad en el lago\""
  },
  Task_38816_Desc = {
    Text = "Usa un Despertador del Reino del Caos para ganar 3 veces en \"Ciudad en el lago\""
  },
  Task_38817_Desc = {
    Text = "Ciudad en el lago · Carne"
  },
  Task_38818_Desc = {
    Text = "Pasar cualquier Recuerdo de \"Apocalipsis\""
  },
  Task_38819_Desc = {
    Text = "Pasar cualquier Recuerdo de \"Un Recuerdo\""
  },
  Task_38820_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 5 veces en \"Ciudad en el lago\""
  },
  Task_38821_Desc = {
    Text = "Usa un despertador del reino ultra para obtener 3 victorias en \"Ciudad en el lago\""
  },
  Task_38822_Desc = {
    Text = "Usa un Despertador del Reino Ultra para ganar 1 vez en «Ciudad en el lago»"
  },
  Task_38823_Desc = {
    Text = "Ciudad en el lago · Profundidades"
  },
  Task_38824_Desc = {
    Text = "Pasar cualquier Recuerdo de \"Fresia\""
  },
  Task_38825_Desc = {
    Text = "Pasar cualquier Recuerdo de \"El Pozo\""
  },
  Task_38826_Desc = {
    Text = "Inmersión en la conciencia"
  },
  Task_38827_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 3 veces en \"Ciudad en el lago\""
  },
  Task_38828_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 5 veces en \"Ciudad en el lago\""
  },
  Task_38829_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 1 vez en \"Ciudad en el lago\""
  },
  Task_38830_Desc = {
    Text = "Pasar cualquier Recuerdo de \"Espejismo\""
  },
  Task_38831_Desc = {
    Text = "Ciudad en el lago · Caos"
  },
  Task_38832_Desc = {
    Text = "Pasar cualquier Recuerdo de \"Realidad\""
  },
  Task_38833_Desc = {
    Text = "Ciudad en el lago · Recuerdos"
  },
  Task_38834_Desc = {
    Text = "Completa \"Ciudad Dorada\" en cualquier recuerdo"
  },
  Task_38835_Desc = {
    Text = "Usa un Despertador del Reino de la Carne para ganar 1 vez en \"Ciudad en el lago\""
  },
  Task_38836_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 5 veces en \"Ciudad en el lago\""
  },
  Task_38837_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 3 veces en \"Ciudad en el lago\""
  },
  Task_38838_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_38839_Desc = {
    Text = "Ciudad en el lago · Dimensión"
  },
  Task_38840_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_39279_Desc = {
    Text = "Cada vez que usas un conocimiento de emergencia, la puntuación de investigación disminuye un 20%. (Veces usadas: {s1})"
  },
  Task_39279_Name = {
    Text = "Rescate en la ilusión <size=20><color=#747474>Por cada uso de un conocimiento de emergencia, la puntuación de investigación se reduce en un 20% </color></size>"
  },
  Task_40465_Desc = {
    Text = "Activa resistencia a la muerte 1/2/3 veces, obtén 100/300/500 puntos"
  },
  Task_40465_Name = {
    Text = "Al borde de la muerte<size=20><color=#747474>Activa 1 vez resistencia a la muerte</color></size>"
  },
  Task_40466_Desc = {
    Text = "Activa resistencia a la muerte 1/2/3 veces, obtén 100/300/500 puntos"
  },
  Task_40466_Name = {
    Text = "Al borde de la muerte<size=20><color=#747474>Activa resistencia a la muerte más de 3 veces</color></size>"
  },
  Task_40467_Desc = {
    Text = "Activa resistencia a la muerte 1/2/3 veces, obtén 100/300/500 puntos"
  },
  Task_40467_Name = {
    Text = "Al borde de la muerte<size=20><color=#747474>Activa 2 veces resistencia a la muerte</color></size>"
  },
  Task_40468_Desc = {
    Text = "Poseer 5/6/7/8 creaciones, obtener 250/500/750/1000 puntos."
  },
  Task_40468_Name = {
    Text = "Colección de realidades<size=20><color=#747474>Posee 5 creaciones</color></size>"
  },
  Task_40469_Desc = {
    Text = "Tener 5/6/7/8 creaciones, obtener 250/500/750/1000 puntos."
  },
  Task_40469_Name = {
    Text = "Colección de realidades<size=20><color=#747474>Posee 7 creaciones</color></size>"
  },
  Task_40470_Desc = {
    Text = "Tener 5/6/7/8 creaciones, obtener 250/500/750/1000 puntos."
  },
  Task_40470_Name = {
    Text = "Colección de realidades<size=20><color=#747474>Posee 6 creaciones</color></size>"
  },
  Task_40471_Desc = {
    Text = "Gana la Batalla final en ≤11/10/9/8 turnos (+250/+500/+750/+1.000 pts)"
  },
  Task_40471_Name = {
    Text = "Sueño Veloz <size=20><color=#747474>Derrota al jefe en ≤8 turnos</color></size>"
  },
  Task_40472_Desc = {
    Text = "Gana la Batalla final en ≤11/10/9/8 turnos (+250/+500/+750/+1.000 pts)"
  },
  Task_40472_Name = {
    Text = "Sueño Veloz <size=20><color=#747474>Derrota al jefe en ≤8 turnos</color></size>"
  },
  Task_40473_Desc = {
    Text = "Gana la Batalla final en ≤11/10/9/8 turnos (+250/+500/+750/+1.000 pts)"
  },
  Task_40473_Name = {
    Text = "Sueño Veloz <size=20><color=#747474>Derrota al jefe en ≤9 turnos</color></size>"
  },
  Task_40474_Desc = {
    Text = "Gana la Batalla final en ≤11/10/9/8 turnos (+250/+500/+750/+1.000 pts)"
  },
  Task_40474_Name = {
    Text = "Sueño Veloz <size=20><color=#747474>Derrota al jefe en ≤10 turnos</color></size>"
  },
  Task_40475_Desc = {
    Text = "Gana la Batalla final en ≤11/10/9/8 turnos (+250/+500/+750/+1.000 pts)"
  },
  Task_40475_Name = {
    Text = "Sueño Veloz <size=20><color=#747474>Derrota al jefe en ≤11 turnos</color></size>"
  },
  Task_40476_Desc = {
    Text = "Gana la batalla final, gana 1000 puntos"
  },
  Task_40476_Name = {
    Text = "Estela del sueño final<size=20><color=#747474>Victoria en batalla de jefe</color></size>"
  },
  Task_41334_Desc = {
    Text = "Rechaza al jefe {s1}"
  },
  Task_41334_Name = {Text = "Objetivo"},
  Task_41367_Desc = {
    Text = "Completar el capítulo 3 de \"operación\""
  },
  Task_41368_Desc = {
    Text = "Completar el capítulo 5 de \"operación\""
  },
  Task_41369_Desc = {
    Text = "Completar el capítulo 4 de \"operación\""
  },
  Task_41370_Desc = {
    Text = "Completar el capítulo 2 de \"operación\""
  },
  Task_41371_Desc = {
    Text = "Valor de entrenamiento especial alcanza 325 por primera vez"
  },
  Task_41372_Desc = {
    Text = "Valor de entrenamiento especial alcanza 350 por primera vez"
  },
  Task_41373_Desc = {
    Text = "Valor de entrenamiento especial alcanza 225 por primera vez"
  },
  Task_41374_Desc = {
    Text = "Valor de entrenamiento especial alcanza 300 por primera vez"
  },
  Task_41375_Desc = {
    Text = "Valor de entrenamiento especial alcanza 100 por primera vez"
  },
  Task_41376_Desc = {
    Text = "Valor de entrenamiento especial alcanza 150 por primera vez"
  },
  Task_41377_Desc = {
    Text = "Valor de entrenamiento especial alcanza 50 por primera vez"
  },
  Task_41380_Desc = {
    Text = "Completa todas las misiones de recuerdos anteriores"
  },
  Task_43476_Desc = {
    Text = "El Guardián del Secreto alcanzó el nivel 55"
  },
  Task_43476_Name = {
    Text = "Prueba del Guardián del Secreto IV"
  },
  Task_43477_Desc = {
    Text = "El Guardián del Secreto alcanzó el nivel 45"
  },
  Task_43477_Name = {
    Text = "Prueba del Guardián del Secreto III"
  },
  Task_43514_Desc = {
    Text = "Rechaza a Glen y compañía"
  },
  Task_43514_Name = {Text = "Objetivo"},
  Task_43561_Desc = {
    Text = "Pasar Capítulo Olvidado, capítulo 6 «Estrellas retorcidas»"
  },
  Task_43562_Desc = {
    Text = "Pasar Capítulo Olvidado, capítulo 5 «Ojo de tormenta»"
  },
  Task_43563_Desc = {
    Text = "Pasar Capítulo Olvidado, capítulo 3 «Cuidado con los perros peligrosos»"
  },
  Task_43564_Desc = {
    Text = "Pasar Capítulo Olvidado, capítulo 6 «Estrellas retorcidas»: Dificultad"
  },
  Task_43565_Desc = {
    Text = "Pasar Capítulo Olvidado, capítulo 4 «En el Silencio»: Dificultad"
  },
  Task_43566_Desc = {
    Text = "Pasar Capítulo Olvidado, capítulo 3 «Cuidado con los perros peligrosos»: Dificultad"
  },
  Task_43567_Desc = {
    Text = "Pasar Capítulo Olvidado, capítulo 5 «Ojo de tormenta»: Dificultad"
  },
  Task_43568_Desc = {
    Text = "Pasar Capítulo Olvidado, capítulo 4 «En el Silencio»"
  },
  Task_43822_Desc = {
    Text = "Posee 1 entidad despertada de nivel 80"
  },
  Task_43822_Name = {
    Text = "\"Poder supremo\"I"
  },
  Task_43824_Desc = {
    Text = "Un daño de 250000"
  },
  Task_43824_Name = {
    Text = "El dolor insoportable de la vida IV"
  },
  Task_43825_Desc = {
    Text = "Un daño de 500000"
  },
  Task_43825_Name = {
    Text = "El dolor insoportable de la vida V"
  },
  Task_43826_Desc = {
    Text = "Un daño de 50000"
  },
  Task_43826_Name = {
    Text = "El Dolor Insoportable de la Vida II"
  },
  Task_43827_Desc = {
    Text = "Un daño de 100000"
  },
  Task_43827_Name = {
    Text = "El dolor insoportable de la vida III"
  },
  Task_43828_Desc = {
    Text = "Posee 3 entidades despertadas de nivel 80"
  },
  Task_43828_Name = {
    Text = "\"Poder supremo\"III"
  },
  Task_43829_Desc = {
    Text = "Posee 2 entidades despertadas de nivel 80"
  },
  Task_43829_Name = {
    Text = "\"Poder supremo\"II"
  },
  Task_43831_Desc = {
    Text = "Aplica 10000 capas de veneno al enemigo"
  },
  Task_43831_Name = {
    Text = "Veneno de la realidad I"
  },
  Task_43832_Desc = {
    Text = "Clear Psyche Deepdive \"A Knight's Wish\""
  },
  Task_43832_Name = {
    Text = "Las mil y una noches"
  },
  Task_43833_Desc = {
    Text = "Pasar Inmersión en la conciencia \"Banquete ardiente\""
  },
  Task_43833_Name = {
    Text = "Nada nuevo bajo la luz de la luna"
  },
  Task_43834_Desc = {
    Text = "Completa \"Oda a la Rosa\" en dificultad difícil en el Registro de Despliegue"
  },
  Task_43834_Name = {
    Text = "La rosa roja no se quedará en silencio · Difícil"
  },
  Task_43835_Desc = {
    Text = "Completa \"Magia de la Historia\" en dificultad difícil en el Registro de Despliegue"
  },
  Task_43835_Name = {
    Text = "Infancia simple - Difícil"
  },
  Task_43836_Desc = {
    Text = "Completa \"Magia de la Historia\" en el Registro de Despliegue"
  },
  Task_43836_Name = {
    Text = "Infancia simple"
  },
  Task_43837_Desc = {
    Text = "Completa \"Sombra Fantasmal de la Ciudad Lluviosa\" en dificultad difícil en el Registro de Despliegue"
  },
  Task_43837_Name = {
    Text = "Bruja de la era · Difícil"
  },
  Task_43838_Desc = {
    Text = "Completa \"Sombra Fantasmal de la Ciudad Lluviosa\" en el Registro de Despliegue"
  },
  Task_43838_Name = {
    Text = "Bruja de la era"
  },
  Task_43839_Desc = {
    Text = "Completa \"Oda a la Rosa\" en el Registro de Despliegue"
  },
  Task_43839_Name = {
    Text = "La rosa roja no se quedará en silencio"
  },
  Task_43840_Desc = {
    Text = "En la confrontación de traphase, pelea 2000 veces"
  },
  Task_43840_Name = {
    Text = "Superposición de fase V"
  },
  Task_43843_Desc = {
    Text = "Descomponer una rueda de destino SSR"
  },
  Task_43843_Name = {
    Text = "Objetos externos"
  },
  Task_43844_Desc = {
    Text = "Acumulación de la rueda del destino 700 veces"
  },
  Task_43844_Name = {
    Text = "El futuro del entrelazamiento cuántico I"
  },
  Task_43845_Desc = {
    Text = "Mejorar la habilidad del despertador 1000 veces"
  },
  Task_43845_Name = {
    Text = "\"Maestría en todas las armas\"VIII"
  },
  Task_43846_Desc = {
    Text = "Mejorar la habilidad del despertador 1100 veces"
  },
  Task_43846_Name = {
    Text = "\"Maestría en todas las armas\"IX"
  },
  Task_43847_Desc = {
    Text = "Mejorar la habilidad del despertador 1200 veces"
  },
  Task_43847_Name = {
    Text = "\"Maestría en todas las armas\"X"
  },
  Task_43849_Desc = {
    Text = "Descomponer 100 ruedas de vida"
  },
  Task_43849_Name = {
    Text = "Preciosa curiosidad"
  },
  Task_43850_Desc = {
    Text = "Descomponer 200 ruedas de destino"
  },
  Task_43850_Name = {
    Text = "El placer de desmembrar"
  },
  Task_43851_Desc = {
    Text = "Descomponer 300 ruedas de destino"
  },
  Task_43851_Name = {
    Text = "El universo en una cáscara de nuez"
  },
  Task_43863_Desc = {
    Text = "En la confrontación de traphase, pelea 1000 veces"
  },
  Task_43863_Name = {
    Text = "Superposición de fase IV"
  },
  Task_43864_Desc = {
    Text = "En la confrontación de traphase, pelea 500 veces"
  },
  Task_43864_Name = {
    Text = "Superposición de fase III"
  },
  Task_43866_Desc = {
    Text = "Completar 100 inmersiones fantasmales"
  },
  Task_43866_Name = {
    Text = "Aventura superficial"
  },
  Task_43867_Desc = {
    Text = "En la confrontación de traphase, pelea 250 veces"
  },
  Task_43867_Name = {
    Text = "Superposición de fase II"
  },
  Task_43868_Desc = {
    Text = "En la confrontación de traphase, pelea 100 veces"
  },
  Task_43868_Name = {
    Text = "Superposición de fase I"
  },
  Task_43869_Desc = {
    Text = "La tasa de sintonización con 40 despertadores alcanza el nivel 10"
  },
  Task_43869_Name = {
    Text = "Todos son mis alas"
  },
  Task_43873_Desc = {
    Text = "Acumulación de la rueda del destino 600 veces"
  },
  Task_43873_Name = {
    Text = "Destino entrelazado VI"
  },
  Task_43874_Desc = {
    Text = "Acumulación de la rueda del destino 500 veces"
  },
  Task_43874_Name = {
    Text = "Destino entrelazado V"
  },
  Task_43875_Desc = {
    Text = "Acumulación de la rueda del destino 400 veces"
  },
  Task_43875_Name = {
    Text = "Destino entrelazado IV"
  },
  Task_43876_Desc = {
    Text = "Acumulación de la rueda del destino 300 veces"
  },
  Task_43876_Name = {
    Text = "Destino entrelazado III"
  },
  Task_43877_Desc = {
    Text = "Acumulación de la rueda del destino 200 veces"
  },
  Task_43877_Name = {
    Text = "Destino entrelazado II"
  },
  Task_43878_Desc = {
    Text = "Acumulación de la rueda del destino 100 veces"
  },
  Task_43878_Name = {
    Text = "Destino entrelazado I"
  },
  Task_43880_Desc = {
    Text = "Activación del despertador, iluminando 600 veces"
  },
  Task_43880_Name = {
    Text = "Llamada desconocida"
  },
  Task_43881_Desc = {
    Text = "Activación del despertador, iluminando 500 veces"
  },
  Task_43881_Name = {
    Text = "Fusión del espíritu y la carne IV"
  },
  Task_43882_Desc = {
    Text = "Activación del despertador, iluminando 400 veces"
  },
  Task_43882_Name = {
    Text = "Fusión del espíritu y la carne III"
  },
  Task_43883_Desc = {
    Text = "Completar el errante \"Como una canción esculpida\" dificultad difícil"
  },
  Task_43883_Name = {
    Text = "El secreto de Aleph·Difícil"
  },
  Task_43884_Desc = {
    Text = "Completar el errante \"Sangre y arena\" dificultad difícil"
  },
  Task_43884_Name = {
    Text = "Así habló la bestia·Difícil"
  },
  Task_43885_Desc = {
    Text = "Pasar Inmersión en la conciencia \"Un paso de distancia\""
  },
  Task_43885_Name = {
    Text = "Mensajero de circuitos"
  },
  Task_43886_Desc = {
    Text = "Pasar Inmersión en la conciencia \"Todo sigue como siempre\""
  },
  Task_43886_Name = {
    Text = "Ciudades invisibles"
  },
  Task_43887_Desc = {
    Text = "Completar el errante \"El deseo del caballero\" dificultad difícil"
  },
  Task_43887_Name = {
    Text = "Las mil y una noches · Difícil"
  },
  Task_43888_Desc = {
    Text = "Pasar Inmersión en la conciencia \"Banquete ardiente\": Dificultad"
  },
  Task_43888_Name = {
    Text = "Nada nuevo bajo la luz de la luna · Difícil"
  },
  Task_43889_Desc = {
    Text = "Clear Psyche Deepdive \"Melodic Sculpting\""
  },
  Task_43889_Name = {
    Text = "El secreto de Aleph"
  },
  Task_43890_Desc = {
    Text = "Clear Psyche Deepdive \"Blood and Sand\""
  },
  Task_43890_Name = {
    Text = "Así habló la bestia"
  },
  Task_43891_Desc = {
    Text = "Clear Psyche Deepdive \"Twisted Core\""
  },
  Task_43891_Name = {
    Text = "¿Sueñan los autómatas?"
  },
  Task_43892_Desc = {
    Text = "Pasar Inmersión en la conciencia \"Descendiente Pálido\""
  },
  Task_43892_Name = {Text = "Mi Demian"},
  Task_43893_Desc = {
    Text = "Aplica 25000 capas de veneno al enemigo"
  },
  Task_43893_Name = {
    Text = "Veneno de la realidad II"
  },
  Task_43896_Desc = {
    Text = "Pasar Inmersión en la conciencia \"Un paso de distancia\": Dificultad"
  },
  Task_43896_Name = {
    Text = "Mensajero de Circuitos·Difícil"
  },
  Task_43897_Desc = {
    Text = "Realizar 10000 ceremonias de despertar"
  },
  Task_43897_Name = {
    Text = "Cantante de sabiduría"
  },
  Task_43898_Desc = {
    Text = "Completar el errante \"Núcleo retorcido\" dificultad difícil"
  },
  Task_43898_Name = {
    Text = "¿Sueñan los autómatas?·Difícil"
  },
  Task_43899_Desc = {
    Text = "Se han consumido un total de 100000 sellos negros"
  },
  Task_43899_Name = {
    Text = "Bienvenido\"Luz\"IV"
  },
  Task_43900_Desc = {
    Text = "Se han consumido un total de 50000 sellos negros"
  },
  Task_43900_Name = {
    Text = "Bienvenido\"Luz\"III"
  },
  Task_43901_Desc = {
    Text = "Se han consumido un total de 25000 sellos negros"
  },
  Task_43901_Name = {
    Text = "Bienvenido\"Luz\"II"
  },
  Task_43902_Desc = {
    Text = "Se han consumido un total de 10000 sellos negros"
  },
  Task_43902_Name = {
    Text = "Bienvenido \"Luz\" I"
  },
  Task_43903_Desc = {
    Text = "Posee 100 contratos de nivel 12"
  },
  Task_43903_Name = {
    Text = "Guardador Tabú III"
  },
  Task_43904_Desc = {
    Text = "Posee 150 contratos de nivel 12"
  },
  Task_43904_Name = {
    Text = "Guardador Tabú IV"
  },
  Task_43905_Desc = {
    Text = "Poseer 25 pactos de nivel 12"
  },
  Task_43905_Name = {
    Text = "Guardador Tabú I"
  },
  Task_43906_Desc = {
    Text = "Poseer 50 pactos de nivel 12"
  },
  Task_43906_Name = {
    Text = "Guardador Tabú II"
  },
  Task_43907_Desc = {
    Text = "Realiza 2500 ceremonias de despertar"
  },
  Task_43907_Name = {
    Text = "Cantor de almas II"
  },
  Task_43908_Desc = {
    Text = "Realiza 5000 ceremonias de despertar"
  },
  Task_43908_Name = {
    Text = "Cantor de almas III"
  },
  Task_43909_Desc = {
    Text = "Realiza 500 ceremonias de despertar"
  },
  Task_43909_Name = {
    Text = "El genio guardián de secretos V"
  },
  Task_43910_Desc = {
    Text = "Realizar 1000 ceremonias de despertar"
  },
  Task_43910_Name = {
    Text = "Cantor de almas I"
  },
  Task_43911_Desc = {
    Text = "Pasar Inmersión en la conciencia \"Descendiente Pálido\": Dificultad"
  },
  Task_43911_Name = {
    Text = "Mi Demian·Difícil"
  },
  Task_43916_Desc = {
    Text = "Cambiar el avatar más de 3 veces en un día"
  },
  Task_43916_Name = {
    Text = "Maestro del disfraz"
  },
  Task_43917_Desc = {
    Text = "Habla con el Despertado 100 veces en el dormitorio"
  },
  Task_43917_Name = {
    Text = "Hoy terminamos la conversación aquí"
  },
  Task_43918_Desc = {
    Text = "Completar la transcripción del pacto 250 veces"
  },
  Task_43918_Name = {
    Text = "Algo no está bien"
  },
  Task_43919_Desc = {
    Text = "Completar la transcripción del pacto 100 veces"
  },
  Task_43919_Name = {
    Text = "Escribir como un dios"
  },
  Task_43921_Desc = {
    Text = "Completar la transcripción del pacto 500 veces"
  },
  Task_43921_Name = {
    Text = "Nueva edición"
  },
  Task_43923_Desc = {
    Text = "Un daño de 10000"
  },
  Task_43923_Name = {
    Text = "El Dolor Insoportable de la Vida I"
  },
  Task_43928_Desc = {
    Text = "La tasa de sintonización con 30 despertadores alcanza el nivel 10"
  },
  Task_43928_Name = {
    Text = "\"Análisis del 'Amor'\""
  },
  Task_43930_Desc = {
    Text = "La tasa de sintonización con 16 despertadores alcanza el nivel 10"
  },
  Task_43930_Name = {
    Text = "Diálogo entre corazón y espíritu"
  },
  Task_43932_Desc = {
    Text = "La tasa de sintonización con 20 despertadores alcanza el nivel 10"
  },
  Task_43932_Name = {
    Text = "Lector de Almas"
  },
  Task_43934_Desc = {
    Text = "Desbloquear la forma de génesis de Ramona"
  },
  Task_43934_Name = {
    Text = "Junto a la chica"
  },
  Task_43936_Desc = {
    Text = "La tasa de sintonización con 12 despertadores alcanza el nivel 10"
  },
  Task_43936_Name = {
    Text = "Tocando suavemente el corazón dormido"
  },
  Task_43937_Desc = {
    Text = "Inicio de sesión acumulado 300 días"
  },
  Task_43937_Name = {
    Text = "Una determinación firme"
  },
  Task_43938_Desc = {
    Text = "Inicio de sesión acumulado 365 días"
  },
  Task_43938_Name = {
    Text = "Una noche estrellada"
  },
  Task_43943_Desc = {
    Text = "Inicio de sesión acumulado 120 días"
  },
  Task_43943_Name = {
    Text = "Una mañana común"
  },
  Task_43944_Desc = {
    Text = "Inicio de sesión acumulado 150 días"
  },
  Task_43944_Name = {
    Text = "Un café insípido"
  },
  Task_43945_Desc = {
    Text = "Inicio de sesión acumulado 180 días"
  },
  Task_43945_Name = {
    Text = "Una conversación simple"
  },
  Task_43946_Desc = {
    Text = "Inicio de sesión acumulado 240 días"
  },
  Task_43946_Name = {
    Text = "Un corazón ardiente"
  },
  Task_43948_Desc = {
    Text = "Obtener 30 tipos diferentes de ruedas del destino"
  },
  Task_43948_Name = {
    Text = "Controlador de lo efímero"
  },
  Task_43949_Desc = {
    Text = "Obtener 20 tipos diferentes de ruedas del destino"
  },
  Task_43949_Name = {
    Text = "Aprendiz del destino II"
  },
  Task_43950_Desc = {
    Text = "Obtener 10 tipos diferentes de ruedas del destino"
  },
  Task_43950_Name = {
    Text = "Aprendiz del destino I"
  },
  Task_43953_Desc = {
    Text = "Obtener 40 tipos diferentes de ruedas del destino"
  },
  Task_43953_Name = {
    Text = "Tejedor del destino"
  },
  Task_43957_Desc = {
    Text = "Usar 1 vez asistencia"
  },
  Task_43957_Name = {
    Text = "Salir con amigos"
  },
  Task_43958_Desc = {
    Text = "Modificar mensaje de perfil"
  },
  Task_43958_Name = {
    Text = "Hola, mundo"
  },
  Task_43959_Desc = {
    Text = "1000 me gusta"
  },
  Task_43959_Name = {
    Text = "Cuando la alabanza llama a la puerta"
  },
  Task_43961_Desc = {
    Text = "Me gusta 100 veces"
  },
  Task_43961_Name = {
    Text = "Un pequeño paso fuera del corazón"
  },
  Task_43962_Desc = {
    Text = "Me gusta 50 veces"
  },
  Task_43962_Name = {
    Text = "Intento insignificante"
  },
  Task_43964_Desc = {
    Text = "Sigue a 100 exalumnos"
  },
  Task_43964_Name = {
    Text = "Cuando las estrellas brillan"
  },
  Task_43965_Desc = {
    Text = "Sigue a 1 exalumno"
  },
  Task_43965_Name = {
    Text = "¿Tu nombre?"
  },
  Task_43966_Desc = {
    Text = "Inicio de sesión acumulado 500 días"
  },
  Task_43966_Name = {
    Text = "El sol de Kadath sigue saliendo como siempre"
  },
  Task_43967_Desc = {
    Text = "Activación del despertador, iluminando 60 veces"
  },
  Task_43967_Name = {
    Text = "Encuentro del espíritu y el corazón V"
  },
  Task_43968_Desc = {
    Text = "Activación del despertador, iluminando 100 veces"
  },
  Task_43968_Name = {
    Text = "Esperando en las sombras"
  },
  Task_43969_Desc = {
    Text = "Activación del despertador, iluminando 30 veces"
  },
  Task_43969_Name = {
    Text = "Encuentro del espíritu y el corazón III"
  },
  Task_43970_Desc = {
    Text = "Activación del despertador, iluminando 45 veces"
  },
  Task_43970_Name = {
    Text = "Encuentro del espíritu y el corazón IV"
  },
  Task_43972_Desc = {
    Text = "Activación del despertador, iluminando 15 veces"
  },
  Task_43972_Name = {
    Text = "Encuentro del espíritu y el corazón II"
  },
  Task_43973_Desc = {
    Text = "Posee 4 entidades despertadas de nivel 80"
  },
  Task_43973_Name = {
    Text = "\"Poder supremo\"IV"
  },
  Task_43975_Desc = {
    Text = "Activación del despertador, iluminando 200 veces"
  },
  Task_43975_Name = {
    Text = "Fusión del espíritu y la carne I"
  },
  Task_43976_Desc = {
    Text = "Activación del despertador, iluminando 300 veces"
  },
  Task_43976_Name = {
    Text = "Fusión del espíritu y la carne II"
  },
  Task_44231_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 1 vez en «Camino del Santuario»"
  },
  Task_44232_Desc = {
    Text = "Usa un despertador del reino ultra para obtener 3 victorias en \"Camino del Santuario\""
  },
  Task_44233_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 2 veces en \"Camino del Santuario\""
  },
  Task_44234_Desc = {
    Text = "Pasar cualquier dificultad de \"Disputa\""
  },
  Task_44235_Desc = {
    Text = "Pasar cualquier dificultad de \"Paranoia\""
  },
  Task_44236_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 1 vez en \"Camino del Santuario\""
  },
  Task_44237_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 3 veces en \"Camino del Santuario\""
  },
  Task_44238_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 2 veces en \"Camino del Santuario\""
  },
  Task_44239_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 1 vez en \"Camino del Santuario\""
  },
  Task_44240_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 3 veces en \"Camino del Santuario\""
  },
  Task_44241_Desc = {
    Text = "\"Compra 150 veces en la \"Venta Mágica de Big John\"\""
  },
  Task_44242_Desc = {
    Text = "\"Compra 200 veces en la \"Venta Mágica de Big John\"\""
  },
  Task_44243_Desc = {
    Text = "\"Compra 100 veces en la \"Venta Mágica de Big John\"\""
  },
  Task_44244_Desc = {
    Text = "Compra 200 veces en \"La tienda de la Sra. Grey\""
  },
  Task_44245_Desc = {
    Text = "Compra 150 veces en \"La tienda de la Sra. Grey\""
  },
  Task_44246_Desc = {
    Text = "Compra 100 veces en \"La tienda de la Sra. Grey\""
  },
  Task_44247_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 3 veces en \"Camino del Santuario\""
  },
  Task_44248_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 2 veces en \"Camino del Santuario\""
  },
  Task_44249_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 1 vez en \"Camino del Santuario\""
  },
  Task_44250_Desc = {
    Text = "Pasar cualquier dificultad de \"Confesión\""
  },
  Task_44251_Desc = {
    Text = "Lugar de venta benéfica de la iglesia"
  },
  Task_44252_Desc = {
    Text = "Comprar 100 veces en la \"Venta Especial de Smith\""
  },
  Task_44253_Desc = {
    Text = "Comprar 200 veces en la \"Venta Especial de Smith\""
  },
  Task_44254_Desc = {
    Text = "Comprar 150 veces en la \"Venta Especial de Smith\""
  },
  Task_44255_Desc = {
    Text = "Camino de la iglesia·profundidades del mar"
  },
  Task_44256_Desc = {
    Text = "Camino de la iglesia·ultra"
  },
  Task_44257_Desc = {
    Text = "Camino de la iglesia·caos"
  },
  Task_44258_Desc = {
    Text = "Pasar cualquier dificultad de \"Demanda\""
  },
  Task_44259_Desc = {
    Text = "Completar todos los niveles de \"camino de la iglesia\" en cualquier dificultad"
  },
  Task_44260_Desc = {
    Text = "Pasar cualquier dificultad de \"Acusación\""
  },
  Task_44261_Desc = {
    Text = "Usa un despertador del dominio del mar profundo para ganar 2 veces en \"Camino del Santuario\""
  },
  Task_44262_Desc = {
    Text = "Camino de la iglesia·sangre y carne"
  },
  Task_44263_Desc = {
    Text = "Camino de la iglesia·crecimiento"
  },
  Task_44264_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_44567_Desc = {
    Text = "Detener a Sofía"
  },
  Task_44567_Name = {Text = "Objetivo"},
  Task_45665_Desc = {
    Text = "Pasar la Inmersión en la conciencia \"La Caída del Gigante\": Normal"
  },
  Task_45665_Name = {
    Text = "Recompensa por completar"
  },
  Task_45666_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_46575_Desc = {
    Text = "Usa un despertador del dominio ultra para superar \"Memoria Inconsciente\" en cualquier dificultad"
  },
  Task_46576_Desc = {
    Text = "Completa \"Espejo\" en cualquier dificultad"
  },
  Task_46577_Desc = {
    Text = "Usa un despertador del reino de la carne para completar \"Cerebro reptil\" en cualquier dificultad"
  },
  Task_46578_Desc = {
    Text = "Codificación de Memoria·Carne"
  },
  Task_46579_Desc = {
    Text = "Pasar cualquier dificultad de \"Cerebro Reptil\""
  },
  Task_46580_Desc = {
    Text = "Usa un despertador del reino de la carne para completar \"Memoria Inconsciente\" en cualquier dificultad"
  },
  Task_46581_Desc = {
    Text = "Codificación de memoria: Mar Profundo"
  },
  Task_46582_Desc = {
    Text = "Pasar cualquier dificultad de \"Memoria Inconsciente\""
  },
  Task_46583_Desc = {
    Text = "Usa un despertador del reino del caos para completar \"Curva del Olvido\" en cualquier dificultad"
  },
  Task_46584_Desc = {
    Text = "Usa un despertador del reino del caos para completar \"Espejo\" en cualquier dificultad"
  },
  Task_46585_Desc = {
    Text = "Usa un despertador del reino del caos para completar \"Amígdala\" en cualquier dificultad"
  },
  Task_46586_Desc = {
    Text = "Usa un despertador del reino del caos para completar \"Cerebro reptil\" en cualquier dificultad."
  },
  Task_46587_Desc = {
    Text = "Usa un despertador del reino del caos para completar \"Memoria Inconsciente\" en cualquier dificultad"
  },
  Task_46588_Desc = {
    Text = "Usa un despertador del reino del mar profundo para completar \"Espejo\" en cualquier dificultad"
  },
  Task_46589_Desc = {
    Text = "Usa un despertador del Dominio del Mar Profundo para completar \"Curva del Olvido\" en cualquier dificultad"
  },
  Task_46590_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para superar \"Memoria Inconsciente\" en cualquier dificultad"
  },
  Task_46591_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para superar \"Cerebro reptil\" en cualquier dificultad"
  },
  Task_46592_Desc = {
    Text = "Usa un despertador del reino del mar profundo para superar \"Amígdala\" en cualquier dificultad"
  },
  Task_46593_Desc = {
    Text = "Completar todos los niveles de \"Codificación de Memorias\"en cualquier dificultad"
  },
  Task_46594_Desc = {
    Text = "Completa \"Curva del Olvido\" en cualquier dificultad"
  },
  Task_46595_Desc = {
    Text = "Codificación de memoria: Caos"
  },
  Task_46596_Desc = {
    Text = "Pasar cualquier dificultad de \"Amígdala\""
  },
  Task_46597_Desc = {
    Text = "Usa un Despertador del Reino Ultra para completar \"Curva del Olvido\" en cualquier dificultad"
  },
  Task_46598_Desc = {
    Text = "Usa un despertador del reino ultra para completar \"Espejo\" en cualquier dificultad"
  },
  Task_46599_Desc = {
    Text = "Usa un despertador del reino de la carne para completar \"Curva del Olvido\" en cualquier dificultad"
  },
  Task_46600_Desc = {
    Text = "Usa un despertador del reino de la carne para completar \"Espejo\" en cualquier dificultad"
  },
  Task_46601_Desc = {
    Text = "Usa un despertador del reino de la carne para completar \"Amígdala\" en cualquier dificultad"
  },
  Task_46602_Desc = {
    Text = "Codificación de memoria: Emergencia"
  },
  Task_46603_Desc = {
    Text = "Usa un Despertador del Reino Ultra para completar \"Amígdala\" en cualquier dificultad"
  },
  Task_46604_Desc = {
    Text = "Usa un despertador del reino ultra para superar \"Cerebro reptil\" en cualquier dificultad"
  },
  Task_46605_Desc = {
    Text = "Codificación de Memoria·Transdimensional"
  },
  Task_46624_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_46798_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_46798_Name = {Text = "200 puntos"},
  Task_46799_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_46799_Name = {Text = "450 puntos"},
  Task_46806_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_46806_Name = {Text = "50 puntos"},
  Task_46807_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_46807_Name = {Text = "100 puntos"},
  Task_46808_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_46808_Name = {Text = "150 puntos"},
  Task_46809_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_46809_Name = {
    Text = "1500 puntos"
  },
  Task_46810_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_46810_Name = {Text = "250 puntos"},
  Task_46811_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_46811_Name = {Text = "300 puntos"},
  Task_46812_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_46812_Name = {Text = "350 puntos"},
  Task_46821_Desc = {
    Text = "Logra 6 victorias en esta temporada"
  },
  Task_46821_Name = {
    Text = "6 victorias"
  },
  Task_46822_Desc = {
    Text = "Logra 3 victorias en esta temporada"
  },
  Task_46822_Name = {
    Text = "3 victorias"
  },
  Task_46823_Desc = {
    Text = "Logra 1 victoria en esta temporada"
  },
  Task_46823_Name = {Text = "1 victoria"},
  Task_46826_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_46826_Name = {
    Text = "1450 puntos"
  },
  Task_46827_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_46827_Name = {
    Text = "1400 puntos"
  },
  Task_46828_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_46828_Name = {
    Text = "1350 puntos"
  },
  Task_46829_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_46829_Name = {
    Text = "1300 puntos"
  },
  Task_46830_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_46830_Name = {
    Text = "1250 puntos"
  },
  Task_46831_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_46831_Name = {
    Text = "1200 puntos"
  },
  Task_46832_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_46832_Name = {
    Text = "1150 puntos"
  },
  Task_46833_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_46833_Name = {
    Text = "1100 puntos"
  },
  Task_46834_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_46834_Name = {
    Text = "1050 puntos"
  },
  Task_46835_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_46835_Name = {
    Text = "1000 puntos"
  },
  Task_46836_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_46836_Name = {Text = "600 puntos"},
  Task_46837_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_46837_Name = {Text = "650 puntos"},
  Task_46838_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_46838_Name = {Text = "500 puntos"},
  Task_46839_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_46839_Name = {Text = "550 puntos"},
  Task_46840_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_46840_Name = {Text = "800 puntos"},
  Task_46841_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_46841_Name = {Text = "850 puntos"},
  Task_46842_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_46842_Name = {Text = "700 puntos"},
  Task_46843_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_46843_Name = {Text = "750 puntos"},
  Task_46844_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_46844_Name = {Text = "900 puntos"},
  Task_46845_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_46845_Name = {Text = "950 puntos"},
  Task_46846_Desc = {
    Text = "Logra 10 victorias en esta temporada"
  },
  Task_46846_Name = {
    Text = "10 victorias"
  },
  Task_46847_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_46847_Name = {Text = "400 puntos"},
  Task_46850_Desc = {
    Text = "Logra 10 victorias en esta temporada"
  },
  Task_46850_Name = {
    Text = "10 victorias"
  },
  Task_46852_Desc = {
    Text = "Logra 3 victorias en esta temporada"
  },
  Task_46852_Name = {
    Text = "3 victorias"
  },
  Task_46853_Desc = {
    Text = "Logra 6 victorias en esta temporada"
  },
  Task_46853_Name = {
    Text = "6 victorias"
  },
  Task_46854_Desc = {
    Text = "Logra 1 victoria en esta temporada"
  },
  Task_46854_Name = {Text = "1 victoria"},
  Task_47794_Desc = {
    Text = "Completar todas las fisuras del reino oscuro VII"
  },
  Task_47795_Desc = {
    Text = "Completar todas las fisuras del reino oscuro I"
  },
  Task_47796_Desc = {
    Text = "Completar todas las fisuras del reino oscuro III"
  },
  Task_47797_Desc = {
    Text = "Completar todas las fisuras del reino oscuro V"
  },
  Task_47799_Desc = {
    Text = "Completar todas las fisuras del reino oscuro IV"
  },
  Task_47800_Desc = {
    Text = "Completar todas las fisuras del reino oscuro VI"
  },
  Task_47801_Desc = {
    Text = "Superar todas las fisuras del reino oscuro VIII"
  },
  Task_47802_Desc = {
    Text = "Completar todas las fisuras del reino oscuro II"
  },
  Task_48166_Desc = {
    Text = "Rechaza a Rogers y compañía"
  },
  Task_48166_Name = {Text = "Objetivo"},
  Task_48167_Desc = {
    Text = "Vence a la Sombra\"24\""
  },
  Task_48167_Name = {Text = "Objetivo"},
  Task_48733_CompleteCondDesc = {
    Text = "Nivel total de despacho>={s1}"
  },
  Task_48733_Desc = {
    Text = "El museo obtuvo sus tesoros de la iglesia derrumbada y los artefactos rotos, y tú obtuviste los tuyos.\nCada uno tomó lo que necesitaba"
  },
  Task_48733_Name = {
    Text = "Misión de investigación: Creencias panteístas"
  },
  Task_48733_UnlockCondDesc = {
    Text = "Guardián disponible a nivel 40"
  },
  Task_48734_CompleteCondDesc = {
    Text = "Nivel total de despacho>={s1}"
  },
  Task_48734_Desc = {
    Text = "Olvida tu conocimiento, olvida tu propósito.\n¿Qué es la verdad? Ellos te lo dirán"
  },
  Task_48734_Name = {
    Text = "Misión de investigación: Teoría A Priori"
  },
  Task_48734_UnlockCondDesc = {
    Text = "Guardián disponible a nivel 30"
  },
  Task_48735_CompleteCondDesc = {
    Text = "Nivel total de despacho>={s1}"
  },
  Task_48735_Desc = {
    Text = "La geografía es una mentira de los poderosos.\nCuidado con las curvas de nivel"
  },
  Task_48735_Name = {
    Text = "Misión de investigación: Exploración y Cartografía"
  },
  Task_48735_UnlockCondDesc = {
    Text = "Guardián disponible a nivel 20"
  },
  Task_48736_CompleteCondDesc = {
    Text = "Nivel total de despacho>={s1}"
  },
  Task_48736_Desc = {
    Text = "Recogí dos promesas poco confiables y un sueño inolvidable"
  },
  Task_48736_Name = {
    Text = "Tarea de investigación: Fantasma del Reino Secreto"
  },
  Task_48736_UnlockCondDesc = {
    Text = "Guardián disponible a nivel 50"
  },
  Task_48775_Desc = {
    Text = "La afinidad de Lily ha alcanzado el nivel 10"
  },
  Task_48776_Desc = {
    Text = "Aurita alcanzó el nivel 10 de afinidad"
  },
  Task_48777_Desc = {
    Text = "La afinidad de Desmayo ha alcanzado el nivel 10"
  },
  Task_48778_Desc = {
    Text = "La afinidad de Wanda ha alcanzado el nivel 10"
  },
  Task_48779_Desc = {
    Text = "La tasa de afinidad de Jenkin alcanza el nivel 10"
  },
  Task_48780_Desc = {
    Text = "La afinidad de Ogier alcanza el nivel 10"
  },
  Task_48781_Desc = {
    Text = "La afinidad de Liz ha alcanzado el nivel 10"
  },
  Task_48782_Desc = {
    Text = "La tasa de afinidad de Daphdail alcanza el nivel 10"
  },
  Task_48783_Desc = {
    Text = "La afinidad de la muñeca alcanzó el nivel 10"
  },
  Task_48784_Desc = {
    Text = "La afinidad de Celeste ha alcanzado el nivel 10"
  },
  Task_48785_Desc = {
    Text = "La tasa de afinidad de Aigis alcanzó el nivel 10"
  },
  Task_48786_Desc = {
    Text = "La afinidad de Murphy alcanzó el nivel 10"
  },
  Task_48787_Desc = {
    Text = "La afinidad de Sanga ha alcanzado el nivel 10"
  },
  Task_48788_Desc = {
    Text = "La afinidad de uvhash alcanzó el nivel 10"
  },
  Task_48789_Desc = {
    Text = "El índice de afinidad de Nautila ha alcanzado el nivel 10"
  },
  Task_48790_Desc = {
    Text = "\"24\" la tasa de afinidad alcanza el nivel 10"
  },
  Task_48791_Desc = {
    Text = "La afinidad de Agrippa alcanza el nivel 10"
  },
  Task_48792_Desc = {
    Text = "El nivel de afinidad de Faros alcanza el 10"
  },
  Task_48793_Desc = {
    Text = "La afinidad del bígaro alcanza el nivel 10"
  },
  Task_48794_Desc = {
    Text = "El nivel de afinidad de Salvador ha alcanzado el nivel 10"
  },
  Task_48795_Desc = {
    Text = "La afinidad de Helo ha alcanzado el nivel 10"
  },
  Task_48796_Desc = {
    Text = "La tasa de afinidad de Erika alcanzó el nivel 10"
  },
  Task_48797_Desc = {
    Text = "La afinidad de Ramona alcanzó el nivel 10"
  },
  Task_48798_Desc = {
    Text = "La afinidad de Sorel alcanzó el nivel 10"
  },
  Task_48799_Desc = {
    Text = "La afinidad de thais alcanza el nivel 10"
  },
  Task_48800_Desc = {
    Text = "Goliat tiene un nivel de afinidad de 10"
  },
  Task_48801_Desc = {
    Text = "Leigh alcanza el nivel 10 de afinidad"
  },
  Task_48802_Desc = {
    Text = "Alva alcanza un nivel 10 de afinidad"
  },
  Task_48803_Desc = {
    Text = "La afinidad de Caecus alcanza el nivel 10"
  },
  Task_48804_Desc = {
    Text = "La afinidad de Tulu alcanza el nivel 10"
  },
  Task_48805_Desc = {
    Text = "La afinidad de Kasia alcanza el nivel 10"
  },
  Task_48806_Desc = {
    Text = "La afinidad de Karen alcanza el nivel 10"
  },
  Task_48807_Desc = {
    Text = "La afinidad de Pandia alcanza el nivel 10"
  },
  Task_48808_Desc = {
    Text = "La afinidad de Tinctura alcanzó el nivel 10"
  },
  Task_48809_Desc = {
    Text = "La afinidad de Nymphaea alcanza el nivel 10"
  },
  Task_48810_Desc = {
    Text = "La afinidad de Lotan alcanza el nivel 10"
  },
  Task_48829_Desc = {
    Text = "Inicio de sesión acumulado 11 días"
  },
  Task_48830_Desc = {
    Text = "Inicio de sesión acumulado 14 días"
  },
  Task_48831_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_48832_Desc = {
    Text = "Inicio de sesión acumulado 16 días"
  },
  Task_48833_Desc = {
    Text = "Inicio de sesión acumulado 12 días"
  },
  Task_48834_Desc = {
    Text = "Inicio de sesión acumulado 13 días"
  },
  Task_48835_Desc = {
    Text = "Inicio de sesión acumulado 10 días"
  },
  Task_48836_Desc = {
    Text = "Inicio de sesión acumulado 5 días"
  },
  Task_48837_Desc = {
    Text = "Inicio de sesión acumulado 6 días"
  },
  Task_48838_Desc = {
    Text = "Inicio de sesión acumulado 7 días"
  },
  Task_48839_Desc = {
    Text = "Inicio de sesión acumulado 2 días"
  },
  Task_48840_Desc = {
    Text = "Inicio de sesión acumulado 3 días"
  },
  Task_48841_Desc = {
    Text = "Inicio de sesión acumulado 8 días"
  },
  Task_48842_Desc = {
    Text = "Inicio de sesión acumulado 9 días"
  },
  Task_48843_Desc = {
    Text = "Inicio de sesión acumulado 15 días"
  },
  Task_48844_Desc = {
    Text = "Inicio de sesión acumulado 4 días"
  },
  Task_49241_Desc = {
    Text = "Logra 1 victoria en esta temporada"
  },
  Task_49241_Name = {Text = "1 victoria"},
  Task_49242_Desc = {
    Text = "Logra 3 victorias en esta temporada"
  },
  Task_49242_Name = {
    Text = "3 victorias"
  },
  Task_49243_Desc = {
    Text = "Logra 6 victorias en esta temporada"
  },
  Task_49243_Name = {
    Text = "6 victorias"
  },
  Task_49244_Desc = {
    Text = "Logra 10 victorias en esta temporada"
  },
  Task_49244_Name = {
    Text = "10 victorias"
  },
  Task_49245_Desc = {
    Text = "Logra 10 victorias en esta temporada"
  },
  Task_49245_Name = {
    Text = "10 victorias"
  },
  Task_49246_Desc = {
    Text = "Logra 1 victoria en esta temporada"
  },
  Task_49246_Name = {Text = "1 victoria"},
  Task_49247_Desc = {
    Text = "Logra 6 victorias en esta temporada"
  },
  Task_49247_Name = {
    Text = "6 victorias"
  },
  Task_49248_Desc = {
    Text = "Logra 3 victorias en esta temporada"
  },
  Task_49248_Name = {
    Text = "3 victorias"
  },
  Task_49262_Desc = {
    Text = "Gana la batalla final en 30 turnos"
  },
  Task_49262_Name = {
    Text = "Gana la batalla final en 30 turnos"
  },
  Task_49380_Desc = {
    Text = "Pasar cualquier dificultad de \"Flor Renacida\""
  },
  Task_49381_Desc = {
    Text = "Deseo caótico: reaparece"
  },
  Task_49382_Desc = {
    Text = "Completar todos los logros de \"Deseo Caótico\""
  },
  Task_49383_Desc = {
    Text = "Deseo caótico: completado"
  },
  Task_49384_Desc = {
    Text = "Pasar cualquier dificultad de \"Reproducción Múltiple\""
  },
  Task_49385_Desc = {
    Text = "Completa \"Fruto Caído\" en cualquier dificultad"
  },
  Task_49386_Desc = {
    Text = "Recrea 30 veces en \"Deseo Caótico\""
  },
  Task_49387_Desc = {
    Text = "Completa \"Néctar\" en cualquier dificultad"
  },
  Task_49388_Desc = {
    Text = "Recrea 10 veces en \"Deseo Caótico\""
  },
  Task_49389_Desc = {
    Text = "Pasar cualquier dificultad de \"Raíz Joven\""
  },
  Task_49390_Desc = {
    Text = "Pasar cualquier dificultad de \"Brote\""
  },
  Task_49391_Desc = {
    Text = "Recrea 20 veces en \"Deseo Caótico\""
  },
  Task_49392_Desc = {
    Text = "Recrea 50 veces en \"Deseo Caótico\""
  },
  Task_49393_Desc = {
    Text = "Recrea 40 veces en \"Deseo Caótico\""
  },
  Task_49394_Desc = {
    Text = "Completa \"Cáliz\" en cualquier dificultad"
  },
  Task_49395_Desc = {
    Text = "Completa \"Óvulo\" en cualquier dificultad"
  },
  Task_49396_Desc = {
    Text = "Pasar cualquier dificultad de \"Polinización\""
  },
  Task_49397_Desc = {
    Text = "Pasar cualquier dificultad de \"Anillos del Tiempo\""
  },
  Task_49769_Desc = {
    Text = "En la batalla final, acumula al menos un escudo del 50% de la salud máxima en una ronda"
  },
  Task_49769_Name = {
    Text = "Cuerpo de acero"
  },
  Task_49770_Desc = {
    Text = "En una ronda de combate de élite, causa al menos 3000 puntos de daño"
  },
  Task_49770_Name = {
    Text = "Golpe total"
  },
  Task_49771_Desc = {
    Text = "En cualquier combate, mata al menos a 2 criaturas en un turno"
  },
  Task_49771_Name = {Text = "Erradicar"},
  Task_49772_Desc = {
    Text = "Llevar al menos 1 reliquia maldita durante la superación"
  },
  Task_49772_Name = {
    Text = "Tesoros Secretos"
  },
  Task_49773_Desc = {
    Text = "Obtén al menos 4 tipos diferentes de plegaria"
  },
  Task_49773_Name = {
    Text = "Marca del Alma"
  },
  Task_49774_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_49774_Name = {
    Text = "Elegante y preciso"
  },
  Task_49775_Desc = {
    Text = "En la batalla final, juega al menos 7 cartas en una ronda"
  },
  Task_49775_Name = {Text = "Mi turno"},
  Task_49776_Desc = {
    Text = "Despertar todos los despertadores durante la superación"
  },
  Task_49776_Name = {
    Text = "Abrazo infinito"
  },
  Task_49777_Desc = {
    Text = "No tener más de 2 cartas de síntoma durante la superación"
  },
  Task_49777_Name = {
    Text = "Ahorro de energía"
  },
  Task_49778_Desc = {
    Text = "En cualquier combate, mata al menos a 2 criaturas en un turno"
  },
  Task_49778_Name = {Text = "Erradicar"},
  Task_49779_Desc = {
    Text = "Llevar al menos 1 reliquia maldita durante la superación"
  },
  Task_49779_Name = {
    Text = "Tesoros Secretos"
  },
  Task_49780_Desc = {
    Text = "Obtén al menos 4 tipos diferentes de plegaria"
  },
  Task_49780_Name = {
    Text = "Marca del Alma"
  },
  Task_49781_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_49781_Name = {
    Text = "Elegante y preciso"
  },
  Task_49782_Desc = {
    Text = "En la batalla final, juega al menos 7 cartas en una ronda"
  },
  Task_49782_Name = {Text = "Mi turno"},
  Task_49783_Desc = {
    Text = "Despertar todos los despertadores durante la superación"
  },
  Task_49783_Name = {
    Text = "Abrazo infinito"
  },
  Task_49784_Desc = {
    Text = "No tener más de 2 cartas de síntoma durante la superación"
  },
  Task_49784_Name = {
    Text = "Ahorro de energía"
  },
  Task_49785_Desc = {
    Text = "En la batalla final, acumula al menos un escudo del 50% de la salud máxima en una ronda"
  },
  Task_49785_Name = {
    Text = "Cuerpo de acero"
  },
  Task_49786_Desc = {
    Text = "En una ronda de combate de élite, causa al menos 4500 puntos de daño"
  },
  Task_49786_Name = {
    Text = "Golpe total"
  },
  Task_49787_Desc = {
    Text = "En una ronda de combate de élite, causa al menos 7300 puntos de daño"
  },
  Task_49787_Name = {
    Text = "Golpe total"
  },
  Task_49788_Desc = {
    Text = "Obtén al menos 6 tipos diferentes de plegaria"
  },
  Task_49788_Name = {
    Text = "Marca del Alma"
  },
  Task_49789_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_49789_Name = {
    Text = "Elegante y preciso"
  },
  Task_49790_Desc = {
    Text = "Completa llevando al menos 7 creaciones"
  },
  Task_49790_Name = {
    Text = "Tesoros Secretos"
  },
  Task_49791_Desc = {
    Text = "No utilizar intersecciones para recuperar vida durante la superación"
  },
  Task_49791_Name = {
    Text = "Persona sin fuego"
  },
  Task_49792_Desc = {
    Text = "En una ronda de combate de élite, causa al menos 9000 puntos de daño"
  },
  Task_49792_Name = {
    Text = "Golpe total"
  },
  Task_49793_Desc = {
    Text = "Obtén al menos 6 tipos diferentes de plegaria"
  },
  Task_49793_Name = {
    Text = "Marca del Alma"
  },
  Task_49794_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_49794_Name = {
    Text = "Elegante y preciso"
  },
  Task_49795_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_49795_Name = {
    Text = "Rápido y decisivo"
  },
  Task_49796_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_49796_Name = {
    Text = "Rápido y decisivo"
  },
  Task_49797_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_49797_Name = {
    Text = "Rápido y decisivo"
  },
  Task_49798_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_49798_Name = {
    Text = "Rápido y decisivo"
  },
  Task_49799_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_49799_Name = {
    Text = "Rápido y decisivo"
  },
  Task_49800_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_49800_Name = {
    Text = "Rápido y decisivo"
  },
  Task_49801_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_49801_Name = {
    Text = "Rápido y decisivo"
  },
  Task_49802_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_49802_Name = {
    Text = "Rápido y decisivo"
  },
  Task_49803_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_49803_Name = {
    Text = "Rápido y decisivo"
  },
  Task_49804_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_49804_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_49805_Desc = {
    Text = "Completa llevando al menos 7 creaciones"
  },
  Task_49805_Name = {
    Text = "Tesoros Secretos"
  },
  Task_49806_Desc = {
    Text = "No utilizar intersecciones para recuperar vida durante la superación"
  },
  Task_49806_Name = {
    Text = "Persona sin fuego"
  },
  Task_49807_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_49807_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_49808_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_49808_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_49809_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_49809_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_49810_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_49810_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_49811_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_49811_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_49812_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_49812_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_49813_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_49813_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_49814_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_49814_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_49815_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_49815_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_49816_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_49816_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_49817_Desc = {
    Text = "No tener más de 2 cartas de síntoma durante la superación"
  },
  Task_49817_Name = {
    Text = "Ahorro de energía"
  },
  Task_49818_Desc = {
    Text = "En la batalla final, mata al menos 4 monstruos en una ronda"
  },
  Task_49818_Name = {Text = "Erradicar"},
  Task_49819_Desc = {
    Text = "No tener más de 2 cartas de síntoma durante la superación"
  },
  Task_49819_Name = {
    Text = "Ahorro de energía"
  },
  Task_49820_Desc = {
    Text = "En la batalla final, mata al menos 4 monstruos en una ronda"
  },
  Task_49820_Name = {Text = "Erradicar"},
  Task_49821_Desc = {
    Text = "Gana la batalla final en 18 turnos o menos"
  },
  Task_49821_Name = {
    Text = "Rápido y decisivo"
  },
  Task_49822_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_49822_Name = {
    Text = "Rápido y decisivo"
  },
  Task_49823_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_49823_Name = {
    Text = "Rápido y decisivo"
  },
  Task_49824_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_49824_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_49852_Desc = {
    Text = "Limpia el campamento de amenazas de Nubia"
  },
  Task_49852_Name = {Text = "Objetivo"},
  Task_49853_Desc = {
    Text = "Avanzando a través del muro de tormenta"
  },
  Task_49853_Name = {Text = "Objetivo"},
  Task_49854_Desc = {
    Text = "Interroga a los soldados aram y descubre dónde están los restos"
  },
  Task_49854_Name = {Text = "Objetivo"},
  Task_49855_Desc = {
    Text = "Buscar agua"
  },
  Task_49855_Name = {Text = "Objetivo"},
  Task_49856_Desc = {
    Text = "Derrota a Casiah y recupera el esqueleto"
  },
  Task_49856_Name = {Text = "Objetivo"},
  Task_49857_Desc = {
    Text = "Luchar junto a thais"
  },
  Task_49857_Name = {Text = "Objetivo"},
  Task_49858_Desc = {
    Text = "Escapar de las garras de casiah"
  },
  Task_49858_Name = {Text = "Objetivo"},
  Task_49859_Desc = {
    Text = "Detener el ritual de resurrección del Árbol Madre"
  },
  Task_49859_Name = {Text = "Objetivo"},
  Task_49860_Desc = {
    Text = "Adentrarse en el mar de la conciencia del Árbol Madre"
  },
  Task_49860_Name = {Text = "Objetivo"},
  Task_49861_Desc = {
    Text = "Ayuda a los aram a expulsar a los nubios"
  },
  Task_49861_Name = {Text = "Objetivo"},
  Task_49862_Desc = {
    Text = "Buscar los restos del árbol madre"
  },
  Task_49862_Name = {Text = "Objetivo"},
  Task_49863_Desc = {
    Text = "Derrota al Árbol Madre"
  },
  Task_49863_Name = {Text = "Objetivo"},
  Task_49879_Desc = {
    Text = "Afinidad de Ramona alcanza el nivel 10"
  },
  Task_50033_Desc = {
    Text = "Resonancia 6 veces en el evento de investigación \"@1@2\""
  },
  Task_50033_Desc2 = {
    Text = "En el evento de investigación \"Río del Deseo\" resuena 6 veces"
  },
  Task_50033_Name2 = {
    Text = "Eco de deseos II"
  },
  Task_50034_Desc = {
    Text = "Resonancia 9 veces en el evento de investigación \"@1@2\""
  },
  Task_50034_Desc2 = {
    Text = "En el evento de investigación \"Río del Deseo\" resuena 9 veces"
  },
  Task_50034_Name2 = {
    Text = "Eco de deseos III"
  },
  Task_50035_Desc = {
    Text = "Encuentra 12 puntos de precipitación en el Capítulo 7 de la historia principal\"@1@2\""
  },
  Task_50035_Desc2 = {
    Text = "Encuentra 12 puntos de precipitación en el Capítulo 7 de la historia principal\"Río del deseo\""
  },
  Task_50035_Name2 = {
    Text = "Susurros ocultos VII"
  },
  Task_50036_Desc = {
    Text = "Resonancia 3 veces en el evento de investigación \"@1@2\""
  },
  Task_50036_Desc2 = {
    Text = "En el evento de investigación \"Río del Deseo\" resuena 3 veces"
  },
  Task_50036_Name2 = {
    Text = "Eco de deseos"
  },
  Task_50037_Desc = {
    Text = "Completa el evento de investigación\"@1@2\""
  },
  Task_50037_Desc2 = {
    Text = "Completa el evento de investigación\"Río del Deseo\""
  },
  Task_50037_Name2 = {
    Text = "Cuando el Árbol Sagrado se quema"
  },
  Task_50038_Desc = {
    Text = "Completa el evento de investigación\"Río del Deseo\"en dificultad difícil"
  },
  Task_50038_Name = {
    Text = "Cuando el Árbol Sagrado se quema: Difícil"
  },
  Task_50039_Desc = {
    Text = "Resonancia 11 veces en el evento de investigación \"@1@2\""
  },
  Task_50039_Desc2 = {
    Text = "En el evento de investigación \"Río del Deseo\" resuena 11 veces"
  },
  Task_50039_Name2 = {
    Text = "Eco de deseos IV"
  },
  Task_51106_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 2 veces en \"Misterio de los Guiones\""
  },
  Task_51107_Desc = {
    Text = "Completar todas las tareas de \"Misterio de los guiones · Aventura\""
  },
  Task_51108_Desc = {
    Text = "Pasar cualquier dificultad de \"Giro de la Trama\""
  },
  Task_51109_Desc = {
    Text = "Registro de la fuerza especial"
  },
  Task_51109_Name = {
    Text = "[Descartado]"
  },
  Task_51110_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 1 vez en \"Misterio de los Guiones\""
  },
  Task_51111_Desc = {
    Text = "Misterio de los guiones · Reino"
  },
  Task_51112_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 1 vez en \"Misterio de los Guiones\""
  },
  Task_51113_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 2 veces en \"Misterio de los Guiones\""
  },
  Task_51114_Desc = {
    Text = "Pasar cualquier dificultad de \"Catarsis\""
  },
  Task_51115_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 2 veces en \"Misterio de los Guiones\""
  },
  Task_51116_Desc = {
    Text = "Pasar cualquier dificultad de \"Comedia de Máscaras\""
  },
  Task_51117_Desc = {
    Text = "Pasar cualquier dificultad de \"La Regla de Tres\""
  },
  Task_51118_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 1 vez en \"Misterio de los Guiones\""
  },
  Task_51119_Desc = {
    Text = "Pasar cualquier dificultad de \"Teoría del Arco\""
  },
  Task_51120_Desc = {
    Text = "Pasar cualquier dificultad de \"Pirámide Dramática\""
  },
  Task_51121_Desc = {
    Text = "Usa un Despertador del Reino de la Carne para ganar 1 vez en «Misterio de los Guiones»"
  },
  Task_51122_Desc = {
    Text = "Pasar cualquier dificultad de \"La Cuarta Pared del Teatro\""
  },
  Task_51123_Desc = {
    Text = "Completa \"Efecto de Extrañamiento\" en cualquier dificultad"
  },
  Task_51124_Desc = {
    Text = "Misterio de los guiones · Aventura"
  },
  Task_51125_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 2 veces en \"Misterio de los Guiones\""
  },
  Task_51126_Desc = {
    Text = "Completa \"Momento de Silencio\" en cualquier dificultad"
  },
  Task_51140_Desc = {
    Text = "Completar el Registro de Despacho \"Magia de Cuentos\""
  },
  Task_51141_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_51141_Name = {
    Text = "<Yellow:Abandonado>"
  },
  Task_51142_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_51142_Name = {
    Text = "[Descartado]"
  },
  Task_51143_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_51143_Name = {
    Text = "[Abandonado]"
  },
  Task_51144_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_51144_Name = {
    Text = "[Descartado]"
  },
  Task_51145_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_51145_Name = {
    Text = "[Abandonado]"
  },
  Task_51146_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_51146_Name = {
    Text = "[Descartado]"
  },
  Task_52280_Desc = {
    Text = "\"Altar de Erin\" ofrece un sacrificio y recibe 100 recompensas"
  },
  Task_52281_Desc = {
    Text = "\"Altar de Erin\" ofrece un sacrificio y recibe 200 recompensas"
  },
  Task_52282_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 2 veces en \"Sacrificio abismal\""
  },
  Task_52283_Desc = {
    Text = "Sacrificio abismal · Superación"
  },
  Task_52284_Desc = {
    Text = "Completa \"Testigo\" en cualquier dificultad"
  },
  Task_52285_Desc = {
    Text = "Usa un despertador del Dominio del Mar Profundo para ganar 1 vez en \"Sacrificio Abismal\"."
  },
  Task_52286_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 2 veces en \"Sacrificio abismal\""
  },
  Task_52287_Desc = {
    Text = "Pasar cualquier dificultad de \"Fe\""
  },
  Task_52288_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 1 vez en \"Sacrificio abismal\""
  },
  Task_52289_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar una vez en \"Sacrificio abismal\""
  },
  Task_52290_Desc = {
    Text = "Sacrificio abismal · Reino"
  },
  Task_52291_Desc = {
    Text = "Completar el paisaje onírico \"Profanación\""
  },
  Task_52292_Desc = {
    Text = "\"Altar de Sangre Escarlata\" ofrece sacrificios para obtener 100 recompensas"
  },
  Task_52293_Desc = {
    Text = "\"Altar de Sangre Escarlata\" ofrece sacrificios para obtener 200 recompensas"
  },
  Task_52294_Desc = {
    Text = "\"El altar de alma\"gana 200 recompensas por ofrenda"
  },
  Task_52295_Desc = {
    Text = "\"El altar de alma\"gana 100 recompensas por ofrenda"
  },
  Task_52296_Desc = {
    Text = "Completa \"Cuestionar\" en cualquier dificultad"
  },
  Task_52297_Desc = {
    Text = "Completar \"sacudida\" en cualquier dificultad"
  },
  Task_52298_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 2 veces en \"Sacrificio abismal\""
  },
  Task_52299_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 1 vez en \"Sacrificio abismal\""
  },
  Task_52300_Desc = {
    Text = "Completar \"Llegada\" en cualquier dificultad"
  },
  Task_52301_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 2 veces en \"Sacrificio abismal\""
  },
  Task_52302_Desc = {
    Text = "Respuesta del Abismo"
  },
  Task_52303_Desc = {
    Text = "Completar todas las tareas de \"sacrificio abismal·superación\" y \"respuesta del abismo\""
  },
  Task_53694_Desc = {
    Text = "Los iones activos refinados alcanzan 1000"
  },
  Task_53695_Desc = {
    Text = "Se han completado un total de 20 asignaciones"
  },
  Task_53696_Desc = {
    Text = "Primer día de registro de regreso a la escuela"
  },
  Task_53697_Desc = {
    Text = "Obtén 3 victorias con despertadores del reino del caos"
  },
  Task_53698_Desc = {
    Text = "Da 10 \"me gusta\" en la reunión de exalumnos"
  },
  Task_53699_Desc = {
    Text = "Sexto día de registro de regreso a la escuela"
  },
  Task_53700_Desc = {
    Text = "Quinto día de registro de regreso a la escuela"
  },
  Task_53701_Desc = {
    Text = "Cuarto día"
  },
  Task_53702_Desc = {
    Text = "Segundo día"
  },
  Task_53703_Desc = {
    Text = "Tercer día"
  },
  Task_53704_Desc = {
    Text = "Primer día"
  },
  Task_53705_Desc = {
    Text = "Obtén 3 victorias con despertadores del reino ultra"
  },
  Task_53706_Desc = {
    Text = "Cuarto día de registro de regreso a la escuela"
  },
  Task_53707_Desc = {
    Text = "Obtén 3 victorias con despertadores del reino de la carne"
  },
  Task_53708_Desc = {
    Text = "Obtén 3 victorias con despertadores del reino del mar profundo"
  },
  Task_53709_Desc = {
    Text = "Segundo día de registro de regreso a la escuela"
  },
  Task_53710_Desc = {
    Text = "Completa cualquier entrenamiento de despertar"
  },
  Task_53711_Desc = {
    Text = "Se han consumido un total de 50000 rosas doradas"
  },
  Task_53712_Desc = {
    Text = "Consume 1500 Morfina"
  },
  Task_53713_Desc = {
    Text = "Consigue 500 iones activos refinados"
  },
  Task_53714_Desc = {
    Text = "Se han consumido un total de 50 w rosas doradas"
  },
  Task_53715_Desc = {
    Text = "Acumula 20 ceremonias de despertar durante cualquier actividad de despertar"
  },
  Task_53716_Desc = {
    Text = "Completar una vez el reino oscuro o existencia trascendental"
  },
  Task_53717_Desc = {
    Text = "Usar asistencia del despertar de un exalumno 10 veces"
  },
  Task_53718_Desc = {
    Text = "Tercer día de registro de regreso a la escuela"
  },
  Task_53719_Desc = {
    Text = "Usar asistencia del despertar de un exalumno"
  },
  Task_53720_Desc = {
    Text = "Usa cupones dorados 3 veces en la tienda"
  },
  Task_53721_Desc = {
    Text = "Consume 180 Morfina"
  },
  Task_53722_Desc = {
    Text = "Ejecutar 3 asignaciones"
  },
  Task_53723_Desc = {
    Text = "Séptimo día de registro de regreso a la escuela"
  },
  Task_53724_Desc = {
    Text = "Consigue 1000 iones activos Minimalista"
  },
  Task_53725_Desc = {
    Text = "Completa 1 nivel de prueba del Despertado"
  },
  Task_53726_Desc = {
    Text = "Realizar 1 despertar"
  },
  Task_53982_Desc = {
    Text = "Usa un Despertador del Dominio del Caos para ganar 1 vez en «Recuerdos de la Rosa»"
  },
  Task_53983_Desc = {
    Text = "Pasar cualquier dificultad de \"Juego de Marionetas\""
  },
  Task_53984_Desc = {
    Text = "Pasar cualquier dificultad de \"Mirada\""
  },
  Task_53985_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 2 veces en \"Recuerdos de la rosa: Dominio\""
  },
  Task_53986_Desc = {
    Text = "Usa un Despertado del Reino de la Carne para ganar una vez en «Recuerdos de la Rosa»"
  },
  Task_53987_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 2 veces en \"Recuerdos de la rosa\""
  },
  Task_53988_Desc = {
    Text = "Recuerdos de la rosa: Dominio"
  },
  Task_53989_Desc = {
    Text = "Usa un despertador del Dominio del Mar Profundo para ganar 1 vez en \"Recuerdos de la Rosa\""
  },
  Task_53990_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 2 veces en \"Recuerdos de la rosa\""
  },
  Task_53991_Desc = {
    Text = "Completar todas las misiones de \"Recuerdos de Rosas\""
  },
  Task_53992_Desc = {
    Text = "Pasar cualquier dificultad de \"Guion Inconcluso\""
  },
  Task_53993_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 1 vez en \"Recuerdos de la rosa: Dominio\""
  },
  Task_53994_Desc = {
    Text = "Completa \"Esquina de Rosas\" en cualquier dificultad"
  },
  Task_53995_Desc = {
    Text = "Recuerdos de la rosa: Completado"
  },
  Task_53996_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 2 veces en \"Recuerdos de la rosa: Dominio\""
  },
  Task_53997_Desc = {
    Text = "Completa \"Tío Largo\" en cualquier dificultad"
  },
  Task_53998_Desc = {
    Text = "Superar \"Regalo\" en cualquier dificultad"
  },
  Task_53999_Desc = {
    Text = "Pasar cualquier dificultad de \"Finale\""
  },
  Task_54000_Desc = {
    Text = "Completa \"Pez en la Olla\" en cualquier dificultad"
  },
  Task_54001_Desc = {
    Text = "Completa \"Cara\" en cualquier dificultad"
  },
  Task_54542_Desc = {
    Text = "Logra 1 victoria en esta temporada"
  },
  Task_54542_Name = {Text = "1 victoria"},
  Task_54543_Desc = {
    Text = "Logra 6 victorias en esta temporada"
  },
  Task_54543_Name = {
    Text = "6 victorias"
  },
  Task_54544_Desc = {
    Text = "Logra 3 victorias en esta temporada"
  },
  Task_54544_Name = {
    Text = "3 victorias"
  },
  Task_54545_Desc = {
    Text = "Logra 10 victorias en esta temporada"
  },
  Task_54545_Name = {
    Text = "10 victorias"
  },
  Task_54546_Desc = {
    Text = "Logra 1 victoria en esta temporada"
  },
  Task_54546_Name = {Text = "1 victoria"},
  Task_54547_Desc = {
    Text = "Logra 10 victorias en esta temporada"
  },
  Task_54547_Name = {
    Text = "10 victorias"
  },
  Task_54548_Desc = {
    Text = "Logra 10 victorias en esta temporada"
  },
  Task_54548_Name = {
    Text = "10 victorias"
  },
  Task_54549_Desc = {
    Text = "Logra 6 victorias en esta temporada"
  },
  Task_54549_Name = {
    Text = "6 victorias"
  },
  Task_54550_Desc = {
    Text = "Logra 1 victoria en esta temporada"
  },
  Task_54550_Name = {Text = "1 victoria"},
  Task_54551_Desc = {
    Text = "Logra 3 victorias en esta temporada"
  },
  Task_54551_Name = {
    Text = "3 victorias"
  },
  Task_54552_Desc = {
    Text = "Logra 6 victorias en esta temporada"
  },
  Task_54552_Name = {
    Text = "6 victorias"
  },
  Task_54553_Desc = {
    Text = "Logra 3 victorias en esta temporada"
  },
  Task_54553_Name = {
    Text = "3 victorias"
  },
  Task_54554_Desc = {
    Text = "Logra 6 victorias en esta temporada"
  },
  Task_54554_Name = {
    Text = "6 victorias"
  },
  Task_54555_Desc = {
    Text = "Logra 1 victoria en esta temporada"
  },
  Task_54555_Name = {Text = "1 victoria"},
  Task_54556_Desc = {
    Text = "Logra 10 victorias en esta temporada"
  },
  Task_54556_Name = {
    Text = "10 victorias"
  },
  Task_54557_Desc = {
    Text = "Logra 3 victorias en esta temporada"
  },
  Task_54557_Name = {
    Text = "3 victorias"
  },
  Task_54585_Desc = {
    Text = "Se han extraído un total de 1000 prime de plata"
  },
  Task_54586_Desc = {
    Text = "Se han extraído un total de 3000 prime de plata"
  },
  Task_54587_Desc = {
    Text = "Se han extraído un total de 6000 prime de plata"
  },
  Task_54588_Desc = {
    Text = "Se han extraído un total de 10000 prime de plata"
  },
  Task_54589_Desc = {
    Text = "Se han extraído un total de 30000 prime de plata"
  },
  Task_54590_Desc = {
    Text = "Se han extraído un total de 60000 prime de plata"
  },
  Task_54591_Desc = {
    Text = "Se han extraído un total de 100000 prime de plata"
  },
  Task_55092_Desc = {
    Text = "Reclama después de completar todas las misiones del capítulo"
  },
  Task_55092_Name = {
    Text = "Maestría en dominios VII"
  },
  Task_55093_Desc = {
    Text = "Reclama después de completar todas las misiones del capítulo"
  },
  Task_55093_Name = {
    Text = "Maestría en dominios VI"
  },
  Task_55094_Desc = {
    Text = "Sube 3 personajes de la carne a nivel 60"
  },
  Task_55094_Name = {
    Text = "Maestría en dominios VII"
  },
  Task_55095_Desc = {
    Text = "Sube 3 personajes abisales a nivel 60"
  },
  Task_55095_Name = {
    Text = "Maestría en dominios VII"
  },
  Task_55096_Desc = {
    Text = "Sube 3 personajes del caos a nivel 60"
  },
  Task_55096_Name = {
    Text = "Maestría en dominios VII"
  },
  Task_55097_Desc = {
    Text = "Reclama después de completar todas las misiones del capítulo"
  },
  Task_55097_Name = {
    Text = "Maestría en dominios VIII"
  },
  Task_55098_Desc = {
    Text = "Sube 3 personajes extradimensionales a nivel 60"
  },
  Task_55098_Name = {
    Text = "Maestría en dominios VII"
  },
  Task_55099_Desc = {
    Text = "Sube un personaje extradimensional a nivel 60"
  },
  Task_55099_Name = {
    Text = "Maestría en dominios VI"
  },
  Task_55100_Desc = {
    Text = "Sube un personaje del caos a nivel 60"
  },
  Task_55100_Name = {
    Text = "Maestría en dominios VI"
  },
  Task_55101_Desc = {
    Text = "Sube un personaje abisal a nivel 60"
  },
  Task_55101_Name = {
    Text = "Maestría en dominios VI"
  },
  Task_55102_Desc = {
    Text = "Sube un personaje de la carne a nivel 60"
  },
  Task_55102_Name = {
    Text = "Maestría en dominios VI"
  },
  Task_55103_Desc = {
    Text = "Sube 6 personajes extradimensionales a nivel 60"
  },
  Task_55103_Name = {
    Text = "Maestría en dominios VIII"
  },
  Task_55104_Desc = {
    Text = "Sube 6 personajes abisales a nivel 60"
  },
  Task_55104_Name = {
    Text = "Maestría en dominios VIII"
  },
  Task_55105_Desc = {
    Text = "Sube 6 personajes de la carne a nivel 60"
  },
  Task_55105_Name = {
    Text = "Maestría en dominios VIII"
  },
  Task_55106_Desc = {
    Text = "Sube 6 personajes del caos a nivel 60"
  },
  Task_55106_Name = {
    Text = "Maestría en dominios VIII"
  },
  Task_55177_Desc = {
    Text = "Completa todas las tareas en \"Jardín de recuerdos·Superar\""
  },
  Task_55178_Desc = {
    Text = "Recuerdos del jardín·Dominio"
  },
  Task_55179_Desc = {
    Text = "La casa de flores de Colette"
  },
  Task_55180_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 2 veces en «Recuerdos del jardín»"
  },
  Task_55181_Desc = {
    Text = "Pasar cualquier dificultad de \"Reino Pequeño\""
  },
  Task_55182_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 1 vez en \"Recuerdos del jardín\""
  },
  Task_55183_Desc = {
    Text = "Recuerdos del jardín·Completado"
  },
  Task_55184_Desc = {
    Text = "Pasar cualquier dificultad de \"Poema Floreciente\""
  },
  Task_55185_Desc = {
    Text = "En el \"jardín de rosas\", intercambiar poemas obteniendo 100 recompensas"
  },
  Task_55186_Desc = {
    Text = "En el \"jardín de rosas\", intercambiar poemas obteniendo 200 recompensas"
  },
  Task_55187_Desc = {
    Text = "Pasar cualquier dificultad de \"Cenizas\""
  },
  Task_55188_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 2 veces en \"Recuerdos del jardín\""
  },
  Task_55189_Desc = {
    Text = "Recibe 200 devoluciones al intercambiar poemas en \"Jardín de Flor de Campanilla\""
  },
  Task_55190_Desc = {
    Text = "Recibe 100 devoluciones al intercambiar poemas en \"Jardín de Flor de Campanilla\""
  },
  Task_55191_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 1 vez en \"Recuerdos del jardín\""
  },
  Task_55192_Desc = {
    Text = "Completa Registro de Despacho \"Refugio de Rosas\""
  },
  Task_55193_Desc = {
    Text = "Pasar cualquier dificultad de \"Mano en Mano\""
  },
  Task_55194_Desc = {
    Text = "Pasar cualquier dificultad de \"La Primera Rosa\""
  },
  Task_55195_Desc = {
    Text = "En el \"jardín de iris\", intercambiar poemas obteniendo 200 recompensas"
  },
  Task_55196_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 1 vez en «Recuerdos del jardín»"
  },
  Task_55197_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 2 veces en \"Recuerdos del jardín\""
  },
  Task_55198_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 2 veces en \"Recuerdos del jardín\""
  },
  Task_55199_Desc = {
    Text = "Usa un despertador del Dominio del Mar Profundo para obtener 1 victoria en \"Recuerdos del jardín\""
  },
  Task_55200_Desc = {
    Text = "En el \"jardín de iris\", intercambiar poemas obteniendo 100 recompensas"
  },
  Task_55426_Desc = {
    Text = "Derrota a Colette"
  },
  Task_55426_Name = {Text = "Objetivo"},
  Task_55852_Desc = {
    Text = "Sube un despertado a nivel 70"
  },
  Task_55852_Name = {Text = "Misión 2"},
  Task_55853_Desc = {
    Text = "Pasar Capítulo Olvidado, capítulo 7: Normal"
  },
  Task_55853_Name = {Text = "Misión 3"},
  Task_55854_Desc = {
    Text = "Sube 4 despertados a nivel 62"
  },
  Task_55854_Name = {Text = "Misión 1"},
  Task_55855_Desc = {
    Text = "Cualquiera de los despertadores alcanza la profundización de la personalidad 4"
  },
  Task_55855_Name = {Text = "Misión 4"},
  Task_55856_Desc = {
    Text = "Valor de entrenamiento de desastres de fusión alcanzado 150"
  },
  Task_55856_Name = {Text = "Misión 5"},
  Task_55857_Desc = {
    Text = "Completa todas las misiones de la fase para recibir la recompensa"
  },
  Task_55857_Name = {
    Text = "Octava fase"
  },
  Task_55858_Desc = {
    Text = "Completa todas las misiones de la fase para recibir la recompensa"
  },
  Task_55858_Name = {
    Text = "Séptima fase"
  },
  Task_55859_Desc = {
    Text = "Sube un despertado a nivel 62"
  },
  Task_55859_Name = {Text = "Misión 2"},
  Task_55860_Desc = {
    Text = "Pasar Capítulo Olvidado, capítulo 6: Normal"
  },
  Task_55860_Name = {Text = "Misión 3"},
  Task_55861_Desc = {
    Text = "Aumenta cualquier habilidad de despertador hasta el nivel 6"
  },
  Task_55861_Name = {Text = "Misión 1"},
  Task_55862_Desc = {
    Text = "Activa cualquier talento de despertar una vez"
  },
  Task_55862_Name = {Text = "Misión 4"},
  Task_55863_Desc = {
    Text = "Valor de entrenamiento de desastres de fusión alcanzado 50"
  },
  Task_55863_Name = {Text = "Misión 5"},
  Task_56002_Desc = {
    Text = "Completar el errante \"La caída de los gigantes\" dificultad difícil"
  },
  Task_56002_Name = {
    Text = "Valentía incomparable: Difícil"
  },
  Task_56003_Desc = {
    Text = "Completar el errante \"Todo sigue igual\" dificultad difícil"
  },
  Task_56003_Name = {
    Text = "Ciudades invisibles·Difícil"
  },
  Task_56004_Desc = {
    Text = "Pasar la Inmersión en la conciencia \"La Caída del Gigante\""
  },
  Task_56004_Name = {
    Text = "Valentía incomparable"
  },
  Task_56005_Desc = {
    Text = "Completar el registro de la tarea especial \"La fisión tranquila\" dificultad difícil"
  },
  Task_56005_Name = {
    Text = "Volver al origen del río·Difícil"
  },
  Task_56006_Desc = {
    Text = "Completa \"Color de la Sangre\" en dificultad difícil en el Registro de Despliegue"
  },
  Task_56006_Name = {
    Text = "Caridad eterna · Difícil"
  },
  Task_56007_Desc = {
    Text = "Completar el registro de la tarea especial \"La fisión tranquila\""
  },
  Task_56007_Name = {
    Text = "Volver al origen del río"
  },
  Task_56008_Desc = {
    Text = "Completa \"Color de la Sangre\" en el Registro de Despliegue"
  },
  Task_56008_Name = {
    Text = "Caridad eterna"
  },
  Task_56009_Desc = {
    Text = "Completar \"paisaje onírico\" \"profanación\""
  },
  Task_56009_Name = {
    Text = "Fanatismo distorsionado"
  },
  Task_56103_Desc = {
    Text = "Aplica 50000 capas de veneno al enemigo"
  },
  Task_56103_Name = {
    Text = "Veneno de la realidad III"
  },
  Task_56104_Desc = {
    Text = "Aplica 100000 capas de veneno al enemigo"
  },
  Task_56104_Name = {
    Text = "Veneno de la realidad IV"
  },
  Task_56106_Desc = {
    Text = "Posee 6 entidades despertadas de nivel 80"
  },
  Task_56106_Name = {
    Text = "\"Poder supremo\"V"
  },
  Task_56107_Desc = {
    Text = "Completar \"Paisaje onírico: Más allá del horizonte (Parte 1)\""
  },
  Task_56107_Name = {Text = "Caída"},
  Task_56108_Desc = {
    Text = "Completar 200 inmersiones fantasmal"
  },
  Task_56108_Name = {
    Text = "Aventuras en el corazón del sueño"
  },
  Task_56109_Desc = {
    Text = "Completar 300 inmersiones fantasmal"
  },
  Task_56109_Name = {
    Text = "Caminante de sueños"
  },
  Task_56110_Desc = {
    Text = "Completar 500 inmersiones fantasmal"
  },
  Task_56110_Name = {
    Text = "Maestro de sueños"
  },
  Task_56111_Desc = {
    Text = "Posee 8 entidades despertadas de nivel 80"
  },
  Task_56111_Name = {
    Text = "\"Poder supremo\"VI"
  },
  Task_56112_Desc = {
    Text = "Posee 10 entidades despertadas de nivel 80"
  },
  Task_56112_Name = {
    Text = "\"Poder supremo\"VII"
  },
  Task_56113_Desc = {
    Text = "La tasa de sintonización con 8 despertadores alcanza el nivel 10"
  },
  Task_56113_Name = {
    Text = "Un encuentro sin conocerse"
  },
  Task_56115_Desc = {
    Text = "Sintetizar 11111 veces"
  },
  Task_56115_Name = {
    Text = "El crisol de alta velocidad entra en Missaga"
  },
  Task_56116_Desc = {
    Text = "Posee 200 contratos de nivel 12"
  },
  Task_56116_Name = {
    Text = "Guardador Tabú IV"
  },
  Task_56117_Desc = {
    Text = "La tasa de sintonización con 4 despertadores alcanza el nivel 10"
  },
  Task_56117_Name = {
    Text = "Compañero en sintonía IX"
  },
  Task_56118_Desc = {
    Text = "Mejorar la habilidad del despertador 400 veces"
  },
  Task_56118_Name = {
    Text = "\"Maestría en todas las armas\"II"
  },
  Task_56120_Desc = {
    Text = "Posee 30 entidades despertadas de nivel 80"
  },
  Task_56120_Name = {
    Text = "Declaración de guerra contra la ilusión III"
  },
  Task_56121_Desc = {
    Text = "Posee 25 entidades despertadas de nivel 80"
  },
  Task_56121_Name = {
    Text = "Declaración de guerra contra la ilusión II"
  },
  Task_56122_Desc = {
    Text = "Posee 20 entidades despertadas de nivel 80"
  },
  Task_56122_Name = {
    Text = "Declaración de guerra contra la ilusión I"
  },
  Task_56123_Desc = {
    Text = "Posee 15 entidades despertadas de nivel 80"
  },
  Task_56123_Name = {
    Text = "\"Poder supremo\"VIII"
  },
  Task_56126_Desc = {
    Text = "Posee 40 entidades despertadas de nivel 80"
  },
  Task_56126_Name = {
    Text = "Declaración de guerra contra la ilusión V"
  },
  Task_56127_Desc = {
    Text = "Posee 35 entidades despertadas de nivel 80"
  },
  Task_56127_Name = {
    Text = "Declaración de guerra contra la ilusión IV"
  },
  Task_56128_Desc = {
    Text = "Se han consumido un total de 250000 sellos negros"
  },
  Task_56128_Name = {
    Text = "Bienvenido\"Luz\"V"
  },
  Task_56129_Desc = {
    Text = "Se han consumido un total de 1000000 sellos negros"
  },
  Task_56129_Name = {
    Text = "Bienvenido\"Luz\"VII"
  },
  Task_56130_Desc = {
    Text = "Se han consumido un total de 500000 sellos negros"
  },
  Task_56130_Name = {
    Text = "Bienvenido\"Luz\"VI"
  },
  Task_56131_Desc = {
    Text = "Mejorar la habilidad del despertador 800 veces"
  },
  Task_56131_Name = {
    Text = "\"Maestría en todas las armas\"VI"
  },
  Task_56132_Desc = {
    Text = "Mejorar la habilidad del despertador 700 veces"
  },
  Task_56132_Name = {
    Text = "\"Maestría en todas las armas\"V"
  },
  Task_56133_Desc = {
    Text = "Mejorar la habilidad del despertador 600 veces"
  },
  Task_56133_Name = {
    Text = "\"Maestría en todas las armas\"IV"
  },
  Task_56134_Desc = {
    Text = "Mejorar la habilidad del despertador 500 veces"
  },
  Task_56134_Name = {
    Text = "\"Maestría en todas las armas\"III"
  },
  Task_56135_Desc = {
    Text = "Completar la transcripción del pacto 5000 veces"
  },
  Task_56135_Name = {
    Text = "Negro iridiscente"
  },
  Task_56136_Desc = {
    Text = "Completar la transcripción del pacto 2500 veces"
  },
  Task_56136_Name = {
    Text = "Corazón cambiante"
  },
  Task_56137_Desc = {
    Text = "Completar la transcripción del pacto 1000 veces"
  },
  Task_56137_Name = {
    Text = "¡Usa el borrador original!"
  },
  Task_56138_Desc = {
    Text = "Mejorar la habilidad del despertador 900 veces"
  },
  Task_56138_Name = {
    Text = "\"Maestría en todas las armas\"VII"
  },
  Task_56140_Desc = {
    Text = "Completar la transcripción del pacto 10000 veces"
  },
  Task_56140_Name = {
    Text = "Cliente demoníaco"
  },
  Task_56156_Desc = {
    Text = "Acumulación de la rueda del destino 800 veces"
  },
  Task_56156_Name = {
    Text = "El futuro del entrelazamiento cuántico II"
  },
  Task_56157_Desc = {
    Text = "Acumulación de la rueda del destino 900 veces"
  },
  Task_56157_Name = {
    Text = "El futuro del entrelazamiento cuántico III"
  },
  Task_56161_Desc = {
    Text = "La afinidad de Horla alcanza el nivel 10"
  },
  Task_56162_Desc = {
    Text = "La afinidad de Miria alcanzó el nivel 10"
  },
  Task_56177_Desc = {
    Text = "Obtener 80 tipos diferentes de ruedas del destino"
  },
  Task_56177_Name = {
    Text = "Tejedor del destino"
  },
  Task_56178_Desc = {
    Text = "Obtener 70 tipos diferentes de ruedas del destino"
  },
  Task_56178_Name = {
    Text = "Controlador de lo efímero"
  },
  Task_56179_Desc = {
    Text = "Mejorar la habilidad del despertador 300 veces"
  },
  Task_56179_Name = {
    Text = "\"Maestría en todas las armas\"I"
  },
  Task_56180_Desc = {
    Text = "Acumulación de la rueda del destino 1100 veces"
  },
  Task_56180_Name = {
    Text = "El futuro del entrelazamiento cuántico V"
  },
  Task_56181_Desc = {
    Text = "Acumulación de la rueda del destino 1200 veces"
  },
  Task_56181_Name = {
    Text = "El futuro del entrelazamiento cuántico VI"
  },
  Task_56182_Desc = {
    Text = "Me gusta 1000 veces"
  },
  Task_56182_Name = {
    Text = "Forajido social"
  },
  Task_56184_Desc = {
    Text = "Me gusta 250 veces"
  },
  Task_56184_Name = {
    Text = "Un gran paso hacia el exterior"
  },
  Task_56185_Desc = {
    Text = "Me gusta 500 veces"
  },
  Task_56185_Name = {
    Text = "Un gran paso hacia el mundo"
  },
  Task_56186_Desc = {
    Text = "Descomponer 2000 ruedas de destino"
  },
  Task_56186_Name = {
    Text = "Amo del destino"
  },
  Task_56187_Desc = {
    Text = "Descomponer 1000 ruedas de vida"
  },
  Task_56187_Name = {
    Text = "Agarra el destino por el cuello"
  },
  Task_56188_Desc = {
    Text = "Obtener 60 tipos diferentes de ruedas del destino"
  },
  Task_56188_Name = {
    Text = "Aprendiz del destino II"
  },
  Task_56189_Desc = {
    Text = "Obtener 50 tipos diferentes de ruedas del destino"
  },
  Task_56189_Name = {
    Text = "Aprendiz del destino I"
  },
  Task_56191_Desc = {
    Text = "Acumulación de la rueda del destino 1000 veces"
  },
  Task_56191_Name = {
    Text = "El futuro del entrelazamiento cuántico IV"
  },
  Task_56192_Desc = {
    Text = "Descomponer 500 ruedas de destino"
  },
  Task_56192_Name = {
    Text = "Desafía al destino"
  },
  Task_56349_Desc = {
    Text = "Repele al jefe \"Aigis\""
  },
  Task_56349_Name = {Text = "Objetivo"},
  Task_56350_Desc = {
    Text = "Rechaza al jefe \"Dafdell\""
  },
  Task_56350_Name = {Text = "Objetivo"},
  Task_56351_Desc = {
    Text = "Repele al jefe \"Leigh\""
  },
  Task_56351_Name = {Text = "Objetivo"},
  Task_56352_Desc = {
    Text = "Repele al jefe \"Horla\""
  },
  Task_56352_Name = {Text = "Objetivo"},
  Task_56353_Desc = {
    Text = "Rechaza al jefe \"24\""
  },
  Task_56353_Name = {Text = "Objetivo"},
  Task_56412_Desc = {
    Text = "Pasar cualquier dificultad de \"Su Llegada\""
  },
  Task_56413_Desc = {
    Text = "Completa \"Ejecutor\" en cualquier dificultad"
  },
  Task_56414_Desc = {
    Text = "Útero oscuro·Superar"
  },
  Task_56415_Desc = {
    Text = "Completa \"Sudario\" en cualquier dificultad"
  },
  Task_56416_Desc = {
    Text = "Útero oscuro: Reino"
  },
  Task_56417_Desc = {
    Text = "Completa \"Hibernación\" en cualquier dificultad"
  },
  Task_56420_Desc = {
    Text = "Pasar cualquier dificultad de \"Cordero Sacrificado\""
  },
  Task_56421_Desc = {
    Text = "Pasar cualquier dificultad de \"Grieta Espaciotemporal\""
  },
  Task_56422_Desc = {
    Text = "Completa \"Estrella Amarilla\" en cualquier dificultad"
  },
  Task_57121_Desc = {
    Text = "Superar \"Masacre de corderos\" en dificultad locura"
  },
  Task_57122_Desc = {
    Text = "Superar \"Ejecutor\" en dificultad locura"
  },
  Task_57123_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 2 veces en \"Útero Oscuro\""
  },
  Task_57124_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 2 veces en \"Útero Oscuro\""
  },
  Task_57125_Desc = {
    Text = "Superar \"Su llegada\" en dificultad locura"
  },
  Task_57126_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 1 vez en \"Útero Oscuro\""
  },
  Task_57127_Desc = {
    Text = "Superar \"Abismo de tiempo y espacio\" en dificultad locura"
  },
  Task_57128_Desc = {
    Text = "Completar \"Estrella amarilla\" en dificultad locura"
  },
  Task_57129_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 1 vez en \"Útero Oscuro\""
  },
  Task_57130_Desc = {
    Text = "Superar \"Hibernación\" en dificultad locura"
  },
  Task_57131_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 2 veces en \"Útero Oscuro\""
  },
  Task_57132_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 1 vez en \"Útero Oscuro\""
  },
  Task_57133_Desc = {
    Text = "Completa todas las misiones de \"Útero Oscuro·Pasar\" y \"Útero Oscuro·Dominio\""
  },
  Task_57134_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 2 veces en \"Útero Oscuro\""
  },
  Task_57135_Desc = {
    Text = "Superar \"Sábana mortuoria\" en dificultad locura"
  },
  Task_57136_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 1 vez en \"Útero Oscuro\""
  },
  Task_57137_Desc = {
    Text = "Útero oscuro·Locura"
  },
  Task_57369_Desc = {
    Text = "Completa \"Rama en el Pico\" en cualquier dificultad"
  },
  Task_57370_Desc = {
    Text = "Leyenda de la noche lunar·Locura"
  },
  Task_57371_Desc = {
    Text = "Pasar cualquier dificultad de \"Enigma de la Habitación Cerrada\""
  },
  Task_57372_Desc = {
    Text = "Leyenda de la noche lunar·Superar"
  },
  Task_57373_Desc = {
    Text = "Superar \"Sujetar rama\" en dificultad locura"
  },
  Task_57374_Desc = {
    Text = "Pasar cualquier dificultad de \"Cuerpo Sin Cabeza\""
  },
  Task_57375_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 2 veces en \"Cuentos bajo la luna\""
  },
  Task_57376_Desc = {
    Text = "Usa un Despertador del Reino de la Carne para ganar 2 veces en \"Cuentos bajo la luna\""
  },
  Task_57377_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 1 vez en \"Relatos a la luz de la luna\""
  },
  Task_57378_Desc = {
    Text = "Completar \"invitado inesperado\" en dificultad locura"
  },
  Task_57379_Desc = {
    Text = "Superar \"Cadáver sin cabeza\" en dificultad locura"
  },
  Task_57380_Desc = {
    Text = "Completar todas las tareas de \"relatos a la luz de la luna·superación\""
  },
  Task_57381_Desc = {
    Text = "Completar \"misterio de la habitación\" en dificultad locura"
  },
  Task_57382_Desc = {
    Text = "Usa un Despertador del Ultra Dominio para ganar una vez en «Cuentos bajo la luna»"
  },
  Task_57383_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 2 veces en \"Cuentos bajo la luna\""
  },
  Task_57384_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 1 vez en «Relatos a la luz de la luna»"
  },
  Task_57385_Desc = {
    Text = "Usa un despertador del Dominio del Mar Profundo para ganar 2 veces en «Cuentos bajo la luna»"
  },
  Task_57386_Desc = {
    Text = "Pasar cualquier dificultad de \"Multitud Afortunada\""
  },
  Task_57387_Desc = {
    Text = "Completar \"testimonio de no estar\" en dificultad locura"
  },
  Task_57388_Desc = {
    Text = "Pasar cualquier dificultad de \"Amigo del Detective\""
  },
  Task_57389_Desc = {
    Text = "Pasar cualquier dificultad de \"Visitante Inesperado\""
  },
  Task_57390_Desc = {
    Text = "Usa un Despertador del Reino del Caos para ganar 1 vez en «Cuentos bajo la luna»"
  },
  Task_57391_Desc = {
    Text = "Leyenda de la noche lunar: Reino"
  },
  Task_57392_Desc = {
    Text = "Completar \"amigo detective\" en dificultad locura"
  },
  Task_57393_Desc = {
    Text = "Pasar cualquier dificultad de \"Confesión de Ausencia\""
  },
  Task_57394_Desc = {
    Text = "Superar \"La suerte de la muchedumbre\" en dificultad locura"
  },
  Task_57404_Desc = {
    Text = "Pasar cualquier dificultad de \"Epílogo\""
  },
  Task_57405_Desc = {
    Text = "Pasar cualquier dificultad de \"Truco Invertido\""
  },
  Task_57406_Desc = {
    Text = "Completar \"posdata\" en dificultad locura"
  },
  Task_57407_Desc = {
    Text = "Superar \"Truco invertido\" en dificultad locura"
  },
  Task_57409_Desc = {
    Text = "Completa Registro de Despacho \"¡Buena Caza!\""
  },
  Task_57570_Desc = {
    Text = "Pasar cualquier dificultad de \"Truco Invertido\""
  },
  Task_57571_Desc = {
    Text = "Pasar cualquier dificultad de \"Amigo del Detective\""
  },
  Task_57572_Desc = {
    Text = "Pasar cualquier dificultad de \"Cuerpo Sin Cabeza\""
  },
  Task_57573_Desc = {
    Text = "Pasar cualquier dificultad de \"Cordero Sacrificado\""
  },
  Task_57574_Desc = {
    Text = "Pasar cualquier dificultad de \"Confesión de Ausencia\""
  },
  Task_57575_Desc = {
    Text = "Completa \"Estrella Amarilla\" en cualquier dificultad"
  },
  Task_57576_Desc = {
    Text = "Pasar cualquier dificultad de \"Su Llegada\""
  },
  Task_57577_Desc = {
    Text = "Completa \"Ejecutor\" en cualquier dificultad"
  },
  Task_57578_Desc = {
    Text = "Pasar cualquier dificultad de \"Epílogo\""
  },
  Task_57579_Desc = {
    Text = "Completa \"Sudario\" en cualquier dificultad"
  },
  Task_57580_Desc = {
    Text = "Pasar cualquier dificultad de \"Visitante Inesperado\""
  },
  Task_57581_Desc = {
    Text = "Completa \"Hibernación\" en cualquier dificultad"
  },
  Task_57582_Desc = {
    Text = "Pasar cualquier dificultad de \"Grieta Espaciotemporal\""
  },
  Task_57583_Desc = {
    Text = "Completa \"Rama en el Pico\" en cualquier dificultad"
  },
  Task_57584_Desc = {
    Text = "Pasar cualquier dificultad de \"Multitud Afortunada\""
  },
  Task_57585_Desc = {
    Text = "Pasar cualquier dificultad de \"Enigma de la Habitación Cerrada\""
  },
  Task_58104_Desc = {
    Text = "Pasar cualquier dificultad de \"Confesión\""
  },
  Task_58107_Desc = {
    Text = "Pasar cualquier dificultad de \"Acusación\""
  },
  Task_58109_Desc = {
    Text = "Completar \"paranoia\" en dificultad locura"
  },
  Task_58110_Desc = {
    Text = "Pasar cualquier dificultad de \"Disputa\""
  },
  Task_58111_Desc = {
    Text = "Pasar cualquier dificultad de \"Disputa\""
  },
  Task_58112_Desc = {
    Text = "Pasar cualquier dificultad de \"Confesión\""
  },
  Task_58113_Desc = {
    Text = "Pasar cualquier dificultad de \"Paranoia\""
  },
  Task_58114_Desc = {
    Text = "Superar \"Confesión\" en dificultad locura"
  },
  Task_58115_Desc = {
    Text = "Pasar cualquier dificultad de \"Demanda\""
  },
  Task_58118_Desc = {
    Text = "Superar \"Recriminación\" en dificultad locura"
  },
  Task_58119_Desc = {
    Text = "Superar \"Solicitar\" en dificultad locura"
  },
  Task_58120_Desc = {
    Text = "Completar todos los niveles de \"camino de la iglesia\" en cualquier dificultad"
  },
  Task_58122_Desc = {
    Text = "Pasar cualquier dificultad de \"Acusación\""
  },
  Task_58123_Desc = {
    Text = "Lugar de venta benéfica de la iglesia"
  },
  Task_58124_Desc = {
    Text = "Pasar cualquier dificultad de \"Paranoia\""
  },
  Task_58126_Desc = {
    Text = "Pasar cualquier dificultad de \"Demanda\""
  },
  Task_58128_Desc = {
    Text = "Camino de la iglesia·locura"
  },
  Task_58130_Desc = {
    Text = "Camino de la iglesia·crecimiento"
  },
  Task_58131_Desc = {
    Text = "Completar \"competencia\" en dificultad locura"
  },
  Task_58132_Desc = {
    Text = "\"Compra 100 veces en la \"Venta Mágica de Big John\"\""
  },
  Task_58133_Desc = {
    Text = "\"Compra 200 veces en la \"Venta Mágica de Big John\"\""
  },
  Task_58134_Desc = {
    Text = "Compra 100 veces en \"La tienda de la Sra. Grey\""
  },
  Task_58135_Desc = {
    Text = "Compra 200 veces en \"La tienda de la Sra. Grey\""
  },
  Task_58136_Desc = {
    Text = "Comprar 200 veces en la \"Venta Especial de Smith\""
  },
  Task_58137_Desc = {
    Text = "Comprar 100 veces en la \"Venta Especial de Smith\""
  },
  Task_58138_Desc = {
    Text = "Completa el evento de investigación\"{s1}\""
  },
  Task_58500_Desc = {
    Text = "Sonido atronador·Superar"
  },
  Task_58501_Desc = {
    Text = "Superar \"Orquesta y arreglos\" en dificultad locura"
  },
  Task_58502_Desc = {
    Text = "Pasar cualquier dificultad de \"Obertura\""
  },
  Task_58503_Desc = {
    Text = "Pasar cualquier dificultad de \"Minueto\""
  },
  Task_58504_Desc = {
    Text = "Pasar cualquier dificultad de \"Eco\""
  },
  Task_58505_Desc = {
    Text = "Pasar cualquier dificultad de \"Finale\""
  },
  Task_58506_Desc = {
    Text = "Pasar cualquier dificultad de \"Adagio\""
  },
  Task_58507_Desc = {
    Text = "Superar \"Ritmo rápido\" en dificultad locura"
  },
  Task_58508_Desc = {
    Text = "Completar \"minueto\" en dificultad locura"
  },
  Task_58509_Desc = {
    Text = "Pasar cualquier dificultad de \"Eco\""
  },
  Task_58510_Desc = {
    Text = "Usa un Despertador del Dominio del Caos para ganar 1 vez en «Sonido de Estruendo»"
  },
  Task_58511_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 2 veces en \"Sonido de Estruendo\""
  },
  Task_58512_Desc = {
    Text = "Completa \"Sueño Perdido\" en cualquier dificultad"
  },
  Task_58513_Desc = {
    Text = "Sonido atronador: Reino"
  },
  Task_58514_Desc = {
    Text = "Completar \"eco\" en dificultad locura"
  },
  Task_58515_Desc = {
    Text = "Pasar cualquier dificultad de \"Minueto\""
  },
  Task_58516_Desc = {
    Text = "Sonido atronador·Locura"
  },
  Task_58517_Desc = {
    Text = "Pasar cualquier dificultad de \"Allegro\""
  },
  Task_58518_Desc = {
    Text = "Superar \"Obertura\" en dificultad locura"
  },
  Task_58519_Desc = {
    Text = "Pasar cualquier dificultad de \"Orquestación\""
  },
  Task_58520_Desc = {
    Text = "Superar \"Ritmo lento\" en dificultad locura"
  },
  Task_58521_Desc = {
    Text = "Pasar cualquier dificultad de \"Adagio\""
  },
  Task_58522_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 2 veces en \"Sonido de Estruendo\""
  },
  Task_58523_Desc = {
    Text = "Usa un despertador del Dominio del Mar Profundo para obtener 1 victoria en \"Sonido de Estruendo\""
  },
  Task_58524_Desc = {
    Text = "Pasar cualquier dificultad de \"Caída del Telón\""
  },
  Task_58525_Desc = {
    Text = "Superar \"Coda\" en dificultad locura"
  },
  Task_58526_Desc = {
    Text = "Completar \"Sueños perdidos\" en dificultad locura"
  },
  Task_58527_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 2 veces en \"Sonido de Estruendo\""
  },
  Task_58528_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 1 vez en \"Sonido de Estruendo\""
  },
  Task_58529_Desc = {
    Text = "Pasar cualquier dificultad de \"Allegro\""
  },
  Task_58530_Desc = {
    Text = "Completa todas las misiones de \"Sonido del Trueno·Pasar\""
  },
  Task_58531_Desc = {
    Text = "Pasar cualquier dificultad de \"Obertura\""
  },
  Task_58532_Desc = {
    Text = "Pasar cualquier dificultad de \"Caída del Telón\""
  },
  Task_58533_Desc = {
    Text = "Pasar cualquier dificultad de \"Orquestación\""
  },
  Task_58534_Desc = {
    Text = "Completa \"Sueño Perdido\" en cualquier dificultad"
  },
  Task_58535_Desc = {
    Text = "Pasar cualquier dificultad de \"Finale\""
  },
  Task_58536_Desc = {
    Text = "Superar \"Caída del telón\" en dificultad locura"
  },
  Task_58537_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 1 vez en \"Sonido de Estruendo\""
  },
  Task_58538_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 2 veces en \"Sonido de Estruendo\""
  },
  Task_58989_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_58989_Name = {
    Text = "Rápido y decisivo"
  },
  Task_58990_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_58990_Name = {
    Text = "Rápido y decisivo"
  },
  Task_58991_Desc = {
    Text = "En la batalla final, roba al menos 5 cartas adicionales en una ronda"
  },
  Task_58991_Name = {
    Text = "¡Roba carta!"
  },
  Task_58992_Desc = {
    Text = "No tener más de 2 cartas de síntoma durante la superación"
  },
  Task_58992_Name = {
    Text = "Ahorro de energía"
  },
  Task_58993_Desc = {
    Text = "Obtén al menos 4 tipos diferentes de plegaria"
  },
  Task_58993_Name = {
    Text = "Marca del Alma"
  },
  Task_58994_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_58994_Name = {
    Text = "Rápido y decisivo"
  },
  Task_58995_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_58995_Name = {
    Text = "Rápido y decisivo"
  },
  Task_58996_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_58996_Name = {
    Text = "Rápido y decisivo"
  },
  Task_58997_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_58997_Name = {
    Text = "Rápido y decisivo"
  },
  Task_58998_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_58998_Name = {
    Text = "Rápido y decisivo"
  },
  Task_58999_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_58999_Name = {
    Text = "Rápido y decisivo"
  },
  Task_59000_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_59000_Name = {
    Text = "Rápido y decisivo"
  },
  Task_59001_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_59001_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_59002_Desc = {
    Text = "No tener más de 3 cartas de síntoma durante la superación"
  },
  Task_59002_Name = {
    Text = "Ahorro de energía"
  },
  Task_59003_Desc = {
    Text = "No tener más de 2 cartas de síntoma durante la superación"
  },
  Task_59003_Name = {
    Text = "Ahorro de energía"
  },
  Task_59004_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_59004_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_59005_Desc = {
    Text = "Completa llevando al menos 8 creaciones"
  },
  Task_59005_Name = {
    Text = "Tesoros Secretos"
  },
  Task_59006_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_59006_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_59007_Desc = {
    Text = "Llevar al menos 1 reliquia maldita durante la superación"
  },
  Task_59007_Name = {
    Text = "Tesoros Secretos"
  },
  Task_59008_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_59008_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_59009_Desc = {
    Text = "En la batalla final, juega al menos 6 cartas en una ronda"
  },
  Task_59009_Name = {Text = "Mi turno"},
  Task_59010_Desc = {
    Text = "En la batalla final, acumula al menos un escudo del 65% de la salud máxima en una ronda"
  },
  Task_59010_Name = {
    Text = "Cuerpo de acero"
  },
  Task_59011_Desc = {
    Text = "En la batalla final, juega al menos 6 cartas en una ronda"
  },
  Task_59011_Name = {Text = "Mi turno"},
  Task_59012_Desc = {
    Text = "En la batalla final, acumula al menos un escudo del 65% de la salud máxima en una ronda"
  },
  Task_59012_Name = {
    Text = "Cuerpo de acero"
  },
  Task_59013_Desc = {
    Text = "En la batalla final, roba al menos 5 cartas adicionales en una ronda"
  },
  Task_59013_Name = {
    Text = "¡Roba carta!"
  },
  Task_59014_Desc = {
    Text = "En la batalla final, causa al menos 20000 puntos de daño en una ronda"
  },
  Task_59014_Name = {
    Text = "Golpe total"
  },
  Task_59015_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_59015_Name = {
    Text = "Elegante y preciso"
  },
  Task_59016_Desc = {
    Text = "Obtén al menos 4 tipos diferentes de plegaria"
  },
  Task_59016_Name = {
    Text = "Marca del Alma"
  },
  Task_59017_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_59017_Name = {
    Text = "Elegante y preciso"
  },
  Task_59018_Desc = {
    Text = "Llevar al menos 1 reliquia maldita durante la superación"
  },
  Task_59018_Name = {
    Text = "Tesoros Secretos"
  },
  Task_59019_Desc = {
    Text = "Despertar todos los despertadores durante la superación"
  },
  Task_59019_Name = {
    Text = "Abrazo infinito"
  },
  Task_59020_Desc = {
    Text = "Completa llevando al menos 2 creaciones"
  },
  Task_59020_Name = {
    Text = "Tesoros Secretos"
  },
  Task_59021_Desc = {
    Text = "Llevar al menos 1 reliquia maldita durante la superación"
  },
  Task_59021_Name = {
    Text = "Tesoros Secretos"
  },
  Task_59022_Desc = {
    Text = "No tener más de 2 cartas de síntoma durante la superación"
  },
  Task_59022_Name = {
    Text = "Ahorro de energía"
  },
  Task_59023_Desc = {
    Text = "En la batalla final, roba al menos 4 cartas adicionales en una ronda"
  },
  Task_59023_Name = {
    Text = "¡Roba carta!"
  },
  Task_59024_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_59024_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_59025_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_59025_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_59026_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_59026_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_59027_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_59027_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_59028_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_59028_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_59029_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_59029_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_59030_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_59030_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_59031_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_59031_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_59032_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_59032_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_59033_Desc = {
    Text = "Despertar todos los despertadores durante la superación"
  },
  Task_59033_Name = {
    Text = "Abrazo infinito"
  },
  Task_59034_Desc = {
    Text = "Completa llevando al menos 2 creaciones"
  },
  Task_59034_Name = {
    Text = "Tesoros Secretos"
  },
  Task_59035_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_59035_Name = {
    Text = "Rápido y decisivo"
  },
  Task_59036_Desc = {
    Text = "Llevar al menos 1 reliquia maldita durante la superación"
  },
  Task_59036_Name = {
    Text = "Tesoros Secretos"
  },
  Task_59037_Desc = {
    Text = "Gana la batalla final en 18 turnos o menos"
  },
  Task_59037_Name = {
    Text = "Rápido y decisivo"
  },
  Task_59038_Desc = {
    Text = "Gana la batalla final en 12 turnos o menos"
  },
  Task_59038_Name = {
    Text = "Rápido y decisivo"
  },
  Task_59039_Desc = {
    Text = "En la batalla final, acumula al menos un escudo del 60% de la salud máxima en una ronda"
  },
  Task_59039_Name = {
    Text = "Cuerpo de acero"
  },
  Task_59040_Desc = {
    Text = "En la batalla final, juega al menos 5 cartas en una ronda"
  },
  Task_59040_Name = {Text = "Mi turno"},
  Task_59041_Desc = {
    Text = "En la batalla final, acumula al menos un escudo del 60% de la salud máxima en una ronda"
  },
  Task_59041_Name = {
    Text = "Cuerpo de acero"
  },
  Task_59042_Desc = {
    Text = "No tener más de 3 cartas de síntoma durante la superación"
  },
  Task_59042_Name = {
    Text = "Ahorro de energía"
  },
  Task_59043_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_59043_Name = {
    Text = "Elegante y preciso"
  },
  Task_59044_Desc = {
    Text = "Gana la batalla final en 18 turnos o menos"
  },
  Task_59044_Name = {
    Text = "Rápido y decisivo"
  },
  Task_59045_Desc = {
    Text = "En la batalla final, roba al menos 4 cartas adicionales en una ronda"
  },
  Task_59045_Name = {
    Text = "¡Roba carta!"
  },
  Task_59046_Desc = {
    Text = "Completa llevando al menos 8 creaciones"
  },
  Task_59046_Name = {
    Text = "Tesoros Secretos"
  },
  Task_59047_Desc = {
    Text = "En la batalla final, juega al menos 5 cartas en una ronda"
  },
  Task_59047_Name = {Text = "Mi turno"},
  Task_59048_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_59048_Name = {
    Text = "Elegante y preciso"
  },
  Task_59438_Desc = {
    Text = "La afinidad de Ryker alcanzó el nivel 10"
  },
  Task_60163_Desc = {
    Text = "Completa el nivel"
  },
  Task_60163_Name = {
    Text = "Completa el nivel"
  },
  Task_60163_UnlockCondDesc = {
    Text = "Completa el nivel 8-9 para desbloquear"
  },
  Task_60164_Desc = {
    Text = "Completa el nivel"
  },
  Task_60164_Name = {
    Text = "Completa el nivel"
  },
  Task_60164_UnlockCondDesc = {
    Text = "Completa el nivel 8-11 para desbloquear"
  },
  Task_60165_Desc = {
    Text = "Completa el nivel"
  },
  Task_60165_Name = {
    Text = "Completa el nivel"
  },
  Task_60165_UnlockCondDesc = {
    Text = "Completa el nivel 8-10 para desbloquear"
  },
  Task_60443_Desc = {
    Text = "Pasar Capítulo Olvidado, capítulo 4 «En el Silencio»"
  },
  Task_60444_Desc = {
    Text = "Valor de entrenamiento especial alcanza 150 por primera vez"
  },
  Task_60445_Desc = {
    Text = "Valor de entrenamiento especial alcanza 325 por primera vez"
  },
  Task_60446_Desc = {
    Text = "Valor de entrenamiento especial alcanza 50 por primera vez"
  },
  Task_60447_Desc = {
    Text = "Valor de entrenamiento especial alcanza 100 por primera vez"
  },
  Task_60448_Desc = {
    Text = "Pasar Capítulo Olvidado, capítulo 4 «En el Silencio»: Dificultad"
  },
  Task_60449_Desc = {
    Text = "Valor de entrenamiento especial alcanza 300 por primera vez"
  },
  Task_60450_Desc = {
    Text = "Pasar Capítulo Olvidado, capítulo 2 «En nombre de las estatuas de cera»"
  },
  Task_60451_Desc = {
    Text = "Pasar Capítulo Olvidado, capítulo 5 «Ojo de tormenta»: Dificultad"
  },
  Task_60452_Desc = {
    Text = "Valor de entrenamiento especial alcanza 225 por primera vez"
  },
  Task_60453_Desc = {
    Text = "Pasar Capítulo Olvidado, capítulo 1 «Secretos del Este»"
  },
  Task_60454_Desc = {
    Text = "Pasar Capítulo Olvidado, capítulo 6 «Estrellas retorcidas»: Dificultad"
  },
  Task_60455_Desc = {
    Text = "Pasar Capítulo Olvidado, capítulo 2 «En nombre de las estatuas de cera»: Dificultad"
  },
  Task_60456_Desc = {
    Text = "Pasar Capítulo Olvidado, capítulo 5 «Ojo de tormenta»"
  },
  Task_60457_Desc = {
    Text = "Pasar Capítulo Olvidado, capítulo 3 «Cuidado con los perros peligrosos»: Dificultad"
  },
  Task_60458_Desc = {
    Text = "Pasar Capítulo Olvidado, capítulo 1 «Secretos del Este»: Dificultad"
  },
  Task_60459_Desc = {
    Text = "Pasar Capítulo Olvidado, capítulo 3 «Cuidado con los perros peligrosos»"
  },
  Task_60460_Desc = {
    Text = "Pasar Capítulo Olvidado, capítulo 6 «Estrellas retorcidas»"
  },
  Task_60461_Desc = {
    Text = "Valor de entrenamiento especial alcanza 350 por primera vez"
  },
  Task_60601_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60602_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60603_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60604_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60606_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60607_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60608_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60609_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60610_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60611_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60612_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60613_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60614_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60615_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60616_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60617_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60618_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60619_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60620_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60622_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60623_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60624_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60625_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60626_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60627_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60628_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60629_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60630_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60631_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60633_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60634_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60635_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60636_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60637_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60638_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60639_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60640_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60641_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60642_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60643_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60644_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60645_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60646_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60647_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60648_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60649_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60650_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60651_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60653_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60654_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60655_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60656_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60657_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60658_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60659_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60660_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60661_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60663_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60664_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60665_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60666_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60667_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60668_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60669_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60670_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60671_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60672_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60673_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60674_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60675_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60676_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60677_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60678_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60680_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60681_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60682_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60683_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60684_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60685_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60686_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60687_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60688_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60689_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60690_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60691_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60692_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60694_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60696_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60697_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60699_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60742_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60743_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60747_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60748_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60749_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60750_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60751_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60752_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60754_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60755_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60757_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60758_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60759_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60760_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60761_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60763_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60765_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60766_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60768_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60769_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60770_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60772_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60773_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60774_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60777_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60778_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60779_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60780_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60781_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60782_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60783_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60784_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60785_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60787_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60788_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60789_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60790_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60793_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60795_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60796_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60797_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60798_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60799_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60800_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60801_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60803_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60804_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60805_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_60829_Desc = {
    Text = "La afinidad de Hameln alcanza el nivel 10"
  },
  Task_61103_Desc = {
    Text = "Obtener origen Muñeca"
  },
  Task_61103_Name = {
    Text = "Obtener origen Muñeca"
  },
  Task_61104_Desc = {
    Text = "Obtener origen Helot"
  },
  Task_61104_Name = {
    Text = "Obtener origen Helot"
  },
  Task_61105_Desc = {
    Text = "Obtén Lily"
  },
  Task_61105_Name = {
    Text = "Obtén Lily"
  },
  Task_61106_Desc = {
    Text = "Obtener Horla"
  },
  Task_61106_Name = {
    Text = "Obtener Horla"
  },
  Task_61107_Desc = {
    Text = "Obtener a Miriam"
  },
  Task_61107_Name = {
    Text = "Obtener a Miriam"
  },
  Task_61108_Desc = {
    Text = "Obtén a Ryker"
  },
  Task_61108_Name = {
    Text = "Obtén a Ryker"
  },
  Task_61109_Desc = {
    Text = "Obtén Sorel"
  },
  Task_61109_Name = {
    Text = "Obtén Sorel"
  },
  Task_61110_Desc = {
    Text = "Obtén Salvador"
  },
  Task_61110_Name = {
    Text = "Obtén Salvador"
  },
  Task_61111_Desc = {
    Text = "Obtener a Wanda"
  },
  Task_61111_Name = {
    Text = "Obtener a Wanda"
  },
  Task_61112_Desc = {
    Text = "Obtener Tulu"
  },
  Task_61112_Name = {
    Text = "Obtener Tulu"
  },
  Task_61113_Desc = {
    Text = "Obtener \"24\""
  },
  Task_61113_Name = {
    Text = "Obtener \"24\""
  },
  Task_61114_Desc = {
    Text = "Obtener Tawil"
  },
  Task_61114_Name = {
    Text = "Obtener Tawil"
  },
  Task_61115_Desc = {
    Text = "Obtener Thais"
  },
  Task_61115_Name = {
    Text = "Obtener Thais"
  },
  Task_61116_Desc = {
    Text = "Obtén hameln"
  },
  Task_61116_Name = {
    Text = "Obtén hameln"
  },
  Task_61117_Desc = {
    Text = "Obtén Daffodil"
  },
  Task_61117_Name = {
    Text = "Obtén Daffodil"
  },
  Task_61118_Desc = {
    Text = "Obtener Murphy"
  },
  Task_61118_Name = {
    Text = "Obtener Murphy"
  },
  Task_61157_Desc = {
    Text = "Completar Nivel de Dificultad 8-10"
  },
  Task_61158_Desc = {
    Text = "Pasar Capítulo Olvidado, capítulo 7 «Río del Deseo»"
  },
  Task_61159_Desc = {
    Text = "Pasar Capítulo Olvidado, capítulo 7 «Río del Deseo»: Dificultad"
  },
  Task_61160_Desc = {
    Text = "Completar Nivel de Dificultad 8-10"
  },
  Task_61161_Desc = {
    Text = "Pasar Capítulo Olvidado, capítulo 8 «Sinfonía final»"
  },
  Task_61162_Desc = {
    Text = "Pasar Capítulo Olvidado, capítulo 7 «Río del Deseo»: Dificultad"
  },
  Task_61163_Desc = {
    Text = "Pasar Capítulo Olvidado, capítulo 7 «Río del Deseo»"
  },
  Task_61164_Desc = {
    Text = "Pasar Capítulo Olvidado, capítulo 8 «Sinfonía final»"
  },
  Task_61186_Desc = {
    Text = "Pasar cualquier dificultad de \"Un Recuerdo\""
  },
  Task_61187_Desc = {
    Text = "Completa \"Ciudad Dorada\" en cualquier dificultad"
  },
  Task_61188_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 1 vez en \"Ciudad en el lago\""
  },
  Task_61189_Desc = {
    Text = "Completa todas las misiones de \"Ciudad en el lago·Superar\""
  },
  Task_61190_Desc = {
    Text = "Pasar cualquier dificultad de \"Apocalipsis\""
  },
  Task_61191_Desc = {
    Text = "Superar \"Realidad\" en dificultad locura"
  },
  Task_61192_Desc = {
    Text = "Completar \"Ciudad dorada\" en dificultad locura"
  },
  Task_61193_Desc = {
    Text = "Pasar cualquier dificultad de \"Espejismo\""
  },
  Task_61194_Desc = {
    Text = "Ciudad en el lago · Completado"
  },
  Task_61195_Desc = {
    Text = "Pasar cualquier dificultad de \"Realidad\""
  },
  Task_61196_Desc = {
    Text = "Pasar cualquier dificultad de \"Fresia\""
  },
  Task_61197_Desc = {
    Text = "Pasar cualquier dificultad de \"Espejismo\""
  },
  Task_61198_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 1 vez en \"Ciudad en el lago\""
  },
  Task_61199_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 1 vez en \"Ciudad en el lago\""
  },
  Task_61200_Desc = {
    Text = "Superar \"Espejismos\" en dificultad locura"
  },
  Task_61201_Desc = {
    Text = "Ciudad en el lago · Frontera"
  },
  Task_61202_Desc = {
    Text = "Completa \"Ciudad Dorada\" en cualquier dificultad"
  },
  Task_61203_Desc = {
    Text = "Pasar cualquier dificultad de \"Apocalipsis\""
  },
  Task_61204_Desc = {
    Text = "Pasar cualquier dificultad de \"El Pozo\""
  },
  Task_61205_Desc = {
    Text = "Pasar cualquier dificultad de \"Un Recuerdo\""
  },
  Task_61206_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 1 vez en \"Ciudad en el lago\""
  },
  Task_61207_Desc = {
    Text = "Superar \"Cala pequeña\" en dificultad locura"
  },
  Task_61208_Desc = {
    Text = "Completar \"revelación\" en dificultad locura"
  },
  Task_61209_Desc = {
    Text = "Pasar cualquier dificultad de \"El Pozo\""
  },
  Task_61210_Desc = {
    Text = "Pasar cualquier dificultad de \"Fresia\""
  },
  Task_61211_Desc = {
    Text = "Ciudad en el lago · Locura"
  },
  Task_61212_Desc = {
    Text = "Pasar cualquier dificultad de \"Realidad\""
  },
  Task_61213_Desc = {
    Text = "Completar \"un recuerdo\" en dificultad locura"
  },
  Task_61214_Desc = {
    Text = "Completar \"pozo\" en dificultad locura"
  },
  Task_61215_Desc = {
    Text = "Completar el errante - Banquete ardiendo"
  },
  Task_61375_Desc = {
    Text = "Inicio de sesión acumulado 12 días"
  },
  Task_61376_Desc = {
    Text = "Inicio de sesión acumulado 3 días"
  },
  Task_61377_Desc = {
    Text = "Inicio de sesión acumulado 9 días"
  },
  Task_61378_Desc = {
    Text = "Inicio de sesión acumulado 11 días"
  },
  Task_61379_Desc = {
    Text = "Inicio de sesión acumulado 10 días"
  },
  Task_61380_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_61381_Desc = {
    Text = "Inicio de sesión acumulado 4 días"
  },
  Task_61382_Desc = {
    Text = "Inicio de sesión acumulado 15 días"
  },
  Task_61383_Desc = {
    Text = "Inicio de sesión acumulado 14 días"
  },
  Task_61384_Desc = {
    Text = "Inicio de sesión acumulado 5 días"
  },
  Task_61385_Desc = {
    Text = "Inicio de sesión acumulado 8 días"
  },
  Task_61386_Desc = {
    Text = "Inicio de sesión acumulado 2 días"
  },
  Task_61387_Desc = {
    Text = "Inicio de sesión acumulado 13 días"
  },
  Task_61388_Desc = {
    Text = "Inicio de sesión acumulado 6 días"
  },
  Task_61389_Desc = {
    Text = "Inicio de sesión acumulado 16 días"
  },
  Task_61390_Desc = {
    Text = "Inicio de sesión acumulado 7 días"
  },
  Task_61394_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61395_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61396_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61397_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61398_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61399_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61400_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61401_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61402_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61403_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61404_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61405_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61407_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61408_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61409_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61410_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61411_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61412_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61413_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61414_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61415_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61416_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61417_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61418_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61419_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61420_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61421_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61422_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61425_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61426_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61427_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61428_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61430_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61431_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61432_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61433_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61434_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61435_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61436_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61438_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61439_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61440_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61441_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61442_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61443_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61444_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61445_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61446_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61447_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61448_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61449_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61450_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61451_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61452_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61453_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61455_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61456_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61457_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61458_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61459_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61460_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61461_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61462_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61463_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61464_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61465_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61466_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61468_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61469_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61470_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61471_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61472_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61473_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61474_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61475_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61476_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61477_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61478_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61479_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61481_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61519_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61520_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61521_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61522_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61523_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61524_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61525_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61526_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61527_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61528_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61616_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61617_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61620_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61621_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61622_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61623_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61626_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61627_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61628_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61629_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61631_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61633_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61634_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61636_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61637_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61639_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61640_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61642_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61643_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61644_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61645_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61648_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61649_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61650_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61652_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61653_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61654_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61655_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61657_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61659_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61660_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61661_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61662_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61665_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61666_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61668_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61669_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61671_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61672_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61673_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61675_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61676_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61678_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61679_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61681_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61682_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61684_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61685_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61687_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61688_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61690_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61691_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61693_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61694_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61696_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61697_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61699_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61700_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61701_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61702_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61704_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61705_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61706_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61707_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61709_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61710_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61712_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61713_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61716_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61717_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61719_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61720_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61722_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61723_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61725_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61726_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61727_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61729_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61731_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61733_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61734_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61735_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61736_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61739_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61740_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61743_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61744_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61748_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61749_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61750_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61751_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61753_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61754_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61756_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61757_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61758_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61759_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61762_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61763_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61765_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61766_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61767_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61769_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61770_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61771_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61772_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61774_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61777_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61778_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61781_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61782_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61783_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61784_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61785_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61788_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61789_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61791_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61792_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61794_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61795_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61796_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61797_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61798_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61801_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61802_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61804_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61805_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61807_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61808_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61810_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61811_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61814_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61815_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61816_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61817_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61819_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61820_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61821_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61824_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_61825_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_62002_Desc = {
    Text = "Superar \"Ver la montaña\" en dificultad locura"
  },
  Task_62003_Desc = {
    Text = "Pasar cualquier dificultad de \"Brote\""
  },
  Task_62004_Desc = {
    Text = "Ambición de la bestia·Dominio"
  },
  Task_62005_Desc = {
    Text = "Pasar cualquier dificultad de \"Noche Fría\""
  },
  Task_62006_Desc = {
    Text = "Recibe 200 devoluciones al intercambiar capullos en \"Ambición Devoradora\""
  },
  Task_62007_Desc = {
    Text = "Recibe 100 devoluciones al intercambiar capullos en \"Ambición Devoradora\""
  },
  Task_62008_Desc = {
    Text = "Completar \"noche fría\" en dificultad locura"
  },
  Task_62009_Desc = {
    Text = "Pasar cualquier dificultad de \"Noche Fría\""
  },
  Task_62010_Desc = {
    Text = "Completa \"Ver Montaña\" en cualquier dificultad"
  },
  Task_62011_Desc = {
    Text = "Pasar cualquier dificultad de \"Lucha de Bestias\""
  },
  Task_62012_Desc = {
    Text = "Completa \"Ver Montaña\" en cualquier dificultad"
  },
  Task_62013_Desc = {
    Text = "Usa un Despertador del Reino Ultra para ganar 1 vez en \"Ambición de la Bestia\""
  },
  Task_62014_Desc = {
    Text = "Boca gigante de la montaña"
  },
  Task_62015_Desc = {
    Text = "Superar \"Ruptura del suelo\" en dificultad locura"
  },
  Task_62016_Desc = {
    Text = "Ambición de la bestia·Locura"
  },
  Task_62017_Desc = {
    Text = "Superar \"Regresar\" en dificultad locura"
  },
  Task_62018_Desc = {
    Text = "Ambición de la bestia·Superado"
  },
  Task_62019_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 1 vez en \"Ambición de la bestia\""
  },
  Task_62020_Desc = {
    Text = "Al intercambiar brotes en \"esperanza de resurrección\", obteniendo 100 recompensas"
  },
  Task_62021_Desc = {
    Text = "Recibe 200 devoluciones al intercambiar capullos en \"Intención de Venganza\""
  },
  Task_62022_Desc = {
    Text = "Recibe 100 devoluciones al intercambiar capullos en \"Intención de Venganza\""
  },
  Task_62023_Desc = {
    Text = "Completar todas las tareas de \"Ambición de la bestia·Superado\""
  },
  Task_62024_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 1 vez en \"Ambición de la bestia\""
  },
  Task_62025_Desc = {
    Text = "Al intercambiar brotes en \"esperanza de resurrección\", obteniendo 200 recompensas"
  },
  Task_62026_Desc = {
    Text = "Superar \"Regresar\" en cualquier dificultad"
  },
  Task_62027_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 1 vez en \"Ambición de la bestia\""
  },
  Task_62028_Desc = {
    Text = "Pasar cualquier dificultad de \"Lucha de Bestias\""
  },
  Task_62029_Desc = {
    Text = "Superar \"Bestias de combate\" en dificultad locura"
  },
  Task_62030_Desc = {
    Text = "Superar \"Regresar\" en cualquier dificultad"
  },
  Task_62031_Desc = {
    Text = "Pasar cualquier dificultad de \"Brote\""
  },
  Task_62092_Desc = {
    Text = "Superar el registro especial \"el regreso de elworth\""
  },
  Task_62207_Desc = {
    Text = "La tasa de afinidad de la cadena de sangre·uvhash alcanza el nivel 10"
  },
  Task_62209_Desc = {
    Text = "Escapar de la montaña nevada"
  },
  Task_62209_Name = {Text = "Objetivo"},
  Task_62231_Desc = {
    Text = "Despierta 6 al obtener a Ryker"
  },
  Task_62231_Name = {
    Text = "Despierta 6 al obtener a Ryker"
  },
  Task_62231_UnlockCondDesc = {
    Text = "Actividad @despertador ryker paquete de iluminación 2"
  },
  Task_62232_Desc = {
    Text = "Despierta 2 al obtener a Jenkin"
  },
  Task_62232_Name = {
    Text = "Despierta 2 al obtener a Jenkin"
  },
  Task_62232_UnlockCondDesc = {
    Text = "Actividad @despertador jenkin paquete de iluminación 1"
  },
  Task_62233_Desc = {
    Text = "Despierta 6 al obtener a Jenkin"
  },
  Task_62233_Name = {
    Text = "Despierta 6 al obtener a Jenkin"
  },
  Task_62233_UnlockCondDesc = {
    Text = "Actividad @despertador jenkin paquete de iluminación 2"
  },
  Task_62234_Desc = {
    Text = "Obtén hameln cuando iluminas 2"
  },
  Task_62234_Name = {
    Text = "Obtén hameln cuando iluminas 2"
  },
  Task_62234_UnlockCondDesc = {
    Text = "Actividad @despertador Hameln Paquete de Iluminación 1"
  },
  Task_62235_Desc = {
    Text = "Obtener Wanda cuando iluminar 2"
  },
  Task_62235_Name = {
    Text = "Obtener Wanda cuando iluminar 2"
  },
  Task_62235_UnlockCondDesc = {
    Text = "Actividad @despertador Wanda Paquete de Iluminación 1"
  },
  Task_62236_Desc = {
    Text = "Obtener Nymphaea cuando iluminar 6"
  },
  Task_62236_Name = {
    Text = "Obtener Nymphaea cuando iluminar 6"
  },
  Task_62236_UnlockCondDesc = {
    Text = "Actividad @despertador Nymphaea Paquete de Iluminación 2"
  },
  Task_62237_Desc = {
    Text = "Obtener Horla cuando iluminar 2"
  },
  Task_62237_Name = {
    Text = "Obtener Horla cuando iluminar 2"
  },
  Task_62237_UnlockCondDesc = {
    Text = "Actividad @despertador Horla Paquete de Iluminación 1"
  },
  Task_62238_Desc = {
    Text = "Obtener Wanda cuando iluminar 6"
  },
  Task_62238_Name = {
    Text = "Obtener Wanda cuando iluminar 6"
  },
  Task_62238_UnlockCondDesc = {
    Text = "Actividad @despertador Wanda Paquete de Iluminación 2"
  },
  Task_62239_Desc = {
    Text = "Obtén casiah cuando iluminas 2"
  },
  Task_62239_Name = {
    Text = "Obtén casiah cuando iluminas 2"
  },
  Task_62239_UnlockCondDesc = {
    Text = "Evento @Despertador Casiah Paquete de Iluminación 1Evento"
  },
  Task_62240_Desc = {
    Text = "Obtener Faros cuando iluminar 2"
  },
  Task_62240_Name = {
    Text = "Obtener Faros cuando iluminar 2"
  },
  Task_62240_UnlockCondDesc = {
    Text = "Actividad @despertador Faros Paquete de Iluminación 1"
  },
  Task_62241_Desc = {
    Text = "Obtén hameln cuando iluminas 6"
  },
  Task_62241_Name = {
    Text = "Obtén hameln cuando iluminas 6"
  },
  Task_62241_UnlockCondDesc = {
    Text = "Actividad @despertador Hameln Paquete de Iluminación 2"
  },
  Task_62242_Desc = {
    Text = "Obtener Tintura cuando iluminar 6"
  },
  Task_62242_Name = {
    Text = "Obtener Tintura cuando iluminar 6"
  },
  Task_62242_UnlockCondDesc = {
    Text = "Actividad @despertador Tintura Paquete de Iluminación 2"
  },
  Task_62243_Desc = {
    Text = "Obtener Goliat cuando iluminar 6"
  },
  Task_62243_Name = {
    Text = "Obtener Goliat cuando iluminar 6"
  },
  Task_62243_UnlockCondDesc = {
    Text = "Actividad @despertador Goliat Paquete de Iluminación 2"
  },
  Task_62244_Desc = {
    Text = "Obtener Tintura cuando iluminar 2"
  },
  Task_62244_Name = {
    Text = "Obtener Tintura cuando iluminar 2"
  },
  Task_62244_UnlockCondDesc = {
    Text = "Actividad @despertador Tintura Paquete de Iluminación 1"
  },
  Task_62245_Desc = {
    Text = "Despierta 6 al obtener a Leigh"
  },
  Task_62245_Name = {
    Text = "Despierta 6 al obtener a Leigh"
  },
  Task_62245_UnlockCondDesc = {
    Text = "Actividad @despertador leigh paquete de iluminación 2"
  },
  Task_62246_Desc = {
    Text = "Despierta 6 al obtener a Tulu"
  },
  Task_62246_Name = {
    Text = "Despierta 6 al obtener a Tulu"
  },
  Task_62246_UnlockCondDesc = {
    Text = "Actividad @despertador Tulu Paquete de Iluminación 2"
  },
  Task_62247_Desc = {
    Text = "Obtener Uvhash cuando iluminar 2"
  },
  Task_62247_Name = {
    Text = "Obtener Uvhash cuando iluminar 2"
  },
  Task_62247_UnlockCondDesc = {
    Text = "Actividad @despertador Uvhash Paquete de Iluminación 1"
  },
  Task_62248_Desc = {
    Text = "Despierta 2 al obtener a Tulu"
  },
  Task_62248_Name = {
    Text = "Despierta 2 al obtener a Tulu"
  },
  Task_62248_UnlockCondDesc = {
    Text = "Actividad @despertador Tulu Paquete de Iluminación 1"
  },
  Task_62249_Desc = {
    Text = "Despierta 6 al obtener a Lily"
  },
  Task_62249_Name = {
    Text = "Despierta 6 al obtener a Lily"
  },
  Task_62249_UnlockCondDesc = {
    Text = "Actividad @despertador Lily Paquete de Iluminación 2"
  },
  Task_62250_Desc = {
    Text = "Despierta 2 al obtener a Desmayo"
  },
  Task_62250_Name = {
    Text = "Despierta 2 al obtener a Desmayo"
  },
  Task_62250_UnlockCondDesc = {
    Text = "Actividad @despertador desmayo paquete de iluminación 1"
  },
  Task_62251_Desc = {
    Text = "Despierta 6 al obtener a Narciso"
  },
  Task_62251_Name = {
    Text = "Despierta 6 al obtener a Narciso"
  },
  Task_62251_UnlockCondDesc = {
    Text = "Actividad @despertador narciso paquete de iluminación 2"
  },
  Task_62252_Desc = {
    Text = "Despierta 6 al obtener a Agrippa"
  },
  Task_62252_Name = {
    Text = "Despierta 6 al obtener a Agrippa"
  },
  Task_62252_UnlockCondDesc = {
    Text = "Actividad @despertador agrippa paquete de iluminación 2"
  },
  Task_62253_Desc = {
    Text = "Obtener Pandia cuando iluminar 2"
  },
  Task_62253_Name = {
    Text = "Obtener Pandia cuando iluminar 2"
  },
  Task_62253_UnlockCondDesc = {
    Text = "Actividad @despertador Pandia Paquete de Iluminación 1"
  },
  Task_62254_Desc = {
    Text = "Despierta 2 al obtener a Narciso"
  },
  Task_62254_Name = {
    Text = "Despierta 2 al obtener a Narciso"
  },
  Task_62254_UnlockCondDesc = {
    Text = "Actividad @despertador narciso paquete de iluminación 1"
  },
  Task_62255_Desc = {
    Text = "Despierta 2 al obtener a Sorel"
  },
  Task_62255_Name = {
    Text = "Despierta 2 al obtener a Sorel"
  },
  Task_62255_UnlockCondDesc = {
    Text = "Actividad @despertador Sorel Paquete de Iluminación 1"
  },
  Task_62256_Desc = {
    Text = "Obtener Pandia cuando iluminar 6"
  },
  Task_62256_Name = {
    Text = "Obtener Pandia cuando iluminar 6"
  },
  Task_62256_UnlockCondDesc = {
    Text = "Actividad @despertador Pandia Paquete de Iluminación 2"
  },
  Task_62257_Desc = {
    Text = "Al obtener \"24\", ilumina 6"
  },
  Task_62257_Name = {
    Text = "Al obtener \"24\", ilumina 6"
  },
  Task_62257_UnlockCondDesc = {
    Text = "Evento @Despertador \"24\" Paquete de Iluminación 2Evento"
  },
  Task_62258_Desc = {
    Text = "Despierta 2 al obtener a Liz"
  },
  Task_62258_Name = {
    Text = "Despierta 2 al obtener a Liz"
  },
  Task_62258_UnlockCondDesc = {
    Text = "Actividad @despertador Liz Paquete de Iluminación 1"
  },
  Task_62259_Desc = {
    Text = "Al obtener \"24\", ilumina 2"
  },
  Task_62259_Name = {
    Text = "Al obtener \"24\", ilumina 2"
  },
  Task_62259_UnlockCondDesc = {
    Text = "Evento @Despertador \"24\" Paquete de Iluminación 1Evento"
  },
  Task_62260_Desc = {
    Text = "Despierta 6 al obtener a Liz"
  },
  Task_62260_Name = {
    Text = "Despierta 6 al obtener a Liz"
  },
  Task_62260_UnlockCondDesc = {
    Text = "Actividad @despertador Liz Paquete de Iluminación 2"
  },
  Task_62261_Desc = {
    Text = "Obtener Helot cuando iluminar 2"
  },
  Task_62261_Name = {
    Text = "Obtener Helot cuando iluminar 2"
  },
  Task_62261_UnlockCondDesc = {
    Text = "Actividad @despertador Helot Paquete de Iluminación 1"
  },
  Task_62262_Desc = {
    Text = "Despierta 2 al obtener a Salvador"
  },
  Task_62262_Name = {
    Text = "Despierta 2 al obtener a Salvador"
  },
  Task_62262_UnlockCondDesc = {
    Text = "Actividad @despertador salvador paquete de iluminación 1"
  },
  Task_62263_Desc = {
    Text = "Obtener Helot cuando iluminar 6"
  },
  Task_62263_Name = {
    Text = "Obtener Helot cuando iluminar 6"
  },
  Task_62263_UnlockCondDesc = {
    Text = "Actividad @despertador Helot Paquete de Iluminación 2"
  },
  Task_62264_Desc = {
    Text = "Despierta 6 al obtener a Salvador"
  },
  Task_62264_Name = {
    Text = "Despierta 6 al obtener a Salvador"
  },
  Task_62264_UnlockCondDesc = {
    Text = "Actividad @despertador salvador paquete de iluminación 2"
  },
  Task_62265_Desc = {
    Text = "Obtener Nymphaea cuando iluminar 2"
  },
  Task_62265_Name = {
    Text = "Obtener Nymphaea cuando iluminar 2"
  },
  Task_62265_UnlockCondDesc = {
    Text = "Actividad @despertador Nymphaea Paquete de Iluminación 1"
  },
  Task_62266_Desc = {
    Text = "Obtener Murphy cuando iluminar 2"
  },
  Task_62266_Name = {
    Text = "Obtener Murphy cuando iluminar 2"
  },
  Task_62266_UnlockCondDesc = {
    Text = "Actividad @despertador Murphy Paquete de Iluminación 1"
  },
  Task_62267_Desc = {
    Text = "Despierta 2 al obtener a Ryker"
  },
  Task_62267_Name = {
    Text = "Despierta 2 al obtener a Ryker"
  },
  Task_62267_UnlockCondDesc = {
    Text = "Actividad @despertador Ryker Paquete de Iluminación 1"
  },
  Task_62268_Desc = {
    Text = "Obtener Tawil cuando iluminar 6"
  },
  Task_62268_Name = {
    Text = "Obtener Tawil cuando iluminar 6"
  },
  Task_62268_UnlockCondDesc = {
    Text = "Actividad @despertador Tawil Paquete de Iluminación 2"
  },
  Task_62269_Desc = {
    Text = "Obtener Faros cuando iluminar 6"
  },
  Task_62269_Name = {
    Text = "Obtener Faros cuando iluminar 6"
  },
  Task_62269_UnlockCondDesc = {
    Text = "Actividad @despertador Faros Paquete de Iluminación 2"
  },
  Task_62270_Desc = {
    Text = "Obtener Tawil cuando iluminar 2"
  },
  Task_62270_Name = {
    Text = "Obtener Tawil cuando iluminar 2"
  },
  Task_62270_UnlockCondDesc = {
    Text = "Actividad @despertador Tawil Paquete de Iluminación 1"
  },
  Task_62271_Desc = {
    Text = "Despierta 6 al obtener a Desmayo"
  },
  Task_62271_Name = {
    Text = "Despierta 6 al obtener a Desmayo"
  },
  Task_62271_UnlockCondDesc = {
    Text = "Actividad @despertador desmayo paquete de iluminación 2"
  },
  Task_62272_Desc = {
    Text = "Despierta 6 al obtener a Sorel"
  },
  Task_62272_Name = {
    Text = "Despierta 6 al obtener a Sorel"
  },
  Task_62272_UnlockCondDesc = {
    Text = "Actividad @despertador Sorel Paquete de Iluminación 2"
  },
  Task_62273_Desc = {
    Text = "Obtener Sanga cuando iluminar 2"
  },
  Task_62273_Name = {
    Text = "Obtener Sanga cuando iluminar 2"
  },
  Task_62273_UnlockCondDesc = {
    Text = "Actividad @despertador Sanga Paquete de Iluminación 1"
  },
  Task_62274_Desc = {
    Text = "Obtener Goliat cuando iluminar 2"
  },
  Task_62274_Name = {
    Text = "Obtener Goliat cuando iluminar 2"
  },
  Task_62274_UnlockCondDesc = {
    Text = "Actividad @despertador Goliat Paquete de Iluminación 1"
  },
  Task_62275_Desc = {
    Text = "Obtener Miria cuando iluminar 2"
  },
  Task_62275_Name = {
    Text = "Obtener Miria cuando iluminar 2"
  },
  Task_62275_UnlockCondDesc = {
    Text = "Actividad @despertador Miria Paquete de Iluminación 1"
  },
  Task_62276_Desc = {
    Text = "Obtener Bígaro cuando iluminar 6"
  },
  Task_62276_Name = {
    Text = "Obtener Bígaro cuando iluminar 6"
  },
  Task_62276_UnlockCondDesc = {
    Text = "Actividad @despertador Bígaro Paquete de Iluminación 2"
  },
  Task_62277_Desc = {
    Text = "Obtén caecus cuando iluminas 2"
  },
  Task_62277_Name = {
    Text = "Obtén caecus cuando iluminas 2"
  },
  Task_62277_UnlockCondDesc = {
    Text = "Evento @Despertador Caecus Paquete de Iluminación 1Evento"
  },
  Task_62278_Desc = {
    Text = "Obtener Miria cuando iluminar 6"
  },
  Task_62278_Name = {
    Text = "Obtener Miria cuando iluminar 6"
  },
  Task_62278_UnlockCondDesc = {
    Text = "Actividad @despertador Miria Paquete de Iluminación 2"
  },
  Task_62279_Desc = {
    Text = "Obtener Bígaro cuando iluminar 2"
  },
  Task_62279_Name = {
    Text = "Obtener Bígaro cuando iluminar 2"
  },
  Task_62279_UnlockCondDesc = {
    Text = "Actividad @despertador Bígaro Paquete de Iluminación 1"
  },
  Task_62280_Desc = {
    Text = "Obtén caecus cuando iluminas 6"
  },
  Task_62280_Name = {
    Text = "Obtén caecus cuando iluminas 6"
  },
  Task_62280_UnlockCondDesc = {
    Text = "Evento @Despertador Caecus Paquete de Iluminación 2Evento"
  },
  Task_62281_Desc = {
    Text = "Despierta 2 al obtener a Nautila"
  },
  Task_62281_Name = {
    Text = "Despierta 2 al obtener a Nautila"
  },
  Task_62281_UnlockCondDesc = {
    Text = "Actividad @despertador nautila paquete de iluminación 1"
  },
  Task_62282_Desc = {
    Text = "Despierta 2 al obtener a Leigh"
  },
  Task_62282_Name = {
    Text = "Despierta 2 al obtener a Leigh"
  },
  Task_62282_UnlockCondDesc = {
    Text = "Actividad @despertador leigh paquete de iluminación 1"
  },
  Task_62283_Desc = {
    Text = "Obtener Celeste cuando iluminar 2"
  },
  Task_62283_Name = {
    Text = "Obtener Celeste cuando iluminar 2"
  },
  Task_62283_UnlockCondDesc = {
    Text = "Actividad @despertador Celeste Paquete de Iluminación 1"
  },
  Task_62284_Desc = {
    Text = "Obtener Karen cuando iluminar 2"
  },
  Task_62284_Name = {
    Text = "Obtener Karen cuando iluminar 2"
  },
  Task_62284_UnlockCondDesc = {
    Text = "Actividad @despertador Karen Paquete de Iluminación 1"
  },
  Task_62285_Desc = {
    Text = "Despierta 6 al obtener a Sanga"
  },
  Task_62285_Name = {
    Text = "Despierta 6 al obtener a Sanga"
  },
  Task_62285_UnlockCondDesc = {
    Text = "Actividad @despertador Sanga Paquete de Iluminación 2"
  },
  Task_62286_Desc = {
    Text = "Obtener Celeste cuando iluminar 6"
  },
  Task_62286_Name = {
    Text = "Obtener Celeste cuando iluminar 6"
  },
  Task_62286_UnlockCondDesc = {
    Text = "Actividad @despertador Celeste Paquete de Iluminación 2"
  },
  Task_62287_Desc = {
    Text = "Obtener Karen cuando iluminar 6"
  },
  Task_62287_Name = {
    Text = "Obtener Karen cuando iluminar 6"
  },
  Task_62287_UnlockCondDesc = {
    Text = "Actividad @despertador Karen Paquete de Iluminación 2"
  },
  Task_62288_Desc = {
    Text = "Despierta 6 al obtener a Nautila"
  },
  Task_62288_Name = {
    Text = "Despierta 6 al obtener a Nautila"
  },
  Task_62288_UnlockCondDesc = {
    Text = "Actividad @despertador nautila paquete de iluminación 2"
  },
  Task_62289_Desc = {
    Text = "Obtener Murphy cuando iluminar 6"
  },
  Task_62289_Name = {
    Text = "Obtener Murphy cuando iluminar 6"
  },
  Task_62289_UnlockCondDesc = {
    Text = "Actividad @despertador Murphy Paquete de Iluminación 2"
  },
  Task_62290_Desc = {
    Text = "Obtener Horla cuando iluminar 6"
  },
  Task_62290_Name = {
    Text = "Obtener Horla cuando iluminar 6"
  },
  Task_62290_UnlockCondDesc = {
    Text = "Actividad @despertador Horla Paquete de Iluminación 2"
  },
  Task_62291_Desc = {
    Text = "Obtener Thais cuando iluminar 2"
  },
  Task_62291_Name = {
    Text = "Obtener Thais cuando iluminar 2"
  },
  Task_62291_UnlockCondDesc = {
    Text = "Actividad @despertador Thais Paquete de Iluminación 1"
  },
  Task_62292_Desc = {
    Text = "Despierta 6 al obtener a Alva"
  },
  Task_62292_Name = {
    Text = "Despierta 6 al obtener a Alva"
  },
  Task_62292_UnlockCondDesc = {
    Text = "Actividad @despertador Alva Paquete de Iluminación 2"
  },
  Task_62293_Desc = {
    Text = "Despierta 2 al obtener a Agrippa"
  },
  Task_62293_Name = {
    Text = "Despierta 2 al obtener a Agrippa"
  },
  Task_62293_UnlockCondDesc = {
    Text = "Actividad @despertador agrippa paquete de iluminación 1"
  },
  Task_62294_Desc = {
    Text = "Despierta 2 al obtener a Lily"
  },
  Task_62294_Name = {
    Text = "Despierta 2 al obtener a Lily"
  },
  Task_62294_UnlockCondDesc = {
    Text = "Actividad @despertador Lily Paquete de Iluminación 1"
  },
  Task_62295_Desc = {
    Text = "Obtener Thais cuando iluminar 6"
  },
  Task_62295_Name = {
    Text = "Obtener Thais cuando iluminar 6"
  },
  Task_62295_UnlockCondDesc = {
    Text = "Actividad @despertador Thais Paquete de Iluminación 2"
  },
  Task_62296_Desc = {
    Text = "Despierta 2 al obtener a Alva"
  },
  Task_62296_Name = {
    Text = "Despierta 2 al obtener a Alva"
  },
  Task_62296_UnlockCondDesc = {
    Text = "Actividad @despertador Alva Paquete de Iluminación 1"
  },
  Task_62297_Desc = {
    Text = "Obtener Uvhash cuando iluminar 6"
  },
  Task_62297_Name = {
    Text = "Obtener Uvhash cuando iluminar 6"
  },
  Task_62297_UnlockCondDesc = {
    Text = "Actividad @despertador Uvhash Paquete de Iluminación 2"
  },
  Task_62298_Desc = {
    Text = "Obtener origen Helot cuando iluminar 2"
  },
  Task_62298_Name = {
    Text = "Obtener origen Helot cuando iluminar 2"
  },
  Task_62298_UnlockCondDesc = {
    Text = "Actividad @despertador Génesis Helot Paquete de Iluminación 1"
  },
  Task_62299_Desc = {
    Text = "Obtener origen Helot cuando iluminar 6"
  },
  Task_62299_Name = {
    Text = "Obtener origen Helot cuando iluminar 6"
  },
  Task_62299_UnlockCondDesc = {
    Text = "Actividad @despertador Génesis Helot Paquete de Iluminación 2"
  },
  Task_62300_Desc = {
    Text = "Obtén casiah cuando iluminas 6"
  },
  Task_62300_Name = {
    Text = "Obtén casiah cuando iluminas 6"
  },
  Task_62300_UnlockCondDesc = {
    Text = "Actividad @despertador Casiah Paquete de Iluminación 2"
  },
  Task_62320_Desc = {
    Text = "Completar el registro de la tarea especial \"El regreso de Elworth\" dificultad difícil"
  },
  Task_62320_Name = {
    Text = "Vida, emergiendo de la montaña · Difícil"
  },
  Task_62321_Desc = {
    Text = "Completar el evento de investigación \"Sinfonía final\" dificultad difícil"
  },
  Task_62321_Name = {
    Text = "Batalla, en nombre del recuerdo·Difícil"
  },
  Task_62322_Desc = {
    Text = "Completa el evento de investigación\"@1@2\""
  },
  Task_62322_Desc2 = {
    Text = "Completar el evento de investigación \"Sinfonía final\""
  },
  Task_62322_Name2 = {
    Text = "Batalla, en nombre del recuerdo"
  },
  Task_62323_Desc = {
    Text = "Resonancia 3 veces en el evento de investigación \"@1@2\""
  },
  Task_62323_Desc2 = {
    Text = "En el evento de investigación \"Sinfonía Final\" resuena 3 veces"
  },
  Task_62323_Name2 = {Text = "Eco tenaz"},
  Task_62324_Desc = {
    Text = "Completa \"¡Feliz Caza!\" en el Registro de Despliegue"
  },
  Task_62324_Name = {
    Text = "Broma del destino"
  },
  Task_62325_Desc = {
    Text = "Resonancia 9 veces en el evento de investigación \"@1@2\""
  },
  Task_62325_Desc2 = {
    Text = "En el evento de investigación \"Sinfonía Final\" resuena 9 veces"
  },
  Task_62325_Name2 = {
    Text = "Eco tenaz III"
  },
  Task_62326_Desc = {
    Text = "Encuentra 10 puntos de precipitación en el Capítulo 8 de la historia principal\"@1@2\""
  },
  Task_62326_Desc2 = {
    Text = "Encontrar 10 puntos de extracción del capítulo 8 de la línea principal \"sinfonía final\""
  },
  Task_62326_Name2 = {
    Text = "Susurros ocultos VIII"
  },
  Task_62327_Desc = {
    Text = "Completar el registro de la tarea especial \"El regreso de Elworth\""
  },
  Task_62327_Name = {
    Text = "Vida, emergiendo de la montaña"
  },
  Task_62328_Desc = {
    Text = "Completa \"¡Feliz Caza!\" en dificultad difícil en el Registro de Despliegue"
  },
  Task_62328_Name = {
    Text = "Broma del destino: Difícil"
  },
  Task_62329_Desc = {
    Text = "Completa el registro de la tarea especial \"Morada de la Rosa\""
  },
  Task_62329_Name = {
    Text = "Aroma de flores y poesía"
  },
  Task_62330_Desc = {
    Text = "Resonancia 6 veces en el evento de investigación \"@1@2\""
  },
  Task_62330_Desc2 = {
    Text = "En el evento de investigación \"Sinfonía Final\" resuena 6 veces"
  },
  Task_62330_Name2 = {
    Text = "Eco tenaz II"
  },
  Task_62331_Desc = {
    Text = "Resonancia 13 veces en el evento de investigación \"@1@2\""
  },
  Task_62331_Desc2 = {
    Text = "En el evento de investigación \"Sinfonía Final\" resuena 13 veces"
  },
  Task_62331_Name2 = {
    Text = "Eco tenaz IV"
  },
  Task_62332_Desc = {
    Text = "Completa el registro de la tarea especial \"Morada de la Rosa\" en dificultad difícil"
  },
  Task_62332_Name = {
    Text = "Aroma de flores y poesía·Difícil"
  },
  Task_62346_Desc = {
    Text = "Derrota a la \"Lógica del Olvido Completo\" sin la ayuda de Ramona"
  },
  Task_62346_Name = {
    Text = "Majestad solitaria"
  },
  Task_62371_Desc = {
    Text = "Con la asistencia de Ramona, derrota \"El Olvidado Comienzo\""
  },
  Task_62371_Name = {
    Text = "Toma mi mano, Guardián del Secreto"
  },
  Task_65510_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_65511_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_65512_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_65513_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_65514_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_65515_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_65516_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_65517_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_65518_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_65519_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_65722_Desc = {
    Text = "Usa un Despertador del Reino de la Carne para ganar 1 vez en \"Codificación de Memoria\""
  },
  Task_65723_Desc = {
    Text = "Completa \"Espejo\" en cualquier dificultad"
  },
  Task_65724_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 1 vez en \"Codificación de Memoria\""
  },
  Task_65725_Desc = {
    Text = "Codificación de Memoria·Superación"
  },
  Task_65726_Desc = {
    Text = "Codificación de Memoria·Dominio"
  },
  Task_65727_Desc = {
    Text = "Superar \"Cuerpo amigdalar\" en dificultad locura"
  },
  Task_65728_Desc = {
    Text = "Completar \"Curva del olvido\" en dificultad locura"
  },
  Task_65729_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 1 vez en \"Codificación de Memoria\""
  },
  Task_65730_Desc = {
    Text = "Pasar cualquier dificultad de \"Amígdala\""
  },
  Task_65731_Desc = {
    Text = "Pasar cualquier dificultad de \"Amígdala\""
  },
  Task_65732_Desc = {
    Text = "Completa \"Espejo\" en cualquier dificultad"
  },
  Task_65733_Desc = {
    Text = "Completa \"Curva del Olvido\" en cualquier dificultad"
  },
  Task_65734_Desc = {
    Text = "Pasar cualquier dificultad de \"Cerebro Reptil\""
  },
  Task_65735_Desc = {
    Text = "Completar todas las misiones de \"Codificación de Memorias\""
  },
  Task_65736_Desc = {
    Text = "Completa \"Curva del Olvido\" en cualquier dificultad"
  },
  Task_65737_Desc = {
    Text = "Pasar cualquier dificultad de \"Memoria Inconsciente\""
  },
  Task_65738_Desc = {
    Text = "Completar \"Espejo\" en dificultad locura"
  },
  Task_65739_Desc = {
    Text = "Codificación de Memoria·Locura"
  },
  Task_65740_Desc = {
    Text = "Pasar cualquier dificultad de \"Memoria Inconsciente\""
  },
  Task_65741_Desc = {
    Text = "Completa Registro de Despacho \"Fisión Tranquila\""
  },
  Task_65742_Desc = {
    Text = "Superar \"Recuerdo inconsciente\" en dificultad locura"
  },
  Task_65743_Desc = {
    Text = "Pasar cualquier dificultad de \"Cerebro Reptil\""
  },
  Task_65744_Desc = {
    Text = "Superar \"Cerebro reptiliano\" en dificultad locura"
  },
  Task_65745_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 1 vez en \"Codificación de Memoria\""
  },
  Task_66015_Desc = {
    Text = "Tawil tiene un índice de afinidad de 10"
  },
  Task_66213_Desc = {
    Text = "El nacimiento del reino de dios · locura"
  },
  Task_66214_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 1 vez en \"El nacimiento del reino de dios\""
  },
  Task_66215_Desc = {
    Text = "Completa \"Testigo\" en cualquier dificultad"
  },
  Task_66216_Desc = {
    Text = "Completar \"sacudida\" en dificultad locura"
  },
  Task_66217_Desc = {
    Text = "Completar \"Llegada\" en cualquier dificultad"
  },
  Task_66218_Desc = {
    Text = "Superar \"Fe inquebrantable\" en dificultad locura"
  },
  Task_66219_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 1 vez en \"Nacimiento del Reino de Dios\""
  },
  Task_66220_Desc = {
    Text = "Pasar cualquier dificultad de \"Fe\""
  },
  Task_66221_Desc = {
    Text = "Completa \"Testigo\" en cualquier dificultad"
  },
  Task_66224_Desc = {
    Text = "Completa \"Cuestionar\" en cualquier dificultad"
  },
  Task_66227_Desc = {
    Text = "Completar el paisaje onírico \"Profanación\""
  },
  Task_66228_Desc = {
    Text = "Completar todas las misiones de \"El nacimiento del reino de dios·finalización\""
  },
  Task_66229_Desc = {
    Text = "Superar \"Testigo\" en dificultad locura"
  },
  Task_66230_Desc = {
    Text = "Usa un despertador del Dominio del Mar Profundo para ganar 1 vez en «El nacimiento del Reino de Dios»"
  },
  Task_66231_Desc = {
    Text = "Completar \"Llegada\" en dificultad locura"
  },
  Task_66232_Desc = {
    Text = "El nacimiento del reino de dios · ámbito"
  },
  Task_66233_Desc = {
    Text = "Completar \"sacudida\" en cualquier dificultad"
  },
  Task_66235_Desc = {
    Text = "Completar \"Cuestionamiento\" en dificultad locura"
  },
  Task_66236_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 1 vez en \"Nacimiento del Reino de Dios\""
  },
  Task_66237_Desc = {
    Text = "Completar \"Llegada\" en cualquier dificultad"
  },
  Task_66238_Desc = {
    Text = "Completar \"sacudida\" en cualquier dificultad"
  },
  Task_66240_Desc = {
    Text = "El nacimiento del reino de dios · finalización"
  },
  Task_66241_Desc = {
    Text = "Pasar cualquier dificultad de \"Fe\""
  },
  Task_66242_Desc = {
    Text = "Completa \"Cuestionar\" en cualquier dificultad"
  },
  Task_66243_Desc = {
    Text = "Respuesta del Abismo"
  },
  Task_66335_Desc = {
    Text = "Escapar de la persecución del comité"
  },
  Task_66335_Name = {Text = "Objetivo"},
  Task_66336_Desc = {
    Text = "Evita que el Hombre-perro informe"
  },
  Task_66336_Name = {Text = "Objetivo"},
  Task_66337_Desc = {
    Text = "Ruptura del bloqueo del comité"
  },
  Task_66337_Name = {Text = "Objetivo"},
  Task_66338_Desc = {
    Text = "Derrota a Thais"
  },
  Task_66338_Name = {Text = "Objetivo"},
  Task_66339_Desc = {
    Text = "Derrotar a N"
  },
  Task_66339_Name = {Text = "Objetivo"},
  Task_66340_Desc = {
    Text = "Bloquea la invasión del comité"
  },
  Task_66340_Name = {Text = "Objetivo"},
  Task_66341_Desc = {
    Text = "Destruye la estatua gemela"
  },
  Task_66341_Name = {Text = "Objetivo"},
  Task_66342_Desc = {
    Text = "Resistir a Hameln"
  },
  Task_66342_Name = {Text = "Objetivo"},
  Task_66343_Desc = {
    Text = "Encontrar a Tawil"
  },
  Task_66343_Name = {Text = "Objetivo"},
  Task_66344_Desc = {
    Text = "Detén a Juliette"
  },
  Task_66344_Name = {Text = "Objetivo"},
  Task_66422_Name = {
    Text = "Derrota al BOSS 1 N veces"
  },
  Task_66423_Name = {
    Text = "Derrota al BOSS 2 N veces"
  },
  Task_66424_Name = {
    Text = "Derrota al BOSS 3 N veces"
  },
  Task_66425_Name = {
    Text = "Derrota al BOSS 4 N veces"
  },
  Task_66426_Name = {
    Text = "Derrota al BOSS 5 N veces"
  },
  Task_66428_Name = {
    Text = "Matar a todos los BOSS"
  },
  Task_66580_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_66580_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_66581_Desc = {
    Text = "Completa llevando al menos 8 creaciones"
  },
  Task_66581_Name = {
    Text = "Tesoros Secretos"
  },
  Task_66582_Desc = {
    Text = "Gana la Batalla Final en 25 turnos o menos"
  },
  Task_66582_Name = {
    Text = "Rápido y decisivo"
  },
  Task_66583_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_66583_Name = {
    Text = "Elegante y preciso"
  },
  Task_66584_Desc = {
    Text = "Completa llevando al menos 8 creaciones"
  },
  Task_66584_Name = {
    Text = "Tesoros Secretos"
  },
  Task_66585_Desc = {
    Text = "En la batalla final, causa al menos 200000 puntos de daño en un turno"
  },
  Task_66585_Name = {
    Text = "Golpe total"
  },
  Task_66724_Desc = {
    Text = "Completar \"partida\" en dificultad locura"
  },
  Task_66725_Desc = {
    Text = "Superar \"La puerta de los múltiples mundos\" en dificultad locura"
  },
  Task_66726_Desc = {
    Text = "Superar \"La puerta del conocimiento y la acción\" en dificultad locura"
  },
  Task_66727_Desc = {
    Text = "Superar \"La puerta del extremo\" en cualquier dificultad"
  },
  Task_66728_Desc = {
    Text = "Superar \"La puerta de los dilemas\" en dificultad locura"
  },
  Task_66729_Desc = {
    Text = "Superar \"La puerta de la unificación\" en cualquier dificultad"
  },
  Task_66730_Desc = {
    Text = "Completar \"partida\" en cualquier dificultad"
  },
  Task_66731_Desc = {
    Text = "Superar \"La puerta de los dilemas\" en cualquier dificultad"
  },
  Task_66732_Desc = {
    Text = "Completar \"Dentro de la puerta\" en dificultad locura"
  },
  Task_66733_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 1 vez en \"Prueba final\""
  },
  Task_66734_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 2 veces en \"Prueba final\""
  },
  Task_66735_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 2 veces en \"Prueba final\""
  },
  Task_66736_Desc = {
    Text = "Usa un despertador del reino ultra para ganar una vez en \"Prueba final\""
  },
  Task_66737_Desc = {
    Text = "Superar \"La puerta de los dilemas\" en cualquier dificultad"
  },
  Task_66738_Desc = {
    Text = "Superar \"La puerta del conocimiento y la acción\" en cualquier dificultad"
  },
  Task_66739_Desc = {
    Text = "Prueba final·locura"
  },
  Task_66740_Desc = {
    Text = "Superar \"La puerta del conocimiento y la acción\" en cualquier dificultad"
  },
  Task_66741_Desc = {
    Text = "Superar \"La puerta de los múltiples mundos\" en cualquier dificultad"
  },
  Task_66742_Desc = {
    Text = "Superar \"La puerta del extremo\" en cualquier dificultad"
  },
  Task_66743_Desc = {
    Text = "Completar \"Dentro de la puerta\" en cualquier dificultad"
  },
  Task_66744_Desc = {
    Text = "Prueba final·superación"
  },
  Task_66745_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 2 veces en \"Prueba final\""
  },
  Task_66746_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar una vez en \"Prueba final\""
  },
  Task_66747_Desc = {
    Text = "Superar \"La puerta de la razón\" en dificultad locura"
  },
  Task_66748_Desc = {
    Text = "Superar \"La puerta de la unificación\" en dificultad locura"
  },
  Task_66749_Desc = {
    Text = "Completar \"partida\" en cualquier dificultad"
  },
  Task_66750_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 2 veces en \"Prueba final\""
  },
  Task_66751_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 1 vez en \"Prueba final\""
  },
  Task_66752_Desc = {
    Text = "Completar \"Dentro de la puerta\" en cualquier dificultad"
  },
  Task_66753_Desc = {
    Text = "Superar \"La puerta de la naturaleza\" en cualquier dificultad"
  },
  Task_66754_Desc = {
    Text = "Superar \"La puerta de la naturaleza\" en dificultad locura"
  },
  Task_66755_Desc = {
    Text = "Superar \"La puerta del extremo\" en dificultad locura"
  },
  Task_66756_Desc = {
    Text = "Prueba final·reino"
  },
  Task_66757_Desc = {
    Text = "Completar todas las tareas de \"prueba final·superación\""
  },
  Task_66758_Desc = {
    Text = "Superar \"La puerta de la razón\" en cualquier dificultad"
  },
  Task_66759_Desc = {
    Text = "Superar \"La puerta de la naturaleza\" en cualquier dificultad"
  },
  Task_66760_Desc = {
    Text = "Superar \"La puerta de los múltiples mundos\" en cualquier dificultad"
  },
  Task_66761_Desc = {
    Text = "Superar \"La puerta de la razón\" en cualquier dificultad"
  },
  Task_66762_Desc = {
    Text = "Superar \"La puerta de la unificación\" en cualquier dificultad"
  },
  Task_67066_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_67067_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_67068_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_67069_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_67070_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_67071_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_67072_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_67073_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_67075_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_67076_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_67113_Desc = {
    Text = "Encuentra 2 puntos de precipitación en el Epílogo de la historia principal\"@1@2\""
  },
  Task_67113_Desc2 = {
    Text = "Encuentra 2 puntos de precipitación en el Epílogo de la historia principal \"Fin del largo sueño\""
  },
  Task_67113_Name2 = {
    Text = "Susurro oculto IX"
  },
  Task_67114_Desc = {
    Text = "Completar el evento de investigación \"Cuando los sueños largos acaban\" dificultad difícil"
  },
  Task_67114_Name = {
    Text = "Vigilar, hasta la muerte · Difícil"
  },
  Task_67115_Desc = {
    Text = "Completa el evento de investigación\"@1@2\""
  },
  Task_67115_Desc2 = {
    Text = "Completar el evento de investigación \"Cuando los sueños largos acaban\""
  },
  Task_67115_Name2 = {
    Text = "Vigilar, hasta la muerte"
  },
  Task_67116_Desc = {
    Text = "Resonancia 3 veces en el evento de investigación \"@1@2\""
  },
  Task_67116_Desc2 = {
    Text = "En la investigación del evento\"cuando se acaba el sueño\"se resonó 3 veces"
  },
  Task_67116_Name2 = {
    Text = "Eco del infinito"
  },
  Task_67125_Name = {
    Text = "Derrota al BOSS 6 N veces"
  },
  Task_67126_Name = {
    Text = "Derrota al BOSS 7 N veces"
  },
  Task_67408_Desc = {
    Text = "Bloquea Tohwabo, cierra la puerta"
  },
  Task_67408_Name = {Text = "Objetivo"},
  Task_67409_Desc = {
    Text = "Encontrar al topo de Mitag"
  },
  Task_67409_Name = {Text = "Objetivo"},
  Task_67410_Desc = {
    Text = "Bloquea Tohwabo"
  },
  Task_67410_Name = {Text = "Objetivo"},
  Task_67411_Desc = {
    Text = "Despedida de los despertadores"
  },
  Task_67411_Name = {Text = "Objetivo"},
  Task_67827_Desc = {
    Text = "Ríndete... rinde ante esta eterna verdad del caos"
  },
  Task_67827_Name = {
    Text = "Ríndete... rinde ante esta eterna verdad del caos"
  },
  Task_67828_Desc = {
    Text = "Su necedad no puede ser resistida"
  },
  Task_67828_Name = {
    Text = "Su necedad no puede ser resistida"
  },
  Task_67829_Desc = {
    Text = "Su majestad no puede ser vista directamente"
  },
  Task_67829_Name = {
    Text = "Su majestad no puede ser vista directamente"
  },
  Task_67919_Desc = {
    Text = "Eliminar todos los clones de \"Sona-Nyl · Vista de locura\" para desbloquear"
  },
  Task_67919_Name = {
    Text = "Mata a jefe 6"
  },
  Task_67920_Desc = {
    Text = "Eliminar todos los clones de \"Museo de Cera · Visión de Terror\" para desbloquear"
  },
  Task_67920_Name = {
    Text = "Matar BOSS2"
  },
  Task_67921_Desc = {
    Text = "Desbloquear al eliminar todos los clones de «Sanatorio · Vista de la locura»"
  },
  Task_67921_Name = {
    Text = "Matar BOSS4"
  },
  Task_67922_Desc = {
    Text = "Desbloqueado al eliminar todos los clones de \"Brilpert, el ojo del mal\""
  },
  Task_67922_Name = {
    Text = "Matar BOSS5"
  },
  Task_67923_Desc = {
    Text = "Desbloquear al eliminar todos los clones de \"Asilo · Vista de llanto\""
  },
  Task_67923_Name = {
    Text = "Matar BOSS1"
  },
  Task_67924_Desc = {
    Text = "Desbloqueado al eliminar todos los clones de «La vista de la llegada de Lemwahsi»"
  },
  Task_67924_Name = {
    Text = "Mata a jefe 7"
  },
  Task_67925_Desc = {
    Text = "Desbloqueado al destruir todos los clones de «Lai, mirada cortante»"
  },
  Task_67925_Name = {
    Text = "Matar BOSS3"
  },
  Task_67926_Name = {
    Text = "5 clones de la Visión Primordial son eliminados"
  },
  Task_67927_Name = {
    Text = "2 clones de \"Visión Primordial\" son eliminados"
  },
  Task_67928_Name = {
    Text = "4 clones de la Visión Primordial son eliminados"
  },
  Task_67929_Name = {
    Text = "6 clones de la Visión Primordial son eliminados"
  },
  Task_67930_Name = {
    Text = "Se eliminan todos los clones de 1 Visión Primordial"
  },
  Task_67931_Name = {
    Text = "7 clones de la Visión Primordial son eliminados"
  },
  Task_67932_Name = {
    Text = "3 clones de la Visión Primordial son eliminados"
  },
  Task_68342_Desc = {
    Text = "Más allá de las estrellas III"
  },
  Task_68343_Desc = {
    Text = "Más allá de las estrellas V"
  },
  Task_68344_Desc = {
    Text = "Más allá de las estrellas VII"
  },
  Task_68345_Desc = {
    Text = "Más allá de las estrellas II"
  },
  Task_68346_Desc = {
    Text = "Más allá de las estrellas IV"
  },
  Task_68347_Desc = {
    Text = "Más allá de las estrellas Ⅰ"
  },
  Task_68348_Desc = {
    Text = "Más allá de las estrellas Ⅵ"
  },
  Task_68365_Desc = {
    Text = "Más allá de las estrellas · Gratis"
  },
  Task_68377_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_68378_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_68379_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_68380_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_68382_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_68383_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_68384_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_68385_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_68386_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_68387_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_68388_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_68389_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_68390_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_68391_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_68392_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_68393_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_68394_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_68395_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_68396_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_68397_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_68418_Name = {
    Text = "Evento de BOSS mundial finalizado"
  },
  Task_68492_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 1 vez en \"Mirada del Mar Profundo\""
  },
  Task_68493_Desc = {
    Text = "Superar \"Ojo divino\" en dificultad locura"
  },
  Task_68494_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 1 vez en «Mirada del Mar Profundo»"
  },
  Task_68495_Desc = {
    Text = "Pasar cualquier dificultad de \"Fantasía Maravillosa\""
  },
  Task_68496_Desc = {
    Text = "Completar \"Fantasía maravillosa\" en dificultad locura"
  },
  Task_68497_Desc = {
    Text = "Superar \"Destrucción de la humanidad\" en cualquier dificultad"
  },
  Task_68498_Desc = {
    Text = "Superar \"Colapso de la humanidad\" en dificultad locura"
  },
  Task_68499_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 1 vez en \"Mirada del Mar Profundo\""
  },
  Task_68500_Desc = {
    Text = "Superar \"Ojo divino\" en cualquier dificultad"
  },
  Task_68501_Desc = {
    Text = "Superar \"Destrucción de la humanidad\" en cualquier dificultad"
  },
  Task_68502_Desc = {
    Text = "Pasar cualquier dificultad de \"Nostalgia\""
  },
  Task_68503_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 1 vez en \"Mirada del Mar Profundo\""
  },
  Task_68504_Desc = {
    Text = "Mirada fija del Mar Profundo·Locura"
  },
  Task_68505_Desc = {
    Text = "Pasar cualquier dificultad de \"Fantasía Maravillosa\""
  },
  Task_68506_Desc = {
    Text = "Superar \"Reino en decadencia\" en cualquier dificultad"
  },
  Task_68507_Desc = {
    Text = "Mirada del Mar Profundo·Superar"
  },
  Task_68508_Desc = {
    Text = "Pasar cualquier dificultad de \"Nostalgia\""
  },
  Task_68509_Desc = {
    Text = "Superar \"nostalgia\" en dificultad locura"
  },
  Task_68510_Desc = {
    Text = "Superar \"Reino en decadencia\" en cualquier dificultad"
  },
  Task_68511_Desc = {
    Text = "Superar \"Reino de la decadencia\" en dificultad locura"
  },
  Task_68512_Desc = {
    Text = "Mirada del Mar Profundo·Dominio"
  },
  Task_68513_Desc = {
    Text = "Completar todas las misiones de \"Mirada del Mar Profundo·Superación\""
  },
  Task_68514_Desc = {
    Text = "Superar \"Ojo divino\" en cualquier dificultad"
  },
  Task_68860_Desc = {
    Text = "Logra 1 victoria en esta temporada"
  },
  Task_68860_Name = {Text = "1 victoria"},
  Task_68861_Desc = {
    Text = "Logra 6 victorias en esta temporada"
  },
  Task_68861_Name = {
    Text = "6 victorias"
  },
  Task_68862_Desc = {
    Text = "Logra 3 victorias en esta temporada"
  },
  Task_68862_Name = {
    Text = "3 victorias"
  },
  Task_68863_Desc = {
    Text = "Logra 10 victorias en esta temporada"
  },
  Task_68863_Name = {
    Text = "10 victorias"
  },
  Task_68864_Desc = {
    Text = "Logra 3 victorias en esta temporada"
  },
  Task_68864_Name = {
    Text = "3 victorias"
  },
  Task_68865_Desc = {
    Text = "Logra 6 victorias en esta temporada"
  },
  Task_68865_Name = {
    Text = "6 victorias"
  },
  Task_68866_Desc = {
    Text = "Logra 1 victoria en esta temporada"
  },
  Task_68866_Name = {Text = "1 victoria"},
  Task_68867_Desc = {
    Text = "Logra 10 victorias en esta temporada"
  },
  Task_68867_Name = {
    Text = "10 victorias"
  },
  Task_69819_Desc = {
    Text = "Gana la batalla final en 35 turnos"
  },
  Task_69819_Name = {
    Text = "Gana la batalla final en 35 turnos"
  },
  Task_70112_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 1 vez en \"Deseo caótico\""
  },
  Task_70113_Desc = {
    Text = "Completar \"Anillos del Tiempo\" en dificultad locura"
  },
  Task_70114_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 2 veces en \"Deseo caótico\""
  },
  Task_70115_Desc = {
    Text = "Pasar cualquier dificultad de \"Raíz Joven\""
  },
  Task_70116_Desc = {
    Text = "Pasar cualquier dificultad de \"Polinización\""
  },
  Task_70117_Desc = {
    Text = "Superar \"Raíz Joven\" en dificultad locura"
  },
  Task_70118_Desc = {
    Text = "Pasar cualquier dificultad de \"Brote\""
  },
  Task_70119_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 1 vez en \"Deseo caótico · Dominio\""
  },
  Task_70120_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 2 veces en \"Deseo Caótico\""
  },
  Task_70121_Desc = {
    Text = "Deseo caótico: Locura"
  },
  Task_70122_Desc = {
    Text = "Superar \"Fruto Caído\" en dificultad locura"
  },
  Task_70123_Desc = {
    Text = "Deseo caótico · Dominio"
  },
  Task_70124_Desc = {
    Text = "Superar \"Polinización\" en dificultad locura"
  },
  Task_70125_Desc = {
    Text = "Superar \"Cáliz\" en dificultad locura"
  },
  Task_70126_Desc = {
    Text = "Pasar cualquier dificultad de \"Flor Renacida\""
  },
  Task_70127_Desc = {
    Text = "Superar \"Flor Renacida\" en dificultad locura"
  },
  Task_70128_Desc = {
    Text = "Superar \"Brote\" en dificultad locura"
  },
  Task_70129_Desc = {
    Text = "Completa \"Néctar\" en cualquier dificultad"
  },
  Task_70130_Desc = {
    Text = "Pasar cualquier dificultad de \"Anillos del Tiempo\""
  },
  Task_70131_Desc = {
    Text = "Completa \"Óvulo\" en cualquier dificultad"
  },
  Task_70132_Desc = {
    Text = "Completa \"Fruto Caído\" en cualquier dificultad"
  },
  Task_70133_Desc = {
    Text = "Superar \"Óvulo\" en dificultad locura"
  },
  Task_70134_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 2 veces en \"Deseo caótico\""
  },
  Task_70135_Desc = {
    Text = "Completa \"Cáliz\" en cualquier dificultad"
  },
  Task_70136_Desc = {
    Text = "Usa un Despertador del Dominio del Caos para ganar 1 vez en «Deseo Caótico»"
  },
  Task_70137_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 2 veces en \"Deseo caótico\""
  },
  Task_70138_Desc = {
    Text = "Superar \"Reproducción Múltiple\" en dificultad locura"
  },
  Task_70139_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 1 vez en \"Deseo caótico\""
  },
  Task_70140_Desc = {
    Text = "Pasar cualquier dificultad de \"Reproducción Múltiple\""
  },
  Task_70141_Desc = {
    Text = "Superar \"Néctar\" en dificultad locura"
  },
  Task_70307_Desc = {
    Text = "Gana la batalla final en 40 turnos"
  },
  Task_70307_Name = {
    Text = "Gana la batalla final en 40 turnos"
  },
  Task_70446_Name = {
    Text = "Volver a completar 8-8"
  },
  Task_70447_Name = {
    Text = "Volver a completar 8-4"
  },
  Task_70448_Name = {
    Text = "Volver a completar el nivel secundario normal 12 de Lake"
  },
  Task_70449_Name = {
    Text = "Volver a completar el nivel secundario normal 3 de Erika"
  },
  Task_70450_Name = {
    Text = "Volver a completar 3-14"
  },
  Task_70451_Name = {
    Text = "Volver a completar el nivel secundario normal 4"
  },
  Task_70452_Name = {
    Text = "Volver a completar el nivel secundario normal 9 de Horla"
  },
  Task_70453_Name = {
    Text = "Volver a completar el nivel secundario normal 4 de Ogier"
  },
  Task_70454_Name = {
    Text = "Volver a completar 2-16"
  },
  Task_70455_Name = {
    Text = "Volver a completar 2-15"
  },
  Task_70456_Name = {
    Text = "Volver a completar el nivel secundario normal 3 de Oreta"
  },
  Task_70457_Name = {
    Text = "Volver a completar el nivel secundario normal 10 de «24»"
  },
  Task_70458_Name = {
    Text = "Volver a completar el nivel secundario normal 10 de Daphdell"
  },
  Task_70459_Name = {
    Text = "Volver a completar el nivel secundario normal 5 de Agrippa"
  },
  Task_70460_Name = {
    Text = "Volver a completar 6-8"
  },
  Task_70461_Name = {
    Text = "Volver a completar 8-14"
  },
  Task_70462_Name = {
    Text = "Volver a completar el nivel secundario normal 13 de Sorel"
  },
  Task_70463_Name = {
    Text = "Volver a completar el nivel secundario normal 15 de Miriam"
  },
  Task_70464_Name = {
    Text = "Volver a completar 8-7"
  },
  Task_70465_Name = {
    Text = "Volver a completar 7-2"
  },
  Task_70466_Name = {
    Text = "Volver a completar 7-3"
  },
  Task_70467_Name = {
    Text = "Volver a completar 7-1"
  },
  Task_70468_Name = {
    Text = "Recompletar el nivel secundario normal 7 de Lili"
  },
  Task_70469_Name = {
    Text = "Volver a completar el nivel secundario normal 4 de la forma de génesis de Ramona"
  },
  Task_70470_Name = {
    Text = "Volver a completar 1-8"
  },
  Task_70471_Name = {
    Text = "Volver a completar el nivel secundario normal 9 de Origen Helot"
  },
  Task_70472_Name = {
    Text = "Volver a completar 4-16"
  },
  Task_70473_Name = {
    Text = "Volver a completar 1-14"
  },
  Task_70474_Name = {
    Text = "Volver a completar 4-13"
  },
  Task_70475_Name = {
    Text = "Volver a completar 1-15"
  },
  Task_70476_Name = {
    Text = "Volver a completar 9-13"
  },
  Task_70477_Name = {
    Text = "Volver a completar 3-2"
  },
  Task_70478_Name = {
    Text = "Volver a completar 3-3"
  },
  Task_70479_Name = {
    Text = "Volver a completar el nivel secundario normal 4 de Uvhash"
  },
  Task_70480_Name = {
    Text = "Volver a completar 6-15"
  },
  Task_70481_Name = {
    Text = "Volver a completar el nivel secundario normal 3 de Goliat"
  },
  Task_70482_Name = {
    Text = "Volver a completar 5-12"
  },
  Task_70483_Name = {
    Text = "Volver a completar 6-10"
  },
  Task_70484_Name = {
    Text = "Volver a completar el nivel secundario normal 9 de Salvador"
  },
  Task_70485_Name = {
    Text = "Vuelve a completar el nivel secundario normal 4 de Vanda"
  },
  Task_70941_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_70941_Name = {
    Text = "Rápido y decisivo"
  },
  Task_70942_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_70942_Name = {
    Text = "Elegante y preciso"
  },
  Task_70943_Desc = {
    Text = "En la batalla final, roba al menos 5 cartas adicionales en una ronda"
  },
  Task_70943_Name = {
    Text = "¡Roba carta!"
  },
  Task_70944_Desc = {
    Text = "No tener más de 2 cartas de síntoma durante la superación"
  },
  Task_70944_Name = {
    Text = "Ahorro de energía"
  },
  Task_70945_Desc = {
    Text = "Obtén al menos 1 tipo de plegaria"
  },
  Task_70945_Name = {
    Text = "Marca del Alma"
  },
  Task_70946_Desc = {
    Text = "Completa con al menos 50% de vida"
  },
  Task_70946_Name = {
    Text = "Elegante y preciso"
  },
  Task_70947_Desc = {
    Text = "Completa llevando al menos 1 creación de oro"
  },
  Task_70947_Name = {
    Text = "Tesoros Secretos"
  },
  Task_70948_Desc = {
    Text = "No tener más de 2 cartas de síntoma durante la superación"
  },
  Task_70948_Name = {
    Text = "Ahorro de energía"
  },
  Task_70949_Desc = {
    Text = "Completa llevando al menos 2 creaciones"
  },
  Task_70949_Name = {
    Text = "Tesoros Secretos"
  },
  Task_70950_Desc = {
    Text = "Completa llevando al menos 1 creación de oro"
  },
  Task_70950_Name = {
    Text = "Tesoros Secretos"
  },
  Task_70951_Desc = {
    Text = "En la batalla final, juega al menos 5 cartas en una ronda"
  },
  Task_70951_Name = {Text = "Mi turno"},
  Task_70952_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_70952_Name = {
    Text = "Rápido y decisivo"
  },
  Task_70953_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_70953_Name = {
    Text = "Rápido y decisivo"
  },
  Task_70954_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_70954_Name = {
    Text = "Rápido y decisivo"
  },
  Task_70955_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_70955_Name = {
    Text = "Rápido y decisivo"
  },
  Task_70956_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_70956_Name = {
    Text = "Rápido y decisivo"
  },
  Task_70957_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_70957_Name = {
    Text = "Rápido y decisivo"
  },
  Task_70958_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_70958_Name = {
    Text = "Rápido y decisivo"
  },
  Task_70959_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_70959_Name = {
    Text = "Rápido y decisivo"
  },
  Task_70960_Desc = {
    Text = "Gana la batalla final en 10 turnos o menos"
  },
  Task_70960_Name = {
    Text = "Rápido y decisivo"
  },
  Task_71343_Desc = {
    Text = "Superar \"Catástrofe\" en dificultad locura"
  },
  Task_71344_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 1 vez en \"Puerta de la nulidad\""
  },
  Task_71345_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 2 veces en \"Puerta de la ilusión\""
  },
  Task_71346_Desc = {
    Text = "Completar \"Brillante extinción\" en cualquier dificultad"
  },
  Task_71347_Desc = {
    Text = "Superar \"Catástrofe\" en cualquier dificultad"
  },
  Task_71348_Desc = {
    Text = "Pasar cualquier dificultad de \"Profecía del Caos\""
  },
  Task_71349_Desc = {
    Text = "Puerta de la ilusión · Dominio"
  },
  Task_71350_Desc = {
    Text = "Pasar cualquier dificultad de \"Casa de muñecos\""
  },
  Task_71351_Desc = {
    Text = "Completar \"Estrella\" en dificultad locura"
  },
  Task_71352_Desc = {
    Text = "Pasar cualquier dificultad de \"Catástrofe\""
  },
  Task_71353_Desc = {
    Text = "Pasar cualquier dificultad de \"Brillante extinción\""
  },
  Task_71354_Desc = {
    Text = "Pasar cualquier dificultad de \"Fiesta de baile\""
  },
  Task_71355_Desc = {
    Text = "Puerta de lo Absurdo · Locura"
  },
  Task_71356_Desc = {
    Text = "Pasar cualquier dificultad de \"Juego de Marionetas\""
  },
  Task_71357_Desc = {
    Text = "Superar cualquier dificultad de \"Veneno de la realidad\""
  },
  Task_71358_Desc = {
    Text = "Completar \"Línea de Marionetas\" en dificultad locura"
  },
  Task_71359_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 2 veces en \"Puerta de la ilusión\""
  },
  Task_71360_Desc = {
    Text = "Pasar cualquier dificultad de \"Profecía del Caos\""
  },
  Task_71361_Desc = {
    Text = "Completar \"invitación\" en dificultad locura"
  },
  Task_71362_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 2 veces en \"Puerta de la ilusión\""
  },
  Task_71363_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 1 vez en \"Puerta de la ilusión\""
  },
  Task_71364_Desc = {
    Text = "Puerta de la Ilusión·Completado"
  },
  Task_71365_Desc = {
    Text = "Completar todos los logros de \"Puerta de la Ilusión·Superación\""
  },
  Task_71366_Desc = {
    Text = "Superar \"Brillante desaparición\" en dificultad locura"
  },
  Task_71367_Desc = {
    Text = "Superar \"Veneno Real\" en dificultad locura"
  },
  Task_71368_Desc = {
    Text = "Pasar cualquier dificultad de \"Juego de Marionetas\""
  },
  Task_71369_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 1 vez en \"Puerta de la Ilusión\""
  },
  Task_71370_Desc = {
    Text = "Completar \"Casa de muñecas\" en dificultad locura"
  },
  Task_71373_Desc = {
    Text = "Pasar cualquier dificultad de \"Estrella\""
  },
  Task_71374_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 2 veces en \"Puerta de la ilusión\""
  },
  Task_71375_Desc = {
    Text = "Usa un despertador del Dominio del Mar Profundo para ganar 1 vez en «Puerta de la Ilusión»"
  },
  Task_71376_Desc = {
    Text = "Pasar cualquier dificultad de \"Fiesta de baile\""
  },
  Task_71377_Desc = {
    Text = "Pasar cualquier dificultad de \"Casa de muñecos\""
  },
  Task_71378_Desc = {
    Text = "Pasar cualquier dificultad de \"Estrella\""
  },
  Task_71379_Desc = {
    Text = "Completar \"Invitación\" en cualquier dificultad"
  },
  Task_71380_Desc = {
    Text = "Completar \"Profecía del Caos\" en dificultad locura"
  },
  Task_71381_Desc = {
    Text = "Superar \"Baile de carnaval\" en dificultad locura"
  },
  Task_71382_Desc = {
    Text = "Superar cualquier dificultad de \"Veneno de la realidad\""
  },
  Task_71385_Desc = {
    Text = "Completar \"Invitación\" en cualquier dificultad"
  },
  Task_71757_Desc = {
    Text = "Completar \"Comedia de máscaras\" en dificultad locura"
  },
  Task_71758_Desc = {
    Text = "Pasar cualquier dificultad de \"Giro de la Trama\""
  },
  Task_71759_Desc = {
    Text = "Completar \"Momento de Silencio\" en dificultad locura"
  },
  Task_71760_Desc = {
    Text = "Completa \"Momento de Silencio\" en cualquier dificultad"
  },
  Task_71761_Desc = {
    Text = "Completar \"Catarsis\" en dificultad locura"
  },
  Task_71762_Desc = {
    Text = "Pasar cualquier dificultad de \"Teoría del Arco\""
  },
  Task_71763_Desc = {
    Text = "Superar \"Giro de la Trama\" en dificultad locura"
  },
  Task_71764_Desc = {
    Text = "Completar \"Efecto de Extrañamiento\" en dificultad locura"
  },
  Task_71765_Desc = {
    Text = "Superar \"La Regla de Tres\" en dificultad locura"
  },
  Task_71766_Desc = {
    Text = "Pasar cualquier dificultad de \"La Regla de Tres\""
  },
  Task_71767_Desc = {
    Text = "Pasar cualquier dificultad de \"Catarsis\""
  },
  Task_71768_Desc = {
    Text = "Pasar cualquier dificultad de \"Comedia de Máscaras\""
  },
  Task_71769_Desc = {
    Text = "Superar \"La Cuarta Pared del Teatro\" en dificultad locura"
  },
  Task_71770_Desc = {
    Text = "Pasar cualquier dificultad de \"La Cuarta Pared del Teatro\""
  },
  Task_71771_Desc = {
    Text = "Completa \"Efecto de Extrañamiento\" en cualquier dificultad"
  },
  Task_71772_Desc = {
    Text = "Superar \"Teoría del Arco\" en dificultad locura"
  },
  Task_71773_Desc = {
    Text = "Superar \"Pirámide dramática\" en dificultad locura"
  },
  Task_71774_Desc = {
    Text = "Pasar cualquier dificultad de \"Pirámide Dramática\""
  },
  Task_71775_Desc = {
    Text = "Misterio de los guiones: Locura"
  },
  Task_71795_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_71795_Name = {
    Text = "2800 puntos"
  },
  Task_71796_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_71796_Name = {
    Text = "2700 puntos"
  },
  Task_71797_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_71797_Name = {
    Text = "2900 puntos"
  },
  Task_71798_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_71798_Name = {
    Text = "2600 puntos"
  },
  Task_71799_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_71799_Name = {
    Text = "2300 puntos"
  },
  Task_71800_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_71800_Name = {
    Text = "2400 puntos"
  },
  Task_71801_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_71801_Name = {
    Text = "2500 puntos"
  },
  Task_71802_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_71802_Name = {
    Text = "1900 puntos"
  },
  Task_71803_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_71803_Name = {
    Text = "2000 puntos"
  },
  Task_71804_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_71804_Name = {
    Text = "2100 puntos"
  },
  Task_71805_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_71805_Name = {
    Text = "2200 puntos"
  },
  Task_71806_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_71806_Name = {
    Text = "3000 puntos"
  },
  Task_71807_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_71807_Name = {
    Text = "1600 puntos"
  },
  Task_71808_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_71808_Name = {
    Text = "1700 puntos"
  },
  Task_71809_Desc = {
    Text = "Puntuación máxima de ajedrez"
  },
  Task_71809_Name = {
    Text = "1800 puntos"
  },
  Task_71819_Desc = {
    Text = "Pasar cualquier dificultad de \"Finale\""
  },
  Task_71820_Desc = {
    Text = "Completa \"Cara\" en cualquier dificultad"
  },
  Task_71821_Desc = {
    Text = "Completa \"Tío Largo\" en cualquier dificultad"
  },
  Task_71822_Desc = {
    Text = "Pasar cualquier dificultad de \"Mirada\""
  },
  Task_71823_Desc = {
    Text = "Pasar cualquier dificultad de \"Juego de Marionetas\""
  },
  Task_71824_Desc = {
    Text = "Pasar cualquier dificultad de \"Guion Inconcluso\""
  },
  Task_71825_Desc = {
    Text = "Completa \"Esquina de Rosas\" en cualquier dificultad"
  },
  Task_71826_Desc = {
    Text = "Completa \"Pez en la Olla\" en cualquier dificultad"
  },
  Task_71827_Desc = {
    Text = "Superar \"Regalo\" en cualquier dificultad"
  },
  Task_71867_Desc = {
    Text = "Poseer 5/6/7/8 creaciones y obtener 250/500/750/1000 puntos."
  },
  Task_71867_Name = {
    Text = "Colección de realidades<size=20><color=#747474>Posee 8 creaciones</color></size>"
  },
  Task_71868_Desc = {
    Text = "Cada vez que usas Memoria muscular, la puntuación de investigación disminuye un 20%."
  },
  Task_71868_Name = {
    Text = "Somnámbulo <size=20><color=#747474>Cada vez que usas Memoria muscular, la puntuación de investigación se reduce en un 20% </color></size>"
  },
  Task_71934_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_71935_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_71936_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_71937_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_71939_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_71940_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_71941_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_71942_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_71943_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_71944_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_71945_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_71946_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_71947_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_71948_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_71949_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_71950_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_71952_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_71953_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_71954_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_71955_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_71977_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_71978_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_71980_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_71981_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_72038_Name = {
    Text = "Volver a completar el nivel secundario normal 4 de Tulu"
  },
  Task_72039_Desc = {
    Text = "Superar \"Mirada\" en dificultad locura"
  },
  Task_72040_Desc = {
    Text = "Superar \"Pez en el fondo de la olla\" en dificultad locura"
  },
  Task_72041_Desc = {
    Text = "Superar \"Juego de Marionetas\" en dificultad locura"
  },
  Task_72042_Desc = {
    Text = "Completar \"regalo\" en dificultad locura"
  },
  Task_72043_Desc = {
    Text = "Completar el Registro de Despacho «Recuerdos de la Rosa»"
  },
  Task_72044_Desc = {
    Text = "Completar \"Tío Largo\" en dificultad locura"
  },
  Task_72045_Desc = {
    Text = "Pasar cualquier dificultad de \"Guion Inconcluso\""
  },
  Task_72046_Desc = {
    Text = "Completar \"Esquina de Rosas\" en dificultad locura"
  },
  Task_72047_Desc = {
    Text = "Superar \"Cara\" en dificultad locura"
  },
  Task_72048_Desc = {
    Text = "Superar \"Coda\" en dificultad locura"
  },
  Task_72049_Desc = {
    Text = "Recuerdos de la rosa · Locura"
  },
  Task_72245_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72245_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Revertir turno: El momento de invertir las diez mil cosas», ¿deseas ir a «Revertir turno»?"
  },
  Task_72386_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72386_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Revertir turno: El momento de revertir todas las cosas». ¿Deseas ir a «Revertir turno»?"
  },
  Task_72387_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72387_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Revertir turno: El momento de invertir todas las cosas». ¿Deseas ir a «Revertir turno»?"
  },
  Task_72389_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72389_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Revertir turno: El momento de revertir las diez mil cosas», ¿deseas ir a «Revertir turno»?"
  },
  Task_72390_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72390_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Revertir turno: El momento de invertir todas las cosas», ¿deseas ir a «Revertir turno»?"
  },
  Task_72391_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72391_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Revertir turno: El momento de revertir todas las cosas». ¿Deseas ir a «Razonamiento inverso»?"
  },
  Task_72392_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72392_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Revertir turno: El momento de revertir todas las cosas». ¿Deseas ir a «Revertir turno»?"
  },
  Task_72393_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72393_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Revertir turno: El momento de revertir todas las cosas». ¿Deseas ir a «Revertir turno»?"
  },
  Task_72394_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72394_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Revertir turno: El momento de revertir todas las cosas». ¿Ir ahora a «Revertir turno»?"
  },
  Task_72395_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72395_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Revertir turno: El momento de invertir todas las cosas», ¿deseas ir a «Revertir turno»?"
  },
  Task_72396_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72396_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Revertir turno: El momento de revertir todas las cosas». ¿Deseas ir a «Revertir turno»?"
  },
  Task_72416_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72416_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Razonamiento inverso: El momento de invertir todas las cosas». ¿Deseas ir a «Razonamiento inverso»?"
  },
  Task_72420_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72420_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Revertir turno: El momento de invertir todas las cosas». ¿Deseas ir a «Revertir turno»?"
  },
  Task_72540_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72540_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Revertir turno: El momento de revertir todas las cosas». ¿Deseas ir a «Revertir turno»?"
  },
  Task_72541_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72541_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Razonamiento inverso: El momento de revertir todas las cosas». ¿Deseas ir a «Razonamiento inverso»?"
  },
  Task_72542_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72542_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Razonamiento inverso: El momento de revertir todas las cosas». ¿Deseas ir a «Razonamiento inverso»?"
  },
  Task_72545_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72545_UnlockCondDesc = {
    Text = "Desbloqueado al completar \"Revertir turno: El momento de revertir todas las cosas\", ¿deseas ir a \"Revertir turno\"?"
  },
  Task_72546_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72546_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Revertir turno: El momento de revertir todas las cosas». ¿Deseas ir a «Revertir turno»?"
  },
  Task_72547_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72547_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Revertir turno: El momento de revertir todas las cosas». ¿Deseas ir a «Revertir turno»?"
  },
  Task_72548_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72548_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Revertir turno: El momento de revertir todas las cosas». ¿Deseas ir a «Revertir turno»?"
  },
  Task_72549_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72549_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Revertir turno: El momento de invertir todas las cosas». ¿Deseas ir a «Revertir turno»?"
  },
  Task_72632_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72632_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Revertir turno: El momento de revertir todas las cosas». ¿Deseas ir a «Revertir turno»?"
  },
  Task_72652_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72652_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Razonamiento inverso: Visitante del otro mundo». ¿Ir a «Razonamiento inverso»?"
  },
  Task_72677_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72677_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Razonamiento inverso: Visitante del otro mundo». ¿Ir a «Razonamiento inverso»?"
  },
  Task_72678_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72678_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Razonamiento inverso: Visitante del otro mundo». ¿Deseas ir a «Razonamiento inverso»?"
  },
  Task_72679_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72679_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Razonamiento inverso: Visitante del otro mundo». ¿Ir a «Razonamiento inverso»?"
  },
  Task_72681_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72681_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Razonamiento inverso: Visitante del otro mundo». ¿Deseas ir a «Razonamiento inverso»?"
  },
  Task_72682_Desc = {
    Text = "Lograr Fruto Mágico"
  },
  Task_72682_UnlockCondDesc = {
    Text = "Desbloqueado al completar \"Razonamiento inverso: Visitante del otro mundo\". ¿Deseas ir a \"Razonamiento inverso\"?"
  },
  Task_72683_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72683_UnlockCondDesc = {
    Text = "Desbloqueado al completar \"Razonamiento inverso: Visitante del otro mundo\". ¿Ir a \"Razonamiento inverso\"?"
  },
  Task_72684_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72684_UnlockCondDesc = {
    Text = "Desbloqueado al completar \"Razonamiento inverso: Visitante del otro mundo\". ¿Deseas ir a \"Razonamiento inverso\"?"
  },
  Task_72685_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72685_UnlockCondDesc = {
    Text = "Desbloqueado al completar \"Razonamiento inverso: Visitante del otro mundo\". ¿Ir a \"Razonamiento inverso\"?"
  },
  Task_72700_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72700_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Revertir turno: El momento de revertir las diez mil cosas», ¿deseas ir a «Revertir turno»?"
  },
  Task_72701_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72701_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Revertir turno: El momento de invertir todas las cosas», ¿deseas ir a «Revertir turno»?"
  },
  Task_72703_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72703_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Revertir turno: El momento de invertir todas las cosas», ¿deseas ir a «Revertir turno»?"
  },
  Task_72704_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72704_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Revertir turno: El momento de revertir todas las cosas». ¿Deseas ir a «Revertir turno»?"
  },
  Task_72705_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72705_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Razonamiento inverso: El momento de invertir todas las cosas». ¿Deseas ir a «Razonamiento inverso»?"
  },
  Task_72706_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72706_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Revertir turno: El momento de revertir todas las cosas». ¿Deseas ir a «Revertir turno»?"
  },
  Task_72707_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72707_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Revertir turno: El momento de revertir todas las cosas». ¿Deseas ir a «Revertir turno»?"
  },
  Task_72709_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72709_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Revertir turno: El momento de invertir todas las cosas», ¿deseas ir a «Revertir turno»?"
  },
  Task_72773_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72773_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Revertir turno: El momento de revertir todas las cosas», ¿deseas ir a «Revertir turno»?"
  },
  Task_72790_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72790_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Revertir turno: El momento de invertir las diez mil cosas», ¿deseas ir a «Revertir turno»?"
  },
  Task_72798_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72798_UnlockCondDesc = {
    Text = "Desbloqueado al completar \"Revertir turno: El momento de invertir las diez mil cosas\", ¿deseas ir a \"Revertir turno\"?"
  },
  Task_72799_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72799_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Revertir turno: El momento de invertir todas las cosas». ¿Deseas ir a «Revertir turno»?"
  },
  Task_72800_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72800_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Revertir turno: El momento de revertir todas las cosas». ¿Deseas ir a «Razonamiento inverso»?"
  },
  Task_72801_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72801_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Revertir turno: El momento de revertir todas las cosas». ¿Deseas ir a «Razonamiento inverso»?"
  },
  Task_72802_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72802_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Revertir turno: El momento de invertir todas las cosas». ¿Deseas ir a «Revertir turno»?"
  },
  Task_72803_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72803_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Revertir turno: El momento de revertir las diez mil cosas», ¿deseas ir a «Revertir turno»?"
  },
  Task_72805_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72805_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Revertir turno: El momento de invertir todas las cosas». ¿Ir ahora a «Revertir turno»?"
  },
  Task_72806_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72806_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Revertir turno: El momento de revertir todas las cosas». ¿Ir a «Revertir turno»?"
  },
  Task_72807_Desc = {
    Text = "Fruto mágico alcanzado"
  },
  Task_72807_UnlockCondDesc = {
    Text = "Desbloqueado al completar «Razonamiento inverso: El momento de invertir todas las cosas», ¿deseas ir a «Razonamiento inverso»?"
  },
  Task_72957_Desc = {
    Text = "Usar «Superar el dolor» para obtener 3 victorias"
  },
  Task_72958_Desc = {
    Text = "Usar \"Devorador de aberraciones\" para obtener 1 victoria"
  },
  Task_72959_Desc = {
    Text = "Usar «Núcleo de fusión» para obtener 3 victorias"
  },
  Task_72961_Desc = {
    Text = "Usar \"Magia de 35 mm\" para obtener 1 victoria"
  },
  Task_72963_Desc = {
    Text = "Usar «Mandamientos de la Reina» para lograr 3 victorias"
  },
  Task_72965_Desc = {
    Text = "Usa el \"Millón de miradas amorosas\" para obtener 1 victoria"
  },
  Task_72968_Desc = {
    Text = "Usar «Emerger» para obtener 1 victoria"
  },
  Task_72973_Desc = {
    Text = "Usar a «Lily» para lograr 1 victoria"
  },
  Task_72975_Desc = {
    Text = "Usar «Sangre y arena rugientes» para obtener 3 victorias"
  },
  Task_72976_Desc = {
    Text = "Usar «Colección extremadamente valiosa» para obtener 3 victorias"
  },
  Task_72977_Desc = {
    Text = "Usar «La Rueda Oculta» para obtener 3 victorias"
  },
  Task_72978_Desc = {
    Text = "Usar «La información es vida» para lograr 3 victorias"
  },
  Task_72980_Desc = {
    Text = "Usar a \"Liz\" para conseguir 1 victoria"
  },
  Task_72982_Desc = {
    Text = "Usar «Más allá de la muerte» para obtener 3 victorias"
  },
  Task_72983_Desc = {
    Text = "Usa «Mirada al lago» para obtener 1 victoria"
  },
  Task_72986_Desc = {
    Text = "Usar \"Hoja del gigante\" para obtener 1 victoria"
  },
  Task_72989_Desc = {
    Text = "Usar a «Ogier» para obtener 3 victorias"
  },
  Task_72990_Desc = {
    Text = "Usa la Canción de cuna devoradora para conseguir 1 victoria"
  },
  Task_72992_Desc = {
    Text = "Usar «Punto crítico» para obtener 1 victoria"
  },
  Task_72993_Desc = {
    Text = "Usar «Para mi amigo» para obtener 1 victoria"
  },
  Task_72994_Desc = {
    Text = "Usar «Eternidad efímera» para obtener 1 victoria"
  },
  Task_72995_Desc = {
    Text = "Usar «Muerte de la Sra. Coral» para lograr 1 victoria"
  },
  Task_72997_Desc = {
    Text = "Usar a «Aureta» para lograr 3 victorias"
  },
  Task_72999_Desc = {
    Text = "Usar «Victoria de la rosa» para lograr 3 victorias"
  },
  Task_73001_Desc = {
    Text = "Usar el Favor para obtener 1 victoria"
  },
  Task_73003_Desc = {
    Text = "Usar la «Mirada de Isarau» para obtener 3 victorias"
  },
  Task_73004_Desc = {
    Text = "Usar \"Bastón del noble\" para obtener 1 victoria"
  },
  Task_73006_Desc = {
    Text = "Usar «Hora de la suerte» para obtener 3 victorias"
  },
  Task_73007_Desc = {
    Text = "Usar a «Agripa» para obtener 3 victorias"
  },
  Task_73009_Desc = {
    Text = "Consigue 1 victoria utilizando a «Cuando las montañas de nieve se derritan»"
  },
  Task_73011_Desc = {
    Text = "Usa \"Barrera del corazón\" para obtener 1 victoria"
  },
  Task_73012_Desc = {
    Text = "Usar a «Miriam» para obtener 3 victorias"
  },
  Task_73014_Desc = {
    Text = "Usa a «Hameln» para obtener 1 victoria"
  },
  Task_73015_Desc = {
    Text = "Usa «Sueño del mar» para obtener 3 victorias"
  },
  Task_73016_Desc = {
    Text = "Usar «Delirio» para obtener 1 victoria"
  },
  Task_73018_Desc = {
    Text = "Usa el \"Espectáculo de magia feliz\" para obtener 1 victoria"
  },
  Task_73019_Desc = {
    Text = "Usar «Maduración» para obtener 1 victoria"
  },
  Task_73021_Desc = {
    Text = "Usar «El propósito de la plata pura» para obtener 1 victoria"
  },
  Task_73022_Desc = {
    Text = "Consigue 1 victoria utilizando a \"Muñeca\""
  },
  Task_73025_Desc = {
    Text = "Usar los \"Susurros\" para obtener 1 victoria"
  },
  Task_73026_Desc = {
    Text = "Usar «Activación» para obtener 1 victoria"
  },
  Task_73028_Desc = {
    Text = "Usa a «Dafdel» para obtener 1 victoria"
  },
  Task_73030_Desc = {
    Text = "Usa a «Bígaro» para obtener 3 victorias"
  },
  Task_73033_Desc = {
    Text = "Usar «Sumergido en carmesí» para obtener 1 victoria"
  },
  Task_73037_Desc = {
    Text = "Usar «Rompiendo la cadena» para obtener 3 victorias"
  },
  Task_73039_Desc = {
    Text = "Usa \"Memorias de una noche de invierno\" para obtener 1 victoria"
  },
  Task_73041_Desc = {
    Text = "Usar «Nacimiento Secreto» para obtener 1 victoria"
  },
  Task_73044_Desc = {
    Text = "Usar a \"Ryker\" para obtener 3 victorias"
  },
  Task_73045_Desc = {
    Text = "Consigue 1 victoria utilizando a \"Fusión·Muñeca\""
  },
  Task_73047_Desc = {
    Text = "Usar a «Desmayo» para obtener 1 victoria"
  },
  Task_73048_Desc = {
    Text = "Usar a «Thais» para obtener 3 victorias"
  },
  Task_73050_Desc = {
    Text = "Usar a «Aigis» para obtener 3 victorias"
  },
  Task_73051_Desc = {
    Text = "Usar a \"Aurita\" para obtener 1 victoria"
  },
  Task_73052_Desc = {
    Text = "Usar a «Sanga» para lograr 1 victoria"
  },
  Task_73053_Desc = {
    Text = "Usa a \"Murphy\" para obtener una victoria"
  },
  Task_73054_Desc = {
    Text = "Usar \"Tawil\" para obtener 3 victorias"
  },
  Task_73055_Desc = {
    Text = "Consigue 3 victorias usando a \"Muñeca\""
  },
  Task_73056_Desc = {
    Text = "Usar a «Salvador» para obtener 1 victoria"
  },
  Task_73057_Desc = {
    Text = "Usar «La única semilla» para obtener 3 victorias"
  },
  Task_73059_Desc = {
    Text = "Usar la \"Determinación del bacalao plateado\" para obtener 3 victorias"
  },
  Task_73061_Desc = {
    Text = "Usar «Cortar y herir» para obtener 3 victorias"
  },
  Task_73063_Desc = {
    Text = "Usar «Nutrición compasiva» para obtener 1 victoria"
  },
  Task_73064_Desc = {
    Text = "Usar \"Castigo\" para lograr 3 victorias"
  },
  Task_73066_Desc = {
    Text = "Usar «Ruleta del destino» para obtener 3 victorias"
  },
  Task_73067_Desc = {
    Text = "Usar a «Pandia» para lograr 1 victoria"
  },
  Task_73068_Desc = {
    Text = "Usar a «Todo ella» para obtener 1 victoria"
  },
  Task_73070_Desc = {
    Text = "Usar «Dominio del gigante» para obtener 3 victorias"
  },
  Task_73073_Desc = {
    Text = "Usar a «Ramona» para lograr 3 victorias"
  },
  Task_73074_Desc = {
    Text = "Usa \"Final del verso\" para obtener 1 victoria"
  },
  Task_73075_Desc = {
    Text = "Usar a «Descendiente Pálido» para obtener 3 victorias"
  },
  Task_73077_Desc = {
    Text = "Usar a «Wanda» para lograr 1 victoria"
  },
  Task_73081_Desc = {
    Text = "Usar el «Poder del piadoso» para obtener 1 victoria"
  },
  Task_73082_Desc = {
    Text = "Usar la «Espiral de Memoria» para obtener 1 victoria"
  },
  Task_73083_Desc = {
    Text = "Usar «Retroceso del tiempo» para obtener 3 victorias"
  },
  Task_73085_Desc = {
    Text = "Usar a «Horla» para lograr 1 victoria"
  },
  Task_73086_Desc = {
    Text = "Usar «Momento de reunión» para obtener 1 victoria"
  },
  Task_73087_Desc = {
    Text = "Usar «Banquete silencioso» para obtener 3 victorias"
  },
  Task_73088_Desc = {
    Text = "Usar «En la tormenta» para obtener 1 victoria"
  },
  Task_73089_Desc = {
    Text = "Usar a \"Lotan\" para conseguir una victoria"
  },
  Task_73090_Desc = {
    Text = "Usar «Festín sangriento» para obtener 1 victoria"
  },
  Task_73095_Desc = {
    Text = "Usar a \"Karen\" para lograr una victoria"
  },
  Task_73097_Desc = {
    Text = "Usar «Mar de deseo» para obtener 1 victoria"
  },
  Task_73098_Desc = {
    Text = "Usar a «Casiah» para obtener 1 victoria"
  },
  Task_73099_Desc = {
    Text = "Usar «Sueño de una noche de verano» para obtener 1 victoria"
  },
  Task_73100_Desc = {
    Text = "Usar a «Sorel» para conseguir 3 victorias"
  },
  Task_73102_Desc = {
    Text = "Usa el «Canto del Rey Divino» para lograr 1 victoria"
  },
  Task_73105_Desc = {
    Text = "Usar «Intercambio desigual» para obtener 3 victorias"
  },
  Task_73107_Desc = {
    Text = "Usa el «Corazón de un caballero» para obtener 1 victoria"
  },
  Task_73109_Desc = {
    Text = "Usar «Maldición amarga» para obtener 3 victorias"
  },
  Task_73110_Desc = {
    Text = "Usar a «Salvador» para obtener 3 victorias"
  },
  Task_73111_Desc = {
    Text = "Usar a «Bestia celestial» para obtener 3 victorias"
  },
  Task_73117_Desc = {
    Text = "Usar «Abrazo corrosivo» para obtener 1 victoria"
  },
  Task_73118_Desc = {
    Text = "Usar «El tesoro de Aurita» para obtener 1 victoria"
  },
  Task_73120_Desc = {
    Text = "Usar «Fábula de la gula» para obtener 1 victoria"
  },
  Task_73122_Desc = {
    Text = "Usar a «Órbita - Ramona» para lograr 3 victorias"
  },
  Task_73123_Desc = {
    Text = "Usar «Último juramento» para obtener 1 victoria"
  },
  Task_73124_Desc = {
    Text = "Usar «Exilio» para obtener 3 victorias"
  },
  Task_73126_Desc = {
    Text = "Usar el Favor para obtener 1 victoria"
  },
  Task_73128_Desc = {
    Text = "Usar «Avaricia» para obtener 3 victorias"
  },
  Task_73129_Desc = {
    Text = "Usa a \"Caecus\" para obtener 1 victoria"
  },
  Task_73130_Desc = {
    Text = "Usar «La Puerta de la Verdad» para obtener 3 victorias"
  },
  Task_73131_Desc = {
    Text = "Usar «En nombre de la rosa» para lograr 1 victoria"
  },
  Task_73134_Desc = {
    Text = "Usar a «Erica» para obtener 3 victorias"
  },
  Task_73136_Desc = {
    Text = "Usar «Anatomía de la muerte» para obtener 3 victorias"
  },
  Task_73138_Desc = {
    Text = "Usar a «Tintura» para obtener 3 victorias"
  },
  Task_73139_Desc = {
    Text = "Usar «Momento Eterno» para obtener 3 victorias"
  },
  Task_73140_Desc = {
    Text = "Usar «Cumplir deber» para obtener 3 victorias"
  },
  Task_73141_Desc = {
    Text = "Usar «Iluminación» para obtener 1 victoria"
  },
  Task_73144_Desc = {
    Text = "Usar «Espada de gigante» para lograr 3 victorias"
  },
  Task_73147_Desc = {
    Text = "Usar «Interpretación sin fin» para obtener 3 victorias"
  },
  Task_73148_Desc = {
    Text = "Usar «Sueño bajo el Glaciar» para obtener 3 victorias"
  },
  Task_73150_Desc = {
    Text = "Usar a «Lily» para obtener 3 victorias"
  },
  Task_73151_Desc = {
    Text = "Usar «Victoria de la rosa» para lograr 1 victoria"
  },
  Task_73152_Desc = {
    Text = "Usar la «Verdadera Forma de la Niebla Gris» para obtener 3 victorias"
  },
  Task_73153_Desc = {
    Text = "Usar \"Tulu\" para obtener una victoria"
  },
  Task_73154_Desc = {
    Text = "Consigue 1 victoria utilizando a «Esperanza»"
  },
  Task_73156_Desc = {
    Text = "Usar a \"Leigh\" para obtener 3 victorias"
  },
  Task_73157_Desc = {
    Text = "Usar el Favor para obtener 3 victorias"
  },
  Task_73161_Desc = {
    Text = "Usa a «Nymphaea» para obtener 3 victorias"
  },
  Task_73162_Desc = {
    Text = "Usar «Frenesí» para lograr 3 victorias"
  },
  Task_73165_Desc = {
    Text = "Usar «Lugar inexistente» para lograr 1 victoria"
  },
  Task_73166_Desc = {
    Text = "Usar la «Demostración de Faros» para obtener 3 victorias"
  },
  Task_73167_Desc = {
    Text = "Consigue 1 victoria utilizando a\"Helot\""
  },
  Task_73170_Desc = {
    Text = "Usar \"Tulu\" para lograr 3 victorias"
  },
  Task_73172_Desc = {
    Text = "Usar «Chupar» para obtener 3 victorias"
  },
  Task_73173_Desc = {
    Text = "Usar \"Vela de Timón\" para obtener 1 victoria"
  },
  Task_73174_Desc = {
    Text = "Usar «Momento de reunión» para obtener 3 victorias"
  },
  Task_73176_Desc = {
    Text = "Consigue 1 victoria utilizando a «Celeste»"
  },
  Task_73177_Desc = {
    Text = "Usar a «Shan» para lograr 3 victorias"
  },
  Task_73178_Desc = {
    Text = "Usar \"Percepción\" para obtener 1 victoria"
  },
  Task_73180_Desc = {
    Text = "Usar «Réquiem Eterno» para obtener 3 victorias"
  },
  Task_73181_Desc = {
    Text = "Usar «Factor incalculable» para obtener 3 victorias"
  },
  Task_73182_Desc = {
    Text = "Usar a «Agrippa» para obtener 1 victoria"
  },
  Task_73183_Desc = {
    Text = "Usar «Canción encadenada» para obtener 3 victorias"
  },
  Task_73185_Desc = {
    Text = "Usar «Noche polar y amanecer» para lograr 3 victorias"
  },
  Task_73186_Desc = {
    Text = "Usar «Concentración mental» para obtener 1 victoria"
  },
  Task_73189_Desc = {
    Text = "Usar la «Muñeca que cae en el vacío» para obtener 3 victorias"
  },
  Task_73192_Desc = {
    Text = "Usa \"Acechar en la noche\" para obtener 1 victoria"
  },
  Task_73193_Desc = {
    Text = "Usar el «Síndrome de memoria» para obtener 1 victoria"
  },
  Task_73197_Desc = {
    Text = "Usar la «Mano del Olvido» para obtener 3 victorias"
  },
  Task_73200_Desc = {
    Text = "Usar «Mochila de aventura» para obtener 1 victoria"
  },
  Task_73204_Desc = {
    Text = "Consigue 3 victorias utilizando a «Helot-catena»"
  },
  Task_73206_Desc = {
    Text = "Usar la Canción de cuna devoradora para obtener 3 victorias"
  },
  Task_73208_Desc = {
    Text = "Consigue 3 victorias usando a \"Fusión·muñeca\""
  },
  Task_73209_Desc = {
    Text = "Usar «Muerte de la Sra. Coral» para lograr 3 victorias"
  },
  Task_73210_Desc = {
    Text = "Usar a «Ogier» para obtener 1 victoria"
  },
  Task_73212_Desc = {
    Text = "Usar «Nutrición compasiva» para obtener 3 victorias"
  },
  Task_73213_Desc = {
    Text = "Usar «Punto crítico» para obtener 3 victorias"
  },
  Task_73214_Desc = {
    Text = "Usar «Para mi amigo» para obtener 3 victorias"
  },
  Task_73216_Desc = {
    Text = "Usar «Sumergido en carmesí» para obtener 3 victorias"
  },
  Task_73217_Desc = {
    Text = "Usar «Cortar y herir» para lograr 1 victoria"
  },
  Task_73218_Desc = {
    Text = "Usar la «Verdadera forma de la niebla gris» para obtener 1 victoria"
  },
  Task_73219_Desc = {
    Text = "Usar la «Voz en la mente» para lograr 3 victorias"
  },
  Task_73220_Desc = {
    Text = "Usar el «Bastón del noble» para obtener 3 victorias"
  },
  Task_73222_Desc = {
    Text = "Usar «Mano del Olvido» para obtener 1 victoria"
  },
  Task_73223_Desc = {
    Text = "Usa a «Jenkin» para conseguir 3 victorias"
  },
  Task_73224_Desc = {
    Text = "Usa a «Miriam» para obtener 1 victoria"
  },
  Task_73225_Desc = {
    Text = "Usar «Hora de la suerte» para lograr 1 victoria"
  },
  Task_73227_Desc = {
    Text = "Usar «Camino perdido» para obtener 1 victoria"
  },
  Task_73228_Desc = {
    Text = "Usar a «Alva» para obtener 1 victoria"
  },
  Task_73229_Desc = {
    Text = "Usa la «Tableta divina» para obtener 1 victoria"
  },
  Task_73232_Desc = {
    Text = "Usar «Emerger» para obtener 3 victorias"
  },
  Task_73233_Desc = {
    Text = "Usar a «Uvhash» para lograr 3 victorias"
  },
  Task_73235_Desc = {
    Text = "Usar «Magia de 35 mm» para obtener 3 victorias"
  },
  Task_73236_Desc = {
    Text = "Usar «Regalo de Decaimiento» para obtener 1 victoria"
  },
  Task_73237_Desc = {
    Text = "Usar «Avaricia» para obtener 1 victoria"
  },
  Task_73241_Desc = {
    Text = "Usar «Lugar inexistente» para obtener 3 victorias"
  },
  Task_73243_Desc = {
    Text = "Usar a «Liz» para lograr 3 victorias"
  },
  Task_73246_Desc = {
    Text = "Usar «La Rueda Oculta» para obtener 1 victoria"
  },
  Task_73249_Desc = {
    Text = "Usar la «Voz en la mente» para obtener 1 victoria"
  },
  Task_73250_Desc = {
    Text = "Usa a \"24\" para obtener 1 victoria"
  },
  Task_73253_Desc = {
    Text = "Usar «Firme» para obtener 3 victorias"
  },
  Task_73254_Desc = {
    Text = "Usar «Reversión de abominación» para obtener 3 victorias"
  },
  Task_73257_Desc = {
    Text = "Usar a \"Thais\" para obtener 1 victoria"
  },
  Task_73259_Desc = {
    Text = "Usar a «Fient» para lograr 3 victorias"
  },
  Task_73260_Desc = {
    Text = "Usar \"Tawil\" para obtener 1 victoria"
  },
  Task_73262_Desc = {
    Text = "Usar a «Aigis» para obtener 1 victoria"
  },
  Task_73266_Desc = {
    Text = "Usar «Determinación del bacalao plateado» para obtener 1 victoria"
  },
  Task_73267_Desc = {
    Text = "Usar a \"Lotan\" para conseguir 3 victorias"
  },
  Task_73268_Desc = {
    Text = "Usar «La única semilla» para obtener 1 victoria"
  },
  Task_73269_Desc = {
    Text = "Usar \"Castigo\" para obtener 1 victoria"
  },
  Task_73270_Desc = {
    Text = "Usar «Aleta dolorida» para obtener 1 victoria"
  },
  Task_73271_Desc = {
    Text = "Usa «Sueño de una noche de verano» para obtener 3 victorias"
  },
  Task_73278_Desc = {
    Text = "Usar «Dominio del gigante» para obtener 1 victoria"
  },
  Task_73279_Desc = {
    Text = "Usar a «Erica» para obtener 1 victoria"
  },
  Task_73280_Desc = {
    Text = "Usar \"Exilio\" para obtener 1 victoria"
  },
  Task_73281_Desc = {
    Text = "Usa \"Sueño del mar\" para obtener 1 victoria"
  },
  Task_73282_Desc = {
    Text = "Usar a «Cuando las montañas de nieve se derritan» para obtener 3 victorias"
  },
  Task_73284_Desc = {
    Text = "Usar la «Ruleta del destino» para obtener 1 victoria"
  },
  Task_73285_Desc = {
    Text = "Usar «La Puerta de la Verdad» para obtener 1 victoria"
  },
  Task_73286_Desc = {
    Text = "Usar a «Ramona» para lograr una victoria"
  },
  Task_73287_Desc = {
    Text = "Usar a «Pandia» para lograr 3 victorias"
  },
  Task_73288_Desc = {
    Text = "Usar «En nombre de la rosa» para obtener 3 victorias"
  },
  Task_73289_Desc = {
    Text = "Usar a «Todo ella» para obtener 3 victorias"
  },
  Task_73290_Desc = {
    Text = "Usar a «Wanda» para conseguir 3 victorias"
  },
  Task_73292_Desc = {
    Text = "Usar «Final del verso» para obtener 3 victorias"
  },
  Task_73293_Desc = {
    Text = "Usar a «Descendiente Pálido» para lograr 1 victoria"
  },
  Task_73294_Desc = {
    Text = "Usar a «Tintura» para obtener 1 victoria"
  },
  Task_73296_Desc = {
    Text = "Usar «Núcleo de fusión» para obtener 1 victoria"
  },
  Task_73297_Desc = {
    Text = "Usar «Llegada de Milagro» para obtener 1 victoria"
  },
  Task_73298_Desc = {
    Text = "Usar «Sangre y arena rugientes» para obtener 1 victoria"
  },
  Task_73299_Desc = {
    Text = "Usa a «Jenkins» para obtener 1 victoria"
  },
  Task_73302_Desc = {
    Text = "Usa los «Susurros» para conseguir 3 victorias"
  },
  Task_73303_Desc = {
    Text = "Usar «Mandamientos de la Reina» para obtener 1 victoria"
  },
  Task_73305_Desc = {
    Text = "Usar «Maduración» para obtener 3 victorias"
  },
  Task_73306_Desc = {
    Text = "Usar «Superar el dolor» para obtener 1 victoria"
  },
  Task_73309_Desc = {
    Text = "Usar «Banquete silencioso» para obtener 1 victoria"
  },
  Task_73311_Desc = {
    Text = "Usar «Camino perdido» para obtener 3 victorias"
  },
  Task_73312_Desc = {
    Text = "Usar a «Goliath» para obtener 3 victorias"
  },
  Task_73313_Desc = {
    Text = "Usar la «Fábula de la gula» para obtener 3 victorias"
  },
  Task_73314_Desc = {
    Text = "Usar a\"Bígaro\"para obtener 1 victoria"
  },
  Task_73315_Desc = {
    Text = "Usa el «Millón de miradas amorosas» para obtener 3 victorias"
  },
  Task_73316_Desc = {
    Text = "Usa a «Daffodil» para obtener 3 victorias"
  },
  Task_73317_Desc = {
    Text = "Usar «La información es vida» para lograr 1 victoria"
  },
  Task_73318_Desc = {
    Text = "Usa a «Ryker» para obtener 1 victoria"
  },
  Task_73321_Desc = {
    Text = "Usar a \"Horla\" para obtener 3 victorias"
  },
  Task_73322_Desc = {
    Text = "Usar la \"Colección más preciada\" para obtener 1 victoria"
  },
  Task_73323_Desc = {
    Text = "Usar a \"Nautila\" para obtener 3 victorias"
  },
  Task_73324_Desc = {
    Text = "Usa \"Mirada al lago\" para obtener 3 victorias"
  },
  Task_73325_Desc = {
    Text = "Usar «Más allá de la muerte» para obtener 1 victoria"
  },
  Task_73326_Desc = {
    Text = "Usar «Memorias de una noche de invierno» para obtener 3 victorias"
  },
  Task_73327_Desc = {
    Text = "Usar la «Mochila de aventura» para obtener 3 victorias"
  },
  Task_73328_Desc = {
    Text = "Usar a «Goliat» para lograr 1 victoria"
  },
  Task_73330_Desc = {
    Text = "Usar «Maldición amarga» para lograr 1 victoria"
  },
  Task_73333_Desc = {
    Text = "Usar «Factor incalculable» para obtener 1 victoria"
  },
  Task_73334_Desc = {
    Text = "Usar a «Bestia celestial» para lograr 1 victoria"
  },
  Task_73335_Desc = {
    Text = "Usar «Llegada de Milagro» para obtener 3 victorias"
  },
  Task_73338_Desc = {
    Text = "Usar la «Muñeca que cae en el vacío» para obtener 1 victoria"
  },
  Task_73341_Desc = {
    Text = "Usar a «Murphy» para obtener 3 victorias"
  },
  Task_73343_Desc = {
    Text = "Usar «Noche polar y amanecer» para obtener 1 victoria"
  },
  Task_73345_Desc = {
    Text = "Usar la «Mirada de Isarau» para obtener 1 victoria"
  },
  Task_73346_Desc = {
    Text = "Usar la «Concentración mental» para obtener 3 victorias"
  },
  Task_73349_Desc = {
    Text = "Usar «Abrazo corrosivo» para obtener 3 victorias"
  },
  Task_73352_Desc = {
    Text = "Usar «En la noche» para obtener 3 victorias"
  },
  Task_73353_Desc = {
    Text = "Usar el Favor para obtener 3 victorias"
  },
  Task_73354_Desc = {
    Text = "Usar a \"Nautila\" para lograr una victoria"
  },
  Task_73355_Desc = {
    Text = "Usar a «Órbita - Ramona» para lograr 1 victoria"
  },
  Task_73356_Desc = {
    Text = "Usar «El tesoro de Aurita» para obtener 3 victorias"
  },
  Task_73357_Desc = {
    Text = "Usar «Último juramento» para obtener 3 victorias"
  },
  Task_73359_Desc = {
    Text = "Usar a \"Caecus\" para lograr 3 victorias"
  },
  Task_73360_Desc = {
    Text = "Usar «Análisis de la muerte» para obtener 1 victoria"
  },
  Task_73362_Desc = {
    Text = "Usa el «Espectáculo de magia feliz» para conseguir 3 victorias"
  },
  Task_73363_Desc = {
    Text = "Usar a «Nymphaea» para obtener 1 victoria"
  },
  Task_73366_Desc = {
    Text = "Usar «Retroceso del tiempo» para lograr 1 victoria"
  },
  Task_73369_Desc = {
    Text = "Usar «Delirio» para obtener 3 victorias"
  },
  Task_73370_Desc = {
    Text = "Usar a «Hameln» para obtener 3 victorias"
  },
  Task_73372_Desc = {
    Text = "Usar «El propósito de la plata pura» para obtener 3 victorias"
  },
  Task_73374_Desc = {
    Text = "Usar a \"Karen\" para obtener 3 victorias"
  },
  Task_73377_Desc = {
    Text = "Usa \"Intercambio Desigual\" para obtener 1 victoria"
  },
  Task_73379_Desc = {
    Text = "Usa a «Sorel» para lograr 1 victoria"
  },
  Task_73380_Desc = {
    Text = "Usar a «Casiah» para obtener 3 victorias"
  },
  Task_73382_Desc = {
    Text = "Usar \"Rompiendo la cadena\" para lograr 1 victoria"
  },
  Task_73387_Desc = {
    Text = "Usar «Nacimiento oculto» para obtener 3 victorias"
  },
  Task_73388_Desc = {
    Text = "Usar la «Barrera del corazón» para obtener 3 victorias"
  },
  Task_73390_Desc = {
    Text = "Usar «Aleta dolorida» para obtener 3 victorias"
  },
  Task_73392_Desc = {
    Text = "Consigue 1 victoria utilizando a «Uvhash»"
  },
  Task_73394_Desc = {
    Text = "Usar «Poder del piadoso» para obtener 3 victorias"
  },
  Task_73395_Desc = {
    Text = "Consigue 1 victoria utilizando a «Helot-catena»"
  },
  Task_73396_Desc = {
    Text = "Usar la «Tableta divina» para obtener 3 victorias"
  },
  Task_73400_Desc = {
    Text = "Usa \"Réquiem Eterno\" para obtener 1 victoria"
  },
  Task_73404_Desc = {
    Text = "Usar al «Hombre en el espejo» para obtener 1 victoria"
  },
  Task_73405_Desc = {
    Text = "Usar «En la tormenta» para lograr 3 victorias"
  },
  Task_73407_Desc = {
    Text = "Usar «Regalo de Decaimiento» para obtener 3 victorias"
  },
  Task_73409_Desc = {
    Text = "Usar a «Celeste» para lograr 3 victorias"
  },
  Task_73410_Desc = {
    Text = "Usar la Percepción para obtener 3 victorias"
  },
  Task_73413_Desc = {
    Text = "Usa \"Canción encadenada\" para obtener 1 victoria"
  },
  Task_73417_Desc = {
    Text = "Usar el «Síndrome de Memoria» para obtener 3 victorias"
  },
  Task_73418_Desc = {
    Text = "Usar a «Hombre en el espejo» para obtener 3 victorias"
  },
  Task_73422_Desc = {
    Text = "Usa a \"24\" para obtener 3 victorias"
  },
  Task_73425_Desc = {
    Text = "Usar «Firme» para obtener 1 victoria"
  },
  Task_73426_Desc = {
    Text = "Usar a \"Alva\" para obtener 3 victorias"
  },
  Task_73427_Desc = {
    Text = "Usar «Frenesí» para lograr 1 victoria"
  },
  Task_73430_Desc = {
    Text = "Usar «Activación» para obtener 3 victorias"
  },
  Task_73431_Desc = {
    Text = "Usar «Interpretación sin fin» para obtener 1 victoria"
  },
  Task_73432_Desc = {
    Text = "Usar «Deber» para obtener 1 victoria"
  },
  Task_73433_Desc = {
    Text = "Usar a «Mingwu» para conseguir 3 victorias"
  },
  Task_73435_Desc = {
    Text = "Usar la «Espiral de Memoria» para obtener 3 victorias"
  },
  Task_73437_Desc = {
    Text = "Gana 3 victorias usando a «Esperanza»"
  },
  Task_73440_Desc = {
    Text = "Usa \"Sueño bajo el Glaciar\" para obtener 1 victoria"
  },
  Task_73442_Desc = {
    Text = "Usar «Festín sangriento» para lograr 3 victorias"
  },
  Task_73444_Desc = {
    Text = "Usa «Mar de deseo» para obtener 3 victorias"
  },
  Task_73445_Desc = {
    Text = "Usa a \"Leigh\" para obtener 1 victoria"
  },
  Task_73451_Desc = {
    Text = "Consigue 3 victorias usando a «Helot»"
  },
  Task_73453_Desc = {
    Text = "Usar \"Vela de Timón\" para obtener 3 victorias"
  },
  Task_73456_Desc = {
    Text = "Usar a «Faros» para obtener 1 victoria"
  },
  Task_73457_Desc = {
    Text = "Usar el «Corazón de un caballero» para obtener 3 victorias"
  },
  Task_73459_Desc = {
    Text = "Usar el «Canto del Rey divino» para obtener 3 victorias"
  },
  Task_73462_Desc = {
    Text = "Usar \"Chupar\" para conseguir 1 victoria"
  },
  Task_73584_Desc = {
    Text = "Logra 10 victorias en esta temporada"
  },
  Task_73584_Name = {
    Text = "10 victorias"
  },
  Task_73585_Desc = {
    Text = "Logra 1 victoria en esta temporada"
  },
  Task_73585_Name = {Text = "1 victoria"},
  Task_73586_Desc = {
    Text = "Logra 6 victorias en esta temporada"
  },
  Task_73586_Name = {
    Text = "6 victorias"
  },
  Task_73587_Desc = {
    Text = "Logra 3 victorias en esta temporada"
  },
  Task_73587_Name = {
    Text = "3 victorias"
  },
  Task_73588_Desc = {
    Text = "Bellota mágica alcanza"
  },
  Task_73588_UnlockCondDesc = {
    Text = "Desbloqueado al completar \"Mi turno: El momento de reversión de todo\",¿deseas ir a \"Mi turno\"?"
  },
  Task_73589_Desc = {
    Text = "Bellota mágica alcanza"
  },
  Task_73589_UnlockCondDesc = {
    Text = "Desbloqueado al completar \"Mi turno: El momento de reversión de todo\",¿deseas ir a \"Mi turno\"?"
  },
  Task_73590_Desc = {
    Text = "Bellota mágica alcanza"
  },
  Task_73590_UnlockCondDesc = {
    Text = "Desbloqueado al completar \"Mi turno: El momento de reversión de todo\",¿deseas ir a \"Mi turno\"?"
  },
  Task_73591_Desc = {
    Text = "Bellota mágica alcanza"
  },
  Task_73591_UnlockCondDesc = {
    Text = "Desbloqueado al completar \"Mi turno: El momento de reversión de todo\",¿deseas ir a \"Mi turno\"?"
  },
  Task_73592_Desc = {
    Text = "Bellota mágica alcanza"
  },
  Task_73592_UnlockCondDesc = {
    Text = "Desbloqueado al completar \"Mi turno: El momento de reversión de todo\",¿deseas ir a \"Mi turno\"?"
  },
  Task_73593_Desc = {
    Text = "Bellota mágica alcanza"
  },
  Task_73593_UnlockCondDesc = {
    Text = "Desbloqueado al completar \"Mi turno: El momento de reversión de todo\",¿deseas ir a \"Mi turno\"?"
  },
  Task_73594_Desc = {
    Text = "Bellota mágica alcanza"
  },
  Task_73594_UnlockCondDesc = {
    Text = "Desbloqueado al completar \"Mi turno: El momento de reversión de todo\",¿deseas ir a \"Mi turno\"?"
  },
  Task_73595_Desc = {
    Text = "Bellota mágica alcanza"
  },
  Task_73595_UnlockCondDesc = {
    Text = "Desbloqueado al completar \"Mi turno: El momento de reversión de todo\",¿deseas ir a \"Mi turno\"?"
  },
  Task_73596_Desc = {
    Text = "Bellota mágica alcanza"
  },
  Task_73596_UnlockCondDesc = {
    Text = "Desbloqueado al completar \"Mi turno: El momento de reversión de todo\",¿deseas ir a \"Mi turno\"?"
  },
  Task_73597_Desc = {
    Text = "Bellota mágica alcanza"
  },
  Task_73597_UnlockCondDesc = {
    Text = "Desbloqueado al completar \"Mi turno: El momento de reversión de todo\",¿deseas ir a \"Mi turno\"?"
  },
  Task_73672_Desc = {
    Text = "Despierta 2 al obtener el origen Dore"
  },
  Task_73672_Name = {
    Text = "Despierta 2 al obtener el origen Dore"
  },
  Task_73672_UnlockCondDesc = {
    Text = "Actividad @despertador Génesis Dora Paquete de Iluminación 1"
  },
  Task_73673_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_73674_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_73676_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_73677_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_73679_Desc = {
    Text = "Despierta 6 al obtener el Origen Dore"
  },
  Task_73679_Name = {
    Text = "Despierta 6 al obtener el Origen Dore"
  },
  Task_73679_UnlockCondDesc = {
    Text = "Actividad @despertador Génesis Dora Paquete de Iluminación 2"
  },
  Task_73686_Desc = {
    Text = "Fusión·La afinidad de Daur alcanzó el nivel 10"
  },
  Task_73880_Desc = {
    Text = "Seguir a Fusión·muñeca para confirmar la \"respuesta\""
  },
  Task_73880_Name = {Text = "Objetivo"},
  Task_73881_Desc = {
    Text = "Contener a Sarah, que ha caído en la alienación"
  },
  Task_73881_Name = {Text = "Objetivo"},
  Task_73882_Desc = {
    Text = "Derrota a B-68 Fusión·muñeca"
  },
  Task_73882_Name = {Text = "Objetivo"},
  Task_73883_Desc = {
    Text = "Explora el mundo dimensional que se encuentra ante ti"
  },
  Task_73883_Name = {Text = "Objetivo"},
  Task_73884_Desc = {
    Text = "Calmar a Jenkins"
  },
  Task_73884_Name = {Text = "Objetivo"},
  Task_73885_Desc = {
    Text = "Atadura Fusión·muñeca"
  },
  Task_73885_Name = {Text = "Objetivo"},
  Task_73886_Desc = {
    Text = "Guardia del campanario"
  },
  Task_73886_Name = {Text = "Objetivo"},
  Task_73887_Desc = {
    Text = "Limpiar las mutaciones en el pasillo del asilo"
  },
  Task_73887_Name = {Text = "Objetivo"},
  Task_73888_Desc = {
    Text = "Salvador rescatado por Juliette"
  },
  Task_73888_Name = {Text = "Objetivo"},
  Task_73889_Desc = {
    Text = "Abre el camino hacia la Gran Iglesia de las Bendiciones Eternas"
  },
  Task_73889_Name = {Text = "Objetivo"},
  Task_74202_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_74203_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_74204_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_74205_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_74206_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_74207_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_74208_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_74210_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_74211_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_74212_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_74222_Desc = {
    Text = "Completar el errante \"Día de la coronación\""
  },
  Task_74222_Name = {
    Text = "Poder Real Eterno"
  },
  Task_74223_Desc = {
    Text = "Completa el evento de investigación \"Regreso a la ciudad de niebla\" en dificultad difícil"
  },
  Task_74223_Name = {
    Text = "No te pierdas en la noche gris · Difícil"
  },
  Task_74224_Desc = {
    Text = "Resonancia 10 veces en el evento de investigación \"@1@2\""
  },
  Task_74224_Desc2 = {
    Text = "Resonancia 10 veces en el evento de investigación \"Regreso a la ciudad de niebla\""
  },
  Task_74224_Name2 = {
    Text = "Eco del vacío IV"
  },
  Task_74225_Desc = {
    Text = "Completa el evento de investigación\"@1@2\""
  },
  Task_74225_Desc2 = {
    Text = "Completa el evento de investigación «Regreso a la ciudad de niebla»"
  },
  Task_74225_Name2 = {
    Text = "No te pierdas en la noche gris"
  },
  Task_74226_Desc = {
    Text = "Resonancia 3 veces en el evento de investigación \"@1@2\""
  },
  Task_74226_Desc2 = {
    Text = "En el evento de investigación \"Regreso a la ciudad de niebla\" se resonó 3 veces"
  },
  Task_74226_Name2 = {
    Text = "Eco de vacío"
  },
  Task_74227_Desc = {
    Text = "Resonancia 6 veces en el evento de investigación \"@1@2\""
  },
  Task_74227_Desc2 = {
    Text = "En el evento de investigación \"Regreso a la Niebla\" resuena 6 veces"
  },
  Task_74227_Name2 = {
    Text = "Eco vacío II"
  },
  Task_74228_Desc = {
    Text = "Resonancia 8 veces en el evento de investigación \"@1@2\""
  },
  Task_74228_Desc2 = {
    Text = "Resonancia 8 veces en el evento de investigación \"Regreso a la ciudad de niebla\""
  },
  Task_74228_Name2 = {
    Text = "Eco de vacío III"
  },
  Task_74235_Desc = {
    Text = "Encuentra a Liz"
  },
  Task_74235_Name = {Text = "Objetivo"},
  Task_74295_Desc = {
    Text = "Completar El errante \"Regreso apasionado al polvo\""
  },
  Task_74295_Name = {
    Text = "Llama azul gira y baila"
  },
  Task_74296_Desc = {
    Text = "Completar el errante \"Regreso apasionado al polvo\" en dificultad difícil"
  },
  Task_74296_Name = {
    Text = "Bailarín de llama azul·Difícil"
  },
  Task_74332_Name = {
    Text = "Razonamiento inverso: evento finalizado"
  },
  Task_74333_Desc = {
    Text = "Completar el Capítulo 2 de la historia de Razonamiento inverso"
  },
  Task_74333_UnlockCondDesc = {
    Text = "Desbloqueado al recibir «Turno par: Puntuación alcance 1200»"
  },
  Task_74334_Desc = {
    Text = "Completa la historia de Razonamiento inverso - Prólogo"
  },
  Task_74335_Desc = {
    Text = "Pasar la historia de Razonamiento inverso - Capítulo 3"
  },
  Task_74335_UnlockCondDesc = {
    Text = "Desbloqueado al recibir «Turno par: Puntuación alcance 2400»"
  },
  Task_74342_Desc = {
    Text = "Juega 25 cartas con personajes de tipo Guardián"
  },
  Task_74343_Desc = {
    Text = "Usa 25 cartas con personajes de la categoría \"Estrella Oscura\""
  },
  Task_74344_Desc = {
    Text = "Usa un personaje bendecido para jugar 25 cartas"
  },
  Task_74345_Desc = {
    Text = "Usa un personaje de tipo Sabiduría para jugar 25 cartas"
  },
  Task_74346_Desc = {
    Text = "Usa un personaje de combate para jugar 25 cartas"
  },
  Task_74375_Desc = {
    Text = "Usa un personaje de combate para jugar 1750 cartas"
  },
  Task_74376_Desc = {
    Text = "Usa un personaje bendecido para jugar 400 cartas"
  },
  Task_74377_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 1225 cartas"
  },
  Task_74378_Desc = {
    Text = "Usa 1.125 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74379_Desc = {
    Text = "Usa 775 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74380_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.775 cartas"
  },
  Task_74381_Desc = {
    Text = "Usa un personaje de combate para jugar 775 cartas"
  },
  Task_74382_Desc = {
    Text = "Usa un personaje de tipo Sabiduría para jugar 700 cartas"
  },
  Task_74383_Desc = {
    Text = "Juega 1875 cartas utilizando personajes de tipo Guardián"
  },
  Task_74384_Desc = {
    Text = "Usa un personaje bendecido para jugar 825 cartas"
  },
  Task_74385_Desc = {
    Text = "Usa un personaje de combate para jugar 1,800 cartas"
  },
  Task_74386_Desc = {
    Text = "Usa un personaje de combate para jugar 1200 cartas"
  },
  Task_74387_Desc = {
    Text = "Usa un personaje bendecido para jugar 775 cartas"
  },
  Task_74388_Desc = {
    Text = "Usa un personaje de tipo inteligencia para jugar 525 cartas"
  },
  Task_74389_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 1600 cartas"
  },
  Task_74390_Desc = {
    Text = "Usa un personaje bendecido para jugar 675 cartas"
  },
  Task_74391_Desc = {
    Text = "Usa un personaje de combate para jugar 1975 cartas"
  },
  Task_74392_Desc = {
    Text = "Juega 1525 cartas utilizando personajes de tipo Guardián"
  },
  Task_74393_Desc = {
    Text = "Usa 1325 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74394_Desc = {
    Text = "Usa 1.550 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74395_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.125 cartas"
  },
  Task_74396_Desc = {
    Text = "Usa 125 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74397_Desc = {
    Text = "Usa 1.600 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74398_Desc = {
    Text = "Usa un personaje bendecido para jugar 650 cartas"
  },
  Task_74399_Desc = {
    Text = "Usa 325 cartas con personajes de la categoría \"Estrella Oscura\""
  },
  Task_74400_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.325 cartas"
  },
  Task_74401_Desc = {
    Text = "Usa un personaje bendecido para jugar 150 cartas"
  },
  Task_74402_Desc = {
    Text = "Usa 50 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74403_Desc = {
    Text = "Usa un personaje bendecido para jugar 2.000 cartas"
  },
  Task_74404_Desc = {
    Text = "Usa un personaje de combate para jugar 850 cartas"
  },
  Task_74405_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.150 cartas"
  },
  Task_74406_Desc = {
    Text = "Usa 150 cartas con personajes de la categoría \"Estrella Oscura\""
  },
  Task_74407_Desc = {
    Text = "Juega 550 cartas con personajes de tipo Guardián"
  },
  Task_74408_Desc = {
    Text = "Usa 800 cartas con personajes de la categoría \"Estrella Maléfica\""
  },
  Task_74409_Desc = {
    Text = "Usa un personaje de combate para jugar 100 cartas"
  },
  Task_74410_Desc = {
    Text = "Juega 1600 cartas utilizando personajes del tipo Guardián"
  },
  Task_74411_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 1300 cartas"
  },
  Task_74412_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.850 cartas"
  },
  Task_74413_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 1525 cartas"
  },
  Task_74414_Desc = {
    Text = "Juega 1425 cartas utilizando personajes de tipo Guardián"
  },
  Task_74415_Desc = {
    Text = "Juega 1275 cartas utilizando personajes de tipo Guardián"
  },
  Task_74416_Desc = {
    Text = "Usa personajes de tipo Sabiduría para jugar 925 cartas"
  },
  Task_74417_Desc = {
    Text = "Juega 800 cartas con personajes de tipo Guardián"
  },
  Task_74418_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 1625 cartas"
  },
  Task_74419_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 1775 cartas"
  },
  Task_74420_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.100 cartas"
  },
  Task_74421_Desc = {
    Text = "Usa 100 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74422_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 1750 cartas"
  },
  Task_74423_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 1125 cartas"
  },
  Task_74424_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 750 cartas"
  },
  Task_74425_Desc = {
    Text = "Usa 1.725 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74426_Desc = {
    Text = "Usa un personaje de combate para jugar 1150 cartas"
  },
  Task_74427_Desc = {
    Text = "Usa un personaje de tipo inteligencia para jugar 175 cartas"
  },
  Task_74428_Desc = {
    Text = "Usa 1.625 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74429_Desc = {
    Text = "Usa un personaje bendecido para jugar 425 cartas"
  },
  Task_74430_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 1700 cartas"
  },
  Task_74431_Desc = {
    Text = "Usa un personaje de combate para jugar 1325 cartas"
  },
  Task_74432_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.225 cartas"
  },
  Task_74433_Desc = {
    Text = "Usa 225 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74434_Desc = {
    Text = "Usa un personaje de combate para jugar 1875 cartas"
  },
  Task_74435_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 725 cartas"
  },
  Task_74436_Desc = {
    Text = "Usa un personaje de tipo Sabiduría para jugar 325 cartas"
  },
  Task_74437_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 1350 cartas"
  },
  Task_74438_Desc = {
    Text = "Juega 1725 cartas utilizando personajes de tipo Guardián"
  },
  Task_74439_Desc = {
    Text = "Usa un personaje de combate para jugar 1375 cartas"
  },
  Task_74440_Desc = {
    Text = "Juega 925 cartas con personajes del tipo Guardián"
  },
  Task_74441_Desc = {
    Text = "Usa 1.950 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74442_Desc = {
    Text = "Usa un personaje de combate para jugar 450 cartas"
  },
  Task_74443_Desc = {
    Text = "Juega 175 cartas utilizando personajes de tipo Guardián"
  },
  Task_74444_Desc = {
    Text = "Usa un personaje de tipo Guardián para jugar 1100 cartas"
  },
  Task_74445_Desc = {
    Text = "Juega 450 cartas con personajes de tipo Guardián"
  },
  Task_74446_Desc = {
    Text = "Usa un personaje de combate para jugar 1225 cartas"
  },
  Task_74447_Desc = {
    Text = "Usa un personaje de tipo Sabiduría para jugar 1475 cartas"
  },
  Task_74448_Desc = {
    Text = "Juega 1250 cartas utilizando personajes del tipo Guardián"
  },
  Task_74449_Desc = {
    Text = "Usa un personaje de tipo inteligencia para jugar 100 cartas"
  },
  Task_74450_Desc = {
    Text = "Usa un personaje de combate para jugar 975 cartas"
  },
  Task_74451_Desc = {
    Text = "Usa un personaje bendecido para jugar 800 cartas"
  },
  Task_74452_Desc = {
    Text = "Usa 1.875 cartas con personajes de la categoría \"Estrella Oscura\""
  },
  Task_74453_Desc = {
    Text = "Usa un personaje de combate para jugar 900 cartas"
  },
  Task_74454_Desc = {
    Text = "Juega 1950 cartas utilizando personajes del tipo Guardián"
  },
  Task_74455_Desc = {
    Text = "Juega 1000 cartas utilizando personajes de tipo Guardián"
  },
  Task_74456_Desc = {
    Text = "Usa un personaje de combate para jugar 1925 cartas"
  },
  Task_74457_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 1825 cartas"
  },
  Task_74458_Desc = {
    Text = "Usa un personaje de combate para jugar 1725 cartas"
  },
  Task_74459_Desc = {
    Text = "Usa 1.500 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74460_Desc = {
    Text = "Usa 1.375 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74461_Desc = {
    Text = "Juega 350 cartas con personajes de tipo Guardián"
  },
  Task_74462_Desc = {
    Text = "Usa 1.975 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74463_Desc = {
    Text = "Juega 625 cartas utilizando personajes del tipo Guardián"
  },
  Task_74464_Desc = {
    Text = "Juega 500 cartas con personajes de tipo Guardián"
  },
  Task_74465_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 1200 cartas"
  },
  Task_74466_Desc = {
    Text = "Usa un personaje de tipo inteligencia para jugar 775 cartas"
  },
  Task_74467_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 975 cartas"
  },
  Task_74468_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 1550 cartas"
  },
  Task_74469_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 2000 cartas"
  },
  Task_74470_Desc = {
    Text = "Usa 1.050 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74471_Desc = {
    Text = "Juega 1700 cartas utilizando personajes del tipo Guardián"
  },
  Task_74472_Desc = {
    Text = "Usa un personaje de combate para jugar 1500 cartas"
  },
  Task_74473_Desc = {
    Text = "Usa un personaje bendecido para jugar 75 cartas"
  },
  Task_74474_Desc = {
    Text = "Usa un personaje bendecido para jugar 550 cartas"
  },
  Task_74475_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 150 cartas"
  },
  Task_74476_Desc = {
    Text = "Usa un personaje de combate para jugar 1575 cartas"
  },
  Task_74477_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 425 cartas"
  },
  Task_74478_Desc = {
    Text = "Juega 950 cartas utilizando personajes del tipo Guardián"
  },
  Task_74479_Desc = {
    Text = "Juega 700 cartas con personajes de tipo Guardián"
  },
  Task_74480_Desc = {
    Text = "Usa un personaje de combate para jugar 1175 cartas"
  },
  Task_74481_Desc = {
    Text = "Usa un personaje de combate para jugar 700 cartas"
  },
  Task_74482_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.275 cartas"
  },
  Task_74483_Desc = {
    Text = "Usa un personaje de tipo inteligencia para jugar 625 cartas"
  },
  Task_74484_Desc = {
    Text = "Usa 275 cartas con personajes de la categoría \"Estrella Caída\""
  },
  Task_74485_Desc = {
    Text = "Juega 1575 cartas utilizando personajes de tipo Guardián"
  },
  Task_74486_Desc = {
    Text = "Juega 1.400 cartas con personajes de tipo Guardián"
  },
  Task_74487_Desc = {
    Text = "Usa un personaje de combate para jugar 1675 cartas"
  },
  Task_74488_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 1075 cartas"
  },
  Task_74489_Desc = {
    Text = "Juega 325 cartas utilizando personajes de tipo Guardián"
  },
  Task_74490_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.025 cartas"
  },
  Task_74491_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 1025 cartas"
  },
  Task_74492_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 1050 cartas"
  },
  Task_74493_Desc = {
    Text = "Juega 600 cartas utilizando personajes del tipo Guardián"
  },
  Task_74494_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 1900 cartas"
  },
  Task_74495_Desc = {
    Text = "Juega 125 cartas utilizando personajes de tipo Guardián"
  },
  Task_74496_Desc = {
    Text = "Usa un personaje de tipo inteligencia para jugar 200 cartas"
  },
  Task_74497_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.575 cartas"
  },
  Task_74498_Desc = {
    Text = "Usa 575 cartas con personajes de la categoría \"Estrella Oscura\""
  },
  Task_74499_Desc = {
    Text = "Usa un personaje de combate para jugar 800 cartas"
  },
  Task_74500_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 1275 cartas"
  },
  Task_74501_Desc = {
    Text = "Juega 1625 cartas utilizando personajes del tipo Guardián"
  },
  Task_74502_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.900 cartas"
  },
  Task_74503_Desc = {
    Text = "Usa un personaje de combate para jugar 1100 cartas"
  },
  Task_74504_Desc = {
    Text = "Usa un personaje de combate para jugar 150 cartas"
  },
  Task_74505_Desc = {
    Text = "Usa un personaje bendecido para jugar 50 cartas"
  },
  Task_74506_Desc = {
    Text = "Usa un personaje de combate para jugar 1025 cartas"
  },
  Task_74507_Desc = {
    Text = "Usa un personaje de combate para jugar 1900 cartas"
  },
  Task_74508_Desc = {
    Text = "Usa un personaje de combate para jugar 675 cartas"
  },
  Task_74509_Desc = {
    Text = "Juega 1925 cartas utilizando personajes del tipo Guardián"
  },
  Task_74510_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 1850 cartas"
  },
  Task_74511_Desc = {
    Text = "Usa 1.250 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74512_Desc = {
    Text = "Usa un personaje de combate para jugar 1950 cartas"
  },
  Task_74513_Desc = {
    Text = "Usa un personaje de combate para jugar 550 cartas"
  },
  Task_74514_Desc = {
    Text = "Usa un personaje de combate para jugar 250 cartas"
  },
  Task_74515_Desc = {
    Text = "Usa 1.525 cartas con personajes de la categoría \"Estrella Oscura\""
  },
  Task_74516_Desc = {
    Text = "Juega 75 cartas utilizando personajes de tipo Guardián"
  },
  Task_74517_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 1150 cartas"
  },
  Task_74518_Desc = {
    Text = "Usa 825 cartas con personajes de la categoría Estrella Oscura"
  },
  Task_74519_Desc = {
    Text = "Juega 50 cartas utilizando personajes del tipo Guardián"
  },
  Task_74520_Desc = {
    Text = "Usa 1.200 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74521_Desc = {
    Text = "Usa un personaje de combate para jugar 1600 cartas"
  },
  Task_74522_Desc = {
    Text = "Usa un personaje de combate para jugar 1125 cartas"
  },
  Task_74523_Desc = {
    Text = "Usa 1.425 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74524_Desc = {
    Text = "Usa un personaje de combate para jugar 225 cartas"
  },
  Task_74525_Desc = {
    Text = "Usa un personaje de tipo inteligencia para jugar 375 cartas"
  },
  Task_74526_Desc = {
    Text = "Juega 1475 cartas utilizando personajes de tipo Guardián"
  },
  Task_74527_Desc = {
    Text = "Usa 100 cartas con un personaje de tipo Guardián"
  },
  Task_74528_Desc = {
    Text = "Usa un personaje de combate para jugar 375 cartas"
  },
  Task_74529_Desc = {
    Text = "Juega 1850 cartas utilizando personajes de tipo Guardián"
  },
  Task_74530_Desc = {
    Text = "Usa un personaje de combate para jugar 350 cartas"
  },
  Task_74531_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.675 cartas"
  },
  Task_74532_Desc = {
    Text = "Usa 675 cartas con personajes de la categoría Estrella Oscura"
  },
  Task_74533_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 1650 cartas"
  },
  Task_74534_Desc = {
    Text = "Usa un personaje de tipo inteligencia para jugar 75 cartas"
  },
  Task_74535_Desc = {
    Text = "Usa un personaje de combate para jugar 50 cartas"
  },
  Task_74536_Desc = {
    Text = "Usa un personaje de combate para jugar 875 cartas"
  },
  Task_74537_Desc = {
    Text = "Juega 1650 cartas utilizando personajes del tipo Guardián"
  },
  Task_74538_Desc = {
    Text = "Usa un personaje bendecido para jugar 250 cartas"
  },
  Task_74539_Desc = {
    Text = "Usa un personaje bendecido para jugar 100 cartas"
  },
  Task_74540_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.075 cartas"
  },
  Task_74541_Desc = {
    Text = "Usa 1.750 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74542_Desc = {
    Text = "Usa un personaje de combate para jugar 750 cartas"
  },
  Task_74543_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 550 cartas"
  },
  Task_74544_Desc = {
    Text = "Usa un personaje de combate para jugar 1450 cartas"
  },
  Task_74545_Desc = {
    Text = "Usa un personaje de combate para jugar 725 cartas"
  },
  Task_74546_Desc = {
    Text = "Usa un personaje de tipo inteligencia para jugar 600 cartas"
  },
  Task_74547_Desc = {
    Text = "Usa un personaje bendecido para jugar 700 cartas"
  },
  Task_74548_Desc = {
    Text = "Juega 1550 cartas utilizando personajes del tipo Guardián"
  },
  Task_74549_Desc = {
    Text = "Usa un personaje bendecido para jugar 850 cartas"
  },
  Task_74550_Desc = {
    Text = "Usa 1.450 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74551_Desc = {
    Text = "Usa un personaje de combate para jugar 1625 cartas"
  },
  Task_74552_Desc = {
    Text = "Usa un personaje de combate para jugar 200 cartas"
  },
  Task_74553_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.525 cartas"
  },
  Task_74554_Desc = {
    Text = "Usa 525 cartas con personajes de la categoría Mala Estrella"
  },
  Task_74555_Desc = {
    Text = "Usa un personaje bendecido para jugar 325 cartas"
  },
  Task_74556_Desc = {
    Text = "Usa un personaje de combate para jugar 1525 cartas"
  },
  Task_74557_Desc = {
    Text = "Usa 375 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74558_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.375 cartas"
  },
  Task_74559_Desc = {
    Text = "Usa un personaje bendecido para jugar 300 cartas"
  },
  Task_74560_Desc = {
    Text = "Usa un personaje bendecido para jugar 225 cartas"
  },
  Task_74561_Desc = {
    Text = "Usa un personaje de combate para jugar 1850 cartas"
  },
  Task_74562_Desc = {
    Text = "Juega 475 cartas utilizando personajes de tipo Guardián"
  },
  Task_74563_Desc = {
    Text = "Usa un personaje bendecido para jugar 600 cartas"
  },
  Task_74564_Desc = {
    Text = "Juega 1375 cartas utilizando personajes de tipo Guardián"
  },
  Task_74565_Desc = {
    Text = "Juega 1450 cartas utilizando personajes del tipo Guardián"
  },
  Task_74566_Desc = {
    Text = "Juega 300 cartas utilizando personajes del tipo Guardián"
  },
  Task_74567_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 950 cartas"
  },
  Task_74568_Desc = {
    Text = "Juega 1200 cartas utilizando personajes del tipo Guardián"
  },
  Task_74569_Desc = {
    Text = "Usa 1.025 cartas con personajes de la categoría \"Estrella Oscura\""
  },
  Task_74570_Desc = {
    Text = "Usa un personaje bendecido para jugar 950 cartas"
  },
  Task_74571_Desc = {
    Text = "Usa un personaje de combate para jugar 1350 cartas"
  },
  Task_74572_Desc = {
    Text = "Juega 525 cartas con personajes de tipo Guardián"
  },
  Task_74573_Desc = {
    Text = "Usa un personaje de combate para jugar 125 cartas"
  },
  Task_74574_Desc = {
    Text = "Usa un personaje bendecido para jugar 475 cartas"
  },
  Task_74575_Desc = {
    Text = "Usa un personaje de tipo inteligencia para jugar 350 cartas"
  },
  Task_74576_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 1175 cartas"
  },
  Task_74577_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 1250 cartas"
  },
  Task_74578_Desc = {
    Text = "Juega 775 cartas con personajes de tipo Guardián"
  },
  Task_74579_Desc = {
    Text = "Juega 400 cartas con personajes de tipo Guardián"
  },
  Task_74580_Desc = {
    Text = "Usa un personaje de combate para jugar 825 cartas"
  },
  Task_74581_Desc = {
    Text = "Usa personajes de tipo Espíritu para jugar 650 cartas"
  },
  Task_74582_Desc = {
    Text = "Usa 1.575 cartas con personajes de la categoría \"Estrella Oscura\""
  },
  Task_74583_Desc = {
    Text = "Usa un personaje bendecido para jugar 350 cartas"
  },
  Task_74584_Desc = {
    Text = "Usa un personaje de combate para jugar 1400 cartas"
  },
  Task_74585_Desc = {
    Text = "Juega 275 cartas con personajes de tipo Guardián"
  },
  Task_74586_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.500 cartas"
  },
  Task_74587_Desc = {
    Text = "Usa 500 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74588_Desc = {
    Text = "Usa un personaje de combate para jugar 1075 cartas"
  },
  Task_74589_Desc = {
    Text = "Usa un personaje bendecido para jugar 625 cartas"
  },
  Task_74590_Desc = {
    Text = "Usa un personaje de combate para jugar 575 cartas"
  },
  Task_74591_Desc = {
    Text = "Usa 850 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74592_Desc = {
    Text = "Juega 650 cartas utilizando personajes del tipo Guardián"
  },
  Task_74593_Desc = {
    Text = "Usa un personaje bendecido para jugar 575 cartas"
  },
  Task_74594_Desc = {
    Text = "Usa un personaje bendecido para jugar 375 cartas"
  },
  Task_74595_Desc = {
    Text = "Juega 225 cartas utilizando personajes del tipo Guardián"
  },
  Task_74596_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 1875 cartas"
  },
  Task_74597_Desc = {
    Text = "Juega 1075 cartas utilizando personajes de tipo Guardián"
  },
  Task_74598_Desc = {
    Text = "Usa un personaje de combate para jugar 1825 cartas"
  },
  Task_74599_Desc = {
    Text = "Usa 1.700 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74600_Desc = {
    Text = "Juega 150 cartas utilizando personajes del tipo Guardián"
  },
  Task_74601_Desc = {
    Text = "Juega 1750 cartas utilizando personajes de tipo Guardián"
  },
  Task_74602_Desc = {
    Text = "Juega 1975 cartas utilizando personajes de tipo Guardián"
  },
  Task_74603_Desc = {
    Text = "Usa 750 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74604_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.750 cartas"
  },
  Task_74605_Desc = {
    Text = "Usa 1.150 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74606_Desc = {
    Text = "Usa 1.475 cartas con personajes de la categoría \"Estrella Oscura\""
  },
  Task_74607_Desc = {
    Text = "Juega 875 cartas utilizando personajes de tipo Guardián"
  },
  Task_74608_Desc = {
    Text = "Usa 725 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74609_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.725 cartas"
  },
  Task_74610_Desc = {
    Text = "Usa 1.800 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74611_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.050 cartas"
  },
  Task_74612_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.925 cartas"
  },
  Task_74613_Desc = {
    Text = "Usa 925 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74614_Desc = {
    Text = "Usa un personaje de tipo Sabiduría para jugar 250 cartas"
  },
  Task_74615_Desc = {
    Text = "Usa personajes de tipo Espíritu para jugar 900 cartas"
  },
  Task_74616_Desc = {
    Text = "Usa 350 cartas con personajes de la categoría \"Estrella Oscura\""
  },
  Task_74617_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.350 cartas"
  },
  Task_74618_Desc = {
    Text = "Usa un personaje bendecido para jugar 125 cartas"
  },
  Task_74619_Desc = {
    Text = "Usa 1.775 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74620_Desc = {
    Text = "Usa 1.925 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74621_Desc = {
    Text = "Usa 1.900 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74622_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 875 cartas"
  },
  Task_74623_Desc = {
    Text = "Juega 250 cartas con personajes de tipo Guardián"
  },
  Task_74624_Desc = {
    Text = "Juega 900 cartas con personajes del tipo Guardián"
  },
  Task_74625_Desc = {
    Text = "Juega 675 cartas utilizando personajes del tipo Guardián"
  },
  Task_74626_Desc = {
    Text = "Juega 1350 cartas utilizando personajes de tipo Guardián"
  },
  Task_74627_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 1450 cartas"
  },
  Task_74628_Desc = {
    Text = "Usa un personaje bendecido para jugar 875 cartas"
  },
  Task_74629_Desc = {
    Text = "Usa un personaje de combate para jugar 1550 cartas"
  },
  Task_74630_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 1000 cartas"
  },
  Task_74631_Desc = {
    Text = "Usa 2.000 cartas con personajes de la categoría Mala Estrella"
  },
  Task_74632_Desc = {
    Text = "Usa un personaje de tipo inteligencia para jugar 675 cartas"
  },
  Task_74633_Desc = {
    Text = "Juega 1025 cartas utilizando personajes de tipo Guardián"
  },
  Task_74634_Desc = {
    Text = "Usa 1.300 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74635_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 1800 cartas"
  },
  Task_74636_Desc = {
    Text = "Juega 1825 cartas utilizando personajes del tipo Guardián"
  },
  Task_74637_Desc = {
    Text = "Usa un personaje de combate para jugar 1700 cartas"
  },
  Task_74638_Desc = {
    Text = "Usa un personaje de combate para jugar 1000 cartas"
  },
  Task_74639_Desc = {
    Text = "Usa un personaje bendecido para jugar 275 cartas"
  },
  Task_74640_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 1100 cartas"
  },
  Task_74641_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.800 cartas"
  },
  Task_74642_Desc = {
    Text = "Usa un personaje de combate para jugar 1475 cartas"
  },
  Task_74643_Desc = {
    Text = "Usa 1.225 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74644_Desc = {
    Text = "Usa un personaje bendecido para jugar 975 cartas"
  },
  Task_74645_Desc = {
    Text = "Usa un personaje de combate para jugar 400 cartas"
  },
  Task_74646_Desc = {
    Text = "Usa un personaje de tipo inteligencia para jugar 800 cartas"
  },
  Task_74647_Desc = {
    Text = "Usa un personaje de tipo Sabiduría para jugar 1925 cartas"
  },
  Task_74648_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 1375 cartas"
  },
  Task_74649_Desc = {
    Text = "Usa un personaje de tipo inteligencia para jugar 400 cartas"
  },
  Task_74650_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.000 cartas"
  },
  Task_74651_Desc = {
    Text = "Usa 700 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74652_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.700 cartas"
  },
  Task_74653_Desc = {
    Text = "Usa 1.075 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74654_Desc = {
    Text = "Usa un personaje de combate para jugar 1050 cartas"
  },
  Task_74655_Desc = {
    Text = "Usa un personaje de combate para jugar 175 cartas"
  },
  Task_74656_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 300 cartas"
  },
  Task_74657_Desc = {
    Text = "Usa 1.000 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74658_Desc = {
    Text = "Usa un personaje de tipo inteligencia para jugar 825 cartas"
  },
  Task_74659_Desc = {
    Text = "Usa un personaje de combate para jugar 600 cartas"
  },
  Task_74660_Desc = {
    Text = "Juega 725 cartas utilizando personajes del tipo Guardián"
  },
  Task_74661_Desc = {
    Text = "Juega 750 cartas con personajes de tipo Guardián"
  },
  Task_74662_Desc = {
    Text = "Usa 1.675 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74663_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 1500 cartas"
  },
  Task_74664_Desc = {
    Text = "Juega 375 cartas con personajes de tipo Guardián"
  },
  Task_74665_Desc = {
    Text = "Juega 1150 cartas utilizando personajes del tipo Guardián"
  },
  Task_74666_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 275 cartas"
  },
  Task_74667_Desc = {
    Text = "Usa un personaje bendecido para jugar 900 cartas"
  },
  Task_74668_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 475 cartas"
  },
  Task_74669_Desc = {
    Text = "Usa 75 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74670_Desc = {
    Text = "Usa un personaje bendecido para jugar 175 cartas"
  },
  Task_74671_Desc = {
    Text = "Juega 1775 cartas utilizando personajes de tipo Guardián"
  },
  Task_74672_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 575 cartas"
  },
  Task_74673_Desc = {
    Text = "Usa un personaje de combate para jugar 500 cartas"
  },
  Task_74674_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 1725 cartas"
  },
  Task_74675_Desc = {
    Text = "Usa un personaje de combate para jugar 950 cartas"
  },
  Task_74676_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 1950 cartas"
  },
  Task_74677_Desc = {
    Text = "Juega 1500 cartas utilizando personajes del tipo Guardián"
  },
  Task_74678_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.975 cartas"
  },
  Task_74679_Desc = {
    Text = "Usa 975 cartas con personajes de la categoría \"Estrella Oscura\""
  },
  Task_74680_Desc = {
    Text = "Usa un personaje de tipo Sabiduría para jugar 1325 cartas"
  },
  Task_74681_Desc = {
    Text = "Usa un personaje de combate para jugar 1775 cartas"
  },
  Task_74682_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 125 cartas"
  },
  Task_74683_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.550 cartas"
  },
  Task_74684_Desc = {
    Text = "Usa un personaje de combate para jugar 2.000 cartas"
  },
  Task_74685_Desc = {
    Text = "Usa 1.275 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74686_Desc = {
    Text = "Usa un personaje bendecido para jugar 525 cartas"
  },
  Task_74687_Desc = {
    Text = "Usa 550 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74688_Desc = {
    Text = "Usa un personaje de combate para jugar 650 cartas"
  },
  Task_74689_Desc = {
    Text = "Usa 875 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74690_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.875 cartas"
  },
  Task_74691_Desc = {
    Text = "Juega 1300 cartas utilizando personajes del tipo Guardián"
  },
  Task_74692_Desc = {
    Text = "Usa 1.100 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74693_Desc = {
    Text = "Juega 2000 cartas utilizando personajes del tipo Guardián"
  },
  Task_74694_Desc = {
    Text = "Usa 1.850 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74695_Desc = {
    Text = "Usa un personaje de combate para jugar 75 cartas"
  },
  Task_74696_Desc = {
    Text = "Usa un personaje de combate para jugar 625 cartas"
  },
  Task_74697_Desc = {
    Text = "Usa un personaje de combate para jugar 1425 cartas"
  },
  Task_74698_Desc = {
    Text = "Juega 1800 cartas utilizando personajes del tipo Guardián"
  },
  Task_74699_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 225 cartas"
  },
  Task_74700_Desc = {
    Text = "Usa un personaje bendecido para jugar 725 cartas"
  },
  Task_74701_Desc = {
    Text = "Juega 1175 cartas utilizando personajes de tipo Guardián"
  },
  Task_74702_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 450 cartas"
  },
  Task_74703_Desc = {
    Text = "Juega 575 cartas con personajes de tipo Guardián"
  },
  Task_74704_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.625 cartas"
  },
  Task_74705_Desc = {
    Text = "Usa 625 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74706_Desc = {
    Text = "Usa 1.350 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74707_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.650 cartas"
  },
  Task_74708_Desc = {
    Text = "Usa 650 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74709_Desc = {
    Text = "Juega 200 cartas utilizando personajes del tipo Guardián"
  },
  Task_74710_Desc = {
    Text = "Juega 1125 cartas utilizando personajes de tipo Guardián"
  },
  Task_74711_Desc = {
    Text = "Usa un personaje de tipo inteligencia para jugar 50 cartas"
  },
  Task_74712_Desc = {
    Text = "Usa 450 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74713_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.250 cartas"
  },
  Task_74714_Desc = {
    Text = "Usa 250 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74715_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.450 cartas"
  },
  Task_74716_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 1675 cartas"
  },
  Task_74717_Desc = {
    Text = "Usa 900 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74718_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 500 cartas"
  },
  Task_74719_Desc = {
    Text = "Juega 1325 cartas utilizando personajes de tipo Guardián"
  },
  Task_74720_Desc = {
    Text = "Usa 425 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74721_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.425 cartas"
  },
  Task_74722_Desc = {
    Text = "Usa un personaje de combate para jugar 1.300 cartas"
  },
  Task_74723_Desc = {
    Text = "Usa personajes bendecidos para jugar 925 cartas"
  },
  Task_74724_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.825 cartas"
  },
  Task_74725_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.175 cartas"
  },
  Task_74726_Desc = {
    Text = "Usa 175 cartas con personajes de la categoría Estrella Oscura"
  },
  Task_74727_Desc = {
    Text = "Usa un personaje bendecido para jugar 750 cartas"
  },
  Task_74728_Desc = {
    Text = "Juega 850 cartas con personajes de tipo Guardián"
  },
  Task_74729_Desc = {
    Text = "Usa un personaje de combate para jugar 1650 cartas"
  },
  Task_74730_Desc = {
    Text = "Usa un personaje de combate para jugar 1275 cartas"
  },
  Task_74731_Desc = {
    Text = "Usa 1.175 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74732_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 1975 cartas"
  },
  Task_74733_Desc = {
    Text = "Usa un personaje de combate para jugar 275 cartas"
  },
  Task_74734_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 1425 cartas"
  },
  Task_74735_Desc = {
    Text = "Juega 1900 cartas utilizando personajes del tipo Guardián"
  },
  Task_74736_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.600 cartas"
  },
  Task_74737_Desc = {
    Text = "Usa 600 cartas con personajes de la categoría \"Estrella Oscura\""
  },
  Task_74738_Desc = {
    Text = "Juega 1050 cartas utilizando personajes de tipo Guardián"
  },
  Task_74739_Desc = {
    Text = "Usa 1.400 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74740_Desc = {
    Text = "Usa un personaje bendecido para jugar 200 cartas"
  },
  Task_74741_Desc = {
    Text = "Usa un personaje bendecido para jugar 500 cartas"
  },
  Task_74742_Desc = {
    Text = "Juega 1225 cartas utilizando personajes del tipo Guardián"
  },
  Task_74743_Desc = {
    Text = "Usa un personaje de combate para jugar 525 cartas"
  },
  Task_74744_Desc = {
    Text = "Usa personajes de la categoría Mala Estrella para jugar 400 cartas"
  },
  Task_74745_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.400 cartas"
  },
  Task_74746_Desc = {
    Text = "Juega 425 cartas con personajes de tipo Guardián"
  },
  Task_74747_Desc = {
    Text = "Usa un personaje de combate para jugar 475 cartas"
  },
  Task_74748_Desc = {
    Text = "Usa 475 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74749_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.475 cartas"
  },
  Task_74750_Desc = {
    Text = "Usa un personaje de combate para jugar 300 cartas"
  },
  Task_74751_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 1575 cartas"
  },
  Task_74752_Desc = {
    Text = "Juega 1675 cartas utilizando personajes del tipo Guardián"
  },
  Task_74753_Desc = {
    Text = "Juega 975 cartas utilizando personajes del tipo Guardián"
  },
  Task_74754_Desc = {
    Text = "Usa un personaje de combate para jugar 1250 cartas"
  },
  Task_74755_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 850 cartas"
  },
  Task_74756_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.200 cartas"
  },
  Task_74757_Desc = {
    Text = "Usa 1.650 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74758_Desc = {
    Text = "Usa personajes de la categoría Mala Estrella para jugar 200 cartas"
  },
  Task_74759_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.950 cartas"
  },
  Task_74760_Desc = {
    Text = "Usa 950 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74761_Desc = {
    Text = "Usa un personaje bendecido para jugar 450 cartas"
  },
  Task_74762_Desc = {
    Text = "Usa un personaje de tipo Inteligencia para jugar 1400 cartas"
  },
  Task_74763_Desc = {
    Text = "Usa un personaje de combate para jugar 325 cartas"
  },
  Task_74764_Desc = {
    Text = "Usa un personaje de combate para jugar 925 cartas"
  },
  Task_74765_Desc = {
    Text = "Usa 1.825 cartas con personajes de la categoría \"Mala Estrella\""
  },
  Task_74766_Desc = {
    Text = "Usa 300 cartas con personajes de la categoría \"Estrella Oscura\""
  },
  Task_74767_Desc = {
    Text = "Usa un personaje bendecido para jugar 1.300 cartas"
  },
  Task_74768_Desc = {
    Text = "Usa un personaje de combate para jugar 425 cartas"
  },
  Task_74769_Desc = {
    Text = "Juega 825 cartas con personajes del tipo Guardián"
  },
  Task_75738_Desc = {
    Text = "Pasar cualquier dificultad de \"Cuerpo Sin Cabeza\""
  },
  Task_75739_Desc = {
    Text = "Superar \"Volver al mar ceniciento\" en cualquier dificultad"
  },
  Task_75740_Desc = {
    Text = "Pasar cualquier dificultad de \"Demonio del pantano\""
  },
  Task_75741_Desc = {
    Text = "Superar cualquier dificultad de \"Caza en la noche lluviosa\""
  },
  Task_75742_Desc = {
    Text = "Pasar cualquier dificultad de \"Es eso y ella\""
  },
  Task_76237_Desc = {
    Text = "Pasar el Capítulo 1 del Capítulo de las Estrellas 1-5 en dificultad difícil"
  },
  Task_76238_Desc = {
    Text = "Pasar el Capítulo Olvidado: Llamada Final \"El final de un largo sueño\""
  },
  Task_76239_Desc = {
    Text = "Pasar el Capítulo 1 del Capítulo de las Estrellas 1-6"
  },
  Task_76240_Desc = {
    Text = "Pasar el Capítulo Olvidado: Llamada Final 9-3 en dificultad difícil"
  },
  Task_76241_Desc = {
    Text = "Pasar el Capítulo Olvidado: Llamada Final \"El final de un largo sueño\" en dificultad difícil"
  },
  Task_76242_Desc = {
    Text = "Pasar el Capítulo Olvidado: Llamada Final \"El final de un largo sueño\""
  },
  Task_76243_Desc = {
    Text = "Pasar el Capítulo 1 del Capítulo de las Estrellas \"Regreso a la ciudad neblinosa\" en dificultad difícil"
  },
  Task_76244_Desc = {
    Text = "Pasar el Capítulo 1 del Capítulo de las Estrellas \"Regreso a la ciudad neblinosa\" en dificultad difícil"
  },
  Task_76245_Desc = {
    Text = "Pasar el Capítulo Olvidado: Llamada Final 9-4"
  },
  Task_76246_Desc = {
    Text = "Pasar el Capítulo 1 del Capítulo de las Estrellas 1-6"
  },
  Task_76247_Desc = {
    Text = "Completa Capítulo de las Estrellas 1-14"
  },
  Task_76248_Desc = {
    Text = "Pasar el Capítulo 1 del Capítulo de las Estrellas 1-5 en dificultad difícil"
  },
  Task_76249_Desc = {
    Text = "Pasar el Capítulo Olvidado: Llamada Final \"El final de un largo sueño\" en dificultad difícil"
  },
  Task_76250_Desc = {
    Text = "Pasar el Capítulo Olvidado: Llamada Final 9-3 en dificultad difícil"
  },
  Task_76251_Desc = {
    Text = "Pasar el Capítulo Olvidado: Llamada Final 9-4"
  },
  Task_76252_Desc = {
    Text = "Completa Capítulo de las Estrellas 1-14"
  },
  Task_76339_Desc = {
    Text = "Superar \"Volver al mar ceniciento\" en cualquier dificultad"
  },
  Task_76340_Desc = {
    Text = "Tienda de bruja · Locura"
  },
  Task_76341_Desc = {
    Text = "Completar \"Caza en la noche lluviosa\" en dificultad locura"
  },
  Task_76342_Desc = {
    Text = "Superar \"Demonio del Pantano\" en dificultad locura"
  },
  Task_76343_Desc = {
    Text = "Pasar cualquier dificultad de \"Es eso y ella\""
  },
  Task_76344_Desc = {
    Text = "El tesoro de la bruja"
  },
  Task_76345_Desc = {
    Text = "En el intercambio de \"Tesoro Espléndido\" obtén 300 artículos"
  },
  Task_76346_Desc = {
    Text = "En el intercambio de \"Tesoro Espléndido\", obtén 150 artículos"
  },
  Task_76347_Desc = {
    Text = "Superar \"Cadáver sin cabeza\" en dificultad locura"
  },
  Task_76348_Desc = {
    Text = "Superar cualquier dificultad de \"Caza en la noche lluviosa\""
  },
  Task_76349_Desc = {
    Text = "Superar \"Eso y ella\" en dificultad locura"
  },
  Task_76350_Desc = {
    Text = "Superar \"Regreso al mar ceniciento\" en dificultad locura"
  },
  Task_76351_Desc = {
    Text = "Obtén 150 artículos en el intercambio de \"Tesoros Exóticos\""
  },
  Task_76352_Desc = {
    Text = "Superar el Registro de Despliegue Especial \"Sombra de la Lluvia\""
  },
  Task_76353_Desc = {
    Text = "Completar todas las misiones de \"La tienda de la Sra. Bruja·Finalizar\""
  },
  Task_76354_Desc = {
    Text = "En el intercambio de \"Tesoros Exóticos\" obtén 300 artículos"
  },
  Task_76355_Desc = {
    Text = "Pasar cualquier dificultad de \"Demonio del pantano\""
  },
  Task_76356_Desc = {
    Text = "En la tienda de intercambio \"Producto ideal para aliviar preocupaciones\" obtén 300 artículos"
  },
  Task_76357_Desc = {
    Text = "Obtén 150 artículos en el intercambio de \"Producto ideal para aliviar preocupaciones\""
  },
  Task_76358_Desc = {
    Text = "Tienda de la Bruja·Finalizar"
  },
  Task_76359_Desc = {
    Text = "Pasar cualquier dificultad de \"Cuerpo Sin Cabeza\""
  },
  Task_77674_Desc = {
    Text = "Logra 10 victorias en esta temporada"
  },
  Task_77674_Name = {
    Text = "10 victorias"
  },
  Task_77675_Desc = {
    Text = "Logra 1 victoria en esta temporada"
  },
  Task_77675_Name = {Text = "1 victoria"},
  Task_77676_Desc = {
    Text = "Logra 3 victorias en esta temporada"
  },
  Task_77676_Name = {
    Text = "3 victorias"
  },
  Task_77677_Desc = {
    Text = "Logra 6 victorias en esta temporada"
  },
  Task_77677_Name = {
    Text = "6 victorias"
  },
  Task_78106_Desc = {
    Text = "Usar a «Órbita - Ramona» para obtener 6 victorias"
  },
  Task_78107_Desc = {
    Text = "Usa a «Mirada de Isarau» para obtener 6 victorias"
  },
  Task_78108_Desc = {
    Text = "Usa a «Firme» para obtener 6 victorias"
  },
  Task_78109_Desc = {
    Text = "Usa a «Erica» para obtener 10 victorias"
  },
  Task_78112_Desc = {
    Text = "Usa a «Lily» para obtener 6 victorias"
  },
  Task_78113_Desc = {
    Text = "Usa «Sueño de una noche de verano» para obtener 6 victorias"
  },
  Task_78114_Desc = {
    Text = "Usa a «Toda ella» para obtener 6 victorias"
  },
  Task_78115_Desc = {
    Text = "Usa a «Helot-catena» para obtener 10 victorias"
  },
  Task_78116_Desc = {
    Text = "Usa a «Ryker» para obtener 10 victorias"
  },
  Task_78117_Desc = {
    Text = "Usar a «Ramona» para lograr 10 victorias"
  },
  Task_78118_Desc = {
    Text = "Usa a «Nymphaea» para obtener 6 victorias"
  },
  Task_78119_Desc = {
    Text = "Usa \"Nombre de Rosa\" para obtener 6 victorias"
  },
  Task_78120_Desc = {
    Text = "Usa a «Agripa» para obtener 6 victorias"
  },
  Task_78122_Desc = {
    Text = "Usa a «Miriam» para obtener 6 victorias"
  },
  Task_78123_Desc = {
    Text = "Usa a «Liz» para lograr 6 victorias"
  },
  Task_78124_Desc = {
    Text = "Usa \"Exilio\" para lograr 6 victorias"
  },
  Task_78125_Desc = {
    Text = "Usa el Favor para obtener 6 victorias"
  },
  Task_78126_Desc = {
    Text = "Usa a «Hombre en el espejo» para obtener 6 victorias"
  },
  Task_78127_Desc = {
    Text = "Usa \"Rompiendo la cadena\" para obtener 6 victorias"
  },
  Task_78128_Desc = {
    Text = "Usa «Camino perdido» para obtener 6 victorias"
  },
  Task_78129_Desc = {
    Text = "Usa a «Tinkter» para obtener 6 victorias"
  },
  Task_78130_Desc = {
    Text = "Usa «Momento de reunión» para obtener 6 victorias"
  },
  Task_78131_Desc = {
    Text = "Usar a «Pandia» para lograr 6 victorias"
  },
  Task_78132_Desc = {
    Text = "Usa a «Salvador» para obtener 10 victorias"
  },
  Task_78133_Desc = {
    Text = "Usa «Sueño del mar» para obtener 6 victorias"
  },
  Task_78134_Desc = {
    Text = "Usa a «La Puerta de la Verdad» para obtener 6 victorias"
  },
  Task_78135_Desc = {
    Text = "Usa a «Locura» para obtener 6 victorias"
  },
  Task_78137_Desc = {
    Text = "Usa a «Aleta dolorida» para obtener 6 victorias"
  },
  Task_78138_Desc = {
    Text = "Consigue 10 victorias utilizando a «Helot»"
  },
  Task_78139_Desc = {Text = "Despertado"},
  Task_78140_Desc = {
    Text = "Usa a \"24\" para obtener 6 victorias"
  },
  Task_78141_Desc = {
    Text = "Usa a «Casiah» para obtener 6 victorias"
  },
  Task_78142_Desc = {
    Text = "Usar \"Tawil\" para obtener 6 victorias"
  },
  Task_78143_Desc = {
    Text = "Usar a «Goliath» para obtener 6 victorias"
  },
  Task_78144_Desc = {
    Text = "Usa a «24» para obtener 10 victorias"
  },
  Task_78145_Desc = {
    Text = "Usa la «Tableta divina» para obtener 6 victorias"
  },
  Task_78146_Desc = {
    Text = "Usa «Réquiem Eterno» para obtener 6 victorias"
  },
  Task_78147_Desc = {
    Text = "Usa \"Castigo\" para obtener 6 victorias"
  },
  Task_78148_Desc = {
    Text = "Usa «Llegada de Milagro» para obtener 6 victorias"
  },
  Task_78149_Desc = {
    Text = "Usa «Verso final de la carta poética» para obtener 6 victorias"
  },
  Task_78150_Desc = {
    Text = "Usa la «Muñeca que cae en el vacío» para obtener 6 victorias"
  },
  Task_78151_Desc = {
    Text = "Usa \"Banquete Silencioso\" para obtener 6 victorias"
  },
  Task_78152_Desc = {
    Text = "Usa \"Poder del piadoso\" para obtener 6 victorias"
  },
  Task_78153_Desc = {
    Text = "Usar «Tulu» para obtener 10 victorias"
  },
  Task_78154_Desc = {
    Text = "Usa «Determinación del bacalao plateado» para obtener 6 victorias"
  },
  Task_78155_Desc = {
    Text = "Usa a «Avaricia» para obtener 6 victorias"
  },
  Task_78159_Desc = {
    Text = "Usa a «Mingwu» para obtener 6 victorias"
  },
  Task_78160_Desc = {
    Text = "Usa la «Verdadera forma de la niebla gris» para obtener 6 victorias"
  },
  Task_78161_Desc = {
    Text = "Usa «Festín sangriento» para obtener 6 victorias"
  },
  Task_78162_Desc = {
    Text = "Usa a «Bígaro» para obtener 6 victorias"
  },
  Task_78163_Desc = {
    Text = "Usa el «Millón de miradas amorosas» para obtener 6 victorias"
  },
  Task_78164_Desc = {
    Text = "Usa los «Susurros» para obtener 6 victorias"
  },
  Task_78166_Desc = {
    Text = "Consigue 6 victorias con \"Muñeca\""
  },
  Task_78168_Desc = {
    Text = "Usar a «Agrippa» para obtener 10 victorias"
  },
  Task_78169_Desc = {
    Text = "Usar a \"Lotan\" para conseguir 10 victorias"
  },
  Task_78170_Desc = {
    Text = "Usa a «Goliath» para obtener 10 victorias"
  },
  Task_78171_Desc = {
    Text = "Usa «Sumergido en carmesí» para obtener 6 victorias"
  },
  Task_78172_Desc = {
    Text = "Usar a «Pandia» para lograr 10 victorias"
  },
  Task_78173_Desc = {
    Text = "Usa \"Fábula de la gula\" para obtener 6 victorias"
  },
  Task_78174_Desc = {
    Text = "Usa \"Ruleta del destino\" para obtener 6 victorias"
  },
  Task_78175_Desc = {
    Text = "Usa «Cortar y herir» para obtener 6 victorias"
  },
  Task_78176_Desc = {
    Text = "Usa el «Canto del Rey divino» para obtener 6 victorias"
  },
  Task_78177_Desc = {
    Text = "Consigue 10 victorias usando a \"Fusión·muñeca\""
  },
  Task_78178_Desc = {
    Text = "Usar a «Leigh» para obtener 6 victorias"
  },
  Task_78179_Desc = {
    Text = "Rueda del destino"
  },
  Task_78180_Desc = {
    Text = "Consigue 6 victorias utilizando a «Helot»"
  },
  Task_78181_Desc = {
    Text = "Usa \"Memorias de una noche de invierno\" para obtener 6 victorias"
  },
  Task_78182_Desc = {
    Text = "Usa «Dominio del gigante» para obtener 6 victorias"
  },
  Task_78183_Desc = {
    Text = "Consigue 10 victorias usando a «Daffodil»"
  },
  Task_78184_Desc = {
    Text = "Usa «Vela de Timón» para obtener 6 victorias"
  },
  Task_78185_Desc = {
    Text = "Usa a «Ryker» para obtener 6 victorias"
  },
  Task_78186_Desc = {
    Text = "Consigue 6 victorias utilizando a «Desmayo»"
  },
  Task_78187_Desc = {
    Text = "Usa la «Mano del Olvido» para lograr 6 victorias"
  },
  Task_78188_Desc = {
    Text = "Usa a «Thais» para obtener 6 victorias"
  },
  Task_78189_Desc = {
    Text = "Usar a «Nymphaea» para obtener 10 victorias"
  },
  Task_78190_Desc = {
    Text = "Usar a \"Wanda\" para obtener 6 victorias"
  },
  Task_78192_Desc = {
    Text = "Usa a «Nautila» para obtener 6 victorias"
  },
  Task_78193_Desc = {
    Text = "Consigue 6 victorias utilizando a «Aigis»"
  },
  Task_78194_Desc = {
    Text = "Consigue 6 victorias utilizando a «Factor incalculable»"
  },
  Task_78196_Desc = {
    Text = "Usa «Mandato de la Reina» para obtener 6 victorias"
  },
  Task_78197_Desc = {
    Text = "Usa a «Aureta» para obtener 6 victorias"
  },
  Task_78198_Desc = {
    Text = "Usar a «Órbita - Ramona» para lograr 10 victorias"
  },
  Task_78199_Desc = {
    Text = "Usa \"Acechar en la Oscuridad\" para obtener 6 victorias"
  },
  Task_78200_Desc = {
    Text = "Consigue 6 victorias utilizando a «Helot-catena»"
  },
  Task_78201_Desc = {
    Text = "Usa «Superar el dolor» para obtener 6 victorias"
  },
  Task_78202_Desc = {
    Text = "Usa a «Espada de Gigante» para obtener 6 victorias"
  },
  Task_78203_Desc = {
    Text = "Usar a «Alva» para obtener 10 victorias"
  },
  Task_78204_Desc = {
    Text = "Usa «Punto crítico» para obtener 6 victorias"
  },
  Task_78205_Desc = {
    Text = "Usa a «Muerte de la Sra. Coral» para obtener 6 victorias"
  },
  Task_78206_Desc = {
    Text = "Usa a «La única semilla» para obtener 6 victorias"
  },
  Task_78208_Desc = {
    Text = "Usa la «Canción de cuna devoradora» para obtener 6 victorias"
  },
  Task_78209_Desc = {
    Text = "Usa a «Para mi amigo» para obtener 6 victorias"
  },
  Task_78210_Desc = {
    Text = "Usa \"Concentración mental\" para obtener 6 victorias"
  },
  Task_78212_Desc = {
    Text = "Usa a «Síndrome de Memoria» para obtener 6 victorias"
  },
  Task_78213_Desc = {
    Text = "Consigue 6 victorias utilizando a «Daffodil»"
  },
  Task_78214_Desc = {
    Text = "Consigue 6 victorias utilizando a «Cuando las montañas de nieve se derritan»"
  },
  Task_78216_Desc = {
    Text = "Consigue 6 victorias utilizando a «Esperanza»"
  },
  Task_78217_Desc = {
    Text = "Usa \"Noche polar y amanecer\" para obtener 6 victorias"
  },
  Task_78218_Desc = {
    Text = "Usa a «Murphy» para obtener 10 victorias"
  },
  Task_78219_Desc = {
    Text = "Usa «Intercambio desigual» para obtener 6 victorias"
  },
  Task_78220_Desc = {
    Text = "Usa «El tesoro de Aurita» para obtener 6 victorias"
  },
  Task_78221_Desc = {
    Text = "Usar a «Aigis» para lograr 10 victorias"
  },
  Task_78223_Desc = {
    Text = "Usa \"Bastón del noble\" para obtener 6 victorias"
  },
  Task_78224_Desc = {
    Text = "Usa «Mar de deseo» para obtener 6 victorias"
  },
  Task_78225_Desc = {
    Text = "Consigue 6 victorias utilizando a «Uvhash»"
  },
  Task_78226_Desc = {
    Text = "Usa a «Miriam» para obtener 10 victorias"
  },
  Task_78227_Desc = {
    Text = "Usar a «Ramona» para lograr 6 victorias"
  },
  Task_78228_Desc = {
    Text = "Usa el «Corazón de un caballero» para obtener 6 victorias"
  },
  Task_78229_Desc = {
    Text = "Consigue 6 victorias con \"Fusión·muñeca\""
  },
  Task_78230_Desc = {
    Text = "Usa la «Colección extremadamente valiosa» para obtener 6 victorias"
  },
  Task_78231_Desc = {
    Text = "Usa «Mochila de aventura» para obtener 6 victorias"
  },
  Task_78232_Desc = {
    Text = "Usa el Favor para lograr 6 victorias"
  },
  Task_78233_Desc = {
    Text = "Usa a \"Alva\" para obtener 6 victorias"
  },
  Task_78234_Desc = {
    Text = "Usa a «Último Juramento» para obtener 6 victorias"
  },
  Task_78235_Desc = {
    Text = "Usa a «Horla» para obtener 6 victorias"
  },
  Task_78236_Desc = {
    Text = "Usa «En la tormenta» para obtener 6 victorias"
  },
  Task_78237_Desc = {
    Text = "Consigue 10 victorias con \"Muñeca\""
  },
  Task_78238_Desc = {
    Text = "Usa «Más allá de la muerte» para obtener 6 victorias"
  },
  Task_78239_Desc = {
    Text = "Usa a «Bestia celestial» para obtener 6 victorias"
  },
  Task_78240_Desc = {
    Text = "Usa «Sangre y arena rugientes» para obtener 6 victorias"
  },
  Task_78241_Desc = {
    Text = "Usa a «Mirada al lago» para obtener 6 victorias"
  },
  Task_78242_Desc = {
    Text = "Usa a «Jenkin» para obtener 10 victorias"
  },
  Task_78243_Desc = {Text = "Posse"},
  Task_78244_Desc = {
    Text = "Usa a «Descendiente Pálido» para obtener 6 victorias"
  },
  Task_78245_Desc = {
    Text = "Usa a «Caecus» para obtener 6 victorias"
  },
  Task_78246_Desc = {
    Text = "Usa a «Hamlin» para obtener 6 victorias"
  },
  Task_78247_Desc = {
    Text = "Usa a «Horla» para obtener 10 victorias"
  },
  Task_78248_Desc = {
    Text = "Usa \"Núcleo de fusión\" para obtener 6 victorias"
  },
  Task_78249_Desc = {
    Text = "Usa a «Delirio» para obtener 6 victorias"
  },
  Task_78250_Desc = {
    Text = "Usa \"Nacimiento oculto\" para obtener 6 victorias"
  },
  Task_78251_Desc = {
    Text = "Usar a «Aureta» para obtener 10 victorias"
  },
  Task_78252_Desc = {
    Text = "Usar a «Murphy» para obtener 6 victorias"
  },
  Task_78253_Desc = {
    Text = "Usa a «El propósito de la plata pura» para obtener 6 victorias"
  },
  Task_78254_Desc = {
    Text = "Usa a \"Tulu\" para obtener 6 victorias"
  },
  Task_78255_Desc = {
    Text = "Usa a «Shan» para obtener 6 victorias"
  },
  Task_78256_Desc = {
    Text = "Usa a «Jenkin» para obtener 6 victorias"
  },
  Task_78257_Desc = {
    Text = "Usa a «Bígaro» para obtener 10 victorias"
  },
  Task_78258_Desc = {
    Text = "Usa a «Wanda» para obtener 10 victorias"
  },
  Task_78261_Desc = {
    Text = "Usa \"Retroceso del tiempo\" para obtener 6 victorias"
  },
  Task_78262_Desc = {
    Text = "Usa «Victoria de la rosa» para obtener 6 victorias"
  },
  Task_78263_Desc = {
    Text = "Consigue 10 victorias con \"Ogier\""
  },
  Task_78264_Desc = {
    Text = "Usa a «Falos» para obtener 6 victorias"
  },
  Task_78265_Desc = {
    Text = "Usa a «Fient» para obtener 10 victorias"
  },
  Task_78266_Desc = {
    Text = "Usar a «Hamlin» para obtener 10 victorias"
  },
  Task_78267_Desc = {
    Text = "Usa \"Alimentación Compasiva\" para obtener 6 victorias"
  },
  Task_78269_Desc = {
    Text = "Usa \"Análisis de la muerte\" para obtener 6 victorias"
  },
  Task_78270_Desc = {
    Text = "Usa \"Maduración\" para conseguir 6 victorias"
  },
  Task_78272_Desc = {
    Text = "Usa «La información es vida» para obtener 6 victorias"
  },
  Task_78273_Desc = {
    Text = "Usa a «Abrazo corrosivo» para obtener 6 victorias"
  },
  Task_78274_Desc = {
    Text = "Usar a «Sanga» para lograr 10 victorias"
  },
  Task_78275_Desc = {
    Text = "Usa «Sueño bajo el Glaciar» para obtener 6 victorias"
  },
  Task_78276_Desc = {
    Text = "Usa a «Erica» para obtener 6 victorias"
  },
  Task_78277_Desc = {
    Text = "Usa \"La Rueda Oculta\" para obtener 6 victorias"
  },
  Task_78278_Desc = {
    Text = "Usar «Magia de 35 mm» para obtener 6 victorias"
  },
  Task_78279_Desc = {
    Text = "Usa la «Voz en la mente» para obtener 6 victorias"
  },
  Task_78280_Desc = {
    Text = "Usa «Hora de la suerte» para obtener 6 victorias"
  },
  Task_78281_Desc = {
    Text = "Usar a «Karen» para obtener 10 victorias"
  },
  Task_78282_Desc = {
    Text = "Usa \"Tawil\" para obtener 10 victorias"
  },
  Task_78283_Desc = {
    Text = "Usa a «Uvhash» para obtener 10 victorias"
  },
  Task_78284_Desc = {
    Text = "Usa a «Liz» para obtener 10 victorias"
  },
  Task_78286_Desc = {
    Text = "Usa la «Barrera del corazón» para obtener 6 victorias"
  },
  Task_78287_Desc = {
    Text = "Usar a «Casiah» para obtener 10 victorias"
  },
  Task_78288_Desc = {
    Text = "Usa \"Reversión de abominación\" para obtener 6 victorias"
  },
  Task_78289_Desc = {
    Text = "Usa «Interpretación sin fin» para obtener 6 victorias"
  },
  Task_78290_Desc = {
    Text = "Usa \"Maldición amarga\" para obtener 6 victorias"
  },
  Task_78291_Desc = {
    Text = "Usa a «Celeste» para obtener 10 victorias"
  },
  Task_78292_Desc = {
    Text = "Usa «Lugar inexistente» para obtener 6 victorias"
  },
  Task_78294_Desc = {
    Text = "Usar a «Tintura» para obtener 10 victorias"
  },
  Task_78295_Desc = {
    Text = "Usa a «Faros» para obtener 10 victorias"
  },
  Task_78296_Desc = {
    Text = "Usa a «Lily» para obtener 10 victorias"
  },
  Task_78297_Desc = {
    Text = "Usa \"Eterno Momentáneo\" para obtener 6 victorias"
  },
  Task_78298_Desc = {
    Text = "Usa \"Activación\" para obtener 6 victorias"
  },
  Task_78299_Desc = {
    Text = "Usar a «Nautila» para obtener 10 victorias"
  },
  Task_78301_Desc = {
    Text = "Usa a «Salvador» para obtener 6 victorias"
  },
  Task_78303_Desc = {
    Text = "Usa \"Chupar\" para obtener 6 victorias"
  },
  Task_78304_Desc = {
    Text = "Usar a «Caecus» para lograr 10 victorias"
  },
  Task_78305_Desc = {
    Text = "Usa a «Ogier» para obtener 6 victorias"
  },
  Task_78306_Desc = {
    Text = "Usa «Deber» para obtener 6 victorias"
  },
  Task_78307_Desc = {
    Text = "Usa a «Sorel» para conseguir 10 victorias"
  },
  Task_78308_Desc = {
    Text = "Usa el «Espectáculo de magia feliz» para obtener 6 victorias"
  },
  Task_78309_Desc = {
    Text = "Usa «Percepción» para obtener 6 victorias"
  },
  Task_78310_Desc = {
    Text = "Consigue 6 victorias utilizando a «Celeste»"
  },
  Task_78313_Desc = {
    Text = "Usa \"Emerger\" para obtener 6 victorias"
  },
  Task_78314_Desc = {
    Text = "Usa a «Leigh» para obtener 10 victorias"
  },
  Task_78315_Desc = {
    Text = "Usa \"Canción encadenada\" para obtener 6 victorias"
  },
  Task_78316_Desc = {
    Text = "Usa a «Sorel» para lograr 6 victorias"
  },
  Task_78317_Desc = {
    Text = "Usar a \"Karen\" para obtener 6 victorias"
  },
  Task_78318_Desc = {
    Text = "Jugar una carta"
  },
  Task_78319_Desc = {
    Text = "Usa a \"Lotan\" para obtener 6 victorias"
  },
  Task_78320_Desc = {
    Text = "Usa \"Regalo del Decaimiento\" para obtener 6 victorias"
  },
  Task_78321_Desc = {
    Text = "Usa a «Thais» para obtener 10 victorias"
  },
  Task_78322_Desc = {
    Text = "Usa la «Espiral de Memoria» para obtener 6 victorias"
  },
  Task_78326_Desc = {
    Text = "La afinidad de Ketegula alcanza el nivel 10"
  },
  Task_78327_Desc = {
    Text = "La afinidad de Aforgamon alcanza el nivel 10"
  },
  Task_78328_Desc = {
    Text = "La afinidad de Pólux alcanza el nivel 10"
  },
  Task_78329_Desc = {
    Text = "La afinidad de Buitre alcanza el nivel 10"
  },
  Task_78332_Desc = {
    Text = "La afinidad de Lantigos alcanza el nivel 10"
  },
  Task_78333_Desc = {
    Text = "La afinidad de Karab alcanza el nivel 10"
  },
  Task_78334_Desc = {
    Text = "La afinidad de Kepersant alcanza el nivel 10"
  },
  Task_78336_Desc = {
    Text = "La tasa de sincronización de Arachne alcanza el nivel 10"
  },
  Task_78338_Desc = {
    Text = "La afinidad del faraón negro alcanza el nivel 10"
  },
  Task_78339_Desc = {
    Text = "La afinidad con el pájaro Shatako alcanza el nivel 10"
  },
  Task_78340_Desc = {
    Text = "La afinidad de Pickman alcanza el nivel 10"
  },
  Task_78341_Desc = {
    Text = "La afinidad de Clementine alcanza el nivel 10"
  },
  Task_78342_Desc = {
    Text = "La afinidad de Castor alcanza el nivel 10"
  },
  Task_78366_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78367_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78368_Desc = {
    Text = "Despierta 6 al obtener a Shatako"
  },
  Task_78368_Name = {
    Text = "Despierta 6 al obtener a Shatako"
  },
  Task_78368_UnlockCondDesc = {
    Text = "Actividad @despertador Shartak pájaro Paquete de Iluminación 2"
  },
  Task_78369_Desc = {
    Text = "Obtener Ketigula al iluminar 6"
  },
  Task_78369_Name = {
    Text = "Obtener Ketigula al iluminar 6"
  },
  Task_78369_UnlockCondDesc = {
    Text = "Actividad @despertador Catigura Paquete de Iluminación 2"
  },
  Task_78370_Desc = {
    Text = "Despierta 2 al obtener a Shantak"
  },
  Task_78370_Name = {
    Text = "Despierta 2 al obtener a Shantak"
  },
  Task_78370_UnlockCondDesc = {
    Text = "Actividad @despertador Shartak pájaro Paquete de Iluminación 2"
  },
  Task_78371_Desc = {
    Text = "Despierta 2 al obtener a Ketigula"
  },
  Task_78371_Name = {
    Text = "Obtén Ketigula cuando iluminas 2"
  },
  Task_78371_UnlockCondDesc = {
    Text = "Actividad @despertador Katigura Paquete de Iluminación 2"
  },
  Task_78372_Desc = {
    Text = "Despierta 2 al obtener a Pólux"
  },
  Task_78372_Name = {
    Text = "Despierta 2 al obtener a Pólux"
  },
  Task_78372_UnlockCondDesc = {
    Text = "Actividad @Despertador Pollux Paquete de Iluminación 2"
  },
  Task_78373_Desc = {
    Text = "Despierta 6 al obtener a Pólux"
  },
  Task_78373_Name = {
    Text = "Despierta 6 al obtener a Pólux"
  },
  Task_78373_UnlockCondDesc = {
    Text = "Actividad @despertador Pollux Paquete de Iluminación 2"
  },
  Task_78375_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78379_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78380_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78382_Desc = {
    Text = "Obtén Arachne al Despertar Espiritual 6"
  },
  Task_78382_Name = {
    Text = "Obtén Arachne al Despertar Espiritual 6"
  },
  Task_78382_UnlockCondDesc = {
    Text = "Evento@DespertadoArachneDespertar EspiritualPaquete 2"
  },
  Task_78383_Desc = {
    Text = "Obtención de Arachne al Despertar Espiritual 2"
  },
  Task_78383_Name = {
    Text = "Obtención de Arachne al Despertar Espiritual 2"
  },
  Task_78383_UnlockCondDesc = {
    Text = "Evento@DespertadoArachneDespertar EspiritualPaquete 2"
  },
  Task_78384_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78385_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78390_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78391_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78394_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78395_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78396_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78397_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78400_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78401_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78402_Desc = {
    Text = "Despierta 6 al obtener a Pickman"
  },
  Task_78402_Name = {
    Text = "Despierta 6 al obtener a Pickman"
  },
  Task_78402_UnlockCondDesc = {
    Text = "Evento @Despertador Pickman Paquete de Iluminación 2"
  },
  Task_78403_Desc = {
    Text = "Despierta 2 al obtener a Pickman"
  },
  Task_78403_Name = {
    Text = "Despierta 2 al obtener a Pickman"
  },
  Task_78403_UnlockCondDesc = {
    Text = "Evento @Despertador Pickman Paquete de Iluminación 2"
  },
  Task_78404_Desc = {
    Text = "Despierta 2 al obtener a Castor"
  },
  Task_78404_Name = {
    Text = "Despierta 2 al obtener a Castor"
  },
  Task_78404_UnlockCondDesc = {
    Text = "Actividad @despertador Castor Paquete de Iluminación 2"
  },
  Task_78405_Desc = {
    Text = "Despierta 6 al obtener a Castor"
  },
  Task_78405_Name = {
    Text = "Despierta 6 al obtener a Castor"
  },
  Task_78405_UnlockCondDesc = {
    Text = "Actividad @despertador Castor Paquete de Iluminación 2"
  },
  Task_78409_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78415_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78416_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78418_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78419_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78421_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78423_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78424_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78426_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78429_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78430_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78431_Desc = {
    Text = "Despierta 2 al obtener a Carabú"
  },
  Task_78431_Name = {
    Text = "Despierta 2 al obtener a Carabu"
  },
  Task_78431_UnlockCondDesc = {
    Text = "Actividad @despertador Carabú Paquete de Iluminación 2"
  },
  Task_78432_Desc = {
    Text = "Despierta 6 al obtener a Carabú"
  },
  Task_78432_Name = {
    Text = "Despierta 6 al obtener a Carabú"
  },
  Task_78432_UnlockCondDesc = {
    Text = "Actividad @despertador Carabú Paquete de Iluminación 2"
  },
  Task_78435_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78436_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78437_Desc = {
    Text = "Despierta 2 al obtener a Afrogemon"
  },
  Task_78437_Name = {
    Text = "Despierta 2 al obtener a Afrogemon"
  },
  Task_78437_UnlockCondDesc = {
    Text = "Actividad @despertador Afargomon Paquete de Iluminación 2"
  },
  Task_78438_Desc = {
    Text = "Despierta 2 al obtener a Clementine"
  },
  Task_78438_Name = {
    Text = "Despierta 2 al obtener a Clementine"
  },
  Task_78438_UnlockCondDesc = {
    Text = "Actividad @Despertador Clementine Paquete de Iluminación 2"
  },
  Task_78440_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78441_Desc = {
    Text = "Despierta 6 al obtener a Clementine"
  },
  Task_78441_Name = {
    Text = "Despierta 6 al obtener a Clementine"
  },
  Task_78441_UnlockCondDesc = {
    Text = "Actividad @Despertador Clementine Paquete de Iluminación 2"
  },
  Task_78446_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78447_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78449_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78450_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78451_Desc = {
    Text = "Despierta 2 al obtener al Faraón Negro"
  },
  Task_78451_Name = {
    Text = "Despierta 2 al obtener al Faraón Negro"
  },
  Task_78451_UnlockCondDesc = {
    Text = "Actividad @despertador Faraón Negro Paquete de Iluminación 2"
  },
  Task_78453_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78458_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78459_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78460_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78466_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78468_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78470_Desc = {
    Text = "Despierta 6 al obtener al Faraón Negro"
  },
  Task_78470_Name = {
    Text = "Despierta 6 al obtener al Faraón Negro"
  },
  Task_78470_UnlockCondDesc = {
    Text = "Actividad @despertador Faraón Negro Paquete de Iluminación 2"
  },
  Task_78476_Desc = {
    Text = "Despierta 6 al obtener a Lantigos"
  },
  Task_78476_Name = {
    Text = "Despierta 6 al obtener a Lantigos"
  },
  Task_78476_UnlockCondDesc = {
    Text = "Actividad @despertador Lantigos Paquete de Iluminación 2"
  },
  Task_78477_Desc = {
    Text = "Despierta 2 al obtener a Lantigos"
  },
  Task_78477_Name = {
    Text = "Despierta 2 al obtener a Lantigos"
  },
  Task_78477_UnlockCondDesc = {
    Text = "Actividad @Despertador Lantigos Paquete de Iluminación 2"
  },
  Task_78481_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78483_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78484_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78485_Desc = {
    Text = "Despierta 2 al obtener al buitre"
  },
  Task_78485_Name = {
    Text = "Despierta 2 al obtener a Buitre"
  },
  Task_78485_UnlockCondDesc = {
    Text = "Actividad @Despertador Buitre Paquete de Iluminación 2"
  },
  Task_78486_Desc = {
    Text = "Despierta 6 al obtener a Buitre"
  },
  Task_78486_Name = {
    Text = "Despierta 6 al obtener a Buitre"
  },
  Task_78486_UnlockCondDesc = {
    Text = "Actividad @despertador Buitre Paquete de Iluminación 2"
  },
  Task_78487_Desc = {
    Text = "Despierta 6 al obtener a Afrogemon"
  },
  Task_78487_Name = {
    Text = "Despierta 6 al obtener a Afrogemon"
  },
  Task_78487_UnlockCondDesc = {
    Text = "Actividad @despertador Afargomon Paquete de Iluminación 2"
  },
  Task_78488_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78489_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78492_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78493_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78495_Desc = {
    Text = "Despierta 6 al obtener a Cuphantes"
  },
  Task_78495_Name = {
    Text = "Despierta 6 al obtener a Cuphantes"
  },
  Task_78495_UnlockCondDesc = {
    Text = "Actividad @despertador Kepersang Paquete de Iluminación 2"
  },
  Task_78496_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78497_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78499_Desc = {
    Text = "Despierta 2 al obtener a Cuphantes"
  },
  Task_78499_Name = {
    Text = "Despierta 2 al obtener a Cuphantes"
  },
  Task_78499_UnlockCondDesc = {
    Text = "Actividad @despertador Kepersang Paquete de Iluminación 2"
  },
  Task_78573_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78574_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78576_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78577_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78599_Desc = {
    Text = "Gana la batalla final en 13 turnos"
  },
  Task_78599_Name = {
    Text = "Gana la batalla final en 13 turnos"
  },
  Task_78600_Desc = {
    Text = "Gana la Batalla Final en 14 turnos"
  },
  Task_78600_Name = {
    Text = "Gana la Batalla Final en 14 turnos"
  },
  Task_78718_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 2 veces en \"Codificación de Memoria\""
  },
  Task_78719_Desc = {
    Text = "Usa un Despertado del reino del caos para ganar 2 veces en «Codificación de Memoria»"
  },
  Task_78720_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 2 veces en \"Codificación de Memoria\""
  },
  Task_78721_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 2 veces en \"Codificación de Memoria\""
  },
  Task_78723_Desc = {
    Text = "Murmuró el insecto en la oscuridad II"
  },
  Task_78724_Desc = {
    Text = "Zumbido de insectos en la marea oscura I"
  },
  Task_78725_Desc = {
    Text = "Murmullo de Insectos en la Oscuridad VII"
  },
  Task_78726_Desc = {
    Text = "Murmullo de insectos en la oscuridad V"
  },
  Task_78727_Desc = {
    Text = "Murmullo Oscuro de Insectos · Gratis"
  },
  Task_78728_Desc = {
    Text = "Zumbido en las profundidades VI"
  },
  Task_78729_Desc = {
    Text = "Murmuró el insecto en la oscuridad III"
  },
  Task_78730_Desc = {
    Text = "Murmullo de insectos en la oscuridad IV"
  },
  Task_78763_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78764_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78766_Desc = {
    Text = "Obtener Origen Dama del Mar Profundo al iluminar 2"
  },
  Task_78766_Name = {
    Text = "Obtener Origen Dama del Mar Profundo al iluminar 2"
  },
  Task_78766_UnlockCondDesc = {
    Text = "Actividad @despertador Génesis Mar Profundo Señora Paquete de Iluminación 2"
  },
  Task_78767_Desc = {
    Text = "Obtener Origen Dama del Mar Profundo al iluminar 6"
  },
  Task_78767_Name = {
    Text = "Obtener Origen Dama del Mar Profundo al iluminar 6"
  },
  Task_78767_UnlockCondDesc = {
    Text = "Actividad @despertador Génesis Mar Profundo Señora Paquete de Iluminación 2"
  },
  Task_78768_Desc = {
    Text = "El nivel de afinidad de la Dama del Mar Profundo primordial alcanza el 10"
  },
  Task_78769_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_78770_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_79259_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_79259_Name = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_79283_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_79283_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_79284_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_79284_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_79285_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_79285_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_79286_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_79286_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_79287_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_79287_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_79288_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_79288_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_79289_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_79289_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_79290_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_79290_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_79291_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_79291_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_79292_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_79292_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_79304_Desc = {
    Text = "Usar «Encuentro Puro» para obtener 1 victoria"
  },
  Task_79305_Desc = {
    Text = "Consigue 1 victoria utilizando \"Sol del ocaso\""
  },
  Task_79306_Desc = {
    Text = "Usa \"Plaga de nulidad\" para obtener 1 victoria"
  },
  Task_79307_Desc = {
    Text = "Usa \"Girar, Girar\" para obtener 6 victorias"
  },
  Task_79308_Desc = {
    Text = "Usar la «Sabiduría de las ratas» para obtener 1 victoria"
  },
  Task_79309_Desc = {
    Text = "Usar «Encuentro Puro» para obtener 3 victorias"
  },
  Task_79310_Desc = {
    Text = "Usa «Beso Ardiente» para obtener 6 victorias"
  },
  Task_79311_Desc = {
    Text = "Consigue 3 victorias utilizando \"Sol del ocaso\""
  },
  Task_79312_Desc = {
    Text = "Usar el «Bastón del pastor» para obtener 3 victorias"
  },
  Task_79313_Desc = {
    Text = "Usar «Funeral eterno» para obtener 1 victoria"
  },
  Task_79314_Desc = {
    Text = "Usar la «Sabiduría de las ratas» para obtener 3 victorias"
  },
  Task_79315_Desc = {
    Text = "Usar la «Iluminación de las montañas» para obtener 3 victorias"
  },
  Task_79316_Desc = {
    Text = "Consigue 3 victorias utilizando «Pequeño Deseo»"
  },
  Task_79317_Desc = {
    Text = "Usar \"Nacimiento de un alma\" para obtener 1 victoria"
  },
  Task_79318_Desc = {
    Text = "Usar la «Llamada del océano» para obtener 6 victorias"
  },
  Task_79319_Desc = {
    Text = "Usar «Banquete podrido» para obtener 6 victorias"
  },
  Task_79320_Desc = {
    Text = "Usar «Bendición de las Estrellas» para obtener 3 victorias"
  },
  Task_79321_Desc = {
    Text = "Usar «Banquete podrido» para obtener 3 victorias"
  },
  Task_79322_Desc = {
    Text = "Usa \"La respuesta de la puerta\" para obtener una victoria"
  },
  Task_79323_Desc = {
    Text = "Usa \"Bastón del pastor\" para obtener 6 victorias"
  },
  Task_79324_Desc = {
    Text = "Usar «Llamada del Mar Profundo» para lograr 1 victoria"
  },
  Task_79325_Desc = {
    Text = "Usar la «Llamada del océano» para obtener 3 victorias"
  },
  Task_79326_Desc = {
    Text = "Usar «Plaga de nulidad» para obtener 3 victorias"
  },
  Task_79327_Desc = {
    Text = "Usa «Oda a la primavera» para obtener 6 victorias"
  },
  Task_79328_Desc = {
    Text = "Usar «Un disparo» para obtener 1 victoria"
  },
  Task_79329_Desc = {
    Text = "Usar «Rito inmortal» para obtener 3 victorias"
  },
  Task_79330_Desc = {
    Text = "Usa «La puerta del bar» para obtener 1 victoria"
  },
  Task_79331_Desc = {
    Text = "Usar «Obsesión Eterna» para lograr 3 victorias"
  },
  Task_79332_Desc = {
    Text = "Usa \"Pequeño Deseo\" para obtener 1 victoria"
  },
  Task_79333_Desc = {
    Text = "Usa \"La respuesta de la puerta\" para lograr 6 victorias"
  },
  Task_79334_Desc = {
    Text = "Usa el «Trono de piedra azul antigua» para obtener 6 victorias"
  },
  Task_79335_Desc = {
    Text = "Usar «Bendición de las Estrellas» para obtener 1 victoria"
  },
  Task_79336_Desc = {
    Text = "Usa la «Iluminación de las montañas» para obtener 6 victorias"
  },
  Task_79337_Desc = {
    Text = "Consigue 6 victorias utilizando \"Sol del ocaso\""
  },
  Task_79338_Desc = {
    Text = "Usa \"Primavera de Akut\" para obtener 6 victorias"
  },
  Task_79339_Desc = {
    Text = "Usa la «Sabiduría de las ratas» para obtener 6 victorias"
  },
  Task_79340_Desc = {
    Text = "Usa \"Gula\" para conseguir 6 victorias"
  },
  Task_79341_Desc = {
    Text = "Usa \"Rito de entierro inmortal\" para obtener 6 victorias"
  },
  Task_79342_Desc = {
    Text = "Usa «Festival del mar» para obtener 6 victorias"
  },
  Task_79343_Desc = {
    Text = "Usar \"Inyección de protección\" para obtener 1 victoria"
  },
  Task_79344_Desc = {
    Text = "Usar «Inyección de protección» para obtener 3 victorias"
  },
  Task_79345_Desc = {
    Text = "Usar «La puerta del bar» para obtener 3 victorias"
  },
  Task_79346_Desc = {
    Text = "Usar «Flores y poemas del pasado» para obtener 3 victorias"
  },
  Task_79347_Desc = {
    Text = "Usar \"Fouetté\" para obtener 1 victoria"
  },
  Task_79348_Desc = {
    Text = "Usar el «Sombrero ancho de bruja» para obtener 6 victorias"
  },
  Task_79349_Desc = {
    Text = "Usa «Cruza la Puerta del Retorno» para lograr 3 victorias"
  },
  Task_79350_Desc = {
    Text = "Usa \"Cuarto movimiento\" para obtener 6 victorias"
  },
  Task_79351_Desc = {
    Text = "Usar el «Trono de piedra azul antigua» para obtener 1 victoria"
  },
  Task_79352_Desc = {
    Text = "Usar la \"Cuarta sinfonía\" para obtener 1 victoria"
  },
  Task_79353_Desc = {
    Text = "Usa \"La puerta del bar\" para obtener 6 victorias"
  },
  Task_79354_Desc = {
    Text = "Usa a «Plaga de nulidad» para obtener 6 victorias"
  },
  Task_79355_Desc = {
    Text = "Usa a «Un disparo» para obtener 6 victorias"
  },
  Task_79356_Desc = {
    Text = "Usar el «Sombrero ancho de bruja» para obtener 1 victoria"
  },
  Task_79357_Desc = {
    Text = "Usar «Rotación, Rotación» para obtener 3 victorias"
  },
  Task_79358_Desc = {
    Text = "Usar «Banquete podrido» para obtener 1 victoria"
  },
  Task_79359_Desc = {
    Text = "Usar el «Trono de piedra azul antigua» para obtener 3 victorias"
  },
  Task_79360_Desc = {
    Text = "Usar «Beso Ardiente» para obtener 3 victorias"
  },
  Task_79361_Desc = {
    Text = "Usar «Nacimiento de un alma» para obtener 3 victorias"
  },
  Task_79362_Desc = {
    Text = "Usar «Obsesión Eterna» para obtener 1 victoria"
  },
  Task_79363_Desc = {
    Text = "Usar «Cruza la Puerta del Retorno» para obtener 1 victoria"
  },
  Task_79364_Desc = {
    Text = "Usar «Beso Ardiente» para lograr 1 victoria"
  },
  Task_79365_Desc = {
    Text = "Usa «Flores y poemas del pasado» para obtener 6 victorias"
  },
  Task_79366_Desc = {
    Text = "Usa la «Bendición de las Estrellas» para obtener 6 victorias"
  },
  Task_79367_Desc = {
    Text = "Usa \"Poema de primavera\" para obtener 1 victoria"
  },
  Task_79368_Desc = {
    Text = "Usar «Determinación de las montañas» para obtener 1 victoria"
  },
  Task_79369_Desc = {
    Text = "Usar «Primavera de Akut» para obtener 3 victorias"
  },
  Task_79370_Desc = {
    Text = "Usa \"Inyección de protección\" para obtener 6 victorias"
  },
  Task_79371_Desc = {
    Text = "Usar el «Sombrero ancho de bruja» para obtener 3 victorias"
  },
  Task_79372_Desc = {
    Text = "Usa «Festival del mar» para obtener 3 victorias"
  },
  Task_79373_Desc = {
    Text = "Usa «Cruza la Puerta del Retorno» para obtener 6 victorias"
  },
  Task_79374_Desc = {
    Text = "Usa «Encuentro Puro» para obtener 6 victorias"
  },
  Task_79375_Desc = {
    Text = "Usa «Pequeño Deseo» para obtener 6 victorias"
  },
  Task_79376_Desc = {
    Text = "Usar «Gula» para obtener 3 victorias"
  },
  Task_79377_Desc = {
    Text = "Usa \"Festival del mar\" para obtener 1 victoria"
  },
  Task_79378_Desc = {
    Text = "Usar el «Cuarto Movimiento» para obtener 3 victorias"
  },
  Task_79379_Desc = {
    Text = "Usa \"Gula\" para conseguir 1 victoria"
  },
  Task_79380_Desc = {
    Text = "Usar «La respuesta de la puerta» para conseguir 3 victorias"
  },
  Task_79381_Desc = {
    Text = "Usa \"Flores y poemas del pasado\" para obtener 1 victoria"
  },
  Task_79382_Desc = {
    Text = "Usar \"Bastón del pastor\" para obtener 1 victoria"
  },
  Task_79383_Desc = {
    Text = "Usa «Un disparo» para conseguir 3 victorias"
  },
  Task_79384_Desc = {
    Text = "Usa «Nacimiento de un alma» para obtener 6 victorias"
  },
  Task_79385_Desc = {
    Text = "Usar \"Primavera de Akut\" para obtener 1 victoria"
  },
  Task_79386_Desc = {
    Text = "Usa «Obsesión Eterna» para obtener 6 victorias"
  },
  Task_79387_Desc = {
    Text = "Usa el Poema de primavera para obtener 3 victorias"
  },
  Task_79483_Desc = {
    Text = "Curación del miedo·Dominio"
  },
  Task_79484_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 2 veces en \"Curación del miedo\""
  },
  Task_79485_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 1 vez en \"Curación del miedo\""
  },
  Task_79486_Desc = {
    Text = "Pasar cualquier dificultad de \"Clínica de Memoria\""
  },
  Task_79487_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 2 veces en \"Curación del miedo\""
  },
  Task_79488_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 1 vez en \"Curación del miedo\""
  },
  Task_79489_Desc = {
    Text = "Completar \"Renacimiento\" en dificultad locura"
  },
  Task_79490_Desc = {
    Text = "Curación del miedo · Completado"
  },
  Task_79491_Desc = {
    Text = "Pasar cualquier dificultad de \"Polilla de fuego\""
  },
  Task_79492_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 1 vez en \"Curación del miedo\""
  },
  Task_79493_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 2 veces en \"Curación del miedo\""
  },
  Task_79494_Desc = {
    Text = "Pasar cualquier dificultad de \"Renacimiento\""
  },
  Task_79495_Desc = {
    Text = "Superar \"Mundo ardiente\" en dificultad locura"
  },
  Task_79496_Desc = {
    Text = "Completar \"Invasión de sueños\" en dificultad locura"
  },
  Task_79497_Desc = {
    Text = "Pasar cualquier dificultad de \"Clínica de Memoria\""
  },
  Task_79498_Desc = {
    Text = "Pasar cualquier dificultad de \"Polilla de fuego\""
  },
  Task_79499_Desc = {
    Text = "Superar \"Mundo ardiente\" en cualquier dificultad"
  },
  Task_79500_Desc = {
    Text = "Curación del miedo·Locura"
  },
  Task_79501_Desc = {
    Text = "Superar \"Mundo en llamas\" en cualquier dificultad"
  },
  Task_79502_Desc = {
    Text = "Pasar cualquier dificultad de \"Momento de invadir el sueño\""
  },
  Task_79503_Desc = {
    Text = "Usa un Despertador del Dominio del Caos para ganar 1 vez en «Curación del miedo»"
  },
  Task_79504_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 2 veces en \"Curación del miedo\""
  },
  Task_79505_Desc = {
    Text = "Pasar cualquier dificultad de \"Renacimiento\""
  },
  Task_79506_Desc = {
    Text = "Superar \"Polilla que persigue el fuego\" en dificultad locura"
  },
  Task_79507_Desc = {
    Text = "Completar todas las misiones de \"Curación del miedo·Completado\""
  },
  Task_79508_Desc = {
    Text = "Pasar cualquier dificultad de \"Momento de invadir el sueño\""
  },
  Task_79509_Desc = {
    Text = "Completar \"Clínica de Memoria\" en dificultad locura"
  },
  Task_79747_Desc = {
    Text = "Obtener a Clementine"
  },
  Task_79747_Name = {
    Text = "Obtener a Clementine"
  },
  Task_80218_Desc = {
    Text = "Derrotar a los «Aldeanos» que bloquean el camino"
  },
  Task_80218_Name = {Text = "Objetivo"},
  Task_80219_Desc = {
    Text = "Detén el \"Ritual de la Vida\""
  },
  Task_80219_Name = {Text = "Objetivo"},
  Task_80220_Desc = {
    Text = "Destruir la proyección del universo @2"
  },
  Task_80220_Name = {Text = "Objetivo"},
  Task_80221_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_80221_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_80222_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_80222_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_80223_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_80223_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_80224_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_80224_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_80225_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_80225_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_80226_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_80226_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_80227_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_80227_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_80228_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_80228_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_80229_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_80229_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_80230_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_80230_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_80231_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_80231_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_80232_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_80232_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_80233_Desc = {
    Text = "Confirmar \"Ramona\""
  },
  Task_80233_Name = {Text = "Objetivo"},
  Task_80234_Desc = {
    Text = "Evita ser capturado por el equipo de patrullaje"
  },
  Task_80234_Name = {Text = "Objetivo"},
  Task_80235_Desc = {
    Text = "Deshazte de las «Clementine»"
  },
  Task_80235_Name = {Text = "Objetivo"},
  Task_80236_Desc = {
    Text = "Ir a la sala de tratamiento de Clementine"
  },
  Task_80236_Name = {Text = "Objetivo"},
  Task_80237_Desc = {
    Text = "volver a casa"
  },
  Task_80237_Name = {Text = "Objetivo"},
  Task_80238_Desc = {
    Text = "Detener la «contención» de Herbert"
  },
  Task_80238_Name = {Text = "Objetivo"},
  Task_80239_Desc = {
    Text = "Deshazte de la persecución del doctor"
  },
  Task_80239_Name = {Text = "Objetivo"},
  Task_80240_Desc = {
    Text = "Profundizar en la memoria de Albino"
  },
  Task_80240_Name = {Text = "Objetivo"},
  Task_80241_Desc = {
    Text = "Restringir al paciente enloquecido"
  },
  Task_80241_Name = {Text = "Objetivo"},
  Task_80286_Desc = {
    Text = "Pasar el Capítulo 2 del Capítulo de las Estrellas 2-9"
  },
  Task_80287_Desc = {
    Text = "Pasar el Capítulo 2 del Capítulo de las Estrellas 2-6 en dificultad difícil"
  },
  Task_80288_Desc = {
    Text = "Completa el evento de investigación\"@1@2\""
  },
  Task_80288_Desc2 = {
    Text = "Completa el evento de investigación\"Transformación\""
  },
  Task_80288_Name2 = {
    Text = "Escucha el zumbido del universo"
  },
  Task_80289_Desc = {
    Text = "Completa el evento de investigación \"Transformación\" en dificultad difícil"
  },
  Task_80289_Name = {
    Text = "Escuchar el zumbido del universo · Difícil"
  },
  Task_80290_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_80291_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_80292_Desc = {
    Text = "Completa Capítulo de las Estrellas 2-18"
  },
  Task_80293_Desc = {
    Text = "Pasar el Capítulo 2 del Capítulo de las Estrellas \"Metamorfosis\" en dificultad difícil"
  },
  Task_80294_Desc = {
    Text = "Pasar el Capítulo 2 del Capítulo de las Estrellas 2-6 en dificultad difícil"
  },
  Task_80295_Desc = {
    Text = "Resonancia 9 veces en el evento de investigación \"@1@2\""
  },
  Task_80295_Desc2 = {
    Text = "Resonancia 9 veces en el evento de investigación \"Transformación\""
  },
  Task_80295_Name2 = {
    Text = "Eco de transformación III"
  },
  Task_80296_Desc = {
    Text = "Resonancia 6 veces en el evento de investigación \"@1@2\""
  },
  Task_80296_Desc2 = {
    Text = "Resonancia 6 veces en el evento de investigación \"Transformación\""
  },
  Task_80296_Name2 = {
    Text = "Eco de evolución II"
  },
  Task_80297_Desc = {
    Text = "Resonancia 3 veces en el evento de investigación \"@1@2\""
  },
  Task_80297_Desc2 = {
    Text = "Resonancia 3 veces en el evento de investigación \"Transformación\""
  },
  Task_80297_Name2 = {
    Text = "Eco evolutivo"
  },
  Task_80298_Desc = {
    Text = "Pasar el Capítulo 2 del Capítulo de las Estrellas 2-9"
  },
  Task_80299_Desc = {
    Text = "Resonancia 11 veces en el evento de investigación \"@1@2\""
  },
  Task_80299_Desc2 = {
    Text = "Resonancia 11 veces en el evento de investigación \"Transformación\""
  },
  Task_80299_Name2 = {
    Text = "Eco de evolución IV"
  },
  Task_80300_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_80301_Desc = {
    Text = "Completa Capítulo de las Estrellas 2-18"
  },
  Task_80302_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_80303_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_80304_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_80305_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_80306_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_80307_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_80309_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_80310_Desc = {
    Text = "Pasar el Capítulo 2 del Capítulo de las Estrellas \"Metamorfosis\" en dificultad difícil"
  },
  Task_80419_Name = {
    Text = "Volver a completar Cápítulo de las Estrellas 2-18"
  },
  Task_80433_Desc = {
    Text = "Logra 10 victorias en esta temporada"
  },
  Task_80433_Name = {
    Text = "10 victorias"
  },
  Task_80434_Desc = {
    Text = "Logra 6 victorias en esta temporada"
  },
  Task_80434_Name = {
    Text = "6 victorias"
  },
  Task_80435_Desc = {
    Text = "Logra 3 victorias en esta temporada"
  },
  Task_80435_Name = {
    Text = "3 victorias"
  },
  Task_80436_Desc = {
    Text = "Logra 1 victoria en esta temporada"
  },
  Task_80436_Name = {Text = "1 victoria"},
  Task_80993_Desc = {
    Text = "Herramientas de limpieza obtenidas"
  },
  Task_80994_Desc = {
    Text = "Completa 3 misiones aleatorias"
  },
  Task_80994_Name = {
    Text = "¡Limpieza de hoy completada!"
  },
  Task_80995_Desc = {
    Text = "Recompensa del evento"
  },
  Task_80996_Desc = {
    Text = "Herramientas de limpieza obtenidas"
  },
  Task_80997_Desc = {
    Text = "Consume 100000 rosas doradas"
  },
  Task_80997_Name = {
    Text = "Organización de la mochila"
  },
  Task_80998_Desc = {
    Text = "Herramientas de limpieza alcanzadas"
  },
  Task_80999_Desc = {
    Text = "Herramientas de limpieza obtenidas"
  },
  Task_81000_Desc = {
    Text = "Inicio de sesión acumulado 6 días"
  },
  Task_81001_Desc = {
    Text = "Completar cualquier Operación 1 vez"
  },
  Task_81001_Name = {
    Text = "Limpiar los recuerdos"
  },
  Task_81002_Desc = {
    Text = "Inicio de sesión acumulado 3 días"
  },
  Task_81003_Desc = {
    Text = "Herramientas de limpieza obtenidas"
  },
  Task_81004_Desc = {
    Text = "Herramientas de limpieza obtenidas"
  },
  Task_81005_Desc = {
    Text = "Herramientas de limpieza obtenidas"
  },
  Task_81006_Desc = {Text = "Evento"},
  Task_81007_Desc = {
    Text = "Completa 1 partida de traphase"
  },
  Task_81007_Name = {
    Text = "Desinfección dimensional"
  },
  Task_81008_Desc = {
    Text = "Inicio de sesión acumulado 5 días"
  },
  Task_81009_Desc = {
    Text = "Inicio de sesión acumulado 7 días"
  },
  Task_81010_Desc = {
    Text = "Herramientas de limpieza obtenidas"
  },
  Task_81011_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_81012_Desc = {
    Text = "Inicio de sesión acumulado 4 días"
  },
  Task_81013_Desc = {
    Text = "Inicio de sesión acumulado 2 días"
  },
  Task_81014_Desc = {
    Text = "Herramientas de limpieza obtenidas"
  },
  Task_81015_Desc = {
    Text = "Herramientas de limpieza obtenidas"
  },
  Task_81016_Desc = {
    Text = "Consumir 180 menofín en las Ruinas de la Corrosión"
  },
  Task_81016_Name = {
    Text = "Limpieza de disolución"
  },
  Task_81017_Desc = {
    Text = "7 días de inicio de sesión acumulado"
  },
  Task_81018_Desc = {
    Text = "Inmersión fantasmal completada 1 vez"
  },
  Task_81018_Name = {
    Text = "Ventilación de Sueños"
  },
  Task_81083_Desc = {
    Text = "Inmersión abisal·locura"
  },
  Task_81084_Desc = {
    Text = "Pasar cualquier dificultad de \"Elegía final\""
  },
  Task_81085_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 2 veces en \"Navegación en las profundidades\""
  },
  Task_81086_Desc = {
    Text = "Pasar cualquier dificultad de \"brújula desgastada\""
  },
  Task_81087_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 1 vez en \"Navegación en las profundidades\""
  },
  Task_81088_Desc = {
    Text = "Pasar cualquier dificultad de \"Elegía final\""
  },
  Task_81089_Desc = {
    Text = "Completar \"Manual del navegante\" en dificultad locura"
  },
  Task_81090_Desc = {
    Text = "Superar \"Luz de Navegación\" en dificultad locura"
  },
  Task_81091_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 2 veces en \"Navegación en las profundidades\""
  },
  Task_81092_Desc = {
    Text = "Completar \"Sextante antiguo\" en dificultad locura"
  },
  Task_81093_Desc = {
    Text = "Completar El errante \"Última navegación\""
  },
  Task_81094_Desc = {
    Text = "Superar \"brújula desgastada\" en dificultad locura"
  },
  Task_81095_Desc = {
    Text = "Completar \"Luz de Navegación\" en cualquier dificultad"
  },
  Task_81096_Desc = {
    Text = "Pasar cualquier dificultad de \"brújula desgastada\""
  },
  Task_81097_Desc = {
    Text = "Completar todos los logros de \"Navegación en las profundidades·Superación\""
  },
  Task_81098_Desc = {
    Text = "Completar \"Luz de Navegación\" en cualquier dificultad"
  },
  Task_81099_Desc = {
    Text = "Superar \"Trayectoria Estelar\" en dificultad locura"
  },
  Task_81100_Desc = {
    Text = "Pasar cualquier dificultad de \"Trayectoria Estelar\""
  },
  Task_81101_Desc = {
    Text = "Pasar cualquier dificultad de \"Bandera de señalización\""
  },
  Task_81102_Desc = {
    Text = "Pasar cualquier dificultad de \"Bandera de señalización\""
  },
  Task_81103_Desc = {
    Text = "Pasar cualquier dificultad de \"Sextante antiguo\""
  },
  Task_81104_Desc = {
    Text = "Pasar cualquier dificultad de \"Mapa marino antiguo\""
  },
  Task_81105_Desc = {
    Text = "Completar \"Bandera de señales\" en dificultad locura"
  },
  Task_81106_Desc = {
    Text = "Completar \"Manual del navegante\" en cualquier dificultad"
  },
  Task_81107_Desc = {
    Text = "Completar \"Manual del navegante\" en cualquier dificultad"
  },
  Task_81108_Desc = {
    Text = "Pasar cualquier dificultad de \"Disco estelar con manchas\""
  },
  Task_81109_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar una vez en «Navegación en las profundidades»"
  },
  Task_81110_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 1 vez en «Navegación en las profundidades»"
  },
  Task_81111_Desc = {
    Text = "Superar \"Elegía final\" en dificultad locura"
  },
  Task_81112_Desc = {
    Text = "Misterio del Mar Profundo · Aventura"
  },
  Task_81113_Desc = {
    Text = "Pasar cualquier dificultad de \"Trayectoria Estelar\""
  },
  Task_81114_Desc = {
    Text = "Pasar cualquier dificultad de \"Mapa marino antiguo\""
  },
  Task_81115_Desc = {
    Text = "Superar \"Mapa marino antiguo\" en dificultad locura"
  },
  Task_81116_Desc = {
    Text = "Superar \"Disco estelar moteado\" en dificultad locura"
  },
  Task_81117_Desc = {
    Text = "Pasar cualquier dificultad de \"Sextante antiguo\""
  },
  Task_81118_Desc = {
    Text = "Pasar cualquier dificultad de \"Disco estelar con manchas\""
  },
  Task_81119_Desc = {
    Text = "Navegación en las profundidades · Dominio"
  },
  Task_81120_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 2 veces en \"Navegación en las profundidades\""
  },
  Task_81121_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 2 veces en \"Navegación en las profundidades\""
  },
  Task_81122_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 1 vez en \"Navegación en las profundidades\""
  },
  Task_81481_Desc = {
    Text = "Sin la ayuda de Órbita - Ramona, derrota la \"Proyección del Universo @2\"."
  },
  Task_81481_Name = {
    Text = "Escuchar el zumbido del universo · Ocultar"
  },
  Task_81772_Name = {
    Text = "Derrota al BOSS 1 N veces"
  },
  Task_81773_Name = {
    Text = "Derrota al BOSS 7 N veces"
  },
  Task_81774_Name = {
    Text = "Matar a todos los BOSS"
  },
  Task_81775_Name = {
    Text = "Derrota al BOSS 3 N veces"
  },
  Task_81776_Name = {
    Text = "Derrota al BOSS 2 N veces"
  },
  Task_81777_Name = {
    Text = "Derrota al BOSS 6 N veces"
  },
  Task_81778_Name = {
    Text = "Derrota al BOSS 4 N veces"
  },
  Task_81779_Name = {
    Text = "Derrota al BOSS 5 N veces"
  },
  Task_84111_Name = {
    Text = "Volver a completar el nivel secundario normal 4 de Cuphantes"
  },
  Task_84143_Desc = {
    Text = "Inicio de sesión acumulado 2 días"
  },
  Task_84144_Desc = {
    Text = "Inicio de sesión acumulado 3 días"
  },
  Task_84145_Desc = {
    Text = "Inicio de sesión acumulado 2 días"
  },
  Task_84146_Desc = {
    Text = "Inicio de sesión acumulado 5 días"
  },
  Task_84147_Desc = {
    Text = "Inicio de sesión acumulado 8 días"
  },
  Task_84148_Desc = {
    Text = "Inicio de sesión acumulado 2 días"
  },
  Task_84149_Desc = {
    Text = "Inicio de sesión acumulado 5 días"
  },
  Task_84150_Desc = {
    Text = "Inicio de sesión acumulado 10 días"
  },
  Task_84151_Desc = {
    Text = "Inicio de sesión acumulado 5 días"
  },
  Task_84152_Desc = {
    Text = "Inicio de sesión acumulado 10 días"
  },
  Task_84153_Desc = {
    Text = "Inicio de sesión acumulado 4 días"
  },
  Task_84154_Desc = {
    Text = "Inicio de sesión acumulado 9 días"
  },
  Task_84155_Desc = {
    Text = "Inicio de sesión acumulado 3 días"
  },
  Task_84156_Desc = {
    Text = "Inicio de sesión acumulado 6 días"
  },
  Task_84157_Desc = {
    Text = "Inicio de sesión acumulado 2 días"
  },
  Task_84158_Desc = {
    Text = "Inicio de sesión acumulado 4 días"
  },
  Task_84159_Desc = {
    Text = "Inicio de sesión acumulado 3 días"
  },
  Task_84160_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_84161_Desc = {
    Text = "Inicio de sesión acumulado 7 días"
  },
  Task_84162_Desc = {
    Text = "Inicio de sesión acumulado 5 días"
  },
  Task_84163_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_84164_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_84165_Desc = {
    Text = "Inicio de sesión acumulado 8 días"
  },
  Task_84166_Desc = {
    Text = "Inicio de sesión acumulado 7 días"
  },
  Task_84167_Desc = {
    Text = "Inicio de sesión acumulado 4 días"
  },
  Task_84168_Desc = {
    Text = "Inicio de sesión acumulado 6 días"
  },
  Task_84169_Desc = {
    Text = "Inicio de sesión acumulado 4 días"
  },
  Task_84170_Desc = {
    Text = "Inicio de sesión acumulado 9 días"
  },
  Task_84171_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_84172_Desc = {
    Text = "Inicio de sesión acumulado 3 días"
  },
  Task_84323_Desc = {
    Text = "Logra 3 victorias en esta temporada"
  },
  Task_84323_Name = {
    Text = "3 victorias"
  },
  Task_84324_Desc = {
    Text = "Logra 6 victorias en esta temporada"
  },
  Task_84324_Name = {
    Text = "6 victorias"
  },
  Task_84325_Desc = {
    Text = "Logra 1 victoria en esta temporada"
  },
  Task_84325_Name = {Text = "1 victoria"},
  Task_84326_Desc = {
    Text = "Logra 10 victorias en esta temporada"
  },
  Task_84326_Name = {
    Text = "10 victorias"
  },
  Task_84349_Desc = {
    Text = "Pasar la Inmersión en la conciencia \"Última guía\""
  },
  Task_84349_Name = {
    Text = "Guía de las estrellas y el abismo"
  },
  Task_88945_Desc = {
    Text = "Pasar cualquier dificultad de \"Romper la jaula\""
  },
  Task_88946_Desc = {
    Text = "Completa Paisaje onírico «Más allá del horizonte·I»"
  },
  Task_88947_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 2 veces en \"Vuelo bajo el cielo azul\""
  },
  Task_88948_Desc = {
    Text = "Superar cualquier dificultad de \"Viaje solitario\""
  },
  Task_88949_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 1 vez en \"Vuelo bajo el cielo azul\""
  },
  Task_88950_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 1 vez en \"Vuelo bajo el cielo azul\""
  },
  Task_88951_Desc = {
    Text = "Pasar cualquier dificultad de \"Portador de la vela\""
  },
  Task_88952_Desc = {
    Text = "Superar \"Romper la jaula\" en dificultad locura"
  },
  Task_88953_Desc = {
    Text = "Completar \"Romper la jaula\" en cualquier dificultad"
  },
  Task_88954_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 1 vez en \"Vuelo bajo el cielo azul\""
  },
  Task_88955_Desc = {
    Text = "Superar \"Libertad y muerte\" en dificultad locura"
  },
  Task_88956_Desc = {
    Text = "Pasar cualquier dificultad de \"Viaje solitario\""
  },
  Task_88957_Desc = {
    Text = "Vuelo bajo el cielo azul·Locura"
  },
  Task_88958_Desc = {
    Text = "Superar \"Libertad y muerte\" en cualquier dificultad"
  },
  Task_88959_Desc = {
    Text = "Superar \"Libertad y muerte\" en cualquier dificultad"
  },
  Task_88960_Desc = {
    Text = "Superar cualquier dificultad de \"Arena interminable\""
  },
  Task_88961_Desc = {
    Text = "Completar todos los logros de \"Vuelo bajo el cielo azul·Completar\""
  },
  Task_88962_Desc = {
    Text = "Completa \"Portador de la vela\" en cualquier dificultad"
  },
  Task_88963_Desc = {
    Text = "Superar \"Arena interminable\" en dificultad locura"
  },
  Task_88964_Desc = {
    Text = "Superar \"El necio\" en dificultad locura"
  },
  Task_88965_Desc = {
    Text = "Superar \"Sueño del día anterior\" en dificultad locura"
  },
  Task_88966_Desc = {
    Text = "Superar \"Viaje solitario\" en dificultad locura"
  },
  Task_88967_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 2 veces en \"Vuelo bajo el cielo azul\""
  },
  Task_88968_Desc = {
    Text = "Superar \"Sueño del día anterior\" en cualquier dificultad"
  },
  Task_88969_Desc = {
    Text = "Vuelo bajo el cielo azul·Dominio"
  },
  Task_88970_Desc = {
    Text = "Usa un despertador del Dominio del Mar Profundo para ganar 2 veces en \"Vuelo bajo el cielo azul\""
  },
  Task_88971_Desc = {
    Text = "Vuelo bajo el cielo azul · Completa el nivel"
  },
  Task_88972_Desc = {
    Text = "Pasar cualquier dificultad de \"Arena interminable\""
  },
  Task_88973_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 1 vez en \"Vuelo bajo el cielo azul\""
  },
  Task_88974_Desc = {
    Text = "Superar \"El necio\" en cualquier dificultad"
  },
  Task_88975_Desc = {
    Text = "Completar \"Portador de la vela\" en dificultad locura"
  },
  Task_88976_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 2 veces en \"Vuelo bajo el cielo azul\""
  },
  Task_88977_Desc = {
    Text = "Completar \"Sueño del día anterior\" en cualquier dificultad"
  },
  Task_88978_Desc = {
    Text = "Superar \"El necio\" en cualquier dificultad"
  },
  Task_89577_Desc = {
    Text = "Inicio de sesión acumulado 12 días"
  },
  Task_89578_Desc = {
    Text = "Inicio de sesión acumulado 15 días"
  },
  Task_89579_Desc = {
    Text = "Inicio de sesión acumulado 2 días"
  },
  Task_89580_Desc = {
    Text = "Inicio de sesión acumulado 10 días"
  },
  Task_89581_Desc = {
    Text = "Inicio de sesión acumulado 11 días"
  },
  Task_89582_Desc = {
    Text = "Inicio de sesión acumulado 3 días"
  },
  Task_89583_Desc = {
    Text = "Inicio de sesión acumulado 6 días"
  },
  Task_89584_Desc = {
    Text = "Inicio de sesión acumulado 16 días"
  },
  Task_89585_Desc = {
    Text = "Inicio de sesión acumulado 4 días"
  },
  Task_89586_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_89587_Desc = {
    Text = "Inicio de sesión acumulado 7 días"
  },
  Task_89588_Desc = {
    Text = "Inicio de sesión acumulado 14 días"
  },
  Task_89589_Desc = {
    Text = "Inicio de sesión acumulado 8 días"
  },
  Task_89590_Desc = {
    Text = "Inicio de sesión acumulado 5 días"
  },
  Task_89591_Desc = {
    Text = "Inicio de sesión acumulado 13 días"
  },
  Task_89592_Desc = {
    Text = "Inicio de sesión acumulado 9 días"
  },
  Task_89844_Desc = {
    Text = "Despertar del primer pacto de la trayectoria del destino ({s1}/1)"
  },
  Task_89844_Name = {
    Text = "Completar la misión para recibir un vale de personalización de ilusión de ropa"
  },
  Task_89845_Desc = {
    Text = "7 días de inicio de sesión acumulado ({s1}/7)"
  },
  Task_89845_Name = {
    Text = "Completar la misión para recibir un vale de personalización de ilusión de ropa"
  },
  Task_89846_Desc = {
    Text = "Rechazar el enjambre de Marea de Materia Extraña ({s1}/30)"
  },
  Task_89846_Name = {
    Text = "Completar la misión para recibir un vale de personalización de ilusión de ropa"
  },
  Task_90036_Desc = {
    Text = "Logra 6 victorias en esta temporada"
  },
  Task_90036_Name = {
    Text = "6 victorias"
  },
  Task_90037_Desc = {
    Text = "Logra 3 victorias en esta temporada"
  },
  Task_90037_Name = {
    Text = "3 victorias"
  },
  Task_90038_Desc = {
    Text = "Logra 10 victorias en esta temporada"
  },
  Task_90038_Name = {
    Text = "10 victorias"
  },
  Task_90039_Desc = {
    Text = "Logra 1 victoria en esta temporada"
  },
  Task_90039_Name = {Text = "1 victoria"},
  Task_90495_Desc = {
    Text = "Pasar Enseñanza practica·Pensamientos del Caos"
  },
  Task_90495_Name = {
    Text = "Ideación del Caos"
  },
  Task_90866_Desc = {
    Text = "Movimiento fetal del abismo marino I"
  },
  Task_90867_Desc = {
    Text = "Artesanía de Deseos Infinitos I"
  },
  Task_90869_Desc = {
    Text = "Elegía del Cementerio del Cráneo VII"
  },
  Task_90871_Desc = {
    Text = "Destino Conjugado III"
  },
  Task_90872_Desc = {
    Text = "Elegía del Cementerio del Cráneo I"
  },
  Task_90873_Desc = {
    Text = "Artesanía de Deseos Infinitos V"
  },
  Task_90874_Desc = {
    Text = "Movimiento fetal del abismo marino VI"
  },
  Task_90876_Desc = {
    Text = "Texto temporal·Gratis"
  },
  Task_90877_Desc = {
    Text = "Elegía del jardín del cráneo · Gratis"
  },
  Task_90878_Desc = {
    Text = "Elegía del Cementerio del Cráneo VI"
  },
  Task_90879_Desc = {
    Text = "Artesanía de Deseos Infinitos IV"
  },
  Task_90880_Desc = {
    Text = "Artesanía de Deseos Infinitos: Gratuito"
  },
  Task_90881_Desc = {
    Text = "Elegía del Patio del Cráneo III"
  },
  Task_90882_Desc = {
    Text = "Camino Conjugado II"
  },
  Task_90884_Desc = {
    Text = "Elegía del jardín del cráneo V"
  },
  Task_90887_Desc = {
    Text = "Destino conjugado VI"
  },
  Task_90888_Desc = {
    Text = "Camino Conjugado IV"
  },
  Task_90889_Desc = {
    Text = "Elegía del patio del cráneo IV"
  },
  Task_90890_Desc = {
    Text = "Destino conjugado V"
  },
  Task_90891_Desc = {
    Text = "Destino conjugado I"
  },
  Task_90892_Desc = {
    Text = "Artesanía de Deseos Infinitos III"
  },
  Task_90893_Desc = {
    Text = "Movimiento fetal del abismo marino II"
  },
  Task_90895_Desc = {
    Text = "Destino Conjugado VII"
  },
  Task_90896_Desc = {
    Text = "Elegía del patio del cráneo II"
  },
  Task_90897_Desc = {
    Text = "Movimiento fetal del abismo marino VII"
  },
  Task_90898_Desc = {
    Text = "Movimiento fetal del abismo marino V"
  },
  Task_90899_Desc = {
    Text = "Movimiento fetal del abismo marino IV"
  },
  Task_90900_Desc = {
    Text = "Artesanía de Deseos Infinitos VI"
  },
  Task_90901_Desc = {
    Text = "Destino Conjugado · Gratis"
  },
  Task_90902_Desc = {
    Text = "Artesanía de Deseos Infinitos II"
  },
  Task_90903_Desc = {
    Text = "Movimiento fetal del abismo marino III"
  },
  Task_90904_Desc = {
    Text = "Artesanía de Deseos Infinitos VII"
  },
  Task_91028_Desc = {
    Text = "Superar \"Corona del guerrero\" en dificultad locura"
  },
  Task_91029_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 1 vez en \"Caza Sagrada\""
  },
  Task_91030_Desc = {
    Text = "Usa un despertador del reino de la carne para obtener 1 victoria en \"Cacería Sagrada\""
  },
  Task_91031_Desc = {
    Text = "Usa un Despertador del Reino Ultra para ganar 1 vez en \"Caza Sagrada\""
  },
  Task_91032_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 2 veces en \"Caza Sagrada\""
  },
  Task_91033_Desc = {
    Text = "Caza sagrada · Finaliza el nivel"
  },
  Task_91034_Desc = {
    Text = "Superar \"Cazador feroz\" en cualquier dificultad"
  },
  Task_91035_Desc = {
    Text = "Caza sagrada·Locura"
  },
  Task_91036_Desc = {
    Text = "Superar cualquier dificultad de \"Cuerno de expedición\""
  },
  Task_91037_Desc = {
    Text = "Superar \"Cooperación y sabiduría\" en cualquier dificultad"
  },
  Task_91038_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 2 veces en \"Cacería Sagrada\""
  },
  Task_91039_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 2 veces en \"Caza Sagrada\""
  },
  Task_91040_Desc = {
    Text = "Completar el paisaje onírico \"Crónica de la cocina reclutada\""
  },
  Task_91041_Desc = {
    Text = "Pasar cualquier dificultad de \"Corona del guerrero\""
  },
  Task_91042_Desc = {
    Text = "Completar \"Corona del guerrero\" en cualquier dificultad"
  },
  Task_91043_Desc = {
    Text = "Usa un despertador del Dominio del Mar Profundo para ganar una vez en «Cacería Sagrada»"
  },
  Task_91044_Desc = {
    Text = "Pasar cualquier dificultad de \"Victoria gloriosa\""
  },
  Task_91045_Desc = {
    Text = "Superar \"Cazador feroz\" en cualquier dificultad"
  },
  Task_91046_Desc = {
    Text = "Superar \"Cooperación y sabiduría\" en dificultad locura"
  },
  Task_91047_Desc = {
    Text = "Pasar cualquier dificultad de \"Cuerno de Expedición\""
  },
  Task_91048_Desc = {
    Text = "Superar \"Cooperación y sabiduría\" en cualquier dificultad"
  },
  Task_91049_Desc = {
    Text = "Completar \"Victoria gloriosa\" en cualquier dificultad"
  },
  Task_91050_Desc = {
    Text = "Completar todos los logros de \"Caza sagrada·Superación\""
  },
  Task_91051_Desc = {
    Text = "Superar \"Cuerno de expedición\" en dificultad locura"
  },
  Task_91052_Desc = {
    Text = "Superar \"Regreso glorioso\" en dificultad locura"
  },
  Task_91053_Desc = {
    Text = "Caza sagrada·Dominio"
  },
  Task_91054_Desc = {
    Text = "Superar \"Cazador feroz\" en dificultad locura"
  },
  Task_91055_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 2 veces en \"Cacería sagrada\""
  },
  Task_91129_Desc = {
    Text = "Nivel 20 alcanzado"
  },
  Task_91131_Desc = {
    Text = "Nivel alcanzado: 5"
  },
  Task_91149_Desc = {
    Text = "Nivel alcanzado: 15"
  },
  Task_91154_Desc = {
    Text = "Nivel alcanzado: 10"
  },
  Task_91332_Desc = {
    Text = "Derrotar a Dursayn"
  },
  Task_91332_Name = {Text = "Objetivo"},
  Task_91333_Desc = {
    Text = "Rechazar a los invasores"
  },
  Task_91333_Name = {Text = "Objetivo"},
  Task_91334_Desc = {
    Text = "Derrota al \"Muñeco de la marea corrupta\" y protege la Ciudad del Esqueleto"
  },
  Task_91334_Name = {Text = "Objetivo"},
  Task_91335_Desc = {
    Text = "Derrotar al marinero"
  },
  Task_91335_Name = {Text = "Objetivo"},
  Task_91336_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_91336_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_91337_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_91337_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_91338_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_91338_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_91339_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_91339_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_91340_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_91340_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_91341_Desc = {
    Text = "Destruye la «pintura» de Pikman"
  },
  Task_91341_Name = {Text = "Objetivo"},
  Task_91342_Desc = {
    Text = "Derrota a los enemigos e ingresa a la ciudad capital del Rey de los Ghouls"
  },
  Task_91342_Name = {Text = "Objetivo"},
  Task_91343_Desc = {
    Text = "Deshazte de la persecución del no-muerto"
  },
  Task_91343_Name = {Text = "Objetivo"},
  Task_91344_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_91344_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_91345_Desc = {
    Text = "Derrotar al cuerpo corroído"
  },
  Task_91345_Name = {Text = "Objetivo"},
  Task_91346_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_91346_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_91347_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_91347_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_91348_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_91348_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_91349_Desc = {
    Text = "Repeler a Goliath y destruir el círculo mágico"
  },
  Task_91349_Name = {Text = "Objetivo"},
  Task_91350_Desc = {
    Text = "No activar el conocimiento de emergencia para pasar"
  },
  Task_91350_Name = {
    Text = "Aprobar perfectamente"
  },
  Task_91351_Desc = {
    Text = "Derrota al mayordomo Fran"
  },
  Task_91351_Name = {Text = "Objetivo"},
  Task_91357_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_91358_Desc = {
    Text = "Pasar el Capítulo 3-5 del Capítulo de las Estrellas"
  },
  Task_91359_Desc = {
    Text = "Completa el evento de investigación\"@1@2\""
  },
  Task_91359_Desc2 = {
    Text = "Completa el evento de investigación\"banquete\""
  },
  Task_91359_Name2 = {
    Text = "Comida compartida entre hueso y alma"
  },
  Task_91360_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_91361_Desc = {
    Text = "Pasar el Capítulo 3 del Capítulo de las Estrellas Nivel 3-5 en dificultad difícil"
  },
  Task_91362_Desc = {
    Text = "Pasar el Capítulo 3 del Capítulo de las Estrellas \"Satisfacción\" en dificultad difícil"
  },
  Task_91363_Desc = {
    Text = "Completa el evento de investigación\"Banquete» en dificultad difícil"
  },
  Task_91363_Name = {
    Text = "Alimentación compartida entre hueso y espíritu · Difícil"
  },
  Task_91364_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_91365_Desc = {
    Text = "Pasar el Capítulo 3 del Capítulo de las Estrellas «Satisfacción»"
  },
  Task_91366_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_91367_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_91368_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_91370_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_91371_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_91372_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_91373_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_91379_Desc = {
    Text = "Pasar el Capítulo 3 del Capítulo de las Estrellas Nivel 3-5 en dificultad difícil"
  },
  Task_91380_Desc = {
    Text = "Pasar el Capítulo 3-5 del Capítulo de las Estrellas"
  },
  Task_91381_Desc = {
    Text = "Pasar el Capítulo 3 del Capítulo de las Estrellas \"Satisfacción\" en dificultad difícil"
  },
  Task_91382_Desc = {
    Text = "Pasar el Capítulo 3 del Capítulo de las Estrellas «Satisfacción»"
  },
  Task_91436_Desc = {
    Text = "Logra 1 victoria en esta temporada"
  },
  Task_91436_Name = {Text = "1 victoria"},
  Task_91437_Desc = {
    Text = "Logra 3 victorias en esta temporada"
  },
  Task_91437_Name = {
    Text = "3 victorias"
  },
  Task_91438_Desc = {
    Text = "Logra 6 victorias en esta temporada"
  },
  Task_91438_Name = {
    Text = "6 victorias"
  },
  Task_91439_Desc = {
    Text = "Logra 10 victorias en esta temporada"
  },
  Task_91439_Name = {
    Text = "10 victorias"
  },
  Task_91720_Desc = {
    Text = "7 días de inicio de sesión ({s1}/7)"
  },
  Task_91720_Name = {
    Text = "Completar la misión para recibir un vale de personalización de ilusión de ropa"
  },
  Task_91721_Desc = {
    Text = "Completar todas las dificultades de locura ({s1}/5)"
  },
  Task_91721_Name = {
    Text = "Completar la misión para recibir el Vale de personalización de Ilusión de ropa"
  },
  Task_91786_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 2 veces en \"Reino de Dios\""
  },
  Task_91787_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 2 veces en \"Reino de Dios\""
  },
  Task_91788_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 2 veces en \"El nacimiento del Reino de Dios\""
  },
  Task_91789_Desc = {
    Text = "Usa un Despertado del Dominio Ultra para ganar 2 veces en «El Nacimiento del Reino de Dios»"
  },
  Task_94489_Desc = {
    Text = "Sube 6 personajes del caos a nivel 80"
  },
  Task_94489_Name = {
    Text = "Maestría en dominios X"
  },
  Task_94490_Desc = {
    Text = "Sube 6 personajes del Mar Profundo a nivel 70"
  },
  Task_94490_Name = {
    Text = "Maestría en Dominios IX"
  },
  Task_94491_Desc = {
    Text = "Sube 6 personajes extradimensionales a nivel 70"
  },
  Task_94491_Name = {
    Text = "Maestría en dominios IX"
  },
  Task_94492_Desc = {
    Text = "Sube 6 personajes de la carne a nivel 80"
  },
  Task_94492_Name = {
    Text = "Maestría en dominios X"
  },
  Task_94493_Desc = {
    Text = "Sube 6 personajes del Mar Profundo a nivel 80"
  },
  Task_94493_Name = {
    Text = "Maestría en dominios X"
  },
  Task_94494_Desc = {
    Text = "Sube 6 personajes de la carne a nivel 70"
  },
  Task_94494_Name = {
    Text = "Maestría en dominios IX"
  },
  Task_94495_Desc = {
    Text = "Sube 6 personajes del caos a nivel 70"
  },
  Task_94495_Name = {
    Text = "Maestría en dominios IX"
  },
  Task_94496_Desc = {
    Text = "Sube 6 personajes extradimensionales a nivel 80"
  },
  Task_94496_Name = {
    Text = "Maestría en dominios X"
  },
  Task_94497_Desc = {
    Text = "Reclama después de completar todas las misiones del capítulo"
  },
  Task_94497_Name = {
    Text = "Maestría en dominios X"
  },
  Task_94498_Desc = {
    Text = "Reclama después de completar todas las misiones del capítulo"
  },
  Task_94498_Name = {
    Text = "Maestría en dominios IX"
  },
  Task_94613_Desc = {
    Text = "Pasar Enseñanza practica · Dominio Ultra"
  },
  Task_94613_Name = {
    Text = "El Reino Ultra"
  },
  Task_94614_Desc = {
    Text = "Pasar Enseñanza practica · Colonia de Carne y sangre"
  },
  Task_94614_Name = {
    Text = "Propagación de Carne y sangre"
  },
  Task_94615_Desc = {
    Text = "Pasar Enseñanza practica·Toque del Aequor"
  },
  Task_94615_Name = {
    Text = "Toque del Aequor"
  },
  Task_94699_Desc = {
    Text = "Elegía del patio del cráneo · Exclusivo por tiempo limitado"
  },
  Task_94861_Desc = {
    Text = "Consumir 1800 puntos de menofín"
  },
  Task_94863_Desc = {
    Text = "Despertar acumulado 100 veces"
  },
  Task_94865_Desc = {
    Text = "Usar asistencia 3 veces"
  },
  Task_94867_Desc = {
    Text = "Valor de entrenamiento de la Zona de Desastre alcanzado 100"
  },
  Task_94871_Desc = {
    Text = "Completar 1 vez el nivel de prueba de Catigura"
  },
  Task_94874_Desc = {
    Text = "Completa 2 pruebas semanales"
  },
  Task_94876_Desc = {
    Text = "Consumir 1800 puntos de menofín"
  },
  Task_94877_Desc = {
    Text = "Completar 20 asignaciones"
  },
  Task_94882_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_94885_Desc = {
    Text = "Completa 2 pruebas semanales"
  },
  Task_94886_Desc = {
    Text = "Completar 1 vez el nivel de prueba de Catigura"
  },
  Task_94888_Desc = {
    Text = "Usar asistencia 3 veces"
  },
  Task_94891_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_94895_Desc = {
    Text = "Valor de entrenamiento especial en la Zona de Desastre alcanzado 100"
  },
  Task_94898_Desc = {
    Text = "Despertar acumulado 100 veces"
  },
  Task_94901_Desc = {
    Text = "Completar 20 asignaciones"
  },
  Task_95192_Desc = {
    Text = "Superar \"Sol en la superficie\" en dificultad locura"
  },
  Task_95193_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 2 veces en \"Caza de cenizas apagadas\""
  },
  Task_95194_Desc = {
    Text = "Pasar cualquier dificultad de \"Mundo silencioso\""
  },
  Task_95195_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 1 vez en \"Caza de cenizas apagadas\""
  },
  Task_95196_Desc = {
    Text = "Completar el recorrido de conciencia «Solsticio Inmortal»"
  },
  Task_95197_Desc = {
    Text = "Completar cualquier dificultad de \"Contrato: Objetivo\""
  },
  Task_95198_Desc = {
    Text = "Superar \"Mundo silencioso\" en dificultad locura"
  },
  Task_95199_Desc = {
    Text = "Completar \"Contrato: Objetivo\" en cualquier dificultad"
  },
  Task_95200_Desc = {
    Text = "Pasar cualquier dificultad de \"Sol en la superficie\""
  },
  Task_95201_Desc = {
    Text = "Superar \"Sentencia de llamas ardientes\" en cualquier dificultad"
  },
  Task_95202_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 1 vez en \"Caza de cenizas apagadas\""
  },
  Task_95203_Desc = {
    Text = "Pasar cualquier dificultad de \"Juramento eterno\""
  },
  Task_95204_Desc = {
    Text = "Superar \"Sentencia de llamas ardientes\" en cualquier dificultad"
  },
  Task_95205_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 1 vez en \"Caza de cenizas apagadas\""
  },
  Task_95206_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 2 veces en \"Caza de cenizas apagadas\""
  },
  Task_95207_Desc = {
    Text = "Superar \"Luz que cubre el mundo\" en cualquier dificultad"
  },
  Task_95208_Desc = {
    Text = "Pasar cualquier dificultad de \"El sol en la superficie\""
  },
  Task_95209_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 1 vez en \"Caza de cenizas apagadas\""
  },
  Task_95210_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 2 veces en \"Caza de cenizas apagadas\""
  },
  Task_95211_Desc = {
    Text = "Superar \"Sentencia ígnea\" en dificultad locura"
  },
  Task_95212_Desc = {
    Text = "Caza de cenizas apagadas · Locura"
  },
  Task_95213_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 2 veces en \"Caza de cenizas apagadas\""
  },
  Task_95214_Desc = {
    Text = "Superar \"Contrato: Objetivo\" en dificultad locura"
  },
  Task_95215_Desc = {
    Text = "Pasar cualquier dificultad de \"Mundo silencioso\""
  },
  Task_95216_Desc = {
    Text = "Superar \"Luz que cubre el mundo\" en cualquier dificultad"
  },
  Task_95217_Desc = {
    Text = "Caza de cenizas apagadas·Dominio"
  },
  Task_95218_Desc = {
    Text = "Pasar cualquier dificultad de \"Canción del purgatorio\""
  },
  Task_95219_Desc = {
    Text = "Pasar cualquier dificultad de \"Juramento eterno\""
  },
  Task_95220_Desc = {
    Text = "Superar \"Juramento eterno\" en dificultad locura"
  },
  Task_95221_Desc = {
    Text = "Superar \"Luz que cubre el mundo\" en dificultad locura"
  },
  Task_95222_Desc = {
    Text = "Pasar cualquier dificultad de \"Canción del purgatorio\""
  },
  Task_95223_Desc = {
    Text = "Completar todos los logros de \"Caza de cenizas apagadas·Pasar\""
  },
  Task_95224_Desc = {
    Text = "Superar \"Canción del infierno\" en dificultad locura"
  },
  Task_95225_Desc = {
    Text = "Caza de cenizas · Completa el nivel"
  },
  Task_95470_Desc = {
    Text = "Derrotar a N"
  },
  Task_95470_Name = {Text = "Objetivo"},
  Task_95520_Desc = {
    Text = "Se han extraído un total de 16000 prime de plata"
  },
  Task_95521_Desc = {
    Text = "Se han extraído un total de 25000 prime de plata"
  },
  Task_95522_Desc = {
    Text = "Se han extraído un total de 13000 prime de plata"
  },
  Task_95523_Desc = {
    Text = "Se han extraído un total de 8000 prime de plata"
  },
  Task_95524_Desc = {
    Text = "Se han extraído un total de 2000 prime de plata"
  },
  Task_95525_Desc = {
    Text = "Se han extraído un total de 20000 prime de plata"
  },
  Task_95526_Desc = {
    Text = "Se han extraído un total de 4000 prime de plata"
  },
  Task_95527_Desc = {
    Text = "Se han extraído un total de 5000 prime de plata"
  },
  Task_95532_Desc = {
    Text = "Recuerdos del jardín · Locura"
  },
  Task_95533_Desc = {
    Text = "Superar \"Cenizas\" en dificultad locura"
  },
  Task_95534_Desc = {
    Text = "Superar \"Reino diminuto\" en dificultad locura"
  },
  Task_95535_Desc = {
    Text = "Completar \"La Primera Rosa\" en dificultad locura"
  },
  Task_95536_Desc = {
    Text = "Completar \"Tomar de la mano\" en dificultad locura"
  },
  Task_95537_Desc = {
    Text = "Superar \"Poema Floreciente\" en dificultad locura"
  },
  Task_95543_Desc = {
    Text = "Pasar cualquier dificultad de \"La Primera Rosa\""
  },
  Task_95544_Desc = {
    Text = "Pasar cualquier dificultad de \"Mano en Mano\""
  },
  Task_95545_Desc = {
    Text = "Pasar cualquier dificultad de \"Poema Floreciente\""
  },
  Task_95546_Desc = {
    Text = "Pasar cualquier dificultad de \"Cenizas\""
  },
  Task_95547_Desc = {
    Text = "Pasar cualquier dificultad de \"Reino Pequeño\""
  },
  Task_95830_Desc = {
    Text = "Banquete del Alma Devoradora·Dominio"
  },
  Task_95831_Desc = {
    Text = "Superar \"Llama de almas perdidas\" en dificultad locura"
  },
  Task_95832_Desc = {
    Text = "Pasar cualquier dificultad de \"Perfumería de humus\""
  },
  Task_95833_Desc = {
    Text = "Superar \"Perfumería de humus\" en dificultad locura"
  },
  Task_95834_Desc = {
    Text = "Pasar cualquier dificultad de \"Activar el ataúd\""
  },
  Task_95835_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 2 veces en \"Festival Devorador de Almas\""
  },
  Task_95836_Desc = {
    Text = "Despierta 2 al obtener a Dullahan"
  },
  Task_95836_Name = {
    Text = "Despierta 2 al obtener a Dullerschein"
  },
  Task_95836_UnlockCondDesc = {
    Text = "Actividad @despertador Dulersein Paquete de Iluminación 2"
  },
  Task_95837_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_95838_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_95839_Desc = {
    Text = "Completar \"Activar el ataúd\" en cualquier dificultad"
  },
  Task_95840_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 1 vez en \"Festival Devorador de Almas\""
  },
  Task_95841_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 1 vez en \"Festival Devorador de Almas\""
  },
  Task_95842_Desc = {
    Text = "Superar \"Separación de hueso y sangre\" en dificultad locura"
  },
  Task_95843_Desc = {
    Text = "Superar \"Banquete en el nicho espiritual\" en dificultad locura"
  },
  Task_95844_Desc = {
    Text = "Superar \"Llama de la muerte que quema el alma\" en cualquier dificultad"
  },
  Task_95845_Desc = {
    Text = "Superar \"Llama de almas abrasadas\" en cualquier dificultad"
  },
  Task_95846_Desc = {
    Text = "La afinidad de Dursain alcanza el nivel 10"
  },
  Task_95847_Desc = {
    Text = "Banquete del Alma·Conclusión"
  },
  Task_95848_Desc = {
    Text = "Completar todas las misiones de \"Banquete Espiritual·Superación\""
  },
  Task_95849_Desc = {
    Text = "Superar \"Activar el ataúd\" en dificultad locura"
  },
  Task_95850_Desc = {
    Text = "Despierta 6 al obtener a Dullerain"
  },
  Task_95850_Name = {
    Text = "Despierta 6 al obtener a Dullersain"
  },
  Task_95850_UnlockCondDesc = {
    Text = "Actividad @Despertador Dulersein Paquete de Iluminación 2"
  },
  Task_95853_Desc = {
    Text = "Pasar cualquier dificultad de \"Separación de hueso y sangre\""
  },
  Task_95854_Desc = {
    Text = "Banquete Espiritual·Locura"
  },
  Task_95855_Desc = {
    Text = "Completar \"Banquete en el nicho espiritual\" en cualquier dificultad"
  },
  Task_95856_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 1 vez en \"Festival Devorador de Almas\""
  },
  Task_95857_Desc = {
    Text = "Pasar cualquier dificultad de \"Perfumería de humus\""
  },
  Task_95858_Desc = {
    Text = "Usa un despertador del reino ultra para ganar una vez en \"Festival Devorador de Almas\""
  },
  Task_95860_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 2 veces en \"Festival Devorador de Almas\""
  },
  Task_95861_Desc = {
    Text = "Pasar cualquier dificultad de \"Separación de hueso y sangre\""
  },
  Task_95862_Desc = {
    Text = "Usa un Despertador del Dominio del Mar Profundo para ganar 2 veces en \"Festival Devorador de Almas\""
  },
  Task_95863_Desc = {
    Text = "Pasar cualquier dificultad de \"Banquete en el nicho espiritual\""
  },
  Task_95864_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 2 veces en \"Festival Devorador de Almas\""
  },
  Task_95865_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_95866_UnlockCondDesc = {
    Text = "Primero obtén el paquete anterior"
  },
  Task_96333_Desc = {
    Text = "Logra 10 victorias en esta temporada"
  },
  Task_96333_Name = {
    Text = "10 victorias"
  },
  Task_96334_Desc = {
    Text = "Logra 3 victorias en esta temporada"
  },
  Task_96334_Name = {
    Text = "3 victorias"
  },
  Task_96335_Desc = {
    Text = "Logra 6 victorias en esta temporada"
  },
  Task_96335_Name = {
    Text = "6 victorias"
  },
  Task_96336_Desc = {
    Text = "Logra 1 victoria en esta temporada"
  },
  Task_96336_Name = {Text = "1 victoria"},
  Task_96618_Desc = {
    Text = "Usa cupones dorados 3 veces en la tienda"
  },
  Task_96619_Desc = {
    Text = "Completar 20 envíos"
  },
  Task_96620_Desc = {
    Text = "Completar 2 pruebas semanales"
  },
  Task_96621_Desc = {
    Text = "Pasar 1 vez el nivel de prueba de caos\"24\""
  },
  Task_96622_Desc = {
    Text = "Completa todas las tareas de las Pruebas Semanales durante 2 semanas"
  },
  Task_96623_Desc = {
    Text = "Pasar 1 vez por Existencia Trascendental"
  },
  Task_96624_Desc = {
    Text = "Inicio de sesión acumulado 15 días"
  },
  Task_96625_Desc = {
    Text = "Completar 20 envíos"
  },
  Task_96626_Desc = {
    Text = "Completar 2 pruebas semanales"
  },
  Task_96627_Desc = {
    Text = "Pasar 1 vez por Existencia Trascendental"
  },
  Task_96628_Desc = {
    Text = "Consumir 1800 puntos de menofín"
  },
  Task_96629_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_96630_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_96631_Desc = {
    Text = "Usa cupones dorados 3 veces en la tienda"
  },
  Task_96632_Desc = {
    Text = "Consumir 1800 puntos de menofín"
  },
  Task_96633_Desc = {
    Text = "Pasar 1 vez el nivel de prueba de\"24\"Caos"
  },
  Task_96840_Desc = {
    Text = "Mapa del más allá·conclusión"
  },
  Task_96841_Desc = {
    Text = "Superar \"La transformación del infierno\" en cualquier dificultad"
  },
  Task_96842_Desc = {
    Text = "Pasar cualquier dificultad de \"Baile Desenfrenado de Tauro\""
  },
  Task_96843_Desc = {
    Text = "Superar cualquier dificultad de \"Devastación del Alma de la Línea\""
  },
  Task_96844_Desc = {
    Text = "Superar \"Congelación de carnaval\" en dificultad locura"
  },
  Task_96845_Desc = {
    Text = "Superar \"Danza frenética de Tauro\" en dificultad locura"
  },
  Task_96846_Desc = {
    Text = "Usa un despertador del Ultra Dominio para ganar 2 veces en \"Rollos del Otro Mundo\""
  },
  Task_96847_Desc = {
    Text = "Pasar cualquier dificultad de \"Infección de Inspiración\""
  },
  Task_96848_Desc = {
    Text = "Superar \"Extensión carmesí\" en dificultad locura"
  },
  Task_96849_Desc = {
    Text = "Superar cualquier dificultad de \"Propagación sanguinolenta\""
  },
  Task_96850_Desc = {
    Text = "Pasar cualquier dificultad de \"Baile Desenfrenado de Tauro\""
  },
  Task_96851_Desc = {
    Text = "Superar cualquier dificultad de \"Propagación Carmesí\""
  },
  Task_96852_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 2 veces en \"Papiro de otro mundo\""
  },
  Task_96853_Desc = {
    Text = "Completar todos los logros de \"Papiro del Otro Mundo·Superación\""
  },
  Task_96854_Desc = {
    Text = "Superar cualquier dificultad de \"Alma de Línea Desatada\""
  },
  Task_96855_Desc = {
    Text = "Pasar cualquier dificultad de \"Fiesta Congelada\""
  },
  Task_96856_Desc = {
    Text = "Mapa del más allá·reino"
  },
  Task_96857_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 2 veces en \"Papiro de otro mundo\""
  },
  Task_96858_Desc = {
    Text = "Superar \"Alma de línea\" en dificultad locura"
  },
  Task_96859_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 1 vez en \"Papiro de Otro Mundo\""
  },
  Task_96860_Desc = {
    Text = "Superar cualquier dificultad de \"La Transformación del Infierno\""
  },
  Task_96861_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 1 vez en \"Papiro de Otro Mundo\""
  },
  Task_96862_Desc = {
    Text = "Completa el errante \"Pintura de aberración\""
  },
  Task_96863_Desc = {
    Text = "Pasar cualquier dificultad de \"Acumulación de pesadillas\""
  },
  Task_96864_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 1 vez en \"Papiro de otro mundo\""
  },
  Task_96865_Desc = {
    Text = "Completar \"Infección de inspiración\" en dificultad locura"
  },
  Task_96866_Desc = {
    Text = "Pasar cualquier dificultad de \"Acumulación de pesadillas\""
  },
  Task_96867_Desc = {
    Text = "Mapa del más allá · Locura"
  },
  Task_96868_Desc = {
    Text = "Superar cualquier dificultad de \"Fiesta Congelada\""
  },
  Task_96869_Desc = {
    Text = "Pasar cualquier dificultad de \"Infección de Inspiración\""
  },
  Task_96870_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 2 veces en \"Papiro de otros mundos\""
  },
  Task_96871_Desc = {
    Text = "Superar \"Cambio del infierno\" en dificultad locura"
  },
  Task_96872_Desc = {
    Text = "Superar \"Pila de pesadillas\" en dificultad locura"
  },
  Task_96873_Desc = {
    Text = "Usa un despertador del Ultra Dominio para ganar 1 vez en \"Papiro de Otro Mundo\""
  },
  Task_97192_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_97193_Desc = {
    Text = "Completar 20 asignaciones"
  },
  Task_97194_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_97195_Desc = {
    Text = "Completa 1 vez el nivel de prueba de Dursayn"
  },
  Task_97196_Desc = {
    Text = "Completa 2 pruebas semanales"
  },
  Task_97197_Desc = {
    Text = "Valor de entrenamiento especial en la Zona de Desastre alcanza 100"
  },
  Task_97198_Desc = {
    Text = "Consumir 1800 puntos de menofín"
  },
  Task_97199_Desc = {
    Text = "Pasar 1 vez Existencia Trascendental"
  },
  Task_97200_Desc = {
    Text = "Pasar 1 vez Existencia Trascendental"
  },
  Task_97201_Desc = {
    Text = "Consumir 1800 puntos de menofín"
  },
  Task_97202_Desc = {
    Text = "Completar la misión diaria 3 veces"
  },
  Task_97203_Desc = {
    Text = "Completa 1 vez el nivel de prueba de Dursayn"
  },
  Task_97243_Desc = {
    Text = "Completar 20 tareas de asignación"
  },
  Task_97244_Desc = {
    Text = "Completar las pruebas semanales durante 2 semanas"
  },
  Task_97245_Desc = {
    Text = "Valor de entrenamiento especial de Zona de Desastre alcanzado 100"
  },
  Task_97246_Desc = {
    Text = "Completa 3 misiones diarias"
  },
  Task_97309_Desc = {
    Text = "Resonancia 6 veces en el evento de investigación \"@1@2\""
  },
  Task_97309_Desc2 = {
    Text = "En el evento de investigación \"Banquete\" resuena 6 veces"
  },
  Task_97309_Name2 = {
    Text = "Eco de Gula III"
  },
  Task_97310_Desc = {
    Text = "Resonancia 9 veces en el evento de investigación \"@1@2\""
  },
  Task_97310_Desc2 = {
    Text = "Resonancia 9 veces en el evento de investigación \"Banquete\""
  },
  Task_97310_Name2 = {
    Text = "Eco de Gula IV"
  },
  Task_97311_Desc = {
    Text = "Resuena 2 veces en el evento de investigación \"@1@2\""
  },
  Task_97311_Desc2 = {
    Text = "Resuena 2 veces en el evento de investigación \"banquete\""
  },
  Task_97311_Name2 = {
    Text = "Eco de Gula"
  },
  Task_97312_Desc = {
    Text = "Resonancia 4 veces en el evento de investigación \"@1@2\""
  },
  Task_97312_Desc2 = {
    Text = "En el evento de investigación \"Banquete\" resuena 4 veces"
  },
  Task_97312_Name2 = {
    Text = "Eco de Gula II"
  },
  Task_97322_Desc = {
    Text = "Al derrotar al \"Muñeco de la marea corrupta\" mientras se protege perfectamente el Velo de los Sueños del Mar."
  },
  Task_97322_Name = {
    Text = "Una promesa, una vigilancia. Ocultar"
  },
  Task_97673_Desc = {
    Text = "Completar \"Texto temporal\" en dificultad locura"
  },
  Task_97674_Desc = {
    Text = "Completar \"Texto temporal\" en dificultad locura"
  },
  Task_97675_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_97676_Desc = {
    Text = "Texto temporal·Completar la fase"
  },
  Task_97677_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_97678_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 1 vez en \"Texto temporal\""
  },
  Task_97679_Desc = {
    Text = "Completar todos los logros de \"Texto temporal·Superar el nivel\""
  },
  Task_97680_Desc = {
    Text = "Superar \"Texto temporal\" en dificultad locura"
  },
  Task_97681_Desc = {
    Text = "Completar \"Texto provisional\" en dificultad locura"
  },
  Task_97682_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_97683_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_97684_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_97685_Desc = {
    Text = "Completar \"Texto temporal\" en dificultad locura"
  },
  Task_97686_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 1 vez en \"Texto Temporal\""
  },
  Task_97687_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 1 vez en \"Texto Temporal\""
  },
  Task_97688_Desc = {
    Text = "Completar \"Texto temporal\" en dificultad locura"
  },
  Task_97689_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_97690_Desc = {
    Text = "Usa un despertador del reino ultra para ganar 2 veces en \"Texto Temporal\""
  },
  Task_97691_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_97692_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 1 vez en \"Texto Temporal\""
  },
  Task_97693_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_97694_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 2 veces en \"Texto Temporal\""
  },
  Task_97695_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_97696_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 2 veces en \"Texto Temporal\""
  },
  Task_97697_Desc = {
    Text = "Completar \"Texto provisional\" en dificultad locura"
  },
  Task_97698_Desc = {
    Text = "Texto temporal·Locura"
  },
  Task_97699_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_97700_Desc = {
    Text = "Texto temporal·Ámbito"
  },
  Task_97701_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 2 veces en \"Texto Temporal\""
  },
  Task_97702_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_97703_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_97704_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_97705_Desc = {
    Text = "Completar \"Texto temporal\" en cualquier dificultad"
  },
  Task_97855_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 1 vez en \"Nuevas cosas bajo el sol\""
  },
  Task_97856_Desc = {
    Text = "Inicio de sesión acumulado 6 días"
  },
  Task_97857_Desc = {
    Text = "Inicio de sesión acumulado 4 días"
  },
  Task_97858_Desc = {
    Text = "Completar \"Jardín poético\" en dificultad locura"
  },
  Task_97859_Desc = {
    Text = "Completar Paisaje onírico \"Adiós, Nunca Jamás\""
  },
  Task_97860_Desc = {
    Text = "Inicio de sesión acumulado 3 días"
  },
  Task_97861_Desc = {
    Text = "Completar todos los logros de \"Nuevas cosas bajo el sol·Superación\""
  },
  Task_97862_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 2 veces en \"Nuevas cosas bajo el sol\""
  },
  Task_97863_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 1 vez en \"Nuevas cosas bajo el sol\""
  },
  Task_97864_Desc = {
    Text = "Superar \"Regreso a la antigua tierra\" en dificultad locura"
  },
  Task_97865_Desc = {
    Text = "Nuevas cosas bajo el sol·Completado"
  },
  Task_97866_Desc = {
    Text = "Nuevas cosas bajo el sol·reino"
  },
  Task_97867_Desc = {
    Text = "Superar \"Cuento de hadas perfecto\" en dificultad locura"
  },
  Task_97868_Desc = {
    Text = "Pasar cualquier dificultad de \"Jardín Poético\""
  },
  Task_97869_Desc = {
    Text = "Usa un despertador del Ultra Dominio para ganar 1 vez en \"Nuevas cosas bajo el sol\""
  },
  Task_97870_Desc = {
    Text = "Pasar cualquier dificultad de \"Sueño mecánico\""
  },
  Task_97871_Desc = {
    Text = "Superar \"Enfrentando el Sol Negro\" en dificultad locura"
  },
  Task_97872_Desc = {
    Text = "Pasar cualquier dificultad de \"Enfrentando el Sol Negro\""
  },
  Task_97873_Desc = {
    Text = "Superar cualquier dificultad de \"Cuento de Hadas Perfecto\""
  },
  Task_97874_Desc = {
    Text = "Usa un despertador del reino de la carne para ganar 2 veces en \"Nuevas cosas bajo el sol\""
  },
  Task_97875_Desc = {
    Text = "Inicio de sesión acumulado 5 días"
  },
  Task_97876_Desc = {
    Text = "Superar cualquier dificultad de \"Regreso a un viejo lugar\""
  },
  Task_97877_Desc = {
    Text = "Inicio de sesión acumulado 7 días"
  },
  Task_97878_Desc = {
    Text = "Superar \"Sueño mecánico\" en dificultad locura"
  },
  Task_97879_Desc = {
    Text = "Pasar cualquier dificultad de \"Enfrentando el Sol Negro\""
  },
  Task_97880_Desc = {
    Text = "Inicio de sesión acumulado 2 días"
  },
  Task_97881_Desc = {
    Text = "Superar cualquier dificultad de \"Cuento de Hadas Perfecto\""
  },
  Task_97882_Desc = {
    Text = "Pasar cualquier dificultad de \"Sueño mecánico\""
  },
  Task_97883_Desc = {
    Text = "Usa un despertador del reino del caos para ganar 1 vez en \"Nuevas cosas al sol\""
  },
  Task_97884_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_97885_Desc = {
    Text = "Nuevas cosas bajo el sol · Locura"
  },
  Task_97886_Desc = {
    Text = "7 días de inicio de sesión"
  },
  Task_97887_Desc = {
    Text = "Usa un despertador del Ultra Dominio para ganar 2 veces en \"Nuevas cosas bajo el sol\""
  },
  Task_97888_Desc = {
    Text = "Superar cualquier dificultad de \"Regreso a un lugar conocido\""
  },
  Task_97889_Desc = {
    Text = "Usa un despertador del Dominio del mar profundo para ganar 2 veces en \"Nuevas cosas bajo el sol\""
  },
  Task_97890_Desc = {
    Text = "Pasar cualquier dificultad de \"Jardín Poético\""
  },
  Task_97952_Desc = {
    Text = "Despertar acumulado 100 veces"
  },
  Task_97953_Desc = {
    Text = "Completar 20 asignaciones"
  },
  Task_97954_Desc = {
    Text = "Despertar acumulado 100 veces"
  },
  Task_97955_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_97956_Desc = {
    Text = "Pasar 1 vez por Existencia Trascendental"
  },
  Task_97957_Desc = {
    Text = "Consumir 1500 puntos de Morfina"
  },
  Task_97958_Desc = {
    Text = "Completar 20 asignaciones"
  },
  Task_97959_Desc = {
    Text = "Completar 20 envíos"
  },
  Task_97960_Desc = {
    Text = "Consumir 1500 puntos de Morfina"
  },
  Task_97961_Desc = {
    Text = "Acumular 100000 rosas doradas"
  },
  Task_97962_Desc = {
    Text = "Completar 20 envíos"
  },
  Task_97963_Desc = {
    Text = "Completar 2 pruebas semanales"
  },
  Task_97964_Desc = {
    Text = "Completa 2 pruebas semanales"
  },
  Task_97965_Desc = {
    Text = "Acumular 100000 rosas doradas"
  },
  Task_97966_Desc = {
    Text = "Pasar 1 vez por Existencia Trascendental"
  },
  Task_97967_Desc = {
    Text = "Inicio de sesión acumulado 1 día"
  },
  Task_98151_Desc = {
    Text = "Texto temporal·Exclusivo temporal"
  },
  Task_98347_Desc = {
    Text = "Logra 10 victorias en esta temporada"
  },
  Task_98347_Name = {
    Text = "10 victorias"
  },
  Task_98348_Desc = {
    Text = "Logra 3 victorias en esta temporada"
  },
  Task_98348_Name = {
    Text = "3 victorias"
  },
  Task_98349_Desc = {
    Text = "Logra 6 victorias en esta temporada"
  },
  Task_98349_Name = {
    Text = "6 victorias"
  },
  Task_98350_Desc = {
    Text = "Logra 1 victoria en esta temporada"
  },
  Task_98350_Name = {Text = "1 victoria"},
  Task_98505_Desc = {
    Text = "Completar el errante \"El día inmortal\""
  },
  Task_98505_Name = {
    Text = "Día de la ruptura del placer"
  },
  Task_98700_Desc = {
    Text = "Inicio de sesión acumulado 15 días"
  },
  Task_98701_Desc = {
    Text = "Completa todas las tareas de la Prueba Semanal durante 2 semanas"
  }
})
return Text_Task
