__reload_all = true
local System = require("System.System")
local readonly = System.readonly
local Text_Activity = readonly({
  Activity_100432_ActivityName = {
    Text = "Shaggai Ipnotico"
  },
  Activity_100432_ActivityTips = {
    Text = "<Title:Regole dell'evento>\n Durante l'evento \"Shaggai Ipnotico\", i Custodi possono utilizzare le formazioni preimpostate dal sistema che includono Clementine per affrontare i livelli designati un numero illimitato di volte.\n Durante i livelli dell'evento, il Risvegliatore nella Formazione squadra non può essere modificato.\n<Title:Ricompense dell'evento>\n Dopo aver superato la sfida di un livello per la prima volta, puoi riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_100433_ActivityName = {
    Text = "Vescovo Benevolo"
  },
  Activity_100433_ActivityTips = {
    Text = "<Title:Regole dell'evento>\n Durante l'evento \"Vescovo dei Balsami\", i Custodi possono utilizzare la formazione preimpostata dal sistema che include Salvador per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, il Risvegliatore nella Formazione squadra non può essere modificato. \n<Title:Ricompense dell'evento>\n Dopo aver completato la sfida del livello per la prima volta, puoi riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_116469_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_116470_ActivityName = {
    Text = "Notte Eterna del Giorno Perenne"
  },
  Activity_116470_ActivityPlot = {
    Text = "Alla fine del cammino loro predestinato, si mancarono ancora una volta.\nL'orologio riprese a ticchettare, ma era ormai troppo tardi.\nRimase solo, il suo Sacro Cuore sanguinante di rimorso, e giurò di purgare tutta la lordura che marciva nell'oscurità."
  },
  Activity_116470_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente è disponibile solo il \"Rito di Benedizione\"."
  },
  Activity_116470_ActivityTips = {
    Text = "<Title:Panoramica dell'evento>\n1. Durante l'evento, i Custodi possono raccogliere le valute dell'evento \"Oblazione del Pubblico\", \"Oblazione Contrita\" e \"Oblazione Devota\" attraverso la modalità a tempo limitato \"Sangue Amaro Condiviso\" e le \"Ricompense obbiettivi\". \"Oblazione del Pubblico\", \"Oblazione Contrita\" e \"Oblazione Devota\" possono essere utilizzate per acquistare oggetti nel \"Rito di Benedizione\", inclusi la Ruota del destino SR esclusiva dell'evento \"Volto del Divus\", Nucleo Luminoso, Nucleo puro e molto altro.\n2. Durante l'evento, \"Paesaggio Onirico: Oltre i Cieli: Parte II\" sarà accessibile gratuitamente per un periodo limitato. Completando gli obiettivi dell'evento si otterrà anche l'avatar esclusivo dell'evento \"Con la Chiave d'Argento: Pollux\"!\n\n<Title:Durata dell'evento>\n1. Dal 20 ottobre alle 9:00 al 3 novembre alle 9:00 (GMT+8), è possibile partecipare a tutte le modalità di gioco dell'evento.\n2. Dal 3 novembre alle 9:00 al 10 novembre alle 9:00 (GMT+8), sarà possibile partecipare solo al \"Rito di Benedizione\" e alle Ricompense obbiettivi.\n\n<Title:Sangue Amaro Condiviso>\n1. \"Sangue Amaro Condiviso\" è composto da 7 livelli, con 1 livello che si sblocca automaticamente ogni giorno.\n2. Ciascuna sfida consumerà 120 Menofina e completare con successo la sfida ricompenserà con valuta dell'evento.\n3. Dopo aver superato un livello, verrà sbloccata la funzione \"Ricostituzione\" per quel livello. Attenzione: l'uso della funzione \"Ricostituzione\" non conferirà Affinità.\n4. Puoi usare il supporto degli Alumni per superare i livelli più facilmente.\n\n<Title: Vortice della Memoria>\n Dopo l'inizio dell'evento, riceverai automaticamente 60 \"Oblazione del Pubblico\" ogni ora, fino a un massimo accumulabile di 25 ore.\n\n<Title:Rito di Benedizione>\n1. Il \"Rito di Benedizione\" comprende tre negozi, con i seguenti orari di apertura:\n\"Abluzione della Carne\": apre alle 9:00 del 20 ottobre.\n\"Contrizione dell'Anima\": apre alle 9:00 del 21 ottobre.\n\"Esazione dei Peccati\": apre alle 9:00 del 22 ottobre.\n2. Ciascun riscatto consumerà 750 \"Oblazione del Pubblico\"/\"Oblazione Contrita\"/\"Oblazione Devota\", conferendo casualmente cinque ricompense oggetto dallo studio.\n3. Le ricompense oggetto di ciascuno studio sono suddivise in \"Oggetti Speciali\" e \"Oggetti comuni\". I ripristini possono riportare la quantità rimanente di \"Oggetti Speciali\" al limite massimo, secondo le seguenti regole specifiche:\n(1) Per i primi 2 ripristini: quando non rimangono più \"Oggetti Speciali\", il Custode può scegliere di ripristinare, riportando le quantità rimanenti sia degli \"Oggetti Speciali\" sia degli \"Oggetti comuni\" al limite massimo; oppure continuare a riscattare. Quando non rimangono più \"Oggetti comuni\", è necessario eseguire un ripristino per continuare a riscattare.\n(2) Dal 3º ripristino in poi: il ripristino può essere eseguito solo quando non rimangono più \"Oggetti comuni\". Il ripristino riporterà la quantità rimanente di \"Oggetti comuni\" al limite massimo, e gli \"Oggetti Speciali\" non verranno più ripristinati.\n\n<Title:Bonus dell'evento>\n1. I Custodi che possiedono specifici Risvegliatori o Ruote del destino (non è necessario schierarli nella formazione) possono ottenere bonus aggiuntivi di rilascio per \"Oblazione del Pubblico\", \"Oblazione Contrita\" e \"Oblazione Devota\" dalle missioni di \"Sangue Amaro Condiviso\". I bonus specifici sono i seguenti:\nRisvegliatore \"Pollux\": Illuminare 0/1/2/3 e oltre, bonus del 20%/30%/40%/50%.\nRuota del destino SSR \"Ballata del Cavaliere Distorto\": Ascensione 0/1/2/3 e oltre, bonus del 20%/30%/40%/50%.\nRuota del destino SR \"Volto del Divus\": Ascensione 0/1/2/3 e oltre, bonus del 20%/30%/40%/50%.\n2. I \"bonus dell'evento\" di diversi Risvegliatori o Ruote del destino saranno calcolati cumulativamente.\n3. Nello specifico, le ricompense per la prima sfida completata a Difficoltà Follia non saranno influenzate dai \"bonus dell'evento\".\n\n<Title:Paesaggio Onirico>\n1. Durante l'evento, \"Paesaggio Onirico: Oltre i Cieli: Parte II\" può essere sbloccato gratuitamente.\n2. Al termine dell'evento, i progressi di esplorazione di \"Paesaggio Onirico: Oltre i Cieli: Parte II\" saranno mantenuti. Completare eventuali eventi di esplorazione non terminati durante l'evento conferirà ricompense di esplorazione coerenti con quelle del periodo dell'evento. Se \"Paesaggio Onirico: Oltre i Cieli: Parte II\" non è stato sbloccato durante l'evento, sarà comunque possibile sbloccarlo al termine consumando \"Punto di partenza della realtà\" *7.\n3. Indipendentemente dal fatto che avvenga durante l'evento o meno, completare \"Paesaggio Onirico: Oltre i Cieli: Parte II\" conferirà \"Posse: Sacro Cuore Sanguinante\"."
  },
  Activity_116470_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_116765_ActivityName = {
    Text = "Inizio di un nuovo viaggio"
  },
  Activity_116765_ActivityTips = {
    Text = "Regole dell'evento:\n1. I Custodi possono ottenere ricompense in \"Inizio di un nuovo viaggio\" dopo aver completato le missioni d'archivio designate.\n2. Dopo aver sbloccato gli \"Archivi Premium\", è possibile ottenere ricompense aggiuntive al completamento delle missioni.\n3. L'acquisto di questi \"Archivi Premium\" è a tempo limitato e non sarà più disponibile dopo la scadenza. I Custodi sono invitati a effettuare gli acquisti con giudizio entro il 3 novembre alle 9:00.\n4. Nota bene: gli \"Archivi Premium\" sbloccati durante questo evento sono validi solo per questo evento. Si consiglia ai Custodi di spendere in modo razionale."
  },
  Activity_116765_BannerText = {
    Text = "Archivi Speciali a Tempo Limitato!"
  },
  Activity_116818_ActivityName = {
    Text = "Contro il fato: II"
  },
  Activity_116818_ActivityPlot = {
    Text = "Le Stelle sono i Suoi occhi, non si limitano a osservare, ma sorvegliano tutto ciò che esiste.\nCredi di essere sfuggito al Suo sguardo, eppure la verità è che rimani intrappolato nel Suo sogno.\n\"Preso... ti ho...\"\nQuando Ti hanno afferrato, le Stelle hanno emesso un sospiro basso e soddisfatto."
  },
  Activity_116818_ActivityStageEndContent = {
    Text = "L'evento è terminato."
  },
  Activity_116818_ActivityTips = {
    Text = "<Title:Contro il Fato: II>\n\"Contro il Fato: II\" include 7 livelli non risfidabili che affrontano direttamente la Visione Primordiale. Si apre un livello rispettivamente nei primi due giorni, tre livelli il terzo giorno e un livello aggiuntivo ogni giorno successivo.\nOgni volta che sconfiggi la Visione Primordiale Astrale corrispondente, riceverai una ricompensa.\nOgni tipo di Visione Primordiale Astrale possiede numerosi Avatar. Quando qualsiasi tipo viene sconfitto da un Custode, il suo \"Conteggio residuo\" diminuisce di 1. Quando il Conteggio residuo raggiunge lo zero, quel livello si chiude definitivamente.\nOgni livello fornisce diverse Reliquie, conferendoti potenti bonus.\nTutti i livelli richiedono un Supporto. Ciascun Custode che segui può aiutarti solo una volta durante l'intero evento. Usare un Supporto aumenta la ricompensa finale di Affinità di un ulteriore 50% rispetto alla ricompensa base.\nOgni Risvegliatore, WoD e Posse può essere schierato solo una volta al giorno.\nI Custodi devono aver completato l'Operazione 2-9 per partecipare a questo evento.\n\n<Title:Compensazione del Livello>\n\"Contro il Fato: II\" include un sistema di Compensazione del Livello per assicurare che tutti i Custodi possano combattere fianco a fianco!\nLe regole di compensazione sono le seguenti:\nNella squadra dell'operazione, i corpi dei Risvegliatori inferiori al livello 60 verranno compensati al Livello 60 per la sfida.\nI livelli delle abilità dei Risvegliatori inferiori a 5 verranno compensati al Livello 5 per la sfida.\nI livelli di \"Presagio di Follia\" dei Risvegliatori inferiori a 6 verranno compensati al Livello 6 per la sfida.\nI livelli di \"Attitudine Forgianima\" dei Risvegliatori inferiori a 5 verranno compensati al Livello 5 per la sfida.\nSe il tuo livello Custode è inferiore a 60, verrà compensato al Livello 60 per la sfida.\n\n<Title:Operazioni Speciali>\n1. L'evento \"Operazioni Speciali: Aria Celestiale\" può essere sbloccato gratuitamente durante il periodo dell'evento.\n2. Al termine dell'evento, i tuoi progressi nell'operazione per \"Operazioni Speciali: Aria Celestiale\" verranno mantenuti. Puoi ancora ottenere ricompense dell'evento completando gli Eventi d'Indagine incompiuti. Se non hai sbloccato le Operazioni Speciali durante l'evento, dovrai prima completare \"Operazione - Regno Astrale - Capitolo Quattro\" e consumare 7 \"Punto di partenza della realtà\" per sbloccare \"Aria Celestiale\".\n3. Sia durante l'evento che successivamente, completare \"Operazioni Speciali: Aria Celestiale\" ti conferirà la \"Posse: Desiderio di Riunione\"."
  },
  Activity_116818_BannerText = {
    Text = "Evento speciale a tempo limitato!"
  },
  Activity_117836_ActivityName = {
    Text = "Dama in Rosso"
  },
  Activity_117836_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Dama in Rosso\", i Custodi possono utilizzare la squadra preimpostata dal sistema contenente Sorel per affrontare i livelli specificati un numero illimitato di volte.\nI Risvegliatori nella Formazione squadra non possono essere modificati durante i livelli dell'evento.\n<Title:Ricompense dell'evento>\nDopo aver completato la sfida di un livello per la prima volta, è possibile riscuotere una ricompensa demo nell'interfaccia dell'evento."
  },
  Activity_117837_ActivityName = {
    Text = "Dama delle Profondità"
  },
  Activity_117837_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Dama delle Profondità\", i Custodi possono utilizzare la squadra preimpostata dal sistema contenente Murphy per affrontare i livelli specificati un numero illimitato di volte.\nI Risvegliatori nella Formazione squadra non possono essere modificati durante i livelli dell'evento.\n<Title:Ricompense dell'evento>\nDopo aver completato la sfida di un livello per la prima volta, è possibile riscuotere una ricompensa demo nell'interfaccia dell'evento."
  },
  Activity_117838_ActivityName = {
    Text = "Divus: La Piuma d'Onice"
  },
  Activity_117838_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Divus: La Piuma d'Onice\", i Custodi possono utilizzare la squadra preimpostata dal sistema contenente Castor per affrontare i livelli specificati un numero illimitato di volte.\nI Risvegliatori nella Formazione squadra non possono essere modificati durante i livelli dell'evento.\n<Title:Ricompense dell'evento>\nDopo aver completato la sfida di un livello per la prima volta, è possibile riscuotere una ricompensa demo nell'interfaccia dell'evento."
  },
  Activity_117839_ActivityName = {
    Text = "Chiave della Porta"
  },
  Activity_117839_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Chiave della Porta\", i Custodi possono utilizzare la squadra preimpostata dal sistema contenente Tawil per affrontare i livelli specificati un numero illimitato di volte.\nI Risvegliatori nella Formazione squadra non possono essere modificati durante i livelli dell'evento.\n<Title:Ricompense dell'evento>\nDopo aver completato la sfida di un livello per la prima volta, è possibile riscuotere una ricompensa demo nell'interfaccia dell'evento."
  },
  Activity_119662_ActivityName = {
    Text = "Fiore di Melma"
  },
  Activity_119662_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Fiore di Melma\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono Lily per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_119663_ActivityName = {
    Text = "Soffio di Fertilità"
  },
  Activity_119663_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Soffio di Fertilità\", i Custodi possono utilizzare formazioni preimpostate dal sistema contenenti Thais per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida di uno stage per la prima volta, è possibile riscuotere le ricompense di prova dall'interfaccia dell'evento."
  },
  Activity_119664_ActivityName = {
    Text = "Divus: La Piuma d'Onice"
  },
  Activity_119664_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Divus: La Piuma d'Onice\", i Custodi possono utilizzare la squadra preimpostata dal sistema contenente Castor per affrontare i livelli specificati un numero illimitato di volte.\nI Risvegliatori nella Formazione squadra non possono essere modificati durante i livelli dell'evento.\n<Title:Ricompense dell'evento>\nDopo aver completato la sfida di un livello per la prima volta, è possibile riscuotere una ricompensa demo nell'interfaccia dell'evento."
  },
  Activity_119693_ActivityName = {
    Text = "Per la Chiave d'argento"
  },
  Activity_119693_ActivityPlot = {
    Text = "Completa la missione per reclamare 1 Risvegliatore Limitato a scelta!"
  },
  Activity_119693_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento, ogni Custode può selezionare 1 Risvegliatore tra 8 Risvegliatori SSR limitati dopo aver utilizzato la propria Abilità di posse 200 volte.\nL'elenco include: Doll: Inferno, Clementine, Corposant, Castor, Doresain, Kathigu-Ra, Pickman e Pollux.\nQuando un Custode seleziona un Risvegliatore che già possiede, le copie successive (dalla 2ª alla 16ª) verranno convertite in 1 Frammento di Risvegliatore e 50 Sedimento Radicale.\nDalla 17ª copia in poi, il Risvegliatore SSR limitato verrà convertito in 2 Frammenti di Gnosi Raffinati, 6 Frammenti di Gnosi e 250 Sedimento Radicale."
  },
  Activity_119693_BannerText = {
    Text = "Risvegliatore Limitato Gratuito"
  },
  Activity_119694_ActivityName = {
    Text = "Guida del Portatore dell'Alba"
  },
  Activity_119694_ActivityTips = {
    Text = "<Title:Regole dell'evento>\n1. I Custodi possono reclamare ricompense in \"Guida del Portatore dell'Alba\" dopo aver completato le missioni d'archivio designate.\n2. Dopo aver sbloccato gli \"Archivi Premium\", è possibile reclamare ricompense aggiuntive al completamento delle missioni.\n3. L'acquisto di questi \"Archivi Premium\" è a tempo limitato e non può essere effettuato dopo la scadenza. I Custodi sono invitati a effettuare gli acquisti con giudizio entro il 26 gennaio, ore 9:00.\n4. Nota bene: gli \"Archivi Premium\" sbloccati durante questo evento sono validi solo per questo evento. Si consiglia ai Custodi di spendere in modo razionale."
  },
  Activity_119694_BannerText = {
    Text = "Archivi Speciali a Tempo Limitato!"
  },
  Activity_119857_ActivityName = {
    Text = "Sovrano Dormiente"
  },
  Activity_119857_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Sovrano Dormiente\", i Custodi possono utilizzare formazioni preimpostate dal sistema che includono Tulu per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è consentito apportare modifiche ai Risvegliatori nella formazione squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_120495_ActivityName = {
    Text = "Pellegrinaggio dell'Eco: Regno Astrale IV"
  },
  Activity_120495_ActivityPlot = {
    Text = "Memoria d'Illusione sigillata e archiviata, un viaggio registrato nel passato. Nei momenti del ricordo, non dimenticare di offrire il tuo reverente Tributo."
  },
  Activity_120496_ActivityName = {
    Text = "Archivi del Ciclo Temporale"
  },
  Activity_120496_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Completa le missioni per ottenere ricompense negli Archivi del Ciclo Temporale
2. Gli Archivi di Necrovia restano accessibili in modo permanente
3. Sblocca gli Archivi Premium per ottenere ricompense extra al completamento delle missioni
Nota: gli Archivi Premium attivati hanno effetto solo in questo evento Archivi.]]
  },
  Activity_120954_ActivityName = {
    Text = "Aria Celestiale"
  },
  Activity_122195_ActivityName = {
    Text = "Sacramento Avvolto dalla Nebbia"
  },
  Activity_122195_ActivityPlot = {
    Text = "La luce dell'alba dissolve le sofferenze dei devoti, mentre le stelle fungono da vascello, trasportando fratelli e sorelle verso il reame esaltato.\nL'agnello smarrito danza e canta al cancello, adornato di candele-stella nell'eterna corte divina.\nEppure la nebbia dietro la porta è giunta da tempo in risposta al richiamo; questa nebbia inganna e raggira, solo per soddisfare i propri torti capricci.\nCosì sigilla l'\"alba\", sbarrando il sentiero verso la liberazione.\nQui, ella sarà testimone di un'altra fine del mondo."
  },
  Activity_122195_ActivityStageEndContent = {
    Text = "L'Evento è terminato. Attualmente, solo \"Il Cottage di Mouchette\" è disponibile."
  },
  Activity_122195_ActivityTips = {
    Text = "<Title:Panoramica dell'evento>\n1. Durante l'evento, i Custodi possono raccogliere le valute dell'evento \"Conchiglia Nebbiosa\", \"Sogno Nebbioso\" ed \"Essenza Nebbiosa\" attraverso la modalità a tempo limitato \"Il Sé Perduto\" e le \"Ricompense obiettivi\". \"Conchiglia Nebbiosa\", \"Sogno Nebbioso\" ed \"Essenza Nebbiosa\" possono essere utilizzate per acquistare oggetti nel \"Cottage di Mouchette\", tra cui l'esclusiva Ruota del destino SR dell'evento \"Luce dell'Intelletto\", Nucleo Luminoso, Nucleo puro e altro ancora.\n2. Durante l'evento, \"Collegamento Multiverso: Battesimo d'Argento e Sangue\" sarà temporaneamente sbloccato gratuitamente. Completare gli obiettivi dell'evento ti ricompenserà anche con l'avatar esclusivo dell'evento \"Con la Chiave d'Argento: Mouchette\"!\n\n<Title:Durata dell'evento>\n1. Dal 29 dicembre alle 9:00 al 12 gennaio alle 9:00 (GMT+8), tutte le modalità dell'evento saranno accessibili.\n2. Dal 12 gennaio alle 9:00 al 19 gennaio alle 9:00 (GMT+8), saranno disponibili solo il \"Cottage di Mouchette\" e le Ricompense obiettivi.\n\n<Title:Il Sé Perduto>\n1. \"Il Sé Perduto\" comprende 7 livelli, con 1 livello che si sblocca automaticamente ogni giorno.\n2. Ogni sfida consumerà 120 Menofina e le sfide completate con successo conferiranno la valuta dell'evento.\n3. Al completamento di un livello, la funzione \"Ricostituzione\" per quel livello sarà sbloccata. Nota bene: l'utilizzo della funzione \"Ricostituzione\" non conferirà Affinità.\n4. Puoi usare il Supporto Alumni per aiutarti a superare i livelli più facilmente.\n\n<Title:Cottage di Mouchette>\nCi sono tre negozi nel \"Cottage di Mouchette\", che aprono nei seguenti orari:\n \"Cantina dei materiali\": apre alle 9:00 del 29 dicembre.\n \"Camera dei sogni\": apre alle 9:00 del 30 dicembre.\n \"Atelier dell'essenza\": apre alle 9:00 del 31 dicembre.\nPuoi selezionare gli oggetti per l'acquisto diretto nei negozi.\n\n<Title:Bonus evento>\n1. I Custodi in possesso di specifici Risvegliatori o Ruote del destino (non è necessario schierarli) possono ottenere bonus di ottenimento aggiuntivi per \"Conchiglia Nebbiosa\", \"Sogno Nebbioso\" ed \"Essenza Nebbiosa\" nelle missioni di livello di \"Il Sé Perduto\", con i seguenti bonus specifici:\n Risvegliatore \"Mouchette\": Illuminare 0/1/2/3 e superiore, bonus del 20%/30%/40%/50%.\n Ruota del destino SSR \"Furia dell'Apocalisse\": Ascensione 0/1/2/3 e superiore, bonus del 20%/30%/40%/50%.\n Ruota del destino SR \"Luce dell'Intelletto\": Ascensione 0/1/2/3 e superiore, bonus del 20%/30%/40%/50%.\n2. I \"Bonus evento\" di diversi Risvegliatori o Ruote del destino sono calcolati in modo cumulativo.\n3. In particolare, le ricompense di primo completamento per le sfide a Difficoltà Follia non saranno influenzate dai \"Bonus evento\".\n\n<Title:Collegamento Multiverso>\n1. Durante l'evento, \"Collegamento Multiverso: Battesimo d'Argento e Sangue\" può essere sbloccato gratuitamente.\n2. Al termine dell'evento, i progressi d'indagine per \"Collegamento Multiverso: Battesimo d'Argento e Sangue\" saranno conservati. Completare gli eventi d'indagine non terminati durante il periodo dell'evento conferirà comunque ricompense d'indagine coerenti con quelle dell'evento. Se \"Collegamento Multiverso: Battesimo d'Argento e Sangue\" non è stato sbloccato durante l'evento, potrà comunque essere sbloccato dopo l'evento consumando \"Punto di partenza della realtà\" *3.\n3. A prescindere che sia avvenuto durante l'evento o meno, completare \"Collegamento Multiverso: Battesimo d'Argento e Sangue\" conferirà la \"Posse: Dal Regno della Nebbia\"."
  },
  Activity_122195_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_122196_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_122520_ActivityName = {
    Text = "Fantasma della Città Piovosa: Replica"
  },
  Activity_122520_ActivityPlot = {
    Text = "Un incontro predestinato ti attende nella pioggia umida e nebbiosa. Conosci il suo nome e il suo volto, e la sua voce ancora ti culla in una sensazione di quiete. \nMa ricorda: solo dèi e diavoli sono così disperati nel voler soddisfare i desideri umani. \nProva a indovinare. Chi è lei?"
  },
  Activity_122520_ActivityStageEndContent = {
    Text = "L'evento è terminato. Ora puoi partecipare solo al \"Forziere della Strega\"."
  },
  Activity_122520_ActivityTips = {
    Text = "<Title:Panoramica dell'evento>\n1. Durante l'evento, i Custodi possono raccogliere la valuta dell'evento attraverso la modalità a tempo limitato \"Bottega della Strega\" e le \"Ricompense obiettivi\". La valuta dell'evento può essere scambiata nella \"Cripta della Strega\" con ricompense oggetto, tra cui l'esclusiva Ruota del destino SR dell'evento \"Cappello a tesa larga della strega\", Pietra filosofale, Nucleo puro, Nucleo Luminoso e altro ancora.\n2. Durante l'evento, \"Operazioni Speciali: Ombra di Città di Renny\" sarà disponibile gratuitamente, e completando gli obiettivi dell'evento riceverai anche l'avatar esclusivo dell'evento \"Con la Chiave d'Argento: Narciso\"!\n\n<Title:Durata dell'evento>\n1. Dal 12 gennaio alle 9:00 al 26 gennaio alle 9:00 (GMT+8), tutti i contenuti dell'evento sono disponibili per la partecipazione.\n2. Dal 26 gennaio alle 9:00 al 2 febbraio alle 9:00 (GMT+8), solo la \"Cripta della Strega\" e le \"Ricompense obiettivi\" rimarranno disponibili, mentre gli altri contenuti saranno terminati e non accessibili.\n\n<Title: Bottega della Strega>\n1. \"Bottega della Strega\" comprende 5 livelli, con un livello che si sblocca automaticamente ogni 2 giorni.\n2. Ogni sfida consumerà 120 punti di Neuropeptide e le sfide completate con successo conferiranno la valuta dell'evento.\n3. Dopo aver completato un livello, la funzione \"Ricostituzione\" per quel livello sarà sbloccata. Nota bene: l'utilizzo della funzione \"Ricostituzione\" non conferirà tassi di sincronizzazione.\n4. Puoi usare il Supporto Alumni per aiutarti a superare i livelli più facilmente.\n\n<Title: Bonus evento>\n1. I Custodi in possesso di specifici Risvegliatori o Ruote del destino (non è necessario schierarli) possono ricevere bonus di ottenimento aggiuntivi per le ricompense \"Teschio di Bestia Pallida\", \"Teschio di Bestia Ombrosa\" e \"Teschio di Bestia Cremisi\" nelle missioni di \"Bottega della Strega\", con i seguenti bonus specifici:\n Risvegliatore \"Narciso\": Risveglio 0/1/2/3 e superiore, bonus del 20%/30%/40%/50%\n Ruota SSR \"Collezione più preziosa\": Ascensione 0/1/2/3 e superiore, bonus del 20%/30%/40%/50%\n Ruota SR \"Cappello a tesa larga della strega\": Ascensione 0/1/2/3 e superiore, bonus del 20%/30%/40%/50%\n2. I \"Bonus evento\" di diversi Risvegliatori o Ruote del destino sono calcolati in modo cumulativo.\n3. In particolare, le ricompense di primo completamento per la sfida a Difficoltà Frenesia non saranno influenzate dai \"Bonus evento\".\n\n<Title: Cripta della Strega>\n1. Ci sono tre \"Cripte della Strega\", con i seguenti orari di apertura:\n \"Merci scaccia-pensieri\": 12 gennaio, 9:00 - 2 febbraio, 9:00.\n \"Tesori splendidi\": 14 gennaio, 9:00 - 2 febbraio, 9:00.\n \"Curiosità da collezione\": 16 gennaio, 9:00 - 2 febbraio, 9:00.\n2. Ogni scambio consumerà 750 \"Teschio di Bestia Pallida\"/\"Teschio di Bestia Ombrosa\"/\"Teschio di Bestia Cremisi\", assegnando casualmente cinque ricompense oggetto dalla cripta.\n3. Le ricompense oggetto di ciascuna cripta sono suddivise in \"Oggetti Speciali\" e \"Oggetti comuni\". Durante i ripristini, la quantità rimanente delle ricompense degli oggetti specificati può essere ripristinata al limite massimo, con le seguenti regole specifiche:\n(1) Per i primi due ripristini: quando non rimangono più \"Oggetti Speciali\", il Custode può scegliere di ripristinare. Dopo il ripristino, le quantità rimanenti sia degli \"Oggetti Speciali\" che degli \"Oggetti comuni\" saranno ripristinate al limite massimo; in alternativa, il Custode può scegliere di continuare a scambiare, e quando non rimangono neanche \"Oggetti comuni\", sarà necessario effettuare un ripristino per continuare gli scambi.\n(2) A partire dal terzo ripristino: un ripristino può essere eseguito solo quando non rimangono più \"Oggetti comuni\", il che riporterà la quantità rimanente di \"Oggetti comuni\" al limite massimo, mentre gli \"Oggetti Speciali\" non verranno più ripristinati.\n\n<Title: Operazioni Speciali>\n1. Durante l'evento, \"Operazioni Speciali: Ombra di Città di Renny\" sarà disponibile gratuitamente.\n2. Al termine dell'evento, i progressi d'indagine per \"Operazioni Speciali: Ombra di Città di Renny\" saranno conservati. Se \"Operazioni Speciali: Ombra di Città di Renny\" non è stata sbloccata durante l'evento, potrà comunque essere sbloccata dopo l'evento consumando \"Punto di partenza della realtà\" *7.\n3. Indipendentemente dal periodo dell'evento, completare \"Operazioni Speciali: Ombra di Città di Renny\" conferirà \"Chiave: Vero aspetto della nebbia grigia\"."
  },
  Activity_122520_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_122521_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_122803_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_122803_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Mouchette\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_122804_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_122804_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Mouchette\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_122827_ActivityName = {
    Text = "Grazia della Proliferazione"
  },
  Activity_122827_ActivityTips = {
    Text = [[
<Title:Panoramica>
Durante il periodo dell'evento, i Custodi possono ricevere le ricompense corrispondenti in "Grazia della Proliferazione" al completamento degli obiettivi designati.]]
  },
  Activity_122827_BannerText = {
    Text = "Ottieni la skin gratis!"
  },
  Activity_123150_ActivityName = {
    Text = "Cacciatrice di Teschi"
  },
  Activity_123150_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Cacciatrice di Teschi\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono Daffodil per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_123151_ActivityName = {
    Text = "Signore di Necrovia"
  },
  Activity_123151_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Signore di Necrovia\", i Custodi possono utilizzare una formazione preimpostata dal sistema che include Doresain per affrontare il livello designato un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione.\n<Title:Ricompense dell'evento>\nAl primo completamento della sfida del livello, è possibile riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_123152_ActivityName = {
    Text = "Apostolo del mare"
  },
  Activity_123152_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Apostolo del mare\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono Miryam per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscattare le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_123322_ActivityName = {
    Text = "Archivi del Gelo d'Argento"
  },
  Activity_123322_ActivityTips = {
    Text = "<Title:Regole dell'Evento>\n1. I Custodi possono riscattare le ricompense in \"Archivi del Gelo d'Argento\" dopo aver completato le missioni archivio designate.\n2. Gli \"Archivi del Gelo d'Argento\" termineranno il 12 gennaio alle 15:00 (GMT+8).\n3. Dopo aver sbloccato gli \"Archivi Premium\", sarà possibile riscattare ricompense aggiuntive al completamento delle missioni.\n4. Nota bene: gli \"Archivi Premium\" sbloccati durante questo evento sono validi solo per questo evento. Si consiglia ai Custodi di spendere in modo razionale."
  },
  Activity_123322_BannerText = {
    Text = "Archivi Speciali a Tempo Limitato!"
  },
  Activity_123323_ActivityName = {
    Text = "Danza della Capra Dorata"
  },
  Activity_123323_ActivityTips = {
    Text = "<Title:Regole dell'Evento>\n1. I Custodi possono riscattare le ricompense in \"Danza della Capra Dorata\" dopo aver completato le missioni archivio designate.\n2. \"Danza della Capra Dorata\" terminerà il 26 gennaio alle 9:00 (GMT+8).\n3. Dopo aver sbloccato gli \"Archivi Premium\", potrai riscattare ricompense extra al completamento delle missioni.\n4. Nota bene: gli \"Archivi Premium\" sbloccati in questo evento sono validi solo durante questo evento. I Custodi sono invitati a spendere in modo oculato e razionale."
  },
  Activity_123323_BannerText = {
    Text = "Archivi Speciali a Tempo Limitato!"
  },
  Activity_124049_ActivityName = {
    Text = "Cervello Corrotto"
  },
  Activity_124049_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Cervello Corrotto\", i Custodi possono utilizzare la squadra preimpostata dal sistema che include \"Doll: Inferno\" per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, è possibile riscattare le ricompense demo nell'interfaccia dell'evento."
  },
  Activity_124050_ActivityName = {
    Text = "Apostolo del mare"
  },
  Activity_124050_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Apostolo del mare\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono Miryam per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscattare le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_124052_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_124053_ActivityName = {
    Text = "Regina delle Spine"
  },
  Activity_124053_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Regina delle Spine\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono Wanda per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_124800_ActivityName = {Text = "My Turn!"},
  Activity_124801_ActivityName = {
    Text = "Inversione di Fase"
  },
  Activity_124801_ActivityPlot = {
    Text = "Voglio che tutti giochino a Carte Cosmiche!\nUn visitatore proveniente da un'altra linea temporale è entrato accidentalmente nello spazio Traphase, trasformandolo in qualcosa di radicalmente diverso da ciò che era.\nPer invertire nuovamente lo spazio, i Custodi di diverse linee temporali devono stabilire chi tra loro sia il più forte e sfidare questo visitatore."
  },
  Activity_124801_ActivityTips = {
    Text = "<Title:Panoramica dell'evento>\n1. Durante l'evento, i Custodi possono partecipare a \"Traphase\" per completare gli obiettivi in \"Ricompense degli Obiettivi\" e riscattare le \"Ghiande Magiche\".\n2. Le \"Ghiande Magiche\" possono essere utilizzate per riscattare abbondanti ricompense in \"Round Wonders\", tra cui l'avatar esclusivo dell'evento \"Tocca a Me: Carta Cosmica\", 10 emote esclusive dell'evento, nonché \"Frammento di Sogno\", \"Scintilla Onirica\" e altro ancora.\n3. Durante l'evento, \"Connessione Multidimensionale: Il Mio Turno\" sarà disponibile gratuitamente!\n4. Durante l'evento, per i Custodi che hanno completato \"Connessione Multidimensionale: Il Mio Turno: Visita dello Straniero\", lo sfondo di battaglia di \"Traphase\" sarà temporaneamente sostituito con \"Il Mio Turno: Mindscape\".\n\n<Title:Ricompense degli Obiettivi>\n1. \"Ricompense degli Obiettivi\" include \"Arcane Trial\", \"Honor Trial\" e \"Threshold Trial\". I Custodi possono completare gli obiettivi per riscattare le \"Ghiande Magiche\".\n2. Negli obiettivi di \"Arcane Trial\", ogni 3 Risvegliatori nemici sconfitti si ottengono 10 \"Ghiande Magiche\", fino a un massimo di 50 volte. Ogni 6 Esaltazioni scatenate si ottengono 10 \"Ghiande Magiche\", fino a un massimo di 50 volte. Ogni 20 Carte giocate si ottengono 10 \"Ghiande Magiche\", fino a un massimo di 50 volte.\n3. I Risvegliatori, le Ruote del destino e le Posse sbloccati temporaneamente tramite gli Argomenti Premium conteranno regolarmente ai fini dei conteggi delle vittorie e delle carte giocate.\n\n<Title:Round Wonders>\n1. I Custodi possono accumulare \"Ghiande Magiche\" per riscattare le ricompense corrispondenti. Accumulare 3.600 \"Ghiande Magiche\" sblocca tutte le ricompense principali, e accumulare 6.000 \"Ghiande Magiche\" sblocca tutte le ricompense!\n2. Completare \"Il Mio Turno: Visita dello Straniero\" sblocca le ricompense per l'accumulo di 100–900 \"Ghiande Magiche\", e completare \"Il Mio Turno: Cosmo Riforgiato\" sblocca le ricompense per l'accumulo di 1.000–6.000 \"Ghiande Magiche\".\n\n<Title:Connessione Multidimensionale>\n1. Durante l'evento, \"Connessione Multidimensionale: Il Mio Turno\" sarà disponibile gratuitamente.\n2. Al termine dell'evento, i progressi dell'operazione di \"Connessione Multidimensionale: Il Mio Turno\" verranno mantenuti. Se \"Connessione Multidimensionale: Il Mio Turno\" non è stato sbloccato durante l'evento, può comunque essere sbloccato dopo la fine dell'evento spendendo \"Punto di partenza della realtà\" *3.\n3. Indipendentemente dal fatto che avvenga o meno durante il periodo dell'evento, completare \"Connessione Multidimensionale: Il Mio Turno\" ricompenserà con la \"Posse: Apertura della Taverna\".\n\n<Title:Durata dell'evento>\nQuesto evento è disponibile solo dal 16 marzo alle 9:00 al 30 marzo alle 9:00 (GMT+8). L'evento termina dopo il 30 marzo alle 9:00 (GMT+8). Custodi, ricordatevi di riscattare le vostre ricompense in \"Round Wonders\"."
  },
  Activity_124801_BannerText = {
    Text = "Evento speciale a tempo limitato!"
  },
  Activity_124801_UnlockConditionExplanation = {
    Text = "Clear Faded Legacy 3-2: Normal"
  },
  Activity_124834_ActivityName = {
    Text = "Incontro nella Nebbia"
  },
  Activity_124834_ActivityPlot = {
    Text = "Morimens × Sequenza della Nebbia\nInvito Speciale Collaborazione\n\"Mi chiamo Mouchette, investigatrice di... Oh giusto, non sono più l'avanguardia di A.U.G.E. Lasciate che mi presenti di nuovo—sono Mouchette, solo una ragazza dolce e carina.\""
  },
  Activity_124834_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nCompleta Eredità Sbiadita Cap. 1 \"Segreto orientale\" durante l'evento \"Incontro nella Nebbia\" per ottenere gratuitamente la nuova Risvegliatrice SSR Limitata \"Mouchette\"!\nDalla 2ª alla 16ª volta in cui si ottiene la stessa Risvegliatrice SSR, ciascuna verrà convertita in 1 Frammento di Risvegliatore corrispondente e 50 Sedimenti Radicali; a partire dalla 17ª volta in poi, la Risvegliatrice SSR limitata verrà convertita in 2 Frammenti di Gnosi Raffinati, 6 Frammenti di Gnosi e 250 Sedimenti Radicali."
  },
  Activity_124834_BannerText = {
    Text = "Risvegliatore Limitato Gratuito"
  },
  Activity_124981_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_124982_ActivityName = {
    Text = "Paziente Dissociativo: Caos"
  },
  Activity_124982_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Paziente Dissociativo: Caos\", i Custodi possono utilizzare le squadre preimpostate dal sistema contenenti \"24\" per affrontare i livelli designati un numero illimitato di volte.\nQuando si giocano i livelli dell'evento, non è possibile apportare modifiche al Risvegliatore nella Formazione squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida di un livello per la prima volta, puoi riscuotere le ricompense demo dall'interfaccia dell'evento."
  },
  Activity_124983_ActivityName = {
    Text = "Paziente Dissociativo: Caro"
  },
  Activity_124983_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Paziente Dissociativo: Caro\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono \"24\" per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_124984_ActivityName = {
    Text = "Poema Senza Nome"
  },
  Activity_124984_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Poema Senza Nome\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono Horla per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscattare le ricompense demo nell'interfaccia dell'evento."
  },
  Activity_124985_ActivityName = {
    Text = "Paziente Dissociativo: Aequor"
  },
  Activity_124985_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Paziente Dissociativo: Aequor\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono \"24\" per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, è possibile riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_124986_ActivityName = {
    Text = "Paziente Dissociativo: Ultra"
  },
  Activity_124986_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Paziente Dissociativo: Ultra\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono \"24\" per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscattare le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_124987_ActivityName = {
    Text = "Guarigione Molteplice: Replica"
  },
  Activity_124987_ActivityPlot = {
    Text = "Isteria. Chiamatela mania, chiamatela disgregazione della mente; in quest'epoca, la diagnosi è una condanna a morte. Per fortuna, gli scienziati e gli investigatori di Mythag sono posseduti da una follia tutta loro: sono determinati a sconfiggere questo terrore."
  },
  Activity_124987_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente è disponibile solo la \"Dissezione dell'Ego\"."
  },
  Activity_124987_ActivityTips = {
    Text = "<Title:Panoramica dell'Evento>\n1. Durante il periodo dell'evento, i Custodi possono raccogliere la valuta evento \"Puzzle della Memoria\" attraverso le modalità a tempo limitato \"Codice della Memoria\", \"Accumulo Maniacale\" e \"Ricompense Obiettivi\". I \"Puzzle della Memoria\" possono essere utilizzati per acquistare oggetti nella \"Dissezione dell'Ego\", tra cui la Ruota del destino SR esclusiva dell'evento \"Determinazione del Merluzzo Argenteo\", Nucleo di Lumen, Nucleo Puro e altro ancora. \n2. Durante il periodo dell'evento, \"Registro Operazioni Speciali: Fissione Serena\" sarà temporaneamente sbloccato gratuitamente, e il completamento degli obiettivi dell'evento garantirà anche l'avatar esclusivo dell'evento \"In Nome della Chiave d'Argento: '24'\"!\n\n<Title:Durata dell'Evento>\n1. 23 febbraio, 9:00 - 9 marzo, 9:00 (GMT+8), tutte le modalità evento sono disponibili. \n2. 9 marzo, 9:00 - 16 marzo, 9:00 (GMT+8), saranno disponibili solo la \"Dissezione dell'Ego\" e le Ricompense Obiettivi. \n\n<Title:Codice della Memoria>\n1. Il \"Codice della Memoria\" è composto da 5 fasi, con 1 fase che si sblocca automaticamente ogni 2 giorni. \n2. Ogni sfida consumerà 120 Menofina, e le sfide completate con successo forniranno valuta evento. \n3. Dopo aver superato una fase, la funzione \"Rievocazione\" per quella fase sarà sbloccata. Nota bene: l'uso della funzione \"Rievocazione\" non garantirà Affinità. \n4. È possibile utilizzare il Supporto degli Alumni e la \"Risonanza: Sindrome Dissociativa\" per superare le fasi più facilmente. \n\n<Title:Bonus Razionale>\n1. I Custodi che possiedono specifici Risvegliati o Ruote del destino (non è necessario che siano schierati) possono ricevere bonus aggiuntivi alla raccolta di \"Puzzle della Memoria\" nelle ricompense delle missioni del \"Codice della Memoria\". I bonus specifici sono i seguenti: \n Risvegliato \"24\": Illuminazione 0/1/2/3 e superiore, bonus 20%/30%/40%/50%. \n Ruota del destino SSR \"Divoramento Aberrante\": Ascensione 0/1/2/3 e superiore, bonus 20%/30%/40%/50%. \n Ruota del destino SR \"Determinazione del Merluzzo Argenteo\": Ascensione 0/1/2/3 e superiore, bonus 20%/30%/40%/50%. \n2. I \"Bonus Razionali\" di diversi Risvegliati o Ruote del destino saranno calcolati in modo additivo. \n3. Da notare che la ricompensa per il primo completamento delle sfide a Difficoltà Follia non sarà influenzata dal \"Bonus Razionale\". \n\n<Title:Risonanza: Sindrome Dissociativa>\n1. I Custodi possono ottenere il \"Cuore della Scissione\" completando gli obiettivi dell'evento. \n2. Consumare il \"Cuore della Scissione\" per attivare la \"Risonanza: Sindrome Dissociativa\" garantirà i seguenti bonus: \n(1) Potenziamento dei Custodi nelle modalità evento \"Codice della Memoria\" e \"Registro Operazioni Speciali: Fissione Serena\", rendendo le sfide più semplici. \n(2) Miglioramento delle ricompense ottenute dopo il completamento delle sfide del \"Codice della Memoria\". \n(3) Attivazione della modalità evento \"Accumulo Maniacale\". \n\n<Title: Accumulo Maniacale>\n1. Dopo aver attivato la risonanza \"Diagnosi: Personalità Frantumata\", riceverai automaticamente 60 \"Puzzle della Memoria α\" ogni ora, con un accumulo massimo di 25 ore. \n2. Dopo aver attivato la risonanza \"Sintonia Cognitiva\", riceverai automaticamente 30 \"Puzzle della Memoria β\" ogni ora, con un accumulo massimo di 25 ore. \n\n<Title:Registro Operazioni Speciali>\n1. Durante il periodo dell'evento, \"Registro Operazioni Speciali: Fissione Serena\" può essere sbloccato gratuitamente. \n2. Al termine dell'evento, i progressi dell'indagine per \"Registro Operazioni Speciali: Fissione Serena\" saranno conservati, e il completamento di eventuali eventi d'indagine non conclusi durante il periodo dell'evento garantirà comunque ricompense d'indagine coerenti con il periodo dell'evento. Se \"Registro Operazioni Speciali: Fissione Serena\" non è stato sbloccato durante il periodo dell'evento, potrà comunque essere sbloccato dopo l'evento consumando \"Soglia della Realtà\" * 7. \n3. Indipendentemente dal periodo dell'evento, il completamento di \"Registro Operazioni Speciali: Fissione Serena\" garantirà \"Seguito: Tutto di Lei\". \n\n<Title:Compensazione per Riemissione>\n1. I Custodi che hanno precedentemente sbloccato \"Registro Operazioni Speciali: Fissione Serena\" riceveranno una compensazione di \"Puzzle della Memoria α\" * 700 al momento del nuovo sblocco durante questo evento di riemissione. \n2. I Custodi che hanno precedentemente ottenuto l'avatar esclusivo dell'evento \"In Nome della Chiave d'Argento: '24'\" convertiranno automaticamente il duplicato in \"Invito dell'Informe\" * 1. \n3. I Custodi che hanno precedentemente ottenuto il materiale di attivazione \"Cuore della Scissione\" convertiranno automaticamente ogni \"Cuore della Scissione\" in eccesso in \"Buono Rosa\" * 5000. \n"
  },
  Activity_124987_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_124988_ActivityName = {
    Text = "Mietitrice di Anime"
  },
  Activity_124988_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Mietitrice di Anime\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono Helot-catena per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscattare le ricompense demo nell'interfaccia dell'evento."
  },
  Activity_125364_ActivityName = {
    Text = "Sussurri di Huangpu"
  },
  Activity_125364_ActivityPlot = {
    Text = "Potere, lussuria e decadenza dorata. Nelle profondità della magione, sull'altare sacrificale cosparso di corpi senza vita, l'essere ancestrale aprì lentamente I Suoi Occhi.\nAh, ma questa non è una storia terrificante. Lei vi \"ama\", vi \"proteggerà\" per sempre... Intende elargirvi tutto il \"meglio in assoluto\"."
  },
  Activity_125364_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente è disponibile solo \"Offerta Desolata\"."
  },
  Activity_125364_ActivityTips = {
    Text = "<Title:Panoramica dell'evento>\n1. Durante l'evento, i Custodi possono raccogliere la valuta dell'evento \"Caramella allo sciroppo di pera\" attraverso la modalità a tempo limitato \"Matriarca d'ossidiana\" e le \"Ricompense obiettivi\". \"Caramella allo sciroppo di pera\" può essere scambiata con ricompense in \"Offerta desolata\", tra cui l'esclusiva Ruota del destino SR dell'evento \"Richiamo della Magnolia\", Nucleo Luminoso, Nucleo puro, Frammento Eterico, Cristallo Mimetico e altro ancora.\n\n<Title:Matriarca d'ossidiana>\n1. \"Matriarca d'ossidiana\" è composta da 9 livelli di materiali che possono essere affrontati direttamente in battaglia senza esplorazione, con un livello che si apre ogni giorno.\n2. Ogni sfida consumerà 120 Menofina e le sfide completate con successo conferiranno materiali di coltivazione e valuta dell'evento.\n3. Dopo aver superato un livello, si sbloccherà la funzione \"Ricostituzione\" per quel livello. Nota bene: l'utilizzo della funzione \"Ricostituzione\" non conferirà Affinità.\n4. Puoi usare il Supporto Alumni per aiutarti a superare i livelli più facilmente.\n\n<Title:Bonus evento>\n1. I Custodi che possiedono specifici Risvegliatori o Ruote del destino (non è necessario schierarli) possono ottenere bonus di ottenimento aggiuntivi per \"Caramella allo sciroppo di pera\" nelle missioni di livello di \"Matriarca d'ossidiana\" (inclusa la Ricostituzione). I bonus specifici sono i seguenti:\n Risvegliatore \"Xu\": Illuminare 0/1/2/3 e superiore, bonus del 20%/30%/40%/50%\n Ruota del destino SSR \"Rimpianti Vani\": Ascensione 0/1/2/3 e superiore, bonus del 20%/30%/40%/50%\n Ruota del destino SR \"Richiamo della Magnolia\": Ascensione 0/1/2/3 e superiore, bonus del 20%/30%/40%/50%\n2. I \"Bonus evento\" di diversi Risvegliatori o Ruote del destino saranno calcolati in modo cumulativo.\n3. In particolare, le ricompense della prima sfida completata a Difficoltà Follia non saranno influenzate dai suddetti bonus.\n\n<Title:Offerta desolata>\n1. Ogni \"Offerta\" consumerà 750 \"Caramella allo sciroppo di pera\" e conferirà casualmente cinque ricompense oggetto da \"Offerta desolata\".\n2. Le ricompense oggetto di \"Offerta desolata\" sono suddivise in \"Oggetti Speciali\" e \"Oggetti comuni\". Al momento del ripristino, la quantità rimanente delle ricompense degli oggetti speciali può essere ripristinata al limite massimo, con le seguenti regole specifiche:\n(1) Per i primi 5 ripristini: quando non rimangono più \"Oggetti Speciali\", i Custodi possono scegliere di ripristinare, reimpostando le quantità rimanenti di \"Oggetti Speciali\" e \"Oggetti comuni\" al limite massimo; i Custodi possono anche scegliere di continuare a scambiare, ma quando non ci sono più \"Oggetti comuni\", è obbligatorio effettuare un ripristino per continuare gli scambi.\n(2) A partire dal 6° ripristino: un ripristino può essere effettuato solo quando non rimangono più \"Oggetti comuni\", e il ripristino riporterà la quantità rimanente di \"Oggetti comuni\" al limite massimo, mentre gli \"Oggetti Speciali\" non verranno più ripristinati.\n\n<Title:L'errante>\n1. Durante l'evento, \"Sussurri dietro il ventaglio\" può essere sbloccato gratuitamente.\n2. Al termine dell'evento, i progressi d'indagine per \"Sussurri dietro il ventaglio\" saranno conservati. Completare qualsiasi evento d'indagine non terminato durante l'evento conferirà comunque le stesse ricompense d'indagine del periodo dell'evento. Se \"Sussurri dietro il ventaglio\" non è stato sbloccato durante l'evento, può comunque essere sbloccato dopo la fine dell'evento consumando \"Punto di partenza della realtà\"*3.\n3. A prescindere che sia durante l'evento o meno, completare \"L'errante: Sussurri dietro il ventaglio\" ti conferirà la \"Posse: Echi del maniero\".\n\n<Title:Durata dell'evento>\n1. Dal 26 gennaio alle 9:00 al 9 febbraio alle 9:00 (GMT+8), tutti i contenuti della panoramica dell'evento sono disponibili per la partecipazione.\n2. Dal 9 febbraio alle 9:00 al 16 febbraio alle 9:00 (GMT+8), rimarranno disponibili solo \"Offerta desolata\" e le \"Ricompense obiettivi\", mentre tutti gli altri contenuti saranno terminati e non accessibili.\n3. Dopo il 16 febbraio alle 9:00 (GMT+8), le \"Caramella allo sciroppo di pera\" non scambiate saranno convertite al tasso di 40 \"Rosa dorata\". Controlla la casella di posta per riscattarle in tempo."
  },
  Activity_125364_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_125366_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_125366_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Xu\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_125367_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_125368_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_125368_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Xu\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_126275_ActivityName = {
    Text = "Tessitrice Vincolata"
  },
  Activity_126275_ActivityPlot = {
    Text = "La ruota gira dolcemente, ruotando attraverso le ere senza sosta. Danza lungo i filamenti d'argento, o Grande Tessitrice. Poiché il destino è il palcoscenico da cui non puoi mai fuggire.\nGiudice. Redentrice. Padrona. Prigioniera…\nDal momento in cui hai calcato queste assi, il ruolo che dovevi interpretare non era più una tua scelta."
  },
  Activity_126275_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente, solo i \"Souvenir del Teatro\" sono disponibili."
  },
  Activity_126275_ActivityTips = {
    Text = "<Title:Panoramica dell'evento>\nDurante l'evento, i Custodi possono raccogliere la valuta dell'evento \"Biglietto A-Reserve\" attraverso le modalità a tempo limitato \"Il Palcoscenico della Marionetta\" e \"Obiettivi\". I \"Biglietti A-Reserve\" possono essere scambiati per ricompense presso i \"Souvenir del Teatro\", tra cui l'esclusiva Ruota del destino SR \"Rota Fortunae\", Nucleo etereo, Nucleo puro, Frammento eterico, Cristallo mimetico e altro.\n\n<Title:Il Palcoscenico della Marionetta>\n1. \"Il Palcoscenico della Marionetta\" contiene 5 livelli, con 1 livello sbloccato ogni 2 giorni.\n2. Ogni sfida costa \"Menofina\" × 120. Completare con successo una sfida ricompensa con materiali di potenziamento e valuta dell'evento.\n3. Dopo aver completato un livello, la funzione \"Ricostituzione\" per quel livello viene sbloccata. Nota bene: l'Affinità non può essere ottenuta utilizzando la funzione \"Ricostituzione\".\n4. Puoi utilizzare il Supporto Alumni per aiutarti a completare i livelli più facilmente.\n\n<Title:Bonus evento>\n1. I Custodi che possiedono specifici Risvegliatori o Ruote del destino (non è necessario che siano schierati) possono ottenere bonus aggiuntivi sui drop dei \"Biglietti A-Reserve\" nelle ricompense delle missioni de \"Il Palcoscenico della Marionetta\" (inclusa la Ricostituzione). I bonus specifici sono i seguenti:\n·Risvegliatore \"Arachne\": Illuminare 0/1/2/3 o superiore, bonus 20%/30%/40%/50%\n·Ruota del destino SSR \"Eternal Weave\": Ascensione 0/1/2/3 o superiore, bonus 20%/30%/40%/50%\n·Ruota del destino SR \"Rota Fortunae\": Ascensione 0/1/2/3 o superiore, bonus 20%/30%/40%/50%\n2. Il \"Bonus evento\" di diversi Risvegliatori o Ruote del destino viene calcolato in modo cumulativo.\n3. In particolare, le ricompense del primo completamento per la Difficoltà Follia non sono influenzate dai bonus sopra indicati.\n\n<Title: Souvenir del Teatro>\n1. Ogni \"Scambio Souvenir\" costa 750 \"Biglietti A-Reserve\" e concede casualmente cinque oggetti ricompensa dai \"Souvenir del Teatro\".\n2. Gli oggetti ricompensa nei \"Souvenir del Teatro\" sono divisi in \"Oggetti Speciali\" e \"Oggetti Comuni\". Un reset può ripristinare la quantità rimanente delle ricompense degli Oggetti Speciali al massimo. Le regole specifiche sono le seguenti:\n(1) Primi 5 Reset: Quando gli \"Oggetti Speciali\" non hanno quantità rimanente, i Custodi possono scegliere di effettuare un reset, che ripristinerà le quantità rimanenti sia degli \"Oggetti Speciali\" che degli \"Oggetti Comuni\" al limite; oppure possono scegliere di continuare a scambiare. Quando anche gli \"Oggetti Comuni\" non hanno quantità rimanente, è necessario effettuare un reset per continuare a scambiare.\n(2) A partire dal 6° Reset: Un reset può essere effettuato solo quando gli \"Oggetti Comuni\" non hanno quantità rimanente. Il reset ripristinerà la quantità rimanente degli \"Oggetti Comuni\" al limite, mentre gli \"Oggetti Speciali\" non verranno più ripristinati.\n\n<Title:Durata dell'evento>\n1. 20 aprile, 9:00 – 18 maggio, 9:00 (GMT+8): Tutte le modalità dell'evento sono disponibili.\n2. 4 maggio, 9:00 – 11 maggio, 9:00 (GMT+8): Solo \"Souvenir del Teatro\" e \"Obiettivi\" sono disponibili.\n3. Dopo l'11 maggio, 9:00 (GMT+8): Tutti i \"Biglietti A-Reserve\" rimanenti non riscattati verranno convertiti al tasso di \"Rosa dorata\" × 40 per biglietto. Ricordati di controllare le tue ricompense."
  },
  Activity_126275_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_126365_ActivityName = {
    Text = "Archivi del Destino"
  },
  Activity_126365_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Ottieni ricompense negli Archivi del Destino completando le missioni designate.
2. Le missioni sono suddivise in gruppi; un gruppo si sblocca ogni giorno dopo l'inizio dell'evento.
3. Sbloccare gli Archivi del Pellegrinaggio garantisce ricompense aggiuntive al completamento delle missioni.
4. Nota: gli Archivi Premium attivati hanno effetto solo in questo evento Archivi.]]
  },
  Activity_126366_ActivityName = {
    Text = "Pellegrinaggio dell'Eco: Regno Astrale V"
  },
  Activity_126366_ActivityPlot = {
    Text = "Memoria d'Illusione sigillata e archiviata, un viaggio registrato nel passato. Nei momenti del ricordo, non dimenticare di offrire il tuo reverente Tributo."
  },
  Activity_126492_ActivityName = {
    Text = "Soliloqui di Panlong"
  },
  Activity_126492_ActivityTips = {
    Text = "<Title:Soliloqui di Panlong>\nQuesto evento Archivi include 8 pacchetti regalo; il primo pacchetto può essere riscattato gratuitamente.\nDopo aver acquistato \"Soliloqui di Panlong\", potrai riscattare immediatamente il 2° pacchetto e sbloccare i pacchetti dal 3° all'8° dopo specifici periodi di attesa.\nOttieni fino a \"Argento\" *20.000, \"Nucleo Luminoso\" *30, \"Maestro del Ciclo\", \"Orizzonte Prototipo\" e altro ancora. Acquista prima del 26 gennaio alle 9:00 per ricevere in aggiunta l'avatar esclusivo \"Dietro il Ventaglio\" e \"Invito del Senza Forma\" *10!\nGli acquisti effettuati dopo tale data non includeranno queste ricompense esclusive a tempo limitato. Dopo l'acquisto, la durata dell'archivio diventa permanente e si chiuderà solo il giorno dopo aver riscattato tutti i pacchetti regalo.\n\"Soliloqui di Panlong\" è disponibile per un tempo limitato; completa l'acquisto prima del 23 febbraio alle 9:00."
  },
  Activity_126492_BannerText = {
    Text = "Archivi Speciali a Tempo Limitato!"
  },
  Activity_129488_ActivityName = {
    Text = "Ferrovia Celeste Frenetica"
  },
  Activity_129488_ActivityPlot = {
    Text = "Comandi frenetici squarciarono il salone, sovrastando il ronzio costante del treno.\n\"Salvador, la terza carrozza ha bisogno di rinforzi, per favore!\"\n\"Wanda, spingi le tue marionette controllate verso il retro; ci stanno raggiungendo!\"\n\"Ryker! Smettila di flirtare! Vieni ad aiutarmi a liberarmi del tipo inquietante fuori dalla mia finestra!\"\nNello scompartimento di lusso, eri troppo sopraffatto per notare una piccola figura che si infilava nella tua tasca.\n\"Hehe, ora sì che si fa interessante.\"\n\"Ho catturato delle riprese di prima qualità~ È ora che il piccolo aiutante 'N' faccia la sua comparsa!\""
  },
  Activity_129488_ActivityTips = {
    Text = "<Title:Panoramica dell'evento>\nOttieni ricompense esclusive tramite \"Traccia le Tracce\" durante l'evento. Una volta terminato l'evento, queste ricompense a tempo limitato non saranno più disponibili, quindi assicurati di riscattarle in tempo.\nLa partecipazione garantisce una compensazione di livello per la tua squadra: i Risvegliatori sotto il Livello 60, Livello Abilità 5, Livello Presagio di Follia 6 o Livello Attitudine Forgianima 5 verranno potenziati a questi minimi. I Custodi sotto il Livello 60 verranno anch'essi compensati al Livello 60 per la durata di questa sfida.\n\n<Title:Operazioni Speciali>\nDurante l'evento, \"Operazioni Speciali: Espresso del Festival di Primavera\" è accessibile gratuitamente.\nI tuoi progressi vengono mantenuti dopo la fine dell'evento. Se non sbloccato durante il periodo dell'evento, \"Espresso del Festival di Primavera\" potrà comunque essere accessibile in seguito consumando 7 \"Punto di partenza della realtà\".\nCompletare \"Espresso del Festival di Primavera\" garantirà \"Posse: Scintille di Fine Anno\", indipendentemente dal periodo dell'evento.\n<Title:Ferrovia Celeste Frenetica>\nUna sfida permanente basata sulle regole del \"Regno Astrale\". Affronta vari boss d'indagine attraverso incontri dinamici e casuali!\nLa tua capacità di reliquie è ampliata, permettendoti di possedere fino a 36 reliquie contemporaneamente.\nI Custodi possono ora possedere e potenziare potenti effetti di \"Risonanza\" da 3 diverse azioni d'indagine contemporaneamente.\nOgni volta che viene utilizzata la Gnosi d'Emergenza, guadagnerai il 20% in meno di Punti VIP in questa sfida; pianifica le tue strategie tattiche con estrema cautela.\nPuoi uscire a metà per salvare i tuoi progressi, ma le statistiche della squadra non si sincronizzeranno con i potenziamenti esterni. I progressi vengono mantenuti per 7 giorni dall'ultima sessione; se non ripresi entro questa finestra, la partita sarà considerata abbandonata.\n\n<Title:Lista VIP>\n1. Durante il periodo dell'evento, i record nella \"Lista VIP\" verranno mantenuti e si azzereranno secondo il ciclo degli Eventi Mythag dopo la fine dell'evento.\n2. La \"Lista VIP\" registrerà i Custodi che si sono distinti nelle sfide. I Custodi che sfidano almeno una volta durante ogni periodo di Evento Mythag e guadagnano con successo \"Punti VIP\" verranno inseriti nella \"Lista VIP\".\n3. La classifica nella \"Lista VIP\" si baserà sul massimo di \"Punti VIP\" guadagnati in una singola sfida e sul numero minimo di \"Turni\" utilizzati. È possibile ripetere le sfide per migliorare la classifica.\n\n<Title:Durata dell'evento>\n1. Dal 9 febbraio, 9:00 al 9 marzo, 9:00 (GMT+8), tutti i contenuti dell'evento sono aperti alla partecipazione.\n2. Dopo il 9 marzo, 9:00 (GMT+8), l'evento verrà archiviato in \"Arcade\" e le ricompense in \"Traccia le Tracce\" non saranno più riscattabili."
  },
  Activity_129488_BannerText = {
    Text = "Nuovo evento di gioco disponibile!"
  },
  Activity_129508_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_129509_ActivityName = {
    Text = "Frammenti Propizi"
  },
  Activity_129509_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Riscatta le ricompense giornaliere in "Frammenti Propizi" dopo aver effettuato l'accesso ogni giorno.
2. Le ricompense si sbloccheranno in sequenza in base al numero cumulativo di accessi, e le ricompense giornaliere di accesso verranno aggiornate alle 9:00 (GMT+8).]]
  },
  Activity_129509_BannerText = {
    Text = "Accedi per ottenere Argento e ricompense"
  },
  Activity_129705_ActivityName = {
    Text = "La Fiamma Vivente"
  },
  Activity_129705_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"La Fiamma Vivente\", i Custodi possono utilizzare le squadre preimpostate che includono Kathigu-Ra per affrontare i livelli specificati un numero illimitato di volte.\nDurante i livelli dell'evento, non è consentito apportare modifiche ai Risvegliatori nella Formazione squadra.\n<Title:Ricompense dell'evento>\nAl primo completamento della sfida del livello, è possibile riscuotere le ricompense demo nell'interfaccia dell'evento."
  },
  Activity_129706_ActivityName = {
    Text = "Vescovo Benevolo"
  },
  Activity_129706_ActivityTips = {
    Text = "<Title:Regole dell'evento>\n Durante l'evento \"Vescovo dei Balsami\", i Custodi possono utilizzare la formazione preimpostata dal sistema che include Salvador per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, il Risvegliatore nella Formazione squadra non può essere modificato. \n<Title:Ricompense dell'evento>\n Dopo aver completato la sfida del livello per la prima volta, puoi riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_130174_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_130175_ActivityName = {
    Text = "Rinascita sottosopra"
  },
  Activity_130175_ActivityPlot = {
    Text = "Il mondo è fin troppo solitario, il mondo è fin troppo desolato. Per favore ascolta, per favore sii testimone.\nCarne urlante attende attraverso il lungo silenzio, aspettando che i denti di leone fioriscano nel deserto.\nAllora sarà colma di amore radioso, e le sarà concessa la Rinascita ancora una volta."
  },
  Activity_130175_ActivityStageEndContent = {
    Text = "L'evento è Terminato. Attualmente, solo il \"Giardino di Denti di Leone\" è disponibile."
  },
  Activity_130175_ActivityTips = {
    Text = "<Title:Introduzione all'evento>\n1, Durante l'evento, i Custodi possono raccogliere le valute evento \"Polvere di Scaglie Pallide\",\"Polvere di Scaglie Rosse\" e \"Polvere di Scaglie Lucenti\" tramite la modalità a tempo limitato \"Appunti sulla camera oscura\" e gli \"Obiettivi\", e scambiarle nel \"Giardino di Denti di Leone\" per ottenere premi, tra cui la Ruota del destino SR limitata all'evento \"Fiaba nel fango\", Nuclei Luminosi, Nuclei puri e altro.\n2, Durante l'evento,\"Collegamento Multiverso: Semi d'amore dimenticati\" sarà sbloccato gratuitamente per un periodo limitato; completando gli Obiettivi dell'evento si potrà ottenere anche l'avatar limitato all'evento \"Con la Chiave d'Argento: Saya\"!\n\n<Title:Durata dell'evento>\n1, Dal 30 maggio alle 9:00 al 24 agosto alle 9:00(GMT+8), tutte le modalità evento sono disponibili.\n2, Dal 24 agosto alle 9:00 al 31 agosto alle 9:00(GMT+8), sarà possibile partecipare solo al \"Giardino di Denti di Leone\" e agli Obiettivi.\n\n<Title:Appunti sulla camera oscura>\n1,\"Appunti sulla camera oscura\" contiene 7 Stadi, uno dei quali viene aperto automaticamente ogni giorno.\n2, Ogni sfida consumerà\"Menofina\" × 120; il successo nella sfida farà ottenere valuta evento.\n3, Dopo aver Azzerate uno Stadio, si sblocca la funzione \"Ricostituzione\" per quello Stadio. Attenzione: utilizzando la funzione \"Ricostituzione\", non sarà possibile ottenere Affinità.\n4, Puoi utilizzare il Supporto dell'associazione alumni per superare gli Stadi più facilmente.\n\n<Title: Giardino di Denti di Leone>\n1, Il \"Giardino di Denti di Leone\" comprende tre negozi, con i seguenti orari di apertura:\n·\"Giardino di Coltura\": apre il 30 maggio alle ore 9.\n·\"Giardino in Crescita\": apre il 31 maggio alle ore 9.\n·\"Giardino in Fiore\": apre il 1° giugno alle ore 9.\n2, Ogni scambio consumerà\"Polvere di Scaglie Pallide\"/\"Polvere di Scaglie Rosse\"/\"Polvere di Scaglie Lucenti\" × 750, ottenendo casualmente cinque premi oggetto dal \"Giardino di Denti di Leone\".\n3, I premi oggetto di ogni \"Giardino di Denti di Leone\" si dividono in \"Oggetti Speciali\" e \"Oggetti comuni\"; al momento del ripristino è possibile riportare la quantità rimanente degli Oggetti Speciali al limite massimo. Le regole specifiche sono:\n(1)Primi 2 ripristini: quando gli \"Oggetti Speciali\" esauriscono la quantità rimanente, il Custode può scegliere di effettuare il ripristino, che riporterà la quantità rimanente di \"Oggetti Speciali\" e \"Oggetti comuni\" al limite massimo; oppure può scegliere di continuare a scambiare, e quando anche gli \"Oggetti comuni\" esauriscono la quantità rimanente, sarà necessario effettuare il ripristino per continuare a scambiare.\n(2)Dal 3° ripristino in poi: il ripristino può essere effettuato solo quando gli \"Oggetti comuni\" esauriscono la quantità rimanente; il ripristino riporterà la quantità rimanente degli \"Oggetti comuni\" al limite massimo, mentre gli \"Oggetti Speciali\" non verranno più ripristinati.\n\n<Title:Bonus evento>\n1, Se il Custode possiede determinati Risvegliatori o Ruote del destino(non è richiesto che siano in formazione), le tre valute evento ottenute dalle ricompense delle missioni degli Stadi di \"Appunti sulla camera oscura\" riceveranno un bonus aggiuntivo:\n·Risvegliatore \"Saya\": Illuminare 0/1/2/3 e oltre, bonus del 20%/30%/40%/50%.\n·Ruota del destino SSR \"Possa il mondo trasformarsi in profumo\": Ascensione 0/1/2/3 e oltre, bonus del 20%/30%/40%/50%.\n·Ruota del destino SR \"Fiaba nel fango\": Ascensione 0/1/2/3 e oltre, bonus del 20%/30%/40%/50%.\n2, Più\"Bonus evento\" possono essere sommati tra loro. \n3, Attenzione: le ricompense per la prima vittoria nella Difficoltà Follia non sono influenzate dal \"Bonus evento\".\n\n<Title:Collegamento Multiverso>\n1, Durante l'evento,\"Collegamento Multiverso: Semi d'amore dimenticati\" può essere sbloccato gratuitamente.\n2, Al termine dell'evento, i progressi dell'indagine verranno Conservati; gli Eventi d'Indagine non completati durante l'evento potranno essere completati successivamente ottenendo comunque le relative ricompense. Se non sbloccato durante l'evento, sarà ancora possibile sbloccarlo dopo la fine dell'evento consumando \"Punto di partenza della realtà\" × 3.\n3, Indipendentemente dal fatto che si sia durante l'evento o meno, Azzerate \"Collegamento Multiverso: Semi d'amore dimenticati\" permetterà di ottenere \"Posse: Per il Nuovo Mondo\"."
  },
  Activity_130175_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_130176_ActivityName = {
    Text = "Agape in Fiore"
  },
  Activity_130176_ActivityTips = {
    Text = [[
<Title:Regole dell'Evento>
Durante l'evento "Agape in Fiore," i Custodi possono utilizzare la Formazione squadra preimpostata dal sistema contenente Saya per sperimentare gli Stadi designati un numero illimitato di volte.
Durante l'esperienza degli Stadi dell'evento, i Risvegliatori nella Formazione squadra non possono essere modificati.
<Title:Ricompense dell'Evento>
Dopo aver completato una sfida di Stadio per la prima volta, le ricompense di prova possono essere riscattate nell'interfaccia dell'evento.]]
  },
  Activity_130408_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_130408_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Saya\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_130409_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_130409_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Saya\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_130921_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_130922_ActivityName = {
    Text = "Moskstraumen"
  },
  Activity_130922_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Moskstraumen\", i Custodi possono utilizzare la formazione preimpostata dal sistema contenente Vortice per affrontare gli stage designati un numero illimitato di volte.\nDurante gli stage dell'evento, i Risvegliatori nella formazione non possono essere modificati.\n<Title:Ricompense dell'evento>\nDopo aver completato la sfida di uno stage per la prima volta, è possibile riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_130923_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_130923_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Vortice\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_130924_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_130924_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Vortice\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_130925_ActivityName = {
    Text = "Richiamo del Moskstraumen"
  },
  Activity_130925_ActivityPlot = {
    Text = "Negli abissi dell'oceano, il vortice divora ogni cosa."
  },
  Activity_130925_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente, solo \"Bottino di Vortice\" è disponibile."
  },
  Activity_130925_ActivityTips = {
    Text = "<Title:Panoramica dell'evento>\n1. Durante l'evento, i Custodi possono raccogliere le valute dell'evento \"Conchiglia Uno\", \"Conchiglia Due\" e \"Conchiglia Tre\" attraverso la modalità a tempo limitato \"Vortice e il Mare\" e gli \"Obiettivi\". \"Conchiglia Uno\", \"Conchiglia Due\" e \"Conchiglia Tre\" possono essere utilizzate per acquistare oggetti nel \"Bottino di Vortice\", tra cui l'esclusiva Ruota del destino SR \"Follia Imprigionata\", Nucleo Luminoso, Nucleo puro e altro ancora.\n2. Durante l'evento, \"L'errante: Senza più sponde\" è temporaneamente sbloccato gratuitamente. Completa gli obiettivi dell'evento per ottenere anche l'avatar esclusivo \"Con la Chiave d'Argento: Vortice\"!\n\n<Title:Durata dell'evento>\n1. Dal 9 marzo alle 9:00 al 6 aprile alle 9:00 (GMT+8): tutte le modalità dell'evento sono disponibili.\n2. Dal 6 aprile alle 9:00 al 13 aprile alle 9:00 (GMT+8): sono disponibili solo il \"Bottino di Vortice\" e le Ricompense obiettivi.\n\n<Title:Vortice e il Mare>\n1. \"Vortice e il Mare\" comprende 7 livelli, con 1 livello che si sblocca automaticamente ogni giorno.\n2. Ogni sfida consuma 120 Menofina. Il completamento con successo di una sfida conferisce valute dell'evento.\n3. Dopo aver superato un livello, si sblocca la funzione \"Ricostituzione\" per quel livello. Nota bene: non è possibile ottenere Affinità quando si utilizza la funzione \"Ricostituzione\".\n4. Puoi usare il Supporto Alumni per superare i livelli più facilmente.\n\n<Title: Bottino di Vortice>\n1. Il \"Bottino di Vortice\" include tre negozi, con i seguenti orari di apertura:\n\"Tesoro Uno\": si apre alle 9:00 del 9 marzo.\n\"Tesoro Due\": si apre alle 9:00 del 10 marzo.\n\"Tesoro Tre\": si apre alle 9:00 dell'11 marzo.\n2. Ogni scambio consumerà 750 \"Conchiglia Uno\"/\"Conchiglia Due\"/\"Conchiglia Tre\" per ottenere casualmente cinque ricompense oggetto dal \"Bottino di Vortice\".\n3. Le ricompense oggetto in ciascun \"Bottino di Vortice\" sono divise in due tipi: \"Oggetti Speciali\" e \"Oggetti comuni\". Durante un ripristino, la quantità rimanente delle ricompense degli Oggetti Speciali può essere ripristinata al limite massimo. Le regole specifiche sono le seguenti:\n(1) Primi 2 ripristini: quando non rimangono più \"Oggetti Speciali\", i Custodi possono scegliere di ripristinare, reimpostando la quantità rimanente sia degli \"Oggetti Speciali\" che degli \"Oggetti comuni\" al limite massimo; oppure possono scegliere di continuare a scambiare. Quando si esauriscono anche gli \"Oggetti comuni\", è obbligatorio effettuare un ripristino per continuare gli scambi.\n(2) A partire dal 3° ripristino: è possibile effettuare un ripristino solo quando gli \"Oggetti comuni\" sono esauriti. Il ripristino riporterà la quantità rimanente degli \"Oggetti comuni\" al limite massimo, mentre gli \"Oggetti Speciali\" non verranno più ripristinati.\n\n<Title:Bonus evento>\n1. I Custodi che possiedono specifici Risvegliatori o Ruote del destino (non è necessario schierarli) possono ottenere bonus di ottenimento aggiuntivi per \"Conchiglia Uno\", \"Conchiglia Due\" e \"Conchiglia Tre\" nelle ricompense delle missioni di livello del \"Bottino di Vortice\". I bonus specifici sono i seguenti:\nRisvegliatore \"Vortice\": Illuminare 0/1/2/3 o superiore, bonus del 20%/30%/40%/50%.\nRuota del destino SSR \"L'Eden Lontano\": Ascensione 0/1/2/3 o superiore, bonus del 20%/30%/40%/50%.\nRuota del destino SR \"Follia Imprigionata\": Ascensione 0/1/2/3 o superiore, bonus del 20%/30%/40%/50%.\n2. I \"Bonus evento\" provenienti da diversi Risvegliatori o Ruote del destino si accumulano.\n3. In particolare, le ricompense di primo completamento per le sfide a Difficoltà Follia non sono influenzate dal \"Bonus evento\".\n\n<Title:L'errante>\n1. Durante l'evento, \"L'errante: Senza più sponde\" può essere sbloccato gratuitamente.\n2. Al termine dell'evento, i progressi d'indagine di \"L'errante: Senza più sponde\" saranno conservati. Completare gli Eventi d'Indagine non portati a termine durante l'evento garantirà comunque le stesse ricompense d'indagine previste durante l'evento. Se \"L'errante: Senza più sponde\" non è stato sbloccato durante l'evento, potrà comunque essere sbloccato al termine dell'evento consumando \"Punto di partenza della realtà\" *3.\n3. A prescindere dal periodo dell'evento, completare \"L'errante: Senza più sponde\" conferirà \"Posse: Innocenza Sommersa\"."
  },
  Activity_130925_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_131090_ActivityName = {
    Text = "Banchetto di Fiamme: Replica"
  },
  Activity_131090_ActivityPlot = {
    Text = "Isarawu, la Città nel Lago, si dice sia la terra natale di Wanda.\nQuesta volta attraverserai il Portale dei Sogni per giungere alle antiche torri colme di lingue d'orologio..."
  },
  Activity_131090_ActivityStageEndContent = {
    Text = "L'evento è terminato. Al momento è disponibile solo \"Lo Scrigno del Tesoro di Wanda\"."
  },
  Activity_131090_ActivityTips = {
    Text = "<Title:Panoramica dell'evento>\n1. Durante l'evento, i Custodi possono raccogliere le valute dell'evento \"Tibia originale\", \"Tornoceras\" e \"Rovine a Spirale\" tramite la modalità a tempo limitato \"Banchetto di Fiamme\" e le \"Ricompense degli Obiettivi\". Le valute dell'evento possono essere utilizzate per acquistare oggetti ne \"Lo scrigno dei tesori di Wanda\", inclusa l'esclusiva Ruota del destino SR \"Lo Sguardo di Isarawu\", Nucleo Luminoso, Nucleo puro e altro ancora.\n2. Durante l'evento, \"L'errante: Banchetto di Fiamme\" è temporaneamente sbloccato gratuitamente. Completa gli obiettivi dell'evento per ottenere anche l'esclusivo avatar \"Con la Chiave d'Argento: Wanda\"!\n\n<Title:Durata dell'evento>\n1. 23 marzo, 9:00 - 20 aprile, 9:00 (GMT+8): tutte le modalità dell'evento sono disponibili.\n2. 20 aprile, 9:00 - 27 aprile, 9:00 (GMT+8): sono disponibili solo \"Lo scrigno dei tesori di Wanda\" e le Ricompense degli Obiettivi.\n\n<Title:Città nel Lago>\n1. \"Città nel Lago\" ha 7 livelli, con 1 livello sbloccato automaticamente ogni giorno.\n2. Ogni sfida consuma 120 Menofina. Completare con successo una sfida ricompensa con le valute dell'evento.\n3. Dopo aver superato un livello, viene sbloccata la funzione \"Ricostituzione\" per quel livello. Nota bene: non è possibile ottenere Affinità quando si utilizza la funzione \"Ricostituzione\".\n4. Puoi usare il Supporto degli Alumni e \"Risonanza: Ordine Segreto\" per superare i livelli più facilmente.\n\n<Title:Bonus Tesoro>\n1. I Custodi che possiedono Risvegliatori o Ruote del destino specifici (non è necessario schierarli) possono ottenere bonus aggiuntivi sui drop delle valute dell'evento nelle ricompense delle missioni dei livelli di \"Città nel Lago\". I bonus specifici sono i seguenti:\nRisvegliatore \"Wanda\": Illuminare 0/1/2/3 o superiore, bonus 20%/30%/40%/50%.\nRuota del destino SSR \"Editto della Regina\": Ascensione 0/1/2/3 o superiore, bonus 20%/30%/40%/50%.\nRuota del destino SR \"Lo Sguardo di Isarawu\": Ascensione 0/1/2/3 o superiore, bonus 20%/30%/40%/50%.\n2. Il \"Bonus Tesoro\" derivante da diversi Risvegliatori o Ruote del destino è calcolato in modo cumulativo.\n3. In particolare, le ricompense di primo completamento per le sfide a Difficoltà Follia non sono influenzate dal \"Bonus Tesoro\".\n\n<Title:Risonanza: Ordine Segreto>\n1. I Custodi possono ottenere \"Cuore dell'Edonismo\" completando gli obiettivi dell'evento.\n2. Consumare \"Cuore dell'Edonismo\" per attivare \"Risonanza: Ordine Segreto\" può rendere i Custodi più forti in \"Città nel Lago\", rendendo le sfide più semplici; può anche conferire ai Custodi valute dell'evento aggiuntive al completamento dei livelli.\n\n<Title:L'errante>\n1. Durante l'evento, \"Banchetto di Fiamme\" può essere sbloccato gratuitamente.\n2. Al termine dell'evento, i progressi dell'operazione di \"Banchetto di Fiamme\" verranno mantenuti. Completare gli Eventi d'Indagine non terminati durante l'evento conferirà comunque le stesse ricompense dell'operazione previste durante l'evento. Se \"Banchetto di Fiamme\" non è stato sbloccato durante l'evento, può comunque essere sbloccato dopo la fine dell'evento consumando \"Punto di partenza della realtà\" *3.\n3. Indipendentemente dal fatto che avvenga o meno durante il periodo dell'evento, completare \"Banchetto di Fiamme\" ricompenserà con la \"Posse: Banchetto della Decomposizione\".\n\n<Title:Compensazione della Replica>\n1. I Custodi che hanno sbloccato in precedenza \"L'errante: Banchetto di Fiamme\" riceveranno una compensazione di \"Tibia originale\" *300 sbloccandolo nuovamente durante questa replica dell'evento.\n2. I Custodi che hanno precedentemente ottenuto l'esclusivo avatar \"Con la Chiave d'Argento: Wanda\" lo vedranno automaticamente convertito in 1 \"Invito dell'Informe\" al momento del nuovo ottenimento.\n3. Per i Custodi che hanno precedentemente ottenuto il materiale di attivazione della Risonanza \"Cuore dell'Edonismo\", ogni \"Cuore dell'Edonismo\" extra verrà automaticamente convertito in \"Rosa dorata\" *5000."
  },
  Activity_131090_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_131091_ActivityName = {
    Text = "Banchetto di Fiamme"
  },
  Activity_131370_ActivityName = {
    Text = "Vincitore Fortunato"
  },
  Activity_131370_ActivityTips = {
    Text = "<Title:Panoramica dell'Evento>\n1. Dopo aver completato le missioni Archivi designate, i Custodi possono riscattare le ricompense in \"Vincitore Fortunato\".\n2. \"Vincitore Fortunato\" terminerà il 6 aprile alle 9:00.\n3. Sblocca gli \"Archivi Premium\" per ottenere ricompense extra al completamento delle missioni.\n4. Nota bene: gli \"Archivi Premium\" sbloccati in questo evento sono validi solo per questo evento. Custodi, si prega di spendere in modo razionale."
  },
  Activity_131370_BannerText = {
    Text = "Archivi Speciali a Tempo Limitato!"
  },
  Activity_131849_ActivityName = {
    Text = "memoria eterna"
  },
  Activity_131849_ActivityTips = {
    Text = "<Title:memoria eterna>\n\nQuesti Archivi Limitati contengono 8 pacchetti regalo. Il primo pacchetto regalo può essere riscattato gratuitamente, mentre i pacchetti regalo dal 2 all'8 richiedono l'acquisto di \"memoria eterna\" prima di poter essere riscattati.\n\nDopo aver acquistato \"memoria eterna,\" le ricompense del 2° pacchetto regalo possono essere riscattate immediatamente; i pacchetti regalo successivi richiedono un certo tempo di attesa prima di poter essere riscattati.\n\nAcquistando \"memoria eterna\" prima delle 9:00 del 30 maggio si otterranno anche ricompense aggiuntive: avatar esclusivo \"Buon Appetito\" e \"Invito dell'Informe\" ×10! Acquistando dopo le 9:00 del 30 maggio non si otterranno più le ricompense esclusive a tempo limitato.\n\nNota bene: \"memoria eterna\" sarà disponibile per l'acquisto fino al 29 giugno, 9:00."
  },
  Activity_131849_BannerText = {
    Text = "Archivi Speciali a Tempo Limitato!"
  },
  Activity_132331_ActivityName = {
    Text = "Dama in Rosso"
  },
  Activity_132331_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Dama in Rosso\", i Custodi possono utilizzare la formazione preimpostata dal sistema che include \"Sorel\" per affrontare gli Stage designati un numero illimitato di volte.\nDurante gli Stage dell'evento, i Risvegliatori nella formazione non possono essere modificati.\n<Title:Ricompense dell'evento>\nDopo aver completato la sfida di uno Stage per la prima volta, è possibile riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_132332_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_132333_ActivityName = {
    Text = "Il Ritorno del Sovrano"
  },
  Activity_132333_ActivityPlot = {
    Text = "Nell'infinito desiderio dei desideri, si desta brevemente dal suo lungo Dormiveglia e rivolge uno sguardo autentico a questo mondo opaco.\nNella vita eterna, quello sguardo è così fugace"
  },
  Activity_132333_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente è disponibile solo \"Abisso della Consapevolezza\"."
  },
  Activity_132333_ActivityTips = {
    Text = "<Title:Panoramica dell'evento>\n1. Durante l'evento, i Custodi possono raccogliere le valute dell'evento \"Pensieri Stanchi\", \"Riflessi Tristi\" e \"Riflessioni Gioiose\" tramite la modalità a tempo limitato \"Sguardo degli Abissi\" e le \"Ricompense degli Obiettivi\". Le valute dell'evento possono essere usate per acquistare oggetti in \"Epifania dell'Abisso\", inclusa la Ruota del destino SR a tiratura limitata \"Trono di Pietra Blu\", Nucleo Luminoso, Nucleo puro, Frammento Eterico, Cristallo Mimetico e altro ancora.\n2. Durante l'evento, completare gli obiettivi dell'evento può farti ottenere anche l'avatar a tiratura limitata \"Con la Chiave d'Argento: Tulu\", la Ruota del destino SR a tiratura limitata \"Trono di Pietra Blu\", Argento e una grande quantità di valute dell'evento!\n\n<Title:Durata dell'evento>\n1. 6 aprile, 9:00 – 4 maggio, 9:00 (GMT+8): tutte le modalità dell'evento sono disponibili.\n2. 4 maggio, 9:00 – 11 maggio, 9:00 (GMT+8): sono disponibili solo \"Epifania dell'Abisso\" e le Ricompense degli Obiettivi.\n\n<Title:Sguardo degli Abissi>\n1. \"Sguardo degli Abissi\" ha 5 livelli, con 1 livello sbloccato automaticamente ogni 2 giorni.\n2. Ogni tentativo di sfida consuma Menofina × 120. Completare con successo una sfida fa guadagnare le valute dell'evento.\n3. Dopo aver superato un livello, viene sbloccata la funzione \"Ricostituzione\" per quel livello. Nota bene: non è possibile ottenere Affinità quando si utilizza la funzione \"Ricostituzione\".\n4. Puoi usare il Supporto degli Alumni per superare i livelli più facilmente.\n\n<Title:Bonus Contemplazione>\n1. Se un Custode possiede specifici Risvegliatori o Ruote del destino (non è necessario schierarli), i drop delle valute dell'evento nelle ricompense delle missioni di livello di \"Sguardo degli Abissi\" possono ricevere bonus aggiuntivi. I bonus specifici sono i seguenti:\n: Risvegliatore \"Tulu\": Illuminare 0/1/2/3 o superiore, bonus 20%/30%/40%/50%.\n: Ruota del destino SSR \"Inno al Sovrano\": Ascensione 0/1/2/3 o superiore, bonus 20%/30%/40%/50%.\n: Ruota del destino SR \"Trono di Pietra Blu\": Ascensione 0/1/2/3 o superiore, bonus 20%/30%/40%/50%.\n2. Il \"Bonus Contemplazione\" derivante da diversi Risvegliatori o Ruote del destino è calcolato in modo cumulativo.\n3. In particolare, le ricompense di primo completamento per le sfide a Difficoltà Follia non saranno influenzate dal \"Bonus Contemplazione\".\n\n<Title:Epifania dell'Abisso>\n1. \"Epifania dell'Abisso\" è disponibile solo dal 6 aprile alle 9:00 all'11 maggio alle 9:00 (GMT+8).\n2. Dopo l'11 maggio alle 9:00 (GMT+8), tutte le quantità residue non riscattate di \"Pensieri Stanchi\", \"Riflessi Tristi\" e \"Riflessioni Gioiose\" saranno convertite al tasso di Rosa dorata × 40 per valuta e inviate via posta. Ricordati di controllare la casella di posta.\n\n<Title:L'errante>\n1. Durante l'evento, \"L'errante: Giorno dell'incoronazione\" può essere sbloccato gratuitamente.\n2. Al termine dell'evento, i progressi dell'operazione di \"L'errante: Giorno dell'incoronazione\" verranno mantenuti. Completare qualsiasi Evento d'Indagine non terminato durante l'evento conferirà comunque le stesse ricompense dell'operazione previste durante l'evento. Se \"L'errante: Giorno dell'incoronazione\" non è stato sbloccato durante l'evento, può comunque essere sbloccato dopo la fine dell'evento consumando Punto di partenza della realtà × 3.\n3. Indipendentemente dal fatto che avvenga o meno durante il periodo dell'evento, completare \"L'errante: Giorno dell'incoronazione\" ti ricompenserà con la \"Posse: Benedizione delle Stelle\".\n\n<Title:Compensazione della Replica>\n1. I Custodi che hanno sbloccato in precedenza \"L'errante: Giorno dell'incoronazione\" riceveranno Pensieri Stanchi × 300 come compensazione sbloccandolo nuovamente durante questa replica dell'evento.\n2. Per i Custodi che hanno precedentemente ottenuto l'avatar a tiratura limitata \"Con la Chiave d'Argento: Tulu\", questo verrà automaticamente convertito in Invito dell'Informe × 1 al momento del nuovo ottenimento."
  },
  Activity_132333_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_132334_ActivityName = {
    Text = "Sovrano Dormiente"
  },
  Activity_132334_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Sovrano Dormiente\", i Custodi possono utilizzare la formazione preimpostata dal sistema contenente \"Tulu\" per affrontare gli stage designati un numero illimitato di volte.\nDurante gli stage di prova, i Risvegliatori nella Formazione squadra non possono essere modificati.\n<Title:Ricompense dell'evento>\nDopo aver completato la sfida dello stage per la prima volta, è possibile riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_132688_ActivityName = {
    Text = "Cambio Comunicazioni"
  },
  Activity_132688_ActivityTips = {
    Text = "<Title:Introduzione all'evento>\n 1, Dopo che il Custode avrà completato le missioni specifiche dell'evento, potrà riscattare il \"Nucleo Luminoso\", l'avatar limitato dell'evento \"Winkle·Grande Terminale\",\"Erica·Terminale Portatile\" e il \"Timbro del Collezionista: Custode\". Sono inoltre disponibili ricompense limitate dell'evento come il nuovo abito illusorio da 1 stella \"Nautila·Reminiscenza Involuta\" e \"Helot·Lo Spezzacatene\"! \n 2, Questo evento è aperto in modo permanente. Dopo aver completato tutte le missioni dell'evento e riscattato tutte le ricompense, l'evento terminerà e non verrà più visualizzato a partire dalle 9:00 del giorno successivo(GMT+8).\n 3, Se in precedenza hai già completato le missioni \"Accedi tramite PC\" o \"Accedi tramite dispositivo mobile\" nella funzione Ricompense di Accesso, queste non verranno conteggiate nuovamente come completate in questa sede."
  },
  Activity_132908_ActivityName = {
    Text = "Statistica principale scelta casualmente tra Tasso Crit., Danno Crit., Livello di Ricarica della Chiave d'Argento o Livello Ricarica Aliemus."
  },
  Activity_132908_ActivityTips = {
    Text = "Regole dell'Evento:\n1. Dopo aver completato le missioni archivio designate, i Custodi possono riscattare le ricompense in \"Traduzione Suggerita\".\n2. Dopo aver sbloccato gli \"Archivi Premium\", il completamento delle missioni garantirà ricompense aggiuntive.\n3. Gli \"Archivi Premium\" di questo evento hanno una finestra di acquisto limitata. Non saranno più disponibili per l'acquisto dopo la scadenza. Si prega di acquistare a propria discrezione prima del 20 maggio alle 9:00.\n6. Nota bene: gli \"Archivi Premium\" sbloccati in questo evento sono validi solo per questo evento. Si prega di spendere in modo oculato."
  },
  Activity_132908_BannerText = {
    Text = "Archivi Speciali a Tempo Limitato!"
  },
  Activity_132934_ActivityName = {
    Text = "Con Nardo e Mirra"
  },
  Activity_132934_ActivityTips = {
    Text = "<Title:Introduzione>\n·Durante l'evento, i Custodi possono riscattare le ricompense corrispondenti in \"Con Nardo e Mirra\" dopo aver completato gli obiettivi designati."
  },
  Activity_132934_BannerText = {
    Text = "Ottieni la skin gratis!"
  },
  Activity_133271_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_133272_ActivityName = {
    Text = "La Grande Conquista: Replica"
  },
  Activity_133272_ActivityPlot = {
    Text = "Un'era di grandezza può soccombere al tempo, ma lo spirito dei suoi guerrieri perdura in eterno.\nNessuna tomba potrà trattenerli; nessuna catena potrà vincolarli.\nQuando nuovi orizzonti chiamano, l'aroma di carne arrostita guida il loro cammino — dorata, lucente — e si lanciano all'assalto, afferrando la gloria con mani insanguinate.\nCantate, dunque! Cantate per il coraggio indomito, per l'impero sempiterno!\nRoma! O Roma!"
  },
  Activity_133272_ActivityStageEndContent = {
    Text = "L'evento è terminato. Ora puoi partecipare solo a \"Offrire Tributo\"."
  },
  Activity_133272_ActivityTips = {
    Text = "<Title:Panoramica dell'evento>\n1. Durante l'evento, i Custodi possono raccogliere la valuta dell'evento \"Grigliata Leoniana\" attraverso la modalità a tempo limitato \"Predazione Divina\". \"Grigliata Leoniana\" può essere utilizzata in \"Offri Tributo\" per acquistare oggetti, tra cui Nucleo etereo, Nucleo puro e altro.\n2. Durante l'evento, \"Paesaggio Onirico: Dominio Culinario\" è temporaneamente sbloccato gratuitamente.\n\n<Title:Periodo dell'evento>\n1. 4 maggio, 9:00 – 18 maggio, 9:00 (GMT+8): Tutte le modalità di gioco dell'evento sono disponibili.\n2. 18 maggio, 9:00 – 25 maggio, 9:00 (GMT+8): Solo \"Offri Tributo\" e i Premi Obiettivi sono disponibili.\n\n<Title:Predazione Divina>\n1. \"Predazione Divina\" contiene 5 stage, con 1 stage che si sblocca automaticamente ogni 2 giorni.\n2. Ogni sfida consuma Menofina × 120, e il completamento con successo della sfida ricompensa con valuta dell'evento.\n3. Dopo aver superato uno stage, la funzione \"Ricostituzione\" per quello stage verrà sbloccata. Nota bene: l'Affinità non può essere ottenuta utilizzando la funzione \"Ricostituzione\".\n4. Puoi utilizzare il Supporto degli Ex Alunni per aiutarti a superare gli stage più facilmente.\n\n<Title: Offri Tributo>\nNel negozio \"Offri Tributo\", puoi utilizzare la valuta dell'evento \"Grigliata Leoniana\" per selezionare e acquistare direttamente gli oggetti.\n\n<Title:Paesaggio Onirico>\n1. Durante l'evento, \"Paesaggio Onirico: Dominio Culinario\" può essere sbloccato gratuitamente.\n2. Al termine dell'evento, i progressi dell'operazione del \"Paesaggio Onirico: Dominio Culinario\" verranno conservati. Completando gli Eventi dell'Operazione rimasti incompiuti durante l'evento si otterranno comunque le stesse ricompense dell'operazione previste durante l'evento. Se \"Paesaggio Onirico: Dominio Culinario\" non è stato sbloccato durante l'evento, può comunque essere sbloccato dopo la fine dell'evento consumando \"Punto di partenza della realtà\" × 7.\n3. Indipendentemente dal fatto che ci si trovi nel periodo dell'evento, superare \"Paesaggio Onirico: Dominio Culinario\" garantirà \"Posse: Risolutezza Vorace\"."
  },
  Activity_133272_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_133301_ActivityName = {
    Text = "L'Heure du Thé"
  },
  Activity_133301_ActivityTips = {
    Text = "<Title:Regole dell'Evento>\n1. Dopo aver completato i compiti designati degli Archivi, i Custodi possono riscuotere le ricompense in \"L'Heure du Thé.\"\n2. \"L'Heure du Thé\" terminerà il 18 maggio alle 9:00.\n3. Sblocca gli \"Archivi Premium\" per riscuotere ricompense extra al completamento dei compiti.\n4. Nota bene: gli \"Archivi Premium\" sbloccati in questo evento sono validi solo per questo evento. Custodi, consumate in modo razionale."
  },
  Activity_133301_BannerText = {
    Text = "Archivi Speciali a Tempo Limitato!"
  },
  Activity_134393_ActivityName = {
    Text = "Ex Stellaris"
  },
  Activity_134393_ActivityPlot = {
    Text = "Accedi ogni giorno per riscattare la Ruota del destino SSR commemorativa a tempo limitato \"Ex Stellaris,\" fino a un totale di 16!"
  },
  Activity_134393_ActivityTips = {
    Text = "<Title:Regole dell'Evento>\n·Durante l'evento, i Custodi possono accedere ogni giorno per riscattare la Ruota del destino SSR commemorativa a tempo limitato \"Alle stelle\" in \"Verso le Stelle,\" per un totale di 16 riscatti.\n·Le ricompense verranno sbloccate in sequenza in base agli accessi cumulativi del Custode. Le ricompense di accesso giornaliero verranno aggiornate alle 9:00 (GMT+8)."
  },
  Activity_134393_BannerText = {
    Text = "RdD SSR in edizione limitata gratis"
  },
  Activity_138582_ActivityName = {
    Text = "Corte dei Fiori"
  },
  Activity_138582_ActivityTips = {
    Text = "<Title:Regole Evento>\n1. Dopo aver completato le missioni degli archivi specificate, i Custodi possono riscuotere le ricompense in \"Corte dei Fiori.\"\n2. \"Corte dei Fiori\" terminerà il 15 giugno, 09:00.\n3. Dopo aver sbloccato gli \"Archivi Premium,\" è possibile riscuotere ricompense aggiuntive al completamento delle missioni.\n4. Nota bene: Gli \"Archivi Premium\" sbloccati in questo evento sono validi solo per questo evento. Si prega di spendere con saggezza a propria discrezione."
  },
  Activity_138582_BannerText = {
    Text = "Archivi Speciali a Tempo Limitato!"
  },
  Activity_139116_ActivityName = {
    Text = "Incontro Onirico"
  },
  Activity_139116_ActivityTips = {
    Text = "<Title:Regole dell'Evento>\n·I Custodi possono riscattare le ricompense dall'\"Incontro Onirico\" dopo aver completato le missioni designate.\n·Dopo aver sbloccato gli \"Archivi Premium,\" è possibile riscattare ricompense aggiuntive al completamento delle missioni.\n·L'acquisto degli \"Archivi Premium\" è soggetto a un limite di tempo. Non sarà possibile acquistarli dopo la scadenza. Si prega di acquistare a propria discrezione prima del 29 giugno, 9:00 (GMT+8).\n·Nota bene: gli \"Archivi Premium\" sbloccati durante questo evento sono validi solo per questo evento. Si consiglia ai Custodi di spendere con saggezza."
  },
  Activity_139116_BannerText = {
    Text = "Riscuoti un nuovo Risvegliatore limitato gratis!"
  },
  Activity_139117_ActivityName = {
    Text = "Offerta Onirica"
  },
  Activity_139117_ActivityTips = {
    Text = "<Title:Introduzione>\n·Durante l'evento, dopo aver completato gli obiettivi specificati, i Custodi possono riscuotere le ricompense corrispondenti in \"Offerta Onirica.\""
  },
  Activity_139117_BannerText = {
    Text = "Riscuoti Scintilla Onirica gratis!"
  },
  Activity_139591_ActivityName = {
    Text = "Miaobbligo!"
  },
  Activity_139591_ActivityPlot = {
    Text = "\"Avviso d'emergenza: tutto il personale e gli studenti, interrompete immediatamente le attività in corso e assistete nella cattura dei soggetti di test fuggiti.\"\n\"Ripeto: tutto il personale e gli studenti, interrompete immediatamente le attività in corso e assistete nella cattura dei soggetti fugg—Dannazione! I gatti sono entrati!\"\n\nQuando hai sentito la voce in preda al panico dall'altoparlante, l'intero campus era già stato sommerso dal pelo nero, e tutti erano nel panico cercando di catturare questi piccoli combinaguai fuggiti dal laboratorio.\nCome per vendicarsi della Festa di primavera, questi gatti neri stavano lentamente e metodicamente convergendo verso il tuo dormitorio.\n\nMa d'altra parte... considerando la grande quantità di Rosa dorata e Argento che portano con sé, è difficile dire se siano qui per vendetta o per restituire il favore.\nFai attenzione a non catturarne troppi, però."
  },
  Activity_139591_ActivityStageEndContent = {
    Text = "L'evento è terminato."
  },
  Activity_139591_ActivityTips = {
    Text = "<Title: Miaobbligo!>\nMiaobbligo! presenta 7 stadi unici e non ripetibili che devono essere affrontati direttamente. Un nuovo stadio viene sbloccato ogni giorno.\nSconfiggere il corrispondente \"Gatto Nero Dimensionale\" in ogni sfida contribuisce al progresso dell'evento. Le ricompense possono essere riscattate tramite il \"Registro Catture Gatti\".\nOgni \"Gatto Nero Dimensionale\" ha numerosi duplicati: le sfide possono essere tentate un numero illimitato di volte durante l'evento e supportano la battaglia automatica.\nOgni stadio fornisce diverse Reliquie che concedono potenti bonus.\nTutti gli stadi richiedono un Custode di Supporto. Durante l'evento, ogni Custode seguito reciprocamente può fornirti Supporto solo una volta.\n\n\n<Title: Compensazione Livello>\nMiaobbligo! include un sistema di compensazione del Livello affinché tutti i Custodi possano combattere fianco a fianco!\nLe regole di compensazione sono le seguenti:\nI Risvegliatori nella tua squadra con Livello inferiore a 60 verranno compensati al Livello 60 per la durata della sfida.\nI Risvegliatori nella tua squadra con Livello abilità inferiore a 5 verranno compensati al Livello abilità 5 per la durata della sfida.\nI Risvegliatori nella tua squadra con Presagio di Follia inferiore al Livello 6 verranno compensati al Livello 6 per la durata della sfida.\nI Risvegliatori nella tua squadra con Attitudine Forgianima inferiore al Livello 5 verranno compensati al Livello 5 per la durata della sfida.\nI Custodi con Livello inferiore a 60 verranno compensati al Livello 60 per la durata della sfida.\n\n<Title:Registro Catture Gatti Neri>\nDurante l'evento, sconfiggere il corrispondente \"Gatto Nero Dimensionale\" accumula il progresso della missione, permettendo ai Custodi di riscattare le ricompense tramite il \"Registro Catture Gatti\". Il Registro è diviso in due sezioni: \"Registro Catture Personale\" e \"Registro Catture Campus\". Il \"Registro Catture Personale\" tiene traccia del progresso individuale di ogni Custode. Il \"Registro Catture Campus\" tiene traccia del progresso combinato di tutti i Custodi dell'intero campus.\n\n<Title:Classifiche Catture>\nDurante l'evento, i Custodi possono visualizzare la \"Classifica Custodi\" e la \"Classifica Supporto\" sotto \"Classifiche Catture\".\n\n<Title:Durata dell'Evento>\nI Custodi possono accedere alla pagina dell'evento e partecipare alla sfida prima delle 9:00 del 15 giugno (GMT+8). Nessun nuovo Custode sarà ammesso dopo tale orario. I Custodi che si sono già uniti possono continuare a partecipare se l'evento non si è ancora concluso.\nSe le \"Catture Totali\" vengono raggiunte prima delle 9:00 del 15 giugno (GMT+8), l'evento terminerà il 29 giugno alle 9:00 (GMT+8). Se le \"Catture Totali\" non vengono raggiunte entro tale data, l'evento terminerà 14 giorni dopo il raggiungimento delle \"Catture Totali\"."
  },
  Activity_139591_BannerText = {
    Text = "Evento speciale a tempo limitato!"
  },
  Activity_139672_ActivityName = {
    Text = "Il Richiamo della Grande Zucca: Replica"
  },
  Activity_139672_ActivityTips = {
    Text = "<Title:Introduzione>\nL’inquietante luce delle candele, un vivace banchetto notturno: la piccola strega a caccia di dolci fa il suo grandioso ingresso circondata dai fantasmi!\n«Mani in alto! Voglio tutte le vostre caramelle mou, il cioccolato, le caramelle al latte, le gelatine alla frutta... Anzi, dammi tutte le caramelle che hai!»\n«Dici che lo zucchero filato è troppo appiccicoso da incartare? Ugh, dammelo e basta! Lo mangerò subito.»\n\n<Title:Regole dell’evento>\n1. Durante l’evento, partecipa alla Lotteria Skin usando le «Caramelle di Zucca Spettrale» per ottenere il costume a 4 stelle di Murphy, «Ladro di Caramelle»!\n2. La prima estrazione è gratuita! Ogni acquisto di «Caramelle di Zucca Spettrale» richiede «Argento primordiale» ×60. Dalla 2ª alla 10ª estrazione servono rispettivamente ×1/2/2/3/5/5/5/5/5 «Caramelle di Zucca Spettrale».\n3. Dalla 5ª estrazione in poi c’è la possibilità di ottenere una Skin Risvegliato a 4 stelle. La Skin è garantita entro 10 estrazioni.\n4. I Custodi che hanno già ottenuto il costume a 4 stelle «Ladro di Caramelle» riceveranno al suo posto il «Nucleo Riavvolgimento Anima».\n5. Al termine dell’evento, le «Caramelle di Zucca Spettrale» rimanenti verranno ritirate tramite posta e rimborsate al prezzo originale in Argento primordiale."
  },
  Activity_139672_BannerText = {
    Text = "Lotteria skin a tempo limitato ora disponibile!"
  },
  Activity_139922_ActivityName = {
    Text = "Shaggai Ipnotico"
  },
  Activity_139922_ActivityTips = {
    Text = "<Title:Regole dell'evento>\n Durante l'evento \"Shaggai Ipnotico\", i Custodi possono utilizzare le formazioni preimpostate dal sistema che includono Clementine per affrontare i livelli designati un numero illimitato di volte.\n Durante i livelli dell'evento, il Risvegliatore nella Formazione squadra non può essere modificato.\n<Title:Ricompense dell'evento>\n Dopo aver superato la sfida di un livello per la prima volta, puoi riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_139923_ActivityName = {
    Text = "Sinfonia Invisibile"
  },
  Activity_139923_ActivityPlot = {
    Text = "La sinfonia è l'arte dell'intreccio; i percorsi di diversi strumenti si intrecciano in un motivo elaborato.\nNella sua tela, ogni nota svolge il proprio ruolo.\nAscolta, una sinfonia senza pari sta per iniziare."
  },
  Activity_139923_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente è disponibile solo il \"Palazzo del Sonno\"."
  },
  Activity_139923_ActivityTips = {
    Text = "<Title:Introduzione Evento>\n1. Durante l'evento, i Custodi possono raccogliere la valuta evento \"Vetta di Aria\" attraverso la modalità a tempo limitato \"Macchine Ruggenti\" e gli \"Obiettivi.\" \"Vetta di Aria\" può essere scambiata per ricche ricompense nella \"Cittadella di Somnus,\" inclusa la Ruota del destino SR limitata dell'evento \"Esecuzione Senza Fine,\" \"Nucleo puro,\" \"Nucleo Luminoso,\" \"Frammento Eterico,\" \"Cristallo Mimetico\" e altro.\n2. Durante l'evento, completare le missioni degli \"Obiettivi\" garantirà l'avatar limitato dell'evento \"In the Name of the Silver Key: Hameln,\" la Ruota del destino SR limitata dell'evento \"Esecuzione Senza Fine,\" Argento e una grande quantità di valuta evento \"Vetta di Aria.\"\n\n<Title:Durata Evento>\n1. 15 giugno, 9:00 - 13 luglio, 9:00 (GMT+8): Tutti i contenuti dell'evento sono disponibili.\n2. 13 luglio, 9:00 - 20 luglio, 9:00 (GMT+8): Solo \"Cittadella di Somnus\" e \"Obiettivi\" rimarranno disponibili. Tutti gli altri contenuti saranno Terminato e non potranno essere accessibili.\n\n<Title: Macchine Ruggenti>\n1. \"Macchine Ruggenti\" contiene 9 Stadi, con 1 che si sblocca automaticamente ogni giorno.\n2. Ogni tentativo di sfida costa Neurobrew × 120. Sfidare Stadi diversi produrrà diversi materiali come ricompensa, oltre alla valuta evento \"Vetta di Aria.\"\n3. Gli Stadi di questo evento sono Stadi di materiali a combattimento diretto. Dopo averli completati, possono essere rigiocati! Ogni ripetizione costa Neurobrew × 120.\n4. Nota bene: Quando si utilizza la funzione di ripetizione, non è possibile ottenere il Tasso di Sincronizzazione.\n\n<Title: Bonus Aria>\n1. I Custodi che possiedono specifici Risvegliatori o Ruote del destino (schieramento non richiesto) possono ricevere bonus di \"Vetta di Aria\" dalle ricompense delle missioni degli Stadi di \"Macchine Ruggenti\" (incluse le ripetizioni). I bonus specifici sono i seguenti:\n·Risvegliatore \"Hameln\": Illuminare 0/1/2/3 o superiore, bonus 20%/30%/40%/50%\n·Ruota del destino SSR \"Requiem Eterno\": Ascensione 0/1/2/3 o superiore, bonus 20%/30%/40%/50%\n·Ruota del destino SR \"Esecuzione Senza Fine\": Ascensione 0/1/2/3 o superiore, bonus 20%/30%/40%/50%\n2. Il \"Bonus Aria\" di diversi Risvegliatori o Ruote del destino viene calcolato in modo additivo.\n3. Nello specifico, le ricompense della prima sfida Azzera a Difficoltà Follia non sono influenzate dal \"Bonus Aria.\"\n\n<Title: Cittadella di Somnus>\n1. \"Cittadella di Somnus\" è aperta solo dal 15 giugno, 9:00 al 13 luglio, 9:00 (GMT+8).\n2. Dopo il 20 luglio, 9:00 (GMT+8), le \"Vetta di Aria\" rimanenti non scambiate verranno convertite al tasso di Rosa dorata × 40 per unità. Controlla la tua posta."
  },
  Activity_139923_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_139924_ActivityName = {
    Text = "Artista Eterno"
  },
  Activity_139924_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Artista Eterno\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono Hameln per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscattare le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_139925_ActivityName = {
    Text = "Dama delle Profondità"
  },
  Activity_139925_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Dama delle Profondità\", i Custodi possono utilizzare la squadra preimpostata dal sistema contenente Murphy per affrontare i livelli specificati un numero illimitato di volte.\nI Risvegliatori nella Formazione squadra non possono essere modificati durante i livelli dell'evento.\n<Title:Ricompense dell'evento>\nDopo aver completato la sfida di un livello per la prima volta, è possibile riscuotere una ricompensa demo nell'interfaccia dell'evento."
  },
  Activity_140080_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_140081_ActivityName = {
    Text = "La Fiamma Vivente"
  },
  Activity_140081_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"La Fiamma Vivente\", i Custodi possono utilizzare le squadre preimpostate che includono Kathigu-Ra per affrontare i livelli specificati un numero illimitato di volte.\nDurante i livelli dell'evento, non è consentito apportare modifiche ai Risvegliatori nella Formazione squadra.\n<Title:Ricompense dell'evento>\nAl primo completamento della sfida del livello, è possibile riscuotere le ricompense demo nell'interfaccia dell'evento."
  },
  Activity_140082_ActivityName = {
    Text = "Un Milione di Soli Discendono: Replica"
  },
  Activity_140082_ActivityPlot = {
    Text = "Cantano una litania per la loro Signora dall'Eterna Fiamma, un coro che promette di non dimenticare mai.\nDal più alto dei cieli Ella discende in una tempesta di luce splendente, la Sua voce proclama la gloria eterna. Quando i Suoi piedi toccheranno la terra, una luce ambrata cadrà sul mondo.\nQuesto è il funerale che Ella offre."
  },
  Activity_140082_ActivityStageEndContent = {
    Text = "L'evento è terminato, attualmente è possibile partecipare solo a \"Fortezza Nascosta\""
  },
  Activity_140082_ActivityTips = {
    Text = "<Title:Panoramica dell'evento>\n1. Durante l'evento, i Custodi possono raccogliere le valute dell'evento \"Sigillo\" della Ricchezza, \"Sigillo\" della Morte e \"Sigillo\" della Guerra tramite le modalità a tempo limitato \"Caccia dei carbonizzati\", \"Il Falò Silenzioso\" e gli Obiettivi. Il \"Sigillo\" della Ricchezza, il \"Sigillo\" della Morte e il \"Sigillo\" della Guerra possono essere usati per acquistare oggetti in \"Una Base Nascosta\", inclusa la Ruota del destino SR a tiratura limitata \"Sole Imminente\", Nucleo Luminoso, Nucleo puro e altro ancora.\n2. Durante l'evento, \"Tormento Eterno\" sarà sbloccato gratuitamente per un periodo limitato. Completa gli obiettivi dell'evento per ottenere anche l'avatar a tiratura limitata \"Con la Chiave d'Argento: Kathigu-Ra\"!\n\n<Title:Durata dell'evento>\n1. 7 settembre, 9:00 - 5 ottobre, 9:00 (GMT+8): tutte le modalità dell'evento sono disponibili.\n2. 5 ottobre, 9:00 - 12 ottobre, 9:00 (GMT+8): sono disponibili solo \"Una Base Nascosta\" e le Ricompense degli Obiettivi.\n\n<Title:Caccia dei carbonizzati>\n1. \"Caccia dei carbonizzati\" contiene 7 livelli, con 1 livello sbloccato automaticamente ogni giorno.\n2. Ogni sfida consumerà \"Menofina\" × 120, e una sfida completata con successo ricompenserà con la valuta dell'evento.\n3. Dopo aver completato un livello, viene sbloccata la funzione \"Ricostituzione\" per quel livello. Nota bene: non è possibile ottenere Affinità quando si utilizza la funzione \"Ricostituzione\".\n4. Puoi usare il Supporto degli Alumni per superare i livelli più facilmente.\n\n<Title:Una Base Nascosta>\n\"Una Base Nascosta\" ha tre negozi, con i seguenti orari di apertura:\n· \"Camera del Tesoro\": apre alle 9:00 del 7 settembre.\n· \"Sala Incarichi\": apre alle 9:00 dell'8 settembre.\n· \"Accampamento di Guerra\": apre alle 9:00 del 9 settembre.\nPuoi selezionare gli oggetti nel negozio per acquistarli direttamente.\n\n<Title:Bonus dell'evento>\n1. Se un Custode possiede specifici Risvegliatori o Ruote del destino (non è necessario schierarli), il \"Sigillo\" della Ricchezza, il \"Sigillo\" della Morte e il \"Sigillo\" della Guerra nelle ricompense delle missioni dei livelli di \"Caccia dei carbonizzati\" possono ricevere bonus aggiuntivi sui drop. I bonus specifici sono i seguenti:\n· Risvegliatore \"Kathigu-Ra\": Illuminare 0/1/2/3 o superiore, bonus 20%/30%/40%/50%.\n· Ruota del destino SSR \"Morte Color Ambra\": Ascensione 0/1/2/3 o superiore, bonus 20%/30%/40%/50%.\n· Ruota del destino SR \"Sole Imminente\": Ascensione 0/1/2/3 o superiore, bonus 20%/30%/40%/50%.\n2. Il \"Bonus dell'evento\" derivante da diversi Risvegliatori o Ruote del destino è calcolato in modo cumulativo.\n3. In particolare, le ricompense di primo completamento per le sfide a Difficoltà Follia non saranno influenzate dal \"Bonus dell'evento\".\n\n<Title:Il Falò Silenzioso>\n1. Ottieni automaticamente 60 \"Sigilli\" della Ricchezza all'ora, con un accumulo massimo di 25 ore.\n\n<Title:L'errante>\n1. Durante l'evento, \"Tormento Eterno\" può essere sbloccato gratuitamente.\n2. Al termine dell'evento, i progressi dell'operazione di \"Tormento Eterno\" verranno mantenuti. Le ricompense dell'operazione coerenti con quelle dell'evento possono ancora essere ottenute completando gli eventi d'indagine che non erano stati completati durante l'evento. Se \"Tormento Eterno\" non è stato sbloccato durante l'evento, può comunque essere sbloccato dopo la fine dell'evento consumando \"Punto di partenza della realtà\" × 3.\n3. Indipendentemente dal fatto che avvenga o meno durante il periodo dell'evento, completare \"L'errante: Tormento Eterno\" ti ricompenserà con la \"Posse: Sole Immortale\"."
  },
  Activity_140082_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_140188_ActivityName = {
    Text = "Flusso d'Infatuazione"
  },
  Activity_140188_ActivityTips = {
    Text = "<Title:Introduzione>\n·Durante l'evento, dopo che il Custode ha estratto cumulativamente una quantità specificata di Primo Argento nell'\"Estrazione Primaria,\" le ricompense corrispondenti possono essere riscattate nel \"Flusso d'Infatuazione.\"\n·Nota bene: il Primo Argento regalato nell'\"Estrazione Primaria\" non verrà conteggiato nella quantità cumulativa di Primo Argento estratto per l'evento."
  },
  Activity_140188_BannerText = {
    Text = "Evento speciale a tempo limitato!"
  },
  Activity_140462_ActivityName = {
    Text = "Ouverture di Tutte le Cose"
  },
  Activity_140462_ActivityTips = {
    Text = "<Title:Introduzione>\n·Durante l'evento, dopo aver completato gli obiettivi specificati, i Custodi possono riscattare le ricompense corrispondenti in \"Ouverture della Natura.\""
  },
  Activity_140462_BannerText = {
    Text = "Ottieni la skin gratis!"
  },
  Activity_140760_ActivityName = {
    Text = "Divus: La Notte Bianca"
  },
  Activity_140760_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Divus: La Notte Bianca\", i Custodi possono utilizzare la formazione preimpostata dal sistema contenente Pollux per affrontare gli stage designati un numero illimitato di volte.\nI Risvegliatori nella Formazione squadra non possono essere modificati durante gli stage dell'evento.\n<Title:Ricompense dell'evento>\nDopo aver completato la sfida di uno stage per la prima volta, è possibile riscuotere una ricompensa di prova nell'interfaccia dell'evento."
  },
  Activity_140761_ActivityName = {
    Text = "Bagliore Marino"
  },
  Activity_140761_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Bagliore Marino\", i Custodi possono utilizzare le squadre preimpostate dal sistema che includono Corposant per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella Formazione squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato la sfida di un livello per la prima volta, puoi riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_140762_ActivityName = {
    Text = "Mostro nella Nebbia"
  },
  Activity_140762_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Mostro nella Nebbia\", i Custodi possono utilizzare formazioni preimpostate dal sistema che includono Mouchette per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, i Risvegliatori nella formazione non possono essere modificati.\n<Title:Ricompense dell'evento>\nDopo aver completato la sfida del livello per la prima volta, è possibile riscuotere le ricompense di prova dall'interfaccia dell'evento."
  },
  Activity_140763_ActivityName = {
    Text = "Poema Senza Nome"
  },
  Activity_140763_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Poema Senza Nome\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono Horla per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscattare le ricompense demo nell'interfaccia dell'evento."
  },
  Activity_140764_ActivityName = {
    Text = "Signore di Necrovia"
  },
  Activity_140764_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Signore di Necrovia\", i Custodi possono utilizzare una formazione preimpostata dal sistema che include Doresain per affrontare il livello designato un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione.\n<Title:Ricompense dell'evento>\nAl primo completamento della sfida del livello, è possibile riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_141306_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_141306_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Pontos\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_141307_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_141307_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Pontos\" può attivare\n<BlueQuality:Ondata Psichica +4, sblocca Sovraesaltazione>"
  },
  Activity_141308_ActivityName = {
    Text = "Fonte del Baratro"
  },
  Activity_141308_ActivityTips = {
    Text = "<Title:Regole dell'Evento>\nDurante il periodo dell'evento \"Fonte del Baratro\", i Custodi possono utilizzare la formazione predefinita del sistema contenente Pontos per sperimentare gli Stadi designati un numero illimitato di volte.\nDurante l'esperienza degli Stadi dell'evento, non è possibile modificare i Risvegliatori nella Formazione squadra.\n<Title:Ricompense dell'Evento>\nDopo aver completato la sfida di uno Stadio per la prima volta, è possibile riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_141462_ActivityName = {
    Text = "Sovrano Dormiente"
  },
  Activity_141462_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Sovrano Dormiente\", i Custodi possono utilizzare formazioni preimpostate dal sistema che includono Tulu per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è consentito apportare modifiche ai Risvegliatori nella formazione squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_141464_ActivityName = {
    Text = "Lady Qian Shan"
  },
  Activity_141464_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Lady Qian Shan\", i Custodi possono utilizzare formazioni preimpostate dal sistema che includono Xu per affrontare gli stage designati un numero illimitato di volte. \nDurante gli stage dell'evento, i Risvegliatori nella formazione non possono essere modificati. \n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida dello stage per la prima volta, è possibile riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_141466_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_141467_ActivityName = {
    Text = "Prigioniero dello Specchio: Replica"
  },
  Activity_141467_ActivityPlot = {
    Text = "Uccello, oh uccello, perché catene spezzate ancora si aggrappano ai tuoi piedi?\nUccello, oh uccello, perché canti solo nel cielo vasto e vuoto?\nTi sei strappato dai rovi, sei fuggito dalla gabbia, le tue ali distese sull'infinito deserto, eppure il tuo canto dolente mai si spegne.\nChi è il compagno fedele che agogni? Dove giace la vera dimora che cerchi?"
  },
  Activity_141467_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente è possibile partecipare solo a \"Sete di Conoscenza\"."
  },
  Activity_141467_ActivityTips = {
    Text = "<Title:Introduzione all'Evento>\n1, Durante l'evento, i Custodi possono raccogliere le valute dell'evento \"Manuale di Cultura Generale\",\"Manuale di Matematica\" e \"Manuale di Letteratura\" tramite le modalità a tempo limitato \"Volo nel Cielo Azzurro\",\"Crociera Onirica\" e gli Obiettivi.\"Manuale di Cultura Generale\",\"Manuale di Matematica\" e \"Manuale di Letteratura\" possono essere utilizzati per acquistare oggetti nella \"Sete di Conoscenza\", inclusa la Ruota del destino SR limitata all'evento \"Piuma Solitaria\", Nucleo Luminoso, Nucleo puro e altro.\n2, Durante l'evento,\"Paesaggio Onirico: Oltre i Cieli: Parte I\" sarà sbloccato gratuitamente a tempo limitato; completando gli Obiettivi dell'evento si potrà ottenere anche l'avatar limitato all'evento \"Con la Chiave d'Argento: Castor\"!\n\n<Title:Durata dell'Evento>\n1, Dal 5 ottobre alle 9:00 al 2 novembre alle 9:00(GMT+8), tutte le modalità dell'evento sono disponibili.\n2, Dal 2 novembre alle 9:00 al 9 novembre alle 9:00(GMT+8), sarà possibile partecipare solo alla \"Sete di Conoscenza\" e agli Obiettivi.\n\n<Title:Volo nel Cielo Azzurro>\n1,\"Volo nel Cielo Azzurro\" include 7 Stadi, uno sbloccato automaticamente ogni 1 giorno.\n2, Ogni sfida consumerà\"Menofina\" × 120; il successo nella sfida farà ottenere valuta dell'evento.\n3, Dopo aver Azzerate uno Stadio, si sblocca la funzione \"Ricostituzione\" per quello Stadio. Nota: quando si utilizza la funzione \"Ricostituzione\", non è possibile ottenere Affinità.\n4, Puoi utilizzare il Supporto dell'associazione alumni per superare i livelli più facilmente.\n\n<Title: Sete di Conoscenza>\nLa \"Sete di Conoscenza\" dispone di tre negozi, con i seguenti orari di apertura:\n·\"Corso Generale\": apre il 5 ottobre alle ore 9.\n·\"Corso di Scienze\": apre il 6 ottobre alle ore 9.\n·\"Corso di Letteratura\": apre il 7 ottobre alle ore 9.\nAll'interno del negozio è possibile selezionare gli oggetti e acquistarli direttamente.\n\n<Title:Bonus Evento>\n1, Se i Custodi possiedono determinati Risvegliatori o Ruote del destino(non è richiesto che siano in squadra), i \"Manuale di Cultura Generale\",\"Manuale di Matematica\" e \"Manuale di Letteratura\" nelle ricompense delle missioni degli Stadi di \"Volo nel Cielo Azzurro\" riceveranno un bonus di drop aggiuntivo. I dettagli del bonus sono i seguenti:\n·Risvegliatore \"Castor\": Illuminare 0/1/2/3 e oltre, bonus 20%/30%/40%/50%.\n·Ruota del destino SSR \"Libertà Insostenibile\": Ascensione 0/1/2/3 e oltre, bonus 20%/30%/40%/50%.\n·Ruota del destino SR \"Piuma Solitaria\": Ascensione 0/1/2/3 e oltre, bonus 20%/30%/40%/50%.\n2, Il \"Bonus Evento\" di diversi Risvegliatori o Ruote del destino viene calcolato in modo cumulativo.\n3, In particolare, le ricompense della prima vittoria in Difficoltà Follia non saranno influenzate dal \"Bonus Evento\".\n\n<Title: Crociera Onirica>\n1, Ogni ora si ottengono automaticamente 60 \"Manuale di Cultura Generale\", con un massimo di accumulo di 25 ore.\n\n<Title:Paesaggio Onirico>\n1, Durante l'evento,\"Paesaggio Onirico: Oltre i Cieli: Parte I\" può essere sbloccato gratuitamente.\n2, Al termine dell'evento, il progresso delle indagini di \"Paesaggio Onirico: Oltre i Cieli: Parte I\" verrà conservato; completando gli Eventi d'Indagine non completati durante l'evento si potranno ottenere le stesse ricompense di indagine disponibili durante l'evento. Se \"Paesaggio Onirico: Oltre i Cieli: Parte I\" non è stato sbloccato durante l'evento, sarà comunque possibile sbloccarlo dopo la fine dell'evento consumando \"Punto di partenza della realtà\" ×7.\n3, Indipendentemente dal fatto che si sia durante l'evento o meno, dopo aver Azzerate \"Paesaggio Onirico: Oltre i Cieli: Parte I\" si potrà ottenere \"Posse: Derisione del Destino\"."
  },
  Activity_141467_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_141509_ActivityName = {
    Text = "Diario di Viaggio nel Reame Segreto"
  },
  Activity_141509_ActivityTips = {
    Text = "<Title:Regole dell'Evento>\n1, Dopo aver completato le missioni degli Archivi designate, i Custodi possono riscuotere le ricompense nel \"Diario di Viaggio nel Reame Segreto\".\n2, Il \"Diario di Viaggio nel Reame Segreto\" terminerà il 27 luglio alle 09:00.\n3, Dopo aver sbloccato gli \"Archivi Premium\", completando le missioni si potranno riscuotere ricompense aggiuntive.\n4, Nota: gli \"Archivi Premium\" sbloccati in questo evento sono validi solo per questo evento. I Custodi sono pregati di valutare attentamente prima di acquistare."
  },
  Activity_141509_BannerText = {
    Text = "Archivi Speciali a Tempo Limitato!"
  },
  Activity_141533_ActivityName = {
    Text = "Ebwynnos Evermore"
  },
  Activity_141533_ActivityPlot = {
    Text = "Ridiamo a gran voce, festeggiamo tutta la notte.\nLasciamo che i nostri artigli trapassino la gola dei nemici, lasciamo che il tempo ordinario arrugginisca nel baratro.\nNon saremo mai più catturati dalla vecchiaia, dalla mediocrità e dalla solitudine.\nQui è Ebwynnos, siamo sempre felici, siamo sempre insieme.\nNon ci separeremo mai."
  },
  Activity_141533_ActivityStageEndContent = {
    Text = "L'evento è Terminato; al momento è possibile partecipare solo ai \"Terreni di Caccia\""
  },
  Activity_141533_ActivityTips = {
    Text = "<Title:Introduzione all'Evento>\n1, Durante l'evento, i Custodi possono raccogliere le valute evento \"\" Preda \" Fresca\",\"\" Preda \" Colossale\" e \"\" Preda \" Primordiale\" tramite la modalità a tempo limitato \"La Caccia all'Alta Casa\" e \"Obiettivi\", e scambiarle nei \"Terreni di Caccia\" per ottenere oggetti, tra cui la Ruota del destino SR limitata all'evento \"La Bussola Errante\", Nucleo Luminoso, Nucleo puro e altro.\n2, Durante l'evento,\"L'errante: Ebwynnos Evermore\"è sbloccato gratuitamente per un periodo limitato; completando gli obiettivi dell'evento si potrà ottenere anche l'avatar limitato \"Con la Chiave d'Argento: Pontos\"!\n\n<Title:Durata dell'Evento>\n1, Dal 29 giugno alle 9:00 al 27 luglio alle 9:00(GMT+8), tutte le modalità evento sono disponibili.\n2, Dal 27 luglio alle 9:00 al 3 agosto alle 9:00(GMT+8), è possibile partecipare solo ai \"Terreni di Caccia\" e agli Obiettivi.\n\n<Title:La Caccia all'Alta Casa>\n1,\"La Caccia all'Alta Casa\" contiene 7 Stadi, uno dei quali si sblocca automaticamente ogni giorno.\n2, Ogni sfida consumerà\"Menofina\" × 120; completando la sfida si otterranno valute evento.\n3, Dopo aver Azzera uno Stadio, si sblocca la funzione \"Ricostituzione\" per quello Stadio. Nota: quando si utilizza la funzione \"Ricostituzione\", non è possibile ottenere Affinità.\n4, Puoi utilizzare il Supporto dell'associazione alumni per superare i livelli più facilmente.\n\n<Title: Terreni di Caccia>\nI \"Terreni di Caccia\" hanno tre negozi, con i seguenti orari di apertura:\n·\"Ferro Freddo\": apertura il 29 giugno alle 9:00.\n·\"Fuoco e Zolfo\": apertura il 30 giugno alle 9:00.\n·\"Stregoneria\": apertura il 1° luglio alle 9:00.\nNei negozi è possibile selezionare gli articoli e acquistarli direttamente.\n\n<Title:Bonus Evento>\n1, I Custodi che possiedono determinati Risvegliatori o Ruote del destino(non è richiesto che siano in formazione) possono ottenere un bonus aggiuntivo sui tre tipi di valuta evento nelle ricompense delle missioni degli Stadi di \"La Caccia all'Alta Casa\":\n·Risvegliatore \"Pontos\": Illuminare 0/1/2/3 e oltre, bonus 20%/30%/40%/50%.\n·Ruota del destino SSR \"Gabbia Vivente\": Ascensione 0/1/2/3 e oltre, bonus 20%/30%/40%/50%.\n·Ruota del destino SR \"La Bussola Errante\": Ascensione 0/1/2/3 e oltre, bonus 20%/30%/40%/50%.\n2, Il \"Bonus Evento\" di diversi Risvegliatori o Ruote del destino viene calcolato in modo cumulativo.\n3, In particolare, le ricompense della prima vittoria in Difficoltà Follia non sono influenzate dal \"Bonus Evento\".\n\n<Title:L'errante>\n1, Durante l'evento,\"L'errante: Ebwynnos Evermore\" può essere sbloccato gratuitamente.\n2, Dopo la fine dell'evento, il progresso d'indagine verrà conservato; completando gli eventi d'indagine non completati durante l'evento si potranno ottenere le stesse ricompense corrispondenti. Se non è stato sbloccato durante l'evento, sarà comunque possibile sbloccarlo dopo la fine dell'evento consumando \"Punto di partenza della realtà\" × 3.\n3, Indipendentemente dal periodo dell'evento, dopo aver Azzera \"L'errante: Ebwynnos Evermore\" si potrà ottenere \"Posse: Il Vuoto\"."
  },
  Activity_141533_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_141534_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_141535_ActivityName = {
    Text = "Estate sotto il Sole Nero: Replica"
  },
  Activity_141535_ActivityPlot = {
    Text = [[
Estate, mare, sole splendente e tanti volti familiari.
Sotto la luce del sole nero, dimentica tutto e affoga in questo sogno di carnevale che esaudisce ogni fantasia.]]
  },
  Activity_141535_ActivityTips = {
    Text = "<Title:Introduzione all'Evento>\n1, Durante l'evento,\"Paesaggio Onirico: Ci Vediamo nell'Isola che Non C'è\"è sbloccato gratuitamente per un periodo limitato!\n2, Durante l'evento, accedendo per 7 giorni cumulativi si potranno ottenere \"Nucleo Luminoso\" × 10 nella \"Festa Estiva\"; il 7° giorno si potrà ottenere in aggiunta l'avatar da battaglia limitato \"Pallavolo 'Grande Generale'\".\n\n<Title:Durata dell'Evento>\n1, Dal 6 luglio alle 9:00 al 20 luglio alle 9:00(GMT+8), tutti i contenuti dell'evento sono disponibili.\n\n<Title:Paesaggio Onirico>\n1, Durante l'evento,\"Paesaggio Onirico: Ci Vediamo nell'Isola che Non C'è\" può essere sbloccato gratuitamente.\n2, Dopo la fine dell'evento, il progresso d'indagine di \"Paesaggio Onirico: Ci Vediamo nell'Isola che Non C'è\" verrà conservato; completando gli eventi d'indagine non completati durante l'evento si potranno ottenere le stesse ricompense d'indagine del periodo dell'evento. Se \"Paesaggio Onirico: Ci Vediamo nell'Isola che Non C'è\" non è stato sbloccato durante l'evento, sarà comunque possibile sbloccarlo dopo la fine dell'evento consumando \"Punto di partenza della realtà\" × 7.\n3, Indipendentemente dal periodo dell'evento, dopo aver Azzera \"Paesaggio Onirico: Ci Vediamo nell'Isola che Non C'è\" si potrà ottenere \"Posse: Ricordo sulla Spiaggia\"."
  },
  Activity_141535_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_141536_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_142866_ActivityName = {
    Text = "Deipara di Lemuria"
  },
  Activity_142866_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Deipara di Lemuria\", i Custodi possono utilizzare formazioni preimpostate dal sistema che includono \"Murphy: Falsonata\" per affrontare gli stage designati un numero illimitato di volte.\n Durante gli stage dell'evento, i Risvegliatori nella formazione non possono essere modificati.\n<Title:Ricompense dell'evento>\nDopo aver completato la sfida dello stage per la prima volta, è possibile riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_142867_ActivityName = {
    Text = "Cacciatrice di Teschi"
  },
  Activity_142867_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Cacciatrice di Teschi\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono Daffodil per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_143933_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_144359_ActivityName = {
    Text = "Testimone di Tutto"
  },
  Activity_144359_ActivityTips = {
    Text = "<Title:Panoramica Evento>\n1. Dopo aver completato i compiti degli Archivi designati, i Custodi possono riscattare le ricompense in \"Testimone di Tutto\".\n2. \"Testimone di Tutto\" terminerà il 24 agosto alle ore 9:00.\n3. Sblocca gli \"Archivi Premium\" per riscattare ricompense extra al completamento dei compiti.\n4. Nota: gli \"Archivi Premium\" sbloccati in questo evento sono validi solo per questo evento. Custodi, consumate in modo razionale."
  },
  Activity_144359_BannerText = {
    Text = "Archivi Speciali a Tempo Limitato!"
  },
  Activity_145382_ActivityName = {
    Text = "Caduta della Balena"
  },
  Activity_145382_ActivityTips = {
    Text = [[
<Title:Regole Evento>
Durante l'evento "Caduta della Balena", i Custodi possono usare formazioni preimpostate dal sistema che includono "Lotan: Cetarchon" per sperimentare le fasi designate un numero illimitato di volte.
 Quando si sperimentano le fasi dell'evento, i Risvegliatori nella formazione non possono essere modificati.
<Title:Ricompense Evento>
Dopo aver completato la sfida della fase per la prima volta, puoi riscattare le ricompense di prova nell'interfaccia dell'evento.]]
  },
  Activity_145383_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_145383_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Lotan: Cetarchon\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_145384_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_145384_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Lotan: Cetarchon\" può attivare\n<BlueQuality:Ondata Psichica +4, Sblocca Sovraesaltazione>"
  },
  Activity_145458_ActivityName = {
    Text = "Il Gioco del Leviatano"
  },
  Activity_145458_ActivityPlot = {
    Text = "Eroi avidi bramano troni immortali, madri disperate cercano figli resuscitati, e folli stregoni hanno fame di conoscenza proibita—si inginocchiano davanti a Esso, supplicando con le stesse parole che Esso ascolta da oltre diecimila anni.\nEsso concede loro tutto, solo per vederli perdere ogni cosa. Ha assistito a quattromila brutali contese, eppure rimane insaziabile.\nQuesta volta, i cancelli dell'arena si aprono per te. Vieni, digli—cosa desideri?\nDigli in cosa differisci da quelle quattromila anime cadute."
  },
  Activity_145458_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente è disponibile solo \"Testo Temporaneo\"."
  },
  Activity_145458_ActivityTips = {
    Text = "<Title:Panoramica dell'evento>\nDurante l'evento, i Custodi possono raccogliere la valuta dell'evento \"Sacrificio Cremisi\" tramite la modalità a tempo limitato \"Avidità e Sete di Sangue\" e gli \"Obiettivi\". Il \"Sacrificio Cremisi\" può essere scambiato per ottenere ricompense presso l'\"Altare dell'Arena\", tra cui l'esclusiva Ruota del destino SR \"Osso della Fame Immortale\", Nucleo Luminoso, Nucleo puro, Frammento Eterico, Cristallo Mimetico e altro ancora.\n\n<Title:Avidità e Sete di Sangue>\n1. \"Avidità e Sete di Sangue\" contiene 5 livelli, con 1 livello sbloccato automaticamente ogni 2 giorni.\n2. Ciascuna sfida consuma 120 Menofina. Completare con successo una sfida ricompensa con la valuta dell'evento \"Sacrificio Cremisi\".\n3. Dopo aver superato un livello, si sblocca la funzione \"Ricostituzione\" per quel livello. Nota bene: non è possibile ottenere Affinità quando si utilizza la funzione \"Ricostituzione\".\n4. Puoi usare il Supporto degli Alumni per superare i livelli più facilmente.\n\n<Title:Bonus dell'evento>\n1. I Custodi che possiedono Risvegliatori o Ruote del destino specifici (non è necessario schierarli) possono ottenere bonus aggiuntivi sui drop di \"Sacrificio Cremisi\" nelle ricompense delle missioni di livello di \"Avidità e Sete di Sangue\" (inclusa la Ricostituzione). I bonus specifici sono i seguenti:\nRisvegliatore \"Lotan: Cetarchon\": Illuminare 0/1/2/3 o superiore, bonus 20%/30%/40%/50%.\nRuota del destino SSR \"Cetus Occasus\": Ascensione 0/1/2/3 o superiore, bonus 20%/30%/40%/50%.\nRuota del destino SR \"Osso della Fame Immortale\": Ascensione 0/1/2/3 o superiore, bonus 20%/30%/40%/50%.\n2. I \"Bonus dell'evento\" derivanti da diversi Risvegliatori o Ruote del destino sono calcolati in modo cumulativo.\n3. In particolare, le ricompense di primo completamento per le sfide a Difficoltà Follia non sono influenzate dai bonus sopra citati.\n\n<Title:L'errante>\n1. Durante l'evento, \"L'errante: Finché il Ceto Non Cade\" può essere sbloccato gratuitamente.\n2. Al termine dell'evento, i progressi dell'operazione di \"L'errante: Finché il Ceto Non Cade\" verranno mantenuti. Completare gli Eventi d'Indagine non terminati durante l'evento conferirà comunque le stesse ricompense dell'operazione previste durante l'evento. Se \"L'errante: Finché il Ceto Non Cade\" non è stato sbloccato durante l'evento, può comunque essere sbloccato al termine dell'evento consumando \"Punto di partenza della realtà\" ×3.\n3. A prescindere dal fatto che avvenga durante il periodo dell'evento o meno, completare \"L'errante: Finché il Ceto Non Cade\" ricompenserà con la \"Posse: Tempesta Divoratrice di Cetus\".\n\n<Title:Durata dell'evento>\n1. 27 luglio, 9:00 - 24 agosto, 9:00 (GMT+8): tutti i contenuti della Panoramica dell'evento sono disponibili.\n2. 24 agosto, 9:00 - 31 agosto, 9:00 (GMT+8): rimangono disponibili solo l'\"Altare dell'Arena\" e le \"Ricompense degli Obiettivi\"; tutti gli altri contenuti sono terminati e non sono più accessibili.\n3. Dopo il 31 agosto alle 9:00 (GMT+8), qualsiasi quantità residua non scambiata di \"Sacrificio Cremisi\" verrà convertita a un tasso di 40 Rosa dorata per unità. Custodi, controllate la vostra casella di posta."
  },
  Activity_145458_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_145459_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_145465_ActivityName = {
    Text = "Se la Vita Fosse Normale: Replica"
  },
  Activity_145465_ActivityPlot = {
    Text = "Hai mai immaginato come sarebbe la vita di tutti se il disastro non avesse mai colpito?\nIl tuo potere di salvare il mondo non ha dove essere impiegato, e ogni giorno ti affanni per una banale vita universitaria e per guadagnare una misera quantità di crediti. Il cortile non è più popolato da figure che si allenano per la battaglia; al suo posto, file di tende di tela per le attività dei club, insieme a voci di reclutamento e grida giocose. Quando suona la campanella, gli studenti affamati riempiono immediatamente la mensa...\nSe bussassi alle porte di coloro a cui tieni, che tipo di volti sorridenti vedresti?"
  },
  Activity_145465_ActivityStageEndContent = {
    Text = "L'evento \"Se Tutto Fosse Come Sempre\" è terminato. Attualmente è possibile partecipare solo all'\"Edificio del Consiglio Studentesco\"."
  },
  Activity_145465_ActivityTips = {
    Text = "<Title:Panoramica Evento>\n1. Durante l'evento, puoi raccogliere la valuta dell'evento \"Conchiglie sulla Riva\" tramite il gameplay a tempo limitato \"Novità Sotto il Sole\". Puoi usare le \"Conchiglie sulla Riva\" per acquistare oggetti nell'\"Edificio dell'Unione Studentesca\", tra cui Nucleo Luminoso, Nucleo puro, Frammento Eterico e altro ancora.\n2. Durante l'evento, \"Paesaggio Onirico: Addio, Isola che Non C'è\" sarà disponibile per l'accesso gratuito a tempo limitato!\n\n<Title:Durata Evento>\n1. 3 agosto, ore 9:00 - 17 agosto, ore 9:00 (GMT+8): tutti i gameplay dell'evento sono disponibili.\n2. 17 agosto, ore 9:00 - 24 agosto, ore 9:00 (GMT+8): puoi partecipare solo all'\"Edificio dell'Unione Studentesca\" e riscuotere le Ricompense Obiettivi.\n\n<Title:Novità Sotto il Sole>\n1. \"Novità Sotto il Sole\" è composta da 5 livelli, con uno che si apre automaticamente ogni 2 giorni.\n2. Ogni sfida consumerà 120 Menofina e le sfide completate con successo ti forniranno la valuta dell'evento.\n3. Dopo aver completato un livello, la funzione \"Ricostituzione\" per quel livello verrà sbloccata. Nota: quando usi la funzione \"Ricostituzione\", non puoi ottenere Affinità.\n4. Puoi arruolare l'aiuto degli Alumni per superare i livelli più facilmente.<Title:Edificio dell'Unione Studentesca>\nL'\"Edificio dell'Unione Studentesca\" ha un negozio che apre il 3 agosto alle ore 9:00.\nNel negozio, puoi selezionare gli oggetti per l'acquisto diretto.\n\n<Title:Paesaggio Onirico>\n1. Durante l'evento, puoi sbloccare gratuitamente \"Paesaggio Onirico: Addio, Isola che Non C'è\".\n2. Al termine dell'evento, i tuoi progressi nell'operazione per \"Paesaggio Onirico: Addio, Isola che Non C'è\" verranno mantenuti. Completare eventuali eventi d'indagine non terminati durante il periodo dell'evento ti fornirà comunque ricompense d'operazione coerenti con il periodo dell'evento. Se non hai sbloccato \"Paesaggio Onirico: Addio, Isola che Non C'è\" durante l'evento, puoi ancora sbloccarlo dopo l'evento consumando \"Punto di partenza della realtà\" *7.\n3. Indipendentemente dal fatto che sia durante l'evento o meno, completare \"Paesaggio Onirico: Addio, Isola che Non C'è\" ti garantirà \"Posse: Un Sogno Fugace\"."
  },
  Activity_145465_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_145466_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_145717_ActivityName = {
    Text = "Luna Nuova e Neve Profonda"
  },
  Activity_145717_ActivityPlot = {
    Text = "Il settuplice rito di adorazione, il triplice giuramento sacro—porta una fede devota nella fata bianca come la neve e sali fino a dove il cielo e la neve si incontrano, ed ella esaudirà ogni tuo desiderio. Fino all'ultimo. Ogni anima ha il suo scopo, e sotto ogni scopo si cela la propria menzogna. Dissotterrale. Portale alla luce... prima di arrenderti alla superficie impeccabile della sua narrazione. Non sprofondare in questa neve profonda al suo fianco."
  },
  Activity_145717_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente, sono disponibili solo i \"Rituali della Fata\"."
  },
  Activity_145717_ActivityTips = {
    Text = "<Title:Panoramica Evento>\n1. Durante l'evento, i Custodi possono raccogliere le valute evento \"Mela Cremisi\", \"Mela d'Oro\" e \"Mela Caramellata\" tramite il gameplay a tempo limitato \"Tesori di Umapati\" e \"Obiettivi\", e scambiarle con oggetti alla \"Cerimonia della Fata\", inclusa l'esclusiva Ruota del destino SR \"Verità Serena\", Nucleo Luminoso, Nucleo puro e altro ancora.\n2. Completare gli obiettivi dell'evento durante l'evento può anche ricompensare l'avatar esclusivo \"Con la Chiave d'Argento: Caraboo\"!\n\n<Title:Durata Evento>\n1. 24 agosto, 9:00 - 21 settembre, 9:00 (GMT+8): Tutto il gameplay dell'evento è disponibile.\n2. 21 settembre, 9:00 - 28 settembre, 9:00 (GMT+8): Sono disponibili solo \"Rituali della Fata\" e le ricompense degli obiettivi.\n<Title:Tesori di Umapati>\n1. \"Tesori di Umapati\" contiene 7 livelli, con 1 livello sbloccato automaticamente ogni giorno.\n2. Ogni sfida consuma 120 Menofina. Completare con successo una sfida ricompensa con valuta evento.\n3. Dopo aver completato un livello, viene sbloccata la funzione \"Ricostituzione\" per quel livello. Nota: l'Affinità non può essere ottenuta utilizzando la funzione \"Ricostituzione\".\n4. Puoi usare il Supporto Alumni per aiutarti a completare i livelli più facilmente.\n\n<Title: Rituali della Fata>\n1. \"Rituali della Fata\" ha tre negozi, con orari di apertura come segue:\n\"Benedizione della Neve\": Apre alle 9:00 del 24 agosto.\n\"Benedizione del Gelo\": Apre alle 9:00 del 25 agosto.\n\"Benedizione del Bianco\": Apre alle 9:00 del 26 agosto.\n2. Ogni \"Ricevi Benedizioni\" consumerà 750 \"Mela Cremisi\"/\"Mela d'Oro\"/\"Mela Caramellata\" per ottenere casualmente cinque ricompense di oggetti dai \"Rituali della Fata\".\n3. Le ricompense degli oggetti in ogni \"Rituali della Fata\" sono divise in due tipi: \"Oggetti Speciali\" e \"Oggetti comuni\". Durante un ripristino, la quantità rimanente delle ricompense degli Oggetti Speciali può essere reimpostata al limite. Le regole specifiche sono le seguenti:\n(1) Primi 2 Ripristini: Quando gli \"Oggetti Speciali\" non hanno quantità rimanente, i Custodi possono scegliere di reimpostare, il che ripristinerà le quantità rimanenti sia degli \"Oggetti Speciali\" che degli \"Oggetti comuni\" al limite; oppure possono scegliere di continuare a scambiare. Quando anche gli \"Oggetti comuni\" non hanno quantità rimanente, è necessario eseguire un ripristino per continuare a scambiare.\n(2) A partire dal 3° Ripristino: Un ripristino può essere eseguito solo quando gli \"Oggetti comuni\" non hanno quantità rimanente. Il ripristino ripristinerà la quantità rimanente degli \"Oggetti comuni\" al limite, mentre gli \"Oggetti Speciali\" non verranno più reimpostati.\n\n<Title:Bonus Evento>\n1. I Custodi che possiedono specifici Risvegliatori o Ruote del destino (non è necessario che siano schierati) possono guadagnare bonus di drop aggiuntivi per tutte e tre le valute evento nelle ricompense delle missioni del livello \"Tesori di Umapati\":\nRisvegliatore \"Caraboo\": Illuminare 0/1/2/3 o superiore, bonus 20%/30%/40%/50%.\nRuota del destino SSR \"Inganno Dolce\": Ascensione 0/1/2/3 o superiore, bonus 20%/30%/40%/50%.\nRuota del destino SR \"Verità Serena\": Ascensione 0/1/2/3 o superiore, bonus 20%/30%/40%/50%.\n2. Più \"Bonus Evento\" possono essere accumulati e calcolati insieme.\n3. Nota: Le ricompense del primo completamento per le sfide di Difficoltà Follia non sono influenzate dal \"Bonus Evento\"."
  },
  Activity_145717_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_146540_ActivityName = {
    Text = "Pellegrinaggio Echeggiante·Regno Astrale VI"
  },
  Activity_146540_ActivityPlot = {
    Text = "Memoria d'Illusione sigillata e archiviata, un viaggio registrato nel passato. Nei momenti del ricordo, non dimenticare di offrire il tuo reverente Tributo."
  },
  Activity_146541_ActivityName = {
    Text = "Archivi di Iperborea"
  },
  Activity_146541_ActivityTips = {
    Text = [[
Regole Evento:
1. Completa i compiti per riscuotere le ricompense negli Archivi di Iperborea
2. Gli Archivi di Iperborea rimangono accessibili in modo permanente
3. Sblocca gli Archivi Premium per guadagnare ricompense extra al completamento dei compiti
Nota: Gli Archivi Premium attivati hanno effetto solo in questo evento degli Archivi.]]
  },
  Activity_147423_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_147423_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Tinct: Vespera\" può attivare<BlueQuality:Illuminare 3>"
  },
  Activity_147424_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_147424_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Tinct: Vespera\" può attivare\n<BlueQuality:Approfondimento Personalità +4, sblocca Sovraesaltazione>"
  },
  Activity_147425_ActivityName = {
    Text = "Statistica principale scelta casualmente tra Tasso Crit., Danno Crit., Livello di Ricarica della Chiave d'Argento o Livello Ricarica Aliemus."
  },
  Activity_147425_ActivityTips = {
    Text = "<Title:Regole Evento>\nDurante l'evento \"Genesi: Sovrano\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono Genesi: Sovrano per sperimentare i livelli designati un numero illimitato di volte.\nQuando si sperimentano i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense Evento>\nDopo aver completato la sfida del livello per la prima volta, puoi riscuotere le ricompense dimostrative nell'interfaccia dell'evento."
  },
  Activity_147426_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_148119_ActivityName = {
    Text = "Tempo Extrascolastico"
  },
  Activity_148119_ActivityTips = {
    Text = [[
<Title:Panoramica Evento>
1. Dopo aver completato i compiti degli Archivi designati, i Custodi possono riscuotere le ricompense nelle "Ore Doposcuola".
2. Le "Ore Doposcuola" termineranno il 21 settembre alle 9:00.
3. Sblocca gli "Archivi Premium" per riscuotere ricompense extra al completamento dei compiti.
4. Nota: Gli "Archivi Premium" sbloccati in questo evento sono validi solo per questo evento. Custodi, consumate in modo razionale.]]
  },
  Activity_148119_BannerText = {
    Text = "Archivi Speciali a Tempo Limitato!"
  },
  Activity_148887_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_148888_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_148888_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Spergiuro·Ogier\" può attivare\n<BlueQuality:Approfondimento della personalità +4 e sbloccare Sovraesaltazione>"
  },
  Activity_148889_ActivityName = {
    Text = "Cavaliere dell'ombra funesta"
  },
  Activity_148889_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Cavaliere dell'Ombra Funesta\", i Custodi possono utilizzare una squadra preimpostata che include \"Ogier: Vincolato dal giuramento\" per provare la fase di prova infinite volte.\nDurante la fase di prova, la formazione della squadra non può essere modificata.\n<Title:Ricompense dell'evento>\nAl primo completamento della prova, le relative ricompense possono essere riscattate nell'interfaccia dell'evento."
  },
  Activity_148890_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_148890_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Spergiuro·Ogier\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_150852_ActivityName = {Text = "Il Pittore"},
  Activity_150852_ActivityTips = {
    Text = "<Title:Regole dell'evento>\n Durante l'evento \"Il Pittore\", i Custodi possono utilizzare le formazioni preimpostate dal sistema che includono Pickman per affrontare i livelli designati un numero illimitato di volte.\n Durante i livelli dell'evento, non è possibile modificare i Risvegliatori nella Formazione squadra.\n<Title:Ricompense dell'evento>\n Dopo aver completato la sfida del livello per la prima volta, puoi riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_150860_ActivityName = {
    Text = "Fiore di Melma"
  },
  Activity_150860_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Fiore di Melma\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono Lily per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_151263_ActivityName = {
    Text = "Nato nell'oscurità"
  },
  Activity_151263_ActivityTips = {
    Text = "<Title:Panoramica dell'evento>\n1. Dopo aver completato i compiti designati degli Archivi, i Custodi possono riscattare le ricompense in \"Nati nell'Oscurità\".\n2. \"Nati nell'Oscurità\" terminerà il 19 ottobre alle 9:00.\n3. Sblocca gli \"Archivi Premium\" per riscattare ricompense extra al completamento dei compiti.\n4. Attenzione: gli \"Archivi Premium\" sbloccati in questo evento sono validi solo per questo evento. Custodi, siete pregati di spendere responsabilmente."
  },
  Activity_151263_BannerText = {
    Text = "Archivi Speciali a Tempo Limitato!"
  },
  Activity_151299_ActivityName = {
    Text = "L'ora della strega furtiva"
  },
  Activity_151299_ActivityTips = {
    Text = "<Title:L'Ora della Strega Furtiva>\nQuesto evento degli Archivi include 8 pacchi regalo; il primo pacco regalo può essere riscattato gratuitamente.\nDopo aver acquistato \"L'Ora della Strega Furtiva\", potrai riscattare immediatamente il 2° pacco regalo e sbloccare i pacchi 3-8 dopo determinati periodi di attesa.\nAcquista prima delle 9:00 del 19 ottobre per ricevere inoltre l'avatar esclusivo \"Non bussare\" e \"Invito dell'Informe\" ×10!\n\"L'Ora della Strega Furtiva\" è disponibile per un periodo limitato; completa l'acquisto prima delle 9:00 del 16 novembre. Dopo l'acquisto, il termine dell'evento degli Archivi verrà prorogato fino alle 9:00 del 23 novembre, concedendo ai Custodi più tempo per riscattare le ricompense!"
  },
  Activity_151299_BannerText = {
    Text = "Archivi Speciali a Tempo Limitato!"
  },
  Activity_151848_ActivityName = {
    Text = "La Strega Rospo"
  },
  Activity_151848_ActivityTips = {
    Text = "<Title:Regole dell’evento>\nDurante l’evento «La Strega Rospo», i Custodi possono usare una squadra preimpostata che include Vivian per affrontare senza limiti il livello di prova.\nDurante il livello di prova non è possibile modificare la formazione della squadra.\n<Title:Ricompense dell’evento>\nDopo aver completato la prova per la prima volta, le ricompense della prova possono essere ritirate dall’interfaccia dell’evento."
  },
  Activity_151849_ActivityName = {
    Text = "E poi non ne rimase nessuno"
  },
  Activity_151849_ActivityPlot = {
    Text = "In una casetta sull’albero accogliente, una strega solitaria sonnecchia nel suo calderone. Nel caotico teatro della sua mente si sta svolgendo una pièce piuttosto insolita."
  },
  Activity_151849_ActivityStageEndContent = {
    Text = "L’evento è terminato. Al momento è disponibile solo il «Calderone di Pozioni»."
  },
  Activity_151849_ActivityTips = {
    Text = "<Title:Introduzione all'evento>\n1. Durante l'evento, i Custodi possono ottenere le valute dell'evento \"Gettone Rospo Crudele\", \"Gettone Rospo Pallido\" e \"Gettone Belle Rospo\" tramite la modalità a tempo \"Serata del mistero omicida\" e \"Obiettivi\", e scambiare oggetti nel \"Calderone di Pozioni\", tra cui la SR Ruota del destino limitata all'evento \"Lei e la cavità del suo albero\", il Nucleo Luminoso, il Nucleo puro e altri.\n2. Durante l'evento, \"L'errante: I diari di una principessa\" è sbloccabile gratuitamente per un tempo limitato; completando gli obiettivi dell'evento si potrà inoltre ottenere l'avatar esclusivo \"Con la Chiave d'Argento: Vivian\"!\n\n<Title:Orario dell'evento>\n1. Dal 19 ottobre alle ore 09:00 al 16 novembre alle ore 09:00 (GMT+8), tutte le modalità dell'evento sono disponibili.\n2. Dal 16 novembre alle ore 09:00 al 23 novembre alle ore 09:00, sono disponibili solo il \"Calderone di Pozioni\" e gli Obiettivi.\n\n<Title:Serata del mistero omicida>\n1. \"Serata del mistero omicida\" comprende 7 Stadi; ogni giorno ne viene aperto automaticamente 1.\n2. Ogni sfida consuma Menofina ×120; superando la sfida si ottengono valute dell'evento.\n3. Dopo aver azzerato uno Stadio, si sblocca la funzione \"Ricostituzione\" per quello Stadio. Nota: usando \"Ricostituzione\" non si ottiene Affinità.\n4. È possibile usare il Supporto degli Alumni per superare gli Stadi più facilmente.\n\n<Title:Calderone di Pozioni>\n1. Il \"Calderone di Pozioni\" ha tre negozi, con i seguenti orari di apertura:\n· \"Duello Mortale\": si apre il 19 ottobre alle ore 09:00.\n· \"Azzardo del Martire\": si apre il 20 ottobre alle ore 09:00.\n· \"Ballo Romantico\": si apre il 21 ottobre alle ore 09:00.\n2. Ogni \"Preparare pozione\" consuma Gettone Rospo Crudele / Gettone Rospo Pallido / Gettone Belle Rospo ×750 e fornisce in modo casuale cinque oggetti ricompensa del \"Calderone di Pozioni\".\n3. Le ricompense di ciascun Calderone di Pozioni sono divise in \"Oggetti Speciali\" e \"Oggetti comuni\". Il ripristino permette di riportare al massimo la quantità residua degli Oggetti Speciali; regole specifiche:\n（1）Primi 2 ripristini: quando gli \"Oggetti Speciali\" sono esauriti, il Custode può scegliere di ripristinare, il che riporta al massimo le quantità residue di \"Oggetti Speciali\" e \"Oggetti comuni\"; oppure può continuare a \"Preparare pozione\", e quando anche gli \"Oggetti comuni\" sono esauriti, bisogna ripristinare per continuare.\n（2）Dal 3° ripristino: si può ripristinare solo quando gli \"Oggetti comuni\" sono esauriti; il ripristino riporta al massimo solo gli \"Oggetti comuni\", e gli \"Oggetti Speciali\" non vengono più ripristinati.\n\n<Title:Bonus evento>\n1. Un Custode che possiede specifici Risvegliatori o Ruote del destino (non è richiesto che siano schierati) ottiene un bonus di drop aggiuntivo per Gettone Rospo Crudele, Gettone Rospo Pallido e Gettone Belle Rospo nelle ricompense degli Stadi di \"Serata del mistero omicida\", come segue:\n· Risvegliatore \"Vivian\": Illuminare 0/1/2/3 o superiore, bonus 20%/30%/40%/50%.\n· SSR Ruota del destino \"L'enigma del veggente\": Ascensione 0/1/2/3 o superiore, bonus 20%/30%/40%/50%.\n· SR Ruota del destino \"Lei e la cavità del suo albero\": Ascensione 0/1/2/3 o superiore, bonus 20%/30%/40%/50%.\n2. I bonus di evento di diversi Risvegliatori o Ruote del destino si sommano.\n3. In particolare, le ricompense per il primo completamento della sfida a Difficoltà Follia non sono influenzate dal \"Bonus evento\".\n\n<Title:L'errante>\n1. Durante l'evento, \"I diari di una principessa\" può essere sbloccato gratuitamente.\n2. Al termine dell'evento, i progressi di indagine dei \"I diari di una principessa\" vengono conservati; completando gli Eventi d'Indagine non completati durante l'evento si possono ottenere le stesse ricompense d'indagine. Se \"I diari di una principessa\" non è stato sbloccato durante l'evento, dopo la fine si può comunque sbloccarlo consumando Punto di partenza della realtà ×3.\n3. Indipendentemente dal periodo dell'evento, completando \"L'errante: I diari di una principessa\" si ottiene la Posse \"Male Notturno\"."
  },
  Activity_151849_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_151850_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_151850_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Vivian\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_151851_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_151852_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_151852_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Vivian\" può attivare\n<BlueQuality:Impeto psichico +4, Sblocca Sovraesaltazione>"
  },
  Activity_152045_ActivityName = {
    Text = "Se la gloria svanisse"
  },
  Activity_152045_ActivityPlot = {
    Text = "Nel corso dei secoli, innumerevoli poeti hanno cantato le lodi dei cavalieri, intessendo le loro storie in ballate oniriche.\nEppure ad alcuni, fin dall'inizio del loro viaggio, è stato negato il diritto stesso di sognare."
  },
  Activity_152045_ActivityStageEndContent = {
    Text = "L'evento è terminato. Al momento è disponibile solo \"Peddler's Pack\"."
  },
  Activity_152045_ActivityTips = {
    Text = "<Title:Panoramica dell'evento>\nDurante l'evento, i Custodi possono raccogliere la valuta dell'evento \"Medal of Old\" tramite le modalità a tempo limitato \"Quest for the Grail\" e \"Obiettivi\". \"Medal of Old\" può essere scambiata con generose ricompense nel \"Peddler's Pack\", tra cui l'esclusiva Ruota del destino SR dell'evento \"Shadowed by the Past\", \"Nucleo puro\", \"Nucleo Luminoso\", \"Frammento Eterico\", \"Cristallo Mimetico\" e altro ancora.\nDurante l'evento, completare le missioni in \"Obiettivi\" conferisce l'avatar esclusivo dell'evento \"Con la Chiave d'Argento: Ogier: Oathbound\", la Ruota del destino SR esclusiva dell'evento \"Shadowed by the Past\", Argento e una grande quantità della valuta dell'evento \"Medal of Old\".\n\n<Title:Durata dell'evento>\n21 settembre, 9:00 - 19 ottobre, 9:00 (GMT+8): tutti i contenuti dell'evento sono disponibili.\n19 ottobre, 9:00 - 26 ottobre, 9:00 (GMT+8): rimangono disponibili solo \"Peddler's Pack\" e \"Obiettivi\"; tutti gli altri contenuti sono terminati e non sono più accessibili.\n\n<Title:Quest for the Grail>\n\"Quest for the Grail\" contiene 9 livelli, con 1 livello sbloccato automaticamente ogni giorno.\nOgni sfida consuma 120 Menofina. Sfidare livelli diversi conferisce drop di materiali differenti, oltre alla valuta dell'evento \"Medal of Old\".\nI livelli in questo evento sono livelli di combattimento diretto per materiali, e possono essere sottoposti a Ricostituzione dopo il completamento! Ogni \"Ricostituzione\" consuma 120 Menofina.\nNota bene: non è possibile ottenere Affinità quando si utilizza la funzione \"Ricostituzione\".\n\n<Title:Bonus dell'evento>\nI Custodi che possiedono Risvegliatori o Ruote del destino specifici (non è necessario schierarli) possono ottenere bonus aggiuntivi sui drop di \"Medal of Old\" nelle ricompense delle missioni di livello di \"Quest for the Grail\" (inclusa la Ricostituzione). I bonus specifici sono i seguenti: Risvegliatore \"Ogier: Oathbound\": Illuminare 0/1/2/3 o superiore, bonus 20%/30%/40%/50%. Ruota del destino SSR \"Ever Sunward\": Ascensione 0/1/2/3 o superiore, bonus 20%/30%/40%/50%. Ruota del destino SR \"Shadowed by the Past\": Ascensione 0/1/2/3 o superiore, bonus 20%/30%/40%/50%.\nI \"Bonus dell'evento\" derivanti da diversi Risvegliatori sono calcolati in modo cumulativo.\nIn particolare, le ricompense di primo completamento per le sfide a Difficoltà Follia non sono influenzate dal \"Bonus dell'evento\".\n\n<Title:Peddler's Pack>\nIl \"Peddler's Pack\" è disponibile solo dal 21 settembre alle 9:00 al 26 ottobre alle 9:00 (GMT+8).\nDopo il 26 ottobre alle 9:00 (GMT+8), le \"Medal of Old\" non scambiate rimanenti verranno convertite al tasso di 40 Rosa dorata per unità. Custodi, ricordatevi di controllare la vostra casella di posta."
  },
  Activity_152045_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_152381_ActivityName = {
    Text = "Statistica principale scelta casualmente tra Tasso Crit., Danno Crit., Livello di Ricarica della Chiave d'Argento o Livello Ricarica Aliemus."
  },
  Activity_152381_ActivityTips = {
    Text = "<Title: Testo temporaneo>\n· Questi Archivi Limitati includono 8 pacchetti. Il primo può essere riscattato gratuitamente, mentre per riscattare i pacchetti dal 2 all'8 è necessario acquistare \"Testo temporaneo\".\n· Dopo aver acquistato \"Testo temporaneo\", si può riscattare subito la ricompensa del secondo pacchetto; per quelli successivi bisogna attendere un determinato periodo di tempo.\n· Acquistando \"Testo temporaneo\" prima del 30 novembre alle 9:00 si ottengono anche ricompense extra: l'avatar esclusivo \"Testo temporaneo\" e 10 \"Inviti dell'Informe\"!\n· L'acquisto di \"Testo temporaneo\" è disponibile solo per un periodo limitato. Una volta scaduto, non sarà più possibile acquistarlo. I Custodi sono invitati ad acquistarlo entro il 4 gennaio alle 9:00. Dopo l'acquisto, la fine di questi Archivi Limitati sarà posticipata all'11 gennaio alle 9:00, dando a tutti i Custodi più tempo per riscattare le ricompense!"
  },
  Activity_152381_BannerText = {
    Text = "Archivi Speciali a Tempo Limitato!"
  },
  Activity_152738_ActivityName = {
    Text = "Statistica principale scelta casualmente tra Tasso Crit., Danno Crit., Livello di Ricarica della Chiave d'Argento o Livello Ricarica Aliemus."
  },
  Activity_152738_ActivityTips = {
    Text = "<Title:Regole dell'evento>\n· Durante l'evento \"Testo temporaneo\", i Custodi possono usare la squadra preimpostata dal sistema che include Tai Sui per affrontare senza limiti gli Stadi designati.\n· Durante le sfide degli Stadi dell'evento non è possibile modificare i Risvegliatori nella Formazione squadra.\n<Title:Ricompense evento>\n· Dopo aver completato per la prima volta una sfida di uno Stadio, è possibile riscattare le ricompense di prova dalla schermata dell'evento."
  },
  Activity_152813_ActivityName = {
    Text = "Statistica principale scelta casualmente tra Tasso Crit., Danno Crit., Livello di Ricarica della Chiave d'Argento o Livello Ricarica Aliemus."
  },
  Activity_152813_ActivityPlot = {
    Text = "Statistica principale scelta casualmente tra Tasso Crit., Danno Crit., Livello di Ricarica della Chiave d'Argento o Livello Ricarica Aliemus."
  },
  Activity_152813_ActivityStageEndContent = {
    Text = "L’evento è terminato. È ancora disponibile solo il «Negozio di Scambio dell’evento Taisui»."
  },
  Activity_152813_ActivityTips = {
    Text = "<Title:Introduzione all'evento>\n1. Durante l'evento, i Custodi possono raccogliere la valuta evento \"Gettone evento Tai Sui\" partecipando alla modalità a tempo \"Modalità Evento Tai Sui\" e completando gli \"Obiettivi\". I \"Gettoni evento Tai Sui\" possono essere scambiati nel \"Negozio di Scambio evento Tai Sui\" per ottenere ricche ricompense, tra cui la Ruota del destino SR limitata dell'evento \"Ruota del destino SR Tai Sui\", il \"Nucleo puro\", il \"Nucleo Luminoso\", il \"Frammento Eterico\" e il \"Cristallo Mimetico\".\n2. Durante l'evento, completando gli incarichi degli \"Obiettivi\" si possono ottenere l'avatar limitato dell'evento \"Con la Chiave d'Argento: Tai Sui\", la Ruota del destino SR limitata dell'evento \"Ruota del destino SR Tai Sui\", Argento e una grande quantità di valuta evento \"Gettone evento Tai Sui\".\n\n<Title:Periodo dell'evento>\n1. Dal 25 gennaio alle 9:00 al 22 febbraio alle 9:00 (GMT+8): tutti i contenuti dell'evento sono disponibili.\n2. Dal 22 febbraio alle 9:00 al 1° marzo alle 9:00 (GMT+8): restano disponibili solo il \"Negozio di Scambio evento Tai Sui\" e gli \"Obiettivi\"; tutti gli altri contenuti sono terminati e non è più possibile parteciparvi.\n\n<Title: Testo temporaneo>\n1. L'ingresso degli Stadi dell'evento Tai Sui comprende 9 Stadi, di cui 1 viene sbloccato automaticamente ogni giorno.\n2. Ogni sfida consuma 120 \"Menofina\". Oltre a ottenere materiali diversi in base allo Stadio affrontato, si riceveranno anche \"Gettoni evento Tai Sui\".\n3. Gli Stadi di questo evento sono Stadi di raccolta materiali con combattimenti diretti. Dopo averli completati, è possibile avviare la Ricostituzione! Ogni Ricostituzione consuma 120 \"Menofina\".\n4. Attenzione: usando la funzione \"Ricostituzione\" non si ottiene Affinità.\n\n<Title: Bonus evento>\n1. Possedere determinati Risvegliatori o Ruote del destino (non è necessario schierarli) fornisce un bonus ai \"Gettoni evento Tai Sui\" ottenuti come ricompensa degli incarichi negli Stadi dell'evento Tai Sui (anche con la Ricostituzione). I bonus sono i seguenti:\n· Risvegliatore \"Tai Sui\": Illuminare 0/1/2/3 o superiore, bonus del 20%/30%/40%/50%\n· Ruota del destino SSR \"Arma esclusiva di Tai Sui\": Ascensione 0/1/2/3 o superiore, bonus del 20%/30%/40%/50%\n· Ruota del destino SR \"Ruota del destino SR Tai Sui\": Ascensione 0/1/2/3 o superiore, bonus del 20%/30%/40%/50%\n2. I \"Bonus evento\" forniti da Risvegliatori diversi si sommano.\n3. In particolare, il bonus evento non influisce sulle ricompense per il primo completamento delle sfide a Difficoltà Follia.\n\n<Title: Sacca del venditore ambulante>\n1. Il \"Negozio di Scambio evento Tai Sui\" sarà aperto solo dal 25 gennaio alle 9:00 al 1° marzo alle 9:00 (GMT+8).\n2. Dopo il 1° marzo alle 9:00 (GMT+8), i \"Gettoni evento Tai Sui\" non scambiati verranno recuperati al tasso di 40 \"Rose dorate\" per gettone. Custodi, controllate la posta."
  },
  Activity_152813_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_152953_ActivityName = {
    Text = "Anatomista dell'Anima"
  },
  Activity_152953_ActivityTips = {
    Text = "<Title:Regole dell'evento>\n1. Dopo aver completato le missioni d'Archivio designate, il Custode può ritirare le ricompense in \"Anatomista dell'Anima\".\n2. \"Anatomista dell'Anima\" terminerà il 16 novembre alle ore 9:00.\n3. Dopo aver sbloccato gli \"Archivi Premium\", completando le missioni si possono ricevere ricompense extra.\n4. Attenzione: gli \"Archivi Premium\" sbloccati durante questo evento sono validi solo per questo evento. I Custodi sono invitati a spendere con giudizio."
  },
  Activity_152953_BannerText = {
    Text = "Archivi Speciali a Tempo Limitato!"
  },
  Activity_153012_ActivityName = {
    Text = "Lato Oscuro della Tela: Replica"
  },
  Activity_153012_ActivityPlot = {
    Text = "Un cataclisma di colori, una frenesia di forme.\nUna tela quasi familiare, macchiata di pennellate di sangue,\ndove sotto la spatola le anime tremano e sussurrano dal lato oscuro della tela.\nL'arte più reale e perfetta giace celata dietro il velo della follia,\npoiché solo squarciando quella caotica facciata si può intravedere il volto crudo e interiore del mondo."
  },
  Activity_153012_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente, solo \"Lo Studio di Pickman\" è disponibile."
  },
  Activity_153012_ActivityTips = {
    Text = "<Title:Panoramica dell’evento>\n1. Durante l’evento, i Custodi possono raccogliere le valute «Colore della Verità», «Colore dei Sogni» e «Colore della Follia» tramite le modalità a tempo limitato «Schizzo Bizzarro» e «Ricompense obiettivo». Queste valute possono essere usate per acquistare oggetti nello «Studio di Pickman», tra cui la Ruota del destino SR esclusiva dell’evento «Pennello Assetato», il Nucleo Luminoso, il Nucleo puro e altro ancora.\n2. Durante l’evento, «L’errante: Tela macabra» sarà disponibile gratuitamente per un periodo limitato. Completando gli obiettivi dell’evento si otterrà anche l’avatar esclusivo dell’evento «Con la Chiave d’Argento: Pickman»!\n\n<Title:Durata dell’evento>\n1. Dal 2 novembre alle 9:00 al 30 novembre alle 9:00 (GMT+8), tutte le modalità dell’evento saranno disponibili.\n2. Dal 30 novembre alle 9:00 al 7 dicembre alle 9:00 (GMT+8), saranno disponibili solo lo «Studio di Pickman» e le Ricompense obiettivo.\n\n<Title:Schizzo Bizzarro>\n1. «Schizzo Bizzarro» è composto da 7 livelli, con 1 livello sbloccato automaticamente ogni giorno.\n2. Ogni sfida consuma 120 Menofina e, se completata con successo, assegna valute dell’evento.\n3. Dopo aver superato un livello, si sblocca la funzione «Ricostituzione» per quel livello. Nota: usando la funzione «Ricostituzione» non si ottiene Affinità.\n4. Puoi avvalerti dell’assistenza degli Alumni per superare i livelli più facilmente.\n\n<Title:Studio di Pickman>\n1. Lo «Studio di Pickman» comprende tre negozi, disponibili nei seguenti orari:\n «Studio della Verità»: apre il 2 novembre alle 9:00.\n «Studio dei Sogni»: apre il 3 novembre alle 9:00.\n «Studio della Follia»: apre il 4 novembre alle 9:00.\n2. Ogni scambio consuma 750 «Colore della Verità»/«Colore dei Sogni»/«Colore della Follia» e assegna casualmente cinque ricompense oggetto dello studio.\n3. Le ricompense oggetto di ogni studio sono divise in «Oggetti Speciali» e «Oggetti normali». Durante i ripristini, la quantità rimanente delle ricompense oggetto speciali può essere riportata al limite massimo. Le regole specifiche sono le seguenti:\n(1) Per i primi due ripristini: quando non restano oggetti speciali, i Custodi possono scegliere di ripristinare, riportando al limite massimo le quantità rimanenti sia degli «Oggetti Speciali» sia degli «Oggetti normali»; possono anche scegliere di continuare a effettuare scambi. Quando non restano oggetti normali, è necessario effettuare un ripristino per continuare gli scambi.\n(2) Dal terzo ripristino in poi: è possibile ripristinare solo quando non restano oggetti normali. Il ripristino riporterà al limite massimo la quantità rimanente degli oggetti normali. Gli oggetti speciali non verranno più ripristinati.\n\n<Title:Bonus dell’evento>\n1. I Custodi in possesso di determinati Risvegliatori o Ruote del destino (non è necessario schierarli) possono ricevere bonus aggiuntivi alle ricompense di «Colore della Verità», «Colore dei Sogni» e «Colore della Follia» nelle ricompense missione di «Schizzo Bizzarro». I bonus specifici sono i seguenti:\n Risvegliatore «Pickman»: Illuminazione 0/1/2/3 o superiore, bonus 20%/30%/40%/50%.\n Ruota del destino SSR «Realismo Paradossale»: Ascensione 0/1/2/3 o superiore, bonus 20%/30%/40%/50%.\n Ruota del destino SR «Pennello Assetato»: Ascensione 0/1/2/3 o superiore, bonus 20%/30%/40%/50%.\n2. I «Bonus dell’evento» forniti da Risvegliatori o Ruote del destino diversi si sommano.\n3. Si noti che le ricompense per la prima sfida a Difficoltà Follia non sono influenzate dai «Bonus dell’evento».\n\n<Title:L’errante>\n1. Durante l’evento, «L’errante: Tela macabra» può essere sbloccato gratuitamente.\n2. Al termine dell’evento, i progressi dell’Operazione «L’errante: Tela macabra» verranno conservati. Completando gli Eventi d’Indagine non portati a termine durante l’evento si otterranno comunque le stesse ricompense d’indagine previste durante l’evento. Se «L’errante: Tela macabra» non è stato sbloccato durante l’evento, sarà possibile sbloccarlo anche dopo consumando «Punto di partenza della realtà» *3.\n3. A prescindere dal fatto che sia durante l’evento o meno, dopo aver completato «L’errante: Tela macabra» potrai ottenere «Posse: Tonalità del Vuoto»."
  },
  Activity_153012_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_153013_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_153830_ActivityName = {
    Text = "Statistica principale scelta casualmente tra Tasso Crit., Danno Crit., Livello di Ricarica della Chiave d'Argento o Livello Ricarica Aliemus."
  },
  Activity_153830_ActivityTips = {
    Text = "<Title:Regole Evento>\nDurante l'evento \"Genesi: Sovrano\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono Genesi: Sovrano per sperimentare i livelli designati un numero illimitato di volte.\nQuando si sperimentano i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense Evento>\nDopo aver completato la sfida del livello per la prima volta, puoi riscuotere le ricompense dimostrative nell'interfaccia dell'evento."
  },
  Activity_153831_ActivityName = {
    Text = "Statistica principale scelta casualmente tra Tasso Crit., Danno Crit., Livello di Ricarica della Chiave d'Argento o Livello Ricarica Aliemus."
  },
  Activity_153831_ActivityPlot = {
    Text = "Statistica principale scelta casualmente tra Tasso Crit., Danno Crit., Livello di Ricarica della Chiave d'Argento o Livello Ricarica Aliemus."
  },
  Activity_153831_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente è disponibile solo \"Testo Temporaneo\"."
  },
  Activity_153831_ActivityTips = {
    Text = [[
<Title:Riepilogo Evento>
Testo Temporaneo]]
  },
  Activity_153831_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_153832_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_153832_ActivityPlot = {
    Text = "Dopo l’acquisto, \"Tulu: Re Divino\" può attivare\n<BlueQuality:Impulso della Psiche +4>, sbloccando la Sovra-Esaltazione"
  },
  Activity_153833_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_153833_ActivityPlot = {
    Text = "Dopo l’acquisto, \"Tulu: Re Divino\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_153980_ActivityName = {
    Text = "Replica del Pacchetto"
  },
  Activity_15788_ActivityName = {
    Text = "Estetica dell'Alchimia"
  },
  Activity_15788_ActivityTips = {
    Text = "Regole dell'evento:\n1. Durante l'evento \"Estetica dell'Alchimia\", dopo che il Custode completa \"Caccia alla Rosa dorata\", alcune ricompense in materiali verranno raddoppiate, fino a 3 volte al giorno.\n2. Le possibilità di ricompensa doppia non utilizzate durante la giornata verranno azzerate alle 9:00 (GMT+8) del giorno successivo, quindi ricorda di utilizzarle in tempo~"
  },
  Activity_15791_ActivityName = {
    Text = "Detonazione di Gnosi"
  },
  Activity_15791_ActivityTips = {
    Text = "Regole dell'evento:\n1. Durante l'evento \"Detonazione di Gnosi\", dopo che il Custode completa \"Tempra Pozioni\", alcune ricompense in materiali verranno raddoppiate, fino a 3 volte al giorno.\n2. Le possibilità di ricompensa doppia non utilizzate durante la giornata verranno azzerate alle 9:00 (GMT+8) del giorno successivo, quindi ricorda di utilizzarle in tempo~"
  },
  Activity_15793_ActivityName = {
    Text = "Fantasma della Città Piovosa"
  },
  Activity_15793_ActivityPlot = {
    Text = "Ogni notte di pioggia è accompagnata da delusione e solitudine.\nAlcuni perdono l'amore, altri la dignità.\nE altri ancora perdono la testa."
  },
  Activity_15793_ActivityTips = {
    Text = "<Title:Condizioni di partecipazione>\nCompleta l'\"Operazione\" 2-9 (Normale) per partecipare.\n<Title:Evento d'indagine>\nDurante il periodo dell'evento, ogni giorno verrà lanciato un nuovo evento d'indagine in \"Ombre della città della pioggia\". I Custodi possono sbloccare e indagare senza consumare inventario. Dopo aver completato l'evento d'indagine, si potranno ottenere ricompense come Nucleo puro, Distintivo d'investigazione ed Esperienza del Custode.\nAl termine dell'evento, i progressi dell'indagine di \"Ombre della città della pioggia\" verranno conservati. I Custodi possono consumare D-gemme nelle Operazioni speciali per sbloccare le indagini non completate. Completare gli eventi d'indagine non conclusi durante il periodo dell'evento garantirà ricompense coerenti con quelle dell'evento.<Title:Ricompense a tempo limitato>\nDurante l'evento saranno disponibili ricompense a tempo limitato. I Custodi possono ottenere Nucleo puro, Pietra filosofale e Argento dopo aver completato \"Ombre della città della pioggia\" (modalità Normale) e gli eventi d'indagine di \"Ombre della città della pioggia\"! Le ricompense a tempo limitato sono disponibili solo durante il periodo dell'evento e non possono essere completate o riscattate dopo la fine dell'evento."
  },
  Activity_15793_UnlockConditionExplanation = {
    Text = "Si sblocca dopo aver completato la Storia Principale 2-9: Normale"
  },
  Activity_15797_ActivityName = {
    Text = "Sovrano Dormiente"
  },
  Activity_15797_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Sovrano Dormiente\", i Custodi possono utilizzare formazioni preimpostate dal sistema che includono Tulu per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è consentito apportare modifiche ai Risvegliatori nella formazione squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_15805_ActivityName = {
    Text = "Archivi di Big Smoke"
  },
  Activity_15805_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Completa le missioni per ottenere ricompense negli Archivi di Big Smoke
2. Gli Archivi di Big Smoke restano accessibili permanentemente
3. Sblocca gli Archivi Premium per ottenere ricompense extra al completamento delle missioni
Nota: gli Archivi Premium attivati hanno effetto solo in questo evento degli Archivi.]]
  },
  Activity_15809_ActivityName = {
    Text = "Seme Stellare (Scaduto)"
  },
  Activity_15809_ActivityTips = {
    Text = "Regole dell'evento:\nDopo che il Custode avrà completato le missioni designate, le ricompense potranno essere riscattate in \"Germoglio Stellare\"."
  },
  Activity_15818_ActivityName = {
    Text = "Scultrice (Scaduto)"
  },
  Activity_15818_ActivityTips = {
    Text = "Regole dell'evento:\nDopo che il Custode avrà completato le missioni designate, le ricompense potranno essere riscattate ne \"La Scultrice\"."
  },
  Activity_15821_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_15821_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_15825_ActivityName = {
    Text = "Poema Senza Nome (Scaduto)"
  },
  Activity_15825_ActivityTips = {
    Text = "Regole dell'evento:\nDopo che il Custode avrà completato le missioni designate, le ricompense potranno essere riscattate in \"Poema Senza Nome\"."
  },
  Activity_15828_ActivityName = {
    Text = "Cerimonia d'ingresso"
  },
  Activity_15828_ActivityTips = {
    Text = "\nRegole dell'evento:\n1. I Custodi possono raccogliere ricompense nella \"Cerimonia d'ingresso\" quando il loro Livello Custode raggiunge 5/15/25/35/45/55.\n2. L'Esperienza del Custode può essere ottenuta completando le fasi della storia principale e degli interludi."
  },
  Activity_20344_ActivityName = {
    Text = "Incontro Senza Luce"
  },
  Activity_20344_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Completa le missioni per ottenere ricompense in Incontro Senza Luce
2. Incontro Senza Luce resta accessibile in modo permanente]]
  },
  Activity_20683_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_20683_ActivityTips = {
    Text = "Regole dell'evento:\n1. Durante l'evento \"Prestazione Edificante\", dopo che il Custode completa \"Residuo Cosmico\", alcune ricompense in materiali verranno raddoppiate, fino a 3 volte al giorno.\n2. Le possibilità di ricompensa doppia non utilizzate durante la giornata verranno azzerate alle 9:00 (GMT+8) del giorno successivo, quindi ricorda di utilizzarle in tempo~"
  },
  Activity_20684_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_20684_ActivityTips = {
    Text = "Regole dell'evento:\n1. Durante l'evento \"Addestramento Intensivo\", dopo che il Custode avrà completato la \"Gola di Schwarzschild\", alcune ricompense in materiali verranno raddoppiate, fino a 3 volte al giorno.\n2. Le possibilità di ricompensa doppia non utilizzate durante la giornata verranno azzerate alle 9:00 (GMT+8) del giorno successivo, quindi ricordati di usarle in tempo~"
  },
  Activity_20685_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_20685_ActivityTips = {
    Text = "Regole dell'evento:\n1. Durante l'evento \"Prestazione Edificante\", dopo che il Custode completa \"Residuo Sanguinario\", alcune ricompense in materiali verranno raddoppiate, fino a 3 volte al giorno.\n2. Le possibilità di ricompensa doppia non utilizzate durante la giornata verranno azzerate alle 9:00 (GMT+8) del giorno successivo, quindi ricorda di utilizzarle in tempo~"
  },
  Activity_20686_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_20686_ActivityTips = {
    Text = "Regole dell'evento:\n1. Durante l'evento \"Addestramento Intensivo\", dopo che il Custode completa \"Rovine di Pohnpei\", alcune ricompense in materiali verranno raddoppiate, fino a 3 volte al giorno.\n2. Le possibilità di ricompensa doppia non utilizzate durante la giornata verranno azzerate alle 9:00 (GMT+8) del giorno successivo, quindi ricorda di utilizzarle in tempo~"
  },
  Activity_20687_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_20687_ActivityTips = {
    Text = "Regole dell'evento:\n1. Durante l'evento \"Addestramento Intensivo\", dopo che il Custode completa \"Nucleo del Caos\", alcune ricompense in materiali verranno raddoppiate, fino a 3 volte al giorno.\n2. Le possibilità di ricompensa doppia non utilizzate durante la giornata verranno azzerate alle 9:00 (GMT+8) del giorno successivo, quindi ricorda di utilizzarle in tempo~"
  },
  Activity_20688_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_20688_ActivityTips = {
    Text = "Regole dell'evento:\n1. Durante l'evento \"Addestramento Intensivo\", dopo che il Custode completa \"Tana del Verme\", alcune ricompense in materiali verranno raddoppiate, fino a 3 volte al giorno.\n2. Le possibilità di ricompensa doppia non utilizzate durante la giornata verranno azzerate alle 9:00 (GMT+8) del giorno successivo, quindi ricorda di utilizzarle in tempo~"
  },
  Activity_20689_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_20689_ActivityTips = {
    Text = "Regole dell'evento:\n1. Durante l'evento \"Prestazione Edificante\", dopo che il Custode completa \"Residuo Abissale\", alcune ricompense in materiali verranno raddoppiate, fino a 3 volte al giorno.\n2. Le possibilità di ricompensa doppia non utilizzate durante la giornata verranno azzerate alle 9:00 (GMT+8) del giorno successivo, quindi ricorda di utilizzarle in tempo~"
  },
  Activity_20690_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_20690_ActivityTips = {
    Text = "Regole dell'evento:\n1. Durante l'evento \"Prestazione Edificante\", dopo che il Custode completa \"Residuo Caotico\", alcune ricompense in materiali verranno raddoppiate, fino a 3 volte al giorno.\n2. Le possibilità di ricompensa doppia non utilizzate durante la giornata verranno azzerate alle 9:00 (GMT+8) del giorno successivo, quindi ricorda di utilizzarle in tempo~"
  },
  Activity_20691_ActivityName = {
    Text = "Cacciatrice di Teschi"
  },
  Activity_20691_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Cacciatrice di Teschi\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono Daffodil per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_21502_ActivityName = {
    Text = "Apostolo del mare"
  },
  Activity_21502_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Apostolo del mare\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono Miryam per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscattare le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_21781_ActivityName = {
    Text = "Scelta d'aiuto"
  },
  Activity_21781_ActivityPlot = {
    Text = "Completa le missioni, ottieni 1 Risvegliatore SSR \"Studio del Reame\" o una RdD \"Aspetto della Rotazione\"!"
  },
  Activity_21781_ActivityTips = {
    Text = "Regole dell'evento:\n1. Accumulando 50 Risvegli, effettuando l'accesso per 3 giorni e per 7 giorni si otterranno ricompense \"Protoparadiso\". Il \"Protoparadiso\" può essere utilizzato in \"Rifornimenti: Consumabili\". All'uso, è possibile selezionare 1 Risvegliatore specifico dallo \"Studio del Reame\" da Risvegliare.\n2. Accumulando 300 Risvegli, 1000 Risvegli e effettuando l'accesso per 30 giorni si otterranno ricompense \"Libro della Rotazione\". Il \"Libro della Rotazione\" può essere utilizzato in \"Rifornimenti: Consumabili\". All'uso, è possibile selezionare 1 Ruota del destino specifica dalle \"Ruote della Rotazione\" da ottenere."
  },
  Activity_22367_ActivityName = {
    Text = "Detonazione di Gnosi"
  },
  Activity_22367_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Detonazione della Gnosi", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Tempra delle pozioni", senza limite giornaliero.]]
  },
  Activity_23671_ActivityName = {
    Text = "Duello in Immersione Profonda"
  },
  Activity_23671_ActivityPlot = {
    Text = "Durante l'evento, l'Esperienza del Custode ottenuta dal Custode tramite \"Immersione Fantasmatica\" e \"Traphase\" verrà raddoppiata, con un limite giornaliero aumentato a 480 punti."
  },
  Activity_23671_ActivityTips = {
    Text = "\nRegole dell'evento:\n1. Durante l'evento \"Immersione Fantasmatica e Traphase\", il Custode riceverà il doppio dell'Esperienza del Custode da \"Immersione Fantasmatica\" e \"Traphase\", con un limite giornaliero aumentato a 480 punti. Se anche la materia principale è sbloccata, l'Esperienza del Custode ottenuta tramite questo percorso verrà nuovamente raddoppiata, con un limite giornaliero che rimane a 480 punti.\n2. L'Esperienza del Custode doppia non utilizzata durante la giornata verrà azzerata alle 9:00 (GMT+8) del giorno successivo, quindi ricordati di usarla in tempo, Custode~"
  },
  Activity_23693_ActivityName = {
    Text = "Discendente Pallido"
  },
  Activity_23693_ActivityPlot = {
    Text = "La leggenda narra che sotto Londinium esista un unico Portale.\nConduce al dominio della Signora Cinerea…"
  },
  Activity_23693_ActivityTips = {
    Text = "<Title:Condizioni di partecipazione>\nLa partecipazione è disponibile dopo aver completato la modalità normale de L'errante \"Il desiderio del cavaliere\".\n<Title:Eventi d'indagine>\nDurante il periodo dell'evento, ogni giorno verrà lanciato un nuovo evento d'indagine in \"Discendente Pallido\". I Custodi possono sbloccare e condurre indagini senza consumare inventario, e completare gli eventi d'indagine garantirà ricompense come Nucleo puro, Distintivo d'investigazione ed Esperienza del Custode.\nAl termine dell'evento, i progressi dell'indagine in \"Discendente Pallido\" verranno conservati. I Custodi possono sbloccare le indagini bloccate ne L'errante consumando D-gemme, e completare gli eventi d'indagine non conclusi durante il periodo dell'evento garantirà ricompense coerenti con quelle disponibili durante l'evento.<Title:Ricompense a tempo limitato>\nDurante il periodo dell'evento saranno disponibili ricompense a tempo limitato. I Custodi possono ricevere le ricompense Lucchetto oscuro e Argento dopo aver completato la modalità normale di \"Discendente Pallido\" e i relativi eventi d'indagine! Le ricompense a tempo limitato sono disponibili solo durante l'evento e non possono essere completate o riscattate dopo la sua conclusione."
  },
  Activity_23693_UnlockConditionExplanation = {
    Text = "Azzera L'errante \"Il Desiderio di un Cavaliere\" per sbloccare"
  },
  Activity_23723_ActivityName = {
    Text = "La tempesta si avvicina"
  },
  Activity_23723_ActivityTips = {
    Text = "Regole dell'evento:\n1. Durante l'evento, il Capitolo 5 dell'Operazione è temporaneamente chiuso. La Posse \"Ossessione Eterna\" può essere ottenuta temporaneamente completando il Capitolo 4 dell'Operazione.\n2. Al termine dell'evento, il Capitolo 5 dell'Operazione verrà riaperto e la Posse \"Ossessione Eterna\" richiederà nuovamente il completamento del Capitolo 5 dell'Operazione.\n3. Inoltre, tutte le Ricompense Obiettivi del Capitolo 5, gli Obiettivi di Fase, le ricompense di esplorazione e le Ricompense di Completamento ottenute in precedenza verranno mantenute. Alla riapertura (attualmente prevista per il 27 dicembre), i progressi completati verranno trasferiti il più possibile, quindi non sarà necessario ripeterli."
  },
  Activity_23870_ActivityName = {
    Text = "Deduzione Traphase"
  },
  Activity_23870_ActivityTips = {
    Text = "Regole dell'evento:\n1. Durante l'evento, completa le missioni dell'evento per ricevere ricompense.\n2. Al termine dell'evento, le ricompense non reclamate non potranno più essere ottenute. Custodi, ricordatevi di reclamarle in tempo~"
  },
  Activity_23936_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_23936_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione edificante", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Residuo abissale", senza limite giornaliero.]]
  },
  Activity_23937_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_23937_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento Intensivo", i Custodi riceveranno un 50% extra di ricompense in materiali (escluse Esperienza del Custode e Rosa dorata) durante le indagini o le Ricostituzioni in "Ammasso del Caos", senza limite giornaliero.]]
  },
  Activity_23938_ActivityName = {
    Text = "Duello in Immersione Profonda"
  },
  Activity_23938_ActivityPlot = {
    Text = "Durante l'evento, l'Esperienza del Custode ottenuta dal Custode tramite \"Immersione Fantasmatica\" e \"Traphase\" verrà raddoppiata, con un limite giornaliero aumentato a 480 punti."
  },
  Activity_23938_ActivityTips = {
    Text = "\nRegole dell'evento:\n1. Durante l'evento \"Immersione Fantasmatica e Traphase\", il Custode riceverà il doppio dell'Esperienza del Custode da \"Immersione Fantasmatica\" e \"Traphase\", con un limite giornaliero aumentato a 480 punti. Se anche la materia principale è sbloccata, l'Esperienza del Custode ottenuta tramite questo percorso verrà nuovamente raddoppiata, con un limite giornaliero che rimane a 480 punti.\n2. L'Esperienza del Custode doppia non utilizzata durante la giornata verrà azzerata alle 9:00 (GMT+8) del giorno successivo, quindi ricordati di usarla in tempo, Custode~"
  },
  Activity_23939_ActivityName = {
    Text = "Duello in Immersione Profonda"
  },
  Activity_23939_ActivityPlot = {
    Text = "Durante l'evento, l'Esperienza del Custode ottenuta dal Custode tramite \"Immersione Fantasmatica\" e \"Traphase\" verrà raddoppiata, con un limite giornaliero aumentato a 480 punti."
  },
  Activity_23939_ActivityTips = {
    Text = "\nRegole dell'evento:\n1. Durante l'evento \"Immersione Fantasmatica e Traphase\", il Custode riceverà il doppio dell'Esperienza del Custode da \"Immersione Fantasmatica\" e \"Traphase\", con un limite giornaliero aumentato a 480 punti. Se anche la materia principale è sbloccata, l'Esperienza del Custode ottenuta tramite questo percorso verrà nuovamente raddoppiata, con un limite giornaliero che rimane a 480 punti.\n2. L'Esperienza del Custode doppia non utilizzata durante la giornata verrà azzerata alle 9:00 (GMT+8) del giorno successivo, quindi ricordati di usarla in tempo, Custode~"
  },
  Activity_23940_ActivityName = {
    Text = "Detonazione di Gnosi"
  },
  Activity_23940_ActivityTips = {
    Text = "Regole dell'evento:\n1. Durante l'evento \"Detonazione di Gnosi\", dopo che il Custode completa \"Tempra Pozioni\", alcune ricompense in materiali verranno raddoppiate, fino a 3 volte al giorno.\n2. Le possibilità di ricompensa doppia non utilizzate durante la giornata verranno azzerate alle 9:00 (GMT+8) del giorno successivo, quindi ricorda di utilizzarle in tempo~"
  },
  Activity_23941_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_23941_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento Intensivo", i Custodi riceveranno un 50% extra di ricompense in materiali (escluse Esperienza del Custode e Rosa dorata) durante le indagini o le Ricostituzioni in "Gola di Schwarzschild", senza limite giornaliero.]]
  },
  Activity_23942_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_23942_ActivityTips = {
    Text = "Regole dell'evento:\n1. Durante l'evento \"Addestramento Intensivo\", dopo che il Custode completa \"Tana del Verme\", alcune ricompense in materiali verranno raddoppiate, fino a 3 volte al giorno.\n2. Le possibilità di ricompensa doppia non utilizzate durante la giornata verranno azzerate alle 9:00 (GMT+8) del giorno successivo, quindi ricorda di utilizzarle in tempo~"
  },
  Activity_23943_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_23943_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione edificante", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Residuo cosmico", senza limite giornaliero.]]
  },
  Activity_23944_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_23944_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione edificante", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Residuo sanguinario", senza limite giornaliero.]]
  },
  Activity_23945_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_23945_ActivityTips = {
    Text = "Regole dell'evento:\n1. Durante l'evento \"Prestazione Edificante\", dopo che il Custode completa \"Residuo Caotico\", alcune ricompense in materiali verranno raddoppiate, fino a 3 volte al giorno.\n2. Le possibilità di ricompensa doppia non utilizzate durante la giornata verranno azzerate alle 9:00 (GMT+8) del giorno successivo, quindi ricorda di utilizzarle in tempo~"
  },
  Activity_23946_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_23946_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione edificante", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Residuo cosmico", senza limite giornaliero.]]
  },
  Activity_23947_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_23947_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento intensivo", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Rovine di Pohnpei", senza limite giornaliero.]]
  },
  Activity_23948_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_23948_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento intensivo", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Ammasso del Caos", senza limite giornaliero.]]
  },
  Activity_23949_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_23949_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione edificante", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Residuo caotico", senza limite giornaliero.]]
  },
  Activity_23950_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_23950_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione edificante", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Residuo abissale", senza limite giornaliero.]]
  },
  Activity_23951_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_23951_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento intensivo", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Ammasso del Caos", senza limite giornaliero.]]
  },
  Activity_23953_ActivityName = {
    Text = "Duello in Immersione Profonda"
  },
  Activity_23953_ActivityPlot = {
    Text = "Durante l'evento, l'Esperienza del Custode ottenuta dal Custode tramite \"Immersione Fantasmatica\" e \"Traphase\" verrà raddoppiata, con un limite giornaliero aumentato a 480 punti."
  },
  Activity_23953_ActivityTips = {
    Text = "\nRegole dell'evento:\n1. Durante l'evento \"Immersione Fantasmatica e Traphase\", il Custode riceverà il doppio dell'Esperienza del Custode da \"Immersione Fantasmatica\" e \"Traphase\", con un limite giornaliero aumentato a 480 punti. Se anche la materia principale è sbloccata, l'Esperienza del Custode ottenuta tramite questo percorso verrà nuovamente raddoppiata, con un limite giornaliero che rimane a 480 punti.\n2. L'Esperienza del Custode doppia non utilizzata durante la giornata verrà azzerata alle 9:00 (GMT+8) del giorno successivo, quindi ricordati di usarla in tempo, Custode~"
  },
  Activity_23954_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_23954_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento intensivo", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Ammasso del Caos", senza limite giornaliero.]]
  },
  Activity_23955_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_23955_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione Edificante", i Custodi riceveranno un 50% extra di ricompense in materiali (escluse Esperienza del Custode e Rosa dorata) durante le indagini o le Ricostituzioni in "Residuo Abissale", senza limite giornaliero.]]
  },
  Activity_23956_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_23956_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento intensivo", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Rovine di Pohnpei", senza limite giornaliero.]]
  },
  Activity_23957_ActivityName = {
    Text = "Detonazione di Gnosi"
  },
  Activity_23957_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Detonazione della Gnosi", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Tempra delle pozioni", senza limite giornaliero.]]
  },
  Activity_23958_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_23958_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione edificante", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Residuo sanguinario", senza limite giornaliero.]]
  },
  Activity_23959_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_23959_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento intensivo", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Gola di Schwarzschild", senza limite giornaliero.]]
  },
  Activity_23960_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_23960_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento intensivo", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Rovine di Pohnpei", senza limite giornaliero.]]
  },
  Activity_23961_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_23961_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento intensivo", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Ammasso del Caos", senza limite giornaliero.]]
  },
  Activity_23962_ActivityName = {
    Text = "Detonazione di Gnosi"
  },
  Activity_23962_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Detonazione della Gnosi", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Tempra delle pozioni", senza limite giornaliero.]]
  },
  Activity_23963_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_23963_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione edificante", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Residuo abissale", senza limite giornaliero.]]
  },
  Activity_23964_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_23964_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione edificante", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Residuo cosmico", senza limite giornaliero.]]
  },
  Activity_23965_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_23965_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento intensivo", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Ammasso del Caos", senza limite giornaliero.]]
  },
  Activity_23966_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_23966_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione edificante", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Residuo cosmico", senza limite giornaliero.]]
  },
  Activity_23967_ActivityName = {
    Text = "Duello in Immersione Profonda"
  },
  Activity_23967_ActivityPlot = {
    Text = "Durante l'evento, l'Esperienza del Custode ottenuta dal Custode tramite \"Immersione Fantasmatica\" e \"Traphase\" verrà raddoppiata, con un limite giornaliero aumentato a 480 punti."
  },
  Activity_23967_ActivityTips = {
    Text = "\nRegole dell'evento:\n1. Durante l'evento \"Immersione Fantasmatica e Traphase\", il Custode riceverà il doppio dell'Esperienza del Custode da \"Immersione Fantasmatica\" e \"Traphase\", con un limite giornaliero aumentato a 480 punti. Se anche la materia principale è sbloccata, l'Esperienza del Custode ottenuta tramite questo percorso verrà nuovamente raddoppiata, con un limite giornaliero che rimane a 480 punti.\n2. L'Esperienza del Custode doppia non utilizzata durante la giornata verrà azzerata alle 9:00 (GMT+8) del giorno successivo, quindi ricordati di usarla in tempo, Custode~"
  },
  Activity_23968_ActivityName = {
    Text = "Detonazione di Gnosi"
  },
  Activity_23968_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Detonazione della Gnosi", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Tempra delle pozioni", senza limite giornaliero.]]
  },
  Activity_23969_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_23969_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento intensivo", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Gola di Schwarzschild", senza limite giornaliero.]]
  },
  Activity_23970_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_23970_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione edificante", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Residuo abissale", senza limite giornaliero.]]
  },
  Activity_23971_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_23971_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione edificante", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Residuo cosmico", senza limite giornaliero.]]
  },
  Activity_23972_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_23972_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento intensivo", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Tana del verme", senza limite giornaliero.]]
  },
  Activity_23973_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_23973_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione Edificante", i Custodi riceveranno un 50% extra di ricompense in materiali (escluse Esperienza del Custode e Rosa dorata) durante le indagini o le Ricostituzioni in "Residuo Caotico", senza limite giornaliero.]]
  },
  Activity_23974_ActivityName = {
    Text = "Detonazione di Gnosi"
  },
  Activity_23974_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Detonazione della Gnosi", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Tempra delle pozioni", senza limite giornaliero.]]
  },
  Activity_23975_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_23975_ActivityTips = {
    Text = "Regole dell'evento:\n1. Durante l'evento \"Prestazione Edificante\", dopo che il Custode completa \"Residuo Sanguinario\", alcune ricompense in materiali verranno raddoppiate, fino a 3 volte al giorno.\n2. Le possibilità di ricompensa doppia non utilizzate durante la giornata verranno azzerate alle 9:00 (GMT+8) del giorno successivo, quindi ricorda di utilizzarle in tempo~"
  },
  Activity_23976_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_23976_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione edificante", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Residuo abissale", senza limite giornaliero.]]
  },
  Activity_23977_ActivityName = {
    Text = "Estetica dell'Alchimia"
  },
  Activity_23977_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Estetica dell'Alchimia", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Caccia alla Rosa dorata", senza limite giornaliero.]]
  },
  Activity_23978_ActivityName = {
    Text = "Detonazione di Gnosi"
  },
  Activity_23978_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Detonazione della Gnosi", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Tempra delle pozioni", senza limite giornaliero.]]
  },
  Activity_23979_ActivityName = {
    Text = "Estetica dell'Alchimia"
  },
  Activity_23979_ActivityTips = {
    Text = "Regole dell'evento:\n1. Durante l'evento \"Estetica dell'Alchimia\", dopo che il Custode completa \"Caccia alla Rosa dorata\", alcune ricompense in materiali verranno raddoppiate, fino a 3 volte al giorno.\n2. Le possibilità di ricompensa doppia non utilizzate durante la giornata verranno azzerate alle 9:00 (GMT+8) del giorno successivo, quindi ricorda di utilizzarle in tempo~"
  },
  Activity_23980_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_23980_ActivityTips = {
    Text = "Regole dell'evento:\n1. Durante l'evento \"Addestramento Intensivo\", dopo che il Custode completa \"Nucleo del Caos\", alcune ricompense in materiali verranno raddoppiate, fino a 3 volte al giorno.\n2. Le possibilità di ricompensa doppia non utilizzate durante la giornata verranno azzerate alle 9:00 (GMT+8) del giorno successivo, quindi ricorda di utilizzarle in tempo~"
  },
  Activity_23981_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_23981_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione edificante", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Residuo cosmico", senza limite giornaliero.]]
  },
  Activity_23982_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_23982_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento intensivo", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Tana del verme", senza limite giornaliero.]]
  },
  Activity_23983_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_23983_ActivityTips = {
    Text = "Regole dell'evento:\n1. Durante l'evento \"Prestazione Edificante\", dopo che il Custode completa \"Residuo Cosmico\", alcune ricompense in materiali verranno raddoppiate, fino a 3 volte al giorno.\n2. Le possibilità di ricompensa doppia non utilizzate durante la giornata verranno azzerate alle 9:00 (GMT+8) del giorno successivo, quindi ricorda di utilizzarle in tempo~"
  },
  Activity_23984_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_23984_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento intensivo", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Tana del verme", senza limite giornaliero.]]
  },
  Activity_23985_ActivityName = {
    Text = "Detonazione di Gnosi"
  },
  Activity_23985_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Detonazione della Gnosi", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Tempra delle pozioni", senza limite giornaliero.]]
  },
  Activity_23986_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_23986_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione edificante", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Residuo caotico", senza limite giornaliero.]]
  },
  Activity_23987_ActivityName = {
    Text = "Detonazione di Gnosi"
  },
  Activity_23987_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Detonazione della Gnosi", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Tempra delle pozioni", senza limite giornaliero.]]
  },
  Activity_23988_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_23988_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione edificante", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Residuo caotico", senza limite giornaliero.]]
  },
  Activity_23989_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_23989_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento intensivo", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Tana del verme", senza limite giornaliero.]]
  },
  Activity_23990_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_23990_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento intensivo", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Gola di Schwarzschild", senza limite giornaliero.]]
  },
  Activity_23991_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_23991_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento intensivo", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Tana del verme", senza limite giornaliero.]]
  },
  Activity_23992_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_23992_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione edificante", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Residuo abissale", senza limite giornaliero.]]
  },
  Activity_23993_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_23993_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione edificante", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Residuo sanguinario", senza limite giornaliero.]]
  },
  Activity_23994_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_23994_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento intensivo", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Ammasso del Caos", senza limite giornaliero.]]
  },
  Activity_23995_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_23995_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento intensivo", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Gola di Schwarzschild", senza limite giornaliero.]]
  },
  Activity_23996_ActivityName = {
    Text = "Duello in Immersione Profonda"
  },
  Activity_23996_ActivityPlot = {
    Text = "Durante l'evento, l'Esperienza del Custode ottenuta dal Custode tramite \"Immersione Fantasmatica\" e \"Traphase\" verrà raddoppiata, con un limite giornaliero aumentato a 480 punti."
  },
  Activity_23996_ActivityTips = {
    Text = "\nRegole dell'evento:\n1. Durante l'evento \"Immersione Fantasmatica e Traphase\", il Custode riceverà il doppio dell'Esperienza del Custode da \"Immersione Fantasmatica\" e \"Traphase\", con un limite giornaliero aumentato a 480 punti. Se anche la materia principale è sbloccata, l'Esperienza del Custode ottenuta tramite questo percorso verrà nuovamente raddoppiata, con un limite giornaliero che rimane a 480 punti.\n2. L'Esperienza del Custode doppia non utilizzata durante la giornata verrà azzerata alle 9:00 (GMT+8) del giorno successivo, quindi ricordati di usarla in tempo, Custode~"
  },
  Activity_23997_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_23997_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento intensivo", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Rovine di Pohnpei", senza limite giornaliero.]]
  },
  Activity_23998_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_23998_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione Edificante", i Custodi riceveranno un 50% extra di ricompense in materiali (escluse Esperienza del Custode e Rosa dorata) durante le indagini o le Ricostituzioni in "Residuo Sanguinario", senza limite giornaliero.]]
  },
  Activity_23999_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_23999_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento intensivo", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Gola di Schwarzschild", senza limite giornaliero.]]
  },
  Activity_24000_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_24000_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione edificante", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Residuo abissale", senza limite giornaliero.]]
  },
  Activity_24001_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_24001_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento intensivo", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Ammasso del Caos", senza limite giornaliero.]]
  },
  Activity_24002_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_24002_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione edificante", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Residuo sanguinario", senza limite giornaliero.]]
  },
  Activity_24003_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_24003_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento intensivo", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Tana del verme", senza limite giornaliero.]]
  },
  Activity_24004_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_24004_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione edificante", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Residuo cosmico", senza limite giornaliero.]]
  },
  Activity_24005_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_24005_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento intensivo", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Gola di Schwarzschild", senza limite giornaliero.]]
  },
  Activity_24006_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_24006_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento intensivo", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Rovine di Pohnpei", senza limite giornaliero.]]
  },
  Activity_24007_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_24007_ActivityTips = {
    Text = "Regole dell'evento:\n1. Durante l'evento \"Addestramento Intensivo\", dopo che il Custode completa \"Rovine di Pohnpei\", alcune ricompense in materiali verranno raddoppiate, fino a 3 volte al giorno.\n2. Le possibilità di ricompensa doppia non utilizzate durante la giornata verranno azzerate alle 9:00 (GMT+8) del giorno successivo, quindi ricorda di utilizzarle in tempo~"
  },
  Activity_24009_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_24009_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione edificante", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Residuo sanguinario", senza limite giornaliero.]]
  },
  Activity_24010_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_24010_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione edificante", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Residuo caotico", senza limite giornaliero.]]
  },
  Activity_24011_ActivityName = {
    Text = "Detonazione di Gnosi"
  },
  Activity_24011_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Detonazione della Gnosi", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Tempra delle pozioni", senza limite giornaliero.]]
  },
  Activity_24012_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_24012_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione edificante", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Residuo sanguinario", senza limite giornaliero.]]
  },
  Activity_24013_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_24013_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento intensivo", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Gola di Schwarzschild", senza limite giornaliero.]]
  },
  Activity_24014_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_24014_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione edificante", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Residuo caotico", senza limite giornaliero.]]
  },
  Activity_24015_ActivityName = {
    Text = "Detonazione di Gnosi"
  },
  Activity_24015_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Detonazione della Gnosi", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Tempra delle pozioni", senza limite giornaliero.]]
  },
  Activity_24016_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_24016_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione edificante", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Residuo abissale", senza limite giornaliero.]]
  },
  Activity_24017_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_24017_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento intensivo", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Gola di Schwarzschild", senza limite giornaliero.]]
  },
  Activity_24018_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_24018_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione edificante", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Residuo caotico", senza limite giornaliero.]]
  },
  Activity_24019_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_24019_ActivityTips = {
    Text = "Regole dell'evento:\n1. Durante l'evento \"Prestazione Edificante\", dopo che il Custode completa \"Residuo Abissale\", alcune ricompense in materiali verranno raddoppiate, fino a 3 volte al giorno.\n2. Le possibilità di ricompensa doppia non utilizzate durante la giornata verranno azzerate alle 9:00 (GMT+8) del giorno successivo, quindi ricorda di utilizzarle in tempo~"
  },
  Activity_24020_ActivityName = {
    Text = "Detonazione di Gnosi"
  },
  Activity_24020_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Detonazione della Gnosi", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Tempra delle pozioni", senza limite giornaliero.]]
  },
  Activity_24021_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_24021_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento intensivo", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Rovine di Pohnpei", senza limite giornaliero.]]
  },
  Activity_24022_ActivityName = {
    Text = "Detonazione di Gnosi"
  },
  Activity_24022_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Detonazione della Gnosi", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Tempra delle pozioni", senza limite giornaliero.]]
  },
  Activity_24023_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_24023_ActivityTips = {
    Text = "Regole dell'evento:\n1. Durante l'evento \"Addestramento Intensivo\", dopo che il Custode avrà completato la \"Gola di Schwarzschild\", alcune ricompense in materiali verranno raddoppiate, fino a 3 volte al giorno.\n2. Le possibilità di ricompensa doppia non utilizzate durante la giornata verranno azzerate alle 9:00 (GMT+8) del giorno successivo, quindi ricordati di usarle in tempo~"
  },
  Activity_24025_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_24025_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento intensivo", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Rovine di Pohnpei", senza limite giornaliero.]]
  },
  Activity_24026_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_24026_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento Intensivo", i Custodi riceveranno un 50% extra di ricompense in materiali (escluse Esperienza del Custode e Rosa dorata) durante le indagini o le Ricostituzioni in "Tana del Verme", senza limite giornaliero.]]
  },
  Activity_24027_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_24027_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento intensivo", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Tana del verme", senza limite giornaliero.]]
  },
  Activity_24028_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_24028_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione edificante", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Residuo sanguinario", senza limite giornaliero.]]
  },
  Activity_24029_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_24029_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento intensivo", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Gola di Schwarzschild", senza limite giornaliero.]]
  },
  Activity_24030_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_24030_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione edificante", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Residuo caotico", senza limite giornaliero.]]
  },
  Activity_24031_ActivityName = {
    Text = "Detonazione di Gnosi"
  },
  Activity_24031_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Detonazione della Gnosi", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Tempra delle pozioni", senza limite giornaliero.]]
  },
  Activity_24032_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_24032_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione edificante", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Residuo abissale", senza limite giornaliero.]]
  },
  Activity_24033_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_24033_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione edificante", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Residuo sanguinario", senza limite giornaliero.]]
  },
  Activity_24034_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_24034_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento intensivo", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Rovine di Pohnpei", senza limite giornaliero.]]
  },
  Activity_24035_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_24035_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento intensivo", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Tana del verme", senza limite giornaliero.]]
  },
  Activity_24036_ActivityName = {
    Text = "Duello in Immersione Profonda"
  },
  Activity_24036_ActivityPlot = {
    Text = "Durante l'evento, l'Esperienza del Custode ottenuta dal Custode tramite \"Immersione Fantasmatica\" e \"Traphase\" verrà raddoppiata, con un limite giornaliero aumentato a 480 punti."
  },
  Activity_24036_ActivityTips = {
    Text = "\nRegole dell'evento:\n1. Durante l'evento \"Immersione Fantasmatica e Traphase\", il Custode riceverà il doppio dell'Esperienza del Custode da \"Immersione Fantasmatica\" e \"Traphase\", con un limite giornaliero aumentato a 480 punti. Se anche la materia principale è sbloccata, l'Esperienza del Custode ottenuta tramite questo percorso verrà nuovamente raddoppiata, con un limite giornaliero che rimane a 480 punti.\n2. L'Esperienza del Custode doppia non utilizzata durante la giornata verrà azzerata alle 9:00 (GMT+8) del giorno successivo, quindi ricordati di usarla in tempo, Custode~"
  },
  Activity_24037_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_24037_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione Edificante", i Custodi riceveranno un 50% extra di ricompense in materiali (escluse Esperienza del Custode e Rosa dorata) durante le indagini o le Ricostituzioni in "Residuo Cosmico", senza limite giornaliero.]]
  },
  Activity_24038_ActivityName = {
    Text = "Duello in Immersione Profonda"
  },
  Activity_24038_ActivityPlot = {
    Text = "Durante l'evento, l'Esperienza del Custode ottenuta dal Custode tramite \"Immersione Fantasmatica\" e \"Traphase\" verrà raddoppiata, con un limite giornaliero aumentato a 480 punti."
  },
  Activity_24038_ActivityTips = {
    Text = "\nRegole dell'evento:\n1. Durante l'evento \"Immersione Fantasmatica e Traphase\", il Custode riceverà il doppio dell'Esperienza del Custode da \"Immersione Fantasmatica\" e \"Traphase\", con un limite giornaliero aumentato a 480 punti. Se anche la materia principale è sbloccata, l'Esperienza del Custode ottenuta tramite questo percorso verrà nuovamente raddoppiata, con un limite giornaliero che rimane a 480 punti.\n2. L'Esperienza del Custode doppia non utilizzata durante la giornata verrà azzerata alle 9:00 (GMT+8) del giorno successivo, quindi ricordati di usarla in tempo, Custode~"
  },
  Activity_24039_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_24039_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento intensivo", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Tana del verme", senza limite giornaliero.]]
  },
  Activity_24040_ActivityName = {
    Text = "Detonazione di Gnosi"
  },
  Activity_24040_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Detonazione della Gnosi", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Tempra delle pozioni", senza limite giornaliero.]]
  },
  Activity_24041_ActivityName = {
    Text = "Detonazione di Gnosi"
  },
  Activity_24041_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Detonazione di Gnosi", i Custodi riceveranno un 50% extra di Elisir di gnosi come ricompensa durante le indagini o le Ricostituzioni in "Tempra delle Pozioni", senza limite giornaliero.]]
  },
  Activity_24042_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_24042_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione edificante", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Residuo cosmico", senza limite giornaliero.]]
  },
  Activity_24043_ActivityName = {
    Text = "Detonazione di Gnosi"
  },
  Activity_24043_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Detonazione della Gnosi", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Tempra delle pozioni", senza limite giornaliero.]]
  },
  Activity_24044_ActivityName = {
    Text = "Estetica dell'Alchimia"
  },
  Activity_24044_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Estetica dell'Alchimia", i Custodi riceveranno un 50% extra di Rosa dorata come ricompensa durante le indagini o le Ricostituzioni in "Caccia alla Rosa dorata", senza limite giornaliero.]]
  },
  Activity_24045_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_24045_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento intensivo", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Ammasso del Caos", senza limite giornaliero.]]
  },
  Activity_24046_ActivityName = {
    Text = "Detonazione di Gnosi"
  },
  Activity_24046_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Detonazione della Gnosi", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Tempra delle pozioni", senza limite giornaliero.]]
  },
  Activity_24047_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_24047_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento Intensivo", i Custodi riceveranno un 50% extra di ricompense in materiali (escluse Esperienza del Custode e Rosa dorata) durante le indagini o le Ricostituzioni in "Rovine di Pohnpei", senza limite giornaliero.]]
  },
  Activity_24049_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_24049_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione edificante", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Residuo sanguinario", senza limite giornaliero.]]
  },
  Activity_24050_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_24050_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento intensivo", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Rovine di Pohnpei", senza limite giornaliero.]]
  },
  Activity_24051_ActivityName = {
    Text = "Addestramento Intensivo"
  },
  Activity_24051_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Addestramento intensivo", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Ammasso del Caos", senza limite giornaliero.]]
  },
  Activity_24052_ActivityName = {
    Text = "Detonazione di Gnosi"
  },
  Activity_24052_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Detonazione della Gnosi", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Tempra delle pozioni", senza limite giornaliero.]]
  },
  Activity_24053_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_24053_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione edificante", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Residuo caotico", senza limite giornaliero.]]
  },
  Activity_24054_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_24054_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione edificante", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Residuo caotico", senza limite giornaliero.]]
  },
  Activity_24055_ActivityName = {
    Text = "Prestazione Edificante"
  },
  Activity_24055_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Esibizione edificante", i Custodi riceveranno una ricompensa extra del 50% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Residuo cosmico", senza limite giornaliero.]]
  },
  Activity_24194_ActivityName = {
    Text = "Dama in Rosso"
  },
  Activity_24194_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Dama in Rosso\", i Custodi possono utilizzare la squadra preimpostata dal sistema contenente Sorel per affrontare i livelli specificati un numero illimitato di volte.\nI Risvegliatori nella Formazione squadra non possono essere modificati durante i livelli dell'evento.\n<Title:Ricompense dell'evento>\nDopo aver completato la sfida di un livello per la prima volta, è possibile riscuotere una ricompensa demo nell'interfaccia dell'evento."
  },
  Activity_24195_ActivityName = {
    Text = "Fiore di Melma"
  },
  Activity_24195_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Fiore di Melma\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono Lily per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_24992_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_24992_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_25011_ActivityName = {Text = "A un passo"},
  Activity_25011_ActivityPlot = {
    Text = "Fai un passo avanti e attraversi un altro tempo e spazio."
  },
  Activity_25011_ActivityTips = {
    Text = "<Title:Condizioni di partecipazione>\nCompleta L'errante \"Il desiderio del cavaliere\" in modalità Normale per partecipare.\n<Title:Evento Operazione>\nDurante il periodo dell'evento, ogni giorno verrà lanciato un nuovo evento operazione da \"A un passo\". I Custodi possono sbloccare e investigare senza consumare inventario. Dopo aver completato l'evento operazione, si possono ottenere ricompense come Nucleo puro, Distintivo d'investigazione ed Esperienza del Custode.\nAl termine dell'evento, i progressi dell'operazione di \"A un passo\" verranno conservati, e i Custodi potranno consumare D-gemme ne L'errante per sbloccare le operazioni non completate. Completare gli eventi operazione non completati durante il periodo dell'evento garantirà ricompense coerenti con quelle dell'evento.<Title:Ricompense a tempo limitato>\nLe ricompense a tempo limitato saranno disponibili durante l'evento. I Custodi possono ottenere Caramelle fortunate e Argento dopo aver superato \"A un passo\" in modalità Normale e completato i relativi eventi operazione! Le ricompense a tempo limitato sono disponibili solo durante il periodo dell'evento e non possono essere completate o riscattate dopo la fine dell'evento."
  },
  Activity_25011_UnlockConditionExplanation = {
    Text = "Azzera L'errante \"Il Desiderio di un Cavaliere\" per sbloccare"
  },
  Activity_25012_ActivityName = {
    Text = "Tributo alla Rosa"
  },
  Activity_25012_ActivityPlot = {
    Text = "Signore e signori.\nLa dolce notte ha sollevato il suo sipario — preparate la vostra bevanda migliore.\nQuesta è una lunga storia. Concedeteci di narrarla con calma."
  },
  Activity_25012_ActivityTips = {
    Text = "<Title:Condizioni di partecipazione>\nCompleta l'\"Operazione\" 2-9 (Normale) per partecipare.\n<Title:Evento d'indagine>\nDurante il periodo dell'evento, ogni giorno verrà lanciato un nuovo evento d'indagine da \"Tributo alla rosa\". I Custodi possono sbloccare e indagare senza consumare inventario. Dopo aver completato l'evento d'indagine, si potranno ottenere ricompense come Nucleo puro, Distintivo d'investigazione ed Esperienza del Custode.\nAl termine dell'evento, i progressi dell'indagine di \"Tributo alla rosa\" verranno conservati, e i Custodi possono consumare D-gemme nelle Operazioni speciali per sbloccare le indagini non completate. Completare gli eventi d'indagine non conclusi durante il periodo dell'evento garantirà ricompense coerenti con quelle dell'evento.<Title:Ricompense a tempo limitato>\nDurante l'evento saranno disponibili ricompense a tempo limitato. I Custodi possono ottenere Nucleo puro, Pietra filosofale e Argento dopo aver completato \"Tributo alla rosa\" (modalità Normale) e gli eventi d'indagine di \"Tributo alla rosa\"! Le ricompense a tempo limitato sono disponibili solo durante il periodo dell'evento e non possono essere completate o riscattate dopo la fine dell'evento."
  },
  Activity_25012_UnlockConditionExplanation = {
    Text = "Si sblocca dopo aver completato la Storia Principale 2-9: Normale"
  },
  Activity_34754_ActivityName = {
    Text = "La Magia del Narrare"
  },
  Activity_34754_ActivityTips = {
    Text = "<Title:Condizioni di Partecipazione>\nCompletare \"Operazione d'Indagine\" 2-9 (Normale) per partecipare.\n<Title:Evento d'Indagine>\nDurante il periodo dell'evento, un nuovo Evento d'Indagine di \"Magia delle Storie\" verrà lanciato ogni giorno. I Custodi potranno sbloccare e indagare senza consumare inventario. Dopo aver completato l'Evento d'Indagine, si potranno ottenere ricompense come Nucleo puro, Distintivo d'investigazione e Esperienza del Custode.\nAl termine dell'evento, i progressi d'indagine di \"Magia delle Storie\" verranno conservati. I Custodi potranno consumare D-gemma nel Registro Speciale per sbloccare le indagini non completate. Completare gli eventi d'indagine non terminati durante il periodo dell'evento garantirà comunque ricompense coerenti con quelle dell'evento.<Title:Ricompense a Tempo Limitato>\nDurante l'evento saranno disponibili ricompense a tempo limitato. I Custodi potranno ottenere Nucleo puro, Pietra filosofale e Argento dopo aver completato \"Magia delle Storie\" (modalità Normale) e i relativi eventi d'indagine! Le ricompense a tempo limitato sono disponibili solo durante il periodo dell'evento e non potranno essere completate o riscattate al termine dello stesso."
  },
  Activity_34755_ActivityName = {
    Text = "La Magia del Narrare"
  },
  Activity_34755_ActivityTips = {
    Text = "<Title:Panoramica dell'evento>\n1. Durante l'evento, la modalità di gioco \"Mistero del Copione\" sarà disponibile per un periodo limitato e il \"Registro Operazioni Speciali: La Magia delle Storie\" sarà sbloccato gratuitamente!\n\n<Title:Mistero del Copione>\n\"Mistero del Copione\" contiene 9 livelli di difficoltà, consigliati per i livelli da 30 a 70. I livelli di difficoltà più elevati si sbloccano dopo aver completato quelli inferiori.\nOgni sfida richiede il consumo di Menofina *60 e il completamento di ogni fase ti farà guadagnare la valuta dell'evento \"Ispirazione alla Deriva\". Più alta è la difficoltà, maggiore sarà l'\"Ispirazione alla Deriva\" ottenibile!\nL'\"Ispirazione alla Deriva\" può essere scambiata con una grande quantità di materiali di addestramento per Risvegliatori presso il \"Negozio di copioni magici\", e può anche essere scambiata con l'esclusiva Ruota del destino SR dell'evento \"Magia del 35mm\", che potrebbe essere riproposta o inclusa nei risvegli permanenti in futuro.\nDurante ciascuna sfida, oltre al boss, i nemici, gli eventi e le mappe possono variare, e nei livelli possono comparire più Reliquie!\nPuoi utilizzare l'assistenza degli Alumni in \"Mistero del Copione\".\n\n<Title:Risonanza e obiettivi>\nConsumando il \"Cuore della Deduzione\" e attivando la \"Risonanza: Password del Regista\", i Custodi possono diventare più forti in \"Mistero del Copione\", rendendo le sfide più facili.\nI Custodi possono ottenere il \"Cuore della Deduzione\" completando gli obiettivi dell'evento e, inoltre, tramite questi obiettivi possono anche ricevere l'avatar esclusivo dell'evento \"Con la Chiave d'Argento: Lily\"!\n\n<Title:Registro Operazioni Speciali>\nDurante l'evento, ogni giorno verrà rilasciato un nuovo evento d'operazione de \"La Magia delle Storie\", e i Custodi potranno sbloccare le Operazioni senza consumare risorse; al completamento dell'evento d'operazione si otterranno ricompense quali Nucleo puro, Distintivi d'investigazione ed Esperienza del Custode.\nAl termine dell'evento, i progressi d'operazione de \"La Magia delle Storie\" saranno conservati e i Custodi potranno usare D-gemme per sbloccare le Operazioni non ancora completate. Completare le Operazioni che non erano state terminate durante l'evento conferirà comunque le stesse ricompense previste durante l'evento.\nDurante l'evento saranno rilasciate ricompense degli obiettivi a tempo limitato. I Custodi possono ricevere ricompense in Argento negli Obiettivi dell'evento dopo aver completato la modalità normale de \"La Magia delle Storie\" e gli eventi d'operazione! Le ricompense degli obiettivi saranno disponibili solo durante l'evento; non potranno essere completate né riscattate al termine dell'evento.\n"
  },
  Activity_34764_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34765_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34766_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34767_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34768_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34769_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34770_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34771_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34772_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34773_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34774_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34775_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34776_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34777_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34778_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34779_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34780_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34781_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34782_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34783_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34784_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34785_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34786_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34787_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34788_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34789_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34790_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34791_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34792_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34793_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34794_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34795_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34796_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34797_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34798_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34799_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34800_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34801_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34802_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34803_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34804_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34805_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34806_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34807_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34808_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34809_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34810_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34811_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34812_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34813_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34814_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34815_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34816_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34817_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34818_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34819_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34820_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34821_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34822_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34823_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34824_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34825_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34826_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34827_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_34828_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_35844_ActivityName = {
    Text = "Dama delle Profondità"
  },
  Activity_35844_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Dama delle Profondità\", i Custodi possono utilizzare la squadra preimpostata dal sistema contenente Murphy per affrontare i livelli specificati un numero illimitato di volte.\nI Risvegliatori nella Formazione squadra non possono essere modificati durante i livelli dell'evento.\n<Title:Ricompense dell'evento>\nDopo aver completato la sfida di un livello per la prima volta, è possibile riscuotere una ricompensa demo nell'interfaccia dell'evento."
  },
  Activity_35983_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_35983_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_36841_ActivityName = {
    Text = "Eadem Omnia"
  },
  Activity_36841_ActivityPlot = {
    Text = "Questo è un giorno semplice e felice per Aurita. Questo è ogni suo giorno."
  },
  Activity_36841_ActivityTips = {
    Text = "<Title:Condizioni di partecipazione>\nCompleta L'errante \"Il desiderio del cavaliere\" in modalità Normale per partecipare.\n<Title:Evento Operazione>\nDurante il periodo dell'evento, i Custodi possono sbloccare e investigare senza consumare inventario. Dopo aver completato l'evento operazione, si possono ottenere ricompense come Nucleo puro, Distintivo d'investigazione ed Esperienza del Custode.\nAl termine dell'evento, i progressi dell'operazione di \"Tutto come al solito\" verranno conservati. I Custodi potranno consumare D-gemme ne L'errante per sbloccare le operazioni non completate. Completare gli eventi operazione non completati durante il periodo dell'evento garantirà ricompense coerenti con quelle dell'evento.<Title:Ricompense a tempo limitato>\nLe ricompense a tempo limitato saranno disponibili durante l'evento. I Custodi possono ottenere Catene d'ebano e Argento dopo aver superato \"Tutto come al solito\" in modalità Normale e completato i relativi eventi operazione! Le ricompense a tempo limitato sono disponibili solo durante il periodo dell'evento e non possono essere completate o riscattate dopo la fine dell'evento."
  },
  Activity_36841_UnlockConditionExplanation = {
    Text = "Azzera L'errante \"Il Desiderio di un Cavaliere\" per sbloccare"
  },
  Activity_36885_ActivityName = {
    Text = "Banchetto di Fiamme"
  },
  Activity_36886_ActivityName = {
    Text = "Regina delle Spine"
  },
  Activity_36886_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Regina delle Spine\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono Wanda per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_38716_ActivityName = {
    Text = "Operazione riavviata"
  },
  Activity_38716_ActivityTips = {
    Text = "<Title:Introduzione all'evento>\nI Custodi possono ottenere direttamente le ricompense \"Rifornimento di riavvio\" nelle \"Ricompense ritorno a scuola.\"\nCompleta le missioni di addestramento designate per ricevere ricompense nell'evento \"Riavvio dell'Operazione\".\nCompletare tutte le missioni di addestramento garantirà anche ricompense aggiuntive."
  },
  Activity_38717_ActivityName = {
    Text = "Accesso ritorno a scuola"
  },
  Activity_38717_ActivityTips = {
    Text = [[
<Title:Panoramica dell'evento>
I Custodi possono riscattare la ricompensa di accesso giornaliero in "Back to School Report" dopo aver effettuato l'accesso ogni giorno.
Le ricompense verranno sbloccate in sequenza in base agli accessi cumulativi dei Custodi, e le ricompense di accesso giornaliero si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_38805_ActivityName = {
    Text = "Banchetto di Fiamme"
  },
  Activity_38805_ActivityPlot = {
    Text = "Isarawu, la Città nel Lago, si dice sia la terra natale di Wanda.\nQuesta volta attraverserai il Portale dei Sogni per giungere alle antiche torri colme di lingue d'orologio..."
  },
  Activity_38805_ActivityTips = {
    Text = "<Title:Panoramica dell'evento>\n1. Durante l'evento, la modalità di gioco \"Banchetto di Fiamme\" sarà disponibile per un periodo limitato e \"L'errante: Banchetto di Fiamme\" sarà sbloccato gratuitamente!\n\n<Title:Città nel Lago>\n\"Città nel Lago\" contiene 7 fasi, con 1 fase che si apre ogni 2 giorni! I nemici e gli eventi in ogni fase possono cambiare casualmente.\nAttenzione: il tipo, la quantità e il rapporto di combinazione dei materiali di ricompensa delle fasi possono variare. Le fasi aperte prima hanno tipi di materiali più semplici, mentre quelle successive offrono tipi più diversificati e quantità totali maggiori. Scegli la tua strategia di conseguenza!\nOgni fase include 7 livelli di difficoltà, con livelli consigliati che vanno da 15~65. Tutte le difficoltà sono sbloccate come impostazione predefinita.\nOgni sfida consuma 120 Menofina. Le difficoltà più elevate offrono ricompense migliori, quindi scegli la difficoltà più adatta a te.\nI materiali ottenuti nelle fasi possono essere scambiati ne \"Lo scrigno dei tesori di Wanda\" con una grande quantità di materiali di crescita per Risvegliatori, oltre che con l'avatar esclusivo dell'evento \"Con la Chiave d'Argento: Wanda\".\nPuoi utilizzare l'assistenza degli Alumni e la \"Risonanza: Ordine Segreto\" per superare le fasi più facilmente.\n\n<Title:Risonanza e obiettivi>\nConsumare il \"Cuore dell'Edonismo\" per attivare la \"Risonanza: Ordine Segreto\" può rendere il Custode più forte in \"Città nel Lago\" e facilitare le sfide; può inoltre conferire valuta dell'evento aggiuntiva al completamento delle fasi.\nI Custodi possono ottenere il \"Cuore dell'Edonismo\" completando gli obiettivi dell'evento o scambiandolo ne \"Lo scrigno dei tesori di Wanda\".\n\n<Title:L'errante>\nDurante l'evento, \"Banchetto di Fiamme\" può essere sbloccato gratuitamente. Ogni giorno verrà rilasciato un nuovo evento d'operazione di \"Banchetto di Fiamme\", e completando questi eventi si otterranno ricompense come Nucleo puro, Distintivo d'investigazione ed Esperienza del Custode.\nAl termine dell'evento, i progressi d'operazione in \"Banchetto di Fiamme\" saranno conservati. Completare gli eventi d'operazione incompiuti dopo l'evento conferirà comunque le stesse ricompense previste durante l'evento. Se \"Banchetto di Fiamme\" non è stato sbloccato durante l'evento, potrà comunque essere sbloccato dopo la sua conclusione consumando 3 \"Punti di partenza della realtà\".\nDurante l'evento saranno disponibili ricompense degli obiettivi a tempo limitato. I Custodi che completano gli eventi d'operazione in \"Banchetto di Fiamme\" possono riscattare le ricompense in Argento negli Obiettivi dell'evento! Le ricompense degli obiettivi sono disponibili solo durante l'evento e non potranno essere completate o riscattate in seguito.\n"
  },
  Activity_41378_ActivityName = {
    Text = "Addestramento Preventivo"
  },
  Activity_41378_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Completa le missioni per ottenere ricompense nell'Addestramento Preventivo
2. L'Addestramento Preventivo resta accessibile in modo permanente
3. Sblocca gli Archivi Premium per ottenere ricompense extra al completamento delle missioni
Nota: gli Archivi Premium attivati hanno effetto solo in questo evento Archivi.]]
  },
  Activity_43569_ActivityName = {
    Text = "Archivi dei Mari Lontani"
  },
  Activity_43569_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Completa le missioni per ottenere ricompense negli Archivi dei Mari Lontani
2. Gli Archivi dei Mari Lontani restano accessibili in modo permanente
3. Sblocca gli Archivi Premium per ottenere ricompense extra al completamento delle missioni
Nota: gli Archivi Premium attivati hanno effetto solo in questo evento Archivi.]]
  },
  Activity_43570_ActivityName = {
    Text = "Archivi della Città della Neve"
  },
  Activity_43570_ActivityTips = {
    Text = "Regole dell'evento:\n1. Completa le missioni per ottenere ricompense negli Archivi della Città della Neve\n2. Gli Archivi della Città della Neve restano accessibili permanentemente\n3. Sblocca gli Archivi Premium per ottenere ricompense extra al completamento delle missioni\nNota: gli Archivi Premium attivati hanno effetto solo in questo evento degli Archivi."
  },
  Activity_43572_ActivityName = {
    Text = "Estetica dell'Alchimia"
  },
  Activity_43572_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Estetica dell'Alchimia", i Custodi riceveranno un bonus extra del 100% (esclusa l'Esperienza del Custode) quando indagano o effettuano una Ricostituzione in "Caccia alla Rosa dorata", limitato a 6 volte al giorno.]]
  },
  Activity_43573_ActivityName = {
    Text = "Estetica dell'Alchimia"
  },
  Activity_43573_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Estetica dell'Alchimia", i Custodi riceveranno un bonus extra del 50% in Rosa dorata quando indagano o effettuano una Ricostituzione in "Caccia alla Rosa dorata".]]
  },
  Activity_43574_ActivityName = {
    Text = "Estetica dell'Alchimia"
  },
  Activity_43574_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Durante l'evento "Estetica dell'Alchimia", i Custodi riceveranno un bonus extra del 50% in Rosa dorata quando indagano o effettuano una Ricostituzione in "Caccia alla Rosa dorata".]]
  },
  Activity_44273_ActivityName = {
    Text = "Pastore di Anime"
  },
  Activity_44273_ActivityPlot = {
    Text = "Egli ha sofferto per te, ha portato le tue calamità.\nPer la sua carne, sei stato guarito;\nPer la sua vita, sei stato perdonato"
  },
  Activity_44273_ActivityTips = {
    Text = "<Title:Panoramica dell'Evento>\n1. Durante l'evento, i Custodi possono raccogliere la valuta evento \"Buoni di Carità\" attraverso le attività a tempo limitato \"Sentiero della Chiesa\", \"Gentilezza Civica\" e \"Ricompense Obiettivi\". I \"Buoni di Carità\" possono essere scambiati con oggetti casuali alla \"Vendita di Carità della Chiesa\", tra cui la SR Ruota del destino esclusiva dell'evento \"Uomo nello specchio\", Nucleo Puro, Nucleo di Lumen e altro.\n2. Completa \"Registro Speciale: Colore del Sangue\" per ottenere il nuovo Gruppo \"Avvento del Miracolo\". Durante l'evento, \"Registro Speciale: Colore del Sangue\" ha accesso libero limitato, e completare gli obiettivi dell'evento ti ricompenserà anche con l'avatar esclusivo dell'evento \"In Nome della Chiave d'Argento: Salvador\"!\n\n<Title:Sentiero della Chiesa>\n1. \"Sentiero della Chiesa\" è composto da 5 fasi, che i Custodi possono sbloccare una per una completando le fasi 2/4/6/7/9 di \"Registro Speciale: Colore del Sangue\".\n2. Ogni fase ha 7 livelli di difficoltà, consigliati per livelli 15-65, e tutte le difficoltà sono sbloccate di default. Nemici ed eventi in ogni fase possono variare casualmente.\n3. È possibile utilizzare l'assistenza degli Alumni e \"Risonanza: Bivio dell'anima\" per superare le fasi più facilmente.\n4. Ogni sfida consuma 120 Menophin; maggiore è la difficoltà, più \"Buoni di Carità\" si ottengono. I Custodi possono scegliere la Sfida Doppia, consumando 240 Menophin per il doppio dei \"Buoni di Carità\" e dell'Esperienza del Custode.\n\n<Title:Bonus Bagliore>\n1. Sotto l'influenza del \"Bagliore dell'Anima\", il Risvegliatore \"Salvador\", la SSR Ruota del destino \"Tavola del Divino\" e la SR Ruota del destino \"Uomo nello specchio\" possono fornire drop aggiuntivi di \"Buoni di Carità\" nelle ricompense delle fasi di \"Sentiero della Chiesa\". I bonus dettagliati sono i seguenti:\n(1) Metodo Uno: Il Custode possiede uno specifico Risvegliatore o Ruota del destino (non è necessario schierarlo)\nRisvegliatore \"Salvador\": Illuminazione 0/1/2/3 e oltre, Bonus 30%/40%/50%/60%.\nSSR Ruota del destino \"Tavola del Divino\": Accumulo 0/1/2/3 e oltre, Bonus 30%/40%/50%/60%.\nSR Ruota del destino \"Uomo nello specchio\": Accumulo 0/1/2/3 e oltre, Bonus 15%/20%/25%/30%.\n(2) Metodo Due: Utilizzo di uno specifico Risvegliatore o Ruota del destino come assistenza\nRisvegliatore \"Salvador\": Bonus 10%.\nSSR Ruota del destino \"Tavola del Divino\": Bonus 10%.\nSR Ruota del destino \"Uomo nello specchio\": Bonus 5%.\n2. Per lo stesso Risvegliatore o Ruota del destino, verrà applicato solo il \"Bonus Bagliore\" più alto tra i due metodi, non cumulativo.\n3. I \"Bonus Bagliore\" di diversi Risvegliatori o Ruote del destino possono accumularsi, permettendo ai Custodi di ottenere fino al 150% di \"Bonus Bagliore\" secondo le regole sopra indicate!\n\n<Title:Risonanza: Bivio dell'anima>\n1. I Custodi possono ottenere \"Cuore della Confessione\" completando gli obiettivi dell'evento.\n2. Spendendo \"Cuore della Confessione\" per attivare \"Risonanza: Bivio dell'anima\", si possono ottenere i seguenti benefici:\n(1) Rende i Custodi più forti nelle modalità evento \"Sentiero della Chiesa\" e \"Registro Speciale: Colore del Sangue\", facilitando le sfide.\n(2) Aumenta l'Affinità ottenuta dopo aver completato le sfide di \"Sentiero della Chiesa\".\n(3) Attiva la modalità evento \"Gentilezza Civica\".\n\n<Title:Gentilezza Civica>\n1. Dopo aver attivato la Risonanza \"Facilità del Cammino\", si ottengono automaticamente 60 \"Buoni di Carità\" all'ora, con un accumulo massimo di 25 ore.\n2. Dopo aver attivato la Risonanza \"Espiazione, Espiazione\", si ottengono inoltre automaticamente 1800 Scrip di Rosa all'ora.\n\n<Title:Vendita di Carità della Chiesa>\n1. I Custodi possono utilizzare i \"Buoni di Carità\" per scambiare casualmente oggetti nel negozio \"Vendita di Carità della Chiesa\", con la SR Ruota del destino esclusiva dell'evento \"Uomo nello specchio\", Nucleo di Lumen e Nucleo Puro che vi attendono~\n2. La Vendita di Carità della Chiesa presenta tre negozi, che aprono come segue:\nNegozio \"Emporio della Sig.ra Gray\": Aperto dall'inizio.\nNegozio \"La Fantastica Carità del Grande John\": Apre il 4° giorno dell'evento.\nNegozio \"Vendita Speciale di Smith\": Apre il 7° giorno dell'evento.\n3. I diversi negozi offrono oggetti differenti, e i Custodi possono scegliere gli oggetti in base alle proprie necessità.\n4. Ogni negozio contiene sia oggetti speciali che regolari; ogni scambio costa 600 \"Buoni di Carità\" per cinque oggetti casuali dal negozio.\n5. Una volta scambiati tutti gli oggetti speciali di un negozio, i Custodi possono richiedere il rifornimento del negozio o continuare a scambiare. Quando tutti gli oggetti di un negozio sono stati scambiati, è necessario scegliere il rifornimento per continuare.\n6. Per i primi due rifornimenti, la quantità rimanente di tutti gli oggetti nel negozio viene ripristinata al massimo. Dal terzo rifornimento in poi, vengono ripristinati solo gli oggetti regolari. Le quantità di oggetti non scambiati non verranno conservate dopo il rifornimento. I Custodi dovrebbero scegliere con saggezza prima di rifornire~\n\n<Title:Registro Speciale>\n1. Durante l'evento, \"Registro Speciale: Colore del Sangue\" è disponibile gratuitamente. Ogni 2 giorni verranno rilasciati nuovi eventi d'indagine per \"Colore del Sangue\". Completarli ricompensa con il Gruppo \"Avvento del Miracolo\", Nucleo Puro, Distintivo d'investigazione e Esperienza del Custode.\n2. Al termine dell'evento, i progressi d'indagine di \"Colore del Sangue\" verranno conservati. Completare gli eventi d'indagine non terminati dopo l'evento garantirà le stesse ricompense. Se \"Colore del Sangue\" non viene sbloccato durante l'evento, potrà comunque essere sbloccato dopo l'evento per 7 \"Soglie della Realtà\".\n3. Ricompense obiettivi a tempo limitato sono disponibili durante l'evento. Completare tutti gli eventi d'indagine di \"Colore del Sangue\" garantirà l'avatar \"In Nome della Chiave d'Argento: Salvador\" negli obiettivi dell'evento. Le ricompense obiettivi sono ottenibili solo durante il periodo dell'evento; non possono essere riscattate o completate al termine dell'evento.\n"
  },
  Activity_44626_ActivityName = {
    Text = "Pastore di Anime"
  },
  Activity_44705_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_44705_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_44706_ActivityName = {
    Text = "Vescovo Benevolo"
  },
  Activity_44706_ActivityTips = {
    Text = "<Title:Regole dell'evento>\n Durante l'evento \"Vescovo dei Balsami\", i Custodi possono utilizzare la formazione preimpostata dal sistema che include Salvador per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, il Risvegliatore nella Formazione squadra non può essere modificato. \n<Title:Ricompense dell'evento>\n Dopo aver completato la sfida del livello per la prima volta, puoi riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_44716_ActivityName = {
    Text = "Sovrano Dormiente"
  },
  Activity_44716_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Sovrano Dormiente\", i Custodi possono utilizzare formazioni preimpostate dal sistema che includono Tulu per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è consentito apportare modifiche ai Risvegliatori nella formazione squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_45664_ActivityName = {
    Text = "La caduta del gigante"
  },
  Activity_45664_ActivityPlot = {
    Text = "Il Mare Profondo senza fine, il sole ardente, un eroe Perishita esiliato e il suo unico attendente.\nQuesta è una storia sulla \"ricerca\"."
  },
  Activity_45664_ActivityTips = {
    Text = "<Title:Condizioni di partecipazione>\nCompleta L'errante \"Il desiderio del cavaliere\" in modalità Normale per partecipare.\n<Title:Evento Operazione>\nDurante il periodo dell'evento, i Custodi possono sbloccare e investigare senza consumare inventario. Dopo aver completato l'evento operazione, si possono ottenere ricompense come Nucleo puro, Distintivo d'investigazione ed Esperienza del Custode.\nAl termine dell'evento, lo stato di sblocco e i progressi dell'operazione di \"La caduta del gigante\" verranno conservati. Completare gli eventi operazione non completati durante il periodo dell'evento garantirà ricompense coerenti con quelle dell'evento; se non sbloccato durante il periodo dell'evento, potrà essere sbloccato dopo la fine dell'evento consumando Punto di partenza della realtà x3.<Title:Ricompense a tempo limitato>\nLe ricompense a tempo limitato saranno disponibili durante l'evento. I Custodi possono ottenere Cristallo dimensionale e Argento dopo aver superato \"La caduta del gigante\" in modalità Normale e completato i relativi eventi operazione! Le ricompense a tempo limitato sono disponibili solo durante il periodo dell'evento e non possono essere completate o riscattate dopo la fine dell'evento."
  },
  Activity_45664_UnlockConditionExplanation = {
    Text = "Azzera L'errante \"Il Desiderio di un Cavaliere\" per sbloccare"
  },
  Activity_46167_ActivityName = {
    Text = "Paziente Dissociativo: Caos"
  },
  Activity_46167_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Paziente Dissociativo: Caos\", i Custodi possono utilizzare le squadre preimpostate dal sistema contenenti \"24\" per affrontare i livelli designati un numero illimitato di volte.\nQuando si giocano i livelli dell'evento, non è possibile apportare modifiche al Risvegliatore nella Formazione squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida di un livello per la prima volta, puoi riscuotere le ricompense demo dall'interfaccia dell'evento."
  },
  Activity_46168_ActivityName = {
    Text = "Cacciatrice di Teschi"
  },
  Activity_46168_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Cacciatrice di Teschi\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono Daffodil per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_46609_ActivityName = {
    Text = "Guarigione Molteplice"
  },
  Activity_46609_ActivityPlot = {
    Text = "Isteria. Chiamatela mania, chiamatela disgregazione della mente; in quest'epoca, la diagnosi è una condanna a morte. Per fortuna, gli scienziati e gli investigatori di Mythag sono posseduti da una follia tutta loro: sono determinati a sconfiggere questo terrore."
  },
  Activity_46609_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente è disponibile solo la \"Dissezione dell'Ego\"."
  },
  Activity_46609_ActivityTips = {
    Text = "<Title:Panoramica dell'Evento>\n1. Durante l'evento, i Custodi possono raccogliere la valuta evento \"Puzzle della Memoria\" attraverso le modalità di gioco a tempo limitato: \"Codifica della Memoria,\" \"Archiviazione Marginale\" e \"Ricompense Obiettivi.\" I \"Puzzle della Memoria\" possono essere utilizzati per acquistare oggetti in \"Analisi della Personalità,\" tra cui la SR Ruota del destino esclusiva dell'evento \"Determinazione del Merluzzo Argenteo,\" Nucleo di Lumen, Nucleo Puro, Pietra Eterica e abbondanti materiali di potenziamento.\n2. Completando \"Registro Missioni: Fissione Tranquilla\" si ottiene un nuovo Gruppo \"Tutto di Lei.\" Durante l'evento, \"Registro Missioni: Fissione Tranquilla\" è disponibile per accesso libero limitato, e completare gli obiettivi dell'evento garantisce anche l'avatar esclusivo dell'evento \"In Nome della Chiave d'Argento: '24'\"!\n\n<Title:Durata dell'Evento>\n1. 27 aprile, 9:00 - 18 maggio, 9:00 (GMT+8): Tutte le modalità evento sono accessibili e \"Registro Missioni: Fissione Tranquilla\" è disponibile per accesso libero limitato.\n2. 18 maggio, 9:00 - 25 maggio, 9:00 (GMT+8): Solo \"Analisi della Personalità\" e Ricompense Obiettivi sono accessibili. \"Registro Missioni: Fissione Tranquilla\" richiede il consumo di 7 Soglie della Realtà per essere sbloccato.\n\n<Title:Codifica della Memoria>\n1. \"Codifica della Memoria\" è composta da 5 livelli. I Custodi possono sbloccarli in sequenza completando i livelli 2/4/6/8/10 di \"Registro Missioni: Fissione Tranquilla.\"\n2. Ogni livello ha 7 impostazioni di difficoltà, con livelli consigliati da 15 a 65. Tutte le difficoltà sono sbloccate di default. Nemici ed eventi in ogni livello possono variare casualmente.\n3. L'assistenza degli Alumni e \"Risonanza: Sindrome Dissociativa\" possono aiutare a superare i livelli più facilmente.\n4. Ogni tentativo costa 120 Menophin. Maggiore è la difficoltà, più \"Puzzle della Memoria\" si possono ottenere al completamento. Inoltre, i Custodi possono scegliere di raddoppiare la sfida, consumando 240 Menophin per ricevere il doppio dei \"Puzzle della Memoria\" e dell'Esperienza del Custode.\n\n<Title:Bonus Razionale>\n1. I Custodi che possiedono specifici Risvegliatori o Ruote del destino (non è necessario schierarli) possono ricevere bonus aggiuntivi di drop per i \"Puzzle della Memoria\" nelle ricompense dei livelli di \"Codifica della Memoria,\" come dettagliato di seguito:\nRisvegliatore \"24\": Illuminazione 0/1/2/3 e oltre, bonus 15%/20%/25%/30%.\nRisvegliatore \"Daffodil\": Illuminazione 0/1/2/3 e oltre, bonus 15%/20%/25%/30%.\nSSR Ruota del destino \"Divoramento Aberrante\": Livello Accumulo 0/1/2/3 e oltre, bonus 15%/20%/25%/30%.\nSSR Ruota del destino \"Rarità Preziosa\": Livello Accumulo 0/1/2/3 e oltre, bonus 15%/20%/25%/30%.\nSR Ruota del destino \"Determinazione del Merluzzo Argenteo\": Livello Accumulo 0/1/2/3 e oltre, bonus 15%/20%/25%/30%.\n2. I \"Bonus Razionali\" di diversi Risvegliatori o Ruote del destino vengono calcolati in modo additivo.\n\n<Title:Risonanza: Sindrome Dissociativa>\n1. I Custodi possono ottenere \"Cuore Diviso\" completando gli obiettivi dell'evento.\n2. Consumando \"Cuore Diviso\" per attivare \"Risonanza: Sindrome Dissociativa\" si ottengono i seguenti bonus:\n(1) Rafforza i Custodi nelle modalità evento \"Codifica della Memoria\" e \"Registro Missioni: Fissione Tranquilla,\" rendendo le sfide più facili.\n(2) Potenzia le ricompense ottenute dopo aver completato le sfide di \"Codifica della Memoria.\"\n(3) Attiva la modalità evento \"Archiviazione Marginale.\"\n\n<Title:Archiviazione Marginale>\nDopo aver attivato la Risonanza \"Diagnosi: Personalità Frantumata,\" si ottengono automaticamente 60 \"Puzzle della Memoria α\" ogni ora, con un accumulo massimo di 25 ore.\n\n<Title:Registro Missioni>\n1. Durante l'evento, \"Registro Missioni: Fissione Tranquilla\" può essere sbloccato gratuitamente. Nuovi eventi d'indagine per \"Fissione Tranquilla\" verranno rilasciati ogni 2 giorni. Completare gli eventi d'indagine garantisce ricompense come il Gruppo \"Tutto di Lei,\" Nucleo Puro, Distintivi d'investigazione e Esperienza del Custode.\n2. Al termine dell'evento, i progressi d'indagine di \"Registro Missioni: Fissione Tranquilla\" verranno conservati. Completare eventuali eventi d'indagine non terminati durante il periodo dell'evento garantirà le stesse ricompense d'indagine. Se \"Registro Missioni: Fissione Tranquilla\" non è stato sbloccato durante l'evento, potrà comunque essere sbloccato consumando 7 Soglie della Realtà al termine dell'evento.\n3. Ricompense obiettivi a tempo limitato verranno introdotte durante l'evento. I Custodi possono riscattare l'avatar \"In Nome della Chiave d'Argento: '24'\" dopo aver completato tutti gli eventi d'indagine di \"Registro Missioni: Fissione Tranquilla.\" Le ricompense obiettivi sono disponibili solo durante il periodo dell'evento e non possono essere completate o riscattate al termine dell'evento.\n\n"
  },
  Activity_46609_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_47534_ActivityName = {
    Text = "Fissione Serena"
  },
  Activity_48136_ActivityName = {
    Text = "Paziente Dissociativo: Aequor"
  },
  Activity_48136_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Paziente Dissociativo: Aequor\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono \"24\" per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, è possibile riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_48137_ActivityName = {
    Text = "Paziente Dissociativo: Caro"
  },
  Activity_48137_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Paziente Dissociativo: Caro\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono \"24\" per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_48138_ActivityName = {
    Text = "Paziente Dissociativo: Ultra"
  },
  Activity_48138_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Paziente Dissociativo: Ultra\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono \"24\" per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscattare le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_48719_ActivityName = {
    Text = "Desideri Carnali"
  },
  Activity_48719_ActivityPlot = {
    Text = "I sogni sono la rivelazione di desideri sommersi. Coloro che vi indugiano saranno intrappolati dalle maree della brama, divenendo apostoli della lussuria... a meno che..."
  },
  Activity_48719_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente è disponibile solo \"Allevamento del Desiderio\"."
  },
  Activity_48719_ActivityTips = {
    Text = "<Title:Panoramica dell'Evento>\n1. Durante l'evento, i Custodi possono raccogliere la valuta evento \"Il seme madre\" attraverso le modalità di gioco a tempo limitato \"Desiderio Caotico\" e \"Ricompense Obiettivi.\" \"Il seme madre\" può essere scambiato per ricompense nell'\"Onda di desiderio,\" tra cui Nucleo di Lumen, Nucleo Puro e abbondanti materiali di crescita.\n2. Durante l'evento, completando \"Operazione 2-9: Normale,\" i Custodi possono anche partecipare alla \"Frenesia Riproduttiva,\" sbloccandola senza soddisfare il requisito di Affinità del Risvegliato. Inoltre, il numero richiesto di \"Soglia della Realtà\" consumate diventa solo 1!\n3. L'arrivo di un misterioso Potere sembra aiutarti a stabilire un legame più profondo con il Risvegliato, e tutta l'Affinità ottenuta durante l'evento è raddoppiata!\n\n<Title:Durata dell'Evento>\n1. Dal 18 mag, 9:00 al 3 giu, 9:00 (GMT+8), è possibile partecipare a tutti i contenuti della Panoramica dell'Evento.\n2. Dal 3 giu, 9:00 al 10 giu, 9:00 (GMT+8), solo \"Onda di desiderio\" e \"Ricompense Obiettivi\" restano disponibili; tutti gli altri contenuti terminano e non sono accessibili.\n\n<Title:Desiderio Caotico>\n1. \"Desiderio Caotico\" include 10 stage di materiali che non richiedono esplorazione, con accesso diretto alla Battaglia, uno si apre ogni giorno.\n2. In questi stage di materiali, risveglierai direttamente tutti i Risvegliati e riceverai Reliquie preimpostate, e riceverai l'aiuto di Thais dopo 6 turni.\n3. Ogni sfida consumerà 60 punti di Menophin, e una volta completati, questi stage di materiali supportano la ricreazione.\n4. L'uso degli Alumni può assisterti nel completamento più agevole.\n\n<Title:Bonus Avidità>\n1. I Custodi che possiedono specifici Risvegliati o Ruote del destino (non è necessario schierarli) possono far sì che gli stage di \"Desiderio Caotico\" rilascino extra \"Il seme madre\" (ricreazioni incluse), con i bonus specifici come segue:\nRisvegliato \"Thais\": Livello di Illuminazione 0/1/2/3 e superiore, bonus 20%/30%/40%/50%\nRuota SSR \"Nutrimento Misericordioso\": Accumulo 0/1/2/3 e superiore, bonus 20%/30%/40%/50%\nRuota SR \"Addio Ardente\": Accumulo 0/1/2/3 e superiore, bonus 20%/30%/40%/50%\n2. I \"Bonus Avidità\" di diversi Risvegliati o Ruote vengono calcolati in modo additivo.\n\n<Title:Frenesia Riproduttiva>\n1. Dopo aver completato \"Operazione 7-3: Normale,\" si apre un nuovo contenuto di indagine speciale \"Frenesia Riproduttiva\"!\n2. Con l'arrivo dell'evento \"Onda di desiderio,\" i Risvegliati sono influenzati da un misterioso Potere, cadendo nello stato di \"Frenesia Riproduttiva\"... Custodi, fate attenzione!\n3. Quando l'Affinità di un Risvegliato raggiunge il livello 10, puoi sbloccare l'\"Evento Frenesia Riproduttiva\" per quel Risvegliato, usando 7 \"Soglia della Realtà\" per lo sblocco; completarlo garantisce 1 \"Nucleo Puro\"!\n4. Durante l'evento \"Onda di desiderio\" (prima del 3 giu, 9:00), le condizioni sono allentate al completamento di \"Operazione 2-9: Normale,\" e i Risvegliati possono sbloccare l'\"Evento Frenesia Riproduttiva\" senza requisiti di Affinità, e il consumo di \"Soglia della Realtà\" richiesto diventa solo 1!\n\n<Title:Affinità Raddoppiata>\n1. L'arrivo di un misterioso Potere sembra aiutarti a stabilire un legame più profondo con il Risvegliato; durante l'evento, tutta l'Affinità ottenuta è raddoppiata!\n2. Con altri bonus di ricompensa Affinità, i calcoli seguono un metodo moltiplicativo, come l'uso del bonus Affinità da assistenza.\n<Title:Ricompense Obiettivi>\n1. Completare tutte le missioni ti farà ottenere ricompense: 800 Argenti, un gran numero di \"Il seme madre,\" Ruota SR esclusiva dell'evento \"Addio Ardente\" *16, avatar esclusivo dell'evento \"In Nome della Chiave d'Argento: Thais.\"\n2. Include 16 missioni: completare ogni stage di \"Desiderio Caotico\" una volta, accumulare 10/20/30/40/50 ricreazioni in \"Desiderio Caotico,\" completare tutti gli Obiettivi dell'evento.\n\n\n\n"
  },
  Activity_48719_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_48825_ActivityName = {
    Text = "Gratitudine del Gatto della Scuola"
  },
  Activity_48825_ActivityPlot = {
    Text = "I Custodi possono scegliere 1 dei seguenti Risvegliatori limitati da Risvegliare!"
  },
  Activity_48825_ActivityTips = {
    Text = "<Title:Panoramica>\nSe non fosse stato per la tua premurosa vigilanza, Mythag sarebbe potuto rimanere sepolto per sempre nella lunga notte. Ora abbiamo mantenuto la nostra promessa, superato le avversità e raggiunto il traguardo del mezzo anniversario. Per questo, il gatto della scuola ti presenterà un regalo speciale come segno di gratitudine per la tua compagnia in tutto questo tempo.\n\n<Title:Regole dell'evento>\nDurante l'evento, ogni Custode può scegliere 1 Risvegliatore tra 8 Risvegliatori SSR limitati, tra cui Tulu, Daffodil, Sorel, Lily, Murphy, Wanda, Salvador e \"24\".\nQuando un Custode seleziona un Risvegliatore già risvegliato, verrà convertito nel Frammento corrispondente*1 e Sedimento Radicale*50; se il livello di Illuminare del Risvegliatore corrispondente è al massimo, verrà convertito in Frammento di Gnosi*1 e Sedimento Radicale*150."
  },
  Activity_48825_BannerText = {
    Text = "Risvegliatore Limitato Gratuito"
  },
  Activity_48826_ActivityName = {
    Text = "Notte polare e alba nascente"
  },
  Activity_48826_ActivityPlot = {
    Text = "Accedi ogni giorno per reclamare la Ruota del destino SSR limitata commemorativa \"Notte polare e alba nascente\", fino a un totale di 16!"
  },
  Activity_48826_ActivityTips = {
    Text = "<Title:Introduzione>\nQuesta è una poesia dedicata ai giocatori, sugli ideali, sulla fede e sul tempo trascorso insieme. Possa il cuore sincero non smettere mai di battere, e possa la Chiave d'argento indicare la via da seguire.\n\n<Title:Regole dell'evento>\nDurante l'evento, i Custodi possono accedere ogni giorno per ricevere la Ruota del destino SSR limitata commemorativa \"Notte polare e alba nascente\" da \"Notte polare e alba nascente\", con un totale massimo di 16 riscossioni.\nLe ricompense verranno sbloccate in sequenza in base agli accessi giornalieri cumulativi dei Custodi, e le ricompense di accesso giornaliero si aggiorneranno alle 9:00 (GMT+8)."
  },
  Activity_48826_BannerText = {
    Text = "RdD SSR in edizione limitata gratis"
  },
  Activity_48827_ActivityName = {
    Text = "Argento nel Cappello"
  },
  Activity_48827_ActivityPlot = {
    Text = "Secondo statistiche incomplete, negli ultimi sei mesi il cappello del Gatto della Scuola è stato accarezzato migliaia di volte dagli Studenti, e molti minuscoli e poco appariscenti Argento sono caduti a terra senza che nessuno se ne accorgesse. I custodi delle pulizie ne sono stati piuttosto infastiditi. La scuola ha ora raccolto e accuratamente pulito questi Argento, conservandoli nell'ufficio oggetti smarriti. I proprietari sono invitati a venire a reclamarli al più presto."
  },
  Activity_48827_ActivityTips = {
    Text = [[
<Title:Panoramica>
Secondo statistiche incomplete, negli ultimi sei mesi gli studenti hanno scattato migliaia di foto al cappello del gatto della scuola. Molti piccoli e poco appariscenti pezzi d'argento sono caduti a terra senza essere reclamati. I custodi responsabili delle pulizie ne sono piuttosto infastiditi. La scuola ha ora raccolto questi pezzi d'argento, li ha accuratamente puliti e conservati nell'ufficio oggetti smarriti. I legittimi proprietari sono invitati a presentarsi per reclamarli.

<Title:Regole dell'evento>
Durante l'evento, i Custodi possono accedere ogni giorno per reclamare 1000 Argento da "Argento nel Cappello", con un massimo di 5 riscossioni.
Le ricompense verranno sbloccate in sequenza in base agli accessi cumulativi dei Custodi, e le ricompense di accesso giornaliero si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_48827_BannerText = {
    Text = "Accedi per ottenere tantissimo Argento"
  },
  Activity_48849_ActivityName = {
    Text = "Apostolo del mare"
  },
  Activity_48849_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Apostolo del mare\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono Miryam per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscattare le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_48850_ActivityName = {
    Text = "Soffio di Fertilità"
  },
  Activity_48850_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Soffio di Fertilità\", i Custodi possono utilizzare formazioni preimpostate dal sistema contenenti Thais per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida di uno stage per la prima volta, è possibile riscuotere le ricompense di prova dall'interfaccia dell'evento."
  },
  Activity_48851_ActivityName = {
    Text = "Dama delle Profondità"
  },
  Activity_48851_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Dama delle Profondità\", i Custodi possono utilizzare la squadra preimpostata dal sistema contenente Murphy per affrontare i livelli specificati un numero illimitato di volte.\nI Risvegliatori nella Formazione squadra non possono essere modificati durante i livelli dell'evento.\n<Title:Ricompense dell'evento>\nDopo aver completato la sfida di un livello per la prima volta, è possibile riscuotere una ricompensa demo nell'interfaccia dell'evento."
  },
  Activity_48852_ActivityName = {
    Text = "Regina delle Spine"
  },
  Activity_48852_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Regina delle Spine\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono Wanda per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_48853_ActivityName = {
    Text = "Poema Senza Nome"
  },
  Activity_48853_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Poema Senza Nome\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono Horla per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscattare le ricompense demo nell'interfaccia dell'evento."
  },
  Activity_48854_ActivityName = {
    Text = "Detective Fortunato"
  },
  Activity_48854_ActivityTips = {
    Text = [[
<Title:Regole dell'evento>
 Durante l'evento "Detective Fortunato", i Custodi possono utilizzare le formazioni preimpostate dal sistema contenenti Ryker per affrontare i livelli designati un numero illimitato di volte.
Durante i livelli dell'evento, i Risvegliatori nella Formazione squadra non possono essere modificati. 
<Title:Ricompense dell'evento>
 Dopo aver completato con successo la sfida del livello per la prima volta, puoi riscuotere le ricompense di prova nell'interfaccia dell'evento.]]
  },
  Activity_48855_ActivityName = {
    Text = "Fiore di Melma"
  },
  Activity_48855_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Fiore di Melma\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono Lily per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_48856_ActivityName = {
    Text = "Dama in Rosso"
  },
  Activity_48856_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Dama in Rosso\", i Custodi possono utilizzare la squadra preimpostata dal sistema contenente Sorel per affrontare i livelli specificati un numero illimitato di volte.\nI Risvegliatori nella Formazione squadra non possono essere modificati durante i livelli dell'evento.\n<Title:Ricompense dell'evento>\nDopo aver completato la sfida di un livello per la prima volta, è possibile riscuotere una ricompensa demo nell'interfaccia dell'evento."
  },
  Activity_49249_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_49249_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_49405_ActivityName = {
    Text = "Attività di Sblocco Sconto Evento Confessione"
  },
  Activity_49406_ActivityName = {
    Text = "Evento Affinità Raddoppiata"
  },
  Activity_51127_ActivityName = {
    Text = "Magia delle storie: copia di luce"
  },
  Activity_51127_ActivityPlot = {
    Text = "I compiti assegnati da Doll non sono mai semplici.\nAnche se lei ricorda ripetutamente a tutti di \"divertirsi\", come può il Custode non sentirsi nervoso quando porta un gruppo di Risvegliati fuori per la prima volta?\nMa ricordati di \"divertirti\", d'accordo."
  },
  Activity_51127_ActivityStageEndContent = {
    Text = "L'evento è terminato. Al momento è disponibile solo il \"Negozio di Copioni Magici\"."
  },
  Activity_51127_ActivityTips = {
    Text = "<Title:Panoramica dell'Evento>\n1. L'evento di gioco \"La Magia delle Storie\" è tornato a tempo limitato! I Custodi possono accedere al \"Negozio di copioni magici\" e alle \"Ricompense Obiettivi\" per ottenere nuovamente la Ruota del destino esclusiva dell'evento \"Magia del 35mm\" e l'avatar esclusivo dell'evento \"Con la Chiave d'Argento: Lily\"!\n2. Durante l'evento, \"Operazione Speciale: La Magia delle Storie\" sarà disponibile per l'accesso gratuito a tempo limitato.\n\n<Title:Durata dell'Evento>\n1. Dal 3 giugno, 9:00 al 17 giugno, 9:00 (GMT+8), tutti i contenuti nell'introduzione dell'evento saranno disponibili.\n2. Dal 17 giugno, 9:00 al 24 giugno, 9:00 (GMT+8), solo il \"Negozio di copioni magici\" e le \"Ricompense Obiettivi\" rimarranno accessibili; gli altri contenuti saranno terminati e non sarà possibile parteciparvi.\n\n<Title:Mistero del Copione>\n1. \"Mistero del Copione\" è composto da 9 livelli di materiali, con un livello sbloccato automaticamente ogni giorno. Dopo lo sblocco, è necessario completare il livello di Operazione Speciale precedente per affrontarlo.\n2. Ogni sfida consuma 60 punti Menofina. Le sfide completate con successo ricompensano con la valuta evento \"Ispirazione alla Deriva\" e materiali di coltivazione. Il completamento dei livelli di materiali in questo evento supporta la Ricostituzione.\n3. Puoi utilizzare il Supporto Alumni e \"Risonanza: Password del Regista\" per aiutarti a completare i livelli più facilmente.\n\n<Title:Bonus Ispirazione>\n1. I Custodi con specifici Risvegliatori o Ruote del destino (non richiesti nella Formazione squadra) ottengono bonus di drop aggiuntivi per \"Ispirazione alla Deriva\" nelle ricompense delle missioni di \"Mistero del Copione\" (inclusa la Ricostituzione). I bonus specifici sono i seguenti:\nRisvegliatore \"Lily\": Illuminare 0/1/2/3 e superiore, bonus 20%/30%/40%/50%\nRuota del destino SSR \"Grazia Attraverso il Dolore\": Accumulo 0/1/2/3 e superiore, bonus 20%/30%/40%/50%\nRuota del destino SR \"Magia del 35mm\": Accumulo 0/1/2/3 e superiore, bonus 20%/30%/40%/50%\n2. I \"Bonus Ispirazione\" di diversi Risvegliatori o Ruote del destino si accumulano.\n\n<Title:Risonanza: Password del Regista>\n1. I Custodi possono acquisire \"Cuore della Deduzione\" completando gli Obiettivi dell'evento.\n2. Consumando \"Cuore della Deduzione\" per attivare \"Risonanza: Password del Regista\" i Custodi diventano più forti nella Modalità Evento \"Mistero del Copione\" e \"Operazione Speciale: La Magia delle Storie,\" e vengono potenziate le ricompense di \"Ispirazione alla Deriva\" e Affinità ottenute dopo aver completato le sfide di \"Mistero del Copione\".\n\n<Title:Ricompense Obiettivi>\n1. Completare le missioni degli Obiettivi garantisce l'avatar esclusivo dell'evento \"Con la Chiave d'Argento: Lily,\" la valuta evento \"Ispirazione alla Deriva\" e Argento.\n2. Include 25 missioni: completare ogni livello di \"Mistero del Copione\" una volta, utilizzare ogni squadra di Reame per completare \"Mistero del Copione\" 1/2 volte, completare ogni Evento d'Indagine in \"Operazione Speciale: La Magia delle Storie\" una volta, e completare tutti gli Obiettivi dell'evento.\n\n<Title:Operazione Speciale>\n1. Durante l'evento, \"Operazione Speciale: La Magia delle Storie\" può essere sbloccata gratuitamente.\n2. In \"Operazione Speciale: La Magia delle Storie,\" i Custodi affronteranno le sfide utilizzando una configurazione di squadra speciale che include il preset della storia \"Lily.\"\n\n<Title:Compensazione Rinascita>\n1. I Custodi che hanno precedentemente sbloccato \"Operazione Speciale: La Magia delle Storie\" riceveranno una compensazione di \"Ispirazione alla Deriva\" *1000 quando la sbloccheranno nuovamente durante questo evento di Rinascita.\nI Custodi che hanno precedentemente ottenuto l'avatar esclusivo dell'evento \"Con la Chiave d'Argento: Lily\" convertiranno automaticamente le ricompense duplicate in \"Ispirazione alla Deriva\" *3000.\nI Custodi che hanno precedentemente ottenuto il materiale di attivazione della Risonanza \"Cuore della Deduzione\" convertiranno automaticamente ogni \"Cuore della Deduzione\" aggiuntivo ottenuto in \"Rosa dorata\" *5000.\n"
  },
  Activity_51127_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_51611_ActivityName = {
    Text = "La Magia del Narrare"
  },
  Activity_51611_ActivityTips = {
    Text = "<Title:Condizioni di Partecipazione>\nCompletare \"Operazione d'Indagine\" 2-9 (Normale) per partecipare.\n<Title:Evento d'Indagine>\nDurante il periodo dell'evento, un nuovo Evento d'Indagine di \"Magia delle Storie\" verrà lanciato ogni giorno. I Custodi potranno sbloccare e indagare senza consumare inventario. Dopo aver completato l'Evento d'Indagine, si potranno ottenere ricompense come Nucleo puro, Distintivo d'investigazione e Esperienza del Custode.\nAl termine dell'evento, i progressi d'indagine di \"Magia delle Storie\" verranno conservati. I Custodi potranno consumare D-gemma nel Registro Speciale per sbloccare le indagini non completate. Completare gli eventi d'indagine non terminati durante il periodo dell'evento garantirà comunque ricompense coerenti con quelle dell'evento.<Title:Ricompense a Tempo Limitato>\nDurante l'evento saranno disponibili ricompense a tempo limitato. I Custodi potranno ottenere Nucleo puro, Pietra filosofale e Argento dopo aver completato \"Magia delle Storie\" (modalità Normale) e i relativi eventi d'indagine! Le ricompense a tempo limitato sono disponibili solo durante il periodo dell'evento e non potranno essere completate o riscattate al termine dello stesso."
  },
  Activity_51888_ActivityName = {
    Text = "Profanazione"
  },
  Activity_51905_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_51905_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_52040_ActivityName = {
    Text = "Sacrificio abissale"
  },
  Activity_52040_ActivityPlot = {
    Text = [[
Sul riflesso dell'oceano profondo, il sogno del suo Re si dissolve, e il Regno Divino decade.
Ella emerge da sogni ancestrali, muovendo i passi tra le rovine di un futuro che crolla.
Interroga l'Abisso, ma l'Abisso tace.
Offre sacrifici all'Abisso, per udire soltanto la propria eco.]]
  },
  Activity_52040_ActivityStageEndContent = {
    Text = "L'evento è terminato. Al momento è disponibile solo \"Risposta dall'Abisso\"."
  },
  Activity_52040_ActivityTips = {
    Text = "<Title:Panoramica dell'evento>\n1. Durante l'evento, i Custodi possono raccogliere la valuta dell'evento attraverso le modalità a tempo limitato \"Emersione del Regno divino\", \"Decreto del Re\" e le \"Ricompense degli obiettivi\". La valuta dell'evento può essere utilizzata nella \"Risposta dell'Abisso\" per ottenere oggetti come ricompensa, tra cui l'esclusiva Ruota del destino SR dell'evento \"Richiamo del profondo\", la Pietra filosofale, il Nucleo puro e il Nucleo Luminoso.\n2. Durante l'evento, l'accesso a \"Paesaggio Onirico: Profanazione\" sarà completamente gratuito.\n\n<Title:Durata dell'evento>\n1. Dalle 9:00 del 17 giugno alle 9:00 del 1° luglio (GMT+8), tutti i contenuti dell'evento saranno disponibili.\n2. Dalle 9:00 del 1° luglio alle 9:00 dell'8 luglio (GMT+8), saranno disponibili solo la \"Risposta dell'Abisso\" e le \"Ricompense degli obiettivi\"; gli altri contenuti non saranno accessibili.\n\n<Title:Emersione del Regno divino>\n1. \"Emersione del Regno divino\" include 5 fasi, con una nuova fase che si sblocca ogni 2 giorni.\n2. Ogni sfida consuma 120 Menofina e completare con successo le sfide conferisce la valuta dell'evento \"Lacrime del Sacrificatore\", \"Sangue del Sacrificatore\" e \"Midollo del Sacrificatore\". Per raddoppiare le ricompense sono necessarie 240 Menofina; mentre le ricompense di missione raddoppiano, le ricompense di affinità rimangono invariate.\n3. Dopo aver completato al 100% le \"Ricompense degli obiettivi\", sbloccherai la funzione \"Rievocazione\" per le fasi superate. Ogni \"Rievocazione\" consuma 120 Menofina. Nota: non si ottiene affinità tramite la \"Rievocazione\".\n4. Puoi utilizzare l'aiuto degli Alumni e la \"Risonanza: Cerimonia abissale\" per facilitare il completamento delle fasi.\n\n<Title:Bonus offerta>\n1. Alcuni Risvegliatori o Ruote del destino (non è necessario schierarli) posseduti dai Custodi aumentano il tasso di ottenimento di \"Lacrime del Sacrificatore\", \"Sangue del Sacrificatore\" e \"Midollo del Sacrificatore\" in \"Emersione del Regno divino\" (inclusa la rievocazione). I bonus sono:\nRisvegliatore \"Miryam\": Illuminare 0/1/2/3+; Bonus 20%/30%/40%/50%\nRuota del destino SSR \"Potere devoto\": Potenziare 0/1/2/3+; Bonus 20%/30%/40%/50%\nRuota del destino SR \"Richiamo del profondo\": Potenziare 0/1/2/3+; Bonus 20%/30%/40%/50%\n2. I bonus provenienti da diversi Risvegliatori o Ruote del destino sono cumulabili.\n\n<Title:Risonanza: Cerimonia abissale>\n1. I Custodi possono ottenere il \"Cuore Devoto\" completando gli obiettivi dell'evento.\n2. Usare il \"Cuore Devoto\" per attivare la \"Risonanza: Cerimonia abissale\" conferisce i seguenti bonus:\n(1) Potenzia i Custodi in \"Emersione del Regno divino\" per facilitare le sfide.\n(2) Aumenta la valuta dell'evento ottenuta dalle sfide di \"Emersione del Regno divino\".\n(3) Sblocca la modalità di gioco dell'evento \"Decreto del Re\".\n\n<Title:Decreto del Re>\nL'attivazione della risonanza \"Prova del Sacrificio\" conferisce 60 \"Lacrime del Sacrificatore\" ogni ora, accumulabili fino a un massimo di 25 ore.\n\n<Title:Risposta dell'Abisso>\n1. La \"Risposta dell'Abisso\" presenta tre altari, che si sbloccano come segue:\n\"Altare delle Lacrime\": si apre alle 9:00 del 17 giugno.\n\"Altare del Sangue\": si apre alle 9:00 del 19 giugno.\n\"Altare delle Anime\": si apre alle 9:00 del 21 giugno.\n2. Ogni offerta consuma 500 \"Lacrime del Sacrificatore\"/\"Sangue del Sacrificatore\"/\"Midollo del Sacrificatore\" e conferisce cinque ricompense casuali dall'altare.\n3. Le ricompense di ciascun altare sono suddivise in \"Benedizioni del Regno divino\" e \"Ricompense ordinarie\". Reimposta permette di ripristinare le quantità di determinati oggetti:\n(1) Primi due ripristini: quando le \"Benedizioni del Regno divino\" sono esaurite, i Custodi possono scegliere di reimpostare, ripristinando le quantità di \"Benedizioni del Regno divino\" e \"Ricompense ordinarie\"; è possibile continuare a fare offerte finché non si esauriscono le \"Ricompense ordinarie\", dopodiché sarà necessario reimpostare per continuare a offrire.\n(2) Dal terzo ripristino in poi: al momento del ripristino vengono reintegrate solo le \"Ricompense ordinarie\", mentre le \"Benedizioni del Regno divino\" non lo sono.\n\n<Title:Paesaggio Onirico>\n1. \"Paesaggio Onirico\" è un nuovo tipo di operazione, che privilegia la narrazione testuale rispetto alle tipiche modalità di gioco della storia.\n2. In \"Paesaggio Onirico: Profanazione\", ti collegherai con lo spirito di Miryam per leggere i suoi ricordi, assistendo alle difficoltà della sua infanzia a Lemuria, ai suoi dubbi e alle sue lotte guidate dalla fede, e al suo cammino per diventare salvatrice e distruttrice...\n3. \"Paesaggio Onirico: Profanazione\" sarà gratuito durante l'evento. Nuovi eventi saranno disponibili ogni 2 giorni, e completarlo conferisce Argento e l'esclusiva Ruota del destino SR dell'evento \"Richiamo del profondo\" tra le ricompense degli obiettivi, disponibili solo durante l'evento.\n4. Al termine dell'evento, i progressi di \"Paesaggio Onirico: Profanazione\" saranno conservati. Se non sbloccato durante l'evento, potrà essere sbloccato dopo l'evento utilizzando 7 \"Punti di partenza della realtà\".\n5. Indipendentemente dal periodo dell'evento, completare \"Paesaggio Onirico: Profanazione\" conferisce un \"Posse: Sacrificio del Mare\".\n\n\n\n"
  },
  Activity_52040_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_53727_ActivityName = {
    Text = "Giorno del ritorno a scuola"
  },
  Activity_53727_ActivityTips = {
    Text = "<Title:Introduzione all'evento>\nLe missioni del \"Giorno del ritorno a scuola\" sono suddivise in 4 gruppi, che si sbloccano il 1°, 2°, 3° e 4° giorno dell'evento.\nI Custodi possono ottenere \"Invito ritorno a scuola\" completando le missioni del \"Giorno del ritorno a scuola\".\nUsando l'\"Invito ritorno a scuola\" i Custodi possono riscattare generose ricompense nel \"Negozio ritorno a scuola.\""
  },
  Activity_53728_ActivityName = {
    Text = "Aiuto per il cammino del pellegrino"
  },
  Activity_53728_ActivityTips = {
    Text = "<Title:Panoramica dell'evento>\n Durante l'evento \"Aiuto per il Cammino del Pellegrino\", i Custodi riceveranno ricompense doppie di Rosa dorata e materiali dopo aver completato \"Tempra delle Pozioni\", \"Residuo Caotico\", \"Residuo Abissale\", \"Residuo Sanguigno\", \"Residuo Cosmico\", \"Ammasso del Caos\", \"Rovine di Pohnpei\", \"Tana del Verme\" e \"Gola di Schwarzschild\". È possibile usufruire di un totale di 6 ricompense doppie al giorno.\nLe ricompense doppie non utilizzate durante la giornata verranno azzerate alle 9:00 (GMT+8) del giorno successivo. Custodi, ricordatevi di utilizzarle in tempo!"
  },
  Activity_53729_ActivityName = {
    Text = "Accesso ritorno a scuola"
  },
  Activity_53729_ActivityTips = {
    Text = [[
<Title:Panoramica dell'evento>
I Custodi possono riscattare la ricompensa di accesso giornaliero in "Back to School Report" dopo aver effettuato l'accesso ogni giorno.
Le ricompense verranno sbloccate in sequenza in base agli accessi cumulativi dei Custodi, e le ricompense di accesso giornaliero si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_53829_ActivityName = {
    Text = "Epistola alla Rosa"
  },
  Activity_53829_ActivityPlot = {
    Text = "Splendidi diamanti dorati, perle abbaglianti...\nInnumerevoli ornamenti stravaganti le davano l'illusione di essere un'imperatrice.\nOra, è determinata a preservare questa illusione per sempre."
  },
  Activity_53829_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente è disponibile solo la \"Celebrazione Dorata Rossa\"."
  },
  Activity_53829_ActivityTips = {
    Text = "<Title:Panoramica Evento>\n1. Durante l'evento, i Custodi possono raccogliere la valuta evento \"Ventagli dell'Uccello Spirito\" attraverso le modalità a tempo limitato \"Ricordi di Rosa\" e \"Ricompense Obiettivi\". I \"Ventagli dell'Uccello Spirito\" possono essere scambiati con generose ricompense nella \"Celebrazione Dorata\", tra cui la Ruota del destino SR esclusiva dell'evento \"Milioni di sguardi amorevoli\", Nucleo Puro, Nucleo di Lumen, Frammenti di Pietra Eterica, Cristalli Mimetici e altro.\n2. Durante l'evento, completare le missioni delle \"Ricompense Obiettivi\" concede l'avatar esclusivo dell'evento \"In Nome della Chiave d'Argento: Sorel\", la Ruota del destino SR esclusiva dell'evento \"Milioni di sguardi amorevoli\", Argento e abbondante valuta evento \"Ventagli dell'Uccello Spirito\".\n3. Durante l'evento, \"Rapporto Missione Speciale: Elegia della Rosa\" sarà accessibile gratuitamente.\n\n<Title:Durata Evento>\n1. Dalle 9:00 del 1° luglio alle 9:00 del 15 luglio (GMT+8), tutti i contenuti dell'evento sono disponibili.\n2. Dalle 9:00 del 15 luglio alle 9:00 del 22 luglio (GMT+8), solo \"Celebrazione Dorata\" e \"Ricompense Obiettivi\" restano disponibili; gli altri contenuti non sono più accessibili.\n\n<Title:Ricordi di Rosa>\n1. \"Ricordi di Rosa\" include 9 fasi, con una che si sblocca ogni giorno.\n2. Ogni sfida consuma 120 Menophin, fornendo diversi materiali insieme alla valuta evento \"Ventagli dell'Uccello Spirito\".\n3. Le fasi di questo evento sono fasi di combattimento diretto per materiali. Completarle consente la \"Ripetizione\"! Ogni \"Ripetizione\" consuma 120 Menophin.\n4. Nota: utilizzare la \"Ripetizione\" non concede Affinità.\n\n<Title:Potenziamento Ventagli>\n1. Possedere specifici Risvegliatori o Ruote del destino (non è necessario schierarli) può potenziare i drop di \"Ventagli dell'Uccello Spirito\" dalle fasi di \"Ricordi di Rosa\" (incluse le ripetizioni) come segue:\nRisvegliatore \"Sorel\": Illuminare 0/1/2/3+, potenziamento 20%/30%/40%/50%\nRuota del destino SSR \"In Nome della Rosa\": Livello Accumulo 0/1/2/3+, potenziamento 20%/30%/40%/50%\nRuota del destino SR \"Milioni di sguardi amorevoli\": Livello Accumulo 0/1/2/3+, potenziamento 20%/30%/40%/50%\n2. I Potenziamenti Ventagli di diversi Risvegliatori o Ruote del destino sono cumulativi.\n\n<Title:Rapporto Missione Speciale>\n1. Durante l'evento, i Custodi che hanno precedentemente sbloccato \"Rapporto Missione Speciale: Elegia della Rosa\" riceveranno una compensazione di 600 \"Ventagli dell'Uccello Spirito\" al momento del ri-blocco.\n2. In \"Elegia della Rosa\", i Custodi utilizzano una formazione speciale con il personaggio preimpostato della storia \"Sorel\" per le sfide."
  },
  Activity_53829_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_54375_ActivityName = {
    Text = "Tributo alla Rosa"
  },
  Activity_54375_ActivityPlot = {
    Text = "Signore e signori.\nLa dolce notte ha sollevato il suo sipario — preparate la vostra bevanda migliore.\nQuesta è una lunga storia. Concedeteci di narrarla con calma."
  },
  Activity_54375_ActivityTips = {
    Text = "<Title:Condizioni di partecipazione>\nCompleta l'\"Operazione\" 2-9 (Normale) per partecipare.\n<Title:Evento d'indagine>\nDurante il periodo dell'evento, ogni giorno verrà lanciato un nuovo evento d'indagine da \"Tributo alla rosa\". I Custodi possono sbloccare e indagare senza consumare inventario. Dopo aver completato l'evento d'indagine, si potranno ottenere ricompense come Nucleo puro, Distintivo d'investigazione ed Esperienza del Custode.\nAl termine dell'evento, i progressi dell'indagine di \"Tributo alla rosa\" verranno conservati, e i Custodi possono consumare D-gemme nelle Operazioni speciali per sbloccare le indagini non completate. Completare gli eventi d'indagine non conclusi durante il periodo dell'evento garantirà ricompense coerenti con quelle dell'evento.<Title:Ricompense a tempo limitato>\nDurante l'evento saranno disponibili ricompense a tempo limitato. I Custodi possono ottenere Nucleo puro, Pietra filosofale e Argento dopo aver completato \"Tributo alla rosa\" (modalità Normale) e gli eventi d'indagine di \"Tributo alla rosa\"! Le ricompense a tempo limitato sono disponibili solo durante il periodo dell'evento e non possono essere completate o riscattate dopo la fine dell'evento."
  },
  Activity_54402_ActivityName = {
    Text = "Paziente Dissociativo: Caos"
  },
  Activity_54402_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Paziente Dissociativo: Caos\", i Custodi possono utilizzare le squadre preimpostate dal sistema contenenti \"24\" per affrontare i livelli designati un numero illimitato di volte.\nQuando si giocano i livelli dell'evento, non è possibile apportare modifiche al Risvegliatore nella Formazione squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida di un livello per la prima volta, puoi riscuotere le ricompense demo dall'interfaccia dell'evento."
  },
  Activity_54403_ActivityName = {
    Text = "Chiave della Porta"
  },
  Activity_54403_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Chiave della Porta\", i Custodi possono utilizzare la squadra preimpostata dal sistema contenente Tawil per affrontare i livelli specificati un numero illimitato di volte.\nI Risvegliatori nella Formazione squadra non possono essere modificati durante i livelli dell'evento.\n<Title:Ricompense dell'evento>\nDopo aver completato la sfida di un livello per la prima volta, è possibile riscuotere una ricompensa demo nell'interfaccia dell'evento."
  },
  Activity_54404_ActivityName = {
    Text = "Vescovo Benevolo"
  },
  Activity_54404_ActivityTips = {
    Text = "<Title:Regole dell'evento>\n Durante l'evento \"Vescovo dei Balsami\", i Custodi possono utilizzare la formazione preimpostata dal sistema che include Salvador per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, il Risvegliatore nella Formazione squadra non può essere modificato. \n<Title:Ricompense dell'evento>\n Dopo aver completato la sfida del livello per la prima volta, puoi riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_54405_ActivityName = {
    Text = "Paziente Dissociativo: Ultra"
  },
  Activity_54405_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Paziente Dissociativo: Ultra\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono \"24\" per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscattare le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_54406_ActivityName = {
    Text = "Apostolo del mare"
  },
  Activity_54406_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Apostolo del mare\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono Miryam per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscattare le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_54407_ActivityName = {
    Text = "Artista Eterno"
  },
  Activity_54407_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Artista Eterno\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono Hameln per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscattare le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_54408_ActivityName = {
    Text = "Mietitrice di Anime"
  },
  Activity_54408_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Mietitrice di Anime\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono Helot-catena per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscattare le ricompense demo nell'interfaccia dell'evento."
  },
  Activity_54409_ActivityName = {
    Text = "Paziente Dissociativo: Aequor"
  },
  Activity_54409_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Paziente Dissociativo: Aequor\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono \"24\" per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, è possibile riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_54410_ActivityName = {
    Text = "Paziente Dissociativo: Caro"
  },
  Activity_54410_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Paziente Dissociativo: Caro\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono \"24\" per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_54411_ActivityName = {
    Text = "Cervello Corrotto"
  },
  Activity_54411_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Cervello Corrotto\", i Custodi possono utilizzare la squadra preimpostata dal sistema che include \"Doll: Inferno\" per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, è possibile riscattare le ricompense demo nell'interfaccia dell'evento."
  },
  Activity_54521_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_54521_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_54522_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_54522_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_54523_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_54523_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_54524_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_54524_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_54525_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_54525_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_54526_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_54526_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_54527_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_54527_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_54596_ActivityName = {
    Text = "Dono della Conoscenza"
  },
  Activity_54596_ActivityTips = {
    Text = "<Title:Panoramica dell'Evento>\n1. Dopo aver completato le missioni designate dell'evento, i Custodi possono riscattare generose ricompense tra cui Protoparadiso, Libro della Rotazione, Prototipo Orizzonte, Maestro del Ciclo, Nucleo di Rinascita, Nucleo di Riavvolgimento del Destino, nonché Risvegliatori in edizione limitata Eredità Sbiadita e Ruote del Destino, Risvegliatori in edizione limitata Regno Astrale e Ruote del Destino, oltre alla cornice avatar esclusiva dell'evento \"Matrice d'Argento\", potenziamenti di Esperienza del Custode e altre ricompense esclusive!\n2. Questo evento è disponibile permanentemente. Dopo aver completato tutte le missioni e riscattato tutte le ricompense, l'evento terminerà e non sarà più visualizzato dopo le 9:00 (GMT+8) del giorno successivo.\n\n<Title:Tributo Supremo>\n1. Completare le missioni designate dell'evento garantisce l'Effetto \"Tributo Supremo\", che accelera il guadagno di Esperienza del Custode, fino a un massimo del 100%. Quando più Effetti \"Tributo Supremo\" sono attivi contemporaneamente, viene applicato l'Effetto di accelerazione più alto.\n2. Quando si sblocca o si ottiene un Effetto \"Tributo Supremo\" di livello superiore, verrà immediatamente concessa Esperienza del Custode bonus in base al tasso di accelerazione e all'Esperienza del Custode totale attuale idonea all'accelerazione.\n3. Dopo aver sbloccato il \"Tributo Supremo\", ogni volta che il Custode guadagna Esperienza del Custode, verrà guadagnata anche Esperienza del Custode aggiuntiva corrispondente al tasso di accelerazione.\n4. Si prega di notare che l'Esperienza del Custode bonus dal \"Tributo Supremo\" non verrà conteggiata nell'Esperienza del Custode totale idonea all'accelerazione.\n5. Esperienza del Custode totale attuale idonea all'accelerazione: {s1}.\n6. Esperienza del Custode bonus cumulativa guadagnata dall'accelerazione: {s2} ({s3}%)."
  },
  Activity_55110_ActivityName = {
    Text = "Prima che la primavera appassisca"
  },
  Activity_55110_ActivityPlot = {
    Text = [[
Le risate delle ragazze echeggiano nel giardino prima che il fuoco divampi.
Soffermati su questo splendido passato, amico mio.
Ascolta le storie della primavera mai sfiorita, narrate sottovoce.]]
  },
  Activity_55110_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente, solo \"La Casa Fiorita di Colette\" è disponibile."
  },
  Activity_55110_ActivityTips = {
    Text = "<Title:Panoramica dell'Evento>\n1. Durante l'evento, i Custodi possono raccogliere tre tipi di \"Poesie\" tramite le modalità a tempo limitato \"Ricordi del Giardino\", \"Bacio della Musa\" e \"Ricompense Obiettivi\". Le Poesie possono essere scambiate con ricompense in oggetti presso \"La Serra di Colette\", inclusa la Ruota del destino SR esclusiva dell'evento \"Fiori e Poesie d'un Tempo\", Nucleo Puro, Nucleo Luminoso, Frammento di Pietra Eterica, Cristallo Mimetico, ecc.\n2. \"Registro Incarichi: Habitat delle Rose\" sarà accessibile gratuitamente durante l'evento.\n\n<Title:Durata dell'Evento>\n1. 15 luglio, 9:00 - 29 luglio, 9:00 (GMT+8): Tutti i contenuti dell'evento sono disponibili.\n2. 29 luglio, 9:00 - 5 agosto, 9:00 (GMT+8): Solo \"La Serra di Colette\" e \"Ricompense Obiettivi\" restano accessibili; gli altri contenuti terminano.\n\n<Title:Ricordi del Giardino>\n1. \"Ricordi del Giardino\" comprende 5 livelli, ciascuno sbloccato ogni 2 giorni.\n2. Ogni sfida consuma 120 Menophin. Le sfide superate con successo garantiscono le valute evento \"Poesie di Malinconia\", \"Poemi del Rimpianto\" e \"Poesie di Gioia\".\n3. Al completamento di un livello, viene sbloccata la funzione \"Replica\". Nota: la \"Replica\" non fornisce Affinità.\n4. L'assistenza degli Alumni e \"Risonanza: Elegia del Giardino\" possono aiutarti a superare i livelli più facilmente.\n5. Il secondo giorno dopo lo sblocco di un livello, viene sbloccata la Difficoltà Follia per quel livello. Il primo completamento della Difficoltà Follia garantisce ricompense sostanziose in valuta evento.\n6. Nota: la Difficoltà Follia non consuma Menophin, non può essere ripetuta e non vengono assegnate valute evento per le sfide successive al primo completamento.\n\n<Title:Bonus Poesie>\n1. I Custodi in possesso di determinati Risvegliatori o Ruote del destino (non è necessario schierarli) possono ottenere bonus aggiuntivi di \"Poesie di Malinconia\", \"Poemi del Rimpianto\" e \"Poesie di Gioia\" dalle ricompense dei livelli di \"Ricordi del Giardino\" (inclusa la modalità Replica). I bonus sono i seguenti:\nRisvegliatore \"Horla\": Illuminazione 0/1/2/3+, Bonus 20%/30%/40%/50%\nRuota del destino SSR \"L'Ultimo Verso\": Livello 0/1/2/3+, Bonus 20%/30%/40%/50%\nRuota del destino SR \"Fiori e Poesie d'un Tempo\": Livello 0/1/2/3+, Bonus 20%/30%/40%/50%\n2. I bonus di diversi Risvegliatori o Ruote del destino si accumulano.\n3. In particolare, le ricompense del primo completamento della Difficoltà Follia non sono influenzate dal Bonus Poesie.\n\n<Title:Risonanza: Elegia del Giardino>\n1. I Custodi possono ottenere \"Cuore di Cenere\" completando gli obiettivi dell'evento.\n2. Consuma \"Cuore di Cenere\" per attivare \"Risonanza: Elegia del Giardino\" e ottenere i seguenti bonus:\n(1) Rende i Custodi più forti in \"Ricordi del Giardino\", facilitando le sfide.\n(2) Aumenta le ricompense in valuta evento ottenute dalle sfide di \"Ricordi del Giardino\".\n(3) Sblocca la modalità evento \"Bacio della Musa\".\n\n<Title:Bacio della Musa>\nDopo aver attivato \"Risonanza: Tutto Fiorisce\", ottieni automaticamente 60 \"Poesie di Malinconia\" ogni ora, fino a un massimo di 25 ore.\nDopo aver attivato \"Risonanza: Scambia Poesia per Fiore\", \"Bacio della Musa\" genererà anche 60 \"Poemi del Rimpianto\" ogni ora.\n\n<Title:La Serra di Colette>\n1. \"La Serra di Colette\" dispone di tre giardini, con apertura come segue:\n\"Giardino degli Iris\": Apre alle 9:00 del 15 luglio.\n\"Aiuola di Platycodon\": Apre alle 9:00 del 17 luglio.\n\"Giardino delle Rose\": Apre alle 9:00 del 19 luglio.\n2. Ogni scambio consuma 1000 \"Poesie di Malinconia\"/\"Poemi del Rimpianto\"/\"Poesie di Gioia\", garantendo cinque ricompense in oggetti casuali dal giardino.\n3. Le ricompense in oggetti di ciascun giardino sono suddivise in \"Oggetti Speciali\" e \"Oggetti Comuni\". Il ripristino riporta la quantità residua degli oggetti speciali al massimo; le regole sono le seguenti:\n(1) Primi 2 ripristini: Quando non rimangono \"Oggetti Speciali\", i Custodi possono scegliere di ripristinare, riportando le quantità residue sia degli \"Oggetti Speciali\" sia degli \"Oggetti Comuni\" al massimo; i Custodi possono anche continuare a scambiare. Quando non rimangono \"Oggetti Comuni\", è necessario un ripristino per continuare a scambiare.\n(2) Dal 3° ripristino in poi: Il ripristino è possibile solo quando non rimangono \"Oggetti Comuni\", e riporta al massimo solo gli \"Oggetti Comuni\"; gli \"Oggetti Speciali\" non vengono ripristinati.\n4. Il 5 agosto alle 9:00 (GMT+8), le \"Poesie\" non scambiate verranno convertite in 5000 \"Buoni Rosa\" ogni 200 Poesie, riscuotibili tramite posta di gioco.\n\n<Title:Registro Incarichi>\n1. \"Registro Incarichi: Habitat delle Rose\" sarà accessibile gratuitamente durante l'evento. Un nuovo evento viene lanciato ogni 2 giorni. Completare \"Registro Incarichi: Habitat delle Rose\" garantisce Argento, la Ruota del destino SR esclusiva dell'evento \"Fiori e Poesie d'un Tempo\", ecc., nelle Ricompense Obiettivi. Le ricompense degli obiettivi sono accessibili solo durante l'evento e non possono essere completate o riscattate al termine dello stesso.\n2. Al termine dell'evento, i progressi d'indagine di \"Registro Incarichi: Habitat delle Rose\" vengono conservati. Se \"Registro Incarichi: Habitat delle Rose\" non viene sbloccato durante l'evento, potrà comunque essere sbloccato successivamente consumando 7 \"Soglia della Realtà\".\n3. Indipendentemente dalla durata dell'evento, completare \"Registro Incarichi: Habitat delle Rose\" garantisce \"Compagnia: Verso di Primavera\""
  },
  Activity_55110_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_55457_ActivityName = {
    Text = "Fissione Serena"
  },
  Activity_56427_ActivityName = {
    Text = "Pastore di Anime: Replica"
  },
  Activity_56427_ActivityPlot = {
    Text = "Egli ha sofferto per te, ha portato le tue calamità.\nPer la sua carne, sei stato guarito;\nPer la sua vita, sei stato perdonato"
  },
  Activity_56427_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente è disponibile solo la \"Vendita di beneficenza della Chiesa\"."
  },
  Activity_56427_ActivityTips = {
    Text = "<Title:Panoramica dell'Evento>\n1. Durante l'evento, i Custodi possono partecipare alle attività a tempo limitato \"Sentiero della Chiesa\", \"Benevolenza Civica\" e \"Ricompense Obiettivi\" per raccogliere la valuta evento \"Buoni di Beneficenza\". I \"Buoni di Beneficenza\" possono essere scambiati con oggetti casuali al \"Bazar di beneficenza della Chiesa\", tra cui l'esclusiva Ruota del destino SR dell'evento \"Uomo nello specchio\", Nucleo Puro, Nucleo di Lumen, ecc.\n2. Durante l'evento, \"Registro Speciale: Il Colore del Sangue\" sarà ad accesso gratuito. Completare gli obiettivi dell'evento garantirà inoltre l'avatar esclusivo \"In Nome della Chiave d'Argento: Salvador\"!\n\n<Title:Durata dell'Evento>\n1. Dalle 9:00 del 26 agosto alle 9:00 del 9 settembre (GMT+8), tutti i contenuti dell'evento saranno disponibili.\n2. Dalle 9:00 del 9 settembre alle 9:00 del 16 settembre (GMT+8), rimarranno disponibili solo il \"Bazar di beneficenza della Chiesa\" e le \"Ricompense Obiettivi\", mentre gli altri contenuti termineranno e non saranno più accessibili.\n\n<Title:Sentiero della Chiesa>\n1. Il \"Sentiero della Chiesa\" è composto da 5 livelli; uno si sblocca ogni 2 giorni.\n2. Ogni sfida consuma 120 punti di Menophin. Completare con successo una sfida garantirà \"Buoni di Beneficenza\".\n3. Dopo aver superato un livello, si sblocca la funzione \"Replica\" per quel livello. Nota: utilizzare la funzione \"Replica\" non farà guadagnare Affinità.\n4. È possibile utilizzare il supporto degli Alumni e \"Risonanza: Bivio dell'anima\" per completare i livelli più facilmente.\n\n<Title:Bonus Bagliore>\n1. Sotto l'influenza del \"Bagliore dell'Anima\", i Custodi che possiedono specifici Risvegliatori o Ruote del destino (non è necessario schierarli) possono ricevere bonus aggiuntivi ai drop di \"Buoni di Beneficenza\" dalle ricompense dei livelli del \"Sentiero della Chiesa\" (inclusa la Replica). I bonus specifici sono i seguenti:\nRisvegliatore \"Salvador\": Livello di Illuminazione 0/1/2/3 e oltre, bonus del 20%/30%/40%/50%.\nRuota del destino SSR \"Tavola delle Scritture\": Accumulo 0/1/2/3 e oltre, bonus del 20%/30%/40%/50%.\nRuota del destino SR \"Uomo nello specchio\": Accumulo 0/1/2/3 e oltre, bonus del 20%/30%/40%/50%.\n2. Il \"Bonus Bagliore\" di diversi Risvegliatori o Ruote del destino è cumulativo.\n3. Da notare che la ricompensa per il primo completamento della sfida a Difficoltà Follia non sarà influenzata dal \"Bonus Bagliore\".\n\n<Title:Risonanza: Bivio dell'anima>\n1. I Custodi possono ottenere \"Cuore Penitente\" completando gli obiettivi dell'evento.\n2. Utilizzare il \"Cuore Penitente\" per attivare \"Risonanza: Bivio dell'anima\" e ottenere i seguenti bonus:\n(1) Rendere i Custodi più forti nelle attività evento \"Sentiero della Chiesa\" e \"Registro Speciale: Il Colore del Sangue\" per affrontare le sfide più facilmente.\n(2) Aumentare l'Affinità ottenuta dopo aver completato le sfide del \"Sentiero della Chiesa\".\n(3) Attivare l'attività evento \"Benevolenza Civica\".\n\n<Title:Benevolenza Civica>\n1. Dopo aver attivato la risonanza \"Metodo Semplice\", riceverai automaticamente 60 \"Buoni di Beneficenza\" all'ora, con un accumulo massimo di 25 ore.\n2. Dopo aver attivato la risonanza \"Espiazione, Espiazione\", riceverai inoltre 1800 Certificati Rosa all'ora.\n\n<Title:Bazar di beneficenza della Chiesa>\n1. Il \"Bazar di beneficenza della Chiesa\" dispone di tre negozi che aprono nei seguenti orari:\n\"La Bottega della Signora Gray\": Apre alle 9:00 del 26 agosto.\n\"Il Meraviglioso Bazar del Grande John\": Apre alle 9:00 del 29 agosto.\n\"Saldi di Smith\": Apre alle 9:00 del 1° settembre.\n2. Ogni scambio consumerà 1000 \"Buoni di Beneficenza\" e garantirà casualmente cinque oggetti dal negozio.\n3. Le ricompense di ogni negozio sono suddivise in \"Oggetti Speciali\" e \"Oggetti Comuni\". Le regole di ripristino sono:\n(1) Primi 2 ripristini: Quando gli \"Oggetti Speciali\" sono esauriti, i Custodi possono scegliere di ripristinare, rifornendo sia gli \"Oggetti Speciali\" che gli \"Oggetti Comuni\". È anche possibile continuare a scambiare; una volta esauriti gli \"Oggetti Comuni\", sarà necessario un ripristino per proseguire.\n(2) Dal 3° ripristino in poi: Il ripristino è consentito solo quando gli \"Oggetti Comuni\" sono esauriti. Verranno riforniti solo gli \"Oggetti Comuni\"; gli \"Oggetti Speciali\" non saranno più ripristinati.\n4. Dopo le 9:00 (GMT+8) del 16 settembre, i \"Buoni di Beneficenza\" rimanenti verranno riciclati al tasso di 5000 Certificati Rosa ogni 200 buoni. Controlla la posta per i dettagli.\n\n<Title:Registro Speciale>\n1. \"Registro Speciale: Il Colore del Sangue\" sarà gratuito durante l'evento.\n2. Al termine dell'evento, i progressi dell'indagine di \"Registro Speciale: Il Colore del Sangue\" saranno conservati. Se non viene sbloccato durante l'evento, potrà essere sbloccato successivamente consumando 7 \"Soglia della Realtà\".\n3. Sia durante che dopo l'evento, completare \"Registro Speciale: Il Colore del Sangue\" garantirà \"Seguito: Alba del Miracolo\".\n\n<Title:Compensazione per la Ristampa>\n1. I Custodi che avevano precedentemente sbloccato \"Registro Speciale: Il Colore del Sangue\" riceveranno 700 \"Buoni di Beneficenza\" come compensazione per averlo sbloccato nuovamente durante questa ristampa.\n2. I Custodi che avevano precedentemente ottenuto l'avatar esclusivo dell'evento \"In Nome della Chiave d'Argento: Salvador\" riceveranno 2000 \"Buoni di Beneficenza\" come compensazione se ottenuto nuovamente.\n3. I Custodi che avevano precedentemente ottenuto il materiale di attivazione \"Cuore Penitente\" riceveranno 5000 Certificati Rosa per ogni \"Cuore Penitente\" in eccesso ottenuto.\n"
  },
  Activity_56427_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_56428_ActivityName = {
    Text = "Sacrificio Abissale: Replica"
  },
  Activity_56428_ActivityPlot = {
    Text = [[
Sul riflesso dell'oceano profondo, il sogno del suo Re si dissolve, e il Regno Divino decade.
Ella emerge da sogni ancestrali, muovendo i passi tra le rovine di un futuro che crolla.
Interroga l'Abisso, ma l'Abisso tace.
Offre sacrifici all'Abisso, per udire soltanto la propria eco.]]
  },
  Activity_56428_ActivityStageEndContent = {
    Text = "L'evento è terminato. Al momento è disponibile solo \"Risposta dall'Abisso\"."
  },
  Activity_56428_ActivityTips = {
    Text = "<Title:Panoramica dell'evento>\n1. Durante il periodo dell'evento, i Custodi possono raccogliere la valuta dell'evento attraverso la modalità a tempo limitato \"Rinascita Divina\", \"Decreto del Sovrano\" e le \"Ricompense obiettivo\". La valuta dell'evento può essere usata ne \"L'Abisso Risponde\" per effettuare offerte e ottenere ricompense, tra cui la Ruota del destino SR a tempo limitato \"Chiamata del Mare Profondo\", Pietra filosofale, Nucleo puro, Nucleo Etereo e altro ancora.\n2. Durante l'evento, \"Paesaggio Onirico: Profanazione\" sarà disponibile gratuitamente. Completare gli obiettivi dell'evento conferirà inoltre l'avatar a tempo limitato \"Con la Chiave d'Argento: Miryam\"!\n\n<Title:Orario dell'evento>\n1. Dal 4 novembre alle 9:00 al 18 novembre alle 9:00 (GMT+8), tutti i contenuti dell'evento sono disponibili per la partecipazione.\n2. Dal 18 novembre alle 9:00 al 25 novembre alle 9:00 (GMT+8), rimarranno solo \"L'Abisso Risponde\" e le \"Ricompense obiettivo\"; gli altri contenuti saranno terminati e non sarà possibile parteciparvi.\n\n<Title:Rinascita Divina>\n1. \"Rinascita Divina\" è composta da 5 livelli, con 1 livello che si apre automaticamente ogni 2 giorni.\n2. Ciascuna sfida consumerà 120 Menofina, e le sfide completate con successo conferiranno valuta dell'evento.\n3. Dopo aver completato un livello, verrà sbloccata la funzione \"Ricostituzione\" per quel livello. Nota: l'uso della funzione \"Ricostituzione\" non conferirà Affinità.\n4. Puoi usare il supporto dell'Associazione degli Alumni e \"Risonanza: Offerta Abissale\" per completare i livelli più facilmente.\n\n<Title:Grazia Sacrificale>\n1. I Custodi con determinati Risvegliatori o Ruote del destino (non è necessario che siano nella formazione) possono ottenere bonus aggiuntivi di rilascio per \"Lacrime del Sacrificatore\", \"Sangue del Sacrificatore\" e \"Midollo del Sacrificatore\" nelle ricompense per le missioni di livello di \"Rinascita Divina\" (inclusa la Ricostituzione), con i seguenti bonus:\nRisvegliatore \"Miryam\": Illuminare 0/1/2/3 e superiore, bonus 20%/30%/40%/50%\nRuota del destino SSR \"Potere dei devoti\": Ascensione 0/1/2/3 e superiore, bonus 20%/30%/40%/50%\nRuota del destino SR \"Chiamata del Mare Profondo\": Ascensione 0/1/2/3 e superiore, bonus 20%/30%/40%/50%\n2. La \"Grazia Sacrificale\" di diversi Risvegliatori o Ruote del destino verrà calcolata cumulativamente.\n3. In particolare, la ricompensa per il primo completamento della sfida a Difficoltà Follia non sarà influenzata da \"Grazia Sacrificale\".\n\n<Title:Risonanza: Offerta Abissale>\n1. I Custodi possono ottenere \"Cuore della Devozione\" completando gli obiettivi dell'evento.\n2. Consumare \"Cuore della Devozione\" attiva \"Risonanza: Offerta Abissale\", permettendo di ottenere i seguenti benefici:\n(1) Rende i Custodi più forti nella modalità dell'evento \"Rinascita Divina\", rendendo le sfide più facili.\n(2) Aumenta la valuta dell'evento ottenuta dopo aver completato le sfide di \"Rinascita Divina\".\n(3) Attiva la modalità dell'evento \"Decreto del Sovrano\".\n\n<Title:Decreto del Sovrano>\nDopo aver attivato la risonanza \"Prova del Sacrificio\", riceverai automaticamente 60 \"Lacrime del Sacrificatore\" all'ora, con un accumulo massimo di 25 ore.\n\n<Title:L'Abisso Risponde>\n1. \"L'Abisso Risponde\" possiede tre altari, con i seguenti orari di apertura:\n\"Altare delle Lacrime\": 4 novembre alle 9:00 ~ 25 novembre alle 9:00.\n\"Altare del Sangue\": 6 novembre alle 9:00 ~ 25 novembre alle 9:00.\n\"Altare delle Anime\": 8 novembre alle 9:00 ~ 25 novembre alle 9:00.\n2. Ciascuna offerta consumerà 1000 \"Lacrime del Sacrificatore\"/\"Sangue del Sacrificatore\"/\"Midollo del Sacrificatore\", assegnando casualmente cinque ricompense dall'altare.\n3. Le ricompense di ciascun altare sono categorizzate in \"Oggetti Speciali\" e \"Oggetti comuni\". Al ripristino, puoi riportare la quantità rimanente delle ricompense designate al limite massimo, con le seguenti regole specifiche:\n(1) Per i primi 2 ripristini: Quando gli \"Oggetti Speciali\" non hanno più quantità disponibile, i Custodi possono scegliere di ripristinare, reimpostando le quantità rimanenti di \"Oggetti Speciali\" e \"Oggetti comuni\" al limite massimo; possono anche scegliere di continuare a offrire oggetti. Quando anche gli \"Oggetti comuni\" hanno esaurito la quantità rimanente, è necessario un ripristino per continuare a offrire oggetti.\n(2) A partire dal 3° ripristino: Un ripristino può essere eseguito solo quando gli \"Oggetti comuni\" non hanno più quantità disponibile, riportando la quantità rimanente degli \"Oggetti comuni\" al limite massimo, e gli \"Oggetti Speciali\" non verranno più ripristinati.\n\n<Title:Paesaggio Onirico>\n1. Durante l'evento, \"Paesaggio Onirico: Profanazione\" sarà disponibile gratuitamente.\n2. Al termine dell'evento, i progressi dell'operazione per \"Paesaggio Onirico: Profanazione\" saranno conservati. Se \"Paesaggio Onirico: Profanazione\" non è stato sbloccato durante l'evento, potrà comunque essere sbloccato dopo l'evento consumando \"Punto di partenza della realtà\" *7.\n3. Indipendentemente dal fatto che sia durante l'evento o meno, completare \"Paesaggio Onirico: Profanazione\" conferirà \"Posse: Festival delle maree\".\n\n<Title:Compensazione della replica>\n1. I Custodi che avevano precedentemente sbloccato \"Paesaggio Onirico: Profanazione\" riceveranno un compenso di \"Lacrime del Sacrificatore\" *700 sbloccandolo nuovamente durante questa replica dell'evento.\n2. Per i Custodi che avevano precedentemente ottenuto l'avatar a tempo limitato \"Con la Chiave d'Argento: Miryam\", riottenendolo verrà automaticamente convertito in \"Lacrime del Sacrificatore\" *2000.\n3. Per i Custodi che avevano precedentemente ottenuto il materiale di attivazione della risonanza \"Cuore della Devozione\", ciascun \"Cuore della Devozione\" aggiuntivo verrà automaticamente convertito in \"Rosa dorata\" *5000.\n"
  },
  Activity_56428_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_56429_ActivityName = {
    Text = "A un passo di distanza"
  },
  Activity_56429_ActivityPlot = {
    Text = "Lei resta sempre un passo avanti rispetto al mondo.\nUn passo, due passi — le sue impronte illuminano il sentiero per tutti.\nEppure gli stolti dimenticano troppo facilmente:\nLa distanza tra genio e follia\nè di appena mezzo passo."
  },
  Activity_56429_ActivityStageEndContent = {
    Text = "L'evento è terminato; attualmente è possibile partecipare solo a \"Insegnamento del Mentore\"."
  },
  Activity_56429_ActivityTips = {
    Text = "<Title:Panoramica dell'Evento>\nDurante l'evento, i Custodi possono raccogliere la valuta evento \"Parti di Bambola\" attraverso la modalità a tempo limitato \"Porta dell'Oblio\" e le \"Ricompense Obiettivi\". Le \"Parti di Bambola\" possono essere scambiate con ricompense negli \"Insegnamenti del Mentore\", tra cui la Ruota del destino SR limitata all'evento \"Bastone del Pastore\", Nucleo di Lumen, Nucleo Puro, Frammenti di Pietra del Saggio, Cristallo Mimetico, ecc.\n\n<Title:Porta dell'Oblio>\n1. La \"Porta dell'Oblio\" contiene 9 livelli di materiali con battaglie dirette, senza necessità di esplorazione, e 1 livello si sblocca ogni giorno.\n2. Ogni sfida consumerà 120 Menophin e, in caso di successo, garantirà materiali di coltivazione e valuta evento.\n3. Dopo aver completato un livello, si sblocca la funzione \"Rievocazione\" per quel livello. Nota: utilizzare la \"Rievocazione\" non garantisce Affinità.\n4. È possibile utilizzare l'assistenza degli Alumni per facilitare il completamento dei livelli.\n\n<Title:Bonus Parti di Bambola>\n1. I Custodi che possiedono specifici Risvegliatori o Ruote del destino (non è necessario schierarli) possono ottenere bonus di drop aggiuntivi per le \"Parti di Bambola\" nelle missioni dei livelli della \"Porta dell'Oblio\" (inclusa la rievocazione), come segue:\nRisvegliatore «Doll: Inferno»: Illuminazione 0/1/2/3 e oltre, Bonus 20%/30%/40%/50%\nRuota del destino SSR \"Marionetta dell'Oblio\": Stratificazione 0/1/2/3 e oltre, Bonus 20%/30%/40%/50%\nRuota del destino SR \"Bastone del Pastore\": Stratificazione 0/1/2/3 e oltre, Bonus 20%/30%/40%/50%\n2. I bonus provenienti da diversi Risvegliatori o Ruote del destino per le \"Parti di Bambola\" sono cumulativi.\n3. Nota: la ricompensa per il primo completamento della Difficoltà Follia non è influenzata dai bonus sopra indicati.\n\n<Title:Insegnamenti del Mentore>\n1. Ogni \"Scambio Parti\" consuma 750 \"Parti di Bambola\", ricevendo casualmente cinque ricompense dagli \"Insegnamenti del Mentore\".\n2. Le ricompense degli \"Insegnamenti del Mentore\" sono suddivise in \"Oggetti Speciali\" e \"Oggetti Normali\". Al ripristino, la quantità residua delle ricompense degli oggetti speciali può essere ripristinata al massimo, con le seguenti regole:\n(1) Primi 5 ripristini: quando gli \"Oggetti Speciali\" non hanno quantità residua, i Custodi possono scegliere di ripristinare, il che riporta sia la quantità degli oggetti \"Speciali\" che \"Normali\" al massimo; in alternativa, possono continuare a scambiare finché non restano più \"Oggetti Normali\", a quel punto il ripristino è obbligatorio per proseguire con gli scambi.\n(2) Dal 6° ripristino in poi: il ripristino può avvenire solo quando gli \"Oggetti Normali\" non hanno quantità residua, e ripristinerà solo la loro quantità al massimo, mentre gli \"Oggetti Speciali\" non verranno ripristinati.\n\n<Title:Durata dell'Evento>\n1. Dal 17 febbraio, ore 9:00 al 3 marzo, ore 9:00 (GMT+8), tutti i contenuti della panoramica dell'evento sono disponibili.\n2. Dal 3 marzo, ore 9:00 al 10 marzo, ore 9:00 (GMT+8), solo gli \"Insegnamenti del Mentore\" e le \"Ricompense Obiettivi\" sono disponibili; tutti gli altri contenuti sono terminati e non accessibili.\n3. Dopo il 10 marzo, ore 9:00 (GMT+8), le \"Parti di Bambola\" rimanenti verranno riciclate con un rapporto di \"40 Scrip della Rosa per scambio\". Custodi, assicuratevi di controllare la vostra posta."
  },
  Activity_56429_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_56430_ActivityName = {
    Text = "Sinfonia Invisibile"
  },
  Activity_56430_ActivityPlot = {
    Text = "La sinfonia è l'arte dell'intreccio; i percorsi di diversi strumenti si intrecciano in un motivo elaborato.\nNella sua tela, ogni nota svolge il proprio ruolo.\nAscolta, una sinfonia senza pari sta per iniziare."
  },
  Activity_56430_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente è disponibile solo il \"Palazzo del Sonno\"."
  },
  Activity_56430_ActivityTips = {
    Text = "<Title:Panoramica Evento>\n1. Durante l'evento, i Custodi possono raccogliere la valuta evento \"Sonata dell'Euforia\" attraverso la modalità a tempo limitato \"Suono Risonante\" e le \"Ricompense Obiettivi\". La \"Sonata dell'Euforia\" può essere scambiata per generose ricompense nel \"Palazzo dei Sogni\", tra cui l'esclusiva SR Ruota del destino dell'evento \"Esibizione Infinita\", Nucleo puro, Nucleo di Lumen, Frammenti di Pietra del Saggio e Cristalli Mimetici.\n2. Durante l'evento, completando le missioni delle \"Ricompense Obiettivi\" si otterranno l'avatar esclusivo dell'evento \"In Nome della Chiave d'Argento: Hameln\", l'esclusiva SR Ruota del destino dell'evento \"Esibizione Infinita\", Argento e una grande quantità di valuta evento \"Sonata dell'Euforia\".\n\n<Title:Durata Evento>\n1. Dal 9 settembre, ore 9:00 al 23 settembre, ore 9:00 (GMT+8), tutti i contenuti dell'evento saranno disponibili per la partecipazione.\n2. Dal 23 settembre, ore 9:00 al 30 settembre, ore 9:00 (GMT+8), solo il \"Palazzo dei Sogni\" e le \"Ricompense Obiettivi\" rimarranno attivi; gli altri contenuti non saranno più disponibili.\n\n<Title:Suono Risonante>\n1. \"Suono Risonante\" è composto da 9 livelli, con un livello che si sblocca automaticamente ogni giorno.\n2. Ogni sfida consuma 120 Menofina. Oltre a ottenere diversi materiali sfidando livelli differenti, i partecipanti riceveranno anche la valuta evento \"Sonata dell'Euforia\".\n3. I livelli dell'evento sono livelli materiali di combattimento diretto e possono essere ripetuti dopo il completamento! Ogni \"Ripeti\" consuma 120 Menofina.\n4. Nota: quando si utilizza la funzione \"Ripeti\", non è possibile ottenere Affinità.\n\n<Title:Bonus Sonata>\n1. I Custodi in possesso di specifici Risvegliati o Ruote del destino (non è necessario che siano schierati) possono ottenere drop aggiuntivi di \"Sonata dell'Euforia\" nelle ricompense missione dei livelli di \"Suono Risonante\" (incluse le ripetizioni). I bonus specifici sono i seguenti:\nRisvegliato \"Hameln\": Illuminare 0/1/2/3 e oltre, bonus 20%/30%/40%/50%\nSSR Ruota del destino \"Requiem Eterno\": Accumulo 0/1/2/3 e oltre, bonus 20%/30%/40%/50%\nSR Ruota del destino \"Esibizione Infinita\": Accumulo 0/1/2/3 e oltre, bonus 20%/30%/40%/50%\n2. Il \"Bonus Sonata\" da diversi Risvegliati o Ruote del destino verrà calcolato in modo cumulativo.\n3. In particolare, la ricompensa per il primo completamento della Difficoltà Follia non sarà influenzata dal \"Bonus Sonata\".\n\n<Title:Palazzo dei Sogni>\n1. Il \"Palazzo dei Sogni\" è aperto solo dal 9 settembre, ore 9:00 al 30 settembre, ore 9:00 (GMT+8).\n2. Dopo il 30 settembre, ore 9:00 (GMT+8), le \"Sonate dell'Euforia\" rimanenti non scambiate verranno recuperate al tasso di \"Certificati Rosa *40\" per scambio. I Custodi sono pregati di controllare la propria posta."
  },
  Activity_56430_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_56431_ActivityName = {
    Text = "Le Stelle Sono Allineate"
  },
  Activity_56431_ActivityPlot = {
    Text = "L'ora dell'Allineamento stellare si avvicina, il movimento nel suo petto sembra un rullare di tamburi.\nGli oscuri incubi che l'hanno tormentata per anni culminano nella fine in lacrime di innumerevoli seguaci.\nDalla Sua@1 oscurità@2, il grande@3 fa il suo Arrivo nel mondo."
  },
  Activity_56431_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente è disponibile solo \"Schiusa del Sacro Embrione\"."
  },
  Activity_56431_ActivityTips = {
    Text = "<Title:Panoramica Evento>\n1. Durante l'evento, i Custodi possono raccogliere tre tipi di \"Embrioni\" attraverso la modalità a tempo limitato \"Grembo Oscuro\" e le \"Ricompense Obiettivi\". Gli \"Embrioni\" possono essere scambiati per ricompense nella \"Schiusa dell'embrione sacro\", tra cui l'esclusiva SR Ruota del destino dell'evento \"Sonno Sotto il Ghiacciaio\", Nucleo puro, Nucleo di Lumen, Frammenti di Pietra Eterica, Cristalli Mimetici, ecc.\n2. Durante l'evento, completando le missioni delle \"Ricompense Obiettivi\" si otterranno l'avatar esclusivo dell'evento \"In Nome della Chiave d'Argento: Goliath\", l'esclusiva SR Ruota del destino dell'evento \"Sonno Sotto il Ghiacciaio\" e numerosi \"Embrioni\".\n\n<Title:Durata Evento>\n1. Dal 29 luglio, ore 9:00 al 12 agosto, ore 9:00 (GMT+8), tutti i contenuti dell'evento saranno disponibili.\n2. Dal 12 agosto, ore 9:00 al 19 agosto, ore 9:00 (GMT+8), solo la \"Schiusa dell'embrione sacro\" e le \"Ricompense Obiettivi\" saranno disponibili; gli altri contenuti termineranno e non saranno più accessibili.\n\n<Title:Grembo Oscuro>\n1. Il \"Grembo Oscuro\" è composto da 7 livelli, con un livello che si sblocca ogni giorno.\n2. Ogni tentativo consumerà 120 Menofina. Le sfide completate con successo frutteranno le valute evento \"Embrione Inconsapevole\", \"Embrione Senza Desiderio\" ed \"Embrione Insaziabile\".\n3. Dopo aver completato un livello, la funzione \"Ripeti\" per quel livello si sblocca. Nota: utilizzare \"Ripeti\" non concede Affinità.\n4. È possibile utilizzare l'assistenza degli Alumni per completare i livelli più facilmente.\n5. Dopo aver completato qualsiasi difficoltà, la Difficoltà Follia per quel livello si sblocca. Completare la Difficoltà Follia per la prima volta garantisce una quantità sostanziosa di valuta evento.\n6. Nota: la Difficoltà Follia non consuma Menofina, non può essere ripetuta, e completarla nuovamente dopo la prima volta non concederà valuta evento aggiuntiva.\n\n<Title:Bonus Embrioni>\n1. I Custodi in possesso di specifici Risvegliati o Ruote del destino (non è necessario che siano schierati) possono ottenere bonus di drop aggiuntivi per \"Embrione Inconsapevole\", \"Embrione Senza Desiderio\" ed \"Embrione Insaziabile\" dalle ricompense dei livelli del \"Grembo Oscuro\" (incluse le ripetizioni), come segue:\nRisvegliato \"Murphy\": Illuminare 0/1/2/3 e oltre, bonus 20%/30%/40%/50%\nSSR Ruota del destino \"Nascita Celata\": Accumulo 0/1/2/3 e oltre, bonus 20%/30%/40%/50%\nSR Ruota del destino \"Sonno Sotto il Ghiacciaio\": Accumulo 0/1/2/3 e oltre, bonus 20%/30%/40%/50%\n2. I bonus da diversi Risvegliati o Ruote del destino si accumulano.\n3. Da notare che le ricompense per il primo completamento della Difficoltà Follia non sono influenzate dai \"Bonus Embrioni\".\n\n<Title:Schiusa dell'embrione sacro>\n1. La \"Schiusa dell'embrione sacro\" è disponibile solo dal 29 luglio, ore 9:00 al 19 agosto, ore 9:00 (GMT+8).\n2. Dopo il 19 agosto, ore 9:00 (GMT+8), gli \"Embrioni\" non scambiati verranno riciclati al tasso di 40 Certificati Rosa per \"Embrione\". I Custodi sono pregati di controllare la propria casella di posta."
  },
  Activity_56431_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_56432_ActivityName = {
    Text = "Quando la Neve si Scioglie"
  },
  Activity_56432_ActivityPlot = {
    Text = "La neve a Elworth non si scioglie mai, proprio come il suo odio.\nQuando le mani del futuro e del passato si intrecciano, il guerriero alzerà la sua lama e caricherà contro il destino per vendetta.\nQuando affronterà le onde nere, tu sarai il suo vessillo."
  },
  Activity_56432_ActivityStageEndContent = {
    Text = "L'evento è terminato. Solo \"Fauci Giganti della Montagna\" è disponibile ora."
  },
  Activity_56432_ActivityTips = {
    Text = "<Title:Panoramica Evento>\n1. Durante l'evento, i Custodi possono raccogliere tre tipi di \"Boccioli\" attraverso la modalità a tempo limitato \"Ambizione Bestiale\" e le \"Ricompense Obiettivi\". Questi \"Boccioli\" possono essere scambiati con ricompense oggetto nella \"Gola Montana\", inclusa la Ruota del destino SR esclusiva dell'evento \"Quando la Neve si Scioglie\", Nucleo Puro, Nucleo Luminoso, Frammento Eterico, Cristallo Mimetico e altro.\n2. Il \"Rapporto di Spedizione Speciale: Il Ritorno di Elworth\" sarà disponibile gratuitamente durante l'evento.\n\n<Title:Durata Evento>\n1. Dalle 9:00 del 7 ottobre alle 9:00 del 21 ottobre (GMT+8), tutti i contenuti dell'evento saranno accessibili.\n2. Dalle 9:00 del 21 ottobre alle 9:00 del 28 ottobre (GMT+8), solo la \"Gola Montana\" e le \"Ricompense Obiettivi\" resteranno disponibili; gli altri contenuti termineranno e non saranno più accessibili.\n\n<Title:Ambizione Bestiale>\n1. \"Ambizione Bestiale\" è composta da 5 fasi, con una fase che si sblocca ogni 2 giorni.\n2. Ogni sfida consuma 120 Menophin, e il completamento con successo ricompensa con valuta evento: \"Bocciolo di Gelo\", \"Bocciolo di Brina Argentea\" e \"Bocciolo di Luce Solare\".\n3. Dopo aver superato una fase, si sblocca la funzione \"Replica\". Nota: l'uso della \"Replica\" non concede Affinità.\n4. Il Supporto dell'Associazione Alumni e \"Risonanza: Divorare la Montagna\" possono aiutare a superare le fasi più facilmente.\n5. Il secondo giorno dopo lo sblocco di una fase, la difficoltà Folle diventa disponibile, offrendo ricche ricompense in valuta evento al primo completamento.\n6. Nota: le sfide a difficoltà Folle non consumano Menophin, non possono essere replicate, e i completamenti successivi non concedono ricompense in valuta evento.\n\n<Title:Bonus Boccioli>\n1. I Custodi che possiedono specifici Risvegliati o Ruote del destino (non è necessario che siano schierati) ricevono drop extra di \"Bocciolo di Gelo\", \"Bocciolo di Brina Argentea\" e \"Bocciolo di Luce Solare\" nelle ricompense delle fasi di \"Ambizione Bestiale\" (incluse le repliche), come segue:\nRisvegliato \"Helot: Catena\": Illuminazione 0/1/2/3+, bonus 20%/30%/40%/50%\nRuota SSR \"Annegato nello Scarlatto\": Potenziamento 0/1/2/3+, bonus 20%/30%/40%/50%\nRuota SR \"Quando la Neve si Scioglie\": Potenziamento 0/1/2/3+, bonus 20%/30%/40%/50%\n2. I \"Bonus Boccioli\" di diversi Risvegliati o Ruote si accumulano.\n3. Nota speciale: la ricompensa del primo completamento a difficoltà Folle non è influenzata dal \"Bonus Boccioli\".\n\n<Title:Risonanza: Divorare la Montagna>\n1. I Custodi possono ottenere \"Cuore del Divoratore\" completando gli obiettivi dell'evento.\n2. Consumando il \"Cuore del Divoratore\" si attiva \"Risonanza: Divorare la Montagna\", rendendo i Custodi più forti in \"Ambizione Bestiale\" e facilitando le sfide.\n\n<Title:Gola Montana>\n1. La \"Gola Montana\" dispone di tre negozi di scambio, che aprono come segue:\n\"Ambizione Divorante\": Apre alle 9:00 del 7 ottobre.\n\"Spirito di Battaglia Vendicativa\": Apre alle 9:00 del 9 ottobre.\n\"Speranza di Resurrezione\": Apre alle 9:00 dell'11 ottobre.\n2. Ogni scambio consuma 1000 \"Bocciolo di Gelo\"/\"Bocciolo di Brina Argentea\"/\"Bocciolo di Luce Solare\", concedendo casualmente cinque oggetti dal negozio.\n3. Ogni negozio contiene \"Oggetti Speciali\" e \"Oggetti Comuni\". Il ripristino riporta la quantità residua degli oggetti speciali al limite, come segue:\n(1) Primi 2 ripristini: Quando gli \"Oggetti Speciali\" sono esauriti, i Custodi possono ripristinare, riportando sia gli \"Oggetti Speciali\" che gli \"Oggetti Comuni\" ai loro limiti; in alternativa, possono continuare a scambiare fino all'esaurimento anche degli \"Oggetti Comuni\", rendendo necessario un ripristino per procedere.\n(2) Dal 3° ripristino in poi: Il ripristino è possibile solo quando gli \"Oggetti Comuni\" sono esauriti, riportando gli \"Oggetti Comuni\" al loro limite mentre gli \"Oggetti Speciali\" restano invariati.\n4. Dopo le 9:00 del 28 ottobre (GMT+8), eventuali \"Boccioli\" rimanenti saranno recuperati al tasso di 40 Certificati Rosa per Bocciolo. Controllate la posta per i dettagli.\n\n<Title:Rapporto di Spedizione Speciale>\n1. Il \"Rapporto di Spedizione Speciale: Il Ritorno di Elworth\" sarà gratuito durante l'evento. Nuovi eventi si sbloccano ogni 2 giorni. Completare il \"Rapporto di Spedizione Speciale: Il Ritorno di Elworth\" garantisce ricompense nelle Ricompense Obiettivi, inclusi Argento e la Ruota del destino SR esclusiva dell'evento \"Quando la Neve si Scioglie\", ottenibile solo durante l'evento. Nessun completamento o ricompensa sarà disponibile dopo la fine dell'evento.\n2. Dopo la fine dell'evento, i progressi d'indagine del \"Rapporto di Spedizione Speciale: Il Ritorno di Elworth\" saranno conservati. Se non sbloccato durante l'evento, potrà comunque essere sbloccato utilizzando 7 Soglia della Realtà.\n3. Indipendentemente dal periodo dell'evento, completare il \"Rapporto di Spedizione Speciale: Il Ritorno di Elworth\" ricompensa con \"Squadra: Rivelazione della Montagna\"."
  },
  Activity_56432_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_56433_ActivityName = {
    Text = "Manuale del Detective"
  },
  Activity_56433_ActivityPlot = {
    Text = [[
In queste pagine giacciono le intuizioni temprate di un detective magistrale, forgiate in una vita dedicata a dipanare misteri.
Una guida concepita per accendere l'intuizione e affinare l'intelletto degli investigatori in erba.]]
  },
  Activity_56433_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente è disponibile solo il \"Lucky Club\"."
  },
  Activity_56433_ActivityTips = {
    Text = "<Title:Panoramica Evento>\n1. Durante il periodo dell'evento, i Custodi possono raccogliere la valuta evento \"Fiches della Vittoria\" attraverso la modalità a tempo limitato \"Racconti al chiaro di luna\" e le \"Ricompense Obiettivi\". Le \"Fiches della Vittoria\" possono essere scambiate per generose ricompense nel \"Lucky Club\", tra cui la Ruota del destino SR esclusiva dell'evento \"Roulette del Destino\", Nucleo puro, Nucleo di Lumen, Frammento di Pietra Eterica, Cristallo Mimetico, ecc.\n2. Durante il periodo dell'evento, completare le missioni nelle \"Ricompense Obiettivi\" garantirà l'avatar esclusivo dell'evento \"In Nome della Chiave d'Argento: Ryker\", la Ruota del destino SR esclusiva dell'evento \"Roulette del Destino\", Argento e una grande quantità della valuta evento \"Fiches della Vittoria\".\n3. Durante il periodo dell'evento, \"Registro Missione: Buona Caccia!\" sarà disponibile per accesso gratuito.\n\n<Title:Durata Evento>\n1. Dal 12 agosto, ore 9:00 al 26 agosto, ore 9:00 (GMT+8), tutti i contenuti dell'evento sono disponibili per la partecipazione.\n2. Dal 26 agosto, ore 9:00 al 2 settembre, ore 9:00 (GMT+8), rimarranno disponibili solo il \"Lucky Club\" e le \"Ricompense Obiettivi\"; gli altri contenuti non saranno più accessibili.\n\n<Title:Racconti al chiaro di luna>\n1. \"Racconti al chiaro di luna\" include 9 livelli, con 1 livello che si sblocca automaticamente ogni giorno.\n2. Ogni sfida consumerà 120 punti di Menofina, e affrontare livelli diversi produrrà drop di materiali differenti nonché la valuta evento \"Fiches della Vittoria\".\n3. I livelli di questo evento sono livelli di combattimento diretto per materiali che possono essere rigiocati dopo il completamento! Ogni \"Rigioca\" consumerà 120 punti di Menofina.\n4. Nota: utilizzando la funzione \"Rigioca\" non si otterrà Affinità.\n\n<Title:Bonus Fiches>\n1. I Custodi che possiedono specifici Risvegliati o Ruote del destino (non è necessario che siano nella formazione) possono ottenere drop aggiuntivi di \"Fiches della Vittoria\" nelle ricompense missione di \"Racconti al chiaro di luna\" (incluse le ripetizioni). I bonus specifici sono i seguenti:\nRisvegliato \"Ryker\": Illuminare 0/1/2/3 e oltre, bonus 20%/30%/40%/50%\nRuota del destino SSR \"Ora della Fortuna\": Accumulo 0/1/2/3 e oltre, bonus 20%/30%/40%/50%\nRuota del destino SR \"Roulette del Destino\": Accumulo 0/1/2/3 e oltre, bonus 20%/30%/40%/50%\n2. Il \"Bonus Fiches\" di diversi Risvegliati o Ruote del destino verrà calcolato in modo additivo.\n3. In particolare, la ricompensa della prima sfida della difficoltà Follia non sarà influenzata dal \"Bonus Fiches\".\n\n<Title:Lucky Club>\n1. Il \"Lucky Club\" è aperto solo dal 12 agosto, ore 9:00 al 2 settembre, ore 9:00 (GMT+8).\n2. Dopo il 2 settembre, ore 9:00 (GMT+8), le \"Fiches della Vittoria\" rimanenti non scambiate verranno recuperate al tasso di \"Buono Rosa *40\" per ogni scambio. I Custodi sono pregati di controllare la propria posta.\n\n<Title:Registro Missione>\n1. In \"Registro Missione: Buona Caccia!\", i Custodi utilizzeranno una squadra speciale che include il \"Ryker\" preimpostato dalla storia per le sfide.\n2. Completare \"Registro Missione: Buona Caccia!\" ricompenserà il nuovo oggetto chiave \"Il grido di un'arma\"."
  },
  Activity_56433_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_56434_ActivityName = {
    Text = "Portale di Tutti i Reami"
  },
  Activity_56434_ActivityPlot = {
    Text = "Nessuno sa da quanto tempo ella monti silenziosa la guardia alla Porta degli estremi.\nNon ha mai inteso manifestarsi in alcun mondo tangibile, né lasciarsi trascinare da alcuna corrente spazio-temporale.\nLà, presso la Porta, è rimasta indisturbata —\nFino all'istante in cui i suoi occhi hanno incontrato i tuoi."
  },
  Activity_56434_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente è disponibile solo \"Eco\"."
  },
  Activity_56434_ActivityTips = {
    Text = "<Title:Panoramica Evento>\n1. Durante l'evento, i Custodi possono raccogliere la valuta evento \"Lancetta della Fine\" attraverso la modalità a tempo limitato \"Test finale\" e le \"Ricompense Obiettivi\". La \"Lancetta della Fine\" può essere scambiata per generose ricompense in \"Eco\", tra cui l'esclusiva SR Ruota del destino dell'evento \"Porta della Verità\", Nucleo puro, Nucleo di Lumen, Frammento di Pietra del Saggio, Cristallo Mimetico e altro.\n2. Durante l'evento, completando le missioni delle \"Ricompense Obiettivi\" si otterranno l'avatar esclusivo dell'evento \"In Nome della Chiave d'Argento: Tawil\", l'esclusiva SR Ruota del destino dell'evento \"Porta della Verità\", Argento e una grande quantità di valuta evento \"Lancetta della Fine\".\n\n<Title:Durata Evento>\n1. Dal 18 novembre, ore 9:00 al 2 dicembre, ore 9:00 (GMT+8), tutti i contenuti dell'evento saranno disponibili per la partecipazione.\n2. Dal 2 dicembre, ore 9:00 al 9 dicembre, ore 9:00 (GMT+8), solo \"Eco\" e le \"Ricompense Obiettivi\" rimarranno attivi; gli altri contenuti saranno terminati e non più disponibili per la partecipazione.\n\n<Title:Test finale>\n1. Il \"Test finale\" comprende 9 livelli, con un livello che si sblocca automaticamente ogni giorno.\n2. Ogni sfida consumerà 120 Menofina, e sfidando livelli differenti i giocatori non solo otterranno diversi materiali, ma guadagneranno anche la valuta evento \"Lancetta della Fine\".\n3. I livelli di questo evento sono livelli materiali di combattimento diretto e possono essere ripetuti dopo il completamento! Ogni \"Ripeti\" costa 120 Menofina.\n4. Nota: quando si utilizza la funzione \"Ripeti\", non si otterrà Affinità.\n\n<Title:Bonus Lancetta della Fine>\n1. I Custodi in possesso di specifici Risvegliati o Ruote del destino (non è necessario che siano in Formazione) possono ottenere bonus di drop aggiuntivi per la \"Lancetta della Fine\" nelle ricompense missione dei livelli del \"Test finale\" (incluse le ripetizioni), come segue:\nRisvegliato \"Tawil\": Illuminare 0/1/2/3 e oltre, bonus 20%/30%/40%/50%\nSSR Ruota del destino \"Ruota Invisibile\": Accumulo 0/1/2/3 e oltre, bonus 20%/30%/40%/50%\nSR Ruota del destino \"Porta della Verità\": Accumulo 0/1/2/3 e oltre, bonus 20%/30%/40%/50%\n2. Il \"Bonus Lancetta della Fine\" da diversi Risvegliati o Ruote del destino verrà calcolato in modo cumulativo.\n3. In particolare, la ricompensa per il primo completamento della Difficoltà Follia non sarà influenzata dal \"Bonus Lancetta della Fine\".\n\n<Title:Eco>\n1. \"Eco\" è aperto solo dal 18 novembre, ore 9:00 al 9 dicembre, ore 9:00 (GMT+8).\n2. Dopo il 9 dicembre, ore 9:00 (GMT+8), le \"Lancette della Fine\" rimanenti non scambiate verranno recuperate al tasso di \"Certificati Rosa *40\" per scambio. Custodi, siete pregati di controllare la vostra posta per i dettagli."
  },
  Activity_56434_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_56435_ActivityName = {
    Text = "Guarigione Molteplice: Replica"
  },
  Activity_56435_ActivityPlot = {
    Text = "Isteria. Chiamatela mania, chiamatela disgregazione della mente; in quest'epoca, la diagnosi è una condanna a morte. Per fortuna, gli scienziati e gli investigatori di Mythag sono posseduti da una follia tutta loro: sono determinati a sconfiggere questo terrore."
  },
  Activity_56435_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente è disponibile solo la \"Dissezione dell'Ego\"."
  },
  Activity_56435_ActivityTips = {
    Text = "<Title:Panoramica Evento>\n1. Durante l'evento, i Custodi possono raccogliere la valuta evento \"Puzzle della Memoria\" attraverso le modalità a tempo limitato \"Codifica della Memoria,\" \"Archiviazione Periferica\" e \"Ricompense Obiettivi.\" I \"Puzzle della Memoria\" possono essere utilizzati in \"Analisi della Persona\" per acquistare oggetti, tra cui la Ruota del destino SR esclusiva dell'evento \"Determinazione del Merluzzo d'Argento,\" Nucleo di Lumen, Nucleo Puro, ecc.\n2. Durante l'evento, \"Registro Speciale: Fissione Tranquilla\" è disponibile per accesso libero limitato. Completare gli obiettivi dell'evento permette inoltre di ottenere l'avatar esclusivo dell'evento \"In Nome della Chiave d'Argento: '24'.\"\n\n<Title:Durata Evento>\n1. Dalle 9:00 del 21 ottobre alle 9:00 del 4 novembre (GMT+8), tutte le modalità evento sono disponibili.\n2. Dalle 9:00 del 4 novembre alle 9:00 dell'11 novembre (GMT+8), solo \"Analisi della Persona\" e Ricompense Obiettivi sono accessibili.\n\n<Title:Codifica della Memoria>\n1. \"Codifica della Memoria\" include 5 fasi, con una che si sblocca ogni 2 giorni.\n2. Ogni sfida consuma 120 Menophin, e le sfide completate con successo concedono valuta evento.\n3. Dopo aver completato una fase, la funzione \"Rievocazione\" per quella fase si sblocca. Nota: non si ottiene affinità utilizzando \"Rievocazione.\"\n4. Utilizza l'Assistenza degli Alumni e \"Risonanza: Sindrome Dissociativa\" per completare le fasi più facilmente.\n\n<Title:Bonus Razionale>\n1. I Custodi che possiedono specifici Risvegliatori o Ruote del destino (non è necessario schierarli) ricevono drop aggiuntivi di \"Puzzle della Memoria\" dalle missioni di \"Codifica della Memoria,\" come segue:\nRisvegliatore \"24\": Illuminare 0/1/2/3+, bonus 20%/30%/40%/50%.\nRuota del destino SSR \"Divoramento Aberrante\": Accumulo 0/1/2/3+, bonus 20%/30%/40%/50%.\nRuota del destino SR \"Determinazione del Merluzzo d'Argento\": Accumulo 0/1/2/3+, bonus 20%/30%/40%/50%.\n2. I Bonus Razionali di diversi Risvegliatori o Ruote del destino si accumulano.\n3. Nota speciale: le ricompense del primo completamento della Difficoltà Follia non sono influenzate dal Bonus Razionale.\n\n<Title:Risonanza: Sindrome Dissociativa>\n1. I Custodi possono ottenere \"Cuore della Scissione\" completando gli obiettivi dell'evento.\n2. Utilizza il \"Cuore della Scissione\" per attivare \"Risonanza: Sindrome Dissociativa,\" ottenendo i seguenti benefici:\n(1) Migliora la forza del Custode in \"Codifica della Memoria\" e \"Registro Speciale: Fissione Tranquilla,\" rendendo le sfide più facili.\n(2) Aumenta le ricompense delle sfide di \"Codifica della Memoria.\"\n(3) Attiva la modalità evento \"Archiviazione Periferica.\"\n\n<Title:Archiviazione Periferica>\n1. Dopo aver attivato \"Risonanza: Risonanza Cognitiva,\" si ottengono automaticamente 60 \"Puzzle della Memoria α\" all'ora, fino a un massimo di 25 ore.\n2. Dopo aver attivato \"Risonanza: Affinità Cognitiva,\" si ottengono automaticamente 30 \"Puzzle della Memoria β\" all'ora, fino a un massimo di 25 ore.\n\n<Title:Registro Speciale>\n1. Durante l'evento, \"Registro Speciale: Fissione Tranquilla\" è sbloccabile gratuitamente.\n2. Al termine dell'evento, i progressi in \"Registro Speciale: Fissione Tranquilla\" vengono mantenuti, e le indagini non completate possono ancora concedere le stesse ricompense. Se \"Registro Speciale: Fissione Tranquilla\" non è stato sbloccato durante l'evento, può comunque essere sbloccato successivamente per 7 Confine della Realtà.\n3. Indipendentemente dalla tempistica dell'evento, completare \"Registro Speciale: Fissione Tranquilla\" concede sempre \"Compagnia: La Sua Interezza.\"\n\n<Title:Compensazione per Riedizione>\n1. I Custodi che hanno precedentemente sbloccato \"Registro Speciale: Fissione Tranquilla\" riceveranno 700 \"Puzzle della Memoria α\" come compensazione durante questo evento di riedizione.\n2. I Custodi che hanno precedentemente ottenuto l'avatar esclusivo dell'evento \"In Nome della Chiave d'Argento: '24'\" riceveranno 2000 \"Puzzle della Memoria α\" in caso di acquisizione duplicata.\n3. I Custodi che hanno precedentemente acquisito il materiale di risonanza \"Cuore della Scissione\" riceveranno 5000 Buoni Rosa per ogni \"Cuore della Scissione\" aggiuntivo.\n"
  },
  Activity_56435_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_56436_ActivityName = {
    Text = "Banchetto di Fiamme: Replica"
  },
  Activity_56436_ActivityPlot = {
    Text = "Isarawu, la Città nel Lago, si dice sia la terra natale di Wanda.\nQuesta volta attraverserai il Portale dei Sogni per giungere alle antiche torri colme di lingue d'orologio..."
  },
  Activity_56436_ActivityStageEndContent = {
    Text = "L'evento è terminato. Al momento è disponibile solo \"Lo Scrigno del Tesoro di Wanda\"."
  },
  Activity_56436_ActivityTips = {
    Text = "<Title:Panoramica dell'evento>\n1. Durante l'evento, i Custodi possono raccogliere la valuta dell'evento \"Tibia Primordiale\", \"Tornoceras\" e \"Rovine a Spirale\" tramite la modalità a tempo limitato \"Banchetto di Fiamme\" e le \"Ricompense obiettivo\". Queste valute possono essere usate ne \"Lo scrigno dei tesori di Wanda\" per acquistare oggetti, tra cui la Ruota del destino SR esclusiva dell'evento \"Lo Sguardo di Isarawu\", Nucleo Luminoso, Nucleo puro, ecc.\n2. Durante l'evento, \"L'errante: Banchetto di Fiamme\" avrà accesso gratuito limitato, e completando gli obiettivi dell'evento si otterrà l'avatar esclusivo dell'evento \"Con la Chiave d'Argento: Wanda\"!\n\n<Title:Orario dell'evento>\n1. Dalle 9:00 del 23 settembre alle 9:00 del 7 ottobre (GMT+8), tutti i contenuti dell'evento sono disponibili.\n2. Dalle 9:00 del 7 ottobre alle 9:00 del 14 ottobre (GMT+8), saranno accessibili solo \"Lo scrigno dei tesori di Wanda\" e le ricompense obiettivo.\n\n<Title:Città nel Lago>\n1. Ci sono 7 livelli in \"Città nel Lago\", uno si sblocca automaticamente ogni giorno.\n2. Ciascuna sfida consuma 120 Menofina, e le sfide completate con successo conferiscono valuta dell'evento.\n3. Dopo aver superato un livello, si sblocca la funzione \"Ricostituzione\" per quel livello. Nota: l'uso di \"Ricostituzione\" non conferirà Affinità.\n4. Puoi usare il supporto degli Alumni e \"Risonanza: Ordine Segreto\" per facilitare il completamento dei livelli.\n\n<Title:Bonus Prezioso>\n1. Il possesso di specifici Risvegliatori o Ruote del destino (non richiesti in battaglia) garantisce rilasci aggiuntivi di valuta dell'evento nei livelli di \"Città nel Lago\", con i seguenti bonus specifici:\nRisvegliatore \"Wanda\": livelli di Illuminare 0/1/2/3+, bonus del 20%/30%/40%/50%.\nRuota del destino SSR \"Editto della Regina\": livelli di Ascensione 0/1/2/3+, bonus del 20%/30%/40%/50%.\nRuota del destino SR \"Lo Sguardo di Isarawu\": livelli di Ascensione 0/1/2/3+, bonus del 20%/30%/40%/50%.\n2. I \"Bonus Preziosi\" di diversi Risvegliatori o Ruote del destino si sommano nei calcoli.\n3. Nota: la ricompensa per il primo completamento a Difficoltà Follia non è influenzata dai Bonus Preziosi.\n\n<Title:Risonanza: Ordine Segreto>\n1. I Custodi possono ottenere \"Cuore dell'Edonismo\" completando gli obiettivi dell'evento.\n2. L'uso di \"Cuore dell'Edonismo\" attiva \"Risonanza: Ordine Segreto\", rendendo i Custodi più forti e conferendo valuta dell'evento extra in \"Città nel Lago\".\n\n<Title:L'errante>\n1. Durante l'evento, \"Banchetto di Fiamme\" sarà sbloccabile gratuitamente.\n2. Al termine dell'evento, i progressi in \"Banchetto di Fiamme\" saranno conservati, e gli eventi di operazione non completati forniranno comunque le stesse ricompense. Se \"Banchetto di Fiamme\" non viene sbloccato durante l'evento, vi si potrà accedere in seguito consumando 3 \"Punto di partenza della realtà\".\n3. Il completamento di \"Banchetto di Fiamme\" conferisce \"Posse: Banchetto della Decomposizione\", a prescindere dal periodo dell'evento.\n\n<Title:Compensazione della replica>\n1. I Custodi che avevano precedentemente sbloccato \"L'errante: Banchetto di Fiamme\" riceveranno 300 \"Tibia Primordiale\" come compensazione se sbloccato nuovamente durante questa replica.\n2. Per l'avatar esclusivo dell'evento ottenuto in precedenza \"Con la Chiave d'Argento: Wanda\", i duplicati si convertono in 2000 \"Tibia Primordiale\".\n3. Per il materiale di attivazione della risonanza ottenuto in precedenza \"Cuore dell'Edonismo\", ciascuna unità in eccesso si converte in 5000 \"Rosa dorata\".\n"
  },
  Activity_56436_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_56477_ActivityName = {
    Text = "Profanazione"
  },
  Activity_56478_ActivityName = {
    Text = "Buona Caccia!"
  },
  Activity_56479_ActivityName = {
    Text = "Pastore di Anime"
  },
  Activity_56480_ActivityName = {
    Text = "Banchetto di Fiamme"
  },
  Activity_56481_ActivityName = {
    Text = "Il Ritornante di Elworth"
  },
  Activity_56482_ActivityName = {
    Text = "Fissione Serena"
  },
  Activity_59841_ActivityName = {
    Text = "Pacchetto crescita vantaggioso (Non più disponibile)"
  },
  Activity_59841_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Daffodil\" può crescere fino a\n<BlueQuality:Lv50>, <BlueQuality:Tutte le abilità Lv4>"
  },
  Activity_59842_ActivityName = {
    Text = "Pacchetto crescita vantaggioso (Non più disponibile)"
  },
  Activity_59842_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Wanda\" può crescere fino a\n<BlueQuality:Lv50>, <BlueQuality:Tutte le abilità Lv4>"
  },
  Activity_59843_ActivityName = {
    Text = "Pacchetto crescita vantaggioso (Non più disponibile)"
  },
  Activity_59843_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Tulu\" può crescere fino a\n<BlueQuality:Lv50>, <BlueQuality:Tutte le abilità Lv4>"
  },
  Activity_59844_ActivityName = {
    Text = "Pacchetto crescita vantaggioso (Non più disponibile)"
  },
  Activity_59844_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Thais\" può crescere fino a\n<BlueQuality:Lv50>, <BlueQuality:Tutte le abilità Lv4>"
  },
  Activity_59845_ActivityName = {
    Text = "Pacchetto crescita vantaggioso (Non più disponibile)"
  },
  Activity_59845_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Miryam\" può crescere fino a\n<BlueQuality:Lv50>, <BlueQuality:Tutte le abilità Lv4>"
  },
  Activity_59846_ActivityName = {
    Text = "Pacchetto crescita vantaggioso (Non più disponibile)"
  },
  Activity_59846_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Hameln\" può crescere fino a\n<BlueQuality:Lv50>, <BlueQuality:Tutte le Abilità Lv4>"
  },
  Activity_59847_ActivityName = {
    Text = "Pellegrinaggio dell'Eco VIII"
  },
  Activity_59847_ActivityPlot = {
    Text = "Memoria d'Illusione sigillata e archiviata, un viaggio registrato nel passato. Nei momenti del ricordo, non dimenticare di offrire il tuo reverente Tributo."
  },
  Activity_59848_ActivityName = {
    Text = "Pellegrinaggio dell'Eco III"
  },
  Activity_59848_ActivityPlot = {
    Text = "Memoria d'Illusione sigillata e archiviata, un viaggio registrato nel passato. Nei momenti del ricordo, non dimenticare di offrire il tuo reverente Tributo."
  },
  Activity_59849_ActivityName = {
    Text = "Pacchetto crescita vantaggioso (Non più disponibile)"
  },
  Activity_59849_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Helot-catena\" può crescere fino a\n<BlueQuality:Lv50>, <BlueQuality:Tutte le Abilità Lv4>"
  },
  Activity_59850_ActivityName = {
    Text = "Pellegrinaggio dell'Eco I"
  },
  Activity_59850_ActivityPlot = {
    Text = "Memoria d'Illusione sigillata e archiviata, un viaggio registrato nel passato. Nei momenti del ricordo, non dimenticare di offrire il tuo reverente Tributo."
  },
  Activity_59851_ActivityName = {
    Text = "Pellegrinaggio dell'Eco: Prologo"
  },
  Activity_59851_ActivityPlot = {
    Text = "Memoria d'Illusione sigillata e archiviata, un viaggio registrato nel passato. Nei momenti del ricordo, non dimenticare di offrire il tuo reverente Tributo."
  },
  Activity_59852_ActivityName = {
    Text = "Pellegrinaggio dell'Eco VII"
  },
  Activity_59852_ActivityPlot = {
    Text = "Memoria d'Illusione sigillata e archiviata, un viaggio registrato nel passato. Nei momenti del ricordo, non dimenticare di offrire il tuo reverente Tributo."
  },
  Activity_59853_ActivityName = {
    Text = "Pellegrinaggio dell'Eco VI"
  },
  Activity_59853_ActivityPlot = {
    Text = "Memoria d'Illusione sigillata e archiviata, un viaggio registrato nel passato. Nei momenti del ricordo, non dimenticare di offrire il tuo reverente Tributo."
  },
  Activity_59854_ActivityName = {
    Text = "Pellegrinaggio dell'Eco V"
  },
  Activity_59854_ActivityPlot = {
    Text = "Memoria d'Illusione sigillata e archiviata, un viaggio registrato nel passato. Nei momenti del ricordo, non dimenticare di offrire il tuo reverente Tributo."
  },
  Activity_59855_ActivityName = {
    Text = "Pellegrinaggio dell'Eco IV"
  },
  Activity_59855_ActivityPlot = {
    Text = "Memoria d'Illusione sigillata e archiviata, un viaggio registrato nel passato. Nei momenti del ricordo, non dimenticare di offrire il tuo reverente Tributo."
  },
  Activity_59856_ActivityName = {
    Text = "Pacchetto crescita vantaggioso (Non più disponibile)"
  },
  Activity_59856_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Murphy\" può crescere fino a\n<BlueQuality:Lv50>, <BlueQuality:Tutte le abilità Lv4>"
  },
  Activity_59857_ActivityName = {
    Text = "Pacchetto crescita vantaggioso (Non più disponibile)"
  },
  Activity_59857_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Ryker\" può crescere fino a\n<BlueQuality:Lv50>, <BlueQuality:Tutte le Abilità Lv4>"
  },
  Activity_59858_ActivityName = {
    Text = "Pellegrinaggio dell'Eco II"
  },
  Activity_59858_ActivityPlot = {
    Text = "Memoria d'Illusione sigillata e archiviata, un viaggio registrato nel passato. Nei momenti del ricordo, non dimenticare di offrire il tuo reverente Tributo."
  },
  Activity_59859_ActivityName = {
    Text = "Pacchetto crescita vantaggioso (Non più disponibile)"
  },
  Activity_59859_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Sorel\" può crescere fino a\n<BlueQuality:Lv50>, <BlueQuality:Tutte le abilità Lv4>"
  },
  Activity_59860_ActivityName = {
    Text = "Pacchetto crescita vantaggioso (Non più disponibile)"
  },
  Activity_59860_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Horla\" può crescere fino a\n<BlueQuality:Lv50>, <BlueQuality:Tutte le abilità Lv4>"
  },
  Activity_59861_ActivityName = {
    Text = "Pacchetto crescita vantaggioso (Non più disponibile)"
  },
  Activity_59861_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Salvador\" può crescere fino a\n<BlueQuality:Lv50>, <BlueQuality:Tutte le abilità Lv4>"
  },
  Activity_59862_ActivityName = {
    Text = "Pacchetto crescita vantaggioso (Non più disponibile)"
  },
  Activity_59862_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Tawil\" può crescere fino a\n<BlueQuality:Lv50>, <BlueQuality:Tutte le Abilità Lv4>"
  },
  Activity_59863_ActivityName = {
    Text = "Pacchetto crescita vantaggioso (Non più disponibile)"
  },
  Activity_59863_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Lily\" può crescere fino a\n<BlueQuality:Lv50>, <BlueQuality:Tutte le abilità Lv4>"
  },
  Activity_59864_ActivityName = {
    Text = "Pacchetto crescita vantaggioso (Non più disponibile)"
  },
  Activity_59864_ActivityPlot = {
    Text = "Dopo l'acquisto, \"24\" può crescere fino a\n<BlueQuality:Lv50>, <BlueQuality:Tutte le abilità Lv4>"
  },
  Activity_59865_ActivityName = {
    Text = "Pacchetto crescita vantaggioso (Non più disponibile)"
  },
  Activity_59865_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Doll: Inferno\" può crescere fino a\n<BlueQuality:Lv50>, <BlueQuality:Tutte le Abilità Lv4>"
  },
  Activity_61156_ActivityName = {
    Text = "Archivi del Finale"
  },
  Activity_61156_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Completa le missioni per ottenere ricompense negli Archivi del Finale
2. Gli Archivi del Finale restano accessibili in modo permanente
3. Sblocca gli Archivi Premium per ottenere ricompense extra al completamento delle missioni
Nota: gli Archivi Premium attivati hanno effetto solo in questo evento Archivi.]]
  },
  Activity_61369_ActivityName = {
    Text = "Ritmo Progressivo"
  },
  Activity_61369_ActivityPlot = {
    Text = "I Custodi possono scegliere una delle seguenti Ruote del destino limitate da Risvegliare gratuitamente!"
  },
  Activity_61369_ActivityTips = {
    Text = "<Title:Panoramica>\nNella misteriosa Pozza Nera, dove nubi di intrighi vorticano, la Ruota del destino gira incessantemente. Guidate dalla musica di Hameln, innumerevoli melodie si armonizzano nella Ruota del tuo viaggio. Possa il loro aiuto accompagnarti fino all'ultima nota della sinfonia finale.\n\n<Title:Regole dell'evento>\nDurante l'evento, accedi per un giorno per selezionare e risvegliare una delle seguenti 12 Ruote limitate, tra cui: Inno al Sovrano, Rarità Preziosa, In Nome della Rosa, Grazia Attraverso il Dolore, Nascita Celata, Editto della Regina, Tavola del Divino, Divoramento Aberrante, Potere dei devoti, L'Ultimo Verso, Nutrimento Misericordioso e Ora della Fortuna."
  },
  Activity_61369_BannerText = {
    Text = "Ottieni una Ruota del destino limitata gratuitamente"
  },
  Activity_61370_ActivityName = {
    Text = "Cuore d'Argento Puro"
  },
  Activity_61370_ActivityPlot = {
    Text = "Accedi ogni giorno per ottenere la Ruota del destino SSR commemorativa in edizione limitata \"Cuore d'Argento Puro\", fino a 16 in totale!"
  },
  Activity_61370_ActivityTips = {
    Text = "<Title:Introduzione>\nNon importa quanto il mondo possa capovolgersi, finché tutti custodiranno il proprio cuore d'argento puro e originale, la storia inevitabilmente tornerà a ripetersi, e nuova vita rinascerà sulla terra desolata.\n\n<Title:Regole dell'Evento>\nDurante l'evento, i Custodi possono accedere ogni giorno per ottenere la Ruota del destino SSR in edizione limitata \"Cuore d'Argento Puro\", per un totale di 16 riscossioni.\nLe ricompense verranno sbloccate in ordine in base agli accessi cumulativi dei Custodi, e le ricompense di accesso giornaliero si aggiorneranno alle 9:00 (GMT+8)"
  },
  Activity_61370_BannerText = {
    Text = "RdD SSR in edizione limitata gratis"
  },
  Activity_61371_ActivityName = {
    Text = "Preghiere delle Ali Esagonali"
  },
  Activity_61371_ActivityPlot = {
    Text = "Nel tumulto della Pozza Nera, l'Argento proveniente da infinite Dimensioni si è disperso lungo le sue sponde attraverso fratture dimensionali. Tawil li ha raccolti con cura e li ha riposti in un angolo della Pozza Nera. Sebbene questo Argento non possa fermare la diffusione della Dissoluzione, i sentimenti e le emozioni che custodisce brilleranno splendidamente per sempre."
  },
  Activity_61371_ActivityTips = {
    Text = "<Title:Panoramica>\nNel tumulto della Pozza Nera, l'Argento disperso attraverso le fratture dimensionali da infinite Dimensioni giace ai bordi della Pozza Nera. Tawil li raccoglie con cura e li ripone in un angolo della Pozza Nera. Sebbene questo Argento non possa fermare la diffusione della Dissoluzione, i ricordi e i sentimenti che custodisce brilleranno sempre splendidamente.\n\n<Title:Regole dell'Evento>\nDurante l'evento, i Custodi possono accedere ogni giorno per ricevere 1000 Argento durante l'attività, per un massimo di 6 riscossioni.\nAl 7° giorno di accesso cumulativo, i Custodi potranno ottenere direttamente il Risvegliatore in edizione limitata \"Tawil\"!\nLe ricompense verranno sbloccate in sequenza in base agli accessi giornalieri cumulativi dei Custodi, e le ricompense di accesso giornaliero si aggiorneranno alle 9:00 (GMT+8)."
  },
  Activity_61371_BannerText = {
    Text = "Accedi per ottenere tantissimo Argento"
  },
  Activity_61482_ActivityName = {
    Text = "Regalo commemorativo promozione V"
  },
  Activity_61482_ActivityPlot = {
    Text = "La strada si estende lunga, avvolta nell'oscurità della Dissoluzione.\nLa luce della Chiave d'argento ci guiderà tutti."
  },
  Activity_61483_ActivityName = {
    Text = "Regalo commemorativo promozione IV"
  },
  Activity_61483_ActivityPlot = {
    Text = "La strada si estende lunga, avvolta nell'oscurità della Dissoluzione.\nLa luce della Chiave d'argento ci guiderà tutti."
  },
  Activity_61484_ActivityName = {
    Text = "Regalo commemorativo promozione VII"
  },
  Activity_61484_ActivityPlot = {
    Text = "La strada si estende lunga, avvolta nell'oscurità della Dissoluzione.\nLa luce della Chiave d'argento ci guiderà tutti."
  },
  Activity_61485_ActivityName = {
    Text = "Regalo commemorativo promozione VI"
  },
  Activity_61485_ActivityPlot = {
    Text = "La strada si estende lunga, avvolta nell'oscurità della Dissoluzione.\nLa luce della Chiave d'argento ci guiderà tutti."
  },
  Activity_61486_ActivityName = {
    Text = "Regalo commemorativo promozione I"
  },
  Activity_61486_ActivityPlot = {
    Text = "La strada si estende lunga, avvolta nell'oscurità della Dissoluzione.\nLa luce della Chiave d'argento ci guiderà tutti."
  },
  Activity_61487_ActivityName = {
    Text = "Regalo commemorativo promozione III"
  },
  Activity_61487_ActivityPlot = {
    Text = "La strada si estende lunga, avvolta nell'oscurità della Dissoluzione.\nLa luce della Chiave d'argento ci guiderà tutti."
  },
  Activity_61488_ActivityName = {
    Text = "Regalo commemorativo promozione II"
  },
  Activity_61488_ActivityPlot = {
    Text = "La strada si estende lunga, avvolta nell'oscurità della Dissoluzione.\nLa luce della Chiave d'argento ci guiderà tutti."
  },
  Activity_61489_ActivityName = {
    Text = "Regalo commemorativo promozione VIII"
  },
  Activity_61489_ActivityPlot = {
    Text = "La strada si estende lunga, avvolta nell'oscurità della Dissoluzione.\nLa luce della Chiave d'argento ci guiderà tutti."
  },
  Activity_61517_ActivityName = {
    Text = "Cassa di rifornimenti per l'Operazione"
  },
  Activity_61517_ActivityPlot = {
    Text = "Rifornimenti per l'Operazione forniti dall'Ufficio Amministrativo Mythag. Raffinati da Alistair dai relitti della Pozza Nera."
  },
  Activity_61546_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_61546_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Tulu\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_61547_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_61547_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Horla\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_61548_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_61548_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Faros\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_61549_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_61549_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Alva\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_61550_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_61550_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Jenkin\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_61551_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_61551_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Pandia\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_61552_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_61552_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Celeste\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_61553_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_61553_ActivityPlot = {
    Text = "Dopo l'acquisto, \"24\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_61554_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_61554_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Faint\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_61555_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_61555_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Tintura\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_61556_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_61556_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Casiah\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_61557_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_61557_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Salvador\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_61558_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_61558_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Salvador\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_61559_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_61559_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Thais\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_61560_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_61560_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Lily\" può attivare\n<BlueQuality:Impulso Psiche +4>, sbloccando la Sovraesaltazione"
  },
  Activity_61561_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_61561_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Golia\" può attivare <BlueQuality:Illuminare> 3"
  },
  Activity_61562_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_61562_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Lily\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_61563_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_61563_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Sanga\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_61564_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_61564_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Daffodil\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_61565_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_61565_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Nautila\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_61566_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_61566_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Karen\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_61567_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_61567_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Alva\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_61568_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_61568_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Leigh\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_61569_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_61569_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Tulu\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_61570_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_61570_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Caecus\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_61571_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_61571_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Winkle\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_61572_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_61572_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Wanda\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_61573_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_61573_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Golia\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_61574_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_61574_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Ryker\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_61575_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_61575_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Nymphaea\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_61576_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_61576_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Caecus\" può attivare\n<BlueQuality:Impulso Psiche +4>, sbloccando la Sovraesaltazione"
  },
  Activity_61577_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_61577_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Miryam\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_61578_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_61578_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Ryker\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_61579_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_61579_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Sanga\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_61580_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_61580_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Tintura\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_61581_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_61581_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Leigh\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_61582_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_61582_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Liz\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_61583_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_61583_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Helot\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_61584_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_61584_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Casiah\" può attivare\n<BlueQuality:Impulso Psiche +4, sbloccando la Sovraesaltazione>"
  },
  Activity_61585_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_61585_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Faros\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_61586_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_61586_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Agrippa\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_61587_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_61587_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Nautila\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_61588_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_61588_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Daffodil\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_61589_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_61589_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Hameln\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_61590_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_61590_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Liz\" può attivare\n<BlueQuality:Impulso Psiche +4, sbloccando la Sovraesaltazione>"
  },
  Activity_61591_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_61591_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Miryam\" può attivare\n<BlueQuality:Impulso Psiche +4>, sbloccando la Sovraesaltazione"
  },
  Activity_61592_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_61592_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Wanda\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_61593_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_61593_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Karen\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_61594_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_61594_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Uvhash\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_61595_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_61595_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Thais\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_61596_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_61596_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Uvhash\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_61597_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_61597_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Hameln\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_61598_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_61598_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Murphy\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_61599_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_61599_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Sorel\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_61600_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_61600_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Sorel\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_61601_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_61601_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Helot\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_61602_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_61602_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Horla\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_61603_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_61603_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Tawil\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_61604_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_61604_ActivityPlot = {
    Text = "Dopo l'acquisto, \"24\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_61605_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_61605_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Agrippa\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_61606_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_61606_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Pandia\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_61607_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_61607_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Helot-catena\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_61608_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_61608_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Jenkin\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_61609_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_61609_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Nymphaea\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_61610_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_61610_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Winkle\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_61611_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_61611_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Faint\" può attivare\n<BlueQuality:Impulso Psiche +4, sbloccando la Sovraesaltazione>"
  },
  Activity_61612_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_61612_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Murphy\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_61613_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_61613_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Tawil\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_61614_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_61614_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Helot-catena\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_61615_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_61615_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Celeste\" può attivare:\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_65387_ActivityName = {
    Text = "Le Scuse del Gatto della Scuola"
  },
  Activity_65387_ActivityPlot = {
    Text = "A causa delle recenti vulnerabilità nelle misure protettive della scuola, <Del:\"Traduzione Suggerita, Punto Rosso\"> gli incidenti di Molestia da Dissoluzione nel campus sono in aumento, causando grandi disagi agli studenti. Pertanto, l'amministrazione scolastica ha allestito diversi punti di rifornimento per distribuire materiali come compensazione. (Data la responsabilità per la negligenza nella gestione delle strutture, tutti i materiali di rifornimento questa volta saranno trasportati interamente dal Gatto della Scuola.)"
  },
  Activity_65387_ActivityTips = {
    Text = "<Title:Panoramica>\nRecentemente, a causa di falle nelle misure protettive della scuola, si è verificato un numero crescente di <Del>\"testo temporaneo, punto rosso\"> incidenti di Dissoluzione che disturbano il campus, causando notevoli disagi agli studenti. Pertanto, l'amministrazione scolastica ha allestito diversi punti di rifornimento per distribuire le scorte come compensazione. (A causa della responsabilità per errori nella gestione delle strutture, la distribuzione dei materiali sarà interamente gestita dal Gatto della scuola.)\n\n<Title:Regole dell'Evento>\nDurante l'evento, i Custodi possono accedere ogni giorno per ottenere 500 Argento da \"Le Scuse del Gatto della Scuola\", per un massimo di 5 riscossioni.\nLe ricompense verranno sbloccate in sequenza in base agli accessi giornalieri cumulativi dei Custodi, e le ricompense di accesso giornaliero si aggiorneranno alle 9:00 (GMT+8)."
  },
  Activity_65387_BannerText = {
    Text = "Accedi per ottenere Argento"
  },
  Activity_65502_ActivityName = {
    Text = "Ritmo Progressivo: Duetto"
  },
  Activity_65502_ActivityPlot = {
    Text = "I Custodi possono scegliere una delle seguenti Ruote del destino limitate da Risvegliare gratuitamente!"
  },
  Activity_65502_ActivityTips = {
    Text = "<Title:Panoramica>\nNella misteriosa Pozza Nera, dove nubi di intrighi vorticano, la Ruota del destino gira incessantemente. Guidate dalla musica di Hameln, innumerevoli melodie si armonizzano nella Ruota del tuo viaggio. Possa il loro aiuto accompagnarti fino all'ultima nota della sinfonia finale.\n\n<Title:Regole dell'evento>\nDurante l'evento, accedi per un giorno per selezionare e risvegliare una delle seguenti 12 Ruote limitate, tra cui: Inno al Sovrano, Rarità Preziosa, In Nome della Rosa, Grazia Attraverso il Dolore, Nascita Celata, Editto della Regina, Tavola del Divino, Divoramento Aberrante, Potere dei devoti, L'Ultimo Verso, Nutrimento Misericordioso e Ora della Fortuna."
  },
  Activity_65502_BannerText = {
    Text = "Ottieni una Ruota del destino limitata gratuitamente"
  },
  Activity_65521_ActivityName = {
    Text = "Cassa di rifornimenti per l'Operazione"
  },
  Activity_65521_ActivityPlot = {
    Text = "Rifornimenti per l'Operazione forniti dall'Ufficio Amministrativo Mythag. Raffinati da Alistair dai relitti della Pozza Nera."
  },
  Activity_65949_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65949_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65950_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65950_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65951_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65951_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65952_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65952_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65953_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65953_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65954_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65954_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65955_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65955_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65956_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65956_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65957_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65957_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65958_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65958_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65959_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65959_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65960_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65960_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65961_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65961_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65962_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65962_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65963_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65963_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65964_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65964_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65965_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65965_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65966_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65966_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65967_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65967_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65968_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65968_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65969_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65969_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65970_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65970_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65971_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65971_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65972_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65972_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65973_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65973_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65974_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65974_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65975_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65975_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65976_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65976_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65977_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65977_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65978_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65978_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65979_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65979_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65980_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65980_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65981_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65981_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65982_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65982_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65983_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65983_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65984_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65984_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65985_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65985_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65986_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65986_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65987_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65987_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65988_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65988_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65989_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65989_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65990_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65990_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65991_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65991_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65992_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65992_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65993_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65993_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65994_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65994_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65995_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65995_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65996_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65996_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65997_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65997_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65998_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65998_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_65999_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_65999_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_66000_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_66000_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_66001_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_66001_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_66002_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_66002_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_66003_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_66003_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_66004_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_66004_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_66005_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_66005_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_66006_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_66006_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_66007_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_66007_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_66008_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_66008_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_66009_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_66009_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_66010_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_66010_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_66011_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_66011_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_66012_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_66012_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_66013_ActivityName = {
    Text = "Doni dal Mythag"
  },
  Activity_66013_ActivityTips = {
    Text = [[
Regole dell'evento:
1. I Custodi possono ottenere ricompense giornaliere di accesso in "Doni dal Mythag" effettuando il login ogni giorno.
2. Le ricompense verranno sbloccate in sequenza in base ai giorni di accesso cumulativi del Custode. Le ricompense giornaliere di accesso si aggiorneranno alle 9:00 (GMT+8).]]
  },
  Activity_66375_ActivityName = {
    Text = "Risolutivo: Ombra Primordiale"
  },
  Activity_66375_ActivityPlot = {
    Text = [[
Il suo sguardo spazia attraverso innumerevoli dimensioni, innumerevoli figure argentate incontrano i suoi occhi.
Sono minuscole, fragili. Lottano per ricordare, fino alla morte]]
  },
  Activity_66375_ActivityStageEndContent = {
    Text = "Evento completato. Procedi con l'indagine."
  },
  Activity_66375_ActivityTips = {
    Text = "<Title:Battaglia Cooperativa: Primordiale>\nLa \"Battaglia Cooperativa: Primordiale\" consiste in 7 livelli non ripetibili che sfidano direttamente la Visione del Primordiale. I primi 3 livelli si apriranno il primo giorno dell'evento, dopodiché 1 livello si aprirà ogni 3 giorni.\nOgni volta che supererai con successo la Visione del Primordiale corrispondente, riceverai la ricompensa relativa.\nOgni tipo di Visione del Primordiale possiede molteplici cloni. Ogni volta che un Custode supera con successo un certo tipo di Visione del Primordiale, il \"Conteggio Residui Mondiali\" di quel tipo diminuirà di 1. Quando tutti i cloni di quel tipo saranno sconfitti, il livello corrispondente si chiuderà e non potrà più essere affrontato.\nTutti i livelli sono influenzati dalla \"Marea-D del D-effetto regionale: Fine\", ma ogni livello fornirà diverse Reliquie \"Nucleo puro\", che ti conferiranno potenti bonus. Inoltre, ogni livello fornirà anche una Reliquia \"Occhio della Gnosi\", che garantirà a Tawil 120 Aliemus all'inizio della battaglia, aumentando tutti i Danni, gli Scudi e gli effetti di Cura causati da Tawil del 50%.\nTutti i livelli richiedono la scelta di un'assistenza. Durante l'intero evento, ogni Custode che segui reciprocamente potrà fornirti assistenza una sola volta. Grazie all'utilizzo dell'assistenza, la ricompensa effettiva di Affinità aumenterà di un ulteriore 50% rispetto alla ricompensa base.\nI Custodi devono completare almeno l'Operazione d'Indagine 2-9 per partecipare a questo evento.\n\n<Title:Operazione d'Indagine: Capitolo Finale>\nIl corpo principale di ogni Visione del Primordiale dovrà comunque essere sconfitto nelle Operazioni d'Indagine da 9-5 a 9-11. Questi livelli speciali non hanno obiettivi, né valutazioni a stelle, non permettono l'uso della Reliquia \"Occhio della Gnosi\" né dell'assistenza, e sono più difficili.\nDopo la conclusione dell'evento \"Battaglia Cooperativa: Primordiale\", i livelli successivi dell'\"Operazione d'Indagine: Capitolo Finale\" verranno sbloccati. Quando sconfiggerai collettivamente tutti i cloni delle varie Visioni del Primordiale insieme ad altri Custodi, potrai sbloccare in anticipo i livelli corrispondenti nelle Operazioni d'Indagine da 9-5 a 9-11."
  },
  Activity_66375_BannerText = {
    Text = "Evento speciale a tempo limitato!"
  },
  Activity_66908_ActivityName = {
    Text = "Soffio di Fertilità"
  },
  Activity_66908_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Soffio di Fertilità\", i Custodi possono utilizzare formazioni preimpostate dal sistema contenenti Thais per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida di uno stage per la prima volta, è possibile riscuotere le ricompense di prova dall'interfaccia dell'evento."
  },
  Activity_67077_ActivityName = {
    Text = "Pellegrinaggio dell'Eco IX"
  },
  Activity_67077_ActivityPlot = {
    Text = "Memoria d'Illusione sigillata e archiviata, un viaggio registrato nel passato. Nei momenti del ricordo, non dimenticare di offrire il tuo reverente Tributo."
  },
  Activity_67718_ActivityName = {
    Text = "Prima che la primavera appassisca: Replica"
  },
  Activity_67718_ActivityPlot = {
    Text = [[
Le risate delle ragazze echeggiano nel giardino prima che il fuoco divampi.
Soffermati su questo splendido passato, amico mio.
Ascolta le storie della primavera mai sfiorita, narrate sottovoce.]]
  },
  Activity_67718_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente, solo \"La Casa Fiorita di Colette\" è disponibile."
  },
  Activity_67718_ActivityTips = {
    Text = "<Title:Introduzione all'Evento>\n1, Durante l'evento, i Custodi possono raccogliere tre tipi di \"Poemi\" tramite le modalità a tempo limitato \"Giardino dei Ricordi\",\"Bacio della Musa\" e gli Obiettivi. I \"Poemi\" possono essere scambiati nella \"Casa dei Fiori di Colette\" per ottenere ricompense in oggetti, inclusa la Ruota del destino SR limitata all'evento \"Fiori e Poesie d'un Tempo\",\"Nucleo puro\",\"Nucleo Luminoso\",\"Frammento Eterico\",\"Cristallo Mimetico\" e altro.\n2, Durante l'evento,\"Operazioni Speciali: Dimora di Rose\" sarà aperto gratuitamente.\n\n<Title:Durata dell'Evento>\n1, Dal 10 agosto alle 9:00 al 7 settembre alle 9:00(GMT+8), tutti i contenuti dell'evento sono disponibili.\n2, Dal 7 settembre alle 9:00 al 14 settembre alle 9:00(GMT+8), verranno conservati solo la \"Casa dei Fiori di Colette\" e gli Obiettivi; tutti gli altri contenuti sono Terminati e non più disponibili.\n\n<Title: Giardino dei Ricordi>\n1,\"Giardino dei Ricordi\" include 5 Stadi, uno sbloccato automaticamente ogni 2 giorni.\n2, Ogni sfida consumerà\"Menofina\" × 120; il successo nella sfida farà ottenere le valute dell'evento \"Poemi di Dolore\",\"Poemi di Rimpianto\" e \"Poemi di Gioia\".\n3, Dopo aver Azzerate uno Stadio, si sblocca la funzione \"Ricostituzione\" per quello Stadio. Nota: quando si utilizza la funzione \"Ricostituzione\", non è possibile ottenere Affinità.\n4, Puoi utilizzare il Supporto dell'associazione alumni e la \"Risonanza: Elegia del Giardino\" per superare i livelli più facilmente.\n5, Il giorno successivo allo sblocco di uno Stadio, si sblocca la Difficoltà Follia per quello Stadio. Completare la prima vittoria in Difficoltà Follia farà ottenere abbondanti ricompense di valuta dell'evento.\n6, Nota: le sfide in Difficoltà Follia non consumano Menofina, non possono essere Ricostituite, e le sfide ripetute dopo la prima vittoria non faranno ottenere ulteriori ricompense di valuta dell'evento.\n\n<Title: Bonus Poemi>\n1, Se i Custodi possiedono determinati Risvegliatori o Ruote del destino(non è richiesto che siano in squadra), i \"Poemi di Dolore\",\"Poemi di Rimpianto\" e \"Poemi di Gioia\" nelle ricompense delle missioni degli Stadi di \"Giardino dei Ricordi\" riceveranno un bonus di drop aggiuntivo(inclusa la Ricostituzione). I dettagli del bonus sono i seguenti:\n·Risvegliatore \"Horla\": Illuminare 0/1/2/3 e oltre, bonus 20%/30%/40%/50%\n·Ruota del destino SSR \"L'Ultimo Verso\": Ascensione 0/1/2/3 e oltre, bonus 20%/30%/40%/50%\n·Ruota del destino SR \"Fiori e Poesie d'un Tempo\": Ascensione 0/1/2/3 e oltre, bonus 20%/30%/40%/50%\n2, Il \"Bonus Poemi\" di diversi Risvegliatori o Ruote del destino viene calcolato in modo cumulativo.\n3, In particolare, le ricompense della prima vittoria in Difficoltà Follia non saranno influenzate dal \"Bonus Poemi\".\n\n<Title:Risonanza: Elegia del Giardino>\n1, I Custodi possono ottenere \"Cuore di Cenere\" completando gli Obiettivi dell'evento.\n2, Consumando \"Cuore di Cenere\", si attiva la \"Risonanza: Elegia del Giardino\", ottenendo i seguenti bonus:\n(1)Rende i Custodi più forti nella modalità evento \"Giardino dei Ricordi\", rendendo le sfide più facili.\n(2)Aumenta la valuta dell'evento ottenuta dopo aver completato le sfide di \"Giardino dei Ricordi\".\n(3)Attiva la modalità evento \"Bacio della Musa\".\n\n<Title: Bacio della Musa>\n·Dopo aver attivato la Risonanza \"Tutto Cresce\", ogni ora si ottengono automaticamente \"Poemi di Dolore\" × 60, con un massimo di accumulo di 25 ore.\n·Dopo aver attivato la Risonanza \"Verso per i Fiori\", il \"Bacio della Musa\" può ottenere ogni ora \"Poemi di Rimpianto\" × 60 aggiuntivi.\n\n<Title: Casa dei Fiori di Colette>\n1, La \"Casa dei Fiori di Colette\" dispone di tre aiuole, con i seguenti orari di apertura:\n·\"Aiuola di Iris\": apre il 10 agosto alle ore 9.\n·\"Aiuola di Campanule\": apre il 12 agosto alle ore 9.\n·\"Aiuola di Rose\": apre il 14 agosto alle ore 9.\n2, Ogni scambio consumerà\"Poemi di Dolore\"/\"Poemi di Rimpianto\"/\"Poemi di Gioia\" × 750, ottenendo casualmente cinque ricompense in oggetti dall'aiuola.\n3, Le ricompense in oggetti di ogni aiuola si dividono in \"Oggetti Speciali\" e \"Oggetti comuni\"; al momento del ripristino è possibile riportare la quantità rimanente degli Oggetti Speciali al limite massimo. Le regole specifiche sono:\n(1)Primi 2 ripristini: quando gli \"Oggetti Speciali\" non hanno più quantità rimanente, i Custodi possono scegliere di ripristinare; dopo il ripristino, la quantità rimanente di \"Oggetti Speciali\" e \"Oggetti comuni\" verrà riportata al limite massimo. In alternativa, si può scegliere di continuare a scambiare; quando anche gli \"Oggetti comuni\" non hanno più quantità rimanente, sarà necessario eseguire un ripristino per continuare a scambiare.\n(2)Dal 3° ripristino in poi: il ripristino può essere eseguito solo quando gli \"Oggetti comuni\" non hanno più quantità rimanente; il ripristino riporterà la quantità rimanente degli \"Oggetti comuni\" al limite massimo, mentre gli \"Oggetti Speciali\" non verranno più ripristinati.\n4, Dopo le 9:00 del 14 settembre(GMT+8), i \"Poemi\" rimanenti non scambiati verranno recuperati al tasso di \"Rosa dorata\" × 40 per ciascuno; i Custodi sono pregati di controllare la posta.\n\n<Title: Operazioni Speciali>\n1, Durante l'evento,\"Operazioni Speciali: Dimora di Rose\" sarà aperto gratuitamente. Ogni 2 giorni verranno introdotti nuovi eventi; dopo aver Azzerate \"Operazioni Speciali: Dimora di Rose\" si potranno ottenere Argento, la Ruota del destino SR limitata all'evento \"Fiori e Poesie d'un Tempo\" e altre ricompense negli Obiettivi. Gli Obiettivi sono disponibili solo durante il periodo dell'evento e non potranno essere completati né riscossi dopo la fine dell'evento.\n2, Al termine dell'evento, il progresso delle indagini di \"Operazioni Speciali: Dimora di Rose\" verrà conservato; se \"Operazioni Speciali: Dimora di Rose\" non è stato sbloccato durante l'evento, sarà comunque possibile sbloccarlo dopo la fine dell'evento consumando \"Punto di partenza della realtà\" ×7.\n3, Indipendentemente dal fatto che si sia durante l'evento o meno, dopo aver Azzerate \"Operazioni Speciali: Dimora di Rose\" si potrà ottenere \"Posse: Poema di Primavera\"."
  },
  Activity_67718_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_67719_ActivityName = {
    Text = "Attività di Sblocco Sconto Evento Confessione"
  },
  Activity_67721_ActivityName = {
    Text = "Prima che la primavera appassisca: Replica"
  },
  Activity_67721_ActivityPlot = {
    Text = [[
Le risate delle ragazze echeggiano nel giardino prima che il fuoco divampi.
Soffermati su questo splendido passato, amico mio.
Ascolta le storie della primavera mai sfiorita, narrate sottovoce.]]
  },
  Activity_67721_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente, solo \"La Casa Fiorita di Colette\" è disponibile."
  },
  Activity_67721_ActivityTips = {
    Text = "<Title:Panoramica dell'evento>\n1. Durante l'evento, i Custodi possono raccogliere tre tipi di \"Poemi\" attraverso le modalità a tempo limitato \"Giardino dei Ricordi\", \"Bacio della Musa\" e \"Ricompense Obiettivi\". Questi Poemi possono essere scambiati nel \"Negozio di Fiori di Colette\" per ottenere ricompense, tra cui la Ruota del destino SR limitata \"Fiori e Poesie d'un Tempo\", Nucleo Purificato, Nucleo di Lumen, Frammento di Pietra Eterica, Cristallo Mimetico e altro.\n2. Durante l'evento, \"Operazioni Speciali: Dimora della Rosa\" sarà disponibile gratuitamente.\n\n<Title:Durata dell'evento>\n1. Dal 25 agosto alle 9:00 all'8 settembre alle 9:00 (GMT+8), tutti i contenuti dell'evento saranno disponibili.\n2. Dall'8 settembre alle 9:00 al 15 settembre alle 9:00 (GMT+8), solo il \"Negozio di Fiori di Colette\" e le \"Ricompense Obiettivi\" resteranno disponibili. Tutti gli altri contenuti non saranno più accessibili.\n\n<Title: Giardino dei Ricordi>\n1. Il \"Giardino dei Ricordi\" contiene 5 stage, con uno nuovo che si sblocca automaticamente ogni 2 giorni.\n2. Ogni sfida consuma 120 Menophin. Completare con successo una sfida ricompensa con le valute evento \"Poesie di Malinconia\", \"Poemi del Rimpianto\" e \"Poemi di Gioia\".\n3. Dopo aver completato uno stage, la funzione \"Rievocazione\" per quello stage si sblocca. Nota bene: l'uso della funzione \"Rievocazione\" non concede Affinità.\n4. È possibile utilizzare gli Alumni per assistenza e attivare \"Risonanza: Elegia del Giardino\" per facilitare il completamento degli stage.\n\n<Title: Bonus Poemi>\n1. Possedere specifici Risvegliatori o Ruote del destino (non è necessario schierarli) garantisce bonus alle ricompense di \"Poesie di Malinconia\", \"Poemi del Rimpianto\" e \"Poemi di Gioia\" (inclusa la Rievocazione) ottenute dagli stage del \"Giardino dei Ricordi\". I bonus sono i seguenti:\n Risvegliatore \"Horla\": Illuminazione 0/1/2/3+, Bonus 20%/30%/40%/50%\n Ruota del destino SSR \"L'Ultimo Verso\": Ascensione 0/1/2/3+, Bonus 20%/30%/40%/50%\n Ruota del destino SR \"Fiori e Poesie d'un Tempo\": Ascensione 0/1/2/3+, Bonus 20%/30%/40%/50%\n2. I Bonus Poemi di diversi Risvegliatori o Ruote del destino sono cumulabili.\n3. Nota speciale: le ricompense del primo completamento in difficoltà Mania non sono influenzate dai Bonus Poemi.\n\n<Title:Risonanza: Elegia del Giardino>\n1. I Custodi possono ottenere \"Cuore di Cenere\" completando gli obiettivi dell'evento.\n2. Consumare \"Cuore di Cenere\" per attivare \"Risonanza: Elegia del Giardino\" garantisce i seguenti bonus:\n(1) Rende i Custodi più forti nella modalità evento \"Giardino dei Ricordi\", facilitando le sfide.\n(2) Aumenta la quantità di valuta evento ottenuta dopo aver completato le sfide del \"Giardino dei Ricordi\".\n(3) Sblocca la modalità evento \"Bacio della Musa\".\n\n<Title: Bacio della Musa>\n Dopo aver attivato la Risonanza \"Ogni Cosa Fiorisce\", si ottengono automaticamente 60 \"Poesie di Malinconia\" all'ora, con un accumulo massimo di 25 ore.\n Dopo aver attivato la Risonanza \"Versi per Fiori\", il \"Bacio della Musa\" garantisce ulteriori 60 \"Poemi del Rimpianto\" all'ora.\n\n<Title: Negozio di Fiori di Colette>\n1. Il \"Negozio di Fiori di Colette\" contiene tre giardini, con i seguenti orari di sblocco:\n Giardino degli Iris: si sblocca il 25 agosto alle 9:00.\n Giardino dei Campanelli: si sblocca il 27 agosto alle 9:00.\n Giardino delle Rose: si sblocca il 29 agosto alle 9:00.\n2. Ogni scambio consuma 750 \"Poesie di Malinconia\"/\"Poemi del Rimpianto\"/\"Poemi di Gioia\", ricompensando casualmente uno dei cinque oggetti del giardino.\n3. Le ricompense di ogni giardino sono suddivise in \"Oggetti Speciali\" e \"Oggetti Comuni\". Al ripristino, la quantità residua degli Oggetti Speciali può essere riportata al massimo. Le regole specifiche sono le seguenti:\n(1) Primi 2 ripristini: quando non rimangono \"Oggetti Speciali\", i Custodi possono scegliere di ripristinare, riportando sia gli \"Oggetti Speciali\" che gli \"Oggetti Comuni\" alla quantità massima; oppure possono continuare a scambiare. Quando anche gli \"Oggetti Comuni\" si esauriscono, è necessario un ripristino per continuare gli scambi.\n(2) Dal 3° ripristino in poi: il ripristino può essere effettuato solo quando gli \"Oggetti Comuni\" si esauriscono. Il ripristino riporta la quantità residua degli \"Oggetti Comuni\" al massimo, ma gli \"Oggetti Speciali\" non verranno più ripristinati.\n4. Dopo il 15 settembre alle 9:00 (GMT+8), eventuali \"Poemi\" non scambiati verranno automaticamente convertiti in \"Buono Rosa*40\" a un tasso fisso. Si prega di controllare la posta nel gioco.\n\n<Title: Operazioni Speciali>\n1. Durante l'evento, \"Operazioni Speciali: Dimora della Rosa\" sarà disponibile gratuitamente. Nuovi eventi verranno rilasciati ogni 2 giorni. Completare \"Operazioni Speciali: Dimora della Rosa\" permette di ottenere ricompense come Argento e la Ruota del destino SR limitata \"Fiori e Poesie d'un Tempo\" tramite le Ricompense Obiettivi. Le Ricompense Obiettivi sono disponibili solo durante il periodo dell'evento e non possono essere completate o riscattate dopo la fine dell'evento.\n2. Dopo l'evento, i progressi dell'indagine di \"Operazioni Speciali: Dimora della Rosa\" verranno conservati. Se non avete sbloccato \"Operazioni Speciali: Dimora della Rosa\" durante l'evento, potrete comunque sbloccarla dopo l'evento consumando 7 \"Soglia della Realtà\".\n3. Indipendentemente dal fatto che l'evento sia in corso o meno, completare \"Operazioni Speciali: Dimora della Rosa\" garantisce la ricompensa \"Compagnia: Offerta di Primavera\"."
  },
  Activity_67721_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_67723_ActivityName = {
    Text = "Attività di Sblocco Sconto Evento Confessione"
  },
  Activity_67725_ActivityName = {
    Text = "Evento Affinità Raddoppiata"
  },
  Activity_67726_ActivityName = {
    Text = "Pastore di Anime: Replica"
  },
  Activity_67726_ActivityPlot = {
    Text = "Egli ha sofferto per te, ha portato le tue calamità.\nPer la sua carne, sei stato guarito;\nPer la sua vita, sei stato perdonato"
  },
  Activity_67726_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente è disponibile solo la \"Vendita di beneficenza della Chiesa\"."
  },
  Activity_67726_ActivityTips = {
    Text = "<Title:Panoramica dell'evento>\n1. Durante l'evento, i Custodi possono raccogliere la valuta evento \"Coupon di Beneficenza\" attraverso le modalità a tempo limitato \"Il Sentiero della Chiesa,\" \"Benevolenza dei Cittadini\" e \"Ricompense Obiettivi.\" Questi \"Coupon di Beneficenza\" possono essere scambiati con oggetti casuali nel \"Bazar di beneficenza della Chiesa,\" inclusa la Ruota del destino SR esclusiva dell'evento \"Uomo nello specchio,\" Nucleo puro e Nucleo di Lumen.\n2. Durante l'evento, \"Spedizione Speciale: Il Colore del Sangue\" sarà disponibile gratuitamente. Completando gli obiettivi dell'evento si potrà inoltre ottenere l'avatar esclusivo dell'evento \"In Nome della Chiave d'Argento: Salvador\"!\n\n<Title:Durata dell'evento>\n1. Dal 24 marzo, 9:00 al 7 aprile, 9:00 (GMT+8), tutti i contenuti dell'evento saranno disponibili per la partecipazione.\n2. Dal 7 aprile, 9:00 al 14 aprile, 9:00 (GMT+8), solo il \"Bazar di beneficenza della Chiesa\" e le \"Ricompense Obiettivi\" resteranno disponibili; tutti gli altri contenuti saranno conclusi e inaccessibili.\n\n<Title:Il Sentiero della Chiesa>\n1. \"Il Sentiero della Chiesa\" è composto da 5 fasi, con una che si sblocca ogni 2 giorni.\n2. Ogni sfida consumerà 120 Menophin, e le sfide superate con successo garantiranno la valuta evento \"Coupon di Beneficenza.\"\n3. Dopo aver completato una fase, la funzione \"Rievocazione\" per quella fase verrà sbloccata. Nota: non è possibile ottenere Affinità utilizzando la funzione \"Rievocazione.\"\n4. È possibile utilizzare il supporto degli Alumni e \"Risonanza: Bivio dell'Anima\" per superare le fasi più facilmente.\n\n<Title:Bonus Bagliore>\n1. Sotto l'influenza del \"Bagliore dell'Anima,\" i Custodi in possesso di specifici Risvegliatori o Ruote del destino (non è necessario schierarli) possono ottenere bonus aggiuntivi sui drop dei \"Coupon di Beneficenza\" dalle ricompense delle fasi de \"Il Sentiero della Chiesa,\" inclusa la \"Rievocazione.\" I bonus specifici sono i seguenti:\nRisvegliatore \"Salvador\": Illuminazione 0/1/2/3 e oltre, bonus 20%/30%/40%/50%.\nRuota del destino SSR \"Tavola delle Scritture\": Accumulo 0/1/2/3 e oltre, bonus 20%/30%/40%/50%.\nRuota del destino SR \"Uomo nello specchio\": Accumulo 0/1/2/3 e oltre, bonus 20%/30%/40%/50%.\n2. I \"Bonus Bagliore\" di diversi Risvegliatori o Ruote del destino si accumulano tra loro.\n3. Le ricompense per il primo completamento della Difficoltà Follia non sono influenzate dai \"Bonus Bagliore.\"\n\n<Title:Risonanza: Bivio dell'Anima>\n1. I Custodi possono ottenere \"Cuore Penitente\" completando gli obiettivi dell'evento.\n2. Consumare \"Cuore Penitente\" per attivare \"Risonanza: Bivio dell'Anima\" e ottenere i seguenti vantaggi:\n(1) Rendere i Custodi più forti nelle modalità evento \"Il Sentiero della Chiesa\" e \"Spedizione Speciale: Il Colore del Sangue,\" facilitando le sfide.\n(2) Aumentare l'Affinità ottenuta dopo aver completato le sfide de \"Il Sentiero della Chiesa.\"\n(3) Attivare la modalità evento \"Benevolenza dei Cittadini.\"\n\n<Title:Benevolenza dei Cittadini>\n1. Dopo aver attivato la risonanza \"Metodo Semplice,\" si ottengono automaticamente 60 \"Coupon di Beneficenza\" all'ora, accumulabili fino a un massimo di 25 ore.\n2. Dopo aver attivato la risonanza \"Espiazione, Espiazione,\" si ottengono automaticamente 1800 Coupon rosa dorati aggiuntivi all'ora.\n\n<Title:Bazar di beneficenza della Chiesa>\n1. Il \"Bazar di beneficenza della Chiesa\" dispone di tre negozi, con i seguenti orari di apertura:\n\"La Bottega della Signora Gray\": apre il 24 marzo alle 9:00.\n\"La Fantastica Vendita di Beneficenza del Grande John\": apre il 27 marzo alle 9:00.\n\"Vendita Speciale di Smith\": apre il 30 marzo alle 9:00.\n2. Ogni scambio consumerà 750 \"Coupon di Beneficenza,\" garantendo casualmente cinque ricompense in oggetti dal negozio.\n3. Le ricompense in oggetti di ogni negozio sono suddivise in \"Oggetti Speciali\" e \"Oggetti Regolari.\" Al ripristino, le scorte rimanenti degli Oggetti Speciali possono essere reintegrate al massimo, con le seguenti regole:\n(1) Primi 2 ripristini: quando non vi sono più quantità rimanenti di \"Oggetti Speciali,\" i Custodi possono scegliere di ripristinare. Al ripristino, le quantità rimanenti sia degli \"Oggetti Speciali\" che degli \"Oggetti Regolari\" verranno riportate al massimo; in alternativa, possono continuare a scambiare, e quando anche gli \"Oggetti Regolari\" non avranno più quantità rimanenti, sarà necessario effettuare un ripristino per continuare gli scambi.\n(2) Dal 3° ripristino in poi: il ripristino può essere effettuato solo quando non vi sono più quantità rimanenti di \"Oggetti Regolari,\" e riporterà le quantità rimanenti degli \"Oggetti Regolari\" al massimo; gli \"Oggetti Speciali\" non verranno ripristinati.\n4. Dopo il 14 aprile, 9:00 (GMT+8), i \"Coupon di Beneficenza\" rimanenti verranno recuperati al tasso di cambio di \"Coupon rosa dorati*40\" per coupon. I Custodi sono pregati di controllare la posta per le conversioni.\n\n<Title:Spedizione Speciale>\n1. Durante l'evento, \"Spedizione Speciale: Il Colore del Sangue\" sarà disponibile gratuitamente.\n2. Al termine dell'evento, i progressi dell'Indagine di \"Spedizione Speciale: Il Colore del Sangue\" verranno conservati; se non è stata sbloccata durante l'evento, potrà comunque essere sbloccata successivamente consumando \"Soglia della Realtà\"*7.\n3. Sia durante che dopo l'evento, completare \"Spedizione Speciale: Il Colore del Sangue\" garantirà \"Squadra: Alba del Miracolo.\"\n\n<Title:Compensazione per la ristampa>\n1. I Custodi che hanno precedentemente sbloccato \"Spedizione Speciale: Il Colore del Sangue\" riceveranno un compenso di 700 \"Coupon di Beneficenza\" per averla sbloccata nuovamente durante questo evento di ristampa.\n2. I Custodi che hanno precedentemente ottenuto l'avatar esclusivo dell'evento \"In Nome della Chiave d'Argento: Salvador\" lo vedranno automaticamente convertito in 1 \"Invito dell'Informe\" se ottenuto nuovamente.\n3. I Custodi che hanno precedentemente ottenuto i materiali di attivazione della risonanza \"Cuore Penitente\" vedranno ogni ulteriore \"Cuore Penitente\" ottenuto automaticamente convertito in \"Coupon rosa dorati\"*5000.\n"
  },
  Activity_67726_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_67727_ActivityName = {
    Text = "Desideri Carnali: Replica"
  },
  Activity_67727_ActivityPlot = {
    Text = "I sogni sono la rivelazione di desideri sommersi. Coloro che vi indugiano saranno intrappolati dalle maree della brama, divenendo apostoli della lussuria... a meno che..."
  },
  Activity_67727_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente è disponibile solo \"Allevamento del Desiderio\"."
  },
  Activity_67727_ActivityTips = {
    Text = "<Title:Panoramica dell'evento>\n1. Durante l'evento, i Custodi possono raccogliere la valuta dell'evento \"Seme della Madre\" attraverso la modalità a tempo limitato \"Desiderio Caotico\" e le \"Ricompense obiettivo\". Il \"Seme della Madre\" può essere scambiato per ottenere ricompense in \"Desiderio di Allevamento\", tra cui la Ruota del destino SR esclusiva dell'evento \"Bacio d'Addio\", Nucleo Luminoso, Nucleo puro, Frammento Eterico, Cristallo Mimetico, ecc.\n2. Durante l'evento, il requisito di partecipazione per \"Frenesia di Allevamento\" è ridotto al completamento dell'\"Operazione\" 2-9 Normale. Non è necessario soddisfare il requisito di Affinità dei Risvegliatori per sbloccare l'\"Evento Frenesia di Allevamento\". Inoltre, la quantità di \"Punto di partenza della realtà\" richiesta è stata ridotta a solo 1!\n3. L'arrivo di un potere misterioso sembra aiutarti a creare legami più profondi con i Risvegliatori. Durante l'evento, l'Affinità ottenuta tramite tutti i metodi è raddoppiata!\n\n<Title:Desiderio Caotico>\n1. \"Desiderio Caotico\" include 10 livelli di materiali che non richiedono esplorazione, ma solo battaglie, con 1 livello che si sblocca ogni giorno.\n2. In questi livelli di materiali, otterrai direttamente il Risveglio di tutti i Risvegliatori e riceverai Reliquie preimpostate. Inoltre, dopo 6 turni, riceverai l'aiuto di Thais per una volta.\n3. Ciascuna sfida consumerà 120 Menofina, e le sfide completate con successo conferiranno materiali di potenziamento e valuta dell'evento.\n4. Dopo aver completato un livello, viene sbloccata la funzione \"Ricostituzione\" per quel livello. Nota: l'uso della funzione \"Ricostituzione\" non conferirà Affinità.\n5. Puoi usare il supporto degli Alumni per aiutarti a superare i livelli più facilmente.\n\n<Title:Bonus Cupidigia>\n1. I Custodi che possiedono determinati Risvegliatori o Ruote del destino (non è necessario schierarli in battaglia) possono ricevere un aumento di rilascio aggiuntivo di \"Seme della Madre\" nelle ricompense dei livelli di \"Desiderio Caotico\" (inclusa la Ricostituzione). I potenziamenti specifici sono i seguenti:\nRisvegliatore \"Thais\": Illuminare 0/1/2/3 e superiore, bonus 20%/30%/40%/50%\nRuota del destino SSR \"Nutrimento Misericordioso\": Ascensione 0/1/2/3 e superiore, bonus 20%/30%/40%/50%\nRuota del destino SR \"Bacio d'Addio\": Ascensione 0/1/2/3 e superiore, bonus 20%/30%/40%/50%\n2. Il \"Bonus Cupidigia\" di diversi Risvegliatori o Ruote del destino viene calcolato in modo cumulativo.\n3. Nello specifico, le ricompense della prima sfida a Difficoltà Follia non sono influenzate dal bonus sopra indicato.\n\n<Title:Desiderio di Allevamento>\n1. Ciascuno \"Scambio di Semi\" consumerà 1000 \"Seme della Madre\", conferendo casualmente cinque ricompense da \"Desiderio di Allevamento\".\n3. Le ricompense in \"Desiderio di Allevamento\" sono suddivise in \"Oggetti Speciali\" e \"Oggetti comuni\". Al momento del ripristino, la quantità rimanente delle ricompense degli Oggetti Speciali può essere riportata al limite massimo, secondo le seguenti regole:\n(1) Per i primi 4 ripristini: Quando non rimangono più \"Oggetti Speciali\", il Custode può scegliere di ripristinare. Il ripristino riporterà la quantità rimanente di \"Oggetti Speciali\" e \"Oggetti comuni\" al limite. Puoi anche scegliere di continuare a scambiare. Quando non rimangono neanche \"Oggetti comuni\", è necessario un ripristino per continuare gli scambi.\n(2) Dal 5° ripristino in poi: Un ripristino può avvenire solo quando non ci sono più \"Oggetti comuni\". Il ripristino riporterà la quantità rimanente di \"Oggetti comuni\" al limite, mentre gli \"Oggetti Speciali\" non verranno più ripristinati.\n\n<Title:Durata dell'evento>\n1. Dal 16 dicembre alle 9:00 al 30 dicembre alle 9:00 (GMT+8), tutti i contenuti della panoramica dell'evento sono disponibili per la partecipazione.\n2. Dal 30 dicembre alle 9:00 al 6 gennaio alle 9:00 (GMT+8), rimangono attivi solo \"Desiderio di Allevamento\" e le \"Ricompense obiettivo\"; tutti gli altri contenuti si concludono e non è possibile parteciparvi.\n3. Dopo il 6 gennaio alle 9:00 (GMT+8), qualsiasi \"Seme della Madre\" non scambiato verrà convertito al tasso di \"Rosa dorata*40\" per seme. Custodi, controllate la vostra posta."
  },
  Activity_67727_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_67728_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_67729_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_67731_ActivityName = {
    Text = "Banchetto di Fiamme: Replica"
  },
  Activity_67731_ActivityPlot = {
    Text = "Isarawu, la Città nel Lago, si dice sia la terra natale di Wanda.\nQuesta volta attraverserai il Portale dei Sogni per giungere alle antiche torri colme di lingue d'orologio..."
  },
  Activity_67731_ActivityStageEndContent = {
    Text = "L'evento è terminato. Al momento è disponibile solo \"Lo Scrigno del Tesoro di Wanda\"."
  },
  Activity_67731_ActivityTips = {
    Text = "<Title:Panoramica dell'evento>\n1. Durante l'evento, i Custodi possono raccogliere la valuta dell'evento \"Tibia Primordiale\", \"Tornoceras\" e \"Rovine a Spirale\" tramite la modalità a tempo limitato \"Banchetto di Fiamme\" e le \"Ricompense obiettivo\". Queste valute possono essere usate ne \"Lo scrigno dei tesori di Wanda\" per acquistare oggetti, tra cui la Ruota del destino SR esclusiva dell'evento \"Lo Sguardo di Isarawu\", Nucleo Luminoso, Nucleo puro, ecc.\n2. Durante l'evento, \"L'errante: Banchetto di Fiamme\" avrà accesso gratuito limitato, e completando gli obiettivi dell'evento si otterrà l'avatar esclusivo dell'evento \"Con la Chiave d'Argento: Wanda\"!\n\n<Title:Orario dell'evento>\n1. Dalle 9:00 del 23 settembre alle 9:00 del 7 ottobre (GMT+8), tutti i contenuti dell'evento sono disponibili.\n2. Dalle 9:00 del 7 ottobre alle 9:00 del 14 ottobre (GMT+8), saranno accessibili solo \"Lo scrigno dei tesori di Wanda\" e le ricompense obiettivo.\n\n<Title:Città nel Lago>\n1. Ci sono 7 livelli in \"Città nel Lago\", uno si sblocca automaticamente ogni giorno.\n2. Ciascuna sfida consuma 120 Menofina, e le sfide completate con successo conferiscono valuta dell'evento.\n3. Dopo aver superato un livello, si sblocca la funzione \"Ricostituzione\" per quel livello. Nota: l'uso di \"Ricostituzione\" non conferirà Affinità.\n4. Puoi usare il supporto degli Alumni e \"Risonanza: Ordine Segreto\" per facilitare il completamento dei livelli.\n\n<Title:Bonus Prezioso>\n1. Il possesso di specifici Risvegliatori o Ruote del destino (non richiesti in battaglia) garantisce rilasci aggiuntivi di valuta dell'evento nei livelli di \"Città nel Lago\", con i seguenti bonus specifici:\nRisvegliatore \"Wanda\": livelli di Illuminare 0/1/2/3+, bonus del 20%/30%/40%/50%.\nRuota del destino SSR \"Editto della Regina\": livelli di Ascensione 0/1/2/3+, bonus del 20%/30%/40%/50%.\nRuota del destino SR \"Lo Sguardo di Isarawu\": livelli di Ascensione 0/1/2/3+, bonus del 20%/30%/40%/50%.\n2. I \"Bonus Preziosi\" di diversi Risvegliatori o Ruote del destino si sommano nei calcoli.\n3. Nota: la ricompensa per il primo completamento a Difficoltà Follia non è influenzata dai Bonus Preziosi.\n\n<Title:Risonanza: Ordine Segreto>\n1. I Custodi possono ottenere \"Cuore dell'Edonismo\" completando gli obiettivi dell'evento.\n2. L'uso di \"Cuore dell'Edonismo\" attiva \"Risonanza: Ordine Segreto\", rendendo i Custodi più forti e conferendo valuta dell'evento extra in \"Città nel Lago\".\n\n<Title:L'errante>\n1. Durante l'evento, \"Banchetto di Fiamme\" sarà sbloccabile gratuitamente.\n2. Al termine dell'evento, i progressi in \"Banchetto di Fiamme\" saranno conservati, e gli eventi di operazione non completati forniranno comunque le stesse ricompense. Se \"Banchetto di Fiamme\" non viene sbloccato durante l'evento, vi si potrà accedere in seguito consumando 3 \"Punto di partenza della realtà\".\n3. Il completamento di \"Banchetto di Fiamme\" conferisce \"Posse: Banchetto della Decomposizione\", a prescindere dal periodo dell'evento.\n\n<Title:Compensazione della replica>\n1. I Custodi che avevano precedentemente sbloccato \"L'errante: Banchetto di Fiamme\" riceveranno 300 \"Tibia Primordiale\" come compensazione se sbloccato nuovamente durante questa replica.\n2. Per l'avatar esclusivo dell'evento ottenuto in precedenza \"Con la Chiave d'Argento: Wanda\", i duplicati si convertono in 2000 \"Tibia Primordiale\".\n3. Per il materiale di attivazione della risonanza ottenuto in precedenza \"Cuore dell'Edonismo\", ciascuna unità in eccesso si converte in 5000 \"Rosa dorata\".\n"
  },
  Activity_67731_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_67732_ActivityName = {
    Text = "Manuale del Detective: Replica"
  },
  Activity_67732_ActivityPlot = {
    Text = [[
In queste pagine giacciono le intuizioni temprate di un detective magistrale, forgiate in una vita dedicata a dipanare misteri.
Una guida concepita per accendere l'intuizione e affinare l'intelletto degli investigatori in erba.]]
  },
  Activity_67732_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente è disponibile solo il \"Lucky Club\"."
  },
  Activity_67732_ActivityTips = {
    Text = "<Title:Panoramica Evento>\n1. Durante il periodo dell'evento, i Custodi possono raccogliere la valuta evento \"Fiches della Vittoria\" attraverso la modalità a tempo limitato \"Racconti al chiaro di luna\" e le \"Ricompense Obiettivi\". Le \"Fiches della Vittoria\" possono essere scambiate per generose ricompense nel \"Lucky Club\", tra cui la Ruota del destino SR esclusiva dell'evento \"Roulette del Destino\", Nucleo puro, Nucleo di Lumen, Frammento di Pietra Eterica, Cristallo Mimetico, ecc.\n2. Durante il periodo dell'evento, completare le missioni nelle \"Ricompense Obiettivi\" garantirà l'avatar esclusivo dell'evento \"In Nome della Chiave d'Argento: Ryker\", la Ruota del destino SR esclusiva dell'evento \"Roulette del Destino\", Argento e una grande quantità della valuta evento \"Fiches della Vittoria\".\n3. Durante il periodo dell'evento, \"Registro Missione: Buona Caccia!\" sarà disponibile per accesso gratuito.\n\n<Title:Durata Evento>\n1. Dal 12 agosto, ore 9:00 al 26 agosto, ore 9:00 (GMT+8), tutti i contenuti dell'evento sono disponibili per la partecipazione.\n2. Dal 26 agosto, ore 9:00 al 2 settembre, ore 9:00 (GMT+8), rimarranno disponibili solo il \"Lucky Club\" e le \"Ricompense Obiettivi\"; gli altri contenuti non saranno più accessibili.\n\n<Title:Racconti al chiaro di luna>\n1. \"Racconti al chiaro di luna\" include 9 livelli, con 1 livello che si sblocca automaticamente ogni giorno.\n2. Ogni sfida consumerà 120 punti di Menofina, e affrontare livelli diversi produrrà drop di materiali differenti nonché la valuta evento \"Fiches della Vittoria\".\n3. I livelli di questo evento sono livelli di combattimento diretto per materiali che possono essere rigiocati dopo il completamento! Ogni \"Rigioca\" consumerà 120 punti di Menofina.\n4. Nota: utilizzando la funzione \"Rigioca\" non si otterrà Affinità.\n\n<Title:Bonus Fiches>\n1. I Custodi che possiedono specifici Risvegliati o Ruote del destino (non è necessario che siano nella formazione) possono ottenere drop aggiuntivi di \"Fiches della Vittoria\" nelle ricompense missione di \"Racconti al chiaro di luna\" (incluse le ripetizioni). I bonus specifici sono i seguenti:\nRisvegliato \"Ryker\": Illuminare 0/1/2/3 e oltre, bonus 20%/30%/40%/50%\nRuota del destino SSR \"Ora della Fortuna\": Accumulo 0/1/2/3 e oltre, bonus 20%/30%/40%/50%\nRuota del destino SR \"Roulette del Destino\": Accumulo 0/1/2/3 e oltre, bonus 20%/30%/40%/50%\n2. Il \"Bonus Fiches\" di diversi Risvegliati o Ruote del destino verrà calcolato in modo additivo.\n3. In particolare, la ricompensa della prima sfida della difficoltà Follia non sarà influenzata dal \"Bonus Fiches\".\n\n<Title:Lucky Club>\n1. Il \"Lucky Club\" è aperto solo dal 12 agosto, ore 9:00 al 2 settembre, ore 9:00 (GMT+8).\n2. Dopo il 2 settembre, ore 9:00 (GMT+8), le \"Fiches della Vittoria\" rimanenti non scambiate verranno recuperate al tasso di \"Buono Rosa *40\" per ogni scambio. I Custodi sono pregati di controllare la propria posta.\n\n<Title:Registro Missione>\n1. In \"Registro Missione: Buona Caccia!\", i Custodi utilizzeranno una squadra speciale che include il \"Ryker\" preimpostato dalla storia per le sfide.\n2. Completare \"Registro Missione: Buona Caccia!\" ricompenserà il nuovo oggetto chiave \"Il grido di un'arma\"."
  },
  Activity_67732_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_67733_ActivityName = {
    Text = "Sacrificio Abissale: Replica"
  },
  Activity_67733_ActivityPlot = {
    Text = [[
Sul riflesso dell'oceano profondo, il sogno del suo Re si dissolve, e il Regno Divino decade.
Ella emerge da sogni ancestrali, muovendo i passi tra le rovine di un futuro che crolla.
Interroga l'Abisso, ma l'Abisso tace.
Offre sacrifici all'Abisso, per udire soltanto la propria eco.]]
  },
  Activity_67733_ActivityStageEndContent = {
    Text = "L'evento è terminato. Al momento è disponibile solo \"Risposta dall'Abisso\"."
  },
  Activity_67733_ActivityTips = {
    Text = "<Title:Panoramica dell'evento>\n1. Durante il periodo dell'evento, i Custodi possono raccogliere la valuta dell'evento attraverso le modalità a tempo limitato \"Rinascita Divina\", \"Decreto del Sovrano\" e le \"Ricompense obbiettivi\". La valuta dell'evento può essere usata in \"L'Abisso Risponde\" per compiere offerte e ottenere ricompense oggetto, tra cui la Ruota del destino SR a tempo limitato \"Chiamata del Mare Profondo\", Pietra filosofale, Nucleo puro, Nucleo Etereo e molto altro.\n2. Durante l'evento, \"Paesaggio Onirico: Profanazione\" sarà accessibile gratuitamente. Completando gli obiettivi dell'evento si otterrà anche l'avatar a tempo limitato \"Con la Chiave d'Argento: Miryam\"!\n\n<Title:Orario dell'evento>\n1. Dal 28 luglio alle 9:00 al 18 agosto alle 9:00 (GMT+8), è possibile partecipare a tutti i contenuti dell'evento.\n2. Dal 18 agosto alle 9:00 al 25 agosto alle 9:00 (GMT+8), rimarranno disponibili solo \"L'Abisso Risponde\" e le \"Ricompense obbiettivi\"; gli altri contenuti saranno terminati e non sarà più possibile parteciparvi.\n\n<Title: Rinascita Divina>\n1. \"Rinascita Divina\" è composta da 5 livelli, con 1 livello che si sblocca automaticamente ogni 2 giorni.\n2. Ciascuna sfida consumerà 120 Menofina e le sfide completate con successo ricompenseranno con valuta dell'evento.\n3. Dopo aver superato un livello, verrà sbloccata la funzione \"Ricostituzione\" per quel livello. Attenzione: l'uso della funzione \"Ricostituzione\" non conferirà Affinità.\n4. Puoi usare il supporto dell'Associazione Alumni e la \"Risonanza: Offerta dell'Abisso\" per superare i livelli più facilmente.\n\n<Title: Dono Sacrificale>\n1. I Custodi con specifici Risvegliatori o Ruote del destino (non è necessario schierarli nella formazione) possono ottenere bonus aggiuntivi di rilascio per \"Lacrime del Sacrificatore\", \"Sangue del Sacrificatore\" e \"Midollo del Sacrificatore\" nelle ricompense delle missioni di livello di \"Rinascita Divina\" (inclusa la Ricostituzione), con i seguenti bonus:\nRisvegliatore \"Miryam\": Illuminare 0/1/2/3 e oltre, bonus del 20%/30%/40%/50%\nRuota del destino SSR \"Potere dei devoti\": Ascensione 0/1/2/3 e oltre, bonus del 20%/30%/40%/50%\nRuota del destino SR \"Chiamata del Mare Profondo\": Ascensione 0/1/2/3 e oltre, bonus del 20%/30%/40%/50%\n2. I \"Doni Sacrificali\" di diversi Risvegliatori o Ruote del destino saranno calcolati cumulativamente.\n3. Nello specifico, la ricompensa per il primo completamento della Difficoltà Follia non sarà influenzata dal \"Dono Sacrificale\".\n\n<Title:Risonanza: Offerta dell'Abisso>\n1. I Custodi possono ottenere \"Cuore della Devozione\" completando gli obiettivi dell'evento.\n2. Consumare \"Cuore della Devozione\" attiva la \"Risonanza: Offerta dell'Abisso\", garantendo i seguenti bonus:\n(1) Rende i Custodi più forti nella modalità dell'evento \"Rinascita Divina\", rendendo le sfide più facili.\n(2) Aumenta la valuta dell'evento ottenuta dopo aver completato le sfide di \"Rinascita Divina\".\n(3) Attiva la modalità dell'evento \"Decreto del Sovrano\".\n\n<Title: Decreto del Sovrano>\nDopo aver attivato la risonanza \"Prova del Sacrificio\", riceverai automaticamente 60 \"Lacrime del Sacrificatore\" all'ora, fino a un massimo accumulabile di 25 ore.\n\n<Title: L'Abisso Risponde>\n1. \"L'Abisso Risponde\" comprende tre altari, con i seguenti orari di apertura:\n\"Altare delle Lacrime\": dal 28 luglio alle 9:00 al 25 agosto alle 9:00.\n\"Altare del Sangue\": dal 30 luglio alle 9:00 al 25 agosto alle 9:00.\n\"Altare delle Anime\": dal 1 agosto alle 9:00 al 25 agosto alle 9:00.\n2. Ciascuna offerta consumerà 1000 \"Lacrime del Sacrificatore\"/\"Sangue del Sacrificatore\"/\"Midollo del Sacrificatore\", conferendo casualmente cinque ricompense oggetto dall'altare.\n3. Le ricompense oggetto di ciascun altare sono suddivise in \"Oggetti Speciali\" e \"Oggetti comuni\". Al momento del ripristino, puoi ripristinare la quantità rimanente delle ricompense oggetto designate fino al limite massimo, secondo le seguenti regole specifiche:\n(1) Per i primi 2 ripristini: quando gli \"Oggetti Speciali\" non hanno più quantità rimanente, i Custodi possono scegliere di ripristinare, riportando le quantità rimanenti sia degli \"Oggetti Speciali\" sia degli \"Oggetti comuni\" al limite massimo; possono anche scegliere di continuare a offrire oggetti. Quando anche gli \"Oggetti comuni\" non hanno più quantità rimanente, è necessario un ripristino per continuare a offrire oggetti.\n(2) A partire dal 3º ripristino: il ripristino può essere effettuato solo quando gli \"Oggetti comuni\" non hanno più quantità rimanente, riportando la quantità rimanente degli \"Oggetti comuni\" al limite massimo, e gli \"Oggetti Speciali\" non verranno più ripristinati.\n\n<Title: Paesaggio Onirico>\n1. Durante l'evento, \"Paesaggio Onirico: Profanazione\" sarà disponibile gratuitamente.\n2. Al termine dell'evento, i progressi di esplorazione di \"Paesaggio Onirico: Profanazione\" saranno mantenuti. Se \"Paesaggio Onirico: Profanazione\" non è stato sbloccato durante l'evento, potrà comunque essere sbloccato al termine consumando \"Punto di partenza della realtà\" *7.\n3. Indipendentemente dal fatto che avvenga durante l'evento o meno, completare \"Paesaggio Onirico: Profanazione\" conferirà \"Posse: Festival delle maree\".\n\n<Title:Compensazione della replica>\n1. I Custodi che hanno precedentemente sbloccato \"Paesaggio Onirico: Profanazione\" riceveranno un compenso di \"Lacrime del Sacrificatore\" *700 quando lo sbloccheranno nuovamente durante questa replica dell'evento.\n2. Per i Custodi che hanno precedentemente ottenuto l'avatar a tempo limitato \"Con la Chiave d'Argento: Miryam\", ottenerlo di nuovo lo convertirà automaticamente in \"Invito dell'Informe\" *1.\n3. Per i Custodi che hanno precedentemente ottenuto il materiale di attivazione della risonanza \"Cuore della Devozione\", ciascun \"Cuore della Devozione\" aggiuntivo si convertirà automaticamente in \"Rosa dorata\" *5000.\n"
  },
  Activity_67733_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_67734_ActivityName = {
    Text = "Sinfonia Invisibile: Replica"
  },
  Activity_67734_ActivityPlot = {
    Text = "La sinfonia è l'arte dell'intreccio; i percorsi di diversi strumenti si intrecciano in un motivo elaborato.\nNella sua tela, ogni nota svolge il proprio ruolo.\nAscolta, una sinfonia senza pari sta per iniziare."
  },
  Activity_67734_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente è disponibile solo il \"Palazzo del Sonno\"."
  },
  Activity_67734_ActivityTips = {
    Text = "<Title:Panoramica Evento>\n1. Durante l'evento, i Custodi possono raccogliere la valuta evento \"Sonata dell'Euforia\" attraverso la modalità a tempo limitato \"Suono Risonante\" e le \"Ricompense Obiettivi\". La \"Sonata dell'Euforia\" può essere scambiata per generose ricompense nel \"Palazzo dei Sogni\", tra cui l'esclusiva SR Ruota del destino dell'evento \"Esibizione Infinita\", Nucleo puro, Nucleo di Lumen, Frammenti di Pietra del Saggio e Cristalli Mimetici.\n2. Durante l'evento, completando le missioni delle \"Ricompense Obiettivi\" si otterranno l'avatar esclusivo dell'evento \"In Nome della Chiave d'Argento: Hameln\", l'esclusiva SR Ruota del destino dell'evento \"Esibizione Infinita\", Argento e una grande quantità di valuta evento \"Sonata dell'Euforia\".\n\n<Title:Durata Evento>\n1. Dal 9 settembre, ore 9:00 al 23 settembre, ore 9:00 (GMT+8), tutti i contenuti dell'evento saranno disponibili per la partecipazione.\n2. Dal 23 settembre, ore 9:00 al 30 settembre, ore 9:00 (GMT+8), solo il \"Palazzo dei Sogni\" e le \"Ricompense Obiettivi\" rimarranno attivi; gli altri contenuti non saranno più disponibili.\n\n<Title:Suono Risonante>\n1. \"Suono Risonante\" è composto da 9 livelli, con un livello che si sblocca automaticamente ogni giorno.\n2. Ogni sfida consuma 120 Menofina. Oltre a ottenere diversi materiali sfidando livelli differenti, i partecipanti riceveranno anche la valuta evento \"Sonata dell'Euforia\".\n3. I livelli dell'evento sono livelli materiali di combattimento diretto e possono essere ripetuti dopo il completamento! Ogni \"Ripeti\" consuma 120 Menofina.\n4. Nota: quando si utilizza la funzione \"Ripeti\", non è possibile ottenere Affinità.\n\n<Title:Bonus Sonata>\n1. I Custodi in possesso di specifici Risvegliati o Ruote del destino (non è necessario che siano schierati) possono ottenere drop aggiuntivi di \"Sonata dell'Euforia\" nelle ricompense missione dei livelli di \"Suono Risonante\" (incluse le ripetizioni). I bonus specifici sono i seguenti:\nRisvegliato \"Hameln\": Illuminare 0/1/2/3 e oltre, bonus 20%/30%/40%/50%\nSSR Ruota del destino \"Requiem Eterno\": Accumulo 0/1/2/3 e oltre, bonus 20%/30%/40%/50%\nSR Ruota del destino \"Esibizione Infinita\": Accumulo 0/1/2/3 e oltre, bonus 20%/30%/40%/50%\n2. Il \"Bonus Sonata\" da diversi Risvegliati o Ruote del destino verrà calcolato in modo cumulativo.\n3. In particolare, la ricompensa per il primo completamento della Difficoltà Follia non sarà influenzata dal \"Bonus Sonata\".\n\n<Title:Palazzo dei Sogni>\n1. Il \"Palazzo dei Sogni\" è aperto solo dal 9 settembre, ore 9:00 al 30 settembre, ore 9:00 (GMT+8).\n2. Dopo il 30 settembre, ore 9:00 (GMT+8), le \"Sonate dell'Euforia\" rimanenti non scambiate verranno recuperate al tasso di \"Certificati Rosa *40\" per scambio. I Custodi sono pregati di controllare la propria posta."
  },
  Activity_67734_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_67735_ActivityName = {
    Text = "Desideri Carnali: Replica"
  },
  Activity_67735_ActivityPlot = {
    Text = "I sogni sono la rivelazione di desideri sommersi. Coloro che vi indugiano saranno intrappolati dalle maree della brama, divenendo apostoli della lussuria... a meno che..."
  },
  Activity_67735_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente è disponibile solo \"Allevamento del Desiderio\"."
  },
  Activity_67735_ActivityTips = {
    Text = "<Title:Panoramica dell'evento>\n1. Durante l'evento, i Custodi possono raccogliere la valuta dell'evento \"Seme dell'Abbondanza\" attraverso la modalità a tempo limitato \"Desiderio Caotico\" e le \"Ricompense obiettivi\". \"Seme dell'Abbondanza\" può essere scambiato con ricompense in \"Progenie della Lussuria\", tra cui l'esclusiva Ruota del destino SR dell'evento \"Bacio d'Addio\", Nucleo Luminoso, Nucleo puro, Frammento Eterico, Cristallo Mimetico e altri.\n2. Durante l'evento, i requisiti di partecipazione per \"Frenesia Riproduttiva\" sono ridotti al completamento di Storia principale: 1-2: Normale, e il requisito di affinità del Risvegliatore non è necessario per sbloccare l'\"Evento Frenesia Riproduttiva\". Inoltre, il numero richiesto di \"Punto di partenza della realtà\" è ridotto a 1!\n3. Una forza misteriosa sembra aiutarti a stabilire un legame più profondo con i Risvegliatori, raddoppiando l'affinità ottenuta attraverso qualsiasi mezzo durante l'evento!\n\n<Title:Desiderio Caotico>\n1. \"Desiderio Caotico\" è composto da 10 livelli di materiali che non richiedono esplorazione e presentano combattimenti diretti, con un livello che si apre ogni giorno.\n2. In questi livelli di materiali, tutti i Risvegliatori saranno rinvigoriti ed equipaggiati con Reliquie preimpostate. Inoltre, dopo 6 turni, riceverai assistenza da Thais una volta.\n3. Ciascuna sfida consumerà 120 Menofina e le sfide completate con successo conferiranno materiali e valuta dell'evento.\n4. Dopo aver superato un livello, la funzione \"Ricostituzione\" per quel livello sarà sbloccata. Nota bene: l'utilizzo della funzione \"Ricostituzione\" non conferirà affinità.\n5. Puoi utilizzare il supporto per aiutarti a superare i livelli più facilmente.\n\n<Title:Bonus Desiderio>\n1. I Custodi con specifici Risvegliatori o Ruote del destino (non è necessario schierarli) possono ricevere bonus di ottenimento aggiuntivi per \"Seme dell'Abbondanza\" nelle ricompense delle missioni di livello di \"Desiderio Caotico\" (inclusa la ricostituzione), con i seguenti bonus specifici:\nRisvegliatore \"Thais\": Illuminare 0/1/2/3 e superiore, bonus del 20%/30%/40%/50%\nRuota del destino SSR \"Nutrimento Misericordioso\": Ascensione 0/1/2/3 e superiore, bonus del 20%/30%/40%/50%\nRuota del destino SR \"Bacio d'Addio\": Ascensione 0/1/2/3 e superiore, bonus del 20%/30%/40%/50%\n2. I \"Bonus Bramosia\" di diversi Risvegliatori o Ruote del destino sono calcolati in modo additivo.\n3. In particolare, le ricompense per la sfida di primo completamento a Difficoltà Follia non saranno influenzate dai suddetti bonus.\n\n<Title:Progenie della Lussuria>\n1. Ogni \"Seme di Scambio\" consumerà 750 \"Seme dell'Abbondanza\" e conferirà casualmente cinque ricompense oggetto da \"Progenie della Lussuria\".\n3. Le ricompense oggetto di \"Progenie della Lussuria\" sono suddivise in \"Oggetti Speciali\" e \"Oggetti comuni\". Al momento del ripristino, la quantità rimanente delle ricompense degli oggetti speciali può essere reimpostata al limite massimo, con le seguenti regole specifiche:\n(1) Per i primi 4 ripristini: quando non rimangono più \"Oggetti Speciali\", i Custodi possono scegliere di ripristinare, reimpostando le quantità rimanenti sia degli \"Oggetti Speciali\" che degli \"Oggetti comuni\" al limite massimo. Possono anche scegliere di continuare a scambiare; quando non ci sono più \"Oggetti comuni\", è obbligatorio effettuare un ripristino per continuare gli scambi.\n(2) Per il 5° ripristino e successivi: è possibile effettuare un ripristino solo quando non rimangono più \"Oggetti comuni\", il che riporterà le quantità rimanenti di \"Oggetti comuni\" al limite massimo; gli \"Oggetti Speciali\" non verranno ripristinati.\n\n<Title:Durata dell'evento>\n1. Dal 15 dicembre alle 9:00 al 29 dicembre alle 9:00 (GMT+8), è possibile partecipare a tutti i contenuti della panoramica dell'evento.\n2. Dal 29 dicembre alle 9:00 al 5 gennaio alle 9:00 (GMT+8), rimarranno disponibili solo \"Progenie della Lussuria\" e le \"Ricompense obiettivi\", e gli altri contenuti non saranno più disponibili per la partecipazione.\n3. Dopo il 5 gennaio alle 9:00 (GMT+8), tutti i \"Seme dell'Abbondanza\" non scambiati saranno convertiti al tasso di \"Rosa dorata *40\" per ogni scambio; controlla la posta per le notifiche."
  },
  Activity_67735_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_67736_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_67737_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_67738_ActivityName = {
    Text = "Evento Affinità Raddoppiata"
  },
  Activity_67739_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_67741_ActivityName = {
    Text = "La Magia delle Storie: Replica"
  },
  Activity_67741_ActivityPlot = {
    Text = "I compiti assegnati da Doll non sono mai semplici.\nAnche se lei ricorda ripetutamente a tutti di \"divertirsi\", come può il Custode non sentirsi nervoso quando porta un gruppo di Risvegliati fuori per la prima volta?\nMa ricordati di \"divertirti\", d'accordo."
  },
  Activity_67741_ActivityStageEndContent = {
    Text = "L'evento è terminato. Al momento è disponibile solo il \"Negozio di Copioni Magici\"."
  },
  Activity_67741_ActivityTips = {
    Text = "<Title:Panoramica dell'evento>\n1. La modalità evento \"La Magia delle Storie\" è stata temporaneamente riaperta. I Custodi possono nuovamente ottenere la Ruota del destino esclusiva dell'evento \"Magia da 35mm\" e l'avatar esclusivo dell'evento \"In Nome della Chiave d'Argento: Lily\" attraverso l'\"Emporio del Codice Arcano\" e le \"Ricompense Obiettivi\"!\n2. Durante il periodo dell'evento, \"Registrazione Speciale: La Magia delle Storie\" sarà disponibile con Accesso libero limitato.\n\n<Title:Mistero del Copione>\n1. \"Mistero del Copione\" contiene 9 livelli di materiali, con 1 livello che si apre automaticamente ogni giorno.\n2. Ogni sfida consuma 120 Menophin, e il completamento con successo garantisce valuta evento.\n3. Al completamento di un livello, la funzione \"Rievocazione\" per quel livello viene sbloccata. Nota: utilizzando la funzione \"Rievocazione\" non si otterrà Affinità.\n4. È possibile utilizzare l'assistenza degli Alumnis e \"Risonanza: Password del Regista\" per facilitare il completamento dei livelli.\n\n<Title:Bonus Ispirazione>\n1. I Custodi che possiedono specifici Risvegliati o Ruote del destino (non è necessario schierarli) possono ottenere bonus aggiuntivi di \"Ispirazione alla Deriva\" nelle missioni dei livelli di \"Mistero del Copione\" (inclusa la Rievocazione). I dettagli sono i seguenti:\nRisvegliato \"Lily\": Illuminazione 0/1/2/3 e superiore, bonus del 20%/30%/40%/50%\nRuota del destino SSR \"Grazia Attraverso il Dolore\": Sovrapposizione 0/1/2/3 e superiore, bonus del 20%/30%/40%/50%\nRuota del destino SR \"Magia da 35mm\": Sovrapposizione 0/1/2/3 e superiore, bonus del 20%/30%/40%/50%\n2. I \"Bonus Ispirazione\" di diversi Risvegliati o Ruote del destino vengono calcolati in modo additivo.\n3. Da notare che la ricompensa del primo completamento della Difficoltà Follia non sarà influenzata dai bonus sopra indicati.\n\n<Title:Risonanza: Password del Regista>\n1. I Custodi possono ottenere \"Cuore della deduzione\" completando gli obiettivi dell'evento.\n2. Consumando \"Cuore della deduzione\" per attivare \"Risonanza: Password del Regista,\" i Custodi potranno diventare più forti nelle attività \"Mistero del Copione\" e \"Registrazione Speciale: La Magia delle Storie.\"\n\n<Title:Compensazione per Riapertura>\n1. I Custodi che hanno precedentemente sbloccato \"Registrazione Speciale: La Magia delle Storie\" riceveranno una compensazione di \"Ispirazione alla Deriva\" *700 quando la sbloccheranno nuovamente durante questo evento di riapertura.\nI Custodi che hanno precedentemente ottenuto l'avatar esclusivo dell'evento \"In Nome della Chiave d'Argento: Lily\" lo convertiranno automaticamente in \"Ispirazione alla Deriva\" *2000 in caso di acquisizione ripetuta.\nI Custodi che hanno precedentemente ottenuto il materiale di attivazione della risonanza \"Cuore della deduzione\" convertiranno automaticamente ogni \"Cuore della deduzione\" in eccesso in \"Scritto della Rosa\" *5000.\n\n<Title:Durata dell'evento>\n1. Dal 13 gennaio, 9:00 al 27 gennaio, 9:00 (GMT+8), tutti i contenuti nella panoramica dell'evento sono disponibili per la partecipazione.\n2. Dal 27 gennaio, 9:00 al 3 febbraio, 9:00 (GMT+8), solo l'\"Emporio del Codice Arcano\" e le \"Ricompense Obiettivi\" rimarranno disponibili; gli altri contenuti saranno terminati e non sarà possibile parteciparvi.\n3. Dopo il 3 febbraio, 9:00 (GMT+8), qualsiasi \"Ispirazione alla Deriva\" residua non scambiata verrà recuperata al tasso di 40 \"Scritto della Rosa\" per scambio. Custodi, tenete d'occhio la vostra posta."
  },
  Activity_67741_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_67742_ActivityName = {
    Text = "Epistola alla Rosa: Replica"
  },
  Activity_67742_ActivityPlot = {
    Text = "Splendidi diamanti dorati, perle abbaglianti...\nInnumerevoli ornamenti stravaganti le davano l'illusione di essere un'imperatrice.\nOra, è determinata a preservare questa illusione per sempre."
  },
  Activity_67742_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente è disponibile solo la \"Celebrazione Dorata Rossa\"."
  },
  Activity_67742_ActivityTips = {
    Text = "<Title:Panoramica Evento>\n1. Durante il periodo dell'evento, i Custodi potranno raccogliere la valuta evento \"Ventaglio di Piume dell'Uccello Spiritico\" attraverso la modalità a tempo limitato \"Memorie della Rosa\" e le \"Ricompense Obiettivi\". Il \"Ventaglio di Piume dell'Uccello Spiritico\" potrà essere scambiato con generose ricompense nel \"Festival Rosso Dorato\", tra cui la Ruota del destino SR esclusiva dell'evento \"Milioni di sguardi amorevoli\", Pure Core, Luminous Core, Aetheric Shard e Mimetic Crystal.\n2. Durante il periodo dell'evento, completando le missioni delle \"Ricompense Obiettivi\" si otterranno l'avatar esclusivo dell'evento \"In Nome della Chiave d'Argento: Sorel\", la Ruota del destino SR esclusiva dell'evento \"Milioni di sguardi amorevoli\", Silver e una grande quantità di valuta evento \"Ventaglio di Piume dell'Uccello Spiritico\".\n3. Durante il periodo dell'evento, \"Operazioni Speciali: Tributo alla Rosa\" sarà accessibile gratuitamente.\n\n<Title:Memorie della Rosa>\n1. \"Memorie della Rosa\" contiene 9 livelli, con 1 livello che si sblocca automaticamente ogni giorno.\n2. Ogni sfida consumerà 120 punti di Menophin. Affrontare livelli diversi produrrà materiali differenti e garantirà anche la valuta evento \"Ventaglio di Piume dell'Uccello Spiritico\".\n3. Dopo aver completato un livello, la funzione \"Rievocazione\" per quel livello verrà sbloccata. Nota bene: utilizzare la funzione \"Rievocazione\" non garantirà Affinità.\n4. È possibile utilizzare l'assistenza degli Alumni per superare i livelli più facilmente.\n\n<Title:Bonus Ventaglio di Piume>\n1. I Custodi in possesso di specifici Risvegliatori o Ruote del destino (non è necessario che siano schierati in battaglia) potranno ricevere bonus aggiuntivi di drop per il \"Ventaglio di Piume dell'Uccello Spiritico\" nelle ricompense delle missioni di \"Memorie della Rosa\" (inclusa la Rievocazione), come segue:\nRisvegliatore \"Sorel\": Illuminazione 0/1/2/3+, bonus 20%/30%/40%/50%\nRuota del destino SSR \"By Rose Alone\": Sovrapposizione 0/1/2/3+, bonus 20%/30%/40%/50%\nRuota del destino SR \"Milioni di sguardi amorevoli\": Sovrapposizione 0/1/2/3+, bonus 20%/30%/40%/50%\n2. Il \"Bonus Ventaglio di Piume\" di diversi Risvegliatori o Ruote del destino viene calcolato in modo additivo.\n3. Da notare che le ricompense del primo completamento della Difficoltà Follia non saranno influenzate dai bonus sopra indicati.\n\n<Title:Compensazione per Riemissione>\n1. Durante il periodo dell'evento, i Custodi che hanno precedentemente sbloccato \"Operazioni Speciali: Tributo alla Rosa\" riceveranno un compenso di \"Ventaglio di Piume dell'Uccello Spiritico\" *700 al momento del nuovo sblocco.\nI Custodi che hanno precedentemente ottenuto l'avatar esclusivo dell'evento \"In Nome della Chiave d'Argento: Sorel\" convertiranno automaticamente i duplicati in \"Ventaglio di Piume dell'Uccello Spiritico\" *2000.\n\n<Title:Durata Evento>\n1. 27 gennaio, 9:00 - 10 febbraio, 9:00 (GMT+8), tutti i contenuti dell'evento sono disponibili per la partecipazione.\n2. 10 febbraio, 9:00 - 17 febbraio, 9:00 (GMT+8), rimarranno disponibili solo il \"Festival Rosso Dorato\" e le \"Ricompense Obiettivi\", mentre gli altri contenuti saranno terminati e non sarà possibile parteciparvi.\n3. Dopo il 17 febbraio, 9:00 (GMT+8), tutti i \"Ventaglio di Piume dell'Uccello Spiritico\" rimanenti e non scambiati verranno recuperati al tasso di \"Rose Gold Coupon *40\" per ogni scambio. Si consiglia ai Custodi di controllare la propria posta."
  },
  Activity_67742_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_67743_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_67744_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_67744_ActivityPlot = {
    Text = "Signore e signori.\nLa dolce notte ha sollevato il suo sipario — preparate la vostra bevanda migliore.\nQuesta è una lunga storia. Concedeteci di narrarla con calma."
  },
  Activity_67745_ActivityName = {
    Text = "Quando la Neve si Scioglie: Replica"
  },
  Activity_67745_ActivityPlot = {
    Text = "La neve a Elworth non si scioglie mai, proprio come il suo odio.\nQuando le mani del futuro e del passato si intrecciano, il guerriero alzerà la sua lama e caricherà contro il destino per vendetta.\nQuando affronterà le onde nere, tu sarai il suo vessillo."
  },
  Activity_67745_ActivityStageEndContent = {
    Text = "L'evento è terminato. Solo \"Fauci Giganti della Montagna\" è disponibile ora."
  },
  Activity_67745_ActivityTips = {
    Text = "<Title:Introduzione all'Evento>\n1, Durante l'evento, i Custodi possono raccogliere tre tipi di \"Boccioli\" tramite la modalità a tempo limitato \"Ambizione Bestiale\" e \"Obiettivi\". I \"Boccioli\" possono essere scambiati nelle \"Fauci della Montagna\" per ottenere ricompense, tra cui la Ruota del destino SR limitata all'evento \"Finché la Neve si Scioglierà\",\"Nucleo puro\",\"Nucleo Luminoso\",\"Frammento Eterico\",\"Cristallo Mimetico\" e altro.\n2, Durante l'evento,\"Operazioni Speciali: Il Ritornato di Elworth\" sarà disponibile gratuitamente.\n\n<Title:Durata dell'Evento>\n1, Dal 13 luglio alle 9:00 al 10 agosto alle 9:00(GMT+8), tutti i contenuti dell'evento sono disponibili.\n2, Dal 10 agosto alle 9:00 al 17 agosto alle 9:00(GMT+8), saranno disponibili solo \"Fauci della Montagna\" e \"Obiettivi\"; tutti gli altri contenuti saranno Terminati e non potranno essere partecipati.\n\n<Title: Ambizione Bestiale>\n1,\"Ambizione Bestiale\" contiene 5 Stadi, uno dei quali si sblocca automaticamente ogni 2 giorni.\n2, Ogni sfida consumerà\"Menofina\" × 120; completando la sfida si otterranno le valute evento \"Bocciolo ghiacciato\",\"Bocciolo d'Argento Gelato\" e \"Germoglio di Luce Solare\".\n3, Dopo aver Azzera uno Stadio, si sblocca la funzione \"Ricostituzione\" per quello Stadio. Nota: quando si utilizza la funzione \"Ricostituzione\", non è possibile ottenere Affinità.\n4, Puoi utilizzare il Supporto dell'associazione alumni e \"Risonanza: Divorare Montagne\" per superare gli Stadi più facilmente.\n5, Nota: le sfide in Difficoltà Follia non consumano Menofina, non possono essere ricostituite e le sfide ripetute dopo la prima non forniranno ulteriori valute evento.\n\n<Title: Bonus Boccioli>\n1, I Custodi che possiedono determinati Risvegliatori o Ruote del destino(non è richiesto che siano in formazione) possono ottenere un bonus aggiuntivo sui \"Bocciolo ghiacciato\",\"Bocciolo d'Argento Gelato\" e \"Germoglio di Luce Solare\" nelle ricompense delle missioni degli Stadi di \"Ambizione Bestiale\"(inclusa la Ricostituzione). I dettagli del bonus sono i seguenti:\n·Risvegliatore \"Helot-catena\": Illuminare 0/1/2/3 e oltre, bonus 20%/30%/40%/50%\n·Ruota del destino SSR \"Annegare nel Cremisi\": Ascensione 0/1/2/3 e oltre, bonus 20%/30%/40%/50%\n·Ruota del destino SR \"Finché la Neve si Scioglierà\": Ascensione 0/1/2/3 e oltre, bonus 20%/30%/40%/50%\n2, Il \"Bonus Boccioli\" di diversi Risvegliatori o Ruote del destino viene calcolato in modo cumulativo.\n3, In particolare, le ricompense della prima vittoria in Difficoltà Follia non sono influenzate dal \"Bonus Boccioli\".\n\n<Title:Risonanza: Divorare Montagne>\n1, I Custodi possono ottenere il \"Cuore divorante\" completando gli obiettivi dell'evento.\n2, Consumando il \"Cuore divorante\", si attiva \"Risonanza: Divorare Montagne\", che rende i Custodi più forti nella modalità evento \"Ambizione Bestiale\", rendendo le sfide più facili.\n\n<Title: Fauci della Montagna>\n1, Le \"Fauci della Montagna\" hanno tre negozi di scambio, con i seguenti orari di apertura:\n·\"Ambizione Insaziabile\": apertura il 13 luglio alle 9:00.\n·\"Furia della Vendetta\": apertura il 15 luglio alle 9:00.\n·\"Speranza di resurrezione\": apertura il 17 luglio alle 9:00.\n2, Ogni scambio consumerà\"Bocciolo ghiacciato\"/\"Bocciolo d'Argento Gelato\"/\"Germoglio di Luce Solare\" × 750, ottenendo casualmente cinque premi dal negozio di scambio.\n3, I premi di ogni negozio di scambio sono divisi in \"Oggetti Speciali\" e \"Oggetti comuni\". Il ripristino può riportare la quantità Rimanente degli Oggetti Speciali al massimo; le regole specifiche sono:\n(1) Primi 2 ripristini: quando gli \"Oggetti Speciali\" non hanno più quantità Rimanente, i Custodi possono scegliere di ripristinare, riportando la quantità Rimanente di \"Oggetti Speciali\" e \"Oggetti comuni\" al massimo; oppure possono scegliere di continuare a scambiare, e quando anche gli \"Oggetti comuni\" non hanno più quantità Rimanente, è necessario ripristinare per continuare a scambiare.\n(2) Dal 3° ripristino in poi: il ripristino è possibile solo quando gli \"Oggetti comuni\" non hanno più quantità Rimanente; il ripristino riporterà la quantità Rimanente degli \"Oggetti comuni\" al massimo, mentre gli \"Oggetti Speciali\" non verranno più ripristinati.\n4, Dopo le 9:00 del 17 agosto(GMT+8), i \"Boccioli\" Rimanenti non scambiati verranno recuperati al ritmo di \"Rosa dorata\" × 40 per ciascuno. I Custodi sono pregati di controllare la propria posta.\n\n<Title: Operazioni Speciali>\n1, Durante l'evento,\"Operazioni Speciali: Il Ritornato di Elworth\" sarà disponibile gratuitamente. Dopo aver Azzera \"Operazioni Speciali: Il Ritornato di Elworth\" si potranno ottenere \"Argento\", la Ruota del destino SR limitata all'evento \"Finché la Neve si Scioglierà\" e altre ricompense negli Obiettivi. Gli Obiettivi sono disponibili solo durante il periodo dell'evento e non potranno essere completati o riscossi dopo la fine dell'evento.\n2, Dopo la fine dell'evento, il progresso d'indagine di \"Operazioni Speciali: Il Ritornato di Elworth\" verrà conservato. Se \"Operazioni Speciali: Il Ritornato di Elworth\" non è stato sbloccato durante l'evento, sarà comunque possibile sbloccarlo dopo la fine dell'evento consumando \"Punto di partenza della realtà\" × 7.\n3, Indipendentemente dal periodo dell'evento, dopo aver Azzera \"Operazioni Speciali: Il Ritornato di Elworth\" si potrà ottenere \"Posse: La Risolutezza delle Montagne\"."
  },
  Activity_67745_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_67746_ActivityName = {
    Text = "Portale di Tutti i Reami: Replica"
  },
  Activity_67746_ActivityPlot = {
    Text = "Nessuno sa da quanto tempo ella monti silenziosa la guardia alla Porta degli estremi.\nNon ha mai inteso manifestarsi in alcun mondo tangibile, né lasciarsi trascinare da alcuna corrente spazio-temporale.\nLà, presso la Porta, è rimasta indisturbata —\nFino all'istante in cui i suoi occhi hanno incontrato i tuoi."
  },
  Activity_67746_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente è disponibile solo \"Eco\"."
  },
  Activity_67746_ActivityTips = {
    Text = "<Title:Panoramica dell'Evento>\n1. Durante il periodo dell'evento, i Custodi possono raccogliere la valuta evento \"Lancetta della Fine\" attraverso le modalità a tempo limitato \"Test finale\" e \"Ricompense Obiettivi.\" La \"Lancetta della Fine\" può essere scambiata per ricche ricompense in \"Eco,\" tra cui la Ruota del destino SR esclusiva dell'evento \"Porta della Verità,\" Nucleo puro, Nucleo di Lumen, Frammento di Pietra Eterica, Cristallo Mimetico, ecc.\n2. Durante il periodo dell'evento, completando le missioni delle \"Ricompense Obiettivi\" si otterranno l'avatar esclusivo dell'evento \"In Nome della Chiave d'Argento: Tawil,\" la Ruota del destino SR esclusiva dell'evento \"Porta della Verità,\" Argento e una grande quantità di valuta evento \"Lancetta della Fine.\"\n\n<Title:Durata dell'Evento>\n1. Dal 3 novembre, 9:00 al 17 novembre, 9:00 (GMT+8), tutti i contenuti dell'evento sono disponibili per la partecipazione.\n2. Dal 17 novembre, 9:00 al 24 novembre, 9:00 (GMT+8), rimarranno solo \"Eco\" e \"Ricompense Obiettivi,\" e gli altri contenuti non saranno più disponibili per la partecipazione.\n\n<Title:Test finale>\n1. Il \"Test finale\" comprende 9 livelli, con 1 livello che si sblocca automaticamente ogni giorno.\n2. Ogni sfida consumerà 120 punti di Menophin, e sfidare livelli diversi produrrà diversi materiali come ricompensa nonché la valuta evento \"Lancetta della Fine.\"\n3. I livelli di questo evento sono livelli di combattimento diretto per materiali che possono essere rigiocati dopo il completamento! Ogni \"Rievocazione\" consumerà 120 punti di Menophin.\n4. Nota: l'uso della funzione \"Rievocazione\" non conferirà Affinità.\n\n<Title:Bonus Lancetta della Fine>\n1. I Custodi che possiedono specifici Risvegliati o Ruote del destino (non è necessario che siano nella formazione) possono ottenere ricompense aggiuntive di \"Lancetta della Fine\" nelle ricompense delle missioni del \"Test finale\" (incluse le repliche). I bonus specifici sono i seguenti:\nRisvegliato \"Tawil\": Illuminare 0/1/2/3 e oltre, bonus 20%/30%/40%/50%\nRuota del destino SSR \"Ruota Invisibile\": Sovrapposizione 0/1/2/3 e oltre, bonus 20%/30%/40%/50%\nRuota del destino SR \"Porta della Verità\": Sovrapposizione 0/1/2/3 e oltre, bonus 20%/30%/40%/50%\n2. I \"Bonus Lancetta della Fine\" di diversi Risvegliati o Ruote del destino saranno calcolati in modo additivo.\n3. Nello specifico, la ricompensa per il primo completamento della Difficoltà Follia non sarà influenzata dal \"Bonus Lancetta della Fine.\"\n\n<Title:Eco>\n1. \"Eco\" è aperto solo dal 3 novembre, 9:00 al 24 novembre, 9:00 (GMT+8).\n2. Dopo il 24 novembre, 9:00 (GMT+8), qualsiasi \"Lancetta della Fine\" rimanente e non scambiata sarà convertita al tasso di \"Buono Rosa *40\" per ogni scambio. Controllate la posta e riscuotete in tempo."
  },
  Activity_67746_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_67746_UnlockConditionExplanation = {
    Text = "Si sblocca dopo aver completato la Storia Principale 2-9: Normale"
  },
  Activity_67748_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_67749_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_68349_ActivityName = {
    Text = "Oltre le Stelle: Pre-ordine a Tempo Limitato"
  },
  Activity_68349_ActivityTips = {
    Text = "<Title:Oltre le Stelle: Pre-ordine a Tempo Limitato>\nQuesto evento di pre-ordine a tempo limitato include 8 pacchetti regalo. Il primo pacchetto può essere riscattato gratuitamente, mentre i pacchetti dal 2° all'8° richiedono l'acquisto di \"Oltre le Stelle: Pre-ordine a Tempo Limitato\" prima di poter essere riscattati.\nAcquistando \"Oltre le Stelle: Pre-ordine a Tempo Limitato\", riceverai immediatamente la ricompensa del 2° pacchetto regalo. I pacchetti successivi dovranno essere riscattati dopo uno specifico periodo di attesa.\nL'acquisto di \"Oltre le Stelle: Pre-ordine a Tempo Limitato\" è a tempo limitato e non potrà essere completato dopo la scadenza. Custode, tieni presente questo quando prendi la tua decisione."
  },
  Activity_68374_ActivityName = {
    Text = "Cofanetto regalo del Passaggio del Solstizio"
  },
  Activity_68374_ActivityPlot = {
    Text = "Un cofanetto regalo fornito dai Mythag per la celebrazione del Passaggio del Solstizio. Né il vento né il gelo possono distruggere la volontà dei Mythag di resistere alla Dissoluzione. Nella luce festosa del fuoco, le anime che si sostengono a vicenda proteggeranno tutti coloro che rifiutano di cedere al Fato."
  },
  Activity_68375_ActivityName = {
    Text = "Confezione regalo speciale anniversario"
  },
  Activity_68375_ActivityPlot = {
    Text = "Rimodellato dalla Tecnologia di chip d'argento, il suo Sguardo assume nuove forme per accompagnarti. In ogni momento dell'ultimo anno, è stato con te."
  },
  Activity_68405_ActivityName = {
    Text = "Il Ritorno del Sovrano"
  },
  Activity_68405_ActivityPlot = {
    Text = "Nell'infinito desiderio dei desideri, si desta brevemente dal suo lungo Dormiveglia e rivolge uno sguardo autentico a questo mondo opaco.\nNella vita eterna, quello sguardo è così fugace"
  },
  Activity_68405_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente è disponibile solo \"Abisso della Consapevolezza\"."
  },
  Activity_68405_ActivityTips = {
    Text = "<Title:Panoramica dell'Evento>\n1. Durante l'evento, i Custodi possono raccogliere le valute evento \"Pensieri Esausti,\" \"Pensieri Tristi\" e \"Pensieri Gioiosi\" attraverso le meccaniche a tempo limitato \"Sguardo dell'Aequor\" e \"Ricompense Obiettivi.\" Queste valute possono essere utilizzate per acquistare oggetti nell'\"Abisso Cosciente,\" tra cui l'esclusiva SR Ruota del destino dell'evento \"Trono di Pietra Azzurra,\" Nucleo di Lumen, Nucleo puro, Frammento di Pietra Eterica e Cristallo Mimetico.\n2. Durante l'evento, completando gli obiettivi dell'evento si otterranno anche l'avatar esclusivo dell'evento \"In Nome della Chiave d'Argento: Tulu,\" l'esclusiva SR Ruota del destino dell'evento \"Trono di Pietra Azzurra,\" Argento e una grande quantità di valuta evento!\n\n<Title:Durata dell'Evento>\n1. Dal 30 dicembre alle 9:00 al 13 gennaio alle 9:00 (GMT+8), tutte le attività dell'evento sono disponibili.\n2. Dal 13 gennaio alle 9:00 al 20 gennaio alle 9:00 (GMT+8), sono disponibili solo l'\"Abisso Cosciente\" e le ricompense obiettivi.\n\n<Title:Sguardo dell'Aequor>\n1. \"Sguardo dell'Aequor\" è composto da 5 livelli, con un livello che si sblocca automaticamente ogni 2 giorni.\n2. Ogni sfida consumerà 120 Menofina e il completamento con successo garantirà valuta evento.\n3. Al completamento di un livello, verrà sbloccata la funzione \"Rievocazione\" per quel livello. Nota bene: non è possibile ottenere Affinità utilizzando la funzione \"Rievocazione.\"\n4. È possibile utilizzare l'assistenza degli Alumni per superare i livelli più facilmente.\n\n<Title:Bonus Pensieri>\n1. I Custodi in possesso di specifici Risvegliati o Ruote del destino (non è necessario che siano schierati) possono ricevere bonus aggiuntivi di drop per la valuta evento nelle missioni dei livelli di \"Sguardo dell'Aequor.\" I bonus specifici sono i seguenti:\nRisvegliato \"Tulu\": Illuminare 0/1/2/3 e oltre, bonus 20%/30%/40%/50%.\nSSR Ruota del destino \"Inno al Sovrano\": Livello 0/1/2/3 e oltre, bonus 20%/30%/40%/50%.\nSR Ruota del destino \"Trono di Pietra Azzurra\": Livello 0/1/2/3 e oltre, bonus 20%/30%/40%/50%.\n2. Il \"Bonus Pensieri\" di diversi Risvegliati o Ruote del destino viene calcolato in modo cumulativo.\n3. Da notare che la ricompensa per il primo completamento delle sfide a Difficoltà Follia non sarà influenzata dal \"Bonus Pensieri.\"\n\n<Title:Abisso Cosciente>\n1. L'\"Abisso Cosciente\" è aperto solo dal 30 dicembre alle 9:00 al 20 gennaio alle 9:00 (GMT+8).\n2. Dopo il 20 gennaio alle 9:00 (GMT+8), tutti i \"Pensieri Esausti,\" \"Pensieri Tristi\" e \"Pensieri Gioiosi\" rimanenti non scambiati verranno recuperati al tasso di \"Buoni Rosa*40\" ciascuno. Custodi, controllate la vostra posta."
  },
  Activity_68405_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_68406_ActivityName = {
    Text = "Sepolto nella Memoria"
  },
  Activity_68406_ActivityPlot = {
    Text = "Le persone seppelliscono i propri desideri nel profondo dei ricordi, indossando maschere illusorie per adattarsi al mondo.\nAscolta, le grida di ciò che è coperto dal guscio di carne e sangue risuonano nella nebbia della memoria.\nSvuota la mente, abbandona la carne, per incontrare il tuo vero io."
  },
  Activity_68406_ActivityStageEndContent = {
    Text = "L'evento è terminato, attualmente è possibile partecipare solo alla \"Sala di Terapia Neurale\""
  },
  Activity_68406_ActivityTips = {
    Text = "<Title:Panoramica dell'evento>\n1. Durante l'evento, i Custodi possono raccogliere la valuta dell'evento attraverso la modalità a tempo limitato \"Sollievo dalla Paura\" e le \"Ricompense obbiettivi\". La valuta dell'evento può essere scambiata nella \"Sala di Terapia Neurale\" per ricompense oggetto, inclusa la Ruota del destino SR esclusiva dell'evento \"Pendolo Ipnotico\", Pietra filosofale, Nucleo puro, Nucleo Luminoso e molto altro.\n\n<Title:Durata dell'evento>\n1. Dal 7 aprile alle 9:00 al 21 aprile alle 9:00 (GMT+8), è possibile partecipare a tutti i contenuti dell'evento.\n2. Dal 21 aprile alle 9:00 al 28 aprile alle 9:00 (GMT+8), rimarranno disponibili solo la \"Sala di Terapia Neurale\" e le \"Ricompense obbiettivi\"; tutti gli altri contenuti saranno terminati e non saranno più accessibili.\n\n<Title:Sollievo dalla Paura>\n1. \"Sollievo dalla Paura\" contiene 5 livelli, con 1 livello che si sblocca automaticamente ogni 2 giorni.\n2. Ciascuna sfida consuma 120 Menofina e superare la sfida conferisce valuta dell'evento.\n3. Dopo aver superato un livello, viene sbloccata la funzione \"Ricostituzione\" per quel livello. Nota: l'uso della funzione \"Ricostituzione\" non conferisce Affinità.\n4. È possibile utilizzare il supporto dell'Associazione Alumni per aiutarti a superare i livelli più facilmente.\n\n<Title:Bonus dell'evento>\n1. I Custodi che possiedono specifici Risvegliatori o Ruote del destino (non è necessario schierarli) possono ottenere bonus aggiuntivi di rilascio per i \"Referti diagnostici\" nelle missioni di livello di \"Sollievo dalla Paura\" (inclusa la Ricostituzione). I bonus specifici sono i seguenti:\nRisvegliatore \"Clementine\": Illuminare 0/1/2/3 e oltre, bonus del 20%/30%/40%/50%\nRuota del destino SSR \"Angoscia Velata\": Grado di Ascensione 0/1/2/3 e oltre, bonus del 20%/30%/40%/50%\nRuota del destino SR \"Pendolo Ipnotico\": Grado di Ascensione 0/1/2/3 e oltre, bonus del 20%/30%/40%/50%\n2. I bonus dei diversi Risvegliatori o Ruote del destino nel \"Bonus dell'evento\" sono calcolati in modo cumulativo.\n3. In particolare, la ricompensa per il primo completamento della sfida a difficoltà Follia non sarà influenzata dal \"Bonus dell'evento\".\n\n<Title:Sala di Terapia Neurale>\n1. Ogni volta che si effettua \"Invia Rapporto\" vengono consumati 1.000 \"Referti diagnostici\" e vengono concesse casualmente cinque ricompense oggetto dalla \"Sala di Terapia Neurale\".\n2. Le ricompense oggetto nella \"Sala di Terapia Neurale\" sono suddivise in \"Oggetti Speciali\" e \"Oggetti normali\". Il ripristino consente di riportare la quantità rimanente di ricompense oggetto speciali al limite massimo. Le regole specifiche sono:\n(1) I primi 5 ripristini: quando non rimane alcuna quantità di \"Oggetti Speciali\", i Custodi possono scegliere di ripristinare, riportando la quantità rimanente di \"Oggetti Speciali\" e \"Oggetti normali\" al limite; possono anche scegliere di continuare a scambiare, e quando non rimane alcuna quantità di \"Oggetti normali\", è necessario un ripristino per continuare a scambiare.\n(2) Dal 6º ripristino in poi: i ripristini possono avvenire solo quando non rimane alcuna quantità di \"Oggetti normali\", riportando la quantità rimanente di \"Oggetti normali\" al limite; gli \"Oggetti Speciali\" non verranno ripristinati.\n3. Dopo il 28 aprile alle 9:00 (GMT+8), i \"Referti diagnostici\" rimasti non riscattati saranno convertiti al tasso di ciascuno per \"Rosa dorata*40\". Custodi, assicuratevi di controllare la vostra casella di posta."
  },
  Activity_68406_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_68407_ActivityName = {
    Text = "Statistica principale scelta casualmente tra Tasso Crit., Danno Crit., Livello di Ricarica della Chiave d'Argento o Livello Ricarica Aliemus."
  },
  Activity_68407_ActivityPlot = {
    Text = "Statistica principale scelta casualmente tra Tasso Crit., Danno Crit., Livello di Ricarica della Chiave d'Argento o Livello Ricarica Aliemus."
  },
  Activity_68407_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente è disponibile solo \"Testo Temporaneo\"."
  },
  Activity_68407_ActivityTips = {
    Text = [[
<Title:Riepilogo Evento>
Testo Temporaneo]]
  },
  Activity_68407_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_68409_ActivityName = {
    Text = "Statistica principale scelta casualmente tra Tasso Crit., Danno Crit., Livello di Ricarica della Chiave d'Argento o Livello Ricarica Aliemus."
  },
  Activity_68409_ActivityPlot = {
    Text = "Statistica principale scelta casualmente tra Tasso Crit., Danno Crit., Livello di Ricarica della Chiave d'Argento o Livello Ricarica Aliemus."
  },
  Activity_68409_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente è disponibile solo \"Testo Temporaneo\"."
  },
  Activity_68409_ActivityTips = {
    Text = [[
<Title:Riepilogo Evento>
Testo Temporaneo]]
  },
  Activity_68409_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_68410_ActivityName = {
    Text = "Fantasma della Città Piovosa"
  },
  Activity_68410_ActivityPlot = {
    Text = "Un incontro predestinato ti attende nella pioggia umida e nebbiosa. Conosci il suo nome e il suo volto, e la sua voce ancora ti culla in una sensazione di quiete. \nMa ricorda: solo dèi e diavoli sono così disperati nel voler soddisfare i desideri umani. \nProva a indovinare. Chi è lei?"
  },
  Activity_68410_ActivityStageEndContent = {
    Text = "L'evento è terminato. Ora puoi partecipare solo al \"Forziere della Strega\"."
  },
  Activity_68410_ActivityTips = {
    Text = "<Title:Panoramica dell'evento>\n1. Durante l'evento, i Custodi possono raccogliere valuta dell'evento attraverso la modalità a tempo limitato \"Bottega della Strega\" e le \"Ricompense obiettivo\". La valuta dell'evento può essere utilizzata nella \"Tesoreria della Strega\" per effettuare scambi e ottenere ricompense, tra cui la Ruota del destino SR limitata dell'evento \"Cappello a Tesa Larga della Strega\", Pietra filosofale, Nucleo puro e Nucleo Luminoso.\n2. Durante l'evento, \"Registro di dispaccio speciale: Ombra di Città di Renny\" sarà aperto gratuitamente, e completando gli obiettivi dell'attività potrai anche ottenere l'avatar limitato dell'evento \"Con la Chiave d'Argento: Narciso\"!\n\n<Title:Durata dell'evento>\n1. Dalle 9:00 del 24 febbraio alle 9:00 del 10 marzo (GMT+8), tutti i contenuti dell'evento sono disponibili per la partecipazione.\n2. Dalle 9:00 del 10 marzo alle 9:00 del 17 marzo (GMT+8), rimarranno disponibili solo la \"Tesoreria della Strega\" e le \"Ricompense obiettivo\"; gli altri contenuti saranno terminati e non disponibili.\n\n<Title:Bottega della Strega>\n1. La \"Bottega della Strega\" contiene 5 livelli, con 1 livello che si apre automaticamente ogni 2 giorni.\n2. Ciascuna sfida consuma 120 Menofina, e le sfide completate con successo conferiranno valuta dell'evento.\n3. Dopo aver completato il livello, viene sbloccata la funzione \"Rivisita\" per quel livello. Nota: l'uso della funzione \"Rivisita\" non conferisce Affinità.\n4. Puoi usare il supporto degli Alumni per completare i livelli più facilmente.\n\n<Title:Bonus dell'evento>\n1. I Custodi che possiedono determinati Risvegliatori o Ruote del destino (non è necessario schierarli) possono ottenere bonus aggiuntivi di rilascio (inclusa la Rivisita) per \"Teschio di Bestia Pallida\", \"Teschio di Bestia Ombrosa\" e \"Teschio di Bestia Cremisi\" nelle ricompense delle missioni della \"Bottega della Strega\". I bonus specifici sono i seguenti:\nRisvegliatore \"Narciso\": Illuminare 0/1/2/3 o superiore, bonus: 20%/30%/40%/50%\nRuota del destino SSR \"Collezione più preziosa\": Sovrapposizione 0/1/2/3 o superiore, bonus: 20%/30%/40%/50%\nRuota del destino SR \"Cappello a Tesa Larga della Strega\": Sovrapposizione 0/1/2/3 o superiore, bonus: 20%/30%/40%/50%\n2. I \"Bonus dell'evento\" di diversi Risvegliatori o Ruote del destino vengono calcolati in modo cumulativo.\n3. Nello specifico, le ricompense per il primo completamento delle sfide a Difficoltà Follia non saranno influenzate dai \"Bonus dell'evento\".\n\n<Title:Tesoreria della Strega>\n1. Ci sono tre \"Tesorerie della Strega\", che si aprono nei seguenti orari:\n\"Delizia del Conforto\": 24 febbraio alle 9:00 ~ 17 marzo alle 9:00.\n\"Segreti Grandiosi\": 26 febbraio alle 9:00 ~ 17 marzo alle 9:00.\n\"Merci Preziose\": 28 febbraio alle 9:00 ~ 17 marzo alle 9:00.\n2. Ciascuno scambio consuma 750 \"Teschio di Bestia Pallida\"/\"Teschio di Bestia Ombrosa\"/\"Teschio di Bestia Cremisi\", conferendo casualmente cinque ricompense dalla tesoreria.\n3. Le ricompense di ciascuna tesoreria sono divise in \"Oggetti Speciali\" e \"Oggetti comuni\", e il ripristino consente di riportare la quantità rimanente delle ricompense specificate al limite massimo. Le regole specifiche sono:\n(1) Per i primi 2 ripristini: Quando gli \"Oggetti Speciali\" non hanno più quantità rimanente, i Custodi possono scegliere di ripristinare, riportando la quantità rimanente di \"Oggetti Speciali\" e \"Oggetti comuni\" al limite; possono anche scegliere di continuare a scambiare. Quando anche gli \"Oggetti comuni\" hanno esaurito la quantità rimanente, è necessario ripristinare per continuare gli scambi.\n(2) Dal 3° ripristino in poi: Il ripristino può essere effettuato solo quando gli \"Oggetti comuni\" non hanno più quantità rimanente, e riporterà la quantità rimanente degli \"Oggetti comuni\" al limite; gli \"Oggetti Speciali\" non verranno più ripristinati.\n\n<Title:Registro di dispaccio speciale>\n1. Durante l'evento, \"Registro di dispaccio speciale: Ombra di Città di Renny\" sarà aperto gratuitamente.\n2. Al termine dell'evento, i progressi dell'operazione di \"Registro di dispaccio speciale: Ombra di Città di Renny\" saranno mantenuti. Se non è stato sbloccato durante l'evento, potrà comunque essere sbloccato dopo l'evento consumando \"Punto di partenza della realtà\"*7.\n3. Indipendentemente dal fatto che sia durante l'evento o meno, completare \"Registro di dispaccio speciale: Ombra di Città di Renny\" conferirà sempre \"Posse: Vera Forma della Nebbia\"."
  },
  Activity_68410_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_68411_ActivityName = {
    Text = "Statistica principale scelta casualmente tra Tasso Crit., Danno Crit., Livello di Ricarica della Chiave d'Argento o Livello Ricarica Aliemus."
  },
  Activity_68411_ActivityPlot = {
    Text = "Statistica principale scelta casualmente tra Tasso Crit., Danno Crit., Livello di Ricarica della Chiave d'Argento o Livello Ricarica Aliemus."
  },
  Activity_68411_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente è disponibile solo \"Testo Temporaneo\"."
  },
  Activity_68411_ActivityTips = {
    Text = [[
<Title:Riepilogo Evento>
Testo Temporaneo]]
  },
  Activity_68411_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_70438_ActivityName = {
    Text = "Legge del Gatto Uzzah"
  },
  Activity_70438_ActivityPlot = {
    Text = "Con l'avvicinarsi del Festival del Desiderio di Capodanno, tutti sono concentrati sui preparativi per le celebrazioni, senza notare le macchie scure negli angoli che si contorcono furtivamente. Il minuscolo prigioniero si è liquefatto ed è fuggito dalla gabbia.\nCon il tremolio delle fenditure dimensionali, la palla di pelo nera inizia a dividersi... Un vasto mare di gatti neri sta divorando l'intero campus!\nInizialmente avevi intenzione di ignorare la cosa, delegando il bizzarro evento alla segreteria scolastica.\nMa considerando che rilasciano Argento e Biglietti d'Oro, hai cambiato idea."
  },
  Activity_70438_ActivityTips = {
    Text = "<Title:Panoramica dell'Evento>\nL'evento di gioco \"Legge del Gatto Uzzah\" è disponibile per un tempo limitato! Durante l'evento, i Custodi possono malmenare i gatti del campus in \"Danza Caotica dei Gatti\" e ottenere grandi quantità di Argenti e Coupon Rosa!\n\n<Title:Durata dell'Evento>\n24 gennaio, 9:00 - 5 febbraio, 9:00 (GMT+8). Durante il periodo dell'evento, puoi partecipare ai livelli della \"Danza Caotica dei Gatti\" sbloccati ogni giorno. I livelli completati non possono essere rigiocati.\n\n<Title:Danza Caotica dei Gatti>\n1. \"Danza Caotica dei Gatti\" è composta da 12 livelli, con livelli differenti che si aprono ogni giorno. I livelli completati non possono essere rigiocati.\n2. Ogni sfida non consuma Menofina e, al completamento di un livello, riceverai Nuclei puri, Argenti e Coupon Rosa.\n3. L'assistenza degli Alumni non è disponibile in questi livelli.\n4. Nei livelli del giorno, ogni Risvegliato può partecipare solo una volta.\n5. I livelli di ogni giorno richiedono reami specifici per le sfide:\n24 gennaio: Reame del Caos\n25 gennaio: Reame Aequor\n26 gennaio: Reame Caro\n27 gennaio: Reame Ultra\n28 gennaio: Nessuna Restrizione\n29 gennaio: Nessuna Restrizione\n30 gennaio: Reame del Caos e Reame Aequor\n31 gennaio: Reame Caro e Reame Ultra\n1 febbraio: Reame del Caos e Reame Caro\n2 febbraio: Reame Aequor e Reame Ultra\n3 febbraio: Reame del Caos e Reame Ultra\n4 febbraio: Reame Caro e Reame Aequor"
  },
  Activity_70438_BannerText = {
    Text = "Evento speciale a tempo limitato!"
  },
  Activity_71095_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_71095_ActivityTips = {
    Text = "<Title:Condizioni di Partecipazione>\nCompletare \"Operazione d'Indagine\" 2-9 (Normale) per partecipare.\n<Title:Evento d'Indagine>\nDurante il periodo dell'evento, un nuovo Evento d'Indagine di \"Magia delle Storie\" verrà lanciato ogni giorno. I Custodi potranno sbloccare e indagare senza consumare inventario. Dopo aver completato l'Evento d'Indagine, si potranno ottenere ricompense come Nucleo puro, Distintivo d'investigazione e Esperienza del Custode.\nAl termine dell'evento, i progressi d'indagine di \"Magia delle Storie\" verranno conservati. I Custodi potranno consumare D-gemma nel Registro Speciale per sbloccare le indagini non completate. Completare gli eventi d'indagine non terminati durante il periodo dell'evento garantirà comunque ricompense coerenti con quelle dell'evento.<Title:Ricompense a Tempo Limitato>\nDurante l'evento saranno disponibili ricompense a tempo limitato. I Custodi potranno ottenere Nucleo puro, Pietra filosofale e Argento dopo aver completato \"Magia delle Storie\" (modalità Normale) e i relativi eventi d'indagine! Le ricompense a tempo limitato sono disponibili solo durante il periodo dell'evento e non potranno essere completate o riscattate al termine dello stesso."
  },
  Activity_71097_ActivityName = {
    Text = "Statistica principale scelta casualmente tra Tasso Crit., Danno Crit., Livello di Ricarica della Chiave d'Argento o Livello Ricarica Aliemus."
  },
  Activity_71097_ActivityPlot = {
    Text = "Statistica principale scelta casualmente tra Tasso Crit., Danno Crit., Livello di Ricarica della Chiave d'Argento o Livello Ricarica Aliemus."
  },
  Activity_71097_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente è disponibile solo \"Testo Temporaneo\"."
  },
  Activity_71097_ActivityTips = {
    Text = [[
<Title:Riepilogo Evento>
Testo Temporaneo]]
  },
  Activity_71097_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_71098_ActivityName = {
    Text = "A un passo di distanza: Replica"
  },
  Activity_71098_ActivityPlot = {
    Text = "Lei resta sempre un passo avanti rispetto al mondo.\nUn passo, due passi — le sue impronte illuminano il sentiero per tutti.\nEppure gli stolti dimenticano troppo facilmente:\nLa distanza tra genio e follia\nè di appena mezzo passo."
  },
  Activity_71098_ActivityStageEndContent = {
    Text = "L'evento è terminato; attualmente è possibile partecipare solo a \"Insegnamento del Mentore\"."
  },
  Activity_71098_ActivityTips = {
    Text = "<Title:Panoramica dell'evento>\nDurante il periodo dell'evento, i Custodi possono raccogliere la valuta evento \"Parti di Bambola\" attraverso la modalità a tempo limitato \"Porta dell'Oblio\" e le \"Ricompense Obiettivi\". Le \"Parti di Bambola\" possono essere scambiate negli \"Insegnamenti del Mentore\" per ricompense che includono la Ruota del destino SR esclusiva dell'evento \"Bastone del Pastore\", Nucleo di Lumen, Nucleo Puro, Frammenti di Pietra del Saggio, Cristallo Mimetico e altro ancora.\n\n<Title:Porta dell'Oblio>\n1. La \"Porta dell'Oblio\" contiene 9 fasi di materiali che prevedono combattimento diretto senza esplorazione, con una che si apre ogni giorno.\n2. Ogni sfida consuma 120 Menophin, e le sfide superate con successo garantiscono materiali di addestramento e valuta evento.\n3. Dopo aver completato una fase, la funzione \"Rievocazione\" per quella fase viene sbloccata. Nota: la funzione \"Rievocazione\" non garantisce Affinità.\n4. È possibile utilizzare il supporto degli Alumni per superare le fasi più facilmente.\n\n<Title:Bonus Parti di Bambola>\n1. I Custodi in possesso di specifici Risvegliatori o Ruote del destino (non è necessario schierarli) possono ottenere bonus aggiuntivi sui drop delle \"Parti di Bambola\" nelle ricompense delle fasi della \"Porta dell'Oblio\" (inclusa la Rievocazione). I bonus specifici sono i seguenti:\nRisvegliatore \"Doll: Inferno\": Illuminazione 0/1/2/3 e oltre, bonus 20%/30%/40%/50%\nRuota del destino SSR \"Marionetta dell'Oblio\": Ascensione 0/1/2/3 e oltre, bonus 20%/30%/40%/50%\nRuota del destino SR \"Bastone del Pastore\": Ascensione 0/1/2/3 e oltre, bonus 20%/30%/40%/50%\n2. I \"Bonus Parti di Bambola\" di diversi Risvegliatori o Ruote del destino vengono calcolati in modo cumulativo.\n3. In particolare, le ricompense per il primo completamento della Difficoltà Follia non saranno influenzate da questi bonus.\n\n<Title:Insegnamenti del Mentore>\n1. Ogni \"Scambio Parti\" consuma 750 \"Parti di Bambola,\" garantendo casualmente cinque oggetti dagli \"Insegnamenti del Mentore.\"\n2. Le ricompense in oggetti degli \"Insegnamenti del Mentore\" sono suddivise in \"Oggetti Speciali\" e \"Oggetti Comuni.\" Al ripristino, la quantità rimanente delle ricompense in oggetti speciali può essere riportata al massimo. Le regole specifiche sono:\n(1) Primi 5 ripristini: quando gli \"Oggetti Speciali\" sono esauriti, i Custodi possono scegliere di ripristinare, riportando le quantità rimanenti sia degli \"Oggetti Speciali\" che degli \"Oggetti Comuni\" al massimo; in alternativa, possono continuare a scambiare. Quando gli \"Oggetti Comuni\" sono esauriti, è necessario un ripristino per continuare gli scambi.\n(2) Dal 6° ripristino in poi: il ripristino può essere effettuato solo quando gli \"Oggetti Comuni\" sono esauriti, e riporterà la quantità rimanente degli \"Oggetti Comuni\" al massimo, mentre gli \"Oggetti Speciali\" non verranno ripristinati.\n\n<Title:Durata dell'evento>\n1. Dal 16 giugno, 9:00 al 30 giugno, 9:00 (GMT+8), tutti i contenuti della Panoramica dell'evento sono disponibili.\n2. Dal 30 giugno, 9:00 al 7 luglio, 9:00 (GMT+8), solo gli \"Insegnamenti del Mentore\" e le \"Ricompense Obiettivi\" resteranno disponibili; tutti gli altri contenuti termineranno e diventeranno inaccessibili.\n3. Dopo il 7 luglio, 9:00 (GMT+8), le \"Parti di Bambola\" rimanenti non scambiate verranno recuperate al tasso di 40 Scrip Rosa per parte. Custodi, controllate la posta."
  },
  Activity_71098_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_71100_ActivityName = {
    Text = "Il Ritorno del Sovrano"
  },
  Activity_71100_ActivityPlot = {
    Text = "Nell'infinito desiderio dei desideri, si desta brevemente dal suo lungo Dormiveglia e rivolge uno sguardo autentico a questo mondo opaco.\nNella vita eterna, quello sguardo è così fugace"
  },
  Activity_71100_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente è disponibile solo \"Abisso della Consapevolezza\"."
  },
  Activity_71100_ActivityTips = {
    Text = "<Title:Panoramica dell'Evento>\n1. Durante l'evento, i Custodi possono raccogliere le valute evento \"Pensieri Esausti,\" \"Pensieri Tristi\" e \"Pensieri Gioiosi\" attraverso le meccaniche a tempo limitato \"Sguardo dell'Aequor\" e \"Ricompense Obiettivi.\" Le valute evento possono essere utilizzate per acquistare oggetti nell'\"Epifania dell'Abisso,\" tra cui l'esclusiva SR Ruota del destino dell'evento \"Trono di Pietra Azzurra,\" Nucleo di Lumen, Nucleo puro, Frammento di Pietra Eterica, Cristallo Mimetico, ecc.\n2. Durante l'evento, completando gli obiettivi dell'evento si otterranno anche l'avatar esclusivo dell'evento \"In Nome della Chiave d'Argento: Caecus,\" l'esclusiva SR Ruota del destino dell'evento \"Trono di Pietra Azzurra,\" Argento e una grande quantità di valuta evento!\n\n<Title:Durata dell'Evento>\n1. Dal 30 dicembre, 9:00 al 13 gennaio, 9:00 (GMT+8), è possibile partecipare a tutte le meccaniche dell'evento.\n2. Dal 13 gennaio, 9:00 al 20 gennaio, 9:00 (GMT+8), è possibile partecipare solo all'\"Epifania dell'Abisso\" e alle ricompense obiettivi.\n\n<Title:Sguardo dell'Aequor>\n1. \"Sguardo dell'Aequor\" ha 5 livelli, con 1 che si sblocca automaticamente ogni 2 giorni.\n2. Ogni sfida consumerà 120 Menofina e il completamento con successo garantirà valuta evento.\n3. Al completamento di un livello, verrà sbloccata la funzione \"Rievocazione\" per quel livello. Nota bene: l'uso della funzione \"Rievocazione\" non garantirà Affinità.\n4. È possibile utilizzare l'assistenza degli Alumni per superare i livelli più facilmente.\n\n<Title:Bonus Pensieri>\n1. I Custodi in possesso di specifici Risvegliati o Ruote del destino (non è necessario che siano nella formazione) possono ottenere bonus aggiuntivi di drop per le ricompense in valuta evento nelle missioni dei livelli di \"Sguardo dell'Aequor,\" con i bonus specifici indicati di seguito:\nRisvegliato \"Tulu\": Illuminare 0/1/2/3 e oltre, bonus 20%/30%/40%/50%.\nSSR Ruota del destino \"Inno al Sovrano\": Livello 0/1/2/3 e oltre, bonus 20%/30%/40%/50%.\nSR Ruota del destino \"Trono di Pietra Azzurra\": Livello 0/1/2/3 e oltre, bonus 20%/30%/40%/50%.\n2. Il \"Bonus Pensieri\" di diversi Risvegliati o Ruote del destino verrà calcolato in modo additivo.\n3. Da notare che la ricompensa per il primo completamento delle sfide a Difficoltà Follia non sarà influenzata dal \"Bonus Pensieri\".\n\n<Title:Epifania dell'Abisso>\n1. L'\"Epifania dell'Abisso\" è aperta solo dal 30 dicembre, 9:00 al 20 gennaio, 9:00 (GMT+8).\n2. Dopo il 20 gennaio, 9:00 (GMT+8), tutti i \"Pensieri Esausti,\" \"Pensieri Tristi\" e \"Pensieri Gioiosi\" non scambiati verranno recuperati al tasso di \"40 Buoni Rosa per scambio.\" Si consiglia ai Custodi di controllare la posta per le notifiche."
  },
  Activity_71100_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_71101_ActivityName = {
    Text = "Statistica principale scelta casualmente tra Tasso Crit., Danno Crit., Livello di Ricarica della Chiave d'Argento o Livello Ricarica Aliemus."
  },
  Activity_71101_ActivityPlot = {
    Text = "Statistica principale scelta casualmente tra Tasso Crit., Danno Crit., Livello di Ricarica della Chiave d'Argento o Livello Ricarica Aliemus."
  },
  Activity_71101_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente è disponibile solo \"Testo Temporaneo\"."
  },
  Activity_71101_ActivityTips = {
    Text = [[
<Title:Riepilogo Evento>
Testo Temporaneo]]
  },
  Activity_71101_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_71102_ActivityName = {
    Text = "La Magia delle Storie: Replica"
  },
  Activity_71102_ActivityPlot = {
    Text = "I compiti assegnati da Doll non sono mai semplici.\nAnche se lei ricorda ripetutamente a tutti di \"divertirsi\", come può il Custode non sentirsi nervoso quando porta un gruppo di Risvegliati fuori per la prima volta?\nMa ricordati di \"divertirti\", d'accordo."
  },
  Activity_71102_ActivityStageEndContent = {
    Text = "L'evento è terminato. Al momento è disponibile solo il \"Negozio di Copioni Magici\"."
  },
  Activity_71102_ActivityTips = {
    Text = "<Title:Panoramica dell'Evento>\n1. L'evento di gioco \"La Magia delle Storie\" è tornato a tempo limitato! I Custodi possono accedere al \"Negozio di copioni magici\" e alle \"Ricompense Obiettivi\" per ottenere nuovamente la Ruota del destino esclusiva dell'evento \"Magia del 35mm\" e l'avatar esclusivo dell'evento \"Con la Chiave d'Argento: Lily\"!\n2. Durante l'evento, \"Operazione Speciale: La Magia delle Storie\" sarà disponibile per l'accesso gratuito a tempo limitato.\n\n<Title:Durata dell'Evento>\n1. Dal 3 giugno, 9:00 al 17 giugno, 9:00 (GMT+8), tutti i contenuti nell'introduzione dell'evento saranno disponibili.\n2. Dal 17 giugno, 9:00 al 24 giugno, 9:00 (GMT+8), solo il \"Negozio di copioni magici\" e le \"Ricompense Obiettivi\" rimarranno accessibili; gli altri contenuti saranno terminati e non sarà possibile parteciparvi.\n\n<Title:Mistero del Copione>\n1. \"Mistero del Copione\" è composto da 9 livelli di materiali, con un livello sbloccato automaticamente ogni giorno. Dopo lo sblocco, è necessario completare il livello di Operazione Speciale precedente per affrontarlo.\n2. Ogni sfida consuma 60 punti Menofina. Le sfide completate con successo ricompensano con la valuta evento \"Ispirazione alla Deriva\" e materiali di coltivazione. Il completamento dei livelli di materiali in questo evento supporta la Ricostituzione.\n3. Puoi utilizzare il Supporto Alumni e \"Risonanza: Password del Regista\" per aiutarti a completare i livelli più facilmente.\n\n<Title:Bonus Ispirazione>\n1. I Custodi con specifici Risvegliatori o Ruote del destino (non richiesti nella Formazione squadra) ottengono bonus di drop aggiuntivi per \"Ispirazione alla Deriva\" nelle ricompense delle missioni di \"Mistero del Copione\" (inclusa la Ricostituzione). I bonus specifici sono i seguenti:\nRisvegliatore \"Lily\": Illuminare 0/1/2/3 e superiore, bonus 20%/30%/40%/50%\nRuota del destino SSR \"Grazia Attraverso il Dolore\": Accumulo 0/1/2/3 e superiore, bonus 20%/30%/40%/50%\nRuota del destino SR \"Magia del 35mm\": Accumulo 0/1/2/3 e superiore, bonus 20%/30%/40%/50%\n2. I \"Bonus Ispirazione\" di diversi Risvegliatori o Ruote del destino si accumulano.\n\n<Title:Risonanza: Password del Regista>\n1. I Custodi possono acquisire \"Cuore della Deduzione\" completando gli Obiettivi dell'evento.\n2. Consumando \"Cuore della Deduzione\" per attivare \"Risonanza: Password del Regista\" i Custodi diventano più forti nella Modalità Evento \"Mistero del Copione\" e \"Operazione Speciale: La Magia delle Storie,\" e vengono potenziate le ricompense di \"Ispirazione alla Deriva\" e Affinità ottenute dopo aver completato le sfide di \"Mistero del Copione\".\n\n<Title:Ricompense Obiettivi>\n1. Completare le missioni degli Obiettivi garantisce l'avatar esclusivo dell'evento \"Con la Chiave d'Argento: Lily,\" la valuta evento \"Ispirazione alla Deriva\" e Argento.\n2. Include 25 missioni: completare ogni livello di \"Mistero del Copione\" una volta, utilizzare ogni squadra di Reame per completare \"Mistero del Copione\" 1/2 volte, completare ogni Evento d'Indagine in \"Operazione Speciale: La Magia delle Storie\" una volta, e completare tutti gli Obiettivi dell'evento.\n\n<Title:Operazione Speciale>\n1. Durante l'evento, \"Operazione Speciale: La Magia delle Storie\" può essere sbloccata gratuitamente.\n2. In \"Operazione Speciale: La Magia delle Storie,\" i Custodi affronteranno le sfide utilizzando una configurazione di squadra speciale che include il preset della storia \"Lily.\"\n\n<Title:Compensazione Rinascita>\n1. I Custodi che hanno precedentemente sbloccato \"Operazione Speciale: La Magia delle Storie\" riceveranno una compensazione di \"Ispirazione alla Deriva\" *1000 quando la sbloccheranno nuovamente durante questo evento di Rinascita.\nI Custodi che hanno precedentemente ottenuto l'avatar esclusivo dell'evento \"Con la Chiave d'Argento: Lily\" convertiranno automaticamente le ricompense duplicate in \"Ispirazione alla Deriva\" *3000.\nI Custodi che hanno precedentemente ottenuto il materiale di attivazione della Risonanza \"Cuore della Deduzione\" convertiranno automaticamente ogni \"Cuore della Deduzione\" aggiuntivo ottenuto in \"Rosa dorata\" *5000.\n"
  },
  Activity_71102_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_71325_ActivityName = {
    Text = "Poema Senza Nome"
  },
  Activity_71325_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Poema Senza Nome\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono Horla per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscattare le ricompense demo nell'interfaccia dell'evento."
  },
  Activity_71329_ActivityName = {
    Text = "Fiore di Melma"
  },
  Activity_71329_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Fiore di Melma\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono Lily per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_71743_ActivityName = {
    Text = "Cacciatrice di Teschi"
  },
  Activity_71743_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Cacciatrice di Teschi\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono Daffodil per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_71744_ActivityName = {
    Text = "Vescovo Benevolo"
  },
  Activity_71744_ActivityTips = {
    Text = "<Title:Regole dell'evento>\n Durante l'evento \"Vescovo dei Balsami\", i Custodi possono utilizzare la formazione preimpostata dal sistema che include Salvador per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, il Risvegliatore nella Formazione squadra non può essere modificato. \n<Title:Ricompense dell'evento>\n Dopo aver completato la sfida del livello per la prima volta, puoi riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_71745_ActivityName = {
    Text = "Dama in Rosso"
  },
  Activity_71745_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Dama in Rosso\", i Custodi possono utilizzare la squadra preimpostata dal sistema contenente Sorel per affrontare i livelli specificati un numero illimitato di volte.\nI Risvegliatori nella Formazione squadra non possono essere modificati durante i livelli dell'evento.\n<Title:Ricompense dell'evento>\nDopo aver completato la sfida di un livello per la prima volta, è possibile riscuotere una ricompensa demo nell'interfaccia dell'evento."
  },
  Activity_71746_ActivityName = {
    Text = "Dama delle Profondità"
  },
  Activity_71746_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Dama delle Profondità\", i Custodi possono utilizzare la squadra preimpostata dal sistema contenente Murphy per affrontare i livelli specificati un numero illimitato di volte.\nI Risvegliatori nella Formazione squadra non possono essere modificati durante i livelli dell'evento.\n<Title:Ricompense dell'evento>\nDopo aver completato la sfida di un livello per la prima volta, è possibile riscuotere una ricompensa demo nell'interfaccia dell'evento."
  },
  Activity_71747_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_71982_ActivityName = {
    Text = "Dono della Risonanza dell'Anima"
  },
  Activity_71982_ActivityPlot = {
    Text = "Arrivi nell'ufficio del preside, solo per scoprire che la stanza è vuota. Sembra che la lettera fosse solo uno scherzo.\nProprio mentre stai per andartene, scorgi con la coda dell'occhio un elegante cofanetto regalo, con un biglietto allegato — Al mio amato."
  },
  Activity_71983_ActivityName = {
    Text = "Dono della Rivelazione del Fato"
  },
  Activity_71983_ActivityPlot = {
    Text = "Un suono di scatto riecheggia nella stanza silenziosa. Quando ti avvicini per indagare, la finestra aperta rivela che l'\"Ospite inatteso\" se n'è già andato.\nLa calda luce del sole cade su un cofanetto regalo in più sulla scrivania, la cui elegante calligrafia brilla di luce argentata — Che il Fato possa per sempre Benedizione Yu."
  },
  Activity_72101_ActivityName = {
    Text = "Inversione di Fase"
  },
  Activity_72101_ActivityPlot = {
    Text = "Voglio che tutti giochino a Carte Cosmiche!\nUn visitatore proveniente da un'altra linea temporale è entrato accidentalmente nello spazio Traphase, trasformandolo in qualcosa di radicalmente diverso da ciò che era.\nPer invertire nuovamente lo spazio, i Custodi di diverse linee temporali devono stabilire chi tra loro sia il più forte e sfidare questo visitatore."
  },
  Activity_72101_ActivityTips = {
    Text = "<Title:Panoramica dell'evento>\n1. Durante l'evento, i Custodi possono completare gli obiettivi in \"Ricompense obiettivo\" partecipando a \"Traphase\" e ricevere \"Ghiande Magiche\".\n2. Le \"Ghiande Magiche\" possono essere scambiate per ricche ricompense in \"Spettacolo del turno\", tra cui l'avatar esclusivo dell'evento \"Inversione di turno: Carta Universale\", 10 emote esclusive dell'evento e \"Residuo Infranto\", \"Residuo Stellare\", ecc.\n3. Durante l'evento, \"Multi-Link: Inversione di turno\" sarà accessibile gratuitamente!\n4. Durante l'evento, per i Custodi che hanno completato \"Multi-Link: Inversione di turno: Visitatori da un altro mondo\", lo sfondo delle battaglie di \"Traphase\" sarà temporaneamente sostituito con \"Inversione di turno: Spazio Cosciente\".\n\n<Title:Ricompense obiettivo>\n1. \"Ricompense obiettivo\" include obiettivi di vittoria \"Risvegliatore\", obiettivi di vittoria \"Ruota del destino\", obiettivi di vittoria \"Posse\", obiettivi di carte giocate; i Custodi possono ricevere \"Ghiande Magiche\" completando gli obiettivi.\n2. In \"Traphase\", usa Risvegliatori di diverse professioni: ogni 25 carte giocate otterrai 30 \"Ghiande Magiche\". L'obiettivo \"gioca carte\" di ciascuna professione può essere completato fino a 80 volte.\n3. Obiettivi \"Risvegliatore\": ciascun \"Risvegliatore\" può ottenere 10 \"Ghiande Magiche\" al completamento di 1/3/6/10 vittorie in \"Traphase\".\n4. Obiettivi \"Ruota del destino\": ciascuna \"Ruota del destino\" può ottenere 10 \"Ghiande Magiche\" al completamento di 1/3/6 vittorie in \"Traphase\".\n5. Obiettivi \"Posse\": ciascuna \"Posse\" può ottenere 10 \"Ghiande Magiche\" al completamento di 1/3/6 vittorie in \"Traphase\".\n6. I \"Risvegliatori\", le \"Ruote del destino\" e le \"Posse\" sbloccati temporaneamente dai temi principali conteranno normalmente le vittorie e le carte giocate durante l'evento, ma le relative ricompense potranno essere riscattate solo dopo aver ottenuto il rispettivo \"Risvegliatore\", la \"Ruota del destino\" o la \"Posse\".\n\n<Title:Spettacolo del turno>\n1. I Custodi accumulano \"Ghiande Magiche\" per ricevere le relative ricompense; accumulando 2.500 \"Ghiande Magiche\" si ottengono tutte le ricompense principali, e accumulando 5.000 \"Ghiande Magiche\" è possibile riscattare tutte le ricompense!\n2. Dopo aver completato \"Inversione di turno: Visitatori da un altro mondo\", vengono sbloccate le ricompense per l'accumulo di 100-900 \"Ghiande Magiche\", e dopo aver completato \"Inversione di turno: Il Momento dell'Inversione dell'Infinito\", vengono sbloccate le ricompense per l'accumulo di 1.000-5.000 \"Ghiande Magiche\".\n\n<Title:Multi-Link>\n1. Durante l'evento, \"Multi-Link: Inversione di turno\" sarà aperto gratuitamente.\n2. Durante l'evento, \"Inversione di turno: Volontà Assoluta\" richiede l'accumulo di 1.000 \"Ghiande Magiche\" per essere sbloccato.\n3. Al termine dell'evento, i progressi dell'operazione di \"Multi-Link: Inversione di turno\" saranno mantenuti. Se \"Multi-Link: Inversione di turno\" non è stato sbloccato durante l'evento, potrà comunque essere sbloccato dopo l'evento consumando \"Punto di partenza della realtà\" *3.\n4. Indipendentemente dal fatto che sia durante l'evento o meno, completare \"Multi-Link: Inversione di turno\" conferisce \"Posse: Porta della Taverna\".\n\n<Title:Durata dell'evento>\nQuesto evento sarà disponibile solo dal 18 marzo alle 9:00 al 1° aprile alle 9:00 (GMT+8). Dopo il 1° aprile alle 9:00 (GMT+8), l'evento terminerà. Ricordati di riscattare le ricompense in \"Spettacolo del turno\" prima del termine dell'evento!"
  },
  Activity_72101_BannerText = {
    Text = "Evento speciale a tempo limitato!"
  },
  Activity_72101_UnlockConditionExplanation = {
    Text = "Clear Faded Legacy 3-2: Normal"
  },
  Activity_73680_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_73680_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Doll: Inferno\" può attivare.\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_73681_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_73681_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Doll: Inferno\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_73879_ActivityName = {
    Text = "Le Stelle Sono Allineate: Replica"
  },
  Activity_73879_ActivityPlot = {
    Text = "L'ora dell'Allineamento stellare si avvicina, il movimento nel suo petto sembra un rullare di tamburi.\nGli oscuri incubi che l'hanno tormentata per anni culminano nella fine in lacrime di innumerevoli seguaci.\nDalla Sua@1 oscurità@2, il grande@3 fa il suo Arrivo nel mondo."
  },
  Activity_73879_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente è disponibile solo \"Schiusa del Sacro Embrione\"."
  },
  Activity_73879_ActivityTips = {
    Text = "<Title:Panoramica dell'Evento>\n1. Durante il periodo dell'evento, i Custodi potranno raccogliere tre tipi di \"Embrioni\" attraverso la modalità a tempo limitato \"Grembo Oscuro\" e le \"Ricompense Obiettivi\". Questi \"Embrioni\" potranno essere scambiati per ricompense nella \"Schiusa dell'embrione sacro\", tra cui la Ruota del destino SR esclusiva dell'evento \"Dormiente sotto il Ghiacciaio\", Nucleo puro, Nucleo di Lumen, Frammenti del Saggio, Cristallo di Gelo Mimetico e altro ancora.\n2. Durante il periodo dell'evento, completando le missioni nelle \"Ricompense Obiettivi\" si otterranno la cornice avatar esclusiva dell'evento \"In Nome della Chiave d'Argento: Murphy\", la Ruota del destino SR esclusiva dell'evento \"Dormiente sotto il Ghiacciaio\" e un gran numero di \"Embrioni\".\n\n<Title:Durata dell'Evento>\n1. Dal 10 marzo ore 9:00 al 24 marzo ore 9:00 (GMT+8), tutti i contenuti dell'evento saranno disponibili.\n2. Dal 24 marzo ore 9:00 al 31 marzo ore 9:00 (GMT+8), rimarranno attive solo la \"Schiusa dell'embrione sacro\" e le \"Ricompense Obiettivi\"; tutti gli altri contenuti si concluderanno e non sarà più possibile parteciparvi.\n\n<Title:Grembo Oscuro>\n1. Il \"Grembo Oscuro\" contiene 7 fasi, con una che si sblocca automaticamente ogni giorno.\n2. Ogni sfida consumerà 120 Menofina. Il completamento delle sfide ricompenserà con le valute evento \"Embrione dell'Ignoranza\", \"Embrione della Rinuncia\" e \"Embrione dell'Insaziabilità\".\n3. Al completamento di una fase, la funzione \"Rievocazione\" verrà sbloccata per quella fase. Nota: non è possibile ottenere Affinità utilizzando la funzione \"Rievocazione\".\n4. È possibile utilizzare l'assistenza degli Alumni per superare le fasi più facilmente.\n5. Dopo aver completato una fase a qualsiasi difficoltà, si sbloccherà la Difficoltà Follia di quella fase. Completare la Difficoltà Follia per la prima volta ricompenserà con un'abbondante quantità di valuta evento.\n6. Nota bene: le sfide a Difficoltà Follia non consumano Menofina, non possono essere rievocate, e ripetere le sfide dopo il primo completamento non garantirà valuta evento aggiuntiva.\n\n<Title:Bonus Embrioni>\n1. I Custodi in possesso di specifici Risvegliatori o Ruote del destino (non è necessario che siano nella formazione) potranno aumentare il tasso di ottenimento di \"Embrione dell'Ignoranza\", \"Embrione della Rinuncia\" e \"Embrione dell'Insaziabilità\" come ricompense delle fasi nel \"Grembo Oscuro\" (inclusa la rievocazione). I bonus specifici sono i seguenti:\nRisvegliatore \"Murphy\": A Illuminare 0/1/2/3 o superiore, i bonus sono 20%/30%/40%/50%\nRuota del destino SSR \"Nascita Celata\": A cumuli 0/1/2/3 o superiore, i bonus sono 20%/30%/40%/50%\nRuota del destino SR \"Dormiente sotto il Ghiacciaio\": A cumuli 0/1/2/3 o superiore, i bonus sono 20%/30%/40%/50%\n2. I bonus di diversi Risvegliatori o Ruote del destino sono cumulabili.\n3. Nello specifico, la ricompensa per il primo completamento della sfida a Difficoltà Follia non è influenzata dai \"Bonus Embrioni\".\n\n<Title:Schiusa dell'embrione sacro>\n1. La \"Schiusa dell'embrione sacro\" sarà aperta solo dal 10 marzo ore 9:00 al 31 marzo ore 9:00 (GMT+8).\n2. Dopo il 31 marzo ore 9:00 (GMT+8), tutti gli \"Embrioni\" non scambiati verranno recuperati al tasso di \"Voucher Scritto Rosa *40\" per embrione. Custodi, ricordate di controllare la vostra posta."
  },
  Activity_73879_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_74213_ActivityName = {
    Text = "Pellegrinaggio dell'Eco: Regno Astrale I"
  },
  Activity_74213_ActivityPlot = {
    Text = "Memoria d'Illusione sigillata e archiviata, un viaggio registrato nel passato. Nei momenti del ricordo, non dimenticare di offrire il tuo reverente Tributo."
  },
  Activity_74340_ActivityName = {Text = "My Turn!"},
  Activity_74364_ActivityName = {
    Text = "Manuale del Detective: Replica"
  },
  Activity_74364_ActivityPlot = {
    Text = [[
In queste pagine giacciono le intuizioni temprate di un detective magistrale, forgiate in una vita dedicata a dipanare misteri.
Una guida concepita per accendere l'intuizione e affinare l'intelletto degli investigatori in erba.]]
  },
  Activity_74364_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente è disponibile solo il \"Lucky Club\"."
  },
  Activity_74364_ActivityTips = {
    Text = "<Title:Panoramica Evento>\n1. Durante l'evento, i Custodi possono raccogliere la valuta evento \"Fiches della Vittoria\" attraverso la modalità a tempo limitato \"Racconti al chiaro di luna\" e le \"Ricompense Obiettivi\". Le \"Fiches della Vittoria\" possono essere scambiate per ricche ricompense nel \"Lucky Club\", tra cui la Ruota del destino SR esclusiva dell'evento \"Roulette del Destino\", Nucleo puro, Nucleo di Lumen, Frammento di Pietra Eterica e Cristallo Mimetico, ecc.\n2. Durante l'evento, completare le missioni nelle \"Ricompense Obiettivi\" garantirà l'avatar esclusivo dell'evento \"In Nome della Chiave d'Argento: Ryker\", la Ruota del destino SR esclusiva dell'evento \"Roulette del Destino\", Argento e una grande quantità della valuta evento \"Fiches della Vittoria\".\n3. Durante l'evento, \"Registro Missione Speciale: Buona Caccia!\" sarà disponibile gratuitamente.\n\n<Title:Durata Evento>\n1. Dal 16 giugno, ore 9:00 al 30 giugno, ore 9:00 (GMT+8): tutti i contenuti dell'evento sono accessibili.\n2. Dal 30 giugno, ore 9:00 al 7 luglio, ore 9:00 (GMT+8): rimarranno disponibili solo il \"Lucky Club\" e le \"Ricompense Obiettivi\"; gli altri contenuti sono terminati e non più accessibili.\n\n<Title:Racconti al chiaro di luna>\n1. \"Racconti al chiaro di luna\" è composto da 9 livelli, uno dei quali si aprirà automaticamente ogni giorno.\n2. Ogni sfida consuma 120 punti di Menofina, e affrontare livelli diversi produce drop di materiali differenti nonché la valuta evento \"Fiches della Vittoria\".\n3. I livelli di questo evento sono livelli di combattimento per materiali e possono essere \"rigiocati\" dopo il completamento! Ogni \"rigioca\" consuma 120 punti di Menofina.\n4. Nota: utilizzando la funzione \"rigioca\", non si otterrà Affinità.\n\n<Title:Bonus Fiches>\n1. I Custodi che possiedono specifici Risvegliati o Ruote del destino (non è necessario che siano nella formazione) ricevono drop aggiuntivi di \"Fiches della Vittoria\" nelle ricompense missione dei livelli di \"Racconti al chiaro di luna\" (incluse le ripetizioni), come segue:\nRisvegliato \"Ryker\": Illuminare 0/1/2/3 e oltre, bonus 20%/30%/40%/50%\nRuota del destino SSR \"Ora della Fortuna\": Accumulo 0/1/2/3 e oltre, bonus 20%/30%/40%/50%\nRuota del destino SR \"Roulette del Destino\": Accumulo 0/1/2/3 e oltre, bonus 20%/30%/40%/50%\n2. Il \"Bonus Fiches\" di diversi Risvegliati o Ruote del destino viene calcolato in modo cumulativo.\n3. In particolare, le ricompense della sfida iniziale della difficoltà \"Follia\" non sono influenzate dal \"Bonus Fiches\".\n\n<Title:Lucky Club>\n1. Il \"Lucky Club\" è aperto solo dal 16 giugno, ore 9:00 al 7 luglio, ore 9:00 (GMT+8).\n2. Dopo il 7 luglio, ore 9:00 (GMT+8), le \"Fiches della Vittoria\" rimanenti non scambiate verranno riciclate al tasso di \"Buono Rosa *40\" per ogni scambio. I Custodi sono pregati di controllare la propria posta.\n\n<Title:Registro Missione Speciale>\n1. In \"Registro Missione Speciale: Buona Caccia!\", i Custodi utilizzeranno una squadra speciale che include il \"Ryker\" preimpostato dalla trama per le sfide.\n2. Completare \"Registro Missione Speciale: Buona Caccia!\" garantirà un nuovissimo Posse \"Il grido di un'arma\"."
  },
  Activity_74364_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_74365_ActivityName = {
    Text = "Buona Caccia!"
  },
  Activity_76217_ActivityName = {
    Text = "Archivi dell'Altromondo"
  },
  Activity_76217_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Completa le missioni per ottenere ricompense negli Archivi dell'Altromondo
2. Gli Archivi dell'Altromondo restano accessibili in modo permanente
3. Sblocca gli Archivi Premium per ottenere ricompense extra al completamento delle missioni
Nota: gli Archivi Premium attivati hanno effetto solo in questo evento Archivi.]]
  },
  Activity_76218_ActivityName = {
    Text = "Archivi dell'Arrivo"
  },
  Activity_76218_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Completa le missioni per ottenere ricompense negli Archivi dell'Arrivo
2. Gli Archivi dell'Arrivo restano accessibili in modo permanente
3. Sblocca gli Archivi Premium per ottenere ricompense extra al completamento delle missioni
Nota: gli Archivi Premium attivati hanno effetto solo in questo evento Archivi.]]
  },
  Activity_77970_ActivityName = {
    Text = "Divus: La Notte Bianca"
  },
  Activity_77970_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Divus: La Notte Bianca\", i Custodi possono utilizzare la formazione preimpostata dal sistema contenente Pollux per affrontare gli stage designati un numero illimitato di volte.\nI Risvegliatori nella Formazione squadra non possono essere modificati durante gli stage dell'evento.\n<Title:Ricompense dell'evento>\nDopo aver completato la sfida di uno stage per la prima volta, è possibile riscuotere una ricompensa di prova nell'interfaccia dell'evento."
  },
  Activity_77972_ActivityName = {
    Text = "Shaggai Ipnotico"
  },
  Activity_77972_ActivityTips = {
    Text = "<Title:Regole dell'evento>\n Durante l'evento \"Shaggai Ipnotico\", i Custodi possono utilizzare le formazioni preimpostate dal sistema che includono Clementine per affrontare i livelli designati un numero illimitato di volte.\n Durante i livelli dell'evento, il Risvegliatore nella Formazione squadra non può essere modificato.\n<Title:Ricompense dell'evento>\n Dopo aver superato la sfida di un livello per la prima volta, puoi riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_77974_ActivityName = {
    Text = "Bagliore Marino"
  },
  Activity_77974_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Bagliore Marino\", i Custodi possono utilizzare le squadre preimpostate dal sistema che includono Corposant per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella Formazione squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato la sfida di un livello per la prima volta, puoi riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_77977_ActivityName = {
    Text = "Biancaneve la Fata"
  },
  Activity_77977_ActivityTips = {
    Text = [[
<Title:Regole Evento>
Durante l'evento "Biancaneve la Fata", i Custodi possono utilizzare formazioni preimpostate dal sistema che includono "Caraboo" per sperimentare i livelli designati un numero illimitato di volte.
 Quando si sperimentano i livelli dell'evento, i Risvegliatori nella formazione non possono essere modificati.
<Title:Ricompense Evento>
Dopo aver completato la sfida del livello per la prima volta, puoi riscuotere le ricompense di prova nell'interfaccia dell'evento.]]
  },
  Activity_77979_ActivityName = {
    Text = "La Fiamma Vivente"
  },
  Activity_77979_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"La Fiamma Vivente\", i Custodi possono utilizzare le squadre preimpostate che includono Kathigu-Ra per affrontare i livelli specificati un numero illimitato di volte.\nDurante i livelli dell'evento, non è consentito apportare modifiche ai Risvegliatori nella Formazione squadra.\n<Title:Ricompense dell'evento>\nAl primo completamento della sfida del livello, è possibile riscuotere le ricompense demo nell'interfaccia dell'evento."
  },
  Activity_77980_ActivityName = {
    Text = "Tela Perpetua"
  },
  Activity_77980_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Tela Perpetua\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono Arachne per giocare i livelli designati un numero illimitato di volte.\nDurante l'esperienza dei livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato la sfida del livello per la prima volta, puoi riscattare le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_77984_ActivityName = {Text = "Il Pittore"},
  Activity_77984_ActivityTips = {
    Text = "<Title:Regole dell'evento>\n Durante l'evento \"Il Pittore\", i Custodi possono utilizzare le formazioni preimpostate dal sistema che includono Pickman per affrontare i livelli designati un numero illimitato di volte.\n Durante i livelli dell'evento, non è possibile modificare i Risvegliatori nella Formazione squadra.\n<Title:Ricompense dell'evento>\n Dopo aver completato la sfida del livello per la prima volta, puoi riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_78501_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_78501_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Nephren-Ka\" può attivare\n<BlueQuality:Impulso psichico +4, sblocco Sovraesaltazione>"
  },
  Activity_78502_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_78502_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Arachne\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_78503_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_78503_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Corposant\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_78505_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_78505_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Clementine\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_78506_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_78506_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Nephren-Ka\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_78507_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_78507_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Vulture\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_78508_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_78508_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Aforgomon\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_78509_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_78509_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Pollux\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_78511_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_78511_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Caraboo\" può attivare\n<BlueQuality:Impulso psichico +4, sblocco Sovraesaltazione>"
  },
  Activity_78513_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_78513_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Arachne\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_78514_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_78514_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Pickman\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_78515_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_78515_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Pickman\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_78516_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_78516_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Clementine\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_78517_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_78517_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Corposant\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_78518_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_78518_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Vulture\" può attivare\n<BlueQuality:Impulso psichico +4, sblocco Sovraesaltazione>"
  },
  Activity_78519_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_78519_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Shantak\" può attivare\n<BlueQuality:Impulso psichico +4, sblocco Sovraesaltazione>"
  },
  Activity_78521_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_78521_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Pollux\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_78523_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_78523_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Aforgomon\" può attivare\n<BlueQuality:Impulso psichico +4, sblocco Sovraesaltazione>"
  },
  Activity_78524_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_78524_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Rhan-Tegoth\" può attivare\n<BlueQuality:Impulso psichico +4, sblocco Sovraesaltazione>"
  },
  Activity_78525_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_78525_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Castor\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_78526_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_78526_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Kathigu-Ra\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_78531_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_78531_ActivityPlot = {
    Text = "Dopo l'acquisto, lo \"Shantak\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_78532_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_78532_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Caraboo\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_78533_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_78533_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Castor\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_78534_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_78534_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Rhan-Tegoth\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_78536_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_78536_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Kathigu-Ra\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_78651_ActivityName = {
    Text = "Fissione Serena"
  },
  Activity_78652_ActivityName = {
    Text = "Guarigione Molteplice: Replica"
  },
  Activity_78652_ActivityPlot = {
    Text = "Isteria. Chiamatela mania, chiamatela disgregazione della mente; in quest'epoca, la diagnosi è una condanna a morte. Per fortuna, gli scienziati e gli investigatori di Mythag sono posseduti da una follia tutta loro: sono determinati a sconfiggere questo terrore."
  },
  Activity_78652_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente è disponibile solo la \"Dissezione dell'Ego\"."
  },
  Activity_78652_ActivityTips = {
    Text = "<Title:Panoramica dell'Evento>\n1. Durante il periodo dell'evento, i Custodi possono raccogliere la valuta evento \"Puzzle della Memoria\" attraverso attività a tempo limitato come \"Codifica della Memoria\", \"Archivio Marginale\" e \"Ricompense Obiettivi\". Il \"Puzzle della Memoria\" può essere utilizzato per acquistare oggetti in \"Analisi della Persona\", tra cui la Ruota del destino SR a tempo limitato \"Determinazione del Merluzzo d'Argento\", il Nucleo puro e il Nucleo di Lumen.\n2. Durante l'evento, \"Registro Speciale: Fissione Tranquilla\" è disponibile per accesso libero limitato. Completare gli obiettivi dell'evento permetterà inoltre di ottenere l'avatar esclusivo dell'evento \"In Nome della Chiave d'Argento: '24'\"!\n\n<Title:Durata dell'Evento>\n1. 21 aprile, 9:00 - 5 maggio, 9:00 (GMT+8), tutte le attività dell'evento sono disponibili.\n2. 5 maggio, 9:00 - 12 maggio, 9:00 (GMT+8), solo \"Analisi della Persona\" e le ricompense obiettivi sono disponibili.\n\n<Title:Codifica della Memoria>\n1. \"Codifica della Memoria\" è composta da 5 fasi, con una fase che si sblocca automaticamente ogni 2 giorni.\n2. Ogni sfida consuma 120 Menophin, e il completamento con successo garantisce valuta evento.\n3. Dopo aver completato una fase, la funzione \"Ripeti\" per quella fase viene sbloccata. Nota: l'uso della funzione \"Ripeti\" non garantisce Affinità.\n4. È possibile utilizzare l'assistenza degli Alumni e \"Risonanza: Sintomo Dissociativo\" per facilitare le sfide.\n\n<Title:Bonus Razionali>\n1. I Custodi in possesso di specifici Risvegliati o Ruote del destino (non è necessario schierarli) possono ottenere bonus aggiuntivi di drop per il \"Puzzle della Memoria\" nelle ricompense delle fasi di \"Codifica della Memoria\". I bonus dettagliati sono i seguenti:\nRisvegliato \"24\": Illuminare 0/1/2/3 e oltre, bonus del 20%/30%/40%/50%.\nRuota del destino SSR \"Divoramento Aberrante\": Accumulo 0/1/2/3 e oltre, bonus del 20%/30%/40%/50%.\nRuota del destino SR \"Determinazione del Merluzzo d'Argento\": Accumulo 0/1/2/3 e oltre, bonus del 20%/30%/40%/50%.\n2. I Bonus Razionali di diversi Risvegliati o Ruote del destino si accumulano in modo additivo.\n3. Da notare che le ricompense per il primo completamento nella Difficoltà Follia non sono influenzate dai Bonus Razionali.\n\n<Title:Risonanza: Sintomo Dissociativo>\n1. I Custodi possono ottenere il \"Cuore della Scissione\" completando gli obiettivi dell'evento.\n2. Consumare il \"Cuore della Scissione\" per attivare \"Risonanza: Sintomo Dissociativo\" garantisce i seguenti bonus:\n(1) Potenzia il Custode nelle attività evento \"Codifica della Memoria\" e \"Registro Speciale: Fissione Tranquilla\", rendendo le sfide più facili.\n(2) Aumenta le ricompense ottenute dopo il completamento delle sfide di \"Codifica della Memoria\".\n(3) Attiva l'attività evento \"Archivio Marginale\".\n\n<Title:Archivio Marginale>\n1. Dopo aver attivato la risonanza \"Diagnosi: Personalità Frantumata\", si ottengono automaticamente 60 \"Puzzle della Memoria α\" all'ora, con accumulo fino a 25 ore.\n2. Dopo aver attivato la risonanza \"Risonanza Cognitiva\", si ottengono automaticamente 30 \"Puzzle della Memoria β\" all'ora, con accumulo fino a 25 ore.\n\n<Title:Registro Speciale>\n1. Durante l'evento, \"Registro Speciale: Fissione Tranquilla\" può essere sbloccato gratuitamente.\n2. Dopo l'evento, i progressi nelle indagini di \"Registro Speciale: Fissione Tranquilla\" verranno mantenuti, e il completamento delle indagini non terminate durante il periodo dell'evento garantirà ricompense coerenti con il periodo dell'evento. Se \"Registro Speciale: Fissione Tranquilla\" non è stato sbloccato durante il periodo dell'evento, potrà comunque essere sbloccato successivamente consumando \"Soglia della Realtà\" *7.\n3. Indipendentemente dal periodo dell'evento, completare \"Registro Speciale: Fissione Tranquilla\" garantisce \"Posse: Tutto di Lei\".\n\n<Title:Compensazione Replica>\n1. I Custodi che hanno precedentemente sbloccato \"Registro Speciale: Fissione Tranquilla\" durante questa riedizione dell'evento riceveranno una compensazione di \"Puzzle della Memoria α\" *700.\n2. I Custodi che hanno precedentemente ottenuto l'avatar esclusivo dell'evento \"In Nome della Chiave d'Argento: '24'\" lo vedranno automaticamente convertito in 1 \"Invito dell'Informe\" al momento di riceverlo nuovamente.\n3. I Custodi che hanno precedentemente ottenuto il materiale di attivazione della risonanza \"Cuore della Scissione\" vedranno ogni \"Cuore della Scissione\" in eccesso automaticamente convertito in \"Buono Rosa\" *5000.\n"
  },
  Activity_78652_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_78722_ActivityName = {
    Text = "Canti degli Insettoidi: Pre-ordine a Tempo Limitato"
  },
  Activity_78722_ActivityTips = {
    Text = "<Title:Canto d'Insetto della Marea Oscura: Pre-ordine a Tempo Limitato>\nQuesto evento di pre-ordine a tempo limitato include 8 pacchetti. Il primo pacchetto può essere riscattato gratuitamente, mentre i pacchetti dal 2° all'8° richiedono l'acquisto di \"Canto d'Insetto della Marea Oscura: Pre-ordine a Tempo Limitato\" per essere ricevuti.\nDopo aver acquistato \"Canto d'Insetto della Marea Oscura: Pre-ordine a Tempo Limitato\", potrai riscattare immediatamente la ricompensa del 2° pacchetto; i pacchetti successivi dovranno essere riscattati dopo un certo periodo di attesa.\nL'acquisto di \"Canto d'Insetto della Marea Oscura: Pre-ordine a Tempo Limitato\" è a tempo limitato e non sarà più disponibile dopo la scadenza. Si prega il Custode di completare l'acquisto prima del 7 aprile alle 9:00."
  },
  Activity_78776_ActivityName = {
    Text = "Deipara di Lemuria"
  },
  Activity_78776_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Deipara di Lemuria\", i Custodi possono utilizzare formazioni preimpostate dal sistema che includono \"Murphy: Falsonata\" per affrontare gli stage designati un numero illimitato di volte.\n Durante gli stage dell'evento, i Risvegliatori nella formazione non possono essere modificati.\n<Title:Ricompense dell'evento>\nDopo aver completato la sfida dello stage per la prima volta, è possibile riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_78777_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_78777_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Murphy: Falsonata\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_78778_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_78778_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Murphy: Falsonata\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_78790_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_78791_ActivityName = {
    Text = "Quando la Neve si Scioglie: Replica"
  },
  Activity_78791_ActivityPlot = {
    Text = "La neve a Elworth non si scioglie mai, proprio come il suo odio.\nQuando le mani del futuro e del passato si intrecciano, il guerriero alzerà la sua lama e caricherà contro il destino per vendetta.\nQuando affronterà le onde nere, tu sarai il suo vessillo."
  },
  Activity_78791_ActivityStageEndContent = {
    Text = "L'evento è terminato. Solo \"Fauci Giganti della Montagna\" è disponibile ora."
  },
  Activity_78791_ActivityTips = {
    Text = "<Title:Panoramica dell'evento>\n1. Durante l'evento, i Custodi possono raccogliere tre tipi di \"Bocciolo\" attraverso la modalità a tempo limitato \"Ambizione della Bestia\" e le \"Ricompense Obiettivi.\" Questi \"Boccioli\" possono essere scambiati nella \"Gola della Montagna\" per ricompense in oggetti, inclusa la Ruota del destino SR esclusiva dell'evento \"Quando la Montagna Innevata si Scioglie,\" Nucleo Puro, Nucleo di Lumen, Frammenti di Pietra del Saggio e Cristallo Mimetico.\n2. Durante l'evento, \"Registro Spedizione Speciale: Il Ritornante di Elworth\" sarà aperto gratuitamente.\n\n<Title:Durata dell'evento>\n1. Dal 19 maggio, 9:00 al 2 giugno, 9:00 (GMT+8), tutti i contenuti dell'evento sono disponibili per la partecipazione.\n2. Dal 2 giugno, 9:00 al 9 giugno, 9:00 (GMT+8), solo la \"Gola della Montagna\" e le \"Ricompense Obiettivi\" resteranno disponibili; gli altri contenuti saranno terminati e non sarà possibile parteciparvi.\n\n<Title:Ambizione della Bestia>\n1. \"Ambizione della Bestia\" comprende 5 livelli, con uno che si sblocca automaticamente ogni 2 giorni.\n2. Ogni sfida consuma 120 Menophin, e le sfide superate con successo garantiranno la valuta evento \"Bocciolo Ghiacciato,\" \"Bocciolo di Brina Argentea\" e \"Bocciolo di Luce Solare.\"\n3. Dopo aver superato il livello, la funzione \"Replica\" viene sbloccata per quel livello. Nota: utilizzando la funzione \"Replica\" non si otterrà Affinità.\n4. È possibile utilizzare il supporto degli Alumni e \"Risonanza: Divorare la Montagna\" per superare i livelli più facilmente.\n5. Il secondo giorno dopo lo sblocco, la Difficoltà Follia del livello viene sbloccata. Completare la Difficoltà Follia per la prima volta garantisce sostanziose ricompense in valuta evento.\n6. Nota: le sfide della Difficoltà Follia non consumano Menophin, non possono essere replicate, e ripetere le sfide dopo la prima non garantirà ricompense in valuta evento.\n\n<Title:Bonus Bocciolo>\n1. I Custodi in possesso di specifici Risvegliatori o Ruote del destino (non è necessario schierarli) possono ottenere bonus aggiuntivi sui drop (inclusa la replica) di \"Bocciolo Ghiacciato,\" \"Bocciolo di Brina Argentea\" e \"Bocciolo di Luce Solare\" nelle ricompense dei livelli di \"Ambizione della Bestia,\" come segue:\nRisvegliatore \"Helot: Catena\": Illuminazione 0/1/2/3 o oltre, bonus del 20%/30%/40%/50%\nRuota del destino SSR \"Sprofondato nel Cremisi\": Accumulo 0/1/2/3 o oltre, bonus del 20%/30%/40%/50%\nRuota del destino SR \"Quando la Montagna Innevata si Scioglie\": Accumulo 0/1/2/3 o oltre, bonus del 20%/30%/40%/50%\n2. I \"Bonus Bocciolo\" di diversi Risvegliatori o Ruote del destino vengono calcolati in modo cumulativo.\n3. In particolare, la ricompensa per il primo completamento della Difficoltà Follia non è influenzata dal \"Bonus Bocciolo.\"\n\n<Title:Risonanza: Divorare la Montagna>\n1. I Custodi possono ottenere \"Cuore Divorante\" completando gli obiettivi dell'evento.\n2. Consumare il \"Cuore Divorante\" per attivare \"Risonanza: Divorare la Montagna\" può rendere i Custodi più forti nella modalità \"Ambizione della Bestia,\" facilitando le sfide.\n\n<Title:Gola della Montagna>\n1. Nella \"Gola della Montagna\" sono presenti tre negozi di scambio, con i seguenti orari di apertura:\n\"Appetito Divorante\" apre alle 9:00 del 19 maggio.\n\"Volontà di Battaglia della Vendetta\" apre alle 9:00 del 21 maggio.\n\"Speranza di resurrezione\" apre alle 9:00 del 23 maggio.\n2. Ogni scambio consuma 750 \"Bocciolo Ghiacciato\"/\"Bocciolo di Brina Argentea\"/\"Bocciolo di Luce Solare\" e garantisce casualmente cinque oggetti dal negozio di scambio.\n3. Le ricompense in oggetti di ogni negozio di scambio sono suddivise in \"Oggetti Speciali\" e \"Oggetti Comuni.\" Al ripristino, la quantità rimanente degli oggetti speciali può essere riportata al limite. Le regole specifiche sono le seguenti:\n(1) Primi 2 ripristini: quando gli \"Oggetti Speciali\" non hanno più quantità rimanente, i Custodi possono scegliere di ripristinare. Dopo il ripristino, le quantità rimanenti sia degli \"Oggetti Speciali\" che degli \"Oggetti Comuni\" verranno riportate al limite; in alternativa, possono continuare a scambiare finché anche gli \"Oggetti Comuni\" non avranno più quantità rimanente, dopodiché sarà necessario un ripristino per continuare gli scambi.\n(2) Dal 3° ripristino in poi: il ripristino può essere effettuato solo quando gli \"Oggetti Comuni\" non hanno più quantità rimanente. Il ripristino riporterà la quantità rimanente degli \"Oggetti Comuni\" al limite; gli \"Oggetti Speciali\" non verranno più ripristinati.\n4. Dopo il 9 giugno, 9:00 (GMT+8), i \"Boccioli\" non scambiati verranno recuperati al rapporto di ogni scambio per \"Scrip Rosa*40.\" Si prega di controllare attentamente la posta.\n\n<Title:Registro Spedizione Speciale>\n1. Durante l'evento, \"Registro Spedizione Speciale: Il Ritornante di Elworth\" sarà aperto gratuitamente. Completare \"Registro Spedizione Speciale: Il Ritornante di Elworth\" garantirà la Ruota del destino SR esclusiva dell'evento \"Quando la Montagna Innevata si Scioglie\" nelle ricompense degli obiettivi, disponibili solo durante l'evento. Al termine dell'evento, non sarà più possibile completarlo né riscuoterle.\n2. Al termine dell'evento, i progressi dell'Indagine di \"Registro Spedizione Speciale: Il Ritornante di Elworth\" verranno conservati. Se non è stato sbloccato durante l'evento, potrà comunque essere sbloccato successivamente consumando \"Soglia della Realtà\"*7.\n3. Indipendentemente dal periodo dell'evento, completare \"Registro Spedizione Speciale: Il Ritornante di Elworth\" garantirà \"Squadra: Risveglio delle Montagne.\""
  },
  Activity_78791_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_79851_ActivityName = {
    Text = "Offerta Speciale per Principianti"
  },
  Activity_79851_ActivityPlot = {
    Text = "La radiosità d'Argento conferisce sincere Benedizioni nel viaggio di ogni Custode della Rinascita. Possa la Chiave d'argento illuminare il tuo cammino.\n*Dopo l'acquisto, può essere utilizzato in \"Rifornimenti - Consumabili.\""
  },
  Activity_80163_ActivityName = {
    Text = "Paziente Dissociativo: Ultra"
  },
  Activity_80163_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Paziente Dissociativo: Ultra\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono \"24\" per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscattare le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_80164_ActivityName = {
    Text = "Paziente Dissociativo: Caro"
  },
  Activity_80164_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Paziente Dissociativo: Caro\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono \"24\" per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_80165_ActivityName = {
    Text = "Paziente Dissociativo: Aequor"
  },
  Activity_80165_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Paziente Dissociativo: Aequor\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono \"24\" per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, è possibile riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_80166_ActivityName = {
    Text = "Paziente Dissociativo: Caos"
  },
  Activity_80166_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Paziente Dissociativo: Caos\", i Custodi possono utilizzare le squadre preimpostate dal sistema contenenti \"24\" per affrontare i livelli designati un numero illimitato di volte.\nQuando si giocano i livelli dell'evento, non è possibile apportare modifiche al Risvegliatore nella Formazione squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida di un livello per la prima volta, puoi riscuotere le ricompense demo dall'interfaccia dell'evento."
  },
  Activity_80167_ActivityName = {
    Text = "Mietitrice di Anime"
  },
  Activity_80167_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Mietitrice di Anime\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono Helot-catena per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscattare le ricompense demo nell'interfaccia dell'evento."
  },
  Activity_80311_ActivityName = {
    Text = "Pellegrinaggio dell'Eco: Regno Astrale II"
  },
  Activity_80311_ActivityPlot = {
    Text = "Memoria d'Illusione sigillata e archiviata, un viaggio registrato nel passato. Nei momenti del ricordo, non dimenticare di offrire il tuo reverente Tributo."
  },
  Activity_80312_ActivityName = {
    Text = "Archivi del Sanatorio"
  },
  Activity_80312_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Completa le missioni per ottenere ricompense negli Archivi del Sanatorio
2. Gli Archivi del Sanatorio restano accessibili in modo permanente
3. Sblocca gli Archivi Premium per ottenere ricompense extra al completamento delle missioni
Nota: gli Archivi Premium attivati hanno effetto solo in questo evento Archivi.]]
  },
  Activity_81019_ActivityName = {
    Text = "Scopa & Meraviglia"
  },
  Activity_81019_ActivityPlot = {
    Text = "Chi si aggira per la sognante Kadath, ripulendo il disordine per il padrone? \nÈ Karen~ È Karen! \nRipulire la Dissoluzione~ arieggiare il Sogno~ disinfettare la Dimensione~ pulire tutto~ \nDopotutto, quando si tratta di pulizie, io, Karen, sono una professionista! \nIl padrone vuole provare? Karen insegnerà al padrone tutto sulle pulizie senza riserve!"
  },
  Activity_81019_ActivityTips = {
    Text = "<Title:Panoramica dell'evento>\n1. Durante il periodo dell'evento, i Custodi possono partecipare ai \"Progressi di Pulizia\" e ricevere \"Strumenti di Pulizia\".\n2. Dopo aver accumulato una certa quantità di \"Strumenti di Pulizia\", è possibile riscuotere ricche ricompense nell'\"Indennità di Spolveratura\", tra cui l'avatar esclusivo dell'evento \"Maestro delle Pulizie\", Argento, Nuclei puri e Frammenti di Pietra della Saggezza, ecc.\n\n<Title:Progressi di Pulizia>\n1. I \"Progressi di Pulizia\" includono diversi tipi di compiti di pulizia, e i Custodi possono guadagnare \"Strumenti di Pulizia\" completando i compiti di pulizia. C'è anche una ricompensa extra per aver completato tutti i tipi di compiti di pulizia ogni giorno!\n2. Durante il periodo dell'evento, ogni primo completamento con successo di un compito di pulizia attiverà trame nascoste.\n3. I \"Progressi di Pulizia\" si resettano ogni giorno alle 9:00 (GMT+8) durante il periodo dell'evento.\n\n<Title:Indennità di Spolveratura>\n1. I Custodi possono riscuotere le ricompense corrispondenti accumulando \"Strumenti di Pulizia\". Per ogni 1000 \"Strumenti di Pulizia\" accumulati, è possibile riscuotere sostanziose ricompense d'inventario, e accumulando 10000 \"Strumenti di Pulizia\" si otterrà l'avatar esclusivo \"Maestro delle Pulizie\" del Viaggio di Pulizia.\n\n<Title:Gratitudine di Karen>\nDurante il periodo dell'evento, puoi effettuare l'accesso giornaliero nella \"Gratitudine di Karen\" per ricevere i regali preparati per i Custodi da Karen!\n\n<Title:Durata dell'evento>\nQuesto evento è aperto solo dal 28 aprile, 9:00 al 12 maggio, 9:00 (GMT+8). Dopo il 12 maggio, 9:00 (GMT+8), l'evento terminerà. Ricordatevi, Custodi, di riscuotere le ricompense nell'\"Indennità di Spolveratura\"!"
  },
  Activity_81019_BannerText = {
    Text = "Evento speciale a tempo limitato!"
  },
  Activity_81178_ActivityName = {
    Text = "Ondeggiando nella tempesta"
  },
  Activity_81178_ActivityPlot = {
    Text = "La pioggia si abbatte dal cielo grigio, schizzando il mare con un crepitio.\nIl fulmine spietato ruggisce liberamente, annunciando l'arrivo di un terrore sconfinato sotto la superficie del mare.\nIl magnifico Nautilus oscilla debolmente come un bambino ai primi passi, tremando tra le onde impetuose.\nNessuno sa come si svolgerà il proprio destino, proprio come quando il mare imprevedibile mostra la sua ira, le persone si rendono conto di quanto siano davvero insignificanti."
  },
  Activity_81178_ActivityStageEndContent = {
    Text = "L'evento è terminato e attualmente è possibile partecipare solo a \"Tesoro dell'Equipaggio\""
  },
  Activity_81178_ActivityTips = {
    Text = "<Title:Panoramica dell'Evento>\nDurante il periodo dell'evento, i Custodi possono raccogliere la valuta evento \"Bandiere Segnale\" attraverso le modalità di gioco a tempo limitato \"Perduti nel Mare Profondo\" e \"Ricompense Obiettivi.\" Le Bandiere Segnale possono essere utilizzate per scambiare ricompense nei \"Tesori dell'Equipaggio,\" tra cui la Ruota del destino SR esclusiva dell'evento \"Navigatore d'alto mare,\" Nucleo di Lumen, Nucleo Puro, Frammenti di Pietra Eterica e Cristalli Mimetici, ecc.\n\n<Title:Perduti nel Mare Profondo>\n1. \"Perduti nel Mare Profondo\" include 9 stage di materiali che non richiedono esplorazione e sono direttamente basati sul combattimento, con uno stage che si apre ogni giorno.\n2. Ogni sfida consumerà 120 Menophin. Una sfida completata con successo ricompenserà materiali di crescita e valuta evento.\n3. Dopo aver completato uno stage, la funzione \"Rievocazione\" per quello stage verrà sbloccata. Nota: usare la funzione \"Rievocazione\" non conferisce Affinità.\n4. Puoi usare un Risvegliato di Supporto per aiutarti a superare gli stage più facilmente.\n\n<Title:Bonus Bandiere Segnale>\n1. I Custodi che possiedono specifici Risvegliati o Ruote del destino (non è necessario schierarli) possono ricevere drop aggiuntivi di \"Bandiere Segnale\" dalle ricompense degli stage di \"Perduti nel Mare Profondo\" (rievocazioni incluse). I bonus specifici sono i seguenti:\nRisvegliato \"Corposant\": Livello di Illuminazione 0/1/2/3 e superiore, bonus 20%/30%/40%/50%\nRuota del destino SSR \"Guida nella Fiamma Sacra\": Livello di Ascensione 0/1/2/3 e superiore, bonus 20%/30%/40%/50%\nRuota del destino SR \"Navigatore d'alto mare\": Livello di Ascensione 0/1/2/3 e superiore, bonus 20%/30%/40%/50%\n2. Il \"Bonus Bandiere Segnale\" di diversi Risvegliati o Ruote del destino è cumulativo.\n3. Da notare che la ricompensa per il primo completamento delle sfide a Difficoltà Follia non è influenzata dai suddetti bonus.\n\n<Title:Tesori dell'Equipaggio>\n1. Ogni \"Consegna Bandiere\" consumerà 750 \"Bandiere Segnale\" e assegnerà casualmente cinque oggetti dai \"Tesori dell'Equipaggio.\"\n2. Le ricompense in oggetti dei \"Tesori dell'Equipaggio\" si dividono in \"Oggetti Speciali\" e \"Oggetti Comuni.\" Al momento del reset, la quantità rimanente di oggetti speciali può essere ripristinata al limite massimo, con le seguenti regole:\n(1) Primi 5 reset: quando non rimangono \"Oggetti Speciali,\" i Custodi possono scegliere di resettare, ripristinando sia gli \"Oggetti Speciali\" che gli \"Oggetti Comuni\" ai loro limiti massimi; possono anche scegliere di continuare a scambiare finché non rimangono \"Oggetti Comuni,\" a quel punto è necessario un reset per continuare.\n(2) Dal 6° reset in poi: i reset possono essere effettuati solo quando non rimangono \"Oggetti Comuni.\" Il reset ripristinerà la quantità rimanente di \"Oggetti Comuni\" al limite massimo, ma gli \"Oggetti Speciali\" non verranno più resettati.\n\n<Title:Calendario dell'Evento>\n1. 5 mag, 9:00 - 19 mag, 9:00 (GMT+8), tutti i contenuti menzionati nella panoramica dell'evento sono disponibili.\n2. 19 mag, 9:00 - 26 mag, 9:00 (GMT+8), solo \"Tesori dell'Equipaggio\" e \"Ricompense Obiettivi\" restano disponibili, mentre gli altri contenuti sono terminati e non è possibile parteciparvi.\n3. Dopo il 26 mag, 9:00 (GMT+8), le \"Bandiere Segnale\" rimanenti non scambiate verranno recuperate al tasso di 40 Buoni Rosa per bandiera. Controllate la posta, Custodi."
  },
  Activity_81178_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_81179_ActivityName = {
    Text = "Ultima Navigazione"
  },
  Activity_81771_ActivityName = {
    Text = "Ombra che Spia il Regno Divino"
  },
  Activity_81771_ActivityPlot = {
    Text = "Nessuno ha mai visto il sacro splendore del Reame Divino, ma dalle verità trapelate per errore, si può percepire l'ombra del Reame Divino.\nEsiste là, è sempre stato là, e innumerevoli devoti credenti lo faranno giungere davvero.\nNon importa quali gravi peccati debbano essere commessi come prezzo."
  },
  Activity_81771_ActivityStageEndContent = {
    Text = "L'evento è terminato."
  },
  Activity_81771_ActivityTips = {
    Text = "<Title:Marea Desolata>\n\"Marea Desolata\" è composta da 7 fasi: le prime 3 si aprono il primo giorno dell'evento e successivamente se ne sblocca 1 ogni 3 giorni. Ogni fase offre ricompense uniche e generose!\nOgni tipo di \"Marea Desolata\" contiene numerosi cluster. Quando un Custode completa con successo la sfida di un tipo di cluster, il conteggio dei cluster di quel tipo diminuisce di 1. Una volta eliminati tutti i cluster di un tipo, la fase corrispondente si chiuderà permanentemente.\nOgni Custode può respingere i cluster della \"Marea Desolata\" fino a 20 volte al giorno, con reset alle 9:00 (GMT+8) durante il periodo dell'evento.\nOgni fase fornisce diverse Reliquie che offrono potenziamenti potenti.\nL'assistenza deve essere selezionata per tutte le fasi. Durante l'intero evento, i Custodi che si seguono reciprocamente possono fornire assistenza una sola volta.\nI Custodi devono completare l'Operazione d'Indagine 2-9 per partecipare a questo evento.\n\n<Title:Compensazione Livello>\nL'evento \"Ombra che Spia il Regno Divino: Marea Desolata\" dispone di un sistema di compensazione livello per aiutare tutti i Custodi a resistere insieme all'invasione!\nLe regole di compensazione sono le seguenti:\nQualsiasi Risvegliato nella squadra d'indagine con livello inferiore a 60 verrà compensato al livello 60 durante questa sfida.\nQualsiasi Risvegliato nella squadra d'indagine con livello abilità inferiore a 5 verrà compensato al livello 5 durante questa sfida.\nQualsiasi Risvegliato nella squadra d'indagine con \"Presagio di Follia\" inferiore al livello 6 verrà compensato al livello 6 durante questa sfida.\nQualsiasi Risvegliato nella squadra d'indagine con \"Attitudine Forgianima\" inferiore al livello 5 verrà compensato al livello 5 durante questa sfida.\nSe il livello del Custode è inferiore a 60, verrà compensato al livello 60 durante questa sfida.\n\n<Title:Missioni a Tempo>\nDurante l'evento, respingere la Marea Desolata 30 volte completerà le missioni a tempo e ti ricompenserà con \"Voucher Skin Base (Fase 1)\" *1!\nDal 26 maggio, ore 9:00 al 9 giugno, ore 9:00 (GMT+8), è possibile utilizzare il \"Voucher Skin Base (Fase 1)\" nel \"Negozio: Ordine Costume\" per scambiarlo con skin base.\nScopri di più sui modi per ottenere il \"Voucher Skin Base (Fase 1)\" attraverso i canali della community e gli annunci."
  },
  Activity_81771_BannerText = {
    Text = "Evento speciale a tempo limitato!"
  },
  Activity_83305_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_83306_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_83307_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_83308_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_83309_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_83310_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_83311_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_83312_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_83313_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_83314_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_83315_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_83316_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_83317_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_83318_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_83319_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_83320_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_83321_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_83322_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_83323_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_83324_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_83325_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_83326_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_83327_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_83328_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_83329_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_83330_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_83331_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_83332_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_83333_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_83334_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_83335_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_83336_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_83337_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_83338_ActivityName = {
    Text = "Abisso dissolto"
  },
  Activity_84175_ActivityName = {
    Text = "Archivi Ricorsivi"
  },
  Activity_84175_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Riscatta le ricompense negli Archivi Ricorsivi completando le missioni designate.
2. Le missioni sono raggruppate e un gruppo si sblocca ogni giorno dopo l'inizio dell'evento.
3. Sbloccare gli Archivi del Pellegrinaggio conferisce ricompense aggiuntive per il completamento delle missioni.
4. Nota: gli Archivi del Pellegrinaggio attivati avranno effetto solo in questo singolo evento degli Archivi.]]
  },
  Activity_84176_ActivityName = {
    Text = "Codice dell'Uroboro"
  },
  Activity_84176_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Riscatta le ricompense nel Codice dell'Ouroboros completando le missioni designate.
2. Le missioni sono raggruppate e un gruppo si sblocca ogni giorno dopo l'inizio dell'evento.
3. Sbloccare gli Archivi Premium conferisce ricompense aggiuntive per il completamento delle missioni.
4. Nota: gli Archivi Premium attivati avranno effetto solo in questo singolo evento degli Archivi.]]
  },
  Activity_89008_ActivityName = {
    Text = "Guidati Attraverso le Dimensioni"
  },
  Activity_89008_ActivityPlot = {
    Text = "Ha attraversato innumerevoli Dimensioni, innumerevoli mondi, e ha vissuto innumerevoli speranze e disperazioni, eppure non si fermerà mai. Perché sa esattamente dove si trova la sua destinazione — ovunque tu sia."
  },
  Activity_89008_ActivityTips = {
    Text = "<Title:Panoramica>\n1. Durante l'evento, i Custodi possono ricevere ricompense di accesso giornaliero in \"Guidati Attraverso le Dimensioni\" dopo aver effettuato l'accesso ogni giorno.\n2. Le ricompense verranno sbloccate in sequenza in base agli accessi cumulativi dei Custodi, e le ricompense di accesso giornaliero si aggiorneranno alle 9:00 (GMT+8).\n\n<Title:Missioni a Tempo Limitato>\nDurante l'evento, accedendo per un totale di 7 giorni si completerà la missione a tempo limitato e si riceverà un \"Voucher Skin Base (Fase 1)\" *1!\nDal 26 maggio 9:00 al 9 giugno 9:00 (GMT+8), potrai usare il \"Voucher Skin Base (Fase 1)\" in \"Negozio: Ordina Abbigliamento Illusione\" per scambiarlo con abbigliamento illusione base.\nUlteriori modi per ottenere il \"Voucher Skin Base (Fase 1)\" sono disponibili nella community e negli annunci."
  },
  Activity_89008_BannerText = {
    Text = "Accedi per ricevere tanti Nuclei puri"
  },
  Activity_89576_ActivityName = {
    Text = "Che la Speranza Fiorisca di Nuovo"
  },
  Activity_89576_ActivityPlot = {
    Text = "Accedi ogni giorno per ricevere fino a 16 copie della Ruota del destino SSR commemorativa \"Rinascita dalle Ceneri\"!"
  },
  Activity_89576_ActivityTips = {
    Text = "<Title:Panoramica>\nIl mondo sta crollando. In un mondo simile, la disperazione è la norma, il dolore è la norma. Devo abituarmi. Ma... c'è ancora un calore dormiente nel mio cuore, pronto a erompere.\n\n<Title:Regole dell'Evento>\nDurante il periodo dell'evento, i Custodi possono ricevere la Ruota del destino SSR in edizione limitata \"Rinascita dalle Ceneri\" da \"Che la Speranza Fiorisca di Nuovo\" dopo aver effettuato l'accesso ogni giorno, per un totale di 16 riscossioni disponibili.\nLe ricompense verranno sbloccate in sequenza in base agli accessi cumulativi dei Custodi. Le ricompense di accesso giornaliero si aggiorneranno alle 9:00 (GMT+8)."
  },
  Activity_89576_BannerText = {
    Text = "RdD SSR in edizione limitata gratis"
  },
  Activity_89729_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_89730_ActivityName = {
    Text = "Prigioniero riflesso"
  },
  Activity_89730_ActivityPlot = {
    Text = "Uccello, oh uccello, perché catene spezzate ancora si aggrappano ai tuoi piedi?\nUccello, oh uccello, perché canti solo nel cielo vasto e vuoto?\nTi sei strappato dai rovi, sei fuggito dalla gabbia, le tue ali distese sull'infinito deserto, eppure il tuo canto dolente mai si spegne.\nChi è il compagno fedele che agogni? Dove giace la vera dimora che cerchi?"
  },
  Activity_89730_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente è possibile partecipare solo a \"Sete di Conoscenza\"."
  },
  Activity_89730_ActivityTips = {
    Text = "<Title:Panoramica Evento>\n1. Durante l'evento, i Custodi potranno raccogliere le valute evento \"Libro della Conoscenza\", \"Libro di Matematica\" e \"Libro di Letteratura\" attraverso le modalità a tempo limitato \"Oltre i cieli\", \"Pattuglia Onirica\" e \"Ricompense Obiettivi\". Queste valute potranno essere utilizzate per acquistare oggetti in \"Sete di Conoscenza\", tra cui la Ruota del destino SR esclusiva dell'evento \"Lone Feather\", Luminous Core, Pure Core, ecc.\n2. Durante l'evento, \"Dreamscape: Oltre i cieli Parte I\" sarà disponibile per Accesso libero limitato, e completando gli obiettivi dell'evento si otterrà anche l'avatar esclusivo dell'evento \"In Nome della Chiave d'Argento: Castor\"!\n\n<Title:Durata Evento>\n1. 2 giugno 9:00 - 16 giugno 9:00 (GMT+8), tutte le modalità dell'evento sono disponibili per la partecipazione.\n2. 16 giugno 9:00 - 23 giugno 9:00 (GMT+8), solo \"Sete di Conoscenza\" e Ricompense Obiettivi saranno disponibili per la partecipazione.\n\n<Title:Oltre i cieli>\n1. \"Oltre i cieli\" è composto da 7 livelli, con 1 livello che si sblocca automaticamente ogni giorno.\n2. Ogni sfida consumerà 120 Menophin, e il completamento con successo garantirà valuta evento.\n3. Dopo aver completato un livello, la funzione \"Rivisitazione\" per quel livello verrà sbloccata. Nota bene: utilizzare la funzione \"Rivisitazione\" non garantirà Affinità.\n4. È possibile utilizzare l'assistenza degli Alumni per superare i livelli più facilmente.\n\n<Title:Sete di Conoscenza>\n\"Sete di Conoscenza\" dispone di tre negozi, che aprono nei seguenti orari:\n\"Corso Facoltativo Generale\": apre alle 9:00 del 2 giugno.\n\"Corso Facoltativo di Scienze\": apre alle 9:00 del 4 giugno.\n\"Corso Facoltativo di Letteratura\": apre alle 9:00 del 6 giugno.\nÈ possibile selezionare e acquistare gli oggetti direttamente all'interno dei negozi.\n\n<Title:Bonus Evento>\n1. I Custodi in possesso di specifici Risvegliatori o Ruote del destino (non è necessario che siano schierati) potranno ricevere bonus aggiuntivi di drop per le ricompense \"Libro della Conoscenza\", \"Libro di Matematica\" e \"Libro di Letteratura\" nelle missioni dei livelli di \"Oltre i cieli\", come segue:\nRisvegliatore \"Castor\": Illuminazione 0/1/2/3 e oltre, bonus 20%/30%/40%/50%.\nRuota del destino SSR \"Libertà Insostenibile\": Affinità 0/1/2/3 e oltre, bonus 20%/30%/40%/50%.\nRuota del destino SR \"Lone Feather\": Affinità 0/1/2/3 e oltre, bonus 20%/30%/40%/50%.\n2. I \"Bonus Evento\" di diversi Risvegliatori o Ruote del destino vengono calcolati in modo additivo.\n3. Da notare che le ricompense per il primo completamento con successo della Difficoltà Follia non saranno influenzate dai \"Bonus Evento\".\n\n<Title:Pattuglia Onirica>\n1. Riceverai automaticamente 60 \"Libro della Conoscenza\" ogni ora, con un accumulo massimo di 25 ore.\n\n<Title:Dreamscape>\n1. Durante l'evento, \"Dreamscape: Oltre i cieli Parte I\" potrà essere sbloccato gratuitamente.\n2. Al termine dell'evento, i progressi d'indagine di \"Dreamscape: Oltre i cieli Parte I\" verranno conservati, e il completamento di eventuali eventi d'indagine non terminati durante il periodo dell'evento garantirà comunque ricompense d'indagine coerenti con la durata dell'evento. Se \"Dreamscape: Oltre i cieli Parte I\" non è stato sbloccato durante l'evento, potrà comunque essere sbloccato dopo la fine dell'evento consumando \"Reality Verge\" *7.\n3. Indipendentemente dal fatto che ci si trovi nel periodo dell'evento o meno, dopo aver superato \"Dreamscape: Oltre i cieli Parte I\", si otterrà \"Posse: Derisione del Destino\"."
  },
  Activity_89730_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_89899_ActivityName = {
    Text = "Sartoria dell'Abito"
  },
  Activity_89899_ActivityTips = {
    Text = "<Title:Panoramica dell'attività>\n1. Durante l'attività, i Custodi possono usare i \"Monocoli Fantasmatici\" per ottenere Skin. La quantità di \"Monocoli Fantasmatici\" necessaria per ogni estrazione aumenterà.\n2. Le Skin Premium possono essere ottenute a partire dal 5° tentativo. Completare 10 estrazioni garantisce la Skin Premium corrente.\n3. Eventuali \"Monocoli Fantasmatici\" rimanenti al termine dell'attività verranno automaticamente convertiti in Essenza di Silver Core."
  },
  Activity_89899_BannerText = {
    Text = "Lotteria Skin Disponibile!"
  },
  Activity_90052_ActivityName = {
    Text = "Cervello Corrotto"
  },
  Activity_90052_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Cervello Corrotto\", i Custodi possono utilizzare la squadra preimpostata dal sistema che include \"Doll: Inferno\" per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, è possibile riscattare le ricompense demo nell'interfaccia dell'evento."
  },
  Activity_90493_ActivityName = {
    Text = "Addestramento al combattimento"
  },
  Activity_90493_ActivityTips = {
    Text = [[
Regole Evento:
1. I Custodi possono apprendere e praticare i contenuti di combattimento pertinenti negli Stadi corrispondenti.
2. Quando i Custodi completano gli Stadi di addestramento pratico corrispondenti, le ricompense possono essere riscuote in "Addestramento Pratico."]]
  },
  Activity_90861_ActivityName = {
    Text = "Fati Coniugati"
  },
  Activity_90861_ActivityTips = {
    Text = "<Title:Destini Coniugati>\nQuesti Archivi a tempo limitato contengono 8 pacchetti regalo. Il primo pacchetto regalo può essere riscattato gratuitamente, mentre i pacchetti 2–8 richiedono l'acquisto di \"Destini Coniugati\" prima di poter essere riscattati.\nDopo aver acquistato \"Destini Coniugati\", le ricompense del 2° pacchetto regalo potranno essere riscattate immediatamente; i pacchetti successivi richiederanno un certo periodo di attesa prima di poter essere riscattati.\nAcquistando \"Destini Coniugati\" prima delle 9:00 del 20 aprile si otterranno anche ricompense aggiuntive: l'avatar esclusivo \"Tessitrice delle Moire\" e \"Invito dell'Informe\" ×10! Acquistando dopo le 9:00 del 20 aprile non sarà più possibile ottenere le ricompense esclusive a tempo limitato.\nDopo l'acquisto, la durata di questi Archivi a tempo limitato diventerà permanente e l'evento si chiuderà il giorno successivo al riscatto di tutti i pacchetti regalo.\n\"Destini Coniugati\" sarà disponibile per l'acquisto fino alle 9:00 del 18 maggio."
  },
  Activity_90861_BannerText = {
    Text = "Archivi Speciali a Tempo Limitato!"
  },
  Activity_90863_ActivityName = {
    Text = "Arte dei Mille Desideri"
  },
  Activity_90863_ActivityTips = {
    Text = "<Title:Arte dei Mille Desideri>\nQuesto evento Archivi include 8 pacchetti regalo; il primo pacchetto regalo può essere riscattato gratuitamente.\nDopo aver acquistato \"Arte dei Mille Desideri\", puoi riscattare immediatamente il 2° pacchetto regalo e sbloccare i pacchetti dal 3° all'8° dopo specifici periodi di attesa.\nAcquista prima del 24 agosto alle ore 9:00 per ricevere in aggiunta l'avatar esclusivo \"Inganno in Movimento\" e \"Invito dell'Informe\" ×10!\nGli acquisti effettuati dopo questo orario non includeranno queste ricompense esclusive a tempo limitato. \"Arte dei Mille Desideri\" è disponibile per un periodo limitato; completa il tuo acquisto prima del 21 settembre alle ore 9:00. Dopo l'acquisto, la data di fine dell'evento Archivi verrà estesa al 28 settembre alle ore 9:00, dando a tutti i Custodi tutto il tempo necessario per riscattare le proprie ricompense!"
  },
  Activity_90863_BannerText = {
    Text = "Archivi Speciali a Tempo Limitato!"
  },
  Activity_90864_ActivityName = {
    Text = "Antifona dell'Ossario: Archivi a Tempo Limitato"
  },
  Activity_90864_ActivityTips = {
    Text = "<Title:Antifona dell'Ossario: Archivi a Tempo Limitato>\nQuesto evento Archivi a Tempo Limitato include 8 pacchetti. Il primo pacchetto può essere riscattato gratuitamente, mentre i pacchetti dal 2° all'8° possono essere riscattati solo dopo aver acquistato \"Antifona dell'Ossario: Archivi a Tempo Limitato\".\nDopo aver acquistato \"Antifona dell'Ossario: Archivi a Tempo Limitato\", potrai riscattare immediatamente la ricompensa del 2° pacchetto; i pacchetti successivi richiederanno un certo periodo di attesa prima di poter essere riscattati.\nAcquista prima del 14 luglio alle 9:00 (GMT+8) per ottenere l'Avatar Esclusivo: \"Fame dell'Eterna Notte\" e \"Invito del Senza Nome\" ×10!\nDisponibile fino al: 11 agosto alle 9:00 (GMT+8)."
  },
  Activity_90865_ActivityName = {
    Text = "Gestazione dell'Abisso: Archivi a Tempo Limitato"
  },
  Activity_90865_ActivityTips = {
    Text = "<Title:Gestazione dell'Abisso: Archivi a Tempo Limitato>\nQuesti Archivi a Tempo Limitato contengono 8 pacchetti regalo. Il primo pacchetto è disponibile gratuitamente.\nI pacchetti dal 2° all'8° richiedono l'acquisto di \"Gestazione dell'Abisso: Archivi a Tempo Limitato\" per essere riscattati.\nUna volta acquistato, potrai riscattare immediatamente il 2° pacchetto. I pacchetti rimanenti potranno essere riscattati dopo specifici periodi di attesa.\nPer un bonus esclusivo, acquista prima delle 9:00 del 17 novembre per ricevere l'avatar \"Elegia degli Abissi\" e 10 oggetti \"Invito del Senza Forma\". Questa offerta è limitata e non sarà disponibile dopo la scadenza.\nNota bene: \"Gestazione dell'Abisso: Archivi a Tempo Limitato\" è disponibile solo per un tempo limitato e non potrà più essere acquistato dopo le 9:00 del 15 dicembre."
  },
  Activity_91026_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_91027_ActivityName = {
    Text = "La Grande Conquista"
  },
  Activity_91027_ActivityPlot = {
    Text = "Un'era di grandezza può soccombere al tempo, ma lo spirito dei suoi guerrieri perdura in eterno.\nNessuna tomba potrà trattenerli; nessuna catena potrà vincolarli.\nQuando nuovi orizzonti chiamano, l'aroma di carne arrostita guida il loro cammino — dorata, lucente — e si lanciano all'assalto, afferrando la gloria con mani insanguinate.\nCantate, dunque! Cantate per il coraggio indomito, per l'impero sempiterno!\nRoma! O Roma!"
  },
  Activity_91027_ActivityStageEndContent = {
    Text = "L'evento è terminato. Ora puoi partecipare solo a \"Offrire Tributo\"."
  },
  Activity_91027_ActivityTips = {
    Text = "<Title:Panoramica Evento>\n1. Durante l'evento, i Custodi possono raccogliere la valuta evento \"Grigliata Leoniana\" attraverso la modalità a tempo limitato \"Predazione Sacra\". Questa valuta può essere utilizzata per acquistare oggetti in \"Offrire Tributo\", tra cui Nuclei di Lumen, Nuclei puri, ecc.\n2. Durante l'evento, \"Dominio Culinario\" è disponibile per accesso libero limitato.\n\n<Title:Durata Evento>\n1. 30 giugno 9:00 - 14 luglio 9:00 (GMT+8), tutte le modalità evento sono disponibili per la partecipazione.\n2. Dal 14 luglio 9:00 al 21 luglio 9:00 (GMT+8), solo \"Offrire Tributo\" e le Ricompense Obiettivi sono disponibili per la partecipazione.\n\n<Title:Predazione Sacra>\n1. \"Predazione Sacra\" è composta da 5 livelli, con 1 livello che si sblocca automaticamente ogni 2 giorni.\n2. Ogni sfida consumerà 120 Menophin, e il completamento con successo delle sfide fornirà valuta evento.\n3. Dopo aver completato un livello, la funzione \"Rivisita\" per quel livello verrà sbloccata. Nota bene: utilizzare la funzione \"Rievoca\" non fornirà Affinità.\n4. Puoi utilizzare l'assistenza degli Alumni per aiutarti a superare i livelli più facilmente.\n\n<Title:Offrire Tributo> Puoi selezionare e acquistare oggetti con la \"Grigliata Leoniana\" nel negozio evento.\n\n<Title:Paesaggio Onirico>\n1. Durante l'evento, \"Paesaggio Onirico: Dominio Culinario\" può essere sbloccato gratuitamente.\n2. Al termine dell'evento, i progressi d'indagine per \"Paesaggio Onirico: Dominio Culinario\" verranno conservati, e il completamento di eventuali eventi d'indagine non terminati durante il periodo dell'evento fornirà comunque ricompense d'indagine coerenti con la durata dell'evento. Se \"Paesaggio Onirico: Dominio Culinario\" non è stato sbloccato durante l'evento, potrà comunque essere sbloccato dopo la fine dell'evento consumando \"Soglia della Realtà\" *7.\n3. Indipendentemente dal fatto che ci si trovi nel periodo dell'evento o meno, dopo aver superato \"Paesaggio Onirico: Dominio Culinario\", riceverai \"Seguito: Risolutezza Vorace.\""
  },
  Activity_91027_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_91112_ActivityName = {
    Text = "Mostro nella Nebbia"
  },
  Activity_91112_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Mostro nella Nebbia\", i Custodi possono utilizzare formazioni preimpostate dal sistema che includono Mouchette per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, i Risvegliatori nella formazione non possono essere modificati.\n<Title:Ricompense dell'evento>\nDopo aver completato la sfida del livello per la prima volta, è possibile riscuotere le ricompense di prova dall'interfaccia dell'evento."
  },
  Activity_91355_ActivityName = {
    Text = "Pellegrinaggio dell'Eco: Regno Astrale III"
  },
  Activity_91355_ActivityPlot = {
    Text = "Memoria d'Illusione sigillata e archiviata, un viaggio registrato nel passato. Nei momenti del ricordo, non dimenticare di offrire il tuo reverente Tributo."
  },
  Activity_91356_ActivityName = {
    Text = "Archivi dell'Ossario"
  },
  Activity_91356_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Completa le missioni per ottenere ricompense negli Archivi dell'Ossario
2. Gli Archivi dell'Ossario restano accessibili in modo permanente
3. Sblocca gli Archivi Premium per ottenere ricompense extra al completamento delle missioni
Nota: gli Archivi Premium attivati hanno effetto solo in questo evento Archivi.]]
  },
  Activity_91719_ActivityName = {
    Text = "Voucher Skin Base: 2ª Edizione"
  },
  Activity_91719_ActivityPlot = {
    Text = "Voucher Skin Base: 2ª Edizione"
  },
  Activity_91719_ActivityTips = {
    Text = [[
<Title:Introduzione all'Evento>
1. Durante l'evento, i Custodi possono ottenere Voucher Skin Base completando determinate missioni dell'evento.]]
  },
  Activity_91728_ActivityName = {
    Text = "Apostolo del mare"
  },
  Activity_91728_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Apostolo del mare\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono Miryam per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscattare le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_94858_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_94859_ActivityName = {
    Text = "Archivi estivi"
  },
  Activity_94859_ActivityTips = {
    Text = "Regole dell'evento:\n1. Completa le missioni per ottenere ricompense negli \"Archivi estivi\".\n2. Dopo aver sbloccato gli \"Archivi Premium\", è possibile ottenere ricompense aggiuntive al completamento delle missioni.\n3. L'acquisto di questi \"Archivi Premium\" è a tempo limitato; non sarà più disponibile dopo la scadenza. I Custodi sono invitati a considerare l'acquisto entro il 6 ottobre alle 9:00.\n4. Nota bene: gli \"Archivi Premium\" sbloccati durante questo evento sono validi solo durante questo evento. I Custodi sono invitati a spendere con saggezza e razionalità."
  },
  Activity_94859_BannerText = {
    Text = "Archivi Speciali a Tempo Limitato!"
  },
  Activity_94860_ActivityName = {
    Text = "Estate sotto il Sole Nero"
  },
  Activity_94860_ActivityPlot = {
    Text = [[
Estate, mare, sole splendente e tanti volti familiari.
Sotto la luce del sole nero, dimentica tutto e affoga in questo sogno di carnevale che esaudisce ogni fantasia.]]
  },
  Activity_94860_ActivityTips = {
    Text = "<Title:Panoramica Evento>\n1. Durante l'evento, \"Paesaggio Onirico: Arrivederci, Terra di Mai\" è disponibile per accesso libero limitato!\n2. Durante l'evento, accedi per un totale di 7 giorni per ricevere \"Nucleo di Lumen\" *10 nella \"Festa d'Estate\" e, il 7° giorno, ricevi inoltre l'avatar di battaglia in edizione limitata \"Generale della Pallavolo\".\n\n<Title:Durata Evento>\n1. Dal 1° settembre, ore 9:00 al 6 ottobre, ore 9:00 (GMT+8), tutte le attività sono disponibili per la partecipazione.\n\n<Title:Paesaggio Onirico>\n1. Durante l'evento, \"Paesaggio Onirico: Arrivederci, Terra di Mai\" può essere sbloccato gratuitamente.\n2. Al termine dell'evento, i progressi d'indagine di \"Paesaggio Onirico: Arrivederci, Terra di Mai\" verranno conservati, e completare eventuali eventi d'indagine non terminati durante l'evento garantirà le stesse ricompense d'indagine previste durante l'evento. Se \"Paesaggio Onirico: Arrivederci, Terra di Mai\" non è stato sbloccato durante l'evento, potrà comunque essere sbloccato successivamente consumando \"Soglia della Realtà\" *7.\n3. Indipendentemente dal fatto che sia avvenuto durante l'evento o meno, completare \"Paesaggio Onirico: Arrivederci, Terra di Mai\" garantirà il Posse: \"Ricordo di Mezza Estate\"."
  },
  Activity_94860_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_95190_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_95191_ActivityName = {
    Text = "Discesa di un Milione di Soli"
  },
  Activity_95191_ActivityPlot = {
    Text = "Cantano una litania per la loro Signora dall'Eterna Fiamma, un coro che promette di non dimenticare mai.\nDal più alto dei cieli Ella discende in una tempesta di luce splendente, la Sua voce proclama la gloria eterna. Quando i Suoi piedi toccheranno la terra, una luce ambrata cadrà sul mondo.\nQuesto è il funerale che Ella offre."
  },
  Activity_95191_ActivityStageEndContent = {
    Text = "L'evento è terminato, attualmente è possibile partecipare solo a \"Fortezza Nascosta\""
  },
  Activity_95191_ActivityTips = {
    Text = "<Title:Panoramica dell'evento>\n1. Durante il periodo dell'evento, i Custodi possono raccogliere le valute dell'evento \"Sigillo\" della Ricchezza, \"Sigillo\" della Morte e \"Sigillo\" della Guerra attraverso le modalità a tempo limitato \"Caccia dei carbonizzati\", \"Il Falò Silenzioso\" e le \"Ricompense obbiettivi\". Queste valute possono essere utilizzate per acquistare oggetti in \"Una Base Nascosta\", inclusi la Ruota del destino SR esclusiva dell'evento \"Sole Imminente\", Nucleo Luminoso, Nucleo puro e molto altro.\n2. Durante il periodo dell'evento, \"Tormento Eterno\" sarà accessibile gratuitamente e completando gli obiettivi dell'evento si otterrà anche l'avatar esclusivo dell'evento \"Con la Chiave d'Argento: Kathigu-Ra\"!\n\n<Title:Durata dell'evento>\n1. Dal 18 agosto alle 9:00 al 1 settembre alle 9:00 (GMT+8), tutte le modalità di gioco dell'evento sono disponibili.\n2. Dal 1 settembre alle 9:00 all'8 settembre alle 9:00 (GMT+8), saranno disponibili solo \"Una Base Nascosta\" e le Ricompense obbiettivi.\n\n<Title:Caccia dei carbonizzati>\n1. \"Caccia dei carbonizzati\" contiene 7 livelli, con 1 livello che si sblocca automaticamente ogni giorno.\n2. Ciascuna sfida consuma 120 Menofina e il completamento con successo conferisce valuta dell'evento.\n3. Dopo aver superato un livello, viene sbloccata la sua funzione \"Ricostituzione\". Attenzione: non si ottiene Affinità quando si usa la funzione \"Ricostituzione\".\n4. Puoi utilizzare gli Alumni per ricevere assistenza e rendere il completamento più semplice.\n\n<Title:Una Base Nascosta>\nCi sono tre negozi in \"Una Base Nascosta\", con i seguenti orari di apertura:\nCamera del Tesoro: apre alle 9:00 del 18 agosto.\nSala Incarichi: apre alle 9:00 del 20 agosto.\nAccampamento di Guerra: apre alle 9:00 del 22 agosto.\nPuoi selezionare e acquistare direttamente gli oggetti nei negozi.\n\n<Title:Bonus dell'evento>\n1. Possedere determinati Risvegliatori o Ruote del destino (non è necessario schierarli) conferisce bonus ai rilasci di \"Sigillo\" della Ricchezza, \"Sigillo\" della Morte e \"Sigillo\" della Guerra nelle ricompense dei livelli di \"Caccia dei carbonizzati\". I bonus specifici sono i seguenti:\nRisvegliatore \"Kathigu-Ra\": Illuminare 0/1/2/3 e oltre, conferisce un bonus del 20%/30%/40%/50%.\nRuota del destino SSR \"Morte Color Ambra\": Ascensione 0/1/2/3 e oltre, conferisce un bonus del 20%/30%/40%/50%.\nRuota del destino SR \"Sole Imminente\": Ascensione 0/1/2/3 e oltre, conferisce un bonus del 20%/30%/40%/50%.\n2. I bonus provenienti da diversi Risvegliatori o Ruote del destino si accumulano.\n3. Nota speciale: le ricompense per il primo completamento a difficoltà Follia non sono influenzate dai bonus dell'evento.\n\n<Title:Il Falò Silenzioso>\n1. Ottieni automaticamente 60 \"Sigillo\" della Ricchezza ogni ora, fino a un massimo accumulabile di 25 ore.\n\n<Title:L'errante>\n1. Durante l'evento, \"Tormento Eterno\" può essere sbloccato gratuitamente.\n2. Al termine dell'evento, i progressi di esplorazione di \"Tormento Eterno\" saranno mantenuti. Completare gli eventi di esplorazione non terminati dopo l'evento conferirà comunque le stesse ricompense di esplorazione previste durante l'evento. Se \"Tormento Eterno\" non è stato sbloccato durante l'evento, potrà comunque essere sbloccato consumando 3 Punto di partenza della realtà dopo l'evento.\n3. Indipendentemente dal fatto che avvenga durante l'evento o meno, completare \"L'errante: Tormento Eterno\" conferisce la \"Posse: Sole Immortale\"."
  },
  Activity_95191_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_95492_ActivityName = {
    Text = "Il Favore di Sua Maestà"
  },
  Activity_95492_ActivityPlot = {
    Text = "Egli è il sovrano generoso, gentile e benevolo che governa il regno dei morti. Benvenuto, straniero che ancora non è morto, la tua fragranza ha conquistato il suo favore. Accetta questa ricompensa: le porte di questo castello resteranno sempre aperte per te."
  },
  Activity_95492_ActivityTips = {
    Text = "<Title:Introduzione>\n1. Durante il periodo dell'evento, i Custodi possono accedere ogni giorno per ricevere la ricompensa di accesso giornaliero ne \"Il Favore di Sua Maestà\".\n2. Le ricompense verranno sbloccate in sequenza in base agli accessi cumulativi del Custode, e la ricompensa di accesso giornaliero si aggiornerà alle 9:00 (GMT+8).\n"
  },
  Activity_95492_BannerText = {
    Text = "Accedi per ricevere tanti Nuclei puri"
  },
  Activity_95977_ActivityName = {
    Text = "Estetica Necromantica"
  },
  Activity_95977_ActivityPlot = {
    Text = "La morte non è la fine della vita, ma la sua trasformazione.\nNon temere l'ignoto, caro Ospite.\nAlla grande cerimonia del carnevale, contemplerai la macabra bellezza dei non-morti — guidato dalla mano di quel gentile anfitrione."
  },
  Activity_95977_ActivityStageEndContent = {
    Text = "L'Evento è Terminato, attualmente è possibile partecipare solo alla \"Sala da Pranzo dell'Ossario\"."
  },
  Activity_95977_ActivityTips = {
    Text = "<Title:Panoramica dell'evento>\nDurante l'evento, i Custodi possono raccogliere valuta evento attraverso le modalità a tempo limitato \"Banchetto d'Anime\" e \"Ricompense Obiettivi\". La valuta evento può essere utilizzata nella \"Sala da Pranzo dell'Ossario\" per scambiare ricompense, tra cui la Ruota del destino SR limitata \"Macabre Prelibatezze\", Pietra Eterica, Nucleo Puro, Nucleo di Lumen e altro.\n\n<Title:Durata dell'evento>\n1. Dal 21 luglio alle 9:00 al 4 agosto alle 9:00 (GMT+8), tutti i contenuti dell'evento sono disponibili.\n2. Dal 4 agosto alle 9:00 all'11 agosto alle 9:00 (GMT+8), solo la \"Sala da Pranzo dell'Ossario\" e le \"Ricompense Obiettivi\" restano attive; tutti gli altri contenuti termineranno e non saranno più disponibili.\n\n<Title:Banchetto d'Anime>\n1. Il \"Banchetto d'Anime\" include 5 stage, ciascuno si apre automaticamente ogni 2 giorni.\n2. Ogni sfida consuma 120 Menophin. Completare con successo una sfida garantisce valuta evento.\n3. Dopo aver superato uno stage, la funzione \"Rievocazione\" per quello stage si sblocca. Nota bene: l'uso della funzione \"Rievocazione\" non concede Affinità.\n4. È possibile utilizzare la Cooperazione Alumni per facilitare il completamento degli stage.\n\n<Title:Bonus dell'evento>\n1. Possedere specifici Risvegliatori o Ruote del destino (non è necessario schierarli) garantisce bonus aggiuntivi alle ricompense di \"Falangi Putrefatte\" negli stage del \"Banchetto d'Anime\" (inclusa la Rievocazione). I dettagli sono i seguenti:\nRisvegliatore \"Doresain\": Illuminazione 0/1/2/3+, bonus 20%/30%/40%/50%\nRuota del destino SSR \"Bacio del Riposo\": Ascensione 0/1/2/3+, bonus 20%/30%/40%/50%\nRuota del destino SR \"Macabre Prelibatezze\": Ascensione 0/1/2/3+, bonus 20%/30%/40%/50%\n2. I bonus di diversi Risvegliatori o Ruote del destino sono cumulabili.\n3. Nota speciale: le ricompense del primo completamento in Difficoltà Follia non sono influenzate da questi bonus dell'evento.\n\n<Title:Sala da Pranzo dell'Ossario>\n1. Ogni \"Richiesta Pietanze\" consuma 850 \"Falangi Putrefatte\" e garantisce casualmente una delle cinque possibili ricompense dalla \"Sala da Pranzo dell'Ossario\".\n2. Le ricompense della \"Sala da Pranzo dell'Ossario\" sono suddivise in \"Oggetti Speciali\" e \"Oggetti Comuni\". Il ripristino riporta le quantità residue degli oggetti speciali al loro limite massimo. Le regole specifiche sono le seguenti:\n(1) Primi 5 ripristini: quando non rimangono \"Oggetti Speciali\", i Custodi possono scegliere di ripristinare, riportando sia gli \"Oggetti Speciali\" che gli \"Oggetti Comuni\" alla quantità massima; in alternativa, possono continuare a scambiare. Quando anche gli \"Oggetti Comuni\" si esauriscono, è necessario un ripristino prima di poter effettuare ulteriori scambi.\n(2) Dal 6° ripristino in poi: il ripristino è consentito solo quando non rimangono \"Oggetti Comuni\". Dopo il ripristino, gli \"Oggetti Comuni\" vengono riportati alla quantità massima, ma gli \"Oggetti Speciali\" non verranno più reintegrati.\n3. Dopo l'11 agosto alle 9:00 (GMT+8), eventuali \"Falangi Putrefatte\" non scambiate verranno convertite in \"Buono Rosa*40\" a un tasso fisso. Si prega di controllare la propria casella di posta."
  },
  Activity_95977_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_95978_ActivityName = {
    Text = "Cofanetto Nucleo Spirituale I"
  },
  Activity_95978_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Doresain\" può attivare <BlueQuality:Illuminare 3>"
  },
  Activity_95979_ActivityName = {
    Text = "Signore di Necrovia"
  },
  Activity_95979_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Signore di Necrovia\", i Custodi possono utilizzare una formazione preimpostata dal sistema che include Doresain per affrontare il livello designato un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione.\n<Title:Ricompense dell'evento>\nAl primo completamento della sfida del livello, è possibile riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_95980_ActivityName = {
    Text = "Cofanetto Nucleo Spirito II"
  },
  Activity_95980_ActivityPlot = {
    Text = "Dopo l'acquisto, \"Doresain\" può attivare\n<BlueQuality:Impulso Psiche +4, Sblocca Sovraesaltazione>"
  },
  Activity_96174_ActivityName = {
    Text = "Detective Fortunato"
  },
  Activity_96174_ActivityTips = {
    Text = [[
<Title:Regole dell'evento>
 Durante l'evento "Detective Fortunato", i Custodi possono utilizzare le formazioni preimpostate dal sistema contenenti Ryker per affrontare i livelli designati un numero illimitato di volte.
Durante i livelli dell'evento, i Risvegliatori nella Formazione squadra non possono essere modificati. 
<Title:Ricompense dell'evento>
 Dopo aver completato con successo la sfida del livello per la prima volta, puoi riscuotere le ricompense di prova nell'interfaccia dell'evento.]]
  },
  Activity_96617_ActivityName = {
    Text = "Cuore Cremisi"
  },
  Activity_96617_ActivityTips = {
    Text = "<Title:Regole dell'Evento>\n1. I Custodi possono riscattare le ricompense in \"Cuore Cremisi\" dopo aver completato le missioni designate.\n2. \"Cuore Cremisi\" terminerà il 23 marzo alle 21:00 (GMT+8).\n3. Dopo aver sbloccato gli \"Archivi Premium\", sarà possibile riscattare ricompense aggiuntive al completamento delle missioni.\n4. Nota bene: gli \"Archivi Premium\" sbloccati in questo evento sono validi solo per questo evento. Si consiglia ai Custodi di spendere in modo razionale."
  },
  Activity_96617_BannerText = {
    Text = "Archivi Speciali a Tempo Limitato!"
  },
  Activity_96838_ActivityName = {
    Text = "Il Lato Oscuro della Tela"
  },
  Activity_96838_ActivityPlot = {
    Text = "Un cataclisma di colori, una frenesia di forme.\nUna tela quasi familiare, macchiata di pennellate di sangue,\ndove sotto la spatola le anime tremano e sussurrano dal lato oscuro della tela.\nL'arte più reale e perfetta giace celata dietro il velo della follia,\npoiché solo squarciando quella caotica facciata si può intravedere il volto crudo e interiore del mondo."
  },
  Activity_96838_ActivityStageEndContent = {
    Text = "L'evento è terminato. Attualmente, solo \"Lo Studio di Pickman\" è disponibile."
  },
  Activity_96838_ActivityTips = {
    Text = "<Title:Panoramica dell'evento>\n1. Durante il periodo dell'evento, i Custodi possono raccogliere le valute dell'evento \"Colore della Verità\", \"Colore dei Sogni\" e \"Colore della Follia\" attraverso la modalità a tempo limitato \"Schizzo bizzarro\" e le \"Ricompense obbiettivi\". \"Colore della Verità\", \"Colore dei Sogni\" e \"Colore della Follia\" possono essere utilizzati per acquistare oggetti nello \"Studio di Pickman\", inclusi la Ruota del destino SR esclusiva dell'evento \"Pennello Assetato\", Nucleo Luminoso, Nucleo puro e molto altro.\n2. Durante il periodo dell'evento, \"L'errante: Tela macabra\" sarà accessibile gratuitamente per un periodo limitato. Completando gli obiettivi dell'evento si otterrà anche l'avatar esclusivo dell'evento \"Con la Chiave d'Argento: Pickman\"!\n\n<Title:Durata dell'evento>\n1. Dall'8 settembre alle 9:00 al 22 settembre alle 9:00 (GMT+8), è possibile partecipare a tutte le modalità di gioco dell'evento.\n2. Dal 22 settembre alle 9:00 al 29 settembre alle 9:00 (GMT+8), sarà possibile partecipare solo allo \"Studio di Pickman\" e alle Ricompense obbiettivi.\n\n<Title:Schizzo bizzarro>\n1. \"Schizzo bizzarro\" è composto da 7 livelli, con 1 livello che si sblocca automaticamente ogni giorno.\n2. Ciascuna sfida consumerà 120 Menofina e il completamento con successo delle sfide ricompenserà con valuta dell'evento.\n3. Dopo aver superato un livello, verrà sbloccata la funzione \"Ricostituzione\" per quel livello. Attenzione: l'uso della funzione \"Ricostituzione\" non conferirà Affinità.\n4. Puoi usare il supporto degli Alumni per superare i livelli più facilmente.\n\n<Title:Studio di Pickman>\n1. Lo \"Studio di Pickman\" comprende tre negozi, che aprono nei seguenti orari:\n \"Studio della Verità\": apre alle 9:00 dell'8 settembre.\n \"Studio dei Sogni\": apre alle 9:00 del 10 settembre.\n \"Studio della Follia\": apre alle 9:00 del 12 settembre.\n2. Ciascun riscatto consumerà 750 \"Colore della Verità\"/\"Colore dei Sogni\"/\"Colore della Follia\", conferendo casualmente cinque ricompense oggetto dallo studio.\n3. Le ricompense oggetto di ciascuno studio sono suddivise in \"Oggetti Speciali\" e \"Oggetti comuni\". Durante i ripristini, la quantità rimanente delle ricompense oggetto speciali può essere ripristinata al limite massimo, secondo le seguenti regole specifiche:\n(1) Per i primi due ripristini: quando non rimangono più oggetti speciali, i Custodi possono scegliere di ripristinare, riportando le quantità rimanenti sia degli \"Oggetti Speciali\" sia degli \"Oggetti comuni\" al limite massimo; possono anche scegliere di continuare a riscattare. Quando non rimangono più oggetti comuni, è necessario eseguire un ripristino per continuare a riscattare.\n(2) Dal terzo ripristino in poi: il ripristino può essere eseguito solo quando non rimangono più oggetti comuni, riportando le quantità rimanenti degli oggetti comuni al limite massimo. Gli oggetti speciali non verranno più ripristinati.\n\n<Title:Bonus dell'evento>\n1. I Custodi che possiedono specifici Risvegliatori o Ruote del destino (non è necessario schierarli) possono ricevere bonus di rilascio aggiuntivi per \"Colore della Verità\", \"Colore dei Sogni\" e \"Colore della Follia\" nelle ricompense delle missioni di \"Schizzo bizzarro\". I bonus specifici sono i seguenti:\n Risvegliatore \"Pickman\": Illuminare 0/1/2/3 e oltre, bonus del 20%/30%/40%/50%.\n Ruota del destino SSR \"Realismo Paradossale\": Ascensione 0/1/2/3 e oltre, bonus del 20%/30%/40%/50%.\n Ruota del destino SR \"Pennello Assetato\": Ascensione 0/1/2/3 e oltre, bonus del 20%/30%/40%/50%.\n2. I \"bonus dell'evento\" di diversi Risvegliatori o Ruote del destino sono calcolati in modo cumulativo.\n3. Nello specifico, le ricompense per il primo completamento della Difficoltà Follia non saranno influenzate dai \"bonus dell'evento\".\n\n<Title:L'errante>\n1. Durante il periodo dell'evento, \"L'errante: Tela macabra\" può essere sbloccato gratuitamente.\n2. Al termine dell'evento, i progressi di esplorazione di \"L'errante: Tela macabra\" saranno mantenuti. Completare eventi di esplorazione non terminati durante l'evento conferirà comunque ricompense di esplorazione coerenti con quelle dell'evento. Se \"L'errante: Tela macabra\" non è stato sbloccato durante l'evento, potrà comunque essere sbloccato al termine consumando \"Punto di partenza della realtà\" *3.\n3. Indipendentemente dal fatto che avvenga durante l'evento o meno, dopo aver completato \"L'errante: Tela macabra\", potrai ottenere \"Posse: Tonalità del Vuoto\"."
  },
  Activity_96838_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_96839_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_97190_ActivityName = {
    Text = "Archivi di Necrovia"
  },
  Activity_97190_ActivityTips = {
    Text = [[
Regole dell'evento:
1. Completa le missioni per ottenere ricompense negli Archivi di Necrovia
2. Gli Archivi di Necrovia restano accessibili permanentemente
3. Sblocca gli Archivi Premium per ottenere ricompense extra al completamento delle missioni
Nota: gli Archivi Premium attivati hanno effetto solo in questo evento degli Archivi.]]
  },
  Activity_97190_BannerText = {
    Text = "Archivi Speciali a Tempo Limitato!"
  },
  Activity_97297_ActivityName = {
    Text = "Regina delle Spine"
  },
  Activity_97297_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Regina delle Spine\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono Wanda per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_97672_ActivityName = {
    Text = "Rito della Nascita Divina"
  },
  Activity_97672_ActivityPlot = {
    Text = "Non piangete per il passato di questo magnifico sacrificio.\nOffrite sangue e ossa. Offrite spirito e carne.\nOffrite la vostra libertà. Offrite la vostra vita.\nElla è destinata a una gloria senza misura, e a un'agonia insostenibile.\nElla è la Figlia di Dio. Ella è la Madre di Dio.\nE questo destino orrendo, abominevole — lo ha accettato di sua volontà."
  },
  Activity_97672_ActivityStageEndContent = {
    Text = "L'evento è terminato e attualmente è possibile partecipare solo a \"I Sette Giorni della Creazione\""
  },
  Activity_97672_ActivityTips = {
    Text = "<Title:Panoramica dell'evento>\n1. Durante l'evento, i Custodi possono raccogliere le valute dell'evento \"Incenso Lenitivo\", \"Incenso Calmante\" e \"Incenso Onirico\" attraverso la modalità a tempo limitato \"Settimana della Teofania\" e le \"Ricompense obiettivi\". \"Incenso Lenitivo\", \"Incenso Calmante\" e \"Incenso Onirico\" possono essere utilizzati per acquistare oggetti nella \"Camera Sacra\", tra cui l'esclusiva Ruota del destino SR dell'evento \"Tossina degli Anelli Blu\", Nucleo Luminoso, Nucleo puro e altro ancora.\n2. Completare gli obiettivi dell'evento durante l'evento conferirà anche l'avatar esclusivo dell'evento \"Con la Chiave d'Argento: Murphy: Falsonata\"!\n\n<Title:Durata dell'evento>\n1. Dal 24 novembre alle 9:00 al 15 dicembre alle 9:00 (GMT+8), tutte le modalità dell'evento sono disponibili.\n2. Dal 15 dicembre alle 9:00 al 22 dicembre alle 9:00 (GMT+8), sono disponibili solo la \"Camera Sacra\" e le Ricompense obiettivi.\n\n<Title:Settimana della Teofania>\n1. \"Settimana della Teofania\" include 7 livelli, con 1 livello che si apre automaticamente ogni giorno.\n2. Ogni sfida consumerà 120 punti di Menofina e le sfide completate con successo faranno guadagnare valuta dell'evento.\n3. Dopo aver superato un livello, la funzione \"Ricostituzione\" per quel livello sarà sbloccata. Nota: l'utilizzo della funzione \"Ricostituzione\" non farà guadagnare Affinità.\n4. Puoi usare il supporto degli Alumni per aiutarti a superare i livelli più facilmente.\n\n<Title:Carnevale profano>\n Dopo l'inizio dell'evento, riceverai automaticamente 60 \"Incenso Lenitivo\" ogni ora, fino a un accumulo massimo di 25 ore.\n\n<Title:Camera Sacra>\n1. La \"Camera Sacra\" dispone di tre negozi con i seguenti orari di apertura:\n\"Sogno di Delizia\": apre alle 9:00 del 24 novembre.\n\"Sogno della Nascita Divina\": apre alle 9:00 del 25 novembre.\n\"Incubo della Disperazione\": apre alle 9:00 del 26 novembre.\n2. Ogni offerta consumerà 750 \"Incenso Lenitivo\"/\"Incenso Calmante\"/\"Incenso Onirico\", assegnando casualmente cinque ricompense oggetto dalla camera.\n3. Le ricompense oggetto di ciascuna camera sono suddivise in \"Oggetti Speciali\" e \"Oggetti comuni\". Al momento del ripristino, puoi ripristinare la quantità rimanente delle ricompense degli oggetti speciali al limite massimo. Le regole specifiche sono:\n(1) Per i primi 2 ripristini: quando non rimangono più \"Oggetti Speciali\", i Custodi possono scegliere di ripristinare, reimpostando le quantità rimanenti sia degli \"Oggetti Speciali\" che degli \"Oggetti comuni\" al limite massimo. Possono anche scegliere di continuare a offrire, ma quando non ci sono più \"Oggetti comuni\", è necessario un ripristino per continuare a offrire.\n(2) A partire dal 3° ripristino in poi: un ripristino può essere effettuato solo quando non rimangono più \"Oggetti comuni\", il che riporterà le quantità rimanenti di \"Oggetti comuni\" al limite massimo. Gli \"Oggetti Speciali\" non verranno più ripristinati.\n\n<Title:Bonus evento>\n1. I Custodi in possesso di specifici Risvegliatori o Ruote del destino (non è necessario schierarli) possono ottenere bonus di ottenimento aggiuntivi per \"Incenso Lenitivo\", \"Incenso Calmante\" e \"Incenso Onirico\" nelle ricompense delle missioni di livello di \"Settimana della Teofania\". I bonus specifici sono i seguenti:\nRisvegliatore \"Murphy: Falsonata\": Illuminare 0/1/2/3 e superiore, bonus del 20%/30%/40%/50%.\nRuota del destino SSR \"Uteri Somnia\": Ascensione 0/1/2/3 e superiore, bonus del 20%/30%/40%/50%.\nRuota del destino SR \"Tossina degli Anelli Blu\": Ascensione 0/1/2/3 e superiore, bonus del 20%/30%/40%/50%.\n2. I \"Bonus evento\" di diversi Risvegliatori o Ruote del destino sono calcolati cumulativamente.\n3. In particolare, le ricompense di primo completamento per le sfide a Difficoltà Follia non saranno influenzate dai \"Bonus evento\"."
  },
  Activity_97672_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_97853_ActivityName = {
    Text = "Se Tutto Fosse Come Sempre"
  },
  Activity_97853_ActivityPlot = {
    Text = "Hai mai immaginato come sarebbe la vita di tutti se il disastro non avesse mai colpito?\nIl tuo potere di salvare il mondo non ha dove essere impiegato, e ogni giorno ti affanni per una banale vita universitaria e per guadagnare una misera quantità di crediti. Il cortile non è più popolato da figure che si allenano per la battaglia; al suo posto, file di tende di tela per le attività dei club, insieme a voci di reclutamento e grida giocose. Quando suona la campanella, gli studenti affamati riempiono immediatamente la mensa...\nSe bussassi alle porte di coloro a cui tieni, che tipo di volti sorridenti vedresti?"
  },
  Activity_97853_ActivityStageEndContent = {
    Text = "L'evento \"Se Tutto Fosse Come Sempre\" è terminato. Attualmente è possibile partecipare solo all'\"Edificio del Consiglio Studentesco\"."
  },
  Activity_97853_ActivityTips = {
    Text = "<Title:Panoramica dell'Evento>\n1. Durante l'evento, puoi raccogliere la valuta evento \"Conchiglie della riviera\" attraverso la modalità a tempo limitato \"Novità sotto il Sole\". Puoi usare le \"Conchiglie della riviera\" per acquistare oggetti nell'\"Edificio del Consiglio Studentesco\", tra cui Nucleo di Lumen, Nucleo puro, Frammento di Pietra Eterica e altro.\n2. Durante l'evento, \"Paesaggio Onirico: Arrivederci, Terra di Mai\" sarà disponibile per Accesso libero limitato!\n\n<Title:Durata dell'Evento>\n1. 6 ottobre, 9:00 - 20 ottobre, 9:00 (GMT+8): tutte le modalità evento sono disponibili.\n2. 20 ottobre, 9:00 - 27 ottobre, 9:00 (GMT+8): puoi partecipare solo all'\"Edificio del Consiglio Studentesco\" e riscuotere le Ricompense Obiettivi.\n\n<Title:Novità sotto il Sole>\n1. \"Novità sotto il Sole\" è composta da 5 livelli, con uno che si sblocca automaticamente ogni 2 giorni.\n2. Ogni sfida consumerà 120 Menofina, e il completamento con successo ti frutterà valuta evento.\n3. Dopo aver completato un livello, la funzione \"Rievocazione\" per quel livello verrà sbloccata. Nota: Quando utilizzi la funzione \"Rievocazione\", non puoi ottenere Affinità.\n4. Puoi arruolare l'aiuto degli Alumni per superare i livelli più facilmente.\n\n<Title:Bonus Attività>\n1. Sblocca gli \"Archivi Premium\" negli \"Archivi dello Psichiatra\" per attivare un bonus del 100% sulla raccolta di \"Conchiglie della riviera\" (inclusa la rievocazione)\n\n<Title:Edificio del Consiglio Studentesco>\nL'\"Edificio del Consiglio Studentesco\" dispone di un negozio che apre il 6 ottobre alle 9:00.\nNel negozio, puoi selezionare oggetti per l'acquisto diretto.\n\n<Title:Paesaggio Onirico>\n1. Durante l'evento, puoi sbloccare \"Paesaggio Onirico: Arrivederci, Terra di Mai\" gratuitamente.\n2. Al termine dell'evento, i tuoi progressi d'indagine per \"Paesaggio Onirico: Arrivederci, Terra di Mai\" saranno conservati. Completare eventuali eventi d'indagine non terminati durante il periodo dell'evento ti frutterà comunque ricompense d'indagine coerenti con il periodo dell'evento. Se non hai sbloccato \"Paesaggio Onirico: Arrivederci, Terra di Mai\" durante l'evento, puoi comunque sbloccarlo dopo l'evento consumando \"Soglia della Realtà\" *7.\n3. Indipendentemente dal fatto che sia durante l'evento o meno, completare \"Paesaggio Onirico: Arrivederci, Terra di Mai\" ti garantirà \"Compagnia: Un Sogno Fugace\"."
  },
  Activity_97853_BannerText = {
    Text = "Evento a tempo limitato ora disponibile!"
  },
  Activity_97854_ActivityName = {
    Text = "Sblocco Gratuito Sottomissioni"
  },
  Activity_97950_ActivityName = {
    Text = "Archivi delle vacanze"
  },
  Activity_97950_ActivityPromotionalText1 = {
    Text = "Le \"Conchiglie marine\" ricevono un bonus del 100% sul drop!"
  },
  Activity_97950_ActivityTips = {
    Text = "Regole dell'evento:\n1. Dopo che il Custode ha completato le missioni d'archivio designate, può ottenere ricompense negli \"Archivi delle vacanze\".\n2. Dopo aver sbloccato gli \"Archivi Premium\", è possibile ottenere ricompense aggiuntive al completamento delle missioni.\n3. Dopo aver sbloccato gli \"Archivi Premium\", è possibile ricevere un bonus del 100% aggiuntivo di \"Conchiglia marina\" nelle ricompense delle missioni della fase \"Novità sotto il Sole\" (inclusa la rievocazione).\n4. Da notare che le ricompense per il primo completamento a difficoltà Follia non saranno influenzate dal \"Bonus evento\".\n5. L'acquisto di questi \"Archivi Premium\" è a tempo limitato; non sarà più disponibile dopo la scadenza. I Custodi sono invitati a considerare l'acquisto entro il 20 ottobre alle 9:00.\n4. Nota bene: gli \"Archivi Premium\" sbloccati in questo evento sono validi solo durante questo evento."
  },
  Activity_97950_BannerText = {
    Text = "Archivi Speciali a Tempo Limitato!"
  },
  Activity_97995_ActivityName = {
    Text = "Il Richiamo della Grande Zucca"
  },
  Activity_97995_ActivityTips = {
    Text = "<Title:Panoramica>\nL’inquietante luce delle candele, un vivace banchetto notturno: la piccola strega a caccia di dolci fa il suo grandioso ingresso circondata dai fantasmi!\n«Mani in alto! Voglio tutte le vostre caramelle mou, il cioccolato, le caramelle al latte, le gelatine alla frutta... Anzi, dammi tutte le caramelle che hai!»\n«Dici che lo zucchero filato è troppo appiccicoso da incartare? Ugh, dammelo e basta! Lo mangerò subito.»\n\n<Title:Regole dell’evento>\n1. Durante l’evento, partecipa alla Lotteria Skin usando le «Caramelle di Zucca Spettrale» per ottenere il nuovo costume a 4 stelle di Murphy, «Ladro di Caramelle»!\n2. La prima estrazione è gratuita! Ogni acquisto di «Caramelle di Zucca Spettrale» richiede «Argento primordiale» ×60. Dalla 2ª alla 10ª estrazione servono rispettivamente ×1/2/2/3/5/5/5/5/5 «Caramelle di Zucca Spettrale».\n3. Dalla 5ª estrazione in poi c’è la possibilità di ottenere una Skin Risvegliato a 4 stelle. La Skin è garantita entro 10 estrazioni.\n4. Al termine dell’evento, le «Caramelle di Zucca Spettrale» rimanenti verranno ritirate tramite posta e rimborsate al prezzo originale in Argento primordiale."
  },
  Activity_97995_BannerText = {
    Text = "Lotteria skin a tempo limitato ora disponibile!"
  },
  Activity_98445_ActivityName = {
    Text = "Artista Eterno"
  },
  Activity_98445_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Artista Eterno\", i Custodi possono utilizzare squadre preimpostate dal sistema che includono Hameln per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella formazione della squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato con successo la sfida del livello per la prima volta, i giocatori possono riscattare le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_98446_ActivityName = {
    Text = "Bagliore Marino"
  },
  Activity_98446_ActivityTips = {
    Text = "<Title:Regole dell'evento>\nDurante l'evento \"Bagliore Marino\", i Custodi possono utilizzare le squadre preimpostate dal sistema che includono Corposant per affrontare i livelli designati un numero illimitato di volte.\nDurante i livelli dell'evento, non è possibile apportare modifiche ai Risvegliatori nella Formazione squadra.\n<Title:Ricompense dell'evento>\nDopo aver completato la sfida di un livello per la prima volta, puoi riscuotere le ricompense di prova nell'interfaccia dell'evento."
  },
  Activity_99296_ActivityName = {
    Text = "Ci rivedremo"
  },
  Activity_99296_ActivityPlot = {
    Text = "Le ricompense di accesso giornaliero includono la Ruota del destino SSR commemorativa in edizione limitata \"Ci rivedremo\", per un totale di 16 copie ottenibili!"
  },
  Activity_99296_ActivityTips = {
    Text = "<Title:Introduzione>\nQuesta è una poesia dedicata a te, sugli ideali, sulla fede e sul tempo trascorso insieme. Che il cuore sincero non smetta mai di battere e che la Chiave d'argento guidi il nostro cammino.\n\n<Title:Regole dell'evento>\nDurante l'evento, i Custodi possono accedere ogni giorno per ottenere la Ruota del destino SSR commemorativa in edizione limitata \"Ci rivedremo\", fino a 16 copie. \nLe ricompense verranno sbloccate in sequenza in base agli accessi cumulativi dei Custodi, e le ricompense giornaliere si aggiorneranno alle 9:00 (GMT+8)."
  },
  Activity_99296_BannerText = {
    Text = "RdD SSR in edizione limitata gratis"
  }
})
return Text_Activity
