using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KACFPMJMCIL : FNJFJGIKAEC, IMessage<KACFPMJMCIL>, IMessage, IEquatable<KACFPMJMCIL>, IDeepCloneable<KACFPMJMCIL>
{
	private static readonly MessageParser<KACFPMJMCIL> MMNJJHHIGGP = new MessageParser<KACFPMJMCIL>(() => new KACFPMJMCIL());

	public const int MIEOHHEGMIH = 1;

	private int NAJBBPEDLOM;

	public const int ENKEAJJFBOI = 2;

	private string LMEHGECIPPP = "";

	public const int PAIJIDNEAHL = 3;

	private int EGHBGGJEHLA;

	public const int LFABMAGGGDF = 4;

	private int FIEFGCGDGMN;

	public const int CABMFABGCBA = 5;

	private string GBKOOPDCDJM = "";

	public const int BIIJMBAJMDN = 6;

	private uint DOIMECPPBLF;

	public const int LNIIJEKDCPC = 7;

	private string LAMJDMCLNGG = "";

	public const int KOGPJNLPIAP = 8;

	private string BCPDAICIHKG = "";

	public const int HECFLANLGNJ = 9;

	private double MKFGILOIPIM;

	public const int PJFKLNEFGGI = 10;

	private string GHBLNNPKJIB = "";

	public const int OHDLDDKACKN = 11;

	private int OHEKKFEFIIN;

	public const int KBMIINBGNCA = 12;

	private string FPAGECCLAMI = "";

	public const int BMDPPHJABDL = 13;

	private static readonly FieldCodec<int> COGJJMCADBE = FieldCodec.ForInt32(106u);

	private readonly RepeatedField<int> BAJKDCIDFCG = new RepeatedField<int>();

	public const int IFNIDDHBFOH = 14;

	private static readonly FieldCodec<int> LIIAEDJNOOG = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> GPGKBDCIIEK = new RepeatedField<int>();

	public const int DJMDGGCNJOC = 15;

	private static readonly FieldCodec<int> DJENBCNMLAD = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> CAOHMDCMHGO = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<KACFPMJMCIL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessResultReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public int BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public string LFGKLDPELDJ
	{
		get
		{
			return LMEHGECIPPP;
		}
		set
		{
			LMEHGECIPPP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int OGFDNMCDLPM
	{
		get
		{
			return EGHBGGJEHLA;
		}
		set
		{
			EGHBGGJEHLA = value;
		}
	}

	[DebuggerNonUserCode]
	public int CCAGLCECIOB
	{
		get
		{
			return FIEFGCGDGMN;
		}
		set
		{
			FIEFGCGDGMN = value;
		}
	}

	[DebuggerNonUserCode]
	public string OHPINKDIPNB
	{
		get
		{
			return GBKOOPDCDJM;
		}
		set
		{
			GBKOOPDCDJM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint LPGGNMJKPAO
	{
		get
		{
			return DOIMECPPBLF;
		}
		set
		{
			DOIMECPPBLF = value;
		}
	}

	[DebuggerNonUserCode]
	public string EAEOCKOMKAO
	{
		get
		{
			return LAMJDMCLNGG;
		}
		set
		{
			LAMJDMCLNGG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string IOGPPMLPBDE
	{
		get
		{
			return BCPDAICIHKG;
		}
		set
		{
			BCPDAICIHKG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public double HKGMKIIJJAE
	{
		get
		{
			return MKFGILOIPIM;
		}
		set
		{
			MKFGILOIPIM = value;
		}
	}

	[DebuggerNonUserCode]
	public string KJEOKHODGJG
	{
		get
		{
			return GHBLNNPKJIB;
		}
		set
		{
			GHBLNNPKJIB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int KMJFHKHIHJC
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

	[DebuggerNonUserCode]
	public string HMEEKMBDINF
	{
		get
		{
			return FPAGECCLAMI;
		}
		set
		{
			FPAGECCLAMI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> OGKLGEBELHM => BAJKDCIDFCG;

	[DebuggerNonUserCode]
	public RepeatedField<int> OLIHDNHPMKC => GPGKBDCIIEK;

	[DebuggerNonUserCode]
	public RepeatedField<int> BABICIALIBO => CAOHMDCMHGO;

	public int IHCHOJFOAAJ => BJHIGAPDGBP;

	public string BFMLOLHOLPC => LFGKLDPELDJ;

	public int JLJKODIMNGI => OGFDNMCDLPM;

	public int NNFIJGJFDHF => CCAGLCECIOB;

	public string EHDNIIBHCKE => OHPINKDIPNB;

	public uint LMHECDBDFIA => LPGGNMJKPAO;

	public string KKLLNAOJDIL => EAEOCKOMKAO;

	public string FMDDONDECMJ => IOGPPMLPBDE;

	public double FNFLKLCEFGA => HKGMKIIJJAE;

	public string DJBFJOBJEHN => KJEOKHODGJG;

	public int PLDNADKNAIA => KMJFHKHIHJC;

	public string MMHPGAHMLCJ => HMEEKMBDINF;

	public RepeatedField<int> ICONMDIKFJN => OGKLGEBELHM;

	public RepeatedField<int> BEDLHCDPHHA => OLIHDNHPMKC;

	public RepeatedField<int> CJPNKKLNBNL => BABICIALIBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BJHIGAPDGBP);
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LFGKLDPELDJ);
		}
		if (OGFDNMCDLPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OGFDNMCDLPM);
		}
		if (CCAGLCECIOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CCAGLCECIOB);
		}
		if (OHPINKDIPNB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OHPINKDIPNB);
		}
		if (LPGGNMJKPAO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LPGGNMJKPAO);
		}
		if (EAEOCKOMKAO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EAEOCKOMKAO);
		}
		if (IOGPPMLPBDE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IOGPPMLPBDE);
		}
		if (HKGMKIIJJAE != 0.0)
		{
			num += 9;
		}
		if (KJEOKHODGJG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KJEOKHODGJG);
		}
		if (KMJFHKHIHJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KMJFHKHIHJC);
		}
		if (HMEEKMBDINF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HMEEKMBDINF);
		}
		num += BAJKDCIDFCG.CalculateSize(COGJJMCADBE);
		num += GPGKBDCIIEK.CalculateSize(LIIAEDJNOOG);
		return num + CAOHMDCMHGO.CalculateSize(DJENBCNMLAD);
	}

	[DebuggerNonUserCode]
	public KACFPMJMCIL Clone()
	{
		return new KACFPMJMCIL(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (OGFDNMCDLPM != 0)
		{
			num ^= OGFDNMCDLPM.GetHashCode();
		}
		if (CCAGLCECIOB != 0)
		{
			num ^= CCAGLCECIOB.GetHashCode();
		}
		if (OHPINKDIPNB.Length != 0)
		{
			num ^= OHPINKDIPNB.GetHashCode();
		}
		if (LPGGNMJKPAO != 0)
		{
			num ^= LPGGNMJKPAO.GetHashCode();
		}
		if (EAEOCKOMKAO.Length != 0)
		{
			num ^= EAEOCKOMKAO.GetHashCode();
		}
		if (IOGPPMLPBDE.Length != 0)
		{
			num ^= IOGPPMLPBDE.GetHashCode();
		}
		if (HKGMKIIJJAE != 0.0)
		{
			num ^= HKGMKIIJJAE.GetHashCode();
		}
		if (KJEOKHODGJG.Length != 0)
		{
			num ^= KJEOKHODGJG.GetHashCode();
		}
		if (KMJFHKHIHJC != 0)
		{
			num ^= KMJFHKHIHJC.GetHashCode();
		}
		if (HMEEKMBDINF.Length != 0)
		{
			num ^= HMEEKMBDINF.GetHashCode();
		}
		num ^= BAJKDCIDFCG.GetHashCode();
		num ^= GPGKBDCIIEK.GetHashCode();
		return num ^ CAOHMDCMHGO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(BJHIGAPDGBP);
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(LFGKLDPELDJ);
		}
		if (OGFDNMCDLPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(OGFDNMCDLPM);
		}
		if (CCAGLCECIOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(CCAGLCECIOB);
		}
		if (OHPINKDIPNB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(OHPINKDIPNB);
		}
		if (LPGGNMJKPAO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(LPGGNMJKPAO);
		}
		if (EAEOCKOMKAO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(EAEOCKOMKAO);
		}
		if (IOGPPMLPBDE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(IOGPPMLPBDE);
		}
		if (HKGMKIIJJAE != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(73);
			PIDKCNDGKEF.WriteDouble(HKGMKIIJJAE);
		}
		if (KJEOKHODGJG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(KJEOKHODGJG);
		}
		if (KMJFHKHIHJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteInt32(KMJFHKHIHJC);
		}
		if (HMEEKMBDINF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteString(HMEEKMBDINF);
		}
		BAJKDCIDFCG.WriteTo(PIDKCNDGKEF, COGJJMCADBE);
		GPGKBDCIIEK.WriteTo(PIDKCNDGKEF, LIIAEDJNOOG);
		CAOHMDCMHGO.WriteTo(PIDKCNDGKEF, DJENBCNMLAD);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KACFPMJMCIL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.LFGKLDPELDJ.Length != 0)
			{
				LFGKLDPELDJ = FAGMGGJEEDO.LFGKLDPELDJ;
			}
			if (FAGMGGJEEDO.OGFDNMCDLPM != 0)
			{
				OGFDNMCDLPM = FAGMGGJEEDO.OGFDNMCDLPM;
			}
			if (FAGMGGJEEDO.CCAGLCECIOB != 0)
			{
				CCAGLCECIOB = FAGMGGJEEDO.CCAGLCECIOB;
			}
			if (FAGMGGJEEDO.OHPINKDIPNB.Length != 0)
			{
				OHPINKDIPNB = FAGMGGJEEDO.OHPINKDIPNB;
			}
			if (FAGMGGJEEDO.LPGGNMJKPAO != 0)
			{
				LPGGNMJKPAO = FAGMGGJEEDO.LPGGNMJKPAO;
			}
			if (FAGMGGJEEDO.EAEOCKOMKAO.Length != 0)
			{
				EAEOCKOMKAO = FAGMGGJEEDO.EAEOCKOMKAO;
			}
			if (FAGMGGJEEDO.IOGPPMLPBDE.Length != 0)
			{
				IOGPPMLPBDE = FAGMGGJEEDO.IOGPPMLPBDE;
			}
			if (FAGMGGJEEDO.HKGMKIIJJAE != 0.0)
			{
				HKGMKIIJJAE = FAGMGGJEEDO.HKGMKIIJJAE;
			}
			if (FAGMGGJEEDO.KJEOKHODGJG.Length != 0)
			{
				KJEOKHODGJG = FAGMGGJEEDO.KJEOKHODGJG;
			}
			if (FAGMGGJEEDO.KMJFHKHIHJC != 0)
			{
				KMJFHKHIHJC = FAGMGGJEEDO.KMJFHKHIHJC;
			}
			if (FAGMGGJEEDO.HMEEKMBDINF.Length != 0)
			{
				HMEEKMBDINF = FAGMGGJEEDO.HMEEKMBDINF;
			}
			BAJKDCIDFCG.Add(FAGMGGJEEDO.BAJKDCIDFCG);
			GPGKBDCIIEK.Add(FAGMGGJEEDO.GPGKBDCIIEK);
			CAOHMDCMHGO.Add(FAGMGGJEEDO.CAOHMDCMHGO);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(KACFPMJMCIL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (LFGKLDPELDJ != FAGMGGJEEDO.LFGKLDPELDJ)
		{
			return false;
		}
		if (OGFDNMCDLPM != FAGMGGJEEDO.OGFDNMCDLPM)
		{
			return false;
		}
		if (CCAGLCECIOB != FAGMGGJEEDO.CCAGLCECIOB)
		{
			return false;
		}
		if (OHPINKDIPNB != FAGMGGJEEDO.OHPINKDIPNB)
		{
			return false;
		}
		if (LPGGNMJKPAO != FAGMGGJEEDO.LPGGNMJKPAO)
		{
			return false;
		}
		if (EAEOCKOMKAO != FAGMGGJEEDO.EAEOCKOMKAO)
		{
			return false;
		}
		if (IOGPPMLPBDE != FAGMGGJEEDO.IOGPPMLPBDE)
		{
			return false;
		}
		if (HKGMKIIJJAE != FAGMGGJEEDO.HKGMKIIJJAE)
		{
			return false;
		}
		if (KJEOKHODGJG != FAGMGGJEEDO.KJEOKHODGJG)
		{
			return false;
		}
		if (KMJFHKHIHJC != FAGMGGJEEDO.KMJFHKHIHJC)
		{
			return false;
		}
		if (HMEEKMBDINF != FAGMGGJEEDO.HMEEKMBDINF)
		{
			return false;
		}
		if (!BAJKDCIDFCG.Equals(FAGMGGJEEDO.BAJKDCIDFCG))
		{
			return false;
		}
		if (!GPGKBDCIIEK.Equals(FAGMGGJEEDO.GPGKBDCIIEK))
		{
			return false;
		}
		if (!CAOHMDCMHGO.Equals(FAGMGGJEEDO.CAOHMDCMHGO))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadInt32();
				break;
			case 18u:
				LFGKLDPELDJ = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				OGFDNMCDLPM = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				CCAGLCECIOB = NJLELAOLJLP.ReadInt32();
				break;
			case 42u:
				OHPINKDIPNB = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				LPGGNMJKPAO = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				EAEOCKOMKAO = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				IOGPPMLPBDE = NJLELAOLJLP.ReadString();
				break;
			case 73u:
				HKGMKIIJJAE = NJLELAOLJLP.ReadDouble();
				break;
			case 82u:
				KJEOKHODGJG = NJLELAOLJLP.ReadString();
				break;
			case 88u:
				KMJFHKHIHJC = NJLELAOLJLP.ReadInt32();
				break;
			case 98u:
				HMEEKMBDINF = NJLELAOLJLP.ReadString();
				break;
			case 104u:
			case 106u:
				BAJKDCIDFCG.AddEntriesFrom(NJLELAOLJLP, COGJJMCADBE);
				break;
			case 112u:
			case 114u:
				GPGKBDCIIEK.AddEntriesFrom(NJLELAOLJLP, LIIAEDJNOOG);
				break;
			case 120u:
			case 122u:
				CAOHMDCMHGO.AddEntriesFrom(NJLELAOLJLP, DJENBCNMLAD);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public KACFPMJMCIL(KACFPMJMCIL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LMEHGECIPPP = FAGMGGJEEDO.LMEHGECIPPP;
		EGHBGGJEHLA = FAGMGGJEEDO.EGHBGGJEHLA;
		FIEFGCGDGMN = FAGMGGJEEDO.FIEFGCGDGMN;
		GBKOOPDCDJM = FAGMGGJEEDO.GBKOOPDCDJM;
		DOIMECPPBLF = FAGMGGJEEDO.DOIMECPPBLF;
		LAMJDMCLNGG = FAGMGGJEEDO.LAMJDMCLNGG;
		BCPDAICIHKG = FAGMGGJEEDO.BCPDAICIHKG;
		MKFGILOIPIM = FAGMGGJEEDO.MKFGILOIPIM;
		GHBLNNPKJIB = FAGMGGJEEDO.GHBLNNPKJIB;
		OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN;
		FPAGECCLAMI = FAGMGGJEEDO.FPAGECCLAMI;
		BAJKDCIDFCG = FAGMGGJEEDO.BAJKDCIDFCG.Clone();
		GPGKBDCIIEK = FAGMGGJEEDO.GPGKBDCIIEK.Clone();
		CAOHMDCMHGO = FAGMGGJEEDO.CAOHMDCMHGO.Clone();
	}

	[DebuggerNonUserCode]
	public KACFPMJMCIL()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KACFPMJMCIL);
	}
}
