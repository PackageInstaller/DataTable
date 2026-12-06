using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JGBCBIELGPC : FNJFJGIKAEC, IMessage<JGBCBIELGPC>, IMessage, IEquatable<JGBCBIELGPC>, IDeepCloneable<JGBCBIELGPC>
{
	private static readonly MessageParser<JGBCBIELGPC> MMNJJHHIGGP = new MessageParser<JGBCBIELGPC>(() => new JGBCBIELGPC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OPMBHHNPJKE = 2;

	private JPKBLHJDOAI MBGNDOJCION;

	public const int ALCFIAHBBNP = 3;

	private JPKBLHJDOAI LPPHCOBMBLI;

	public const int IMIAMCABKCB = 4;

	private JPKBLHJDOAI BHBMOKPHJNJ;

	public const int MKCBLPAPDKH = 5;

	private uint IBKPNBOMGFP;

	public const int CKMGOBBNOAH = 6;

	private uint OEJJNBADLNK;

	public const int DCNILFMJKJN = 7;

	private JPKBLHJDOAI LBMHDAOMMEB;

	public const int MKJIBPFHPDB = 8;

	private static readonly FieldCodec<uint> IFEPHICJPKC = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> NOCNMGDNJHO = new RepeatedField<uint>();

	public const int IJPJPAMDJNE = 9;

	private uint BCKPJAIENMK;

	public const int PCJIBEKOJPF = 10;

	private static readonly FieldCodec<uint> BBOJGEMIEMB = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> BOLNBLELDGP = new RepeatedField<uint>();

	public const int HIJHMHJEAFB = 11;

	private static readonly MapField<uint, uint>.Codec MHINGDGIDOI = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 90u);

	private readonly MapField<uint, uint> OKOKJLDNOIE = new MapField<uint, uint>();

	public const int BMJFLLMIOKM = 12;

	private uint JEFMCCKAAKC;

	public const int IHILEHLCADF = 13;

	private string AALNFNGBMLP = "";

	public const int CIHEPKKAJDM = 14;

	private uint IJPKAELLJDD;

	public const int PDBJNLLMIEJ = 15;

	private string NBDLEFPNOLO = "";

	public const int GANBANEMHBJ = 16;

	private string KAEAGGNCOGH = "";

	public const int EPNPKOOPGJI = 17;

	private uint LFILBJHMHBP;

	public const int KBNEECIKDDL = 18;

	private double HMKEFPKBMMO;

	public const int ANMJFAEGOOL = 19;

	private uint MDPOIPDEOPK;

	[DebuggerNonUserCode]
	public static MessageParser<JGBCBIELGPC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI DJALINLLLHN
	{
		get
		{
			return MBGNDOJCION;
		}
		set
		{
			MBGNDOJCION = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI ONDDLKOHAGJ
	{
		get
		{
			return LPPHCOBMBLI;
		}
		set
		{
			LPPHCOBMBLI = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI BHPNNBKIKDN
	{
		get
		{
			return BHBMOKPHJNJ;
		}
		set
		{
			BHBMOKPHJNJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DENJMOOEJNL
	{
		get
		{
			return IBKPNBOMGFP;
		}
		set
		{
			IBKPNBOMGFP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MHKODMDMAPH
	{
		get
		{
			return OEJJNBADLNK;
		}
		set
		{
			OEJJNBADLNK = value;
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
	public RepeatedField<uint> BMCMHJCILHP => NOCNMGDNJHO;

	[DebuggerNonUserCode]
	public uint AGOJPOMBPDK
	{
		get
		{
			return BCKPJAIENMK;
		}
		set
		{
			BCKPJAIENMK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> GNHNCNJAGKF => BOLNBLELDGP;

	[DebuggerNonUserCode]
	public MapField<uint, uint> DKPLPIDKMGF => OKOKJLDNOIE;

	[DebuggerNonUserCode]
	public uint APKDMNOIPMM
	{
		get
		{
			return JEFMCCKAAKC;
		}
		set
		{
			JEFMCCKAAKC = value;
		}
	}

	[DebuggerNonUserCode]
	public string FKDGELDHGHP
	{
		get
		{
			return AALNFNGBMLP;
		}
		set
		{
			AALNFNGBMLP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint BBMCDCFNJII
	{
		get
		{
			return IJPKAELLJDD;
		}
		set
		{
			IJPKAELLJDD = value;
		}
	}

	[DebuggerNonUserCode]
	public string BGEBAJOHELK
	{
		get
		{
			return NBDLEFPNOLO;
		}
		set
		{
			NBDLEFPNOLO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PFAJOFHNCAM
	{
		get
		{
			return KAEAGGNCOGH;
		}
		set
		{
			KAEAGGNCOGH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint ALDGJACDKLG
	{
		get
		{
			return LFILBJHMHBP;
		}
		set
		{
			LFILBJHMHBP = value;
		}
	}

	[DebuggerNonUserCode]
	public double ENIBKGGMFDD
	{
		get
		{
			return HMKEFPKBMMO;
		}
		set
		{
			HMKEFPKBMMO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BAMJEHPGAIP
	{
		get
		{
			return MDPOIPDEOPK;
		}
		set
		{
			MDPOIPDEOPK = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI NKJEENJHGMG => DJALINLLLHN;

	public JPKBLHJDOAI KPMHCKIOANI => ONDDLKOHAGJ;

	public JPKBLHJDOAI NFOGIEGKJFN => BHPNNBKIKDN;

	public uint GOHLAPNFOGC => DENJMOOEJNL;

	public uint IKOCPECAIFO => MHKODMDMAPH;

	public JPKBLHJDOAI JNKJGPLPKNN => CBKAMNBKFLA;

	public RepeatedField<uint> CGHJOKOFMKN => BMCMHJCILHP;

	public uint CFMHCDOJPNJ => AGOJPOMBPDK;

	public RepeatedField<uint> OLPILAKGFEE => GNHNCNJAGKF;

	public MapField<uint, uint> ODCBBFDGFHP => DKPLPIDKMGF;

	public uint AALAACBPIGA => APKDMNOIPMM;

	public string CLPIBAHMDDP => FKDGELDHGHP;

	public uint ILKDJLOJNFM => BBMCDCFNJII;

	public string NBPIIGBKJGN => BGEBAJOHELK;

	public string BGHMJGAPIBN => PFAJOFHNCAM;

	public uint GFKBEMLDKHJ => ALDGJACDKLG;

	public double AJKEPHLDPAG => ENIBKGGMFDD;

	public uint KJBIJECCEMK => BAMJEHPGAIP;

	[DebuggerNonUserCode]
	public bool Equals(JGBCBIELGPC FAGMGGJEEDO)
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
		if (!object.Equals(DJALINLLLHN, FAGMGGJEEDO.DJALINLLLHN))
		{
			return false;
		}
		if (!object.Equals(ONDDLKOHAGJ, FAGMGGJEEDO.ONDDLKOHAGJ))
		{
			return false;
		}
		if (!object.Equals(BHPNNBKIKDN, FAGMGGJEEDO.BHPNNBKIKDN))
		{
			return false;
		}
		if (DENJMOOEJNL != FAGMGGJEEDO.DENJMOOEJNL)
		{
			return false;
		}
		if (MHKODMDMAPH != FAGMGGJEEDO.MHKODMDMAPH)
		{
			return false;
		}
		if (!object.Equals(CBKAMNBKFLA, FAGMGGJEEDO.CBKAMNBKFLA))
		{
			return false;
		}
		if (!NOCNMGDNJHO.Equals(FAGMGGJEEDO.NOCNMGDNJHO))
		{
			return false;
		}
		if (AGOJPOMBPDK != FAGMGGJEEDO.AGOJPOMBPDK)
		{
			return false;
		}
		if (!BOLNBLELDGP.Equals(FAGMGGJEEDO.BOLNBLELDGP))
		{
			return false;
		}
		if (!DKPLPIDKMGF.Equals(FAGMGGJEEDO.DKPLPIDKMGF))
		{
			return false;
		}
		if (APKDMNOIPMM != FAGMGGJEEDO.APKDMNOIPMM)
		{
			return false;
		}
		if (FKDGELDHGHP != FAGMGGJEEDO.FKDGELDHGHP)
		{
			return false;
		}
		if (BBMCDCFNJII != FAGMGGJEEDO.BBMCDCFNJII)
		{
			return false;
		}
		if (BGEBAJOHELK != FAGMGGJEEDO.BGEBAJOHELK)
		{
			return false;
		}
		if (PFAJOFHNCAM != FAGMGGJEEDO.PFAJOFHNCAM)
		{
			return false;
		}
		if (ALDGJACDKLG != FAGMGGJEEDO.ALDGJACDKLG)
		{
			return false;
		}
		if (ENIBKGGMFDD != FAGMGGJEEDO.ENIBKGGMFDD)
		{
			return false;
		}
		if (BAMJEHPGAIP != FAGMGGJEEDO.BAMJEHPGAIP)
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (MBGNDOJCION == null)
				{
					MBGNDOJCION = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MBGNDOJCION);
				break;
			case 26u:
				if (LPPHCOBMBLI == null)
				{
					LPPHCOBMBLI = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LPPHCOBMBLI);
				break;
			case 34u:
				if (BHBMOKPHJNJ == null)
				{
					BHBMOKPHJNJ = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BHBMOKPHJNJ);
				break;
			case 40u:
				DENJMOOEJNL = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				MHKODMDMAPH = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				if (LBMHDAOMMEB == null)
				{
					LBMHDAOMMEB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LBMHDAOMMEB);
				break;
			case 64u:
			case 66u:
				NOCNMGDNJHO.AddEntriesFrom(NJLELAOLJLP, IFEPHICJPKC);
				break;
			case 72u:
				AGOJPOMBPDK = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
			case 82u:
				BOLNBLELDGP.AddEntriesFrom(NJLELAOLJLP, BBOJGEMIEMB);
				break;
			case 90u:
				OKOKJLDNOIE.AddEntriesFrom(NJLELAOLJLP, MHINGDGIDOI);
				break;
			case 96u:
				APKDMNOIPMM = NJLELAOLJLP.ReadUInt32();
				break;
			case 106u:
				FKDGELDHGHP = NJLELAOLJLP.ReadString();
				break;
			case 112u:
				BBMCDCFNJII = NJLELAOLJLP.ReadUInt32();
				break;
			case 122u:
				BGEBAJOHELK = NJLELAOLJLP.ReadString();
				break;
			case 130u:
				PFAJOFHNCAM = NJLELAOLJLP.ReadString();
				break;
			case 136u:
				ALDGJACDKLG = NJLELAOLJLP.ReadUInt32();
				break;
			case 145u:
				ENIBKGGMFDD = NJLELAOLJLP.ReadDouble();
				break;
			case 152u:
				BAMJEHPGAIP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public JGBCBIELGPC(JGBCBIELGPC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		DJALINLLLHN = ((FAGMGGJEEDO.MBGNDOJCION != null) ? FAGMGGJEEDO.DJALINLLLHN.Clone() : null);
		ONDDLKOHAGJ = ((FAGMGGJEEDO.LPPHCOBMBLI != null) ? FAGMGGJEEDO.ONDDLKOHAGJ.Clone() : null);
		BHPNNBKIKDN = ((FAGMGGJEEDO.BHBMOKPHJNJ != null) ? FAGMGGJEEDO.BHPNNBKIKDN.Clone() : null);
		IBKPNBOMGFP = FAGMGGJEEDO.IBKPNBOMGFP;
		OEJJNBADLNK = FAGMGGJEEDO.OEJJNBADLNK;
		CBKAMNBKFLA = ((FAGMGGJEEDO.LBMHDAOMMEB != null) ? FAGMGGJEEDO.CBKAMNBKFLA.Clone() : null);
		NOCNMGDNJHO = FAGMGGJEEDO.NOCNMGDNJHO.Clone();
		BCKPJAIENMK = FAGMGGJEEDO.BCKPJAIENMK;
		BOLNBLELDGP = FAGMGGJEEDO.BOLNBLELDGP.Clone();
		OKOKJLDNOIE = FAGMGGJEEDO.OKOKJLDNOIE.Clone();
		JEFMCCKAAKC = FAGMGGJEEDO.JEFMCCKAAKC;
		AALNFNGBMLP = FAGMGGJEEDO.AALNFNGBMLP;
		IJPKAELLJDD = FAGMGGJEEDO.IJPKAELLJDD;
		NBDLEFPNOLO = FAGMGGJEEDO.NBDLEFPNOLO;
		KAEAGGNCOGH = FAGMGGJEEDO.KAEAGGNCOGH;
		LFILBJHMHBP = FAGMGGJEEDO.LFILBJHMHBP;
		HMKEFPKBMMO = FAGMGGJEEDO.HMKEFPKBMMO;
		MDPOIPDEOPK = FAGMGGJEEDO.MDPOIPDEOPK;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JGBCBIELGPC);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MBGNDOJCION != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(DJALINLLLHN);
		}
		if (LPPHCOBMBLI != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(ONDDLKOHAGJ);
		}
		if (BHBMOKPHJNJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(BHPNNBKIKDN);
		}
		if (DENJMOOEJNL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(DENJMOOEJNL);
		}
		if (MHKODMDMAPH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(MHKODMDMAPH);
		}
		if (LBMHDAOMMEB != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(CBKAMNBKFLA);
		}
		NOCNMGDNJHO.WriteTo(PIDKCNDGKEF, IFEPHICJPKC);
		if (AGOJPOMBPDK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(AGOJPOMBPDK);
		}
		BOLNBLELDGP.WriteTo(PIDKCNDGKEF, BBOJGEMIEMB);
		OKOKJLDNOIE.WriteTo(PIDKCNDGKEF, MHINGDGIDOI);
		if (APKDMNOIPMM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(APKDMNOIPMM);
		}
		if (FKDGELDHGHP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteString(FKDGELDHGHP);
		}
		if (BBMCDCFNJII != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(BBMCDCFNJII);
		}
		if (BGEBAJOHELK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteString(BGEBAJOHELK);
		}
		if (PFAJOFHNCAM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(130, 1);
			PIDKCNDGKEF.WriteString(PFAJOFHNCAM);
		}
		if (ALDGJACDKLG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt32(ALDGJACDKLG);
		}
		if (ENIBKGGMFDD != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(145, 1);
			PIDKCNDGKEF.WriteDouble(ENIBKGGMFDD);
		}
		if (BAMJEHPGAIP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteUInt32(BAMJEHPGAIP);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JGBCBIELGPC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.MBGNDOJCION != null)
		{
			if (MBGNDOJCION == null)
			{
				MBGNDOJCION = new JPKBLHJDOAI();
			}
			DJALINLLLHN.MergeFrom(FAGMGGJEEDO.DJALINLLLHN);
		}
		if (FAGMGGJEEDO.LPPHCOBMBLI != null)
		{
			if (LPPHCOBMBLI == null)
			{
				LPPHCOBMBLI = new JPKBLHJDOAI();
			}
			ONDDLKOHAGJ.MergeFrom(FAGMGGJEEDO.ONDDLKOHAGJ);
		}
		if (FAGMGGJEEDO.BHBMOKPHJNJ != null)
		{
			if (BHBMOKPHJNJ == null)
			{
				BHBMOKPHJNJ = new JPKBLHJDOAI();
			}
			BHPNNBKIKDN.MergeFrom(FAGMGGJEEDO.BHPNNBKIKDN);
		}
		if (FAGMGGJEEDO.DENJMOOEJNL != 0)
		{
			DENJMOOEJNL = FAGMGGJEEDO.DENJMOOEJNL;
		}
		if (FAGMGGJEEDO.MHKODMDMAPH != 0)
		{
			MHKODMDMAPH = FAGMGGJEEDO.MHKODMDMAPH;
		}
		if (FAGMGGJEEDO.LBMHDAOMMEB != null)
		{
			if (LBMHDAOMMEB == null)
			{
				LBMHDAOMMEB = new JPKBLHJDOAI();
			}
			CBKAMNBKFLA.MergeFrom(FAGMGGJEEDO.CBKAMNBKFLA);
		}
		NOCNMGDNJHO.Add(FAGMGGJEEDO.NOCNMGDNJHO);
		if (FAGMGGJEEDO.AGOJPOMBPDK != 0)
		{
			AGOJPOMBPDK = FAGMGGJEEDO.AGOJPOMBPDK;
		}
		BOLNBLELDGP.Add(FAGMGGJEEDO.BOLNBLELDGP);
		OKOKJLDNOIE.Add(FAGMGGJEEDO.OKOKJLDNOIE);
		if (FAGMGGJEEDO.APKDMNOIPMM != 0)
		{
			APKDMNOIPMM = FAGMGGJEEDO.APKDMNOIPMM;
		}
		if (FAGMGGJEEDO.FKDGELDHGHP.Length != 0)
		{
			FKDGELDHGHP = FAGMGGJEEDO.FKDGELDHGHP;
		}
		if (FAGMGGJEEDO.BBMCDCFNJII != 0)
		{
			BBMCDCFNJII = FAGMGGJEEDO.BBMCDCFNJII;
		}
		if (FAGMGGJEEDO.BGEBAJOHELK.Length != 0)
		{
			BGEBAJOHELK = FAGMGGJEEDO.BGEBAJOHELK;
		}
		if (FAGMGGJEEDO.PFAJOFHNCAM.Length != 0)
		{
			PFAJOFHNCAM = FAGMGGJEEDO.PFAJOFHNCAM;
		}
		if (FAGMGGJEEDO.ALDGJACDKLG != 0)
		{
			ALDGJACDKLG = FAGMGGJEEDO.ALDGJACDKLG;
		}
		if (FAGMGGJEEDO.ENIBKGGMFDD != 0.0)
		{
			ENIBKGGMFDD = FAGMGGJEEDO.ENIBKGGMFDD;
		}
		if (FAGMGGJEEDO.BAMJEHPGAIP != 0)
		{
			BAMJEHPGAIP = FAGMGGJEEDO.BAMJEHPGAIP;
		}
	}

	[DebuggerNonUserCode]
	public JGBCBIELGPC()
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
		if (MBGNDOJCION != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DJALINLLLHN);
		}
		if (LPPHCOBMBLI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ONDDLKOHAGJ);
		}
		if (BHBMOKPHJNJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BHPNNBKIKDN);
		}
		if (DENJMOOEJNL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DENJMOOEJNL);
		}
		if (MHKODMDMAPH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MHKODMDMAPH);
		}
		if (LBMHDAOMMEB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CBKAMNBKFLA);
		}
		num += NOCNMGDNJHO.CalculateSize(IFEPHICJPKC);
		if (AGOJPOMBPDK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AGOJPOMBPDK);
		}
		num += BOLNBLELDGP.CalculateSize(BBOJGEMIEMB);
		num += OKOKJLDNOIE.CalculateSize(MHINGDGIDOI);
		if (APKDMNOIPMM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(APKDMNOIPMM);
		}
		if (FKDGELDHGHP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FKDGELDHGHP);
		}
		if (BBMCDCFNJII != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BBMCDCFNJII);
		}
		if (BGEBAJOHELK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BGEBAJOHELK);
		}
		if (PFAJOFHNCAM.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(PFAJOFHNCAM);
		}
		if (ALDGJACDKLG != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(ALDGJACDKLG);
		}
		if (ENIBKGGMFDD != 0.0)
		{
			num += 10;
		}
		if (BAMJEHPGAIP != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(BAMJEHPGAIP);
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
		if (MBGNDOJCION != null)
		{
			num ^= DJALINLLLHN.GetHashCode();
		}
		if (LPPHCOBMBLI != null)
		{
			num ^= ONDDLKOHAGJ.GetHashCode();
		}
		if (BHBMOKPHJNJ != null)
		{
			num ^= BHPNNBKIKDN.GetHashCode();
		}
		if (DENJMOOEJNL != 0)
		{
			num ^= DENJMOOEJNL.GetHashCode();
		}
		if (MHKODMDMAPH != 0)
		{
			num ^= MHKODMDMAPH.GetHashCode();
		}
		if (LBMHDAOMMEB != null)
		{
			num ^= CBKAMNBKFLA.GetHashCode();
		}
		num ^= NOCNMGDNJHO.GetHashCode();
		if (AGOJPOMBPDK != 0)
		{
			num ^= AGOJPOMBPDK.GetHashCode();
		}
		num ^= BOLNBLELDGP.GetHashCode();
		num ^= DKPLPIDKMGF.GetHashCode();
		if (APKDMNOIPMM != 0)
		{
			num ^= APKDMNOIPMM.GetHashCode();
		}
		if (FKDGELDHGHP.Length != 0)
		{
			num ^= FKDGELDHGHP.GetHashCode();
		}
		if (BBMCDCFNJII != 0)
		{
			num ^= BBMCDCFNJII.GetHashCode();
		}
		if (BGEBAJOHELK.Length != 0)
		{
			num ^= BGEBAJOHELK.GetHashCode();
		}
		if (PFAJOFHNCAM.Length != 0)
		{
			num ^= PFAJOFHNCAM.GetHashCode();
		}
		if (ALDGJACDKLG != 0)
		{
			num ^= ALDGJACDKLG.GetHashCode();
		}
		if (ENIBKGGMFDD != 0.0)
		{
			num ^= ENIBKGGMFDD.GetHashCode();
		}
		if (BAMJEHPGAIP != 0)
		{
			num ^= BAMJEHPGAIP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JGBCBIELGPC Clone()
	{
		return new JGBCBIELGPC(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
