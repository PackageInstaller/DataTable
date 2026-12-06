using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GMPCEBHIIIA : IMessage<GMPCEBHIIIA>, IMessage, IEquatable<GMPCEBHIIIA>, IDeepCloneable<GMPCEBHIIIA>, IBufferMessage
{
	private static readonly MessageParser<GMPCEBHIIIA> MMNJJHHIGGP = new MessageParser<GMPCEBHIIIA>(() => new GMPCEBHIIIA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NBEGPKJJLKF = 1;

	private uint CAIFGNFPNPD;

	public const int OODLELMOIPM = 2;

	private uint OEOGPCIPEON;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GMPCEBHIIIA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(102);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HJAJDIOHKIK
	{
		get
		{
			return CAIFGNFPNPD;
		}
		set
		{
			CAIFGNFPNPD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OHDPBEGBBPK
	{
		get
		{
			return OEOGPCIPEON;
		}
		set
		{
			OEOGPCIPEON = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (HJAJDIOHKIK != 0)
		{
			num ^= HJAJDIOHKIK.GetHashCode();
		}
		if (OHDPBEGBBPK != 0)
		{
			num ^= OHDPBEGBBPK.GetHashCode();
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
	public void MergeFrom(GMPCEBHIIIA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HJAJDIOHKIK != 0)
			{
				HJAJDIOHKIK = FAGMGGJEEDO.HJAJDIOHKIK;
			}
			if (FAGMGGJEEDO.OHDPBEGBBPK != 0)
			{
				OHDPBEGBBPK = FAGMGGJEEDO.OHDPBEGBBPK;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (HJAJDIOHKIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HJAJDIOHKIK);
		}
		if (OHDPBEGBBPK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OHDPBEGBBPK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				HJAJDIOHKIK = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OHDPBEGBBPK = NJLELAOLJLP.ReadUInt32();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HJAJDIOHKIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HJAJDIOHKIK);
		}
		if (OHDPBEGBBPK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OHDPBEGBBPK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GMPCEBHIIIA Clone()
	{
		return new GMPCEBHIIIA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GMPCEBHIIIA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HJAJDIOHKIK != FAGMGGJEEDO.HJAJDIOHKIK)
		{
			return false;
		}
		if (OHDPBEGBBPK != FAGMGGJEEDO.OHDPBEGBBPK)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GMPCEBHIIIA(GMPCEBHIIIA FAGMGGJEEDO)
		: this()
	{
		CAIFGNFPNPD = FAGMGGJEEDO.CAIFGNFPNPD;
		OEOGPCIPEON = FAGMGGJEEDO.OEOGPCIPEON;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GMPCEBHIIIA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GMPCEBHIIIA()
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
