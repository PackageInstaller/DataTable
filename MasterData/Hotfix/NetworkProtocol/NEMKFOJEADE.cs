using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NEMKFOJEADE : IMessage<NEMKFOJEADE>, IMessage, IEquatable<NEMKFOJEADE>, IDeepCloneable<NEMKFOJEADE>, IBufferMessage
{
	private static readonly MessageParser<NEMKFOJEADE> MMNJJHHIGGP = new MessageParser<NEMKFOJEADE>(() => new NEMKFOJEADE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KFFMBDJNKKP = 1;

	private uint EACCAJKCJAG;

	public const int OIOIAIJKDPD = 2;

	private uint PBIAOLFIJOP;

	public const int MMBEKDPOBDJ = 3;

	private uint DMNLGKCFFGL;

	public const int PCEFJIOFDEF = 4;

	private int GLBJPJLDBGE;

	public const int JEPLPKPJLHL = 5;

	private int DGCJEPHLKBP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NEMKFOJEADE> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(200);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public uint HFECNFHCGGM
	{
		get
		{
			return PBIAOLFIJOP;
		}
		set
		{
			PBIAOLFIJOP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LDDHHGFEBBI
	{
		get
		{
			return DMNLGKCFFGL;
		}
		set
		{
			DMNLGKCFFGL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int JMFBIJLDFJG
	{
		get
		{
			return GLBJPJLDBGE;
		}
		set
		{
			GLBJPJLDBGE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EGJMPHJPLLF
	{
		get
		{
			return DGCJEPHLKBP;
		}
		set
		{
			DGCJEPHLKBP = value;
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
		if (NEHAAJCANMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEHAAJCANMG);
		}
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		if (LDDHHGFEBBI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDDHHGFEBBI);
		}
		if (JMFBIJLDFJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JMFBIJLDFJG);
		}
		if (EGJMPHJPLLF != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EGJMPHJPLLF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NEMKFOJEADE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NEHAAJCANMG != FAGMGGJEEDO.NEHAAJCANMG)
		{
			return false;
		}
		if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
		{
			return false;
		}
		if (LDDHHGFEBBI != FAGMGGJEEDO.LDDHHGFEBBI)
		{
			return false;
		}
		if (JMFBIJLDFJG != FAGMGGJEEDO.JMFBIJLDFJG)
		{
			return false;
		}
		if (EGJMPHJPLLF != FAGMGGJEEDO.EGJMPHJPLLF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NEMKFOJEADE()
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NEHAAJCANMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NEHAAJCANMG);
		}
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
		if (LDDHHGFEBBI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LDDHHGFEBBI);
		}
		if (JMFBIJLDFJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(JMFBIJLDFJG);
		}
		if (EGJMPHJPLLF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(EGJMPHJPLLF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NEMKFOJEADE Clone()
	{
		return new NEMKFOJEADE(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NEHAAJCANMG != 0)
		{
			num ^= NEHAAJCANMG.GetHashCode();
		}
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		if (LDDHHGFEBBI != 0)
		{
			num ^= LDDHHGFEBBI.GetHashCode();
		}
		if (JMFBIJLDFJG != 0)
		{
			num ^= JMFBIJLDFJG.GetHashCode();
		}
		if (EGJMPHJPLLF != 0)
		{
			num ^= EGJMPHJPLLF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NEMKFOJEADE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NEHAAJCANMG != 0)
			{
				NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
			}
			if (FAGMGGJEEDO.HFECNFHCGGM != 0)
			{
				HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
			}
			if (FAGMGGJEEDO.LDDHHGFEBBI != 0)
			{
				LDDHHGFEBBI = FAGMGGJEEDO.LDDHHGFEBBI;
			}
			if (FAGMGGJEEDO.JMFBIJLDFJG != 0)
			{
				JMFBIJLDFJG = FAGMGGJEEDO.JMFBIJLDFJG;
			}
			if (FAGMGGJEEDO.EGJMPHJPLLF != 0)
			{
				EGJMPHJPLLF = FAGMGGJEEDO.EGJMPHJPLLF;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LDDHHGFEBBI = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JMFBIJLDFJG = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				EGJMPHJPLLF = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NEMKFOJEADE(NEMKFOJEADE FAGMGGJEEDO)
		: this()
	{
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		DMNLGKCFFGL = FAGMGGJEEDO.DMNLGKCFFGL;
		GLBJPJLDBGE = FAGMGGJEEDO.GLBJPJLDBGE;
		DGCJEPHLKBP = FAGMGGJEEDO.DGCJEPHLKBP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NEMKFOJEADE);
	}
}
