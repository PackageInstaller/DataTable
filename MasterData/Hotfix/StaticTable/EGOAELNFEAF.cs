using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EGOAELNFEAF : FNJFJGIKAEC, IMessage<EGOAELNFEAF>, IMessage, IEquatable<EGOAELNFEAF>, IDeepCloneable<EGOAELNFEAF>
{
	private static readonly MessageParser<EGOAELNFEAF> MMNJJHHIGGP = new MessageParser<EGOAELNFEAF>(() => new EGOAELNFEAF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MJKOOOBKBDP = 3;

	private JPKBLHJDOAI KCBCLDAGKAK;

	public const int MOKBLMDLIMA = 4;

	private string EFMNJEHIGBA = "";

	public const int HKLMGFIGFFM = 5;

	private string BANEPKFBPLO = "";

	public const int KMCBPCDNMMC = 6;

	private string AFLOEIOGCIH = "";

	public const int IBFFMALNJPF = 7;

	private JPKBLHJDOAI GDLGCOBKJFN;

	public const int ECKECIBJHCI = 8;

	private int BJDMHGMOCKL;

	public const int LLIMAJIIPLC = 9;

	private string FKCHCKMBNON = "";

	public const int HJIHACAOBDA = 10;

	private string NDMJDKAKHMG = "";

	public const int MGFAMDKEMNF = 11;

	private string LDJIKMLOCPL = "";

	public const int KIKFNFNMGKB = 12;

	private string JMFOEKLGFCI = "";

	public const int NMJKDAPMKHB = 13;

	private string KIFCNLJIOGG = "";

	public const int DNLNPFCHIMK = 14;

	private uint CNAMBBDAGLE;

	public const int NCLODLDNBNE = 15;

	private uint ENBNKFKOKKP;

	public const int DDHKNPDIJGD = 16;

	private string HPEHKHDHGDA = "";

	public const int HBPNGKEGNIL = 17;

	private uint GDDGLEBGFJO;

	public const int BEMFEICLLAL = 18;

	private static readonly MapField<uint, uint>.Codec AHHALKEHJCL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 146u);

	private readonly MapField<uint, uint> PPLJCPMBCJH = new MapField<uint, uint>();

	public const int HPHCAGFDMLM = 19;

	private JPKBLHJDOAI IEIJFHAAGNI;

	[DebuggerNonUserCode]
	public static MessageParser<EGOAELNFEAF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzGlobalEventShowReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI OMIBMHHMEMM
	{
		get
		{
			return KCBCLDAGKAK;
		}
		set
		{
			KCBCLDAGKAK = value;
		}
	}

	[DebuggerNonUserCode]
	public string PGDBLPKBJKN
	{
		get
		{
			return EFMNJEHIGBA;
		}
		set
		{
			EFMNJEHIGBA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CMELIHFLIJN
	{
		get
		{
			return BANEPKFBPLO;
		}
		set
		{
			BANEPKFBPLO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ADDLDDCOJCI
	{
		get
		{
			return AFLOEIOGCIH;
		}
		set
		{
			AFLOEIOGCIH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI FJLGGINHONK
	{
		get
		{
			return GDLGCOBKJFN;
		}
		set
		{
			GDLGCOBKJFN = value;
		}
	}

	[DebuggerNonUserCode]
	public int FJGEBJEBPJG
	{
		get
		{
			return BJDMHGMOCKL;
		}
		set
		{
			BJDMHGMOCKL = value;
		}
	}

	[DebuggerNonUserCode]
	public string KNHGCFCKGGE
	{
		get
		{
			return FKCHCKMBNON;
		}
		set
		{
			FKCHCKMBNON = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KHADNAJAJJM
	{
		get
		{
			return NDMJDKAKHMG;
		}
		set
		{
			NDMJDKAKHMG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HJPKHCJENDI
	{
		get
		{
			return LDJIKMLOCPL;
		}
		set
		{
			LDJIKMLOCPL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DFIBHFFIEDF
	{
		get
		{
			return JMFOEKLGFCI;
		}
		set
		{
			JMFOEKLGFCI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BBIOEHNPNDA
	{
		get
		{
			return KIFCNLJIOGG;
		}
		set
		{
			KIFCNLJIOGG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint HCOEEMKMEOC
	{
		get
		{
			return CNAMBBDAGLE;
		}
		set
		{
			CNAMBBDAGLE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PBPHKFGLCAD
	{
		get
		{
			return ENBNKFKOKKP;
		}
		set
		{
			ENBNKFKOKKP = value;
		}
	}

	[DebuggerNonUserCode]
	public string JBAENHLEDHK
	{
		get
		{
			return HPEHKHDHGDA;
		}
		set
		{
			HPEHKHDHGDA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint KHODDIJAFEI
	{
		get
		{
			return GDDGLEBGFJO;
		}
		set
		{
			GDDGLEBGFJO = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> LDBJMHDCEFP => PPLJCPMBCJH;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI PCPEHBJKNLL
	{
		get
		{
			return IEIJFHAAGNI;
		}
		set
		{
			IEIJFHAAGNI = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI CKDEHPPKOEB => OMIBMHHMEMM;

	public string GOKLNBJEHHO => PGDBLPKBJKN;

	public string GCPPJHJGABA => CMELIHFLIJN;

	public string IMMGNGANHEG => ADDLDDCOJCI;

	public JPKBLHJDOAI ABLMLBODJHA => FJLGGINHONK;

	public int LMPKNNDBFFF => FJGEBJEBPJG;

	public string BKLEIEODNOG => KNHGCFCKGGE;

	public string FMGBAFNPFBP => KHADNAJAJJM;

	public string DDGBDDHHHLO => HJPKHCJENDI;

	public string HKPFCJPBJHF => DFIBHFFIEDF;

	public string IAMENHDEMIP => BBIOEHNPNDA;

	public uint KPKBNIBCGDG => HCOEEMKMEOC;

	public uint GLMEBAIDNEG => PBPHKFGLCAD;

	public string BLECEBJLBJG => JBAENHLEDHK;

	public uint EJGBGOIIMDD => KHODDIJAFEI;

	public MapField<uint, uint> MOPIPNMLBHN => LDBJMHDCEFP;

	public JPKBLHJDOAI DPEGADOICLK => PCPEHBJKNLL;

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
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 26u:
				if (KCBCLDAGKAK == null)
				{
					KCBCLDAGKAK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KCBCLDAGKAK);
				break;
			case 34u:
				PGDBLPKBJKN = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				CMELIHFLIJN = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				ADDLDDCOJCI = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				if (GDLGCOBKJFN == null)
				{
					GDLGCOBKJFN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GDLGCOBKJFN);
				break;
			case 64u:
				FJGEBJEBPJG = NJLELAOLJLP.ReadInt32();
				break;
			case 74u:
				KNHGCFCKGGE = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				KHADNAJAJJM = NJLELAOLJLP.ReadString();
				break;
			case 90u:
				HJPKHCJENDI = NJLELAOLJLP.ReadString();
				break;
			case 98u:
				DFIBHFFIEDF = NJLELAOLJLP.ReadString();
				break;
			case 106u:
				BBIOEHNPNDA = NJLELAOLJLP.ReadString();
				break;
			case 112u:
				HCOEEMKMEOC = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				PBPHKFGLCAD = NJLELAOLJLP.ReadUInt32();
				break;
			case 130u:
				JBAENHLEDHK = NJLELAOLJLP.ReadString();
				break;
			case 136u:
				KHODDIJAFEI = NJLELAOLJLP.ReadUInt32();
				break;
			case 146u:
				PPLJCPMBCJH.AddEntriesFrom(NJLELAOLJLP, AHHALKEHJCL);
				break;
			case 154u:
				if (IEIJFHAAGNI == null)
				{
					IEIJFHAAGNI = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IEIJFHAAGNI);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(EGOAELNFEAF FAGMGGJEEDO)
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
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(OMIBMHHMEMM, FAGMGGJEEDO.OMIBMHHMEMM))
		{
			return false;
		}
		if (PGDBLPKBJKN != FAGMGGJEEDO.PGDBLPKBJKN)
		{
			return false;
		}
		if (CMELIHFLIJN != FAGMGGJEEDO.CMELIHFLIJN)
		{
			return false;
		}
		if (ADDLDDCOJCI != FAGMGGJEEDO.ADDLDDCOJCI)
		{
			return false;
		}
		if (!object.Equals(FJLGGINHONK, FAGMGGJEEDO.FJLGGINHONK))
		{
			return false;
		}
		if (FJGEBJEBPJG != FAGMGGJEEDO.FJGEBJEBPJG)
		{
			return false;
		}
		if (KNHGCFCKGGE != FAGMGGJEEDO.KNHGCFCKGGE)
		{
			return false;
		}
		if (KHADNAJAJJM != FAGMGGJEEDO.KHADNAJAJJM)
		{
			return false;
		}
		if (HJPKHCJENDI != FAGMGGJEEDO.HJPKHCJENDI)
		{
			return false;
		}
		if (DFIBHFFIEDF != FAGMGGJEEDO.DFIBHFFIEDF)
		{
			return false;
		}
		if (BBIOEHNPNDA != FAGMGGJEEDO.BBIOEHNPNDA)
		{
			return false;
		}
		if (HCOEEMKMEOC != FAGMGGJEEDO.HCOEEMKMEOC)
		{
			return false;
		}
		if (PBPHKFGLCAD != FAGMGGJEEDO.PBPHKFGLCAD)
		{
			return false;
		}
		if (JBAENHLEDHK != FAGMGGJEEDO.JBAENHLEDHK)
		{
			return false;
		}
		if (KHODDIJAFEI != FAGMGGJEEDO.KHODDIJAFEI)
		{
			return false;
		}
		if (!LDBJMHDCEFP.Equals(FAGMGGJEEDO.LDBJMHDCEFP))
		{
			return false;
		}
		if (!object.Equals(PCPEHBJKNLL, FAGMGGJEEDO.PCPEHBJKNLL))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public EGOAELNFEAF Clone()
	{
		return new EGOAELNFEAF(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EGOAELNFEAF);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (KCBCLDAGKAK != null)
		{
			num ^= OMIBMHHMEMM.GetHashCode();
		}
		if (PGDBLPKBJKN.Length != 0)
		{
			num ^= PGDBLPKBJKN.GetHashCode();
		}
		if (CMELIHFLIJN.Length != 0)
		{
			num ^= CMELIHFLIJN.GetHashCode();
		}
		if (ADDLDDCOJCI.Length != 0)
		{
			num ^= ADDLDDCOJCI.GetHashCode();
		}
		if (GDLGCOBKJFN != null)
		{
			num ^= FJLGGINHONK.GetHashCode();
		}
		if (FJGEBJEBPJG != 0)
		{
			num ^= FJGEBJEBPJG.GetHashCode();
		}
		if (KNHGCFCKGGE.Length != 0)
		{
			num ^= KNHGCFCKGGE.GetHashCode();
		}
		if (KHADNAJAJJM.Length != 0)
		{
			num ^= KHADNAJAJJM.GetHashCode();
		}
		if (HJPKHCJENDI.Length != 0)
		{
			num ^= HJPKHCJENDI.GetHashCode();
		}
		if (DFIBHFFIEDF.Length != 0)
		{
			num ^= DFIBHFFIEDF.GetHashCode();
		}
		if (BBIOEHNPNDA.Length != 0)
		{
			num ^= BBIOEHNPNDA.GetHashCode();
		}
		if (HCOEEMKMEOC != 0)
		{
			num ^= HCOEEMKMEOC.GetHashCode();
		}
		if (PBPHKFGLCAD != 0)
		{
			num ^= PBPHKFGLCAD.GetHashCode();
		}
		if (JBAENHLEDHK.Length != 0)
		{
			num ^= JBAENHLEDHK.GetHashCode();
		}
		if (KHODDIJAFEI != 0)
		{
			num ^= KHODDIJAFEI.GetHashCode();
		}
		num ^= LDBJMHDCEFP.GetHashCode();
		if (IEIJFHAAGNI != null)
		{
			num ^= PCPEHBJKNLL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (KCBCLDAGKAK != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(OMIBMHHMEMM);
		}
		if (PGDBLPKBJKN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(PGDBLPKBJKN);
		}
		if (CMELIHFLIJN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(CMELIHFLIJN);
		}
		if (ADDLDDCOJCI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(ADDLDDCOJCI);
		}
		if (GDLGCOBKJFN != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(FJLGGINHONK);
		}
		if (FJGEBJEBPJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt32(FJGEBJEBPJG);
		}
		if (KNHGCFCKGGE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(KNHGCFCKGGE);
		}
		if (KHADNAJAJJM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(KHADNAJAJJM);
		}
		if (HJPKHCJENDI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(HJPKHCJENDI);
		}
		if (DFIBHFFIEDF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteString(DFIBHFFIEDF);
		}
		if (BBIOEHNPNDA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteString(BBIOEHNPNDA);
		}
		if (HCOEEMKMEOC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(HCOEEMKMEOC);
		}
		if (PBPHKFGLCAD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(PBPHKFGLCAD);
		}
		if (JBAENHLEDHK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(130, 1);
			PIDKCNDGKEF.WriteString(JBAENHLEDHK);
		}
		if (KHODDIJAFEI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt32(KHODDIJAFEI);
		}
		PPLJCPMBCJH.WriteTo(PIDKCNDGKEF, AHHALKEHJCL);
		if (IEIJFHAAGNI != null)
		{
			PIDKCNDGKEF.WriteRawTag(154, 1);
			PIDKCNDGKEF.WriteMessage(PCPEHBJKNLL);
		}
	}

	[DebuggerNonUserCode]
	public EGOAELNFEAF(EGOAELNFEAF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		OMIBMHHMEMM = ((FAGMGGJEEDO.KCBCLDAGKAK != null) ? FAGMGGJEEDO.OMIBMHHMEMM.Clone() : null);
		EFMNJEHIGBA = FAGMGGJEEDO.EFMNJEHIGBA;
		BANEPKFBPLO = FAGMGGJEEDO.BANEPKFBPLO;
		AFLOEIOGCIH = FAGMGGJEEDO.AFLOEIOGCIH;
		FJLGGINHONK = ((FAGMGGJEEDO.GDLGCOBKJFN != null) ? FAGMGGJEEDO.FJLGGINHONK.Clone() : null);
		BJDMHGMOCKL = FAGMGGJEEDO.BJDMHGMOCKL;
		FKCHCKMBNON = FAGMGGJEEDO.FKCHCKMBNON;
		NDMJDKAKHMG = FAGMGGJEEDO.NDMJDKAKHMG;
		LDJIKMLOCPL = FAGMGGJEEDO.LDJIKMLOCPL;
		JMFOEKLGFCI = FAGMGGJEEDO.JMFOEKLGFCI;
		KIFCNLJIOGG = FAGMGGJEEDO.KIFCNLJIOGG;
		CNAMBBDAGLE = FAGMGGJEEDO.CNAMBBDAGLE;
		ENBNKFKOKKP = FAGMGGJEEDO.ENBNKFKOKKP;
		HPEHKHDHGDA = FAGMGGJEEDO.HPEHKHDHGDA;
		GDDGLEBGFJO = FAGMGGJEEDO.GDDGLEBGFJO;
		PPLJCPMBCJH = FAGMGGJEEDO.PPLJCPMBCJH.Clone();
		PCPEHBJKNLL = ((FAGMGGJEEDO.IEIJFHAAGNI != null) ? FAGMGGJEEDO.PCPEHBJKNLL.Clone() : null);
	}

	[DebuggerNonUserCode]
	public EGOAELNFEAF()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (KCBCLDAGKAK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMIBMHHMEMM);
		}
		if (PGDBLPKBJKN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PGDBLPKBJKN);
		}
		if (CMELIHFLIJN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CMELIHFLIJN);
		}
		if (ADDLDDCOJCI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ADDLDDCOJCI);
		}
		if (GDLGCOBKJFN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FJLGGINHONK);
		}
		if (FJGEBJEBPJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FJGEBJEBPJG);
		}
		if (KNHGCFCKGGE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KNHGCFCKGGE);
		}
		if (KHADNAJAJJM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KHADNAJAJJM);
		}
		if (HJPKHCJENDI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HJPKHCJENDI);
		}
		if (DFIBHFFIEDF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DFIBHFFIEDF);
		}
		if (BBIOEHNPNDA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BBIOEHNPNDA);
		}
		if (HCOEEMKMEOC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HCOEEMKMEOC);
		}
		if (PBPHKFGLCAD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PBPHKFGLCAD);
		}
		if (JBAENHLEDHK.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(JBAENHLEDHK);
		}
		if (KHODDIJAFEI != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(KHODDIJAFEI);
		}
		num += PPLJCPMBCJH.CalculateSize(AHHALKEHJCL);
		if (IEIJFHAAGNI != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PCPEHBJKNLL);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EGOAELNFEAF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.KCBCLDAGKAK != null)
		{
			if (KCBCLDAGKAK == null)
			{
				KCBCLDAGKAK = new JPKBLHJDOAI();
			}
			OMIBMHHMEMM.MergeFrom(FAGMGGJEEDO.OMIBMHHMEMM);
		}
		if (FAGMGGJEEDO.PGDBLPKBJKN.Length != 0)
		{
			PGDBLPKBJKN = FAGMGGJEEDO.PGDBLPKBJKN;
		}
		if (FAGMGGJEEDO.CMELIHFLIJN.Length != 0)
		{
			CMELIHFLIJN = FAGMGGJEEDO.CMELIHFLIJN;
		}
		if (FAGMGGJEEDO.ADDLDDCOJCI.Length != 0)
		{
			ADDLDDCOJCI = FAGMGGJEEDO.ADDLDDCOJCI;
		}
		if (FAGMGGJEEDO.GDLGCOBKJFN != null)
		{
			if (GDLGCOBKJFN == null)
			{
				GDLGCOBKJFN = new JPKBLHJDOAI();
			}
			FJLGGINHONK.MergeFrom(FAGMGGJEEDO.FJLGGINHONK);
		}
		if (FAGMGGJEEDO.FJGEBJEBPJG != 0)
		{
			FJGEBJEBPJG = FAGMGGJEEDO.FJGEBJEBPJG;
		}
		if (FAGMGGJEEDO.KNHGCFCKGGE.Length != 0)
		{
			KNHGCFCKGGE = FAGMGGJEEDO.KNHGCFCKGGE;
		}
		if (FAGMGGJEEDO.KHADNAJAJJM.Length != 0)
		{
			KHADNAJAJJM = FAGMGGJEEDO.KHADNAJAJJM;
		}
		if (FAGMGGJEEDO.HJPKHCJENDI.Length != 0)
		{
			HJPKHCJENDI = FAGMGGJEEDO.HJPKHCJENDI;
		}
		if (FAGMGGJEEDO.DFIBHFFIEDF.Length != 0)
		{
			DFIBHFFIEDF = FAGMGGJEEDO.DFIBHFFIEDF;
		}
		if (FAGMGGJEEDO.BBIOEHNPNDA.Length != 0)
		{
			BBIOEHNPNDA = FAGMGGJEEDO.BBIOEHNPNDA;
		}
		if (FAGMGGJEEDO.HCOEEMKMEOC != 0)
		{
			HCOEEMKMEOC = FAGMGGJEEDO.HCOEEMKMEOC;
		}
		if (FAGMGGJEEDO.PBPHKFGLCAD != 0)
		{
			PBPHKFGLCAD = FAGMGGJEEDO.PBPHKFGLCAD;
		}
		if (FAGMGGJEEDO.JBAENHLEDHK.Length != 0)
		{
			JBAENHLEDHK = FAGMGGJEEDO.JBAENHLEDHK;
		}
		if (FAGMGGJEEDO.KHODDIJAFEI != 0)
		{
			KHODDIJAFEI = FAGMGGJEEDO.KHODDIJAFEI;
		}
		PPLJCPMBCJH.Add(FAGMGGJEEDO.PPLJCPMBCJH);
		if (FAGMGGJEEDO.IEIJFHAAGNI != null)
		{
			if (IEIJFHAAGNI == null)
			{
				IEIJFHAAGNI = new JPKBLHJDOAI();
			}
			PCPEHBJKNLL.MergeFrom(FAGMGGJEEDO.PCPEHBJKNLL);
		}
	}
}
