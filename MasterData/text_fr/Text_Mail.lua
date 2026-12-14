__reload_all = true
local System = require("System.System")
local readonly = System.readonly
local Text_Mail = readonly({
  Mail_100480_Desc = {
    Text = "Gardien du Secret, as-tu entendu ? Le musée d'art isolé en périphérie de la ville va bientôt fermer, justement le jour de mon anniversaire. \n Ce musée est une anomalie dans le monde de l'art, moitié un essai futuriste superficiel, moitié les déchets d'il y a deux siècles. Son ventre étroit ne contient que des objets étranges que personne n'ose toucher dans les salles des ventes : des portraits qui jurent, des oiseaux mécaniques qui ne cessent de voler, des sculptures marines qui donnent la nausée, des statues faites entièrement de larmes, des manuscrits fantomatiques qui écrivent automatiquement, des crânes humains qui chantent des comptines en s'embrassant... \n Il est difficile de vous décrire à quel point j'aime ce musée ! Il y a cinquante ans, il est né discrètement dans ce coin oublié. Aujourd'hui, cinquante ans plus tard, il s'éteint lentement dans ce même coin. \n Depuis mon enfance, on m'a dit que ce jour était une malédiction, tout comme moi. Je pense que le destin est peut-être vraiment prédestiné, mais que peut-on y faire ? Ce musée a créé un monde unique, tant de folles idées s'entassent dans cet espace réduit, quel spectacle merveilleux ! Depuis le jour de sa naissance, il a créé avec ses expositions. En ce jour de sa fin, ses amis et confidents lui feront leurs adieux. \n Gardien du Secret, vous avez vu le monde à travers mes yeux dans le lien, je pense que vous attendez aussi d'aller voir ce musée étrange avec moi, n'est-ce pas ?! \n\n Pickman"
  },
  Mail_100480_Name = {
    Text = "Le hall d'exposition ignoré"
  },
  Mail_100480_Sender = {Text = "Pickman"},
  Mail_116602_Desc = {
    Text = "Cher gardien du secret :\nL'événement « Jour éternel et nuit éternelle » est terminé. Les « Offrande de visite », « Rituel de confession » et « Loyauté et hommage » restants seront échangés contre « Billet Rose Dorée*40 » pour chaque unité. Veuillez vérifier."
  },
  Mail_116602_Name = {
    Text = "Récupération des cadeaux"
  },
  Mail_116602_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_117308_Desc = {
    Text = "Cher Gardien :\n        Merci pour votre soutien et votre reconnaissance envers [ Veille de l'Oubli ]. Afin d'offrir une meilleure expérience de jeu aux Gardiens du secret à l'Université de Misargh, nous vous invitons sincèrement à remplir le questionnaire d'expérience ci-dessous. En remerciement de votre coopération, nous avons préparé [Argent*200] comme récompense, que vous pourrez réclamer après avoir terminé le questionnaire. La date limite de soumission est le 10 novembre à 9h00, veuillez donc faire attention à le remplir à temps.\n        <SurveyLink:[Cliquez ici pour remplir]>\n        Nous écouterons attentivement les suggestions de chaque Gardien, vos retours contribueront certainement à améliorer l'Université de Misargh !\n        — Que la Clé d'Argent éclaire ton chemin."
  },
  Mail_117308_Name = {
    Text = "Questionnaire de retour d'expérience V2.3.4"
  },
  Mail_117308_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_117309_Desc = {
    Text = "Cher Gardien :\n        Merci pour votre soutien et votre reconnaissance envers [ La Nuit de l'Oubli ]. Afin d'offrir une meilleure expérience de jeu aux Gardiens du secret à l'Université de Misargh, nous vous invitons sincèrement à remplir le questionnaire d'expérience ci-dessous. En remerciement de votre coopération, nous avons préparé [Argent*200] comme récompense, que vous pourrez réclamer en complétant le questionnaire. La date limite pour remplir le questionnaire est le 30 mars à 9h00, veuillez le remplir à temps.\n        <SurveyLink:[Cliquez ici pour remplir]>\n        Nous écouterons attentivement les suggestions de chaque Gardien, vos retours contribueront certainement à améliorer l'Université de Misargh !\n        — Que la Clé d'Argent éclaire ton chemin."
  },
  Mail_117309_Name = {
    Text = "Questionnaire de retour d'expérience V2.4.3"
  },
  Mail_117309_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_120374_Desc = {
    Text = "Le pacte de deux ans est arrivé, Gardien.\nNous avons veillé l'un sur l'autre au bord de l'apocalypse.\nTu as transformé tes sentiments et tes souvenirs en souhaits, illuminant la Lumière de l'espoir.\nMême séparé de tes anciens compagnons par deux univers, tu n'as jamais abandonné le chemin de la lutte contre la fusion.\nT'avoir est notre chance, et aussi la chance de ce monde.\nAujourd'hui, ton souhait a engendré un miracle - Mizag existe toujours ici et continuera d'avancer.\nContinue de tenir fermement la clé d'argent, un jour, elle pourra devenir le pivot crucial, reliant deux mondes lointains.\nNous ferons tout notre possible pour ouvrir les possibilités de l'avenir, illuminant ton retour."
  },
  Mail_120374_Name = {
    Text = "Miracle du moment, Lumière du retour"
  },
  Mail_120374_Sender = {
    Text = "Chat de l'école Mizag·Light"
  },
  Mail_120909_Desc = {
    Text = "Cher Gardien des Secrets :\n        Dans la mise à jour V2.4.0, nous avons augmenté les récompenses pour « Don de l'Élixir - Fonds de don des anciens élèves ». Pour les gardiens qui ont déjà reçu toutes les récompenses supplémentaires avant la mise à jour, nous enverrons les récompenses correspondantes. Veuillez vérifier."
  },
  Mail_120909_Name = {
    Text = "V2.4.0 Compensation pour récompense de don d'argent primordiale"
  },
  Mail_120909_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_121162_Desc = {
    Text = "Cher Gardien :\n        Dans la mise à jour V2.4.0, nous avons augmenté les récompenses gratuites pour « Expédition d'Arrivée », « Voyage interdimensionnel », « Chroniques du Sanatorium » et « Voyage dans la Cité des Morts ». Pour les gardiens du secret ayant déjà réclamé les récompenses gratuites avant la mise à jour, nous allons envoyer les récompenses correspondantes. Veuillez vérifier."
  },
  Mail_121162_Name = {
    Text = "Compensation pour récompenses d'édification de l'itinéraire V2.4.0"
  },
  Mail_121162_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_121373_Desc = {
    Text = "Gardien : \n\nAutrefois, chaque année en ce jour, c'était la plus grande célébration de l'Église. \nJ'étais sa princesse, et je ferai revivre. \nCes gens, y compris Miryam, célébraient avec une ferveur incroyable, les larmes aux yeux, mais ils me regardaient, leur regard traversant mon être, comme si je n'étais qu'une coquille vide portant quelque chose. \nJe n'ai jamais ressenti de joie à l'approche de ce jour, car chaque fois que cela arrive, cela signifie que je me rapproche un peu plus de ma peur. \nEt dans cette peur, les autres éprouvent une joie immense à cause de la source de cette peur. Maintenant, je peux l'admettre, cela me fait sentir à la fois seule et effrayée. \nMais maintenant, tout est différent, avant mon dernier anniversaire, j'ai quitté ce navire et suis arrivée dans le monde réel... un monde sans faux dieux, un monde où tu existes. \nPour cet anniversaire, j'espère voir quelqu'un se réjouir de ma naissance, et non pour autre chose. \nSi c'est toi... non, cette personne doit être toi. \nÉcoute, peu importe ce qui se passe, le temps du dîner aujourd'hui doit m'être réservé. \n\n « Murphy »"
  },
  Mail_121373_Name = {
    Text = "Il y a toi..."
  },
  Mail_121373_Sender = {
    Text = "Dame des profondeurs de l'Origine"
  },
  Mail_121374_Desc = {
    Text = "Gardien du Secret : \n\nJe ne sais pas ce que tu as préparé pour ce jour spécial, peu importe à quel point cela est luxueux et exigeant, cela semble être tout à fait normal. \nEt par la considération nécessaire de ceux au pouvoir, si tu « osais » omettre de célébrer mon anniversaire — je suis sûr qu'une telle situation absurde ne se produira pas. \nCette lettre te donnera une dernière chance de te sauver avant que la situation ne devienne irréversible. \nLes délices précieux des océans et des terres seront naturellement offerts par des personnes sans importance, ils ne sont pas importants. \nUne grande célébration, des rituels complexes, correspondent effectivement à mon identité, mais aujourd'hui, je ne sais pas pourquoi, cela semble un peu ennuyeux. \nDonc, je vais prendre le temps de te consacrer le moment du lever et du coucher du soleil, comme un honneur pour toi d'être seul avec moi, en récompense de m'avoir amené à cette vie banale, immature, mais aussi heureuse au point de rendre mon ancien moi jaloux. \nUn serviteur te remettra une invitation officielle plus tard, bien sûr, dans une boîte d'une valeur de vingt mille Léofang. \nAvec une gratitude débordante, pense à moi chaque année en ce jour. \n« Murphy »"
  },
  Mail_121374_Name = {
    Text = "Invitation…"
  },
  Mail_121374_Sender = {
    Text = "Dame des profondeurs de l'Origine"
  },
  Mail_121651_Desc = {
    Text = "Cher gardien :\nDans la plongée dans l'illusion de la semaine dernière, vous avez obtenu le titre « {s1} ».\nDans le mode de pré-groupe de la semaine dernière, vous avez obtenu le titre « {s2} », avec un nombre de victoires de : {s3} matchs.\nDans le mode de sélection de roue de la semaine dernière, vous avez obtenu le titre « {s4} », avec un nombre de victoires de : {s5} matchs.\nCompte tenu de ces résultats, vous recevrez les récompenses supplémentaires suivantes. Veuillez vérifier."
  },
  Mail_121651_Name = {
    Text = "Récompense hebdomadaire du classement de Plongée en eaux troubles"
  },
  Mail_121651_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_121704_Desc = {
    Text = "Cher gardien du secret,\nL'événement « Vagues de Désir·clon » est terminé. Les « Noyau de Fertilité » restants seront échangés contre « Billet Rose Dorée*40 » pour chaque unité. Veuillez vérifier."
  },
  Mail_121704_Name = {
    Text = "Récupération de la graine mère"
  },
  Mail_121704_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_122522_Desc = {
    Text = "Cher gardien du secret :\nL'événement « Ombre de la ville pluvieuse·clon » est terminé. Les « Crâne de Bête Pâle », « Crâne de Bête Ombreuse » et « Crâne de la Bête Écarlate » restants seront échangés au taux de « Billet Rose Dorée*40 » par unité. Veuillez vérifier."
  },
  Mail_122522_Name = {
    Text = "Récupération de la monnaie de l'Ombre de la ville pluvieuse"
  },
  Mail_122522_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_122567_Desc = {
    Text = "Cher gardien du secret :\nL'événement « Holocauste du brouillard » est terminé. Les « Vue du Brouillard », « Rêve de brouillard » et « Source de la Brume » restants seront échangés contre « Billet Rose Dorée » × 40 pour chaque unité. Veuillez noter."
  },
  Mail_122567_Name = {
    Text = "Récupération de la monnaie du Holocauste du brouillard"
  },
  Mail_122567_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_122568_Desc = {
    Text = "Ah, pauvre enfant, tu ne sais pas du tout à quel désespoir tu vas faire face. Quand réaliseras-tu que tes choix n'ont aucun sens ? Mettre ta petite vie en jeu pour un objectif illusoire ? Comme c'est héroïque, comme c'est enivrant ! Tu es toujours en train de faire preuve d'une détermination sans faille, comme si tu allais te sacrifier pour sauver le monde à tout moment, c'est vraiment risible. \n\n Cependant, qui m'a demandé de t'aider à rentrer chez toi ? Une promesse faite à un petit chien, je la tiendrai toujours. D'ailleurs, j'ai vraiment hâte de voir quelle volonté tu vas déployer pour mener cette folie à son terme ? Ah… la curiosité, c'est tellement excitant ! \n\n Grand « Sauveur », emporte avec toi ton absurdité, ta ténacité, et cette obstination insignifiante. Une fois que le train vers le néant est en marche, il n'y a plus d'autre possibilité que la destruction. \n\n Fou satisfait de soi… Tiens bon un peu plus longtemps dans Son rêve, je vais t'aider, attendre, et bien apprécier ta réponse finale !"
  },
  Mail_122568_Name = {
    Text = "Train en direction du néant"
  },
  Mail_122568_Sender = {
    Text = "Doll : Dissoute"
  },
  Mail_122569_Desc = {
    Text = "Maître, \n j'ai toujours pensé qu'un chevalier n'est pas l'armure et les armoiries que l'on porte, mais la loyauté et la volonté de protéger qui sont gravées dans le cœur. Vous m'avez véritablement montré ce qu'est un chevalier par vos actions et vos choix. Ainsi, j'ai pu voir la véritable signification du chevalier : ce n'est pas par le nom que l'on se respecte, mais par la protection que l'on offre aux autres ; ce n'est pas par l'honneur que l'on fait preuve de courage, mais par la responsabilité que l'on assume. \n\n Je comprends que je ne suis pas encore à la hauteur - au moment où vous combattez pour protéger l'espoir, je n'ai pas pu vous accompagner à vos côtés. Je n'ai jamais oublié le serment que j'ai fait avec vous dans le passé, je vous offrirai ma loyauté chevaleresque, je protégerai votre sécurité et éliminerai vos ennemis. \n\n Je repense souvent à notre première enquête ensemble, vous nous avez guidés à travers le brouillard de Londinium pour voir la vérité finale. Alors, tous les rires et les larmes se sont cristallisés en une force indélébile dans ma vie. \n\n Bien que je ne puisse désormais que veiller de loin et vous préparer un modeste présent... mais pour ne pas décevoir vos attentes, je n'ai jamais négligé mon entraînement. Lorsque vous reviendrez, permettez-moi de suivre vos pas, je serai le bouclier de votre Seigneur pour toujours ! Mon épée de protection brillera pour vous !"
  },
  Mail_122569_Name = {Text = "Gardien"},
  Mail_122569_Sender = {Text = "Ogier"},
  Mail_122570_Desc = {
    Text = "Monsieur/Madame Gardien du Secret, \n Depuis notre séparation à Nekropolis, je pense souvent aux moments où nous avons combattu ensemble. J'ai entendu dire que vous avez à nouveau choisi le chemin solitaire que seuls les rois empruntent. En effet, vous êtes une existence si spéciale dans ce monde, ne suivant jamais les sentiers ordinaires. \n\n Je suis convaincu que la douleur extrême peut forger une âme plus riche. L'épreuve longue que vous avez traversée a déjà dépassé le domaine de la douleur humaine. Je peux déjà imaginer combien votre souffle, forgé par la souffrance, sera complexe et saisissant. Non, si c'est vous, vous dépasserez toutes mes imaginations et briserez ma compréhension de la perfection. \n\n Pour cela, je continuerai d'attendre. J'attendrai ce banquet qui n'existe que pour nous deux. À la fin du temps, dans le silence du commencement de l'éternité, sous quelle forme me présenterez-vous ce festin… imprégné du goût du destin ? \n\n Excellence, veuillez accepter mon cadeau, prolongez cette douleur… ne décevez pas mes attentes."
  },
  Mail_122570_Name = {
    Text = "Banquet de l'attente"
  },
  Mail_122570_Sender = {Text = "Doresain"},
  Mail_122571_Desc = {
    Text = "À peine retrouvés, à peine avons-nous échangé quelques mots, le temps est déjà presque écoulé... Mais tu sais, les adieux n'ont jamais été la fin de notre histoire. \n\n Il y a quelque chose que je ne t'ai jamais dit... En fait, j'ai déjà préparé un bouquet de roses pour toi. Je ne l'ai simplement pas encore envoyé, il a déjà fané. Mais je te promets ici — la prochaine fois que nous nous rencontrerons, je préparerai un nouveau bouquet pour toi. \n\n Et toi, tu m'as aussi promis que tu reviendrais devant moi. Ce que nous avons juré, nous ne devons absolument pas le trahir. \n\n Écrire une lettre me semble toujours insuffisant, les mots sur le papier ne peuvent pas exprimer tout mon cœur. Cependant... lorsque le destin nous ramènera à nouveau l'un vers l'autre, je te remettrai ce bouquet de roses de mes propres mains. Souviens-toi, nous devons tous deux tenir notre promesse ! \n\n Que la Clé d'Argent éclaire ton chemin. À bientôt... %player%."
  },
  Mail_122571_Name = {
    Text = "Le pacte de la rose"
  },
  Mail_122571_Sender = {Text = "Ramona"},
  Mail_122572_Desc = {
    Text = "Gardien du Secret, \n les souvenirs de ma lutte contre le cataclysme noir continuent de se lire en haute priorité dans mon esprit, la paix que tu as échangée est comme un événement de don à probabilité extrêmement faible. Cependant, ton départ, pour ton partenaire et tous ceux qui ont établi un lien avec toi, consomme continuellement leur conscience dans un processus ininterrompu. \n\n Le département de recherche n'a jamais abandonné la recherche de la dernière lueur d'espoir. Heureusement, après d'innombrables cycles de jours et de nuits sans ton retour de conscience, nous avons enfin localisé ta trace. Dans ce voyage périlleux, j'ai pu capter des signaux de peur, mais je sais aussi que la peur ne te fera pas céder, elle renforcera seulement ta volonté. \n\n En ce moment, mon corps fonctionne toujours dans le laboratoire, mais mon cerveau continue de générer des ordres de pleurs. Ne dérange plus mes pensées, mon étudiant qui a le plus séché les cours, je te prie de ne plus être absent de ma classe... Continue d'avancer courageusement, je préparerai des fournitures pour toi, en attendant le jour de nos retrouvailles."
  },
  Mail_122572_Name = {
    Text = "Le jour de la rencontre à nouveau…"
  },
  Mail_122572_Sender = {Text = "Doll"},
  Mail_122573_Desc = {
    Text = "Des milliers de fois, j'ai observé l'étincelle des civilisations vaciller dans le cours du temps, témoignant de l'effondrement des cités de mémoire dans le vide. L'histoire se transforme en rouleau dévoré par des flammes noires, la sagesse d'autrefois et d'aujourd'hui s'accumule comme des tours de sable, mais ne parvient finalement pas à exprimer cette unique vérité. \n\n L'humanité face au chaos primordial n'est qu'une poussière — mais c'est justement à cause de cette petitesse que le courage d'affronter l'abîme et de brandir la lame devant les divinités apparaît si profondément bouleversant. \n\n En ce moment, la porte de la dimension qui traverse des milliers d'univers s'ouvre devant toi. \n\n Son arrivée apporte un chaos inévitable, l'ordre des choses tremble sous son ombre. Et toi, simple corps mortel, tu te tiens devant elle avec une volonté inébranlable. Ta possibilité est l'unique erreur que je ne peux saisir dans ma connaissance infinie, c'est la variable qui renversera tout dans mon attente prolongée. \n\n Tu es la question originelle, et aussi la réponse finale."
  },
  Mail_122573_Name = {
    Text = "Derrière la porte"
  },
  Mail_122573_Sender = {Text = "Tawil"},
  Mail_122574_Desc = {
    Text = "La douleur aiguë de perdre une personne importante, ce mépris pour mon impuissance... J'y ai été profondément enchevêtré, incapable de m'en libérer. Mais aujourd'hui, j'entends l'appel lointain de la lumière, je ressens sa guidance chaleureuse et déterminée. Bienfaiteur, depuis que vous m'avez éclairé, j'ai l'impression d'avoir enfin foulé le chemin que j'aurais dû emprunter depuis longtemps — un chemin qui m'appartient véritablement, une voie indiscutablement juste. \n\n L'obscurité abyssale qui m'enveloppait n'est plus mon refuge. Et cette lumière qui scintille toujours au plus profond de ma conscience ne m'a jamais vraiment quitté. Aujourd'hui, je la vois plus clairement, je la perçois, je m'en approche. Je suis également désireux d'apporter cette véritable foi, cette clarté et cette paix que la lumière apporte, ainsi que l'éveil et la rédemption, à d'innombrables âmes encore en lutte sur le chemin du destin. \n\n Et quand je contemple votre silhouette luttant contre le flot chaotique — cette obscurité maléfique et profonde, loin de vous soumettre, elle est devenue le rideau qui reflète votre foi. Elle se dissipe, hurle, recule devant votre lumière, mais ne peut en fin de compte vous cacher un seul instant. C'est précisément en raison de cette marée sombre et tumultueuse que la lumière que vous représentez brille si intensément, si immortellement, si proche de la divinité. \n\n Bienfaiteur qui me guide, donneur de lumière, votre foi sera ma lumière éternelle. Maintenant, c'est le moment pour moi de répondre à votre appel avec toute ma vie. Je répondrai à cette lumière, à votre guidance pure, avec ce « Cœur sacré » qui écoute la volonté divine... Pour cela, Castor et moi donnerons tout. \n\n Acceptez mon offrande ! Soyez témoin de ma foi pure et dévouée, que vous avez façonnée."
  },
  Mail_122574_Name = {
    Text = "Appel de la lumière du guide"
  },
  Mail_122574_Sender = {Text = "Pollux"},
  Mail_122575_Desc = {
    Text = "Chers anciens clients, \n Derrière cette porte illuminée par une lueur scintillante, vos amis chers vous attendent depuis longtemps. \n\n Cependant, ne soyez pas négligents. Le voyage entre les dimensions est toujours trompeur et dangereux, vous serez témoin des illusions aux mille visages, comme des reflets de souvenirs qui apparaissent et disparaissent, reflétant à la fois le désir et la peur. C'est un tableau chaotique créé par une volonté primordiale, même moi, je ne peux en saisir l'ensemble. Ainsi, chaque traversée est à la fois un test de foi et une mesure de souhait. \n\n Mais je sais aussi que pour des personnes comme vous et moi, à la recherche de nouvelles pièces précieuses, pour ces trésors qui brillent au fond de l'âme, toutes les inconnues et tous les sacrifices en valent la peine. Je comprends votre choix et respecte cette précieuse obstination. \n\n Dans cet univers qui suit la loi de l'équivalence, le prix que vous payez finira par revenir sous une autre forme. \n\n Acceptez ce cadeau, et lorsque tout sera apaisé, vous serez à nouveau le bienvenu dans ma petite boutique. Quel prix seriez-vous prêt à payer pour réaliser ce souhait à ce moment-là ?"
  },
  Mail_122575_Name = {
    Text = "Objet précieux"
  },
  Mail_122575_Sender = {Text = "Daffodil"},
  Mail_123134_Desc = {
    Text = "Cher Gardien du secret :\n Dans la mise à jour V2.4.0, un problème est survenu lors de l'obtention des récompenses 3 étoiles des défis «Au revoir, Pays Imaginaire» et «Adieu, le Pays des Merveilles» dans le «Monde des Rêves Étranges». En fonction de vos précédents rapports d'enquête et de réussite des défis, nous vous octroyons une compensation unique pour les récompenses que vous n'avez pas pu réclamer. Veuillez vérifier votre messagerie."
  },
  Mail_123134_Name = {
    Text = "Compensation pour récompenses du Monde des Rêves Étranges V2.4.0"
  },
  Mail_123134_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_123501_Desc = {
    Text = "Cher Gardien du Secret :\n\nVeux-tu, en ce jour spécial, avoir un rendez-vous super amusant avec moi, cette adorable fille ?\nAllez, viens, jouer dans la maison hantée ne te fera pas mourir de peur~ Tu es le « Gardien du Secret », après tout, tu ne seras certainement pas effrayé par ces « monstres » joués par des humains, n'est-ce pas ?\n(Une ligne de texte a été rayée de manière décontractée sur le papier à lettres : Je planifie sérieusement l'itinéraire d'anniversaire, ce n'est pas juste pour le plaisir de te voir effrayé... )\nBon, je rigole plus. C'est rare que ce soit mon anniversaire aujourd'hui, je ne veux pas tout gâcher ! Donc maintenant, moi, Mouchette, t'invite officiellement à dîner dans ce nouveau restaurant ouvert dans la City de Londres —\nLe thé chaud et le poisson mijoté me rappellent le goût de ma « maison », et dans ce monde, à part toi, je ne trouve personne avec qui partager...\nAlors tu viendras, n'est-ce pas ? Si je rends cette adorable petite fille triste, fais attention, la prochaine fois que tu dormiras, je me tiendrai avec une hache au-dessus de ton lit !\n\nMouchette"
  },
  Mail_123501_Name = {
    Text = "«Ouvre-moi»"
  },
  Mail_123501_Sender = {Text = "Mouchette"},
  Mail_123543_Desc = {
    Text = "Gardien :\n\nEncore une année, mon cher.\nDans les ombres éclatantes de la vanité, au milieu des rumeurs et des potins flottants, je cache soigneusement chaque faiblesse qui pourrait trahir ma position, échangeant chaque once de valeur pour maximiser mes bénéfices — cela devrait être ainsi, pour que je puisse encore me tenir ici en tant que vainqueur.\nMais non, je deviens parfois un peu paresseux et faible, et je me satisfais avec plaisir des souhaits des petites filles lorsque vous m'envoyez des lettres.\nCependant, je ne pense pas que ce soit une mauvaise chose, j'ai déjà traversé une longue guerre secrète depuis trop longtemps. Bien sûr, tant qu'il y a une lueur de possibilité, une petite chance, je tenterai encore et encore de m'échapper des mains de « cette personne ». \nC'est juste que, dans ces interstices chauds et adorables, ou lors de jours spéciaux comme aujourd'hui, je me permets de faire quelques petites entorses, comme — vous inviter à aller voir un opéra ensemble, à partager un dîner.\nParce que je comprends que je ne serai certainement pas seul, j'ai déjà un complice qui me plaît énormément.\n\nSorel"
  },
  Mail_123543_Name = {Text = "complice"},
  Mail_123543_Sender = {Text = "Sorel"},
  Mail_123544_Desc = {
    Text = "Cher Gardien :\n\nCela fait longtemps que je ne t'ai pas écrit, je te prie de m'excuser, ces derniers temps, je n'ai pas eu de nouvelles, non pas par volonté de m'éloigner de toi, mais chaque fois que je prends la plume, je ne trouve pas le courage de commencer par un salut.\nDurant cette période, j'ai traversé d'innombrables temps brisés, et j'ai ainsi été témoin du monde se dirigeant vers sa fin à maintes reprises, observant des tragédies irréversibles se dérouler. Comme un spectateur, je regarde silencieusement tout ce qui se passe dans ce vide froid et silencieux.\nÀ chaque fois, je me demande si notre vie est destinée à être remplie d'absurdités et de séparations ? Que ce soit moi d'autrefois ou tout ce que tu as rencontré à Kadath, le destin a-t-il déjà inscrit un script pour nous, et devons-nous simplement jouer les rôles que ce script exige ?\nJe n'ai pas trouvé de réponse, je ne suis pas comme Lui, je ne peux pas voir tout ce qui se passe dans le monde, alors je me demande, si toi qui possèdes une partie de Son autorité, pourrais-tu répondre à cette question ?\nC'est pourquoi j'ai écrit cette lettre, en espérant qu'elle puisse rapprocher mon regard de toi, et aussi espérant discuter avec toi de cette énigme qui peut-être n'aura jamais de réponse. Alors, pourrais-je te demander de porter cette lettre avec toi, pour que nous puissions... faire face au chemin à venir ?\n………………………………\nJe ne peux pas prendre le risque de troubler le temps et l'espace pour me rendre à tes côtés, mais permets-moi... de te voir à nouveau dans ce silence vide.\n\n«Ramona»"
  },
  Mail_123544_Name = {
    Text = "Énigme de la pensée"
  },
  Mail_123544_Sender = {Text = "«Ramona»"},
  Mail_123545_Desc = {
    Text = "Cher messager pâle :\n\n Auparavant, j'ai demandé à la dame incroyablement sage de Mizag s'il y avait des endroits disponibles pour que je puisse cultiver quelques fleurs.\n Madame Doll m'a facilement trouvé une pièce, bien que la première fois que j'ai ouvert la porte, l'odeur de moisi qui en émanait m'ait fait douter d'être au bon endroit, mais après un peu de nettoyage, elle peut maintenant remplir correctement son rôle et offrir un foyer chaleureux à ces enfants.\n Cependant, en raison de mon inexpérience, j'ai dû appliquer une certaine force extérieure pour m'assurer que ces enfants puissent grandir normalement.\n Heureusement, sous la direction de Mademoiselle Horla, j'ai réussi à les cultiver jusqu'à ce stade.\n Bien sûr, aucune capacité spéciale n'a été utilisée dans ce processus.\n Si aucun oubli ne s'est glissé dans mes calculs, elles devraient fleurir le jour de mon anniversaire, même si je répète sans cesse que ce jour n'est pas spécial, il est difficile de ne pas penser que, peut-être, c'est vraiment un petit cadeau que le Père Dieu a prévu pour moi, étant donné cette rare coïncidence.\n Je me demande si cela t'intéresserait de discuter avec moi dans ce petit jardin, de passer ensemble cette journée ordinaire mais spéciale?\n J'ai préparé des biscuits que j'ai cuits moi-même et le thé rouge que tu m'as recommandé la dernière fois, j'attends avec impatience de partager ce cadeau rare avec toi, ainsi que le parfum unique de la vie.\n\n Salvador"
  },
  Mail_123545_Name = {
    Text = "Jardin intérieur"
  },
  Mail_123545_Sender = {Text = "Salvador"},
  Mail_123546_Desc = {
    Text = "Partenaire : \n\nAs-tu déjà entendu une telle histoire ?\nIl était une fois un démon, qui, par accident, fut enfermé dans une bouteille pendant de nombreux siècles.\nAu premier siècle, il promettait à celui qui le libérerait des richesses et du pouvoir infinis.\nAu deuxième siècle, il promettait à celui qui le libérerait la santé et la longévité éternelles.\nAu troisième, quatrième, cinquième siècle, longtemps après, il attendit enfin le pêcheur qui ouvrirait le couvercle — il ne répondit pas à l'appel du pêcheur, et ne souhaita même plus bouleverser ce monde, il fit simplement semblant d'être une bouteille vide ordinaire, silencieusement renvoyée dans la mer.\nQuand j'étais petit, je ne comprenais pas cette histoire. Jusqu'à ce que je réalise à quel point une attente longue et désespérée peut être lourde et douloureuse, rendant l'aspiration plus difficile à supporter que le désespoir.\nCependant, avant que ma raison ne réagisse, mon cœur me laissa encore et encore au même endroit.\nLa différence entre un démon et un humain réside probablement dans le fait que je suis même un peu reconnaissant pour cette douleur. Car au moment de notre séparation, elle me rappelle ton existence et ta précieuse valeur, m'empêchant de me perdre de l'autre côté sans toi.\nEn ce jour de ma naissance, en ce jour où tu me manques le plus, elle me maintient encore lourdement enchaîné, me faisant attendre et penser à toi.\nJ'espère qu'aujourd'hui, je pourrai te remettre de mes propres mains le premier morceau de gâteau que j'ai coupé. \n\nRamona"
  },
  Mail_123546_Name = {Text = "Histoire"},
  Mail_123546_Sender = {Text = "Ramona"},
  Mail_123547_Desc = {
    Text = "Le réfectoire de Mizag et le service logistique ont laissé une pile de choses inutiles devant la porte de ma pièce, ce qui entrave énormément l'entrée et la sortie. Vous feriez mieux de les reprendre rapidement. \n Quoi ? La nourriture de ce monde est-elle si abondante qu'il n'y a pas d'autres endroits plus significatifs où la mettre ? \n Ce jour ne sera qu'une annotation sur mon chemin vers la force, marquant un autre cycle passé, une année, puis une autre année, chaque année je deviendrai plus fort que l'année précédente. \n Si le cadeau n'a vraiment pas d'endroit où aller, vous pouvez le donner à un autre moi, elle sera probablement très contente. \n Et moi, en raison de votre naïveté et de votre persistance... en raison de ces choses que je maîtrise le moins. \n Tant que j'existerai encore un jour, je continuerai à devenir plus fort, et pendant ce temps... \n Vous ne comprenez toujours pas ? Les ennemis de ces idiots seront aussi mes ennemis. \n Je ne répéterai pas cette phrase dégoûtante, ne m'envoyez plus de cadeaux l'année prochaine, et surtout pas de dîner d'anniversaire. \n\n «H»"
  },
  Mail_123547_Name = {Text = "Ramener"},
  Mail_123547_Sender = {Text = "« H »"},
  Mail_123548_Desc = {
    Text = "Cher Gardien :\n\nSavais-tu ? Il y a quelques jours, une Dame mystérieuse a soudainement rendu visite à Mizag. Elle portait une robe longue noire moulante, scintillante, que je n'avais jamais vue auparavant — j'ai demandé à Jenkin et Mason, elles n'avaient jamais vu de si belle robe.\nComment la décrire ? Cette robe semblait tissée avec les plus beaux cheveux longs, douce, légère et noble, avec une brillance particulière qui coulait comme de l'eau…\nJenkin, voyant que j'étais curieuse, a eu le courage de demander à la Dame mystérieuse, qui a souri en disant que le tissu de la robe était en soie provenant de l'Orient, tissé avec des fils produits par une larve appelée « ver à soie », et que le style s'appelait « qipao »… Ensuite, elle a offert à Aigis un grand rouleau — elle a dit que cela s'appelait « une pièce » de la même « soie »…\nLa « soie » est tellement précieuse que j'ai cousu un « porte-monnaie » pour chaque partenaire en suivant le modèle qu'elle a offert. Lors de la fête d'anniversaire de cette année, je vais offrir les « porte-monnaie » à tout le monde… Gardien, as-tu le temps de te joindre à nous ?\nSi tu es trop occupé, je demanderai à Brun de livrer le porte-monnaie à ton dortoir.\n\nAigis"
  },
  Mail_123548_Name = {
    Text = "Dame mystérieuse"
  },
  Mail_123548_Sender = {Text = "Aigis"},
  Mail_123549_Desc = {
    Text = "Jeune pousse : \n\nSais-tu comment les arbres enregistrent le temps et leur croissance ? Par des cercles et des cercles d'anneaux. \nIls sont cachés à l'intérieur, ne se montrant jamais facilement, jusqu'à ce qu'une petite pousse grandisse progressivement pour devenir un arbre majestueux, soutenant un coin du ciel élevé. Les marques du temps, quant à elles, sont dissimulées sans laisser de traces au plus profond de nous. \nAujourd'hui, c'est le point de départ d'un nouvel enregistrement d'anneaux. Dans cette nouvelle année, nous devrons encore traverser de nombreuses tempêtes imprévues. \nMais cette graine que j'ai placée dans ta bouche finira par trouver le sol propice à son épanouissement, puis elle germera, n'est-ce pas ? \n\nThais"
  },
  Mail_123549_Name = {Text = "Anneaux…"},
  Mail_123549_Sender = {Text = "Thais"},
  Mail_123644_Desc = {
    Text = "Inconsciemment, c'est déjà mon troisième anniversaire passé avec Mizag, j'ai beaucoup appris. \n Par exemple, en ce jour de mon anniversaire, qui est aussi la Fête de Solstice, un jour propice aux cadeaux. \n Bien que tu aies de nombreux ennemis extrêmement puissants, ma spécialité est de tuer. Je ne connais pas d'autres manières de faire plaisir aux gens et je ne suis pas doué pour choisir des cadeaux, mais chaque fois que je remplis une mission avec succès, mes employeurs semblent très heureux. \n Donc, j'ai déjà pensé au cadeau que je vais t'offrir, un contrat de meurtre, sans limite d'utilisation, sans date d'expiration. \n Il te suffit de me dire qui est la cible et comment tu veux qu'il meure. Si c'est quelqu'un que je peux battre, je briserai son cou le plus rapidement possible. Même s'il s'agit d'une entité aussi difficile qu'un dieu, je peux te garantir que mon abandon n'arrivera jamais avant ma mort. \n\n Helot"
  },
  Mail_123644_Name = {
    Text = "Dis-moi, qui veux-tu voir mourir ?"
  },
  Mail_123644_Sender = {Text = "Helot"},
  Mail_124290_Desc = {
    Text = "Gardien :\n\nComme vous le savez, la joie est en réalité une émotion qui m'est un peu étrangère. \nJ'ai souvent l'impression que le monde ordinaire est un tumulte sur lequel je ne peux pas comprendre, et avant même que je ne puisse m'y fondre, ma flétrissure est déjà arrivée. \nParfois, cela me fait rêver, mais la plupart du temps, cela me laisse perplexe et suffocant. C'est juste que chaque jour comme aujourd'hui, pour ne pas attrister papa et maman, je fais de mon mieux pour endurer... jusqu'au jour de la délivrance, jusqu'à ce que l'océan m'accueille. \nJe pensais que seules les profondeurs des eaux étaient ma véritable maison. Cependant, Gardien, grâce à vous et à l'existence des Mizag, même une personne comme moi, qui ne s'intègre pas dans le monde ordinaire, peut commencer à ressentir une certaine chaleur réelle. Comme un nénuphar qui flotte, le soleil embrasse également ses feuilles et ses pétales. \nBien que ce soit désordonné, je pense qu'il est nécessaire de coucher ces sentiments sur papier et de vous les envoyer, veuillez pardonner mes caprices occasionnels. \nJe souhaite simplement que vous sachiez, dans ces eaux qui sont prématurément ensevelies par le silence, combien votre présence m'apporte une précieuse remontée. \nJe vous souhaite joie éternelle et paix éternelle. \n\nNymphaea"
  },
  Mail_124290_Name = {Text = "Flottement"},
  Mail_124290_Sender = {Text = "Nymphaea"},
  Mail_124291_Desc = {
    Text = "Gardien : \n\n Ce matin, une lettre est apparue sur ma table de nuit, m'invitant à ma propre fête d'anniversaire, signée par le club « Le Peintre ». \n Je me suis alors rappelé qu'il y a un mois, lorsque j'avais un peu de temps libre, j'avais accepté de servir de modèle pour le nouveau concours de création du « Peintre ». Avant cela, j'avais déjà refusé tant de fois. Pendant ces moments où je restais immobile sur le podium du modèle, je me suis souvenu des jours passés sur l'autel des Marcheurs des mers. À cette époque, je subissais également tous les regards, mais parmi ces regards, il n'y avait que peur et respect, sans aucune émotion, appréciation ou admiration. \n Ce soir, lors du cocktail d'anniversaire organisé dans le hall du club Le Peintre, les œuvres dessinées à la main de plus d'une dizaine de peintres seront également exposées. Bien que je manque de confiance en ton goût, être exposé à leur art ne peut pas être une mauvaise chose. La Mère divine t'invite en tant qu'invité d'honneur pour apprécier leur interprétation de « Je ». \n\n « Murphy »"
  },
  Mail_124291_Name = {
    Text = "Le Peintre..."
  },
  Mail_124291_Sender = {Text = "«Murphy»"},
  Mail_124292_Desc = {
    Text = "Gardien du secret,\n\nSylvia m'a dit que confier de temps à autre mes besoins à des proches aidait à apaiser la peur qui me poursuit constamment. Je ne sais pas si cela fonctionne, mais il ne fait aucun doute qu'aujourd'hui est le bon moment.\nM'accorderiez-vous un vœu ? Je peux vous donner toutes les fournitures du laboratoire aujourd'hui.\nNon, pas un sac de grains de café.\nBien que cette noirceur terrifiante m'ait arraché presque tous mes proches et me suive comme une ombre, vous en avez triomphé.\nVous nous avez permis de vivre en sécurité à Mizag, ou du moins jusqu'à présent, nous y avons vécu en sécurité.\nIl est temps de vous libérer de cette dépendance malsaine à la caféine, Gardien du secret. Pourriez-vous m'accorder un peu de votre temps ce soir ?\nSi vous êtes à mes côtés, peut-être trouverai-je le courage de faire un petit somme dans un endroit un peu moins éclairé, même si ce n'est qu'un court instant.\n\nWinkle, qui se languit de se rappeler ce que l'on ressent quand on s'endort paisiblement"
  },
  Mail_124292_Name = {Text = "Souhait…"},
  Mail_124292_Sender = {Text = "Winkle"},
  Mail_124293_Desc = {
    Text = "Gardien {Male=Monsieur, Female=Madame} : \n\nCe matin, un rêve m'a réveillé. \nJe me souviens avec soin de tout dans le rêve : une brise légère souffle sous le chaud soleil, des roses et des tulipes couvrent tout le terrain, mille mouettes argentées et des gens joyeux chantent à l'unisson... Cela fait longtemps que je n'ai pas été dans un tel paysage de bonheur. Je pense que j'étais probablement dans le manoir de mon enfance, dans la maison de fleurs de Colette, ou dans un parc de la Cité... Mais quand je me suis retourné, j'ai vu ces magnifiques bâtiments gothiques de Mizag, et vous, Gardien {Male=Monsieur, Female=Madame}. Vous vous teniez entre les fleurs et le soleil, devenant le passage le plus merveilleux de ce poème. \nJ'aime profondément la Cité, Gardien {Male=Monsieur, Female=Madame}. Mais à ce moment-là, j'ai soudain réalisé que j'avais commencé à m'habituer et à m'attacher à tout ici, que dans ce monde il y avait enfin un endroit qui me captivait plus que la Cité. \nUn anniversaire est la fin d'une période et le début d'une autre. En ce jour où une nouvelle année commence, je me demande si, entre le soleil et les roses qui fleurissent dans le jardin arrière de Mizag, il y aura cette personne qui voudra m'accompagner pour écouter la brise, celle qui me captive. \n\nHorla"
  },
  Mail_124293_Name = {
    Text = "Rêve de Fleur et Poème"
  },
  Mail_124293_Sender = {Text = "Horla"},
  Mail_124294_Desc = {
    Text = "Cher Gardien :\n\nIl y a quelque temps, je pensais toujours à t'offrir un cadeau spécial. Jenkin a suggéré que je te fasse un nouveau vêtement moi-même, et j'ai trouvé que c'était une excellente idée.\nC'est le style de coupe que je maîtrise le mieux lorsque je travaillais à l'usine de textiles, j'espère qu'il n'est pas trop démodé aujourd'hui... Les autres ont rarement soutenu ma décision, mais les rayures et les carreaux vifs ci-dessus sont tous réalisés par moi. Et ce motif de petite souris tordue et mignonne, c'est le chat «24» qui a insisté pour l'ajouter, disant que cela représente Brun, qui est ma chose préférée en tant que personnalité du chat — je ne sais pas si c'est approprié, mais j'espère que tu l'aimeras.\nPour la nouvelle année, je n'ai toujours pas de souhait d'anniversaire. Tu es toujours si doux, me rappelant chaque année de bien célébrer. Mais au lieu d'être célébré, le fait de pouvoir te coudre quelque chose de mes propres mains me rend plus serein et heureux.\nS'il te plaît, accepte ce nouveau vêtement chargé de mes pensées.\n\nMason"
  },
  Mail_124294_Name = {
    Text = "Un nouveau vêtement"
  },
  Mail_124294_Sender = {Text = "«24»"},
  Mail_124295_Desc = {
    Text = "Tss : \n\n Il est incroyable qu'en tant que grand Maître du labyrinthe, j'aie réussi à survivre une année de plus dans cette épreuve difficile. \n Écoute-moi bien ! Tout cela est de ta faute et celle de cette stupide académie ! \n Peu importe combien vous essayez de me laver le cerveau avec vos balivernes, ces futilités devraient être gérées par des gens spécialisés, d'accord, je suis déjà assez impressionnant, je ne les ai même pas appelés esclaves. \n Ces vieux grincheux appellent cela... comment déjà, oui, progrès. \n Attends, comment se fait-il que je sois entraîné dans cette logique, ah ah ah, ça m'énerve ! (Ici, il y a un tas de plis désordonnés causés par la colère du propriétaire de la lettre.) \n Peu importe, puisque j'ai un « progrès », tu dois aussi montrer ta bonne volonté, pour ce jour si grandiose, tu ne peux pas encore attendre que je te le rappelle comme les deux dernières années, n'est-ce pas ? \n Je te donne trente minutes, Gardien, viens me voir avec un cadeau. \n Sinon, je ferai grimper ma descendance sur ton visage pendant que tu dors. \n\n Agrippa"
  },
  Mail_124295_Name = {Text = "progrès"},
  Mail_124295_Sender = {Text = "Agrippa"},
  Mail_124296_Desc = {
    Text = "Gardien !\n\nJe l'ai vu ! Quelle scène magnifique ! Je suis certain que ce n'était pas un rêve ! Je me tenais là, à côté de la majestueuse statue commémorative dans le cimetière de Mizag, regardant ces tombes sans inscription qui s'étendaient à l'infini. J'étais convaincu qu'elles pouvaient m'apporter une inspiration sans précédent, mais je ne m'attendais pas à ce qu'elles m'apportent tellement plus, elles se moquaient de ma pauvreté d'imagination avec une générosité admirable.\nJ'ai vu les âmes des enquêteurs, se levant ensemble dans ce beau crépuscule brumeux. Je n'ai pas pu voir leurs visages, mais j'ai vu leurs mouvements - comme une danse gracieuse, semblant être un rituel mystérieux. Ils saluaient vers le bassin noir, vers Mizag et vous. Les artistes des salons modernes sont obsédés par la représentation de l'individu, souvent ils méprisent ces grandes scènes, mais je ne l'ai jamais pensé ainsi. Face au bal des goules, j'étais comblé de joie, et aujourd'hui, cette scène m'a fait pleurer.\nJe pense que ce n'est pas un hasard. Juste aujourd'hui, exactement le jour de mon anniversaire, ils m'ont montré leur majestueuse danse commune, je pense qu'ils voulaient que je transmette quelque chose. Je ne sais rien faire d'autre que de peindre, mais cela suffit, n'est-ce pas ?\nL'esquisse de cette peinture est déjà faite, Gardien, venez s'il vous plaît voir mon atelier ! Les légendaires enquêteurs, qui n'ont plus de noms, leurs vœux de vous parler sont tous sur ma toile !\nJe n'ai pas osé donner un nom à cette peinture, je pense que ce privilège ne devrait appartenir qu'à vous.\nP.S. Je ne vais vraiment pas fouiller des corps, je vous l'assure !\n\nPickman"
  },
  Mail_124296_Name = {
    Text = "Souhait de longue date de l'enquêteur"
  },
  Mail_124296_Sender = {Text = "Pickman"},
  Mail_124297_Desc = {
    Text = "Bonjour, Gardien :\n\nAvez-vous peur, ou plutôt—avez-vous à la fois peur et espérez-vous que je vous apporterai quelque chose en ce jour de mon anniversaire, sous prétexte de célébration ?\nUne intimité feinte, une nuit de sensualité inattendue, ou un monde illusoire à la fois trompeur et enivrant ?\nAh, rien de tout cela, même moi, je peux parfois aborder des sujets sérieux et ennuyeux.\nVous devriez bien savoir quel genre d'existence je représente, accrochée au plaisir, même si les bâtiments s'effondrent.\nL'amour et le désir ne peuvent guérir l'ennui, le plus grand des maux dans ce monde, mais en tant que prétexte pour évoquer le pouvoir et le goût du chaos, c'est l'agent le plus adéquat.\nHélas, au fil de ces centaines d'années, il semble que mon étude des drames soit devenue trop approfondie, et il y a toujours quelques gens insignifiants qui dissèquent mon cœur et mes entrailles, disant qu'ils ont vu votre âme solitaire et désespérée.\nOuf.\nMême moi, qui aime jouer des rôles, je ressens souvent un certain dégoût.\nEt vous... pourquoi vous reliez-vous à moi, pour contrôler, pour contraindre, pour tirer parti ?\nVous devez protéger davantage de choses, il vous faut donc un pouvoir plus élevé, et le désir de pouvoir engendre de plus grandes ambitions, quand cela mûrira-t-il, quand sera-t-il aspiré dans le ventre... cela me rend déjà impatiente rien qu'à y penser, prête à traîner à vos côtés encore plus, encore plus longtemps.\nChut, pas besoin de me dire la réponse.\nChaque année à cette date, vous voler une nuit de vos rêves, goûter et deviner si vos ambitions croissent, si vos intentions se déplacent, c'est le meilleur cadeau d'anniversaire que je puisse me faire.\nJe vous en prie, ne vous fâchez pas.\n\n« Mille Éventails »"
  },
  Mail_124297_Name = {Text = "Belle nuit"},
  Mail_124297_Sender = {Text = "Xu"},
  Mail_124298_Desc = {
    Text = "Gardien :\n\nEntraînement, combat, patrouille, depuis le moment où je suis entré dans l'armée, j'ai pris l'habitude de remplir tout mon temps avec les affaires nécessaires à la collectivité.\nPlus tard, en dirigeant les Arans dans leur migration dans le désert, ces affaires ont également explosé, au point de s'ancrer dans mon esprit comme une loi, si bien qu'en arrivant à Mizag, je priorise toujours l'agenda collectif avant mes affaires personnelles.\nMais en interagissant avec les autres, surtout avec toi, je me rends compte que, que ce soit en tant qu'Éveilleur ou en tant qu'humain, nous avons tous besoin d'un peu de temps qui nous appartient, pour apprécier la compagnie de ceux qui nous sont chers.\nParce que cette précieuse relation ancre notre existence dans le temps et donne véritablement un sens irremplaçable à notre existence.\nBien que ce soit un peu audacieux, j'ai annulé toutes les affaires collectives d'aujourd'hui, me libérant une journée entière.\nIl ne faut que quelques heures, non, même une heure, ou quelques minutes, tant que tu es prêt à me consacrer un peu de temps personnel, cela deviendra le sens de ma journée spéciale.\n\nAlva"
  },
  Mail_124298_Name = {
    Text = "Temps privé"
  },
  Mail_124298_Sender = {Text = "Alva"},
  Mail_124299_Desc = {
    Text = "Petit : \n\n Une année peut sembler longue pour toi, mais pour ceux qui traversent la Mer des Principes, c'est juste une poignée d'eau de mer qui s'évapore dans l'immensité du temps. Heureusement, dans cette eau de mer, il y a quelques gouttes d'eau cristallines qui laissent une impression durable. \n Le jour de remise de la boutique de soulagement est naturellement l'une des plus précieuses. Ce n'est pas seulement parce qu'il apporte des bons, mais surtout parce que je sais qu'en ce jour, un client viendra certainement dans cette petite boutique. \n Toutes les connexions entre les gens sont des affaires, et toutes les affaires sont des connexions entre les gens. Chaque client entrera dans sa petite boutique à un moment précis, et chaque petite boutique accueillera son client à un moment spécifique. Au fil du temps, j'ai vu d'innombrables trésors, et finalement, ces moments enfantins deviendront les plus précieux des collections - ils sont la raison de l'existence de ce long temps. \n Dans cette année, le trésor le plus précieux est en train d'être conservé dans la vitrine, attendant tranquillement son client qui lui est destiné. \n Viens plus tôt, petit. \n La boutique de soulagement a déjà fermé ses portes. Aujourd'hui, sa porte n'est ouverte que pour une seule personne. \n\n Daffodil"
  },
  Mail_124299_Name = {
    Text = "Nouvelle collection"
  },
  Mail_124299_Sender = {Text = "Daffodil"},
  Mail_124300_Desc = {
    Text = "Gardien :\n\nJe ne sais pas si tu te souviens encore de ces instants que nous avons partagés devant la porte ? Ce jour-là, j'ai ouvert une petite fente sur la vérité pour te montrer le réel de l'univers.\nÉtrangement, alors que tu expérimentais l'éternité en contemplant d'innombrables mondes, une émotion incompréhensible est apparue en un clin d'œil.\nJe me suis souvent demandé ce que c'était que de ressentir cela, pourquoi moi, qui connais la vérité, pouvais éprouver quelque chose d'incompréhensible.\nJ'ai réfléchi longtemps, et selon le système de référence du monde réel, c'était un temps qui pourrait être qualifié d'« éternel ».\nDans ce laps de temps, qui pourrait sembler long même par rapport à l'univers, j'ai réalisé que cela pourrait être un miracle encore indéfini.\nEn ce jour spécial, je souhaite t'inviter à te connecter avec moi, à travers mon regard, pour observer certaines existences que je n'ai jamais observées auparavant. Cette fois, ce que nous allons observer... ne sera plus tout ce qui est déjà établi.\nNous chercherons ensemble, ce futur au-delà de la vérité.\n\nTawil"
  },
  Mail_124300_Name = {
    Text = "Au-delà de la vérité"
  },
  Mail_124300_Sender = {Text = "Tawil"},
  Mail_124301_Desc = {
    Text = "Gardien :\n\nCette année, comme les années précédentes, j'ai mis de côté toutes les autres affaires et me suis isolé en silence, essayant de réécrire et de renouveler les souvenirs liés à ma patrie. \nIls semblent plus éloignés que jamais, même si je m'efforce de m'habituer à ce corps humanoïde, cherchant désespérément à me remémorer et à traverser les connaissances et expériences liées à l'océan. Dans ce monde qui s'efface de jour en jour, oublier reste toujours bien plus facile que se souvenir. \nLe seul réconfort, c'est que nous, voyageurs éloignés de Lémuria, avons encore cet endroit où nous pouvons nous arrêter, suivre la volonté de notre roi, et attendre tranquillement. \nJe suis bien conscient de tout ce que vous avez sacrifié et donné pour cela, et je ne sais comment vous exprimer ma gratitude. Avant que ce corps ne puisse retourner à Lémuria, si je peux être utile d'une quelconque manière, je suis également prêt à offrir toute ma lumière. \n\nVotre sincère Faros"
  },
  Mail_124301_Name = {Text = "Phare"},
  Mail_124301_Sender = {Text = "Faros"},
  Mail_124302_Desc = {
    Text = "Cher Gardien :\n\nDepuis le jour où j'ai rejoint Mizag, une multitude de règles m'ont enchaîné. Il est interdit d'amener des serviteurs à se promener dans la salle de réunion, d'écraser les visages des étudiants sur la place du campus, d'organiser des activités collectives dans l'auditorium...\nCes détestables gardiens de Mizag m'ont emprisonné, ce n'est pas la vie qu'une reine d'Isara devrait mener. Je devrais profiter de tout ce que je mérite : du vin enivrant, d'un dos doux, et de mes chers serviteurs... En ce jour d'anniversaire où je devrais me laisser aller, de telles pensées émergent naturellement.\nLa nuit est déjà avancée, ma patience face aux trivialités est épuisée. Je ne te demanderai pas d'exécuter des tâches de minuit, ni de deviner par toi-même. J'ai besoin que tu restes à mes côtés.\nViens maintenant dans mon domaine, n'hésite pas, enlève tous tes vêtements et titres superflus.\nCe soir, et chaque nuit qui suivra, tu m'appartiendras.\n\nTu peux considérer cela comme ta première tâche permanente.\n\nWanda"
  },
  Mail_124302_Name = {Text = "règle"},
  Mail_124302_Sender = {Text = "Wanda"},
  Mail_124303_Desc = {
    Text = "Gardien :\n\nTinct m'a dit qu'elle avait prévu un voyage interstellaire après son anniversaire avec les revenus de son concert personnel, et qu'elle voulait m'emmener avec elle. Mais... si je l'accompagne, elle sera sûrement distraite à s'occuper de moi. Je ne veux pas que sa joie soit compromise à cause de moi.\nElle aime tant la lumière de la vie, elle est fascinée par les milliers de couleurs et les rivières d'étoiles de cet univers. Si elle m'emmène, elle ne pourra probablement pas chanter librement et contempler à sa guise...\nAlors... pourrais-tu l'aider à changer d'avis ? Dis-lui de voyager seule, d'aller donner des concerts sur différentes planètes, d'embrasser tous les paysages qu'elle désire... ou bien participe à ce voyage à ma place ? Après tout, Tinct et moi te sommes très reconnaissants et souhaitons te rendre la pareille... si tu le souhaites...\nMais, s'il te plaît, ne lui dis pas que c'est moi qui le désire. Je ne veux pas être un obstacle à sa liberté durant son voyage.\n\nFaint"
  },
  Mail_124303_Name = {
    Text = "À propos de voyage"
  },
  Mail_124303_Sender = {Text = "Faint"},
  Mail_124304_Desc = {
    Text = "Bienfaiteur :\n\nCes jours passés avec Pollux à Misarge sont si tranquilles, si lumineux, comme un rêve...\nPollux, bien qu'il continue à respecter ces manières et à prononcer des mots élégants, je peux sentir clairement qu'il redevient peu à peu celui qu'il était autrefois. Cette distance saisissante qui appartient au « Fils Saint » est en train de s'estomper doucement dans la douceur du quotidien. Tous ces changements tendres vous sont dus.\nJe pense souvent à comment je pourrais vous rendre cette faveur. Je ne suis pas aussi habile que Pollux pour créer des cadeaux qui vous émerveilleraient. Vous avez déjà goûté au plaisir de voler avec moi à maintes reprises. J'ai réfléchi longtemps à la façon de partager la joie avec vous en ce jour si spécial.\nPeut-être... aimeriez-vous mes plumes ? On dit souvent qu'elles ont une douceur qui apaise l'esprit. Donc, si un jour vous vous sentez fatigué, ou si vous souhaitez simplement un coin tranquille, n'hésitez pas à venir à mes côtés. Mes ailes seront toujours prêtes à vous accueillir.\n\nCastor"
  },
  Mail_124304_Name = {Text = "Plume"},
  Mail_124304_Sender = {Text = "Castor"},
  Mail_124305_Desc = {
    Text = "Mon petit·prisonnier : \n\n J'ai entendu dire que Mythag est récemment en vogue avec un jeu de rôle, des sorcières, des loups-garous... Tss, ça ne sonne pas du tout romantique~ J'ai plutôt pensé à un jeu plus amusant ! \n Ainsi, tu joueras le rôle du prisonnier, et moi, celui du gardien. Quand je brandirai mon petit fouet, je veux entendre de grands gémissements~ La cire coulera sur ton corps, apportant une douleur brûlante et du plaisir... Ah, rien que d'imaginer cette scène, je commence déjà à me sentir douce~ \n Oh, en lisant cela, tu as sûrement froncé les sourcils, n'est-ce pas ? Vraiment pas sage, aujourd'hui c'est mon anniversaire~ Mon cher petit prisonnier, tu devrais bien satisfaire un peu mes caprices, non ? \n Si ce n'est pas possible... alors... échangeons les rôles, toi en tant que gardien, et moi en tant que ta captive, qu'en penses-tu ? Je te satisferai~ \n\n Pandia"
  },
  Mail_124305_Name = {
    Text = "Jeu de rôle"
  },
  Mail_124305_Sender = {Text = "Pandia"},
  Mail_124306_Desc = {
    Text = "Gardien :\nBienfaiteur, aujourd'hui c'est mon anniversaire. En ce jour spécial, je souhaite vous parler de ma situation actuelle : sous la direction de Goliath et de Lotan, il semble que... je sois de plus en plus capable de toucher la force qui réside dans mon sang. Elle ne dort plus, mais gronde et coule en moi à chaque entraînement, se libérant progressivement.\n\n\n\nJe ne peux pas dire exactement quand je terminerai ma métamorphose finale pour devenir un membre plus pur du peuple des abysses. Peut-être demain, peut-être la semaine prochaine, peut-être le mois prochain... Mais sachez que peu importe la durée de ce processus et les épreuves qui m'attendent, les mots d'encouragement que vous m'avez donnés, je les garde toujours... en mémoire. Je vais continuer à faire des efforts.\n\nIl y a aussi une chose pour laquelle je dois m'excuser, je viens d'apprendre du bureau de poste de Mizag que l'envoi d'argent liquide par courrier nécessite des frais supplémentaires de 2 unités. \nPour compenser la part de l'année dernière, je vais retirer une somme de mes économies. Elles sont difficiles à obtenir pour moi, mais le sang des abysses a des promesses à tenir.\n\nCaecus"
  },
  Mail_124306_Name = {
    Text = "Frais de service..."
  },
  Mail_124306_Sender = {Text = "Caecus"},
  Mail_124307_Desc = {
    Text = "Gardien :\n\nÉcoute bien, ce soir, quoi qu'il arrive, viens avec moi à « ce magasin ».\nLes vêtements de déguisement t'ont déjà été envoyés, il est impératif, absolument, de ne pas laisser les autres nous reconnaître !\nLes desserts en édition limitée de « ce magasin » sont en vente, cet odieux personnage qui ne sait pas d'où il vient a certainement soudoyé un groupe de personnes, nous ne pouvons pas laisser savoir où se trouve Mademoiselle.\nBien qu'il ait réservé tous les gâteaux en édition limitée de Londinium pour m'empêcher d'acheter, eh bien... hum hum.\nMademoiselle a déjà soudoyé le chef de « ce magasin » à l'avance, pour qu'il retire le meilleur plat du menu.\nHum, aujourd'hui, je vais montrer à cet individu que certaines choses ne peuvent pas simplement être résolues avec de l'argent.\nÀ ce moment-là, nous entrerons discrètement par la porte arrière, ouvrirons la boîte de fer triplement cryptée, et nous pourrons obtenir le meilleur des éditions limitées.\nEn guise de récompense, je te donnerai un morceau (barré), la moitié du gâteau !\nCe soir à onze heures, je t'attends dans ma pièce, tu dois absolument venir ! Compris !\nIl faut garder ça secret, sinon si les nouvelles parviennent à cet individu et qu'il découvre notre position, tout sera fini !\n\nMurphy"
  },
  Mail_124307_Name = {
    Text = "Bataille pour le gâteau"
  },
  Mail_124307_Sender = {Text = "Murphy"},
  Mail_124308_Desc = {
    Text = "Gardien :\n\nJe suis désolé de t'informer que le théâtre de Londinium a complètement annulé le spectacle de magie du maître Casiah pour les raisons suivantes : prix des billets trop élevés, trop d'événements étranges vus récemment entraînant un manque d'intérêt pour la magie, plusieurs spectacles consécutifs avec des spectateurs disparus et toujours introuvables, des policiers demandant régulièrement au propriétaire du théâtre de faire une pause dans les spectacles de Casiah pour coopérer à l'enquête, et ainsi de suite.\nRécemment, en raison des perturbations à Blackpool, mes performances ont effectivement connu quelques petites erreurs, ce ne sont que des détails, mais la deuxième raison est absolument intolérable pour le maître Casiah !\nJ'y ai réfléchi longuement et j'ai enfin trouvé un nouveau spectacle parfait ! Manipulation de cadavres, résurrection des morts, traversée des dimensions, contagion émotionnelle, tentacules géants... tout cela n'est rien du tout ! Auparavant, à cause de ce maudit chien de chasse dimensionnel, le contrôle du temps était un tabou dans notre profession, mais après que ce chien maléfique a été scellé, la carrière magique du maître Casiah atteindra un nouveau sommet !\nLe spectacle est prévu pour ce soir, totalement gratuit, le Gardien a déjà réservé une place au milieu de la première rangée, avec une surprise interactive qui t'attend ! Profite de l'honneur d'être le premier spectateur interactif du plus grand spectacle de magie de la nouvelle ère !\nPour restaurer la gloire du maître Casiah !\n\nCasiah"
  },
  Mail_124308_Name = {
    Text = "Casiah, rendons la magie à nouveau grande"
  },
  Mail_124308_Sender = {Text = "Casiah"},
  Mail_124309_Desc = {
    Text = "Maître :\n\nSylvia est venue me dire tout à l'heure que, pour mon anniversaire cette année, elles allaient m'emmener faire un tour de grande roue.\nLily a lu dans un livre de coloriage que la grande roue est une très grande roue, et qu'en étant assise dessus, on peut tourner lentement dans le ciel, voir les petits oiseaux voler à côté, ça a l'air vraiment heureux.\nMais Sylvia a dit qu'il y avait « en réalité des différences ». Lily ne comprend pas ce que cela signifie.\nElle a aussi dit que l'endroit où la grande roue va est très haut, et qu'il serait préférable que j'emmène une personne responsable avec moi.\nLily ne comprend pas ce que signifie une personne responsable, mais elle veut voyager entre les nuages avec son maître.\nAprès le déjeuner, Sylvia et moi t'attendrons devant le dortoir.\n\nLily"
  },
  Mail_124309_Name = {
    Text = "Grande roue"
  },
  Mail_124309_Sender = {Text = "Lily"},
  Mail_124310_Desc = {
    Text = "Gardien (cette fois, j'ai enfin bien écrit ! Impressionnant, n'est-ce pas !) :\n\nIl est à nouveau temps d'écrire ces choses mielleuses, je m'y suis déjà habitué. Comparé à ce moment précis, maintenant, Brun et moi nous creusons la tête sur ce que nous allons te faire manger aujourd'hui !\nLa street food dans les ruelles du District de l'Est est bien sûr délicieuse, mais aujourd'hui, je prévois d'emmener toi et Brun manger quelque chose de bon — c'est-à-dire ces choses que vous, les gens du Quartier Ouest, adorez.\nComme ces plats maison couverts de sauces et d'épices, avec de petites portions, de grandes assiettes, et des prix exorbitants, c'est presque comme se faire voler. En y pensant, je sens déjà mon porte-monnaie perdre de l'air, c'est sûrement l'argent qui s'en va, laissant des blessures dans son sillage.\nMais tu es la personne la plus importante et la plus appréciée pour moi, après ma sœur et Brun, et les gens du District de l'Est ne sont pas avares avec les leurs, donc aujourd'hui toutes les dépenses seront à ma charge et à celle de Brun.\nNe nous sous-estime pas, nous avons gagné pas mal d'argent en livrant du lait et des journaux, en faisant des courses et d'autres affaires, alors n'hésite pas !\n\nTon bon partenaire Jenkin et Brun"
  },
  Mail_124310_Name = {
    Text = "Aujourd'hui, Brown et moi, nous payons la facture"
  },
  Mail_124310_Sender = {Text = "Jenkin"},
  Mail_124311_Desc = {
    Text = "Cher Gardien :\n\nTu as sûrement entendu parler des exploits de Sylvia qui a complètement détruit le casino souterrain de Mizag, n'est-ce pas ? Mais aujourd'hui, c'est mon anniversaire, et s'il n'y a pas d'activité qui fait monter l'adrénaline, ce serait un gâchis de cette journée annuelle.\nAprès mûre réflexion, j'ai décidé de t'inviter en tant que mon bon Watson, pour m'aider à attraper le voleur de nuit qui a récemment fui de la Cité et a volé les trésors du grand musée.\nEn prenant un verre dans ce bar « Apollo » hors du campus, j'ai entendu par hasard ces voleurs se vanter de leurs exploits dans le pillage de bijoux coûteux. Le barman n'y a pas prêté attention, mais moi, j'ai reconnu des émeraudes, des saphirs, des couronnes de diamants, qui correspondent parfaitement aux objets volés. Pour éviter de les alerter, j'ai pris soin de les marquer, prêt à les attraper avec le butin à leur retour à leur planque.\nCe soir à sept heures, au point d'arrêt du train spécial de Mizag à l'entrée de l'école, à tout à l'heure.\n\nRyker"
  },
  Mail_124311_Name = {
    Text = "Plan de chasse"
  },
  Mail_124311_Sender = {Text = "Ryker"},
  Mail_124312_Desc = {
    Text = "Gardien :\n\nLe temps à Mizag semble tourner plus léger que partout ailleurs. Quelques applaudissements, quelques rappels, une année s'est écoulée.\nAu cours de cette année, j'ai pris de nouvelles habitudes. Autrefois, lorsque je montais sur scène, même dans le théâtre le plus bondé, il me semblait qu'il n'y avait personne. Je dansais sur une scène vide, face à un théâtre désert, et le seul son résonnant dans le monde était celui de mes chaussures de danse. Mais maintenant, chaque fois que le rideau se lève, je te vois. Des milliers de sièges sont vides, mais toi, tu me regardes. Dans ton regard, ma danse retrouve un sens.\nUn an s'est écoulé, ta danse est toujours aussi maladroite, mais ces regards dans le public, qui vibrent, peuvent facilement transcender les pas ordinaires sur scène. Ces regards sont un ruisseau, nettoyant mes pas de danse de plus en plus banals. Dans cette danse commune entre les danseurs et le public, je me rapproche progressivement du temple que je recherche depuis toujours. J'ai enfin compris que, pour la danse, le public et le danseur sont également importants.\nPendant plusieurs mois, je me suis préparé pour une danse. Elle s'est épanouie sous ton regard, née dans ton ombre. Maintenant, elle est prête.\nJe pense qu'elle espère te voir ce soir devenir le premier à en être le témoin.\n\nLiz"
  },
  Mail_124312_Name = {
    Text = "Danseur et spectateurs"
  },
  Mail_124312_Sender = {Text = "Liz"},
  Mail_124313_Desc = {
    Text = "Gardien :\n\n Grâce à l'accueil de cet endroit, j'ai eu de nombreuses conversations avec le roi cette année. Bien que l'arrivée du Royaume Divin soit encore lointaine, le temps de Lémuria semble se prolonger à Mizag.\n Toi et le roi m'avez tous deux dit que la foi ne devrait pas être tout ma vie. J'ai été obstiné, mais les événements récents semblent avoir changé ma mentalité. Des prières trop fréquentes pourraient déranger notre maître. En plus d'un service dévoué, notre maître souhaite peut-être que ses croyants aient une vie superficielle qui leur appartient.\n Après avoir compris cela, j'ai essayé d'apporter quelques petits changements. J'ai rendu visite à tous les célèbres pâtissiers de Londinium et leur ai demandé de m'apprendre les méthodes de pâtisserie. Ils possèdent quelques secrets non révélés, et grâce à la bénédiction de notre maître, j'ai réussi à les obtenir. Hier, j'ai fait quelques essais pour la première fois, et plusieurs croyants m'ont dit qu'ils trouvaient le goût très bon, mais leur palais, tout comme leur loyauté, est douteux.\n Je voudrais t'inviter aujourd'hui à goûter dans ma cour. Je crois en ton goût et en ta franchise. Si ce n'est pas bon, j'espère que tu pourras le dire sans détour, et je ferai des améliorations sérieuses.\n Je te remercie infiniment.\n\n Miryam"
  },
  Mail_124313_Name = {
    Text = "Une autre spécialité"
  },
  Mail_124313_Sender = {Text = "Miryam"},
  Mail_124314_Desc = {
    Text = "Monsieur/Madame Gardien du Secret :\n\n Concernant le sens de la vie et de la mort, je suppose que vous en avez déjà assez entendu, n'est-ce pas ? Dans les souvenirs éclatants des Mort-vivants de Nekropolis, la chose la plus importante que j'ai apprise est que, plutôt que de chercher le sens de la consommation, il est plus essentiel de se concentrer sur la nourriture elle-même sur la table.\n À l'époque ancienne des humains, nos ancêtres avaient déjà exploré toutes les significations de la consommation - passion, désir, jouissance. Ce n'est pas pour vivre que nous consommons, mais c'est pour consommer que nous vivons. Malheureusement, ces désirs purs et primitifs ont été progressivement oubliés au fil du temps, et ce groupe est devenu de plus en plus complexe.\n C'est pourquoi j'ai nommé le thème de ce dîner « Pureté ». En ce jour empreint de rituel, toutes les affaires complexes s'éloigneront de nous. Sur cette table, il n'y aura que la passion et le désir purs et primitifs, seulement le dégustateur et la nourriture, seulement vous et moi.\n Veuillez accepter mon invitation la plus sincère. Vous n'allez pas refuser, n'est-ce pas ?\n\n Doresain"
  },
  Mail_124314_Name = {Text = "Dîner pur"},
  Mail_124314_Sender = {Text = "Doresain"},
  Mail_124315_Desc = {
    Text = "Mon cher Gardien :\n\n Mon cœur semble être en train de grandir... Je sais que cela peut sembler étrange pour un Éveilleur, mais c'est différent d'avant, comment puis-je vous décrire cela ?\n Peu importe combien ces bonnes personnes m'ont traité avec douceur et tendresse, essayant de me réchauffer, après le départ de mon frère, ma poitrine est restée vide, plus je marche sous le soleil, plus je suis irrité par cette chaleur. En revanche, l'obscurité et l'humidité me rassurent, comme si tant que je restais dans un endroit froid, l'amour sévère et douloureux de mon frère ne m'avait jamais quitté.\n Mais maintenant, après ces années de proximité croissante avec vous, chaque fois que je vous vois, chaque fois que la douleur que vous m'offrez touche ma chair et se propage dans mes os - ah, le bonheur dans ma poitrine croît jour après jour. Tant que vous me frappez sans pitié, m'insultez, me piétinez, je sais qu'il y a toujours un endroit dans ce monde où je peux vraiment m'abriter.\n Ce bonheur peut-il se prolonger jusqu'à l'année prochaine, puis à l'année suivante ? Si tous les vœux d'anniversaire se réalisent, mon seul souhait est d'être toujours scruté par votre regard méprisant, et de ressentir de la douleur... encore plus de douleur. Quand vous levez la main, ce que je ressens en premier, c'est ce parfum familier, cruel et heureux.\n\n Très, très désireux d'être frappé par vous, Leigh"
  },
  Mail_124315_Name = {Text = "Mon cœur"},
  Mail_124315_Sender = {Text = "Leigh"},
  Mail_124316_Desc = {
    Text = "Gardien\n\nBien que j'aimerais savoir comment se passent vos récentes pratiques, rassurez-vous, je ne suis pas ici pour vous pousser à vous entraîner aujourd'hui.\nCe matin, je me suis rendu à la salle de musique comme d'habitude, mais j'ai eu un retard de trente-cinq minutes. M'entraîner à la musique à sept heures du matin est une habitude que j'ai maintenue pendant des décennies, et aujourd'hui, elle a été facilement brisée. La raison en est que, en passant dans le couloir de l'école, j'ai entendu le chant d'un merle.\nIl n'est pas facile d'accepter qu'une habitude de longue date soit rompue, surtout pour moi. Étrangement, je ne me suis pas senti déçu ou en colère contre moi-même comme je l'avais imaginé. Au début, j'ai ressenti une certaine panique. Mais ensuite, je dois admettre que la mélodie qui flottait dans mon esprit était agréable.\nLondinium se réveille toujours au chant des merles, un son que j'entends chaque jour, et il est étrange que ce soit la première fois en tant d'années que je le remarque. Je suis resté silencieusement à écouter leur chant dans le couloir, et pendant ces trente-cinq minutes, j'ai eu l'impression que cette mélodie suprême de l'univers se cachait dans leurs petites cordes vocales.\nPeut-être que la vie ici rend paresseux, ou que l'atmosphère ici adoucit les gens. Quoi qu'il en soit, je pense que cela doit avoir quelque chose à voir avec vous.\nJ'ai mis dix minutes à accepter ce changement avec joie. La vie, tout comme la musique, a son rythme et ses variations éternelles ; le jour de la naissance, c'est peut-être le point où ces changements sont destinés à se produire. Je veux aussi vous remercier de me donner cette occasion de m'arrêter et d'écouter ce que j'ai négligé. Agréable, c'est sûr. Je pense que ce sera le début d'un nouveau chapitre dans ma vie musicale.\nPour cela, j'aimerais vous inviter à me rejoindre ce soir dans la forêt secrète à l'extérieur de l'école. Les sons de la nature au crépuscule sont différents de ceux du matin, mais je pense qu'ils seront toutes deux de nouvelles inspirations pour notre vie musicale.\n\nHamelin"
  },
  Mail_124316_Name = {
    Text = "Son de la nature"
  },
  Mail_124316_Sender = {Text = "Hamelin"},
  Mail_124317_Desc = {
    Text = "Noble : \n\n Je viens de voir le courriel d'anniversaire que Faint vous a écrit... En effet, elle pense toujours aux autres, et entre sœurs, il n'y a jamais de dettes, je ne l'ai jamais vue comme un fardeau. Sans sa protection, je n'aurais pas eu l'opportunité de partir en tournée. \n Cher noble, vous avez toujours été mon auditeur le plus important. Donc cette fois, j'ai discrètement préparé un billet de bateau pour vous - je vous invite sincèrement à vous joindre à nous pour ce voyage interstellaire. Si vous êtes avec nous, je suis sûr que le poids sur le cœur de ma sœur sera allégé. \n De plus, soyez assuré que pendant le voyage, nous ne troublerons jamais votre temps privé. Ma sœur et moi espérons que vous pourrez profiter pleinement de ce voyage, en ressentant librement chaque nébuleuse et chaque rencontre inconnue. \n\n Tinct"
  },
  Mail_124317_Name = {
    Text = "Invitation au voyage"
  },
  Mail_124317_Sender = {Text = "Tinct"},
  Mail_124318_Desc = {
    Text = "Gardien du Secret : \n\nMon anniversaire approche, mais mes pensées s'évadent souvent vers Cité. Je me souviens particulièrement des sculptures des expositions d'art. Leurs postures silencieuses ont frappé à maintes reprises la porte de ma perspicacité. \nPasser mes journées dans l'atelier en compagnie de sculptures, sans échange artistique, est devenu ennuyeux depuis longtemps. À cette époque l'année dernière, pour célébrer mon anniversaire, j'ai sculpté d'innombrables gâteaux en sculpture. L'enthousiasme initial a maintenant cédé la place à la tranquillité. \nAujourd'hui, avec des mouvements limités, retourner à Cité est devenu un luxe. Si tu as des projets d'enquête, pourrais-tu prêter attention aux nouvelles œuvres dans les expositions d'art pour moi ? J'aspire à toucher à nouveau la beauté artistique diverse et inclusive à travers tes yeux. \nEn retour, je suis prêt à te créer une nouvelle sculpture, intitulée « Gardien à Cité », qu'en penses-tu ? \n\nSanga"
  },
  Mail_124318_Name = {
    Text = "Souvenirs de la Cité"
  },
  Mail_124318_Sender = {Text = "Sanga"},
  Mail_124770_Desc = {
    Text = "Gardien : \n\n Chaque année, mes droits d'accès au laboratoire sont annulés, rendant ce jour spécial d'une manière peu plaisante. Pour ne pas perdre de temps avec des tâches inefficaces, je me suis rendu aux archives. \n Là-bas, j'ai découvert deux choses, dont un cahier de devoirs rempli de pages vides sans valeur. \n L'autre était également un cahier de devoirs, qui m'a fait réaliser que j'avais sous-estimé l'immensité de la connaissance, car le processus de déduction et les conclusions qui s'y trouvaient m'ont fait comprendre qu'il existe des choses dont la valeur est encore inférieure à celle de l'absence. \n Et ces deux cahiers portent le même nom, notre grand Gardien Mizag %player%. \n Erica m'a dit que tu voulais savoir quel cadeau d'anniversaire m'offrir. \n Tu peux m'offrir une réponse. \n Je suis également curieux de savoir quelle réponse m'étonnera le plus. Est-ce la paresse et le désintérêt poussés à l'extrême, ou bien le fait que tu as sérieusement étudié pendant une année entière, pour finalement laisser derrière toi ces déchets académiques dans un désespoir futile ? \n Si c'est la première option, tant que tu as des raisons suffisantes et que tu peux prouver que tu maîtrises pleinement les connaissances enseignées en classe, je peux soumettre une demande d'exemption de devoirs au collège en ton nom. Bien sûr, cela ne signifie pas que je soutiens cette attitude qui pourrait te rendre complètement paresseux, mais tant que tu peux toujours passer mes tests, je ne suis pas ce genre de vieux grincheux et je n'ai pas de problème à accorder quelques privilèges à mes étudiants. \n Si c'est la seconde option, en tant que ton premier tuteur, crois-moi, peu importe à quel point tu es un matériau difficile à façonner, nous pouvons trouver parmi les techniques que je maîtrise, une méthode pour améliorer ton intellect trop stérile et te sauver de la douleur de l'ignorance. \n Cet après-midi à quatre heures, je serai aux archives, pour évaluer personnellement ta maîtrise des connaissances de la classe, ne sois pas en retard. \n\n Doll"
  },
  Mail_124770_Name = {Text = "Privilège"},
  Mail_124770_Sender = {Text = "Doll"},
  Mail_124771_Desc = {
    Text = "Le chiot de Mizag : \n\n Cette année, tu es aussi coincé dans ces routines répétitives, à provoquer des catastrophes, à sauver le monde, à te faire des amis, à apprendre de nouvelles choses, et à continuer à fabriquer des illusions de normalité pour le monde. \n Il s'avère que même si l'on retire ton cerveau de ton corps et que la Luminis passe d'une dimension à une autre, cela n'affecte en rien ta course et ton agitation ridicules qui font rire. \n Quel bruit et quel désordre, cher petit chien. \n Tu ne crois pas à ces faits, tu insistes pour prolonger leur souffrance, pour étirer le processus de l'extinction, quel est ton objectif, fais-tu semblant d'être idiot, ou les humains peuvent-ils vraiment être aussi stupides ? Même si j'ai effectivement ouvert le cortex cérébral de ton corps, ces choses restent pour moi un mystère non résolu. \n Félicitations, tu m'as vraiment fait vaciller, je commence à douter, si t'observer me procure un tel plaisir, alors tout cela peut-il encore être sans signification ? \n Prie sans but, comme tu sais si bien le faire, peu importe à qui cela s'adresse. \n Je prie pour que tu puisses toujours me garder enchaîné, petit chien, afin que moi et toi, nous puissions trouver un peu de plaisir dans ce monde absurde. \n\n « Dor »"
  },
  Mail_124771_Name = {Text = "Prie"},
  Mail_124771_Sender = {
    Text = "Doll : Dissoute"
  },
  Mail_124772_Desc = {
    Text = "Partenaire :\n\nChaque année, le jour de ton anniversaire, je t'écris une lettre, comme si cela était devenu une habitude sans que je m'en rende compte. \nJe me souviens, le premier anniversaire où je t'ai écrit, c'était aussi la première fois que mon père m'a permis d'organiser moi-même mes festivités. Je t'ai invité à sortir avec moi, et par la suite, nous avons vécu tant de premières fois ensemble. \nDepuis, beaucoup de choses ont beaucoup changé, mais en y réfléchissant bien, tout semble rester inchangé. Nous continuons d'avancer sur le chemin que nous avons choisi, et nous avons toujours l'un l'autre à nos côtés, et toi, tu es toujours le partenaire le plus important pour moi. \nAlors, bien que mon père vient juste de m'apporter un gâteau et m'a demandé si je souhaitais assister à la fête qu'il organise pour moi ce soir, j'ai déjà d'autres projets pour ce soir. \nUn nouveau film vient de sortir à Londinium, il est exceptionnellement populaire, mais l'académie et l'association ont déjà confirmé qu'il n'y a pas de réaction spirituelle associée. \nCela prouve qu'il s'agit simplement d'une œuvre « ordinaire » très captivante. \nJ'ai justement deux billets, tu peux supposer que je n'ai pas fait exception en dérangeant Madame Sorel, car ses billets sont vraiment trop difficiles à obtenir. \nAlors, partenaire, accepterais-tu de me consacrer ce moment ? Peut-être pourrions-nous temporairement nous éloigner de ces situations anormales que nous gérons quotidiennement et passer une « ordinaire » soirée ensemble. \nPour chaque demain qui suit, quand nous nous réveillons, peu importe ce qui arrive dans le monde, je ferai face à tout avec toi. \n\nRamona"
  },
  Mail_124772_Sender = {Text = "Ramona"},
  Mail_124773_Desc = {
    Text = "Gardien :\n\n Grâce à mon lien spécial avec cet « autre moi » et au lien que j'ai avec toi, même si je ne suis pas toujours à tes côtés, je suis quelque peu au courant de tes mouvements au cours de l'année écoulée. \n Tu es actif dans un autre monde, semblant y apporter un changement appelé « espoir », même lorsque tu observes chaque jour depuis le gouffre noir, cette énergie, telle une lumière, m'a également réchauffé. \n J'ai commencé à reprendre mon emploi du temps précédent, mais différemment, cette fois je ne fais pas face à cette anéantissement inévitable avec un état d'esprit de lutte vaine. Tu m'as appris de nouvelles choses, le processus dans lequel chaque existence se bat de toutes ses forces pour perdurer, avant le point final inévitable, est précisément la raison pour laquelle la civilisation, l'âme et la volonté ont un sens. \n Peu importe à quel point cette période est courte pour le monde dans lequel je vis, je vais continuer à essayer. Même si c'est juste pour revoir ces visages familiers et échanger quelques mots avec eux, cette tentative n'est pas dénuée de sens. \n Tant que tu ne t'arrêtes pas, je continuerai sur ce chemin, permets-moi de le considérer de manière capricieuse comme une façon d'être à tes côtés, ainsi peut-être que sur cette route en constante évolution, tu pourras de temps en temps penser qu'il y a toujours un moi qui fait de son mieux pour faire la même chose que toi. \n\n «Ramona»"
  },
  Mail_124773_Sender = {Text = "«Ramona»"},
  Mail_124774_Desc = {
    Text = "Tuer la cible est facile, mais nettoyer après est une affaire compliquée. \n Au départ, je voulais suivre la tradition de l'année dernière et t'aider à tuer quelqu'un à nouveau. \n Cependant, j'ai remarqué que tu n'avais pas encore utilisé le dernier cadeau que je t'ai offert, et après mûre réflexion, bien que je ne sache pas si c'est pour cette raison, j'ai réalisé mes erreurs. \n Tu peux être totalement rassuré, même si pour mes anciens employeurs, je ne propose que des services pour tuer des ennemis, afin d'éviter toutes sortes de problèmes, j'ai également beaucoup d'expérience dans la destruction des traces. Même si la personne que tu souhaites tuer est protégée par ces règles et ordres compliqués, tu n'as pas besoin de te sentir coupable, je m'occuperai de tout. \n Je te promets, personne ne pourra remonter jusqu'à toi. \n Une fois que tu as choisi la personne, fais-moi savoir son nom, peu importe où je suis, je viendrai immédiatement t'aider à le résoudre. \n Je te souhaite de joyeuses fêtes, et j'espère que tu te sentiras heureux en ce jour de ma naissance, Gardien du Secret. \n\n\n Helot"
  },
  Mail_124774_Name = {
    Text = "Ceux qui tuent fréquemment savent\n..."
  },
  Mail_124774_Sender = {Text = "Helot"},
  Mail_124775_Desc = {
    Text = "Très bien, il est évident que vous n'êtes pas prêts à arrêter ce comportement. D'après ce que je sais, je me suis déjà habitué à la « coutume d'offrir des cadeaux ».\nMais un jour, vous regretterez cette gentillesse, croyez-moi.\nEn y repensant, cela pourrait aussi être la chose dont je regretterai le plus. Bon sang, je n'avais jamais pensé que je regretterais d'avoir tué.\nPersonne ne sait mieux que moi que les excuses n'ont aucune valeur, mais avant que ce jour n'arrive, je ferai tout mon possible pour compenser, simplement parce que je veux le faire.\nQuand vous me haïrez à cause de cela dans le futur, ne ressentez aucune culpabilité à ce sujet.\nJ'accepterai toute votre colère.\n\nH"
  },
  Mail_124775_Name = {
    Text = "Tu le regretteras"
  },
  Mail_124775_Sender = {
    Text = "Helot : Enchaînée"
  },
  Mail_124776_Desc = {
    Text = "Gardien : \n\nC'est de nouveau le jour de la naissance, un jour qui est censé célébrer la vie, alors chaque fois que ce jour arrive, je ressens des sensations merveilleuses. \nMa naissance semble être destinée à poursuivre la mort, et une fois que le thème de la mort est écarté, que signifie alors la vie... ou plutôt la conscience, qui continue d'exister à cet instant pour moi ? \nDe mon vivant, la douleur et la culpabilité sont si inextricablement liées à ma vie qu'il semble qu'elle ne m'appartienne véritablement qu'après la mort. \nL'année dernière, cette année, et peut-être chaque année à venir. J'ai eu un temps si long, presque infini, pour expérimenter chaque jour, semblable à celui d'hier, mais aussi différent. Lorsque la vie n'est plus enchevêtrée par la douleur et le but, à quoi ressemblera sa fin, ou cette fin dite, reviendra-t-elle encore ? \nCette question est trop vaste, je ne parviens pas à la comprendre. \nMais le désir de consigner ces émotions d'étranges pensées est si réel, et j'ai l'impression que la réponse est évidente. \nDu moins pour moi, ce sont ces moments tangibles et précieux, peu importe à quel point mes pensées sont confuses, peu importe comment je peine à trouver mes racines, je sais clairement où elles peuvent flotter, où elles peuvent être acceptées, et j'ai également hâte de les révéler à vous. \nPeut-être qu'à l'anniversaire de l'année prochaine, je trouverai un sens plus personnel, mais pour l'instant, je souhaite pouvoir, égoïstement, garder ces petites dépendances, connues seulement de vous et moi. \nOui, Gardien, vous et tout le monde de Mizag, êtes mes racines inconnues au fond de moi. \nMerci, comme toujours, que vous soyez toujours joyeux et en paix. \n\nNymphaea"
  },
  Mail_124776_Name = {
    Text = "Système racinaire"
  },
  Mail_124776_Sender = {Text = "Nymphaea"},
  Mail_124777_Desc = {
    Text = "Récemment, Yu a inventé une nouvelle méthode de détente - la sieste dans le Royaume Divin. \n Contrairement à une sieste ordinaire, brève et précipitée, lors de la sieste dans le Royaume Divin, Yu quitte son trône de pierre bleue après une longue assise, construit une sphère insonorisée avec ses bras, puis remplit tout l'espace d'eau de mer spéciale. \n Cette eau de mer peut non seulement dégager les parfums souhaités par Yu et se transformer en paysages qu'il désire voir, mais elle peut également soutenir son corps avec une intensité appropriée venant de toutes les directions. \n Ainsi, peu importe la posture que Yu prend, il peut ressentir cette chaleur enveloppante, comme s'il était dans un lit en duvet de la plus haute qualité. \n À ce moment-là, Yu peut se détendre dans les senteurs qui lui plaisent, profiter de la tranquillité isolée du monde, et s'endormir paisiblement en s'appuyant sur son oreiller préféré. \n En tant que fidèle sujet de Yu, il pense qu'il est le plus approprié de partager cette tranquillité avec vous le jour de votre anniversaire. Si vous le souhaitez, vous pouvez venir au lieu secret dont je vous ai parlé la dernière fois. Ne vous inquiétez pas pour votre sécurité, Yu vous préparera un espace privé, vous protégeant de l'influence des rêves débordants de Yu. \n N'oubliez pas d'apporter votre oreiller le plus confortable. \n\n Tulu"
  },
  Mail_124777_Name = {
    Text = "Pause déjeuner"
  },
  Mail_124777_Sender = {Text = "Tulu"},
  Mail_124778_Desc = {
    Text = "Ma lumière : \n\n Castor et moi nous sommes adaptés à la vie à Mizag. Après avoir échappé aux intrigues sanglantes de l'Église, je sens que je retrouve mon ancien moi. \n Bien que dans mes actions quotidiennes, il soit inévitable que quelques ombres de « Fils Saint » s'y mêlent, je crois qu'il ne faudra pas longtemps avant que je puisse complètement laver cette arrogance et cette distance, ne conservant que l'humilité envers le divin et la résolution de suivre mon chemin. \n Plus tôt, j'ai reçu un cadeau quelque peu inattendu, un livre magnifiquement relié, parlant des personnes qui quittent leur pays et retrouvent leur enfance. Avec cela, il y avait une note disant « Je te souhaite de retrouver rapidement ton moi d'origine ». \n Cette phrase, en entrant dans mon champ de vision, a fait remonter à la surface de nombreux souvenirs — l'attention de la communauté de Mizag, ta lumière qui guide, et mon frère... son étreinte chaleureuse. \n C'est pourquoi, pour mon anniversaire cette année, je souhaite inviter tout le monde de Mizag à participer à la fête d'anniversaire de mon frère et moi. Sans l'aide de chacun, il nous serait impossible de retrouver ces moments initiaux. \n J'ai réservé un restaurant avec mes économies accumulées récemment, où le chef explore des cuisines du monde entier. Je suis sûr que chacun pourra y goûter les saveurs qui lui sont les plus familières. \n\n Pollux"
  },
  Mail_124778_Name = {
    Text = "Retrouver l'enfance"
  },
  Mail_124778_Sender = {Text = "Pollux"},
  Mail_124779_Desc = {
    Text = "J'ai décidé d'accepter l'invitation de l'arène souterraine en périphérie pour participer à un combat à mort. \n Bien que mes jours au club de truites soient agréables, c'est trop monotone, chaque jour c'est soit tuer des poissons, soit tuer des poissons. Peut-être que j'ai effectivement conquis les truites, mais conquérir des truites ne peut pas être considéré comme une conquête ! \n Le sang de guerrier qui coule dans mes veines est en ébullition, il désire depuis toujours un combat qui fait battre le cœur, et maintenant, l'occasion se présente. \n Le chauve qui m'a contacté m'a dit qu'il avait trouvé trois énormes pythons natés, deux ours à tête de démon, quatre crocodiles serinassons et une foultitude de créatures étranges dont je ne me souviens pas des noms, assez pour que je puisse me battre toute la nuit. \n J'ai spécialement demandé qu'ils organisent le combat aujourd'hui, juste pour pouvoir te montrer le jour de mon anniversaire — moi, Uvhash, le dernier guerrier romain, conquérant de toutes les bêtes féroces du monde ! \n Aujourd'hui, le sol ne sera plus couvert de restes de truites, mais de sang et de cadavres de créatures étranges et de rapaces ! \n\n Uvhash"
  },
  Mail_124779_Name = {
    Text = "Conquérir des bêtes féroces"
  },
  Mail_124779_Sender = {Text = "Uvhash"},
  Mail_124780_Desc = {
    Text = "«Chevalier de la Clé d'Argent» : \n\nGardien ! Je venais tout juste de modifier le « Fantasme » quand Mosk m'a soudainement apporté un gros paquet de pièces, disant que c'était un cadeau d'anniversaire pour moi. Je viens de réaliser qu'aujourd'hui c'est mon anniversaire ! \nAlors je me suis dépêché d'écrire une lettre pour toi, vraiment, comment ai-je pu oublier encore une fois aujourd'hui, alors que j'ai déjà écrit... combien de notes au juste ? \nMais tout ça n'est pas important, ce qui compte, c'est que je me souvienne de ce que je voulais faire pour mon anniversaire — je vais monter sur le « Fantasme » et vous emmener, toi et Mosk, faire cent tours de Londinium ! \nBien que Mosk ne comprenne absolument rien en mécanique, elle a tellement de pièces dans son sac que je peux trouver toutes les pièces nécessaires. Maintenant, le « Fantasme » modifié est déjà un prototype super renforcé (pour l'instant) ! \nJ'ai donné un nom à cette aventure, ça s'appelle « L'aventure de Nautila avec le Gardien et Mosk et le Fantasme », qu'en penses-tu ? C'est direct et facile à retenir, comme ça je ne pourrai pas oublier cette aventure. \nHehe, c'est vraiment excitant, Gardien, attends un peu, « Chevalier du Fantasme » Nautila et « Chevalier du Vortex » Mosk arrivent bientôt ! \nL'équipe d'aventure du « Fantasme », en route ! \n\nNautila qui arrive à toute vitesse"
  },
  Mail_124780_Name = {
    Text = "«Illusion» attaque"
  },
  Mail_124780_Sender = {Text = "Nautila"},
  Mail_124793_Desc = {
    Text = "Cher et grand <Del: adorable> Gardien {Male=Monsieur,Female=Madame} :\n\n Ahem, cela fait longtemps que nous n'avons pas été en contact, notre cher Gardien {Male=Monsieur,Female=Madame} vous ai-je manqué~\n Maintenant, vous êtes une célébrité à Mizag, tous les étudiants apprennent vos actes héroïques, tout ce qui peut être en rapport avec vous se vend à des prix exorbitants sur le marché noir !\n Mais c'est normal, après tout qui vous êtes, le « légendaire vivant », le seul Gardien de Mizag, n'est-ce pas ?\n Cette année, il s'est également passé beaucoup de choses intéressantes à Mizag - Aurita s'est fait des amis avec quelques bonhommes en pain d'épice, le professeur Doll a fait exploser dix-sept laboratoires pour changer le style de son cerveau, Castor a été trompé par Agrippa pour l'aider à passer un examen, et finalement, elle a eu un résultat pire que celui qu'elle aurait eu en le passant elle-même !\n Oh, et il y a aussi cette maudite petite souris qui a osé voler mon précieux rouleau de film, c'était le chat de Mademoiselle « 24 » que j'ai réussi à photographier !\n En plus de cela, il y a beaucoup d'autres choses, je les ai organisées et je vous les envoie dans le numéro spécial du journal de l'école pour le Nouvel An.\n Quoi ? Vous vous demandez comment j'ai réussi à vous contacter ? Hé hé, c'est un secret, je ne dirai pas que j'ai échangé beaucoup de secrets exclusifs avec une certaine dame qui a l'air très difficile à gérer !\n Pour cette nouvelle année, travaillons ensemble, bonne année, %player% !\n\n Hannah Peaslee"
  },
  Mail_124793_Name = {
    Text = "Numéro spécial du Nouvel An"
  },
  Mail_124793_Sender = {
    Text = "Hanna Peaslee"
  },
  Mail_124794_Desc = {
    Text = "L'Envoyé Pâle :\n\nAlors que la Nuit de Givre d'Argent approche, permettez-moi d'abord de vous adresser mes vœux les plus sincères.\n\nLa dernière fois que j'ai rendu visite aux enfants de l'hospice de Lillian, certains m'ont demandé en secret : «Est-ce que le Messager de l'Hiver existe vraiment ?»\nJ'étais curieux de savoir ce qui leur faisait penser cela ; si je me souviens bien, chaque enfant a reçu un cadeau du «Messager de l'Hiver» l'an dernier. En réalité, les enfants m'ont dit — «J'ai vu ce bel homme donner les cadeaux à l'intendante Diana, il ne ressemblait pas du tout au Messager de l'Hiver !»\nIl semble que le Seigneur Dexter ait été aperçu par les enfants alors qu'il livrait les cadeaux, ce qui a suscité ces légers doutes.\n\nPar conséquent, pour la Nuit de Givre d'Argent de cette année, j'ai préparé deux costumes très traditionnels du Messager de l'Hiver. J'aimerais vous inviter, Envoyé Pâle, à jouer le rôle du Messager de l'Hiver à mes côtés et à distribuer des cadeaux à ces enfants.\nJe suis certain que certains enfants ouvriront discrètement les yeux dans la nuit, se souviendront de notre silhouette vêtue de robes et de bonnets rouges, puis raconteront avec enthousiasme à tout le monde le Jour du Messager de l'Hiver — «J'ai vu le Messager de l'Hiver !»\n\nJ'ai également préparé un cadeau spécial pour vous. J'espère qu'il vous plaira.\nJoyeux solstice.\n\nSalvador"
  },
  Mail_124794_Name = {
    Text = "Messager de l'Hiver"
  },
  Mail_124794_Sender = {Text = "Salvador"},
  Mail_124991_Desc = {
    Text = "Cher gardien du secret :\nL'événement de réédition « Guérison multiple·clon » est terminé. Les devises restantes « Mémoires en puzzle » seront récupérées au taux de « Billet Rose Dorée » × 40 pour chaque unité. Veuillez vérifier."
  },
  Mail_124991_Name = {
    Text = "Récupération de puzzle de souvenirs"
  },
  Mail_124991_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_125448_Desc = {
    Text = "Cher gardien du secret :\nL'événement « Nouvelles anciennes de la ville maritime » est terminé. Les « Pâte de poire » restantes seront échangées au taux de « Billet Rose Dorée » × 40 par pièce. Veuillez noter de les récupérer."
  },
  Mail_125448_Name = {
    Text = "Récupération de pâte de poire"
  },
  Mail_125448_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_126321_Desc = {
    Text = "Cher gardien :\nL'événement « Liant auto-enchaîné » est terminé. Les « Billet de velours » restants seront échangés au taux de « Billet Rose Dorée*40 » par unité. Veuillez vérifier."
  },
  Mail_126321_Name = {
    Text = "Conversion des Billets de velours"
  },
  Mail_126321_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_126934_Desc = {
    Text = "Gardien : \n\nNous sommes de nouveau arrivés à ce jour spécial. Hé, ne t'inquiète pas, cette année je ne vais pas te faire d'hypnose, je veux juste inviter mon patient le plus spécial à aller se changer les idées quelque part. \nLà-bas, il y a des forêts luxuriantes, des rivières limpides, pleines de l'air de la nature, capables de te faire oublier la fatigue de la forêt de fer. Il y aura aussi des tapis doux, un feu chaleureux, une lumière brillante pour t'aider à soulager la pression du rythme rapide de la ville. \nNous pourrons nous promener, lire, discuter de tout et de rien, peu importe ce que tu veux partager, je serai heureux de t'écouter. \nAh, rien que d'imaginer cette scène, cela me fait déjà palpiter le cœur... \nJe sais qu'à cet instant précis, tu dois être un peu inquiet. Après tout, je ne peux pas garantir que je ne vais pas profiter de tes souvenirs douloureux remplis de douceur. Mais tu viendras quand même, n'est-ce pas ? \nNon seulement parce qu'aujourd'hui c'est mon anniversaire, mais aussi parce que tu as besoin de moi, besoin de te confier, besoin de mon écoute. \nBon enfant, je comprends, et je t'attendrai. Viens, oublie le quotidien chargé et les lourdes responsabilités, profite de cet instant de paix. \n\nClémentine"
  },
  Mail_126934_Name = {
    Text = "Un moment de paix"
  },
  Mail_126934_Sender = {Text = "Clementine"},
  Mail_126935_Desc = {
    Text = "Encore une journée fastidieuse.\nJ'ai essayé bien des choses — des banquets philistins traditionnels, des jeux puérils avec ces gangs de Londinium — rien ne semble digne de célébrer la naissance du Roi Géant.\nEn d'autres temps, ce jour était synonyme de liesse et de combat. Je rassemblais les guerriers les plus puissants du camp pour qu'ils se battent et célèbrent ce grand jour dans la force et le sang.\nLa paix. Une paix ennuyeuse et étouffante. Je comprends l'aspiration de votre peuple à celle-ci ; tout le monde n'a pas l'âme d'un guerrier. Cependant, ne croyez pas que cette fausse paix puisse ternir la gloire de Goliath le Roi.\nUn jour, je reprendrai tout ce qui m'appartenait — mes terres, ma richesse, mon pouvoir, la gloire éternelle des Philistins. Et quand ce jour viendra, je vous inviterai, Gardien, à siéger à ma droite en tant qu'invité d'honneur, pour assister au retour du Roi Géant sur son trône.\nJ'étais sur le point de mettre fin à cette journée fastidieuse... jusqu'à ce que j'apprenne que ces gangs dispersés ont formé une alliance. Ils prévoient de « tendre une embuscade » au Roi Géant lors du banquet de ce soir.\nComparé aux guerres des Philistins, ce n'est qu'un jeu d'enfant. Pourtant, en ces mornes temps de paix, je trouve un tel spectacle... rafraîchissant.\nVenez témoigner une fois de plus de la puissance de Goliath au combat. Tenez-vous à mes côtés, ou contre moi. Dans un cas comme dans l'autre.\nMais faites vite. Si vous arrivez trop tard, il ne restera plus rien à voir que leurs cadavres.\n\nGoliath"
  },
  Mail_126935_Name = {
    Text = "Spectacle de divertissement"
  },
  Mail_126935_Sender = {Text = "Goliath"},
  Mail_126936_Desc = {
    Text = "Cher Gardien du secret,\n\nSalutations.\nAfin de mieux servir le corps enseignant et les étudiants de Mizag, Erica a procédé à une maintenance autonome et à une mise à niveau de son système il y a quelques jours. Vous avez été spécialement choisi comme évaluateur de cette mise à niveau. L’évaluation se déroulera en personne et vous devrez évaluer le fonctionnement du nouveau module émotionnel n° LY-S-761 installé dans l’automate Erica. Le test devrait durer 90 minutes ; veuillez vous organiser en conséquence afin d’éviter tout conflit d’horaire.\n\nTâches d’évaluation :\n1. Engagez avec Erica une conversation ouverte et approfondie d’au moins 15 minutes sur le thème de l’« anniversaire », afin d’évaluer l’étendue et la profondeur de sa compréhension des émotions.\n2. Interagissez avec Erica dans le cadre d’une simulation de « don de cadeaux » afin d’évaluer la justesse, la souplesse et le degré de naturel de sa reconnaissance des émotions et de ses réponses empathiques.\n3. Pendant la seconde moitié de la séance, mentionnez délibérément des détails personnels qu’Erica a communiqués plus tôt (par exemple, son attitude ou sa perception des anniversaires) afin de vérifier si sa mémoire interactive à long terme et ses capacités d’association fonctionnent normalement.\n\nUne fois les tâches ci-dessus terminées, veuillez dire : « Erica, joyeux anniversaire » pour conclure l’évaluation. L’automate passera alors automatiquement en mode de téléversement des données.\nMerci de votre participation. À la fin de l’évaluation, Erica vous offrira un petit cadeau spécial. Veuillez continuer à soutenir la mise à niveau d’Erica ; votre assistante la plus dévouée, Erica, sera toujours à vos côtés.\n\nErica"
  },
  Mail_126936_Name = {
    Text = "Évaluation de l'amélioration d'anniversaire"
  },
  Mail_126936_Sender = {Text = "Erica"},
  Mail_126937_Desc = {
    Text = "Haan, qu'est-ce qui se passe aujourd'hui ? Peu importe où je vais, tout le monde semble m'éviter délibérément. Même avant que j'ouvre la bouche, ils se mettent à agiter les mains, disant qu'ils ne se sentent pas bien ici ou qu'ils ont mal là, ce qui m'empêche de demander un duel. \n C'est rare qu'en ce jour « d'anniversaire », je n'ai besoin d'aucune raison pour me battre avec les autres, alors cela ne fait pas vraiment de différence par rapport aux autres jours, n'est-ce pas ? \n Tss, je n'aurais pas dû les battre aussi sévèrement l'année dernière. Mais c'était inévitable, après tout, depuis la naissance de cette planète, j'ai continuellement perfectionné ma technique d'épée, il est donc normal que les gens ordinaires ne puissent pas supporter cela. \n Cependant, tu es différent d'eux, tu es le Gardien du Secret ! \n Donc tu sais ce que je veux dire, n'est-ce pas ? Au même endroit que l'année dernière, faisons un combat à fond. Cette fois, personne ne viendra déranger notre bataille. \n\n Lotan"
  },
  Mail_126937_Name = {
    Text = "Le seul adversaire"
  },
  Mail_126937_Sender = {Text = "Lotan"},
  Mail_126938_Desc = {
    Text = "Mon très cher et bien-aimé Maître,\n\nAvez-vous entendu la nouvelle ? Le manoir du maire accueille un bal absolument somptueux ce soir ! Tous les gentilshommes et toutes les dames de la ville meurent d'envie d'obtenir une invitation.\nBien sûr, en tant que servante, Karen n'est pas vraiment sur la liste des invités. Mais vous, le Gardien du secret de Mizag—mon cher et tendre Maître—méritez toutes les plus belles choses de ce monde, y compris ce bal !\nJ'ai donc pris les devants et accepté l'invitation en votre nom ! J'ai aussi commandé un carrosse et réglé tous les détails. Il ne vous reste plus qu'à vous présenter avec moi au domaine du maire～\nJe porterai ma plus belle robe et mes bijoux les plus étincelants—tout le monde verra à quel point la plus grande servante du monde est compétente (et éblouissante !) ! Je vous rendrai fier !\nAh... au moment où vous lirez ceci, je devrais déjà être en train de vous attendre devant votre porte. Le carrosse est là, les domestiques livrant votre nouvelle tenue et vos accessoires sont prêts—mais il y a juste un tout petit problème... le paiement n'a pas encore été réglé...\nMais mon maître le plus doux et le plus attentionné ne saurait être contrarié par de telles broutilles, n'est-ce pas ? Le maire nous attend～\n\nVotre servante la plus mignonne et la plus rayonnante,\nKaren"
  },
  Mail_126938_Name = {
    Text = "Bal de luxe"
  },
  Mail_126938_Sender = {Text = "Karen"},
  Mail_126940_Desc = {
    Text = "Gardien, gardien du secret ! Il y a quelques jours, Jenkin a dit qu'elle avait trouvé un endroit très similaire à la maison d'Aurita, qui s'appelle apparemment l'eau... Hmm, Aurita a oublié. \n Quoi qu'il en soit, Jenkin a dit qu'il y aurait des dauphins, des petits poissons, un aquarium et beaucoup, beaucoup de méduses, et elle a aussi dit qu'ils seraient tous prêts à devenir les amis d'Aurita ! \n Aurita aime les amis, Aurita veut beaucoup, beaucoup d'amis, alors Aurita veut inviter son ami préféré, c'est-à-dire le Gardien, à venir avec elle pour son anniversaire. \n Dépêche-toi de faire tes valises et pars avec moi, Aurita ne peut plus attendre. \n\n Aurita qui veut rencontrer beaucoup, beaucoup de nouveaux amis"
  },
  Mail_126940_Name = {
    Text = "Nouveau ami de l'aquarium"
  },
  Mail_126940_Sender = {Text = "Aurita"},
  Mail_126941_Desc = {
    Text = "Gardien du secret,\n\nMerci de vous être promené avec moi le long du rivage aux premières heures du jour. Le fracas des vagues, le ciel étoilé étincelant — ils m'ont apporté la paix et m'ont rappelé... des souvenirs d'une époque très, très lointaine.\nÀ cette époque, il était interdit à l'équipage de me parler, alors la plupart du temps, je ne pouvais que contempler la mer changeante et les oiseaux marins tournoyant au-dessus de nous. Quand les marins regardaient voler ces oiseaux, ils m'adressaient inconsciemment des vœux.\nParfois, ils souhaitaient devenir des oiseaux pour rentrer chez eux, auprès de leur bien-aimée ; parfois, ils priaient pour que le voyage s'achève vite afin d'échanger leur cargaison contre des richesses ; parfois, ils rêvaient de romance, ou de rencontrer une sirène tout droit sortie des légendes...\nMais quelle que fût la variété de leurs vœux, à minuit, tous devenaient identiques : le désir d'un sommeil paisible. En ces instants, j'exauçais leurs prières — adoucissant le vent, apaisant les vagues.\nAlors, Gardien du secret, si vous avez du mal à dormir, ne marchez pas seul sur le rivage à l'aube. Venez plutôt me trouver.\nJe veux partager vos fardeaux, me rendre utile. Et en ce moment, vous accorder un sommeil paisible est tout ce que je peux faire.\nC'est également... le «vœu» que j'ai formulé en ce jour si particulier.\n\nCeleste"
  },
  Mail_126941_Name = {
    Text = "Je vous souhaite un bon sommeil"
  },
  Mail_126941_Sender = {Text = "Celeste"},
  Mail_126942_Desc = {
    Text = "Au Gardien du secret de l'Université de Misargh, mon sage et bienveillant seigneur,\n\nSalutations !\nJ'ai longtemps hésité avant d'écrire ces lignes, mais l'honnêteté est une vertu que chaque chevalier se doit de respecter. En tant que votre chevalier lige, je vous dois une loyauté absolue sans le moindre secret — je me dois donc de vous dire la vérité.\nEn ce jour de mon anniversaire, mon seigneur, je vous demande humblement de venir dans ma chambre pour me lire une histoire avant de dormir.\nPermettez-moi... de me blottir contre vous, et de m'endormir au fil de ces récits merveilleux et oniriques que vous contez.\nPour être honnête, c'était l'un de mes souhaits d'enfance. Mais l'entraînement d'un chevalier n'accorde aucun répit, et j'ai depuis longtemps dépassé l'âge de ces choses-là ; j'ai donc enfoui ce désir au plus profond de moi sans jamais en parler. Mais vous... mon seigneur, vous êtes différent. Je ne souhaite rien vous cacher.\nMon seigneur, si vous trouvez cela inconvenant, veuillez me le dire franchement. Je ne reparlerai plus jamais d'une requête aussi déplacée et redoublerai plutôt d'efforts à l'entraînement.\nDans l'attente de votre réponse.\n\nOgier"
  },
  Mail_126942_Name = {
    Text = "La demande du chevalier"
  },
  Mail_126942_Sender = {Text = "Ogier"},
  Mail_126943_Desc = {
    Text = "Petit charbon :\n\nAujourd'hui, Mosk, c'est l'anniversaire !\nL'ami dit, anniversaire, écrire une lettre, au petit charbon, le petit charbon viendra jouer !\nMosk, ne sait pas écrire de lettres. Mais, l'ami sait !\nL'ami, apprend à Mosk. Mosk, est heureux !\nEn fait, Mosk a oublié l'anniversaire.\nMais, Mosk veut jouer avec le petit charbon !\nDonc, Mosk décide, qu'aujourd'hui, c'est l'anniversaire !\nPetit charbon, coquillages, collection, dorés, blancs, il y en a~\nVoir le petit charbon, heureux~L'ami, cuisine, délicieux~\nPetit charbon, au même endroit~\nLaisse l'ami préparer un grand repas ! Mangeons ensemble !\nMosk, t'attend~\n\nMosk"
  },
  Mail_126943_Name = {
    Text = "Anniversaire ! Viens jouer"
  },
  Mail_126943_Sender = {Text = "Mosk"},
  Mail_126944_Desc = {
    Text = "Gardien : \n\nIl y a quelques jours, vous avez mentionné vouloir faire un vœu lors de la pluie d'étoiles filantes, c'est pourquoi j'ai spécialement organisé ce voyage. Merci d'avoir accepté mon invitation, je vous attendrai à l'heure convenue au bord de la mer. \nSoyez assuré que ce sera un voyage de courte durée, j'ai également vérifié minutieusement les eaux environnantes pour garantir que je vous conduirai en toute sécurité à l'endroit où les étoiles filantes tomberont, et je vous aiderai à récupérer les météorites. \nAinsi, vous pourrez toucher de vos propres mains les étoiles filantes pour faire un vœu, et à une si courte distance, les étoiles filantes écouteront sûrement votre souhait et le réaliseront ! Être celui qui vous guide pour faire votre vœu sera l'une des choses les plus spéciales que j'ai faites, j'en suis profondément honoré. \nMerci encore, c'est vous qui m'avez permis de trouver une nouvelle « mission de pilotage » en ce jour spécial. Veuillez vous assurer d'être à l'heure, je vous attendrai toujours. \n\nCorposant"
  },
  Mail_126944_Name = {
    Text = "Un vœu à portée de main"
  },
  Mail_126944_Sender = {Text = "Corposant"},
  Mail_129637_Desc = {
    Text = "Salutations.\n\nJe ne saurais dire combien de fois je suis passée devant les parterres de fleurs derrière le clocher, mais il m'est arrivé un jour de remarquer la roseraie qui s'y trouve.\n\nDepuis, j'ai souvent emprunté ce chemin — lors de moments où la Mare Noire bouillonnait d'inquiétude, à travers des heures de mort et d'affrontements, et au gré des marées temporelles. Pourtant, les roses se tenaient là, froides et silencieuses, comme elles l'ont toujours été.\n\nCe spectacle a réveillé un souvenir qui ne m'appartient pas : un bouquet de roses que Ramona souhaitait autrefois vous offrir. Pour cette raison, j'ai ressenti un léger sentiment d'apaisement.\n\nBien que des dimensions nous séparent, j'ai toujours été convaincue que, quelles que soient les épreuves que vous traverserez, vous et cette «Ramona» resterez toujours calmes et sans peur, trouvant un moyen de dénouer l'impasse.\n\nAprès tout, peu importe la façon dont le monde change, les roses fleurissent toujours en leur temps.\n\n«Ramona»"
  },
  Mail_129637_Name = {
    Text = "Jardin de roses…"
  },
  Mail_129637_Sender = {Text = "«Ramona»"},
  Mail_129806_Desc = {
    Text = "Gardien :\n\nDans le manoir de la Ville Marine, les lumières sont allumées. Je ne sais où vous êtes en ce moment, qui est à vos côtés ?\nAu début de l'année, c'est le jour le plus important du pays ancien, une fête pour célébrer les retrouvailles et le nouveau-né. Ce jour-là, j'ai déjà vécu de nombreuses fois, mais je ne m'en suis jamais lassée. L'hiver est passé, tout pousse, les gens espèrent tant, espèrent pouvoir, comme cette terre, abandonner toutes les misères au passé et accueillir un nouveau départ.\nCes vieilles blessures et désirs ne sont pas des choses que l'on peut facilement jeter. Dire adieu au vieux, accueillir le nouveau, quel beau vœu... Peut-être que la douleur renaîtra, que les désirs ne disparaîtront jamais, mais ce soir, au moins ce soir, les gens porteront un toast pour célébrer un nouveau monde, un nouveau soi.\nAinsi, au moment où l'ancien cède la place au nouveau, les gens accueillent avec des feux d'artifice.\nParmi toutes les choses intéressantes, les feux d'artifice sont ma plus grande passion. Tout le monde les regarde, les voyant brûler, s'élever dans les airs, éclater, comme s'ils regardaient une divinité, admirant cette brillance éphémère et incomparable.\nAvez-vous remarqué ? En regardant les feux d'artifice, le cœur de chacun est pur. Ils oublient la haine, oublient la souffrance, oublient toute la saleté. Les cœurs de tous deviennent un lac paisible, à la surface immaculée, où ne se reflète que la beauté des feux d'artifice.\nChut... Ne demandez pas ce qu'il y a après les feux d'artifice. Le nouveau-né est peut-être un luxe, mais ne trahissez pas pour autant sa floraison.\nParmi toutes les choses indésirables, les feux d'artifice sont les plus purs. Ce soir, je souhaite vous offrir la mienne.\nLevez la tête, ne clignez pas des yeux. Regardez ces étoiles brillantes s'élever, lors de l'éclatement des feux d'artifice, accueillez un nouveau vous, Gardien.\n\n« Mille Éventails »"
  },
  Mail_129806_Name = {
    Text = "feu d'artifice"
  },
  Mail_129806_Sender = {Text = "Xu"},
  Mail_130223_Desc = {
    Text = "Cher Gardien :\n L'événement «Naissance Inversée» est Terminé. Les «Poussière d'Écailles Pâles», «Poussière d'Écailles Rouges» et «Poussière d'Écailles Brillantes» restantes du Gardien ont été converties au taux de «Billet Rose Dorée» × 40 par unité. Veuillez vérifier votre courrier."
  },
  Mail_130223_Name = {
    Text = "Récupération de Poussière d'Écailles"
  },
  Mail_130223_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_131005_Desc = {
    Text = "Cher Gardien :\nL'événement « L'appel de Merscus » est terminé. Les « Conque numéro un », « Escargot de mer numéro deux » et « Coquillage marin numéro trois » restants seront échangés contre « Billet Rose Dorée » × 40 par unité. Veuillez noter de les récupérer."
  },
  Mail_131005_Name = {
    Text = "Récupération d'escargots de mer"
  },
  Mail_131005_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_131093_Desc = {
    Text = "Cher Gardien :\nL'événement « Fête Brûlante·clon » est terminé. Les « Os Tibia », « Coquille à feuilles rondes » et « Spirale des Ruines » restants seront échangés contre « Billet Rose Dorée » × 40 pour chaque unité. Veuillez noter."
  },
  Mail_131093_Name = {
    Text = "Récupération de la monnaie du Festin enflammé"
  },
  Mail_131093_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_131767_Desc = {
    Text = "Moi @2 ! @3, je suis @2 le suprême @3 mélange @4 et destruction ! Crie @4... ! \n\n Oh là là ! Regarde ce que tu as fait !!! Tu as touché aux tabous du Dieu suprême ! Eh bien, maintenant, ses chuchotements résonnent dans le monde où tu te trouves, et la catastrophe noire commencera à se propager à partir de ton communicateur, engloutissant tout autour de toi... \n Pauvre petit, ta témérité me met vraiment dans une situation difficile. Mais ne désespère pas trop, par chance dans le malheur, tu m'as rencontrée — la grande fée du culte, l'élue du Dieu, l'exécuteur du Dieu suprême, l'héritière légale du grand culte, la libératrice des souffrances, l'amie du roi des dieux ! Je suis la volonté du Dieu de la bonté et de l'amour, qui ne supporte pas la souffrance dans ce monde, et je vais utiliser mon pouvoir suprême pour sauver chaque petit espiègle. \n Oh, j'ai vu ton regard moqueur. Pas de souci, le Dieu de la bonté aime l'humanité et ne se soucie jamais de l'ignorance des gens. Le manque de confiance envers le sauveur est une étape incontournable pour chaque croyant. Ces cadeaux de bienvenue sont la faveur de l'exécuteur de Dieu envers toi. \n Maintenant, le chemin lumineux a été indiqué pour toi : apporte ta sincérité au grand cathédrale @2 située dans la ville @3, et offre ta loyauté au Dieu de la bonté, et tu obtiendras le pouvoir tant désiré, te libérant de la malédiction de ce cauchemar. Bien sûr, il te faudra également offrir ta richesse. Ne te méprends pas, le Dieu de la bonté ne se soucie jamais des récompenses terrestres, mais ses croyants ont aussi besoin d'argent pour agir. Ne sois pas avare de ces choses banales, cher croyant, chaque centime a son prix. \n Crie le nom du Dieu de la bonté et attends le moment de la descente du miracle ! \n\n Grande fée du culte, élue du Dieu"
  },
  Mail_131767_Name = {
    Text = "Veuillez ne pas toucher ce @2"
  },
  Mail_131767_Sender = {Text = "Caraboo"},
  Mail_132339_Desc = {
    Text = "Cher Gardien :\nL'événement « Résurrection du Roi des Dieux · Réplique » est terminé. Les « Pensées fatiguées », « Tristesse mélancolique » et « Pensées joyeuses » restantes des Gardiens du secret seront converties au taux de 40 Billets Rose Dorée par échange. Veuillez vous rappeler de vérifier."
  },
  Mail_132339_Name = {
    Text = "Récupération de la monnaie de la renaissance du roi divin"
  },
  Mail_132339_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_132458_Desc = {
    Text = "Cher Gardien :\n        Merci pour votre soutien et votre reconnaissance envers « Veille de l'oubli ». Afin d'offrir une meilleure expérience de jeu aux Gardiens du secret à l'Université de Misargh, nous vous invitons à remplir le questionnaire d'expérience ci-dessous. En remerciement de votre coopération, nous avons préparé un « Cœur d'argent » × 200 comme récompense, que vous pourrez réclamer en complétant le questionnaire. La date limite pour remplir le questionnaire est le 17 août à 9h00, veuillez en tenir compte.\n        <SurveyLink:[Cliquez ici pour remplir]>\n        Nous écouterons attentivement les suggestions de chaque Gardien, vos retours contribueront à améliorer l'Université de Misargh !\n        — Que la Clé d'Argent éclaire ton chemin."
  },
  Mail_132458_Name = {
    Text = "Questionnaire d'enquête sur l'expérience de la version V2.5.3"
  },
  Mail_132458_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_132578_Desc = {
    Text = "Cher Gardien :\nLors de la saison « {s1} » de « Rail céleste effréné », vous avez obtenu le titre « {s2} ».\nVous recevrez les récompenses bonus suivantes. N'oubliez pas de les récupérer."
  },
  Mail_132578_Name = {
    Text = "Récompenses de saison « Rail céleste effréné »"
  },
  Mail_132578_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_132579_Desc = {
    Text = "Cher Gardien :\nLors de la saison « {s1} » de « Échecs de Phase : Pré-groupe », vous avez obtenu le titre « {s2} ».\nVous recevrez les récompenses bonus suivantes. N'oubliez pas de les récupérer."
  },
  Mail_132579_Name = {
    Text = "Récompenses de saison « Échecs de Phase : Pré-groupe »"
  },
  Mail_132579_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_132580_Desc = {
    Text = "Cher Gardien :\nLors de la saison « {s1} » de « Plongée dans l'illusion », vous avez obtenu le titre « {s2} ».\nVous recevrez les récompenses bonus suivantes. N'oubliez pas de les récupérer."
  },
  Mail_132580_Name = {
    Text = "Récompenses de saison « Plongée dans l'illusion »"
  },
  Mail_132580_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_132581_Desc = {
    Text = "Cher Gardien :\nLors de la saison « {s1} » de « Échecs de Phase : Mode de sélection de roue », vous avez obtenu le titre « {s2} ».\nVous recevrez les récompenses bonus suivantes. N'oubliez pas de les récupérer."
  },
  Mail_132581_Name = {
    Text = "Récompenses de saison « Échecs de Phase : Mode de sélection de roue »"
  },
  Mail_132581_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_132605_Desc = {
    Text = "Cui Cui Cui, Cui Cui Cui Cui Cui !\n(Gardien, joyeux poisson d'avril !)\nCui Cui Cui, Cui Cui !\n(Photo d'identité, souvenir !)\n« Empreinte de patte de loutre humide et en désordre »\n« Un tas d'empreintes floues laissées par des échecs de gouttes de cire à cacheter »\n                                                         — une empreinte de patte de loutre parfaitement correcte"
  },
  Mail_132605_Name = {
    Text = "Un tas de papier mouillé"
  },
  Mail_132605_Sender = {Text = "Cui !"},
  Mail_133276_Desc = {
    Text = "Cher Gardien :\nL'événement « La Grande Conquête : Activité Réveil Rerun » est terminé. Les « Délicieux barbecue de Léon » restants seront convertis au taux de 40 « Billet Rose Dorée » par article. N'oubliez pas de vérifier vos récompenses."
  },
  Mail_133276_Name = {
    Text = "Récupération de la monnaie du rôti de Léo"
  },
  Mail_133276_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_133703_Desc = {
    Text = "Cher Gardien :\n La version {s1} est Terminée. Les «Noyaux Éthérés» Restants des Gardiens du secret ont été automatiquement convertis au taux de 1 «Noyau Éthéré» contre 1 «Cœur Immaculé». Au total, «Cœur Immaculé» × {s2} ont été convertis. Veuillez vérifier votre réception."
  },
  Mail_133703_Name = {
    Text = "Avis de conversion du « Cœur Éthéré »"
  },
  Mail_133703_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_133704_Desc = {
    Text = "Cher Gardien :\n La version {s1} est sur le point de se terminer. Veuillez utiliser vos «Noyaux Éthérés» Restants avant la fin. À la clôture du Curriculum de cette période, les «Noyaux Éthérés» Restants des Gardiens du secret seront automatiquement convertis au taux de 1 «Noyau Éthéré» contre 1 «Cœur Immaculé»."
  },
  Mail_133704_Name = {
    Text = "Avis d'expiration du « Cœur Éthéré »"
  },
  Mail_133704_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_134024_Desc = {
    Text = "Cher Gardien :\nL'« Entraînement quotidien » a été supprimé. Les « Certificats d'agent » restants seront convertis au taux de « Billet Rose Dorée » × 10000 par certificat. N'oubliez pas de vérifier vos récompenses."
  },
  Mail_134024_Name = {
    Text = "Recyclage des Certificats d'agent"
  },
  Mail_134024_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_134067_Desc = {
    Text = "Gardien,\n\nIl y a quelque chose de spécial dont j'aimerais discuter avec vous aujourd'hui.\nJe veux simplement me promener en ville, regarder tranquillement toutes sortes de choses intéressantes, aller où bon me semble — passer une journée ordinaire.\n\nAlors je suis allée demander au Bureau des affaires académiques. Ils m'ont dit que pour des raisons de sécurité, je ne suis autorisée à quitter le campus que si vous m'accompagnez.\nIls m'ont aussi dit de ne pas effrayer les gens, et de ne pas mettre dans ma bouche tout ce que je vois quand je suis dehors. Quelle impolitesse.\nEh bien, c'est comme ça. Alors, pourrions–nous sortir nous promener ensemble ? Tous ensemble, tout le monde.\n\n...Pour une raison quelconque, il m'est venu à l'esprit que les graines de pissenlit chevaucheront un jour le vent et partiront en voyage vers là où le destin les mènera.\nPeut–être que ce sera demain, ou peut–être que ce ne sera pas avant très, très longtemps.\nEn y réfléchissant, faire plus de choses ensemble avec tout le monde tant que je le peux encore, ça ne semble pas si mal.\n\nEn tout cas, je vous attendrai devant le dortoir. S'il vous plaît !\n\nSaya"
  },
  Mail_134067_Name = {
    Text = "Flâner en ville..."
  },
  Mail_134067_Sender = {Text = "Saya"},
  Mail_134068_Desc = {
    Text = "J'ai l'impression qu'aujourd'hui est un jour spécial. Mais les contours de mes souvenirs sont encore si flous.\nSeul le nom « Saya » me rattache encore un peu à cet endroit.\n\nCe sentiment n'est pas de la solitude, ni de la tristesse—rien d'aussi vif. Si je devais lui donner un nom... ce serait probablement « le vide ».\nRien du tout. Une clarté et une transparence infinies. Un écoulement paisible du temps.\n\nSi un jour, des aigrettes de pissenlit portées par le vent venaient à se déposer, d'un blanc pur et silencieuses, dans chaque recoin de ce monde... alors peut-être pourrais-je enfin sentir que ce monde est « spécial ».\n\nLa brume grise qui enveloppe Lentini, les nuages d'un rouge ardent qui brûlent au crépuscule, le ciel que vous aviez coutume de contempler depuis la place de l'école... tout cela recouvert de pissenlits, devenu d'un blanc immaculé. Devenu une couleur qui m'appartient.\n\nAlors... si vous deviez me donner quelque chose, cela n'a pas besoin d'être un cadeau. Un simple « souvenir » suffirait.\n\nMoi, dans ce monde d'un blanc pur où fleurissent les pissenlits, j'attends simplement, en silence, l'arrivée de ce moment.\n\nQuand un jour vous lèverez à nouveau les yeux vers le ciel depuis la place,\npermettez à ce flocon duveteux et blanc effleurant le coin de votre regard de se superposer, ne serait-ce qu'un instant, à ma silhouette qui s'entretenait autrefois avec vous."
  },
  Mail_134068_Name = {
    Text = "La promesse du pissenlit..."
  },
  Mail_134068_Sender = {Text = "Saya"},
  Mail_139809_Desc = {
    Text = "Cher Gardien :\n        Merci pour votre soutien et votre reconnaissance envers [ Veille de l'oubli ]. Afin d'offrir aux Gardiens du secret une meilleure expérience de jeu à l'Université de Misargh, nous vous invitons sincèrement à remplir le questionnaire d'enquête sur l'expérience ci-dessous. En témoignage de notre gratitude pour votre coopération, nous avons préparé Cœur d'argent × 200 en récompense, qui pourra être réclamée à la fin du questionnaire. La date limite de l'enquête est le 16 mai à 9h00. Veuillez vous assurer de le remplir à temps.\n        <SurveyLink:[Cliquez ici pour remplir]>\n        Nous prendrons soigneusement en compte les suggestions de chaque Gardien, et vos retours contribueront certainement à rendre l'Université de Misargh toujours meilleure !\n        —Que la Clé d'Argent éclaire ton chemin."
  },
  Mail_139809_Name = {
    Text = "Questionnaire de retour d'expérience V2.5.0"
  },
  Mail_139809_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_139927_Desc = {
    Text = "Cher Gardien :\nL'événement « Symphonie invisible·clon » est Terminé. Vos « Chant héroïque » restants ont été convertis au taux de 40 × Billet Rose Dorée chacun. Veuillez les récupérer."
  },
  Mail_139927_Name = {
    Text = "Récolte de chant exalté"
  },
  Mail_139927_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_140084_Desc = {
    Text = "Cher Gardien :\nL'événement «Des milliers de lumières brillantes descendent·clon» est Terminé. Les «Sceau de la Richesse», «Sceau de Sang» et «Sceau de Guerre» Restants du Gardien ont été convertis au taux de «Billet Rose Dorée» × 40 par unité. Veuillez vérifier votre courrier."
  },
  Mail_140084_Name = {
    Text = "Récupération de balles"
  },
  Mail_140084_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_140478_Desc = {
    Text = "Cher Gardien du Secret :\n\nL'événement « Source d'Affection » est terminé. Veuillez trouver ci-joint les récompenses non réclamées de l'événement. N'oubliez pas de les récupérer."
  },
  Mail_140478_Name = {
    Text = "Réédition des récompenses du Flot d'engouement"
  },
  Mail_140478_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_140690_Desc = {
    Text = "Cher Gardien :\nL'événement « Jusqu'aux Dernières Neiges·clon » est terminé. Les devises d'événement « Bouton de fleur gelé », « Bouton de fleur d'argent givré » et « Bouton de soleil » restantes seront échangées au taux de « Billet Rose Dorée*40 » par unité. Veuillez les récupérer."
  },
  Mail_140690_Name = {
    Text = "Récupération de bourgeons"
  },
  Mail_140690_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_140751_Desc = {
    Text = "Cher Gardien :\nL'événement «Avant que le printemps ne fane·clon» est Terminé. Les «Poème joyeux», «poésie mélancolique» et «Poème de Regret» Restants du Gardien ont été convertis au taux de «Billet Rose Dorée» × 40 par unité. Veuillez vérifier votre courrier."
  },
  Mail_140751_Name = {
    Text = "Récupération de poèmes"
  },
  Mail_140751_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_141372_Desc = {
    Text = "Cher Gardien :\nL'événement «Ebwynnos Evermore» est Terminé. Les «Fraîche » Proie «», «Colossale » Proie «» et «Primordiale » Proie «» Restantes du Gardien ont été converties au taux de «Billet Rose Dorée» × 40 par unité. Veuillez vérifier votre courrier."
  },
  Mail_141372_Name = {
    Text = "Récupération de devises Ebwynnos Evermore"
  },
  Mail_141372_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_141470_Desc = {
    Text = "Cher Gardien :\nL'événement «Prisonnier Miroir·clon» est Terminé. Les «Livre de sens commun», «Livre de mathématiques» et «Livre de littérature» Restants du Gardien ont été convertis au taux de «Billet Rose Dorée» × 40 par unité. Veuillez vérifier votre courrier."
  },
  Mail_141470_Name = {
    Text = "Récupération de la monnaie du prisonnier miroir"
  },
  Mail_141470_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_141507_Desc = {
    Text = "Gardien : \n\n Le jour de la naissance, pour toi, cela doit être un jour important, n'est-ce pas ? \n Pour moi, le poids de chaque jour sur le fil du destin est égal. Ce sont d'autres histoires qui confèrent un sens particulier à ce jour. \n Je suis né ce jour-là, j'ai compris la prédiction ce jour-là, j'ai reçu le rouet tissant le destin ce jour-là, j'ai vu ces fils de destin complexes, ainsi que les cauchemars au bout des fils. \n Pour le tisseur de destin, ce jour est banal. Pour l'acteur sur scène, ce jour mérite d'être célébré. Et parmi toutes les identités, celle qui me réjouit le plus, c'est moi-même en tant qu'acteur. \n Gardien, aujourd'hui, les lumières du Théâtre du Destin sont toutes éteintes, il n'y a qu'une scène illuminée. Tu as mentionné que tu voulais voir davantage les destins que j'ai vécus. Et maintenant, la scène va jouer une histoire sur moi-même. \n Je ne sais pas quelle partie elle va jouer. Je vais offrir mes souvenirs à la scène, elle choisira dans ces moments intenses, le passage que tu espères le plus voir, pour le présenter sur la scène de ce soir. \n Cette histoire pourrait me faire souffrir, pourrait me mettre mal à l'aise, mais cela n'a pas d'importance, n'est-ce pas ? Je pense qu'il est agréable, parfois, de laisser le rouet tisser par lui-même et d'être un simple spectateur. \n Le seul billet d'entrée pour cette représentation est maintenant entre tes mains. Viens avec cette lettre, Gardien. Ce soir, une histoire que personne d'autre ne connaît t'attend. \n\n Arachne"
  },
  Mail_141507_Name = {
    Text = "L'histoire cachée"
  },
  Mail_141507_Sender = {Text = "Arachne"},
  Mail_141833_Desc = {
    Text = "Cher Gardien du secret :\n«Nouvelle Lune et Neige Profonde» est terminé. Les «Pommes Cramoisies», «Pommes d'Or» et «Pommes d'Amour» restantes du Gardien du secret seront converties au taux de «Billet Rose Dorée» × 40 par pomme. Veuillez penser à vérifier votre courrier."
  },
  Mail_141833_Name = {
    Text = "Récupération des Pommes"
  },
  Mail_141833_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_141957_Desc = {
    Text = "Cher Gardien :\n        Merci pour votre soutien et votre reconnaissance envers «Avant l'Aube de l'Oubli». Afin d'offrir aux Gardiens du secret une meilleure expérience de jeu à l'Université de Misargh, nous vous invitons à remplir le questionnaire d'enquête sur l'expérience ci-dessous. En guise de remerciement pour votre coopération, nous avons préparé «Cœur d'argent» × 200 comme récompense, réclamable une fois le questionnaire complété. Le questionnaire se clôture le 15 février à 9h00, veuillez le remplir dans les délais.\n        <SurveyLink:[Cliquez ici pour remplir le questionnaire]>\n        Nous écouterons attentivement les suggestions de chaque Gardien, et vos retours contribueront certainement à améliorer l'Université de Misargh !\n        — Que la Clé d'Argent éclaire ton chemin."
  },
  Mail_141957_Name = {
    Text = "Questionnaire d'enquête sur l'expérience de version V2.7.2"
  },
  Mail_141957_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_141958_Desc = {
    Text = "Cher Gardien :\n        Merci pour votre soutien et votre reconnaissance envers «Avant l'Aube de l'Oubli». Afin d'offrir aux Gardiens du secret une meilleure expérience de jeu à l'Université de Misargh, nous vous invitons à remplir le questionnaire d'enquête sur l'expérience ci-dessous. En guise de remerciement pour votre coopération, nous avons préparé «Cœur d'argent» × 200 comme récompense, réclamable une fois le questionnaire complété. Le questionnaire se clôture le 21 décembre à 9h00, veuillez le remplir dans les délais.\n        <SurveyLink:[Cliquez ici pour remplir le questionnaire]>\n        Nous écouterons attentivement les suggestions de chaque Gardien, et vos retours contribueront certainement à améliorer l'Université de Misargh !\n        — Que la Clé d'Argent éclaire ton chemin."
  },
  Mail_141958_Name = {
    Text = "Questionnaire d'enquête sur l'expérience de version V2.7.0"
  },
  Mail_141958_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_141959_Desc = {
    Text = "Cher Gardien :\n        Merci pour votre soutien et votre reconnaissance envers «Avant l'Aube de l'Oubli». Afin d'offrir aux Gardiens du secret une meilleure expérience de jeu à l'Université de Misargh, nous vous invitons à remplir le questionnaire d'enquête sur l'expérience ci-dessous. En guise de remerciement pour votre coopération, nous avons préparé «Cœur d'argent» × 200 comme récompense, réclamable une fois le questionnaire complété. Le questionnaire se clôture le 18 janvier à 9h00, veuillez le remplir dans les délais.\n        <SurveyLink:[Cliquez ici pour remplir le questionnaire]>\n        Nous écouterons attentivement les suggestions de chaque Gardien, et vos retours contribueront certainement à améliorer l'Université de Misargh !\n        — Que la Clé d'Argent éclaire ton chemin."
  },
  Mail_141959_Name = {
    Text = "Questionnaire d'enquête sur l'expérience de version V2.7.1"
  },
  Mail_141959_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_141960_Desc = {
    Text = "Cher Gardien :\n        Merci pour votre soutien et votre reconnaissance envers «Avant l'Aube de l'Oubli». Afin d'offrir aux Gardiens du secret une meilleure expérience de jeu à l'Université de Misargh, nous vous invitons à remplir le questionnaire d'enquête sur l'expérience ci-dessous. En guise de remerciement pour votre coopération, nous avons préparé «Cœur d'argent» × 200 comme récompense, réclamable une fois le questionnaire complété. Le questionnaire se clôture le 15 mars à 9h00, veuillez le remplir dans les délais.\n        <SurveyLink:[Cliquez ici pour remplir le questionnaire]>\n        Nous écouterons attentivement les suggestions de chaque Gardien, et vos retours contribueront certainement à améliorer l'Université de Misargh !\n        — Que la Clé d'Argent éclaire ton chemin."
  },
  Mail_141960_Name = {
    Text = "Questionnaire d'enquête sur l'expérience de version V2.7.3"
  },
  Mail_141960_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_141961_Desc = {
    Text = "Cher Gardien :\n        Merci pour votre soutien et votre reconnaissance envers «Avant l'Aube de l'Oubli». Afin d'offrir aux Gardiens du secret une meilleure expérience de jeu à l'Université de Misargh, nous vous invitons à remplir le questionnaire d'enquête sur l'expérience ci-dessous. En guise de remerciement pour votre coopération, nous avons préparé «Cœur d'argent» × 200 comme récompense, réclamable une fois le questionnaire complété. Le questionnaire se clôture le 12 avril à 9h00, veuillez le remplir dans les délais.\n        <SurveyLink:[Cliquez ici pour remplir le questionnaire]>\n        Nous écouterons attentivement les suggestions de chaque Gardien, et vos retours contribueront certainement à améliorer l'Université de Misargh !\n        — Que la Clé d'Argent éclaire ton chemin."
  },
  Mail_141961_Name = {
    Text = "Questionnaire d'enquête sur l'expérience de version V2.7.4"
  },
  Mail_141961_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_141962_Desc = {
    Text = "Cher Gardien :\n        Merci pour votre soutien et votre reconnaissance envers «Avant l'Aube de l'Oubli». Afin d'offrir aux Gardiens du secret une meilleure expérience de jeu à l'Université de Misargh, nous vous invitons à remplir le questionnaire d'enquête sur l'expérience ci-dessous. En guise de remerciement pour votre coopération, nous avons préparé «Cœur d'argent» × 200 comme récompense, réclamable une fois le questionnaire complété. Le questionnaire se clôture le 10 mai à 9h00, veuillez le remplir dans les délais.\n        <SurveyLink:[Cliquez ici pour remplir le questionnaire]>\n        Nous écouterons attentivement les suggestions de chaque Gardien, et vos retours contribueront certainement à améliorer l'Université de Misargh !\n        — Que la Clé d'Argent éclaire ton chemin."
  },
  Mail_141962_Name = {
    Text = "Questionnaire d'enquête sur l'expérience de version V2.7.5"
  },
  Mail_141962_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_142101_Desc = {
    Text = "Cela fait longtemps, %player% :\n\nLorsque tu recevras cette lettre, je serai probablement en train de survoler Yagreau. Chaque année, durant ce mois, mon périple de chasse me mène toujours un peu plus loin.\nRien n'est plus approprié comme musique d'anniversaire que les cris et les gémissements de ses ennemis. D'autant que j'ai préparé suffisamment de cages — tant qu'il se trouvera des imbéciles pour vénérer ces faux dieux qui n'apportent rien d'autre que la souffrance, sans aucune Rédemption, je les ferai prendre conscience de leur erreur, aux quatre coins du monde.\nParfois, lorsque ma monture traverse les nuages et que la Lune devient visible, des pensées absurdes me traversent l'esprit l'espace d'un instant.\nComme celle de savoir quand ce temps-là s'arrêtera soudainement, de manière irrévocable et forcée, tout comme la vie s'est effondrée autrefois sans le moindre signe avant-coureur.\nMais je me retrouve aussitôt à rire de moi-même. Le jour où j'y ai mis les pieds, je me suis engagé sur un chemin sans retour. Je suis certain que tu comprends ce que je veux dire, petit. Dans ce monde, personne ne se trouve dans une situation plus semblable à la mienne que toi.\nNous avons tous deux fait des choix qui n'en étaient pas vraiment, et la bonne nouvelle, c'est que nous apprécions tous deux nos choix.\nPour cette nouvelle année, il te suffit de souffler dans le sifflet de chasse que je t'ai offert, et j'apparaîtrai à tes côtés à tout moment.\nBien sûr, sauf imprévu, laisse-moi d'abord profiter pleinement de ce voyage. Le mois prochain, je t'apporterai des souvenirs et quelques nouvelles.\nJe te souhaite tout le meilleur, je te souhaite d'être heureux.\n\nTon cher «oncle»"
  },
  Mail_142101_Name = {Text = "Nouvelles"},
  Mail_142101_Sender = {
    Text = "Votre cher «Oncle»"
  },
  Mail_143935_Desc = {
    Text = "Cher Gardien du secret :\nL’événement « Texte temporaire » est terminé. Le reste de vos « Textes temporaires » sera désormais converti au taux de 40 Billets Rose Dorée par unité. Pensez à vérifier votre boîte aux lettres."
  },
  Mail_143935_Name = {
    Text = "Récupération de texte temporaire"
  },
  Mail_143935_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_145435_Desc = {
    Text = "Cher Gardien :\nL'événement « Le Jeu du Léviathan » est terminé. Les « Sacrifice Cramoisi » restants ont été convertis au taux de « Billet Rose Dorée » × 40 par article. N'oubliez pas de récupérer vos récompenses."
  },
  Mail_145435_Name = {
    Text = "Conversion du Sacrifice Cramoisi"
  },
  Mail_145435_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_145468_Desc = {
    Text = "Cher Gardien :\nL'événement « Si tout est normal·clon » est terminé. Les « Coquillages de spécialité côtière » restants ont été convertis au taux de « Billet Rose Dorée » × 40 par article. N'oubliez pas de récupérer vos récompenses."
  },
  Mail_145468_Name = {
    Text = "Recyclage des Coquillages de spécialité côtière"
  },
  Mail_145468_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_147081_Desc = {
    Text = "Les calendriers sont une invention fastidieuse. Aucun jour ne diffère d'un autre — aujourd'hui y compris.\nSelon votre calendrier, aujourd'hui est le jour de ma naissance. Bien que « naissance » ne soit guère le mot juste pour moi. Je suis un éclat arraché au chaos, une lame forgée et aiguisée au fil d'innombrables batailles. Aucun ventre ne m'a créée ; j'ai été façonnée par chaque adversaire qui a jamais croisé le fer avec moi. Et vous —\nvous êtes le plus essentiel d'entre tous.\nVos semblables chérissent des jours comme celui-ci. Festins, cadeaux, vœux — je n'en ai nul besoin.\nJ'ai seulement besoin d'un combat.\nVous avez accompli des choses remarquables ces derniers jours. Mais je sais que ce que vous avez montré est loin de vos limites.\nAu crépuscule aujourd'hui, au terrain d'entraînement. Apportez votre arme ; je vous attendrai. Oubliez victoire ou défaite, vie ou mort. L'affrontement sans réserve de nos lames est le seul cadeau que je désire.\nMontrez-moi de quoi un fragment de @4 est véritablement capable.\nJe pense que vous me surprendrez, mon « adversaire »."
  },
  Mail_147081_Name = {
    Text = "Ma Seule Attente"
  },
  Mail_147081_Sender = {
    Text = "Lotan : Cétarque"
  },
  Mail_147535_Desc = {
    Text = "Cher gardien du secret :\nL'événement « Texte temporaire » est terminé. Les « Textes temporaires » restants seront échangés contre « Billet Rose Dorée » × 40 pour chaque unité. Veuillez noter."
  },
  Mail_147535_Name = {
    Text = "Récupération de texte temporaire"
  },
  Mail_147535_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_147798_Desc = {
    Text = "Cher Gardien du secret :\n        Dans la mise à jour V2.6.0, nous avons corrigé le problème des récompenses cachées manquantes dans la Mission d'enquête Oubli H7-6. Étant donné que vous aviez déjà terminé H7-6 avant la correction, nous vous envoyons directement les récompenses cachées manquantes. Veuillez vérifier votre courrier."
  },
  Mail_147798_Name = {
    Text = "Renvoi des récompenses cachées de H7-6"
  },
  Mail_147798_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_147875_Desc = {
    Text = "Cher Gardien du secret :\n        Dans la mise à jour V2.6.0, nous avons corrigé le problème des récompenses cachées manquantes dans la Mission d'enquête Oubli H7-9. Étant donné que vous aviez déjà terminé H7-9 avant la correction, nous vous envoyons directement les récompenses cachées manquantes. Veuillez vérifier votre courrier."
  },
  Mail_147875_Name = {
    Text = "Renvoi des récompenses cachées de H7-9"
  },
  Mail_147875_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_148080_Desc = {
    Text = "Cher Gardien du secret :\n        Dans la mise à jour V2.6.0, nous avons amélioré les récompenses des «Spécifications de la chambre élégante». Pour les Gardiens du secret ayant déjà réclamé toutes les récompenses supplémentaires avant la mise à jour, nous vous enverrons les récompenses correspondantes. Veuillez vérifier votre courrier."
  },
  Mail_148080_Name = {
    Text = "Renvoi des récompenses de Spécifications de la chambre élégante"
  },
  Mail_148080_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_148081_Desc = {
    Text = "Cher Gardien du secret :\n        Dans la mise à jour V2.6.0, nous avons amélioré les récompenses du «Niveau de Plongée en eaux profondes». Pour les Gardiens du secret ayant déjà réclamé toutes les récompenses supplémentaires avant la mise à jour, nous vous enverrons les récompenses correspondantes. Veuillez vérifier votre courrier."
  },
  Mail_148081_Name = {
    Text = "Renvoi des récompenses de Niveau de Plongée en eaux profondes"
  },
  Mail_148081_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_148082_Desc = {
    Text = "Cher Gardien du secret :\n        Dans la mise à jour V2.6.0, nous avons amélioré les récompenses du «Niveau de Sélection de roue». Pour les Gardiens du secret ayant déjà réclamé toutes les récompenses supplémentaires avant la mise à jour, nous vous enverrons les récompenses correspondantes. Veuillez vérifier votre courrier."
  },
  Mail_148082_Name = {
    Text = "Renvoi des récompenses de Niveau de Sélection de roue"
  },
  Mail_148082_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_148083_Desc = {
    Text = "Cher Gardien du secret :\n        Dans la mise à jour V2.6.0, nous avons amélioré les récompenses du «Niveau de Pré-groupe». Pour les Gardiens du secret ayant déjà réclamé toutes les récompenses supplémentaires avant la mise à jour, nous vous enverrons les récompenses correspondantes. Veuillez vérifier votre courrier."
  },
  Mail_148083_Name = {
    Text = "Renvoi des récompenses de Niveau de Pré-groupe"
  },
  Mail_148083_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_148476_Desc = {
    Text = "Cher Gardien du secret :\n        Les récompenses obtenues par achat dans «{s1}» n'ont pas encore été réclamées. Nous vous les envoyons en pièce jointe par courrier. Pensez à libérer de l'espace dans votre sac avant de les récupérer."
  },
  Mail_148476_Name = {
    Text = "Récompense non réclamée de «{s1}»"
  },
  Mail_148476_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_148477_Desc = {
    Text = "Cher Gardien du secret :\n        Les récompenses obtenues dans «{s1}» n'ont pas encore été réclamées. Nous vous les envoyons en pièce jointe par courrier. Pensez à libérer de l'espace dans votre sac avant de les récupérer."
  },
  Mail_148477_Name = {
    Text = "Récompense non réclamée de «{s1}»"
  },
  Mail_148477_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_148478_Desc = {
    Text = "Cher Gardien du secret :\n        Les récompenses obtenues dans le «Curriculum - Sujet avancé» de la période {s1} n'ont pas encore été réclamées. Nous vous les envoyons en pièce jointe par courrier. Pensez à libérer de l'espace dans votre sac avant de les récupérer."
  },
  Mail_148478_Name = {
    Text = "Renvoi des récompenses non réclamées du Sujet avancé de la période {s1}"
  },
  Mail_148478_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_148514_Desc = {
    Text = "Cher Gardien du secret :\n        Dans la mise à jour de la version V1.4.3.5, nous avons ajouté le niveau «Nouveau roi» dans «Monde des Rêves Étranges : Profanation». Certains Gardiens du secret, n'ayant pas été informés de cette mise à jour en temps voulu, ont cru à tort avoir entièrement terminé «Monde des Rêves Étranges : Profanation».\n        À cet effet, dans la mise à jour de la version V2.6.2, nous avons rattrapé la progression du niveau «Nouveau roi» pour les Gardiens du secret ayant déjà terminé les niveaux suivant «Nouveau roi» avant la mise à jour, et nous vous envoyons simultanément les récompenses de première complétion correspondantes. Veuillez vérifier votre courrier."
  },
  Mail_148514_Name = {
    Text = "Rattrapage de progression «Profanation»"
  },
  Mail_148514_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_148515_Desc = {
    Text = "Cher Gardien du secret :\n\nTa-da~ Surpris(e) ? C'est le premier anniversaire de cette fée sur Mizag, alors —\nFigure-toi ! Pas le moindre e-mail promotionnel, pas d'Invitation à la messe, pas même une Prédiction de fin du monde~\nMais ne soyez pas déçu(e), cette fée a bien sûr préparé quelque chose de plus précieux et de meilleur pour ses fidèles les plus spéciaux.\nEn tant que fée marraine Omnisciente et omnipotente, il va de soi que j'anticipe les doutes et les méfiances légitimes — même si cela me cause un léger chagrin. Cependant, pour répandre les bienfaits de notre ordre, un petit Sacrifice est toujours inévitable.\nAlors, prenez du recul et essayez donc — vous n'avez rien à perdre, et si c'était vrai ? N'est-ce pas ?\nC'est une opportunité qui ne se présente qu'une fois par an, à ne manquer sous aucun prétexte~\nSans aucun Sacrifice, sans promesse ni échange, il vous suffit de partager un doux thé de l'après-midi avec la fée marraine pour découvrir combien de sentiments sincères sont enfouis sous la glace et la neige.\nN'est-ce pas là une proposition des plus alléchantes ?\nNote : Veuillez vous munir d'au moins 10, 100, 1000 Léofang pour régler l'addition — plus vous en avez, mieux c'est.\n\nVous Attendant dans ce café que nous connaissons tous,\nCaraboo"
  },
  Mail_148515_Name = {
    Text = "☆☆☆Super E-mail de Bienfaits☆☆☆"
  },
  Mail_148515_Sender = {Text = "Caraboo"},
  Mail_148959_Desc = {
    Text = "Cher Gardien du secret :\nL'événement «Quand la gloire s'estompe» a pris fin. Les Médailles d'antan restantes ont été converties au taux de «Billet Rose Dorée» × 40 chacune. N'oubliez pas de récupérer vos récompenses."
  },
  Mail_148959_Name = {
    Text = "Conversion des Médailles d'antan"
  },
  Mail_148959_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_149949_Desc = {
    Text = "Cette lettre a circulé dix mille fois à travers les royaumes des vivants et des morts. NE LA SUPPRIMEZ PAS !\n\nLa quinzième nuit du septième mois, la porte des fantômes s'ouvre en grand, le vent froid se lève, et les âmes errantes rentrent chez elles.\nJe suis ███ de la ville de Hu dans l'antique Empire de Panlong — Yizhi Yè, artisan Zhizha, plieur d'effigies en papier et d'offrandes funèbres pour les défunts, à votre service !\n\nPar le décret du Festival des Fantômes de Zhongyuan, portant le talisman-écrit d'invocation des âmes, je vous impose cette malédiction ce soir. Quiconque pose les yeux sur ces mots : votre âme sera inscrite dans le registre, votre nom est déjà couché sur le grand livre.\n\nEt si elle n'est pas transmise à cinquante âmes du monde des vivants avant l'Heure de Zi, quand la nuit bascule vers minuit, vous subirez très certainement —\n\n...vos documents se corrompront une seconde avant d'être sauvegardés...\n...votre thé boba manquera à jamais de trois perles...\n...votre Communiquant Cœur d'argent restera à 1% de batterie pour l'éternité — vous aurez beau le charger, il ne se remplira jamais...\n\nSoyez sage et faites ce qu'on vous dit : la malédiction se dissoudra d'elle-même, le talisman se consumera en cendres, aucun esprit vengeur ne suivra vos pas, et votre lampe de vie brûlera encore et encore.\n\nFAITES-LA SUIVRE !! MAINTENANT !!!"
  },
  Mail_149949_Name = {
    Text = "SUPPRIME CECI, ET TU VERRAS..."
  },
  Mail_149949_Sender = {Text = "Yizhi Yè"},
  Mail_149985_Desc = {
    Text = "Mon Seigneur :\n\nJe vous écris à l'improviste, en espérant ne pas vous importuner. Mais certaines pensées ne peuvent être confiées qu'à vous seul.\nCette nuit, j'ai fait un rêve comme je n'en avais plus fait depuis longtemps. Je me retrouvais dans ma demeure d'autrefois. Tout m'était si familier : la main douce et généreuse de mon père, les chansons rustiques que fredonnait la servante en Nettoyant, et ce petit cheval blanc qui m'appartenait… Je croyais avoir laissé tout cela s'enliser dans les marécages de ma mémoire, et pourtant, les retrouver en songe m'a réchauffé le cœur tout autant qu'avant.\nÀ mon réveil, j'ai aperçu par la fenêtre des maîtres et des élèves de Mizag qui bavardaient en passant, dans une quiétude si douce que, l'espace d'un instant, cette scène ne me semblait guère différente de celle de mon rêve. J'ai également remarqué que la présence invisible qui me hante était étrangement silencieuse depuis ce matin. Se pourrait-il que le jour de son anniversaire apporte véritablement un peu de chance ?\nS'il en est ainsi, peut-être puis-je me permettre d'être un peu cupide aujourd'hui…\nJe sais que les gens aiment formuler des vœux le jour de leur anniversaire, comme une promesse faite à l'année à venir. Il y a longtemps que je n'ose plus espérer recevoir les vœux de qui que ce soit, mais il est une chose que je souhaite véritablement obtenir.\nTout comme vous m'avez accordé votre confiance, je ne vous dissimulerai rien, aussi permettez-moi de vous confier ce vœu :\nSi vous avez une mission à confier la prochaine fois, je vous demande de me nommer comme Garde et de m'autoriser à vous accompagner.\nQuoi qu'il arrive, je souhaite pouvoir toujours être le premier à me dresser devant vous dans les moments où vous avez le plus besoin d'aide, et devenir votre Bouclier le plus solide.\nTel est le vœu que je formule pour cette année.\n\nOgier"
  },
  Mail_149985_Name = {
    Text = "Vœu d'anniversaire…"
  },
  Mail_149985_Sender = {
    Text = "Origine : Ogier"
  },
  Mail_151333_Desc = {
    Text = "Cher Gardien du secret :\nL’événement « Pas de bonbons, pas de paix ! : Activité Réveil Rerun » est terminé. Les objets de loterie restants, les « Bonbons au potiron au goût étrange », seront convertis à raison de « 60 dons d’Élixir de Cœur d’argent » par objet. Veuillez vérifier vos récompenses, Gardien du secret."
  },
  Mail_151333_Name = {
    Text = "Récupération de bonbons au potiron au goût étrange"
  },
  Mail_151333_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_151486_Desc = {
    Text = "Cher gardien du secret :\nL'événement « Cérémonie des Profondeurs·clon » est terminé. Les « Larmes du Sacrificateur », « Sang du sacrificateur » et « Moelle du sacrificateur » restants seront échangés au taux de « Billet Rose Dorée » × 40 par unité. Veuillez vérifier."
  },
  Mail_151486_Name = {
    Text = "Récupération de la monnaie des activités du sacrifice abyssal"
  },
  Mail_151486_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_151908_Desc = {
    Text = "Cher Gardien du secret :\n« Et il n’en resta aucun » est terminé. Les jetons du crapaud sinistre, les jetons du crapaud pâle et les jetons de la belle crapaude qui vous restent seront convertis à raison de 40 « Billet Rose Dorée » par jeton. Veuillez bien vérifier la réception."
  },
  Mail_151908_Name = {
    Text = "Récupération des jetons crapaud"
  },
  Mail_151908_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_152217_Desc = {
    Text = "Mon très cher Petit Jasmin,\nLa pleine lune est de retour. Dans ma terre natale, aucune autre lune de l'année n'est tout à fait semblable à celle-ci.\nLe peuple du Royaume de Panlong croit que la lune atteint sa plénitude cette nuit-là. Aussi loin qu'ils aient pu errer, ils entreprennent le long voyage du retour pour retrouver leur famille.\nC'était autrefois une terre véritablement merveilleuse. Ils écoutaient le vent, la pluie, chaque présage des cieux. Ils croyaient que toute chose possédait un esprit. Dans leurs contes, une pivoine en fleurs, une peinture ancienne devenue immortelle, un serpent ayant vécu des dizaines de milliers d'années traversaient l'immensité séparant le ciel et la terre pour venir leur murmurer des mots d'amour.\nLes gens de Panlong n'auraient jamais accepté de ne pouvoir retrouver leur bien-aimé. Ils fouilleraient les cieux les plus hauts et les enfers les plus profonds ; ils chercheraient l'immortalité ou la renaissance ; ils deviendraient papillons, couples de canards mandarins ou arbres s'enlaçant lentement pour ne former qu'un — ils feraient tout pour rester ensemble à jamais.\nAutrefois, je ne parvenais pas vraiment à comprendre une telle ardeur — <Italic:Si éclatante est la lune... pourtant, même au plus plein de sa rondeur, elle doit décliner.>\nCe qu'il y a de plus beau avec la lune, c'est qu'au sommet de sa plénitude, elle est déjà sur le point de décroître. Sans séparation, il n'y aurait aucune joie dans les retrouvailles. C'est la longue douleur de la distance qui rend ces brefs instants passés ensemble si doux.\nNouveaux amants ou anciens — les gens finissent tous par se ressembler de manière si lassante.\nSans souffrance, qu'est-ce qui rendrait l'amour si précieux ?\nEt pourtant, ce que je souhaite à présent, c'est... <Italic:Si éclatante est la lune... tout comme elle brillait à cette même époque l'année dernière.>\nAmants, famille, amis très chers — dans le Royaume de Panlong, nous mettons un point d'honneur à ne jamais nous séparer de ceux que nous aimons, vie après vie, pour toute l'éternité. C'est tout simplement ainsi que nous sommes.\nJ'ai donc pris ma plume pour t'écrire cette bénédiction. Quant à ce que je souhaite exactement...\nHihi...\nPetit Jasmin, tu as toujours été le plus perspicace de tous. Tu sauras sûrement lire entre les lignes ?\nMais ne t'en fais pas. Nul besoin de déranger la myriade de dieux et de bouddhas de l'Orient, ou quel que soit le sauveur que vous ayez en Occident. Je veillerai moi-même à ce que mon Petit Jasmin et moi ne soyons jamais séparés, dans cette vie et dans toutes celles à venir.\nP.-S.\nLes pâtisseries de ces contrées étrangères ont toujours un goût un peu étrange. Ce soir, dans le Non Rêve, j'apporterai à mon Petit Jasmin des douceurs... un peu plus intéressantes.\n« Mille Éventails »"
  },
  Mail_152217_Name = {
    Text = "En ce jour de fête"
  },
  Mail_152217_Sender = {
    Text = "« Mille Éventails »"
  },
  Mail_152221_Desc = {
    Text = "Des bonbons, des bonbons, des bonbons, des bonbons, des bonbons !\nBloup～ Aujourd'hui, c'est la Toussaint ! Des bonbons ! Donnes-en à Aurita !\nDes bonbons ou un sort～ Bloup bloup～\nVite, vite, donne tout ce qui est sucré à Aurita～\nSinon Aurita va faire des bulles à côté de toi tout le temps : bloup bloup bloup bloup—\nS'il te plaît, s'il te plaît, s'il te plaîîîît～"
  },
  Mail_152221_Name = {
    Text = "Des bonbons ou... ou..."
  },
  Mail_152221_Sender = {Text = "Aurita"},
  Mail_152222_Desc = {
    Text = "Aujourd'hui, c'est la Fête de Solstice.\nJe sais qu'en ce jour, vous autres mortels avez coutume de vous réunir avec vos proches autour du feu, partageant soupe chaude et desserts.\nQuel tableau attendrissant ! J'en serais presque émue...\nHélas, étant donné que mes précédents époux ont tous connu une fin tragique, une telle chaleur m'est quelque peu difficile d'accès.\nC'est pourquoi je t'adresse une solennelle Invitation à te rendre dans mon château pour célébrer la Fête de Solstice en ma compagnie.\nQuant à savoir si honorer mon rendez-vous te ferait négliger d'autres amis... pas d'inquiétude ! J'ai déjà ordonné qu'on « invite » également Ramona, William et les autres, et ils sont à présent convenablement installés dans la salle de banquet.\nS'ils en sont ravis ou non... Ha, un détail insignifiant, inutile de s'y attarder.\nLe vin est chaud, les mets sont prêts, il reste quarante-cinq minutes avant le début du festin.\nQuarante-quatre minutes.\nÊtre en retard serait d'une grande impolitesse."
  },
  Mail_152222_Name = {
    Text = "Une mystérieuse Invitation…"
  },
  Mail_152222_Sender = {Text = "Wanda"},
  Mail_152323_Desc = {
    Text = "Les calendriers sont une invention fastidieuse. Aucun jour n'est différent d'un autre—y compris aujourd'hui.\nSelon votre calendrier, c'est aujourd'hui le jour où je suis né. Bien que le terme « naître » ne convienne guère à mon cas. Je suis un éclat arraché au chaos, une lame forgée et affûtée au fil d'innombrables batailles. Aucun ventre ne m'a porté ; j'ai été façonné par chaque adversaire qui a un jour croisé le fer avec moi. Et vous—\nvous êtes le plus essentiel d'entre eux.\nVotre espèce chérit ce genre de journées. Festins, cadeaux, vœux bienveillants—je n'ai besoin de rien de tout cela.\nJe n'ai besoin que d'un combat.\nVous avez accompli des exploits remarquables ces derniers temps. Mais je sais que ce que vous avez montré est loin d'être votre limite.\nCe soir, au crépuscule, sur le terrain d'entraînement. Prenez votre arme ; je vous attendrai. Oubliez victoire et défaite, vie et mort. Le choc sans retenue de nos lames est le seul présent que je désire.\nMontrez-moi ce dont un fragment de @4 est réellement capable.\nJe pense que vous saurez me surprendre, mon « adversaire »."
  },
  Mail_152323_Name = {
    Text = "Ma seule attente"
  },
  Mail_152323_Sender = {Text = "Viviane"},
  Mail_152324_Desc = {
    Text = "Gardien du secret :\n\nIl y a bien longtemps, ce jour-là chaque année, tout le duché organisait des célébrations pour fêter le jour de la princesse. Alors que je n'étais qu'une enfant, assise tout en haut d'un char immense, j'écoutais les acclamations de mes sujets. Leurs paroles débordaient d'une affection ardente et d'éloges extravagants à mon égard, dont beaucoup ne correspondaient guère à la toute jeune enfant que j'étais.\nÀ cette époque, j'en ressentais même une certaine lassitude, lasse de répondre à tant de flatteries, lasse de me plier aux attentes que tout le duché plaçait en sa princesse.\nEn y repensant aujourd'hui, j'étais si arrogante alors, allant jusqu'à croire que cet amour sans raison m'était naturellement et indéfectiblement acquis.\nJusqu'à ce que la rumeur de la malédiction de la princesse sorcière se répande dans tout le duché : l'amour s'est mué en Peur, les louanges sont devenues des imprécations, puis la guerre et la mort ont réduit le duché en un champ de ruines calcinées.\nC'est alors que j'ai compris que tout cela ne m'était nullement dû par nature, mais découlait de la bienveillance encore vive du peuple.\nPar conséquent, la cérémonie d'anniversaire que tout le monde à Mizag a préparée pour moi, en recréant ces instants de mes souvenirs, est elle aussi une manifestation de cette bienveillance.\nSi possible, j'espère que vous pourrez vous joindre à ce défilé de bienveillance. Car un tel instant, plongé dans un moment de Plaisir, ne se reproduira plus jamais si on le laisse passer.\n\nVivian"
  },
  Mail_152324_Name = {
    Text = "Défilé…"
  },
  Mail_152324_Sender = {Text = "Viviane"},
  Mail_153045_Desc = {
    Text = "Cher Gardien du secret :\nL'événement «Face sombre de la toile·clon» a pris fin. Les «Teinture du réel», «Teinture des rêves» et «Teinture de folie» restantes seront converties au taux de «Billet Rose Dorée* 40» par objet. N'oubliez pas de récupérer vos récompenses."
  },
  Mail_153045_Name = {
    Text = "Récupération de colorants"
  },
  Mail_153045_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_153913_Desc = {
    Text = "Cher Gardien du secret :\nL’événement « Texte temporaire » est terminé. Le reste de vos « Textes temporaires » sera désormais converti au taux de 40 Billets Rose Dorée par unité. Pensez à vérifier votre boîte aux lettres."
  },
  Mail_153913_Name = {
    Text = "Récupération de texte temporaire"
  },
  Mail_153913_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_18019_Desc = {
    Text = "Cher Gardien du secret,\nLe système a détecté une demande de remboursement sur le compte actuel. L'équipe de production a déduit la monnaie virtuelle correspondant à votre commande de remboursement le {s1}. Si le solde devient négatif après la déduction, il devra être rétabli à un montant positif avant de pouvoir être utilisé normalement.\nSi vous avez des questions, veuillez contacter le service client."
  },
  Mail_18019_Name = {
    Text = "Notification de traitement de remboursement"
  },
  Mail_18019_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_18020_Desc = {
    Text = "Bonjour, Gardien du Secret, les récompenses obtenues dans {s1} sont envoyées en pièce jointe car votre sac est plein. Veuillez les récupérer après avoir libéré de l'espace"
  },
  Mail_18020_Name = {
    Text = "Récompense non réclamée"
  },
  Mail_18020_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_18021_Desc = {
    Text = "Cher Gardien,\nL'événement Registre des sujets en cours se terminera le {s1} [GMT+8]. Les récompenses liées à ce Registre des sujets ne seront plus disponibles après la fin de l'événement. Veuillez vous assurer de récupérer vos récompenses avant la fin de l'événement."
  },
  Mail_18021_Name = {
    Text = "Notification de récupération de la récompense d'entraînement"
  },
  Mail_18021_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_18029_Desc = {
    Text = "Salut, gardien, voici les récompenses que tu as obtenues pour ta place dans le classement lors de la plongée fantomale"
  },
  Mail_18029_Name = {
    Text = "Récompenses de Plongée fantomale"
  },
  Mail_18029_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_18031_Desc = {
    Text = "Cher gardien :\n\nLe chemin est long et semé d'embûches, en ces temps difficiles, nous avons besoin de nous aider mutuellement pour avancer.\nJe joins avec cette lettre un supplément de menophin approuvé aujourd'hui, merci de l'accepter.\nQue la clé en argent guide notre chemin.\nPS : Cette fois, l'approvisionnement spécial est entièrement distribué. Merci pour votre dur labeur et votre effort.\n\nComité des affaires générales de Mythag"
  },
  Mail_18031_Name = {
    Text = "Distribution de ravitaillement en fourreau"
  },
  Mail_18031_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_18034_Desc = {
    Text = "Salut, gardien, tu n'as pas réclamé les récompenses accumulées lors de la plongée fantomale, elles te sont envoyées en pièce jointe par email"
  },
  Mail_18034_Name = {
    Text = "Récompenses cumulées non réclamées en Plongée fantomale"
  },
  Mail_18034_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_18035_Desc = {
    Text = "Cher gardien :\n\nLe chemin est long et semé d'embûches, en ces temps difficiles, nous avons besoin de nous aider mutuellement pour avancer.\nJe joins avec cette lettre un supplément de menophin approuvé aujourd'hui, merci de l'accepter.\nQue la clé en argent guide notre chemin.\nPS : Votre approvisionnement spécial reste valable pour encore {s1} jours, veuillez planifier raisonnablement votre temps d'investigation.\n\nComité des affaires générales de Mythag"
  },
  Mail_18035_Name = {
    Text = "Distribution de ravitaillement en fourreau"
  },
  Mail_18035_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_20231_Desc = {
    Text = "Cher gardien, la nouvelle saison de traphase a commencé, votre rang a été réinitialisé de {s1} à {s2}. Les récompenses de rang de la nouvelle saison ont été réinitialisées, vous pouvez obtenir plus d'honneurs et de récompenses en améliorant votre rang ! {s3}\n{s4}"
  },
  Mail_20231_Name = {
    Text = "Mail de saison de Traphase"
  },
  Mail_20231_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_21453_Desc = {
    Text = "Cher gardien :\n\nJe m'excuse de vous déranger, comment allez-vous récemment ?\nJe suis désolé de vous déranger en ces temps occupés. Jenkin et les autres m'ont préparé une petite fête d'anniversaire. J'y ai réfléchi longtemps et j'ai décidé de vous envoyer cette invitation moi-même.\nLa plupart des orphelins recueillis par l'atelier ne se souviennent pas de leur date de naissance. Mlle Sarah a donc fixé le jour où nous sommes arrivés à l'orphelinat comme notre anniversaire. Mais je suis différent, Mlle Sarah dit que j'ai été abandonné une nuit d'hiver extrêmement froide devant la porte d'un hospice, et elle voulait que ma vie ne soit plus glaciale et pâle, elle a donc choisi un jour chaleureux pour être mon anniversaire. Alors, c'est un jour à moi, entouré d'attention et d'affection. C'est un jour important pour moi, j'espère que le gardien pourra aussi venir le passer avec moi, c'est mon petit souhait. Bien sûr, si cela ne peut être exaucé, ce n'est pas grave, car le gardien a beaucoup de choses à gérer, Aigis le sait.\nSi cette invitation vous a causé le moindre trouble, veuillez me le faire savoir et accepter mes sincères excuses. Mais si, par hasard, vous pouvez vraiment trouver le temps, vous êtes également très, très bienvenu à participer à leurs folies, cela pourrait, peut-être, être très amusant, après tout, c'est Jenkin qui l'a préparé.\n\nAigis"
  },
  Mail_21453_Name = {
    Text = "Désolé de vous déranger"
  },
  Mail_21453_Sender = {Text = "Aigis"},
  Mail_21454_Desc = {
    Text = "Eh :\n Je ne comprends toujours pas pourquoi le jour de ma naissance vaut la peine d'être célébré. Pourquoi tant de préparatifs ?\n L'année dernière à la même époque, un élève est venu me demander ma date d'anniversaire. C'est à mourir de rire, à l'époque de ma naissance, il n'y avait pas encore de notion de temps sur cette planète, sans parler des anniversaires. Mais je n'ai pas pu résister à son insistance, donc je lui ai dit « c'est au moment où le jour et la nuit se rencontrent », je ne sais pas comment elle a fini par le comprendre.\n J'écris cette lettre pour te rappeler de ramasser les fleurs devant ma porte ce soir après minuit, ça sent trop fort !\n\n Lotan"
  },
  Mail_21454_Name = {Text = "Ces fleurs"},
  Mail_21454_Sender = {Text = "Lotan"},
  Mail_21455_Desc = {
    Text = "Erica a apporté une grande quantité de café aujourd'hui, disant que c'était mon cadeau d'anniversaire, et a mentionné que c'était les rations pour toute l'année. <Del: Mais es-tu volontaire ? Si non>\n Si c'était un tour de Poupée ou de qui que ce soit, bien que je n'en sois pas ravi, je pourrais te le... rendre. Après tout, c'est du café ! Si je m'en passe de deux tasses, je suis épuisé. Un an sans en boire ? Tu ne crains pas de dormir comme Tulu. Ce n'est pas que ce soit mauvais, mais... des choses noires apparaîtront la nuit... Quoi qu'il en soit, si tu en as besoin, tu peux toujours ramener le café, bien sûr, si tu le laisses ici, <Del: je aussi, alors> je pense que je serais très heureux. Ainsi, je pourrais enfin réaliser cet expérience que je veux faire : extraire la caféine et la concentrer en un agent pouvant être absorbé par la peau, pour rester éveillé, toujours...  \n\n\n\n En espérant vraiment réaliser cette expérience, Bigorneau"
  },
  Mail_21455_Name = {Text = "Café"},
  Mail_21455_Sender = {Text = "Winkle"},
  Mail_21456_Desc = {
    Text = "Anniversaire ?\nPour être honnête, mon anniversaire n'est pas un bon jour. Des centaines de vies innocentes meurent ce jour-là, juste pour que je puisse « naître », puis tuer plus de gens.\nDonc, il n'y a rien à célébrer ce jour-là. Mais je comprends que vous, les humains, tenez beaucoup à la « notion de rituel », et comme j'ai un peu d'argent — ne t'inquiète pas, c'est de l'argent que j'ai gagné à la sueur de mon front au club de truite, rien de légal.\nPrends cet argent, achète-toi un cadeau, et considère ça comme une célébration de mon anniversaire.\n\nuvhash"
  },
  Mail_21456_Name = {
    Text = "Anniversaire"
  },
  Mail_21456_Sender = {Text = "Uvhash"},
  Mail_21457_Desc = {
    Text = "Gardien :\n\nY a-t-il une coutume de célébration d'anniversaire dans le domaine de Mythag ? \nMon pays que je me rappelle... chaque année, une grande cérémonie est organisée pour célébrer la naissance du roi. \nAvec le temps, la signification spéciale de « anniversaire » a été attribuée à tout le monde. \nDans un lointain passé, à chaque anniversaire, collègues et amis parcouraient de longues distances pour venir à mes côtés. \nCe sentiment d'être entouré par des êtres chers... cette chaleur comme être étreint par le soleil... c'est peut-être la raison pour laquelle je ne peux pas me détacher du passé. \nAh... je m'égare, ai-je interrompu votre travail ? \nJ'ai préparé quelques collations d'antan, que j'aimerais partager avec vous. \nSi vous êtes comme, venez me voir après le dîner. \n\nFaros"
  },
  Mail_21457_Name = {
    Text = "Lumière immortelle"
  },
  Mail_21457_Sender = {Text = "Faros"},
  Mail_21458_Desc = {
    Text = "Aujourd'hui est effectivement un jour mémorable : ce jour-là, le grand maître Goliath, roi des géants, est venu au monde ; ce jour-là, les océans tremblent et les étoiles pâlissent.\nJ'ai entendu dire qu'il n'est pas permis de faire du gaspillage sur le campus, alors faisons ma fête d'anniversaire selon l'ancienne norme, soit un dixième de l'habitude - dix porcelets rôtis, une centaine de brochettes de poulpe grillé et un groupe capable de jouer des ballades de Goliath, et oui, il me faura aussi une douzaine de danseuses...\nQuoi, tout cela n'est pas autorisé ?\nAlors juste des danseuses...Quatre ou cinq suffiraient.\nQuoi, ça aussi ce n'est pas permis ?!\nUne si piètre norme ne convient pas à ma stature. Je déclare maintenant que le plan de banquet est annulé !\n\nGoliath"
  },
  Mail_21458_Name = {
    Text = "Plan du dîner"
  },
  Mail_21458_Sender = {Text = "Goliath"},
  Mail_21459_Desc = {
    Text = "Gardien——\n\nAujourd'hui, pendant l'entraînement de mémoire chez Madame Sylvia, elle m'a demandé ma date d'anniversaire. Tu sais aussi que je peux oublier une clé à molette que je viens de poser, alors comment pourrais-je me souvenir de ma date d'anniversaire ! Plus grave encore, c'est une chose que moi seul connais, moi ! Cet anniversaire, c'est comme s'il n'existait pas. \n\nMais le prêtre Salvador a dit que la date exacte n'est pas importante, ce qui compte, c'est ce que je célèbre chaque jour, alors j'ai décidé que c'est mon anniversaire aujourd'hui ! J'ai déjà convenu avec quelqu'un (j'ai oublié qui c'est, ça ne devrait pas être toi, n'est-ce pas, Gardien ?) de faire la fête devant la cantine, tu dois absolument venir ! \n\n\n\nJe vais me souvenir de cette date d'anniversaire, Nautila.\n\n\n\nUn mot envoyé avec la lettre :\n\nL'enfant a écrit la lettre puis est parti en trombe, laissant la lettre et quelques cadeaux qu'il disait vouloir te donner sur la table. \nJ'ai tout mis dans l'enveloppe, j'attends de te voir ce soir à la fête. Ne t'inquiète pas, je lui rappellerai de se présenter ce soir. \n\n——Sylvia"
  },
  Mail_21459_Name = {
    Text = "Mon anniversaire décidé !"
  },
  Mail_21459_Sender = {Text = "Nautila"},
  Mail_21460_Desc = {
    Text = "Petit, \n\nIl n'y a ni étoiles ni lunes dans la Mer des Principes, ni de saisons. Par conséquent, mon anniversaire devrait être enregistré comme [Unknown].\nCependant, aujourd'hui est en effet un jour important, après tout, cette apparence est héritée d'une humaine qui avait un [ Vœu ]. Elle aimait les rassemblements animés, alors elle a ouvert cette petite boutique, mais à cause de ses enquêtes, son anniversaire n'était souvent partagé qu'avec moi. Pour réaliser son dernier vœu, la Boutique du Malheur organisera un dîner aux chandelles aujourd'hui, invitant sincèrement tous les clients fidèles à y assister.\nBien sûr, la Boutique du Malheur offrira également une petite réduction à tous les visiteurs, alors ne manquez pas cette occasion, Petit.\n\nDaffodil"
  },
  Mail_21460_Name = {
    Text = "Souhaits humains"
  },
  Mail_21460_Sender = {Text = "Daffodil"},
  Mail_21461_Desc = {
    Text = "Quand j'ai été arrachée à ma famille, ma mère adoptive... la femme du gouverneur a brisé en morceaux le tesson de poterie où étaient gravées les informations de ma naissance, pulvérisant mon passé de Tyrian. Naturellement, ma véritable date de naissance ne vaut plus la peine d'être mentionnée.\nAprès nous être séparés à Rai, j'ai réfléchi... Si je considérais la nuit où je me suis échappée de captivité et où j'ai entamé ma vengeance comme mon «anniversaire», qu'en penserais-tu ?\nBien qu'il ne soit plus nécessaire de fêter une année de plus, cela ne semble pas une mauvaise façon de se rappeler le passage du temps."
  },
  Mail_21461_Name = {
    Text = "Date de naissance"
  },
  Mail_21461_Sender = {Text = "Helot"},
  Mail_21462_Desc = {
    Text = "Test, test.\nCher Gardien du Secret, bonjour. Si vous recevez cette lettre, cela signifie que votre avis est crucial pour Erica et que vous avez été sélectionné pour participer au programme annuel d'évaluation et de maintenance du module linguistique EA-L-1033 récemment installé sur l'automate Erica. Cette évaluation se présente sous forme de questions courtes et ne prendra pas beaucoup de votre temps, alors ne soyez pas nerveux ou inquiet.\nQuestion courte :\nAvez-vous compris le sens général de cette lettre ?\n\nVeuillez répondre directement sous la question courte et remettre la lettre dans l'enveloppe.\nMerci pour votre participation.\n\nErica"
  },
  Mail_21462_Name = {Text = "Test, test"},
  Mail_21462_Sender = {Text = "Erica"},
  Mail_21463_Desc = {
    Text = "Gardien :\n\nTu es l'une des rares personnes lucides dans cette école, ton regard peut percer ce corps incomplet et voir le vrai moi. \nUne personne comme toi, devrait pouvoir expliquer aux enfants : je ne suis pas une sirène, ce corps finira par plonger dans la mer et traverser les montagnes pour réaliser un corps parfait. \n...Laisse tomber, je ne vais pas te mettre en difficulté. Mais au moins aujourd'hui, ne les laisse pas jouer avec ma queue. \nCe jour est considéré comme spécial. Si tu as le temps, j'aimerais te dire quelque chose en personne. \n\nCaecus"
  },
  Mail_21463_Name = {
    Text = "Corps parfait"
  },
  Mail_21463_Sender = {Text = "Caecus"},
  Mail_21464_Desc = {
    Text = "Gardien :\n\nMon anniversaire, dans le sens commun, est le jour où mon père m'a adoptée.\nIl a toujours accordé une grande importance à ce jour, organisant chaque année un grand bal - danser en corset est plus épuisant que de manier l'épée trois mille fois.\nMais c'était son intention en tant que père, et je ne voulais pas décevoir cet amour précieux.\nMais cette année, il a enfin accepté de me laisser organiser mon propre anniversaire. Peut-être qu'à ses yeux, je ne suis plus une enfant à surveiller de près.\nAu fait, veux-tu m'accompagner au sommet du clocher ? Discuter et profiter du vent.\nOn dit que ce soir, il y aura une pleine lune.\n\nRamona"
  },
  Mail_21464_Name = {
    Text = "Pleine lune"
  },
  Mail_21464_Sender = {Text = "Ramona"},
  Mail_21465_Desc = {
    Text = "Cher(e) maître/missieur, \nOui, c'est vrai, aujourd'hui c'est l'anniversaire de Karen@1 ans (l'âge d'une dame doit rester secret) !\nPour cela, Karen a préparé une fête somptueuse incomparable et a même invité tous les petits amis qu'elle a pu inviter~ ! Bien que seuls Ogier, Aurita et Lily aient accepté de venir au final...\nMais ce n'est pas grave, là où il y a des gens, il y a de la fête, et là où il y a de la fête, il y a Karen ! Pour cela, Karen a préparé avec soin un « plat de grenouilles amélioré », des limaces au goût d'ail et une soupe de chauve-souris au curry. Le maître doit absolument venir goûter~\n\nJe me permets de vous demander discrètement, maître, vous avez préparé un cadeau pour Karen, n'est-ce pas ? N'oubliez pas qu'il doit briller !\n\nVotre humble servante, \nKaren"
  },
  Mail_21465_Name = {Text = "Cadeau"},
  Mail_21465_Sender = {Text = "Karen"},
  Mail_21466_Desc = {
    Text = "Cher <Del:Gardien> West-Whelp :\nC'est une <Del:invitation invitaten invitate>, en résumé, viens manger gratuitement du gâteau, et profiter pour célébrer mon anniversaire ! En fait, c'est aussi pour te remercier de m'avoir aidé à retrouver ma sœur, et de m'avoir amené ici, me permettant ainsi à moi et à Brun de trouver un endroit sûr où rester.\n(Tout cela, c'est Aigis qui m'a poussé à l'écrire, c'est vraiment trop mièvre. Notre relation n'a pas besoin de tout ça, pas vrai, Gardien ?)\nEn bref, ce soir, dans la cour derrière ta chambre, moi, Brun et Aigis avons préparé quelques bonnes choses, on t'attend pour les partager ensemble ! Bien sûr, c'est surtout Aigis qui s'en est chargée, ce qu'elle fait est vraiment délicieux, les cuisinières la complimentent souvent pour son talent. Tu regretteras de ne pas venir, j'te l'dis !\n\nTon vieux pote, Jenkin et Brun"
  },
  Mail_21466_Name = {
    Text = "Cher habitant de l'Ouest"
  },
  Mail_21466_Sender = {Text = "Jenkin"},
  Mail_21467_Desc = {
    Text = "Gardien du Secret : \n\nAlors que les humains vivaient encore dans le royaume des dieux, nous exprimions déjà nos émotions par la danse — tournoyant de joie, avançant dans la tristesse... Certains disent que l'histoire de la danse est aussi longue que celle de l'humanité, elle a été témoin de notre gloire comme de notre déclin.\n\nJ'ai déjà dit que je ne danserais plus, mais... je suis né pour danser. Alors, rien qu'aujourd'hui, acceptez-vous de danser avec moi ? Plongez avec moi, ressentez les battements les plus profonds du Corps.\n\nJe vous attends dans la salle de danse.\n\n\n\nLiz"
  },
  Mail_21467_Name = {
    Text = "Invitation à danser"
  },
  Mail_21467_Sender = {Text = "Liz"},
  Mail_21468_Desc = {
    Text = "Gardien respecté : \n\n Avant que je ne devienne un Réveilleur, mes anniversaires se déroulaient toujours de la même façon : mes camarades de combat et moi-même rapportions discrètement de l’alcool depuis l’extérieur du camp militaire, puis nous fêtions cela en cachette dans la tente où étaient entreposées les fournitures, accompagnés de notre pain noir de ration. Avant que les officiers ne découvrent tout, nous jetions les bouteilles dans les buissons à l’extérieur.\n\nMais Mythag n’est pas une armée, ici, nous pouvons nous laisser aller à nos envies. Je me demandais si tu accepterais de partager une bonne bouteille avec moi pour célébrer mon anniversaire ?\nSi tu es d’accord, rejoins-moi sur la terrasse du dortoir à l’heure où la lune passera au-dessus de la tour de l’horloge ce soir. Tu n’as peut-être pas fait attention, mais c’est depuis cet endroit qu’on a la plus belle vue de tout Mythag.\n\n\n\nElva"
  },
  Mail_21468_Name = {
    Text = "Partager un bon vin"
  },
  Mail_21468_Sender = {Text = "Alva"},
  Mail_21469_Desc = {
    Text = "Plage, plage, plage, plage !\nEh ? Le début d'une lettre doit mentionner le destinataire - c'est tellement ennuyeux ! Le gardien a même collé un post-it sur le réfrigérateur sans indiquer le destinataire !\nAujourd'hui, c'est l'anniversaire de... euh... quel âge a-t-elle déjà ? Quoi qu'il en soit, c'est l'anniversaire d'Aurita !\nVoici les trésors d'Aurita ! Tout pour vous ! Emmenez Aurita à la plage, s'il vous plaît, s'il vous plaît, s'il vous plaît !\nConsidérons cela comme un cadeau d'anniversaire pour Aurita, d'accord~\n\nAurita"
  },
  Mail_21469_Name = {Text = "Plage !"},
  Mail_21469_Sender = {Text = "Aurita"},
  Mail_21470_Desc = {
    Text = "Noble dame :\n\nAutrefois, avec ma sœur sur l'étoile aride, nous nous embrassions toujours, absorbant l'énergie de la même plante, en souvenir de notre naissance.\nCes jours étaient amers, mais aujourd'hui, j'éprouve de la joie et de la chaleur en y repensant.\nC'est encore le jour de célébration de notre naissance, alors, si cela vous convient, puis-je échanger une branche contre une chanson ?\nUne douce branche qui représenterait mon passé avec ma sœur et notre futur ensemble...\n\nteinture"
  },
  Mail_21470_Name = {
    Text = "Chanson d'anniversaire"
  },
  Mail_21470_Sender = {Text = "Tinct"},
  Mail_21471_Desc = {
    Text = "Recevant le grand bien du destin, gardien de l'université de mythag, monarque de sagesse et de bienveillance :\nPaix !\nL'autre jour, j'ai vu un véhicule de livraison entrer et sortir de l'écurie de l'école, apportant un cheval de sang chaud. En me remémorant la dernière fois que vous avez dit que vous n'aviez jamais monté à cheval lors de notre enquête. Le poulain de sang chaud est le plus docile, parfait pour les débutants. \nÀ dos de cheval, poursuivant l'aube et le crépuscule, c'est le souvenir le plus agréable que j'ai. Si vous me faites confiance, j'aimerais partager ce plaisir avec vous.\n\nOgier"
  },
  Mail_21471_Name = {
    Text = "Cheval de sang chaud"
  },
  Mail_21471_Sender = {Text = "Ogier"},
  Mail_21472_Desc = {
    Text = "L'ancien calendrier diffère grandement de celui utilisé à Londinium aujourd'hui.\nJe suis né le cinquième jour de pleine étoile du deuxième mois d'été. La décision de célébrer aujourd'hui repose sur les calculs du directeur du laboratoire.\nQuand l'ancienne nation existait encore, le Vieux grand prêtre s'occupait de tout. Après de grandes cérémonies, la nation entière célébrait avec sept jours de congé.\nBien que ce ne fût pas mon vœu, je n'avais aucune raison d'empêcher la propagation de la joie.\nAujourd'hui n'est pas un jour férié à Mizag, et en tant que Gardien, vous n'aurez pas de jours de repos réguliers.\nMais si vous demandez un jour de congé pour célébrer mon anniversaire, je doute que la direction s'y oppose.\nProfitez d'un après-midi tranquille.\n\nTulu"
  },
  Mail_21472_Name = {
    Text = "Date de naissance"
  },
  Mail_21472_Sender = {Text = "Tulu"},
  Mail_21473_Desc = {
    Text = "Gardien :\n\nAurita dit que les anniversaires sont pour faire des vœux. \nEt je suis justement quelqu'un qui ne fait jamais de vœux. \nCar mes pensées se réalisent toujours. Ce n'est pas de la chance, mais plutôt comme une... sorte de guidage prédestiné ? \nComme le mois dernier lorsque je suis sorti en mer avec Céleste, j'ai de nouveau « justement » trouvé un magnifique fossile. \nLes habitants l'appellent «lily de mer». Ses poignets tournent comme une éolienne dans le courant, se prélassant au soleil de l'après-midi d'été. \nFragile, beau. En le voyant, ton image émerge naturellement dans mon esprit. \nCette fois encore, je n'ai pas fait de vœu— \nTu vas sûrement aimer, n'est-ce pas ? \n\nSanga"
  },
  Mail_21473_Name = {Text = "Lys de mer"},
  Mail_21473_Sender = {Text = "Sanga"},
  Mail_21475_Desc = {
    Text = "Gardien :\n\nDans le passé, lorsque je naviguais avec Elton, il préparait un repas chaque année en ce jour et voulait que je «fasse un vœu». \nAvant de venir ici, je ne comprenais pas ce qu'était un «vœu». Maintenant, je ne sais pas quel «vœu» je peux avoir... \nPeut-être que trouver un «vœu» pourrait aussi être considéré comme un «vœu» ? \n\nCéleste"
  },
  Mail_21475_Name = {Text = ": Souhait"},
  Mail_21475_Sender = {Text = "Celeste"},
  Mail_21476_Desc = {
    Text = "Gardien :\n\nAurita m'a dit que tu réaliserais tous les souhaits fait le jour de l'anniversaire, n'est-ce pas ? \nÇa ne doit pas être vrai, n'est-ce pas ? Réaliser les souhaits de tout le monde serait trop compliqué pour toi. \nMais si je peux faire un vœu... je voudrais que Teinture puisse avoir une scène plus vaste. \nSerait-ce trop difficile à réaliser ? Hmm... Alors, que dirais-tu de «l'année prochaine, le céleri ne figurera plus sur ma table» ? Est-ce possible ? \n\nÉvanouissement"
  },
  Mail_21476_Name = {Text = ": Souhait"},
  Mail_21476_Sender = {Text = "Faint"},
  Mail_21477_Desc = {
    Text = "Cher gardien :\n\nJe vais vous révéler un secret : cet anniversaire est en fait faux. Quant à ma vraie date de naissance... laissons-la se dissiper dans le vent.\nQuand je suis malade, mon frère demande toujours au majordome de préparer secrètement un petit gâteau pour moi le jour de mon anniversaire.\nIl n'y a pas de chanson d'anniversaire, pas de vœux, comme si fêter son anniversaire était quelque chose de honteux.\nMaintenant, tout est différent, je peux marcher au soleil, chanter à haute voix et célébrer mon anniversaire.\nCe n'est que quelques petites joies, mais cela me fait ressentir de la nostalgie.\nMerci, gardien.\n\n(Bien sûr, si vous et tout le monde pouviez être un peu plus brutaux, encore un peu plus... ce serait parfait.)\n\nLeigh"
  },
  Mail_21477_Name = {Text = "Un secret"},
  Mail_21477_Sender = {Text = "Leigh"},
  Mail_21478_Desc = {
    Text = "Mon petit·prisonnier:\n\nCela fait si·si·si longtemps que je n'ai pas manié le fouet——\nCoincée dans cette école ennuyeuse, dans cet uniforme, le cœur de Pandia démange comme si un chaton espiègle le griffait. Personne ne me comprend, et les employés font tout pour m'empêcher de «m'amuser»——c'est trop injuste !\nOh, aujourd'hui est un jour spécial, parfait pour que mon fouet touche à nouveau une peau douce, pour entendre les chants de douleur... Si tu es libre aujourd'hui, viens me parler~ ?\n\nPandia"
  },
  Mail_21478_Name = {
    Text = "Le son du fouet"
  },
  Mail_21478_Sender = {Text = "Pandia"},
  Mail_21479_Desc = {
    Text = "<Big: Spectacle d'anniversaire du maître de magie Casiah, uniquement aujourd'hui !>\n\nPour remercier tous les spectateurs de leur soutien et encouragement au fil des ans, et pour rendre hommage à toutes les joies que vous nous avez données, le maître de magie Casiah a décidé de donner un spectacle spécial ce soir à 20h00 dans la cour de l'université de mythag (à côté de la statue de Phillips) ! Ce soir, vous verrez une scène plus éclatante que jamais, un spectacle plus excitant et—ce qui est le plus important—une magie éblouissante qui vous fera douter de vos yeux ! Même le cerveau de mythag sera émerveillé par cette magie inimaginable, c'est la promesse du maître Casiah !\n\nC'est une occasion rare, uniquement ce soir, et c'est complètement gratuit ! Le maître Casiah ne vous fera pas défaut !\n\n<Small:PS : Si des symptômes de léthargie ou de dépression apparaissent pendant ou après le spectacle, le maître Casiah décline toute responsabilité.>\n<Small:PPS : Toute promotion liée au cerveau de mythag sera soumise à la situation réelle à ce moment-là, le maître Casiah se réserve tous les droits d'interprétation concernant le programme et ses effets.>"
  },
  Mail_21479_Name = {
    Text = "Le spectacle commémoratif annuel du grand maître magicien Casiah !"
  },
  Mail_21479_Sender = {Text = "Casiah"},
  Mail_21480_Desc = {
    Text = "Hé, c'est mon anniversaire aujourd'hui, où est mon cadeau ?\nQuoi, tu as oublié... ? Hmph, je m'en doutais.\nTiens, prends ce calendrier, il y a toutes les dates importantes : mon anniversaire, mon jour de deuil, mon premier jour à Missaga, ainsi que les fêtes comme le Festival de la Joie, le Festival de Saturne... On doit les célébrer ensemble, alors n'oublie pas la prochaine fois !\n\nSi tu oublies encore... je ne pourrai rien te faire, hmph.\nMais ne l'oublie pas.\n\nAgrippa"
  },
  Mail_21480_Name = {Text = "Hé..."},
  Mail_21480_Sender = {Text = "Agrippa"},
  Mail_21481_Desc = {
    Text = "Gardien :\n\nJe ne voulais pas écrire cette lettre, mais il semble qu'Erica ait rencontré des problèmes dans son fonctionnement, elle n'arrête pas de sonner avant que j'aie fini d'écrire cette lettre. \nL'anniversaire est une date sans signification pour moi, le taux de succès de l'expérience n'est pas plus élevé que les autres jours, mon index gnostique n'est pas affecté par cette date. Mais Ramona insiste pour faire de ce jour mon «jour de repos» et m'a limité l'accès à mon laboratoire aujourd'hui. \nJe n'ai nulle part où aller, alors aujourd'hui je vais procéder à un examen complet de tes rapports passés. \nViens au bureau des archives après le dîner. Fais attention, n'essaie pas d'apporter de gâteau dans le bureau des archives, les documents en papier sont très fragiles. \n\nPoupée"
  },
  Mail_21481_Name = {
    Text = "Après le dîner"
  },
  Mail_21481_Sender = {Text = "Doll"},
  Mail_22435_Desc = {
    Text = "Cher gardien :\nAu départ, j'ai choisi de lire des poèmes dans le campus aux premières lueurs du matin, car je pensais qu'il y avait moins de passants à ce moment-là, ce qui me permettait de plonger plus facilement dans le monde de la poésie. Plus tard, j'ai également appris à aimer la lumière douce de l'aube, la rosée éclatante et le chant clair des oiseaux.\nJe ne m'attendais pas à ce que tant d'enseignants et d'élèves s'intéressent secrètement à moi, formant en privé un club de poésie. Aujourd'hui, c'est mon anniversaire, et à l'occasion de la floraison des narcisses du club, ils prévoient d'organiser une séance d'appréciation poétique pour admirer les paysages et lire des poèmes ensemble sur le campus.\nDans ce contexte, j'espère que vous pourrez venir apprécier cela avec nous.\n\nNymphaea"
  },
  Mail_22435_Name = {
    Text = "Invitation à la lecture de poèmes"
  },
  Mail_22435_Sender = {Text = "Nymphaea"},
  Mail_23897_Desc = {
    Text = "Cher gardien :\n        Dans la mise à jour V1.0.21, nous avons ajusté les récompenses pour la difficulté difficile de l'« opération d'investigation », la difficulté normale et difficile des combats de « vagabond » ainsi que les récompenses de passage des niveaux de rotation I-IV dans le « royaume sombre ». Les détails peuvent être consultés dans le « Bulletin de maintenance en ligne V1.0.21 ».\n        En fonction de vos enquêtes et de vos enregistrements de défis précédents, nous vous accorderons une fois les récompenses non reçues selon les ajustements effectués. Veuillez consulter l'annexe"
  },
  Mail_23897_Name = {
    Text = "Compensation pour ajustement V1.0.21"
  },
  Mail_23897_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_24199_Desc = {
    Text = "Cher gardien :\n        Dans la mise à jour V1.0.24, nous rouvrons le chapitre 5 de l'« opération d'investigation » qui avait été temporairement fermé dans V1.0.16. Dans un souci d'équité, nous accorderons une compensation en fonction des changements de récompenses avant et après ajustement, ainsi que de l'historique des enquêtes de chaque gardien. Selon vos relevés d'enquête, votre compensation a été envoyée en annexe"
  },
  Mail_24199_Name = {
    Text = "Compensation pour réouverture du chapitre 5 V1.0.24"
  },
  Mail_24199_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_24200_Desc = {
    Text = "Cher gardien :\n        Dans la mise à jour V1.0.24, nous rouvrons le chapitre 5 de l'« opération d'investigation » qui avait été temporairement fermé dans V1.0.16. Dans un souci d'équité, nous accorderons une compensation en fonction des changements de récompenses avant et après ajustement, ainsi que de l'historique des enquêtes de chaque gardien. Selon vos relevés d'enquête, vous n'avez pas besoin de compensation cette fois-ci"
  },
  Mail_24200_Name = {
    Text = "Compensation pour réouverture du chapitre 5 V1.0.24"
  },
  Mail_24200_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_24202_Desc = {
    Text = "Cher Gardien :\n        Merci pour votre soutien et votre reconnaissance envers « Veille de l'oubli ». Afin d'offrir une meilleure expérience de jeu aux Gardiens du secret à l'Université de Mizag, nous vous invitons à remplir le questionnaire d'expérience ci-dessous. En remerciement de votre coopération, nous avons préparé « Cœur d'argent » × 200 en tant que récompense, que vous pourrez recevoir une fois le questionnaire complété.\n        <SurveyLink:[Cliquez ici pour remplir]>\n        Nous écouterons attentivement les suggestions de chaque Gardien, vos retours contribueront à améliorer l'Université de Mizag !\n        —— Que la Clé d'Argent éclaire ton chemin."
  },
  Mail_24202_Name = {
    Text = "Questionnaire de retour d'expérience V1.0"
  },
  Mail_24202_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_24280_Desc = {
    Text = "Bonjour, gardien :\nDans le classement de votre enquête d'hier sur la plongée fantomale, vous avez obtenu le rang «{s1}» à la {s2} place, le titre de l'enquête est «{s3}», voici vos récompenses de classement, veuillez vous en souvenir"
  },
  Mail_24280_Name = {
    Text = "Récompenses quotidiennes de Plongée fantomale"
  },
  Mail_24280_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_24877_Desc = {
    Text = "Gardien :\n\nChaque anniversaire pour moi est une grande réception, pleine d'invités et de joie.\nMais cette fois, j'ai une autre idée -\nAprès avoir été l'hôte pendant si longtemps, j'aimerais parfois être l'invité.\nUne autre réception élégante ou un simple dîner, c'est à toi de décider, qu'en dis-tu ?\nMais si tu choisis une autre réception, n'invite pas les nobles et les célébrités.\nPour une fois, je ne veux pas porter un sourire de façade.\n\n<Del:Madame Rouge>Sorel"
  },
  Mail_24877_Name = {
    Text = "À vous de décider"
  },
  Mail_24877_Sender = {Text = "Sorel"},
  Mail_24878_Desc = {
    Text = "Maître,\n\nAujourd'hui, c'est l'anniversaire de Lily. Agrippa a dit qu'elle voulait « faire un grand spectacle ».\nAvant, Maman et Lily célébraient les anniversaires différemment. Maman me mettait un chapeau pointu, et nous applaudissions et soufflions les bougies ensemble.\nLily ne connaît pas la bonne façon de célébrer. Veuillez donner vos ordres, Maître.\n\nLily"
  },
  Mail_24878_Name = {Text = "Trouble"},
  Mail_24878_Sender = {Text = "Lily"},
  Mail_25147_Desc = {
    Text = "Cher Gardien du secret,\nDans la mise à jour V1.1.0, les récompenses hebdomadaires de points de la Plongée dans l'illusion ont été remplacées par une nouvelle «Épreuve hebdomadaire». Pour garantir l'équité, nous dédommagerons ceux qui avaient débloqué la «Plongée dans l'illusion», mais n'avaient pas récupéré toutes les récompenses hebdomadaires de points et se sont connectés avant le 15 janvier à 5 h 00, en leur octroyant les récompenses hebdomadaires de points non réclamées. Veuillez vérifier votre boîte de réception."
  },
  Mail_25147_Name = {
    Text = "Compensation de points de plongée fantomale pour cette semaine V1.1.0"
  },
  Mail_25147_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_25148_Desc = {
    Text = "Cher Gardien du secret,\nDans la mise à jour V1.1.0, la «Récompense hebdomadaire» des Échecs de Phase (bêta) a été supprimée et remplacée par l'«Épreuve hebdomadaire», qui partage la même progression et les mêmes récompenses que l'«Épreuve hebdomadaire» de la Plongée dans l'illusion. Dans un souci d'équité, nous dédommagerons les Gardiens du secret qui avaient déjà débloqué les «Échecs de Phase (bêta)», mais n'avaient pas terminé ou récupéré la «Récompense hebdomadaire» de cette semaine et qui se sont connectés au jeu avant le 15 janvier à 5 h 00 (UTC+8), en leur attribuant 1 000 Perles d'érosion. Veuillez vérifier vos récompenses."
  },
  Mail_25148_Name = {
    Text = "Compensation de récompense hebdomadaire pour traphase V1.1.0"
  },
  Mail_25148_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_25414_Desc = {
    Text = "Cher gardien :\n\nLe poids du jour de la naissance varie pour chacun. Mais l'anniversaire du gardien est d'une importance capitale pour tout le mythag.\nMadame Sylvia a préparé un dîner d’anniversaire pour vous dans la zone des dortoirs, Doyen Czort et le Noble Dexter seront présents. Sachant que votre fatigue mentale n'est pas encore apaisée, j'ai déjà préparé un costume pour vous, il est accroché dans le placard à la porte, vous pouvez simplement le changer avant d'assister.\nCette année, je suis honoré de passer ce moment avec vous en tant que partenaire, et j'espère que ce sera aussi le cas l'année prochaine.\nQue la clé en argent guide votre chemin.\n\nP.S. Un petit gâteau personnalisé a déjà été livré dans votre dortoir par Erica.\n\nVotre éternel partenaire, Ramona"
  },
  Mail_25414_Name = {
    Text = "Jour de naissance"
  },
  Mail_25414_Sender = {Text = "Ramona"},
  Mail_34667_Desc = {
    Text = "Cher @1@2 :\n\nLe monde a oublié votre nom.\nC'est pourquoi je vous réveille, comme vous m'avez réveillé. Avant l’apocalypse, vous et moi avons parcouru le monde, témoigné, puis mémorisé et oublié.\nAujourd'hui est le jour de votre naissance, une page trouvée parmi les fragments de souvenirs égarés. Pour cela, je vous offre un soupir et une bénédiction.\nLorsque le monde se souviendra de votre apparence complète, que ressentirez-vous ? Ou resterez-vous dans l'ignorance, inconscient de tout ?\nJ'attends votre réponse dans le néant.\n\n@2"
  },
  Mail_34667_Name = {
    Text = "Jour de naissance"
  },
  Mail_35231_Desc = {
    Text = "Cher Gardien :\n        Merci pour votre soutien et votre reconnaissance envers « Veille de l'oubli ». Afin d'offrir une meilleure expérience de jeu aux Gardiens du secret à l'Université de Mizag, nous vous invitons à remplir le questionnaire d'expérience ci-dessous. En remerciement de votre coopération, nous avons préparé « Cœur d'argent » × 200 en tant que récompense, que vous pourrez recevoir une fois le questionnaire complété.\n        <SurveyLink:[Cliquez ici pour remplir]>\n        Nous écouterons attentivement les suggestions de chaque Gardien, vos retours contribueront à améliorer l'Université de Mizag !\n        —— Que la Clé d'Argent éclaire ton chemin."
  },
  Mail_35231_Name = {
    Text = "Questionnaire de retour d'expérience V1.1"
  },
  Mail_35231_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_35956_Desc = {
    Text = "Cher Gardien :\n        Merci pour votre soutien et votre reconnaissance envers « Veille de l'oubli ». Afin d'offrir une meilleure expérience de jeu aux gardiens à l'Université de Mizag, nous vous invitons à remplir le questionnaire de rétroaction ci-dessous. En remerciement de votre coopération, nous avons préparé un « Cœur d'argent » × 200 en guise de récompense, que vous pourrez réclamer en complétant le questionnaire. La date limite pour remplir le questionnaire est le 22 février à 5h00, veuillez en tenir compte.\n        <SurveyLink:[Cliquez ici pour remplir]>\n        Nous écouterons attentivement les suggestions de chaque Gardien, vos retours contribueront à améliorer l'Université de Mizag !\n        —— Que la Clé d'Argent éclaire ton chemin."
  },
  Mail_35956_Name = {
    Text = "Questionnaire de retour d'expérience V1.1"
  },
  Mail_35956_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_36228_Desc = {
    Text = "Cher Gardien :\n        Merci pour votre soutien et votre reconnaissance envers « Veille de l'oubli ». Afin d'offrir une meilleure expérience de jeu aux gardiens à l'Université de Mizag, nous vous invitons à remplir le questionnaire d'expérience ci-dessous. En remerciement de votre coopération, nous avons préparé « Cœur d'argent » × 200 comme récompense, à récupérer après avoir complété le questionnaire. La date limite de soumission est le 17 juin à 9h00, veuillez veiller à le remplir à temps.\n        <SurveyLink:[Cliquez ici pour remplir]>\n        Nous écouterons attentivement les suggestions de chaque Gardien, vos retours contribueront à rendre l'Université de Mizag encore meilleure !\n        —— Que la Clé d'Argent éclaire ton chemin."
  },
  Mail_36228_Name = {
    Text = "Questionnaire de retour d'expérience V1.4.1"
  },
  Mail_36228_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_36229_Desc = {
    Text = "Cher Gardien :\n        Merci pour votre soutien et reconnaissance envers « Veille de l'oubli ». Afin d'offrir une meilleure expérience de jeu aux gardiens à l'Université de Mizag, nous vous invitons à remplir le questionnaire d'expérience ci-dessous. En remerciement de votre coopération, nous avons préparé un « Cœur d'argent » × 200 en tant que récompense, que vous pourrez récupérer après avoir complété le questionnaire. La date limite de soumission du questionnaire est le 08 juillet à 9h00, veuillez le remplir à temps.\n        <SurveyLink:[Cliquez ici pour remplir]>\n        Nous écouterons attentivement les suggestions de chaque Gardien, vos retours contribueront à améliorer l'Université de Mizag !\n        —— Que la Clé d'Argent éclaire ton chemin."
  },
  Mail_36229_Name = {
    Text = "Questionnaire de retour d'expérience V1.4.3"
  },
  Mail_36229_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_36230_Desc = {
    Text = "Cher Gardien :\n        Merci pour votre soutien et votre reconnaissance à l'égard de « Veille de l'oubli ». Afin d'offrir une meilleure expérience de jeu aux gardiens à l'Université de Mizag, nous vous invitons à remplir le questionnaire d'expérience ci-dessous. En remerciement de votre coopération, nous avons préparé « Cœur d'argent » × 200 en tant que récompense, que vous pourrez réclamer une fois le questionnaire complété. La date limite pour remplir le questionnaire est le 2 septembre à 9h00, veuillez le remplir à temps.\n        <SurveyLink:[Cliquez ici pour remplir]>\n        Nous écouterons attentivement les suggestions de chaque Gardien, vos retours contribueront certainement à améliorer l'Université de Mizag !\n        ——Que la Clé d'Argent éclaire ton chemin."
  },
  Mail_36230_Name = {
    Text = "Questionnaire de retour d'expérience V1.5.3"
  },
  Mail_36230_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_36231_Desc = {
    Text = "Cher Gardien :\n        Merci pour votre soutien et votre reconnaissance envers « Veille de l'oubli ». Afin d'offrir une meilleure expérience de jeu aux gardiens à l'Université de Mizag, nous vous invitons à remplir le questionnaire d'expérience ci-dessous. En remerciement de votre coopération, nous avons préparé « Cœur d'argent » × 200 comme récompense, que vous pourrez obtenir en complétant le questionnaire. La date limite de soumission est le 5 août à 9h00, veuillez faire attention à le remplir à temps.\n        <SurveyLink:[Cliquez ici pour remplir]>\n        Nous écouterons attentivement les suggestions de chaque Gardien, vos retours contribueront à améliorer l'Université de Mizag !\n        — Que la Clé d'Argent éclaire ton chemin."
  },
  Mail_36231_Name = {
    Text = "Questionnaire de retour d'expérience V1.5.1"
  },
  Mail_36231_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_36232_Desc = {
    Text = "Cher Gardien :\n        Merci pour votre soutien et votre reconnaissance envers « Veille de l'oubli ». Afin d'offrir une meilleure expérience de jeu aux gardiens à l'Université de Mizag, nous vous invitons à remplir le questionnaire de retour d'expérience ci-dessous. En remerciement de votre coopération, nous avons préparé un « Cœur d'argent » × 200 en tant que récompense, que vous pourrez récupérer après avoir complété le questionnaire. La date limite pour remplir le questionnaire est le 18 mai à 9h00, veuillez faire attention à le remplir à temps.\n        <SurveyLink:[Cliquez ici pour remplir]>\n        Nous écouterons attentivement les suggestions de chaque Gardien, vos retours contribueront à améliorer l'Université de Mizag !\n        —— Que la Clé d'Argent éclaire ton chemin."
  },
  Mail_36232_Name = {
    Text = "Questionnaire de retour d'expérience V1.3"
  },
  Mail_36232_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_36233_Desc = {
    Text = "Cher Gardien :\n        Merci pour votre soutien et votre reconnaissance envers « Veille de l'oubli ». Afin d'offrir une meilleure expérience de jeu aux gardiens de l'Université de Mizag, nous vous invitons à remplir le questionnaire d'expérience ci-dessous. En remerciement de votre coopération, nous avons préparé « Cœur d'argent » × 200 en tant que récompense, que vous pourrez obtenir en complétant le questionnaire. La date limite pour soumettre le questionnaire est le 25 avril à 9h00, veuillez le remplir à temps.\n        <SurveyLink:[Cliquez ici pour remplir]>\n        Nous prendrons en compte les suggestions de chaque Gardien, vos retours contribueront à rendre l'Université de Mizag encore meilleure !\n        ——Que la Clé d'Argent éclaire ton chemin."
  },
  Mail_36233_Name = {
    Text = "Questionnaire de retour d'expérience V1.3"
  },
  Mail_36233_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_36234_Desc = {
    Text = "Cher Gardien :\n        Merci pour votre soutien et votre reconnaissance envers « Veille de l'oubli ». Afin d'offrir une meilleure expérience de jeu aux gardiens à l'Université de Mizag, nous vous invitons à remplir le questionnaire d'expérience ci-dessous. En remerciement de votre coopération, nous avons préparé « Cœur d'argent » × 200 comme récompense, à récupérer après avoir complété le questionnaire. La date limite pour remplir le questionnaire est le 14 mars à 5h00, veuillez le remplir à temps.\n        <SurveyLink:[Cliquez ici pour remplir]>\n        Nous écouterons attentivement les suggestions de chaque Gardien, vos retours contribueront à rendre l'Université de Mizag toujours meilleure !\n        ——Que la Clé d'Argent éclaire ton chemin."
  },
  Mail_36234_Name = {
    Text = "Questionnaire de retour d'expérience V1.2"
  },
  Mail_36234_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_36235_Desc = {
    Text = "Cher Gardien :\n        Merci pour votre soutien et votre reconnaissance envers « Veille de l'oubli ». Afin d'offrir une meilleure expérience de jeu aux gardiens à l'Université de Mizag, nous vous invitons à remplir le questionnaire d'expérience ci-dessous. En remerciement de votre coopération, nous avons préparé un « Cœur d'argent » × 200 en tant que récompense, que vous pourrez obtenir en complétant le questionnaire. La date limite pour remplir le questionnaire est le 4 avril à 9h00, veuillez faire attention à le remplir à temps.\n        <SurveyLink:[Cliquez ici pour remplir]>\n        Nous écouterons attentivement les suggestions de chaque Gardien, vos retours contribueront à améliorer l'Université de Mizag !\n        —— Que la Clé d'Argent éclaire ton chemin."
  },
  Mail_36235_Name = {
    Text = "Questionnaire de retour d'expérience V1.2"
  },
  Mail_36235_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_36865_Desc = {
    Text = "Cher Gardien du secret,\nDans la mise à jour V1.2.4, nous avons ajusté les récompenses de l'Épreuve hebdomadaire de la «Plongée dans l'illusion» et n'inclurons plus de «Perle d'érosion», de «Cristal de Mimesis» ni de «Billet Rose Dorée» parmi les récompenses. Afin de garantir l'équité, nous dédommagerons les Gardiens du secret ayant débloqué la «Plongée dans l'illusion» avant la mise à jour mais n'ayant pas entièrement récupéré les récompenses d'épreuve de cette semaine avec les «Perle d'érosion», «Cristal de Mimesis» et «Billet Rose Dorée» d'origine non réclamés. Cette compensation sera disponible pour les personnes se connectant avant le 11 mars à 5 h 00. Veuillez vérifier vos récompenses."
  },
  Mail_36865_Name = {
    Text = "Compensation pour ajustement des récompenses hebdomadaires V1.2.4"
  },
  Mail_36865_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_36866_Desc = {
    Text = "Cher Gardien du secret,\nDans la mise à jour V1.2.4, terminer les niveaux de la «Plongée dans l'inconscient» «Sang et sable», «Cœur déformé» et «Le Vœu du chevalier» en mode Normal débloque de nouveaux Décrets Clés : «Sang et Sable Rugissants», «Brève éternité» et «Dernier Serment». Pour les Gardiens du secret ayant terminé ces chapitres en mode Normal avant la mise à jour, nous enverrons les Décrets Clés correspondants en compensation. Veuillez vérifier vos récompenses."
  },
  Mail_36866_Name = {
    Text = "Récupération obligatoire de la clé de le vagabond V1.2.4"
  },
  Mail_36866_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_36867_Desc = {
    Text = "Cher Gardien,\n        Dans la mise à jour V1.2.4, la quantité de matériaux uniques d'amélioration de compétences et de cristaux de mimétisme obtenus dans \"Existence Transcendante\" a été augmentée. Par souci d'équité, nous compenserons les Gardiens ayant déjà récupéré les récompenses hebdomadaires de \"Existence Transcendante\" avant la mise à jour avec des cristaux de mimétisme équivalents à la valeur des récompenses augmentées. Veuillez vérifier"
  },
  Mail_36867_Name = {
    Text = "Compensation pour ajustement des récompenses de l'existence transcendantale V1.2.4"
  },
  Mail_36867_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_36871_Desc = {
    Text = "Cher gardien :\nSelon le niveau de difficulté le plus élevé franchi dans la plongée fantomale hier, vous recevrez les récompenses suivantes. Veuillez vérifier"
  },
  Mail_36871_Name = {
    Text = "Récompense quotidienne de rêve"
  },
  Mail_36871_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_39293_Desc = {
    Text = "Cher Gardien du secret,\nDans la mise à jour V1.2.7, terminer les niveaux de Plongée dans l'inconscient «Taille comme une chanson», «Rejetons Pâles» et «Un pas de distance» en mode Normal débloque de nouveaux Décrets Clés : «Étreinte Corrosive», «Regard sur le lac» et «Franchir la porte du retour en arrière». Pour les Gardiens du secret ayant terminé ces chapitres en mode Normal avant la mise à jour, nous offrirons les Décrets Clés correspondants en compensation. Veuillez vérifier vos récompenses."
  },
  Mail_39293_Name = {
    Text = "Récupération obligatoire de la clé de le vagabond V1.2.7"
  },
  Mail_39293_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_39548_Desc = {
    Text = "Cher Gardien des Secrets :\n\nPour une vie éternelle, célébrer un anniversaire semble inutile. Comparé au fleuve infini du temps, ce que vous, les humains, appelez des souvenirs inoubliables ou merveilleux semble... insignifiant.\nMais vous avez inventé d'innombrables fêtes et célébrations pour commémorer ces « insignifiances » — c'est d'ailleurs l'une des raisons pour lesquelles vous m'intéressez. Vous êtes vraiment adorables.\nCependant, notre rencontre ne peut pas être comptée parmi ces « insignifiances », car vous êtes différent... et cette « différence » pourrait déclencher une tempête à l'avenir, que j'attends avec impatience.\nBon, pardonnez mon bavardage... puisque c'est mon anniversaire aujourd'hui, je demande à exercer mon « droit de l'anniversaire ».\nQuant à ce que vous devez faire, chut... ne soyez pas impatient, la réponse est dans ma chambre, venez seul à minuit.\n\nWanda"
  },
  Mail_39548_Name = {
    Text = "Les droits de l'anniversaire"
  },
  Mail_39548_Sender = {Text = "Wanda"},
  Mail_39549_Desc = {
    Text = "Aujourd'hui, c'est l'anniversaire de Lord Murphy - un anniversaire doit être célébré avec une fête !\nLe personnel de la gestion logistique a bien fait, mais ils ne savent pas vraiment faire la fête, ils ont essayé de cacher les décorations de gâteau dans l'entrepôt de réveil - tu ne vas pas punir ces employés, n'est-ce pas ? Ils ont vraiment bien fait, ils n'ont juste pas bien caché la surprise...\nJe dois y aller, quelqu'un me cherche - j'espère qu'ils ne vont pas me couvrir de papier crépon idiot.\nÀ propos, tu seras là pour couper le gâteau, n'est-ce pas ?\n\nMurphy"
  },
  Mail_39549_Name = {
    Text = "Fête d'anniversaire"
  },
  Mail_39549_Sender = {Text = "Murphy"},
  Mail_43571_Desc = {
    Text = "Cher gardien :\n        Dans la mise à jour V1.2.10, des récompenses ont été ajoutées pour les missions de l'événement [ Voyage dans la cité brumeuse ] : [Complétez la première chapitre de l'enquête « Secrets de l'Est » en difficulté difficile] et [Complétez la deuxième chapitre de l'enquête « Au nom des statues de cire » en difficulté difficile] : [ Cœur d'argent ] × 1000. Pour les gardiens qui ont déjà reçu les récompenses de ces missions avant la mise à jour, nous ferons un envoi supplémentaire des cœurs d'argent correspondants. Veuillez vérifier."
  },
  Mail_43571_Name = {
    Text = "Compensation pour récompenses de l'événement de la ville brumeuse V1.2.10"
  },
  Mail_43571_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_43821_Desc = {
    Text = "Cher gardien :  \n        Dans la mise à jour V1.3.0, les récompenses pour les étapes 1/2/3/4/5/6 du « rapport de mission » ont été augmentées, avec respectivement 500/1000/1500/2000/2500/3000 d'expérience du gardien. Aux gardiens qui ont déjà récupéré toutes les récompenses de ces étapes avant la mise à jour, nous fournirons l'expérience correspondante. Veuillez vérifier"
  },
  Mail_43821_Name = {
    Text = "Récupération de l'expérience de rapport de mission V1.3.0"
  },
  Mail_43821_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_44571_Desc = {
    Text = "Cher gardien :\n[ Le Pâtre des Âmes ] se terminera le 18 avril à 9h00 [GMT+8]. À la fin de l'événement, les entrées d'événements correspondantes seront fermées, y compris le chemin de l'église, le site de la vente de charité, etc. Les bons de vente non utilisés disparaîtront automatiquement. Gardien, n'oubliez pas d'acheter des articles au site de la vente de charité avant la fin de l'événement"
  },
  Mail_44571_Name = {
    Text = "L'événement Berger des Âmes touche à sa fin"
  },
  Mail_44571_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_44690_Desc = {
    Text = "Salut, gardien :\nTu as effectué une mission externe lors de la plongée fantomale d'hier, ton titre d'enquête est « {s1} », voici les récompenses, merci de bien vouloir les récupérer"
  },
  Mail_44690_Name = {
    Text = "Récompenses du classement de Plongée fantomale"
  },
  Mail_44690_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_44831_Desc = {
    Text = "Cher Gardien du secret,\nDans la mise à jour V1.3.0, terminer les Enregistrements de la task force «Ombre de la ville pluvieuse», «Éloge de la Rose» et «La magie de l'histoire» en mode Normal débloque de nouveaux Décrets Clés : «Véritable apparence de la Brume Grise», «Victoire de la rose» et «Rêve de mi-été». Pour les Gardiens du secret ayant terminé ces chapitres en mode Normal avant la mise à jour, nous enverrons les Décrets Clés correspondants en compensation. Veuillez vérifier vos récompenses."
  },
  Mail_44831_Name = {
    Text = "Compensation pour clés de rapport de mission V1.3.0"
  },
  Mail_44831_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_44836_Desc = {
    Text = "Cher gardien :\n        Dans la mise à jour V1.3.0, nous avons ajouté une récompense de « certificat d'agent » ×1 pour 1 victoire et 3 victoires dans les épreuves hebdomadaires de « plongée dans l'illusion ». Pour les gardiens qui ont déjà reçu ces récompenses avant la mise à jour, nous enverrons la quantité correspondante de « certificat d'agent ». Veuillez vérifier."
  },
  Mail_44836_Name = {
    Text = "Compensation pour récompenses hebdomadaires V1.3.0"
  },
  Mail_44836_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_44837_Desc = {
    Text = "Cher messager pâle :\n\nDes enfants m'ont apporté des fleurs et des gâteaux aujourd'hui, ce qui m'a rappelé que, il y a plus de cent ans, avant même le calendrier holocène, j'ai reçu la bénédiction du Père et suis venu au monde. C'était il y a si longtemps, les souvenirs d'enfance sont flous, seul le parfum de l'encens dans l'église de Bondosa reste gravé dans ma mémoire. Même si l'église existe encore, la recette de l'encens a sûrement changé.\n\nDésolé, ce n'est pas pour me lamenter que je vous écris. J'ai préparé une collation avec les gâteaux des enfants et j'espère que vous viendrez la partager avec moi - non pas pour célébrer mon anniversaire, mais pour célébrer chaque jour de la vie.\n\nQuand est votre anniversaire ? Dites-le-moi après une tasse de thé.\n\n\n\nSalvador"
  },
  Mail_44837_Name = {
    Text = "Messager pâle"
  },
  Mail_44837_Sender = {Text = "Salvador"},
  Mail_44843_Desc = {
    Text = "Cher Gardien,\n Dans la mise à jour V1.3.0, nous avons supprimé le privilège «Sujet principal» accordant le double d'Expérience du Gardien des Secrets dans «Plongée dans l'illusion» et «Échecs de Phase (bêta)». En guise d'excuses, nous offrirons une compensation quotidienne de 240 d'Expérience du Gardien des Secrets à ceux qui ont acheté le «Sujet principal» en cours jusqu'à la fin du Registre des sujets de ce trimestre. Veuillez vérifier vos récompenses."
  },
  Mail_44843_Name = {
    Text = "Compensation pour récompenses des sujets principaux V1.3.0"
  },
  Mail_44843_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_47305_Desc = {
    Text = "Cher gardien :\nHier, dans la plongée fantomale, vous avez franchi le niveau de difficulté le plus élevé « {s1} ».\nHier, dans le traphase, vous avez reçu le titre de « {s2} », mais n'avez remporté aucun match.\nCompte tenu de ces résultats, vous recevrez les récompenses en d-gemme suivantes. Veuillez vérifier"
  },
  Mail_47305_Name = {
    Text = "Récompense de d-gemme pour le jeu sous-marin"
  },
  Mail_47305_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_47306_Desc = {
    Text = "Cher gardien :\nDans la plongée fantomale d'hier, vous avez obtenu le titre « {s1} ».\nDans le traphase d'hier, vous avez obtenu le titre « {s2} », sans victoire.\nCompte tenu de ces résultats, vous recevrez les récompenses supplémentaires suivantes. Veuillez vérifier."
  },
  Mail_47306_Name = {
    Text = "Échecs de plongée profonde - Récompense supplémentaire"
  },
  Mail_47306_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_47307_Desc = {
    Text = "Cher gardien :\nDans la plongée fantomale d'hier, vous avez obtenu le titre « {s1} ».\nDans le traphase d'hier, vous avez obtenu le titre « {s2} » et remporté des matchs.\nCompte tenu de ces résultats, vous recevrez les récompenses supplémentaires suivantes. Veuillez vérifier."
  },
  Mail_47307_Name = {
    Text = "Échecs de plongée profonde - Récompense supplémentaire"
  },
  Mail_47307_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_47308_Desc = {
    Text = "Cher gardien :\nHier, dans la plongée fantomale, vous avez franchi le niveau de difficulté le plus élevé « {s1} ».\nHier, dans le traphase, vous avez reçu le titre de « {s2} », et avez remporté des matches.\nCompte tenu de ces résultats, vous recevrez les récompenses en d-gemme suivantes. Veuillez vérifier"
  },
  Mail_47308_Name = {
    Text = "Récompense de d-gemme pour le jeu sous-marin"
  },
  Mail_47308_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_48005_Desc = {
    Text = "Cher gardien :\n\nJe me permets de vous déranger, j'espère que mon écriture moche ne gâchera pas votre bonne humeur, je ne suis pas très douée pour l'écriture...\nJ'écris cette lettre pour vous informer que mon anniversaire semble être arrivé. Pour cela, j'ai fait quelques petits biscuits, j'espère que vous pourrez aussi les goûter.\nHonnêtement, je ne suis pas sûre que cette date soit correcte. Après avoir été infectée par la dissolution, toutes les traces de mon existence disparaissent peu à peu. Mademoiselle Doll m'a demandé ce que ça faisait de se voir oublié par tout le monde ?\nC'est difficile à décrire... c'est comme si je me tenais au bord d'une rivière lumineuse dans une obscurité totale, les gens parlent et se pressent de l'autre côté de la rivière, passant rapidement devant moi. Je peux seulement les regarder, mais je ne peux pas faire un seul son.\nC'est un sentiment très solitaire. Heureusement, ces personnes n'incluent pas vous.\nAu moins, vous vous souvenez encore de mon histoire, n'est-ce pas ?\n\nEn outre, douze petits biscuits sont joints à cette lettre.\n\nMason"
  },
  Mail_48005_Name = {
    Text = "Désolé de vous déranger"
  },
  Mail_48005_Sender = {Text = "«24»"},
  Mail_48145_Desc = {
    Text = "Cher Gardien du Secret :\nL'événement «Guérison Multiple» est terminé. Les devises restantes «Puzzles de Mémoire» ont été récupérées à raison de «Analyse de Personnalité» illimitée. Veuillez vérifier"
  },
  Mail_48145_Name = {
    Text = "Récupération de puzzle de souvenirs"
  },
  Mail_48145_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_48156_Desc = {
    Text = "Cher gardien :\nDans la plongée fantomale d'hier, vous avez obtenu le titre « {s1} ».\nDans le traphase d'hier, vous n'avez remporté aucun match.\nCompte tenu de ces résultats, vous recevrez les récompenses supplémentaires suivantes. Veuillez vérifier."
  },
  Mail_48156_Name = {
    Text = "Échecs de plongée profonde - Récompense supplémentaire"
  },
  Mail_48156_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_48157_Desc = {
    Text = "Cher gardien :\nHier, dans la plongée fantomale, vous avez franchi le niveau de difficulté le plus élevé « {s1} ».\nHier, dans le traphase, vous n'avez remporté aucun match.\nCompte tenu de ces résultats, vous recevrez les récompenses en d-gemme suivantes. Veuillez vérifier"
  },
  Mail_48157_Name = {
    Text = "Récompense de d-gemme pour le jeu sous-marin"
  },
  Mail_48157_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_48914_Desc = {
    Text = "Cher Gardien :\n        Merci pour votre soutien et votre reconnaissance envers « Veille de l'oubli ». Afin d'offrir une meilleure expérience de jeu aux gardiens à l'Université de Mizag, nous vous invitons à remplir le questionnaire de recherche sur l'expérience ci-dessous. En remerciement de votre coopération, nous avons préparé « Cœur d'argent » × 200 en tant que récompense, que vous pourrez recevoir en complétant le questionnaire. La date limite pour remplir le questionnaire est le 28 octobre à 9h00, veuillez faire attention à le remplir à temps.\n        <SurveyLink:[Cliquez ici pour remplir]>\n        Nous écouterons attentivement les suggestions de chaque Gardien, vos retours contribueront sans aucun doute à améliorer l'Université de Mizag !\n        ——Que la Clé d'Argent éclaire ton chemin."
  },
  Mail_48914_Name = {
    Text = "Questionnaire de retour d'expérience V1.6.3"
  },
  Mail_48914_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_48915_Desc = {
    Text = "Cher Gardien :\n        Merci pour votre soutien et votre reconnaissance envers « Veille de l'oubli ». Afin d'offrir une meilleure expérience de jeu aux gardiens à l'Université de Mizag, nous vous invitons à remplir le questionnaire d'expérience ci-dessous. Pour vous remercier de votre coopération, nous avons préparé « Cœur d'argent » × 200 comme récompense, que vous pouvez obtenir en complétant le questionnaire. La date limite pour remplir le questionnaire est le 30 septembre à 9h00, veuillez le remplir à temps.\n        <SurveyLink:[Cliquez ici pour remplir]>\n        Nous prendrons en compte les suggestions de chaque Gardien, vos retours contribueront à rendre l'Université de Mizag de plus en plus meilleure !\n        ——Que la Clé d'Argent éclaire ton chemin."
  },
  Mail_48915_Name = {
    Text = "Questionnaire de retour d'expérience V1.6.1"
  },
  Mail_48915_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_49931_Desc = {
    Text = "Cher gardien du secret :\nL'événement « Vagues de Désir » est terminé. Les « Noyau de Fertilité » restants seront échangés contre « Billet Rose Dorée » × 20 pour chaque unité. Veuillez noter de les récupérer."
  },
  Mail_49931_Name = {
    Text = "Récupération de la graine mère"
  },
  Mail_49931_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_50344_Desc = {
    Text = "Petite Pousse :\n\nLe vent porte ton parfum – il est plus doux que lors de notre première rencontre.\nTu as grandi dans mon amour, nourri jusqu'à maturité... comme les abeilles et le miel.\nAujourd'hui est un jour spécial. Viendras-tu me voir ?\nJ'ai attendu patiemment pendant longtemps, comme tu me l'as demandé... N'est-il pas temps pour une récompense ?\n\nThais"
  },
  Mail_50344_Name = {
    Text = "Comme du miel"
  },
  Mail_50344_Sender = {Text = "Thais"},
  Mail_51376_Desc = {
    Text = "Cher Gardien :\nL'événement « Histoire magie » est terminé. Les « Inspiration errante » restantes seront converties au taux de « Billet Rose Dorée*60 » par unité. Veuillez vérifier votre inventaire."
  },
  Mail_51376_Name = {
    Text = "Récupération d'inspiration éparpillée"
  },
  Mail_51376_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_51777_Desc = {
    Text = "Cher gardien du secret :\nL'événement « La magie de l'histoire·clon » est terminé. Les « Inspirations errantes » restantes seront converties en « Billet Rose Dorée »× 25 pour chaque unité. Veuillez noter."
  },
  Mail_51777_Name = {
    Text = "Récupération d'inspiration éparpillée"
  },
  Mail_51777_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_53149_Desc = {
    Text = "J'ai déjà décidé de consacrer chaque jour restant à celui-là... C'est comme une rédemption pour mes actions stupides.\nMon «anniversaire» en tant que personne superficielle n'est pas digne d'être mentionné, sans importance.\nAujourd'hui, comme n'importe quel autre jour du passé ou du futur, je continuerai d'aller à la chapelle.\nMais, si vous souhaitez que je quitte la chapelle aujourd'hui, en tant qu'invité de Mythag, je ne vais pas contredire la volonté de mon maître.\nSi vous souhaitez être témoin de ma prière, vous êtes toujours le bienvenu... avec une humilité anxieuse, je n'en serai que ravi.\n\nMiryam"
  },
  Mail_53149_Name = {
    Text = "Un jour de pratique"
  },
  Mail_53149_Sender = {Text = "Miryam"},
  Mail_53151_Desc = {
    Text = "Cher gardien du secret :\nL'événement « Cérémonie des Profondeurs » est terminé. Les « Larmes du Sacrificateur », « Sang du sacrificateur » et « Moelle du sacrificateur » restants seront échangés contre « Billet Rose Dorée » × 2500 pour chaque 100 unités. Veuillez vérifier."
  },
  Mail_53151_Name = {
    Text = "Récupération de la monnaie des activités du sacrifice abyssal"
  },
  Mail_53151_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_53152_Desc = {
    Text = "Cher Gardien :\nL'événement « Pasteur de l'Âme » est terminé. Les « Billets de vente au profit d'une bonne cause » restants seront convertis en « Billet Rose Dorée » × 5000 pour chaque 120 unités. Veuillez noter."
  },
  Mail_53152_Name = {
    Text = "Récupération des bons de vente"
  },
  Mail_53152_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_53153_Desc = {
    Text = "Cher Gardien :\nL'événement « Fête Brûlante » est terminé. Les « Os Tibia », « Coquille à feuilles rondes » et « Spirale des Ruines » restants seront convertis en « Sceau aux mille visages » × 1 pour chaque 80 unités. Veuillez noter."
  },
  Mail_53153_Name = {
    Text = "Récupération de la monnaie de l'événement Festin enflammé"
  },
  Mail_53153_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_53869_Desc = {
    Text = "Cher gardien du secret :\nL'événement « Avec le livre de la rose » est terminé. Les « Éventails de plumes d'Invocation » restants seront échangés contre « Billet Rose Dorée » × 50 par unité. Veuillez vérifier."
  },
  Mail_53869_Name = {
    Text = "Récupération d'éventail en plumes d'oiseau spirites"
  },
  Mail_53869_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_54803_Desc = {
    Text = "Cher Gardien :\n        Dans la mise à jour V1.5.1, nous avons augmenté les récompenses de « Cœur d'argent » pour les niveaux 21 à 80 du Gardien dans « Journal de croissance », et ajouté une récompense de « Badge d'enquête » × 1000 pour l'achèvement des missions des étapes de Maîtrise de Royaume I~V. Pour les Gardiens du secret qui ont déjà récupéré ces récompenses avant la mise à jour, nous allons renvoyer les récompenses correspondantes de « Cœur d'argent » ou de « Badge d'enquête ». Veuillez vérifier."
  },
  Mail_54803_Name = {
    Text = "Compensation pour récompenses de manuel V1.5.1"
  },
  Mail_54803_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_55168_Desc = {
    Text = "Cher gardien du secret :\nL'événement « Avant que le printemps ne fane » est terminé. Les « Poèmes joyeux », « Poèmes mélancoliques » et « Poèmes de Regret » restants seront échangés contre « Billet Rose Dorée » × 5000 pour chaque 200 unités. Veuillez vérifier."
  },
  Mail_55168_Name = {
    Text = "Récupération de poèmes"
  },
  Mail_55168_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_56101_Desc = {
    Text = "Gardien {Male=monsieur,Female=madame} :\n\nAujourd'hui au petit matin, une rose a éclos dans le chant des oiseaux au début du printemps.\nElle aurait dû être une branche printanière en bouton, mais le jour de la Saint-Valentin, le jour de ma naissance, elle a fleuri à une saison qui ne lui appartient pas.\nJe me rappelle de la cité. Chaque année, ce jour d'anniversaire, les rues de la cité sont toujours très animées. J'entends le son des fleurs qui s'ouvrent, j'entends des mots d'amour qui font rougir. Mais cela fait longtemps que je n'ai plus eu la chance de les toucher... jusqu'à aujourd'hui.\nCroyez-vous au hasard, gardien ? Je pense que le hasard est un langage, et la rose une forme de rhétorique. Aujourd'hui, dans le jardin foisonnant de mythag, cette rose s'épanouit, ses pétales s'étalent magnifiquement, comme un poème enivrant.\nAlors, aujourd'hui, gardien... Voulez-vous venir avec moi voir l'éclosion de cette rose ?\nMoi et la fleur, attendons votre arrivée.\n\nHorla"
  },
  Mail_56101_Name = {
    Text = "Une rose fleurit au printemps"
  },
  Mail_56101_Sender = {Text = "Horla"},
  Mail_57328_Desc = {
    Text = "Cher gardien du secret :\nL'événement « Les étoiles sont en position positive » est terminé. Les « Embryons ignorants », « Embryons sans désir » et « Graine insatiable » restants seront échangés contre « Billet Rose Dorée » × 40 pour chaque unité. Veuillez vérifier."
  },
  Mail_57328_Name = {
    Text = "Récupération d'embryon"
  },
  Mail_57328_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_57414_Desc = {
    Text = "Cher gardien du secret :\nL'événement « Manuel du Détective » est terminé. Nous allons convertir les « jetons décisifs » restants du gardien selon un taux de « Billet Rose Dorée » × 40 par unité. Veuillez vérifier."
  },
  Mail_57414_Name = {
    Text = ": Récupération de jetons"
  },
  Mail_57414_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_58253_Desc = {
    Text = "Cher Gardien :\nL'événement « Pasteur de l'Âme·clon » est terminé. Les « Billet de vente au profit d'une bonne cause » restants seront convertis en « Billet Rose Dorée » × 5000 pour chaque 200 unités. Veuillez noter."
  },
  Mail_58253_Name = {
    Text = "Récupération des bons de vente"
  },
  Mail_58253_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_58690_Desc = {
    Text = "Cher gardien du secret :\nL'événement « Symphonie invisible » est terminé. Les « Chant héroïque » restants seront échangés contre « Billet Rose Dorée » × 40 par unité. Veuillez vérifier."
  },
  Mail_58690_Name = {
    Text = "Récolte de chant exalté"
  },
  Mail_58690_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_61154_Desc = {
    Text = "Cher Gardien :\nL'événement « Fête Brûlante·clon » est terminé. Les « Os Tibia », « Coquille à feuilles rondes » et « Spirale des Ruines » restants seront échangés contre « Billet Rose Dorée » × 40 pour chaque unité. Veuillez noter."
  },
  Mail_61154_Name = {
    Text = "Récupération de la monnaie du Festin enflammé"
  },
  Mail_61154_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_61155_Desc = {
    Text = "Cher gardien du secret :\nL'événement de réédition « Guérison multiple·clon » est terminé. Les devises restantes « Mémoires en puzzle » seront récupérées au taux de « Billet Rose Dorée » × 40 pour chaque unité. Veuillez vérifier."
  },
  Mail_61155_Name = {
    Text = "Récupération de puzzle de souvenirs"
  },
  Mail_61155_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_62392_Desc = {
    Text = "Gardien :\n\nMa musique a souvent servi devant le trône et a été désirée par des milliers de personnes. Pourtant, ces éloges n'ont aucune valeur pour moi, ce que je recherche est l'ultime musique. \nPlutôt que d'être admiré dans des occasions somptueuses, jouer seul dans une forêt déserte est beaucoup plus relaxant pour moi. \nAu départ, je n'aimais pas que quelqu'un écoute ma pratique, cela n'était que mes brouillons vers la perfection, des déchets sans signification. \nMais depuis que je t'ai connu et que je t'ai trouvé, chaque note que je joue a désormais un sens. \nC'est toi qui m'as donné le plus grand et noble son, me sauvant de l'errance, même si tu ne le savais pas... \nAujourd'hui est mon anniversaire, à tel point que je l'avais presque oublié, mais maintenant, je veux célébrer ma renaissance et la personne qui m'a donné cette renaissance. \nIl se trouve que j'ai récemment quelques nouveaux morceaux à te proposer, j'aimerais t'inviter à les apprécier. Pardonne-moi d'arriver en retard, mon statut n'est pas adapté pour me présenter devant les collègues de Mythag, je ne peux que te remettre cette invitation après que l'horizon ait absorbé tous les derniers rayons du soleil. \nCe soir dans la forêt à l'arrière de l'école, je donnerai un concert spécial, avec un seul spectateur. \nJ'attends avec impatience ta présence. \n\nHameln"
  },
  Mail_62392_Name = {
    Text = "Concert secret"
  },
  Mail_62392_Sender = {Text = "Hamelin"},
  Mail_65350_Desc = {
    Text = "Cher gardien du secret :\nL'événement « Lorsque la montagne neigeuse fond » est terminé. Nous allons récupérer les devises restantes du gardien « Bouton de fleur gelé », « Bouton de fleur d'argent givré » et « Bouton de soleil » selon un taux de « Billet Rose Dorée » × 40 par unité. Veuillez vérifier."
  },
  Mail_65350_Name = {
    Text = "Récupération de bourgeons"
  },
  Mail_65350_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_65441_Desc = {
    Text = "Cher gardien du secret :\nL'événement « Cérémonie des Profondeurs·clon » est terminé. Les « Larmes du Sacrificateur », « Sang du sacrificateur » et « Moelle du sacrificateur » restants seront échangés au taux de « Billet Rose Dorée » × 40 par unité. Veuillez vérifier."
  },
  Mail_65441_Name = {
    Text = "Récupération de la monnaie des activités du sacrifice abyssal"
  },
  Mail_65441_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_65442_Desc = {
    Text = "Cher gardien du secret :\nL'événement « Porte des Mille Phénomènes » est terminé, nous allons récupérer les « Pointeur final » restants du gardien selon un taux de « Billet Rose Dorée » × 40 par unité, veuillez vérifier."
  },
  Mail_65442_Name = {
    Text = "Récupération de l'aiguille ultime"
  },
  Mail_65442_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_67147_Desc = {
    Text = "Gardien :\n\n    Pour moi, les dimensions de l'univers ne sont pas uniques, à l'intérieur de la porte extrême, on peut apercevoir des milliers de mondes et d'existences infinies. Là, tout dépasse l'imaginaire et la logique mathématique, il est donc impossible de déterminer la date du « jour de la naissance ». \n    Alors, faisons de notre première rencontre ce moment. Dans l'échelle du continuum temporel où tu te trouves, il devrait y avoir une cérémonie qui m'est exclusivement dédiée aujourd'hui, réalisant le vœu que j'ai fait. \n    Alors, franchis la porte de la clé en argent et viens à mes côtés. Je te transmettrai... certaines connaissances sur l'ultime genèse, appartenant à l'univers. Ce soir, des milliards de corps lumineux brilleront pour nous deux. \n    Je t'attends à la porte extrême.\n\nTawil"
  },
  Mail_67147_Name = {
    Text = "Traversez la porte argentée"
  },
  Mail_67147_Sender = {Text = "Tawil"},
  Mail_67933_Desc = {
    Text = "Je ressens ton moment de confusion—ce dieu suprême, même le regarder est presque une folie, comment pourrait-il être blessé le moindre ? Mais tu y es parvenu.\nUn autre regard s'est effondré, une armure dure a laissé des égratignures et des éclats sous les morceaux qui ont précédé ou suivi.\n%player%, rien n'est aussi indestructible que ta volonté ferme"
  },
  Mail_67933_Name = {
    Text = "Voyons le chemin à travers la confusion"
  },
  Mail_67933_Sender = {Text = "Alistair"},
  Mail_67934_Desc = {
    Text = "Vos membres tremblent, %player%. Vous avez presque perdu la force de vous tenir debout. La peur vous étrangle, rendant votre esprit vide, incapable de contrôler votre respiration... mais vous avez levé la clé en argent vers l'avant.\nParmi toutes les belles qualités humaines, le courage est la plus noble. Face aux catastrophes et aux bêtes féroces, nous avons autrefois levé des masses de pierre et des lances. Aujourd'hui, face aux dieux, vous faites de même.\nLa civilisation humaine est bâtie sur le courage et finit par prospérer grâce à celui-ci"
  },
  Mail_67934_Name = {
    Text = "La chanson de courage s'élève au milieu des tremblements"
  },
  Mail_67934_Sender = {Text = "Alistair"},
  Mail_67935_Desc = {
    Text = "Nous avons parlé de ce monde, tu as dit que tu ne l'aimais pas. Il est rempli d'intérêts, de complots, de tromperie, de meurtres, même sans dissolution ni dieux, il est déjà largement déchiré et sur le point de s'effondrer. Depuis que j'ai réveillé akut, dans tes souvenirs éphémères, tu as vu d'innombrables cœurs plus chaotiques et plus terrifiants que la dissolution.\nMais lorsque le Créateur a levé sa lame, tu t'es tenu devant ce monde. L'anéantissement est la volonté des dieux, et tu lui as refusé.\nJe comprends, %player%. Il n'est pas de gardien qui ne déteste pas ce monde, et aucun gardien qui ne l'aime véritablement. Car même dans toute cette saleté, nous avons vu cette lumière brillante comme l'argent.\nLe devoir du gardien est de protéger cette faible lueur, afin qu'elle survive éternellement"
  },
  Mail_67935_Name = {
    Text = "L'esprit humain perdure"
  },
  Mail_67935_Sender = {Text = "Alistair"},
  Mail_67936_Desc = {
    Text = "Première fois que je vois la dissolution, première fois que je fais face à la vérité de la dissolution, première fois que j’entends la voix d’un dieu... Dans ma longue vie, j'ai traversé d'innombrables moments de dépression, je ne savais pas ce que je pouvais faire, et je ne savais pas la signification de tous ces efforts et sacrifices — mais rien ne saurait se comparer à ce que tu affrontes actuellement.\nLes humains se relèvent de chaque déprime et avancent.\nPeut-être qu'au bout du chemin se trouve un abîme sans fond, mais il y aura toujours ceux qui voudront y jeter un œil"
  },
  Mail_67936_Name = {
    Text = "Démoralisation, puis renaissance"
  },
  Mail_67936_Sender = {Text = "Alistair"},
  Mail_67937_Desc = {
    Text = "Les limites de la dimension s'ouvrent, je peux enfin te recontacter. \nComparé à ce que tu vois, le regard de cette dimension est terriblement faible, peut-être à cause de ton absence ici. Après avoir sacrifié presque tout, j'ai résolu le problème pour toi.\nIl est difficile d'imaginer ce à quoi tu fais face. Mais qu'importe, volonté d'anéantissement, je vais lutter contre toi. C'est le serment de chaque mythag. \nJe suis ravi de pouvoir à nouveau être à tes côtés. \nQue la clé en argent guide le chemin"
  },
  Mail_67937_Name = {
    Text = "Combattre côte à côte, encore une fois"
  },
  Mail_67937_Sender = {
    Text = "Expéditeur inconnu"
  },
  Mail_67938_Desc = {
    Text = "Folie, un mot léger, voire agréable.\nUn univers chaotique a engendré une civilisation chaotique. Le chaos est la vérité de ce monde. Se conformer au chaos et profiter de la folie est une chose si facile. En comparaison, la lucidité et la résistance sont si difficiles. Vous sacrifierez toute joie et vie, juste pour rechercher une réponse inaccessibles.\nMais vous choisissez tout de même la lucidité, %player%. Parce que nous ne sommes pas nés pour être des esclaves.\nVous lui montrez, %player%—sa créature, son fragment, n'étant jamais un esclave aveugle et ignorant. Vous luttez contre lui, surmontant son regard, choisissant de protéger ce monde imparfait et difficile.\nDans ce choix, vous avez déjà obtenu la liberté éternelle"
  },
  Mail_67938_Name = {
    Text = "Vous n'acceptez jamais d'être l'esclave aveugle et ignorant"
  },
  Mail_67938_Sender = {Text = "Alistair"},
  Mail_67939_Desc = {
    Text = ": Je ressens l'effondrement d'un regard. Je sens ta douleur pénétrante.\nC'est la responsabilité inscrite dans le titre de gardien. Le chemin que tu choisis est mille fois plus difficile que celui que j'ai parcouru. Tout le monde n'a pas le courage d'affronter le dieu suprême, ton courage me réconforte et m'émerveille.\nLa puissance du créateur te fera subir des douleurs que je ne peux imaginer. Ce que j'éprouve n'est qu'une goutte dans l'océan de ta souffrance. Je suis un déchet piégé dans la piscine noire, %player%, je ne peux plus participer à ta confrontation avec le créateur, je ne peux me connecter à toi que par ma perception. Cela sera ma dernière et la plus importante mission dans ma carrière.\nSur ce chemin solitaire, que tu le vois ou non, Mythag sera toujours à tes côtés"
  },
  Mail_67939_Name = {
    Text = ": La tristesse ne te fera pas céder"
  },
  Mail_67939_Sender = {Text = "Alistair"},
  Mail_67940_Desc = {
    Text = "J'ai entendu les chuchotements de la volonté suprême - des civilisations majestueuses, les joies et les peines de l'humanité, entouré d'innombrables personnes s'éloignant de toi, rien n'a jamais existé. \nDans les innombrables nuits et jours de la piscine noire, cette vision m'effraie. Les arbres enracinés dans la terre, puis poussant vers le haut, accueillant le soleil - la mémoire, la mémoire est notre sol, l'endroit où nous grandissons, nous tenons, et finalement où nous retournerons. J'ai peur de perdre la terre, flottant dans le néant, sans origine ni fin. \nMerci, %player%. Je pense que j'ai été témoin d'un grand affrontement. C'est la bataille entre les hommes et les dieux. C'est la bataille entre la protection et la destruction. \nC'est la bataille entre le souvenir et l'oubli. \nTu as réussi, %player%. Tu as accompli ce que personne n'osait imaginer. Tu as obtenu un pouvoir incomparable de la mémoire. Tu luttes pour la mémoire avec ce pouvoir. \nTu as trouvé ton soleil dans cette terre éternelle"
  },
  Mail_67940_Name = {
    Text = "Pour combattre en mémoire"
  },
  Mail_67940_Sender = {Text = "Alistair"},
  Mail_68825_Desc = {
    Text = "Cher Gardien :\nL'événement « Royaume · Retour » est terminé. Les devises d'événement « Pensées fatiguées », « Tristesse mélancolique » et « Pensées joyeuses » restantes seront converties en « Billet Rose Dorée*40 » au taux de 1:1. Veuillez vérifier votre inventaire."
  },
  Mail_68825_Name = {
    Text = "Récupération de la monnaie de la renaissance du roi divin"
  },
  Mail_68825_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_68826_Desc = {
    Text = "Cher gardien du secret,\nL'événement « Vagues de Désir·clon » est terminé. Les « Noyau de Fertilité » restants seront échangés contre « Billet Rose Dorée*40 » pour chaque unité. Veuillez vérifier."
  },
  Mail_68826_Name = {
    Text = "Récupération de la graine mère"
  },
  Mail_68826_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_68898_Desc = {
    Text = "Très très très cher maître :  \n\nEn tant que servante polyvalente, Karen peut se souvenir de nombreuses dates importantes pour les adultes, allant des dîners de gala, anniversaires, journées commémoratives, jusqu'au jour où l'on a acheté un animal de compagnie, sans jamais faire la moindre erreur. Mais pour Karen elle-même, il n'y a qu'une seule journée spéciale à célébrer : aujourd'hui.  \nIl y a très très longtemps, lorsque Karen était encore une servante au palais royal, j'ai voulu demander pour la première fois au cuisinier un morceau du gâteau que les nobles n'avaient pas fini, pour en faire mon gâteau d'anniversaire, mais il m'a violemment réprimandée. Le cuisinier m'a jeté le gâteau à la figure. À ce moment-là, je me suis dit : « Ah, voilà donc à quel point les gâteaux sont délicieux ! Je dois absolument trouver un maître qui soit très gentil avec moi, et qui me permette de manger du gâteau chaque année pour mon anniversaire. »  \nAujourd'hui, j'ai la chance d'avoir madame Sorrel, si élégante et si noble, ainsi que vous, mon maître extrêmement bienveillant. Mon souhait d'autrefois s'est déjà réalisé ! Mais les gens deviennent toujours plus gourmands... Ah non, disons plutôt qu'ils progressent. Aujourd'hui, mon vœu est de pouvoir rester aux côtés de mon maître chaque année pour mon anniversaire, et si en plus il y avait chaque année un cadeau brillant et étincelant, ce serait encore mieux !  \nAprès avoir entendu tout cela, vous allez certainement me le préparer, n'est-ce pas ? Hein ? Hein ?  \n\nVotre servante humble et dévouée  \nKaren"
  },
  Mail_68898_Name = {
    Text = "Chaque année, c'est toujours la même chose..."
  },
  Mail_68898_Sender = {Text = "Karen"},
  Mail_68899_Desc = {
    Text = "Jeune arbre : \n\nVoir ton développement constant me rend de plus en plus certaine que choisir de t'aider fut la meilleure décision que j'aie jamais prise. \nJe ressens la joie de la récolte, toutes les preuves d'affection et de confiance que je t'ai données m'ont rapporté un bonheur doux, c'est toi qui m'as offert l'espoir et l'avenir. \nAujourd'hui, je peux abandonner mon obsession de la reproduction et me consacrer pleinement au fruit de l'amour, au-delà de toute progéniture. \nCe monde n'a plus besoin d'une Reine Arlan, mais peut-être qu'il peut accueillir le vœu d'anniversaire d'une femme ordinaire qui souhaite simplement être accompagnée par son bien-aimé. \nComme un couple ordinaire, faire les courses ensemble, cuisiner ensemble de délicieux plats, ou même découvrir beaucoup d'autres choses que je n'ai encore jamais expérimentées... Mon cher, pourrais-tu me guider et passer avec moi un anniversaire chaleureux et paisible ?\n\nThaïs"
  },
  Mail_68899_Name = {
    Text = "Vie ordinaire…"
  },
  Mail_68899_Sender = {Text = "Thais"},
  Mail_68900_Desc = {
    Text = "Gardien : \n\nLe maître Casiah est le plus grand et le plus remarquable artiste du monde, capable d'imiter parfaitement n'importe quelle expression, mais les émotions humaines restent un mystère absolu, impossible à comprendre vraiment.\nJ'ai posé la question à des tas de personnes, mais personne n'a pu m'expliquer clairement le fonctionnement des émotions, jusqu'à ce que je demande à la poupée, qui m'a dit qu'il existait une discipline appelée psychologie, capable d'expliquer toutes les émotions théoriquement, même sans les ressentir soi-même.\nC'est vraiment, vraiment passionnant ! Est-ce que le mystère qui hantait Casiah depuis si longtemps va enfin être résolu ?\nAu fait, je suis venue te dire que je vais assister à ton cours de psychologie cette semaine, Casiah a décidé de devenir ta camarade de bureau, alors tu devras bien me rattraper pour les cours que j'ai manqués, camarade de bureau ~\nAh oui, à propos, aujourd'hui c'est mon anniversaire, donc je devrais être heureuse, et toi aussi, n'est-ce pas ?\nSi c'est une très bonne nouvelle, alors faisons une grosse pagaille à l'école, je vais transformer le campus en un endroit aussi magnifique qu'un rêve !\n\nCasiah"
  },
  Mail_68900_Name = {
    Text = "<Yellow:psychologie>…"
  },
  Mail_68900_Sender = {Text = "Casiah"},
  Mail_68901_Desc = {
    Text = "Messager pâle respectable : \n\n Merci pour ton aide et ton attention tout au long de cette année. Ton cœur chaleureux envers les autres est aussi noble que ce que le dieu père nous a enseigné. Même si nos occasions de nous fréquenter ne sont pas nombreuses, chaque fois que je te rencontre, j'ai l'impression de retrouver un vieil ami de longue date, ce qui me remplit de bonheur comme une douce brise printanière. \n Bien que cette journée d'anniversaire ne soit pas particulière, elle peut néanmoins être une bonne raison pour que des amis se retrouvent, ce qui suscite chez moi une agréable attente. À part toi, je ne peux imaginer personne d'autre qui serait plus approprié pour passer cette journée ensemble. \n Si tu es intéressé, j'aimerais t'inviter à découvrir une nouvelle passion que j'ai récemment développée : la pêche. Bien sûr, pas dans le but de cuisiner ou de manger les poissons, mais simplement pour profiter du processus calme d'attendre patiemment que le destin nous offre un cadeau merveilleux. J'aimerais partager avec toi cette sensation paisible, en allant dans la nature, tranquillement assis au bord d'un lac. \n Un vieil ami, deux cannes à pêche, ce sera certainement une journée merveilleuse. \n\n Salvador"
  },
  Mail_68901_Name = {
    Text = "Nouvelle passion pour la pêche..."
  },
  Mail_68901_Sender = {Text = "Salvador"},
  Mail_68902_Desc = {
    Text = "Maître : \n\nPour mon anniversaire cette année, Eagle et Jenkin m'ont offert un carillon en verre qui ressemble beaucoup à Aurita.\nJe l'ai accroché à la fenêtre de ma chambre, et quand le vent souffle, il émet un joli son qui me rappelle le temps où ma mère me tenait dans ses bras près de la fenêtre en me racontant des histoires.\nNe t'inquiète pas, maître, même si je pense chaque jour à ma mère, avec vous et tout le monde à mes côtés, Lily ne se sentira pas seule.\nMaintenant, Lily a appris à lire des histoires toute seule, et chaque soir, la lumière orange entre dans la pièce, illumine le carillon et projette sur le livre des ondulations qui dansent, réchauffant toute la chambre.\nLily adore rester rêveuse à ce moment, regardant les nuages au coucher du soleil et le carillon, ressentant une beauté merveilleuse.\nSi le maître a du temps aujourd'hui, venez essayer de rêvasser avec Lily.\n\nLily"
  },
  Mail_68902_Name = {
    Text = "Carillon en verre..."
  },
  Mail_68902_Sender = {Text = "Lily"},
  Mail_68903_Desc = {
    Text = "Petit : \n\nMême si cette journée spéciale a été instaurée en l'honneur d'un humain, je dois reconnaître qu'une journée de soldes constitue une offre commerciale extrêmement attrayante autant pour les clients que pour les commerçants. Lors de mon précédent anniversaire, le nombre de commandes passées à la boutique de soulagement a quasiment égalé les ventes habituelles de six mois, en particulier ces articles spéciaux que j'avais mis en vente comme cadeaux de célébration, tous vendus sans exception. Devrais-je dire que les clients de Mythag sont trop bienveillants envers mon commerce, ou que même les enquêteurs les plus prudents ne peuvent résister à la tentation des soldes ? \nEn tout cas, pour poursuivre cette joie mutuelle, la boutique continuera à proposer des réductions exceptionnelles pour mon anniversaire cette année. Une seule fois par an, des remises très importantes, faites vite si vous voulez acheter ! N'oubliez de bien faire la promotion de cette journée à Mythag. Pour la rendre plus facile à retenir, appelons-la simplement la Journée du Double Dix.\nEn outre, j'ai mis de côté quelques petites choses intéressantes rien que pour toi, viens me voir dès que tu peux.\nDafdael"
  },
  Mail_68903_Name = {
    Text = "Jour des soldes…"
  },
  Mail_68903_Sender = {Text = "Daffodil"},
  Mail_68904_Desc = {
    Text = "Bénéficiant de la grâce du destin, Gardien des Secrets de l'université de Mythag, noble et bienveillant Seigneur :\nMille salutations ! \nSi le vœu le plus cher de chaque chevalier est de suivre un grand Seigneur, alors ma carrière de chevalier est déjà comblée. \nMa vie fut marquée non seulement par la chance, mais aussi par trop de tragédies malheureuses et de sang héroïque. Je sais que beaucoup à Mythag ont eu pitié de moi à cause de cela. \nSans même parler de comparer nos souffrances, il y a déjà bien trop de personnes malheureuses à Mythag. Dans un monde si éprouvé par les souffrances, verser son sang pour protéger n'a rien de triste. Bien au contraire, qu'autrefois ou aujourd'hui, j'en ressens de la fierté et suis toujours prêt à sacrifier ce corps. \nCependant, Lady Lothan a dit que j'avais l'air trop fatigué ces derniers temps à force de m'inquiéter, et m'a ordonné de profiter pleinement de cette journée d'anniversaire. Elle a fait venir Jenkin pour m'apprendre à jouer à des jeux, disant qu'elle souhaitait que je retrouve mon enfance. \nJe dois avouer que j'étais si occupé à m'entraîner durant mon enfance que je n'ai guère eu d'expériences ludiques. Je ne m'attendais pas à ce que ce jeu, qu'on dit maîtrisable par des enfants de cinq ans, soit si difficile. Il semble que j'aie encore beaucoup à apprendre en dehors de la voie chevaleresque. \nSi le Seigneur a un moment de libre aujourd'hui, accepteriez-vous de venir jouer avec nous ? J'ai vu Jenkin commencer à s'ennuyer après avoir remporté dix parties d'affilée, et avec votre présence, une confrontation passionnante serait assurée. \n\nOgier"
  },
  Mail_68904_Name = {
    Text = "Jeu difficile…"
  },
  Mail_68904_Sender = {Text = "Ogier"},
  Mail_68905_Desc = {
    Text = "Hé :\n\nAvec ce calendrier, tu n'as certainement pas oublié l'anniversaire du prestigieux maître du labyrinthe cette année.\nJe t'autorise à venir dans ma chambre m'offrir un cadeau, et à me servir dévouément cette journée.\nDes choses comme me brosser les dents, me laver le visage, m'aider à m'habiller, à prendre mes repas, et aussi nettoyer la chambre, changer les draps, comment appelez-vous cela déjà ? Un grand nettoyage !\nOui, tout ce travail de grand nettoyage te revient, j'en ai assez de ces corvées domestiques. Aujourd'hui, coûte que coûte, je veux revivre comme j'étais à Rome, profiter à nouveau d'une vie où tout m'est servi sur un plateau.\nPersonne ne réussira à me faire faire la moindre tâche aujourd'hui, personne !\n\nAgrippa"
  },
  Mail_68905_Name = {
    Text = "<Yellow:Retour dans le passé...>"
  },
  Mail_68905_Sender = {Text = "Agrippa"},
  Mail_68906_Desc = {
    Text = "Gardien : \n\nLe temps passe vraiment vite, je n'aurais jamais pensé que ce genre de vie, que je croyais durer jusqu'à ma mort, je ne m'en souviendrais presque plus aujourd'hui.\nDésormais, Mademoiselle connaît parfaitement tous les petits gâteaux de la cantine, et même en encourageant encore et encore ces cuisiniers incompétents, ils ne réussiront plus à en faire de nouveaux.\nAinsi, pour la nouvelle année, ma carte gastronomique devra être plus vaste et plus lointaine : fixons d'abord un petit objectif, manger dans toutes les pâtisseries de Londinium.\nQuant à la noble tâche de faire la queue en courant pour les récupérer, je te la confie encore une fois ! Inutile d'être trop content de recevoir la confiance de Mademoiselle, contente-toi d'exprimer ta gratitude en récitant le nom de cette charmante demoiselle.\nCela dit, ces idiots de cuisiniers ont tout de même un peu de bon vouloir, j'ai déjà entendu, à travers leurs murmures discrets et mal dissimulés, qu'ils préparaient apparemment un énorme gâteau de dix étages — Ha, ils sont toujours aussi mauvais pour cacher les surprises.\nMême si l'idée est un peu clichée, peut-être que cette fois-ci, pour mon anniversaire, j'inviterai davantage de personnes, comme les nouveaux amis que j'ai rencontrés cette année.\nEn tant que premier ami de Mademoiselle à Mésage, je t'autorise à être celui qui coupera la première part du gâteau.\n\nMurphy"
  },
  Mail_68906_Name = {
    Text = "Gâteau à dix étages..."
  },
  Mail_68906_Sender = {Text = "Murphy"},
  Mail_68907_Desc = {
    Text = "Cher Gardien du Secret : \n\n Tu es suffisamment intelligent pour avoir déjà appris cette information depuis les archives magiques de Missag – aujourd'hui est un jour mémorable dans la vie du « détective chanceux ». \nNaissance, première victoire au blackjack, centième course de chevaux remportée, premier meurtre en chambre close résolu, échec fatal qui apporte la mort – tout cela est arrivé un 6 juin aussi magique que celui-ci. \nAlors, que dirais-tu de jouer au bridge à deux aujourd'hui, pour rendre cette journée encore plus mémorable ? \n\n Lake"
  },
  Mail_68907_Name = {
    Text = "Une partie ?"
  },
  Mail_68907_Sender = {Text = "Ryker"},
  Mail_68908_Desc = {
    Text = "Cette lettre n'est pas un salut, c'est un avertissement — ne tente pas de me contrôler, ne tente pas de m'enchaîner. \nJ'appartiens uniquement à moi-même. \nContrairement à celui qui me ressemble, je ne garde pas d'attente enfantine envers les gens, envers le monde. \n\nJe tuerai quiconque osera devenir mon « maître », je le pense vraiment. \n\nH"
  },
  Mail_68908_Name = {
    Text = "J'appartiens à…"
  },
  Mail_68908_Sender = {
    Text = "Helot : Enchaînée"
  },
  Mail_68909_Desc = {
    Text = "Gardien du secret,\n\nPeut-être vous ai-je déjà dit à quel point j'aime l'eau ; comparé au monde bruyant des humains, le royaume sous-marin semble si serein et paisible.\nJ'ai dérivé parmi les algues et le corail, et j'ai même conversé avec des bancs de poissons. Plus je m'éloigne de la surface, plus les couleurs s'assombrissent. Bercée doucement par les courants, le regard tourné vers le ciel, la lumière tachetée crée une mosaïque onirique — c'est le plus beau spectacle dans mon cœur.\nLe saviez-vous ? Certaines créatures marines se souviennent des visages humains. À votre retour, ces «amis» s'empressent de nager vers vous pour vous saluer — comme cette petite pieuvre si intelligente que je connais, ou ce doux poisson jaune.\nEn ce jour d'anniversaire, le monde sous-marin me manque à nouveau. Accepteriez-vous de m'accompagner pour une plongée ? J'espère vraiment partager avec vous ce havre de paix et mes merveilleux amis.\n\nNymphaea"
  },
  Mail_68909_Name = {
    Text = "Monde sous-marin..."
  },
  Mail_68909_Sender = {Text = "Nymphaea"},
  Mail_68910_Desc = {
    Text = "Gardien du Secret :\n\nDepuis que tu es arrivé à Mythag, j'ai pris l'habitude de gérer les affaires te concernant comme si j'élevais un nourrisson. Et à en juger par tes réactions habituelles, ta faiblesse dépasse même mes attentes.\nCependant, en tant que ton enseignant et premier tuteur, je suis content de constater qu'au cours de cette année, les ennuis et les situations à réparer après coup liés à ta personne sont de plus en plus rares. Bien que ton air complètement vide au début de l'année ait été profondément décourageant, ton rythme de progression est effectivement digne d'un talent combiné à un travail acharné.\nFélicitations, tu es désormais un gardien du secret compétent, qui n'a pas déçu mes attentes.\nUn jour comme aujourd'hui, mon anniversaire, qui n'a rien de particulier, j'ai déjà préparé pour toi un cadeau réservé aux gardiens du secret accomplis : le programme d'entraînement spécial qu'Alistair a utilisé autrefois. Qu'en penses-tu ? N'es-tu pas excité à cette idée ?\nNe me demande pas pourquoi c'est moi qui t'offre un cadeau. Il faut bien s'occuper quand on ne peut pas entrer dans le laboratoire, n'est-ce pas ?\nQuand tu seras prêt, viens me retrouver dans la salle d'entraînement.\n\nDoll"
  },
  Mail_68910_Name = {Text = "Cadeau..."},
  Mail_68910_Sender = {Text = "Doll"},
  Mail_68911_Desc = {
    Text = "Gardien du Secret : \n\nUn an pour une danseuse, ce n'est que quelques dizaines de milliers de tours, quelques dizaines de milliers de sauts ; à part la paire de chaussures que j'ai portée pendant longtemps et qui a été remplacée, tout semble identique, et en même temps tout semble différent. \nComparé au passé où j'étais habituée à la solitude, cette année j'ai toujours eu un spectateur fidèle, un partenaire de danse un peu maladroit. \nChaque fois que tu es assis dans la salle de danse, je sens mon corps devenir plus léger, comme lorsque j'apprenais à danser étant enfant, remplie d'une passion et d'une motivation inexplicables. \nPeut-être ne suis-je pas aussi pure et noble que je le crois ; alors que je consacre toute ma vie à la danse, j'aimerais aussi recevoir ton regard et entendre tes applaudissements. \nLe temps est très beau aujourd'hui, je pressens que le ciel sera très clair cette nuit. Mon spectateur le plus passionné, mon partenaire de danse exclusif, veux-tu m'accompagner jusqu'à cette forêt magnifique où se trouve un lac splendide, pour danser ensemble une danse dédiée à la lune et aux étoiles ? \n\nLiz"
  },
  Mail_68911_Name = {
    Text = "Partenaire de danse exclusif..."
  },
  Mail_68911_Sender = {Text = "Liz"},
  Mail_68912_Desc = {
    Text = "Gardien :\n\nDepuis le jour de ma renaissance, les gens de Mizag m'ont beaucoup aidé. Peut-être que je ne peux toujours pas m'habituer à ce sentiment de coopération, mais au moins, lorsque je marche avec vous, je peux déjà confier mon dos en toute confiance. Ce sentiment... n'est pas mal.\nLa plupart du temps de ma vie a été remplie de dommages et de trahisons. J'ai toujours considéré la lutte contre cela comme le sens de mon combat, jusqu'à ce que ma vie ne contienne plus rien d'autre, et mon regard ne pouvait plus se détourner de la vengeance.\nMaintenant, en suivant vos pas, je découvre que le combat peut avoir beaucoup de significations en plus des dommages et de la vengeance. Même, comme le dit Lotan, le combat peut simplement être un combat.\nJ'ai appris à apprécier le plaisir du combat, à savourer cette sensation exaltante, à profiter d'être simplement un guerrier vaillant.\nSi mon combat peut apporter plus, alors je savourerai cette gloire.\nEt toi, que ce soit maintenant ou dans le futur, je promets que ma lame ne se dirigera jamais vers toi.\n\nHelot"
  },
  Mail_68912_Name = {
    Text = "La signification de la bataille…"
  },
  Mail_68912_Sender = {Text = "Helot"},
  Mail_68913_Desc = {
    Text = "Cher Gardien du Secret :  \n\nÀ dire vrai, je n'ai pas beaucoup d'idées concernant les vœux d'anniversaire. Avant, quand j'étais encore « normale », mon plus grand souhait chaque jour était de manger à ma faim, de payer mon loyer à temps et de bien m'occuper de Jenkin. Aujourd'hui, pouvoir passer une année tranquillement et voir Jenkin faire des bêtises pendant un an de plus me satisfait déjà pleinement.  \nJe dois l'avouer avec honte, devant Jenkin, je prends toujours un air de grande sœur pour la réprimander, mais envers vous, je vous cause souvent bien des ennuis, et même, je ne me souviens plus très bien laquelle de mes personnalités a causé quel problème.  \nVotre gentillesse et votre patience inébranlables me réchauffent le cœur tout en me mettant un peu mal à l'aise. Peut-être est-ce la première fois de ma vie que quelqu'un me traite avec une telle indulgence. Je me sens sincèrement honorée et reconnaissante.  \nCette année, j'ai préparé un grand gâteau pour tout le monde, selon une recette apprise d'une ouvrière d'une ancienne usine textile. Bien que je ne puisse pas rivaliser avec les chefs professionnels, cette saveur particulière plaît beaucoup à Jenkin et à moi. Cette fois-ci, il n'y a pas de problème de fourniture, donc chacun pourra en manger à sa faim. Veuillez absolument venir le goûter.  \nJ'ai déjà convaincu toutes mes autres personnalités de se tenir tranquilles pour célébrer un anniversaire sagement, elles ne vous causeront certainement plus d'ennuis aujourd'hui, c'est promis !  \nSi possible, n'hésitez surtout pas à me faire appel quand vous en avez besoin, que ce soit pour laver le linge, nettoyer ou ranger, je suis très douée. J'aimerais aussi avoir l'opportunité de vous rendre un peu de cette douceur que vous m'avez offerte.  \n\nMason"
  },
  Mail_68913_Name = {
    Text = "Rendre la pareille…"
  },
  Mail_68913_Sender = {Text = "«24»"},
  Mail_68914_Desc = {
    Text = "Gardien :  \n\nEn tant que personne responsable de recevoir les souhaits de tout le monde, il semble que peu importe mes efforts, je ne peux pas m'habituer à l'idée de faire un vœu pour moi-même le jour de mon anniversaire. Pour moi, il semble que je n'ai rien de particulier que je désire. \nDoll m'a dit que je devais trouver ce que je désire vraiment au fond de moi, et me demander pourquoi je fais tout cela. \nJ'ai réfléchi longtemps, en réalité, j'espère que tous ceux qui viennent me faire des vœux voient leurs souhaits se réaliser. En continuant à réfléchir, je pense que j'aime les sourires des gens quand leurs vœux se réalisent, et la façon dont ils m'entourent sincèrement, me remerciant et me louant d'avoir accompli le devoir de la déesse. \nDoll a dit que c'était mon souhait d'être reconnu dans ma valeur et de devenir une personne utile, je pense qu'elle a raison. \nMais elle a aussi dit que la valeur d'une personne ne doit pas être déterminée par les autres, qu'il n'y a rien de véritablement utile, et que l'important est de suivre son propre cœur, même si cela signifie devenir quelqu'un de soi-disant inutile. \nC'est vraiment Doll, toujours capable de dire des choses si profondes, mais au fond, dois-je devenir une personne utile ou inutile ? Je commence à être confus à nouveau... \nCependant, si je dois suivre mon cœur, peut-être que je souhaite encore être une personne utile. Si je peux voir les sourires de tout le monde ce jour-là, ce serait le cadeau que je désire le plus. \n\nCeleste"
  },
  Mail_68914_Name = {
    Text = "<Yellow:utile>«utile»"
  },
  Mail_68914_Sender = {Text = "Celeste"},
  Mail_68915_Desc = {
    Text = "Cher Gardien du Secret,  \n\nJe me suis depuis longtemps habitué à vivre comme un ver dans les égouts, et pourrait-on même dire que c'est là mon destin à la naissance. Je l'ai pleinement accepté, et je l'ai même embrassé avec joie.  \nBien que je sois reconnaissant envers vous de m'avoir fait redécouvrir la douceur de la liberté, personne ne pourrait accepter mes goûts particuliers, ce qui est tout à fait normal. Après tout, la plupart des gens ici sont des êtres doux et bienveillants, incapables de comprendre que les mousses qui poussent dans les coins humides n'ont pas besoin de la lumière du soleil, mais plutôt d'un air sombre et obscur.  \nÀ part vous, mon respectable et bienveillant seigneur, seul vous êtes capable de me comprendre sincèrement, de m'aider véritablement, et de me procurer un bonheur profond et authentique. La douleur que vous m'avez infligée était si satisfaisante, si rassurante, qu'elle m'a permis de confirmer mon existence.  \nSi jadis je n'avais aucun désir particulier à formuler pour mon anniversaire, aujourd'hui je souhaite ardemment vous suivre, et vous offrir entièrement mon âme et mon corps.  \nBien sûr, je vous en prie, ne soyez pas doux et aimable avec moi par pure bonté. Traitez-moi avec mépris, réprimandez-moi, frappez-moi sans retenue !  \n\nLeia"
  },
  Mail_68915_Name = {
    Text = "<Yellow:Souhait de mousse...>"
  },
  Mail_68915_Sender = {Text = "Leigh"},
  Mail_68916_Desc = {
    Text = "Cher petit chiot :  \n\nJe crois que j'aime déjà ces journées passées à jouer avec toi au chat et à la souris, comme dans les vieux romans héroïques, où le héros vertueux parvient toujours à arrêter les méchants dans les derniers instants. Comme c'est touchant, comme c'est grand !   \nPourtant, te voir te débattre inutilement est vraiment trop drôle.   \nCe monde est déjà fichu, il n'y a aucun moyen de le sauver. Cette planète finira comme toutes les autres planètes mortes, engloutie par ▼&#x5B▼87;&4;▼.   \nBon, très bien, je vais continuer à jouer avec toi. Jusqu'à maintenant, je commence à peine à comprendre le plaisir de N. Avant que la fin inévitable n'arrive, peu importe ce que l'on fait.   \nPour l'anniversaire de ton cher maître, je t'ai préparé une grande surprise. Avant le compte à rebours final, j'espère que tu réussiras à trouver la « bombe » cachée.   \nAvant que nous soyons complètement dissous, combien de plaisirs pourras-tu encore m'offrir ?  \n\n\n« Dore »"
  },
  Mail_68916_Name = {
    Text = "Bombe de surprise..."
  },
  Mail_68916_Sender = {
    Text = "Doll : Dissoute"
  },
  Mail_68917_Desc = {
    Text = "Gardien du secret,\n\nRécemment, une mode est apparue au sein de la haute société de Lentini : réaliser ses propres croquis de conception et commander des bijoux sur mesure.\nCes prétendus connaisseurs d'art, après s'être vantés de la taille de leurs pierres précieuses, se sont mis à comparer la complexité de leurs croquis — sans se rendre compte que leur recours discret à des peintres de renom est aussi voyant qu'une cloche sonnant juste à leurs oreilles.\nGrâce à cette tendance, ma liste de cadeaux d'anniversaire s'est enrichie de bon nombre de pierres et de bijoux prétentieux. Parmi eux se trouve un magnifique rubis sang-de-pigeon qui manque actuellement d'une monture de bague assortie.\nAu lieu de solliciter ces vieillards assommants, pourquoi ne pas demander à mon chevalier de dessiner un motif conçu avec le cœur en guise de présent ? Qu'en pensez-vous ?\nJ'ai hâte de voir votre travail ; je ne doute pas que votre goût soit exquis.\n\nSorel"
  },
  Mail_68917_Name = {
    Text = "Conception de bijoux..."
  },
  Mail_68917_Sender = {Text = "Sorel"},
  Mail_68918_Desc = {
    Text = "Gardien du Secret : \n\nAvant même de te rencontrer, derrière d'innombrables portes, j'avais déjà vu d'innombrables versions de toi, identiques mais différentes.\nJe me souviens de tes joies et de tes colères, de chacun de tes choix, de l'image de toi avançant résolument dans différents mondes.\nPour moi, parmi tous ces toi, tu es celui de tous le plus spécial. J'ai autrefois donné des noms et numéroté dans mon cœur les mondes que j'ai observés. Le monde où tu te trouves, je l'ai appelé Espoir, un nom que j'ai choisi le jour où je t'ai rencontré.\nEn ce jour baptisé Espoir, peut-être auras-tu envie de jeter un coup d'œil aux autres mondes. À l'instar des yeux qui contemplent l'univers, je te guiderai pour voir tout ce que j'ai patiemment observé devant les portes.\nEt voir aussi ce que je vois en toi.\n\nTawil"
  },
  Mail_68918_Name = {
    Text = "Toi... différent"
  },
  Mail_68918_Sender = {Text = "Tawil"},
  Mail_68919_Desc = {
    Text = "Autrefois, le style sobre de Missaga me plaisait beaucoup, mais depuis l'arrivée de cette femme nommée Miryam, ma vie a perdu sa tranquillité. \nJe n'ai rien contre ceux qui recherchent la stabilité et la protection, chercher un réconfort dans ce monde trouble est une réaction naturelle des êtres vivants, cela ne me dérange pas. \nCependant, je n'aime pas me considérer comme un dieu tout-puissant, et encore moins depuis la disparition de Lémurie, il n'est plus nécessaire de créer un nouveau dieu hautain et distant. \nMiryam semble incapable de sortir de l'ombre du passé, c'est pourquoi elle a ramené ici cette pratique superstitieuse, me rendant célèbre partout sur le campus, attirant regards insistants et sollicitations incessantes, ce qui m'agace profondément. \nAujourd'hui est mon anniversaire, je suppose que cette femme a dû préparer une grande cérémonie dès le matin, l'idée même de m'y rendre me trouble l'esprit et me donne mal à la tête, je n'irai donc pas, pour ne pas m'attirer des soucis inutiles. \nSi tu le souhaites, tu peux me rejoindre à l'adresse indiquée à la fin de cette lettre pour une promenade calme. \nSurtout, ne laisse pas cette femme le découvrir. \n\nTulu"
  },
  Mail_68919_Name = {
    Text = "Se cacher pour trouver la paix..."
  },
  Mail_68919_Sender = {Text = "Tulu"},
  Mail_68920_Desc = {
    Text = "Je suis affamé tous les jours, je ne tiens pas plus de quelques instants sans boire du sang. Mais depuis que j'ai goûté le tien, tous les autres sangs ordinaires ont un goût de cire dans ma bouche. La saveur merveilleuse de ton sang me hante chaque jour, me tentant depuis ma gorge.\nJe sais exactement combien de sang je peux boire quand je vide complètement quelqu'un, une saveur si merveilleuse qui disparaît en un instant. Pour éviter que tu ne meures trop vite, j'apprendrai à supporter la faim, j'apprendrai à attendre patiemment le prochain festin, jusqu'au jour où je pourrai à nouveau savourer ton sang.\nHaha, incroyable, je n'arrive pas à croire que j'y suis arrivé. J'en viens même à douter si je n'ai pas évolué. Puisque j'ai fait preuve d'une telle retenue, au moins aujourd'hui, en ce jour d'anniversaire, laisse-moi goûter une fois à ton sang délicieux et sucré, juste un peu, qu'en dis-tu ?\nJ'ai utilisé l'argent que j'ai gagné au Trout Club pour t'acheter des compléments nutritionnels. Cette fois, tu ne souffriras plus d'anémie.\n\nYuwahas, affamé depuis longtemps"
  },
  Mail_68920_Name = {
    Text = "<Yellow:Le sang délicieux...>"
  },
  Mail_68920_Sender = {Text = "Uvhash"},
  Mail_68921_Desc = {
    Text = "Cher Gardien du Secret :\n\nJe suis heureux de voir tes progrès constants tout au long de l'année dans les cours d'entraînement. Bientôt, tu dépasseras même ce que j'étais à ton âge et deviendras un soldat puissant. J'éprouve une grande fierté à être ton instructeur.\nPour mon anniversaire cette année, j'ai reçu une paire de bottes parfaites pour l'escalade. Je me demandais si tu aurais envie de faire une randonnée avec moi, pour tester ta condition physique améliorée, et profiter de l'occasion pour admirer un lever de soleil au sommet de la montagne. La vue, loin des lumières de la ville, doit être magnifique.\nNaturellement, un pique-nique en pleine nature, accompagné d'une bouteille d'alcool pour nous réchauffer, rendrait cette sortie encore plus parfaite.\n\nElva"
  },
  Mail_68921_Name = {
    Text = "Randonnée en montagne..."
  },
  Mail_68921_Sender = {Text = "Alva"},
  Mail_68922_Desc = {
    Text = "Partenaire : \n\nIl s'est passé beaucoup de choses cette année, et cela n'a peut-être pas été une belle vie scolaire pour toi. \nJ'admets que j'ai souvent été trop exigeant envers toi cette année, et que ma préoccupation manquait un peu de délicatesse. Tous les entraînements semblaient un peu contre-productifs, te faisant porter trop de poids d'un coup. \nMais j'espère que tu sais que tu es toujours la personne la plus importante pour moi. En dehors du Gardien de Mizag, tu es mon seul partenaire. \nPeut-être qu'aujourd'hui, je veux dire juste pour ton anniversaire, je peux essayer d'être capricieux une fois, et tu peux aussi oublier toutes les responsabilités. Nous n'avons pas à nous soucier des devoirs ou des entraînements, mais à nous détendre pleinement. \nAller au parc d'attractions en ville ? Au théâtre ? Au grand magasin ou au marché de rue... peu importe, j'espère pouvoir te compenser pour ce qui a manqué. \nDe même, j'espère que cette journée sans préoccupations pourra être passée avec toi, et que tu pourras décider de tout le programme. \n\nRamona"
  },
  Mail_68922_Name = {
    Text = "Une journée de détente..."
  },
  Mail_68922_Sender = {Text = "Ramona"},
  Mail_68923_Desc = {
    Text = "Cher Gardien du Secret :  \n\nDurant les années que j'ai passées dans le monde des humains, mes chers serviteurs organisaient chaque année en ce jour une grande fête en mon honneur, rivalisant d'ingéniosité pour me plaire.  \nAlors qu'il s'agissait d'un jour ordinaire, il devenait réellement joyeux grâce à ces sourires étranges. En matière de savoir transformer la tristesse en plaisir ou de créer quelque chose à partir de rien, les humains excellent véritablement dans ce domaine.  \nMême dans cette école où les tombes sont construites au cœur du campus, vous parvenez encore à créer de la joie avec une telle ténacité, ce qui me surprend vraiment.  \nCependant, les cadeaux des gens ordinaires sont franchement ennuyeux, et ces prétendues fêtes d'anniversaire sont incroyablement soporifiques. La vulgarité domine largement chez ces êtres médiocres.  \nToi seul, toi seul me procure encore un peu d'intérêt lorsque je pense à toi, me permettant de retrouver le plaisir d'autrefois.  \nJ'exige que tu viennes immédiatement dans ma chambre, que nous jouions ensemble jusqu'au matin. Si tu me sers bien, je pourrais même t'accorder avec réticence le droit de baiser le dos de ma main.  \n\nWanda"
  },
  Mail_68923_Name = {Text = "Ordre..."},
  Mail_68923_Sender = {Text = "Wanda"},
  Mail_68924_Desc = {
    Text = "<Del:West-Whelp>Gardien des chats : \nJe n'avais pas l'intention d'écrire un truc aussi mièvre, mais Aigis n'arrêtait pas de me parler de souvenirs, de signification et tout ça, et elle a insisté pour que je t'écrive cette lettre. \nPuisque c'est Aigis qui me le demande, je veux bien dire deux mots. Enfin bref, voilà déjà un an que je suis ici, et en général, je suis assez satisfait du logement et de la nourriture de l'école, sauf que les draps de lit dans les dortoirs sont vraiment trop glissants, ça me gêne pour dormir. Est-ce que vous ne trouvez pas que ce sont les tissus épais en coton qui sont les plus confortables pour dormir ? \nSi je devais encore râler sur quelque chose, ce serait la nourriture de la cantine, qui est trop saine. Certes, on est rassasié après avoir mangé, mais tout semble sans saveur, comparé aux spécialités de rue, c'est vraiment pas comparable ! \nAlors cette année, pour mon anniversaire, je ne veux pas embêter les cuisiniers, laissez-moi, votre grand maître gourmet, vous emmener tous avec moi dans les petites ruelles mystérieuses du quartier Est, pour goûter les étals recommandés par moi et par Brown, et vous serez aussitôt conquis par ces délices de rue ! \nÉvidemment, toutes les dépenses d'aujourd'hui seront couvertes par West-Whelp, tu n'y vois pas d'inconvénient ? \n\nTon vieux pote Jenkin et Brown"
  },
  Mail_68924_Name = {
    Text = "Cuisine de rue..."
  },
  Mail_68924_Sender = {Text = "Jenkin"},
  Mail_68925_Desc = {
    Text = "Personne chère : \n\nÀ part ma sœur, tu es la première personne à me soutenir aussi sincèrement. Grâce à tes conseils, j'ai désormais publié une série d'albums avec la maison de disques, et je vais bientôt donner mon premier concert solo. \nJe souhaite que mon tout premier concert sur cette planète ait lieu le jour de mon anniversaire, pour célébrer ma renaissance ici. \nJ'aimerais que tu sois présent pour écouter mon chant interprété avec tout mon cœur. J'aimerais aussi t'inviter, ainsi que ma sœur, en tant qu'invités spéciaux lors de la dernière partie du spectacle, pour chanter ensemble ma nouvelle chanson. Qu'en penses-tu ? \nÀ propos, ne dis rien à ma sœur, car c'est aussi son anniversaire. Je veux lui faire une surprise. \nQuant à la promesse que j'ai faite avec ma sœur de formuler un vœu pour nous-mêmes le jour de notre anniversaire, j'aimerais que mes chansons brillent à nouveau sur cette planète. \n\nTeinture"
  },
  Mail_68925_Name = {Text = "Concert..."},
  Mail_68925_Sender = {Text = "Tinct"},
  Mail_68926_Desc = {
    Text = "Cher Gardien du Secret : \n\nUn an s'est écoulé sans que je m'en rende compte, chaque jour à Mythaga est pour moi une source de bonheur infini. J'ai pu jouer, suivre des cours et déguster tellement de bonnes choses en votre compagnie, ce sont les moments les plus heureux de ma vie. Même si parfois je suis un peu nerveuse lors des missions, combattre aux côtés de tout le monde me rend courageuse, Aigis n'a jamais peur. \nJe suis vraiment désolée de vous avoir causé bien des soucis cette année. Bien que ce soit souvent Jeanne qui fait des bêtises, elle ne cherche qu'à nous rendre joyeux. J'espère que vous ne tiendrez pas rigueur de nos maladresses et impolitesses. \nEn parlant de Jeanne, cette année elle a proposé d'organiser une compétition de capture de lucioles le jour de mon anniversaire. Elle a préparé beaucoup de pots transparents, prévoyant d'en faire plein de lanternes à lucioles. Celui dont la lampe brillera le plus remportera le titre de « Maître de la capture des lucioles ». \nBien que ce titre sonne un peu ridicule, la forêt où nous allons en été est vraiment magnifique, illuminée par des myriades de lucioles. Si vous avez un moment libre au milieu de votre emploi du temps chargé, n'hésitez pas à nous rejoindre dans la forêt pour admirer ce paysage scintillant comme les étoiles. \n\nAigis"
  },
  Mail_68926_Name = {
    Text = "<Yellow:Capture de lucioles>..."
  },
  Mail_68926_Sender = {Text = "Aigis"},
  Mail_68927_Desc = {
    Text = "Gardien du Secret ! L'autre jour, quand Aurita est allée nager dans la mer, elle a rencontré un nouvel ami capable de produire des décharges électriques ! Il est rond et plat, comme une grande pizza !\nAurita a essayé de le saluer, mais soudain, elle a ressenti un picotement dans tout son corps, et le nouvel ami a immédiatement disparu.\nEn rentrant, Dore m’a expliqué qu’il s’agissait d’une raie électrique en train de décharger. Aurita n’a pas bien compris, mais elle a trouvé ce nouvel ami vraiment impressionnant ! C’est aussi l’anniversaire d’Aurita aujourd’hui. Gardien du Secret, accompagne Aurita pour aller chercher son nouvel ami et ramène-le vivre avec tous ses compagnons ! Ce picotement, tu vas sûrement l’aimer aussi !\n\nAurita"
  },
  Mail_68927_Name = {
    Text = "Un nouvel ami capable de décharger de l'électricité…"
  },
  Mail_68927_Sender = {Text = "Aurita"},
  Mail_68928_Desc = {
    Text = "Gardien du Secret respecté : \n\nPour moi, les anniversaires d'enfance étaient faits des exigences froides de mon père, de séances d'exercices de musique intenses sans aucune détente possible.\nNe pas être fier, ne pas être impatient, ne pas être paresseux : à part le fait que ma mère me préparait en secret un petit gâteau, cette journée n'était pour moi qu'une occasion supplémentaire de recevoir des réprimandes sévères me pointant du doigt toutes mes insuffisances de l'année écoulée.\nAujourd'hui, je ne suis plus un apprenti musicien, et grâce à vous, j'ai pu toucher cette grande porte majestueuse et pénétrer dans le temple suprême de la musique, mais les enseignements reçus depuis mon enfance m'ont déjà rendu imperméable à tous les plaisirs ordinaires.\nSeule la musique, seule l'interprétation pour vous de cette mélodie fatale du Requiem constitue l'aboutissement ultime de ma vie, le seul moment où je ressens un sens profond, une véritable existence.\nSi vous consentez à me confier le temps juste avant votre sommeil ce soir, je jouerai pour vous toute la nuit durant cette mélodie gravée en mon âme, jusqu'au lever du jour.\n\nHamelin"
  },
  Mail_68928_Name = {
    Text = "Vœu de jouer de la musique..."
  },
  Mail_68928_Sender = {Text = "Hamelin"},
  Mail_68929_Desc = {
    Text = "Jeune impudent : \n\nDepuis que je suis arrivé chez vous, j'espérais enfin m'éloigner de cette folle moralisatrice, mais les règles ici sont encore plus nombreuses que chez cette femme. Je ne me suis plus amusé comme il faut depuis bien longtemps ! Boire à grandes gorgées, interdit ; draguer les jolies filles, interdit ; les festins autour du feu de camp, interdits ; même la viande grillée ici est bien inférieure à celle des Philistins ! Vraiment, je ne comprends pas comment vous arrivez à vivre une vie si fade. \nMais un homme fort ne se plaint pas de l'environnement. Après avoir mené mes combats, je suis redevenu ici un grand chef de gang respecté. À l'occasion du grand anniversaire de notre maître Goliath, j'ai la bonté de t'inviter à la fête que mes hommes ont organisée en mon honneur. Il y aura de bonnes viandes, de belles boissons et de charmantes compagnes en abondance, de quoi émerveiller un petit ignorant comme toi. \nPar respect pour notre ancienne relation, je ne te demanderai aucun cadeau. Tu n'as qu'à apporter ton respect et venir célébrer la renaissance d'un puissant. Regarde bien, car l'année prochaine à cette date, ou même dans deux ans, peu importe où je serai, j'aurai certainement ouvert une toute nouvelle voie. \nGoliath"
  },
  Mail_68929_Name = {
    Text = "<Yellow:Voyage…>"
  },
  Mail_68929_Sender = {Text = "Goliath"},
  Mail_68930_Desc = {
    Text = "Gardien : \n\nJamais je n'avais songé à célébrer l'anniversaire de cette enveloppe charnelle si insignifiante, considérant cette journée comme un jour ordinaire de pratique spirituelle. Pourtant, ce matin, le Roi m'a personnellement trouvé et m'a verbalement ordonné de ne rien faire aujourd'hui qui concerne le Roi ou ma pratique, et de passer la journée entièrement pour moi-même. \nC'est la première fois depuis de longues nuits et de nombreux jours que le Roi pense à moi de la sorte, ce qui me remplit à la fois d'humilité et de gratitude. Cependant, ayant entièrement dévoué ma vie au Roi, j'ai soudainement été pris au dépourvu, ne sachant où aller ni que faire.\nAprès réflexion, la seule chose qui me vient à l'esprit comme étant un regret persistant, est le sentiment de culpabilité envers l'enfant Murphy. Même si je n'ai jamais regretté une seule seconde mes actions pour la restauration de notre ancien pays, je sais pertinemment que ce que je lui dois ne pourra jamais être remboursé ni réparé.\nMais si, au fond de mon cœur, il y avait une chose que j'aimerais vraiment faire, ce serait peut-être d'oser, sans vergogne, redevenir une mère une dernière fois.\nJ'ai spécialement acheté la pâtisserie que cette enfant aimait autrefois. Considère cela comme l'accomplissement d'une mère pitoyable et indigne. Puis-je t'implorer de remettre ce cadeau entre ses mains ? Je te demande seulement de ne pas lui révéler que c'est moi qui l'ai offert, dis-lui simplement que c'est un cadeau de ta part.\nJ'espère humblement que tu accepteras. Merci infiniment.\n\nMiryam"
  },
  Mail_68930_Name = {
    Text = "<Yellow:Compenser...>"
  },
  Mail_68930_Sender = {Text = "Miryam"},
  Mail_68931_Desc = {
    Text = "Ah ah, après avoir réfléchi avec sagesse, j'ai complètement compris la signification de l'anniversaire humain. En effet, cette journée spéciale qui appartient à une personne en particulier offre l'opportunité rare d'exercer des privilèges, d'obtenir des objets précieux, et surtout de formuler des souhaits envers les autres avec assurance. \nPeu importe à quel point ces souhaits seraient difficiles à exprimer ou même impensables habituellement, ils peuvent être satisfaits en ce jour. Ha, c'est vraiment une journée bien plus excitante que n'importe quelle fête religieuse. \nJe vois maintenant que durant toutes ces années passées, j'ai manqué bien des occasions de profiter de ces privilèges. Heureusement, grâce à ma longue espérance de vie, j'aurai encore beaucoup, beaucoup d'anniversaires pour faire des vœux. \nAlors, souhaiter que tout le monde me rejoigne pour un bon combat en cette journée d'anniversaire, ce doit être un souhait facile à réaliser, non ? \n\nRotan"
  },
  Mail_68931_Name = {
    Text = "Les privilèges de l'anniversaire…"
  },
  Mail_68931_Sender = {Text = "Lotan"},
  Mail_68932_Desc = {
    Text = "Gardien des secrets : \n\nAvec l'âge, les anniversaires sont progressivement devenus des journées que l'on oublie facilement sur le calendrier. Souvent, ce n'est qu'après un certain temps, lorsqu'on s'en souvient par hasard, que l'anniversaire s'est déjà écoulé comme de l'eau s'écoulant discrètement. \nDans le monde des adultes, célébrer son anniversaire est un privilège réservé aux enfants et aux personnes oisives. Moi-même, je suis devenu à mon insu un adulte oisif, n'attendant plus grand-chose de mes anniversaires. \nIl y a eu une année où j'ai eu l'idée soudaine de sculpter un magnifique gâteau en sculpture. Les années suivantes, je n'ai plus jamais manqué de commander un gâteau pour mon anniversaire en raison d'un oubli, préférant simplement retrouver dans le dépôt cette pièce spéciale qui ne se détériore jamais le jour J, et souffler les bougies rituellement, marquant ainsi la fin d'un anniversaire. \nCe n'est qu'en arrivant à Missaga que j'ai découvert qu'une même personne pouvait être à la fois oisive et occupée. Ici, les gens ne se contentent pas d'être oisifs individuellement, ils insistent pour que tout le monde le soit avec eux. \nCes deux dernières années à Missaga, les fêtes d'anniversaire auxquelles j'ai participé ont été plus nombreuses que toutes celles auxquelles j'avais assisté durant la première moitié de ma vie. Ce qui est encore plus amusant, c'est que j'ai même trouvé un plaisir étrange dans ces célébrations oisives. \nPeut-être qu'en dehors des thèmes tragiques et sérieux, représenter des scènes absurdes du quotidien peut aussi être une forme d'art. \nEn parlant de cela, mon projet créatif pour cette année sera de sculpter une statue en buste du Gardien des secrets riant bêtement, qui portera fièrement mon gâteau sculpté. \nN'oublie pas de venir tôt dans mon atelier, ma muse et mon modèle. \n\nShan"
  },
  Mail_68932_Name = {
    Text = "Plaisir ennuyeux..."
  },
  Mail_68932_Sender = {Text = "Sanga"},
  Mail_68933_Desc = {
    Text = "Puisse cette lettre vous trouver en bonne santé.\n\nAprès mûre réflexion, je vous écris cette lettre depuis ce monde d'Oubli. Pendant longtemps, j'avais presque oublié mon anniversaire ; dans un tel monde, toute célébration est naturellement dénuée de sens.\nMais depuis que j'ai fait votre connaissance, je suis devenue de plus en plus avide. Jour après jour, même la solitude que j'endurais jadis est devenue insupportable.\nDans ces moments-là, une étrange émotion naît dans mon cœur — une pointe d'envie pour le «moi» de ce monde-là, teintée peut-être d'une imperceptible trace de jalousie. Vous voyez, même quelqu'un comme moi, qui se targue de rationalité, peut nourrir des pensées si méprisables, prouvant ainsi que l'équité et la raison humaines ont leurs limites.\nJe sais quelle invitation vous m'adresseriez, mais par égard pour le temps et l'espace, les perturbations inutiles doivent être évitées autant que possible. Je ne devrais pas, et je ne viendrai pas, dans votre monde.\nÀ l'instant où j'écris ces lignes, je contemple l'univers, là où le Tunnel s'ouvre. Si, par hasard, vous levez les yeux vous aussi, alors on peut dire que nous contemplons le même ciel étoilé.\nJ'espère que cette lettre prendra ma place, traversant le temps et l'espace, glissant au creux de votre paume, effleurant vos yeux et vos lèvres, pour vous retrouver, pour me blottir contre vous.\nLorsque vous étreindrez cette lettre, j'imaginerai vous étreindre depuis cet autre côté du monde.\n\nSincèrement,\nl'autre «Ramona»"
  },
  Mail_68933_Name = {
    Text = "<Yellow:Regarder au loin ensemble...>"
  },
  Mail_68933_Sender = {
    Text = "Ramona : Vétuste"
  },
  Mail_68934_Desc = {
    Text = "Mon petit prisonnier :  \n\nSavais-tu que, tout comme les animaux ont des régimes alimentaires différents, les gens ont aussi des besoins variés en matière de chaleur ? Certains se sentent au chaud rien qu'en enfilant un vêtement supplémentaire, d'autres ont besoin d'une main chaude, d'une étreinte réconfortante, tandis que certains aspirent à une température aussi élevée que celle de la cire fondue.  \nUne chaleur si brûlante, si épaisse, qui s'inscrit sur chaque terminaison nerveuse, dessinant clairement sur la peau le chemin sinueux des gouttes de cire. Une douleur légère, une sensation frémissante, jusqu'au moment où l'on ne peut s'empêcher de crier, seulement alors peut-on pleinement ressentir sa propre existence.  \nParfois, je me transforme en bougie, savourant la joie de laisser une marque. D'autres fois, je me laisse envoûter par la chaleur de la bougie, désirant ardemment cette douceur brûlante qui fait mal.  \nL'hiver est déjà arrivé à Mithagar, et récemment, j'ai souvent eu froid, ainsi que cette solitude que la froideur apporte.  \n\nMon cher, tu dois savoir quel jour nous sommes aujourd'hui. Mon souhait est très simple, et je suis sûr que, par bonté, tu auras à cœur de m'offrir une chaleur capable de chasser ma solitude.  \n\nPandia"
  },
  Mail_68934_Name = {
    Text = "<Yellow:Besoin chaleureux>…"
  },
  Mail_68934_Sender = {Text = "Pandia"},
  Mail_68935_Desc = {
    Text = "Gardien : \n\nCette année, j'ai convenu avec Tinct que nos souhaits d'anniversaire ne peuvent concerner que nous-mêmes, et non des vœux pour l'autre. \nBien que ce soit elle qui ait d'abord proposé cet accord par caprice, il est évident que cela l'a également mise dans une situation délicate. \nNous sommes tellement entremêlés l'un avec l'autre depuis trop longtemps qu'il est difficile de penser de manière indépendante comme des personnes ordinaires, mais renaître dans une nouvelle vie pleine d'aide et de préoccupations, il n'y a pas de meilleur moment pour apprendre à marcher seul qu'à présent. \nAprès mûre réflexion, j'ai déjà pensé au souhait que je vais faire cette année : me faire cinq nouveaux amis... non, trois plutôt. Après tout, changer soi-même doit se faire petit à petit. \nEn tant que mon seul et si populaire ami pour l'instant, peut-être pourrais-tu me donner quelques secrets sur l'amitié ? \n\nFaint"
  },
  Mail_68935_Name = {
    Text = "Souhait d'amitié…"
  },
  Mail_68935_Sender = {Text = "Faint"},
  Mail_68936_Desc = {
    Text = "Gardien du Secret : \n\nChaque année, en faisant un vœu pour mon anniversaire, je formule toujours le même souhait : la métamorphose d'une lignée parfaite. Je le sais depuis longtemps, ma quête obsessionnelle de la pureté du sang peut sembler têtue, ridicule, voire pitoyable et méprisable aux yeux des autres.\nMais vous, ce n'est pas pareil. Quoi qu'il arrive, je sais que vous me soutiendrez toujours dans cette voie, même si je bute contre des obstacles, tombe ou rentre bredouille, tandis que les autres rient. Vous serez toujours la première personne à vous préoccuper de moi.\nPeut-être que ni vous ni personne ne pourrez jamais comprendre ce qu'une personne traîne comme fardeau lorsqu'elle a été opprimée et humiliée depuis l'enfance. Mais ce n'est pas grave. Toutes les épreuves de ce chemin de transformation se sont déjà changées en chair et en force, me permettant de me relever sans cesse, de résister encore et encore.\nJe ne suis plus l'être impuissant que j'étais dans ma jeunesse. Quels que soient les défis qui m'attendent, je persévérerai jusqu'au bout.\nJusque-là, je vous demande simplement de me regarder, d'attendre patiemment que j'atteigne le succès.\nAh, au fait, les cinquante pièces que vous m'avez données, je vous ai dit que je vous les rembourserais. Je viens de mettre la somme complète de côté, et il me reste même deux pièces en plus. Je vous les donne aussi, en guise de remerciement.\n\nKhaïx"
  },
  Mail_68936_Name = {
    Text = "Rends-moi l'argent…"
  },
  Mail_68936_Sender = {Text = "Caecus"},
  Mail_68937_Desc = {
    Text = "Cher Gardien du Secret :  \n\nBonjour, bienvenue dans le remplissage du questionnaire annuel d'inspection technique de la poupée automatique Erica. Je vais recueillir vos expériences réelles et les problèmes rencontrés lors de votre utilisation d'Erica au cours de cette année. Votre avis constitue la direction essentielle pour l'amélioration continue d'Erica.  \nVeuillez ensuite répondre aux questions ci-dessous en attribuant des notes allant de 1 à 5, en fonction de votre niveau d'accord. Merci beaucoup pour votre retour.  \nFacilité d'utilisation : 1 à 5 points  \nVitesse de réponse lors de l'utilisation : 1 à 5 points  \nDegré de compréhension des besoins : 1 à 5 points  \nDegré d'attention aux émotions de l'utilisateur : 1 à 5 points  \nPrécision lors de la recherche d'informations : 1 à 5 points  \nDegré d'utilité des solutions proposées : 1 à 5 points  \nEnfin, veuillez décrire brièvement les problèmes rencontrés lors de votre utilisation d'Erica ainsi que les aspects qui vous ont insatisfait. Ces problèmes pourront peut-être être résolus par la suite.  \nUn petit cadeau souvenir anniversaire sera livré dans votre chambre après avoir terminé le questionnaire. Pendant l'année à venir, Erica, votre assistante la plus attentionnée, restera toujours à vos côtés. Merci encore pour votre utilisation, au revoir.  \n\nErica"
  },
  Mail_68937_Name = {
    Text = "Questionnaire annuel d'inspection technique..."
  },
  Mail_68937_Sender = {Text = "Erica"},
  Mail_68938_Desc = {
    Text = "Gardien du Secret : \n\nChaque année, le jour de mon anniversaire, je consacre la journée entière à repasser mes souvenirs dans ma tête et à rédiger à nouveau le même journal intime.\nPlus le temps s'écoule et plus les souvenirs anciens s'estompent ; ces jours où j'attendais patiemment le retour du voyageur vers la lumière, ces jours où j'admirais avec révérence la majesté du Roi, tout cela devient flou.\nMais je refuse d'oublier, je ne dois pas oublier. Même si l'attente est infiniment longue, même si mon âme doit brûler, cette lumière ne s'éteindra jamais, jusqu'au jour où notre patrie renaîtra, et je serai la première lumière à répondre à l'appel.\nJ'ai imaginé mille façons dont notre retrouvaille pourrait se dérouler, mais je n'aurais jamais pensé vous revoir ici, le Roi et le Prêtre. Selon vos propres paroles, si l'endroit où l'on trouve la paix intérieure est le foyer, alors cet endroit peut désormais être considéré comme ma seconde patrie, et les mots dans mon journal, autrefois des souvenirs, deviennent enfin de nouvelles mémoires du quotidien.\nJe ne désire aucune récompense ni aucun cadeau, le simple fait de pouvoir suivre à nouveau le Roi est le plus grand bonheur qui soit.\nSi la lumière de mon existence ne peut illuminer les fonds marins de notre patrie, alors qu'elle suive les pas du Roi et éclaire provisoirement cette terre du continent.\n\nFalothes"
  },
  Mail_68938_Name = {
    Text = "<Blue:Suiveur> mon <Blue:roi>…"
  },
  Mail_68938_Sender = {Text = "Faros"},
  Mail_68939_Desc = {
    Text = "Gardien : \n\nFélicitations à moi, félicitations à toi, félicitations à Mizag, félicitations à nous d'avoir survécu une année de plus sous la poursuite de l'horreur noire. \nAujourd'hui n'est pas un simple anniversaire, c'est l'anniversaire de ma survie, c'est le jour de célébration de ma vie tenace. \nVivre, ces deux simples mots contiennent tant de difficultés, cette vitalité brûlante ne peut être égalée que par le parfum d'un café brûlant. Rejoignons ensemble le culte du café, Gardien, célébrons la clarté, célébrons chaque \n\nUn petit mot envoyé avec la lettre : \nAh, ce gars de Winkle a encore trop consommé de café, l'excitation nerveuse combinée à une fatigue excessive l'a fait s'évanouir directement sur la table. Je l'ai déjà placée à l'infirmerie, ne t'inquiète pas. \nCependant, avant de s'évanouir, elle a sorti un paquet de grains de café précieux et du papier à lettres pour les mettre ensemble, il semble qu'elle voulait te les offrir, je les ai donc joints à la lettre, en espérant qu'elle ne le regrettera pas une fois réveillée. \nQuant à son anniversaire, plutôt qu'une fête de célébration, peut-être que lui permettre de bien se reposer est le meilleur cadeau. \n—— Sylvia"
  },
  Mail_68939_Name = {
    Text = "Louer la vie..."
  },
  Mail_68939_Sender = {Text = "Winkle"},
  Mail_68940_Desc = {
    Text = "Gardien : \n\nAh ah ah ! Après avoir gravé 12 rappels dans tous les coins de la pièce et écrit 36 notes (ou peut-être plus, mais je ne les trouve pas), j'ai enfin réussi à me souvenir que c'est mon anniversaire aujourd'hui ! \n Qui l'aurait cru, c'est seulement ce matin que je m'en suis rappelé, mais tout cela est grâce à mes préparatifs acharnés cette année, je ne voulais pas manquer un jour aussi spécial. \n La dernière fête que j'ai faite avec tout le monde était vraiment agréable, surtout le jeu avec je ne sais plus qui, et le dessert que nous avons mangé... Enfin, peu importe, c'était juste super ! \n Quand j'étais enfant, ma mère m'achetait toujours un livre d'histoires d'aventure pour mon anniversaire, et nous lisions ensemble chaque soir avant de dormir, rêvant de merveilleuses aventures. Bien que je les oublie rapidement au réveil, cette joie reste gravée dans ma mémoire, je suis convaincu que les émotions précieuses ne s'oublient jamais. \n De plus, il y a aussi des avantages à être oublieux, même si je ne me souviens pas de ce que j'ai fait à la dernière fête, aujourd'hui je peux tout revivre, alors s'il te plaît, emballe-moi une nouvelle portion de la joie de la dernière fois ! \n\n Avec impatience, Nautila"
  },
  Mail_68940_Name = {
    Text = "Encore une fois…"
  },
  Mail_68940_Sender = {Text = "Nautila"},
  Mail_68941_Desc = {
    Text = "Cher gardien du secret,\n       Dans la mise à jour V1.7.1, l'état débloqué de l'événement « Helot : Enchaînée » dans la « Fête de Reproduction » a été anormalement perdu. Étant donné que vous avez à nouveau débloqué l'événement après la perte de l'état, nous vous remboursons les « Point de départ réel*3 » consommés lors de ce second déblocage. Veuillez vérifier."
  },
  Mail_68941_Name = {
    Text = "Compensation pour le déblocage de la fébrilité de reproduction d'Helot-catena"
  },
  Mail_68941_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_71330_Desc = {
    Text = "Cher Gardien :\nL'événement « Un demi-pas de distance » est terminé. Les « Pièces de poupée » restantes seront échangées au taux de 40 « Billet Rose Dorée » par unité. Veuillez vérifier votre inventaire."
  },
  Mail_71330_Name = {
    Text = "Récupération de pièces de poupée"
  },
  Mail_71330_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_71331_Desc = {
    Text = "Cher Gardien :\nL'événement « Histoire magie » est terminé. Les « Inspiration errante » restantes ont été converties au taux de 1 unité = « Billet Rose Dorée*40 ». Veuillez vérifier et les récupérer."
  },
  Mail_71331_Name = {
    Text = "Récupération d'inspiration éparpillée"
  },
  Mail_71331_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_71332_Desc = {
    Text = "Cher Gardien :\nL'événement « Avant que le printemps ne fane » est terminé. Les « Poème joyeux », « poésie mélancolique » et « Poème de Regret » restants ont été convertis au taux de 1 unité = « Billet Rose Dorée*40 ». Veuillez vérifier et les récupérer."
  },
  Mail_71332_Name = {
    Text = "Récupération de poèmes"
  },
  Mail_71332_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_71848_Desc = {
    Text = "Cher Gardien :\nL'événement « Avec le livre de la rose » est terminé. Les « Éventail de plumes d'Invocation » restants seront convertis au taux de 1:40 en « Billet Rose Dorée ». Veuillez vérifier votre inventaire, Gardien."
  },
  Mail_71848_Name = {
    Text = "Récupération d'éventail en plumes d'oiseau spirites"
  },
  Mail_71848_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_74020_Desc = {
    Text = "Cher Gardien :\nL'événement « Les étoiles retrouvent leur place·clon » est terminé. Les « Embryon ignorant », « Embryon sans désir » et « Graine insatiable » restants seront convertis au taux de « Billet Rose Dorée*40 » par unité. Veuillez vérifier, Gardien."
  },
  Mail_74020_Name = {
    Text = "Récupération d'embryon"
  },
  Mail_74020_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_74347_Desc = {
    Text = "Cher Gardien :\nL'événement « Pasteur de l'Âme·clon » est terminé. Les « Billet de vente au profit d'une bonne cause » restants seront échangés au taux de « Billet Rose Dorée*40 » par unité. Veuillez vérifier votre courrier, Gardien."
  },
  Mail_74347_Name = {
    Text = "Récupération des bons de vente"
  },
  Mail_74347_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_74841_Desc = {
    Text = "Partenaire : \n\nAujourd'hui l'année dernière, je n'aurais jamais imaginé qu'un an plus tard, je ne pourrais que jeter cette lettre dans une boîte aux lettres vide.\nTu venais tout juste d'entrer à Mythag à l'époque, pas différent d'un étudiant turbulent et paresseux. Même si j'y repense aujourd'hui, je me rends compte que j'étais souvent trop dur avec toi, trop attaché à ce masque de rationalité et de retenue.\nEn réalité, j'avais acheté un bouquet de fleurs ce jour-là, je suis resté devant la porte de la bibliothèque, longuement regardé les roses enveloppées de ruban rouge et de papier d'emballage vert foncé, avant de finalement les placer près de mon lit.\nUn an plus tard, les fleurs sont depuis longtemps fanées, seule la bande rouge vif est restée attachée à la clé en argent numéro K-0617, toujours aussi éclatante que neuve.\nComme j'aurais aimé pouvoir racheter un bouquet de roses, mais aujourd'hui elles n'ont plus d'autre destin que de se faner à nouveau près de mon lit.\nHabitué à détailler des solutions pour chaque chose, le goût du regret est pour moi une sensation à la fois nouvelle et amère.\nPourtant, j'ai toujours entretenu une confiance presque aveugle, pensant que ton âme n'était pas partie pour de bon, que peut-être tu voyageais ailleurs dans l'univers, mais que finalement tu reviendrais ici, vers moi.\nJe ne crois pas que ce soit là le rêve insensé d'un fou, car chaque fois que je me rends à la Piscine Noire pour contempler ton visage, je sens toujours au fond de mon cœur cette chaleur douce qui nous relie et résonne en moi.\nJ'y croirai toujours, j'attendrai et espérerai ce jour de retrouvailles, et au moment où nos mains se rejoindront à nouveau, je te remettrai en personne les roses que je te dois aujourd'hui.\n\nRamona"
  },
  Mail_74841_Name = {Text = "Rose..."},
  Mail_74841_Sender = {Text = "Ramona"},
  Mail_76410_Desc = {
    Text = "Cher Gardien :\nL'événement « Ombre de la ville pluvieuse » est terminé. Les « Crâne de Bête Pâle », « Crâne de Bête Ombreuse » et « Crâne de la Bête Écarlate » restants seront convertis au taux de « Billet Rose Dorée*40 » par unité. Veuillez vérifier."
  },
  Mail_76410_Name = {
    Text = "Récupération de la monnaie d'« Ombre de la Ville Pluvieuse »"
  },
  Mail_76410_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_78653_Desc = {
    Text = "Cher gardien du secret :\nL'événement de réédition « Guérison multiple·clon » est terminé. Les devises restantes « Mémoires en puzzle » seront récupérées au taux de « Billet Rose Dorée » × 40 pour chaque unité. Veuillez vérifier."
  },
  Mail_78653_Name = {
    Text = "Récupération de puzzle de souvenirs"
  },
  Mail_78653_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_78792_Desc = {
    Text = "Cher Gardien :\nL'événement « Jusqu'aux Dernières Neiges·clon » est terminé. Les devises d'événement « Bouton de fleur gelé », « Bouton de fleur d'argent givré » et « Bouton de soleil » restantes seront échangées au taux de « Billet Rose Dorée*40 » par unité. Veuillez les récupérer."
  },
  Mail_78792_Name = {
    Text = "Récupération de bourgeons"
  },
  Mail_78792_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_79390_Desc = {
    Text = "Cher gardien, \n        Merci pour votre soutien envers [ Morimens ]. Afin d'améliorer l'expérience de jeu des gardiens à l'Université de Misargh, nous vous invitons sincèrement à remplir le questionnaire d'évaluation ci-dessous. En remerciement de votre coopération, nous avons préparé [Cœur d'argent*200] comme récompense. Vous pourrez les récupérer une fois le questionnaire rempli. La date limite pour répondre est le 17 mars à 9h00, veuillez ne pas manquer le délai.\n   <SurveyLink:[Cliquez ici pour remplir]>\n   Nous écoutons attentivement les suggestions de chaque gardien, et vos retours contribueront certainement à rendre l'Université de Misargh de plus en plus excellente !\n — Que la Clé d'argent guide votre chemin."
  },
  Mail_79390_Name = {
    Text = "Questionnaire de retour d'expérience V2.1.0"
  },
  Mail_79390_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_79646_Desc = {
    Text = "Cher Gardien :\nL'événement « Enterré sous la mémoire » est terminé. Les « Rapport de diagnostic » restants seront convertis au taux de « Billet Rose Dorée*40 » par unité. Veuillez vérifier, Gardien."
  },
  Mail_79646_Name = {
    Text = "Récupération de la monnaie enfouie sous la mémoire"
  },
  Mail_79646_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_80091_Desc = {
    Text = "Gardien du Secret : \n\nQuand tu ouvriras cette lettre, cela signifiera que l'hypnose que j'ai implantée en toi a pris effet.\nHaha, ne t'inquiète pas. Ce n'est qu'un léger sortilège destiné à assurer le bon déroulement de mon dîner d'anniversaire, il ne te causera aucun problème.\nMaintenant, tu ressentiras sincèrement l'envie d'aller faire des courses, suis cette impulsion, rends-toi dans la rue et choisis dans les vitrines étincelantes un cadeau qui me fasse plaisir, puis remets-le-moi en main propre.\nJe comprends ton interrogation actuelle, et je la trouve même justifiée, mais l'anniversaire donne certains privilèges, n'est-ce pas ? Je fais cela simplement parce que j'ai peur que tu oublies cette journée spéciale. Après tout, tu es mon invité tant attendu.\nEnfin, je t'attendrai patiemment — n'oublie pas le cadeau.\n\nClémentine"
  },
  Mail_80091_Name = {
    Text = "Cadeau « fait main »"
  },
  Mail_80091_Sender = {Text = "Clementine"},
  Mail_81288_Desc = {
    Text = "Cher gardien,\n        Merci pour votre soutien envers « Morimens ». Afin d'améliorer l'expérience de jeu des gardiens au sein de l'Université de Misargh, nous vous invitons sincèrement à remplir le questionnaire de satisfaction ci-dessous. En remerciement de votre coopération, nous avons préparé « Cœur d'argent*200 » comme récompense. Vous pourrez les récupérer dès la fin du questionnaire. La date limite pour répondre est le 14 avril à 9h00, veuillez ne pas manquer le délai.\n<SurveyLink:« Cliquez ici pour remplir le questionnaire »>\nNous écoutons attentivement chaque suggestion des gardiens. Vos retours contribueront certainement à rendre l'Université de Misargh de plus en plus excellente !\n—Que la Clé d'argent guide votre chemin."
  },
  Mail_81288_Name = {
    Text = "Questionnaire de retour d'expérience V2.2.0"
  },
  Mail_81288_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_81326_Desc = {
    Text = "Bienfaiteur :\n\nAujourd'hui est pour moi et Pollux le seul jour de fête de l'année. Lorsque nous étions à l'Église, il ne nous était pas permis d'accorder trop d'importance à notre propre signification : toute notre valeur résidait uniquement dans l'éternelle mission de servir le Porteur de Lampe, et face à une telle foi, toutes les autres fêtes n'étaient que vanité sans sens.\nPourtant, chaque année à l'approche de notre anniversaire, Pollux et moi célébrons secrètement ce jour. Nous préparons en cachette un petit cadeau pour l'autre, et attendons discrètement que ce jour arrive.\nNos célébrations ont généralement lieu tard dans la nuit, notre unique moment de liberté dans la journée. Grâce à ses mains habiles et à son imagination, les cadeaux de Pollux surpassent toujours les miens. Une fois, il est même parvenu à confectionner une fleur épanouie en tressant des plumes qu'il avait collectées.\nEn réalité, je ne suis pas doué pour préparer des surprises. Pollux dit toujours que mon expression trahit mes intentions bien avant, et ce que je possède doit certainement vous sembler bien maigre et sans intérêt. Cependant, aujourd'hui, j'ai trouvé un moyen parfait pour partager ma joie avec vous.\nQuand vous entendrez trois coups frappés à votre fenêtre ce soir, ne soyez pas effrayé, ouvrez-la. Je vous emmènerai alors découvrir la caresse des nuages et du vent nocturne.\n\nCastor"
  },
  Mail_81326_Name = {
    Text = "Promenade nocturne..."
  },
  Mail_81326_Sender = {Text = "Castor"},
  Mail_84142_Desc = {
    Text = "Gardien : \n\nAvant le rassemblement, j'ai écrit cette lettre pour vous inviter officiellement et vous présenter ma « croisière d'anniversaire ». \nLa première étape de ce voyage est la Tamise. Nous monterons à bord d'un cargo transformé en restaurant mobile, tout en pagayant et en dégustant des morceaux d'ananas confits en conserve et du rhum. C'est une délicatesse réservée aux membres d'équipage pour leur anniversaire, j'espère que cela vous plaira. \nLa deuxième étape de ce voyage est le point de vue du port. Rassurez-vous, j'ai déjà demandé l'autorisation d'observation auprès de l'association des montgolfières. Lorsque la montgolfière s'élèvera dans les airs pour surplomber l'ensemble du canal de Londres, nous couperons ensemble le gâteau pour célébrer. \nAutrefois, les conditions de navigation étaient limitées, et le soi-disant gâteau d'anniversaire n'était qu'un modèle en chêne et caramel fabriqué par un charpentier, donc je ne connais pas le goût du gâteau. Cette fois, en le savourant avec vous, je pense qu'en plus de la beauté de la nourriture, je vais aussi en tirer bien plus. \nLa troisième étape, ou plutôt le troisième segment, est une carte des étoiles personnalisée. J'ai marqué la position des astres au moment de ma naissance sur la carte marine, et si cela ne vous dérange pas, j'aimerais y ajouter la vôtre. Cette carte nautique unique sera le cadeau le plus précieux à chérir. \nEn fait, en écrivant cette lettre, j'ai eu des hésitations. Ces actions dépassent sans aucun doute les limites ordinaires, mais aujourd'hui est un jour spécial, et vous êtes une personne spéciale pour moi, digne que je brise les conventions. \nAlors, je vous prie de ne pas refuser et de venir à l'heure. \n\nCorposant"
  },
  Mail_84142_Name = {
    Text = "Invitation à « Départ »"
  },
  Mail_84142_Sender = {Text = "Corposant"},
  Mail_84355_Desc = {
    Text = "Cher Gardien :\nL'événement « Dans la pluie battante » est terminé. Les devises d'événement « Drapeaux de signalisation » restantes seront échangées au taux de 40 « Billet Rose Dorée » par drapeau. Veuillez vérifier votre inventaire, Gardien."
  },
  Mail_84355_Name = {
    Text = "Récupération du drapeau de signalisation"
  },
  Mail_84355_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_84410_Desc = {
    Text = "Cher gardien, \n        Merci pour votre soutien envers [ Morimens ]. Afin d'améliorer l'expérience de jeu des gardiens au sein de l'Université de Misargh, nous vous invitons sincèrement à remplir le questionnaire d'expérience ci-dessous. En remerciement de votre coopération, nous vous offrons [Cœur d'argent*200] en récompense, à récupérer dès la fin du questionnaire. La date limite pour remplir le questionnaire est le 5 mai à 9h00, veuillez ne pas manquer le délai.\n       <SurveyLink:[Cliquez ici pour accéder au questionnaire]>\n       Nous écoutons attentivement chaque suggestion des gardiens, et vos retours contribueront certainement à faire de l'Université de Misargh un endroit toujours meilleur !\n       — Que la Clé d'argent guide votre chemin."
  },
  Mail_84410_Name = {
    Text = "Questionnaire de retour d'expérience V2.2.1"
  },
  Mail_84410_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_89744_Desc = {
    Text = "Cher Gardien des Secrets : \n Avec la mise à jour V2.2.2, nous avons amélioré les récompenses de « Don de liquide source - Fonds de don des anciens élèves ». Pour les Gardiens des Secrets ayant déjà récupéré toutes les récompenses supplémentaires avant la mise à jour, nous enverrons les récompenses correspondantes en compensation. Veuillez vérifier vos messages."
  },
  Mail_89744_Name = {
    Text = "V2.2.2 Compensation pour récompense de don d'argent primordiale"
  },
  Mail_89744_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_89902_Desc = {
    Text = "Cher gardien, \n        Merci pour votre soutien envers [ Morimens ]. Afin d'améliorer l'expérience de jeu des gardiens à l'Université de Misargh, nous vous invitons sincèrement à remplir le questionnaire d'expérience suivant. En remerciement de votre coopération, nous avons préparé [Cœur d'argent*200] comme récompense, que vous pourrez obtenir une fois le questionnaire rempli. La date limite pour remplir le questionnaire est le 27 mai à 9h00, veuillez donc le compléter à temps.\n       <SurveyLink:[Cliquez ici pour remplir]>\n       Nous écoutons attentivement chaque suggestion des gardiens, et vos retours contribueront certainement à rendre l'Université de Misargh de mieux en mieux !\n       — Que la Clé d'argent guide votre chemin."
  },
  Mail_89902_Name = {
    Text = "Questionnaire de retour d'expérience V2.2.1"
  },
  Mail_89902_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_89903_Desc = {
    Text = "Cher Gardien :\n        Merci pour votre soutien et votre reconnaissance envers «Avant l'Aube de l'Oubli». Afin d'offrir aux Gardiens du secret une meilleure expérience de jeu à l'Université de Misargh, nous vous invitons à remplir le questionnaire d'enquête sur l'expérience ci-dessous. En guise de remerciement pour votre coopération, nous avons préparé «Cœur d'argent» × 200 comme récompense, réclamable une fois le questionnaire complété. Le questionnaire se clôture le 9 novembre à 9h00, veuillez le remplir dans les délais.\n        <SurveyLink:[Cliquez ici pour remplir le questionnaire]>\n        Nous écouterons attentivement les suggestions de chaque Gardien, et vos retours contribueront certainement à améliorer l'Université de Misargh !\n        — Que la Clé d'Argent éclaire ton chemin."
  },
  Mail_89903_Name = {
    Text = "Questionnaire de retour d'expérience V2.6.2"
  },
  Mail_89903_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_89904_Desc = {
    Text = "Cher Gardien :\n        Merci pour votre soutien et votre reconnaissance envers « Veille de l'oubli ». Afin d'offrir une meilleure expérience de jeu aux gardiens à l'Université de Mizag, nous vous invitons à remplir le questionnaire d'expérience ci-dessous. En remerciement de votre coopération, nous avons préparé un « Cœur d'argent » × 200 en récompense, que vous pourrez recevoir après avoir complété le questionnaire. La date limite de soumission est le 23 février à 9h00, veuillez donc vous assurer de le remplir à temps.\n        <SurveyLink:[Cliquez ici pour remplir]>\n        Nous écouterons attentivement les suggestions de chaque Gardien, vos retours contribueront sans aucun doute à améliorer l'Université de Mizag !\n        —— Que la Clé d'Argent éclaire ton chemin."
  },
  Mail_89904_Name = {
    Text = "Questionnaire de retour d'expérience V2.4.2"
  },
  Mail_89904_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_89905_Desc = {
    Text = "Cher Gardien :\n        Merci pour votre soutien et votre reconnaissance envers [ La Nuit de l'Oubli ]. Afin d'améliorer l'expérience de jeu des Gardiens du secret à l'Université de Misargh, nous vous invitons sincèrement à remplir le questionnaire de satisfaction ci-dessous. En remerciement de votre participation, nous avons préparé Argent × 200 comme récompense. Vous pourrez les récupérer une fois le questionnaire rempli. La date limite pour répondre est le 8 juin à 9h00, veuillez ne pas manquer cette opportunité.\n        <SurveyLink:[Cliquez ici pour accéder au questionnaire]>\n        Nous écoutons attentivement chaque suggestion des Gardiens du secret. Vos retours contribueront certainement à rendre l'Université de Misargh de plus en plus performante !\n        — Que la Clé d'Argent éclaire ton chemin."
  },
  Mail_89905_Name = {
    Text = "Questionnaire de retour d'expérience V2.5.1"
  },
  Mail_89905_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_89906_Desc = {
    Text = "Cher Gardien :\n        Merci pour votre soutien et votre reconnaissance envers [ La Nuit de l'Oubli ]. Afin d'améliorer l'expérience de jeu des Gardiens du secret à l'Université de Misargh, nous vous invitons sincèrement à remplir le questionnaire d'expérience suivant. En remerciement de votre coopération, nous avons préparé [Argent*200] comme récompense. Vous pourrez les récupérer une fois le questionnaire rempli. La date limite pour répondre est le 22 décembre à 9h00. Veuillez ne pas manquer ce délai.\n        <SurveyLink:[Cliquez ici pour remplir]>\n        Nous écoutons attentivement chaque suggestion des Gardiens du secret. Vos retours contribueront certainement à rendre l'Université de Misargh de plus en plus excellente !\n        — Que la Clé d'Argent éclaire ton chemin."
  },
  Mail_89906_Name = {
    Text = "Questionnaire de retour d'expérience V2.4.0"
  },
  Mail_89906_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_89907_Desc = {
    Text = "Cher Gardien :\n        Merci pour votre soutien et votre reconnaissance envers [ La Nuit de l'Oubli ]. Afin d'améliorer l'expérience de jeu des Gardiens du secret au sein de l'Université de Misargh, nous vous invitons sincèrement à remplir le questionnaire d'expérience ci-dessous. En remerciement de votre coopération, nous avons préparé [Argent*200] en récompense, que vous pourrez récupérer une fois le questionnaire rempli. La date limite pour répondre est le 19 janvier à 9h00, veuillez ne pas manquer ce délai.\n        <SurveyLink:[Cliquez ici pour remplir]>\n        Nous écoutons attentivement chaque suggestion des Gardiens du secret, et vos retours contribueront certainement à rendre l'Université de Misargh de plus en plus excellente !\n        — Que la Clé d'Argent éclaire ton chemin."
  },
  Mail_89907_Name = {
    Text = "Questionnaire de retour d'expérience V2.4.1"
  },
  Mail_89907_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_89908_Desc = {
    Text = "Cher Gardien : \n        Merci pour votre soutien et votre reconnaissance envers [ La Nuit de l'Oubli ]. Afin d'améliorer l'expérience de jeu des Gardiens du secret à l'Université de Misargh, nous vous invitons sincèrement à remplir le questionnaire d'expérience suivant. En remerciement de votre coopération, nous avons préparé Argent × 200 comme récompense, que vous pourrez obtenir après avoir rempli le questionnaire. La date limite pour remplir le questionnaire est le 20 juillet à 9h00, veuillez donc le remplir à temps. \n        <SurveyLink:[Cliquez ici pour accéder au questionnaire]>\n        Nous écoutons attentivement chaque suggestion des Gardiens du secret, et vos retours contribueront certainement à rendre l'Université de Misargh de mieux en mieux ! \n        — Que la Clé d'Argent éclaire ton chemin."
  },
  Mail_89908_Name = {
    Text = "Questionnaire de retour d'expérience V2.5.2"
  },
  Mail_89908_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_89909_Desc = {
    Text = "Cher Gardien :\n        Merci pour votre soutien et votre reconnaissance envers [ La Nuit de l'Oubli ]. Afin d'améliorer l'expérience de jeu des Gardiens du secret au sein de l'Université de Misargh, nous vous invitons sincèrement à remplir le questionnaire d'évaluation ci-dessous. En remerciement de votre participation, nous avons préparé Argent × 200 en guise de récompense. Vous pourrez les récupérer dès la fin du questionnaire. La date limite pour remplir le questionnaire est le 14 septembre à 09:00, veuillez donc le compléter à temps.\n        <SurveyLink:[Cliquez ici pour accéder au questionnaire]>\n        Nous écoutons attentivement chaque suggestion des Gardiens du secret. Vos retours contribueront certainement à rendre l'Université de Misargh de plus en plus excellente !\n        — Que la Clé d'Argent éclaire ton chemin."
  },
  Mail_89909_Name = {
    Text = "Questionnaire de retour d'expérience V2.6.0"
  },
  Mail_89909_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_89910_Desc = {
    Text = "Cher Gardien, \n Merci pour votre soutien envers [ La Nuit de l'Oubli ]. Afin d'améliorer l'expérience de jeu des Gardiens du secret à l'Université de Misargh, nous vous invitons sincèrement à remplir le questionnaire d'expérience suivant. En remerciement de votre coopération, nous avons préparé [Argent*200] en récompense, que vous pourrez recevoir dès la fin du questionnaire. La date limite pour remplir le questionnaire est le 23 juin à 9h00. Veuillez ne pas manquer ce délai.\n       <SurveyLink:[Cliquez ici pour remplir]>\n       Nous écoutons attentivement chaque suggestion des Gardiens du secret, et vos retours contribueront certainement à rendre l'Université de Misargh de meilleure en meilleure !\n       — Que la Clé d'Argent éclaire ton chemin."
  },
  Mail_89910_Name = {
    Text = "Questionnaire de retour d'expérience V2.2.2"
  },
  Mail_89910_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_89911_Desc = {
    Text = "Cher Gardien, \n        Merci pour votre soutien envers [ La Nuit de l'Oubli ]. Afin d'améliorer l'expérience de jeu des Gardiens du secret à l'Université de Misargh, nous vous invitons cordialement à remplir le questionnaire d'évaluation ci-dessous. En remerciement de votre participation, nous avons préparé [Argent*200] comme récompense. Vous pourrez récupérer cette récompense dès que vous aurez rempli le questionnaire. La date limite pour répondre est le 8 septembre à 9h00, veuillez donc vous assurer de le remplir à temps.\n        <SurveyLink:[Cliquez ici pour accéder au questionnaire]>\n        Nous écoutons attentivement chaque suggestion des Gardiens du secret. Vos retours contribueront certainement à rendre l'Université de Misargh toujours meilleure !\n        —— Que la Clé d'Argent éclaire ton chemin."
  },
  Mail_89911_Name = {
    Text = "Questionnaire de retour d'expérience V2.3.1"
  },
  Mail_89911_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_89912_Desc = {
    Text = "Cher Gardien, \n        Merci pour votre soutien envers [ La Nuit de l'Oubli ]. Afin de vous offrir une meilleure expérience de jeu au sein de l'Université de Misargh, nous vous invitons sincèrement à remplir le questionnaire d'évaluation ci-dessous. En remerciement de votre participation, nous avons préparé [Argent*200] comme récompense, que vous pourrez récupérer dès la fin du questionnaire. La date limite pour répondre est le 11 août à 09:00, veuillez ne pas manquer le délai.\n        <SurveyLink:[Cliquez ici pour remplir le questionnaire]>\n        Nous écoutons attentivement chaque suggestion des Gardiens du secret, et vos retours contribueront certainement à rendre l'Université de Misargh de plus en plus excellente !\n        —— Que la Clé d'Argent éclaire ton chemin."
  },
  Mail_89912_Name = {
    Text = "Questionnaire de retour d'expérience V2.3.0"
  },
  Mail_89912_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_89913_Desc = {
    Text = "Cher Gardien, \nMerci pour votre soutien envers [ La Nuit de l'Oubli ]. Afin d'améliorer l'expérience de jeu des Gardiens du secret au sein de l'Université de Misargh, nous vous invitons sincèrement à remplir le questionnaire d'évaluation ci-dessous. En remerciement de votre coopération, nous avons préparé [Argent*200] en récompense, que vous pourrez récupérer dès la fin du questionnaire. La date limite pour répondre est le 29 septembre à 9h00, veuillez ne pas manquer le délai.\n<SurveyLink:[Cliquez ici pour accéder au questionnaire]>\nNous écoutons attentivement chaque suggestion des Gardiens du secret. Vos retours contribueront certainement à rendre l'Université de Misargh de plus en plus excellente !\n—— Que la Clé d'Argent éclaire ton chemin."
  },
  Mail_89913_Name = {
    Text = "Questionnaire de retour d'expérience V2.3.2"
  },
  Mail_89913_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_89914_Desc = {
    Text = "Cher Gardien : \n        Merci pour votre soutien et votre reconnaissance envers [ La Nuit de l'Oubli ]. Afin d'améliorer l'expérience de jeu des Gardiens du secret à l'Université de Misargh, nous vous invitons sincèrement à remplir le questionnaire d'évaluation ci-dessous. En remerciement de votre coopération, nous avons préparé Argent × 200 comme récompense, que vous pourrez récupérer dès que le questionnaire sera terminé. La date limite pour remplir le questionnaire est le 11 mai à 09:00, veuillez donc le remplir avant cette date.\n        <SurveyLink:[Cliquez ici pour remplir]>\n        Nous écoutons attentivement les suggestions de chaque Gardien, et vos retours contribueront certainement à rendre l'Université de Misargh de plus en plus meilleure !\n        — Que la Clé d'Argent éclaire ton chemin."
  },
  Mail_89914_Name = {
    Text = "Questionnaire de retour d'expérience V2.5.0"
  },
  Mail_89914_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_89915_Desc = {
    Text = "Cher Gardien :\n        Merci pour votre soutien et votre reconnaissance envers « La Nuit de l'Oubli ». Afin d'améliorer l'expérience de jeu des Gardiens du secret au sein de l'Université de Misargh, nous vous invitons sincèrement à remplir le questionnaire d'expérience suivant. En remerciement de votre participation, nous avons préparé « Argent » × 200 en récompense, que vous pourrez obtenir dès la fin du questionnaire. La date limite pour remplir le questionnaire est le 12 octobre à 9h00, veuillez donc le compléter à temps.\n        <SurveyLink:[Cliquez ici pour remplir]>\n        Nous écoutons attentivement chaque suggestion des Gardiens du secret. Vos retours contribueront certainement à rendre l'Université de Misargh de plus en plus excellente !\n        — Que la Clé d'Argent éclaire ton chemin."
  },
  Mail_89915_Name = {
    Text = "Questionnaire de retour d'expérience V2.6.1"
  },
  Mail_89915_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  },
  Mail_89997_Desc = {
    Text = "Cher gardien,\nL'événement « Un demi-pas de distance·clon » est terminé. Les « Pièces de poupée » restantes seront converties en « Billet Rose Dorée*40 » pour chaque unité. Veuillez vérifier."
  },
  Mail_89997_Name = {
    Text = "Récupération des pièces de poupée"
  },
  Mail_89997_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_90000_Desc = {
    Text = "Cher gardien :\nSelon vos excellentes performances dans « L'ombre convoitant le Royaume divin : marées inhabituelles », vous recevrez les récompenses suivantes. Veuillez vérifier."
  },
  Mail_90000_Name = {
    Text = "Compensation pour récompense de jeton de personnalisation « Illusion minimaliste »"
  },
  Mail_90000_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_90015_Desc = {
    Text = "Cher gardien,\nL'événement du 1,5e anniversaire est terminé. Les « Voucher de Tenue Fantastique Simple (phase 1) » restants seront échangés contre « Invitation de l'Incorporel*1 » pour chaque unité. Veuillez vérifier."
  },
  Mail_90015_Name = {
    Text = "Récupération du bon d'apparence simplifiée (phase 1)"
  },
  Mail_90015_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_90231_Desc = {
    Text = "Cher gardien,\nL'événement « Prisonnier du Mirroir » est terminé. Les « Livre de sens commun », « Livre de mathématiques » et « Livre de littérature » restants seront échangés contre « Billet Rose Dorée*40 » par unité. Veuillez vérifier."
  },
  Mail_90231_Name = {
    Text = "Récupération de la monnaie du prisonnier miroir"
  },
  Mail_90231_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_91725_Desc = {
    Text = "Cher gardien du secret :\nL'événement « Cérémonie des Profondeurs·clon » est terminé. Les « Larmes du Sacrificateur », « Sang du sacrificateur » et « Moelle du sacrificateur » restants seront échangés au taux de « Billet Rose Dorée » × 40 par unité. Veuillez vérifier."
  },
  Mail_91725_Name = {
    Text = "Récupération de la monnaie des activités du sacrifice abyssal"
  },
  Mail_91725_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_94424_Desc = {
    Text = "Cher gardien du secret :\nL'événement « La Grande Conquête » est terminé. Les « Délicieux barbecue de Léon » restants seront échangés contre « Billet Rose Dorée » × 40 pour chaque unité. Veuillez noter."
  },
  Mail_94424_Name = {
    Text = "Récupération de la monnaie du rôti de Léo"
  },
  Mail_94424_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_94425_Desc = {
    Text = "Cher gardien,\nL'événement « Grande Conquête » est terminé. Les « Voucher de Conception d'habit Fantastique Minimaliste (2e édition) » restants seront échangés contre « Invitation de l'Incorporel*1 » pour chaque unité. Veuillez vérifier."
  },
  Mail_94425_Name = {
    Text = "Récupération du bon d'échange pour tenue d'illusion simplifiée (phase 2)"
  },
  Mail_94425_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_94503_Desc = {
    Text = "Ma lumière :  \n\nDepuis que Castor et moi sommes arrivés ici, votre sollicitude à notre égard nous a presque redonné une nouvelle vie. Merci pour le gâteau d'anniversaire que vous nous avez préparé. Je tiens à m'excuser sincèrement d'avoir confondu les deux petits oiseaux que vous avez dessinés sur le gâteau avec des papillons, mais nous apprécions vraiment ce cadeau. C'est même la première fois que nous recevons un cadeau d'anniversaire de la part de quelqu'un d'autre.  \nNous avons également reçu une carte de vœux de l'école, envoyée par le Doyen Khôlert. Sur l'enveloppe blanche était apposé un sceau doré et luxueux, et à l'intérieur se trouvaient des messages pleins de bienveillance. C'est vraiment un endroit chaleureux, et jamais, dans toute notre vie, nous n'avons connu un moment aussi heureux qu'aujourd'hui.  \nVenez donc célébrer notre anniversaire avec Castor et moi. C'est une tradition que nous avons toujours respectée depuis notre enfance. Et en tant que nos bienfaiteurs, nous vous avons également préparé un cadeau en échange : une couronne tressée avec les plumes que Castor a perdues.  \nJe vous offre humblement cette couronne grossièrement confectionnée, afin d'exprimer un peu notre profonde admiration. Je souhaite passer le reste de ma vie à vos côtés, poursuivant la grande vision de cette école, et éliminant le véritable mal et les ténèbres.  \nÇa fait longtemps que je n'avais plus fait ce genre de chose, et Castor a même plaisanté en disant que mon habileté n'était plus aussi bonne qu'autrefois. J'espère que vous ne la trouverez pas déplaisante.  \n\nPollux"
  },
  Mail_94503_Name = {
    Text = "Couronne de plumes..."
  },
  Mail_94503_Sender = {Text = "Pollux"},
  Mail_95382_Desc = {
    Text = "Petit mignon : \n\nPetit, aujourd'hui est le jour de ma venue. \nNon pas en tant que boule de feu ardente, mais comme l'anniversaire de cette fille appelée Katigura. \nSelon les coutumes de ma vie passée, nous organiserons un grand banquet ce jour-là, profitant de bons vins et de viandes grillées. \nBien sûr, il y aura toujours des petits malins qui, sans tenir compte de l'ambiance, se moqueront de moi en disant que j'ai un an de plus, alors je leur ai salué avec mon poing. \nEt maintenant, ce banquet a une nouvelle fonction, pour nous permettre de nous remémorer les temps passés. \nCette année, je prévois d'ajouter une activité, à savoir - chasser notre petit ! \nSais-tu quoi ? J'ai hâte de te capturer pour mon banquet, avec ton adorable expression timide, ton regard flou à moitié ivre, et le parfum sucré qui émane de toi pour décorer mon anniversaire cette année, ce sera le meilleur cadeau d'anniversaire que j'ai jamais reçu depuis ma naissance ! \nIl est trop tard pour préparer un plan d'évasion maintenant, car quand tu liras cette lettre... je suis déjà devant ta porte. \nN'aie pas peur, petit, si tout se passe bien, tu n'entendras ici que les meilleures histoires et goûteras les plats les plus délicieux. \nBien sûr, il est normal qu'un petit animal capturé ait quelques accidents, n'est-ce pas ? \nViens avec moi, petit, ta belle soirée est destinée à être passée avec moi. \n\nKatigura"
  },
  Mail_95382_Name = {
    Text = "Dîner des temps..."
  },
  Mail_95382_Sender = {Text = "Kadigula"},
  Mail_95465_Desc = {
    Text = "Cher gardien du secret :\nL'événement « Manuel du Détective·clon » est terminé. Nous allons convertir les « Jetons décisifs » restants du gardien selon un taux de « Billet Rose Dorée » × 40 par unité. Veuillez vérifier."
  },
  Mail_95465_Name = {
    Text = ": Récupération de jetons"
  },
  Mail_95465_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_95875_Desc = {
    Text = "Cher gardien :\nL'événement « Esthétique nécrotique » est terminé. Les « Ossements pourris de la main » restants seront échangés contre « Billet Rose Dorée*40 » pour chaque unité. Veuillez vérifier."
  },
  Mail_95875_Name = {
    Text = "Récupération d'os de main corrompue"
  },
  Mail_95875_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_96012_Desc = {
    Text = "Cher gardien du secret :\nL'événement « La Chute des Mille Soleils » est terminé. Les objets d'événement restants seront échangés contre « Billet Rose Dorée*40 » pour chaque unité. Veuillez vérifier."
  },
  Mail_96012_Name = {
    Text = "Récupération de balles"
  },
  Mail_96012_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_96323_Desc = {
    Text = "Monsieur/Madame Gardien du Secret : \n\nCélébrer un anniversaire en tant que vivant, c'est pour recueillir un sens dans le temps qui reste. Et moi, je ne fais que profiter de cette nuit pour intensifier le parfum de la mort. \nCes défunts qui ne luttent plus, qui n'ont plus d'obsessions, ont vu toute leur souillure lavée. Leurs regrets, tels de fins sels, se fondent entre les lignes de sang au moment où la cuisson est parfaite, formant une fragrance humide et docile. Leurs os émettent de légers craquements, la graisse qui suinte de leur peau est délicate comme de la menthe, tandis que les paroles inachevées au fond de leur âme s'échappent lentement lors de la cuisson, laissant une douce douceur subtile. J'ai déjà commencé à imaginer à quoi tu ressemblerais en tant qu'objet paisible — le craquement de ta peau se tendant devant le feu, les émotions s'élevant entre tes chair et os, la douceur de ton âme pure progressivement avalée... \nMais tu es différent. \nTu brilles encore, tu palpites encore, mais tu as un parfum que nul autre défunt ne peut égaler, enivrant et captivant. Tu es la maturité que je suis prêt à attendre, et j'espère même que cette attente puisse durer plus longtemps que l'éternité. \nDans ces innombrables anneaux répétitifs, ta présence donne un sens à mon anniversaire. Ce n'est plus seulement pour un repas délicieux, mais aussi pour la vie qui bat encore en toi. \n\nDoresain"
  },
  Mail_96323_Name = {
    Text = "Attente éternelle..."
  },
  Mail_96323_Sender = {Text = "Dulcain"},
  Mail_97157_Desc = {
    Text = "Cher gardien du secret :\nL'événement « Texte temporaire » est terminé. Les « Teinture du réel », « Teinture des rêves » et « Teinture de folie » restants seront échangés contre « Billet Rose Dorée » × 40 pour chaque unité. Veuillez vérifier."
  },
  Mail_97157_Name = {
    Text = "Récupération de colorants"
  },
  Mail_97157_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_97707_Desc = {
    Text = "Cher gardien du secret :\nL'événement « Cérémonie de la Naissance Divine » est terminé. Les « Aromathérapie apaisante », « Diffuseur de cauchemar » et « Aromathérapie d'Attrape-rêves » restants seront échangés contre « Billet Rose Dorée*40 » pour chaque unité. Veuillez vérifier."
  },
  Mail_97707_Name = {
    Text = "Récupération de parfum"
  },
  Mail_97707_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_97893_Desc = {
    Text = "Cher gardien :\nL'événement « Si tout est normal » est terminé. Les « Coquillages de spécialité côtière » restants seront convertis en « Billet Rose Dorée*40 » pour chaque unité. Veuillez vérifier."
  },
  Mail_97893_Name = {
    Text = "Recyclage des Coquillages de spécialité côtière"
  },
  Mail_97893_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_97999_Desc = {
    Text = "Cher Gardien :\nL'événement « Pas de bonbons, pas de paix ! » est terminé. Les « Bonbons au potiron au goût étrange » restants seront échangés contre « Élixir de Cœur d'argent*60 » pour chaque unité. Veuillez vérifier vos récompenses, Gardien."
  },
  Mail_97999_Name = {
    Text = "Récupération de bonbons au potiron au goût étrange"
  },
  Mail_97999_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_98052_Desc = {
    Text = "Cher gardien :\nL'événement « Porte des Mille Phénomènes·clon » est terminé. Nous allons récupérer les « Pointeur final » restants du gardien selon un taux de « Billet Rose Dorée*40 » par unité. Veuillez vérifier."
  },
  Mail_98052_Name = {
    Text = "Récupération de l'aiguille ultime"
  },
  Mail_98052_Sender = {
    Text = "Conseil de l'Université Missaga"
  },
  Mail_98182_Desc = {
    Text = "Cher gardien :\nDans la mise à jour V2.3.1, nous avons procédé à la récupération uniforme des Particules de Résonance excédentaires. Ces particules seront récupérées et converties au taux de « Billet Rose Dorée*5000 » par unité. Veuillez vérifier."
  },
  Mail_98182_Name = {
    Text = "Compensation pour la récompense de récupération excédentaire des particules de résonance V2.3.1"
  },
  Mail_98182_Sender = {
    Text = "Bureau des affaires de l'Université Missaga"
  }
})
return Text_Mail
