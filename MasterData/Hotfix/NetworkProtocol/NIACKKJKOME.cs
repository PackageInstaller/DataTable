using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NIACKKJKOME : IMessage<NIACKKJKOME>, IMessage, IEquatable<NIACKKJKOME>, IDeepCloneable<NIACKKJKOME>, IBufferMessage
{
	private static readonly MessageParser<NIACKKJKOME> MMNJJHHIGGP = new MessageParser<NIACKKJKOME>(() => new NIACKKJKOME());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ECLKOGFOPII = 1;

	private uint HFKKKJOOMBP;

	public const int EDMOKIKPGGK = 2;

	private uint KPJGKHJOJKB;

	public const int OJKJICMFCAN = 3;

	private uint KAPGPGMAAPL;

	public const int CFIKHIBCKCI = 4;

	private uint LOJNGGLGEEC;

	public const int JEKHOIJPCPI = 5;

	private uint PJHMMDAFNKL;

	public const int KEPCCHMKGBI = 6;

	private uint DENKCINPCBE;

	public const int PDCMFOGFFMG = 7;

	private long FCJGJEGHJEF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NIACKKJKOME> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(173);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BAOEPAKCDLP
	{
		get
		{
			return HFKKKJOOMBP;
		}
		set
		{
			HFKKKJOOMBP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JCGILBILHAN
	{
		get
		{
			return KPJGKHJOJKB;
		}
		set
		{
			KPJGKHJOJKB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MIABIJBFLBE
	{
		get
		{
			return KAPGPGMAAPL;
		}
		set
		{
			KAPGPGMAAPL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NAEJIDJEDKH
	{
		get
		{
			return LOJNGGLGEEC;
		}
		set
		{
			LOJNGGLGEEC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GEMNABNBKMI
	{
		get
		{
			return PJHMMDAFNKL;
		}
		set
		{
			PJHMMDAFNKL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BDCJPCCFAEL
	{
		get
		{
			return DENKCINPCBE;
		}
		set
		{
			DENKCINPCBE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long KBHCBAHHAOO
	{
		get
		{
			return FCJGJEGHJEF;
		}
		set
		{
			FCJGJEGHJEF = value;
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
				BAOEPAKCDLP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				JCGILBILHAN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MIABIJBFLBE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				NAEJIDJEDKH = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				GEMNABNBKMI = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				BDCJPCCFAEL = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				KBHCBAHHAOO = NJLELAOLJLP.ReadInt64();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NIACKKJKOME Clone()
	{
		return new NIACKKJKOME(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BAOEPAKCDLP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BAOEPAKCDLP);
		}
		if (JCGILBILHAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JCGILBILHAN);
		}
		if (MIABIJBFLBE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MIABIJBFLBE);
		}
		if (NAEJIDJEDKH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NAEJIDJEDKH);
		}
		if (GEMNABNBKMI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GEMNABNBKMI);
		}
		if (BDCJPCCFAEL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BDCJPCCFAEL);
		}
		if (KBHCBAHHAOO != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(KBHCBAHHAOO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BAOEPAKCDLP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BAOEPAKCDLP);
		}
		if (JCGILBILHAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JCGILBILHAN);
		}
		if (MIABIJBFLBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MIABIJBFLBE);
		}
		if (NAEJIDJEDKH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NAEJIDJEDKH);
		}
		if (GEMNABNBKMI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(GEMNABNBKMI);
		}
		if (BDCJPCCFAEL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(BDCJPCCFAEL);
		}
		if (KBHCBAHHAOO != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt64(KBHCBAHHAOO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NIACKKJKOME FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BAOEPAKCDLP != 0)
			{
				BAOEPAKCDLP = FAGMGGJEEDO.BAOEPAKCDLP;
			}
			if (FAGMGGJEEDO.JCGILBILHAN != 0)
			{
				JCGILBILHAN = FAGMGGJEEDO.JCGILBILHAN;
			}
			if (FAGMGGJEEDO.MIABIJBFLBE != 0)
			{
				MIABIJBFLBE = FAGMGGJEEDO.MIABIJBFLBE;
			}
			if (FAGMGGJEEDO.NAEJIDJEDKH != 0)
			{
				NAEJIDJEDKH = FAGMGGJEEDO.NAEJIDJEDKH;
			}
			if (FAGMGGJEEDO.GEMNABNBKMI != 0)
			{
				GEMNABNBKMI = FAGMGGJEEDO.GEMNABNBKMI;
			}
			if (FAGMGGJEEDO.BDCJPCCFAEL != 0)
			{
				BDCJPCCFAEL = FAGMGGJEEDO.BDCJPCCFAEL;
			}
			if (FAGMGGJEEDO.KBHCBAHHAOO != 0L)
			{
				KBHCBAHHAOO = FAGMGGJEEDO.KBHCBAHHAOO;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NIACKKJKOME FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BAOEPAKCDLP != FAGMGGJEEDO.BAOEPAKCDLP)
		{
			return false;
		}
		if (JCGILBILHAN != FAGMGGJEEDO.JCGILBILHAN)
		{
			return false;
		}
		if (MIABIJBFLBE != FAGMGGJEEDO.MIABIJBFLBE)
		{
			return false;
		}
		if (NAEJIDJEDKH != FAGMGGJEEDO.NAEJIDJEDKH)
		{
			return false;
		}
		if (GEMNABNBKMI != FAGMGGJEEDO.GEMNABNBKMI)
		{
			return false;
		}
		if (BDCJPCCFAEL != FAGMGGJEEDO.BDCJPCCFAEL)
		{
			return false;
		}
		if (KBHCBAHHAOO != FAGMGGJEEDO.KBHCBAHHAOO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NIACKKJKOME);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NIACKKJKOME(NIACKKJKOME FAGMGGJEEDO)
		: this()
	{
		HFKKKJOOMBP = FAGMGGJEEDO.HFKKKJOOMBP;
		KPJGKHJOJKB = FAGMGGJEEDO.KPJGKHJOJKB;
		KAPGPGMAAPL = FAGMGGJEEDO.KAPGPGMAAPL;
		LOJNGGLGEEC = FAGMGGJEEDO.LOJNGGLGEEC;
		PJHMMDAFNKL = FAGMGGJEEDO.PJHMMDAFNKL;
		DENKCINPCBE = FAGMGGJEEDO.DENKCINPCBE;
		FCJGJEGHJEF = FAGMGGJEEDO.FCJGJEGHJEF;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BAOEPAKCDLP != 0)
		{
			num ^= BAOEPAKCDLP.GetHashCode();
		}
		if (JCGILBILHAN != 0)
		{
			num ^= JCGILBILHAN.GetHashCode();
		}
		if (MIABIJBFLBE != 0)
		{
			num ^= MIABIJBFLBE.GetHashCode();
		}
		if (NAEJIDJEDKH != 0)
		{
			num ^= NAEJIDJEDKH.GetHashCode();
		}
		if (GEMNABNBKMI != 0)
		{
			num ^= GEMNABNBKMI.GetHashCode();
		}
		if (BDCJPCCFAEL != 0)
		{
			num ^= BDCJPCCFAEL.GetHashCode();
		}
		if (KBHCBAHHAOO != 0L)
		{
			num ^= KBHCBAHHAOO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NIACKKJKOME()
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
}
