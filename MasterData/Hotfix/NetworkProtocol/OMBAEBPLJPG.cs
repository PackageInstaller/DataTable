using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OMBAEBPLJPG : IMessage<OMBAEBPLJPG>, IMessage, IEquatable<OMBAEBPLJPG>, IDeepCloneable<OMBAEBPLJPG>, IBufferMessage
{
	public enum BPLPGODEKHO
	{
		None = 0,
		PlayerBasic = 1,
		PlayerUpdate = 2,
		PlayerBag = 3,
		PlayerEquip = 4,
		PlayerActionBar = 5,
		PlayerProps = 6,
		RemoveElemIds = 7,
		TotalMonsters = 8,
		TotalInteractionObjects = 9,
		Weapon = 10,
		MonsterProps = 11,
		GunProps = 12,
		ChangeLeader = 13,
		QuestUpdate = 14,
		WeaponMods = 15,
		Bullet = 16,
		PlayerBuffsUpdate = 17,
		PlayerBuffsRemove = 18,
		PlayerExpUpdate = 19,
		DayTime = 20,
		ElemUpdate = 22,
		WeatherId = 23,
		PlayerPos = 24,
		ExploreElemCountUpdate = 25,
		FullMapAoiEnd = 26,
		TotalNpcs = 27,
		QuestTargetEffectUpdate = 29,
		DialogUpdate = 31,
		NewGunUpdate = 32,
		TalentInfo = 33,
		Reward = 34,
		NpcUpdate = 35,
		GunUpdate = 36,
		DailyReset = 37,
		SpEventUpdate = 38,
		DarkovTeleport = 39,
		MonsterBuffsUpdate = 40,
		MonsterBuffsRemove = 41,
		TotalPoi = 42,
		PoiSync = 43,
		FreezeTime = 44,
		FreezeTimeStoppedMs = 45,
		PlayerPositionChange = 46,
		LotteryDrop = 47,
		StoreTimeFresh = 48,
		TimeFreezeTotalFrames = 49,
		InteractionUpdate = 50,
		TimeFreezeState = 51,
		RebornInfo = 52,
		QuestRemove = 53
	}

	private static readonly MessageParser<OMBAEBPLJPG> MMNJJHHIGGP = new MessageParser<OMBAEBPLJPG>(() => new OMBAEBPLJPG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DGBFPNCDIDG = 1;

	public const int JBHBMGCJLDD = 2;

	public const int ONKENEFAHHE = 3;

	public const int DJCOHCIFPLD = 4;

	public const int EEANBAGFPGB = 5;

	public const int EDJBIGNIGAG = 6;

	public const int AJJHOLHHAOD = 7;

	public const int IOLLAAEPAMH = 8;

	public const int JKHGJONBHBB = 9;

	public const int AIKNDDGBIDL = 10;

	public const int GBKODGKMDON = 11;

	public const int IOLMJNMJCAE = 12;

	public const int OBIFIEEOHJB = 13;

	public const int EMACBNFNBHG = 14;

	public const int KHNKGAIBBEF = 15;

	public const int FFDGBFNLDNE = 16;

	public const int HIDNGIHJDIN = 17;

	public const int ABEKEMGNHPG = 18;

	public const int JDBBKPAGDMF = 19;

	public const int KDDKNEGNFMP = 20;

	public const int GPHILELFOPJ = 22;

	public const int BADHNPBLCED = 23;

	public const int JFJFJPEACHH = 24;

	public const int IACNGEBMCKE = 25;

	public const int LGGPKNCAKON = 26;

	public const int CIBEICCDCCD = 27;

	public const int GEJNMCDHABD = 29;

	public const int BKILPOMNLIB = 31;

	public const int HHIDCIOPGGN = 32;

	public const int KHAFFFDIKLE = 33;

	public const int KDNDIOKOEIB = 34;

	public const int CLPFBHLNMKJ = 35;

	public const int LBFHMDFCBFH = 36;

	public const int OAALODPHIKP = 37;

	public const int CKOIIKNPLOB = 38;

	public const int DMLNLAJPDIK = 39;

	public const int MJGBNCBOLDA = 40;

	public const int EGGENBPEGMK = 41;

	public const int MJPEJIGEBLN = 42;

	public const int DCKNNCCDKIM = 43;

	public const int LAPKNCJNLMA = 44;

	public const int PKFOIAEDCHJ = 45;

	public const int OHAKAOHMOIB = 46;

	public const int KGPCHGCHNHO = 47;

	public const int AODJAJLJADM = 48;

	public const int GNKFECBMDGM = 49;

	public const int ENEIEBGLEJG = 50;

	public const int EALJIALEDAH = 51;

	public const int MPLOLNDDFOK = 52;

	public const int LKPOADKOADM = 53;

	private object ADCPJPLDBEE;

	private BPLPGODEKHO FMJKOJJGBMA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OMBAEBPLJPG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IEFBGMEDGMD HNHIIALKKMJ
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.PlayerBasic)
			{
				return null;
			}
			return (IEFBGMEDGMD)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.PlayerBasic : BPLPGODEKHO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EKIIFHODGKH HDPGLONBBOK
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.PlayerUpdate)
			{
				return null;
			}
			return (EKIIFHODGKH)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.PlayerUpdate : BPLPGODEKHO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IAEGFDDPPGP OGEEDJOICFN
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.PlayerBag)
			{
				return null;
			}
			return (IAEGFDDPPGP)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.PlayerBag : BPLPGODEKHO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KPFLDDNKGMF GNNJINIPMOH
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.PlayerEquip)
			{
				return null;
			}
			return (KPFLDDNKGMF)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.PlayerEquip : BPLPGODEKHO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BHCJLNODLPP BPHMAKKGJMK
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.PlayerActionBar)
			{
				return null;
			}
			return (BHCJLNODLPP)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.PlayerActionBar : BPLPGODEKHO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LABNGFGKDCC NPDLAAPLPNJ
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.PlayerProps)
			{
				return null;
			}
			return (LABNGFGKDCC)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.PlayerProps : BPLPGODEKHO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM JBHJOJIKJHI
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.RemoveElemIds)
			{
				return null;
			}
			return (JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.RemoveElemIds : BPLPGODEKHO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JODOAFIJDNH HMBPEJCKNME
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.TotalMonsters)
			{
				return null;
			}
			return (JODOAFIJDNH)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.TotalMonsters : BPLPGODEKHO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MJPOMGNBOHN POCIMBGBDBD
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.TotalInteractionObjects)
			{
				return null;
			}
			return (MJPOMGNBOHN)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.TotalInteractionObjects : BPLPGODEKHO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MMGAKHLNOCD HHCCPINIOMA
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.Weapon)
			{
				return null;
			}
			return (MMGAKHLNOCD)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.Weapon : BPLPGODEKHO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LDDLNEKIENA FGHDJLFPGJI
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.MonsterProps)
			{
				return null;
			}
			return (LDDLNEKIENA)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.MonsterProps : BPLPGODEKHO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EGMMMMEOFLE HOEKPGLKHHC
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.GunProps)
			{
				return null;
			}
			return (EGMMMMEOFLE)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.GunProps : BPLPGODEKHO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FOILFIGDNKA
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.ChangeLeader)
			{
				return 0u;
			}
			return (uint)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = BPLPGODEKHO.ChangeLeader;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EHLNLGMDLCK KKONIEAEAFC
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.QuestUpdate)
			{
				return null;
			}
			return (EHLNLGMDLCK)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.QuestUpdate : BPLPGODEKHO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BPMEIGEDOFM PPBLDKLONID
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.WeaponMods)
			{
				return null;
			}
			return (BPMEIGEDOFM)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.WeaponMods : BPLPGODEKHO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JDHFLKIAHGD OKPIFHHGFAN
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.Bullet)
			{
				return null;
			}
			return (JDHFLKIAHGD)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.Bullet : BPLPGODEKHO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MEJIDMNBFLE MBKHJKIDBNG
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.PlayerBuffsUpdate)
			{
				return null;
			}
			return (MEJIDMNBFLE)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.PlayerBuffsUpdate : BPLPGODEKHO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM KEFAJNIJOCG
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.PlayerBuffsRemove)
			{
				return null;
			}
			return (JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.PlayerBuffsRemove : BPLPGODEKHO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM DLGAOCMKHIO
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.PlayerExpUpdate)
			{
				return null;
			}
			return (JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.PlayerExpUpdate : BPLPGODEKHO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM JFCNPLLLMMM
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.DayTime)
			{
				return null;
			}
			return (JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.DayTime : BPLPGODEKHO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KMICEMIHCAG GEODKHJCOEB
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.ElemUpdate)
			{
				return null;
			}
			return (KMICEMIHCAG)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.ElemUpdate : BPLPGODEKHO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM KCLNHFELMPA
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.WeatherId)
			{
				return null;
			}
			return (JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.WeatherId : BPLPGODEKHO.None);
		}
	}

	[Obsolete]
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BNDOBNBJFBP OGHCMIFANDI
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.PlayerPos)
			{
				return null;
			}
			return (BNDOBNBJFBP)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.PlayerPos : BPLPGODEKHO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KJDMEKNLCDA MNHOFMIKLMI
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.ExploreElemCountUpdate)
			{
				return null;
			}
			return (KJDMEKNLCDA)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.ExploreElemCountUpdate : BPLPGODEKHO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool JEJFOLKOFOI
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.FullMapAoiEnd)
			{
				return false;
			}
			return (bool)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = BPLPGODEKHO.FullMapAoiEnd;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BODIAKHGHHC KCMHGMAILNG
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.TotalNpcs)
			{
				return null;
			}
			return (BODIAKHGHHC)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.TotalNpcs : BPLPGODEKHO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM NELCNPNKMOH
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.QuestTargetEffectUpdate)
			{
				return null;
			}
			return (JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.QuestTargetEffectUpdate : BPLPGODEKHO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OIIGHEGBGJL LCGFDGLGDEL
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.DialogUpdate)
			{
				return null;
			}
			return (OIIGHEGBGJL)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.DialogUpdate : BPLPGODEKHO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GLHJJIHKCFG LGMKEPOPHJP
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.NewGunUpdate)
			{
				return null;
			}
			return (GLHJJIHKCFG)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.NewGunUpdate : BPLPGODEKHO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HNLMDCFIFOG CEFEFBPFNEF
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.TalentInfo)
			{
				return null;
			}
			return (HNLMDCFIFOG)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.TalentInfo : BPLPGODEKHO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KAPAEOHGOBA NLDIEBOKMDP
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.Reward)
			{
				return null;
			}
			return (KAPAEOHGOBA)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.Reward : BPLPGODEKHO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LHCJKDJHBAK.OHJFOBBOGBH.ECGHBMLPMBO FILJOJHILOM
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.NpcUpdate)
			{
				return null;
			}
			return (LHCJKDJHBAK.OHJFOBBOGBH.ECGHBMLPMBO)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.NpcUpdate : BPLPGODEKHO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GLHJJIHKCFG.CEFLHKFIHKG.KLENPDGGFEO LEFJEEBIIHG
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.GunUpdate)
			{
				return null;
			}
			return (GLHJJIHKCFG.CEFLHKFIHKG.KLENPDGGFEO)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.GunUpdate : BPLPGODEKHO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool GDHOEJFAIDL
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.DailyReset)
			{
				return false;
			}
			return (bool)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = BPLPGODEKHO.DailyReset;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM KCAFHGDADMG
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.SpEventUpdate)
			{
				return null;
			}
			return (JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.SpEventUpdate : BPLPGODEKHO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DOCGDIFBBNK CCCJDKCEBEK
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.DarkovTeleport)
			{
				return null;
			}
			return (DOCGDIFBBNK)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.DarkovTeleport : BPLPGODEKHO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MEJIDMNBFLE FEFFIBAAMBD
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.MonsterBuffsUpdate)
			{
				return null;
			}
			return (MEJIDMNBFLE)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.MonsterBuffsUpdate : BPLPGODEKHO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM GEMIOMCHDCF
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.MonsterBuffsRemove)
			{
				return null;
			}
			return (JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.MonsterBuffsRemove : BPLPGODEKHO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MLCOLGDENJI AFGDHECMHHH
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.TotalPoi)
			{
				return null;
			}
			return (MLCOLGDENJI)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.TotalPoi : BPLPGODEKHO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KFAOLLJDPMP.DPPDHGNAPIL.LECAJFCCOIN FCEFCECNGKH
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.PoiSync)
			{
				return null;
			}
			return (KFAOLLJDPMP.DPPDHGNAPIL.LECAJFCCOIN)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.PoiSync : BPLPGODEKHO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM PAEPOGDODLD
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.FreezeTime)
			{
				return null;
			}
			return (JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.FreezeTime : BPLPGODEKHO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BGJHMCOKDBD
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.FreezeTimeStoppedMs)
			{
				return 0u;
			}
			return (uint)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = BPLPGODEKHO.FreezeTimeStoppedMs;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MPNHJMNFAHM GDCJCCBNPEO
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.PlayerPositionChange)
			{
				return null;
			}
			return (MPNHJMNFAHM)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.PlayerPositionChange : BPLPGODEKHO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GFBMOEAPICE EELOAIHMKKI
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.LotteryDrop)
			{
				return null;
			}
			return (GFBMOEAPICE)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.LotteryDrop : BPLPGODEKHO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OIMEJMGKMHF DECEDDDPLJD
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.StoreTimeFresh)
			{
				return null;
			}
			return (OIMEJMGKMHF)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.StoreTimeFresh : BPLPGODEKHO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MPKNMPAPMMA
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.TimeFreezeTotalFrames)
			{
				return 0u;
			}
			return (uint)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = BPLPGODEKHO.TimeFreezeTotalFrames;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BDFDGNJJJBG.INNKMNOCCNN.KFECMJIAFDP GHLFDEOCDDD
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.InteractionUpdate)
			{
				return null;
			}
			return (BDFDGNJJJBG.INNKMNOCCNN.KFECMJIAFDP)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.InteractionUpdate : BPLPGODEKHO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PFOODPKBKHJ CGPMOIILFHL
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.TimeFreezeState)
			{
				return null;
			}
			return (PFOODPKBKHJ)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.TimeFreezeState : BPLPGODEKHO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GKICMKMACPG MDAMFOAPOHL
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.RebornInfo)
			{
				return null;
			}
			return (GKICMKMACPG)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.RebornInfo : BPLPGODEKHO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EHLNLGMDLCK MPPNPBHAIMF
	{
		get
		{
			if (FMJKOJJGBMA != BPLPGODEKHO.QuestRemove)
			{
				return null;
			}
			return (EHLNLGMDLCK)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BPLPGODEKHO.QuestRemove : BPLPGODEKHO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BPLPGODEKHO OCBKOKIHDOB => FMJKOJJGBMA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OMBAEBPLJPG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FMJKOJJGBMA == BPLPGODEKHO.PlayerBasic)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(HNHIIALKKMJ);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.PlayerUpdate)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(HDPGLONBBOK);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.PlayerBag)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(OGEEDJOICFN);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.PlayerEquip)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(GNNJINIPMOH);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.PlayerActionBar)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(BPHMAKKGJMK);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.PlayerProps)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(NPDLAAPLPNJ);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.RemoveElemIds)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(JBHJOJIKJHI);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.TotalMonsters)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(HMBPEJCKNME);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.TotalInteractionObjects)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(POCIMBGBDBD);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.Weapon)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(HHCCPINIOMA);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.MonsterProps)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(FGHDJLFPGJI);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.GunProps)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(HOEKPGLKHHC);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.ChangeLeader)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(FOILFIGDNKA);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.QuestUpdate)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteMessage(KKONIEAEAFC);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.WeaponMods)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteMessage(PPBLDKLONID);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.Bullet)
		{
			PIDKCNDGKEF.WriteRawTag(130, 1);
			PIDKCNDGKEF.WriteMessage(OKPIFHHGFAN);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.PlayerBuffsUpdate)
		{
			PIDKCNDGKEF.WriteRawTag(138, 1);
			PIDKCNDGKEF.WriteMessage(MBKHJKIDBNG);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.PlayerBuffsRemove)
		{
			PIDKCNDGKEF.WriteRawTag(146, 1);
			PIDKCNDGKEF.WriteMessage(KEFAJNIJOCG);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.PlayerExpUpdate)
		{
			PIDKCNDGKEF.WriteRawTag(154, 1);
			PIDKCNDGKEF.WriteMessage(DLGAOCMKHIO);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.DayTime)
		{
			PIDKCNDGKEF.WriteRawTag(162, 1);
			PIDKCNDGKEF.WriteMessage(JFCNPLLLMMM);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.ElemUpdate)
		{
			PIDKCNDGKEF.WriteRawTag(178, 1);
			PIDKCNDGKEF.WriteMessage(GEODKHJCOEB);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.WeatherId)
		{
			PIDKCNDGKEF.WriteRawTag(186, 1);
			PIDKCNDGKEF.WriteMessage(KCLNHFELMPA);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.PlayerPos)
		{
			PIDKCNDGKEF.WriteRawTag(194, 1);
			PIDKCNDGKEF.WriteMessage(OGHCMIFANDI);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.ExploreElemCountUpdate)
		{
			PIDKCNDGKEF.WriteRawTag(202, 1);
			PIDKCNDGKEF.WriteMessage(MNHOFMIKLMI);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.FullMapAoiEnd)
		{
			PIDKCNDGKEF.WriteRawTag(208, 1);
			PIDKCNDGKEF.WriteBool(JEJFOLKOFOI);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.TotalNpcs)
		{
			PIDKCNDGKEF.WriteRawTag(218, 1);
			PIDKCNDGKEF.WriteMessage(KCMHGMAILNG);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.QuestTargetEffectUpdate)
		{
			PIDKCNDGKEF.WriteRawTag(234, 1);
			PIDKCNDGKEF.WriteMessage(NELCNPNKMOH);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.DialogUpdate)
		{
			PIDKCNDGKEF.WriteRawTag(250, 1);
			PIDKCNDGKEF.WriteMessage(LCGFDGLGDEL);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.NewGunUpdate)
		{
			PIDKCNDGKEF.WriteRawTag(130, 2);
			PIDKCNDGKEF.WriteMessage(LGMKEPOPHJP);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.TalentInfo)
		{
			PIDKCNDGKEF.WriteRawTag(138, 2);
			PIDKCNDGKEF.WriteMessage(CEFEFBPFNEF);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.Reward)
		{
			PIDKCNDGKEF.WriteRawTag(146, 2);
			PIDKCNDGKEF.WriteMessage(NLDIEBOKMDP);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.NpcUpdate)
		{
			PIDKCNDGKEF.WriteRawTag(154, 2);
			PIDKCNDGKEF.WriteMessage(FILJOJHILOM);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.GunUpdate)
		{
			PIDKCNDGKEF.WriteRawTag(162, 2);
			PIDKCNDGKEF.WriteMessage(LEFJEEBIIHG);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.DailyReset)
		{
			PIDKCNDGKEF.WriteRawTag(168, 2);
			PIDKCNDGKEF.WriteBool(GDHOEJFAIDL);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.SpEventUpdate)
		{
			PIDKCNDGKEF.WriteRawTag(178, 2);
			PIDKCNDGKEF.WriteMessage(KCAFHGDADMG);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.DarkovTeleport)
		{
			PIDKCNDGKEF.WriteRawTag(186, 2);
			PIDKCNDGKEF.WriteMessage(CCCJDKCEBEK);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.MonsterBuffsUpdate)
		{
			PIDKCNDGKEF.WriteRawTag(194, 2);
			PIDKCNDGKEF.WriteMessage(FEFFIBAAMBD);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.MonsterBuffsRemove)
		{
			PIDKCNDGKEF.WriteRawTag(202, 2);
			PIDKCNDGKEF.WriteMessage(GEMIOMCHDCF);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.TotalPoi)
		{
			PIDKCNDGKEF.WriteRawTag(210, 2);
			PIDKCNDGKEF.WriteMessage(AFGDHECMHHH);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.PoiSync)
		{
			PIDKCNDGKEF.WriteRawTag(218, 2);
			PIDKCNDGKEF.WriteMessage(FCEFCECNGKH);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.FreezeTime)
		{
			PIDKCNDGKEF.WriteRawTag(226, 2);
			PIDKCNDGKEF.WriteMessage(PAEPOGDODLD);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.FreezeTimeStoppedMs)
		{
			PIDKCNDGKEF.WriteRawTag(232, 2);
			PIDKCNDGKEF.WriteUInt32(BGJHMCOKDBD);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.PlayerPositionChange)
		{
			PIDKCNDGKEF.WriteRawTag(242, 2);
			PIDKCNDGKEF.WriteMessage(GDCJCCBNPEO);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.LotteryDrop)
		{
			PIDKCNDGKEF.WriteRawTag(250, 2);
			PIDKCNDGKEF.WriteMessage(EELOAIHMKKI);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.StoreTimeFresh)
		{
			PIDKCNDGKEF.WriteRawTag(130, 3);
			PIDKCNDGKEF.WriteMessage(DECEDDDPLJD);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.TimeFreezeTotalFrames)
		{
			PIDKCNDGKEF.WriteRawTag(136, 3);
			PIDKCNDGKEF.WriteUInt32(MPKNMPAPMMA);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.InteractionUpdate)
		{
			PIDKCNDGKEF.WriteRawTag(146, 3);
			PIDKCNDGKEF.WriteMessage(GHLFDEOCDDD);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.TimeFreezeState)
		{
			PIDKCNDGKEF.WriteRawTag(154, 3);
			PIDKCNDGKEF.WriteMessage(CGPMOIILFHL);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.RebornInfo)
		{
			PIDKCNDGKEF.WriteRawTag(162, 3);
			PIDKCNDGKEF.WriteMessage(MDAMFOAPOHL);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.QuestRemove)
		{
			PIDKCNDGKEF.WriteRawTag(170, 3);
			PIDKCNDGKEF.WriteMessage(MPPNPBHAIMF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FMJKOJJGBMA == BPLPGODEKHO.PlayerBasic)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HNHIIALKKMJ);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.PlayerUpdate)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HDPGLONBBOK);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.PlayerBag)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OGEEDJOICFN);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.PlayerEquip)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GNNJINIPMOH);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.PlayerActionBar)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BPHMAKKGJMK);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.PlayerProps)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NPDLAAPLPNJ);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.RemoveElemIds)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JBHJOJIKJHI);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.TotalMonsters)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HMBPEJCKNME);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.TotalInteractionObjects)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(POCIMBGBDBD);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.Weapon)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HHCCPINIOMA);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.MonsterProps)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FGHDJLFPGJI);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.GunProps)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HOEKPGLKHHC);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.ChangeLeader)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FOILFIGDNKA);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.QuestUpdate)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KKONIEAEAFC);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.WeaponMods)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PPBLDKLONID);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.Bullet)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(OKPIFHHGFAN);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.PlayerBuffsUpdate)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MBKHJKIDBNG);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.PlayerBuffsRemove)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KEFAJNIJOCG);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.PlayerExpUpdate)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DLGAOCMKHIO);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.DayTime)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JFCNPLLLMMM);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.ElemUpdate)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GEODKHJCOEB);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.WeatherId)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KCLNHFELMPA);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.PlayerPos)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(OGHCMIFANDI);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.ExploreElemCountUpdate)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MNHOFMIKLMI);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.FullMapAoiEnd)
		{
			num += 3;
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.TotalNpcs)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KCMHGMAILNG);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.QuestTargetEffectUpdate)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NELCNPNKMOH);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.DialogUpdate)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(LCGFDGLGDEL);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.NewGunUpdate)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(LGMKEPOPHJP);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.TalentInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CEFEFBPFNEF);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.Reward)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NLDIEBOKMDP);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.NpcUpdate)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FILJOJHILOM);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.GunUpdate)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(LEFJEEBIIHG);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.DailyReset)
		{
			num += 3;
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.SpEventUpdate)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KCAFHGDADMG);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.DarkovTeleport)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CCCJDKCEBEK);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.MonsterBuffsUpdate)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FEFFIBAAMBD);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.MonsterBuffsRemove)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GEMIOMCHDCF);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.TotalPoi)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(AFGDHECMHHH);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.PoiSync)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FCEFCECNGKH);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.FreezeTime)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PAEPOGDODLD);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.FreezeTimeStoppedMs)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(BGJHMCOKDBD);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.PlayerPositionChange)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GDCJCCBNPEO);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.LotteryDrop)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EELOAIHMKKI);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.StoreTimeFresh)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DECEDDDPLJD);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.TimeFreezeTotalFrames)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(MPKNMPAPMMA);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.InteractionUpdate)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GHLFDEOCDDD);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.TimeFreezeState)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CGPMOIILFHL);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.RebornInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MDAMFOAPOHL);
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.QuestRemove)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MPPNPBHAIMF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
	public void IDIJPEEMDAB()
	{
		FMJKOJJGBMA = BPLPGODEKHO.None;
		ADCPJPLDBEE = null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(OMBAEBPLJPG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		switch (FAGMGGJEEDO.OCBKOKIHDOB)
		{
		case BPLPGODEKHO.PlayerBasic:
			if (HNHIIALKKMJ == null)
			{
				HNHIIALKKMJ = new IEFBGMEDGMD();
			}
			HNHIIALKKMJ.MergeFrom(FAGMGGJEEDO.HNHIIALKKMJ);
			break;
		case BPLPGODEKHO.PlayerUpdate:
			if (HDPGLONBBOK == null)
			{
				HDPGLONBBOK = new EKIIFHODGKH();
			}
			HDPGLONBBOK.MergeFrom(FAGMGGJEEDO.HDPGLONBBOK);
			break;
		case BPLPGODEKHO.PlayerBag:
			if (OGEEDJOICFN == null)
			{
				OGEEDJOICFN = new IAEGFDDPPGP();
			}
			OGEEDJOICFN.MergeFrom(FAGMGGJEEDO.OGEEDJOICFN);
			break;
		case BPLPGODEKHO.PlayerEquip:
			if (GNNJINIPMOH == null)
			{
				GNNJINIPMOH = new KPFLDDNKGMF();
			}
			GNNJINIPMOH.MergeFrom(FAGMGGJEEDO.GNNJINIPMOH);
			break;
		case BPLPGODEKHO.PlayerActionBar:
			if (BPHMAKKGJMK == null)
			{
				BPHMAKKGJMK = new BHCJLNODLPP();
			}
			BPHMAKKGJMK.MergeFrom(FAGMGGJEEDO.BPHMAKKGJMK);
			break;
		case BPLPGODEKHO.PlayerProps:
			if (NPDLAAPLPNJ == null)
			{
				NPDLAAPLPNJ = new LABNGFGKDCC();
			}
			NPDLAAPLPNJ.MergeFrom(FAGMGGJEEDO.NPDLAAPLPNJ);
			break;
		case BPLPGODEKHO.RemoveElemIds:
			if (JBHJOJIKJHI == null)
			{
				JBHJOJIKJHI = new JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM();
			}
			JBHJOJIKJHI.MergeFrom(FAGMGGJEEDO.JBHJOJIKJHI);
			break;
		case BPLPGODEKHO.TotalMonsters:
			if (HMBPEJCKNME == null)
			{
				HMBPEJCKNME = new JODOAFIJDNH();
			}
			HMBPEJCKNME.MergeFrom(FAGMGGJEEDO.HMBPEJCKNME);
			break;
		case BPLPGODEKHO.TotalInteractionObjects:
			if (POCIMBGBDBD == null)
			{
				POCIMBGBDBD = new MJPOMGNBOHN();
			}
			POCIMBGBDBD.MergeFrom(FAGMGGJEEDO.POCIMBGBDBD);
			break;
		case BPLPGODEKHO.Weapon:
			if (HHCCPINIOMA == null)
			{
				HHCCPINIOMA = new MMGAKHLNOCD();
			}
			HHCCPINIOMA.MergeFrom(FAGMGGJEEDO.HHCCPINIOMA);
			break;
		case BPLPGODEKHO.MonsterProps:
			if (FGHDJLFPGJI == null)
			{
				FGHDJLFPGJI = new LDDLNEKIENA();
			}
			FGHDJLFPGJI.MergeFrom(FAGMGGJEEDO.FGHDJLFPGJI);
			break;
		case BPLPGODEKHO.GunProps:
			if (HOEKPGLKHHC == null)
			{
				HOEKPGLKHHC = new EGMMMMEOFLE();
			}
			HOEKPGLKHHC.MergeFrom(FAGMGGJEEDO.HOEKPGLKHHC);
			break;
		case BPLPGODEKHO.ChangeLeader:
			FOILFIGDNKA = FAGMGGJEEDO.FOILFIGDNKA;
			break;
		case BPLPGODEKHO.QuestUpdate:
			if (KKONIEAEAFC == null)
			{
				KKONIEAEAFC = new EHLNLGMDLCK();
			}
			KKONIEAEAFC.MergeFrom(FAGMGGJEEDO.KKONIEAEAFC);
			break;
		case BPLPGODEKHO.WeaponMods:
			if (PPBLDKLONID == null)
			{
				PPBLDKLONID = new BPMEIGEDOFM();
			}
			PPBLDKLONID.MergeFrom(FAGMGGJEEDO.PPBLDKLONID);
			break;
		case BPLPGODEKHO.Bullet:
			if (OKPIFHHGFAN == null)
			{
				OKPIFHHGFAN = new JDHFLKIAHGD();
			}
			OKPIFHHGFAN.MergeFrom(FAGMGGJEEDO.OKPIFHHGFAN);
			break;
		case BPLPGODEKHO.PlayerBuffsUpdate:
			if (MBKHJKIDBNG == null)
			{
				MBKHJKIDBNG = new MEJIDMNBFLE();
			}
			MBKHJKIDBNG.MergeFrom(FAGMGGJEEDO.MBKHJKIDBNG);
			break;
		case BPLPGODEKHO.PlayerBuffsRemove:
			if (KEFAJNIJOCG == null)
			{
				KEFAJNIJOCG = new JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM();
			}
			KEFAJNIJOCG.MergeFrom(FAGMGGJEEDO.KEFAJNIJOCG);
			break;
		case BPLPGODEKHO.PlayerExpUpdate:
			if (DLGAOCMKHIO == null)
			{
				DLGAOCMKHIO = new JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM();
			}
			DLGAOCMKHIO.MergeFrom(FAGMGGJEEDO.DLGAOCMKHIO);
			break;
		case BPLPGODEKHO.DayTime:
			if (JFCNPLLLMMM == null)
			{
				JFCNPLLLMMM = new JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM();
			}
			JFCNPLLLMMM.MergeFrom(FAGMGGJEEDO.JFCNPLLLMMM);
			break;
		case BPLPGODEKHO.ElemUpdate:
			if (GEODKHJCOEB == null)
			{
				GEODKHJCOEB = new KMICEMIHCAG();
			}
			GEODKHJCOEB.MergeFrom(FAGMGGJEEDO.GEODKHJCOEB);
			break;
		case BPLPGODEKHO.WeatherId:
			if (KCLNHFELMPA == null)
			{
				KCLNHFELMPA = new JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM();
			}
			KCLNHFELMPA.MergeFrom(FAGMGGJEEDO.KCLNHFELMPA);
			break;
		case BPLPGODEKHO.PlayerPos:
			if (OGHCMIFANDI == null)
			{
				OGHCMIFANDI = new BNDOBNBJFBP();
			}
			OGHCMIFANDI.MergeFrom(FAGMGGJEEDO.OGHCMIFANDI);
			break;
		case BPLPGODEKHO.ExploreElemCountUpdate:
			if (MNHOFMIKLMI == null)
			{
				MNHOFMIKLMI = new KJDMEKNLCDA();
			}
			MNHOFMIKLMI.MergeFrom(FAGMGGJEEDO.MNHOFMIKLMI);
			break;
		case BPLPGODEKHO.FullMapAoiEnd:
			JEJFOLKOFOI = FAGMGGJEEDO.JEJFOLKOFOI;
			break;
		case BPLPGODEKHO.TotalNpcs:
			if (KCMHGMAILNG == null)
			{
				KCMHGMAILNG = new BODIAKHGHHC();
			}
			KCMHGMAILNG.MergeFrom(FAGMGGJEEDO.KCMHGMAILNG);
			break;
		case BPLPGODEKHO.QuestTargetEffectUpdate:
			if (NELCNPNKMOH == null)
			{
				NELCNPNKMOH = new JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM();
			}
			NELCNPNKMOH.MergeFrom(FAGMGGJEEDO.NELCNPNKMOH);
			break;
		case BPLPGODEKHO.DialogUpdate:
			if (LCGFDGLGDEL == null)
			{
				LCGFDGLGDEL = new OIIGHEGBGJL();
			}
			LCGFDGLGDEL.MergeFrom(FAGMGGJEEDO.LCGFDGLGDEL);
			break;
		case BPLPGODEKHO.NewGunUpdate:
			if (LGMKEPOPHJP == null)
			{
				LGMKEPOPHJP = new GLHJJIHKCFG();
			}
			LGMKEPOPHJP.MergeFrom(FAGMGGJEEDO.LGMKEPOPHJP);
			break;
		case BPLPGODEKHO.TalentInfo:
			if (CEFEFBPFNEF == null)
			{
				CEFEFBPFNEF = new HNLMDCFIFOG();
			}
			CEFEFBPFNEF.MergeFrom(FAGMGGJEEDO.CEFEFBPFNEF);
			break;
		case BPLPGODEKHO.Reward:
			if (NLDIEBOKMDP == null)
			{
				NLDIEBOKMDP = new KAPAEOHGOBA();
			}
			NLDIEBOKMDP.MergeFrom(FAGMGGJEEDO.NLDIEBOKMDP);
			break;
		case BPLPGODEKHO.NpcUpdate:
			if (FILJOJHILOM == null)
			{
				FILJOJHILOM = new LHCJKDJHBAK.OHJFOBBOGBH.ECGHBMLPMBO();
			}
			FILJOJHILOM.MergeFrom(FAGMGGJEEDO.FILJOJHILOM);
			break;
		case BPLPGODEKHO.GunUpdate:
			if (LEFJEEBIIHG == null)
			{
				LEFJEEBIIHG = new GLHJJIHKCFG.CEFLHKFIHKG.KLENPDGGFEO();
			}
			LEFJEEBIIHG.MergeFrom(FAGMGGJEEDO.LEFJEEBIIHG);
			break;
		case BPLPGODEKHO.DailyReset:
			GDHOEJFAIDL = FAGMGGJEEDO.GDHOEJFAIDL;
			break;
		case BPLPGODEKHO.SpEventUpdate:
			if (KCAFHGDADMG == null)
			{
				KCAFHGDADMG = new JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM();
			}
			KCAFHGDADMG.MergeFrom(FAGMGGJEEDO.KCAFHGDADMG);
			break;
		case BPLPGODEKHO.DarkovTeleport:
			if (CCCJDKCEBEK == null)
			{
				CCCJDKCEBEK = new DOCGDIFBBNK();
			}
			CCCJDKCEBEK.MergeFrom(FAGMGGJEEDO.CCCJDKCEBEK);
			break;
		case BPLPGODEKHO.MonsterBuffsUpdate:
			if (FEFFIBAAMBD == null)
			{
				FEFFIBAAMBD = new MEJIDMNBFLE();
			}
			FEFFIBAAMBD.MergeFrom(FAGMGGJEEDO.FEFFIBAAMBD);
			break;
		case BPLPGODEKHO.MonsterBuffsRemove:
			if (GEMIOMCHDCF == null)
			{
				GEMIOMCHDCF = new JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM();
			}
			GEMIOMCHDCF.MergeFrom(FAGMGGJEEDO.GEMIOMCHDCF);
			break;
		case BPLPGODEKHO.TotalPoi:
			if (AFGDHECMHHH == null)
			{
				AFGDHECMHHH = new MLCOLGDENJI();
			}
			AFGDHECMHHH.MergeFrom(FAGMGGJEEDO.AFGDHECMHHH);
			break;
		case BPLPGODEKHO.PoiSync:
			if (FCEFCECNGKH == null)
			{
				FCEFCECNGKH = new KFAOLLJDPMP.DPPDHGNAPIL.LECAJFCCOIN();
			}
			FCEFCECNGKH.MergeFrom(FAGMGGJEEDO.FCEFCECNGKH);
			break;
		case BPLPGODEKHO.FreezeTime:
			if (PAEPOGDODLD == null)
			{
				PAEPOGDODLD = new JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM();
			}
			PAEPOGDODLD.MergeFrom(FAGMGGJEEDO.PAEPOGDODLD);
			break;
		case BPLPGODEKHO.FreezeTimeStoppedMs:
			BGJHMCOKDBD = FAGMGGJEEDO.BGJHMCOKDBD;
			break;
		case BPLPGODEKHO.PlayerPositionChange:
			if (GDCJCCBNPEO == null)
			{
				GDCJCCBNPEO = new MPNHJMNFAHM();
			}
			GDCJCCBNPEO.MergeFrom(FAGMGGJEEDO.GDCJCCBNPEO);
			break;
		case BPLPGODEKHO.LotteryDrop:
			if (EELOAIHMKKI == null)
			{
				EELOAIHMKKI = new GFBMOEAPICE();
			}
			EELOAIHMKKI.MergeFrom(FAGMGGJEEDO.EELOAIHMKKI);
			break;
		case BPLPGODEKHO.StoreTimeFresh:
			if (DECEDDDPLJD == null)
			{
				DECEDDDPLJD = new OIMEJMGKMHF();
			}
			DECEDDDPLJD.MergeFrom(FAGMGGJEEDO.DECEDDDPLJD);
			break;
		case BPLPGODEKHO.TimeFreezeTotalFrames:
			MPKNMPAPMMA = FAGMGGJEEDO.MPKNMPAPMMA;
			break;
		case BPLPGODEKHO.InteractionUpdate:
			if (GHLFDEOCDDD == null)
			{
				GHLFDEOCDDD = new BDFDGNJJJBG.INNKMNOCCNN.KFECMJIAFDP();
			}
			GHLFDEOCDDD.MergeFrom(FAGMGGJEEDO.GHLFDEOCDDD);
			break;
		case BPLPGODEKHO.TimeFreezeState:
			if (CGPMOIILFHL == null)
			{
				CGPMOIILFHL = new PFOODPKBKHJ();
			}
			CGPMOIILFHL.MergeFrom(FAGMGGJEEDO.CGPMOIILFHL);
			break;
		case BPLPGODEKHO.RebornInfo:
			if (MDAMFOAPOHL == null)
			{
				MDAMFOAPOHL = new GKICMKMACPG();
			}
			MDAMFOAPOHL.MergeFrom(FAGMGGJEEDO.MDAMFOAPOHL);
			break;
		case BPLPGODEKHO.QuestRemove:
			if (MPPNPBHAIMF == null)
			{
				MPPNPBHAIMF = new EHLNLGMDLCK();
			}
			MPPNPBHAIMF.MergeFrom(FAGMGGJEEDO.MPPNPBHAIMF);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OMBAEBPLJPG Clone()
	{
		return new OMBAEBPLJPG(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OMBAEBPLJPG()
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
			case 10u:
			{
				IEFBGMEDGMD iEFBGMEDGMD = new IEFBGMEDGMD();
				if (FMJKOJJGBMA == BPLPGODEKHO.PlayerBasic)
				{
					iEFBGMEDGMD.MergeFrom(HNHIIALKKMJ);
				}
				NJLELAOLJLP.ReadMessage(iEFBGMEDGMD);
				HNHIIALKKMJ = iEFBGMEDGMD;
				break;
			}
			case 18u:
			{
				EKIIFHODGKH eKIIFHODGKH = new EKIIFHODGKH();
				if (FMJKOJJGBMA == BPLPGODEKHO.PlayerUpdate)
				{
					eKIIFHODGKH.MergeFrom(HDPGLONBBOK);
				}
				NJLELAOLJLP.ReadMessage(eKIIFHODGKH);
				HDPGLONBBOK = eKIIFHODGKH;
				break;
			}
			case 26u:
			{
				IAEGFDDPPGP iAEGFDDPPGP = new IAEGFDDPPGP();
				if (FMJKOJJGBMA == BPLPGODEKHO.PlayerBag)
				{
					iAEGFDDPPGP.MergeFrom(OGEEDJOICFN);
				}
				NJLELAOLJLP.ReadMessage(iAEGFDDPPGP);
				OGEEDJOICFN = iAEGFDDPPGP;
				break;
			}
			case 34u:
			{
				KPFLDDNKGMF kPFLDDNKGMF = new KPFLDDNKGMF();
				if (FMJKOJJGBMA == BPLPGODEKHO.PlayerEquip)
				{
					kPFLDDNKGMF.MergeFrom(GNNJINIPMOH);
				}
				NJLELAOLJLP.ReadMessage(kPFLDDNKGMF);
				GNNJINIPMOH = kPFLDDNKGMF;
				break;
			}
			case 42u:
			{
				BHCJLNODLPP bHCJLNODLPP = new BHCJLNODLPP();
				if (FMJKOJJGBMA == BPLPGODEKHO.PlayerActionBar)
				{
					bHCJLNODLPP.MergeFrom(BPHMAKKGJMK);
				}
				NJLELAOLJLP.ReadMessage(bHCJLNODLPP);
				BPHMAKKGJMK = bHCJLNODLPP;
				break;
			}
			case 50u:
			{
				LABNGFGKDCC lABNGFGKDCC = new LABNGFGKDCC();
				if (FMJKOJJGBMA == BPLPGODEKHO.PlayerProps)
				{
					lABNGFGKDCC.MergeFrom(NPDLAAPLPNJ);
				}
				NJLELAOLJLP.ReadMessage(lABNGFGKDCC);
				NPDLAAPLPNJ = lABNGFGKDCC;
				break;
			}
			case 58u:
			{
				JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM jIOIFEKFMOM5 = new JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM();
				if (FMJKOJJGBMA == BPLPGODEKHO.RemoveElemIds)
				{
					jIOIFEKFMOM5.MergeFrom(JBHJOJIKJHI);
				}
				NJLELAOLJLP.ReadMessage(jIOIFEKFMOM5);
				JBHJOJIKJHI = jIOIFEKFMOM5;
				break;
			}
			case 66u:
			{
				JODOAFIJDNH jODOAFIJDNH = new JODOAFIJDNH();
				if (FMJKOJJGBMA == BPLPGODEKHO.TotalMonsters)
				{
					jODOAFIJDNH.MergeFrom(HMBPEJCKNME);
				}
				NJLELAOLJLP.ReadMessage(jODOAFIJDNH);
				HMBPEJCKNME = jODOAFIJDNH;
				break;
			}
			case 74u:
			{
				MJPOMGNBOHN mJPOMGNBOHN = new MJPOMGNBOHN();
				if (FMJKOJJGBMA == BPLPGODEKHO.TotalInteractionObjects)
				{
					mJPOMGNBOHN.MergeFrom(POCIMBGBDBD);
				}
				NJLELAOLJLP.ReadMessage(mJPOMGNBOHN);
				POCIMBGBDBD = mJPOMGNBOHN;
				break;
			}
			case 82u:
			{
				MMGAKHLNOCD mMGAKHLNOCD = new MMGAKHLNOCD();
				if (FMJKOJJGBMA == BPLPGODEKHO.Weapon)
				{
					mMGAKHLNOCD.MergeFrom(HHCCPINIOMA);
				}
				NJLELAOLJLP.ReadMessage(mMGAKHLNOCD);
				HHCCPINIOMA = mMGAKHLNOCD;
				break;
			}
			case 90u:
			{
				LDDLNEKIENA lDDLNEKIENA = new LDDLNEKIENA();
				if (FMJKOJJGBMA == BPLPGODEKHO.MonsterProps)
				{
					lDDLNEKIENA.MergeFrom(FGHDJLFPGJI);
				}
				NJLELAOLJLP.ReadMessage(lDDLNEKIENA);
				FGHDJLFPGJI = lDDLNEKIENA;
				break;
			}
			case 98u:
			{
				EGMMMMEOFLE eGMMMMEOFLE = new EGMMMMEOFLE();
				if (FMJKOJJGBMA == BPLPGODEKHO.GunProps)
				{
					eGMMMMEOFLE.MergeFrom(HOEKPGLKHHC);
				}
				NJLELAOLJLP.ReadMessage(eGMMMMEOFLE);
				HOEKPGLKHHC = eGMMMMEOFLE;
				break;
			}
			case 104u:
				FOILFIGDNKA = NJLELAOLJLP.ReadUInt32();
				break;
			case 114u:
			{
				EHLNLGMDLCK eHLNLGMDLCK2 = new EHLNLGMDLCK();
				if (FMJKOJJGBMA == BPLPGODEKHO.QuestUpdate)
				{
					eHLNLGMDLCK2.MergeFrom(KKONIEAEAFC);
				}
				NJLELAOLJLP.ReadMessage(eHLNLGMDLCK2);
				KKONIEAEAFC = eHLNLGMDLCK2;
				break;
			}
			case 122u:
			{
				BPMEIGEDOFM bPMEIGEDOFM = new BPMEIGEDOFM();
				if (FMJKOJJGBMA == BPLPGODEKHO.WeaponMods)
				{
					bPMEIGEDOFM.MergeFrom(PPBLDKLONID);
				}
				NJLELAOLJLP.ReadMessage(bPMEIGEDOFM);
				PPBLDKLONID = bPMEIGEDOFM;
				break;
			}
			case 130u:
			{
				JDHFLKIAHGD jDHFLKIAHGD = new JDHFLKIAHGD();
				if (FMJKOJJGBMA == BPLPGODEKHO.Bullet)
				{
					jDHFLKIAHGD.MergeFrom(OKPIFHHGFAN);
				}
				NJLELAOLJLP.ReadMessage(jDHFLKIAHGD);
				OKPIFHHGFAN = jDHFLKIAHGD;
				break;
			}
			case 138u:
			{
				MEJIDMNBFLE mEJIDMNBFLE = new MEJIDMNBFLE();
				if (FMJKOJJGBMA == BPLPGODEKHO.PlayerBuffsUpdate)
				{
					mEJIDMNBFLE.MergeFrom(MBKHJKIDBNG);
				}
				NJLELAOLJLP.ReadMessage(mEJIDMNBFLE);
				MBKHJKIDBNG = mEJIDMNBFLE;
				break;
			}
			case 146u:
			{
				JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM jIOIFEKFMOM2 = new JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM();
				if (FMJKOJJGBMA == BPLPGODEKHO.PlayerBuffsRemove)
				{
					jIOIFEKFMOM2.MergeFrom(KEFAJNIJOCG);
				}
				NJLELAOLJLP.ReadMessage(jIOIFEKFMOM2);
				KEFAJNIJOCG = jIOIFEKFMOM2;
				break;
			}
			case 154u:
			{
				JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM jIOIFEKFMOM = new JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM();
				if (FMJKOJJGBMA == BPLPGODEKHO.PlayerExpUpdate)
				{
					jIOIFEKFMOM.MergeFrom(DLGAOCMKHIO);
				}
				NJLELAOLJLP.ReadMessage(jIOIFEKFMOM);
				DLGAOCMKHIO = jIOIFEKFMOM;
				break;
			}
			case 162u:
			{
				JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM jIOIFEKFMOM9 = new JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM();
				if (FMJKOJJGBMA == BPLPGODEKHO.DayTime)
				{
					jIOIFEKFMOM9.MergeFrom(JFCNPLLLMMM);
				}
				NJLELAOLJLP.ReadMessage(jIOIFEKFMOM9);
				JFCNPLLLMMM = jIOIFEKFMOM9;
				break;
			}
			case 178u:
			{
				KMICEMIHCAG kMICEMIHCAG = new KMICEMIHCAG();
				if (FMJKOJJGBMA == BPLPGODEKHO.ElemUpdate)
				{
					kMICEMIHCAG.MergeFrom(GEODKHJCOEB);
				}
				NJLELAOLJLP.ReadMessage(kMICEMIHCAG);
				GEODKHJCOEB = kMICEMIHCAG;
				break;
			}
			case 186u:
			{
				JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM jIOIFEKFMOM7 = new JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM();
				if (FMJKOJJGBMA == BPLPGODEKHO.WeatherId)
				{
					jIOIFEKFMOM7.MergeFrom(KCLNHFELMPA);
				}
				NJLELAOLJLP.ReadMessage(jIOIFEKFMOM7);
				KCLNHFELMPA = jIOIFEKFMOM7;
				break;
			}
			case 194u:
			{
				BNDOBNBJFBP bNDOBNBJFBP = new BNDOBNBJFBP();
				if (FMJKOJJGBMA == BPLPGODEKHO.PlayerPos)
				{
					bNDOBNBJFBP.MergeFrom(OGHCMIFANDI);
				}
				NJLELAOLJLP.ReadMessage(bNDOBNBJFBP);
				OGHCMIFANDI = bNDOBNBJFBP;
				break;
			}
			case 202u:
			{
				KJDMEKNLCDA kJDMEKNLCDA = new KJDMEKNLCDA();
				if (FMJKOJJGBMA == BPLPGODEKHO.ExploreElemCountUpdate)
				{
					kJDMEKNLCDA.MergeFrom(MNHOFMIKLMI);
				}
				NJLELAOLJLP.ReadMessage(kJDMEKNLCDA);
				MNHOFMIKLMI = kJDMEKNLCDA;
				break;
			}
			case 208u:
				JEJFOLKOFOI = NJLELAOLJLP.ReadBool();
				break;
			case 218u:
			{
				BODIAKHGHHC bODIAKHGHHC = new BODIAKHGHHC();
				if (FMJKOJJGBMA == BPLPGODEKHO.TotalNpcs)
				{
					bODIAKHGHHC.MergeFrom(KCMHGMAILNG);
				}
				NJLELAOLJLP.ReadMessage(bODIAKHGHHC);
				KCMHGMAILNG = bODIAKHGHHC;
				break;
			}
			case 234u:
			{
				JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM jIOIFEKFMOM3 = new JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM();
				if (FMJKOJJGBMA == BPLPGODEKHO.QuestTargetEffectUpdate)
				{
					jIOIFEKFMOM3.MergeFrom(NELCNPNKMOH);
				}
				NJLELAOLJLP.ReadMessage(jIOIFEKFMOM3);
				NELCNPNKMOH = jIOIFEKFMOM3;
				break;
			}
			case 250u:
			{
				OIIGHEGBGJL oIIGHEGBGJL = new OIIGHEGBGJL();
				if (FMJKOJJGBMA == BPLPGODEKHO.DialogUpdate)
				{
					oIIGHEGBGJL.MergeFrom(LCGFDGLGDEL);
				}
				NJLELAOLJLP.ReadMessage(oIIGHEGBGJL);
				LCGFDGLGDEL = oIIGHEGBGJL;
				break;
			}
			case 258u:
			{
				GLHJJIHKCFG gLHJJIHKCFG = new GLHJJIHKCFG();
				if (FMJKOJJGBMA == BPLPGODEKHO.NewGunUpdate)
				{
					gLHJJIHKCFG.MergeFrom(LGMKEPOPHJP);
				}
				NJLELAOLJLP.ReadMessage(gLHJJIHKCFG);
				LGMKEPOPHJP = gLHJJIHKCFG;
				break;
			}
			case 266u:
			{
				HNLMDCFIFOG hNLMDCFIFOG = new HNLMDCFIFOG();
				if (FMJKOJJGBMA == BPLPGODEKHO.TalentInfo)
				{
					hNLMDCFIFOG.MergeFrom(CEFEFBPFNEF);
				}
				NJLELAOLJLP.ReadMessage(hNLMDCFIFOG);
				CEFEFBPFNEF = hNLMDCFIFOG;
				break;
			}
			case 274u:
			{
				KAPAEOHGOBA kAPAEOHGOBA = new KAPAEOHGOBA();
				if (FMJKOJJGBMA == BPLPGODEKHO.Reward)
				{
					kAPAEOHGOBA.MergeFrom(NLDIEBOKMDP);
				}
				NJLELAOLJLP.ReadMessage(kAPAEOHGOBA);
				NLDIEBOKMDP = kAPAEOHGOBA;
				break;
			}
			case 282u:
			{
				LHCJKDJHBAK.OHJFOBBOGBH.ECGHBMLPMBO eCGHBMLPMBO = new LHCJKDJHBAK.OHJFOBBOGBH.ECGHBMLPMBO();
				if (FMJKOJJGBMA == BPLPGODEKHO.NpcUpdate)
				{
					eCGHBMLPMBO.MergeFrom(FILJOJHILOM);
				}
				NJLELAOLJLP.ReadMessage(eCGHBMLPMBO);
				FILJOJHILOM = eCGHBMLPMBO;
				break;
			}
			case 290u:
			{
				GLHJJIHKCFG.CEFLHKFIHKG.KLENPDGGFEO kLENPDGGFEO = new GLHJJIHKCFG.CEFLHKFIHKG.KLENPDGGFEO();
				if (FMJKOJJGBMA == BPLPGODEKHO.GunUpdate)
				{
					kLENPDGGFEO.MergeFrom(LEFJEEBIIHG);
				}
				NJLELAOLJLP.ReadMessage(kLENPDGGFEO);
				LEFJEEBIIHG = kLENPDGGFEO;
				break;
			}
			case 296u:
				GDHOEJFAIDL = NJLELAOLJLP.ReadBool();
				break;
			case 306u:
			{
				JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM jIOIFEKFMOM8 = new JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM();
				if (FMJKOJJGBMA == BPLPGODEKHO.SpEventUpdate)
				{
					jIOIFEKFMOM8.MergeFrom(KCAFHGDADMG);
				}
				NJLELAOLJLP.ReadMessage(jIOIFEKFMOM8);
				KCAFHGDADMG = jIOIFEKFMOM8;
				break;
			}
			case 314u:
			{
				DOCGDIFBBNK dOCGDIFBBNK = new DOCGDIFBBNK();
				if (FMJKOJJGBMA == BPLPGODEKHO.DarkovTeleport)
				{
					dOCGDIFBBNK.MergeFrom(CCCJDKCEBEK);
				}
				NJLELAOLJLP.ReadMessage(dOCGDIFBBNK);
				CCCJDKCEBEK = dOCGDIFBBNK;
				break;
			}
			case 322u:
			{
				MEJIDMNBFLE mEJIDMNBFLE2 = new MEJIDMNBFLE();
				if (FMJKOJJGBMA == BPLPGODEKHO.MonsterBuffsUpdate)
				{
					mEJIDMNBFLE2.MergeFrom(FEFFIBAAMBD);
				}
				NJLELAOLJLP.ReadMessage(mEJIDMNBFLE2);
				FEFFIBAAMBD = mEJIDMNBFLE2;
				break;
			}
			case 330u:
			{
				JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM jIOIFEKFMOM6 = new JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM();
				if (FMJKOJJGBMA == BPLPGODEKHO.MonsterBuffsRemove)
				{
					jIOIFEKFMOM6.MergeFrom(GEMIOMCHDCF);
				}
				NJLELAOLJLP.ReadMessage(jIOIFEKFMOM6);
				GEMIOMCHDCF = jIOIFEKFMOM6;
				break;
			}
			case 338u:
			{
				MLCOLGDENJI mLCOLGDENJI = new MLCOLGDENJI();
				if (FMJKOJJGBMA == BPLPGODEKHO.TotalPoi)
				{
					mLCOLGDENJI.MergeFrom(AFGDHECMHHH);
				}
				NJLELAOLJLP.ReadMessage(mLCOLGDENJI);
				AFGDHECMHHH = mLCOLGDENJI;
				break;
			}
			case 346u:
			{
				KFAOLLJDPMP.DPPDHGNAPIL.LECAJFCCOIN lECAJFCCOIN = new KFAOLLJDPMP.DPPDHGNAPIL.LECAJFCCOIN();
				if (FMJKOJJGBMA == BPLPGODEKHO.PoiSync)
				{
					lECAJFCCOIN.MergeFrom(FCEFCECNGKH);
				}
				NJLELAOLJLP.ReadMessage(lECAJFCCOIN);
				FCEFCECNGKH = lECAJFCCOIN;
				break;
			}
			case 354u:
			{
				JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM jIOIFEKFMOM4 = new JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM();
				if (FMJKOJJGBMA == BPLPGODEKHO.FreezeTime)
				{
					jIOIFEKFMOM4.MergeFrom(PAEPOGDODLD);
				}
				NJLELAOLJLP.ReadMessage(jIOIFEKFMOM4);
				PAEPOGDODLD = jIOIFEKFMOM4;
				break;
			}
			case 360u:
				BGJHMCOKDBD = NJLELAOLJLP.ReadUInt32();
				break;
			case 370u:
			{
				MPNHJMNFAHM mPNHJMNFAHM = new MPNHJMNFAHM();
				if (FMJKOJJGBMA == BPLPGODEKHO.PlayerPositionChange)
				{
					mPNHJMNFAHM.MergeFrom(GDCJCCBNPEO);
				}
				NJLELAOLJLP.ReadMessage(mPNHJMNFAHM);
				GDCJCCBNPEO = mPNHJMNFAHM;
				break;
			}
			case 378u:
			{
				GFBMOEAPICE gFBMOEAPICE = new GFBMOEAPICE();
				if (FMJKOJJGBMA == BPLPGODEKHO.LotteryDrop)
				{
					gFBMOEAPICE.MergeFrom(EELOAIHMKKI);
				}
				NJLELAOLJLP.ReadMessage(gFBMOEAPICE);
				EELOAIHMKKI = gFBMOEAPICE;
				break;
			}
			case 386u:
			{
				OIMEJMGKMHF oIMEJMGKMHF = new OIMEJMGKMHF();
				if (FMJKOJJGBMA == BPLPGODEKHO.StoreTimeFresh)
				{
					oIMEJMGKMHF.MergeFrom(DECEDDDPLJD);
				}
				NJLELAOLJLP.ReadMessage(oIMEJMGKMHF);
				DECEDDDPLJD = oIMEJMGKMHF;
				break;
			}
			case 392u:
				MPKNMPAPMMA = NJLELAOLJLP.ReadUInt32();
				break;
			case 402u:
			{
				BDFDGNJJJBG.INNKMNOCCNN.KFECMJIAFDP kFECMJIAFDP = new BDFDGNJJJBG.INNKMNOCCNN.KFECMJIAFDP();
				if (FMJKOJJGBMA == BPLPGODEKHO.InteractionUpdate)
				{
					kFECMJIAFDP.MergeFrom(GHLFDEOCDDD);
				}
				NJLELAOLJLP.ReadMessage(kFECMJIAFDP);
				GHLFDEOCDDD = kFECMJIAFDP;
				break;
			}
			case 410u:
			{
				PFOODPKBKHJ pFOODPKBKHJ = new PFOODPKBKHJ();
				if (FMJKOJJGBMA == BPLPGODEKHO.TimeFreezeState)
				{
					pFOODPKBKHJ.MergeFrom(CGPMOIILFHL);
				}
				NJLELAOLJLP.ReadMessage(pFOODPKBKHJ);
				CGPMOIILFHL = pFOODPKBKHJ;
				break;
			}
			case 418u:
			{
				GKICMKMACPG gKICMKMACPG = new GKICMKMACPG();
				if (FMJKOJJGBMA == BPLPGODEKHO.RebornInfo)
				{
					gKICMKMACPG.MergeFrom(MDAMFOAPOHL);
				}
				NJLELAOLJLP.ReadMessage(gKICMKMACPG);
				MDAMFOAPOHL = gKICMKMACPG;
				break;
			}
			case 426u:
			{
				EHLNLGMDLCK eHLNLGMDLCK = new EHLNLGMDLCK();
				if (FMJKOJJGBMA == BPLPGODEKHO.QuestRemove)
				{
					eHLNLGMDLCK.MergeFrom(MPPNPBHAIMF);
				}
				NJLELAOLJLP.ReadMessage(eHLNLGMDLCK);
				MPPNPBHAIMF = eHLNLGMDLCK;
				break;
			}
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FMJKOJJGBMA == BPLPGODEKHO.PlayerBasic)
		{
			num ^= HNHIIALKKMJ.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.PlayerUpdate)
		{
			num ^= HDPGLONBBOK.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.PlayerBag)
		{
			num ^= OGEEDJOICFN.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.PlayerEquip)
		{
			num ^= GNNJINIPMOH.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.PlayerActionBar)
		{
			num ^= BPHMAKKGJMK.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.PlayerProps)
		{
			num ^= NPDLAAPLPNJ.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.RemoveElemIds)
		{
			num ^= JBHJOJIKJHI.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.TotalMonsters)
		{
			num ^= HMBPEJCKNME.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.TotalInteractionObjects)
		{
			num ^= POCIMBGBDBD.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.Weapon)
		{
			num ^= HHCCPINIOMA.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.MonsterProps)
		{
			num ^= FGHDJLFPGJI.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.GunProps)
		{
			num ^= HOEKPGLKHHC.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.ChangeLeader)
		{
			num ^= FOILFIGDNKA.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.QuestUpdate)
		{
			num ^= KKONIEAEAFC.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.WeaponMods)
		{
			num ^= PPBLDKLONID.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.Bullet)
		{
			num ^= OKPIFHHGFAN.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.PlayerBuffsUpdate)
		{
			num ^= MBKHJKIDBNG.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.PlayerBuffsRemove)
		{
			num ^= KEFAJNIJOCG.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.PlayerExpUpdate)
		{
			num ^= DLGAOCMKHIO.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.DayTime)
		{
			num ^= JFCNPLLLMMM.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.ElemUpdate)
		{
			num ^= GEODKHJCOEB.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.WeatherId)
		{
			num ^= KCLNHFELMPA.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.PlayerPos)
		{
			num ^= OGHCMIFANDI.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.ExploreElemCountUpdate)
		{
			num ^= MNHOFMIKLMI.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.FullMapAoiEnd)
		{
			num ^= JEJFOLKOFOI.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.TotalNpcs)
		{
			num ^= KCMHGMAILNG.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.QuestTargetEffectUpdate)
		{
			num ^= NELCNPNKMOH.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.DialogUpdate)
		{
			num ^= LCGFDGLGDEL.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.NewGunUpdate)
		{
			num ^= LGMKEPOPHJP.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.TalentInfo)
		{
			num ^= CEFEFBPFNEF.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.Reward)
		{
			num ^= NLDIEBOKMDP.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.NpcUpdate)
		{
			num ^= FILJOJHILOM.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.GunUpdate)
		{
			num ^= LEFJEEBIIHG.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.DailyReset)
		{
			num ^= GDHOEJFAIDL.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.SpEventUpdate)
		{
			num ^= KCAFHGDADMG.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.DarkovTeleport)
		{
			num ^= CCCJDKCEBEK.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.MonsterBuffsUpdate)
		{
			num ^= FEFFIBAAMBD.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.MonsterBuffsRemove)
		{
			num ^= GEMIOMCHDCF.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.TotalPoi)
		{
			num ^= AFGDHECMHHH.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.PoiSync)
		{
			num ^= FCEFCECNGKH.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.FreezeTime)
		{
			num ^= PAEPOGDODLD.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.FreezeTimeStoppedMs)
		{
			num ^= BGJHMCOKDBD.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.PlayerPositionChange)
		{
			num ^= GDCJCCBNPEO.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.LotteryDrop)
		{
			num ^= EELOAIHMKKI.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.StoreTimeFresh)
		{
			num ^= DECEDDDPLJD.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.TimeFreezeTotalFrames)
		{
			num ^= MPKNMPAPMMA.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.InteractionUpdate)
		{
			num ^= GHLFDEOCDDD.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.TimeFreezeState)
		{
			num ^= CGPMOIILFHL.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.RebornInfo)
		{
			num ^= MDAMFOAPOHL.GetHashCode();
		}
		if (FMJKOJJGBMA == BPLPGODEKHO.QuestRemove)
		{
			num ^= MPPNPBHAIMF.GetHashCode();
		}
		num ^= (int)FMJKOJJGBMA;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(OMBAEBPLJPG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(HNHIIALKKMJ, FAGMGGJEEDO.HNHIIALKKMJ))
		{
			return false;
		}
		if (!object.Equals(HDPGLONBBOK, FAGMGGJEEDO.HDPGLONBBOK))
		{
			return false;
		}
		if (!object.Equals(OGEEDJOICFN, FAGMGGJEEDO.OGEEDJOICFN))
		{
			return false;
		}
		if (!object.Equals(GNNJINIPMOH, FAGMGGJEEDO.GNNJINIPMOH))
		{
			return false;
		}
		if (!object.Equals(BPHMAKKGJMK, FAGMGGJEEDO.BPHMAKKGJMK))
		{
			return false;
		}
		if (!object.Equals(NPDLAAPLPNJ, FAGMGGJEEDO.NPDLAAPLPNJ))
		{
			return false;
		}
		if (!object.Equals(JBHJOJIKJHI, FAGMGGJEEDO.JBHJOJIKJHI))
		{
			return false;
		}
		if (!object.Equals(HMBPEJCKNME, FAGMGGJEEDO.HMBPEJCKNME))
		{
			return false;
		}
		if (!object.Equals(POCIMBGBDBD, FAGMGGJEEDO.POCIMBGBDBD))
		{
			return false;
		}
		if (!object.Equals(HHCCPINIOMA, FAGMGGJEEDO.HHCCPINIOMA))
		{
			return false;
		}
		if (!object.Equals(FGHDJLFPGJI, FAGMGGJEEDO.FGHDJLFPGJI))
		{
			return false;
		}
		if (!object.Equals(HOEKPGLKHHC, FAGMGGJEEDO.HOEKPGLKHHC))
		{
			return false;
		}
		if (FOILFIGDNKA != FAGMGGJEEDO.FOILFIGDNKA)
		{
			return false;
		}
		if (!object.Equals(KKONIEAEAFC, FAGMGGJEEDO.KKONIEAEAFC))
		{
			return false;
		}
		if (!object.Equals(PPBLDKLONID, FAGMGGJEEDO.PPBLDKLONID))
		{
			return false;
		}
		if (!object.Equals(OKPIFHHGFAN, FAGMGGJEEDO.OKPIFHHGFAN))
		{
			return false;
		}
		if (!object.Equals(MBKHJKIDBNG, FAGMGGJEEDO.MBKHJKIDBNG))
		{
			return false;
		}
		if (!object.Equals(KEFAJNIJOCG, FAGMGGJEEDO.KEFAJNIJOCG))
		{
			return false;
		}
		if (!object.Equals(DLGAOCMKHIO, FAGMGGJEEDO.DLGAOCMKHIO))
		{
			return false;
		}
		if (!object.Equals(JFCNPLLLMMM, FAGMGGJEEDO.JFCNPLLLMMM))
		{
			return false;
		}
		if (!object.Equals(GEODKHJCOEB, FAGMGGJEEDO.GEODKHJCOEB))
		{
			return false;
		}
		if (!object.Equals(KCLNHFELMPA, FAGMGGJEEDO.KCLNHFELMPA))
		{
			return false;
		}
		if (!object.Equals(OGHCMIFANDI, FAGMGGJEEDO.OGHCMIFANDI))
		{
			return false;
		}
		if (!object.Equals(MNHOFMIKLMI, FAGMGGJEEDO.MNHOFMIKLMI))
		{
			return false;
		}
		if (JEJFOLKOFOI != FAGMGGJEEDO.JEJFOLKOFOI)
		{
			return false;
		}
		if (!object.Equals(KCMHGMAILNG, FAGMGGJEEDO.KCMHGMAILNG))
		{
			return false;
		}
		if (!object.Equals(NELCNPNKMOH, FAGMGGJEEDO.NELCNPNKMOH))
		{
			return false;
		}
		if (!object.Equals(LCGFDGLGDEL, FAGMGGJEEDO.LCGFDGLGDEL))
		{
			return false;
		}
		if (!object.Equals(LGMKEPOPHJP, FAGMGGJEEDO.LGMKEPOPHJP))
		{
			return false;
		}
		if (!object.Equals(CEFEFBPFNEF, FAGMGGJEEDO.CEFEFBPFNEF))
		{
			return false;
		}
		if (!object.Equals(NLDIEBOKMDP, FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		if (!object.Equals(FILJOJHILOM, FAGMGGJEEDO.FILJOJHILOM))
		{
			return false;
		}
		if (!object.Equals(LEFJEEBIIHG, FAGMGGJEEDO.LEFJEEBIIHG))
		{
			return false;
		}
		if (GDHOEJFAIDL != FAGMGGJEEDO.GDHOEJFAIDL)
		{
			return false;
		}
		if (!object.Equals(KCAFHGDADMG, FAGMGGJEEDO.KCAFHGDADMG))
		{
			return false;
		}
		if (!object.Equals(CCCJDKCEBEK, FAGMGGJEEDO.CCCJDKCEBEK))
		{
			return false;
		}
		if (!object.Equals(FEFFIBAAMBD, FAGMGGJEEDO.FEFFIBAAMBD))
		{
			return false;
		}
		if (!object.Equals(GEMIOMCHDCF, FAGMGGJEEDO.GEMIOMCHDCF))
		{
			return false;
		}
		if (!object.Equals(AFGDHECMHHH, FAGMGGJEEDO.AFGDHECMHHH))
		{
			return false;
		}
		if (!object.Equals(FCEFCECNGKH, FAGMGGJEEDO.FCEFCECNGKH))
		{
			return false;
		}
		if (!object.Equals(PAEPOGDODLD, FAGMGGJEEDO.PAEPOGDODLD))
		{
			return false;
		}
		if (BGJHMCOKDBD != FAGMGGJEEDO.BGJHMCOKDBD)
		{
			return false;
		}
		if (!object.Equals(GDCJCCBNPEO, FAGMGGJEEDO.GDCJCCBNPEO))
		{
			return false;
		}
		if (!object.Equals(EELOAIHMKKI, FAGMGGJEEDO.EELOAIHMKKI))
		{
			return false;
		}
		if (!object.Equals(DECEDDDPLJD, FAGMGGJEEDO.DECEDDDPLJD))
		{
			return false;
		}
		if (MPKNMPAPMMA != FAGMGGJEEDO.MPKNMPAPMMA)
		{
			return false;
		}
		if (!object.Equals(GHLFDEOCDDD, FAGMGGJEEDO.GHLFDEOCDDD))
		{
			return false;
		}
		if (!object.Equals(CGPMOIILFHL, FAGMGGJEEDO.CGPMOIILFHL))
		{
			return false;
		}
		if (!object.Equals(MDAMFOAPOHL, FAGMGGJEEDO.MDAMFOAPOHL))
		{
			return false;
		}
		if (!object.Equals(MPPNPBHAIMF, FAGMGGJEEDO.MPPNPBHAIMF))
		{
			return false;
		}
		if (OCBKOKIHDOB != FAGMGGJEEDO.OCBKOKIHDOB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OMBAEBPLJPG(OMBAEBPLJPG FAGMGGJEEDO)
		: this()
	{
		switch (FAGMGGJEEDO.OCBKOKIHDOB)
		{
		case BPLPGODEKHO.PlayerBasic:
			HNHIIALKKMJ = FAGMGGJEEDO.HNHIIALKKMJ.Clone();
			break;
		case BPLPGODEKHO.PlayerUpdate:
			HDPGLONBBOK = FAGMGGJEEDO.HDPGLONBBOK.Clone();
			break;
		case BPLPGODEKHO.PlayerBag:
			OGEEDJOICFN = FAGMGGJEEDO.OGEEDJOICFN.Clone();
			break;
		case BPLPGODEKHO.PlayerEquip:
			GNNJINIPMOH = FAGMGGJEEDO.GNNJINIPMOH.Clone();
			break;
		case BPLPGODEKHO.PlayerActionBar:
			BPHMAKKGJMK = FAGMGGJEEDO.BPHMAKKGJMK.Clone();
			break;
		case BPLPGODEKHO.PlayerProps:
			NPDLAAPLPNJ = FAGMGGJEEDO.NPDLAAPLPNJ.Clone();
			break;
		case BPLPGODEKHO.RemoveElemIds:
			JBHJOJIKJHI = FAGMGGJEEDO.JBHJOJIKJHI.Clone();
			break;
		case BPLPGODEKHO.TotalMonsters:
			HMBPEJCKNME = FAGMGGJEEDO.HMBPEJCKNME.Clone();
			break;
		case BPLPGODEKHO.TotalInteractionObjects:
			POCIMBGBDBD = FAGMGGJEEDO.POCIMBGBDBD.Clone();
			break;
		case BPLPGODEKHO.Weapon:
			HHCCPINIOMA = FAGMGGJEEDO.HHCCPINIOMA.Clone();
			break;
		case BPLPGODEKHO.MonsterProps:
			FGHDJLFPGJI = FAGMGGJEEDO.FGHDJLFPGJI.Clone();
			break;
		case BPLPGODEKHO.GunProps:
			HOEKPGLKHHC = FAGMGGJEEDO.HOEKPGLKHHC.Clone();
			break;
		case BPLPGODEKHO.ChangeLeader:
			FOILFIGDNKA = FAGMGGJEEDO.FOILFIGDNKA;
			break;
		case BPLPGODEKHO.QuestUpdate:
			KKONIEAEAFC = FAGMGGJEEDO.KKONIEAEAFC.Clone();
			break;
		case BPLPGODEKHO.WeaponMods:
			PPBLDKLONID = FAGMGGJEEDO.PPBLDKLONID.Clone();
			break;
		case BPLPGODEKHO.Bullet:
			OKPIFHHGFAN = FAGMGGJEEDO.OKPIFHHGFAN.Clone();
			break;
		case BPLPGODEKHO.PlayerBuffsUpdate:
			MBKHJKIDBNG = FAGMGGJEEDO.MBKHJKIDBNG.Clone();
			break;
		case BPLPGODEKHO.PlayerBuffsRemove:
			KEFAJNIJOCG = FAGMGGJEEDO.KEFAJNIJOCG.Clone();
			break;
		case BPLPGODEKHO.PlayerExpUpdate:
			DLGAOCMKHIO = FAGMGGJEEDO.DLGAOCMKHIO.Clone();
			break;
		case BPLPGODEKHO.DayTime:
			JFCNPLLLMMM = FAGMGGJEEDO.JFCNPLLLMMM.Clone();
			break;
		case BPLPGODEKHO.ElemUpdate:
			GEODKHJCOEB = FAGMGGJEEDO.GEODKHJCOEB.Clone();
			break;
		case BPLPGODEKHO.WeatherId:
			KCLNHFELMPA = FAGMGGJEEDO.KCLNHFELMPA.Clone();
			break;
		case BPLPGODEKHO.PlayerPos:
			OGHCMIFANDI = FAGMGGJEEDO.OGHCMIFANDI.Clone();
			break;
		case BPLPGODEKHO.ExploreElemCountUpdate:
			MNHOFMIKLMI = FAGMGGJEEDO.MNHOFMIKLMI.Clone();
			break;
		case BPLPGODEKHO.FullMapAoiEnd:
			JEJFOLKOFOI = FAGMGGJEEDO.JEJFOLKOFOI;
			break;
		case BPLPGODEKHO.TotalNpcs:
			KCMHGMAILNG = FAGMGGJEEDO.KCMHGMAILNG.Clone();
			break;
		case BPLPGODEKHO.QuestTargetEffectUpdate:
			NELCNPNKMOH = FAGMGGJEEDO.NELCNPNKMOH.Clone();
			break;
		case BPLPGODEKHO.DialogUpdate:
			LCGFDGLGDEL = FAGMGGJEEDO.LCGFDGLGDEL.Clone();
			break;
		case BPLPGODEKHO.NewGunUpdate:
			LGMKEPOPHJP = FAGMGGJEEDO.LGMKEPOPHJP.Clone();
			break;
		case BPLPGODEKHO.TalentInfo:
			CEFEFBPFNEF = FAGMGGJEEDO.CEFEFBPFNEF.Clone();
			break;
		case BPLPGODEKHO.Reward:
			NLDIEBOKMDP = FAGMGGJEEDO.NLDIEBOKMDP.Clone();
			break;
		case BPLPGODEKHO.NpcUpdate:
			FILJOJHILOM = FAGMGGJEEDO.FILJOJHILOM.Clone();
			break;
		case BPLPGODEKHO.GunUpdate:
			LEFJEEBIIHG = FAGMGGJEEDO.LEFJEEBIIHG.Clone();
			break;
		case BPLPGODEKHO.DailyReset:
			GDHOEJFAIDL = FAGMGGJEEDO.GDHOEJFAIDL;
			break;
		case BPLPGODEKHO.SpEventUpdate:
			KCAFHGDADMG = FAGMGGJEEDO.KCAFHGDADMG.Clone();
			break;
		case BPLPGODEKHO.DarkovTeleport:
			CCCJDKCEBEK = FAGMGGJEEDO.CCCJDKCEBEK.Clone();
			break;
		case BPLPGODEKHO.MonsterBuffsUpdate:
			FEFFIBAAMBD = FAGMGGJEEDO.FEFFIBAAMBD.Clone();
			break;
		case BPLPGODEKHO.MonsterBuffsRemove:
			GEMIOMCHDCF = FAGMGGJEEDO.GEMIOMCHDCF.Clone();
			break;
		case BPLPGODEKHO.TotalPoi:
			AFGDHECMHHH = FAGMGGJEEDO.AFGDHECMHHH.Clone();
			break;
		case BPLPGODEKHO.PoiSync:
			FCEFCECNGKH = FAGMGGJEEDO.FCEFCECNGKH.Clone();
			break;
		case BPLPGODEKHO.FreezeTime:
			PAEPOGDODLD = FAGMGGJEEDO.PAEPOGDODLD.Clone();
			break;
		case BPLPGODEKHO.FreezeTimeStoppedMs:
			BGJHMCOKDBD = FAGMGGJEEDO.BGJHMCOKDBD;
			break;
		case BPLPGODEKHO.PlayerPositionChange:
			GDCJCCBNPEO = FAGMGGJEEDO.GDCJCCBNPEO.Clone();
			break;
		case BPLPGODEKHO.LotteryDrop:
			EELOAIHMKKI = FAGMGGJEEDO.EELOAIHMKKI.Clone();
			break;
		case BPLPGODEKHO.StoreTimeFresh:
			DECEDDDPLJD = FAGMGGJEEDO.DECEDDDPLJD.Clone();
			break;
		case BPLPGODEKHO.TimeFreezeTotalFrames:
			MPKNMPAPMMA = FAGMGGJEEDO.MPKNMPAPMMA;
			break;
		case BPLPGODEKHO.InteractionUpdate:
			GHLFDEOCDDD = FAGMGGJEEDO.GHLFDEOCDDD.Clone();
			break;
		case BPLPGODEKHO.TimeFreezeState:
			CGPMOIILFHL = FAGMGGJEEDO.CGPMOIILFHL.Clone();
			break;
		case BPLPGODEKHO.RebornInfo:
			MDAMFOAPOHL = FAGMGGJEEDO.MDAMFOAPOHL.Clone();
			break;
		case BPLPGODEKHO.QuestRemove:
			MPPNPBHAIMF = FAGMGGJEEDO.MPPNPBHAIMF.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
