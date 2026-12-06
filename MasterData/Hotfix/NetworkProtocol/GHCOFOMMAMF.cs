using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GHCOFOMMAMF : IMessage<GHCOFOMMAMF>, IMessage, IEquatable<GHCOFOMMAMF>, IDeepCloneable<GHCOFOMMAMF>, IBufferMessage
{
	public enum KMPKBBIBDGA
	{
		None,
		UniteBrief,
		MythicHardBrief,
		HeroMark,
		EventEndlessTowerBrief,
		TargetBossBrief
	}

	private static readonly MessageParser<GHCOFOMMAMF> MMNJJHHIGGP = new MessageParser<GHCOFOMMAMF>(() => new GHCOFOMMAMF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MPKLIPGPJNL = 1;

	public const int GOFPMEGJICM = 2;

	public const int ONDDPBEGMJG = 3;

	public const int LJIOILGGOFN = 4;

	public const int OBONOHCNEMN = 5;

	private object NEOAFFKAGNG;

	private KMPKBBIBDGA KCKMMBDNHIC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GHCOFOMMAMF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SystemReflection.Descriptor.MessageTypes.get_Item(35);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FAKAOGGEFPN.CGIHJFDIONO.NNPIDKNCADO ACGDJJFPCCH
	{
		get
		{
			if (KCKMMBDNHIC != KMPKBBIBDGA.UniteBrief)
			{
				return null;
			}
			return (FAKAOGGEFPN.CGIHJFDIONO.NNPIDKNCADO)NEOAFFKAGNG;
		}
		set
		{
			NEOAFFKAGNG = value;
			KCKMMBDNHIC = ((value != null) ? KMPKBBIBDGA.UniteBrief : KMPKBBIBDGA.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FAKAOGGEFPN.CGIHJFDIONO.NBMFGBNKIOB FFHPLHJBIJE
	{
		get
		{
			if (KCKMMBDNHIC != KMPKBBIBDGA.MythicHardBrief)
			{
				return null;
			}
			return (FAKAOGGEFPN.CGIHJFDIONO.NBMFGBNKIOB)NEOAFFKAGNG;
		}
		set
		{
			NEOAFFKAGNG = value;
			KCKMMBDNHIC = ((value != null) ? KMPKBBIBDGA.MythicHardBrief : KMPKBBIBDGA.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MOKFJOKFICG KMBKBHEANKH
	{
		get
		{
			if (KCKMMBDNHIC != KMPKBBIBDGA.HeroMark)
			{
				return null;
			}
			return (MOKFJOKFICG)NEOAFFKAGNG;
		}
		set
		{
			NEOAFFKAGNG = value;
			KCKMMBDNHIC = ((value != null) ? KMPKBBIBDGA.HeroMark : KMPKBBIBDGA.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FAKAOGGEFPN.CGIHJFDIONO.JGCJKKBPNEB KKNPGKGLPOJ
	{
		get
		{
			if (KCKMMBDNHIC != KMPKBBIBDGA.EventEndlessTowerBrief)
			{
				return null;
			}
			return (FAKAOGGEFPN.CGIHJFDIONO.JGCJKKBPNEB)NEOAFFKAGNG;
		}
		set
		{
			NEOAFFKAGNG = value;
			KCKMMBDNHIC = ((value != null) ? KMPKBBIBDGA.EventEndlessTowerBrief : KMPKBBIBDGA.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LBLBDBAFGHJ.MKPBKKAMJMC.FGMKCLKNKJH LNDJOOIPIMM
	{
		get
		{
			if (KCKMMBDNHIC != KMPKBBIBDGA.TargetBossBrief)
			{
				return null;
			}
			return (LBLBDBAFGHJ.MKPBKKAMJMC.FGMKCLKNKJH)NEOAFFKAGNG;
		}
		set
		{
			NEOAFFKAGNG = value;
			KCKMMBDNHIC = ((value != null) ? KMPKBBIBDGA.TargetBossBrief : KMPKBBIBDGA.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KMPKBBIBDGA GMGDNHHGALM => KCKMMBDNHIC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (KCKMMBDNHIC == KMPKBBIBDGA.UniteBrief)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ACGDJJFPCCH);
		}
		if (KCKMMBDNHIC == KMPKBBIBDGA.MythicHardBrief)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FFHPLHJBIJE);
		}
		if (KCKMMBDNHIC == KMPKBBIBDGA.HeroMark)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KMBKBHEANKH);
		}
		if (KCKMMBDNHIC == KMPKBBIBDGA.EventEndlessTowerBrief)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KKNPGKGLPOJ);
		}
		if (KCKMMBDNHIC == KMPKBBIBDGA.TargetBossBrief)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LNDJOOIPIMM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GHCOFOMMAMF()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GHCOFOMMAMF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GHCOFOMMAMF Clone()
	{
		return new GHCOFOMMAMF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KCKMMBDNHIC == KMPKBBIBDGA.UniteBrief)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(ACGDJJFPCCH);
		}
		if (KCKMMBDNHIC == KMPKBBIBDGA.MythicHardBrief)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(FFHPLHJBIJE);
		}
		if (KCKMMBDNHIC == KMPKBBIBDGA.HeroMark)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(KMBKBHEANKH);
		}
		if (KCKMMBDNHIC == KMPKBBIBDGA.EventEndlessTowerBrief)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(KKNPGKGLPOJ);
		}
		if (KCKMMBDNHIC == KMPKBBIBDGA.TargetBossBrief)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(LNDJOOIPIMM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GHCOFOMMAMF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		switch (FAGMGGJEEDO.GMGDNHHGALM)
		{
		case KMPKBBIBDGA.UniteBrief:
			if (ACGDJJFPCCH == null)
			{
				ACGDJJFPCCH = new FAKAOGGEFPN.CGIHJFDIONO.NNPIDKNCADO();
			}
			ACGDJJFPCCH.MergeFrom(FAGMGGJEEDO.ACGDJJFPCCH);
			break;
		case KMPKBBIBDGA.MythicHardBrief:
			if (FFHPLHJBIJE == null)
			{
				FFHPLHJBIJE = new FAKAOGGEFPN.CGIHJFDIONO.NBMFGBNKIOB();
			}
			FFHPLHJBIJE.MergeFrom(FAGMGGJEEDO.FFHPLHJBIJE);
			break;
		case KMPKBBIBDGA.HeroMark:
			if (KMBKBHEANKH == null)
			{
				KMBKBHEANKH = new MOKFJOKFICG();
			}
			KMBKBHEANKH.MergeFrom(FAGMGGJEEDO.KMBKBHEANKH);
			break;
		case KMPKBBIBDGA.EventEndlessTowerBrief:
			if (KKNPGKGLPOJ == null)
			{
				KKNPGKGLPOJ = new FAKAOGGEFPN.CGIHJFDIONO.JGCJKKBPNEB();
			}
			KKNPGKGLPOJ.MergeFrom(FAGMGGJEEDO.KKNPGKGLPOJ);
			break;
		case KMPKBBIBDGA.TargetBossBrief:
			if (LNDJOOIPIMM == null)
			{
				LNDJOOIPIMM = new LBLBDBAFGHJ.MKPBKKAMJMC.FGMKCLKNKJH();
			}
			LNDJOOIPIMM.MergeFrom(FAGMGGJEEDO.LNDJOOIPIMM);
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
				FAKAOGGEFPN.CGIHJFDIONO.NNPIDKNCADO nNPIDKNCADO = new FAKAOGGEFPN.CGIHJFDIONO.NNPIDKNCADO();
				if (KCKMMBDNHIC == KMPKBBIBDGA.UniteBrief)
				{
					nNPIDKNCADO.MergeFrom(ACGDJJFPCCH);
				}
				NJLELAOLJLP.ReadMessage(nNPIDKNCADO);
				ACGDJJFPCCH = nNPIDKNCADO;
				break;
			}
			case 18u:
			{
				FAKAOGGEFPN.CGIHJFDIONO.NBMFGBNKIOB nBMFGBNKIOB = new FAKAOGGEFPN.CGIHJFDIONO.NBMFGBNKIOB();
				if (KCKMMBDNHIC == KMPKBBIBDGA.MythicHardBrief)
				{
					nBMFGBNKIOB.MergeFrom(FFHPLHJBIJE);
				}
				NJLELAOLJLP.ReadMessage(nBMFGBNKIOB);
				FFHPLHJBIJE = nBMFGBNKIOB;
				break;
			}
			case 26u:
			{
				MOKFJOKFICG mOKFJOKFICG = new MOKFJOKFICG();
				if (KCKMMBDNHIC == KMPKBBIBDGA.HeroMark)
				{
					mOKFJOKFICG.MergeFrom(KMBKBHEANKH);
				}
				NJLELAOLJLP.ReadMessage(mOKFJOKFICG);
				KMBKBHEANKH = mOKFJOKFICG;
				break;
			}
			case 34u:
			{
				FAKAOGGEFPN.CGIHJFDIONO.JGCJKKBPNEB jGCJKKBPNEB = new FAKAOGGEFPN.CGIHJFDIONO.JGCJKKBPNEB();
				if (KCKMMBDNHIC == KMPKBBIBDGA.EventEndlessTowerBrief)
				{
					jGCJKKBPNEB.MergeFrom(KKNPGKGLPOJ);
				}
				NJLELAOLJLP.ReadMessage(jGCJKKBPNEB);
				KKNPGKGLPOJ = jGCJKKBPNEB;
				break;
			}
			case 42u:
			{
				LBLBDBAFGHJ.MKPBKKAMJMC.FGMKCLKNKJH fGMKCLKNKJH = new LBLBDBAFGHJ.MKPBKKAMJMC.FGMKCLKNKJH();
				if (KCKMMBDNHIC == KMPKBBIBDGA.TargetBossBrief)
				{
					fGMKCLKNKJH.MergeFrom(LNDJOOIPIMM);
				}
				NJLELAOLJLP.ReadMessage(fGMKCLKNKJH);
				LNDJOOIPIMM = fGMKCLKNKJH;
				break;
			}
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void AGMFHEIEBCA()
	{
		KCKMMBDNHIC = KMPKBBIBDGA.None;
		NEOAFFKAGNG = null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GHCOFOMMAMF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(ACGDJJFPCCH, FAGMGGJEEDO.ACGDJJFPCCH))
		{
			return false;
		}
		if (!object.Equals(FFHPLHJBIJE, FAGMGGJEEDO.FFHPLHJBIJE))
		{
			return false;
		}
		if (!object.Equals(KMBKBHEANKH, FAGMGGJEEDO.KMBKBHEANKH))
		{
			return false;
		}
		if (!object.Equals(KKNPGKGLPOJ, FAGMGGJEEDO.KKNPGKGLPOJ))
		{
			return false;
		}
		if (!object.Equals(LNDJOOIPIMM, FAGMGGJEEDO.LNDJOOIPIMM))
		{
			return false;
		}
		if (GMGDNHHGALM != FAGMGGJEEDO.GMGDNHHGALM)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KCKMMBDNHIC == KMPKBBIBDGA.UniteBrief)
		{
			num ^= ACGDJJFPCCH.GetHashCode();
		}
		if (KCKMMBDNHIC == KMPKBBIBDGA.MythicHardBrief)
		{
			num ^= FFHPLHJBIJE.GetHashCode();
		}
		if (KCKMMBDNHIC == KMPKBBIBDGA.HeroMark)
		{
			num ^= KMBKBHEANKH.GetHashCode();
		}
		if (KCKMMBDNHIC == KMPKBBIBDGA.EventEndlessTowerBrief)
		{
			num ^= KKNPGKGLPOJ.GetHashCode();
		}
		if (KCKMMBDNHIC == KMPKBBIBDGA.TargetBossBrief)
		{
			num ^= LNDJOOIPIMM.GetHashCode();
		}
		num ^= (int)KCKMMBDNHIC;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GHCOFOMMAMF(GHCOFOMMAMF FAGMGGJEEDO)
		: this()
	{
		switch (FAGMGGJEEDO.GMGDNHHGALM)
		{
		case KMPKBBIBDGA.UniteBrief:
			ACGDJJFPCCH = FAGMGGJEEDO.ACGDJJFPCCH.Clone();
			break;
		case KMPKBBIBDGA.MythicHardBrief:
			FFHPLHJBIJE = FAGMGGJEEDO.FFHPLHJBIJE.Clone();
			break;
		case KMPKBBIBDGA.HeroMark:
			KMBKBHEANKH = FAGMGGJEEDO.KMBKBHEANKH.Clone();
			break;
		case KMPKBBIBDGA.EventEndlessTowerBrief:
			KKNPGKGLPOJ = FAGMGGJEEDO.KKNPGKGLPOJ.Clone();
			break;
		case KMPKBBIBDGA.TargetBossBrief:
			LNDJOOIPIMM = FAGMGGJEEDO.LNDJOOIPIMM.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
