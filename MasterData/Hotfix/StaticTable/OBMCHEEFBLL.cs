using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OBMCHEEFBLL : FNJFJGIKAEC, IMessage<OBMCHEEFBLL>, IMessage, IEquatable<OBMCHEEFBLL>, IDeepCloneable<OBMCHEEFBLL>
{
	private static readonly MessageParser<OBMCHEEFBLL> MMNJJHHIGGP = new MessageParser<OBMCHEEFBLL>(() => new OBMCHEEFBLL());

	public const int MIEOHHEGMIH = 1;

	private int NAJBBPEDLOM;

	public const int AHHMKHEDDBB = 2;

	private JPKBLHJDOAI MKHJOKPMOGM;

	public const int ENKEAJJFBOI = 3;

	private string LMEHGECIPPP = "";

	public const int DCNILFMJKJN = 4;

	private JPKBLHJDOAI LBMHDAOMMEB;

	public const int ECKECIBJHCI = 5;

	private string BJDMHGMOCKL = "";

	public const int HECFLANLGNJ = 6;

	private string MKFGILOIPIM = "";

	public const int NHHODFNMDPI = 7;

	private string MOGOBOFNLAN = "";

	public const int ABABGPIFGDH = 8;

	private string CMKIOOHOBCI = "";

	public const int EBOHCBDFCEB = 9;

	private int BMMBHNMIMOH;

	public const int HFNEDOLDPOE = 10;

	private int JCJCNHJNLHA;

	public const int BPNOIPFBALI = 11;

	private int IMFNGJDFPGM;

	public const int FMGNKAJDPBA = 12;

	private int OCIPLJODEJI;

	public const int ODEAHHDGAJO = 13;

	private bool FJFFBMFHAJJ;

	public const int KIPNPFBMNBI = 14;

	private string EKHGAGHMJBF = "";

	public const int ENEPLLHODIB = 15;

	private int NBNBKLJFLCJ;

	public const int BOJNHNMADNI = 16;

	private static readonly FieldCodec<int> GEKDCENMBGA = FieldCodec.ForInt32(130u);

	private readonly RepeatedField<int> NGAHJCMMLDN = new RepeatedField<int>();

	public const int DODIFIKAOEI = 17;

	private int MCILOABDMHL;

	[DebuggerNonUserCode]
	public static MessageParser<OBMCHEEFBLL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspBuffReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI OCOOAOBGNGM
	{
		get
		{
			return MKHJOKPMOGM;
		}
		set
		{
			MKHJOKPMOGM = value;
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
	public JPKBLHJDOAI CBKAMNBKFLA
	{
		get
		{
			return LBMHDAOMMEB;
		}
		set
		{
			LBMHDAOMMEB = value;
		}
	}

	[DebuggerNonUserCode]
	public string FJGEBJEBPJG
	{
		get
		{
			return BJDMHGMOCKL;
		}
		set
		{
			BJDMHGMOCKL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HKGMKIIJJAE
	{
		get
		{
			return MKFGILOIPIM;
		}
		set
		{
			MKFGILOIPIM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KNNLEEGHJAI
	{
		get
		{
			return MOGOBOFNLAN;
		}
		set
		{
			MOGOBOFNLAN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KLKJNNBDIAH
	{
		get
		{
			return CMKIOOHOBCI;
		}
		set
		{
			CMKIOOHOBCI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int AMJKFOBFANP
	{
		get
		{
			return BMMBHNMIMOH;
		}
		set
		{
			BMMBHNMIMOH = value;
		}
	}

	[DebuggerNonUserCode]
	public int BJHCINKIEBB
	{
		get
		{
			return JCJCNHJNLHA;
		}
		set
		{
			JCJCNHJNLHA = value;
		}
	}

	[DebuggerNonUserCode]
	public int HPIHCGIDDIL
	{
		get
		{
			return IMFNGJDFPGM;
		}
		set
		{
			IMFNGJDFPGM = value;
		}
	}

	[DebuggerNonUserCode]
	public int DIODKDCNOPM
	{
		get
		{
			return OCIPLJODEJI;
		}
		set
		{
			OCIPLJODEJI = value;
		}
	}

	[DebuggerNonUserCode]
	public bool GJJNKLPFNPA
	{
		get
		{
			return FJFFBMFHAJJ;
		}
		set
		{
			FJFFBMFHAJJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string JJKJECDMNJC
	{
		get
		{
			return EKHGAGHMJBF;
		}
		set
		{
			EKHGAGHMJBF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int IIBBFIKLKGA
	{
		get
		{
			return NBNBKLJFLCJ;
		}
		set
		{
			NBNBKLJFLCJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> MEILOFPIBOO => NGAHJCMMLDN;

	[DebuggerNonUserCode]
	public int AOKPBPMMAFK
	{
		get
		{
			return MCILOABDMHL;
		}
		set
		{
			MCILOABDMHL = value;
		}
	}

	public int IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI NMINKOKIIGE => OCOOAOBGNGM;

	public string BFMLOLHOLPC => LFGKLDPELDJ;

	public JPKBLHJDOAI JNKJGPLPKNN => CBKAMNBKFLA;

	public string LMPKNNDBFFF => FJGEBJEBPJG;

	public string FNFLKLCEFGA => HKGMKIIJJAE;

	public string AKPDMDMOEBL => KNNLEEGHJAI;

	public string HIEMHOIDFKJ => KLKJNNBDIAH;

	public int NLANGODLLBN => AMJKFOBFANP;

	public int NLNIODAMACF => BJHCINKIEBB;

	public int PNENHJNNDGN => HPIHCGIDDIL;

	public int FOALNGBDNFN => DIODKDCNOPM;

	public bool MHONCDIIHLG => GJJNKLPFNPA;

	public string OBHALDKOFLJ => JJKJECDMNJC;

	public int MDKNKKPMLJG => IIBBFIKLKGA;

	public RepeatedField<int> GPMBFPDHJKH => MEILOFPIBOO;

	public int APLJLNOLBMG => AOKPBPMMAFK;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BJHIGAPDGBP);
		}
		if (MKHJOKPMOGM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OCOOAOBGNGM);
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LFGKLDPELDJ);
		}
		if (LBMHDAOMMEB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CBKAMNBKFLA);
		}
		if (FJGEBJEBPJG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FJGEBJEBPJG);
		}
		if (HKGMKIIJJAE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HKGMKIIJJAE);
		}
		if (KNNLEEGHJAI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KNNLEEGHJAI);
		}
		if (KLKJNNBDIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KLKJNNBDIAH);
		}
		if (AMJKFOBFANP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AMJKFOBFANP);
		}
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BJHCINKIEBB);
		}
		if (HPIHCGIDDIL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HPIHCGIDDIL);
		}
		if (DIODKDCNOPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DIODKDCNOPM);
		}
		if (GJJNKLPFNPA)
		{
			num += 2;
		}
		if (JJKJECDMNJC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JJKJECDMNJC);
		}
		if (IIBBFIKLKGA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IIBBFIKLKGA);
		}
		num += NGAHJCMMLDN.CalculateSize(GEKDCENMBGA);
		if (AOKPBPMMAFK != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(AOKPBPMMAFK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public OBMCHEEFBLL(OBMCHEEFBLL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OCOOAOBGNGM = ((FAGMGGJEEDO.MKHJOKPMOGM != null) ? FAGMGGJEEDO.OCOOAOBGNGM.Clone() : null);
		LMEHGECIPPP = FAGMGGJEEDO.LMEHGECIPPP;
		CBKAMNBKFLA = ((FAGMGGJEEDO.LBMHDAOMMEB != null) ? FAGMGGJEEDO.CBKAMNBKFLA.Clone() : null);
		BJDMHGMOCKL = FAGMGGJEEDO.BJDMHGMOCKL;
		MKFGILOIPIM = FAGMGGJEEDO.MKFGILOIPIM;
		MOGOBOFNLAN = FAGMGGJEEDO.MOGOBOFNLAN;
		CMKIOOHOBCI = FAGMGGJEEDO.CMKIOOHOBCI;
		BMMBHNMIMOH = FAGMGGJEEDO.BMMBHNMIMOH;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		IMFNGJDFPGM = FAGMGGJEEDO.IMFNGJDFPGM;
		OCIPLJODEJI = FAGMGGJEEDO.OCIPLJODEJI;
		FJFFBMFHAJJ = FAGMGGJEEDO.FJFFBMFHAJJ;
		EKHGAGHMJBF = FAGMGGJEEDO.EKHGAGHMJBF;
		NBNBKLJFLCJ = FAGMGGJEEDO.NBNBKLJFLCJ;
		NGAHJCMMLDN = FAGMGGJEEDO.NGAHJCMMLDN.Clone();
		MCILOABDMHL = FAGMGGJEEDO.MCILOABDMHL;
	}

	[DebuggerNonUserCode]
	public OBMCHEEFBLL()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(OBMCHEEFBLL FAGMGGJEEDO)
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
		if (!object.Equals(OCOOAOBGNGM, FAGMGGJEEDO.OCOOAOBGNGM))
		{
			return false;
		}
		if (LFGKLDPELDJ != FAGMGGJEEDO.LFGKLDPELDJ)
		{
			return false;
		}
		if (!object.Equals(CBKAMNBKFLA, FAGMGGJEEDO.CBKAMNBKFLA))
		{
			return false;
		}
		if (FJGEBJEBPJG != FAGMGGJEEDO.FJGEBJEBPJG)
		{
			return false;
		}
		if (HKGMKIIJJAE != FAGMGGJEEDO.HKGMKIIJJAE)
		{
			return false;
		}
		if (KNNLEEGHJAI != FAGMGGJEEDO.KNNLEEGHJAI)
		{
			return false;
		}
		if (KLKJNNBDIAH != FAGMGGJEEDO.KLKJNNBDIAH)
		{
			return false;
		}
		if (AMJKFOBFANP != FAGMGGJEEDO.AMJKFOBFANP)
		{
			return false;
		}
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (HPIHCGIDDIL != FAGMGGJEEDO.HPIHCGIDDIL)
		{
			return false;
		}
		if (DIODKDCNOPM != FAGMGGJEEDO.DIODKDCNOPM)
		{
			return false;
		}
		if (GJJNKLPFNPA != FAGMGGJEEDO.GJJNKLPFNPA)
		{
			return false;
		}
		if (JJKJECDMNJC != FAGMGGJEEDO.JJKJECDMNJC)
		{
			return false;
		}
		if (IIBBFIKLKGA != FAGMGGJEEDO.IIBBFIKLKGA)
		{
			return false;
		}
		if (!NGAHJCMMLDN.Equals(FAGMGGJEEDO.NGAHJCMMLDN))
		{
			return false;
		}
		if (AOKPBPMMAFK != FAGMGGJEEDO.AOKPBPMMAFK)
		{
			return false;
		}
		return true;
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
				if (MKHJOKPMOGM == null)
				{
					MKHJOKPMOGM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MKHJOKPMOGM);
				break;
			case 26u:
				LFGKLDPELDJ = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				if (LBMHDAOMMEB == null)
				{
					LBMHDAOMMEB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LBMHDAOMMEB);
				break;
			case 42u:
				FJGEBJEBPJG = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				HKGMKIIJJAE = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				KNNLEEGHJAI = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				KLKJNNBDIAH = NJLELAOLJLP.ReadString();
				break;
			case 72u:
				AMJKFOBFANP = NJLELAOLJLP.ReadInt32();
				break;
			case 80u:
				BJHCINKIEBB = NJLELAOLJLP.ReadInt32();
				break;
			case 88u:
				HPIHCGIDDIL = NJLELAOLJLP.ReadInt32();
				break;
			case 96u:
				DIODKDCNOPM = NJLELAOLJLP.ReadInt32();
				break;
			case 104u:
				GJJNKLPFNPA = NJLELAOLJLP.ReadBool();
				break;
			case 114u:
				JJKJECDMNJC = NJLELAOLJLP.ReadString();
				break;
			case 120u:
				IIBBFIKLKGA = NJLELAOLJLP.ReadInt32();
				break;
			case 128u:
			case 130u:
				NGAHJCMMLDN.AddEntriesFrom(NJLELAOLJLP, GEKDCENMBGA);
				break;
			case 136u:
				AOKPBPMMAFK = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(BJHIGAPDGBP);
		}
		if (MKHJOKPMOGM != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(OCOOAOBGNGM);
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(LFGKLDPELDJ);
		}
		if (LBMHDAOMMEB != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(CBKAMNBKFLA);
		}
		if (FJGEBJEBPJG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(FJGEBJEBPJG);
		}
		if (HKGMKIIJJAE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(HKGMKIIJJAE);
		}
		if (KNNLEEGHJAI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(KNNLEEGHJAI);
		}
		if (KLKJNNBDIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(KLKJNNBDIAH);
		}
		if (AMJKFOBFANP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteInt32(AMJKFOBFANP);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteInt32(BJHCINKIEBB);
		}
		if (HPIHCGIDDIL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteInt32(HPIHCGIDDIL);
		}
		if (DIODKDCNOPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteInt32(DIODKDCNOPM);
		}
		if (GJJNKLPFNPA)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteBool(GJJNKLPFNPA);
		}
		if (JJKJECDMNJC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteString(JJKJECDMNJC);
		}
		if (IIBBFIKLKGA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteInt32(IIBBFIKLKGA);
		}
		NGAHJCMMLDN.WriteTo(PIDKCNDGKEF, GEKDCENMBGA);
		if (AOKPBPMMAFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteInt32(AOKPBPMMAFK);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OBMCHEEFBLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.MKHJOKPMOGM != null)
		{
			if (MKHJOKPMOGM == null)
			{
				MKHJOKPMOGM = new JPKBLHJDOAI();
			}
			OCOOAOBGNGM.MergeFrom(FAGMGGJEEDO.OCOOAOBGNGM);
		}
		if (FAGMGGJEEDO.LFGKLDPELDJ.Length != 0)
		{
			LFGKLDPELDJ = FAGMGGJEEDO.LFGKLDPELDJ;
		}
		if (FAGMGGJEEDO.LBMHDAOMMEB != null)
		{
			if (LBMHDAOMMEB == null)
			{
				LBMHDAOMMEB = new JPKBLHJDOAI();
			}
			CBKAMNBKFLA.MergeFrom(FAGMGGJEEDO.CBKAMNBKFLA);
		}
		if (FAGMGGJEEDO.FJGEBJEBPJG.Length != 0)
		{
			FJGEBJEBPJG = FAGMGGJEEDO.FJGEBJEBPJG;
		}
		if (FAGMGGJEEDO.HKGMKIIJJAE.Length != 0)
		{
			HKGMKIIJJAE = FAGMGGJEEDO.HKGMKIIJJAE;
		}
		if (FAGMGGJEEDO.KNNLEEGHJAI.Length != 0)
		{
			KNNLEEGHJAI = FAGMGGJEEDO.KNNLEEGHJAI;
		}
		if (FAGMGGJEEDO.KLKJNNBDIAH.Length != 0)
		{
			KLKJNNBDIAH = FAGMGGJEEDO.KLKJNNBDIAH;
		}
		if (FAGMGGJEEDO.AMJKFOBFANP != 0)
		{
			AMJKFOBFANP = FAGMGGJEEDO.AMJKFOBFANP;
		}
		if (FAGMGGJEEDO.BJHCINKIEBB != 0)
		{
			BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
		}
		if (FAGMGGJEEDO.HPIHCGIDDIL != 0)
		{
			HPIHCGIDDIL = FAGMGGJEEDO.HPIHCGIDDIL;
		}
		if (FAGMGGJEEDO.DIODKDCNOPM != 0)
		{
			DIODKDCNOPM = FAGMGGJEEDO.DIODKDCNOPM;
		}
		if (FAGMGGJEEDO.GJJNKLPFNPA)
		{
			GJJNKLPFNPA = FAGMGGJEEDO.GJJNKLPFNPA;
		}
		if (FAGMGGJEEDO.JJKJECDMNJC.Length != 0)
		{
			JJKJECDMNJC = FAGMGGJEEDO.JJKJECDMNJC;
		}
		if (FAGMGGJEEDO.IIBBFIKLKGA != 0)
		{
			IIBBFIKLKGA = FAGMGGJEEDO.IIBBFIKLKGA;
		}
		NGAHJCMMLDN.Add(FAGMGGJEEDO.NGAHJCMMLDN);
		if (FAGMGGJEEDO.AOKPBPMMAFK != 0)
		{
			AOKPBPMMAFK = FAGMGGJEEDO.AOKPBPMMAFK;
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public OBMCHEEFBLL Clone()
	{
		return new OBMCHEEFBLL(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OBMCHEEFBLL);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MKHJOKPMOGM != null)
		{
			num ^= OCOOAOBGNGM.GetHashCode();
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (LBMHDAOMMEB != null)
		{
			num ^= CBKAMNBKFLA.GetHashCode();
		}
		if (FJGEBJEBPJG.Length != 0)
		{
			num ^= FJGEBJEBPJG.GetHashCode();
		}
		if (HKGMKIIJJAE.Length != 0)
		{
			num ^= HKGMKIIJJAE.GetHashCode();
		}
		if (KNNLEEGHJAI.Length != 0)
		{
			num ^= KNNLEEGHJAI.GetHashCode();
		}
		if (KLKJNNBDIAH.Length != 0)
		{
			num ^= KLKJNNBDIAH.GetHashCode();
		}
		if (AMJKFOBFANP != 0)
		{
			num ^= AMJKFOBFANP.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (HPIHCGIDDIL != 0)
		{
			num ^= HPIHCGIDDIL.GetHashCode();
		}
		if (DIODKDCNOPM != 0)
		{
			num ^= DIODKDCNOPM.GetHashCode();
		}
		if (GJJNKLPFNPA)
		{
			num ^= GJJNKLPFNPA.GetHashCode();
		}
		if (JJKJECDMNJC.Length != 0)
		{
			num ^= JJKJECDMNJC.GetHashCode();
		}
		if (IIBBFIKLKGA != 0)
		{
			num ^= IIBBFIKLKGA.GetHashCode();
		}
		num ^= NGAHJCMMLDN.GetHashCode();
		if (AOKPBPMMAFK != 0)
		{
			num ^= AOKPBPMMAFK.GetHashCode();
		}
		return num;
	}
}
