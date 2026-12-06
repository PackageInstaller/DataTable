using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HJHEGOOEAEJ : IMessage<HJHEGOOEAEJ>, IMessage, IEquatable<HJHEGOOEAEJ>, IDeepCloneable<HJHEGOOEAEJ>, IBufferMessage
{
	private static readonly MessageParser<HJHEGOOEAEJ> MMNJJHHIGGP = new MessageParser<HJHEGOOEAEJ>(() => new HJHEGOOEAEJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FDKHLMIMDFN = 1;

	private int KNMOEHPGIFE;

	public const int CLLODEIEOAH = 2;

	private int PAMMMKFPKII;

	public const int GEFCMDNGDMB = 3;

	private int JGAIPMMCCPI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HJHEGOOEAEJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => NNINJKGIHNM.AJBGJDMNCDO.MessageTypes.get_Item(9);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DDILEODAMJI
	{
		get
		{
			return PAMMMKFPKII;
		}
		set
		{
			PAMMMKFPKII = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int ODMLFBDBIEH
	{
		get
		{
			return JGAIPMMCCPI;
		}
		set
		{
			JGAIPMMCCPI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HJHEGOOEAEJ(HJHEGOOEAEJ FAGMGGJEEDO)
		: this()
	{
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		PAMMMKFPKII = FAGMGGJEEDO.PAMMMKFPKII;
		JGAIPMMCCPI = FAGMGGJEEDO.JGAIPMMCCPI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NIGNAOPNOIE);
		}
		if (DDILEODAMJI != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DDILEODAMJI);
		}
		if (ODMLFBDBIEH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ODMLFBDBIEH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				NIGNAOPNOIE = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				DDILEODAMJI = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				ODMLFBDBIEH = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(HJHEGOOEAEJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (DDILEODAMJI != FAGMGGJEEDO.DDILEODAMJI)
		{
			return false;
		}
		if (ODMLFBDBIEH != FAGMGGJEEDO.ODMLFBDBIEH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HJHEGOOEAEJ()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HJHEGOOEAEJ);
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
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(NIGNAOPNOIE);
		}
		if (DDILEODAMJI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(DDILEODAMJI);
		}
		if (ODMLFBDBIEH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(ODMLFBDBIEH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(HJHEGOOEAEJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
			{
				NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
			}
			if (FAGMGGJEEDO.DDILEODAMJI != 0)
			{
				DDILEODAMJI = FAGMGGJEEDO.DDILEODAMJI;
			}
			if (FAGMGGJEEDO.ODMLFBDBIEH != 0)
			{
				ODMLFBDBIEH = FAGMGGJEEDO.ODMLFBDBIEH;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HJHEGOOEAEJ Clone()
	{
		return new HJHEGOOEAEJ(this);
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
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (DDILEODAMJI != 0)
		{
			num ^= DDILEODAMJI.GetHashCode();
		}
		if (ODMLFBDBIEH != 0)
		{
			num ^= ODMLFBDBIEH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
