using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KNJIPKOPCLH : FNJFJGIKAEC, IMessage<KNJIPKOPCLH>, IMessage, IEquatable<KNJIPKOPCLH>, IDeepCloneable<KNJIPKOPCLH>
{
	private static readonly MessageParser<KNJIPKOPCLH> MMNJJHHIGGP = new MessageParser<KNJIPKOPCLH>(() => new KNJIPKOPCLH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MJKOOOBKBDP = 3;

	private JPKBLHJDOAI KCBCLDAGKAK;

	public const int MBKDANLEPDK = 4;

	private uint GCMIOPOCHGH;

	public const int AEDKMPELGIA = 5;

	private static readonly MapField<uint, string>.Codec NEENGKGOBLE = new MapField<uint, string>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForString(18u), 42u);

	private readonly MapField<uint, string> DJNNBJNLGCJ = new MapField<uint, string>();

	public const int NCGOHMDNCCD = 6;

	private uint FDEHOGOKLHK;

	public const int FKMPMOAKGOK = 7;

	private string AIDALAAEPHA = "";

	public const int HGDPAEDOMCG = 8;

	private uint NPLJLMHKGDE;

	public const int NKNKNJCDJAM = 9;

	private uint GBACDOHODGM;

	public const int IJCMNFHNIKP = 10;

	private static readonly FieldCodec<uint> NIJMLJELMAK = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> MAAOHANENIJ = new RepeatedField<uint>();

	public const int JDLDKLKNKOC = 11;

	private static readonly FieldCodec<uint> PDFILMINMLC = FieldCodec.ForUInt32(90u);

	private readonly RepeatedField<uint> JHKDLEKAJKO = new RepeatedField<uint>();

	public const int JCNLKOMMJIL = 12;

	private uint PJEKBOPKADI;

	public const int EFOBOIKGLLM = 13;

	private uint LHBIDELFHPH;

	public const int DNDDDCAGIOC = 14;

	private static readonly MapField<uint, string>.Codec KJGGBDDEFIC = new MapField<uint, string>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForString(18u), 114u);

	private readonly MapField<uint, string> AEOJMDIELGG = new MapField<uint, string>();

	public const int CPJELNMNIJO = 15;

	private uint OPJFDCBJLIM;

	public const int BHFFPDFINFG = 16;

	private string HLLPANDLHAM = "";

	public const int KDNDIOKOEIB = 17;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 138u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	public const int AIHBABIJHGI = 18;

	private uint OJBOOEDEHID;

	public const int JKDIFLCEFCE = 19;

	private uint AJCAOLCPKLJ;

	public const int EKIKEFIKCAJ = 20;

	private string GAFCECJMPLB = "";

	public const int BGKOLIOFAJK = 21;

	private string LFNJFGIMFHM = "";

	[DebuggerNonUserCode]
	public static MessageParser<KNJIPKOPCLH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyEventReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, string> FOAHKIPMAFM => DJNNBJNLGCJ;

	[DebuggerNonUserCode]
	public uint PODLLNOBDFO
	{
		get
		{
			return FDEHOGOKLHK;
		}
		set
		{
			FDEHOGOKLHK = value;
		}
	}

	[DebuggerNonUserCode]
	public string AHBBOMKCGHD
	{
		get
		{
			return AIDALAAEPHA;
		}
		set
		{
			AIDALAAEPHA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint OIHOGHDOJED
	{
		get
		{
			return NPLJLMHKGDE;
		}
		set
		{
			NPLJLMHKGDE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint COAJIAIFHLN
	{
		get
		{
			return GBACDOHODGM;
		}
		set
		{
			GBACDOHODGM = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> AFALBEJNOGK => MAAOHANENIJ;

	[DebuggerNonUserCode]
	public RepeatedField<uint> CCOJLPCHDJC => JHKDLEKAJKO;

	[DebuggerNonUserCode]
	public uint IFMOHDAGFMB
	{
		get
		{
			return PJEKBOPKADI;
		}
		set
		{
			PJEKBOPKADI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JEIFPPJHEAJ
	{
		get
		{
			return LHBIDELFHPH;
		}
		set
		{
			LHBIDELFHPH = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, string> BBPEPFNDIOL => AEOJMDIELGG;

	[DebuggerNonUserCode]
	public uint KDEACEMFMON
	{
		get
		{
			return OPJFDCBJLIM;
		}
		set
		{
			OPJFDCBJLIM = value;
		}
	}

	[DebuggerNonUserCode]
	public string JAOAMCDNAIL
	{
		get
		{
			return HLLPANDLHAM;
		}
		set
		{
			HLLPANDLHAM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> NLDIEBOKMDP => CCBJIGCMCBH;

	[DebuggerNonUserCode]
	public uint AEBDDLBFONN
	{
		get
		{
			return OJBOOEDEHID;
		}
		set
		{
			OJBOOEDEHID = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BDFOCHGIHLA
	{
		get
		{
			return AJCAOLCPKLJ;
		}
		set
		{
			AJCAOLCPKLJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NHOIFJNFBBJ
	{
		get
		{
			return GAFCECJMPLB;
		}
		set
		{
			GAFCECJMPLB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MBBACMGANGM
	{
		get
		{
			return LFNJFGIMFHM;
		}
		set
		{
			LFNJFGIMFHM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI CKDEHPPKOEB => OMIBMHHMEMM;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public MapField<uint, string> NJDNNCLCLDD => FOAHKIPMAFM;

	public uint GFLDLDLIEAC => PODLLNOBDFO;

	public string DCPECHAKPMJ => AHBBOMKCGHD;

	public uint HKBKMKOIBMD => OIHOGHDOJED;

	public uint IAIFFMAPALJ => COAJIAIFHLN;

	public RepeatedField<uint> AHIMLLJCLLP => AFALBEJNOGK;

	public RepeatedField<uint> LKLPMOHMOJM => CCOJLPCHDJC;

	public uint NACIJHEKJAI => IFMOHDAGFMB;

	public uint EFLFNPABKLO => JEIFPPJHEAJ;

	public MapField<uint, string> PKFIMJNICLE => BBPEPFNDIOL;

	public uint FMJDDADHLNF => KDEACEMFMON;

	public string GFHDLEHMLMC => JAOAMCDNAIL;

	public MapField<uint, uint> AGIAEBKPEIM => NLDIEBOKMDP;

	public uint DHAEMBMDPFP => AEBDDLBFONN;

	public uint FDDMBOMMIPI => BDFOCHGIHLA;

	public string CIFGCLAPDHI => NHOIFJNFBBJ;

	public string LLKOLAIIBDB => MBBACMGANGM;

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
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		DJNNBJNLGCJ.WriteTo(PIDKCNDGKEF, NEENGKGOBLE);
		if (PODLLNOBDFO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(PODLLNOBDFO);
		}
		if (AHBBOMKCGHD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(AHBBOMKCGHD);
		}
		if (OIHOGHDOJED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(OIHOGHDOJED);
		}
		if (COAJIAIFHLN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(COAJIAIFHLN);
		}
		MAAOHANENIJ.WriteTo(PIDKCNDGKEF, NIJMLJELMAK);
		JHKDLEKAJKO.WriteTo(PIDKCNDGKEF, PDFILMINMLC);
		if (IFMOHDAGFMB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(IFMOHDAGFMB);
		}
		if (JEIFPPJHEAJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(JEIFPPJHEAJ);
		}
		AEOJMDIELGG.WriteTo(PIDKCNDGKEF, KJGGBDDEFIC);
		if (KDEACEMFMON != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(KDEACEMFMON);
		}
		if (JAOAMCDNAIL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(130, 1);
			PIDKCNDGKEF.WriteString(JAOAMCDNAIL);
		}
		CCBJIGCMCBH.WriteTo(PIDKCNDGKEF, LEGBHHEPBIF);
		if (AEBDDLBFONN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteUInt32(AEBDDLBFONN);
		}
		if (BDFOCHGIHLA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteUInt32(BDFOCHGIHLA);
		}
		if (NHOIFJNFBBJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(162, 1);
			PIDKCNDGKEF.WriteString(NHOIFJNFBBJ);
		}
		if (MBBACMGANGM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(170, 1);
			PIDKCNDGKEF.WriteString(MBBACMGANGM);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(KNJIPKOPCLH FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!FOAHKIPMAFM.Equals(FAGMGGJEEDO.FOAHKIPMAFM))
		{
			return false;
		}
		if (PODLLNOBDFO != FAGMGGJEEDO.PODLLNOBDFO)
		{
			return false;
		}
		if (AHBBOMKCGHD != FAGMGGJEEDO.AHBBOMKCGHD)
		{
			return false;
		}
		if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
		{
			return false;
		}
		if (COAJIAIFHLN != FAGMGGJEEDO.COAJIAIFHLN)
		{
			return false;
		}
		if (!MAAOHANENIJ.Equals(FAGMGGJEEDO.MAAOHANENIJ))
		{
			return false;
		}
		if (!JHKDLEKAJKO.Equals(FAGMGGJEEDO.JHKDLEKAJKO))
		{
			return false;
		}
		if (IFMOHDAGFMB != FAGMGGJEEDO.IFMOHDAGFMB)
		{
			return false;
		}
		if (JEIFPPJHEAJ != FAGMGGJEEDO.JEIFPPJHEAJ)
		{
			return false;
		}
		if (!BBPEPFNDIOL.Equals(FAGMGGJEEDO.BBPEPFNDIOL))
		{
			return false;
		}
		if (KDEACEMFMON != FAGMGGJEEDO.KDEACEMFMON)
		{
			return false;
		}
		if (JAOAMCDNAIL != FAGMGGJEEDO.JAOAMCDNAIL)
		{
			return false;
		}
		if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		if (AEBDDLBFONN != FAGMGGJEEDO.AEBDDLBFONN)
		{
			return false;
		}
		if (BDFOCHGIHLA != FAGMGGJEEDO.BDFOCHGIHLA)
		{
			return false;
		}
		if (NHOIFJNFBBJ != FAGMGGJEEDO.NHOIFJNFBBJ)
		{
			return false;
		}
		if (MBBACMGANGM != FAGMGGJEEDO.MBBACMGANGM)
		{
			return false;
		}
		return true;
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
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		num += DJNNBJNLGCJ.CalculateSize(NEENGKGOBLE);
		if (PODLLNOBDFO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PODLLNOBDFO);
		}
		if (AHBBOMKCGHD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AHBBOMKCGHD);
		}
		if (OIHOGHDOJED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIHOGHDOJED);
		}
		if (COAJIAIFHLN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(COAJIAIFHLN);
		}
		num += MAAOHANENIJ.CalculateSize(NIJMLJELMAK);
		num += JHKDLEKAJKO.CalculateSize(PDFILMINMLC);
		if (IFMOHDAGFMB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IFMOHDAGFMB);
		}
		if (JEIFPPJHEAJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JEIFPPJHEAJ);
		}
		num += AEOJMDIELGG.CalculateSize(KJGGBDDEFIC);
		if (KDEACEMFMON != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KDEACEMFMON);
		}
		if (JAOAMCDNAIL.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(JAOAMCDNAIL);
		}
		num += CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
		if (AEBDDLBFONN != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(AEBDDLBFONN);
		}
		if (BDFOCHGIHLA != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(BDFOCHGIHLA);
		}
		if (NHOIFJNFBBJ.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NHOIFJNFBBJ);
		}
		if (MBBACMGANGM.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(MBBACMGANGM);
		}
		return num;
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
			case 32u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				DJNNBJNLGCJ.AddEntriesFrom(NJLELAOLJLP, NEENGKGOBLE);
				break;
			case 48u:
				PODLLNOBDFO = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				AHBBOMKCGHD = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				OIHOGHDOJED = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				COAJIAIFHLN = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
			case 82u:
				MAAOHANENIJ.AddEntriesFrom(NJLELAOLJLP, NIJMLJELMAK);
				break;
			case 88u:
			case 90u:
				JHKDLEKAJKO.AddEntriesFrom(NJLELAOLJLP, PDFILMINMLC);
				break;
			case 96u:
				IFMOHDAGFMB = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				JEIFPPJHEAJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 114u:
				AEOJMDIELGG.AddEntriesFrom(NJLELAOLJLP, KJGGBDDEFIC);
				break;
			case 120u:
				KDEACEMFMON = NJLELAOLJLP.ReadUInt32();
				break;
			case 130u:
				JAOAMCDNAIL = NJLELAOLJLP.ReadString();
				break;
			case 138u:
				CCBJIGCMCBH.AddEntriesFrom(NJLELAOLJLP, LEGBHHEPBIF);
				break;
			case 144u:
				AEBDDLBFONN = NJLELAOLJLP.ReadUInt32();
				break;
			case 152u:
				BDFOCHGIHLA = NJLELAOLJLP.ReadUInt32();
				break;
			case 162u:
				NHOIFJNFBBJ = NJLELAOLJLP.ReadString();
				break;
			case 170u:
				MBBACMGANGM = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public KNJIPKOPCLH(KNJIPKOPCLH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		OMIBMHHMEMM = ((FAGMGGJEEDO.KCBCLDAGKAK != null) ? FAGMGGJEEDO.OMIBMHHMEMM.Clone() : null);
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		DJNNBJNLGCJ = FAGMGGJEEDO.DJNNBJNLGCJ.Clone();
		FDEHOGOKLHK = FAGMGGJEEDO.FDEHOGOKLHK;
		AIDALAAEPHA = FAGMGGJEEDO.AIDALAAEPHA;
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
		GBACDOHODGM = FAGMGGJEEDO.GBACDOHODGM;
		MAAOHANENIJ = FAGMGGJEEDO.MAAOHANENIJ.Clone();
		JHKDLEKAJKO = FAGMGGJEEDO.JHKDLEKAJKO.Clone();
		PJEKBOPKADI = FAGMGGJEEDO.PJEKBOPKADI;
		LHBIDELFHPH = FAGMGGJEEDO.LHBIDELFHPH;
		AEOJMDIELGG = FAGMGGJEEDO.AEOJMDIELGG.Clone();
		OPJFDCBJLIM = FAGMGGJEEDO.OPJFDCBJLIM;
		HLLPANDLHAM = FAGMGGJEEDO.HLLPANDLHAM;
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
		OJBOOEDEHID = FAGMGGJEEDO.OJBOOEDEHID;
		AJCAOLCPKLJ = FAGMGGJEEDO.AJCAOLCPKLJ;
		GAFCECJMPLB = FAGMGGJEEDO.GAFCECJMPLB;
		LFNJFGIMFHM = FAGMGGJEEDO.LFNJFGIMFHM;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KNJIPKOPCLH FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		DJNNBJNLGCJ.Add(FAGMGGJEEDO.DJNNBJNLGCJ);
		if (FAGMGGJEEDO.PODLLNOBDFO != 0)
		{
			PODLLNOBDFO = FAGMGGJEEDO.PODLLNOBDFO;
		}
		if (FAGMGGJEEDO.AHBBOMKCGHD.Length != 0)
		{
			AHBBOMKCGHD = FAGMGGJEEDO.AHBBOMKCGHD;
		}
		if (FAGMGGJEEDO.OIHOGHDOJED != 0)
		{
			OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
		}
		if (FAGMGGJEEDO.COAJIAIFHLN != 0)
		{
			COAJIAIFHLN = FAGMGGJEEDO.COAJIAIFHLN;
		}
		MAAOHANENIJ.Add(FAGMGGJEEDO.MAAOHANENIJ);
		JHKDLEKAJKO.Add(FAGMGGJEEDO.JHKDLEKAJKO);
		if (FAGMGGJEEDO.IFMOHDAGFMB != 0)
		{
			IFMOHDAGFMB = FAGMGGJEEDO.IFMOHDAGFMB;
		}
		if (FAGMGGJEEDO.JEIFPPJHEAJ != 0)
		{
			JEIFPPJHEAJ = FAGMGGJEEDO.JEIFPPJHEAJ;
		}
		AEOJMDIELGG.Add(FAGMGGJEEDO.AEOJMDIELGG);
		if (FAGMGGJEEDO.KDEACEMFMON != 0)
		{
			KDEACEMFMON = FAGMGGJEEDO.KDEACEMFMON;
		}
		if (FAGMGGJEEDO.JAOAMCDNAIL.Length != 0)
		{
			JAOAMCDNAIL = FAGMGGJEEDO.JAOAMCDNAIL;
		}
		CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
		if (FAGMGGJEEDO.AEBDDLBFONN != 0)
		{
			AEBDDLBFONN = FAGMGGJEEDO.AEBDDLBFONN;
		}
		if (FAGMGGJEEDO.BDFOCHGIHLA != 0)
		{
			BDFOCHGIHLA = FAGMGGJEEDO.BDFOCHGIHLA;
		}
		if (FAGMGGJEEDO.NHOIFJNFBBJ.Length != 0)
		{
			NHOIFJNFBBJ = FAGMGGJEEDO.NHOIFJNFBBJ;
		}
		if (FAGMGGJEEDO.MBBACMGANGM.Length != 0)
		{
			MBBACMGANGM = FAGMGGJEEDO.MBBACMGANGM;
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KNJIPKOPCLH);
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
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		num ^= FOAHKIPMAFM.GetHashCode();
		if (PODLLNOBDFO != 0)
		{
			num ^= PODLLNOBDFO.GetHashCode();
		}
		if (AHBBOMKCGHD.Length != 0)
		{
			num ^= AHBBOMKCGHD.GetHashCode();
		}
		if (OIHOGHDOJED != 0)
		{
			num ^= OIHOGHDOJED.GetHashCode();
		}
		if (COAJIAIFHLN != 0)
		{
			num ^= COAJIAIFHLN.GetHashCode();
		}
		num ^= MAAOHANENIJ.GetHashCode();
		num ^= JHKDLEKAJKO.GetHashCode();
		if (IFMOHDAGFMB != 0)
		{
			num ^= IFMOHDAGFMB.GetHashCode();
		}
		if (JEIFPPJHEAJ != 0)
		{
			num ^= JEIFPPJHEAJ.GetHashCode();
		}
		num ^= BBPEPFNDIOL.GetHashCode();
		if (KDEACEMFMON != 0)
		{
			num ^= KDEACEMFMON.GetHashCode();
		}
		if (JAOAMCDNAIL.Length != 0)
		{
			num ^= JAOAMCDNAIL.GetHashCode();
		}
		num ^= NLDIEBOKMDP.GetHashCode();
		if (AEBDDLBFONN != 0)
		{
			num ^= AEBDDLBFONN.GetHashCode();
		}
		if (BDFOCHGIHLA != 0)
		{
			num ^= BDFOCHGIHLA.GetHashCode();
		}
		if (NHOIFJNFBBJ.Length != 0)
		{
			num ^= NHOIFJNFBBJ.GetHashCode();
		}
		if (MBBACMGANGM.Length != 0)
		{
			num ^= MBBACMGANGM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KNJIPKOPCLH()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KNJIPKOPCLH Clone()
	{
		return new KNJIPKOPCLH(this);
	}
}
