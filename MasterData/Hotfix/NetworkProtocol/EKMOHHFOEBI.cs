using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EKMOHHFOEBI : IMessage<EKMOHHFOEBI>, IMessage, IEquatable<EKMOHHFOEBI>, IDeepCloneable<EKMOHHFOEBI>, IBufferMessage
{
	private static readonly MessageParser<EKMOHHFOEBI> MMNJJHHIGGP = new MessageParser<EKMOHHFOEBI>(() => new EKMOHHFOEBI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CBAJKBNLJGH = 1;

	private long GOAJGHEMLFI;

	public const int FIDMBNOIMHC = 2;

	private long IINDFOOCILK;

	public const int KCPBMEEABKK = 3;

	private long MKDNJLIOHPJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<EKMOHHFOEBI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => HKFLIBNNIOL.AJBGJDMNCDO.MessageTypes.get_Item(43);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long GGCNAAFDMME
	{
		get
		{
			return GOAJGHEMLFI;
		}
		set
		{
			GOAJGHEMLFI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LMFLKLGDPKG
	{
		get
		{
			return IINDFOOCILK;
		}
		set
		{
			IINDFOOCILK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long CHCNAPDIEDE
	{
		get
		{
			return MKDNJLIOHPJ;
		}
		set
		{
			MKDNJLIOHPJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EKMOHHFOEBI(EKMOHHFOEBI FAGMGGJEEDO)
		: this()
	{
		GOAJGHEMLFI = FAGMGGJEEDO.GOAJGHEMLFI;
		IINDFOOCILK = FAGMGGJEEDO.IINDFOOCILK;
		MKDNJLIOHPJ = FAGMGGJEEDO.MKDNJLIOHPJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EKMOHHFOEBI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GGCNAAFDMME != 0L)
		{
			num ^= GGCNAAFDMME.GetHashCode();
		}
		if (LMFLKLGDPKG != 0L)
		{
			num ^= LMFLKLGDPKG.GetHashCode();
		}
		if (CHCNAPDIEDE != 0L)
		{
			num ^= CHCNAPDIEDE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EKMOHHFOEBI Clone()
	{
		return new EKMOHHFOEBI(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(EKMOHHFOEBI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GGCNAAFDMME != 0L)
			{
				GGCNAAFDMME = FAGMGGJEEDO.GGCNAAFDMME;
			}
			if (FAGMGGJEEDO.LMFLKLGDPKG != 0L)
			{
				LMFLKLGDPKG = FAGMGGJEEDO.LMFLKLGDPKG;
			}
			if (FAGMGGJEEDO.CHCNAPDIEDE != 0L)
			{
				CHCNAPDIEDE = FAGMGGJEEDO.CHCNAPDIEDE;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GGCNAAFDMME != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GGCNAAFDMME);
		}
		if (LMFLKLGDPKG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LMFLKLGDPKG);
		}
		if (CHCNAPDIEDE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CHCNAPDIEDE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EKMOHHFOEBI()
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GGCNAAFDMME != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(GGCNAAFDMME);
		}
		if (LMFLKLGDPKG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(LMFLKLGDPKG);
		}
		if (CHCNAPDIEDE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(CHCNAPDIEDE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
				GGCNAAFDMME = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				LMFLKLGDPKG = NJLELAOLJLP.ReadInt64();
				break;
			case 24u:
				CHCNAPDIEDE = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EKMOHHFOEBI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GGCNAAFDMME != FAGMGGJEEDO.GGCNAAFDMME)
		{
			return false;
		}
		if (LMFLKLGDPKG != FAGMGGJEEDO.LMFLKLGDPKG)
		{
			return false;
		}
		if (CHCNAPDIEDE != FAGMGGJEEDO.CHCNAPDIEDE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
