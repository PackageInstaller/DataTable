__reload_all = true
local System = require("System.System")
local readonly = System.readonly
local Text_Activity = readonly({
  Activity_100432_ActivityName = {
    Text = "Hypnotischer Shaggai"
  },
  Activity_100432_ActivityTips = {
    Text = "<Title:Aktivitätsregeln>\n· Während der Aktivierung der “Hypnoschabe“-Aktivität können Schutzherren unendlich oft die vorgegebenen Teams mit Clementine verwenden, um die bestimmten Level zu erleben.\n· Während des Erlebens der Aktivitätslevel können die Erwecker im Team nicht angepasst werden.\n<Title:Aktivitätsbelohnungen>\n· Nach dem erstmaligen Abschluss der Levelherausforderung können im Aktivitätsfenster Testbelohnungen abgeholt werden."
  },
  Activity_100433_ActivityName = {
    Text = "Bischof der Güte"
  },
  Activity_100433_ActivityTips = {
    Text = "<Title:Event–Regeln>\n Während des Events „Bischof der Güte\" können Schutzherren die vom System voreingestellte Formation mit Salvador verwenden, um die vorgesehenen Level unbegrenzt oft zu spielen.\nBeim Spielen der Event–Level können die Erweckten Körper in der Formation nicht angepasst werden. \n<Title:Event–Belohnungen>\n Nach dem erstmaligen Abschluss der Level–Herausforderung können die Probebelohnungen auf der Event–Oberfläche abgeholt werden."
  },
  Activity_116469_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_116470_ActivityName = {
    Text = "Die Nacht der Mitternachtssonne"
  },
  Activity_116470_ActivityPlot = {
    Text = "Sie kreuzten sich am Ende des Schicksals, die neu schwingende Uhr war bereits viel zu spät, nur das reumütige Herz schwor, alles Unreine in der Dunkelheit vollständig zu erleuchten."
  },
  Activity_116470_ActivityStageEndContent = {
    Text = "Die Aktivität ist beendet. Derzeit kann nur an der “Segen Zeremonie“ teilgenommen werden."
  },
  Activity_116470_ActivityTips = {
    Text = "<Title:Ereignisübersicht>\n1. Während des Events können Schutzherren über das zeitlich begrenzte Gameplay „Verschmelzendes Schmerzblut“ und „Erfolgsbelohnungen“ die Event-Währungen „Besuchsgeschenk“, „Bußopfer“ und „Loyalität Opferritual“ sammeln. „Besuchsgeschenk“, „Bußopfer“ und „Loyalität Opferritual“ können verwendet werden, um Gegenstände im „Segen Zeremonie“ zu kaufen, darunter das exklusive SR-Schicksrad „Das Antlitz des Divus“, Lumenkern, Unbefleckter Kern und mehr.\n2. Während des Events steht „Abweichende Traumwelt: Jenseits des Horizonts·unter“ für einen begrenzten Zeitraum kostenlos zur Verfügung. Durch das Abschließen von Event-Erfolgen erhältst du außerdem den exklusiven Event-Avatar „Im Namen des Silbernen Schlüssels: Pollux“!\n\n<Title:Event-Dauer>\n1. 20. Oktober, 9:00 Uhr – 3. November, 9:00 Uhr (GMT+8), alle Event-Inhalte sind zugänglich.\n2. 3. November, 9:00 Uhr – 10. November, 9:00 Uhr (GMT+8), nur „Segen Zeremonie“ und Erfolgsbelohnungen sind zugänglich.\n\n<Title:Verschmelzendes Schmerzblut>\n1. „Verschmelzendes Schmerzblut“ besteht aus 7 Stufen, wobei jeden Tag automatisch 1 Stufe freigeschaltet wird.\n2. Jede Herausforderung verbraucht 120 Menophin, und eine erfolgreiche Herausforderung bringt Event-Währung ein.\n3. Nach dem Meistern einer Stufe wird die „Reproduktion“-Funktion für diese Stufe freigeschaltet. Bitte beachte: Bei Verwendung der „Reproduktion“-Funktion wird keine Synchro-Rate gewährt.\n4. Du kannst Alumni-Unterstützung nutzen, um Stufen einfacher abzuschließen.\n\n<Title:Erinnerungswirbel>\nNach Beginn des Events erhältst du automatisch jede Stunde 60 „Besuchsgeschenk“, bis zu einem Maximum von 25 Stunden.\n\n<Title:Segen Zeremonie>\n1. Die „Segen Zeremonie“ umfasst drei Läden mit folgenden Öffnungszeiten:\n„Reinige den Körper“: Öffnet am 20. Oktober um 9:00 Uhr.\n„Bußseele“: Öffnet am 21. Oktober um 9:00 Uhr.\n„Sünden ausscheiden“: Öffnet am 22. Oktober um 9:00 Uhr.\n2. Jeder Umtausch verbraucht 750 „Besuchsgeschenk“/„Bußopfer“/„Loyalität Opferritual“ und gewährt zufällig fünf Gegenstandsbelohnungen aus dem Atelier.\n3. Die Gegenstandsbelohnungen aus jedem Atelier sind in „Spezielle Gegenstände“ und „Normale Gegenstände“ unterteilt. Durch Zurücksetzen kann die verbleibende Menge an „Spezielle Gegenstände“ wieder auf das Maximum aufgefüllt werden. Hierfür gelten folgende Regeln:\n(1) Für die ersten 2 Zurücksetzungen: Wenn keine „Spezielle Gegenstände“ mehr übrig sind, kann der Schutzherr wählen, zurückzusetzen, wodurch die verbleibenden Mengen an „Spezielle Gegenstände“ und „Normale Gegenstände“ auf das Maximum zurückgesetzt werden; oder weiter umzutauschen. Wenn keine „Normale Gegenstände“ mehr übrig sind, muss ein Zurücksetzen durchgeführt werden, um weiter umzutauschen.\n(2) Ab dem 3. Zurücksetzen: Ein Zurücksetzen kann nur durchgeführt werden, wenn keine „Normale Gegenstände“ mehr übrig sind. Dadurch wird die verbleibende Menge an „Normale Gegenstände“ auf das Maximum zurückgesetzt, und „Spezielle Gegenstände“ werden nicht mehr zurückgesetzt.\n\n<Title:Event-Boni>\n1. Schutzherren, die bestimmte Erwecker oder Schicksräder besitzen (müssen nicht im Team aufgestellt sein), erhalten zusätzliche Drop-Boni für „Besuchsgeschenk“, „Bußopfer“ und „Loyalität Opferritual“ bei den Aufgaben in „Verschmelzendes Schmerzblut“. Die spezifischen Boni lauten wie folgt:\nErwecker „Pollux“: Erwachen 0/1/2/3 und höher, Bonus von 20%/30%/40%/50%.\nSSR-Schicksrad „Pollux“: Stapelposition 0/1/2/3 und höher, Bonus von 20%/30%/40%/50%.\nSR-Schicksrad „Das Antlitz des Divus“: Stapelposition 0/1/2/3 und höher, Bonus von 20%/30%/40%/50%.\n2. Die „Event-Boni“ verschiedener Erwecker oder Schicksräder werden kumulativ berechnet.\n3. Hinweis: Die Belohnungen für den erstmaligen Abschluss im Wahnsinnsmodus sind von den „Event-Boni“ nicht betroffen.\n\n<Title:Abweichende Traumwelt>\n1. Während des Events kann „Abweichende Traumwelt: Jenseits des Horizonts·unter“ kostenlos freigeschaltet werden.\n2. Nach Ende des Events bleibt der Untersuchungsfortschritt von „Abweichende Traumwelt: Jenseits des Horizonts·unter“ erhalten. Das Abschließen unvollendeter Untersuchungsereignisse nach dem Event gewährt dieselben Belohnungen wie während des Events. Falls „Abweichende Traumwelt: Jenseits des Horizonts·unter“ während des Events nicht freigeschaltet wurde, kann es nach dem Event durch den Verbrauch von 7 „Realitätsanfang“ freigeschaltet werden.\n3. Unabhängig davon, ob während des Events oder danach, gewährt das Abschließen von „Abweichende Traumwelt: Jenseits des Horizonts·unter“ „Posse: Weinendes heiliges Herz“."
  },
  Activity_116470_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_116765_ActivityName = {
    Text = "Gravur des Aufbruchs"
  },
  Activity_116765_ActivityTips = {
    Text = "Aktionsregeln:\n1. Geheimnisträger können nach Abschluss bestimmter Aufgaben im “Eingravierter Aufbruch“ Belohnungen erhalten.\n2. Nach dem Freischalten der “Fortgeschrittenen Chronik“ können zusätzliche Belohnungen nach Abschluss von Aufgaben erhalten werden.\n3. Der Kauf der “Fortgeschrittenen Chronik“ ist zeitlich begrenzt, nach Ablauf der Frist kann sie nicht mehr gekauft werden. Bitte Schutzherr berücksichtigen, vor dem 3. November um 9:00 Uhr zu kaufen.\n4. Bitte beachten: Die “Fortgeschrittene Chronik“, die in dieser Aktion freigeschaltet wird, ist nur während dieser Aktion gültig. Schutzherr sollten verantwortungsbewusst konsumieren."
  },
  Activity_116765_BannerText = {
    Text = "Spezielle Reiseaktivität zeitlich begrenzt geöffnet!"
  },
  Activity_116818_ActivityName = {
    Text = "Wiederkampf Ursprünglich"
  },
  Activity_116818_ActivityPlot = {
    Text = "“Die Sterne“ sind Seine Augen, die anstelle von Ihm alles auf der Welt beobachten oder sagen wir überwachen. \n Du glaubst, du bist Seinem Blick entkommen, aber die Wahrheit ist – du bist immer noch in Seinem Traum. \n “Gefangen –“ \n In dem Moment, als du gefangen wurdest, gaben die Sterne einen zufriedenen Seufzer von sich."
  },
  Activity_116818_ActivityStageEndContent = {
    Text = "Event beendet"
  },
  Activity_116818_ActivityTips = {
    Text = "<Title: Wiederkampf Ursprünglich>\n„Wiederkampf Ursprünglich\" umfasst 7 nicht wiederholbare Stufen, bei denen du dem Ursprünglichen Blick direkt gegenüberstehst. An den ersten beiden Tagen öffnet sich jeweils eine Stufe, am dritten Tag öffnen sich drei Stufen und danach wird täglich eine weitere Stufe freigeschaltet.\nJedes Mal, wenn du den entsprechenden Ursprünglichen Blick der Sterne besiegst, erhältst du eine Belohnung.\nJede Art des Ursprünglichen Blicks der Sterne besitzt zahlreiche Avatare. Wenn eine Art von einem Schutzherrn besiegt wird, verringert sich ihre „Verbleibende Anzahl\" um 1. Sobald die Verbleibende Anzahl null erreicht, wird diese Stufe dauerhaft geschlossen.\nJede Stufe bietet unterschiedliche Relikte, die dir mächtige Boni verleihen.\nAlle Stufen erfordern eine Unterstützung. Jeder Schutzherr, dem du folgst, kann dich während des gesamten Ereignisses nur einmal unterstützen. Die Verwendung einer Unterstützung erhöht die endgültige Synchro-Rate-Belohnung um zusätzliche 50 % der Basisbelohnung.\nJeder Erwecker, jedes Schicksrad und jede Posse darf nur einmal täglich eingesetzt werden.\nSchutzherren müssen Ermittlungseinsatz 2-9 abgeschlossen haben, um an diesem Ereignis teilnehmen zu können.\n\n<Title: Level-Ausgleich>\n„Wiederkampf Ursprünglich\" enthält ein Level-Ausgleichssystem, um sicherzustellen, dass alle Schutzherren Seite an Seite kämpfen können!\nDie Ausgleichsregeln lauten wie folgt:\nIm Ermittlungsteam werden Erweckerkörper unter Level 60 für die Herausforderung auf Level 60 angehoben.\nErwecker-Fertigkeitsstufen unter 5 werden für die Herausforderung auf Level 5 angehoben.\nErwecker-Stufen für „Wahnsinnsomen\" unter 6 werden für die Herausforderung auf Level 6 angehoben.\nErwecker-Stufen für „Seelenschmiede-Begabung\" unter 5 werden für die Herausforderung auf Level 5 angehoben.\nWenn dein Schutzherren-Level unter 60 liegt, wird es für die Herausforderung auf Level 60 angehoben.\n\n<Title:Sondereinsatzdokument>\n1. Das Ereignis „Sondereinsatzdokument: Sternenmelodie\" kann während des Ereigniszeitraums kostenlos freigeschaltet werden.\n2. Nach dem Ende des Ereignisses bleibt dein Ermittlungsfortschritt für „Sondereinsatzdokument: Sternenmelodie\" erhalten. Du kannst immer noch Ereignisbelohnungen verdienen, indem du unvollständige Ermittlungsereignisse abschließt. Wenn du das Sondereinsatzdokument während des Ereignisses nicht freigeschaltet hast, musst du zuerst „Ermittlungseinsatz – Sternekapitel – Kapitel Vier\" abschließen und 7 „Realitätsanfang\" verbrauchen, um „Sternenmelodie\" freizuschalten.\n3. Sowohl während des Ereignisses als auch danach erhältst du durch das Abschließen von „Sondereinsatzdokument: Sternenmelodie\" die „Posse: Wiedervereinigungswunsch\"."
  },
  Activity_116818_BannerText = {
    Text = "Zeitlich begrenztes Sonderereignis!"
  },
  Activity_117836_ActivityName = {
    Text = "Dame in Rot"
  },
  Activity_117836_ActivityTips = {
    Text = "<Title:Event–Regeln>\nWährend des Events „Dame in Rot\" können Schutzherren die vom System voreingestellte Formation mit Sorel verwenden, um die vorgesehenen Level unbegrenzt oft zu spielen.\nBeim Spielen der Event–Level können die Erweckten Körper in der Formation nicht angepasst werden.\n<Title:Event–Belohnungen>\nNach dem erstmaligen Abschluss einer Level–Herausforderung kann eine Probebelohnung auf der Event–Oberfläche abgeholt werden."
  },
  Activity_117837_ActivityName = {
    Text = "Tiefseeschönheit"
  },
  Activity_117837_ActivityTips = {
    Text = "<Title:Event–Regeln>\nWährend des Events „Herrin der Tiefsee\" können Schutzherren die vom System voreingestellte Formation mit Murphy verwenden, um die vorgesehenen Level unbegrenzt oft zu spielen.\nBeim Spielen der Event–Level können die Erweckten Körper in der Formation nicht angepasst werden.\n<Title:Event–Belohnungen>\nNach dem erstmaligen Abschluss einer Level–Herausforderung kann eine Probebelohnung auf der Event–Oberfläche abgeholt werden."
  },
  Activity_117838_ActivityName = {
    Text = "Divus: Die Onyxfeder"
  },
  Activity_117838_ActivityTips = {
    Text = "<Title:Aktivitätsregeln>\n·Während der Aktivität “Heiliger Sohn · Schwarze Feder“ können Schutzherren die systemvorgeschlagenen Teams mit Castor unbegrenzt in den bestimmten Levels erleben.\n·Während des Erlebnisses in den Aktivitätslevels können die Erwecker im Team nicht angepasst werden.\n<Title:Aktivitätsbelohnungen>\n·Nach erstmaligem Abschluss der Levelherausforderung kann die Testbelohnung im Aktivitätsinterface abgeholt werden."
  },
  Activity_117839_ActivityName = {
    Text = "Türschlüssel"
  },
  Activity_117839_ActivityTips = {
    Text = "<Title:Event–Regeln>\nWährend des Events „Türschlüssel\" können Schutzherren die vom System voreingestellte Formation mit Tawil verwenden, um die vorgesehenen Level unbegrenzt oft zu spielen.\nBeim Spielen der Event–Level können die Erweckten Körper in der Formation nicht angepasst werden.\n<Title:Event–Belohnungen>\nNach dem erstmaligen Abschluss einer Level–Herausforderung kann eine Probebelohnung auf der Event–Oberfläche abgeholt werden."
  },
  Activity_119662_ActivityName = {Text = "Sumpfloch"},
  Activity_119662_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des Events „Schlammblüte\" können Schutzherren voreingestellte Systemteams mit Lily verwenden, um bestimmte Level unbegrenzt oft zu spielen.\nBeim Spielen der Event-Level können keine Änderungen an den Erweckten Körpern in der Teamaufstellung vorgenommen werden.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss einer Level-Herausforderung können Probebelohnungen in der Event-Oberfläche abgeholt werden."
  },
  Activity_119663_ActivityName = {
    Text = "Fruchtbarkeitssaft"
  },
  Activity_119663_ActivityTips = {
    Text = "<Title:Event–Regeln>\nWährend des Events „Atem der Fruchtbarkeit\" können Schutzherren die vom System voreingestellten Formationen mit Thais verwenden, um die vorgesehenen Level unbegrenzt oft zu spielen.\nBeim Spielen der Event–Level können die Erweckten Körper in der Formation nicht angepasst werden.\n<Title:Event–Belohnungen>\nNach dem erstmaligen erfolgreichen Abschluss einer Level–Herausforderung können Probebelohnungen auf der Event–Oberfläche abgeholt werden."
  },
  Activity_119664_ActivityName = {
    Text = "Divus: Die Onyxfeder"
  },
  Activity_119664_ActivityTips = {
    Text = "<Title:Aktivitätsregeln>\n· Während der Aktivität „Heiliger Sohn · Schwarze Feder\" können Schutzherren die systemvorgeschlagene Formation mit Castor unbegrenzt in den festgelegten Levels erleben. \n· Bei der Erfahrung der Aktivitätslevels können die Erwecker in der Formation nicht angepasst werden. \n<Title:Aktivitätsbelohnungen>\n· Nach dem ersten Abschluss der Level-Herausforderung können Belohnungen im Aktivitätsbereich abgeholt werden."
  },
  Activity_119693_ActivityName = {
    Text = "Im Namen des Silbernen Schlüssels"
  },
  Activity_119693_ActivityPlot = {
    Text = "Nach Abschluss der Aufgabe kannst du einen Erwecker aus den folgenden limitierten Erweckten auswählen!"
  },
  Activity_119693_ActivityTips = {
    Text = "<Title:Aktivitätsregeln>\nWährend der Aktion kann jeder Schutzherr nach insgesamt 200 Verwendungen von Posse aus 8 limitierten SSR-Erweckten Körpern 1 Erweckten Körper auswählen.\nDie Liste umfasst: Doll: Inferno, Clementine, Corposant, Castor, Doresain, Katyusha, Pickman und Pollux.\nWenn der Schutzherr einen bereits erweckten Erweckten Körper wählt, werden die 2. bis 16. erhaltenen Exemplare in 1 Fragment des entsprechenden Erweckten Körpers und 50 Ursprüngliche Abscheidung umgewandelt.\nAb dem 17. erhaltenen Exemplar wird der limitierte SSR-Erweckte Körper in 2 Seelenkernsplitter der Essenz, 6 Seelenkernsplitter und 250 Ursprüngliche Abscheidung umgewandelt."
  },
  Activity_119693_BannerText = {
    Text = "Kostenloser limitierter Erwecker"
  },
  Activity_119694_ActivityName = {
    Text = "Führung des Morgensterns"
  },
  Activity_119694_ActivityTips = {
    Text = "<Title:Aktionsregeln>\n·Schutzherren können nach Abschluss bestimmter Aufgaben in der “Führung des Morgensterns“ Belohnungen erhalten.\n·Nach der Freischaltung der “Fortgeschrittenen Chronik“ können nach Abschluss der Aufgaben zusätzliche Belohnungen erhalten werden.\n·Der Kauf der “Fortgeschrittenen Chronik“ ist zeitlich begrenzt; nach Ablauf der Frist kann sie nicht mehr gekauft werden. Schutzherren sollten bis zum 26. Januar um 9:00 Uhr (GMT+8) nach eigenem Ermessen kaufen.\n·Bitte beachten Sie: Die in dieser Aktion freigeschaltete “Fortgeschrittene Chronik“ ist nur während dieser Aktion gültig. Schutzherren sollten verantwortungsvoll konsumieren."
  },
  Activity_119694_BannerText = {
    Text = "Spezielle Reiseaktivität zeitlich begrenzt geöffnet!"
  },
  Activity_119857_ActivityName = {
    Text = "Schlafender Herrscher"
  },
  Activity_119857_ActivityTips = {
    Text = "<Title:Event–Regeln>\nWährend des Events „Schlafender Herrscher\" können Schutzherren die vom System voreingestellten Formationen mit Tulu verwenden, um die vorgesehenen Level unbegrenzt oft zu spielen.\nBeim Spielen der Event–Level können die Erweckten Körper in der Formation nicht angepasst werden.\n<Title:Event–Belohnungen>\nNach dem erstmaligen erfolgreichen Abschluss der Level–Herausforderung können Probebelohnungen auf der Event–Oberfläche abgeholt werden."
  },
  Activity_120495_ActivityName = {
    Text = "Gedenkgabe der Reise · Sternenkapitel IV"
  },
  Activity_120495_ActivityPlot = {
    Text = "Eine Erinnerung archiviert, eine Reise in die Vergangenheit. Denke daran, Respekt zu zollen"
  },
  Activity_120496_ActivityName = {
    Text = "Wiedergeburtschronik"
  },
  Activity_120496_ActivityTips = {
    Text = "Aktionsregeln:\n1. Schutzherr können nach Abschluss bestimmter Aufgaben in der “Wiedergeburtschronik“ Belohnungen erhalten.\n2. Die “Wiedergeburtschronik“ ist dauerhaft verfügbar.\n3. Nach Freigabe der “Fortgeschrittenen Chronik“ können zusätzlich Belohnungen nach Abschluss von Aufgaben erhalten werden.\n4. Bitte beachten: Die in dieser Aktion freigeschaltete “Fortgeschrittene Chronik“ ist nur während dieser Aktion gültig. Schutzherr sollten verantwortungsvoll konsumieren."
  },
  Activity_120954_ActivityName = {
    Text = "Sternenmelodie"
  },
  Activity_122195_ActivityName = {
    Text = "Opfer des Nebelreichs"
  },
  Activity_122195_ActivityPlot = {
    Text = "Das Licht der Morgenröte löst das Leiden der Frommen auf, die funkelnden Sterne sind das Boot, das die Geschwister in das hoch oben schwebende Reich trägt. \n Die verlorenen Lämmer tanzen und singen an der Tür, die Sternenlichter schmücken den ewigen Gotteshof. \n Doch der Nebel hinter der Tür ist längst auf das Rufen gekommen, dieser Nebel täuscht und betrügt nur, um seine eigene verzerrte Neigung zu befriedigen. \n Um des Willens wird der Nebel „Morgenröte\" versperren und den Weg zur Befreiung blockieren. \n Hier wird sie das Ende der Welt erneut bezeugen."
  },
  Activity_122195_ActivityStageEndContent = {
    Text = "Die Aktivität ist beendet, derzeit kann nur an „Mouchettes Hütte\" teilgenommen werden."
  },
  Activity_122195_ActivityTips = {
    Text = "<Title:Event-Übersicht>\n1. Während des Events können Schutzherren über das zeitlich begrenzte Gameplay „Verlorenes Selbst“ und die „Erfolgsbelohnungen“ die Event-Währungen „Blick des Nebels“, „Traum des Nebels“ und „Quelle des Nebels“ sammeln. „Blick des Nebels“, „Traum des Nebels“ und „Quelle des Nebels“ können verwendet werden, um Gegenstände in „Mouchetters Hütte“ zu kaufen, darunter das event-exklusive SR-Schicksrad „Vernunftslaterne“, Lumenkern, Unbefleckter Kern und mehr.\n2. Während des Events wird „Multidimensionale Verbindung: Die Taufe von Silber und Blut“ vorübergehend kostenlos freigeschaltet. Der Abschluss von Event-Erfolgen belohnt dich außerdem mit dem event-exklusiven Avatar „Im Namen des Silbernen Schlüssels: Mouchette“!\n\n<Title:Event-Dauer>\n1. 29. Dezember, 9:00 Uhr – 12. Januar, 9:00 Uhr (GMT+8): Alle Event-Spielmodi sind zugänglich.\n2. 12. Januar, 9:00 Uhr – 19. Januar, 9:00 Uhr (GMT+8): Nur „Mouchetters Hütte“ und die Erfolgsbelohnungen sind verfügbar.\n\n<Title:Verlorenes Selbst>\n1. „Verlorenes Selbst“ besteht aus 7 Stufen, wobei jeden Tag automatisch 1 Stufe freigeschaltet wird.\n2. Jede Herausforderung verbraucht 120 Menophin, und erfolgreiche Herausforderungen bringen Event-Währung ein.\n3. Nach dem Meistern einer Stufe wird die Funktion „Reproduktion“ für diese Stufe freigeschaltet. Bitte beachte: Die Nutzung der Funktion „Reproduktion“ gewährt keine Synchro-Rate.\n4. Du kannst die Alumni-Hilfe nutzen, um Stufen einfacher zu meistern.\n\n<Title:Mouchetters Hütte>\nIn „Mouchetters Hütte“ gibt es drei Läden, die zu folgenden Zeiten öffnen:\n „Materialraum“: Öffnet am 29. Dezember um 9:00 Uhr.\n „Traumzimmer“: Öffnet am 30. Dezember um 9:00 Uhr.\n „Zuchtzimmer“: Öffnet am 31. Dezember um 9:00 Uhr.\nDu kannst in den Läden Gegenstände für den direkten Kauf auswählen.\n\n<Title:Event-Boni>\n1. Schutzherren, die bestimmte Erwecker oder Schicksräder besitzen (müssen nicht eingesetzt werden), erhalten bei den Stufenaufgaben von „Verlorenes Selbst“ zusätzliche Drop-Boni für „Blick des Nebels“, „Traum des Nebels“ und „Quelle des Nebels“. Die genauen Boni lauten wie folgt:\n Erwecker „Mouchette“: Erwachen 0/1/2/3 und höher, Bonus 20%/30%/40%/50%.\n SSR-Schicksrad „Massenmord bis zum Ende der Welt“: Stapelposition 0/1/2/3 und höher, Bonus 20%/30%/40%/50%.\n SR-Schicksrad „Vernunftslaterne“: Stapelposition 0/1/2/3 und höher, Bonus 20%/30%/40%/50%.\n2. Die „Event-Boni“ verschiedener Erwecker oder Schicksräder werden kumulativ berechnet.\n3. Beachte bitte: Die Belohnungen für das erstmalige Abschließen der Herausforderung im Wahnsinnsmodus sind von den „Event-Boni“ nicht betroffen.\n\n<Title:Multiversen-Link>\n1. Während des Events kann „Multiversen-Link: Die Taufe von Silber und Blut“ kostenlos freigeschaltet werden.\n2. Nach dem Ende des Events bleibt der Untersuchungsfortschritt für „Multiversen-Link: Die Taufe von Silber und Blut“ erhalten. Durch das Abschließen von Untersuchungsereignissen, die während des Event-Zeitraums nicht beendet wurden, erhältst du dieselben Untersuchungsbelohnungen wie während des Events. Falls „Multiversen-Link: Die Taufe von Silber und Blut“ während des Events nicht freigeschaltet wurde, kann es nach dem Event weiterhin durch den Verbrauch von „Realitätsanfang“ *3 freigeschaltet werden.\n3. Unabhängig davon, ob es während des Events geschieht, gewährt das Meistern von „Multiversen-Link: Die Taufe von Silber und Blut“ die „Posse: Aus dem Nebelreich“."
  },
  Activity_122195_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_122196_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_122520_ActivityName = {
    Text = "Regenstadt Schatten·Klone"
  },
  Activity_122520_ActivityPlot = {
    Text = "In jenem dunstig-feuchten Nachtregen erwartet dich eine schicksalhafte Begegnung.\nDu erinnerst dich an ihren Namen, erkennst ihr Aussehen, und ihre sanfte, elegante Stimme beruhigt dich stets.\nDoch du hast vergessen: Nur Götter und Teufel sind stets begierig, menschliche Wünsche zu erfüllen.\nRate, zu welchen gehört sie?"
  },
  Activity_122520_ActivityStageEndContent = {
    Text = "Die Aktivität ist beendet. Derzeit kann nur an der „Hexenschatzkammer\"-Aktivität teilgenommen werden."
  },
  Activity_122520_ActivityTips = {
    Text = "<Title:Event-Übersicht>\n1. Während des Events können Schutzherren über das zeitlich begrenzte Gameplay „Hexenladen“ und „Erfolgsbelohnungen“ Event-Währung sammeln. Die Event-Währung kann in der „Hexen-Schatzkammer“ gegen Gegenstandsbelohnungen eingetauscht werden, darunter das eventexklusive SR-Schicksrad „Breitkrempiger Hexenhut“, Stein der Weisen, Unbefleckter Kern, Lumenkern und mehr.\n2. Während des Events ist „Sondereinsatzdokument: Schatten von Reni Stadt“ kostenlos verfügbar, und durch das Abschließen von Event-Erfolgen erhältst du außerdem den eventexklusiven Avatar „Im Namen des Silbernen Schlüssels: Davendale“!\n\n<Title:Event-Zeitraum>\n1. 12. Januar, 9:00 Uhr – 26. Januar, 9:00 Uhr (GMT+8): Alle Event-Inhalte stehen zur Teilnahme bereit.\n2. 26. Januar, 9:00 Uhr – 2. Februar, 9:00 Uhr (GMT+8): Nur „Hexen-Schatzkammer“ und „Erfolgsbelohnungen“ bleiben verfügbar, während andere Inhalte beendet sind und nicht mehr gespielt werden können.\n\n<Title: Hexenladen>\n1. „Hexenladen“ besteht aus 5 Stufen, wobei alle 2 Tage automatisch eine Stufe freigeschaltet wird.\n2. Jede Herausforderung verbraucht 120 Punkte Menophin, und erfolgreiche Herausforderungen bringen Event-Währung ein.\n3. Nach Abschluss einer Stufe wird die Funktion „Reproduktion“ für diese Stufe freigeschaltet. Bitte beachten: Die Nutzung der Funktion „Reproduktion“ gewährt keine Synchro-Rate.\n4. Du kannst Alumni-Unterstützung nutzen, um Stufen einfacher abzuschließen.\n\n<Title: Event-Bonus>\n1. Schutzherren, die bestimmte Erwecker oder Schicksräder besitzen (müssen nicht aufgestellt sein), können bei Quests im „Hexenladen“ zusätzliche Drop-Boni für Belohnungen von „Schädel des blassen Tieres“, „Schattenbestien-Schädel“ und „Scharlachrotes Biestschädel“ erhalten. Die genauen Boni sind wie folgt:\n Erwecker „Davendale“: Erweckung 0/1/2/3 und höher, Bonus 20%/30%/40%/50%\n SSR-Schicksrad „Kostbarste Sammlung“: Stapelposition 0/1/2/3 und höher, Bonus 20%/30%/40%/50%\n SR-Schicksrad „Breitkrempiger Hexenhut“: Stapelposition 0/1/2/3 und höher, Bonus 20%/30%/40%/50%\n2. Die „Event-Boni“ verschiedener Erwecker oder Schicksräder werden kumulativ berechnet.\n3. Bitte beachten: Die Erstabschluss-Belohnungen für Herausforderungen im Wahnsinnsmodus sind von „Event-Boni“ nicht betroffen.\n\n<Title: Hexen-Schatzkammer>\n1. Es gibt drei „Hexen-Schatzkammern“ mit folgenden Öffnungszeiten:\n „Sorgenlindernde Waren“: 12. Januar, 9:00 Uhr – 2. Februar, 9:00 Uhr.\n „Prächtige Schätze“: 14. Januar, 9:00 Uhr – 2. Februar, 9:00 Uhr.\n „Sammelbare Kuriositäten“: 16. Januar, 9:00 Uhr – 2. Februar, 9:00 Uhr.\n2. Jeder Tausch verbraucht 750 „Schädel des blassen Tieres“/„Schattenbestien-Schädel“/„Scharlachrotes Biestschädel“ und gewährt zufällig fünf Gegenstandsbelohnungen aus der Schatzkammer.\n3. Die Gegenstandsbelohnungen jeder Schatzkammer sind in „Spezielle Gegenstände“ und „Normale Gegenstände“ unterteilt. Beim Zurücksetzen kann die verbleibende Menge bestimmter Gegenstandsbelohnungen auf das Maximum zurückgesetzt werden, mit folgenden spezifischen Regeln:\n(1) Bei den ersten beiden Rücksetzungen: Wenn keine „Speziellen Gegenstände“ mehr übrig sind, kann der Schutzherr das Zurücksetzen wählen. Nach dem Zurücksetzen werden die verbleibenden Mengen sowohl der „Speziellen Gegenstände“ als auch der „Normalen Gegenstände“ auf das Maximum zurückgesetzt; alternativ kann der Schutzherr fortfahren zu tauschen. Wenn auch keine „Normalen Gegenstände“ mehr übrig sind, muss ein Zurücksetzen durchgeführt werden, um weiterzutauschen.\n(2) Ab der dritten Rücksetzung: Ein Zurücksetzen kann nur durchgeführt werden, wenn keine „Normalen Gegenstände“ mehr übrig sind, wodurch die verbleibende Menge an „Normalen Gegenständen“ auf das Maximum zurückgesetzt wird, während „Spezielle Gegenstände“ nicht mehr zurückgesetzt werden.\n\n<Title: Sondereinsatzdokument>\n1. Während des Events ist „Sondereinsatzdokument: Schatten von Reni Stadt“ kostenlos verfügbar.\n2. Nach dem Ende des Events bleibt der Untersuchungsfortschritt von „Sondereinsatzdokument: Schatten von Reni Stadt“ erhalten. Falls „Sondereinsatzdokument: Schatten von Reni Stadt“ während des Events nicht freigeschaltet wurde, kann es nach dem Event durch den Verbrauch von „Realitätsanfang“ *7 freigeschaltet werden.\n3. Unabhängig davon, ob während des Events oder danach: Das Abschließen von „Sondereinsatzdokument: Schatten von Reni Stadt“ gewährt „Schlüssel: Wahre Gestalt des Grauen Nebels“."
  },
  Activity_122520_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_122521_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_122803_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_122803_ActivityPlot = {
    Text = "Nach dem Kauf kann “Mouchette“ aktiviert werden\n<BlueQuality: Persönlichkeitsvertiefung +4, schalte Übertriebene Verherrlichung frei>"
  },
  Activity_122804_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_122804_ActivityPlot = {
    Text = "Nach dem Kauf kann “Mouchette“ aktiviert werden <BlueQuality: Erwachen 3>"
  },
  Activity_122827_ActivityName = {
    Text = "Zucht des Segens"
  },
  Activity_122827_ActivityTips = {
    Text = "<Title:Einführung>\n·Während der Aktivität können Geheimnisträger nach Erfüllung bestimmter Ziele die entsprechenden Belohnungen im “Zucht des Segens“ erhalten."
  },
  Activity_122827_BannerText = {
    Text = "Kostenlos Phantasma-Robe erhalten!"
  },
  Activity_123150_ActivityName = {
    Text = "Schädeljägerin"
  },
  Activity_123150_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des „Kopfjägerin\"-Events können Schutzherren voreingestellte Systemteams mit Daffodil verwenden, um bestimmte Level unbegrenzt zu erleben.\nBeim Erleben der Event-Level sind Änderungen an den Erweckten Körpern in der Teamaufstellung nicht erlaubt.\n<Title:Event-Belohnungen>\nNach dem erstmaligen erfolgreichen Abschluss der Level-Herausforderung können Spieler Probebelohnungen in der Event-Oberfläche erhalten."
  },
  Activity_123151_ActivityName = {
    Text = "Herr von Necrovia"
  },
  Activity_123151_ActivityTips = {
    Text = "<Title:Aktionsregeln>\n· Während der Aktivität “Herr der Begrabenen Knochen“ können Schutzherren die systemvorgeschlagene Gruppe mit Doresain unbegrenzt in den festgelegten Levels erleben. \n· Während des Erlebens der Aktionslevels kann der Erwecker in der Formation nicht angepasst werden. \n<Title:Aktionsbelohnungen>\n· Nach erstmaligem Abschluss der Level-Herausforderung können Belohnungen für das Testspiel im Aktionsinterface abgeholt werden."
  },
  Activity_123152_ActivityName = {
    Text = "Meerestapfer"
  },
  Activity_123152_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des „Meerestapfer\"-Events können Schutzherren voreingestellte Systemteams mit Miryam verwenden, um bestimmte Level unbegrenzt zu erleben.\nBeim Erleben der Event-Level sind Änderungen an den Erweckten Körpern in der Teamaufstellung nicht erlaubt.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss der Level-Herausforderung können Spieler Probebelohnungen in der Event-Oberfläche abholen."
  },
  Activity_123322_ActivityName = {
    Text = "Silberfrostreise"
  },
  Activity_123322_ActivityTips = {
    Text = "<Title:Aktionsregeln>\n1. Schutzherren können nach Abschluss bestimmter Aufgaben in der “Silberfrostreise“ Belohnungen erhalten.\n2. Die “Silberfrostreise“ endet am 12. Januar um 9:00 Uhr (GMT+8).\n3. Nach dem Freischalten der “Fortgeschrittenen Chronik“ können zusätzliche Belohnungen nach Abschluss der Aufgaben erhalten werden.\n4. Bitte beachten: Die in dieser Aktion freigeschaltete “Fortgeschrittene Chronik“ ist nur während dieser Aktion gültig. Schutzherren sollten verantwortungsbewusst konsumieren."
  },
  Activity_123322_BannerText = {
    Text = "Spezielle Reiseaktivität zeitlich begrenzt geöffnet!"
  },
  Activity_123323_ActivityName = {
    Text = "Verrückter Tanz der goldenen Schafe"
  },
  Activity_123323_ActivityTips = {
    Text = "<Title:Aktivitätsregeln>\n1. Geheimnisträger können nach Abschluss bestimmter Aufgaben der Chronik Belohnungen im „Verrückter Tanz der goldenen Schafe \" erhalten.\n2. „Verrückter Tanz der goldenen Schafe\" endet am 26. Januar um 9:00 Uhr(GMT+8).\n3. Nach dem Freischalten der „Fortgeschrittenen Chronik \" können zusätzliche Belohnungen nach Abschluss der Aufgaben erhalten werden.\n4. Bitte beachten: Die in dieser Aktion freigeschaltete „Fortgeschrittene Chronik\" gilt nur während dieser Aktion. Geheimnisträger sollten verantwortungsbewusst konsumieren."
  },
  Activity_123323_BannerText = {
    Text = "Spezielle Reiseaktivität zeitlich begrenzt geöffnet!"
  },
  Activity_124049_ActivityName = {
    Text = "Korruptes Gehirn"
  },
  Activity_124049_ActivityTips = {
    Text = "<Title:Aktionsregeln>\n· Während der Aktivität “Verfaultes Gehirn“ können Schutzherren ein vordefiniertes Team, das “Schmelzen · Dor“ enthält, unbegrenzt in bestimmten Levels erleben. \n· Während des Erlebnisses in den Aktionslevels können die Erwecker im Team nicht angepasst werden. \n<Title:Aktionsbelohnungen>\n· Nach dem erstmaligen Bestehen der Level-Herausforderung können im Aktionsfenster Testbelohnungen abgeholt werden."
  },
  Activity_124050_ActivityName = {
    Text = "Meerestapfer"
  },
  Activity_124050_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des „Meerestapfer\"-Events können Schutzherren voreingestellte Systemteams mit Miryam verwenden, um bestimmte Level unbegrenzt zu erleben.\nBeim Erleben der Event-Level sind Änderungen an den Erweckten Körpern in der Teamaufstellung nicht erlaubt.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss der Level-Herausforderung können Spieler Probebelohnungen in der Event-Oberfläche abholen."
  },
  Activity_124052_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_124053_ActivityName = {
    Text = "Dornenkönigin"
  },
  Activity_124053_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des Events „Königin der Dornen\" können Schutzherren voreingestellte Systemteams mit Wanda verwenden, um bestimmte Level unbegrenzt oft zu spielen.\nBeim Spielen der Event-Level können keine Änderungen an den Erweckten Körpern in der Teamaufstellung vorgenommen werden.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss einer Level-Herausforderung können Probebelohnungen in der Event-Oberfläche abgeholt werden."
  },
  Activity_124800_ActivityName = {
    Text = "Ich bin dran"
  },
  Activity_124801_ActivityName = {
    Text = "Phasenumschaltung"
  },
  Activity_124801_ActivityPlot = {
    Text = "„Ich will, dass alle die Omnipotenten Karten spielen!“\nBesucher aus anderen Zeitlinien betraten versehentlich den Phasenduell-Raum und verwandelten ihn in eine völlig andere Form.\nUm den Raum erneut umzukehren, müssen Schutzherren aus verschiedenen Zeitlinien den Stärksten unter sich bestimmen und diesen Besucher herausfordern."
  },
  Activity_124801_ActivityTips = {
    Text = "<Title:Ereignisübersicht>\n1. Während des Ereignisses können Schutzherren am „Phasenduell\" teilnehmen, um Erfolge in „Erfolgsbelohnungen\" abzuschließen und „Magische Eicheln\" einzufordern.\n2. „Magische Eicheln\" können verwendet werden, um reichhaltige Belohnungen in „Rundenwunder\" einzufordern, darunter der ereignisexklusive Avatar „Runde umkehren: Wankard-Karte\", 10 ereignisexklusive Sticker sowie „zersplitterter Traum\", „Sternenrestträume\" und mehr.\n3. Während des Ereignisses wird „Mehrdimensionale Verbindung: Ich bin dran\" kostenlos verfügbar sein!\n4. Wenn Schutzherren während des Ereignisses „Mehrdimensionale Verbindung: Ich bin dran: Gast aus einer anderen Welt\" abgeschlossen haben, wird der Kampfhintergrund von „Phasenduell\" vorübergehend durch „Ich bin dran: Geistlandschaft\" ersetzt.\n\n<Title:Erfolgsbelohnungen>\n1. „Erfolgsbelohnungen\" umfasst „Arkane Prüfung\", „Ehrenprüfung\" und „Schwellenprüfung\". Schutzherren können Erfolgsziele abschließen, um „Magische Eicheln\" einzufordern.\n2. In den Erfolgen der „Arkanen Prüfung\" bringen jeweils 3 besiegte gegnerische Erwecker 10 „Magische Eicheln\" ein, bis zu 50-mal. Jeweils 6 entfesselte Verherrlichungen bringen 10 „Magische Eicheln\" ein, bis zu 50-mal. Jeweils 20 gespielte Karten bringen 10 „Magische Eicheln\" ein, bis zu 50-mal.\n3. Erwecker, Schicksräder und Possen, die vorübergehend über Kernthema freigeschaltet wurden, zählen regulär für die Siegesanzahl und die Anzahl gespielter Karten.\n\n<Title:Rundenwunder>\n1. Schutzherren können „Magische Eicheln\" sammeln, um entsprechende Belohnungen einzufordern. Das Sammeln von 3.600 „Magischen Eicheln\" schaltet alle Kernbelohnungen frei, und das Sammeln von 6.000 „Magischen Eicheln\" schaltet alle Belohnungen frei!\n2. Das Abschließen von „Ich bin dran: Gast aus einer anderen Welt\" schaltet Belohnungen für das Sammeln von 100–900 „Magischen Eicheln\" frei, und das Abschließen von „Ich bin dran: Der Moment der Umkehr aller Dinge\" schaltet Belohnungen für das Sammeln von 1.000–6.000 „Magischen Eicheln\" frei.\n\n<Title:Mehrdimensionale Verbindung>\n1. Während des Ereignisses wird „Mehrdimensionale Verbindung: Ich bin dran\" kostenlos verfügbar sein.\n2. Nach dem Ende des Ereignisses bleibt der Ermittlungsfortschritt von „Mehrdimensionale Verbindung: Ich bin dran\" erhalten. Wenn „Mehrdimensionale Verbindung: Ich bin dran\" während des Ereignisses nicht freigeschaltet wurde, kann es nach dem Ende des Ereignisses weiterhin durch das Ausgeben von „Realitätsanfang\" *3 freigeschaltet werden.\n3. Unabhängig davon, ob es während des Ereigniszeitraums geschieht, belohnt das Abschließen von „Mehrdimensionale Verbindung: Ich bin dran\" mit „Posse: Wirtshaus-Tür\".\n\n<Title:Ereignisdauer>\nDieses Ereignis ist nur vom 16. März um 9:00 Uhr bis zum 30. März um 9:00 Uhr (GMT+8) verfügbar. Das Ereignis endet nach dem 30. März um 9:00 Uhr (GMT+8). Schutzherren, bitte vergesst nicht, eure Belohnungen in „Rundenwunder\" einzufordern."
  },
  Activity_124801_BannerText = {
    Text = "Zeitlich begrenztes Sonderereignis!"
  },
  Activity_124801_UnlockConditionExplanation = {
    Text = "Abgeschlossen „Operation“ 3-2·hart zur Freischaltung"
  },
  Activity_124834_ActivityName = {
    Text = "Im Namen des Nebels"
  },
  Activity_124834_ActivityPlot = {
    Text = "Vergessene Vorabend × Nebelreich-Sequenz\nZusammenarbeit Spezial Einladung\n\n„Mouchette, das Ermittlungsteam... oh nein, ich bin nicht mehr die Vorhut des Ermittlungsteams. Also, lass mich mich neu vorstellen – mein Name ist Mouchette, nur ein liebes Mädchen~\""
  },
  Activity_124834_ActivityTips = {
    Text = "<Title:Aktivitätsregeln>\n·Während der Veranstaltung „Im Namen des Nebels \", nach Abschluss des ersten Kapitels des Ermittlungseinsatzes „Ostviertel Geheimnis\", kann der brandneue limitierte SSR-Erwecker „Mouchette \" kostenlos erhalten werden!\n·Bei der 2. bis 16. Erweckung des gleichen SSR-Erweckers wird jeder Erweckung in 1 Fragment des entsprechenden Erweckers und „Ursprüngliche Abscheidung\" × 50 umgewandelt; ab der 17. Erweckung wird der limitierte SSR-Erwecker in „Seelenkernsplitter der Essenz \"× 2, „Seelenkernsplitter\" × 6 und „Ursprüngliche Abscheidung \"× 250 umgewandelt."
  },
  Activity_124834_BannerText = {
    Text = "Kostenloser limitierter Erwecker"
  },
  Activity_124981_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_124982_ActivityName = {
    Text = "Spaltungsopfer·Chaos"
  },
  Activity_124982_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des „Spaltungsopfer·Chaos\"-Events können Schutzherren voreingestellte Systemteams mit „24\" verwenden, um bestimmte Level unbegrenzt zu erleben.\nBeim Spielen der Event-Level können keine Änderungen an den Erweckten Körpern in der Teamaufstellung vorgenommen werden.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss einer Level-Herausforderung können Probebelohnungen in der Event-Oberfläche abgeholt werden."
  },
  Activity_124983_ActivityName = {
    Text = "Spaltungsopfer · Fleisch"
  },
  Activity_124983_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des Events „Spaltungsopfer · Fleisch\" können Schutzherren voreingestellte Systemteams mit „24\" verwenden, um bestimmte Level unbegrenzt oft zu spielen.\nBeim Spielen der Event-Level können keine Änderungen an den Erweckten Körpern in der Teamaufstellung vorgenommen werden.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss einer Level-Herausforderung können Probebelohnungen in der Event-Oberfläche abgeholt werden."
  },
  Activity_124984_ActivityName = {
    Text = "Namenloses Gedicht"
  },
  Activity_124984_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des „Namenloses Gedicht\"-Events können Schutzherren voreingestellte Systemteams mit Horla verwenden, um bestimmte Level unbegrenzt zu erleben.\nBeim Erleben der Event-Level sind Änderungen an den Erweckten Körpern in der Teamaufstellung nicht erlaubt.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss der Level-Herausforderung können Spieler Probebelohnungen in der Event-Oberfläche abholen."
  },
  Activity_124985_ActivityName = {
    Text = "Spaltungsopfer·Tiefe See"
  },
  Activity_124985_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des Events „Spaltungsopfer·Tiefe See\" können Schutzherren voreingestellte Systemteams mit „24\" verwenden, um bestimmte Level unbegrenzt oft zu spielen.\nBeim Spielen der Event-Level können keine Änderungen an den Erweckten Körpern in der Teamaufstellung vorgenommen werden.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss einer Level-Herausforderung können Probebelohnungen in der Event-Oberfläche abgeholt werden."
  },
  Activity_124986_ActivityName = {
    Text = "Spaltungsopfer·Überdimensional"
  },
  Activity_124986_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des Events „Spaltungsopfer·Überdimensional\" können Schutzherren voreingestellte Systemteams mit „24\" verwenden, um bestimmte Level unbegrenzt oft zu spielen.\nBeim Spielen der Event-Level können keine Änderungen an den Erweckten Körpern in der Teamaufstellung vorgenommen werden.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss einer Level-Herausforderung können Probebelohnungen in der Event-Oberfläche abgeholt werden."
  },
  Activity_124987_ActivityName = {
    Text = "Mehrfachheilung·Replik"
  },
  Activity_124987_ActivityPlot = {
    Text = "Symptom: Hysterie, auch bekannt als hysterische Störung.\nIn eurer Ära ist es gleichbedeutend mit dem Tod.\n\nZum Glück sind die Wissenschaftler und Ermittler der Misaq gleichermaßen verrückt: Sie sind entschlossen, dieses Problem zu lösen"
  },
  Activity_124987_ActivityStageEndContent = {
    Text = "Das Event ist beendet. Derzeit ist nur „Persönlichkeitsanalyse\" verfügbar."
  },
  Activity_124987_ActivityTips = {
    Text = "<Title:Aktivitätsübersicht>\n1. Während der Aktivität können Schutzherren durch die zeitlich begrenzten Spielmodi „Erinnerungscode„, „Manische Anhäufung„ und „Erreichungsbelohnungen„ die Währung „Erinnerungspuzzle„ sammeln. „Erinnerungspuzzle„ können in der „Persönlichkeitsanalyse„ verwendet werden, um Artikel zu kaufen, darunter das limitierte SR-Schicksalsrad „Silberkabeljaus Entschlossenheit„, Lumenkern, Unbefleckter Kern und mehr. \n2. Während der Aktivität wird das „Sondereinsatzdokument: Ruhige Spaltung„ zeitlich kostenlos freigeschaltet. Durch das Erreichen von Aktivitätszielen kann auch das limitierte Avatar „Im Namen des Silbernen Schlüssels: ‚24'„ erhalten werden!\n\n<Title:Aktivitätszeit>\n1. Vom 23. Februar 9:00 bis 9. März 9:00 (GMT+8) können alle Aktivitätsmodi teilgenommen werden. \n2. Vom 9. März 9:00 bis 16. März 9:00 (GMT+8) können nur die „Persönlichkeitsanalyse„ und die Erreichungsbelohnungen teilnehmen. \n\n<Title:Erinnerungscode>\n1. „Erinnerungscode„ besteht aus 5 Levels, die alle 2 Tage automatisch freigeschaltet werden. \n2. Jede Herausforderung verbraucht 120 Menophin. Bei erfolgreicher Herausforderung erhält man die Aktivitätswährung. \n3. Nach dem Abschluss eines Levels wird die Funktion „Wiederholen„ für dieses Level freigeschaltet. Bitte beachten: Bei Verwendung der Funktion „Wiederholen„ kann die Synchro-Rate nicht erlangt werden. \n4. Es können Alumni-Kampfunterstützung und „Resonanz: Dissoziative Störung„ verwendet werden, um das Durchkommen zu erleichtern. \n\n<Title:Rationale Verstärkung>\n1. Schutzherren mit bestimmten Erweckten Körpern oder Schicksalsrädern (keine Aufstellung erforderlich) können die Währung „Erinnerungspuzzle„ in den Belohnungen der „Erinnerungscode„ um zusätzliche Drops erhöhen. Die genauen Verstärkungen sind wie folgt: \n Erweckter Körper „24„: Erwachen 0/1/2/3 und mehr, Verstärkung 20%/30%/40%/50%. \n SSR-Schicksalsrad „Verstümmelungsrückprall„: Stapel 0/1/2/3 und mehr, Verstärkung 20%/30%/40%/50%. \n SR-Schicksalsrad „Silberkabeljaus Entschlossenheit„: Stapel 0/1/2/3 und mehr, Verstärkung 20%/30%/40%/50%. \n2. Die „Rationale Verstärkung„ von verschiedenen Erweckten Körpern oder Schicksalsrädern wird additiv berechnet. \n3. Besonders, die Belohnungen für den ersten Abschluss der Wahnsinnsmodus-Herausforderung werden nicht von der „Rationalen Verstärkung„ beeinflusst. \n\n<Title:Resonanz: Dissoziative Störung>\n1. Schutzherren können durch das Erreichen von Aktivitätszielen „Spaltendes Herz„ erhalten. \n2. Durch den Verbrauch von „Spaltendes Herz„ kann die „Resonanz: Dissoziative Störung„ aktiviert werden, um folgende Verstärkungen zu erhalten: \n(1) Schutzherren wird es in den Aktivitätsmodi „Erinnerungscode„ und „Sondereinsatzdokument: Ruhige Spaltung„ leichter gemacht, Herausforderungen zu bestehen. \n(2) Die Belohnungen für den Abschluss der „Erinnerungscode„-Herausforderung werden erhöht. \n(3) Aktivierung des Aktivitätsmodi „Manische Anhäufung„. \n\n<Title: Manische Anhäufung>\n1. Nach der Aktivierung der Resonanz „Diagnose: Spaltung der Persönlichkeit„ erhält man automatisch jede Stunde 60 „Erinnerungspuzzle α„, maximal 25 Stunden speichern. \n2. Nach der Aktivierung der Resonanz „Kognitive Resonanz„ erhält man automatisch jede Stunde 30 „Erinnerungspuzzle β„, maximal 25 Stunden speichern. \n\n<Title:Sondereinsatzdokument>\n1. Während der Aktivität kann das „Sondereinsatzdokument: Ruhige Spaltung„ kostenlos freigeschaltet werden. \n2. Nach Beendigung der Aktivität bleibt der Fortschritt des „Sondereinsatzdokuments: Ruhige Spaltung„ erhalten. Durch das Abschließen von während der Aktivität nicht abgeschlossenen Ermittlungsereignissen können die gleichen Belohnungen wie während der Aktivität erhalten werden. Wenn das „Sondereinsatzdokument: Ruhige Spaltung„ während der Aktivität nicht freigeschaltet wurde, kann es nach der Aktivität weiterhin mit „Realitätsanfang„ *7 freigeschaltet werden. \n3. Unabhängig davon, ob während der Aktivität oder nicht, nach dem Abschluss des „Sondereinsatzdokuments: Ruhige Spaltung„ kann „Posse: Alles von ihr„ erhalten werden. \n\n<Title:Replikationskompensation>\n1. Schutzherren, die das „Sondereinsatzdokument: Ruhige Spaltung„ zuvor freigeschaltet haben, erhalten während dieser Replikationsaktivität eine Entschädigung von 700 „Erinnerungspuzzle α„, wenn sie es erneut freischalten. \n2. Schutzherren, die zuvor das limitierte Avatar „Im Namen des Silbernen Schlüssels: ‚24'„ erhalten haben, erhalten bei wiederholtem Erhalt automatisch „Einladung des Unstofflichen„ *1. \n3. Schutzherren, die zuvor das Material zur Aktivierung der Resonanz „Spaltendes Herz„ erhalten haben, erhalten für jedes zusätzliche „Spaltendes Herz„ automatisch „Rosenskript„ *5000. \n"
  },
  Activity_124987_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_124988_ActivityName = {
    Text = "Seelensammlerin"
  },
  Activity_124988_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des „Seelensammlerin\"-Events können Schutzherren voreingestellte Systemteams mit Helot: Kette verwenden, um bestimmte Level unbegrenzt zu erleben.\nBeim Erleben der Event-Level sind Änderungen an den Erweckten Körpern in der Teamaufstellung nicht erlaubt.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss der Level-Herausforderung können Spieler Probebelohnungen in der Event-Oberfläche abholen."
  },
  Activity_125364_ActivityName = {
    Text = "Nachrichten aus Haicheng"
  },
  Activity_125364_ActivityPlot = {
    Text = "Macht, Begierde, und der Rausch des Reichtums; auf dem Altar, wo Leichname im tiefen Herrenhaus liegen, öffnet das uralte Wesen langsam seine Augen. \n Ah, aber das ist keine erschreckende Geschichte; Er „liebt\" dich und wird dich für immer „beschützen\"... Er will dir alles „Beste\" geben."
  },
  Activity_125364_ActivityStageEndContent = {
    Text = "Die Aktivität ist beendet, derzeit nur Teilnahme an „Verlassene Wildhaus\" möglich"
  },
  Activity_125364_ActivityTips = {
    Text = "<Title:Event-Übersicht>\n1. Während des Events können Schutzherren über das zeitlich begrenzte Gameplay „Xuan-Nü ohne Form“ und „Erfolgsbelohnungen“ die Event-Währung „Birnenpaste“ sammeln. „Birnenpaste“ kann in „Verlassene Wildhaus“ gegen Belohnungen eingetauscht werden, darunter das eventexklusive SR-Schicksrad „Magnolienköder“, Lumenkern, Unbefleckter Kern, Weisheitsstein Splitter, Mimetische Kristall und mehr.\n\n<Title:Xuan-Nü ohne Form>\n1. „Xuan-Nü ohne Form“ besteht aus 9 Material-Stufen, die ohne Erkundung direkt herausgefordert werden können, wobei jeden Tag eine neue Stufe geöffnet wird.\n2. Jede Herausforderung verbraucht 120 Menophin, und erfolgreiche Herausforderungen bringen Entwicklungsmaterialien und Event-Währung ein.\n3. Nach dem Abschließen einer Stufe wird die Funktion „Reproduktion“ für diese Stufe freigeschaltet. Bitte beachten: Die Nutzung der Funktion „Reproduktion“ gewährt keine Synchro-Rate.\n4. Du kannst Alumni-Unterstützung nutzen, um Stufen einfacher abzuschließen.\n\n<Title:Event-Boni>\n1. Schutzherren, die bestimmte Erwecker oder Schicksräder besitzen (müssen nicht aufgestellt sein), erhalten bei den Stufenaufgaben von „Xuan-Nü ohne Form“ (einschließlich Reproduktion) zusätzliche Drop-Boni für „Birnenpaste“. Die genauen Boni sind wie folgt:\n Erwecker „Xu“: Erwachen 0/1/2/3 und höher, Bonus 20%/30%/40%/50%\n SSR-Schicksrad „verärgertes Stirnrunzeln“: Stapelposition 0/1/2/3 und höher, Bonus 20%/30%/40%/50%\n SR-Schicksrad „Magnolienköder“: Stapelposition 0/1/2/3 und höher, Bonus 20%/30%/40%/50%\n2. Die „Event-Boni“ verschiedener Erwecker oder Schicksräder werden additiv berechnet.\n3. Bitte beachten: Die Erstabschluss-Belohnungen für Herausforderungen im Wahnsinnsmodus sind von den genannten Boni nicht betroffen.\n\n<Title:Verlassene Wildhaus>\n1. Jede „Opfergabe“ verbraucht 750 „Birnenpaste“ und gewährt zufällig fünf Gegenstandsbelohnungen aus „Verlassene Wildhaus“.\n2. Die Gegenstandsbelohnungen aus „Verlassene Wildhaus“ sind in „Spezielle Gegenstände“ und „Normale Gegenstände“ unterteilt. Beim Zurücksetzen kann die verbleibende Menge an speziellen Gegenstandsbelohnungen auf das Limit zurückgesetzt werden, mit folgenden spezifischen Regeln:\n(1) Bei den ersten 5 Rücksetzungen: Wenn keine „Speziellen Gegenstände“ mehr übrig sind, können Schutzherren das Zurücksetzen wählen, wodurch die verbleibenden Mengen an „Speziellen Gegenständen“ und „Normalen Gegenständen“ auf das Limit zurückgesetzt werden. Schutzherren können sich auch dafür entscheiden, den Tausch fortzusetzen; wenn keine „Normalen Gegenstände“ mehr übrig sind, muss ein Zurücksetzen durchgeführt werden, um weiterzutauschen.\n(2) Ab der 6. Rücksetzung: Ein Zurücksetzen kann nur durchgeführt werden, wenn keine „Normalen Gegenstände“ mehr übrig sind, und das Zurücksetzen setzt die verbleibende Menge an „Normalen Gegenständen“ auf das Limit zurück, während „Spezielle Gegenstände“ nicht mehr zurückgesetzt werden.\n\n<Title:Bewusstseinsdrift>\n1. Während des Events kann „Nachtgespräch unter dem Fächer“ kostenlos freigeschaltet werden.\n2. Nach dem Ende des Events bleibt der Untersuchungsfortschritt von „Nachtgespräch unter dem Fächer“ erhalten. Das Abschließen von Untersuchungsereignissen, die während des Events nicht beendet wurden, gewährt weiterhin dieselben Untersuchungsbelohnungen wie während des Events. Falls „Nachtgespräch unter dem Fächer“ während des Events nicht freigeschaltet wurde, kann es nach dem Ende des Events durch den Verbrauch von „Realitätsanfang“*3 freigeschaltet werden.\n3. Unabhängig davon, ob während des Events oder danach: Das Abschließen von „Bewusstseinsdrift: Nachtgespräch unter dem Fächer“ gewährt „Posse: Erinnerungen an das alte Herrenhaus“.\n\n<Title:Event-Zeitraum>\n1. 26. Januar, 9:00 Uhr – 9. Februar, 9:00 Uhr (GMT+8): Alle Inhalte der Event-Übersicht stehen zur Teilnahme bereit.\n2. 9. Februar, 9:00 Uhr – 16. Februar, 9:00 Uhr (GMT+8): Nur „Verlassene Wildhaus“ und „Erfolgsbelohnungen“ bleiben verfügbar; alle anderen Inhalte sind beendet und können nicht mehr gespielt werden.\n3. Nach dem 16. Februar, 9:00 Uhr (GMT+8), wird nicht eingetauschte „Birnenpaste“ im Verhältnis von 40 „Rosenskript“ eingezogen. Bitte überprüfe dein Postfach rechtzeitig, um sie abzuholen."
  },
  Activity_125364_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_125366_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_125366_ActivityPlot = {
    Text = "Nach dem Kauf kann „Xu\" aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4, Übersteigerter Wutanfall freischalten>"
  },
  Activity_125367_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_125368_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_125368_ActivityPlot = {
    Text = "Nach dem Kauf kann „Xu\" <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_126275_ActivityName = {
    Text = "Selbstfesselung des Webers"
  },
  Activity_126275_ActivityPlot = {
    Text = "Das Rad dreht sich sanft, spinnt sich unaufhörlich durch die Äonen. Tanze entlang der silbernen Fäden, o Große Weberin. Denn das Schicksal ist die Bühne, von der du niemals fliehen kannst.\nRichterin. Erlöserin. Herrin. Gefangene...\nVon dem Moment an, als du diese Bretter betratst, war die Rolle, die du spielen solltest, nicht mehr deine Wahl."
  },
  Activity_126275_ActivityStageEndContent = {
    Text = "Das Event ist beendet. Derzeit ist nur der „Theatergeschenkeladen\" verfügbar."
  },
  Activity_126275_ActivityTips = {
    Text = "<Title:Aktivitätsübersicht>\nWährend der Aktivitätsdauer können die Schutzherren durch die zeitlich begrenzten Spielmodi „Bühne der Puppe \" und „Erreichungsbelohnung\" die Aktivitätswährung „Samt-Sitzplatzticket \" sammeln. Das „Samt-Sitzplatzticket\" kann im „Theatergeschenkeladen \" gegen Belohnungen eingetauscht werden, einschließlich des aktivitätsbegrenzten SR Schicksalsrads „Glücksrad\", Kern der Leere, Unbefleckter Kern, Weisheitsstein Splitter, Mimetische Kristall und mehr.\n\n<Title:Bühne der Puppe>\n1. Die „Bühne der Puppe \" umfasst 5 Level, wobei alle 2 Tage ein Level geöffnet wird.\n2. Jede Herausforderung verbraucht „Menophin\" × 120. Bei erfolgreichem Abschluss der Herausforderung erhält man Trainingsmaterialien und Aktivitätswährung.\n3. Nach Abschluss eines Levels wird die „Reproduktions \"-Funktion dieses Levels freigeschaltet. Bitte beachten Sie: Bei Verwendung der „Reproduktions\"-Funktion kann die Synchronisationsrate nicht erzielt werden.\n4. Sie können die Unterstützung der Alumni nutzen, um Ihnen das Abschließen der Level zu erleichtern.\n\n<Title:Aktivitätsboni>\n1. Die Schutzherren, die über bestimmte Erwecker oder Schicksalsräder verfügen(nicht erforderlich im Einsatz), können einen zusätzlichen Droppbonus für das „Samt-Sitzplatzticket \" in den Belohnungen der „Bühne der Puppe\"-Levelaufgabe erhalten(einschließlich Reproduktion), die spezifischen Boni sind wie folgt:\n: Erwecker „Arachne \": Erwachen 0/1/2/3 und mehr, Bonus 20%/30%/40%/50%\n: SSR Schicksalsrad „Netz der Ewigen Weberkunst\": Stapel 0/1/2/3 und mehr, Bonus 20%/30%/40%/50%\n: SR Schicksalsrad „Glücksrad \": Stapel 0/1/2/3 und mehr, Bonus 20%/30%/40%/50%\n2. Die „Aktivitätsboni\" verschiedener Erwecker oder Schicksalsräder werden kumulativ berechnet.\n3. Besonders, die Belohnung für die erste Herausforderung im Wahnsinnsmodus wird nicht von den oben genannten Boni beeinflusst.\n\n<Title:Theatergeschenkeladen>\n1. Jeder „Geschenk-Tausch \" verbraucht 750 „Samt-Sitzplatzticket\" und erhält zufällig fünf Belohnungsgegenstände aus dem „Theatergeschenkeladen \".\n2. Die Belohnungsgegenstände im „Theatergeschenkeladen\" sind in „Spezielle Gegenstände \" und „Normale Gegenstände\" unterteilt. Bei einer Rücksetzung kann die verbleibende Anzahl der speziellen Gegenstandbelohnungen auf das Maximum zurückgesetzt werden. Die spezifischen Regeln sind:\n(1) Erste 5 Rücksetzungen: Wenn „Spezielle Gegenstände \" keine verbleibende Anzahl mehr haben, kann der Schutzherr eine Rücksetzung wählen. Nach der Rücksetzung werden die verbleibenden Mengen der „Spezielle Gegenstände\" und „Normale Gegenstände \" auf das Maximum zurückgesetzt; es kann auch gewählt werden, den Tausch fortzusetzen. Wenn auch keine „Normale Gegenstände\" mehr vorhanden sind, muss eine Rücksetzung erfolgen, um den Tausch fortzusetzen.\n(2) Ab der 6. Rücksetzung: Eine Rücksetzung kann nur erfolgen, wenn keine „Normale Gegenstände \" mehr vorhanden sind. Die Rücksetzung wird die verbleibende Anzahl der „Normale Gegenstände\" auf das Maximum zurücksetzen, „Spezielle Gegenstände \" werden nicht mehr zurückgesetzt.\n\n<Title:Aktivitätszeit>\n1. 20. April 9:00 – 18. Mai 9:00(GMT+8): Alle Aktivitätsinhalte sind verfügbar.\n2. 4. Mai 9:00 – 11. Mai 9:00(GMT+8): Nur „Theatergeschenkeladen\" und „Erreichungsbelohnung \" bleiben erhalten.\n3. Nach dem 11. Mai 9:00(GMT+8) werden verbleibende „Samt-Sitzplatzticket\" gemäß einem Rückkaufverhältnis von 40 „Rosenskript \" pro Ticket zurückgenommen. Bitte überprüfen Sie Ihre Belohnungen."
  },
  Activity_126275_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_126365_ActivityName = {
    Text = "Schicksalschronik"
  },
  Activity_126365_ActivityTips = {
    Text = "Aktionsregeln:\n1. Schutzherr können nach Abschluss bestimmter Aufgaben in den Schicksalsarchiven Belohnungen erhalten.\n2. Die Aufgaben sind in Gruppen unterteilt, wobei nach Beginn der Aktion täglich eine Gruppe freigeschaltet wird.\n3. Nach Freigabe der Pilgerfahrt-Archive können nach Abschluss von Aufgaben zusätzliche Belohnungen erhalten werden.\n4. Bitte beachten: Die in dieser Aktion freigeschaltete Fortgeschrittene Chronik ist nur in dieser einen Archiv-Aktion gültig."
  },
  Activity_126366_ActivityName = {
    Text = "Gedenkgabe der Reise · Sternekapitel V"
  },
  Activity_126366_ActivityPlot = {
    Text = "Eine Erinnerung archiviert, eine Reise in die Vergangenheit. Denke daran, Respekt zu zollen"
  },
  Activity_126492_ActivityName = {
    Text = "Alter Reich Mischbuch"
  },
  Activity_126492_ActivityTips = {
    Text = "<Title: Alter Reich Mischbuch>\n· Diese zeitlich begrenzte Reise umfasst 8 Pakete, von denen das erste Paket direkt kostenlos abgerufen werden kann. Die Pakete 2 bis 8 müssen nach dem Kauf von „Alter Reich Mischbuch\" abgerufen werden. \n· Nach dem Kauf von „Alter Reich Mischbuch\" kann sofort die Belohnung des 2. Pakets abgeholt werden; die weiteren Pakete müssen nach einer bestimmten Wartezeit abgerufen werden. \n· Wenn Sie „Alter Reich Mischbuch\" vor dem 26. Januar um 9:00 Uhr kaufen, erhalten Sie zusätzlich Belohnungen: Exklusives Avatar „Wahre Form im Fächer\" und „Einladung des Unstofflichen\" ×10! Nach dem 26. Januar um 9:00 Uhr sind keine zeitlich begrenzten exklusiven Belohnungen mehr verfügbar. \n· Nach dem Kauf wird die Dauer dieser zeitlich begrenzten Reise dauerhaft. Nach dem Abrufen aller Pakete wird die Veranstaltung am nächsten Tag geschlossen. \n· Der Kauf von „Alter Reich Mischbuch\" ist zeitlich begrenzt, nach Ablauf kann es nicht mehr gekauft werden. Bitte Schutzherr berücksichtigen Sie den Kauf bis zum 23. Februar um 9:00 Uhr."
  },
  Activity_126492_BannerText = {
    Text = "Spezielle Reiseaktivität zeitlich begrenzt geöffnet!"
  },
  Activity_129488_ActivityName = {
    Text = "Rasender Freude-Express"
  },
  Activity_129488_ActivityPlot = {
    Text = "Im Zug drangen unaufhörliche, ungeduldige Brüllgeräusche aus der Luxuslounge. \n “Salvador, der Wagen drei braucht Unterstützung!“ \n “Wanda, schick die Feinde, die du kontrollierst, zum Ende des Wagens, sie sind ihnen auf der Spur!“ \n “Ryker! Hör auf, flirten! Komm schnell und vertreib die Typen draußen von meinem Fenster!“ \n Während du in der luxuriösen Kabine verzweifelt bist, hast du vollkommen übersehen, dass eine kleine Gestalt heimlich in deine Tasche geschlüpft ist. \n “Hehe, so macht es wirklich Spaß.“ \n “Habe tolle Aufnahmen gemacht~ Und jetzt— ist es Zeit für die Helferin kleine N“, die Bühne zu betreten~“"
  },
  Activity_129488_ActivityTips = {
    Text = "<Title:Aktivitätsübersicht>\nWährend der Aktivität können Schutzherren durch „Sonderzugbahn„ exklusive Belohnungen erhalten. Nach dem Ende der Aktivität können die zeitlich begrenzten Belohnungen nicht mehr abgeholt werden. Bitte holt die zeitlich begrenzten Belohnungen rechtzeitig ab.\nTeilnehmer erhalten eine Level-Kompensation für ihr Team: Erweckte Körper, die unter Level 60, Fertigkeitslevel 5, Wahnsinnsomen Level 6 oder Seelenschmiede-Begabung Level 5 sind, werden auf diese Mindestwerte angehoben. Schutzherren unter Level 60 werden ebenfalls für die Dauer dieser Herausforderung auf Level 60 kompensiert.\n\n<Title:Sondereinsatzdokument>\nWährend der Aktivität ist „Sondereinsatzdokument: Der Zug zum Qisui-Festival„ kostenlos verfügbar.\nNach dem Ende der Aktivität bleibt der Fortschritt erhalten. Wenn „Der Zug zum Qisui-Festival„ während der Aktivität nicht freigeschaltet wurde, kann es später weiterhin mit 7 „Realitätsanfang„ freigeschaltet werden.\nUnabhängig davon, ob während der Aktivität oder nicht, erhält man nach Abschluss des „Der Zug zum Qisui-Festival„ den „Posse: Jahresendfeuerwerk„.\n<Title:Rasender Freude-Express>\nEin dauerhafter Herausforderungsmodus, der die Regeln des „Sternekapitel„ verwendet. Schutzherren werden in wechselnden zufälligen Begegnungen mehrere Ermittlungsbosse herausfordern!\nDie Haltegrenze für Relikte wird erweitert, sodass bis zu 36 Relikte gleichzeitig gehalten werden können.\nSchutzherren können nun gleichzeitig 3 mächtige „Resonanz„-Effekte aus verschiedenen Ermittlungseinsätzen besitzen und verstärken.\nBei jeder Verwendung des Notfall-Gnosis-Körpers werden in dieser Herausforderung 20% weniger VIP-Punkte erhalten; bitte plant eure Aktionsstrategien mit besonderer Vorsicht.\nEin vorzeitiger Ausstieg ist möglich und der Fortschritt wird beibehalten, jedoch wird der Zustand des Teams nicht synchron mit externen Entwicklungen aktualisiert. Der Fortschritt bleibt maximal bis zu 7 Tage nach der letzten Herausforderung erhalten. Wenn in diesem Zeitraum keine weiteren Herausforderungen stattfinden, gilt dies als Aufgabe der Herausforderung.\n\n<Title:VIP-Liste>\n1. Während der Aktivität werden die Einträge in der „VIP-Liste„ beibehalten und nach dem Ende der Aktivität gemäß dem Zyklus der Schulaktivität zurückgesetzt.\n2. Die „VIP-Liste„ zeichnet Schutzherren auf, die in Herausforderungen hervorragende Leistungen erbracht haben. Schutzherren, die während jeder Schulaktivität-Periode einmal herausfordern und erfolgreich „VIP-Punkte„ erhalten, werden in die „VIP-Liste„ aufgenommen.\n3. Die Platzierung in der „VIP-Liste„ basiert auf den maximal in einer einzelnen Herausforderung erzielten „VIP-Punkten„ und der minimalen Anzahl verwendeter „Züge„. Erneute Herausforderungen können zur Verbesserung der Platzierung durchgeführt werden.\n\n<Title:Aktivitätszeitraum>\n1. 9. Februar, 9:00 – 9. März, 9:00 (GMT+8), alle Aktivitätsinhalte sind zur Teilnahme geöffnet.\n2. Nach dem 9. März, 9:00 (GMT+8), wird die Aktivität in „Echos der Erinnerung„ archiviert, und Belohnungen in „Sonderzugbahn„ können nicht mehr abgeholt werden."
  },
  Activity_129488_BannerText = {
    Text = "Neues Sonderevent gestartet!"
  },
  Activity_129508_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_129509_ActivityName = {
    Text = "Glanzstück der Neujahrszeit"
  },
  Activity_129509_ActivityTips = {
    Text = "Aktionsregeln:\n1. Geheimnisträger können nach dem täglichen Login Belohnungen im “Die kostbaren Fragmente zu Jahresbeginn“ erhalten.\n2. Belohnungen werden basierend auf der kumulierten Login-Zeit freigeschaltet und täglich um 9 Uhr (GMT+8) aktualisiert."
  },
  Activity_129509_BannerText = {
    Text = "Anmeldung für Silberkerne und viele Belohnungen"
  },
  Activity_129705_ActivityName = {
    Text = "Herr der explodierenden Flammen"
  },
  Activity_129705_ActivityTips = {
    Text = "<Title:Aktivitätsregeln>\n· Während der “Herr der explodierenden Flammen“-Aktion können Schutzherren unendlich oft die festgelegte Level mit einem System-Setup-Team, das Katyusha beinhaltet, erleben.\n· Bei der Erfahrung der Aktionslevel kann der Erwecker in der Formation nicht angepasst werden.\n<Title:Aktivitätsbelohnungen>\n· Nach der erstmaligen Erfüllung der Level-Herausforderung können die Testbelohnungen im Aktionsinterface abgeholt werden."
  },
  Activity_129706_ActivityName = {
    Text = "Bischof der Güte"
  },
  Activity_129706_ActivityTips = {
    Text = "<Title:Event–Regeln>\n Während des Events „Bischof der Güte\" können Schutzherren die vom System voreingestellte Formation mit Salvador verwenden, um die vorgesehenen Level unbegrenzt oft zu spielen.\nBeim Spielen der Event–Level können die Erweckten Körper in der Formation nicht angepasst werden. \n<Title:Event–Belohnungen>\n Nach dem erstmaligen Abschluss der Level–Herausforderung können die Probebelohnungen auf der Event–Oberfläche abgeholt werden."
  },
  Activity_130174_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_130175_ActivityName = {
    Text = "Umgekehrtes Neugeboren"
  },
  Activity_130175_ActivityPlot = {
    Text = "Die Welt ist wirklich zu einsam, die Welt ist wirklich zu öde, bitte höre zu, bitte sei Zeuge. \n Das heulende Fleisch wartet in der langen Stille, wartet darauf, dass der Löwenzahn in der Wüste blüht. \n Dann wird es mit strahlender Liebe erfüllt und erneut neugeboren."
  },
  Activity_130175_ActivityStageEndContent = {
    Text = "Das Event wurde Beendet. Derzeit ist nur „Löwenzahn Garten\" verfügbar."
  },
  Activity_130175_ActivityTips = {
    Text = "<Title:Aktivitätsübersicht>\n1. Während der Veranstaltung können die Schutzherren durch die zeitlich begrenzten Spielmodi „Notizen im Dunkelraum„ und „Erreichungsbelohnungen„ die Eventwährungen „Reinweißer Schuppenstaub„, „Rote Schuppenstaub„ und „Glanzschuppenstaub„ sammeln. Diese können im „Löwenzahn Garten„ verwendet werden, um Waren zu kaufen, darunter das eventexklusive SR Schicksrad „Märchen im Schlamm„, Lumenkern, Unbefleckter Kern usw.\n2. Während der Veranstaltung wird „Multidimensionale Verbindung: vergessene Liebe Samen„ zeitlich kostenlos freigeschaltet. Durch das Erfüllen von Event-Erfolgen kann außerdem das eventexklusive Profilbild „Im Namen des Silbernen Schlüssels: Shaye„ erhalten werden!\n\n<Title:Aktivitätszeit>\n1. 30. Mai 9:00 - 24. August 9:00 (GMT+8), alle Spielmodi sind verfügbar.\n2. 24. August 9:00 - 31. August 9:00 (GMT+8), nur „Löwenzahn Garten„ und Erreichungsbelohnungen sind verfügbar.\n\n<Title:Notizen im Dunkelraum>\n1. „Notizen im Dunkelraum„ umfasst 7 Levels, die jeden Tag automatisch freigeschaltet werden.\n2. Jede Herausforderung verbraucht „Menophin„ × 120. Bei erfolgreicher Herausforderung wird die Eventwährung erhalten.\n3. Nach dem Abschluss eines Levels wird die „Reproduktion„-Funktion für dieses Level freigeschaltet. Bitte beachten: Bei Verwendung der „Reproduktion„-Funktion kann keine Synchro-Rate erhalten werden.\n4. Es können Alumni-Kampfunterstützungen verwendet werden, um die Level leichter zu meistern.\n\n<Title: Löwenzahn Garten>\n1. Der „Löwenzahn Garten„ hat drei Geschäfte, deren Öffnungszeiten wie folgt sind:\n· „Zuchtgarten„: Öffnung am 30. Mai um 9:00 Uhr.\n· „Wachstumsgarten„: Öffnung am 31. Mai um 9:00 Uhr.\n· „Blühender Garten„: Öffnung am 1. Juni um 9:00 Uhr.\n2. Jeder Tausch kostet „Reinweißer Schuppenstaub„/„Rote Schuppenstaub„/„Glanzschuppenstaub„ × 750 und erhält zufällig fünf Gegenstandsbelohnungen aus dem „Löwenzahn Garten„.\n3. Die Gegenstandsbelohnungen in jedem „Löwenzahn Garten„ sind in „Spezielle Gegenstände„ und „Normale Gegenstände„ unterteilt. Bei einem Reset wird die verbleibende Anzahl der speziellen Gegenstandsbelohnungen auf das Maximum zurückgesetzt. Die spezifischen Regeln sind:\n(1) Bei den ersten 2 Resets: Wenn „Spezielle Gegenstände„ keine verbleibende Menge mehr haben, kann der Schutzherr wählen, zurückzusetzen. Nach dem Reset wird die verbleibende Anzahl der „Speziellen Gegenstände„ und „Normalen Gegenstände„ auf das Maximum zurückgesetzt; es kann auch weiter getauscht werden. Wenn jedoch auch keine „Normalen Gegenstände„ mehr verbleiben, muss ein Reset durchgeführt werden, um weiter tauschen zu können.\n(2) Ab dem 3. Reset: Ein Reset kann erst durchgeführt werden, wenn keine „Normalen Gegenstände„ mehr verbleiben. Beim Reset wird die verbleibende Anzahl der „Normalen Gegenstände„ auf das Maximum zurückgesetzt, „Spezielle Gegenstände„ werden nicht mehr zurückgesetzt.\n\n<Title:Aktivitätsboni>\n1. Schutzherren, die über einen bestimmten Erweckten Körper oder Schicksrad verfügen (nicht erforderlich im Team), können die Belohnungen für die „Notizen im Dunkelraum„-Levelaufgaben in „Rote Schuppenstaub„, „Reinweißer Schuppenstaub„ und „Glanzschuppenstaub„ mit zusätzlichen Dropraten erhöhen. Die spezifischen Boni sind wie folgt:\n· Erweckter Körper „Shaye„: Erwachen 0/1/2/3 und mehr, Bonus 20%/30%/40%/50%.\n· SSR Schicksrad „Möge sich die Welt in Duft verwandeln„: Stapel 0/1/2/3 und mehr, Bonus 20%/30%/40%/50%.\n· SR Schicksrad „Märchen im Schlamm„: Stapel 0/1/2/3 und mehr, Bonus 20%/30%/40%/50%.\n2. Die „Aktivitätsboni„ verschiedener Erweckter Körper oder Schicksräder werden additiv berechnet.\n3. Besonders, die ersten durchgeführten Herausforderungen im Wahnsinnsmodus werden nicht von „Aktivitätsboni„ beeinflusst.\n\n<Title:Multidimensionale Verbindung>\n1. Während der Veranstaltung kann „Multidimensionale Verbindung: vergessene Liebe Samen„ kostenlos freigeschaltet werden.\n2. Nach Beendigung der Veranstaltung wird der Fortschritt der Untersuchung beibehalten. Wenn während der Veranstaltung nicht abgeschlossene Ermittlungsereignisse abgeschlossen werden, kann die gleiche Belohnung wie während der Veranstaltung erhalten werden. Wenn „Multidimensionale Verbindung: vergessene Liebe Samen„ während der Veranstaltung nicht freigeschaltet wurde, kann sie nach Ende der Veranstaltung weiterhin mit „Realitätsanfang„ × 3 freigeschaltet werden.\n3. Unabhängig davon, ob während der Veranstaltung oder nicht, nach dem Abschluss von „Multidimensionale Verbindung: vergessene Liebe Samen„ kann „Posse: Für die neue Welt„ erhalten werden."
  },
  Activity_130175_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_130176_ActivityName = {
    Text = "Erblühende Agape"
  },
  Activity_130176_ActivityTips = {
    Text = "<Title:Aktivitätsregeln>\n·Während der Aktivität „Blühende Liebe\" können Geheimnisträger unendlich oft die festgelegten Levels mit dem systemeigenen Team, das Shaye enthält, ausprobieren. \n·Während des Erlebnisses der Aktivitätslevel kann der Erwecker im Team nicht angepasst werden. \n<Title:Aktivitätsbelohnungen>\n·Nach erstmaliger Erfüllung der Level-Herausforderung können im Aktivitätsinterface die Testbelohnungen abgeholt werden."
  },
  Activity_130408_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_130408_ActivityPlot = {
    Text = "Nach dem Kauf kann „Shaye\" <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_130409_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_130409_ActivityPlot = {
    Text = "Nach dem Kauf kann „Shaye\" aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4, Übersteigerter Wutanfall freischalten>"
  },
  Activity_130921_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_130922_ActivityName = {Text = "Wirbel"},
  Activity_130922_ActivityTips = {
    Text = "<Title:Event–Regeln>\nWährend des Events „M- Muskus\" können Schutzherren die vom System voreingestellte Formation mit Mosk verwenden, um die vorgesehenen Level unbegrenzt oft zu spielen.\nBeim Spielen der Event–Level können die Erweckten Körper in der Formation nicht angepasst werden.\n<Title:Event–Belohnungen>\nNach dem erstmaligen Abschluss einer Level–Herausforderung können Probebelohnungen auf der Event–Oberfläche abgeholt werden."
  },
  Activity_130923_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_130923_ActivityPlot = {
    Text = "Nach dem Kauf kann „Mosk\" aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4, Übersteigerter Wutanfall freischalten>"
  },
  Activity_130924_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_130924_ActivityPlot = {
    Text = "Nach dem Kauf kann „Mosk\" <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_130925_ActivityName = {
    Text = "Ruf von Mosk"
  },
  Activity_130925_ActivityPlot = {
    Text = "In den Tiefen des Meeres verschlingt der Wirbel alles. \n Der Dämon unter Meskus öffnet sein riesiges Maul und lädt alle nahenden Wesen gleichmäßig ein. \n Tag für Tag dreht er sich, schreit immer wieder und ruft denjenigen, der kommen soll. \n Komm, komm, die „Wasserpflanzen\" werden dich umschlingen, die „Riffe\" werden dich begleiten, und im dunklen Meeresboden wirst du zum Tanz mit dem Unheil bestimmt sein. \n Und das Unheil wird auf deinen letzten Wunsch antworten. \n Willkommen zu Hause, der unvermeidliche Mensch, der keine Wahl hat."
  },
  Activity_130925_ActivityStageEndContent = {
    Text = "Die Aktivität ist beendet. Derzeit kann nur an der „Mosk Schatzkammer\" teilgenommen werden."
  },
  Activity_130925_ActivityTips = {
    Text = "<Title:Ereignisübersicht>\n1. Während des Ereignisses können Schutzherren die Ereigniswährungen „Seeschnecke Nr. 1“, „Seeigel Nr. 2“ und „Seeigel Nr. 3“ über das zeitlich begrenzte Gameplay „Mosk und Meer“ sowie „Erfolge“ sammeln. „Seeschnecke Nr. 1“, „Seeigel Nr. 2“ und „Seeigel Nr. 3“ können verwendet werden, um Gegenstände in „Mosk's Schatzkammer“ zu erwerben, darunter das exklusive SR-Schicksrad „Eingesperrter Wahnsinn“, Lumenkern, Unbefleckter Kern und mehr.\n2. Während des Ereignisses ist „Bewusstseinsdrift: Kein Ufer mehr“ vorübergehend kostenlos freigeschaltet. Schließe Ereigniserfolge ab, um auch den exklusiven Avatar „Im Namen des Silbernen Schlüssels: Mosk“ zu erhalten!\n\n<Title:Ereignisdauer>\n1. 9. März, 9:00 – 6. April, 9:00 (GMT+8): Alle Ereignis-Spielmodi sind verfügbar.\n2. 6. April, 9:00 – 13. April, 9:00 (GMT+8): Nur „Mosk's Schatzkammer“ und Erfolgsbelohnungen sind verfügbar.\n\n<Title:Mosk und Meer>\n1. „Mosk und Meer“ umfasst 7 Stufen, wobei jeden Tag automatisch 1 Stufe freigeschaltet wird.\n2. Jede Herausforderung verbraucht 120 Menophin. Der erfolgreiche Abschluss einer Herausforderung belohnt mit Ereigniswährungen.\n3. Nach dem Meistern einer Stufe wird die Funktion „Reproduktion“ für diese Stufe freigeschaltet. Bitte beachten: Bei der Verwendung der Funktion „Reproduktion“ kann keine Synchro-Rate erhalten werden.\n4. Du kannst Alumni-Unterstützung nutzen, um Stufen einfacher zu meistern.\n\n<Title: Mosk's Schatzkammer>\n1. „Mosk's Schatzkammer“ umfasst drei Läden mit folgenden Öffnungszeiten:\n„Schatzkiste Nummer 1“: Öffnet am 9. März um 9:00 Uhr.\n„Schatzkiste Nummer zwei“: Öffnet am 10. März um 9:00 Uhr.\n„Schatzkiste Nummer drei“: Öffnet am 11. März um 9:00 Uhr.\n2. Jeder Tausch verbraucht 750 „Seeschnecke Nr. 1“/„Seeigel Nr. 2“/„Seeigel Nr. 3“, um zufällig fünf Gegenstandsbelohnungen aus „Mosk's Schatzkammer“ zu erhalten.\n3. Die Gegenstandsbelohnungen in jeder „Mosk's Schatzkammer“ sind in zwei Arten unterteilt: „Spezielle Gegenstände“ und „Normale Gegenstände“. Während eines Zurücksetzens kann die verbleibende Menge an Belohnungen für Spezielle Gegenstände auf das Limit zurückgesetzt werden. Die genauen Regeln lauten wie folgt:\n(1) Die ersten 2 Zurücksetzungen: Wenn für „Spezielle Gegenstände“ keine Menge mehr übrig ist, können Schutzherren wählen, ein Zurücksetzen durchzuführen, wodurch die verbleibenden Mengen sowohl von „Spezielle Gegenstände“ als auch von „Normale Gegenstände“ auf das Limit zurückgesetzt werden; oder sie können entscheiden, den Tausch fortzusetzen. Wenn auch für „Normale Gegenstände“ keine Menge mehr übrig ist, muss ein Zurücksetzen durchgeführt werden, um weiterzutauschen.\n(2) Ab dem 3. Zurücksetzen: Ein Zurücksetzen kann nur durchgeführt werden, wenn für „Normale Gegenstände“ keine Menge mehr übrig ist. Das Zurücksetzen stellt die verbleibende Menge an „Normale Gegenstände“ wieder auf das Limit zurück, während „Spezielle Gegenstände“ nicht mehr zurückgesetzt werden.\n\n<Title:Ereignisbonus>\n1. Schutzherren, die bestimmte Erwecker oder Schicksräder besitzen (müssen nicht aufgestellt sein), können zusätzliche Beuteboni für „Seeschnecke Nr. 1“, „Seeigel Nr. 2“ und „Seeigel Nr. 3“ bei den Stufenmissionsbelohnungen von „Mosk's Schatzkammer“ erhalten. Die genauen Boni lauten wie folgt:\nErwecker „Mosk“: Erwachen 0/1/2/3 oder höher, Bonus 20%/30%/40%/50%.\nSSR-Schicksrad „Fernes Eden“: Stapelposition 0/1/2/3 oder höher, Bonus 20%/30%/40%/50%.\nSR-Schicksrad „Eingesperrter Wahnsinn“: Stapelposition 0/1/2/3 oder höher, Bonus 20%/30%/40%/50%.\n2. Der „Ereignisbonus“ von verschiedenen Erweckern oder Schicksrädern wird stapelnd berechnet.\n3. Insbesondere die Belohnungen für den Erstabschluss von Herausforderungen im Wahnsinnsmodus sind vom „Ereignisbonus“ nicht betroffen.\n\n<Title:Bewusstseinsdrift>\n1. Während des Ereignisses kann „Bewusstseinsdrift: Kein Ufer mehr“ kostenlos freigeschaltet werden.\n2. Nach dem Ende des Ereignisses bleibt der Ermittlungsfortschritt von „Bewusstseinsdrift: Kein Ufer mehr“ erhalten. Das Abschließen von Ermittlungsereignissen, die während des Ereignisses nicht beendet wurden, gewährt weiterhin dieselben Ermittlungsbelohnungen wie während des Ereignisses. Wenn „Bewusstseinsdrift: Kein Ufer mehr“ während des Ereignisses nicht freigeschaltet wurde, kann es nach dem Ende des Ereignisses weiterhin durch den Verbrauch von „Realitätsanfang“ *3 freigeschaltet werden.\n3. Unabhängig davon, ob es während des Ereigniszeitraums geschieht, belohnt das Meistern von „Bewusstseinsdrift: Kein Ufer mehr“ mit „Posse: Unschuld des Ertrunkenen“."
  },
  Activity_130925_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_131090_ActivityName = {
    Text = "Brennendes Festmahl·Replik"
  },
  Activity_131090_ActivityPlot = {
    Text = "Isalaou, die Stadt im See, soll der Geburtsort von Wanda sein. \nDiesmal wirst du durch die Tür der Träume schreiten und dort die alte Türme voller Glockenzungen erreichen"
  },
  Activity_131090_ActivityStageEndContent = {
    Text = "Aktivität ist beendet, derzeit nur Teilnahme an „wandas Schatztruhe\" möglich"
  },
  Activity_131090_ActivityTips = {
    Text = "<Title:Ereignisübersicht>\n1. Während des Ereignisses können Schutzherren die Ereigniswährungen „Ursprüngliches Schienbein\", „Kreisblättriger Ammonit\" und „Spiralruine\" über das zeitlich begrenzte Gameplay „Brennendes Festmahl\" und „Erfolgsbelohnungen\" sammeln. Ereigniswährungen können verwendet werden, um Gegenstände in „Wandas Wunderkiste\" zu kaufen, darunter das exklusive SR-Schicksrad „Der Blick von Isarau\", Lumenkern, Unbefleckter Kern und mehr.\n2. Während des Ereignisses ist „Bewusstseinsdrift: Brennendes Festmahl\" vorübergehend kostenlos freigeschaltet. Schließe Ereigniserfolge ab, um auch den exklusiven Avatar „Im Namen des Silbernen Schlüssels: Wanda\" zu erhalten!\n\n<Title:Ereignisdauer>\n1. 23. März, 9:00 Uhr – 20. April, 9:00 Uhr (GMT+8): Alle Gameplay-Inhalte des Ereignisses sind verfügbar.\n2. 20. April, 9:00 Uhr – 27. April, 9:00 Uhr (GMT+8): Nur „Wandas Wunderkiste\" und Erfolgsbelohnungen sind verfügbar.\n\n<Title:Stadt im See>\n1. „Stadt im See\" umfasst 7 Stufen, wobei jeden Tag automatisch 1 Stufe freigeschaltet wird.\n2. Jede Herausforderung verbraucht 120 Menophin. Ein erfolgreicher Abschluss einer Herausforderung belohnt mit Ereigniswährungen.\n3. Nach dem Abschließen einer Stufe wird die Funktion „Reproduktion\" für diese Stufe freigeschaltet. Bitte beachten: Bei Nutzung der Funktion „Reproduktion\" kann keine Synchro-Rate erhalten werden.\n4. Du kannst Alumni-Unterstützung und „Resonanz: Geheime Befehle\" nutzen, um Stufen einfacher abzuschließen.\n\n<Title:Schatzbonus>\n1. Schutzherren, die bestimmte Erwecker oder Schicksräder besitzen (müssen nicht eingesetzt werden), können zusätzliche Beuteboni für Ereigniswährungen bei Stufenmissionsbelohnungen in „Stadt im See\" erhalten. Die genauen Boni lauten wie folgt:\nErwecker „Wanda\": Erwachen 0/1/2/3 oder höher, Bonus 20 %/30 %/40 %/50 %.\nSSR-Schicksrad „Edikt der Königin\": Stapelposition 0/1/2/3 oder höher, Bonus 20 %/30 %/40 %/50 %.\nSR-Schicksrad „Der Blick von Isarau\": Stapelposition 0/1/2/3 oder höher, Bonus 20 %/30 %/40 %/50 %.\n2. Der „Schatzbonus\" von verschiedenen Erweckern oder Schicksrädern wird kumulativ berechnet.\n3. Insbesondere werden die Belohnungen für den erstmaligen Abschluss im Wahnsinnsmodus nicht vom „Schatzbonus\" beeinflusst.\n\n<Title:Resonanz: Geheime Befehle>\n1. Schutzherren können „Lust am Vergnügen\" durch das Abschließen von Ereigniserfolgen erhalten.\n2. Das Verbrauchen von „Lust am Vergnügen\" zur Aktivierung von „Resonanz: Geheime Befehle\" kann Schutzherren in „Stadt im See\" stärker machen, was Herausforderungen erleichtert; es kann Schutzherren beim Abschließen von Stufen auch zusätzliche Ereigniswährungen gewähren.\n\n<Title:Bewusstseinsdrift>\n1. Während des Ereignisses kann „Brennendes Festmahl\" kostenlos freigeschaltet werden.\n2. Nach dem Ende des Ereignisses bleibt der Ermittlungsfortschritt von „Brennendes Festmahl\" erhalten. Das Abschließen von Ermittlungsereignissen, die während des Ereignisses nicht beendet wurden, bringt weiterhin dieselben Ermittlungsbelohnungen wie während des Ereignisses ein. Wenn „Brennendes Festmahl\" während des Ereignisses nicht freigeschaltet wurde, kann es nach dem Ende des Ereignisses weiterhin durch Verbrauch von „Realitätsanfang\" *3 freigeschaltet werden.\n3. Unabhängig davon, ob es während des Ereigniszeitraums geschieht, belohnt das Abschließen von „Brennendes Festmahl\" mit „Posse: Festmahl des Verfalls\".\n\n<Title:Kompensation für Wiederholung>\n1. Schutzherren, die zuvor „Bewusstseinsdrift: Brennendes Festmahl\" freigeschaltet haben, erhalten eine Entschädigung von „Ursprüngliches Schienbein\" *300, wenn sie es während dieses Wiederholungsereignisses erneut freischalten.\n2. Bei Schutzherren, die zuvor den exklusiven Avatar „Im Namen des Silbernen Schlüssels: Wanda\" erhalten haben, wird dieser bei erneutem Erhalt automatisch in 1 „Einladung des Unstofflichen\" umgewandelt.\n3. Bei Schutzherren, die zuvor das Resonanz-Aktivierungsmaterial „Lust am Vergnügen\" erhalten haben, wird jedes zusätzliche „Lust am Vergnügen\" automatisch in „Rosenskript\" *5000 umgewandelt."
  },
  Activity_131090_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_131091_ActivityName = {
    Text = "Brennende Gruppenfest"
  },
  Activity_131370_ActivityName = {
    Text = "Glücklicher Gewinner"
  },
  Activity_131370_ActivityTips = {
    Text = "<Title:Eventübersicht>\n1. Nach Abschluss der vorgegebenen Archiv-Aufgaben können Schutzherren Belohnungen unter „Glücklicher Gewinner\" einfordern.\n2. „Glücklicher Gewinner\" endet am 6. April um 9:00 Uhr.\n3. Schalte die „Fortgeschrittene Chronik\" frei, um nach Abschluss der Aufgaben zusätzliche Belohnungen zu erhalten.\n4. Bitte beachte: Die in diesem Event freigeschaltete „Fortgeschrittene Chronik\" gilt nur für dieses Event. Schutzherren, bitte geht verantwortungsvoll mit euren Ressourcen um."
  },
  Activity_131370_BannerText = {
    Text = "Spezielle Reiseaktivität zeitlich begrenzt geöffnet!"
  },
  Activity_131849_ActivityName = {
    Text = "ewige Erinnerung"
  },
  Activity_131849_ActivityTips = {
    Text = "<Title:ewige Erinnerung>\n\nDieses Zeitlich begrenzte Reise enthält 8 Geschenkpakete. Das erste Geschenkpaket kann direkt kostenlos abgeholt werden, während für die Geschenkpakete 2–8 der Kauf von „ewige Erinnerung\" erforderlich ist, bevor sie abgeholt werden können.\n\nNach dem Kauf von „ewige Erinnerung\" können die Belohnungen des 2. Geschenkpakets sofort abgeholt werden; für nachfolgende Geschenkpakete muss eine bestimmte Zeit abgewartet werden, bevor sie abgeholt werden können.\n\nWer „ewige Erinnerung\" vor 9:00 Uhr am 30. Mai kauft, erhält zusätzliche Belohnungen: exklusiver Avatar „Guten Appetit\" und „Einladung des Unstofflichen\" ×10! Nach 9:00 Uhr am 30. Mai werden die zeitlich begrenzten exklusiven Belohnungen nicht mehr gewährt.\n\nBitte beachten: „ewige Erinnerung\" ist bis zum 29. Juni, 9:00 Uhr, zum Kauf verfügbar."
  },
  Activity_131849_BannerText = {
    Text = "Spezielle Reiseaktivität zeitlich begrenzt geöffnet!"
  },
  Activity_132331_ActivityName = {
    Text = "Dame in Rot"
  },
  Activity_132331_ActivityTips = {
    Text = "<Title:Event–Regeln>\nWährend des Events „Dame in Rot\" können Schutzherren die vom System voreingestellte Formation mit „Sorel\" verwenden, um die vorgesehenen Level unbegrenzt oft zu spielen.\nBeim Spielen der Event–Level können die Erweckten Körper in der Formation nicht angepasst werden.\n<Title:Event–Belohnungen>\nNach dem erstmaligen Abschluss einer Level–Herausforderung können die Probebelohnungen auf der Event–Oberfläche abgeholt werden."
  },
  Activity_132332_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_132333_ActivityName = {
    Text = "Göttlicher König erwacht"
  },
  Activity_132333_ActivityPlot = {
    Text = "Durch endlose, gierige Gebete erwacht Er für einen kurzen Moment aus seinem langen Schlaf und wirft der langweiligen Welt einen flüchtigen Blick auf die Wahrheit zu. \n In einem ewigen Leben ist dieser Blick so kurz."
  },
  Activity_132333_ActivityStageEndContent = {
    Text = "Das Event ist beendet. Derzeit ist nur „Wahrnehmungsabgrund\" verfügbar."
  },
  Activity_132333_ActivityTips = {
    Text = "<Title:Ereignisübersicht>\n1. Während des Ereignisses können Schutzherren die Ereigniswährungen „müde Gedanken\", „Traurige Gedanken\" und „Fröhliche Gedanken\" über das zeitlich begrenzte Gameplay „Tiefseeblick\" und „Erfolgsbelohnungen\" sammeln. Ereigniswährungen können verwendet werden, um Gegenstände in „Wahrnehmungsabgrund\" zu kaufen, darunter das ereignisbegrenzte SR-Schicksrad „Thron aus Blauem Stein\", Lumenkern, Unbefleckter Kern, Weisheitsstein Splitter, Mimetische Kristall und mehr.\n2. Während des Ereignisses kannst du durch das Abschließen von Ereigniserfolgen auch den ereignisbegrenzten Avatar „Im Namen des Silbernen Schlüssels: Tulu\", das ereignisbegrenzte SR-Schicksrad „Thron aus Blauem Stein\", Silberkern und eine große Menge an Ereigniswährungen erhalten!\n\n<Title:Ereignisdauer>\n1. 6. April, 9:00 Uhr – 4. Mai, 9:00 Uhr (GMT+8): Alle Gameplay-Inhalte des Ereignisses sind verfügbar.\n2. 4. Mai, 9:00 Uhr – 11. Mai, 9:00 Uhr (GMT+8): Nur „Wahrnehmungsabgrund\" und Erfolgsbelohnungen sind verfügbar.\n\n<Title:Tiefseeblick>\n1. „Tiefseeblick\" umfasst 5 Stufen, wobei alle 2 Tage automatisch 1 Stufe freigeschaltet wird.\n2. Jeder Herausforderungsversuch verbraucht Menophin × 120. Ein erfolgreicher Abschluss einer Herausforderung bringt Ereigniswährungen ein.\n3. Nach dem Abschließen einer Stufe wird die Funktion „Reproduktion\" für diese Stufe freigeschaltet. Bitte beachten: Bei Nutzung der Funktion „Reproduktion\" kann keine Synchro-Rate verdient werden.\n4. Du kannst Alumni-Unterstützung nutzen, um Stufen einfacher abzuschließen.\n\n<Title:Betrachtungsbonus>\n1. Wenn ein Schutzherr bestimmte Erwecker oder Schicksräder besitzt (müssen nicht eingesetzt werden), können die Beutedropps der Ereigniswährung bei Stufenmissionsbelohnungen in „Tiefseeblick\" zusätzliche Boni erhalten. Die genauen Boni lauten wie folgt:\n: Erwecker „Tulu\": Erwachen 0/1/2/3 oder höher, Bonus 20 %/30 %/40 %/50 %.\n: SSR-Schicksrad „Hymne des Herrschers\": Stapelposition 0/1/2/3 oder höher, Bonus 20 %/30 %/40 %/50 %.\n: SR-Schicksrad „Thron aus Blauem Stein\": Stapelposition 0/1/2/3 oder höher, Bonus 20 %/30 %/40 %/50 %.\n2. Der „Betrachtungsbonus\" von verschiedenen Erweckern oder Schicksrädern wird kumulativ berechnet.\n3. Insbesondere werden die Belohnungen für den erstmaligen Abschluss im Wahnsinnsmodus nicht vom „Betrachtungsbonus\" beeinflusst.\n\n<Title:Wahrnehmungsabgrund>\n1. „Wahrnehmungsabgrund\" ist nur vom 6. April, 9:00 Uhr – 11. Mai, 9:00 Uhr (GMT+8) verfügbar.\n2. Nach dem 11. Mai, 9:00 Uhr (GMT+8) werden alle verbleibenden, nicht eingelösten „müde Gedanken\", „Traurige Gedanken\" und „Fröhliche Gedanken\" zu einem Kurs von Rosenskript × 40 pro Währung umgewandelt und per Post verschickt. Bitte denke daran, dein Postfach zu überprüfen.\n\n<Title:Bewusstseinsdrift>\n1. Während des Ereignisses kann „Bewusstseinsdrift: Kronungstag\" kostenlos freigeschaltet werden.\n2. Nach dem Ende des Ereignisses bleibt der Ermittlungsfortschritt von „Bewusstseinsdrift: Kronungstag\" erhalten. Das Abschließen von Ermittlungsereignissen, die während des Ereignisses nicht beendet wurden, gewährt weiterhin dieselben Ermittlungsbelohnungen wie während des Ereignisses. Wenn „Bewusstseinsdrift: Kronungstag\" während des Ereignisses nicht freigeschaltet wurde, kann es nach dem Ende des Ereignisses weiterhin durch Verbrauch von Realitätsanfang × 3 freigeschaltet werden.\n3. Unabhängig davon, ob es während des Ereigniszeitraums geschieht, belohnt das Abschließen von „Bewusstseinsdrift: Kronungstag\" dich mit „Posse: Segen der Sterne\".\n\n<Title:Kompensation für Wiederholung>\n1. Schutzherren, die zuvor „Bewusstseinsdrift: Kronungstag\" freigeschaltet haben, erhalten müde Gedanken × 300 als Entschädigung, wenn sie es während dieses Wiederholungsereignisses erneut freischalten.\n2. Bei Schutzherren, die zuvor den ereignisbegrenzten Avatar „Im Namen des Silbernen Schlüssels: Tulu\" erhalten haben, wird dieser bei erneutem Erhalt automatisch in Einladung des Unstofflichen × 1 umgewandelt."
  },
  Activity_132333_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_132334_ActivityName = {
    Text = "Schlafender Herrscher"
  },
  Activity_132334_ActivityTips = {
    Text = "<Title:Event–Regeln>\nWährend des Events „Schlafender Herrscher\" können Schutzherren die vom System voreingestellte Formation mit „Tulu\" verwenden, um die vorgesehenen Level unbegrenzt oft zu spielen.\nBeim Spielen der Probe–Level können die Erweckten Körper in der Formation nicht angepasst werden.\n<Title:Event–Belohnungen>\nNach dem erstmaligen Abschluss der Level–Herausforderung können Probebelohnungen auf der Event–Oberfläche abgeholt werden."
  },
  Activity_132688_ActivityName = {
    Text = "Komm.-Verschiebung"
  },
  Activity_132688_ActivityTips = {
    Text = "<Title:Aktivitätsübersicht>\n 1, Nach Abschluss der vorgegebenen Aktivitätsaufgaben können Hüter „Lumenkern \", das auf die Aktivität limitierte Profilbild „Winkle·Großes Terminal\", „Erica·Tragbares Terminal \" sowie „Sammlung von Briefmarken: Schutzherr\" abholen. Außerdem warten weitere limitierte Aktivitätsbelohnungen wie das neue 1-Stern-Phantomgewand „Nautila·Gewinde Echo \" und „Helot·Moment der Befreiung\"! \n 2, Diese Aktivität ist dauerhaft geöffnet. Nachdem alle Aufgaben der Aktivität abgeschlossen und alle Belohnungen abgeholt wurden, endet die Aktivität am nächsten Tag nach 9:00(GMT+8) und wird nicht mehr angezeigt.\n 3, Falls die Aufgaben „Mit PC-Gerät einloggen \" oder „Mit Mobilgerät einloggen\" zuvor bereits in der Anmeldebelohnungsfunktion abgeschlossen wurden, werden sie hier nicht erneut als abgeschlossen gewertet."
  },
  Activity_132908_ActivityName = {
    Text = "Temporärer Text"
  },
  Activity_132908_ActivityTips = {
    Text = "Aktivitätsregeln:\n1. Nachdem der Hüter der Geheimnisse die vorgegebenen Chronik-Aufgaben abgeschlossen hat, können Belohnungen in „Temporärer Text\" abgeholt werden.\n2. Nach dem Freischalten der „Premium-Chronik\" können nach Abschluss der Aufgaben zusätzliche Belohnungen abgeholt werden.\n3. Der Kauf der „Premium-Chronik\" ist zeitlich begrenzt und nach Ablauf nicht mehr möglich. Bitte tätige den Kauf nach eigenem Ermessen vor dem 20. Mai um 9:00 Uhr, Hüter der Geheimnisse.\n6. Bitte beachte: Die in dieser Aktivität freigeschaltete „Premium-Chronik\" gilt nur für diese Aktivität. Bitte konsumiere verantwortungsbewusst, Hüter der Geheimnisse."
  },
  Activity_132908_BannerText = {
    Text = "Spezielle Reiseaktivität zeitlich begrenzt geöffnet!"
  },
  Activity_132934_ActivityName = {
    Text = "Hakenkuss Bestattung"
  },
  Activity_132934_ActivityTips = {
    Text = "<Title:Einführung>\n·Während der Veranstaltung können die Schutzherren nach Abschluss der festgelegten Ziele die entsprechenden Belohnungen in der „Hakenkuss Bestattung\" erhalten."
  },
  Activity_132934_BannerText = {
    Text = "Kostenlos Phantasma-Robe erhalten!"
  },
  Activity_133271_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_133272_ActivityName = {
    Text = "Die große Eroberung·Klone"
  },
  Activity_133272_ActivityPlot = {
    Text = "Eine großartige Ära mag letztendlich vergehen, doch der Wille der tapferen Krieger wird niemals sterben. \nGrabsteine können sie nicht begraben, Ketten können sie nicht bezwingen. \nWenn eine neue Reise beginnt und köstliches gegrilltes Fleisch am Ende des Eroberungsweges winkt, stürmen die Krieger vorwärts und nehmen die ehrenvollen Beutegaben an sich. \nLasst uns für diesen unsterblichen Mut, für dieses heilige Imperium singen! \nRom! Rom!"
  },
  Activity_133272_ActivityStageEndContent = {
    Text = "Die Aktivität ist beendet. An derzeit kann man nur noch an “Geschenk darbringen“ teilnehmen."
  },
  Activity_133272_ActivityTips = {
    Text = "<Title:Einführung der Aktivität>\n1. Während der Veranstaltung können die Schutzherren durch die zeitlich begrenzte Aktivität „Heilige Jagd\" die Währung „Lecker Leonisches Barbecue\" sammeln. „Lecker Leonisches Barbecue\" kann im „Tribut darbieten\" Shop verwendet werden, um Artikel wie Lumenkern und Unbefleckter Kern zu kaufen. \n2. Während der Veranstaltung ist „Abweichende Traumwelt: Küchen erobern\" zeitlich kostenlos freigeschaltet. \n\n<Title:Aktivitätszeit>\n1. 4. Mai 9:00 - 18. Mai 9:00 (GMT+8), alle Aktivitätsmodi sind verfügbar. \n2. 18. Mai 9:00 - 25. Mai 9:00 (GMT+8), nur „Tribut darbieten\" und Erreichungsbelohnungen sind verfügbar. \n\n<Title:Heilige Jagd>\n1. „Heilige Jagd\" besteht aus 5 Levels, die alle 2 Tage automatisch freigeschaltet werden. \n2. Jede Herausforderung verbraucht „Menophin\" × 120. Bei erfolgreichem Abschluss der Herausforderung erhält man die Aktivitätswährung. \n3. Nach dem Abschluss eines Levels wird die „Reproduktion\"-Funktion für dieses Level freigeschaltet. Bitte beachten Sie: Bei Verwendung der „Reproduktion\"-Funktion kann keine Synchro-Rate erzielt werden. \n4. Es können Alumni-Vereinsunterstützungen genutzt werden, um dir das Bestehen der Levels zu erleichtern. \n\n<Title:Tribut darbieten>\nIm „Tribut darbieten\" Shop kann die Aktivitätswährung „Lecker Leonisches Barbecue\" verwendet werden, um Artikel direkt zu kaufen. \n\n<Title:Abweichende Traumwelt>\n1. Während der Veranstaltung kann „Abweichende Traumwelt: Küchen erobern\" kostenlos freigeschaltet werden. \n2. Nach Ende der Veranstaltung bleibt der Fortschritt der Ermittlung in „Abweichende Traumwelt: Küchen erobern\" erhalten. Auch nach Abschluss der während der Veranstaltung nicht abgeschlossenen Ermittlungsereignisse kann die gleiche Belohnung wie während der Veranstaltung erhalten werden. Wenn „Abweichende Traumwelt: Küchen erobern\" während der Veranstaltung nicht freigeschaltet wurde, kann es nach Ende der Veranstaltung weiterhin für „Realitätsanfang\" × 7 freigeschaltet werden. \n3. Unabhängig davon, ob während der Veranstaltung oder nicht, kann nach dem Abschluss von „Abweichende Traumwelt: Küchen erobern\" die „Posse: Jägerentschlossenheit\" erhalten werden."
  },
  Activity_133272_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_133301_ActivityName = {
    Text = "L'Heure du Thé"
  },
  Activity_133301_ActivityTips = {
    Text = "<Title:Aktionsregeln>\n1. Geheimnisträger können nach Abschluss bestimmter Aufgaben in der „Ahorn-Tee-Rhythmus\" Belohnungen erhalten.\n2. „Ahorn-Tee-Rhythmus\" endet am 18. Mai um 9:00 Uhr.\n3. Nach Freischaltung der „Fortgeschrittenen Chronik\" können zusätzliche Belohnungen nach Abschluss der Aufgaben erhalten werden.\n4. Bitte beachten: Die in dieser Aktion freigeschaltete „Fortgeschrittene Chronik\" ist nur während dieser Aktion gültig. Bitte Schutzherren umsichtige und rationale Ausgaben."
  },
  Activity_133301_BannerText = {
    Text = "Spezielle Reiseaktivität zeitlich begrenzt geöffnet!"
  },
  Activity_134393_ActivityName = {
    Text = "Ex Stellaris"
  },
  Activity_134393_ActivityPlot = {
    Text = "Logge dich täglich ein, um das limitierte Gedenk-SSR-Schicksrad „Ex Stellaris\" zu erhalten, insgesamt bis zu 16 Mal!"
  },
  Activity_134393_ActivityTips = {
    Text = "<Title:Eventregeln>\n·Während des Events können Hüter sich täglich einloggen, um das limitierte Gedenk-SSR-Schicksrad „Zu den Sternen \" in „Flug in die Sternenstraße\" zu erhalten, insgesamt 16 Mal.\n·Belohnungen werden nacheinander basierend auf den kumulierten Logins des Hüters freigeschaltet. Tägliche Login-Belohnungen werden um 9:00 Uhr(GMT+8) aktualisiert."
  },
  Activity_134393_BannerText = {
    Text = "Kostenloses limitiertes SSR–Schicksrad"
  },
  Activity_138582_ActivityName = {Text = "Sakura-Tee"},
  Activity_138582_ActivityTips = {
    Text = "<Title:Aktionsregeln>\n1. Geheimnisträger können nach Abschluss bestimmter Aufgaben Belohnungen im „Sakura-Tee\" erhalten. \n2. „Sakura-Tee\" endet am 15. Juni um 09:00 Uhr. \n3. Nach Freischaltung der „Fortgeschrittenen Chronik\" können zusätzliche Belohnungen nach Abschluss der Aufgaben erhalten werden. \n4. Bitte beachten: Die in dieser Aktion freigeschaltete „Fortgeschrittene Chronik\" ist nur während dieser Aktion gültig. Bitte Schutzherren umsichtige und rationale Ausgaben."
  },
  Activity_138582_BannerText = {
    Text = "Spezielle Reiseaktivität zeitlich begrenzt geöffnet!"
  },
  Activity_139116_ActivityName = {
    Text = "Verträumtes Rendezvous"
  },
  Activity_139116_ActivityTips = {
    Text = "<Title:Eventregeln>\n·Hüter können Belohnungen aus dem „Verträumtes Rendezvous \" erhalten, nachdem sie bestimmte Aufgaben abgeschlossen haben.\n·Nach dem Freischalten der „Fortgeschrittene Chronik\" können zusätzliche Belohnungen nach Abschluss von Aufgaben beansprucht werden.\n·Es gibt diesmal ein Zeitlimit für den Kauf der „Fortgeschrittene Chronik \". Nach Ablauf der Frist kann sie nicht mehr gekauft werden. Bitte kaufe sie nach eigenem Ermessen vor dem 29. Juni, 9:00 Uhr(GMT+8).\n·Bitte beachte: Die während dieses Events freigeschaltete „Fortgeschrittene Chronik\" gilt nur für dieses Event. Hütern wird empfohlen, ihre Ausgaben mit Bedacht zu tätigen."
  },
  Activity_139116_BannerText = {
    Text = "Fordere einen brandneuen limitierten Erweckten Körper kostenlos an!"
  },
  Activity_139117_ActivityName = {
    Text = "Traumhafte Opfergabe"
  },
  Activity_139117_ActivityTips = {
    Text = "<Title:Einführung>\n·Während des Events können Schutzherren nach Abschluss bestimmter Ziele entsprechende Belohnungen unter „Traumhafte Opfergabe\" erhalten."
  },
  Activity_139117_BannerText = {
    Text = "Fordere kostenlose Sternenrestträume an!"
  },
  Activity_139591_ActivityName = {
    Text = "Miauzi Verpflichtet!"
  },
  Activity_139591_ActivityPlot = {
    Text = "„Dringende Mitteilung: Alle Lehrkräfte und Studierenden, bitte unterbrechen Sie sofort Ihre aktuellen Tätigkeiten und helfen Sie bei der Einfangung der entlaufenen Versuchsobjekte.„\n„Wiederholung: Alle Lehrkräfte und Studierenden, bitte unterbrechen Sie sofort Ihre aktuellen Tätigkeiten und helfen Sie bei der Einfangung der entlaufenen—Verdammt! Die Katzen sind reingekommen!„\n\nAls du die panische Stimme über die Lautsprecher hörtest, war der gesamte Campus bereits in schwarzes Fell gehüllt, und alle versuchten hektisch, diese kleinen Unruhestifter einzufangen, die aus dem Labor entkommen waren.\nAls wollten sie sich für das Jahreswechsel Fest rächen, näherten sich diese schwarzen Katzen langsam und methodisch deinem Wohnheim.\n\nAber andererseits... angesichts der großen Menge an Rosenskript und Silberkern, die sie bei sich tragen, ist es schwer zu sagen, ob sie zur Rache hier sind oder um einen Gefallen zu erwidern.\nPass aber auf, dass du nicht zu viele von ihnen einfängst."
  },
  Activity_139591_ActivityStageEndContent = {
    Text = "Event beendet"
  },
  Activity_139591_ActivityTips = {
    Text = "<Title: Miauzi Verpflichtet!>\nMiauzi Verpflichtet! bietet 7 einzigartige, nicht wiederholbare Stufen, die direkt herausgefordert werden müssen. Jeden Tag wird eine neue Stufe freigeschaltet.\nDas Besiegen der entsprechenden „Dimensionalen Schwarzen Katze„ in jeder Herausforderung trägt zum Eventfortschritt bei. Belohnungen können über das „Katze-Fangprotokoll„ beansprucht werden.\nJede „Dimensionale Schwarze Katze„ hat zahlreiche Duplikate – Herausforderungen können während des gesamten Events unbegrenzt oft versucht werden und unterstützen den automatischen Kampf.\nJede Stufe bietet verschiedene Relikte, die mächtige Boni gewähren.\nAlle Stufen erfordern einen Kampfunterstützungs-Hüter. Während des gesamten Events kann jeder gegenseitig gefolgte Hüter dir nur einmal Kampfunterstützung leisten.\n\n\n<Title: Level-Kompensation>\nMiauzi Verpflichtet! enthält ein Level-Kompensationssystem, damit alle Hüter Seite an Seite kämpfen können!\nDie Kompensationsregeln lauten wie folgt:\nErweckte Körper in deinem Team unter Level 60 werden für die Dauer der Herausforderung auf Level 60 kompensiert.\nErweckte Körper in deinem Team mit Fähigkeitsstufen unter 5 werden für die Dauer der Herausforderung auf Fähigkeitsstufe 5 kompensiert.\nErweckte Körper in deinem Team mit Wahnsinnsomen unter Level 6 werden für die Dauer der Herausforderung auf Level 6 kompensiert.\nErweckte Körper in deinem Team mit Seelenschmiede-Begabung unter Level 5 werden für die Dauer der Herausforderung auf Level 5 kompensiert.\nHüter unter Level 60 werden für die Dauer der Herausforderung auf Level 60 kompensiert.\n\n<Title:Schwarze-Katze-Fangprotokoll>\nWährend des Events sammelt das Besiegen der entsprechenden „Dimensionalen Schwarzen Katze„ Aufgabenfortschritt, sodass Hüter Belohnungen über das „Katze-Fangprotokoll„ beanspruchen können. Das Protokoll ist in zwei Bereiche unterteilt: „Persönliches Fangprotokoll„ und „Campus-Fangprotokoll„. Das „Persönliche Fangprotokoll„ verfolgt den individuellen Fortschritt jedes Hüters. Das „Campus-Fangprotokoll„ verfolgt den kombinierten Fortschritt aller Hüter campusweit.\n\n<Title:Fang-Ranglisten>\nWährend des Events können Hüter die „Hüter-Rangliste„ und die „Unterstützungs-Rangliste„ unter „Fang-Ranglisten„ einsehen.\n\n<Title:Eventdauer>\nHüter können die Eventseite aufrufen und an der Herausforderung teilnehmen bis zum 15. Juni, 9:00 Uhr (GMT+8). Nach diesem Zeitpunkt werden keine neuen Hüter mehr zugelassen. Hüter, die bereits beigetreten sind, können weiterhin teilnehmen, sofern das Event noch nicht beendet ist.\nWenn die „Gesamtanzahl Fänge„ vor dem 15. Juni, 9:00 Uhr (GMT+8) erreicht wird, endet das Event am 29. Juni um 9:00 Uhr (GMT+8). Wenn die „Gesamtanzahl Fänge„ bis zu diesem Zeitpunkt nicht erreicht wird, endet das Event 14 Tage nachdem die „Gesamtanzahl Fänge„ erreicht wurde."
  },
  Activity_139591_BannerText = {
    Text = "Zeitlich begrenztes Sonderereignis!"
  },
  Activity_139672_ActivityName = {
    Text = "Keine Süßigkeiten, kein Spaß!·Klone"
  },
  Activity_139672_ActivityTips = {
    Text = "<Title:Einführung>\nUnheimlicher Kerzenschein, ein ausgelassenes Nachtbankett – die kleine Hexe auf Süßigkeitenjagd hat ihren großen Auftritt, umringt von Geistern!\n„Hände hoch! Ich will all eure Toffees, Schokolade, Milchbonbons, Fruchtgummis ... Ach, gebt einfach jedes einzelne Bonbon her!“\n„Du sagst, Zuckerwatte lässt sich zu schlecht einpacken? Pah, gib sie einfach her! Ich esse sie gleich.“\n\n<Title:Eventregeln>\n1. Nehmt während des Events mit „Seltsame Kürbissüßigkeit“ an der Skin-Lotterie teil, um Murphys 4-Sterne-Outfit „Süßigkeitenraub“ zu erhalten!\n2. Die erste Ziehung ist kostenlos! Jeder Kauf von „Seltsame Kürbissüßigkeit“ kostet 60 „Silberkernquellflüssigkeit“. Für die 2. bis 10. Ziehung werden jeweils 1/2/2/3/5/5/5/5/5 „Seltsame Kürbissüßigkeit“ benötigt.\n3. Ab der 5. Ziehung besteht die Chance, den 4-Sterne-Erwecker-Skin zu erhalten. Spätestens nach 10 Ziehungen ist der Skin garantiert.\n4. Schutzherren, die das 4-Sterne-Outfit „Süßigkeitenraub“ bereits erhalten haben, erhalten stattdessen einen „Seelenrückkehrkern“.\n5. Nach Ende des Events werden übrige „Seltsame Kürbissüßigkeiten“ per Post eingesammelt und zum ursprünglichen Preis in Silberkernquellflüssigkeit erstattet."
  },
  Activity_139672_BannerText = {
    Text = "Phantasma-Robe-Ziehung zeitlich begrenzt geöffnet!"
  },
  Activity_139922_ActivityName = {
    Text = "Hypnotischer Shaggai"
  },
  Activity_139922_ActivityTips = {
    Text = "<Title:Aktivitätsregeln>\n· Während der Aktivierung der „Hypnoschabe\"-Aktivität können Geheimnisträger unbegrenzt die vorgegebenen Teams mit Clementine verwenden, um die bestimmten Levels zu erleben.\n· Während des Erlebnisses der Aktivitätslevels kann die Formation der Erwecker nicht angepasst werden.\n<Title:Aktivitätsbelohnungen>\n· Nach dem erstmaligen Abschluss der Levelherausforderung können im Aktivitätsbildschirm Testbelohnungen abgeholt werden."
  },
  Activity_139923_ActivityName = {
    Text = "unsichtbare Symphonie"
  },
  Activity_139923_ActivityPlot = {
    Text = "Symphonie ist die Kunst des Webens, die Bahnen der verschiedenen Instrumente verflechten sich zu einem komplexen Muster.\nIn seinem Netz hat jede Note ihre Aufgabe.\nHöre zu, eine großartige Symphonie beginnt jetzt"
  },
  Activity_139923_ActivityStageEndContent = {
    Text = "Event beendet, nur Teilnahme an „Schlafpalast\" möglich"
  },
  Activity_139923_ActivityTips = {
    Text = "<Title:Veranstaltungsübersicht>\n1. Während der Veranstaltung können Schutzherren durch zeitlich begrenzte Spielmodi „Donnergrollen“ und „Erreichungsbelohnung“ die Währungswährung „Hohe Ouvertüre“ sammeln. Diese kann im „Schlafenden Palast“ gegen großzügige Belohnungen eingetauscht werden, einschließlich des veranstaltungsbegrenzten SR-Schicksrads „Vorstellung, die nie aufhört“, „Unbefleckter Kern“, „Lumenkern“, „Weisheitsstein Splitter“, „Mimetische Kristall“ usw. \n2. Während der Veranstaltung können durch das Abschließen von Aufgaben in der „Erreichungsbelohnung“ das veranstaltungsbegrenzte Profilbild „Im Namen des Silbernen Schlüssels: Hameln“, das veranstaltungsbegrenzte SR-Schicksrad „Vorstellung, die nie aufhört“, Silberkern und eine große Menge an Währungswährung „Hohe Ouvertüre“ erhalten werden. \n\n<Title:Veranstaltungszeit>\n1. 15. Juni 9:00 - 13. Juli 9:00 (GMT+8), alle Veranstaltungsinhalte sind verfügbar. \n2. 13. Juli 9:00 - 20. Juli 9:00 (GMT+8), nur „Schlafender Palast“ und „Erreichungsbelohnung“ bleiben erhalten, andere Inhalte sind beendet und nicht mehr verfügbar. \n\n<Title: Donnergrollen>\n1. „Donnergrollen“ umfasst 9 Levels, täglich öffnet sich automatisch 1 Level. \n2. Jede Herausforderung verbraucht „Menophin“ × 120. Bei der Herausforderung unterschiedlicher Levels erhält man neben verschiedenen Materialausfällen auch die Währungswährung „Hohe Ouvertüre“. \n3. Die Levels dieser Veranstaltung sind direkte Kampfmateriallevels, die nach dem Abschluss reproduziert werden können! Jede „Reproduktion“ verbraucht „Menophin“ × 120. \n4. Bitte beachten: Bei Verwendung der „Reproduktions“-Funktion kann die Synchronisierungsrate nicht erlangt werden. \n\n<Title: Kapitelbonus>\n1. Schutzherren, die bestimmte Erwecker oder Schicksräder besitzen (nicht erforderlich, im Team zu sein), können den „Hohe Ouvertüre“-Ertrag aus den Aufgaben in den „Donnergrollen“-Levels einen zusätzlichen Ausfallbonus (einschließlich Reproduktion) erhalten. Die genauen Boni sind wie folgt: \n· Erwecker „Hameln“: Erwachen 0/1/2/3 und mehr, Bonus 20%/30%/40%/50% \n· SSR-Schicksrad „Ewiges Requiem“: Stapelposition 0/1/2/3 und mehr, Bonus 20%/30%/40%/50% \n· SR-Schicksrad „Vorstellung, die nie aufhört“: Stapelposition 0/1/2/3 und mehr, Bonus 20%/30%/40%/50% \n2. Verschiedene Erwecker oder Schicksräder werden im „Kapitelbonus“ kumulativ berechnet. \n3. Besonders, die Erstbelohnung für den Wahnsinnsmodus wird nicht von dem „Kapitelbonus“ beeinflusst. \n\n<Title: Schlafender Palast>\n1. „Schlafender Palast“ ist nur vom 15. Juni 9:00 bis zum 13. Juli 9:00 (GMT+8) geöffnet. \n2. Nach dem 20. Juli 9:00 (GMT+8) werden die verbleibenden nicht eingelösten „Hohe Ouvertüre“ nach dem Verhältnis von jeweils „Rosenskript“ × 40 zurückgenommen. Bitte überprüfen Sie Ihre E-Mails, Schutzherr."
  },
  Activity_139923_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_139924_ActivityName = {
    Text = "Ewiger Sänger"
  },
  Activity_139924_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des „Ewiger Sänger\"-Events können Schutzherren voreingestellte Systemteams mit Hameln verwenden, um bestimmte Level unbegrenzt zu erleben.\nBeim Erleben der Event-Level sind Änderungen an den Erweckten Körpern in der Teamaufstellung nicht erlaubt.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss der Level-Herausforderung können Spieler Probebelohnungen in der Event-Oberfläche abholen."
  },
  Activity_139925_ActivityName = {
    Text = "Tiefseeschönheit"
  },
  Activity_139925_ActivityTips = {
    Text = "<Title:Event–Regeln>\nWährend des Events „Herrin der Tiefsee\" können Schutzherren die vom System voreingestellte Formation mit Murphy verwenden, um die vorgesehenen Level unbegrenzt oft zu spielen.\nBeim Spielen der Event–Level können die Erweckten Körper in der Formation nicht angepasst werden.\n<Title:Event–Belohnungen>\nNach dem erstmaligen Abschluss einer Level–Herausforderung kann eine Probebelohnung auf der Event–Oberfläche abgeholt werden."
  },
  Activity_140080_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_140081_ActivityName = {
    Text = "Herr der explodierenden Flammen"
  },
  Activity_140081_ActivityTips = {
    Text = "<Title:Aktivitätsregeln>\n· Während der Aktivierung des „Herr der explodierenden Flammen\"-Events können Schutzherren unbegrenzt die vorgegebenen Teams mit Katyusha verwenden, um die festgelegten Level zu erleben.\n· Während des Erlebnisses der Aktivitätslevel kann der Erwecker im Team nicht angepasst werden.\n<Title:Aktivitätsbelohnungen>\n· Nach erstmaligem Bestehen der Level-Herausforderung können im Aktivitätsfenster Testbelohnungen abgeholt werden."
  },
  Activity_140082_ActivityName = {
    Text = "Tausende strahlende Lichter fallen·Klone"
  },
  Activity_140082_ActivityPlot = {
    Text = "Sie singen ein unvergessliches Lied und begrüßen den unverlöschlichen Herrn. \nEr wird mit unzähligen Glanzlichtern vom höchsten Himmel herabsteigen und von ewigem Glanz erzählen. \nWenn Er kommt, bedeckt das bernsteinfarbene Licht die Welt. \nDies ist die Beerdigung, die Er der Welt schenkt."
  },
  Activity_140082_ActivityStageEndContent = {
    Text = "Die Aktivität ist beendet. Derzeit kann nur an der „Versteckten Basis\" teilgenommen werden."
  },
  Activity_140082_ActivityTips = {
    Text = "<Title:Ereignisübersicht>\n1. Während des Ereignisses können Schutzherren die Ereigniswährungen Wohlstands„Siegel\", Todes„Siegel\" und Kriegs„Siegel\" über das zeitlich begrenzte Gameplay „Aschejagd\", „Das stille Fest\" und Erfolge sammeln. Wohlstands„Siegel\", Todes„Siegel\" und Kriegs„Siegel\" können verwendet werden, um Gegenstände in „Versteckte Basis\" zu kaufen, darunter das ereignisbegrenzte SR-Schicksrad „Ankommende Sonne\", Lumenkern, Unbefleckter Kern und mehr.\n2. Während des Ereignisses wird „Unvergänglicher Polartag\" für eine begrenzte Zeit kostenlos freigeschaltet. Schließe Ereigniserfolge ab, um auch den ereignisbegrenzten Avatar „Im Namen des Silbernen Schlüssels: Katyusha\" zu erhalten!\n\n<Title:Ereignisdauer>\n1. 7. September, 9:00 Uhr – 5. Oktober, 9:00 Uhr (GMT+8): Alle Gameplay-Inhalte des Ereignisses sind verfügbar.\n2. 5. Oktober, 9:00 Uhr – 12. Oktober, 9:00 Uhr (GMT+8): Nur „Versteckte Basis\" und Erfolgsbelohnungen sind verfügbar.\n\n<Title:Aschejagd>\n1. „Aschejagd\" enthält 7 Stufen, wobei alle 1 Tage automatisch 1 Stufe freigeschaltet wird.\n2. Jede Herausforderung verbraucht „Menophin\" × 120, und eine erfolgreiche Herausforderung belohnt mit Ereigniswährung.\n3. Nach dem Abschließen einer Stufe wird die Funktion „Reproduktion\" für diese Stufe freigeschaltet. Bitte beachten: Bei Nutzung der Funktion „Reproduktion\" kann keine Synchro-Rate erhalten werden.\n4. Du kannst Alumni-Unterstützung nutzen, um Stufen einfacher abzuschließen.\n\n<Title:Versteckte Basis>\n„Versteckte Basis\" verfügt über drei Läden mit folgenden Öffnungszeiten:\n·„Schatztruhe der Sammlung\": Öffnet am 7. September um 9:00 Uhr.\n·„Auftragsraum\": Öffnet am 8. September um 9:00 Uhr.\n·„Kriegslager\": Öffnet am 9. September um 9:00 Uhr.\nDu kannst Gegenstände im Laden auswählen, um sie direkt zu kaufen.\n\n<Title:Ereignisbonus>\n1. Wenn ein Schutzherr bestimmte Erwecker oder Schicksräder besitzt (müssen nicht eingesetzt werden), können das Wohlstands„Siegel\", Todes„Siegel\" und Kriegs„Siegel\" bei Stufenmissionsbelohnungen der „Aschejagd\" zusätzliche Beuteboni erhalten. Die genauen Boni lauten wie folgt:\n·Erwecker „Katyusha\": Erwachen 0/1/2/3 oder höher, Bonus 20 %/30 %/40 %/50 %.\n·SSR-Schicksrad „Bernsteinfarbener Tod\": Stapelposition 0/1/2/3 oder höher, Bonus 20 %/30 %/40 %/50 %.\n·SR-Schicksrad „Ankommende Sonne\": Stapelposition 0/1/2/3 oder höher, Bonus 20 %/30 %/40 %/50 %.\n2. Der „Ereignisbonus\" von verschiedenen Erweckern oder Schicksrädern wird kumulativ berechnet.\n3. Insbesondere werden die Belohnungen für den erstmaligen Abschluss im Wahnsinnsmodus nicht vom „Ereignisbonus\" beeinflusst.\n\n<Title:Das stille Fest>\n1. Erhalte automatisch 60 Wohlstands„Siegel\" pro Stunde, mit einer maximalen Lagerung von 25 Stunden.\n\n<Title:Bewusstseinsdrift>\n1. Während des Ereignisses kann „Unvergänglicher Polartag\" kostenlos freigeschaltet werden.\n2. Nach Ende des Ereignisses bleibt der Ermittlungsfortschritt von „Unvergänglicher Polartag\" erhalten. Ermittlungsbelohnungen, die denen während des Ereignisses entsprechen, können nach dem Abschließen von Ermittlungsereignissen, die während des Ereignisses nicht beendet wurden, weiterhin erhalten werden. Wenn „Unvergänglicher Polartag\" während des Ereignisses nicht freigeschaltet wurde, kann es nach dem Ende des Ereignisses immer noch freigeschaltet werden, indem „Realitätsanfang\" × 3 verbraucht wird.\n3. Unabhängig davon, ob es während des Ereigniszeitraums geschieht, belohnt das Abschließen von „Bewusstseinsdrift: Unvergänglicher Polartag\" dich mit „Posse: Ununtergehende Sonne\"."
  },
  Activity_140082_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_140188_ActivityName = {
    Text = "Strom der Verliebtheit"
  },
  Activity_140188_ActivityTips = {
    Text = "<Title:Einführung>\n·Während der Aktivität können Schutzherren nach der kumulierten Entnahme einer bestimmten Menge Quellflüssigkeit in der „Quellflüssigkeitsextraktion\" die entsprechenden Belohnungen im „Liebequelle\" erhalten.\n·Bitte beachten Sie, dass die in der „Quellflüssigkeitsextraktion\" geschenkten Quellflüssigkeiten nicht in die kumulierte Entnahmemenge der Aktivität einfließen."
  },
  Activity_140188_BannerText = {
    Text = "Zeitlich begrenztes Sonderereignis!"
  },
  Activity_140462_ActivityName = {
    Text = "Ouvertüre aller Dinge"
  },
  Activity_140462_ActivityTips = {
    Text = "<Title:Einführung>\n·Während der Aktivität können Geheimnisträger nach Erfüllung bestimmter Ziele die entsprechenden Belohnungen in der „Symphonie der Stille\" erhalten."
  },
  Activity_140462_BannerText = {
    Text = "Kostenlos Phantasma-Robe erhalten!"
  },
  Activity_140760_ActivityName = {Text = "Pollux"},
  Activity_140760_ActivityTips = {
    Text = "<Title:Aktionsregeln>\n· Während der “Pollux“-Aktion kann der Geheimnisträger unbegrenzt oft spezifische Ebenen mit einem vordefinierten Team, das Pollux enthält, spielen.\n· Während des Spielens der Aktions-Ebenen kann die Zusammensetzung der gerufenen Wesen im Team nicht geändert werden.\n<Title:Aktionsbelohnungen>\n· Nachdem die Ebenenherausforderung zum ersten Mal abgeschlossen wurde, kann im Aktionsinterface eine Probierbelohnung abgeholt werden."
  },
  Activity_140761_ActivityName = {
    Text = "Meeresglanz"
  },
  Activity_140761_ActivityTips = {
    Text = "<Title:Aktionsregeln>\n· Während der „Mareel Light\"-Aktion können Schutzherren unendlich viele Male die festgelegten Level mit vordefinierten Teams, die Corposant enthalten, erleben.\n· Während des Erlebens der Aktionslevel kann die Formation der Erwecker nicht angepasst werden.\n<Title:Aktionsbelohnungen>\n· Nach dem erstmaligen Bestehen der Level-Herausforderung können Belohnungen im Aktionsfenster abgeholt werden."
  },
  Activity_140762_ActivityName = {Text = "Maioka"},
  Activity_140762_ActivityTips = {
    Text = "<Title:Event–Regeln>\nWährend des Events „Nebelbestie\" können Schutzherren die vom System voreingestellten Formationen mit Mouchette verwenden, um die vorgesehenen Level unbegrenzt oft zu spielen.\nBeim Spielen der Event–Level können die Erweckten Körper in der Formation nicht angepasst werden.\n<Title:Event–Belohnungen>\nNach dem erstmaligen Abschluss der Level–Herausforderung können Probebelohnungen auf der Event–Oberfläche abgeholt werden."
  },
  Activity_140763_ActivityName = {
    Text = "Namenloses Gedicht"
  },
  Activity_140763_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des „Namenloses Gedicht\"-Events können Schutzherren voreingestellte Systemteams mit Horla verwenden, um bestimmte Level unbegrenzt zu erleben.\nBeim Erleben der Event-Level sind Änderungen an den Erweckten Körpern in der Teamaufstellung nicht erlaubt.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss der Level-Herausforderung können Spieler Probebelohnungen in der Event-Oberfläche abholen."
  },
  Activity_140764_ActivityName = {
    Text = "Herr von Necrovia"
  },
  Activity_140764_ActivityTips = {
    Text = "<Title:Aktivitätsregeln>\n·Während der Aktivität „Herr der Begrabenen Knochen\" können Geheimnisträger unbegrenzt die festgelegten Level mit dem Systemvorgabeteam, das Doresain enthält, erleben.\n·Während des Erlebnisses der Aktivitätslevel kann die Formation der Erwecker nicht angepasst werden.\n<Title:Aktivitätsbelohnungen>\n·Nach dem erstmaligen Abschluss der Level-Herausforderung können Belohnungen im Aktivitätsbereich abgeholt werden."
  },
  Activity_141306_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_141306_ActivityPlot = {
    Text = "Nach dem Kauf kann „Pontos\" <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_141307_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_141307_ActivityPlot = {
    Text = "Nach dem Kauf kann „Pontos\" aktivieren\n<BlueQuality:Persönlichkeitsvertiefung +4, Übererhöhung freischalten>"
  },
  Activity_141308_ActivityName = {
    Text = "Quelle des Abgrunds"
  },
  Activity_141308_ActivityTips = {
    Text = "<Title:Aktivitätsregeln>\nWährend der Aktivität „Quelle des Abgrunds\" können Schutzherren das vom System voreingestellte Team mit Pontos verwenden, um die angegebenen Level unbegrenzt oft zu erleben.\nBeim Erleben der Aktivitätslevel kann die Formation der Erwecker nicht angepasst werden.\n<Title:Aktivitätsbelohnungen>\nNach dem erstmaligen Bestehen einer Level-Herausforderung können Testspielbelohnungen in der Aktivitätsoberfläche abgeholt werden."
  },
  Activity_141462_ActivityName = {
    Text = "Schlafender Herrscher"
  },
  Activity_141462_ActivityTips = {
    Text = "<Title:Event–Regeln>\nWährend des Events „Schlafender Herrscher\" können Schutzherren die vom System voreingestellten Formationen mit Tulu verwenden, um die vorgesehenen Level unbegrenzt oft zu spielen.\nBeim Spielen der Event–Level können die Erweckten Körper in der Formation nicht angepasst werden.\n<Title:Event–Belohnungen>\nNach dem erstmaligen erfolgreichen Abschluss der Level–Herausforderung können Probebelohnungen auf der Event–Oberfläche abgeholt werden."
  },
  Activity_141464_ActivityName = {
    Text = "Tausendfächige Xuan-Nu"
  },
  Activity_141464_ActivityTips = {
    Text = "<Title:Event–Regeln>\nWährend des Events „Tausendfächige Xuan-Nu\" können Schutzherren die vom System voreingestellten Formationen mit Xu verwenden, um die vorgesehenen Level unbegrenzt oft zu spielen. \nBeim Spielen der Event–Level können die Erweckten Körper in der Formation nicht angepasst werden. \n<Title:Event–Belohnungen>\nNach dem erstmaligen erfolgreichen Abschluss der Level–Herausforderung können Probebelohnungen auf der Event–Oberfläche abgeholt werden."
  },
  Activity_141466_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_141467_ActivityName = {
    Text = "Spiegelnder Gefangener·Klone"
  },
  Activity_141467_ActivityPlot = {
    Text = "Vogel, Vogel, warum sind deine Fußfesseln gebrochen?\nVogel, Vogel, warum rufst du so einsam am Himmel?\nBefreie dich von den Dornen, entfliehe dem Käfig – mit ausgebreiteten Flügeln fliegst du über endlose Wüsten, doch dein trauriger Ruf hört niemals auf. Wer ist eigentlich der treue Gefährte, nach dem du suchst? Wo ist eigentlich die wahre Heimat, die du suchst?"
  },
  Activity_141467_ActivityStageEndContent = {
    Text = "Die Aktivität ist beendet. Derzeit kann nur an der „Wissensgier“-Aktion teilgenommen werden."
  },
  Activity_141467_ActivityTips = {
    Text = "<Title:Aktivitätsübersicht>\n1, Während der Aktivität können Schutzherren durch die zeitlich begrenzten Spielmodi „Sprung in den blauen Himmel \", „Traumfahrt\" und „Erfolgsbelohnungen \" die Aktivitätswährungen „Common Sense Buch\", „Mathematikbuch \" und „Literaturbuch\" sammeln. „Common Sense Buch \", „Mathematikbuch\" und „Literaturbuch \" können im „Wissensdurst\" zum Kauf von Waren verwendet werden, darunter das auf die Aktivität limitierte SR-Schicksrad „Einsame Feder \", Lumenkern, Unbefleckter Kern und mehr.\n2, Während der Aktivität wird „Abweichende Traumwelt: Jenseits des Horizonts·Oben\" zeitlich begrenzt kostenlos freigeschaltet. Durch das Abschließen von Aktivitätserfolgen kann außerdem das auf die Aktivität limitierte Profilbild „Im Namen des Silbernen Schlüssels: Castor \" erhalten werden!\n\n<Title:Aktivitätszeitraum>\n1, 5. Oktober 9:00 - 2. November 9:00(GMT+8): Alle Aktivitätsspielweisen sind verfügbar.\n2, 2. November 9:00 - 9. November 9:00(GMT+8): Nur „Wissensdurst\" und Erfolgsbelohnungen sind verfügbar.\n\n<Title:Sprung in den blauen Himmel>\n1, „Sprung in den blauen Himmel \" enthält 7 Level, die täglich automatisch 1 nach dem anderen freigeschaltet werden.\n2, Jede Herausforderung verbraucht „Menophin\" × 120. Bei erfolgreichem Abschluss werden Aktivitätswährungen erhalten.\n3, Nach dem Abschließen eines Levels wird die „Reproduktion \"-Funktion für dieses Level freigeschaltet. Bitte beachten: Bei Verwendung der „Reproduktion\"-Funktion kann keine Synchro-Rate erhalten werden.\n4, Die Kampfunterstützung der Alumnivereinigung kann genutzt werden, um das Abschließen der Level zu erleichtern.\n\n<Title: Wissensdurst>\n„Wissensdurst \" verfügt über drei Läden, die zu folgenden Zeiten öffnen:\n·„Allgemeine Wahlfächer\": Öffnet am 5. Oktober um 9 Uhr.\n·„Wahlfach Wissenschaft \": Öffnet am 6. Oktober um 9 Uhr.\n·„Literaturwahlfach\": Öffnet am 7. Oktober um 9 Uhr.\nIm Laden können Waren direkt ausgewählt und gekauft werden.\n\n<Title:Aktivitätsbonus>\n1, Wenn Schutzherren bestimmte Erwecker oder Schicksräder besitzen(kein Einsatz erforderlich), erhalten die „Common Sense Bücher \", „Mathematikbücher\" und „Literaturbücher \" aus den Levelbelohnungen von „Sprung in den blauen Himmel\" zusätzliche Dropboni. Die genauen Boni sind wie folgt:\n·Erwecker „Castor \": Erwachen 0/1/2/3 und höher, Bonus 20%/30%/40%/50%.\n·SSR-Schicksrad „Unerträgliche Freiheit\": Stapel 0/1/2/3 und höher, Bonus 20%/30%/40%/50%.\n·SR-Schicksrad „Einsame Feder \": Stapel 0/1/2/3 und höher, Bonus 20%/30%/40%/50%.\n2, Der „Aktivitätsbonus\" verschiedener Erwecker oder Schicksräder wird kumulativ berechnet.\n3, Besonders zu beachten: Die Belohnungen für den erstmaligen Abschluss im Wahnsinnsmodus werden nicht vom „Aktivitätsbonus \" beeinflusst.\n\n<Title: Traumfahrt>\n1, Jede Stunde werden automatisch 60 „Common Sense Bücher\" erhalten, maximal für 25 Stunden gespeichert.\n\n<Title:Abweichende Traumwelt>\n1, Während der Aktivität kann „Abweichende Traumwelt: Jenseits des Horizonts·Oben \" kostenlos freigeschaltet werden.\n2, Nach Ende der Aktivität bleibt der Ermittlungsfortschritt von „Abweichende Traumwelt: Jenseits des Horizonts·Oben\" erhalten. Durch das Abschließen von während der Aktivität nicht abgeschlossenen Ermittlungsereignissen können dieselben Ermittlungsbelohnungen wie während der Aktivität erhalten werden. Falls „Abweichende Traumwelt: Jenseits des Horizonts·Oben \" während der Aktivität nicht freigeschaltet wurde, kann es nach Ende der Aktivität weiterhin durch den Verbrauch von „Realitätsanfang\" × 7 freigeschaltet werden.\n3, Unabhängig davon, ob es während der Aktivität ist oder nicht, kann nach dem Abschließen von „Abweichende Traumwelt: Jenseits des Horizonts·Oben \" die „Posse: Fehlanordnung des Schicksals\" erhalten werden."
  },
  Activity_141467_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_141509_ActivityName = {
    Text = "Geheimnisvolle Reise"
  },
  Activity_141509_ActivityTips = {
    Text = "<Title:Aktivitätsregeln>\n1, Nachdem Schutzherren die angegebenen Chronikaufgaben abgeschlossen haben, können sie in der „Geheimnisvollen Reise \" Belohnungen abholen.\n2, Die „Geheimnisvolle Reise\" endet am 27. Juli um 09:00 Uhr.\n3, Nach dem Freischalten der „Fortgeschrittenen Chronik \" können nach dem Abschließen von Aufgaben zusätzliche Belohnungen abgeholt werden.\n4, Bitte beachten: Die in dieser Aktivität freigeschaltete „Fortgeschrittene Chronik\" gilt nur für diese Aktivität. Schutzherren werden gebeten, nach eigenem Ermessen und vernünftig zu konsumieren."
  },
  Activity_141509_BannerText = {
    Text = "Spezielle Reiseaktivität zeitlich begrenzt geöffnet!"
  },
  Activity_141533_ActivityName = {
    Text = "Ebwynnos Evermore"
  },
  Activity_141533_ActivityPlot = {
    Text = "Lasst uns laut lachen, lasst uns die ganze Nacht feiern.\nLasst unsere Klauen die Kehlen unserer Feinde durchbohren und die gewöhnliche Zeit im Abgrund verrosten.\nWir werden nie mehr von Alter, Mittelmäßigkeit und Einsamkeit eingeholt.\nHier ist Ebwynnos, wir sind für immer glücklich, wir sind für immer vereint.\nWir werden uns niemals trennen."
  },
  Activity_141533_ActivityStageEndContent = {
    Text = "Die Aktivität ist beendet. Derzeit können nur die „Jagdgründe\" gespielt werden."
  },
  Activity_141533_ActivityTips = {
    Text = "<Title:Aktivitätsübersicht>\n1, Während der Aktivität können Schutzherren durch das zeitlich begrenzte Gameplay „Die Jagd des Hohen Hauses \" und „Erfolgsbelohnungen\" die Aktivitätswährungen „Frische \"Beute„\", „Kolossale \"Beute„\" und „Urälteste \"Beute„\" sammeln und in den „Jagdgründen \" Waren eintauschen, darunter das aktivitätslimitierte SR-Schicksrad „Der irrende Kompass\", Lumenkern, Unbefleckter Kern usw.\n2, Während der Aktivität wird „Bewusstseinsdrift: Ebwynnos Evermore \" zeitlich begrenzt kostenlos freigeschaltet. Durch das Abschließen von Aktivitätserfolgen kann außerdem das aktivitätslimitierte Avatar „Im Namen des Silbernen Schlüssels: Pontos\" erhalten werden!\n\n<Title:Aktivitätszeitraum>\n1, 29. Juni 9:00 - 27. Juli 9:00(GMT+8), alle Aktivitätsgameplay-Inhalte können gespielt werden.\n2, 27. Juli 9:00 - 3. August 9:00(GMT+8), nur „Jagdgründe \" und Erfolgsbelohnungen können gespielt werden.\n\n<Title:Die Jagd des Hohen Hauses>\n1, „Die Jagd des Hohen Hauses\" enthält 7 Level, täglich wird automatisch 1 Level freigeschaltet.\n2, Jede Herausforderung verbraucht „Menophin \" × 120. Bei erfolgreichem Abschluss erhält man Aktivitätswährung.\n3, Nach dem Abschließen eines Levels wird die „Wiederholen\"-Funktion für dieses Level freigeschaltet. Bitte beachten: Bei Verwendung der „Wiederholen \"-Funktion kann keine Synchro-Rate erworben werden.\n4, Du kannst die Kampfunterstützung der Alumnivereinigung nutzen, um Level leichter abzuschließen.\n\n<Title: Jagdgründe>\n„Jagdgründe\" hat insgesamt drei Läden mit folgenden Öffnungszeiten:\n·„Kaltes Eisen \": Öffnung am 29. Juni um 9 Uhr.\n·„Feuer und Schwefel\": Öffnung am 30. Juni um 9 Uhr.\n·„Zauberei \": Öffnung am 1. Juli um 9 Uhr.\nIm Laden können Waren direkt ausgewählt und gekauft werden.\n\n<Title:Aktivitätsbonus>\n1, Wenn Schutzherren bestimmte Erwecker oder Schicksräder besitzen(kein Einsatz erforderlich), erhalten die drei Aktivitätswährungen in den Levelaufgabenbelohnungen von „Die Jagd des Hohen Hauses\" zusätzliche Dropboni:\n·Erwecker „Pontos \": Erwachen 0/1/2/3 und höher, Bonus 20%/30%/40%/50%.\n·SSR-Schicksrad „Lebender Käfig\": Stapel 0/1/2/3 und höher, Bonus 20%/30%/40%/50%.\n·SR-Schicksrad „Der irrende Kompass \": Stapel 0/1/2/3 und höher, Bonus 20%/30%/40%/50%.\n2, Der „Aktivitätsbonus\" verschiedener Erwecker oder Schicksräder wird kumulativ berechnet.\n3, Besonders: Die Erstabschlussbelohnungen im Wahnsinnsmodus werden nicht vom „Aktivitätsbonus \" beeinflusst.\n\n<Title:Bewusstseinsdrift>\n1, Während der Aktivität kann „Bewusstseinsdrift: Ebwynnos Evermore\" kostenlos freigeschaltet werden.\n2, Nach Ende der Aktivität wird der Untersuchungsfortschritt gespeichert. Während der Aktivität nicht abgeschlossene Ermittlungsereignisse können nach der Aktivität abgeschlossen werden und bringen ebenfalls die entsprechenden Belohnungen. Wenn es während der Aktivität nicht freigeschaltet wurde, kann es nach Ende der Aktivität weiterhin durch den Verbrauch von „Realitätsanfang \" × 3 freigeschaltet werden.\n3, Unabhängig davon, ob es während der Aktivität gespielt wird, kann nach dem Abschließen von „Bewusstseinsdrift: Ebwynnos Evermore\" die „Posse: Hohlmann \" erhalten werden."
  },
  Activity_141533_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_141534_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_141535_ActivityName = {
    Text = "Ewiger Sommer unter dem schwarzen Sonnenlicht·Klone"
  },
  Activity_141535_ActivityPlot = {
    Text = "Sommer, Küste, gleißendes Sonnenlicht und viele vertraute Gesichter. \nVergiss alles und tauche ein in dieses berauschende Fest der Träume, das alle Wünsche erfüllt, unter dem Licht der Schwarzen Sonne."
  },
  Activity_141535_ActivityTips = {
    Text = "<Title:Aktivitätsübersicht>\n1, Während der Aktivität wird „Abweichende Traumwelt: Auf Wiedersehen, Nimmerland \" zeitlich begrenzt kostenlos freigeschaltet!\n2, Während der Aktivität können Schutzherren, die insgesamt 7 Tage eingeloggt sind, in „Sommerlanges Fest\"„Lumenkern \" × 10 erhalten. Am 7. Tag kann zusätzlich das limitierte Kampfavatar „Volleyball-‚General'\" erhalten werden.\n\n<Title:Aktivitätszeitraum>\n1, 6. Juli 9:00 - 20. Juli 9:00(GMT+8), alle Aktivitäten können gespielt werden.\n\n<Title:Abweichende Traumwelt>\n1, Während der Aktivität kann „Abweichende Traumwelt: Auf Wiedersehen, Nimmerland \" kostenlos freigeschaltet werden.\n2, Nach Ende der Aktivität wird der Untersuchungsfortschritt von „Abweichende Traumwelt: Auf Wiedersehen, Nimmerland\" gespeichert. Während der Aktivität nicht abgeschlossene Ermittlungsereignisse können nach der Aktivität abgeschlossen werden und bringen die gleichen Untersuchungsbelohnungen wie während der Aktivität. Wenn „Abweichende Traumwelt: Auf Wiedersehen, Nimmerland \" während der Aktivität nicht freigeschaltet wurde, kann es nach Ende der Aktivität weiterhin durch den Verbrauch von „Realitätsanfang\" × 7 freigeschaltet werden.\n3, Unabhängig davon, ob es während der Aktivität gespielt wird, kann nach dem Abschließen von „Abweichende Traumwelt: Auf Wiedersehen, Nimmerland \" die „Posse: Eingefrorener Mittsommer\" erhalten werden."
  },
  Activity_141535_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_141536_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_142866_ActivityName = {
    Text = "Genesis Tiefseedame"
  },
  Activity_142866_ActivityTips = {
    Text = "<Title:Aktivitätsregeln>\n· Während der Aktivität „Ursprüngliche Tiefseedame“ können die Geheimwahrer mit vordefinierten Teams, die die Ursprüngliche Tiefseedame enthalten, bestimmte Szenarien unbegrenzt oft spielen.\n· Während der Aktivitätsszenarien ist es nicht möglich, die erwachten Wesen in der Kampfgruppe zu ändern.\n<Title:Aktivitätsbelohnungen>\n· Nachdem das Szenario zum ersten Mal erfolgreich abgeschlossen wurde, kann man im Aktivitätsinterface eine Probierspiel-Belohnung erhalten."
  },
  Activity_142867_ActivityName = {
    Text = "Schädeljägerin"
  },
  Activity_142867_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des „Kopfjägerin\"-Events können Schutzherren voreingestellte Systemteams mit Daffodil verwenden, um bestimmte Level unbegrenzt zu erleben.\nBeim Erleben der Event-Level sind Änderungen an den Erweckten Körpern in der Teamaufstellung nicht erlaubt.\n<Title:Event-Belohnungen>\nNach dem erstmaligen erfolgreichen Abschluss der Level-Herausforderung können Spieler Probebelohnungen in der Event-Oberfläche erhalten."
  },
  Activity_143933_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_144359_ActivityName = {
    Text = "Zeuge von allem"
  },
  Activity_144359_ActivityTips = {
    Text = "<Title:Event-Übersicht>\n1. Nach dem Abschließen der festgelegten Archive-Aufgaben können Hüter Belohnungen in „Zeuge von allem\" einfordern.\n2. „Zeuge von allem\" endet am 24. August um 9:00 Uhr.\n3. Schalte die „Fortgeschrittene Chronik\" frei, um beim Abschließen von Aufgaben zusätzliche Belohnungen zu erhalten.\n4. Bitte beachte: Die in diesem Event freigeschaltete „Fortgeschrittene Chronik\" ist nur für dieses Event gültig. Hüter, bitte geht rational mit euren Ressourcen um."
  },
  Activity_144359_BannerText = {
    Text = "Spezielle Reiseaktivität zeitlich begrenzt geöffnet!"
  },
  Activity_145382_ActivityName = {Text = "Walfall"},
  Activity_145382_ActivityTips = {
    Text = "<Title:Event-Regeln>\nWährend des „Walfall\"-Events können Hüter vom System voreingestellte Lineups verwenden, die „Lotan: Cetarchon\" beinhalten, um festgelegte Stufen unbegrenzt oft zu erleben.\n Beim Erleben von Event-Stufen können die Erwecker im Lineup nicht angepasst werden.\n<Title:Event-Belohnungen>\nNach dem erstmaligen Abschließen der Stufenherausforderung kannst du Testbelohnungen auf der Event-Oberfläche einfordern."
  },
  Activity_145383_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_145383_ActivityPlot = {
    Text = "Nach dem Kauf kann „Lotan: Cetarchon\" <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_145384_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_145384_ActivityPlot = {
    Text = "Nach dem Kauf kann „Lotan: Cetarchon\" aktivieren\n<BlueQuality:Persönlichkeitsvertiefung +4, Übererhöhung freischalten>"
  },
  Activity_145458_ActivityName = {
    Text = "Leviathans Spiel"
  },
  Activity_145458_ActivityPlot = {
    Text = "Gierige Helden begehren unsterbliche Throne, verzweifelte Mütter suchen nach wiederauferstandenen Kindern, und wahnsinnige Hexenmeister hungern nach verbotenem Wissen – sie knien vor Ihm und flehen mit denselben Worten, die Es seit über zehntausend Jahren gehört hat.\nEs gewährt ihnen alles, nur um zuzusehen, wie sie alles verlieren. Es hat viertausend brutale Kämpfe bezeugt und bleibt dennoch unersättlich.\nDiesmal öffnen sich die Tore der Arena für dich. Komm, sag Es Ihm – was ist es, das du begehrst?\nSag Ihm, wie du dich von diesen viertausend gefallenen Seelen unterscheidest."
  },
  Activity_145458_ActivityStageEndContent = {
    Text = "Event beendet, nur Teilnahme an „Arena-Altar\" möglich"
  },
  Activity_145458_ActivityTips = {
    Text = "<Title:Ereignisübersicht>\nWährend des Ereignisses können Schutzherren die Ereigniswährung „Karmesinopfer\" über das zeitlich begrenzte Gameplay „Gier und Blutdurst\" und „Erfolge\" sammeln. „Karmesinopfer\" kann am „Arena-Altar\" gegen Belohnungen eingetauscht werden, darunter das exklusive SR-Schicksrad „Unsterblicher Hungerknochen\", Lumenkern, Unbefleckter Kern, Weisheitsstein Splitter, Mimetische Kristall und mehr.\n\n<Title:Gier und Blutdurst>\n1. „Gier und Blutdurst\" enthält 5 Stufen, wobei alle 2 Tage automatisch 1 Stufe freigeschaltet wird.\n2. Jede Herausforderung verbraucht 120 Menophin. Das erfolgreiche Abschließen einer Herausforderung belohnt mit der Ereigniswährung „Karmesinopfer\".\n3. Nach dem Abschließen einer Stufe wird die Funktion „Reproduktion\" für diese Stufe freigeschaltet. Bitte beachten: Bei Nutzung der Funktion „Reproduktion\" kann keine Synchro-Rate erhalten werden.\n4. Du kannst Alumni-Unterstützung nutzen, um Stufen einfacher abzuschließen.\n\n<Title:Ereignisbonus>\n1. Schutzherren, die bestimmte Erwecker oder Schicksräder besitzen (müssen nicht eingesetzt werden), können zusätzliche Beuteboni für „Karmesinopfer\" bei Stufenmissionsbelohnungen in „Gier und Blutdurst\" (einschließlich Reproduktion) erhalten. Die genauen Boni lauten wie folgt:\nErwecker „Lotan: Cetarchon\": Erwachen 0/1/2/3 oder höher, Bonus 20 %/30 %/40 %/50 %.\nSSR-Schicksrad „Cetus Occasus\": Stapelposition 0/1/2/3 oder höher, Bonus 20 %/30 %/40 %/50 %.\nSR-Schicksrad „Unsterblicher Hungerknochen\": Stapelposition 0/1/2/3 oder höher, Bonus 20 %/30 %/40 %/50 %.\n2. „Ereignisboni\" von verschiedenen Erweckern oder Schicksrädern werden kumulativ berechnet.\n3. Insbesondere werden die Belohnungen für den erstmaligen Abschluss im Wahnsinnsmodus nicht von den obigen Boni beeinflusst.\n\n<Title:Bewusstseinsdrift>\n1. Während des Ereignisses kann „Bewusstseinsdrift: Bis der Cetus fällt\" kostenlos freigeschaltet werden.\n2. Nach dem Ende des Ereignisses bleibt der Ermittlungsfortschritt von „Bewusstseinsdrift: Bis der Cetus fällt\" erhalten. Das Abschließen von Ermittlungsereignissen, die während des Ereignisses nicht beendet wurden, bringt weiterhin dieselben Ermittlungsbelohnungen wie während des Ereignisses ein. Wenn „Bewusstseinsdrift: Bis der Cetus fällt\" während des Ereignisses nicht freigeschaltet wurde, kann es nach Ende des Ereignisses weiterhin durch Verbrauch von „Realitätsanfang\" ×3 freigeschaltet werden.\n3. Unabhängig davon, ob es während des Ereigniszeitraums geschieht, belohnt das Abschließen von „Bewusstseinsdrift: Bis der Cetus fällt\" mit „Posse: Cetus-verschlingender Sturm\".\n\n<Title:Ereignisdauer>\n1. 27. Juli, 9:00 Uhr – 24. August, 9:00 Uhr (GMT+8): Alle Inhalte der Ereignisübersicht sind verfügbar.\n2. 24. August, 9:00 Uhr – 31. August, 9:00 Uhr (GMT+8): Nur „Arena-Altar\" und „Erfolgsbelohnungen\" bleiben verfügbar; alle anderen Inhalte sind beendet und nicht mehr zugänglich.\n3. Nach dem 31. August, 9:00 Uhr (GMT+8) werden alle verbleibenden, nicht eingetauschten „Karmesinopfer\" zu einem Kurs von 40 Rosenskript pro Einheit umgewandelt. Schutzherren, bitte prüft eure Nachrichten."
  },
  Activity_145458_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_145459_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_145465_ActivityName = {
    Text = "Wenn alles wie gewohnt ist·Klone"
  },
  Activity_145465_ActivityPlot = {
    Text = "Hast du jemals davon geträumt, wie das Leben aller Menschen wäre, wenn die Katastrophe niemals eingetreten wäre? \n Deine Kraft, die Welt zu retten, hat keinen Platz mehr, und jeden Tag musst du für das gewöhnliche Campusleben und um mickrige Credits kämpfen. Auf dem Sportplatz gibt es keine Szenen mehr, in denen trainiert und gekämpft wird, stattdessen stehen dort Reihen von Zelten für Vereinsaktivitäten und das Geschrei von Werbung und Spaß; wenn die Schulglocke läutet, drängen sich die hungrigen Studenten sofort in die Mensa... \n Wenn du an die Türen der Menschen klopfst, um die du dir Sorgen machst, welche lächelnden Gesichter wirst du sehen?"
  },
  Activity_145465_ActivityStageEndContent = {
    Text = "【Wenn alles wie gewohnt]Aktivität ist beendet, derzeit nur Teilnahme am „Studentenvereinsgebäude„ möglich"
  },
  Activity_145465_ActivityTips = {
    Text = "<Title:Event-Übersicht>\n1. Während des Events kannst du die Event-Währung „Strandschalen\" durch das zeitlich begrenzte Gameplay „Unter dem Sonnenlicht gibt es Neues\" sammeln. Du kannst die „Strandschalen\" verwenden, um Gegenstände im „Gebäude des Studentenrats\" zu kaufen, darunter Lumenkern, Unbefleckter Kern, Weisheitsstein Splitter und mehr.\n2. Während des Events ist „Abweichende Traumwelt: Leb wohl, Niemandsland\" für begrenzten kostenlosen Zugang verfügbar!\n\n<Title:Event-Dauer>\n1. 3. August, 9:00 Uhr – 17. August, 9:00 Uhr (GMT+8): Alle Event-Inhalte sind verfügbar.\n2. 17. August, 9:00 Uhr – 24. August, 9:00 Uhr (GMT+8): Du kannst nur am „Gebäude des Studentenrats\" teilnehmen und Erfolgsbelohnungen einfordern.\n\n<Title:Unter dem Sonnenlicht gibt es Neues>\n1. „Unter dem Sonnenlicht gibt es Neues\" besteht aus 5 Stufen, wobei alle 2 Tage automatisch eine neue Stufe freigeschaltet wird.\n2. Jede Herausforderung verbraucht 120 Menophin, und erfolgreiche Herausforderungen bringen dir Event-Währung ein.\n3. Nachdem du eine Stufe abgeschlossen hast, wird die „Wiederholen\"-Funktion für diese Stufe freigeschaltet. Hinweis: Wenn du die „Wiederholen\"-Funktion verwendest, kannst du keine Synchro-Rate erhalten.\n4. Du kannst die Hilfe von Alumni in Anspruch nehmen, um die Stufen leichter zu bestehen.<Title:Gebäude des Studentenrats>\nDas „Gebäude des Studentenrats\" hat einen Shop, der am 3. August um 9:00 Uhr öffnet.\nIm Shop kannst du Gegenstände direkt kaufen.\n\n<Title:Abweichende Traumwelt>\n1. Während des Events kannst du „Abweichende Traumwelt: Leb wohl, Niemandsland\" kostenlos freischalten.\n2. Nach dem Ende des Events wird dein Ermittlungsfortschritt für „Abweichende Traumwelt: Leb wohl, Niemandsland\" beibehalten. Das Abschließen noch nicht erledigter Ermittlungsereignisse aus dem Event-Zeitraum bringt dir weiterhin Ermittlungsbelohnungen ein, die denen des Event-Zeitraums entsprechen. Wenn du „Abweichende Traumwelt: Leb wohl, Niemandsland\" während des Events nicht freigeschaltet hast, kannst du es nach dem Event noch freischalten, indem du „Realitätsanfang\" ×7 verbrauchst.\n3. Unabhängig davon, ob es während des Events ist oder nicht, erhältst du durch das Abschließen von „Abweichende Traumwelt: Leb wohl, Niemandsland\" die „Posse: Ein schöner Traum\"."
  },
  Activity_145465_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_145466_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_145717_ActivityName = {
    Text = "Neumond und tiefer Schnee"
  },
  Activity_145717_ActivityPlot = {
    Text = "Der siebenfache Ritus der Verehrung, der dreifache heilige Schwur – trage einen innigen Glauben an die reinweiße Fee und erklimme den Ort, wo Himmel und Schnee sich treffen, und sie wird dir jeden Wunsch erfüllen. Jeden einzelnen. Jede Seele hat ihren Zweck, und hinter jedem Zweck verbirgt sich seine eigene Lüge. Grabe sie aus. Bringe sie ans Licht … bevor du dich der makellosen Oberfläche ihrer Erzählung ergibst. Versinke nicht in diesem tiefen Schnee an ihrer Seite."
  },
  Activity_145717_ActivityStageEndContent = {
    Text = "Das Event ist beendet. Derzeit sind nur „Rituale der Fee“ verfügbar."
  },
  Activity_145717_ActivityTips = {
    Text = "<Title:Eventübersicht>\n1. Während des Events können Schutzherren die Event-Währungen „Roter Apfel“, „Goldener Apfel“ und „Kandierter Apfel“ über das zeitlich begrenzte Gameplay „Umapatis Schätze“ und „Erfolge“ sammeln und gegen Waren bei der „Feenzeremonie“ eintauschen, darunter das exklusive SR-Schicksrad „Schöne Wahrheit“, Lumenkern, Unbefleckter Kern und mehr.\n2. Das Abschließen von Event-Erfolgen während des Events belohnt außerdem den exklusiven Avatar „Im Namen des Silbernen Schlüssels: Caraboo“!\n\n<Title:Eventdauer>\n1. 24. August, 9:00 – 21. September, 9:00 (GMT+8): Alle Event-Inhalte sind verfügbar.\n2. 21. September, 9:00 – 28. September, 9:00 (GMT+8): Nur „Rituale der Fee“ und Erfolgsbelohnungen sind verfügbar.\n<Title:Umapatis Schätze>\n1. „Umapatis Schätze“ enthält 7 Stufen, wobei täglich automatisch 1 Stufe freigeschaltet wird.\n2. Jede Herausforderung verbraucht 120 Menophin. Das erfolgreiche Abschließen einer Herausforderung belohnt Event-Währung.\n3. Nach dem Abschließen einer Stufe wird die „Reproduktion“-Funktion für diese Stufe freigeschaltet. Bitte beachten: Synchro-Rate kann bei Verwendung der „Reproduktion“-Funktion nicht erhalten werden.\n4. Du kannst Alumni-Unterstützung nutzen, um Stufen leichter abzuschließen.\n\n<Title:Rituale der Fee>\n1. „Rituale der Fee“ hat drei Läden mit folgenden Öffnungszeiten:\n„Segen des Schnees“: Öffnet am 24. August um 9:00 Uhr.\n„Segen des Frosts“: Öffnet am 25. August um 9:00 Uhr.\n„Segen des Weißen“: Öffnet am 26. August um 9:00 Uhr.\n2. Jedes „Segen empfangen“ verbraucht 750 „Rote Äpfel“/„Goldene Äpfel“/„Kandierte Äpfel“, um zufällig fünf Gegenstandsbelohnungen aus den „Ritualen der Fee“ zu erhalten.\n3. Die Gegenstandsbelohnungen in jedem „Ritual der Fee“ sind in zwei Typen unterteilt: „Spezielle Gegenstände“ und „Normale Gegenstände“. Beim Zurücksetzen kann die verbleibende Menge der speziellen Gegenstandsbelohnungen auf das Limit zurückgesetzt werden. Die genauen Regeln lauten wie folgt:\n(1) Erste 2 Zurücksetzungen: Wenn „Spezielle Gegenstände“ keine verbleibende Menge haben, können Schutzherren wählen, zurückzusetzen, wodurch die verbleibenden Mengen sowohl der „Speziellen Gegenstände“ als auch der „Normalen Gegenstände“ auf das Limit zurückgesetzt werden; oder sie können weiter tauschen. Wenn auch „Normale Gegenstände“ keine verbleibende Menge haben, muss ein Zurücksetzen durchgeführt werden, um weiter zu tauschen.\n(2) Ab der 3. Zurücksetzung: Ein Zurücksetzen kann nur durchgeführt werden, wenn „Normale Gegenstände“ keine verbleibende Menge haben. Das Zurücksetzen stellt die verbleibende Menge der „Normalen Gegenstände“ auf das Limit wieder her, während „Spezielle Gegenstände“ nicht mehr zurückgesetzt werden.\n\n<Title:Event-Bonus>\n1. Schutzherren, die bestimmte Erwecker oder Schicksräder besitzen (müssen nicht eingesetzt sein), erhalten zusätzliche Drop-Boni für alle drei Event-Währungen in den Stufenmissionsbelohnungen von „Umapatis Schätze“:\nErwecker „Caraboo“: Erwachen 0/1/2/3 oder höher, Bonus 20%/30%/40%/50%.\nSSR-Schicksrad „Honigfrucht der Lüge“: Stapelposition 0/1/2/3 oder höher, Bonus 20%/30%/40%/50%.\nSR-Schicksrad „Schöne Wahrheit“: Stapelposition 0/1/2/3 oder höher, Bonus 20%/30%/40%/50%.\n2. Mehrere „Event-Boni“ können gestapelt und gemeinsam berechnet werden.\n3. Bitte beachten: Erstabschluss-Belohnungen für Wahnsinnsmodus-Herausforderungen werden nicht vom „Event-Bonus“ beeinflusst."
  },
  Activity_145717_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_146540_ActivityName = {
    Text = "Gedenkgabe der Reise·Sternekapitel VI"
  },
  Activity_146540_ActivityPlot = {
    Text = "Eine Erinnerung archiviert, eine Reise in die Vergangenheit. Denke daran, Respekt zu zollen"
  },
  Activity_146541_ActivityName = {
    Text = "Hyperborea-Archiv"
  },
  Activity_146541_ActivityTips = {
    Text = "Eventregeln:\n1. Schließe Aufgaben ab, um Belohnungen im Hyperborea-Archiv einzufordern\n2. Das Hyperborea-Archiv bleibt dauerhaft zugänglich\n3. Schalte die Fortgeschrittene Chronik frei, um beim Abschließen von Aufgaben zusätzliche Belohnungen zu erhalten\nHinweis: Die aktivierte Fortgeschrittene Chronik gilt nur für dieses eine Archiv-Event."
  },
  Activity_147423_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_147423_ActivityPlot = {
    Text = "Nach dem Kauf kann „Tinct: Vespera“ <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_147424_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_147424_ActivityPlot = {
    Text = "Nach dem Kauf kann „Tinct: Vespera“\n<BlueQuality:Persönlichkeitsvertiefung +4 aktivieren und Übertriebene Verherrlichung freischalten>"
  },
  Activity_147425_ActivityName = {
    Text = "Temporärer Text"
  },
  Activity_147425_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des Events „Ursprung: Königliche Macht“ können Schutzherren vom System voreingestellte Teams, die Ursprung: Königliche Macht enthalten, verwenden, um bestimmte Level unbegrenzt oft zu erleben.\nBeim Erleben von Event-Leveln können keine Anpassungen an den Erweckern in der Teamaufstellung vorgenommen werden.\n<Title:Eventbelohnungen>\nNach dem erstmaligen Abschließen der Level-Herausforderung können Demo-Belohnungen auf der Event-Oberfläche eingefordert werden."
  },
  Activity_147426_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_148119_ActivityName = {
    Text = "Außerschulische Zeit"
  },
  Activity_148119_ActivityTips = {
    Text = "<Title:Eventübersicht>\n1. Nach dem Abschließen der vorgegebenen Archiv-Aufgaben können Schutzherren Belohnungen in „Nach der Schule“ einfordern.\n2. „Nach der Schule“ endet am 21. September um 9:00 Uhr.\n3. Schalte die „Fortgeschrittene Chronik“ frei, um beim Abschließen von Aufgaben zusätzliche Belohnungen zu erhalten.\n4. Bitte beachten: Die in diesem Event freigeschaltete „Fortgeschrittene Chronik“ gilt nur für dieses Event. Schutzherren, bitte geht verantwortungsvoll damit um."
  },
  Activity_148119_BannerText = {
    Text = "Spezielle Reiseaktivität zeitlich begrenzt geöffnet!"
  },
  Activity_148887_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_148888_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_148888_ActivityPlot = {
    Text = "Nach dem Kauf kann „Eidbrecher·Ogier\"\n<BlueQuality:Persönlichkeitsvertiefung +4 aktivieren und Übertriebene Verherrlichung freischalten>"
  },
  Activity_148889_ActivityName = {
    Text = "Trauerschattenritter"
  },
  Activity_148889_ActivityTips = {
    Text = "<Title:Ereignisregeln>\nSchutzherren können während des Ereignisses „Trauerschatten-Ritter“ ein voreingestelltes Team verwenden, das „Ogier: Eidgebunden“ enthält, um die Probestufe unbegrenzt oft zu erleben.\nWährend der Probestufe kann die Teamaufstellung nicht angepasst werden.\n<Title:Ereignisbelohnungen>\nNach dem ersten Abschluss der Probe können die Probebelohnungen in der Ereignisoberfläche abgeholt werden."
  },
  Activity_148890_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_148890_ActivityPlot = {
    Text = "Nach dem Kauf kann „Eidbrecher·Ogier\" <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_150852_ActivityName = {Text = "Der Maler"},
  Activity_150852_ActivityTips = {
    Text = "<Title:Aktivitätsregeln>\n·Während der Aktivität „Der Maler\" können Geheimnisträger ein System-Setup-Team, das Pickman enthält, unbegrenzt in den bestimmten Levels erleben.\n·Während des Erlebnisses der Aktivitätslevels kann das Erwecker in der Formation nicht angepasst werden.\n<Title:Aktivitätsbelohnung>\n·Nach dem erstmaligen Bestehen der Level-Herausforderung können Belohnungen im Aktivitätsbildschirm abgeholt werden."
  },
  Activity_150860_ActivityName = {Text = "Sumpfloch"},
  Activity_150860_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des Events „Schlammblüte\" können Schutzherren voreingestellte Systemteams mit Lily verwenden, um bestimmte Level unbegrenzt oft zu spielen.\nBeim Spielen der Event-Level können keine Änderungen an den Erweckten Körpern in der Teamaufstellung vorgenommen werden.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss einer Level-Herausforderung können Probebelohnungen in der Event-Oberfläche abgeholt werden."
  },
  Activity_151263_ActivityName = {
    Text = "In der Dunkelheit geboren"
  },
  Activity_151263_ActivityTips = {
    Text = "<Title:Ereignisübersicht>\n1. Nach Abschluss der vorgesehenen Archive-Aufgaben können Schutzherren Belohnungen in „In der Dunkelheit geboren“ abholen.\n2. „In der Dunkelheit geboren“ endet am 19. Oktober um 9:00 Uhr.\n3. Schalte „Fortgeschrittene Chronik“ frei, um beim Abschluss von Aufgaben zusätzliche Belohnungen zu beanspruchen.\n4. Bitte beachten: Die in diesem Ereignis freigeschaltete „Fortgeschrittene Chronik“ ist nur für dieses Ereignis gültig. Schutzherren, bitte konsumiert mit Bedacht."
  },
  Activity_151263_BannerText = {
    Text = "Spezielle Reiseaktivität zeitlich begrenzt geöffnet!"
  },
  Activity_151299_ActivityName = {
    Text = "Heimliche Hexenstunde"
  },
  Activity_151299_ActivityTips = {
    Text = "<Title:Heimliche Hexenstunde>\nDieses Archive-Ereignis enthält 8 Geschenkpakete; das erste Geschenkpaket kann kostenlos abgeholt werden.\nNach dem Kauf von „Heimliche Hexenstunde“ kannst du sofort das 2. Geschenkpaket abholen und die Pakete 3–8 nach bestimmten Wartezeiten freischalten.\nKaufe vor dem 19. Oktober um 9:00 Uhr, um zusätzlich das exklusive Avatarbild „Nicht anklopfen“ und „Einladung des Unstofflichen“ ×10 zu erhalten!\n„Heimliche Hexenstunde“ ist für begrenzte Zeit verfügbar; bitte schließe deinen Kauf vor dem 16. November um 9:00 Uhr ab. Nach dem Kauf wird die Endzeit des Archive-Ereignisses bis zum 23. November um 9:00 Uhr verlängert, sodass Schutzherren mehr Zeit haben, Belohnungen abzuholen!"
  },
  Activity_151299_BannerText = {
    Text = "Spezielle Reiseaktivität zeitlich begrenzt geöffnet!"
  },
  Activity_151848_ActivityName = {
    Text = "Die Krötenhexe"
  },
  Activity_151848_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des Events „Die Krötenhexe“ können Schutzherren mit einem vorgegebenen Team, zu dem Vivian gehört, unbegrenzt oft die Teststufe spielen.\nWährend der Teststufe kann die Teamaufstellung nicht geändert werden.\n<Title:Eventbelohnungen>\nNach dem erstmaligen Abschluss der Teststufe können die Testbelohnungen in der Eventoberfläche abgeholt werden."
  },
  Activity_151849_ActivityName = {
    Text = "Und dann gab es keines mehr"
  },
  Activity_151849_ActivityPlot = {
    Text = "In einem gemütlichen kleinen Baumhaus döst eine zurückgezogene Hexe in ihrem Kessel. Innerhalb dieses chaotischen Theaters ihres Geistes entfaltet sich ein ziemlich ungewöhnliches Stück."
  },
  Activity_151849_ActivityStageEndContent = {
    Text = "Die Aktivität ist beendet. Derzeit ist nur die Teilnahme am „Brodelnden Kessel“ möglich."
  },
  Activity_151849_ActivityTips = {
    Text = "<Title:Aktivitätsübersicht>\n1. Während der Aktivität können Schutzherren über den zeitlich begrenzten Modus „Krimiabend“ und die „Erfolge“ die Aktivitätswährungen „Schreckenskröten-Token“, „Blasskröten-Token“ und „Kröten-Schönheit-Token“ sammeln und damit im „Brodelnden Kessel“ Waren eintauschen, darunter das begrenzte SR-Schicksrad „Sie und ihr Baumloch“, Lumenkern, Unbefleckter Kern usw.\n2. Während der Aktivität ist „Bewusstseinsdrift: Die Tagebücher einer Prinzessin“ zeitlich begrenzt kostenlos freischaltbar. Wenn du die Aktivitätserfolge abschließt, erhältst du außerdem das begrenzte Aktivitäts-Profilbild „Im Namen des Silbernen Schlüssels: Vivian“!\n\n<Title:Aktivitätszeitraum>\n1. 19. Oktober, 09:00 – 16. November, 09:00 (GMT+8): Alle Aktivitäts-Gameplays können gespielt werden.\n2. 16. November, 09:00 – 23. November, 09:00: Nur der „Brodelnde Kessel“ und die Erfolge können gespielt werden.\n\n<Title:Krimiabend>\n1. „Krimiabend“ umfasst 7 Level; jeden Tag wird automatisch 1 Level freigeschaltet.\n2. Jede Herausforderung kostet „Menophin“ × 120. Bei erfolgreicher Herausforderung erhältst du Aktivitätswährung.\n3. Nach dem Abschließen eines Levels wird die Funktion „Reproduktion“ für dieses Level freigeschaltet. Beachte: Bei Verwendung der Funktion „Reproduktion“ kann keine Synchro-Rate erzielt werden.\n4. Du kannst unsere Alumni-Unterstützung nutzen, um Level leichter zu meistern.\n\n<Title:Brodelnder Kessel>\n1. Der „Brodelnde Kessel“ umfasst drei Shops mit folgenden Öffnungszeiten:\n·„Duell mit Doppelpistolen“: Geöffnet am 19. Oktober, 09:00.\n·„Wagnis des Märtyrers“: Geöffnet am 20. Oktober, 09:00.\n·„Romantischer Paartanz“: Geöffnet am 21. Oktober, 09:00.\n2. Bei jedem „Trank brauen“ werden „Schreckenskröten-Token“ / „Blasskröten-Token“ / „Kröten-Schönheit-Token“ × 750 verbraucht, und es werden zufällig fünf Gegenstandsbelohnungen aus dem „Brodelnden Kessel“ erhalten.\n3. Die Gegenstandsbelohnungen jedes „Brodelnden Kessels“ sind in „Spezielle Gegenstände“ und „Normale Gegenstände“ unterteilt. Beim Zurücksetzen kann die verbleibende Anzahl der Belohnungen für Spezielle Gegenstände auf das Maximum zurückgesetzt werden. Die genauen Regeln lauten:\n（1）Erste 2 Zurücksetzungen: Sobald keine „Speziellen Gegenstände“ mehr verbleiben, kann der Schutzherr zurücksetzen. Dabei werden die verbleibenden Mengen von „Speziellen Gegenständen“ und „Normalen Gegenständen“ auf das Maximum zurückgesetzt. Alternativ kann er mit „Trank brauen“ fortfahren; sobald auch keine „Normalen Gegenstände“ mehr verbleiben, muss zurückgesetzt werden, um weiter „Trank brauen“ zu können.\n（2）Ab dem 3. Zurücksetzen: Ein Zurücksetzen ist erst möglich, wenn keine „Normalen Gegenstände“ mehr verbleiben. Dabei werden die verbleibenden Mengen der „Normalen Gegenstände“ auf das Maximum zurückgesetzt; „Spezielle Gegenstände“ werden nicht mehr zurückgesetzt.\n\n<Title:Aktivitätsbonus>\n1. Schutzherren, die bestimmte Erwecker oder Schicksalsräder besitzen (ein Einsatz im Team ist nicht erforderlich), erhalten bei den Level-Missionsbelohnungen von „Krimiabend“ zusätzliche Bonus-Drops für „Schreckenskröten-Token“, „Blasskröten-Token“ und „Kröten-Schönheit-Token“. Die Boni im Einzelnen:\n·Erwecker „Vivian“: Erwachen 0/1/2/3 und höher, Bonus 20%/30%/40%/50%.\n·SSR-Schicksrad „Das Rätsel der Seherin“: Stapelposition 0/1/2/3 und höher, Bonus 20%/30%/40%/50%.\n·SR-Schicksrad „Sie und ihr Baumloch“: Stapelposition 0/1/2/3 und höher, Bonus 20%/30%/40%/50%.\n2. Die „Aktivitätsboni“ verschiedener Erwecker oder Schicksalsräder werden addiert.\n3. Eine Ausnahme bildet die Belohnung für die Erstdurchspielung des Wahnsinnsmodus: Sie wird nicht durch den „Aktivitätsbonus“ beeinflusst.\n\n<Title:Bewusstseinsdrift>\n1. Während der Aktivität kann „Die Tagebücher einer Prinzessin“ kostenlos freigeschaltet werden.\n2. Nach Ende der Aktivität bleibt der Ermittlungsfortschritt von „Die Tagebücher einer Prinzessin“ erhalten. Ermittlungsereignisse, die während der Aktivität nicht abgeschlossen wurden, können auch danach abgeschlossen werden, um die gleichen Ermittlungsbelohnungen wie während der Aktivität zu erhalten. Wurden „Die Tagebücher einer Prinzessin“ während der Aktivität nicht freigeschaltet, kann man sie nach Ende der Aktivität weiterhin durch den Verbrauch von „Realitätsanfang“ × 3 freischalten.\n3. Unabhängig davon, ob während der Aktivität oder nicht, erhältst du nach dem Abschließen von „Bewusstseinsdrift: Die Tagebücher einer Prinzessin“ die „Posse: Böses aus der Nacht“."
  },
  Activity_151849_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_151850_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_151850_ActivityPlot = {
    Text = "Nach dem Kauf kann „Vivian“ <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_151851_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_151852_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_151852_ActivityPlot = {
    Text = "Nach dem Kauf kann „Vivian“ Folgendes aktivieren\n<BlueQuality:Psyche-Schub +4, Übertriebene Verherrlichung freischalten>"
  },
  Activity_152045_ActivityName = {
    Text = "Sollte Ruhm verblassen"
  },
  Activity_152045_ActivityPlot = {
    Text = "Im Laufe der Zeitalter haben unzählige Dichter das Lob der Ritter besungen und ihre Geschichten zu traumhaften Balladen verwoben.\nDoch manchen wurde von Beginn ihrer Reise an das Recht verwehrt, überhaupt zu träumen."
  },
  Activity_152045_ActivityStageEndContent = {
    Text = "Das Ereignis ist beendet. Derzeit ist nur das „Händlerbündel\" verfügbar."
  },
  Activity_152045_ActivityTips = {
    Text = "<Title:Ereignisübersicht>\nWährend des Ereignisses können Schutzherren die Ereigniswährung „Antike Medaille\" über das zeitlich begrenzte Gameplay „Gralssuche\" und „Erfolge\" sammeln. „Antike Medaille\" kann im „Händlerbündel\" gegen großzügige Belohnungen eingetauscht werden, darunter das ereignisexklusive SR-Schicksrad „Von der Vergangenheit überschattet\", „Unbefleckter Kern\", „Lumenkern\", „Weisheitsstein Splitter\", „Mimetische Kristall\" und mehr.\nWährend des Ereignisses gewährt das Abschließen von Aufgaben in „Erfolge\" den ereignisexklusiven Avatar „Im Namen des Silbernen Schlüssels: Ogier: Eidgebunden\", das ereignisexklusive SR-Schicksrad „Von der Vergangenheit überschattet\", Silberkern und eine große Menge der Ereigniswährung „Antike Medaille\".\n\n<Title:Ereignisdauer>\n21. September, 9:00 Uhr – 19. Oktober, 9:00 Uhr (GMT+8): Alle Ereignisinhalte sind verfügbar.\n19. Oktober, 9:00 Uhr – 26. Oktober, 9:00 Uhr (GMT+8): Nur das „Händlerbündel\" und „Erfolge\" bleiben verfügbar; alle anderen Inhalte sind beendet und nicht mehr zugänglich.\n\n<Title:Gralssuche>\n„Gralssuche\" enthält 9 Stufen, von denen jeden Tag automatisch 1 Stufe freigeschaltet wird.\nJede Herausforderung verbraucht 120 Menophin. Das Herausfordern verschiedener Stufen bringt unterschiedliche Materialbeuten sowie die Ereigniswährung „Antike Medaille\" ein.\nDie Ereignisstufen in diesem Ereignis sind Materialstufen mit Direktkampf und können nach dem Abschließen reproduziert werden! Jede „Reproduktion\" verbraucht 120 Menophin.\nBitte beachten: Bei Nutzung der Funktion „Reproduktion\" kann keine Synchro-Rate erhalten werden.\n\n<Title:Ereignisbonus>\nSchutzherren, die bestimmte Erwecker oder Schicksräder besitzen (müssen nicht eingesetzt werden), können zusätzliche Beuteboni für „Antike Medaille\" bei Stufenmissionsbelohnungen der „Gralssuche\" (einschließlich Reproduktion) erhalten. Die genauen Boni lauten wie folgt: Erwecker „Ogier: Eidgebunden\": Erwachen 0/1/2/3 oder höher, Bonus 20 %/30 %/40 %/50 %. SSR-Schicksrad „Immer der Sonne zugewandt\": Stapelposition 0/1/2/3 oder höher, Bonus 20 %/30 %/40 %/50 %. SR-Schicksrad „Von der Vergangenheit überschattet\": Stapelposition 0/1/2/3 oder höher, Bonus 20 %/30 %/40 %/50 %.\n„Ereignisboni\" verschiedener Erwecker werden kumulativ berechnet.\nInsbesondere werden die Belohnungen für den erstmaligen Abschluss im Wahnsinnsmodus nicht vom „Ereignisbonus\" beeinflusst.\n\n<Title:Händlerbündel>\nDas „Händlerbündel\" ist nur vom 21. September, 9:00 Uhr bis zum 26. Oktober, 9:00 Uhr (GMT+8) verfügbar.\nNach dem 26. Oktober, 9:00 Uhr (GMT+8) werden alle verbleibenden, nicht eingetauschten „Antiken Medaillen\" zu einem Kurs von 40 Rosenskript pro Einheit umgewandelt. Schutzherren, bitte prüft eure Nachrichten."
  },
  Activity_152045_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_152381_ActivityName = {
    Text = "Temporärer Text"
  },
  Activity_152381_ActivityTips = {
    Text = "<Title: Vorläufiger Text>\n·Diese Zeitlich begrenzte Reise umfasst 8 Pakete. Das erste Paket kann kostenlos abgeholt werden, für die Pakete 2 bis 8 muss „Vorläufiger Text\" gekauft werden.\n·Nach dem Kauf von „Vorläufiger Text\" kann die Belohnung des 2. Pakets sofort abgeholt werden. Für die nachfolgenden Pakete muss jeweils eine bestimmte Zeit gewartet werden, bevor sie abgeholt werden können.\n·Wer „Vorläufiger Text\" vor dem 30. November um 9:00 Uhr kauft, erhält zusätzlich den exklusiven Avatar „Vorläufiger Text\" und 10 „Einladung des Unstofflichen\"!\n·Der Kauf von „Vorläufiger Text\" ist nur für begrenzte Zeit möglich. Nach Ablauf der Frist kann es nicht mehr gekauft werden. Bitte entscheidet vor dem 4. Januar um 9:00 Uhr, ob ihr es kaufen möchtet. Nach dem Kauf wird das Ende dieser Zeitlich begrenzten Reise auf den 11. Januar um 9:00 Uhr verschoben, damit alle Schutzherren mehr Zeit haben, ihre Belohnungen abzuholen!"
  },
  Activity_152381_BannerText = {
    Text = "Spezielle Reiseaktivität zeitlich begrenzt geöffnet!"
  },
  Activity_152738_ActivityName = {
    Text = "Temporärer Text"
  },
  Activity_152738_ActivityTips = {
    Text = "<Title:Eventregeln>\n·Während des Events „Vorläufiger Text\" können Schutzherren mit einem vom System vorgegebenen Team, das Tai Sui umfasst, beliebig oft bestimmte Level spielen.\n·Während des Spielens der Eventlevel kann die Formation der Erwecker nicht geändert werden.\n<Title:Eventbelohnungen>\n·Nach dem erstmaligen Abschluss einer Levelherausforderung können die Testbelohnungen auf der Eventseite abgeholt werden."
  },
  Activity_152813_ActivityName = {
    Text = "Temporärer Text"
  },
  Activity_152813_ActivityPlot = {
    Text = "Temporärer Text"
  },
  Activity_152813_ActivityStageEndContent = {
    Text = "Das Event ist beendet. Nur der „Taisui-Event-Tauschladen“ ist noch verfügbar."
  },
  Activity_152813_ActivityTips = {
    Text = "<Title:Eventübersicht>\n1、Während des Events können Schutzherren durch den zeitlich begrenzten Modus „Tai-Sui-Aktivität-Gameplay\" und „Erfolge\" die Eventwährung „Tai-Sui-Event-Token\" sammeln. Die „Tai-Sui-Event-Token\" können im „Tai-Sui-Event-Tauschgeschäft\" gegen großzügige Belohnungen eingetauscht werden, darunter das eventexklusive SR-Schicksrad „Tai-Sui-SR-Schicksrad\", der Unbefleckte Kern, der Lumenkern, Weisheitsstein Splitter, Mimetische Kristall und mehr.\n2、Schließt während des Events die Aufgaben unter „Erfolge\" ab, um den eventexklusiven Avatar „Im Namen des Silbernen Schlüssels: Tai Sui\", das eventexklusive SR-Schicksrad „Tai-Sui-SR-Schicksrad\", Silberkerne und zahlreiche „Tai-Sui-Event-Token\" zu erhalten.\n\n<Title:Eventzeitraum>\n1、Vom 25. Januar, 9:00 Uhr, bis zum 22. Februar, 9:00 Uhr (GMT+8), können alle Eventinhalte gespielt werden.\n2、Vom 22. Februar, 9:00 Uhr, bis zum 1. März, 9:00 Uhr (GMT+8), bleiben nur das „Tai-Sui-Event-Tauschgeschäft\" und „Erfolge\" verfügbar. Alle anderen Inhalte sind beendet und können nicht mehr gespielt werden.\n\n<Title: Vorläufiger Text>\n1、「Name des Tai-Sui-Event-Level-Eingangs\" umfasst 9 Level, von denen jeden Tag automatisch 1 freigeschaltet wird.\n2、Jede Herausforderung verbraucht „Menophin\" × 120. Für das Spielen verschiedener Level erhältst du unterschiedliche Materialdrops sowie „Tai-Sui-Event-Token\".\n3、Die Level dieses Events sind Materiallevel mit direkten Kämpfen. Nach Abschluss können sie reproduziert werden! Jede „Reproduktion\" verbraucht „Menophin\" × 120.\n4、Bitte beachte: Bei Verwendung der Funktion „Reproduktion\" erhältst du keine Synchro-Rate.\n\n<Title: Eventboni>\n1、Besitzen Schutzherren bestimmte Erwecker oder Schicksräder (sie müssen nicht in der Formation sein), erhalten sie zusätzliche Drops von „Tai-Sui-Event-Token\" als Belohnung für Levelaufgaben in „Name des Tai-Sui-Event-Level-Eingangs\" (auch bei der Reproduktion). Die Boni sind wie folgt:\n·Erwecker „Tai Sui\": Erwachen 0/1/2/3 und höher: Bonus von 20%/30%/40%/50%\n·SSR-Schicksrad „Tai-Sui-Spezialwaffe\": Stapelposition 0/1/2/3 und höher: Bonus von 20%/30%/40%/50%\n·SR-Schicksrad „Tai-Sui-SR-Schicksrad\": Stapelposition 0/1/2/3 und höher: Bonus von 20%/30%/40%/50%\n2、Die „Eventboni\" verschiedener Erwecker werden addiert.\n3、Beachte: Die Belohnung für den ersten Abschluss einer Herausforderung im Wahnsinnsmodus wird nicht durch „Eventboni\" beeinflusst.\n\n<Title: Hausiererbündel>\n1、Das „Tai-Sui-Event-Tauschgeschäft\" ist nur vom 25. Januar, 9:00 Uhr, bis zum 1. März, 9:00 Uhr (GMT+8), geöffnet.\n2、Nach dem 1. März, 9:00 Uhr (GMT+8), werden verbleibende, nicht eingetauschte „Tai-Sui-Event-Token\" im Verhältnis von 40 „Rosenskript\" pro Token zurückgenommen. Bitte prüft eure Post."
  },
  Activity_152813_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_152953_ActivityName = {
    Text = "Seelenanatomin"
  },
  Activity_152953_ActivityTips = {
    Text = "<Title:Eventübersicht>\n1. Nach Abschluss der vorgesehenen Archive-Aufgaben können Schutzherren im „Seelenanatomen“ Belohnungen abholen.\n2. „Seelenanatomen“ endet am 16. November um 9:00 Uhr.\n3. Schaltet die „Fortgeschrittene Chronik“ frei, um nach Abschluss von Aufgaben zusätzliche Belohnungen abzuholen.\n4. Bitte beachtet: Die in diesem Event freigeschaltete „Fortgeschrittene Chronik“ gilt nur für dieses Event. Schutzherren werden gebeten, sie mit Bedacht zu nutzen."
  },
  Activity_152953_BannerText = {
    Text = "Spezielle Reiseaktivität zeitlich begrenzt geöffnet!"
  },
  Activity_153012_ActivityName = {
    Text = "Die dunkle Seite der Leinwand·Klone"
  },
  Activity_153012_ActivityPlot = {
    Text = "Eine nukleare Explosion der Farben, ein Wahnsinn der Formen. \n Eine fast normale Leinwand, die mit blutigen Pinselstrichen bestrichen ist, \n unter dem Spachtel zittern die Seelen und flüstern auf der dunklen Seite der Leinwand. \n Die wahrhaftigste und vollkommenste Kunst verbirgt sich hinter dem Wahnsinn und der Absurdität, \n nur durch den Wahnsinn, der die Oberfläche zerreißt, kann man einen Blick auf die innere Seite der Welt werfen."
  },
  Activity_153012_ActivityStageEndContent = {
    Text = "Event beendet, nur Teilnahme an “Pickmans Atelier“ möglich"
  },
  Activity_153012_ActivityTips = {
    Text = "<Title:Eventübersicht>\n1. Während des Events können Schutzherren die Eventwährungen „Wahrheitinfektion“, „Traumfarbene“ und „Wahnsinnsinfektion“ im zeitlich begrenzten Spielmodus „Traumlandschaft-Karte“ und über „Erfolgsbelohnungen“ sammeln. Mit „Wahrheitinfektion“, „Traumfarbene“ und „Wahnsinnsinfektion“ könnt ihr im „Pickmans Atelier“ Gegenstände kaufen, darunter das exklusive Event-SR-Schicksrad „Pinsel des Verlangens“, Lumenkern, Unbefleckter Kern und mehr.\n2. Während des Events ist „Bewusstseinsdrift: Verzerrte Weltzeichnung“ zeitlich begrenzt kostenlos verfügbar. Schließt Eventerfolge ab, um außerdem den exklusiven Event-Avatar „Im Namen des Silbernen Schlüssels: Pickman“ zu erhalten!\n\n<Title:Eventdauer>\n1. Vom 2. November, 9:00 Uhr, bis zum 30. November, 9:00 Uhr (GMT+8), könnt ihr an allen Event-Spielmodi teilnehmen.\n2. Vom 30. November, 9:00 Uhr, bis zum 7. Dezember, 9:00 Uhr (GMT+8), sind nur „Pickmans Atelier“ und die Erfolgsbelohnungen verfügbar.\n\n<Title:Traumlandschaft-Karte>\n1. „Traumlandschaft-Karte“ umfasst 7 Level. Jeden Tag wird automatisch 1 Level freigeschaltet.\n2. Jede Herausforderung verbraucht 120 Menophin. Bei erfolgreichem Abschluss erhaltet ihr Eventwährungen.\n3. Nach Abschluss eines Levels wird dafür die Funktion „Reproduktion“ freigeschaltet. Bitte beachtet: Bei Verwendung der Funktion „Reproduktion“ erhaltet ihr keine Synchro-Rate.\n4. Ihr könnt die Unterstützung von Alumni nutzen, um die Level leichter abzuschließen.\n\n<Title:Pickmans Atelier>\n1. „Pickmans Atelier“ umfasst drei Läden, die zu folgenden Zeiten öffnen:\n „Wahres Atelier“: Öffnet am 2. November um 9:00 Uhr.\n „Phantasmales Atelier“: Öffnet am 3. November um 9:00 Uhr.\n „Wahnsinn Atelier“: Öffnet am 4. November um 9:00 Uhr.\n2. Jeder Tausch verbraucht 750 „Wahrheitinfektion“/„Traumfarbene“/„Wahnsinnsinfektion“ und gewährt zufällig fünf Gegenstandsbelohnungen aus dem Atelier.\n3. Die Gegenstandsbelohnungen in jedem Atelier sind in „Spezielle Gegenstände“ und „Normale Gegenstände“ unterteilt. Beim Zurücksetzen kann die verbleibende Anzahl an besonderen Gegenstandsbelohnungen wieder auf das Höchstlimit gesetzt werden. Es gelten folgende Regeln:\n(1) Bei den ersten zwei Zurücksetzungen können Schutzherren wählen, ob sie zurücksetzen möchten, sobald keine speziellen Gegenstände mehr übrig sind. Dadurch wird die verbleibende Anzahl sowohl der „Speziellen Gegenstände“ als auch der „Normalen Gegenstände“ wieder auf das Höchstlimit gesetzt. Alternativ können sie weiter tauschen. Sind keine normalen Gegenstände mehr übrig, muss zurückgesetzt werden, um weiter tauschen zu können.\n(2) Ab der dritten Zurücksetzung kann nur zurückgesetzt werden, wenn keine normalen Gegenstände mehr übrig sind. Dadurch wird die verbleibende Anzahl der normalen Gegenstände wieder auf das Höchstlimit gesetzt. Spezielle Gegenstände werden nicht mehr zurückgesetzt.\n\n<Title:Eventboni>\n1. Schutzherren, die bestimmte Erwecker oder Schicksräder besitzen (sie müssen nicht im Team eingesetzt werden), erhalten in den Aufgabenbelohnungen von „Traumlandschaft-Karte“ zusätzliche Dropboni auf „Wahrheitinfektion“, „Traumfarbene“ und „Wahnsinnsinfektion“. Die Boni im Einzelnen:\nErwecker „Pickman“: Erwachen 0/1/2/3 oder höher, Bonus 20 %/30 %/40 %/50 %.\nSSR-Schicksrad „Realismusparadoxon“: Stapelposition 0/1/2/3 oder höher, Bonus 20 %/30 %/40 %/50 %.\nSR-Schicksrad „Pinsel des Verlangens“: Stapelposition 0/1/2/3 oder höher, Bonus 20 %/30 %/40 %/50 %.\n2. Die „Eventboni“ verschiedener Erwecker oder Schicksräder werden addiert.\n3. Beachtet, dass die Erstabschlussbelohnungen im Wahnsinnsmodus nicht von den „Eventboni“ beeinflusst werden.\n\n<Title:Bewusstseinsdrift>\n1. Während des Events kann „Bewusstseinsdrift: Verzerrte Weltzeichnung“ kostenlos freigeschaltet werden.\n2. Nach Ende des Events bleibt der Ermittlungseinsatz-Fortschritt von „Bewusstseinsdrift: Verzerrte Weltzeichnung“ erhalten. Für Ermittlungsereignisse, die während des Events nicht abgeschlossen wurden, erhaltet ihr weiterhin dieselben Ermittlungsbelohnungen wie während des Events. Falls „Bewusstseinsdrift: Verzerrte Weltzeichnung“ während des Events nicht freigeschaltet wurde, kann sie auch danach noch durch den Verbrauch von 3 „Realitätsanfang“ freigeschaltet werden.\n3. Unabhängig davon, ob das Event noch läuft: Nach Abschluss von „Bewusstseinsdrift: Verzerrte Weltzeichnung“ erhaltet ihr „Posse: Farben der Illusion“."
  },
  Activity_153012_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_153013_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_153830_ActivityName = {
    Text = "Temporärer Text"
  },
  Activity_153830_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des Events „Ursprung: Königliche Macht“ können Schutzherren vom System voreingestellte Teams, die Ursprung: Königliche Macht enthalten, verwenden, um bestimmte Level unbegrenzt oft zu erleben.\nBeim Erleben von Event-Leveln können keine Anpassungen an den Erweckern in der Teamaufstellung vorgenommen werden.\n<Title:Eventbelohnungen>\nNach dem erstmaligen Abschließen der Level-Herausforderung können Demo-Belohnungen auf der Event-Oberfläche eingefordert werden."
  },
  Activity_153831_ActivityName = {
    Text = "Temporärer Text"
  },
  Activity_153831_ActivityPlot = {
    Text = "Temporärer Text"
  },
  Activity_153831_ActivityStageEndContent = {
    Text = "Event beendet, nur Teilnahme an „Temporärer Text\" möglich"
  },
  Activity_153831_ActivityTips = {
    Text = "<Title:Event-Übersicht>\nVorläufiger Text"
  },
  Activity_153831_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_153832_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_153832_ActivityPlot = {
    Text = "Nach dem Kauf kann „Tulu: Herrscher“ aktivieren\n<BlueQuality:Psyche-Woge +4>, wodurch Überverherrlichung freigeschaltet wird"
  },
  Activity_153833_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_153833_ActivityPlot = {
    Text = "Nach dem Kauf kann „Tulu: Herrscher“ <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_153980_ActivityName = {
    Text = "Bundle-Aktivität Erwecken Klone"
  },
  Activity_15788_ActivityName = {
    Text = "Alchemistische Ästhetik"
  },
  Activity_15788_ActivityTips = {
    Text = "Aktionsregeln:\n1. Während der „Alchemistische Ästhetik \"-Aktion erhalten Geheimnisträger nach Abschluss von „Gutscheinuntersuchung\" doppelte Belohnungen für bestimmte Materialien, bis zu 3 Mal täglich.\n2. Nicht genutzte doppelte Belohnungen werden am nächsten Tag um 9 Uhr(GMT+8) zurückgesetzt. Bitte rechtzeitig nutzen!"
  },
  Activity_15791_ActivityName = {
    Text = "Geistesblitz"
  },
  Activity_15791_ActivityTips = {
    Text = "Eventregeln:\n1. Während des „Geistesblitz \"-Events werden nach Abschluss der „Präparatveredelung\" durch den Schutzherrn einige Materialbelohnungen verdoppelt, bis zu 3-mal pro Tag.\n2. Nicht genutzte Verdopplungschancen des Tages werden am nächsten Tag um 9:00(GMT+8) zurückgesetzt, also denkt daran, sie rechtzeitig zu nutzen～"
  },
  Activity_15793_ActivityName = {
    Text = "Regenstadt Schatten"
  },
  Activity_15793_ActivityPlot = {
    Text = "Jede Regennacht wird von Enttäuschung und Einsamkeit begleitet.\nManche verlieren die Liebe, manche die Würde.\nUnd manche verlieren ihren Kopf."
  },
  Activity_15793_ActivityTips = {
    Text = "<Title:Teilnahmebedingungen>\nSchließe „Ermittlungseinsatz \" 2–9(Normal) ab, um teilzunehmen.\n<Title:Ermittlungsereignis>\nWährend des Eventzeitraums wird täglich ein neues Ermittlungsereignis in „Schatten der Regenstadt\" freigeschaltet. Schutzherren können Ermittlungen freischalten und durchführen, ohne Inventar zu verbrauchen. Nach Abschluss des Ermittlungsereignisses können Belohnungen wie Unbefleckter Kern, Ermittlungswappen und Schutzmeister-Erfahrung erhalten werden.\nNach Ende des Events bleibt der Ermittlungsfortschritt von „Schatten der Regenstadt \" erhalten. Schutzherren können im Sondereinsatzdokument Fusionsperlen verbrauchen, um nicht abgeschlossene Ermittlungen freizuschalten. Das Abschließen nicht abgeschlossener Ermittlungsereignisse während des Eventzeitraums gewährt ebenfalls Belohnungen, die mit denen während des Events übereinstimmen.<Title:Zeitlich begrenzte Belohnungen>\nWährend des Events sind zeitlich begrenzte Belohnungen verfügbar. Schutzherren können Unbefleckter Kern, Stein der Weisen und Silber erhalten, nachdem sie „Schatten der Regenstadt\"(Normalmodus) abgeschlossen und die Ermittlungsereignisse von „Schatten der Regenstadt \" beendet haben! Zeitlich begrenzte Belohnungen sind nur während des Eventzeitraums verfügbar und können nach Ende des Events nicht mehr abgeschlossen oder eingefordert werden."
  },
  Activity_15793_UnlockConditionExplanation = {
    Text = "Abgeschlossen „Operation\" 2-9·hart zur Freischaltung"
  },
  Activity_15797_ActivityName = {
    Text = "Schlafender Herrscher"
  },
  Activity_15797_ActivityTips = {
    Text = "<Title:Event–Regeln>\nWährend des Events „Schlafender Herrscher\" können Schutzherren die vom System voreingestellten Formationen mit Tulu verwenden, um die vorgesehenen Level unbegrenzt oft zu spielen.\nBeim Spielen der Event–Level können die Erweckten Körper in der Formation nicht angepasst werden.\n<Title:Event–Belohnungen>\nNach dem erstmaligen erfolgreichen Abschluss der Level–Herausforderung können Probebelohnungen auf der Event–Oberfläche abgeholt werden."
  },
  Activity_15805_ActivityName = {
    Text = "Nebelstadt Chronik"
  },
  Activity_15805_ActivityTips = {
    Text = "Eventregeln:\n1. Schließe Aufgaben ab, um Belohnungen in Nebelstadt Chronik zu erhalten\n2. Nebelstadt Chronik bleibt dauerhaft zugänglich\n3. Schalte Fortgeschrittene Chronik frei, um bei Aufgabenabschluss zusätzliche Belohnungen zu erhalten\nHinweis: Die aktivierte Fortgeschrittene Chronik gilt nur für dieses eine Chronik-Event."
  },
  Activity_15809_ActivityName = {
    Text = "Sternenspross (abgelaufen)"
  },
  Activity_15809_ActivityTips = {
    Text = "Aktionsregeln:\nGeheimnisträger können nach Abschluss bestimmter Aufgaben Belohnungen im „Sternenspross\" erhalten"
  },
  Activity_15818_ActivityName = {
    Text = "Bildhauer (abgelaufen)"
  },
  Activity_15818_ActivityTips = {
    Text = "Aktionsregeln:\nGeheimnisträger können nach Abschluss bestimmter Aufgaben Belohnungen im „Bildhauer\" erhalten"
  },
  Activity_15821_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_15821_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_15825_ActivityName = {
    Text = "Unbenannte Gedichte (abgelaufen)"
  },
  Activity_15825_ActivityTips = {
    Text = "Aktionsregeln:\nGeheimnisträger können nach Abschluss bestimmter Aufgaben Belohnungen im „Namenloses Epos\" erhalten"
  },
  Activity_15828_ActivityName = {
    Text = "Einschulung"
  },
  Activity_15828_ActivityTips = {
    Text = "\nEventregeln:\n1. Schutzherren können in „Einschulung\" Belohnungen erhalten, wenn ihr Schutzmeister-Level 5/15/25/35/45/55 erreicht. \n2. Schutzmeister-Erfahrung kann durch das Abschließen von Hauptgeschichts- und Zwischenspiel-Stufen erhalten werden."
  },
  Activity_20344_ActivityName = {
    Text = "Erstes Treffen im Dunkeln"
  },
  Activity_20344_ActivityTips = {
    Text = "Eventregeln:\n1. Schließe Aufgaben ab, um Belohnungen in Erstes Treffen im Dunkeln zu erhalten\n2. Erstes Treffen im Dunkeln bleibt dauerhaft zugänglich"
  },
  Activity_20683_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_20683_ActivityTips = {
    Text = "Aktivitätsregeln:\n1. Während der Aktivität „Erhöhung und Darstellung \" erhalten Hüter entsprechende Materialbelohnungen, welche sich nach dem Abschluss der „Dimensionen Erinnerungen\" verdoppeln, bis zu 3 Mal täglich.\n2. Nicht genutzte doppelte Belohnungen werden am folgenden Tag um 9 Uhr(GMT+8) zurückgesetzt, bitte denkt daran, sie rechtzeitig zu nutzen!~"
  },
  Activity_20684_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_20684_ActivityTips = {
    Text = "Aktivitätsregeln:\n1. Während der „Starken Spezialausbildung \" wird die Materialbelohnung für Hüter, die die „Schwarze Kehle\" durchspielen, teilweise verdoppelt, bis zu 3 Mal täglich. \n2. Unbenutzte doppelte Belohnungsschancen des Tages werden um 9 Uhr(GMT+8) am nächsten Tag zurückgesetzt. Bitte denken Sie daran, rechtzeitig zu verwenden!"
  },
  Activity_20685_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_20685_ActivityTips = {
    Text = "Eventregeln:\n1. Während des „Aufstiegsszene \"-Events werden nach Abschluss des „Organisches Residuum\" durch den Schutzherrn einige Materialbelohnungen verdoppelt, bis zu 3-mal pro Tag.\n2. Nicht genutzte Verdopplungschancen des Tages werden am nächsten Tag um 9:00(GMT+8) zurückgesetzt, also denkt daran, sie rechtzeitig zu nutzen～"
  },
  Activity_20686_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_20686_ActivityTips = {
    Text = "Aktivitätsregeln:\n1. Während der „Starken Spezialausbildung \" wird die Materialbelohnung für Hüter, die die „Ruine von Bonape\" durchspielen, teilweise verdoppelt, bis zu 3 Mal täglich. \n2. Unbenutzte doppelte Belohnungsschancen des Tages werden um 9 Uhr(GMT+8) am nächsten Tag zurückgesetzt. Bitte denken Sie daran, rechtzeitig zu verwenden!"
  },
  Activity_20687_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_20687_ActivityTips = {
    Text = "Aktivitätsregeln:\n1. Während der „Starken Spezialausbildung \" wird die Materialbelohnung für Hüter, die die „Chaosgruppe\" durchspielen, teilweise verdoppelt, bis zu 3 Mal täglich. \n2. Unbenutzte doppelte Belohnungsschancen des Tages werden um 9 Uhr(GMT+8) am nächsten Tag zurückgesetzt. Bitte denken Sie daran, rechtzeitig zu verwenden!"
  },
  Activity_20688_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_20688_ActivityTips = {
    Text = "Aktivitätsregeln:\n1. Während der „Starken Spezialausbildung \" wird die Materialbelohnung für Hüter, die die „Wurmgrube\" durchspielen, teilweise verdoppelt, bis zu 3 Mal täglich. \n2. Unbenutzte doppelte Belohnungsschancen des Tages werden um 9 Uhr(GMT+8) am nächsten Tag zurückgesetzt. Bitte denken Sie daran, rechtzeitig zu verwenden!"
  },
  Activity_20689_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_20689_ActivityTips = {
    Text = "Eventregeln:\n1. Während des „Aufstiegsszene \"-Events werden nach Abschluss des „Meerestiefenresiduum\" durch den Schutzherrn einige Materialbelohnungen verdoppelt, bis zu 3-mal pro Tag.\n2. Nicht genutzte Verdopplungschancen des Tages werden am nächsten Tag um 9:00(GMT+8) zurückgesetzt, also denkt daran, sie rechtzeitig zu nutzen～"
  },
  Activity_20690_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_20690_ActivityTips = {
    Text = "Eventregeln:\n1. Während des „Aufstiegsszene \"-Events werden nach Abschluss des „trübes Nachbild\" durch den Schutzherrn einige Materialbelohnungen verdoppelt, bis zu 3-mal pro Tag.\n2. Nicht genutzte Verdopplungschancen des Tages werden am nächsten Tag um 9:00(GMT+8) zurückgesetzt, also denkt daran, sie rechtzeitig zu nutzen～"
  },
  Activity_20691_ActivityName = {
    Text = "Schädeljägerin"
  },
  Activity_20691_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des „Kopfjägerin\"-Events können Schutzherren voreingestellte Systemteams mit Daffodil verwenden, um bestimmte Level unbegrenzt zu erleben.\nBeim Erleben der Event-Level sind Änderungen an den Erweckten Körpern in der Teamaufstellung nicht erlaubt.\n<Title:Event-Belohnungen>\nNach dem erstmaligen erfolgreichen Abschluss der Level-Herausforderung können Spieler Probebelohnungen in der Event-Oberfläche erhalten."
  },
  Activity_21502_ActivityName = {
    Text = "Meerestapfer"
  },
  Activity_21502_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des „Meerestapfer\"-Events können Schutzherren voreingestellte Systemteams mit Miryam verwenden, um bestimmte Level unbegrenzt zu erleben.\nBeim Erleben der Event-Level sind Änderungen an den Erweckten Körpern in der Teamaufstellung nicht erlaubt.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss der Level-Herausforderung können Spieler Probebelohnungen in der Event-Oberfläche abholen."
  },
  Activity_21781_ActivityName = {
    Text = "Selbst gewähltes Studium"
  },
  Activity_21781_ActivityPlot = {
    Text = "Schließe Aufgaben ab, erhalte 1 SSR „Grenzgebietstudium\" Erweckten Körper oder „Drehender Aspekt\" Schicksrad!"
  },
  Activity_21781_ActivityTips = {
    Text = "Eventregeln:\n1. Das Ansammeln von 50 Erweckungen, 3 Tage Anmeldung und 7 Tage Anmeldung gewähren „Protoparadies\"-Belohnungen. „Protoparadies\" kann unter „Vorräte: Verbrauchsgüter\" verwendet werden. Bei Verwendung kannst du 1 bestimmten Erweckten Körper aus „Grenzgebietstudium\" zur Erweckung auswählen.\n2. Das Ansammeln von 300 Erweckungen, 1000 Erweckungen und 30 Tage Anmeldung gewähren „Drehbuch\"-Belohnungen. „Drehbuch\" kann unter „Vorräte: Verbrauchsgüter\" verwendet werden. Bei Verwendung kannst du 1 bestimmtes Schicksrad aus „Drehender Aspekt\" erhalten."
  },
  Activity_22367_ActivityName = {
    Text = "Geistesblitz"
  },
  Activity_22367_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Geistesblitz \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Präparatveredelung\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23671_ActivityName = {
    Text = "Tiefseetauchspiel"
  },
  Activity_23671_ActivityPlot = {
    Text = "Aktivitätszeitraum verdoppelt die Erfahrungen des Hüters, die durch „phantasmaler Sturzflug\" und „Traphase\" erhalten werden, mit einer täglichen Obergrenze von 480 Punkten"
  },
  Activity_23671_ActivityTips = {
    Text = "Aktivitätsregeln:\n1. Während der „Tiefen Durchspiel \" wird die Hütererfahrung, die durch „Phantasmale Sturzflug\" und „Traphase \" erworben wird, verdoppelt, mit einer täglichen Obergrenze von 480 Punkten. Wenn gleichzeitig die Kernforschungsprojekte freigeschaltet sind, wird die gemeldete Hütererfahrung nochmals verdoppelt, die Obergrenze bleibt bei 480 Punkten. \n2. Unbenutzte doppelte Hütererfahrungen des Tages werden um 9 Uhr(GMT+8) am nächsten Tag zurückgesetzt, denken Sie daran, rechtzeitig zu verwenden!"
  },
  Activity_23693_ActivityName = {
    Text = "Blasser Nachkomme"
  },
  Activity_23693_ActivityPlot = {
    Text = "Der Legende nach existiert unter Lentiniën eine einzige Tür.\nSie führt in das Reich der Ascheherrin..."
  },
  Activity_23693_ActivityTips = {
    Text = "<Title:Teilnahmebedingungen>\nDie Teilnahme ist nach Abschluss des Normalmodus der Bewusstseinsdrift „Des Ritters Wunsch„ möglich.\n<Title:Ermittlungsereignisse>\nWährend des Eventzeitraums wird täglich ein neues Ermittlungsereignis in „Blasser Nachkomme„ freigeschaltet. Schutzherren können Ermittlungen freischalten und durchführen, ohne Inventar zu verbrauchen, und der Abschluss von Ermittlungsereignissen gewährt Belohnungen wie Unbefleckter Kern, Ermittlungswappen und Schutzmeister-Erfahrung.\nNach Ende des Events bleibt der Ermittlungsfortschritt in „Blasser Nachkomme„ erhalten. Schutzherren können in der Bewusstseinsdrift Fusionsperlen verbrauchen, um gesperrte Ermittlungen freizuschalten, und das Abschließen nicht abgeschlossener Ermittlungsereignisse während des Eventzeitraums gewährt ebenfalls Ermittlungsbelohnungen, die mit denen während des Events übereinstimmen.<Title:Zeitlich begrenzte Belohnungen>\nWährend des Eventzeitraums sind zeitlich begrenzte Belohnungen verfügbar. Schutzherren können die Belohnungen Schwarzes Schloss und Silber erhalten, nachdem sie den Normalmodus von „Blasser Nachkomme„ abgeschlossen und dessen Ermittlungsereignisse beendet haben! Zeitlich begrenzte Belohnungen sind nur während des Events verfügbar und können nach dessen Ende nicht mehr abgeschlossen oder eingefordert werden."
  },
  Activity_23693_UnlockConditionExplanation = {
    Text = "Bewusstseinsdrift „Wunsch des Ritters\" abgeschlossen"
  },
  Activity_23723_ActivityName = {
    Text = "Sturm im Anzug"
  },
  Activity_23723_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events ist Ermittlungseinsatz Kapitel 5 vorübergehend geschlossen. Die Posse „Ewige Besessenheit \" kann vorübergehend durch Abschluss von Ermittlungseinsatz Kapitel 4 erhalten werden.\n2. Nach Ende des Events wird Ermittlungseinsatz Kapitel 5 wieder geöffnet, und die Posse „Ewige Besessenheit\" erfordert erneut den Abschluss von Ermittlungseinsatz Kapitel 5.\n3. Zusätzlich bleiben alle zuvor verdienten Kapitel-5-Erreichungsbelohnungen, Level-Erfolge, Erkundungsbelohnungen und Abschlussbelohnungen erhalten. Bei der Wiedereröffnung(derzeit geplant für den 27. Dezember) wird der abgeschlossene Fortschritt so weit wie möglich übernommen, sodass nichts wiederholt werden muss."
  },
  Activity_23870_ActivityName = {
    Text = "Phasenanalyse"
  },
  Activity_23870_ActivityTips = {
    Text = "Eventregeln:\n1. Schließe während des Events Eventmissionen ab, um Belohnungen zu erhalten.\n2. Nach dem Ende des Events können nicht abgeholte Eventbelohnungen nicht mehr beansprucht werden. Hüter, bitte denkt daran, sie rechtzeitig abzuholen～"
  },
  Activity_23936_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_23936_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Aufstiegsszene \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Meerestiefenresiduum\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23937_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_23937_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Materialbelohnung von 50 %(ausgenommen Schutzmeister-Erfahrung und Rosenskript), wenn sie in „Chaos-Schwarm\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23938_ActivityName = {
    Text = "Tiefseetauchspiel"
  },
  Activity_23938_ActivityPlot = {
    Text = "Aktivitätszeitraum verdoppelt die Erfahrungen des Hüters, die durch „phantasmaler Sturzflug\" und „Traphase\" erhalten werden, mit einer täglichen Obergrenze von 480 Punkten"
  },
  Activity_23938_ActivityTips = {
    Text = "Aktivitätsregeln:\n1. Während der „Tiefen Durchspiel \" wird die Hütererfahrung, die durch „Phantasmale Sturzflug\" und „Traphase \" erworben wird, verdoppelt, mit einer täglichen Obergrenze von 480 Punkten. Wenn gleichzeitig die Kernforschungsprojekte freigeschaltet sind, wird die gemeldete Hütererfahrung nochmals verdoppelt, die Obergrenze bleibt bei 480 Punkten. \n2. Unbenutzte doppelte Hütererfahrungen des Tages werden um 9 Uhr(GMT+8) am nächsten Tag zurückgesetzt, denken Sie daran, rechtzeitig zu verwenden!"
  },
  Activity_23939_ActivityName = {
    Text = "Tiefseetauchspiel"
  },
  Activity_23939_ActivityPlot = {
    Text = "Aktivitätszeitraum verdoppelt die Erfahrungen des Hüters, die durch „phantasmaler Sturzflug\" und „Traphase\" erhalten werden, mit einer täglichen Obergrenze von 480 Punkten"
  },
  Activity_23939_ActivityTips = {
    Text = "Aktivitätsregeln:\n1. Während der „Tiefen Durchspiel \" wird die Hütererfahrung, die durch „Phantasmale Sturzflug\" und „Traphase \" erworben wird, verdoppelt, mit einer täglichen Obergrenze von 480 Punkten. Wenn gleichzeitig die Kernforschungsprojekte freigeschaltet sind, wird die gemeldete Hütererfahrung nochmals verdoppelt, die Obergrenze bleibt bei 480 Punkten. \n2. Unbenutzte doppelte Hütererfahrungen des Tages werden um 9 Uhr(GMT+8) am nächsten Tag zurückgesetzt, denken Sie daran, rechtzeitig zu verwenden!"
  },
  Activity_23940_ActivityName = {
    Text = "Geistesblitz"
  },
  Activity_23940_ActivityTips = {
    Text = "Eventregeln:\n1. Während des „Geistesblitz \"-Events werden nach Abschluss der „Präparatveredelung\" durch den Schutzherrn einige Materialbelohnungen verdoppelt, bis zu 3-mal pro Tag.\n2. Nicht genutzte Verdopplungschancen des Tages werden am nächsten Tag um 9:00(GMT+8) zurückgesetzt, also denkt daran, sie rechtzeitig zu nutzen～"
  },
  Activity_23941_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_23941_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Materialbelohnung von 50 %(ausgenommen Schutzmeister-Erfahrung und Rosenskript), wenn sie in „Schwarzschild-Raumzeit\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23942_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_23942_ActivityTips = {
    Text = "Aktivitätsregeln:\n1. Während der „Starken Spezialausbildung \" wird die Materialbelohnung für Hüter, die die „Wurmgrube\" durchspielen, teilweise verdoppelt, bis zu 3 Mal täglich. \n2. Unbenutzte doppelte Belohnungsschancen des Tages werden um 9 Uhr(GMT+8) am nächsten Tag zurückgesetzt. Bitte denken Sie daran, rechtzeitig zu verwenden!"
  },
  Activity_23943_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_23943_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Aufstiegsszene \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Dimensionsresiduum\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23944_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_23944_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Aufstiegsszene \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Organisches Residuum\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23945_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_23945_ActivityTips = {
    Text = "Eventregeln:\n1. Während des „Aufstiegsszene \"-Events werden nach Abschluss des „trübes Nachbild\" durch den Schutzherrn einige Materialbelohnungen verdoppelt, bis zu 3-mal pro Tag.\n2. Nicht genutzte Verdopplungschancen des Tages werden am nächsten Tag um 9:00(GMT+8) zurückgesetzt, also denkt daran, sie rechtzeitig zu nutzen～"
  },
  Activity_23946_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_23946_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Aufstiegsszene \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Dimensionsresiduum\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23947_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_23947_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Ruinen von Ponape\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23948_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_23948_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Chaos-Schwarm\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23949_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_23949_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Aufstiegsszene \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „trübes Nachbild\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23950_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_23950_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Aufstiegsszene \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Meerestiefenresiduum\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23951_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_23951_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Chaos-Schwarm\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23953_ActivityName = {
    Text = "Tiefseetauchspiel"
  },
  Activity_23953_ActivityPlot = {
    Text = "Aktivitätszeitraum verdoppelt die Erfahrungen des Hüters, die durch „phantasmaler Sturzflug\" und „Traphase\" erhalten werden, mit einer täglichen Obergrenze von 480 Punkten"
  },
  Activity_23953_ActivityTips = {
    Text = "Aktivitätsregeln:\n1. Während der „Tiefen Durchspiel \" wird die Hütererfahrung, die durch „Phantasmale Sturzflug\" und „Traphase \" erworben wird, verdoppelt, mit einer täglichen Obergrenze von 480 Punkten. Wenn gleichzeitig die Kernforschungsprojekte freigeschaltet sind, wird die gemeldete Hütererfahrung nochmals verdoppelt, die Obergrenze bleibt bei 480 Punkten. \n2. Unbenutzte doppelte Hütererfahrungen des Tages werden um 9 Uhr(GMT+8) am nächsten Tag zurückgesetzt, denken Sie daran, rechtzeitig zu verwenden!"
  },
  Activity_23954_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_23954_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Chaos-Schwarm\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23955_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_23955_ActivityTips = {
    Text = "Aktivitätsregeln:\n1. Während der Aktivität „Erhöhung und Darstellung \" erhalten Hüter zusätzlich 50% Materialbelohnung(außer Erfahrungen des Hüters und Goldene Rose), ohne Begrenzung der Anzahl pro Tag, beim Untersuchungen oder der Wiederherstellung der „Ozean Erinnerungen\""
  },
  Activity_23956_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_23956_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Ruinen von Ponape\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23957_ActivityName = {
    Text = "Geistesblitz"
  },
  Activity_23957_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Geistesblitz \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Präparatveredelung\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23958_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_23958_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Aufstiegsszene \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Organisches Residuum\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23959_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_23959_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Schwarzschild-Raumzeit\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23960_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_23960_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Ruinen von Ponape\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23961_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_23961_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Chaos-Schwarm\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23962_ActivityName = {
    Text = "Geistesblitz"
  },
  Activity_23962_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Geistesblitz \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Präparatveredelung\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23963_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_23963_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Aufstiegsszene \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Meerestiefenresiduum\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23964_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_23964_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Aufstiegsszene \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Dimensionsresiduum\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23965_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_23965_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Chaos-Schwarm\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23966_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_23966_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Aufstiegsszene \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Dimensionsresiduum\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23967_ActivityName = {
    Text = "Tiefseetauchspiel"
  },
  Activity_23967_ActivityPlot = {
    Text = "Aktivitätszeitraum verdoppelt die Erfahrungen des Hüters, die durch „phantasmaler Sturzflug\" und „Traphase\" erhalten werden, mit einer täglichen Obergrenze von 480 Punkten"
  },
  Activity_23967_ActivityTips = {
    Text = "Aktivitätsregeln:\n1. Während der „Tiefen Durchspiel \" wird die Hütererfahrung, die durch „Phantasmale Sturzflug\" und „Traphase \" erworben wird, verdoppelt, mit einer täglichen Obergrenze von 480 Punkten. Wenn gleichzeitig die Kernforschungsprojekte freigeschaltet sind, wird die gemeldete Hütererfahrung nochmals verdoppelt, die Obergrenze bleibt bei 480 Punkten. \n2. Unbenutzte doppelte Hütererfahrungen des Tages werden um 9 Uhr(GMT+8) am nächsten Tag zurückgesetzt, denken Sie daran, rechtzeitig zu verwenden!"
  },
  Activity_23968_ActivityName = {
    Text = "Geistesblitz"
  },
  Activity_23968_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Geistesblitz \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Präparatveredelung\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23969_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_23969_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Schwarzschild-Raumzeit\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23970_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_23970_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Aufstiegsszene \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Meerestiefenresiduum\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23971_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_23971_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Aufstiegsszene \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Dimensionsresiduum\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23972_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_23972_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Wurmnest\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23973_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_23973_ActivityTips = {
    Text = "Aktivitätsregeln:\n1. Während der Aktivität „Erhöhung und Darstellung \" erhalten Hüter zusätzlich 50% Materialbelohnung(außer Erfahrungen des Hüters und Goldene Rose), ohne Begrenzung der Anzahl pro Tag, beim Untersuchungen oder der Wiederherstellung der „trüben Erinnerungen\""
  },
  Activity_23974_ActivityName = {
    Text = "Geistesblitz"
  },
  Activity_23974_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Geistesblitz \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Präparatveredelung\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23975_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_23975_ActivityTips = {
    Text = "Eventregeln:\n1. Während des „Aufstiegsszene \"-Events werden nach Abschluss des „Organisches Residuum\" durch den Schutzherrn einige Materialbelohnungen verdoppelt, bis zu 3-mal pro Tag.\n2. Nicht genutzte Verdopplungschancen des Tages werden am nächsten Tag um 9:00(GMT+8) zurückgesetzt, also denkt daran, sie rechtzeitig zu nutzen～"
  },
  Activity_23976_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_23976_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Aufstiegsszene \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Meerestiefenresiduum\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23977_ActivityName = {
    Text = "Alchemistische Ästhetik"
  },
  Activity_23977_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Alchemieästhetik \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Goldgutschein-Suche\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23978_ActivityName = {
    Text = "Geistesblitz"
  },
  Activity_23978_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Geistesblitz \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Präparatveredelung\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23979_ActivityName = {
    Text = "Alchemistische Ästhetik"
  },
  Activity_23979_ActivityTips = {
    Text = "Aktionsregeln:\n1. Während der „Alchemistische Ästhetik \"-Aktion erhalten Geheimnisträger nach Abschluss von „Gutscheinuntersuchung\" doppelte Belohnungen für bestimmte Materialien, bis zu 3 Mal täglich.\n2. Nicht genutzte doppelte Belohnungen werden am nächsten Tag um 9 Uhr(GMT+8) zurückgesetzt. Bitte rechtzeitig nutzen!"
  },
  Activity_23980_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_23980_ActivityTips = {
    Text = "Aktivitätsregeln:\n1. Während der „Starken Spezialausbildung \" wird die Materialbelohnung für Hüter, die die „Chaosgruppe\" durchspielen, teilweise verdoppelt, bis zu 3 Mal täglich. \n2. Unbenutzte doppelte Belohnungsschancen des Tages werden um 9 Uhr(GMT+8) am nächsten Tag zurückgesetzt. Bitte denken Sie daran, rechtzeitig zu verwenden!"
  },
  Activity_23981_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_23981_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Aufstiegsszene \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Dimensionsresiduum\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23982_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_23982_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Wurmnest\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23983_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_23983_ActivityTips = {
    Text = "Aktivitätsregeln:\n1. Während der Aktivität „Erhöhung und Darstellung \" erhalten Hüter entsprechende Materialbelohnungen, welche sich nach dem Abschluss der „Dimensionen Erinnerungen\" verdoppeln, bis zu 3 Mal täglich.\n2. Nicht genutzte doppelte Belohnungen werden am folgenden Tag um 9 Uhr(GMT+8) zurückgesetzt, bitte denkt daran, sie rechtzeitig zu nutzen!~"
  },
  Activity_23984_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_23984_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Wurmnest\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23985_ActivityName = {
    Text = "Geistesblitz"
  },
  Activity_23985_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Geistesblitz \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Präparatveredelung\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23986_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_23986_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Aufstiegsszene \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „trübes Nachbild\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23987_ActivityName = {
    Text = "Geistesblitz"
  },
  Activity_23987_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Geistesblitz \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Präparatveredelung\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23988_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_23988_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Aufstiegsszene \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „trübes Nachbild\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23989_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_23989_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Wurmnest\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23990_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_23990_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Schwarzschild-Raumzeit\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23991_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_23991_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Wurmnest\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23992_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_23992_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Aufstiegsszene \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Meerestiefenresiduum\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23993_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_23993_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Aufstiegsszene \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Organisches Residuum\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23994_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_23994_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Chaos-Schwarm\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23995_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_23995_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Schwarzschild-Raumzeit\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23996_ActivityName = {
    Text = "Tiefseetauchspiel"
  },
  Activity_23996_ActivityPlot = {
    Text = "Aktivitätszeitraum verdoppelt die Erfahrungen des Hüters, die durch „phantasmaler Sturzflug\" und „Traphase\" erhalten werden, mit einer täglichen Obergrenze von 480 Punkten"
  },
  Activity_23996_ActivityTips = {
    Text = "Aktivitätsregeln:\n1. Während der „Tiefen Durchspiel \" wird die Hütererfahrung, die durch „Phantasmale Sturzflug\" und „Traphase \" erworben wird, verdoppelt, mit einer täglichen Obergrenze von 480 Punkten. Wenn gleichzeitig die Kernforschungsprojekte freigeschaltet sind, wird die gemeldete Hütererfahrung nochmals verdoppelt, die Obergrenze bleibt bei 480 Punkten. \n2. Unbenutzte doppelte Hütererfahrungen des Tages werden um 9 Uhr(GMT+8) am nächsten Tag zurückgesetzt, denken Sie daran, rechtzeitig zu verwenden!"
  },
  Activity_23997_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_23997_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Ruinen von Ponape\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23998_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_23998_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Aufstiegsszene \" erhalten Schutzherren eine zusätzliche Materialbelohnung von 50 %(ausgenommen Schutzmeister-Erfahrung und Rosenskript), wenn sie in „Organisches Residuum\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_23999_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_23999_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Schwarzschild-Raumzeit\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24000_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_24000_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Aufstiegsszene \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Meerestiefenresiduum\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24001_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_24001_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Chaos-Schwarm\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24002_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_24002_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Aufstiegsszene \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Organisches Residuum\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24003_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_24003_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Wurmnest\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24004_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_24004_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Aufstiegsszene \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Dimensionsresiduum\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24005_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_24005_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Schwarzschild-Raumzeit\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24006_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_24006_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Ruinen von Ponape\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24007_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_24007_ActivityTips = {
    Text = "Aktivitätsregeln:\n1. Während der „Starken Spezialausbildung \" wird die Materialbelohnung für Hüter, die die „Ruine von Bonape\" durchspielen, teilweise verdoppelt, bis zu 3 Mal täglich. \n2. Unbenutzte doppelte Belohnungsschancen des Tages werden um 9 Uhr(GMT+8) am nächsten Tag zurückgesetzt. Bitte denken Sie daran, rechtzeitig zu verwenden!"
  },
  Activity_24009_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_24009_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Aufstiegsszene \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Organisches Residuum\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24010_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_24010_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Aufstiegsszene \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „trübes Nachbild\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24011_ActivityName = {
    Text = "Geistesblitz"
  },
  Activity_24011_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Geistesblitz \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Präparatveredelung\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24012_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_24012_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Aufstiegsszene \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Organisches Residuum\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24013_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_24013_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Schwarzschild-Raumzeit\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24014_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_24014_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Aufstiegsszene \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „trübes Nachbild\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24015_ActivityName = {
    Text = "Geistesblitz"
  },
  Activity_24015_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Geistesblitz \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Präparatveredelung\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24016_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_24016_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Aufstiegsszene \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Meerestiefenresiduum\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24017_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_24017_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Schwarzschild-Raumzeit\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24018_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_24018_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Aufstiegsszene \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „trübes Nachbild\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24019_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_24019_ActivityTips = {
    Text = "Eventregeln:\n1. Während des „Aufstiegsszene \"-Events werden nach Abschluss des „Meerestiefenresiduum\" durch den Schutzherrn einige Materialbelohnungen verdoppelt, bis zu 3-mal pro Tag.\n2. Nicht genutzte Verdopplungschancen des Tages werden am nächsten Tag um 9:00(GMT+8) zurückgesetzt, also denkt daran, sie rechtzeitig zu nutzen～"
  },
  Activity_24020_ActivityName = {
    Text = "Geistesblitz"
  },
  Activity_24020_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Geistesblitz \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Präparatveredelung\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24021_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_24021_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Ruinen von Ponape\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24022_ActivityName = {
    Text = "Geistesblitz"
  },
  Activity_24022_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Geistesblitz \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Präparatveredelung\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24023_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_24023_ActivityTips = {
    Text = "Aktivitätsregeln:\n1. Während der „Starken Spezialausbildung \" wird die Materialbelohnung für Hüter, die die „Schwarze Kehle\" durchspielen, teilweise verdoppelt, bis zu 3 Mal täglich. \n2. Unbenutzte doppelte Belohnungsschancen des Tages werden um 9 Uhr(GMT+8) am nächsten Tag zurückgesetzt. Bitte denken Sie daran, rechtzeitig zu verwenden!"
  },
  Activity_24025_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_24025_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Ruinen von Ponape\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24026_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_24026_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Materialbelohnung von 50 %(ausgenommen Schutzmeister-Erfahrung und Rosenskript), wenn sie in „Wurmnest\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24027_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_24027_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Wurmnest\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24028_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_24028_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Aufstiegsszene \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Organisches Residuum\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24029_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_24029_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Schwarzschild-Raumzeit\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24030_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_24030_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Aufstiegsszene \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „trübes Nachbild\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24031_ActivityName = {
    Text = "Geistesblitz"
  },
  Activity_24031_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Geistesblitz \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Präparatveredelung\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24032_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_24032_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Aufstiegsszene \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Meerestiefenresiduum\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24033_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_24033_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Aufstiegsszene \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Organisches Residuum\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24034_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_24034_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Ruinen von Ponape\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24035_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_24035_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Wurmnest\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24036_ActivityName = {
    Text = "Tiefseetauchspiel"
  },
  Activity_24036_ActivityPlot = {
    Text = "Aktivitätszeitraum verdoppelt die Erfahrungen des Hüters, die durch „phantasmaler Sturzflug\" und „Traphase\" erhalten werden, mit einer täglichen Obergrenze von 480 Punkten"
  },
  Activity_24036_ActivityTips = {
    Text = "Aktivitätsregeln:\n1. Während der „Tiefen Durchspiel \" wird die Hütererfahrung, die durch „Phantasmale Sturzflug\" und „Traphase \" erworben wird, verdoppelt, mit einer täglichen Obergrenze von 480 Punkten. Wenn gleichzeitig die Kernforschungsprojekte freigeschaltet sind, wird die gemeldete Hütererfahrung nochmals verdoppelt, die Obergrenze bleibt bei 480 Punkten. \n2. Unbenutzte doppelte Hütererfahrungen des Tages werden um 9 Uhr(GMT+8) am nächsten Tag zurückgesetzt, denken Sie daran, rechtzeitig zu verwenden!"
  },
  Activity_24037_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_24037_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Aufstiegsszene \" erhalten Schutzherren eine zusätzliche Materialbelohnung von 50 %(ausgenommen Schutzmeister-Erfahrung und Rosenskript), wenn sie in „Dimensionsresiduum\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24038_ActivityName = {
    Text = "Tiefseetauchspiel"
  },
  Activity_24038_ActivityPlot = {
    Text = "Aktivitätszeitraum verdoppelt die Erfahrungen des Hüters, die durch „phantasmaler Sturzflug\" und „Traphase\" erhalten werden, mit einer täglichen Obergrenze von 480 Punkten"
  },
  Activity_24038_ActivityTips = {
    Text = "Aktivitätsregeln:\n1. Während der „Tiefen Durchspiel \" wird die Hütererfahrung, die durch „Phantasmale Sturzflug\" und „Traphase \" erworben wird, verdoppelt, mit einer täglichen Obergrenze von 480 Punkten. Wenn gleichzeitig die Kernforschungsprojekte freigeschaltet sind, wird die gemeldete Hütererfahrung nochmals verdoppelt, die Obergrenze bleibt bei 480 Punkten. \n2. Unbenutzte doppelte Hütererfahrungen des Tages werden um 9 Uhr(GMT+8) am nächsten Tag zurückgesetzt, denken Sie daran, rechtzeitig zu verwenden!"
  },
  Activity_24039_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_24039_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Wurmnest\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24040_ActivityName = {
    Text = "Geistesblitz"
  },
  Activity_24040_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Geistesblitz \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Präparatveredelung\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24041_ActivityName = {
    Text = "Geistesblitz"
  },
  Activity_24041_ActivityTips = {
    Text = "Aktivitätsregeln:\n1. Während der „Gnosis-Eruption\" erhalten Hüter, die in der „Gnosis-Elixier\"-Ermittlung oder Wiederherstellung tätig sind, zusätzliche 50% Gnosis-Elixier Belohnung, täglich ohne Begrenzung"
  },
  Activity_24042_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_24042_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Aufstiegsszene \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Dimensionsresiduum\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24043_ActivityName = {
    Text = "Geistesblitz"
  },
  Activity_24043_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Geistesblitz \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Präparatveredelung\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24044_ActivityName = {
    Text = "Alchemistische Ästhetik"
  },
  Activity_24044_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Alchemieästhetik\" erhalten Schutzherren eine zusätzliche Rosenskript-Belohnung von 50 %, wenn sie in „Goldgutschein-Suche\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24045_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_24045_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Chaos-Schwarm\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24046_ActivityName = {
    Text = "Geistesblitz"
  },
  Activity_24046_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Geistesblitz \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Präparatveredelung\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24047_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_24047_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Materialbelohnung von 50 %(ausgenommen Schutzmeister-Erfahrung und Rosenskript), wenn sie in „Ruinen von Ponape\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24049_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_24049_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Aufstiegsszene \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Organisches Residuum\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24050_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_24050_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Ruinen von Ponape\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24051_ActivityName = {
    Text = "Starkes Training"
  },
  Activity_24051_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Intensivtraining \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Chaos-Schwarm\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24052_ActivityName = {
    Text = "Geistesblitz"
  },
  Activity_24052_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Geistesblitz \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Präparatveredelung\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24053_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_24053_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Aufstiegsszene \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „trübes Nachbild\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24054_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_24054_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Aufstiegsszene \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „trübes Nachbild\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24055_ActivityName = {
    Text = "Aufstiegsszene"
  },
  Activity_24055_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Aufstiegsszene \" erhalten Schutzherren eine zusätzliche Belohnung von 50 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Dimensionsresiduum\" ermitteln oder Wiederholen, ohne tägliches Limit."
  },
  Activity_24194_ActivityName = {
    Text = "Dame in Rot"
  },
  Activity_24194_ActivityTips = {
    Text = "<Title:Event–Regeln>\nWährend des Events „Dame in Rot\" können Schutzherren die vom System voreingestellte Formation mit Sorel verwenden, um die vorgesehenen Level unbegrenzt oft zu spielen.\nBeim Spielen der Event–Level können die Erweckten Körper in der Formation nicht angepasst werden.\n<Title:Event–Belohnungen>\nNach dem erstmaligen Abschluss einer Level–Herausforderung kann eine Probebelohnung auf der Event–Oberfläche abgeholt werden."
  },
  Activity_24195_ActivityName = {Text = "Sumpfloch"},
  Activity_24195_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des Events „Schlammblüte\" können Schutzherren voreingestellte Systemteams mit Lily verwenden, um bestimmte Level unbegrenzt oft zu spielen.\nBeim Spielen der Event-Level können keine Änderungen an den Erweckten Körpern in der Teamaufstellung vorgenommen werden.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss einer Level-Herausforderung können Probebelohnungen in der Event-Oberfläche abgeholt werden."
  },
  Activity_24992_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_24992_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_25011_ActivityName = {
    Text = "Einen Schritt entfernt"
  },
  Activity_25011_ActivityPlot = {
    Text = "Du machst einen Schritt nach vorn und überquerst eine andere Zeit und einen anderen Raum."
  },
  Activity_25011_ActivityTips = {
    Text = "<Title:Teilnahmebedingungen>\nSchließe die Bewusstseinsdrift „Des Ritters Wunsch„ im Normalmodus ab, um teilzunehmen.\n<Title:Ermittlungsereignis>\nWährend des Eventzeitraums wird täglich ein neues Ermittlungsereignis aus „Einen Schritt entfernt„ freigeschaltet. Schutzherren können Ermittlungen freischalten und durchführen, ohne Inventar zu verbrauchen. Nach Abschluss des Ermittlungsereignisses können Belohnungen wie Unbefleckter Kern, Ermittlungswappen und Schutzmeister-Erfahrung erhalten werden.\nNach Ende des Events bleibt der Ermittlungsfortschritt von „Einen Schritt entfernt„ erhalten, und Schutzherren können in der Bewusstseinsdrift Fusionsperlen verbrauchen, um nicht abgeschlossene Ermittlungen freizuschalten. Das Abschließen nicht abgeschlossener Ermittlungsereignisse während des Eventzeitraums gewährt ebenfalls Belohnungen, die mit denen während des Events übereinstimmen.<Title:Zeitlich begrenzte Belohnungen>\nWährend des Events sind zeitlich begrenzte Belohnungen verfügbar. Schutzherren können Glückskonfekt und Silber erhalten, nachdem sie „Einen Schritt entfernt„ im Normalmodus abgeschlossen und dessen Ermittlungsereignisse beendet haben! Zeitlich begrenzte Belohnungen sind nur während des Eventzeitraums verfügbar und können nach Ende des Events nicht mehr abgeschlossen oder eingefordert werden."
  },
  Activity_25011_UnlockConditionExplanation = {
    Text = "Bewusstseinsdrift „Wunsch des Ritters\" abgeschlossen"
  },
  Activity_25012_ActivityName = {Text = "Rosenhymne"},
  Activity_25012_ActivityPlot = {
    Text = "Meine Damen und Herren,\nDie sanfte Nacht hat begonnen, also bereitet eure feinen Getränke vor.\nDies ist eine lange Geschichte; lasst sie uns langsam erzählen..."
  },
  Activity_25012_ActivityTips = {
    Text = "<Title:Teilnahmebedingungen>\nSchließe „Ermittlungseinsatz \" 2–9(Normal) ab, um teilzunehmen.\n<Title:Ermittlungsereignis>\nWährend des Eventzeitraums wird täglich ein neues Ermittlungsereignis aus „Rosenhymne\" freigeschaltet. Schutzherren können Ermittlungen freischalten und durchführen, ohne Inventar zu verbrauchen. Nach Abschluss des Ermittlungsereignisses können Belohnungen wie Unbefleckter Kern, Ermittlungswappen und Schutzmeister-Erfahrung erhalten werden.\nNach Ende des Events bleibt der Ermittlungsfortschritt von „Rosenhymne \" erhalten, und Schutzherren können im Sondereinsatzdokument Fusionsperlen verbrauchen, um nicht abgeschlossene Ermittlungen freizuschalten. Das Abschließen nicht abgeschlossener Ermittlungsereignisse während des Eventzeitraums gewährt ebenfalls Belohnungen, die mit denen während des Events übereinstimmen.<Title:Zeitlich begrenzte Belohnungen>\nWährend des Events sind zeitlich begrenzte Belohnungen verfügbar. Schutzherren können Unbefleckter Kern, Stein der Weisen und Silber erhalten, nachdem sie „Rosenhymne\"(Normalmodus) abgeschlossen und die Ermittlungsereignisse von „Rosenhymne \" beendet haben! Zeitlich begrenzte Belohnungen sind nur während des Eventzeitraums verfügbar und können nach Ende des Events nicht mehr abgeschlossen oder eingefordert werden."
  },
  Activity_25012_UnlockConditionExplanation = {
    Text = "Abgeschlossen „Operation\" 2-9·hart zur Freischaltung"
  },
  Activity_34754_ActivityName = {
    Text = "Die Magie der Geschichte"
  },
  Activity_34754_ActivityTips = {
    Text = "<Title:Teilnahmebedingungen>\n· Nach dem Abschluss von „Ermittlungsoperation„ 2-9 im Normalmodus kann teilgenommen werden.\n<Title:Ermittlungsereignis>\n· Während des Events wird täglich ein neues Ermittlungsereignis aus „Die Magie der Geschichten„ vorgestellt. Die Hüter können ohne Verbrauch von Inventar ermitteln, und nach Abschluss des Ermittlungsereignisses erhalten sie Belohnungen wie reiner Kern, Ermittlungsabzeichen und Erfahrungen des Hüters.\n· Nach dem Ende des Events wird der Fortschritt in der Untersuchung von „Die Magie der Geschichten„ beibehalten. Die Hüter können D-Juwelen in den Aufzeichnungen verbrauchen, um nicht freigeschaltete Ermittlungen zu aktivieren und nach Abschluss der während des Events nicht abgeschlossenen Ermittlungsereignisse können sie die gleichen Belohnungen wie während des Events erhalten.<Title:Zeitlich begrenzte Belohnung>\n· Während des Events werden zeitlich begrenzte Belohnungen angeboten. Die Hüter können reinen Kern, Stein der Weisen und Silberbelohnungen erhalten, nachdem sie den Normalmodus von „Die Magie der Geschichten„ abgeschlossen und das entsprechende Ermittlungsereignis vollzogen haben! Zeitlich begrenzte Belohnungen sind nur während des Events verfügbar, nach dem Ende des Events können sie nicht mehr abgeschlossen oder erhalten werden"
  },
  Activity_34755_ActivityName = {
    Text = "Die Magie der Geschichte"
  },
  Activity_34755_ActivityTips = {
    Text = "<Title:Ereignisübersicht>\n1. Während des Ereignisses ist das Gameplay „Drehbuchverwirrung“ für begrenzte Zeit verfügbar, und „Sondereinsatzdokument: Die Magie der Geschichte“ wird kostenlos freigeschaltet!\n\n<Title:Drehbuchverwirrung>\n„Drehbuchverwirrung“ enthält 9 Schwierigkeitsgrade, empfohlen für Stufe 30 bis 70. Höhere Schwierigkeitsgrade werden nach Abschluss der niedrigeren freigeschaltet.\nJede Herausforderung erfordert den Verbrauch von Menophin *60, und das Abschließen jeder Stufe bringt dir die Ereigniswährung „Wandernde Inspiration“ ein. Je höher der Schwierigkeitsgrad, desto mehr „Wandernde Inspiration“ kannst du verdienen!\n„Wandernde Inspiration“ kann im „Magischer Skriptladen“ gegen eine große Menge an Erwecker-Trainingsmaterialien eingetauscht werden und kann auch gegen das ereignisexklusive SR-Schicksrad „35mm Magie“ getauscht werden, das in Zukunft möglicherweise wiederveröffentlicht oder in permanente Erweckungen aufgenommen wird.\nBei jeder Herausforderung können neben dem Boss auch Feinde, Ereignisse und Karten variieren, und in den Levels können mehr Relikte auftauchen!\nDu kannst Alumni-Unterstützung in „Drehbuchverwirrung“ nutzen.\n\n<Title:Resonanz und Erfolge>\nDurch das Verbrauchen von „Herz der Darbietung“ und das Aktivieren von „Resonanz: Regie-Passwort“ können Schutzherren in „Drehbuchverwirrung“ stärker werden, was die Herausforderungen erleichtert.\nSchutzherren können „Herz der Darbietung“ durch das Erzielen von Ereigniserfolgen erlangen und darüber hinaus durch diese Erfolge auch das ereignisexklusive Avatarbild „Im Namen des Silbernen Schlüssels: Lily“ erhalten!\n\n<Title:Sondereinsatzdokument>\nWährend des Ereignisses wird täglich ein neues Ermittlungsereignis aus „Die Magie der Geschichte“ veröffentlicht, und Schutzherren können Ermittlungseinsätze freischalten, ohne Ressourcen zu verbrauchen; nach Abschluss des Ermittlungsereignisses werden Belohnungen wie Unbefleckter Kern, Ermittlungswappen und Schutzmeister-Erfahrung vergeben.\nNach Ende des Ereignisses bleibt der Fortschritt des Ermittlungseinsatzes von „Die Magie der Geschichte“ erhalten, und Schutzherren können Fusionsperlen verwenden, um noch nicht abgeschlossene Ermittlungseinsätze freizuschalten. Das Abschließen von Ermittlungseinsätzen, die während des Ereignisses unvollendet blieben, bringt immer noch dieselben Belohnungen wie während des Ereignisses ein.\nZeitlich begrenzte Erfolgsbelohnungen werden während des Ereignisses veröffentlicht. Schutzherren können nach dem Abschließen des regulären Modus von „Die Magie der Geschichte“ und der Ermittlungsereignisse Silberkern-Belohnungen in den Ereigniserfolgen erhalten! Erfolgsbelohnungen sind nur während des Ereignisses verfügbar; nach Ablauf des Ereignisses können sie weder abgeschlossen noch abgeholt werden.\n"
  },
  Activity_34764_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34765_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34766_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34767_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34768_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34769_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34770_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34771_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34772_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34773_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34774_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34775_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34776_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34777_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34778_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34779_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34780_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34781_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34782_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34783_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34784_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34785_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34786_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34787_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34788_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34789_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34790_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34791_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34792_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34793_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34794_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34795_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34796_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34797_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34798_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34799_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34800_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34801_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34802_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34803_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34804_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34805_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34806_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34807_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34808_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34809_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34810_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34811_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34812_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34813_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34814_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34815_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34816_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34817_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34818_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34819_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34820_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34821_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34822_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34823_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34824_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34825_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34826_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34827_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_34828_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_35844_ActivityName = {
    Text = "Tiefseeschönheit"
  },
  Activity_35844_ActivityTips = {
    Text = "<Title:Event–Regeln>\nWährend des Events „Herrin der Tiefsee\" können Schutzherren die vom System voreingestellte Formation mit Murphy verwenden, um die vorgesehenen Level unbegrenzt oft zu spielen.\nBeim Spielen der Event–Level können die Erweckten Körper in der Formation nicht angepasst werden.\n<Title:Event–Belohnungen>\nNach dem erstmaligen Abschluss einer Level–Herausforderung kann eine Probebelohnung auf der Event–Oberfläche abgeholt werden."
  },
  Activity_35983_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_35983_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_36841_ActivityName = {
    Text = "Alles wie immer"
  },
  Activity_36841_ActivityPlot = {
    Text = "Dies ist ein einfacher und glücklicher Tag für Aurita. Dies ist ihr jeder Tag."
  },
  Activity_36841_ActivityTips = {
    Text = "<Title:Teilnahmebedingungen>\nSchließe die Bewusstseinsdrift „Des Ritters Wunsch\" im Normalmodus ab, um teilzunehmen.\n<Title:Ermittlungsereignis>\nWährend des Eventzeitraums können Schutzherren Ermittlungen freischalten und durchführen, ohne Inventar zu verbrauchen. Nach Abschluss des Ermittlungsereignisses können Belohnungen wie Unbefleckter Kern, Ermittlungswappen und Schutzmeister-Erfahrung erhalten werden.\nNach Ende des Events bleibt der Ermittlungsfortschritt von „Alles wie immer\" erhalten. Schutzherren können in der Bewusstseinsdrift Fusionsperlen verbrauchen, um nicht abgeschlossene Ermittlungen freizuschalten. Das Abschließen nicht abgeschlossener Ermittlungsereignisse während des Eventzeitraums gewährt ebenfalls Belohnungen, die mit denen während des Events übereinstimmen.<Title:Zeitlich begrenzte Belohnungen>\nWährend des Events sind zeitlich begrenzte Belohnungen verfügbar. Schutzherren können schwarzer Verschluss und Silber erhalten, nachdem sie „Alles wie immer\" im Normalmodus abgeschlossen und die Ermittlungsereignisse von „Alles wie immer\" beendet haben! Zeitlich begrenzte Belohnungen sind nur während des Eventzeitraums verfügbar und können nach Ende des Events nicht mehr abgeschlossen oder eingefordert werden."
  },
  Activity_36841_UnlockConditionExplanation = {
    Text = "Bewusstseinsdrift „Wunsch des Ritters\" abgeschlossen"
  },
  Activity_36885_ActivityName = {
    Text = "Brennende Gruppenfest"
  },
  Activity_36886_ActivityName = {
    Text = "Dornenkönigin"
  },
  Activity_36886_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des Events „Königin der Dornen\" können Schutzherren voreingestellte Systemteams mit Wanda verwenden, um bestimmte Level unbegrenzt oft zu spielen.\nBeim Spielen der Event-Level können keine Änderungen an den Erweckten Körpern in der Teamaufstellung vorgenommen werden.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss einer Level-Herausforderung können Probebelohnungen in der Event-Oberfläche abgeholt werden."
  },
  Activity_38716_ActivityName = {
    Text = "Ermittlung neu gestartet"
  },
  Activity_38716_ActivityTips = {
    Text = "<Title:Ereigniseinführung>\nHüter können die „Neustart-Vorräte\"-Belohnungen direkt in den „Schulanfangsbelohnungen\" abholen.\nSchließe die vorgegebenen Trainingsaufgaben ab, um Belohnungen im Ereignis „Ermittlungsneustart\" zu erhalten.\nDas Vollständige Abschließen aller Trainingsaufgaben gewährt zusätzliche Belohnungen."
  },
  Activity_38717_ActivityName = {
    Text = "Schulanfangs-Anmeldung"
  },
  Activity_38717_ActivityTips = {
    Text = "<Title:Ereignisübersicht>\nSchutzherren können die tägliche Anmeldebelohnung nach dem täglichen Anmelden im „Schulanfangsbericht\" einfordern.\nDie Belohnungen werden nacheinander basierend auf den kumulierten Anmeldungen der Schutzherren freigeschaltet, und die täglichen Anmeldebelohnungen werden um 9:00 Uhr (GMT+8) aktualisiert."
  },
  Activity_38805_ActivityName = {
    Text = "Brennende Gruppenfest"
  },
  Activity_38805_ActivityPlot = {
    Text = "Isalaou, die Stadt im See, soll der Geburtsort von Wanda sein. \nDiesmal wirst du durch die Tür der Träume schreiten und dort die alte Türme voller Glockenzungen erreichen"
  },
  Activity_38805_ActivityTips = {
    Text = "<Title:Ereignisübersicht>\n1. Während des Ereignisses ist das Gameplay „Brennendes Festmahl“ für begrenzte Zeit verfügbar, und „Bewusstseinsdrift: Brennendes Festmahl“ wird kostenlos freigeschaltet!\n\n<Title:Stadt im See>\n„Stadt im See“ umfasst 7 Stufen, wobei alle 2 Tage 1 Stufe geöffnet wird! Die Feinde und Ereignisse in jeder Stufe können sich zufällig ändern.\nBitte beachte, dass Art, Menge und Mischungsverhältnis der Stufenbelohnungsmaterialien variieren können. Früher geöffnete Stufen haben einfachere Materialarten, während spätere Stufen vielfältigere Arten und größere Gesamtmengen bieten. Bitte wähle deine Strategie entsprechend!\nJede Stufe umfasst 7 Schwierigkeitsgrade mit empfohlenen Stufen von 15 bis 65. Alle Schwierigkeitsgrade sind standardmäßig freigeschaltet.\nJede Herausforderung verbraucht 120 Menophin. Höhere Schwierigkeitsgrade bieten bessere Belohnungen, wähle also den Schwierigkeitsgrad, der am besten zu dir passt.\nDie in den Stufen verdienten Materialien können in „Wandas Wunderkiste“ gegen eine große Menge an Erwecker-Kultivierungsmaterialien sowie das ereignisexklusive Avatarbild „Im Namen des Silbernen Schlüssels: Wanda“ eingetauscht werden.\nDu kannst Alumni-Unterstützung und „Resonanz: Geheime Befehle“ nutzen, um Stufen leichter zu bewältigen.\n\n<Title:Resonanz und Erfolge>\nDas Verbrauchen von „Lust am Vergnügen“ zur Aktivierung von „Resonanz: Geheime Befehle“ kann den Schutzherrn in „Stadt im See“ stärken und Herausforderungen erleichtern; außerdem kann es beim Abschluss von Stufen zusätzliche Ereigniswährung gewähren.\nSchutzherren können „Lust am Vergnügen“ durch das Abschließen von Ereigniserfolgen erhalten oder in „Wandas Wunderkiste“ eintauschen.\n\n<Title:Bewusstseinsdrift>\nWährend des Ereignisses kann „Brennendes Festmahl“ kostenlos freigeschaltet werden. Jeden Tag wird ein neues Ermittlungsereignis aus „Brennendes Festmahl“ veröffentlicht, und das Abschließen dieser Ereignisse gewährt Belohnungen wie Unbefleckter Kern, Ermittlungswappen und Schutzmeister-Erfahrung.\nNach Ende des Ereignisses bleibt der Ermittlungsfortschritt in „Brennendes Festmahl“ erhalten. Das Abschließen unvollendeter Ermittlungsereignisse nach dem Ereignis gewährt immer noch dieselben Belohnungen wie während des Ereignisses. Falls „Brennendes Festmahl“ während des Ereignisses nicht freigeschaltet wurde, kann es nach dem Ereignis durch den Verbrauch von 3 „Realitätsanfängen“ freigeschaltet werden.\nWährend des Ereignisses sind zeitlich begrenzte Erfolgsbelohnungen verfügbar. Schutzherren, die Ermittlungsereignisse in „Brennendes Festmahl“ abschließen, können Silberkern-Belohnungen in den Ereigniserfolgen beanspruchen! Erfolgsbelohnungen sind nur während des Ereignisses verfügbar und können danach weder abgeschlossen noch abgeholt werden.\n"
  },
  Activity_41378_ActivityName = {
    Text = "Katastrophen-Training"
  },
  Activity_41378_ActivityTips = {
    Text = "Eventregeln:\n1. Schließe Aufgaben ab, um Belohnungen in Katastrophen-Training zu erhalten\n2. Katastrophen-Training bleibt dauerhaft zugänglich\n3. Schalte Fortgeschrittene Chronik frei, um bei Aufgabenabschluss zusätzliche Belohnungen zu erhalten\nHinweis: Die aktivierte Fortgeschrittene Chronik gilt nur für dieses eine Chronik-Event."
  },
  Activity_43569_ActivityName = {Text = "Fernfahrt"},
  Activity_43569_ActivityTips = {
    Text = "Eventregeln:\n1. Schließe Aufgaben ab, um Belohnungen in Fernfahrt zu erhalten\n2. Fernfahrt bleibt dauerhaft zugänglich\n3. Schalte Fortgeschrittene Chronik frei, um bei Aufgabenabschluss zusätzliche Belohnungen zu erhalten\nHinweis: Die aktivierte Fortgeschrittene Chronik gilt nur für dieses eine Chronik-Event."
  },
  Activity_43570_ActivityName = {
    Text = "Schneeort Reise"
  },
  Activity_43570_ActivityTips = {
    Text = "Eventregeln:\n1. Schließe Aufgaben ab, um Belohnungen in Schneeort Reise zu erhalten\n2. Schneeort Reise bleibt dauerhaft zugänglich\n3. Schalte Fortgeschrittene Chronik frei, um bei Aufgabenabschluss zusätzliche Belohnungen zu erhalten\nHinweis: Die aktivierte Fortgeschrittene Chronik gilt nur für dieses eine Chronik-Event."
  },
  Activity_43572_ActivityName = {
    Text = "Alchemistische Ästhetik"
  },
  Activity_43572_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Alchemieästhetik \" erhalten Schutzherren einen zusätzlichen Bonus von 100 %(ausgenommen Schutzmeister-Erfahrung), wenn sie in „Goldgutschein-Suche\" ermitteln oder Wiederholen, begrenzt auf 6-mal pro Tag."
  },
  Activity_43573_ActivityName = {
    Text = "Alchemistische Ästhetik"
  },
  Activity_43573_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Alchemieästhetik\" erhalten Schutzherren einen zusätzlichen Rosenskript-Bonus von 50 %, wenn sie in „Goldgutschein-Suche\" ermitteln oder Wiederholen."
  },
  Activity_43574_ActivityName = {
    Text = "Alchemistische Ästhetik"
  },
  Activity_43574_ActivityTips = {
    Text = "Eventregeln:\n1. Während des Events „Alchemieästhetik\" erhalten Schutzherren einen zusätzlichen Rosenskript-Bonus von 50 %, wenn sie in „Goldgutschein-Suche\" ermitteln oder Wiederholen."
  },
  Activity_44273_ActivityName = {
    Text = "Hirte der Seelen"
  },
  Activity_44273_ActivityPlot = {
    Text = "Er litt für dich, trug deine Plagen.\nDurch sein Fleisch wurdest du geheilt;\nDurch sein Leben wurde dir vergeben"
  },
  Activity_44273_ActivityTips = {
    Text = "<Title:Aktivitätsübersicht>\n1. Während der Aktivitätsperiode können Hüter durch die zeitlich begrenzten Spielmodi „Pfad der Heiligen Halle„, „Güte der Bürger„ und „Erreichungsbelohnungen„ die Aktivitätswährung „Spendenkarte„ sammeln. „Spendenkarten„ können im „Bazar der Kirche„ gegen zufällige Waren eingetauscht werden, darunter das limitierte SR-Schicksalsrad „Spiegelbild„, Unbefleckter Kern, Lumenkern und mehr.\n2. Durch das Abschließen von „Sondereinsatzdokument: Blutfarbe„ kann der neue Schlüssel „Wunderdämmerung„ erhalten werden. Während der Aktivitätsperiode ist „Sondereinsatzdokument: Blutfarbe„ zeitlich begrenzt kostenlos freigeschaltet, und durch das Erfüllen von Aktivitätsleistungen kann auch das limitierte Avatar „Im Namen des Silberschlüssels: Salvador„ erhalten werden!\n\n<Title:Pfad der Heiligen Halle>\n1. Der „Pfad der Heiligen Halle„ umfasst 5 Level, die Hüter durch das Abschließen der Level 2/4/6/7/9 von „Sondereinsatzdokument: Blutfarbe„ nacheinander freischalten können.\n2. Jedes Level hat 7 Schwierigkeitsgrade, empfohlenes Level ist 15~65, alle Schwierigkeitsgrade sind standardmäßig freigeschaltet. Die Gegner und Ereignisse in jedem Level können zufällig variieren.\n3. Es können Alumni-Unterstützung und „Resonanz: Abzweigung der Seelen„ genutzt werden, um das Abschließen zu erleichtern.\n4. Jede Herausforderung erfordert 120 Menophin, je höher der Schwierigkeitsgrad, desto mehr „Spendenkarten„ gibt es beim Abschluss. Außerdem können Hüter eine doppelte Herausforderung wählen, die 240 Menophin verbraucht, um doppelte „Spendenkarten„ und Hüter-Erfahrung zu erhalten.\n\n<Title:Glanzbonus>\n1. Unter dem Einfluss von „Seelenstrahl„ können die Erwachten „Salvador„, das SSR-Schicksalsrad „Heilige Schrift„ und das SR-Schicksalsrad „Spiegelbild„ den Belohnungen für die Aufgaben im „Pfad der Heiligen Halle„ zusätzliche „Spendenkarten„ gewähren, die spezifischen Boni sind wie folgt:\n(1) Methode eins: Hüter besitzen bestimmte Erwachte oder Schicksalsräder (keine Aufstellung erforderlich)\n· Erwachter „Salvador„: Erwachen 0/1/2/3 und höher, Bonus 30%/40%/50%/60%.\n· SSR-Schicksalsrad „Heilige Schrift„: Stapelposition 0/1/2/3 und höher, Bonus 30%/40%/50%/60%.\n· SR-Schicksalsrad „Spiegelbild„: Stapelposition 0/1/2/3 und höher, Bonus 15%/20%/25%/30%.\n(2) Methode zwei: Verwenden bestimmter Erwachter oder Schicksalsräder zur Unterstützung\n· Erwachter „Salvador„: Bonus 10%.\n· SSR-Schicksalsrad „Heilige Schrift„: Bonus 10%.\n· SR-Schicksalsrad „Spiegelbild„: Bonus 5%.\n2. Für denselben Erwachten oder Schicksalsrad gilt, dass der „Glanzbonus„ mit dem höheren Bonus aktiv wird, nicht kumulativ.\n3. Die „Glanzboni„ verschiedener Erwachter oder Schicksalsräder werden kumulativ berechnet, nach den oben genannten Regeln können Hüter maximal 150% „Glanzbonus„ erhalten!\n\n<Title:Resonanz: Abzweigung der Seelen>\n1. Hüter können durch das Erfüllen von Aktivitätsleistungen „Buße„ erhalten.\n2. Durch den Verbrauch von „Buße„ kann „Resonanz: Abzweigung der Seelen„ aktiviert werden, um folgende Boni zu erhalten:\n(1) Hüter werden in den Aktivitätsmodi „Pfad der Heiligen Halle„ und „Sondereinsatzdokument: Blutfarbe„ stärker, die Herausforderungen werden leichter.\n(2) Erhöht die Synchronisationsrate nach dem Abschluss der Herausforderung im „Pfad der Heiligen Halle„.\n(3) Aktiviert den Aktivitätsmodus „Güte der Bürger„.\n\n<Title:Güte der Bürger>\n1. Nach der Aktivierung der Resonanz „leichte Art„ erhält man automatisch stündlich 60 „Spendenkarten„, maximal 25 Stunden speicherbar.\n2. Nach der Aktivierung der Resonanz „Sühne, Sühne„ erhält man stündlich zusätzlich automatisch 1800 Rosenskript.\n\n<Title:Bazar der Kirche>\n1. Hüter können „Spendenkarten„ im Bazar der Kirche gegen zufällige Waren eintauschen, das limitierte SR-Schicksalsrad „Spiegelbild„, Lumenkern und Unbefleckter Kern warten auf dich~\n2. Der Bazar der Kirche hat insgesamt drei Geschäfte, die Öffnungszeiten sind wie folgt:\n· Geschäft „Mrs. Greys kleiner Laden„: Anfangs geöffnet.\n· Geschäft „Großjohns Wunderbasar„: Öffnet am 4. Tag der Aktivität.\n· Geschäft „Smith Sonderverkauf„: Öffnet am 7. Tag der Aktivität.\n3. Die Waren in den verschiedenen Geschäften unterscheiden sich, Hüter können die Waren nach ihren Bedürfnissen auswählen.\n4. Jedes Geschäft enthält spezielle und gewöhnliche Waren, jeder Tausch kostet 600 „Spendenkarten„ und bringt zufällig fünf Waren aus dem Geschäft.\n5. Wenn alle speziellen Waren im Geschäft eingetauscht wurden, kann der Hüter eine Auffüllung der Waren anfordern oder weiterhin tauschen. Wenn alle Waren im Geschäft eingetauscht wurden, muss der Hüter eine Auffüllung anfordern, um weiter tauschen zu können.\n6. Bei den ersten 2 Auffüllungen jedes Geschäfts wird die verbleibende Menge aller Waren im Geschäft auf das Maximum aufgefüllt, ab der 3. Auffüllung werden nur noch gewöhnliche Waren aufgefüllt, spezielle Waren werden nicht mehr aufgefüllt. Nach der Auffüllung werden die verbleibenden Mengen der nicht vollständig getauschten Waren nicht beibehalten. Hüter sollten sorgfältig überlegen, bevor sie eine Auffüllung anfordern~\n\n<Title:Sondereinsatzdokument>\n1. Während der Aktivitätsperiode kann das Sondereinsatzdokument „Blutfarbe„ kostenlos freigeschaltet werden. Alle 2 Tage wird ein neues Ermittlungsereignis „Blutfarbe„ veröffentlicht, nach Abschluss des Ermittlungsereignisses können Schlüssel „Wunderdämmerung„, Unbefleckter Kern, Ermittlungswappen und Hüter-Erfahrung und andere Ermittlungsbelohnungen erhalten werden.\n2. Nach Abschluss der Aktivität bleibt der Ermittlungsfortschritt von „Blutfarbe„ erhalten, und das Abschließen von während der Aktivität nicht abgeschlossenen Ermittlungsereignissen bringt die gleichen Ermittlungsbelohnungen wie während der Aktivität. Wenn „Blutfarbe„ während der Aktivität nicht freigeschaltet wurde, kann es nach Abschluss der Aktivität weiterhin durch den Verbrauch von „Realitätsanfang„ ×7 freigeschaltet werden.\n3. Während der Aktivitätsperiode werden zeitlich begrenzte Leistungsbelohnungen angeboten; Hüter, die alle Ermittlungsereignisse von „Blutfarbe„ abgeschlossen haben, können im Aktivitätsbelohnungssystem das Avatar „Im Namen des Silberschlüssels: Salvador„ erhalten! Die Leistungsbelohnungen sind nur während der Aktivitätsperiode verfügbar und können nach Ende der Aktivität nicht mehr abgeschlossen oder erhalten werden.\n\n"
  },
  Activity_44626_ActivityName = {
    Text = "Hirte der Seelen"
  },
  Activity_44705_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_44705_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_44706_ActivityName = {
    Text = "Bischof der Güte"
  },
  Activity_44706_ActivityTips = {
    Text = "<Title:Event–Regeln>\n Während des Events „Bischof der Güte\" können Schutzherren die vom System voreingestellte Formation mit Salvador verwenden, um die vorgesehenen Level unbegrenzt oft zu spielen.\nBeim Spielen der Event–Level können die Erweckten Körper in der Formation nicht angepasst werden. \n<Title:Event–Belohnungen>\n Nach dem erstmaligen Abschluss der Level–Herausforderung können die Probebelohnungen auf der Event–Oberfläche abgeholt werden."
  },
  Activity_44716_ActivityName = {
    Text = "Schlafender Herrscher"
  },
  Activity_44716_ActivityTips = {
    Text = "<Title:Event–Regeln>\nWährend des Events „Schlafender Herrscher\" können Schutzherren die vom System voreingestellten Formationen mit Tulu verwenden, um die vorgesehenen Level unbegrenzt oft zu spielen.\nBeim Spielen der Event–Level können die Erweckten Körper in der Formation nicht angepasst werden.\n<Title:Event–Belohnungen>\nNach dem erstmaligen erfolgreichen Abschluss der Level–Herausforderung können Probebelohnungen auf der Event–Oberfläche abgeholt werden."
  },
  Activity_45664_ActivityName = {
    Text = "Der Fall des Riesen"
  },
  Activity_45664_ActivityPlot = {
    Text = "Der endlose Ozean, die brennende Sonne, ein verbannter philistinischer Held und sein einziger Begleiter.\nDies ist eine Geschichte über das „Suchen\"."
  },
  Activity_45664_ActivityTips = {
    Text = "<Title:Teilnahmebedingungen>\nSchließe die Bewusstseinsdrift „Des Ritters Wunsch\" im Normalmodus ab, um teilzunehmen.\n<Title:Ermittlungsereignis>\nWährend des Eventzeitraums können Schutzherren Ermittlungen freischalten und durchführen, ohne Inventar zu verbrauchen. Nach Abschluss des Ermittlungsereignisses können Belohnungen wie Unbefleckter Kern, Ermittlungswappen und Schutzmeister-Erfahrung erhalten werden.\nNach Ende des Events bleiben der Freischaltzustand und der Ermittlungsfortschritt von „Der Fall eines Riesen\" erhalten. Das Abschließen nicht abgeschlossener Ermittlungsereignisse während des Eventzeitraums gewährt ebenfalls Belohnungen, die mit denen während des Events übereinstimmen; falls während des Eventzeitraums nicht freigeschaltet, kann die Freischaltung nach Ende des Events durch Verbrauch von Realitätsanfang *3 erfolgen.<Title:Zeitlich begrenzte Belohnungen>\nWährend des Events sind zeitlich begrenzte Belohnungen verfügbar. Schutzherren können Dimensionskristall und Silber als Belohnungen erhalten, nachdem sie „Der Fall eines Riesen\" im Normalmodus abgeschlossen und die Ermittlungsereignisse von „Der Fall eines Riesen\" beendet haben! Zeitlich begrenzte Belohnungen sind nur während des Eventzeitraums verfügbar und können nach Ende des Events nicht mehr abgeschlossen oder eingefordert werden."
  },
  Activity_45664_UnlockConditionExplanation = {
    Text = "Bewusstseinsdrift „Wunsch des Ritters\" abgeschlossen"
  },
  Activity_46167_ActivityName = {
    Text = "Spaltungsopfer·Chaos"
  },
  Activity_46167_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des „Spaltungsopfer·Chaos\"-Events können Schutzherren voreingestellte Systemteams mit „24\" verwenden, um bestimmte Level unbegrenzt zu erleben.\nBeim Spielen der Event-Level können keine Änderungen an den Erweckten Körpern in der Teamaufstellung vorgenommen werden.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss einer Level-Herausforderung können Probebelohnungen in der Event-Oberfläche abgeholt werden."
  },
  Activity_46168_ActivityName = {
    Text = "Schädeljägerin"
  },
  Activity_46168_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des „Kopfjägerin\"-Events können Schutzherren voreingestellte Systemteams mit Daffodil verwenden, um bestimmte Level unbegrenzt zu erleben.\nBeim Erleben der Event-Level sind Änderungen an den Erweckten Körpern in der Teamaufstellung nicht erlaubt.\n<Title:Event-Belohnungen>\nNach dem erstmaligen erfolgreichen Abschluss der Level-Herausforderung können Spieler Probebelohnungen in der Event-Oberfläche erhalten."
  },
  Activity_46609_ActivityName = {
    Text = "Mehrfachheilung"
  },
  Activity_46609_ActivityPlot = {
    Text = "Symptom: Hysterie, auch bekannt als hysterische Störung.\nIn eurer Ära ist es gleichbedeutend mit dem Tod.\n\nZum Glück sind die Wissenschaftler und Ermittler der Misaq gleichermaßen verrückt: Sie sind entschlossen, dieses Problem zu lösen"
  },
  Activity_46609_ActivityStageEndContent = {
    Text = "Das Event ist beendet. Derzeit ist nur „Persönlichkeitsanalyse\" verfügbar."
  },
  Activity_46609_ActivityTips = {
    Text = "<Title:Aktivitätsübersicht>\n1. Während der Veranstaltung können die Schutzmeister durch die zeitlich begrenzten Spielmodi „Erinnerungscode„, „Randlagerung„ und „Erreichungsbelohnung„ die Aktivitätswährung „Erinnerungspuzzle„ sammeln. „Erinnerungspuzzle„ können in der „Persönlichkeitsanalyse„ verwendet werden, um Waren zu kaufen, darunter das limitierte SR-Schicksalsrad „Entschlossenheit des Silberkabeljaus„, Lumenkern, Unbefleckter Kern, Philosophierenstein und reichhaltiges Trainingsmaterial. \n2. Der Abschluss des „Sondereinsatzprotokolls: Ruhige Spaltung„ bringt das neue Schlüsselsignal „Alles von ihr„ ein. Während der Veranstaltung ist das „Sondereinsatzprotokoll: Ruhige Spaltung„ zeitlich kostenlos freigeschaltet, und durch das Erfüllen der Veranstaltungsleistungen kann auch das limitierte Avatar „Im Namen des Silbernen Schlüssels: 24„„ erhalten werden!\n\n<Title:Aktivitätszeit>\n1. 27. April 9:00 - 18. Mai 9:00 (GMT+8), alle Spielmodi sind teilnahmeberechtigt, „Sondereinsatzprotokoll: Ruhige Spaltung„ ist zeitlich kostenlos freigeschaltet.\n2. 18. Mai 9:00 - 25. Mai 9:00 (GMT+8), nur Teilnahme an „Persönlichkeitsanalyse„ und Erreichungsbelohnung, „Sondereinsatzprotokoll: Ruhige Spaltung„ erfordert den Verbrauch von Realitätspunkt ×7 zur Freischaltung.\n\n<Title:Erinnerungscode>\n1. Der „Erinnerungscode„ besteht aus 5 Levels, die Schutzmeister können durch das Abschließen der 2./4./6./8./10. Stufe des „Sondereinsatzprotokolls: Ruhige Spaltung„ nacheinander freischalten. \n2. Jedes Level hat 7 Schwierigkeitsgrade, empfohlenes Level ist 15~65, alle Schwierigkeitsgrade sind standardmäßig freigeschaltet. Die Feinde und Ereignisse in jedem Level können zufällig variieren. \n3. Es können Alumni als Unterstützung und „Resonanz: Dissoziative Störung„ verwendet werden, um die Durchquerung zu erleichtern. \n4. Jede Herausforderung erfordert den Verbrauch von 120 Menophin. Je höher der Schwierigkeitsgrad, desto mehr „Erinnerungspuzzle„ werden beim Abschluss erhalten. Darüber hinaus können die Schutzmeister eine doppelte Herausforderung wählen, die 240 Menophin kostet, um die doppelte Menge an „Erinnerungspuzzle„ und Schutzmeister-Erfahrung zu erhalten. \n\n<Title:Rationale Verstärkung>\n1. Schutzmeister mit bestimmten Erwachten oder Schicksalsrädern (nicht erforderlich im Einsatz) können die „Erinnerungspuzzle„ in den Belohnungen der „Erinnerungscode„-Levelaufgaben mit zusätzlichen Fallen erhalten. Die spezifischen Verstärkungen sind wie folgt:\n· Erwachter „24„: Erwachen 0/1/2/3 und mehr, Verstärkung 15%/20%/25%/30%.\n· Erwachter „Davendale„: Erwachen 0/1/2/3 und mehr, Verstärkung 15%/20%/25%/30%.\n· SSR-Schicksalsrad „Verstümmelungsrückprall„: Stapelposition 0/1/2/3 und mehr, Verstärkung 15%/20%/25%/30%.\n· SSR-Schicksalsrad „Kostbare Sammlung„: Stapelposition 0/1/2/3 und mehr, Verstärkung 15%/20%/25%/30%.\n· SR-Schicksalsrad „Entschlossenheit des Silberkabeljaus„: Stapelposition 0/1/2/3 und mehr, Verstärkung 15%/20%/25%/30%.\n2. Die „rationale Verstärkung„ verschiedener Erwachter oder Schicksalsräder wird additiv berechnet. \n\n<Title:Resonanz: Dissoziative Störung>\n1. Schutzmeister können „Spaltendes Herz„ durch das Erfüllen von Veranstaltungsleistungen erhalten. \n2. Der Verbrauch von „Spaltendes Herz„ aktiviert „Resonanz: Dissoziative Störung„ und bietet folgende Verstärkungen:\n(1) Macht die Schutzmeister in den Spielmodi „Erinnerungscode„ und „Sondereinsatzprotokoll: Ruhige Spaltung„ stärker und die Herausforderungen einfacher. \n(2) Erhöht die Belohnungen, die nach dem Abschluss der „Erinnerungscode„-Herausforderung erhalten werden. \n(3) Aktiviert den Spielmodus „Randlagerung„. \n\n<Title:Randlagerung>\n· Nach der Aktivierung der Resonanz „Diagnose: Spaltung der Persönlichkeit„ erhält man automatisch jede Stunde 60 „Erinnerungspuzzle α„, maximal speicherbar für 25 Stunden. \n\n<Title:Sondereinsatzprotokoll>\n1. Während der Veranstaltung kann das „Sondereinsatzprotokoll: Ruhige Spaltung„ kostenlos freigeschaltet werden. Alle 2 Tage wird ein neues Ermittlungsereignis für „Ruhige Spaltung„ veröffentlicht. Nach Abschluss des Ermittlungsereignisses kann man das Schlüsselsignal „Alles von ihr„, Unbefleckter Kern, Ermittlungswappen und Schutzmeister-Erfahrung sowie andere Ermittlungsbelohnungen erhalten. \n2. Nach Ende der Veranstaltung wird der Fortschritt der Ermittlungen im „Sondereinsatzprotokoll: Ruhige Spaltung„ aufbewahrt. Auch nach Abschluss von während der Veranstaltung nicht erfüllten Ermittlungsereignissen kann man die gleichen Ermittlungsbelohnungen wie während der Veranstaltung erhalten. Wenn das „Sondereinsatzprotokoll: Ruhige Spaltung„ während der Veranstaltung nicht freigeschaltet wurde, kann es nach Ende der Veranstaltung weiterhin durch den Verbrauch von „Realitätsanfang„ ×7 freigeschaltet werden. \n3. Während der Veranstaltung werden zeitlich begrenzte Erreichungsbelohnungen angeboten. Nach dem Abschluss aller Ermittlungsereignisse im „Sondereinsatzprotokoll: Ruhige Spaltung„ können die Schutzmeister im Veranstaltungsverlauf das Avatar „Im Namen des Silbernen Schlüssels: 24„„ erhalten! Die Erreichungsbelohnungen sind nur während der Veranstaltung verfügbar und können nach Ende der Veranstaltung nicht mehr abgeschlossen oder erhalten werden. \n\n\n"
  },
  Activity_46609_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_47534_ActivityName = {
    Text = "Ruhige Spaltung"
  },
  Activity_48136_ActivityName = {
    Text = "Spaltungsopfer·Tiefe See"
  },
  Activity_48136_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des Events „Spaltungsopfer·Tiefe See\" können Schutzherren voreingestellte Systemteams mit „24\" verwenden, um bestimmte Level unbegrenzt oft zu spielen.\nBeim Spielen der Event-Level können keine Änderungen an den Erweckten Körpern in der Teamaufstellung vorgenommen werden.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss einer Level-Herausforderung können Probebelohnungen in der Event-Oberfläche abgeholt werden."
  },
  Activity_48137_ActivityName = {
    Text = "Spaltungsopfer · Fleisch"
  },
  Activity_48137_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des Events „Spaltungsopfer · Fleisch\" können Schutzherren voreingestellte Systemteams mit „24\" verwenden, um bestimmte Level unbegrenzt oft zu spielen.\nBeim Spielen der Event-Level können keine Änderungen an den Erweckten Körpern in der Teamaufstellung vorgenommen werden.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss einer Level-Herausforderung können Probebelohnungen in der Event-Oberfläche abgeholt werden."
  },
  Activity_48138_ActivityName = {
    Text = "Spaltungsopfer·Überdimensional"
  },
  Activity_48138_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des Events „Spaltungsopfer·Überdimensional\" können Schutzherren voreingestellte Systemteams mit „24\" verwenden, um bestimmte Level unbegrenzt oft zu spielen.\nBeim Spielen der Event-Level können keine Änderungen an den Erweckten Körpern in der Teamaufstellung vorgenommen werden.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss einer Level-Herausforderung können Probebelohnungen in der Event-Oberfläche abgeholt werden."
  },
  Activity_48719_ActivityName = {
    Text = "Fleischliche Begierden"
  },
  Activity_48719_ActivityPlot = {
    Text = "Träume offenbaren die Sehnsüchte des Unterbewusstseins. Wer in Träumen wandelt, wird schließlich vom Meer der Begierde umgarnt und zu einem Apostel der Lust, es sei denn..."
  },
  Activity_48719_ActivityStageEndContent = {
    Text = "Event beendet, nur Teilnahme an „Begierde Spross\" möglich"
  },
  Activity_48719_ActivityTips = {
    Text = "<Title:Aktivitätsvorstellung>\n1. Während der Aktivität können Schutzherren durch die zeitlich begrenzte Spielmechanik „Verwirrte Begierde„ und „Erreichungsbelohnung„ das Aktivitätenwährung „Mutterkern„ sammeln. Mit „Mutterkern„ kann man im Bereich „Lüste wachsen„ Belohnungen erhalten, darunter Luminenkern, Unbefleckter Kern und wertvolle Trainingsmaterialien.\n2. Während der Aktivität können Schutzherren, sobald sie den Abschnitt 2-9·Normal der „Aktion„ abgeschlossen haben, an der „Fortpflanzungsraserei„ teilnehmen. Dabei ist es nicht erforderlich, eine bestimmte Synchro-Rate mit dem Erweckten Körper zu besitzen, um das Ereignis freizuschalten. Außerdem wird die erforderliche Anzahl an „Realitätsanfang„ lediglich auf 1 reduziert!\n3. Eine mysteriöse Kraft scheint dir dabei zu helfen, eine tiefere Beziehung mit dem Erweckten Körper aufzubauen. Während der Aktivität verdoppelt sich die durch alle Methoden erzielte Synchro-Rate!\n\n<Title:Aktivitätszeitraum>\n1. 18. Mai 9:00 – 3. Juni 9:00 (GMT+8), alle Inhalte der Aktivitätsvorstellung können genutzt werden.\n2. 3. Juni 9:00 – 10. Juni 9:00 (GMT+8), nur „Lüste wachsen„ und „Erreichungsbelohnung„ bleiben verfügbar; alle anderen Inhalte enden und können nicht mehr genutzt werden.\n\n<Title:Verwirrte Begierde>\n1. „Verwirrte Begierde„ enthält 10 Materialstufen, bei denen keine Erkundung erforderlich ist und direkt Kämpfe stattfinden. Täglich wird jeweils eine Stufe geöffnet.\n2. In diesen Materialstufen wirst du alle Erweckten Körper direkt erwecken und vordefinierte Relikte erhalten. Außerdem erhältst du nach 6 Runden einmal die Unterstützung von Thais.\n3. Jeder Versuch verbraucht 60 Menophin-Punkte. Nach erfolgreicher Beendigung der Materialstufen ist eine Wiederholung möglich.\n4. Du kannst Alumni als Unterstützung im Kampf einsetzen, um die Stufen einfacher zu meistern.\n\n<Title:Gier-Boost>\n1. Wenn Schutzherren über bestimmte Erweckungen oder Schicksalsräder verfügen (es ist nicht erforderlich, diese einzusetzen), erhält man zusätzliche Boni für die im Auftrag der Stufen von „Verwirrte Begierde„ erhaltenen „Mutterkerne„ (inklusive Wiederholung). Die genauen Boni sind wie folgt:\nErweckter Körper „Thais„: Erwachen-Stufe 0/1/2/3 und höher, Bonus 20%/30%/40%/50%\nSSR-Schicksalsrad „Barmherzige Pflege„: Stufe 0/1/2/3 und höher, Bonus 20%/30%/40%/50%\nSR-Schicksalsrad „Glühender Abschiedskuss„: Stufe 0/1/2/3 und höher, Bonus 20%/30%/40%/50%\n2. Die „Gier-Booster„ verschiedener Erweckter Körper oder Schicksalsräder werden kumulativ berechnet.\n\n<Title:Fortpflanzungsraserei>\n1. Nachdem du die Stufe 7-3·Normal der „Aktion„ abgeschlossen hast, wird der neue exklusive Ermittlungsabschnitt „Fortpflanzungsraserei„ freigeschaltet!\n2. Mit dem Beginn der Aktivität „Lüste wachsen„ wurden die Erweckten Körper von einer mysteriösen Kraft beeinflusst und befinden sich nun im Zustand der „Fortpflanzungsraserei„... Achtung, Schutzherren!\n3. Wenn die Synchro-Rate des Erweckten Körpers Stufe 10 erreicht, kann das Ereignis „Fortpflanzungsraserei„ für diesen Erweckten Körper freigeschaltet werden. Zum Freischalten werden „Realitätsanfang„*7 verbraucht. Nach Abschluss erhält man 1 „Unbefleckter Kern„!\n4. Während der Aktivität „Lüste wachsen„ (vor dem 3. Juni, 9:00 Uhr) wird die Teilnahmebedingung gelockert: Es genügt, die Stufe 2-9·Normal der „Aktion„ abgeschlossen zu haben. Die Synchro-Rate des Erweckten Körpers muss nicht erfüllt sein, um das Ereignis „Fortpflanzungsraserei„ freizuschalten. Außerdem wird die erforderliche Anzahl an „Realitätsanfang„ lediglich auf 1 reduziert!\n\n<Title:Synchro-Rate-Verdopplung>\n1. Die Ankunft einer mysteriösen Kraft scheint dir dabei zu helfen, eine tiefere Beziehung mit dem Erweckten Körper aufzubauen. Während der Aktivität verdoppelt sich die durch alle Methoden erzielte Synchro-Rate!\n2. Die Berechnung erfolgt multiplikativ zusammen mit anderen Boni für die Synchro-Rate, z. B. Boni durch Unterstützung im Kampf.\n<Title:Erreichungsbelohnung>\n1. Durch das Abschließen aller Aufgaben kannst du folgende Belohnungen erhalten: 800 Silber, viele „Mutterkerne„, das exklusive SR-Schicksalsrad „Glühender Abschiedskuss„*16 und das Aktivitäten-Avatar „Im Namen des Silbernen Schlüssels: Thais„.\n2. Enthält 16 Aufgaben: Jede Stufe von „Verwirrte Begierde„ einmal abschließen, in „Verwirrte Begierde„ insgesamt 10/20/30/40/50 Wiederholungen erreichen, alle Aktivitäts-Erfolge abschließen.\n\n\n\n"
  },
  Activity_48719_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_48825_ActivityName = {
    Text = "Dankgeschenk der Schulkatze"
  },
  Activity_48825_ActivityPlot = {
    Text = "Schutzherren können 1 der folgenden limitierten Erweckten Körper auswählen und erwecken!"
  },
  Activity_48825_ActivityTips = {
    Text = "<Title:Übersicht>\nOhne eure eifrige Wachsamkeit wäre Misaq vielleicht für immer in der langen Nacht begraben geblieben. Nun haben wir unser Versprechen eingelöst, Strapazen durchquert und den Moment des Halbjahres–Jubiläums erreicht. Dafür wird euch die Schulkatze ein besonderes Geschenk überreichen, als Zeichen der Wertschätzung für eure Begleitung die ganze Zeit über.\n\n<Title:Eventregeln>\nWährend des Events kann jeder Schutzherr 1 Erweckten Körper aus 8 limitierten SSR–Erweckten Körpern auswählen, darunter Tulu, Daffodil, Sorel, Lily, Murphy, Wanda, Salvador und „24„.\nWenn ein Schutzherr einen bereits erweckten Erweckten Körper auswählt, wird dieser in den entsprechenden Splitter*1 und Ursprüngliche Abscheidung*50 umgewandelt; wenn die Erwachen–Stufe des entsprechenden Erweckten Körpers voll ist, wird er in Seelenkernsplitter*1 und Ursprüngliche Abscheidung*150 umgewandelt."
  },
  Activity_48825_BannerText = {
    Text = "Kostenloser limitierter Erwecker"
  },
  Activity_48826_ActivityName = {
    Text = "Dämmerung und Morgengrauen"
  },
  Activity_48826_ActivityPlot = {
    Text = "Logge dich täglich ein, um ein limitiertes SSR-Gedenkrad des Schicksals „Dämmerung und Morgengrauen\" zu erhalten – insgesamt bis zu 16 Stück!"
  },
  Activity_48826_ActivityTips = {
    Text = "<Title:Einführung>\nDies ist ein Gedicht, den Spielern gewidmet – über Ideale, über Glauben und über die gemeinsam verbrachte Zeit. Möge das aufrichtige Herz niemals aufhören zu schlagen, und möge der Silberschlüssel den Weg nach vorn weisen.\n\n<Title:Ereignis-Regeln>\nWährend des Ereignisses können Hüter sich täglich einloggen, um das limitierte SSR-Gedenkrad des Schicksals „Dämmerung und Morgengrauen \" aus „Dämmerung und Morgengrauen\" zu erhalten, mit insgesamt bis zu 16 Abholungen.\nBelohnungen werden nacheinander basierend auf den kumulativen täglichen Logins der Hüter freigeschaltet, und die täglichen Login-Belohnungen werden um 9 Uhr(GMT+8) aktualisiert."
  },
  Activity_48826_BannerText = {
    Text = "Kostenloses limitiertes SSR–Schicksrad"
  },
  Activity_48827_ActivityName = {
    Text = "Silber im Hut"
  },
  Activity_48827_ActivityPlot = {
    Text = "Laut unvollständigen Statistiken wurde der Hut der Schulkatze in den letzten sechs Monaten Tausende Male von Schülern gestreichelt, wodurch viele winzige, unbemerkte Silber zu Boden gefallen sind. Dies hat das Reinigungspersonal beunruhigt. Daher hat die Schule diese Silber eingesammelt und gereinigt und im Fundbüro aufbewahrt. Besitzer sollten sie umgehend abholen."
  },
  Activity_48827_ActivityTips = {
    Text = "<Title:Übersicht>\nLaut unvollständigen Statistiken haben Schüler in den letzten sechs Monaten Tausende Fotos vom Hut der Schulkatze gemacht. Viele kleine und unauffällige Silberstücke sind zu Boden gefallen, wurden aber nicht beansprucht. Die für die Reinigung zuständigen Hausmeister sind darüber ziemlich beunruhigt. Die Schule hat diese Silberstücke nun eingesammelt, gründlich gereinigt und im Fundbüro aufbewahrt. Rechtmäßige Besitzer werden gebeten, sich zu melden und sie abzuholen.\n\n<Title:Ereignis-Regeln>\nWährend des Ereignisses können Hüter sich täglich einloggen, um 1000 Silber aus „Silber im Hut„ zu erhalten, mit maximal 5 Abholungen.\nBelohnungen werden nacheinander basierend auf den kumulativen Logins der Hüter freigeschaltet, und die täglichen Login-Belohnungen werden um 9 Uhr (GMT+8) aktualisiert."
  },
  Activity_48827_BannerText = {
    Text = "Logge dich ein und erhalte jede Menge Silber"
  },
  Activity_48849_ActivityName = {
    Text = "Meerestapfer"
  },
  Activity_48849_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des „Meerestapfer\"-Events können Schutzherren voreingestellte Systemteams mit Miryam verwenden, um bestimmte Level unbegrenzt zu erleben.\nBeim Erleben der Event-Level sind Änderungen an den Erweckten Körpern in der Teamaufstellung nicht erlaubt.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss der Level-Herausforderung können Spieler Probebelohnungen in der Event-Oberfläche abholen."
  },
  Activity_48850_ActivityName = {
    Text = "Fruchtbarkeitssaft"
  },
  Activity_48850_ActivityTips = {
    Text = "<Title:Event–Regeln>\nWährend des Events „Atem der Fruchtbarkeit\" können Schutzherren die vom System voreingestellten Formationen mit Thais verwenden, um die vorgesehenen Level unbegrenzt oft zu spielen.\nBeim Spielen der Event–Level können die Erweckten Körper in der Formation nicht angepasst werden.\n<Title:Event–Belohnungen>\nNach dem erstmaligen erfolgreichen Abschluss einer Level–Herausforderung können Probebelohnungen auf der Event–Oberfläche abgeholt werden."
  },
  Activity_48851_ActivityName = {
    Text = "Tiefseeschönheit"
  },
  Activity_48851_ActivityTips = {
    Text = "<Title:Event–Regeln>\nWährend des Events „Herrin der Tiefsee\" können Schutzherren die vom System voreingestellte Formation mit Murphy verwenden, um die vorgesehenen Level unbegrenzt oft zu spielen.\nBeim Spielen der Event–Level können die Erweckten Körper in der Formation nicht angepasst werden.\n<Title:Event–Belohnungen>\nNach dem erstmaligen Abschluss einer Level–Herausforderung kann eine Probebelohnung auf der Event–Oberfläche abgeholt werden."
  },
  Activity_48852_ActivityName = {
    Text = "Dornenkönigin"
  },
  Activity_48852_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des Events „Königin der Dornen\" können Schutzherren voreingestellte Systemteams mit Wanda verwenden, um bestimmte Level unbegrenzt oft zu spielen.\nBeim Spielen der Event-Level können keine Änderungen an den Erweckten Körpern in der Teamaufstellung vorgenommen werden.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss einer Level-Herausforderung können Probebelohnungen in der Event-Oberfläche abgeholt werden."
  },
  Activity_48853_ActivityName = {
    Text = "Namenloses Gedicht"
  },
  Activity_48853_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des „Namenloses Gedicht\"-Events können Schutzherren voreingestellte Systemteams mit Horla verwenden, um bestimmte Level unbegrenzt zu erleben.\nBeim Erleben der Event-Level sind Änderungen an den Erweckten Körpern in der Teamaufstellung nicht erlaubt.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss der Level-Herausforderung können Spieler Probebelohnungen in der Event-Oberfläche abholen."
  },
  Activity_48854_ActivityName = {
    Text = "Glücksdetektiv"
  },
  Activity_48854_ActivityTips = {
    Text = "<Title:Event–Regeln>\n Während des Events „Glücksdetektiv\" können Schutzherren die vom System voreingestellten Formationen mit Ryker verwenden, um die vorgesehenen Level unbegrenzt oft zu spielen.\nBeim Spielen der Event–Level können die Erweckten Körper in der Formation nicht angepasst werden. \n<Title:Event–Belohnungen>\n Nach dem erstmaligen erfolgreichen Abschluss der Level–Herausforderung können Probebelohnungen auf der Event–Oberfläche abgeholt werden."
  },
  Activity_48855_ActivityName = {Text = "Sumpfloch"},
  Activity_48855_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des Events „Schlammblüte\" können Schutzherren voreingestellte Systemteams mit Lily verwenden, um bestimmte Level unbegrenzt oft zu spielen.\nBeim Spielen der Event-Level können keine Änderungen an den Erweckten Körpern in der Teamaufstellung vorgenommen werden.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss einer Level-Herausforderung können Probebelohnungen in der Event-Oberfläche abgeholt werden."
  },
  Activity_48856_ActivityName = {
    Text = "Dame in Rot"
  },
  Activity_48856_ActivityTips = {
    Text = "<Title:Event–Regeln>\nWährend des Events „Dame in Rot\" können Schutzherren die vom System voreingestellte Formation mit Sorel verwenden, um die vorgesehenen Level unbegrenzt oft zu spielen.\nBeim Spielen der Event–Level können die Erweckten Körper in der Formation nicht angepasst werden.\n<Title:Event–Belohnungen>\nNach dem erstmaligen Abschluss einer Level–Herausforderung kann eine Probebelohnung auf der Event–Oberfläche abgeholt werden."
  },
  Activity_49249_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_49249_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_49405_ActivityName = {
    Text = "Geständnis-Ereignis Rabatt-Freischaltungsaktion"
  },
  Activity_49406_ActivityName = {
    Text = "Affinitätsverdopplungsaktivität"
  },
  Activity_51127_ActivityName = {
    Text = "Geschichte Magie·Lichtkopie"
  },
  Activity_51127_ActivityPlot = {
    Text = "Die Aufgaben, die Puppe zuweist, sind nie einfach.\nAuch wenn sie die Leute mehrmals daran erinnerte, „Spaß zu haben“, wie kann ein Hüter nicht nervös sein, wenn er zum ersten Mal mit einer Gruppe von Erweckern aufbricht?\nAber denk daran, „Spaß zu haben“"
  },
  Activity_51127_ActivityStageEndContent = {
    Text = "Das Event ist beendet. Derzeit ist nur der „Magie-Skript-Laden\" verfügbar."
  },
  Activity_51127_ActivityTips = {
    Text = "<Title:Veranstaltungsübersicht>\n1. Das Gameplay-Event „Die Magie der Geschichte \" ist für begrenzte Zeit zurück! Schutzherren können den „Magischen Skriptladen\" und die „Erfolgsbelohnungen \" aufrufen, um das exklusive Schicksrad „35mm Magie\" und den exklusiven Avatar „Im Namen des Silbernen Schlüssels: Lily \" erneut zu erhalten!\n2. Während des Events ist „Spezialmission: Die Magie der Geschichte\" für begrenzte Zeit kostenlos zugänglich.\n\n<Title:Eventzeitraum>\n1. Vom 3. Juni, 9:00 Uhr bis zum 17. Juni, 9:00 Uhr(GMT+8) können alle Inhalte der Eventvorstellung besucht werden.\n2. Vom 17. Juni, 9:00 Uhr bis zum 24. Juni, 9:00 Uhr(GMT+8) sind nur noch der „Magische Skriptladen \" und die „Erfolgsbelohnungen\" zugänglich; andere Inhalte sind beendet und können nicht mehr besucht werden.\n\n<Title:Skriptgeheimnis>\n1. „Drehbuchverwirrung \" besteht aus 9 Materialstufen, wobei täglich automatisch eine Stufe freigeschaltet wird. Nach dem Freischalten muss die vorherige Spezialmissionsstufe abgeschlossen werden, um sie herausfordern zu können.\n2. Jede Herausforderung verbraucht 60 Menophin-Punkte. Erfolgreiche Herausforderungen belohnen euch mit der Eventwährung „Wandernde Inspiration\" und Kultivierungsmaterialien. Das Abschließen der Materialstufen in diesem Event unterstützt die Wiederholung.\n3. Ihr könnt die Unterstützung von Absolventen und „Resonanz: Regisseur-Phasenwert \" nutzen, um Stufen leichter abzuschließen.\n\n<Title:Inspirationsbonus>\n1. Schutzherren mit bestimmten Erweckten Körpern oder Schicksrädern(nicht im Lineup erforderlich) erhalten zusätzliche Dropboni für „Wandernde Inspiration\" in den Aufgabenbelohnungen von „Drehbuchverwirrung \"(einschließlich Wiederholung). Die spezifischen Boni lauten wie folgt:\nErweckter Körper „Lily\": Erwachen 0/1/2/3 und höher, Bonus 20%/30%/40%/50%\nSSR-Schicksrad „Gnade durch Schmerz \": Stapeln 0/1/2/3 und höher, Bonus 20%/30%/40%/50%\nSR-Schicksrad „35mm Magie\": Stapeln 0/1/2/3 und höher, Bonus 20%/30%/40%/50%\n2. Die „Inspirationsboni \" verschiedener Erweckter Körper oder Schicksräder stapeln sich.\n\n<Title:Resonanz: Regisseur-Phasenwert>\n1. Schutzherren können „Herz der Darbietung\" durch das Abschließen von Eventerfolgen erwerben.\n2. Das Verbrauchen von „Herz der Darbietung \" zur Aktivierung von „Resonanz: Regisseur-Phasenwert\" macht Schutzherren im Event-Gameplay „Drehbuchverwirrung \" und „Spezialmission: Die Magie der Geschichte\" stärker und verbessert die Belohnungen an „Wandernder Inspiration \" und Synchro-Rate, die nach dem Abschließen von „Drehbuchverwirrung\"-Herausforderungen erhalten werden.\n\n<Title:Erfolgsbelohnungen>\n1. Das Abschließen von Erfolgsaufgaben gewährt den exklusiven Avatar „Im Namen des Silbernen Schlüssels: Lily \", die Eventwährung „Wandernde Inspiration\" und Silber.\n2. Beinhaltet 25 Aufgaben: jede Stufe von „Drehbuchverwirrung \" einmal abschließen, jedes Reich-Team nutzen, um „Drehbuchverwirrung\" 1/2 Mal abzuschließen, jedes Untersuchungsevent in „Spezialmission: Die Magie der Geschichte \" einmal abschließen und alle Eventerfolge abschließen.\n\n<Title:Spezialmission>\n1. Während des Events kann „Spezialmission: Die Magie der Geschichte\" kostenlos freigeschaltet werden.\n2. In „Spezialmission: Die Magie der Geschichte \" treten Schutzherren mit einer speziellen Teamkonfiguration an, die die voreingestellte Story-Figur „Lily\" enthält.\n\n<Title:Wiederbelebungsentschädigung>\n1. Schutzherren, die zuvor „Spezialmission: Die Magie der Geschichte \" freigeschaltet haben, erhalten beim erneuten Freischalten während dieses Wiederbelebungsevents eine Entschädigung von „Wandernde Inspiration\"*1000.\nSchutzherren, die zuvor den exklusiven Avatar „Im Namen des Silbernen Schlüssels: Lily \" erhalten haben, erhalten wiederholte Belohnungen automatisch in „Wandernde Inspiration\"*3000 umgewandelt.\nSchutzherren, die zuvor das Resonanz-Aktivierungsmaterial „Herz der Darbietung \" erhalten haben, erhalten jedes zusätzlich erhaltene „Herz der Darbietung\" automatisch in „Rosenskript \" *5000 umgewandelt."
  },
  Activity_51127_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_51611_ActivityName = {
    Text = "Die Magie der Geschichte"
  },
  Activity_51611_ActivityTips = {
    Text = "<Title:Teilnahmebedingungen>\n· Nach dem Abschluss von „Ermittlungsoperation„ 2-9 im Normalmodus kann teilgenommen werden.\n<Title:Ermittlungsereignis>\n· Während des Events wird täglich ein neues Ermittlungsereignis aus „Die Magie der Geschichten„ vorgestellt. Die Hüter können ohne Verbrauch von Inventar ermitteln, und nach Abschluss des Ermittlungsereignisses erhalten sie Belohnungen wie reiner Kern, Ermittlungsabzeichen und Erfahrungen des Hüters.\n· Nach dem Ende des Events wird der Fortschritt in der Untersuchung von „Die Magie der Geschichten„ beibehalten. Die Hüter können D-Juwelen in den Aufzeichnungen verbrauchen, um nicht freigeschaltete Ermittlungen zu aktivieren und nach Abschluss der während des Events nicht abgeschlossenen Ermittlungsereignisse können sie die gleichen Belohnungen wie während des Events erhalten.<Title:Zeitlich begrenzte Belohnung>\n· Während des Events werden zeitlich begrenzte Belohnungen angeboten. Die Hüter können reinen Kern, Stein der Weisen und Silberbelohnungen erhalten, nachdem sie den Normalmodus von „Die Magie der Geschichten„ abgeschlossen und das entsprechende Ermittlungsereignis vollzogen haben! Zeitlich begrenzte Belohnungen sind nur während des Events verfügbar, nach dem Ende des Events können sie nicht mehr abgeschlossen oder erhalten werden"
  },
  Activity_51888_ActivityName = {
    Text = "Verfluchung"
  },
  Activity_51905_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_51905_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_52040_ActivityName = {
    Text = "Tieftauchritual"
  },
  Activity_52040_ActivityPlot = {
    Text = "Im Spiegelbild der Tiefsee zerfällt der Traum des Königs, das Reich der Götter ist verfallen.\nSie kommt aus alten Träumen, tritt in die Ruinen der Zukunft.\nSie fragt den Abgrund, der Abgrund schweigt.\nSie opfert dem Abgrund, und nur sie selbst antwortet"
  },
  Activity_52040_ActivityStageEndContent = {
    Text = "Event beendet, nur Teilnahme an „Antwort der Tiefe\" möglich"
  },
  Activity_52040_ActivityTips = {
    Text = "<Title:Ereignisübersicht>\n1. Während des Ereignisses können Schutzherren über zeitlich begrenzte Spielmodi wie „Emergenz des Göttlichen Reiches“, „Dekret des Königs“ und „Erfolgsbelohnungen“ Ereigniswährung sammeln. Die Ereigniswährung kann in „Antwort des Abgrunds“ verwendet werden, um Gegenstandsbelohnungen zu erhalten, darunter das ereignisexklusive SR-Schicksrad „Ruf der Tiefe“, Stein der Weisen, Unbefleckter Kern und Lumenkern.\n2. „Abweichende Traumwelt: Entweihung“ ist während des Ereignisses kostenlos zugänglich.\n\n<Title:Ereignisdauer>\n1. Vom 17. Juni um 9:00 Uhr bis zum 1. Juli um 9:00 Uhr (GMT+8) sind alle Ereignisinhalte verfügbar.\n2. Vom 1. Juli um 9:00 Uhr bis zum 8. Juli um 9:00 Uhr (GMT+8) sind nur „Antwort des Abgrunds“ und „Erfolgsbelohnungen“ verfügbar; andere Inhalte sind nicht zugänglich.\n\n<Title:Emergenz des Göttlichen Reiches>\n1. „Emergenz des Göttlichen Reiches“ umfasst 5 Stufen, von denen alle 2 Tage eine freigeschaltet wird.\n2. Jede Herausforderung kostet 120 Menophin, und erfolgreiche Herausforderungen gewähren die Ereigniswährungen „Tränen des Priesters“, „Sanguis der Priester“ und „Sieder's Mark“. Für doppelte Belohnungen werden 240 Menophin benötigt; während sich die Missionsbelohnungen verdoppeln, bleiben die Zuneigungsbelohnungen unverändert.\n3. Nach Erreichen von 100 % bei den „Erfolgsbelohnungen“ schaltest du die Funktion „Wiederholen“ für abgeschlossene Stufen frei. Jedes „Wiederholen“ verbraucht 120 Menophin. Hinweis: Durch „Wiederholen“ wird keine Zuneigung erhalten.\n4. Du kannst Alumni-Hilfe und „Resonanz: Abyssale Zeremonie“ nutzen, um das Abschließen der Stufen zu erleichtern.\n\n<Title:Opfergabe-Bonus>\n1. Bestimmte Erwecker oder Schicksräder im Besitz von Schutzherren (müssen nicht aufgestellt werden) erhöhen die Beuterate von „Tränen des Priesters“, „Sanguis der Priester“ und „Sieder's Mark“ in „Emergenz des Göttlichen Reiches“ (einschließlich Wiederholung). Die Boni betragen:\nErwecker „Miryam“: Erwachen 0/1/2/3+; Bonus 20 %/30 %/40 %/50 %\nSSR-Schicksrad „Fromme Kraft“: Verstärkung 0/1/2/3+; Bonus 20 %/30 %/40 %/50 %\nSR-Schicksrad „Ruf der Tiefe“: Verstärkung 0/1/2/3+; Bonus 20 %/30 %/40 %/50 %\n2. Boni von verschiedenen Erweckern oder Schicksrädern sind stapelbar.\n\n<Title:Resonanz: Abyssale Zeremonie>\n1. Schutzherren können „Glaube“ durch das Abschließen von Ereigniserfolgen erhalten.\n2. Die Verwendung von „Glaube“ zur Aktivierung von „Resonanz: Abyssale Zeremonie“ gewährt folgende Boni:\n(1) Stärkt Schutzherren in „Emergenz des Göttlichen Reiches“ für einfachere Herausforderungen.\n(2) Erhöht die Ereigniswährung aus Herausforderungen in „Emergenz des Göttlichen Reiches“.\n(3) Schaltet das Ereignisspiel „Dekret des Königs“ frei.\n\n<Title:Dekret des Königs>\nDas Aktivieren der Resonanz „Opferprüfung“ gewährt jede Stunde 60 „Tränen des Priesters“, bis zu 25 Stunden lang lagerbar.\n\n<Title:Antwort des Abgrunds>\n1. „Antwort des Abgrunds“ bietet drei Altäre, die wie folgt freigeschaltet werden:\n„Altar der Tränen“: Öffnet am 17. Juni um 9:00 Uhr.\n„Altar des Blutes“: Öffnet am 19. Juni um 9:00 Uhr.\n„Altar der Seelen“: Öffnet am 21. Juni um 9:00 Uhr.\n2. Jede Opfergabe verbraucht 500 „Tränen des Priesters“/„Sanguis der Priester“/„Sieder's Mark“ und gewährt fünf zufällige Gegenstandsbelohnungen vom Altar.\n3. Die Gegenstandsbelohnungen jedes Altars sind in „Segen des Göttlichen Reiches“ und „Gewöhnliche Belohnungen“ unterteilt. Durch Zurücksetzen können bestimmte Gegenstandsmengen wieder aufgefüllt werden:\n(1) Erste zwei Zurücksetzungen: Wenn „Segen des Göttlichen Reiches“ aufgebraucht sind, können Schutzherren zurücksetzen, wodurch die Mengen von „Segen des Göttlichen Reiches“ und „Gewöhnliche Belohnungen“ wieder aufgefüllt werden; weitere Opfergaben sind möglich, bis „Gewöhnliche Belohnungen“ erschöpft sind, was ein Zurücksetzen erfordert, um fortzufahren.\n(2) Ab der dritten Zurücksetzung: Beim Zurücksetzen werden nur „Gewöhnliche Belohnungen“ aufgefüllt, „Segen des Göttlichen Reiches“ nicht.\n\n<Title:Abweichende Traumwelt>\n1. „Abweichende Traumwelt“ ist eine neue Art von Ermittlungseinsatz, bei der die textliche Darstellung gegenüber herkömmlichen Story-Durchläufen im Vordergrund steht.\n2. In „Abweichende Traumwelt: Entweihung“ verbindest du dich mit Miryams Geist, um ihre Erinnerungen zu lesen, und wirst Zeuge ihrer kindlichen Kämpfe in Lemuria, ihrer glaubensgetriebenen Verwirrung und Konflikte sowie ihres Weges zur Retterin und Zerstörerin ...\n3. „Abweichende Traumwelt: Entweihung“ ist während des Ereignisses kostenlos. Alle 2 Tage starten neue Ereignisse, und das Abschließen gewährt Silberkern und das ereignisexklusive SR-Schicksrad „Ruf der Tiefe“ in den Erfolgsbelohnungen, die nur während des Ereignisses verfügbar sind.\n4. Nach dem Ereignis bleibt der Fortschritt in „Abweichende Traumwelt: Entweihung“ erhalten. Falls es während des Ereignisses nicht freigeschaltet wurde, kann es danach mit 7 „Realitätsanfängen“ freigeschaltet werden.\n5. Unabhängig vom Ereigniszeitraum gewährt das Abschließen von „Abweichende Traumwelt: Entweihung“ eine „Posse: Meeresopfer“.\n\n\n\n"
  },
  Activity_52040_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_53727_ActivityName = {
    Text = "Rückkehr-Tag"
  },
  Activity_53727_ActivityTips = {
    Text = "<Title:Event-Übersicht>\n·„Heimkehrtag\"-Aufgaben sind in 4 Gruppen unterteilt und werden am 1., 2., 3. und 4. Tag des Events freigeschaltet.\n·Geheimnisträger können durch Abschluss der „Heimkehrtag\"-Aufgaben „Heimkehr-Einladungen\" erhalten.\n·Mit „Heimkehr-Einladungen\" können im „Heimkehr-Laden\" wertvolle Belohnungen eingelöst werden"
  },
  Activity_53728_ActivityName = {
    Text = "Neue Reise unterstützen"
  },
  Activity_53728_ActivityTips = {
    Text = "<Title:Aktivitätsübersicht>\n·Während der „Unterstütze die neue Reise \"-Aktivität erhalten Hüter nach dem Abschluss der „Präparatveredelung\", „trübes Nachbild \", „Meerestiefenresiduum\", „Organisches Residuum \", „Dimensionsresiduum\", „Chaos-Schwarm \", „Ruinen von Ponape\", „Wurmnest \" und „Schwarzschild-Raumzeit\" die „Rosenskript \" und Materialbelohnungen doppelt, täglich insgesamt 6 Mal. \n·Die an dem Tag nicht genutzten Doppelbelohnungen werden am nächsten Tag um 9 Uhr(GMT+8) zurückgesetzt. Bitte denkt daran, sie rechtzeitig zu nutzen~"
  },
  Activity_53729_ActivityName = {
    Text = "Schulanfangs-Anmeldung"
  },
  Activity_53729_ActivityTips = {
    Text = "<Title:Ereignisübersicht>\nSchutzherren können die tägliche Anmeldebelohnung nach dem täglichen Anmelden im „Schulanfangsbericht\" einfordern.\nDie Belohnungen werden nacheinander basierend auf den kumulierten Anmeldungen der Schutzherren freigeschaltet, und die täglichen Anmeldebelohnungen werden um 9:00 Uhr (GMT+8) aktualisiert."
  },
  Activity_53829_ActivityName = {
    Text = "Mit der Roseninschrift"
  },
  Activity_53829_ActivityPlot = {
    Text = "Prächtige Gold-Diamanten, schillernde Perlen...\nUnzählige extravagante Verzierungen gaben ihr die Illusion, eine Kaiserin zu sein.\nNun ist sie entschlossen, diese Illusion für immer zu bewahren."
  },
  Activity_53829_ActivityStageEndContent = {
    Text = "Das Event ist beendet. Derzeit ist nur die „Goldene Rote Feier\" verfügbar."
  },
  Activity_53829_ActivityTips = {
    Text = "<Title:Aktivitätsübersicht>\n1. Während der Veranstaltung können Schutzherren durch die zeitlich begrenzten Spielmodi „Rosen-Erinnerungen \" und „Erreichungsbelohnung\" die Eventwährung „Federfächer der Beschwörung \" sammeln. „Federfächer der Beschwörung\" können im „Goldroten Fest \" gegen reichhaltige Belohnungen eingelöst werden, darunter das eventexklusive SR-Schicksrad „Millionen liebevolle Blicke\", „Unbefleckter Kern \", „Lumenkern\", „Weisheitsstein Splitter \", „Mimetische Kristall\" usw. \n2. Während der Veranstaltung können durch das Abschließen der Aufgaben der „Erreichungsbelohnung \" das eventexklusive Profilbild „Im Namen des Silbernen Schlüssels: Sorel\", das eventexklusive SR-Schicksrad „Millionen liebevolle Blicke \", Silberkern und eine große Menge an Eventwährung „Federfächer der Beschwörung\" erhalten werden. \n3. Während der Veranstaltung wird „Sondereinsatzdokument: Rosenhymne \" kostenlos geöffnet. \n\n<Title:Aktivitätszeit>\n1. 1. Juli 9:00 - 15. Juli 9:00(GMT+8), alle Veranstaltungsinhalte sind teilnehmbar. \n2. 15. Juli 9:00 - 22. Juli 9:00(GMT+8), nur „Goldrotes Fest\" und „Erreichungsbelohnung \" bleiben erhalten, andere Inhalte sind beendet und nicht mehr teilnehmbar. \n\n<Title:Rosen-Erinnerungen>\n1. „Rosen-Erinnerungen\" umfasst 9 Level, die täglich automatisch 1 freigeschaltet werden. \n2. Jede Herausforderung verbraucht „Menophin \" × 120. Bei der Herausforderung verschiedener Level gibt es neben unterschiedlichen Materialdrops auch die Eventwährung „Federfächer der Beschwörung\". \n3. Die Level dieser Veranstaltung sind direkte Kampfmateriallevel, die nach dem Abschluss reproduziert werden können! Jede „Reproduktion \" verbraucht „Menophin\" × 120. \n4. Bitte beachten: Bei der Nutzung der „Reproduktions \"-Funktion kann die Synchronisierungsrate nicht erhalten werden. \n\n<Title:Fächerbonus>\n1. Schutzherren, die bestimmte Erwecker oder Schicksräder besitzen(nicht im Team erforderlich), können den „Federfächer der Beschwörung\"-Bonus in den Belohnungen der „Rosen-Erinnerungen \"-Level erhalten(einschließlich Reproduktion). Die spezifischen Boni sind wie folgt: \n· Erwecker „Sorel\": Erwachen 0/1/2/3 und höher, Bonus 20%/30%/40%/50% \n· SSR-Schicksrad „Im Namen der Rose \": Stapelposition 0/1/2/3 und höher, Bonus 20%/30%/40%/50% \n· SR-Schicksrad „Millionen liebevolle Blicke\": Stapelposition 0/1/2/3 und höher, Bonus 20%/30%/40%/50% \n2. Verschiedene Erwecker oder Schicksräder werden kumulativ für den „Fächerbonus \" berechnet. \n\n<Title:Sondereinsatzdokument>\n1. Während der Veranstaltung erhalten Schutzherren, die „Sondereinsatzdokument: Rosenhymne\" bereits freigeschaltet haben, eine Entschädigung von „Federfächer der Beschwörung \" × 600, wenn sie es erneut freischalten. \n2. In „Sondereinsatzdokument: Rosenhymne\" werden die Schutzherren mit einem speziellen Team, das die Handlungsvoreinstellung „Sorel \" enthält, Herausforderungen durchführen."
  },
  Activity_53829_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_54375_ActivityName = {Text = "Rosenhymne"},
  Activity_54375_ActivityPlot = {
    Text = "Meine Damen und Herren,\nDie sanfte Nacht hat begonnen, also bereitet eure feinen Getränke vor.\nDies ist eine lange Geschichte; lasst sie uns langsam erzählen..."
  },
  Activity_54375_ActivityTips = {
    Text = "<Title:Teilnahmebedingungen>\nSchließe „Ermittlungseinsatz \" 2–9(Normal) ab, um teilzunehmen.\n<Title:Ermittlungsereignis>\nWährend des Eventzeitraums wird täglich ein neues Ermittlungsereignis aus „Rosenhymne\" freigeschaltet. Schutzherren können Ermittlungen freischalten und durchführen, ohne Inventar zu verbrauchen. Nach Abschluss des Ermittlungsereignisses können Belohnungen wie Unbefleckter Kern, Ermittlungswappen und Schutzmeister-Erfahrung erhalten werden.\nNach Ende des Events bleibt der Ermittlungsfortschritt von „Rosenhymne \" erhalten, und Schutzherren können im Sondereinsatzdokument Fusionsperlen verbrauchen, um nicht abgeschlossene Ermittlungen freizuschalten. Das Abschließen nicht abgeschlossener Ermittlungsereignisse während des Eventzeitraums gewährt ebenfalls Belohnungen, die mit denen während des Events übereinstimmen.<Title:Zeitlich begrenzte Belohnungen>\nWährend des Events sind zeitlich begrenzte Belohnungen verfügbar. Schutzherren können Unbefleckter Kern, Stein der Weisen und Silber erhalten, nachdem sie „Rosenhymne\"(Normalmodus) abgeschlossen und die Ermittlungsereignisse von „Rosenhymne \" beendet haben! Zeitlich begrenzte Belohnungen sind nur während des Eventzeitraums verfügbar und können nach Ende des Events nicht mehr abgeschlossen oder eingefordert werden."
  },
  Activity_54402_ActivityName = {
    Text = "Spaltungsopfer·Chaos"
  },
  Activity_54402_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des „Spaltungsopfer·Chaos\"-Events können Schutzherren voreingestellte Systemteams mit „24\" verwenden, um bestimmte Level unbegrenzt zu erleben.\nBeim Spielen der Event-Level können keine Änderungen an den Erweckten Körpern in der Teamaufstellung vorgenommen werden.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss einer Level-Herausforderung können Probebelohnungen in der Event-Oberfläche abgeholt werden."
  },
  Activity_54403_ActivityName = {
    Text = "Türschlüssel"
  },
  Activity_54403_ActivityTips = {
    Text = "<Title:Event–Regeln>\nWährend des Events „Türschlüssel\" können Schutzherren die vom System voreingestellte Formation mit Tawil verwenden, um die vorgesehenen Level unbegrenzt oft zu spielen.\nBeim Spielen der Event–Level können die Erweckten Körper in der Formation nicht angepasst werden.\n<Title:Event–Belohnungen>\nNach dem erstmaligen Abschluss einer Level–Herausforderung kann eine Probebelohnung auf der Event–Oberfläche abgeholt werden."
  },
  Activity_54404_ActivityName = {
    Text = "Bischof der Güte"
  },
  Activity_54404_ActivityTips = {
    Text = "<Title:Event–Regeln>\n Während des Events „Bischof der Güte\" können Schutzherren die vom System voreingestellte Formation mit Salvador verwenden, um die vorgesehenen Level unbegrenzt oft zu spielen.\nBeim Spielen der Event–Level können die Erweckten Körper in der Formation nicht angepasst werden. \n<Title:Event–Belohnungen>\n Nach dem erstmaligen Abschluss der Level–Herausforderung können die Probebelohnungen auf der Event–Oberfläche abgeholt werden."
  },
  Activity_54405_ActivityName = {
    Text = "Spaltungsopfer·Überdimensional"
  },
  Activity_54405_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des Events „Spaltungsopfer·Überdimensional\" können Schutzherren voreingestellte Systemteams mit „24\" verwenden, um bestimmte Level unbegrenzt oft zu spielen.\nBeim Spielen der Event-Level können keine Änderungen an den Erweckten Körpern in der Teamaufstellung vorgenommen werden.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss einer Level-Herausforderung können Probebelohnungen in der Event-Oberfläche abgeholt werden."
  },
  Activity_54406_ActivityName = {
    Text = "Meerestapfer"
  },
  Activity_54406_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des „Meerestapfer\"-Events können Schutzherren voreingestellte Systemteams mit Miryam verwenden, um bestimmte Level unbegrenzt zu erleben.\nBeim Erleben der Event-Level sind Änderungen an den Erweckten Körpern in der Teamaufstellung nicht erlaubt.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss der Level-Herausforderung können Spieler Probebelohnungen in der Event-Oberfläche abholen."
  },
  Activity_54407_ActivityName = {
    Text = "Ewiger Sänger"
  },
  Activity_54407_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des „Ewiger Sänger\"-Events können Schutzherren voreingestellte Systemteams mit Hameln verwenden, um bestimmte Level unbegrenzt zu erleben.\nBeim Erleben der Event-Level sind Änderungen an den Erweckten Körpern in der Teamaufstellung nicht erlaubt.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss der Level-Herausforderung können Spieler Probebelohnungen in der Event-Oberfläche abholen."
  },
  Activity_54408_ActivityName = {
    Text = "Seelensammlerin"
  },
  Activity_54408_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des „Seelensammlerin\"-Events können Schutzherren voreingestellte Systemteams mit Helot: Kette verwenden, um bestimmte Level unbegrenzt zu erleben.\nBeim Erleben der Event-Level sind Änderungen an den Erweckten Körpern in der Teamaufstellung nicht erlaubt.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss der Level-Herausforderung können Spieler Probebelohnungen in der Event-Oberfläche abholen."
  },
  Activity_54409_ActivityName = {
    Text = "Spaltungsopfer·Tiefe See"
  },
  Activity_54409_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des Events „Spaltungsopfer·Tiefe See\" können Schutzherren voreingestellte Systemteams mit „24\" verwenden, um bestimmte Level unbegrenzt oft zu spielen.\nBeim Spielen der Event-Level können keine Änderungen an den Erweckten Körpern in der Teamaufstellung vorgenommen werden.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss einer Level-Herausforderung können Probebelohnungen in der Event-Oberfläche abgeholt werden."
  },
  Activity_54410_ActivityName = {
    Text = "Spaltungsopfer · Fleisch"
  },
  Activity_54410_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des Events „Spaltungsopfer · Fleisch\" können Schutzherren voreingestellte Systemteams mit „24\" verwenden, um bestimmte Level unbegrenzt oft zu spielen.\nBeim Spielen der Event-Level können keine Änderungen an den Erweckten Körpern in der Teamaufstellung vorgenommen werden.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss einer Level-Herausforderung können Probebelohnungen in der Event-Oberfläche abgeholt werden."
  },
  Activity_54411_ActivityName = {
    Text = "Korruptes Gehirn"
  },
  Activity_54411_ActivityTips = {
    Text = "<Title:Aktivitätsregeln>\n· Während der Aktivität „Verfaulter Kopf“ können Hüter Systemvorlagen-Teams, die „Schmelzblüte Dorei“ enthalten, verwenden, um unbegrenzt oft die festgelegten Ebenen zu spielen.\n· Während des Spielens der Aktivitätsebenen ist es nicht möglich, die erwachten Charaktere im Team zu verändern.\n<Title:Aktivitätsbelohnungen>\n· Nachdem die Ebenenherausforderung zum ersten Mal erfolgreich abgeschlossen wurde, kann im Aktivitätsinterface eine Probierspiel-Belohnung abgeholt werden."
  },
  Activity_54521_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_54521_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_54522_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_54522_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_54523_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_54523_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_54524_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_54524_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_54525_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_54525_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_54526_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_54526_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_54527_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_54527_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_54596_ActivityName = {
    Text = "Geschenk des Wissens"
  },
  Activity_54596_ActivityTips = {
    Text = "<Title:Aktivitätsvorstellung>\n1. Nach Abschluss der festgelegten Aufgaben können Geheimnisträger die reichhaltigen Belohnungen wie “Protoparadies“, “Drehbuch“, “Prototypenhorizont“, “Schleifenmaster“, “Seelenrückkehrkern“, “Rückspulenkern des Schicksals“ sowie die exklusiven Erwecker und Schicksräder aus dem “Vergessenes Kapitel“ und “Sternekapitel“ erhalten. Zudem gibt es die exklusiven Belohnungen wie den Aktivitäts-spezifischen Avatar-Rahmen “Silbernes Rechteck“ und die Beschleunigung der Schutzmeister-Erfahrung!\n2. Diese Aktivität ist dauerhaft verfügbar. Nach Abschluss aller Aufgaben und dem Einlösen aller Belohnungen endet die Aktivität am nächsten Tag um 9:00 Uhr (GMT+8) und wird nicht mehr angezeigt.\n\n<Title:Höchstes Lob>\n1. Durch das Abschließen der festgelegten Aufgaben kann der Effekt “Höchstes Lob“ erhalten werden, der die Schutzmeister-Erfahrung beschleunigt, maximal bis zu 100%. Wenn mehrere “Höchstes Lob“-Effekte gleichzeitig vorhanden sind, wird der höchste Beschleunigungseffekt verwendet.\n2. Bei der Freischaltung oder dem Erhalt eines höheren “Höchstes Lob“-Effekts wird sofort zusätzliche Schutzmeister-Erfahrung gemäß dem Beschleunigungsanteil und der aktuell beschleunigbaren Gesamtmenge an Schutzmeister-Erfahrung gewährt.\n3. Nach der Freischaltung von “Höchstes Lob“ erhält der Schutzmeister bei jedem Erhalt von Schutzmeister-Erfahrung zusätzlich die entsprechende Menge an Erfahrung gemäß dem Beschleunigungsanteil.\n4. Bitte beachten Sie, dass die zusätzliche Schutzmeister-Erfahrung, die durch “Höchstes Lob“ gewährt wird, nicht in die insgesamt beschleunigbare Schutzmeister-Erfahrung einfließt.\n5. Aktuell beschleunigbare Schutzmeister-Erfahrung insgesamt: {s1}.\n6. Bisher durch Beschleunigung erhaltene zusätzliche Schutzmeister-Erfahrung: {s2} ({s3}%)."
  },
  Activity_55110_ActivityName = {
    Text = "Bevor der Frühling verwelkt"
  },
  Activity_55110_ActivityPlot = {
    Text = "Das Lachen der Mädchen hallte im Garten wider, der noch nicht in Flammen stand.\nVerweile in dieser schönen Vergangenheit, mein Freund.\nHöre den Frühling, der noch nicht verblüht ist, leise Geschichten aus der Vergangenheit erzählen"
  },
  Activity_55110_ActivityStageEndContent = {
    Text = "Event beendet, nur Teilnahme an „Colettes Blumenhaus\" möglich"
  },
  Activity_55110_ActivityTips = {
    Text = "<Title:Aktivitätsübersicht>\n1. Während der Aktivität können Geheimnisträger durch zeitlich begrenzte Spielmodi „Garten der Erinnerungen„, „Kuss der Muse„ und „Belohnungen für Erfolge„ drei Arten von „Dichtungen„ sammeln. Diese „Dichtungen„ können im „Kolettes Blumenhaus„ gegen Gegenstandsbelohnungen eingetauscht werden, einschließlich des aktivitätsbegrenzten SR-Schicksalsrads „Blumen und Gedichte der Vergangenheit„, „Unbefleckter Kern„, „Lumenkern„, „Weisheitsstein Splitter„, „Mimetische Kristall„ usw. \n2. Während der Aktivität wird das „Sondereinsatzdokument: Rosenresidenz„ kostenlos freigeschaltet. \n\n<Title:Aktivitätszeit>\n1. 15. Juli 9:00 - 29. Juli 9:00 (GMT+8), alle Aktivitätsinhalte sind verfügbar. \n2. 29. Juli 9:00 - 5. August 9:00 (GMT+8), nur „Kolettes Blumenhaus„ und „Belohnungen für Erfolge„ bleiben erhalten, alle anderen Inhalte sind beendet und nicht mehr verfügbar. \n\n<Title:Garten der Erinnerungen>\n1. „Garten der Erinnerungen„ umfasst 5 Levels, die alle 2 Tage automatisch freigeschaltet werden. \n2. Jeder Versuch verbraucht „Menophin„ × 120. Bei erfolgreichem Abschluss erhält man die Aktivitätswährung „melancholische Poesie„, „Poem des Bedauerns„ und „Fröhliches Gedicht„. \n3. Nach dem Abschluss eines Levels wird die „Reproduktions„-Funktion für dieses Level freigeschaltet. Bitte beachten: Bei der Nutzung der „Reproduktions„-Funktion kann keine Synchronisationsrate erzielt werden. \n4. Man kann Alumni-Unterstützung und „Resonanz: Gartenklage„ nutzen, um die Level einfacher abzuschließen. \n5. Am 2. Tag nach der Freischaltung eines Levels wird der Wahnsinnsmodus für dieses Level freigeschaltet. Bei erfolgreichem Abschluss des Wahnsinnsmodus gibt es großzügige Belohnungen in Form von Aktivitätswährung. \n6. Bitte beachten: Die Herausforderungen im Wahnsinnsmodus verbrauchen kein Menophin, können nicht reproduziert werden, und nach dem ersten Abschluss gibt es keine weiteren Belohnungen in Form von Aktivitätswährung. \n\n<Title:Dichtungsbonus>\n1. Geheimnisträger, die über bestimmte Erwecker oder Schicksalsräder verfügen (keine Aufstellung erforderlich), können zusätzliche Drops für „melancholische Poesie„, „Poem des Bedauerns„ und „Fröhliches Gedicht„ aus den Belohnungen der Levelaufgaben im „Garten der Erinnerungen„ erhalten (einschließlich Reproduktion). Die spezifischen Boni sind wie folgt: \n· Erwecker „Horla„: Erwachen 0/1/2/3 und höher, Bonus 20%/30%/40%/50% \n· SSR-Schicksalsrad „Der letzte Vers„: Stapelposition 0/1/2/3 und höher, Bonus 20%/30%/40%/50% \n· SR-Schicksalsrad „Blumen und Gedichte der Vergangenheit„: Stapelposition 0/1/2/3 und höher, Bonus 20%/30%/40%/50% \n2. Der „Dichtungsbonus„ verschiedener Erwecker oder Schicksalsräder wird additiv berechnet. \n3. Besonders: Die Belohnungen für den ersten Abschluss der Herausforderungen im Wahnsinnsmodus werden nicht von „Dichtungsbonus„ beeinflusst. \n\n<Title:Resonanz: Gartenklage>\n1. Geheimnisträger können „Ascheherz„ durch das Erfüllen von Aktivitätsleistungen erhalten. \n2. Durch den Verbrauch von „Ascheherz„ wird „Resonanz: Gartenklage„ aktiviert, was folgende Boni gewährt: \n(1)Macht Geheimnisträger in dem Spielmodus „Garten der Erinnerungen„ stärker, wodurch die Herausforderungen einfacher werden. \n(2)Erhöht die erhaltene Aktivitätswährung nach dem Abschluss der Herausforderungen im „Garten der Erinnerungen„. \n(3)Aktiviert den Spielmodus „Kuss der Muse„. \n\n<Title:Kuss der Muse>\n· Nach Aktivierung der Resonanz „Alles wächst„ erhält man jede Stunde automatisch 60 „melancholische Poesie„, maximal 25 Stunden speicherbar. \n· Nach Aktivierung der Resonanz „Gedicht gegen Blume„ erhält man zusätzlich 60 „Poem des Bedauerns„ pro Stunde. \n\n<Title:Kolettes Blumenhaus>\n1. „Kolettes Blumenhaus„ hat insgesamt drei Blumenbeete, die zu folgenden Zeiten geöffnet werden: \n· „Schwertlilienbeet„: 15. Juli 9:00 Uhr. \n· „Glockenblumenbeet„: 17. Juli 9:00 Uhr. \n· „Rosenbeet„: 19. Juli 9:00 Uhr. \n2. Jeder Tausch verbraucht 1000 „melancholische Poesie„/„Poem des Bedauerns„/„Fröhliches Gedicht„ und man erhält zufällig fünf Gegenstandsbelohnungen aus dem Blumenbeet. \n3. Die Gegenstandsbelohnungen jedes Blumenbeets sind in „Spezielle Gegenstände„ und „Normale Gegenstände„ unterteilt. Bei der Rücksetzung kann die verbleibende Anzahl an speziellen Gegenständen auf das Maximum zurückgesetzt werden. Die spezifischen Regeln sind: \n(1)Bei den ersten 2 Rücksetzungen: Wenn keine speziellen Gegenstände mehr vorhanden sind, kann der Geheimnisträger eine Rücksetzung wählen. Nach der Rücksetzung werden die verbleibenden Mengen an speziellen und normalen Gegenständen auf das Maximum zurückgesetzt; man kann auch weiterhin tauschen. Wenn keine normalen Gegenstände mehr vorhanden sind, muss eine Rücksetzung erfolgen, um weiter tauschen zu können. \n(2)Ab der 3. Rücksetzung: Wenn keine normalen Gegenstände mehr vorhanden sind, kann eine Rücksetzung erfolgen, die die verbleibende Menge an normalen Gegenständen auf das Maximum zurücksetzt, spezielle Gegenstände werden nicht mehr zurückgesetzt. \n4. Nach dem 5. August 9:00 Uhr (GMT+8) werden alle nicht getauschten „Dichtungen„ im Verhältnis 1:200 gegen „Goldene Rose ×5000„ umgetauscht. Bitte beachten Sie, dass Geheimnisträger die E-Mails überprüfen. \n\n<Title:Sondereinsatzdokument>\n1. Während der Aktivität wird das „Sondereinsatzdokument: Rosenresidenz„ kostenlos freigeschaltet. Alle 2 Tage wird ein neues Ereignis veröffentlicht. Nach dem Abschluss des „Sondereinsatzdokuments: Rosenresidenz„ können im Belohnungssystem Silberkern, das aktivitätsbegrenzte SR-Schicksalsrad „Blumen und Gedichte der Vergangenheit„ und weitere Belohnungen erhalten werden. Die Belohnungen für Erfolge sind nur während der Aktivität verfügbar und können nach Ende der Aktivität nicht mehr abgeschlossen oder erhalten werden. \n2. Nach Ende der Aktivität bleibt der Fortschritt der Ermittlung im „Sondereinsatzdokument: Rosenresidenz„ erhalten. Sollte das „Sondereinsatzdokument: Rosenresidenz„ während der Aktivität nicht freigeschaltet worden sein, kann es nach Ende der Aktivität weiterhin durch den Verbrauch von „Realitätsanfang„ ×7 freigeschaltet werden. \n3. Unabhängig davon, ob während der Aktivität oder nicht, erhält man nach Abschluss des „Sondereinsatzdokuments: Rosenresidenz„ den „Posse: Frühlingsvers„."
  },
  Activity_55110_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_55457_ActivityName = {
    Text = "Ruhige Spaltung"
  },
  Activity_56427_ActivityName = {
    Text = "Hirte der Seelen·Replik"
  },
  Activity_56427_ActivityPlot = {
    Text = "Er litt für dich, trug deine Plagen.\nDurch sein Fleisch wurdest du geheilt;\nDurch sein Leben wurde dir vergeben"
  },
  Activity_56427_ActivityStageEndContent = {
    Text = "Das Event ist beendet. Derzeit ist nur „Kirchen-Wohltätigkeitsverkauf\" verfügbar."
  },
  Activity_56427_ActivityTips = {
    Text = "<Title:Aktivitätsübersicht>\n1. Während der Veranstaltung können Geheimnisträger durch die zeitlich begrenzten Spielmodi „Pfad der Heiligen Halle„, „Güte der Bürger„ und „Erreichungsbelohnung„ die Aktivitätswährung „Wohltätigkeitsgutscheine„ sammeln. Diese können im „Bazar der Kirche„ gegen zufällige Gegenstände eingetauscht werden, einschließlich des aktivitätsbegrenzten SR Schicksalsrades „Spiegelbild„, Unbefleckter Kern, Lumenkern usw. \n2. Während der Veranstaltung wird „Sondereinsatzdokument: Blutfarbe„ kostenlos geöffnet. Durch das Abschließen der Aktivitätsleistungen können Geheimnisträger zudem das aktivitätsbegrenzte Profilbild „Im Namen des Silbernen Schlüssels: Salvador„ erhalten!\n\n<Title:Aktivitätszeit>\n1. 26. August 9:00 - 9. September 9:00 (GMT+8), alle Inhalte der Veranstaltung sind verfügbar. \n2. 9. September 9:00 - 16. September 9:00 (GMT+8), nur der „Bazar der Kirche„ und die „Erreichungsbelohnung„ bleiben erhalten, andere Inhalte sind beendet und nicht mehr verfügbar.\n\n<Title:Pfad der Heiligen Halle>\n1. Der „Pfad der Heiligen Halle„ umfasst 5 Level, von denen alle 2 Tage automatisch ein neues geöffnet wird. \n2. Jede Herausforderung verbraucht „Menophin„ × 120. Bei erfolgreichem Abschluss der Herausforderung erhält man die Aktivitätswährung „Wohltätigkeitsgutscheine„. \n3. Nach dem Abschluss eines Levels wird die „Reproduktions„-Funktion für dieses Level freigeschaltet. Bitte beachten: Bei Verwendung der „Reproduktions„-Funktion kann die Synchronisationsrate nicht erhalten werden. \n4. Alumni-Helfer und „Resonanz: Abzweigung der Seelen„ können genutzt werden, um dir das Bestehen zu erleichtern. \n\n<Title:Glanzbonus>\n1. Unter dem Einfluss des „Seelenstrahls„ können Geheimnisträger mit bestimmten Erwachten oder Schicksalsrädern (keine Aufstellung erforderlich) die „Wohltätigkeitsgutscheine„ aus den Belohnungen der „Pfad der Heiligen Halle„-Level-Quests zusätzlich steigern (einschließlich Reproduktion). Die genauen Boni sind wie folgt: \n· Erwachter „Salvador„: Erwachen 0/1/2/3 und höher, Bonus 20%/30%/40%/50%. \n· SSR Schicksalsrad „Heilige Schrift„: Stapelposition 0/1/2/3 und höher, Bonus 20%/30%/40%/50%. \n· SR Schicksalsrad „Spiegelbild„: Stapelposition 0/1/2/3 und höher, Bonus 20%/30%/40%/50%. \n2. Die „Glanzboni„ verschiedener Erwachter oder Schicksalsräder werden additiv berechnet. \n3. Besonders, die Belohnung für den ersten Abschluss der Wahnsinnsmodus-Herausforderung wird nicht von den „Glanzboni„ beeinflusst. \n\n<Title:Resonanz: Abzweigung der Seelen>\n1. Geheimnisträger können durch das Abschließen von Aktivitätsleistungen „Buße„ erhalten. \n2. Durch den Verbrauch von „Buße„ wird die „Resonanz: Abzweigung der Seelen„ aktiviert, die folgende Boni gewährt: \n(1) Macht Geheimnisträger in den Aktivitätsmodi „Pfad der Heiligen Halle„ und „Sondereinsatzdokument: Blutfarbe„ stärker, die Herausforderungen werden leichter. \n(2) Erhöht die Synchronisationsrate, die nach dem Abschluss der Herausforderung im „Pfad der Heiligen Halle„ erhalten wird. \n(3) Aktiviert den Aktivitätsmodus „Güte der Bürger„. \n\n<Title:Güte der Bürger>\n1. Nach Aktivierung der Resonanz „leichte Art„ erhält man automatisch stündlich 60 „Wohltätigkeitsgutscheine„, maximal 25 Stunden. \n2. Nach Aktivierung der Resonanz „Sühne, Sühne„ erhält man zusätzlich automatisch stündlich 1800 Rosenskripte. \n\n<Title:Bazar der Kirche>\n1. Der „Bazar der Kirche„ umfasst drei Geschäfte, die zu folgenden Zeiten geöffnet sind: \n· „Mrs. Greys kleiner Laden„: Öffnung am 26. August um 9:00 Uhr. \n· „Großjohns Wunderbasar„: Öffnung am 29. August um 9:00 Uhr. \n· „Smith Sonderverkauf„: Öffnung am 1. September um 9:00 Uhr. \n2. Jeder Austausch kostet 1000 „Wohltätigkeitsgutscheine„ und bringt zufällig fünf Gegenstände aus dem Geschäft. \n3. Die Gegenstandsbelohnungen jedes Geschäfts sind in „spezielle Gegenstände„ und „normale Gegenstände„ unterteilt. Bei der Rücksetzung kann die verbleibende Anzahl der speziellen Gegenstände auf das Maximum zurückgesetzt werden. Die spezifischen Regeln sind: \n(1) Bei den ersten 2 Rücksetzungen: Wenn keine speziellen Gegenstände mehr vorhanden sind, kann der Geheimnisträger die Rücksetzung wählen, die die verbleibenden Mengen der speziellen und normalen Gegenstände auf das Maximum zurücksetzt; man kann auch den Austausch fortsetzen. Wenn keine normalen Gegenstände mehr vorhanden sind, muss eine Rücksetzung durchgeführt werden, um den Austausch fortzusetzen. \n(2) Ab der 3. Rücksetzung: Eine Rücksetzung kann nur durchgeführt werden, wenn keine normalen Gegenstände mehr vorhanden sind. Die Rücksetzung setzt die verbleibende Anzahl der normalen Gegenstände auf das Maximum zurück, spezielle Gegenstände werden nicht mehr zurückgesetzt. \n4. Nach dem 16. September um 9:00 Uhr (GMT+8) werden die verbleibenden „Wohltätigkeitsgutscheine„ nach dem Verhältnis von 200 Stück gegen 5000 Rosenskripte umgetauscht. Bitte überprüfe deine E-Mails, Geheimnisträger.\n\n<Title:Sondereinsatzdokument>\n1. Während der Veranstaltung wird „Sondereinsatzdokument: Blutfarbe„ kostenlos geöffnet. \n2. Nach Ende der Veranstaltung bleibt der Fortschritt der Untersuchung im „Sondereinsatzdokument: Blutfarbe„ erhalten. Wenn es während der Veranstaltung nicht freigeschaltet wurde, kann es nach der Veranstaltung weiterhin durch den Verbrauch von „Realitätsanfang„ × 7 freigeschaltet werden. \n3. Unabhängig davon, ob während der Veranstaltung oder nicht, kann nach dem Abschluss des „Sondereinsatzdokument: Blutfarbe„ das „Posse: Wunderdämmerung„ erhalten werden. \n\n<Title:Replik Kompensation>\n1. Geheimnisträger, die zuvor das „Sondereinsatzdokument: Blutfarbe„ freigeschaltet haben, erhalten während dieser Replikveranstaltung bei erneuter Freischaltung 700 „Wohltätigkeitsgutscheine„ als Kompensation. \n2. Geheimnisträger, die zuvor das aktivitätsbegrenzte Profilbild „Im Namen des Silbernen Schlüssels: Salvador„ erhalten haben, erhalten bei wiederholtem Erhalt automatisch 2000 „Wohltätigkeitsgutscheine„. \n3. Geheimnisträger, die zuvor das Resonanzmaterial „Buße„ erhalten haben, erhalten für jedes zusätzliche „Buße„ automatisch 5000 Rosenskripte"
  },
  Activity_56427_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_56428_ActivityName = {
    Text = "Opfer des Abgrunds·Wiederholung"
  },
  Activity_56428_ActivityPlot = {
    Text = "Im Spiegelbild der Tiefsee zerfällt der Traum des Königs, das Reich der Götter ist verfallen.\nSie kommt aus alten Träumen, tritt in die Ruinen der Zukunft.\nSie fragt den Abgrund, der Abgrund schweigt.\nSie opfert dem Abgrund, und nur sie selbst antwortet"
  },
  Activity_56428_ActivityStageEndContent = {
    Text = "Event beendet, nur Teilnahme an „Antwort der Tiefe\" möglich"
  },
  Activity_56428_ActivityTips = {
    Text = "<Title:Ereignisübersicht>\n1. Während des Event-Zeitraums können Schutzherren über das zeitlich begrenzte Gameplay „Göttliches Reich erscheint“, „Das Dekret des Königs“ und „Erfolgsbelohnungen“ Event-Währung sammeln. Die Event-Währung kann in „Antwort des Abgrunds“ für Opfergaben verwendet werden, um Gegenstandsbelohnungen zu erhalten, darunter das zeitlich begrenzte SR-Schicksrad „Der Ruf der Tiefe See“, Philosophenstein, Unbefleckter Kern, Kern der Leere und mehr.\n2. Während des Events ist „Abweichende Traumwelt: Verfluchung“ kostenlos verfügbar. Das Abschließen von Event-Erfolgen gewährt außerdem den zeitlich begrenzten Avatar „Im Namen des Silbernen Schlüssels: Miryam“!\n\n<Title:Event-Zeitraum>\n1. 4. November, 9:00 – 18. November, 9:00 (GMT+8): Alle Event-Inhalte stehen zur Teilnahme zur Verfügung.\n2. 18. November, 9:00 – 25. November, 9:00 (GMT+8): Nur „Antwort des Abgrunds“ und „Erfolgsbelohnungen“ bleiben verfügbar; andere Inhalte sind beendet und eine Teilnahme ist nicht mehr möglich.\n\n<Title: Göttliches Reich erscheint>\n1. „Göttliches Reich erscheint“ besteht aus 5 Phasen, wobei alle 2 Tage automatisch 1 Phase freigeschaltet wird.\n2. Jede Herausforderung verbraucht 120 Menophin, und erfolgreiche Herausforderungen belohnen mit Event-Währung.\n3. Nach dem Meistern einer Phase wird die Funktion „Reproduktion“ für diese Phase freigeschaltet. Bitte beachten: Die Verwendung der Funktion „Reproduktion“ gewährt keine Synchro-Rate.\n4. Du kannst die Unterstützung der Alumni-Vereinigung und „Resonanz: Abgrund-Opfergabe“ nutzen, um Phasen leichter zu meistern.\n\n<Title: Opfersegen>\n1. Schutzherren, die bestimmte Erwecker oder Schicksräder besitzen (müssen nicht in der Aufstellung sein), erhalten zusätzliche Drop-Boni für „Tränen des Priesters“, „Sanguis der Priester“ und „Sieder's Mark“ bei den Belohnungen für Phasenaufgaben in „Göttliches Reich erscheint“ (einschließlich Reproduktion), mit folgenden Boni:\nErwecker „Miryam“: Erwachen 0/1/2/3 und höher, Bonus 20%/30%/40%/50%\nSSR-Schicksrad „Frommes Macht“: Stapelposition 0/1/2/3 und höher, Bonus 20%/30%/40%/50%\nSR-Schicksrad „Der Ruf der Tiefe See“: Stapelposition 0/1/2/3 und höher, Bonus 20%/30%/40%/50%\n2. Der „Opfersegen“ verschiedener Erwecker oder Schicksräder wird kumulativ berechnet.\n3. Hinweis: Die Belohnung für den ersten Abschluss einer Herausforderung im Wahnsinnsmodus wird nicht durch „Opfersegen“ beeinflusst.\n\n<Title:Resonanz: Abgrund-Opfergabe>\n1. Schutzherren können „Herz der Frömmigkeit“ durch das Abschließen von Event-Erfolgen erhalten.\n2. Das Verbrauchen von „Herz der Frömmigkeit“ aktiviert „Resonanz: Abgrund-Opfergabe“ und gewährt folgende Boni:\n(1) Macht Schutzherren im Event-Gameplay „Göttliches Reich erscheint“ stärker, wodurch Herausforderungen einfacher werden.\n(2) Erhöht die nach dem Abschluss von Herausforderungen in „Göttliches Reich erscheint“ erhaltene Event-Währung.\n(3) Aktiviert das Event-Gameplay „Das Dekret des Königs“.\n\n<Title: Das Dekret des Königs>\nNach der Aktivierung der Resonanz „Opferprobe“ erhältst du automatisch 60 „Tränen des Priesters“ pro Stunde, mit einer maximalen Lagerung von 25 Stunden.\n\n<Title: Antwort des Abgrunds>\n1. „Antwort des Abgrunds“ verfügt über drei Altäre mit folgenden Öffnungszeiten:\n„Altar der Tränen“: 4. November, 9:00 ～ 25. November, 9:00.\n„Altar des Blutes“: 6. November, 9:00 ～ 25. November, 9:00.\n„Altar der Seelen“: 8. November, 9:00 ～ 25. November, 9:00.\n2. Jede Opfergabe verbraucht 1000 „Tränen des Priesters“/„Sanguis der Priester“/„Sieder's Mark“ und belohnt zufällig mit fünf Gegenstandsbelohnungen des Altars.\n3. Die Gegenstandsbelohnungen jedes Altars sind in „Spezielle Gegenstände“ und „Normale Gegenstände“ unterteilt. Beim Zurücksetzen kannst du die verbleibende Menge bestimmter Gegenstandsbelohnungen auf das Maximum zurücksetzen, gemäß folgenden Regeln:\n(1) Bei den ersten 2 Zurücksetzungen: Wenn von den „Speziellen Gegenständen“ keine Menge mehr übrig ist, können Schutzherren zurücksetzen, wodurch die verbleibenden Mengen an „Speziellen Gegenständen“ und „Normalen Gegenständen“ auf das Maximum zurückgesetzt werden; sie können sich auch dafür entscheiden, weiterhin Opfergaben darzubringen. Wenn von den „Normalen Gegenständen“ ebenfalls keine Menge mehr übrig ist, ist ein Zurücksetzen erforderlich, um weiterhin Opfergaben darzubringen.\n(2) Ab der 3. Zurücksetzung: Ein Zurücksetzen kann nur durchgeführt werden, wenn von den „Normalen Gegenständen“ keine Menge mehr übrig ist. Dadurch wird die verbleibende Menge der „Normalen Gegenstände“ auf das Maximum zurückgesetzt, und „Spezielle Gegenstände“ werden nicht mehr zurückgesetzt.\n\n<Title: Abweichende Traumwelt>\n1. Während des Events ist „Abweichende Traumwelt: Verfluchung“ kostenlos verfügbar.\n2. Nach dem Ende des Events bleibt der Untersuchungsfortschritt für „Abweichende Traumwelt: Verfluchung“ erhalten. Falls „Abweichende Traumwelt: Verfluchung“ während des Events nicht freigeschaltet wurde, kann sie nach dem Event durch den Verbrauch von „Realitätsanfang“ *7 freigeschaltet werden.\n3. Unabhängig davon, ob während des Events oder danach, gewährt das Meistern von „Abweichende Traumwelt: Verfluchung“ „Posse: Festival der Gezeiten“.\n\n<Title:Entschädigung für Aktivität Erwecken Klone>\n1. Schutzherren, die „Abweichende Traumwelt: Verfluchung“ zuvor bereits freigeschaltet haben, erhalten beim erneuten Freischalten während dieser Aktivität Erwecken Klone eine Entschädigung von „Tränen des Priesters“ *700.\n2. Für Schutzherren, die den zeitlich begrenzten Avatar „Im Namen des Silbernen Schlüssels: Miryam“ zuvor bereits erhalten haben, wird dieser bei erneutem Erhalt automatisch in „Tränen des Priesters“ *2000 umgewandelt.\n3. Für Schutzherren, die das Resonanz-Aktivierungsmaterial „Herz der Frömmigkeit“ zuvor bereits erhalten haben, wird jedes zusätzliche „Herz der Frömmigkeit“ automatisch in „Rosenskript“ *5000 umgewandelt.\n"
  },
  Activity_56428_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_56429_ActivityName = {
    Text = "Ein halber Schritt entfernt"
  },
  Activity_56429_ActivityPlot = {
    Text = "Sie ist der Welt stets einen Schritt voraus.\nEin Schritt, zwei Schritte – ihre Fußspuren erhellen den Weg für alle.\nDoch Narren vergessen allzu leicht:\nDer Abstand zwischen Genie und Wahnsinn\nist nur ein halber Schritt."
  },
  Activity_56429_ActivityStageEndContent = {
    Text = "Die Aktivität ist beendet. Derzeit kann nur an der „Lehre des Lehrers\" teilgenommen werden."
  },
  Activity_56429_ActivityTips = {
    Text = "<Title:Aktivitätsvorstellung>\nWährend der Aktivität können Geheimnisträger durch die zeitlich begrenzten Spielmodi „Tor der Leere„ und „Erreichungsbelohnung„ die Eventwährung „Puppenkomponente„ sammeln. „Puppenkomponenten„ können im „Lehren des Meisters„ gegen Belohnungen eingetauscht werden, darunter das limitierte SR-Schicksalsrad „Hirtenstab„, Lumenkern, Unbefleckter Kern, Weisheitsstein Splitter, Mimetische Kristall und mehr.\n\n<Title:Tor der Leere>\n1. „Tor der Leere„ umfasst 9 Materiallevel, die direkt bekämpft werden können, ohne erkundet zu werden, wobei täglich 1 Level geöffnet wird.\n2. Jede Herausforderung verbraucht „Menophin„ × 120. Bei erfolgreichem Abschluss erhält man Trainingsmaterialien und Eventwährung.\n3. Nach dem Abschluss eines Levels wird die Funktion „Reproduktion„ für dieses Level freigeschaltet. Bitte beachten Sie: Bei der Nutzung der „Reproduktions„-Funktion kann die Synchronisationsrate nicht erlangt werden.\n4. Es kann Unterstützung durch Alumni-Verbände in Anspruch genommen werden, um die Levels leichter abzuschließen.\n\n<Title:Puppenkomponenten-Bonus>\n1. Geheimnisträger, die bestimmte Erwecker oder Schicksalsräder besitzen (nicht erforderlich im Team), können zusätzliche Fallboni für die „Puppenkomponenten„ in den Belohnungen der „Tor der Leere„-Levelaufgaben erhalten (einschließlich Reproduktion). Die spezifischen Boni sind wie folgt:\n· Erwecker „Schmelzen · Dor„: Erwachen 0/1/2/3 und mehr, Bonus 20%/30%/40%/50%\n· SSR-Schicksalsrad „Puppe der Vergessenheit„: Stapelposition 0/1/2/3 und mehr, Bonus 20%/30%/40%/50%\n· SR-Schicksalsrad „Hirtenstab„: Stapelposition 0/1/2/3 und mehr, Bonus 20%/30%/40%/50%\n2. Verschiedene Erwecker oder Schicksalsräder werden für die „Puppenkomponenten-Boni„ kumulativ berechnet.\n3. Besonderheit: Die Belohnungen für die erste Herausforderung im Wahnsinnsmodus werden nicht von den oben genannten Boni beeinflusst.\n\n<Title:Lehren des Meisters>\n1. Jeder „Teiletausch„ verbraucht 750 „Puppenkomponenten„ und gewährt zufällig fünf Belohnungsgegenstände aus „Lehren des Meisters„.\n2. Die Belohnungsgegenstände in „Lehren des Meisters„ sind in „Spezielle Gegenstände„ und „Normale Gegenstände„ unterteilt. Bei einem Reset kann die verbleibende Anzahl der speziellen Gegenstände auf das Maximum zurückgesetzt werden. Die spezifischen Regeln lauten:\n(1)Erste 5 Resets: Wenn keine speziellen Gegenstände mehr vorhanden sind, kann der Geheimnisträger einen Reset wählen. Nach dem Reset werden die verbleibenden Mengen der speziellen und normalen Gegenstände auf das Maximum zurückgesetzt; es kann auch entschieden werden, weiter zu tauschen. Wenn auch keine normalen Gegenstände mehr vorhanden sind, muss ein Reset durchgeführt werden, um weiter tauschen zu können.\n(2)Ab dem 6. Reset: Ein Reset kann nur durchgeführt werden, wenn keine normalen Gegenstände mehr vorhanden sind. Der Reset wird die verbleibende Menge der normalen Gegenstände auf das Maximum zurücksetzen; spezielle Gegenstände werden nicht mehr zurückgesetzt.\n\n<Title:Aktivitätszeit>\n1. 17. Februar 9:00 - 3. März 9:00 (GMT+8), alle Inhalte in der Aktivitätsvorstellung können teilnehmen.\n2. 3. März 9:00 - 10. März 9:00 (GMT+8), nur „Lehren des Meisters„ und „Erreichungsbelohnung„ bleiben erhalten, alle anderen Inhalte sind beendet und nicht mehr teilnehmbar.\n3. Nach dem 10. März 9:00 (GMT+8) werden verbleibende nicht eingelöste „Puppenkomponenten„ im Verhältnis 1:40 gegen „Rosenskript„ zurückgenommen. Bitte überprüfen Sie Ihre E-Mails, Hüter."
  },
  Activity_56429_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_56430_ActivityName = {
    Text = "unsichtbare Symphonie"
  },
  Activity_56430_ActivityPlot = {
    Text = "Symphonie ist die Kunst des Webens, die Bahnen der verschiedenen Instrumente verflechten sich zu einem komplexen Muster.\nIn seinem Netz hat jede Note ihre Aufgabe.\nHöre zu, eine großartige Symphonie beginnt jetzt"
  },
  Activity_56430_ActivityStageEndContent = {
    Text = "Event beendet, nur Teilnahme an „Schlafpalast\" möglich"
  },
  Activity_56430_ActivityTips = {
    Text = "<Title:Aktivitätsübersicht>\n1. Während der Aktivitätszeit können die Schützer durch die zeitlich begrenzten Spielmodi „Donnergrollen \" und „Erreichungsbelohnung\" die Aktivitätswährung „Hohe Ouvertüre \" sammeln. „Hohe Ouvertüre\" kann im „Schlafenden Palast \" gegen großzügige Belohnungen eingelöst werden, einschließlich des aktivitäts-exklusiven SR Schicksrads „Vorstellung, die nie aufhört\", „Unbefleckter Kern \", „Lumenkern\", „Weisheitsstein Splitter \", „Mimetische Kristall\" usw. \n2. Während der Aktivitätszeit können durch das Erfüllen der Aufgaben der „Erreichungsbelohnung \" das aktivitäts-exklusive Profilbild „Im Namen des Silbernen Schlüssels: Hameln\", das aktivitäts-exklusive SR Schicksrad „Vorstellung, die nie aufhört \", Silberkern und eine große Menge an Aktivitätswährung „Hohe Ouvertüre\" erhalten werden. \n\n<Title:Aktivitätszeit>\n1. 9. September 9:00 - 23. September 9:00(GMT+8), alle Aktivitätsinhalte sind verfügbar. \n2. 23. September 9:00 - 30. September 9:00(GMT+8), nur „Schlafender Palast \" und „Erreichungsbelohnung\" bleiben erhalten, andere Inhalte sind beendet und können nicht mehr teilgenommen werden. \n\n<Title:Donnergrollen>\n1. „Donnergrollen \" umfasst 9 Level, jeden Tag wird automatisch 1 Level geöffnet. \n2. Jede Herausforderung verbraucht „Menophin\" × 120. Bei der Herausforderung verschiedener Levels erhält man neben unterschiedlichen Material-Drops auch die Aktivitätswährung „Hohe Ouvertüre \". \n3. Die Levels dieser Aktivität sind direkte Kampf-Materiallevels, die nach dem Abschluss reproduziert werden können! Jede „Reproduktion\" verbraucht „Menophin \" × 120. \n4. Bitte beachten: Bei der Nutzung der „Reproduktions\"-Funktion kann die Synchro-Rate nicht erzielt werden. \n\n<Title:Kapitelbonus>\n1. Schützer, die bestimmte Erwecker oder Schicksräder besitzen(nicht erforderlich, um aufgestellt zu werden), können einen zusätzlichen Drop-Bonus auf „Hohe Ouvertüre \" in den Belohnungen der „Donnergrollen\"-Levelquests erhalten(einschließlich Reproduktion), die spezifischen Boni sind wie folgt: \n· Erwecker „Hameln \": Erwachen 0/1/2/3 und mehr, Bonus 20%/30%/40%/50% \n· SSR Schicksrad „Ewiges Requiem\": Stapelposition 0/1/2/3 und mehr, Bonus 20%/30%/40%/50% \n· SR Schicksrad „Vorstellung, die nie aufhört \": Stapelposition 0/1/2/3 und mehr, Bonus 20%/30%/40%/50% \n2. Die „Kapitelboni\" verschiedener Erwecker oder Schicksräder werden additiv berechnet. \n3. Besonders, die Erstdurchlauf-Belohnungen für den Wahnsinnsmodus werden nicht von den „Kapitelboni \" beeinflusst. \n\n<Title:Schlafender Palast>\n1. Der „Schlafende Palast\" ist nur vom 9. September 9:00 bis 30. September 9:00(GMT+8) geöffnet. \n2. Nach dem 30. September 9:00(GMT+8) werden nicht eingelöste „Hohe Ouvertüre \" entsprechend dem Verhältnis von jeweils „Rosenskript\" × 40 zurückgenommen. Bitte beachten Sie, Schützer, und überprüfen Sie Ihre E-Mails."
  },
  Activity_56430_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_56431_ActivityName = {
    Text = "Sterne in der richtigen Position"
  },
  Activity_56431_ActivityPlot = {
    Text = "Die Stunde der stellaren Ausrichtung naht, die Bewegung in ihrer Brust fühlt sich an wie Trommeln.\nDie dunklen Albträume, die sie jahrelang gequält haben, gipfeln im tränenreichen Ende unzähliger Anhänger.\nAus Seiner@1 Dunkelheit@2 vollzieht das Große@3 seine Ankunft in der Welt."
  },
  Activity_56431_ActivityStageEndContent = {
    Text = "Das Event ist beendet. Derzeit ist nur „Heiliges Embryo Brüten\" verfügbar."
  },
  Activity_56431_ActivityTips = {
    Text = "<Title:Aktivitätsübersicht>\n1. Während der Aktivität können die Geheimnisträger durch die zeitlich begrenzten Spielmodi „Dunkle Gebärmutter \" und „Erreichungsbelohnung\" drei Arten von „Embryonen \" sammeln. Die „Embryonen\" können im „Heiligen Embryo ausbrüten \" gegen Gegenstandsbelohnungen eingelöst werden, einschließlich des limitierten SR-Schicksalsrads „Schlaf unter dem Gletscher\", „Unbefleckter Kern \", „Lumenkern\", „Weisheitsstein Splitter \", „Mimetische Kristall\" usw. \n2. Während der Aktivität können durch das Erfüllen der Aufgaben der „Erreichungsbelohnung \" das limitierte Avatar „Im Namen des Silbernen Schlüssels: Goliath\", das limitierte SR-Schicksalsrad „Schlaf unter dem Gletscher \" und eine große Menge „Embryonen\" erhalten werden. \n\n<Title:Aktivitätszeit>\n1. 29. Juli 9:00 - 12. August 9:00(GMT+8), alle Aktivitätsinhalte sind teilnehmbar. \n2. 12. August 9:00 - 19. August 9:00(GMT+8), nur „Heilige Embryo ausbrüten \" und „Erreichungsbelohnung\" bleiben erhalten, andere Inhalte sind beendet und nicht mehr teilnehmbar. \n\n<Title:Dunkle Gebärmutter>\n1. „Dunkle Gebärmutter \" besteht aus 7 Levels, jeden Tag wird automatisch 1 Level geöffnet. \n2. Jede Herausforderung verbraucht „Menophin\" × 120. Bei erfolgreicher Herausforderung erhält man die Aktivitätswährung „Unwissendes Ei \", „Wunschloses Ei\" und „Unersättliches Ei \". \n3. Nach dem Abschluss eines Levels wird die „Reproduktion\"-Funktion für dieses Level freigeschaltet. Bitte beachten: Bei der Nutzung der „Reproduktion \"-Funktion kann keine Synchronisationsrate erhalten werden. \n4. Es können Alumni zur Unterstützung eingeladen werden, um die Level einfacher abzuschließen. \n5. Nach dem Abschluss eines Levels in beliebigem Schwierigkeitsgrad wird der Wahnsinnsmodus für dieses Level freigeschaltet. Bei erstmaligem Abschluss des Wahnsinnsmodus gibt es großzügige Belohnungen in Form von Aktivitätswährung. \n6. Bitte beachten: Die Herausforderungen im Wahnsinnsmodus verbrauchen kein Menophin, können nicht reproduziert werden und bei wiederholten Herausforderungen nach dem ersten Abschluss gibt es keine weiteren Belohnungen in Form von Aktivitätswährung. \n\n<Title:Embryo-Bonus>\n1. Geheimnisträger, die bestimmte Erwecker oder Schicksalsräder besitzen(keine Aufstellung erforderlich), können zusätzliche Drop-Boni für die Belohnungen in den „Dunkle Gebärmutter\"-Levelaufgaben in Bezug auf „Unwissendes Ei \", „Wunschloses Ei\" und „Unersättliches Ei \" erhalten(einschließlich Reproduktion). Die spezifischen Boni sind wie folgt: \n· Erwecker „Murphy\": Erwachen 0/1/2/3 und mehr, Bonus 20%/30%/40%/50% \n· SSR-Schicksalsrad „Verborgene Geburt \": Stapelposition 0/1/2/3 und mehr, Bonus 20%/30%/40%/50% \n· SR-Schicksalsrad „Schlaf unter dem Gletscher\": Stapelposition 0/1/2/3 und mehr, Bonus 20%/30%/40%/50% \n2. Verschiedene Erwecker oder Schicksalsräder werden kumulativ für den „Embryo-Bonus \" berechnet. \n3. Besonders: Die Belohnungen für die erste Herausforderung im Wahnsinnsmodus werden nicht durch den „Embryo-Bonus\" beeinflusst. \n\n<Title:Heiliger Embryo ausbrüten>\n1. „Heiliger Embryo ausbrüten \" ist nur vom 29. Juli 9:00 bis 19. August 9:00(GMT+8) geöffnet. \n2. Nach dem 19. August 9:00(GMT+8) werden nicht eingelöste „Embryonen\" zum Preis von 40 „Rosenskript \" pro Embryo zurückgenommen. Bitte die Geheimnisträger darauf achten, die E-Mails zu überprüfen."
  },
  Activity_56431_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_56432_ActivityName = {
    Text = "Wenn der Schneeberg schmilzt"
  },
  Activity_56432_ActivityPlot = {
    Text = "Das Eis und der Schnee in Elworth schmelzen nie, ähnlich wie ihr Hass.  \nWenn die Hände der Zukunft und der Vergangenheit sich überlappen, wird der Krieger das Schwert erheben und gegen das Schicksal einen Rachefeldzug starten.  \nWenn sie den schwarzen Wellen entgegengeht, bist du ihr Banner"
  },
  Activity_56432_ActivityStageEndContent = {
    Text = "Event beendet, nur Teilnahme an „Bergschlund\" möglich"
  },
  Activity_56432_ActivityTips = {
    Text = "<Title:Aktivitätsübersicht>\n1. Während der Aktivitätszeit können die Geheimnisträger durch die zeitlich begrenzten Spielmodi „Wildes Streben„ und „Erreichungsbelohnung„ drei Arten von „Blütenknospen„ sammeln. Die „Blütenknospen„ können im „Riesenmaul des Berges„ zum Austausch verwendet werden, um Belohnungen wie das aktivitätslimitierte SR Schicksalsrad „Bis der Schneeberg schmilzt„, „Unbefleckter Kern„, „Lumenkern„, „Weisheitsstein Splitter„ und „Mimetische Kristall„ zu erhalten. \n2. Während der Aktivitätszeit wird „Sondereinsatzdokument: Aelwys' Rückkehrer„ kostenlos geöffnet. \n\n<Title:Aktivitätszeit>\n1. 7. Oktober 9:00 - 21. Oktober 9:00 (GMT+8), alle Aktivitätsinhalte sind verfügbar. \n2. 21. Oktober 9:00 - 28. Oktober 9:00 (GMT+8), nur „Riesenmaul des Berges„ und „Erreichungsbelohnung„ bleiben erhalten, andere Inhalte sind beendet und nicht mehr verfügbar. \n\n<Title: Wildes Streben>\n1. „Wildes Streben„ umfasst 5 Levels, die alle 2 Tage automatisch geöffnet werden. \n2. Jede Herausforderung verbraucht „Menophin„ × 120. Bei erfolgreicher Herausforderung erhält man die Aktivitätswährung „Eisige Blütenknospe„, „Silberfrostknospe„ und „Sonnenblumenknospe„. \n3. Nach dem Abschluss eines Levels wird die „Reproduktions„-Funktion für dieses Level freigeschaltet. Bitte beachten: Bei der Nutzung der „Reproduktions„-Funktion kann keine Synchro-Rate erzielt werden. \n4. Man kann Alumni-Helfer und „Resonanz: Verschlingende Berge„ verwenden, um die Level einfacher abzuschließen. \n5. Am 2. Tag nach der Freischaltung eines Levels wird der Wahnsinnsmodus für dieses Level freigeschaltet. Bei erfolgreichem Abschluss des Wahnsinnsmodus gibt es großzügige Belohnungen in Form von Aktivitätswährung. \n6. Bitte beachten: Herausforderungen im Wahnsinnsmodus verbrauchen kein Menophin, können nicht reproduziert werden, und nach dem ersten Abschluss gibt es keine weiteren Belohnungen in Form von Aktivitätswährung. \n\n<Title: Blütenknospenbonus>\n1. Geheimnisträger, die bestimmte Erwecker oder Schicksalsräder besitzen (nicht erforderlich im Team), können zusätzliche Drop-Boni für „Eisige Blütenknospe„, „Silberfrostknospe„ und „Sonnenblumenknospe„ in den Aufgabenbelohnungen von „Wildes Streben„ erhalten (einschließlich Reproduktion). Die spezifischen Boni sind wie folgt: \n· Erwecker „Blutkette: Helot„: Erwachen 0/1/2/3 und mehr, Bonus 20%/30%/40%/50% \n· SSR Schicksalsrad „Ertrinken in Blutrot„: Stapelposition 0/1/2/3 und mehr, Bonus 20%/30%/40%/50% \n· SR Schicksalsrad „Bis der Schneeberg schmilzt„: Stapelposition 0/1/2/3 und mehr, Bonus 20%/30%/40%/50% \n2. Die „Blütenknospenboni„ verschiedener Erwecker oder Schicksalsräder werden additiv berechnet. \n3. Besonders, die Belohnungen aus der ersten Herausforderung im Wahnsinnsmodus werden nicht von den „Blütenknospenboni„ beeinflusst. \n\n<Title:Resonanz: Verschlingende Berge>\n1. Geheimnisträger können durch das Erfüllen von Aktivitätsleistungen „Herz des Verschlingens„ erhalten. \n2. Durch den Verbrauch von „Herz des Verschlingens„ kann „Resonanz: Verschlingende Berge„ aktiviert werden, wodurch die Geheimnisträger im Aktivitätsmodus „Wildes Streben„ stärker werden und die Herausforderungen leichter bewältigt werden können. \n\n<Title: Riesenmaul des Berges>\n1. „Riesenmaul des Berges„ hat drei Austauschgeschäfte, die zu folgenden Zeiten geöffnet werden: \n· „Verschlingende Ambitionen„: 7. Oktober 9:00 Uhr. \n· „Rachekampfgeist„: 9. Oktober 9:00 Uhr. \n· „Auferstehungshoffnung„: 11. Oktober 9:00 Uhr. \n2. Jeder Austausch kostet 1000 „Eisige Blütenknospe„/„Silberfrostknospe„/„Sonnenblumenknospe„ und erhält zufällig fünf Belohnungsgegenstände aus dem Austauschgeschäft. \n3. Die Belohnungsgegenstände jedes Austauschgeschäfts sind in „Spezielle Gegenstände„ und „Normale Gegenstände„ unterteilt. Bei der Rücksetzung kann die verbleibende Anzahl der speziellen Gegenstände auf das Maximum zurückgesetzt werden. Die spezifischen Regeln sind: \n(1) Die ersten 2 Rücksetzungen: Wenn keine speziellen Gegenstände mehr vorhanden sind, kann der Geheimnisträger eine Rücksetzung wählen. Nach der Rücksetzung werden die verbleibenden Mengen der speziellen und normalen Gegenstände auf das Maximum zurückgesetzt; man kann auch entscheiden, weiter auszutauschen. Wenn keine normalen Gegenstände mehr vorhanden sind, muss eine Rücksetzung erfolgen, um weiter auszutauschen. \n(2) Ab der 3. Rücksetzung: Wenn keine normalen Gegenstände mehr vorhanden sind, kann eine Rücksetzung erfolgen, die die verbleibende Anzahl der normalen Gegenstände auf das Maximum zurücksetzt. Die speziellen Gegenstände werden nicht mehr zurückgesetzt. \n4. Nach dem 28. Oktober 9:00 Uhr (GMT+8) werden verbleibende nicht ausgetauschte „Blütenknospen„ zum Verhältnis von jeweils 40 „Rosenskript„ zurückgenommen. Bitte beachten Sie die E-Mails. \n\n<Title: Sondereinsatzdokument>\n1. Während der Aktivitätszeit wird „Sondereinsatzdokument: Aelwys' Rückkehrer„ kostenlos geöffnet. Alle 2 Tage wird ein neues Ereignis veröffentlicht. Nach dem Abschluss von „Sondereinsatzdokument: Aelwys' Rückkehrer„ können im Erreichungsbelohnung Silberkern und das aktivitätslimitierte SR Schicksalsrad „Bis der Schneeberg schmilzt„ erhalten werden. Die Erreichungsbelohnungen sind nur während der Aktivitätszeit verfügbar; nach dem Ende der Aktivität können sie nicht mehr abgeschlossen oder abgeholt werden. \n2. Nach Ende der Aktivität bleibt der Fortschritt der Untersuchung von „Sondereinsatzdokument: Aelwys' Rückkehrer„ erhalten. Wenn „Sondereinsatzdokument: Aelwys' Rückkehrer„ während der Aktivitätszeit nicht freigeschaltet wurde, kann man auch nach Ende der Aktivität „Realitätsanfang„ × 7 ausgeben, um es freizuschalten. \n3. Unabhängig davon, ob während der Aktivitätszeit oder nicht, nach dem Abschluss von „Sondereinsatzdokument: Aelwys' Rückkehrer„ kann „Posse: Die Entschlossenheit der Berge„ erhalten werden."
  },
  Activity_56432_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_56433_ActivityName = {
    Text = "Detektivhandbuch"
  },
  Activity_56433_ActivityPlot = {
    Text = "Ein unscheinbares Handbuch.\nEs enthält die Erkenntnisse eines Detektivs aus jahrelanger Arbeit.\nHoffentlich inspiriert es junge Menschen, die Detektive werden wollen"
  },
  Activity_56433_ActivityStageEndContent = {
    Text = "Aktivität ist beendet, derzeit nur Teilnahme am „Glücksklub\" möglich"
  },
  Activity_56433_ActivityTips = {
    Text = "<Title:Einführung der Aktivität>\n1. Während der Veranstaltung können die Schutzherren durch die zeitlich begrenzten Spielmodi „Mondnachtlegende \" und „Erreichungsbelohnung\" die Aktivitätswährung „Entscheidender Chip \" sammeln. „Entscheidender Chip\" kann im „Glücksklub \" gegen großzügige Belohnungen eingetauscht werden, einschließlich des limitierten SR-Schicksalsrades „Schicksalsroulette\", „Unbefleckter Kern \", „Lumenkern\", „Weisheitsstein Splitter \", „Mimetische Kristall\" und mehr.\n2. Während der Veranstaltung können durch Abschluss der Aufgaben in „Erreichungsbelohnung \" das limitierte Avatar „Im Namen des Silbernen Schlüssels: Leik\", das limitierte SR-Schicksalsrad „Schicksalsroulette \", Silberkern und eine große Menge an Aktivitätswährung „Entscheidender Chip\" erhalten werden.\n3. Während der Veranstaltung wird „Sondereinsatzdokument: Jagdglück!\" kostenlos geöffnet.\n\n<Title:Aktivitätszeit>\n1. Vom 12. August 9:00 bis 26. August 9:00(GMT+8) können alle Aktivitäten teilnehmen.\n2. Vom 26. August 9:00 bis 2. September 9:00(GMT+8) bleiben nur „Glücksklub\" und „Erreichungsbelohnung \" erhalten, alle anderen Inhalte sind beendet und nicht mehr teilnehmbar.\n\n<Title:Mondnachtlegende>\n1. „Mondnachtlegende\" umfasst 9 Levels, jeden Tag wird automatisch 1 Level geöffnet.\n2. Jede Herausforderung verbraucht „Menophin \" × 120. Bei der Herausforderung verschiedener Levels erhält man neben unterschiedlichen Materialdrops auch die Aktivitätswährung „Entscheidender Chip\".\n3. Die Levels dieser Veranstaltung sind direkte Kampfmateriallevels, die nach dem Abschluss reproduziert werden können! Jeder „Reproduktion \" verbraucht „Menophin\" × 120.\n4. Bitte beachten: Bei der Nutzung der „Reproduktions \"-Funktion kann die Synchronisationsrate nicht erhalten werden.\n\n<Title:Chip-Bonus>\n1. Schutzherren, die bestimmte Erwecker oder Schicksalsräder besitzen(nicht erforderlich, um aufgestellt zu sein), können zusätzliche Drop-Boni für „Entscheidender Chip\" in den Belohnungen der „Mondnachtlegende \" Levels erhalten(einschließlich Reproduktion). Die spezifischen Boni sind wie folgt:\n· Erwecker „Leik\": Erwachen 0/1/2/3 und mehr, Bonus 20%/30%/40%/50%\n· SSR-Schicksalsrad „Stunde des Glücks \": Stapelposition 0/1/2/3 und mehr, Bonus 20%/30%/40%/50%\n· SR-Schicksalsrad „Schicksalsroulette\": Stapelposition 0/1/2/3 und mehr, Bonus 20%/30%/40%/50%\n2. Die „Chip-Boni \" verschiedener Erwecker oder Schicksalsräder werden kumulativ berechnet.\n3. Besonders, die ersten Abschlussbelohnungen im Wahnsinnsmodus werden nicht von den „Chip-Boni\" beeinflusst.\n\n<Title:Glücksklub>\n1. Der „Glücksklub \" ist nur vom 12. August 9:00 bis 2. September 9:00(GMT+8) geöffnet.\n2. Nach dem 2. September 9:00(GMT+8) werden nicht eingelöste „Entscheidender Chip\" zum Verhältnis von 40 „Rosenskript \" pro Einlösung zurückgenommen. Bitte die Schutzherren, die E-Mails zu überprüfen.\n\n<Title:Sondereinsatzdokument>\n1. In „Sondereinsatzdokument: Jagdglück!\" werden die Schutzherren mit einer speziellen Formation, die die Handlungsvorlage „Leik \" enthält, herausgefordert.\n2. Der Abschluss von „Sondereinsatzdokument: Jagdglück!\" gewährt den neuen Schlüsselbefehl „Schlüsselbefehl: Der Aufschrei einer Waffe \"."
  },
  Activity_56433_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_56434_ActivityName = {Text = "Wandeltür"},
  Activity_56434_ActivityPlot = {
    Text = "Niemand weiß, wie lange sie schon schweigend am Tor der Armut Wache hält.\nSie beabsichtigte nie, sich in irgendeiner greifbaren Welt zu manifestieren, noch sich in irgendeine raumzeitliche Strömung hineinziehen zu lassen.\nDort, an der Tür, blieb sie ungestört –\nBis zu dem Moment, als sich ihre Augen mit deinen trafen."
  },
  Activity_56434_ActivityStageEndContent = {
    Text = "Aktivität ist beendet, derzeit nur Teilnahme an „Echos\" möglich"
  },
  Activity_56434_ActivityTips = {
    Text = "<Title:Aktivitätsübersicht>\n1. Während der Veranstaltung können Hüter durch die zeitlich begrenzten Spielmodi „Endtest \" und „Erreichungsbelohnung\" die Eventwährung „Endzeiger \" sammeln. „Endzeiger\" können in „Echo \" gegen reichhaltige Belohnungen eingetauscht werden, einschließlich des limitierten SR-Schicksalsrads „Tor der Wahrheit\", „Unbefleckter Kern \", „Lumenkern\", „Weisheitsstein Splitter \", „Mimetische Kristall\" usw. \n2. Während der Veranstaltung können durch das Abschließen der Aufgaben in „Erreichungsbelohnung \" das limitierte Avatar „Im Namen des Silbernen Schlüssels: Tavi\", das limitierte SR-Schicksalsrad „Tor der Wahrheit \", Silberkern und eine große Menge an Eventwährung „Endzeiger\" erhalten werden. \n\n<Title:Aktivitätszeit>\n1. 18. November 9:00 - 2. Dezember 9:00(GMT+8), alle Aktivitätsinhalte sind verfügbar. \n2. 2. Dezember 9:00 - 9. Dezember 9:00(GMT+8), nur „Echo \" und „Erreichungsbelohnung\" bleiben erhalten, andere Inhalte sind beendet und nicht mehr verfügbar. \n\n<Title:Endtest>\n1. Der „Endtest \" besteht aus 9 Levels, die täglich automatisch geöffnet werden. \n2. Jede Herausforderung verbraucht „Menophin\" × 120. Bei der Herausforderung verschiedener Levels gibt es neben unterschiedlichen Materialdrops auch die Eventwährung „Endzeiger \". \n3. Die Levels dieser Veranstaltung sind direkte Kampfmateriallevels und können nach dem Abschluss reproduziert werden! Jede „Reproduktion\" verbraucht „Menophin \" × 120. \n4. Bitte beachten Sie: Bei der Nutzung der „Reproduktions\"-Funktion kann die Synchronisationsrate nicht erlangt werden. \n\n<Title:Endzeiger-Bonus>\n1. Hüter, die bestimmte Erwecker oder Schicksalsräder besitzen(nicht erforderlich, dass sie im Team sind), können einen zusätzlichen Drop-Bonus für „Endzeiger \" aus den Belohnungen der „Endtest\"-Levelaufgaben erhalten(einschließlich Reproduktion). Die spezifischen Boni sind wie folgt: \n· Erwecker „Tavi \": Erwachen 0/1/2/3 und mehr, Bonus 20%/30%/40%/50% \n· SSR-Schicksalsrad „Unsichtbares Rad\": Stapelposition 0/1/2/3 und mehr, Bonus 20%/30%/40%/50% \n· SR-Schicksalsrad „Tor der Wahrheit \": Stapelposition 0/1/2/3 und mehr, Bonus 20%/30%/40%/50% \n2. Verschiedene Erwecker oder Schicksalsräder werden in Form von Boni für „Endzeiger\" addiert. \n3. Besonders, die Erstpassage-Belohnungen im Wahnsinnsmodus werden nicht von den „Endzeiger-Boni \" beeinflusst. \n\n<Title:Echo>\n1. „Echo\" ist nur vom 18. November 9:00 bis 9. Dezember 9:00(GMT+8) geöffnet. \n2. Nach dem 9. Dezember 9:00(GMT+8) werden verbleibende, nicht eingelöste „Endzeiger \" im Verhältnis von 1:40 gegen „Rosenskript\" eingetauscht. Bitte Hüter überprüfen Sie Ihre E-Mails."
  },
  Activity_56434_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_56435_ActivityName = {
    Text = "Mehrfachheilung·Replik"
  },
  Activity_56435_ActivityPlot = {
    Text = "Symptom: Hysterie, auch bekannt als hysterische Störung.\nIn eurer Ära ist es gleichbedeutend mit dem Tod.\n\nZum Glück sind die Wissenschaftler und Ermittler der Misaq gleichermaßen verrückt: Sie sind entschlossen, dieses Problem zu lösen"
  },
  Activity_56435_ActivityStageEndContent = {
    Text = "Das Event ist beendet. Derzeit ist nur „Persönlichkeitsanalyse\" verfügbar."
  },
  Activity_56435_ActivityTips = {
    Text = "<Title:Aktivitätsübersicht>\n1. Während der Veranstaltung können Hüter durch die zeitlich begrenzten Spielmodi „Erinnerungscode„, „Randlager„ und „Erreichungsbelohnung„ die Veranstaltungswährung „Erinnerungspuzzle„ sammeln. „Erinnerungspuzzle„ können im „Persönlichkeitsanalyse„ verwendet werden, um Artikel zu kaufen, einschließlich des limitierten SR-Schicksalsrads „Entschlossenheit des Silberkabeljaus„, Lumenkern, Unbefleckter Kern usw. \n2. Während der Veranstaltung ist die „Sondereinsatzdokumentation: Ruhige Spaltung„ zeitlich begrenzt kostenlos freischaltbar, und durch das Abschließen von Veranstaltungsleistungen kann auch das limitierte Avatar „Im Namen des Silbernen Schlüssels: 24„„ erhalten werden!\n\n<Title:Aktivitätszeit>\n1. 21. Oktober 9:00 - 4. November 9:00 (GMT+8), alle Spielmodi können teilnehmen. \n2. 4. November 9:00 - 11. November 9:00 (GMT+8), nur „Persönlichkeitsanalyse„ und Erreichungsbelohnung können teilnehmen. \n\n<Title:Erinnerungscode>\n1. „Erinnerungscode„ besteht aus 5 Levels, wobei alle 2 Tage automatisch 1 Level freigeschaltet wird. \n2. Jede Herausforderung verbraucht „Menophin„ × 120, und bei erfolgreicher Herausforderung wird die Veranstaltungswährung erhalten. \n3. Nach dem Abschluss eines Levels wird die „Reproduktions„-Funktion dieses Levels freigeschaltet. Bitte beachten Sie: Bei der Nutzung der „Reproduktions„-Funktion kann keine Synchronisationsrate erzielt werden. \n4. Es können Alumni zur Unterstützung und „Resonanz: Dissoziative Störung„ verwendet werden, um das Durchspielen zu erleichtern. \n\n<Title:Rationale Verstärkung>\n1. Hüter, die einen bestimmten Erwecker oder Schicksalsrad besitzen (keine Aufstellung erforderlich), können die „Erinnerungspuzzle„-Belohnungen für die „Erinnerungscode„-Levelaufgaben um zusätzliche Drop-Boosts erhöhen. Die spezifischen Boni sind wie folgt: \n· Erwecker „24„: Erwachen 0/1/2/3 und darüber, Bonus 20%/30%/40%/50%. \n· SSR-Schicksalsrad „Verstümmelungsrückprall„: Stapelposition 0/1/2/3 und darüber, Bonus 20%/30%/40%/50%. \n· SR-Schicksalsrad „Entschlossenheit des Silberkabeljaus„: Stapelposition 0/1/2/3 und darüber, Bonus 20%/30%/40%/50%. \n2. Die „Rationale Verstärkung„ verschiedener Erwecker oder Schicksalsräder wird additiv berechnet. \n3. Besonders: Die Belohnung für den ersten Abschluss der Wahnsinnsmodus-Herausforderung wird nicht von der „Rationalen Verstärkung„ beeinflusst. \n\n<Title:Resonanz: Dissoziative Störung>\n1. Hüter können „Spaltendes Herz„ durch das Abschließen von Veranstaltungsleistungen erhalten. \n2. Durch den Verbrauch von „Spaltendes Herz„ wird „Resonanz: Dissoziative Störung„ aktiviert, was folgende Boni gewährt: \n(1) Macht Hüter in den Spielmodi „Erinnerungscode„ und „Sondereinsatzdokumentation: Ruhige Spaltung„ stärker, wodurch die Herausforderungen leichter werden. \n(2) Erhöht die Belohnungen, die nach dem Abschluss der „Erinnerungscode„-Herausforderung erhalten werden. \n(3) Aktiviert den Spielmodus „Randlager„. \n\n<Title: Randlager>\n1. Nach Aktivierung der Resonanz „Diagnose: Spaltung der Persönlichkeit„ erhält man automatisch 60 „Erinnerungspuzzle α„ pro Stunde, maximal 25 Stunden. \n2. Nach Aktivierung der Resonanz „Kognitive Resonanz„ erhält man automatisch 30 „Erinnerungspuzzle β„ pro Stunde, maximal 25 Stunden. \n\n<Title:Sondereinsatzdokumentation>\n1. Während der Veranstaltung kann „Sondereinsatzdokumentation: Ruhige Spaltung„ kostenlos freigeschaltet werden. \n2. Nach Ende der Veranstaltung bleibt der Untersuchungsfortschritt der „Sondereinsatzdokumentation: Ruhige Spaltung„ erhalten, und durch das Abschließen von während der Veranstaltung nicht abgeschlossenen Untersuchungsereignissen können die gleichen Untersuchungsbelohnungen wie während der Veranstaltung erhalten werden. Wenn „Sondereinsatzdokumentation: Ruhige Spaltung„ während der Veranstaltung nicht freigeschaltet wurde, kann sie nach der Veranstaltung weiterhin für „Realitätsanfang„ × 7 freigeschaltet werden. \n3. Unabhängig davon, ob während der Veranstaltung oder nicht, kann nach dem Abschluss von „Sondereinsatzdokumentation: Ruhige Spaltung„ „Posse: Alles von ihr„ erhalten werden. \n\n<Title:Replikkompensation>\n1. Hüter, die zuvor „Sondereinsatzdokumentation: Ruhige Spaltung„ freigeschaltet haben, erhalten während dieser Replikveranstaltung beim erneuten Freischalten eine Entschädigung von „Erinnerungspuzzle α„ × 700. \n2. Hüter, die zuvor das limitierte Avatar „Im Namen des Silbernen Schlüssels: 24„„ erhalten haben, erhalten beim erneuten Erhalt automatisch „Erinnerungspuzzle α„ × 2000. \n3. Hüter, die zuvor das Aktivierungsmaterial „Spaltendes Herz„ erhalten haben, erhalten für jedes zusätzliche „Spaltendes Herz„ automatisch „Rosenskript„ × 5000. \n"
  },
  Activity_56435_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_56436_ActivityName = {
    Text = "Brennendes Festmahl·Replik"
  },
  Activity_56436_ActivityPlot = {
    Text = "Isalaou, die Stadt im See, soll der Geburtsort von Wanda sein. \nDiesmal wirst du durch die Tür der Träume schreiten und dort die alte Türme voller Glockenzungen erreichen"
  },
  Activity_56436_ActivityStageEndContent = {
    Text = "Aktivität ist beendet, derzeit nur Teilnahme an „wandas Schatztruhe\" möglich"
  },
  Activity_56436_ActivityTips = {
    Text = "<Title:Ereignisübersicht>\n1. Während des Events können Schutzherren über das zeitlich begrenzte Gameplay „Brennendes Festmahl“ und „Erfolgsbelohnungen“ die Event-Währungen „Ur-Schienbein“, „Kreisblättriger Ammonit“ und „Spiralruine“ sammeln. Diese Währungen können in „Wandas Wunderkiste“ verwendet werden, um Gegenstände zu kaufen, darunter das eventexklusive SR-Schicksrad „Der Blick von Isarau“, Lumen-Kern, Unbefleckter Kern usw.\n2. Während des Events ist „Bewusstseinsdrift: Brennendes Festmahl“ zeitlich begrenzt kostenlos zugänglich, und das Abschließen von Event-Erfolgen gewährt den eventexklusiven Avatar „Im Namen des Silbernen Schlüssels: Wanda“!\n\n<Title:Event-Zeitraum>\n1. Vom 23. September, 9:00 Uhr bis zum 7. Oktober, 9:00 Uhr (GMT+8) steht das gesamte Event-Gameplay zur Verfügung.\n2. Vom 7. Oktober, 9:00 Uhr bis zum 14. Oktober, 9:00 Uhr (GMT+8) sind nur „Wandas Wunderkiste“ und Erfolgsbelohnungen zugänglich.\n\n<Title:Stadt im See>\n1. In „Stadt im See“ gibt es 7 Phasen, von denen jeden Tag automatisch eine freigeschaltet wird.\n2. Jede Herausforderung verbraucht 120 Menophin, und erfolgreiche Herausforderungen bringen Event-Währung ein.\n3. Nach dem Meistern einer Phase wird die Funktion „Reproduktion“ für diese Phase freigeschaltet. Hinweis: Bei der Verwendung von „Reproduktion“ wird keine Synchro-Rate verdient.\n4. Du kannst Alumni-Unterstützung und „Resonanz: Geheime Befehle“ nutzen, um Phasen einfacher abzuschließen.\n\n<Title:Kostbarkeitsbonus>\n1. Der Besitz bestimmter Erwecker oder Schicksräder (müssen nicht am Kampf teilnehmen) gewährt zusätzliche Drops von Event-Währung in den Phasen von „Stadt im See“, mit folgenden spezifischen Boni:\nErwecker „Wanda“: Erwachen-Stufe 0/1/2/3+, Boni von 20%/30%/40%/50%.\nSSR-Schicksrad „Edikt der Königin“: Stapelposition-Stufe 0/1/2/3+, Boni von 20%/30%/40%/50%.\nSR-Schicksrad „Der Blick von Isarau“: Stapelposition-Stufe 0/1/2/3+, Boni von 20%/30%/40%/50%.\n2. Der „Kostbarkeitsbonus“ verschiedener Erwecker oder Schicksräder wird bei der Berechnung gestapelt.\n3. Hinweis: Die Belohnung für den ersten Abschluss im Wahnsinnsmodus wird nicht vom Kostbarkeitsbonus beeinflusst.\n\n<Title:Resonanz: Geheime Befehle>\n1. Schutzherren können „Lust am Vergnügen“ durch das Abschließen von Event-Erfolgen erhalten.\n2. Die Verwendung von „Lust am Vergnügen“ aktiviert „Resonanz: Geheime Befehle“, wodurch Schutzherren stärker werden und zusätzliche Event-Währung in „Stadt im See“ erhalten.\n\n<Title:Bewusstseinsdrift>\n1. Während des Events kann „Brennendes Festmahl“ kostenlos freigeschaltet werden.\n2. Nach dem Event bleibt der Fortschritt in „Brennendes Festmahl“ erhalten, und nicht abgeschlossene Untersuchungsereignisse bieten weiterhin dieselben Belohnungen. Wenn „Brennendes Festmahl“ während des Events nicht freigeschaltet wurde, kann später durch den Verbrauch von 3 „Realitätsanfang“ darauf zugegriffen werden.\n3. Das Abschließen von „Brennendes Festmahl“ gewährt unabhängig vom Event-Zeitraum „Posse: Festmahl des Verfalls“.\n\n<Title:Entschädigung für Aktivität Erwecken Klone>\n1. Schutzherren, die „Bewusstseinsdrift: Brennendes Festmahl“ zuvor bereits freigeschaltet hatten, erhalten bei erneutem Freischalten während dieser Aktivität Erwecken Klone 300 „Ur-Schienbein“ als Entschädigung.\n2. Für den zuvor erhaltenen eventexklusiven Avatar „Im Namen des Silbernen Schlüssels: Wanda“ werden Duplikate in 2000 „Ur-Schienbein“ umgewandelt.\n3. Für das zuvor erhaltene Resonanz-Aktivierungsmaterial „Lust am Vergnügen“ wird jeder Überschuss in 5000 „Rosenskript“ umgewandelt.\n"
  },
  Activity_56436_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_56477_ActivityName = {
    Text = "Verfluchung"
  },
  Activity_56478_ActivityName = {
    Text = "Jagdglück!"
  },
  Activity_56479_ActivityName = {
    Text = "Hirte der Seelen"
  },
  Activity_56480_ActivityName = {
    Text = "Brennende Gruppenfest"
  },
  Activity_56481_ActivityName = {
    Text = "Die Rückkehrer von Elworth"
  },
  Activity_56482_ActivityName = {
    Text = "Ruhige Spaltung"
  },
  Activity_59841_ActivityName = {
    Text = "Überwert Wachstums-Paket (veraltet)"
  },
  Activity_59841_ActivityPlot = {
    Text = "Nach dem Kauf kann „Davendale\" wachsen bis\n<BlueQuality:Lv50>, <BlueQuality:Alle Fähigkeiten Lv4>"
  },
  Activity_59842_ActivityName = {
    Text = "Überwert Wachstums-Paket (veraltet)"
  },
  Activity_59842_ActivityPlot = {
    Text = "Nach dem Kauf kann „Wanda\" wachsen bis\n<BlueQuality:Lv50>, <BlueQuality:Alle Fähigkeiten Lv4>"
  },
  Activity_59843_ActivityName = {
    Text = "Überwert Wachstums-Paket (veraltet)"
  },
  Activity_59843_ActivityPlot = {
    Text = "Nach dem Kauf kann „Tulu\" wachsen bis\n<BlueQuality:Lv50>, <BlueQuality:Alle Fähigkeiten Lv4>"
  },
  Activity_59844_ActivityName = {
    Text = "Überwert Wachstums-Paket (veraltet)"
  },
  Activity_59844_ActivityPlot = {
    Text = "Nach dem Kauf kann „Thais\" wachsen bis\n<BlueQuality:Lv50>, <BlueQuality:Alle Fähigkeiten Lv4>"
  },
  Activity_59845_ActivityName = {
    Text = "Überwert Wachstums-Paket (veraltet)"
  },
  Activity_59845_ActivityPlot = {
    Text = "Nach dem Kauf kann „Miryam\" wachsen bis\n<BlueQuality:Lv50>, <BlueQuality:Alle Fähigkeiten Lv4>"
  },
  Activity_59846_ActivityName = {
    Text = "Überwert Wachstums-Paket (veraltet)"
  },
  Activity_59846_ActivityPlot = {
    Text = "Nach dem Kauf kann „Hameln\" wachsen bis\n<BlueQuality:Lv50>, <BlueQuality:Alle Fähigkeiten Lv4>"
  },
  Activity_59847_ActivityName = {
    Text = "Erinnerungsgeschenk der Reise VIII"
  },
  Activity_59847_ActivityPlot = {
    Text = "Eine Erinnerung archiviert, eine Reise in die Vergangenheit. Denke daran, Respekt zu zollen"
  },
  Activity_59848_ActivityName = {
    Text = "Erinnerungsgeschenk der Reise III"
  },
  Activity_59848_ActivityPlot = {
    Text = "Eine Erinnerung archiviert, eine Reise in die Vergangenheit. Denke daran, Respekt zu zollen"
  },
  Activity_59849_ActivityName = {
    Text = "Überwert Wachstums-Paket (veraltet)"
  },
  Activity_59849_ActivityPlot = {
    Text = "Nach dem Kauf kann „Helot: Kette\" wachsen bis\n<BlueQuality:Lv50>, <BlueQuality:Alle Fähigkeiten Lv4>"
  },
  Activity_59850_ActivityName = {
    Text = "Erinnerungsgeschenk der Reise I"
  },
  Activity_59850_ActivityPlot = {
    Text = "Eine Erinnerung archiviert, eine Reise in die Vergangenheit. Denke daran, Respekt zu zollen"
  },
  Activity_59851_ActivityName = {
    Text = "Erinnerungsgeschenk der Reise · Prolog"
  },
  Activity_59851_ActivityPlot = {
    Text = "Eine Erinnerung archiviert, eine Reise in die Vergangenheit. Denke daran, Respekt zu zollen"
  },
  Activity_59852_ActivityName = {
    Text = "Erinnerungsgeschenk der Reise VII"
  },
  Activity_59852_ActivityPlot = {
    Text = "Eine Erinnerung archiviert, eine Reise in die Vergangenheit. Denke daran, Respekt zu zollen"
  },
  Activity_59853_ActivityName = {
    Text = "Erinnerungsgeschenk der Reise VI"
  },
  Activity_59853_ActivityPlot = {
    Text = "Eine Erinnerung archiviert, eine Reise in die Vergangenheit. Denke daran, Respekt zu zollen"
  },
  Activity_59854_ActivityName = {
    Text = "Erinnerungsgeschenk der Reise V"
  },
  Activity_59854_ActivityPlot = {
    Text = "Eine Erinnerung archiviert, eine Reise in die Vergangenheit. Denke daran, Respekt zu zollen"
  },
  Activity_59855_ActivityName = {
    Text = "Erinnerungsgeschenk der Reise IV"
  },
  Activity_59855_ActivityPlot = {
    Text = "Eine Erinnerung archiviert, eine Reise in die Vergangenheit. Denke daran, Respekt zu zollen"
  },
  Activity_59856_ActivityName = {
    Text = "Überwert Wachstums-Paket (veraltet)"
  },
  Activity_59856_ActivityPlot = {
    Text = "Nach dem Kauf kann „Murphy\" wachsen bis\n<BlueQuality:Lv50>, <BlueQuality:Alle Fähigkeiten Lv4>"
  },
  Activity_59857_ActivityName = {
    Text = "Überwert Wachstums-Paket (veraltet)"
  },
  Activity_59857_ActivityPlot = {
    Text = "Nach dem Kauf kann „Ryker\" wachsen bis\n<BlueQuality:Lv50>, <BlueQuality:Alle Fähigkeiten Lv4>"
  },
  Activity_59858_ActivityName = {
    Text = "Erinnerungsgeschenk der Reise II"
  },
  Activity_59858_ActivityPlot = {
    Text = "Eine Erinnerung archiviert, eine Reise in die Vergangenheit. Denke daran, Respekt zu zollen"
  },
  Activity_59859_ActivityName = {
    Text = "Überwert Wachstums-Paket (veraltet)"
  },
  Activity_59859_ActivityPlot = {
    Text = "Nach dem Kauf kann „Sorel\" wachsen bis\n<BlueQuality:Lv50>, <BlueQuality:Alle Fähigkeiten Lv4>"
  },
  Activity_59860_ActivityName = {
    Text = "Überwert Wachstums-Paket (veraltet)"
  },
  Activity_59860_ActivityPlot = {
    Text = "Nach dem Kauf kann „Horla\" wachsen bis\n<BlueQuality:Lv50>, <BlueQuality:Alle Fähigkeiten Lv4>"
  },
  Activity_59861_ActivityName = {
    Text = "Überwert Wachstums-Paket (veraltet)"
  },
  Activity_59861_ActivityPlot = {
    Text = "Nach dem Kauf kann „Salvador\" wachsen bis\n<BlueQuality:Lv50>, <BlueQuality:Alle Fähigkeiten Lv4>"
  },
  Activity_59862_ActivityName = {
    Text = "Überwert Wachstums-Paket (veraltet)"
  },
  Activity_59862_ActivityPlot = {
    Text = "Nach dem Kauf kann „Tawil\" wachsen bis\n<BlueQuality:Lv50>, <BlueQuality:Alle Fähigkeiten Lv4>"
  },
  Activity_59863_ActivityName = {
    Text = "Überwert Wachstums-Paket (veraltet)"
  },
  Activity_59863_ActivityPlot = {
    Text = "Nach dem Kauf kann „Lily\" wachsen bis\n<BlueQuality:Lv50>, <BlueQuality:Alle Fähigkeiten Lv4>"
  },
  Activity_59864_ActivityName = {
    Text = "Überwert Wachstums-Paket (veraltet)"
  },
  Activity_59864_ActivityPlot = {
    Text = "Nach dem Kauf kann „24„ wachsen bis\n<BlueQuality:Lv50>, <BlueQuality:Alle Fähigkeiten Lv4>"
  },
  Activity_59865_ActivityName = {
    Text = "Überwert Wachstums-Paket (veraltet)"
  },
  Activity_59865_ActivityPlot = {
    Text = "Nach dem Kauf kann „Doll: Inferno\" wachsen bis\n<BlueQuality:Lv50>, <BlueQuality:Alle Fähigkeiten Lv4>"
  },
  Activity_61156_ActivityName = {
    Text = "Endspieldurchgang"
  },
  Activity_61156_ActivityTips = {
    Text = "Eventregeln:\n1. Schließe Aufgaben ab, um Belohnungen in Endspieldurchgang zu erhalten\n2. Endspieldurchgang bleibt dauerhaft zugänglich\n3. Schalte Fortgeschrittene Chronik frei, um bei Aufgabenabschluss zusätzliche Belohnungen zu erhalten\nHinweis: Die aktivierte Fortgeschrittene Chronik gilt nur für dieses eine Chronik-Event."
  },
  Activity_61369_ActivityName = {
    Text = "Fortschreitende Melodie"
  },
  Activity_61369_ActivityPlot = {
    Text = "Schutzherren können eines der folgenden limitierten Schicksräder auswählen und kostenlos erwecken!"
  },
  Activity_61369_ActivityTips = {
    Text = "<Title:Übersicht>\nIm mysteriösen Schwarzen Tümpel, wo Wolken der Intrige wirbeln, dreht sich das Schicksrad immer wieder. Geleitet von Hamelns Musik harmonieren unzählige Melodien zum Schicksrad deiner Reise. Möge ihre Hilfe dich begleiten bis zur letzten Note der abschließenden Symphonie.\n\n<Title:Eventregeln>\nWährend des Events kannst du dich einen Tag einloggen, um eines der folgenden 12 limitierten Schicksräder auszuwählen und zu erwecken, darunter: Hymne des Herrschers, Kostbare Sammlung, Im Namen der Rose, Gnade durch Schmerz, Verborgene Geburt, Edikt der Königin, Schrifttafel, Verstümmelungsrückprall, Macht der Frommen, Der letzte Vers, Barmherzige Pflege und Stunde des Glücks."
  },
  Activity_61369_BannerText = {
    Text = "Erhalte ein limitiertes Schicksrad kostenlos"
  },
  Activity_61370_ActivityName = {Text = "Silberherz"},
  Activity_61370_ActivityPlot = {
    Text = "Logge dich täglich ein, um das limitierte Gedenk–SSR–Schicksrad „Reines Silberherz\" zu beanspruchen, insgesamt bis zu 16!"
  },
  Activity_61370_ActivityTips = {
    Text = "<Title:Einführung>\nEgal wie die Welt sich auf den Kopf stellen mag, solange jeder sein ursprüngliches, reines silbernes Herz bewahrt, wird die Geschichte unweigerlich ihren Kreislauf durchlaufen, und neues Leben wird auf der kargen Erde wiedergeboren.\n\n<Title:Eventregeln>\nWährend des Events können sich Schutzherren täglich einloggen, um das limitierte SSR–Schicksrad „Reines Silberherz„ zu beanspruchen, mit insgesamt 16 Abholungen.\nBelohnungen werden in der Reihenfolge der kumulativen Logins der Schutzherren freigeschaltet, und die täglichen Login–Belohnungen werden um 9 Uhr (GMT+8) aktualisiert."
  },
  Activity_61370_BannerText = {
    Text = "Kostenloses limitiertes SSR–Schicksrad"
  },
  Activity_61371_ActivityName = {
    Text = "Wunsch der Sechsschwingig voll aktiviert"
  },
  Activity_61371_ActivityPlot = {
    Text = "Inmitten der Turbulenzen des Schwarzen Tümpels wurde Silber aus unendlichen Dimensionen durch Dimensionsrisse an seine Ufer verstreut. Tawil sammelte es sorgfältig auf und legte es in eine Ecke des Schwarzen Tümpels. Obwohl dieses Silber die Verbreitung der Auflösung nicht aufhalten kann, werden die Gefühle und Empfindungen, die es in sich birgt, für immer strahlend leuchten."
  },
  Activity_61371_ActivityTips = {
    Text = "<Title:Übersicht>\nInmitten der Turbulenzen des Schwarzen Tümpels liegt Silber, das durch Dimensionsrisse aus unendlichen Dimensionen verstreut wurde, am Rand des Schwarzen Tümpels. Tawil sammelt es sorgfältig auf und legt es in eine Ecke des Schwarzen Tümpels. Obwohl dieses Silber die Verbreitung der Auflösung nicht aufhalten kann, werden die Erinnerungen und Gefühle, die es in sich birgt, stets strahlend leuchten.\n\n<Title:Eventregeln>\nWährend des Events können sich Schutzherren täglich einloggen, um 1000 Silber während der Aktivität zu erhalten, mit maximal 6 Abholungen.\nAm 7. kumulativen Login–Tag können Schutzherren direkt den limitierten Erweckten Körper „Tavi„ beanspruchen!\nBelohnungen werden nacheinander basierend auf den kumulativen täglichen Logins der Schutzherren freigeschaltet, und die täglichen Login–Belohnungen werden um 9 Uhr (GMT+8) aktualisiert."
  },
  Activity_61371_BannerText = {
    Text = "Logge dich ein und erhalte jede Menge Silber"
  },
  Activity_61482_ActivityName = {
    Text = "Aufstiegs-Gedenkgeschenk V"
  },
  Activity_61482_ActivityPlot = {
    Text = "Ein langer Weg, der die Dunkelheit durchdringt.\nDas Licht des Silberschlüssels wird uns leiten"
  },
  Activity_61483_ActivityName = {
    Text = "Aufstiegs-Gedenkgeschenk IV"
  },
  Activity_61483_ActivityPlot = {
    Text = "Ein langer Weg, der die Dunkelheit durchdringt.\nDas Licht des Silberschlüssels wird uns leiten"
  },
  Activity_61484_ActivityName = {
    Text = "Aufstiegs-Gedenkgeschenk VII"
  },
  Activity_61484_ActivityPlot = {
    Text = "Ein langer Weg, der die Dunkelheit durchdringt.\nDas Licht des Silberschlüssels wird uns leiten"
  },
  Activity_61485_ActivityName = {
    Text = "Aufstiegs-Gedenkgeschenk VI"
  },
  Activity_61485_ActivityPlot = {
    Text = "Ein langer Weg, der die Dunkelheit durchdringt.\nDas Licht des Silberschlüssels wird uns leiten"
  },
  Activity_61486_ActivityName = {
    Text = "Beförderungsgeschenk I"
  },
  Activity_61486_ActivityPlot = {
    Text = "Ein langer Weg, der die Dunkelheit durchdringt.\nDas Licht des Silberschlüssels wird uns leiten"
  },
  Activity_61487_ActivityName = {
    Text = "Aufstiegs-Gedenkgeschenk III"
  },
  Activity_61487_ActivityPlot = {
    Text = "Ein langer Weg, der die Dunkelheit durchdringt.\nDas Licht des Silberschlüssels wird uns leiten"
  },
  Activity_61488_ActivityName = {
    Text = "Aufstiegs-Gedenkgeschenk II"
  },
  Activity_61488_ActivityPlot = {
    Text = "Ein langer Weg, der die Dunkelheit durchdringt.\nDas Licht des Silberschlüssels wird uns leiten"
  },
  Activity_61489_ActivityName = {
    Text = "Aufstiegs-Gedenkgeschenk VIII"
  },
  Activity_61489_ActivityPlot = {
    Text = "Ein langer Weg, der die Dunkelheit durchdringt.\nDas Licht des Silberschlüssels wird uns leiten"
  },
  Activity_61517_ActivityName = {
    Text = "Geschenkkarton der Untersuchungsversorgung"
  },
  Activity_61517_ActivityPlot = {
    Text = "Erkundungsversorgung, bereitgestellt vom Misaq-Verwaltungsbüro. Von Alistair aus dem Treibgut des Schwarzen Beckens verfeinert."
  },
  Activity_61546_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_61546_ActivityPlot = {
    Text = "Nach dem Kauf kann „Tulu\" aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4, Übersteigerter Wutanfall freischalten>"
  },
  Activity_61547_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_61547_ActivityPlot = {
    Text = "Nach dem Kauf kann „Horla\" <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_61548_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_61548_ActivityPlot = {
    Text = "Nach dem Kauf kann „Faros\" <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_61549_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_61549_ActivityPlot = {
    Text = "Nach dem Kauf kann „Alva\" folgendes aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4, Übersteigerter Wutanfall freischalten>"
  },
  Activity_61550_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_61550_ActivityPlot = {
    Text = "Nach dem Kauf kann „Jenkin\" aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4, Übersteigerter Wutanfall freischalten>"
  },
  Activity_61551_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_61551_ActivityPlot = {
    Text = "Nach dem Kauf kann „ Pandia \" folgendes aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4, Übersteigerter Wutanfall freischalten>"
  },
  Activity_61552_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_61552_ActivityPlot = {
    Text = "Nach dem Kauf kann „Celeste\" <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_61553_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_61553_ActivityPlot = {
    Text = "Nach dem Kauf kann „24„ <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_61554_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_61554_ActivityPlot = {
    Text = "Nach dem Kauf kann „Faint\" <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_61555_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_61555_ActivityPlot = {
    Text = "Nach dem Kauf kann „Tinct\" aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4, Übersteigerter Wutanfall freischalten>"
  },
  Activity_61556_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_61556_ActivityPlot = {
    Text = "Nach dem Kauf kann „Casiah\" <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_61557_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_61557_ActivityPlot = {
    Text = "Nach dem Kauf kann „Salvador\" <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_61558_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_61558_ActivityPlot = {
    Text = "Nach dem Kauf kann „Salvador\" aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4, Übersteigerter Wutanfall freischalten>"
  },
  Activity_61559_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_61559_ActivityPlot = {
    Text = "Nach dem Kauf kann „Thais\" <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_61560_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_61560_ActivityPlot = {
    Text = "Nach dem Kauf kann „Lily\" aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4>, Übersteigerter Wutanfall freischalten"
  },
  Activity_61561_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_61561_ActivityPlot = {
    Text = "Nach dem Kauf kann „Goliath\" <BlueQuality:Erwachen> 3 aktivieren"
  },
  Activity_61562_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_61562_ActivityPlot = {
    Text = "Nach dem Kauf kann „Lily\" <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_61563_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_61563_ActivityPlot = {
    Text = "Nach dem Kauf kann „Sanga\" <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_61564_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_61564_ActivityPlot = {
    Text = "Nach dem Kauf kann „Davendale\" <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_61565_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_61565_ActivityPlot = {
    Text = "Nach dem Kauf kann „Nautila\" aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4, Übersteigerter Wutanfall freischalten>"
  },
  Activity_61566_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_61566_ActivityPlot = {
    Text = "Nach dem Kauf kann „Karen\" <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_61567_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_61567_ActivityPlot = {
    Text = "Nach dem Kauf kann „Alva\" <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_61568_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_61568_ActivityPlot = {
    Text = "Nach dem Kauf kann „Leigh\" <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_61569_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_61569_ActivityPlot = {
    Text = "Nach dem Kauf kann „Tulu\" <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_61570_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_61570_ActivityPlot = {
    Text = "Nach dem Kauf kann „Caecus\" <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_61571_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_61571_ActivityPlot = {
    Text = "Nach dem Kauf kann „Winkle\" aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4, Übersteigerter Wutanfall freischalten>"
  },
  Activity_61572_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_61572_ActivityPlot = {
    Text = "Nach dem Kauf kann „Wanda\" aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4, Übersteigerter Wutanfall freischalten>"
  },
  Activity_61573_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_61573_ActivityPlot = {
    Text = "Nach dem Kauf kann „Goliath\" aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4, Übersteigerter Wutanfall freischalten>"
  },
  Activity_61574_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_61574_ActivityPlot = {
    Text = "Nach dem Kauf kann „Ryker\" <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_61575_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_61575_ActivityPlot = {
    Text = "Nach dem Kauf kann „Nymphaea\" <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_61576_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_61576_ActivityPlot = {
    Text = "Nach dem Kauf kann „Caecus\" aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4>, Übersteigerter Wutanfall freischalten"
  },
  Activity_61577_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_61577_ActivityPlot = {
    Text = "Nach dem Kauf kann „Miryam\" <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_61578_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_61578_ActivityPlot = {
    Text = "Nach dem Kauf kann „Ryker\" aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4, Übersteigerter Wutanfall freischalten>"
  },
  Activity_61579_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_61579_ActivityPlot = {
    Text = "Nach dem Kauf kann „Sanga\" aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4, Übersteigerter Wutanfall freischalten>"
  },
  Activity_61580_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_61580_ActivityPlot = {
    Text = "Nach dem Kauf kann „Tinct\" <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_61581_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_61581_ActivityPlot = {
    Text = "Nach dem Kauf kann „Leigh\" aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4, Übersteigerter Wutanfall freischalten>"
  },
  Activity_61582_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_61582_ActivityPlot = {
    Text = "Nach dem Kauf kann „Liz\" <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_61583_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_61583_ActivityPlot = {
    Text = "Nach dem Kauf kann „Shiro\" aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4, Übersteigerter Wutanfall freischalten>"
  },
  Activity_61584_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_61584_ActivityPlot = {
    Text = "Nach dem Kauf kann „Casiah\" aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4, Übersteigerter Wutanfall freischalten>"
  },
  Activity_61585_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_61585_ActivityPlot = {
    Text = "Nach dem Kauf kann „Faros\" aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4, Übersteigerter Wutanfall freischalten>"
  },
  Activity_61586_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_61586_ActivityPlot = {
    Text = "Nach dem Kauf kann „Agrippa\" aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4, Übersteigerter Wutanfall freischalten>"
  },
  Activity_61587_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_61587_ActivityPlot = {
    Text = "Nach dem Kauf kann „Nautila\" <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_61588_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_61588_ActivityPlot = {
    Text = "Nach dem Kauf kann „Davendale\" aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4, Übersteigerter Wutanfall freischalten>"
  },
  Activity_61589_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_61589_ActivityPlot = {
    Text = "Nach dem Kauf kann „Hameln\" <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_61590_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_61590_ActivityPlot = {
    Text = "Nach dem Kauf kann „Liz\" aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4, Übersteigerter Wutanfall freischalten>"
  },
  Activity_61591_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_61591_ActivityPlot = {
    Text = "Nach dem Kauf kann „Miryam\" aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4>, Übersteigerter Wutanfall freischalten"
  },
  Activity_61592_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_61592_ActivityPlot = {
    Text = "Nach dem Kauf kann „Wanda\" <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_61593_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_61593_ActivityPlot = {
    Text = "Nach dem Kauf kann „Karen\" folgendes aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4, Übersteigerter Wutanfall freischalten>"
  },
  Activity_61594_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_61594_ActivityPlot = {
    Text = "Nach dem Kauf kann „Uvhash\" <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_61595_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_61595_ActivityPlot = {
    Text = "Nach dem Kauf kann „Thais\" aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4, Übersteigerter Wutanfall freischalten>"
  },
  Activity_61596_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_61596_ActivityPlot = {
    Text = "Nach dem Kauf kann „Uvhash\" aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4, Übersteigerter Wutanfall freischalten>"
  },
  Activity_61597_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_61597_ActivityPlot = {
    Text = "Nach dem Kauf kann „Hameln\" aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4, Übersteigerter Wutanfall freischalten>"
  },
  Activity_61598_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_61598_ActivityPlot = {
    Text = "Nach dem Kauf kann „Murphy\" <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_61599_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_61599_ActivityPlot = {
    Text = "Nach dem Kauf kann „Sorel\" <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_61600_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_61600_ActivityPlot = {
    Text = "Nach dem Kauf kann „Sorel\" aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4, Übersteigerter Wutanfall freischalten>"
  },
  Activity_61601_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_61601_ActivityPlot = {
    Text = "Nach dem Kauf kann „Shiro\" <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_61602_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_61602_ActivityPlot = {
    Text = "Nach dem Kauf kann „Horla\" aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4, Übersteigerter Wutanfall freischalten>"
  },
  Activity_61603_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_61603_ActivityPlot = {
    Text = "Nach dem Kauf kann „Tavi\" <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_61604_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_61604_ActivityPlot = {
    Text = "Nach dem Kauf kann „24„ aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4, Übersteigerter Wutanfall freischalten>"
  },
  Activity_61605_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_61605_ActivityPlot = {
    Text = "Nach dem Kauf kann „Agrippa\" <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_61606_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_61606_ActivityPlot = {
    Text = "Nach dem Kauf kann „ Pandia \" <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_61607_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_61607_ActivityPlot = {
    Text = "Nach dem Kauf kann „Helot: Kette\" aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4, Übersteigerter Wutanfall freischalten>"
  },
  Activity_61608_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_61608_ActivityPlot = {
    Text = "Nach dem Kauf kann „Jenkin\" <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_61609_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_61609_ActivityPlot = {
    Text = "Nach dem Kauf kann „Nymphaea\" folgendes aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4, Übersteigerter Wutanfall freischalten>"
  },
  Activity_61610_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_61610_ActivityPlot = {
    Text = "Nach dem Kauf kann „Winkle\" <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_61611_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_61611_ActivityPlot = {
    Text = "Nach dem Kauf kann „Faint\" aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4, Übersteigerter Wutanfall freischalten>"
  },
  Activity_61612_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_61612_ActivityPlot = {
    Text = "Nach dem Kauf kann „Murphy\" aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4, Übersteigerter Wutanfall freischalten>"
  },
  Activity_61613_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_61613_ActivityPlot = {
    Text = "Nach dem Kauf kann „Tavi\" aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4, Übersteigerter Wutanfall freischalten>"
  },
  Activity_61614_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_61614_ActivityPlot = {
    Text = "Nach dem Kauf kann „Helot: Kette\" <BlueQuality:Erwachen 3> aktivieren"
  },
  Activity_61615_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_61615_ActivityPlot = {
    Text = "Nach dem Kauf kann „Celeste\" aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4, Übersteigerter Wutanfall freischalten>"
  },
  Activity_65387_ActivityName = {
    Text = "Die Entschuldigung der Schulkatze"
  },
  Activity_65387_ActivityPlot = {
    Text = "Aufgrund kürzlicher Schwachstellen in den Schutzmaßnahmen der Schule nehmen <Del:„Temporärer Text, Roter Punkt\"> Auflösungs–Belästigungsvorfälle auf dem Campus zu und verursachen den Schülern große Unannehmlichkeiten. Daher hat die Schulverwaltung mehrere Versorgungspunkte eingerichtet, um Materialien als Entschädigung zu verteilen. (Angesichts der Verantwortung für die Versäumnisse im Anlagenmanagement werden sämtliche Versorgungsmaterialien diesmal vollständig von der Schulkatze transportiert.)"
  },
  Activity_65387_ActivityTips = {
    Text = "<Title:Übersicht>\nIn letzter Zeit kam es aufgrund von Lücken in den Schutzmaßnahmen der Schule zu einer zunehmenden Anzahl von <Del>„Temporärer Text, roter Punkt„> Auflösungsvorfällen, die den Campus stören und den Schülern erhebliche Unannehmlichkeiten bereiten. Daher hat die Schulverwaltung mehrere Versorgungspunkte eingerichtet, um Vorräte als Entschädigung zu verteilen. (Aufgrund der Verantwortung für Fehler im Anlagenmanagement wird die Verteilung der Materialien vollständig von der Schulkatze übernommen.)\n\n<Title:Eventregeln>\nWährend des Events können sich Schutzherren täglich einloggen, um 500 Silber aus „Die Entschuldigung der Schulkatze„ zu beanspruchen, mit maximal 5 Abholungen.\nBelohnungen werden nacheinander basierend auf den kumulativen täglichen Logins der Schutzherren freigeschaltet, und die täglichen Login–Belohnungen werden um 9 Uhr (GMT+8) aktualisiert."
  },
  Activity_65387_BannerText = {
    Text = "Logge dich ein und erhalte Silber"
  },
  Activity_65502_ActivityName = {
    Text = "Fortschreitende Melodie: Duett"
  },
  Activity_65502_ActivityPlot = {
    Text = "Schutzherren können eines der folgenden limitierten Schicksräder auswählen und kostenlos erwecken!"
  },
  Activity_65502_ActivityTips = {
    Text = "<Title:Übersicht>\nIm mysteriösen Schwarzen Tümpel, wo Wolken der Intrige wirbeln, dreht sich das Schicksrad immer wieder. Geleitet von Hamelns Musik harmonieren unzählige Melodien zum Schicksrad deiner Reise. Möge ihre Hilfe dich begleiten bis zur letzten Note der abschließenden Symphonie.\n\n<Title:Eventregeln>\nWährend des Events kannst du dich einen Tag einloggen, um eines der folgenden 12 limitierten Schicksräder auszuwählen und zu erwecken, darunter: Hymne des Herrschers, Kostbare Sammlung, Im Namen der Rose, Gnade durch Schmerz, Verborgene Geburt, Edikt der Königin, Schrifttafel, Verstümmelungsrückprall, Macht der Frommen, Der letzte Vers, Barmherzige Pflege und Stunde des Glücks."
  },
  Activity_65502_BannerText = {
    Text = "Erhalte ein limitiertes Schicksrad kostenlos"
  },
  Activity_65521_ActivityName = {
    Text = "Geschenkkarton der Untersuchungsversorgung"
  },
  Activity_65521_ActivityPlot = {
    Text = "Erkundungsversorgung, bereitgestellt vom Misaq-Verwaltungsbüro. Von Alistair aus dem Treibgut des Schwarzen Beckens verfeinert."
  },
  Activity_65949_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65949_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65950_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65950_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65951_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65951_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65952_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65952_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65953_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65953_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65954_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65954_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65955_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65955_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65956_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65956_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65957_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65957_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65958_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65958_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65959_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65959_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65960_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65960_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65961_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65961_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65962_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65962_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65963_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65963_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65964_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65964_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65965_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65965_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65966_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65966_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65967_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65967_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65968_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65968_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65969_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65969_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65970_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65970_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65971_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65971_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65972_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65972_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65973_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65973_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65974_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65974_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65975_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65975_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65976_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65976_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65977_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65977_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65978_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65978_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65979_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65979_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65980_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65980_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65981_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65981_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65982_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65982_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65983_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65983_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65984_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65984_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65985_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65985_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65986_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65986_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65987_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65987_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65988_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65988_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65989_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65989_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65990_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65990_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65991_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65991_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65992_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65992_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65993_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65993_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65994_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65994_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65995_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65995_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65996_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65996_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65997_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65997_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65998_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65998_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_65999_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_65999_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_66000_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_66000_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_66001_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_66001_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_66002_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_66002_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_66003_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_66003_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_66004_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_66004_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_66005_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_66005_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_66006_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_66006_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_66007_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_66007_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_66008_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_66008_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_66009_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_66009_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_66010_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_66010_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_66011_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_66011_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_66012_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_66012_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_66013_ActivityName = {
    Text = "Schülergeschenk"
  },
  Activity_66013_ActivityTips = {
    Text = "Eventregeln:\n1. Schutzherren können nach dem täglichen Login in „Schülergeschenk \" tägliche Anmeldebelohnungen erhalten.\n2. Belohnungen werden nacheinander basierend auf den kumulierten Anmeldetagen des Schutzherren freigeschaltet. Tägliche Anmeldebelohnungen werden um 9:00(GMT+8) aktualisiert."
  },
  Activity_66375_ActivityName = {
    Text = "Entscheidung: Urschatten"
  },
  Activity_66375_ActivityPlot = {
    Text = "Sein Blick streift durch unzählige Dimensionen und trifft auf Tausende silberner Gestalten.\nSie sind klein und zerbrechlich. Sie kämpfen für das Gedächtnis, bis zum Tod"
  },
  Activity_66375_ActivityStageEndContent = {
    Text = "Event abgeschlossen, weiter untersuchen"
  },
  Activity_66375_ActivityTips = {
    Text = "<Title: Gemeinsam gegen das Ursprüngliche>\n· „Gemeinsam gegen das Ursprüngliche“ enthält 7 nicht wiederholbare Ebenen, die direkt gegen das Ursprüngliche Auge antreten. Am ersten Tag der Aktivität werden die ersten 3 Ebenen freigeschaltet, danach wird alle 3 Tage eine weitere Ebene freigeschaltet.\n· Nach jedem Sieg gegen das entsprechende Ursprüngliche Auge erhält man die entsprechende Belohnung.\n· Jede Art des Ursprünglichen Auges hat zahlreiche Duplikate. Jedes Mal, wenn ein Hüter ein bestimmtes Ursprüngliches Auge besiegt, verringert sich die „Weltweite verbleibende Anzahl“ dieses Typs um 1. Wenn alle Duplikate eines Typs besiegt sind, wird die entsprechende Ebene geschlossen und kann nicht erneut betreten werden.\n· Alle Ebenen werden von der „Katastrophen Schwarzen Flut – Endphase“ beeinflusst. Allerdings bietet jede Ebene unterschiedliche „Reines Silbernes Herz“-Relikte, die dir mächtige Boni gewähren. Zudem stellt jede Ebene ein „Auge des Wissens“-Relikt bereit, das Tave am Beginn des Kampfes 120 Wahnsinn verleiht und alle von ihr verursachten Schäden, Schutzschilde sowie Heilungseffekte um 50 % erhöht.\n· Für alle Ebenen ist eine Unterstützung durch einen Verbündeten erforderlich. Während der gesamten Aktivität kann jeder gegenseitig befreundete Hüter dir nur einmal helfen. Aufgrund der Unterstützung wird die tatsächliche Affinitätsbelohnung um zusätzliche 50 % erhöht.\n· Hüter müssen mindestens den Erkundungsauftrag 2-9 abgeschlossen haben, um an dieser Aktivität teilnehmen zu können.\n\n<Title:Erkundungsauftrag: Epilog>\n· Die Originalversionen jedes Ursprünglichen Auges müssen jedoch in den Erkundungsaufträgen 9-5 bis 9-11 selbst besiegt werden. Diese besonderen Ebenen besitzen weder Erfolge, noch Sterne, noch Unterstützung durch das „Auge des Wissens“-Relikt und es kann keine Verbündetenhilfe genutzt werden. Zudem sind sie besonders schwierig.\n· Nach dem Ende der Aktivität „Gemeinsam gegen das Ursprüngliche“ werden die nachfolgenden Ebenen des Erkundungsauftrags „Epilog“ freigeschaltet. Durch das gemeinsame Besiegen aller Duplikate der verschiedenen Ursprünglichen Augen mit anderen Hütern kann man die entsprechenden Ebenen in den Erkundungsaufträgen 9-5 bis 9-11 vorzeitig freischalten.\n\n."
  },
  Activity_66375_BannerText = {
    Text = "Zeitlich begrenztes Sonderereignis!"
  },
  Activity_66908_ActivityName = {
    Text = "Fruchtbarkeitssaft"
  },
  Activity_66908_ActivityTips = {
    Text = "<Title:Event–Regeln>\nWährend des Events „Atem der Fruchtbarkeit\" können Schutzherren die vom System voreingestellten Formationen mit Thais verwenden, um die vorgesehenen Level unbegrenzt oft zu spielen.\nBeim Spielen der Event–Level können die Erweckten Körper in der Formation nicht angepasst werden.\n<Title:Event–Belohnungen>\nNach dem erstmaligen erfolgreichen Abschluss einer Level–Herausforderung können Probebelohnungen auf der Event–Oberfläche abgeholt werden."
  },
  Activity_67077_ActivityName = {
    Text = "Denkanstoß zur Reise IX"
  },
  Activity_67077_ActivityPlot = {
    Text = "Eine Erinnerung archiviert, eine Reise in die Vergangenheit. Denke daran, Respekt zu zollen"
  },
  Activity_67718_ActivityName = {
    Text = "Bevor der Frühling verwelkt – Rekreation"
  },
  Activity_67718_ActivityPlot = {
    Text = "Das Lachen der Mädchen hallte im Garten wider, der noch nicht in Flammen stand.\nVerweile in dieser schönen Vergangenheit, mein Freund.\nHöre den Frühling, der noch nicht verblüht ist, leise Geschichten aus der Vergangenheit erzählen"
  },
  Activity_67718_ActivityStageEndContent = {
    Text = "Event beendet, nur Teilnahme an „Colettes Blumenhaus\" möglich"
  },
  Activity_67718_ActivityTips = {
    Text = "<Title:Aktivitätsübersicht>\n1,Während der Aktivität können Schutzherren durch die zeitlich begrenzten Spielmodi „Garten der Erinnerungen„, „Kuss der Muse„ und „Erfolgsbelohnungen„ drei Arten von „Poesie„ sammeln. „Poesie„ kann in „Kolettes Blumenhaus„ gegen Gegenstandsbelohnungen eingetauscht werden, darunter das auf die Aktivität limitierte SR-Schicksrad „Poetische vergangene Tage„, „Unbefleckter Kern„, „Lumenkern„, „Weisheitsstein Splitter„, „Mimetische Kristall„ und mehr.\n2,Während der Aktivität wird „Sondereinsatzdokument: Rosenresidenz„ kostenlos freigeschaltet.\n\n<Title:Aktivitätszeitraum>\n1,10. August 9:00 - 7. September 9:00 (GMT+8): Alle Aktivitätsinhalte sind verfügbar.\n2,7. September 9:00 - 14. September 9:00 (GMT+8): Nur „Kolettes Blumenhaus„ und „Erfolgsbelohnungen„ bleiben erhalten, alle anderen Inhalte sind Beendet und nicht mehr verfügbar.\n\n<Title: Garten der Erinnerungen>\n1,„Garten der Erinnerungen„ enthält 5 Level, die alle 2 Tage automatisch 1 nach dem anderen freigeschaltet werden.\n2,Jede Herausforderung verbraucht „Menophin„ × 120. Bei erfolgreichem Abschluss werden die Aktivitätswährungen „melancholische Poesie„, „Poem des Bedauerns„ und „Fröhliches Gedicht„ erhalten.\n3,Nach dem Abschließen eines Levels wird die „Reproduktion„-Funktion für dieses Level freigeschaltet. Bitte beachten: Bei Verwendung der „Reproduktion„-Funktion kann keine Synchro-Rate erhalten werden.\n4,Die Kampfunterstützung der Alumnivereinigung und „Resonanz: Gartenklage„ können genutzt werden, um das Abschließen der Level zu erleichtern.\n5,Am 2. Tag nach der Freischaltung eines Levels wird der Wahnsinnsmodus für dieses Level freigeschaltet. Der erstmalige Abschluss des Wahnsinnsmodus gewährt reichhaltige Aktivitätswährungsbelohnungen.\n6,Bitte beachten: Herausforderungen im Wahnsinnsmodus verbrauchen kein Menophin, können nicht reproduziert werden, und nach dem erstmaligen Abschluss werden bei wiederholten Herausforderungen keine Aktivitätswährungsbelohnungen mehr gewährt.\n\n<Title: Poesiebonus>\n1,Wenn Schutzherren bestimmte Erwecker oder Schicksräder besitzen (kein Einsatz erforderlich), erhalten die „melancholische Poesie„, „Poem des Bedauerns„ und „Fröhliches Gedicht„ aus den Levelbelohnungen von „Garten der Erinnerungen„ zusätzliche Dropboni (einschließlich Reproduktion). Die genauen Boni sind wie folgt:\n·Erwecker „Horla„: Erwachen 0/1/2/3 und höher, Bonus 20%/30%/40%/50%\n·SSR-Schicksrad „Der letzte Vers„: Stapel 0/1/2/3 und höher, Bonus 20%/30%/40%/50%\n·SR-Schicksrad „Poetische vergangene Tage„: Stapel 0/1/2/3 und höher, Bonus 20%/30%/40%/50%\n2,Der „Poesiebonus„ verschiedener Erwecker oder Schicksräder wird kumulativ berechnet.\n3,Besonders zu beachten: Die Belohnungen für den erstmaligen Abschluss im Wahnsinnsmodus werden nicht vom „Poesiebonus„ beeinflusst.\n\n<Title:Resonanz: Gartenklage>\n1,Schutzherren können durch das Abschließen von Aktivitätserfolgen „Ascheherz„ erhalten.\n2,Durch den Verbrauch von „Ascheherz„ wird „Resonanz: Gartenklage„ aktiviert, was folgende Boni gewährt:\n(1)Der Schutzherr wird im Aktivitätsspielodus „Garten der Erinnerungen„ stärker, wodurch Herausforderungen leichter zu bewältigen sind.\n(2)Die nach dem Abschließen von „Garten der Erinnerungen„-Herausforderungen erhaltenen Aktivitätswährungen werden erhöht.\n(3)Der Aktivitätsspielodus „Kuss der Muse„ wird aktiviert.\n\n<Title: Kuss der Muse>\n·Nach Aktivierung der Resonanz „Alles wächst„ werden jede Stunde automatisch „melancholische Poesie„ × 60 erhalten, maximal für 25 Stunden gespeichert.\n·Nach Aktivierung der Resonanz „Gedicht gegen Blume„ können durch „Kuss der Muse„ jede Stunde zusätzlich „Poem des Bedauerns„ × 60 erhalten werden.\n\n<Title: Kolettes Blumenhaus>\n1,„Kolettes Blumenhaus„ verfügt über drei Blumenbeete, die zu folgenden Zeiten öffnen:\n·„Schwertlilien-Blumenbeet„: Öffnet am 10. August um 9 Uhr.\n·„Glockenblumen-Blumenbeet„: Öffnet am 12. August um 9 Uhr.\n·„Rosenblumen-Blumenbeet„: Öffnet am 14. August um 9 Uhr.\n2,Jeder Tausch verbraucht „melancholische Poesie„/„Poem des Bedauerns„/„Fröhliches Gedicht„ × 750 und gewährt zufällig fünf Gegenstandsbelohnungen aus dem Blumenbeet.\n3,Die Gegenstandsbelohnungen jedes Blumenbeetes sind in „Spezielle Gegenstände„ und „Normale Gegenstände„ unterteilt. Beim Zurücksetzen kann die verbleibende Anzahl der speziellen Gegenstandsbelohnungen auf das Maximum zurückgesetzt werden. Die genauen Regeln lauten:\n(1)Erste 2 Rücksetzungen: Wenn keine „Speziellen Gegenstände„ mehr Verbleibend sind, können Schutzherren wählen, zurückzusetzen – dabei werden die verbleibenden Mengen von „Speziellen Gegenständen„ und „Normalen Gegenständen„ auf das Maximum zurückgesetzt; oder sie können weiter tauschen. Wenn auch keine „Normalen Gegenstände„ mehr Verbleibend sind, muss zurückgesetzt werden, um weiterzutauschen.\n(2)Ab der 3. Rücksetzung: Das Zurücksetzen ist erst möglich, wenn keine „Normalen Gegenstände„ mehr Verbleibend sind. Das Zurücksetzen setzt nur die verbleibende Menge der „Normalen Gegenstände„ auf das Maximum zurück; „Spezielle Gegenstände„ werden nicht mehr zurückgesetzt.\n4,Nach dem 14. September 9:00 (GMT+8) werden verbleibende nicht eingetauschte „Poesie„ im Verhältnis von Rosenskript × 40 pro Einheit zurückgekauft. Schutzherren werden gebeten, ihre E-Mails zu überprüfen.\n\n<Title: Sondereinsatzdokument>\n1,Während der Aktivität wird „Sondereinsatzdokument: Rosenresidenz„ kostenlos freigeschaltet. Alle 2 Tage werden neue Ereignisse eingeführt. Nach dem Abschließen von „Sondereinsatzdokument: Rosenresidenz„ können in den Erfolgsbelohnungen Silberkern, das auf die Aktivität limitierte SR-Schicksrad „Poetische vergangene Tage„ und weitere Belohnungen erhalten werden. Erfolgsbelohnungen sind nur während der Aktivität verfügbar und können nach Ende der Aktivität nicht mehr abgeschlossen oder abgeholt werden.\n2,Nach Ende der Aktivität bleibt der Ermittlungsfortschritt von „Sondereinsatzdokument: Rosenresidenz„ erhalten. Falls „Sondereinsatzdokument: Rosenresidenz„ während der Aktivität nicht freigeschaltet wurde, kann es nach Ende der Aktivität weiterhin durch den Verbrauch von „Realitätsanfang„ × 7 freigeschaltet werden.\n3,Unabhängig davon, ob es während der Aktivität ist oder nicht, kann nach dem Abschließen von „Sondereinsatzdokument: Rosenresidenz„ die „Posse: Frühlingsvers„ erhalten werden."
  },
  Activity_67718_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_67719_ActivityName = {
    Text = "Geständnis-Ereignis Rabatt-Freischaltungsaktion"
  },
  Activity_67721_ActivityName = {
    Text = "Bevor der Frühling verwelkt – Rekreation"
  },
  Activity_67721_ActivityPlot = {
    Text = "Das Lachen der Mädchen hallte im Garten wider, der noch nicht in Flammen stand.\nVerweile in dieser schönen Vergangenheit, mein Freund.\nHöre den Frühling, der noch nicht verblüht ist, leise Geschichten aus der Vergangenheit erzählen"
  },
  Activity_67721_ActivityStageEndContent = {
    Text = "Event beendet, nur Teilnahme an „Colettes Blumenhaus\" möglich"
  },
  Activity_67721_ActivityTips = {
    Text = "<Title:Aktivitätsübersicht>\n1. Während der Aktivität können Geheimnisträger durch die zeitlich begrenzten Spielmodi „Garten der Erinnerungen„, „Kuss der Muse„ und „Erreichungsbelohnung„ drei Arten von „Gedichten„ sammeln. Diese „Gedichte„ können im „Kolettes Blumenhaus„ zum Austausch für Gegenstandsbelohnungen verwendet werden, einschließlich der zeitlich begrenzten SR-Schicksalsräder „Blumen und Gedichte der Vergangenheit„, „Unbefleckter Kern„, „Lumenkern„, „Weisheitsstein Splitter„ und „Mimetische Kristall„ usw. \n2. Während der Aktivität wird „Sondereinsatzdokument: Rosenresidenz„ kostenlos geöffnet. \n\n<Title:Aktivitätszeit>\n1. 25. August 9:00 - 8. September 9:00 (GMT+8), alle Aktivitätsinhalte sind verfügbar. \n2. 8. September 9:00 - 15. September 9:00 (GMT+8), nur „Kolettes Blumenhaus„ und „Erreichungsbelohnung„ bleiben erhalten, alle anderen Inhalte sind beendet und nicht mehr verfügbar. \n\n<Title:Garten der Erinnerungen>\n1. „Garten der Erinnerungen„ umfasst 5 Levels, die alle 2 Tage automatisch freigeschaltet werden. \n2. Jede Herausforderung verbraucht „Menophin„ × 120, und bei erfolgreichem Abschluss erhält man die Aktivitätswährung „melancholische Poesie„, „Poem des Bedauerns„ und „Fröhliches Gedicht„. \n3. Nach dem Abschluss eines Levels wird die „Reproduktions„-Funktion für dieses Level freigeschaltet. Bitte beachten: Bei Verwendung der „Reproduktions„-Funktion kann die Synchronisationsrate nicht erlangt werden. \n4. Es können Alumni-Helfer und „Resonanz: Gartenklage„ verwendet werden, um das Abschließen der Levels zu erleichtern. \n\n<Title:Gedichtbonus>\n1. Geheimnisträger, die über bestimmte Erwecker oder Schicksalsräder verfügen (keine Aufstellung erforderlich), können zusätzliche Drops für die „melancholische Poesie„, „Poem des Bedauerns„ und „Fröhliches Gedicht„ in den Belohnungen der Aufgaben im „Garten der Erinnerungen„ erhalten (einschließlich Reproduktion). Die genauen Boni sind wie folgt: \n· Erwecker „Horla„: Erwachen 0/1/2/3 und mehr, Bonus 20%/30%/40%/50% \n· SSR-Schicksalsrad „Der letzte Vers„: Stapelposition 0/1/2/3 und mehr, Bonus 20%/30%/40%/50% \n· SR-Schicksalsrad „Blumen und Gedichte der Vergangenheit„: Stapelposition 0/1/2/3 und mehr, Bonus 20%/30%/40%/50% \n2. Verschiedene Erwecker oder Schicksalsräder werden in einer additiven Weise berechnet. \n3. Besonders, die erste Challenge-Belohnung im Wahnsinnsmodus wird nicht von „Gedichtbonus„ beeinflusst. \n\n<Title:Resonanz: Gartenklage>\n1. Geheimnisträger können durch das Erfüllen von Aktivitätsleistungen „Ascheherz„ erhalten. \n2. Durch den Verbrauch von „Ascheherz„ wird „Resonanz: Gartenklage„ aktiviert, was folgende Boni gewährt: \n(1) Macht die Geheimnisträger in der Aktivitätsversion „Garten der Erinnerungen„ stärker, die Herausforderungen werden einfacher. \n(2) Erhöht die Aktivitätswährung, die nach Abschluss der Herausforderungen im „Garten der Erinnerungen„ erhalten wird. \n(3) Aktiviert die Aktivitätsversion „Kuss der Muse„. \n\n<Title:Kuss der Muse>\n· Nach Aktivierung der Resonanz „Alles wächst„ erhält man jede Stunde automatisch 60 „melancholische Poesie„, maximal 25 Stunden. \n· Nach Aktivierung der Resonanz „Gedicht gegen Blume„ erhält man jede Stunde zusätzlich 60 „Poem des Bedauerns„ durch „Kuss der Muse„. \n\n<Title:Kolettes Blumenhaus>\n1. „Kolettes Blumenhaus„ hat insgesamt drei Blumenbeete, die zu folgenden Zeiten geöffnet werden: \n· „Iris-Beet„: Öffnung am 25. August um 9 Uhr. \n· „Glockenblumen-Beet„: Öffnung am 27. August um 9 Uhr. \n· „Rosen-Beet„: Öffnung am 29. August um 9 Uhr. \n2. Jeder Austausch kostet 750 „melancholische Poesie„/„Poem des Bedauerns„/„Fröhliches Gedicht„ und erhält zufällig fünf Gegenstandsbelohnungen aus dem Blumenbeet. \n3. Die Gegenstandsbelohnungen jedes Blumenbeets sind in „Spezielle Gegenstände„ und „Normale Gegenstände„ unterteilt, und beim Zurücksetzen kann die verbleibende Anzahl der speziellen Gegenstandsbelohnungen auf das Maximum zurückgesetzt werden. Die spezifischen Regeln sind: \n(1) Bei den ersten 2 Rücksetzungen: Wenn keine speziellen Gegenstände mehr vorhanden sind, kann der Geheimnisträger wählen, zurückzusetzen, was die verbleibende Anzahl der speziellen und normalen Gegenstände auf das Maximum zurücksetzt; er kann auch wählen, weiter zu tauschen, und wenn keine normalen Gegenstände mehr vorhanden sind, muss zurückgesetzt werden, um weiter zu tauschen. \n(2) Ab der 3. Rücksetzung: Wenn keine normalen Gegenstände mehr vorhanden sind, kann zurückgesetzt werden, was die verbleibende Anzahl der normalen Gegenstände auf das Maximum zurücksetzt, spezielle Gegenstände werden nicht mehr zurückgesetzt. \n4. Nach dem 15. September um 9:00 (GMT+8) werden die verbleibenden nicht getauschten „Gedichte„ gemäß dem Verhältnis von 1 gegen „Rosenskript„ × 40 zurückgewonnen. Bitte beachten Sie, dass Geheimnisträger die E-Mails überprüfen. \n\n<Title:Sondereinsatzdokument>\n1. Während der Aktivität wird „Sondereinsatzdokument: Rosenresidenz„ kostenlos geöffnet. Alle 2 Tage wird ein neues Ereignis veröffentlicht, und nach dem Abschluss von „Sondereinsatzdokument: Rosenresidenz„ können im Erreichungsbelohnung Silberkern und zeitlich begrenzte SR-Schicksalsräder „Blumen und Gedichte der Vergangenheit„ usw. erhalten werden. Die Erreichungsbelohnung ist nur während der Aktivität verfügbar, nach Ende der Aktivität kann sie nicht mehr abgeschlossen oder empfangen werden. \n2. Nach dem Ende der Aktivität wird der Fortschritt der Untersuchung in „Sondereinsatzdokument: Rosenresidenz„ beibehalten. Wenn „Sondereinsatzdokument: Rosenresidenz„ während der Aktivität nicht freigeschaltet wurde, kann nach Ende der Aktivität weiterhin „Realitätsanfang„ × 7 zur Freischaltung verwendet werden. \n3. Unabhängig davon, ob während der Aktivität oder nicht, nach dem Abschluss von „Sondereinsatzdokument: Rosenresidenz„ kann „Posse: Frühlingsvers„ erhalten werden."
  },
  Activity_67721_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_67723_ActivityName = {
    Text = "Geständnis-Ereignis Rabatt-Freischaltungsaktion"
  },
  Activity_67725_ActivityName = {
    Text = "Affinitätsverdopplungsaktivität"
  },
  Activity_67726_ActivityName = {
    Text = "Hirte der Seelen·Replik"
  },
  Activity_67726_ActivityPlot = {
    Text = "Er litt für dich, trug deine Plagen.\nDurch sein Fleisch wurdest du geheilt;\nDurch sein Leben wurde dir vergeben"
  },
  Activity_67726_ActivityStageEndContent = {
    Text = "Das Event ist beendet. Derzeit ist nur „Kirchen-Wohltätigkeitsverkauf\" verfügbar."
  },
  Activity_67726_ActivityTips = {
    Text = "<Title:Aktivitätsübersicht>\n1. Während der Aktivitätsperiode können Geheimnisträger durch zeitlich begrenzte Spielmodi „Pfad der Kirche \", „Güte der Bürger\" und „Erreichungsbelohnung \" die Aktivitätswährung „Wohltätigkeitsgutscheine\" sammeln. „Wohltätigkeitsgutscheine \" können im „Bazar der Kirche\" gegen zufällige Waren eingetauscht werden, einschließlich der aktivitätsbegrenzten SR Schicksalsräder „Spiegelbild \", Unbefleckter Kern, Lumenkern usw. \n2. Während der Aktivitätsperiode wird „Sondereinsatzdokument: Blutfarbe\" kostenlos geöffnet. Durch das Abschließen von Aktivitätsleistungen kann auch das aktivitätsbegrenzte Profilbild „Im Namen des Silbernen Schlüssels: Salvador \" erhalten werden!\n\n<Title:Aktivitätszeit>\n1. 24. März 9:00 - 7. April 9:00(GMT+8), alle Aktivitätsinhalte sind verfügbar.\n2. 7. April 9:00 - 14. April 9:00(GMT+8), nur „Bazar der Kirche\" und „Erreichungsbelohnung \" bleiben erhalten, andere Inhalte sind beendet und nicht mehr verfügbar.\n\n<Title:Pfad der Kirche>\n1. Der „Pfad der Kirche\" umfasst 5 Level, die alle 2 Tage automatisch geöffnet werden.\n2. Jede Herausforderung verbraucht „Menophin \" × 120, bei erfolgreicher Herausforderung erhält man die Aktivitätswährung „Wohltätigkeitsgutscheine\".\n3. Nach dem Abschluss eines Levels wird die „Reproduktion \" Funktion für dieses Level freigeschaltet. Bitte beachten: Bei der Nutzung der „Reproduktion\" Funktion kann die Synchro-Rate nicht erhalten werden.\n4. Alumni-Hilfe und „Resonanz: Abzweigung der Seelen \" können genutzt werden, um dir das Bestehen der Level zu erleichtern. \n\n<Title:Glanzbonus>\n1. Unter dem Einfluss des „Seelenstrahls\" haben Geheimnisträger mit bestimmten Erweckten oder Schicksalsrädern(nicht im Einsatz erforderlich) die Möglichkeit, dass die „Wohltätigkeitsgutscheine \" in den Belohnungen der „Pfad der Kirche\" Levelaufgaben einen zusätzlichen Drop-Bonus(einschließlich Reproduktion) erhalten, die spezifischen Boni sind wie folgt:\n· Erweckter „Salvador \": Erwachen 0/1/2/3 und höher, Bonus 20%/30%/40%/50%.\n· SSR Schicksalsrad „Schrifttafel\": Stapelposition 0/1/2/3 und höher, Bonus 20%/30%/40%/50%.\n· SR Schicksalsrad „Spiegelbild \": Stapelposition 0/1/2/3 und höher, Bonus 20%/30%/40%/50%.\n2. Die „Glanzboni\" verschiedener Erweckter oder Schicksalsräder werden kumulativ berechnet.\n3. Besonders, die Belohnungen für den ersten Abschluss der Wahnsinnsmodus-Herausforderung werden nicht vom „Glanzbonus \" beeinflusst.\n\n<Title:Resonanz: Abzweigung der Seelen>\n1. Geheimnisträger können durch das Abschließen von Aktivitätsleistungen „Buße\" erhalten.\n2. Durch den Verbrauch von „Buße \" wird die „Resonanz: Abzweigung der Seelen\" aktiviert, wodurch folgende Boni erhalten werden:\n(1)Der Geheimnisträger wird in den Aktivitätsmodi „Pfad der Kirche \" und „Sondereinsatzdokument: Blutfarbe\" stärker, Herausforderungen werden einfacher.\n(2)Erhöht die erhaltene Synchro-Rate nach dem Abschluss der Herausforderungen im „Pfad der Kirche \".\n(3)Aktiviert den Aktivitätsmodus „Güte der Bürger\".\n\n<Title:Güte der Bürger>\n1. Nach der Aktivierung der Resonanz „leichte Art \" erhält man jede Stunde automatisch 60 „Wohltätigkeitsgutscheine\", maximal 25 Stunden speichern.\n2. Nach der Aktivierung der Resonanz „Sühne, Sühne \" erhält man zusätzlich jede Stunde automatisch 1800 Rosenskript.\n\n<Title:Bazar der Kirche>\n1. Der „Bazar der Kirche\" hat insgesamt drei Geschäfte, die zu folgenden Zeiten geöffnet sind:\n· „Mrs. Greys kleiner Laden \": Öffnung am 24. März um 9 Uhr.\n· „Großjohns Wunderbasar\": Öffnung am 27. März um 9 Uhr.\n· „Smith Sonderverkauf \": Öffnung am 30. März um 9 Uhr.\n2. Jeder Tausch kostet 750 „Wohltätigkeitsgutscheine\" und bringt zufällig fünf Gegenstände aus dem Geschäft.\n3. Die Gegenstandsbelohnungen jedes Geschäfts sind in „besondere Gegenstände \" und „normale Gegenstände\" unterteilt. Bei der Rücksetzung kann die verbleibende Anzahl der besonderen Gegenstandsbelohnungen auf das Maximum zurückgesetzt werden, die spezifischen Regeln sind:\n(1)Bei den ersten 2 Rücksetzungen: Wenn keine „besonderen Gegenstände \" mehr verfügbar sind, kann der Geheimnisträger wählen, zurückzusetzen. Nach der Rücksetzung werden die verbleibenden Mengen von „besonderen Gegenständen\" und „normalen Gegenständen \" auf das Maximum zurückgesetzt; man kann auch entscheiden, weiter zu tauschen. Wenn auch keine „normalen Gegenstände\" mehr vorhanden sind, muss eine Rücksetzung durchgeführt werden, um weiter tauschen zu können.\n(2)Ab der 3. Rücksetzung: Eine Rücksetzung kann nur durchgeführt werden, wenn keine „normalen Gegenstände \" mehr vorhanden sind. Die Rücksetzung setzt die verbleibende Anzahl der „normalen Gegenstände\" auf das Maximum zurück, „besondere Gegenstände \" werden nicht mehr zurückgesetzt.\n4. Nach dem 14. April um 9:00(GMT+8) werden nicht eingelöste „Wohltätigkeitsgutscheine\" im Verhältnis von 1 zu „Rosenskript \" × 40 zurückgenommen. Bitte überprüfen Sie Ihre E-Mails, Geheimnisträger.\n\n<Title:Sondereinsatzdokument>\n1. Während der Aktivitätsperiode wird „Sondereinsatzdokument: Blutfarbe\" kostenlos geöffnet.\n2. Nach dem Ende der Aktivität bleibt der Fortschritt der Ermittlung von „Sondereinsatzdokument: Blutfarbe \" erhalten. Wenn „Sondereinsatzdokument: Blutfarbe\" während der Aktivitätsperiode nicht freigeschaltet wurde, kann es nach Ende der Aktivität weiterhin mit „Realitätsanfang \" × 7 freigeschaltet werden.\n3. Unabhängig davon, ob während der Aktivitätsperiode, nach dem Abschluss von „Sondereinsatzdokument: Blutfarbe\" kann „Posse: Wunderdämmerung \" erhalten werden.\n\n<Title:Replik Kompensation>\n1. Geheimnisträger, die „Sondereinsatzdokument: Blutfarbe\" zuvor freigeschaltet haben, erhalten während dieser Replikaktivitätsperiode bei erneuter Freischaltung eine Entschädigung von „Wohltätigkeitsgutscheinen \" × 700.\n2. Geheimnisträger, die zuvor das aktivitätsbegrenzte Profilbild „Im Namen des Silbernen Schlüssels: Salvador\" erhalten haben, erhalten bei Wiedererlangung automatisch „Einladung des Unstofflichen \" × 1.\n3. Geheimnisträger, die zuvor das Resonanzmaterial „Buße\" erhalten haben, erhalten für jedes zusätzliche „Buße \" automatisch „Rosenskript\" × 5000.\n"
  },
  Activity_67726_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_67727_ActivityName = {
    Text = "Wellen des Verlangens · Rekonstruktion"
  },
  Activity_67727_ActivityPlot = {
    Text = "Träume offenbaren die Sehnsüchte des Unterbewusstseins. Wer in Träumen wandelt, wird schließlich vom Meer der Begierde umgarnt und zu einem Apostel der Lust, es sei denn..."
  },
  Activity_67727_ActivityStageEndContent = {
    Text = "Event beendet, nur Teilnahme an „Begierde Spross\" möglich"
  },
  Activity_67727_ActivityTips = {
    Text = "<Title:Event-Übersicht>\n1. Während des Events können Schutzherren die Event-Währung „Muttersaat“ über das zeitlich begrenzte Gameplay „Verwirrte Begierde“ und „Erfolgsbelohnungen“ sammeln. „Muttersaat“ kann in „Brutbegierde“ gegen Belohnungen eingetauscht werden, darunter das event-exklusive SR-Schicksrad „Glühender Abschiedskuss“, Lumenkern, Unbefleckter Kern, Weisheitsstein Splitter, Mimetische Kristall usw.\n2. Während des Events wird die Teilnahmevoraussetzung für „Brutstätten-Raserei“ auf den Abschluss von „Ermittlungseinsatz“ 2-9 Normal gelockert. Die Synchro-Rate-Anforderung für Erwecker ist nicht erforderlich, um das Event „Brutstätten-Raserei“ freizuschalten. Zudem wurde die Anzahl der benötigten „Realitätsanfang“ auf nur 1 reduziert!\n3. Das Eintreffen einer geheimnisvollen Macht scheint dir dabei zu helfen, tiefere Bande mit den Erweckern zu knüpfen. Während des Events wird die auf allen Wegen erhaltene Synchro-Rate verdoppelt!\n\n<Title:Verwirrte Begierde>\n1. „Verwirrte Begierde“ umfasst 10 Material-Stufen, die keine Erkundung erfordern, sondern nur Kämpfe, wobei jeden Tag 1 Stufe freigeschaltet wird.\n2. In diesen Material-Stufen wirst du alle Erwecker direkt erwecken und voreingestellte Relikte erhalten. Zudem erhältst du nach 6 Zügen einmalig Hilfe von Thais.\n3. Jede Herausforderung verbraucht 120 Menophin, und erfolgreiche Herausforderungen bringen Entwicklungsmaterialien und Event-Währung ein.\n4. Nach dem Abschließen einer Stufe wird die Funktion „Reproduktion“ für diese Stufe freigeschaltet. Bitte beachte: Die Verwendung der Funktion „Reproduktion“ gewährt keine Synchro-Rate.\n5. Du kannst die Unterstützung von Alumni in Anspruch nehmen, um Stufen einfacher abzuschließen.\n\n<Title:Gier-Bonus>\n1. Schutzherren, die bestimmte Erwecker oder Schicksräder besitzen (Einsatz im Kampf nicht erforderlich), können bei den Stufenbelohnungen von „Verwirrte Begierde“ (einschließlich Reproduktion) eine zusätzliche Beuteverstärkung von „Muttersaat“ erhalten. Die spezifischen Verstärkungen lauten wie folgt:\nErwecker „Thais“: Erwachen 0/1/2/3 und höher, Erhöhung um 20%/30%/40%/50%\nSSR-Schicksrad „Barmherzige Pflege“: Stapelposition 0/1/2/3 und höher, Erhöhung um 20%/30%/40%/50%\nSR-Schicksrad „Glühender Abschiedskuss“: Stapelposition 0/1/2/3 und höher, Erhöhung um 20%/30%/40%/50%\n2. Der „Gier-Bonus“ von verschiedenen Erweckern oder Schicksrädern wird kumulativ berechnet.\n3. Belohnungen für die erstmalige Herausforderung im Schwierigkeitsgrad Wahnsinn sind von dem oben genannten Bonus ausdrücklich ausgenommen.\n\n<Title:Brutbegierde>\n1. Jeder „Saat-Tausch“ verbraucht 1000 „Muttersaat“ und gewährt zufällig fünf Gegenstandsbelohnungen aus „Brutbegierde“.\n3. Die Gegenstandsbelohnungen in „Brutbegierde“ sind in „Spezielle Gegenstände“ und „Normale Gegenstände“ unterteilt. Beim Zurücksetzen kann die verbleibende Anzahl von Belohnungen für Spezielle Gegenstände auf das Limit zurückgesetzt werden, wobei folgende Regeln gelten:\n(1) Für die ersten 4 Zurücksetzungen: Wenn keine „Speziellen Gegenstände“ mehr übrig sind, kann der Schutzherr wählen, zurückzusetzen. Das Zurücksetzen setzt die verbleibende Anzahl von „Speziellen Gegenständen“ und „Normalen Gegenständen“ wieder auf das Limit zurück. Du kannst dich auch dafür entscheiden, den Tausch fortzusetzen. Wenn auch keine „Normalen Gegenstände“ mehr übrig sind, ist ein Zurücksetzen erforderlich, um den Tausch fortzusetzen.\n(2) Ab der 5. Zurücksetzung: Ein Zurücksetzen kann nur erfolgen, wenn keine „Normalen Gegenstände“ mehr übrig sind. Das Zurücksetzen setzt die verbleibende Anzahl von „Normalen Gegenständen“ auf das Limit zurück, während „Spezielle Gegenstände“ nicht mehr zurückgesetzt werden.\n\n<Title:Event-Dauer>\n1. 16. Dezember, 9:00 – 30. Dezember, 9:00 (GMT+8): Alle Inhalte der Event-Übersicht stehen zur Teilnahme zur Verfügung.\n2. 30. Dezember, 9:00 – 6. Januar, 9:00 (GMT+8): Nur „Brutbegierde“ und „Erfolgsbelohnungen“ bleiben verfügbar; alle anderen Inhalte enden und können nicht mehr gespielt werden.\n3. Nach dem 6. Januar, 9:00 (GMT+8) wird jede verbleibende, nicht eingetauschte „Muttersaat“ zu einem Umrechnungskurs von „Rosenskript*40“ pro Saat umgetauscht. Schutzherren, bitte überprüft eure Post."
  },
  Activity_67727_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_67728_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_67729_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_67731_ActivityName = {
    Text = "Brennendes Festmahl·Replik"
  },
  Activity_67731_ActivityPlot = {
    Text = "Isalaou, die Stadt im See, soll der Geburtsort von Wanda sein. \nDiesmal wirst du durch die Tür der Träume schreiten und dort die alte Türme voller Glockenzungen erreichen"
  },
  Activity_67731_ActivityStageEndContent = {
    Text = "Aktivität ist beendet, derzeit nur Teilnahme an „wandas Schatztruhe\" möglich"
  },
  Activity_67731_ActivityTips = {
    Text = "<Title:Ereignisübersicht>\n1. Während des Events können Schutzherren über das zeitlich begrenzte Gameplay „Brennendes Festmahl“ und „Erfolgsbelohnungen“ die Event-Währungen „Ur-Schienbein“, „Kreisblättriger Ammonit“ und „Spiralruine“ sammeln. Diese Währungen können in „Wandas Wunderkiste“ verwendet werden, um Gegenstände zu kaufen, darunter das eventexklusive SR-Schicksrad „Der Blick von Isarau“, Lumen-Kern, Unbefleckter Kern usw.\n2. Während des Events ist „Bewusstseinsdrift: Brennendes Festmahl“ zeitlich begrenzt kostenlos zugänglich, und das Abschließen von Event-Erfolgen gewährt den eventexklusiven Avatar „Im Namen des Silbernen Schlüssels: Wanda“!\n\n<Title:Event-Zeitraum>\n1. Vom 23. September, 9:00 Uhr bis zum 7. Oktober, 9:00 Uhr (GMT+8) steht das gesamte Event-Gameplay zur Verfügung.\n2. Vom 7. Oktober, 9:00 Uhr bis zum 14. Oktober, 9:00 Uhr (GMT+8) sind nur „Wandas Wunderkiste“ und Erfolgsbelohnungen zugänglich.\n\n<Title:Stadt im See>\n1. In „Stadt im See“ gibt es 7 Phasen, von denen jeden Tag automatisch eine freigeschaltet wird.\n2. Jede Herausforderung verbraucht 120 Menophin, und erfolgreiche Herausforderungen bringen Event-Währung ein.\n3. Nach dem Meistern einer Phase wird die Funktion „Reproduktion“ für diese Phase freigeschaltet. Hinweis: Bei der Verwendung von „Reproduktion“ wird keine Synchro-Rate verdient.\n4. Du kannst Alumni-Unterstützung und „Resonanz: Geheime Befehle“ nutzen, um Phasen einfacher abzuschließen.\n\n<Title:Kostbarkeitsbonus>\n1. Der Besitz bestimmter Erwecker oder Schicksräder (müssen nicht am Kampf teilnehmen) gewährt zusätzliche Drops von Event-Währung in den Phasen von „Stadt im See“, mit folgenden spezifischen Boni:\nErwecker „Wanda“: Erwachen-Stufe 0/1/2/3+, Boni von 20%/30%/40%/50%.\nSSR-Schicksrad „Edikt der Königin“: Stapelposition-Stufe 0/1/2/3+, Boni von 20%/30%/40%/50%.\nSR-Schicksrad „Der Blick von Isarau“: Stapelposition-Stufe 0/1/2/3+, Boni von 20%/30%/40%/50%.\n2. Der „Kostbarkeitsbonus“ verschiedener Erwecker oder Schicksräder wird bei der Berechnung gestapelt.\n3. Hinweis: Die Belohnung für den ersten Abschluss im Wahnsinnsmodus wird nicht vom Kostbarkeitsbonus beeinflusst.\n\n<Title:Resonanz: Geheime Befehle>\n1. Schutzherren können „Lust am Vergnügen“ durch das Abschließen von Event-Erfolgen erhalten.\n2. Die Verwendung von „Lust am Vergnügen“ aktiviert „Resonanz: Geheime Befehle“, wodurch Schutzherren stärker werden und zusätzliche Event-Währung in „Stadt im See“ erhalten.\n\n<Title:Bewusstseinsdrift>\n1. Während des Events kann „Brennendes Festmahl“ kostenlos freigeschaltet werden.\n2. Nach dem Event bleibt der Fortschritt in „Brennendes Festmahl“ erhalten, und nicht abgeschlossene Untersuchungsereignisse bieten weiterhin dieselben Belohnungen. Wenn „Brennendes Festmahl“ während des Events nicht freigeschaltet wurde, kann später durch den Verbrauch von 3 „Realitätsanfang“ darauf zugegriffen werden.\n3. Das Abschließen von „Brennendes Festmahl“ gewährt unabhängig vom Event-Zeitraum „Posse: Festmahl des Verfalls“.\n\n<Title:Entschädigung für Aktivität Erwecken Klone>\n1. Schutzherren, die „Bewusstseinsdrift: Brennendes Festmahl“ zuvor bereits freigeschaltet hatten, erhalten bei erneutem Freischalten während dieser Aktivität Erwecken Klone 300 „Ur-Schienbein“ als Entschädigung.\n2. Für den zuvor erhaltenen eventexklusiven Avatar „Im Namen des Silbernen Schlüssels: Wanda“ werden Duplikate in 2000 „Ur-Schienbein“ umgewandelt.\n3. Für das zuvor erhaltene Resonanz-Aktivierungsmaterial „Lust am Vergnügen“ wird jeder Überschuss in 5000 „Rosenskript“ umgewandelt.\n"
  },
  Activity_67731_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_67732_ActivityName = {
    Text = "Handbuch des Meisterdetektivs·Replik"
  },
  Activity_67732_ActivityPlot = {
    Text = "Ein unscheinbares Handbuch.\nEs enthält die Erkenntnisse eines Detektivs aus jahrelanger Arbeit.\nHoffentlich inspiriert es junge Menschen, die Detektive werden wollen"
  },
  Activity_67732_ActivityStageEndContent = {
    Text = "Aktivität ist beendet, derzeit nur Teilnahme am „Glücksklub\" möglich"
  },
  Activity_67732_ActivityTips = {
    Text = "<Title:Einführung der Aktivität>\n1. Während der Veranstaltung können die Schutzherren durch die zeitlich begrenzten Spielmodi „Mondnachtlegende \" und „Erreichungsbelohnung\" die Aktivitätswährung „Entscheidender Chip \" sammeln. „Entscheidender Chip\" kann im „Glücksklub \" gegen großzügige Belohnungen eingetauscht werden, einschließlich des limitierten SR-Schicksalsrades „Schicksalsroulette\", „Unbefleckter Kern \", „Lumenkern\", „Weisheitsstein Splitter \", „Mimetische Kristall\" und mehr.\n2. Während der Veranstaltung können durch Abschluss der Aufgaben in „Erreichungsbelohnung \" das limitierte Avatar „Im Namen des Silbernen Schlüssels: Leik\", das limitierte SR-Schicksalsrad „Schicksalsroulette \", Silberkern und eine große Menge an Aktivitätswährung „Entscheidender Chip\" erhalten werden.\n3. Während der Veranstaltung wird „Sondereinsatzdokument: Jagdglück!\" kostenlos geöffnet.\n\n<Title:Aktivitätszeit>\n1. Vom 12. August 9:00 bis 26. August 9:00(GMT+8) können alle Aktivitäten teilnehmen.\n2. Vom 26. August 9:00 bis 2. September 9:00(GMT+8) bleiben nur „Glücksklub\" und „Erreichungsbelohnung \" erhalten, alle anderen Inhalte sind beendet und nicht mehr teilnehmbar.\n\n<Title:Mondnachtlegende>\n1. „Mondnachtlegende\" umfasst 9 Levels, jeden Tag wird automatisch 1 Level geöffnet.\n2. Jede Herausforderung verbraucht „Menophin \" × 120. Bei der Herausforderung verschiedener Levels erhält man neben unterschiedlichen Materialdrops auch die Aktivitätswährung „Entscheidender Chip\".\n3. Die Levels dieser Veranstaltung sind direkte Kampfmateriallevels, die nach dem Abschluss reproduziert werden können! Jeder „Reproduktion \" verbraucht „Menophin\" × 120.\n4. Bitte beachten: Bei der Nutzung der „Reproduktions \"-Funktion kann die Synchronisationsrate nicht erhalten werden.\n\n<Title:Chip-Bonus>\n1. Schutzherren, die bestimmte Erwecker oder Schicksalsräder besitzen(nicht erforderlich, um aufgestellt zu sein), können zusätzliche Drop-Boni für „Entscheidender Chip\" in den Belohnungen der „Mondnachtlegende \" Levels erhalten(einschließlich Reproduktion). Die spezifischen Boni sind wie folgt:\n· Erwecker „Leik\": Erwachen 0/1/2/3 und mehr, Bonus 20%/30%/40%/50%\n· SSR-Schicksalsrad „Stunde des Glücks \": Stapelposition 0/1/2/3 und mehr, Bonus 20%/30%/40%/50%\n· SR-Schicksalsrad „Schicksalsroulette\": Stapelposition 0/1/2/3 und mehr, Bonus 20%/30%/40%/50%\n2. Die „Chip-Boni \" verschiedener Erwecker oder Schicksalsräder werden kumulativ berechnet.\n3. Besonders, die ersten Abschlussbelohnungen im Wahnsinnsmodus werden nicht von den „Chip-Boni\" beeinflusst.\n\n<Title:Glücksklub>\n1. Der „Glücksklub \" ist nur vom 12. August 9:00 bis 2. September 9:00(GMT+8) geöffnet.\n2. Nach dem 2. September 9:00(GMT+8) werden nicht eingelöste „Entscheidender Chip\" zum Verhältnis von 40 „Rosenskript \" pro Einlösung zurückgenommen. Bitte die Schutzherren, die E-Mails zu überprüfen.\n\n<Title:Sondereinsatzdokument>\n1. In „Sondereinsatzdokument: Jagdglück!\" werden die Schutzherren mit einer speziellen Formation, die die Handlungsvorlage „Leik \" enthält, herausgefordert.\n2. Der Abschluss von „Sondereinsatzdokument: Jagdglück!\" gewährt den neuen Schlüsselbefehl „Schlüsselbefehl: Der Aufschrei einer Waffe \"."
  },
  Activity_67732_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_67733_ActivityName = {
    Text = "Opfer des Abgrunds·Wiederholung"
  },
  Activity_67733_ActivityPlot = {
    Text = "Im Spiegelbild der Tiefsee zerfällt der Traum des Königs, das Reich der Götter ist verfallen.\nSie kommt aus alten Träumen, tritt in die Ruinen der Zukunft.\nSie fragt den Abgrund, der Abgrund schweigt.\nSie opfert dem Abgrund, und nur sie selbst antwortet"
  },
  Activity_67733_ActivityStageEndContent = {
    Text = "Event beendet, nur Teilnahme an „Antwort der Tiefe\" möglich"
  },
  Activity_67733_ActivityTips = {
    Text = "<Title:Ereignisübersicht>\n1. Während des Events können Schutzherren über das zeitlich begrenzte Gameplay „Göttliches Reich erscheint“, „Das Dekret des Königs“ und „Erfolgsbelohnungen“ Event-Währung sammeln. Die Event-Währung kann in „Antwort des Abgrunds“ für Opferrituale verwendet werden, um Gegenstandsbelohnungen zu erhalten, darunter das zeitlich begrenzte SR-Schicksrad „Der Ruf der Tiefe See“, Philosophenstein, Unbefleckter Kern, Kern der Leere und mehr.\n2. Während des Events steht „Abweichende Traumwelt: Verfluchung“ kostenlos zur Verfügung. Durch das Abschließen von Event-Erfolgen erhältst du außerdem den zeitlich begrenzten Avatar „Im Namen des Silbernen Schlüssels: Miryam“!\n\n<Title:Event-Dauer>\n1. 28. Juli, 9:00 Uhr – 18. August, 9:00 Uhr (GMT+8), alle Event-Inhalte sind zugänglich.\n2. 18. August, 9:00 Uhr – 25. August, 9:00 Uhr (GMT+8), nur „Antwort des Abgrunds“ und „Erfolgsbelohnungen“ bleiben verfügbar; andere Inhalte sind beendet und nicht mehr zugänglich.\n\n<Title:Göttliches Reich erscheint>\n1. „Göttliches Reich erscheint“ umfasst 5 Stufen, wobei alle 2 Tage automatisch 1 Stufe geöffnet wird.\n2. Jede Herausforderung verbraucht 120 Menophin, und erfolgreiche Herausforderungen belohnen mit Event-Währung.\n3. Nach dem Meistern einer Stufe wird die „Reproduktion“-Funktion für diese Stufe freigeschaltet. Bitte beachte: Bei Verwendung der „Reproduktion“-Funktion wird keine Synchro-Rate gewährt.\n4. Du kannst Alumni-Unterstützung und „Resonanz: Abyssal Offering“ nutzen, um Stufen einfacher abzuschließen.\n\n<Title:Opfersegen>\n1. Schutzherren mit bestimmten Erweckern oder Schicksrädern (müssen nicht im Team aufgestellt sein) erhalten zusätzliche Drop-Boni für „Tränen des Priesters“, „Sanguis der Priester“ und „Sieder's Mark“ bei den Aufgabenbelohnungen von „Göttliches Reich erscheint“ (einschließlich Reproduktion), mit folgenden Boni:\nErwecker „Miryam“: Erwachen 0/1/2/3 und höher, Bonus von 20%/30%/40%/50%\nSSR-Schicksrad „Frommes Macht“: Stapelposition 0/1/2/3 und höher, Bonus von 20%/30%/40%/50%\nSR-Schicksrad „Der Ruf der Tiefe See“: Stapelposition 0/1/2/3 und höher, Bonus von 20%/30%/40%/50%\n2. Der „Opfersegen“ verschiedener Erwecker oder Schicksräder wird kumulativ berechnet.\n3. Hinweis: Die Belohnung für den erstmaligen Abschluss im Wahnsinnsmodus ist vom „Opfersegen“ nicht betroffen.\n\n<Title:Resonanz: Abyssal Offering>\n1. Schutzherren können „Herz der Frömmigkeit“ durch das Abschließen von Event-Erfolgen erhalten.\n2. Das Verbrauchen von „Herz der Frömmigkeit“ aktiviert „Resonanz: Abyssal Offering“ und gewährt folgende Boni:\n(1) Macht Schutzherren im Event-Gameplay „Göttliches Reich erscheint“ stärker und erleichtert Herausforderungen.\n(2) Erhöht die nach Abschluss von Herausforderungen in „Göttliches Reich erscheint“ erhaltene Event-Währung.\n(3) Aktiviert das Event-Gameplay „Das Dekret des Königs“.\n\n<Title:Das Dekret des Königs>\nNach dem Aktivieren der Resonanz „Opferprobe“ erhältst du automatisch 60 „Tränen des Priesters“ pro Stunde, bis zu einem Maximum von 25 Stunden.\n\n<Title:Antwort des Abgrunds>\n1. „Antwort des Abgrunds“ verfügt über drei Altäre mit folgenden Öffnungszeiten:\n„Altar der Tränen“: 28. Juli, 9:00 Uhr ～ 25. August, 9:00 Uhr.\n„Altar des Blutes“: 30. Juli, 9:00 Uhr ～ 25. August, 9:00 Uhr.\n„Altar der Seelen“: 1. August, 9:00 Uhr ～ 25. August, 9:00 Uhr.\n2. Jedes Opferritual verbraucht 1000 „Tränen des Priesters“/„Sanguis der Priester“/„Sieder's Mark“ und vergibt zufällig fünf Gegenstandsbelohnungen vom Altar.\n3. Die Gegenstandsbelohnungen jedes Altars sind in „Spezielle Gegenstände“ und „Normale Gegenstände“ unterteilt. Beim Zurücksetzen kannst du die verbleibende Menge bestimmter Gegenstandsbelohnungen auf das Maximum zurücksetzen. Hierfür gelten folgende Regeln:\n(1) Für die ersten 2 Zurücksetzungen: Wenn für „Spezielle Gegenstände“ keine Menge mehr übrig ist, können Schutzherren wählen, zurückzusetzen, wodurch die verbleibenden Mengen an „Spezielle Gegenstände“ und „Normale Gegenstände“ auf das Maximum zurückgesetzt werden; sie können auch weiter Opfer darbringen. Wenn auch für „Normale Gegenstände“ keine Menge mehr übrig ist, ist ein Zurücksetzen erforderlich, um weiter Opfer darzubringen.\n(2) Ab dem 3. Zurücksetzen: Ein Zurücksetzen kann nur durchgeführt werden, wenn für „Normale Gegenstände“ keine Menge mehr übrig ist, wodurch die verbleibende Menge an „Normale Gegenstände“ auf das Maximum zurückgesetzt wird, und „Spezielle Gegenstände“ werden nicht mehr zurückgesetzt.\n\n<Title:Abweichende Traumwelt>\n1. Während des Events steht „Abweichende Traumwelt: Verfluchung“ kostenlos zur Verfügung.\n2. Nach Ende des Events bleibt der Untersuchungsfortschritt für „Abweichende Traumwelt: Verfluchung“ erhalten. Falls „Abweichende Traumwelt: Verfluchung“ während des Events nicht freigeschaltet wurde, kann es nach dem Event durch den Verbrauch von 7 „Realitätsanfang“ freigeschaltet werden.\n3. Unabhängig davon, ob während des Events oder nicht, gewährt das Meistern von „Abweichende Traumwelt: Verfluchung“ „Posse: Festival der Gezeiten“.\n\n<Title:Wiederholungskompensation>\n1. Schutzherren, die zuvor „Abweichende Traumwelt: Verfluchung“ freigeschaltet haben, erhalten beim erneuten Freischalten während dieses Wiederholungs-Events eine Entschädigung von 700 „Tränen des Priesters“.\n2. Schutzherren, die den zeitlich begrenzten Avatar „Im Namen des Silbernen Schlüssels: Miryam“ bereits besitzen, erhalten bei erneutem Erhalt automatisch 1 „Einladung des Unstofflichen“.\n3. Bei Schutzherren, die das Resonanz-Aktivierungsmaterial „Herz der Frömmigkeit“ bereits besitzen, wird jedes zusätzliche „Herz der Frömmigkeit“ automatisch in 5000 „Rosenskript“ umgewandelt.\n"
  },
  Activity_67733_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_67734_ActivityName = {
    Text = "Formlose Symphonie·Replikation"
  },
  Activity_67734_ActivityPlot = {
    Text = "Symphonie ist die Kunst des Webens, die Bahnen der verschiedenen Instrumente verflechten sich zu einem komplexen Muster.\nIn seinem Netz hat jede Note ihre Aufgabe.\nHöre zu, eine großartige Symphonie beginnt jetzt"
  },
  Activity_67734_ActivityStageEndContent = {
    Text = "Event beendet, nur Teilnahme an „Schlafpalast\" möglich"
  },
  Activity_67734_ActivityTips = {
    Text = "<Title:Aktivitätsübersicht>\n1. Während der Aktivitätszeit können die Schützer durch die zeitlich begrenzten Spielmodi „Donnergrollen \" und „Erreichungsbelohnung\" die Aktivitätswährung „Hohe Ouvertüre \" sammeln. „Hohe Ouvertüre\" kann im „Schlafenden Palast \" gegen großzügige Belohnungen eingelöst werden, einschließlich des aktivitäts-exklusiven SR Schicksrads „Vorstellung, die nie aufhört\", „Unbefleckter Kern \", „Lumenkern\", „Weisheitsstein Splitter \", „Mimetische Kristall\" usw. \n2. Während der Aktivitätszeit können durch das Erfüllen der Aufgaben der „Erreichungsbelohnung \" das aktivitäts-exklusive Profilbild „Im Namen des Silbernen Schlüssels: Hameln\", das aktivitäts-exklusive SR Schicksrad „Vorstellung, die nie aufhört \", Silberkern und eine große Menge an Aktivitätswährung „Hohe Ouvertüre\" erhalten werden. \n\n<Title:Aktivitätszeit>\n1. 9. September 9:00 - 23. September 9:00(GMT+8), alle Aktivitätsinhalte sind verfügbar. \n2. 23. September 9:00 - 30. September 9:00(GMT+8), nur „Schlafender Palast \" und „Erreichungsbelohnung\" bleiben erhalten, andere Inhalte sind beendet und können nicht mehr teilgenommen werden. \n\n<Title:Donnergrollen>\n1. „Donnergrollen \" umfasst 9 Level, jeden Tag wird automatisch 1 Level geöffnet. \n2. Jede Herausforderung verbraucht „Menophin\" × 120. Bei der Herausforderung verschiedener Levels erhält man neben unterschiedlichen Material-Drops auch die Aktivitätswährung „Hohe Ouvertüre \". \n3. Die Levels dieser Aktivität sind direkte Kampf-Materiallevels, die nach dem Abschluss reproduziert werden können! Jede „Reproduktion\" verbraucht „Menophin \" × 120. \n4. Bitte beachten: Bei der Nutzung der „Reproduktions\"-Funktion kann die Synchro-Rate nicht erzielt werden. \n\n<Title:Kapitelbonus>\n1. Schützer, die bestimmte Erwecker oder Schicksräder besitzen(nicht erforderlich, um aufgestellt zu werden), können einen zusätzlichen Drop-Bonus auf „Hohe Ouvertüre \" in den Belohnungen der „Donnergrollen\"-Levelquests erhalten(einschließlich Reproduktion), die spezifischen Boni sind wie folgt: \n· Erwecker „Hameln \": Erwachen 0/1/2/3 und mehr, Bonus 20%/30%/40%/50% \n· SSR Schicksrad „Ewiges Requiem\": Stapelposition 0/1/2/3 und mehr, Bonus 20%/30%/40%/50% \n· SR Schicksrad „Vorstellung, die nie aufhört \": Stapelposition 0/1/2/3 und mehr, Bonus 20%/30%/40%/50% \n2. Die „Kapitelboni\" verschiedener Erwecker oder Schicksräder werden additiv berechnet. \n3. Besonders, die Erstdurchlauf-Belohnungen für den Wahnsinnsmodus werden nicht von den „Kapitelboni \" beeinflusst. \n\n<Title:Schlafender Palast>\n1. Der „Schlafende Palast\" ist nur vom 9. September 9:00 bis 30. September 9:00(GMT+8) geöffnet. \n2. Nach dem 30. September 9:00(GMT+8) werden nicht eingelöste „Hohe Ouvertüre \" entsprechend dem Verhältnis von jeweils „Rosenskript\" × 40 zurückgenommen. Bitte beachten Sie, Schützer, und überprüfen Sie Ihre E-Mails."
  },
  Activity_67734_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_67735_ActivityName = {
    Text = "Wellen des Verlangens · Rekonstruktion"
  },
  Activity_67735_ActivityPlot = {
    Text = "Träume offenbaren die Sehnsüchte des Unterbewusstseins. Wer in Träumen wandelt, wird schließlich vom Meer der Begierde umgarnt und zu einem Apostel der Lust, es sei denn..."
  },
  Activity_67735_ActivityStageEndContent = {
    Text = "Event beendet, nur Teilnahme an „Begierde Spross\" möglich"
  },
  Activity_67735_ActivityTips = {
    Text = "<Title:Event-Übersicht>\n1. Während des Events können Schutzherren über das zeitlich begrenzte Gameplay „Verwirrte Begierde“ und die „Erfolgsbelohnungen“ die Event-Währung „Fruchtbarkeitskern“ sammeln. „Fruchtbarkeitskern“ kann in „Begierde-Sünde“ gegen Belohnungen eingetauscht werden, darunter das event-exklusive SR-Schicksrad „Glühender Abschiedskuss“, Lumenkern, Unbefleckter Kern, Weisheitsstein-Splitter, Mimetischer Kristall und mehr.\n2. Während des Events werden die Teilnahmebedingungen für „Reproduktionsrausch“ auf das Meistern von Haupthandlung: 1-2: Normal gelockert, und die Erwecker-Synchro-Rate ist nicht erforderlich, um das Event „Reproduktionsrausch“ freizuschalten. Zudem wird die erforderliche Anzahl an „Realitätsanfang“ auf 1 reduziert!\n3. Eine mysteriöse Macht scheint dir dabei zu helfen, eine tiefere Verbindung zu den Erweckern aufzubauen, wodurch die auf jegliche Weise erhaltene Synchro-Rate während des Events verdoppelt wird!\n\n<Title:Verwirrte Begierde>\n1. „Verwirrte Begierde“ besteht aus 10 Material-Stufen, die keine Erkundung erfordern und direkte Kämpfe bieten, wobei jeden Tag eine Stufe freigeschaltet wird.\n2. In diesen Material-Stufen werden alle Erwecker gestärkt und mit voreingestellten Relikten ausgerüstet. Außerdem erhältst du nach 6 Runden einmalig Unterstützung von Thais.\n3. Jede Herausforderung verbraucht 120 Menophin, und erfolgreiche Herausforderungen bringen Materialien und Event-Währung ein.\n4. Nach dem Meistern einer Stufe wird die Funktion „Reproduktion“ für diese Stufe freigeschaltet. Bitte beachte: Die Nutzung der Funktion „Reproduktion“ gewährt keine Synchro-Rate.\n5. Du kannst Unterstützung nutzen, um Stufen einfacher zu meistern.\n\n<Title:Gier-Bonus>\n1. Schutzherren mit bestimmten Erweckern oder Schicksrädern (müssen nicht eingesetzt werden) erhalten bei den Belohnungen für Stufenaufgaben in „Verwirrte Begierde“ (einschließlich Reproduktion) zusätzliche Drop-Boni für „Fruchtbarkeitskern“. Die genauen Boni lauten wie folgt:\nErwecker „Thais“: Erwachen 0/1/2/3 und höher, Bonus 20%/30%/40%/50%\nSSR-Schicksrad „Barmherzige Pflege“: Stapelposition 0/1/2/3 und höher, Bonus 20%/30%/40%/50%\nSR-Schicksrad „Glühender Abschiedskuss“: Stapelposition 0/1/2/3 und höher, Bonus 20%/30%/40%/50%\n2. Der „Gier-Bonus“ verschiedener Erwecker oder Schicksräder wird additiv berechnet.\n3. Beachte bitte: Die Belohnungen für das erstmalige Abschließen der Herausforderung im Wahnsinnsmodus sind von den oben genannten Boni nicht betroffen.\n\n<Title:Begierde-Sünde>\n1. Jeder „Austausch von Samenkernen“ verbraucht 750 „Fruchtbarkeitskern“ und gewährt zufällig fünf Gegenstandsbelohnungen aus „Begierde-Sünde“.\n3. Die Gegenstandsbelohnungen aus „Begierde-Sünde“ sind in „Spezielle Gegenstände“ und „Normale Gegenstände“ unterteilt. Beim Zurücksetzen kann die verbleibende Menge an speziellen Gegenstandsbelohnungen auf das Limit zurückgesetzt werden. Die genauen Regeln lauten wie folgt:\n(1) Bei den ersten 4 Zurücksetzungen: Wenn keine „Speziellen Gegenstände“ mehr übrig sind, können Schutzherren das Zurücksetzen wählen, wodurch die verbleibenden Mengen von „Speziellen Gegenständen“ und „Normalen Gegenständen“ auf das Limit zurückgesetzt werden. Sie können sich auch dafür entscheiden, den Austausch fortzusetzen; wenn keine „Normalen Gegenstände“ mehr übrig sind, muss ein Zurücksetzen durchgeführt werden, um mit dem Austausch fortzufahren.\n(2) Ab der 5. Zurücksetzung: Ein Zurücksetzen kann nur durchgeführt werden, wenn keine „Normalen Gegenstände“ mehr übrig sind, wodurch die verbleibenden Mengen an „Normalen Gegenständen“ auf das Limit zurückgesetzt werden; „Spezielle Gegenstände“ werden nicht zurückgesetzt.\n\n<Title:Event-Dauer>\n1. 15. Dezember, 9:00 Uhr – 29. Dezember, 9:00 Uhr (GMT+8): An allen Inhalten der Event-Übersicht kann teilgenommen werden.\n2. 29. Dezember, 9:00 Uhr – 5. Januar, 9:00 Uhr (GMT+8): Nur „Begierde-Sünde“ und die „Erfolgsbelohnungen“ bleiben verfügbar, an anderen Inhalten kann nicht mehr teilgenommen werden.\n3. Nach dem 5. Januar, 9:00 Uhr (GMT+8) werden nicht eingetauschte „Fruchtbarkeitskerne“ zu einem Kurs von „Rosenskript *40“ pro Umtausch wiederverwertet; bitte überprüfe deine Post auf Benachrichtigungen."
  },
  Activity_67735_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_67736_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_67737_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_67738_ActivityName = {
    Text = "Affinitätsverdopplungsaktivität"
  },
  Activity_67739_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_67741_ActivityName = {
    Text = "Die Magie der Geschichten · Replikation"
  },
  Activity_67741_ActivityPlot = {
    Text = "Die Aufgaben, die Puppe zuweist, sind nie einfach.\nAuch wenn sie die Leute mehrmals daran erinnerte, „Spaß zu haben“, wie kann ein Hüter nicht nervös sein, wenn er zum ersten Mal mit einer Gruppe von Erweckern aufbricht?\nAber denk daran, „Spaß zu haben“"
  },
  Activity_67741_ActivityStageEndContent = {
    Text = "Das Event ist beendet. Derzeit ist nur der „Magie-Skript-Laden\" verfügbar."
  },
  Activity_67741_ActivityTips = {
    Text = "<Title:Aktivitätsübersicht>\n1. Die Replik des Spielmodus „Die Magie der Geschichte \" ist zeitlich begrenzt geöffnet. Hüter können durch den „Magischen Skriptladen\" und „Erreichungsbelohnung \" erneut das eventexklusive Schicksrad „35mm Magie\" und das eventexklusive Profilbild „Im Namen des Silbernen Schlüssels: Lily \" erhalten!\n2. Während der Aktivität wird das „Sondereinsatzdokument: Die Magie der Geschichte\" zeitlich begrenzt kostenlos freigeschaltet.\n\n<Title:Drehbuchverwirrung>\n1. Die „Drehbuchverwirrung \" umfasst 9 Materiallevel, täglich wird automatisch 1 freigeschaltet.\n2. Jede Herausforderung verbraucht „Menophin\" × 120, und bei erfolgreichem Abschluss erhält man eventwährung.\n3. Nach dem Abschluss eines Levels wird die Funktion „Reproduktion \" für dieses Level freigeschaltet. Bitte beachten: Bei der Nutzung der „Reproduktion\" kann die Synchro-Rate nicht erlangt werden.\n4. Man kann Alumni-Hilfe und „Resonanz: Regisseurcode \" verwenden, um das Level einfacher abzuschließen.\n\n<Title:Einblick-Bonus>\n1. Hüter, die über bestimmte Erwecker oder Schicksräder(nicht im Einsatz erforderlich) verfügen, können die „Verwehter Inspiration\" in den Belohnungen der „Drehbuchverwirrung \"-Levelaufgaben zusätzlich erhalten(einschließlich Reproduktion). Die spezifischen Boni sind wie folgt:\n· Erwecker „Lily\": Erwachen 0/1/2/3 und mehr, Bonus 20%/30%/40%/50%\n· SSR Schicksrad „Gnade durch Schmerz \": Stapelposition 0/1/2/3 und mehr, Bonus 20%/30%/40%/50%\n· SR Schicksrad „35mm Magie\": Stapelposition 0/1/2/3 und mehr, Bonus 20%/30%/40%/50%\n2. Die „Einblick-Boni \" verschiedener Erwecker oder Schicksräder werden kumulativ berechnet.\n3. Besonders, die ersten Durchlaufbelohnungen im Wahnsinnsmodus werden von den oben genannten Boni nicht beeinflusst.\n\n<Title:Resonanz: Regisseurcode>\n1. Hüter können durch das Erfüllen von Aktivitätsleistungen „Herz der Darbietung\" erhalten.\n2. Durch den Verbrauch von „Herz der Darbietung \" wird „Resonanz: Regisseurcode\" aktiviert, was den Hütern in den Aktivitätsmodi „Drehbuchverwirrung \" und „Sondereinsatzdokument: Die Magie der Geschichte\" mehr Stärke verleiht.\n\n<Title:Replik-Komensation>\n1. Hüter, die zuvor „Sondereinsatzdokument: Die Magie der Geschichte \" freigeschaltet haben, erhalten während dieser Replik-Aktivität bei erneuter Freischaltung eine Kompensation von „Verwehter Inspiration\" × 700.\nHüter, die zuvor das eventexklusive Profilbild „Im Namen des Silbernen Schlüssels: Lily \" erhalten haben, erhalten bei wiederholtem Erhalt automatisch „Verwehter Inspiration\" × 2000.\nHüter, die zuvor das Resonanzmaterial „Herz der Darbietung \" erhalten haben, erhalten für jedes zusätzliche „Herz der Darbietung\" automatisch „Rosenskript \" × 5000.\n\n<Title:Aktivitätszeit>\n1. 13. Januar 9:00 - 27. Januar 9:00(GMT+8), alle Inhalte in der Aktivitätsübersicht können teilnehmen.\n2. 27. Januar 9:00 - 3. Februar 9:00(GMT+8), nur „Magischer Skriptladen\" und „Erreichungsbelohnung \" bleiben erhalten, alle anderen Inhalte sind beendet und können nicht mehr teilnehmen.\n3. Nach dem 3. Februar 9:00(GMT+8) werden verbleibende nicht eingelöste „Verwehter Inspiration\" im Verhältnis von jeweils „Rosenskript \" × 40 zurückgenommen. Hüter sollten die E-Mails beachten."
  },
  Activity_67741_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_67742_ActivityName = {
    Text = "Mit der Roseninschrift·Klone"
  },
  Activity_67742_ActivityPlot = {
    Text = "Prächtige Gold-Diamanten, schillernde Perlen...\nUnzählige extravagante Verzierungen gaben ihr die Illusion, eine Kaiserin zu sein.\nNun ist sie entschlossen, diese Illusion für immer zu bewahren."
  },
  Activity_67742_ActivityStageEndContent = {
    Text = "Das Event ist beendet. Derzeit ist nur die „Goldene Rote Feier\" verfügbar."
  },
  Activity_67742_ActivityTips = {
    Text = "<Title:Aktivitätsvorstellung>\n1. Während der Aktivität können Geheimnisträger durch die zeitlich begrenzten Spiele „Rosen-Erinnerungen \" und „Erreichungsbelohnung\" die Eventwährung „Federfächer der Beschwörung \" sammeln. Die „Federfächer der Beschwörung\" können im „Goldroten Fest \" gegen großartige Belohnungen, einschließlich des eventexklusiven SR Schicksrades „Millionen liebevolle Blicke\", „Unbefleckter Kern \", „Lumenkern\", „Weisheitsstein Splitter \", und „Mimikry Kristall\" eingetauscht werden. \n2. Während der Aktivität können durch das Abschließen der Aufgaben der „Erreichungsbelohnung \" das eventexklusive Avatar „Im Namen des Silbernen Schlüssels: Sorel\". das eventexklusive SR Schicksrad „Millionen liebevolle Blicke \", Silberkern und eine große Menge der Eventwährung „Federfächer der Beschwörung\" erhalten werden. \n3. Während der Aktivität wird „Sondereinsatzdokument: Rosenhymne \" kostenlos verfügbar sein. \n\n<Title: Rosen-Erinnerungen>\n1. „Rosen-Erinnerungen\" umfasst 9 Level, die täglich automatisch 1 Level freigeben. \n2. Jede Herausforderung verbraucht „Menophin \"× 120. Bei Herausforderungen verschiedener Level gibt es neben unterschiedlichen Materialdrops auch die Eventwährung „Federfächer der Beschwörung\". \n3. Nach dem Abschluss eines Levels wird die Funktion „Reproduktion \" für dieses Level freigeschaltet. Bitte beachten Sie: Bei der Nutzung der Funktion „Reproduktion\" kann die Synchronisationsrate nicht erhalten werden. \n4. Sie können die Unterstützung des Alumni-Vereins nutzen, um die Level einfacher abzuschließen. \n\n<Title: Fächerbonus>\n1. Geheimnisträger, die einen bestimmten Erwecker oder Schicksrad besitzen(keine Aufstellung erforderlich), können den Belohnungsbonus für „Federfächer der Beschwörung \" in den Aufgaben von „Rosen-Erinnerungen\" erhalten(einschließlich Reproduktion), die genauen Boni sind wie folgt: \n· Erwecker „Sorel \": Erwachen 0/1/2/3 und mehr, Bonus 20%/30%/40%/50%\n· SSR Schicksrad „Im Namen der Rose\": Stapelposition 0/1/2/3 und mehr, Bonus 20%/30%/40%/50%\n· SR Schicksrad „Millionen liebevolle Blicke \": Stapelposition 0/1/2/3 und mehr, Bonus 20%/30%/40%/50%\n2. Die „Fächerboni\" verschiedener Erwecker oder Schicksräder werden additiv berechnet. \n3. Besonders die Erstbelohnung für den Wahnsinnsmodus wird nicht von den oben genannten Boni beeinflusst. \n\n<Title:Replikationskompensation>\n1. Während der Aktivität erhalten Geheimnisträger, die zuvor bereits „Sondereinsatzdokument: Rosenhymne \" freigeschaltet haben, bei der erneuten Freischaltung die Entschädigung von „Federfächer der Beschwörung\" ×700. \nDie Geheimnisträger, die bereits das eventexklusive Avatar „Im Namen des Silbernen Schlüssels: Sorel \" erhalten haben, werden bei einer Wiedererlangung automatisch in „Federfächer der Beschwörung\" ×2000 umgewandelt. \n\n<Title:Aktivitätszeit>\n1. 27. Januar 9:00 - 10. Februar 9:00(GMT+8), alle Aktivitäten sind verfügbar. \n2. 10. Februar 9:00 - 17. Februar 9:00(GMT+8), nur „Goldrotes Fest \" und „Erreichungsbelohnung\" bleiben erhalten, andere Inhalte sind beendet und nicht mehr verfügbar. \n3. Nach dem 17. Februar 9:00(GMT+8) werden die verbleibenden nicht eingelösten „Federfächer der Beschwörung \" im Verhältnis von 1:40 gegen „Rosenskript\" eingetauscht. Bitte überprüfen Sie Ihre E-Mails."
  },
  Activity_67742_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_67743_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_67744_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_67744_ActivityPlot = {
    Text = "Meine Damen und Herren,\nDie sanfte Nacht hat begonnen, also bereitet eure feinen Getränke vor.\nDies ist eine lange Geschichte; lasst sie uns langsam erzählen..."
  },
  Activity_67745_ActivityName = {
    Text = "Wenn der Schneeberg schmilzt·Replik"
  },
  Activity_67745_ActivityPlot = {
    Text = "Das Eis und der Schnee in Elworth schmelzen nie, ähnlich wie ihr Hass.  \nWenn die Hände der Zukunft und der Vergangenheit sich überlappen, wird der Krieger das Schwert erheben und gegen das Schicksal einen Rachefeldzug starten.  \nWenn sie den schwarzen Wellen entgegengeht, bist du ihr Banner"
  },
  Activity_67745_ActivityStageEndContent = {
    Text = "Event beendet, nur Teilnahme an „Bergschlund\" möglich"
  },
  Activity_67745_ActivityTips = {
    Text = "<Title:Aktivitätsübersicht>\n1. Während der Aktivität können die Geheimnisträger durch die zeitlich begrenzten Spielmodi „Wildes Streben„ und „Erreichungsbelohnung„ drei Arten von „Knospen„ sammeln. Diese „Knospen„ können im „Riesenmaul des Berges„ zum Austausch verwendet werden, um Belohnungsgegenstände zu erhalten, darunter das aktivitätsbegrenzte SR Schicksrad „Bis der Schneeberg schmilzt„, „Unbefleckter Kern„, „Lumenkern„, „Weisheitsstein Splitter„, „Mimetische Kristall„ usw. \n2. Während der Aktivität wird „Sondereinsatzdokument: Aelwys' Rückkehrer„ kostenlos geöffnet. \n\n<Title:Aktivitätszeit>\n1. 13. Juli 9:00 - 10. August 9:00 (GMT+8), alle Aktivitäten sind verfügbar. \n2. 10. August 9:00 - 17. August 9:00 (GMT+8), nur „Riesenmaul des Berges„ und „Erreichungsbelohnung„ bleiben erhalten, andere Inhalte sind beendet und nicht mehr verfügbar. \n\n<Title: Wildes Streben>\n1. „Wildes Streben„ umfasst 5 Level, die alle 2 Tage automatisch geöffnet werden. \n2. Jede Herausforderung verbraucht „Menophin„ × 120; bei erfolgreicher Herausforderung erhält man die Aktivitätswährung „Eisige Blütenknospe„, „Silberfrostknospe„ und „Sonnenblumenknospe„. \n3. Nach Abschluss des Levels wird die „Reproduktions„-Funktion für dieses Level freigeschaltet. Bitte beachten: Bei Verwendung der „Reproduktions„-Funktion kann die Synchro-Rate nicht erlangt werden. \n4. Man kann die Alumni-Vereinigung zur Unterstützung und „Resonanz: Verschlingen der Berge„ nutzen, um die Level einfacher abzuschließen. \n5. Bitte beachten: Die Herausforderungen in der Wahnsinns-Schwierigkeit verbrauchen kein Menophin, können nicht reproduziert werden, und nach dem ersten Versuch gibt es keine weiteren Belohnungen in Form von Aktivitätswährung. \n\n<Title: Knospenbonus>\n1. Geheimnisträger, die bestimmte Erwecker oder Schicksräder besitzen (keine Aufstellung erforderlich), können zusätzliche Fallboni für die „Eisige Blütenknospe„, „Silberfrostknospe„ und „Sonnenblumenknospe„ in den „Wildes Streben„-Level-Aufgaben erhalten (einschließlich Reproduktion). Die spezifischen Boni sind wie folgt:\n· Erwecker „Blutkette: Helot„: Erwachen 0/1/2/3 und höher, Bonus 20%/30%/40%/50%\n· SSR Schicksrad „Ertrinken in Blutrot„: Stapelposition 0/1/2/3 und höher, Bonus 20%/30%/40%/50%\n· SR Schicksrad „Bis der Schneeberg schmilzt„: Stapelposition 0/1/2/3 und höher, Bonus 20%/30%/40%/50%\n2. Die „Knospenboni„ unterschiedlicher Erwecker oder Schicksräder werden additiv berechnet. \n3. Besonders, die Belohnungen für den ersten Abschluss der Wahnsinns-Schwierigkeit werden nicht von den „Knospenboni„ beeinflusst. \n\n<Title:Resonanz: Verschlingen der Berge>\n1. Geheimnisträger können durch das Abschließen von Aktivitätsleistungen „Herz des Verschlingens„ erhalten. \n2. Durch den Verbrauch von „Herz des Verschlingens„ wird die „Resonanz: Verschlingen der Berge„ aktiviert, was den Geheimnisträger in dem Aktivitätsmodus „Wildes Streben„ stärker macht und die Herausforderungen erleichtert. \n\n<Title: Riesenmaul des Berges>\n1. „Riesenmaul des Berges„ hat insgesamt drei Austauschgeschäfte, die zu folgenden Zeiten geöffnet werden:\n· „Verschlingende Ambitionen„: 13. Juli 9:00 Uhr. \n· „Rachekampfgeist„: 15. Juli 9:00 Uhr. \n· „Auferstehungshoffnung„: 17. Juli 9:00 Uhr. \n2. Jeder Austausch verbraucht „Eisige Blütenknospe„/„Silberfrostknospe„/„Sonnenblumenknospe„ × 750 und erhält zufällig fünf Belohnungsgegenstände aus dem Austauschgeschäft. \n3. Die Belohnungsgegenstände in jedem Austauschgeschäft sind in „besondere Gegenstände„ und „normale Gegenstände„ unterteilt. Beim Zurücksetzen kann die verbleibende Anzahl der besonderen Gegenstände auf das Maximum zurückgesetzt werden. Die spezifischen Regeln sind:\n(1) Bei den ersten 2 Zurücksetzungen: Wenn keine besonderen Gegenstände mehr vorhanden sind, kann der Geheimnisträger das Zurücksetzen wählen. Nach dem Zurücksetzen werden die verbleibenden Mengen der besonderen und normalen Gegenstände auf das Maximum zurückgesetzt; man kann auch weiterhin tauschen, aber wenn keine normalen Gegenstände mehr vorhanden sind, muss zurückgesetzt werden, um weiter tauschen zu können. \n(2) Ab der 3. Zurücksetzung: Das Zurücksetzen kann nur erfolgen, wenn keine normalen Gegenstände mehr vorhanden sind. Das Zurücksetzen setzt die verbleibende Anzahl der normalen Gegenstände auf das Maximum zurück, während die besonderen Gegenstände nicht mehr zurückgesetzt werden. \n4. Nach dem 17. August 9:00 Uhr (GMT+8) werden die nicht getauschten „Knospen„ zum Verhältnis von 40 „Rosenskript„ pro Austausch zurückgegeben. Bitte beachten Sie die E-Mails des Geheimnisträgers. \n\n<Title: Sondereinsatzdokument>\n1. Während der Aktivität wird „Sondereinsatzdokument: Aelwys' Rückkehrer„ kostenlos geöffnet. Nach dem Abschluss von „Sondereinsatzdokument: Aelwys' Rückkehrer„ kann man in den Erreichungsbelohnungen „Silberkern„, das aktivitätsbegrenzte SR Schicksrad „Bis der Schneeberg schmilzt„ usw. erhalten. Die Erreichungsbelohnungen sind nur während der Aktivität verfügbar und können nach Ende der Aktivität nicht mehr abgeschlossen oder erhalten werden. \n2. Nach Ende der Aktivität bleibt der Fortschritt der Ermittlung in „Sondereinsatzdokument: Aelwys' Rückkehrer„ erhalten. Wenn während der Aktivitätszeit „Sondereinsatzdokument: Aelwys' Rückkehrer„ nicht freigeschaltet wurde, kann man nach Ende der Aktivität weiterhin „Realitätsanfang„ × 7 konsumieren, um es freizuschalten. \n3. Unabhängig davon, ob während der Aktivität oder nicht, nach dem Abschluss von „Sondereinsatzdokument: Aelwys' Rückkehrer„ erhält man „Posse: Die Entschlossenheit der Berge„."
  },
  Activity_67745_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_67746_ActivityName = {
    Text = "Allwissentür · Replik"
  },
  Activity_67746_ActivityPlot = {
    Text = "Niemand weiß, wie lange sie schon schweigend am Tor der Armut Wache hält.\nSie beabsichtigte nie, sich in irgendeiner greifbaren Welt zu manifestieren, noch sich in irgendeine raumzeitliche Strömung hineinziehen zu lassen.\nDort, an der Tür, blieb sie ungestört –\nBis zu dem Moment, als sich ihre Augen mit deinen trafen."
  },
  Activity_67746_ActivityStageEndContent = {
    Text = "Aktivität ist beendet, derzeit nur Teilnahme an „Echos\" möglich"
  },
  Activity_67746_ActivityTips = {
    Text = "<Title:Aktivitätsübersicht>\n1. Während der Aktivität können Hüter durch die zeitlich begrenzten Spielmodi „Endtest \" und „Erreichungsbelohnung\" die Aktivitätswährung „Endzeiger \" sammeln. „Endzeiger\" kann in „Echo \" gegen großzügige Belohnungen eingelöst werden, einschließlich des limitierten SR-Schicksalsrads „Tor der Wahrheit\", „Unbefleckter Kern \", „Lumenkern\", „Weisheitsstein Splitter \", „Mimetische Kristall\" usw. \n2. Während der Aktivität können durch das Abschließen der Aufgaben der „Erreichungsbelohnung \" das limitierte Avatar „Im Namen des Silbernen Schlüssels: Tavi\", das limitierte SR-Schicksalsrad „Tor der Wahrheit \", Silberkern und eine große Menge an Aktivitätswährung „Endzeiger\" erhalten werden. \n\n<Title:Aktivitätszeit>\n1. 3. November 9:00 - 17. November 9:00(GMT+8), alle Aktivitätsinhalte sind verfügbar. \n2. 17. November 9:00 - 24. November 9:00(GMT+8), nur „Echo \" und „Erreichungsbelohnung\" bleiben bestehen, andere Inhalte sind beendet und nicht mehr verfügbar. \n\n<Title:Endtest>\n1. Der „Endtest \" umfasst 9 Level, die jeden Tag automatisch 1 Level freigeben. \n2. Jeder Versuch verbraucht „Menophin\" × 120. Bei Herausforderungen in verschiedenen Levels erhält man neben unterschiedlichen Materialdrops auch die Aktivitätswährung „Endzeiger \". \n3. Die Levels dieser Aktivität sind Materialien, die direkt im Kampf abgebaut werden können, und können nach dem Abschluss reproduziert werden! Jede „Reproduktion\" verbraucht „Menophin \" × 120. \n4. Bitte beachten: Bei Verwendung der „Reproduktion\"-Funktion kann die Synchronisationsrate nicht erreicht werden. \n\n<Title:Endzeiger-Bonus>\n1. Hüter, die über bestimmte Erwecker oder Schicksalsräder(keine Aufstellung erforderlich) verfügen, können einen zusätzlichen Drop-Bonus für die „Endtest \"-Levelbelohnungen in Form von „Endzeigern\" erhalten(einschließlich Reproduktion). Die genauen Boni sind wie folgt: \n· Erwecker „Tavi \": Erwachen 0/1/2/3 und höher, Bonus 20%/30%/40%/50% \n· SSR-Schicksalsrad „Unsichtbares Rad\": Stapelposition 0/1/2/3 und höher, Bonus 20%/30%/40%/50% \n· SR-Schicksalsrad „Tor der Wahrheit \": Stapelposition 0/1/2/3 und höher, Bonus 20%/30%/40%/50% \n2. Die „Endzeiger-Boni\" verschiedener Erwecker oder Schicksalsräder werden kumulativ berechnet. \n3. Besonders, die erste Herausforderung im Wahnsinnsmodus wird nicht von den „Endzeiger-Boni \" beeinflusst. \n\n<Title:Echo>\n1. „Echo\" ist nur vom 3. November 9:00 bis 24. November 9:00(GMT+8) geöffnet. \n2. Nach dem 24. November 9:00(GMT+8) werden verbleibende, nicht eingelöste „Endzeiger \" im Verhältnis 1:40 gegen „Rosenskript\" eingetauscht, bitte Hüter, überprüfen Sie Ihr E-Mail-Postfach."
  },
  Activity_67746_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_67746_UnlockConditionExplanation = {
    Text = "Abgeschlossen „Operation\" 2-9·hart zur Freischaltung"
  },
  Activity_67748_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_67749_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_68349_ActivityName = {
    Text = "Transzendenz der Sterne · Zeitlich begrenzte Vorbestellung"
  },
  Activity_68349_ActivityTips = {
    Text = "<Title: Über die Sterne hinaus · Zeitbegrenzte Vorbestellung>\n· Die zeitbegrenzte Vorbestellungsaktion enthält 8 Pakete. Das erste Paket kann direkt kostenlos abgeholt werden. Für das Abholen der Pakete 2–8 ist der Kauf von „Über die Sterne hinaus · Zeitbegrenzte Vorbestellung“ erforderlich.\n· Nach dem Kauf von „Über die Sterne hinaus · Zeitbegrenzte Vorbestellung“ kann das 2. Paket sofort abgeholt werden; für die nachfolgenden Pakete müssen Sie jeweils eine gewisse Zeit warten, bevor Sie sie abholen können.\n· Der Kauf von „Über die Sterne hinaus · Zeitbegrenzte Vorbestellung“ ist zeitlich begrenzt. Nach Ablauf der Frist kann er nicht mehr erworben werden. Bitte kaufen Sie entsprechend Ihrer Einschätzung als Hüter."
  },
  Activity_68374_ActivityName = {
    Text = "Winterüberfahrts-Geschenkbox"
  },
  Activity_68374_ActivityPlot = {
    Text = "Ein Geschenkkarton, bereitgestellt von Misaq für die Feierlichkeiten der Solstice Passage. Weder Wind noch Frost können Misaqs Willen brechen, der Auflösung zu widerstehen. Im festlichen Feuerschein werden Seelen, die einander stützen, all jene beschirmen, die sich weigern, sich dem Schicksal zu beugen."
  },
  Activity_68375_ActivityName = {
    Text = "Jubiläums-Sonderangebots-Geschenkbox"
  },
  Activity_68375_ActivityPlot = {
    Text = "Durch Silberkern Technologie umgeformt, nimmt Sein Blick neue Gestalten an, um dich zu begleiten. In jedem Moment des vergangenen Jahres war Er bei dir."
  },
  Activity_68405_ActivityName = {
    Text = "Göttlicher König erwacht"
  },
  Activity_68405_ActivityPlot = {
    Text = "Durch endlose, gierige Gebete erwacht Er für einen kurzen Moment aus seinem langen Schlaf und wirft der langweiligen Welt einen flüchtigen Blick auf die Wahrheit zu. \n In einem ewigen Leben ist dieser Blick so kurz."
  },
  Activity_68405_ActivityStageEndContent = {
    Text = "Das Event ist beendet. Derzeit ist nur „Wahrnehmungsabgrund\" verfügbar."
  },
  Activity_68405_ActivityTips = {
    Text = "<Title:Aktivitätsübersicht>\n1. Während der Aktivität können die Schützer durch die zeitlich begrenzten Spielmodi „Tiefseeblick \" und „Erreichungsbelohnung\" die Veranstaltungswährung „müde Gedanken \", „Traurige Gedanken\" und „Fröhliche Gedanken \" sammeln. Die Veranstaltungswährung kann im „Wahrnehmungsabgrund\" für Waren ausgegeben werden, einschließlich des limitierten SR-Schicksalsrads „Thron aus Blauem Stein \", Lumenkern, Unbefleckter Kern, Weisheitsstein Splitter, Mimetische Kristall und mehr. \n2. Während der Aktivität können durch das Erfüllen von Aktivitätszielen das limitierte Avatar „Im Namen des Silbernen Schlüssels: Tulu\", das limitierte SR-Schicksalsrad „Thron aus Blauem Stein \", Silberkern und eine große Menge an Veranstaltungswährung erhalten werden!\n\n<Title:Aktivitätszeit>\n1. 30. Dezember 9:00 - 13. Januar 9:00(GMT+8), alle Spielmodi sind verfügbar. \n2. 13. Januar 9:00 - 20. Januar 9:00(GMT+8), nur Teilnahme an „Wahrnehmungsabgrund\" und Erreichungsbelohnung möglich. \n\n<Title:Tiefseeblick>\n1. „Tiefseeblick \" hat 5 Stufen, die alle 2 Tage automatisch freigeschaltet werden. \n2. Jede Herausforderung kostet „Menophin\" × 120, bei erfolgreicher Herausforderung erhält man die Veranstaltungswährung. \n3. Nach Abschluss einer Stufe wird die „Reproduktion \"-Funktion dieser Stufe freigeschaltet. Bitte beachten: Bei Verwendung der „Reproduktion\"-Funktion kann die Synchro-Rate nicht erhalten werden. \n4. Es kann die Unterstützung des Alumni-Vereins genutzt werden, um die Stufen einfacher zu bestehen. \n\n<Title:Gedankenbonus>\n1. Schützer, die bestimmte Erwecker oder Schicksalsräder besitzen(nicht im Kampf erforderlich), können einen zusätzlichen Drop-Bonus für die Veranstaltungswährung in den Aufgabenbelohnungen von „Tiefseeblick \" erhalten, der Bonus ist wie folgt: \n· Erwecker „Tulu\": Erwachen 0/1/2/3 und mehr, Bonus 20%/30%/40%/50%. \n· SSR-Schicksalsrad „Hymne des Herrschers \": Stapelposition 0/1/2/3 und mehr, Bonus 20%/30%/40%/50%. \n· SR-Schicksalsrad „Thron aus Blauem Stein\": Stapelposition 0/1/2/3 und mehr, Bonus 20%/30%/40%/50%. \n2. Die „Gedankenboni \" verschiedener Erwecker oder Schicksalsräder werden additiv berechnet. \n3. Besonders, die ersten Belohnungen für die Herausforderung im Wahnsinnsmodus werden nicht von „Gedankenboni\" beeinflusst. \n\n<Title: Wahrnehmungsabgrund>\n1. „Wahrnehmungsabgrund \" ist nur vom 30. Dezember 9:00 bis 20. Januar 9:00(GMT+8) geöffnet. \n2. Nach dem 20. Januar 9:00(GMT+8) werden verbleibende, nicht eingelöste „müde Gedanken\", „Traurige Gedanken \" und „Fröhliche Gedanken\" im Verhältnis von 1 zu 40 gegen „Rosenskript \" zurückgenommen. Bitte achten Sie darauf, Ihre E-Mails zu überprüfen."
  },
  Activity_68405_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_68406_ActivityName = {
    Text = "Verborgen unter der Erinnerung"
  },
  Activity_68406_ActivityPlot = {
    Text = "Menschen vergraben ihre Sehnsüchte tief in ihren Erinnerungen und tragen illusorische Masken, um sich der Welt anzupassen.\nHorch, die Schreie dessen, was von der Hülle aus Fleisch und Blut verdeckt wird, hallen im Nebel der Erinnerung wider.\nLeere deinen Geist, verwirf das Fleisch, um deinem wahren Selbst zu begegnen."
  },
  Activity_68406_ActivityStageEndContent = {
    Text = "Das Event ist beendet, derzeit kann nur an „Neuraltherapie-Raum\" teilgenommen werden"
  },
  Activity_68406_ActivityTips = {
    Text = "<Title:Ereignisübersicht>\n1. Während des Events können Schutzherren über das zeitlich begrenzte Gameplay „Angstlinderung“ und „Erfolgsbelohnungen“ Event-Währung sammeln. Die Event-Währung kann im „Neurotherapieraum“ gegen Gegenstandsbelohnungen eingetauscht werden, darunter das exklusive SR-Schicksrad „Hypnotisches Pendel“, Philosophenstein, Unbefleckter Kern, Lumenkern und mehr.\n\n<Title:Event-Dauer>\n1. Vom 7. April, 9:00 Uhr bis 21. April, 9:00 Uhr (GMT+8) sind alle Event-Inhalte zugänglich.\n2. Vom 21. April, 9:00 Uhr bis 28. April, 9:00 Uhr (GMT+8) bleiben nur der „Neurotherapieraum“ und „Erfolgsbelohnungen“ verfügbar; alle anderen Inhalte sind beendet und nicht mehr zugänglich.\n\n<Title:Angstlinderung>\n1. „Angstlinderung“ umfasst 5 Stufen, wobei alle 2 Tage automatisch 1 Stufe freigeschaltet wird.\n2. Jede Herausforderung verbraucht 120 Menophin, und ein erfolgreicher Abschluss bringt Event-Währung ein.\n3. Nach dem Meistern einer Stufe wird die „Reproduktion“-Funktion für diese Stufe freigeschaltet. Hinweis: Bei Verwendung der „Reproduktion“-Funktion wird keine Synchro-Rate gewährt.\n4. Du kannst Alumni-Unterstützung nutzen, um Stufen einfacher abzuschließen.\n\n<Title:Event-Bonus>\n1. Schutzherren, die bestimmte Erwecker oder Schicksräder besitzen (keine Aufstellung erforderlich), erhalten bei den Stufenmissionen von „Angstlinderung“ (einschließlich Reproduktion) zusätzliche Drop-Boni für „Diagnoseberichte“. Die spezifischen Boni lauten wie folgt:\nErwecker „Clementine“: Erwachen 0/1/2/3 und höher, Bonus von 20%/30%/40%/50%\nSSR-Schicksrad „Verschleierte Qual“: Stapelposition 0/1/2/3 und höher, Bonus von 20%/30%/40%/50%\nSR-Schicksrad „Hypnotisches Pendel“: Stapelposition 0/1/2/3 und höher, Bonus von 20%/30%/40%/50%\n2. Die Event-Boni verschiedener Erwecker oder Schicksräder werden stapelnd berechnet.\n3. Hinweis: Die Belohnung für den erstmaligen Abschluss im Wahnsinnsmodus ist vom „Event-Bonus“ nicht betroffen.\n\n<Title:Neurotherapieraum>\n1. Jedes „Bericht einreichen“ verbraucht 1.000 „Diagnoseberichte“ und gewährt zufällig fünf Gegenstandsbelohnungen aus dem „Neurotherapieraum“.\n2. Die Gegenstandsbelohnungen im „Neurotherapieraum“ sind in „Spezielle Gegenstände“ und „Normale Gegenstände“ unterteilt. Durch Zurücksetzen kann die verbleibende Menge spezieller Gegenstandsbelohnungen auf das Limit zurückgesetzt werden. Hierfür gelten folgende Regeln:\n(1) Die ersten 5 Zurücksetzungen: Wenn keine „Spezielle Gegenstände“ mehr übrig sind, können Schutzherren wählen, zurückzusetzen, wodurch die verbleibende Menge von „Spezielle Gegenstände“ und „Normale Gegenstände“ auf das Limit zurückgesetzt wird; sie können auch weiter umtauschen. Wenn keine „Normale Gegenstände“ mehr übrig sind, ist ein Zurücksetzen erforderlich, um weiter umzutauschen.\n(2) Ab dem 6. Zurücksetzen: Ein Zurücksetzen kann nur erfolgen, wenn keine „Normale Gegenstände“ mehr übrig sind, wodurch die verbleibende Menge an „Normale Gegenstände“ auf das Limit zurückgesetzt wird; „Spezielle Gegenstände“ werden nicht zurückgesetzt.\n3. Nach dem 28. April, 9:00 Uhr (GMT+8) werden nicht eingelöste „Diagnoseberichte“ im Verhältnis von je 1 zu „Rosenskript*40“ eingezogen. Schutzherren, bitte überprüft euer Postfach."
  },
  Activity_68406_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_68407_ActivityName = {
    Text = "Temporärer Text"
  },
  Activity_68407_ActivityPlot = {
    Text = "Temporärer Text"
  },
  Activity_68407_ActivityStageEndContent = {
    Text = "Event beendet, nur Teilnahme an „Temporärer Text\" möglich"
  },
  Activity_68407_ActivityTips = {
    Text = "<Title:Event-Übersicht>\nVorläufiger Text"
  },
  Activity_68407_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_68409_ActivityName = {
    Text = "Temporärer Text"
  },
  Activity_68409_ActivityPlot = {
    Text = "Temporärer Text"
  },
  Activity_68409_ActivityStageEndContent = {
    Text = "Event beendet, nur Teilnahme an „Temporärer Text\" möglich"
  },
  Activity_68409_ActivityTips = {
    Text = "<Title:Event-Übersicht>\nVorläufiger Text"
  },
  Activity_68409_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_68410_ActivityName = {
    Text = "Regenstadt Schatten"
  },
  Activity_68410_ActivityPlot = {
    Text = "In jenem dunstig-feuchten Nachtregen erwartet dich eine schicksalhafte Begegnung.\nDu erinnerst dich an ihren Namen, erkennst ihr Aussehen, und ihre sanfte, elegante Stimme beruhigt dich stets.\nDoch du hast vergessen: Nur Götter und Teufel sind stets begierig, menschliche Wünsche zu erfüllen.\nRate, zu welchen gehört sie?"
  },
  Activity_68410_ActivityStageEndContent = {
    Text = "Die Aktivität ist beendet. Derzeit kann nur an der „Hexenschatzkammer\"-Aktivität teilgenommen werden."
  },
  Activity_68410_ActivityTips = {
    Text = "<Title:Event-Übersicht>\n1. Während des Events können Schutzherren über das zeitlich begrenzte Gameplay „Hexenladen“ und die „Erfolgsbelohnungen“ Event-Währung sammeln. Die Event-Währung kann in der „Hexenschatzkammer“ gegen Gegenstandsbelohnungen eingetauscht werden, darunter das eventbegrenzte SR-Schicksrad „Hexenbreitkrempenhut“, der Philosophenstein, der Unbefleckte Kern und der Lumenkern.\n2. Während des Events ist „Sonderentsende-Aufzeichnung: Schatten von Reni Stadt“ kostenlos geöffnet, und durch das Abschließen der Event-Erfolge kannst du außerdem das eventbegrenzte Avatarbild „Im Namen des Silbernen Schlüssels: Davendale“ erhalten!\n\n<Title:Event-Dauer>\n1. Vom 24. Februar um 9:00 Uhr bis zum 10. März um 9:00 Uhr (GMT+8) stehen alle Event-Inhalte zur Teilnahme bereit.\n2. Vom 10. März um 9:00 Uhr bis zum 17. März um 9:00 Uhr (GMT+8) bleiben nur die „Hexenschatzkammer“ und die „Erfolgsbelohnungen“ verfügbar; andere Inhalte sind beendet und nicht mehr verfügbar.\n\n<Title:Hexenladen>\n1. Der „Hexenladen“ enthält 5 Stufen, von denen alle 2 Tage automatisch 1 geöffnet wird.\n2. Jede Herausforderung verbraucht 120 Menophin, und erfolgreiche Herausforderungen bringen Event-Währung ein.\n3. Nach dem Abschließen der Stufe wird die Funktion „Erneuter Besuch“ für diese Stufe freigeschaltet. Hinweis: Bei Nutzung der Funktion „Erneuter Besuch“ wird keine Synchro-Rate erhalten.\n4. Du kannst Alumni-Unterstützung nutzen, um Stufen einfacher abzuschließen.\n\n<Title:Event-Boni>\n1. Schutzherren, die bestimmte Erwecker oder Schicksräder besitzen (müssen nicht aufgestellt sein), erhalten zusätzliche Drop-Boni (einschließlich Erneuter Besuch) für „Schädel des blassen Tieres“, „Schattenbestien-Schädel“ und „Scharlachrotes Biestschädel“ bei den Missionsbelohnungen im „Hexenladen“. Die spezifischen Boni lauten wie folgt:\nErwecker „Davendale“: Erwachen 0/1/2/3 oder höher, \"Bonus\": 20%/30%/40%/50%\nSSR-Schicksrad „Kostbarste Sammlung“: Stapelposition 0/1/2/3 oder höher, \"Bonus\": 20%/30%/40%/50%\nSR-Schicksrad „Hexenbreitkrempenhut“: Stapelposition 0/1/2/3 oder höher, \"Bonus\": 20%/30%/40%/50%\n2. Die „Event-Boni“ verschiedener Erwecker oder Schicksräder werden kumulativ berechnet.\n3. Belohnungen für das erstmalige Abschließen von Herausforderungen im Wahnsinnsmodus sind von den „Event-Boni“ nicht betroffen.\n\n<Title:Hexenschatzkammer>\n1. Es gibt drei „Hexenschatzkammern“, die zu folgenden Zeiten geöffnet werden:\n„Freude des Trostes“: 24. Februar, 9:00 Uhr ～ 17. März, 9:00 Uhr.\n„Großartige Geheimnisse“: 26. Februar, 9:00 Uhr ～ 17. März, 9:00 Uhr.\n„Kostbare Waren“: 28. Februar, 9:00 Uhr ～ 17. März, 9:00 Uhr.\n2. Jeder Tausch verbraucht 750 „Schädel des blassen Tieres“/„Schattenbestien-Schädel“/„Scharlachrotes Biestschädel“ und gewährt zufällig fünf Gegenstandsbelohnungen aus der Schatzkammer.\n3. Die Gegenstandsbelohnungen jeder Schatzkammer sind in „Spezielle Gegenstände“ und „Normale Gegenstände“ unterteilt. Durch das Zurücksetzen kann die verbleibende Menge bestimmter Gegenstandsbelohnungen auf das Limit zurückgesetzt werden. Die spezifischen Regeln lauten:\n(1) Für die ersten 2 Zurücksetzungen: Wenn für „Spezielle Gegenstände“ keine Menge mehr übrig ist, können Schutzherren das Zurücksetzen wählen, wodurch die verbleibende Menge von „Spezielle Gegenstände“ und „Normale Gegenstände“ auf das Limit wiederhergestellt wird; sie können sich auch dafür entscheiden, den Umtausch fortzusetzen. Wenn für „Normale Gegenstände“ ebenfalls keine Menge mehr übrig ist, ist ein Zurücksetzen erforderlich, um den Umtausch fortzusetzen.\n(2) Ab dem 3. Zurücksetzen: Ein Zurücksetzen kann nur erfolgen, wenn für „Normale Gegenstände“ keine Menge mehr übrig ist, und es setzt die verbleibende Menge von „Normale Gegenstände“ auf das Limit zurück; „Spezielle Gegenstände“ werden nicht mehr zurückgesetzt.\n\n<Title:Sonderentsende-Aufzeichnung>\n1. Während des Events ist „Sonderentsende-Aufzeichnung: Schatten von Reni Stadt“ kostenlos geöffnet.\n2. Nach dem Ende des Events bleibt der Ermittlungsfortschritt von „Sonderentsende-Aufzeichnung: Schatten von Reni Stadt“ erhalten. Falls während des Events nicht freigeschaltet, kann sie nach dem Event weiterhin durch den Verbrauch von „Realitätsanfang“*7 freigeschaltet werden.\n3. Unabhängig davon, ob während des Events oder nicht, gewährt das Abschließen von „Sonderentsende-Aufzeichnung: Schatten von Reni Stadt“ stets die „Posse: Wahre Gestalt des Nebels“."
  },
  Activity_68410_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_68411_ActivityName = {
    Text = "Temporärer Text"
  },
  Activity_68411_ActivityPlot = {
    Text = "Temporärer Text"
  },
  Activity_68411_ActivityStageEndContent = {
    Text = "Event beendet, nur Teilnahme an „Temporärer Text\" möglich"
  },
  Activity_68411_ActivityTips = {
    Text = "<Title:Event-Übersicht>\nVorläufiger Text"
  },
  Activity_68411_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_70438_ActivityName = {
    Text = "Uma Nya Nya Rate"
  },
  Activity_70438_ActivityPlot = {
    Text = "Das Fest der Gebete naht, und alle sind mit den Vorbereitungen für die Feierlichkeiten beschäftigt. Niemand bemerkt, wie sich in einer Ecke ein dunkler Fleck langsam bewegt und der kleine Gefangene sich in Flüssigkeit verwandelt und aus seinem Käfig entkommt.\nMit dem Flackern des Dimensionsrisses beginnt der schwarze Fellball sich zu teilen ... eine Flut schwarzer Katzen verschlingt langsam den gesamten Campus!\nEigentlich wolltest du das ignorieren und solch seltsame Vorfälle einfach der Schulverwaltung überlassen.\nDoch da sie Silberkerne und Goldmarken fallen lassen, änderst du deine Meinung."
  },
  Activity_70438_ActivityTips = {
    Text = "<Title:Aktivitätseinführung>\nSpielaktivität „Die Katzenordnung von Uzah„ ist zeitlich begrenzt verfügbar! Während der Aktivität können Geheimnisträger durch „Katzengewirr„ die Schulkatzen verprügeln und dabei große Mengen an Silberkernen und Goldenen Rosen-Gutscheinen erhalten!\n\n<Title:Aktivitätszeitraum>\n24. Januar 9:00 - 5. Februar 9:00 (GMT+8). Während des Aktivitätszeitraums kann täglich an den am jeweiligen Tag freigeschalteten „Katzengewirr„-Kampagnen teilnehmen. Abgeschlossene Kampagneninhalte können nicht erneut absolviert werden.\n\n<Title:Katzengewirr>\n1. „Katzengewirr„ enthält insgesamt 12 Kampagnen. Verschiedene Kampagnen werden täglich geöffnet, abgeschlossene Kampagneninhalte können nicht erneut absolviert werden.\n2. Jeder Versuch verbraucht keine Neurokaffee. Nach Abschluss jeder Kampagne können reine Kristalle, Silberkerne und Goldene Rosen-Gutscheine erhalten werden.\n3. In dieser Kampagne können keine Alumni zur Unterstützung eingesetzt werden.\n4. In den täglichen Kampagnen kann jeder Erwachte Körper jeweils nur einmal eingesetzt werden.\n5. Die täglichen Kampagnen müssen mit den vorgegebenen Grenzgebieten absolviert werden.\n·24. Januar: Chaos-Grenzgebiet\n·25. Januar: Tiefsee-Grenzgebiet\n·26. Januar: Fleisch-Grenzgebiet\n·27. Januar: Überdimensionales Grenzgebiet\n·28. Januar: Keine Einschränkung\n·29. Januar: Keine Einschränkung\n·30. Januar: Chaos-Grenzgebiet und Tiefsee-Grenzgebiet\n·31. Januar: Fleisch-Grenzgebiet und Überdimensionales Grenzgebiet\n·1. Februar: Chaos-Grenzgebiet und Fleisch-Grenzgebiet\n·2. Februar: Tiefsee-Grenzgebiet und Überdimensionales Grenzgebiet\n·3. Februar: Chaos-Grenzgebiet und Überdimensionales Grenzgebiet\n·4. Februar: Fleisch-Grenzgebiet und Tiefsee-Grenzgebiet"
  },
  Activity_70438_BannerText = {
    Text = "Zeitlich begrenztes Sonderereignis!"
  },
  Activity_71095_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_71095_ActivityTips = {
    Text = "<Title:Teilnahmebedingungen>\n· Nach dem Abschluss von „Ermittlungsoperation„ 2-9 im Normalmodus kann teilgenommen werden.\n<Title:Ermittlungsereignis>\n· Während des Events wird täglich ein neues Ermittlungsereignis aus „Die Magie der Geschichten„ vorgestellt. Die Hüter können ohne Verbrauch von Inventar ermitteln, und nach Abschluss des Ermittlungsereignisses erhalten sie Belohnungen wie reiner Kern, Ermittlungsabzeichen und Erfahrungen des Hüters.\n· Nach dem Ende des Events wird der Fortschritt in der Untersuchung von „Die Magie der Geschichten„ beibehalten. Die Hüter können D-Juwelen in den Aufzeichnungen verbrauchen, um nicht freigeschaltete Ermittlungen zu aktivieren und nach Abschluss der während des Events nicht abgeschlossenen Ermittlungsereignisse können sie die gleichen Belohnungen wie während des Events erhalten.<Title:Zeitlich begrenzte Belohnung>\n· Während des Events werden zeitlich begrenzte Belohnungen angeboten. Die Hüter können reinen Kern, Stein der Weisen und Silberbelohnungen erhalten, nachdem sie den Normalmodus von „Die Magie der Geschichten„ abgeschlossen und das entsprechende Ermittlungsereignis vollzogen haben! Zeitlich begrenzte Belohnungen sind nur während des Events verfügbar, nach dem Ende des Events können sie nicht mehr abgeschlossen oder erhalten werden"
  },
  Activity_71097_ActivityName = {
    Text = "Temporärer Text"
  },
  Activity_71097_ActivityPlot = {
    Text = "Temporärer Text"
  },
  Activity_71097_ActivityStageEndContent = {
    Text = "Event beendet, nur Teilnahme an „Temporärer Text\" möglich"
  },
  Activity_71097_ActivityTips = {
    Text = "<Title:Event-Übersicht>\nVorläufiger Text"
  },
  Activity_71097_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_71098_ActivityName = {
    Text = "Ein halber Schritt entfernt·Replik"
  },
  Activity_71098_ActivityPlot = {
    Text = "Sie ist der Welt stets einen Schritt voraus.\nEin Schritt, zwei Schritte – ihre Fußspuren erhellen den Weg für alle.\nDoch Narren vergessen allzu leicht:\nDer Abstand zwischen Genie und Wahnsinn\nist nur ein halber Schritt."
  },
  Activity_71098_ActivityStageEndContent = {
    Text = "Die Aktivität ist beendet. Derzeit kann nur an der „Lehre des Lehrers\" teilgenommen werden."
  },
  Activity_71098_ActivityTips = {
    Text = "<Title:Aktivitätsvorstellung>\nWährend der Aktivität können Geheimnisträger durch die zeitlich begrenzten Spielmodi „Tor der Leere„ und „Erreichungsbelohnung„ die Aktivitätswährung „Puppenkomponente„ sammeln. „Puppenkomponente„ können im „Lehren des Meisters„ gegen Belohnungen eingetauscht werden, darunter das limitierte SR-Schicksalsrad „Hirtenstab„, Lumenkern, Unbefleckter Kern, Weisheitsstein Splitter, Mimetische Kristall usw. \n\n<Title:Tor der Leere>\n1. „Tor der Leere„ umfasst 9 Materiallevel, die direkt im Kampf absolviert werden können, ohne Erkundung, täglich wird 1 Level geöffnet. \n2. Jede Herausforderung verbraucht „Menophin„ × 120, bei erfolgreichem Abschluss gibt es Zuchtmaterial und Aktivitätswährung. \n3. Nach dem Abschluss des Levels wird die „Reproduktions„-Funktion für dieses Level freigeschaltet. Bitte beachten: Bei Verwendung der „Reproduktions„-Funktion kann die Synchronisationsrate nicht erhalten werden. \n4. Es kann die Hilfe von Alumni in Anspruch genommen werden, um die Level einfacher zu absolvieren. \n\n<Title:Puppenkomponenten-Bonus>\n1. Geheimnisträger, die bestimmte Erwecker oder Schicksalsräder besitzen (nicht erforderlich im Team), können beim Sammeln von „Puppenkomponenten„ aus den Aufgaben im „Tor der Leere„ einen zusätzlichen Bonus erhalten (einschließlich Reproduktion), die genauen Boni sind wie folgt: \n· Erwecker „Schmelzen · Dor„: Erwachen 0/1/2/3 und mehr, Bonus 20%/30%/40%/50% \n· SSR-Schicksalsrad „Puppe der Vergessenheit„: Stapelposition 0/1/2/3 und mehr, Bonus 20%/30%/40%/50% \n· SR-Schicksalsrad „Hirtenstab„: Stapelposition 0/1/2/3 und mehr, Bonus 20%/30%/40%/50% \n2. Verschiedene Erwecker oder Schicksalsräder werden in Form von kumulativen Boni berechnet. \n3. Besonders, die Belohnungen für den ersten Abschluss im Wahnsinnsmodus werden von den oben genannten Boni nicht beeinflusst. \n\n<Title:Lehren des Meisters>\n1. Jeder „Teiletausch„ verbraucht 750 „Puppenkomponenten„ und erhält zufällig fünf Belohnungen aus „Lehren des Meisters„. \n2. Die Belohnungen aus „Lehren des Meisters„ sind in „Spezielle Gegenstände„ und „Normale Gegenstände„ unterteilt. Bei einem Reset können die verbleibenden Mengen der speziellen Gegenstände auf das Maximum zurückgesetzt werden, die genauen Regeln sind: \n(1) Bei den ersten 5 Resets: Wenn keine speziellen Gegenstände mehr vorhanden sind, kann der Geheimnisträger einen Reset wählen. Nach dem Reset werden die verbleibenden Mengen der speziellen und normalen Gegenstände auf das Maximum zurückgesetzt; man kann auch weiterhin tauschen, wenn keine normalen Gegenstände mehr vorhanden sind, muss man zurücksetzen, um weiter tauschen zu können. \n(2) Ab dem 6. Reset: Ein Reset kann nur durchgeführt werden, wenn keine normalen Gegenstände mehr vorhanden sind, der Reset wird die verbleibenden Mengen der normalen Gegenstände auf das Maximum zurücksetzen, spezielle Gegenstände werden nicht mehr zurückgesetzt. \n\n<Title:Aktivitätszeit>\n1. 16. Juni 9:00 - 30. Juni 9:00 (GMT+8), alle Inhalte in der Aktivitätsbeschreibung können teilnehmen. \n2. 30. Juni 9:00 - 7. Juli 9:00 (GMT+8), nur „Lehren des Meisters„ und „Erreichungsbelohnung„ bleiben erhalten, andere Inhalte sind beendet und können nicht mehr teilnehmen. \n3. Nach dem 7. Juli 9:00 (GMT+8) werden verbleibende, nicht eingetauschte „Puppenkomponenten„ im Verhältnis 1:40 gegen „Rosenskript„ zurückgenommen, bitte überprüfen Sie Ihr Inventar auf E-Mails."
  },
  Activity_71098_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_71100_ActivityName = {
    Text = "Göttlicher König erwacht"
  },
  Activity_71100_ActivityPlot = {
    Text = "Durch endlose, gierige Gebete erwacht Er für einen kurzen Moment aus seinem langen Schlaf und wirft der langweiligen Welt einen flüchtigen Blick auf die Wahrheit zu. \n In einem ewigen Leben ist dieser Blick so kurz."
  },
  Activity_71100_ActivityStageEndContent = {
    Text = "Das Event ist beendet. Derzeit ist nur „Wahrnehmungsabgrund\" verfügbar."
  },
  Activity_71100_ActivityTips = {
    Text = "<Title:Aktivitätsübersicht>\n1. Während der Aktivität können die Hüter durch die zeitlich begrenzten Spielmodi „Tiefseeblick \" und „Erreichungsbelohnung\" die Aktionswährung „müde Gedanken \", „Traurige Gedanken\" und „Fröhliche Gedanken \" sammeln. Die Aktionswährung kann im „Wahrnehmungsabgrund\" gegen Waren eingetauscht werden, einschließlich des limitierten SR-Schicksalsrades „Thron aus Blauem Stein \", Silberkern, Unbefleckter Kern, Weisheitsstein Splitter, Mimetische Kristall usw. \n2. Während der Aktivität können die Hüter durch das Erfüllen von Aktivitätszielen auch das limitierte Avatar „Im Namen des Silbernen Schlüssels: Caecus\", das limitierte SR-Schicksalsrad „Thron aus Blauem Stein \", Silberkern und eine große Menge an Aktionswährung erhalten! \n\n<Title:Aktivitätszeit>\n1. 30. Dezember 9:00 - 13. Januar 9:00(GMT+8), alle Aktivitäten sind teilnehmbar. \n2. 13. Januar 9:00 - 20. Januar 9:00(GMT+8), nur die Teilnahme an „Wahrnehmungsabgrund\" und Erreichungsbelohnungen ist möglich. \n\n<Title:Tiefseeblick>\n1. „Tiefseeblick \" hat 5 Level, jeden zweiten Tag wird ein neues automatisch freigeschaltet. \n2. Jede Herausforderung kostet „Menophin\" × 120, bei erfolgreicher Herausforderung erhält man Aktionswährung. \n3. Nach dem Abschluss eines Levels wird die Funktion „Reproduktion \" für dieses Level freigeschaltet. Bitte beachten: Bei Nutzung der Funktion „Reproduktion\" kann die Synchro-Rate nicht erlangt werden. \n4. Es können Alumni-Helfer eingesetzt werden, um dir das Bestehen der Level zu erleichtern. \n\n<Title:Gedankenbonus>\n1. Hüter, die einen bestimmten Erwecker oder Schicksalsrad besitzen(nicht erforderlich im Team), können die Aktionswährung in den Belohnungen der „Tiefseeblick \"-Levelaufgaben um einen zusätzlichen Drop-Bonus erhöhen. Die spezifischen Boni sind wie folgt: \n· Erwecker „Tulu\": Erwachen 0/1/2/3 und höher, Bonus 20%/30%/40%/50%. \n· SSR-Schicksalsrad „Hymne des Herrschers \": Stapelposition 0/1/2/3 und höher, Bonus 20%/30%/40%/50%. \n· SR-Schicksalsrad „Thron aus Blauem Stein\": Stapelposition 0/1/2/3 und höher, Bonus 20%/30%/40%/50%. \n2. Die „Gedankenboni \" verschiedener Erwecker oder Schicksalsräder werden additiv berechnet. \n3. Besonders, die Belohnungen für die Erstdurchführung im Wahnsinnsmodus werden nicht von den „Gedankenboni\" beeinflusst. \n\n<Title: Wahrnehmungsabgrund>\n1. „Wahrnehmungsabgrund \" ist nur vom 30. Dezember 9:00 bis 20. Januar 9:00(GMT+8) geöffnet. \n2. Nach dem 20. Januar 9:00(GMT+8) werden alle verbleibenden, nicht eingelösten „müde Gedanken\", „Traurige Gedanken \" und „Fröhliche Gedanken\" im Verhältnis 1:40 gegen „Rosenskript \" umgetauscht. Bitte die Hüter darauf achten, die E-Mails zu überprüfen."
  },
  Activity_71100_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_71101_ActivityName = {
    Text = "Temporärer Text"
  },
  Activity_71101_ActivityPlot = {
    Text = "Temporärer Text"
  },
  Activity_71101_ActivityStageEndContent = {
    Text = "Event beendet, nur Teilnahme an „Temporärer Text\" möglich"
  },
  Activity_71101_ActivityTips = {
    Text = "<Title:Event-Übersicht>\nVorläufiger Text"
  },
  Activity_71101_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_71102_ActivityName = {
    Text = "Die Magie der Geschichten · Replikation"
  },
  Activity_71102_ActivityPlot = {
    Text = "Die Aufgaben, die Puppe zuweist, sind nie einfach.\nAuch wenn sie die Leute mehrmals daran erinnerte, „Spaß zu haben“, wie kann ein Hüter nicht nervös sein, wenn er zum ersten Mal mit einer Gruppe von Erweckern aufbricht?\nAber denk daran, „Spaß zu haben“"
  },
  Activity_71102_ActivityStageEndContent = {
    Text = "Das Event ist beendet. Derzeit ist nur der „Magie-Skript-Laden\" verfügbar."
  },
  Activity_71102_ActivityTips = {
    Text = "<Title:Veranstaltungsübersicht>\n1. Das Gameplay-Event „Die Magie der Geschichte \" ist für begrenzte Zeit zurück! Schutzherren können den „Magischen Skriptladen\" und die „Erfolgsbelohnungen \" aufrufen, um das exklusive Schicksrad „35mm Magie\" und den exklusiven Avatar „Im Namen des Silbernen Schlüssels: Lily \" erneut zu erhalten!\n2. Während des Events ist „Spezialmission: Die Magie der Geschichte\" für begrenzte Zeit kostenlos zugänglich.\n\n<Title:Eventzeitraum>\n1. Vom 3. Juni, 9:00 Uhr bis zum 17. Juni, 9:00 Uhr(GMT+8) können alle Inhalte der Eventvorstellung besucht werden.\n2. Vom 17. Juni, 9:00 Uhr bis zum 24. Juni, 9:00 Uhr(GMT+8) sind nur noch der „Magische Skriptladen \" und die „Erfolgsbelohnungen\" zugänglich; andere Inhalte sind beendet und können nicht mehr besucht werden.\n\n<Title:Skriptgeheimnis>\n1. „Drehbuchverwirrung \" besteht aus 9 Materialstufen, wobei täglich automatisch eine Stufe freigeschaltet wird. Nach dem Freischalten muss die vorherige Spezialmissionsstufe abgeschlossen werden, um sie herausfordern zu können.\n2. Jede Herausforderung verbraucht 60 Menophin-Punkte. Erfolgreiche Herausforderungen belohnen euch mit der Eventwährung „Wandernde Inspiration\" und Kultivierungsmaterialien. Das Abschließen der Materialstufen in diesem Event unterstützt die Wiederholung.\n3. Ihr könnt die Unterstützung von Absolventen und „Resonanz: Regisseur-Phasenwert \" nutzen, um Stufen leichter abzuschließen.\n\n<Title:Inspirationsbonus>\n1. Schutzherren mit bestimmten Erweckten Körpern oder Schicksrädern(nicht im Lineup erforderlich) erhalten zusätzliche Dropboni für „Wandernde Inspiration\" in den Aufgabenbelohnungen von „Drehbuchverwirrung \"(einschließlich Wiederholung). Die spezifischen Boni lauten wie folgt:\nErweckter Körper „Lily\": Erwachen 0/1/2/3 und höher, Bonus 20%/30%/40%/50%\nSSR-Schicksrad „Gnade durch Schmerz \": Stapeln 0/1/2/3 und höher, Bonus 20%/30%/40%/50%\nSR-Schicksrad „35mm Magie\": Stapeln 0/1/2/3 und höher, Bonus 20%/30%/40%/50%\n2. Die „Inspirationsboni \" verschiedener Erweckter Körper oder Schicksräder stapeln sich.\n\n<Title:Resonanz: Regisseur-Phasenwert>\n1. Schutzherren können „Herz der Darbietung\" durch das Abschließen von Eventerfolgen erwerben.\n2. Das Verbrauchen von „Herz der Darbietung \" zur Aktivierung von „Resonanz: Regisseur-Phasenwert\" macht Schutzherren im Event-Gameplay „Drehbuchverwirrung \" und „Spezialmission: Die Magie der Geschichte\" stärker und verbessert die Belohnungen an „Wandernder Inspiration \" und Synchro-Rate, die nach dem Abschließen von „Drehbuchverwirrung\"-Herausforderungen erhalten werden.\n\n<Title:Erfolgsbelohnungen>\n1. Das Abschließen von Erfolgsaufgaben gewährt den exklusiven Avatar „Im Namen des Silbernen Schlüssels: Lily \", die Eventwährung „Wandernde Inspiration\" und Silber.\n2. Beinhaltet 25 Aufgaben: jede Stufe von „Drehbuchverwirrung \" einmal abschließen, jedes Reich-Team nutzen, um „Drehbuchverwirrung\" 1/2 Mal abzuschließen, jedes Untersuchungsevent in „Spezialmission: Die Magie der Geschichte \" einmal abschließen und alle Eventerfolge abschließen.\n\n<Title:Spezialmission>\n1. Während des Events kann „Spezialmission: Die Magie der Geschichte\" kostenlos freigeschaltet werden.\n2. In „Spezialmission: Die Magie der Geschichte \" treten Schutzherren mit einer speziellen Teamkonfiguration an, die die voreingestellte Story-Figur „Lily\" enthält.\n\n<Title:Wiederbelebungsentschädigung>\n1. Schutzherren, die zuvor „Spezialmission: Die Magie der Geschichte \" freigeschaltet haben, erhalten beim erneuten Freischalten während dieses Wiederbelebungsevents eine Entschädigung von „Wandernde Inspiration\"*1000.\nSchutzherren, die zuvor den exklusiven Avatar „Im Namen des Silbernen Schlüssels: Lily \" erhalten haben, erhalten wiederholte Belohnungen automatisch in „Wandernde Inspiration\"*3000 umgewandelt.\nSchutzherren, die zuvor das Resonanz-Aktivierungsmaterial „Herz der Darbietung \" erhalten haben, erhalten jedes zusätzlich erhaltene „Herz der Darbietung\" automatisch in „Rosenskript \" *5000 umgewandelt."
  },
  Activity_71102_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_71325_ActivityName = {
    Text = "Namenloses Gedicht"
  },
  Activity_71325_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des „Namenloses Gedicht\"-Events können Schutzherren voreingestellte Systemteams mit Horla verwenden, um bestimmte Level unbegrenzt zu erleben.\nBeim Erleben der Event-Level sind Änderungen an den Erweckten Körpern in der Teamaufstellung nicht erlaubt.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss der Level-Herausforderung können Spieler Probebelohnungen in der Event-Oberfläche abholen."
  },
  Activity_71329_ActivityName = {Text = "Sumpfloch"},
  Activity_71329_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des Events „Schlammblüte\" können Schutzherren voreingestellte Systemteams mit Lily verwenden, um bestimmte Level unbegrenzt oft zu spielen.\nBeim Spielen der Event-Level können keine Änderungen an den Erweckten Körpern in der Teamaufstellung vorgenommen werden.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss einer Level-Herausforderung können Probebelohnungen in der Event-Oberfläche abgeholt werden."
  },
  Activity_71743_ActivityName = {
    Text = "Schädeljägerin"
  },
  Activity_71743_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des „Kopfjägerin\"-Events können Schutzherren voreingestellte Systemteams mit Daffodil verwenden, um bestimmte Level unbegrenzt zu erleben.\nBeim Erleben der Event-Level sind Änderungen an den Erweckten Körpern in der Teamaufstellung nicht erlaubt.\n<Title:Event-Belohnungen>\nNach dem erstmaligen erfolgreichen Abschluss der Level-Herausforderung können Spieler Probebelohnungen in der Event-Oberfläche erhalten."
  },
  Activity_71744_ActivityName = {
    Text = "Bischof der Güte"
  },
  Activity_71744_ActivityTips = {
    Text = "<Title:Event–Regeln>\n Während des Events „Bischof der Güte\" können Schutzherren die vom System voreingestellte Formation mit Salvador verwenden, um die vorgesehenen Level unbegrenzt oft zu spielen.\nBeim Spielen der Event–Level können die Erweckten Körper in der Formation nicht angepasst werden. \n<Title:Event–Belohnungen>\n Nach dem erstmaligen Abschluss der Level–Herausforderung können die Probebelohnungen auf der Event–Oberfläche abgeholt werden."
  },
  Activity_71745_ActivityName = {
    Text = "Dame in Rot"
  },
  Activity_71745_ActivityTips = {
    Text = "<Title:Event–Regeln>\nWährend des Events „Dame in Rot\" können Schutzherren die vom System voreingestellte Formation mit Sorel verwenden, um die vorgesehenen Level unbegrenzt oft zu spielen.\nBeim Spielen der Event–Level können die Erweckten Körper in der Formation nicht angepasst werden.\n<Title:Event–Belohnungen>\nNach dem erstmaligen Abschluss einer Level–Herausforderung kann eine Probebelohnung auf der Event–Oberfläche abgeholt werden."
  },
  Activity_71746_ActivityName = {
    Text = "Tiefseeschönheit"
  },
  Activity_71746_ActivityTips = {
    Text = "<Title:Event–Regeln>\nWährend des Events „Herrin der Tiefsee\" können Schutzherren die vom System voreingestellte Formation mit Murphy verwenden, um die vorgesehenen Level unbegrenzt oft zu spielen.\nBeim Spielen der Event–Level können die Erweckten Körper in der Formation nicht angepasst werden.\n<Title:Event–Belohnungen>\nNach dem erstmaligen Abschluss einer Level–Herausforderung kann eine Probebelohnung auf der Event–Oberfläche abgeholt werden."
  },
  Activity_71747_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_71982_ActivityName = {
    Text = "Seelenresonanz-Geschenk"
  },
  Activity_71982_ActivityPlot = {
    Text = "Du kommst im Büro des Direktors an, nur um zu Entdecken, dass der Raum leer ist. Es scheint, der Brief war Einfach ein Streich.\nEinfach als du gehen willst, erhaschst du einen Blick auf einen exquisiten Geschenkkarton am Rand deines Sichtfelds, mit einer Notiz daran — An meine/n Liebste/n."
  },
  Activity_71983_ActivityName = {
    Text = "Blick auf das Geschenk des Schicksals"
  },
  Activity_71983_ActivityPlot = {
    Text = "Ein Klicken hallt durch den stillen Raum. Als du näher trittst, um nachzusehen, verrät das offene Fenster, dass der „Ungewünschter Gast“ bereits gegangen ist.\nWarmes Sonnenlicht fällt auf einen zusätzlichen Geschenkkarton auf dem Schreibtisch, dessen elegante Handschrift in silbernem Licht schimmert — Möge das Schicksal dich für immer mit Segen segnen."
  },
  Activity_72101_ActivityName = {
    Text = "Phasenumkehr"
  },
  Activity_72101_ActivityPlot = {
    Text = "„Ich will, dass alle die Omnipotenten Karten spielen!“\nBesucher aus anderen Zeitlinien betraten versehentlich den Phasenduell-Raum und verwandelten ihn in eine völlig andere Form.\nUm den Raum erneut umzukehren, müssen Schutzherren aus verschiedenen Zeitlinien den Stärksten unter sich bestimmen und diesen Besucher herausfordern."
  },
  Activity_72101_ActivityTips = {
    Text = "<Title:Event-Übersicht>\n1. Während des Events können Schutzherren Erfolge in den „Erfolgsbelohnungen“ abschließen, indem sie am „Phasenduell“ teilnehmen, und „Magische Eicheln“ erhalten.\n2. „Magische Eicheln“ können im „Umkehr-Spektakel“ gegen reichhaltige Belohnungen eingetauscht werden, darunter das eventexklusive Avatarbild „Umkehrung: Universalkarte“, 10 eventexklusive Ausdrücke sowie „Zersplittertes Remnant“, „Stellares Remnant“ usw.\n3. Während des Events ist „Multi-Link: Umkehrung“ kostenlos verfügbar!\n4. Für Schutzherren, die während des Events „Multi-Link: Umkehrung: Besucher aus einer anderen Welt“ abgeschlossen haben, wird der Kampfhintergrund für das „Phasenduell“ vorübergehend durch „Umkehrung: Bewusstseinsraum“ ersetzt.\n\n<Title:Erfolgsbelohnungen>\n1. „Erfolgsbelohnungen“ umfassen Siegeserfolge für „Erwecker“, Siegeserfolge für „Schicksrad“, Siegeserfolge für „Posse“ und Erfolge für das Ausspielen von Karten; Schutzherren können durch das Abschließen von Erfolgen „Magische Eicheln“ erhalten.\n2. Setze im „Phasenduell“ Erwecker verschiedener Berufe ein; für jeweils 25 ausgespielte Karten erhältst du 30 „Magische Eicheln“. Der Erfolg „Karten spielen“ jedes Berufs kann bis zu 80-mal abgeschlossen werden.\n3. „Erwecker“-Erfolge: Jeder „Erwecker“ kann 10 „Magische Eicheln“ erhalten, wenn er 1/3/6/10 Siege im „Phasenduell“ erzielt.\n4. „Schicksrad“-Erfolge: Jedes „Schicksrad“ kann 10 „Magische Eicheln“ erhalten, wenn es 1/3/6 Siege im „Phasenduell“ erzielt.\n5. „Posse“-Erfolge: Jede „Posse“ kann 10 „Magische Eicheln“ erhalten, wenn sie 1/3/6 Siege im „Phasenduell“ erzielt.\n6. „Erwecker“, „Schicksräder“ und „Possen“, die vorübergehend durch Kernthemen freigeschaltet wurden, zählen während des Events normal für Siege und das Ausspielen von Karten, die entsprechenden Belohnungen können jedoch erst beansprucht werden, nachdem der jeweilige „Erwecker“, das jeweilige „Schicksrad“ bzw. die jeweilige „Posse“ erhalten wurde.\n\n<Title:Umkehr-Spektakel>\n1. Schutzherren sammeln „Magische Eicheln“, um entsprechende Belohnungen zu erhalten; das Sammeln von 2.500 „Magischen Eicheln“ gewährt alle Kernbelohnungen, und das Sammeln von 5.000 „Magischen Eicheln“ ermöglicht es dir, alle Belohnungen einzufordern!\n2. Nach dem Abschließen von „Umkehrung: Besucher aus einer anderen Welt“ werden die Belohnungen für das Sammeln von 100–900 „Magischen Eicheln“ freigeschaltet, und nach dem Abschließen von „Umkehrung: Der Moment der Umkehrung der Unendlichkeit“ werden die Belohnungen für das Sammeln von 1.000–5.000 „Magischen Eicheln“ freigeschaltet.\n\n<Title:Multi-Link>\n1. Während des Events ist „Multi-Link: Umkehrung“ kostenlos geöffnet.\n2. Während des Events erfordert „Umkehrung: Absoluter Wille“ das Ansammeln von 1.000 „Magischen Eicheln“ zur Freischaltung.\n3. Nach dem Event bleibt der Ermittlungsfortschritt von „Multi-Link: Umkehrung“ erhalten. Wurde „Multi-Link: Umkehrung“ während des Events nicht freigeschaltet, kann es nach dem Event weiterhin durch den Verbrauch von „Realitätsanfang“ *3 freigeschaltet werden.\n4. Unabhängig davon, ob während des Events oder nicht, gewährt das Abschließen von „Multi-Link: Umkehrung“ die „Posse: Tavernentor“.\n\n<Title:Event-Dauer>\nDieses Event ist nur vom 18. März um 9:00 Uhr bis zum 1. April um 9:00 Uhr (GMT+8) geöffnet. Nach dem 1. April um 9:00 Uhr (GMT+8) endet das Event. Bitte denke daran, vor dem Ende des Events die Belohnungen im „Umkehr-Spektakel“ einzufordern!"
  },
  Activity_72101_BannerText = {
    Text = "Zeitlich begrenztes Sonderereignis!"
  },
  Activity_72101_UnlockConditionExplanation = {
    Text = "Abgeschlossen „Operation“ 3-2·hart zur Freischaltung"
  },
  Activity_73680_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_73680_ActivityPlot = {
    Text = "Nach dem Kauf kann „Schmelzende Dahl“ aktiviert werden \n<BlueQuality: Persönlichkeitstiefe +4, Über-Erhöhung freischalten>"
  },
  Activity_73681_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_73681_ActivityPlot = {
    Text = "Nach dem Kauf kann „Schmelzende Dahl“ aktiviert werden <BlueQuality: Erleuchten 3>"
  },
  Activity_73879_ActivityName = {
    Text = "Sterne in der richtigen Position · Nachbildung"
  },
  Activity_73879_ActivityPlot = {
    Text = "Die Stunde der stellaren Ausrichtung naht, die Bewegung in ihrer Brust fühlt sich an wie Trommeln.\nDie dunklen Albträume, die sie jahrelang gequält haben, gipfeln im tränenreichen Ende unzähliger Anhänger.\nAus Seiner@1 Dunkelheit@2 vollzieht das Große@3 seine Ankunft in der Welt."
  },
  Activity_73879_ActivityStageEndContent = {
    Text = "Das Event ist beendet. Derzeit ist nur „Heiliges Embryo Brüten\" verfügbar."
  },
  Activity_73879_ActivityTips = {
    Text = "<Title:Aktivität Einführung>\n1. Während der Aktivität können Geheimnisträger durch zeitlich begrenzte Spielmodi „Dunkle Gebärmutter \" und „Erreichungsbelohnung\" drei Arten von „Embryonen \" sammeln. Diese „Embryonen\" können im „Heilige Eizelle ausbrüten \" gegen Belohnungsgegenstände eingelöst werden, einschließlich des limitierten SR-Schicksalsrads „Schlaf unter dem Gletscher\", „Unbefleckter Kern \", „Lumenkern\", „Weisheitsstein Splitter \", „Mimetische Kristall\" usw. \n2. Während der Aktivität können durch das Abschließen von Aufgaben der „Erreichungsbelohnung \" das limitierte Avatar „Im Namen des Silbernen Schlüssels: Murphy\", das limitierte SR-Schicksalsrad „Schlaf unter dem Gletscher \" und viele „Embryonen\" erhalten werden. \n\n<Title:Aktivitätszeit>\n1. Vom 10. März 9:00 bis 24. März 9:00(GMT+8) können an allen Aktivitäten teilgenommen werden. \n2. Vom 24. März 9:00 bis 31. März 9:00(GMT+8) bleiben nur „Heilige Eizelle ausbrüten \" und „Erreichungsbelohnung\" aktiv, alle anderen Inhalte sind beendet und nicht mehr zugänglich. \n\n<Title:Dunkle Gebärmutter>\n1. „Dunkle Gebärmutter \" umfasst 7 Level, täglich wird automatisch 1 Level geöffnet. \n2. Jede Herausforderung verbraucht „Menophin\" × 120, bei erfolgreichem Abschluss erhält man die Aktivitätswährung „Unwissendes Ei \", „Wunschloses Ei\" und „Unersättliches Ei \". \n3. Nach Abschluss eines Levels wird die „Reproduktion\"-Funktion für dieses Level freigeschaltet. Bitte beachten: Bei Verwendung der „Reproduktion \"-Funktion kann die Synchronisationsrate nicht erhalten werden. \n4. Es kann eine Alumni-Hilfe in Anspruch genommen werden, um die Levels leichter zu bestehen. \n5. Nach dem Bestehen eines Levels in beliebiger Schwierigkeit wird die Wahnsinns-Schwierigkeit für dieses Level freigeschaltet. Bei erstmaligem Abschluss der Wahnsinns-Schwierigkeit gibt es großzügige Belohnungen in Form von Aktivitätswährung. \n6. Bitte beachten: Die Herausforderungen in der Wahnsinns-Schwierigkeit verbrauchen kein Menophin, können nicht reproduziert werden und wiederholte Herausforderungen nach dem ersten Abschluss bringen keine weiteren Aktivitätswährungsbelohnungen. \n\n<Title:Embryo-Bonus>\n1. Geheimnisträger, die über bestimmte Erwecker oder Schicksalsräder verfügen(nicht im Einsatz), können zusätzliche Bonus-Drops für „Unwissendes Ei\", „Wunschloses Ei \" und „Unersättliches Ei\" in den Aufgabenbelohnungen der „Dunklen Gebärmutter \" erhalten(einschließlich Reproduktion). Die spezifischen Boni sind wie folgt: \n·Erwecker „Murphy\": Erwachen 0/1/2/3 und höher, Bonus 20%/30%/40%/50% \n·SSR-Schicksalsrad „Verborgene Geburt \": Stapelposition 0/1/2/3 und höher, Bonus 20%/30%/40%/50% \n·SR-Schicksalsrad „Schlaf unter dem Gletscher\": Stapelposition 0/1/2/3 und höher, Bonus 20%/30%/40%/50% \n2. Verschiedene Erwecker oder Schicksalsräder werden in Bezug auf den „Embryo-Bonus \" kumulativ gewertet. \n3. Besonders: Die Belohnungen für den erstmaligen Abschluss der Wahnsinns-Schwierigkeit sind nicht von den „Embryo-Boni\" betroffen. \n\n<Title:Heilige Eizelle ausbrüten>\n1. „Heilige Eizelle ausbrüten \" ist nur vom 10. März 9:00 bis 31. März 9:00(GMT+8) verfügbar. \n2. Nach dem 31. März 9:00(GMT+8) werden verbleibende ungetauschte „Embryonen\" im Verhältnis von jeweils „Rosenskript \" × 40 zurückgenommen. Bitte achten Sie darauf, Ihre E-Mails zu überprüfen."
  },
  Activity_73879_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_74213_ActivityName = {
    Text = "Erinnerungsgeschenk der Reise · Sternenkapitel I"
  },
  Activity_74213_ActivityPlot = {
    Text = "Eine Erinnerung archiviert, eine Reise in die Vergangenheit. Denke daran, Respekt zu zollen"
  },
  Activity_74340_ActivityName = {
    Text = "Ich bin dran"
  },
  Activity_74364_ActivityName = {
    Text = "Handbuch des Meisterdetektivs·Replik"
  },
  Activity_74364_ActivityPlot = {
    Text = "Ein unscheinbares Handbuch.\nEs enthält die Erkenntnisse eines Detektivs aus jahrelanger Arbeit.\nHoffentlich inspiriert es junge Menschen, die Detektive werden wollen"
  },
  Activity_74364_ActivityStageEndContent = {
    Text = "Aktivität ist beendet, derzeit nur Teilnahme am „Glücksklub\" möglich"
  },
  Activity_74364_ActivityTips = {
    Text = "<Title:Aktivitätsübersicht>\n1. Während der Aktivität können Geheimnisträger durch die zeitlich begrenzten Spielmodi „Mondnachtlegende„ und „Erreichungsbelohnung„ die Aktivitätswährung „Entscheidender Chip„ sammeln. „Entscheidender Chip„ kann im „Glücksklub„ gegen großzügige Belohnungen eingelöst werden, einschließlich des limitierten SR-Schicksalsrades „Schicksalsroulette„, „Unbefleckter Kern„, „Lumenkern„, „Weisheitsstein Splitter„, „Mimetische Kristall„ und mehr.\n2. Während der Aktivität können durch das Erfüllen von Aufgaben der „Erreichungsbelohnung„ das limitierte Avatar „Im Namen des Silbernen Schlüssels: Leik„, das limitierte SR-Schicksalsrad „Schicksalsroulette„, Silberkern und eine große Menge an Aktivitätswährung „Entscheidender Chip„ erhalten werden.\n3. Während der Aktivität wird „Sondereinsatzdokument: Jagdglück!„ kostenlos geöffnet.\n\n<Title:Aktivitätszeit>\n1. 22. September 9:00 - 6. Oktober 9:00 (GMT+8), alle Aktivitätsinhalte sind verfügbar.\n2. 6. Oktober 9:00 - 13. Oktober 9:00 (GMT+8), nur der „Glücksklub„ und die „Erreichungsbelohnung„ bleiben erhalten, andere Inhalte sind beendet und nicht mehr verfügbar.\n\n<Title:Mondnachtlegende>\n1. „Mondnachtlegende„ umfasst 9 Level, täglich wird automatisch 1 Level geöffnet.\n2. Jede Herausforderung verbraucht „Menophin„ × 120. Bei der Herausforderung verschiedener Level erhält man neben unterschiedlichen Materialdrops auch die Aktivitätswährung „Entscheidender Chip„.\n3. Die Level dieser Aktivität sind direkte Kampfmateriallevel, die nach dem Abschluss reproduziert werden können! Jede „Reproduktion„ verbraucht „Menophin„ × 120.\n4. Bitte beachten Sie: Bei der Nutzung der „Reproduzieren„-Funktion kann keine Synchronisationsrate erhalten werden.\n\n<Title:Chip-Bonus>\n1. Geheimnisträger, die bestimmte Erwecker oder Schicksalsräder besitzen (keine Aufstellung erforderlich), können die „Entscheidender Chip„-Belohnung in den Aufgaben der „Mondnachtlegende„ zusätzlich erhöhen (einschließlich Reproduktion). Die genauen Boni sind wie folgt:\n· Erwecker „Leik„: Erwachen 0/1/2/3 und höher, Bonus 20%/30%/40%/50%\n· SSR-Schicksalsrad „Stunde des Glücks„: Stapelposition 0/1/2/3 und höher, Bonus 20%/30%/40%/50%\n· SR-Schicksalsrad „Schicksalsroulette„: Stapelposition 0/1/2/3 und höher, Bonus 20%/30%/40%/50%\n2. Verschiedene Erwecker oder Schicksalsräder werden kumulativ auf die „Chip-Boni„ angerechnet.\n3. Besonderheit: Die Belohnungen für den ersten Abschluss im Wahnsinnsmodus werden nicht von den „Chip-Boni„ beeinflusst.\n\n<Title:Glücksklub>\n1. Der „Glücksklub„ ist nur vom 22. September 9:00 bis 13. Oktober 9:00 (GMT+8) geöffnet.\n2. Nach dem 13. Oktober 9:00 (GMT+8) werden nicht eingelöste „Entscheidender Chip„ zum Verhältnis von 40 „Rosenskript„ pro Chip zurückgenommen. Bitte überprüfen Sie Ihre E-Mails, Geheimnisträger.\n\n<Title:Sondereinsatzdokument>\n1. Während der Aktivität wird „Sondereinsatzdokument: Jagdglück!„ kostenlos geöffnet.\n2. Nach dem Ende der Aktivität bleibt der Fortschritt des „Sondereinsatzdokuments: Jagdglück!„ erhalten. Falls es während der Aktivität nicht freigeschaltet wurde, kann es nach Ende der Aktivität weiterhin mit „Realitätsanfang„ × 7 freigeschaltet werden.\n3. Unabhängig davon, ob während der Aktivität oder nicht, kann nach dem Abschluss von „Sondereinsatzdokument: Jagdglück!„ der „Posse: Der Aufschrei einer Waffe„ erhalten werden.\n\n<Title:Replik-Komensation>\n1. Geheimnisträger, die „Sondereinsatzdokument: Jagdglück!„ bereits freigeschaltet haben, erhalten während dieser Replik-Aktivität eine Kompensation von „Entscheidender Chip„ × 700 beim erneuten Freischalten.\n2. Geheimnisträger, die bereits das limitierte Avatar „Im Namen des Silbernen Schlüssels: Leik„ erhalten haben, erhalten beim wiederholten Erhalt automatisch „Einladung des Unstofflichen„ × 1.\n"
  },
  Activity_74364_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_74365_ActivityName = {
    Text = "Jagdglück!"
  },
  Activity_76217_ActivityName = {
    Text = "Reise in ein fremdes Zeitalter"
  },
  Activity_76217_ActivityTips = {
    Text = "Aktivitätsregeln: \n1. Geheimnisträger können nach Abschluss der vorgegebenen Reise-Aufgaben im “Reise-Modus“ Belohnungen erhalten. \n2. “Reise-Modus“ ist dauerhaft geöffnet. \n3. Nachdem das “Erweiterte Reise“ freigeschaltet wurde, können nach Abschluss der Aufgaben zusätzliche Belohnungen erhalten werden. \n4. Bitte beachten: Das im Rahmen dieser Aktivität freigeschaltete “Erweiterte Reise“ ist nur innerhalb dieser Aktivität gültig. Geheimnisträger sollten angemessen und verantwortungsbewusst konsumieren."
  },
  Activity_76218_ActivityName = {
    Text = "Ankunft-Reisebericht"
  },
  Activity_76218_ActivityTips = {
    Text = "Aktivitätsregeln: \n1. Geheimnisträger können nach Abschluss der vorgeschriebenen „Chronik“-Aufgaben im „Ankunft-Chronik“ Belohnungen erhalten. \n2. „Ankunft-Chronik“ ist dauerhaft geöffnet. \n3. Nachdem die „Erweiterte Chronik“ freigeschaltet wurde, erhält man nach Abschluss der Aufgaben zusätzliche Belohnungen. \n4. Bitte beachten: Die im Rahmen dieser Aktivität freigeschaltete „Erweiterte Chronik“ ist nur innerhalb dieser Aktivität gültig. Geheimnisträger sollten angemessen und verantwortungsvoll konsumieren."
  },
  Activity_77970_ActivityName = {Text = "Pollux"},
  Activity_77970_ActivityTips = {
    Text = "<Title:Aktionsregeln>\n· Während der “Pollux“-Aktion kann der Geheimnisträger unbegrenzt oft spezifische Ebenen mit einem vordefinierten Team, das Pollux enthält, spielen.\n· Während des Spielens der Aktions-Ebenen kann die Zusammensetzung der gerufenen Wesen im Team nicht geändert werden.\n<Title:Aktionsbelohnungen>\n· Nachdem die Ebenenherausforderung zum ersten Mal abgeschlossen wurde, kann im Aktionsinterface eine Probierbelohnung abgeholt werden."
  },
  Activity_77972_ActivityName = {
    Text = "Hypnotischer Shaggai"
  },
  Activity_77972_ActivityTips = {
    Text = "<Title:Aktivitätsregeln>\n· Während der Aktivität „Hypnotische Bestie“ können Hüter unbegrenzt oft spezielle Ebenen mit vordefinierten Teams, die Clementine enthalten, spielen.\n· Während der Aktivitätsmissionen ist es nicht möglich, die erwachten Charaktere im Team während des Spiels zu ändern.\n<Title:Aktivitätsbelohnungen>\n· Nachdem eine Ebenenherausforderung zum ersten Mal erfolgreich abgeschlossen wurde, kann im Aktivitätsinterface eine Probierbelohnung abgeholt werden."
  },
  Activity_77974_ActivityName = {
    Text = "Meeresglanz"
  },
  Activity_77974_ActivityTips = {
    Text = "<Title:Aktionsregeln>\n· Während der „Kaltlicht“-Aktion kann der Geheimnisträger unbegrenzt oft spezielle Ebenen mit einem vordefinierten Team, das Kepsant enthält, spielen.\n· Während der Aktions-Ebenen ist es nicht möglich, die aufgestandenen Wesen in der Kampfgruppe anzupassen.\n<Title:Aktionsbelohnungen>\n· Nachdem die Ebenenherausforderung zum ersten Mal erfolgreich abgeschlossen wurde, kann im Aktionsinterface eine Probierbelohnung abgeholt werden.\n"
  },
  Activity_77977_ActivityName = {
    Text = "Schneewittchen die Fee"
  },
  Activity_77977_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des Events „Schneewittchen die Fee“ können Schutzherren vom System voreingestellte Aufstellungen, die „Caraboo“ enthalten, verwenden, um bestimmte Stufen unbegrenzt oft zu erleben.\n Beim Erleben von Event-Stufen können die Erwecker in der Aufstellung nicht angepasst werden.\n<Title:Eventbelohnungen>\nNach dem erstmaligen Abschließen der Stufenherausforderung können Testbelohnungen auf der Event-Oberfläche eingefordert werden."
  },
  Activity_77979_ActivityName = {
    Text = "Herr der Explosion"
  },
  Activity_77979_ActivityTips = {
    Text = "<Title:Aktivitätsregeln>\n· Während der „Herrscher des Infernos“-Aktivität können Geheimnisträger unbegrenzt oft voreingestellte Systemteams mit Katyura in speziellen Ebenen verwenden.\n· Während des Aktivitätslevels kann die Formation im Team nicht geändert werden.\n<Title:Aktivitätsbelohnung>\n· Nachdem die Levelherausforderung erstmals erfolgreich abgeschlossen wurde, kann im Aktivitätsinterface eine Probierbelohnung abgeholt werden."
  },
  Activity_77980_ActivityName = {
    Text = "Tela Perpetua"
  },
  Activity_77980_ActivityTips = {
    Text = "<Title:Aktivitätsregeln>\nWährend der Veranstaltung „Das Netz Der Ewigkeit\" können die Schutzherren mit voreingestellten Teams, die Arachne enthalten, unendlich oft an den festgelegten Levels teilnehmen.\nWährend des Erlebnisses der Aktivitätslevels kann der Erweckte Körper im Team nicht angepasst werden.\n<Title:Aktivitätsbelohnungen>\nNach der erstmaligen Erfüllung der Levelherausforderung können die Testbelohnungen im Veranstaltungsfenster abgeholt werden."
  },
  Activity_77984_ActivityName = {Text = "Der Maler"},
  Activity_77984_ActivityTips = {
    Text = "<Title:Aktivitätsregeln>\n· Während der Aktivität “Zeichner“ können Geheimnisträger unbegrenzt die vorgegebenen Teams mit Pikman in den bestimmten Levels erleben. \n· Während des Erlebnisses in den Aktivitätslevels können die Erwachten im Team nicht angepasst werden. \n<Title:Aktivitätsbelohnungen>\n· Nach erstmaligem Bestehen der Level-Herausforderung können Belohnungen für das Probieren im Aktivitätsfenster abgeholt werden."
  },
  Activity_78501_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_78501_ActivityPlot = {
    Text = "Nach dem Kauf kann „Schwarzer Pharao“ aktiviert werden \n<BlueQuality: Persönlichkeitstiefe +4, Über-Erhöhung freischalten>"
  },
  Activity_78502_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_78502_ActivityPlot = {
    Text = "Nach dem Kauf kann „Arachne\" aktiviert werden\n<BlueQuality:Persönlichkeitsvertiefung +4, Übertriebene Verherrlichung freischalten>"
  },
  Activity_78503_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_78503_ActivityPlot = {
    Text = "Nach dem Kauf kann „Kepsant“ aktiviert werden <BlueQuality: Erleuchten 3>"
  },
  Activity_78505_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_78505_ActivityPlot = {
    Text = "Nach dem Kauf kann „Clementine\" aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4, Übersteigerter Wutanfall freischalten>"
  },
  Activity_78506_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_78506_ActivityPlot = {
    Text = "Nach dem Kauf kann „Schwarzer Pharao“ aktiviert werden <BlueQuality: Erleuchten 3>"
  },
  Activity_78507_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_78507_ActivityPlot = {
    Text = "Nach dem Kauf kann „Geier“ aktiviert werden <BlueQuality: Erleuchten 3>"
  },
  Activity_78508_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_78508_ActivityPlot = {
    Text = "Nach dem Kauf kann „Abigor“ aktiviert werden <BlueQuality: Erleuchten 3>"
  },
  Activity_78509_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_78509_ActivityPlot = {
    Text = "Nach dem Kauf kann „Pollux“ aktiviert werden <BlueQuality: Erleuchten 3>"
  },
  Activity_78511_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_78511_ActivityPlot = {
    Text = "Nach dem Kauf kann „Karabu“ aktiviert werden \n<BlueQuality: Persönlichkeitstiefe +4, schalte Über-Erhöhung frei>"
  },
  Activity_78513_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_78513_ActivityPlot = {
    Text = "Nach dem Kauf kann „Arachne\" <BlueQuality:Erwachen 3> aktiviert werden."
  },
  Activity_78514_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_78514_ActivityPlot = {
    Text = "Nach dem Kauf kann „Pickman“ aktiviert werden <BlueQuality: Erleuchten 3>"
  },
  Activity_78515_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_78515_ActivityPlot = {
    Text = "Nach dem Kauf kann „Pickman“ aktiviert werden \n<BlueQuality: Persönlichkeitstiefe +4, schalte Über-Erhöhung frei>"
  },
  Activity_78516_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_78516_ActivityPlot = {
    Text = "Nach dem Kauf kann „Clementine“ aktiviert werden <BlueQuality: Erleuchten 3>"
  },
  Activity_78517_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_78517_ActivityPlot = {
    Text = "Nach dem Kauf kann „Kepsante“ aktiviert werden \n<BlueQuality: Persönlichkeitstiefe +4, Über-Erhöhung freischalten>"
  },
  Activity_78518_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_78518_ActivityPlot = {
    Text = "Nach dem Kauf kann „Geier“ aktiviert werden \n<BlueQuality: Persönlichkeitstiefe +4, schalte Über-Erhöhung frei>"
  },
  Activity_78519_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_78519_ActivityPlot = {
    Text = "Nach dem Kauf kann „Shantak-Vogel“ aktiviert werden \n<BlueQuality: Persönlichkeitstiefe +4, schalte Über-Erhöhung frei>"
  },
  Activity_78521_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_78521_ActivityPlot = {
    Text = "Nach dem Kauf kann „Pollux“ aktiviert werden  \n<BlueQuality: Persönlichkeitstiefe +4, schalte Über-Erhöhung frei>"
  },
  Activity_78523_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_78523_ActivityPlot = {
    Text = "Nach dem Kauf kann „Yavogone“ aktiviert werden \n<BlueQuality: Persönlichkeitstiefe +4, schalte Über-Erhöhung frei>"
  },
  Activity_78524_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_78524_ActivityPlot = {
    Text = "Nach dem Kauf kann „Lantios“ aktiviert werden \n<BlueQuality: Persönlichkeitstiefe +4, schalte Über-Erhöhung frei>"
  },
  Activity_78525_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_78525_ActivityPlot = {
    Text = "Nach dem Kauf kann „Castor\" aktivieren:\n<BlueQuality:Persönlichkeitsvertiefung +4, Übersteigerter Wutanfall freischalten>"
  },
  Activity_78526_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_78526_ActivityPlot = {
    Text = "Nach dem Kauf kann „Katygra“ aktiviert werden <BlueQuality: Erleuchten 3>"
  },
  Activity_78531_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_78531_ActivityPlot = {
    Text = "Nach dem Kauf kann „Shatan-Vogel“ aktiviert werden <BlueQuality: Erleuchten 3>"
  },
  Activity_78532_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_78532_ActivityPlot = {
    Text = "Nach dem Kauf kann „Karabu“ aktiviert werden <BlueQuality: Erleuchten 3>"
  },
  Activity_78533_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_78533_ActivityPlot = {
    Text = "Nach dem Kauf kann „Castor“ aktiviert werden <BlueQuality: Erleuchten 3>"
  },
  Activity_78534_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_78534_ActivityPlot = {
    Text = "Nach dem Kauf kann „Lantios“ aktiviert werden <BlueQuality: Erleuchten 3>"
  },
  Activity_78536_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_78536_ActivityPlot = {
    Text = "Nach dem Kauf kann „Katygra“ aktiviert werden \n<BlueQuality: Persönlichkeitstiefe +4, schalte Über-Erhöhung frei>"
  },
  Activity_78651_ActivityName = {
    Text = "Ruhige Spaltung"
  },
  Activity_78652_ActivityName = {
    Text = "Mehrfachheilung·Replik"
  },
  Activity_78652_ActivityPlot = {
    Text = "Symptom: Hysterie, auch bekannt als hysterische Störung.\nIn eurer Ära ist es gleichbedeutend mit dem Tod.\n\nZum Glück sind die Wissenschaftler und Ermittler der Misaq gleichermaßen verrückt: Sie sind entschlossen, dieses Problem zu lösen"
  },
  Activity_78652_ActivityStageEndContent = {
    Text = "Das Event ist beendet. Derzeit ist nur „Persönlichkeitsanalyse\" verfügbar."
  },
  Activity_78652_ActivityTips = {
    Text = "<Title:Aktivitätsübersicht>\n1. Während der Aktivitätszeit können Schutzherren durch zeitlich begrenzte Spielmodi „Erinnerungscode„, „Randlager„ und „Erreichungsbelohnung„ die Aktivitätswährung „Erinnerungspuzzle„ sammeln. Diese „Erinnerungspuzzle„ können in der „Persönlichkeitsanalyse„ verwendet werden, um Gegenstände zu kaufen, darunter das limitierte SR-Schicksalsrad „Entschlossenheit des Silberkabeljaus„, Lumenkern, Unbefleckter Kern usw. \n2. Während der Aktivitätszeit wird „Sondereinsatzdokument: Ruhige Spaltung„ zeitlich begrenzt kostenlos freigeschaltet. Durch das Abschließen der Aktivitätsleistungen kann zudem das limitierte Avatar „Im Namen des Silbernen Schlüssels: 24„„ erhalten werden!\n\n<Title:Aktivitätszeit>\n1. 21. April 9:00 - 5. Mai 9:00 (GMT+8), alle Aktivitätsmodi sind zugänglich. \n2. 5. Mai 9:00 - 12. Mai 9:00 (GMT+8), nur „Persönlichkeitsanalyse„ und Erreichungsbelohnung sind zugänglich. \n\n<Title:Erinnerungscode>\n1. „Erinnerungscode„ umfasst 5 Stufen, die alle 2 Tage automatisch freigeschaltet werden. \n2. Jede Herausforderung verbraucht „Menophin„ × 120. Bei erfolgreichem Abschluss erhält man die Aktivitätswährung. \n3. Nach dem Abschluss der Stufe wird die Funktion „Reproduktion„ für diese Stufe freigeschaltet. Bitte beachten: Bei Verwendung der „Reproduktions„-Funktion kann die Synchronisationsrate nicht erreicht werden. \n4. Es können Alumni-Helfer und „Resonanz: Dissoziative Störung„ verwendet werden, um den Abschluss zu erleichtern. \n\n<Title:Rationale Verstärkung>\n1. Schutzherren, die bestimmte Erwecker oder Schicksalsräder besitzen (es ist nicht erforderlich, sie im Einsatz zu haben), können eine zusätzliche Fallrate für „Erinnerungspuzzle„ in den Belohnungen der „Erinnerungscode„-Stufen erhalten. Die genauen Boni sind wie folgt: \n· Erwecker „24„: Erwachen 0/1/2/3 und mehr, Bonus 20%/30%/40%/50%. \n· SSR-Schicksalsrad „Verstümmelungsrückprall„: Stapelposition 0/1/2/3 und mehr, Bonus 20%/30%/40%/50%. \n· SR-Schicksalsrad „Entschlossenheit des Silberkabeljaus„: Stapelposition 0/1/2/3 und mehr, Bonus 20%/30%/40%/50%. \n2. Verschiedene Erwecker oder Schicksalsräder werden kumulativ für die „Rationale Verstärkung„ berechnet. \n3. Besonders, die Erstabschlussbelohnung im Wahnsinnsmodus wird nicht von der „Rationalen Verstärkung„ beeinflusst. \n\n<Title:Resonanz: Dissoziative Störung>\n1. Schutzherren können „Spaltendes Herz„ durch das Abschließen von Aktivitätsleistungen erhalten. \n2. Durch den Verbrauch von „Spaltendes Herz„ kann „Resonanz: Dissoziative Störung„ aktiviert werden, was folgende Boni gewährt: \n(1) Stärkt Schutzherren in den Aktivitätsmodi „Erinnerungscode„ und „Sondereinsatzdokument: Ruhige Spaltung„, wodurch die Herausforderungen einfacher werden. \n(2) Erhöht die Belohnungen, die nach Abschluss der „Erinnerungscode„-Herausforderung erhalten werden. \n(3) Aktiviert den Aktivitätsmodus „Randlager„. \n\n<Title:Randlager>\n1. Nach Aktivierung der Resonanz „Diagnose: Spaltung der Persönlichkeit„ erhält man automatisch jede Stunde 60 „Erinnerungspuzzleα„, maximal 25 Stunden speicherbar. \n2. Nach Aktivierung der Resonanz „Kognitive Resonanz„ erhält man automatisch jede Stunde 30 „Erinnerungspuzzleβ„, maximal 25 Stunden speicherbar. \n\n<Title:Sondereinsatzdokument>\n1. Während der Aktivitätszeit kann „Sondereinsatzdokument: Ruhige Spaltung„ kostenlos freigeschaltet werden. \n2. Nach Ende der Aktivität wird der Fortschritt der Untersuchung von „Sondereinsatzdokument: Ruhige Spaltung„ beibehalten. Wenn während der Aktivitätszeit nicht abgeschlossene Untersuchungsereignisse nach Abschluss der Aktivitätszeit abgeschlossen werden, können die entsprechenden Belohnungen weiterhin wie während der Aktivitätszeit erhalten werden. Wenn „Sondereinsatzdokument: Ruhige Spaltung„ während der Aktivitätszeit nicht freigeschaltet wird, kann es nach Ende der Aktivität weiterhin durch den Verbrauch von „Realitätsanfang„ × 7 freigeschaltet werden. \n3. Unabhängig davon, ob während der Aktivitätszeit oder nicht, erhält man nach Abschluss von „Sondereinsatzdokument: Ruhige Spaltung„ „Posse: Alles von ihr„. \n\n<Title:Replik-Komensation>\n1. Schutzherren, die „Sondereinsatzdokument: Ruhige Spaltung„ bereits freigeschaltet haben, erhalten während dieser Replik-Aktivitätszeit eine Kompensation von „Erinnerungspuzzleα„ × 700 bei erneuter Freischaltung. \n2. Schutzherren, die bereits das limitierte Avatar „Im Namen des Silbernen Schlüssels: 24„„ erhalten haben, erhalten bei wiederholtem Erhalt automatisch „Einladung des Unstofflichen„ × 1. \n3. Schutzherren, die bereits das Aktivierungsressourcen „Spaltendes Herz„ erhalten haben, erhalten für jedes zusätzliche „Spaltendes Herz„ automatisch „Rosenskript„ × 5000. \n"
  },
  Activity_78652_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_78722_ActivityName = {
    Text = "Dunkle Flüsterinsekten – Zeitlich begrenzte Vorbestellung"
  },
  Activity_78722_ActivityTips = {
    Text = "<Title: Düstere Flüsternde Insekten·Zeitbegrenzte Vorbestellung>\n·Die zeitbegrenzte Vorbestellungsaktion enthält insgesamt 8 Pakete. Das erste Paket kann direkt kostenlos abgeholt werden. Für das zweite bis achte Paket muss man zunächst „Düstere Flüsternde Insekten·Zeitbegrenzte Vorbestellung“ erwerben, um sie abzuholen.\n·Nach dem Kauf von „Düstere Flüsternde Insekten·Zeitbegrenzte Vorbestellung“ kann man sofort das zweite Paket erhalten; für die nachfolgenden Pakete muss man jeweils eine bestimmte Wartezeit abwarten, bevor man sie abholen kann.\n·Der Kauf von „Düstere Flüsternde Insekten·Zeitbegrenzte Vorbestellung“ ist zeitlich begrenzt und kann nach Ablauf nicht mehr erworben werden. Bitte kaufen Sie, Geheimnisträger, vor dem 7. April um 9:00 Uhr entsprechend vorausschauend ein."
  },
  Activity_78776_ActivityName = {
    Text = "Genesis Tiefseedame"
  },
  Activity_78776_ActivityTips = {
    Text = "<Title:Aktivitätsregeln>\n· Während der Aktivität „Ursprüngliche Tiefseedame“ können die Geheimwahrer mit vordefinierten Teams, die die Ursprüngliche Tiefseedame enthalten, bestimmte Szenarien unbegrenzt oft spielen.\n· Während der Aktivitätsszenarien ist es nicht möglich, die erwachten Wesen in der Kampfgruppe zu ändern.\n<Title:Aktivitätsbelohnungen>\n· Nachdem das Szenario zum ersten Mal erfolgreich abgeschlossen wurde, kann man im Aktivitätsinterface eine Probierspiel-Belohnung erhalten."
  },
  Activity_78777_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_78777_ActivityPlot = {
    Text = "Nach dem Kauf kann „Urtiefsee-Dame“ aktiviert werden <BlueQuality: Erleuchten 3>"
  },
  Activity_78778_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_78778_ActivityPlot = {
    Text = "Nach dem Kauf kann „Urtiefsee-Dame“ aktiviert werden\n<BlueQuality: Persönlichkeitstiefe +4, schalte Über-Erhöhung frei>"
  },
  Activity_78790_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_78791_ActivityName = {
    Text = "Wenn der Schneeberg schmilzt·Replik"
  },
  Activity_78791_ActivityPlot = {
    Text = "Das Eis und der Schnee in Elworth schmelzen nie, ähnlich wie ihr Hass.  \nWenn die Hände der Zukunft und der Vergangenheit sich überlappen, wird der Krieger das Schwert erheben und gegen das Schicksal einen Rachefeldzug starten.  \nWenn sie den schwarzen Wellen entgegengeht, bist du ihr Banner"
  },
  Activity_78791_ActivityStageEndContent = {
    Text = "Event beendet, nur Teilnahme an „Bergschlund\" möglich"
  },
  Activity_78791_ActivityTips = {
    Text = "<Title:Aktivitätsübersicht>\n1. Während der Aktion können Schutzherren durch die zeitlich begrenzten Spielmodi „Wildes Streben„ und „Erreichungsbelohnung„ drei Arten von „Blütenknospen„ sammeln. Die „Blütenknospen„ können im „Riesenmaul des Berges„ zum Austausch verwendet werden, um Belohnungen zu erhalten, darunter die aktivitätsbegrenzte SR Schicksalsräder „Bis der Schneeberg schmilzt„, „Unbefleckter Kern„, „Lumenkern„, „Weisheitsstein Splitter„, „Mimetische Kristall„ usw. \n2. Während der Aktion wird das „Sondereinsatzdokument: Aelwys' Rückkehrer„ kostenlos geöffnet. \n\n<Title:Aktivitätszeit>\n1. 19. Mai 9:00 - 2. Juni 9:00 (GMT+8), alle Aktivitätsinhalte sind verfügbar. \n2. 2. Juni 9:00 - 9. Juni 9:00 (GMT+8), nur „Riesenmaul des Berges„ und „Erreichungsbelohnung„ bleiben erhalten, andere Inhalte sind beendet und nicht mehr verfügbar. \n\n<Title:Wildes Streben>\n1. „Wildes Streben„ umfasst 5 Level, die alle 2 Tage automatisch geöffnet werden. \n2. Jede Herausforderung verbraucht „Menophin„ × 120. Bei erfolgreicher Herausforderung erhält man die Aktivitätswährung „Eisige Blütenknospe„, „Silberfrostknospe„ und „Sonnenblumenknospe„. \n3. Nach Abschluss eines Levels wird die „Reproduktions„-Funktion für dieses Level freigeschaltet. Bitte beachten: Bei Verwendung der „Reproduktions„-Funktion wird keine Synchronisationsrate erzielt. \n4. Man kann die Alumni-Vereinigung zur Unterstützung und „Resonanz: Verschlingen der Berge„ nutzen, um die Herausforderungen einfacher zu meistern. \n5. Am zweiten Tag nach der Freischaltung des Levels wird der Wahnsinnsmodus für dieses Level freigeschaltet. Bei erfolgreichem Abschluss des Wahnsinnsmodus erhält man großzügige Belohnungen in Form von Aktivitätswährung. \n6. Bitte beachten: Der Wahnsinnsmodus verbraucht kein Menophin, kann nicht reproduziert werden, und nach dem ersten Abschluss gibt es keine weiteren Belohnungen in Form von Aktivitätswährung. \n\n<Title:Blütenknospenbonus>\n1. Schutzherren, die über bestimmte Erwecker oder Schicksalsräder verfügen (nicht erforderlich, um im Team zu sein), können zusätzliche Bonusabgaben (einschließlich Reproduktion) für die Belohnungen in den „Wildes Streben„-Levelaufgaben erhalten: \n· Erwecker „Blutkette: Helot„: Erwachen 0/1/2/3 und mehr, Bonus 20%/30%/40%/50% \n· SSR Schicksalsrad „Ertrinken in Blutrot„: Stapelposition 0/1/2/3 und mehr, Bonus 20%/30%/40%/50% \n· SR Schicksalsrad „Bis der Schneeberg schmilzt„: Stapelposition 0/1/2/3 und mehr, Bonus 20%/30%/40%/50% \n2. Der „Blütenknospenbonus„ verschiedener Erwecker oder Schicksalsräder wird kumulativ berechnet. \n3. Besonders: Die Belohnungen für den ersten Abschluss des Wahnsinnsmodus werden nicht vom „Blütenknospenbonus„ beeinflusst. \n\n<Title:Resonanz: Verschlingen der Berge>\n1. Schutzherren können durch das Erfüllen von Aktivitätsleistungen „Herz des Verschlingens„ erhalten. \n2. Durch den Verbrauch von „Herz des Verschlingens„ wird die „Resonanz: Verschlingen der Berge„ aktiviert, wodurch Schutzherren in dem Aktivitätsmodus „Wildes Streben„ stärker werden und die Herausforderungen leichter bewältigen können. \n\n<Title:Riesenmaul des Berges>\n1. „Riesenmaul des Berges„ hat insgesamt drei Austauschgeschäfte, deren Öffnungszeiten wie folgt sind: \n· „Verschlingende Ambitionen„: Öffnet am 19. Mai um 9 Uhr. \n· „Rachekampfgeist„: Öffnet am 21. Mai um 9 Uhr. \n· „Auferstehungshoffnung„: Öffnet am 23. Mai um 9 Uhr. \n2. Jeder Austausch verbraucht 750 „Eisige Blütenknospe„/„Silberfrostknospe„/„Sonnenblumenknospe„ und erhält zufällig fünf Belohnungsgegenstände aus dem Austauschgeschäft. \n3. Die Belohnungsgegenstände in jedem Austauschgeschäft sind in „besondere Gegenstände„ und „normale Gegenstände„ unterteilt. Beim Zurücksetzen können die verbleibenden Mengen der besonderen Gegenstände auf das Maximum zurückgesetzt werden, die spezifischen Regeln lauten: \n(1) Bei den ersten 2 Rücksetzungen: Wenn keine besonderen Gegenstände mehr vorhanden sind, kann der Schutzherr eine Rücksetzung wählen. Nach der Rücksetzung werden die verbleibenden Mengen der besonderen und normalen Gegenstände auf das Maximum zurückgesetzt; man kann auch weiterhin tauschen, wenn keine normalen Gegenstände mehr vorhanden sind, muss jedoch zurücksetzen, um weiter tauschen zu können. \n(2) Ab der 3. Rücksetzung: Eine Rücksetzung kann nur erfolgen, wenn keine normalen Gegenstände mehr vorhanden sind. Die Rücksetzung setzt die verbleibenden Mengen der normalen Gegenstände auf das Maximum zurück, besondere Gegenstände werden nicht mehr zurückgesetzt. \n4. Nach dem 9. Juni um 9:00 (GMT+8) werden die verbleibenden nicht getauschten „Blütenknospen„ im Verhältnis 1:40 gegen „Rosenskript„ zurückgewonnen. Schutzherren sollten ihre E-Mails beachten. \n\n<Title:Sondereinsatzdokument>\n1. Während der Aktion wird das „Sondereinsatzdokument: Aelwys' Rückkehrer„ kostenlos geöffnet. Nach dem Abschluss des „Sondereinsatzdokuments: Aelwys' Rückkehrer„ kann man in den Erreichungsbelohnungen die aktivitätsbegrenzte SR Schicksalsräder „Bis der Schneeberg schmilzt„ und weitere Belohnungen erhalten. Die Erreichungsbelohnungen sind nur während der Aktivität verfügbar, nach Ende der Aktivität können sie nicht mehr abgeschlossen oder abgerufen werden. \n2. Nach Ende der Aktion wird der Fortschritt der Untersuchung im „Sondereinsatzdokument: Aelwys' Rückkehrer„ beibehalten. Wenn das „Sondereinsatzdokument: Aelwys' Rückkehrer„ während der Aktivität nicht freigeschaltet wurde, kann es nach Ende der Aktivität weiterhin mit „Realitätsanfang„ × 7 freigeschaltet werden. \n3. Unabhängig davon, ob während der Aktivitätszeit oder nicht, nach dem Abschluss des „Sondereinsatzdokuments: Aelwys' Rückkehrer„ erhält man „Posse: Die Entschlossenheit der Berge„."
  },
  Activity_78791_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_79851_ActivityName = {
    Text = "Silberglanz-Aufbruch · Erste-Edition-Bonus"
  },
  Activity_79851_ActivityPlot = {
    Text = "Das silberne Licht segnet die Reise eines jeden neuen Geheimnisträgers mit aufrichtigen Wünschen. Möge der Silberschlüssel den Weg weisen. \n*Nach dem Kauf kann es im Bereich „Materialien – Verbrauchsgüter\" verwendet werden."
  },
  Activity_80163_ActivityName = {
    Text = "Spaltungsopfer·Überdimensional"
  },
  Activity_80163_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des Events „Spaltungsopfer·Überdimensional\" können Schutzherren voreingestellte Systemteams mit „24\" verwenden, um bestimmte Level unbegrenzt oft zu spielen.\nBeim Spielen der Event-Level können keine Änderungen an den Erweckten Körpern in der Teamaufstellung vorgenommen werden.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss einer Level-Herausforderung können Probebelohnungen in der Event-Oberfläche abgeholt werden."
  },
  Activity_80164_ActivityName = {
    Text = "Spaltungsopfer · Fleisch"
  },
  Activity_80164_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des Events „Spaltungsopfer · Fleisch\" können Schutzherren voreingestellte Systemteams mit „24\" verwenden, um bestimmte Level unbegrenzt oft zu spielen.\nBeim Spielen der Event-Level können keine Änderungen an den Erweckten Körpern in der Teamaufstellung vorgenommen werden.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss einer Level-Herausforderung können Probebelohnungen in der Event-Oberfläche abgeholt werden."
  },
  Activity_80165_ActivityName = {
    Text = "Spaltungsopfer·Tiefe See"
  },
  Activity_80165_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des Events „Spaltungsopfer·Tiefe See\" können Schutzherren voreingestellte Systemteams mit „24\" verwenden, um bestimmte Level unbegrenzt oft zu spielen.\nBeim Spielen der Event-Level können keine Änderungen an den Erweckten Körpern in der Teamaufstellung vorgenommen werden.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss einer Level-Herausforderung können Probebelohnungen in der Event-Oberfläche abgeholt werden."
  },
  Activity_80166_ActivityName = {
    Text = "Spaltungsopfer·Chaos"
  },
  Activity_80166_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des „Spaltungsopfer·Chaos\"-Events können Schutzherren voreingestellte Systemteams mit „24\" verwenden, um bestimmte Level unbegrenzt zu erleben.\nBeim Spielen der Event-Level können keine Änderungen an den Erweckten Körpern in der Teamaufstellung vorgenommen werden.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss einer Level-Herausforderung können Probebelohnungen in der Event-Oberfläche abgeholt werden."
  },
  Activity_80167_ActivityName = {
    Text = "Seelensammlerin"
  },
  Activity_80167_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des „Seelensammlerin\"-Events können Schutzherren voreingestellte Systemteams mit Helot: Kette verwenden, um bestimmte Level unbegrenzt zu erleben.\nBeim Erleben der Event-Level sind Änderungen an den Erweckten Körpern in der Teamaufstellung nicht erlaubt.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss der Level-Herausforderung können Spieler Probebelohnungen in der Event-Oberfläche abholen."
  },
  Activity_80311_ActivityName = {
    Text = "Erinnerungsgeschenk der Reise · Sternenkapitel II"
  },
  Activity_80311_ActivityPlot = {
    Text = "Eine Erinnerung archiviert, eine Reise in die Vergangenheit. Denke daran, Respekt zu zollen"
  },
  Activity_80312_ActivityName = {
    Text = "Sanatorium-Reise"
  },
  Activity_80312_ActivityTips = {
    Text = "Aktivitätsregeln: \n1. Geheimnisträger können nach Abschluss der vorgegebenen Reiseaufgaben im „Erholungsreise“-Modus Belohnungen erhalten. \n2. Der „Erholungsreise“-Modus ist dauerhaft verfügbar. \n3. Nachdem der „Erweiterte Reise“-Modus freigeschaltet wurde, erhält man zusätzliche Belohnungen, nachdem die Aufgaben abgeschlossen wurden. \n4. Bitte beachten: Der im Rahmen dieser Aktivität freigeschaltete „Erweiterte Reise“-Modus ist nur innerhalb dieser Aktivität gültig. Bitte geht verantwortungsvoll mit euren Ausgaben um."
  },
  Activity_81019_ActivityName = {
    Text = "Aufräumen der seltsamen Reise"
  },
  Activity_81019_ActivityPlot = {
    Text = "Wer schlängelt sich durch das traumhafte Kardas und räumt das Chaos für den Meister auf? \nDas ist Karen～ Das ist Karen! \nDie Auflösung aufräumen～ den Traum lüften～ die Dimension desinfizieren～ alles sauber machen～ \nSchließlich bin ich, Karen, wenn es ums Putzen geht, ein Profi! \nMöchte der Meister es mal versuchen? Karen wird dem Meister alles über das Putzen ohne Vorbehalt beibringen!"
  },
  Activity_81019_ActivityTips = {
    Text = "<Title:Event-Übersicht>\n1. Während des Events können Geheimnisträger an der „Reinigungsfortschritt„ teilnehmen und „Reinigungswerkzeuge„ erhalten.\n2. Wenn eine bestimmte Anzahl an „Reinigungswerkzeugen„ gesammelt wurde, können im „Staubentfernungszulage„ großzügige Belohnungen abgeholt werden, darunter das exklusive Avatar „Meister der Reinigung„, Silber, Unbefleckter Kern, Edelsteinbruchstücke usw.\n\n<Title: Reinigungsfortschritt>\n1. Im „Reinigungsfortschritt„ gibt es mehrere Arten von Reinigungsaufgaben. Geheimnisträger können durch Abschließen dieser Aufgaben „Reinigungswerkzeuge„ erhalten. Wenn alle Arten von Reinigungsaufgaben täglich abgeschlossen wurden, gibt es zusätzlich eine Belohnung!\n2. Während des Events wird bei jedem ersten Abschließen einer Reinigungsaufgabe eine verborgene Geschichte abgespielt.\n3. Der „Reinigungsfortschritt„ wird täglich um 9:00 Uhr (GMT+8) während des Events zurückgesetzt.\n\n<Title: Staubentfernungszulage>\n1. Geheimnisträger können entsprechende Belohnungen erhalten, indem sie „Reinigungswerkzeuge„ sammeln. Bei Erreichen von jeweils 1000 „Reinigungswerkzeugen„ können wertvolle Materialbelohnungen erhalten werden. Bei Erreichen von insgesamt 10000 „Reinigungswerkzeugen„ kann das exklusive Avatar „Meister der Reinigung„ aus der Event-Reihe „Reise zum Reinigen„ erhalten werden.\n\n<Title:Danke von Karen>\nWährend des Events können Geheimnisträger im „Danke von Karen„ einchecken, um die Dankesbelohnung von Karen für die Geheimnisträger zu erhalten!\n\n<Title:Event-Zeitraum>\nDieses Event ist nur vom 28. April 9:00 Uhr bis 12. Mai 9:00 Uhr (GMT+8) verfügbar. Nach dem 12. Mai 9:00 Uhr (GMT+8) endet das Event. Bitte vergesst nicht, die Belohnungen aus dem „Staubentfernungszulage„ abzuholen!"
  },
  Activity_81019_BannerText = {
    Text = "Zeitlich begrenztes Sonderereignis!"
  },
  Activity_81178_ActivityName = {
    Text = "Im Sturm wankend"
  },
  Activity_81178_ActivityPlot = {
    Text = "Starker Regen prasselte schräg aus dem grauen Himmel und ließ die Meeresoberfläche klatschend aufschäumen. \nUnbarmherzige Blitze zuckten wild und grollten donnernd, als würden sie die Ankunft unermesslichen Schreckens unter der Meeresoberfläche verkünden. \nDie majestätische Nautilus wirkte wie ein unsicheres Kleinkind, das im Sturm schwankte, und zerbrechlich im tobenden Meer wankte. \nNiemand wusste, welches Schicksal ihn erwartete, genauso wie die Menschen erst erkennen, wie unbedeutend sie sind, wenn das unberechenbare Meer seinen Zorn offenbart."
  },
  Activity_81178_ActivityStageEndContent = {
    Text = "Die Aktivität ist beendet. Derzeit kann nur an der Aktion „Matrosenschatz\" teilgenommen werden."
  },
  Activity_81178_ActivityTips = {
    Text = "<Title:Aktivitätsübersicht>\nWährend der Aktivität können Hüter durch die zeitlich begrenzten Spielmodi „Verloren in der Tiefsee„ und „Erreichungsbelohnung„ die Aktivitätswährung „Signalflagge„ sammeln. Die „Signalflagge„ kann in den „Besatzungsschätzen„ gegen Belohnungen eingelöst werden, einschließlich des limitierten SR-Schicksalsrades „Seenavigator„, Lumenkern, Unbefleckter Kern, Weisheitsstein Splitter, Mimetische Kristall und mehr.\n\n<Title:Verloren in der Tiefsee>\n1. „Verloren in der Tiefsee„ umfasst 9 Materiallevels, die ohne Erkundung direkt im Kampf absolviert werden können, wobei täglich 1 Level geöffnet wird.\n2. Jede Herausforderung verbraucht „Menophin„ × 120, und bei erfolgreichem Abschluss erhält man Material zur Förderung und Aktivitätswährung.\n3. Nach Abschluss eines Levels wird die „Reproduktions„-Funktion für dieses Level freigeschaltet. Bitte beachten: Bei Verwendung der „Reproduktions„-Funktion kann keine Synchro-Rate erzielt werden.\n4. Es kann eine Alumni-Hilfe in Anspruch genommen werden, um das Durchspielen zu erleichtern.\n\n<Title:Signalflagge-Boni>\n1. Hüter, die bestimmte Erwecker oder Schicksalsräder besitzen (keine Aufstellung erforderlich), können die Belohnung der „Signalflagge„ aus den Aufgaben von „Verloren in der Tiefsee„ mit zusätzlichen Fallenboni (einschließlich Reproduktion) erhalten. Die genauen Boni sind wie folgt:\n· Erwecker „Corposant„: Erwachen 0/1/2/3 und höher, Bonus 20%/30%/40%/50%\n· SSR-Schicksalsrad „Flammengebundener Navigator„: Stapelposition 0/1/2/3 und höher, Bonus 20%/30%/40%/50%\n· SR-Schicksalsrad „Seenavigator„: Stapelposition 0/1/2/3 und höher, Bonus 20%/30%/40%/50%\n2. Die „Signalflaggenboni„ verschiedener Erwecker oder Schicksalsräder werden additiv berechnet.\n3. Besonders die ersten Herausforderungen im Wahnsinnsmodus werden nicht von den oben genannten Boni beeinflusst.\n\n<Title:Besatzungsschätze>\n1. Jede „Abgabe von Flaggen„ verbraucht 750 „Signalflaggen„ und gewährt zufällig fünf Gegenstände aus den „Besatzungsschätzen„ als Belohnung.\n2. Die Belohnungen aus den „Besatzungsschätzen„ sind in „Spezielle Gegenstände„ und „Normale Gegenstände„ unterteilt. Bei einer Rücksetzung kann die verbleibende Anzahl an speziellen Gegenständen auf das Maximum zurückgesetzt werden. Die genauen Regeln sind:\n(1)Bei den ersten 5 Rücksetzungen: Wenn keine speziellen Gegenstände mehr vorhanden sind, kann der Hüter die Rücksetzung wählen. Nach der Rücksetzung werden die verbleibenden Mengen von speziellen und normalen Gegenständen auf das Maximum zurückgesetzt; es kann auch gewählt werden, weiterhin zu tauschen. Wenn auch keine normalen Gegenstände mehr vorhanden sind, ist eine Rücksetzung erforderlich, um weiter zu tauschen.\n(2)Ab der 6. Rücksetzung: Eine Rücksetzung kann nur erfolgen, wenn keine normalen Gegenstände mehr vorhanden sind. Die Rücksetzung wird die verbleibende Anzahl der normalen Gegenstände auf das Maximum zurücksetzen, spezielle Gegenstände werden nicht mehr zurückgesetzt.\n\n<Title:Aktivitätszeit>\n1. 5. Mai 9:00 - 19. Mai 9:00 (GMT+8), alle Inhalte in der Aktivitätsübersicht können teilnehmen.\n2. 19. Mai 9:00 - 26. Mai 9:00 (GMT+8), nur „Besatzungsschätze„ und „Erreichungsbelohnung„ bleiben erhalten, andere Inhalte sind beendet und können nicht mehr teilnehmen.\n3. Nach dem 26. Mai 9:00 (GMT+8) werden die verbleibenden, nicht eingelösten „Signalflaggen„ im Verhältnis 1:40 gegen „Rosenskript„ zurückgenommen. Bitte überprüfen Sie Ihr E-Mail-Postfach, Hüter."
  },
  Activity_81178_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_81179_ActivityName = {
    Text = "Letzte Navigation"
  },
  Activity_81771_ActivityName = {
    Text = "Blick auf das göttliche Reich und seinen Schatten"
  },
  Activity_81771_ActivityPlot = {
    Text = "Niemand hat das göttliche Licht des Göttlichen Reiches gesehen, aber aus den zufällig enthüllten Wahrheiten können die Menschen den Schatten des Göttlichen Reiches wahrnehmen.\nEs ist dort, war immer dort, und unzählige Fromme werden es wirklich erscheinen lassen.\nEgal welche schweren Sünden dafür bezahlt werden müssen."
  },
  Activity_81771_ActivityStageEndContent = {
    Text = "Event beendet"
  },
  Activity_81771_ActivityTips = {
    Text = "<Title:Unruhige Gezeiten>\n·„Unruhige Gezeiten„umfasst 7 Ebenen. Am ersten Tag der Veranstaltung sind die ersten 3 Ebenen freigeschaltet. Danach wird alle 3 Tage eine weitere Ebene freigeschaltet. Jede Ebene bietet unterschiedliche großzügige Belohnungen!\n·Jeder Art von «Unruhige Gezeiten» gibt es viele Gruppen. Sobald eine Gruppe dieser Art von einem Wächter besiegt wurde, verringert sich die Anzahl der Gruppen dieser Art um 1. Wenn alle Gruppen einer bestimmten Art «Unruhige Gezeiten» vernichtet wurden, wird die entsprechende Ebene geschlossen und kann nicht erneut herausgefordert werden.\n·Jeder Wächter kann täglich maximal 20-mal «Unruhige Gezeiten»-Gruppen abwehren. Während der Veranstaltung wird die Anzahl täglich um 9:00 Uhr (GMT+8) zurückgesetzt.\n·Jede Ebene bietet unterschiedliche Schöpfungen, die dir mächtige Boni gewähren werden.\n·Für jede Ebene muss ein Verbündeter ausgewählt werden. Während der gesamten Veranstaltung kann jeder gegenseitig befreundete Wächter dir nur einmal als Verbündeter helfen.\n·Ein Wächter muss mindestens den Abschluss der Untersuchungsmission 2-9 erreicht haben, um an dieser Veranstaltung teilnehmen zu können.\n\n<Title:Level-Ausgleich>\n·In «Die Schatten des göttlichen Reiches: Unruhige Gezeiten» gibt es einen Level-Ausgleich, damit alle Wächter gemeinsam die Invasion abwehren können!\nDie Regeln des Level-Ausgleichs sind wie folgt:\n ·In der Untersuchungsmannschaft werden erwachte Wesen, deren Level unter 60 liegt, in dieser Herausforderung auf Level 60 aufgestockt.\n·In der Untersuchungsmannschaft werden erwachte Wesen, deren Fähigkeitslevel unter 5 liegt, in dieser Herausforderung auf Level 5 aufgestockt.\n·In der Untersuchungsmannschaft werden erwachte Wesen, deren «Omen des Wahnsinns» unter Stufe 6 liegt, in dieser Herausforderung auf Stufe 6 aufgestockt.\n·In der Untersuchungsmannschaft werden erwachte Wesen, deren «Seelenschmiede-Begabung» unter Stufe 5 liegt, in dieser Herausforderung auf Stufe 5 aufgestockt.\n ·Falls der Level des Wächters unter 60 liegt, wird er in dieser Herausforderung auf Level 60 aufgestockt.\n\n<Title:Zeitbegrenzte Aufgabe>\n·Während der Veranstaltung, wenn du insgesamt 30-mal «Unruhige Gezeiten» abwehrst, kannst du die zeitbegrenzte Aufgabe abschließen und «Einfacher Zierkleid-Design-Gutschein (1. Phase)» *1 erhalten!\n·Vom 26. Mai 9:00 bis 9. Juni 9:00 (GMT+8) kannst du im «Laden: Zierkleid-Bestellung» mit dem «Einfachen Zierkleid-Design-Gutschein (1. Phase)» ein schlichtes Zierkleid eintauschen.\n·Weitere Informationen darüber, wie du den «Einfachen Zierkleid-Design-Gutschein (1. Phase)» erhalten kannst, findest du in der Community und den Bekanntmachungen."
  },
  Activity_81771_BannerText = {
    Text = "Zeitlich begrenztes Sonderereignis!"
  },
  Activity_83305_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_83306_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_83307_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_83308_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_83309_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_83310_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_83311_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_83312_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_83313_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_83314_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_83315_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_83316_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_83317_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_83318_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_83319_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_83320_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_83321_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_83322_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_83323_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_83324_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_83325_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_83326_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_83327_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_83328_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_83329_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_83330_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_83331_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_83332_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_83333_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_83334_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_83335_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_83336_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_83337_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_83338_ActivityName = {
    Text = "Schmelzende Abgrund"
  },
  Activity_84175_ActivityName = {
    Text = "Rhythmus-Reise"
  },
  Activity_84175_ActivityTips = {
    Text = "Ereignisregeln:\n1. Schließe festgelegte Aufgaben ab, um Belohnungen in der Rekursiven Chronik einzufordern.\n2. Die Aufgaben sind in Gruppen unterteilt; nach Beginn des Ereignisses wird täglich eine Gruppe freigeschaltet.\n3. Das Freischalten der Pilgerreise Aufzeichnungen gewährt zusätzliche Belohnungen für das Abschließen von Aufgaben.\n4. Hinweis: Die aktivierten Pilgerreise Aufzeichnungen sind nur für dieses eine Archive-Ereignis gültig."
  },
  Activity_84176_ActivityName = {
    Text = "Zeitfessel-Reisebericht"
  },
  Activity_84176_ActivityTips = {
    Text = "Ereignisregeln:\n1. Schließe festgelegte Aufgaben ab, um Belohnungen in der Zeitlichen Reise einzufordern.\n2. Die Aufgaben sind in Gruppen unterteilt; nach Beginn des Ereignisses wird täglich eine Gruppe freigeschaltet.\n3. Das Freischalten der Fortgeschrittenen Chronik gewährt zusätzliche Belohnungen für das Abschließen von Aufgaben.\n4. Hinweis: Die aktivierte Fortgeschrittene Chronik ist nur für dieses eine Archive-Ereignis gültig."
  },
  Activity_89008_ActivityName = {
    Text = "Nachhallende Dimensionen der Verfolgung"
  },
  Activity_89008_ActivityPlot = {
    Text = "Sie hat unzählige Dimensionen durchquert, unzählige Welten, und unzählige Hoffnungen und Verzweiflungen erlebt, doch sie wird niemals aufhören. Denn sie weiß genau, wo ihr Ziel liegt — wo immer du bist."
  },
  Activity_89008_ActivityTips = {
    Text = "<Title:Übersicht>\n1. Während des Events können Geheimnisträger täglich nach dem Login im „Durch die Dimensionen geführt \" ihre Tagesanmeldebelohnung erhalten.\n2. Die Belohnungen werden nacheinander freigeschaltet, basierend auf der kumulierten Anmeldeanzahl des Geheimnisträgers. Die Tagesanmeldebelohnung wird täglich um 9:00 Uhr(GMT+8) aktualisiert.\n\n<Title:Zeitbegrenzte Aufgabe>\nWährend des Events erhältst du durch insgesamt 7 Tage Anmelden die zeitbegrenzte Aufgabe abgeschlossen und erhältst einen „Einfachen Phantasiekleidervoucher(Teil 1)\"*1!\nVom 26. Mai 9:00 Uhr bis 9. Juni 9:00 Uhr(GMT+8) kannst du im „Laden: Fantasiekostüm-Bestellung \" den „Einfachen Phantasiekleidervoucher(Teil 1)\" gegen schlichte Fantasiekostüme einlösen.\nWeitere Möglichkeiten, den „Einfachen Phantasiekleidervoucher(Teil 1)\" zu erhalten, findest du in der Community und in den Bekanntmachungen."
  },
  Activity_89008_BannerText = {
    Text = "Anmeldung für viele reine Kerne"
  },
  Activity_89576_ActivityName = {
    Text = "Möge die Hoffnung erneut keimen"
  },
  Activity_89576_ActivityPlot = {
    Text = "Tägliches Einloggen belohnt mit dem limitierten SSR-Schicksalsrad „Wiedergeburt im Staub der Vernichtung“, insgesamt 16 Mal!"
  },
  Activity_89576_ActivityTips = {
    Text = "<Title:Einleitung>\nDie Welt zerbricht. In einer solchen Welt ist Verzweiflung normal, ist Schmerz normal. Ich muss mich daran gewöhnen. Aber... es gibt immer noch Wärme, die in meinem Herzen lauert und darauf wartet, aus meinem Brustkorb hervorzubrechen.\n\n<Title:Aktivitätsregeln>\n· Während der Aktivitätsdauer kann der Geheimnisträger nach täglichem Login im Bereich “Möge die Hoffnung erneut keimen“ das limitierte SSR-Schicksalsrad “Wiedergeburt im Staub der Vernichtung“ erhalten, insgesamt 16 Mal.\n· Die Belohnungen werden entsprechend der kumulierten Anmeldezeit des Geheimnisträgers freigeschaltet. Die Tagesbelohnung wird um 9:00 Uhr (GMT+8) aktualisiert."
  },
  Activity_89576_BannerText = {
    Text = "Kostenloses limitiertes SSR–Schicksrad"
  },
  Activity_89729_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_89730_ActivityName = {
    Text = "Spiegelbild-Gefangener"
  },
  Activity_89730_ActivityPlot = {
    Text = "Vogel, Vogel, warum sind deine Fußfesseln gebrochen?\nVogel, Vogel, warum rufst du so einsam am Himmel?\nBefreie dich von den Dornen, entfliehe dem Käfig – mit ausgebreiteten Flügeln fliegst du über endlose Wüsten, doch dein trauriger Ruf hört niemals auf. Wer ist eigentlich der treue Gefährte, nach dem du suchst? Wo ist eigentlich die wahre Heimat, die du suchst?"
  },
  Activity_89730_ActivityStageEndContent = {
    Text = "Die Aktivität ist beendet. Derzeit kann nur an der „Wissensgier“-Aktion teilgenommen werden."
  },
  Activity_89730_ActivityTips = {
    Text = "<Title:Aktivitätsvorstellung>\n1. Während der Aktivität können Geheimnisträger durch die zeitlich begrenzten Spielmodi „Himmelssprung \", „Traumfahrt\" und „Erreichungsbelohnung \" die Aktivitätswährung „Common Sense Buch\", „Mathematikbuch \" und „Literaturbuch\" sammeln. Die „Common Sense Buch \", „Mathematikbuch\" und „Literaturbuch \" können im „Wissensdurst\" gegen Waren eingetauscht werden, einschließlich der aktivitätsbegrenzten SR Schicksrad „Einsame Feder \", Lumenkern, Unbefleckter Kern usw. \n2. Während der Aktivität ist „Abweichende Traumwelt: Jenseits des Horizonts·Oben\" zeitlich kostenlos freigeschaltet. Wenn die Aktivitätsachievements abgeschlossen werden, kann auch das aktivitätsbegrenzte Profilbild „Im Namen des Silbernen Schlüssels: Castor \" erhalten werden!\n\n<Title:Aktivitätszeit>\n1. 2. Juni 9:00 - 16. Juni 9:00(GMT+8), alle Spielmodi sind verfügbar. \n2. 16. Juni 9:00 - 23. Juni 9:00(GMT+8), nur „Wissensdurst\" und Erreichungsbelohnung können teilnehmen. \n\n<Title:Himmelssprung>\n1. „Himmelssprung \" besteht aus 7 Levels, jeden Tag wird automatisch 1 Level freigeschaltet. \n2. Jede Herausforderung verbraucht „Menophin\" × 120, bei erfolgreicher Herausforderung erhält man die Aktivitätswährung. \n3. Nach dem Abschluss eines Levels wird die „Reproduktions \"-Funktion für dieses Level freigeschaltet. Bitte beachten: Bei Verwendung der „Reproduktions\"-Funktion kann die Synchronisationsrate nicht erhalten werden. \n4. Es kann die Unterstützung von Ehemaligen genutzt werden, um die Levels leichter zu meistern. \n\n<Title:Wissensdurst>\n„Wissensdurst \" hat insgesamt drei Geschäfte, die Öffnungszeiten sind wie folgt: \n· „Allgemeine Wahlfächer\": 2. Juni 9 Uhr. \n· „Wahlfach Wissenschaft \": 4. Juni 9 Uhr. \n· „Literaturwahlfach\": 6. Juni 9 Uhr. \nIm Geschäft können Waren direkt ausgewählt und gekauft werden. \n\n<Title:Aktivitätsbonus>\n1. Geheimnisträger, die über bestimmte Erwecker oder Schicksrad verfügen(nicht erforderlich, um im Team zu sein), können die Belohnungen in den „Himmelssprung \"-Levelaufgaben, die „Common Sense Buch\", „Mathematikbuch \" und „Literaturbuch\" enthalten, mit zusätzlichen Drops verbessern. Die genauen Boni sind wie folgt: \n· Erwecker „Castor \": Erwachen 0/1/2/3 und mehr, Bonus 20%/30%/40%/50%. \n· SSR Schicksrad „Unerträgliche Freiheit\": Stapelposition 0/1/2/3 und mehr, Bonus 20%/30%/40%/50%. \n· SR Schicksrad „Einsame Feder \": Stapelposition 0/1/2/3 und mehr, Bonus 20%/30%/40%/50%. \n2. Die „Aktivitätsboni\" verschiedener Erwecker oder Schicksräder werden kumulativ berechnet. \n3. Besonders, die Belohnungen für die Erstdurchführung der Wahnsinnsmodus-Herausforderung werden nicht von den „Aktivitätsboni \" beeinflusst. \n\n<Title:Traumfahrt>\n1. Stündlich automatisch 60 „Common Sense Buch\" erhalten, maximal für 25 Stunden speichern. \n\n<Title:Abweichende Traumwelt>\n1. Während der Aktivität kann „Abweichende Traumwelt: Jenseits des Horizonts·Oben \" kostenlos freigeschaltet werden. \n2. Nach Ende der Aktivität bleibt der Fortschritt in „Abweichende Traumwelt: Jenseits des Horizonts·Oben\" erhalten, und nach Abschluss der während der Aktivität nicht abgeschlossenen Ermittlungsereignisse können die gleichen Ermittlungsbelohnungen wie während der Aktivität erhalten werden. Wenn „Abweichende Traumwelt: Jenseits des Horizonts·Oben \" während der Aktivität nicht freigeschaltet wurde, kann es nach Ende der Aktivität weiterhin mit „Realitätsanfang\" × 7 freigeschaltet werden. \n3. Unabhängig davon, ob während der Aktivität oder nicht, kann man nach dem Abschluss von „Abweichende Traumwelt: Jenseits des Horizonts·Oben \" die „Posse: Fehlanordnung des Schicksals\" erhalten."
  },
  Activity_89730_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_89899_ActivityName = {
    Text = "Phantasma-Robe nähen"
  },
  Activity_89899_ActivityTips = {
    Text = "<Title:Aktivitätsvorstellung>\n1. Während der Aktivität können Geheimnisträger “Phantasma-Einzellinsen“ verwenden, um Ziehungen durchzuführen. Die benötigte Anzahl an “Phantasma-Einzellinsen“ erhöht sich bei jeder Ziehung.\n2. Die Phantasma-Robe des Silbernen Zentrums kann ab der 5. Ziehung mit einer bestimmten Wahrscheinlichkeit erhalten werden. Bei Abschluss von 10 Ziehungen erhält man garantiert die aktuelle Phantasma-Robe des Silbernen Zentrums.\n3. Sollten nach Ende der Aktivität noch “Phantasma-Einzellinsen“ übrig sein, werden diese automatisch in Quellflüssigkeit umgewandelt."
  },
  Activity_89899_BannerText = {
    Text = "Verlosungsaktion zeitlich begrenzt verfügbar!"
  },
  Activity_90052_ActivityName = {
    Text = "Korruptes Gehirn"
  },
  Activity_90052_ActivityTips = {
    Text = "<Title:Aktivitätsregeln>\n· Während der „Verdorbener Kopf“-Aktivität können Hüter ein vordefiniertes Team mit „Schmelze·Doree“ unbegrenzt oft verwenden, um die festgelegten Ebenen zu spielen.\n· Während des Spielens der Aktivitätsebenen kann die erwachte Entität in der Teamzusammensetzung nicht geändert werden.\n<Title:Aktivitätsbelohnung>\n· Nachdem die Ebene zum ersten Mal erfolgreich abgeschlossen wurde, kann im Aktivitätsinterface eine Probierbelohnung abgeholt werden."
  },
  Activity_90493_ActivityName = {
    Text = "Kampftraining"
  },
  Activity_90493_ActivityTips = {
    Text = "Aktionsregeln:\n1. Geheimnisträger können in den entsprechenden Levels die relevanten Kampfinhalte lernen und üben.\n2. Wenn die Geheimnisträger die entsprechenden praktischen Lehrlevel abgeschlossen haben, können sie im „Praktischen Unterricht\" Belohnungen erhalten."
  },
  Activity_90861_ActivityName = {
    Text = "Konjugierter Lebensweg"
  },
  Activity_90861_ActivityTips = {
    Text = "<Title: Konjugierter Lebensweg>\n·Diese zeitlich begrenzte Reise enthält 8 Geschenkpacks, von denen das erste kostenlos erhältlich ist. Die Geschenkpacks 2-8 können erst nach dem Kauf von „Konjugierter Lebensweg\" abgeholt werden. \n·Nach dem Kauf von „Konjugierter Lebensweg\" kann die Belohnung des 2. Geschenkpacks sofort abgeholt werden; die nachfolgenden Geschenkpacks müssen jeweils eine gewisse Zeit abgewartet werden, bevor sie abgeholt werden können. \n·Wer „Konjugierter Lebensweg\" vor dem 20. April um 9:00 Uhr kauft, erhält zusätzlich die Belohnung: exklusives Profilbild „Schicksalsweber\" und „Einladung des Unstofflichen\" ×10! Nach dem 20. April um 9:00 Uhr sind keine zeitlich begrenzten exklusiven Belohnungen mehr erhältlich. \n·Nach dem Kauf wird die Dauer dieser zeitlich begrenzten Reise auf dauerhaft geändert, und am nächsten Tag nach dem Abholen aller Geschenkpacks wird die Veranstaltung geschlossen. \n·Der Kauf von „Konjugierter Lebensweg\" ist zeitlich begrenzt; nach Ablauf der Frist kann er nicht mehr gekauft werden. Bitte erwerben Sie nach eigenem Ermessen vor dem 18. Mai um 9:00 Uhr."
  },
  Activity_90861_BannerText = {
    Text = "Spezielle Reiseaktivität zeitlich begrenzt geöffnet!"
  },
  Activity_90863_ActivityName = {
    Text = "Tausend Wünsche"
  },
  Activity_90863_ActivityTips = {
    Text = "<Title:Tausend Wünsche>\nDieses Archive-Event enthält 8 Geschenkpakete; das erste Geschenkpaket kann kostenlos eingefordert werden.\nNach dem Kauf von „Tausend Wünsche\" kannst du sofort das 2. Geschenkpaket einfordern und die Pakete 3–8 nach bestimmten Wartezeiten freischalten.\nKauf vor dem 24. August um 9:00 Uhr, um zusätzlich den exklusiven Avatar „Täuschung in Bewegung\" und „Einladung des Unstofflichen\" ×10 zu erhalten!\nKäufe nach diesem Zeitpunkt beinhalten diese zeitlich begrenzten exklusiven Belohnungen nicht. „Tausend Wünsche\" ist nur für begrenzte Zeit verfügbar; bitte schließe deinen Kauf vor dem 21. September um 9:00 Uhr ab. Nach dem Kauf wird die Endzeit des Archive-Events auf den 28. September um 9:00 Uhr verlängert, sodass alle Hüter ausreichend Zeit haben, ihre Belohnungen einzufordern!"
  },
  Activity_90863_BannerText = {
    Text = "Spezielle Reiseaktivität zeitlich begrenzt geöffnet!"
  },
  Activity_90864_ActivityName = {
    Text = "Gartenklage · Endreise"
  },
  Activity_90864_ActivityTips = {
    Text = "<Title:Ossuariums-Antiphon: Zeitlich begrenzte Reise>\nDiese zeitlich begrenzte Reise enthält 8 Pakete. Das erste Paket kann direkt kostenlos abgeholt werden. Die Pakete 2 bis 8 können erst nach dem Kauf der „Ossuariums-Antiphon: Zeitlich begrenzte Reise„ abgeholt werden.\nNach dem Kauf der „Ossuariums-Antiphon: Zeitlich begrenzte Reise„ kann das zweite Paket sofort als Belohnung abgeholt werden; die nachfolgenden Pakete können erst nach Ablauf einer bestimmten Wartezeit jeweils abgeholt werden.\nWer bis zum 21. Juli um 9:00 Uhr (GMT+8) kauft, erhält das exklusive Profilbild „Der hungrige Blick der ewigen Nacht„ und „Einladung des Namenlosen„ ×10! Ab dem 21. Juli um 9:00 Uhr gibt es keine zeitlich begrenzten exklusiven Belohnungen mehr.\nVerfügbar bis: 18. August um 9:00 Uhr (GMT+8)."
  },
  Activity_90865_ActivityName = {
    Text = "Vorübergehender Text"
  },
  Activity_90865_ActivityTips = {
    Text = "<Title:Kindsbewegung des Abgrundmeeres: Zeitlich begrenzte Reise>\nDiese zeitlich begrenzte Reise enthält insgesamt 8 Pakete. Das erste Paket kann direkt kostenlos abgeholt werden.\nDie Pakete 2-8 können erst nach dem Kauf von „Kindsbewegung des Abgrundmeeres: Zeitlich begrenzte Reise„ abgeholt werden.\nNach dem Kauf erhältst du sofort die Belohnung des zweiten Pakets. Für die nachfolgenden Pakete müssen jeweils bestimmte Wartezeiten abgewartet werden, bevor sie abgeholt werden können.\nExklusiver Bonus: Kaufe vor dem 17. November um 9:00 Uhr, um den Avatar „Klagelied der Tiefsee„ und 10 „Einladung des Unstofflichen„-Gegenstände zu erhalten. Dieses Angebot ist limitiert und nach Ablauf der Frist nicht mehr verfügbar.\nBitte beachte: Der Kauf von „Kindsbewegung des Abgrundmeeres: Zeitlich begrenzte Reise„ ist zeitlich begrenzt und nach dem 15. Dezember um 9:00 Uhr nicht mehr möglich."
  },
  Activity_91026_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_91027_ActivityName = {
    Text = "Große Eroberung"
  },
  Activity_91027_ActivityPlot = {
    Text = "Eine großartige Ära mag letztendlich vergehen, doch der Wille der tapferen Krieger wird niemals sterben. \nGrabsteine können sie nicht begraben, Ketten können sie nicht bezwingen. \nWenn eine neue Reise beginnt und köstliches gegrilltes Fleisch am Ende des Eroberungsweges winkt, stürmen die Krieger vorwärts und nehmen die ehrenvollen Beutegaben an sich. \nLasst uns für diesen unsterblichen Mut, für dieses heilige Imperium singen! \nRom! Rom!"
  },
  Activity_91027_ActivityStageEndContent = {
    Text = "Die Aktivität ist beendet. An derzeit kann man nur noch an “Geschenk darbringen“ teilnehmen."
  },
  Activity_91027_ActivityTips = {
    Text = "<Title:Event-Übersicht>\n1. Während der Aktivität können Geheimnisträger durch das zeitlich begrenzte Gameplay „Heilige Jagd \" die Aktivitätswährung „Lecker Leonisches Barbecue\" sammeln. „Lecker Leonisches Barbecue \" kann im „Tribut darbieten\" verwendet werden, um Waren wie Lumenkern, Unbefleckter Kern usw. zu kaufen.\n2. Während der Aktivität ist „Abweichende Traumwelt: Küchen erobern \" zeitlich begrenzt kostenlos freigeschaltet.\n\n<Title:Aktivitätszeit>\n1. 30. Juni 9:00 - 21. Juli 9:00(GMT+8), alle Aktivitäten können teilnehmen.\n2. 21. Juli 9:00 - 28. Juli 9:00(GMT+8), nur „Tribut darbieten\" und Erreichungsbelohnung sind verfügbar.\n\n<Title:Heilige Jagd>\n1. „Heilige Jagd \" umfasst 5 Level, die alle 2 Tage automatisch freigeschaltet werden.\n2. Jede Herausforderung verbraucht „Menophin\" × 120, bei erfolgreicher Herausforderung erhält man die Aktivitätswährung.\n3. Nach Abschluss eines Levels wird die „Reproduktion \"-Funktion für dieses Level freigeschaltet. Bitte beachten Sie: Bei Verwendung der „Reproduktion\"-Funktion kann die Synchro-Rate nicht erlangt werden.\n4. Es kann Unterstützung durch den Alumni-Verein genutzt werden, um die Level leichter zu bestehen.\n\n<Title:Tribut darbieten>\nIm „Tribut darbieten \"-Geschäft kann die Aktivitätswährung „Lecker Leonisches Barbecue\" verwendet werden, um Waren direkt auszuwählen und zu kaufen.\n\n<Title:Abweichende Traumwelt>\n1. Während der Aktivität kann „Abweichende Traumwelt: Küchen erobern \" kostenlos freigeschaltet werden.\n2. Nach Ende der Aktivität bleibt der Fortschritt der Ermittlung von „Abweichende Traumwelt: Küchen erobern\" erhalten. Auch nach Abschluss der während der Aktivität nicht abgeschlossenen Ermittlungsereignisse können die gleichen Ermittlungspreise wie während der Aktivität erhalten werden. Wenn „Abweichende Traumwelt: Küchen erobern \" während der Aktivität nicht freigeschaltet wurde, kann es nach Ende der Aktivität weiterhin mit „Realitätsanfang\" × 7 freigeschaltet werden.\n3. Unabhängig davon, ob während der Aktivität oder nicht, nach Abschluss von „Abweichende Traumwelt: Küchen erobern \" kann „Posse: Jägerentschlossenheit\" erhalten werden."
  },
  Activity_91027_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_91112_ActivityName = {Text = "Maioka"},
  Activity_91112_ActivityTips = {
    Text = "<Title:Event–Regeln>\nWährend des Events „Nebelbestie\" können Schutzherren die vom System voreingestellten Formationen mit Mouchette verwenden, um die vorgesehenen Level unbegrenzt oft zu spielen.\nBeim Spielen der Event–Level können die Erweckten Körper in der Formation nicht angepasst werden.\n<Title:Event–Belohnungen>\nNach dem erstmaligen Abschluss der Level–Herausforderung können Probebelohnungen auf der Event–Oberfläche abgeholt werden."
  },
  Activity_91355_ActivityName = {
    Text = "Erinnerungsgeschenk der Reise · Sternenkapitel III"
  },
  Activity_91355_ActivityPlot = {
    Text = "Eine Erinnerung archiviert, eine Reise in die Vergangenheit. Denke daran, Respekt zu zollen"
  },
  Activity_91356_ActivityName = {
    Text = "Reise in die Stadt der Toten"
  },
  Activity_91356_ActivityTips = {
    Text = "Eventregeln:\n1. Schließe Aufgaben ab, um Belohnungen in Ossuar-Chronik zu erhalten\n2. Ossuar-Chronik bleibt dauerhaft zugänglich\n3. Schalte Fortgeschrittene Chronik frei, um bei Aufgabenabschluss zusätzliche Belohnungen zu erhalten\nHinweis: Die aktivierte Fortgeschrittene Chronik gilt nur für dieses eine Chronik-Event."
  },
  Activity_91719_ActivityName = {
    Text = "Tauschcoupon für Modell-Outfits - Phase 2"
  },
  Activity_91719_ActivityPlot = {
    Text = "Tauschcoupon für Modell-Outfits - Phase 2"
  },
  Activity_91719_ActivityTips = {
    Text = "<Title:Aktivitätsvorstellung>\n1. Während der Aktivität können Geheimnisträger durch andere Aktivitäten einfache Phantasma-Robe-Zeichnungs-Gutscheine erhalten"
  },
  Activity_91728_ActivityName = {
    Text = "Meerestapfer"
  },
  Activity_91728_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des „Meerestapfer\"-Events können Schutzherren voreingestellte Systemteams mit Miryam verwenden, um bestimmte Level unbegrenzt zu erleben.\nBeim Erleben der Event-Level sind Änderungen an den Erweckten Körpern in der Teamaufstellung nicht erlaubt.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss der Level-Herausforderung können Spieler Probebelohnungen in der Event-Oberfläche abholen."
  },
  Activity_94858_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_94859_ActivityName = {
    Text = "Sommerreise"
  },
  Activity_94859_ActivityTips = {
    Text = "Aktivitätsregeln:\n1. Geheimnisträger können nach Abschluss bestimmter Aufgaben der Reise Belohnungen im “Sommerreise“ erhalten.\n2. Nach dem Freischalten der “Premiumreise“ können zusätzliche Belohnungen nach Abschluss der Aufgaben erhalten werden.\n3. Der Kauf der “Premiumreise“ ist zeitlich begrenzt; nach Ablauf der Frist kann sie nicht mehr gekauft werden. Bitte berücksichtigen Sie den Kauf bis zum 6. Oktober um 9:00 Uhr.\n4. Bitte beachten Sie: Die “Premiumreise“, die in dieser Aktion freigeschaltet wird, ist nur während der Aktionsdauer gültig. Geheimnisträger sollten verantwortungsbewusst konsumieren."
  },
  Activity_94859_BannerText = {
    Text = "Spezielle Reiseaktivität zeitlich begrenzt geöffnet!"
  },
  Activity_94860_ActivityName = {
    Text = "Der ewige Sommer unter dem schwarzen Sonnenlicht"
  },
  Activity_94860_ActivityPlot = {
    Text = "Sommer, Küste, gleißendes Sonnenlicht und viele vertraute Gesichter. \nVergiss alles und tauche ein in dieses berauschende Fest der Träume, das alle Wünsche erfüllt, unter dem Licht der Schwarzen Sonne."
  },
  Activity_94860_ActivityTips = {
    Text = "<Title:Aktivitätsübersicht>\n1. Während des Events ist „Abweichende Traumwelt: Auf Wiedersehen, Nimmerland \" zeitlich begrenzt kostenlos entsperrbar!\n2. Während des Events können Sie durch insgesamt 7 Tage Einloggen im „Sommerlanges Fest\"„Lumenkern \"*10 erhalten, am 7. Tag zusätzlich ein limitiertes Avatar „Volleyball ‚General'\" erhalten.\n\n<Title:Aktivitätszeit>\n1. 1. September 9:00 - 6. Oktober 9:00(GMT+8), alle Aktivitäten sind teilnahmeberechtigt.\n\n<Title:Abweichende Traumwelt>\n1. Während des Events kann „Abweichende Traumwelt: Auf Wiedersehen, Nimmerland \" kostenlos entsperrt werden.\n2. Nach Ende des Events wird der Fortschritt der Erkundung von „Abweichende Traumwelt: Auf Wiedersehen, Nimmerland\" gespeichert, und durch Abschluss der während des Events nicht abgeschlossenen Erkundungsereignisse können die gleichen Erkundungsbelohnungen wie während des Events erhalten werden. Wenn „Abweichende Traumwelt: Auf Wiedersehen, Nimmerland \" während des Events nicht entsperrt wurde, kann es nach Ende des Events weiterhin mit „Realitätsanfang\"*7 entsperrt werden.\n3. Unabhängig davon, ob während des Events oder nicht, nach dem Abschluss von „Abweichende Traumwelt: Auf Wiedersehen, Nimmerland \" kann „Schlüssel: Eingefrorener Mittsommer\" erhalten werden."
  },
  Activity_94860_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_95190_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_95191_ActivityName = {
    Text = "Die tausendfältigen strahlenden Lichter der Ankunft"
  },
  Activity_95191_ActivityPlot = {
    Text = "Sie singen ein unvergessliches Lied und begrüßen den unverlöschlichen Herrn. \nEr wird mit unzähligen Glanzlichtern vom höchsten Himmel herabsteigen und von ewigem Glanz erzählen. \nWenn Er kommt, bedeckt das bernsteinfarbene Licht die Welt. \nDies ist die Beerdigung, die Er der Welt schenkt."
  },
  Activity_95191_ActivityStageEndContent = {
    Text = "Die Aktivität ist beendet. Derzeit kann nur an der „Versteckten Basis\" teilgenommen werden."
  },
  Activity_95191_ActivityTips = {
    Text = "<Title:Ereignisübersicht>\n1. Während des Events können Schutzherren über das zeitlich begrenzte Gameplay „Aschejagd“, „Das stille Fest“ und „Erfolgsbelohnungen“ die Event-Währungen Wohlstands„Siegel“, Todes„Siegel“ und Kriegs„Siegel“ sammeln. Diese Währungen können verwendet werden, um Gegenstände in „Versteckte Basis“ zu kaufen, darunter das exklusive SR-Schicksrad „Ankommende Sonne“, Lumenkern, Unbefleckter Kern und mehr.\n2. Während des Events steht „Unvergänglicher Polartag“ kostenlos zur Verfügung, und das Abschließen von Event-Erfolgen gewährt außerdem den exklusiven Avatar „Im Namen des Silbernen Schlüssels: Katyusha“!\n\n<Title:Event-Dauer>\n1. 18. August, 9:00 Uhr – 1. September, 9:00 Uhr (GMT+8), alle Event-Inhalte sind zugänglich.\n2. 1. September, 9:00 Uhr – 8. September, 9:00 Uhr (GMT+8), nur „Versteckte Basis“ und Erfolgsbelohnungen sind zugänglich.\n\n<Title:Aschejagd>\n1. „Aschejagd“ umfasst 7 Stufen, wobei jeden Tag automatisch 1 Stufe freigeschaltet wird.\n2. Jede Herausforderung verbraucht 120 Menophin, und ein erfolgreicher Abschluss bringt Event-Währung ein.\n3. Nach dem Meistern einer Stufe wird ihre „Reproduktion“-Funktion freigeschaltet. Bitte beachte: Bei Verwendung der „Reproduktion“-Funktion wird keine Synchro-Rate gewährt.\n4. Du kannst Alumni zur Unterstützung nutzen, um Stufen einfacher abzuschließen.\n\n<Title:Versteckte Basis>\nIn „Versteckte Basis“ gibt es drei Läden mit folgenden Öffnungszeiten:\nSchatztruhe der Sammlung: Öffnet am 18. August um 9:00 Uhr.\nAuftragsraum: Öffnet am 20. August um 9:00 Uhr.\nKriegslager: Öffnet am 22. August um 9:00 Uhr.\nDu kannst Gegenstände in den Läden auswählen und direkt kaufen.\n\n<Title:Event-Boni>\n1. Der Besitz bestimmter Erwecker oder Schicksräder (müssen nicht aufgestellt sein) gewährt Bonus-Drops von Wohlstands„Siegel“, Todes„Siegel“ und Kriegs„Siegel“ bei den Stufenbelohnungen von „Aschejagd“. Die spezifischen Boni lauten wie folgt:\nErwecker „Katyusha“: Erwachen 0/1/2/3 und höher, gewährt 20%/30%/40%/50% Bonus.\nSSR-Schicksrad „Bernsteinfarbener Tod“: Stapelposition 0/1/2/3 und höher, gewährt 20%/30%/40%/50% Bonus.\nSR-Schicksrad „Ankommende Sonne“: Stapelposition 0/1/2/3 und höher, gewährt 20%/30%/40%/50% Bonus.\n2. Boni von verschiedenen Erweckern oder Schicksrädern sind stapelbar.\n3. Besonderer Hinweis: Belohnungen für den erstmaligen Abschluss im Wahnsinnsmodus sind von den Event-Boni nicht betroffen.\n\n<Title:Das stille Fest>\n1. Erhalte automatisch jede Stunde 60 Wohlstands„Siegel“, bis zu einem Maximum von 25 Stunden.\n\n<Title:Bewusstseinsdrift>\n1. Während des Events kann „Unvergänglicher Polartag“ kostenlos freigeschaltet werden.\n2. Nach Ende des Events bleibt der Untersuchungsfortschritt von „Unvergänglicher Polartag“ erhalten. Das Abschließen unvollendeter Untersuchungsereignisse nach dem Event gewährt dieselben Belohnungen wie während des Events. Falls „Unvergänglicher Polartag“ während des Events nicht freigeschaltet wurde, kann es nach dem Event durch den Verbrauch von 3 Realitätsanfang freigeschaltet werden.\n3. Unabhängig davon, ob während des Events oder nicht, gewährt das Meistern von „Bewusstseinsdrift: Unvergänglicher Polartag“ die „Posse: Ununtergehende Sonne“."
  },
  Activity_95191_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_95492_ActivityName = {
    Text = "Königliche Belohnung"
  },
  Activity_95492_ActivityPlot = {
    Text = "Er ist ein großzügiger, gutmütiger und gnädiger Herrscher, der ein Reich der Toten regiert. Willkommen, fremder Unsterblicher. Dein reicher, blumiger Duft hat bereits seine Gunst gewonnen. Nimm diese Belohnung an. Das Tor dieser Burg steht dir stets offen."
  },
  Activity_95492_ActivityTips = {
    Text = "<Title:Beschreibung>\n1. Während der Aktivität können Geheimnisträger nach dem täglichen Login im “Königliche Belohnung“ die Tagesbelohnung für die Anmeldung erhalten.\n2. Die Belohnungen werden entsprechend der kumulierten Login-Tage freigeschaltet, und die Tagesbelohnung wird täglich um 9 Uhr (GMT+8) aktualisiert.\n"
  },
  Activity_95492_BannerText = {
    Text = "Anmeldung für viele makellose Silberkerne"
  },
  Activity_95977_ActivityName = {
    Text = "Ästhetik der Toten"
  },
  Activity_95977_ActivityPlot = {
    Text = "Der Tod ist keineswegs das Ende des Lebens. \nFürchte den Tod nicht, lieber Gast. \nBei dem fröhlichen Fest wirst du gemeinsam mit dem sanften Herrn die Ästhetik der Toten erfahren."
  },
  Activity_95977_ActivityStageEndContent = {
    Text = "Die Aktivität ist beendet. Derzeit ist nur die Teilnahme am “Thron-Restaurant“ möglich."
  },
  Activity_95977_ActivityTips = {
    Text = "<Title:Aktivitätsübersicht>\nWährend der Veranstaltung können die Schutzherren durch die zeitlich begrenzten Spielmodi „Seelenfestmahl \" und „Erreichungsbelohnung\" Aktivitätswährung sammeln. Diese Währung kann im „Restaurant des Königspalasts \" gegen Belohnungen eingetauscht werden, darunter die aktivitätsexklusive SR Schicksrad „Makabre Delikatessen\", Philosophierenstein, Unbefleckter Kern, Lumenkern usw.\n\n<Title:Aktivitätszeit>\n1. 21. Juli 9:00 - 4. August 9:00(GMT+8), alle Aktivitäten sind zugänglich.\n2. 4. August 9:00 - 11. August 9:00(GMT+8), nur „Restaurant des Königspalasts \" und „Erreichungsbelohnung\" bleiben erhalten, andere Inhalte sind beendet und nicht mehr teilnehmbar.\n\n<Title: Seelenfestmahl>\n1. „Seelenfestmahl \" besteht aus 5 Levels, die alle 2 Tage automatisch freigeschaltet werden.\n2. Jede Herausforderung kostet „Menophin\" × 120, bei erfolgreicher Herausforderung erhält man Aktivitätswährung.\n3. Nach dem Abschluss eines Levels wird die „Reproduktions \"-Funktion für dieses Level freigeschaltet. Bitte beachten: Bei Verwendung der „Reproduktions\"-Funktion kann die Synchronisationsrate nicht erhalten werden.\n4. Alumni-Kampfhilfe kann verwendet werden, um den Abschluss zu erleichtern.\n\n<Title: Aktivitätsbonus>\n1. Schutzherren, die bestimmte Erwecker oder Schicksräder besitzen(nicht im Einsatz erforderlich), können zusätzliche Drop-Boni für „verrottete Handknochen \" in den Aufgabenbelohnungen der „Seelenfestmahl\"-Levels erhalten(einschließlich Reproduktion), die spezifischen Boni sind wie folgt:\n· Erwecker „Doresain \": Erwachen 0/1/2/3 und mehr, Bonus 20%/30%/40%/50%\n· SSR Schicksrad „Kuss der Ruhe\": Stapelposition 0/1/2/3 und mehr, Bonus 20%/30%/40%/50%\n· SR Schicksrad „Makabre Delikatessen \": Stapelposition 0/1/2/3 und mehr, Bonus 20%/30%/40%/50%\n2. Der „Aktivitätsbonus\" verschiedener Erwecker oder Schicksräder wird kumulativ berechnet.\n3. Besonders, die Belohnungen für den ersten Abschluss der Wahnsinnsmodus-Herausforderung werden nicht vom „Aktivitätsbonus \" beeinflusst.\n\n<Title: Restaurant des Königspalasts>\n1. Jeder „Bericht einreichen\" kostet 750 „verrottete Handknochen \" und gewährt zufällig fünf Belohnungen aus dem „Restaurant des Königspalasts\".\n2. Die Belohnungen im „Restaurant des Königspalasts \" sind in „Spezielle Gegenstände\" und „Normale Gegenstände \" unterteilt, beim Zurücksetzen kann die verbleibende Anzahl der speziellen Gegenstandsbelohnungen auf das Maximum zurückgesetzt werden, die spezifischen Regeln sind:\n(1)Die ersten 5 Zurücksetzungen: Wenn keine „Spezielle Gegenstände\" mehr vorhanden sind, kann der Schutzherr eine Zurücksetzung wählen, die nach der Zurücksetzung die verbleibenden Mengen von „Spezielle Gegenstände \" und „Normale Gegenstände\" auf das Maximum zurücksetzt; man kann auch entscheiden, weiterhin zu tauschen, wenn keine „Normale Gegenstände \" mehr vorhanden sind, muss man zurücksetzen, um weiter tauschen zu können.\n(2)Die 6. und späteren Zurücksetzungen: Man kann nur zurücksetzen, wenn keine „Normale Gegenstände\" mehr vorhanden sind, das Zurücksetzen setzt die verbleibende Anzahl der „Normale Gegenstände \" auf das Maximum zurück, „Spezielle Gegenstände\" werden nicht mehr zurückgesetzt.\n3. Nach dem 11. August 9:00(GMT+8) wird die verbleibende, nicht eingelöste „verrottete Handknochen \" im Verhältnis von 1 zu 40 gegen „Rosenskript\" zurückgenommen, bitte beachten Sie die E-Mail."
  },
  Activity_95977_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_95978_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns I"
  },
  Activity_95978_ActivityPlot = {
    Text = "Nach dem Kauf kann „Durschein“ aktiviert werden <BlueQuality: Erleuchten 3>"
  },
  Activity_95979_ActivityName = {
    Text = "Herr von Necrovia"
  },
  Activity_95979_ActivityTips = {
    Text = "<Title:Aktivitätsregeln>\n· Während der Aktivität „Herr der Gebeine“ kann der Geheimnisträger voreingestellte Teams mit Dulsayn unbegrenzt nutzen, um spezielle Ebenen zu spielen.\n· Während der Aktivitätsebene kann der Erweckungskörper in der Formation nicht geändert werden.\n<Title:Aktivitätsbelohnungen>\n· Nachdem die Levelherausforderung zum ersten Mal abgeschlossen ist, kann im Aktivitätsinterface eine Probierbelohnung abgeholt werden."
  },
  Activity_95980_ActivityName = {
    Text = "Geschenkkarton für die Verfestigung des spirituellen Kerns II"
  },
  Activity_95980_ActivityPlot = {
    Text = "Nach dem Kauf kann „Dursein“ aktiviert werden\n<BlueQuality: Persönlichkeitstiefe +4, schalte Über-Erhöhung frei>"
  },
  Activity_96174_ActivityName = {
    Text = "Glücksdetektiv"
  },
  Activity_96174_ActivityTips = {
    Text = "<Title:Event–Regeln>\n Während des Events „Glücksdetektiv\" können Schutzherren die vom System voreingestellten Formationen mit Ryker verwenden, um die vorgesehenen Level unbegrenzt oft zu spielen.\nBeim Spielen der Event–Level können die Erweckten Körper in der Formation nicht angepasst werden. \n<Title:Event–Belohnungen>\n Nach dem erstmaligen erfolgreichen Abschluss der Level–Herausforderung können Probebelohnungen auf der Event–Oberfläche abgeholt werden."
  },
  Activity_96617_ActivityName = {
    Text = "Mehrere Schattierungen von Ahornrot"
  },
  Activity_96617_ActivityTips = {
    Text = "<Title:Aktivitätsregeln>\n1. Schutzherr kann nach Abschluss der bestimmten Chronikaufgaben die Belohnungen in „Mehrere Grade von Ahornrot \" abholen.\n2.„Mehrere Grade von Ahornrot\" endet am 23. März um 9:00 Uhr(GMT+8).\n3. Nach dem Freischalten der „Fortgeschrittenen Chronik \" können zusätzliche Belohnungen nach Abschluss der Aufgaben erhalten werden.\n4. Bitte beachten: Die in dieser Aktivität freigeschaltete „Fortgeschrittene Chronik\" ist nur während dieser Aktivität gültig. Schutzherr sollte die Ausgaben angemessen und rational gestalten."
  },
  Activity_96617_BannerText = {
    Text = "Spezielle Reiseaktivität zeitlich begrenzt geöffnet!"
  },
  Activity_96838_ActivityName = {
    Text = "Vorübergehender Text"
  },
  Activity_96838_ActivityPlot = {
    Text = "Eine nukleare Explosion der Farben, ein Wahnsinn der Formen. \n Eine fast normale Leinwand, die mit blutigen Pinselstrichen bestrichen ist, \n unter dem Spachtel zittern die Seelen und flüstern auf der dunklen Seite der Leinwand. \n Die wahrhaftigste und vollkommenste Kunst verbirgt sich hinter dem Wahnsinn und der Absurdität, \n nur durch den Wahnsinn, der die Oberfläche zerreißt, kann man einen Blick auf die innere Seite der Welt werfen."
  },
  Activity_96838_ActivityStageEndContent = {
    Text = "Event beendet, nur Teilnahme an “Pickmans Atelier“ möglich"
  },
  Activity_96838_ActivityTips = {
    Text = "<Title:Ereignisübersicht>\n1. Während des Events können Schutzherren über das zeitlich begrenzte Gameplay „Bizarre Skizze“ und „Erfolgsbelohnungen“ die Event-Währungen „Wahrheitinfektion“, „Traumfarbene“ und „Wahnsinnsinfektion“ sammeln. „Wahrheitinfektion“, „Traumfarbene“ und „Wahnsinnsinfektion“ können verwendet werden, um Gegenstände in „Pickmans Atelier“ zu kaufen, darunter das exklusive SR-Schicksrad „Pinsel des Verlangens“, Lumenkern, Unbefleckter Kern und mehr.\n2. Während des Events steht „Bewusstseinsdrift: Verzerrte Weltzeichnung“ zeitlich begrenzt kostenlos zur Verfügung. Durch das Abschließen von Event-Erfolgen erhältst du außerdem den exklusiven Event-Avatar „Im Namen des Silbernen Schlüssels: Pickman“!\n\n<Title:Event-Dauer>\n1. 8. September, 9:00 Uhr – 22. September, 9:00 Uhr (GMT+8), alle Event-Inhalte sind zugänglich.\n2. 22. September, 9:00 Uhr – 29. September, 9:00 Uhr (GMT+8), nur „Pickmans Atelier“ und Erfolgsbelohnungen sind zugänglich.\n\n<Title:Bizarre Skizze>\n1. „Bizarre Skizze“ besteht aus 7 Stufen, wobei jeden Tag automatisch 1 Stufe freigeschaltet wird.\n2. Jede Herausforderung verbraucht 120 Menophin, und erfolgreiche Herausforderungen bringen Event-Währung ein.\n3. Nach dem Meistern einer Stufe wird die „Reproduktion“-Funktion für diese Stufe freigeschaltet. Bitte beachte: Bei Verwendung der „Reproduktion“-Funktion wird keine Synchro-Rate gewährt.\n4. Du kannst Alumni-Unterstützung nutzen, um Stufen einfacher abzuschließen.\n\n<Title:Pickmans Atelier>\n1. „Pickmans Atelier“ umfasst drei Läden mit folgenden Öffnungszeiten:\n „Wahre Atelier“: Öffnet am 8. September um 9:00 Uhr.\n „Phantasmales Atelier“: Öffnet am 10. September um 9:00 Uhr.\n „Wahnsinn Atelier“: Öffnet am 12. September um 9:00 Uhr.\n2. Jeder Umtausch verbraucht 750 „Wahrheitinfektion“/„Traumfarbene“/„Wahnsinnsinfektion“ und gewährt zufällig fünf Gegenstandsbelohnungen aus dem Atelier.\n3. Die Gegenstandsbelohnungen aus jedem Atelier sind in „Spezielle Gegenstände“ und „Normale Gegenstände“ unterteilt. Durch Zurücksetzen kann die verbleibende Menge an speziellen Gegenstandsbelohnungen auf das Maximum zurückgesetzt werden. Hierfür gelten folgende Regeln:\n(1) Für die ersten zwei Zurücksetzungen: Wenn keine speziellen Gegenstände mehr übrig sind, können Schutzherren wählen, zurückzusetzen, wodurch die verbleibenden Mengen sowohl von „Spezielle Gegenstände“ als auch von „Normale Gegenstände“ auf das Maximum zurückgesetzt werden; sie können auch weiter umtauschen. Wenn keine normalen Gegenstände mehr übrig sind, muss ein Zurücksetzen durchgeführt werden, um weiter umzutauschen.\n(2) Ab dem dritten Zurücksetzen: Ein Zurücksetzen kann nur durchgeführt werden, wenn keine normalen Gegenstände mehr übrig sind, wodurch die verbleibende Menge an normalen Gegenständen auf das Maximum zurückgesetzt wird. Spezielle Gegenstände werden nicht mehr zurückgesetzt.\n\n<Title:Event-Boni>\n1. Schutzherren, die bestimmte Erwecker oder Schicksräder besitzen (müssen nicht aufgestellt sein), erhalten zusätzliche Drop-Boni für „Wahrheitinfektion“, „Traumfarbene“ und „Wahnsinnsinfektion“ bei den Aufgabenbelohnungen von „Bizarre Skizze“. Die spezifischen Boni lauten wie folgt:\n Erwecker „Pickman“: Erwachen 0/1/2/3 und höher, Bonus von 20%/30%/40%/50%.\n SSR-Schicksrad „Realismusparadoxon“: Stapelposition 0/1/2/3 und höher, Bonus von 20%/30%/40%/50%.\n SR-Schicksrad „Pinsel des Verlangens“: Stapelposition 0/1/2/3 und höher, Bonus von 20%/30%/40%/50%.\n2. Die „Event-Boni“ verschiedener Erwecker oder Schicksräder werden additiv berechnet.\n3. Hinweis: Die Belohnungen für den erstmaligen Abschluss im Wahnsinnsmodus sind von den „Event-Boni“ nicht betroffen.\n\n<Title:Bewusstseinsdrift>\n1. Während des Events kann „Bewusstseinsdrift: Verzerrte Weltzeichnung“ kostenlos freigeschaltet werden.\n2. Nach Ende des Events bleibt der Untersuchungsfortschritt von „Bewusstseinsdrift: Verzerrte Weltzeichnung“ erhalten. Das Abschließen von während des Events noch nicht beendeten Untersuchungsereignissen gewährt weiterhin dieselben Belohnungen wie während des Events. Falls „Bewusstseinsdrift: Verzerrte Weltzeichnung“ während des Events nicht freigeschaltet wurde, kann es nach dem Event durch den Verbrauch von 3 „Realitätsanfang“ freigeschaltet werden.\n3. Unabhängig davon, ob während des Events oder danach, erhältst du nach dem Meistern von „Bewusstseinsdrift: Verzerrte Weltzeichnung“ „Posse: Farben der Illusion“."
  },
  Activity_96838_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_96839_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_97190_ActivityName = {
    Text = "Reise der Skelette"
  },
  Activity_97190_ActivityTips = {
    Text = "Aktivitätsregeln: \n1. Nachdem der Geheimwahrer die entsprechenden Pflichten erfüllt hat, kann er Belohnungen im Modus „Geheimnisvoller Pflichtenweg“ erhalten. \n2. Nachdem der Modus „Erweiterte Pflichten“ freigeschaltet wurde, können zusätzliche Belohnungen erhalten werden. \n3. Der Kauf des Modus „Erweiterte Pflichten“ ist zeitlich begrenzt. Nach Ablauf der Frist ist kein Kauf mehr möglich. Bitte erwägen Sie, Geheimwahrer, den Kauf vor dem 18. August um 9:00 Uhr. \n4. Bitte beachten: Der im Rahmen dieser Aktivität freigeschaltete Modus „Erweiterte Pflichten“ ist nur während dieser Aktivität gültig. Bitte erwägen Sie als Geheimwahrer Ihren Kauf entsprechend verantwortungsvoll."
  },
  Activity_97190_BannerText = {
    Text = "Spezielle Reiseaktivität zeitlich begrenzt geöffnet!"
  },
  Activity_97297_ActivityName = {
    Text = "Dornenkönigin"
  },
  Activity_97297_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des Events „Königin der Dornen\" können Schutzherren voreingestellte Systemteams mit Wanda verwenden, um bestimmte Level unbegrenzt oft zu spielen.\nBeim Spielen der Event-Level können keine Änderungen an den Erweckten Körpern in der Teamaufstellung vorgenommen werden.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss einer Level-Herausforderung können Probebelohnungen in der Event-Oberfläche abgeholt werden."
  },
  Activity_97672_ActivityName = {
    Text = "Vorübergehender Text"
  },
  Activity_97672_ActivityPlot = {
    Text = "Weine nicht um die Vergangenheit dieses prächtigen Opfers.\nBring Blut und Knochen dar. Bring Geist und Fleisch dar.\nBring deine Freiheit dar. Bring dein Leben dar.\nSie ist für einen Ruhm bestimmt, der jedes Maß übersteigt, und für eine Qual, die kaum zu ertragen ist.\nSie ist die Tochter Gottes. Sie ist die Mutter Gottes.\nUnd dieses schreckliche, abscheuliche Schicksal – sie hat es freiwillig angenommen."
  },
  Activity_97672_ActivityStageEndContent = {
    Text = "Die Aktivität ist beendet, derzeit kann nur an “Schöpfung sieben Tage“ teilgenommen werden."
  },
  Activity_97672_ActivityTips = {
    Text = "<Title:Event-Übersicht>\n1. Während des Events können Schutzherren über das zeitlich begrenzte Gameplay „Schöpfung sieben Tage“ und die „Erfolgsbelohnungen“ die Event-Währungen „Beruhigende Aromatherapie“, „Albtraum-Aroma“ und „Traumfänger-Duft“ sammeln. „Beruhigende Aromatherapie“, „Albtraum-Aroma“ und „Traumfänger-Duft“ können verwendet werden, um Gegenstände im „Göttermutter-Schlafgemach“ zu kaufen, darunter das event-exklusive SR-Schicksrad „Blauer-Ring-Gift“, Lumenkern, Unbefleckter Kern und mehr.\n2. Der Abschluss von Event-Erfolgen während des Events belohnt dich außerdem mit dem event-exklusiven Avatar „Im Namen des Silbernen Schlüssels: Murphy: Wahngeboren“!\n\n<Title:Event-Dauer>\n1. Vom 24. November, 9:00 Uhr bis zum 15. Dezember, 9:00 Uhr (GMT+8) sind alle Event-Spielmodi verfügbar.\n2. Vom 15. Dezember, 9:00 Uhr bis zum 22. Dezember, 9:00 Uhr (GMT+8) sind nur das „Göttermutter-Schlafgemach“ und die Erfolgsbelohnungen verfügbar.\n\n<Title:Schöpfung sieben Tage>\n1. „Schöpfung sieben Tage“ umfasst 7 Stufen, wobei jeden Tag automatisch 1 Stufe geöffnet wird.\n2. Jede Herausforderung verbraucht 120 Menophin-Punkte, und erfolgreiche Herausforderungen bringen Event-Währung ein.\n3. Nach dem Meistern einer Stufe wird die Funktion „Reproduktion“ für diese Stufe freigeschaltet. Hinweis: Die Nutzung der Funktion „Reproduktion“ gewährt keine Synchro-Rate.\n4. Du kannst die Alumni-Hilfe nutzen, um Stufen einfacher zu meistern.\n\n<Title:Blasphemisches Fest>\nNach dem Start des Events erhältst du jede Stunde automatisch 60 „Beruhigende Aromatherapie“, bis zu einer maximalen Speicherung von 25 Stunden.\n\n<Title:Göttermutter-Schlafgemach>\n1. Das „Göttermutter-Schlafgemach“ verfügt über drei Läden mit folgenden Öffnungszeiten:\n„Abweichende süße Träume“: Öffnet am 24. November um 9:00 Uhr.\n„Gottheit Tieftraum“: Öffnet am 25. November um 9:00 Uhr.\n„Nichtig Alptraum“: Öffnet am 26. November um 9:00 Uhr.\n2. Jedes Opfer verbraucht 750 „Beruhigende Aromatherapie“/„Albtraum-Aroma“/„Traumfänger-Duft“ und gewährt zufällig fünf Gegenstandsbelohnungen aus dem Schlafgemach.\n3. Die Gegenstandsbelohnungen jedes Schlafgemachs sind in „Spezielle Gegenstände“ und „Normale Gegenstände“ unterteilt. Beim Zurücksetzen kannst du die verbleibende Menge an speziellen Gegenstandsbelohnungen auf das Limit zurücksetzen. Die genauen Regeln lauten:\n(1) Bei den ersten 2 Zurücksetzungen: Wenn keine „Speziellen Gegenstände“ mehr übrig sind, können Schutzherren das Zurücksetzen wählen, wodurch die verbleibenden Mengen sowohl an „Speziellen Gegenständen“ als auch an „Normalen Gegenständen“ auf das Limit zurückgesetzt werden. Sie können sich auch dafür entscheiden, weiterhin Opfer darzubringen, aber wenn keine „Normalen Gegenstände“ mehr übrig sind, ist ein Zurücksetzen erforderlich, um fortzufahren.\n(2) Ab der 3. Zurücksetzung: Ein Zurücksetzen kann nur durchgeführt werden, wenn keine „Normalen Gegenstände“ mehr übrig sind, wodurch die verbleibenden Mengen an „Normalen Gegenständen“ auf das Limit zurückgesetzt werden. „Spezielle Gegenstände“ werden nicht mehr zurückgesetzt.\n\n<Title:Event-Boni>\n1. Schutzherren, die bestimmte Erwecker oder Schicksräder besitzen (müssen nicht eingesetzt werden), erhalten bei den Belohnungen für Stufenaufgaben in „Schöpfung sieben Tage“ zusätzliche Drop-Boni für „Beruhigende Aromatherapie“, „Albtraum-Aroma“ und „Traumfänger-Duft“. Die genauen Boni lauten wie folgt:\nErwecker „Murphy: Wahngeboren“: Erwachen 0/1/2/3 und höher, Bonus 20%/30%/40%/50%.\nSSR-Schicksrad „Schlaf in der Dunkelheit“: Stapelposition 0/1/2/3 und höher, Bonus 20%/30%/40%/50%.\nSR-Schicksrad „Blauer-Ring-Gift“: Stapelposition 0/1/2/3 und höher, Bonus 20%/30%/40%/50%.\n2. Die „Event-Boni“ verschiedener Erwecker oder Schicksräder werden kumulativ berechnet.\n3. Beachte bitte: Die Belohnungen für das erstmalige Abschließen der Herausforderung im Wahnsinnsmodus sind von den „Event-Boni“ nicht betroffen."
  },
  Activity_97672_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_97853_ActivityName = {
    Text = "Wenn alles wie gewohnt ist"
  },
  Activity_97853_ActivityPlot = {
    Text = "Hast du jemals davon geträumt, wie das Leben aller Menschen wäre, wenn die Katastrophe niemals eingetreten wäre? \n Deine Kraft, die Welt zu retten, hat keinen Platz mehr, und jeden Tag musst du für das gewöhnliche Campusleben und um mickrige Credits kämpfen. Auf dem Sportplatz gibt es keine Szenen mehr, in denen trainiert und gekämpft wird, stattdessen stehen dort Reihen von Zelten für Vereinsaktivitäten und das Geschrei von Werbung und Spaß; wenn die Schulglocke läutet, drängen sich die hungrigen Studenten sofort in die Mensa... \n Wenn du an die Türen der Menschen klopfst, um die du dir Sorgen machst, welche lächelnden Gesichter wirst du sehen?"
  },
  Activity_97853_ActivityStageEndContent = {
    Text = "[Wenn alles wie gewohnt]Aktivität ist beendet, derzeit nur Teilnahme am “Studentenvereinsgebäude“ möglich"
  },
  Activity_97853_ActivityTips = {
    Text = "<Title:Event-Übersicht>\n1. Während des Events kannst du durch den zeitlich begrenzten Spielmodus „Unter dem Sonnenlicht gibt es Neues„ die Event-Währung „Strandschalen„ sammeln. Mit den „Strandschalen„ kannst du im „Gebäude des Studentenrats„ Waren wie Lumenkern, Unbefleckter Kern, Weisheitsstein Splitter usw. kaufen.\n2. Während des Events ist „Abweichende Traumwelt: Leb wohl, Niemandsland„ zeitlich begrenzt kostenlos zugänglich!\n\n<Title:Event-Zeitraum>\n1. Vom 6. Oktober 9:00 bis 20. Oktober 9:00 (GMT+8) sind alle Event-Spielmodi verfügbar.\n2. Vom 20. Oktober 9:00 bis 27. Oktober 9:00 (GMT+8) kannst du nur am „Gebäude des Studentenrats„ teilnehmen und Erfolgsbelohnungen abholen.\n\n<Title:Unter dem Sonnenlicht gibt es Neues>\n1. „Unter dem Sonnenlicht gibt es Neues„ besteht aus 5 Stufen, die alle 2 Tage automatisch freigeschaltet werden.\n2. Jede Herausforderung verbraucht 120 Seelenpeptid, bei erfolgreichem Abschluss erhältst du die Event-Währung.\n3. Nach dem Abschluss einer Stufe wird die Funktion „Wiedererleben„ für diese Stufe freigeschaltet. Bitte beachte: Bei der Verwendung der Funktion „Wiedererleben„ kann keine Zuneigung erhalten werden.\n4. Es können Alumni-Assistenzkämpfer eingesetzt werden, um dir das Bestehen der Stufen zu erleichtern.\n\n<Title:Aktivitätsboni>\n1. Schalte „Fortgeschrittene Chronik„ in „Zeichnungsreise„ frei, um einen 100%-Bonus auf „Strandschalen„-Drops zu aktivieren (einschließlich Wiedererleben)\n\n<Title:Gebäude des Studentenrats>\nIm „Gebäude des Studentenrats„ gibt es einen Laden, der am 6. Oktober um 9:00 Uhr öffnet.\nIm Laden kannst du Waren auswählen und direkt kaufen.\n\n<Title:Abweichende Traumwelt>\n1. Während des Events kannst du „Abweichende Traumwelt: Leb wohl, Niemandsland„ kostenlos freischalten.\n2. Nach Ende des Events wird dein Ermittlungsfortschritt in „Abweichende Traumwelt: Leb wohl, Niemandsland„ beibehalten. Wenn du während des Events nicht abgeschlossene Ermittlungsereignisse nach Ende des Events abschließt, erhältst du weiterhin die gleichen Ermittlungsbelohnungen wie während des Events. Wenn du „Abweichende Traumwelt: Leb wohl, Niemandsland„ während des Events nicht freigeschaltet hast, kannst du es nach Ende des Events weiterhin mit „Realitätsanfang„*7 freischalten.\n3. Unabhängig davon, ob während des Events oder nicht, erhältst du nach Abschluss von „Abweichende Traumwelt: Leb wohl, Niemandsland„ den „Schlüsselauftrag: Ein schöner Traum„."
  },
  Activity_97853_BannerText = {
    Text = "Spielmodus zeitlich begrenzt geöffnet!"
  },
  Activity_97854_ActivityName = {
    Text = "Nebenschauplätze werden kostenlos freigeschaltet"
  },
  Activity_97950_ActivityName = {
    Text = "Kartierungsreise"
  },
  Activity_97950_ActivityPromotionalText1 = {
    Text = "Erhöhe die Belohnung in Aktivitätswährung um 100% im Level “Unter dem Sonnenlicht gibt es Neues“."
  },
  Activity_97950_ActivityTips = {
    Text = "Aktivitätsregeln:\n1. Geheimnisträger können nach Abschluss bestimmter Aufgaben im “Kartierungsreise“ Belohnungen erhalten.\n2. Nach dem Freischalten der “Premiumreise“ können zusätzliche Belohnungen nach Abschluss der Aufgaben erhalten werden.\n3. Der Kauf der “Premiumreise“ ist zeitlich begrenzt und kann nach Ablauf nicht mehr erworben werden. Bitte kaufen Sie vor dem 17. November um 9:00 Uhr nach eigenem Ermessen.\n4. Bitte beachten Sie: Die “Premiumreise“, die während dieser Aktion freigeschaltet wird, ist nur während dieser Aktion gültig. Bitte konsumieren Sie nach eigenem Ermessen und mit Bedacht."
  },
  Activity_97950_BannerText = {
    Text = "Spezielle Reiseaktivität zeitlich begrenzt geöffnet!"
  },
  Activity_97995_ActivityName = {
    Text = "Keine Süßigkeiten, kein Spaß!"
  },
  Activity_97995_ActivityTips = {
    Text = "<Title:Einführung>\nSeltsame Kerzenflammen, fröhliche Festlichkeiten, die kleine Hexe, die Süßigkeiten jagt, tritt großartig umgeben von Geistern auf!\n“Überfall! Packt die Toffees, Schokolade, Milchbonbons, Fruchtgummis... Husten! Kurz gesagt, gebt mir alle Süßigkeiten — alles hinein!“\n“Du sagst, dass es unpraktisch ist, die Zuckerwatte einzupacken? Uff... Gib sie mir, ich werde sie sofort vernichten!“\n\n<Title:Aktivitätsregeln>\n1. Während der Aktion kannst du mit “Seltsame Kürbissüßigkeit“ an der Skin-Lotterie teilnehmen, um Murphys brandneue 4-Sterne-Phantasma-Robe “Süßigkeitenraub“ zu erhalten!\n2. Der erste Zug ist kostenlos! Jede “Seltsame Kürbissüßigkeit“ kostet “Quellflüssigkeit“ ×60, die 2. bis 10. Ziehung kostet jeweils “Seltsame Kürbissüßigkeit“ ×1/2/2/3/5/5/5/5/5.\n3. Ab der 5. Ziehung besteht die Chance, eine 4-Sterne-Phantasma-Robe zu erhalten, und nach maximal 10 Ziehungen erhält man garantiert die aktuelle 4-Sterne-Phantasma-Robe.\n4. Nach Ende der Aktion werden verbleibende “Seltsame Kürbissüßigkeit“ per E-Mail zurückgenommen und zum Originalpreis in “Quellflüssigkeit“ zurückerstattet."
  },
  Activity_97995_BannerText = {
    Text = "Phantasma-Robe-Ziehung zeitlich begrenzt geöffnet!"
  },
  Activity_98445_ActivityName = {
    Text = "Ewiger Sänger"
  },
  Activity_98445_ActivityTips = {
    Text = "<Title:Eventregeln>\nWährend des „Ewiger Sänger\"-Events können Schutzherren voreingestellte Systemteams mit Hameln verwenden, um bestimmte Level unbegrenzt zu erleben.\nBeim Erleben der Event-Level sind Änderungen an den Erweckten Körpern in der Teamaufstellung nicht erlaubt.\n<Title:Eventbelohnungen>\nNach dem erstmaligen erfolgreichen Abschluss der Level-Herausforderung können Spieler Probebelohnungen in der Event-Oberfläche abholen."
  },
  Activity_98446_ActivityName = {
    Text = "Meeresglanz"
  },
  Activity_98446_ActivityTips = {
    Text = "<Title:Aktivitätsregeln>\n· Während der „Kaltlicht“-Aktivität kann der Geheimnisträger unbegrenzt oft spezielle Ebenen mit einem vordefinierten Team, das Kepersant enthält, spielen.\n· Während des Testlaufs der Aktivitätsebene können die Erweckungskörper in der Formation nicht angepasst werden.\n<Title:Aktivitätsbelohnungen>\n· Nachdem die Ebenenherausforderung zum ersten Mal abgeschlossen wurde, kann im Aktivitätsinterface eine Testspielbelohnung abgeholt werden."
  },
  Activity_99296_ActivityName = {
    Text = "Du und ich werden uns schließlich wiedersehen"
  },
  Activity_99296_ActivityPlot = {
    Text = "Tägliches Einloggen belohnt mit dem limitierten SSR-Schicksalsrad “Du und ich werden uns schließlich wiedersehen“, insgesamt 16 Mal!"
  },
  Activity_99296_ActivityTips = {
    Text = "<Title:Einführung>\nDies ist ein Gedicht, das den Spielern gewidmet ist, über Ideale, über Glauben, über die Zeiten des gemeinsamen Voranschreitens. Möge das aufrichtige Herz niemals aufhören zu schlagen, möge der Silberne Schlüssel den Weg weisen.\n\n<Title:Aktionsregeln>\n·Während der Aktion können Geheimnisträger jeden Tag nach dem Login im “Du und ich werden uns schließlich wiedersehen“ das limitierte SSR-Schicksalsrad “Du und ich werden uns schließlich wiedersehen“ abholen, insgesamt 16 Mal. \n·Die Belohnungen werden basierend auf der kumulierten Login-Zeit freigeschaltet, die täglichen Login-Belohnungen werden um 9 Uhr (GMT+8) aktualisiert."
  },
  Activity_99296_BannerText = {
    Text = "Kostenloses limitiertes SSR–Schicksrad"
  }
})
return Text_Activity
