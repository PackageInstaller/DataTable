using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class COGIONIMADL : IMessage<COGIONIMADL>, IMessage, IEquatable<COGIONIMADL>, IDeepCloneable<COGIONIMADL>, IBufferMessage
{
	public enum BDFOENPGMKI
	{
		None = 0,
		EventModifyDataForceSync = 98,
		EventPreload = 99,
		EventStageStart = 100,
		EventStageInitComplete = 101,
		EventBeforeFirstCampRoundStart = 102,
		EventCampRoundStart = 103,
		EventCampRoundOperationState = 104,
		EventRoleRoundStart = 105,
		EventRoleRoundOver = 106,
		EventPostRoleRoundOver = 107,
		EventCampRoundOver = 108,
		EventBattleFinish = 109,
		EventRoleLastRoundOverAfter = 110,
		EventRoleUseSkill = 202,
		EventRoleMove = 203,
		EventRoleWithdraw = 204,
		EventRoleEnterBulletTime = 205,
		EventRoleInteraction = 206,
		EventRoleExitBulletTime = 207,
		EventAbilityReleaseFailed = 209,
		EventExtraMoveChance = 210,
		EventRoleDelaySkillStateChange = 211,
		EventRoleStandBy = 213,
		EventRoleGridTranslate = 214,
		EventSalvoFire = 215,
		TriggerEvent = 300,
		EventRoleConveyerBelt = 1104,
		EventRolePushRod = 1105,
		EventRoleVerticalLift = 1106,
		EventFragileCoverBreak = 1107,
		EventBattleAchievement = 1108,
		EventRolePortal = 1109,
		EventRoleVariableConveyerBelt = 1110,
		EventVariableBeltChange = 1111,
		EventMachineInvalid = 1112,
		EventBindFragileCover = 1113,
		EventUpLandBreakRoleDown = 1114,
		EventCameraFocus = 116,
		EventChangeStep = 119,
		EventUpdateIncubatorCountdown = 120,
		EventBattleGuide = 121,
		EventEnemyGroupAlarm = 122,
		EventSelectRole = 123,
		EventGlobalVariableChanged = 124,
		EventForceAIDecide = 125,
		EventAddIncubatorGroup = 126,
		EventWeeklypointsGuide = 127,
		EventDzUtility = 131,
		EventOnRoundEndRoleReset = 138,
		EventMachineBorn = 139,
		EventSpawnDarkZoneEnemy = 140,
		EventAreaBorn = 141,
		EventAreaRemove = 142,
		EventDarkZoneSpawnEnemy = 152,
		EventBuffCreatedByGM = 156,
		EventUpdateSpecialTarget = 164,
		EventSynsStatisticInfo = 166,
		EventAddSpecialTarget = 167,
		EventRewindRole = 168,
		EventChangeTimeScale = 169,
		EventDelayDestroyCoverGroupAfter = 1200,
		EventDelayDestroyCoverGroupBefore = 1201,
		EventLoadStageMap = 1300
	}

	private static readonly MessageParser<COGIONIMADL> MMNJJHHIGGP = new MessageParser<COGIONIMADL>(() => new COGIONIMADL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DPLOKIBKIFE = 1;

	private uint LIIEEOGANFM;

	public const int OBJALPHCALC = 2;

	private int EEMBNJADDEC;

	public const int JOGMAEHJEGE = 3;

	private static readonly FieldCodec<GCENHIFKCIF> BCCCIJFPODM = FieldCodec.ForMessage(26u, GCENHIFKCIF.IDHIIDONIOL);

	private readonly RepeatedField<GCENHIFKCIF> FMKGOLCJMLO = new RepeatedField<GCENHIFKCIF>();

	public const int PJFOJPFPACA = 4;

	private int CNMFGFIBJJE;

	public const int HGCOEKCGFKL = 98;

	public const int OGJPFMCEPOO = 99;

	public const int MDKOGJOJHJJ = 100;

	public const int NHICIKFEEJC = 101;

	public const int NGIEIFFPPMA = 102;

	public const int FGBCLOAPFAC = 103;

	public const int BBGJLOBFFNJ = 104;

	public const int IEFNHNIEDNH = 105;

	public const int AOENCDEEPNL = 106;

	public const int EHKBKGLDMNE = 107;

	public const int KBNGBKGDOCK = 108;

	public const int LPBACPAIMNG = 109;

	public const int ELJGKGDHFJJ = 110;

	public const int MOIDGGDOFAK = 202;

	public const int PDHBBKDFPPC = 203;

	public const int GAGJJPGFIJO = 204;

	public const int ONHPELODJOF = 205;

	public const int LOKPDBDPEGM = 206;

	public const int FKAJJMNLGEF = 207;

	public const int FCGAAKKIFBM = 209;

	public const int MAOIFJAJELJ = 210;

	public const int MDJCPBNMHII = 211;

	public const int PIKJIOAIPOA = 213;

	public const int CKFGKAKAKKC = 214;

	public const int FBLPAIKLNPE = 215;

	public const int LGJAHHIAPNM = 300;

	public const int FFOENFPDMIG = 1104;

	public const int NONMHFIKLEF = 1105;

	public const int DBDAGACAIGH = 1106;

	public const int CHIAGJEHAPP = 1107;

	public const int DEOJCELMBPP = 1108;

	public const int BHNBIEKGECL = 1109;

	public const int HKCONCIBMOD = 1110;

	public const int OBMFOCEFABF = 1111;

	public const int KDBMJNAGNKE = 1112;

	public const int PFIKGBHKAND = 1113;

	public const int GNBOKEKFDDC = 1114;

	public const int OEEOJMEFHGN = 116;

	public const int EKJJJPNIJFG = 119;

	public const int CMCHOODAELL = 120;

	public const int NANNMFEGNCK = 121;

	public const int PNJFJAOEDAF = 122;

	public const int NHDJBIIAPCG = 123;

	public const int BJMIGJMCJGB = 124;

	public const int ODPCJIGMJLL = 125;

	public const int BGFLNKOHFFG = 126;

	public const int PHPDHAHEGFC = 127;

	public const int LJDCEJHCOBN = 131;

	public const int BEIGJPGCKMP = 138;

	public const int EIOEILIONGN = 139;

	public const int DDGHLPJBEKD = 140;

	public const int LPCLNAFFMDH = 141;

	public const int CCAGKBCLNFK = 142;

	public const int FFAFBPJOJBC = 152;

	public const int AJJCFJEPJKF = 156;

	public const int MFHHNOEIMKE = 164;

	public const int JGGNFJAKGCH = 166;

	public const int EGDFOJEBKNG = 167;

	public const int NCMPBDKKHJO = 168;

	public const int EGMCGLIPPPL = 169;

	public const int FEPPGJDGACN = 1200;

	public const int JGAPIKKBEKC = 1201;

	public const int DIAIMPCAFBK = 1300;

	private object IFGEKNPHOLG;

	private BDFOENPGMKI NFMKFPDAPIK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<COGIONIMADL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => HKFLIBNNIOL.AJBGJDMNCDO.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CNMNOFMOAHG
	{
		get
		{
			return LIIEEOGANFM;
		}
		set
		{
			LIIEEOGANFM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MHBILKBFIJM
	{
		get
		{
			return EEMBNJADDEC;
		}
		set
		{
			EEMBNJADDEC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<GCENHIFKCIF> DGHIFOILNPO => FMKGOLCJMLO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int BNFMIPDHKBK
	{
		get
		{
			return CNMFGFIBJJE;
		}
		set
		{
			CNMFGFIBJJE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JAGOCPPCGHH HMFHPGBIONJ
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventModifyDataForceSync)
			{
				return null;
			}
			return (JAGOCPPCGHH)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventModifyDataForceSync : BDFOENPGMKI.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JBFGOCFCIDC AKPMNLANADA
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventPreload)
			{
				return null;
			}
			return (JBFGOCFCIDC)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventPreload : BDFOENPGMKI.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LDBPHMHJHPH JBJHEMHJDNO
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventStageStart)
			{
				return null;
			}
			return (LDBPHMHJHPH)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventStageStart : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NAJJABEBBFA MCIFOPCGBLI
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventStageInitComplete)
			{
				return null;
			}
			return (NAJJABEBBFA)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventStageInitComplete : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HFAAKPCGECJ FBPGEEGPFKL
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventBeforeFirstCampRoundStart)
			{
				return null;
			}
			return (HFAAKPCGECJ)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventBeforeFirstCampRoundStart : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EPOJEHOHGLN IGCKJHCBEPM
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventCampRoundStart)
			{
				return null;
			}
			return (EPOJEHOHGLN)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventCampRoundStart : BDFOENPGMKI.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AGJBMLAJMNK MLOPNGFLINI
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventCampRoundOperationState)
			{
				return null;
			}
			return (AGJBMLAJMNK)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventCampRoundOperationState : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public COAKJOFKDEN NHOKJFDHKJN
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventRoleRoundStart)
			{
				return null;
			}
			return (COAKJOFKDEN)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventRoleRoundStart : BDFOENPGMKI.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AEJDGEIBGBK DIHMMGKAGLL
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventRoleRoundOver)
			{
				return null;
			}
			return (AEJDGEIBGBK)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventRoleRoundOver : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FLICKDPPKFD PFFGOCOGFFF
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventPostRoleRoundOver)
			{
				return null;
			}
			return (FLICKDPPKFD)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventPostRoleRoundOver : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AEKDAPMJKDO BDLBPBAHKKA
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventCampRoundOver)
			{
				return null;
			}
			return (AEKDAPMJKDO)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventCampRoundOver : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JMMDJNPBBBM MGFOBAJAAIO
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventBattleFinish)
			{
				return null;
			}
			return (JMMDJNPBBBM)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventBattleFinish : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FMLFIPCJPJC AMMFKJAPDMC
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventRoleLastRoundOverAfter)
			{
				return null;
			}
			return (FMLFIPCJPJC)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventRoleLastRoundOverAfter : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OEHOEIKKKMH CMGGLHPABHK
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventRoleUseSkill)
			{
				return null;
			}
			return (OEHOEIKKKMH)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventRoleUseSkill : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FBDFLAODECK NINGLPHEOLL
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventRoleMove)
			{
				return null;
			}
			return (FBDFLAODECK)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventRoleMove : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AANNHBOCAHC DKJAGHCJPNM
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventRoleWithdraw)
			{
				return null;
			}
			return (AANNHBOCAHC)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventRoleWithdraw : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JDGDKDHNECI KFPFOKJMIFA
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventRoleEnterBulletTime)
			{
				return null;
			}
			return (JDGDKDHNECI)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventRoleEnterBulletTime : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KAGEHHBNEFC HMBFPDDHCHG
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventRoleInteraction)
			{
				return null;
			}
			return (KAGEHHBNEFC)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventRoleInteraction : BDFOENPGMKI.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CMJCNIBGKCK BBBDBJPMBAN
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventRoleExitBulletTime)
			{
				return null;
			}
			return (CMJCNIBGKCK)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventRoleExitBulletTime : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HFGOMFGDHAP OMAHFMIPBOM
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventAbilityReleaseFailed)
			{
				return null;
			}
			return (HFGOMFGDHAP)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventAbilityReleaseFailed : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CKCCCIHPNEN KEFNJMOMDND
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventExtraMoveChance)
			{
				return null;
			}
			return (CKCCCIHPNEN)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventExtraMoveChance : BDFOENPGMKI.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FIFECLOFLIH PGFMKONEBPK
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventRoleDelaySkillStateChange)
			{
				return null;
			}
			return (FIFECLOFLIH)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventRoleDelaySkillStateChange : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DLGGAJEOFNG OLDAFLDFDDF
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventRoleStandBy)
			{
				return null;
			}
			return (DLGGAJEOFNG)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventRoleStandBy : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FNKFKKMJAEO OCNGLOPECNP
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventRoleGridTranslate)
			{
				return null;
			}
			return (FNKFKKMJAEO)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventRoleGridTranslate : BDFOENPGMKI.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BJDBODBMGAI EMAMKCKNDMN
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventSalvoFire)
			{
				return null;
			}
			return (BJDBODBMGAI)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventSalvoFire : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JPMCKLGCGJI CCCILKMGBBF
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.TriggerEvent)
			{
				return null;
			}
			return (JPMCKLGCGJI)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.TriggerEvent : BDFOENPGMKI.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IHEMHMFMPJF NDIGAGMJFAF
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventRoleConveyerBelt)
			{
				return null;
			}
			return (IHEMHMFMPJF)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventRoleConveyerBelt : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DPGCEDOKFOK HCMEFGKOPIO
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventRolePushRod)
			{
				return null;
			}
			return (DPGCEDOKFOK)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventRolePushRod : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EANDHFGGIIC MBNPGKLFAKH
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventRoleVerticalLift)
			{
				return null;
			}
			return (EANDHFGGIIC)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventRoleVerticalLift : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GBLLJNDDJNO FPHHBDPJDKF
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventFragileCoverBreak)
			{
				return null;
			}
			return (GBLLJNDDJNO)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventFragileCoverBreak : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MOJKKAALOBP JAGHCIFKCKB
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventBattleAchievement)
			{
				return null;
			}
			return (MOJKKAALOBP)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventBattleAchievement : BDFOENPGMKI.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EKMOHHFOEBI MNLGNEAIEJL
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventRolePortal)
			{
				return null;
			}
			return (EKMOHHFOEBI)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventRolePortal : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BJDNIJAAIKG KGKEBGEALAG
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventRoleVariableConveyerBelt)
			{
				return null;
			}
			return (BJDNIJAAIKG)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventRoleVariableConveyerBelt : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FMBLEKLMPNA PCJDDDOFKBG
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventVariableBeltChange)
			{
				return null;
			}
			return (FMBLEKLMPNA)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventVariableBeltChange : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KCPAAGGMFCC OLJBLLMLPGO
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventMachineInvalid)
			{
				return null;
			}
			return (KCPAAGGMFCC)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventMachineInvalid : BDFOENPGMKI.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JHPMHGAEICK CEJNPJIOANO
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventBindFragileCover)
			{
				return null;
			}
			return (JHPMHGAEICK)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventBindFragileCover : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DMEPODCFMMF NLNFANFJEDF
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventUpLandBreakRoleDown)
			{
				return null;
			}
			return (DMEPODCFMMF)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventUpLandBreakRoleDown : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PMCCNKNADGL IBJGLKGKPOJ
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventCameraFocus)
			{
				return null;
			}
			return (PMCCNKNADGL)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventCameraFocus : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OINNMCPMLEP LPHFGBKIPNO
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventChangeStep)
			{
				return null;
			}
			return (OINNMCPMLEP)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventChangeStep : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CCAPMPMCCMB HENJCELKLAB
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventUpdateIncubatorCountdown)
			{
				return null;
			}
			return (CCAPMPMCCMB)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventUpdateIncubatorCountdown : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LGGHDBEMEAE CAFHFOPHDLA
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventBattleGuide)
			{
				return null;
			}
			return (LGGHDBEMEAE)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventBattleGuide : BDFOENPGMKI.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HGECLFHPPMJ ILKCLLBFMOA
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventEnemyGroupAlarm)
			{
				return null;
			}
			return (HGECLFHPPMJ)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventEnemyGroupAlarm : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LHANLHOMLOC PNLBGCABLPF
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventSelectRole)
			{
				return null;
			}
			return (LHANLHOMLOC)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventSelectRole : BDFOENPGMKI.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JBFLCNAJFOH KEGIFKIKBIE
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventGlobalVariableChanged)
			{
				return null;
			}
			return (JBFLCNAJFOH)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventGlobalVariableChanged : BDFOENPGMKI.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LDJCHHGMJFE BDHPKGCFLGP
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventForceAIDecide)
			{
				return null;
			}
			return (LDJCHHGMJFE)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventForceAIDecide : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CPMLLGHPACL DFHHADCHDIG
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventAddIncubatorGroup)
			{
				return null;
			}
			return (CPMLLGHPACL)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventAddIncubatorGroup : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HMICAEHAGIM DCBBJOFKKKJ
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventWeeklypointsGuide)
			{
				return null;
			}
			return (HMICAEHAGIM)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventWeeklypointsGuide : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CCEJAODKIKO EHJNEGFJNKJ
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventDzUtility)
			{
				return null;
			}
			return (CCEJAODKIKO)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventDzUtility : BDFOENPGMKI.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NAIACMOFBNN BNBCECPOFED
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventOnRoundEndRoleReset)
			{
				return null;
			}
			return (NAIACMOFBNN)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventOnRoundEndRoleReset : BDFOENPGMKI.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MFOIIKLLGFJ HBPGMPAPPGP
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventMachineBorn)
			{
				return null;
			}
			return (MFOIIKLLGFJ)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventMachineBorn : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HABGINIGALC IPHCANENFNL
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventSpawnDarkZoneEnemy)
			{
				return null;
			}
			return (HABGINIGALC)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventSpawnDarkZoneEnemy : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KFMOPJKFOCG LBNOCIELFGN
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventAreaBorn)
			{
				return null;
			}
			return (KFMOPJKFOCG)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventAreaBorn : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DJOOCDPPOLA ODFFAAKPHIO
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventAreaRemove)
			{
				return null;
			}
			return (DJOOCDPPOLA)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventAreaRemove : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LIMAHNEMOAC NKJLKDKBLKG
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventDarkZoneSpawnEnemy)
			{
				return null;
			}
			return (LIMAHNEMOAC)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventDarkZoneSpawnEnemy : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OAOLOOMPNEL IAICJDCDBLA
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventBuffCreatedByGM)
			{
				return null;
			}
			return (OAOLOOMPNEL)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventBuffCreatedByGM : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CLNKHACHDGA GOFDFMMIPDF
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventUpdateSpecialTarget)
			{
				return null;
			}
			return (CLNKHACHDGA)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventUpdateSpecialTarget : BDFOENPGMKI.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EHDIOHFHCDC HJHHPBBJKMK
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventSynsStatisticInfo)
			{
				return null;
			}
			return (EHDIOHFHCDC)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventSynsStatisticInfo : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MCNDEADEEBI POCKFDKECLH
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventAddSpecialTarget)
			{
				return null;
			}
			return (MCNDEADEEBI)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventAddSpecialTarget : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FEBJGMIODBC KFDDAEHNJNO
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventRewindRole)
			{
				return null;
			}
			return (FEBJGMIODBC)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventRewindRole : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BGKIJHOALLP PIOBNDOIDCH
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventChangeTimeScale)
			{
				return null;
			}
			return (BGKIJHOALLP)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventChangeTimeScale : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KJKCGFJBJJM APCBDLFOAGG
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventDelayDestroyCoverGroupAfter)
			{
				return null;
			}
			return (KJKCGFJBJJM)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventDelayDestroyCoverGroupAfter : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GLMCJCODMGN JCDGOLCJEJH
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventDelayDestroyCoverGroupBefore)
			{
				return null;
			}
			return (GLMCJCODMGN)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventDelayDestroyCoverGroupBefore : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FDFNCKAOFJI PMBANDJFGMD
	{
		get
		{
			if (NFMKFPDAPIK != BDFOENPGMKI.EventLoadStageMap)
			{
				return null;
			}
			return (FDFNCKAOFJI)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? BDFOENPGMKI.EventLoadStageMap : BDFOENPGMKI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BDFOENPGMKI BMNIEEOHEIA => NFMKFPDAPIK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(COGIONIMADL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.CNMNOFMOAHG != 0)
		{
			CNMNOFMOAHG = FAGMGGJEEDO.CNMNOFMOAHG;
		}
		if (FAGMGGJEEDO.MHBILKBFIJM != 0)
		{
			MHBILKBFIJM = FAGMGGJEEDO.MHBILKBFIJM;
		}
		FMKGOLCJMLO.Add(FAGMGGJEEDO.FMKGOLCJMLO);
		if (FAGMGGJEEDO.BNFMIPDHKBK != 0)
		{
			BNFMIPDHKBK = FAGMGGJEEDO.BNFMIPDHKBK;
		}
		switch (FAGMGGJEEDO.BMNIEEOHEIA)
		{
		case BDFOENPGMKI.EventModifyDataForceSync:
			if (HMFHPGBIONJ == null)
			{
				HMFHPGBIONJ = new JAGOCPPCGHH();
			}
			HMFHPGBIONJ.MergeFrom(FAGMGGJEEDO.HMFHPGBIONJ);
			break;
		case BDFOENPGMKI.EventPreload:
			if (AKPMNLANADA == null)
			{
				AKPMNLANADA = new JBFGOCFCIDC();
			}
			AKPMNLANADA.MergeFrom(FAGMGGJEEDO.AKPMNLANADA);
			break;
		case BDFOENPGMKI.EventStageStart:
			if (JBJHEMHJDNO == null)
			{
				JBJHEMHJDNO = new LDBPHMHJHPH();
			}
			JBJHEMHJDNO.MergeFrom(FAGMGGJEEDO.JBJHEMHJDNO);
			break;
		case BDFOENPGMKI.EventStageInitComplete:
			if (MCIFOPCGBLI == null)
			{
				MCIFOPCGBLI = new NAJJABEBBFA();
			}
			MCIFOPCGBLI.MergeFrom(FAGMGGJEEDO.MCIFOPCGBLI);
			break;
		case BDFOENPGMKI.EventBeforeFirstCampRoundStart:
			if (FBPGEEGPFKL == null)
			{
				FBPGEEGPFKL = new HFAAKPCGECJ();
			}
			FBPGEEGPFKL.MergeFrom(FAGMGGJEEDO.FBPGEEGPFKL);
			break;
		case BDFOENPGMKI.EventCampRoundStart:
			if (IGCKJHCBEPM == null)
			{
				IGCKJHCBEPM = new EPOJEHOHGLN();
			}
			IGCKJHCBEPM.MergeFrom(FAGMGGJEEDO.IGCKJHCBEPM);
			break;
		case BDFOENPGMKI.EventCampRoundOperationState:
			if (MLOPNGFLINI == null)
			{
				MLOPNGFLINI = new AGJBMLAJMNK();
			}
			MLOPNGFLINI.MergeFrom(FAGMGGJEEDO.MLOPNGFLINI);
			break;
		case BDFOENPGMKI.EventRoleRoundStart:
			if (NHOKJFDHKJN == null)
			{
				NHOKJFDHKJN = new COAKJOFKDEN();
			}
			NHOKJFDHKJN.MergeFrom(FAGMGGJEEDO.NHOKJFDHKJN);
			break;
		case BDFOENPGMKI.EventRoleRoundOver:
			if (DIHMMGKAGLL == null)
			{
				DIHMMGKAGLL = new AEJDGEIBGBK();
			}
			DIHMMGKAGLL.MergeFrom(FAGMGGJEEDO.DIHMMGKAGLL);
			break;
		case BDFOENPGMKI.EventPostRoleRoundOver:
			if (PFFGOCOGFFF == null)
			{
				PFFGOCOGFFF = new FLICKDPPKFD();
			}
			PFFGOCOGFFF.MergeFrom(FAGMGGJEEDO.PFFGOCOGFFF);
			break;
		case BDFOENPGMKI.EventCampRoundOver:
			if (BDLBPBAHKKA == null)
			{
				BDLBPBAHKKA = new AEKDAPMJKDO();
			}
			BDLBPBAHKKA.MergeFrom(FAGMGGJEEDO.BDLBPBAHKKA);
			break;
		case BDFOENPGMKI.EventBattleFinish:
			if (MGFOBAJAAIO == null)
			{
				MGFOBAJAAIO = new JMMDJNPBBBM();
			}
			MGFOBAJAAIO.MergeFrom(FAGMGGJEEDO.MGFOBAJAAIO);
			break;
		case BDFOENPGMKI.EventRoleLastRoundOverAfter:
			if (AMMFKJAPDMC == null)
			{
				AMMFKJAPDMC = new FMLFIPCJPJC();
			}
			AMMFKJAPDMC.MergeFrom(FAGMGGJEEDO.AMMFKJAPDMC);
			break;
		case BDFOENPGMKI.EventRoleUseSkill:
			if (CMGGLHPABHK == null)
			{
				CMGGLHPABHK = new OEHOEIKKKMH();
			}
			CMGGLHPABHK.MergeFrom(FAGMGGJEEDO.CMGGLHPABHK);
			break;
		case BDFOENPGMKI.EventRoleMove:
			if (NINGLPHEOLL == null)
			{
				NINGLPHEOLL = new FBDFLAODECK();
			}
			NINGLPHEOLL.MergeFrom(FAGMGGJEEDO.NINGLPHEOLL);
			break;
		case BDFOENPGMKI.EventRoleWithdraw:
			if (DKJAGHCJPNM == null)
			{
				DKJAGHCJPNM = new AANNHBOCAHC();
			}
			DKJAGHCJPNM.MergeFrom(FAGMGGJEEDO.DKJAGHCJPNM);
			break;
		case BDFOENPGMKI.EventRoleEnterBulletTime:
			if (KFPFOKJMIFA == null)
			{
				KFPFOKJMIFA = new JDGDKDHNECI();
			}
			KFPFOKJMIFA.MergeFrom(FAGMGGJEEDO.KFPFOKJMIFA);
			break;
		case BDFOENPGMKI.EventRoleInteraction:
			if (HMBFPDDHCHG == null)
			{
				HMBFPDDHCHG = new KAGEHHBNEFC();
			}
			HMBFPDDHCHG.MergeFrom(FAGMGGJEEDO.HMBFPDDHCHG);
			break;
		case BDFOENPGMKI.EventRoleExitBulletTime:
			if (BBBDBJPMBAN == null)
			{
				BBBDBJPMBAN = new CMJCNIBGKCK();
			}
			BBBDBJPMBAN.MergeFrom(FAGMGGJEEDO.BBBDBJPMBAN);
			break;
		case BDFOENPGMKI.EventAbilityReleaseFailed:
			if (OMAHFMIPBOM == null)
			{
				OMAHFMIPBOM = new HFGOMFGDHAP();
			}
			OMAHFMIPBOM.MergeFrom(FAGMGGJEEDO.OMAHFMIPBOM);
			break;
		case BDFOENPGMKI.EventExtraMoveChance:
			if (KEFNJMOMDND == null)
			{
				KEFNJMOMDND = new CKCCCIHPNEN();
			}
			KEFNJMOMDND.MergeFrom(FAGMGGJEEDO.KEFNJMOMDND);
			break;
		case BDFOENPGMKI.EventRoleDelaySkillStateChange:
			if (PGFMKONEBPK == null)
			{
				PGFMKONEBPK = new FIFECLOFLIH();
			}
			PGFMKONEBPK.MergeFrom(FAGMGGJEEDO.PGFMKONEBPK);
			break;
		case BDFOENPGMKI.EventRoleStandBy:
			if (OLDAFLDFDDF == null)
			{
				OLDAFLDFDDF = new DLGGAJEOFNG();
			}
			OLDAFLDFDDF.MergeFrom(FAGMGGJEEDO.OLDAFLDFDDF);
			break;
		case BDFOENPGMKI.EventRoleGridTranslate:
			if (OCNGLOPECNP == null)
			{
				OCNGLOPECNP = new FNKFKKMJAEO();
			}
			OCNGLOPECNP.MergeFrom(FAGMGGJEEDO.OCNGLOPECNP);
			break;
		case BDFOENPGMKI.EventSalvoFire:
			if (EMAMKCKNDMN == null)
			{
				EMAMKCKNDMN = new BJDBODBMGAI();
			}
			EMAMKCKNDMN.MergeFrom(FAGMGGJEEDO.EMAMKCKNDMN);
			break;
		case BDFOENPGMKI.TriggerEvent:
			if (CCCILKMGBBF == null)
			{
				CCCILKMGBBF = new JPMCKLGCGJI();
			}
			CCCILKMGBBF.MergeFrom(FAGMGGJEEDO.CCCILKMGBBF);
			break;
		case BDFOENPGMKI.EventRoleConveyerBelt:
			if (NDIGAGMJFAF == null)
			{
				NDIGAGMJFAF = new IHEMHMFMPJF();
			}
			NDIGAGMJFAF.MergeFrom(FAGMGGJEEDO.NDIGAGMJFAF);
			break;
		case BDFOENPGMKI.EventRolePushRod:
			if (HCMEFGKOPIO == null)
			{
				HCMEFGKOPIO = new DPGCEDOKFOK();
			}
			HCMEFGKOPIO.MergeFrom(FAGMGGJEEDO.HCMEFGKOPIO);
			break;
		case BDFOENPGMKI.EventRoleVerticalLift:
			if (MBNPGKLFAKH == null)
			{
				MBNPGKLFAKH = new EANDHFGGIIC();
			}
			MBNPGKLFAKH.MergeFrom(FAGMGGJEEDO.MBNPGKLFAKH);
			break;
		case BDFOENPGMKI.EventFragileCoverBreak:
			if (FPHHBDPJDKF == null)
			{
				FPHHBDPJDKF = new GBLLJNDDJNO();
			}
			FPHHBDPJDKF.MergeFrom(FAGMGGJEEDO.FPHHBDPJDKF);
			break;
		case BDFOENPGMKI.EventBattleAchievement:
			if (JAGHCIFKCKB == null)
			{
				JAGHCIFKCKB = new MOJKKAALOBP();
			}
			JAGHCIFKCKB.MergeFrom(FAGMGGJEEDO.JAGHCIFKCKB);
			break;
		case BDFOENPGMKI.EventRolePortal:
			if (MNLGNEAIEJL == null)
			{
				MNLGNEAIEJL = new EKMOHHFOEBI();
			}
			MNLGNEAIEJL.MergeFrom(FAGMGGJEEDO.MNLGNEAIEJL);
			break;
		case BDFOENPGMKI.EventRoleVariableConveyerBelt:
			if (KGKEBGEALAG == null)
			{
				KGKEBGEALAG = new BJDNIJAAIKG();
			}
			KGKEBGEALAG.MergeFrom(FAGMGGJEEDO.KGKEBGEALAG);
			break;
		case BDFOENPGMKI.EventVariableBeltChange:
			if (PCJDDDOFKBG == null)
			{
				PCJDDDOFKBG = new FMBLEKLMPNA();
			}
			PCJDDDOFKBG.MergeFrom(FAGMGGJEEDO.PCJDDDOFKBG);
			break;
		case BDFOENPGMKI.EventMachineInvalid:
			if (OLJBLLMLPGO == null)
			{
				OLJBLLMLPGO = new KCPAAGGMFCC();
			}
			OLJBLLMLPGO.MergeFrom(FAGMGGJEEDO.OLJBLLMLPGO);
			break;
		case BDFOENPGMKI.EventBindFragileCover:
			if (CEJNPJIOANO == null)
			{
				CEJNPJIOANO = new JHPMHGAEICK();
			}
			CEJNPJIOANO.MergeFrom(FAGMGGJEEDO.CEJNPJIOANO);
			break;
		case BDFOENPGMKI.EventUpLandBreakRoleDown:
			if (NLNFANFJEDF == null)
			{
				NLNFANFJEDF = new DMEPODCFMMF();
			}
			NLNFANFJEDF.MergeFrom(FAGMGGJEEDO.NLNFANFJEDF);
			break;
		case BDFOENPGMKI.EventCameraFocus:
			if (IBJGLKGKPOJ == null)
			{
				IBJGLKGKPOJ = new PMCCNKNADGL();
			}
			IBJGLKGKPOJ.MergeFrom(FAGMGGJEEDO.IBJGLKGKPOJ);
			break;
		case BDFOENPGMKI.EventChangeStep:
			if (LPHFGBKIPNO == null)
			{
				LPHFGBKIPNO = new OINNMCPMLEP();
			}
			LPHFGBKIPNO.MergeFrom(FAGMGGJEEDO.LPHFGBKIPNO);
			break;
		case BDFOENPGMKI.EventUpdateIncubatorCountdown:
			if (HENJCELKLAB == null)
			{
				HENJCELKLAB = new CCAPMPMCCMB();
			}
			HENJCELKLAB.MergeFrom(FAGMGGJEEDO.HENJCELKLAB);
			break;
		case BDFOENPGMKI.EventBattleGuide:
			if (CAFHFOPHDLA == null)
			{
				CAFHFOPHDLA = new LGGHDBEMEAE();
			}
			CAFHFOPHDLA.MergeFrom(FAGMGGJEEDO.CAFHFOPHDLA);
			break;
		case BDFOENPGMKI.EventEnemyGroupAlarm:
			if (ILKCLLBFMOA == null)
			{
				ILKCLLBFMOA = new HGECLFHPPMJ();
			}
			ILKCLLBFMOA.MergeFrom(FAGMGGJEEDO.ILKCLLBFMOA);
			break;
		case BDFOENPGMKI.EventSelectRole:
			if (PNLBGCABLPF == null)
			{
				PNLBGCABLPF = new LHANLHOMLOC();
			}
			PNLBGCABLPF.MergeFrom(FAGMGGJEEDO.PNLBGCABLPF);
			break;
		case BDFOENPGMKI.EventGlobalVariableChanged:
			if (KEGIFKIKBIE == null)
			{
				KEGIFKIKBIE = new JBFLCNAJFOH();
			}
			KEGIFKIKBIE.MergeFrom(FAGMGGJEEDO.KEGIFKIKBIE);
			break;
		case BDFOENPGMKI.EventForceAIDecide:
			if (BDHPKGCFLGP == null)
			{
				BDHPKGCFLGP = new LDJCHHGMJFE();
			}
			BDHPKGCFLGP.MergeFrom(FAGMGGJEEDO.BDHPKGCFLGP);
			break;
		case BDFOENPGMKI.EventAddIncubatorGroup:
			if (DFHHADCHDIG == null)
			{
				DFHHADCHDIG = new CPMLLGHPACL();
			}
			DFHHADCHDIG.MergeFrom(FAGMGGJEEDO.DFHHADCHDIG);
			break;
		case BDFOENPGMKI.EventWeeklypointsGuide:
			if (DCBBJOFKKKJ == null)
			{
				DCBBJOFKKKJ = new HMICAEHAGIM();
			}
			DCBBJOFKKKJ.MergeFrom(FAGMGGJEEDO.DCBBJOFKKKJ);
			break;
		case BDFOENPGMKI.EventDzUtility:
			if (EHJNEGFJNKJ == null)
			{
				EHJNEGFJNKJ = new CCEJAODKIKO();
			}
			EHJNEGFJNKJ.MergeFrom(FAGMGGJEEDO.EHJNEGFJNKJ);
			break;
		case BDFOENPGMKI.EventOnRoundEndRoleReset:
			if (BNBCECPOFED == null)
			{
				BNBCECPOFED = new NAIACMOFBNN();
			}
			BNBCECPOFED.MergeFrom(FAGMGGJEEDO.BNBCECPOFED);
			break;
		case BDFOENPGMKI.EventMachineBorn:
			if (HBPGMPAPPGP == null)
			{
				HBPGMPAPPGP = new MFOIIKLLGFJ();
			}
			HBPGMPAPPGP.MergeFrom(FAGMGGJEEDO.HBPGMPAPPGP);
			break;
		case BDFOENPGMKI.EventSpawnDarkZoneEnemy:
			if (IPHCANENFNL == null)
			{
				IPHCANENFNL = new HABGINIGALC();
			}
			IPHCANENFNL.MergeFrom(FAGMGGJEEDO.IPHCANENFNL);
			break;
		case BDFOENPGMKI.EventAreaBorn:
			if (LBNOCIELFGN == null)
			{
				LBNOCIELFGN = new KFMOPJKFOCG();
			}
			LBNOCIELFGN.MergeFrom(FAGMGGJEEDO.LBNOCIELFGN);
			break;
		case BDFOENPGMKI.EventAreaRemove:
			if (ODFFAAKPHIO == null)
			{
				ODFFAAKPHIO = new DJOOCDPPOLA();
			}
			ODFFAAKPHIO.MergeFrom(FAGMGGJEEDO.ODFFAAKPHIO);
			break;
		case BDFOENPGMKI.EventDarkZoneSpawnEnemy:
			if (NKJLKDKBLKG == null)
			{
				NKJLKDKBLKG = new LIMAHNEMOAC();
			}
			NKJLKDKBLKG.MergeFrom(FAGMGGJEEDO.NKJLKDKBLKG);
			break;
		case BDFOENPGMKI.EventBuffCreatedByGM:
			if (IAICJDCDBLA == null)
			{
				IAICJDCDBLA = new OAOLOOMPNEL();
			}
			IAICJDCDBLA.MergeFrom(FAGMGGJEEDO.IAICJDCDBLA);
			break;
		case BDFOENPGMKI.EventUpdateSpecialTarget:
			if (GOFDFMMIPDF == null)
			{
				GOFDFMMIPDF = new CLNKHACHDGA();
			}
			GOFDFMMIPDF.MergeFrom(FAGMGGJEEDO.GOFDFMMIPDF);
			break;
		case BDFOENPGMKI.EventSynsStatisticInfo:
			if (HJHHPBBJKMK == null)
			{
				HJHHPBBJKMK = new EHDIOHFHCDC();
			}
			HJHHPBBJKMK.MergeFrom(FAGMGGJEEDO.HJHHPBBJKMK);
			break;
		case BDFOENPGMKI.EventAddSpecialTarget:
			if (POCKFDKECLH == null)
			{
				POCKFDKECLH = new MCNDEADEEBI();
			}
			POCKFDKECLH.MergeFrom(FAGMGGJEEDO.POCKFDKECLH);
			break;
		case BDFOENPGMKI.EventRewindRole:
			if (KFDDAEHNJNO == null)
			{
				KFDDAEHNJNO = new FEBJGMIODBC();
			}
			KFDDAEHNJNO.MergeFrom(FAGMGGJEEDO.KFDDAEHNJNO);
			break;
		case BDFOENPGMKI.EventChangeTimeScale:
			if (PIOBNDOIDCH == null)
			{
				PIOBNDOIDCH = new BGKIJHOALLP();
			}
			PIOBNDOIDCH.MergeFrom(FAGMGGJEEDO.PIOBNDOIDCH);
			break;
		case BDFOENPGMKI.EventDelayDestroyCoverGroupAfter:
			if (APCBDLFOAGG == null)
			{
				APCBDLFOAGG = new KJKCGFJBJJM();
			}
			APCBDLFOAGG.MergeFrom(FAGMGGJEEDO.APCBDLFOAGG);
			break;
		case BDFOENPGMKI.EventDelayDestroyCoverGroupBefore:
			if (JCDGOLCJEJH == null)
			{
				JCDGOLCJEJH = new GLMCJCODMGN();
			}
			JCDGOLCJEJH.MergeFrom(FAGMGGJEEDO.JCDGOLCJEJH);
			break;
		case BDFOENPGMKI.EventLoadStageMap:
			if (PMBANDJFGMD == null)
			{
				PMBANDJFGMD = new FDFNCKAOFJI();
			}
			PMBANDJFGMD.MergeFrom(FAGMGGJEEDO.PMBANDJFGMD);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CNMNOFMOAHG != 0)
		{
			num ^= CNMNOFMOAHG.GetHashCode();
		}
		if (MHBILKBFIJM != 0)
		{
			num ^= MHBILKBFIJM.GetHashCode();
		}
		num ^= FMKGOLCJMLO.GetHashCode();
		if (BNFMIPDHKBK != 0)
		{
			num ^= BNFMIPDHKBK.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventModifyDataForceSync)
		{
			num ^= HMFHPGBIONJ.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventPreload)
		{
			num ^= AKPMNLANADA.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventStageStart)
		{
			num ^= JBJHEMHJDNO.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventStageInitComplete)
		{
			num ^= MCIFOPCGBLI.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventBeforeFirstCampRoundStart)
		{
			num ^= FBPGEEGPFKL.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventCampRoundStart)
		{
			num ^= IGCKJHCBEPM.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventCampRoundOperationState)
		{
			num ^= MLOPNGFLINI.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleRoundStart)
		{
			num ^= NHOKJFDHKJN.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleRoundOver)
		{
			num ^= DIHMMGKAGLL.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventPostRoleRoundOver)
		{
			num ^= PFFGOCOGFFF.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventCampRoundOver)
		{
			num ^= BDLBPBAHKKA.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventBattleFinish)
		{
			num ^= MGFOBAJAAIO.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleLastRoundOverAfter)
		{
			num ^= AMMFKJAPDMC.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleUseSkill)
		{
			num ^= CMGGLHPABHK.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleMove)
		{
			num ^= NINGLPHEOLL.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleWithdraw)
		{
			num ^= DKJAGHCJPNM.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleEnterBulletTime)
		{
			num ^= KFPFOKJMIFA.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleInteraction)
		{
			num ^= HMBFPDDHCHG.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleExitBulletTime)
		{
			num ^= BBBDBJPMBAN.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventAbilityReleaseFailed)
		{
			num ^= OMAHFMIPBOM.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventExtraMoveChance)
		{
			num ^= KEFNJMOMDND.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleDelaySkillStateChange)
		{
			num ^= PGFMKONEBPK.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleStandBy)
		{
			num ^= OLDAFLDFDDF.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleGridTranslate)
		{
			num ^= OCNGLOPECNP.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventSalvoFire)
		{
			num ^= EMAMKCKNDMN.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.TriggerEvent)
		{
			num ^= CCCILKMGBBF.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleConveyerBelt)
		{
			num ^= NDIGAGMJFAF.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRolePushRod)
		{
			num ^= HCMEFGKOPIO.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleVerticalLift)
		{
			num ^= MBNPGKLFAKH.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventFragileCoverBreak)
		{
			num ^= FPHHBDPJDKF.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventBattleAchievement)
		{
			num ^= JAGHCIFKCKB.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRolePortal)
		{
			num ^= MNLGNEAIEJL.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleVariableConveyerBelt)
		{
			num ^= KGKEBGEALAG.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventVariableBeltChange)
		{
			num ^= PCJDDDOFKBG.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventMachineInvalid)
		{
			num ^= OLJBLLMLPGO.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventBindFragileCover)
		{
			num ^= CEJNPJIOANO.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventUpLandBreakRoleDown)
		{
			num ^= NLNFANFJEDF.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventCameraFocus)
		{
			num ^= IBJGLKGKPOJ.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventChangeStep)
		{
			num ^= LPHFGBKIPNO.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventUpdateIncubatorCountdown)
		{
			num ^= HENJCELKLAB.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventBattleGuide)
		{
			num ^= CAFHFOPHDLA.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventEnemyGroupAlarm)
		{
			num ^= ILKCLLBFMOA.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventSelectRole)
		{
			num ^= PNLBGCABLPF.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventGlobalVariableChanged)
		{
			num ^= KEGIFKIKBIE.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventForceAIDecide)
		{
			num ^= BDHPKGCFLGP.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventAddIncubatorGroup)
		{
			num ^= DFHHADCHDIG.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventWeeklypointsGuide)
		{
			num ^= DCBBJOFKKKJ.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventDzUtility)
		{
			num ^= EHJNEGFJNKJ.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventOnRoundEndRoleReset)
		{
			num ^= BNBCECPOFED.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventMachineBorn)
		{
			num ^= HBPGMPAPPGP.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventSpawnDarkZoneEnemy)
		{
			num ^= IPHCANENFNL.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventAreaBorn)
		{
			num ^= LBNOCIELFGN.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventAreaRemove)
		{
			num ^= ODFFAAKPHIO.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventDarkZoneSpawnEnemy)
		{
			num ^= NKJLKDKBLKG.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventBuffCreatedByGM)
		{
			num ^= IAICJDCDBLA.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventUpdateSpecialTarget)
		{
			num ^= GOFDFMMIPDF.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventSynsStatisticInfo)
		{
			num ^= HJHHPBBJKMK.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventAddSpecialTarget)
		{
			num ^= POCKFDKECLH.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRewindRole)
		{
			num ^= KFDDAEHNJNO.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventChangeTimeScale)
		{
			num ^= PIOBNDOIDCH.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventDelayDestroyCoverGroupAfter)
		{
			num ^= APCBDLFOAGG.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventDelayDestroyCoverGroupBefore)
		{
			num ^= JCDGOLCJEJH.GetHashCode();
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventLoadStageMap)
		{
			num ^= PMBANDJFGMD.GetHashCode();
		}
		num ^= (int)NFMKFPDAPIK;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CNMNOFMOAHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CNMNOFMOAHG);
		}
		if (MHBILKBFIJM != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MHBILKBFIJM);
		}
		num += FMKGOLCJMLO.CalculateSize(BCCCIJFPODM);
		if (BNFMIPDHKBK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BNFMIPDHKBK);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventModifyDataForceSync)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(HMFHPGBIONJ);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventPreload)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(AKPMNLANADA);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventStageStart)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JBJHEMHJDNO);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventStageInitComplete)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MCIFOPCGBLI);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventBeforeFirstCampRoundStart)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FBPGEEGPFKL);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventCampRoundStart)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(IGCKJHCBEPM);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventCampRoundOperationState)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MLOPNGFLINI);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleRoundStart)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NHOKJFDHKJN);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleRoundOver)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DIHMMGKAGLL);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventPostRoleRoundOver)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PFFGOCOGFFF);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventCampRoundOver)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BDLBPBAHKKA);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventBattleFinish)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MGFOBAJAAIO);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleLastRoundOverAfter)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(AMMFKJAPDMC);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleUseSkill)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CMGGLHPABHK);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleMove)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NINGLPHEOLL);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleWithdraw)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DKJAGHCJPNM);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleEnterBulletTime)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KFPFOKJMIFA);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleInteraction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(HMBFPDDHCHG);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleExitBulletTime)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BBBDBJPMBAN);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventAbilityReleaseFailed)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(OMAHFMIPBOM);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventExtraMoveChance)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KEFNJMOMDND);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleDelaySkillStateChange)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PGFMKONEBPK);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleStandBy)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(OLDAFLDFDDF);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleGridTranslate)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(OCNGLOPECNP);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventSalvoFire)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EMAMKCKNDMN);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.TriggerEvent)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CCCILKMGBBF);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleConveyerBelt)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NDIGAGMJFAF);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRolePushRod)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(HCMEFGKOPIO);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleVerticalLift)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MBNPGKLFAKH);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventFragileCoverBreak)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FPHHBDPJDKF);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventBattleAchievement)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JAGHCIFKCKB);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRolePortal)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MNLGNEAIEJL);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleVariableConveyerBelt)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KGKEBGEALAG);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventVariableBeltChange)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PCJDDDOFKBG);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventMachineInvalid)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(OLJBLLMLPGO);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventBindFragileCover)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CEJNPJIOANO);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventUpLandBreakRoleDown)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NLNFANFJEDF);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventCameraFocus)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(IBJGLKGKPOJ);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventChangeStep)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(LPHFGBKIPNO);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventUpdateIncubatorCountdown)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(HENJCELKLAB);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventBattleGuide)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CAFHFOPHDLA);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventEnemyGroupAlarm)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(ILKCLLBFMOA);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventSelectRole)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PNLBGCABLPF);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventGlobalVariableChanged)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KEGIFKIKBIE);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventForceAIDecide)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BDHPKGCFLGP);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventAddIncubatorGroup)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DFHHADCHDIG);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventWeeklypointsGuide)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DCBBJOFKKKJ);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventDzUtility)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EHJNEGFJNKJ);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventOnRoundEndRoleReset)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BNBCECPOFED);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventMachineBorn)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(HBPGMPAPPGP);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventSpawnDarkZoneEnemy)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(IPHCANENFNL);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventAreaBorn)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(LBNOCIELFGN);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventAreaRemove)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(ODFFAAKPHIO);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventDarkZoneSpawnEnemy)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NKJLKDKBLKG);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventBuffCreatedByGM)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(IAICJDCDBLA);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventUpdateSpecialTarget)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GOFDFMMIPDF);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventSynsStatisticInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(HJHHPBBJKMK);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventAddSpecialTarget)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(POCKFDKECLH);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRewindRole)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KFDDAEHNJNO);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventChangeTimeScale)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PIOBNDOIDCH);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventDelayDestroyCoverGroupAfter)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(APCBDLFOAGG);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventDelayDestroyCoverGroupBefore)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JCDGOLCJEJH);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventLoadStageMap)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PMBANDJFGMD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public COGIONIMADL()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public COGIONIMADL(COGIONIMADL FAGMGGJEEDO)
		: this()
	{
		LIIEEOGANFM = FAGMGGJEEDO.LIIEEOGANFM;
		EEMBNJADDEC = FAGMGGJEEDO.EEMBNJADDEC;
		FMKGOLCJMLO = FAGMGGJEEDO.FMKGOLCJMLO.Clone();
		CNMFGFIBJJE = FAGMGGJEEDO.CNMFGFIBJJE;
		switch (FAGMGGJEEDO.BMNIEEOHEIA)
		{
		case BDFOENPGMKI.EventModifyDataForceSync:
			HMFHPGBIONJ = FAGMGGJEEDO.HMFHPGBIONJ.Clone();
			break;
		case BDFOENPGMKI.EventPreload:
			AKPMNLANADA = FAGMGGJEEDO.AKPMNLANADA.Clone();
			break;
		case BDFOENPGMKI.EventStageStart:
			JBJHEMHJDNO = FAGMGGJEEDO.JBJHEMHJDNO.Clone();
			break;
		case BDFOENPGMKI.EventStageInitComplete:
			MCIFOPCGBLI = FAGMGGJEEDO.MCIFOPCGBLI.Clone();
			break;
		case BDFOENPGMKI.EventBeforeFirstCampRoundStart:
			FBPGEEGPFKL = FAGMGGJEEDO.FBPGEEGPFKL.Clone();
			break;
		case BDFOENPGMKI.EventCampRoundStart:
			IGCKJHCBEPM = FAGMGGJEEDO.IGCKJHCBEPM.Clone();
			break;
		case BDFOENPGMKI.EventCampRoundOperationState:
			MLOPNGFLINI = FAGMGGJEEDO.MLOPNGFLINI.Clone();
			break;
		case BDFOENPGMKI.EventRoleRoundStart:
			NHOKJFDHKJN = FAGMGGJEEDO.NHOKJFDHKJN.Clone();
			break;
		case BDFOENPGMKI.EventRoleRoundOver:
			DIHMMGKAGLL = FAGMGGJEEDO.DIHMMGKAGLL.Clone();
			break;
		case BDFOENPGMKI.EventPostRoleRoundOver:
			PFFGOCOGFFF = FAGMGGJEEDO.PFFGOCOGFFF.Clone();
			break;
		case BDFOENPGMKI.EventCampRoundOver:
			BDLBPBAHKKA = FAGMGGJEEDO.BDLBPBAHKKA.Clone();
			break;
		case BDFOENPGMKI.EventBattleFinish:
			MGFOBAJAAIO = FAGMGGJEEDO.MGFOBAJAAIO.Clone();
			break;
		case BDFOENPGMKI.EventRoleLastRoundOverAfter:
			AMMFKJAPDMC = FAGMGGJEEDO.AMMFKJAPDMC.Clone();
			break;
		case BDFOENPGMKI.EventRoleUseSkill:
			CMGGLHPABHK = FAGMGGJEEDO.CMGGLHPABHK.Clone();
			break;
		case BDFOENPGMKI.EventRoleMove:
			NINGLPHEOLL = FAGMGGJEEDO.NINGLPHEOLL.Clone();
			break;
		case BDFOENPGMKI.EventRoleWithdraw:
			DKJAGHCJPNM = FAGMGGJEEDO.DKJAGHCJPNM.Clone();
			break;
		case BDFOENPGMKI.EventRoleEnterBulletTime:
			KFPFOKJMIFA = FAGMGGJEEDO.KFPFOKJMIFA.Clone();
			break;
		case BDFOENPGMKI.EventRoleInteraction:
			HMBFPDDHCHG = FAGMGGJEEDO.HMBFPDDHCHG.Clone();
			break;
		case BDFOENPGMKI.EventRoleExitBulletTime:
			BBBDBJPMBAN = FAGMGGJEEDO.BBBDBJPMBAN.Clone();
			break;
		case BDFOENPGMKI.EventAbilityReleaseFailed:
			OMAHFMIPBOM = FAGMGGJEEDO.OMAHFMIPBOM.Clone();
			break;
		case BDFOENPGMKI.EventExtraMoveChance:
			KEFNJMOMDND = FAGMGGJEEDO.KEFNJMOMDND.Clone();
			break;
		case BDFOENPGMKI.EventRoleDelaySkillStateChange:
			PGFMKONEBPK = FAGMGGJEEDO.PGFMKONEBPK.Clone();
			break;
		case BDFOENPGMKI.EventRoleStandBy:
			OLDAFLDFDDF = FAGMGGJEEDO.OLDAFLDFDDF.Clone();
			break;
		case BDFOENPGMKI.EventRoleGridTranslate:
			OCNGLOPECNP = FAGMGGJEEDO.OCNGLOPECNP.Clone();
			break;
		case BDFOENPGMKI.EventSalvoFire:
			EMAMKCKNDMN = FAGMGGJEEDO.EMAMKCKNDMN.Clone();
			break;
		case BDFOENPGMKI.TriggerEvent:
			CCCILKMGBBF = FAGMGGJEEDO.CCCILKMGBBF.Clone();
			break;
		case BDFOENPGMKI.EventRoleConveyerBelt:
			NDIGAGMJFAF = FAGMGGJEEDO.NDIGAGMJFAF.Clone();
			break;
		case BDFOENPGMKI.EventRolePushRod:
			HCMEFGKOPIO = FAGMGGJEEDO.HCMEFGKOPIO.Clone();
			break;
		case BDFOENPGMKI.EventRoleVerticalLift:
			MBNPGKLFAKH = FAGMGGJEEDO.MBNPGKLFAKH.Clone();
			break;
		case BDFOENPGMKI.EventFragileCoverBreak:
			FPHHBDPJDKF = FAGMGGJEEDO.FPHHBDPJDKF.Clone();
			break;
		case BDFOENPGMKI.EventBattleAchievement:
			JAGHCIFKCKB = FAGMGGJEEDO.JAGHCIFKCKB.Clone();
			break;
		case BDFOENPGMKI.EventRolePortal:
			MNLGNEAIEJL = FAGMGGJEEDO.MNLGNEAIEJL.Clone();
			break;
		case BDFOENPGMKI.EventRoleVariableConveyerBelt:
			KGKEBGEALAG = FAGMGGJEEDO.KGKEBGEALAG.Clone();
			break;
		case BDFOENPGMKI.EventVariableBeltChange:
			PCJDDDOFKBG = FAGMGGJEEDO.PCJDDDOFKBG.Clone();
			break;
		case BDFOENPGMKI.EventMachineInvalid:
			OLJBLLMLPGO = FAGMGGJEEDO.OLJBLLMLPGO.Clone();
			break;
		case BDFOENPGMKI.EventBindFragileCover:
			CEJNPJIOANO = FAGMGGJEEDO.CEJNPJIOANO.Clone();
			break;
		case BDFOENPGMKI.EventUpLandBreakRoleDown:
			NLNFANFJEDF = FAGMGGJEEDO.NLNFANFJEDF.Clone();
			break;
		case BDFOENPGMKI.EventCameraFocus:
			IBJGLKGKPOJ = FAGMGGJEEDO.IBJGLKGKPOJ.Clone();
			break;
		case BDFOENPGMKI.EventChangeStep:
			LPHFGBKIPNO = FAGMGGJEEDO.LPHFGBKIPNO.Clone();
			break;
		case BDFOENPGMKI.EventUpdateIncubatorCountdown:
			HENJCELKLAB = FAGMGGJEEDO.HENJCELKLAB.Clone();
			break;
		case BDFOENPGMKI.EventBattleGuide:
			CAFHFOPHDLA = FAGMGGJEEDO.CAFHFOPHDLA.Clone();
			break;
		case BDFOENPGMKI.EventEnemyGroupAlarm:
			ILKCLLBFMOA = FAGMGGJEEDO.ILKCLLBFMOA.Clone();
			break;
		case BDFOENPGMKI.EventSelectRole:
			PNLBGCABLPF = FAGMGGJEEDO.PNLBGCABLPF.Clone();
			break;
		case BDFOENPGMKI.EventGlobalVariableChanged:
			KEGIFKIKBIE = FAGMGGJEEDO.KEGIFKIKBIE.Clone();
			break;
		case BDFOENPGMKI.EventForceAIDecide:
			BDHPKGCFLGP = FAGMGGJEEDO.BDHPKGCFLGP.Clone();
			break;
		case BDFOENPGMKI.EventAddIncubatorGroup:
			DFHHADCHDIG = FAGMGGJEEDO.DFHHADCHDIG.Clone();
			break;
		case BDFOENPGMKI.EventWeeklypointsGuide:
			DCBBJOFKKKJ = FAGMGGJEEDO.DCBBJOFKKKJ.Clone();
			break;
		case BDFOENPGMKI.EventDzUtility:
			EHJNEGFJNKJ = FAGMGGJEEDO.EHJNEGFJNKJ.Clone();
			break;
		case BDFOENPGMKI.EventOnRoundEndRoleReset:
			BNBCECPOFED = FAGMGGJEEDO.BNBCECPOFED.Clone();
			break;
		case BDFOENPGMKI.EventMachineBorn:
			HBPGMPAPPGP = FAGMGGJEEDO.HBPGMPAPPGP.Clone();
			break;
		case BDFOENPGMKI.EventSpawnDarkZoneEnemy:
			IPHCANENFNL = FAGMGGJEEDO.IPHCANENFNL.Clone();
			break;
		case BDFOENPGMKI.EventAreaBorn:
			LBNOCIELFGN = FAGMGGJEEDO.LBNOCIELFGN.Clone();
			break;
		case BDFOENPGMKI.EventAreaRemove:
			ODFFAAKPHIO = FAGMGGJEEDO.ODFFAAKPHIO.Clone();
			break;
		case BDFOENPGMKI.EventDarkZoneSpawnEnemy:
			NKJLKDKBLKG = FAGMGGJEEDO.NKJLKDKBLKG.Clone();
			break;
		case BDFOENPGMKI.EventBuffCreatedByGM:
			IAICJDCDBLA = FAGMGGJEEDO.IAICJDCDBLA.Clone();
			break;
		case BDFOENPGMKI.EventUpdateSpecialTarget:
			GOFDFMMIPDF = FAGMGGJEEDO.GOFDFMMIPDF.Clone();
			break;
		case BDFOENPGMKI.EventSynsStatisticInfo:
			HJHHPBBJKMK = FAGMGGJEEDO.HJHHPBBJKMK.Clone();
			break;
		case BDFOENPGMKI.EventAddSpecialTarget:
			POCKFDKECLH = FAGMGGJEEDO.POCKFDKECLH.Clone();
			break;
		case BDFOENPGMKI.EventRewindRole:
			KFDDAEHNJNO = FAGMGGJEEDO.KFDDAEHNJNO.Clone();
			break;
		case BDFOENPGMKI.EventChangeTimeScale:
			PIOBNDOIDCH = FAGMGGJEEDO.PIOBNDOIDCH.Clone();
			break;
		case BDFOENPGMKI.EventDelayDestroyCoverGroupAfter:
			APCBDLFOAGG = FAGMGGJEEDO.APCBDLFOAGG.Clone();
			break;
		case BDFOENPGMKI.EventDelayDestroyCoverGroupBefore:
			JCDGOLCJEJH = FAGMGGJEEDO.JCDGOLCJEJH.Clone();
			break;
		case BDFOENPGMKI.EventLoadStageMap:
			PMBANDJFGMD = FAGMGGJEEDO.PMBANDJFGMD.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public COGIONIMADL Clone()
	{
		return new COGIONIMADL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CNMNOFMOAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CNMNOFMOAHG);
		}
		if (MHBILKBFIJM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(MHBILKBFIJM);
		}
		FMKGOLCJMLO.WriteTo(ref PIDKCNDGKEF, BCCCIJFPODM);
		if (BNFMIPDHKBK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(BNFMIPDHKBK);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventModifyDataForceSync)
		{
			PIDKCNDGKEF.WriteRawTag(146, 6);
			PIDKCNDGKEF.WriteMessage(HMFHPGBIONJ);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventPreload)
		{
			PIDKCNDGKEF.WriteRawTag(154, 6);
			PIDKCNDGKEF.WriteMessage(AKPMNLANADA);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventStageStart)
		{
			PIDKCNDGKEF.WriteRawTag(162, 6);
			PIDKCNDGKEF.WriteMessage(JBJHEMHJDNO);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventStageInitComplete)
		{
			PIDKCNDGKEF.WriteRawTag(170, 6);
			PIDKCNDGKEF.WriteMessage(MCIFOPCGBLI);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventBeforeFirstCampRoundStart)
		{
			PIDKCNDGKEF.WriteRawTag(178, 6);
			PIDKCNDGKEF.WriteMessage(FBPGEEGPFKL);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventCampRoundStart)
		{
			PIDKCNDGKEF.WriteRawTag(186, 6);
			PIDKCNDGKEF.WriteMessage(IGCKJHCBEPM);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventCampRoundOperationState)
		{
			PIDKCNDGKEF.WriteRawTag(194, 6);
			PIDKCNDGKEF.WriteMessage(MLOPNGFLINI);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleRoundStart)
		{
			PIDKCNDGKEF.WriteRawTag(202, 6);
			PIDKCNDGKEF.WriteMessage(NHOKJFDHKJN);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleRoundOver)
		{
			PIDKCNDGKEF.WriteRawTag(210, 6);
			PIDKCNDGKEF.WriteMessage(DIHMMGKAGLL);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventPostRoleRoundOver)
		{
			PIDKCNDGKEF.WriteRawTag(218, 6);
			PIDKCNDGKEF.WriteMessage(PFFGOCOGFFF);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventCampRoundOver)
		{
			PIDKCNDGKEF.WriteRawTag(226, 6);
			PIDKCNDGKEF.WriteMessage(BDLBPBAHKKA);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventBattleFinish)
		{
			PIDKCNDGKEF.WriteRawTag(234, 6);
			PIDKCNDGKEF.WriteMessage(MGFOBAJAAIO);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleLastRoundOverAfter)
		{
			PIDKCNDGKEF.WriteRawTag(242, 6);
			PIDKCNDGKEF.WriteMessage(AMMFKJAPDMC);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventCameraFocus)
		{
			PIDKCNDGKEF.WriteRawTag(162, 7);
			PIDKCNDGKEF.WriteMessage(IBJGLKGKPOJ);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventChangeStep)
		{
			PIDKCNDGKEF.WriteRawTag(186, 7);
			PIDKCNDGKEF.WriteMessage(LPHFGBKIPNO);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventUpdateIncubatorCountdown)
		{
			PIDKCNDGKEF.WriteRawTag(194, 7);
			PIDKCNDGKEF.WriteMessage(HENJCELKLAB);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventBattleGuide)
		{
			PIDKCNDGKEF.WriteRawTag(202, 7);
			PIDKCNDGKEF.WriteMessage(CAFHFOPHDLA);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventEnemyGroupAlarm)
		{
			PIDKCNDGKEF.WriteRawTag(210, 7);
			PIDKCNDGKEF.WriteMessage(ILKCLLBFMOA);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventSelectRole)
		{
			PIDKCNDGKEF.WriteRawTag(218, 7);
			PIDKCNDGKEF.WriteMessage(PNLBGCABLPF);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventGlobalVariableChanged)
		{
			PIDKCNDGKEF.WriteRawTag(226, 7);
			PIDKCNDGKEF.WriteMessage(KEGIFKIKBIE);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventForceAIDecide)
		{
			PIDKCNDGKEF.WriteRawTag(234, 7);
			PIDKCNDGKEF.WriteMessage(BDHPKGCFLGP);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventAddIncubatorGroup)
		{
			PIDKCNDGKEF.WriteRawTag(242, 7);
			PIDKCNDGKEF.WriteMessage(DFHHADCHDIG);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventWeeklypointsGuide)
		{
			PIDKCNDGKEF.WriteRawTag(250, 7);
			PIDKCNDGKEF.WriteMessage(DCBBJOFKKKJ);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventDzUtility)
		{
			PIDKCNDGKEF.WriteRawTag(154, 8);
			PIDKCNDGKEF.WriteMessage(EHJNEGFJNKJ);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventOnRoundEndRoleReset)
		{
			PIDKCNDGKEF.WriteRawTag(210, 8);
			PIDKCNDGKEF.WriteMessage(BNBCECPOFED);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventMachineBorn)
		{
			PIDKCNDGKEF.WriteRawTag(218, 8);
			PIDKCNDGKEF.WriteMessage(HBPGMPAPPGP);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventSpawnDarkZoneEnemy)
		{
			PIDKCNDGKEF.WriteRawTag(226, 8);
			PIDKCNDGKEF.WriteMessage(IPHCANENFNL);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventAreaBorn)
		{
			PIDKCNDGKEF.WriteRawTag(234, 8);
			PIDKCNDGKEF.WriteMessage(LBNOCIELFGN);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventAreaRemove)
		{
			PIDKCNDGKEF.WriteRawTag(242, 8);
			PIDKCNDGKEF.WriteMessage(ODFFAAKPHIO);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventDarkZoneSpawnEnemy)
		{
			PIDKCNDGKEF.WriteRawTag(194, 9);
			PIDKCNDGKEF.WriteMessage(NKJLKDKBLKG);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventBuffCreatedByGM)
		{
			PIDKCNDGKEF.WriteRawTag(226, 9);
			PIDKCNDGKEF.WriteMessage(IAICJDCDBLA);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventUpdateSpecialTarget)
		{
			PIDKCNDGKEF.WriteRawTag(162, 10);
			PIDKCNDGKEF.WriteMessage(GOFDFMMIPDF);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventSynsStatisticInfo)
		{
			PIDKCNDGKEF.WriteRawTag(178, 10);
			PIDKCNDGKEF.WriteMessage(HJHHPBBJKMK);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventAddSpecialTarget)
		{
			PIDKCNDGKEF.WriteRawTag(186, 10);
			PIDKCNDGKEF.WriteMessage(POCKFDKECLH);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRewindRole)
		{
			PIDKCNDGKEF.WriteRawTag(194, 10);
			PIDKCNDGKEF.WriteMessage(KFDDAEHNJNO);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventChangeTimeScale)
		{
			PIDKCNDGKEF.WriteRawTag(202, 10);
			PIDKCNDGKEF.WriteMessage(PIOBNDOIDCH);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleUseSkill)
		{
			PIDKCNDGKEF.WriteRawTag(210, 12);
			PIDKCNDGKEF.WriteMessage(CMGGLHPABHK);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleMove)
		{
			PIDKCNDGKEF.WriteRawTag(218, 12);
			PIDKCNDGKEF.WriteMessage(NINGLPHEOLL);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleWithdraw)
		{
			PIDKCNDGKEF.WriteRawTag(226, 12);
			PIDKCNDGKEF.WriteMessage(DKJAGHCJPNM);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleEnterBulletTime)
		{
			PIDKCNDGKEF.WriteRawTag(234, 12);
			PIDKCNDGKEF.WriteMessage(KFPFOKJMIFA);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleInteraction)
		{
			PIDKCNDGKEF.WriteRawTag(242, 12);
			PIDKCNDGKEF.WriteMessage(HMBFPDDHCHG);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleExitBulletTime)
		{
			PIDKCNDGKEF.WriteRawTag(250, 12);
			PIDKCNDGKEF.WriteMessage(BBBDBJPMBAN);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventAbilityReleaseFailed)
		{
			PIDKCNDGKEF.WriteRawTag(138, 13);
			PIDKCNDGKEF.WriteMessage(OMAHFMIPBOM);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventExtraMoveChance)
		{
			PIDKCNDGKEF.WriteRawTag(146, 13);
			PIDKCNDGKEF.WriteMessage(KEFNJMOMDND);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleDelaySkillStateChange)
		{
			PIDKCNDGKEF.WriteRawTag(154, 13);
			PIDKCNDGKEF.WriteMessage(PGFMKONEBPK);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleStandBy)
		{
			PIDKCNDGKEF.WriteRawTag(170, 13);
			PIDKCNDGKEF.WriteMessage(OLDAFLDFDDF);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleGridTranslate)
		{
			PIDKCNDGKEF.WriteRawTag(178, 13);
			PIDKCNDGKEF.WriteMessage(OCNGLOPECNP);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventSalvoFire)
		{
			PIDKCNDGKEF.WriteRawTag(186, 13);
			PIDKCNDGKEF.WriteMessage(EMAMKCKNDMN);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.TriggerEvent)
		{
			PIDKCNDGKEF.WriteRawTag(226, 18);
			PIDKCNDGKEF.WriteMessage(CCCILKMGBBF);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleConveyerBelt)
		{
			PIDKCNDGKEF.WriteRawTag(130, 69);
			PIDKCNDGKEF.WriteMessage(NDIGAGMJFAF);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRolePushRod)
		{
			PIDKCNDGKEF.WriteRawTag(138, 69);
			PIDKCNDGKEF.WriteMessage(HCMEFGKOPIO);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleVerticalLift)
		{
			PIDKCNDGKEF.WriteRawTag(146, 69);
			PIDKCNDGKEF.WriteMessage(MBNPGKLFAKH);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventFragileCoverBreak)
		{
			PIDKCNDGKEF.WriteRawTag(154, 69);
			PIDKCNDGKEF.WriteMessage(FPHHBDPJDKF);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventBattleAchievement)
		{
			PIDKCNDGKEF.WriteRawTag(162, 69);
			PIDKCNDGKEF.WriteMessage(JAGHCIFKCKB);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRolePortal)
		{
			PIDKCNDGKEF.WriteRawTag(170, 69);
			PIDKCNDGKEF.WriteMessage(MNLGNEAIEJL);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleVariableConveyerBelt)
		{
			PIDKCNDGKEF.WriteRawTag(178, 69);
			PIDKCNDGKEF.WriteMessage(KGKEBGEALAG);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventVariableBeltChange)
		{
			PIDKCNDGKEF.WriteRawTag(186, 69);
			PIDKCNDGKEF.WriteMessage(PCJDDDOFKBG);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventMachineInvalid)
		{
			PIDKCNDGKEF.WriteRawTag(194, 69);
			PIDKCNDGKEF.WriteMessage(OLJBLLMLPGO);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventBindFragileCover)
		{
			PIDKCNDGKEF.WriteRawTag(202, 69);
			PIDKCNDGKEF.WriteMessage(CEJNPJIOANO);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventUpLandBreakRoleDown)
		{
			PIDKCNDGKEF.WriteRawTag(210, 69);
			PIDKCNDGKEF.WriteMessage(NLNFANFJEDF);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventDelayDestroyCoverGroupAfter)
		{
			PIDKCNDGKEF.WriteRawTag(130, 75);
			PIDKCNDGKEF.WriteMessage(APCBDLFOAGG);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventDelayDestroyCoverGroupBefore)
		{
			PIDKCNDGKEF.WriteRawTag(138, 75);
			PIDKCNDGKEF.WriteMessage(JCDGOLCJEJH);
		}
		if (NFMKFPDAPIK == BDFOENPGMKI.EventLoadStageMap)
		{
			PIDKCNDGKEF.WriteRawTag(162, 81);
			PIDKCNDGKEF.WriteMessage(PMBANDJFGMD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void DHMJIMGBMHD()
	{
		NFMKFPDAPIK = BDFOENPGMKI.None;
		IFGEKNPHOLG = null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(COGIONIMADL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CNMNOFMOAHG != FAGMGGJEEDO.CNMNOFMOAHG)
		{
			return false;
		}
		if (MHBILKBFIJM != FAGMGGJEEDO.MHBILKBFIJM)
		{
			return false;
		}
		if (!FMKGOLCJMLO.Equals(FAGMGGJEEDO.FMKGOLCJMLO))
		{
			return false;
		}
		if (BNFMIPDHKBK != FAGMGGJEEDO.BNFMIPDHKBK)
		{
			return false;
		}
		if (!object.Equals(HMFHPGBIONJ, FAGMGGJEEDO.HMFHPGBIONJ))
		{
			return false;
		}
		if (!object.Equals(AKPMNLANADA, FAGMGGJEEDO.AKPMNLANADA))
		{
			return false;
		}
		if (!object.Equals(JBJHEMHJDNO, FAGMGGJEEDO.JBJHEMHJDNO))
		{
			return false;
		}
		if (!object.Equals(MCIFOPCGBLI, FAGMGGJEEDO.MCIFOPCGBLI))
		{
			return false;
		}
		if (!object.Equals(FBPGEEGPFKL, FAGMGGJEEDO.FBPGEEGPFKL))
		{
			return false;
		}
		if (!object.Equals(IGCKJHCBEPM, FAGMGGJEEDO.IGCKJHCBEPM))
		{
			return false;
		}
		if (!object.Equals(MLOPNGFLINI, FAGMGGJEEDO.MLOPNGFLINI))
		{
			return false;
		}
		if (!object.Equals(NHOKJFDHKJN, FAGMGGJEEDO.NHOKJFDHKJN))
		{
			return false;
		}
		if (!object.Equals(DIHMMGKAGLL, FAGMGGJEEDO.DIHMMGKAGLL))
		{
			return false;
		}
		if (!object.Equals(PFFGOCOGFFF, FAGMGGJEEDO.PFFGOCOGFFF))
		{
			return false;
		}
		if (!object.Equals(BDLBPBAHKKA, FAGMGGJEEDO.BDLBPBAHKKA))
		{
			return false;
		}
		if (!object.Equals(MGFOBAJAAIO, FAGMGGJEEDO.MGFOBAJAAIO))
		{
			return false;
		}
		if (!object.Equals(AMMFKJAPDMC, FAGMGGJEEDO.AMMFKJAPDMC))
		{
			return false;
		}
		if (!object.Equals(CMGGLHPABHK, FAGMGGJEEDO.CMGGLHPABHK))
		{
			return false;
		}
		if (!object.Equals(NINGLPHEOLL, FAGMGGJEEDO.NINGLPHEOLL))
		{
			return false;
		}
		if (!object.Equals(DKJAGHCJPNM, FAGMGGJEEDO.DKJAGHCJPNM))
		{
			return false;
		}
		if (!object.Equals(KFPFOKJMIFA, FAGMGGJEEDO.KFPFOKJMIFA))
		{
			return false;
		}
		if (!object.Equals(HMBFPDDHCHG, FAGMGGJEEDO.HMBFPDDHCHG))
		{
			return false;
		}
		if (!object.Equals(BBBDBJPMBAN, FAGMGGJEEDO.BBBDBJPMBAN))
		{
			return false;
		}
		if (!object.Equals(OMAHFMIPBOM, FAGMGGJEEDO.OMAHFMIPBOM))
		{
			return false;
		}
		if (!object.Equals(KEFNJMOMDND, FAGMGGJEEDO.KEFNJMOMDND))
		{
			return false;
		}
		if (!object.Equals(PGFMKONEBPK, FAGMGGJEEDO.PGFMKONEBPK))
		{
			return false;
		}
		if (!object.Equals(OLDAFLDFDDF, FAGMGGJEEDO.OLDAFLDFDDF))
		{
			return false;
		}
		if (!object.Equals(OCNGLOPECNP, FAGMGGJEEDO.OCNGLOPECNP))
		{
			return false;
		}
		if (!object.Equals(EMAMKCKNDMN, FAGMGGJEEDO.EMAMKCKNDMN))
		{
			return false;
		}
		if (!object.Equals(CCCILKMGBBF, FAGMGGJEEDO.CCCILKMGBBF))
		{
			return false;
		}
		if (!object.Equals(NDIGAGMJFAF, FAGMGGJEEDO.NDIGAGMJFAF))
		{
			return false;
		}
		if (!object.Equals(HCMEFGKOPIO, FAGMGGJEEDO.HCMEFGKOPIO))
		{
			return false;
		}
		if (!object.Equals(MBNPGKLFAKH, FAGMGGJEEDO.MBNPGKLFAKH))
		{
			return false;
		}
		if (!object.Equals(FPHHBDPJDKF, FAGMGGJEEDO.FPHHBDPJDKF))
		{
			return false;
		}
		if (!object.Equals(JAGHCIFKCKB, FAGMGGJEEDO.JAGHCIFKCKB))
		{
			return false;
		}
		if (!object.Equals(MNLGNEAIEJL, FAGMGGJEEDO.MNLGNEAIEJL))
		{
			return false;
		}
		if (!object.Equals(KGKEBGEALAG, FAGMGGJEEDO.KGKEBGEALAG))
		{
			return false;
		}
		if (!object.Equals(PCJDDDOFKBG, FAGMGGJEEDO.PCJDDDOFKBG))
		{
			return false;
		}
		if (!object.Equals(OLJBLLMLPGO, FAGMGGJEEDO.OLJBLLMLPGO))
		{
			return false;
		}
		if (!object.Equals(CEJNPJIOANO, FAGMGGJEEDO.CEJNPJIOANO))
		{
			return false;
		}
		if (!object.Equals(NLNFANFJEDF, FAGMGGJEEDO.NLNFANFJEDF))
		{
			return false;
		}
		if (!object.Equals(IBJGLKGKPOJ, FAGMGGJEEDO.IBJGLKGKPOJ))
		{
			return false;
		}
		if (!object.Equals(LPHFGBKIPNO, FAGMGGJEEDO.LPHFGBKIPNO))
		{
			return false;
		}
		if (!object.Equals(HENJCELKLAB, FAGMGGJEEDO.HENJCELKLAB))
		{
			return false;
		}
		if (!object.Equals(CAFHFOPHDLA, FAGMGGJEEDO.CAFHFOPHDLA))
		{
			return false;
		}
		if (!object.Equals(ILKCLLBFMOA, FAGMGGJEEDO.ILKCLLBFMOA))
		{
			return false;
		}
		if (!object.Equals(PNLBGCABLPF, FAGMGGJEEDO.PNLBGCABLPF))
		{
			return false;
		}
		if (!object.Equals(KEGIFKIKBIE, FAGMGGJEEDO.KEGIFKIKBIE))
		{
			return false;
		}
		if (!object.Equals(BDHPKGCFLGP, FAGMGGJEEDO.BDHPKGCFLGP))
		{
			return false;
		}
		if (!object.Equals(DFHHADCHDIG, FAGMGGJEEDO.DFHHADCHDIG))
		{
			return false;
		}
		if (!object.Equals(DCBBJOFKKKJ, FAGMGGJEEDO.DCBBJOFKKKJ))
		{
			return false;
		}
		if (!object.Equals(EHJNEGFJNKJ, FAGMGGJEEDO.EHJNEGFJNKJ))
		{
			return false;
		}
		if (!object.Equals(BNBCECPOFED, FAGMGGJEEDO.BNBCECPOFED))
		{
			return false;
		}
		if (!object.Equals(HBPGMPAPPGP, FAGMGGJEEDO.HBPGMPAPPGP))
		{
			return false;
		}
		if (!object.Equals(IPHCANENFNL, FAGMGGJEEDO.IPHCANENFNL))
		{
			return false;
		}
		if (!object.Equals(LBNOCIELFGN, FAGMGGJEEDO.LBNOCIELFGN))
		{
			return false;
		}
		if (!object.Equals(ODFFAAKPHIO, FAGMGGJEEDO.ODFFAAKPHIO))
		{
			return false;
		}
		if (!object.Equals(NKJLKDKBLKG, FAGMGGJEEDO.NKJLKDKBLKG))
		{
			return false;
		}
		if (!object.Equals(IAICJDCDBLA, FAGMGGJEEDO.IAICJDCDBLA))
		{
			return false;
		}
		if (!object.Equals(GOFDFMMIPDF, FAGMGGJEEDO.GOFDFMMIPDF))
		{
			return false;
		}
		if (!object.Equals(HJHHPBBJKMK, FAGMGGJEEDO.HJHHPBBJKMK))
		{
			return false;
		}
		if (!object.Equals(POCKFDKECLH, FAGMGGJEEDO.POCKFDKECLH))
		{
			return false;
		}
		if (!object.Equals(KFDDAEHNJNO, FAGMGGJEEDO.KFDDAEHNJNO))
		{
			return false;
		}
		if (!object.Equals(PIOBNDOIDCH, FAGMGGJEEDO.PIOBNDOIDCH))
		{
			return false;
		}
		if (!object.Equals(APCBDLFOAGG, FAGMGGJEEDO.APCBDLFOAGG))
		{
			return false;
		}
		if (!object.Equals(JCDGOLCJEJH, FAGMGGJEEDO.JCDGOLCJEJH))
		{
			return false;
		}
		if (!object.Equals(PMBANDJFGMD, FAGMGGJEEDO.PMBANDJFGMD))
		{
			return false;
		}
		if (BMNIEEOHEIA != FAGMGGJEEDO.BMNIEEOHEIA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
				CNMNOFMOAHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				MHBILKBFIJM = NJLELAOLJLP.ReadInt32();
				break;
			case 26u:
				FMKGOLCJMLO.AddEntriesFrom(ref NJLELAOLJLP, BCCCIJFPODM);
				break;
			case 32u:
				BNFMIPDHKBK = NJLELAOLJLP.ReadInt32();
				break;
			case 786u:
			{
				JAGOCPPCGHH jAGOCPPCGHH = new JAGOCPPCGHH();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventModifyDataForceSync)
				{
					jAGOCPPCGHH.MergeFrom(HMFHPGBIONJ);
				}
				NJLELAOLJLP.ReadMessage(jAGOCPPCGHH);
				HMFHPGBIONJ = jAGOCPPCGHH;
				break;
			}
			case 794u:
			{
				JBFGOCFCIDC jBFGOCFCIDC = new JBFGOCFCIDC();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventPreload)
				{
					jBFGOCFCIDC.MergeFrom(AKPMNLANADA);
				}
				NJLELAOLJLP.ReadMessage(jBFGOCFCIDC);
				AKPMNLANADA = jBFGOCFCIDC;
				break;
			}
			case 802u:
			{
				LDBPHMHJHPH lDBPHMHJHPH = new LDBPHMHJHPH();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventStageStart)
				{
					lDBPHMHJHPH.MergeFrom(JBJHEMHJDNO);
				}
				NJLELAOLJLP.ReadMessage(lDBPHMHJHPH);
				JBJHEMHJDNO = lDBPHMHJHPH;
				break;
			}
			case 810u:
			{
				NAJJABEBBFA nAJJABEBBFA = new NAJJABEBBFA();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventStageInitComplete)
				{
					nAJJABEBBFA.MergeFrom(MCIFOPCGBLI);
				}
				NJLELAOLJLP.ReadMessage(nAJJABEBBFA);
				MCIFOPCGBLI = nAJJABEBBFA;
				break;
			}
			case 818u:
			{
				HFAAKPCGECJ hFAAKPCGECJ = new HFAAKPCGECJ();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventBeforeFirstCampRoundStart)
				{
					hFAAKPCGECJ.MergeFrom(FBPGEEGPFKL);
				}
				NJLELAOLJLP.ReadMessage(hFAAKPCGECJ);
				FBPGEEGPFKL = hFAAKPCGECJ;
				break;
			}
			case 826u:
			{
				EPOJEHOHGLN ePOJEHOHGLN = new EPOJEHOHGLN();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventCampRoundStart)
				{
					ePOJEHOHGLN.MergeFrom(IGCKJHCBEPM);
				}
				NJLELAOLJLP.ReadMessage(ePOJEHOHGLN);
				IGCKJHCBEPM = ePOJEHOHGLN;
				break;
			}
			case 834u:
			{
				AGJBMLAJMNK aGJBMLAJMNK = new AGJBMLAJMNK();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventCampRoundOperationState)
				{
					aGJBMLAJMNK.MergeFrom(MLOPNGFLINI);
				}
				NJLELAOLJLP.ReadMessage(aGJBMLAJMNK);
				MLOPNGFLINI = aGJBMLAJMNK;
				break;
			}
			case 842u:
			{
				COAKJOFKDEN cOAKJOFKDEN = new COAKJOFKDEN();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleRoundStart)
				{
					cOAKJOFKDEN.MergeFrom(NHOKJFDHKJN);
				}
				NJLELAOLJLP.ReadMessage(cOAKJOFKDEN);
				NHOKJFDHKJN = cOAKJOFKDEN;
				break;
			}
			case 850u:
			{
				AEJDGEIBGBK aEJDGEIBGBK = new AEJDGEIBGBK();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleRoundOver)
				{
					aEJDGEIBGBK.MergeFrom(DIHMMGKAGLL);
				}
				NJLELAOLJLP.ReadMessage(aEJDGEIBGBK);
				DIHMMGKAGLL = aEJDGEIBGBK;
				break;
			}
			case 858u:
			{
				FLICKDPPKFD fLICKDPPKFD = new FLICKDPPKFD();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventPostRoleRoundOver)
				{
					fLICKDPPKFD.MergeFrom(PFFGOCOGFFF);
				}
				NJLELAOLJLP.ReadMessage(fLICKDPPKFD);
				PFFGOCOGFFF = fLICKDPPKFD;
				break;
			}
			case 866u:
			{
				AEKDAPMJKDO aEKDAPMJKDO = new AEKDAPMJKDO();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventCampRoundOver)
				{
					aEKDAPMJKDO.MergeFrom(BDLBPBAHKKA);
				}
				NJLELAOLJLP.ReadMessage(aEKDAPMJKDO);
				BDLBPBAHKKA = aEKDAPMJKDO;
				break;
			}
			case 874u:
			{
				JMMDJNPBBBM jMMDJNPBBBM = new JMMDJNPBBBM();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventBattleFinish)
				{
					jMMDJNPBBBM.MergeFrom(MGFOBAJAAIO);
				}
				NJLELAOLJLP.ReadMessage(jMMDJNPBBBM);
				MGFOBAJAAIO = jMMDJNPBBBM;
				break;
			}
			case 882u:
			{
				FMLFIPCJPJC fMLFIPCJPJC = new FMLFIPCJPJC();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleLastRoundOverAfter)
				{
					fMLFIPCJPJC.MergeFrom(AMMFKJAPDMC);
				}
				NJLELAOLJLP.ReadMessage(fMLFIPCJPJC);
				AMMFKJAPDMC = fMLFIPCJPJC;
				break;
			}
			case 930u:
			{
				PMCCNKNADGL pMCCNKNADGL = new PMCCNKNADGL();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventCameraFocus)
				{
					pMCCNKNADGL.MergeFrom(IBJGLKGKPOJ);
				}
				NJLELAOLJLP.ReadMessage(pMCCNKNADGL);
				IBJGLKGKPOJ = pMCCNKNADGL;
				break;
			}
			case 954u:
			{
				OINNMCPMLEP oINNMCPMLEP = new OINNMCPMLEP();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventChangeStep)
				{
					oINNMCPMLEP.MergeFrom(LPHFGBKIPNO);
				}
				NJLELAOLJLP.ReadMessage(oINNMCPMLEP);
				LPHFGBKIPNO = oINNMCPMLEP;
				break;
			}
			case 962u:
			{
				CCAPMPMCCMB cCAPMPMCCMB = new CCAPMPMCCMB();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventUpdateIncubatorCountdown)
				{
					cCAPMPMCCMB.MergeFrom(HENJCELKLAB);
				}
				NJLELAOLJLP.ReadMessage(cCAPMPMCCMB);
				HENJCELKLAB = cCAPMPMCCMB;
				break;
			}
			case 970u:
			{
				LGGHDBEMEAE lGGHDBEMEAE = new LGGHDBEMEAE();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventBattleGuide)
				{
					lGGHDBEMEAE.MergeFrom(CAFHFOPHDLA);
				}
				NJLELAOLJLP.ReadMessage(lGGHDBEMEAE);
				CAFHFOPHDLA = lGGHDBEMEAE;
				break;
			}
			case 978u:
			{
				HGECLFHPPMJ hGECLFHPPMJ = new HGECLFHPPMJ();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventEnemyGroupAlarm)
				{
					hGECLFHPPMJ.MergeFrom(ILKCLLBFMOA);
				}
				NJLELAOLJLP.ReadMessage(hGECLFHPPMJ);
				ILKCLLBFMOA = hGECLFHPPMJ;
				break;
			}
			case 986u:
			{
				LHANLHOMLOC lHANLHOMLOC = new LHANLHOMLOC();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventSelectRole)
				{
					lHANLHOMLOC.MergeFrom(PNLBGCABLPF);
				}
				NJLELAOLJLP.ReadMessage(lHANLHOMLOC);
				PNLBGCABLPF = lHANLHOMLOC;
				break;
			}
			case 994u:
			{
				JBFLCNAJFOH jBFLCNAJFOH = new JBFLCNAJFOH();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventGlobalVariableChanged)
				{
					jBFLCNAJFOH.MergeFrom(KEGIFKIKBIE);
				}
				NJLELAOLJLP.ReadMessage(jBFLCNAJFOH);
				KEGIFKIKBIE = jBFLCNAJFOH;
				break;
			}
			case 1002u:
			{
				LDJCHHGMJFE lDJCHHGMJFE = new LDJCHHGMJFE();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventForceAIDecide)
				{
					lDJCHHGMJFE.MergeFrom(BDHPKGCFLGP);
				}
				NJLELAOLJLP.ReadMessage(lDJCHHGMJFE);
				BDHPKGCFLGP = lDJCHHGMJFE;
				break;
			}
			case 1010u:
			{
				CPMLLGHPACL cPMLLGHPACL = new CPMLLGHPACL();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventAddIncubatorGroup)
				{
					cPMLLGHPACL.MergeFrom(DFHHADCHDIG);
				}
				NJLELAOLJLP.ReadMessage(cPMLLGHPACL);
				DFHHADCHDIG = cPMLLGHPACL;
				break;
			}
			case 1018u:
			{
				HMICAEHAGIM hMICAEHAGIM = new HMICAEHAGIM();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventWeeklypointsGuide)
				{
					hMICAEHAGIM.MergeFrom(DCBBJOFKKKJ);
				}
				NJLELAOLJLP.ReadMessage(hMICAEHAGIM);
				DCBBJOFKKKJ = hMICAEHAGIM;
				break;
			}
			case 1050u:
			{
				CCEJAODKIKO cCEJAODKIKO = new CCEJAODKIKO();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventDzUtility)
				{
					cCEJAODKIKO.MergeFrom(EHJNEGFJNKJ);
				}
				NJLELAOLJLP.ReadMessage(cCEJAODKIKO);
				EHJNEGFJNKJ = cCEJAODKIKO;
				break;
			}
			case 1106u:
			{
				NAIACMOFBNN nAIACMOFBNN = new NAIACMOFBNN();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventOnRoundEndRoleReset)
				{
					nAIACMOFBNN.MergeFrom(BNBCECPOFED);
				}
				NJLELAOLJLP.ReadMessage(nAIACMOFBNN);
				BNBCECPOFED = nAIACMOFBNN;
				break;
			}
			case 1114u:
			{
				MFOIIKLLGFJ mFOIIKLLGFJ = new MFOIIKLLGFJ();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventMachineBorn)
				{
					mFOIIKLLGFJ.MergeFrom(HBPGMPAPPGP);
				}
				NJLELAOLJLP.ReadMessage(mFOIIKLLGFJ);
				HBPGMPAPPGP = mFOIIKLLGFJ;
				break;
			}
			case 1122u:
			{
				HABGINIGALC hABGINIGALC = new HABGINIGALC();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventSpawnDarkZoneEnemy)
				{
					hABGINIGALC.MergeFrom(IPHCANENFNL);
				}
				NJLELAOLJLP.ReadMessage(hABGINIGALC);
				IPHCANENFNL = hABGINIGALC;
				break;
			}
			case 1130u:
			{
				KFMOPJKFOCG kFMOPJKFOCG = new KFMOPJKFOCG();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventAreaBorn)
				{
					kFMOPJKFOCG.MergeFrom(LBNOCIELFGN);
				}
				NJLELAOLJLP.ReadMessage(kFMOPJKFOCG);
				LBNOCIELFGN = kFMOPJKFOCG;
				break;
			}
			case 1138u:
			{
				DJOOCDPPOLA dJOOCDPPOLA = new DJOOCDPPOLA();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventAreaRemove)
				{
					dJOOCDPPOLA.MergeFrom(ODFFAAKPHIO);
				}
				NJLELAOLJLP.ReadMessage(dJOOCDPPOLA);
				ODFFAAKPHIO = dJOOCDPPOLA;
				break;
			}
			case 1218u:
			{
				LIMAHNEMOAC lIMAHNEMOAC = new LIMAHNEMOAC();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventDarkZoneSpawnEnemy)
				{
					lIMAHNEMOAC.MergeFrom(NKJLKDKBLKG);
				}
				NJLELAOLJLP.ReadMessage(lIMAHNEMOAC);
				NKJLKDKBLKG = lIMAHNEMOAC;
				break;
			}
			case 1250u:
			{
				OAOLOOMPNEL oAOLOOMPNEL = new OAOLOOMPNEL();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventBuffCreatedByGM)
				{
					oAOLOOMPNEL.MergeFrom(IAICJDCDBLA);
				}
				NJLELAOLJLP.ReadMessage(oAOLOOMPNEL);
				IAICJDCDBLA = oAOLOOMPNEL;
				break;
			}
			case 1314u:
			{
				CLNKHACHDGA cLNKHACHDGA = new CLNKHACHDGA();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventUpdateSpecialTarget)
				{
					cLNKHACHDGA.MergeFrom(GOFDFMMIPDF);
				}
				NJLELAOLJLP.ReadMessage(cLNKHACHDGA);
				GOFDFMMIPDF = cLNKHACHDGA;
				break;
			}
			case 1330u:
			{
				EHDIOHFHCDC eHDIOHFHCDC = new EHDIOHFHCDC();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventSynsStatisticInfo)
				{
					eHDIOHFHCDC.MergeFrom(HJHHPBBJKMK);
				}
				NJLELAOLJLP.ReadMessage(eHDIOHFHCDC);
				HJHHPBBJKMK = eHDIOHFHCDC;
				break;
			}
			case 1338u:
			{
				MCNDEADEEBI mCNDEADEEBI = new MCNDEADEEBI();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventAddSpecialTarget)
				{
					mCNDEADEEBI.MergeFrom(POCKFDKECLH);
				}
				NJLELAOLJLP.ReadMessage(mCNDEADEEBI);
				POCKFDKECLH = mCNDEADEEBI;
				break;
			}
			case 1346u:
			{
				FEBJGMIODBC fEBJGMIODBC = new FEBJGMIODBC();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventRewindRole)
				{
					fEBJGMIODBC.MergeFrom(KFDDAEHNJNO);
				}
				NJLELAOLJLP.ReadMessage(fEBJGMIODBC);
				KFDDAEHNJNO = fEBJGMIODBC;
				break;
			}
			case 1354u:
			{
				BGKIJHOALLP bGKIJHOALLP = new BGKIJHOALLP();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventChangeTimeScale)
				{
					bGKIJHOALLP.MergeFrom(PIOBNDOIDCH);
				}
				NJLELAOLJLP.ReadMessage(bGKIJHOALLP);
				PIOBNDOIDCH = bGKIJHOALLP;
				break;
			}
			case 1618u:
			{
				OEHOEIKKKMH oEHOEIKKKMH = new OEHOEIKKKMH();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleUseSkill)
				{
					oEHOEIKKKMH.MergeFrom(CMGGLHPABHK);
				}
				NJLELAOLJLP.ReadMessage(oEHOEIKKKMH);
				CMGGLHPABHK = oEHOEIKKKMH;
				break;
			}
			case 1626u:
			{
				FBDFLAODECK fBDFLAODECK = new FBDFLAODECK();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleMove)
				{
					fBDFLAODECK.MergeFrom(NINGLPHEOLL);
				}
				NJLELAOLJLP.ReadMessage(fBDFLAODECK);
				NINGLPHEOLL = fBDFLAODECK;
				break;
			}
			case 1634u:
			{
				AANNHBOCAHC aANNHBOCAHC = new AANNHBOCAHC();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleWithdraw)
				{
					aANNHBOCAHC.MergeFrom(DKJAGHCJPNM);
				}
				NJLELAOLJLP.ReadMessage(aANNHBOCAHC);
				DKJAGHCJPNM = aANNHBOCAHC;
				break;
			}
			case 1642u:
			{
				JDGDKDHNECI jDGDKDHNECI = new JDGDKDHNECI();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleEnterBulletTime)
				{
					jDGDKDHNECI.MergeFrom(KFPFOKJMIFA);
				}
				NJLELAOLJLP.ReadMessage(jDGDKDHNECI);
				KFPFOKJMIFA = jDGDKDHNECI;
				break;
			}
			case 1650u:
			{
				KAGEHHBNEFC kAGEHHBNEFC = new KAGEHHBNEFC();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleInteraction)
				{
					kAGEHHBNEFC.MergeFrom(HMBFPDDHCHG);
				}
				NJLELAOLJLP.ReadMessage(kAGEHHBNEFC);
				HMBFPDDHCHG = kAGEHHBNEFC;
				break;
			}
			case 1658u:
			{
				CMJCNIBGKCK cMJCNIBGKCK = new CMJCNIBGKCK();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleExitBulletTime)
				{
					cMJCNIBGKCK.MergeFrom(BBBDBJPMBAN);
				}
				NJLELAOLJLP.ReadMessage(cMJCNIBGKCK);
				BBBDBJPMBAN = cMJCNIBGKCK;
				break;
			}
			case 1674u:
			{
				HFGOMFGDHAP hFGOMFGDHAP = new HFGOMFGDHAP();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventAbilityReleaseFailed)
				{
					hFGOMFGDHAP.MergeFrom(OMAHFMIPBOM);
				}
				NJLELAOLJLP.ReadMessage(hFGOMFGDHAP);
				OMAHFMIPBOM = hFGOMFGDHAP;
				break;
			}
			case 1682u:
			{
				CKCCCIHPNEN cKCCCIHPNEN = new CKCCCIHPNEN();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventExtraMoveChance)
				{
					cKCCCIHPNEN.MergeFrom(KEFNJMOMDND);
				}
				NJLELAOLJLP.ReadMessage(cKCCCIHPNEN);
				KEFNJMOMDND = cKCCCIHPNEN;
				break;
			}
			case 1690u:
			{
				FIFECLOFLIH fIFECLOFLIH = new FIFECLOFLIH();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleDelaySkillStateChange)
				{
					fIFECLOFLIH.MergeFrom(PGFMKONEBPK);
				}
				NJLELAOLJLP.ReadMessage(fIFECLOFLIH);
				PGFMKONEBPK = fIFECLOFLIH;
				break;
			}
			case 1706u:
			{
				DLGGAJEOFNG dLGGAJEOFNG = new DLGGAJEOFNG();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleStandBy)
				{
					dLGGAJEOFNG.MergeFrom(OLDAFLDFDDF);
				}
				NJLELAOLJLP.ReadMessage(dLGGAJEOFNG);
				OLDAFLDFDDF = dLGGAJEOFNG;
				break;
			}
			case 1714u:
			{
				FNKFKKMJAEO fNKFKKMJAEO = new FNKFKKMJAEO();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleGridTranslate)
				{
					fNKFKKMJAEO.MergeFrom(OCNGLOPECNP);
				}
				NJLELAOLJLP.ReadMessage(fNKFKKMJAEO);
				OCNGLOPECNP = fNKFKKMJAEO;
				break;
			}
			case 1722u:
			{
				BJDBODBMGAI bJDBODBMGAI = new BJDBODBMGAI();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventSalvoFire)
				{
					bJDBODBMGAI.MergeFrom(EMAMKCKNDMN);
				}
				NJLELAOLJLP.ReadMessage(bJDBODBMGAI);
				EMAMKCKNDMN = bJDBODBMGAI;
				break;
			}
			case 2402u:
			{
				JPMCKLGCGJI jPMCKLGCGJI = new JPMCKLGCGJI();
				if (NFMKFPDAPIK == BDFOENPGMKI.TriggerEvent)
				{
					jPMCKLGCGJI.MergeFrom(CCCILKMGBBF);
				}
				NJLELAOLJLP.ReadMessage(jPMCKLGCGJI);
				CCCILKMGBBF = jPMCKLGCGJI;
				break;
			}
			case 8834u:
			{
				IHEMHMFMPJF iHEMHMFMPJF = new IHEMHMFMPJF();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleConveyerBelt)
				{
					iHEMHMFMPJF.MergeFrom(NDIGAGMJFAF);
				}
				NJLELAOLJLP.ReadMessage(iHEMHMFMPJF);
				NDIGAGMJFAF = iHEMHMFMPJF;
				break;
			}
			case 8842u:
			{
				DPGCEDOKFOK dPGCEDOKFOK = new DPGCEDOKFOK();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventRolePushRod)
				{
					dPGCEDOKFOK.MergeFrom(HCMEFGKOPIO);
				}
				NJLELAOLJLP.ReadMessage(dPGCEDOKFOK);
				HCMEFGKOPIO = dPGCEDOKFOK;
				break;
			}
			case 8850u:
			{
				EANDHFGGIIC eANDHFGGIIC = new EANDHFGGIIC();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleVerticalLift)
				{
					eANDHFGGIIC.MergeFrom(MBNPGKLFAKH);
				}
				NJLELAOLJLP.ReadMessage(eANDHFGGIIC);
				MBNPGKLFAKH = eANDHFGGIIC;
				break;
			}
			case 8858u:
			{
				GBLLJNDDJNO gBLLJNDDJNO = new GBLLJNDDJNO();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventFragileCoverBreak)
				{
					gBLLJNDDJNO.MergeFrom(FPHHBDPJDKF);
				}
				NJLELAOLJLP.ReadMessage(gBLLJNDDJNO);
				FPHHBDPJDKF = gBLLJNDDJNO;
				break;
			}
			case 8866u:
			{
				MOJKKAALOBP mOJKKAALOBP = new MOJKKAALOBP();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventBattleAchievement)
				{
					mOJKKAALOBP.MergeFrom(JAGHCIFKCKB);
				}
				NJLELAOLJLP.ReadMessage(mOJKKAALOBP);
				JAGHCIFKCKB = mOJKKAALOBP;
				break;
			}
			case 8874u:
			{
				EKMOHHFOEBI eKMOHHFOEBI = new EKMOHHFOEBI();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventRolePortal)
				{
					eKMOHHFOEBI.MergeFrom(MNLGNEAIEJL);
				}
				NJLELAOLJLP.ReadMessage(eKMOHHFOEBI);
				MNLGNEAIEJL = eKMOHHFOEBI;
				break;
			}
			case 8882u:
			{
				BJDNIJAAIKG bJDNIJAAIKG = new BJDNIJAAIKG();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventRoleVariableConveyerBelt)
				{
					bJDNIJAAIKG.MergeFrom(KGKEBGEALAG);
				}
				NJLELAOLJLP.ReadMessage(bJDNIJAAIKG);
				KGKEBGEALAG = bJDNIJAAIKG;
				break;
			}
			case 8890u:
			{
				FMBLEKLMPNA fMBLEKLMPNA = new FMBLEKLMPNA();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventVariableBeltChange)
				{
					fMBLEKLMPNA.MergeFrom(PCJDDDOFKBG);
				}
				NJLELAOLJLP.ReadMessage(fMBLEKLMPNA);
				PCJDDDOFKBG = fMBLEKLMPNA;
				break;
			}
			case 8898u:
			{
				KCPAAGGMFCC kCPAAGGMFCC = new KCPAAGGMFCC();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventMachineInvalid)
				{
					kCPAAGGMFCC.MergeFrom(OLJBLLMLPGO);
				}
				NJLELAOLJLP.ReadMessage(kCPAAGGMFCC);
				OLJBLLMLPGO = kCPAAGGMFCC;
				break;
			}
			case 8906u:
			{
				JHPMHGAEICK jHPMHGAEICK = new JHPMHGAEICK();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventBindFragileCover)
				{
					jHPMHGAEICK.MergeFrom(CEJNPJIOANO);
				}
				NJLELAOLJLP.ReadMessage(jHPMHGAEICK);
				CEJNPJIOANO = jHPMHGAEICK;
				break;
			}
			case 8914u:
			{
				DMEPODCFMMF dMEPODCFMMF = new DMEPODCFMMF();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventUpLandBreakRoleDown)
				{
					dMEPODCFMMF.MergeFrom(NLNFANFJEDF);
				}
				NJLELAOLJLP.ReadMessage(dMEPODCFMMF);
				NLNFANFJEDF = dMEPODCFMMF;
				break;
			}
			case 9602u:
			{
				KJKCGFJBJJM kJKCGFJBJJM = new KJKCGFJBJJM();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventDelayDestroyCoverGroupAfter)
				{
					kJKCGFJBJJM.MergeFrom(APCBDLFOAGG);
				}
				NJLELAOLJLP.ReadMessage(kJKCGFJBJJM);
				APCBDLFOAGG = kJKCGFJBJJM;
				break;
			}
			case 9610u:
			{
				GLMCJCODMGN gLMCJCODMGN = new GLMCJCODMGN();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventDelayDestroyCoverGroupBefore)
				{
					gLMCJCODMGN.MergeFrom(JCDGOLCJEJH);
				}
				NJLELAOLJLP.ReadMessage(gLMCJCODMGN);
				JCDGOLCJEJH = gLMCJCODMGN;
				break;
			}
			case 10402u:
			{
				FDFNCKAOFJI fDFNCKAOFJI = new FDFNCKAOFJI();
				if (NFMKFPDAPIK == BDFOENPGMKI.EventLoadStageMap)
				{
					fDFNCKAOFJI.MergeFrom(PMBANDJFGMD);
				}
				NJLELAOLJLP.ReadMessage(fDFNCKAOFJI);
				PMBANDJFGMD = fDFNCKAOFJI;
				break;
			}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as COGIONIMADL);
	}
}
