using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NLFFOLNPMHP : IMessage<NLFFOLNPMHP>, IMessage, IEquatable<NLFFOLNPMHP>, IDeepCloneable<NLFFOLNPMHP>, IBufferMessage
{
	private static readonly MessageParser<NLFFOLNPMHP> MMNJJHHIGGP = new MessageParser<NLFFOLNPMHP>(() => new NLFFOLNPMHP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PLCEEJOMEIE = 1;

	private int LKKGOHOCMNJ;

	public const int LABCDAFKDOI = 2;

	private int BBIDLKAOJLP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NLFFOLNPMHP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovItemReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int FGJNLDPGLHB
	{
		get
		{
			return LKKGOHOCMNJ;
		}
		set
		{
			LKKGOHOCMNJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ODKBLGEPPDD
	{
		get
		{
			return BBIDLKAOJLP;
		}
		set
		{
			BBIDLKAOJLP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NLFFOLNPMHP()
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FGJNLDPGLHB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FGJNLDPGLHB);
		}
		if (ODKBLGEPPDD != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ODKBLGEPPDD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NLFFOLNPMHP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FGJNLDPGLHB != FAGMGGJEEDO.FGJNLDPGLHB)
		{
			return false;
		}
		if (ODKBLGEPPDD != FAGMGGJEEDO.ODKBLGEPPDD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FGJNLDPGLHB != 0)
		{
			num ^= FGJNLDPGLHB.GetHashCode();
		}
		if (ODKBLGEPPDD != 0)
		{
			num ^= ODKBLGEPPDD.GetHashCode();
		}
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
		return Equals(FAGMGGJEEDO as NLFFOLNPMHP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NLFFOLNPMHP(NLFFOLNPMHP FAGMGGJEEDO)
		: this()
	{
		LKKGOHOCMNJ = FAGMGGJEEDO.LKKGOHOCMNJ;
		BBIDLKAOJLP = FAGMGGJEEDO.BBIDLKAOJLP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NLFFOLNPMHP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FGJNLDPGLHB != 0)
			{
				FGJNLDPGLHB = FAGMGGJEEDO.FGJNLDPGLHB;
			}
			if (FAGMGGJEEDO.ODKBLGEPPDD != 0)
			{
				ODKBLGEPPDD = FAGMGGJEEDO.ODKBLGEPPDD;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NLFFOLNPMHP Clone()
	{
		return new NLFFOLNPMHP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FGJNLDPGLHB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(FGJNLDPGLHB);
		}
		if (ODKBLGEPPDD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(ODKBLGEPPDD);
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
			case 8u:
				FGJNLDPGLHB = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				ODKBLGEPPDD = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}
}
