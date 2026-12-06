using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class MAOBEPCCOKN : IMessage<MAOBEPCCOKN>, IMessage, IEquatable<MAOBEPCCOKN>, IDeepCloneable<MAOBEPCCOKN>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<MAOBEPCCOKN> MMNJJHHIGGP = new MessageParser<MAOBEPCCOKN>(() => new MAOBEPCCOKN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GKGBPPGJCDA = 1;

	private uint DBKLDCOIKLN;

	public const int MAGOLPCLBAH = 2;

	private uint ABIDNMEAECB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<MAOBEPCCOKN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(37);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OFLLGDEPLDD
	{
		get
		{
			return DBKLDCOIKLN;
		}
		set
		{
			DBKLDCOIKLN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BCDCKBCAAEM
	{
		get
		{
			return ABIDNMEAECB;
		}
		set
		{
			ABIDNMEAECB = value;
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MAOBEPCCOKN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OFLLGDEPLDD != 0)
			{
				OFLLGDEPLDD = FAGMGGJEEDO.OFLLGDEPLDD;
			}
			if (FAGMGGJEEDO.BCDCKBCAAEM != 0)
			{
				BCDCKBCAAEM = FAGMGGJEEDO.BCDCKBCAAEM;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OFLLGDEPLDD != 0)
		{
			num ^= OFLLGDEPLDD.GetHashCode();
		}
		if (BCDCKBCAAEM != 0)
		{
			num ^= BCDCKBCAAEM.GetHashCode();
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
				OFLLGDEPLDD = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BCDCKBCAAEM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MAOBEPCCOKN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OFLLGDEPLDD != FAGMGGJEEDO.OFLLGDEPLDD)
		{
			return false;
		}
		if (BCDCKBCAAEM != FAGMGGJEEDO.BCDCKBCAAEM)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MAOBEPCCOKN()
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
	public MAOBEPCCOKN Clone()
	{
		return new MAOBEPCCOKN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MAOBEPCCOKN);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OFLLGDEPLDD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OFLLGDEPLDD);
		}
		if (BCDCKBCAAEM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BCDCKBCAAEM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OFLLGDEPLDD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OFLLGDEPLDD);
		}
		if (BCDCKBCAAEM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BCDCKBCAAEM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MAOBEPCCOKN(MAOBEPCCOKN FAGMGGJEEDO)
		: this()
	{
		DBKLDCOIKLN = FAGMGGJEEDO.DBKLDCOIKLN;
		ABIDNMEAECB = FAGMGGJEEDO.ABIDNMEAECB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 12138u;
	}
}
