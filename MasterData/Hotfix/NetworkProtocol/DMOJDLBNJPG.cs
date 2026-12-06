using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DMOJDLBNJPG : IMessage<DMOJDLBNJPG>, IMessage, IEquatable<DMOJDLBNJPG>, IDeepCloneable<DMOJDLBNJPG>, IBufferMessage
{
	public enum DPFBDAGEDHP
	{
		None,
		RubyShop,
		NewbeeQuestV2,
		FreeSkin,
		CheckInAnniversary,
		ActivityNewSystem,
		SkinBargain,
		Lottery,
		CandyCatchData,
		CardFlipData,
		ActivityCake,
		ActivityDelaySignIn,
		LotteryV2,
		EventReset,
		ThreeDimensionsAmo,
		Guiding,
		AmoTesco,
		BpTeam,
		ChatacterRerun
	}

	private static readonly MessageParser<DMOJDLBNJPG> MMNJJHHIGGP = new MessageParser<DMOJDLBNJPG>(() => new DMOJDLBNJPG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AMADAKBKADE = 1;

	public const int PGKBKLBHKIK = 2;

	public const int FOKFDMKEADD = 3;

	public const int KAEOHKCNJMA = 4;

	public const int KHLEBEAKEEA = 5;

	public const int CLMFLJFOMIN = 6;

	public const int CCOCJHECLBP = 7;

	public const int CKJDPONBPBP = 8;

	public const int CIGBCEJADIC = 9;

	public const int DIPJACLLKEC = 10;

	public const int ILALDHKPCOP = 11;

	public const int LNNNLHACAML = 12;

	public const int ECGIMDILJNF = 13;

	public const int PJAOODAJAFG = 14;

	public const int NOLKECKCCLH = 15;

	public const int GIKEIAOHNPI = 16;

	public const int ADJOOBKGBHP = 17;

	public const int NHFMNIDBOED = 18;

	private object GCLLJHHELEJ;

	private DPFBDAGEDHP BPMHIKAJHCM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DMOJDLBNJPG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(1);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EDAKMOCIJEB HBFBDAKFEFB
	{
		get
		{
			if (BPMHIKAJHCM != DPFBDAGEDHP.RubyShop)
			{
				return null;
			}
			return (EDAKMOCIJEB)GCLLJHHELEJ;
		}
		set
		{
			GCLLJHHELEJ = value;
			BPMHIKAJHCM = ((value != null) ? DPFBDAGEDHP.RubyShop : DPFBDAGEDHP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KDAHCAJMLEB FDFDKFNEEMN
	{
		get
		{
			if (BPMHIKAJHCM != DPFBDAGEDHP.NewbeeQuestV2)
			{
				return null;
			}
			return (KDAHCAJMLEB)GCLLJHHELEJ;
		}
		set
		{
			GCLLJHHELEJ = value;
			BPMHIKAJHCM = ((value != null) ? DPFBDAGEDHP.NewbeeQuestV2 : DPFBDAGEDHP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FJMHPGEDGEM JHIDNMOHFNO
	{
		get
		{
			if (BPMHIKAJHCM != DPFBDAGEDHP.FreeSkin)
			{
				return null;
			}
			return (FJMHPGEDGEM)GCLLJHHELEJ;
		}
		set
		{
			GCLLJHHELEJ = value;
			BPMHIKAJHCM = ((value != null) ? DPFBDAGEDHP.FreeSkin : DPFBDAGEDHP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BPIHNALDMLA KOHEOBLGMBH
	{
		get
		{
			if (BPMHIKAJHCM != DPFBDAGEDHP.CheckInAnniversary)
			{
				return null;
			}
			return (BPIHNALDMLA)GCLLJHHELEJ;
		}
		set
		{
			GCLLJHHELEJ = value;
			BPMHIKAJHCM = ((value != null) ? DPFBDAGEDHP.CheckInAnniversary : DPFBDAGEDHP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BGDMIGLJADM AJIBAANNIIC
	{
		get
		{
			if (BPMHIKAJHCM != DPFBDAGEDHP.ActivityNewSystem)
			{
				return null;
			}
			return (BGDMIGLJADM)GCLLJHHELEJ;
		}
		set
		{
			GCLLJHHELEJ = value;
			BPMHIKAJHCM = ((value != null) ? DPFBDAGEDHP.ActivityNewSystem : DPFBDAGEDHP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EFDNPMPHOHD BLEMHNHAAPF
	{
		get
		{
			if (BPMHIKAJHCM != DPFBDAGEDHP.SkinBargain)
			{
				return null;
			}
			return (EFDNPMPHOHD)GCLLJHHELEJ;
		}
		set
		{
			GCLLJHHELEJ = value;
			BPMHIKAJHCM = ((value != null) ? DPFBDAGEDHP.SkinBargain : DPFBDAGEDHP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JGDIIPFEFFA CHFCNCABMBO
	{
		get
		{
			if (BPMHIKAJHCM != DPFBDAGEDHP.Lottery)
			{
				return null;
			}
			return (JGDIIPFEFFA)GCLLJHHELEJ;
		}
		set
		{
			GCLLJHHELEJ = value;
			BPMHIKAJHCM = ((value != null) ? DPFBDAGEDHP.Lottery : DPFBDAGEDHP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HODKCDNNKCG FIPLAJEDBHI
	{
		get
		{
			if (BPMHIKAJHCM != DPFBDAGEDHP.CandyCatchData)
			{
				return null;
			}
			return (HODKCDNNKCG)GCLLJHHELEJ;
		}
		set
		{
			GCLLJHHELEJ = value;
			BPMHIKAJHCM = ((value != null) ? DPFBDAGEDHP.CandyCatchData : DPFBDAGEDHP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BIJEFKJBKGI EOPPDDPFHHN
	{
		get
		{
			if (BPMHIKAJHCM != DPFBDAGEDHP.CardFlipData)
			{
				return null;
			}
			return (BIJEFKJBKGI)GCLLJHHELEJ;
		}
		set
		{
			GCLLJHHELEJ = value;
			BPMHIKAJHCM = ((value != null) ? DPFBDAGEDHP.CardFlipData : DPFBDAGEDHP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HOALCKMGCJI CCBIKPHFFFF
	{
		get
		{
			if (BPMHIKAJHCM != DPFBDAGEDHP.ActivityCake)
			{
				return null;
			}
			return (HOALCKMGCJI)GCLLJHHELEJ;
		}
		set
		{
			GCLLJHHELEJ = value;
			BPMHIKAJHCM = ((value != null) ? DPFBDAGEDHP.ActivityCake : DPFBDAGEDHP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PMOOLKJFINH BAJPKBODDHE
	{
		get
		{
			if (BPMHIKAJHCM != DPFBDAGEDHP.ActivityDelaySignIn)
			{
				return null;
			}
			return (PMOOLKJFINH)GCLLJHHELEJ;
		}
		set
		{
			GCLLJHHELEJ = value;
			BPMHIKAJHCM = ((value != null) ? DPFBDAGEDHP.ActivityDelaySignIn : DPFBDAGEDHP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KNHFJHIKNKD FDOLGNHIPEI
	{
		get
		{
			if (BPMHIKAJHCM != DPFBDAGEDHP.LotteryV2)
			{
				return null;
			}
			return (KNHFJHIKNKD)GCLLJHHELEJ;
		}
		set
		{
			GCLLJHHELEJ = value;
			BPMHIKAJHCM = ((value != null) ? DPFBDAGEDHP.LotteryV2 : DPFBDAGEDHP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GDGAPMBJICO BFIHEDPANMC
	{
		get
		{
			if (BPMHIKAJHCM != DPFBDAGEDHP.EventReset)
			{
				return null;
			}
			return (GDGAPMBJICO)GCLLJHHELEJ;
		}
		set
		{
			GCLLJHHELEJ = value;
			BPMHIKAJHCM = ((value != null) ? DPFBDAGEDHP.EventReset : DPFBDAGEDHP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CLKILLAOIBE JFKMEFHNEOL
	{
		get
		{
			if (BPMHIKAJHCM != DPFBDAGEDHP.ThreeDimensionsAmo)
			{
				return null;
			}
			return (CLKILLAOIBE)GCLLJHHELEJ;
		}
		set
		{
			GCLLJHHELEJ = value;
			BPMHIKAJHCM = ((value != null) ? DPFBDAGEDHP.ThreeDimensionsAmo : DPFBDAGEDHP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CCKNFKLCBEB GEJDGOIFPAN
	{
		get
		{
			if (BPMHIKAJHCM != DPFBDAGEDHP.Guiding)
			{
				return null;
			}
			return (CCKNFKLCBEB)GCLLJHHELEJ;
		}
		set
		{
			GCLLJHHELEJ = value;
			BPMHIKAJHCM = ((value != null) ? DPFBDAGEDHP.Guiding : DPFBDAGEDHP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BDFAHDLLOPI AOEHMMCDKAJ
	{
		get
		{
			if (BPMHIKAJHCM != DPFBDAGEDHP.AmoTesco)
			{
				return null;
			}
			return (BDFAHDLLOPI)GCLLJHHELEJ;
		}
		set
		{
			GCLLJHHELEJ = value;
			BPMHIKAJHCM = ((value != null) ? DPFBDAGEDHP.AmoTesco : DPFBDAGEDHP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HPGFGHDACOG NAGBFICNDPB
	{
		get
		{
			if (BPMHIKAJHCM != DPFBDAGEDHP.BpTeam)
			{
				return null;
			}
			return (HPGFGHDACOG)GCLLJHHELEJ;
		}
		set
		{
			GCLLJHHELEJ = value;
			BPMHIKAJHCM = ((value != null) ? DPFBDAGEDHP.BpTeam : DPFBDAGEDHP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LGHPCGMCIKN ACIBFEEPKDL
	{
		get
		{
			if (BPMHIKAJHCM != DPFBDAGEDHP.ChatacterRerun)
			{
				return null;
			}
			return (LGHPCGMCIKN)GCLLJHHELEJ;
		}
		set
		{
			GCLLJHHELEJ = value;
			BPMHIKAJHCM = ((value != null) ? DPFBDAGEDHP.ChatacterRerun : DPFBDAGEDHP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DPFBDAGEDHP HPEAILNKKEO => BPMHIKAJHCM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DMOJDLBNJPG);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DMOJDLBNJPG()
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
	public DMOJDLBNJPG Clone()
	{
		return new DMOJDLBNJPG(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BPMHIKAJHCM == DPFBDAGEDHP.RubyShop)
		{
			num ^= HBFBDAKFEFB.GetHashCode();
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.NewbeeQuestV2)
		{
			num ^= FDFDKFNEEMN.GetHashCode();
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.FreeSkin)
		{
			num ^= JHIDNMOHFNO.GetHashCode();
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.CheckInAnniversary)
		{
			num ^= KOHEOBLGMBH.GetHashCode();
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.ActivityNewSystem)
		{
			num ^= AJIBAANNIIC.GetHashCode();
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.SkinBargain)
		{
			num ^= BLEMHNHAAPF.GetHashCode();
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.Lottery)
		{
			num ^= CHFCNCABMBO.GetHashCode();
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.CandyCatchData)
		{
			num ^= FIPLAJEDBHI.GetHashCode();
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.CardFlipData)
		{
			num ^= EOPPDDPFHHN.GetHashCode();
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.ActivityCake)
		{
			num ^= CCBIKPHFFFF.GetHashCode();
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.ActivityDelaySignIn)
		{
			num ^= BAJPKBODDHE.GetHashCode();
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.LotteryV2)
		{
			num ^= FDOLGNHIPEI.GetHashCode();
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.EventReset)
		{
			num ^= BFIHEDPANMC.GetHashCode();
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.ThreeDimensionsAmo)
		{
			num ^= JFKMEFHNEOL.GetHashCode();
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.Guiding)
		{
			num ^= GEJDGOIFPAN.GetHashCode();
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.AmoTesco)
		{
			num ^= AOEHMMCDKAJ.GetHashCode();
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.BpTeam)
		{
			num ^= NAGBFICNDPB.GetHashCode();
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.ChatacterRerun)
		{
			num ^= ACIBFEEPKDL.GetHashCode();
		}
		num ^= (int)BPMHIKAJHCM;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DMOJDLBNJPG(DMOJDLBNJPG FAGMGGJEEDO)
		: this()
	{
		switch (FAGMGGJEEDO.HPEAILNKKEO)
		{
		case DPFBDAGEDHP.RubyShop:
			HBFBDAKFEFB = FAGMGGJEEDO.HBFBDAKFEFB.Clone();
			break;
		case DPFBDAGEDHP.NewbeeQuestV2:
			FDFDKFNEEMN = FAGMGGJEEDO.FDFDKFNEEMN.Clone();
			break;
		case DPFBDAGEDHP.FreeSkin:
			JHIDNMOHFNO = FAGMGGJEEDO.JHIDNMOHFNO.Clone();
			break;
		case DPFBDAGEDHP.CheckInAnniversary:
			KOHEOBLGMBH = FAGMGGJEEDO.KOHEOBLGMBH.Clone();
			break;
		case DPFBDAGEDHP.ActivityNewSystem:
			AJIBAANNIIC = FAGMGGJEEDO.AJIBAANNIIC.Clone();
			break;
		case DPFBDAGEDHP.SkinBargain:
			BLEMHNHAAPF = FAGMGGJEEDO.BLEMHNHAAPF.Clone();
			break;
		case DPFBDAGEDHP.Lottery:
			CHFCNCABMBO = FAGMGGJEEDO.CHFCNCABMBO.Clone();
			break;
		case DPFBDAGEDHP.CandyCatchData:
			FIPLAJEDBHI = FAGMGGJEEDO.FIPLAJEDBHI.Clone();
			break;
		case DPFBDAGEDHP.CardFlipData:
			EOPPDDPFHHN = FAGMGGJEEDO.EOPPDDPFHHN.Clone();
			break;
		case DPFBDAGEDHP.ActivityCake:
			CCBIKPHFFFF = FAGMGGJEEDO.CCBIKPHFFFF.Clone();
			break;
		case DPFBDAGEDHP.ActivityDelaySignIn:
			BAJPKBODDHE = FAGMGGJEEDO.BAJPKBODDHE.Clone();
			break;
		case DPFBDAGEDHP.LotteryV2:
			FDOLGNHIPEI = FAGMGGJEEDO.FDOLGNHIPEI.Clone();
			break;
		case DPFBDAGEDHP.EventReset:
			BFIHEDPANMC = FAGMGGJEEDO.BFIHEDPANMC.Clone();
			break;
		case DPFBDAGEDHP.ThreeDimensionsAmo:
			JFKMEFHNEOL = FAGMGGJEEDO.JFKMEFHNEOL.Clone();
			break;
		case DPFBDAGEDHP.Guiding:
			GEJDGOIFPAN = FAGMGGJEEDO.GEJDGOIFPAN.Clone();
			break;
		case DPFBDAGEDHP.AmoTesco:
			AOEHMMCDKAJ = FAGMGGJEEDO.AOEHMMCDKAJ.Clone();
			break;
		case DPFBDAGEDHP.BpTeam:
			NAGBFICNDPB = FAGMGGJEEDO.NAGBFICNDPB.Clone();
			break;
		case DPFBDAGEDHP.ChatacterRerun:
			ACIBFEEPKDL = FAGMGGJEEDO.ACIBFEEPKDL.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BPMHIKAJHCM == DPFBDAGEDHP.RubyShop)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(HBFBDAKFEFB);
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.NewbeeQuestV2)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(FDFDKFNEEMN);
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.FreeSkin)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(JHIDNMOHFNO);
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.CheckInAnniversary)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(KOHEOBLGMBH);
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.ActivityNewSystem)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(AJIBAANNIIC);
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.SkinBargain)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(BLEMHNHAAPF);
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.Lottery)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(CHFCNCABMBO);
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.CandyCatchData)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(FIPLAJEDBHI);
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.CardFlipData)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(EOPPDDPFHHN);
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.ActivityCake)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(CCBIKPHFFFF);
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.ActivityDelaySignIn)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(BAJPKBODDHE);
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.LotteryV2)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(FDOLGNHIPEI);
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.EventReset)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteMessage(BFIHEDPANMC);
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.ThreeDimensionsAmo)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteMessage(JFKMEFHNEOL);
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.Guiding)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteMessage(GEJDGOIFPAN);
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.AmoTesco)
		{
			PIDKCNDGKEF.WriteRawTag(130, 1);
			PIDKCNDGKEF.WriteMessage(AOEHMMCDKAJ);
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.BpTeam)
		{
			PIDKCNDGKEF.WriteRawTag(138, 1);
			PIDKCNDGKEF.WriteMessage(NAGBFICNDPB);
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.ChatacterRerun)
		{
			PIDKCNDGKEF.WriteRawTag(146, 1);
			PIDKCNDGKEF.WriteMessage(ACIBFEEPKDL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
				EDAKMOCIJEB eDAKMOCIJEB = new EDAKMOCIJEB();
				if (BPMHIKAJHCM == DPFBDAGEDHP.RubyShop)
				{
					eDAKMOCIJEB.MergeFrom(HBFBDAKFEFB);
				}
				NJLELAOLJLP.ReadMessage(eDAKMOCIJEB);
				HBFBDAKFEFB = eDAKMOCIJEB;
				break;
			}
			case 18u:
			{
				KDAHCAJMLEB kDAHCAJMLEB = new KDAHCAJMLEB();
				if (BPMHIKAJHCM == DPFBDAGEDHP.NewbeeQuestV2)
				{
					kDAHCAJMLEB.MergeFrom(FDFDKFNEEMN);
				}
				NJLELAOLJLP.ReadMessage(kDAHCAJMLEB);
				FDFDKFNEEMN = kDAHCAJMLEB;
				break;
			}
			case 26u:
			{
				FJMHPGEDGEM fJMHPGEDGEM = new FJMHPGEDGEM();
				if (BPMHIKAJHCM == DPFBDAGEDHP.FreeSkin)
				{
					fJMHPGEDGEM.MergeFrom(JHIDNMOHFNO);
				}
				NJLELAOLJLP.ReadMessage(fJMHPGEDGEM);
				JHIDNMOHFNO = fJMHPGEDGEM;
				break;
			}
			case 34u:
			{
				BPIHNALDMLA bPIHNALDMLA = new BPIHNALDMLA();
				if (BPMHIKAJHCM == DPFBDAGEDHP.CheckInAnniversary)
				{
					bPIHNALDMLA.MergeFrom(KOHEOBLGMBH);
				}
				NJLELAOLJLP.ReadMessage(bPIHNALDMLA);
				KOHEOBLGMBH = bPIHNALDMLA;
				break;
			}
			case 42u:
			{
				BGDMIGLJADM bGDMIGLJADM = new BGDMIGLJADM();
				if (BPMHIKAJHCM == DPFBDAGEDHP.ActivityNewSystem)
				{
					bGDMIGLJADM.MergeFrom(AJIBAANNIIC);
				}
				NJLELAOLJLP.ReadMessage(bGDMIGLJADM);
				AJIBAANNIIC = bGDMIGLJADM;
				break;
			}
			case 50u:
			{
				EFDNPMPHOHD eFDNPMPHOHD = new EFDNPMPHOHD();
				if (BPMHIKAJHCM == DPFBDAGEDHP.SkinBargain)
				{
					eFDNPMPHOHD.MergeFrom(BLEMHNHAAPF);
				}
				NJLELAOLJLP.ReadMessage(eFDNPMPHOHD);
				BLEMHNHAAPF = eFDNPMPHOHD;
				break;
			}
			case 58u:
			{
				JGDIIPFEFFA jGDIIPFEFFA = new JGDIIPFEFFA();
				if (BPMHIKAJHCM == DPFBDAGEDHP.Lottery)
				{
					jGDIIPFEFFA.MergeFrom(CHFCNCABMBO);
				}
				NJLELAOLJLP.ReadMessage(jGDIIPFEFFA);
				CHFCNCABMBO = jGDIIPFEFFA;
				break;
			}
			case 66u:
			{
				HODKCDNNKCG hODKCDNNKCG = new HODKCDNNKCG();
				if (BPMHIKAJHCM == DPFBDAGEDHP.CandyCatchData)
				{
					hODKCDNNKCG.MergeFrom(FIPLAJEDBHI);
				}
				NJLELAOLJLP.ReadMessage(hODKCDNNKCG);
				FIPLAJEDBHI = hODKCDNNKCG;
				break;
			}
			case 74u:
			{
				BIJEFKJBKGI bIJEFKJBKGI = new BIJEFKJBKGI();
				if (BPMHIKAJHCM == DPFBDAGEDHP.CardFlipData)
				{
					bIJEFKJBKGI.MergeFrom(EOPPDDPFHHN);
				}
				NJLELAOLJLP.ReadMessage(bIJEFKJBKGI);
				EOPPDDPFHHN = bIJEFKJBKGI;
				break;
			}
			case 82u:
			{
				HOALCKMGCJI hOALCKMGCJI = new HOALCKMGCJI();
				if (BPMHIKAJHCM == DPFBDAGEDHP.ActivityCake)
				{
					hOALCKMGCJI.MergeFrom(CCBIKPHFFFF);
				}
				NJLELAOLJLP.ReadMessage(hOALCKMGCJI);
				CCBIKPHFFFF = hOALCKMGCJI;
				break;
			}
			case 90u:
			{
				PMOOLKJFINH pMOOLKJFINH = new PMOOLKJFINH();
				if (BPMHIKAJHCM == DPFBDAGEDHP.ActivityDelaySignIn)
				{
					pMOOLKJFINH.MergeFrom(BAJPKBODDHE);
				}
				NJLELAOLJLP.ReadMessage(pMOOLKJFINH);
				BAJPKBODDHE = pMOOLKJFINH;
				break;
			}
			case 98u:
			{
				KNHFJHIKNKD kNHFJHIKNKD = new KNHFJHIKNKD();
				if (BPMHIKAJHCM == DPFBDAGEDHP.LotteryV2)
				{
					kNHFJHIKNKD.MergeFrom(FDOLGNHIPEI);
				}
				NJLELAOLJLP.ReadMessage(kNHFJHIKNKD);
				FDOLGNHIPEI = kNHFJHIKNKD;
				break;
			}
			case 106u:
			{
				GDGAPMBJICO gDGAPMBJICO = new GDGAPMBJICO();
				if (BPMHIKAJHCM == DPFBDAGEDHP.EventReset)
				{
					gDGAPMBJICO.MergeFrom(BFIHEDPANMC);
				}
				NJLELAOLJLP.ReadMessage(gDGAPMBJICO);
				BFIHEDPANMC = gDGAPMBJICO;
				break;
			}
			case 114u:
			{
				CLKILLAOIBE cLKILLAOIBE = new CLKILLAOIBE();
				if (BPMHIKAJHCM == DPFBDAGEDHP.ThreeDimensionsAmo)
				{
					cLKILLAOIBE.MergeFrom(JFKMEFHNEOL);
				}
				NJLELAOLJLP.ReadMessage(cLKILLAOIBE);
				JFKMEFHNEOL = cLKILLAOIBE;
				break;
			}
			case 122u:
			{
				CCKNFKLCBEB cCKNFKLCBEB = new CCKNFKLCBEB();
				if (BPMHIKAJHCM == DPFBDAGEDHP.Guiding)
				{
					cCKNFKLCBEB.MergeFrom(GEJDGOIFPAN);
				}
				NJLELAOLJLP.ReadMessage(cCKNFKLCBEB);
				GEJDGOIFPAN = cCKNFKLCBEB;
				break;
			}
			case 130u:
			{
				BDFAHDLLOPI bDFAHDLLOPI = new BDFAHDLLOPI();
				if (BPMHIKAJHCM == DPFBDAGEDHP.AmoTesco)
				{
					bDFAHDLLOPI.MergeFrom(AOEHMMCDKAJ);
				}
				NJLELAOLJLP.ReadMessage(bDFAHDLLOPI);
				AOEHMMCDKAJ = bDFAHDLLOPI;
				break;
			}
			case 138u:
			{
				HPGFGHDACOG hPGFGHDACOG = new HPGFGHDACOG();
				if (BPMHIKAJHCM == DPFBDAGEDHP.BpTeam)
				{
					hPGFGHDACOG.MergeFrom(NAGBFICNDPB);
				}
				NJLELAOLJLP.ReadMessage(hPGFGHDACOG);
				NAGBFICNDPB = hPGFGHDACOG;
				break;
			}
			case 146u:
			{
				LGHPCGMCIKN lGHPCGMCIKN = new LGHPCGMCIKN();
				if (BPMHIKAJHCM == DPFBDAGEDHP.ChatacterRerun)
				{
					lGHPCGMCIKN.MergeFrom(ACIBFEEPKDL);
				}
				NJLELAOLJLP.ReadMessage(lGHPCGMCIKN);
				ACIBFEEPKDL = lGHPCGMCIKN;
				break;
			}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BPMHIKAJHCM == DPFBDAGEDHP.RubyShop)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HBFBDAKFEFB);
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.NewbeeQuestV2)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FDFDKFNEEMN);
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.FreeSkin)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JHIDNMOHFNO);
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.CheckInAnniversary)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KOHEOBLGMBH);
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.ActivityNewSystem)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AJIBAANNIIC);
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.SkinBargain)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BLEMHNHAAPF);
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.Lottery)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CHFCNCABMBO);
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.CandyCatchData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FIPLAJEDBHI);
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.CardFlipData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EOPPDDPFHHN);
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.ActivityCake)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CCBIKPHFFFF);
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.ActivityDelaySignIn)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BAJPKBODDHE);
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.LotteryV2)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FDOLGNHIPEI);
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.EventReset)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BFIHEDPANMC);
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.ThreeDimensionsAmo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JFKMEFHNEOL);
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.Guiding)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GEJDGOIFPAN);
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.AmoTesco)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(AOEHMMCDKAJ);
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.BpTeam)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NAGBFICNDPB);
		}
		if (BPMHIKAJHCM == DPFBDAGEDHP.ChatacterRerun)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(ACIBFEEPKDL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DMOJDLBNJPG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		switch (FAGMGGJEEDO.HPEAILNKKEO)
		{
		case DPFBDAGEDHP.RubyShop:
			if (HBFBDAKFEFB == null)
			{
				HBFBDAKFEFB = new EDAKMOCIJEB();
			}
			HBFBDAKFEFB.MergeFrom(FAGMGGJEEDO.HBFBDAKFEFB);
			break;
		case DPFBDAGEDHP.NewbeeQuestV2:
			if (FDFDKFNEEMN == null)
			{
				FDFDKFNEEMN = new KDAHCAJMLEB();
			}
			FDFDKFNEEMN.MergeFrom(FAGMGGJEEDO.FDFDKFNEEMN);
			break;
		case DPFBDAGEDHP.FreeSkin:
			if (JHIDNMOHFNO == null)
			{
				JHIDNMOHFNO = new FJMHPGEDGEM();
			}
			JHIDNMOHFNO.MergeFrom(FAGMGGJEEDO.JHIDNMOHFNO);
			break;
		case DPFBDAGEDHP.CheckInAnniversary:
			if (KOHEOBLGMBH == null)
			{
				KOHEOBLGMBH = new BPIHNALDMLA();
			}
			KOHEOBLGMBH.MergeFrom(FAGMGGJEEDO.KOHEOBLGMBH);
			break;
		case DPFBDAGEDHP.ActivityNewSystem:
			if (AJIBAANNIIC == null)
			{
				AJIBAANNIIC = new BGDMIGLJADM();
			}
			AJIBAANNIIC.MergeFrom(FAGMGGJEEDO.AJIBAANNIIC);
			break;
		case DPFBDAGEDHP.SkinBargain:
			if (BLEMHNHAAPF == null)
			{
				BLEMHNHAAPF = new EFDNPMPHOHD();
			}
			BLEMHNHAAPF.MergeFrom(FAGMGGJEEDO.BLEMHNHAAPF);
			break;
		case DPFBDAGEDHP.Lottery:
			if (CHFCNCABMBO == null)
			{
				CHFCNCABMBO = new JGDIIPFEFFA();
			}
			CHFCNCABMBO.MergeFrom(FAGMGGJEEDO.CHFCNCABMBO);
			break;
		case DPFBDAGEDHP.CandyCatchData:
			if (FIPLAJEDBHI == null)
			{
				FIPLAJEDBHI = new HODKCDNNKCG();
			}
			FIPLAJEDBHI.MergeFrom(FAGMGGJEEDO.FIPLAJEDBHI);
			break;
		case DPFBDAGEDHP.CardFlipData:
			if (EOPPDDPFHHN == null)
			{
				EOPPDDPFHHN = new BIJEFKJBKGI();
			}
			EOPPDDPFHHN.MergeFrom(FAGMGGJEEDO.EOPPDDPFHHN);
			break;
		case DPFBDAGEDHP.ActivityCake:
			if (CCBIKPHFFFF == null)
			{
				CCBIKPHFFFF = new HOALCKMGCJI();
			}
			CCBIKPHFFFF.MergeFrom(FAGMGGJEEDO.CCBIKPHFFFF);
			break;
		case DPFBDAGEDHP.ActivityDelaySignIn:
			if (BAJPKBODDHE == null)
			{
				BAJPKBODDHE = new PMOOLKJFINH();
			}
			BAJPKBODDHE.MergeFrom(FAGMGGJEEDO.BAJPKBODDHE);
			break;
		case DPFBDAGEDHP.LotteryV2:
			if (FDOLGNHIPEI == null)
			{
				FDOLGNHIPEI = new KNHFJHIKNKD();
			}
			FDOLGNHIPEI.MergeFrom(FAGMGGJEEDO.FDOLGNHIPEI);
			break;
		case DPFBDAGEDHP.EventReset:
			if (BFIHEDPANMC == null)
			{
				BFIHEDPANMC = new GDGAPMBJICO();
			}
			BFIHEDPANMC.MergeFrom(FAGMGGJEEDO.BFIHEDPANMC);
			break;
		case DPFBDAGEDHP.ThreeDimensionsAmo:
			if (JFKMEFHNEOL == null)
			{
				JFKMEFHNEOL = new CLKILLAOIBE();
			}
			JFKMEFHNEOL.MergeFrom(FAGMGGJEEDO.JFKMEFHNEOL);
			break;
		case DPFBDAGEDHP.Guiding:
			if (GEJDGOIFPAN == null)
			{
				GEJDGOIFPAN = new CCKNFKLCBEB();
			}
			GEJDGOIFPAN.MergeFrom(FAGMGGJEEDO.GEJDGOIFPAN);
			break;
		case DPFBDAGEDHP.AmoTesco:
			if (AOEHMMCDKAJ == null)
			{
				AOEHMMCDKAJ = new BDFAHDLLOPI();
			}
			AOEHMMCDKAJ.MergeFrom(FAGMGGJEEDO.AOEHMMCDKAJ);
			break;
		case DPFBDAGEDHP.BpTeam:
			if (NAGBFICNDPB == null)
			{
				NAGBFICNDPB = new HPGFGHDACOG();
			}
			NAGBFICNDPB.MergeFrom(FAGMGGJEEDO.NAGBFICNDPB);
			break;
		case DPFBDAGEDHP.ChatacterRerun:
			if (ACIBFEEPKDL == null)
			{
				ACIBFEEPKDL = new LGHPCGMCIKN();
			}
			ACIBFEEPKDL.MergeFrom(FAGMGGJEEDO.ACIBFEEPKDL);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void JGGIAOPONIC()
	{
		BPMHIKAJHCM = DPFBDAGEDHP.None;
		GCLLJHHELEJ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DMOJDLBNJPG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(HBFBDAKFEFB, FAGMGGJEEDO.HBFBDAKFEFB))
		{
			return false;
		}
		if (!object.Equals(FDFDKFNEEMN, FAGMGGJEEDO.FDFDKFNEEMN))
		{
			return false;
		}
		if (!object.Equals(JHIDNMOHFNO, FAGMGGJEEDO.JHIDNMOHFNO))
		{
			return false;
		}
		if (!object.Equals(KOHEOBLGMBH, FAGMGGJEEDO.KOHEOBLGMBH))
		{
			return false;
		}
		if (!object.Equals(AJIBAANNIIC, FAGMGGJEEDO.AJIBAANNIIC))
		{
			return false;
		}
		if (!object.Equals(BLEMHNHAAPF, FAGMGGJEEDO.BLEMHNHAAPF))
		{
			return false;
		}
		if (!object.Equals(CHFCNCABMBO, FAGMGGJEEDO.CHFCNCABMBO))
		{
			return false;
		}
		if (!object.Equals(FIPLAJEDBHI, FAGMGGJEEDO.FIPLAJEDBHI))
		{
			return false;
		}
		if (!object.Equals(EOPPDDPFHHN, FAGMGGJEEDO.EOPPDDPFHHN))
		{
			return false;
		}
		if (!object.Equals(CCBIKPHFFFF, FAGMGGJEEDO.CCBIKPHFFFF))
		{
			return false;
		}
		if (!object.Equals(BAJPKBODDHE, FAGMGGJEEDO.BAJPKBODDHE))
		{
			return false;
		}
		if (!object.Equals(FDOLGNHIPEI, FAGMGGJEEDO.FDOLGNHIPEI))
		{
			return false;
		}
		if (!object.Equals(BFIHEDPANMC, FAGMGGJEEDO.BFIHEDPANMC))
		{
			return false;
		}
		if (!object.Equals(JFKMEFHNEOL, FAGMGGJEEDO.JFKMEFHNEOL))
		{
			return false;
		}
		if (!object.Equals(GEJDGOIFPAN, FAGMGGJEEDO.GEJDGOIFPAN))
		{
			return false;
		}
		if (!object.Equals(AOEHMMCDKAJ, FAGMGGJEEDO.AOEHMMCDKAJ))
		{
			return false;
		}
		if (!object.Equals(NAGBFICNDPB, FAGMGGJEEDO.NAGBFICNDPB))
		{
			return false;
		}
		if (!object.Equals(ACIBFEEPKDL, FAGMGGJEEDO.ACIBFEEPKDL))
		{
			return false;
		}
		if (HPEAILNKKEO != FAGMGGJEEDO.HPEAILNKKEO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
