using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LNLCIDBDMBI : IMessage<LNLCIDBDMBI>, IMessage, IEquatable<LNLCIDBDMBI>, IDeepCloneable<LNLCIDBDMBI>, IBufferMessage
{
	private static readonly MessageParser<LNLCIDBDMBI> MMNJJHHIGGP = new MessageParser<LNLCIDBDMBI>(() => new LNLCIDBDMBI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BDIIPJMILBM = 1;

	private uint NOFIBMMNNFF;

	public const int IOOACKICJFG = 2;

	private uint MOMKLPOJKBP;

	public const int MJOCECMABDA = 3;

	private bool AIABGFIGLDJ;

	public const int GCNBJAFMHML = 4;

	private bool OHCAGDOGIBB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LNLCIDBDMBI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DbBaseReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IMEEFFLOGPK
	{
		get
		{
			return NOFIBMMNNFF;
		}
		set
		{
			NOFIBMMNNFF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KHCPNIKBHAL
	{
		get
		{
			return MOMKLPOJKBP;
		}
		set
		{
			MOMKLPOJKBP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool PCPFALMGEFF
	{
		get
		{
			return AIABGFIGLDJ;
		}
		set
		{
			AIABGFIGLDJ = value;
		}
	}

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (IMEEFFLOGPK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IMEEFFLOGPK);
		}
		if (KHCPNIKBHAL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KHCPNIKBHAL);
		}
		if (PCPFALMGEFF)
		{
			num += 2;
		}
		if (EKJCMIJMLDO)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LNLCIDBDMBI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IMEEFFLOGPK != 0)
			{
				IMEEFFLOGPK = FAGMGGJEEDO.IMEEFFLOGPK;
			}
			if (FAGMGGJEEDO.KHCPNIKBHAL != 0)
			{
				KHCPNIKBHAL = FAGMGGJEEDO.KHCPNIKBHAL;
			}
			if (FAGMGGJEEDO.PCPFALMGEFF)
			{
				PCPFALMGEFF = FAGMGGJEEDO.PCPFALMGEFF;
			}
			if (FAGMGGJEEDO.EKJCMIJMLDO)
			{
				EKJCMIJMLDO = FAGMGGJEEDO.EKJCMIJMLDO;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LNLCIDBDMBI Clone()
	{
		return new LNLCIDBDMBI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LNLCIDBDMBI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IMEEFFLOGPK != FAGMGGJEEDO.IMEEFFLOGPK)
		{
			return false;
		}
		if (KHCPNIKBHAL != FAGMGGJEEDO.KHCPNIKBHAL)
		{
			return false;
		}
		if (PCPFALMGEFF != FAGMGGJEEDO.PCPFALMGEFF)
		{
			return false;
		}
		if (EKJCMIJMLDO != FAGMGGJEEDO.EKJCMIJMLDO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				IMEEFFLOGPK = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				KHCPNIKBHAL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				PCPFALMGEFF = NJLELAOLJLP.ReadBool();
				break;
			case 32u:
				EKJCMIJMLDO = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LNLCIDBDMBI()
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
	public override int GetHashCode()
	{
		int num = 1;
		if (IMEEFFLOGPK != 0)
		{
			num ^= IMEEFFLOGPK.GetHashCode();
		}
		if (KHCPNIKBHAL != 0)
		{
			num ^= KHCPNIKBHAL.GetHashCode();
		}
		if (PCPFALMGEFF)
		{
			num ^= PCPFALMGEFF.GetHashCode();
		}
		if (EKJCMIJMLDO)
		{
			num ^= EKJCMIJMLDO.GetHashCode();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IMEEFFLOGPK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(IMEEFFLOGPK);
		}
		if (KHCPNIKBHAL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KHCPNIKBHAL);
		}
		if (PCPFALMGEFF)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(PCPFALMGEFF);
		}
		if (EKJCMIJMLDO)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(EKJCMIJMLDO);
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
		return Equals(FAGMGGJEEDO as LNLCIDBDMBI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LNLCIDBDMBI(LNLCIDBDMBI FAGMGGJEEDO)
		: this()
	{
		NOFIBMMNNFF = FAGMGGJEEDO.NOFIBMMNNFF;
		MOMKLPOJKBP = FAGMGGJEEDO.MOMKLPOJKBP;
		AIABGFIGLDJ = FAGMGGJEEDO.AIABGFIGLDJ;
		OHCAGDOGIBB = FAGMGGJEEDO.OHCAGDOGIBB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
