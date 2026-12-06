using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KGKFLFNOEFB : IMessage<KGKFLFNOEFB>, IMessage, IEquatable<KGKFLFNOEFB>, IDeepCloneable<KGKFLFNOEFB>, IBufferMessage
{
	private static readonly MessageParser<KGKFLFNOEFB> MMNJJHHIGGP = new MessageParser<KGKFLFNOEFB>(() => new KGKFLFNOEFB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHOBDNJJFKP = 1;

	private long OJBCMJOEKIJ;

	public const int GKOHMLLEDEA = 2;

	private long KHPEPBEOOCD;

	public const int BHHEJJCBHFG = 3;

	private int MKKPFMCMNEA;

	public const int KBMNAMCKKCJ = 4;

	private bool CINNHBBCOAI;

	public const int EIJCHKPGCIA = 5;

	private int KOOJODLLFHJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KGKFLFNOEFB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DPPGABCPGDH.AJBGJDMNCDO.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public long GFOOCHEGJGC
	{
		get
		{
			return KHPEPBEOOCD;
		}
		set
		{
			KHPEPBEOOCD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NMPDLPHEMLK
	{
		get
		{
			return MKKPFMCMNEA;
		}
		set
		{
			MKKPFMCMNEA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool AMAKEHPFPBB
	{
		get
		{
			return CINNHBBCOAI;
		}
		set
		{
			CINNHBBCOAI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int OHKADHDDPKK
	{
		get
		{
			return KOOJODLLFHJ;
		}
		set
		{
			KOOJODLLFHJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KGKFLFNOEFB()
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
				GPNEDNDNELJ = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				GFOOCHEGJGC = NJLELAOLJLP.ReadInt64();
				break;
			case 24u:
				NMPDLPHEMLK = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				AMAKEHPFPBB = NJLELAOLJLP.ReadBool();
				break;
			case 40u:
				OHKADHDDPKK = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KGKFLFNOEFB Clone()
	{
		return new KGKFLFNOEFB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KGKFLFNOEFB FAGMGGJEEDO)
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
		if (GFOOCHEGJGC != FAGMGGJEEDO.GFOOCHEGJGC)
		{
			return false;
		}
		if (NMPDLPHEMLK != FAGMGGJEEDO.NMPDLPHEMLK)
		{
			return false;
		}
		if (AMAKEHPFPBB != FAGMGGJEEDO.AMAKEHPFPBB)
		{
			return false;
		}
		if (OHKADHDDPKK != FAGMGGJEEDO.OHKADHDDPKK)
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
		if (GFOOCHEGJGC != 0L)
		{
			num ^= GFOOCHEGJGC.GetHashCode();
		}
		if (NMPDLPHEMLK != 0)
		{
			num ^= NMPDLPHEMLK.GetHashCode();
		}
		if (AMAKEHPFPBB)
		{
			num ^= AMAKEHPFPBB.GetHashCode();
		}
		if (OHKADHDDPKK != 0)
		{
			num ^= OHKADHDDPKK.GetHashCode();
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GPNEDNDNELJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(GPNEDNDNELJ);
		}
		if (GFOOCHEGJGC != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(GFOOCHEGJGC);
		}
		if (NMPDLPHEMLK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(NMPDLPHEMLK);
		}
		if (AMAKEHPFPBB)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(AMAKEHPFPBB);
		}
		if (OHKADHDDPKK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(OHKADHDDPKK);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KGKFLFNOEFB);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(KGKFLFNOEFB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GPNEDNDNELJ != 0L)
			{
				GPNEDNDNELJ = FAGMGGJEEDO.GPNEDNDNELJ;
			}
			if (FAGMGGJEEDO.GFOOCHEGJGC != 0L)
			{
				GFOOCHEGJGC = FAGMGGJEEDO.GFOOCHEGJGC;
			}
			if (FAGMGGJEEDO.NMPDLPHEMLK != 0)
			{
				NMPDLPHEMLK = FAGMGGJEEDO.NMPDLPHEMLK;
			}
			if (FAGMGGJEEDO.AMAKEHPFPBB)
			{
				AMAKEHPFPBB = FAGMGGJEEDO.AMAKEHPFPBB;
			}
			if (FAGMGGJEEDO.OHKADHDDPKK != 0)
			{
				OHKADHDDPKK = FAGMGGJEEDO.OHKADHDDPKK;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public KGKFLFNOEFB(KGKFLFNOEFB FAGMGGJEEDO)
		: this()
	{
		OJBCMJOEKIJ = FAGMGGJEEDO.OJBCMJOEKIJ;
		KHPEPBEOOCD = FAGMGGJEEDO.KHPEPBEOOCD;
		MKKPFMCMNEA = FAGMGGJEEDO.MKKPFMCMNEA;
		CINNHBBCOAI = FAGMGGJEEDO.CINNHBBCOAI;
		KOOJODLLFHJ = FAGMGGJEEDO.KOOJODLLFHJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (GFOOCHEGJGC != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GFOOCHEGJGC);
		}
		if (NMPDLPHEMLK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NMPDLPHEMLK);
		}
		if (AMAKEHPFPBB)
		{
			num += 2;
		}
		if (OHKADHDDPKK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OHKADHDDPKK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
