using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JNFILGPBKKO : IMessage<JNFILGPBKKO>, IMessage, IEquatable<JNFILGPBKKO>, IDeepCloneable<JNFILGPBKKO>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JNFILGPBKKO> MMNJJHHIGGP = new MessageParser<JNFILGPBKKO>(() => new JNFILGPBKKO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IEAHLCIAPEL = 1;

	private uint KAFIPENOOAF;

	public const int OBDFFDIAJJF = 2;

	private uint HIDAFMJINHM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JNFILGPBKKO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(33);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OIOGIAAKIGN
	{
		get
		{
			return KAFIPENOOAF;
		}
		set
		{
			KAFIPENOOAF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OJOKKLLBDIH
	{
		get
		{
			return HIDAFMJINHM;
		}
		set
		{
			HIDAFMJINHM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JNFILGPBKKO Clone()
	{
		return new JNFILGPBKKO(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OIOGIAAKIGN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIOGIAAKIGN);
		}
		if (OJOKKLLBDIH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OJOKKLLBDIH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JNFILGPBKKO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OIOGIAAKIGN != FAGMGGJEEDO.OIOGIAAKIGN)
		{
			return false;
		}
		if (OJOKKLLBDIH != FAGMGGJEEDO.OJOKKLLBDIH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JNFILGPBKKO(JNFILGPBKKO FAGMGGJEEDO)
		: this()
	{
		KAFIPENOOAF = FAGMGGJEEDO.KAFIPENOOAF;
		HIDAFMJINHM = FAGMGGJEEDO.HIDAFMJINHM;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OIOGIAAKIGN != 0)
		{
			num ^= OIOGIAAKIGN.GetHashCode();
		}
		if (OJOKKLLBDIH != 0)
		{
			num ^= OJOKKLLBDIH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JNFILGPBKKO()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JNFILGPBKKO);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JNFILGPBKKO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OIOGIAAKIGN != 0)
			{
				OIOGIAAKIGN = FAGMGGJEEDO.OIOGIAAKIGN;
			}
			if (FAGMGGJEEDO.OJOKKLLBDIH != 0)
			{
				OJOKKLLBDIH = FAGMGGJEEDO.OJOKKLLBDIH;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OIOGIAAKIGN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OIOGIAAKIGN);
		}
		if (OJOKKLLBDIH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OJOKKLLBDIH);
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
				OIOGIAAKIGN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OJOKKLLBDIH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 12128u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
