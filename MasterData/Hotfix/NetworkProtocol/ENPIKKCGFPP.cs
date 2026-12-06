using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class ENPIKKCGFPP : IMessage<ENPIKKCGFPP>, IMessage, IEquatable<ENPIKKCGFPP>, IDeepCloneable<ENPIKKCGFPP>, IBufferMessage
{
	private static readonly MessageParser<ENPIKKCGFPP> MMNJJHHIGGP = new MessageParser<ENPIKKCGFPP>(() => new ENPIKKCGFPP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ENGEFBLEPOA = 1;

	private uint GGFMOJOJDPO;

	public const int OAGMJJIGLHF = 2;

	private uint EMPOALIKOMG;

	public const int DMAMLEABGCI = 3;

	private static readonly FieldCodec<uint> LDEEEHMKNPF = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> GGJONNFONBN = new RepeatedField<uint>();

	public const int NGJEJNAGIDN = 4;

	private ulong OCMGCDBAGGD;

	public const int PAIPIKPCMAG = 5;

	private uint OGBCLLLAJIP;

	public const int AGKACFFOMEG = 6;

	private uint INNCKILGHPN;

	public const int CIICKOLCANB = 7;

	private uint INCMFODEPJM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ENPIKKCGFPP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageReflection.Descriptor.MessageTypes.get_Item(15);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MFLABPHCKND
	{
		get
		{
			return GGFMOJOJDPO;
		}
		set
		{
			GGFMOJOJDPO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MCECGOJNAPA
	{
		get
		{
			return EMPOALIKOMG;
		}
		set
		{
			EMPOALIKOMG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> GGOACJOHDGJ => GGJONNFONBN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong HNBGDOLLJFL
	{
		get
		{
			return OCMGCDBAGGD;
		}
		set
		{
			OCMGCDBAGGD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LPFLAPNIOPI
	{
		get
		{
			return OGBCLLLAJIP;
		}
		set
		{
			OGBCLLLAJIP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BOFNDDFNGMD
	{
		get
		{
			return INNCKILGHPN;
		}
		set
		{
			INNCKILGHPN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HMNNEIPFPFC
	{
		get
		{
			return INCMFODEPJM;
		}
		set
		{
			INCMFODEPJM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(ENPIKKCGFPP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MFLABPHCKND != FAGMGGJEEDO.MFLABPHCKND)
		{
			return false;
		}
		if (MCECGOJNAPA != FAGMGGJEEDO.MCECGOJNAPA)
		{
			return false;
		}
		if (!GGJONNFONBN.Equals(FAGMGGJEEDO.GGJONNFONBN))
		{
			return false;
		}
		if (HNBGDOLLJFL != FAGMGGJEEDO.HNBGDOLLJFL)
		{
			return false;
		}
		if (LPFLAPNIOPI != FAGMGGJEEDO.LPFLAPNIOPI)
		{
			return false;
		}
		if (BOFNDDFNGMD != FAGMGGJEEDO.BOFNDDFNGMD)
		{
			return false;
		}
		if (HMNNEIPFPFC != FAGMGGJEEDO.HMNNEIPFPFC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ENPIKKCGFPP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MFLABPHCKND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MFLABPHCKND);
		}
		if (MCECGOJNAPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MCECGOJNAPA);
		}
		GGJONNFONBN.WriteTo(ref PIDKCNDGKEF, LDEEEHMKNPF);
		if (HNBGDOLLJFL != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt64(HNBGDOLLJFL);
		}
		if (LPFLAPNIOPI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(LPFLAPNIOPI);
		}
		if (BOFNDDFNGMD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(BOFNDDFNGMD);
		}
		if (HMNNEIPFPFC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(HMNNEIPFPFC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ENPIKKCGFPP Clone()
	{
		return new ENPIKKCGFPP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ENPIKKCGFPP(ENPIKKCGFPP FAGMGGJEEDO)
		: this()
	{
		GGFMOJOJDPO = FAGMGGJEEDO.GGFMOJOJDPO;
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
		GGJONNFONBN = FAGMGGJEEDO.GGJONNFONBN.Clone();
		OCMGCDBAGGD = FAGMGGJEEDO.OCMGCDBAGGD;
		OGBCLLLAJIP = FAGMGGJEEDO.OGBCLLLAJIP;
		INNCKILGHPN = FAGMGGJEEDO.INNCKILGHPN;
		INCMFODEPJM = FAGMGGJEEDO.INCMFODEPJM;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ENPIKKCGFPP()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(ENPIKKCGFPP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MFLABPHCKND != 0)
			{
				MFLABPHCKND = FAGMGGJEEDO.MFLABPHCKND;
			}
			if (FAGMGGJEEDO.MCECGOJNAPA != 0)
			{
				MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
			}
			GGJONNFONBN.Add(FAGMGGJEEDO.GGJONNFONBN);
			if (FAGMGGJEEDO.HNBGDOLLJFL != 0L)
			{
				HNBGDOLLJFL = FAGMGGJEEDO.HNBGDOLLJFL;
			}
			if (FAGMGGJEEDO.LPFLAPNIOPI != 0)
			{
				LPFLAPNIOPI = FAGMGGJEEDO.LPFLAPNIOPI;
			}
			if (FAGMGGJEEDO.BOFNDDFNGMD != 0)
			{
				BOFNDDFNGMD = FAGMGGJEEDO.BOFNDDFNGMD;
			}
			if (FAGMGGJEEDO.HMNNEIPFPFC != 0)
			{
				HMNNEIPFPFC = FAGMGGJEEDO.HMNNEIPFPFC;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MFLABPHCKND != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MFLABPHCKND);
		}
		if (MCECGOJNAPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCECGOJNAPA);
		}
		num += GGJONNFONBN.CalculateSize(LDEEEHMKNPF);
		if (HNBGDOLLJFL != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(HNBGDOLLJFL);
		}
		if (LPFLAPNIOPI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LPFLAPNIOPI);
		}
		if (BOFNDDFNGMD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOFNDDFNGMD);
		}
		if (HMNNEIPFPFC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HMNNEIPFPFC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (MFLABPHCKND != 0)
		{
			num ^= MFLABPHCKND.GetHashCode();
		}
		if (MCECGOJNAPA != 0)
		{
			num ^= MCECGOJNAPA.GetHashCode();
		}
		num ^= GGJONNFONBN.GetHashCode();
		if (HNBGDOLLJFL != 0L)
		{
			num ^= HNBGDOLLJFL.GetHashCode();
		}
		if (LPFLAPNIOPI != 0)
		{
			num ^= LPFLAPNIOPI.GetHashCode();
		}
		if (BOFNDDFNGMD != 0)
		{
			num ^= BOFNDDFNGMD.GetHashCode();
		}
		if (HMNNEIPFPFC != 0)
		{
			num ^= HMNNEIPFPFC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
				MFLABPHCKND = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				MCECGOJNAPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				GGJONNFONBN.AddEntriesFrom(ref NJLELAOLJLP, LDEEEHMKNPF);
				break;
			case 32u:
				HNBGDOLLJFL = NJLELAOLJLP.ReadUInt64();
				break;
			case 40u:
				LPFLAPNIOPI = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				BOFNDDFNGMD = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				HMNNEIPFPFC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
