using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BGDMIGLJADM : IMessage<BGDMIGLJADM>, IMessage, IEquatable<BGDMIGLJADM>, IDeepCloneable<BGDMIGLJADM>, IBufferMessage
{
	private static readonly MessageParser<BGDMIGLJADM> MMNJJHHIGGP = new MessageParser<BGDMIGLJADM>(() => new BGDMIGLJADM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GCNBJAFMHML = 1;

	private bool OHCAGDOGIBB;

	public const int ALLFMMKEGPC = 2;

	private long OLGJPOIBPMM;

	public const int LJBIJJGOFLL = 3;

	private long OMAJABJDNOB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BGDMIGLJADM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(40);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool EKJCMIJMLDO
	{
		get
		{
			return OHCAGDOGIBB;
		}
		set
		{
			OHCAGDOGIBB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long INGKKACELNO
	{
		get
		{
			return OLGJPOIBPMM;
		}
		set
		{
			OLGJPOIBPMM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long OLHCEDOOEKK
	{
		get
		{
			return OMAJABJDNOB;
		}
		set
		{
			OMAJABJDNOB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BGDMIGLJADM Clone()
	{
		return new BGDMIGLJADM(this);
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
				EKJCMIJMLDO = NJLELAOLJLP.ReadBool();
				break;
			case 16u:
				INGKKACELNO = NJLELAOLJLP.ReadInt64();
				break;
			case 24u:
				OLHCEDOOEKK = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BGDMIGLJADM()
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
		if (EKJCMIJMLDO)
		{
			num += 2;
		}
		if (INGKKACELNO != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(INGKKACELNO);
		}
		if (OLHCEDOOEKK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLHCEDOOEKK);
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
		if (EKJCMIJMLDO)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteBool(EKJCMIJMLDO);
		}
		if (INGKKACELNO != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(INGKKACELNO);
		}
		if (OLHCEDOOEKK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(OLHCEDOOEKK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EKJCMIJMLDO)
		{
			num ^= EKJCMIJMLDO.GetHashCode();
		}
		if (INGKKACELNO != 0L)
		{
			num ^= INGKKACELNO.GetHashCode();
		}
		if (OLHCEDOOEKK != 0L)
		{
			num ^= OLHCEDOOEKK.GetHashCode();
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BGDMIGLJADM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BGDMIGLJADM(BGDMIGLJADM FAGMGGJEEDO)
		: this()
	{
		OHCAGDOGIBB = FAGMGGJEEDO.OHCAGDOGIBB;
		OLGJPOIBPMM = FAGMGGJEEDO.OLGJPOIBPMM;
		OMAJABJDNOB = FAGMGGJEEDO.OMAJABJDNOB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BGDMIGLJADM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EKJCMIJMLDO != FAGMGGJEEDO.EKJCMIJMLDO)
		{
			return false;
		}
		if (INGKKACELNO != FAGMGGJEEDO.INGKKACELNO)
		{
			return false;
		}
		if (OLHCEDOOEKK != FAGMGGJEEDO.OLHCEDOOEKK)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BGDMIGLJADM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EKJCMIJMLDO)
			{
				EKJCMIJMLDO = FAGMGGJEEDO.EKJCMIJMLDO;
			}
			if (FAGMGGJEEDO.INGKKACELNO != 0L)
			{
				INGKKACELNO = FAGMGGJEEDO.INGKKACELNO;
			}
			if (FAGMGGJEEDO.OLHCEDOOEKK != 0L)
			{
				OLHCEDOOEKK = FAGMGGJEEDO.OLHCEDOOEKK;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
