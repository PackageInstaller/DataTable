using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KIBHIIEOPFP : IMessage<KIBHIIEOPFP>, IMessage, IEquatable<KIBHIIEOPFP>, IDeepCloneable<KIBHIIEOPFP>, IBufferMessage
{
	private static readonly MessageParser<KIBHIIEOPFP> MMNJJHHIGGP = new MessageParser<KIBHIIEOPFP>(() => new KIBHIIEOPFP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DOCHGJODDMI = 1;

	private int NLFIFIOECCD;

	public const int LPPNKIMBNHB = 2;

	private int NMMHJLFEBGL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KIBHIIEOPFP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(38);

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
	public override int GetHashCode()
	{
		int num = 1;
		if (BDFDDDMNJBL != 0)
		{
			num ^= BDFDDDMNJBL.GetHashCode();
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
	public KIBHIIEOPFP()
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
				AOHJHBNOAIM = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(KIBHIIEOPFP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BDFDDDMNJBL != 0)
			{
				BDFDDDMNJBL = FAGMGGJEEDO.BDFDDDMNJBL;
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KIBHIIEOPFP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KIBHIIEOPFP FAGMGGJEEDO)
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
		if (AOHJHBNOAIM != FAGMGGJEEDO.AOHJHBNOAIM)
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
		if (BDFDDDMNJBL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BDFDDDMNJBL);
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
	public KIBHIIEOPFP(KIBHIIEOPFP FAGMGGJEEDO)
		: this()
	{
		NLFIFIOECCD = FAGMGGJEEDO.NLFIFIOECCD;
		NMMHJLFEBGL = FAGMGGJEEDO.NMMHJLFEBGL;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KIBHIIEOPFP Clone()
	{
		return new KIBHIIEOPFP(this);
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
		if (AOHJHBNOAIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(AOHJHBNOAIM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
