using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DKIDLHKDLEO : IMessage<DKIDLHKDLEO>, IMessage, IEquatable<DKIDLHKDLEO>, IDeepCloneable<DKIDLHKDLEO>, IBufferMessage
{
	private static readonly MessageParser<DKIDLHKDLEO> MMNJJHHIGGP = new MessageParser<DKIDLHKDLEO>(() => new DKIDLHKDLEO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CJFMDKKHNMC = 1;

	private int EFHFLEPFFPD;

	public const int MLMKHPNNAIB = 2;

	private bool HDEOHDMNKCF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DKIDLHKDLEO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BarrackReflection.Descriptor.MessageTypes.get_Item(8);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int JCHCLFFNDMP
	{
		get
		{
			return EFHFLEPFFPD;
		}
		set
		{
			EFHFLEPFFPD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool IKFFICPOOHM
	{
		get
		{
			return HDEOHDMNKCF;
		}
		set
		{
			HDEOHDMNKCF = value;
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (JCHCLFFNDMP != 0)
		{
			num ^= JCHCLFFNDMP.GetHashCode();
		}
		if (IKFFICPOOHM)
		{
			num ^= IKFFICPOOHM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DKIDLHKDLEO Clone()
	{
		return new DKIDLHKDLEO(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DKIDLHKDLEO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JCHCLFFNDMP != 0)
			{
				JCHCLFFNDMP = FAGMGGJEEDO.JCHCLFFNDMP;
			}
			if (FAGMGGJEEDO.IKFFICPOOHM)
			{
				IKFFICPOOHM = FAGMGGJEEDO.IKFFICPOOHM;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				JCHCLFFNDMP = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				IKFFICPOOHM = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DKIDLHKDLEO(DKIDLHKDLEO FAGMGGJEEDO)
		: this()
	{
		EFHFLEPFFPD = FAGMGGJEEDO.EFHFLEPFFPD;
		HDEOHDMNKCF = FAGMGGJEEDO.HDEOHDMNKCF;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DKIDLHKDLEO);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(DKIDLHKDLEO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JCHCLFFNDMP != FAGMGGJEEDO.JCHCLFFNDMP)
		{
			return false;
		}
		if (IKFFICPOOHM != FAGMGGJEEDO.IKFFICPOOHM)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (JCHCLFFNDMP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JCHCLFFNDMP);
		}
		if (IKFFICPOOHM)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DKIDLHKDLEO()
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JCHCLFFNDMP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(JCHCLFFNDMP);
		}
		if (IKFFICPOOHM)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(IKFFICPOOHM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
