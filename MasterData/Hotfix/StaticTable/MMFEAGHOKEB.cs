using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MMFEAGHOKEB : FNJFJGIKAEC, IMessage<MMFEAGHOKEB>, IMessage, IEquatable<MMFEAGHOKEB>, IDeepCloneable<MMFEAGHOKEB>
{
	private static readonly MessageParser<MMFEAGHOKEB> MMNJJHHIGGP = new MessageParser<MMFEAGHOKEB>(() => new MMFEAGHOKEB());

	public const int EJOHHBAHCEJ = 1;

	private uint DPENDGLNNDG;

	public const int CCGIJOHHIDH = 2;

	private static readonly FieldCodec<uint> IBFKNAPGJKL = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> CIHDHHMGENA = new RepeatedField<uint>();

	public const int DHOBBIFBMOO = 3;

	private uint JEDFFKGBLFP;

	public const int PGEAIGEICNE = 4;

	private static readonly FieldCodec<uint> MGJKLAPCDGP = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> KFEBOOMHNJG = new RepeatedField<uint>();

	public const int KKEEAJPJFBG = 5;

	private uint PPOIBGEEOJF;

	public const int CPFLDDEBBPC = 6;

	private static readonly FieldCodec<uint> JIBDCJIFHHP = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> LAPMDFGCNDE = new RepeatedField<uint>();

	public const int HBFDMEKKJMM = 7;

	private uint JFHNPMNLLCF;

	[DebuggerNonUserCode]
	public static MessageParser<MMFEAGHOKEB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FitnessgamePunchReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OENEJHIJDPC
	{
		get
		{
			return DPENDGLNNDG;
		}
		set
		{
			DPENDGLNNDG = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OKDFABJOKJA => CIHDHHMGENA;

	[DebuggerNonUserCode]
	public uint GKMDOGINBFH
	{
		get
		{
			return JEDFFKGBLFP;
		}
		set
		{
			JEDFFKGBLFP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> NAPDHLLNHOF => KFEBOOMHNJG;

	[DebuggerNonUserCode]
	public uint FDJEHIFMHEF
	{
		get
		{
			return PPOIBGEEOJF;
		}
		set
		{
			PPOIBGEEOJF = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> ILJMIOFLALJ => LAPMDFGCNDE;

	[DebuggerNonUserCode]
	public uint IFHKDEAMDLB
	{
		get
		{
			return JFHNPMNLLCF;
		}
		set
		{
			JFHNPMNLLCF = value;
		}
	}

	public uint EHPGDGCOFFM => OENEJHIJDPC;

	public RepeatedField<uint> OOGILKEPMBC => OKDFABJOKJA;

	public uint DEDAGOKPHHG => GKMDOGINBFH;

	public RepeatedField<uint> GDMFAMFHANP => NAPDHLLNHOF;

	public uint JLGMMBFFABN => FDJEHIFMHEF;

	public RepeatedField<uint> CGCFIOHMPCN => ILJMIOFLALJ;

	public uint GFCHGDPOIOF => IFHKDEAMDLB;

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				OENEJHIJDPC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				CIHDHHMGENA.AddEntriesFrom(NJLELAOLJLP, IBFKNAPGJKL);
				break;
			case 24u:
				GKMDOGINBFH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				KFEBOOMHNJG.AddEntriesFrom(NJLELAOLJLP, MGJKLAPCDGP);
				break;
			case 40u:
				FDJEHIFMHEF = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
			case 50u:
				LAPMDFGCNDE.AddEntriesFrom(NJLELAOLJLP, JIBDCJIFHHP);
				break;
			case 56u:
				IFHKDEAMDLB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return OENEJHIJDPC;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OENEJHIJDPC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OENEJHIJDPC);
		}
		num += CIHDHHMGENA.CalculateSize(IBFKNAPGJKL);
		if (GKMDOGINBFH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GKMDOGINBFH);
		}
		num += KFEBOOMHNJG.CalculateSize(MGJKLAPCDGP);
		if (FDJEHIFMHEF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FDJEHIFMHEF);
		}
		num += LAPMDFGCNDE.CalculateSize(JIBDCJIFHHP);
		if (IFHKDEAMDLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IFHKDEAMDLB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MMFEAGHOKEB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OENEJHIJDPC != 0)
			{
				OENEJHIJDPC = FAGMGGJEEDO.OENEJHIJDPC;
			}
			CIHDHHMGENA.Add(FAGMGGJEEDO.CIHDHHMGENA);
			if (FAGMGGJEEDO.GKMDOGINBFH != 0)
			{
				GKMDOGINBFH = FAGMGGJEEDO.GKMDOGINBFH;
			}
			KFEBOOMHNJG.Add(FAGMGGJEEDO.KFEBOOMHNJG);
			if (FAGMGGJEEDO.FDJEHIFMHEF != 0)
			{
				FDJEHIFMHEF = FAGMGGJEEDO.FDJEHIFMHEF;
			}
			LAPMDFGCNDE.Add(FAGMGGJEEDO.LAPMDFGCNDE);
			if (FAGMGGJEEDO.IFHKDEAMDLB != 0)
			{
				IFHKDEAMDLB = FAGMGGJEEDO.IFHKDEAMDLB;
			}
		}
	}

	[DebuggerNonUserCode]
	public MMFEAGHOKEB()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MMFEAGHOKEB);
	}

	[DebuggerNonUserCode]
	public MMFEAGHOKEB(MMFEAGHOKEB FAGMGGJEEDO)
		: this()
	{
		DPENDGLNNDG = FAGMGGJEEDO.DPENDGLNNDG;
		CIHDHHMGENA = FAGMGGJEEDO.CIHDHHMGENA.Clone();
		JEDFFKGBLFP = FAGMGGJEEDO.JEDFFKGBLFP;
		KFEBOOMHNJG = FAGMGGJEEDO.KFEBOOMHNJG.Clone();
		PPOIBGEEOJF = FAGMGGJEEDO.PPOIBGEEOJF;
		LAPMDFGCNDE = FAGMGGJEEDO.LAPMDFGCNDE.Clone();
		JFHNPMNLLCF = FAGMGGJEEDO.JFHNPMNLLCF;
	}

	[DebuggerNonUserCode]
	public bool Equals(MMFEAGHOKEB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OENEJHIJDPC != FAGMGGJEEDO.OENEJHIJDPC)
		{
			return false;
		}
		if (!CIHDHHMGENA.Equals(FAGMGGJEEDO.CIHDHHMGENA))
		{
			return false;
		}
		if (GKMDOGINBFH != FAGMGGJEEDO.GKMDOGINBFH)
		{
			return false;
		}
		if (!KFEBOOMHNJG.Equals(FAGMGGJEEDO.KFEBOOMHNJG))
		{
			return false;
		}
		if (FDJEHIFMHEF != FAGMGGJEEDO.FDJEHIFMHEF)
		{
			return false;
		}
		if (!LAPMDFGCNDE.Equals(FAGMGGJEEDO.LAPMDFGCNDE))
		{
			return false;
		}
		if (IFHKDEAMDLB != FAGMGGJEEDO.IFHKDEAMDLB)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OENEJHIJDPC != 0)
		{
			num ^= OENEJHIJDPC.GetHashCode();
		}
		num ^= CIHDHHMGENA.GetHashCode();
		if (GKMDOGINBFH != 0)
		{
			num ^= GKMDOGINBFH.GetHashCode();
		}
		num ^= KFEBOOMHNJG.GetHashCode();
		if (FDJEHIFMHEF != 0)
		{
			num ^= FDJEHIFMHEF.GetHashCode();
		}
		num ^= LAPMDFGCNDE.GetHashCode();
		if (IFHKDEAMDLB != 0)
		{
			num ^= IFHKDEAMDLB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OENEJHIJDPC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OENEJHIJDPC);
		}
		CIHDHHMGENA.WriteTo(PIDKCNDGKEF, IBFKNAPGJKL);
		if (GKMDOGINBFH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GKMDOGINBFH);
		}
		KFEBOOMHNJG.WriteTo(PIDKCNDGKEF, MGJKLAPCDGP);
		if (FDJEHIFMHEF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(FDJEHIFMHEF);
		}
		LAPMDFGCNDE.WriteTo(PIDKCNDGKEF, JIBDCJIFHHP);
		if (IFHKDEAMDLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(IFHKDEAMDLB);
		}
	}

	[DebuggerNonUserCode]
	public MMFEAGHOKEB Clone()
	{
		return new MMFEAGHOKEB(this);
	}
}
