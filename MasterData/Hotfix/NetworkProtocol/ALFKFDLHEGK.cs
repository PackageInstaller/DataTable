using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class ALFKFDLHEGK : IMessage<ALFKFDLHEGK>, IMessage, IEquatable<ALFKFDLHEGK>, IDeepCloneable<ALFKFDLHEGK>, IBufferMessage
{
	public enum GHIGNECLBBB
	{
		None = 0,
		UserLoginStatus = 100,
		UserLevel = 101,
		ItemInfo = 102,
		Tutorial = 103,
		GunInfo = 200,
		GunEquipInfo = 201,
		GunWeaponInfo = 202,
		GunWeaponPartInfo = 203,
		UavInfo = 204,
		UavArmInfo = 205,
		StageRecord = 400,
		RankingInfo = 401,
		CommonClientData = 402,
		DailyReward = 403,
		GuideQuest = 404,
		AchievementInfo = 405,
		AchievementTag = 406,
		CommonQuest = 407,
		CommonQuestPhase = 408,
		StoreRecord = 500,
		StoreRefresh = 501,
		BlackMarketRecord = 502,
		Purchase = 503,
		BpExpLevel = 504,
		GunGetExp = 601,
		WeaponGetExp = 602,
		Mail = 603,
		ItemChange = 605,
		GachaRecord = 600,
		CommanderSex = 604,
		Login = 606,
		Friend = 607,
		Rename = 608,
		HeadDress = 609,
		Motto = 610,
		GunBreak = 611,
		GunGrade = 612,
		GunTalent = 613,
		GunFinalTalent = 614,
		GunKey = 615,
		WeaponEquip = 616,
		WeaponExpLevel = 617,
		WeaponBreak = 618,
		WeaponPolarity = 619,
		ModEquip = 620,
		ModExpLevel = 621,
		ModPolarity = 622,
		PvpDefense = 623,
		ExpLevel = 624,
		GunChange = 625,
		WeaponChange = 626,
		PartChange = 627,
		StageGun = 628,
		DarkZone = 629,
		DarkZoneProduct = 630,
		PvpBattle = 631,
		ActivityQuest = 632,
		ActivityExchange = 633,
		PackageOpen = 634,
		PvpRefresh = 635,
		ThemeLotteryLog = 636,
		ThemeCruiseLog = 637,
		StageSweepLog = 638,
		InspirationActivateLog = 639,
		InspirationExchangeLog = 640,
		BackUserLog = 641,
		BingoRewardLog = 642,
		SugarLevelLog = 643,
		BingoLevelLog = 644,
		JumpMiniGamesLog = 645,
		DispatchLog = 646,
		ControlFightEndingLog = 647,
		StageResetLog = 648,
		TicketStageLog = 649,
		CensorWordLog = 650,
		GunSkinWearLog = 651,
		DarkZoneAchievementLog = 652,
		ItemProductLog = 653,
		RoomExpLevelLog = 654,
		GunIntimacyLog = 655,
		FriendChatLog = 656,
		DungeonExploreLog = 657,
		WeaponShowRoomLog = 658,
		MonopolyLog = 659,
		ShootingMiniGamesLog = 660,
		DarkzoneTalentLog = 661,
		KittyCafeStaffLog = 662,
		GeneralLevelLog = 663,
		BirthdayChangeLog = 664,
		RogueEndingLog = 665,
		DarkzoneRoomQuestLog = 666,
		GeneralMiniGamesLog = 667,
		TeamBuildLog = 668,
		HandMadeLog = 669,
		PartHighAdjustLog = 670,
		HandMadeScoreLog = 671,
		DisplaySettingGunsLog = 672,
		AssistantSettingGunsLog = 673,
		RemouldingChipWearLog = 674,
		RemouldChipGrowthLog = 675,
		MotorMiniGamesLog = 676,
		GeneralTalentLog = 677,
		DarkzoneGeneralProgressLog = 678,
		GeneralButtonOperateLog = 679,
		GuildChatLog = 680,
		FriendBlessLog = 681,
		WorldBossVoteLog = 682,
		KittyCafeStaffOptLog = 683,
		KittyCoffeeLog = 684,
		GeneralObjectLog = 685,
		AiBuildLog = 686,
		LobbyCharacterLog = 687,
		LobbyMakeLog = 688,
		LobbyDoubleLog = 689,
		LobbyMusicLog = 690,
		LobbyPhotoLog = 691,
		LobbyEventLog = 692,
		LobbyEditLog = 693,
		ChessLevelLog = 694,
		ChessEndingLog = 695,
		ChessGunLog = 696,
		ChessNodeLog = 697,
		ChessLeaveLog = 698,
		GeneralOperateLog = 699,
		StoreCartLog = 700,
		LobbyAvatarSwitchLog = 701,
		TalentEntryLog = 702,
		LobbyPartyNodeLog = 703,
		LobbyPartyOptionLog = 704,
		AppRateTriggerLog = 705,
		LobbyMessageLog = 706,
		ActivityCakeWishLog = 710,
		IdlePlayLog = 711,
		LobbySwimGameLog = 712,
		RougeStartLog = 713,
		RougeEndLog = 714,
		RougeNodeLog = 715,
		RougeEventLog = 716,
		RougeCollectLog = 717,
		RougeGradeLog = 718,
		RougeTalentLog = 719,
		RougeSkillLog = 720,
		GrowthResetLog = 721,
		LobbyAvatarClotheChangeLog = 722,
		ChessShopLog = 723,
		LobbyWishTaskLog = 724,
		WhiteItemBindLog = 725,
		WhiteItemDeleteLog = 726,
		SupportLevelLog = 727,
		SupportTeamOptLog = 728,
		SupportChipOptLog = 729,
		SupportChipLevelLog = 730,
		SupportStageLog = 731,
		GunSwitchLog = 732,
		GuildwarExploreOptLog = 733,
		GuildwarExploreEndingLog = 734,
		GuildwarExploreWayLog = 735,
		GuildwarPointLog = 736,
		LobbyPlantOptLog = 737,
		LobbyPlantDecorateLog = 738,
		LobbyPlantSpotLog = 739,
		LobbyCuisineChangeLog = 740,
		LobbyCuisineMakeLog = 741,
		EndlessTowerRecoverLog = 742,
		SupportChipChangeLog = 743,
		LobbyGunDutyLog = 744,
		WeeklyShopEventLog = 745,
		WeeklyShopLevelLog = 746,
		WeeklyShopBuyLog = 747,
		MayItemBindLog = 748,
		MayWallItemLog = 749,
		LobbyPlantStatusLog = 750,
		EndlessTowerRankLog = 751,
		LobbyCustomEditLog = 752,
		AchievementShowLog = 753,
		ThemeChangeLog = 754,
		LobbyCleanEventLog = 755,
		GuildwarForceSanrenLog = 756,
		RazerStorePointLog = 757,
		LobbyControllableLog = 758,
		TalentKeyCopy = 759,
		DarkovWorldLevelLog = 760,
		DarkovExploreLevelLog = 761,
		DarkovWeaponRaiseLog = 762,
		EsExpertLevelLog = 763,
		EsStoreLog = 764,
		EsDaynightChangeLog = 765,
		LobbyEsMedalEditLog = 766,
		LobbyEsSeasonShowLog = 767,
		LobbyEsLootUnlockLog = 768,
		LobbyEsBackgroundChangeLog = 769,
		DarkovExploreQuestLog = 770,
		DarkovTechLog = 771,
		DarkovItemRepairLog = 772,
		DarkovSeasonTalentLog = 773,
		EsExploreEndingLog = 775,
		EsGunSnapshotLog = 782,
		EsBackpackSnapshotLog = 783
	}

	private static readonly MessageParser<ALFKFDLHEGK> MMNJJHHIGGP = new MessageParser<ALFKFDLHEGK>(() => new ALFKFDLHEGK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAIMCPPOHAI = 1;

	private ulong BCMPLBCHPBF;

	public const int GEAIPNDJKKB = 2;

	private long PEIIPFJCHDD;

	public const int KJGMADONJGO = 3;

	private uint MLEGOBJCBJD;

	public const int ALBEGPOFMIN = 4;

	private uint EMDKCCNGAME;

	public const int PHNMHCJOGHD = 5;

	private ulong NAEAMFAKGHD;

	public const int EHGCMIIFCAC = 100;

	public const int NGGGMFCJCDK = 101;

	public const int BPGPGOEIHPC = 102;

	public const int OOHGOEFDICM = 103;

	public const int POGAANBALDK = 200;

	public const int HHGKAGGNHNJ = 201;

	public const int DBIEFMBMPLD = 202;

	public const int OLIDLLCBMIP = 203;

	public const int NKKGNNFAIFM = 204;

	public const int HPDFBIIBKOE = 205;

	public const int GJJHHHCNAFJ = 400;

	public const int GLGNCLMJAHE = 401;

	public const int FDFMNKMEAHL = 402;

	public const int KHFPJIEHFKM = 403;

	public const int KHOPOBFHFGI = 404;

	public const int HMPDEHOLOLG = 405;

	public const int JMGNMPKKPIC = 406;

	public const int PCPJPGBAKEF = 407;

	public const int DLCMGAAMGND = 408;

	public const int NPDBKHKKACG = 500;

	public const int NIDBFGKJEAA = 501;

	public const int HNCHGAELDGM = 502;

	public const int MDEGDDFAFKA = 503;

	public const int NEMENPBLEEG = 504;

	public const int DFHCHNLPAMC = 601;

	public const int CCBBEPBDKIJ = 602;

	public const int DFPOHCEMPHL = 603;

	public const int NFDEMHGLMEF = 605;

	public const int HNOOECOPMAD = 600;

	public const int PCKGJMJEEHP = 604;

	public const int IBFDCKOCKDH = 606;

	public const int BGDJNHAIAIF = 607;

	public const int MAABPFBBFOJ = 608;

	public const int KBAKOOCJDEF = 609;

	public const int DAJEEGALDED = 610;

	public const int MDELNECBGOK = 611;

	public const int COOKKKPMHJI = 612;

	public const int HHKBDNLPDJC = 613;

	public const int BHANFMBBKCK = 614;

	public const int HJAAMDEPDDH = 615;

	public const int BJBBCIJILMB = 616;

	public const int JJHBNIICDHL = 617;

	public const int DACAIIEJECF = 618;

	public const int AIENGJDHOFO = 619;

	public const int NPEOJFJJGPI = 620;

	public const int FKEDNIGIPPE = 621;

	public const int KLJLGMKMPMI = 622;

	public const int MHPBFPHJBKJ = 623;

	public const int AAPPIMOMHMI = 624;

	public const int PNLNJJGAOBH = 625;

	public const int GBFBKPNGDFH = 626;

	public const int LBEKOAGMIPB = 627;

	public const int CLIGCFHANKH = 628;

	public const int JOLJJKBECLM = 629;

	public const int MBGEBFKFNKK = 630;

	public const int KBIGCGFIEAN = 631;

	public const int JHDKBPMOHID = 632;

	public const int JEJILHOJLGD = 633;

	public const int MBPEKBLGGGO = 634;

	public const int CJLIKHPPIJG = 635;

	public const int LNJGOLDNJLL = 636;

	public const int IJGBABMODKA = 637;

	public const int JPBMKMFAPKN = 638;

	public const int GENAGLHGLAO = 639;

	public const int CHBHFJJJJBA = 640;

	public const int KDCDMABDNHL = 641;

	public const int ELLMCBEMCCI = 642;

	public const int LPMECDHFAPA = 643;

	public const int BCOMPCLFAIF = 644;

	public const int NCNACCEBICL = 645;

	public const int JMKCEFOIJIP = 646;

	public const int BMMNOLIPDNL = 647;

	public const int ELKFOCJEOIN = 648;

	public const int KILCHBMMCBH = 649;

	public const int COLHFKIIKDG = 650;

	public const int ANKJELKDMIB = 651;

	public const int CEMOGBBAGCK = 652;

	public const int FKOBOMEBLKM = 653;

	public const int AFNONBPMCOA = 654;

	public const int EFKJEIOBAND = 655;

	public const int MDFELCGELJK = 656;

	public const int DNMGAOMOKEP = 657;

	public const int JFPNNBLBOGC = 658;

	public const int GHCAJAHPFJJ = 659;

	public const int HBCMHHKHJHB = 660;

	public const int NNHNIKAPFAJ = 661;

	public const int KJLINJIFCLG = 662;

	public const int JKNIKOFLPNC = 663;

	public const int DGOHPNCAKEC = 664;

	public const int FIPMHJDLNNP = 665;

	public const int KCHALBOHKKP = 666;

	public const int DHEGIFKOIAN = 667;

	public const int NJJMAEPLPCO = 668;

	public const int CJMALNOPLIK = 669;

	public const int EJMHGLHBIBH = 670;

	public const int OOAJDHIOCHC = 671;

	public const int NOKLKLGHMPJ = 672;

	public const int BOKGLPOHECO = 673;

	public const int AHMEPNLPCOE = 674;

	public const int GDMPGDLFPNB = 675;

	public const int BELOAEMFIBF = 676;

	public const int LCLBJINKIBA = 677;

	public const int HFOLDILNIHM = 678;

	public const int MBDEDNDPHHE = 679;

	public const int DMHPMONFOKO = 680;

	public const int GCFCIOFDOPL = 681;

	public const int OHLDHKOKMCH = 682;

	public const int OGOJHMCOKBO = 683;

	public const int JMCCGMKKCEA = 684;

	public const int PBMIICJKKNM = 685;

	public const int KJLPANEEFLN = 686;

	public const int FIPELIIKELA = 687;

	public const int HHMGIPHJDNI = 688;

	public const int NHKJOGHAJCN = 689;

	public const int FOJJEJJBGFL = 690;

	public const int NJLPBFKFBCI = 691;

	public const int LHFKJNFKFGI = 692;

	public const int KGHLGEOENDP = 693;

	public const int DPMBFOHDOMA = 694;

	public const int FOABJJHIOJA = 695;

	public const int LJLFHACICMD = 696;

	public const int PEKADNNMBJA = 697;

	public const int ECMLGLNIPBC = 698;

	public const int HPILOHKHMGP = 699;

	public const int MOLPNKNCDGH = 700;

	public const int IHHNCPEGOHF = 701;

	public const int EMADLILHEPO = 702;

	public const int DMJFEEPOHJK = 703;

	public const int MEHCNFGCPPH = 704;

	public const int NMDGNDHKGPK = 705;

	public const int DOPNKEBDJCG = 706;

	public const int BEONAIACNBJ = 710;

	public const int HHOFJBLPLJF = 711;

	public const int DOCLDGKIGNA = 712;

	public const int PHAECOGGKAB = 713;

	public const int BHJILNFKCAI = 714;

	public const int IHMKKJDEAII = 715;

	public const int BHHCFFAPKFH = 716;

	public const int FDGIICJMEJC = 717;

	public const int DDEGCILEBEG = 718;

	public const int NDLIPKGFOCE = 719;

	public const int JGILNMMIDOM = 720;

	public const int CFFJPMIHHFF = 721;

	public const int FNGNAJOCEHD = 722;

	public const int MBNMBKJABHH = 723;

	public const int MJDDAIOCBHF = 724;

	public const int GNHJOPAKPJE = 725;

	public const int KEJELKGJOLM = 726;

	public const int IPOMDANLPEF = 727;

	public const int LHCNJNLGNDC = 728;

	public const int NBLOMAODKKC = 729;

	public const int NPKMMLEGCNJ = 730;

	public const int JBAPGAOENCG = 731;

	public const int FJMDIJCPIKG = 732;

	public const int GLMECJGDEND = 733;

	public const int PDAEIGONCFH = 734;

	public const int AGLNANLELIG = 735;

	public const int JPFEBOJFEBF = 736;

	public const int KOPJGOCFKDB = 737;

	public const int MNHCHIOCFNN = 738;

	public const int OPOGFFOLOAN = 739;

	public const int LIGCNFDJNFI = 740;

	public const int FDLNICCOKDF = 741;

	public const int CHAELEDOHHH = 742;

	public const int IDCFICCJIBI = 743;

	public const int OKNNJOOLJMD = 744;

	public const int DKLMLPIDAHA = 745;

	public const int KCJMLNNGGNC = 746;

	public const int KGMKBKCOCOP = 747;

	public const int PKOIEBBFEDJ = 748;

	public const int NELFJANEBBM = 749;

	public const int PALAIJCAIMI = 750;

	public const int OBPJOLOEBBC = 751;

	public const int IAFHLNEOGGI = 752;

	public const int GEHLMEJAFFL = 753;

	public const int LHMHOKNANAN = 754;

	public const int JNBPKHMNDKN = 755;

	public const int ICKAHCHEBEM = 756;

	public const int KDIEHMOHIMI = 757;

	public const int GOAGCBHAADJ = 758;

	public const int MICEGOGKPPL = 759;

	public const int CGMIAICIPKO = 760;

	public const int FODAAINKJMH = 761;

	public const int GNIIOKBLOOD = 762;

	public const int HPIOCLGGANA = 763;

	public const int EAIPIMCJKMI = 764;

	public const int LFFLLCHJFNP = 765;

	public const int BFLLOFIABJA = 766;

	public const int NAJPLCGHFDL = 767;

	public const int PCMEAMKLPMC = 768;

	public const int GMLCDLPKOJF = 769;

	public const int AIMKFCEJGGD = 770;

	public const int OHLMCHDMGNM = 771;

	public const int JHADGMOCAMA = 772;

	public const int KOBGEPNAMHH = 773;

	public const int FBHONLFHAGJ = 775;

	public const int HKIIMFOFDNC = 782;

	public const int PNOPOBEPPCE = 783;

	private object DLPCJFDKIJE;

	private GHIGNECLBBB AHBLBCPDILL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ALFKFDLHEGK> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong EEKPIJAHOFK
	{
		get
		{
			return BCMPLBCHPBF;
		}
		set
		{
			BCMPLBCHPBF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long MGDDGOKJCKG
	{
		get
		{
			return PEIIPFJCHDD;
		}
		set
		{
			PEIIPFJCHDD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NBFEJEJDCML
	{
		get
		{
			return MLEGOBJCBJD;
		}
		set
		{
			MLEGOBJCBJD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DEAJBJJMFKF
	{
		get
		{
			return EMDKCCNGAME;
		}
		set
		{
			EMDKCCNGAME = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong BLKHGBEKNIH
	{
		get
		{
			return NAEAMFAKGHD;
		}
		set
		{
			NAEAMFAKGHD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NFLOIINEBLO FLDCKFKBDNB
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.UserLoginStatus)
			{
				return null;
			}
			return (NFLOIINEBLO)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.UserLoginStatus : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NILKGGPDICH DFKDPJAPBHI
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.UserLevel)
			{
				return null;
			}
			return (NILKGGPDICH)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.UserLevel : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NIKBICBFEGP PJEAHINODBL
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.ItemInfo)
			{
				return null;
			}
			return (NIKBICBFEGP)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.ItemInfo : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KKNFMINMJOG AIKNNEHDGEG
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.Tutorial)
			{
				return null;
			}
			return (KKNFMINMJOG)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.Tutorial : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DBHFEAMBCPG PFHOELLBLBF
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.GunInfo)
			{
				return null;
			}
			return (DBHFEAMBCPG)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.GunInfo : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LCAAHPPIOEB DGKLDKPHANE
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.GunEquipInfo)
			{
				return null;
			}
			return (LCAAHPPIOEB)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.GunEquipInfo : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NBIFAGBNPND PIEPEAEGMFP
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.GunWeaponInfo)
			{
				return null;
			}
			return (NBIFAGBNPND)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.GunWeaponInfo : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LICLPHCJIFO OIJJLKDMAFH
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.GunWeaponPartInfo)
			{
				return null;
			}
			return (LICLPHCJIFO)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.GunWeaponPartInfo : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[Obsolete]
	public IHDLDMMLMHN CGNDEOCPECI
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.UavInfo)
			{
				return null;
			}
			return (IHDLDMMLMHN)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.UavInfo : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[Obsolete]
	[GeneratedCode("protoc", null)]
	public EPFLFBHLLDC GJFFPDKLADE
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.UavArmInfo)
			{
				return null;
			}
			return (EPFLFBHLLDC)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.UavArmInfo : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HJHCAIOOELM MEFJMGAHFDG
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.StageRecord)
			{
				return null;
			}
			return (HJHCAIOOELM)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.StageRecord : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CHFJBIJCNLM AALDMCDNJHA
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.RankingInfo)
			{
				return null;
			}
			return (CHFJBIJCNLM)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.RankingInfo : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CJNBPAHOFBC GIJGNGNLHFA
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.CommonClientData)
			{
				return null;
			}
			return (CJNBPAHOFBC)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.CommonClientData : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AACOIFFIILL LGNJLFGFLFM
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.DailyReward)
			{
				return null;
			}
			return (AACOIFFIILL)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.DailyReward : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MLEPJLMNBJJ EJKJGEBJFME
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.GuideQuest)
			{
				return null;
			}
			return (MLEPJLMNBJJ)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.GuideQuest : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DBFOKKPHFAL FKEEFAPCCMK
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.AchievementInfo)
			{
				return null;
			}
			return (DBFOKKPHFAL)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.AchievementInfo : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OFEMLGHCIGK OCFGMBHFMNC
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.AchievementTag)
			{
				return null;
			}
			return (OFEMLGHCIGK)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.AchievementTag : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MFJPAJCFKMP DBHDHOIBJME
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.CommonQuest)
			{
				return null;
			}
			return (MFJPAJCFKMP)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.CommonQuest : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DJELBIPJLPJ KJBKDFHGFJC
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.CommonQuestPhase)
			{
				return null;
			}
			return (DJELBIPJLPJ)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.CommonQuestPhase : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KNBKMMNDPLH OBKFBOLKNKH
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.StoreRecord)
			{
				return null;
			}
			return (KNBKMMNDPLH)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.StoreRecord : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HFHOLAIEAIJ BJMPIBMLOCE
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.StoreRefresh)
			{
				return null;
			}
			return (HFHOLAIEAIJ)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.StoreRefresh : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MOOIKLHJGBI PIKHGLHDNJP
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.BlackMarketRecord)
			{
				return null;
			}
			return (MOOIKLHJGBI)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.BlackMarketRecord : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MGEJBKEPDDG FACAPLJJGKO
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.Purchase)
			{
				return null;
			}
			return (MGEJBKEPDDG)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.Purchase : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PNGFGNKEPAF LGLOPDAHNAD
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.BpExpLevel)
			{
				return null;
			}
			return (PNGFGNKEPAF)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.BpExpLevel : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ABPMODFNFHI JMMGFJGMHOA
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.GunGetExp)
			{
				return null;
			}
			return (ABPMODFNFHI)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.GunGetExp : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DCFDCADKEDI AAKGPKOPEOK
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.WeaponGetExp)
			{
				return null;
			}
			return (DCFDCADKEDI)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.WeaponGetExp : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DFLEHOOHNLI PPENAMBEDPK
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.Mail)
			{
				return null;
			}
			return (DFLEHOOHNLI)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.Mail : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BJEKJOKCGGJ EIMNLGKDEHF
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.ItemChange)
			{
				return null;
			}
			return (BJEKJOKCGGJ)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.ItemChange : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CNMFMJMLNDL KCLMINFNOLL
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.GachaRecord)
			{
				return null;
			}
			return (CNMFMJMLNDL)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.GachaRecord : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KKHEIOKOLFI NJCCJKFNPJP
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.CommanderSex)
			{
				return null;
			}
			return (KKHEIOKOLFI)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.CommanderSex : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KMNLHIIFECO KCLFOJFJNDA
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.Login)
			{
				return null;
			}
			return (KMNLHIIFECO)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.Login : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DDCMGCAKIFD MAIGBCOPHLC
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.Friend)
			{
				return null;
			}
			return (DDCMGCAKIFD)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.Friend : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EKBAKAELGJB BBIDJKAPJKA
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.Rename)
			{
				return null;
			}
			return (EKBAKAELGJB)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.Rename : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NPFNOAJMOMD GMAALOOHKAF
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.HeadDress)
			{
				return null;
			}
			return (NPFNOAJMOMD)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.HeadDress : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LEDCBKLDDIH PNLCKGNMCCD
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.Motto)
			{
				return null;
			}
			return (LEDCBKLDDIH)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.Motto : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FLAGOJOCOCP HMPPGDOBFGL
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.GunBreak)
			{
				return null;
			}
			return (FLAGOJOCOCP)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.GunBreak : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CDDDMDEJKLD EEFPHMEGNJB
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.GunGrade)
			{
				return null;
			}
			return (CDDDMDEJKLD)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.GunGrade : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FBJDGLBPBAC EBCAJHPKGOP
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.GunTalent)
			{
				return null;
			}
			return (FBJDGLBPBAC)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.GunTalent : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GCGDBOBDPME DMEKEJABBLP
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.GunFinalTalent)
			{
				return null;
			}
			return (GCGDBOBDPME)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.GunFinalTalent : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OCMJBICKEDE IIPHPAHEKHG
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.GunKey)
			{
				return null;
			}
			return (OCMJBICKEDE)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.GunKey : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BIMNOJKJCFK FPCMMALLFML
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.WeaponEquip)
			{
				return null;
			}
			return (BIMNOJKJCFK)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.WeaponEquip : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HGCKALMLIMK KCOFEECMHKM
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.WeaponExpLevel)
			{
				return null;
			}
			return (HGCKALMLIMK)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.WeaponExpLevel : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EJMOEFLLOFH KIFPGKKEIHP
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.WeaponBreak)
			{
				return null;
			}
			return (EJMOEFLLOFH)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.WeaponBreak : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OAJFPMPCEOM MDBMGANFBEJ
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.WeaponPolarity)
			{
				return null;
			}
			return (OAJFPMPCEOM)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.WeaponPolarity : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MGNDBIPAODM LADCBNPGKFN
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.ModEquip)
			{
				return null;
			}
			return (MGNDBIPAODM)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.ModEquip : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FLFFDKJFHML FAINKFCKOFF
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.ModExpLevel)
			{
				return null;
			}
			return (FLFFDKJFHML)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.ModExpLevel : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PFDJJDMDPMK CMAOGEAKGCA
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.ModPolarity)
			{
				return null;
			}
			return (PFDJJDMDPMK)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.ModPolarity : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KABICGDJDEB CFNGCNIOPKF
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.PvpDefense)
			{
				return null;
			}
			return (KABICGDJDEB)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.PvpDefense : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LMJGLDDIGNI OLEOKGKHALH
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.ExpLevel)
			{
				return null;
			}
			return (LMJGLDDIGNI)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.ExpLevel : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NINGNBAELJK AKKCIILGNNK
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.GunChange)
			{
				return null;
			}
			return (NINGNBAELJK)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.GunChange : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KEKCFDHHPPO BJBAGFLFENN
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.WeaponChange)
			{
				return null;
			}
			return (KEKCFDHHPPO)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.WeaponChange : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public APACEOALEPC DMCHEKDDJBH
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.PartChange)
			{
				return null;
			}
			return (APACEOALEPC)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.PartChange : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GLEFDAOILOG BOEOKPGPDNO
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.StageGun)
			{
				return null;
			}
			return (GLEFDAOILOG)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.StageGun : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JPEEDCKBEIE OIEFCHGGDOL
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.DarkZone)
			{
				return null;
			}
			return (JPEEDCKBEIE)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.DarkZone : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EIKCOBOJKIL CIELHKCBKIP
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.DarkZoneProduct)
			{
				return null;
			}
			return (EIKCOBOJKIL)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.DarkZoneProduct : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NLEFNFEENLL KIABPKIEMLP
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.PvpBattle)
			{
				return null;
			}
			return (NLEFNFEENLL)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.PvpBattle : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FBCCDJPKNDN HMLPFKJNCMC
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.ActivityQuest)
			{
				return null;
			}
			return (FBCCDJPKNDN)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.ActivityQuest : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AAOIPOBLOAN DKIHDHBOBKL
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.ActivityExchange)
			{
				return null;
			}
			return (AAOIPOBLOAN)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.ActivityExchange : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EKDOALDAGJH HPCNPJDFLHO
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.PackageOpen)
			{
				return null;
			}
			return (EKDOALDAGJH)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.PackageOpen : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public INIKKMGNMDF BPEDCFOBCFE
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.PvpRefresh)
			{
				return null;
			}
			return (INIKKMGNMDF)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.PvpRefresh : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NPNDEPBKGOC NDMJHOACHNP
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.ThemeLotteryLog)
			{
				return null;
			}
			return (NPNDEPBKGOC)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.ThemeLotteryLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public POFDMGPCKEO OMIOHDEADBK
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.ThemeCruiseLog)
			{
				return null;
			}
			return (POFDMGPCKEO)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.ThemeCruiseLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PBHHHGGPKEK EGNGPHMIAMC
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.StageSweepLog)
			{
				return null;
			}
			return (PBHHHGGPKEK)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.StageSweepLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MPPDIGJOIGN OOPOAEHPLNJ
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.InspirationActivateLog)
			{
				return null;
			}
			return (MPPDIGJOIGN)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.InspirationActivateLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PHJCHGFGNGD CBFEIFLDKJB
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.InspirationExchangeLog)
			{
				return null;
			}
			return (PHJCHGFGNGD)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.InspirationExchangeLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JPAKDNKGIEE NOGDKDOJOMB
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.BackUserLog)
			{
				return null;
			}
			return (JPAKDNKGIEE)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.BackUserLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CGBLDNDAHLI GEMGBPKBNJC
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.BingoRewardLog)
			{
				return null;
			}
			return (CGBLDNDAHLI)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.BingoRewardLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OGMBABDEFKM OAFKOEOJHEE
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.SugarLevelLog)
			{
				return null;
			}
			return (OGMBABDEFKM)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.SugarLevelLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MNAMDGPCHOE GNKJNHGFIGL
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.BingoLevelLog)
			{
				return null;
			}
			return (MNAMDGPCHOE)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.BingoLevelLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DBCCHIBFOLA PIPGKJLFJCB
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.JumpMiniGamesLog)
			{
				return null;
			}
			return (DBCCHIBFOLA)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.JumpMiniGamesLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OGCMBJCGGLB GGMPBCJPNLI
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.DispatchLog)
			{
				return null;
			}
			return (OGCMBJCGGLB)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.DispatchLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public APPPMAKCOID KBLJCNNMNLD
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.ControlFightEndingLog)
			{
				return null;
			}
			return (APPPMAKCOID)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.ControlFightEndingLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LODOIBGMEDJ GNJAOEAMGEI
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.StageResetLog)
			{
				return null;
			}
			return (LODOIBGMEDJ)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.StageResetLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JJFGNDGCFNK BKKDPHAOLAK
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.TicketStageLog)
			{
				return null;
			}
			return (JJFGNDGCFNK)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.TicketStageLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KFMNJGPCLMJ NGGKHKHHEJG
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.CensorWordLog)
			{
				return null;
			}
			return (KFMNJGPCLMJ)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.CensorWordLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DJDDKNAHEJK FPBJIIIMABG
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.GunSkinWearLog)
			{
				return null;
			}
			return (DJDDKNAHEJK)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.GunSkinWearLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MPKPKDMMHHB EGECAJHGCCM
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.DarkZoneAchievementLog)
			{
				return null;
			}
			return (MPKPKDMMHHB)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.DarkZoneAchievementLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IOJHPIEFBFB EINCFGLGAEA
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.ItemProductLog)
			{
				return null;
			}
			return (IOJHPIEFBFB)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.ItemProductLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IEPBKPHPPAL FPEECJOFJME
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.RoomExpLevelLog)
			{
				return null;
			}
			return (IEPBKPHPPAL)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.RoomExpLevelLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ABHHJAFBFIA EMFPKIBOOJM
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.GunIntimacyLog)
			{
				return null;
			}
			return (ABHHJAFBFIA)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.GunIntimacyLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HIMPHJDOANO FHELCOOGKAF
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.FriendChatLog)
			{
				return null;
			}
			return (HIMPHJDOANO)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.FriendChatLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JCPMEGBDDKD CDKCJGJOGLE
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.DungeonExploreLog)
			{
				return null;
			}
			return (JCPMEGBDDKD)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.DungeonExploreLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CDHPAKLMGBA LEAJANOPFJH
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.WeaponShowRoomLog)
			{
				return null;
			}
			return (CDHPAKLMGBA)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.WeaponShowRoomLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MCHNCNIJIOL LIMBKMJKLEI
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.MonopolyLog)
			{
				return null;
			}
			return (MCHNCNIJIOL)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.MonopolyLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OJNPKPELNDC EKJEGGMEEHD
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.ShootingMiniGamesLog)
			{
				return null;
			}
			return (OJNPKPELNDC)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.ShootingMiniGamesLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PMBHLJIKJDN PIPPFOOAKHP
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.DarkzoneTalentLog)
			{
				return null;
			}
			return (PMBHLJIKJDN)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.DarkzoneTalentLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JLBGPCILKJM DFEBOJKIDCM
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.KittyCafeStaffLog)
			{
				return null;
			}
			return (JLBGPCILKJM)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.KittyCafeStaffLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JIELLMGNHEH JDJOHIIPLIP
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.GeneralLevelLog)
			{
				return null;
			}
			return (JIELLMGNHEH)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.GeneralLevelLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LNMFAEBAMKH AMMFOGDCPDF
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.BirthdayChangeLog)
			{
				return null;
			}
			return (LNMFAEBAMKH)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.BirthdayChangeLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BNPJLDOCCJJ MCHPOGOMDGP
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.RogueEndingLog)
			{
				return null;
			}
			return (BNPJLDOCCJJ)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.RogueEndingLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NGHLLPOENDN PFBMANBCCGL
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.DarkzoneRoomQuestLog)
			{
				return null;
			}
			return (NGHLLPOENDN)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.DarkzoneRoomQuestLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HJLNKFMHKOC DDBAOBIPGMB
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.GeneralMiniGamesLog)
			{
				return null;
			}
			return (HJLNKFMHKOC)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.GeneralMiniGamesLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public INLPDNCKNJG IJOMFAGKDOK
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.TeamBuildLog)
			{
				return null;
			}
			return (INLPDNCKNJG)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.TeamBuildLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HPOAGNFFDIO EANNCBGHDDD
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.HandMadeLog)
			{
				return null;
			}
			return (HPOAGNFFDIO)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.HandMadeLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MGEIDGIGGKB DLNEOKAIBFO
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.PartHighAdjustLog)
			{
				return null;
			}
			return (MGEIDGIGGKB)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.PartHighAdjustLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FEDMLNKMOJB CGENHHMPBOA
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.HandMadeScoreLog)
			{
				return null;
			}
			return (FEDMLNKMOJB)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.HandMadeScoreLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AKKMMFGOOBF KKLKOLIECIJ
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.DisplaySettingGunsLog)
			{
				return null;
			}
			return (AKKMMFGOOBF)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.DisplaySettingGunsLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OGNAMCOIDNL IEJFGMCHPBH
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.AssistantSettingGunsLog)
			{
				return null;
			}
			return (OGNAMCOIDNL)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.AssistantSettingGunsLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HOLDKMJDDLL IEJNDBIGALN
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.RemouldingChipWearLog)
			{
				return null;
			}
			return (HOLDKMJDDLL)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.RemouldingChipWearLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LAOBOOBABBO LIBKLBOCILG
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.RemouldChipGrowthLog)
			{
				return null;
			}
			return (LAOBOOBABBO)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.RemouldChipGrowthLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FHOFCLPAMEL AMIHKNOGHHE
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.MotorMiniGamesLog)
			{
				return null;
			}
			return (FHOFCLPAMEL)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.MotorMiniGamesLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FKDFKPGGGPE CCCFKLFGDNG
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.GeneralTalentLog)
			{
				return null;
			}
			return (FKDFKPGGGPE)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.GeneralTalentLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CDDLLGKFFKD MJOPEMLDPOP
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.DarkzoneGeneralProgressLog)
			{
				return null;
			}
			return (CDDLLGKFFKD)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.DarkzoneGeneralProgressLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IEHCENCPIGJ CHKPOMBHHKD
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.GeneralButtonOperateLog)
			{
				return null;
			}
			return (IEHCENCPIGJ)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.GeneralButtonOperateLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AKBIGNEEBLI IOLDELHIKFE
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.GuildChatLog)
			{
				return null;
			}
			return (AKBIGNEEBLI)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.GuildChatLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HNOJPBENBON PBIMEEEDCHA
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.FriendBlessLog)
			{
				return null;
			}
			return (HNOJPBENBON)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.FriendBlessLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EHKCCFPANEI LMHMCNPMADK
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.WorldBossVoteLog)
			{
				return null;
			}
			return (EHKCCFPANEI)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.WorldBossVoteLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GEGLHJAMGBL KKEELIGIJPO
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.KittyCafeStaffOptLog)
			{
				return null;
			}
			return (GEGLHJAMGBL)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.KittyCafeStaffOptLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DHGKMAFMHBB KKMJLODBBOB
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.KittyCoffeeLog)
			{
				return null;
			}
			return (DHGKMAFMHBB)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.KittyCoffeeLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BLKCOINPKLA IFCCOKEFNAG
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.GeneralObjectLog)
			{
				return null;
			}
			return (BLKCOINPKLA)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.GeneralObjectLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HFCJGEEJKDB FCKKBOINIOP
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.AiBuildLog)
			{
				return null;
			}
			return (HFCJGEEJKDB)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.AiBuildLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HBCJJIMIPJJ JDILOPKJDHL
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.LobbyCharacterLog)
			{
				return null;
			}
			return (HBCJJIMIPJJ)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.LobbyCharacterLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KADDELCNKCL BELEFPJOCJF
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.LobbyMakeLog)
			{
				return null;
			}
			return (KADDELCNKCL)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.LobbyMakeLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GKOPIDCNJCK AODOGEMNMFK
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.LobbyDoubleLog)
			{
				return null;
			}
			return (GKOPIDCNJCK)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.LobbyDoubleLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IOFMBMIPPLH KGKEKAKEKHM
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.LobbyMusicLog)
			{
				return null;
			}
			return (IOFMBMIPPLH)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.LobbyMusicLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KECBLPENNKK IHFPEGAAGED
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.LobbyPhotoLog)
			{
				return null;
			}
			return (KECBLPENNKK)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.LobbyPhotoLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PIKECEOLBED GLHDCKDIPJJ
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.LobbyEventLog)
			{
				return null;
			}
			return (PIKECEOLBED)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.LobbyEventLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OJHFIDMIFDC DLGLKHFHLJO
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.LobbyEditLog)
			{
				return null;
			}
			return (OJHFIDMIFDC)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.LobbyEditLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JKJBBEBMHNG JGNFOPCBECI
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.ChessLevelLog)
			{
				return null;
			}
			return (JKJBBEBMHNG)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.ChessLevelLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FKLFHKPLLAN FILHJEIMHGE
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.ChessEndingLog)
			{
				return null;
			}
			return (FKLFHKPLLAN)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.ChessEndingLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MFFDGBJGEIC NGPDFCECECF
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.ChessGunLog)
			{
				return null;
			}
			return (MFFDGBJGEIC)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.ChessGunLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HFCOBKLFJEJ APFNGDPEJFJ
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.ChessNodeLog)
			{
				return null;
			}
			return (HFCOBKLFJEJ)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.ChessNodeLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DEKEFIFGPIA DCDPMDMOGLM
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.ChessLeaveLog)
			{
				return null;
			}
			return (DEKEFIFGPIA)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.ChessLeaveLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KDBLKHICBCK NHJHAFDMDNP
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.GeneralOperateLog)
			{
				return null;
			}
			return (KDBLKHICBCK)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.GeneralOperateLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NKBOEPEIKOK JOHEOHPDMOG
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.StoreCartLog)
			{
				return null;
			}
			return (NKBOEPEIKOK)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.StoreCartLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JPNPFCPJHBA BCEMMMJNKEJ
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.LobbyAvatarSwitchLog)
			{
				return null;
			}
			return (JPNPFCPJHBA)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.LobbyAvatarSwitchLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EBPOLEFKPPJ OGPIKEBJBFD
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.TalentEntryLog)
			{
				return null;
			}
			return (EBPOLEFKPPJ)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.TalentEntryLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GEKNDBHBHKA FFLIPBLADED
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.LobbyPartyNodeLog)
			{
				return null;
			}
			return (GEKNDBHBHKA)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.LobbyPartyNodeLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HCEIDJPIKJD AIKMPPBFMJF
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.LobbyPartyOptionLog)
			{
				return null;
			}
			return (HCEIDJPIKJD)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.LobbyPartyOptionLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EILGNHHLFFN OKCBJAMANPO
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.AppRateTriggerLog)
			{
				return null;
			}
			return (EILGNHHLFFN)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.AppRateTriggerLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KAMCBAANOAB GJGGMGCEFGI
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.LobbyMessageLog)
			{
				return null;
			}
			return (KAMCBAANOAB)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.LobbyMessageLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IBPNEKBICNO MIMCFMJPPIG
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.ActivityCakeWishLog)
			{
				return null;
			}
			return (IBPNEKBICNO)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.ActivityCakeWishLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BJADBDPOHIK LLCKFMFFNGM
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.IdlePlayLog)
			{
				return null;
			}
			return (BJADBDPOHIK)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.IdlePlayLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NLHIODDGEHI OHFLAJLFKDI
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.LobbySwimGameLog)
			{
				return null;
			}
			return (NLHIODDGEHI)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.LobbySwimGameLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OJHLFLMOENN LKHAKNKPECL
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.RougeStartLog)
			{
				return null;
			}
			return (OJHLFLMOENN)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.RougeStartLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GNPHOPMOMBN FIAJIACBIHN
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.RougeEndLog)
			{
				return null;
			}
			return (GNPHOPMOMBN)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.RougeEndLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BAGJOJDKGLC MHJBNDGPMGD
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.RougeNodeLog)
			{
				return null;
			}
			return (BAGJOJDKGLC)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.RougeNodeLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LJBPKPLCIDA PGIGCEHDELD
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.RougeEventLog)
			{
				return null;
			}
			return (LJBPKPLCIDA)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.RougeEventLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LIJEOCFCPLG PBDPDBPJFFL
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.RougeCollectLog)
			{
				return null;
			}
			return (LIJEOCFCPLG)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.RougeCollectLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JOBLDFCNGEJ JDKJJANLPGP
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.RougeGradeLog)
			{
				return null;
			}
			return (JOBLDFCNGEJ)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.RougeGradeLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IEOHGLFBNJE AGCAKMBFAJD
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.RougeTalentLog)
			{
				return null;
			}
			return (IEOHGLFBNJE)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.RougeTalentLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICHBHMKEHGC NDPLMEHMLAC
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.RougeSkillLog)
			{
				return null;
			}
			return (ICHBHMKEHGC)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.RougeSkillLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NJDNNCLPCMK DIGBOEEDPPP
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.GrowthResetLog)
			{
				return null;
			}
			return (NJDNNCLPCMK)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.GrowthResetLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GBLNMLKIJNM BIHAMKIFJEP
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.LobbyAvatarClotheChangeLog)
			{
				return null;
			}
			return (GBLNMLKIJNM)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.LobbyAvatarClotheChangeLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NFNFNLBIEHI JONLLGHJJKO
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.ChessShopLog)
			{
				return null;
			}
			return (NFNFNLBIEHI)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.ChessShopLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PKIAIHCOICJ EPOPLLLCCMH
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.LobbyWishTaskLog)
			{
				return null;
			}
			return (PKIAIHCOICJ)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.LobbyWishTaskLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NHGLMLOFDCJ KMLFCCBBMIB
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.WhiteItemBindLog)
			{
				return null;
			}
			return (NHGLMLOFDCJ)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.WhiteItemBindLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DJCNEHBPPBP GIPAKFMOIBN
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.WhiteItemDeleteLog)
			{
				return null;
			}
			return (DJCNEHBPPBP)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.WhiteItemDeleteLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HCJPOJAJGLO FBDGFIMCOKI
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.SupportLevelLog)
			{
				return null;
			}
			return (HCJPOJAJGLO)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.SupportLevelLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NLBEMMDEIPL MIDFNJPDADP
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.SupportTeamOptLog)
			{
				return null;
			}
			return (NLBEMMDEIPL)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.SupportTeamOptLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OIFKMJLPLOH NEBBJMHMBBL
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.SupportChipOptLog)
			{
				return null;
			}
			return (OIFKMJLPLOH)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.SupportChipOptLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NHNPEAJPCAD EGCBLCGHLPE
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.SupportChipLevelLog)
			{
				return null;
			}
			return (NHNPEAJPCAD)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.SupportChipLevelLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HBJCGEMEIJB INNMFCICDFO
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.SupportStageLog)
			{
				return null;
			}
			return (HBJCGEMEIJB)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.SupportStageLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JHHAHMDBFDO MMMHEGIBLKE
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.GunSwitchLog)
			{
				return null;
			}
			return (JHHAHMDBFDO)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.GunSwitchLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ECEKPALJFNI LJILEFJGNPG
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.GuildwarExploreOptLog)
			{
				return null;
			}
			return (ECEKPALJFNI)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.GuildwarExploreOptLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KEDIPFBPNLA DJFOLOANCCL
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.GuildwarExploreEndingLog)
			{
				return null;
			}
			return (KEDIPFBPNLA)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.GuildwarExploreEndingLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public POMNOFOMGLE NFOMJJBJMBO
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.GuildwarExploreWayLog)
			{
				return null;
			}
			return (POMNOFOMGLE)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.GuildwarExploreWayLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MCNLAJNPABJ DJJDOALBHEO
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.GuildwarPointLog)
			{
				return null;
			}
			return (MCNLAJNPABJ)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.GuildwarPointLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KHAJMEMAIML OHCGHHAIJKB
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.LobbyPlantOptLog)
			{
				return null;
			}
			return (KHAJMEMAIML)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.LobbyPlantOptLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HEFKGCODFBM MJAHENEDNJC
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.LobbyPlantDecorateLog)
			{
				return null;
			}
			return (HEFKGCODFBM)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.LobbyPlantDecorateLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DHMHPLICICM MFIDHOHJAJA
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.LobbyPlantSpotLog)
			{
				return null;
			}
			return (DHMHPLICICM)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.LobbyPlantSpotLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KEBHBKJMLOM MCNDDEMGJCH
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.LobbyCuisineChangeLog)
			{
				return null;
			}
			return (KEBHBKJMLOM)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.LobbyCuisineChangeLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IFOBKCOJPLP CAAALGNLMLB
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.LobbyCuisineMakeLog)
			{
				return null;
			}
			return (IFOBKCOJPLP)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.LobbyCuisineMakeLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PKJLBCAFNPP IBLILGHPDEP
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.EndlessTowerRecoverLog)
			{
				return null;
			}
			return (PKJLBCAFNPP)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.EndlessTowerRecoverLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BPPCLCBFLJI JAHMCNIMFEC
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.SupportChipChangeLog)
			{
				return null;
			}
			return (BPPCLCBFLJI)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.SupportChipChangeLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FLFOFCADHNF NMCEEEJBICF
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.LobbyGunDutyLog)
			{
				return null;
			}
			return (FLFOFCADHNF)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.LobbyGunDutyLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HGICGMDIAPJ GBIINGKCOFN
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.WeeklyShopEventLog)
			{
				return null;
			}
			return (HGICGMDIAPJ)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.WeeklyShopEventLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LMCPCNELGBO NEDMGELLDCK
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.WeeklyShopLevelLog)
			{
				return null;
			}
			return (LMCPCNELGBO)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.WeeklyShopLevelLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MCJIKPGHPDJ EPFEONKOAHP
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.WeeklyShopBuyLog)
			{
				return null;
			}
			return (MCJIKPGHPDJ)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.WeeklyShopBuyLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DMIEJKGPHJI IHMPPMMDECE
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.MayItemBindLog)
			{
				return null;
			}
			return (DMIEJKGPHJI)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.MayItemBindLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JAAEDPFDCNC IBFDIGGDPDH
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.MayWallItemLog)
			{
				return null;
			}
			return (JAAEDPFDCNC)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.MayWallItemLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AHIAEHHOJBP PEOAKHBNJIE
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.LobbyPlantStatusLog)
			{
				return null;
			}
			return (AHIAEHHOJBP)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.LobbyPlantStatusLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NIACKKJKOME JPPNEAJKICH
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.EndlessTowerRankLog)
			{
				return null;
			}
			return (NIACKKJKOME)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.EndlessTowerRankLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BFAGGACCBKD EPCPCCMEJHD
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.LobbyCustomEditLog)
			{
				return null;
			}
			return (BFAGGACCBKD)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.LobbyCustomEditLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EHJJPHECFPI OHDPOGGLJFJ
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.AchievementShowLog)
			{
				return null;
			}
			return (EHJJPHECFPI)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.AchievementShowLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EJKCNFMKHBE JMFCGEDFALE
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.ThemeChangeLog)
			{
				return null;
			}
			return (EJKCNFMKHBE)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.ThemeChangeLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FAJKECPOOHG PIHFINPKALH
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.LobbyCleanEventLog)
			{
				return null;
			}
			return (FAJKECPOOHG)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.LobbyCleanEventLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FLPHGBNOCJP DLFHHHNGIDP
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.GuildwarForceSanrenLog)
			{
				return null;
			}
			return (FLPHGBNOCJP)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.GuildwarForceSanrenLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IDAPBHEHHMO GPBIKIDFIDN
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.RazerStorePointLog)
			{
				return null;
			}
			return (IDAPBHEHHMO)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.RazerStorePointLog : GHIGNECLBBB.None);
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CLCILCAIINJ HNCEEJOLKGE
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.LobbyControllableLog)
			{
				return null;
			}
			return (CLCILCAIINJ)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.LobbyControllableLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LFCIOMCHGAK EFMIADPPHOO
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.TalentKeyCopy)
			{
				return null;
			}
			return (LFCIOMCHGAK)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.TalentKeyCopy : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PHFBAHCNBCC CHCMLPJFHPB
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.DarkovWorldLevelLog)
			{
				return null;
			}
			return (PHFBAHCNBCC)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.DarkovWorldLevelLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DFCCPCKGLIK BEAHFNBNBKN
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.DarkovExploreLevelLog)
			{
				return null;
			}
			return (DFCCPCKGLIK)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.DarkovExploreLevelLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CCOPEFIFNEO MCJAKGJKPIH
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.DarkovWeaponRaiseLog)
			{
				return null;
			}
			return (CCOPEFIFNEO)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.DarkovWeaponRaiseLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CFJFJELAEEG EHPABGFJOEI
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.EsExpertLevelLog)
			{
				return null;
			}
			return (CFJFJELAEEG)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.EsExpertLevelLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GACLFGBHEID IGMFEBAADAB
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.EsStoreLog)
			{
				return null;
			}
			return (GACLFGBHEID)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.EsStoreLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EMJFPMAGENN BCJIADLDBCI
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.EsDaynightChangeLog)
			{
				return null;
			}
			return (EMJFPMAGENN)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.EsDaynightChangeLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BKKOENHAECH GNDFOGBNEPB
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.LobbyEsMedalEditLog)
			{
				return null;
			}
			return (BKKOENHAECH)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.LobbyEsMedalEditLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LEOMKPNPPCL JIDOLBNNNMM
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.LobbyEsSeasonShowLog)
			{
				return null;
			}
			return (LEOMKPNPPCL)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.LobbyEsSeasonShowLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KOOBPGAMMKM JBJBEKIEDJH
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.LobbyEsLootUnlockLog)
			{
				return null;
			}
			return (KOOBPGAMMKM)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.LobbyEsLootUnlockLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GLIMEGEPPDI JIJAOKCFEFJ
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.LobbyEsBackgroundChangeLog)
			{
				return null;
			}
			return (GLIMEGEPPDI)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.LobbyEsBackgroundChangeLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FBMBGPAOFEG NOLGLDDLALG
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.DarkovExploreQuestLog)
			{
				return null;
			}
			return (FBMBGPAOFEG)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.DarkovExploreQuestLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IDNHPHCIPFO MBLDIGHGMCI
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.DarkovTechLog)
			{
				return null;
			}
			return (IDNHPHCIPFO)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.DarkovTechLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NEMKFOJEADE ONGEBCADJOD
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.DarkovItemRepairLog)
			{
				return null;
			}
			return (NEMKFOJEADE)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.DarkovItemRepairLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MCLCPOMAFCH EHILNCGOCKF
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.DarkovSeasonTalentLog)
			{
				return null;
			}
			return (MCLCPOMAFCH)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.DarkovSeasonTalentLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LGJNBJLJAJH KDLDBKOMNHF
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.EsExploreEndingLog)
			{
				return null;
			}
			return (LGJNBJLJAJH)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.EsExploreEndingLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IHMHPLOKPNB CMLNGAJBDIJ
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.EsGunSnapshotLog)
			{
				return null;
			}
			return (IHMHPLOKPNB)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.EsGunSnapshotLog : GHIGNECLBBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EGJOKFOEOMA KKHHHMBENCI
	{
		get
		{
			if (AHBLBCPDILL != GHIGNECLBBB.EsBackpackSnapshotLog)
			{
				return null;
			}
			return (EGJOKFOEOMA)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? GHIGNECLBBB.EsBackpackSnapshotLog : GHIGNECLBBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GHIGNECLBBB IHBCKEAHHBA => AHBLBCPDILL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(ALFKFDLHEGK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (MGDDGOKJCKG != FAGMGGJEEDO.MGDDGOKJCKG)
		{
			return false;
		}
		if (NBFEJEJDCML != FAGMGGJEEDO.NBFEJEJDCML)
		{
			return false;
		}
		if (DEAJBJJMFKF != FAGMGGJEEDO.DEAJBJJMFKF)
		{
			return false;
		}
		if (BLKHGBEKNIH != FAGMGGJEEDO.BLKHGBEKNIH)
		{
			return false;
		}
		if (!object.Equals(FLDCKFKBDNB, FAGMGGJEEDO.FLDCKFKBDNB))
		{
			return false;
		}
		if (!object.Equals(DFKDPJAPBHI, FAGMGGJEEDO.DFKDPJAPBHI))
		{
			return false;
		}
		if (!object.Equals(PJEAHINODBL, FAGMGGJEEDO.PJEAHINODBL))
		{
			return false;
		}
		if (!object.Equals(AIKNNEHDGEG, FAGMGGJEEDO.AIKNNEHDGEG))
		{
			return false;
		}
		if (!object.Equals(PFHOELLBLBF, FAGMGGJEEDO.PFHOELLBLBF))
		{
			return false;
		}
		if (!object.Equals(DGKLDKPHANE, FAGMGGJEEDO.DGKLDKPHANE))
		{
			return false;
		}
		if (!object.Equals(PIEPEAEGMFP, FAGMGGJEEDO.PIEPEAEGMFP))
		{
			return false;
		}
		if (!object.Equals(OIJJLKDMAFH, FAGMGGJEEDO.OIJJLKDMAFH))
		{
			return false;
		}
		if (!object.Equals(CGNDEOCPECI, FAGMGGJEEDO.CGNDEOCPECI))
		{
			return false;
		}
		if (!object.Equals(GJFFPDKLADE, FAGMGGJEEDO.GJFFPDKLADE))
		{
			return false;
		}
		if (!object.Equals(MEFJMGAHFDG, FAGMGGJEEDO.MEFJMGAHFDG))
		{
			return false;
		}
		if (!object.Equals(AALDMCDNJHA, FAGMGGJEEDO.AALDMCDNJHA))
		{
			return false;
		}
		if (!object.Equals(GIJGNGNLHFA, FAGMGGJEEDO.GIJGNGNLHFA))
		{
			return false;
		}
		if (!object.Equals(LGNJLFGFLFM, FAGMGGJEEDO.LGNJLFGFLFM))
		{
			return false;
		}
		if (!object.Equals(EJKJGEBJFME, FAGMGGJEEDO.EJKJGEBJFME))
		{
			return false;
		}
		if (!object.Equals(FKEEFAPCCMK, FAGMGGJEEDO.FKEEFAPCCMK))
		{
			return false;
		}
		if (!object.Equals(OCFGMBHFMNC, FAGMGGJEEDO.OCFGMBHFMNC))
		{
			return false;
		}
		if (!object.Equals(DBHDHOIBJME, FAGMGGJEEDO.DBHDHOIBJME))
		{
			return false;
		}
		if (!object.Equals(KJBKDFHGFJC, FAGMGGJEEDO.KJBKDFHGFJC))
		{
			return false;
		}
		if (!object.Equals(OBKFBOLKNKH, FAGMGGJEEDO.OBKFBOLKNKH))
		{
			return false;
		}
		if (!object.Equals(BJMPIBMLOCE, FAGMGGJEEDO.BJMPIBMLOCE))
		{
			return false;
		}
		if (!object.Equals(PIKHGLHDNJP, FAGMGGJEEDO.PIKHGLHDNJP))
		{
			return false;
		}
		if (!object.Equals(FACAPLJJGKO, FAGMGGJEEDO.FACAPLJJGKO))
		{
			return false;
		}
		if (!object.Equals(LGLOPDAHNAD, FAGMGGJEEDO.LGLOPDAHNAD))
		{
			return false;
		}
		if (!object.Equals(JMMGFJGMHOA, FAGMGGJEEDO.JMMGFJGMHOA))
		{
			return false;
		}
		if (!object.Equals(AAKGPKOPEOK, FAGMGGJEEDO.AAKGPKOPEOK))
		{
			return false;
		}
		if (!object.Equals(PPENAMBEDPK, FAGMGGJEEDO.PPENAMBEDPK))
		{
			return false;
		}
		if (!object.Equals(EIMNLGKDEHF, FAGMGGJEEDO.EIMNLGKDEHF))
		{
			return false;
		}
		if (!object.Equals(KCLMINFNOLL, FAGMGGJEEDO.KCLMINFNOLL))
		{
			return false;
		}
		if (!object.Equals(NJCCJKFNPJP, FAGMGGJEEDO.NJCCJKFNPJP))
		{
			return false;
		}
		if (!object.Equals(KCLFOJFJNDA, FAGMGGJEEDO.KCLFOJFJNDA))
		{
			return false;
		}
		if (!object.Equals(MAIGBCOPHLC, FAGMGGJEEDO.MAIGBCOPHLC))
		{
			return false;
		}
		if (!object.Equals(BBIDJKAPJKA, FAGMGGJEEDO.BBIDJKAPJKA))
		{
			return false;
		}
		if (!object.Equals(GMAALOOHKAF, FAGMGGJEEDO.GMAALOOHKAF))
		{
			return false;
		}
		if (!object.Equals(PNLCKGNMCCD, FAGMGGJEEDO.PNLCKGNMCCD))
		{
			return false;
		}
		if (!object.Equals(HMPPGDOBFGL, FAGMGGJEEDO.HMPPGDOBFGL))
		{
			return false;
		}
		if (!object.Equals(EEFPHMEGNJB, FAGMGGJEEDO.EEFPHMEGNJB))
		{
			return false;
		}
		if (!object.Equals(EBCAJHPKGOP, FAGMGGJEEDO.EBCAJHPKGOP))
		{
			return false;
		}
		if (!object.Equals(DMEKEJABBLP, FAGMGGJEEDO.DMEKEJABBLP))
		{
			return false;
		}
		if (!object.Equals(IIPHPAHEKHG, FAGMGGJEEDO.IIPHPAHEKHG))
		{
			return false;
		}
		if (!object.Equals(FPCMMALLFML, FAGMGGJEEDO.FPCMMALLFML))
		{
			return false;
		}
		if (!object.Equals(KCOFEECMHKM, FAGMGGJEEDO.KCOFEECMHKM))
		{
			return false;
		}
		if (!object.Equals(KIFPGKKEIHP, FAGMGGJEEDO.KIFPGKKEIHP))
		{
			return false;
		}
		if (!object.Equals(MDBMGANFBEJ, FAGMGGJEEDO.MDBMGANFBEJ))
		{
			return false;
		}
		if (!object.Equals(LADCBNPGKFN, FAGMGGJEEDO.LADCBNPGKFN))
		{
			return false;
		}
		if (!object.Equals(FAINKFCKOFF, FAGMGGJEEDO.FAINKFCKOFF))
		{
			return false;
		}
		if (!object.Equals(CMAOGEAKGCA, FAGMGGJEEDO.CMAOGEAKGCA))
		{
			return false;
		}
		if (!object.Equals(CFNGCNIOPKF, FAGMGGJEEDO.CFNGCNIOPKF))
		{
			return false;
		}
		if (!object.Equals(OLEOKGKHALH, FAGMGGJEEDO.OLEOKGKHALH))
		{
			return false;
		}
		if (!object.Equals(AKKCIILGNNK, FAGMGGJEEDO.AKKCIILGNNK))
		{
			return false;
		}
		if (!object.Equals(BJBAGFLFENN, FAGMGGJEEDO.BJBAGFLFENN))
		{
			return false;
		}
		if (!object.Equals(DMCHEKDDJBH, FAGMGGJEEDO.DMCHEKDDJBH))
		{
			return false;
		}
		if (!object.Equals(BOEOKPGPDNO, FAGMGGJEEDO.BOEOKPGPDNO))
		{
			return false;
		}
		if (!object.Equals(OIEFCHGGDOL, FAGMGGJEEDO.OIEFCHGGDOL))
		{
			return false;
		}
		if (!object.Equals(CIELHKCBKIP, FAGMGGJEEDO.CIELHKCBKIP))
		{
			return false;
		}
		if (!object.Equals(KIABPKIEMLP, FAGMGGJEEDO.KIABPKIEMLP))
		{
			return false;
		}
		if (!object.Equals(HMLPFKJNCMC, FAGMGGJEEDO.HMLPFKJNCMC))
		{
			return false;
		}
		if (!object.Equals(DKIHDHBOBKL, FAGMGGJEEDO.DKIHDHBOBKL))
		{
			return false;
		}
		if (!object.Equals(HPCNPJDFLHO, FAGMGGJEEDO.HPCNPJDFLHO))
		{
			return false;
		}
		if (!object.Equals(BPEDCFOBCFE, FAGMGGJEEDO.BPEDCFOBCFE))
		{
			return false;
		}
		if (!object.Equals(NDMJHOACHNP, FAGMGGJEEDO.NDMJHOACHNP))
		{
			return false;
		}
		if (!object.Equals(OMIOHDEADBK, FAGMGGJEEDO.OMIOHDEADBK))
		{
			return false;
		}
		if (!object.Equals(EGNGPHMIAMC, FAGMGGJEEDO.EGNGPHMIAMC))
		{
			return false;
		}
		if (!object.Equals(OOPOAEHPLNJ, FAGMGGJEEDO.OOPOAEHPLNJ))
		{
			return false;
		}
		if (!object.Equals(CBFEIFLDKJB, FAGMGGJEEDO.CBFEIFLDKJB))
		{
			return false;
		}
		if (!object.Equals(NOGDKDOJOMB, FAGMGGJEEDO.NOGDKDOJOMB))
		{
			return false;
		}
		if (!object.Equals(GEMGBPKBNJC, FAGMGGJEEDO.GEMGBPKBNJC))
		{
			return false;
		}
		if (!object.Equals(OAFKOEOJHEE, FAGMGGJEEDO.OAFKOEOJHEE))
		{
			return false;
		}
		if (!object.Equals(GNKJNHGFIGL, FAGMGGJEEDO.GNKJNHGFIGL))
		{
			return false;
		}
		if (!object.Equals(PIPGKJLFJCB, FAGMGGJEEDO.PIPGKJLFJCB))
		{
			return false;
		}
		if (!object.Equals(GGMPBCJPNLI, FAGMGGJEEDO.GGMPBCJPNLI))
		{
			return false;
		}
		if (!object.Equals(KBLJCNNMNLD, FAGMGGJEEDO.KBLJCNNMNLD))
		{
			return false;
		}
		if (!object.Equals(GNJAOEAMGEI, FAGMGGJEEDO.GNJAOEAMGEI))
		{
			return false;
		}
		if (!object.Equals(BKKDPHAOLAK, FAGMGGJEEDO.BKKDPHAOLAK))
		{
			return false;
		}
		if (!object.Equals(NGGKHKHHEJG, FAGMGGJEEDO.NGGKHKHHEJG))
		{
			return false;
		}
		if (!object.Equals(FPBJIIIMABG, FAGMGGJEEDO.FPBJIIIMABG))
		{
			return false;
		}
		if (!object.Equals(EGECAJHGCCM, FAGMGGJEEDO.EGECAJHGCCM))
		{
			return false;
		}
		if (!object.Equals(EINCFGLGAEA, FAGMGGJEEDO.EINCFGLGAEA))
		{
			return false;
		}
		if (!object.Equals(FPEECJOFJME, FAGMGGJEEDO.FPEECJOFJME))
		{
			return false;
		}
		if (!object.Equals(EMFPKIBOOJM, FAGMGGJEEDO.EMFPKIBOOJM))
		{
			return false;
		}
		if (!object.Equals(FHELCOOGKAF, FAGMGGJEEDO.FHELCOOGKAF))
		{
			return false;
		}
		if (!object.Equals(CDKCJGJOGLE, FAGMGGJEEDO.CDKCJGJOGLE))
		{
			return false;
		}
		if (!object.Equals(LEAJANOPFJH, FAGMGGJEEDO.LEAJANOPFJH))
		{
			return false;
		}
		if (!object.Equals(LIMBKMJKLEI, FAGMGGJEEDO.LIMBKMJKLEI))
		{
			return false;
		}
		if (!object.Equals(EKJEGGMEEHD, FAGMGGJEEDO.EKJEGGMEEHD))
		{
			return false;
		}
		if (!object.Equals(PIPPFOOAKHP, FAGMGGJEEDO.PIPPFOOAKHP))
		{
			return false;
		}
		if (!object.Equals(DFEBOJKIDCM, FAGMGGJEEDO.DFEBOJKIDCM))
		{
			return false;
		}
		if (!object.Equals(JDJOHIIPLIP, FAGMGGJEEDO.JDJOHIIPLIP))
		{
			return false;
		}
		if (!object.Equals(AMMFOGDCPDF, FAGMGGJEEDO.AMMFOGDCPDF))
		{
			return false;
		}
		if (!object.Equals(MCHPOGOMDGP, FAGMGGJEEDO.MCHPOGOMDGP))
		{
			return false;
		}
		if (!object.Equals(PFBMANBCCGL, FAGMGGJEEDO.PFBMANBCCGL))
		{
			return false;
		}
		if (!object.Equals(DDBAOBIPGMB, FAGMGGJEEDO.DDBAOBIPGMB))
		{
			return false;
		}
		if (!object.Equals(IJOMFAGKDOK, FAGMGGJEEDO.IJOMFAGKDOK))
		{
			return false;
		}
		if (!object.Equals(EANNCBGHDDD, FAGMGGJEEDO.EANNCBGHDDD))
		{
			return false;
		}
		if (!object.Equals(DLNEOKAIBFO, FAGMGGJEEDO.DLNEOKAIBFO))
		{
			return false;
		}
		if (!object.Equals(CGENHHMPBOA, FAGMGGJEEDO.CGENHHMPBOA))
		{
			return false;
		}
		if (!object.Equals(KKLKOLIECIJ, FAGMGGJEEDO.KKLKOLIECIJ))
		{
			return false;
		}
		if (!object.Equals(IEJFGMCHPBH, FAGMGGJEEDO.IEJFGMCHPBH))
		{
			return false;
		}
		if (!object.Equals(IEJNDBIGALN, FAGMGGJEEDO.IEJNDBIGALN))
		{
			return false;
		}
		if (!object.Equals(LIBKLBOCILG, FAGMGGJEEDO.LIBKLBOCILG))
		{
			return false;
		}
		if (!object.Equals(AMIHKNOGHHE, FAGMGGJEEDO.AMIHKNOGHHE))
		{
			return false;
		}
		if (!object.Equals(CCCFKLFGDNG, FAGMGGJEEDO.CCCFKLFGDNG))
		{
			return false;
		}
		if (!object.Equals(MJOPEMLDPOP, FAGMGGJEEDO.MJOPEMLDPOP))
		{
			return false;
		}
		if (!object.Equals(CHKPOMBHHKD, FAGMGGJEEDO.CHKPOMBHHKD))
		{
			return false;
		}
		if (!object.Equals(IOLDELHIKFE, FAGMGGJEEDO.IOLDELHIKFE))
		{
			return false;
		}
		if (!object.Equals(PBIMEEEDCHA, FAGMGGJEEDO.PBIMEEEDCHA))
		{
			return false;
		}
		if (!object.Equals(LMHMCNPMADK, FAGMGGJEEDO.LMHMCNPMADK))
		{
			return false;
		}
		if (!object.Equals(KKEELIGIJPO, FAGMGGJEEDO.KKEELIGIJPO))
		{
			return false;
		}
		if (!object.Equals(KKMJLODBBOB, FAGMGGJEEDO.KKMJLODBBOB))
		{
			return false;
		}
		if (!object.Equals(IFCCOKEFNAG, FAGMGGJEEDO.IFCCOKEFNAG))
		{
			return false;
		}
		if (!object.Equals(FCKKBOINIOP, FAGMGGJEEDO.FCKKBOINIOP))
		{
			return false;
		}
		if (!object.Equals(JDILOPKJDHL, FAGMGGJEEDO.JDILOPKJDHL))
		{
			return false;
		}
		if (!object.Equals(BELEFPJOCJF, FAGMGGJEEDO.BELEFPJOCJF))
		{
			return false;
		}
		if (!object.Equals(AODOGEMNMFK, FAGMGGJEEDO.AODOGEMNMFK))
		{
			return false;
		}
		if (!object.Equals(KGKEKAKEKHM, FAGMGGJEEDO.KGKEKAKEKHM))
		{
			return false;
		}
		if (!object.Equals(IHFPEGAAGED, FAGMGGJEEDO.IHFPEGAAGED))
		{
			return false;
		}
		if (!object.Equals(GLHDCKDIPJJ, FAGMGGJEEDO.GLHDCKDIPJJ))
		{
			return false;
		}
		if (!object.Equals(DLGLKHFHLJO, FAGMGGJEEDO.DLGLKHFHLJO))
		{
			return false;
		}
		if (!object.Equals(JGNFOPCBECI, FAGMGGJEEDO.JGNFOPCBECI))
		{
			return false;
		}
		if (!object.Equals(FILHJEIMHGE, FAGMGGJEEDO.FILHJEIMHGE))
		{
			return false;
		}
		if (!object.Equals(NGPDFCECECF, FAGMGGJEEDO.NGPDFCECECF))
		{
			return false;
		}
		if (!object.Equals(APFNGDPEJFJ, FAGMGGJEEDO.APFNGDPEJFJ))
		{
			return false;
		}
		if (!object.Equals(DCDPMDMOGLM, FAGMGGJEEDO.DCDPMDMOGLM))
		{
			return false;
		}
		if (!object.Equals(NHJHAFDMDNP, FAGMGGJEEDO.NHJHAFDMDNP))
		{
			return false;
		}
		if (!object.Equals(JOHEOHPDMOG, FAGMGGJEEDO.JOHEOHPDMOG))
		{
			return false;
		}
		if (!object.Equals(BCEMMMJNKEJ, FAGMGGJEEDO.BCEMMMJNKEJ))
		{
			return false;
		}
		if (!object.Equals(OGPIKEBJBFD, FAGMGGJEEDO.OGPIKEBJBFD))
		{
			return false;
		}
		if (!object.Equals(FFLIPBLADED, FAGMGGJEEDO.FFLIPBLADED))
		{
			return false;
		}
		if (!object.Equals(AIKMPPBFMJF, FAGMGGJEEDO.AIKMPPBFMJF))
		{
			return false;
		}
		if (!object.Equals(OKCBJAMANPO, FAGMGGJEEDO.OKCBJAMANPO))
		{
			return false;
		}
		if (!object.Equals(GJGGMGCEFGI, FAGMGGJEEDO.GJGGMGCEFGI))
		{
			return false;
		}
		if (!object.Equals(MIMCFMJPPIG, FAGMGGJEEDO.MIMCFMJPPIG))
		{
			return false;
		}
		if (!object.Equals(LLCKFMFFNGM, FAGMGGJEEDO.LLCKFMFFNGM))
		{
			return false;
		}
		if (!object.Equals(OHFLAJLFKDI, FAGMGGJEEDO.OHFLAJLFKDI))
		{
			return false;
		}
		if (!object.Equals(LKHAKNKPECL, FAGMGGJEEDO.LKHAKNKPECL))
		{
			return false;
		}
		if (!object.Equals(FIAJIACBIHN, FAGMGGJEEDO.FIAJIACBIHN))
		{
			return false;
		}
		if (!object.Equals(MHJBNDGPMGD, FAGMGGJEEDO.MHJBNDGPMGD))
		{
			return false;
		}
		if (!object.Equals(PGIGCEHDELD, FAGMGGJEEDO.PGIGCEHDELD))
		{
			return false;
		}
		if (!object.Equals(PBDPDBPJFFL, FAGMGGJEEDO.PBDPDBPJFFL))
		{
			return false;
		}
		if (!object.Equals(JDKJJANLPGP, FAGMGGJEEDO.JDKJJANLPGP))
		{
			return false;
		}
		if (!object.Equals(AGCAKMBFAJD, FAGMGGJEEDO.AGCAKMBFAJD))
		{
			return false;
		}
		if (!object.Equals(NDPLMEHMLAC, FAGMGGJEEDO.NDPLMEHMLAC))
		{
			return false;
		}
		if (!object.Equals(DIGBOEEDPPP, FAGMGGJEEDO.DIGBOEEDPPP))
		{
			return false;
		}
		if (!object.Equals(BIHAMKIFJEP, FAGMGGJEEDO.BIHAMKIFJEP))
		{
			return false;
		}
		if (!object.Equals(JONLLGHJJKO, FAGMGGJEEDO.JONLLGHJJKO))
		{
			return false;
		}
		if (!object.Equals(EPOPLLLCCMH, FAGMGGJEEDO.EPOPLLLCCMH))
		{
			return false;
		}
		if (!object.Equals(KMLFCCBBMIB, FAGMGGJEEDO.KMLFCCBBMIB))
		{
			return false;
		}
		if (!object.Equals(GIPAKFMOIBN, FAGMGGJEEDO.GIPAKFMOIBN))
		{
			return false;
		}
		if (!object.Equals(FBDGFIMCOKI, FAGMGGJEEDO.FBDGFIMCOKI))
		{
			return false;
		}
		if (!object.Equals(MIDFNJPDADP, FAGMGGJEEDO.MIDFNJPDADP))
		{
			return false;
		}
		if (!object.Equals(NEBBJMHMBBL, FAGMGGJEEDO.NEBBJMHMBBL))
		{
			return false;
		}
		if (!object.Equals(EGCBLCGHLPE, FAGMGGJEEDO.EGCBLCGHLPE))
		{
			return false;
		}
		if (!object.Equals(INNMFCICDFO, FAGMGGJEEDO.INNMFCICDFO))
		{
			return false;
		}
		if (!object.Equals(MMMHEGIBLKE, FAGMGGJEEDO.MMMHEGIBLKE))
		{
			return false;
		}
		if (!object.Equals(LJILEFJGNPG, FAGMGGJEEDO.LJILEFJGNPG))
		{
			return false;
		}
		if (!object.Equals(DJFOLOANCCL, FAGMGGJEEDO.DJFOLOANCCL))
		{
			return false;
		}
		if (!object.Equals(NFOMJJBJMBO, FAGMGGJEEDO.NFOMJJBJMBO))
		{
			return false;
		}
		if (!object.Equals(DJJDOALBHEO, FAGMGGJEEDO.DJJDOALBHEO))
		{
			return false;
		}
		if (!object.Equals(OHCGHHAIJKB, FAGMGGJEEDO.OHCGHHAIJKB))
		{
			return false;
		}
		if (!object.Equals(MJAHENEDNJC, FAGMGGJEEDO.MJAHENEDNJC))
		{
			return false;
		}
		if (!object.Equals(MFIDHOHJAJA, FAGMGGJEEDO.MFIDHOHJAJA))
		{
			return false;
		}
		if (!object.Equals(MCNDDEMGJCH, FAGMGGJEEDO.MCNDDEMGJCH))
		{
			return false;
		}
		if (!object.Equals(CAAALGNLMLB, FAGMGGJEEDO.CAAALGNLMLB))
		{
			return false;
		}
		if (!object.Equals(IBLILGHPDEP, FAGMGGJEEDO.IBLILGHPDEP))
		{
			return false;
		}
		if (!object.Equals(JAHMCNIMFEC, FAGMGGJEEDO.JAHMCNIMFEC))
		{
			return false;
		}
		if (!object.Equals(NMCEEEJBICF, FAGMGGJEEDO.NMCEEEJBICF))
		{
			return false;
		}
		if (!object.Equals(GBIINGKCOFN, FAGMGGJEEDO.GBIINGKCOFN))
		{
			return false;
		}
		if (!object.Equals(NEDMGELLDCK, FAGMGGJEEDO.NEDMGELLDCK))
		{
			return false;
		}
		if (!object.Equals(EPFEONKOAHP, FAGMGGJEEDO.EPFEONKOAHP))
		{
			return false;
		}
		if (!object.Equals(IHMPPMMDECE, FAGMGGJEEDO.IHMPPMMDECE))
		{
			return false;
		}
		if (!object.Equals(IBFDIGGDPDH, FAGMGGJEEDO.IBFDIGGDPDH))
		{
			return false;
		}
		if (!object.Equals(PEOAKHBNJIE, FAGMGGJEEDO.PEOAKHBNJIE))
		{
			return false;
		}
		if (!object.Equals(JPPNEAJKICH, FAGMGGJEEDO.JPPNEAJKICH))
		{
			return false;
		}
		if (!object.Equals(EPCPCCMEJHD, FAGMGGJEEDO.EPCPCCMEJHD))
		{
			return false;
		}
		if (!object.Equals(OHDPOGGLJFJ, FAGMGGJEEDO.OHDPOGGLJFJ))
		{
			return false;
		}
		if (!object.Equals(JMFCGEDFALE, FAGMGGJEEDO.JMFCGEDFALE))
		{
			return false;
		}
		if (!object.Equals(PIHFINPKALH, FAGMGGJEEDO.PIHFINPKALH))
		{
			return false;
		}
		if (!object.Equals(DLFHHHNGIDP, FAGMGGJEEDO.DLFHHHNGIDP))
		{
			return false;
		}
		if (!object.Equals(GPBIKIDFIDN, FAGMGGJEEDO.GPBIKIDFIDN))
		{
			return false;
		}
		if (!object.Equals(HNCEEJOLKGE, FAGMGGJEEDO.HNCEEJOLKGE))
		{
			return false;
		}
		if (!object.Equals(EFMIADPPHOO, FAGMGGJEEDO.EFMIADPPHOO))
		{
			return false;
		}
		if (!object.Equals(CHCMLPJFHPB, FAGMGGJEEDO.CHCMLPJFHPB))
		{
			return false;
		}
		if (!object.Equals(BEAHFNBNBKN, FAGMGGJEEDO.BEAHFNBNBKN))
		{
			return false;
		}
		if (!object.Equals(MCJAKGJKPIH, FAGMGGJEEDO.MCJAKGJKPIH))
		{
			return false;
		}
		if (!object.Equals(EHPABGFJOEI, FAGMGGJEEDO.EHPABGFJOEI))
		{
			return false;
		}
		if (!object.Equals(IGMFEBAADAB, FAGMGGJEEDO.IGMFEBAADAB))
		{
			return false;
		}
		if (!object.Equals(BCJIADLDBCI, FAGMGGJEEDO.BCJIADLDBCI))
		{
			return false;
		}
		if (!object.Equals(GNDFOGBNEPB, FAGMGGJEEDO.GNDFOGBNEPB))
		{
			return false;
		}
		if (!object.Equals(JIDOLBNNNMM, FAGMGGJEEDO.JIDOLBNNNMM))
		{
			return false;
		}
		if (!object.Equals(JBJBEKIEDJH, FAGMGGJEEDO.JBJBEKIEDJH))
		{
			return false;
		}
		if (!object.Equals(JIJAOKCFEFJ, FAGMGGJEEDO.JIJAOKCFEFJ))
		{
			return false;
		}
		if (!object.Equals(NOLGLDDLALG, FAGMGGJEEDO.NOLGLDDLALG))
		{
			return false;
		}
		if (!object.Equals(MBLDIGHGMCI, FAGMGGJEEDO.MBLDIGHGMCI))
		{
			return false;
		}
		if (!object.Equals(ONGEBCADJOD, FAGMGGJEEDO.ONGEBCADJOD))
		{
			return false;
		}
		if (!object.Equals(EHILNCGOCKF, FAGMGGJEEDO.EHILNCGOCKF))
		{
			return false;
		}
		if (!object.Equals(KDLDBKOMNHF, FAGMGGJEEDO.KDLDBKOMNHF))
		{
			return false;
		}
		if (!object.Equals(CMLNGAJBDIJ, FAGMGGJEEDO.CMLNGAJBDIJ))
		{
			return false;
		}
		if (!object.Equals(KKHHHMBENCI, FAGMGGJEEDO.KKHHHMBENCI))
		{
			return false;
		}
		if (IHBCKEAHHBA != FAGMGGJEEDO.IHBCKEAHHBA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				MGDDGOKJCKG = NJLELAOLJLP.ReadInt64();
				break;
			case 24u:
				NBFEJEJDCML = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				DEAJBJJMFKF = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				BLKHGBEKNIH = NJLELAOLJLP.ReadUInt64();
				break;
			case 802u:
			{
				NFLOIINEBLO nFLOIINEBLO = new NFLOIINEBLO();
				if (AHBLBCPDILL == GHIGNECLBBB.UserLoginStatus)
				{
					nFLOIINEBLO.MergeFrom(FLDCKFKBDNB);
				}
				NJLELAOLJLP.ReadMessage(nFLOIINEBLO);
				FLDCKFKBDNB = nFLOIINEBLO;
				break;
			}
			case 810u:
			{
				NILKGGPDICH nILKGGPDICH = new NILKGGPDICH();
				if (AHBLBCPDILL == GHIGNECLBBB.UserLevel)
				{
					nILKGGPDICH.MergeFrom(DFKDPJAPBHI);
				}
				NJLELAOLJLP.ReadMessage(nILKGGPDICH);
				DFKDPJAPBHI = nILKGGPDICH;
				break;
			}
			case 818u:
			{
				NIKBICBFEGP nIKBICBFEGP = new NIKBICBFEGP();
				if (AHBLBCPDILL == GHIGNECLBBB.ItemInfo)
				{
					nIKBICBFEGP.MergeFrom(PJEAHINODBL);
				}
				NJLELAOLJLP.ReadMessage(nIKBICBFEGP);
				PJEAHINODBL = nIKBICBFEGP;
				break;
			}
			case 826u:
			{
				KKNFMINMJOG kKNFMINMJOG = new KKNFMINMJOG();
				if (AHBLBCPDILL == GHIGNECLBBB.Tutorial)
				{
					kKNFMINMJOG.MergeFrom(AIKNNEHDGEG);
				}
				NJLELAOLJLP.ReadMessage(kKNFMINMJOG);
				AIKNNEHDGEG = kKNFMINMJOG;
				break;
			}
			case 1602u:
			{
				DBHFEAMBCPG dBHFEAMBCPG = new DBHFEAMBCPG();
				if (AHBLBCPDILL == GHIGNECLBBB.GunInfo)
				{
					dBHFEAMBCPG.MergeFrom(PFHOELLBLBF);
				}
				NJLELAOLJLP.ReadMessage(dBHFEAMBCPG);
				PFHOELLBLBF = dBHFEAMBCPG;
				break;
			}
			case 1610u:
			{
				LCAAHPPIOEB lCAAHPPIOEB = new LCAAHPPIOEB();
				if (AHBLBCPDILL == GHIGNECLBBB.GunEquipInfo)
				{
					lCAAHPPIOEB.MergeFrom(DGKLDKPHANE);
				}
				NJLELAOLJLP.ReadMessage(lCAAHPPIOEB);
				DGKLDKPHANE = lCAAHPPIOEB;
				break;
			}
			case 1618u:
			{
				NBIFAGBNPND nBIFAGBNPND = new NBIFAGBNPND();
				if (AHBLBCPDILL == GHIGNECLBBB.GunWeaponInfo)
				{
					nBIFAGBNPND.MergeFrom(PIEPEAEGMFP);
				}
				NJLELAOLJLP.ReadMessage(nBIFAGBNPND);
				PIEPEAEGMFP = nBIFAGBNPND;
				break;
			}
			case 1626u:
			{
				LICLPHCJIFO lICLPHCJIFO = new LICLPHCJIFO();
				if (AHBLBCPDILL == GHIGNECLBBB.GunWeaponPartInfo)
				{
					lICLPHCJIFO.MergeFrom(OIJJLKDMAFH);
				}
				NJLELAOLJLP.ReadMessage(lICLPHCJIFO);
				OIJJLKDMAFH = lICLPHCJIFO;
				break;
			}
			case 1634u:
			{
				IHDLDMMLMHN iHDLDMMLMHN = new IHDLDMMLMHN();
				if (AHBLBCPDILL == GHIGNECLBBB.UavInfo)
				{
					iHDLDMMLMHN.MergeFrom(CGNDEOCPECI);
				}
				NJLELAOLJLP.ReadMessage(iHDLDMMLMHN);
				CGNDEOCPECI = iHDLDMMLMHN;
				break;
			}
			case 1642u:
			{
				EPFLFBHLLDC ePFLFBHLLDC = new EPFLFBHLLDC();
				if (AHBLBCPDILL == GHIGNECLBBB.UavArmInfo)
				{
					ePFLFBHLLDC.MergeFrom(GJFFPDKLADE);
				}
				NJLELAOLJLP.ReadMessage(ePFLFBHLLDC);
				GJFFPDKLADE = ePFLFBHLLDC;
				break;
			}
			case 3202u:
			{
				HJHCAIOOELM hJHCAIOOELM = new HJHCAIOOELM();
				if (AHBLBCPDILL == GHIGNECLBBB.StageRecord)
				{
					hJHCAIOOELM.MergeFrom(MEFJMGAHFDG);
				}
				NJLELAOLJLP.ReadMessage(hJHCAIOOELM);
				MEFJMGAHFDG = hJHCAIOOELM;
				break;
			}
			case 3210u:
			{
				CHFJBIJCNLM cHFJBIJCNLM = new CHFJBIJCNLM();
				if (AHBLBCPDILL == GHIGNECLBBB.RankingInfo)
				{
					cHFJBIJCNLM.MergeFrom(AALDMCDNJHA);
				}
				NJLELAOLJLP.ReadMessage(cHFJBIJCNLM);
				AALDMCDNJHA = cHFJBIJCNLM;
				break;
			}
			case 3218u:
			{
				CJNBPAHOFBC cJNBPAHOFBC = new CJNBPAHOFBC();
				if (AHBLBCPDILL == GHIGNECLBBB.CommonClientData)
				{
					cJNBPAHOFBC.MergeFrom(GIJGNGNLHFA);
				}
				NJLELAOLJLP.ReadMessage(cJNBPAHOFBC);
				GIJGNGNLHFA = cJNBPAHOFBC;
				break;
			}
			case 3226u:
			{
				AACOIFFIILL aACOIFFIILL = new AACOIFFIILL();
				if (AHBLBCPDILL == GHIGNECLBBB.DailyReward)
				{
					aACOIFFIILL.MergeFrom(LGNJLFGFLFM);
				}
				NJLELAOLJLP.ReadMessage(aACOIFFIILL);
				LGNJLFGFLFM = aACOIFFIILL;
				break;
			}
			case 3234u:
			{
				MLEPJLMNBJJ mLEPJLMNBJJ = new MLEPJLMNBJJ();
				if (AHBLBCPDILL == GHIGNECLBBB.GuideQuest)
				{
					mLEPJLMNBJJ.MergeFrom(EJKJGEBJFME);
				}
				NJLELAOLJLP.ReadMessage(mLEPJLMNBJJ);
				EJKJGEBJFME = mLEPJLMNBJJ;
				break;
			}
			case 3242u:
			{
				DBFOKKPHFAL dBFOKKPHFAL = new DBFOKKPHFAL();
				if (AHBLBCPDILL == GHIGNECLBBB.AchievementInfo)
				{
					dBFOKKPHFAL.MergeFrom(FKEEFAPCCMK);
				}
				NJLELAOLJLP.ReadMessage(dBFOKKPHFAL);
				FKEEFAPCCMK = dBFOKKPHFAL;
				break;
			}
			case 3250u:
			{
				OFEMLGHCIGK oFEMLGHCIGK = new OFEMLGHCIGK();
				if (AHBLBCPDILL == GHIGNECLBBB.AchievementTag)
				{
					oFEMLGHCIGK.MergeFrom(OCFGMBHFMNC);
				}
				NJLELAOLJLP.ReadMessage(oFEMLGHCIGK);
				OCFGMBHFMNC = oFEMLGHCIGK;
				break;
			}
			case 3258u:
			{
				MFJPAJCFKMP mFJPAJCFKMP = new MFJPAJCFKMP();
				if (AHBLBCPDILL == GHIGNECLBBB.CommonQuest)
				{
					mFJPAJCFKMP.MergeFrom(DBHDHOIBJME);
				}
				NJLELAOLJLP.ReadMessage(mFJPAJCFKMP);
				DBHDHOIBJME = mFJPAJCFKMP;
				break;
			}
			case 3266u:
			{
				DJELBIPJLPJ dJELBIPJLPJ = new DJELBIPJLPJ();
				if (AHBLBCPDILL == GHIGNECLBBB.CommonQuestPhase)
				{
					dJELBIPJLPJ.MergeFrom(KJBKDFHGFJC);
				}
				NJLELAOLJLP.ReadMessage(dJELBIPJLPJ);
				KJBKDFHGFJC = dJELBIPJLPJ;
				break;
			}
			case 4002u:
			{
				KNBKMMNDPLH kNBKMMNDPLH = new KNBKMMNDPLH();
				if (AHBLBCPDILL == GHIGNECLBBB.StoreRecord)
				{
					kNBKMMNDPLH.MergeFrom(OBKFBOLKNKH);
				}
				NJLELAOLJLP.ReadMessage(kNBKMMNDPLH);
				OBKFBOLKNKH = kNBKMMNDPLH;
				break;
			}
			case 4010u:
			{
				HFHOLAIEAIJ hFHOLAIEAIJ = new HFHOLAIEAIJ();
				if (AHBLBCPDILL == GHIGNECLBBB.StoreRefresh)
				{
					hFHOLAIEAIJ.MergeFrom(BJMPIBMLOCE);
				}
				NJLELAOLJLP.ReadMessage(hFHOLAIEAIJ);
				BJMPIBMLOCE = hFHOLAIEAIJ;
				break;
			}
			case 4018u:
			{
				MOOIKLHJGBI mOOIKLHJGBI = new MOOIKLHJGBI();
				if (AHBLBCPDILL == GHIGNECLBBB.BlackMarketRecord)
				{
					mOOIKLHJGBI.MergeFrom(PIKHGLHDNJP);
				}
				NJLELAOLJLP.ReadMessage(mOOIKLHJGBI);
				PIKHGLHDNJP = mOOIKLHJGBI;
				break;
			}
			case 4026u:
			{
				MGEJBKEPDDG mGEJBKEPDDG = new MGEJBKEPDDG();
				if (AHBLBCPDILL == GHIGNECLBBB.Purchase)
				{
					mGEJBKEPDDG.MergeFrom(FACAPLJJGKO);
				}
				NJLELAOLJLP.ReadMessage(mGEJBKEPDDG);
				FACAPLJJGKO = mGEJBKEPDDG;
				break;
			}
			case 4034u:
			{
				PNGFGNKEPAF pNGFGNKEPAF = new PNGFGNKEPAF();
				if (AHBLBCPDILL == GHIGNECLBBB.BpExpLevel)
				{
					pNGFGNKEPAF.MergeFrom(LGLOPDAHNAD);
				}
				NJLELAOLJLP.ReadMessage(pNGFGNKEPAF);
				LGLOPDAHNAD = pNGFGNKEPAF;
				break;
			}
			case 4802u:
			{
				CNMFMJMLNDL cNMFMJMLNDL = new CNMFMJMLNDL();
				if (AHBLBCPDILL == GHIGNECLBBB.GachaRecord)
				{
					cNMFMJMLNDL.MergeFrom(KCLMINFNOLL);
				}
				NJLELAOLJLP.ReadMessage(cNMFMJMLNDL);
				KCLMINFNOLL = cNMFMJMLNDL;
				break;
			}
			case 4810u:
			{
				ABPMODFNFHI aBPMODFNFHI = new ABPMODFNFHI();
				if (AHBLBCPDILL == GHIGNECLBBB.GunGetExp)
				{
					aBPMODFNFHI.MergeFrom(JMMGFJGMHOA);
				}
				NJLELAOLJLP.ReadMessage(aBPMODFNFHI);
				JMMGFJGMHOA = aBPMODFNFHI;
				break;
			}
			case 4818u:
			{
				DCFDCADKEDI dCFDCADKEDI = new DCFDCADKEDI();
				if (AHBLBCPDILL == GHIGNECLBBB.WeaponGetExp)
				{
					dCFDCADKEDI.MergeFrom(AAKGPKOPEOK);
				}
				NJLELAOLJLP.ReadMessage(dCFDCADKEDI);
				AAKGPKOPEOK = dCFDCADKEDI;
				break;
			}
			case 4826u:
			{
				DFLEHOOHNLI dFLEHOOHNLI = new DFLEHOOHNLI();
				if (AHBLBCPDILL == GHIGNECLBBB.Mail)
				{
					dFLEHOOHNLI.MergeFrom(PPENAMBEDPK);
				}
				NJLELAOLJLP.ReadMessage(dFLEHOOHNLI);
				PPENAMBEDPK = dFLEHOOHNLI;
				break;
			}
			case 4834u:
			{
				KKHEIOKOLFI kKHEIOKOLFI = new KKHEIOKOLFI();
				if (AHBLBCPDILL == GHIGNECLBBB.CommanderSex)
				{
					kKHEIOKOLFI.MergeFrom(NJCCJKFNPJP);
				}
				NJLELAOLJLP.ReadMessage(kKHEIOKOLFI);
				NJCCJKFNPJP = kKHEIOKOLFI;
				break;
			}
			case 4842u:
			{
				BJEKJOKCGGJ bJEKJOKCGGJ = new BJEKJOKCGGJ();
				if (AHBLBCPDILL == GHIGNECLBBB.ItemChange)
				{
					bJEKJOKCGGJ.MergeFrom(EIMNLGKDEHF);
				}
				NJLELAOLJLP.ReadMessage(bJEKJOKCGGJ);
				EIMNLGKDEHF = bJEKJOKCGGJ;
				break;
			}
			case 4850u:
			{
				KMNLHIIFECO kMNLHIIFECO = new KMNLHIIFECO();
				if (AHBLBCPDILL == GHIGNECLBBB.Login)
				{
					kMNLHIIFECO.MergeFrom(KCLFOJFJNDA);
				}
				NJLELAOLJLP.ReadMessage(kMNLHIIFECO);
				KCLFOJFJNDA = kMNLHIIFECO;
				break;
			}
			case 4858u:
			{
				DDCMGCAKIFD dDCMGCAKIFD = new DDCMGCAKIFD();
				if (AHBLBCPDILL == GHIGNECLBBB.Friend)
				{
					dDCMGCAKIFD.MergeFrom(MAIGBCOPHLC);
				}
				NJLELAOLJLP.ReadMessage(dDCMGCAKIFD);
				MAIGBCOPHLC = dDCMGCAKIFD;
				break;
			}
			case 4866u:
			{
				EKBAKAELGJB eKBAKAELGJB = new EKBAKAELGJB();
				if (AHBLBCPDILL == GHIGNECLBBB.Rename)
				{
					eKBAKAELGJB.MergeFrom(BBIDJKAPJKA);
				}
				NJLELAOLJLP.ReadMessage(eKBAKAELGJB);
				BBIDJKAPJKA = eKBAKAELGJB;
				break;
			}
			case 4874u:
			{
				NPFNOAJMOMD nPFNOAJMOMD = new NPFNOAJMOMD();
				if (AHBLBCPDILL == GHIGNECLBBB.HeadDress)
				{
					nPFNOAJMOMD.MergeFrom(GMAALOOHKAF);
				}
				NJLELAOLJLP.ReadMessage(nPFNOAJMOMD);
				GMAALOOHKAF = nPFNOAJMOMD;
				break;
			}
			case 4882u:
			{
				LEDCBKLDDIH lEDCBKLDDIH = new LEDCBKLDDIH();
				if (AHBLBCPDILL == GHIGNECLBBB.Motto)
				{
					lEDCBKLDDIH.MergeFrom(PNLCKGNMCCD);
				}
				NJLELAOLJLP.ReadMessage(lEDCBKLDDIH);
				PNLCKGNMCCD = lEDCBKLDDIH;
				break;
			}
			case 4890u:
			{
				FLAGOJOCOCP fLAGOJOCOCP = new FLAGOJOCOCP();
				if (AHBLBCPDILL == GHIGNECLBBB.GunBreak)
				{
					fLAGOJOCOCP.MergeFrom(HMPPGDOBFGL);
				}
				NJLELAOLJLP.ReadMessage(fLAGOJOCOCP);
				HMPPGDOBFGL = fLAGOJOCOCP;
				break;
			}
			case 4898u:
			{
				CDDDMDEJKLD cDDDMDEJKLD = new CDDDMDEJKLD();
				if (AHBLBCPDILL == GHIGNECLBBB.GunGrade)
				{
					cDDDMDEJKLD.MergeFrom(EEFPHMEGNJB);
				}
				NJLELAOLJLP.ReadMessage(cDDDMDEJKLD);
				EEFPHMEGNJB = cDDDMDEJKLD;
				break;
			}
			case 4906u:
			{
				FBJDGLBPBAC fBJDGLBPBAC = new FBJDGLBPBAC();
				if (AHBLBCPDILL == GHIGNECLBBB.GunTalent)
				{
					fBJDGLBPBAC.MergeFrom(EBCAJHPKGOP);
				}
				NJLELAOLJLP.ReadMessage(fBJDGLBPBAC);
				EBCAJHPKGOP = fBJDGLBPBAC;
				break;
			}
			case 4914u:
			{
				GCGDBOBDPME gCGDBOBDPME = new GCGDBOBDPME();
				if (AHBLBCPDILL == GHIGNECLBBB.GunFinalTalent)
				{
					gCGDBOBDPME.MergeFrom(DMEKEJABBLP);
				}
				NJLELAOLJLP.ReadMessage(gCGDBOBDPME);
				DMEKEJABBLP = gCGDBOBDPME;
				break;
			}
			case 4922u:
			{
				OCMJBICKEDE oCMJBICKEDE = new OCMJBICKEDE();
				if (AHBLBCPDILL == GHIGNECLBBB.GunKey)
				{
					oCMJBICKEDE.MergeFrom(IIPHPAHEKHG);
				}
				NJLELAOLJLP.ReadMessage(oCMJBICKEDE);
				IIPHPAHEKHG = oCMJBICKEDE;
				break;
			}
			case 4930u:
			{
				BIMNOJKJCFK bIMNOJKJCFK = new BIMNOJKJCFK();
				if (AHBLBCPDILL == GHIGNECLBBB.WeaponEquip)
				{
					bIMNOJKJCFK.MergeFrom(FPCMMALLFML);
				}
				NJLELAOLJLP.ReadMessage(bIMNOJKJCFK);
				FPCMMALLFML = bIMNOJKJCFK;
				break;
			}
			case 4938u:
			{
				HGCKALMLIMK hGCKALMLIMK = new HGCKALMLIMK();
				if (AHBLBCPDILL == GHIGNECLBBB.WeaponExpLevel)
				{
					hGCKALMLIMK.MergeFrom(KCOFEECMHKM);
				}
				NJLELAOLJLP.ReadMessage(hGCKALMLIMK);
				KCOFEECMHKM = hGCKALMLIMK;
				break;
			}
			case 4946u:
			{
				EJMOEFLLOFH eJMOEFLLOFH = new EJMOEFLLOFH();
				if (AHBLBCPDILL == GHIGNECLBBB.WeaponBreak)
				{
					eJMOEFLLOFH.MergeFrom(KIFPGKKEIHP);
				}
				NJLELAOLJLP.ReadMessage(eJMOEFLLOFH);
				KIFPGKKEIHP = eJMOEFLLOFH;
				break;
			}
			case 4954u:
			{
				OAJFPMPCEOM oAJFPMPCEOM = new OAJFPMPCEOM();
				if (AHBLBCPDILL == GHIGNECLBBB.WeaponPolarity)
				{
					oAJFPMPCEOM.MergeFrom(MDBMGANFBEJ);
				}
				NJLELAOLJLP.ReadMessage(oAJFPMPCEOM);
				MDBMGANFBEJ = oAJFPMPCEOM;
				break;
			}
			case 4962u:
			{
				MGNDBIPAODM mGNDBIPAODM = new MGNDBIPAODM();
				if (AHBLBCPDILL == GHIGNECLBBB.ModEquip)
				{
					mGNDBIPAODM.MergeFrom(LADCBNPGKFN);
				}
				NJLELAOLJLP.ReadMessage(mGNDBIPAODM);
				LADCBNPGKFN = mGNDBIPAODM;
				break;
			}
			case 4970u:
			{
				FLFFDKJFHML fLFFDKJFHML = new FLFFDKJFHML();
				if (AHBLBCPDILL == GHIGNECLBBB.ModExpLevel)
				{
					fLFFDKJFHML.MergeFrom(FAINKFCKOFF);
				}
				NJLELAOLJLP.ReadMessage(fLFFDKJFHML);
				FAINKFCKOFF = fLFFDKJFHML;
				break;
			}
			case 4978u:
			{
				PFDJJDMDPMK pFDJJDMDPMK = new PFDJJDMDPMK();
				if (AHBLBCPDILL == GHIGNECLBBB.ModPolarity)
				{
					pFDJJDMDPMK.MergeFrom(CMAOGEAKGCA);
				}
				NJLELAOLJLP.ReadMessage(pFDJJDMDPMK);
				CMAOGEAKGCA = pFDJJDMDPMK;
				break;
			}
			case 4986u:
			{
				KABICGDJDEB kABICGDJDEB = new KABICGDJDEB();
				if (AHBLBCPDILL == GHIGNECLBBB.PvpDefense)
				{
					kABICGDJDEB.MergeFrom(CFNGCNIOPKF);
				}
				NJLELAOLJLP.ReadMessage(kABICGDJDEB);
				CFNGCNIOPKF = kABICGDJDEB;
				break;
			}
			case 4994u:
			{
				LMJGLDDIGNI lMJGLDDIGNI = new LMJGLDDIGNI();
				if (AHBLBCPDILL == GHIGNECLBBB.ExpLevel)
				{
					lMJGLDDIGNI.MergeFrom(OLEOKGKHALH);
				}
				NJLELAOLJLP.ReadMessage(lMJGLDDIGNI);
				OLEOKGKHALH = lMJGLDDIGNI;
				break;
			}
			case 5002u:
			{
				NINGNBAELJK nINGNBAELJK = new NINGNBAELJK();
				if (AHBLBCPDILL == GHIGNECLBBB.GunChange)
				{
					nINGNBAELJK.MergeFrom(AKKCIILGNNK);
				}
				NJLELAOLJLP.ReadMessage(nINGNBAELJK);
				AKKCIILGNNK = nINGNBAELJK;
				break;
			}
			case 5010u:
			{
				KEKCFDHHPPO kEKCFDHHPPO = new KEKCFDHHPPO();
				if (AHBLBCPDILL == GHIGNECLBBB.WeaponChange)
				{
					kEKCFDHHPPO.MergeFrom(BJBAGFLFENN);
				}
				NJLELAOLJLP.ReadMessage(kEKCFDHHPPO);
				BJBAGFLFENN = kEKCFDHHPPO;
				break;
			}
			case 5018u:
			{
				APACEOALEPC aPACEOALEPC = new APACEOALEPC();
				if (AHBLBCPDILL == GHIGNECLBBB.PartChange)
				{
					aPACEOALEPC.MergeFrom(DMCHEKDDJBH);
				}
				NJLELAOLJLP.ReadMessage(aPACEOALEPC);
				DMCHEKDDJBH = aPACEOALEPC;
				break;
			}
			case 5026u:
			{
				GLEFDAOILOG gLEFDAOILOG = new GLEFDAOILOG();
				if (AHBLBCPDILL == GHIGNECLBBB.StageGun)
				{
					gLEFDAOILOG.MergeFrom(BOEOKPGPDNO);
				}
				NJLELAOLJLP.ReadMessage(gLEFDAOILOG);
				BOEOKPGPDNO = gLEFDAOILOG;
				break;
			}
			case 5034u:
			{
				JPEEDCKBEIE jPEEDCKBEIE = new JPEEDCKBEIE();
				if (AHBLBCPDILL == GHIGNECLBBB.DarkZone)
				{
					jPEEDCKBEIE.MergeFrom(OIEFCHGGDOL);
				}
				NJLELAOLJLP.ReadMessage(jPEEDCKBEIE);
				OIEFCHGGDOL = jPEEDCKBEIE;
				break;
			}
			case 5042u:
			{
				EIKCOBOJKIL eIKCOBOJKIL = new EIKCOBOJKIL();
				if (AHBLBCPDILL == GHIGNECLBBB.DarkZoneProduct)
				{
					eIKCOBOJKIL.MergeFrom(CIELHKCBKIP);
				}
				NJLELAOLJLP.ReadMessage(eIKCOBOJKIL);
				CIELHKCBKIP = eIKCOBOJKIL;
				break;
			}
			case 5050u:
			{
				NLEFNFEENLL nLEFNFEENLL = new NLEFNFEENLL();
				if (AHBLBCPDILL == GHIGNECLBBB.PvpBattle)
				{
					nLEFNFEENLL.MergeFrom(KIABPKIEMLP);
				}
				NJLELAOLJLP.ReadMessage(nLEFNFEENLL);
				KIABPKIEMLP = nLEFNFEENLL;
				break;
			}
			case 5058u:
			{
				FBCCDJPKNDN fBCCDJPKNDN = new FBCCDJPKNDN();
				if (AHBLBCPDILL == GHIGNECLBBB.ActivityQuest)
				{
					fBCCDJPKNDN.MergeFrom(HMLPFKJNCMC);
				}
				NJLELAOLJLP.ReadMessage(fBCCDJPKNDN);
				HMLPFKJNCMC = fBCCDJPKNDN;
				break;
			}
			case 5066u:
			{
				AAOIPOBLOAN aAOIPOBLOAN = new AAOIPOBLOAN();
				if (AHBLBCPDILL == GHIGNECLBBB.ActivityExchange)
				{
					aAOIPOBLOAN.MergeFrom(DKIHDHBOBKL);
				}
				NJLELAOLJLP.ReadMessage(aAOIPOBLOAN);
				DKIHDHBOBKL = aAOIPOBLOAN;
				break;
			}
			case 5074u:
			{
				EKDOALDAGJH eKDOALDAGJH = new EKDOALDAGJH();
				if (AHBLBCPDILL == GHIGNECLBBB.PackageOpen)
				{
					eKDOALDAGJH.MergeFrom(HPCNPJDFLHO);
				}
				NJLELAOLJLP.ReadMessage(eKDOALDAGJH);
				HPCNPJDFLHO = eKDOALDAGJH;
				break;
			}
			case 5082u:
			{
				INIKKMGNMDF iNIKKMGNMDF = new INIKKMGNMDF();
				if (AHBLBCPDILL == GHIGNECLBBB.PvpRefresh)
				{
					iNIKKMGNMDF.MergeFrom(BPEDCFOBCFE);
				}
				NJLELAOLJLP.ReadMessage(iNIKKMGNMDF);
				BPEDCFOBCFE = iNIKKMGNMDF;
				break;
			}
			case 5090u:
			{
				NPNDEPBKGOC nPNDEPBKGOC = new NPNDEPBKGOC();
				if (AHBLBCPDILL == GHIGNECLBBB.ThemeLotteryLog)
				{
					nPNDEPBKGOC.MergeFrom(NDMJHOACHNP);
				}
				NJLELAOLJLP.ReadMessage(nPNDEPBKGOC);
				NDMJHOACHNP = nPNDEPBKGOC;
				break;
			}
			case 5098u:
			{
				POFDMGPCKEO pOFDMGPCKEO = new POFDMGPCKEO();
				if (AHBLBCPDILL == GHIGNECLBBB.ThemeCruiseLog)
				{
					pOFDMGPCKEO.MergeFrom(OMIOHDEADBK);
				}
				NJLELAOLJLP.ReadMessage(pOFDMGPCKEO);
				OMIOHDEADBK = pOFDMGPCKEO;
				break;
			}
			case 5106u:
			{
				PBHHHGGPKEK pBHHHGGPKEK = new PBHHHGGPKEK();
				if (AHBLBCPDILL == GHIGNECLBBB.StageSweepLog)
				{
					pBHHHGGPKEK.MergeFrom(EGNGPHMIAMC);
				}
				NJLELAOLJLP.ReadMessage(pBHHHGGPKEK);
				EGNGPHMIAMC = pBHHHGGPKEK;
				break;
			}
			case 5114u:
			{
				MPPDIGJOIGN mPPDIGJOIGN = new MPPDIGJOIGN();
				if (AHBLBCPDILL == GHIGNECLBBB.InspirationActivateLog)
				{
					mPPDIGJOIGN.MergeFrom(OOPOAEHPLNJ);
				}
				NJLELAOLJLP.ReadMessage(mPPDIGJOIGN);
				OOPOAEHPLNJ = mPPDIGJOIGN;
				break;
			}
			case 5122u:
			{
				PHJCHGFGNGD pHJCHGFGNGD = new PHJCHGFGNGD();
				if (AHBLBCPDILL == GHIGNECLBBB.InspirationExchangeLog)
				{
					pHJCHGFGNGD.MergeFrom(CBFEIFLDKJB);
				}
				NJLELAOLJLP.ReadMessage(pHJCHGFGNGD);
				CBFEIFLDKJB = pHJCHGFGNGD;
				break;
			}
			case 5130u:
			{
				JPAKDNKGIEE jPAKDNKGIEE = new JPAKDNKGIEE();
				if (AHBLBCPDILL == GHIGNECLBBB.BackUserLog)
				{
					jPAKDNKGIEE.MergeFrom(NOGDKDOJOMB);
				}
				NJLELAOLJLP.ReadMessage(jPAKDNKGIEE);
				NOGDKDOJOMB = jPAKDNKGIEE;
				break;
			}
			case 5138u:
			{
				CGBLDNDAHLI cGBLDNDAHLI = new CGBLDNDAHLI();
				if (AHBLBCPDILL == GHIGNECLBBB.BingoRewardLog)
				{
					cGBLDNDAHLI.MergeFrom(GEMGBPKBNJC);
				}
				NJLELAOLJLP.ReadMessage(cGBLDNDAHLI);
				GEMGBPKBNJC = cGBLDNDAHLI;
				break;
			}
			case 5146u:
			{
				OGMBABDEFKM oGMBABDEFKM = new OGMBABDEFKM();
				if (AHBLBCPDILL == GHIGNECLBBB.SugarLevelLog)
				{
					oGMBABDEFKM.MergeFrom(OAFKOEOJHEE);
				}
				NJLELAOLJLP.ReadMessage(oGMBABDEFKM);
				OAFKOEOJHEE = oGMBABDEFKM;
				break;
			}
			case 5154u:
			{
				MNAMDGPCHOE mNAMDGPCHOE = new MNAMDGPCHOE();
				if (AHBLBCPDILL == GHIGNECLBBB.BingoLevelLog)
				{
					mNAMDGPCHOE.MergeFrom(GNKJNHGFIGL);
				}
				NJLELAOLJLP.ReadMessage(mNAMDGPCHOE);
				GNKJNHGFIGL = mNAMDGPCHOE;
				break;
			}
			case 5162u:
			{
				DBCCHIBFOLA dBCCHIBFOLA = new DBCCHIBFOLA();
				if (AHBLBCPDILL == GHIGNECLBBB.JumpMiniGamesLog)
				{
					dBCCHIBFOLA.MergeFrom(PIPGKJLFJCB);
				}
				NJLELAOLJLP.ReadMessage(dBCCHIBFOLA);
				PIPGKJLFJCB = dBCCHIBFOLA;
				break;
			}
			case 5170u:
			{
				OGCMBJCGGLB oGCMBJCGGLB = new OGCMBJCGGLB();
				if (AHBLBCPDILL == GHIGNECLBBB.DispatchLog)
				{
					oGCMBJCGGLB.MergeFrom(GGMPBCJPNLI);
				}
				NJLELAOLJLP.ReadMessage(oGCMBJCGGLB);
				GGMPBCJPNLI = oGCMBJCGGLB;
				break;
			}
			case 5178u:
			{
				APPPMAKCOID aPPPMAKCOID = new APPPMAKCOID();
				if (AHBLBCPDILL == GHIGNECLBBB.ControlFightEndingLog)
				{
					aPPPMAKCOID.MergeFrom(KBLJCNNMNLD);
				}
				NJLELAOLJLP.ReadMessage(aPPPMAKCOID);
				KBLJCNNMNLD = aPPPMAKCOID;
				break;
			}
			case 5186u:
			{
				LODOIBGMEDJ lODOIBGMEDJ = new LODOIBGMEDJ();
				if (AHBLBCPDILL == GHIGNECLBBB.StageResetLog)
				{
					lODOIBGMEDJ.MergeFrom(GNJAOEAMGEI);
				}
				NJLELAOLJLP.ReadMessage(lODOIBGMEDJ);
				GNJAOEAMGEI = lODOIBGMEDJ;
				break;
			}
			case 5194u:
			{
				JJFGNDGCFNK jJFGNDGCFNK = new JJFGNDGCFNK();
				if (AHBLBCPDILL == GHIGNECLBBB.TicketStageLog)
				{
					jJFGNDGCFNK.MergeFrom(BKKDPHAOLAK);
				}
				NJLELAOLJLP.ReadMessage(jJFGNDGCFNK);
				BKKDPHAOLAK = jJFGNDGCFNK;
				break;
			}
			case 5202u:
			{
				KFMNJGPCLMJ kFMNJGPCLMJ = new KFMNJGPCLMJ();
				if (AHBLBCPDILL == GHIGNECLBBB.CensorWordLog)
				{
					kFMNJGPCLMJ.MergeFrom(NGGKHKHHEJG);
				}
				NJLELAOLJLP.ReadMessage(kFMNJGPCLMJ);
				NGGKHKHHEJG = kFMNJGPCLMJ;
				break;
			}
			case 5210u:
			{
				DJDDKNAHEJK dJDDKNAHEJK = new DJDDKNAHEJK();
				if (AHBLBCPDILL == GHIGNECLBBB.GunSkinWearLog)
				{
					dJDDKNAHEJK.MergeFrom(FPBJIIIMABG);
				}
				NJLELAOLJLP.ReadMessage(dJDDKNAHEJK);
				FPBJIIIMABG = dJDDKNAHEJK;
				break;
			}
			case 5218u:
			{
				MPKPKDMMHHB mPKPKDMMHHB = new MPKPKDMMHHB();
				if (AHBLBCPDILL == GHIGNECLBBB.DarkZoneAchievementLog)
				{
					mPKPKDMMHHB.MergeFrom(EGECAJHGCCM);
				}
				NJLELAOLJLP.ReadMessage(mPKPKDMMHHB);
				EGECAJHGCCM = mPKPKDMMHHB;
				break;
			}
			case 5226u:
			{
				IOJHPIEFBFB iOJHPIEFBFB = new IOJHPIEFBFB();
				if (AHBLBCPDILL == GHIGNECLBBB.ItemProductLog)
				{
					iOJHPIEFBFB.MergeFrom(EINCFGLGAEA);
				}
				NJLELAOLJLP.ReadMessage(iOJHPIEFBFB);
				EINCFGLGAEA = iOJHPIEFBFB;
				break;
			}
			case 5234u:
			{
				IEPBKPHPPAL iEPBKPHPPAL = new IEPBKPHPPAL();
				if (AHBLBCPDILL == GHIGNECLBBB.RoomExpLevelLog)
				{
					iEPBKPHPPAL.MergeFrom(FPEECJOFJME);
				}
				NJLELAOLJLP.ReadMessage(iEPBKPHPPAL);
				FPEECJOFJME = iEPBKPHPPAL;
				break;
			}
			case 5242u:
			{
				ABHHJAFBFIA aBHHJAFBFIA = new ABHHJAFBFIA();
				if (AHBLBCPDILL == GHIGNECLBBB.GunIntimacyLog)
				{
					aBHHJAFBFIA.MergeFrom(EMFPKIBOOJM);
				}
				NJLELAOLJLP.ReadMessage(aBHHJAFBFIA);
				EMFPKIBOOJM = aBHHJAFBFIA;
				break;
			}
			case 5250u:
			{
				HIMPHJDOANO hIMPHJDOANO = new HIMPHJDOANO();
				if (AHBLBCPDILL == GHIGNECLBBB.FriendChatLog)
				{
					hIMPHJDOANO.MergeFrom(FHELCOOGKAF);
				}
				NJLELAOLJLP.ReadMessage(hIMPHJDOANO);
				FHELCOOGKAF = hIMPHJDOANO;
				break;
			}
			case 5258u:
			{
				JCPMEGBDDKD jCPMEGBDDKD = new JCPMEGBDDKD();
				if (AHBLBCPDILL == GHIGNECLBBB.DungeonExploreLog)
				{
					jCPMEGBDDKD.MergeFrom(CDKCJGJOGLE);
				}
				NJLELAOLJLP.ReadMessage(jCPMEGBDDKD);
				CDKCJGJOGLE = jCPMEGBDDKD;
				break;
			}
			case 5266u:
			{
				CDHPAKLMGBA cDHPAKLMGBA = new CDHPAKLMGBA();
				if (AHBLBCPDILL == GHIGNECLBBB.WeaponShowRoomLog)
				{
					cDHPAKLMGBA.MergeFrom(LEAJANOPFJH);
				}
				NJLELAOLJLP.ReadMessage(cDHPAKLMGBA);
				LEAJANOPFJH = cDHPAKLMGBA;
				break;
			}
			case 5274u:
			{
				MCHNCNIJIOL mCHNCNIJIOL = new MCHNCNIJIOL();
				if (AHBLBCPDILL == GHIGNECLBBB.MonopolyLog)
				{
					mCHNCNIJIOL.MergeFrom(LIMBKMJKLEI);
				}
				NJLELAOLJLP.ReadMessage(mCHNCNIJIOL);
				LIMBKMJKLEI = mCHNCNIJIOL;
				break;
			}
			case 5282u:
			{
				OJNPKPELNDC oJNPKPELNDC = new OJNPKPELNDC();
				if (AHBLBCPDILL == GHIGNECLBBB.ShootingMiniGamesLog)
				{
					oJNPKPELNDC.MergeFrom(EKJEGGMEEHD);
				}
				NJLELAOLJLP.ReadMessage(oJNPKPELNDC);
				EKJEGGMEEHD = oJNPKPELNDC;
				break;
			}
			case 5290u:
			{
				PMBHLJIKJDN pMBHLJIKJDN = new PMBHLJIKJDN();
				if (AHBLBCPDILL == GHIGNECLBBB.DarkzoneTalentLog)
				{
					pMBHLJIKJDN.MergeFrom(PIPPFOOAKHP);
				}
				NJLELAOLJLP.ReadMessage(pMBHLJIKJDN);
				PIPPFOOAKHP = pMBHLJIKJDN;
				break;
			}
			case 5298u:
			{
				JLBGPCILKJM jLBGPCILKJM = new JLBGPCILKJM();
				if (AHBLBCPDILL == GHIGNECLBBB.KittyCafeStaffLog)
				{
					jLBGPCILKJM.MergeFrom(DFEBOJKIDCM);
				}
				NJLELAOLJLP.ReadMessage(jLBGPCILKJM);
				DFEBOJKIDCM = jLBGPCILKJM;
				break;
			}
			case 5306u:
			{
				JIELLMGNHEH jIELLMGNHEH = new JIELLMGNHEH();
				if (AHBLBCPDILL == GHIGNECLBBB.GeneralLevelLog)
				{
					jIELLMGNHEH.MergeFrom(JDJOHIIPLIP);
				}
				NJLELAOLJLP.ReadMessage(jIELLMGNHEH);
				JDJOHIIPLIP = jIELLMGNHEH;
				break;
			}
			case 5314u:
			{
				LNMFAEBAMKH lNMFAEBAMKH = new LNMFAEBAMKH();
				if (AHBLBCPDILL == GHIGNECLBBB.BirthdayChangeLog)
				{
					lNMFAEBAMKH.MergeFrom(AMMFOGDCPDF);
				}
				NJLELAOLJLP.ReadMessage(lNMFAEBAMKH);
				AMMFOGDCPDF = lNMFAEBAMKH;
				break;
			}
			case 5322u:
			{
				BNPJLDOCCJJ bNPJLDOCCJJ = new BNPJLDOCCJJ();
				if (AHBLBCPDILL == GHIGNECLBBB.RogueEndingLog)
				{
					bNPJLDOCCJJ.MergeFrom(MCHPOGOMDGP);
				}
				NJLELAOLJLP.ReadMessage(bNPJLDOCCJJ);
				MCHPOGOMDGP = bNPJLDOCCJJ;
				break;
			}
			case 5330u:
			{
				NGHLLPOENDN nGHLLPOENDN = new NGHLLPOENDN();
				if (AHBLBCPDILL == GHIGNECLBBB.DarkzoneRoomQuestLog)
				{
					nGHLLPOENDN.MergeFrom(PFBMANBCCGL);
				}
				NJLELAOLJLP.ReadMessage(nGHLLPOENDN);
				PFBMANBCCGL = nGHLLPOENDN;
				break;
			}
			case 5338u:
			{
				HJLNKFMHKOC hJLNKFMHKOC = new HJLNKFMHKOC();
				if (AHBLBCPDILL == GHIGNECLBBB.GeneralMiniGamesLog)
				{
					hJLNKFMHKOC.MergeFrom(DDBAOBIPGMB);
				}
				NJLELAOLJLP.ReadMessage(hJLNKFMHKOC);
				DDBAOBIPGMB = hJLNKFMHKOC;
				break;
			}
			case 5346u:
			{
				INLPDNCKNJG iNLPDNCKNJG = new INLPDNCKNJG();
				if (AHBLBCPDILL == GHIGNECLBBB.TeamBuildLog)
				{
					iNLPDNCKNJG.MergeFrom(IJOMFAGKDOK);
				}
				NJLELAOLJLP.ReadMessage(iNLPDNCKNJG);
				IJOMFAGKDOK = iNLPDNCKNJG;
				break;
			}
			case 5354u:
			{
				HPOAGNFFDIO hPOAGNFFDIO = new HPOAGNFFDIO();
				if (AHBLBCPDILL == GHIGNECLBBB.HandMadeLog)
				{
					hPOAGNFFDIO.MergeFrom(EANNCBGHDDD);
				}
				NJLELAOLJLP.ReadMessage(hPOAGNFFDIO);
				EANNCBGHDDD = hPOAGNFFDIO;
				break;
			}
			case 5362u:
			{
				MGEIDGIGGKB mGEIDGIGGKB = new MGEIDGIGGKB();
				if (AHBLBCPDILL == GHIGNECLBBB.PartHighAdjustLog)
				{
					mGEIDGIGGKB.MergeFrom(DLNEOKAIBFO);
				}
				NJLELAOLJLP.ReadMessage(mGEIDGIGGKB);
				DLNEOKAIBFO = mGEIDGIGGKB;
				break;
			}
			case 5370u:
			{
				FEDMLNKMOJB fEDMLNKMOJB = new FEDMLNKMOJB();
				if (AHBLBCPDILL == GHIGNECLBBB.HandMadeScoreLog)
				{
					fEDMLNKMOJB.MergeFrom(CGENHHMPBOA);
				}
				NJLELAOLJLP.ReadMessage(fEDMLNKMOJB);
				CGENHHMPBOA = fEDMLNKMOJB;
				break;
			}
			case 5378u:
			{
				AKKMMFGOOBF aKKMMFGOOBF = new AKKMMFGOOBF();
				if (AHBLBCPDILL == GHIGNECLBBB.DisplaySettingGunsLog)
				{
					aKKMMFGOOBF.MergeFrom(KKLKOLIECIJ);
				}
				NJLELAOLJLP.ReadMessage(aKKMMFGOOBF);
				KKLKOLIECIJ = aKKMMFGOOBF;
				break;
			}
			case 5386u:
			{
				OGNAMCOIDNL oGNAMCOIDNL = new OGNAMCOIDNL();
				if (AHBLBCPDILL == GHIGNECLBBB.AssistantSettingGunsLog)
				{
					oGNAMCOIDNL.MergeFrom(IEJFGMCHPBH);
				}
				NJLELAOLJLP.ReadMessage(oGNAMCOIDNL);
				IEJFGMCHPBH = oGNAMCOIDNL;
				break;
			}
			case 5394u:
			{
				HOLDKMJDDLL hOLDKMJDDLL = new HOLDKMJDDLL();
				if (AHBLBCPDILL == GHIGNECLBBB.RemouldingChipWearLog)
				{
					hOLDKMJDDLL.MergeFrom(IEJNDBIGALN);
				}
				NJLELAOLJLP.ReadMessage(hOLDKMJDDLL);
				IEJNDBIGALN = hOLDKMJDDLL;
				break;
			}
			case 5402u:
			{
				LAOBOOBABBO lAOBOOBABBO = new LAOBOOBABBO();
				if (AHBLBCPDILL == GHIGNECLBBB.RemouldChipGrowthLog)
				{
					lAOBOOBABBO.MergeFrom(LIBKLBOCILG);
				}
				NJLELAOLJLP.ReadMessage(lAOBOOBABBO);
				LIBKLBOCILG = lAOBOOBABBO;
				break;
			}
			case 5410u:
			{
				FHOFCLPAMEL fHOFCLPAMEL = new FHOFCLPAMEL();
				if (AHBLBCPDILL == GHIGNECLBBB.MotorMiniGamesLog)
				{
					fHOFCLPAMEL.MergeFrom(AMIHKNOGHHE);
				}
				NJLELAOLJLP.ReadMessage(fHOFCLPAMEL);
				AMIHKNOGHHE = fHOFCLPAMEL;
				break;
			}
			case 5418u:
			{
				FKDFKPGGGPE fKDFKPGGGPE = new FKDFKPGGGPE();
				if (AHBLBCPDILL == GHIGNECLBBB.GeneralTalentLog)
				{
					fKDFKPGGGPE.MergeFrom(CCCFKLFGDNG);
				}
				NJLELAOLJLP.ReadMessage(fKDFKPGGGPE);
				CCCFKLFGDNG = fKDFKPGGGPE;
				break;
			}
			case 5426u:
			{
				CDDLLGKFFKD cDDLLGKFFKD = new CDDLLGKFFKD();
				if (AHBLBCPDILL == GHIGNECLBBB.DarkzoneGeneralProgressLog)
				{
					cDDLLGKFFKD.MergeFrom(MJOPEMLDPOP);
				}
				NJLELAOLJLP.ReadMessage(cDDLLGKFFKD);
				MJOPEMLDPOP = cDDLLGKFFKD;
				break;
			}
			case 5434u:
			{
				IEHCENCPIGJ iEHCENCPIGJ = new IEHCENCPIGJ();
				if (AHBLBCPDILL == GHIGNECLBBB.GeneralButtonOperateLog)
				{
					iEHCENCPIGJ.MergeFrom(CHKPOMBHHKD);
				}
				NJLELAOLJLP.ReadMessage(iEHCENCPIGJ);
				CHKPOMBHHKD = iEHCENCPIGJ;
				break;
			}
			case 5442u:
			{
				AKBIGNEEBLI aKBIGNEEBLI = new AKBIGNEEBLI();
				if (AHBLBCPDILL == GHIGNECLBBB.GuildChatLog)
				{
					aKBIGNEEBLI.MergeFrom(IOLDELHIKFE);
				}
				NJLELAOLJLP.ReadMessage(aKBIGNEEBLI);
				IOLDELHIKFE = aKBIGNEEBLI;
				break;
			}
			case 5450u:
			{
				HNOJPBENBON hNOJPBENBON = new HNOJPBENBON();
				if (AHBLBCPDILL == GHIGNECLBBB.FriendBlessLog)
				{
					hNOJPBENBON.MergeFrom(PBIMEEEDCHA);
				}
				NJLELAOLJLP.ReadMessage(hNOJPBENBON);
				PBIMEEEDCHA = hNOJPBENBON;
				break;
			}
			case 5458u:
			{
				EHKCCFPANEI eHKCCFPANEI = new EHKCCFPANEI();
				if (AHBLBCPDILL == GHIGNECLBBB.WorldBossVoteLog)
				{
					eHKCCFPANEI.MergeFrom(LMHMCNPMADK);
				}
				NJLELAOLJLP.ReadMessage(eHKCCFPANEI);
				LMHMCNPMADK = eHKCCFPANEI;
				break;
			}
			case 5466u:
			{
				GEGLHJAMGBL gEGLHJAMGBL = new GEGLHJAMGBL();
				if (AHBLBCPDILL == GHIGNECLBBB.KittyCafeStaffOptLog)
				{
					gEGLHJAMGBL.MergeFrom(KKEELIGIJPO);
				}
				NJLELAOLJLP.ReadMessage(gEGLHJAMGBL);
				KKEELIGIJPO = gEGLHJAMGBL;
				break;
			}
			case 5474u:
			{
				DHGKMAFMHBB dHGKMAFMHBB = new DHGKMAFMHBB();
				if (AHBLBCPDILL == GHIGNECLBBB.KittyCoffeeLog)
				{
					dHGKMAFMHBB.MergeFrom(KKMJLODBBOB);
				}
				NJLELAOLJLP.ReadMessage(dHGKMAFMHBB);
				KKMJLODBBOB = dHGKMAFMHBB;
				break;
			}
			case 5482u:
			{
				BLKCOINPKLA bLKCOINPKLA = new BLKCOINPKLA();
				if (AHBLBCPDILL == GHIGNECLBBB.GeneralObjectLog)
				{
					bLKCOINPKLA.MergeFrom(IFCCOKEFNAG);
				}
				NJLELAOLJLP.ReadMessage(bLKCOINPKLA);
				IFCCOKEFNAG = bLKCOINPKLA;
				break;
			}
			case 5490u:
			{
				HFCJGEEJKDB hFCJGEEJKDB = new HFCJGEEJKDB();
				if (AHBLBCPDILL == GHIGNECLBBB.AiBuildLog)
				{
					hFCJGEEJKDB.MergeFrom(FCKKBOINIOP);
				}
				NJLELAOLJLP.ReadMessage(hFCJGEEJKDB);
				FCKKBOINIOP = hFCJGEEJKDB;
				break;
			}
			case 5498u:
			{
				HBCJJIMIPJJ hBCJJIMIPJJ = new HBCJJIMIPJJ();
				if (AHBLBCPDILL == GHIGNECLBBB.LobbyCharacterLog)
				{
					hBCJJIMIPJJ.MergeFrom(JDILOPKJDHL);
				}
				NJLELAOLJLP.ReadMessage(hBCJJIMIPJJ);
				JDILOPKJDHL = hBCJJIMIPJJ;
				break;
			}
			case 5506u:
			{
				KADDELCNKCL kADDELCNKCL = new KADDELCNKCL();
				if (AHBLBCPDILL == GHIGNECLBBB.LobbyMakeLog)
				{
					kADDELCNKCL.MergeFrom(BELEFPJOCJF);
				}
				NJLELAOLJLP.ReadMessage(kADDELCNKCL);
				BELEFPJOCJF = kADDELCNKCL;
				break;
			}
			case 5514u:
			{
				GKOPIDCNJCK gKOPIDCNJCK = new GKOPIDCNJCK();
				if (AHBLBCPDILL == GHIGNECLBBB.LobbyDoubleLog)
				{
					gKOPIDCNJCK.MergeFrom(AODOGEMNMFK);
				}
				NJLELAOLJLP.ReadMessage(gKOPIDCNJCK);
				AODOGEMNMFK = gKOPIDCNJCK;
				break;
			}
			case 5522u:
			{
				IOFMBMIPPLH iOFMBMIPPLH = new IOFMBMIPPLH();
				if (AHBLBCPDILL == GHIGNECLBBB.LobbyMusicLog)
				{
					iOFMBMIPPLH.MergeFrom(KGKEKAKEKHM);
				}
				NJLELAOLJLP.ReadMessage(iOFMBMIPPLH);
				KGKEKAKEKHM = iOFMBMIPPLH;
				break;
			}
			case 5530u:
			{
				KECBLPENNKK kECBLPENNKK = new KECBLPENNKK();
				if (AHBLBCPDILL == GHIGNECLBBB.LobbyPhotoLog)
				{
					kECBLPENNKK.MergeFrom(IHFPEGAAGED);
				}
				NJLELAOLJLP.ReadMessage(kECBLPENNKK);
				IHFPEGAAGED = kECBLPENNKK;
				break;
			}
			case 5538u:
			{
				PIKECEOLBED pIKECEOLBED = new PIKECEOLBED();
				if (AHBLBCPDILL == GHIGNECLBBB.LobbyEventLog)
				{
					pIKECEOLBED.MergeFrom(GLHDCKDIPJJ);
				}
				NJLELAOLJLP.ReadMessage(pIKECEOLBED);
				GLHDCKDIPJJ = pIKECEOLBED;
				break;
			}
			case 5546u:
			{
				OJHFIDMIFDC oJHFIDMIFDC = new OJHFIDMIFDC();
				if (AHBLBCPDILL == GHIGNECLBBB.LobbyEditLog)
				{
					oJHFIDMIFDC.MergeFrom(DLGLKHFHLJO);
				}
				NJLELAOLJLP.ReadMessage(oJHFIDMIFDC);
				DLGLKHFHLJO = oJHFIDMIFDC;
				break;
			}
			case 5554u:
			{
				JKJBBEBMHNG jKJBBEBMHNG = new JKJBBEBMHNG();
				if (AHBLBCPDILL == GHIGNECLBBB.ChessLevelLog)
				{
					jKJBBEBMHNG.MergeFrom(JGNFOPCBECI);
				}
				NJLELAOLJLP.ReadMessage(jKJBBEBMHNG);
				JGNFOPCBECI = jKJBBEBMHNG;
				break;
			}
			case 5562u:
			{
				FKLFHKPLLAN fKLFHKPLLAN = new FKLFHKPLLAN();
				if (AHBLBCPDILL == GHIGNECLBBB.ChessEndingLog)
				{
					fKLFHKPLLAN.MergeFrom(FILHJEIMHGE);
				}
				NJLELAOLJLP.ReadMessage(fKLFHKPLLAN);
				FILHJEIMHGE = fKLFHKPLLAN;
				break;
			}
			case 5570u:
			{
				MFFDGBJGEIC mFFDGBJGEIC = new MFFDGBJGEIC();
				if (AHBLBCPDILL == GHIGNECLBBB.ChessGunLog)
				{
					mFFDGBJGEIC.MergeFrom(NGPDFCECECF);
				}
				NJLELAOLJLP.ReadMessage(mFFDGBJGEIC);
				NGPDFCECECF = mFFDGBJGEIC;
				break;
			}
			case 5578u:
			{
				HFCOBKLFJEJ hFCOBKLFJEJ = new HFCOBKLFJEJ();
				if (AHBLBCPDILL == GHIGNECLBBB.ChessNodeLog)
				{
					hFCOBKLFJEJ.MergeFrom(APFNGDPEJFJ);
				}
				NJLELAOLJLP.ReadMessage(hFCOBKLFJEJ);
				APFNGDPEJFJ = hFCOBKLFJEJ;
				break;
			}
			case 5586u:
			{
				DEKEFIFGPIA dEKEFIFGPIA = new DEKEFIFGPIA();
				if (AHBLBCPDILL == GHIGNECLBBB.ChessLeaveLog)
				{
					dEKEFIFGPIA.MergeFrom(DCDPMDMOGLM);
				}
				NJLELAOLJLP.ReadMessage(dEKEFIFGPIA);
				DCDPMDMOGLM = dEKEFIFGPIA;
				break;
			}
			case 5594u:
			{
				KDBLKHICBCK kDBLKHICBCK = new KDBLKHICBCK();
				if (AHBLBCPDILL == GHIGNECLBBB.GeneralOperateLog)
				{
					kDBLKHICBCK.MergeFrom(NHJHAFDMDNP);
				}
				NJLELAOLJLP.ReadMessage(kDBLKHICBCK);
				NHJHAFDMDNP = kDBLKHICBCK;
				break;
			}
			case 5602u:
			{
				NKBOEPEIKOK nKBOEPEIKOK = new NKBOEPEIKOK();
				if (AHBLBCPDILL == GHIGNECLBBB.StoreCartLog)
				{
					nKBOEPEIKOK.MergeFrom(JOHEOHPDMOG);
				}
				NJLELAOLJLP.ReadMessage(nKBOEPEIKOK);
				JOHEOHPDMOG = nKBOEPEIKOK;
				break;
			}
			case 5610u:
			{
				JPNPFCPJHBA jPNPFCPJHBA = new JPNPFCPJHBA();
				if (AHBLBCPDILL == GHIGNECLBBB.LobbyAvatarSwitchLog)
				{
					jPNPFCPJHBA.MergeFrom(BCEMMMJNKEJ);
				}
				NJLELAOLJLP.ReadMessage(jPNPFCPJHBA);
				BCEMMMJNKEJ = jPNPFCPJHBA;
				break;
			}
			case 5618u:
			{
				EBPOLEFKPPJ eBPOLEFKPPJ = new EBPOLEFKPPJ();
				if (AHBLBCPDILL == GHIGNECLBBB.TalentEntryLog)
				{
					eBPOLEFKPPJ.MergeFrom(OGPIKEBJBFD);
				}
				NJLELAOLJLP.ReadMessage(eBPOLEFKPPJ);
				OGPIKEBJBFD = eBPOLEFKPPJ;
				break;
			}
			case 5626u:
			{
				GEKNDBHBHKA gEKNDBHBHKA = new GEKNDBHBHKA();
				if (AHBLBCPDILL == GHIGNECLBBB.LobbyPartyNodeLog)
				{
					gEKNDBHBHKA.MergeFrom(FFLIPBLADED);
				}
				NJLELAOLJLP.ReadMessage(gEKNDBHBHKA);
				FFLIPBLADED = gEKNDBHBHKA;
				break;
			}
			case 5634u:
			{
				HCEIDJPIKJD hCEIDJPIKJD = new HCEIDJPIKJD();
				if (AHBLBCPDILL == GHIGNECLBBB.LobbyPartyOptionLog)
				{
					hCEIDJPIKJD.MergeFrom(AIKMPPBFMJF);
				}
				NJLELAOLJLP.ReadMessage(hCEIDJPIKJD);
				AIKMPPBFMJF = hCEIDJPIKJD;
				break;
			}
			case 5642u:
			{
				EILGNHHLFFN eILGNHHLFFN = new EILGNHHLFFN();
				if (AHBLBCPDILL == GHIGNECLBBB.AppRateTriggerLog)
				{
					eILGNHHLFFN.MergeFrom(OKCBJAMANPO);
				}
				NJLELAOLJLP.ReadMessage(eILGNHHLFFN);
				OKCBJAMANPO = eILGNHHLFFN;
				break;
			}
			case 5650u:
			{
				KAMCBAANOAB kAMCBAANOAB = new KAMCBAANOAB();
				if (AHBLBCPDILL == GHIGNECLBBB.LobbyMessageLog)
				{
					kAMCBAANOAB.MergeFrom(GJGGMGCEFGI);
				}
				NJLELAOLJLP.ReadMessage(kAMCBAANOAB);
				GJGGMGCEFGI = kAMCBAANOAB;
				break;
			}
			case 5682u:
			{
				IBPNEKBICNO iBPNEKBICNO = new IBPNEKBICNO();
				if (AHBLBCPDILL == GHIGNECLBBB.ActivityCakeWishLog)
				{
					iBPNEKBICNO.MergeFrom(MIMCFMJPPIG);
				}
				NJLELAOLJLP.ReadMessage(iBPNEKBICNO);
				MIMCFMJPPIG = iBPNEKBICNO;
				break;
			}
			case 5690u:
			{
				BJADBDPOHIK bJADBDPOHIK = new BJADBDPOHIK();
				if (AHBLBCPDILL == GHIGNECLBBB.IdlePlayLog)
				{
					bJADBDPOHIK.MergeFrom(LLCKFMFFNGM);
				}
				NJLELAOLJLP.ReadMessage(bJADBDPOHIK);
				LLCKFMFFNGM = bJADBDPOHIK;
				break;
			}
			case 5698u:
			{
				NLHIODDGEHI nLHIODDGEHI = new NLHIODDGEHI();
				if (AHBLBCPDILL == GHIGNECLBBB.LobbySwimGameLog)
				{
					nLHIODDGEHI.MergeFrom(OHFLAJLFKDI);
				}
				NJLELAOLJLP.ReadMessage(nLHIODDGEHI);
				OHFLAJLFKDI = nLHIODDGEHI;
				break;
			}
			case 5706u:
			{
				OJHLFLMOENN oJHLFLMOENN = new OJHLFLMOENN();
				if (AHBLBCPDILL == GHIGNECLBBB.RougeStartLog)
				{
					oJHLFLMOENN.MergeFrom(LKHAKNKPECL);
				}
				NJLELAOLJLP.ReadMessage(oJHLFLMOENN);
				LKHAKNKPECL = oJHLFLMOENN;
				break;
			}
			case 5714u:
			{
				GNPHOPMOMBN gNPHOPMOMBN = new GNPHOPMOMBN();
				if (AHBLBCPDILL == GHIGNECLBBB.RougeEndLog)
				{
					gNPHOPMOMBN.MergeFrom(FIAJIACBIHN);
				}
				NJLELAOLJLP.ReadMessage(gNPHOPMOMBN);
				FIAJIACBIHN = gNPHOPMOMBN;
				break;
			}
			case 5722u:
			{
				BAGJOJDKGLC bAGJOJDKGLC = new BAGJOJDKGLC();
				if (AHBLBCPDILL == GHIGNECLBBB.RougeNodeLog)
				{
					bAGJOJDKGLC.MergeFrom(MHJBNDGPMGD);
				}
				NJLELAOLJLP.ReadMessage(bAGJOJDKGLC);
				MHJBNDGPMGD = bAGJOJDKGLC;
				break;
			}
			case 5730u:
			{
				LJBPKPLCIDA lJBPKPLCIDA = new LJBPKPLCIDA();
				if (AHBLBCPDILL == GHIGNECLBBB.RougeEventLog)
				{
					lJBPKPLCIDA.MergeFrom(PGIGCEHDELD);
				}
				NJLELAOLJLP.ReadMessage(lJBPKPLCIDA);
				PGIGCEHDELD = lJBPKPLCIDA;
				break;
			}
			case 5738u:
			{
				LIJEOCFCPLG lIJEOCFCPLG = new LIJEOCFCPLG();
				if (AHBLBCPDILL == GHIGNECLBBB.RougeCollectLog)
				{
					lIJEOCFCPLG.MergeFrom(PBDPDBPJFFL);
				}
				NJLELAOLJLP.ReadMessage(lIJEOCFCPLG);
				PBDPDBPJFFL = lIJEOCFCPLG;
				break;
			}
			case 5746u:
			{
				JOBLDFCNGEJ jOBLDFCNGEJ = new JOBLDFCNGEJ();
				if (AHBLBCPDILL == GHIGNECLBBB.RougeGradeLog)
				{
					jOBLDFCNGEJ.MergeFrom(JDKJJANLPGP);
				}
				NJLELAOLJLP.ReadMessage(jOBLDFCNGEJ);
				JDKJJANLPGP = jOBLDFCNGEJ;
				break;
			}
			case 5754u:
			{
				IEOHGLFBNJE iEOHGLFBNJE = new IEOHGLFBNJE();
				if (AHBLBCPDILL == GHIGNECLBBB.RougeTalentLog)
				{
					iEOHGLFBNJE.MergeFrom(AGCAKMBFAJD);
				}
				NJLELAOLJLP.ReadMessage(iEOHGLFBNJE);
				AGCAKMBFAJD = iEOHGLFBNJE;
				break;
			}
			case 5762u:
			{
				ICHBHMKEHGC iCHBHMKEHGC = new ICHBHMKEHGC();
				if (AHBLBCPDILL == GHIGNECLBBB.RougeSkillLog)
				{
					iCHBHMKEHGC.MergeFrom(NDPLMEHMLAC);
				}
				NJLELAOLJLP.ReadMessage(iCHBHMKEHGC);
				NDPLMEHMLAC = iCHBHMKEHGC;
				break;
			}
			case 5770u:
			{
				NJDNNCLPCMK nJDNNCLPCMK = new NJDNNCLPCMK();
				if (AHBLBCPDILL == GHIGNECLBBB.GrowthResetLog)
				{
					nJDNNCLPCMK.MergeFrom(DIGBOEEDPPP);
				}
				NJLELAOLJLP.ReadMessage(nJDNNCLPCMK);
				DIGBOEEDPPP = nJDNNCLPCMK;
				break;
			}
			case 5778u:
			{
				GBLNMLKIJNM gBLNMLKIJNM = new GBLNMLKIJNM();
				if (AHBLBCPDILL == GHIGNECLBBB.LobbyAvatarClotheChangeLog)
				{
					gBLNMLKIJNM.MergeFrom(BIHAMKIFJEP);
				}
				NJLELAOLJLP.ReadMessage(gBLNMLKIJNM);
				BIHAMKIFJEP = gBLNMLKIJNM;
				break;
			}
			case 5786u:
			{
				NFNFNLBIEHI nFNFNLBIEHI = new NFNFNLBIEHI();
				if (AHBLBCPDILL == GHIGNECLBBB.ChessShopLog)
				{
					nFNFNLBIEHI.MergeFrom(JONLLGHJJKO);
				}
				NJLELAOLJLP.ReadMessage(nFNFNLBIEHI);
				JONLLGHJJKO = nFNFNLBIEHI;
				break;
			}
			case 5794u:
			{
				PKIAIHCOICJ pKIAIHCOICJ = new PKIAIHCOICJ();
				if (AHBLBCPDILL == GHIGNECLBBB.LobbyWishTaskLog)
				{
					pKIAIHCOICJ.MergeFrom(EPOPLLLCCMH);
				}
				NJLELAOLJLP.ReadMessage(pKIAIHCOICJ);
				EPOPLLLCCMH = pKIAIHCOICJ;
				break;
			}
			case 5802u:
			{
				NHGLMLOFDCJ nHGLMLOFDCJ = new NHGLMLOFDCJ();
				if (AHBLBCPDILL == GHIGNECLBBB.WhiteItemBindLog)
				{
					nHGLMLOFDCJ.MergeFrom(KMLFCCBBMIB);
				}
				NJLELAOLJLP.ReadMessage(nHGLMLOFDCJ);
				KMLFCCBBMIB = nHGLMLOFDCJ;
				break;
			}
			case 5810u:
			{
				DJCNEHBPPBP dJCNEHBPPBP = new DJCNEHBPPBP();
				if (AHBLBCPDILL == GHIGNECLBBB.WhiteItemDeleteLog)
				{
					dJCNEHBPPBP.MergeFrom(GIPAKFMOIBN);
				}
				NJLELAOLJLP.ReadMessage(dJCNEHBPPBP);
				GIPAKFMOIBN = dJCNEHBPPBP;
				break;
			}
			case 5818u:
			{
				HCJPOJAJGLO hCJPOJAJGLO = new HCJPOJAJGLO();
				if (AHBLBCPDILL == GHIGNECLBBB.SupportLevelLog)
				{
					hCJPOJAJGLO.MergeFrom(FBDGFIMCOKI);
				}
				NJLELAOLJLP.ReadMessage(hCJPOJAJGLO);
				FBDGFIMCOKI = hCJPOJAJGLO;
				break;
			}
			case 5826u:
			{
				NLBEMMDEIPL nLBEMMDEIPL = new NLBEMMDEIPL();
				if (AHBLBCPDILL == GHIGNECLBBB.SupportTeamOptLog)
				{
					nLBEMMDEIPL.MergeFrom(MIDFNJPDADP);
				}
				NJLELAOLJLP.ReadMessage(nLBEMMDEIPL);
				MIDFNJPDADP = nLBEMMDEIPL;
				break;
			}
			case 5834u:
			{
				OIFKMJLPLOH oIFKMJLPLOH = new OIFKMJLPLOH();
				if (AHBLBCPDILL == GHIGNECLBBB.SupportChipOptLog)
				{
					oIFKMJLPLOH.MergeFrom(NEBBJMHMBBL);
				}
				NJLELAOLJLP.ReadMessage(oIFKMJLPLOH);
				NEBBJMHMBBL = oIFKMJLPLOH;
				break;
			}
			case 5842u:
			{
				NHNPEAJPCAD nHNPEAJPCAD = new NHNPEAJPCAD();
				if (AHBLBCPDILL == GHIGNECLBBB.SupportChipLevelLog)
				{
					nHNPEAJPCAD.MergeFrom(EGCBLCGHLPE);
				}
				NJLELAOLJLP.ReadMessage(nHNPEAJPCAD);
				EGCBLCGHLPE = nHNPEAJPCAD;
				break;
			}
			case 5850u:
			{
				HBJCGEMEIJB hBJCGEMEIJB = new HBJCGEMEIJB();
				if (AHBLBCPDILL == GHIGNECLBBB.SupportStageLog)
				{
					hBJCGEMEIJB.MergeFrom(INNMFCICDFO);
				}
				NJLELAOLJLP.ReadMessage(hBJCGEMEIJB);
				INNMFCICDFO = hBJCGEMEIJB;
				break;
			}
			case 5858u:
			{
				JHHAHMDBFDO jHHAHMDBFDO = new JHHAHMDBFDO();
				if (AHBLBCPDILL == GHIGNECLBBB.GunSwitchLog)
				{
					jHHAHMDBFDO.MergeFrom(MMMHEGIBLKE);
				}
				NJLELAOLJLP.ReadMessage(jHHAHMDBFDO);
				MMMHEGIBLKE = jHHAHMDBFDO;
				break;
			}
			case 5866u:
			{
				ECEKPALJFNI eCEKPALJFNI = new ECEKPALJFNI();
				if (AHBLBCPDILL == GHIGNECLBBB.GuildwarExploreOptLog)
				{
					eCEKPALJFNI.MergeFrom(LJILEFJGNPG);
				}
				NJLELAOLJLP.ReadMessage(eCEKPALJFNI);
				LJILEFJGNPG = eCEKPALJFNI;
				break;
			}
			case 5874u:
			{
				KEDIPFBPNLA kEDIPFBPNLA = new KEDIPFBPNLA();
				if (AHBLBCPDILL == GHIGNECLBBB.GuildwarExploreEndingLog)
				{
					kEDIPFBPNLA.MergeFrom(DJFOLOANCCL);
				}
				NJLELAOLJLP.ReadMessage(kEDIPFBPNLA);
				DJFOLOANCCL = kEDIPFBPNLA;
				break;
			}
			case 5882u:
			{
				POMNOFOMGLE pOMNOFOMGLE = new POMNOFOMGLE();
				if (AHBLBCPDILL == GHIGNECLBBB.GuildwarExploreWayLog)
				{
					pOMNOFOMGLE.MergeFrom(NFOMJJBJMBO);
				}
				NJLELAOLJLP.ReadMessage(pOMNOFOMGLE);
				NFOMJJBJMBO = pOMNOFOMGLE;
				break;
			}
			case 5890u:
			{
				MCNLAJNPABJ mCNLAJNPABJ = new MCNLAJNPABJ();
				if (AHBLBCPDILL == GHIGNECLBBB.GuildwarPointLog)
				{
					mCNLAJNPABJ.MergeFrom(DJJDOALBHEO);
				}
				NJLELAOLJLP.ReadMessage(mCNLAJNPABJ);
				DJJDOALBHEO = mCNLAJNPABJ;
				break;
			}
			case 5898u:
			{
				KHAJMEMAIML kHAJMEMAIML = new KHAJMEMAIML();
				if (AHBLBCPDILL == GHIGNECLBBB.LobbyPlantOptLog)
				{
					kHAJMEMAIML.MergeFrom(OHCGHHAIJKB);
				}
				NJLELAOLJLP.ReadMessage(kHAJMEMAIML);
				OHCGHHAIJKB = kHAJMEMAIML;
				break;
			}
			case 5906u:
			{
				HEFKGCODFBM hEFKGCODFBM = new HEFKGCODFBM();
				if (AHBLBCPDILL == GHIGNECLBBB.LobbyPlantDecorateLog)
				{
					hEFKGCODFBM.MergeFrom(MJAHENEDNJC);
				}
				NJLELAOLJLP.ReadMessage(hEFKGCODFBM);
				MJAHENEDNJC = hEFKGCODFBM;
				break;
			}
			case 5914u:
			{
				DHMHPLICICM dHMHPLICICM = new DHMHPLICICM();
				if (AHBLBCPDILL == GHIGNECLBBB.LobbyPlantSpotLog)
				{
					dHMHPLICICM.MergeFrom(MFIDHOHJAJA);
				}
				NJLELAOLJLP.ReadMessage(dHMHPLICICM);
				MFIDHOHJAJA = dHMHPLICICM;
				break;
			}
			case 5922u:
			{
				KEBHBKJMLOM kEBHBKJMLOM = new KEBHBKJMLOM();
				if (AHBLBCPDILL == GHIGNECLBBB.LobbyCuisineChangeLog)
				{
					kEBHBKJMLOM.MergeFrom(MCNDDEMGJCH);
				}
				NJLELAOLJLP.ReadMessage(kEBHBKJMLOM);
				MCNDDEMGJCH = kEBHBKJMLOM;
				break;
			}
			case 5930u:
			{
				IFOBKCOJPLP iFOBKCOJPLP = new IFOBKCOJPLP();
				if (AHBLBCPDILL == GHIGNECLBBB.LobbyCuisineMakeLog)
				{
					iFOBKCOJPLP.MergeFrom(CAAALGNLMLB);
				}
				NJLELAOLJLP.ReadMessage(iFOBKCOJPLP);
				CAAALGNLMLB = iFOBKCOJPLP;
				break;
			}
			case 5938u:
			{
				PKJLBCAFNPP pKJLBCAFNPP = new PKJLBCAFNPP();
				if (AHBLBCPDILL == GHIGNECLBBB.EndlessTowerRecoverLog)
				{
					pKJLBCAFNPP.MergeFrom(IBLILGHPDEP);
				}
				NJLELAOLJLP.ReadMessage(pKJLBCAFNPP);
				IBLILGHPDEP = pKJLBCAFNPP;
				break;
			}
			case 5946u:
			{
				BPPCLCBFLJI bPPCLCBFLJI = new BPPCLCBFLJI();
				if (AHBLBCPDILL == GHIGNECLBBB.SupportChipChangeLog)
				{
					bPPCLCBFLJI.MergeFrom(JAHMCNIMFEC);
				}
				NJLELAOLJLP.ReadMessage(bPPCLCBFLJI);
				JAHMCNIMFEC = bPPCLCBFLJI;
				break;
			}
			case 5954u:
			{
				FLFOFCADHNF fLFOFCADHNF = new FLFOFCADHNF();
				if (AHBLBCPDILL == GHIGNECLBBB.LobbyGunDutyLog)
				{
					fLFOFCADHNF.MergeFrom(NMCEEEJBICF);
				}
				NJLELAOLJLP.ReadMessage(fLFOFCADHNF);
				NMCEEEJBICF = fLFOFCADHNF;
				break;
			}
			case 5962u:
			{
				HGICGMDIAPJ hGICGMDIAPJ = new HGICGMDIAPJ();
				if (AHBLBCPDILL == GHIGNECLBBB.WeeklyShopEventLog)
				{
					hGICGMDIAPJ.MergeFrom(GBIINGKCOFN);
				}
				NJLELAOLJLP.ReadMessage(hGICGMDIAPJ);
				GBIINGKCOFN = hGICGMDIAPJ;
				break;
			}
			case 5970u:
			{
				LMCPCNELGBO lMCPCNELGBO = new LMCPCNELGBO();
				if (AHBLBCPDILL == GHIGNECLBBB.WeeklyShopLevelLog)
				{
					lMCPCNELGBO.MergeFrom(NEDMGELLDCK);
				}
				NJLELAOLJLP.ReadMessage(lMCPCNELGBO);
				NEDMGELLDCK = lMCPCNELGBO;
				break;
			}
			case 5978u:
			{
				MCJIKPGHPDJ mCJIKPGHPDJ = new MCJIKPGHPDJ();
				if (AHBLBCPDILL == GHIGNECLBBB.WeeklyShopBuyLog)
				{
					mCJIKPGHPDJ.MergeFrom(EPFEONKOAHP);
				}
				NJLELAOLJLP.ReadMessage(mCJIKPGHPDJ);
				EPFEONKOAHP = mCJIKPGHPDJ;
				break;
			}
			case 5986u:
			{
				DMIEJKGPHJI dMIEJKGPHJI = new DMIEJKGPHJI();
				if (AHBLBCPDILL == GHIGNECLBBB.MayItemBindLog)
				{
					dMIEJKGPHJI.MergeFrom(IHMPPMMDECE);
				}
				NJLELAOLJLP.ReadMessage(dMIEJKGPHJI);
				IHMPPMMDECE = dMIEJKGPHJI;
				break;
			}
			case 5994u:
			{
				JAAEDPFDCNC jAAEDPFDCNC = new JAAEDPFDCNC();
				if (AHBLBCPDILL == GHIGNECLBBB.MayWallItemLog)
				{
					jAAEDPFDCNC.MergeFrom(IBFDIGGDPDH);
				}
				NJLELAOLJLP.ReadMessage(jAAEDPFDCNC);
				IBFDIGGDPDH = jAAEDPFDCNC;
				break;
			}
			case 6002u:
			{
				AHIAEHHOJBP aHIAEHHOJBP = new AHIAEHHOJBP();
				if (AHBLBCPDILL == GHIGNECLBBB.LobbyPlantStatusLog)
				{
					aHIAEHHOJBP.MergeFrom(PEOAKHBNJIE);
				}
				NJLELAOLJLP.ReadMessage(aHIAEHHOJBP);
				PEOAKHBNJIE = aHIAEHHOJBP;
				break;
			}
			case 6010u:
			{
				NIACKKJKOME nIACKKJKOME = new NIACKKJKOME();
				if (AHBLBCPDILL == GHIGNECLBBB.EndlessTowerRankLog)
				{
					nIACKKJKOME.MergeFrom(JPPNEAJKICH);
				}
				NJLELAOLJLP.ReadMessage(nIACKKJKOME);
				JPPNEAJKICH = nIACKKJKOME;
				break;
			}
			case 6018u:
			{
				BFAGGACCBKD bFAGGACCBKD = new BFAGGACCBKD();
				if (AHBLBCPDILL == GHIGNECLBBB.LobbyCustomEditLog)
				{
					bFAGGACCBKD.MergeFrom(EPCPCCMEJHD);
				}
				NJLELAOLJLP.ReadMessage(bFAGGACCBKD);
				EPCPCCMEJHD = bFAGGACCBKD;
				break;
			}
			case 6026u:
			{
				EHJJPHECFPI eHJJPHECFPI = new EHJJPHECFPI();
				if (AHBLBCPDILL == GHIGNECLBBB.AchievementShowLog)
				{
					eHJJPHECFPI.MergeFrom(OHDPOGGLJFJ);
				}
				NJLELAOLJLP.ReadMessage(eHJJPHECFPI);
				OHDPOGGLJFJ = eHJJPHECFPI;
				break;
			}
			case 6034u:
			{
				EJKCNFMKHBE eJKCNFMKHBE = new EJKCNFMKHBE();
				if (AHBLBCPDILL == GHIGNECLBBB.ThemeChangeLog)
				{
					eJKCNFMKHBE.MergeFrom(JMFCGEDFALE);
				}
				NJLELAOLJLP.ReadMessage(eJKCNFMKHBE);
				JMFCGEDFALE = eJKCNFMKHBE;
				break;
			}
			case 6042u:
			{
				FAJKECPOOHG fAJKECPOOHG = new FAJKECPOOHG();
				if (AHBLBCPDILL == GHIGNECLBBB.LobbyCleanEventLog)
				{
					fAJKECPOOHG.MergeFrom(PIHFINPKALH);
				}
				NJLELAOLJLP.ReadMessage(fAJKECPOOHG);
				PIHFINPKALH = fAJKECPOOHG;
				break;
			}
			case 6050u:
			{
				FLPHGBNOCJP fLPHGBNOCJP = new FLPHGBNOCJP();
				if (AHBLBCPDILL == GHIGNECLBBB.GuildwarForceSanrenLog)
				{
					fLPHGBNOCJP.MergeFrom(DLFHHHNGIDP);
				}
				NJLELAOLJLP.ReadMessage(fLPHGBNOCJP);
				DLFHHHNGIDP = fLPHGBNOCJP;
				break;
			}
			case 6058u:
			{
				IDAPBHEHHMO iDAPBHEHHMO = new IDAPBHEHHMO();
				if (AHBLBCPDILL == GHIGNECLBBB.RazerStorePointLog)
				{
					iDAPBHEHHMO.MergeFrom(GPBIKIDFIDN);
				}
				NJLELAOLJLP.ReadMessage(iDAPBHEHHMO);
				GPBIKIDFIDN = iDAPBHEHHMO;
				break;
			}
			case 6066u:
			{
				CLCILCAIINJ cLCILCAIINJ = new CLCILCAIINJ();
				if (AHBLBCPDILL == GHIGNECLBBB.LobbyControllableLog)
				{
					cLCILCAIINJ.MergeFrom(HNCEEJOLKGE);
				}
				NJLELAOLJLP.ReadMessage(cLCILCAIINJ);
				HNCEEJOLKGE = cLCILCAIINJ;
				break;
			}
			case 6074u:
			{
				LFCIOMCHGAK lFCIOMCHGAK = new LFCIOMCHGAK();
				if (AHBLBCPDILL == GHIGNECLBBB.TalentKeyCopy)
				{
					lFCIOMCHGAK.MergeFrom(EFMIADPPHOO);
				}
				NJLELAOLJLP.ReadMessage(lFCIOMCHGAK);
				EFMIADPPHOO = lFCIOMCHGAK;
				break;
			}
			case 6082u:
			{
				PHFBAHCNBCC pHFBAHCNBCC = new PHFBAHCNBCC();
				if (AHBLBCPDILL == GHIGNECLBBB.DarkovWorldLevelLog)
				{
					pHFBAHCNBCC.MergeFrom(CHCMLPJFHPB);
				}
				NJLELAOLJLP.ReadMessage(pHFBAHCNBCC);
				CHCMLPJFHPB = pHFBAHCNBCC;
				break;
			}
			case 6090u:
			{
				DFCCPCKGLIK dFCCPCKGLIK = new DFCCPCKGLIK();
				if (AHBLBCPDILL == GHIGNECLBBB.DarkovExploreLevelLog)
				{
					dFCCPCKGLIK.MergeFrom(BEAHFNBNBKN);
				}
				NJLELAOLJLP.ReadMessage(dFCCPCKGLIK);
				BEAHFNBNBKN = dFCCPCKGLIK;
				break;
			}
			case 6098u:
			{
				CCOPEFIFNEO cCOPEFIFNEO = new CCOPEFIFNEO();
				if (AHBLBCPDILL == GHIGNECLBBB.DarkovWeaponRaiseLog)
				{
					cCOPEFIFNEO.MergeFrom(MCJAKGJKPIH);
				}
				NJLELAOLJLP.ReadMessage(cCOPEFIFNEO);
				MCJAKGJKPIH = cCOPEFIFNEO;
				break;
			}
			case 6106u:
			{
				CFJFJELAEEG cFJFJELAEEG = new CFJFJELAEEG();
				if (AHBLBCPDILL == GHIGNECLBBB.EsExpertLevelLog)
				{
					cFJFJELAEEG.MergeFrom(EHPABGFJOEI);
				}
				NJLELAOLJLP.ReadMessage(cFJFJELAEEG);
				EHPABGFJOEI = cFJFJELAEEG;
				break;
			}
			case 6114u:
			{
				GACLFGBHEID gACLFGBHEID = new GACLFGBHEID();
				if (AHBLBCPDILL == GHIGNECLBBB.EsStoreLog)
				{
					gACLFGBHEID.MergeFrom(IGMFEBAADAB);
				}
				NJLELAOLJLP.ReadMessage(gACLFGBHEID);
				IGMFEBAADAB = gACLFGBHEID;
				break;
			}
			case 6122u:
			{
				EMJFPMAGENN eMJFPMAGENN = new EMJFPMAGENN();
				if (AHBLBCPDILL == GHIGNECLBBB.EsDaynightChangeLog)
				{
					eMJFPMAGENN.MergeFrom(BCJIADLDBCI);
				}
				NJLELAOLJLP.ReadMessage(eMJFPMAGENN);
				BCJIADLDBCI = eMJFPMAGENN;
				break;
			}
			case 6130u:
			{
				BKKOENHAECH bKKOENHAECH = new BKKOENHAECH();
				if (AHBLBCPDILL == GHIGNECLBBB.LobbyEsMedalEditLog)
				{
					bKKOENHAECH.MergeFrom(GNDFOGBNEPB);
				}
				NJLELAOLJLP.ReadMessage(bKKOENHAECH);
				GNDFOGBNEPB = bKKOENHAECH;
				break;
			}
			case 6138u:
			{
				LEOMKPNPPCL lEOMKPNPPCL = new LEOMKPNPPCL();
				if (AHBLBCPDILL == GHIGNECLBBB.LobbyEsSeasonShowLog)
				{
					lEOMKPNPPCL.MergeFrom(JIDOLBNNNMM);
				}
				NJLELAOLJLP.ReadMessage(lEOMKPNPPCL);
				JIDOLBNNNMM = lEOMKPNPPCL;
				break;
			}
			case 6146u:
			{
				KOOBPGAMMKM kOOBPGAMMKM = new KOOBPGAMMKM();
				if (AHBLBCPDILL == GHIGNECLBBB.LobbyEsLootUnlockLog)
				{
					kOOBPGAMMKM.MergeFrom(JBJBEKIEDJH);
				}
				NJLELAOLJLP.ReadMessage(kOOBPGAMMKM);
				JBJBEKIEDJH = kOOBPGAMMKM;
				break;
			}
			case 6154u:
			{
				GLIMEGEPPDI gLIMEGEPPDI = new GLIMEGEPPDI();
				if (AHBLBCPDILL == GHIGNECLBBB.LobbyEsBackgroundChangeLog)
				{
					gLIMEGEPPDI.MergeFrom(JIJAOKCFEFJ);
				}
				NJLELAOLJLP.ReadMessage(gLIMEGEPPDI);
				JIJAOKCFEFJ = gLIMEGEPPDI;
				break;
			}
			case 6162u:
			{
				FBMBGPAOFEG fBMBGPAOFEG = new FBMBGPAOFEG();
				if (AHBLBCPDILL == GHIGNECLBBB.DarkovExploreQuestLog)
				{
					fBMBGPAOFEG.MergeFrom(NOLGLDDLALG);
				}
				NJLELAOLJLP.ReadMessage(fBMBGPAOFEG);
				NOLGLDDLALG = fBMBGPAOFEG;
				break;
			}
			case 6170u:
			{
				IDNHPHCIPFO iDNHPHCIPFO = new IDNHPHCIPFO();
				if (AHBLBCPDILL == GHIGNECLBBB.DarkovTechLog)
				{
					iDNHPHCIPFO.MergeFrom(MBLDIGHGMCI);
				}
				NJLELAOLJLP.ReadMessage(iDNHPHCIPFO);
				MBLDIGHGMCI = iDNHPHCIPFO;
				break;
			}
			case 6178u:
			{
				NEMKFOJEADE nEMKFOJEADE = new NEMKFOJEADE();
				if (AHBLBCPDILL == GHIGNECLBBB.DarkovItemRepairLog)
				{
					nEMKFOJEADE.MergeFrom(ONGEBCADJOD);
				}
				NJLELAOLJLP.ReadMessage(nEMKFOJEADE);
				ONGEBCADJOD = nEMKFOJEADE;
				break;
			}
			case 6186u:
			{
				MCLCPOMAFCH mCLCPOMAFCH = new MCLCPOMAFCH();
				if (AHBLBCPDILL == GHIGNECLBBB.DarkovSeasonTalentLog)
				{
					mCLCPOMAFCH.MergeFrom(EHILNCGOCKF);
				}
				NJLELAOLJLP.ReadMessage(mCLCPOMAFCH);
				EHILNCGOCKF = mCLCPOMAFCH;
				break;
			}
			case 6202u:
			{
				LGJNBJLJAJH lGJNBJLJAJH = new LGJNBJLJAJH();
				if (AHBLBCPDILL == GHIGNECLBBB.EsExploreEndingLog)
				{
					lGJNBJLJAJH.MergeFrom(KDLDBKOMNHF);
				}
				NJLELAOLJLP.ReadMessage(lGJNBJLJAJH);
				KDLDBKOMNHF = lGJNBJLJAJH;
				break;
			}
			case 6258u:
			{
				IHMHPLOKPNB iHMHPLOKPNB = new IHMHPLOKPNB();
				if (AHBLBCPDILL == GHIGNECLBBB.EsGunSnapshotLog)
				{
					iHMHPLOKPNB.MergeFrom(CMLNGAJBDIJ);
				}
				NJLELAOLJLP.ReadMessage(iHMHPLOKPNB);
				CMLNGAJBDIJ = iHMHPLOKPNB;
				break;
			}
			case 6266u:
			{
				EGJOKFOEOMA eGJOKFOEOMA = new EGJOKFOEOMA();
				if (AHBLBCPDILL == GHIGNECLBBB.EsBackpackSnapshotLog)
				{
					eGJOKFOEOMA.MergeFrom(KKHHHMBENCI);
				}
				NJLELAOLJLP.ReadMessage(eGJOKFOEOMA);
				KKHHHMBENCI = eGJOKFOEOMA;
				break;
			}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ALFKFDLHEGK(ALFKFDLHEGK FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		PEIIPFJCHDD = FAGMGGJEEDO.PEIIPFJCHDD;
		MLEGOBJCBJD = FAGMGGJEEDO.MLEGOBJCBJD;
		EMDKCCNGAME = FAGMGGJEEDO.EMDKCCNGAME;
		NAEAMFAKGHD = FAGMGGJEEDO.NAEAMFAKGHD;
		switch (FAGMGGJEEDO.IHBCKEAHHBA)
		{
		case GHIGNECLBBB.UserLoginStatus:
			FLDCKFKBDNB = FAGMGGJEEDO.FLDCKFKBDNB.Clone();
			break;
		case GHIGNECLBBB.UserLevel:
			DFKDPJAPBHI = FAGMGGJEEDO.DFKDPJAPBHI.Clone();
			break;
		case GHIGNECLBBB.ItemInfo:
			PJEAHINODBL = FAGMGGJEEDO.PJEAHINODBL.Clone();
			break;
		case GHIGNECLBBB.Tutorial:
			AIKNNEHDGEG = FAGMGGJEEDO.AIKNNEHDGEG.Clone();
			break;
		case GHIGNECLBBB.GunInfo:
			PFHOELLBLBF = FAGMGGJEEDO.PFHOELLBLBF.Clone();
			break;
		case GHIGNECLBBB.GunEquipInfo:
			DGKLDKPHANE = FAGMGGJEEDO.DGKLDKPHANE.Clone();
			break;
		case GHIGNECLBBB.GunWeaponInfo:
			PIEPEAEGMFP = FAGMGGJEEDO.PIEPEAEGMFP.Clone();
			break;
		case GHIGNECLBBB.GunWeaponPartInfo:
			OIJJLKDMAFH = FAGMGGJEEDO.OIJJLKDMAFH.Clone();
			break;
		case GHIGNECLBBB.UavInfo:
			CGNDEOCPECI = FAGMGGJEEDO.CGNDEOCPECI.Clone();
			break;
		case GHIGNECLBBB.UavArmInfo:
			GJFFPDKLADE = FAGMGGJEEDO.GJFFPDKLADE.Clone();
			break;
		case GHIGNECLBBB.StageRecord:
			MEFJMGAHFDG = FAGMGGJEEDO.MEFJMGAHFDG.Clone();
			break;
		case GHIGNECLBBB.RankingInfo:
			AALDMCDNJHA = FAGMGGJEEDO.AALDMCDNJHA.Clone();
			break;
		case GHIGNECLBBB.CommonClientData:
			GIJGNGNLHFA = FAGMGGJEEDO.GIJGNGNLHFA.Clone();
			break;
		case GHIGNECLBBB.DailyReward:
			LGNJLFGFLFM = FAGMGGJEEDO.LGNJLFGFLFM.Clone();
			break;
		case GHIGNECLBBB.GuideQuest:
			EJKJGEBJFME = FAGMGGJEEDO.EJKJGEBJFME.Clone();
			break;
		case GHIGNECLBBB.AchievementInfo:
			FKEEFAPCCMK = FAGMGGJEEDO.FKEEFAPCCMK.Clone();
			break;
		case GHIGNECLBBB.AchievementTag:
			OCFGMBHFMNC = FAGMGGJEEDO.OCFGMBHFMNC.Clone();
			break;
		case GHIGNECLBBB.CommonQuest:
			DBHDHOIBJME = FAGMGGJEEDO.DBHDHOIBJME.Clone();
			break;
		case GHIGNECLBBB.CommonQuestPhase:
			KJBKDFHGFJC = FAGMGGJEEDO.KJBKDFHGFJC.Clone();
			break;
		case GHIGNECLBBB.StoreRecord:
			OBKFBOLKNKH = FAGMGGJEEDO.OBKFBOLKNKH.Clone();
			break;
		case GHIGNECLBBB.StoreRefresh:
			BJMPIBMLOCE = FAGMGGJEEDO.BJMPIBMLOCE.Clone();
			break;
		case GHIGNECLBBB.BlackMarketRecord:
			PIKHGLHDNJP = FAGMGGJEEDO.PIKHGLHDNJP.Clone();
			break;
		case GHIGNECLBBB.Purchase:
			FACAPLJJGKO = FAGMGGJEEDO.FACAPLJJGKO.Clone();
			break;
		case GHIGNECLBBB.BpExpLevel:
			LGLOPDAHNAD = FAGMGGJEEDO.LGLOPDAHNAD.Clone();
			break;
		case GHIGNECLBBB.GunGetExp:
			JMMGFJGMHOA = FAGMGGJEEDO.JMMGFJGMHOA.Clone();
			break;
		case GHIGNECLBBB.WeaponGetExp:
			AAKGPKOPEOK = FAGMGGJEEDO.AAKGPKOPEOK.Clone();
			break;
		case GHIGNECLBBB.Mail:
			PPENAMBEDPK = FAGMGGJEEDO.PPENAMBEDPK.Clone();
			break;
		case GHIGNECLBBB.ItemChange:
			EIMNLGKDEHF = FAGMGGJEEDO.EIMNLGKDEHF.Clone();
			break;
		case GHIGNECLBBB.GachaRecord:
			KCLMINFNOLL = FAGMGGJEEDO.KCLMINFNOLL.Clone();
			break;
		case GHIGNECLBBB.CommanderSex:
			NJCCJKFNPJP = FAGMGGJEEDO.NJCCJKFNPJP.Clone();
			break;
		case GHIGNECLBBB.Login:
			KCLFOJFJNDA = FAGMGGJEEDO.KCLFOJFJNDA.Clone();
			break;
		case GHIGNECLBBB.Friend:
			MAIGBCOPHLC = FAGMGGJEEDO.MAIGBCOPHLC.Clone();
			break;
		case GHIGNECLBBB.Rename:
			BBIDJKAPJKA = FAGMGGJEEDO.BBIDJKAPJKA.Clone();
			break;
		case GHIGNECLBBB.HeadDress:
			GMAALOOHKAF = FAGMGGJEEDO.GMAALOOHKAF.Clone();
			break;
		case GHIGNECLBBB.Motto:
			PNLCKGNMCCD = FAGMGGJEEDO.PNLCKGNMCCD.Clone();
			break;
		case GHIGNECLBBB.GunBreak:
			HMPPGDOBFGL = FAGMGGJEEDO.HMPPGDOBFGL.Clone();
			break;
		case GHIGNECLBBB.GunGrade:
			EEFPHMEGNJB = FAGMGGJEEDO.EEFPHMEGNJB.Clone();
			break;
		case GHIGNECLBBB.GunTalent:
			EBCAJHPKGOP = FAGMGGJEEDO.EBCAJHPKGOP.Clone();
			break;
		case GHIGNECLBBB.GunFinalTalent:
			DMEKEJABBLP = FAGMGGJEEDO.DMEKEJABBLP.Clone();
			break;
		case GHIGNECLBBB.GunKey:
			IIPHPAHEKHG = FAGMGGJEEDO.IIPHPAHEKHG.Clone();
			break;
		case GHIGNECLBBB.WeaponEquip:
			FPCMMALLFML = FAGMGGJEEDO.FPCMMALLFML.Clone();
			break;
		case GHIGNECLBBB.WeaponExpLevel:
			KCOFEECMHKM = FAGMGGJEEDO.KCOFEECMHKM.Clone();
			break;
		case GHIGNECLBBB.WeaponBreak:
			KIFPGKKEIHP = FAGMGGJEEDO.KIFPGKKEIHP.Clone();
			break;
		case GHIGNECLBBB.WeaponPolarity:
			MDBMGANFBEJ = FAGMGGJEEDO.MDBMGANFBEJ.Clone();
			break;
		case GHIGNECLBBB.ModEquip:
			LADCBNPGKFN = FAGMGGJEEDO.LADCBNPGKFN.Clone();
			break;
		case GHIGNECLBBB.ModExpLevel:
			FAINKFCKOFF = FAGMGGJEEDO.FAINKFCKOFF.Clone();
			break;
		case GHIGNECLBBB.ModPolarity:
			CMAOGEAKGCA = FAGMGGJEEDO.CMAOGEAKGCA.Clone();
			break;
		case GHIGNECLBBB.PvpDefense:
			CFNGCNIOPKF = FAGMGGJEEDO.CFNGCNIOPKF.Clone();
			break;
		case GHIGNECLBBB.ExpLevel:
			OLEOKGKHALH = FAGMGGJEEDO.OLEOKGKHALH.Clone();
			break;
		case GHIGNECLBBB.GunChange:
			AKKCIILGNNK = FAGMGGJEEDO.AKKCIILGNNK.Clone();
			break;
		case GHIGNECLBBB.WeaponChange:
			BJBAGFLFENN = FAGMGGJEEDO.BJBAGFLFENN.Clone();
			break;
		case GHIGNECLBBB.PartChange:
			DMCHEKDDJBH = FAGMGGJEEDO.DMCHEKDDJBH.Clone();
			break;
		case GHIGNECLBBB.StageGun:
			BOEOKPGPDNO = FAGMGGJEEDO.BOEOKPGPDNO.Clone();
			break;
		case GHIGNECLBBB.DarkZone:
			OIEFCHGGDOL = FAGMGGJEEDO.OIEFCHGGDOL.Clone();
			break;
		case GHIGNECLBBB.DarkZoneProduct:
			CIELHKCBKIP = FAGMGGJEEDO.CIELHKCBKIP.Clone();
			break;
		case GHIGNECLBBB.PvpBattle:
			KIABPKIEMLP = FAGMGGJEEDO.KIABPKIEMLP.Clone();
			break;
		case GHIGNECLBBB.ActivityQuest:
			HMLPFKJNCMC = FAGMGGJEEDO.HMLPFKJNCMC.Clone();
			break;
		case GHIGNECLBBB.ActivityExchange:
			DKIHDHBOBKL = FAGMGGJEEDO.DKIHDHBOBKL.Clone();
			break;
		case GHIGNECLBBB.PackageOpen:
			HPCNPJDFLHO = FAGMGGJEEDO.HPCNPJDFLHO.Clone();
			break;
		case GHIGNECLBBB.PvpRefresh:
			BPEDCFOBCFE = FAGMGGJEEDO.BPEDCFOBCFE.Clone();
			break;
		case GHIGNECLBBB.ThemeLotteryLog:
			NDMJHOACHNP = FAGMGGJEEDO.NDMJHOACHNP.Clone();
			break;
		case GHIGNECLBBB.ThemeCruiseLog:
			OMIOHDEADBK = FAGMGGJEEDO.OMIOHDEADBK.Clone();
			break;
		case GHIGNECLBBB.StageSweepLog:
			EGNGPHMIAMC = FAGMGGJEEDO.EGNGPHMIAMC.Clone();
			break;
		case GHIGNECLBBB.InspirationActivateLog:
			OOPOAEHPLNJ = FAGMGGJEEDO.OOPOAEHPLNJ.Clone();
			break;
		case GHIGNECLBBB.InspirationExchangeLog:
			CBFEIFLDKJB = FAGMGGJEEDO.CBFEIFLDKJB.Clone();
			break;
		case GHIGNECLBBB.BackUserLog:
			NOGDKDOJOMB = FAGMGGJEEDO.NOGDKDOJOMB.Clone();
			break;
		case GHIGNECLBBB.BingoRewardLog:
			GEMGBPKBNJC = FAGMGGJEEDO.GEMGBPKBNJC.Clone();
			break;
		case GHIGNECLBBB.SugarLevelLog:
			OAFKOEOJHEE = FAGMGGJEEDO.OAFKOEOJHEE.Clone();
			break;
		case GHIGNECLBBB.BingoLevelLog:
			GNKJNHGFIGL = FAGMGGJEEDO.GNKJNHGFIGL.Clone();
			break;
		case GHIGNECLBBB.JumpMiniGamesLog:
			PIPGKJLFJCB = FAGMGGJEEDO.PIPGKJLFJCB.Clone();
			break;
		case GHIGNECLBBB.DispatchLog:
			GGMPBCJPNLI = FAGMGGJEEDO.GGMPBCJPNLI.Clone();
			break;
		case GHIGNECLBBB.ControlFightEndingLog:
			KBLJCNNMNLD = FAGMGGJEEDO.KBLJCNNMNLD.Clone();
			break;
		case GHIGNECLBBB.StageResetLog:
			GNJAOEAMGEI = FAGMGGJEEDO.GNJAOEAMGEI.Clone();
			break;
		case GHIGNECLBBB.TicketStageLog:
			BKKDPHAOLAK = FAGMGGJEEDO.BKKDPHAOLAK.Clone();
			break;
		case GHIGNECLBBB.CensorWordLog:
			NGGKHKHHEJG = FAGMGGJEEDO.NGGKHKHHEJG.Clone();
			break;
		case GHIGNECLBBB.GunSkinWearLog:
			FPBJIIIMABG = FAGMGGJEEDO.FPBJIIIMABG.Clone();
			break;
		case GHIGNECLBBB.DarkZoneAchievementLog:
			EGECAJHGCCM = FAGMGGJEEDO.EGECAJHGCCM.Clone();
			break;
		case GHIGNECLBBB.ItemProductLog:
			EINCFGLGAEA = FAGMGGJEEDO.EINCFGLGAEA.Clone();
			break;
		case GHIGNECLBBB.RoomExpLevelLog:
			FPEECJOFJME = FAGMGGJEEDO.FPEECJOFJME.Clone();
			break;
		case GHIGNECLBBB.GunIntimacyLog:
			EMFPKIBOOJM = FAGMGGJEEDO.EMFPKIBOOJM.Clone();
			break;
		case GHIGNECLBBB.FriendChatLog:
			FHELCOOGKAF = FAGMGGJEEDO.FHELCOOGKAF.Clone();
			break;
		case GHIGNECLBBB.DungeonExploreLog:
			CDKCJGJOGLE = FAGMGGJEEDO.CDKCJGJOGLE.Clone();
			break;
		case GHIGNECLBBB.WeaponShowRoomLog:
			LEAJANOPFJH = FAGMGGJEEDO.LEAJANOPFJH.Clone();
			break;
		case GHIGNECLBBB.MonopolyLog:
			LIMBKMJKLEI = FAGMGGJEEDO.LIMBKMJKLEI.Clone();
			break;
		case GHIGNECLBBB.ShootingMiniGamesLog:
			EKJEGGMEEHD = FAGMGGJEEDO.EKJEGGMEEHD.Clone();
			break;
		case GHIGNECLBBB.DarkzoneTalentLog:
			PIPPFOOAKHP = FAGMGGJEEDO.PIPPFOOAKHP.Clone();
			break;
		case GHIGNECLBBB.KittyCafeStaffLog:
			DFEBOJKIDCM = FAGMGGJEEDO.DFEBOJKIDCM.Clone();
			break;
		case GHIGNECLBBB.GeneralLevelLog:
			JDJOHIIPLIP = FAGMGGJEEDO.JDJOHIIPLIP.Clone();
			break;
		case GHIGNECLBBB.BirthdayChangeLog:
			AMMFOGDCPDF = FAGMGGJEEDO.AMMFOGDCPDF.Clone();
			break;
		case GHIGNECLBBB.RogueEndingLog:
			MCHPOGOMDGP = FAGMGGJEEDO.MCHPOGOMDGP.Clone();
			break;
		case GHIGNECLBBB.DarkzoneRoomQuestLog:
			PFBMANBCCGL = FAGMGGJEEDO.PFBMANBCCGL.Clone();
			break;
		case GHIGNECLBBB.GeneralMiniGamesLog:
			DDBAOBIPGMB = FAGMGGJEEDO.DDBAOBIPGMB.Clone();
			break;
		case GHIGNECLBBB.TeamBuildLog:
			IJOMFAGKDOK = FAGMGGJEEDO.IJOMFAGKDOK.Clone();
			break;
		case GHIGNECLBBB.HandMadeLog:
			EANNCBGHDDD = FAGMGGJEEDO.EANNCBGHDDD.Clone();
			break;
		case GHIGNECLBBB.PartHighAdjustLog:
			DLNEOKAIBFO = FAGMGGJEEDO.DLNEOKAIBFO.Clone();
			break;
		case GHIGNECLBBB.HandMadeScoreLog:
			CGENHHMPBOA = FAGMGGJEEDO.CGENHHMPBOA.Clone();
			break;
		case GHIGNECLBBB.DisplaySettingGunsLog:
			KKLKOLIECIJ = FAGMGGJEEDO.KKLKOLIECIJ.Clone();
			break;
		case GHIGNECLBBB.AssistantSettingGunsLog:
			IEJFGMCHPBH = FAGMGGJEEDO.IEJFGMCHPBH.Clone();
			break;
		case GHIGNECLBBB.RemouldingChipWearLog:
			IEJNDBIGALN = FAGMGGJEEDO.IEJNDBIGALN.Clone();
			break;
		case GHIGNECLBBB.RemouldChipGrowthLog:
			LIBKLBOCILG = FAGMGGJEEDO.LIBKLBOCILG.Clone();
			break;
		case GHIGNECLBBB.MotorMiniGamesLog:
			AMIHKNOGHHE = FAGMGGJEEDO.AMIHKNOGHHE.Clone();
			break;
		case GHIGNECLBBB.GeneralTalentLog:
			CCCFKLFGDNG = FAGMGGJEEDO.CCCFKLFGDNG.Clone();
			break;
		case GHIGNECLBBB.DarkzoneGeneralProgressLog:
			MJOPEMLDPOP = FAGMGGJEEDO.MJOPEMLDPOP.Clone();
			break;
		case GHIGNECLBBB.GeneralButtonOperateLog:
			CHKPOMBHHKD = FAGMGGJEEDO.CHKPOMBHHKD.Clone();
			break;
		case GHIGNECLBBB.GuildChatLog:
			IOLDELHIKFE = FAGMGGJEEDO.IOLDELHIKFE.Clone();
			break;
		case GHIGNECLBBB.FriendBlessLog:
			PBIMEEEDCHA = FAGMGGJEEDO.PBIMEEEDCHA.Clone();
			break;
		case GHIGNECLBBB.WorldBossVoteLog:
			LMHMCNPMADK = FAGMGGJEEDO.LMHMCNPMADK.Clone();
			break;
		case GHIGNECLBBB.KittyCafeStaffOptLog:
			KKEELIGIJPO = FAGMGGJEEDO.KKEELIGIJPO.Clone();
			break;
		case GHIGNECLBBB.KittyCoffeeLog:
			KKMJLODBBOB = FAGMGGJEEDO.KKMJLODBBOB.Clone();
			break;
		case GHIGNECLBBB.GeneralObjectLog:
			IFCCOKEFNAG = FAGMGGJEEDO.IFCCOKEFNAG.Clone();
			break;
		case GHIGNECLBBB.AiBuildLog:
			FCKKBOINIOP = FAGMGGJEEDO.FCKKBOINIOP.Clone();
			break;
		case GHIGNECLBBB.LobbyCharacterLog:
			JDILOPKJDHL = FAGMGGJEEDO.JDILOPKJDHL.Clone();
			break;
		case GHIGNECLBBB.LobbyMakeLog:
			BELEFPJOCJF = FAGMGGJEEDO.BELEFPJOCJF.Clone();
			break;
		case GHIGNECLBBB.LobbyDoubleLog:
			AODOGEMNMFK = FAGMGGJEEDO.AODOGEMNMFK.Clone();
			break;
		case GHIGNECLBBB.LobbyMusicLog:
			KGKEKAKEKHM = FAGMGGJEEDO.KGKEKAKEKHM.Clone();
			break;
		case GHIGNECLBBB.LobbyPhotoLog:
			IHFPEGAAGED = FAGMGGJEEDO.IHFPEGAAGED.Clone();
			break;
		case GHIGNECLBBB.LobbyEventLog:
			GLHDCKDIPJJ = FAGMGGJEEDO.GLHDCKDIPJJ.Clone();
			break;
		case GHIGNECLBBB.LobbyEditLog:
			DLGLKHFHLJO = FAGMGGJEEDO.DLGLKHFHLJO.Clone();
			break;
		case GHIGNECLBBB.ChessLevelLog:
			JGNFOPCBECI = FAGMGGJEEDO.JGNFOPCBECI.Clone();
			break;
		case GHIGNECLBBB.ChessEndingLog:
			FILHJEIMHGE = FAGMGGJEEDO.FILHJEIMHGE.Clone();
			break;
		case GHIGNECLBBB.ChessGunLog:
			NGPDFCECECF = FAGMGGJEEDO.NGPDFCECECF.Clone();
			break;
		case GHIGNECLBBB.ChessNodeLog:
			APFNGDPEJFJ = FAGMGGJEEDO.APFNGDPEJFJ.Clone();
			break;
		case GHIGNECLBBB.ChessLeaveLog:
			DCDPMDMOGLM = FAGMGGJEEDO.DCDPMDMOGLM.Clone();
			break;
		case GHIGNECLBBB.GeneralOperateLog:
			NHJHAFDMDNP = FAGMGGJEEDO.NHJHAFDMDNP.Clone();
			break;
		case GHIGNECLBBB.StoreCartLog:
			JOHEOHPDMOG = FAGMGGJEEDO.JOHEOHPDMOG.Clone();
			break;
		case GHIGNECLBBB.LobbyAvatarSwitchLog:
			BCEMMMJNKEJ = FAGMGGJEEDO.BCEMMMJNKEJ.Clone();
			break;
		case GHIGNECLBBB.TalentEntryLog:
			OGPIKEBJBFD = FAGMGGJEEDO.OGPIKEBJBFD.Clone();
			break;
		case GHIGNECLBBB.LobbyPartyNodeLog:
			FFLIPBLADED = FAGMGGJEEDO.FFLIPBLADED.Clone();
			break;
		case GHIGNECLBBB.LobbyPartyOptionLog:
			AIKMPPBFMJF = FAGMGGJEEDO.AIKMPPBFMJF.Clone();
			break;
		case GHIGNECLBBB.AppRateTriggerLog:
			OKCBJAMANPO = FAGMGGJEEDO.OKCBJAMANPO.Clone();
			break;
		case GHIGNECLBBB.LobbyMessageLog:
			GJGGMGCEFGI = FAGMGGJEEDO.GJGGMGCEFGI.Clone();
			break;
		case GHIGNECLBBB.ActivityCakeWishLog:
			MIMCFMJPPIG = FAGMGGJEEDO.MIMCFMJPPIG.Clone();
			break;
		case GHIGNECLBBB.IdlePlayLog:
			LLCKFMFFNGM = FAGMGGJEEDO.LLCKFMFFNGM.Clone();
			break;
		case GHIGNECLBBB.LobbySwimGameLog:
			OHFLAJLFKDI = FAGMGGJEEDO.OHFLAJLFKDI.Clone();
			break;
		case GHIGNECLBBB.RougeStartLog:
			LKHAKNKPECL = FAGMGGJEEDO.LKHAKNKPECL.Clone();
			break;
		case GHIGNECLBBB.RougeEndLog:
			FIAJIACBIHN = FAGMGGJEEDO.FIAJIACBIHN.Clone();
			break;
		case GHIGNECLBBB.RougeNodeLog:
			MHJBNDGPMGD = FAGMGGJEEDO.MHJBNDGPMGD.Clone();
			break;
		case GHIGNECLBBB.RougeEventLog:
			PGIGCEHDELD = FAGMGGJEEDO.PGIGCEHDELD.Clone();
			break;
		case GHIGNECLBBB.RougeCollectLog:
			PBDPDBPJFFL = FAGMGGJEEDO.PBDPDBPJFFL.Clone();
			break;
		case GHIGNECLBBB.RougeGradeLog:
			JDKJJANLPGP = FAGMGGJEEDO.JDKJJANLPGP.Clone();
			break;
		case GHIGNECLBBB.RougeTalentLog:
			AGCAKMBFAJD = FAGMGGJEEDO.AGCAKMBFAJD.Clone();
			break;
		case GHIGNECLBBB.RougeSkillLog:
			NDPLMEHMLAC = FAGMGGJEEDO.NDPLMEHMLAC.Clone();
			break;
		case GHIGNECLBBB.GrowthResetLog:
			DIGBOEEDPPP = FAGMGGJEEDO.DIGBOEEDPPP.Clone();
			break;
		case GHIGNECLBBB.LobbyAvatarClotheChangeLog:
			BIHAMKIFJEP = FAGMGGJEEDO.BIHAMKIFJEP.Clone();
			break;
		case GHIGNECLBBB.ChessShopLog:
			JONLLGHJJKO = FAGMGGJEEDO.JONLLGHJJKO.Clone();
			break;
		case GHIGNECLBBB.LobbyWishTaskLog:
			EPOPLLLCCMH = FAGMGGJEEDO.EPOPLLLCCMH.Clone();
			break;
		case GHIGNECLBBB.WhiteItemBindLog:
			KMLFCCBBMIB = FAGMGGJEEDO.KMLFCCBBMIB.Clone();
			break;
		case GHIGNECLBBB.WhiteItemDeleteLog:
			GIPAKFMOIBN = FAGMGGJEEDO.GIPAKFMOIBN.Clone();
			break;
		case GHIGNECLBBB.SupportLevelLog:
			FBDGFIMCOKI = FAGMGGJEEDO.FBDGFIMCOKI.Clone();
			break;
		case GHIGNECLBBB.SupportTeamOptLog:
			MIDFNJPDADP = FAGMGGJEEDO.MIDFNJPDADP.Clone();
			break;
		case GHIGNECLBBB.SupportChipOptLog:
			NEBBJMHMBBL = FAGMGGJEEDO.NEBBJMHMBBL.Clone();
			break;
		case GHIGNECLBBB.SupportChipLevelLog:
			EGCBLCGHLPE = FAGMGGJEEDO.EGCBLCGHLPE.Clone();
			break;
		case GHIGNECLBBB.SupportStageLog:
			INNMFCICDFO = FAGMGGJEEDO.INNMFCICDFO.Clone();
			break;
		case GHIGNECLBBB.GunSwitchLog:
			MMMHEGIBLKE = FAGMGGJEEDO.MMMHEGIBLKE.Clone();
			break;
		case GHIGNECLBBB.GuildwarExploreOptLog:
			LJILEFJGNPG = FAGMGGJEEDO.LJILEFJGNPG.Clone();
			break;
		case GHIGNECLBBB.GuildwarExploreEndingLog:
			DJFOLOANCCL = FAGMGGJEEDO.DJFOLOANCCL.Clone();
			break;
		case GHIGNECLBBB.GuildwarExploreWayLog:
			NFOMJJBJMBO = FAGMGGJEEDO.NFOMJJBJMBO.Clone();
			break;
		case GHIGNECLBBB.GuildwarPointLog:
			DJJDOALBHEO = FAGMGGJEEDO.DJJDOALBHEO.Clone();
			break;
		case GHIGNECLBBB.LobbyPlantOptLog:
			OHCGHHAIJKB = FAGMGGJEEDO.OHCGHHAIJKB.Clone();
			break;
		case GHIGNECLBBB.LobbyPlantDecorateLog:
			MJAHENEDNJC = FAGMGGJEEDO.MJAHENEDNJC.Clone();
			break;
		case GHIGNECLBBB.LobbyPlantSpotLog:
			MFIDHOHJAJA = FAGMGGJEEDO.MFIDHOHJAJA.Clone();
			break;
		case GHIGNECLBBB.LobbyCuisineChangeLog:
			MCNDDEMGJCH = FAGMGGJEEDO.MCNDDEMGJCH.Clone();
			break;
		case GHIGNECLBBB.LobbyCuisineMakeLog:
			CAAALGNLMLB = FAGMGGJEEDO.CAAALGNLMLB.Clone();
			break;
		case GHIGNECLBBB.EndlessTowerRecoverLog:
			IBLILGHPDEP = FAGMGGJEEDO.IBLILGHPDEP.Clone();
			break;
		case GHIGNECLBBB.SupportChipChangeLog:
			JAHMCNIMFEC = FAGMGGJEEDO.JAHMCNIMFEC.Clone();
			break;
		case GHIGNECLBBB.LobbyGunDutyLog:
			NMCEEEJBICF = FAGMGGJEEDO.NMCEEEJBICF.Clone();
			break;
		case GHIGNECLBBB.WeeklyShopEventLog:
			GBIINGKCOFN = FAGMGGJEEDO.GBIINGKCOFN.Clone();
			break;
		case GHIGNECLBBB.WeeklyShopLevelLog:
			NEDMGELLDCK = FAGMGGJEEDO.NEDMGELLDCK.Clone();
			break;
		case GHIGNECLBBB.WeeklyShopBuyLog:
			EPFEONKOAHP = FAGMGGJEEDO.EPFEONKOAHP.Clone();
			break;
		case GHIGNECLBBB.MayItemBindLog:
			IHMPPMMDECE = FAGMGGJEEDO.IHMPPMMDECE.Clone();
			break;
		case GHIGNECLBBB.MayWallItemLog:
			IBFDIGGDPDH = FAGMGGJEEDO.IBFDIGGDPDH.Clone();
			break;
		case GHIGNECLBBB.LobbyPlantStatusLog:
			PEOAKHBNJIE = FAGMGGJEEDO.PEOAKHBNJIE.Clone();
			break;
		case GHIGNECLBBB.EndlessTowerRankLog:
			JPPNEAJKICH = FAGMGGJEEDO.JPPNEAJKICH.Clone();
			break;
		case GHIGNECLBBB.LobbyCustomEditLog:
			EPCPCCMEJHD = FAGMGGJEEDO.EPCPCCMEJHD.Clone();
			break;
		case GHIGNECLBBB.AchievementShowLog:
			OHDPOGGLJFJ = FAGMGGJEEDO.OHDPOGGLJFJ.Clone();
			break;
		case GHIGNECLBBB.ThemeChangeLog:
			JMFCGEDFALE = FAGMGGJEEDO.JMFCGEDFALE.Clone();
			break;
		case GHIGNECLBBB.LobbyCleanEventLog:
			PIHFINPKALH = FAGMGGJEEDO.PIHFINPKALH.Clone();
			break;
		case GHIGNECLBBB.GuildwarForceSanrenLog:
			DLFHHHNGIDP = FAGMGGJEEDO.DLFHHHNGIDP.Clone();
			break;
		case GHIGNECLBBB.RazerStorePointLog:
			GPBIKIDFIDN = FAGMGGJEEDO.GPBIKIDFIDN.Clone();
			break;
		case GHIGNECLBBB.LobbyControllableLog:
			HNCEEJOLKGE = FAGMGGJEEDO.HNCEEJOLKGE.Clone();
			break;
		case GHIGNECLBBB.TalentKeyCopy:
			EFMIADPPHOO = FAGMGGJEEDO.EFMIADPPHOO.Clone();
			break;
		case GHIGNECLBBB.DarkovWorldLevelLog:
			CHCMLPJFHPB = FAGMGGJEEDO.CHCMLPJFHPB.Clone();
			break;
		case GHIGNECLBBB.DarkovExploreLevelLog:
			BEAHFNBNBKN = FAGMGGJEEDO.BEAHFNBNBKN.Clone();
			break;
		case GHIGNECLBBB.DarkovWeaponRaiseLog:
			MCJAKGJKPIH = FAGMGGJEEDO.MCJAKGJKPIH.Clone();
			break;
		case GHIGNECLBBB.EsExpertLevelLog:
			EHPABGFJOEI = FAGMGGJEEDO.EHPABGFJOEI.Clone();
			break;
		case GHIGNECLBBB.EsStoreLog:
			IGMFEBAADAB = FAGMGGJEEDO.IGMFEBAADAB.Clone();
			break;
		case GHIGNECLBBB.EsDaynightChangeLog:
			BCJIADLDBCI = FAGMGGJEEDO.BCJIADLDBCI.Clone();
			break;
		case GHIGNECLBBB.LobbyEsMedalEditLog:
			GNDFOGBNEPB = FAGMGGJEEDO.GNDFOGBNEPB.Clone();
			break;
		case GHIGNECLBBB.LobbyEsSeasonShowLog:
			JIDOLBNNNMM = FAGMGGJEEDO.JIDOLBNNNMM.Clone();
			break;
		case GHIGNECLBBB.LobbyEsLootUnlockLog:
			JBJBEKIEDJH = FAGMGGJEEDO.JBJBEKIEDJH.Clone();
			break;
		case GHIGNECLBBB.LobbyEsBackgroundChangeLog:
			JIJAOKCFEFJ = FAGMGGJEEDO.JIJAOKCFEFJ.Clone();
			break;
		case GHIGNECLBBB.DarkovExploreQuestLog:
			NOLGLDDLALG = FAGMGGJEEDO.NOLGLDDLALG.Clone();
			break;
		case GHIGNECLBBB.DarkovTechLog:
			MBLDIGHGMCI = FAGMGGJEEDO.MBLDIGHGMCI.Clone();
			break;
		case GHIGNECLBBB.DarkovItemRepairLog:
			ONGEBCADJOD = FAGMGGJEEDO.ONGEBCADJOD.Clone();
			break;
		case GHIGNECLBBB.DarkovSeasonTalentLog:
			EHILNCGOCKF = FAGMGGJEEDO.EHILNCGOCKF.Clone();
			break;
		case GHIGNECLBBB.EsExploreEndingLog:
			KDLDBKOMNHF = FAGMGGJEEDO.KDLDBKOMNHF.Clone();
			break;
		case GHIGNECLBBB.EsGunSnapshotLog:
			CMLNGAJBDIJ = FAGMGGJEEDO.CMLNGAJBDIJ.Clone();
			break;
		case GHIGNECLBBB.EsBackpackSnapshotLog:
			KKHHHMBENCI = FAGMGGJEEDO.KKHHHMBENCI.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		if (MGDDGOKJCKG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(MGDDGOKJCKG);
		}
		if (NBFEJEJDCML != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NBFEJEJDCML);
		}
		if (DEAJBJJMFKF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DEAJBJJMFKF);
		}
		if (BLKHGBEKNIH != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt64(BLKHGBEKNIH);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.UserLoginStatus)
		{
			PIDKCNDGKEF.WriteRawTag(162, 6);
			PIDKCNDGKEF.WriteMessage(FLDCKFKBDNB);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.UserLevel)
		{
			PIDKCNDGKEF.WriteRawTag(170, 6);
			PIDKCNDGKEF.WriteMessage(DFKDPJAPBHI);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ItemInfo)
		{
			PIDKCNDGKEF.WriteRawTag(178, 6);
			PIDKCNDGKEF.WriteMessage(PJEAHINODBL);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.Tutorial)
		{
			PIDKCNDGKEF.WriteRawTag(186, 6);
			PIDKCNDGKEF.WriteMessage(AIKNNEHDGEG);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunInfo)
		{
			PIDKCNDGKEF.WriteRawTag(194, 12);
			PIDKCNDGKEF.WriteMessage(PFHOELLBLBF);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunEquipInfo)
		{
			PIDKCNDGKEF.WriteRawTag(202, 12);
			PIDKCNDGKEF.WriteMessage(DGKLDKPHANE);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunWeaponInfo)
		{
			PIDKCNDGKEF.WriteRawTag(210, 12);
			PIDKCNDGKEF.WriteMessage(PIEPEAEGMFP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunWeaponPartInfo)
		{
			PIDKCNDGKEF.WriteRawTag(218, 12);
			PIDKCNDGKEF.WriteMessage(OIJJLKDMAFH);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.UavInfo)
		{
			PIDKCNDGKEF.WriteRawTag(226, 12);
			PIDKCNDGKEF.WriteMessage(CGNDEOCPECI);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.UavArmInfo)
		{
			PIDKCNDGKEF.WriteRawTag(234, 12);
			PIDKCNDGKEF.WriteMessage(GJFFPDKLADE);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.StageRecord)
		{
			PIDKCNDGKEF.WriteRawTag(130, 25);
			PIDKCNDGKEF.WriteMessage(MEFJMGAHFDG);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RankingInfo)
		{
			PIDKCNDGKEF.WriteRawTag(138, 25);
			PIDKCNDGKEF.WriteMessage(AALDMCDNJHA);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.CommonClientData)
		{
			PIDKCNDGKEF.WriteRawTag(146, 25);
			PIDKCNDGKEF.WriteMessage(GIJGNGNLHFA);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DailyReward)
		{
			PIDKCNDGKEF.WriteRawTag(154, 25);
			PIDKCNDGKEF.WriteMessage(LGNJLFGFLFM);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GuideQuest)
		{
			PIDKCNDGKEF.WriteRawTag(162, 25);
			PIDKCNDGKEF.WriteMessage(EJKJGEBJFME);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.AchievementInfo)
		{
			PIDKCNDGKEF.WriteRawTag(170, 25);
			PIDKCNDGKEF.WriteMessage(FKEEFAPCCMK);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.AchievementTag)
		{
			PIDKCNDGKEF.WriteRawTag(178, 25);
			PIDKCNDGKEF.WriteMessage(OCFGMBHFMNC);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.CommonQuest)
		{
			PIDKCNDGKEF.WriteRawTag(186, 25);
			PIDKCNDGKEF.WriteMessage(DBHDHOIBJME);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.CommonQuestPhase)
		{
			PIDKCNDGKEF.WriteRawTag(194, 25);
			PIDKCNDGKEF.WriteMessage(KJBKDFHGFJC);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.StoreRecord)
		{
			PIDKCNDGKEF.WriteRawTag(162, 31);
			PIDKCNDGKEF.WriteMessage(OBKFBOLKNKH);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.StoreRefresh)
		{
			PIDKCNDGKEF.WriteRawTag(170, 31);
			PIDKCNDGKEF.WriteMessage(BJMPIBMLOCE);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.BlackMarketRecord)
		{
			PIDKCNDGKEF.WriteRawTag(178, 31);
			PIDKCNDGKEF.WriteMessage(PIKHGLHDNJP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.Purchase)
		{
			PIDKCNDGKEF.WriteRawTag(186, 31);
			PIDKCNDGKEF.WriteMessage(FACAPLJJGKO);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.BpExpLevel)
		{
			PIDKCNDGKEF.WriteRawTag(194, 31);
			PIDKCNDGKEF.WriteMessage(LGLOPDAHNAD);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GachaRecord)
		{
			PIDKCNDGKEF.WriteRawTag(194, 37);
			PIDKCNDGKEF.WriteMessage(KCLMINFNOLL);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunGetExp)
		{
			PIDKCNDGKEF.WriteRawTag(202, 37);
			PIDKCNDGKEF.WriteMessage(JMMGFJGMHOA);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.WeaponGetExp)
		{
			PIDKCNDGKEF.WriteRawTag(210, 37);
			PIDKCNDGKEF.WriteMessage(AAKGPKOPEOK);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.Mail)
		{
			PIDKCNDGKEF.WriteRawTag(218, 37);
			PIDKCNDGKEF.WriteMessage(PPENAMBEDPK);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.CommanderSex)
		{
			PIDKCNDGKEF.WriteRawTag(226, 37);
			PIDKCNDGKEF.WriteMessage(NJCCJKFNPJP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ItemChange)
		{
			PIDKCNDGKEF.WriteRawTag(234, 37);
			PIDKCNDGKEF.WriteMessage(EIMNLGKDEHF);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.Login)
		{
			PIDKCNDGKEF.WriteRawTag(242, 37);
			PIDKCNDGKEF.WriteMessage(KCLFOJFJNDA);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.Friend)
		{
			PIDKCNDGKEF.WriteRawTag(250, 37);
			PIDKCNDGKEF.WriteMessage(MAIGBCOPHLC);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.Rename)
		{
			PIDKCNDGKEF.WriteRawTag(130, 38);
			PIDKCNDGKEF.WriteMessage(BBIDJKAPJKA);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.HeadDress)
		{
			PIDKCNDGKEF.WriteRawTag(138, 38);
			PIDKCNDGKEF.WriteMessage(GMAALOOHKAF);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.Motto)
		{
			PIDKCNDGKEF.WriteRawTag(146, 38);
			PIDKCNDGKEF.WriteMessage(PNLCKGNMCCD);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunBreak)
		{
			PIDKCNDGKEF.WriteRawTag(154, 38);
			PIDKCNDGKEF.WriteMessage(HMPPGDOBFGL);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunGrade)
		{
			PIDKCNDGKEF.WriteRawTag(162, 38);
			PIDKCNDGKEF.WriteMessage(EEFPHMEGNJB);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunTalent)
		{
			PIDKCNDGKEF.WriteRawTag(170, 38);
			PIDKCNDGKEF.WriteMessage(EBCAJHPKGOP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunFinalTalent)
		{
			PIDKCNDGKEF.WriteRawTag(178, 38);
			PIDKCNDGKEF.WriteMessage(DMEKEJABBLP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunKey)
		{
			PIDKCNDGKEF.WriteRawTag(186, 38);
			PIDKCNDGKEF.WriteMessage(IIPHPAHEKHG);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.WeaponEquip)
		{
			PIDKCNDGKEF.WriteRawTag(194, 38);
			PIDKCNDGKEF.WriteMessage(FPCMMALLFML);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.WeaponExpLevel)
		{
			PIDKCNDGKEF.WriteRawTag(202, 38);
			PIDKCNDGKEF.WriteMessage(KCOFEECMHKM);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.WeaponBreak)
		{
			PIDKCNDGKEF.WriteRawTag(210, 38);
			PIDKCNDGKEF.WriteMessage(KIFPGKKEIHP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.WeaponPolarity)
		{
			PIDKCNDGKEF.WriteRawTag(218, 38);
			PIDKCNDGKEF.WriteMessage(MDBMGANFBEJ);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ModEquip)
		{
			PIDKCNDGKEF.WriteRawTag(226, 38);
			PIDKCNDGKEF.WriteMessage(LADCBNPGKFN);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ModExpLevel)
		{
			PIDKCNDGKEF.WriteRawTag(234, 38);
			PIDKCNDGKEF.WriteMessage(FAINKFCKOFF);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ModPolarity)
		{
			PIDKCNDGKEF.WriteRawTag(242, 38);
			PIDKCNDGKEF.WriteMessage(CMAOGEAKGCA);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.PvpDefense)
		{
			PIDKCNDGKEF.WriteRawTag(250, 38);
			PIDKCNDGKEF.WriteMessage(CFNGCNIOPKF);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ExpLevel)
		{
			PIDKCNDGKEF.WriteRawTag(130, 39);
			PIDKCNDGKEF.WriteMessage(OLEOKGKHALH);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunChange)
		{
			PIDKCNDGKEF.WriteRawTag(138, 39);
			PIDKCNDGKEF.WriteMessage(AKKCIILGNNK);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.WeaponChange)
		{
			PIDKCNDGKEF.WriteRawTag(146, 39);
			PIDKCNDGKEF.WriteMessage(BJBAGFLFENN);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.PartChange)
		{
			PIDKCNDGKEF.WriteRawTag(154, 39);
			PIDKCNDGKEF.WriteMessage(DMCHEKDDJBH);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.StageGun)
		{
			PIDKCNDGKEF.WriteRawTag(162, 39);
			PIDKCNDGKEF.WriteMessage(BOEOKPGPDNO);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DarkZone)
		{
			PIDKCNDGKEF.WriteRawTag(170, 39);
			PIDKCNDGKEF.WriteMessage(OIEFCHGGDOL);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DarkZoneProduct)
		{
			PIDKCNDGKEF.WriteRawTag(178, 39);
			PIDKCNDGKEF.WriteMessage(CIELHKCBKIP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.PvpBattle)
		{
			PIDKCNDGKEF.WriteRawTag(186, 39);
			PIDKCNDGKEF.WriteMessage(KIABPKIEMLP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ActivityQuest)
		{
			PIDKCNDGKEF.WriteRawTag(194, 39);
			PIDKCNDGKEF.WriteMessage(HMLPFKJNCMC);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ActivityExchange)
		{
			PIDKCNDGKEF.WriteRawTag(202, 39);
			PIDKCNDGKEF.WriteMessage(DKIHDHBOBKL);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.PackageOpen)
		{
			PIDKCNDGKEF.WriteRawTag(210, 39);
			PIDKCNDGKEF.WriteMessage(HPCNPJDFLHO);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.PvpRefresh)
		{
			PIDKCNDGKEF.WriteRawTag(218, 39);
			PIDKCNDGKEF.WriteMessage(BPEDCFOBCFE);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ThemeLotteryLog)
		{
			PIDKCNDGKEF.WriteRawTag(226, 39);
			PIDKCNDGKEF.WriteMessage(NDMJHOACHNP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ThemeCruiseLog)
		{
			PIDKCNDGKEF.WriteRawTag(234, 39);
			PIDKCNDGKEF.WriteMessage(OMIOHDEADBK);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.StageSweepLog)
		{
			PIDKCNDGKEF.WriteRawTag(242, 39);
			PIDKCNDGKEF.WriteMessage(EGNGPHMIAMC);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.InspirationActivateLog)
		{
			PIDKCNDGKEF.WriteRawTag(250, 39);
			PIDKCNDGKEF.WriteMessage(OOPOAEHPLNJ);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.InspirationExchangeLog)
		{
			PIDKCNDGKEF.WriteRawTag(130, 40);
			PIDKCNDGKEF.WriteMessage(CBFEIFLDKJB);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.BackUserLog)
		{
			PIDKCNDGKEF.WriteRawTag(138, 40);
			PIDKCNDGKEF.WriteMessage(NOGDKDOJOMB);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.BingoRewardLog)
		{
			PIDKCNDGKEF.WriteRawTag(146, 40);
			PIDKCNDGKEF.WriteMessage(GEMGBPKBNJC);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.SugarLevelLog)
		{
			PIDKCNDGKEF.WriteRawTag(154, 40);
			PIDKCNDGKEF.WriteMessage(OAFKOEOJHEE);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.BingoLevelLog)
		{
			PIDKCNDGKEF.WriteRawTag(162, 40);
			PIDKCNDGKEF.WriteMessage(GNKJNHGFIGL);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.JumpMiniGamesLog)
		{
			PIDKCNDGKEF.WriteRawTag(170, 40);
			PIDKCNDGKEF.WriteMessage(PIPGKJLFJCB);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DispatchLog)
		{
			PIDKCNDGKEF.WriteRawTag(178, 40);
			PIDKCNDGKEF.WriteMessage(GGMPBCJPNLI);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ControlFightEndingLog)
		{
			PIDKCNDGKEF.WriteRawTag(186, 40);
			PIDKCNDGKEF.WriteMessage(KBLJCNNMNLD);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.StageResetLog)
		{
			PIDKCNDGKEF.WriteRawTag(194, 40);
			PIDKCNDGKEF.WriteMessage(GNJAOEAMGEI);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.TicketStageLog)
		{
			PIDKCNDGKEF.WriteRawTag(202, 40);
			PIDKCNDGKEF.WriteMessage(BKKDPHAOLAK);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.CensorWordLog)
		{
			PIDKCNDGKEF.WriteRawTag(210, 40);
			PIDKCNDGKEF.WriteMessage(NGGKHKHHEJG);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunSkinWearLog)
		{
			PIDKCNDGKEF.WriteRawTag(218, 40);
			PIDKCNDGKEF.WriteMessage(FPBJIIIMABG);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DarkZoneAchievementLog)
		{
			PIDKCNDGKEF.WriteRawTag(226, 40);
			PIDKCNDGKEF.WriteMessage(EGECAJHGCCM);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ItemProductLog)
		{
			PIDKCNDGKEF.WriteRawTag(234, 40);
			PIDKCNDGKEF.WriteMessage(EINCFGLGAEA);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RoomExpLevelLog)
		{
			PIDKCNDGKEF.WriteRawTag(242, 40);
			PIDKCNDGKEF.WriteMessage(FPEECJOFJME);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunIntimacyLog)
		{
			PIDKCNDGKEF.WriteRawTag(250, 40);
			PIDKCNDGKEF.WriteMessage(EMFPKIBOOJM);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.FriendChatLog)
		{
			PIDKCNDGKEF.WriteRawTag(130, 41);
			PIDKCNDGKEF.WriteMessage(FHELCOOGKAF);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DungeonExploreLog)
		{
			PIDKCNDGKEF.WriteRawTag(138, 41);
			PIDKCNDGKEF.WriteMessage(CDKCJGJOGLE);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.WeaponShowRoomLog)
		{
			PIDKCNDGKEF.WriteRawTag(146, 41);
			PIDKCNDGKEF.WriteMessage(LEAJANOPFJH);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.MonopolyLog)
		{
			PIDKCNDGKEF.WriteRawTag(154, 41);
			PIDKCNDGKEF.WriteMessage(LIMBKMJKLEI);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ShootingMiniGamesLog)
		{
			PIDKCNDGKEF.WriteRawTag(162, 41);
			PIDKCNDGKEF.WriteMessage(EKJEGGMEEHD);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DarkzoneTalentLog)
		{
			PIDKCNDGKEF.WriteRawTag(170, 41);
			PIDKCNDGKEF.WriteMessage(PIPPFOOAKHP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.KittyCafeStaffLog)
		{
			PIDKCNDGKEF.WriteRawTag(178, 41);
			PIDKCNDGKEF.WriteMessage(DFEBOJKIDCM);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GeneralLevelLog)
		{
			PIDKCNDGKEF.WriteRawTag(186, 41);
			PIDKCNDGKEF.WriteMessage(JDJOHIIPLIP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.BirthdayChangeLog)
		{
			PIDKCNDGKEF.WriteRawTag(194, 41);
			PIDKCNDGKEF.WriteMessage(AMMFOGDCPDF);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RogueEndingLog)
		{
			PIDKCNDGKEF.WriteRawTag(202, 41);
			PIDKCNDGKEF.WriteMessage(MCHPOGOMDGP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DarkzoneRoomQuestLog)
		{
			PIDKCNDGKEF.WriteRawTag(210, 41);
			PIDKCNDGKEF.WriteMessage(PFBMANBCCGL);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GeneralMiniGamesLog)
		{
			PIDKCNDGKEF.WriteRawTag(218, 41);
			PIDKCNDGKEF.WriteMessage(DDBAOBIPGMB);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.TeamBuildLog)
		{
			PIDKCNDGKEF.WriteRawTag(226, 41);
			PIDKCNDGKEF.WriteMessage(IJOMFAGKDOK);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.HandMadeLog)
		{
			PIDKCNDGKEF.WriteRawTag(234, 41);
			PIDKCNDGKEF.WriteMessage(EANNCBGHDDD);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.PartHighAdjustLog)
		{
			PIDKCNDGKEF.WriteRawTag(242, 41);
			PIDKCNDGKEF.WriteMessage(DLNEOKAIBFO);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.HandMadeScoreLog)
		{
			PIDKCNDGKEF.WriteRawTag(250, 41);
			PIDKCNDGKEF.WriteMessage(CGENHHMPBOA);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DisplaySettingGunsLog)
		{
			PIDKCNDGKEF.WriteRawTag(130, 42);
			PIDKCNDGKEF.WriteMessage(KKLKOLIECIJ);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.AssistantSettingGunsLog)
		{
			PIDKCNDGKEF.WriteRawTag(138, 42);
			PIDKCNDGKEF.WriteMessage(IEJFGMCHPBH);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RemouldingChipWearLog)
		{
			PIDKCNDGKEF.WriteRawTag(146, 42);
			PIDKCNDGKEF.WriteMessage(IEJNDBIGALN);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RemouldChipGrowthLog)
		{
			PIDKCNDGKEF.WriteRawTag(154, 42);
			PIDKCNDGKEF.WriteMessage(LIBKLBOCILG);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.MotorMiniGamesLog)
		{
			PIDKCNDGKEF.WriteRawTag(162, 42);
			PIDKCNDGKEF.WriteMessage(AMIHKNOGHHE);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GeneralTalentLog)
		{
			PIDKCNDGKEF.WriteRawTag(170, 42);
			PIDKCNDGKEF.WriteMessage(CCCFKLFGDNG);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DarkzoneGeneralProgressLog)
		{
			PIDKCNDGKEF.WriteRawTag(178, 42);
			PIDKCNDGKEF.WriteMessage(MJOPEMLDPOP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GeneralButtonOperateLog)
		{
			PIDKCNDGKEF.WriteRawTag(186, 42);
			PIDKCNDGKEF.WriteMessage(CHKPOMBHHKD);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GuildChatLog)
		{
			PIDKCNDGKEF.WriteRawTag(194, 42);
			PIDKCNDGKEF.WriteMessage(IOLDELHIKFE);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.FriendBlessLog)
		{
			PIDKCNDGKEF.WriteRawTag(202, 42);
			PIDKCNDGKEF.WriteMessage(PBIMEEEDCHA);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.WorldBossVoteLog)
		{
			PIDKCNDGKEF.WriteRawTag(210, 42);
			PIDKCNDGKEF.WriteMessage(LMHMCNPMADK);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.KittyCafeStaffOptLog)
		{
			PIDKCNDGKEF.WriteRawTag(218, 42);
			PIDKCNDGKEF.WriteMessage(KKEELIGIJPO);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.KittyCoffeeLog)
		{
			PIDKCNDGKEF.WriteRawTag(226, 42);
			PIDKCNDGKEF.WriteMessage(KKMJLODBBOB);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GeneralObjectLog)
		{
			PIDKCNDGKEF.WriteRawTag(234, 42);
			PIDKCNDGKEF.WriteMessage(IFCCOKEFNAG);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.AiBuildLog)
		{
			PIDKCNDGKEF.WriteRawTag(242, 42);
			PIDKCNDGKEF.WriteMessage(FCKKBOINIOP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyCharacterLog)
		{
			PIDKCNDGKEF.WriteRawTag(250, 42);
			PIDKCNDGKEF.WriteMessage(JDILOPKJDHL);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyMakeLog)
		{
			PIDKCNDGKEF.WriteRawTag(130, 43);
			PIDKCNDGKEF.WriteMessage(BELEFPJOCJF);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyDoubleLog)
		{
			PIDKCNDGKEF.WriteRawTag(138, 43);
			PIDKCNDGKEF.WriteMessage(AODOGEMNMFK);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyMusicLog)
		{
			PIDKCNDGKEF.WriteRawTag(146, 43);
			PIDKCNDGKEF.WriteMessage(KGKEKAKEKHM);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyPhotoLog)
		{
			PIDKCNDGKEF.WriteRawTag(154, 43);
			PIDKCNDGKEF.WriteMessage(IHFPEGAAGED);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyEventLog)
		{
			PIDKCNDGKEF.WriteRawTag(162, 43);
			PIDKCNDGKEF.WriteMessage(GLHDCKDIPJJ);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyEditLog)
		{
			PIDKCNDGKEF.WriteRawTag(170, 43);
			PIDKCNDGKEF.WriteMessage(DLGLKHFHLJO);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ChessLevelLog)
		{
			PIDKCNDGKEF.WriteRawTag(178, 43);
			PIDKCNDGKEF.WriteMessage(JGNFOPCBECI);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ChessEndingLog)
		{
			PIDKCNDGKEF.WriteRawTag(186, 43);
			PIDKCNDGKEF.WriteMessage(FILHJEIMHGE);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ChessGunLog)
		{
			PIDKCNDGKEF.WriteRawTag(194, 43);
			PIDKCNDGKEF.WriteMessage(NGPDFCECECF);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ChessNodeLog)
		{
			PIDKCNDGKEF.WriteRawTag(202, 43);
			PIDKCNDGKEF.WriteMessage(APFNGDPEJFJ);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ChessLeaveLog)
		{
			PIDKCNDGKEF.WriteRawTag(210, 43);
			PIDKCNDGKEF.WriteMessage(DCDPMDMOGLM);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GeneralOperateLog)
		{
			PIDKCNDGKEF.WriteRawTag(218, 43);
			PIDKCNDGKEF.WriteMessage(NHJHAFDMDNP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.StoreCartLog)
		{
			PIDKCNDGKEF.WriteRawTag(226, 43);
			PIDKCNDGKEF.WriteMessage(JOHEOHPDMOG);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyAvatarSwitchLog)
		{
			PIDKCNDGKEF.WriteRawTag(234, 43);
			PIDKCNDGKEF.WriteMessage(BCEMMMJNKEJ);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.TalentEntryLog)
		{
			PIDKCNDGKEF.WriteRawTag(242, 43);
			PIDKCNDGKEF.WriteMessage(OGPIKEBJBFD);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyPartyNodeLog)
		{
			PIDKCNDGKEF.WriteRawTag(250, 43);
			PIDKCNDGKEF.WriteMessage(FFLIPBLADED);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyPartyOptionLog)
		{
			PIDKCNDGKEF.WriteRawTag(130, 44);
			PIDKCNDGKEF.WriteMessage(AIKMPPBFMJF);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.AppRateTriggerLog)
		{
			PIDKCNDGKEF.WriteRawTag(138, 44);
			PIDKCNDGKEF.WriteMessage(OKCBJAMANPO);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyMessageLog)
		{
			PIDKCNDGKEF.WriteRawTag(146, 44);
			PIDKCNDGKEF.WriteMessage(GJGGMGCEFGI);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ActivityCakeWishLog)
		{
			PIDKCNDGKEF.WriteRawTag(178, 44);
			PIDKCNDGKEF.WriteMessage(MIMCFMJPPIG);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.IdlePlayLog)
		{
			PIDKCNDGKEF.WriteRawTag(186, 44);
			PIDKCNDGKEF.WriteMessage(LLCKFMFFNGM);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbySwimGameLog)
		{
			PIDKCNDGKEF.WriteRawTag(194, 44);
			PIDKCNDGKEF.WriteMessage(OHFLAJLFKDI);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RougeStartLog)
		{
			PIDKCNDGKEF.WriteRawTag(202, 44);
			PIDKCNDGKEF.WriteMessage(LKHAKNKPECL);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RougeEndLog)
		{
			PIDKCNDGKEF.WriteRawTag(210, 44);
			PIDKCNDGKEF.WriteMessage(FIAJIACBIHN);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RougeNodeLog)
		{
			PIDKCNDGKEF.WriteRawTag(218, 44);
			PIDKCNDGKEF.WriteMessage(MHJBNDGPMGD);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RougeEventLog)
		{
			PIDKCNDGKEF.WriteRawTag(226, 44);
			PIDKCNDGKEF.WriteMessage(PGIGCEHDELD);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RougeCollectLog)
		{
			PIDKCNDGKEF.WriteRawTag(234, 44);
			PIDKCNDGKEF.WriteMessage(PBDPDBPJFFL);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RougeGradeLog)
		{
			PIDKCNDGKEF.WriteRawTag(242, 44);
			PIDKCNDGKEF.WriteMessage(JDKJJANLPGP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RougeTalentLog)
		{
			PIDKCNDGKEF.WriteRawTag(250, 44);
			PIDKCNDGKEF.WriteMessage(AGCAKMBFAJD);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RougeSkillLog)
		{
			PIDKCNDGKEF.WriteRawTag(130, 45);
			PIDKCNDGKEF.WriteMessage(NDPLMEHMLAC);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GrowthResetLog)
		{
			PIDKCNDGKEF.WriteRawTag(138, 45);
			PIDKCNDGKEF.WriteMessage(DIGBOEEDPPP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyAvatarClotheChangeLog)
		{
			PIDKCNDGKEF.WriteRawTag(146, 45);
			PIDKCNDGKEF.WriteMessage(BIHAMKIFJEP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ChessShopLog)
		{
			PIDKCNDGKEF.WriteRawTag(154, 45);
			PIDKCNDGKEF.WriteMessage(JONLLGHJJKO);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyWishTaskLog)
		{
			PIDKCNDGKEF.WriteRawTag(162, 45);
			PIDKCNDGKEF.WriteMessage(EPOPLLLCCMH);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.WhiteItemBindLog)
		{
			PIDKCNDGKEF.WriteRawTag(170, 45);
			PIDKCNDGKEF.WriteMessage(KMLFCCBBMIB);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.WhiteItemDeleteLog)
		{
			PIDKCNDGKEF.WriteRawTag(178, 45);
			PIDKCNDGKEF.WriteMessage(GIPAKFMOIBN);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.SupportLevelLog)
		{
			PIDKCNDGKEF.WriteRawTag(186, 45);
			PIDKCNDGKEF.WriteMessage(FBDGFIMCOKI);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.SupportTeamOptLog)
		{
			PIDKCNDGKEF.WriteRawTag(194, 45);
			PIDKCNDGKEF.WriteMessage(MIDFNJPDADP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.SupportChipOptLog)
		{
			PIDKCNDGKEF.WriteRawTag(202, 45);
			PIDKCNDGKEF.WriteMessage(NEBBJMHMBBL);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.SupportChipLevelLog)
		{
			PIDKCNDGKEF.WriteRawTag(210, 45);
			PIDKCNDGKEF.WriteMessage(EGCBLCGHLPE);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.SupportStageLog)
		{
			PIDKCNDGKEF.WriteRawTag(218, 45);
			PIDKCNDGKEF.WriteMessage(INNMFCICDFO);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunSwitchLog)
		{
			PIDKCNDGKEF.WriteRawTag(226, 45);
			PIDKCNDGKEF.WriteMessage(MMMHEGIBLKE);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GuildwarExploreOptLog)
		{
			PIDKCNDGKEF.WriteRawTag(234, 45);
			PIDKCNDGKEF.WriteMessage(LJILEFJGNPG);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GuildwarExploreEndingLog)
		{
			PIDKCNDGKEF.WriteRawTag(242, 45);
			PIDKCNDGKEF.WriteMessage(DJFOLOANCCL);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GuildwarExploreWayLog)
		{
			PIDKCNDGKEF.WriteRawTag(250, 45);
			PIDKCNDGKEF.WriteMessage(NFOMJJBJMBO);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GuildwarPointLog)
		{
			PIDKCNDGKEF.WriteRawTag(130, 46);
			PIDKCNDGKEF.WriteMessage(DJJDOALBHEO);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyPlantOptLog)
		{
			PIDKCNDGKEF.WriteRawTag(138, 46);
			PIDKCNDGKEF.WriteMessage(OHCGHHAIJKB);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyPlantDecorateLog)
		{
			PIDKCNDGKEF.WriteRawTag(146, 46);
			PIDKCNDGKEF.WriteMessage(MJAHENEDNJC);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyPlantSpotLog)
		{
			PIDKCNDGKEF.WriteRawTag(154, 46);
			PIDKCNDGKEF.WriteMessage(MFIDHOHJAJA);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyCuisineChangeLog)
		{
			PIDKCNDGKEF.WriteRawTag(162, 46);
			PIDKCNDGKEF.WriteMessage(MCNDDEMGJCH);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyCuisineMakeLog)
		{
			PIDKCNDGKEF.WriteRawTag(170, 46);
			PIDKCNDGKEF.WriteMessage(CAAALGNLMLB);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.EndlessTowerRecoverLog)
		{
			PIDKCNDGKEF.WriteRawTag(178, 46);
			PIDKCNDGKEF.WriteMessage(IBLILGHPDEP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.SupportChipChangeLog)
		{
			PIDKCNDGKEF.WriteRawTag(186, 46);
			PIDKCNDGKEF.WriteMessage(JAHMCNIMFEC);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyGunDutyLog)
		{
			PIDKCNDGKEF.WriteRawTag(194, 46);
			PIDKCNDGKEF.WriteMessage(NMCEEEJBICF);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.WeeklyShopEventLog)
		{
			PIDKCNDGKEF.WriteRawTag(202, 46);
			PIDKCNDGKEF.WriteMessage(GBIINGKCOFN);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.WeeklyShopLevelLog)
		{
			PIDKCNDGKEF.WriteRawTag(210, 46);
			PIDKCNDGKEF.WriteMessage(NEDMGELLDCK);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.WeeklyShopBuyLog)
		{
			PIDKCNDGKEF.WriteRawTag(218, 46);
			PIDKCNDGKEF.WriteMessage(EPFEONKOAHP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.MayItemBindLog)
		{
			PIDKCNDGKEF.WriteRawTag(226, 46);
			PIDKCNDGKEF.WriteMessage(IHMPPMMDECE);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.MayWallItemLog)
		{
			PIDKCNDGKEF.WriteRawTag(234, 46);
			PIDKCNDGKEF.WriteMessage(IBFDIGGDPDH);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyPlantStatusLog)
		{
			PIDKCNDGKEF.WriteRawTag(242, 46);
			PIDKCNDGKEF.WriteMessage(PEOAKHBNJIE);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.EndlessTowerRankLog)
		{
			PIDKCNDGKEF.WriteRawTag(250, 46);
			PIDKCNDGKEF.WriteMessage(JPPNEAJKICH);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyCustomEditLog)
		{
			PIDKCNDGKEF.WriteRawTag(130, 47);
			PIDKCNDGKEF.WriteMessage(EPCPCCMEJHD);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.AchievementShowLog)
		{
			PIDKCNDGKEF.WriteRawTag(138, 47);
			PIDKCNDGKEF.WriteMessage(OHDPOGGLJFJ);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ThemeChangeLog)
		{
			PIDKCNDGKEF.WriteRawTag(146, 47);
			PIDKCNDGKEF.WriteMessage(JMFCGEDFALE);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyCleanEventLog)
		{
			PIDKCNDGKEF.WriteRawTag(154, 47);
			PIDKCNDGKEF.WriteMessage(PIHFINPKALH);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GuildwarForceSanrenLog)
		{
			PIDKCNDGKEF.WriteRawTag(162, 47);
			PIDKCNDGKEF.WriteMessage(DLFHHHNGIDP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RazerStorePointLog)
		{
			PIDKCNDGKEF.WriteRawTag(170, 47);
			PIDKCNDGKEF.WriteMessage(GPBIKIDFIDN);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyControllableLog)
		{
			PIDKCNDGKEF.WriteRawTag(178, 47);
			PIDKCNDGKEF.WriteMessage(HNCEEJOLKGE);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.TalentKeyCopy)
		{
			PIDKCNDGKEF.WriteRawTag(186, 47);
			PIDKCNDGKEF.WriteMessage(EFMIADPPHOO);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DarkovWorldLevelLog)
		{
			PIDKCNDGKEF.WriteRawTag(194, 47);
			PIDKCNDGKEF.WriteMessage(CHCMLPJFHPB);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DarkovExploreLevelLog)
		{
			PIDKCNDGKEF.WriteRawTag(202, 47);
			PIDKCNDGKEF.WriteMessage(BEAHFNBNBKN);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DarkovWeaponRaiseLog)
		{
			PIDKCNDGKEF.WriteRawTag(210, 47);
			PIDKCNDGKEF.WriteMessage(MCJAKGJKPIH);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.EsExpertLevelLog)
		{
			PIDKCNDGKEF.WriteRawTag(218, 47);
			PIDKCNDGKEF.WriteMessage(EHPABGFJOEI);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.EsStoreLog)
		{
			PIDKCNDGKEF.WriteRawTag(226, 47);
			PIDKCNDGKEF.WriteMessage(IGMFEBAADAB);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.EsDaynightChangeLog)
		{
			PIDKCNDGKEF.WriteRawTag(234, 47);
			PIDKCNDGKEF.WriteMessage(BCJIADLDBCI);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyEsMedalEditLog)
		{
			PIDKCNDGKEF.WriteRawTag(242, 47);
			PIDKCNDGKEF.WriteMessage(GNDFOGBNEPB);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyEsSeasonShowLog)
		{
			PIDKCNDGKEF.WriteRawTag(250, 47);
			PIDKCNDGKEF.WriteMessage(JIDOLBNNNMM);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyEsLootUnlockLog)
		{
			PIDKCNDGKEF.WriteRawTag(130, 48);
			PIDKCNDGKEF.WriteMessage(JBJBEKIEDJH);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyEsBackgroundChangeLog)
		{
			PIDKCNDGKEF.WriteRawTag(138, 48);
			PIDKCNDGKEF.WriteMessage(JIJAOKCFEFJ);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DarkovExploreQuestLog)
		{
			PIDKCNDGKEF.WriteRawTag(146, 48);
			PIDKCNDGKEF.WriteMessage(NOLGLDDLALG);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DarkovTechLog)
		{
			PIDKCNDGKEF.WriteRawTag(154, 48);
			PIDKCNDGKEF.WriteMessage(MBLDIGHGMCI);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DarkovItemRepairLog)
		{
			PIDKCNDGKEF.WriteRawTag(162, 48);
			PIDKCNDGKEF.WriteMessage(ONGEBCADJOD);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DarkovSeasonTalentLog)
		{
			PIDKCNDGKEF.WriteRawTag(170, 48);
			PIDKCNDGKEF.WriteMessage(EHILNCGOCKF);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.EsExploreEndingLog)
		{
			PIDKCNDGKEF.WriteRawTag(186, 48);
			PIDKCNDGKEF.WriteMessage(KDLDBKOMNHF);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.EsGunSnapshotLog)
		{
			PIDKCNDGKEF.WriteRawTag(242, 48);
			PIDKCNDGKEF.WriteMessage(CMLNGAJBDIJ);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.EsBackpackSnapshotLog)
		{
			PIDKCNDGKEF.WriteRawTag(250, 48);
			PIDKCNDGKEF.WriteMessage(KKHHHMBENCI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ALFKFDLHEGK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (MGDDGOKJCKG != 0L)
		{
			num ^= MGDDGOKJCKG.GetHashCode();
		}
		if (NBFEJEJDCML != 0)
		{
			num ^= NBFEJEJDCML.GetHashCode();
		}
		if (DEAJBJJMFKF != 0)
		{
			num ^= DEAJBJJMFKF.GetHashCode();
		}
		if (BLKHGBEKNIH != 0L)
		{
			num ^= BLKHGBEKNIH.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.UserLoginStatus)
		{
			num ^= FLDCKFKBDNB.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.UserLevel)
		{
			num ^= DFKDPJAPBHI.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ItemInfo)
		{
			num ^= PJEAHINODBL.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.Tutorial)
		{
			num ^= AIKNNEHDGEG.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunInfo)
		{
			num ^= PFHOELLBLBF.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunEquipInfo)
		{
			num ^= DGKLDKPHANE.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunWeaponInfo)
		{
			num ^= PIEPEAEGMFP.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunWeaponPartInfo)
		{
			num ^= OIJJLKDMAFH.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.UavInfo)
		{
			num ^= CGNDEOCPECI.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.UavArmInfo)
		{
			num ^= GJFFPDKLADE.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.StageRecord)
		{
			num ^= MEFJMGAHFDG.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RankingInfo)
		{
			num ^= AALDMCDNJHA.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.CommonClientData)
		{
			num ^= GIJGNGNLHFA.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DailyReward)
		{
			num ^= LGNJLFGFLFM.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GuideQuest)
		{
			num ^= EJKJGEBJFME.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.AchievementInfo)
		{
			num ^= FKEEFAPCCMK.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.AchievementTag)
		{
			num ^= OCFGMBHFMNC.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.CommonQuest)
		{
			num ^= DBHDHOIBJME.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.CommonQuestPhase)
		{
			num ^= KJBKDFHGFJC.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.StoreRecord)
		{
			num ^= OBKFBOLKNKH.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.StoreRefresh)
		{
			num ^= BJMPIBMLOCE.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.BlackMarketRecord)
		{
			num ^= PIKHGLHDNJP.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.Purchase)
		{
			num ^= FACAPLJJGKO.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.BpExpLevel)
		{
			num ^= LGLOPDAHNAD.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunGetExp)
		{
			num ^= JMMGFJGMHOA.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.WeaponGetExp)
		{
			num ^= AAKGPKOPEOK.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.Mail)
		{
			num ^= PPENAMBEDPK.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ItemChange)
		{
			num ^= EIMNLGKDEHF.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GachaRecord)
		{
			num ^= KCLMINFNOLL.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.CommanderSex)
		{
			num ^= NJCCJKFNPJP.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.Login)
		{
			num ^= KCLFOJFJNDA.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.Friend)
		{
			num ^= MAIGBCOPHLC.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.Rename)
		{
			num ^= BBIDJKAPJKA.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.HeadDress)
		{
			num ^= GMAALOOHKAF.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.Motto)
		{
			num ^= PNLCKGNMCCD.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunBreak)
		{
			num ^= HMPPGDOBFGL.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunGrade)
		{
			num ^= EEFPHMEGNJB.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunTalent)
		{
			num ^= EBCAJHPKGOP.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunFinalTalent)
		{
			num ^= DMEKEJABBLP.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunKey)
		{
			num ^= IIPHPAHEKHG.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.WeaponEquip)
		{
			num ^= FPCMMALLFML.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.WeaponExpLevel)
		{
			num ^= KCOFEECMHKM.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.WeaponBreak)
		{
			num ^= KIFPGKKEIHP.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.WeaponPolarity)
		{
			num ^= MDBMGANFBEJ.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ModEquip)
		{
			num ^= LADCBNPGKFN.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ModExpLevel)
		{
			num ^= FAINKFCKOFF.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ModPolarity)
		{
			num ^= CMAOGEAKGCA.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.PvpDefense)
		{
			num ^= CFNGCNIOPKF.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ExpLevel)
		{
			num ^= OLEOKGKHALH.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunChange)
		{
			num ^= AKKCIILGNNK.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.WeaponChange)
		{
			num ^= BJBAGFLFENN.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.PartChange)
		{
			num ^= DMCHEKDDJBH.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.StageGun)
		{
			num ^= BOEOKPGPDNO.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DarkZone)
		{
			num ^= OIEFCHGGDOL.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DarkZoneProduct)
		{
			num ^= CIELHKCBKIP.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.PvpBattle)
		{
			num ^= KIABPKIEMLP.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ActivityQuest)
		{
			num ^= HMLPFKJNCMC.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ActivityExchange)
		{
			num ^= DKIHDHBOBKL.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.PackageOpen)
		{
			num ^= HPCNPJDFLHO.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.PvpRefresh)
		{
			num ^= BPEDCFOBCFE.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ThemeLotteryLog)
		{
			num ^= NDMJHOACHNP.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ThemeCruiseLog)
		{
			num ^= OMIOHDEADBK.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.StageSweepLog)
		{
			num ^= EGNGPHMIAMC.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.InspirationActivateLog)
		{
			num ^= OOPOAEHPLNJ.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.InspirationExchangeLog)
		{
			num ^= CBFEIFLDKJB.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.BackUserLog)
		{
			num ^= NOGDKDOJOMB.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.BingoRewardLog)
		{
			num ^= GEMGBPKBNJC.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.SugarLevelLog)
		{
			num ^= OAFKOEOJHEE.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.BingoLevelLog)
		{
			num ^= GNKJNHGFIGL.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.JumpMiniGamesLog)
		{
			num ^= PIPGKJLFJCB.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DispatchLog)
		{
			num ^= GGMPBCJPNLI.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ControlFightEndingLog)
		{
			num ^= KBLJCNNMNLD.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.StageResetLog)
		{
			num ^= GNJAOEAMGEI.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.TicketStageLog)
		{
			num ^= BKKDPHAOLAK.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.CensorWordLog)
		{
			num ^= NGGKHKHHEJG.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunSkinWearLog)
		{
			num ^= FPBJIIIMABG.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DarkZoneAchievementLog)
		{
			num ^= EGECAJHGCCM.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ItemProductLog)
		{
			num ^= EINCFGLGAEA.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RoomExpLevelLog)
		{
			num ^= FPEECJOFJME.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunIntimacyLog)
		{
			num ^= EMFPKIBOOJM.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.FriendChatLog)
		{
			num ^= FHELCOOGKAF.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DungeonExploreLog)
		{
			num ^= CDKCJGJOGLE.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.WeaponShowRoomLog)
		{
			num ^= LEAJANOPFJH.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.MonopolyLog)
		{
			num ^= LIMBKMJKLEI.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ShootingMiniGamesLog)
		{
			num ^= EKJEGGMEEHD.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DarkzoneTalentLog)
		{
			num ^= PIPPFOOAKHP.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.KittyCafeStaffLog)
		{
			num ^= DFEBOJKIDCM.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GeneralLevelLog)
		{
			num ^= JDJOHIIPLIP.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.BirthdayChangeLog)
		{
			num ^= AMMFOGDCPDF.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RogueEndingLog)
		{
			num ^= MCHPOGOMDGP.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DarkzoneRoomQuestLog)
		{
			num ^= PFBMANBCCGL.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GeneralMiniGamesLog)
		{
			num ^= DDBAOBIPGMB.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.TeamBuildLog)
		{
			num ^= IJOMFAGKDOK.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.HandMadeLog)
		{
			num ^= EANNCBGHDDD.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.PartHighAdjustLog)
		{
			num ^= DLNEOKAIBFO.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.HandMadeScoreLog)
		{
			num ^= CGENHHMPBOA.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DisplaySettingGunsLog)
		{
			num ^= KKLKOLIECIJ.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.AssistantSettingGunsLog)
		{
			num ^= IEJFGMCHPBH.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RemouldingChipWearLog)
		{
			num ^= IEJNDBIGALN.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RemouldChipGrowthLog)
		{
			num ^= LIBKLBOCILG.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.MotorMiniGamesLog)
		{
			num ^= AMIHKNOGHHE.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GeneralTalentLog)
		{
			num ^= CCCFKLFGDNG.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DarkzoneGeneralProgressLog)
		{
			num ^= MJOPEMLDPOP.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GeneralButtonOperateLog)
		{
			num ^= CHKPOMBHHKD.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GuildChatLog)
		{
			num ^= IOLDELHIKFE.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.FriendBlessLog)
		{
			num ^= PBIMEEEDCHA.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.WorldBossVoteLog)
		{
			num ^= LMHMCNPMADK.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.KittyCafeStaffOptLog)
		{
			num ^= KKEELIGIJPO.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.KittyCoffeeLog)
		{
			num ^= KKMJLODBBOB.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GeneralObjectLog)
		{
			num ^= IFCCOKEFNAG.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.AiBuildLog)
		{
			num ^= FCKKBOINIOP.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyCharacterLog)
		{
			num ^= JDILOPKJDHL.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyMakeLog)
		{
			num ^= BELEFPJOCJF.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyDoubleLog)
		{
			num ^= AODOGEMNMFK.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyMusicLog)
		{
			num ^= KGKEKAKEKHM.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyPhotoLog)
		{
			num ^= IHFPEGAAGED.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyEventLog)
		{
			num ^= GLHDCKDIPJJ.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyEditLog)
		{
			num ^= DLGLKHFHLJO.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ChessLevelLog)
		{
			num ^= JGNFOPCBECI.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ChessEndingLog)
		{
			num ^= FILHJEIMHGE.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ChessGunLog)
		{
			num ^= NGPDFCECECF.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ChessNodeLog)
		{
			num ^= APFNGDPEJFJ.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ChessLeaveLog)
		{
			num ^= DCDPMDMOGLM.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GeneralOperateLog)
		{
			num ^= NHJHAFDMDNP.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.StoreCartLog)
		{
			num ^= JOHEOHPDMOG.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyAvatarSwitchLog)
		{
			num ^= BCEMMMJNKEJ.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.TalentEntryLog)
		{
			num ^= OGPIKEBJBFD.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyPartyNodeLog)
		{
			num ^= FFLIPBLADED.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyPartyOptionLog)
		{
			num ^= AIKMPPBFMJF.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.AppRateTriggerLog)
		{
			num ^= OKCBJAMANPO.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyMessageLog)
		{
			num ^= GJGGMGCEFGI.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ActivityCakeWishLog)
		{
			num ^= MIMCFMJPPIG.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.IdlePlayLog)
		{
			num ^= LLCKFMFFNGM.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbySwimGameLog)
		{
			num ^= OHFLAJLFKDI.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RougeStartLog)
		{
			num ^= LKHAKNKPECL.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RougeEndLog)
		{
			num ^= FIAJIACBIHN.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RougeNodeLog)
		{
			num ^= MHJBNDGPMGD.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RougeEventLog)
		{
			num ^= PGIGCEHDELD.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RougeCollectLog)
		{
			num ^= PBDPDBPJFFL.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RougeGradeLog)
		{
			num ^= JDKJJANLPGP.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RougeTalentLog)
		{
			num ^= AGCAKMBFAJD.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RougeSkillLog)
		{
			num ^= NDPLMEHMLAC.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GrowthResetLog)
		{
			num ^= DIGBOEEDPPP.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyAvatarClotheChangeLog)
		{
			num ^= BIHAMKIFJEP.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ChessShopLog)
		{
			num ^= JONLLGHJJKO.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyWishTaskLog)
		{
			num ^= EPOPLLLCCMH.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.WhiteItemBindLog)
		{
			num ^= KMLFCCBBMIB.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.WhiteItemDeleteLog)
		{
			num ^= GIPAKFMOIBN.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.SupportLevelLog)
		{
			num ^= FBDGFIMCOKI.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.SupportTeamOptLog)
		{
			num ^= MIDFNJPDADP.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.SupportChipOptLog)
		{
			num ^= NEBBJMHMBBL.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.SupportChipLevelLog)
		{
			num ^= EGCBLCGHLPE.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.SupportStageLog)
		{
			num ^= INNMFCICDFO.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunSwitchLog)
		{
			num ^= MMMHEGIBLKE.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GuildwarExploreOptLog)
		{
			num ^= LJILEFJGNPG.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GuildwarExploreEndingLog)
		{
			num ^= DJFOLOANCCL.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GuildwarExploreWayLog)
		{
			num ^= NFOMJJBJMBO.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GuildwarPointLog)
		{
			num ^= DJJDOALBHEO.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyPlantOptLog)
		{
			num ^= OHCGHHAIJKB.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyPlantDecorateLog)
		{
			num ^= MJAHENEDNJC.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyPlantSpotLog)
		{
			num ^= MFIDHOHJAJA.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyCuisineChangeLog)
		{
			num ^= MCNDDEMGJCH.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyCuisineMakeLog)
		{
			num ^= CAAALGNLMLB.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.EndlessTowerRecoverLog)
		{
			num ^= IBLILGHPDEP.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.SupportChipChangeLog)
		{
			num ^= JAHMCNIMFEC.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyGunDutyLog)
		{
			num ^= NMCEEEJBICF.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.WeeklyShopEventLog)
		{
			num ^= GBIINGKCOFN.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.WeeklyShopLevelLog)
		{
			num ^= NEDMGELLDCK.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.WeeklyShopBuyLog)
		{
			num ^= EPFEONKOAHP.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.MayItemBindLog)
		{
			num ^= IHMPPMMDECE.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.MayWallItemLog)
		{
			num ^= IBFDIGGDPDH.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyPlantStatusLog)
		{
			num ^= PEOAKHBNJIE.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.EndlessTowerRankLog)
		{
			num ^= JPPNEAJKICH.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyCustomEditLog)
		{
			num ^= EPCPCCMEJHD.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.AchievementShowLog)
		{
			num ^= OHDPOGGLJFJ.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ThemeChangeLog)
		{
			num ^= JMFCGEDFALE.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyCleanEventLog)
		{
			num ^= PIHFINPKALH.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GuildwarForceSanrenLog)
		{
			num ^= DLFHHHNGIDP.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RazerStorePointLog)
		{
			num ^= GPBIKIDFIDN.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyControllableLog)
		{
			num ^= HNCEEJOLKGE.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.TalentKeyCopy)
		{
			num ^= EFMIADPPHOO.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DarkovWorldLevelLog)
		{
			num ^= CHCMLPJFHPB.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DarkovExploreLevelLog)
		{
			num ^= BEAHFNBNBKN.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DarkovWeaponRaiseLog)
		{
			num ^= MCJAKGJKPIH.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.EsExpertLevelLog)
		{
			num ^= EHPABGFJOEI.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.EsStoreLog)
		{
			num ^= IGMFEBAADAB.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.EsDaynightChangeLog)
		{
			num ^= BCJIADLDBCI.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyEsMedalEditLog)
		{
			num ^= GNDFOGBNEPB.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyEsSeasonShowLog)
		{
			num ^= JIDOLBNNNMM.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyEsLootUnlockLog)
		{
			num ^= JBJBEKIEDJH.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyEsBackgroundChangeLog)
		{
			num ^= JIJAOKCFEFJ.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DarkovExploreQuestLog)
		{
			num ^= NOLGLDDLALG.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DarkovTechLog)
		{
			num ^= MBLDIGHGMCI.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DarkovItemRepairLog)
		{
			num ^= ONGEBCADJOD.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DarkovSeasonTalentLog)
		{
			num ^= EHILNCGOCKF.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.EsExploreEndingLog)
		{
			num ^= KDLDBKOMNHF.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.EsGunSnapshotLog)
		{
			num ^= CMLNGAJBDIJ.GetHashCode();
		}
		if (AHBLBCPDILL == GHIGNECLBBB.EsBackpackSnapshotLog)
		{
			num ^= KKHHHMBENCI.GetHashCode();
		}
		num ^= (int)AHBLBCPDILL;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (EEKPIJAHOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		if (MGDDGOKJCKG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MGDDGOKJCKG);
		}
		if (NBFEJEJDCML != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NBFEJEJDCML);
		}
		if (DEAJBJJMFKF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DEAJBJJMFKF);
		}
		if (BLKHGBEKNIH != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(BLKHGBEKNIH);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.UserLoginStatus)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FLDCKFKBDNB);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.UserLevel)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DFKDPJAPBHI);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ItemInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PJEAHINODBL);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.Tutorial)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(AIKNNEHDGEG);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PFHOELLBLBF);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunEquipInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DGKLDKPHANE);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunWeaponInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PIEPEAEGMFP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunWeaponPartInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(OIJJLKDMAFH);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.UavInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CGNDEOCPECI);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.UavArmInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GJFFPDKLADE);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.StageRecord)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MEFJMGAHFDG);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RankingInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(AALDMCDNJHA);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.CommonClientData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GIJGNGNLHFA);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DailyReward)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(LGNJLFGFLFM);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GuideQuest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EJKJGEBJFME);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.AchievementInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FKEEFAPCCMK);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.AchievementTag)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(OCFGMBHFMNC);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.CommonQuest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DBHDHOIBJME);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.CommonQuestPhase)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KJBKDFHGFJC);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.StoreRecord)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(OBKFBOLKNKH);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.StoreRefresh)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BJMPIBMLOCE);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.BlackMarketRecord)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PIKHGLHDNJP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.Purchase)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FACAPLJJGKO);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.BpExpLevel)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(LGLOPDAHNAD);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunGetExp)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JMMGFJGMHOA);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.WeaponGetExp)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(AAKGPKOPEOK);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.Mail)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PPENAMBEDPK);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ItemChange)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EIMNLGKDEHF);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GachaRecord)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KCLMINFNOLL);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.CommanderSex)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NJCCJKFNPJP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.Login)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KCLFOJFJNDA);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.Friend)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MAIGBCOPHLC);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.Rename)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BBIDJKAPJKA);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.HeadDress)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GMAALOOHKAF);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.Motto)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PNLCKGNMCCD);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunBreak)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(HMPPGDOBFGL);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunGrade)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EEFPHMEGNJB);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunTalent)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EBCAJHPKGOP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunFinalTalent)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DMEKEJABBLP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunKey)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(IIPHPAHEKHG);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.WeaponEquip)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FPCMMALLFML);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.WeaponExpLevel)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KCOFEECMHKM);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.WeaponBreak)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KIFPGKKEIHP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.WeaponPolarity)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MDBMGANFBEJ);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ModEquip)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(LADCBNPGKFN);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ModExpLevel)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FAINKFCKOFF);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ModPolarity)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CMAOGEAKGCA);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.PvpDefense)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CFNGCNIOPKF);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ExpLevel)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(OLEOKGKHALH);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunChange)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(AKKCIILGNNK);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.WeaponChange)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BJBAGFLFENN);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.PartChange)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DMCHEKDDJBH);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.StageGun)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BOEOKPGPDNO);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DarkZone)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(OIEFCHGGDOL);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DarkZoneProduct)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CIELHKCBKIP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.PvpBattle)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KIABPKIEMLP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ActivityQuest)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(HMLPFKJNCMC);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ActivityExchange)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DKIHDHBOBKL);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.PackageOpen)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(HPCNPJDFLHO);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.PvpRefresh)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BPEDCFOBCFE);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ThemeLotteryLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NDMJHOACHNP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ThemeCruiseLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(OMIOHDEADBK);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.StageSweepLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EGNGPHMIAMC);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.InspirationActivateLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(OOPOAEHPLNJ);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.InspirationExchangeLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CBFEIFLDKJB);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.BackUserLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NOGDKDOJOMB);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.BingoRewardLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GEMGBPKBNJC);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.SugarLevelLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(OAFKOEOJHEE);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.BingoLevelLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GNKJNHGFIGL);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.JumpMiniGamesLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PIPGKJLFJCB);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DispatchLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GGMPBCJPNLI);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ControlFightEndingLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KBLJCNNMNLD);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.StageResetLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GNJAOEAMGEI);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.TicketStageLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BKKDPHAOLAK);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.CensorWordLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NGGKHKHHEJG);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunSkinWearLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FPBJIIIMABG);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DarkZoneAchievementLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EGECAJHGCCM);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ItemProductLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EINCFGLGAEA);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RoomExpLevelLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FPEECJOFJME);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunIntimacyLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EMFPKIBOOJM);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.FriendChatLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FHELCOOGKAF);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DungeonExploreLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CDKCJGJOGLE);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.WeaponShowRoomLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(LEAJANOPFJH);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.MonopolyLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(LIMBKMJKLEI);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ShootingMiniGamesLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EKJEGGMEEHD);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DarkzoneTalentLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PIPPFOOAKHP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.KittyCafeStaffLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DFEBOJKIDCM);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GeneralLevelLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JDJOHIIPLIP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.BirthdayChangeLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(AMMFOGDCPDF);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RogueEndingLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MCHPOGOMDGP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DarkzoneRoomQuestLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PFBMANBCCGL);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GeneralMiniGamesLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DDBAOBIPGMB);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.TeamBuildLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(IJOMFAGKDOK);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.HandMadeLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EANNCBGHDDD);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.PartHighAdjustLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DLNEOKAIBFO);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.HandMadeScoreLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CGENHHMPBOA);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DisplaySettingGunsLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KKLKOLIECIJ);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.AssistantSettingGunsLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(IEJFGMCHPBH);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RemouldingChipWearLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(IEJNDBIGALN);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RemouldChipGrowthLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(LIBKLBOCILG);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.MotorMiniGamesLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(AMIHKNOGHHE);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GeneralTalentLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CCCFKLFGDNG);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DarkzoneGeneralProgressLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MJOPEMLDPOP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GeneralButtonOperateLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CHKPOMBHHKD);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GuildChatLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(IOLDELHIKFE);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.FriendBlessLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PBIMEEEDCHA);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.WorldBossVoteLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(LMHMCNPMADK);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.KittyCafeStaffOptLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KKEELIGIJPO);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.KittyCoffeeLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KKMJLODBBOB);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GeneralObjectLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(IFCCOKEFNAG);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.AiBuildLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FCKKBOINIOP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyCharacterLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JDILOPKJDHL);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyMakeLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BELEFPJOCJF);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyDoubleLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(AODOGEMNMFK);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyMusicLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KGKEKAKEKHM);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyPhotoLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(IHFPEGAAGED);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyEventLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GLHDCKDIPJJ);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyEditLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DLGLKHFHLJO);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ChessLevelLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JGNFOPCBECI);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ChessEndingLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FILHJEIMHGE);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ChessGunLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NGPDFCECECF);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ChessNodeLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(APFNGDPEJFJ);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ChessLeaveLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DCDPMDMOGLM);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GeneralOperateLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NHJHAFDMDNP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.StoreCartLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JOHEOHPDMOG);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyAvatarSwitchLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BCEMMMJNKEJ);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.TalentEntryLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(OGPIKEBJBFD);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyPartyNodeLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FFLIPBLADED);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyPartyOptionLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(AIKMPPBFMJF);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.AppRateTriggerLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(OKCBJAMANPO);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyMessageLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GJGGMGCEFGI);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ActivityCakeWishLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MIMCFMJPPIG);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.IdlePlayLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(LLCKFMFFNGM);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbySwimGameLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(OHFLAJLFKDI);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RougeStartLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(LKHAKNKPECL);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RougeEndLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FIAJIACBIHN);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RougeNodeLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MHJBNDGPMGD);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RougeEventLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PGIGCEHDELD);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RougeCollectLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PBDPDBPJFFL);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RougeGradeLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JDKJJANLPGP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RougeTalentLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(AGCAKMBFAJD);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RougeSkillLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NDPLMEHMLAC);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GrowthResetLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DIGBOEEDPPP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyAvatarClotheChangeLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BIHAMKIFJEP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ChessShopLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JONLLGHJJKO);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyWishTaskLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EPOPLLLCCMH);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.WhiteItemBindLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KMLFCCBBMIB);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.WhiteItemDeleteLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GIPAKFMOIBN);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.SupportLevelLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FBDGFIMCOKI);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.SupportTeamOptLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MIDFNJPDADP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.SupportChipOptLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NEBBJMHMBBL);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.SupportChipLevelLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EGCBLCGHLPE);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.SupportStageLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(INNMFCICDFO);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GunSwitchLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MMMHEGIBLKE);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GuildwarExploreOptLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(LJILEFJGNPG);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GuildwarExploreEndingLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DJFOLOANCCL);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GuildwarExploreWayLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NFOMJJBJMBO);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GuildwarPointLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DJJDOALBHEO);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyPlantOptLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(OHCGHHAIJKB);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyPlantDecorateLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MJAHENEDNJC);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyPlantSpotLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MFIDHOHJAJA);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyCuisineChangeLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MCNDDEMGJCH);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyCuisineMakeLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CAAALGNLMLB);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.EndlessTowerRecoverLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(IBLILGHPDEP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.SupportChipChangeLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JAHMCNIMFEC);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyGunDutyLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NMCEEEJBICF);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.WeeklyShopEventLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GBIINGKCOFN);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.WeeklyShopLevelLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NEDMGELLDCK);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.WeeklyShopBuyLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EPFEONKOAHP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.MayItemBindLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(IHMPPMMDECE);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.MayWallItemLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(IBFDIGGDPDH);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyPlantStatusLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PEOAKHBNJIE);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.EndlessTowerRankLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JPPNEAJKICH);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyCustomEditLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EPCPCCMEJHD);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.AchievementShowLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(OHDPOGGLJFJ);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.ThemeChangeLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JMFCGEDFALE);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyCleanEventLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PIHFINPKALH);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.GuildwarForceSanrenLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DLFHHHNGIDP);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.RazerStorePointLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GPBIKIDFIDN);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyControllableLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(HNCEEJOLKGE);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.TalentKeyCopy)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EFMIADPPHOO);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DarkovWorldLevelLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CHCMLPJFHPB);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DarkovExploreLevelLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BEAHFNBNBKN);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DarkovWeaponRaiseLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MCJAKGJKPIH);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.EsExpertLevelLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EHPABGFJOEI);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.EsStoreLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(IGMFEBAADAB);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.EsDaynightChangeLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BCJIADLDBCI);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyEsMedalEditLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GNDFOGBNEPB);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyEsSeasonShowLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JIDOLBNNNMM);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyEsLootUnlockLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JBJBEKIEDJH);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.LobbyEsBackgroundChangeLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JIJAOKCFEFJ);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DarkovExploreQuestLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NOLGLDDLALG);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DarkovTechLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MBLDIGHGMCI);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DarkovItemRepairLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(ONGEBCADJOD);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.DarkovSeasonTalentLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EHILNCGOCKF);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.EsExploreEndingLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KDLDBKOMNHF);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.EsGunSnapshotLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CMLNGAJBDIJ);
		}
		if (AHBLBCPDILL == GHIGNECLBBB.EsBackpackSnapshotLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KKHHHMBENCI);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ALFKFDLHEGK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
		{
			EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
		}
		if (FAGMGGJEEDO.MGDDGOKJCKG != 0L)
		{
			MGDDGOKJCKG = FAGMGGJEEDO.MGDDGOKJCKG;
		}
		if (FAGMGGJEEDO.NBFEJEJDCML != 0)
		{
			NBFEJEJDCML = FAGMGGJEEDO.NBFEJEJDCML;
		}
		if (FAGMGGJEEDO.DEAJBJJMFKF != 0)
		{
			DEAJBJJMFKF = FAGMGGJEEDO.DEAJBJJMFKF;
		}
		if (FAGMGGJEEDO.BLKHGBEKNIH != 0L)
		{
			BLKHGBEKNIH = FAGMGGJEEDO.BLKHGBEKNIH;
		}
		switch (FAGMGGJEEDO.IHBCKEAHHBA)
		{
		case GHIGNECLBBB.UserLoginStatus:
			if (FLDCKFKBDNB == null)
			{
				FLDCKFKBDNB = new NFLOIINEBLO();
			}
			FLDCKFKBDNB.MergeFrom(FAGMGGJEEDO.FLDCKFKBDNB);
			break;
		case GHIGNECLBBB.UserLevel:
			if (DFKDPJAPBHI == null)
			{
				DFKDPJAPBHI = new NILKGGPDICH();
			}
			DFKDPJAPBHI.MergeFrom(FAGMGGJEEDO.DFKDPJAPBHI);
			break;
		case GHIGNECLBBB.ItemInfo:
			if (PJEAHINODBL == null)
			{
				PJEAHINODBL = new NIKBICBFEGP();
			}
			PJEAHINODBL.MergeFrom(FAGMGGJEEDO.PJEAHINODBL);
			break;
		case GHIGNECLBBB.Tutorial:
			if (AIKNNEHDGEG == null)
			{
				AIKNNEHDGEG = new KKNFMINMJOG();
			}
			AIKNNEHDGEG.MergeFrom(FAGMGGJEEDO.AIKNNEHDGEG);
			break;
		case GHIGNECLBBB.GunInfo:
			if (PFHOELLBLBF == null)
			{
				PFHOELLBLBF = new DBHFEAMBCPG();
			}
			PFHOELLBLBF.MergeFrom(FAGMGGJEEDO.PFHOELLBLBF);
			break;
		case GHIGNECLBBB.GunEquipInfo:
			if (DGKLDKPHANE == null)
			{
				DGKLDKPHANE = new LCAAHPPIOEB();
			}
			DGKLDKPHANE.MergeFrom(FAGMGGJEEDO.DGKLDKPHANE);
			break;
		case GHIGNECLBBB.GunWeaponInfo:
			if (PIEPEAEGMFP == null)
			{
				PIEPEAEGMFP = new NBIFAGBNPND();
			}
			PIEPEAEGMFP.MergeFrom(FAGMGGJEEDO.PIEPEAEGMFP);
			break;
		case GHIGNECLBBB.GunWeaponPartInfo:
			if (OIJJLKDMAFH == null)
			{
				OIJJLKDMAFH = new LICLPHCJIFO();
			}
			OIJJLKDMAFH.MergeFrom(FAGMGGJEEDO.OIJJLKDMAFH);
			break;
		case GHIGNECLBBB.UavInfo:
			if (CGNDEOCPECI == null)
			{
				CGNDEOCPECI = new IHDLDMMLMHN();
			}
			CGNDEOCPECI.MergeFrom(FAGMGGJEEDO.CGNDEOCPECI);
			break;
		case GHIGNECLBBB.UavArmInfo:
			if (GJFFPDKLADE == null)
			{
				GJFFPDKLADE = new EPFLFBHLLDC();
			}
			GJFFPDKLADE.MergeFrom(FAGMGGJEEDO.GJFFPDKLADE);
			break;
		case GHIGNECLBBB.StageRecord:
			if (MEFJMGAHFDG == null)
			{
				MEFJMGAHFDG = new HJHCAIOOELM();
			}
			MEFJMGAHFDG.MergeFrom(FAGMGGJEEDO.MEFJMGAHFDG);
			break;
		case GHIGNECLBBB.RankingInfo:
			if (AALDMCDNJHA == null)
			{
				AALDMCDNJHA = new CHFJBIJCNLM();
			}
			AALDMCDNJHA.MergeFrom(FAGMGGJEEDO.AALDMCDNJHA);
			break;
		case GHIGNECLBBB.CommonClientData:
			if (GIJGNGNLHFA == null)
			{
				GIJGNGNLHFA = new CJNBPAHOFBC();
			}
			GIJGNGNLHFA.MergeFrom(FAGMGGJEEDO.GIJGNGNLHFA);
			break;
		case GHIGNECLBBB.DailyReward:
			if (LGNJLFGFLFM == null)
			{
				LGNJLFGFLFM = new AACOIFFIILL();
			}
			LGNJLFGFLFM.MergeFrom(FAGMGGJEEDO.LGNJLFGFLFM);
			break;
		case GHIGNECLBBB.GuideQuest:
			if (EJKJGEBJFME == null)
			{
				EJKJGEBJFME = new MLEPJLMNBJJ();
			}
			EJKJGEBJFME.MergeFrom(FAGMGGJEEDO.EJKJGEBJFME);
			break;
		case GHIGNECLBBB.AchievementInfo:
			if (FKEEFAPCCMK == null)
			{
				FKEEFAPCCMK = new DBFOKKPHFAL();
			}
			FKEEFAPCCMK.MergeFrom(FAGMGGJEEDO.FKEEFAPCCMK);
			break;
		case GHIGNECLBBB.AchievementTag:
			if (OCFGMBHFMNC == null)
			{
				OCFGMBHFMNC = new OFEMLGHCIGK();
			}
			OCFGMBHFMNC.MergeFrom(FAGMGGJEEDO.OCFGMBHFMNC);
			break;
		case GHIGNECLBBB.CommonQuest:
			if (DBHDHOIBJME == null)
			{
				DBHDHOIBJME = new MFJPAJCFKMP();
			}
			DBHDHOIBJME.MergeFrom(FAGMGGJEEDO.DBHDHOIBJME);
			break;
		case GHIGNECLBBB.CommonQuestPhase:
			if (KJBKDFHGFJC == null)
			{
				KJBKDFHGFJC = new DJELBIPJLPJ();
			}
			KJBKDFHGFJC.MergeFrom(FAGMGGJEEDO.KJBKDFHGFJC);
			break;
		case GHIGNECLBBB.StoreRecord:
			if (OBKFBOLKNKH == null)
			{
				OBKFBOLKNKH = new KNBKMMNDPLH();
			}
			OBKFBOLKNKH.MergeFrom(FAGMGGJEEDO.OBKFBOLKNKH);
			break;
		case GHIGNECLBBB.StoreRefresh:
			if (BJMPIBMLOCE == null)
			{
				BJMPIBMLOCE = new HFHOLAIEAIJ();
			}
			BJMPIBMLOCE.MergeFrom(FAGMGGJEEDO.BJMPIBMLOCE);
			break;
		case GHIGNECLBBB.BlackMarketRecord:
			if (PIKHGLHDNJP == null)
			{
				PIKHGLHDNJP = new MOOIKLHJGBI();
			}
			PIKHGLHDNJP.MergeFrom(FAGMGGJEEDO.PIKHGLHDNJP);
			break;
		case GHIGNECLBBB.Purchase:
			if (FACAPLJJGKO == null)
			{
				FACAPLJJGKO = new MGEJBKEPDDG();
			}
			FACAPLJJGKO.MergeFrom(FAGMGGJEEDO.FACAPLJJGKO);
			break;
		case GHIGNECLBBB.BpExpLevel:
			if (LGLOPDAHNAD == null)
			{
				LGLOPDAHNAD = new PNGFGNKEPAF();
			}
			LGLOPDAHNAD.MergeFrom(FAGMGGJEEDO.LGLOPDAHNAD);
			break;
		case GHIGNECLBBB.GunGetExp:
			if (JMMGFJGMHOA == null)
			{
				JMMGFJGMHOA = new ABPMODFNFHI();
			}
			JMMGFJGMHOA.MergeFrom(FAGMGGJEEDO.JMMGFJGMHOA);
			break;
		case GHIGNECLBBB.WeaponGetExp:
			if (AAKGPKOPEOK == null)
			{
				AAKGPKOPEOK = new DCFDCADKEDI();
			}
			AAKGPKOPEOK.MergeFrom(FAGMGGJEEDO.AAKGPKOPEOK);
			break;
		case GHIGNECLBBB.Mail:
			if (PPENAMBEDPK == null)
			{
				PPENAMBEDPK = new DFLEHOOHNLI();
			}
			PPENAMBEDPK.MergeFrom(FAGMGGJEEDO.PPENAMBEDPK);
			break;
		case GHIGNECLBBB.ItemChange:
			if (EIMNLGKDEHF == null)
			{
				EIMNLGKDEHF = new BJEKJOKCGGJ();
			}
			EIMNLGKDEHF.MergeFrom(FAGMGGJEEDO.EIMNLGKDEHF);
			break;
		case GHIGNECLBBB.GachaRecord:
			if (KCLMINFNOLL == null)
			{
				KCLMINFNOLL = new CNMFMJMLNDL();
			}
			KCLMINFNOLL.MergeFrom(FAGMGGJEEDO.KCLMINFNOLL);
			break;
		case GHIGNECLBBB.CommanderSex:
			if (NJCCJKFNPJP == null)
			{
				NJCCJKFNPJP = new KKHEIOKOLFI();
			}
			NJCCJKFNPJP.MergeFrom(FAGMGGJEEDO.NJCCJKFNPJP);
			break;
		case GHIGNECLBBB.Login:
			if (KCLFOJFJNDA == null)
			{
				KCLFOJFJNDA = new KMNLHIIFECO();
			}
			KCLFOJFJNDA.MergeFrom(FAGMGGJEEDO.KCLFOJFJNDA);
			break;
		case GHIGNECLBBB.Friend:
			if (MAIGBCOPHLC == null)
			{
				MAIGBCOPHLC = new DDCMGCAKIFD();
			}
			MAIGBCOPHLC.MergeFrom(FAGMGGJEEDO.MAIGBCOPHLC);
			break;
		case GHIGNECLBBB.Rename:
			if (BBIDJKAPJKA == null)
			{
				BBIDJKAPJKA = new EKBAKAELGJB();
			}
			BBIDJKAPJKA.MergeFrom(FAGMGGJEEDO.BBIDJKAPJKA);
			break;
		case GHIGNECLBBB.HeadDress:
			if (GMAALOOHKAF == null)
			{
				GMAALOOHKAF = new NPFNOAJMOMD();
			}
			GMAALOOHKAF.MergeFrom(FAGMGGJEEDO.GMAALOOHKAF);
			break;
		case GHIGNECLBBB.Motto:
			if (PNLCKGNMCCD == null)
			{
				PNLCKGNMCCD = new LEDCBKLDDIH();
			}
			PNLCKGNMCCD.MergeFrom(FAGMGGJEEDO.PNLCKGNMCCD);
			break;
		case GHIGNECLBBB.GunBreak:
			if (HMPPGDOBFGL == null)
			{
				HMPPGDOBFGL = new FLAGOJOCOCP();
			}
			HMPPGDOBFGL.MergeFrom(FAGMGGJEEDO.HMPPGDOBFGL);
			break;
		case GHIGNECLBBB.GunGrade:
			if (EEFPHMEGNJB == null)
			{
				EEFPHMEGNJB = new CDDDMDEJKLD();
			}
			EEFPHMEGNJB.MergeFrom(FAGMGGJEEDO.EEFPHMEGNJB);
			break;
		case GHIGNECLBBB.GunTalent:
			if (EBCAJHPKGOP == null)
			{
				EBCAJHPKGOP = new FBJDGLBPBAC();
			}
			EBCAJHPKGOP.MergeFrom(FAGMGGJEEDO.EBCAJHPKGOP);
			break;
		case GHIGNECLBBB.GunFinalTalent:
			if (DMEKEJABBLP == null)
			{
				DMEKEJABBLP = new GCGDBOBDPME();
			}
			DMEKEJABBLP.MergeFrom(FAGMGGJEEDO.DMEKEJABBLP);
			break;
		case GHIGNECLBBB.GunKey:
			if (IIPHPAHEKHG == null)
			{
				IIPHPAHEKHG = new OCMJBICKEDE();
			}
			IIPHPAHEKHG.MergeFrom(FAGMGGJEEDO.IIPHPAHEKHG);
			break;
		case GHIGNECLBBB.WeaponEquip:
			if (FPCMMALLFML == null)
			{
				FPCMMALLFML = new BIMNOJKJCFK();
			}
			FPCMMALLFML.MergeFrom(FAGMGGJEEDO.FPCMMALLFML);
			break;
		case GHIGNECLBBB.WeaponExpLevel:
			if (KCOFEECMHKM == null)
			{
				KCOFEECMHKM = new HGCKALMLIMK();
			}
			KCOFEECMHKM.MergeFrom(FAGMGGJEEDO.KCOFEECMHKM);
			break;
		case GHIGNECLBBB.WeaponBreak:
			if (KIFPGKKEIHP == null)
			{
				KIFPGKKEIHP = new EJMOEFLLOFH();
			}
			KIFPGKKEIHP.MergeFrom(FAGMGGJEEDO.KIFPGKKEIHP);
			break;
		case GHIGNECLBBB.WeaponPolarity:
			if (MDBMGANFBEJ == null)
			{
				MDBMGANFBEJ = new OAJFPMPCEOM();
			}
			MDBMGANFBEJ.MergeFrom(FAGMGGJEEDO.MDBMGANFBEJ);
			break;
		case GHIGNECLBBB.ModEquip:
			if (LADCBNPGKFN == null)
			{
				LADCBNPGKFN = new MGNDBIPAODM();
			}
			LADCBNPGKFN.MergeFrom(FAGMGGJEEDO.LADCBNPGKFN);
			break;
		case GHIGNECLBBB.ModExpLevel:
			if (FAINKFCKOFF == null)
			{
				FAINKFCKOFF = new FLFFDKJFHML();
			}
			FAINKFCKOFF.MergeFrom(FAGMGGJEEDO.FAINKFCKOFF);
			break;
		case GHIGNECLBBB.ModPolarity:
			if (CMAOGEAKGCA == null)
			{
				CMAOGEAKGCA = new PFDJJDMDPMK();
			}
			CMAOGEAKGCA.MergeFrom(FAGMGGJEEDO.CMAOGEAKGCA);
			break;
		case GHIGNECLBBB.PvpDefense:
			if (CFNGCNIOPKF == null)
			{
				CFNGCNIOPKF = new KABICGDJDEB();
			}
			CFNGCNIOPKF.MergeFrom(FAGMGGJEEDO.CFNGCNIOPKF);
			break;
		case GHIGNECLBBB.ExpLevel:
			if (OLEOKGKHALH == null)
			{
				OLEOKGKHALH = new LMJGLDDIGNI();
			}
			OLEOKGKHALH.MergeFrom(FAGMGGJEEDO.OLEOKGKHALH);
			break;
		case GHIGNECLBBB.GunChange:
			if (AKKCIILGNNK == null)
			{
				AKKCIILGNNK = new NINGNBAELJK();
			}
			AKKCIILGNNK.MergeFrom(FAGMGGJEEDO.AKKCIILGNNK);
			break;
		case GHIGNECLBBB.WeaponChange:
			if (BJBAGFLFENN == null)
			{
				BJBAGFLFENN = new KEKCFDHHPPO();
			}
			BJBAGFLFENN.MergeFrom(FAGMGGJEEDO.BJBAGFLFENN);
			break;
		case GHIGNECLBBB.PartChange:
			if (DMCHEKDDJBH == null)
			{
				DMCHEKDDJBH = new APACEOALEPC();
			}
			DMCHEKDDJBH.MergeFrom(FAGMGGJEEDO.DMCHEKDDJBH);
			break;
		case GHIGNECLBBB.StageGun:
			if (BOEOKPGPDNO == null)
			{
				BOEOKPGPDNO = new GLEFDAOILOG();
			}
			BOEOKPGPDNO.MergeFrom(FAGMGGJEEDO.BOEOKPGPDNO);
			break;
		case GHIGNECLBBB.DarkZone:
			if (OIEFCHGGDOL == null)
			{
				OIEFCHGGDOL = new JPEEDCKBEIE();
			}
			OIEFCHGGDOL.MergeFrom(FAGMGGJEEDO.OIEFCHGGDOL);
			break;
		case GHIGNECLBBB.DarkZoneProduct:
			if (CIELHKCBKIP == null)
			{
				CIELHKCBKIP = new EIKCOBOJKIL();
			}
			CIELHKCBKIP.MergeFrom(FAGMGGJEEDO.CIELHKCBKIP);
			break;
		case GHIGNECLBBB.PvpBattle:
			if (KIABPKIEMLP == null)
			{
				KIABPKIEMLP = new NLEFNFEENLL();
			}
			KIABPKIEMLP.MergeFrom(FAGMGGJEEDO.KIABPKIEMLP);
			break;
		case GHIGNECLBBB.ActivityQuest:
			if (HMLPFKJNCMC == null)
			{
				HMLPFKJNCMC = new FBCCDJPKNDN();
			}
			HMLPFKJNCMC.MergeFrom(FAGMGGJEEDO.HMLPFKJNCMC);
			break;
		case GHIGNECLBBB.ActivityExchange:
			if (DKIHDHBOBKL == null)
			{
				DKIHDHBOBKL = new AAOIPOBLOAN();
			}
			DKIHDHBOBKL.MergeFrom(FAGMGGJEEDO.DKIHDHBOBKL);
			break;
		case GHIGNECLBBB.PackageOpen:
			if (HPCNPJDFLHO == null)
			{
				HPCNPJDFLHO = new EKDOALDAGJH();
			}
			HPCNPJDFLHO.MergeFrom(FAGMGGJEEDO.HPCNPJDFLHO);
			break;
		case GHIGNECLBBB.PvpRefresh:
			if (BPEDCFOBCFE == null)
			{
				BPEDCFOBCFE = new INIKKMGNMDF();
			}
			BPEDCFOBCFE.MergeFrom(FAGMGGJEEDO.BPEDCFOBCFE);
			break;
		case GHIGNECLBBB.ThemeLotteryLog:
			if (NDMJHOACHNP == null)
			{
				NDMJHOACHNP = new NPNDEPBKGOC();
			}
			NDMJHOACHNP.MergeFrom(FAGMGGJEEDO.NDMJHOACHNP);
			break;
		case GHIGNECLBBB.ThemeCruiseLog:
			if (OMIOHDEADBK == null)
			{
				OMIOHDEADBK = new POFDMGPCKEO();
			}
			OMIOHDEADBK.MergeFrom(FAGMGGJEEDO.OMIOHDEADBK);
			break;
		case GHIGNECLBBB.StageSweepLog:
			if (EGNGPHMIAMC == null)
			{
				EGNGPHMIAMC = new PBHHHGGPKEK();
			}
			EGNGPHMIAMC.MergeFrom(FAGMGGJEEDO.EGNGPHMIAMC);
			break;
		case GHIGNECLBBB.InspirationActivateLog:
			if (OOPOAEHPLNJ == null)
			{
				OOPOAEHPLNJ = new MPPDIGJOIGN();
			}
			OOPOAEHPLNJ.MergeFrom(FAGMGGJEEDO.OOPOAEHPLNJ);
			break;
		case GHIGNECLBBB.InspirationExchangeLog:
			if (CBFEIFLDKJB == null)
			{
				CBFEIFLDKJB = new PHJCHGFGNGD();
			}
			CBFEIFLDKJB.MergeFrom(FAGMGGJEEDO.CBFEIFLDKJB);
			break;
		case GHIGNECLBBB.BackUserLog:
			if (NOGDKDOJOMB == null)
			{
				NOGDKDOJOMB = new JPAKDNKGIEE();
			}
			NOGDKDOJOMB.MergeFrom(FAGMGGJEEDO.NOGDKDOJOMB);
			break;
		case GHIGNECLBBB.BingoRewardLog:
			if (GEMGBPKBNJC == null)
			{
				GEMGBPKBNJC = new CGBLDNDAHLI();
			}
			GEMGBPKBNJC.MergeFrom(FAGMGGJEEDO.GEMGBPKBNJC);
			break;
		case GHIGNECLBBB.SugarLevelLog:
			if (OAFKOEOJHEE == null)
			{
				OAFKOEOJHEE = new OGMBABDEFKM();
			}
			OAFKOEOJHEE.MergeFrom(FAGMGGJEEDO.OAFKOEOJHEE);
			break;
		case GHIGNECLBBB.BingoLevelLog:
			if (GNKJNHGFIGL == null)
			{
				GNKJNHGFIGL = new MNAMDGPCHOE();
			}
			GNKJNHGFIGL.MergeFrom(FAGMGGJEEDO.GNKJNHGFIGL);
			break;
		case GHIGNECLBBB.JumpMiniGamesLog:
			if (PIPGKJLFJCB == null)
			{
				PIPGKJLFJCB = new DBCCHIBFOLA();
			}
			PIPGKJLFJCB.MergeFrom(FAGMGGJEEDO.PIPGKJLFJCB);
			break;
		case GHIGNECLBBB.DispatchLog:
			if (GGMPBCJPNLI == null)
			{
				GGMPBCJPNLI = new OGCMBJCGGLB();
			}
			GGMPBCJPNLI.MergeFrom(FAGMGGJEEDO.GGMPBCJPNLI);
			break;
		case GHIGNECLBBB.ControlFightEndingLog:
			if (KBLJCNNMNLD == null)
			{
				KBLJCNNMNLD = new APPPMAKCOID();
			}
			KBLJCNNMNLD.MergeFrom(FAGMGGJEEDO.KBLJCNNMNLD);
			break;
		case GHIGNECLBBB.StageResetLog:
			if (GNJAOEAMGEI == null)
			{
				GNJAOEAMGEI = new LODOIBGMEDJ();
			}
			GNJAOEAMGEI.MergeFrom(FAGMGGJEEDO.GNJAOEAMGEI);
			break;
		case GHIGNECLBBB.TicketStageLog:
			if (BKKDPHAOLAK == null)
			{
				BKKDPHAOLAK = new JJFGNDGCFNK();
			}
			BKKDPHAOLAK.MergeFrom(FAGMGGJEEDO.BKKDPHAOLAK);
			break;
		case GHIGNECLBBB.CensorWordLog:
			if (NGGKHKHHEJG == null)
			{
				NGGKHKHHEJG = new KFMNJGPCLMJ();
			}
			NGGKHKHHEJG.MergeFrom(FAGMGGJEEDO.NGGKHKHHEJG);
			break;
		case GHIGNECLBBB.GunSkinWearLog:
			if (FPBJIIIMABG == null)
			{
				FPBJIIIMABG = new DJDDKNAHEJK();
			}
			FPBJIIIMABG.MergeFrom(FAGMGGJEEDO.FPBJIIIMABG);
			break;
		case GHIGNECLBBB.DarkZoneAchievementLog:
			if (EGECAJHGCCM == null)
			{
				EGECAJHGCCM = new MPKPKDMMHHB();
			}
			EGECAJHGCCM.MergeFrom(FAGMGGJEEDO.EGECAJHGCCM);
			break;
		case GHIGNECLBBB.ItemProductLog:
			if (EINCFGLGAEA == null)
			{
				EINCFGLGAEA = new IOJHPIEFBFB();
			}
			EINCFGLGAEA.MergeFrom(FAGMGGJEEDO.EINCFGLGAEA);
			break;
		case GHIGNECLBBB.RoomExpLevelLog:
			if (FPEECJOFJME == null)
			{
				FPEECJOFJME = new IEPBKPHPPAL();
			}
			FPEECJOFJME.MergeFrom(FAGMGGJEEDO.FPEECJOFJME);
			break;
		case GHIGNECLBBB.GunIntimacyLog:
			if (EMFPKIBOOJM == null)
			{
				EMFPKIBOOJM = new ABHHJAFBFIA();
			}
			EMFPKIBOOJM.MergeFrom(FAGMGGJEEDO.EMFPKIBOOJM);
			break;
		case GHIGNECLBBB.FriendChatLog:
			if (FHELCOOGKAF == null)
			{
				FHELCOOGKAF = new HIMPHJDOANO();
			}
			FHELCOOGKAF.MergeFrom(FAGMGGJEEDO.FHELCOOGKAF);
			break;
		case GHIGNECLBBB.DungeonExploreLog:
			if (CDKCJGJOGLE == null)
			{
				CDKCJGJOGLE = new JCPMEGBDDKD();
			}
			CDKCJGJOGLE.MergeFrom(FAGMGGJEEDO.CDKCJGJOGLE);
			break;
		case GHIGNECLBBB.WeaponShowRoomLog:
			if (LEAJANOPFJH == null)
			{
				LEAJANOPFJH = new CDHPAKLMGBA();
			}
			LEAJANOPFJH.MergeFrom(FAGMGGJEEDO.LEAJANOPFJH);
			break;
		case GHIGNECLBBB.MonopolyLog:
			if (LIMBKMJKLEI == null)
			{
				LIMBKMJKLEI = new MCHNCNIJIOL();
			}
			LIMBKMJKLEI.MergeFrom(FAGMGGJEEDO.LIMBKMJKLEI);
			break;
		case GHIGNECLBBB.ShootingMiniGamesLog:
			if (EKJEGGMEEHD == null)
			{
				EKJEGGMEEHD = new OJNPKPELNDC();
			}
			EKJEGGMEEHD.MergeFrom(FAGMGGJEEDO.EKJEGGMEEHD);
			break;
		case GHIGNECLBBB.DarkzoneTalentLog:
			if (PIPPFOOAKHP == null)
			{
				PIPPFOOAKHP = new PMBHLJIKJDN();
			}
			PIPPFOOAKHP.MergeFrom(FAGMGGJEEDO.PIPPFOOAKHP);
			break;
		case GHIGNECLBBB.KittyCafeStaffLog:
			if (DFEBOJKIDCM == null)
			{
				DFEBOJKIDCM = new JLBGPCILKJM();
			}
			DFEBOJKIDCM.MergeFrom(FAGMGGJEEDO.DFEBOJKIDCM);
			break;
		case GHIGNECLBBB.GeneralLevelLog:
			if (JDJOHIIPLIP == null)
			{
				JDJOHIIPLIP = new JIELLMGNHEH();
			}
			JDJOHIIPLIP.MergeFrom(FAGMGGJEEDO.JDJOHIIPLIP);
			break;
		case GHIGNECLBBB.BirthdayChangeLog:
			if (AMMFOGDCPDF == null)
			{
				AMMFOGDCPDF = new LNMFAEBAMKH();
			}
			AMMFOGDCPDF.MergeFrom(FAGMGGJEEDO.AMMFOGDCPDF);
			break;
		case GHIGNECLBBB.RogueEndingLog:
			if (MCHPOGOMDGP == null)
			{
				MCHPOGOMDGP = new BNPJLDOCCJJ();
			}
			MCHPOGOMDGP.MergeFrom(FAGMGGJEEDO.MCHPOGOMDGP);
			break;
		case GHIGNECLBBB.DarkzoneRoomQuestLog:
			if (PFBMANBCCGL == null)
			{
				PFBMANBCCGL = new NGHLLPOENDN();
			}
			PFBMANBCCGL.MergeFrom(FAGMGGJEEDO.PFBMANBCCGL);
			break;
		case GHIGNECLBBB.GeneralMiniGamesLog:
			if (DDBAOBIPGMB == null)
			{
				DDBAOBIPGMB = new HJLNKFMHKOC();
			}
			DDBAOBIPGMB.MergeFrom(FAGMGGJEEDO.DDBAOBIPGMB);
			break;
		case GHIGNECLBBB.TeamBuildLog:
			if (IJOMFAGKDOK == null)
			{
				IJOMFAGKDOK = new INLPDNCKNJG();
			}
			IJOMFAGKDOK.MergeFrom(FAGMGGJEEDO.IJOMFAGKDOK);
			break;
		case GHIGNECLBBB.HandMadeLog:
			if (EANNCBGHDDD == null)
			{
				EANNCBGHDDD = new HPOAGNFFDIO();
			}
			EANNCBGHDDD.MergeFrom(FAGMGGJEEDO.EANNCBGHDDD);
			break;
		case GHIGNECLBBB.PartHighAdjustLog:
			if (DLNEOKAIBFO == null)
			{
				DLNEOKAIBFO = new MGEIDGIGGKB();
			}
			DLNEOKAIBFO.MergeFrom(FAGMGGJEEDO.DLNEOKAIBFO);
			break;
		case GHIGNECLBBB.HandMadeScoreLog:
			if (CGENHHMPBOA == null)
			{
				CGENHHMPBOA = new FEDMLNKMOJB();
			}
			CGENHHMPBOA.MergeFrom(FAGMGGJEEDO.CGENHHMPBOA);
			break;
		case GHIGNECLBBB.DisplaySettingGunsLog:
			if (KKLKOLIECIJ == null)
			{
				KKLKOLIECIJ = new AKKMMFGOOBF();
			}
			KKLKOLIECIJ.MergeFrom(FAGMGGJEEDO.KKLKOLIECIJ);
			break;
		case GHIGNECLBBB.AssistantSettingGunsLog:
			if (IEJFGMCHPBH == null)
			{
				IEJFGMCHPBH = new OGNAMCOIDNL();
			}
			IEJFGMCHPBH.MergeFrom(FAGMGGJEEDO.IEJFGMCHPBH);
			break;
		case GHIGNECLBBB.RemouldingChipWearLog:
			if (IEJNDBIGALN == null)
			{
				IEJNDBIGALN = new HOLDKMJDDLL();
			}
			IEJNDBIGALN.MergeFrom(FAGMGGJEEDO.IEJNDBIGALN);
			break;
		case GHIGNECLBBB.RemouldChipGrowthLog:
			if (LIBKLBOCILG == null)
			{
				LIBKLBOCILG = new LAOBOOBABBO();
			}
			LIBKLBOCILG.MergeFrom(FAGMGGJEEDO.LIBKLBOCILG);
			break;
		case GHIGNECLBBB.MotorMiniGamesLog:
			if (AMIHKNOGHHE == null)
			{
				AMIHKNOGHHE = new FHOFCLPAMEL();
			}
			AMIHKNOGHHE.MergeFrom(FAGMGGJEEDO.AMIHKNOGHHE);
			break;
		case GHIGNECLBBB.GeneralTalentLog:
			if (CCCFKLFGDNG == null)
			{
				CCCFKLFGDNG = new FKDFKPGGGPE();
			}
			CCCFKLFGDNG.MergeFrom(FAGMGGJEEDO.CCCFKLFGDNG);
			break;
		case GHIGNECLBBB.DarkzoneGeneralProgressLog:
			if (MJOPEMLDPOP == null)
			{
				MJOPEMLDPOP = new CDDLLGKFFKD();
			}
			MJOPEMLDPOP.MergeFrom(FAGMGGJEEDO.MJOPEMLDPOP);
			break;
		case GHIGNECLBBB.GeneralButtonOperateLog:
			if (CHKPOMBHHKD == null)
			{
				CHKPOMBHHKD = new IEHCENCPIGJ();
			}
			CHKPOMBHHKD.MergeFrom(FAGMGGJEEDO.CHKPOMBHHKD);
			break;
		case GHIGNECLBBB.GuildChatLog:
			if (IOLDELHIKFE == null)
			{
				IOLDELHIKFE = new AKBIGNEEBLI();
			}
			IOLDELHIKFE.MergeFrom(FAGMGGJEEDO.IOLDELHIKFE);
			break;
		case GHIGNECLBBB.FriendBlessLog:
			if (PBIMEEEDCHA == null)
			{
				PBIMEEEDCHA = new HNOJPBENBON();
			}
			PBIMEEEDCHA.MergeFrom(FAGMGGJEEDO.PBIMEEEDCHA);
			break;
		case GHIGNECLBBB.WorldBossVoteLog:
			if (LMHMCNPMADK == null)
			{
				LMHMCNPMADK = new EHKCCFPANEI();
			}
			LMHMCNPMADK.MergeFrom(FAGMGGJEEDO.LMHMCNPMADK);
			break;
		case GHIGNECLBBB.KittyCafeStaffOptLog:
			if (KKEELIGIJPO == null)
			{
				KKEELIGIJPO = new GEGLHJAMGBL();
			}
			KKEELIGIJPO.MergeFrom(FAGMGGJEEDO.KKEELIGIJPO);
			break;
		case GHIGNECLBBB.KittyCoffeeLog:
			if (KKMJLODBBOB == null)
			{
				KKMJLODBBOB = new DHGKMAFMHBB();
			}
			KKMJLODBBOB.MergeFrom(FAGMGGJEEDO.KKMJLODBBOB);
			break;
		case GHIGNECLBBB.GeneralObjectLog:
			if (IFCCOKEFNAG == null)
			{
				IFCCOKEFNAG = new BLKCOINPKLA();
			}
			IFCCOKEFNAG.MergeFrom(FAGMGGJEEDO.IFCCOKEFNAG);
			break;
		case GHIGNECLBBB.AiBuildLog:
			if (FCKKBOINIOP == null)
			{
				FCKKBOINIOP = new HFCJGEEJKDB();
			}
			FCKKBOINIOP.MergeFrom(FAGMGGJEEDO.FCKKBOINIOP);
			break;
		case GHIGNECLBBB.LobbyCharacterLog:
			if (JDILOPKJDHL == null)
			{
				JDILOPKJDHL = new HBCJJIMIPJJ();
			}
			JDILOPKJDHL.MergeFrom(FAGMGGJEEDO.JDILOPKJDHL);
			break;
		case GHIGNECLBBB.LobbyMakeLog:
			if (BELEFPJOCJF == null)
			{
				BELEFPJOCJF = new KADDELCNKCL();
			}
			BELEFPJOCJF.MergeFrom(FAGMGGJEEDO.BELEFPJOCJF);
			break;
		case GHIGNECLBBB.LobbyDoubleLog:
			if (AODOGEMNMFK == null)
			{
				AODOGEMNMFK = new GKOPIDCNJCK();
			}
			AODOGEMNMFK.MergeFrom(FAGMGGJEEDO.AODOGEMNMFK);
			break;
		case GHIGNECLBBB.LobbyMusicLog:
			if (KGKEKAKEKHM == null)
			{
				KGKEKAKEKHM = new IOFMBMIPPLH();
			}
			KGKEKAKEKHM.MergeFrom(FAGMGGJEEDO.KGKEKAKEKHM);
			break;
		case GHIGNECLBBB.LobbyPhotoLog:
			if (IHFPEGAAGED == null)
			{
				IHFPEGAAGED = new KECBLPENNKK();
			}
			IHFPEGAAGED.MergeFrom(FAGMGGJEEDO.IHFPEGAAGED);
			break;
		case GHIGNECLBBB.LobbyEventLog:
			if (GLHDCKDIPJJ == null)
			{
				GLHDCKDIPJJ = new PIKECEOLBED();
			}
			GLHDCKDIPJJ.MergeFrom(FAGMGGJEEDO.GLHDCKDIPJJ);
			break;
		case GHIGNECLBBB.LobbyEditLog:
			if (DLGLKHFHLJO == null)
			{
				DLGLKHFHLJO = new OJHFIDMIFDC();
			}
			DLGLKHFHLJO.MergeFrom(FAGMGGJEEDO.DLGLKHFHLJO);
			break;
		case GHIGNECLBBB.ChessLevelLog:
			if (JGNFOPCBECI == null)
			{
				JGNFOPCBECI = new JKJBBEBMHNG();
			}
			JGNFOPCBECI.MergeFrom(FAGMGGJEEDO.JGNFOPCBECI);
			break;
		case GHIGNECLBBB.ChessEndingLog:
			if (FILHJEIMHGE == null)
			{
				FILHJEIMHGE = new FKLFHKPLLAN();
			}
			FILHJEIMHGE.MergeFrom(FAGMGGJEEDO.FILHJEIMHGE);
			break;
		case GHIGNECLBBB.ChessGunLog:
			if (NGPDFCECECF == null)
			{
				NGPDFCECECF = new MFFDGBJGEIC();
			}
			NGPDFCECECF.MergeFrom(FAGMGGJEEDO.NGPDFCECECF);
			break;
		case GHIGNECLBBB.ChessNodeLog:
			if (APFNGDPEJFJ == null)
			{
				APFNGDPEJFJ = new HFCOBKLFJEJ();
			}
			APFNGDPEJFJ.MergeFrom(FAGMGGJEEDO.APFNGDPEJFJ);
			break;
		case GHIGNECLBBB.ChessLeaveLog:
			if (DCDPMDMOGLM == null)
			{
				DCDPMDMOGLM = new DEKEFIFGPIA();
			}
			DCDPMDMOGLM.MergeFrom(FAGMGGJEEDO.DCDPMDMOGLM);
			break;
		case GHIGNECLBBB.GeneralOperateLog:
			if (NHJHAFDMDNP == null)
			{
				NHJHAFDMDNP = new KDBLKHICBCK();
			}
			NHJHAFDMDNP.MergeFrom(FAGMGGJEEDO.NHJHAFDMDNP);
			break;
		case GHIGNECLBBB.StoreCartLog:
			if (JOHEOHPDMOG == null)
			{
				JOHEOHPDMOG = new NKBOEPEIKOK();
			}
			JOHEOHPDMOG.MergeFrom(FAGMGGJEEDO.JOHEOHPDMOG);
			break;
		case GHIGNECLBBB.LobbyAvatarSwitchLog:
			if (BCEMMMJNKEJ == null)
			{
				BCEMMMJNKEJ = new JPNPFCPJHBA();
			}
			BCEMMMJNKEJ.MergeFrom(FAGMGGJEEDO.BCEMMMJNKEJ);
			break;
		case GHIGNECLBBB.TalentEntryLog:
			if (OGPIKEBJBFD == null)
			{
				OGPIKEBJBFD = new EBPOLEFKPPJ();
			}
			OGPIKEBJBFD.MergeFrom(FAGMGGJEEDO.OGPIKEBJBFD);
			break;
		case GHIGNECLBBB.LobbyPartyNodeLog:
			if (FFLIPBLADED == null)
			{
				FFLIPBLADED = new GEKNDBHBHKA();
			}
			FFLIPBLADED.MergeFrom(FAGMGGJEEDO.FFLIPBLADED);
			break;
		case GHIGNECLBBB.LobbyPartyOptionLog:
			if (AIKMPPBFMJF == null)
			{
				AIKMPPBFMJF = new HCEIDJPIKJD();
			}
			AIKMPPBFMJF.MergeFrom(FAGMGGJEEDO.AIKMPPBFMJF);
			break;
		case GHIGNECLBBB.AppRateTriggerLog:
			if (OKCBJAMANPO == null)
			{
				OKCBJAMANPO = new EILGNHHLFFN();
			}
			OKCBJAMANPO.MergeFrom(FAGMGGJEEDO.OKCBJAMANPO);
			break;
		case GHIGNECLBBB.LobbyMessageLog:
			if (GJGGMGCEFGI == null)
			{
				GJGGMGCEFGI = new KAMCBAANOAB();
			}
			GJGGMGCEFGI.MergeFrom(FAGMGGJEEDO.GJGGMGCEFGI);
			break;
		case GHIGNECLBBB.ActivityCakeWishLog:
			if (MIMCFMJPPIG == null)
			{
				MIMCFMJPPIG = new IBPNEKBICNO();
			}
			MIMCFMJPPIG.MergeFrom(FAGMGGJEEDO.MIMCFMJPPIG);
			break;
		case GHIGNECLBBB.IdlePlayLog:
			if (LLCKFMFFNGM == null)
			{
				LLCKFMFFNGM = new BJADBDPOHIK();
			}
			LLCKFMFFNGM.MergeFrom(FAGMGGJEEDO.LLCKFMFFNGM);
			break;
		case GHIGNECLBBB.LobbySwimGameLog:
			if (OHFLAJLFKDI == null)
			{
				OHFLAJLFKDI = new NLHIODDGEHI();
			}
			OHFLAJLFKDI.MergeFrom(FAGMGGJEEDO.OHFLAJLFKDI);
			break;
		case GHIGNECLBBB.RougeStartLog:
			if (LKHAKNKPECL == null)
			{
				LKHAKNKPECL = new OJHLFLMOENN();
			}
			LKHAKNKPECL.MergeFrom(FAGMGGJEEDO.LKHAKNKPECL);
			break;
		case GHIGNECLBBB.RougeEndLog:
			if (FIAJIACBIHN == null)
			{
				FIAJIACBIHN = new GNPHOPMOMBN();
			}
			FIAJIACBIHN.MergeFrom(FAGMGGJEEDO.FIAJIACBIHN);
			break;
		case GHIGNECLBBB.RougeNodeLog:
			if (MHJBNDGPMGD == null)
			{
				MHJBNDGPMGD = new BAGJOJDKGLC();
			}
			MHJBNDGPMGD.MergeFrom(FAGMGGJEEDO.MHJBNDGPMGD);
			break;
		case GHIGNECLBBB.RougeEventLog:
			if (PGIGCEHDELD == null)
			{
				PGIGCEHDELD = new LJBPKPLCIDA();
			}
			PGIGCEHDELD.MergeFrom(FAGMGGJEEDO.PGIGCEHDELD);
			break;
		case GHIGNECLBBB.RougeCollectLog:
			if (PBDPDBPJFFL == null)
			{
				PBDPDBPJFFL = new LIJEOCFCPLG();
			}
			PBDPDBPJFFL.MergeFrom(FAGMGGJEEDO.PBDPDBPJFFL);
			break;
		case GHIGNECLBBB.RougeGradeLog:
			if (JDKJJANLPGP == null)
			{
				JDKJJANLPGP = new JOBLDFCNGEJ();
			}
			JDKJJANLPGP.MergeFrom(FAGMGGJEEDO.JDKJJANLPGP);
			break;
		case GHIGNECLBBB.RougeTalentLog:
			if (AGCAKMBFAJD == null)
			{
				AGCAKMBFAJD = new IEOHGLFBNJE();
			}
			AGCAKMBFAJD.MergeFrom(FAGMGGJEEDO.AGCAKMBFAJD);
			break;
		case GHIGNECLBBB.RougeSkillLog:
			if (NDPLMEHMLAC == null)
			{
				NDPLMEHMLAC = new ICHBHMKEHGC();
			}
			NDPLMEHMLAC.MergeFrom(FAGMGGJEEDO.NDPLMEHMLAC);
			break;
		case GHIGNECLBBB.GrowthResetLog:
			if (DIGBOEEDPPP == null)
			{
				DIGBOEEDPPP = new NJDNNCLPCMK();
			}
			DIGBOEEDPPP.MergeFrom(FAGMGGJEEDO.DIGBOEEDPPP);
			break;
		case GHIGNECLBBB.LobbyAvatarClotheChangeLog:
			if (BIHAMKIFJEP == null)
			{
				BIHAMKIFJEP = new GBLNMLKIJNM();
			}
			BIHAMKIFJEP.MergeFrom(FAGMGGJEEDO.BIHAMKIFJEP);
			break;
		case GHIGNECLBBB.ChessShopLog:
			if (JONLLGHJJKO == null)
			{
				JONLLGHJJKO = new NFNFNLBIEHI();
			}
			JONLLGHJJKO.MergeFrom(FAGMGGJEEDO.JONLLGHJJKO);
			break;
		case GHIGNECLBBB.LobbyWishTaskLog:
			if (EPOPLLLCCMH == null)
			{
				EPOPLLLCCMH = new PKIAIHCOICJ();
			}
			EPOPLLLCCMH.MergeFrom(FAGMGGJEEDO.EPOPLLLCCMH);
			break;
		case GHIGNECLBBB.WhiteItemBindLog:
			if (KMLFCCBBMIB == null)
			{
				KMLFCCBBMIB = new NHGLMLOFDCJ();
			}
			KMLFCCBBMIB.MergeFrom(FAGMGGJEEDO.KMLFCCBBMIB);
			break;
		case GHIGNECLBBB.WhiteItemDeleteLog:
			if (GIPAKFMOIBN == null)
			{
				GIPAKFMOIBN = new DJCNEHBPPBP();
			}
			GIPAKFMOIBN.MergeFrom(FAGMGGJEEDO.GIPAKFMOIBN);
			break;
		case GHIGNECLBBB.SupportLevelLog:
			if (FBDGFIMCOKI == null)
			{
				FBDGFIMCOKI = new HCJPOJAJGLO();
			}
			FBDGFIMCOKI.MergeFrom(FAGMGGJEEDO.FBDGFIMCOKI);
			break;
		case GHIGNECLBBB.SupportTeamOptLog:
			if (MIDFNJPDADP == null)
			{
				MIDFNJPDADP = new NLBEMMDEIPL();
			}
			MIDFNJPDADP.MergeFrom(FAGMGGJEEDO.MIDFNJPDADP);
			break;
		case GHIGNECLBBB.SupportChipOptLog:
			if (NEBBJMHMBBL == null)
			{
				NEBBJMHMBBL = new OIFKMJLPLOH();
			}
			NEBBJMHMBBL.MergeFrom(FAGMGGJEEDO.NEBBJMHMBBL);
			break;
		case GHIGNECLBBB.SupportChipLevelLog:
			if (EGCBLCGHLPE == null)
			{
				EGCBLCGHLPE = new NHNPEAJPCAD();
			}
			EGCBLCGHLPE.MergeFrom(FAGMGGJEEDO.EGCBLCGHLPE);
			break;
		case GHIGNECLBBB.SupportStageLog:
			if (INNMFCICDFO == null)
			{
				INNMFCICDFO = new HBJCGEMEIJB();
			}
			INNMFCICDFO.MergeFrom(FAGMGGJEEDO.INNMFCICDFO);
			break;
		case GHIGNECLBBB.GunSwitchLog:
			if (MMMHEGIBLKE == null)
			{
				MMMHEGIBLKE = new JHHAHMDBFDO();
			}
			MMMHEGIBLKE.MergeFrom(FAGMGGJEEDO.MMMHEGIBLKE);
			break;
		case GHIGNECLBBB.GuildwarExploreOptLog:
			if (LJILEFJGNPG == null)
			{
				LJILEFJGNPG = new ECEKPALJFNI();
			}
			LJILEFJGNPG.MergeFrom(FAGMGGJEEDO.LJILEFJGNPG);
			break;
		case GHIGNECLBBB.GuildwarExploreEndingLog:
			if (DJFOLOANCCL == null)
			{
				DJFOLOANCCL = new KEDIPFBPNLA();
			}
			DJFOLOANCCL.MergeFrom(FAGMGGJEEDO.DJFOLOANCCL);
			break;
		case GHIGNECLBBB.GuildwarExploreWayLog:
			if (NFOMJJBJMBO == null)
			{
				NFOMJJBJMBO = new POMNOFOMGLE();
			}
			NFOMJJBJMBO.MergeFrom(FAGMGGJEEDO.NFOMJJBJMBO);
			break;
		case GHIGNECLBBB.GuildwarPointLog:
			if (DJJDOALBHEO == null)
			{
				DJJDOALBHEO = new MCNLAJNPABJ();
			}
			DJJDOALBHEO.MergeFrom(FAGMGGJEEDO.DJJDOALBHEO);
			break;
		case GHIGNECLBBB.LobbyPlantOptLog:
			if (OHCGHHAIJKB == null)
			{
				OHCGHHAIJKB = new KHAJMEMAIML();
			}
			OHCGHHAIJKB.MergeFrom(FAGMGGJEEDO.OHCGHHAIJKB);
			break;
		case GHIGNECLBBB.LobbyPlantDecorateLog:
			if (MJAHENEDNJC == null)
			{
				MJAHENEDNJC = new HEFKGCODFBM();
			}
			MJAHENEDNJC.MergeFrom(FAGMGGJEEDO.MJAHENEDNJC);
			break;
		case GHIGNECLBBB.LobbyPlantSpotLog:
			if (MFIDHOHJAJA == null)
			{
				MFIDHOHJAJA = new DHMHPLICICM();
			}
			MFIDHOHJAJA.MergeFrom(FAGMGGJEEDO.MFIDHOHJAJA);
			break;
		case GHIGNECLBBB.LobbyCuisineChangeLog:
			if (MCNDDEMGJCH == null)
			{
				MCNDDEMGJCH = new KEBHBKJMLOM();
			}
			MCNDDEMGJCH.MergeFrom(FAGMGGJEEDO.MCNDDEMGJCH);
			break;
		case GHIGNECLBBB.LobbyCuisineMakeLog:
			if (CAAALGNLMLB == null)
			{
				CAAALGNLMLB = new IFOBKCOJPLP();
			}
			CAAALGNLMLB.MergeFrom(FAGMGGJEEDO.CAAALGNLMLB);
			break;
		case GHIGNECLBBB.EndlessTowerRecoverLog:
			if (IBLILGHPDEP == null)
			{
				IBLILGHPDEP = new PKJLBCAFNPP();
			}
			IBLILGHPDEP.MergeFrom(FAGMGGJEEDO.IBLILGHPDEP);
			break;
		case GHIGNECLBBB.SupportChipChangeLog:
			if (JAHMCNIMFEC == null)
			{
				JAHMCNIMFEC = new BPPCLCBFLJI();
			}
			JAHMCNIMFEC.MergeFrom(FAGMGGJEEDO.JAHMCNIMFEC);
			break;
		case GHIGNECLBBB.LobbyGunDutyLog:
			if (NMCEEEJBICF == null)
			{
				NMCEEEJBICF = new FLFOFCADHNF();
			}
			NMCEEEJBICF.MergeFrom(FAGMGGJEEDO.NMCEEEJBICF);
			break;
		case GHIGNECLBBB.WeeklyShopEventLog:
			if (GBIINGKCOFN == null)
			{
				GBIINGKCOFN = new HGICGMDIAPJ();
			}
			GBIINGKCOFN.MergeFrom(FAGMGGJEEDO.GBIINGKCOFN);
			break;
		case GHIGNECLBBB.WeeklyShopLevelLog:
			if (NEDMGELLDCK == null)
			{
				NEDMGELLDCK = new LMCPCNELGBO();
			}
			NEDMGELLDCK.MergeFrom(FAGMGGJEEDO.NEDMGELLDCK);
			break;
		case GHIGNECLBBB.WeeklyShopBuyLog:
			if (EPFEONKOAHP == null)
			{
				EPFEONKOAHP = new MCJIKPGHPDJ();
			}
			EPFEONKOAHP.MergeFrom(FAGMGGJEEDO.EPFEONKOAHP);
			break;
		case GHIGNECLBBB.MayItemBindLog:
			if (IHMPPMMDECE == null)
			{
				IHMPPMMDECE = new DMIEJKGPHJI();
			}
			IHMPPMMDECE.MergeFrom(FAGMGGJEEDO.IHMPPMMDECE);
			break;
		case GHIGNECLBBB.MayWallItemLog:
			if (IBFDIGGDPDH == null)
			{
				IBFDIGGDPDH = new JAAEDPFDCNC();
			}
			IBFDIGGDPDH.MergeFrom(FAGMGGJEEDO.IBFDIGGDPDH);
			break;
		case GHIGNECLBBB.LobbyPlantStatusLog:
			if (PEOAKHBNJIE == null)
			{
				PEOAKHBNJIE = new AHIAEHHOJBP();
			}
			PEOAKHBNJIE.MergeFrom(FAGMGGJEEDO.PEOAKHBNJIE);
			break;
		case GHIGNECLBBB.EndlessTowerRankLog:
			if (JPPNEAJKICH == null)
			{
				JPPNEAJKICH = new NIACKKJKOME();
			}
			JPPNEAJKICH.MergeFrom(FAGMGGJEEDO.JPPNEAJKICH);
			break;
		case GHIGNECLBBB.LobbyCustomEditLog:
			if (EPCPCCMEJHD == null)
			{
				EPCPCCMEJHD = new BFAGGACCBKD();
			}
			EPCPCCMEJHD.MergeFrom(FAGMGGJEEDO.EPCPCCMEJHD);
			break;
		case GHIGNECLBBB.AchievementShowLog:
			if (OHDPOGGLJFJ == null)
			{
				OHDPOGGLJFJ = new EHJJPHECFPI();
			}
			OHDPOGGLJFJ.MergeFrom(FAGMGGJEEDO.OHDPOGGLJFJ);
			break;
		case GHIGNECLBBB.ThemeChangeLog:
			if (JMFCGEDFALE == null)
			{
				JMFCGEDFALE = new EJKCNFMKHBE();
			}
			JMFCGEDFALE.MergeFrom(FAGMGGJEEDO.JMFCGEDFALE);
			break;
		case GHIGNECLBBB.LobbyCleanEventLog:
			if (PIHFINPKALH == null)
			{
				PIHFINPKALH = new FAJKECPOOHG();
			}
			PIHFINPKALH.MergeFrom(FAGMGGJEEDO.PIHFINPKALH);
			break;
		case GHIGNECLBBB.GuildwarForceSanrenLog:
			if (DLFHHHNGIDP == null)
			{
				DLFHHHNGIDP = new FLPHGBNOCJP();
			}
			DLFHHHNGIDP.MergeFrom(FAGMGGJEEDO.DLFHHHNGIDP);
			break;
		case GHIGNECLBBB.RazerStorePointLog:
			if (GPBIKIDFIDN == null)
			{
				GPBIKIDFIDN = new IDAPBHEHHMO();
			}
			GPBIKIDFIDN.MergeFrom(FAGMGGJEEDO.GPBIKIDFIDN);
			break;
		case GHIGNECLBBB.LobbyControllableLog:
			if (HNCEEJOLKGE == null)
			{
				HNCEEJOLKGE = new CLCILCAIINJ();
			}
			HNCEEJOLKGE.MergeFrom(FAGMGGJEEDO.HNCEEJOLKGE);
			break;
		case GHIGNECLBBB.TalentKeyCopy:
			if (EFMIADPPHOO == null)
			{
				EFMIADPPHOO = new LFCIOMCHGAK();
			}
			EFMIADPPHOO.MergeFrom(FAGMGGJEEDO.EFMIADPPHOO);
			break;
		case GHIGNECLBBB.DarkovWorldLevelLog:
			if (CHCMLPJFHPB == null)
			{
				CHCMLPJFHPB = new PHFBAHCNBCC();
			}
			CHCMLPJFHPB.MergeFrom(FAGMGGJEEDO.CHCMLPJFHPB);
			break;
		case GHIGNECLBBB.DarkovExploreLevelLog:
			if (BEAHFNBNBKN == null)
			{
				BEAHFNBNBKN = new DFCCPCKGLIK();
			}
			BEAHFNBNBKN.MergeFrom(FAGMGGJEEDO.BEAHFNBNBKN);
			break;
		case GHIGNECLBBB.DarkovWeaponRaiseLog:
			if (MCJAKGJKPIH == null)
			{
				MCJAKGJKPIH = new CCOPEFIFNEO();
			}
			MCJAKGJKPIH.MergeFrom(FAGMGGJEEDO.MCJAKGJKPIH);
			break;
		case GHIGNECLBBB.EsExpertLevelLog:
			if (EHPABGFJOEI == null)
			{
				EHPABGFJOEI = new CFJFJELAEEG();
			}
			EHPABGFJOEI.MergeFrom(FAGMGGJEEDO.EHPABGFJOEI);
			break;
		case GHIGNECLBBB.EsStoreLog:
			if (IGMFEBAADAB == null)
			{
				IGMFEBAADAB = new GACLFGBHEID();
			}
			IGMFEBAADAB.MergeFrom(FAGMGGJEEDO.IGMFEBAADAB);
			break;
		case GHIGNECLBBB.EsDaynightChangeLog:
			if (BCJIADLDBCI == null)
			{
				BCJIADLDBCI = new EMJFPMAGENN();
			}
			BCJIADLDBCI.MergeFrom(FAGMGGJEEDO.BCJIADLDBCI);
			break;
		case GHIGNECLBBB.LobbyEsMedalEditLog:
			if (GNDFOGBNEPB == null)
			{
				GNDFOGBNEPB = new BKKOENHAECH();
			}
			GNDFOGBNEPB.MergeFrom(FAGMGGJEEDO.GNDFOGBNEPB);
			break;
		case GHIGNECLBBB.LobbyEsSeasonShowLog:
			if (JIDOLBNNNMM == null)
			{
				JIDOLBNNNMM = new LEOMKPNPPCL();
			}
			JIDOLBNNNMM.MergeFrom(FAGMGGJEEDO.JIDOLBNNNMM);
			break;
		case GHIGNECLBBB.LobbyEsLootUnlockLog:
			if (JBJBEKIEDJH == null)
			{
				JBJBEKIEDJH = new KOOBPGAMMKM();
			}
			JBJBEKIEDJH.MergeFrom(FAGMGGJEEDO.JBJBEKIEDJH);
			break;
		case GHIGNECLBBB.LobbyEsBackgroundChangeLog:
			if (JIJAOKCFEFJ == null)
			{
				JIJAOKCFEFJ = new GLIMEGEPPDI();
			}
			JIJAOKCFEFJ.MergeFrom(FAGMGGJEEDO.JIJAOKCFEFJ);
			break;
		case GHIGNECLBBB.DarkovExploreQuestLog:
			if (NOLGLDDLALG == null)
			{
				NOLGLDDLALG = new FBMBGPAOFEG();
			}
			NOLGLDDLALG.MergeFrom(FAGMGGJEEDO.NOLGLDDLALG);
			break;
		case GHIGNECLBBB.DarkovTechLog:
			if (MBLDIGHGMCI == null)
			{
				MBLDIGHGMCI = new IDNHPHCIPFO();
			}
			MBLDIGHGMCI.MergeFrom(FAGMGGJEEDO.MBLDIGHGMCI);
			break;
		case GHIGNECLBBB.DarkovItemRepairLog:
			if (ONGEBCADJOD == null)
			{
				ONGEBCADJOD = new NEMKFOJEADE();
			}
			ONGEBCADJOD.MergeFrom(FAGMGGJEEDO.ONGEBCADJOD);
			break;
		case GHIGNECLBBB.DarkovSeasonTalentLog:
			if (EHILNCGOCKF == null)
			{
				EHILNCGOCKF = new MCLCPOMAFCH();
			}
			EHILNCGOCKF.MergeFrom(FAGMGGJEEDO.EHILNCGOCKF);
			break;
		case GHIGNECLBBB.EsExploreEndingLog:
			if (KDLDBKOMNHF == null)
			{
				KDLDBKOMNHF = new LGJNBJLJAJH();
			}
			KDLDBKOMNHF.MergeFrom(FAGMGGJEEDO.KDLDBKOMNHF);
			break;
		case GHIGNECLBBB.EsGunSnapshotLog:
			if (CMLNGAJBDIJ == null)
			{
				CMLNGAJBDIJ = new IHMHPLOKPNB();
			}
			CMLNGAJBDIJ.MergeFrom(FAGMGGJEEDO.CMLNGAJBDIJ);
			break;
		case GHIGNECLBBB.EsBackpackSnapshotLog:
			if (KKHHHMBENCI == null)
			{
				KKHHHMBENCI = new EGJOKFOEOMA();
			}
			KKHHHMBENCI.MergeFrom(FAGMGGJEEDO.KKHHHMBENCI);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ALFKFDLHEGK Clone()
	{
		return new ALFKFDLHEGK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void LJKDIGIGALB()
	{
		AHBLBCPDILL = GHIGNECLBBB.None;
		DLPCJFDKIJE = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ALFKFDLHEGK()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
