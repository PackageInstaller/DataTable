using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OBBLLJMKINK : FNJFJGIKAEC, IMessage<OBBLLJMKINK>, IMessage, IEquatable<OBBLLJMKINK>, IDeepCloneable<OBBLLJMKINK>
{
	private static readonly MessageParser<OBBLLJMKINK> MMNJJHHIGGP = new MessageParser<OBBLLJMKINK>(() => new OBBLLJMKINK());

	public const int OAGMJJIGLHF = 1;

	private uint EMPOALIKOMG;

	public const int PLPHHLANONE = 2;

	private uint HHGPMCPFEOL;

	public const int EACDBMGKBFK = 3;

	private uint BCLMJELFHED;

	public const int AHHMKHEDDBB = 4;

	private JPKBLHJDOAI MKHJOKPMOGM;

	public const int CKLFIKJJEOA = 5;

	private string NKJCLOOLGNL = "";

	public const int GKCPOAANJBJ = 6;

	private string LBKPBCIJGLE = "";

	public const int EDPEPALGMDH = 7;

	private string ECJLKPFAHJP = "";

	public const int ILODPIGIPJP = 8;

	private JPKBLHJDOAI APMJGIGHIMF;

	public const int KOJCPNDCFMA = 9;

	private JPKBLHJDOAI DCINCEBFFDO;

	public const int KEMIPOHLEIO = 10;

	private string KONLIMBAGJJ = "";

	public const int CMBGPNMCGCK = 11;

	private uint NPFFFBFLNNH;

	public const int OOHHPNGMAJH = 12;

	private static readonly MapField<uint, uint>.Codec EKOFHIJHFOC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 98u);

	private readonly MapField<uint, uint> EKCPKCLHPOP = new MapField<uint, uint>();

	public const int MKCBLPAPDKH = 13;

	private static readonly MapField<uint, uint>.Codec GOMMLEBOGAB = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 106u);

	private readonly MapField<uint, uint> IBKPNBOMGFP = new MapField<uint, uint>();

	public const int ACJOIOJCNFI = 14;

	private uint OHHNPFCDMGA;

	public const int KDNDIOKOEIB = 15;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 122u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	public const int IDFJMJEDDGA = 16;

	private static readonly MapField<uint, uint>.Codec LPOHDLDFECG = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 130u);

	private readonly MapField<uint, uint> GKAGBJJJEBO = new MapField<uint, uint>();

	public const int EBPKCGOHPKD = 17;

	private uint ADIGBNCLOPB;

	public const int CPIMALPMGAM = 18;

	private uint HKOJEAGKGKL;

	public const int CBEMKJBNPLF = 19;

	private string IANMPHEAPFF = "";

	public const int CPOLOIMGMPG = 20;

	private string EBJDEIBEAGN = "";

	public const int CMOAHOELKNH = 21;

	private int NEDOCIJHHKM;

	public const int IEGBPFLNJBI = 22;

	private bool BOCONMMFDMM;

	public const int FNNMBGFJFDH = 23;

	private static readonly FieldCodec<uint> IKPPGICALJK = FieldCodec.ForUInt32(186u);

	private readonly RepeatedField<uint> ECCDAALGAEC = new RepeatedField<uint>();

	public const int PDGJKOGKPAP = 24;

	private bool BAKDLAMFFOJ;

	[DebuggerNonUserCode]
	public static MessageParser<OBBLLJMKINK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCafeBuffReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint MCECGOJNAPA
	{
		get
		{
			return EMPOALIKOMG;
		}
		set
		{
			EMPOALIKOMG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NFFKJPBFJEF
	{
		get
		{
			return HHGPMCPFEOL;
		}
		set
		{
			HHGPMCPFEOL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LLCEOEBPNEA
	{
		get
		{
			return BCLMJELFHED;
		}
		set
		{
			BCLMJELFHED = value;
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
	public string JBIEBLGOLKF
	{
		get
		{
			return NKJCLOOLGNL;
		}
		set
		{
			NKJCLOOLGNL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NFKAGGLNIBB
	{
		get
		{
			return LBKPBCIJGLE;
		}
		set
		{
			LBKPBCIJGLE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string IGIBFLHBFBE
	{
		get
		{
			return ECJLKPFAHJP;
		}
		set
		{
			ECJLKPFAHJP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI JKHLOJHBMDD
	{
		get
		{
			return APMJGIGHIMF;
		}
		set
		{
			APMJGIGHIMF = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI HLMOMMGEOHF
	{
		get
		{
			return DCINCEBFFDO;
		}
		set
		{
			DCINCEBFFDO = value;
		}
	}

	[DebuggerNonUserCode]
	public string OFOCIOIBEPP
	{
		get
		{
			return KONLIMBAGJJ;
		}
		set
		{
			KONLIMBAGJJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint JAOCCBIECPE
	{
		get
		{
			return NPFFFBFLNNH;
		}
		set
		{
			NPFFFBFLNNH = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> OCNCJAOJOKJ => EKCPKCLHPOP;

	[DebuggerNonUserCode]
	public MapField<uint, uint> DENJMOOEJNL => IBKPNBOMGFP;

	[DebuggerNonUserCode]
	public uint JINKPHMFNAN
	{
		get
		{
			return OHHNPFCDMGA;
		}
		set
		{
			OHHNPFCDMGA = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> NLDIEBOKMDP => CCBJIGCMCBH;

	[DebuggerNonUserCode]
	public MapField<uint, uint> MLAFKIBPPHM => GKAGBJJJEBO;

	[DebuggerNonUserCode]
	public uint PFINJNBFBFG
	{
		get
		{
			return ADIGBNCLOPB;
		}
		set
		{
			ADIGBNCLOPB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PAGODGHHIFK
	{
		get
		{
			return HKOJEAGKGKL;
		}
		set
		{
			HKOJEAGKGKL = value;
		}
	}

	[DebuggerNonUserCode]
	public string CHKELEJNOFL
	{
		get
		{
			return IANMPHEAPFF;
		}
		set
		{
			IANMPHEAPFF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string JEDMEBJGCDE
	{
		get
		{
			return EBJDEIBEAGN;
		}
		set
		{
			EBJDEIBEAGN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int KIGLHGIJLGF
	{
		get
		{
			return NEDOCIJHHKM;
		}
		set
		{
			NEDOCIJHHKM = value;
		}
	}

	[DebuggerNonUserCode]
	public bool FIKMIIINGOG
	{
		get
		{
			return BOCONMMFDMM;
		}
		set
		{
			BOCONMMFDMM = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> KCKBFAAOFHC => ECCDAALGAEC;

	[DebuggerNonUserCode]
	public bool LLMDKLAKGDG
	{
		get
		{
			return BAKDLAMFFOJ;
		}
		set
		{
			BAKDLAMFFOJ = value;
		}
	}

	public uint MOELFJNGPDD => MCECGOJNAPA;

	public uint NPHIFIMDPEA => NFFKJPBFJEF;

	public uint ICOKDFHIBAE => LLCEOEBPNEA;

	public JPKBLHJDOAI NMINKOKIIGE => OCOOAOBGNGM;

	public string MGIIGGGIDGL => JBIEBLGOLKF;

	public string PLBODAIFKPH => NFKAGGLNIBB;

	public string NBCGFFMKGIH => IGIBFLHBFBE;

	public JPKBLHJDOAI MFDGJNDEAPN => JKHLOJHBMDD;

	public JPKBLHJDOAI GNNLELMGPEC => HLMOMMGEOHF;

	public string MBLGFAHCJKB => OFOCIOIBEPP;

	public uint JHFEPMJBNEB => JAOCCBIECPE;

	public MapField<uint, uint> FLJLLILPOHI => OCNCJAOJOKJ;

	public MapField<uint, uint> GOHLAPNFOGC => DENJMOOEJNL;

	public uint HJIEKEMOAPE => JINKPHMFNAN;

	public MapField<uint, uint> AGIAEBKPEIM => NLDIEBOKMDP;

	public MapField<uint, uint> ECEEMOGECKN => MLAFKIBPPHM;

	public uint JCBIJCJMMHJ => PFINJNBFBFG;

	public uint JGDPFCOKAHL => PAGODGHHIFK;

	public string FBLNCJDMIBM => CHKELEJNOFL;

	public string LGENLMNBLHP => JEDMEBJGCDE;

	public int GGGKJBAJIKJ => KIGLHGIJLGF;

	public bool ABCNBFPICGG => FIKMIIINGOG;

	public RepeatedField<uint> KCOLPEGLFBH => KCKBFAAOFHC;

	public bool HBBBMJFCCPC => LLMDKLAKGDG;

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
				MCECGOJNAPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NFFKJPBFJEF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LLCEOEBPNEA = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (MKHJOKPMOGM == null)
				{
					MKHJOKPMOGM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MKHJOKPMOGM);
				break;
			case 42u:
				JBIEBLGOLKF = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				NFKAGGLNIBB = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				IGIBFLHBFBE = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				if (APMJGIGHIMF == null)
				{
					APMJGIGHIMF = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(APMJGIGHIMF);
				break;
			case 74u:
				if (DCINCEBFFDO == null)
				{
					DCINCEBFFDO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(DCINCEBFFDO);
				break;
			case 82u:
				OFOCIOIBEPP = NJLELAOLJLP.ReadString();
				break;
			case 88u:
				JAOCCBIECPE = NJLELAOLJLP.ReadUInt32();
				break;
			case 98u:
				EKCPKCLHPOP.AddEntriesFrom(NJLELAOLJLP, EKOFHIJHFOC);
				break;
			case 106u:
				IBKPNBOMGFP.AddEntriesFrom(NJLELAOLJLP, GOMMLEBOGAB);
				break;
			case 112u:
				JINKPHMFNAN = NJLELAOLJLP.ReadUInt32();
				break;
			case 122u:
				CCBJIGCMCBH.AddEntriesFrom(NJLELAOLJLP, LEGBHHEPBIF);
				break;
			case 130u:
				GKAGBJJJEBO.AddEntriesFrom(NJLELAOLJLP, LPOHDLDFECG);
				break;
			case 136u:
				PFINJNBFBFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 144u:
				PAGODGHHIFK = NJLELAOLJLP.ReadUInt32();
				break;
			case 154u:
				CHKELEJNOFL = NJLELAOLJLP.ReadString();
				break;
			case 162u:
				JEDMEBJGCDE = NJLELAOLJLP.ReadString();
				break;
			case 168u:
				KIGLHGIJLGF = NJLELAOLJLP.ReadInt32();
				break;
			case 176u:
				FIKMIIINGOG = NJLELAOLJLP.ReadBool();
				break;
			case 184u:
			case 186u:
				ECCDAALGAEC.AddEntriesFrom(NJLELAOLJLP, IKPPGICALJK);
				break;
			case 192u:
				LLMDKLAKGDG = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public OBBLLJMKINK Clone()
	{
		return new OBBLLJMKINK(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MCECGOJNAPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCECGOJNAPA);
		}
		if (NFFKJPBFJEF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NFFKJPBFJEF);
		}
		if (LLCEOEBPNEA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LLCEOEBPNEA);
		}
		if (MKHJOKPMOGM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OCOOAOBGNGM);
		}
		if (JBIEBLGOLKF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JBIEBLGOLKF);
		}
		if (NFKAGGLNIBB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NFKAGGLNIBB);
		}
		if (IGIBFLHBFBE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IGIBFLHBFBE);
		}
		if (APMJGIGHIMF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JKHLOJHBMDD);
		}
		if (DCINCEBFFDO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HLMOMMGEOHF);
		}
		if (OFOCIOIBEPP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OFOCIOIBEPP);
		}
		if (JAOCCBIECPE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JAOCCBIECPE);
		}
		num += EKCPKCLHPOP.CalculateSize(EKOFHIJHFOC);
		num += IBKPNBOMGFP.CalculateSize(GOMMLEBOGAB);
		if (JINKPHMFNAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JINKPHMFNAN);
		}
		num += CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
		num += GKAGBJJJEBO.CalculateSize(LPOHDLDFECG);
		if (PFINJNBFBFG != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(PFINJNBFBFG);
		}
		if (PAGODGHHIFK != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(PAGODGHHIFK);
		}
		if (CHKELEJNOFL.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(CHKELEJNOFL);
		}
		if (JEDMEBJGCDE.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(JEDMEBJGCDE);
		}
		if (KIGLHGIJLGF != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(KIGLHGIJLGF);
		}
		if (FIKMIIINGOG)
		{
			num += 3;
		}
		num += ECCDAALGAEC.CalculateSize(IKPPGICALJK);
		if (LLMDKLAKGDG)
		{
			num += 3;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(OBBLLJMKINK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MCECGOJNAPA != FAGMGGJEEDO.MCECGOJNAPA)
		{
			return false;
		}
		if (NFFKJPBFJEF != FAGMGGJEEDO.NFFKJPBFJEF)
		{
			return false;
		}
		if (LLCEOEBPNEA != FAGMGGJEEDO.LLCEOEBPNEA)
		{
			return false;
		}
		if (!object.Equals(OCOOAOBGNGM, FAGMGGJEEDO.OCOOAOBGNGM))
		{
			return false;
		}
		if (JBIEBLGOLKF != FAGMGGJEEDO.JBIEBLGOLKF)
		{
			return false;
		}
		if (NFKAGGLNIBB != FAGMGGJEEDO.NFKAGGLNIBB)
		{
			return false;
		}
		if (IGIBFLHBFBE != FAGMGGJEEDO.IGIBFLHBFBE)
		{
			return false;
		}
		if (!object.Equals(JKHLOJHBMDD, FAGMGGJEEDO.JKHLOJHBMDD))
		{
			return false;
		}
		if (!object.Equals(HLMOMMGEOHF, FAGMGGJEEDO.HLMOMMGEOHF))
		{
			return false;
		}
		if (OFOCIOIBEPP != FAGMGGJEEDO.OFOCIOIBEPP)
		{
			return false;
		}
		if (JAOCCBIECPE != FAGMGGJEEDO.JAOCCBIECPE)
		{
			return false;
		}
		if (!OCNCJAOJOKJ.Equals(FAGMGGJEEDO.OCNCJAOJOKJ))
		{
			return false;
		}
		if (!DENJMOOEJNL.Equals(FAGMGGJEEDO.DENJMOOEJNL))
		{
			return false;
		}
		if (JINKPHMFNAN != FAGMGGJEEDO.JINKPHMFNAN)
		{
			return false;
		}
		if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		if (!MLAFKIBPPHM.Equals(FAGMGGJEEDO.MLAFKIBPPHM))
		{
			return false;
		}
		if (PFINJNBFBFG != FAGMGGJEEDO.PFINJNBFBFG)
		{
			return false;
		}
		if (PAGODGHHIFK != FAGMGGJEEDO.PAGODGHHIFK)
		{
			return false;
		}
		if (CHKELEJNOFL != FAGMGGJEEDO.CHKELEJNOFL)
		{
			return false;
		}
		if (JEDMEBJGCDE != FAGMGGJEEDO.JEDMEBJGCDE)
		{
			return false;
		}
		if (KIGLHGIJLGF != FAGMGGJEEDO.KIGLHGIJLGF)
		{
			return false;
		}
		if (FIKMIIINGOG != FAGMGGJEEDO.FIKMIIINGOG)
		{
			return false;
		}
		if (!ECCDAALGAEC.Equals(FAGMGGJEEDO.ECCDAALGAEC))
		{
			return false;
		}
		if (LLMDKLAKGDG != FAGMGGJEEDO.LLMDKLAKGDG)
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
	public OBBLLJMKINK(OBBLLJMKINK FAGMGGJEEDO)
		: this()
	{
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
		HHGPMCPFEOL = FAGMGGJEEDO.HHGPMCPFEOL;
		BCLMJELFHED = FAGMGGJEEDO.BCLMJELFHED;
		OCOOAOBGNGM = ((FAGMGGJEEDO.MKHJOKPMOGM != null) ? FAGMGGJEEDO.OCOOAOBGNGM.Clone() : null);
		NKJCLOOLGNL = FAGMGGJEEDO.NKJCLOOLGNL;
		LBKPBCIJGLE = FAGMGGJEEDO.LBKPBCIJGLE;
		ECJLKPFAHJP = FAGMGGJEEDO.ECJLKPFAHJP;
		JKHLOJHBMDD = ((FAGMGGJEEDO.APMJGIGHIMF != null) ? FAGMGGJEEDO.JKHLOJHBMDD.Clone() : null);
		HLMOMMGEOHF = ((FAGMGGJEEDO.DCINCEBFFDO != null) ? FAGMGGJEEDO.HLMOMMGEOHF.Clone() : null);
		KONLIMBAGJJ = FAGMGGJEEDO.KONLIMBAGJJ;
		NPFFFBFLNNH = FAGMGGJEEDO.NPFFFBFLNNH;
		EKCPKCLHPOP = FAGMGGJEEDO.EKCPKCLHPOP.Clone();
		IBKPNBOMGFP = FAGMGGJEEDO.IBKPNBOMGFP.Clone();
		OHHNPFCDMGA = FAGMGGJEEDO.OHHNPFCDMGA;
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
		GKAGBJJJEBO = FAGMGGJEEDO.GKAGBJJJEBO.Clone();
		ADIGBNCLOPB = FAGMGGJEEDO.ADIGBNCLOPB;
		HKOJEAGKGKL = FAGMGGJEEDO.HKOJEAGKGKL;
		IANMPHEAPFF = FAGMGGJEEDO.IANMPHEAPFF;
		EBJDEIBEAGN = FAGMGGJEEDO.EBJDEIBEAGN;
		NEDOCIJHHKM = FAGMGGJEEDO.NEDOCIJHHKM;
		BOCONMMFDMM = FAGMGGJEEDO.BOCONMMFDMM;
		ECCDAALGAEC = FAGMGGJEEDO.ECCDAALGAEC.Clone();
		BAKDLAMFFOJ = FAGMGGJEEDO.BAKDLAMFFOJ;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OBBLLJMKINK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.MCECGOJNAPA != 0)
		{
			MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
		}
		if (FAGMGGJEEDO.NFFKJPBFJEF != 0)
		{
			NFFKJPBFJEF = FAGMGGJEEDO.NFFKJPBFJEF;
		}
		if (FAGMGGJEEDO.LLCEOEBPNEA != 0)
		{
			LLCEOEBPNEA = FAGMGGJEEDO.LLCEOEBPNEA;
		}
		if (FAGMGGJEEDO.MKHJOKPMOGM != null)
		{
			if (MKHJOKPMOGM == null)
			{
				MKHJOKPMOGM = new JPKBLHJDOAI();
			}
			OCOOAOBGNGM.MergeFrom(FAGMGGJEEDO.OCOOAOBGNGM);
		}
		if (FAGMGGJEEDO.JBIEBLGOLKF.Length != 0)
		{
			JBIEBLGOLKF = FAGMGGJEEDO.JBIEBLGOLKF;
		}
		if (FAGMGGJEEDO.NFKAGGLNIBB.Length != 0)
		{
			NFKAGGLNIBB = FAGMGGJEEDO.NFKAGGLNIBB;
		}
		if (FAGMGGJEEDO.IGIBFLHBFBE.Length != 0)
		{
			IGIBFLHBFBE = FAGMGGJEEDO.IGIBFLHBFBE;
		}
		if (FAGMGGJEEDO.APMJGIGHIMF != null)
		{
			if (APMJGIGHIMF == null)
			{
				APMJGIGHIMF = new JPKBLHJDOAI();
			}
			JKHLOJHBMDD.MergeFrom(FAGMGGJEEDO.JKHLOJHBMDD);
		}
		if (FAGMGGJEEDO.DCINCEBFFDO != null)
		{
			if (DCINCEBFFDO == null)
			{
				DCINCEBFFDO = new JPKBLHJDOAI();
			}
			HLMOMMGEOHF.MergeFrom(FAGMGGJEEDO.HLMOMMGEOHF);
		}
		if (FAGMGGJEEDO.OFOCIOIBEPP.Length != 0)
		{
			OFOCIOIBEPP = FAGMGGJEEDO.OFOCIOIBEPP;
		}
		if (FAGMGGJEEDO.JAOCCBIECPE != 0)
		{
			JAOCCBIECPE = FAGMGGJEEDO.JAOCCBIECPE;
		}
		EKCPKCLHPOP.Add(FAGMGGJEEDO.EKCPKCLHPOP);
		IBKPNBOMGFP.Add(FAGMGGJEEDO.IBKPNBOMGFP);
		if (FAGMGGJEEDO.JINKPHMFNAN != 0)
		{
			JINKPHMFNAN = FAGMGGJEEDO.JINKPHMFNAN;
		}
		CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
		GKAGBJJJEBO.Add(FAGMGGJEEDO.GKAGBJJJEBO);
		if (FAGMGGJEEDO.PFINJNBFBFG != 0)
		{
			PFINJNBFBFG = FAGMGGJEEDO.PFINJNBFBFG;
		}
		if (FAGMGGJEEDO.PAGODGHHIFK != 0)
		{
			PAGODGHHIFK = FAGMGGJEEDO.PAGODGHHIFK;
		}
		if (FAGMGGJEEDO.CHKELEJNOFL.Length != 0)
		{
			CHKELEJNOFL = FAGMGGJEEDO.CHKELEJNOFL;
		}
		if (FAGMGGJEEDO.JEDMEBJGCDE.Length != 0)
		{
			JEDMEBJGCDE = FAGMGGJEEDO.JEDMEBJGCDE;
		}
		if (FAGMGGJEEDO.KIGLHGIJLGF != 0)
		{
			KIGLHGIJLGF = FAGMGGJEEDO.KIGLHGIJLGF;
		}
		if (FAGMGGJEEDO.FIKMIIINGOG)
		{
			FIKMIIINGOG = FAGMGGJEEDO.FIKMIIINGOG;
		}
		ECCDAALGAEC.Add(FAGMGGJEEDO.ECCDAALGAEC);
		if (FAGMGGJEEDO.LLMDKLAKGDG)
		{
			LLMDKLAKGDG = FAGMGGJEEDO.LLMDKLAKGDG;
		}
	}

	[DebuggerNonUserCode]
	public OBBLLJMKINK()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OBBLLJMKINK);
	}

	public override long GetID()
	{
		return MCECGOJNAPA;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MCECGOJNAPA != 0)
		{
			num ^= MCECGOJNAPA.GetHashCode();
		}
		if (NFFKJPBFJEF != 0)
		{
			num ^= NFFKJPBFJEF.GetHashCode();
		}
		if (LLCEOEBPNEA != 0)
		{
			num ^= LLCEOEBPNEA.GetHashCode();
		}
		if (MKHJOKPMOGM != null)
		{
			num ^= OCOOAOBGNGM.GetHashCode();
		}
		if (JBIEBLGOLKF.Length != 0)
		{
			num ^= JBIEBLGOLKF.GetHashCode();
		}
		if (NFKAGGLNIBB.Length != 0)
		{
			num ^= NFKAGGLNIBB.GetHashCode();
		}
		if (IGIBFLHBFBE.Length != 0)
		{
			num ^= IGIBFLHBFBE.GetHashCode();
		}
		if (APMJGIGHIMF != null)
		{
			num ^= JKHLOJHBMDD.GetHashCode();
		}
		if (DCINCEBFFDO != null)
		{
			num ^= HLMOMMGEOHF.GetHashCode();
		}
		if (OFOCIOIBEPP.Length != 0)
		{
			num ^= OFOCIOIBEPP.GetHashCode();
		}
		if (JAOCCBIECPE != 0)
		{
			num ^= JAOCCBIECPE.GetHashCode();
		}
		num ^= OCNCJAOJOKJ.GetHashCode();
		num ^= DENJMOOEJNL.GetHashCode();
		if (JINKPHMFNAN != 0)
		{
			num ^= JINKPHMFNAN.GetHashCode();
		}
		num ^= NLDIEBOKMDP.GetHashCode();
		num ^= MLAFKIBPPHM.GetHashCode();
		if (PFINJNBFBFG != 0)
		{
			num ^= PFINJNBFBFG.GetHashCode();
		}
		if (PAGODGHHIFK != 0)
		{
			num ^= PAGODGHHIFK.GetHashCode();
		}
		if (CHKELEJNOFL.Length != 0)
		{
			num ^= CHKELEJNOFL.GetHashCode();
		}
		if (JEDMEBJGCDE.Length != 0)
		{
			num ^= JEDMEBJGCDE.GetHashCode();
		}
		if (KIGLHGIJLGF != 0)
		{
			num ^= KIGLHGIJLGF.GetHashCode();
		}
		if (FIKMIIINGOG)
		{
			num ^= FIKMIIINGOG.GetHashCode();
		}
		num ^= ECCDAALGAEC.GetHashCode();
		if (LLMDKLAKGDG)
		{
			num ^= LLMDKLAKGDG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MCECGOJNAPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MCECGOJNAPA);
		}
		if (NFFKJPBFJEF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NFFKJPBFJEF);
		}
		if (LLCEOEBPNEA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LLCEOEBPNEA);
		}
		if (MKHJOKPMOGM != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(OCOOAOBGNGM);
		}
		if (JBIEBLGOLKF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(JBIEBLGOLKF);
		}
		if (NFKAGGLNIBB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(NFKAGGLNIBB);
		}
		if (IGIBFLHBFBE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(IGIBFLHBFBE);
		}
		if (APMJGIGHIMF != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(JKHLOJHBMDD);
		}
		if (DCINCEBFFDO != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(HLMOMMGEOHF);
		}
		if (OFOCIOIBEPP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(OFOCIOIBEPP);
		}
		if (JAOCCBIECPE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(JAOCCBIECPE);
		}
		EKCPKCLHPOP.WriteTo(PIDKCNDGKEF, EKOFHIJHFOC);
		IBKPNBOMGFP.WriteTo(PIDKCNDGKEF, GOMMLEBOGAB);
		if (JINKPHMFNAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(JINKPHMFNAN);
		}
		CCBJIGCMCBH.WriteTo(PIDKCNDGKEF, LEGBHHEPBIF);
		GKAGBJJJEBO.WriteTo(PIDKCNDGKEF, LPOHDLDFECG);
		if (PFINJNBFBFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt32(PFINJNBFBFG);
		}
		if (PAGODGHHIFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteUInt32(PAGODGHHIFK);
		}
		if (CHKELEJNOFL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(154, 1);
			PIDKCNDGKEF.WriteString(CHKELEJNOFL);
		}
		if (JEDMEBJGCDE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(162, 1);
			PIDKCNDGKEF.WriteString(JEDMEBJGCDE);
		}
		if (KIGLHGIJLGF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 1);
			PIDKCNDGKEF.WriteInt32(KIGLHGIJLGF);
		}
		if (FIKMIIINGOG)
		{
			PIDKCNDGKEF.WriteRawTag(176, 1);
			PIDKCNDGKEF.WriteBool(FIKMIIINGOG);
		}
		ECCDAALGAEC.WriteTo(PIDKCNDGKEF, IKPPGICALJK);
		if (LLMDKLAKGDG)
		{
			PIDKCNDGKEF.WriteRawTag(192, 1);
			PIDKCNDGKEF.WriteBool(LLMDKLAKGDG);
		}
	}
}
