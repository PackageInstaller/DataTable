using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LOFHGBGKOJO : IMessage<LOFHGBGKOJO>, IMessage, IEquatable<LOFHGBGKOJO>, IDeepCloneable<LOFHGBGKOJO>, IBufferMessage
{
	private static readonly MessageParser<LOFHGBGKOJO> MMNJJHHIGGP = new MessageParser<LOFHGBGKOJO>(() => new LOFHGBGKOJO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DOCHGJODDMI = 1;

	private float NLFIFIOECCD;

	public const int FAMHFNNDFIP = 2;

	private float JFOIOOKHKJF;

	public const int LPPNKIMBNHB = 3;

	private float NMMHJLFEBGL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<LOFHGBGKOJO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LNNLCJNMLAG.AJBGJDMNCDO.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float BDFDDDMNJBL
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float BOMFNOBHNJA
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
	public float AOHJHBNOAIM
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
	public int CalculateSize()
	{
		int num = 0;
		if (BDFDDDMNJBL != 0f)
		{
			num += 5;
		}
		if (BOMFNOBHNJA != 0f)
		{
			num += 5;
		}
		if (AOHJHBNOAIM != 0f)
		{
			num += 5;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
			case 13u:
				BDFDDDMNJBL = NJLELAOLJLP.ReadFloat();
				break;
			case 21u:
				BOMFNOBHNJA = NJLELAOLJLP.ReadFloat();
				break;
			case 29u:
				AOHJHBNOAIM = NJLELAOLJLP.ReadFloat();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LOFHGBGKOJO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(BDFDDDMNJBL, FAGMGGJEEDO.BDFDDDMNJBL))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(BOMFNOBHNJA, FAGMGGJEEDO.BOMFNOBHNJA))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(AOHJHBNOAIM, FAGMGGJEEDO.AOHJHBNOAIM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BDFDDDMNJBL != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(BDFDDDMNJBL);
		}
		if (BOMFNOBHNJA != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(BOMFNOBHNJA);
		}
		if (AOHJHBNOAIM != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(AOHJHBNOAIM);
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LOFHGBGKOJO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LOFHGBGKOJO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BDFDDDMNJBL != 0f)
			{
				BDFDDDMNJBL = FAGMGGJEEDO.BDFDDDMNJBL;
			}
			if (FAGMGGJEEDO.BOMFNOBHNJA != 0f)
			{
				BOMFNOBHNJA = FAGMGGJEEDO.BOMFNOBHNJA;
			}
			if (FAGMGGJEEDO.AOHJHBNOAIM != 0f)
			{
				AOHJHBNOAIM = FAGMGGJEEDO.AOHJHBNOAIM;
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BDFDDDMNJBL != 0f)
		{
			PIDKCNDGKEF.WriteRawTag(13);
			PIDKCNDGKEF.WriteFloat(BDFDDDMNJBL);
		}
		if (BOMFNOBHNJA != 0f)
		{
			PIDKCNDGKEF.WriteRawTag(21);
			PIDKCNDGKEF.WriteFloat(BOMFNOBHNJA);
		}
		if (AOHJHBNOAIM != 0f)
		{
			PIDKCNDGKEF.WriteRawTag(29);
			PIDKCNDGKEF.WriteFloat(AOHJHBNOAIM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LOFHGBGKOJO Clone()
	{
		return new LOFHGBGKOJO(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LOFHGBGKOJO(LOFHGBGKOJO FAGMGGJEEDO)
		: this()
	{
		NLFIFIOECCD = FAGMGGJEEDO.NLFIFIOECCD;
		JFOIOOKHKJF = FAGMGGJEEDO.JFOIOOKHKJF;
		NMMHJLFEBGL = FAGMGGJEEDO.NMMHJLFEBGL;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LOFHGBGKOJO()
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
