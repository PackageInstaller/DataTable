using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CFGJFMNHKLD : FNJFJGIKAEC, IMessage<CFGJFMNHKLD>, IMessage, IEquatable<CFGJFMNHKLD>, IDeepCloneable<CFGJFMNHKLD>
{
	private static readonly MessageParser<CFGJFMNHKLD> MMNJJHHIGGP = new MessageParser<CFGJFMNHKLD>(() => new CFGJFMNHKLD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HLACDNGNMPA = 2;

	private static readonly MapField<uint, uint>.Codec DKHOEGFMDNO = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 18u);

	private readonly MapField<uint, uint> AIDNPOKBKEK = new MapField<uint, uint>();

	public const int CBHIFEDEDCH = 3;

	private static readonly MapField<uint, uint>.Codec JHBFNFJDBHD = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 26u);

	private readonly MapField<uint, uint> NJBOIOMNJLF = new MapField<uint, uint>();

	public const int DFPOHCEMPHL = 4;

	private uint IKKOELLJELJ;

	public const int CJMPEEHNDGH = 5;

	private static readonly MapField<uint, uint>.Codec CDBOEKOOEJN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> EBMJHNKCJGI = new MapField<uint, uint>();

	public const int KJHJOHPFDIA = 6;

	private static readonly MapField<uint, uint>.Codec HCGCLCFHNPC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 50u);

	private readonly MapField<uint, uint> GAPMFPPCJGB = new MapField<uint, uint>();

	public const int KCNDFMNDKDF = 7;

	private uint ACCNGJDONCL;

	public const int CAIHIHIBJCO = 8;

	private JPKBLHJDOAI FCOHMDJNJBF;

	public const int JGFBGFOKDBN = 9;

	private JPKBLHJDOAI IECJMHHOIAB;

	public const int DDDIBKOKHKK = 10;

	private JPKBLHJDOAI CBEDEOEGADN;

	public const int JHNFLJGMLJN = 11;

	private uint OCCELBOOKHD;

	public const int MNAAAHPBCNE = 12;

	private bool LPFANAHNHFH;

	public const int CFDEPJMMBDE = 13;

	private uint JCDPLKAEFFN;

	[DebuggerNonUserCode]
	public static MessageParser<CFGJFMNHKLD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MonthCardReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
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
	public MapField<uint, uint> DLOMKHLDOBO => AIDNPOKBKEK;

	[DebuggerNonUserCode]
	public MapField<uint, uint> CJPGCJIGOOJ => NJBOIOMNJLF;

	[DebuggerNonUserCode]
	public uint PPENAMBEDPK
	{
		get
		{
			return IKKOELLJELJ;
		}
		set
		{
			IKKOELLJELJ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> JCJHFIJDFOB => EBMJHNKCJGI;

	[DebuggerNonUserCode]
	public MapField<uint, uint> GPIJEPMACPH => GAPMFPPCJGB;

	[DebuggerNonUserCode]
	public uint MMBGCOMJDMJ
	{
		get
		{
			return ACCNGJDONCL;
		}
		set
		{
			ACCNGJDONCL = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI GILANHAMLJI
	{
		get
		{
			return FCOHMDJNJBF;
		}
		set
		{
			FCOHMDJNJBF = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI CMNDMBHKHDM
	{
		get
		{
			return IECJMHHOIAB;
		}
		set
		{
			IECJMHHOIAB = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI GOLAOIABNFD
	{
		get
		{
			return CBEDEOEGADN;
		}
		set
		{
			CBEDEOEGADN = value;
		}
	}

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
	public bool FFEBMKDOHNL
	{
		get
		{
			return LPFANAHNHFH;
		}
		set
		{
			LPFANAHNHFH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GHNLJPJPKCC
	{
		get
		{
			return JCDPLKAEFFN;
		}
		set
		{
			JCDPLKAEFFN = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public MapField<uint, uint> IDEMPMCJKDL => DLOMKHLDOBO;

	public MapField<uint, uint> KIMFHBKINAK => CJPGCJIGOOJ;

	public uint KAPIMGHLKFL => PPENAMBEDPK;

	public MapField<uint, uint> OGHCFDDBOEP => JCJHFIJDFOB;

	public MapField<uint, uint> DCEOAJOFPNL => GPIJEPMACPH;

	public uint ICDIJIBPLFG => MMBGCOMJDMJ;

	public JPKBLHJDOAI IDOCEIKFBEC => GILANHAMLJI;

	public JPKBLHJDOAI ANFKGOHKDFP => CMNDMBHKHDM;

	public JPKBLHJDOAI FGEANDDHBBM => GOLAOIABNFD;

	public uint MKLGCENPBKL => FHGFCABIMMN;

	public bool LMPEOMPHDMO => FFEBMKDOHNL;

	public uint NKIOGGBJBDC => GHNLJPJPKCC;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += AIDNPOKBKEK.CalculateSize(DKHOEGFMDNO);
		num += NJBOIOMNJLF.CalculateSize(JHBFNFJDBHD);
		if (PPENAMBEDPK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPENAMBEDPK);
		}
		num += EBMJHNKCJGI.CalculateSize(CDBOEKOOEJN);
		num += GAPMFPPCJGB.CalculateSize(HCGCLCFHNPC);
		if (MMBGCOMJDMJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MMBGCOMJDMJ);
		}
		if (FCOHMDJNJBF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GILANHAMLJI);
		}
		if (IECJMHHOIAB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CMNDMBHKHDM);
		}
		if (CBEDEOEGADN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GOLAOIABNFD);
		}
		if (FHGFCABIMMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHGFCABIMMN);
		}
		if (FFEBMKDOHNL)
		{
			num += 2;
		}
		if (GHNLJPJPKCC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GHNLJPJPKCC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= DLOMKHLDOBO.GetHashCode();
		num ^= CJPGCJIGOOJ.GetHashCode();
		if (PPENAMBEDPK != 0)
		{
			num ^= PPENAMBEDPK.GetHashCode();
		}
		num ^= JCJHFIJDFOB.GetHashCode();
		num ^= GPIJEPMACPH.GetHashCode();
		if (MMBGCOMJDMJ != 0)
		{
			num ^= MMBGCOMJDMJ.GetHashCode();
		}
		if (FCOHMDJNJBF != null)
		{
			num ^= GILANHAMLJI.GetHashCode();
		}
		if (IECJMHHOIAB != null)
		{
			num ^= CMNDMBHKHDM.GetHashCode();
		}
		if (CBEDEOEGADN != null)
		{
			num ^= GOLAOIABNFD.GetHashCode();
		}
		if (FHGFCABIMMN != 0)
		{
			num ^= FHGFCABIMMN.GetHashCode();
		}
		if (FFEBMKDOHNL)
		{
			num ^= FFEBMKDOHNL.GetHashCode();
		}
		if (GHNLJPJPKCC != 0)
		{
			num ^= GHNLJPJPKCC.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public CFGJFMNHKLD Clone()
	{
		return new CFGJFMNHKLD(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		AIDNPOKBKEK.WriteTo(PIDKCNDGKEF, DKHOEGFMDNO);
		NJBOIOMNJLF.WriteTo(PIDKCNDGKEF, JHBFNFJDBHD);
		if (PPENAMBEDPK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(PPENAMBEDPK);
		}
		EBMJHNKCJGI.WriteTo(PIDKCNDGKEF, CDBOEKOOEJN);
		GAPMFPPCJGB.WriteTo(PIDKCNDGKEF, HCGCLCFHNPC);
		if (MMBGCOMJDMJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(MMBGCOMJDMJ);
		}
		if (FCOHMDJNJBF != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(GILANHAMLJI);
		}
		if (IECJMHHOIAB != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(CMNDMBHKHDM);
		}
		if (CBEDEOEGADN != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(GOLAOIABNFD);
		}
		if (FHGFCABIMMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(FHGFCABIMMN);
		}
		if (FFEBMKDOHNL)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteBool(FFEBMKDOHNL);
		}
		if (GHNLJPJPKCC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(GHNLJPJPKCC);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				AIDNPOKBKEK.AddEntriesFrom(NJLELAOLJLP, DKHOEGFMDNO);
				break;
			case 26u:
				NJBOIOMNJLF.AddEntriesFrom(NJLELAOLJLP, JHBFNFJDBHD);
				break;
			case 32u:
				PPENAMBEDPK = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				EBMJHNKCJGI.AddEntriesFrom(NJLELAOLJLP, CDBOEKOOEJN);
				break;
			case 50u:
				GAPMFPPCJGB.AddEntriesFrom(NJLELAOLJLP, HCGCLCFHNPC);
				break;
			case 56u:
				MMBGCOMJDMJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				if (FCOHMDJNJBF == null)
				{
					FCOHMDJNJBF = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(FCOHMDJNJBF);
				break;
			case 74u:
				if (IECJMHHOIAB == null)
				{
					IECJMHHOIAB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IECJMHHOIAB);
				break;
			case 82u:
				if (CBEDEOEGADN == null)
				{
					CBEDEOEGADN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CBEDEOEGADN);
				break;
			case 88u:
				FHGFCABIMMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				FFEBMKDOHNL = NJLELAOLJLP.ReadBool();
				break;
			case 104u:
				GHNLJPJPKCC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public CFGJFMNHKLD(CFGJFMNHKLD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		AIDNPOKBKEK = FAGMGGJEEDO.AIDNPOKBKEK.Clone();
		NJBOIOMNJLF = FAGMGGJEEDO.NJBOIOMNJLF.Clone();
		IKKOELLJELJ = FAGMGGJEEDO.IKKOELLJELJ;
		EBMJHNKCJGI = FAGMGGJEEDO.EBMJHNKCJGI.Clone();
		GAPMFPPCJGB = FAGMGGJEEDO.GAPMFPPCJGB.Clone();
		ACCNGJDONCL = FAGMGGJEEDO.ACCNGJDONCL;
		GILANHAMLJI = ((FAGMGGJEEDO.FCOHMDJNJBF != null) ? FAGMGGJEEDO.GILANHAMLJI.Clone() : null);
		CMNDMBHKHDM = ((FAGMGGJEEDO.IECJMHHOIAB != null) ? FAGMGGJEEDO.CMNDMBHKHDM.Clone() : null);
		GOLAOIABNFD = ((FAGMGGJEEDO.CBEDEOEGADN != null) ? FAGMGGJEEDO.GOLAOIABNFD.Clone() : null);
		OCCELBOOKHD = FAGMGGJEEDO.OCCELBOOKHD;
		LPFANAHNHFH = FAGMGGJEEDO.LPFANAHNHFH;
		JCDPLKAEFFN = FAGMGGJEEDO.JCDPLKAEFFN;
	}

	[DebuggerNonUserCode]
	public CFGJFMNHKLD()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CFGJFMNHKLD);
	}

	[DebuggerNonUserCode]
	public bool Equals(CFGJFMNHKLD FAGMGGJEEDO)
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
		if (!DLOMKHLDOBO.Equals(FAGMGGJEEDO.DLOMKHLDOBO))
		{
			return false;
		}
		if (!CJPGCJIGOOJ.Equals(FAGMGGJEEDO.CJPGCJIGOOJ))
		{
			return false;
		}
		if (PPENAMBEDPK != FAGMGGJEEDO.PPENAMBEDPK)
		{
			return false;
		}
		if (!JCJHFIJDFOB.Equals(FAGMGGJEEDO.JCJHFIJDFOB))
		{
			return false;
		}
		if (!GPIJEPMACPH.Equals(FAGMGGJEEDO.GPIJEPMACPH))
		{
			return false;
		}
		if (MMBGCOMJDMJ != FAGMGGJEEDO.MMBGCOMJDMJ)
		{
			return false;
		}
		if (!object.Equals(GILANHAMLJI, FAGMGGJEEDO.GILANHAMLJI))
		{
			return false;
		}
		if (!object.Equals(CMNDMBHKHDM, FAGMGGJEEDO.CMNDMBHKHDM))
		{
			return false;
		}
		if (!object.Equals(GOLAOIABNFD, FAGMGGJEEDO.GOLAOIABNFD))
		{
			return false;
		}
		if (FHGFCABIMMN != FAGMGGJEEDO.FHGFCABIMMN)
		{
			return false;
		}
		if (FFEBMKDOHNL != FAGMGGJEEDO.FFEBMKDOHNL)
		{
			return false;
		}
		if (GHNLJPJPKCC != FAGMGGJEEDO.GHNLJPJPKCC)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CFGJFMNHKLD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		AIDNPOKBKEK.Add(FAGMGGJEEDO.AIDNPOKBKEK);
		NJBOIOMNJLF.Add(FAGMGGJEEDO.NJBOIOMNJLF);
		if (FAGMGGJEEDO.PPENAMBEDPK != 0)
		{
			PPENAMBEDPK = FAGMGGJEEDO.PPENAMBEDPK;
		}
		EBMJHNKCJGI.Add(FAGMGGJEEDO.EBMJHNKCJGI);
		GAPMFPPCJGB.Add(FAGMGGJEEDO.GAPMFPPCJGB);
		if (FAGMGGJEEDO.MMBGCOMJDMJ != 0)
		{
			MMBGCOMJDMJ = FAGMGGJEEDO.MMBGCOMJDMJ;
		}
		if (FAGMGGJEEDO.FCOHMDJNJBF != null)
		{
			if (FCOHMDJNJBF == null)
			{
				FCOHMDJNJBF = new JPKBLHJDOAI();
			}
			GILANHAMLJI.MergeFrom(FAGMGGJEEDO.GILANHAMLJI);
		}
		if (FAGMGGJEEDO.IECJMHHOIAB != null)
		{
			if (IECJMHHOIAB == null)
			{
				IECJMHHOIAB = new JPKBLHJDOAI();
			}
			CMNDMBHKHDM.MergeFrom(FAGMGGJEEDO.CMNDMBHKHDM);
		}
		if (FAGMGGJEEDO.CBEDEOEGADN != null)
		{
			if (CBEDEOEGADN == null)
			{
				CBEDEOEGADN = new JPKBLHJDOAI();
			}
			GOLAOIABNFD.MergeFrom(FAGMGGJEEDO.GOLAOIABNFD);
		}
		if (FAGMGGJEEDO.FHGFCABIMMN != 0)
		{
			FHGFCABIMMN = FAGMGGJEEDO.FHGFCABIMMN;
		}
		if (FAGMGGJEEDO.FFEBMKDOHNL)
		{
			FFEBMKDOHNL = FAGMGGJEEDO.FFEBMKDOHNL;
		}
		if (FAGMGGJEEDO.GHNLJPJPKCC != 0)
		{
			GHNLJPJPKCC = FAGMGGJEEDO.GHNLJPJPKCC;
		}
	}
}
