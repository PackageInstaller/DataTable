using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class ICGAJAGEELD : IMessage<ICGAJAGEELD>, IMessage, IEquatable<ICGAJAGEELD>, IDeepCloneable<ICGAJAGEELD>, IBufferMessage
{
	private static readonly MessageParser<ICGAJAGEELD> MMNJJHHIGGP = new MessageParser<ICGAJAGEELD>(() => new ICGAJAGEELD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHOBDNJJFKP = 1;

	private long OJBCMJOEKIJ;

	public const int AFHDEMDBMND = 2;

	private int KJJLDKJIFII;

	public const int KKFJFFJGBML = 3;

	private int FKAIFHEAPMO;

	public const int BHODCKJAOPK = 4;

	private int DMFNPBAKIGD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ICGAJAGEELD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DPPGABCPGDH.AJBGJDMNCDO.MessageTypes.get_Item(27);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long GPNEDNDNELJ
	{
		get
		{
			return OJBCMJOEKIJ;
		}
		set
		{
			OJBCMJOEKIJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GPAOPDMHHFH
	{
		get
		{
			return KJJLDKJIFII;
		}
		set
		{
			KJJLDKJIFII = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int PNLGLJCACPE
	{
		get
		{
			return FKAIFHEAPMO;
		}
		set
		{
			FKAIFHEAPMO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int JCCIOMCKNOH
	{
		get
		{
			return DMFNPBAKIGD;
		}
		set
		{
			DMFNPBAKIGD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GPNEDNDNELJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(GPNEDNDNELJ);
		}
		if (GPAOPDMHHFH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(GPAOPDMHHFH);
		}
		if (PNLGLJCACPE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(PNLGLJCACPE);
		}
		if (JCCIOMCKNOH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(JCCIOMCKNOH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ICGAJAGEELD Clone()
	{
		return new ICGAJAGEELD(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ICGAJAGEELD);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICGAJAGEELD()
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
	public void MergeFrom(ICGAJAGEELD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GPNEDNDNELJ != 0L)
			{
				GPNEDNDNELJ = FAGMGGJEEDO.GPNEDNDNELJ;
			}
			if (FAGMGGJEEDO.GPAOPDMHHFH != 0)
			{
				GPAOPDMHHFH = FAGMGGJEEDO.GPAOPDMHHFH;
			}
			if (FAGMGGJEEDO.PNLGLJCACPE != 0)
			{
				PNLGLJCACPE = FAGMGGJEEDO.PNLGLJCACPE;
			}
			if (FAGMGGJEEDO.JCCIOMCKNOH != 0)
			{
				JCCIOMCKNOH = FAGMGGJEEDO.JCCIOMCKNOH;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ICGAJAGEELD(ICGAJAGEELD FAGMGGJEEDO)
		: this()
	{
		OJBCMJOEKIJ = FAGMGGJEEDO.OJBCMJOEKIJ;
		KJJLDKJIFII = FAGMGGJEEDO.KJJLDKJIFII;
		FKAIFHEAPMO = FAGMGGJEEDO.FKAIFHEAPMO;
		DMFNPBAKIGD = FAGMGGJEEDO.DMFNPBAKIGD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(ICGAJAGEELD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GPNEDNDNELJ != FAGMGGJEEDO.GPNEDNDNELJ)
		{
			return false;
		}
		if (GPAOPDMHHFH != FAGMGGJEEDO.GPAOPDMHHFH)
		{
			return false;
		}
		if (PNLGLJCACPE != FAGMGGJEEDO.PNLGLJCACPE)
		{
			return false;
		}
		if (JCCIOMCKNOH != FAGMGGJEEDO.JCCIOMCKNOH)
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
		if (GPNEDNDNELJ != 0L)
		{
			num ^= GPNEDNDNELJ.GetHashCode();
		}
		if (GPAOPDMHHFH != 0)
		{
			num ^= GPAOPDMHHFH.GetHashCode();
		}
		if (PNLGLJCACPE != 0)
		{
			num ^= PNLGLJCACPE.GetHashCode();
		}
		if (JCCIOMCKNOH != 0)
		{
			num ^= JCCIOMCKNOH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GPNEDNDNELJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GPNEDNDNELJ);
		}
		if (GPAOPDMHHFH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GPAOPDMHHFH);
		}
		if (PNLGLJCACPE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PNLGLJCACPE);
		}
		if (JCCIOMCKNOH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JCCIOMCKNOH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				GPNEDNDNELJ = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				GPAOPDMHHFH = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				PNLGLJCACPE = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				JCCIOMCKNOH = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
