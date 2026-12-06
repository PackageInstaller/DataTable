using System;
using System.IO;
using System.Text.RegularExpressions;
using CriWare;
using LogEngine;
using UnityEngine;

public static class FFHMEDHDOCG
{
	public const string EPFCCCJGJFB = "Assets/Config/Darkov";

	public const string AOIOFNLOMHE = "Assets/ConfigPrefab/DarKov";

	public const string NKLDDLAAIMJ = "Assets/Config/Darkov/BehaviourTree";

	public const string FANIGLAKPLP = "Assets/Config/Darkov/Camera";

	public const string CAMHGJPEPDJ = "Assets/Config/Darkov/Level";

	public const string CIKAEHOFJMD = "Assets/Config/Darkov/Audio";

	public const string HHODMDODJIO = "Assets/Config/Darkov/IndoorRegions";

	public const string COIJPGDMDGH = "Assets/Config/Darkov/PlayerLighting";

	public const string JNLNCMCIFHA = "Assets/Config/Darkov/SkillTimeline";

	public const string IIGIEADJHED = "Assets/Config/Darkov/Cutscene/Runtime";

	public const string DPNECACGGFN = "Assets/Config/Darkov/Cutscene/Authoring";

	public const string MKHNHLAFFKL = "Assets/Config/Darkov/Cutscene/Anchors";

	public const string FDLFFNHCOLN = "Assets/Config/Darkov/LevelFlow";

	public const string KNEMEFNBCPK = "Assets/Config/Darkov/StateMachine";

	public const string DHIIHEFLOKC = "Assets/ConfigPrefab/DarKov/AiSys";

	public const string DFDLPDJJPPD = "Assets/ConfigPrefab/DarKov/HitConfig";

	public const string HGLHFDCOGBC = "Assets/ConfigPrefab/DarKov/InteractObject";

	public const string PMOJMANPAFN = "Assets/ConfigPrefab/DarKov/SceneColliderData";

	public const string DMLGLDLNCKN = "Assets/ConfigPrefab/DarKov/VolumeTriggerData";

	public const string KGPEOLNFCAE = "Assets/ConfigPrefab/Character/DarKov";

	public const string BHFBHAFNHMO = "Assets/ConfigPrefab/DarKov/LevelNode/";

	public const string GFNCOBJBLEA = "Assets/ConfigPrefab/DarKov/SceneTexture";

	private const string LIBBDFODKKK = "Log/";

	private const string GMOHIFBCHGP = "Data/";

	private const string BOFLBHHEPHM = "LocalCache/";

	private const string LBMHPCIEKFE = "?v=";

	public const string IFIMLLDJMMH = "RandName.xml";

	public static string MKPLGHLIBOA;

	public static string EGOJKKECPAL;

	public const string CMNDKAPMOLL = "Assets/";

	private const string DPILAJOMALE = "Table/";

	public const string EKLKJIJEIDG = "BinFile/";

	public const string MCGILLDJHIP = "Assets/ProCore/ProBuilder/Material";

	public const string DPDEELJAOJJ = "Assets/ProCore/ProBuilder/Resources";

	public const string KNAFGIBLLLL = "Assets/ProCore/ProBuilder/Shader";

	public const string NBDCKMIOOAN = "Assets/_UI/Picture/ChapterStory";

	public const string FGLBEMHLGDI = "Assets/UI/BattleHud";

	public const string OOOILDLKBPM = "Assets/_UI/Icon";

	public const string FIHEMKCNKFO = "Assets/_UI/UIRes/Atlas/Icon/Item";

	public const string BNFPIOLOPFH = "Assets/_UI/UIRes/Atlas/Icon/ItemIcon";

	public const string CHGEIMDGPPH = "Assets/_UI/UIRes/Atlas/Icon/Lobby";

	public const string JOCPOAPPAAC = "Assets/_UI/UIRes/Atlas/Letter";

	public const string EFLJFMDKKNN = "Assets/_UI/UIRes/Atlas/Icon/Skill";

	public const string AKOKLFAPFBL = "Assets/_UI/UIRes/Atlas/CommandCenter";

	public const string CDGCNNMJHIK = "Assets/_UI";

	public const string NFDFFIOOKHO = "Assets/_UI/Combat";

	public const string PALAJIBJKKP = "Assets/_UI/UIRes/Atlas";

	public const string MLMFIIABPCG = "Assets/_UI/UIRes/Sprites";

	public const string NPMHNJMCEAF = "Assets/_UI/UIRes/Atlas/Store";

	public const string DOLNNPNCNOO = "Assets/_UI/UIRes/Atlas/Guild";

	public const string ELJKLKGBIMC = "Assets/_UI/UIRes/Atlas/Guild/Main";

	public const string AJIPKIEAMCL = "Assets/_UI/UIRes/Atlas/Guild/Boss";

	public const string GDAJEHDMLJN = "Assets/_UI/UIRes/Atlas/Support";

	public const string LHPPHIGACBE = "Assets/_UI/UIRes/Atlas/Quest";

	public const string LNNHLALGKMB = "Assets/_UI/UIRes/Atlas/DarkzoneExplore";

	public const string GCEOGNAJLPL = "Assets/_UI/UIRes/Atlas/Activity";

	public const string OFIBBJFDCMB = "Assets/_UI/UIRes/Sprites/Guild";

	public const string HKHIJFBMACG = "Assets/_UI/UIRes/Sprites/Dorm";

	public const string GGCPMPGFHMN = "Assets/_UI/UIRes/Atlas/CampLogo";

	public const string LIDFELOOPJM = "Assets/_UI";

	public const string BACCHMPLCJO = "Assets/UI/UIRes/UIAtlas";

	public const string CJMLNAHBLEB = "Assets/_UI/CharacterRes";

	public const string PBCKBIHFHHM = "Assets/_UI/Icon/Weapon";

	public const string PLHAIOJOCNO = "Assets/_UI/Combat/TutorialGuide";

	public const string MOOALOHBLJI = "Assets/_UI/UIRes/Atlas/Icon/Avatar";

	public const string JKGOPDFOFGB = "Assets/_UI/UIRes/Atlas/Icon/Item";

	public const string HFPDJBGMGOH = "Assets/_UI/UIRes/Atlas/Icon/Darkzone";

	public const string MLNLMEHFPGB = "Assets/_UI/UIRes/Atlas/Icon/Buff";

	public const string BIHMPINCFOL = "Assets/_UI/UIRes/Atlas/Icon/BtnDarkzone";

	public const string OGNFKHKGIHP = "Assets/_UI/UIRes/Atlas/Icon/AchievementIcon";

	public const string HJPOBLJJGGA = "Assets/_UI/UIRes/Atlas/Icon/AchievementChallenge";

	public const string MDEKHCMFGNN = "Assets/_UI/UIRes/Atlas/Icon/Activity";

	public const string BDFDAPHCADB = "Assets/_UI/BattleSettlement";

	public const string IMAKHILHOKB = "Assets/_UI/Combat/Effect";

	public const string HNLCCCKNNEN = "Assets/_UI/CombatPreparation/Res";

	public const string FACONNNJDLB = "Assets/_UI/UIRes/Atlas/Icon";

	public const string PHCBDPEICGK = "Assets/_UI/UIRes/Atlas/Icon/GunTypeIcon";

	public const string AAALCAPOIAH = "Assets/_UI/UICommonFramework";

	public const string MPCAJKDBPPA = "Assets/_UI/SimCombat";

	public const string KJINMLMMEJL = "Assets/_UI/UIRes/Atlas/Icon/ItemQualityBg";

	public const string GBENLDAMKMA = "Assets/_UI/UIRes/Atlas/LoungeClothesPic";

	public const string OMFLANJIBDM = "Assets/_UI/Character";

	public const string FEPECFHOCJC = "Assets/_UI/Darkzone";

	public const string KIEJCLNHCCF = "Assets/_UI/UIRes/Atlas/PushPackage";

	public const string GFPEJBEDAIA = "Assets/_UI/UIRes/Atlas/PVPPic";

	public const string FFEOPHGPCGO = "Assets/_UI/UIRes/Atlas/InteeIcon";

	public const string JNLNOIJDDMG = "Assets/_UI/UIRes/Atlas/Icon/ChrTalentIcon";

	public const string MOLGDDIHMAO = "Assets/_UI/UIRes/Atlas/SimCombatMythicPic";

	public const string DGENFGCDADN = "Assets/_UI/UIRes/Atlas/Icon/MythicBuff";

	public const string PMEGHJIHDKN = "Assets/_UI/UIRes/Atlas/Rogue";

	public const string HHFMFFLBLHJ = "Assets/_UI/UIRes/Atlas/Rogue2";

	public const string HDPNAEBLFFM = "Assets/_UI/UIRes/Atlas/Icon/SimCombatGold";

	public const string JMOGDIDIKCO = "Assets/_UI/UIRes/Atlas/CommandCenterBgPic";

	public const string OEFMINODKEE = "Assets/_UI/Animation";

	public const string ODGGIPDHJDN = "Assets/_UI/Guide";

	public const string NINEPDOCIHI = "Assets/_UI/UICommonFramework";

	public const string BOKMAELOEKN = "Assets/_UI/UIEffect/BarrackCamera";

	public const string ILDJOKOJENC = "Assets/_UI/Character";

	public const string LMDAAFAIIFC = "Assets/_UI/UIRes/Atlas/WeaponBreakNum";

	public const string OACADECFPLD = "Assets/_UI/UIRes/Atlas/ChrSkinPic";

	public const string MIDDAIHIHFN = "Assets/_UI/UIRes/Atlas/Activity/AmoWish";

	public const string HPMJCKDCGJA = "Assets/_UI/UIRes/Atlas/WeaponBg";

	public const string IALNAIBKOHB = "Assets/_UI/BattlePass/Effect";

	public const string LKGFLOEJNCF = "Assets/_UI/UIRes/Atlas/Icon/WeaponPart";

	public const string KIJKKAPEJMF = "Assets/_UI/UIRes/Atlas/ActivityTour";

	public const string CHNJOCIDGPE = "Assets/_UI/UIRes/Atlas/ActivityTourMap/ActivityTour";

	public const string NECINPILNAL = "Assets/_UI/UIRes/Atlas/Activity/Guiding";

	public const string FGAJAAIFKIH = "Assets/_UI/UIRes/Atlas/ActivityCafe";

	public const string PHEGIEPIGKD = "Assets/_UI/UIRes/Atlas/Activity/ChrTry";

	public const string BOBALLOKGLB = "Assets/_UI/UIRes/Sprites/ActivityMiniGame/Shoot";

	public const string FKPAHCGPANL = "Assets/_UI/UIRes/Atlas/ActivityMiniGame/Shoot";

	public const string LDLLBNLPEEI = "Assets/_UI/UIRes/Atlas/WeaponSkinPic";

	public const string LEPFFEJPGJI = "Assets/_UI/UIRes/Atlas/ActivityTheme_A/Anniversary/MultiDefense";

	public const string FHIIHJNHGDH = "Assets/_UI/UIRes/Atlas/ActivityTheme_A/Anniversary/Jigsaw";

	public const string KJHNAPPNFJI = "Assets/_UI/UIRes/Atlas/SimCombatTeaching";

	public const string NKMGEBNMCAO = "Assets/_UI/UIRes/Atlas/DarkzoneAchievement";

	public const string CECNCPIDEJD = "Assets/_UI/UIRes/Atlas/Dorm";

	public const string LANNMLMPEOE = "Assets/_UI/UIRes/Atlas/Combat";

	public const string DFLOEBBPCLF = "Assets/_UI/UIRes/Atlas/Store";

	public const string NMPIJEDECCD = "Assets/_UI/UIRes/Atlas/MusicType";

	public const string IPKDODNECJL = "Assets/_UI/UIRes/Atlas/ActivityMiniGame/CandyCatch";

	public const string JJOPDPKGMCF = "Assets/_UI/UIRes/Atlas/ActivityMiniGame/ItemTargetIcon";

	public const string LMJGCNHNOOP = "Assets/_UI/Handmade";

	public const string NMBMIBJDNGD = "Assets/_UI/UIRes/Atlas/TargetPractice";

	public const string OIMBCDEFHPM = "Assets/_UI/UIRes/Atlas/LobbyMiniGame";

	public const string DLKEPOLBKNC = "Assets/_UI/UIRes/Atlas/Lobby";

	public const string MICAGJMMKLA = "Assets/_UI/UIRes/Atlas/Lobby/Asmr";

	public const string LPPBBNGCODE = "Assets/_UI/UIRes/Atlas/Lobby";

	public const string FNLPLDAHCBO = "Assets/_UI/UIRes/Atlas/Lobby";

	public const string KABAJMGNAFG = "Assets/_UI/Lobby";

	public const string FOJJKGOONBE = "Assets/_UI/UIRes/Atlas/Chat";

	public const string HJJLOADGAIJ = "Assets/_UI/UIRes/Atlas/WorldBoss";

	public const string PEOEFAMPKGP = "Assets/_UI/WorldBoss";

	public const string HAOMGPENEFH = "Assets/_UI/UIRes/Sprites/KittyCafe/Operation";

	public const string IKKBEGEIPFP = "Assets/_UI/UIRes/Atlas/Chess";

	public const string IFFDCMEEAMH = "Assets/_UI/UIRes/Atlas/Icon/SlgEvent";

	public const string IMLPOCPGNJF = "Assets/_UI/UIRes/Atlas/EndlessTower";

	public const string NEAIPNKONCM = "Assets/_UI/UIRes/Atlas/Unite";

	public const string MDBCOLBFLJH = "Assets/_UI/UIRes/Atlas/Icon/Item/Item_404.png";

	public const string HNAMNANFLJI = "Assets/_UI/UIRes/Sprites/Lobby/Visual";

	public const string FCOCJDJPBEL = "Assets/_UI/UIRes/Atlas/Lobby/Photo";

	public const string PMFPNCIEMBO = "Assets/_UI/UIRes/Sprites/Lobby/Party";

	public const string NNFIDBDFDBG = "Assets/_UI/UIRes/Sprites/Barrack/Renovation";

	public const string PAIEDNKBLHH = "Assets/_UI/UIRes/Atlas/Lobby/Skin";

	public const string DDABMEFCCOK = "Assets/_UI/UIRes/Atlas/Lobby/Cleanliness";

	public const string BKONANDMEGF = "Assets/_UI/UIRes/Atlas/Lobby/Gym";

	public const string HHMJDLEFKMO = "Assets/Config/LuaHotFix";

	public const string KJHENKPEOCN = "Assets/Config/SceneCfg";

	public const string CKIGFGKPDNL = "Assets/Config/AnimCfg";

	public const string FBFJHNNLPFK = "Assets/Config/TextData";

	public const string BIFEDJBLJLJ = "Assets/Config/AVGCfg";

	public const string BDCDOILJCLL = "Assets/Config/MoveData";

	public const string JKHPHBEBONM = "Assets/Config/TextData";

	public const string FDDCODJMCBN = "Assets/Config/DormData";

	public const string NACBPPPKDGA = "Assets/Config/darkzone_config/map_config";

	public const string EJDDDNICJPH = "Assets/Config/darkzone_config/DzEditorMapPkg/map_config";

	public const string EMHJPMOIBCG = "Assets/Config/darkzone_config";

	public const string GMGIODLGKOP = "Assets/Config/darkzone_config";

	public const string KIBCGHHINJP = "Assets/Config/Lobby";

	public const string LJOINGJMJBN = "Assets/Config/OssCfg";

	public const string BNHPMKDKCOO = "Assets/Config/ConfigPlayer";

	public const string PNNLGOFNFKP = "Assets/Config/ConfigEnemy";

	public const string BDIIEMIKGNI = "Assets/Cutscene/3D/Common/Timeline/SupportTeamTimeline";

	public const string NKPHBINMBCP = "Assets/Cutscene/3D/Common/Timeline/BossPerform";

	public const string IFNIADBKPNJ = "Assets/Cutscene/3D/Common/Timeline";

	public const string HGDJCBOLNNG = "Assets/Cutscene/3D/Common/Timeline/DroneAsset/DronePrefab";

	public const string GDICDGFGHPE = "Assets/Cutscene/3D/Common/Timeline/GunGetShow";

	public const string FPIOKLPMBPA = "Assets/Cutscene/Timeline/AVGTimeline";

	public const string CEGOBDCNCBC = "Assets/Cutscene/3D/Timeline/Dorm";

	public const string CMMLPPIHBEI = "Assets/Cutscene/Timeline/TimelinePrefabs";

	public const string KGKIANBJIIM = "Assets/Cutscene/Film/MainStory/Temp/Video/Prefab";

	public const string JBHFLCKEIDO = "Assets/Cutscene/Film/MainStory/Temp/Video/Clips";

	public const string EJBNABGLJIC = "Assets/Cutscene/DarkSpace/Timeline";

	public const string EOHDGKCKJHP = "Assets/Cutscene/Monopoly/Timeline";

	public const string PMECKHNNFMM = "Assets/Cutscene/SandBox/Timeline";

	public const string MJLECBMJLFJ = "Assets/ConfigPrefab/Darkzone/LevelGrassData";

	public const string LAEALOINBBF = "Assets/Cutscene";

	public const string IFFALGPDKKL = "Assets/ConfigPrefab/SpinePrefab";

	public const string GPOBDPCGCDP = "Assets/ConfigPrefab/SpinePrefab/Enemy";

	public const string LPOBFCMKMOM = "Assets/ConfigPrefab/SpinePrefab/Character";

	public const string POOHKBJPOHM = "Assets/ConfigPrefab/SpinePrefab/Npc";

	public const string NCFAPPLCMAE = "Assets/_UI/Sandbox/SandboxChrArrowItem";

	public const string FHCEJLMKCBC = "Assets/ArtsResource/Effect/Effect_sum/Aimo_Lobby/Lobby_touch";

	public const string AEPDJGNPPMO = "Assets/ArtsResource/Effect/Effect_sum/Aimo_Lobby/Lobby_touch";

	public const string EJBMCMGDFLL = "Assets/ArtsResource/Effect/Effect_sum/Aimo_Lobby/Lobby_scene";

	public const string CJNBFPCDFGA = "Assets/ArtsResource/Effect/Effect_sum/Aimo_Lobby/Lobby_interaction";

	public const string IGPPFLKHMOG = "Assets/ArtsResource/Effect/Effect_sum/Aimo_Lobby/Lobby_planting";

	public const string BNGGGJNIOFL = "Assets/ConfigPrefab/Nonbattle_Timeline/SupportTeam_Timeline";

	public const string IPAOEMENKAG = "Assets/ArtsResource/Scene/Aimo_MiniInteract/Prefab";

	public const string AHCGOEKKDHK = "Assets/ArtsResource/Effect/Effect_sum/Aimo_Lobby/Lobby_GymGame";

	public const string HPKPJGLDOHB = "Cutscene/Video/PC";

	public const string OODJJDGJBJA = "ArtsResource/Audio/CriWare";

	public const string KBPFJCEINED = "Assets/Cutscene/Video/PC";

	public const string CGIOIGBOCHI = "Assets/Cutscene/Video/PC/Battle";

	public const string CJJLJNHGAKJ = "Assets/Cutscene/3D/Common/Timeline/ReinforceSpawn";

	public const string DFECDAMFCOB = "Assets/ArtsResource/Scene/Timeline";

	public const string AFEALKMIMPF = "Assets/ArtsResource/Effect/Effect_sum/Es/SFX";

	public const string AOBAJDLHNJC = "Assets/ArtsResource/Effect/Effect_sum/Es";

	public const string KAMJJIOJLJC = "Assets/ConfigPrefab";

	public const string GLCJLNCNHDI = "Assets/ConfigPrefab/EffectConfig";

	public const string JACLBCONHLO = "Assets/ConfigPrefab/Character/Player";

	public const string JDONKJCDKBP = "Assets/ConfigPrefab/Character/Enemy";

	public const string BBEECECAOBO = "Assets/ConfigPrefab/Character/Summon";

	public const string HCFICGKGOCK = "Assets/ConfigPrefab/Character/Mirage";

	public const string HNAEICHPHEC = "Assets/ConfigPrefab/Character/NPC";

	public const string ANPNEEHJOJG = "Assets/ConfigPrefab/Character/Object";

	public const string ICPJIMAOMEP = "Assets/ConfigPrefab/Character";

	public const string PPLGAGFOOKM = "Assets/ConfigPrefab/Tokens";

	public const string EAOFFCEGOGO = "Assets/ConfigPrefab/VictoryPerfomance";

	public const string DMJEILDCMLI = "Assets/ConfigPrefab/VictoryPerfomance/Environment";

	public const string BCNLKOBKPAE = "Assets/ConfigPrefab/BarrackModel/Character";

	public const string DOIPMFLEHDD = "Assets/ConfigPrefab/Summon_Cover";

	public const string MDEGECENOLM = "Assets/ConfigPrefab/Weapon";

	public const string MLPCPCJDKKD = "Assets/ConfigPrefab/BarrackModel/Weapon";

	public const string AODLGELOFCN = "Assets/ConfigPrefab/BarrackModel/Character";

	public const string NJIKFFMNEDD = "Assets/ConfigPrefab/OtherPrefab";

	public const string ONLHBMMDGEM = "Assets/ConfigPrefab/AVG/Character";

	public const string GNJBFDCIICG = "Assets/ConfigPrefab/AVG/Background";

	public const string KGHBEMMOLAH = "Assets/ConfigPrefab/Dorm";

	public const string IGNMGKKICEF = "Assets/ShaderLab";

	public const string CHHFBMAGEDO = "Assets/ProFlares";

	public const string ANCKNBANGPI = "Assets/ConfigPrefab/Weapon/Attachments";

	public const string HDHDDPDHMKB = "Assets/ConfigPrefab/Darkzone";

	public const string NIOEAIDDGHJ = "Assets/ConfigPrefab/CommandCenter/Character";

	public const string DEHHBLLIKGA = "Assets/ConfigPrefab/CommandCenter/NPC/Dinergate";

	public const string CILEGDPKFBC = "Assets/ConfigPrefab/LobbyModel";

	public const string OLIIDAENOJL = "Assets/ConfigPrefab/Darkzone/BT";

	public const string LPGODBAKDMB = "Assets/ConfigPrefab/Darkzone/Lod";

	public const string IJAFLEICLGO = "Assets/ConfigPrefab/Darkzone/Lod/Config";

	public const string JAKCIDNGMDJ = "Assets/ConfigPrefab/Darkzone/Lod/LodAssetsConfig.asset";

	public const string LFNENPOMCJK = "Assets/ConfigPrefab/Theme";

	public const string ABGPLAHGOMA = "Assets/ConfigPrefab/VolumetricLight";

	public const string LHBCELNGCAL = "Assets/ConfigPrefab/Debug";

	public const string AFOEJGPLJOD = "Assets/ArtsResource/CommonRes";

	public const string KGECKBJGCBL = "Assets/ArtsResource/DormRes";

	public const string OGGLDLCFHIG = "Assets/ArtsResource/DormRes/I_dorm_bedroom/animation/clips";

	public const string MGJHJFDLMDC = "Assets/ArtsResource/Effect";

	public const string JBFIAGCFKHC = "Assets/ArtsResource/Fonts";

	public const string CJDEFIEOJJL = "Assets/ArtsResource/CommonRes/Materials";

	public const string OGLHOLDDMGG = "Assets/ArtsResource/MNgame/MNgame_tpsshoot/Materials";

	public const string GBEAJDDDLOH = "Assets/ArtsResource/CommonRes/Materials/Mirage/LeneSSR_Weapon";

	public const string BKLOHINIBPO = "Assets/ArtsResource/Effect/UI";

	public const string EKOJBIICLAL = "Assets/ArtsResource/Effect/Effect_sum";

	public const string JEJMPBKABGB = "Assets/ArtsResource/Effect/Effect_sub";

	public const string FNHEDMABIKH = "Assets/ArtsResource/Effect/Effect_sub/Textures";

	public const string DMBGCEGKFMI = "Assets/ArtsResource/Effect/Effect_sub/Materials";

	public const string CENJJBAPOME = "Assets/ArtsResource/Effect/BattleEffectRes";

	public const string BGGMGDIGACD = "Assets/ArtsResource/Effect/ScreenSwitch";

	public const string BAMJBDNFJJC = "Assets/ArtsResource/Effect/MaxEffectPrefab";

	public const string PGDKAOIGJEH = "Assets/ArtsResource/Scene";

	public const string NBCBOJABAPF = "Assets/ArtsResource/Effect/AVG";

	public const string EEBHKHELFAH = "Assets/ArtsResource/Scene/SLG_01";

	public const string LDGELCOFPEM = "Assets/ArtsResource/Scene/SLG";

	public const string OJNOKJMLCPI = "Assets/ArtsResource/Scene/Main";

	public const string MJCKAHLEIGO = "Assets/ArtsResource/Scene/Items";

	public const string IKPLMFEGFEF = "Assets/ArtsResource/Scene/Gacha";

	public const string DJDCGCNMLNP = "Assets/ArtsResource/Scene/Gacha/Materials";

	public const string GLAMMIJHMLC = "Assets/ArtsResource/CommonRes/GrassCtrl";

	public const string AMFMLPDKPKI = "Assets/ArtsResource/Player";

	public const string BEJCPACEFNA = "Assets/ArtsResource/PlayerDorm";

	public const string DJKEGOGBFKL = "Assets/ArtsResource/Dorm/Prop";

	public const string LNIDLCDIKLN = "Assets/ArtsResource/Weapon";

	public const string IAPCBBDPOMF = "Assets/ArtsResource/PlayerNonBattle";

	public const string NLNBKADNEND = "Assets/ArtsResource/Enemy";

	public const string JAPDCEMAHGE = "Assets/ArtsResource/NPC";

	public const string DDPBMBMJEMG = "Assets/ArtsResource/Scene/SLG";

	public const string FPCDBNIMFME = "Assets/ArtsResource/Audio/CriWare";

	public const string KHPNEPKIAIO = "Assets/ArtsResource/Audio/CriWare_Editor~";

	public const string ABIEOGDGLOC = "Assets/ArtsResource/2DRes/CG";

	public const string MOHCEOBELPN = "Assets/ArtsResource/2DRes/TutorialRes";

	public const string KMDIBBMBKGL = "Assets/ArtsResource/Effect/Effect_sub/Textures/Mask";

	public const string OGACKKBMICN = "Assets/ArtsResource/VolumeProfile";

	public const string MKCAAPCIHGG = "Assets/ArtsResource/DarkSpace";

	public const string NNIDFNGLALM = "Assets/ArtsResource/SkillTimeline";

	public const string OBKMDPFHMJH = "Assets/ConfigPrefab/SkillTimeline";

	public const string OEOLADHHCAA = "Assets/ConfigPrefab/Nonbattle_Timeline";

	public const string HIMCPMGKPNP = "Assets/ArtsResource/CommonRes/GFLight";

	public const string GOIGEELCEFO = "Assets/ArtsResource/Effect/Effect_sum/Other";

	public const string EAGANHFAFFD = "Assets/ArtsResource/Effect/Effect_sum/Scene";

	public const string GKHBMGHBJMA = "Assets/ArtsResource/2DRes/CommandCenter";

	public const string ENGBGKEHJJF = "Assets/ArtsResource/2DRes/Barrack";

	public const string DDPAOOOKDIC = "Assets/ArtsResource/Scene/SLG_D/DarkzoneInteract";

	public const string KAKPCLIHHPP = "Assets/ArtsResource/Effect/Effect_sum/Buff";

	public const string BPIMEODINAC = "Assets/ArtsResource/2DRes";

	public const string EFAPLKFLNFA = "Assets/ArtsResource/Scene/InteractItem";

	public const string NHBBAPHCJLG = "Assets/ArtsResource/Scene/ThemeActivity/ActivitySimCafe";

	public const string CPGFFFCBBIM = "Assets/ConfigPrefab/Handmade";

	public const string OKEDGMMAMJO = "Assets/ArtsResource/Effect/Effect_sum/Handmade";

	public const string POMPAPCKIFN = "Assets/ArtsResource/Scene/InteractItem/Aimo_room";

	public const string GDJFAJCNHDB = "Assets/ArtsResource/Scene/Aimo_room";

	public const string KOODIIBIBEF = "Assets/ArtsResource/Effect/Effect_sum/Skill";

	public const string OFDNLFEBHMM = "Assets/ArtsResource/Commander";

	public const string HEEEIEKPFDG = "Assets/ArtsResource/LobbyMNgame";

	public const string PLGBCBBJFAG = "Assets/ArtsResource/Lobby_NPC";

	public const string GPOINNEKHPL = "Assets/Level/Main";

	public const string JHDOEPMCGJM = "Assets/Level/Lobby";

	public const string CAPFBANMJEG = "Assets/Level/Darkzone";

	public const string LMODDPJOCHG = "Assets/Level/LevelItem";

	public const string EGFOLKHNGNA = "Assets/Level";

	public const string NHDBPDFFLJO = "Assets/Level/Sim";

	public const string BGNICHBFDAJ = "Assets/Level/DarkNodes/";

	public const string ALILABAOFHG = "Assets/Level/Timeline";

	public const string MCPEJGPAIKM = "Assets/Level/Monopoly";

	public const string HEOHDBCCKBF = "Assets/Level/SandBox";

	public const string NLBLINOEEID = "Assets/Level/Weekly";

	public const string DBJIECLDCGF = "Assets/Level/PVP";

	public const string MKNGPHIODLK = "Assets/Level/RichMan";

	public const string CHJOBMPGHLC = "Assets/Level/CandyCatch";

	public const string ODBABBKOACA = "Assets/Scene";

	public const string ODOLCOFNLCI = "Assets/ArtsResource/Scene/Darkzone";

	public const string AONHJOOAMOB = "Assets/ArtsResource/Scene/Weekly";

	public const string CPNEOLNEEEG = "Assets/lounge/Scene";

	public const string NMLCADOBGNI = "Assets/ArtsResource/Scene/PVP";

	public const string FFNNACLMAEJ = "Assets/Settings";

	public const string IABCDLILPLO = "LocalCache/Data/AssetBundles_Android/";

	public const string DKJEPKLPIMI = "Assets/Shader/Character/";

	public const string EMBBFMDDABL = "Assets/CpuGrade/";

	public const string CDAEFKIINDK = "Assets/Adv";

	public const string LEMCDBFDFDA = "Assets/Editor/EditorPrefab";

	public const string BJCJNBIEKAJ = "Assets/Resources";

	public const string EGCEFKFNKOO = "Assets/lounge";

	public const string KONODLOHFEM = "Assets/lounge/Player";

	public const string DKLLEIICLGK = "Assets/ArtsResource/PlayerLounge";

	public const string KCIIFBJABJD = "Assets/ArtsResource/Scene/Lounge";

	public const string PIGALDNIEEB = "Assets/Config/darkzone_config/Collider/";

	public const string KOBMJGCGOMF = "Assets/DarkNodes/";

	public const string IPFJDCDPHJE = "Assets/BT/";

	public const string OKENPNJKFKD = "Assets/ConfigPrefab/Character/Chess";

	public const string FEAPCKKOKNG = "Assets/ArtsResource/Effect/Effect_sum/Chess";

	public const string DNDOMIFPLFB = "Assets/ConfigPrefab/MiniShoot/BT";

	public const string GPLJFKMEAFK = "Assets/ConfigPrefab/MiniShoot/Prefabs/Monster";

	public const string MPKEFBPCMOH = "Assets/ConfigPrefab/MiniShoot/Player";

	public const string MDAJNNBFAEM = "Assets/ConfigPrefab/MiniShoot/Prefabs";

	public const string GGNEFEFGCNM = "Assets/ConfigPrefab/MiniShoot";

	public const string FFFJHLDEFGI = "Assets/ArtsResource/Effect/Effect_activity/Monopoly";

	public const string BBBFFMFJCNA = "Assets/ConfigPrefab/MiniShoot/Player";

	public const string PLBCOENFCFE = "Assets/ConfigPrefab/MiniShoot/Prefabs/Bullet";

	public const string OIKIMONDDKN = "Assets/ConfigPrefab/MiniShoot/Prefabs/Normal";

	public const string NEGGFFHFPBM = "Assets/ArtsResource/Effect/Effect_activity/Shootspace";

	public const string LELLIJDOLNP = "Assets/_UI/KittyCafe/Effect";

	public const string ICPHOBGFNEF = "Assets/ArtsResource/Effect/Effect_activity/KittyCafe";

	public const string LFDPPOAPDOP = "Assets/ArtsResource/MNgame";

	public const string PJJIBOOGBPB = "Assets/ConfigPrefab/Config/DepthScan.prefab";

	public const string LJHHCKILKMD = "Assets/ConfigPrefab/Config/SwitchStageVolumeController.prefab";

	public const string LHENPLOJPMH = "Assets/Utage/BuildResources/";

	public const string JBBCGFIOGJJ = "Assets/AVG3D";

	public const string ONEOJECLDHN = "Assets/ArtsResource/Effect/Effect_sum/Aimo_Lobby/Lobby_MoodBubble";

	public const string EGMJCHKGHBL = "Assets/ConfigPrefab/NPCLobby";

	public const string EGDPNLECMAL = "Assets/ArtsResource/Effect/Effect_sum/Shake";

	public const string HDMIIOLPGIA = "Assets/ConfigPrefab/HIDInput/";

	public const string FMNPDAAIMFA = "Assets/ConfigPrefab/HIDInput/HIDInputSystemConfig.asset";

	public const string DCFBDBCLEPH = "Assets/ConfigPrefab/HIDInput/PSHintConfig.asset";

	public const string FEHKACAMFML = "Assets/ConfigPrefab/HIDInput/VirtualMouse.prefab";

	public const string OOJNIBMNGNO = "Assets/_UI/UIRes/Atlas/ES";

	public const string KPIECCLJOPO = "Assets/_UI/UIRes/Atlas/ES/Main";

	public const string ELDGGIHMCJG = "Assets/_UI/UIRes/Sprites/ES/Main";

	public const string CEGCMBPICPJ = "Assets/_UI/UIRes/Atlas/ES/Skillicon";

	public const string HBHFNPNALIF = "Assets/_UI/UIRes/Atlas/ES/PlayerDetails/MapIcon";

	public const string JDIJHBJEPFK = "Assets/_UI/UIRes/Atlas/Icon/ES";

	public const string AEOEDMDMGOO = "Assets/Cutscene/3D/ESScene";

	public const string NOPCNLNHGBF = "Assets/ArtsResource/Scene/ES_DynamicInteractObject/Guide/Textures";

	public const string IMBFGBGNIAE = "Assets/_UI/ES/KillEffect";

	public const string BAKGGNEFJKB = "Assets/_UI/UIRes/Atlas/ES/PlayerDetails/Map";

	private static string JCLPKMOGPAL;

	public static string AFCJHBHEIOE()
	{
		_ = Application.dataPath;
		return Application.dataPath + "/LocalCache/Data/";
	}

	public static string MDODBGLCCBI(uint PAPNJOHELJJ)
	{
		return string.Format("{0}/{1}.json", "Assets/Config/Darkov/PlayerLighting", PAPNJOHELJJ);
	}

	[Obsolete("已弃用，改用GetAndCheckCriAudioFullPath")]
	public static string LEEBMAHOGGM(string OICLNGFHCKK)
	{
		string text = FLHMOPDKOMF();
		string text2 = FJHAGKGPGMD() + text + "/" + OICLNGFHCKK;
		LoggerHelper.Info("[CriWare] Get audio path:" + text2);
		return text2;
	}

	public static string FBHGACJNOJG()
	{
		return JCLPKMOGPAL + "BinFile/";
	}

	public static string NNELJJGNCFL(uint NAJIIMOICOE)
	{
		return string.Format("{0}/{1}.json", "Assets/Config/Darkov/Cutscene/Anchors", NAJIIMOICOE);
	}

	public static string APFKDLODLOC()
	{
		GFVersion clientVersion = ClientConfig.ClientVersion;
		return AFCJHBHEIOE() + EGOJKKECPAL + $"{clientVersion.Major}.{clientVersion.Minor}.{clientVersion.Client}/";
	}

	public static string ECNGMFHBMIB()
	{
		string text = GameSettingConfig.GetString("C_DEV_CS_CODE_URL", ClientConfig.RootResUrl);
		if (!string.IsNullOrEmpty(text))
		{
			return text + "/";
		}
		return JNPNBDMGFKB.BIKMBCBOHLI();
	}

	public static string MDENHBBEFPE()
	{
		return AFCJHBHEIOE() + MKPLGHLIBOA;
	}

	public static string FJHAGKGPGMD()
	{
		_ = 8;
		/*Error near IL_0001: Unknown opcode: 0xF7*/;
	}

	static FFHMEDHDOCG()
	{
		MKPLGHLIBOA = "AssetBundles_WinEditor/";
		EGOJKKECPAL = "ClientRes_Windows/";
		JCLPKMOGPAL = "";
	}

	public static string MELMBNMOKGO(string OHOBGIGFMNL)
	{
		return "Assets/Config/Darkov/Camera/" + OHOBGIGFMNL + ".prefab";
	}

	public static string LEMACKALFEK()
	{
		string text = GameSettingConfig.GetString("C_DEV_LUA_CODE_URL", ClientConfig.RootResUrl);
		if (!string.IsNullOrEmpty(text))
		{
			return text + "/";
		}
		return JNPNBDMGFKB.BIKMBCBOHLI();
	}

	public static string GLPMJJNAPLI(uint NAJIIMOICOE)
	{
		return string.Format("{0}/{1}.asset", "Assets/Config/Darkov/Level", NAJIIMOICOE);
	}

	public static string HIEPJKNPDEL(uint PAPNJOHELJJ, uint CNIAKPFKFJF)
	{
		return string.Format("{0}/{1}_{2}.bytes", "Assets/ConfigPrefab/DarKov/VolumeTriggerData", PAPNJOHELJJ, CNIAKPFKFJF);
	}

	public static void EPMGCJGPBIP(string LJOKKHADJFE, byte[] DMLAAAJAFLL)
	{
		if (!string.IsNullOrEmpty(LJOKKHADJFE))
		{
			string directoryName = Path.GetDirectoryName(LJOKKHADJFE);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			File.WriteAllBytes(LJOKKHADJFE, DMLAAAJAFLL);
		}
	}

	public static string BMCOFOHFOCI()
	{
		return APFKDLODLOC() + "LuaScripts/src/";
	}

	public static string KDLHPHOGOKI()
	{
		string text = "";
		if (Application.platform == RuntimePlatform.Android)
		{
			return "jar:file://" + Application.dataPath + "!/assets/";
		}
		if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			return "file://" + Application.dataPath + "/Raw/";
		}
		if (Application.platform == RuntimePlatform.Switch)
		{
			return "";
		}
		return "file://" + Application.dataPath + "/StreamingAssets/";
	}

	public static string IFLGKCJPAHE(string LOFOELMBDBM, string FPNGHLDHEBM = null, string EOCPOCCCNLL = null)
	{
		if (EOCPOCCCNLL != null)
		{
			string[] array = LOFOELMBDBM.Split(FOLNGIKNDAM.CKOIMEADDLI);
			LOFOELMBDBM = array[0] + "/" + EOCPOCCCNLL + "/" + array[1];
		}
		if (FPNGHLDHEBM == null)
		{
			return LOFOELMBDBM + "?v=" + UnityEngine.Random.Range(0, 500) + UnityEngine.Random.Range(10, 800) + UnityEngine.Random.Range(20, 1000);
		}
		return LOFOELMBDBM + "?v=" + FPNGHLDHEBM;
	}

	public static string BFDNFOCGAEL(string LOFOELMBDBM, string FPNGHLDHEBM = null, string EOCPOCCCNLL = null)
	{
		if (EOCPOCCCNLL != null)
		{
			string[] array = LOFOELMBDBM.Split(FOLNGIKNDAM.CKOIMEADDLI);
			LOFOELMBDBM = array[0] + "/" + EOCPOCCCNLL + "/" + array[1];
		}
		return LOFOELMBDBM;
	}

	public static string NJOIGPOJPNK(string IGCJFEMAFAG)
	{
		if (string.IsNullOrEmpty(IGCJFEMAFAG))
		{
			return string.Empty;
		}
		IGCJFEMAFAG = IGCJFEMAFAG.Trim();
		if (IGCJFEMAFAG.Length == 0)
		{
			return string.Empty;
		}
		return "Assets/ArtsResource/Scene/ES/" + IGCJFEMAFAG + "/Common/" + IGCJFEMAFAG + "_RegionGrid_sbg.bytes";
	}

	public static string MDODBGLCCBI(string OAMIGAHCEPF)
	{
		if (!IHICMKFGLID.BBANAEOCGGG(OAMIGAHCEPF, out var PGJKIKKCAPJ))
		{
			throw new ArgumentException(PGJKIKKCAPJ, "sceneKey");
		}
		return "Assets/Config/Darkov/PlayerLighting/" + OAMIGAHCEPF + ".json";
	}

	[Obsolete("已弃用，改用GetAndCheckCriVideoFullPath")]
	public static string PNNFPABNDGG(string OICLNGFHCKK)
	{
		string text = OJOPHLEACEH() + "Assets/Cutscene/Video/PC/" + OICLNGFHCKK;
		LoggerHelper.Info("[CriWare Video] path:" + text);
		return text;
	}

	public static string DFMAJNGFHOI(string OAMIGAHCEPF)
	{
		if (!OLCGCEBEIBO.BBANAEOCGGG(OAMIGAHCEPF, out var PGJKIKKCAPJ))
		{
			throw new ArgumentException(PGJKIKKCAPJ, "sceneKey");
		}
		return "Assets/Config/Darkov/Audio/" + OAMIGAHCEPF + ".json";
	}

	public static string LDGIILOPPCD(string FJONPLLNEDG)
	{
		return "Assets/ConfigPrefab/DarKov/SceneTexture/" + FJONPLLNEDG + ".png";
	}

	public static string OHOMLCBIACF(string FHFFOHCIPKP, string OICLNGFHCKK, string DCBMCEFFOAN = "", bool GCKPICGHAPN = false)
	{
		string text = FLHMOPDKOMF();
		string text2 = (MFOJJCADFLK.FNGCCMMKDEK(DCBMCEFFOAN) ? OICLNGFHCKK : (DCBMCEFFOAN + "/" + OICLNGFHCKK));
		string text3 = FJHAGKGPGMD() + text + "/" + text2;
		LoggerHelper.Info("[CriWare Audio] Try get file path:" + text3);
		if (KBEBLHEANKM.FNDHHNMBBIP(text3))
		{
			return text3;
		}
		text2 = (MFOJJCADFLK.FNGCCMMKDEK(FHFFOHCIPKP) ? OICLNGFHCKK : (FHFFOHCIPKP + "/" + OICLNGFHCKK));
		text3 = FJHAGKGPGMD() + text + "/" + text2;
		LoggerHelper.Info("[CriWare Audio] Try get file path:" + text3);
		if (KBEBLHEANKM.FNDHHNMBBIP(text3))
		{
			return text3;
		}
		if (!GCKPICGHAPN)
		{
			LoggerHelper.Error("[CriWare Audio] File path is not exist:" + text3);
		}
		return string.Empty;
	}

	public static string HGBAPNEBGBL(string IGCJFEMAFAG)
	{
		return "Assets/ConfigPrefab/DarKov/SceneColliderData/" + IGCJFEMAFAG + "/" + IGCJFEMAFAG + "_colliders.bytes";
	}

	public static string EBCIFAMLMLI(string OICLNGFHCKK)
	{
		string text = "Audio/" + OICLNGFHCKK;
		if (!KBEBLHEANKM.FNDHHNMBBIP(Path.Combine(CriWare.Common.streamingAssetsPath, text)))
		{
			return string.Empty;
		}
		return text;
	}

	public static string BHGBKIDALJL()
	{
		string text = GameSettingConfig.GetString("C_DEV_AB_RESOURCE_URL", ClientConfig.RootResUrl);
		if (!string.IsNullOrEmpty(text))
		{
			return text + "/";
		}
		return JNPNBDMGFKB.BIKMBCBOHLI();
	}

	public static string OJOPHLEACEH()
	{
		_ = 8;
		/*Error near IL_0001: Unknown opcode: 0xF7*/;
	}

	public static string PBBFDIHFMEE(uint MOFINOEMDNB)
	{
		return string.Format("{0}/{1}.asset", "Assets/Config/Darkov/LevelFlow", MOFINOEMDNB);
	}

	public static string ANHHPHPAJGJ()
	{
		return AFCJHBHEIOE() + "BinFile/";
	}

	public static string KEGGJBJIDLM()
	{
		return Application.persistentDataPath + "/LocalCache/Log/";
	}

	public static string GEEAPPAJGEB(string OHOBGIGFMNL)
	{
		return "Assets/ConfigPrefab/DarKov/HitConfig/" + OHOBGIGFMNL + ".asset";
	}

	public static string ILMAFDCKEOG(OAJMNCFBCPF PAGNAPPDHCK, LBDMPAKIOIA EGMNGJHACHK)
	{
		return string.Format("{0}/{1}_{2}.bt", "Assets/Config/Darkov/BehaviourTree", PAGNAPPDHCK, EGMNGJHACHK);
	}

	public static string ENEIGNIPMAG(uint PAPNJOHELJJ)
	{
		return string.Format("{0}/{1}.json", "Assets/Config/Darkov/Audio", PAPNJOHELJJ);
	}

	public static string OGBCKEJADFL()
	{
		if (!string.IsNullOrEmpty(ClientConfig.StcTableUrl))
		{
			return ClientConfig.StcTableUrl;
		}
		return JNPNBDMGFKB.BIKMBCBOHLI();
	}

	public static string JOMDPKMAKGE(uint PAICNDDONKG)
	{
		return string.Format("{0}/{1}.json", "Assets/Config/Darkov/SkillTimeline", PAICNDDONKG);
	}

	public static string GILENMABJKH(string OHOBGIGFMNL)
	{
		return "Assets/Config/Darkov/Camera/" + OHOBGIGFMNL + ".asset";
	}

	public static string BHKBIAFDOHM()
	{
		if (!string.IsNullOrEmpty(ClientConfig.RootResUrl))
		{
			return ClientConfig.RootResUrl + "/";
		}
		return JNPNBDMGFKB.BIKMBCBOHLI();
	}

	public static string LBEIAOMNICN(string IGCJFEMAFAG)
	{
		if (string.IsNullOrEmpty(IGCJFEMAFAG))
		{
			return string.Empty;
		}
		return "Assets/ArtsResource/Scene/ES/" + IGCJFEMAFAG + "/Common/VisionSceneBakeData.asset";
	}

	public static string DDEILPGDLMM()
	{
		return AFCJHBHEIOE() + "Table/";
	}

	public static string AABEKHOAHHM(uint MOOFPJHEOFA)
	{
		return string.Format("{0}/{1}.json", "Assets/Config/Darkov/Cutscene/Runtime", MOOFPJHEOFA);
	}

	public static void CHGPJMEOKMA()
	{
		JCLPKMOGPAL = AFCJHBHEIOE();
	}

	public static string HJOCGHEADNO(string OICLNGFHCKK)
	{
		string text = OJOPHLEACEH() + "Assets/Cutscene/Video/PC/" + OICLNGFHCKK;
		LoggerHelper.Info("[CriWare Video] Try get file path:" + text);
		if (KBEBLHEANKM.FNDHHNMBBIP(text))
		{
			return text;
		}
		LoggerHelper.Error("[CriWare Video] File path is not exist:" + text);
		return string.Empty;
	}

	public static string HMIGGDPECIN(string FJONPLLNEDG)
	{
		return "Assets/ConfigPrefab/DarKov/AiSys/" + FJONPLLNEDG + ".json";
	}

	public static string DADOLJJMDMI(string BJJOMCGHLOM)
	{
		return "Assets/Config/Darkov/StateMachine/" + BJJOMCGHLOM + ".asset";
	}

	public static string BIJBPLPGKMM()
	{
		_ = Application.dataPath;
		return Application.dataPath;
	}

	public static string BKKOKLDHBCC(string OAMIGAHCEPF)
	{
		if (!ACEIBCFJFLL.BBANAEOCGGG(OAMIGAHCEPF, out var PGJKIKKCAPJ))
		{
			throw new ArgumentException(PGJKIKKCAPJ, "sceneKey");
		}
		return "Assets/Config/Darkov/IndoorRegions/" + OAMIGAHCEPF + ".json";
	}

	public static string FLHMOPDKOMF()
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Read out of bounds.*/;
	}

	public static string BPEHGDCOJGL(string EEOJANDGDGI)
	{
		string pattern = "(^.*?)(SSR|SR|R|Dorm)\\d*$";
		return Regex.Match(EEOJANDGDGI, pattern).Groups.get_Item(1).Value;
	}
}
