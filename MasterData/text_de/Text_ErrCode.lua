__reload_all = true
local System = require("System.System")
local readonly = System.readonly
local Text_ErrCode = readonly({
  ErrCode_CMD_UNDEFINED_Desc = {
    Text = "Befehl existiert nicht"
  },
  ErrCode_ERR_ACTIVITY_FINISH_Desc = {
    Text = "Event beendet"
  },
  ErrCode_ERR_ACTIVITY_LOGINDAILY_Desc = {
    Text = "Nicht genug Anmeldetage, keine Belohnung verfügbar"
  },
  ErrCode_ERR_ACTIVITY_NOT_CONDITION_Desc = {
    Text = "Teilnahmebedingungen nicht erfüllt"
  },
  ErrCode_ERR_ACTIVITY_NOT_FIND_Desc = {
    Text = "Dieses Event existiert nicht"
  },
  ErrCode_ERR_ACTIVITY_NOT_HANDLE_CLASS_Desc = {
    Text = "Event nicht entwickelt"
  },
  ErrCode_ERR_ACTIVITY_NOT_OPEN_Desc = {
    Text = "Event noch nicht gestartet"
  },
  ErrCode_ERR_ACTIVITY_TASK_NOT_FINISH_Desc = {
    Text = "Event-Aufgabe nicht abgeschlossen"
  },
  ErrCode_ERR_ACTIVITY_TRIALSTAGE_FAIL_Desc = {
    Text = "Test-Event, unvollständige Level können keine Belohnungen erhalten"
  },
  ErrCode_ERR_ACTIVITY_TRIAL_NOT_STAGE_Desc = {
    Text = "Im Test-Event, Level nicht gefunden"
  },
  ErrCode_ERR_ASSISTED_ONCE_Desc = {
    Text = "Dieser Geheimnishüter hat dir bei dieser Aktion bereits einmal Unterstützung gewährt."
  },
  ErrCode_ERR_ASSIST_NEED_FOLLOW_EACHOTHER_Desc = {
    Text = "Bei dieser Aktion können nur wechselseitig verbundene Geheimnisträger Unterstützung gewähren."
  },
  ErrCode_ERR_ASSIST_STAR_LIMIT_Desc = {
    Text = "Die Anzahl der häufig verwendeten Unterstützungsschutzherren hat das Maximum erreicht. Bitte passen Sie die Liste der häufig verwendeten Unterstützung an"
  },
  ErrCode_ERR_AWAKER_NOT_ARRIVED_LEVEL_Desc = {
    Text = "Fähigkeitsaufstieg nicht erreicht"
  },
  ErrCode_ERR_AWAKER_NOT_BREAKLEVEL_Desc = {
    Text = "Wachaufkörperstufe nicht ausreichend"
  },
  ErrCode_ERR_AWAKER_START_DROP_DATE_Desc = {
    Text = "Der Erwecker ist noch nicht freigeschaltet"
  },
  ErrCode_ERR_AWAKER_USED_Desc = {
    Text = "Erwachte wurde bereits verwendet"
  },
  ErrCode_ERR_AlREADY_BAN_Desc = {
    Text = "Nicht erneut blockieren"
  },
  ErrCode_ERR_BANNED_Desc = {
    Text = "Du wurdest von der anderen Person auf die schwarze Liste gesetzt, du kannst keine Aktionen ausführen"
  },
  ErrCode_ERR_BANNED_FOLLOW_LIKE_Desc = {
    Text = "Du wurdest von der anderen Person auf die schwarze Liste gesetzt, du kannst keine Likes oder Follows mehr senden"
  },
  ErrCode_ERR_BAN_FOLLOW_LIKE_Desc = {
    Text = "Du hast die andere Person auf die schwarze Liste gesetzt, du kannst keine Likes oder Follows mehr senden"
  },
  ErrCode_ERR_BAN_NUM_LIMIT_Desc = {
    Text = "Maximale Anzahl an Blockierungen erreicht"
  },
  ErrCode_ERR_BATTLE_CREATE_FAILED_Desc = {
    Text = "Kampferstellung fehlgeschlagen"
  },
  ErrCode_ERR_BATTLE_FINISH_Desc = {
    Text = "Kampf beendet"
  },
  ErrCode_ERR_BP_BUYLEVEL_NOT_ENOUGH_Desc = {
    Text = "Nicht genügend Währung für den Kauf des Passgrades"
  },
  ErrCode_ERR_BP_FAIL_Desc = {
    Text = "Operation fehlgeschlagen"
  },
  ErrCode_ERR_BP_NOT_CONFIG_PRIZE_Desc = {
    Text = "Zugangsberechtigung nicht konfiguriert, Kaufprivilegpreis"
  },
  ErrCode_ERR_BP_PRIVILEGELEVEL_MAX_Desc = {
    Text = "Zugangsprivileg-Stufe ist voll, kann nicht erneut gekauft werden"
  },
  ErrCode_ERR_BP_PRIVILEGE_LEVEL_NOT_ENOUGH_Desc = {
    Text = "Privilegienlevel zu niedrig, kann nicht beansprucht werden"
  },
  ErrCode_ERR_BP_REWARD_NOT_EXISTS_Desc = {
    Text = "Belohnung existiert nicht"
  },
  ErrCode_ERR_BP_REWARD_RECEIVED_Desc = {
    Text = "Belohnung abgeholt"
  },
  ErrCode_ERR_BUY_TICKET_NO_MONEY_Desc = {
    Text = "Silberprimus unzureichend"
  },
  ErrCode_ERR_BUY_TICKET_NO_TIMES_Desc = {
    Text = "Unzureichende Kaufanzahl"
  },
  ErrCode_ERR_CANT_ENCHANCE_RELIC_Desc = {
    Text = "Schöpfung unterstützt keine Verstärkung"
  },
  ErrCode_ERR_CARD_MAX_LEVEL_Desc = {
    Text = "Diese Karte hat das maximale Level erreicht und kann nicht verstärkt werden"
  },
  ErrCode_ERR_CARD_NOT_UPDRADE_Desc = {
    Text = "Diese Karte kann nicht verstärkt werden"
  },
  ErrCode_ERR_CARD_REVIEW_CONTAINS_BLOCKED_WORD_Desc = {
    Text = "Enthält blockierte Wörter"
  },
  ErrCode_ERR_CARD_REVIEW_DUPLICATE_COMMENT_Desc = {
    Text = "Kommentar wiederholen"
  },
  ErrCode_ERR_CARD_REVIEW_DUPLICATE_DELETE_Desc = {
    Text = "Wiederholtes Löschen"
  },
  ErrCode_ERR_CARD_REVIEW_DUPLICATE_LIKE_Desc = {
    Text = "Wiederholtes Lob"
  },
  ErrCode_ERR_CARD_REVIEW_DUPLICATE_UNLIKE_Desc = {
    Text = "Wiederholen Sie das Abbrechen des Lobes"
  },
  ErrCode_ERR_CARD_REVIEW_LENGTH_EXCEEDED_Desc = {
    Text = "Länge überschreitet das Limit"
  },
  ErrCode_ERR_CARD_REVIEW_LIKE_ALREADY_DELETED_Desc = {
    Text = "Der Kommentar wurde gelöscht"
  },
  ErrCode_ERR_CARD_REVIEW_TIMEOUT_Desc = {
    Text = "Kommentarzeitüberschreitung"
  },
  ErrCode_ERR_CARD_UPGRADE_NOT_NUMBER_Desc = {
    Text = "Exklusive Karte aufgewertet, keine Versuche mehr"
  },
  ErrCode_ERR_CHALLENGE_NOT_FIND_PLOT_Desc = {
    Text = "Keine Handlungsstränge für Dungeon-Herausforderungen gefunden"
  },
  ErrCode_ERR_CHALLENGE_NOT_FIND_TASK_Desc = {
    Text = "Keine Handlungsstränge für Dungeon-Herausforderungen gefunden"
  },
  ErrCode_ERR_CHALLENGE_NOT_IN_STAGEGROUP_Desc = {
    Text = "Traumtauchen-Daten werden aktualisiert. Bitte versuche es später erneut."
  },
  ErrCode_ERR_CHALLENGE_TASK_FINISH_Desc = {
    Text = "Herausforderung abgeschlossen, Belohnung nicht erneut verfügbar"
  },
  ErrCode_ERR_CHALLENGE_TASK_RUNING_Desc = {
    Text = "Herausforderung nicht abgeschlossen, Belohnung nicht verfügbar"
  },
  ErrCode_ERR_CHAPTER_PRIZE_CONDITION_Desc = {
    Text = "Kapitelbelohnung nicht erreicht"
  },
  ErrCode_ERR_CHAPTER_PRIZE_FINISH_Desc = {
    Text = "Kapitelbelohnung erhalten"
  },
  ErrCode_ERR_CHOOSE_GEAR_NOT_FIND_Desc = {
    Text = "Aktueller Knotenpunkt nicht gefunden"
  },
  ErrCode_ERR_CHREATE_ROLE_Desc = {
    Text = "Charaktername doppelt"
  },
  ErrCode_ERR_CLIENT_DATA_Desc = {
    Text = "Client-Datenfehler"
  },
  ErrCode_ERR_CLOSE_GEAR_NOT_FIND_Desc = {
    Text = "Geschlossener aktueller Knotenpunkt nicht gefunden"
  },
  ErrCode_ERR_CONFIG_Desc = {
    Text = "Konfigurationsfehler"
  },
  ErrCode_ERR_COURSE_CREDIT_NOT_ENOUGH_Desc = {
    Text = "Keine Belohnung einlösbar"
  },
  ErrCode_ERR_COURSE_MODULE_NOT_FINISH_Desc = {
    Text = "Belohnung noch nicht abholbar"
  },
  ErrCode_ERR_COURSE_NOT_BARRIES_DATA_Desc = {
    Text = "Keine Level-Punktedaten"
  },
  ErrCode_ERR_COURSE_NOT_FIND_COPIES_Desc = {
    Text = "Keine Aufgabenpunkte für dieses Dungeon"
  },
  ErrCode_ERR_COURSE_NOT_FIND_MODULE_Desc = {
    Text = "Modul der Aufgabe nicht gefunden"
  },
  ErrCode_ERR_COURSE_NOT_FIND_TASK_Desc = {
    Text = "Aufgabe nicht gefunden"
  },
  ErrCode_ERR_COURSE_NOT_FIND_UNIT_Desc = {
    Text = "Keine Themeneinheitsdaten gefunden"
  },
  ErrCode_ERR_COURSE_PRIZE_Desc = {
    Text = "Modul eingereicht, keine erneute Einreichung nötig"
  },
  ErrCode_ERR_COURSE_TASK_CONDITION_NOT_FINISH_Desc = {
    Text = "Unteraufgabe der Aufgabe nicht abgeschlossen"
  },
  ErrCode_ERR_COURSE_TASK_FINISH_Desc = {
    Text = "Aufgabe abgeschlossen"
  },
  ErrCode_ERR_COURSE_UNIT_NOT_FINISH_Desc = {
    Text = "Aufgaben im Modul noch nicht abgeschlossen, Einreichung nicht möglich"
  },
  ErrCode_ERR_CREATE_ROLE_CLOSE_Desc = {
    Text = "Registrierung neuer Geheimnishüter derzeit pausiert"
  },
  ErrCode_ERR_CREATE_ROLE_Desc = {
    Text = "Keine Charaktere vorhanden, Erstellen erforderlich"
  },
  ErrCode_ERR_CUSTOM_CMD_USE_LIMIT_Desc = {
    Text = "Die Anzahl der benutzerdefinierten Befehle hat das Limit erreicht"
  },
  ErrCode_ERR_ENCHANCE_RELIC_EXIST_Desc = {
    Text = "Objekt erfolgreich verstärkt"
  },
  ErrCode_ERR_ENERGY_STORE_MAX_Desc = {
    Text = "Menophin ist ausreichend, keine Auffüllung nötig"
  },
  ErrCode_ERR_ENHANCE_RELIC_Desc = {
    Text = "Derzeit ist keine Opferzeremonie möglich"
  },
  ErrCode_ERR_EQUIP_NOT_FIND_Desc = {
    Text = "Schmuckstück nicht vorhanden"
  },
  ErrCode_ERR_EVENT_AREA_NOT_MATCH_Desc = {
    Text = "Ereignisbereich Fehler"
  },
  ErrCode_ERR_EVENT_CHOOSE_CARD_DATA_Desc = {
    Text = "Ereignis Auswahlkarte existiert nicht"
  },
  ErrCode_ERR_EVENT_CHOOSE_CARD_NUM_MAX_Desc = {
    Text = "Ereignis Auswahlkartenanzahl zu hoch"
  },
  ErrCode_ERR_EVENT_CHOOSE_RELIC_DATA_Desc = {
    Text = "Ereignis Auswahlobjekt existiert nicht"
  },
  ErrCode_ERR_EVENT_CHOOSE_RELIC_NUM_MAX_Desc = {
    Text = "Ereignis Auswahlobjektanzahl zu hoch"
  },
  ErrCode_ERR_EVENT_CONFIG_NOTYPE_Desc = {
    Text = "Fehler im Dungeon-Ereignistyp in der Konfigurationstabelle"
  },
  ErrCode_ERR_EVENT_DATA_Desc = {
    Text = "Ereignisdaten Fehler"
  },
  ErrCode_ERR_EVENT_DROP_CARD_NO_REFRESH_NUM_Desc = {
    Text = "Kampfdrops können unendlich oft Karten aktualisieren"
  },
  ErrCode_ERR_EVENT_DROP_RELIC_NO_REFRESH_NUM_Desc = {
    Text = "Kampfdrops können unendlich oft Schöpfungen aktualisieren"
  },
  ErrCode_ERR_EVENT_FINISH_Desc = {
    Text = "Dungeon-Ereignis abgeschlossen"
  },
  ErrCode_ERR_EVENT_NOT_FIND_Desc = {
    Text = "Dungeon-Ereignis existiert nicht"
  },
  ErrCode_ERR_EVENT_NOT_MONEY_ENOUGT_Desc = {
    Text = "Nicht genug Silber, um zu kaufen"
  },
  ErrCode_ERR_EVENT_NOT_NODE_Desc = {
    Text = "Ereignis Knoten nicht gefunden"
  },
  ErrCode_ERR_EVENT_RANDOM_POND_Desc = {
    Text = "Ereignis Zufallspool keine Daten"
  },
  ErrCode_ERR_EVENT_REST_FUNCLOCK_Desc = {
    Text = "Funktion des Verbindungspunktes wurde gesperrt"
  },
  ErrCode_ERR_EVENT_REST_FUNC_SELECT_Desc = {
    Text = "Lagerfunktion wurde gewählt, kann nicht erneut gewählt werden"
  },
  ErrCode_ERR_EVENT_REST_NOT_USENUM_Desc = {
    Text = "Lagerfunktion hat keine Nutzungen mehr"
  },
  ErrCode_ERR_EVENT_SHOP_NOT_REFRESH_NUM_Desc = {
    Text = "Ereignis-Shop keine Auffrischungen mehr"
  },
  ErrCode_ERR_EVENT_SHOP_NOT_REMOVECARD_Desc = {
    Text = "Ereignis-Shop Kartenlöschungen aufgebraucht"
  },
  ErrCode_ERR_EVENT__CHOOSE_CARD_NUM_Desc = {
    Text = "Ereignis Auswahlkartenanzahl unzureichend"
  },
  ErrCode_ERR_EVENT__CHOOSE_RELIC_NUM_Desc = {
    Text = "Ereignis Auswahlobjektanzahl unzureichend"
  },
  ErrCode_ERR_EXCLUSIVECARD_CARD_CONFIG_NOT_FOUND_Desc = {
    Text = "Spezielle Karteninformationen nicht gefunden"
  },
  ErrCode_ERR_EXCLUSIVECARD_ROLE_NOT_FOUND_Desc = {
    Text = "Upgrade-Pfad ohne Charakter-ID"
  },
  ErrCode_ERR_EXCLUSIVE_CARD_INVALID_Desc = {
    Text = "Exklusive Karte nicht freigeschaltet"
  },
  ErrCode_ERR_EXCLUSIVE_CARD_NOT_CHANGE_Desc = {
    Text = "Exklusive Karte unverändert, Wechsel nicht möglich"
  },
  ErrCode_ERR_EXCLUSIVE_CARD_NOT_SWITCH_Desc = {
    Text = "Exklusive Karte wechseln fehlgeschlagen"
  },
  ErrCode_ERR_EXCLUSIVE_CARD_NOT_UPGRADE_SWITCH_Desc = {
    Text = "Exklusive Karte nicht aufgewertet, Wechsel nicht möglich"
  },
  ErrCode_ERR_EXCLUSIVE_CARD_UUID_NOT_FOUND_Desc = {
    Text = "UUID der speziellen Karte nicht gefunden"
  },
  ErrCode_ERR_EXPIRED_SUPPORTLIST_Desc = {
    Text = "Der Unterstützungsmodus ist abgelaufen. Bitte aktualisieren Sie die Unterstützungsliste und wählen Sie einen neuen Unterstützungsmodus aus."
  },
  ErrCode_ERR_FACTORY_COMPOSE_ITEM_LOCK_Desc = {
    Text = "Synthesegegenstand nicht freigeschaltet"
  },
  ErrCode_ERR_FACTORY_COMPOSE_NOT_CURRENCY_Desc = {
    Text = "Nicht genügend Währung für die Synthese von Gegenständen"
  },
  ErrCode_ERR_FACTORY_COMPOSE_NOT_ITEMS_Desc = {
    Text = "Nicht genügend andere Objekte für die Synthese von Gegenständen"
  },
  ErrCode_ERR_FACTORY_EXIST_Desc = {
    Text = "Gebäude existiert bereits, kann nicht erneut gebaut werden"
  },
  ErrCode_ERR_FACTORY_HAVE_ACTOR_Desc = {
    Text = "Position bereits von einem Erwachten belegt, kann nicht betreten werden"
  },
  ErrCode_ERR_FACTORY_MAX_LEVEL_Desc = {
    Text = "Gebäude hat das maximale Level erreicht"
  },
  ErrCode_ERR_FACTORY_NOT_EXIST_Desc = {
    Text = "Gebäude existiert nicht"
  },
  ErrCode_ERR_FACTORY_UPGRADE_CONDITION_Desc = {
    Text = "Bedingungen für Upgrade/Bau unzureichend"
  },
  ErrCode_ERR_FACTORY_UPGRADE_ITEMS_Desc = {
    Text = "Nicht genügend Gegenstände für das Upgrade/Bau"
  },
  ErrCode_ERR_GAIN_BATTLE_PRIZE_Desc = {
    Text = "Aktueller Knoten hat keine Belohnung zum Abholen"
  },
  ErrCode_ERR_GAMECOPY_CHALLENGETIMES_NOT_ENOUGH_Desc = {
    Text = "Keine Herausforderungen"
  },
  ErrCode_ERR_GAMECOPY_ENERGY_NOT_ENOUGH_Desc = {
    Text = "Die aktuelle Gesundheit ist zu niedrig, du befindest dich bereits im Zustand der Schwäche"
  },
  ErrCode_ERR_GAMECOPY_MOPPING_LOCK_Desc = {
    Text = "Dungeon-Erkundungsstufe 2 erforderlich"
  },
  ErrCode_ERR_GAMECOPY_NOF_FINISH_Desc = {
    Text = "Nach erfolgreicher Erkundung sofortige Erkundung möglich"
  },
  ErrCode_ERR_GAMECOPY_NOT_Desc = {
    Text = "Dungeon-Fehler"
  },
  ErrCode_ERR_GAMECOPY_NOT_FIND_Desc = {
    Text = "Kein Dungeon gefunden"
  },
  ErrCode_ERR_GEAR_BLOCK_Desc = {
    Text = "Knotenpunkt nicht freigeschaltet"
  },
  ErrCode_ERR_GEAR_FINISH_Desc = {
    Text = "Knotenpunkt abgeschlossen"
  },
  ErrCode_ERR_GEAR_NOT_FINISH_Desc = {
    Text = "Knotenpunkt nicht abgeschlossen"
  },
  ErrCode_ERR_GEAR_NOT_NEIGHBORING_Desc = {
    Text = "Knoten nicht benachbart"
  },
  ErrCode_ERR_GEAR_SHOP_NOT_NUM_Desc = {
    Text = "Nicht genug Laden-Refreshs"
  },
  ErrCode_ERR_HOME_PLAYERLEVEL_LOCK_Desc = {
    Text = "Spielerlevel zu niedrig"
  },
  ErrCode_ERR_ILLEGAL_CHARACTER_Desc = {
    Text = "Beschreibung enthält illegale Zeichen, bitte erneut eingeben"
  },
  ErrCode_ERR_INOTHERBATTLE_Desc = {
    Text = "Gegner ist in Untersuchung oder anderem Modus"
  },
  ErrCode_ERR_INVALID_INDEX_Desc = {
    Text = "Falscher Indexwert"
  },
  ErrCode_ERR_INVITE_EACH_Desc = {
    Text = "Sie sind bereits der Einlader der anderen Seite"
  },
  ErrCode_ERR_INVITE_REPEAT_Desc = {
    Text = "Einladender vorhanden"
  },
  ErrCode_ERR_IN_COPIES_Desc = {
    Text = "Dungeon-Statusfehler, bitte neu einloggen"
  },
  ErrCode_ERR_IN_PVP_WATCH_Desc = {
    Text = "Du schaust bereits zu."
  },
  ErrCode_ERR_ITEM_BAG_FULL_Desc = {
    Text = "Rucksack voll"
  },
  ErrCode_ERR_ITEM_CHARGES_USEDUP_Desc = {
    Text = "Heute wurde das Kauf-Limit erreicht"
  },
  ErrCode_ERR_ITEM_HAS_BEEN_EQUIP_Desc = {
    Text = "Gegenstand ist ausgerüstet"
  },
  ErrCode_ERR_ITEM_HAS_LOCKED_Desc = {
    Text = "Gegenstand ist gesperrt"
  },
  ErrCode_ERR_ITEM_HAS_UNLOCKED_Desc = {
    Text = "Gegenstand nicht gesperrt"
  },
  ErrCode_ERR_ITEM_MAX_STAGE_Desc = {
    Text = "Gegenstand hat das maximale Level erreicht"
  },
  ErrCode_ERR_ITEM_NOT_ENOUGH_Desc = {
    Text = "Nicht genug Gegenstände"
  },
  ErrCode_ERR_ITEM_NOT_FIND_Desc = {
    Text = "Gegenstand nicht gefunden"
  },
  ErrCode_ERR_ITEM_NOT_MATCH_Desc = {
    Text = "Gegenstand nicht passend"
  },
  ErrCode_ERR_ITEM_NOT_USE_Desc = {
    Text = "Gegenstand nicht nutzbar"
  },
  ErrCode_ERR_ITEM_REPEAT_Desc = {
    Text = "Gegenstand doppelt"
  },
  ErrCode_ERR_ITEM_START_DROP_DATE_Desc = {
    Text = "Schicksalsrad oder Schlüsselbefehl noch nicht verfügbar"
  },
  ErrCode_ERR_ITEM_SUB_NUM_FAULT_Desc = {
    Text = "Falsche Anzahl an Gegenständen verwendet"
  },
  ErrCode_ERR_ITEM_UNUSABLE_Desc = {
    Text = "Gegenstand nicht nutzbar"
  },
  ErrCode_ERR_LAST_GEAR_NOT_FIND_Desc = {
    Text = "Letzter ausgelöster Knoten nicht gefunden"
  },
  ErrCode_ERR_LEAVE_NOT_CONDITION_Desc = {
    Text = "Nicht genug Energie für Portal, benötigt {s1} Energie"
  },
  ErrCode_ERR_LEVEL_MAX_Desc = {
    Text = "Maximales Level erreicht"
  },
  ErrCode_ERR_LOCKED_Desc = {
    Text = "Nicht freigeschaltet"
  },
  ErrCode_ERR_LOCK_COPIESAREA_Desc = {
    Text = "Dungeon-Bereich noch nicht freigeschaltet"
  },
  ErrCode_ERR_LOCK_COPIESPLOTMOPPING_Desc = {
    Text = "Handlungsstrang-Raid noch nicht freigeschaltet"
  },
  ErrCode_ERR_LOCK_COPIES_Desc = {
    Text = "Gewählter Dungeon nicht freigeschaltet"
  },
  ErrCode_ERR_LOCK_SROTYLINE_Desc = {
    Text = "Gewählte Storyline nicht freigeschaltet"
  },
  ErrCode_ERR_LOGIN_SERVER_Desc = {
    Text = "Serveranmeldefehler"
  },
  ErrCode_ERR_MAIL_ITEM_GAIN_Desc = {
    Text = "Anhang erhalten"
  },
  ErrCode_ERR_MAIL_NOT_FIND_Desc = {
    Text = "E-Mail existiert nicht"
  },
  ErrCode_ERR_MATCH_FAIL_Desc = {
    Text = "Match fehlgeschlagen"
  },
  ErrCode_ERR_MAXSUMMONLIMIT_Desc = {
    Text = "Maximale Anzahl an Erwachensvorgängen erreicht!"
  },
  ErrCode_ERR_MONEYCHALLENGE_NOT_CHALLENGE_Desc = {
    Text = "Gold-Dungeon nicht herausforderbar"
  },
  ErrCode_ERR_MONEYCHALLENGE_NOT_CHOOSE_ROUSE_Desc = {
    Text = "Bitte wählen Sie den Erweckten für den Einsatz"
  },
  ErrCode_ERR_MONEYCHALLENGE_NOT_CONDITION_Desc = {
    Text = "Gold-Dungeon nicht freigeschaltet - bitte beende den bestimmten Erkundungsdungeon"
  },
  ErrCode_ERR_NAME_CHANGE_COOLTIME_Desc = {
    Text = "Die Wartezeit für eine erneute Namensänderung ist noch nicht abgelaufen. Bitte warten."
  },
  ErrCode_ERR_NAME_ILLEGAL_CHARACTER_Desc = {
    Text = "Der Name enthält unzulässige Zeichen. Bitte erneut eingeben."
  },
  ErrCode_ERR_NAME_NOT_LENGTH_Desc = {
    Text = "Die Namenslänge ist ungültig. Es müssen 2–4 Zeichen sein."
  },
  ErrCode_ERR_NOTE_LENGTH_LIMIT_Desc = {
    Text = "Zeichenfolge zu lang"
  },
  ErrCode_ERR_NOTE_LENGTH_SHORT_Desc = {
    Text = "Eingabe zu kurz"
  },
  ErrCode_ERR_NOT_ENOUGH_INTEGRAL_Desc = {
    Text = "Nicht genügend Punkte"
  },
  ErrCode_ERR_NOT_HAVE_ITEM_Desc = {
    Text = "Sie haben diesen Gegenstand nicht"
  },
  ErrCode_ERR_NOT_IN_PVP_Desc = {
    Text = "Der andere Spieler hat PvP verlassen."
  },
  ErrCode_ERR_NOT_IN_PVP_WATCH_Desc = {
    Text = "Du schaust nicht mehr zu."
  },
  ErrCode_ERR_NOT_MOVE_Desc = {
    Text = "Nicht beweglich"
  },
  ErrCode_ERR_NOT_OPEN_Desc = {
    Text = "Funktion noch nicht verfügbar"
  },
  ErrCode_ERR_NOT_PRIZE_CONDITION_Desc = {
    Text = "Belohnung nicht erfüllt, nicht abholbar"
  },
  ErrCode_ERR_NO_AWAKER_DETAIL_Desc = {
    Text = "Profil wird aktualisiert, bitte sieh später noch einmal nach."
  },
  ErrCode_ERR_NO_FRIEND_GAME_Desc = {
    Text = "Keine laufenden Freundschaftsspiele"
  },
  ErrCode_ERR_NO_TRINKET_Desc = {
    Text = "Derzeit gibt es keine ungenutzten Bunde"
  },
  ErrCode_ERR_NPC_DATA_Desc = {
    Text = "NPC-Datenfehler"
  },
  ErrCode_ERR_NPC_FINISH_Desc = {
    Text = "Npc wurde bereits ausgelöst"
  },
  ErrCode_ERR_NPC_NOT_FIND_Desc = {
    Text = "NPC existiert nicht"
  },
  ErrCode_ERR_OFFLINE_Desc = {
    Text = "Gegner ist derzeit nicht online"
  },
  ErrCode_ERR_PLAYERLEVEL_NOT_ENOUGH_Desc = {
    Text = "Spielerlevel zu niedrig"
  },
  ErrCode_ERR_PLOTMOP_STARLIMIT_Desc = {
    Text = "Nicht genug Sterne im Handlungsstrang, um zu raiden"
  },
  ErrCode_ERR_PLOTSAY_NOT_END_Desc = {
    Text = "Es wurden keine dialogbezogenen Ereignisse gefunden"
  },
  ErrCode_ERR_PLOT_BUY_TIMES_NOT_ENOUGH_Desc = {
    Text = "Nicht genug Käufe für Handlungsstrang-Herausforderung"
  },
  ErrCode_ERR_PRIZE_GAIN_Desc = {
    Text = "Belohnung abgeholt"
  },
  ErrCode_ERR_PRIZE_NOT_FIND_Desc = {
    Text = "Keine Belohnung"
  },
  ErrCode_ERR_PUTENCHANT_FAIL_Desc = {
    Text = "Runen-Einbettung fehlgeschlagen"
  },
  ErrCode_ERR_PVPCOLLECT_NOT_FIND_Desc = {
    Text = "Keine PVP-Sammlung erhalten"
  },
  ErrCode_ERR_PVPTEAM_NEED_KEEPERSKILL_Desc = {
    Text = "In der Traphase sind die Teamaufstellungen nicht ausreichend bei Bande"
  },
  ErrCode_ERR_PVPTEAM_NEED_WEAPON_Desc = {
    Text = "In der Traphase sind die Teamaufstellungen nicht ausreichend im Rad des Schicksals"
  },
  ErrCode_ERR_PVP_DRAFT_LOCK_Desc = {
    Text = "Bedingungen zur Aktivierung des Wahlmodus nicht erfüllt"
  },
  ErrCode_ERR_PVP_NOT_COOLTIME_Desc = {
    Text = "Herausforderung in Abkühlung"
  },
  ErrCode_ERR_PVP_NOT_COUNT_Desc = {
    Text = "Keine Herausforderungen"
  },
  ErrCode_ERR_PVP_NOT_FIND_OTHER_Desc = {
    Text = "Keine Herausforderer"
  },
  ErrCode_ERR_PVP_NOT_FIND_ROUSE_Desc = {
    Text = "Bitte wählen Sie den Erweckten für den Einsatz"
  },
  ErrCode_ERR_PVP_OverWinTime_Desc = {
    Text = "Einer der beiden hat bereits zweimal gewonnen, keine weitere Runde möglich"
  },
  ErrCode_ERR_PVP_QUIT_Desc = {
    Text = "Gegner hat aufgegeben"
  },
  ErrCode_ERR_PVP_ROOM_NOT_EXIST_Desc = {
    Text = "Passwortkampf existiert nicht oder ist abgelaufen"
  },
  ErrCode_ERR_RANK_OUT_OF_RANGE_Desc = {
    Text = "Das Anzeigen von Ranginformationen außerhalb der Top 2000 wird derzeit nicht unterstützt."
  },
  ErrCode_ERR_RECHARGE_NOT_CONFIG_Desc = {
    Text = "Keine solche Konfiguration in der Aufladetabelle"
  },
  ErrCode_ERR_RECHARGE_NOT_FREE_Desc = {
    Text = "Bereits kostenlos aufgeladen, kann nicht erneut aufgeladen werden"
  },
  ErrCode_ERR_REFRESH_NUM_LIMIT_Desc = {
    Text = "Die Anzahl der Warenaktualisierungen hat das Limit erreicht"
  },
  ErrCode_ERR_RELATION_Desc = {
    Text = "Nicht gegenseitig gefolgt"
  },
  ErrCode_ERR_RELIC_FULL_Desc = {
    Text = "Relikte voll"
  },
  ErrCode_ERR_REQUEST_CD_Desc = {
    Text = "Zu viele Anfragen, bitte versuchen Sie es später erneut"
  },
  ErrCode_ERR_ROLE_ADVANCE_NOT_ITEM_Desc = {
    Text = "Nicht genügend Materialien für Elite-Upgrade"
  },
  ErrCode_ERR_ROLE_ADVANCE_NOT_MONEY_Desc = {
    Text = "Währung für das Upgrade des erweckten Körpers unzureichend"
  },
  ErrCode_ERR_ROLE_DATA_Desc = {
    Text = "Charakterdatenfehler"
  },
  ErrCode_ERR_ROLE_ENERGY_FULL_Desc = {
    Text = "Der Anstieg des Wachkörpers ist voll, kann jedoch nicht weiter erhöht werden"
  },
  ErrCode_ERR_ROLE_LEVEl_NOENOUGH_Desc = {
    Text = "Erwachte Level zu niedrig"
  },
  ErrCode_ERR_ROLE_MAX_LEVEL_Desc = {
    Text = "Erwachte hat das höchste Level erreicht, kann nicht weiter aufsteigen"
  },
  ErrCode_ERR_ROLE_MONEY_NOT_ENOUGH_Desc = {
    Text = "Nicht genug Währung"
  },
  ErrCode_ERR_ROLE_NOT_ADVANCE_Desc = {
    Text = "Wachkörper wurde auf die höchste Stufe erhöht"
  },
  ErrCode_ERR_ROLE_NOT_ARRIVED_MAXLEVEL_Desc = {
    Text = "Nicht auf höchstem Level, kein Aufstieg möglich"
  },
  ErrCode_ERR_ROLE_NOT_FIND_Desc = {
    Text = "Keine Erwachensdaten gefunden"
  },
  ErrCode_ERR_ROLE_NOT_SKILL_Desc = {
    Text = "Erwachte hat keine Fähigkeiten"
  },
  ErrCode_ERR_ROLE_NOT_SLOTDATA_Desc = {
    Text = "Keine Slot-Informationen"
  },
  ErrCode_ERR_ROLE_POTENCY_MAX_Desc = {
    Text = "Erwachte Potenzial auf höchstem Level"
  },
  ErrCode_ERR_ROLE_POTENCY_UPGRADE_NOT_ITEM_Desc = {
    Text = "Wachkörper hat nicht genügend Aufstiegsgegenstände"
  },
  ErrCode_ERR_ROLE_SKILL_LOCKED_Desc = {
    Text = "Erwachte Fähigkeit nicht freigeschaltet"
  },
  ErrCode_ERR_ROLE_SKILL_MAX_Desc = {
    Text = "Fähigkeit hat maximale Stufe erreicht"
  },
  ErrCode_ERR_ROLE_SKILL_UPGRADE_NOT_ITEM_Desc = {
    Text = "Nicht genügend Upgrade-Gegenstände für Fähigkeiten"
  },
  ErrCode_ERR_ROLE_SKILL_UPGRADE_NOT_MONEY_Desc = {
    Text = "Fähigkeitsaufstieg Währung unzureichend"
  },
  ErrCode_ERR_ROLE_SLOT_MAX_LEVEL_Desc = {
    Text = "Maximales Level erreicht"
  },
  ErrCode_ERR_ROLE_SLOT_UPGRADE_NOT_NUMBER_Desc = {
    Text = "Keine manuellen Upgrade-Slots mehr"
  },
  ErrCode_ERR_ROLE_STAGE_Desc = {
    Text = "Aufgestiegen, kann nicht erneut aufsteigen"
  },
  ErrCode_ERR_ROLE_UPLEVEL_NOT_ITEM_Desc = {
    Text = "Nicht genügend Gegenstände für das Upgrade des Wachaufkörpers"
  },
  ErrCode_ERR_ROLE_UPLEVEL_NOT_MONEY_Desc = {
    Text = "Währung für das Upgrade des erweckten Körpers unzureichend"
  },
  ErrCode_ERR_SCHOOL_NOT_MATCH_Desc = {
    Text = "Grenzgebiet erfüllt die Anforderungen nicht"
  },
  ErrCode_ERR_SCHOOL_TOWN_AWAKER_REQUIREMENT_Desc = {
    Text = "Die Erwachten im Grenzgebiet-Turm erfüllen nicht die Anforderungen des Grenzgebiets"
  },
  ErrCode_ERR_SCHOOL_TOWN_BATCH_MATCH_Desc = {
    Text = "Das betretene Level ist nicht im aktuellen Level enthalten"
  },
  ErrCode_ERR_SCHOOL_TOWN_SAME_AWAKER_Desc = {
    Text = "Im Grenzgebiet-Turm können keine identischen Erwachten eingesetzt werden"
  },
  ErrCode_ERR_SENIORMONEY_NOT_ENOUGH_Desc = {
    Text = "Silberkernmangel"
  },
  ErrCode_ERR_SERVER_CLOSED_Desc = {
    Text = "Campus in Wartung, bitte warten"
  },
  ErrCode_ERR_SERVER_NOT_START_Desc = {
    Text = "Dienst nicht gestartet"
  },
  ErrCode_ERR_SHOP_BUY_Desc = {
    Text = "Artikel gekauft"
  },
  ErrCode_ERR_SHOP_CUSTOM_CMD_Desc = {
    Text = "Derzeit keine Resonanz möglich"
  },
  ErrCode_ERR_SHOP_GOODS_EXPIRE_Desc = {
    Text = "Artikel abgelaufen, nicht einlösbar"
  },
  ErrCode_ERR_SHOP_GOODS_NOT_ENGHOU_Desc = {
    Text = "Das verkaufte Produkt ist nicht mehr auf Lager"
  },
  ErrCode_ERR_SHOP_NOT_DATA_Desc = {
    Text = "Keine Geschäftsdaten"
  },
  ErrCode_ERR_SHOP_NOT_Desc = {
    Text = "Kein Geschäftstyp"
  },
  ErrCode_ERR_SHOP_NOT_GOODS_Desc = {
    Text = "Kein Verkauf dieses Artikels"
  },
  ErrCode_ERR_SHOP_NOT_GOODS_SELL_Desc = {
    Text = "Artikel nicht im Laden erhältlich"
  },
  ErrCode_ERR_SHOP_NOT_REFRESH_NUM_Desc = {
    Text = "Keine Erfrischungen"
  },
  ErrCode_ERR_SHOP_NOT_SELL_Desc = {
    Text = "Artikel nicht im Laden"
  },
  ErrCode_ERR_SHOP_REFRESH_Desc = {
    Text = "Derzeit kein Geschäftsknotenpunkt vorhanden, daher keine Aktualisierung möglich"
  },
  ErrCode_ERR_SOCIAL_NO_ROLE_Desc = {
    Text = "Dieser Spieler existiert nicht"
  },
  ErrCode_ERR_STAGE_GROUP_BAN_BY_TASK_Desc = {
    Text = "Alle Kopien dieses Urauges wurden getötet"
  },
  ErrCode_ERR_STAGE_GROUP_TYPE_BAN_BY_DAILY_WIN_COUNT_Desc = {
    Text = "Leveltyp: Tägliche Herausforderung - Limit erreicht"
  },
  ErrCode_ERR_SUMMON_CLICKTOOFAST_Desc = {
    Text = "Zu häufig geklickt, bitte später erneut versuchen"
  },
  ErrCode_ERR_SUMMON_NOT_OPEN_Desc = {
    Text = "Erweckungsfunktion nicht aktiviert"
  },
  ErrCode_ERR_TALENT_ACTIVE_CONDITION_Desc = {
    Text = "Aktivierungsbedingungen nicht erfüllt"
  },
  ErrCode_ERR_TALENT_ACTIVE_Desc = {
    Text = "Resonanz aktiviert, keine erneute Aktivierung erforderlich"
  },
  ErrCode_ERR_TALENT_INIT_STATE_NOT_RESET_Desc = {
    Text = "Anfangszustand der Resonanz kann nicht zurückgesetzt werden"
  },
  ErrCode_ERR_TALENT_ITEM_NOT_ENOUGH_Desc = {
    Text = "Nicht genug Resonanzmaterial"
  },
  ErrCode_ERR_TALENT_MAX_LEVEL_Desc = {
    Text = "Maximales Resonanz-Level erreicht"
  },
  ErrCode_ERR_TALENT_NOT_COPIES_Desc = {
    Text = "Keine Resonanz im Dungeon gefunden"
  },
  ErrCode_ERR_TALENT_NOT_FIND_Desc = {
    Text = "Keine Resonanzdaten gefunden"
  },
  ErrCode_ERR_TALENT_NOT_FIND_LEVEL_Desc = {
    Text = "Keine resonanzbezogenen Daten gefunden"
  },
  ErrCode_ERR_TALENT_NOT_RESET_NUM_Desc = {
    Text = "Keine Rücksetzungen übrig"
  },
  ErrCode_ERR_TALENT_UNLOCK_Desc = {
    Text = "Erwachte Produktionseffekt freigeschaltet, keine erneute Freischaltung nötig"
  },
  ErrCode_ERR_TASKMODULE_PRIZE_NOT_GAIN_Desc = {
    Text = "Belohnung abgeholt"
  },
  ErrCode_ERR_TASK_APPOINT_TASK_FINISH_Desc = {
    Text = "Auftrag abgeschlossen, nicht abrufbar"
  },
  ErrCode_ERR_TASK_DELEGATE_NOT_COND_Desc = {
    Text = "Auftragsbedingungen unzureichend"
  },
  ErrCode_ERR_TASK_FINISH_Desc = {
    Text = "Aufgabe abgeschlossen"
  },
  ErrCode_ERR_TASK_NOT_FIND_Desc = {
    Text = "Aufgabe nicht gefunden"
  },
  ErrCode_ERR_TASK_NOT_GAINPRIZE_Desc = {
    Text = "Aufgabe nicht abgeschlossen, Belohnung nicht verfügbar"
  },
  ErrCode_ERR_TEAM_NAME_ILLEGLE_Desc = {
    Text = "Teamname darf nur chinesische oder englische Zeichen enthalten"
  },
  ErrCode_ERR_TEAM_NAME_TOO_LONG_Desc = {
    Text = "Teamname darf nicht länger als 8 Zeichen sein"
  },
  ErrCode_ERR_TEAM_NEED_4_AWAKER_Desc = {
    Text = "Mindestens vier erwachte Einheiten im Team erforderlich, um Level zu betreten"
  },
  ErrCode_ERR_TEAM_NO_TEAM_Desc = {
    Text = "Team-Konfiguration nicht gefunden"
  },
  ErrCode_ERR_TEAM_NO_WEAPON_SLOT_Desc = {
    Text = "Keine Schicksalsräder für erwachte Einheiten im Team gesetzt"
  },
  ErrCode_ERR_TEAM_SCHOOLMIX_Desc = {
    Text = "Fehler bei der Teamzusammenstellung für die Untersuchung"
  },
  ErrCode_ERR_TEAM_WEAPON_NOT_EXISTS_Desc = {
    Text = "Schicksalsrad existiert nicht"
  },
  ErrCode_ERR_TICKET_NOT_ENOUGH_Desc = {
    Text = "Unzureichende Beweise"
  },
  ErrCode_ERR_TOKEN_Desc = {
    Text = "Anmelde-Token-Fehler"
  },
  ErrCode_ERR_TRIGGER_NOT_FIND_Desc = {
    Text = "Aktueller ausgelöster Knoten nicht gefunden"
  },
  ErrCode_ERR_TRINKET_NOT_TRAINING_Desc = {
    Text = "Schmuckstück nicht transkribiert, Attribut kann nicht ersetzt werden"
  },
  ErrCode_ERR_UNATTEN_FIRST_Desc = {
    Text = "Zuerst entfolgen, um zu blockieren"
  },
  ErrCode_ERR_UNIT_USED_ONCE_Desc = {
    Text = "Erweckter Körper, Schicksalsrad oder Schlüsselkommando wurde heute bereits in diesem Spielmodus verwendet"
  },
  ErrCode_ERR_UNLOCK_SUB_PLOT_AVAILABLE_Desc = {
    Text = "Nebenquest freischalten fehlgeschlagen: Nebenquest verfügbar"
  },
  ErrCode_ERR_UNLOCK_SUB_PLOT_NOT_OPEN_Desc = {
    Text = "Nebenquest freischalten fehlgeschlagen: Nebenquest nicht aktiviert"
  },
  ErrCode_ERR_UNLOCK_SUB_PLOT_NO_UNLOCKITEM_Desc = {
    Text = "Nebenquest freischalten fehlgeschlagen: Keine Freischaltgegenstände erforderlich"
  },
  ErrCode_ERR_UNLOCK_SUB_PLOT_UNLOCKED_Desc = {
    Text = "Nebenquest freischalten fehlgeschlagen: Nebenquest freigeschaltet"
  },
  ErrCode_ERR_VERSION_TOO_OLD_Desc = {
    Text = "Versionsnummer stimmt nicht überein, bitte aktualisiere den Client; wenn bereits aktualisiert, warte bitte auf die Wartung des Campus"
  },
  ErrCode_ERR_WATCH_FULL_Desc = {
    Text = "Die Zuschauerplätze des anderen Spielers sind voll."
  },
  ErrCode_ERR_WATCH_HIDE_Desc = {
    Text = "Der andere Spieler hat das Zuschauen deaktiviert."
  },
  ErrCode_ERR_WATCH_KICKED_Desc = {
    Text = "Du wurdest aus der Zuschaueransicht dieses Matches entfernt und kannst nicht erneut beitreten."
  },
  ErrCode_FAILED_Desc = {Text = "Fehlschlag"},
  ErrCode_IS_CREATE_ROLE_Desc = {
    Text = "Charakter existiert bereits, keine Neuerstellung nötig"
  },
  ErrCode_SUCCESS_Desc = {
    Text = "Operation erfolgreich"
  }
})
return Text_ErrCode
