using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KDPCGKHFFJC : FNJFJGIKAEC, IMessage<KDPCGKHFFJC>, IMessage, IEquatable<KDPCGKHFFJC>, IDeepCloneable<KDPCGKHFFJC>
{
	private static readonly MessageParser<KDPCGKHFFJC> MMNJJHHIGGP = new MessageParser<KDPCGKHFFJC>(() => new KDPCGKHFFJC());

	public const int LKMFBFFEDAK = 1;

	private uint JIBLHLBHOCC;

	public const int PGDLIJDNDLH = 2;

	private uint NEBIKDFLBLC;

	public const int OBIJNEEFBCA = 3;

	private uint JOOMKMPGJND;

	public const int FDKHLMIMDFN = 4;

	private uint KNMOEHPGIFE;

	public const int GGOECJMOCLC = 5;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int PPBGEAJIHPI = 6;

	private static readonly FieldCodec<uint> MDJBKOKPOLP = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> AGAAMJFANEK = new RepeatedField<uint>();

	public const int GDKHBOOJABM = 7;

	private uint AGOIOPCCHFG;

	public const int IBDANEAIKPI = 8;

	private uint JFCMEMECAFO;

	public const int BMFPBAOHNDF = 9;

	private uint DJLPLDDMIME;

	public const int CNOAGFEBFDK = 10;

	private uint OFAIMFGMJBF;

	public const int JGJBFHNHPBM = 11;

	private static readonly FieldCodec<double> KLJAHPCHENG = FieldCodec.ForDouble(90u);

	private readonly RepeatedField<double> BEDEGMPKHKL = new RepeatedField<double>();

	public const int PCNPJEHHHCJ = 12;

	private uint LHMEAPKKBJO;

	public const int CIHHEBMIMAN = 13;

	private uint MOPLCCJGFIO;

	[DebuggerNonUserCode]
	public static MessageParser<KDPCGKHFFJC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CandycatchStageReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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
	public uint LOJILHMOOMC
	{
		get
		{
			return NEBIKDFLBLC;
		}
		set
		{
			NEBIKDFLBLC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EAFGFACGJOP
	{
		get
		{
			return JOOMKMPGJND;
		}
		set
		{
			JOOMKMPGJND = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> PLIAKHMANGH => AGAAMJFANEK;

	[DebuggerNonUserCode]
	public uint FNLEFMLEHNK
	{
		get
		{
			return AGOIOPCCHFG;
		}
		set
		{
			AGOIOPCCHFG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JENMMJFKBCO
	{
		get
		{
			return JFCMEMECAFO;
		}
		set
		{
			JFCMEMECAFO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PHDFBMLIJBE
	{
		get
		{
			return DJLPLDDMIME;
		}
		set
		{
			DJLPLDDMIME = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HGCNAKJCLEF
	{
		get
		{
			return OFAIMFGMJBF;
		}
		set
		{
			OFAIMFGMJBF = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<double> LFMOOFKPNOD => BEDEGMPKHKL;

	[DebuggerNonUserCode]
	public uint CDCCGGLMIIA
	{
		get
		{
			return LHMEAPKKBJO;
		}
		set
		{
			LHMEAPKKBJO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LONGGHLNLAA
	{
		get
		{
			return MOPLCCJGFIO;
		}
		set
		{
			MOPLCCJGFIO = value;
		}
	}

	public uint AKLDKDNDKIP => GICFPAGICGE;

	public uint ONHBCDADION => LOJILHMOOMC;

	public uint AONOBFFFPFK => EAFGFACGJOP;

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public RepeatedField<uint> IDECMBCPBOA => PLIAKHMANGH;

	public uint DFEOLOMNKLF => FNLEFMLEHNK;

	public uint GMLNMKJCLGK => JENMMJFKBCO;

	public uint CEDFPHGNNFN => PHDFBMLIJBE;

	public uint MNACOIKNKAN => HGCNAKJCLEF;

	public RepeatedField<double> OIHPJCIMIEF => LFMOOFKPNOD;

	public uint EIOMKCPJIBA => CDCCGGLMIIA;

	public uint KHBGCNEHCKJ => LONGGHLNLAA;

	[DebuggerNonUserCode]
	public bool Equals(KDPCGKHFFJC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (LOJILHMOOMC != FAGMGGJEEDO.LOJILHMOOMC)
		{
			return false;
		}
		if (EAFGFACGJOP != FAGMGGJEEDO.EAFGFACGJOP)
		{
			return false;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!AGAAMJFANEK.Equals(FAGMGGJEEDO.AGAAMJFANEK))
		{
			return false;
		}
		if (FNLEFMLEHNK != FAGMGGJEEDO.FNLEFMLEHNK)
		{
			return false;
		}
		if (JENMMJFKBCO != FAGMGGJEEDO.JENMMJFKBCO)
		{
			return false;
		}
		if (PHDFBMLIJBE != FAGMGGJEEDO.PHDFBMLIJBE)
		{
			return false;
		}
		if (HGCNAKJCLEF != FAGMGGJEEDO.HGCNAKJCLEF)
		{
			return false;
		}
		if (!BEDEGMPKHKL.Equals(FAGMGGJEEDO.BEDEGMPKHKL))
		{
			return false;
		}
		if (CDCCGGLMIIA != FAGMGGJEEDO.CDCCGGLMIIA)
		{
			return false;
		}
		if (LONGGHLNLAA != FAGMGGJEEDO.LONGGHLNLAA)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (LOJILHMOOMC != 0)
		{
			num ^= LOJILHMOOMC.GetHashCode();
		}
		if (EAFGFACGJOP != 0)
		{
			num ^= EAFGFACGJOP.GetHashCode();
		}
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		num ^= AGAAMJFANEK.GetHashCode();
		if (FNLEFMLEHNK != 0)
		{
			num ^= FNLEFMLEHNK.GetHashCode();
		}
		if (JENMMJFKBCO != 0)
		{
			num ^= JENMMJFKBCO.GetHashCode();
		}
		if (PHDFBMLIJBE != 0)
		{
			num ^= PHDFBMLIJBE.GetHashCode();
		}
		if (HGCNAKJCLEF != 0)
		{
			num ^= HGCNAKJCLEF.GetHashCode();
		}
		num ^= BEDEGMPKHKL.GetHashCode();
		if (CDCCGGLMIIA != 0)
		{
			num ^= CDCCGGLMIIA.GetHashCode();
		}
		if (LONGGHLNLAA != 0)
		{
			num ^= LONGGHLNLAA.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KDPCGKHFFJC(KDPCGKHFFJC FAGMGGJEEDO)
		: this()
	{
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		NEBIKDFLBLC = FAGMGGJEEDO.NEBIKDFLBLC;
		JOOMKMPGJND = FAGMGGJEEDO.JOOMKMPGJND;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		AGAAMJFANEK = FAGMGGJEEDO.AGAAMJFANEK.Clone();
		AGOIOPCCHFG = FAGMGGJEEDO.AGOIOPCCHFG;
		JFCMEMECAFO = FAGMGGJEEDO.JFCMEMECAFO;
		DJLPLDDMIME = FAGMGGJEEDO.DJLPLDDMIME;
		OFAIMFGMJBF = FAGMGGJEEDO.OFAIMFGMJBF;
		BEDEGMPKHKL = FAGMGGJEEDO.BEDEGMPKHKL.Clone();
		LHMEAPKKBJO = FAGMGGJEEDO.LHMEAPKKBJO;
		MOPLCCJGFIO = FAGMGGJEEDO.MOPLCCJGFIO;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KDPCGKHFFJC);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KDPCGKHFFJC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.GICFPAGICGE != 0)
		{
			GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
		}
		if (FAGMGGJEEDO.LOJILHMOOMC != 0)
		{
			LOJILHMOOMC = FAGMGGJEEDO.LOJILHMOOMC;
		}
		if (FAGMGGJEEDO.EAFGFACGJOP != 0)
		{
			EAFGFACGJOP = FAGMGGJEEDO.EAFGFACGJOP;
		}
		if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
		{
			NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		AGAAMJFANEK.Add(FAGMGGJEEDO.AGAAMJFANEK);
		if (FAGMGGJEEDO.FNLEFMLEHNK != 0)
		{
			FNLEFMLEHNK = FAGMGGJEEDO.FNLEFMLEHNK;
		}
		if (FAGMGGJEEDO.JENMMJFKBCO != 0)
		{
			JENMMJFKBCO = FAGMGGJEEDO.JENMMJFKBCO;
		}
		if (FAGMGGJEEDO.PHDFBMLIJBE != 0)
		{
			PHDFBMLIJBE = FAGMGGJEEDO.PHDFBMLIJBE;
		}
		if (FAGMGGJEEDO.HGCNAKJCLEF != 0)
		{
			HGCNAKJCLEF = FAGMGGJEEDO.HGCNAKJCLEF;
		}
		BEDEGMPKHKL.Add(FAGMGGJEEDO.BEDEGMPKHKL);
		if (FAGMGGJEEDO.CDCCGGLMIIA != 0)
		{
			CDCCGGLMIIA = FAGMGGJEEDO.CDCCGGLMIIA;
		}
		if (FAGMGGJEEDO.LONGGHLNLAA != 0)
		{
			LONGGHLNLAA = FAGMGGJEEDO.LONGGHLNLAA;
		}
	}

	[DebuggerNonUserCode]
	public KDPCGKHFFJC()
	{
	}

	[DebuggerNonUserCode]
	public KDPCGKHFFJC Clone()
	{
		return new KDPCGKHFFJC(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (LOJILHMOOMC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LOJILHMOOMC);
		}
		if (EAFGFACGJOP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EAFGFACGJOP);
		}
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		AGAAMJFANEK.WriteTo(PIDKCNDGKEF, MDJBKOKPOLP);
		if (FNLEFMLEHNK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(FNLEFMLEHNK);
		}
		if (JENMMJFKBCO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(JENMMJFKBCO);
		}
		if (PHDFBMLIJBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(PHDFBMLIJBE);
		}
		if (HGCNAKJCLEF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(HGCNAKJCLEF);
		}
		BEDEGMPKHKL.WriteTo(PIDKCNDGKEF, KLJAHPCHENG);
		if (CDCCGGLMIIA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(CDCCGGLMIIA);
		}
		if (LONGGHLNLAA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(LONGGHLNLAA);
		}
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
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				LOJILHMOOMC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EAFGFACGJOP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 48u:
			case 50u:
				AGAAMJFANEK.AddEntriesFrom(NJLELAOLJLP, MDJBKOKPOLP);
				break;
			case 56u:
				FNLEFMLEHNK = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				JENMMJFKBCO = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				PHDFBMLIJBE = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				HGCNAKJCLEF = NJLELAOLJLP.ReadUInt32();
				break;
			case 89u:
			case 90u:
				BEDEGMPKHKL.AddEntriesFrom(NJLELAOLJLP, KLJAHPCHENG);
				break;
			case 96u:
				CDCCGGLMIIA = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				LONGGHLNLAA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return GICFPAGICGE;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (LOJILHMOOMC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LOJILHMOOMC);
		}
		if (EAFGFACGJOP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EAFGFACGJOP);
		}
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		num += AGAAMJFANEK.CalculateSize(MDJBKOKPOLP);
		if (FNLEFMLEHNK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FNLEFMLEHNK);
		}
		if (JENMMJFKBCO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JENMMJFKBCO);
		}
		if (PHDFBMLIJBE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PHDFBMLIJBE);
		}
		if (HGCNAKJCLEF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HGCNAKJCLEF);
		}
		num += BEDEGMPKHKL.CalculateSize(KLJAHPCHENG);
		if (CDCCGGLMIIA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CDCCGGLMIIA);
		}
		if (LONGGHLNLAA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LONGGHLNLAA);
		}
		return num;
	}
}
