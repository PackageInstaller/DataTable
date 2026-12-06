using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KAFNHLIEPJL : IMessage<KAFNHLIEPJL>, IMessage, IEquatable<KAFNHLIEPJL>, IDeepCloneable<KAFNHLIEPJL>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class DMNKIOEJCKI
	{
		public enum CGOBEMIHBLE
		{
			[OriginalName("Use")]
			Use,
			[OriginalName("Add")]
			Add,
			[OriginalName("Remove")]
			Remove
		}
	}

	private static readonly MessageParser<KAFNHLIEPJL> MMNJJHHIGGP = new MessageParser<KAFNHLIEPJL>(() => new KAFNHLIEPJL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BNADFNCBHGG = 1;

	private DMNKIOEJCKI.CGOBEMIHBLE BDAPELOHHMP;

	public const int ANHEJGGPGEF = 2;

	private uint NJLOIHHEDON;

	public const int JGJKJOBPADL = 3;

	private uint NCEIOGKCBOE;

	public const int EGHNMHIEJIK = 4;

	private uint EAFJLHPKNMB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KAFNHLIEPJL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(35);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DMNKIOEJCKI.CGOBEMIHBLE EJGMPDHKDLH
	{
		get
		{
			return BDAPELOHHMP;
		}
		set
		{
			BDAPELOHHMP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KPKKJEPOBKD
	{
		get
		{
			return NJLOIHHEDON;
		}
		set
		{
			NJLOIHHEDON = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MAGNCOPIAEO
	{
		get
		{
			return NCEIOGKCBOE;
		}
		set
		{
			NCEIOGKCBOE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KAMDBEALJBC
	{
		get
		{
			return EAFJLHPKNMB;
		}
		set
		{
			EAFJLHPKNMB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KAFNHLIEPJL()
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
	public KAFNHLIEPJL Clone()
	{
		return new KAFNHLIEPJL(this);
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
				EJGMPDHKDLH = (DMNKIOEJCKI.CGOBEMIHBLE)NJLELAOLJLP.ReadEnum();
				break;
			case 16u:
				KPKKJEPOBKD = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MAGNCOPIAEO = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				KAMDBEALJBC = NJLELAOLJLP.ReadUInt32();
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EJGMPDHKDLH != DMNKIOEJCKI.CGOBEMIHBLE.Use)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)EJGMPDHKDLH);
		}
		if (KPKKJEPOBKD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KPKKJEPOBKD);
		}
		if (MAGNCOPIAEO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MAGNCOPIAEO);
		}
		if (KAMDBEALJBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(KAMDBEALJBC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (EJGMPDHKDLH != DMNKIOEJCKI.CGOBEMIHBLE.Use)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EJGMPDHKDLH);
		}
		if (KPKKJEPOBKD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPKKJEPOBKD);
		}
		if (MAGNCOPIAEO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MAGNCOPIAEO);
		}
		if (KAMDBEALJBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KAMDBEALJBC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KAFNHLIEPJL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EJGMPDHKDLH != FAGMGGJEEDO.EJGMPDHKDLH)
		{
			return false;
		}
		if (KPKKJEPOBKD != FAGMGGJEEDO.KPKKJEPOBKD)
		{
			return false;
		}
		if (MAGNCOPIAEO != FAGMGGJEEDO.MAGNCOPIAEO)
		{
			return false;
		}
		if (KAMDBEALJBC != FAGMGGJEEDO.KAMDBEALJBC)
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
		if (EJGMPDHKDLH != DMNKIOEJCKI.CGOBEMIHBLE.Use)
		{
			num ^= EJGMPDHKDLH.GetHashCode();
		}
		if (KPKKJEPOBKD != 0)
		{
			num ^= KPKKJEPOBKD.GetHashCode();
		}
		if (MAGNCOPIAEO != 0)
		{
			num ^= MAGNCOPIAEO.GetHashCode();
		}
		if (KAMDBEALJBC != 0)
		{
			num ^= KAMDBEALJBC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KAFNHLIEPJL(KAFNHLIEPJL FAGMGGJEEDO)
		: this()
	{
		BDAPELOHHMP = FAGMGGJEEDO.BDAPELOHHMP;
		NJLOIHHEDON = FAGMGGJEEDO.NJLOIHHEDON;
		NCEIOGKCBOE = FAGMGGJEEDO.NCEIOGKCBOE;
		EAFJLHPKNMB = FAGMGGJEEDO.EAFJLHPKNMB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(KAFNHLIEPJL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EJGMPDHKDLH != DMNKIOEJCKI.CGOBEMIHBLE.Use)
			{
				EJGMPDHKDLH = FAGMGGJEEDO.EJGMPDHKDLH;
			}
			if (FAGMGGJEEDO.KPKKJEPOBKD != 0)
			{
				KPKKJEPOBKD = FAGMGGJEEDO.KPKKJEPOBKD;
			}
			if (FAGMGGJEEDO.MAGNCOPIAEO != 0)
			{
				MAGNCOPIAEO = FAGMGGJEEDO.MAGNCOPIAEO;
			}
			if (FAGMGGJEEDO.KAMDBEALJBC != 0)
			{
				KAMDBEALJBC = FAGMGGJEEDO.KAMDBEALJBC;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KAFNHLIEPJL);
	}
}
