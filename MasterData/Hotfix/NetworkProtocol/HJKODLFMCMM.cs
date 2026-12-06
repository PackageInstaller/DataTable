using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HJKODLFMCMM : IMessage<HJKODLFMCMM>, IMessage, IEquatable<HJKODLFMCMM>, IDeepCloneable<HJKODLFMCMM>, IBufferMessage
{
	private static readonly MessageParser<HJKODLFMCMM> MMNJJHHIGGP = new MessageParser<HJKODLFMCMM>(() => new HJKODLFMCMM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ANMHDHEOICH = 1;

	private uint LACDDELCCFI;

	public const int JBEODDEFDNN = 2;

	private uint MNGHLPKEBID;

	public const int FDFKBHBOOIE = 3;

	private uint AHHNGKPIILF;

	public const int IKHHIHIGGBH = 4;

	private uint OKIBJGANHJD;

	public const int GLFKDNOAGBM = 5;

	private uint CKALLJDDGIO;

	public const int BAPMFNIMPGD = 6;

	private uint GBBIKKNNDDA;

	public const int LAIKAIPGOGI = 7;

	private uint LJLBCINFHOI;

	public const int PGJDFLAMEPM = 8;

	private static readonly FieldCodec<uint> HHALHCHLKPE = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> NDDBJNGCBKD = new RepeatedField<uint>();

	public const int OLFJFEPIEDJ = 9;

	private static readonly FieldCodec<DOCMAFJJDAB> KMHKJILKGAG = FieldCodec.ForMessage(74u, DOCMAFJJDAB.IDHIIDONIOL);

	private readonly RepeatedField<DOCMAFJJDAB> ACJEFEGGNED = new RepeatedField<DOCMAFJJDAB>();

	public const int CBDOLPMDMBL = 10;

	private static readonly FieldCodec<LOKAHDJLMND> IAFPABLIJAL = FieldCodec.ForMessage(82u, LOKAHDJLMND.IDHIIDONIOL);

	private readonly RepeatedField<LOKAHDJLMND> FDMGNBGPNKB = new RepeatedField<LOKAHDJLMND>();

	public const int CHMFJMFFCNA = 11;

	private static readonly MapField<uint, CJDAOAGAHCG>.Codec MFCHMFLAEIM = new MapField<uint, CJDAOAGAHCG>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, CJDAOAGAHCG.IDHIIDONIOL), 90u);

	private readonly MapField<uint, CJDAOAGAHCG> CDHCBFAJJMM = new MapField<uint, CJDAOAGAHCG>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HJKODLFMCMM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DungeonReflection.Descriptor.MessageTypes.get_Item(1);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PHFCPKNENHD
	{
		get
		{
			return LACDDELCCFI;
		}
		set
		{
			LACDDELCCFI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PINBFDLBNII
	{
		get
		{
			return MNGHLPKEBID;
		}
		set
		{
			MNGHLPKEBID = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MNLPMGLNLEE
	{
		get
		{
			return AHHNGKPIILF;
		}
		set
		{
			AHHNGKPIILF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KCKBKELJJHM
	{
		get
		{
			return OKIBJGANHJD;
		}
		set
		{
			OKIBJGANHJD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HLGMBABMPCL
	{
		get
		{
			return CKALLJDDGIO;
		}
		set
		{
			CKALLJDDGIO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HMLFFHJDCCP
	{
		get
		{
			return GBBIKKNNDDA;
		}
		set
		{
			GBBIKKNNDDA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JBLJLDBEDIB
	{
		get
		{
			return LJLBCINFHOI;
		}
		set
		{
			LJLBCINFHOI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> LBDOAAJCNGP => NDDBJNGCBKD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DOCMAFJJDAB> AIHNOHMJAKL => ACJEFEGGNED;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<LOKAHDJLMND> LNACJKKBFCK => FDMGNBGPNKB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, CJDAOAGAHCG> OAECGNDJABB => CDHCBFAJJMM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				PHFCPKNENHD = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				PINBFDLBNII = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MNLPMGLNLEE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				KCKBKELJJHM = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				HLGMBABMPCL = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				HMLFFHJDCCP = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				JBLJLDBEDIB = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
			case 66u:
				NDDBJNGCBKD.AddEntriesFrom(ref NJLELAOLJLP, HHALHCHLKPE);
				break;
			case 74u:
				ACJEFEGGNED.AddEntriesFrom(ref NJLELAOLJLP, KMHKJILKGAG);
				break;
			case 82u:
				FDMGNBGPNKB.AddEntriesFrom(ref NJLELAOLJLP, IAFPABLIJAL);
				break;
			case 90u:
				CDHCBFAJJMM.AddEntriesFrom(ref NJLELAOLJLP, MFCHMFLAEIM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HJKODLFMCMM()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HJKODLFMCMM(HJKODLFMCMM FAGMGGJEEDO)
		: this()
	{
		LACDDELCCFI = FAGMGGJEEDO.LACDDELCCFI;
		MNGHLPKEBID = FAGMGGJEEDO.MNGHLPKEBID;
		AHHNGKPIILF = FAGMGGJEEDO.AHHNGKPIILF;
		OKIBJGANHJD = FAGMGGJEEDO.OKIBJGANHJD;
		CKALLJDDGIO = FAGMGGJEEDO.CKALLJDDGIO;
		GBBIKKNNDDA = FAGMGGJEEDO.GBBIKKNNDDA;
		LJLBCINFHOI = FAGMGGJEEDO.LJLBCINFHOI;
		NDDBJNGCBKD = FAGMGGJEEDO.NDDBJNGCBKD.Clone();
		ACJEFEGGNED = FAGMGGJEEDO.ACJEFEGGNED.Clone();
		FDMGNBGPNKB = FAGMGGJEEDO.FDMGNBGPNKB.Clone();
		CDHCBFAJJMM = FAGMGGJEEDO.CDHCBFAJJMM.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (PHFCPKNENHD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PHFCPKNENHD);
		}
		if (PINBFDLBNII != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PINBFDLBNII);
		}
		if (MNLPMGLNLEE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MNLPMGLNLEE);
		}
		if (KCKBKELJJHM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KCKBKELJJHM);
		}
		if (HLGMBABMPCL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HLGMBABMPCL);
		}
		if (HMLFFHJDCCP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HMLFFHJDCCP);
		}
		if (JBLJLDBEDIB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JBLJLDBEDIB);
		}
		num += NDDBJNGCBKD.CalculateSize(HHALHCHLKPE);
		num += ACJEFEGGNED.CalculateSize(KMHKJILKGAG);
		num += FDMGNBGPNKB.CalculateSize(IAFPABLIJAL);
		num += CDHCBFAJJMM.CalculateSize(MFCHMFLAEIM);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HJKODLFMCMM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PHFCPKNENHD != FAGMGGJEEDO.PHFCPKNENHD)
		{
			return false;
		}
		if (PINBFDLBNII != FAGMGGJEEDO.PINBFDLBNII)
		{
			return false;
		}
		if (MNLPMGLNLEE != FAGMGGJEEDO.MNLPMGLNLEE)
		{
			return false;
		}
		if (KCKBKELJJHM != FAGMGGJEEDO.KCKBKELJJHM)
		{
			return false;
		}
		if (HLGMBABMPCL != FAGMGGJEEDO.HLGMBABMPCL)
		{
			return false;
		}
		if (HMLFFHJDCCP != FAGMGGJEEDO.HMLFFHJDCCP)
		{
			return false;
		}
		if (JBLJLDBEDIB != FAGMGGJEEDO.JBLJLDBEDIB)
		{
			return false;
		}
		if (!NDDBJNGCBKD.Equals(FAGMGGJEEDO.NDDBJNGCBKD))
		{
			return false;
		}
		if (!ACJEFEGGNED.Equals(FAGMGGJEEDO.ACJEFEGGNED))
		{
			return false;
		}
		if (!FDMGNBGPNKB.Equals(FAGMGGJEEDO.FDMGNBGPNKB))
		{
			return false;
		}
		if (!OAECGNDJABB.Equals(FAGMGGJEEDO.OAECGNDJABB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PHFCPKNENHD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PHFCPKNENHD);
		}
		if (PINBFDLBNII != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PINBFDLBNII);
		}
		if (MNLPMGLNLEE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MNLPMGLNLEE);
		}
		if (KCKBKELJJHM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(KCKBKELJJHM);
		}
		if (HLGMBABMPCL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(HLGMBABMPCL);
		}
		if (HMLFFHJDCCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(HMLFFHJDCCP);
		}
		if (JBLJLDBEDIB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(JBLJLDBEDIB);
		}
		NDDBJNGCBKD.WriteTo(ref PIDKCNDGKEF, HHALHCHLKPE);
		ACJEFEGGNED.WriteTo(ref PIDKCNDGKEF, KMHKJILKGAG);
		FDMGNBGPNKB.WriteTo(ref PIDKCNDGKEF, IAFPABLIJAL);
		CDHCBFAJJMM.WriteTo(ref PIDKCNDGKEF, MFCHMFLAEIM);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PHFCPKNENHD != 0)
		{
			num ^= PHFCPKNENHD.GetHashCode();
		}
		if (PINBFDLBNII != 0)
		{
			num ^= PINBFDLBNII.GetHashCode();
		}
		if (MNLPMGLNLEE != 0)
		{
			num ^= MNLPMGLNLEE.GetHashCode();
		}
		if (KCKBKELJJHM != 0)
		{
			num ^= KCKBKELJJHM.GetHashCode();
		}
		if (HLGMBABMPCL != 0)
		{
			num ^= HLGMBABMPCL.GetHashCode();
		}
		if (HMLFFHJDCCP != 0)
		{
			num ^= HMLFFHJDCCP.GetHashCode();
		}
		if (JBLJLDBEDIB != 0)
		{
			num ^= JBLJLDBEDIB.GetHashCode();
		}
		num ^= NDDBJNGCBKD.GetHashCode();
		num ^= ACJEFEGGNED.GetHashCode();
		num ^= FDMGNBGPNKB.GetHashCode();
		num ^= OAECGNDJABB.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HJKODLFMCMM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HJKODLFMCMM Clone()
	{
		return new HJKODLFMCMM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(HJKODLFMCMM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PHFCPKNENHD != 0)
			{
				PHFCPKNENHD = FAGMGGJEEDO.PHFCPKNENHD;
			}
			if (FAGMGGJEEDO.PINBFDLBNII != 0)
			{
				PINBFDLBNII = FAGMGGJEEDO.PINBFDLBNII;
			}
			if (FAGMGGJEEDO.MNLPMGLNLEE != 0)
			{
				MNLPMGLNLEE = FAGMGGJEEDO.MNLPMGLNLEE;
			}
			if (FAGMGGJEEDO.KCKBKELJJHM != 0)
			{
				KCKBKELJJHM = FAGMGGJEEDO.KCKBKELJJHM;
			}
			if (FAGMGGJEEDO.HLGMBABMPCL != 0)
			{
				HLGMBABMPCL = FAGMGGJEEDO.HLGMBABMPCL;
			}
			if (FAGMGGJEEDO.HMLFFHJDCCP != 0)
			{
				HMLFFHJDCCP = FAGMGGJEEDO.HMLFFHJDCCP;
			}
			if (FAGMGGJEEDO.JBLJLDBEDIB != 0)
			{
				JBLJLDBEDIB = FAGMGGJEEDO.JBLJLDBEDIB;
			}
			NDDBJNGCBKD.Add(FAGMGGJEEDO.NDDBJNGCBKD);
			ACJEFEGGNED.Add(FAGMGGJEEDO.ACJEFEGGNED);
			FDMGNBGPNKB.Add(FAGMGGJEEDO.FDMGNBGPNKB);
			CDHCBFAJJMM.Add(FAGMGGJEEDO.CDHCBFAJJMM);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
