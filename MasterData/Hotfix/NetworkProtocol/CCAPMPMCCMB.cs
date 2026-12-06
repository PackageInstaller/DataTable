using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CCAPMPMCCMB : IMessage<CCAPMPMCCMB>, IMessage, IEquatable<CCAPMPMCCMB>, IDeepCloneable<CCAPMPMCCMB>, IBufferMessage
{
	private static readonly MessageParser<CCAPMPMCCMB> MMNJJHHIGGP = new MessageParser<CCAPMPMCCMB>(() => new CCAPMPMCCMB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IONGMIOIBCI = 1;

	private int ANMLIJDEEOL;

	public const int HBFCONPDCNI = 2;

	private int JDBPEFKODDK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CCAPMPMCCMB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => HKFLIBNNIOL.AJBGJDMNCDO.MessageTypes.get_Item(53);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int BMNBPLFGEPD
	{
		get
		{
			return ANMLIJDEEOL;
		}
		set
		{
			ANMLIJDEEOL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int PHGBEILDNCE
	{
		get
		{
			return JDBPEFKODDK;
		}
		set
		{
			JDBPEFKODDK = value;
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
				BMNBPLFGEPD = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				PHGBEILDNCE = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CCAPMPMCCMB()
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CCAPMPMCCMB Clone()
	{
		return new CCAPMPMCCMB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CCAPMPMCCMB(CCAPMPMCCMB FAGMGGJEEDO)
		: this()
	{
		ANMLIJDEEOL = FAGMGGJEEDO.ANMLIJDEEOL;
		JDBPEFKODDK = FAGMGGJEEDO.JDBPEFKODDK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BMNBPLFGEPD != 0)
		{
			num ^= BMNBPLFGEPD.GetHashCode();
		}
		if (PHGBEILDNCE != 0)
		{
			num ^= PHGBEILDNCE.GetHashCode();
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
		if (BMNBPLFGEPD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(BMNBPLFGEPD);
		}
		if (PHGBEILDNCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(PHGBEILDNCE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public bool Equals(CCAPMPMCCMB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BMNBPLFGEPD != FAGMGGJEEDO.BMNBPLFGEPD)
		{
			return false;
		}
		if (PHGBEILDNCE != FAGMGGJEEDO.PHGBEILDNCE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CCAPMPMCCMB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BMNBPLFGEPD != 0)
			{
				BMNBPLFGEPD = FAGMGGJEEDO.BMNBPLFGEPD;
			}
			if (FAGMGGJEEDO.PHGBEILDNCE != 0)
			{
				PHGBEILDNCE = FAGMGGJEEDO.PHGBEILDNCE;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BMNBPLFGEPD != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BMNBPLFGEPD);
		}
		if (PHGBEILDNCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PHGBEILDNCE);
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
		return Equals(FAGMGGJEEDO as CCAPMPMCCMB);
	}
}
