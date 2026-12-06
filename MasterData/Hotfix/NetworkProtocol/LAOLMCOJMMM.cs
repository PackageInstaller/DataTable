using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LAOLMCOJMMM : IMessage<LAOLMCOJMMM>, IMessage, IEquatable<LAOLMCOJMMM>, IDeepCloneable<LAOLMCOJMMM>, IBufferMessage
{
	private static readonly MessageParser<LAOLMCOJMMM> MMNJJHHIGGP = new MessageParser<LAOLMCOJMMM>(() => new LAOLMCOJMMM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FBMELGGHDHA = 1;

	private uint FLFOEKPLICD;

	public const int JLAFGKIPNHP = 2;

	private long MBJOGHCHKED;

	public const int LHJBCCHLLHB = 3;

	private NIPEJKACGFG OABFILPBLDD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LAOLMCOJMMM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovDbReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PLOJGEPEHHL
	{
		get
		{
			return FLFOEKPLICD;
		}
		set
		{
			FLFOEKPLICD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long GFLPPDNFHOG
	{
		get
		{
			return MBJOGHCHKED;
		}
		set
		{
			MBJOGHCHKED = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NIPEJKACGFG BFNMHCFDELN
	{
		get
		{
			return OABFILPBLDD;
		}
		set
		{
			OABFILPBLDD = value;
		}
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
				PLOJGEPEHHL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GFLPPDNFHOG = NJLELAOLJLP.ReadInt64();
				break;
			case 24u:
				BFNMHCFDELN = (NIPEJKACGFG)NJLELAOLJLP.ReadEnum();
				break;
			}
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
	public LAOLMCOJMMM Clone()
	{
		return new LAOLMCOJMMM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LAOLMCOJMMM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LAOLMCOJMMM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PLOJGEPEHHL != FAGMGGJEEDO.PLOJGEPEHHL)
		{
			return false;
		}
		if (GFLPPDNFHOG != FAGMGGJEEDO.GFLPPDNFHOG)
		{
			return false;
		}
		if (BFNMHCFDELN != FAGMGGJEEDO.BFNMHCFDELN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (PLOJGEPEHHL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PLOJGEPEHHL);
		}
		if (GFLPPDNFHOG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(GFLPPDNFHOG);
		}
		if (BFNMHCFDELN != NIPEJKACGFG.DarkovStoreGoodsNotOnSale)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)BFNMHCFDELN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LAOLMCOJMMM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PLOJGEPEHHL != 0)
			{
				PLOJGEPEHHL = FAGMGGJEEDO.PLOJGEPEHHL;
			}
			if (FAGMGGJEEDO.GFLPPDNFHOG != 0L)
			{
				GFLPPDNFHOG = FAGMGGJEEDO.GFLPPDNFHOG;
			}
			if (FAGMGGJEEDO.BFNMHCFDELN != NIPEJKACGFG.DarkovStoreGoodsNotOnSale)
			{
				BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (PLOJGEPEHHL != 0)
		{
			num ^= PLOJGEPEHHL.GetHashCode();
		}
		if (GFLPPDNFHOG != 0L)
		{
			num ^= GFLPPDNFHOG.GetHashCode();
		}
		if (BFNMHCFDELN != NIPEJKACGFG.DarkovStoreGoodsNotOnSale)
		{
			num ^= BFNMHCFDELN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (PLOJGEPEHHL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PLOJGEPEHHL);
		}
		if (GFLPPDNFHOG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GFLPPDNFHOG);
		}
		if (BFNMHCFDELN != NIPEJKACGFG.DarkovStoreGoodsNotOnSale)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BFNMHCFDELN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LAOLMCOJMMM(LAOLMCOJMMM FAGMGGJEEDO)
		: this()
	{
		FLFOEKPLICD = FAGMGGJEEDO.FLFOEKPLICD;
		MBJOGHCHKED = FAGMGGJEEDO.MBJOGHCHKED;
		OABFILPBLDD = FAGMGGJEEDO.OABFILPBLDD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LAOLMCOJMMM()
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
}
