using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class LJBEAPKEGKO : IMessage<LJBEAPKEGKO>, IMessage, IEquatable<LJBEAPKEGKO>, IDeepCloneable<LJBEAPKEGKO>, IBufferMessage
{
	private static readonly MessageParser<LJBEAPKEGKO> MMNJJHHIGGP = new MessageParser<LJBEAPKEGKO>(() => new LJBEAPKEGKO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OCKGNFDNJHP = 1;

	private uint KMEPBMOJCCM;

	public const int IHILEHLCADF = 2;

	private JMHJIGNADOP.FGKDCDDGFPB.PFDEDHDHDGC AALNFNGBMLP;

	public const int IFLAIJMBCOE = 3;

	private string DJNNLILANDA = "";

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<LJBEAPKEGKO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(68);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JGHOMMNALCB
	{
		get
		{
			return KMEPBMOJCCM;
		}
		set
		{
			KMEPBMOJCCM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JMHJIGNADOP.FGKDCDDGFPB.PFDEDHDHDGC FKDGELDHGHP
	{
		get
		{
			return AALNFNGBMLP;
		}
		set
		{
			AALNFNGBMLP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ICBMOLFPHOF
	{
		get
		{
			return DJNNLILANDA;
		}
		set
		{
			DJNNLILANDA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LJBEAPKEGKO(LJBEAPKEGKO FAGMGGJEEDO)
		: this()
	{
		KMEPBMOJCCM = FAGMGGJEEDO.KMEPBMOJCCM;
		AALNFNGBMLP = FAGMGGJEEDO.AALNFNGBMLP;
		DJNNLILANDA = FAGMGGJEEDO.DJNNLILANDA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				JGHOMMNALCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				FKDGELDHGHP = (JMHJIGNADOP.FGKDCDDGFPB.PFDEDHDHDGC)NJLELAOLJLP.ReadEnum();
				break;
			case 26u:
				ICBMOLFPHOF = NJLELAOLJLP.ReadString();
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LJBEAPKEGKO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (JGHOMMNALCB != 0)
		{
			num ^= JGHOMMNALCB.GetHashCode();
		}
		if (FKDGELDHGHP != JMHJIGNADOP.FGKDCDDGFPB.PFDEDHDHDGC.Normal)
		{
			num ^= FKDGELDHGHP.GetHashCode();
		}
		if (ICBMOLFPHOF.Length != 0)
		{
			num ^= ICBMOLFPHOF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LJBEAPKEGKO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JGHOMMNALCB != FAGMGGJEEDO.JGHOMMNALCB)
		{
			return false;
		}
		if (FKDGELDHGHP != FAGMGGJEEDO.FKDGELDHGHP)
		{
			return false;
		}
		if (ICBMOLFPHOF != FAGMGGJEEDO.ICBMOLFPHOF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LJBEAPKEGKO Clone()
	{
		return new LJBEAPKEGKO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JGHOMMNALCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JGHOMMNALCB);
		}
		if (FKDGELDHGHP != JMHJIGNADOP.FGKDCDDGFPB.PFDEDHDHDGC.Normal)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)FKDGELDHGHP);
		}
		if (ICBMOLFPHOF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(ICBMOLFPHOF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (JGHOMMNALCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JGHOMMNALCB);
		}
		if (FKDGELDHGHP != JMHJIGNADOP.FGKDCDDGFPB.PFDEDHDHDGC.Normal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FKDGELDHGHP);
		}
		if (ICBMOLFPHOF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ICBMOLFPHOF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LJBEAPKEGKO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JGHOMMNALCB != 0)
			{
				JGHOMMNALCB = FAGMGGJEEDO.JGHOMMNALCB;
			}
			if (FAGMGGJEEDO.FKDGELDHGHP != JMHJIGNADOP.FGKDCDDGFPB.PFDEDHDHDGC.Normal)
			{
				FKDGELDHGHP = FAGMGGJEEDO.FKDGELDHGHP;
			}
			if (FAGMGGJEEDO.ICBMOLFPHOF.Length != 0)
			{
				ICBMOLFPHOF = FAGMGGJEEDO.ICBMOLFPHOF;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LJBEAPKEGKO()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
