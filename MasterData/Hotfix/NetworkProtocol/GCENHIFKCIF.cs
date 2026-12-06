using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GCENHIFKCIF : IMessage<GCENHIFKCIF>, IMessage, IEquatable<GCENHIFKCIF>, IDeepCloneable<GCENHIFKCIF>, IBufferMessage
{
	public enum LOMKAGNKDEP
	{
		None = 0,
		SwitchGridHeight = 300,
		WeatherChange = 301,
		EnergyAdjustment = 302,
		GridStateChange = 303,
		AddMagicField = 1,
		ModifyMagicField = 2,
		RemoveMagicField = 3,
		AddGridCover = 20,
		RemoveGridCover = 21,
		SwitchCoverState = 22,
		ShowCoverChangeWarning = 23,
		UpdateCoverChangeWarning = 24,
		CoverDelayDestruction = 25,
		CoverDestroyTimes = 26,
		CoverProtectInfo = 27,
		ModifyInteractionState = 30,
		ModifyInteractionBindTriggerActive = 31,
		ModifyInteractionBindTriggerTurnLock = 32,
		ModifyInteractionVisible = 33,
		AddInteractionObject = 35,
		RemoveInteractionObject = 36,
		InteractionOperate = 37,
		StrongHoldInit = 50,
		StrongHoldVisibleChanged = 51,
		StrongHoldStageSideChanged = 52,
		EnemyBorn = 100,
		PlayerRoleBorn = 101,
		AddMirageObject = 102,
		AddSummonedRole = 103,
		Support = 104,
		BeSuppress = 200,
		BeSuppressOver = 201,
		AddBuff = 202,
		ModifyBuff = 203,
		RemoveBuff = 204,
		ModifyProperty = 205,
		ModifySkillCD = 206,
		EntityChange = 207,
		Rotate = 208,
		ModifyWeakWeaponTag = 209,
		Dead = 210,
		ExtraAction = 211,
		ModifySkillForbidden = 212,
		ModifyState = 213,
		RoleGridChanged = 215,
		RoleStageSideChanged = 218,
		TriggerBuff = 219,
		AddSkillElementModifier = 220,
		RemoveSkillElementModifier = 221,
		ModifyOperateState = 222,
		AddSkillRangeModifier = 223,
		RemoveSkillRangeModifier = 224,
		AddSkillPotentialModifier = 225,
		RemoveSkillPotentialModifier = 226,
		SummonedRoleModifier = 227,
		AppearRoleInfo = 228,
		ModifyShieldValueInfo = 229,
		ModifyDynamicAttr = 230,
		RemoveDynamicAttr = 231,
		SupportSkillEnergyPb = 232,
		ElementWeakUpgrade = 233,
		BulletWeakUpgrade = 234,
		AbilitySlotCharge = 235,
		ReplaceMainAbilityPb = 236,
		AbilityAccumulateDamage = 237,
		MagicFieldElementApply = 238,
		MagicFieldElementRemove = 239,
		SupportSkillRangePb = 240,
		ModifyhObjectTypeSignPb = 241,
		AddSkillWeaponElementModifier = 242,
		RemoveSkillWeaponElementModifier = 243,
		ModifiedFreezeWeaks = 244,
		ModifiedSoulSkillLock = 245
	}

	private static readonly MessageParser<GCENHIFKCIF> MMNJJHHIGGP = new MessageParser<GCENHIFKCIF>(() => new GCENHIFKCIF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GEAPEFALPIN = 300;

	public const int NNIGJIFNOJJ = 301;

	public const int JIHGEKLMELJ = 302;

	public const int KOOACFCPLDM = 303;

	public const int DBDHDLAIKAO = 1;

	public const int KFBJOPHDMJJ = 2;

	public const int FFDFAMGLNNG = 3;

	public const int IMFIHILBCKK = 20;

	public const int FDBCDCMDNLP = 21;

	public const int NFNFFEJLDEG = 22;

	public const int HNDJNFPKDHJ = 23;

	public const int LGPLHDPFIOH = 24;

	public const int HNKBHODLNNA = 25;

	public const int GCJHKGGJNIA = 26;

	public const int EGHCPGKDKPJ = 27;

	public const int LIPFAFJOJIJ = 30;

	public const int MFNGHLLIDDM = 31;

	public const int HBHBCBNKMNH = 32;

	public const int MPPBPLLMNJO = 33;

	public const int MNDCGDFAFPK = 35;

	public const int DMLNEGHIHII = 36;

	public const int GKKLAMPPNAB = 37;

	public const int NLMIDFCIANM = 50;

	public const int KAGAEBBFIKN = 51;

	public const int OLDJAFAGKNF = 52;

	public const int GBGFJAPEKJP = 100;

	public const int HGKOEOLHIIG = 101;

	public const int NLGOIOBOIOI = 102;

	public const int KGLEGFBLPHC = 103;

	public const int IHPAJKJELAL = 104;

	public const int JDDMGAOLCBK = 200;

	public const int ELMPINAKCLO = 201;

	public const int HNJLNPPADLH = 202;

	public const int ILHABLLJECH = 203;

	public const int KFKDFFEFFFO = 204;

	public const int KAALPGEJDIO = 205;

	public const int BGKGNOOPFGA = 206;

	public const int HBEEIEHCJNI = 207;

	public const int EJEPNACGJKK = 208;

	public const int FEAJAKHHMLC = 209;

	public const int HNOBNMPLFDL = 210;

	public const int ADIFAIAEOKI = 211;

	public const int DMEFNMEMNCO = 212;

	public const int BPPAOIDOFHG = 213;

	public const int BIGJCLBAAFH = 215;

	public const int LJMKFJBIEMH = 218;

	public const int BODGNEFGALE = 219;

	public const int KMJGKCGMKGA = 220;

	public const int LJDGEBHNMJJ = 221;

	public const int FIKGGEPFFDE = 222;

	public const int PJOLAHDDHAF = 223;

	public const int EIIPOFOAKEH = 224;

	public const int PCENJMGGKGP = 225;

	public const int CNFNIHEIHDM = 226;

	public const int JJMOFHKJLIB = 227;

	public const int FGHKHAMFDPD = 228;

	public const int GMAGEFPOFMD = 229;

	public const int INCLFPKBDCA = 230;

	public const int GIJCJNCCEAF = 231;

	public const int MKFEAIICEAB = 232;

	public const int FAEMFIPGAKO = 233;

	public const int JPKHKLLGMHG = 234;

	public const int DIACNPFGDLK = 235;

	public const int CGDIAHFEEBK = 236;

	public const int MMONAKIBNCM = 237;

	public const int CKGCLMGIEJL = 238;

	public const int AFLANAHBJFB = 239;

	public const int GKMCCLGNIAO = 240;

	public const int IHLEMKJKCIK = 241;

	public const int FPOCHFMKMBM = 242;

	public const int DLPLEMEOMPC = 243;

	public const int EIEDOKAJINI = 244;

	public const int LHJLIJMMAHE = 245;

	private object IFGEKNPHOLG;

	private LOMKAGNKDEP NFMKFPDAPIK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GCENHIFKCIF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MPBGKOFLLMF.AJBGJDMNCDO.MessageTypes.get_Item(0);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KLINKKOFCEH MPMJEPPIOPJ
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.SwitchGridHeight)
			{
				return null;
			}
			return (KLINKKOFCEH)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.SwitchGridHeight : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EGIBJLCPDHE AEFKIJPCDEE
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.WeatherChange)
			{
				return null;
			}
			return (EGIBJLCPDHE)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.WeatherChange : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BECHNHICKHM IDMMNIAFBLD
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.EnergyAdjustment)
			{
				return null;
			}
			return (BECHNHICKHM)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.EnergyAdjustment : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LBCHAFABGFL GKKJGBMHKNO
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.GridStateChange)
			{
				return null;
			}
			return (LBCHAFABGFL)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.GridStateChange : LOMKAGNKDEP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CBKMGCONGGK CAFAFMICHCI
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.AddMagicField)
			{
				return null;
			}
			return (CBKMGCONGGK)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.AddMagicField : LOMKAGNKDEP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public APNGBKIIAJG LNBGFGNGJFI
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.ModifyMagicField)
			{
				return null;
			}
			return (APNGBKIIAJG)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.ModifyMagicField : LOMKAGNKDEP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ODEACHDFDPI CHNJIPKCIKE
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.RemoveMagicField)
			{
				return null;
			}
			return (ODEACHDFDPI)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.RemoveMagicField : LOMKAGNKDEP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LDIPIIIMMBJ NIMDNCEAHEO
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.AddGridCover)
			{
				return null;
			}
			return (LDIPIIIMMBJ)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.AddGridCover : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OEHPBEFKFCG PJAINHGMKCI
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.RemoveGridCover)
			{
				return null;
			}
			return (OEHPBEFKFCG)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.RemoveGridCover : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BNJHIMEKCFO EAAHNCGCNHL
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.SwitchCoverState)
			{
				return null;
			}
			return (BNJHIMEKCFO)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.SwitchCoverState : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HJHEGOOEAEJ GBELHABKKPP
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.ShowCoverChangeWarning)
			{
				return null;
			}
			return (HJHEGOOEAEJ)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.ShowCoverChangeWarning : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DNMKFOOHKAD HGFCILDKCEF
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.UpdateCoverChangeWarning)
			{
				return null;
			}
			return (DNMKFOOHKAD)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.UpdateCoverChangeWarning : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JKFMNALPOED KCAOHHJKLKJ
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.CoverDelayDestruction)
			{
				return null;
			}
			return (JKFMNALPOED)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.CoverDelayDestruction : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public INJECGNEEJI DEFKHGNHKEL
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.CoverDestroyTimes)
			{
				return null;
			}
			return (INJECGNEEJI)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.CoverDestroyTimes : LOMKAGNKDEP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HALDPJKKNMA DJNNIFIFPEO
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.CoverProtectInfo)
			{
				return null;
			}
			return (HALDPJKKNMA)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.CoverProtectInfo : LOMKAGNKDEP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LOIKNKEJOGN BJJKAPJIHKH
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.ModifyInteractionState)
			{
				return null;
			}
			return (LOIKNKEJOGN)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.ModifyInteractionState : LOMKAGNKDEP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KEJMHBGGMHO LAMMCBHEJAI
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.ModifyInteractionBindTriggerActive)
			{
				return null;
			}
			return (KEJMHBGGMHO)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.ModifyInteractionBindTriggerActive : LOMKAGNKDEP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OLAPKJALEOO FNKCNMMONCI
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.ModifyInteractionBindTriggerTurnLock)
			{
				return null;
			}
			return (OLAPKJALEOO)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.ModifyInteractionBindTriggerTurnLock : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LIAFHAKOLCL BFKMHHDMBAA
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.ModifyInteractionVisible)
			{
				return null;
			}
			return (LIAFHAKOLCL)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.ModifyInteractionVisible : LOMKAGNKDEP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ONGHHHAJHKC GEBAMCGNJLG
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.AddInteractionObject)
			{
				return null;
			}
			return (ONGHHHAJHKC)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.AddInteractionObject : LOMKAGNKDEP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EFCJHBOIIBF EDLIOCMFPAN
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.RemoveInteractionObject)
			{
				return null;
			}
			return (EFCJHBOIIBF)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.RemoveInteractionObject : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JFAFOLJMLHL PLDPIFHEHCL
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.InteractionOperate)
			{
				return null;
			}
			return (JFAFOLJMLHL)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.InteractionOperate : LOMKAGNKDEP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CKJBEONBGBB HDHDEPKKGBF
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.StrongHoldInit)
			{
				return null;
			}
			return (CKJBEONBGBB)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.StrongHoldInit : LOMKAGNKDEP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BIIJCMJDBKD CMIHGICMPHG
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.StrongHoldVisibleChanged)
			{
				return null;
			}
			return (BIIJCMJDBKD)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.StrongHoldVisibleChanged : LOMKAGNKDEP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OKGNMHPKAGJ CINHCGFEGEJ
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.StrongHoldStageSideChanged)
			{
				return null;
			}
			return (OKGNMHPKAGJ)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.StrongHoldStageSideChanged : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CMDBCCHBLFP GNGPGLNOPKE
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.EnemyBorn)
			{
				return null;
			}
			return (CMDBCCHBLFP)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.EnemyBorn : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OFHBGHGAILP MICOFEJBJJJ
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.PlayerRoleBorn)
			{
				return null;
			}
			return (OFHBGHGAILP)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.PlayerRoleBorn : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CLIPCMHDIHF DAJFPLCKBGP
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.AddMirageObject)
			{
				return null;
			}
			return (CLIPCMHDIHF)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.AddMirageObject : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OOIEGLOIPCN EPILMNNGJLF
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.AddSummonedRole)
			{
				return null;
			}
			return (OOIEGLOIPCN)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.AddSummonedRole : LOMKAGNKDEP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MDBINPBBLCA NPEBCGMOLHB
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.Support)
			{
				return null;
			}
			return (MDBINPBBLCA)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.Support : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KODIKFKHDEP EKEGLAHPHGB
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.BeSuppress)
			{
				return null;
			}
			return (KODIKFKHDEP)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.BeSuppress : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AFBBKCOGCPB PKCKOPFDILN
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.BeSuppressOver)
			{
				return null;
			}
			return (AFBBKCOGCPB)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.BeSuppressOver : LOMKAGNKDEP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DNIKLFOGMDC MGENFCLAJHM
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.AddBuff)
			{
				return null;
			}
			return (DNIKLFOGMDC)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.AddBuff : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JOMCKGIONKA FJPFDLKGNOA
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.ModifyBuff)
			{
				return null;
			}
			return (JOMCKGIONKA)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.ModifyBuff : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KHFIEJLOHFK LLKMDLBHLIO
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.RemoveBuff)
			{
				return null;
			}
			return (KHFIEJLOHFK)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.RemoveBuff : LOMKAGNKDEP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OFIPFCGNFJP MGAFHOLJMJN
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.ModifyProperty)
			{
				return null;
			}
			return (OFIPFCGNFJP)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.ModifyProperty : LOMKAGNKDEP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICGAJAGEELD BEHEOOGBBDC
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.ModifySkillCD)
			{
				return null;
			}
			return (ICGAJAGEELD)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.ModifySkillCD : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JIMFKOKNFGF IJAIICOKLIH
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.EntityChange)
			{
				return null;
			}
			return (JIMFKOKNFGF)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.EntityChange : LOMKAGNKDEP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EDMGCGEFLIO DCLAJKEOCMC
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.Rotate)
			{
				return null;
			}
			return (EDMGCGEFLIO)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.Rotate : LOMKAGNKDEP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BGPPILGPGJC GFPKKLILNPG
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.ModifyWeakWeaponTag)
			{
				return null;
			}
			return (BGPPILGPGJC)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.ModifyWeakWeaponTag : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KGKFLFNOEFB DHBMJMFFEKP
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.Dead)
			{
				return null;
			}
			return (KGKFLFNOEFB)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.Dead : LOMKAGNKDEP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JGPMLBPFJOL KOECJDJELEH
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.ExtraAction)
			{
				return null;
			}
			return (JGPMLBPFJOL)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.ExtraAction : LOMKAGNKDEP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JLGNJNKEGAL FDAAEHDEEDP
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.ModifySkillForbidden)
			{
				return null;
			}
			return (JLGNJNKEGAL)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.ModifySkillForbidden : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AGIOICOPJGG DBCBHGDCMNN
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.ModifyState)
			{
				return null;
			}
			return (AGIOICOPJGG)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.ModifyState : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CFBKDMOKOMI KNMJJKFLIBO
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.RoleGridChanged)
			{
				return null;
			}
			return (CFBKDMOKOMI)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.RoleGridChanged : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FGOINGLELAN LMMBDNFJJBN
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.RoleStageSideChanged)
			{
				return null;
			}
			return (FGOINGLELAN)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.RoleStageSideChanged : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OMFGNLLNCCI IPJGEMPJICC
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.TriggerBuff)
			{
				return null;
			}
			return (OMFGNLLNCCI)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.TriggerBuff : LOMKAGNKDEP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EJDKDAIFKEA FAEEIAKKKHH
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.AddSkillElementModifier)
			{
				return null;
			}
			return (EJDKDAIFKEA)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.AddSkillElementModifier : LOMKAGNKDEP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PFHBDMLINDC EAEDGGCKMJA
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.RemoveSkillElementModifier)
			{
				return null;
			}
			return (PFHBDMLINDC)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.RemoveSkillElementModifier : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MGLNPNBCGNL BKBJJNAKAGO
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.ModifyOperateState)
			{
				return null;
			}
			return (MGLNPNBCGNL)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.ModifyOperateState : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LBFKEAAOMGF HEMNKFBGNJH
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.AddSkillRangeModifier)
			{
				return null;
			}
			return (LBFKEAAOMGF)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.AddSkillRangeModifier : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GBJIKENDMBH EDEMBMFIBPG
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.RemoveSkillRangeModifier)
			{
				return null;
			}
			return (GBJIKENDMBH)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.RemoveSkillRangeModifier : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PEPOONBNBIE JDHCCBBELIP
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.AddSkillPotentialModifier)
			{
				return null;
			}
			return (PEPOONBNBIE)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.AddSkillPotentialModifier : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OLPEODKALDO FBJEEIIIOHC
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.RemoveSkillPotentialModifier)
			{
				return null;
			}
			return (OLPEODKALDO)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.RemoveSkillPotentialModifier : LOMKAGNKDEP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public APHPFMINGDO MIHHJMAFNHC
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.SummonedRoleModifier)
			{
				return null;
			}
			return (APHPFMINGDO)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.SummonedRoleModifier : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OFAJGOHEHJM MDONANHKAFI
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.AppearRoleInfo)
			{
				return null;
			}
			return (OFAJGOHEHJM)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.AppearRoleInfo : LOMKAGNKDEP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GMLHOAHBIPB JJOANOIFMOM
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.ModifyShieldValueInfo)
			{
				return null;
			}
			return (GMLHOAHBIPB)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.ModifyShieldValueInfo : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JDEDNLBONPD DEFEOHOMJOD
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.ModifyDynamicAttr)
			{
				return null;
			}
			return (JDEDNLBONPD)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.ModifyDynamicAttr : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ILJOMCFBOMM GFKFEPCFJFP
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.RemoveDynamicAttr)
			{
				return null;
			}
			return (ILJOMCFBOMM)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.RemoveDynamicAttr : LOMKAGNKDEP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HFNAKILKOCA GFLKMOJLKKM
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.SupportSkillEnergyPb)
			{
				return null;
			}
			return (HFNAKILKOCA)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.SupportSkillEnergyPb : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FNHCCGEKLNN PHMMPOAPDGL
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.ElementWeakUpgrade)
			{
				return null;
			}
			return (FNHCCGEKLNN)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.ElementWeakUpgrade : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NMIEKLKLPKE FGGKIGOEOPP
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.BulletWeakUpgrade)
			{
				return null;
			}
			return (NMIEKLKLPKE)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.BulletWeakUpgrade : LOMKAGNKDEP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DHANCALJHHC BMIAHEKADNK
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.AbilitySlotCharge)
			{
				return null;
			}
			return (DHANCALJHHC)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.AbilitySlotCharge : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LGMPAAPOJBK MCCLNBECJKI
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.ReplaceMainAbilityPb)
			{
				return null;
			}
			return (LGMPAAPOJBK)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.ReplaceMainAbilityPb : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PHKIJKNICFI FBBMANNIPBL
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.AbilityAccumulateDamage)
			{
				return null;
			}
			return (PHKIJKNICFI)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.AbilityAccumulateDamage : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PPNENCOFKBA FDOKEFINAMA
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.MagicFieldElementApply)
			{
				return null;
			}
			return (PPNENCOFKBA)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.MagicFieldElementApply : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OBBPHDKBDAF LKJDJPCIKOO
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.MagicFieldElementRemove)
			{
				return null;
			}
			return (OBBPHDKBDAF)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.MagicFieldElementRemove : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MGOOHHPDAMO BLLOGKPIBHB
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.SupportSkillRangePb)
			{
				return null;
			}
			return (MGOOHHPDAMO)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.SupportSkillRangePb : LOMKAGNKDEP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IBBGCBDEFBE DNAONALBNEC
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.ModifyhObjectTypeSignPb)
			{
				return null;
			}
			return (IBBGCBDEFBE)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.ModifyhObjectTypeSignPb : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PGLAAEEKFKO ILBIDKLNMHA
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.AddSkillWeaponElementModifier)
			{
				return null;
			}
			return (PGLAAEEKFKO)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.AddSkillWeaponElementModifier : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KLDHCAGLKFO HOCMGEHCNAI
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.RemoveSkillWeaponElementModifier)
			{
				return null;
			}
			return (KLDHCAGLKFO)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.RemoveSkillWeaponElementModifier : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JDFGFKLIOMN FPMAAEDPPGO
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.ModifiedFreezeWeaks)
			{
				return null;
			}
			return (JDFGFKLIOMN)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.ModifiedFreezeWeaks : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JFPECCOKGNM OFBOLKHOJAA
	{
		get
		{
			if (NFMKFPDAPIK != LOMKAGNKDEP.ModifiedSoulSkillLock)
			{
				return null;
			}
			return (JFPECCOKGNM)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LOMKAGNKDEP.ModifiedSoulSkillLock : LOMKAGNKDEP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LOMKAGNKDEP BMNIEEOHEIA => NFMKFPDAPIK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GCENHIFKCIF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		switch (FAGMGGJEEDO.BMNIEEOHEIA)
		{
		case LOMKAGNKDEP.SwitchGridHeight:
			if (MPMJEPPIOPJ == null)
			{
				MPMJEPPIOPJ = new KLINKKOFCEH();
			}
			MPMJEPPIOPJ.MergeFrom(FAGMGGJEEDO.MPMJEPPIOPJ);
			break;
		case LOMKAGNKDEP.WeatherChange:
			if (AEFKIJPCDEE == null)
			{
				AEFKIJPCDEE = new EGIBJLCPDHE();
			}
			AEFKIJPCDEE.MergeFrom(FAGMGGJEEDO.AEFKIJPCDEE);
			break;
		case LOMKAGNKDEP.EnergyAdjustment:
			if (IDMMNIAFBLD == null)
			{
				IDMMNIAFBLD = new BECHNHICKHM();
			}
			IDMMNIAFBLD.MergeFrom(FAGMGGJEEDO.IDMMNIAFBLD);
			break;
		case LOMKAGNKDEP.GridStateChange:
			if (GKKJGBMHKNO == null)
			{
				GKKJGBMHKNO = new LBCHAFABGFL();
			}
			GKKJGBMHKNO.MergeFrom(FAGMGGJEEDO.GKKJGBMHKNO);
			break;
		case LOMKAGNKDEP.AddMagicField:
			if (CAFAFMICHCI == null)
			{
				CAFAFMICHCI = new CBKMGCONGGK();
			}
			CAFAFMICHCI.MergeFrom(FAGMGGJEEDO.CAFAFMICHCI);
			break;
		case LOMKAGNKDEP.ModifyMagicField:
			if (LNBGFGNGJFI == null)
			{
				LNBGFGNGJFI = new APNGBKIIAJG();
			}
			LNBGFGNGJFI.MergeFrom(FAGMGGJEEDO.LNBGFGNGJFI);
			break;
		case LOMKAGNKDEP.RemoveMagicField:
			if (CHNJIPKCIKE == null)
			{
				CHNJIPKCIKE = new ODEACHDFDPI();
			}
			CHNJIPKCIKE.MergeFrom(FAGMGGJEEDO.CHNJIPKCIKE);
			break;
		case LOMKAGNKDEP.AddGridCover:
			if (NIMDNCEAHEO == null)
			{
				NIMDNCEAHEO = new LDIPIIIMMBJ();
			}
			NIMDNCEAHEO.MergeFrom(FAGMGGJEEDO.NIMDNCEAHEO);
			break;
		case LOMKAGNKDEP.RemoveGridCover:
			if (PJAINHGMKCI == null)
			{
				PJAINHGMKCI = new OEHPBEFKFCG();
			}
			PJAINHGMKCI.MergeFrom(FAGMGGJEEDO.PJAINHGMKCI);
			break;
		case LOMKAGNKDEP.SwitchCoverState:
			if (EAAHNCGCNHL == null)
			{
				EAAHNCGCNHL = new BNJHIMEKCFO();
			}
			EAAHNCGCNHL.MergeFrom(FAGMGGJEEDO.EAAHNCGCNHL);
			break;
		case LOMKAGNKDEP.ShowCoverChangeWarning:
			if (GBELHABKKPP == null)
			{
				GBELHABKKPP = new HJHEGOOEAEJ();
			}
			GBELHABKKPP.MergeFrom(FAGMGGJEEDO.GBELHABKKPP);
			break;
		case LOMKAGNKDEP.UpdateCoverChangeWarning:
			if (HGFCILDKCEF == null)
			{
				HGFCILDKCEF = new DNMKFOOHKAD();
			}
			HGFCILDKCEF.MergeFrom(FAGMGGJEEDO.HGFCILDKCEF);
			break;
		case LOMKAGNKDEP.CoverDelayDestruction:
			if (KCAOHHJKLKJ == null)
			{
				KCAOHHJKLKJ = new JKFMNALPOED();
			}
			KCAOHHJKLKJ.MergeFrom(FAGMGGJEEDO.KCAOHHJKLKJ);
			break;
		case LOMKAGNKDEP.CoverDestroyTimes:
			if (DEFKHGNHKEL == null)
			{
				DEFKHGNHKEL = new INJECGNEEJI();
			}
			DEFKHGNHKEL.MergeFrom(FAGMGGJEEDO.DEFKHGNHKEL);
			break;
		case LOMKAGNKDEP.CoverProtectInfo:
			if (DJNNIFIFPEO == null)
			{
				DJNNIFIFPEO = new HALDPJKKNMA();
			}
			DJNNIFIFPEO.MergeFrom(FAGMGGJEEDO.DJNNIFIFPEO);
			break;
		case LOMKAGNKDEP.ModifyInteractionState:
			if (BJJKAPJIHKH == null)
			{
				BJJKAPJIHKH = new LOIKNKEJOGN();
			}
			BJJKAPJIHKH.MergeFrom(FAGMGGJEEDO.BJJKAPJIHKH);
			break;
		case LOMKAGNKDEP.ModifyInteractionBindTriggerActive:
			if (LAMMCBHEJAI == null)
			{
				LAMMCBHEJAI = new KEJMHBGGMHO();
			}
			LAMMCBHEJAI.MergeFrom(FAGMGGJEEDO.LAMMCBHEJAI);
			break;
		case LOMKAGNKDEP.ModifyInteractionBindTriggerTurnLock:
			if (FNKCNMMONCI == null)
			{
				FNKCNMMONCI = new OLAPKJALEOO();
			}
			FNKCNMMONCI.MergeFrom(FAGMGGJEEDO.FNKCNMMONCI);
			break;
		case LOMKAGNKDEP.ModifyInteractionVisible:
			if (BFKMHHDMBAA == null)
			{
				BFKMHHDMBAA = new LIAFHAKOLCL();
			}
			BFKMHHDMBAA.MergeFrom(FAGMGGJEEDO.BFKMHHDMBAA);
			break;
		case LOMKAGNKDEP.AddInteractionObject:
			if (GEBAMCGNJLG == null)
			{
				GEBAMCGNJLG = new ONGHHHAJHKC();
			}
			GEBAMCGNJLG.MergeFrom(FAGMGGJEEDO.GEBAMCGNJLG);
			break;
		case LOMKAGNKDEP.RemoveInteractionObject:
			if (EDLIOCMFPAN == null)
			{
				EDLIOCMFPAN = new EFCJHBOIIBF();
			}
			EDLIOCMFPAN.MergeFrom(FAGMGGJEEDO.EDLIOCMFPAN);
			break;
		case LOMKAGNKDEP.InteractionOperate:
			if (PLDPIFHEHCL == null)
			{
				PLDPIFHEHCL = new JFAFOLJMLHL();
			}
			PLDPIFHEHCL.MergeFrom(FAGMGGJEEDO.PLDPIFHEHCL);
			break;
		case LOMKAGNKDEP.StrongHoldInit:
			if (HDHDEPKKGBF == null)
			{
				HDHDEPKKGBF = new CKJBEONBGBB();
			}
			HDHDEPKKGBF.MergeFrom(FAGMGGJEEDO.HDHDEPKKGBF);
			break;
		case LOMKAGNKDEP.StrongHoldVisibleChanged:
			if (CMIHGICMPHG == null)
			{
				CMIHGICMPHG = new BIIJCMJDBKD();
			}
			CMIHGICMPHG.MergeFrom(FAGMGGJEEDO.CMIHGICMPHG);
			break;
		case LOMKAGNKDEP.StrongHoldStageSideChanged:
			if (CINHCGFEGEJ == null)
			{
				CINHCGFEGEJ = new OKGNMHPKAGJ();
			}
			CINHCGFEGEJ.MergeFrom(FAGMGGJEEDO.CINHCGFEGEJ);
			break;
		case LOMKAGNKDEP.EnemyBorn:
			if (GNGPGLNOPKE == null)
			{
				GNGPGLNOPKE = new CMDBCCHBLFP();
			}
			GNGPGLNOPKE.MergeFrom(FAGMGGJEEDO.GNGPGLNOPKE);
			break;
		case LOMKAGNKDEP.PlayerRoleBorn:
			if (MICOFEJBJJJ == null)
			{
				MICOFEJBJJJ = new OFHBGHGAILP();
			}
			MICOFEJBJJJ.MergeFrom(FAGMGGJEEDO.MICOFEJBJJJ);
			break;
		case LOMKAGNKDEP.AddMirageObject:
			if (DAJFPLCKBGP == null)
			{
				DAJFPLCKBGP = new CLIPCMHDIHF();
			}
			DAJFPLCKBGP.MergeFrom(FAGMGGJEEDO.DAJFPLCKBGP);
			break;
		case LOMKAGNKDEP.AddSummonedRole:
			if (EPILMNNGJLF == null)
			{
				EPILMNNGJLF = new OOIEGLOIPCN();
			}
			EPILMNNGJLF.MergeFrom(FAGMGGJEEDO.EPILMNNGJLF);
			break;
		case LOMKAGNKDEP.Support:
			if (NPEBCGMOLHB == null)
			{
				NPEBCGMOLHB = new MDBINPBBLCA();
			}
			NPEBCGMOLHB.MergeFrom(FAGMGGJEEDO.NPEBCGMOLHB);
			break;
		case LOMKAGNKDEP.BeSuppress:
			if (EKEGLAHPHGB == null)
			{
				EKEGLAHPHGB = new KODIKFKHDEP();
			}
			EKEGLAHPHGB.MergeFrom(FAGMGGJEEDO.EKEGLAHPHGB);
			break;
		case LOMKAGNKDEP.BeSuppressOver:
			if (PKCKOPFDILN == null)
			{
				PKCKOPFDILN = new AFBBKCOGCPB();
			}
			PKCKOPFDILN.MergeFrom(FAGMGGJEEDO.PKCKOPFDILN);
			break;
		case LOMKAGNKDEP.AddBuff:
			if (MGENFCLAJHM == null)
			{
				MGENFCLAJHM = new DNIKLFOGMDC();
			}
			MGENFCLAJHM.MergeFrom(FAGMGGJEEDO.MGENFCLAJHM);
			break;
		case LOMKAGNKDEP.ModifyBuff:
			if (FJPFDLKGNOA == null)
			{
				FJPFDLKGNOA = new JOMCKGIONKA();
			}
			FJPFDLKGNOA.MergeFrom(FAGMGGJEEDO.FJPFDLKGNOA);
			break;
		case LOMKAGNKDEP.RemoveBuff:
			if (LLKMDLBHLIO == null)
			{
				LLKMDLBHLIO = new KHFIEJLOHFK();
			}
			LLKMDLBHLIO.MergeFrom(FAGMGGJEEDO.LLKMDLBHLIO);
			break;
		case LOMKAGNKDEP.ModifyProperty:
			if (MGAFHOLJMJN == null)
			{
				MGAFHOLJMJN = new OFIPFCGNFJP();
			}
			MGAFHOLJMJN.MergeFrom(FAGMGGJEEDO.MGAFHOLJMJN);
			break;
		case LOMKAGNKDEP.ModifySkillCD:
			if (BEHEOOGBBDC == null)
			{
				BEHEOOGBBDC = new ICGAJAGEELD();
			}
			BEHEOOGBBDC.MergeFrom(FAGMGGJEEDO.BEHEOOGBBDC);
			break;
		case LOMKAGNKDEP.EntityChange:
			if (IJAIICOKLIH == null)
			{
				IJAIICOKLIH = new JIMFKOKNFGF();
			}
			IJAIICOKLIH.MergeFrom(FAGMGGJEEDO.IJAIICOKLIH);
			break;
		case LOMKAGNKDEP.Rotate:
			if (DCLAJKEOCMC == null)
			{
				DCLAJKEOCMC = new EDMGCGEFLIO();
			}
			DCLAJKEOCMC.MergeFrom(FAGMGGJEEDO.DCLAJKEOCMC);
			break;
		case LOMKAGNKDEP.ModifyWeakWeaponTag:
			if (GFPKKLILNPG == null)
			{
				GFPKKLILNPG = new BGPPILGPGJC();
			}
			GFPKKLILNPG.MergeFrom(FAGMGGJEEDO.GFPKKLILNPG);
			break;
		case LOMKAGNKDEP.Dead:
			if (DHBMJMFFEKP == null)
			{
				DHBMJMFFEKP = new KGKFLFNOEFB();
			}
			DHBMJMFFEKP.MergeFrom(FAGMGGJEEDO.DHBMJMFFEKP);
			break;
		case LOMKAGNKDEP.ExtraAction:
			if (KOECJDJELEH == null)
			{
				KOECJDJELEH = new JGPMLBPFJOL();
			}
			KOECJDJELEH.MergeFrom(FAGMGGJEEDO.KOECJDJELEH);
			break;
		case LOMKAGNKDEP.ModifySkillForbidden:
			if (FDAAEHDEEDP == null)
			{
				FDAAEHDEEDP = new JLGNJNKEGAL();
			}
			FDAAEHDEEDP.MergeFrom(FAGMGGJEEDO.FDAAEHDEEDP);
			break;
		case LOMKAGNKDEP.ModifyState:
			if (DBCBHGDCMNN == null)
			{
				DBCBHGDCMNN = new AGIOICOPJGG();
			}
			DBCBHGDCMNN.MergeFrom(FAGMGGJEEDO.DBCBHGDCMNN);
			break;
		case LOMKAGNKDEP.RoleGridChanged:
			if (KNMJJKFLIBO == null)
			{
				KNMJJKFLIBO = new CFBKDMOKOMI();
			}
			KNMJJKFLIBO.MergeFrom(FAGMGGJEEDO.KNMJJKFLIBO);
			break;
		case LOMKAGNKDEP.RoleStageSideChanged:
			if (LMMBDNFJJBN == null)
			{
				LMMBDNFJJBN = new FGOINGLELAN();
			}
			LMMBDNFJJBN.MergeFrom(FAGMGGJEEDO.LMMBDNFJJBN);
			break;
		case LOMKAGNKDEP.TriggerBuff:
			if (IPJGEMPJICC == null)
			{
				IPJGEMPJICC = new OMFGNLLNCCI();
			}
			IPJGEMPJICC.MergeFrom(FAGMGGJEEDO.IPJGEMPJICC);
			break;
		case LOMKAGNKDEP.AddSkillElementModifier:
			if (FAEEIAKKKHH == null)
			{
				FAEEIAKKKHH = new EJDKDAIFKEA();
			}
			FAEEIAKKKHH.MergeFrom(FAGMGGJEEDO.FAEEIAKKKHH);
			break;
		case LOMKAGNKDEP.RemoveSkillElementModifier:
			if (EAEDGGCKMJA == null)
			{
				EAEDGGCKMJA = new PFHBDMLINDC();
			}
			EAEDGGCKMJA.MergeFrom(FAGMGGJEEDO.EAEDGGCKMJA);
			break;
		case LOMKAGNKDEP.ModifyOperateState:
			if (BKBJJNAKAGO == null)
			{
				BKBJJNAKAGO = new MGLNPNBCGNL();
			}
			BKBJJNAKAGO.MergeFrom(FAGMGGJEEDO.BKBJJNAKAGO);
			break;
		case LOMKAGNKDEP.AddSkillRangeModifier:
			if (HEMNKFBGNJH == null)
			{
				HEMNKFBGNJH = new LBFKEAAOMGF();
			}
			HEMNKFBGNJH.MergeFrom(FAGMGGJEEDO.HEMNKFBGNJH);
			break;
		case LOMKAGNKDEP.RemoveSkillRangeModifier:
			if (EDEMBMFIBPG == null)
			{
				EDEMBMFIBPG = new GBJIKENDMBH();
			}
			EDEMBMFIBPG.MergeFrom(FAGMGGJEEDO.EDEMBMFIBPG);
			break;
		case LOMKAGNKDEP.AddSkillPotentialModifier:
			if (JDHCCBBELIP == null)
			{
				JDHCCBBELIP = new PEPOONBNBIE();
			}
			JDHCCBBELIP.MergeFrom(FAGMGGJEEDO.JDHCCBBELIP);
			break;
		case LOMKAGNKDEP.RemoveSkillPotentialModifier:
			if (FBJEEIIIOHC == null)
			{
				FBJEEIIIOHC = new OLPEODKALDO();
			}
			FBJEEIIIOHC.MergeFrom(FAGMGGJEEDO.FBJEEIIIOHC);
			break;
		case LOMKAGNKDEP.SummonedRoleModifier:
			if (MIHHJMAFNHC == null)
			{
				MIHHJMAFNHC = new APHPFMINGDO();
			}
			MIHHJMAFNHC.MergeFrom(FAGMGGJEEDO.MIHHJMAFNHC);
			break;
		case LOMKAGNKDEP.AppearRoleInfo:
			if (MDONANHKAFI == null)
			{
				MDONANHKAFI = new OFAJGOHEHJM();
			}
			MDONANHKAFI.MergeFrom(FAGMGGJEEDO.MDONANHKAFI);
			break;
		case LOMKAGNKDEP.ModifyShieldValueInfo:
			if (JJOANOIFMOM == null)
			{
				JJOANOIFMOM = new GMLHOAHBIPB();
			}
			JJOANOIFMOM.MergeFrom(FAGMGGJEEDO.JJOANOIFMOM);
			break;
		case LOMKAGNKDEP.ModifyDynamicAttr:
			if (DEFEOHOMJOD == null)
			{
				DEFEOHOMJOD = new JDEDNLBONPD();
			}
			DEFEOHOMJOD.MergeFrom(FAGMGGJEEDO.DEFEOHOMJOD);
			break;
		case LOMKAGNKDEP.RemoveDynamicAttr:
			if (GFKFEPCFJFP == null)
			{
				GFKFEPCFJFP = new ILJOMCFBOMM();
			}
			GFKFEPCFJFP.MergeFrom(FAGMGGJEEDO.GFKFEPCFJFP);
			break;
		case LOMKAGNKDEP.SupportSkillEnergyPb:
			if (GFLKMOJLKKM == null)
			{
				GFLKMOJLKKM = new HFNAKILKOCA();
			}
			GFLKMOJLKKM.MergeFrom(FAGMGGJEEDO.GFLKMOJLKKM);
			break;
		case LOMKAGNKDEP.ElementWeakUpgrade:
			if (PHMMPOAPDGL == null)
			{
				PHMMPOAPDGL = new FNHCCGEKLNN();
			}
			PHMMPOAPDGL.MergeFrom(FAGMGGJEEDO.PHMMPOAPDGL);
			break;
		case LOMKAGNKDEP.BulletWeakUpgrade:
			if (FGGKIGOEOPP == null)
			{
				FGGKIGOEOPP = new NMIEKLKLPKE();
			}
			FGGKIGOEOPP.MergeFrom(FAGMGGJEEDO.FGGKIGOEOPP);
			break;
		case LOMKAGNKDEP.AbilitySlotCharge:
			if (BMIAHEKADNK == null)
			{
				BMIAHEKADNK = new DHANCALJHHC();
			}
			BMIAHEKADNK.MergeFrom(FAGMGGJEEDO.BMIAHEKADNK);
			break;
		case LOMKAGNKDEP.ReplaceMainAbilityPb:
			if (MCCLNBECJKI == null)
			{
				MCCLNBECJKI = new LGMPAAPOJBK();
			}
			MCCLNBECJKI.MergeFrom(FAGMGGJEEDO.MCCLNBECJKI);
			break;
		case LOMKAGNKDEP.AbilityAccumulateDamage:
			if (FBBMANNIPBL == null)
			{
				FBBMANNIPBL = new PHKIJKNICFI();
			}
			FBBMANNIPBL.MergeFrom(FAGMGGJEEDO.FBBMANNIPBL);
			break;
		case LOMKAGNKDEP.MagicFieldElementApply:
			if (FDOKEFINAMA == null)
			{
				FDOKEFINAMA = new PPNENCOFKBA();
			}
			FDOKEFINAMA.MergeFrom(FAGMGGJEEDO.FDOKEFINAMA);
			break;
		case LOMKAGNKDEP.MagicFieldElementRemove:
			if (LKJDJPCIKOO == null)
			{
				LKJDJPCIKOO = new OBBPHDKBDAF();
			}
			LKJDJPCIKOO.MergeFrom(FAGMGGJEEDO.LKJDJPCIKOO);
			break;
		case LOMKAGNKDEP.SupportSkillRangePb:
			if (BLLOGKPIBHB == null)
			{
				BLLOGKPIBHB = new MGOOHHPDAMO();
			}
			BLLOGKPIBHB.MergeFrom(FAGMGGJEEDO.BLLOGKPIBHB);
			break;
		case LOMKAGNKDEP.ModifyhObjectTypeSignPb:
			if (DNAONALBNEC == null)
			{
				DNAONALBNEC = new IBBGCBDEFBE();
			}
			DNAONALBNEC.MergeFrom(FAGMGGJEEDO.DNAONALBNEC);
			break;
		case LOMKAGNKDEP.AddSkillWeaponElementModifier:
			if (ILBIDKLNMHA == null)
			{
				ILBIDKLNMHA = new PGLAAEEKFKO();
			}
			ILBIDKLNMHA.MergeFrom(FAGMGGJEEDO.ILBIDKLNMHA);
			break;
		case LOMKAGNKDEP.RemoveSkillWeaponElementModifier:
			if (HOCMGEHCNAI == null)
			{
				HOCMGEHCNAI = new KLDHCAGLKFO();
			}
			HOCMGEHCNAI.MergeFrom(FAGMGGJEEDO.HOCMGEHCNAI);
			break;
		case LOMKAGNKDEP.ModifiedFreezeWeaks:
			if (FPMAAEDPPGO == null)
			{
				FPMAAEDPPGO = new JDFGFKLIOMN();
			}
			FPMAAEDPPGO.MergeFrom(FAGMGGJEEDO.FPMAAEDPPGO);
			break;
		case LOMKAGNKDEP.ModifiedSoulSkillLock:
			if (OFBOLKHOJAA == null)
			{
				OFBOLKHOJAA = new JFPECCOKGNM();
			}
			OFBOLKHOJAA.MergeFrom(FAGMGGJEEDO.OFBOLKHOJAA);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 10u:
			{
				CBKMGCONGGK cBKMGCONGGK = new CBKMGCONGGK();
				if (NFMKFPDAPIK == LOMKAGNKDEP.AddMagicField)
				{
					cBKMGCONGGK.MergeFrom(CAFAFMICHCI);
				}
				NJLELAOLJLP.ReadMessage(cBKMGCONGGK);
				CAFAFMICHCI = cBKMGCONGGK;
				break;
			}
			case 18u:
			{
				APNGBKIIAJG aPNGBKIIAJG = new APNGBKIIAJG();
				if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyMagicField)
				{
					aPNGBKIIAJG.MergeFrom(LNBGFGNGJFI);
				}
				NJLELAOLJLP.ReadMessage(aPNGBKIIAJG);
				LNBGFGNGJFI = aPNGBKIIAJG;
				break;
			}
			case 26u:
			{
				ODEACHDFDPI oDEACHDFDPI = new ODEACHDFDPI();
				if (NFMKFPDAPIK == LOMKAGNKDEP.RemoveMagicField)
				{
					oDEACHDFDPI.MergeFrom(CHNJIPKCIKE);
				}
				NJLELAOLJLP.ReadMessage(oDEACHDFDPI);
				CHNJIPKCIKE = oDEACHDFDPI;
				break;
			}
			case 162u:
			{
				LDIPIIIMMBJ lDIPIIIMMBJ = new LDIPIIIMMBJ();
				if (NFMKFPDAPIK == LOMKAGNKDEP.AddGridCover)
				{
					lDIPIIIMMBJ.MergeFrom(NIMDNCEAHEO);
				}
				NJLELAOLJLP.ReadMessage(lDIPIIIMMBJ);
				NIMDNCEAHEO = lDIPIIIMMBJ;
				break;
			}
			case 170u:
			{
				OEHPBEFKFCG oEHPBEFKFCG = new OEHPBEFKFCG();
				if (NFMKFPDAPIK == LOMKAGNKDEP.RemoveGridCover)
				{
					oEHPBEFKFCG.MergeFrom(PJAINHGMKCI);
				}
				NJLELAOLJLP.ReadMessage(oEHPBEFKFCG);
				PJAINHGMKCI = oEHPBEFKFCG;
				break;
			}
			case 178u:
			{
				BNJHIMEKCFO bNJHIMEKCFO = new BNJHIMEKCFO();
				if (NFMKFPDAPIK == LOMKAGNKDEP.SwitchCoverState)
				{
					bNJHIMEKCFO.MergeFrom(EAAHNCGCNHL);
				}
				NJLELAOLJLP.ReadMessage(bNJHIMEKCFO);
				EAAHNCGCNHL = bNJHIMEKCFO;
				break;
			}
			case 186u:
			{
				HJHEGOOEAEJ hJHEGOOEAEJ = new HJHEGOOEAEJ();
				if (NFMKFPDAPIK == LOMKAGNKDEP.ShowCoverChangeWarning)
				{
					hJHEGOOEAEJ.MergeFrom(GBELHABKKPP);
				}
				NJLELAOLJLP.ReadMessage(hJHEGOOEAEJ);
				GBELHABKKPP = hJHEGOOEAEJ;
				break;
			}
			case 194u:
			{
				DNMKFOOHKAD dNMKFOOHKAD = new DNMKFOOHKAD();
				if (NFMKFPDAPIK == LOMKAGNKDEP.UpdateCoverChangeWarning)
				{
					dNMKFOOHKAD.MergeFrom(HGFCILDKCEF);
				}
				NJLELAOLJLP.ReadMessage(dNMKFOOHKAD);
				HGFCILDKCEF = dNMKFOOHKAD;
				break;
			}
			case 202u:
			{
				JKFMNALPOED jKFMNALPOED = new JKFMNALPOED();
				if (NFMKFPDAPIK == LOMKAGNKDEP.CoverDelayDestruction)
				{
					jKFMNALPOED.MergeFrom(KCAOHHJKLKJ);
				}
				NJLELAOLJLP.ReadMessage(jKFMNALPOED);
				KCAOHHJKLKJ = jKFMNALPOED;
				break;
			}
			case 210u:
			{
				INJECGNEEJI iNJECGNEEJI = new INJECGNEEJI();
				if (NFMKFPDAPIK == LOMKAGNKDEP.CoverDestroyTimes)
				{
					iNJECGNEEJI.MergeFrom(DEFKHGNHKEL);
				}
				NJLELAOLJLP.ReadMessage(iNJECGNEEJI);
				DEFKHGNHKEL = iNJECGNEEJI;
				break;
			}
			case 218u:
			{
				HALDPJKKNMA hALDPJKKNMA = new HALDPJKKNMA();
				if (NFMKFPDAPIK == LOMKAGNKDEP.CoverProtectInfo)
				{
					hALDPJKKNMA.MergeFrom(DJNNIFIFPEO);
				}
				NJLELAOLJLP.ReadMessage(hALDPJKKNMA);
				DJNNIFIFPEO = hALDPJKKNMA;
				break;
			}
			case 242u:
			{
				LOIKNKEJOGN lOIKNKEJOGN = new LOIKNKEJOGN();
				if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyInteractionState)
				{
					lOIKNKEJOGN.MergeFrom(BJJKAPJIHKH);
				}
				NJLELAOLJLP.ReadMessage(lOIKNKEJOGN);
				BJJKAPJIHKH = lOIKNKEJOGN;
				break;
			}
			case 250u:
			{
				KEJMHBGGMHO kEJMHBGGMHO = new KEJMHBGGMHO();
				if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyInteractionBindTriggerActive)
				{
					kEJMHBGGMHO.MergeFrom(LAMMCBHEJAI);
				}
				NJLELAOLJLP.ReadMessage(kEJMHBGGMHO);
				LAMMCBHEJAI = kEJMHBGGMHO;
				break;
			}
			case 258u:
			{
				OLAPKJALEOO oLAPKJALEOO = new OLAPKJALEOO();
				if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyInteractionBindTriggerTurnLock)
				{
					oLAPKJALEOO.MergeFrom(FNKCNMMONCI);
				}
				NJLELAOLJLP.ReadMessage(oLAPKJALEOO);
				FNKCNMMONCI = oLAPKJALEOO;
				break;
			}
			case 266u:
			{
				LIAFHAKOLCL lIAFHAKOLCL = new LIAFHAKOLCL();
				if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyInteractionVisible)
				{
					lIAFHAKOLCL.MergeFrom(BFKMHHDMBAA);
				}
				NJLELAOLJLP.ReadMessage(lIAFHAKOLCL);
				BFKMHHDMBAA = lIAFHAKOLCL;
				break;
			}
			case 282u:
			{
				ONGHHHAJHKC oNGHHHAJHKC = new ONGHHHAJHKC();
				if (NFMKFPDAPIK == LOMKAGNKDEP.AddInteractionObject)
				{
					oNGHHHAJHKC.MergeFrom(GEBAMCGNJLG);
				}
				NJLELAOLJLP.ReadMessage(oNGHHHAJHKC);
				GEBAMCGNJLG = oNGHHHAJHKC;
				break;
			}
			case 290u:
			{
				EFCJHBOIIBF eFCJHBOIIBF = new EFCJHBOIIBF();
				if (NFMKFPDAPIK == LOMKAGNKDEP.RemoveInteractionObject)
				{
					eFCJHBOIIBF.MergeFrom(EDLIOCMFPAN);
				}
				NJLELAOLJLP.ReadMessage(eFCJHBOIIBF);
				EDLIOCMFPAN = eFCJHBOIIBF;
				break;
			}
			case 298u:
			{
				JFAFOLJMLHL jFAFOLJMLHL = new JFAFOLJMLHL();
				if (NFMKFPDAPIK == LOMKAGNKDEP.InteractionOperate)
				{
					jFAFOLJMLHL.MergeFrom(PLDPIFHEHCL);
				}
				NJLELAOLJLP.ReadMessage(jFAFOLJMLHL);
				PLDPIFHEHCL = jFAFOLJMLHL;
				break;
			}
			case 402u:
			{
				CKJBEONBGBB cKJBEONBGBB = new CKJBEONBGBB();
				if (NFMKFPDAPIK == LOMKAGNKDEP.StrongHoldInit)
				{
					cKJBEONBGBB.MergeFrom(HDHDEPKKGBF);
				}
				NJLELAOLJLP.ReadMessage(cKJBEONBGBB);
				HDHDEPKKGBF = cKJBEONBGBB;
				break;
			}
			case 410u:
			{
				BIIJCMJDBKD bIIJCMJDBKD = new BIIJCMJDBKD();
				if (NFMKFPDAPIK == LOMKAGNKDEP.StrongHoldVisibleChanged)
				{
					bIIJCMJDBKD.MergeFrom(CMIHGICMPHG);
				}
				NJLELAOLJLP.ReadMessage(bIIJCMJDBKD);
				CMIHGICMPHG = bIIJCMJDBKD;
				break;
			}
			case 418u:
			{
				OKGNMHPKAGJ oKGNMHPKAGJ = new OKGNMHPKAGJ();
				if (NFMKFPDAPIK == LOMKAGNKDEP.StrongHoldStageSideChanged)
				{
					oKGNMHPKAGJ.MergeFrom(CINHCGFEGEJ);
				}
				NJLELAOLJLP.ReadMessage(oKGNMHPKAGJ);
				CINHCGFEGEJ = oKGNMHPKAGJ;
				break;
			}
			case 802u:
			{
				CMDBCCHBLFP cMDBCCHBLFP = new CMDBCCHBLFP();
				if (NFMKFPDAPIK == LOMKAGNKDEP.EnemyBorn)
				{
					cMDBCCHBLFP.MergeFrom(GNGPGLNOPKE);
				}
				NJLELAOLJLP.ReadMessage(cMDBCCHBLFP);
				GNGPGLNOPKE = cMDBCCHBLFP;
				break;
			}
			case 810u:
			{
				OFHBGHGAILP oFHBGHGAILP = new OFHBGHGAILP();
				if (NFMKFPDAPIK == LOMKAGNKDEP.PlayerRoleBorn)
				{
					oFHBGHGAILP.MergeFrom(MICOFEJBJJJ);
				}
				NJLELAOLJLP.ReadMessage(oFHBGHGAILP);
				MICOFEJBJJJ = oFHBGHGAILP;
				break;
			}
			case 818u:
			{
				CLIPCMHDIHF cLIPCMHDIHF = new CLIPCMHDIHF();
				if (NFMKFPDAPIK == LOMKAGNKDEP.AddMirageObject)
				{
					cLIPCMHDIHF.MergeFrom(DAJFPLCKBGP);
				}
				NJLELAOLJLP.ReadMessage(cLIPCMHDIHF);
				DAJFPLCKBGP = cLIPCMHDIHF;
				break;
			}
			case 826u:
			{
				OOIEGLOIPCN oOIEGLOIPCN = new OOIEGLOIPCN();
				if (NFMKFPDAPIK == LOMKAGNKDEP.AddSummonedRole)
				{
					oOIEGLOIPCN.MergeFrom(EPILMNNGJLF);
				}
				NJLELAOLJLP.ReadMessage(oOIEGLOIPCN);
				EPILMNNGJLF = oOIEGLOIPCN;
				break;
			}
			case 834u:
			{
				MDBINPBBLCA mDBINPBBLCA = new MDBINPBBLCA();
				if (NFMKFPDAPIK == LOMKAGNKDEP.Support)
				{
					mDBINPBBLCA.MergeFrom(NPEBCGMOLHB);
				}
				NJLELAOLJLP.ReadMessage(mDBINPBBLCA);
				NPEBCGMOLHB = mDBINPBBLCA;
				break;
			}
			case 1602u:
			{
				KODIKFKHDEP kODIKFKHDEP = new KODIKFKHDEP();
				if (NFMKFPDAPIK == LOMKAGNKDEP.BeSuppress)
				{
					kODIKFKHDEP.MergeFrom(EKEGLAHPHGB);
				}
				NJLELAOLJLP.ReadMessage(kODIKFKHDEP);
				EKEGLAHPHGB = kODIKFKHDEP;
				break;
			}
			case 1610u:
			{
				AFBBKCOGCPB aFBBKCOGCPB = new AFBBKCOGCPB();
				if (NFMKFPDAPIK == LOMKAGNKDEP.BeSuppressOver)
				{
					aFBBKCOGCPB.MergeFrom(PKCKOPFDILN);
				}
				NJLELAOLJLP.ReadMessage(aFBBKCOGCPB);
				PKCKOPFDILN = aFBBKCOGCPB;
				break;
			}
			case 1618u:
			{
				DNIKLFOGMDC dNIKLFOGMDC = new DNIKLFOGMDC();
				if (NFMKFPDAPIK == LOMKAGNKDEP.AddBuff)
				{
					dNIKLFOGMDC.MergeFrom(MGENFCLAJHM);
				}
				NJLELAOLJLP.ReadMessage(dNIKLFOGMDC);
				MGENFCLAJHM = dNIKLFOGMDC;
				break;
			}
			case 1626u:
			{
				JOMCKGIONKA jOMCKGIONKA = new JOMCKGIONKA();
				if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyBuff)
				{
					jOMCKGIONKA.MergeFrom(FJPFDLKGNOA);
				}
				NJLELAOLJLP.ReadMessage(jOMCKGIONKA);
				FJPFDLKGNOA = jOMCKGIONKA;
				break;
			}
			case 1634u:
			{
				KHFIEJLOHFK kHFIEJLOHFK = new KHFIEJLOHFK();
				if (NFMKFPDAPIK == LOMKAGNKDEP.RemoveBuff)
				{
					kHFIEJLOHFK.MergeFrom(LLKMDLBHLIO);
				}
				NJLELAOLJLP.ReadMessage(kHFIEJLOHFK);
				LLKMDLBHLIO = kHFIEJLOHFK;
				break;
			}
			case 1642u:
			{
				OFIPFCGNFJP oFIPFCGNFJP = new OFIPFCGNFJP();
				if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyProperty)
				{
					oFIPFCGNFJP.MergeFrom(MGAFHOLJMJN);
				}
				NJLELAOLJLP.ReadMessage(oFIPFCGNFJP);
				MGAFHOLJMJN = oFIPFCGNFJP;
				break;
			}
			case 1650u:
			{
				ICGAJAGEELD iCGAJAGEELD = new ICGAJAGEELD();
				if (NFMKFPDAPIK == LOMKAGNKDEP.ModifySkillCD)
				{
					iCGAJAGEELD.MergeFrom(BEHEOOGBBDC);
				}
				NJLELAOLJLP.ReadMessage(iCGAJAGEELD);
				BEHEOOGBBDC = iCGAJAGEELD;
				break;
			}
			case 1658u:
			{
				JIMFKOKNFGF jIMFKOKNFGF = new JIMFKOKNFGF();
				if (NFMKFPDAPIK == LOMKAGNKDEP.EntityChange)
				{
					jIMFKOKNFGF.MergeFrom(IJAIICOKLIH);
				}
				NJLELAOLJLP.ReadMessage(jIMFKOKNFGF);
				IJAIICOKLIH = jIMFKOKNFGF;
				break;
			}
			case 1666u:
			{
				EDMGCGEFLIO eDMGCGEFLIO = new EDMGCGEFLIO();
				if (NFMKFPDAPIK == LOMKAGNKDEP.Rotate)
				{
					eDMGCGEFLIO.MergeFrom(DCLAJKEOCMC);
				}
				NJLELAOLJLP.ReadMessage(eDMGCGEFLIO);
				DCLAJKEOCMC = eDMGCGEFLIO;
				break;
			}
			case 1674u:
			{
				BGPPILGPGJC bGPPILGPGJC = new BGPPILGPGJC();
				if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyWeakWeaponTag)
				{
					bGPPILGPGJC.MergeFrom(GFPKKLILNPG);
				}
				NJLELAOLJLP.ReadMessage(bGPPILGPGJC);
				GFPKKLILNPG = bGPPILGPGJC;
				break;
			}
			case 1682u:
			{
				KGKFLFNOEFB kGKFLFNOEFB = new KGKFLFNOEFB();
				if (NFMKFPDAPIK == LOMKAGNKDEP.Dead)
				{
					kGKFLFNOEFB.MergeFrom(DHBMJMFFEKP);
				}
				NJLELAOLJLP.ReadMessage(kGKFLFNOEFB);
				DHBMJMFFEKP = kGKFLFNOEFB;
				break;
			}
			case 1690u:
			{
				JGPMLBPFJOL jGPMLBPFJOL = new JGPMLBPFJOL();
				if (NFMKFPDAPIK == LOMKAGNKDEP.ExtraAction)
				{
					jGPMLBPFJOL.MergeFrom(KOECJDJELEH);
				}
				NJLELAOLJLP.ReadMessage(jGPMLBPFJOL);
				KOECJDJELEH = jGPMLBPFJOL;
				break;
			}
			case 1698u:
			{
				JLGNJNKEGAL jLGNJNKEGAL = new JLGNJNKEGAL();
				if (NFMKFPDAPIK == LOMKAGNKDEP.ModifySkillForbidden)
				{
					jLGNJNKEGAL.MergeFrom(FDAAEHDEEDP);
				}
				NJLELAOLJLP.ReadMessage(jLGNJNKEGAL);
				FDAAEHDEEDP = jLGNJNKEGAL;
				break;
			}
			case 1706u:
			{
				AGIOICOPJGG aGIOICOPJGG = new AGIOICOPJGG();
				if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyState)
				{
					aGIOICOPJGG.MergeFrom(DBCBHGDCMNN);
				}
				NJLELAOLJLP.ReadMessage(aGIOICOPJGG);
				DBCBHGDCMNN = aGIOICOPJGG;
				break;
			}
			case 1722u:
			{
				CFBKDMOKOMI cFBKDMOKOMI = new CFBKDMOKOMI();
				if (NFMKFPDAPIK == LOMKAGNKDEP.RoleGridChanged)
				{
					cFBKDMOKOMI.MergeFrom(KNMJJKFLIBO);
				}
				NJLELAOLJLP.ReadMessage(cFBKDMOKOMI);
				KNMJJKFLIBO = cFBKDMOKOMI;
				break;
			}
			case 1746u:
			{
				FGOINGLELAN fGOINGLELAN = new FGOINGLELAN();
				if (NFMKFPDAPIK == LOMKAGNKDEP.RoleStageSideChanged)
				{
					fGOINGLELAN.MergeFrom(LMMBDNFJJBN);
				}
				NJLELAOLJLP.ReadMessage(fGOINGLELAN);
				LMMBDNFJJBN = fGOINGLELAN;
				break;
			}
			case 1754u:
			{
				OMFGNLLNCCI oMFGNLLNCCI = new OMFGNLLNCCI();
				if (NFMKFPDAPIK == LOMKAGNKDEP.TriggerBuff)
				{
					oMFGNLLNCCI.MergeFrom(IPJGEMPJICC);
				}
				NJLELAOLJLP.ReadMessage(oMFGNLLNCCI);
				IPJGEMPJICC = oMFGNLLNCCI;
				break;
			}
			case 1762u:
			{
				EJDKDAIFKEA eJDKDAIFKEA = new EJDKDAIFKEA();
				if (NFMKFPDAPIK == LOMKAGNKDEP.AddSkillElementModifier)
				{
					eJDKDAIFKEA.MergeFrom(FAEEIAKKKHH);
				}
				NJLELAOLJLP.ReadMessage(eJDKDAIFKEA);
				FAEEIAKKKHH = eJDKDAIFKEA;
				break;
			}
			case 1770u:
			{
				PFHBDMLINDC pFHBDMLINDC = new PFHBDMLINDC();
				if (NFMKFPDAPIK == LOMKAGNKDEP.RemoveSkillElementModifier)
				{
					pFHBDMLINDC.MergeFrom(EAEDGGCKMJA);
				}
				NJLELAOLJLP.ReadMessage(pFHBDMLINDC);
				EAEDGGCKMJA = pFHBDMLINDC;
				break;
			}
			case 1778u:
			{
				MGLNPNBCGNL mGLNPNBCGNL = new MGLNPNBCGNL();
				if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyOperateState)
				{
					mGLNPNBCGNL.MergeFrom(BKBJJNAKAGO);
				}
				NJLELAOLJLP.ReadMessage(mGLNPNBCGNL);
				BKBJJNAKAGO = mGLNPNBCGNL;
				break;
			}
			case 1786u:
			{
				LBFKEAAOMGF lBFKEAAOMGF = new LBFKEAAOMGF();
				if (NFMKFPDAPIK == LOMKAGNKDEP.AddSkillRangeModifier)
				{
					lBFKEAAOMGF.MergeFrom(HEMNKFBGNJH);
				}
				NJLELAOLJLP.ReadMessage(lBFKEAAOMGF);
				HEMNKFBGNJH = lBFKEAAOMGF;
				break;
			}
			case 1794u:
			{
				GBJIKENDMBH gBJIKENDMBH = new GBJIKENDMBH();
				if (NFMKFPDAPIK == LOMKAGNKDEP.RemoveSkillRangeModifier)
				{
					gBJIKENDMBH.MergeFrom(EDEMBMFIBPG);
				}
				NJLELAOLJLP.ReadMessage(gBJIKENDMBH);
				EDEMBMFIBPG = gBJIKENDMBH;
				break;
			}
			case 1802u:
			{
				PEPOONBNBIE pEPOONBNBIE = new PEPOONBNBIE();
				if (NFMKFPDAPIK == LOMKAGNKDEP.AddSkillPotentialModifier)
				{
					pEPOONBNBIE.MergeFrom(JDHCCBBELIP);
				}
				NJLELAOLJLP.ReadMessage(pEPOONBNBIE);
				JDHCCBBELIP = pEPOONBNBIE;
				break;
			}
			case 1810u:
			{
				OLPEODKALDO oLPEODKALDO = new OLPEODKALDO();
				if (NFMKFPDAPIK == LOMKAGNKDEP.RemoveSkillPotentialModifier)
				{
					oLPEODKALDO.MergeFrom(FBJEEIIIOHC);
				}
				NJLELAOLJLP.ReadMessage(oLPEODKALDO);
				FBJEEIIIOHC = oLPEODKALDO;
				break;
			}
			case 1818u:
			{
				APHPFMINGDO aPHPFMINGDO = new APHPFMINGDO();
				if (NFMKFPDAPIK == LOMKAGNKDEP.SummonedRoleModifier)
				{
					aPHPFMINGDO.MergeFrom(MIHHJMAFNHC);
				}
				NJLELAOLJLP.ReadMessage(aPHPFMINGDO);
				MIHHJMAFNHC = aPHPFMINGDO;
				break;
			}
			case 1826u:
			{
				OFAJGOHEHJM oFAJGOHEHJM = new OFAJGOHEHJM();
				if (NFMKFPDAPIK == LOMKAGNKDEP.AppearRoleInfo)
				{
					oFAJGOHEHJM.MergeFrom(MDONANHKAFI);
				}
				NJLELAOLJLP.ReadMessage(oFAJGOHEHJM);
				MDONANHKAFI = oFAJGOHEHJM;
				break;
			}
			case 1834u:
			{
				GMLHOAHBIPB gMLHOAHBIPB = new GMLHOAHBIPB();
				if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyShieldValueInfo)
				{
					gMLHOAHBIPB.MergeFrom(JJOANOIFMOM);
				}
				NJLELAOLJLP.ReadMessage(gMLHOAHBIPB);
				JJOANOIFMOM = gMLHOAHBIPB;
				break;
			}
			case 1842u:
			{
				JDEDNLBONPD jDEDNLBONPD = new JDEDNLBONPD();
				if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyDynamicAttr)
				{
					jDEDNLBONPD.MergeFrom(DEFEOHOMJOD);
				}
				NJLELAOLJLP.ReadMessage(jDEDNLBONPD);
				DEFEOHOMJOD = jDEDNLBONPD;
				break;
			}
			case 1850u:
			{
				ILJOMCFBOMM iLJOMCFBOMM = new ILJOMCFBOMM();
				if (NFMKFPDAPIK == LOMKAGNKDEP.RemoveDynamicAttr)
				{
					iLJOMCFBOMM.MergeFrom(GFKFEPCFJFP);
				}
				NJLELAOLJLP.ReadMessage(iLJOMCFBOMM);
				GFKFEPCFJFP = iLJOMCFBOMM;
				break;
			}
			case 1858u:
			{
				HFNAKILKOCA hFNAKILKOCA = new HFNAKILKOCA();
				if (NFMKFPDAPIK == LOMKAGNKDEP.SupportSkillEnergyPb)
				{
					hFNAKILKOCA.MergeFrom(GFLKMOJLKKM);
				}
				NJLELAOLJLP.ReadMessage(hFNAKILKOCA);
				GFLKMOJLKKM = hFNAKILKOCA;
				break;
			}
			case 1866u:
			{
				FNHCCGEKLNN fNHCCGEKLNN = new FNHCCGEKLNN();
				if (NFMKFPDAPIK == LOMKAGNKDEP.ElementWeakUpgrade)
				{
					fNHCCGEKLNN.MergeFrom(PHMMPOAPDGL);
				}
				NJLELAOLJLP.ReadMessage(fNHCCGEKLNN);
				PHMMPOAPDGL = fNHCCGEKLNN;
				break;
			}
			case 1874u:
			{
				NMIEKLKLPKE nMIEKLKLPKE = new NMIEKLKLPKE();
				if (NFMKFPDAPIK == LOMKAGNKDEP.BulletWeakUpgrade)
				{
					nMIEKLKLPKE.MergeFrom(FGGKIGOEOPP);
				}
				NJLELAOLJLP.ReadMessage(nMIEKLKLPKE);
				FGGKIGOEOPP = nMIEKLKLPKE;
				break;
			}
			case 1882u:
			{
				DHANCALJHHC dHANCALJHHC = new DHANCALJHHC();
				if (NFMKFPDAPIK == LOMKAGNKDEP.AbilitySlotCharge)
				{
					dHANCALJHHC.MergeFrom(BMIAHEKADNK);
				}
				NJLELAOLJLP.ReadMessage(dHANCALJHHC);
				BMIAHEKADNK = dHANCALJHHC;
				break;
			}
			case 1890u:
			{
				LGMPAAPOJBK lGMPAAPOJBK = new LGMPAAPOJBK();
				if (NFMKFPDAPIK == LOMKAGNKDEP.ReplaceMainAbilityPb)
				{
					lGMPAAPOJBK.MergeFrom(MCCLNBECJKI);
				}
				NJLELAOLJLP.ReadMessage(lGMPAAPOJBK);
				MCCLNBECJKI = lGMPAAPOJBK;
				break;
			}
			case 1898u:
			{
				PHKIJKNICFI pHKIJKNICFI = new PHKIJKNICFI();
				if (NFMKFPDAPIK == LOMKAGNKDEP.AbilityAccumulateDamage)
				{
					pHKIJKNICFI.MergeFrom(FBBMANNIPBL);
				}
				NJLELAOLJLP.ReadMessage(pHKIJKNICFI);
				FBBMANNIPBL = pHKIJKNICFI;
				break;
			}
			case 1906u:
			{
				PPNENCOFKBA pPNENCOFKBA = new PPNENCOFKBA();
				if (NFMKFPDAPIK == LOMKAGNKDEP.MagicFieldElementApply)
				{
					pPNENCOFKBA.MergeFrom(FDOKEFINAMA);
				}
				NJLELAOLJLP.ReadMessage(pPNENCOFKBA);
				FDOKEFINAMA = pPNENCOFKBA;
				break;
			}
			case 1914u:
			{
				OBBPHDKBDAF oBBPHDKBDAF = new OBBPHDKBDAF();
				if (NFMKFPDAPIK == LOMKAGNKDEP.MagicFieldElementRemove)
				{
					oBBPHDKBDAF.MergeFrom(LKJDJPCIKOO);
				}
				NJLELAOLJLP.ReadMessage(oBBPHDKBDAF);
				LKJDJPCIKOO = oBBPHDKBDAF;
				break;
			}
			case 1922u:
			{
				MGOOHHPDAMO mGOOHHPDAMO = new MGOOHHPDAMO();
				if (NFMKFPDAPIK == LOMKAGNKDEP.SupportSkillRangePb)
				{
					mGOOHHPDAMO.MergeFrom(BLLOGKPIBHB);
				}
				NJLELAOLJLP.ReadMessage(mGOOHHPDAMO);
				BLLOGKPIBHB = mGOOHHPDAMO;
				break;
			}
			case 1930u:
			{
				IBBGCBDEFBE iBBGCBDEFBE = new IBBGCBDEFBE();
				if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyhObjectTypeSignPb)
				{
					iBBGCBDEFBE.MergeFrom(DNAONALBNEC);
				}
				NJLELAOLJLP.ReadMessage(iBBGCBDEFBE);
				DNAONALBNEC = iBBGCBDEFBE;
				break;
			}
			case 1938u:
			{
				PGLAAEEKFKO pGLAAEEKFKO = new PGLAAEEKFKO();
				if (NFMKFPDAPIK == LOMKAGNKDEP.AddSkillWeaponElementModifier)
				{
					pGLAAEEKFKO.MergeFrom(ILBIDKLNMHA);
				}
				NJLELAOLJLP.ReadMessage(pGLAAEEKFKO);
				ILBIDKLNMHA = pGLAAEEKFKO;
				break;
			}
			case 1946u:
			{
				KLDHCAGLKFO kLDHCAGLKFO = new KLDHCAGLKFO();
				if (NFMKFPDAPIK == LOMKAGNKDEP.RemoveSkillWeaponElementModifier)
				{
					kLDHCAGLKFO.MergeFrom(HOCMGEHCNAI);
				}
				NJLELAOLJLP.ReadMessage(kLDHCAGLKFO);
				HOCMGEHCNAI = kLDHCAGLKFO;
				break;
			}
			case 1954u:
			{
				JDFGFKLIOMN jDFGFKLIOMN = new JDFGFKLIOMN();
				if (NFMKFPDAPIK == LOMKAGNKDEP.ModifiedFreezeWeaks)
				{
					jDFGFKLIOMN.MergeFrom(FPMAAEDPPGO);
				}
				NJLELAOLJLP.ReadMessage(jDFGFKLIOMN);
				FPMAAEDPPGO = jDFGFKLIOMN;
				break;
			}
			case 1962u:
			{
				JFPECCOKGNM jFPECCOKGNM = new JFPECCOKGNM();
				if (NFMKFPDAPIK == LOMKAGNKDEP.ModifiedSoulSkillLock)
				{
					jFPECCOKGNM.MergeFrom(OFBOLKHOJAA);
				}
				NJLELAOLJLP.ReadMessage(jFPECCOKGNM);
				OFBOLKHOJAA = jFPECCOKGNM;
				break;
			}
			case 2402u:
			{
				KLINKKOFCEH kLINKKOFCEH = new KLINKKOFCEH();
				if (NFMKFPDAPIK == LOMKAGNKDEP.SwitchGridHeight)
				{
					kLINKKOFCEH.MergeFrom(MPMJEPPIOPJ);
				}
				NJLELAOLJLP.ReadMessage(kLINKKOFCEH);
				MPMJEPPIOPJ = kLINKKOFCEH;
				break;
			}
			case 2410u:
			{
				EGIBJLCPDHE eGIBJLCPDHE = new EGIBJLCPDHE();
				if (NFMKFPDAPIK == LOMKAGNKDEP.WeatherChange)
				{
					eGIBJLCPDHE.MergeFrom(AEFKIJPCDEE);
				}
				NJLELAOLJLP.ReadMessage(eGIBJLCPDHE);
				AEFKIJPCDEE = eGIBJLCPDHE;
				break;
			}
			case 2418u:
			{
				BECHNHICKHM bECHNHICKHM = new BECHNHICKHM();
				if (NFMKFPDAPIK == LOMKAGNKDEP.EnergyAdjustment)
				{
					bECHNHICKHM.MergeFrom(IDMMNIAFBLD);
				}
				NJLELAOLJLP.ReadMessage(bECHNHICKHM);
				IDMMNIAFBLD = bECHNHICKHM;
				break;
			}
			case 2426u:
			{
				LBCHAFABGFL lBCHAFABGFL = new LBCHAFABGFL();
				if (NFMKFPDAPIK == LOMKAGNKDEP.GridStateChange)
				{
					lBCHAFABGFL.MergeFrom(GKKJGBMHKNO);
				}
				NJLELAOLJLP.ReadMessage(lBCHAFABGFL);
				GKKJGBMHKNO = lBCHAFABGFL;
				break;
			}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GCENHIFKCIF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NFMKFPDAPIK == LOMKAGNKDEP.SwitchGridHeight)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MPMJEPPIOPJ);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.WeatherChange)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(AEFKIJPCDEE);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.EnergyAdjustment)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(IDMMNIAFBLD);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.GridStateChange)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GKKJGBMHKNO);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.AddMagicField)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CAFAFMICHCI);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyMagicField)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LNBGFGNGJFI);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.RemoveMagicField)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CHNJIPKCIKE);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.AddGridCover)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NIMDNCEAHEO);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.RemoveGridCover)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PJAINHGMKCI);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.SwitchCoverState)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EAAHNCGCNHL);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ShowCoverChangeWarning)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GBELHABKKPP);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.UpdateCoverChangeWarning)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(HGFCILDKCEF);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.CoverDelayDestruction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KCAOHHJKLKJ);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.CoverDestroyTimes)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DEFKHGNHKEL);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.CoverProtectInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DJNNIFIFPEO);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyInteractionState)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BJJKAPJIHKH);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyInteractionBindTriggerActive)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(LAMMCBHEJAI);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyInteractionBindTriggerTurnLock)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FNKCNMMONCI);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyInteractionVisible)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BFKMHHDMBAA);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.AddInteractionObject)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GEBAMCGNJLG);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.RemoveInteractionObject)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EDLIOCMFPAN);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.InteractionOperate)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PLDPIFHEHCL);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.StrongHoldInit)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(HDHDEPKKGBF);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.StrongHoldVisibleChanged)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CMIHGICMPHG);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.StrongHoldStageSideChanged)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CINHCGFEGEJ);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.EnemyBorn)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GNGPGLNOPKE);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.PlayerRoleBorn)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MICOFEJBJJJ);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.AddMirageObject)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DAJFPLCKBGP);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.AddSummonedRole)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EPILMNNGJLF);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.Support)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NPEBCGMOLHB);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.BeSuppress)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EKEGLAHPHGB);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.BeSuppressOver)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PKCKOPFDILN);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.AddBuff)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MGENFCLAJHM);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyBuff)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FJPFDLKGNOA);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.RemoveBuff)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(LLKMDLBHLIO);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyProperty)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MGAFHOLJMJN);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifySkillCD)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BEHEOOGBBDC);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.EntityChange)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(IJAIICOKLIH);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.Rotate)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DCLAJKEOCMC);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyWeakWeaponTag)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GFPKKLILNPG);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.Dead)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DHBMJMFFEKP);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ExtraAction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KOECJDJELEH);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifySkillForbidden)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FDAAEHDEEDP);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyState)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DBCBHGDCMNN);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.RoleGridChanged)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KNMJJKFLIBO);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.RoleStageSideChanged)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(LMMBDNFJJBN);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.TriggerBuff)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(IPJGEMPJICC);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.AddSkillElementModifier)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FAEEIAKKKHH);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.RemoveSkillElementModifier)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EAEDGGCKMJA);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyOperateState)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BKBJJNAKAGO);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.AddSkillRangeModifier)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(HEMNKFBGNJH);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.RemoveSkillRangeModifier)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EDEMBMFIBPG);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.AddSkillPotentialModifier)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JDHCCBBELIP);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.RemoveSkillPotentialModifier)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FBJEEIIIOHC);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.SummonedRoleModifier)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MIHHJMAFNHC);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.AppearRoleInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MDONANHKAFI);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyShieldValueInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JJOANOIFMOM);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyDynamicAttr)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DEFEOHOMJOD);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.RemoveDynamicAttr)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GFKFEPCFJFP);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.SupportSkillEnergyPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GFLKMOJLKKM);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ElementWeakUpgrade)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PHMMPOAPDGL);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.BulletWeakUpgrade)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FGGKIGOEOPP);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.AbilitySlotCharge)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BMIAHEKADNK);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ReplaceMainAbilityPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MCCLNBECJKI);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.AbilityAccumulateDamage)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FBBMANNIPBL);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.MagicFieldElementApply)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FDOKEFINAMA);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.MagicFieldElementRemove)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(LKJDJPCIKOO);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.SupportSkillRangePb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BLLOGKPIBHB);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyhObjectTypeSignPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DNAONALBNEC);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.AddSkillWeaponElementModifier)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(ILBIDKLNMHA);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.RemoveSkillWeaponElementModifier)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(HOCMGEHCNAI);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifiedFreezeWeaks)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FPMAAEDPPGO);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifiedSoulSkillLock)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(OFBOLKHOJAA);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GCENHIFKCIF(GCENHIFKCIF FAGMGGJEEDO)
		: this()
	{
		switch (FAGMGGJEEDO.BMNIEEOHEIA)
		{
		case LOMKAGNKDEP.SwitchGridHeight:
			MPMJEPPIOPJ = FAGMGGJEEDO.MPMJEPPIOPJ.Clone();
			break;
		case LOMKAGNKDEP.WeatherChange:
			AEFKIJPCDEE = FAGMGGJEEDO.AEFKIJPCDEE.Clone();
			break;
		case LOMKAGNKDEP.EnergyAdjustment:
			IDMMNIAFBLD = FAGMGGJEEDO.IDMMNIAFBLD.Clone();
			break;
		case LOMKAGNKDEP.GridStateChange:
			GKKJGBMHKNO = FAGMGGJEEDO.GKKJGBMHKNO.Clone();
			break;
		case LOMKAGNKDEP.AddMagicField:
			CAFAFMICHCI = FAGMGGJEEDO.CAFAFMICHCI.Clone();
			break;
		case LOMKAGNKDEP.ModifyMagicField:
			LNBGFGNGJFI = FAGMGGJEEDO.LNBGFGNGJFI.Clone();
			break;
		case LOMKAGNKDEP.RemoveMagicField:
			CHNJIPKCIKE = FAGMGGJEEDO.CHNJIPKCIKE.Clone();
			break;
		case LOMKAGNKDEP.AddGridCover:
			NIMDNCEAHEO = FAGMGGJEEDO.NIMDNCEAHEO.Clone();
			break;
		case LOMKAGNKDEP.RemoveGridCover:
			PJAINHGMKCI = FAGMGGJEEDO.PJAINHGMKCI.Clone();
			break;
		case LOMKAGNKDEP.SwitchCoverState:
			EAAHNCGCNHL = FAGMGGJEEDO.EAAHNCGCNHL.Clone();
			break;
		case LOMKAGNKDEP.ShowCoverChangeWarning:
			GBELHABKKPP = FAGMGGJEEDO.GBELHABKKPP.Clone();
			break;
		case LOMKAGNKDEP.UpdateCoverChangeWarning:
			HGFCILDKCEF = FAGMGGJEEDO.HGFCILDKCEF.Clone();
			break;
		case LOMKAGNKDEP.CoverDelayDestruction:
			KCAOHHJKLKJ = FAGMGGJEEDO.KCAOHHJKLKJ.Clone();
			break;
		case LOMKAGNKDEP.CoverDestroyTimes:
			DEFKHGNHKEL = FAGMGGJEEDO.DEFKHGNHKEL.Clone();
			break;
		case LOMKAGNKDEP.CoverProtectInfo:
			DJNNIFIFPEO = FAGMGGJEEDO.DJNNIFIFPEO.Clone();
			break;
		case LOMKAGNKDEP.ModifyInteractionState:
			BJJKAPJIHKH = FAGMGGJEEDO.BJJKAPJIHKH.Clone();
			break;
		case LOMKAGNKDEP.ModifyInteractionBindTriggerActive:
			LAMMCBHEJAI = FAGMGGJEEDO.LAMMCBHEJAI.Clone();
			break;
		case LOMKAGNKDEP.ModifyInteractionBindTriggerTurnLock:
			FNKCNMMONCI = FAGMGGJEEDO.FNKCNMMONCI.Clone();
			break;
		case LOMKAGNKDEP.ModifyInteractionVisible:
			BFKMHHDMBAA = FAGMGGJEEDO.BFKMHHDMBAA.Clone();
			break;
		case LOMKAGNKDEP.AddInteractionObject:
			GEBAMCGNJLG = FAGMGGJEEDO.GEBAMCGNJLG.Clone();
			break;
		case LOMKAGNKDEP.RemoveInteractionObject:
			EDLIOCMFPAN = FAGMGGJEEDO.EDLIOCMFPAN.Clone();
			break;
		case LOMKAGNKDEP.InteractionOperate:
			PLDPIFHEHCL = FAGMGGJEEDO.PLDPIFHEHCL.Clone();
			break;
		case LOMKAGNKDEP.StrongHoldInit:
			HDHDEPKKGBF = FAGMGGJEEDO.HDHDEPKKGBF.Clone();
			break;
		case LOMKAGNKDEP.StrongHoldVisibleChanged:
			CMIHGICMPHG = FAGMGGJEEDO.CMIHGICMPHG.Clone();
			break;
		case LOMKAGNKDEP.StrongHoldStageSideChanged:
			CINHCGFEGEJ = FAGMGGJEEDO.CINHCGFEGEJ.Clone();
			break;
		case LOMKAGNKDEP.EnemyBorn:
			GNGPGLNOPKE = FAGMGGJEEDO.GNGPGLNOPKE.Clone();
			break;
		case LOMKAGNKDEP.PlayerRoleBorn:
			MICOFEJBJJJ = FAGMGGJEEDO.MICOFEJBJJJ.Clone();
			break;
		case LOMKAGNKDEP.AddMirageObject:
			DAJFPLCKBGP = FAGMGGJEEDO.DAJFPLCKBGP.Clone();
			break;
		case LOMKAGNKDEP.AddSummonedRole:
			EPILMNNGJLF = FAGMGGJEEDO.EPILMNNGJLF.Clone();
			break;
		case LOMKAGNKDEP.Support:
			NPEBCGMOLHB = FAGMGGJEEDO.NPEBCGMOLHB.Clone();
			break;
		case LOMKAGNKDEP.BeSuppress:
			EKEGLAHPHGB = FAGMGGJEEDO.EKEGLAHPHGB.Clone();
			break;
		case LOMKAGNKDEP.BeSuppressOver:
			PKCKOPFDILN = FAGMGGJEEDO.PKCKOPFDILN.Clone();
			break;
		case LOMKAGNKDEP.AddBuff:
			MGENFCLAJHM = FAGMGGJEEDO.MGENFCLAJHM.Clone();
			break;
		case LOMKAGNKDEP.ModifyBuff:
			FJPFDLKGNOA = FAGMGGJEEDO.FJPFDLKGNOA.Clone();
			break;
		case LOMKAGNKDEP.RemoveBuff:
			LLKMDLBHLIO = FAGMGGJEEDO.LLKMDLBHLIO.Clone();
			break;
		case LOMKAGNKDEP.ModifyProperty:
			MGAFHOLJMJN = FAGMGGJEEDO.MGAFHOLJMJN.Clone();
			break;
		case LOMKAGNKDEP.ModifySkillCD:
			BEHEOOGBBDC = FAGMGGJEEDO.BEHEOOGBBDC.Clone();
			break;
		case LOMKAGNKDEP.EntityChange:
			IJAIICOKLIH = FAGMGGJEEDO.IJAIICOKLIH.Clone();
			break;
		case LOMKAGNKDEP.Rotate:
			DCLAJKEOCMC = FAGMGGJEEDO.DCLAJKEOCMC.Clone();
			break;
		case LOMKAGNKDEP.ModifyWeakWeaponTag:
			GFPKKLILNPG = FAGMGGJEEDO.GFPKKLILNPG.Clone();
			break;
		case LOMKAGNKDEP.Dead:
			DHBMJMFFEKP = FAGMGGJEEDO.DHBMJMFFEKP.Clone();
			break;
		case LOMKAGNKDEP.ExtraAction:
			KOECJDJELEH = FAGMGGJEEDO.KOECJDJELEH.Clone();
			break;
		case LOMKAGNKDEP.ModifySkillForbidden:
			FDAAEHDEEDP = FAGMGGJEEDO.FDAAEHDEEDP.Clone();
			break;
		case LOMKAGNKDEP.ModifyState:
			DBCBHGDCMNN = FAGMGGJEEDO.DBCBHGDCMNN.Clone();
			break;
		case LOMKAGNKDEP.RoleGridChanged:
			KNMJJKFLIBO = FAGMGGJEEDO.KNMJJKFLIBO.Clone();
			break;
		case LOMKAGNKDEP.RoleStageSideChanged:
			LMMBDNFJJBN = FAGMGGJEEDO.LMMBDNFJJBN.Clone();
			break;
		case LOMKAGNKDEP.TriggerBuff:
			IPJGEMPJICC = FAGMGGJEEDO.IPJGEMPJICC.Clone();
			break;
		case LOMKAGNKDEP.AddSkillElementModifier:
			FAEEIAKKKHH = FAGMGGJEEDO.FAEEIAKKKHH.Clone();
			break;
		case LOMKAGNKDEP.RemoveSkillElementModifier:
			EAEDGGCKMJA = FAGMGGJEEDO.EAEDGGCKMJA.Clone();
			break;
		case LOMKAGNKDEP.ModifyOperateState:
			BKBJJNAKAGO = FAGMGGJEEDO.BKBJJNAKAGO.Clone();
			break;
		case LOMKAGNKDEP.AddSkillRangeModifier:
			HEMNKFBGNJH = FAGMGGJEEDO.HEMNKFBGNJH.Clone();
			break;
		case LOMKAGNKDEP.RemoveSkillRangeModifier:
			EDEMBMFIBPG = FAGMGGJEEDO.EDEMBMFIBPG.Clone();
			break;
		case LOMKAGNKDEP.AddSkillPotentialModifier:
			JDHCCBBELIP = FAGMGGJEEDO.JDHCCBBELIP.Clone();
			break;
		case LOMKAGNKDEP.RemoveSkillPotentialModifier:
			FBJEEIIIOHC = FAGMGGJEEDO.FBJEEIIIOHC.Clone();
			break;
		case LOMKAGNKDEP.SummonedRoleModifier:
			MIHHJMAFNHC = FAGMGGJEEDO.MIHHJMAFNHC.Clone();
			break;
		case LOMKAGNKDEP.AppearRoleInfo:
			MDONANHKAFI = FAGMGGJEEDO.MDONANHKAFI.Clone();
			break;
		case LOMKAGNKDEP.ModifyShieldValueInfo:
			JJOANOIFMOM = FAGMGGJEEDO.JJOANOIFMOM.Clone();
			break;
		case LOMKAGNKDEP.ModifyDynamicAttr:
			DEFEOHOMJOD = FAGMGGJEEDO.DEFEOHOMJOD.Clone();
			break;
		case LOMKAGNKDEP.RemoveDynamicAttr:
			GFKFEPCFJFP = FAGMGGJEEDO.GFKFEPCFJFP.Clone();
			break;
		case LOMKAGNKDEP.SupportSkillEnergyPb:
			GFLKMOJLKKM = FAGMGGJEEDO.GFLKMOJLKKM.Clone();
			break;
		case LOMKAGNKDEP.ElementWeakUpgrade:
			PHMMPOAPDGL = FAGMGGJEEDO.PHMMPOAPDGL.Clone();
			break;
		case LOMKAGNKDEP.BulletWeakUpgrade:
			FGGKIGOEOPP = FAGMGGJEEDO.FGGKIGOEOPP.Clone();
			break;
		case LOMKAGNKDEP.AbilitySlotCharge:
			BMIAHEKADNK = FAGMGGJEEDO.BMIAHEKADNK.Clone();
			break;
		case LOMKAGNKDEP.ReplaceMainAbilityPb:
			MCCLNBECJKI = FAGMGGJEEDO.MCCLNBECJKI.Clone();
			break;
		case LOMKAGNKDEP.AbilityAccumulateDamage:
			FBBMANNIPBL = FAGMGGJEEDO.FBBMANNIPBL.Clone();
			break;
		case LOMKAGNKDEP.MagicFieldElementApply:
			FDOKEFINAMA = FAGMGGJEEDO.FDOKEFINAMA.Clone();
			break;
		case LOMKAGNKDEP.MagicFieldElementRemove:
			LKJDJPCIKOO = FAGMGGJEEDO.LKJDJPCIKOO.Clone();
			break;
		case LOMKAGNKDEP.SupportSkillRangePb:
			BLLOGKPIBHB = FAGMGGJEEDO.BLLOGKPIBHB.Clone();
			break;
		case LOMKAGNKDEP.ModifyhObjectTypeSignPb:
			DNAONALBNEC = FAGMGGJEEDO.DNAONALBNEC.Clone();
			break;
		case LOMKAGNKDEP.AddSkillWeaponElementModifier:
			ILBIDKLNMHA = FAGMGGJEEDO.ILBIDKLNMHA.Clone();
			break;
		case LOMKAGNKDEP.RemoveSkillWeaponElementModifier:
			HOCMGEHCNAI = FAGMGGJEEDO.HOCMGEHCNAI.Clone();
			break;
		case LOMKAGNKDEP.ModifiedFreezeWeaks:
			FPMAAEDPPGO = FAGMGGJEEDO.FPMAAEDPPGO.Clone();
			break;
		case LOMKAGNKDEP.ModifiedSoulSkillLock:
			OFBOLKHOJAA = FAGMGGJEEDO.OFBOLKHOJAA.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NFMKFPDAPIK == LOMKAGNKDEP.SwitchGridHeight)
		{
			num ^= MPMJEPPIOPJ.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.WeatherChange)
		{
			num ^= AEFKIJPCDEE.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.EnergyAdjustment)
		{
			num ^= IDMMNIAFBLD.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.GridStateChange)
		{
			num ^= GKKJGBMHKNO.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.AddMagicField)
		{
			num ^= CAFAFMICHCI.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyMagicField)
		{
			num ^= LNBGFGNGJFI.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.RemoveMagicField)
		{
			num ^= CHNJIPKCIKE.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.AddGridCover)
		{
			num ^= NIMDNCEAHEO.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.RemoveGridCover)
		{
			num ^= PJAINHGMKCI.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.SwitchCoverState)
		{
			num ^= EAAHNCGCNHL.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ShowCoverChangeWarning)
		{
			num ^= GBELHABKKPP.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.UpdateCoverChangeWarning)
		{
			num ^= HGFCILDKCEF.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.CoverDelayDestruction)
		{
			num ^= KCAOHHJKLKJ.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.CoverDestroyTimes)
		{
			num ^= DEFKHGNHKEL.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.CoverProtectInfo)
		{
			num ^= DJNNIFIFPEO.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyInteractionState)
		{
			num ^= BJJKAPJIHKH.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyInteractionBindTriggerActive)
		{
			num ^= LAMMCBHEJAI.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyInteractionBindTriggerTurnLock)
		{
			num ^= FNKCNMMONCI.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyInteractionVisible)
		{
			num ^= BFKMHHDMBAA.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.AddInteractionObject)
		{
			num ^= GEBAMCGNJLG.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.RemoveInteractionObject)
		{
			num ^= EDLIOCMFPAN.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.InteractionOperate)
		{
			num ^= PLDPIFHEHCL.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.StrongHoldInit)
		{
			num ^= HDHDEPKKGBF.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.StrongHoldVisibleChanged)
		{
			num ^= CMIHGICMPHG.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.StrongHoldStageSideChanged)
		{
			num ^= CINHCGFEGEJ.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.EnemyBorn)
		{
			num ^= GNGPGLNOPKE.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.PlayerRoleBorn)
		{
			num ^= MICOFEJBJJJ.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.AddMirageObject)
		{
			num ^= DAJFPLCKBGP.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.AddSummonedRole)
		{
			num ^= EPILMNNGJLF.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.Support)
		{
			num ^= NPEBCGMOLHB.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.BeSuppress)
		{
			num ^= EKEGLAHPHGB.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.BeSuppressOver)
		{
			num ^= PKCKOPFDILN.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.AddBuff)
		{
			num ^= MGENFCLAJHM.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyBuff)
		{
			num ^= FJPFDLKGNOA.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.RemoveBuff)
		{
			num ^= LLKMDLBHLIO.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyProperty)
		{
			num ^= MGAFHOLJMJN.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifySkillCD)
		{
			num ^= BEHEOOGBBDC.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.EntityChange)
		{
			num ^= IJAIICOKLIH.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.Rotate)
		{
			num ^= DCLAJKEOCMC.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyWeakWeaponTag)
		{
			num ^= GFPKKLILNPG.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.Dead)
		{
			num ^= DHBMJMFFEKP.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ExtraAction)
		{
			num ^= KOECJDJELEH.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifySkillForbidden)
		{
			num ^= FDAAEHDEEDP.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyState)
		{
			num ^= DBCBHGDCMNN.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.RoleGridChanged)
		{
			num ^= KNMJJKFLIBO.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.RoleStageSideChanged)
		{
			num ^= LMMBDNFJJBN.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.TriggerBuff)
		{
			num ^= IPJGEMPJICC.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.AddSkillElementModifier)
		{
			num ^= FAEEIAKKKHH.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.RemoveSkillElementModifier)
		{
			num ^= EAEDGGCKMJA.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyOperateState)
		{
			num ^= BKBJJNAKAGO.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.AddSkillRangeModifier)
		{
			num ^= HEMNKFBGNJH.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.RemoveSkillRangeModifier)
		{
			num ^= EDEMBMFIBPG.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.AddSkillPotentialModifier)
		{
			num ^= JDHCCBBELIP.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.RemoveSkillPotentialModifier)
		{
			num ^= FBJEEIIIOHC.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.SummonedRoleModifier)
		{
			num ^= MIHHJMAFNHC.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.AppearRoleInfo)
		{
			num ^= MDONANHKAFI.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyShieldValueInfo)
		{
			num ^= JJOANOIFMOM.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyDynamicAttr)
		{
			num ^= DEFEOHOMJOD.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.RemoveDynamicAttr)
		{
			num ^= GFKFEPCFJFP.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.SupportSkillEnergyPb)
		{
			num ^= GFLKMOJLKKM.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ElementWeakUpgrade)
		{
			num ^= PHMMPOAPDGL.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.BulletWeakUpgrade)
		{
			num ^= FGGKIGOEOPP.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.AbilitySlotCharge)
		{
			num ^= BMIAHEKADNK.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ReplaceMainAbilityPb)
		{
			num ^= MCCLNBECJKI.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.AbilityAccumulateDamage)
		{
			num ^= FBBMANNIPBL.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.MagicFieldElementApply)
		{
			num ^= FDOKEFINAMA.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.MagicFieldElementRemove)
		{
			num ^= LKJDJPCIKOO.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.SupportSkillRangePb)
		{
			num ^= BLLOGKPIBHB.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyhObjectTypeSignPb)
		{
			num ^= DNAONALBNEC.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.AddSkillWeaponElementModifier)
		{
			num ^= ILBIDKLNMHA.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.RemoveSkillWeaponElementModifier)
		{
			num ^= HOCMGEHCNAI.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifiedFreezeWeaks)
		{
			num ^= FPMAAEDPPGO.GetHashCode();
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifiedSoulSkillLock)
		{
			num ^= OFBOLKHOJAA.GetHashCode();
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GCENHIFKCIF Clone()
	{
		return new GCENHIFKCIF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GCENHIFKCIF()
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GCENHIFKCIF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(MPMJEPPIOPJ, FAGMGGJEEDO.MPMJEPPIOPJ))
		{
			return false;
		}
		if (!object.Equals(AEFKIJPCDEE, FAGMGGJEEDO.AEFKIJPCDEE))
		{
			return false;
		}
		if (!object.Equals(IDMMNIAFBLD, FAGMGGJEEDO.IDMMNIAFBLD))
		{
			return false;
		}
		if (!object.Equals(GKKJGBMHKNO, FAGMGGJEEDO.GKKJGBMHKNO))
		{
			return false;
		}
		if (!object.Equals(CAFAFMICHCI, FAGMGGJEEDO.CAFAFMICHCI))
		{
			return false;
		}
		if (!object.Equals(LNBGFGNGJFI, FAGMGGJEEDO.LNBGFGNGJFI))
		{
			return false;
		}
		if (!object.Equals(CHNJIPKCIKE, FAGMGGJEEDO.CHNJIPKCIKE))
		{
			return false;
		}
		if (!object.Equals(NIMDNCEAHEO, FAGMGGJEEDO.NIMDNCEAHEO))
		{
			return false;
		}
		if (!object.Equals(PJAINHGMKCI, FAGMGGJEEDO.PJAINHGMKCI))
		{
			return false;
		}
		if (!object.Equals(EAAHNCGCNHL, FAGMGGJEEDO.EAAHNCGCNHL))
		{
			return false;
		}
		if (!object.Equals(GBELHABKKPP, FAGMGGJEEDO.GBELHABKKPP))
		{
			return false;
		}
		if (!object.Equals(HGFCILDKCEF, FAGMGGJEEDO.HGFCILDKCEF))
		{
			return false;
		}
		if (!object.Equals(KCAOHHJKLKJ, FAGMGGJEEDO.KCAOHHJKLKJ))
		{
			return false;
		}
		if (!object.Equals(DEFKHGNHKEL, FAGMGGJEEDO.DEFKHGNHKEL))
		{
			return false;
		}
		if (!object.Equals(DJNNIFIFPEO, FAGMGGJEEDO.DJNNIFIFPEO))
		{
			return false;
		}
		if (!object.Equals(BJJKAPJIHKH, FAGMGGJEEDO.BJJKAPJIHKH))
		{
			return false;
		}
		if (!object.Equals(LAMMCBHEJAI, FAGMGGJEEDO.LAMMCBHEJAI))
		{
			return false;
		}
		if (!object.Equals(FNKCNMMONCI, FAGMGGJEEDO.FNKCNMMONCI))
		{
			return false;
		}
		if (!object.Equals(BFKMHHDMBAA, FAGMGGJEEDO.BFKMHHDMBAA))
		{
			return false;
		}
		if (!object.Equals(GEBAMCGNJLG, FAGMGGJEEDO.GEBAMCGNJLG))
		{
			return false;
		}
		if (!object.Equals(EDLIOCMFPAN, FAGMGGJEEDO.EDLIOCMFPAN))
		{
			return false;
		}
		if (!object.Equals(PLDPIFHEHCL, FAGMGGJEEDO.PLDPIFHEHCL))
		{
			return false;
		}
		if (!object.Equals(HDHDEPKKGBF, FAGMGGJEEDO.HDHDEPKKGBF))
		{
			return false;
		}
		if (!object.Equals(CMIHGICMPHG, FAGMGGJEEDO.CMIHGICMPHG))
		{
			return false;
		}
		if (!object.Equals(CINHCGFEGEJ, FAGMGGJEEDO.CINHCGFEGEJ))
		{
			return false;
		}
		if (!object.Equals(GNGPGLNOPKE, FAGMGGJEEDO.GNGPGLNOPKE))
		{
			return false;
		}
		if (!object.Equals(MICOFEJBJJJ, FAGMGGJEEDO.MICOFEJBJJJ))
		{
			return false;
		}
		if (!object.Equals(DAJFPLCKBGP, FAGMGGJEEDO.DAJFPLCKBGP))
		{
			return false;
		}
		if (!object.Equals(EPILMNNGJLF, FAGMGGJEEDO.EPILMNNGJLF))
		{
			return false;
		}
		if (!object.Equals(NPEBCGMOLHB, FAGMGGJEEDO.NPEBCGMOLHB))
		{
			return false;
		}
		if (!object.Equals(EKEGLAHPHGB, FAGMGGJEEDO.EKEGLAHPHGB))
		{
			return false;
		}
		if (!object.Equals(PKCKOPFDILN, FAGMGGJEEDO.PKCKOPFDILN))
		{
			return false;
		}
		if (!object.Equals(MGENFCLAJHM, FAGMGGJEEDO.MGENFCLAJHM))
		{
			return false;
		}
		if (!object.Equals(FJPFDLKGNOA, FAGMGGJEEDO.FJPFDLKGNOA))
		{
			return false;
		}
		if (!object.Equals(LLKMDLBHLIO, FAGMGGJEEDO.LLKMDLBHLIO))
		{
			return false;
		}
		if (!object.Equals(MGAFHOLJMJN, FAGMGGJEEDO.MGAFHOLJMJN))
		{
			return false;
		}
		if (!object.Equals(BEHEOOGBBDC, FAGMGGJEEDO.BEHEOOGBBDC))
		{
			return false;
		}
		if (!object.Equals(IJAIICOKLIH, FAGMGGJEEDO.IJAIICOKLIH))
		{
			return false;
		}
		if (!object.Equals(DCLAJKEOCMC, FAGMGGJEEDO.DCLAJKEOCMC))
		{
			return false;
		}
		if (!object.Equals(GFPKKLILNPG, FAGMGGJEEDO.GFPKKLILNPG))
		{
			return false;
		}
		if (!object.Equals(DHBMJMFFEKP, FAGMGGJEEDO.DHBMJMFFEKP))
		{
			return false;
		}
		if (!object.Equals(KOECJDJELEH, FAGMGGJEEDO.KOECJDJELEH))
		{
			return false;
		}
		if (!object.Equals(FDAAEHDEEDP, FAGMGGJEEDO.FDAAEHDEEDP))
		{
			return false;
		}
		if (!object.Equals(DBCBHGDCMNN, FAGMGGJEEDO.DBCBHGDCMNN))
		{
			return false;
		}
		if (!object.Equals(KNMJJKFLIBO, FAGMGGJEEDO.KNMJJKFLIBO))
		{
			return false;
		}
		if (!object.Equals(LMMBDNFJJBN, FAGMGGJEEDO.LMMBDNFJJBN))
		{
			return false;
		}
		if (!object.Equals(IPJGEMPJICC, FAGMGGJEEDO.IPJGEMPJICC))
		{
			return false;
		}
		if (!object.Equals(FAEEIAKKKHH, FAGMGGJEEDO.FAEEIAKKKHH))
		{
			return false;
		}
		if (!object.Equals(EAEDGGCKMJA, FAGMGGJEEDO.EAEDGGCKMJA))
		{
			return false;
		}
		if (!object.Equals(BKBJJNAKAGO, FAGMGGJEEDO.BKBJJNAKAGO))
		{
			return false;
		}
		if (!object.Equals(HEMNKFBGNJH, FAGMGGJEEDO.HEMNKFBGNJH))
		{
			return false;
		}
		if (!object.Equals(EDEMBMFIBPG, FAGMGGJEEDO.EDEMBMFIBPG))
		{
			return false;
		}
		if (!object.Equals(JDHCCBBELIP, FAGMGGJEEDO.JDHCCBBELIP))
		{
			return false;
		}
		if (!object.Equals(FBJEEIIIOHC, FAGMGGJEEDO.FBJEEIIIOHC))
		{
			return false;
		}
		if (!object.Equals(MIHHJMAFNHC, FAGMGGJEEDO.MIHHJMAFNHC))
		{
			return false;
		}
		if (!object.Equals(MDONANHKAFI, FAGMGGJEEDO.MDONANHKAFI))
		{
			return false;
		}
		if (!object.Equals(JJOANOIFMOM, FAGMGGJEEDO.JJOANOIFMOM))
		{
			return false;
		}
		if (!object.Equals(DEFEOHOMJOD, FAGMGGJEEDO.DEFEOHOMJOD))
		{
			return false;
		}
		if (!object.Equals(GFKFEPCFJFP, FAGMGGJEEDO.GFKFEPCFJFP))
		{
			return false;
		}
		if (!object.Equals(GFLKMOJLKKM, FAGMGGJEEDO.GFLKMOJLKKM))
		{
			return false;
		}
		if (!object.Equals(PHMMPOAPDGL, FAGMGGJEEDO.PHMMPOAPDGL))
		{
			return false;
		}
		if (!object.Equals(FGGKIGOEOPP, FAGMGGJEEDO.FGGKIGOEOPP))
		{
			return false;
		}
		if (!object.Equals(BMIAHEKADNK, FAGMGGJEEDO.BMIAHEKADNK))
		{
			return false;
		}
		if (!object.Equals(MCCLNBECJKI, FAGMGGJEEDO.MCCLNBECJKI))
		{
			return false;
		}
		if (!object.Equals(FBBMANNIPBL, FAGMGGJEEDO.FBBMANNIPBL))
		{
			return false;
		}
		if (!object.Equals(FDOKEFINAMA, FAGMGGJEEDO.FDOKEFINAMA))
		{
			return false;
		}
		if (!object.Equals(LKJDJPCIKOO, FAGMGGJEEDO.LKJDJPCIKOO))
		{
			return false;
		}
		if (!object.Equals(BLLOGKPIBHB, FAGMGGJEEDO.BLLOGKPIBHB))
		{
			return false;
		}
		if (!object.Equals(DNAONALBNEC, FAGMGGJEEDO.DNAONALBNEC))
		{
			return false;
		}
		if (!object.Equals(ILBIDKLNMHA, FAGMGGJEEDO.ILBIDKLNMHA))
		{
			return false;
		}
		if (!object.Equals(HOCMGEHCNAI, FAGMGGJEEDO.HOCMGEHCNAI))
		{
			return false;
		}
		if (!object.Equals(FPMAAEDPPGO, FAGMGGJEEDO.FPMAAEDPPGO))
		{
			return false;
		}
		if (!object.Equals(OFBOLKHOJAA, FAGMGGJEEDO.OFBOLKHOJAA))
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
	public void DHMJIMGBMHD()
	{
		NFMKFPDAPIK = LOMKAGNKDEP.None;
		IFGEKNPHOLG = null;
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
		if (NFMKFPDAPIK == LOMKAGNKDEP.AddMagicField)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(CAFAFMICHCI);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyMagicField)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(LNBGFGNGJFI);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.RemoveMagicField)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(CHNJIPKCIKE);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.AddGridCover)
		{
			PIDKCNDGKEF.WriteRawTag(162, 1);
			PIDKCNDGKEF.WriteMessage(NIMDNCEAHEO);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.RemoveGridCover)
		{
			PIDKCNDGKEF.WriteRawTag(170, 1);
			PIDKCNDGKEF.WriteMessage(PJAINHGMKCI);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.SwitchCoverState)
		{
			PIDKCNDGKEF.WriteRawTag(178, 1);
			PIDKCNDGKEF.WriteMessage(EAAHNCGCNHL);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ShowCoverChangeWarning)
		{
			PIDKCNDGKEF.WriteRawTag(186, 1);
			PIDKCNDGKEF.WriteMessage(GBELHABKKPP);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.UpdateCoverChangeWarning)
		{
			PIDKCNDGKEF.WriteRawTag(194, 1);
			PIDKCNDGKEF.WriteMessage(HGFCILDKCEF);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.CoverDelayDestruction)
		{
			PIDKCNDGKEF.WriteRawTag(202, 1);
			PIDKCNDGKEF.WriteMessage(KCAOHHJKLKJ);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.CoverDestroyTimes)
		{
			PIDKCNDGKEF.WriteRawTag(210, 1);
			PIDKCNDGKEF.WriteMessage(DEFKHGNHKEL);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.CoverProtectInfo)
		{
			PIDKCNDGKEF.WriteRawTag(218, 1);
			PIDKCNDGKEF.WriteMessage(DJNNIFIFPEO);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyInteractionState)
		{
			PIDKCNDGKEF.WriteRawTag(242, 1);
			PIDKCNDGKEF.WriteMessage(BJJKAPJIHKH);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyInteractionBindTriggerActive)
		{
			PIDKCNDGKEF.WriteRawTag(250, 1);
			PIDKCNDGKEF.WriteMessage(LAMMCBHEJAI);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyInteractionBindTriggerTurnLock)
		{
			PIDKCNDGKEF.WriteRawTag(130, 2);
			PIDKCNDGKEF.WriteMessage(FNKCNMMONCI);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyInteractionVisible)
		{
			PIDKCNDGKEF.WriteRawTag(138, 2);
			PIDKCNDGKEF.WriteMessage(BFKMHHDMBAA);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.AddInteractionObject)
		{
			PIDKCNDGKEF.WriteRawTag(154, 2);
			PIDKCNDGKEF.WriteMessage(GEBAMCGNJLG);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.RemoveInteractionObject)
		{
			PIDKCNDGKEF.WriteRawTag(162, 2);
			PIDKCNDGKEF.WriteMessage(EDLIOCMFPAN);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.InteractionOperate)
		{
			PIDKCNDGKEF.WriteRawTag(170, 2);
			PIDKCNDGKEF.WriteMessage(PLDPIFHEHCL);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.StrongHoldInit)
		{
			PIDKCNDGKEF.WriteRawTag(146, 3);
			PIDKCNDGKEF.WriteMessage(HDHDEPKKGBF);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.StrongHoldVisibleChanged)
		{
			PIDKCNDGKEF.WriteRawTag(154, 3);
			PIDKCNDGKEF.WriteMessage(CMIHGICMPHG);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.StrongHoldStageSideChanged)
		{
			PIDKCNDGKEF.WriteRawTag(162, 3);
			PIDKCNDGKEF.WriteMessage(CINHCGFEGEJ);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.EnemyBorn)
		{
			PIDKCNDGKEF.WriteRawTag(162, 6);
			PIDKCNDGKEF.WriteMessage(GNGPGLNOPKE);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.PlayerRoleBorn)
		{
			PIDKCNDGKEF.WriteRawTag(170, 6);
			PIDKCNDGKEF.WriteMessage(MICOFEJBJJJ);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.AddMirageObject)
		{
			PIDKCNDGKEF.WriteRawTag(178, 6);
			PIDKCNDGKEF.WriteMessage(DAJFPLCKBGP);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.AddSummonedRole)
		{
			PIDKCNDGKEF.WriteRawTag(186, 6);
			PIDKCNDGKEF.WriteMessage(EPILMNNGJLF);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.Support)
		{
			PIDKCNDGKEF.WriteRawTag(194, 6);
			PIDKCNDGKEF.WriteMessage(NPEBCGMOLHB);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.BeSuppress)
		{
			PIDKCNDGKEF.WriteRawTag(194, 12);
			PIDKCNDGKEF.WriteMessage(EKEGLAHPHGB);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.BeSuppressOver)
		{
			PIDKCNDGKEF.WriteRawTag(202, 12);
			PIDKCNDGKEF.WriteMessage(PKCKOPFDILN);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.AddBuff)
		{
			PIDKCNDGKEF.WriteRawTag(210, 12);
			PIDKCNDGKEF.WriteMessage(MGENFCLAJHM);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyBuff)
		{
			PIDKCNDGKEF.WriteRawTag(218, 12);
			PIDKCNDGKEF.WriteMessage(FJPFDLKGNOA);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.RemoveBuff)
		{
			PIDKCNDGKEF.WriteRawTag(226, 12);
			PIDKCNDGKEF.WriteMessage(LLKMDLBHLIO);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyProperty)
		{
			PIDKCNDGKEF.WriteRawTag(234, 12);
			PIDKCNDGKEF.WriteMessage(MGAFHOLJMJN);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifySkillCD)
		{
			PIDKCNDGKEF.WriteRawTag(242, 12);
			PIDKCNDGKEF.WriteMessage(BEHEOOGBBDC);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.EntityChange)
		{
			PIDKCNDGKEF.WriteRawTag(250, 12);
			PIDKCNDGKEF.WriteMessage(IJAIICOKLIH);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.Rotate)
		{
			PIDKCNDGKEF.WriteRawTag(130, 13);
			PIDKCNDGKEF.WriteMessage(DCLAJKEOCMC);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyWeakWeaponTag)
		{
			PIDKCNDGKEF.WriteRawTag(138, 13);
			PIDKCNDGKEF.WriteMessage(GFPKKLILNPG);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.Dead)
		{
			PIDKCNDGKEF.WriteRawTag(146, 13);
			PIDKCNDGKEF.WriteMessage(DHBMJMFFEKP);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ExtraAction)
		{
			PIDKCNDGKEF.WriteRawTag(154, 13);
			PIDKCNDGKEF.WriteMessage(KOECJDJELEH);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifySkillForbidden)
		{
			PIDKCNDGKEF.WriteRawTag(162, 13);
			PIDKCNDGKEF.WriteMessage(FDAAEHDEEDP);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyState)
		{
			PIDKCNDGKEF.WriteRawTag(170, 13);
			PIDKCNDGKEF.WriteMessage(DBCBHGDCMNN);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.RoleGridChanged)
		{
			PIDKCNDGKEF.WriteRawTag(186, 13);
			PIDKCNDGKEF.WriteMessage(KNMJJKFLIBO);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.RoleStageSideChanged)
		{
			PIDKCNDGKEF.WriteRawTag(210, 13);
			PIDKCNDGKEF.WriteMessage(LMMBDNFJJBN);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.TriggerBuff)
		{
			PIDKCNDGKEF.WriteRawTag(218, 13);
			PIDKCNDGKEF.WriteMessage(IPJGEMPJICC);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.AddSkillElementModifier)
		{
			PIDKCNDGKEF.WriteRawTag(226, 13);
			PIDKCNDGKEF.WriteMessage(FAEEIAKKKHH);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.RemoveSkillElementModifier)
		{
			PIDKCNDGKEF.WriteRawTag(234, 13);
			PIDKCNDGKEF.WriteMessage(EAEDGGCKMJA);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyOperateState)
		{
			PIDKCNDGKEF.WriteRawTag(242, 13);
			PIDKCNDGKEF.WriteMessage(BKBJJNAKAGO);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.AddSkillRangeModifier)
		{
			PIDKCNDGKEF.WriteRawTag(250, 13);
			PIDKCNDGKEF.WriteMessage(HEMNKFBGNJH);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.RemoveSkillRangeModifier)
		{
			PIDKCNDGKEF.WriteRawTag(130, 14);
			PIDKCNDGKEF.WriteMessage(EDEMBMFIBPG);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.AddSkillPotentialModifier)
		{
			PIDKCNDGKEF.WriteRawTag(138, 14);
			PIDKCNDGKEF.WriteMessage(JDHCCBBELIP);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.RemoveSkillPotentialModifier)
		{
			PIDKCNDGKEF.WriteRawTag(146, 14);
			PIDKCNDGKEF.WriteMessage(FBJEEIIIOHC);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.SummonedRoleModifier)
		{
			PIDKCNDGKEF.WriteRawTag(154, 14);
			PIDKCNDGKEF.WriteMessage(MIHHJMAFNHC);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.AppearRoleInfo)
		{
			PIDKCNDGKEF.WriteRawTag(162, 14);
			PIDKCNDGKEF.WriteMessage(MDONANHKAFI);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyShieldValueInfo)
		{
			PIDKCNDGKEF.WriteRawTag(170, 14);
			PIDKCNDGKEF.WriteMessage(JJOANOIFMOM);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyDynamicAttr)
		{
			PIDKCNDGKEF.WriteRawTag(178, 14);
			PIDKCNDGKEF.WriteMessage(DEFEOHOMJOD);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.RemoveDynamicAttr)
		{
			PIDKCNDGKEF.WriteRawTag(186, 14);
			PIDKCNDGKEF.WriteMessage(GFKFEPCFJFP);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.SupportSkillEnergyPb)
		{
			PIDKCNDGKEF.WriteRawTag(194, 14);
			PIDKCNDGKEF.WriteMessage(GFLKMOJLKKM);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ElementWeakUpgrade)
		{
			PIDKCNDGKEF.WriteRawTag(202, 14);
			PIDKCNDGKEF.WriteMessage(PHMMPOAPDGL);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.BulletWeakUpgrade)
		{
			PIDKCNDGKEF.WriteRawTag(210, 14);
			PIDKCNDGKEF.WriteMessage(FGGKIGOEOPP);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.AbilitySlotCharge)
		{
			PIDKCNDGKEF.WriteRawTag(218, 14);
			PIDKCNDGKEF.WriteMessage(BMIAHEKADNK);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ReplaceMainAbilityPb)
		{
			PIDKCNDGKEF.WriteRawTag(226, 14);
			PIDKCNDGKEF.WriteMessage(MCCLNBECJKI);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.AbilityAccumulateDamage)
		{
			PIDKCNDGKEF.WriteRawTag(234, 14);
			PIDKCNDGKEF.WriteMessage(FBBMANNIPBL);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.MagicFieldElementApply)
		{
			PIDKCNDGKEF.WriteRawTag(242, 14);
			PIDKCNDGKEF.WriteMessage(FDOKEFINAMA);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.MagicFieldElementRemove)
		{
			PIDKCNDGKEF.WriteRawTag(250, 14);
			PIDKCNDGKEF.WriteMessage(LKJDJPCIKOO);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.SupportSkillRangePb)
		{
			PIDKCNDGKEF.WriteRawTag(130, 15);
			PIDKCNDGKEF.WriteMessage(BLLOGKPIBHB);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifyhObjectTypeSignPb)
		{
			PIDKCNDGKEF.WriteRawTag(138, 15);
			PIDKCNDGKEF.WriteMessage(DNAONALBNEC);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.AddSkillWeaponElementModifier)
		{
			PIDKCNDGKEF.WriteRawTag(146, 15);
			PIDKCNDGKEF.WriteMessage(ILBIDKLNMHA);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.RemoveSkillWeaponElementModifier)
		{
			PIDKCNDGKEF.WriteRawTag(154, 15);
			PIDKCNDGKEF.WriteMessage(HOCMGEHCNAI);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifiedFreezeWeaks)
		{
			PIDKCNDGKEF.WriteRawTag(162, 15);
			PIDKCNDGKEF.WriteMessage(FPMAAEDPPGO);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.ModifiedSoulSkillLock)
		{
			PIDKCNDGKEF.WriteRawTag(170, 15);
			PIDKCNDGKEF.WriteMessage(OFBOLKHOJAA);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.SwitchGridHeight)
		{
			PIDKCNDGKEF.WriteRawTag(226, 18);
			PIDKCNDGKEF.WriteMessage(MPMJEPPIOPJ);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.WeatherChange)
		{
			PIDKCNDGKEF.WriteRawTag(234, 18);
			PIDKCNDGKEF.WriteMessage(AEFKIJPCDEE);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.EnergyAdjustment)
		{
			PIDKCNDGKEF.WriteRawTag(242, 18);
			PIDKCNDGKEF.WriteMessage(IDMMNIAFBLD);
		}
		if (NFMKFPDAPIK == LOMKAGNKDEP.GridStateChange)
		{
			PIDKCNDGKEF.WriteRawTag(250, 18);
			PIDKCNDGKEF.WriteMessage(GKKJGBMHKNO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
