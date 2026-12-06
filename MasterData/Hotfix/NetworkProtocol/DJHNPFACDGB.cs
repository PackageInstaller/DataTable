using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DJHNPFACDGB : IMessage<DJHNPFACDGB>, IMessage, IEquatable<DJHNPFACDGB>, IDeepCloneable<DJHNPFACDGB>, IBufferMessage
{
	private static readonly MessageParser<DJHNPFACDGB> MMNJJHHIGGP = new MessageParser<DJHNPFACDGB>(() => new DJHNPFACDGB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DOCHGJODDMI = 1;

	private int NLFIFIOECCD;

	public const int FAMHFNNDFIP = 2;

	private int JFOIOOKHKJF;

	public const int LPPNKIMBNHB = 3;

	private int NMMHJLFEBGL;

	public const int GFAKBABKALE = 4;

	private int GMKKMHBCJAJ;

	public const int EGFIOLIMOEA = 5;

	private int KIKHBMGIOOG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DJHNPFACDGB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(41);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PDEGCNKGNBH
	{
		get
		{
			return GMKKMHBCJAJ;
		}
		set
		{
			GMKKMHBCJAJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PBOENHEDBNJ
	{
		get
		{
			return KIKHBMGIOOG;
		}
		set
		{
			KIKHBMGIOOG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DJHNPFACDGB()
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
		if (PDEGCNKGNBH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PDEGCNKGNBH);
		}
		if (PBOENHEDBNJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PBOENHEDBNJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
		if (PDEGCNKGNBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(PDEGCNKGNBH);
		}
		if (PBOENHEDBNJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(PBOENHEDBNJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DJHNPFACDGB FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.PDEGCNKGNBH != 0)
			{
				PDEGCNKGNBH = FAGMGGJEEDO.PDEGCNKGNBH;
			}
			if (FAGMGGJEEDO.PBOENHEDBNJ != 0)
			{
				PBOENHEDBNJ = FAGMGGJEEDO.PBOENHEDBNJ;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public DJHNPFACDGB Clone()
	{
		return new DJHNPFACDGB(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(DJHNPFACDGB FAGMGGJEEDO)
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
		if (PDEGCNKGNBH != FAGMGGJEEDO.PDEGCNKGNBH)
		{
			return false;
		}
		if (PBOENHEDBNJ != FAGMGGJEEDO.PBOENHEDBNJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
		if (PDEGCNKGNBH != 0)
		{
			num ^= PDEGCNKGNBH.GetHashCode();
		}
		if (PBOENHEDBNJ != 0)
		{
			num ^= PBOENHEDBNJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DJHNPFACDGB(DJHNPFACDGB FAGMGGJEEDO)
		: this()
	{
		NLFIFIOECCD = FAGMGGJEEDO.NLFIFIOECCD;
		JFOIOOKHKJF = FAGMGGJEEDO.JFOIOOKHKJF;
		NMMHJLFEBGL = FAGMGGJEEDO.NMMHJLFEBGL;
		GMKKMHBCJAJ = FAGMGGJEEDO.GMKKMHBCJAJ;
		KIKHBMGIOOG = FAGMGGJEEDO.KIKHBMGIOOG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DJHNPFACDGB);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				BDFDDDMNJBL = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				BOMFNOBHNJA = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				AOHJHBNOAIM = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				PDEGCNKGNBH = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				PBOENHEDBNJ = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}
}
