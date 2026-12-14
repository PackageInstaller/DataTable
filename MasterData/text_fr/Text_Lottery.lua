__reload_all = true
local System = require("System.System")
local readonly = System.readonly
local Text_Lottery = readonly({
  Lottery_116466_DrawBtnText = {
    Text = "Demander une bénédiction"
  },
  Lottery_116466_DrawTitle = {
    Text = "Rituel de bénédiction"
  },
  Lottery_116466_Name = {
    Text = "Lavage du corps"
  },
  Lottery_116466_RuleContent = {
    Text = "<Title:Introduction>\n1. Chaque échange consommera 750 « Offrande de visite » / « Rituel de confession » / « Loyauté et hommage », et vous obtiendrez aléatoirement cinq récompenses d'objets. \n2. Les récompenses d'objets pour chaque rituel sont divisées en deux types : « Objet spécial » et « Objet ordinaire ». Lors de la réinitialisation, il est possible de réinitialiser le nombre restant d'objets spécifiés à la limite. Les règles spécifiques sont : \n(1) Pour les 2 premières réinitialisations : lorsque le nombre restant d'« objets spéciaux » est épuisé, le Gardien peut choisir de réinitialiser. Après réinitialisation, le nombre restant d'« objets spéciaux » et d'« objets ordinaires » sera réinitialisé à la limite ; il peut également choisir de continuer l'échange, mais lorsque le nombre restant d'« objets ordinaires » est également épuisé, il devra procéder à la réinitialisation avant de pouvoir continuer l'échange. \n(2) À partir de la 3e réinitialisation : une réinitialisation ne peut être effectuée que lorsque le nombre restant d'« objets ordinaires » est épuisé. La réinitialisation remettra le nombre restant d'« objets ordinaires » à la limite, et les « objets spéciaux » ne seront plus réinitialisés."
  },
  Lottery_116467_Name = {
    Text = "Confession de l'Âme"
  },
  Lottery_116468_Name = {
    Text = "Précipitation des péchés"
  },
  Lottery_125044_DrawBtnText = {Text = "Offrande"},
  Lottery_125044_DrawTitle = {
    Text = "Maison hantée"
  },
  Lottery_125044_Name = {
    Text = "Table d'offrande sculptée"
  },
  Lottery_125044_RuleContent = {
    Text = "<Title:Présentation>\n1. Chaque « offrande » consomme 750 « pâte de poire » et permet d'obtenir aléatoirement cinq récompenses parmi les objets de la « maison hantée ».\n2. Les récompenses d'objets de la « maison hantée » se divisent en « objets spéciaux » et « objets ordinaires ». Lors de la réinitialisation, il est possible de remettre à zéro le nombre restant d'objets spéciaux à leur limite, selon les règles suivantes :\n(1) Pour les 5 premières réinitialisations : lorsque les « objets spéciaux » n'ont plus de quantité restante, le gardien du secret peut choisir de réinitialiser. Cela remettra à zéro le nombre restant d'« objets spéciaux » et d'« objets ordinaires » à leur limite ; il peut aussi choisir de continuer à échanger. Lorsque les « objets ordinaires » n'ont plus de quantité restante, une réinitialisation est nécessaire pour continuer l'échange.\n(2) À partir de la 6e réinitialisation : il est possible de réinitialiser uniquement lorsque les « objets ordinaires » n'ont plus de quantité restante. La réinitialisation remettra à zéro le nombre restant d'« objets ordinaires » à leur limite, les « objets spéciaux » ne seront plus réinitialisés."
  },
  Lottery_126065_DrawBtnText = {
    Text = "Échange de cadeaux"
  },
  Lottery_126065_DrawTitle = {
    Text = "Boutique du théâtre"
  },
  Lottery_126065_Name = {
    Text = "Boutique du théâtre"
  },
  Lottery_126065_RuleContent = {
    Text = "<Title:Introduction>\n1. Chaque « échange de cadeaux » consommera 750 « Billet de velours » et permettra d'obtenir aléatoirement cinq récompenses parmi les objets du « Billet de velours ».\n2. Les récompenses d'objets sont divisées en « Objet spécial » et « Objet ordinaire ». Lors de la réinitialisation, il est possible de remettre à zéro le nombre restant des récompenses d'objets spéciaux à la limite, selon les règles suivantes :\n(1) Pour les 5 premières réinitialisations : lorsque le nombre restant d'« objets spéciaux » est épuisé, le Gardien peut choisir de réinitialiser. Après la réinitialisation, le nombre restant des « objets spéciaux » et « objets ordinaires » sera remis à zéro à la limite ; il peut aussi choisir de continuer à échanger. Lorsque le nombre restant d'« objets ordinaires » est également épuisé, une réinitialisation est nécessaire pour continuer l'échange.\n(2) À partir de la 6e réinitialisation et au-delà : une réinitialisation ne peut être effectuée que lorsque le nombre restant d'« objets ordinaires » est épuisé. La réinitialisation remettra le nombre restant d'« objets ordinaires » à la limite, les « objets spéciaux » ne seront plus réinitialisés."
  },
  Lottery_129914_Name = {
    Text = "Jardin de Croissance"
  },
  Lottery_129915_DrawBtnText = {
    Text = "Disperser la Poussière d'Écailles"
  },
  Lottery_129915_DrawTitle = {
    Text = "Jardin de Pissenlits"
  },
  Lottery_129915_Name = {
    Text = "Jardin de Culture"
  },
  Lottery_129915_RuleContent = {
    Text = "<Title:Introduction>\n1, Chaque échange consommera «Poussière d'Écailles Pâles»/«Poussière d'Écailles Rouges»/«Poussière d'Écailles Brillantes» × 750, et vous obtiendrez aléatoirement cinq récompenses d'objets du «Jardin de Pissenlits».\n2, Les récompenses d'objets de chaque «Jardin de Pissenlits» sont divisées en deux types : «Objet spécial» et «Objet ordinaire». Lors de la réinitialisation, il est possible de remettre la quantité restante des récompenses d'Objets spéciaux à leur maximum. Les règles spécifiques sont les suivantes :\n(1)Les 2 premières réinitialisations : lorsque les «Objets spéciaux» n'ont plus de quantité restante, le Gardien peut choisir de réinitialiser, ce qui remettra la quantité restante des «Objets spéciaux» et des «Objets ordinaires» à leur maximum ; il peut également choisir de continuer à échanger. Lorsque les «Objets ordinaires» n'ont également plus de quantité restante, une réinitialisation est nécessaire pour continuer à échanger.\n(2)À partir de la 3e réinitialisation : la réinitialisation ne peut être effectuée que lorsque les «Objets ordinaires» n'ont plus de quantité restante. La réinitialisation remettra la quantité restante des «Objets ordinaires» à leur maximum, et les «Objets spéciaux» ne seront plus réinitialisés."
  },
  Lottery_129916_Name = {
    Text = "Jardin en Fleurs"
  },
  Lottery_130578_Name = {
    Text = "Coffre numéro deux"
  },
  Lottery_130579_DrawBtnText = {
    Text = "Coquillage à remettre"
  },
  Lottery_130579_DrawTitle = {
    Text = "Trésor de Mosk"
  },
  Lottery_130579_Name = {
    Text = "Coffre numéro un"
  },
  Lottery_130579_RuleContent = {
    Text = "<Title:Introduction>\n1, Chaque échange consommera «Conque numéro un»/«Escargot de mer numéro deux»/«Coquillage marin numéro trois» × 750, et vous obtiendrez au hasard cinq objets en récompense dans «Trésor de Mosk».\n2, Chaque récompense d'objet dans «Trésor de Mosk» est divisée en deux types : «Objet spécial» et «Objet ordinaire». Lors de la réinitialisation, vous pouvez ramener le nombre restant des objets spécifiés à leur limite. Les règles spécifiques sont :\n(1) Pour les 2 premières réinitialisations : Lorsque le nombre d'«Objet spécial» est épuisé, le Gardien peut choisir de réinitialiser. Après la réinitialisation, le nombre restant d'«Objet spécial» et d'«Objet ordinaire» sera ramené à la limite ; il peut également choisir de continuer les échanges. Lorsque le nombre d'«Objet ordinaire» est également épuisé, une réinitialisation est nécessaire pour continuer les échanges.\n(2) À partir de la 3ème réinitialisation : La réinitialisation ne peut être effectuée que lorsque le nombre d'«Objet ordinaire» est épuisé. La réinitialisation ramènera le nombre restant d'«Objet ordinaire» à la limite, tandis que les «Objets spéciaux» ne seront plus réinitialisés."
  },
  Lottery_130580_Name = {
    Text = "Coffre numéro trois"
  },
  Lottery_141552_Name = {
    Text = "Bénédiction de Givre"
  },
  Lottery_141553_DrawBtnText = {
    Text = "Recevoir des Bénédictions"
  },
  Lottery_141553_DrawTitle = {
    Text = "Rituels de la Fée"
  },
  Lottery_141553_Name = {
    Text = "Bénédiction de Neige"
  },
  Lottery_141553_RuleContent = {
    Text = "<Title:Introduction>\n1. Chaque «Recevoir des Bénédictions» consommera 750 «Pomme Cramoisie»/«Pomme Dorée»/«Pomme Bonbon» pour obtenir aléatoirement cinq récompenses d'objets des «Rituels de la Fée».\n2. Les récompenses d'objets de chaque «Rituels de la Fée» sont divisées en deux types : «Objet spécial» et «Objet ordinaire». Lors d'une réinitialisation, la quantité restante des récompenses d'Objet spécial peut être réinitialisée jusqu'à la limite. Les règles spécifiques sont les suivantes :\n(1) 2 premières Réinitialisations : Lorsque les «Objets spéciaux» n'ont plus de quantité restante, les Gardiens du secret peuvent choisir de réinitialiser, ce qui remettra les quantités restantes des «Objets spéciaux» et des «Objets ordinaires» à la limite ; ou ils peuvent choisir de continuer à échanger. Lorsque les «Objets ordinaires» n'ont également plus de quantité restante, une réinitialisation doit être effectuée pour continuer à échanger.\n(2) À partir de la 3e Réinitialisation : Une réinitialisation ne peut être effectuée que lorsque les «Objets ordinaires» n'ont plus de quantité restante. La réinitialisation restaurera la quantité restante des «Objets ordinaires» à la limite, tandis que les «Objets spéciaux» ne seront plus réinitialisés."
  },
  Lottery_141554_Name = {
    Text = "Bénédiction de Blanc"
  },
  Lottery_147104_Name = {
    Text = "Texte temporaire"
  },
  Lottery_147105_DrawBtnText = {
    Text = "Texte temporaire"
  },
  Lottery_147105_DrawTitle = {
    Text = "Texte temporaire"
  },
  Lottery_147105_Name = {
    Text = "Texte temporaire"
  },
  Lottery_147105_RuleContent = {
    Text = "<Title:Introduction>\n1, Chaque échange consommera «Temporaire»/«Temporaire»/«Temporaire» × 750 et vous permettra d'obtenir aléatoirement cinq récompenses d'objets de «Temporaire».\n2, Les récompenses d'objets de chaque «Temporaire» sont divisées en deux types : «Objet spécial» et «Objet ordinaire». Lors de la réinitialisation, il est possible de remettre la quantité restante des récompenses d'«Objet spécial» à la limite maximale. Les règles spécifiques sont les suivantes :\n(1)Les 2 premières réinitialisations : lorsque les «Objets spéciaux» n'ont plus de quantité restante, le Gardien peut choisir de réinitialiser ; après réinitialisation, la quantité restante des «Objets spéciaux» et des «Objets ordinaires» sera remise à la limite maximale. Il peut également choisir de continuer à échanger ; lorsque les «Objets ordinaires» n'ont également plus de quantité restante, une réinitialisation est nécessaire pour continuer à échanger.\n(2)À partir de la 3e réinitialisation : la réinitialisation ne peut être effectuée que lorsque les «Objets ordinaires» n'ont plus de quantité restante ; la réinitialisation remettra la quantité restante des «Objets ordinaires» à la limite maximale, et les «Objets spéciaux» ne seront plus réinitialisés."
  },
  Lottery_147106_Name = {
    Text = "Texte temporaire"
  },
  Lottery_151581_Name = {
    Text = "Jusqu'à ce que la mort nous sépare"
  },
  Lottery_151582_DrawBtnText = {Text = "Concocter"},
  Lottery_151582_DrawTitle = {Text = "Chaudron"},
  Lottery_151582_Name = {
    Text = "Duel mortel"
  },
  Lottery_151582_RuleContent = {
    Text = "<Title:Présentation>\n1. Chaque échange consomme «Jeton du crapaud sinistre» / «Jeton du crapaud pâle» / «Jeton de la belle crapaude» × 750 et accorde aléatoirement cinq objets du «Chaudron à potions».\n2. Les récompenses d'objets de chaque «Chaudron à potions» se divisent en «Objet spécial» et «Objet ordinaire». Lors de la réinitialisation, le nombre restant de récompenses en «Objet spécial» peut être remis au maximum. Règles précises :\n(1) Pour les 2 premières réinitialisations : lorsqu'il ne reste plus d'«Objet spécial», le Gardien du secret peut choisir de réinitialiser. La réinitialisation remet le nombre restant d'«Objet spécial» et d'«Objet ordinaire» au maximum. Il peut aussi choisir de continuer à échanger ; lorsqu'il ne reste plus d'«Objet ordinaire», une réinitialisation est nécessaire pour continuer les échanges.\n(2) À partir de la 3e réinitialisation : une réinitialisation n'est possible que lorsqu'il ne reste plus d'«Objet ordinaire». Elle remet le nombre restant d'«Objet ordinaire» au maximum, et les «Objet spécial» ne sont plus réinitialisés."
  },
  Lottery_151583_Name = {
    Text = "Le pari du martyr"
  },
  Lottery_44279_DrawBtnText = {
    Text = "Échanger des articles"
  },
  Lottery_44279_DrawTitle = {
    Text = "Salle de vente de l'église"
  },
  Lottery_44279_Name = {
    Text = "La boutique de Mme Grey"
  },
  Lottery_44279_RuleContent = {
    Text = "<Title:Introduction>\n·Bienvenue à tous les gardiens au « marché de charité de l'église » ! Ici, vous pouvez échanger des marchandises dans les magasins en utilisant des « coupons de charité », avec des produits exclusifs à l'événement comme la SR roue du destin « homme dans le miroir », le noyau éclatant et le noyau pur qui vous attendent !\n\n<Title: Boutique>\n1. Il y a trois boutiques au marché de charité de l'église, leurs heures d'ouverture sont les suivantes :\n· Boutique « La petite boutique de Madame Gray » : ouverte dès le départ.\n· Boutique « La vente magique de John » : ouvre le 4ème jour de l'événement.\n· Boutique « Vente de Smith » : ouvre le 7ème jour de l'événement.\n2. Les marchandises dans les différentes boutiques sont variées, les gardiens peuvent choisir des articles à échanger selon leurs besoins.\n3. Chaque boutique contient des articles spéciaux et ordinaires, chaque échange consommera 600 « coupons de charité », et vous recevrez aléatoirement cinq articles parmi ceux de la boutique.\n\n<Title: Réapprovisionnement>\n1. Lorsque tous les articles spéciaux d'une boutique ont été échangés, les gardiens peuvent demander un réapprovisionnement ou choisir de continuer à échanger. Lorsque tous les articles d'une boutique ont été échangés, les gardiens doivent demander un réapprovisionnement avant de pouvoir continuer à échanger.\n2. Pour les deux premières demandes de réapprovisionnement de chaque boutique, la quantité restante de tous les articles de la boutique sera réapprovisionnée au maximum, à partir de la 3ème demande, les articles spéciaux ne seront plus réapprovisionnés, seuls les articles ordinaires seront complétés. Après le réapprovisionnement, la quantité restante d'articles non échangés précédemment ne sera pas conservée, les gardiens doivent bien réfléchir avant de demander un réapprovisionnement.~\n\n"
  },
  Lottery_44280_Name = {
    Text = "Vente spéciale de Smith"
  },
  Lottery_44281_Name = {
    Text = "La vente miraculeuse de Big John"
  },
  Lottery_48730_DrawBtnText = {
    Text = "Échange de noyau de graine"
  },
  Lottery_48730_DrawTitle = {
    Text = "Prolifération du désir"
  },
  Lottery_48730_Name = {
    Text = "Prolifération du désir"
  },
  Lottery_48730_RuleContent = {
    Text = "<Title:Introduction>\n1. Chaque « Échange de graine mère » consomme 750 « Graine mère » et donne aléatoirement cinq récompenses de « Prolifération du désir ». \n2. Les récompenses de « Prolifération du désir » se divisent en deux types : « Objet spécial » et « Objet ordinaire ». La rétroaction permet de réinitialiser la quantité restante des « Objet spécial » à la limite maximale. Les règles détaillées sont les suivantes : \n(1) Lors des 4 premières rétroactions : lorsque la quantité restante des « Objet spécial » est épuisée, le Gardien peut choisir d'effectuer une rétroaction. Après la rétroaction, la quantité restante des « Objet spécial » et des « Objet ordinaire » sera réinitialisée à la limite maximale. Il est également possible de continuer l'échange. Lorsque la quantité restante des « Objet ordinaire » est également épuisée, une rétroaction sera nécessaire pour continuer les échanges. \n(2) À partir de la 5e rétroaction : la rétroaction ne peut être effectuée qu'après l'épuisement de la quantité restante des « Objet ordinaire ». La rétroaction réinitialisera la quantité restante des « Objet ordinaire » à la limite maximale, tandis que les « Objet spécial » ne seront plus réinitialisés."
  },
  Lottery_52046_Name = {
    Text = "Autel d'âme"
  },
  Lottery_52047_Name = {
    Text = "Autel de sang"
  },
  Lottery_52048_DrawBtnText = {
    Text = "Offrir un sacrifice"
  },
  Lottery_52048_DrawTitle = {
    Text = "Réponse de l'Abyss"
  },
  Lottery_52048_Name = {
    Text = "Autel d'Erin"
  },
  Lottery_52048_RuleContent = {
    Text = "<Title:Introduction>\n1. «La Réponse des Abîmes» se compose de trois autels, avec les horaires suivants :\n·«Autel d'Erin» : du 17 juin 9h au 8 juillet 9h.\n·«Autel de sang» : du 19 juin 9h au 8 juillet 9h.\n·«Autel d'âme» : du 21 juin 9h au 8 juillet 9h.\n2. Chaque sacrifice consommera 500«larmes sacrificielles»/«sang sacrificiel»/«moelle sacrificielle», permettant d'obtenir aléatoirement cinq récompenses d'objets de l'autel.\n3. Les récompenses d'objets de chaque autel se divisent en «dons du royaume divin» et « rétributions banales », lors de la réinitialisation, il est possible de remettre à niveau le nombre restant de la récompense d'objet désignée. Les règles spécifiques sont :\n(1) Pour les deux premières réinitialisations : lorsque les «dons du royaume divin» n'ont plus de quantité restante, le gardien peut choisir de réinitialiser, ce qui remettra le nombre restant des «dons du royaume divin» et des « rétributions banales » à leur maximum ; il peut également choisir de continuer à offrir des sacrifices, et lorsque les « rétributions banales » n'ont plus de quantité restante, une réinitialisation sera nécessaire pour continuer à offrir des sacrifices.\n(2) À partir de la 3ème réinitialisation : une réinitialisation peut être effectuée seulement lorsque les « rétributions banales » n'ont plus de quantité restante, la réinitialisation remettra le nombre restant des « rétributions banales » à leur maximum, et les «dons du royaume divin» ne seront plus réinitialisés"
  },
  Lottery_55169_DrawBtnText = {
    Text = "Échange de poèmes"
  },
  Lottery_55169_DrawTitle = {
    Text = "La maison de fleurs de Colette"
  },
  Lottery_55169_Name = {
    Text = "Jardin des iris"
  },
  Lottery_55169_RuleContent = {
    Text = "<Title:Introduction>\n1, «La maison de fleurs de Colette» possède trois parterres de fleurs, dont les horaires d'ouverture sont les suivants :\n·«Parterre d'iris» : ouverture le 10 août à 9h.\n·«Parterre de campanules» : ouverture le 12 août à 9h.\n·«Parterre de roses» : ouverture le 14 août à 9h.\n2, Chaque échange consommera 750 «poésie mélancolique»/«Poème de Regret»/«Poème joyeux» et vous permettra d'obtenir aléatoirement cinq récompenses d'objets du parterre de fleurs.\n3, Les récompenses d'objets de chaque parterre de fleurs sont divisées en deux types : «Objet spécial» et «Objet ordinaire». Lors de la réinitialisation, il est possible de remettre la quantité restante des récompenses d'«Objet spécial» à la limite maximale. Les règles spécifiques sont les suivantes :\n(1)Les 2 premières réinitialisations : lorsque les «Objets spéciaux» n'ont plus de quantité restante, le Gardien peut choisir de réinitialiser ; après réinitialisation, la quantité restante des «Objets spéciaux» et des «Objets ordinaires» sera remise à la limite maximale. Il peut également choisir de continuer à échanger ; lorsque les «Objets ordinaires» n'ont également plus de quantité restante, une réinitialisation est nécessaire pour continuer à échanger.\n(2)À partir de la 3e réinitialisation : la réinitialisation ne peut être effectuée que lorsque les «Objets ordinaires» n'ont plus de quantité restante ; la réinitialisation remettra la quantité restante des «Objets ordinaires» à la limite maximale, et les «Objets spéciaux» ne seront plus réinitialisés.\n4, Après le 14 septembre à 9:00(GMT+8), les «Poèmes» restants non échangés seront récupérés au taux de «Billet Rose Dorée*40» par unité. Veuillez, Gardien, penser à vérifier vos e-mails."
  },
  Lottery_55170_Name = {
    Text = "Jardin de campanules"
  },
  Lottery_55171_Name = {
    Text = "Jardin de roses"
  },
  Lottery_58139_Name = {
    Text = "Vente spéciale de Smith"
  },
  Lottery_58140_Name = {
    Text = "La vente miraculeuse de Big John"
  },
  Lottery_58141_DrawBtnText = {
    Text = "Échanger des articles"
  },
  Lottery_58141_DrawTitle = {
    Text = "Salle de vente de l'église"
  },
  Lottery_58141_Name = {
    Text = "La boutique de Mme Grey"
  },
  Lottery_58141_RuleContent = {
    Text = "<Title:Présentation>\n1. Il y a trois magasins au total dans « Vente de charité au sanctuaire », avec les horaires d'ouverture suivants :\n· « La petite boutique de Madame Grey » : ouverture le 24 mars à 9h ;\n· « La vente de charité extraordinaire de Grand John » : ouverture le 27 mars à 9h ;\n· « La vente spéciale de Smith » : ouverture le 30 mars à 9h.\n2. Chaque échange consomme 750 « Bons de charité » et permet d'obtenir aléatoirement 5 récompenses parmi celles proposées par le magasin.\n3. Les récompenses des magasins sont divisées en deux catégories : « Objets spéciaux » et « Objets ordinaires ». Une réinitialisation permet de restaurer la quantité restante d'objets spéciaux jusqu'à la limite maximale. Les règles détaillées sont les suivantes :\n(1) Lors des 2 premières réinitialisations : lorsque la quantité restante d'« Objets spéciaux » arrive à zéro, le Gardien peut choisir de faire une réinitialisation, ce qui restaurera la quantité restante d'« Objets spéciaux » et d'« Objets ordinaires » jusqu'à leurs limites maximales ; il peut aussi choisir de continuer à échanger, et une réinitialisation sera nécessaire uniquement lorsque la quantité restante d'« Objets ordinaires » arrive également à zéro pour pouvoir continuer les échanges ;\n(2) À partir de la 3e réinitialisation : la réinitialisation ne pourra être effectuée que lorsque la quantité restante d'« Objets ordinaires » sera épuisée. La réinitialisation restaurera la quantité restante d'« Objets ordinaires » jusqu'à la limite maximale, mais les « Objets spéciaux » ne seront plus réinitialisés."
  },
  Lottery_58889_DrawBtnText = {
    Text = "Offrir un sacrifice"
  },
  Lottery_58889_DrawTitle = {
    Text = "Réponse de l'Abyss"
  },
  Lottery_58889_Name = {
    Text = "Autel d'Erin"
  },
  Lottery_58889_RuleContent = {
    Text = "<Title:Introduction>\n1. Il y a trois autels dans « Réponse de l'Abyss », avec les horaires d'ouverture suivants :\n· « Autel des Larmes Cristallines » : ouvert le 9 mars à 9h.\n· « Autel de Sang de Gorille » : ouvert le 11 mars à 9h.\n· « Autel des Âmes » : ouvert le 13 mars à 9h.\n2. Chaque offrande consommera 750 « Larmes du Sacrificateur » / « Sang du Sacrificateur » / « Moelle du Sacrificateur », et vous obtiendrez aléatoirement cinq récompenses parmi les objets de l'autel.\n3. Les récompenses des objets de chaque autel se divisent en deux catégories : « Objet spécial » et « Objet ordinaire ». Lors de la réinitialisation, il est possible de remettre à zéro la quantité restante des récompenses d'objets désignés à leur maximum, selon les règles suivantes :\n(1) Pour les trois premières réinitialisations : lorsque les « objets spéciaux » n'ont plus de quantité restante, le gardien peut choisir de réinitialiser. Après réinitialisation, les quantités restantes des « objets spéciaux » et « objets ordinaires » seront remises à zéro. Il peut également choisir de continuer à offrir des offrandes. Lorsque les « objets ordinaires » n'ont également plus de quantité restante, une réinitialisation doit être effectuée pour continuer à offrir des offrandes.\n(2) À partir de la quatrième réinitialisation : une réinitialisation ne peut être effectuée que lorsque les « objets ordinaires » n'ont plus de quantité restante. La réinitialisation remettra la quantité restante des « objets ordinaires » à leur maximum, les « objets spéciaux » ne seront plus réinitialisés."
  },
  Lottery_58890_Name = {
    Text = "Autel d'âme"
  },
  Lottery_58891_Name = {
    Text = "Autel de sang"
  },
  Lottery_62136_DrawBtnText = {
    Text = "Échange de bourgeons"
  },
  Lottery_62136_DrawTitle = {
    Text = "Gueule de la montagne"
  },
  Lottery_62136_Name = {
    Text = "Ambition dévorante"
  },
  Lottery_62136_RuleContent = {
    Text = "<Title:Introduction>\n1, «Gueule de la montagne» possède trois boutiques d'échange, dont les horaires d'ouverture sont les suivants :\n·«Ambition dévorante» : ouverture le 13 juillet à 9h.\n·«Esprit de vengeance» : ouverture le 15 juillet à 9h.\n·«Espoir de régénération» : ouverture le 17 juillet à 9h.\n2, Chaque échange consommera 750 «Bouton de fleur gelé»/«Bouton de fleur d'argent givré»/«Bouton de soleil» et vous permettra d'obtenir aléatoirement cinq récompenses d'objets de la boutique d'échange.\n3, Les récompenses d'objets de chaque boutique d'échange sont divisées en deux types : «Objet spécial» et «Objet ordinaire». Lors de la réinitialisation, il est possible de remettre la quantité restante des récompenses d'«Objet spécial» à la limite maximale. Les règles spécifiques sont les suivantes :\n(1)Les 2 premières réinitialisations : lorsque les «Objets spéciaux» n'ont plus de quantité restante, le Gardien peut choisir de réinitialiser ; après réinitialisation, la quantité restante des «Objets spéciaux» et des «Objets ordinaires» sera remise à la limite maximale. Il peut également choisir de continuer à échanger ; lorsque les «Objets ordinaires» n'ont également plus de quantité restante, une réinitialisation est nécessaire pour continuer à échanger.\n(2)À partir de la 3e réinitialisation : la réinitialisation ne peut être effectuée que lorsque les «Objets ordinaires» n'ont plus de quantité restante ; la réinitialisation remettra la quantité restante des «Objets ordinaires» à la limite maximale, et les «Objets spéciaux» ne seront plus réinitialisés.\n4, Après le 17 août à 9:00(GMT+8), les «Boutons de fleur» restants non échangés seront récupérés au taux de «Billet Rose Dorée*40» par unité. Veuillez, Gardien, penser à vérifier vos e-mails."
  },
  Lottery_62137_Name = {
    Text = "Esprit de vengeance"
  },
  Lottery_62138_Name = {
    Text = "Espoir de résurrection"
  },
  Lottery_71333_DrawBtnText = {
    Text = "Échange de pièces"
  },
  Lottery_71333_DrawTitle = {
    Text = "Conseils des aînés"
  },
  Lottery_71333_Name = {
    Text = "Conseils des aînés"
  },
  Lottery_71333_RuleContent = {
    Text = "<Title:Introduction>\n1. Chaque « Échange de pièces » consomme 750 « Pièces de pantin » et récompense aléatoirement cinq objets parmi « L'enseignement des aînés ».\n2. Les récompenses d'objets de « L'enseignement des aînés » se divisent en deux catégories : « objets spéciaux » et « objets ordinaires ». Une réinitialisation permet de restaurer la quantité restante des objets spéciaux à la limite maximale. Les règles détaillées sont les suivantes :\n(1) Les 5 premières réinitialisations : lorsque la quantité restante des « objets spéciaux » est épuisée, le Gardien du Secret peut choisir de réinitialiser, ce qui remettra la quantité restante des « objets spéciaux » et des « objets ordinaires » à leur limite maximale ; il peut aussi choisir de continuer les échanges, et devra effectuer une réinitialisation uniquement lorsque la quantité restante des « objets ordinaires » est également épuisée pour pouvoir continuer les échanges.\n(2) À partir de la 6e réinitialisation : la réinitialisation ne pourra être effectuée qu'après l'épuisement de la quantité restante des « objets ordinaires ». La réinitialisation remettra la quantité restante des « objets ordinaires » à leur limite maximale, mais les « objets spéciaux » ne seront plus réinitialisés."
  },
  Lottery_76317_Name = {
    Text = "Trésors précieux"
  },
  Lottery_76318_Name = {
    Text = "Trésor splendide"
  },
  Lottery_76319_DrawBtnText = {
    Text = "Échange d'objets"
  },
  Lottery_76319_DrawTitle = {
    Text = "Trésors cachés de la sorcière"
  },
  Lottery_76319_Name = {
    Text = "Produit réconfortant"
  },
  Lottery_76319_RuleContent = {
    Text = "<Title:Présentation>\n1. Chaque échange consomme 750 « Crânes de Bêtes pâles » / « Crânes de Bêtes ombreuses » / « Crânes de Bêtes vermillon », et récompense aléatoirement cinq objets parmi ceux du trésor.\n2. Les récompenses des trésors se divisent en deux catégories : les « objets spéciaux » et les « objets ordinaires ». Une réinitialisation permet de restaurer la quantité restante des objets récompenses à leur limite maximale. Les règles détaillées sont les suivantes :\n(1) Lors des 2 premières réinitialisations : lorsque les « objets spéciaux » n'ont plus de quantité disponible, le gardien peut choisir de réinitialiser, ce qui restaurera la quantité restante des « objets spéciaux » et des « objets ordinaires » à leur limite maximale. Il peut aussi choisir de continuer à échanger, mais une fois que les « objets ordinaires » n'ont plus de quantité disponible, il faudra effectuer une réinitialisation pour continuer les échanges.\n(2) À partir de la 3e réinitialisation : la réinitialisation ne pourra être effectuée qu'après épuisement des « objets ordinaires ». Elle restaurera la quantité restante des « objets ordinaires » à leur limite maximale, tandis que les « objets spéciaux » ne seront plus réinitialisés."
  },
  Lottery_79567_DrawBtnText = {
    Text = "Soumettre le rapport"
  },
  Lottery_79567_DrawTitle = {
    Text = "Service de traitement neurologique"
  },
  Lottery_79567_Name = {
    Text = "Service de traitement neurologique"
  },
  Lottery_79567_RuleContent = {
    Text = "<Title:Introduction>\n1. Chaque « Soumettre un rapport » consomme 1 000 « Rapports de diagnostic » pour obtenir aléatoirement cinq récompenses d'objets dans la « Salle de traitement neurologique ».\n2. Les récompenses de la « Salle de traitement neurologique » sont réparties en « Objet spécial » et « Objet ordinaire ». Réinitialiser permet de réapprovisionner le stock d'objets spéciaux au maximum. Les règles spécifiques sont les suivantes :\n(1) 5 premières réinitialisations : une fois l'« Objet spécial » épuisé, le Gardien du secret peut réinitialiser pour réapprovisionner entièrement l'« Objet spécial » et l'« Objet ordinaire » ; le Gardien du secret peut également continuer les échanges jusqu'à ce que l'« Objet ordinaire » soit également épuisé, puis réinitialiser pour continuer à échanger.\n(2) À partir de la 6e réinitialisation : le Gardien du secret ne peut réinitialiser qu'une fois l'« Objet ordinaire » épuisé. Réinitialiser ne réapprovisionne que l'« Objet ordinaire » ; l'« Objet spécial » n'est plus réapprovisionné."
  },
  Lottery_81263_DrawBtnText = {
    Text = "Drapeau de signalisation"
  },
  Lottery_81263_DrawTitle = {
    Text = "Trésor de l'équipage"
  },
  Lottery_81263_Name = {
    Text = "Trésor de l'équipage"
  },
  Lottery_81263_RuleContent = {
    Text = "<Title:Présentation>\n1. Chaque « livraison du drapeau » consomme 750 « drapeaux de signalisation » et récompense aléatoirement 5 objets parmi les « Trésors de l'équipage ».\n2. Les récompenses des « Trésors de l'équipage » se divisent en deux catégories : « objets spéciaux » et « objets ordinaires ». La réinitialisation permet de restaurer la quantité restante des objets spéciaux jusqu'à la limite maximale. Les règles détaillées sont les suivantes :\n(1) Lors des 5 premières réinitialisations : lorsque la quantité restante des « objets spéciaux » est épuisée, le Gardien du Secret peut choisir de les réinitialiser. Après la réinitialisation, la quantité restante des « objets spéciaux » et des « objets ordinaires » sera restaurée à la limite maximale. Il est aussi possible de continuer l'échange. Toutefois, lorsque la quantité des « objets ordinaires » est également épuisée, une réinitialisation sera nécessaire avant de pouvoir continuer les échanges.\n(2) À partir de la 6e réinitialisation et au-delà : la réinitialisation ne pourra être effectuée qu'après l'épuisement des « objets ordinaires ». La réinitialisation restaurera la quantité restante des « objets ordinaires » à la limite maximale, mais les « objets spéciaux » ne seront plus réinitialisés."
  },
  Lottery_95604_DrawBtnText = {
    Text = "Échanger des plats"
  },
  Lottery_95604_DrawTitle = {
    Text = "Salle à manger du palais royal"
  },
  Lottery_95604_Name = {
    Text = "Salle à manger du palais royal"
  },
  Lottery_95604_RuleContent = {
    Text = "<Title:Présentation>\n1. Chaque « échange de plats » consomme 750 « os de main corrompus » et donne aléatoirement une récompense parmi les cinq objets disponibles au « Restaurant de la Résidence Royale ».\n2. Les récompenses du « Restaurant de la Résidence Royale » se divisent en deux catégories : les « objets spéciaux » et les « objets ordinaires ». La réinitialisation permet de restaurer la quantité restante des objets spéciaux jusqu'à la limite maximale. Les règles détaillées sont les suivantes :\n(1) Lors des 5 premières réinitialisations : lorsque les « objets spéciaux » n'ont plus de quantité disponible, le Gardien peut choisir de faire une réinitialisation, ce qui restaurera la quantité disponible des « objets spéciaux » et des « objets ordinaires » jusqu'à leurs limites maximales respectives ; il peut également choisir de continuer à échanger, et une fois que les « objets ordinaires » n'ont plus de quantité disponible non plus, une réinitialisation sera nécessaire pour continuer les échanges.\n(2) À partir de la 6e réinitialisation : la réinitialisation ne pourra être effectuée que lorsque les « objets ordinaires » n'auront plus de quantité disponible. La réinitialisation restaurera la quantité disponible des « objets ordinaires » jusqu'à la limite maximale, mais les « objets spéciaux » ne seront plus réinitialisés."
  },
  Lottery_96822_DrawBtnText = {
    Text = "Acquisition de matériel de peinture"
  },
  Lottery_96822_DrawTitle = {
    Text = "L'atelier de Pickman"
  },
  Lottery_96822_Name = {
    Text = "Atelier de la réalité"
  },
  Lottery_96822_RuleContent = {
    Text = "<Title:Introduction>\n1. Chaque échange consommera 750 « Teinture de vérité » / « Teinture de rêve » / « Teinture de folie », et vous obtiendrez aléatoirement cinq récompenses d'objets dans l'atelier. \n2. Les récompenses d'objets de chaque atelier sont divisées en deux types : « objets spéciaux » et « objets ordinaires ». Lors de la réinitialisation, il est possible de remettre à zéro le nombre restant d'objets spécifiques à la limite, les règles spécifiques sont les suivantes : \n(1) Pour les 2 premières réinitialisations : lorsque le nombre d'« objets spéciaux » est épuisé, le gardien peut choisir de réinitialiser. Après réinitialisation, le nombre restant d'« objets spéciaux » et d'« objets ordinaires » sera remis à la limite ; il peut aussi choisir de continuer l'échange. Lorsque le nombre d'« objets ordinaires » est également épuisé, une réinitialisation est nécessaire pour continuer l'échange. \n(2) À partir de la 3e réinitialisation : la réinitialisation ne peut être effectuée que lorsque le nombre d'« objets ordinaires » est épuisé. La réinitialisation remettra à zéro le nombre restant d'« objets ordinaires » à la limite, et les « objets spéciaux » ne seront plus réinitialisés."
  },
  Lottery_96823_Name = {
    Text = "Atelier de rêve fantomal"
  },
  Lottery_96824_Name = {
    Text = "Atelier de Folie"
  },
  Lottery_97424_Name = {
    Text = "Naissance divine dans un rêve profond"
  },
  Lottery_97425_Name = {
    Text = "Cauchemar sans espoir"
  },
  Lottery_97426_DrawBtnText = {
    Text = "Offrande d'encens"
  },
  Lottery_97426_DrawTitle = {
    Text = "Chambre de la Mère divine"
  },
  Lottery_97426_Name = {
    Text = "Douceur des Rêves Étranges"
  },
  Lottery_97426_RuleContent = {
    Text = "<Title:Présentation>\n1. Chaque échange consomme 750 « Textes temporaires » / « Textes temporaires » / « Textes temporaires », et permet d'obtenir aléatoirement cinq objets parmi ceux du trésor. \n2. Les récompenses des trésors se divisent en deux catégories : les « objets spéciaux » et les « objets ordinaires ». La réinitialisation permet de rétablir la quantité restante des récompenses d'objets spécifiques à leur limite maximale. Les règles détaillées sont les suivantes : \n(1) Lors des 2 premières réinitialisations : lorsque les « objets spéciaux » n'ont plus de quantité disponible, le gardien peut choisir de réinitialiser. Après réinitialisation, la quantité restante des « objets spéciaux » et des « objets ordinaires » sera réinitialisée à la limite maximale. Il est également possible de choisir de continuer l'échange, mais lorsque les « objets ordinaires » n'ont plus de quantité disponible, une réinitialisation sera nécessaire pour continuer les échanges. \n(2) À partir de la 3e réinitialisation : la réinitialisation ne pourra être effectuée que lorsque les « objets ordinaires » n'auront plus de quantité disponible. La réinitialisation rétablira la quantité restante des « objets ordinaires » à la limite maximale, tandis que les « objets spéciaux » ne seront plus réinitialisés."
  }
})
return Text_Lottery
