using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class GJELNCIHLHG : IMessage<GJELNCIHLHG>, IMessage, IEquatable<GJELNCIHLHG>, IDeepCloneable<GJELNCIHLHG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<GJELNCIHLHG> MMNJJHHIGGP = new MessageParser<GJELNCIHLHG>(() => new GJELNCIHLHG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MMIGOOOAHJJ = 1;

	private uint NFENNBKCHNL;

	public const int LCCPONNLFDL = 2;

	private uint GGFGHKEDIDM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GJELNCIHLHG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(70);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AMFEFLPODLP
	{
		get
		{
			return NFENNBKCHNL;
		}
		set
		{
			NFENNBKCHNL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PJANDAKLMFD
	{
		get
		{
			return GGFGHKEDIDM;
		}
		set
		{
			GGFGHKEDIDM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GJELNCIHLHG Clone()
	{
		return new GJELNCIHLHG(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (AMFEFLPODLP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(AMFEFLPODLP);
		}
		if (PJANDAKLMFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PJANDAKLMFD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GJELNCIHLHG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GJELNCIHLHG(GJELNCIHLHG FAGMGGJEEDO)
		: this()
	{
		NFENNBKCHNL = FAGMGGJEEDO.NFENNBKCHNL;
		GGFGHKEDIDM = FAGMGGJEEDO.GGFGHKEDIDM;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GJELNCIHLHG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.AMFEFLPODLP != 0)
			{
				AMFEFLPODLP = FAGMGGJEEDO.AMFEFLPODLP;
			}
			if (FAGMGGJEEDO.PJANDAKLMFD != 0)
			{
				PJANDAKLMFD = FAGMGGJEEDO.PJANDAKLMFD;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GJELNCIHLHG()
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
				AMFEFLPODLP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				PJANDAKLMFD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GJELNCIHLHG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (AMFEFLPODLP != FAGMGGJEEDO.AMFEFLPODLP)
		{
			return false;
		}
		if (PJANDAKLMFD != FAGMGGJEEDO.PJANDAKLMFD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 12495u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (AMFEFLPODLP != 0)
		{
			num ^= AMFEFLPODLP.GetHashCode();
		}
		if (PJANDAKLMFD != 0)
		{
			num ^= PJANDAKLMFD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (AMFEFLPODLP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AMFEFLPODLP);
		}
		if (PJANDAKLMFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PJANDAKLMFD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
