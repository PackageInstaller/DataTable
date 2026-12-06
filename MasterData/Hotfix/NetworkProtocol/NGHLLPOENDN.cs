using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NGHLLPOENDN : IMessage<NGHLLPOENDN>, IMessage, IEquatable<NGHLLPOENDN>, IDeepCloneable<NGHLLPOENDN>, IBufferMessage
{
	private static readonly MessageParser<NGHLLPOENDN> MMNJJHHIGGP = new MessageParser<NGHLLPOENDN>(() => new NGHLLPOENDN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HLNKCENFGOH = 1;

	private uint MAINNAKLCJL;

	public const int ECLKOGFOPII = 2;

	private uint HFKKKJOOMBP;

	public const int FMADJNLALDG = 3;

	private uint IKDHCCDAIAA;

	public const int KMELLEJPGLG = 4;

	private uint PLIJKHLHDKG;

	public const int KNPLGCJIAMO = 5;

	private long FNBDIEJNGMI;

	public const int LGGHMEGCALN = 6;

	private uint MJLALMLBKDN;

	public const int OICMFHGJGLF = 7;

	private uint BFLOKNHHCJD;

	public const int FEOOHKEPAGL = 8;

	private uint GDOOKHFBDMI;

	public const int EGFOEBJAGFB = 9;

	private uint BGFPPBPPDAD;

	public const int JMAFCCAOKEO = 10;

	private uint AKPBLPPJDGJ;

	public const int FFACMKEMIDI = 11;

	private uint POFKLBLOCCO;

	public const int OHBNCEELPFB = 12;

	private uint LNBHCEHIIJC;

	public const int PKHNKMAAHEC = 13;

	private uint IAJOBOLPFGO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NGHLLPOENDN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(99);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GEIPBDIBPPH
	{
		get
		{
			return MAINNAKLCJL;
		}
		set
		{
			MAINNAKLCJL = value;
		}
	}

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
	public uint JIKMOEPKGOO
	{
		get
		{
			return IKDHCCDAIAA;
		}
		set
		{
			IKDHCCDAIAA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HPABJCFLNMA
	{
		get
		{
			return PLIJKHLHDKG;
		}
		set
		{
			PLIJKHLHDKG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long IDCDOBMGOKG
	{
		get
		{
			return FNBDIEJNGMI;
		}
		set
		{
			FNBDIEJNGMI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OBABGIKACIM
	{
		get
		{
			return MJLALMLBKDN;
		}
		set
		{
			MJLALMLBKDN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PFCIFFBDCLD
	{
		get
		{
			return BFLOKNHHCJD;
		}
		set
		{
			BFLOKNHHCJD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HKLPGGLPNJM
	{
		get
		{
			return GDOOKHFBDMI;
		}
		set
		{
			GDOOKHFBDMI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KEFAILJJDMA
	{
		get
		{
			return BGFPPBPPDAD;
		}
		set
		{
			BGFPPBPPDAD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint COMENJFALLB
	{
		get
		{
			return AKPBLPPJDGJ;
		}
		set
		{
			AKPBLPPJDGJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LBELHMBJENJ
	{
		get
		{
			return POFKLBLOCCO;
		}
		set
		{
			POFKLBLOCCO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KJLDKLFJFAP
	{
		get
		{
			return LNBHCEHIIJC;
		}
		set
		{
			LNBHCEHIIJC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NFCPDJDMDMH
	{
		get
		{
			return IAJOBOLPFGO;
		}
		set
		{
			IAJOBOLPFGO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(NGHLLPOENDN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GEIPBDIBPPH != 0)
			{
				GEIPBDIBPPH = FAGMGGJEEDO.GEIPBDIBPPH;
			}
			if (FAGMGGJEEDO.BAOEPAKCDLP != 0)
			{
				BAOEPAKCDLP = FAGMGGJEEDO.BAOEPAKCDLP;
			}
			if (FAGMGGJEEDO.JIKMOEPKGOO != 0)
			{
				JIKMOEPKGOO = FAGMGGJEEDO.JIKMOEPKGOO;
			}
			if (FAGMGGJEEDO.HPABJCFLNMA != 0)
			{
				HPABJCFLNMA = FAGMGGJEEDO.HPABJCFLNMA;
			}
			if (FAGMGGJEEDO.IDCDOBMGOKG != 0L)
			{
				IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
			}
			if (FAGMGGJEEDO.OBABGIKACIM != 0)
			{
				OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
			}
			if (FAGMGGJEEDO.PFCIFFBDCLD != 0)
			{
				PFCIFFBDCLD = FAGMGGJEEDO.PFCIFFBDCLD;
			}
			if (FAGMGGJEEDO.HKLPGGLPNJM != 0)
			{
				HKLPGGLPNJM = FAGMGGJEEDO.HKLPGGLPNJM;
			}
			if (FAGMGGJEEDO.KEFAILJJDMA != 0)
			{
				KEFAILJJDMA = FAGMGGJEEDO.KEFAILJJDMA;
			}
			if (FAGMGGJEEDO.COMENJFALLB != 0)
			{
				COMENJFALLB = FAGMGGJEEDO.COMENJFALLB;
			}
			if (FAGMGGJEEDO.LBELHMBJENJ != 0)
			{
				LBELHMBJENJ = FAGMGGJEEDO.LBELHMBJENJ;
			}
			if (FAGMGGJEEDO.KJLDKLFJFAP != 0)
			{
				KJLDKLFJFAP = FAGMGGJEEDO.KJLDKLFJFAP;
			}
			if (FAGMGGJEEDO.NFCPDJDMDMH != 0)
			{
				NFCPDJDMDMH = FAGMGGJEEDO.NFCPDJDMDMH;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NGHLLPOENDN);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GEIPBDIBPPH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GEIPBDIBPPH);
		}
		if (BAOEPAKCDLP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BAOEPAKCDLP);
		}
		if (JIKMOEPKGOO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JIKMOEPKGOO);
		}
		if (HPABJCFLNMA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HPABJCFLNMA);
		}
		if (IDCDOBMGOKG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt64(IDCDOBMGOKG);
		}
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		if (PFCIFFBDCLD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(PFCIFFBDCLD);
		}
		if (HKLPGGLPNJM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(HKLPGGLPNJM);
		}
		if (KEFAILJJDMA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(KEFAILJJDMA);
		}
		if (COMENJFALLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(COMENJFALLB);
		}
		if (LBELHMBJENJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(LBELHMBJENJ);
		}
		if (KJLDKLFJFAP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(KJLDKLFJFAP);
		}
		if (NFCPDJDMDMH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(NFCPDJDMDMH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GEIPBDIBPPH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GEIPBDIBPPH);
		}
		if (BAOEPAKCDLP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BAOEPAKCDLP);
		}
		if (JIKMOEPKGOO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JIKMOEPKGOO);
		}
		if (HPABJCFLNMA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HPABJCFLNMA);
		}
		if (IDCDOBMGOKG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(IDCDOBMGOKG);
		}
		if (OBABGIKACIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
		}
		if (PFCIFFBDCLD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFCIFFBDCLD);
		}
		if (HKLPGGLPNJM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HKLPGGLPNJM);
		}
		if (KEFAILJJDMA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KEFAILJJDMA);
		}
		if (COMENJFALLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(COMENJFALLB);
		}
		if (LBELHMBJENJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LBELHMBJENJ);
		}
		if (KJLDKLFJFAP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJLDKLFJFAP);
		}
		if (NFCPDJDMDMH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NFCPDJDMDMH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NGHLLPOENDN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GEIPBDIBPPH != FAGMGGJEEDO.GEIPBDIBPPH)
		{
			return false;
		}
		if (BAOEPAKCDLP != FAGMGGJEEDO.BAOEPAKCDLP)
		{
			return false;
		}
		if (JIKMOEPKGOO != FAGMGGJEEDO.JIKMOEPKGOO)
		{
			return false;
		}
		if (HPABJCFLNMA != FAGMGGJEEDO.HPABJCFLNMA)
		{
			return false;
		}
		if (IDCDOBMGOKG != FAGMGGJEEDO.IDCDOBMGOKG)
		{
			return false;
		}
		if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
		{
			return false;
		}
		if (PFCIFFBDCLD != FAGMGGJEEDO.PFCIFFBDCLD)
		{
			return false;
		}
		if (HKLPGGLPNJM != FAGMGGJEEDO.HKLPGGLPNJM)
		{
			return false;
		}
		if (KEFAILJJDMA != FAGMGGJEEDO.KEFAILJJDMA)
		{
			return false;
		}
		if (COMENJFALLB != FAGMGGJEEDO.COMENJFALLB)
		{
			return false;
		}
		if (LBELHMBJENJ != FAGMGGJEEDO.LBELHMBJENJ)
		{
			return false;
		}
		if (KJLDKLFJFAP != FAGMGGJEEDO.KJLDKLFJFAP)
		{
			return false;
		}
		if (NFCPDJDMDMH != FAGMGGJEEDO.NFCPDJDMDMH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NGHLLPOENDN Clone()
	{
		return new NGHLLPOENDN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NGHLLPOENDN()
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GEIPBDIBPPH != 0)
		{
			num ^= GEIPBDIBPPH.GetHashCode();
		}
		if (BAOEPAKCDLP != 0)
		{
			num ^= BAOEPAKCDLP.GetHashCode();
		}
		if (JIKMOEPKGOO != 0)
		{
			num ^= JIKMOEPKGOO.GetHashCode();
		}
		if (HPABJCFLNMA != 0)
		{
			num ^= HPABJCFLNMA.GetHashCode();
		}
		if (IDCDOBMGOKG != 0L)
		{
			num ^= IDCDOBMGOKG.GetHashCode();
		}
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		if (PFCIFFBDCLD != 0)
		{
			num ^= PFCIFFBDCLD.GetHashCode();
		}
		if (HKLPGGLPNJM != 0)
		{
			num ^= HKLPGGLPNJM.GetHashCode();
		}
		if (KEFAILJJDMA != 0)
		{
			num ^= KEFAILJJDMA.GetHashCode();
		}
		if (COMENJFALLB != 0)
		{
			num ^= COMENJFALLB.GetHashCode();
		}
		if (LBELHMBJENJ != 0)
		{
			num ^= LBELHMBJENJ.GetHashCode();
		}
		if (KJLDKLFJFAP != 0)
		{
			num ^= KJLDKLFJFAP.GetHashCode();
		}
		if (NFCPDJDMDMH != 0)
		{
			num ^= NFCPDJDMDMH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NGHLLPOENDN(NGHLLPOENDN FAGMGGJEEDO)
		: this()
	{
		MAINNAKLCJL = FAGMGGJEEDO.MAINNAKLCJL;
		HFKKKJOOMBP = FAGMGGJEEDO.HFKKKJOOMBP;
		IKDHCCDAIAA = FAGMGGJEEDO.IKDHCCDAIAA;
		PLIJKHLHDKG = FAGMGGJEEDO.PLIJKHLHDKG;
		FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		BFLOKNHHCJD = FAGMGGJEEDO.BFLOKNHHCJD;
		GDOOKHFBDMI = FAGMGGJEEDO.GDOOKHFBDMI;
		BGFPPBPPDAD = FAGMGGJEEDO.BGFPPBPPDAD;
		AKPBLPPJDGJ = FAGMGGJEEDO.AKPBLPPJDGJ;
		POFKLBLOCCO = FAGMGGJEEDO.POFKLBLOCCO;
		LNBHCEHIIJC = FAGMGGJEEDO.LNBHCEHIIJC;
		IAJOBOLPFGO = FAGMGGJEEDO.IAJOBOLPFGO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				GEIPBDIBPPH = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BAOEPAKCDLP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				JIKMOEPKGOO = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				HPABJCFLNMA = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				IDCDOBMGOKG = NJLELAOLJLP.ReadInt64();
				break;
			case 48u:
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				PFCIFFBDCLD = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				HKLPGGLPNJM = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				KEFAILJJDMA = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				COMENJFALLB = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				LBELHMBJENJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				KJLDKLFJFAP = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				NFCPDJDMDMH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
