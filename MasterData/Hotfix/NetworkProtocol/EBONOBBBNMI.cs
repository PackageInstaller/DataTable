using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EBONOBBBNMI : IMessage<EBONOBBBNMI>, IMessage, IEquatable<EBONOBBBNMI>, IDeepCloneable<EBONOBBBNMI>, IBufferMessage
{
	private static readonly MessageParser<EBONOBBBNMI> MMNJJHHIGGP = new MessageParser<EBONOBBBNMI>(() => new EBONOBBBNMI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHOBDNJJFKP = 1;

	private long OJBCMJOEKIJ;

	public const int GKOHMLLEDEA = 2;

	private long KHPEPBEOOCD;

	public const int BOFADDDCCPO = 3;

	private bool PNFADBCDOGF;

	public const int IBCLPLMOPLC = 4;

	private bool PIMCHMMECEC;

	public const int DOLDDBGHJHN = 5;

	private bool HHHEAEKPFKP;

	public const int OCGHPKAEPFL = 6;

	private int AADOIBGMNHK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EBONOBBBNMI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DPPGABCPGDH.AJBGJDMNCDO.MessageTypes.get_Item(24);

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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool AGCCPAGMEHD
	{
		get
		{
			return PNFADBCDOGF;
		}
		set
		{
			PNFADBCDOGF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool GOIMPGFCHML
	{
		get
		{
			return PIMCHMMECEC;
		}
		set
		{
			PIMCHMMECEC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool MGAFKFLJDMH
	{
		get
		{
			return HHHEAEKPFKP;
		}
		set
		{
			HHHEAEKPFKP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DNKINNAGKKE
	{
		get
		{
			return AADOIBGMNHK;
		}
		set
		{
			AADOIBGMNHK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EBONOBBBNMI Clone()
	{
		return new EBONOBBBNMI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EBONOBBBNMI()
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
	public EBONOBBBNMI(EBONOBBBNMI FAGMGGJEEDO)
		: this()
	{
		OJBCMJOEKIJ = FAGMGGJEEDO.OJBCMJOEKIJ;
		KHPEPBEOOCD = FAGMGGJEEDO.KHPEPBEOOCD;
		PNFADBCDOGF = FAGMGGJEEDO.PNFADBCDOGF;
		PIMCHMMECEC = FAGMGGJEEDO.PIMCHMMECEC;
		HHHEAEKPFKP = FAGMGGJEEDO.HHHEAEKPFKP;
		AADOIBGMNHK = FAGMGGJEEDO.AADOIBGMNHK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EBONOBBBNMI FAGMGGJEEDO)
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
		if (AGCCPAGMEHD != FAGMGGJEEDO.AGCCPAGMEHD)
		{
			return false;
		}
		if (GOIMPGFCHML != FAGMGGJEEDO.GOIMPGFCHML)
		{
			return false;
		}
		if (MGAFKFLJDMH != FAGMGGJEEDO.MGAFKFLJDMH)
		{
			return false;
		}
		if (DNKINNAGKKE != FAGMGGJEEDO.DNKINNAGKKE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (AGCCPAGMEHD)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(AGCCPAGMEHD);
		}
		if (GOIMPGFCHML)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(GOIMPGFCHML);
		}
		if (MGAFKFLJDMH)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(MGAFKFLJDMH);
		}
		if (DNKINNAGKKE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(DNKINNAGKKE);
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
		return Equals(FAGMGGJEEDO as EBONOBBBNMI);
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
		if (AGCCPAGMEHD)
		{
			num += 2;
		}
		if (GOIMPGFCHML)
		{
			num += 2;
		}
		if (MGAFKFLJDMH)
		{
			num += 2;
		}
		if (DNKINNAGKKE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DNKINNAGKKE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EBONOBBBNMI FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.AGCCPAGMEHD)
			{
				AGCCPAGMEHD = FAGMGGJEEDO.AGCCPAGMEHD;
			}
			if (FAGMGGJEEDO.GOIMPGFCHML)
			{
				GOIMPGFCHML = FAGMGGJEEDO.GOIMPGFCHML;
			}
			if (FAGMGGJEEDO.MGAFKFLJDMH)
			{
				MGAFKFLJDMH = FAGMGGJEEDO.MGAFKFLJDMH;
			}
			if (FAGMGGJEEDO.DNKINNAGKKE != 0)
			{
				DNKINNAGKKE = FAGMGGJEEDO.DNKINNAGKKE;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (AGCCPAGMEHD)
		{
			num ^= AGCCPAGMEHD.GetHashCode();
		}
		if (GOIMPGFCHML)
		{
			num ^= GOIMPGFCHML.GetHashCode();
		}
		if (MGAFKFLJDMH)
		{
			num ^= MGAFKFLJDMH.GetHashCode();
		}
		if (DNKINNAGKKE != 0)
		{
			num ^= DNKINNAGKKE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
				GFOOCHEGJGC = NJLELAOLJLP.ReadInt64();
				break;
			case 24u:
				AGCCPAGMEHD = NJLELAOLJLP.ReadBool();
				break;
			case 32u:
				GOIMPGFCHML = NJLELAOLJLP.ReadBool();
				break;
			case 40u:
				MGAFKFLJDMH = NJLELAOLJLP.ReadBool();
				break;
			case 48u:
				DNKINNAGKKE = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}
}
