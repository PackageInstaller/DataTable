using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OOIKKJJFALI : IMessage<OOIKKJJFALI>, IMessage, IEquatable<OOIKKJJFALI>, IDeepCloneable<OOIKKJJFALI>, IBufferMessage
{
	private static readonly MessageParser<OOIKKJJFALI> MMNJJHHIGGP = new MessageParser<OOIKKJJFALI>(() => new OOIKKJJFALI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DOCHGJODDMI = 1;

	private int NLFIFIOECCD;

	public const int FAMHFNNDFIP = 2;

	private int JFOIOOKHKJF;

	public const int LPPNKIMBNHB = 3;

	private int NMMHJLFEBGL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OOIKKJJFALI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(39);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int BDFDDDMNJBL
	{
		get
		{
			return NLFIFIOECCD;
		}
		set
		{
			NLFIFIOECCD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int BOMFNOBHNJA
	{
		get
		{
			return JFOIOOKHKJF;
		}
		set
		{
			JFOIOOKHKJF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AOHJHBNOAIM
	{
		get
		{
			return NMMHJLFEBGL;
		}
		set
		{
			NMMHJLFEBGL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OOIKKJJFALI(OOIKKJJFALI FAGMGGJEEDO)
		: this()
	{
		NLFIFIOECCD = FAGMGGJEEDO.NLFIFIOECCD;
		JFOIOOKHKJF = FAGMGGJEEDO.JFOIOOKHKJF;
		NMMHJLFEBGL = FAGMGGJEEDO.NMMHJLFEBGL;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(OOIKKJJFALI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BDFDDDMNJBL != 0)
			{
				BDFDDDMNJBL = FAGMGGJEEDO.BDFDDDMNJBL;
			}
			if (FAGMGGJEEDO.BOMFNOBHNJA != 0)
			{
				BOMFNOBHNJA = FAGMGGJEEDO.BOMFNOBHNJA;
			}
			if (FAGMGGJEEDO.AOHJHBNOAIM != 0)
			{
				AOHJHBNOAIM = FAGMGGJEEDO.AOHJHBNOAIM;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BDFDDDMNJBL != 0)
		{
			num ^= BDFDDDMNJBL.GetHashCode();
		}
		if (BOMFNOBHNJA != 0)
		{
			num ^= BOMFNOBHNJA.GetHashCode();
		}
		if (AOHJHBNOAIM != 0)
		{
			num ^= AOHJHBNOAIM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BDFDDDMNJBL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BDFDDDMNJBL);
		}
		if (BOMFNOBHNJA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BOMFNOBHNJA);
		}
		if (AOHJHBNOAIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AOHJHBNOAIM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OOIKKJJFALI()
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
		return Equals(FAGMGGJEEDO as OOIKKJJFALI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OOIKKJJFALI Clone()
	{
		return new OOIKKJJFALI(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(OOIKKJJFALI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BDFDDDMNJBL != FAGMGGJEEDO.BDFDDDMNJBL)
		{
			return false;
		}
		if (BOMFNOBHNJA != FAGMGGJEEDO.BOMFNOBHNJA)
		{
			return false;
		}
		if (AOHJHBNOAIM != FAGMGGJEEDO.AOHJHBNOAIM)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BDFDDDMNJBL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(BDFDDDMNJBL);
		}
		if (BOMFNOBHNJA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(BOMFNOBHNJA);
		}
		if (AOHJHBNOAIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(AOHJHBNOAIM);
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
				BDFDDDMNJBL = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				BOMFNOBHNJA = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				AOHJHBNOAIM = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}
}
