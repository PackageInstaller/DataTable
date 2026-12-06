using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PFNDAPIABHB : IMessage<PFNDAPIABHB>, IMessage, IEquatable<PFNDAPIABHB>, IDeepCloneable<PFNDAPIABHB>, IBufferMessage
{
	private static readonly MessageParser<PFNDAPIABHB> MMNJJHHIGGP = new MessageParser<PFNDAPIABHB>(() => new PFNDAPIABHB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NKNMHLACOHC = 1;

	private uint AACEGJBIMID;

	public const int DGOBBDEGENA = 2;

	private uint NANJPINOMEK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<PFNDAPIABHB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => HighPvpReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JNMBCMFDCOD
	{
		get
		{
			return AACEGJBIMID;
		}
		set
		{
			AACEGJBIMID = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FKHKJLLHDAL
	{
		get
		{
			return NANJPINOMEK;
		}
		set
		{
			NANJPINOMEK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JNMBCMFDCOD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JNMBCMFDCOD);
		}
		if (FKHKJLLHDAL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FKHKJLLHDAL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PFNDAPIABHB(PFNDAPIABHB FAGMGGJEEDO)
		: this()
	{
		AACEGJBIMID = FAGMGGJEEDO.AACEGJBIMID;
		NANJPINOMEK = FAGMGGJEEDO.NANJPINOMEK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (JNMBCMFDCOD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JNMBCMFDCOD);
		}
		if (FKHKJLLHDAL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FKHKJLLHDAL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PFNDAPIABHB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JNMBCMFDCOD != 0)
			{
				JNMBCMFDCOD = FAGMGGJEEDO.JNMBCMFDCOD;
			}
			if (FAGMGGJEEDO.FKHKJLLHDAL != 0)
			{
				FKHKJLLHDAL = FAGMGGJEEDO.FKHKJLLHDAL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PFNDAPIABHB Clone()
	{
		return new PFNDAPIABHB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (JNMBCMFDCOD != 0)
		{
			num ^= JNMBCMFDCOD.GetHashCode();
		}
		if (FKHKJLLHDAL != 0)
		{
			num ^= FKHKJLLHDAL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PFNDAPIABHB);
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
				JNMBCMFDCOD = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				FKHKJLLHDAL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PFNDAPIABHB()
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PFNDAPIABHB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JNMBCMFDCOD != FAGMGGJEEDO.JNMBCMFDCOD)
		{
			return false;
		}
		if (FKHKJLLHDAL != FAGMGGJEEDO.FKHKJLLHDAL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
