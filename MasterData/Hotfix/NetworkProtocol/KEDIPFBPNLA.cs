using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KEDIPFBPNLA : IMessage<KEDIPFBPNLA>, IMessage, IEquatable<KEDIPFBPNLA>, IDeepCloneable<KEDIPFBPNLA>, IBufferMessage
{
	private static readonly MessageParser<KEDIPFBPNLA> MMNJJHHIGGP = new MessageParser<KEDIPFBPNLA>(() => new KEDIPFBPNLA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KFFMBDJNKKP = 1;

	private uint EACCAJKCJAG;

	public const int BFMIPOMKCLA = 2;

	private uint IHFMBNPIHDE;

	public const int ECLKOGFOPII = 3;

	private uint HFKKKJOOMBP;

	public const int NPLDAGIPMHO = 4;

	private ulong LOGJHFKHMBL;

	public const int AENAOEKANON = 5;

	private uint DJKLPLJCNAN;

	public const int KNPLGCJIAMO = 6;

	private long FNBDIEJNGMI;

	public const int KDFOIHFAAOO = 7;

	private uint NPLLNEFOLKK;

	public const int OHDLDDKACKN = 8;

	private uint OHEKKFEFIIN;

	public const int JHNFLJGMLJN = 9;

	private long OCCELBOOKHD;

	public const int JCPFIHABGJF = 10;

	private uint EBCFFIJJPBG;

	public const int FPINHKJLMHD = 11;

	private uint NOAIIDKMIJC;

	public const int FJDIPCHJAOM = 12;

	private uint EHIDBCKGFON;

	public const int MAPJNNNPAFF = 13;

	private uint BMFBCHLJCDF;

	public const int MMEBNBOCGGJ = 14;

	private uint KFELJAJCGCA;

	public const int CDEHDEOMHNM = 15;

	private static readonly MapField<uint, uint>.Codec NHGGFEEMKDP = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 122u);

	private readonly MapField<uint, uint> CDLKLCJEHHH = new MapField<uint, uint>();

	public const int LJEDLFIKAMD = 16;

	private uint AENMHOBNEFN;

	public const int AJFCOLKFFPF = 17;

	private uint PMOBKBMCIPL;

	public const int FDLKPIHDHKJ = 18;

	private uint MPPCAOEKOAA;

	public const int IGCEBPOMIAO = 19;

	private uint NOGDACHMKGE;

	public const int EBLMBHEPKHH = 20;

	private uint OCGMNMPONOL;

	public const int JHDGKFEMHEJ = 21;

	private bool IPNPMIGFKFD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KEDIPFBPNLA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(167);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NEHAAJCANMG
	{
		get
		{
			return EACCAJKCJAG;
		}
		set
		{
			EACCAJKCJAG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint AICJDAFFBNB
	{
		get
		{
			return IHFMBNPIHDE;
		}
		set
		{
			IHFMBNPIHDE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public ulong JKGLMHDDPKA
	{
		get
		{
			return LOGJHFKHMBL;
		}
		set
		{
			LOGJHFKHMBL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DHBPGBGMBFN
	{
		get
		{
			return DJKLPLJCNAN;
		}
		set
		{
			DJKLPLJCNAN = value;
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
	public uint IFAGJBMDIEC
	{
		get
		{
			return NPLLNEFOLKK;
		}
		set
		{
			NPLLNEFOLKK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KMJFHKHIHJC
	{
		get
		{
			return OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long FHGFCABIMMN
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FMGBEOFMIDM
	{
		get
		{
			return EBCFFIJJPBG;
		}
		set
		{
			EBCFFIJJPBG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IANIGFDHFAL
	{
		get
		{
			return NOAIIDKMIJC;
		}
		set
		{
			NOAIIDKMIJC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JDPKADLEFKK
	{
		get
		{
			return EHIDBCKGFON;
		}
		set
		{
			EHIDBCKGFON = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IFCAPNHIFEA
	{
		get
		{
			return BMFBCHLJCDF;
		}
		set
		{
			BMFBCHLJCDF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LBLIMKMLODM
	{
		get
		{
			return KFELJAJCGCA;
		}
		set
		{
			KFELJAJCGCA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> MNOHFKKNAJA => CDLKLCJEHHH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KAIODCAECCC
	{
		get
		{
			return AENMHOBNEFN;
		}
		set
		{
			AENMHOBNEFN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MFHFHBNLEBE
	{
		get
		{
			return PMOBKBMCIPL;
		}
		set
		{
			PMOBKBMCIPL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HOAIKIIOPPJ
	{
		get
		{
			return MPPCAOEKOAA;
		}
		set
		{
			MPPCAOEKOAA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GHHEFBBIOJK
	{
		get
		{
			return NOGDACHMKGE;
		}
		set
		{
			NOGDACHMKGE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PBJEEHCPPDJ
	{
		get
		{
			return OCGMNMPONOL;
		}
		set
		{
			OCGMNMPONOL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool BBCJBCFDLPG
	{
		get
		{
			return IPNPMIGFKFD;
		}
		set
		{
			IPNPMIGFKFD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KEDIPFBPNLA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NEHAAJCANMG != 0)
			{
				NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
			}
			if (FAGMGGJEEDO.AICJDAFFBNB != 0)
			{
				AICJDAFFBNB = FAGMGGJEEDO.AICJDAFFBNB;
			}
			if (FAGMGGJEEDO.BAOEPAKCDLP != 0)
			{
				BAOEPAKCDLP = FAGMGGJEEDO.BAOEPAKCDLP;
			}
			if (FAGMGGJEEDO.JKGLMHDDPKA != 0L)
			{
				JKGLMHDDPKA = FAGMGGJEEDO.JKGLMHDDPKA;
			}
			if (FAGMGGJEEDO.DHBPGBGMBFN != 0)
			{
				DHBPGBGMBFN = FAGMGGJEEDO.DHBPGBGMBFN;
			}
			if (FAGMGGJEEDO.IDCDOBMGOKG != 0L)
			{
				IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
			}
			if (FAGMGGJEEDO.IFAGJBMDIEC != 0)
			{
				IFAGJBMDIEC = FAGMGGJEEDO.IFAGJBMDIEC;
			}
			if (FAGMGGJEEDO.KMJFHKHIHJC != 0)
			{
				KMJFHKHIHJC = FAGMGGJEEDO.KMJFHKHIHJC;
			}
			if (FAGMGGJEEDO.FHGFCABIMMN != 0L)
			{
				FHGFCABIMMN = FAGMGGJEEDO.FHGFCABIMMN;
			}
			if (FAGMGGJEEDO.FMGBEOFMIDM != 0)
			{
				FMGBEOFMIDM = FAGMGGJEEDO.FMGBEOFMIDM;
			}
			if (FAGMGGJEEDO.IANIGFDHFAL != 0)
			{
				IANIGFDHFAL = FAGMGGJEEDO.IANIGFDHFAL;
			}
			if (FAGMGGJEEDO.JDPKADLEFKK != 0)
			{
				JDPKADLEFKK = FAGMGGJEEDO.JDPKADLEFKK;
			}
			if (FAGMGGJEEDO.IFCAPNHIFEA != 0)
			{
				IFCAPNHIFEA = FAGMGGJEEDO.IFCAPNHIFEA;
			}
			if (FAGMGGJEEDO.LBLIMKMLODM != 0)
			{
				LBLIMKMLODM = FAGMGGJEEDO.LBLIMKMLODM;
			}
			CDLKLCJEHHH.Add(FAGMGGJEEDO.CDLKLCJEHHH);
			if (FAGMGGJEEDO.KAIODCAECCC != 0)
			{
				KAIODCAECCC = FAGMGGJEEDO.KAIODCAECCC;
			}
			if (FAGMGGJEEDO.MFHFHBNLEBE != 0)
			{
				MFHFHBNLEBE = FAGMGGJEEDO.MFHFHBNLEBE;
			}
			if (FAGMGGJEEDO.HOAIKIIOPPJ != 0)
			{
				HOAIKIIOPPJ = FAGMGGJEEDO.HOAIKIIOPPJ;
			}
			if (FAGMGGJEEDO.GHHEFBBIOJK != 0)
			{
				GHHEFBBIOJK = FAGMGGJEEDO.GHHEFBBIOJK;
			}
			if (FAGMGGJEEDO.PBJEEHCPPDJ != 0)
			{
				PBJEEHCPPDJ = FAGMGGJEEDO.PBJEEHCPPDJ;
			}
			if (FAGMGGJEEDO.BBCJBCFDLPG)
			{
				BBCJBCFDLPG = FAGMGGJEEDO.BBCJBCFDLPG;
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
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				AICJDAFFBNB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BAOEPAKCDLP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JKGLMHDDPKA = NJLELAOLJLP.ReadUInt64();
				break;
			case 40u:
				DHBPGBGMBFN = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				IDCDOBMGOKG = NJLELAOLJLP.ReadInt64();
				break;
			case 56u:
				IFAGJBMDIEC = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				KMJFHKHIHJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				FHGFCABIMMN = NJLELAOLJLP.ReadInt64();
				break;
			case 80u:
				FMGBEOFMIDM = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				IANIGFDHFAL = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				JDPKADLEFKK = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				IFCAPNHIFEA = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				LBLIMKMLODM = NJLELAOLJLP.ReadUInt32();
				break;
			case 122u:
				CDLKLCJEHHH.AddEntriesFrom(ref NJLELAOLJLP, NHGGFEEMKDP);
				break;
			case 128u:
				KAIODCAECCC = NJLELAOLJLP.ReadUInt32();
				break;
			case 136u:
				MFHFHBNLEBE = NJLELAOLJLP.ReadUInt32();
				break;
			case 144u:
				HOAIKIIOPPJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 152u:
				GHHEFBBIOJK = NJLELAOLJLP.ReadUInt32();
				break;
			case 160u:
				PBJEEHCPPDJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 168u:
				BBCJBCFDLPG = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KEDIPFBPNLA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KEDIPFBPNLA Clone()
	{
		return new KEDIPFBPNLA(this);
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
		if (NEHAAJCANMG != 0)
		{
			num ^= NEHAAJCANMG.GetHashCode();
		}
		if (AICJDAFFBNB != 0)
		{
			num ^= AICJDAFFBNB.GetHashCode();
		}
		if (BAOEPAKCDLP != 0)
		{
			num ^= BAOEPAKCDLP.GetHashCode();
		}
		if (JKGLMHDDPKA != 0L)
		{
			num ^= JKGLMHDDPKA.GetHashCode();
		}
		if (DHBPGBGMBFN != 0)
		{
			num ^= DHBPGBGMBFN.GetHashCode();
		}
		if (IDCDOBMGOKG != 0L)
		{
			num ^= IDCDOBMGOKG.GetHashCode();
		}
		if (IFAGJBMDIEC != 0)
		{
			num ^= IFAGJBMDIEC.GetHashCode();
		}
		if (KMJFHKHIHJC != 0)
		{
			num ^= KMJFHKHIHJC.GetHashCode();
		}
		if (FHGFCABIMMN != 0L)
		{
			num ^= FHGFCABIMMN.GetHashCode();
		}
		if (FMGBEOFMIDM != 0)
		{
			num ^= FMGBEOFMIDM.GetHashCode();
		}
		if (IANIGFDHFAL != 0)
		{
			num ^= IANIGFDHFAL.GetHashCode();
		}
		if (JDPKADLEFKK != 0)
		{
			num ^= JDPKADLEFKK.GetHashCode();
		}
		if (IFCAPNHIFEA != 0)
		{
			num ^= IFCAPNHIFEA.GetHashCode();
		}
		if (LBLIMKMLODM != 0)
		{
			num ^= LBLIMKMLODM.GetHashCode();
		}
		num ^= MNOHFKKNAJA.GetHashCode();
		if (KAIODCAECCC != 0)
		{
			num ^= KAIODCAECCC.GetHashCode();
		}
		if (MFHFHBNLEBE != 0)
		{
			num ^= MFHFHBNLEBE.GetHashCode();
		}
		if (HOAIKIIOPPJ != 0)
		{
			num ^= HOAIKIIOPPJ.GetHashCode();
		}
		if (GHHEFBBIOJK != 0)
		{
			num ^= GHHEFBBIOJK.GetHashCode();
		}
		if (PBJEEHCPPDJ != 0)
		{
			num ^= PBJEEHCPPDJ.GetHashCode();
		}
		if (BBCJBCFDLPG)
		{
			num ^= BBCJBCFDLPG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KEDIPFBPNLA()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(KEDIPFBPNLA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NEHAAJCANMG != FAGMGGJEEDO.NEHAAJCANMG)
		{
			return false;
		}
		if (AICJDAFFBNB != FAGMGGJEEDO.AICJDAFFBNB)
		{
			return false;
		}
		if (BAOEPAKCDLP != FAGMGGJEEDO.BAOEPAKCDLP)
		{
			return false;
		}
		if (JKGLMHDDPKA != FAGMGGJEEDO.JKGLMHDDPKA)
		{
			return false;
		}
		if (DHBPGBGMBFN != FAGMGGJEEDO.DHBPGBGMBFN)
		{
			return false;
		}
		if (IDCDOBMGOKG != FAGMGGJEEDO.IDCDOBMGOKG)
		{
			return false;
		}
		if (IFAGJBMDIEC != FAGMGGJEEDO.IFAGJBMDIEC)
		{
			return false;
		}
		if (KMJFHKHIHJC != FAGMGGJEEDO.KMJFHKHIHJC)
		{
			return false;
		}
		if (FHGFCABIMMN != FAGMGGJEEDO.FHGFCABIMMN)
		{
			return false;
		}
		if (FMGBEOFMIDM != FAGMGGJEEDO.FMGBEOFMIDM)
		{
			return false;
		}
		if (IANIGFDHFAL != FAGMGGJEEDO.IANIGFDHFAL)
		{
			return false;
		}
		if (JDPKADLEFKK != FAGMGGJEEDO.JDPKADLEFKK)
		{
			return false;
		}
		if (IFCAPNHIFEA != FAGMGGJEEDO.IFCAPNHIFEA)
		{
			return false;
		}
		if (LBLIMKMLODM != FAGMGGJEEDO.LBLIMKMLODM)
		{
			return false;
		}
		if (!MNOHFKKNAJA.Equals(FAGMGGJEEDO.MNOHFKKNAJA))
		{
			return false;
		}
		if (KAIODCAECCC != FAGMGGJEEDO.KAIODCAECCC)
		{
			return false;
		}
		if (MFHFHBNLEBE != FAGMGGJEEDO.MFHFHBNLEBE)
		{
			return false;
		}
		if (HOAIKIIOPPJ != FAGMGGJEEDO.HOAIKIIOPPJ)
		{
			return false;
		}
		if (GHHEFBBIOJK != FAGMGGJEEDO.GHHEFBBIOJK)
		{
			return false;
		}
		if (PBJEEHCPPDJ != FAGMGGJEEDO.PBJEEHCPPDJ)
		{
			return false;
		}
		if (BBCJBCFDLPG != FAGMGGJEEDO.BBCJBCFDLPG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NEHAAJCANMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEHAAJCANMG);
		}
		if (AICJDAFFBNB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AICJDAFFBNB);
		}
		if (BAOEPAKCDLP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BAOEPAKCDLP);
		}
		if (JKGLMHDDPKA != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(JKGLMHDDPKA);
		}
		if (DHBPGBGMBFN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DHBPGBGMBFN);
		}
		if (IDCDOBMGOKG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(IDCDOBMGOKG);
		}
		if (IFAGJBMDIEC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IFAGJBMDIEC);
		}
		if (KMJFHKHIHJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KMJFHKHIHJC);
		}
		if (FHGFCABIMMN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FHGFCABIMMN);
		}
		if (FMGBEOFMIDM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FMGBEOFMIDM);
		}
		if (IANIGFDHFAL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IANIGFDHFAL);
		}
		if (JDPKADLEFKK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JDPKADLEFKK);
		}
		if (IFCAPNHIFEA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IFCAPNHIFEA);
		}
		if (LBLIMKMLODM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LBLIMKMLODM);
		}
		num += CDLKLCJEHHH.CalculateSize(NHGGFEEMKDP);
		if (KAIODCAECCC != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(KAIODCAECCC);
		}
		if (MFHFHBNLEBE != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(MFHFHBNLEBE);
		}
		if (HOAIKIIOPPJ != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(HOAIKIIOPPJ);
		}
		if (GHHEFBBIOJK != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(GHHEFBBIOJK);
		}
		if (PBJEEHCPPDJ != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(PBJEEHCPPDJ);
		}
		if (BBCJBCFDLPG)
		{
			num += 3;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NEHAAJCANMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NEHAAJCANMG);
		}
		if (AICJDAFFBNB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(AICJDAFFBNB);
		}
		if (BAOEPAKCDLP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BAOEPAKCDLP);
		}
		if (JKGLMHDDPKA != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt64(JKGLMHDDPKA);
		}
		if (DHBPGBGMBFN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(DHBPGBGMBFN);
		}
		if (IDCDOBMGOKG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt64(IDCDOBMGOKG);
		}
		if (IFAGJBMDIEC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(IFAGJBMDIEC);
		}
		if (KMJFHKHIHJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(KMJFHKHIHJC);
		}
		if (FHGFCABIMMN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteInt64(FHGFCABIMMN);
		}
		if (FMGBEOFMIDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(FMGBEOFMIDM);
		}
		if (IANIGFDHFAL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(IANIGFDHFAL);
		}
		if (JDPKADLEFKK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(JDPKADLEFKK);
		}
		if (IFCAPNHIFEA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(IFCAPNHIFEA);
		}
		if (LBLIMKMLODM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(LBLIMKMLODM);
		}
		CDLKLCJEHHH.WriteTo(ref PIDKCNDGKEF, NHGGFEEMKDP);
		if (KAIODCAECCC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(KAIODCAECCC);
		}
		if (MFHFHBNLEBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt32(MFHFHBNLEBE);
		}
		if (HOAIKIIOPPJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteUInt32(HOAIKIIOPPJ);
		}
		if (GHHEFBBIOJK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteUInt32(GHHEFBBIOJK);
		}
		if (PBJEEHCPPDJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteUInt32(PBJEEHCPPDJ);
		}
		if (BBCJBCFDLPG)
		{
			PIDKCNDGKEF.WriteRawTag(168, 1);
			PIDKCNDGKEF.WriteBool(BBCJBCFDLPG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KEDIPFBPNLA(KEDIPFBPNLA FAGMGGJEEDO)
		: this()
	{
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		IHFMBNPIHDE = FAGMGGJEEDO.IHFMBNPIHDE;
		HFKKKJOOMBP = FAGMGGJEEDO.HFKKKJOOMBP;
		LOGJHFKHMBL = FAGMGGJEEDO.LOGJHFKHMBL;
		DJKLPLJCNAN = FAGMGGJEEDO.DJKLPLJCNAN;
		FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
		NPLLNEFOLKK = FAGMGGJEEDO.NPLLNEFOLKK;
		OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN;
		OCCELBOOKHD = FAGMGGJEEDO.OCCELBOOKHD;
		EBCFFIJJPBG = FAGMGGJEEDO.EBCFFIJJPBG;
		NOAIIDKMIJC = FAGMGGJEEDO.NOAIIDKMIJC;
		EHIDBCKGFON = FAGMGGJEEDO.EHIDBCKGFON;
		BMFBCHLJCDF = FAGMGGJEEDO.BMFBCHLJCDF;
		KFELJAJCGCA = FAGMGGJEEDO.KFELJAJCGCA;
		CDLKLCJEHHH = FAGMGGJEEDO.CDLKLCJEHHH.Clone();
		AENMHOBNEFN = FAGMGGJEEDO.AENMHOBNEFN;
		PMOBKBMCIPL = FAGMGGJEEDO.PMOBKBMCIPL;
		MPPCAOEKOAA = FAGMGGJEEDO.MPPCAOEKOAA;
		NOGDACHMKGE = FAGMGGJEEDO.NOGDACHMKGE;
		OCGMNMPONOL = FAGMGGJEEDO.OCGMNMPONOL;
		IPNPMIGFKFD = FAGMGGJEEDO.IPNPMIGFKFD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
