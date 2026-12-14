__reload_all = true
local System = require("System.System")
local readonly = System.readonly
local Text_LoadingTips = readonly({
  LoadingTips_17465_LoadingTips = {
    Text = "Affinität bezeichnet den Grad der geistigen Synchronisation zwischen den Ermittlern, Hütern und ihren Erweckern.\nJe höher die Affinität, desto tiefer das Verständnis und die Beziehung zwischen Ermittler, Hüter und Erwecker, desto fester das Vertrauen"
  },
  LoadingTips_17466_LoadingTips = {
    Text = "Im Bereich können Emotionen, Gedanken, Überlegungen und Anhaftungen beobachtbare Projektionen aufweisen. Diese Projektionen sind normalerweise illusorische Objekte und sind eine Täuschung des Geisterdimensionssinns gegenüber den Individuen der Realität"
  },
  LoadingTips_17467_LoadingTips = {
    Text = "Der Gnosis-Transfer ist ein spezielles Gerät, das in der Aktentasche von Ermittlern und Hütern eingebaut ist und das Bewusstsein in hochdimensionale Karten überträgt, die nur durch verschmelzende Beobachtungsgeräte betrachtet werden können: Befehlskarten"
  },
  LoadingTips_17468_LoadingTips = {
    Text = "Sobald der Auflösungsriss entsteht, kann er nicht verkleinert oder beendet werden. \nGewöhnliche Methoden können keinen Einfluss auf den Auflösungsriss ausüben, aber der Silberschlüssel kann ihn bis zu einem gewissen Grad unterdrücken oder sogar „schließen“"
  },
  LoadingTips_17469_LoadingTips = {
    Text = "Die meisten von der Erosion betroffenen Individuen zeigen auch geistige Störungen wie Paranoia, Zwangsstörungen, Euphorie und Gedächtnisverlust"
  },
  LoadingTips_17470_LoadingTips = {
    Text = "Die Auflösung tritt bei organischen Lebewesen wie Menschen, Tieren, Pflanzen und auch bei anorganischen Dingen wie Mineralien und Metallen auf.\nBislang wurde noch kein Material gefunden, das immun gegen die Auflösungserscheinungen ist"
  },
  LoadingTips_17471_LoadingTips = {
    Text = "Der Großteil der Menschen kann die Auflösungsphänomene nicht mit bloßem Auge beobachten"
  },
  LoadingTips_17472_LoadingTips = {
    Text = "Je nach Abweichung können aufgelöste Körper grob in verschiedene Typen eingeteilt werden. Am häufigsten sind kooperative, intervenierende und komplexe aufgelöste Körper"
  },
  LoadingTips_17473_LoadingTips = {
    Text = "Das Auflösung-Phänomen zeigt sich in der Materie als einzelne oder mehrere kleine Öffnungen in Form von umgekehrten Dreiecken. \nDiese Öffnungen haben eine Größe von etwa 3 mm bis 1 cm und mit dem Fortschreiten der Auflösung werden die Auflösungsnarben allmählich größer"
  },
  LoadingTips_17474_LoadingTips = {
    Text = "Schmelze ist ein besonderes Phänomen der Auflösung und Zersetzung von Materie mit regionalen Merkmalen"
  },
  LoadingTips_17475_LoadingTips = {
    Text = "Wenn das Auflösung-Phänomen einen bestimmten Entwicklungsstand erreicht hat, gibt es eine gewisse Wahrscheinlichkeit, dass aus den Auflösungsnarben Neuwachstum entsteht. \nDiese können zusätzliche Gliedmaßen, Tentakel oder sogar Zahnräder, Metallteile... sein"
  },
  LoadingTips_17476_LoadingTips = {
    Text = "Die Auflösungs-Paste ist wasserabweisend, nicht wasserundurchlässig und schwer löslich in Wasser, mit mittlerer Viskosität und gewisser Dehnbarkeit.\nVor Jahrhunderten versuchten unbedachte Menschen, sie als Material für Industrie und Kunst zu verwenden"
  },
  LoadingTips_17477_LoadingTips = {
    Text = "„Willkommen in der Scheune — hier gibt es die meisten Aktenschränke und die wenigsten Beerdigungen.\"\nDas CMT-Archiv- und Aufzeichnungsbüro wird aufgrund seiner Homophonie auch von den Mitgliedern des Ausschusses spöttisch als „Scheune\" bezeichnet"
  },
  LoadingTips_17478_LoadingTips = {
    Text = "Mitglieder der Bildhauer bezeichnen sich manchmal selbst als „Pygmalion\", ihr Organisationssymbol ist ebenfalls ein Meißel"
  },
  LoadingTips_17479_LoadingTips = {
    Text = "Die Auflösung wird von der Welt nicht erkannt, aber in bestimmten geheimen Gesellschaften glauben die Menschen fest daran, dass die Auflösung kein Unheil, sondern der Segen der Götter ist"
  },
  LoadingTips_17480_LoadingTips = {
    Text = "Ein großer Auflösungsfleck mit einem Durchmesser von über 5 Metern, der immer noch wachsen kann, wird als Auflösungsriss bezeichnet.\nDas Zentrum des Risses wird „Katastrophe\" genannt"
  },
  LoadingTips_17481_LoadingTips = {
    Text = "Notfall-Intelligenz wirkt direkt auf den Geist des Erwachten, entfesselt dessen Potenzial und stellt seinen Zustand sofort wieder her. Der einzige Nachteil sind die hohen Kosten"
  },
  LoadingTips_17482_LoadingTips = {
    Text = "Einsatzmissionen sind unvorhersehbar und höchst unkontrollierbar.\nUm dieser Situation zu begegnen, bietet die Mythag Universität den Außendienstmitarbeitern einige Notfallvorrichtungen an, um ihre Sicherheit so weit wie möglich zu gewährleisten"
  },
  LoadingTips_17483_LoadingTips = {
    Text = "Was Ermittler und Hüter untersuchen, sind meist keine gewöhnlichen Realitätsevents, sondern spezielle Ereignisse, die eng mit der Auflösung und dem aufgelösten Körper sowie der Geisterdimension verbunden sind"
  },
  LoadingTips_17484_LoadingTips = {
    Text = "In Bereichen mit D-Phänomenen ist die Projektion der Geisterdimension klarer, während die geheimen Bereiche leichter zu beobachten sind, aber auch variabler und gefährlicher werden"
  },
  LoadingTips_17485_LoadingTips = {
    Text = "Je nach ihren Eigenschaften werden die Erwachten grob in die vier Domänen Tiefsee, Fleisch, Überdimensional und Chaos unterteilt"
  },
  LoadingTips_17486_LoadingTips = {
    Text = "Nach dem Schlüsselgrab-Ritual müssen Ermittler und Wächter unter Aufsicht eine Außeneinsatz absolvieren, um ihre Fähigkeit zur eigenständigen Durchführung zu gewährleisten"
  },
  LoadingTips_17487_LoadingTips = {
    Text = "Der Mystia-Ausschuss (kurz CMT) ist eine geheime Organisation, die von Regierungen der verschiedenen Länder gemeinsam gegründet wurde, aber unabhängig von der Regierung operiert und aus gewöhnlichen Menschen besteht.\nEr ist der erste Entdecker und erste Reaktions-Partner des D-Phänomens\nund auch die erste Frontlinie der gewöhnlichen Menschen gegen die Auflösung"
  },
  LoadingTips_17488_LoadingTips = {
    Text = "Verschiedene Erweckungskörper im selben Bereich können besser zusammenarbeiten, zwischen verschiedenen Bereichen kann es Abstoßung geben.\nNur im Chaosbereich tritt dies nicht auf"
  },
  LoadingTips_17489_LoadingTips = {
    Text = "Silberkerne existieren in der realen Welt typischerweise in zwei Formen: Silberprimus und Rhombendodekaeder-Silberkern"
  },
  LoadingTips_17490_LoadingTips = {
    Text = "Der Gnostische Index ist ein Maß für die Stabilität der geistigen Fragmente im Silberkern.\nEin höherer Wert bedeutet eine geringere Wahrscheinlichkeit für den Kontrollverlust und damit auch weniger mögliche Opfer nach dem Verlust der Kontrolle"
  },
  LoadingTips_17491_LoadingTips = {
    Text = "Die Entstehung eines silbernen Schlüssels erfordert eine Reihe komplexer Prozesse, am Ende wird eine einzigartige Nummer eingraviert.\nSilberschlüssel dürfen weder gehandelt noch verschenkt werden, bei Verlust wird er von Missaga zurückgeholt"
  },
  LoadingTips_17492_LoadingTips = {
    Text = "Die verbotenen Schriften sind im obersten Regal der Bibliothek eingeschlossen, nur autorisierte Personen können darauf zugreifen"
  },
  LoadingTips_17493_LoadingTips = {
    Text = "Gemäß den Bestimmungen des Mystia-Vertrags wird die Mythag Universität der Mystia-Vertragsausschuss Unterstützung in Bezug auf Silberchiptechnologie bieten, um gemeinsam der Auflösung entgegenzuwirken und die Krise zu bewältigen"
  },
  LoadingTips_17494_LoadingTips = {
    Text = "Jedes Individuum gibt beim Auflösen unterschiedliche Mengen an Silberkern ab.\nJe stärker die geistige Kraft, desto mehr Silberkern wird nach der Erosion freigesetzt, und umgekehrt"
  },
  LoadingTips_17495_LoadingTips = {
    Text = "Repräsentative Objekte in der Silberchiptechnologie sind: Auflösungsbeobachtungsgerät, Mythag Universität Kommunikator, Silberschlüssel usw.\nDer speziellste und wertvollste ist der Silberschlüssel"
  },
  LoadingTips_17496_LoadingTips = {
    Text = "Im Wachaufritual verwenden Ermittler und Hüter den Silberschlüssel, um die Verbindung zwischen dem Silberkern und der Geisterdimension zu verstärken.\nDurch diese Verbindung können die Ermittler und Hüter die in der Geisterdimension umherirrenden Seelenfragmente einfangen und im Silberkern fixieren"
  },
  LoadingTips_17497_LoadingTips = {
    Text = "Der Wachkörper wurde gewaltsam mit einem Silberschlüssel geistige Fragmente aus der Geisterdimension ergriffen und fixiert, während die geistigen Fragmente von der Geisterdimension beeinflusst wurden. Daher befinden sich alle wachgeweckten Körper natürlicherweise in einem Zustand der Wahnsinns, bis Ermittler oder Hüter mit ihnen eine Verbindung herstellen"
  },
  LoadingTips_17498_LoadingTips = {
    Text = "Die Mythag Universität, gegründet am 16. Oktober im Jahr 187 nach der großen Flut, ist eine Hochschule, die sich der Forschung über Auflösung und dem Kampf dagegen widmet"
  },
  LoadingTips_17499_LoadingTips = {
    Text = "Die Vorläuferin der Mythag Universität, die Mythag Hochschule, wurde am 16. Oktober im Jahr 90 nach der großen Flut von Ward Phillips und zwei anderen Gründern gegründet"
  },
  LoadingTips_17500_LoadingTips = {
    Text = "Ermittler und Hüter mit einem Silberschlüssel können reibungslos durch den Schulhofnebel passieren und gemeinsam mit dem verbundenen Erwecker in den Campus eintreten"
  },
  LoadingTips_17501_LoadingTips = {
    Text = "Vor 315 Jahren fegte eine große Katastrophe über die Welt.\nDie Menschen nahmen das Jahr der Katastrophe als das erste Jahr einer neuen Ära – die Flutzeit"
  },
  LoadingTips_17502_LoadingTips = {
    Text = "„Möge der Silberschlüssel den Weg weisen.\"\nDies ist der gebräuchliche Segensspruch der Mitglieder der Mythag Universität, der den unerschütterlichen Glauben der Mythager widerspiegelt"
  },
  LoadingTips_17503_LoadingTips = {
    Text = "„Schwöre, dass das Schwert die Dunkelheit durchbohrt.\"\nEin gängiger Segensspruch der Mitglieder des Mystia-Vertragsausschusses, der die feste Entschlossenheit verkörpert, gegen die Auflösung zu kämpfen"
  },
  LoadingTips_17504_LoadingTips = {
    Text = "Diese besonderen Talente, die mehr Fähigkeiten als normale Ermittler haben und mehr Erwachte verbinden können, werden als Hüter bezeichnet.\nBisher gibt es nur wenige, die als Hüter durch die Welt gehen"
  },
  LoadingTips_17505_LoadingTips = {
    Text = "Normalerweise kann ein Ermittler nur einen Erwachten gleichzeitig verlinken. Es gibt jedoch Ausnahmen"
  },
  LoadingTips_17506_LoadingTips = {
    Text = "Wenn keine Außendienstaufträge sind, ruhen die Ermittler und Hüter zusammen mit ihrem erwachten Partner an der Mythag Universität aus.\nSie müssen zur Schule gehen, Prüfungen ablegen und lange Hausarbeiten erledigen"
  },
  LoadingTips_17507_LoadingTips = {
    Text = "Alle Erwachten müssen den Bestimmungen des Mystia-Abkommens entsprechen und sich nach dem Erwachen registrieren"
  },
  LoadingTips_17508_LoadingTips = {
    Text = "Streng genommen ist der Erwecker auch eine Art von Silberchiptechnologie"
  },
  LoadingTips_36756_LoadingTips = {
    Text = "Je nach Art der Spalte kann eine Spalte einen oder mehrere Kerne haben, die als „Verderben\" bekannt sind."
  },
  LoadingTips_36757_LoadingTips = {
    Text = "Missaga hat auf der Grundlage der Theorie „Geistige Struktur und Potenzial von Ermittlern\" eine Reihe von Auswahlverfahren entwickelt und perfektioniert, um potenzielle Ermittler zu entdecken, ohne die Öffentlichkeit zu alarmieren"
  },
  LoadingTips_36758_LoadingTips = {
    Text = "Jeder hat einen anderen Geist, und jeder Hüter des Geheimnisses hat unterschiedliche Fähigkeiten.\nBekannte Fähigkeiten sind: Gedächtnisteilung, Gefühlsteilung, Emotionserkennung usw"
  },
  LoadingTips_36759_LoadingTips = {
    Text = "Vor 315 Jahren fegte eine große Flut über die Welt. Die Ordnung brach zusammen, Städte stürzten ein, und Berge aus dem Meeresboden erhoben sich und bildeten neues Land"
  },
  LoadingTips_36760_LoadingTips = {
    Text = "Leireio, die allgemeine Währung des Königreichs Leo. Am Markt zirkulieren auch Nebenwährungen, die hauptsächlich aus Mähne und pensh bestehen. 1 Leireio entspricht 10 Mähne, 1 Mähne entspricht 10 pensh"
  },
  LoadingTips_36761_LoadingTips = {
    Text = "Mit Hilfe von Instrumenten und Silber vorübergehend isoliert, ein besonderer Raum, der weder von anderen Geistern noch von einer realen Dimension beeinflusst wird, wird als künstliches Gebiet (Artificial Domain) bezeichnet"
  },
  LoadingTips_36762_LoadingTips = {
    Text = "Über den Aufzug gelangt man in den unterirdischen Raum von Mythag.\nNeben dem größten Riss L-01 „schwarze Pfütze“ in Londinium gibt es hier verschiedene eingeschränkte Bereiche, die eine bestimmte Sicherheitsstufe benötigen, um Eintritt zu erhalten"
  },
  LoadingTips_36763_LoadingTips = {
    Text = "Wegen der Verbindung zwischen dem Silberschlüssel und der Geisterdimension kann der Silberschlüssel spezielle Reaktionen hervorrufen, wenn er sich in der Nähe von Individuen mit geistigen Anomalien befindet"
  },
  LoadingTips_36764_LoadingTips = {
    Text = "Bündnis ist die geheimnisvolle Rune, die mit speziellen Methoden auf Materialien mit Silberkern aufgezeichnet wird.\nVerschiedene Bündnisse bieten unterschiedliche Unterstützung, während Bündnisse derselben Reihe mehr Unterstützung bringen können"
  },
  LoadingTips_36765_LoadingTips = {
    Text = "Die Auflösungs-Paste ist eine schwarze, zähe Flüssigkeit, die aus der D-Marke überfließt.\nWie die Auflösungserscheinungen selbst kann es von gewöhnlichen Menschen nicht ohne spezielle Geräte direkt beobachtet werden"
  },
  LoadingTips_36766_LoadingTips = {
    Text = "Ein schwarzes Pulver, das einige Aufgelöste nach dem Tod bilden, wird als d-Staub bezeichnet"
  },
  LoadingTips_36767_LoadingTips = {
    Text = "Das Königreich Leo liegt an der Ostseite des Atlantischen Ozeans, grenzt an die Konstante Föderation und die immergrüne Union.\nDas Königreich ist nicht groß, aber stark und war eines der ersten Länder, das nach der Flut wieder aufgebaut wurde"
  },
  LoadingTips_36768_LoadingTips = {
    Text = "Die Aglo-Republik liegt an der Westküste des Atlantischen Ozeans, umgeben von Wasser, mit weitläufigem Hinterland.\nDie Aglo-Republik hat eine hochentwickelte Industrie und Finanzwirtschaft; ihre Finanzmetropole Fletcher ist ein blühender Ort, den viele anstreben"
  },
  LoadingTips_36769_LoadingTips = {
    Text = "Im Bereich können Emotionen, Gedanken, Überlegungen und Anhaftungen beobachtbare Projektionen haben.\n Diese Projektionen sind normalerweise nicht berührbar oder zerfallen sofort, es ist eine Täuschung des Geisterdimensionssinns gegenüber den Individuen der Realität"
  },
  LoadingTips_36770_LoadingTips = {
    Text = "Die Konstante Föderation liegt auf dem Ost-Laurasian Kontinent und ist eine Föderation, die aus mehreren kleinen Ländern besteht. In der Föderation ist Kunst das gemeinsame Streben aller"
  },
  LoadingTips_36771_LoadingTips = {
    Text = "Einige spezielle Projektionen können vom Gnosis-Transfergerät erfasst und auf der Befehlskarte angebracht werden, um den Erweckern Vorteile zu verschaffen. Diese Projektionen werden als Orison bezeichnet"
  },
  LoadingTips_36772_LoadingTips = {
    Text = "Anhand der Größe des d-Risses können diese in sechs Kategorien eingeteilt werden: C, B, A, S, SS, SSS"
  },
  LoadingTips_36773_LoadingTips = {
    Text = "Die Bildhauervereinigung, eine extremistische Gruppe, die sich der bösen Menschenversuche verschrieben hat. Gegründet von dem Verräter Robert Rosenthal aus Missaga"
  },
  LoadingTips_36774_LoadingTips = {
    Text = "Seefahrer, eine alte Religionsorganisation unter Miryam.\nSie arbeiten hart daran, ihren einzigen Gottkönig wiederzubeleben"
  },
  LoadingTips_36775_LoadingTips = {
    Text = "In verschiedenen Bereichen der Geheimnisse kann man unterschiedliche Dinge sammeln, selbst scheinbar gleiche Dinge können sehr unterschiedliche Eigenschaften haben"
  },
  LoadingTips_36776_LoadingTips = {
    Text = "Der Bereich (Domain) ist eine spezielle Dimension zwischen der Geisterdimension und der realen Dimension, der der menschliche Körper am nächsten kommen kann, um in die Geisterdimension einzutreten"
  },
  LoadingTips_36777_LoadingTips = {
    Text = "Die Mythag Universität ist absolut neutral und alle Angelegenheiten werden gemeinsam vom Rektor und den Verwaltungsleitern beraten und entschieden, ohne von irgendeiner Organisation eingeschränkt zu werden"
  },
  LoadingTips_36778_LoadingTips = {
    Text = "Die Existenz des Auflösungsrisses benötigt keine physischen Objekte, auch der Himmel, die Ozeane und andere Orte können Schauplätze des Auflösungsrisses sein"
  },
  LoadingTips_36779_LoadingTips = {
    Text = "Die Tempellicht-Kirche, eine geheime und böse religiöse Organisation. Sie scheint enge Verbindungen zu den Bildhauern und den Seefahrern zu haben"
  },
  LoadingTips_36780_LoadingTips = {
    Text = "Der Mystia-Vertragsausschuss ist eine sehr große Organisation.\nNeben dem Königreich Leo hat er auch Zweigstellen in der Aglo-Republik, der Konstanten Föderation und dem Lemuwashi-Reich"
  }
})
return Text_LoadingTips
