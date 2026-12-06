using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HIDHAADGJBE : IMessage<HIDHAADGJBE>, IMessage, IEquatable<HIDHAADGJBE>, IDeepCloneable<HIDHAADGJBE>, IBufferMessage
{
	private static readonly MessageParser<HIDHAADGJBE> MMNJJHHIGGP = new MessageParser<HIDHAADGJBE>(() => new HIDHAADGJBE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EJEAMKEAMAD = 1;

	private int AJIDNBCPBNA;

	public const int NOIBGDEPFBO = 2;

	private int EPCIPIJDHLH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HIDHAADGJBE> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DPPGABCPGDH.AJBGJDMNCDO.MessageTypes.get_Item(16);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OENMBBIIOAN
	{
		get
		{
			return AJIDNBCPBNA;
		}
		set
		{
			AJIDNBCPBNA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int GMGBDPBDDDK
	{
		get
		{
			return EPCIPIJDHLH;
		}
		set
		{
			EPCIPIJDHLH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(HIDHAADGJBE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OENMBBIIOAN != FAGMGGJEEDO.OENMBBIIOAN)
		{
			return false;
		}
		if (GMGBDPBDDDK != FAGMGGJEEDO.GMGBDPBDDDK)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HIDHAADGJBE()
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
	public HIDHAADGJBE(HIDHAADGJBE FAGMGGJEEDO)
		: this()
	{
		AJIDNBCPBNA = FAGMGGJEEDO.AJIDNBCPBNA;
		EPCIPIJDHLH = FAGMGGJEEDO.EPCIPIJDHLH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				OENMBBIIOAN = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				GMGBDPBDDDK = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OENMBBIIOAN != 0)
		{
			num ^= OENMBBIIOAN.GetHashCode();
		}
		if (GMGBDPBDDDK != 0)
		{
			num ^= GMGBDPBDDDK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OENMBBIIOAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(OENMBBIIOAN);
		}
		if (GMGBDPBDDDK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(GMGBDPBDDDK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HIDHAADGJBE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OENMBBIIOAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OENMBBIIOAN);
		}
		if (GMGBDPBDDDK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GMGBDPBDDDK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HIDHAADGJBE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OENMBBIIOAN != 0)
			{
				OENMBBIIOAN = FAGMGGJEEDO.OENMBBIIOAN;
			}
			if (FAGMGGJEEDO.GMGBDPBDDDK != 0)
			{
				GMGBDPBDDDK = FAGMGGJEEDO.GMGBDPBDDDK;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HIDHAADGJBE Clone()
	{
		return new HIDHAADGJBE(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
