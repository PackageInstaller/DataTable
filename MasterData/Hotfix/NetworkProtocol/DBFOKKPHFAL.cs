using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DBFOKKPHFAL : IMessage<DBFOKKPHFAL>, IMessage, IEquatable<DBFOKKPHFAL>, IDeepCloneable<DBFOKKPHFAL>, IBufferMessage
{
	private static readonly MessageParser<DBFOKKPHFAL> MMNJJHHIGGP = new MessageParser<DBFOKKPHFAL>(() => new DBFOKKPHFAL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CDJDGFICLKB = 2;

	private uint DODDBMOHJEM;

	public const int LDKLOJBPEBF = 3;

	private uint JEDMMGGJLHE;

	public const int EAOCPIOAAIL = 4;

	private uint BOMOCDMIHJH;

	public const int EPOEAFDGDAH = 5;

	private uint AMLGLJECACO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DBFOKKPHFAL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LKOFFGEAJNJ
	{
		get
		{
			return DODDBMOHJEM;
		}
		set
		{
			DODDBMOHJEM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IBNGOMEDHEE
	{
		get
		{
			return JEDMMGGJLHE;
		}
		set
		{
			JEDMMGGJLHE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ECFJNJHLJDG
	{
		get
		{
			return BOMOCDMIHJH;
		}
		set
		{
			BOMOCDMIHJH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EJBHBKNNKFC
	{
		get
		{
			return AMLGLJECACO;
		}
		set
		{
			AMLGLJECACO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DBFOKKPHFAL(DBFOKKPHFAL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		DODDBMOHJEM = FAGMGGJEEDO.DODDBMOHJEM;
		JEDMMGGJLHE = FAGMGGJEEDO.JEDMMGGJLHE;
		BOMOCDMIHJH = FAGMGGJEEDO.BOMOCDMIHJH;
		AMLGLJECACO = FAGMGGJEEDO.AMLGLJECACO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (LKOFFGEAJNJ != 0)
		{
			num ^= LKOFFGEAJNJ.GetHashCode();
		}
		if (IBNGOMEDHEE != 0)
		{
			num ^= IBNGOMEDHEE.GetHashCode();
		}
		if (ECFJNJHLJDG != 0)
		{
			num ^= ECFJNJHLJDG.GetHashCode();
		}
		if (EJBHBKNNKFC != 0)
		{
			num ^= EJBHBKNNKFC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DBFOKKPHFAL Clone()
	{
		return new DBFOKKPHFAL(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(DBFOKKPHFAL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (LKOFFGEAJNJ != FAGMGGJEEDO.LKOFFGEAJNJ)
		{
			return false;
		}
		if (IBNGOMEDHEE != FAGMGGJEEDO.IBNGOMEDHEE)
		{
			return false;
		}
		if (ECFJNJHLJDG != FAGMGGJEEDO.ECFJNJHLJDG)
		{
			return false;
		}
		if (EJBHBKNNKFC != FAGMGGJEEDO.EJBHBKNNKFC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DBFOKKPHFAL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.LKOFFGEAJNJ != 0)
			{
				LKOFFGEAJNJ = FAGMGGJEEDO.LKOFFGEAJNJ;
			}
			if (FAGMGGJEEDO.IBNGOMEDHEE != 0)
			{
				IBNGOMEDHEE = FAGMGGJEEDO.IBNGOMEDHEE;
			}
			if (FAGMGGJEEDO.ECFJNJHLJDG != 0)
			{
				ECFJNJHLJDG = FAGMGGJEEDO.ECFJNJHLJDG;
			}
			if (FAGMGGJEEDO.EJBHBKNNKFC != 0)
			{
				EJBHBKNNKFC = FAGMGGJEEDO.EJBHBKNNKFC;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (LKOFFGEAJNJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LKOFFGEAJNJ);
		}
		if (IBNGOMEDHEE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IBNGOMEDHEE);
		}
		if (ECFJNJHLJDG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(ECFJNJHLJDG);
		}
		if (EJBHBKNNKFC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(EJBHBKNNKFC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (LKOFFGEAJNJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LKOFFGEAJNJ);
		}
		if (IBNGOMEDHEE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IBNGOMEDHEE);
		}
		if (ECFJNJHLJDG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ECFJNJHLJDG);
		}
		if (EJBHBKNNKFC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EJBHBKNNKFC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DBFOKKPHFAL);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DBFOKKPHFAL()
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				LKOFFGEAJNJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IBNGOMEDHEE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				ECFJNJHLJDG = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				EJBHBKNNKFC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
