using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class IFBBGGDGMMG : IMessage<IFBBGGDGMMG>, IMessage, IEquatable<IFBBGGDGMMG>, IDeepCloneable<IFBBGGDGMMG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<IFBBGGDGMMG> MMNJJHHIGGP = new MessageParser<IFBBGGDGMMG>(() => new IFBBGGDGMMG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LAJALFJENKH = 1;

	private uint PIHDDFKBLJN;

	public const int JHNFLJGMLJN = 2;

	private uint OCCELBOOKHD;

	public const int BCBLOBGAODH = 3;

	private uint IMLDNLIBBHC;

	public const int FEMFMMHEPND = 4;

	private static readonly FieldCodec<uint> MLHEIKFAFLH = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> GPALEMEOPNB = new RepeatedField<uint>();

	public const int GDGBHEOFEEC = 5;

	private static readonly FieldCodec<uint> NJDAGMBDGCJ = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> OMDGHFEICFK = new RepeatedField<uint>();

	public const int GHIFMDKICNB = 6;

	private uint NEBEOEIEGAI;

	public const int LKMFBFFEDAK = 7;

	private uint JIBLHLBHOCC;

	public const int GFEMMKGPOIH = 8;

	private uint GJDGJNFBHEB;

	public const int PAPBIICMMKG = 9;

	private uint CADDNOKDLNA;

	public const int DBNCAALCKIH = 10;

	private uint PNKCCNFENPH;

	public const int PEIIKENJKFB = 11;

	private uint DHJHBOOKGGJ;

	public const int LDEOFBOFCAO = 12;

	private uint LJFNKJAHPOI;

	public const int LGJGEALGIBK = 13;

	private uint JCGGNJMJEHE;

	public const int PPKENJNBCBL = 14;

	private uint KICIBOEJBMP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IFBBGGDGMMG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(91);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IILPPJKCLIO
	{
		get
		{
			return PIHDDFKBLJN;
		}
		set
		{
			PIHDDFKBLJN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FHGFCABIMMN
	{
		get
		{
			return OCCELBOOKHD;
		}
		set
		{
			OCCELBOOKHD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CLNNKKGPLNE
	{
		get
		{
			return IMLDNLIBBHC;
		}
		set
		{
			IMLDNLIBBHC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> IGGMDFIFEJF => GPALEMEOPNB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> GFCBODPNPKI => OMDGHFEICFK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FHIJJKLFAHG
	{
		get
		{
			return NEBEOEIEGAI;
		}
		set
		{
			NEBEOEIEGAI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CNFGEOBABIE
	{
		get
		{
			return GJDGJNFBHEB;
		}
		set
		{
			GJDGJNFBHEB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HHFAGJINOGO
	{
		get
		{
			return CADDNOKDLNA;
		}
		set
		{
			CADDNOKDLNA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CNFGGINPKPL
	{
		get
		{
			return PNKCCNFENPH;
		}
		set
		{
			PNKCCNFENPH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MMEEKIOMPOL
	{
		get
		{
			return DHJHBOOKGGJ;
		}
		set
		{
			DHJHBOOKGGJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NKKFEFPDHKM
	{
		get
		{
			return LJFNKJAHPOI;
		}
		set
		{
			LJFNKJAHPOI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OOPCDMFNNIE
	{
		get
		{
			return JCGGNJMJEHE;
		}
		set
		{
			JCGGNJMJEHE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MOFBJHMDLAH
	{
		get
		{
			return KICIBOEJBMP;
		}
		set
		{
			KICIBOEJBMP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
		}
		if (FHGFCABIMMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHGFCABIMMN);
		}
		if (CLNNKKGPLNE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CLNNKKGPLNE);
		}
		num += GPALEMEOPNB.CalculateSize(MLHEIKFAFLH);
		num += OMDGHFEICFK.CalculateSize(NJDAGMBDGCJ);
		if (FHIJJKLFAHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (CNFGEOBABIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CNFGEOBABIE);
		}
		if (HHFAGJINOGO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HHFAGJINOGO);
		}
		if (CNFGGINPKPL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CNFGGINPKPL);
		}
		if (MMEEKIOMPOL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MMEEKIOMPOL);
		}
		if (NKKFEFPDHKM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NKKFEFPDHKM);
		}
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		if (MOFBJHMDLAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MOFBJHMDLAH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IFBBGGDGMMG()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IFBBGGDGMMG Clone()
	{
		return new IFBBGGDGMMG(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
		}
		if (FHGFCABIMMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FHGFCABIMMN);
		}
		if (CLNNKKGPLNE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CLNNKKGPLNE);
		}
		GPALEMEOPNB.WriteTo(ref PIDKCNDGKEF, MLHEIKFAFLH);
		OMDGHFEICFK.WriteTo(ref PIDKCNDGKEF, NJDAGMBDGCJ);
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (CNFGEOBABIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(CNFGEOBABIE);
		}
		if (HHFAGJINOGO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(HHFAGJINOGO);
		}
		if (CNFGGINPKPL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(CNFGGINPKPL);
		}
		if (MMEEKIOMPOL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(MMEEKIOMPOL);
		}
		if (NKKFEFPDHKM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(NKKFEFPDHKM);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
		if (MOFBJHMDLAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(MOFBJHMDLAH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IFBBGGDGMMG);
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
				IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				FHGFCABIMMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CLNNKKGPLNE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				GPALEMEOPNB.AddEntriesFrom(ref NJLELAOLJLP, MLHEIKFAFLH);
				break;
			case 40u:
			case 42u:
				OMDGHFEICFK.AddEntriesFrom(ref NJLELAOLJLP, NJDAGMBDGCJ);
				break;
			case 48u:
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				CNFGEOBABIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				HHFAGJINOGO = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				CNFGGINPKPL = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				MMEEKIOMPOL = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				NKKFEFPDHKM = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				MOFBJHMDLAH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (FHGFCABIMMN != 0)
		{
			num ^= FHGFCABIMMN.GetHashCode();
		}
		if (CLNNKKGPLNE != 0)
		{
			num ^= CLNNKKGPLNE.GetHashCode();
		}
		num ^= GPALEMEOPNB.GetHashCode();
		num ^= OMDGHFEICFK.GetHashCode();
		if (FHIJJKLFAHG != 0)
		{
			num ^= FHIJJKLFAHG.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (CNFGEOBABIE != 0)
		{
			num ^= CNFGEOBABIE.GetHashCode();
		}
		if (HHFAGJINOGO != 0)
		{
			num ^= HHFAGJINOGO.GetHashCode();
		}
		if (CNFGGINPKPL != 0)
		{
			num ^= CNFGGINPKPL.GetHashCode();
		}
		if (MMEEKIOMPOL != 0)
		{
			num ^= MMEEKIOMPOL.GetHashCode();
		}
		if (NKKFEFPDHKM != 0)
		{
			num ^= NKKFEFPDHKM.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		if (MOFBJHMDLAH != 0)
		{
			num ^= MOFBJHMDLAH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IFBBGGDGMMG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IILPPJKCLIO != 0)
			{
				IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
			}
			if (FAGMGGJEEDO.FHGFCABIMMN != 0)
			{
				FHGFCABIMMN = FAGMGGJEEDO.FHGFCABIMMN;
			}
			if (FAGMGGJEEDO.CLNNKKGPLNE != 0)
			{
				CLNNKKGPLNE = FAGMGGJEEDO.CLNNKKGPLNE;
			}
			GPALEMEOPNB.Add(FAGMGGJEEDO.GPALEMEOPNB);
			OMDGHFEICFK.Add(FAGMGGJEEDO.OMDGHFEICFK);
			if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
			{
				FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
			}
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			if (FAGMGGJEEDO.CNFGEOBABIE != 0)
			{
				CNFGEOBABIE = FAGMGGJEEDO.CNFGEOBABIE;
			}
			if (FAGMGGJEEDO.HHFAGJINOGO != 0)
			{
				HHFAGJINOGO = FAGMGGJEEDO.HHFAGJINOGO;
			}
			if (FAGMGGJEEDO.CNFGGINPKPL != 0)
			{
				CNFGGINPKPL = FAGMGGJEEDO.CNFGGINPKPL;
			}
			if (FAGMGGJEEDO.MMEEKIOMPOL != 0)
			{
				MMEEKIOMPOL = FAGMGGJEEDO.MMEEKIOMPOL;
			}
			if (FAGMGGJEEDO.NKKFEFPDHKM != 0)
			{
				NKKFEFPDHKM = FAGMGGJEEDO.NKKFEFPDHKM;
			}
			if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
			{
				OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
			}
			if (FAGMGGJEEDO.MOFBJHMDLAH != 0)
			{
				MOFBJHMDLAH = FAGMGGJEEDO.MOFBJHMDLAH;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(IFBBGGDGMMG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (FHGFCABIMMN != FAGMGGJEEDO.FHGFCABIMMN)
		{
			return false;
		}
		if (CLNNKKGPLNE != FAGMGGJEEDO.CLNNKKGPLNE)
		{
			return false;
		}
		if (!GPALEMEOPNB.Equals(FAGMGGJEEDO.GPALEMEOPNB))
		{
			return false;
		}
		if (!OMDGHFEICFK.Equals(FAGMGGJEEDO.OMDGHFEICFK))
		{
			return false;
		}
		if (FHIJJKLFAHG != FAGMGGJEEDO.FHIJJKLFAHG)
		{
			return false;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (CNFGEOBABIE != FAGMGGJEEDO.CNFGEOBABIE)
		{
			return false;
		}
		if (HHFAGJINOGO != FAGMGGJEEDO.HHFAGJINOGO)
		{
			return false;
		}
		if (CNFGGINPKPL != FAGMGGJEEDO.CNFGGINPKPL)
		{
			return false;
		}
		if (MMEEKIOMPOL != FAGMGGJEEDO.MMEEKIOMPOL)
		{
			return false;
		}
		if (NKKFEFPDHKM != FAGMGGJEEDO.NKKFEFPDHKM)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (MOFBJHMDLAH != FAGMGGJEEDO.MOFBJHMDLAH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 21756u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IFBBGGDGMMG(IFBBGGDGMMG FAGMGGJEEDO)
		: this()
	{
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		OCCELBOOKHD = FAGMGGJEEDO.OCCELBOOKHD;
		IMLDNLIBBHC = FAGMGGJEEDO.IMLDNLIBBHC;
		GPALEMEOPNB = FAGMGGJEEDO.GPALEMEOPNB.Clone();
		OMDGHFEICFK = FAGMGGJEEDO.OMDGHFEICFK.Clone();
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		GJDGJNFBHEB = FAGMGGJEEDO.GJDGJNFBHEB;
		CADDNOKDLNA = FAGMGGJEEDO.CADDNOKDLNA;
		PNKCCNFENPH = FAGMGGJEEDO.PNKCCNFENPH;
		DHJHBOOKGGJ = FAGMGGJEEDO.DHJHBOOKGGJ;
		LJFNKJAHPOI = FAGMGGJEEDO.LJFNKJAHPOI;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		KICIBOEJBMP = FAGMGGJEEDO.KICIBOEJBMP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
