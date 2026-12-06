using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KABICGDJDEB : IMessage<KABICGDJDEB>, IMessage, IEquatable<KABICGDJDEB>, IDeepCloneable<KABICGDJDEB>, IBufferMessage
{
	private static readonly MessageParser<KABICGDJDEB> MMNJJHHIGGP = new MessageParser<KABICGDJDEB>(() => new KABICGDJDEB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LGGHMEGCALN = 1;

	private uint MJLALMLBKDN;

	public const int DEGMHHMHPJP = 2;

	private uint OGCOKENNDHJ;

	public const int DIDCPIMOFPF = 3;

	private static readonly MapField<uint, uint>.Codec PMKHMMOAMGK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 26u);

	private readonly MapField<uint, uint> FDMBFJADLDM = new MapField<uint, uint>();

	public const int EHJKECKCPCP = 4;

	private uint IEEGLALKCEP;

	public const int KFFMBDJNKKP = 5;

	private uint EACCAJKCJAG;

	public const int NFFGGMPHPBF = 6;

	private uint CFKHHGBOCEJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KABICGDJDEB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(47);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OBABGIKACIM
	{
		get
		{
			return MJLALMLBKDN;
		}
		set
		{
			MJLALMLBKDN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FEBEIADOIJI
	{
		get
		{
			return OGCOKENNDHJ;
		}
		set
		{
			OGCOKENNDHJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> BGHDJJLLAAE => FDMBFJADLDM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EIBILALLMAF
	{
		get
		{
			return IEEGLALKCEP;
		}
		set
		{
			IEEGLALKCEP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NEHAAJCANMG
	{
		get
		{
			return EACCAJKCJAG;
		}
		set
		{
			EACCAJKCJAG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IINNOBHOKOL
	{
		get
		{
			return CFKHHGBOCEJ;
		}
		set
		{
			CFKHHGBOCEJ = value;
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
	public bool Equals(KABICGDJDEB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
		{
			return false;
		}
		if (FEBEIADOIJI != FAGMGGJEEDO.FEBEIADOIJI)
		{
			return false;
		}
		if (!BGHDJJLLAAE.Equals(FAGMGGJEEDO.BGHDJJLLAAE))
		{
			return false;
		}
		if (EIBILALLMAF != FAGMGGJEEDO.EIBILALLMAF)
		{
			return false;
		}
		if (NEHAAJCANMG != FAGMGGJEEDO.NEHAAJCANMG)
		{
			return false;
		}
		if (IINNOBHOKOL != FAGMGGJEEDO.IINNOBHOKOL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KABICGDJDEB Clone()
	{
		return new KABICGDJDEB(this);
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
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				FEBEIADOIJI = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				FDMBFJADLDM.AddEntriesFrom(ref NJLELAOLJLP, PMKHMMOAMGK);
				break;
			case 32u:
				EIBILALLMAF = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				IINNOBHOKOL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KABICGDJDEB()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		if (FEBEIADOIJI != 0)
		{
			num ^= FEBEIADOIJI.GetHashCode();
		}
		num ^= BGHDJJLLAAE.GetHashCode();
		if (EIBILALLMAF != 0)
		{
			num ^= EIBILALLMAF.GetHashCode();
		}
		if (NEHAAJCANMG != 0)
		{
			num ^= NEHAAJCANMG.GetHashCode();
		}
		if (IINNOBHOKOL != 0)
		{
			num ^= IINNOBHOKOL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		if (FEBEIADOIJI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FEBEIADOIJI);
		}
		FDMBFJADLDM.WriteTo(ref PIDKCNDGKEF, PMKHMMOAMGK);
		if (EIBILALLMAF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(EIBILALLMAF);
		}
		if (NEHAAJCANMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NEHAAJCANMG);
		}
		if (IINNOBHOKOL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(IINNOBHOKOL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KABICGDJDEB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OBABGIKACIM != 0)
			{
				OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
			}
			if (FAGMGGJEEDO.FEBEIADOIJI != 0)
			{
				FEBEIADOIJI = FAGMGGJEEDO.FEBEIADOIJI;
			}
			FDMBFJADLDM.Add(FAGMGGJEEDO.FDMBFJADLDM);
			if (FAGMGGJEEDO.EIBILALLMAF != 0)
			{
				EIBILALLMAF = FAGMGGJEEDO.EIBILALLMAF;
			}
			if (FAGMGGJEEDO.NEHAAJCANMG != 0)
			{
				NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
			}
			if (FAGMGGJEEDO.IINNOBHOKOL != 0)
			{
				IINNOBHOKOL = FAGMGGJEEDO.IINNOBHOKOL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OBABGIKACIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
		}
		if (FEBEIADOIJI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FEBEIADOIJI);
		}
		num += FDMBFJADLDM.CalculateSize(PMKHMMOAMGK);
		if (EIBILALLMAF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EIBILALLMAF);
		}
		if (NEHAAJCANMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEHAAJCANMG);
		}
		if (IINNOBHOKOL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IINNOBHOKOL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KABICGDJDEB(KABICGDJDEB FAGMGGJEEDO)
		: this()
	{
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		OGCOKENNDHJ = FAGMGGJEEDO.OGCOKENNDHJ;
		FDMBFJADLDM = FAGMGGJEEDO.FDMBFJADLDM.Clone();
		IEEGLALKCEP = FAGMGGJEEDO.IEEGLALKCEP;
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		CFKHHGBOCEJ = FAGMGGJEEDO.CFKHHGBOCEJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KABICGDJDEB);
	}
}
