using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CMEANPILAEG : FNJFJGIKAEC, IMessage<CMEANPILAEG>, IMessage, IEquatable<CMEANPILAEG>, IDeepCloneable<CMEANPILAEG>
{
	private static readonly MessageParser<CMEANPILAEG> MMNJJHHIGGP = new MessageParser<CMEANPILAEG>(() => new CMEANPILAEG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int FPHOAPANIHC = 3;

	private string POPDACDONAC = "";

	public const int IKOIEAPBBJO = 4;

	private static readonly FieldCodec<uint> LGAPIOFDPCP = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> PEAMCNEMEDL = new RepeatedField<uint>();

	public const int JHNKLJCIBBI = 5;

	private uint FPPOLIOJBFH;

	public const int KHJLDEGMBPK = 6;

	private uint NONADLJIBJH;

	public const int HGDPAEDOMCG = 7;

	private uint NPLJLMHKGDE;

	public const int HCCMBNHFMLI = 8;

	private uint LHGILCPKGPN;

	public const int AHBCGFIACOH = 9;

	private uint BABMLMDCHCI;

	public const int GODLMENMLCK = 10;

	private uint KPGEDAKENPM;

	public const int KKJHBHBHHGC = 11;

	private static readonly FieldCodec<uint> OEMABPHKMMH = FieldCodec.ForUInt32(90u);

	private readonly RepeatedField<uint> EJANLFAKBLK = new RepeatedField<uint>();

	public const int MCMFOMBJKDH = 12;

	private JPKBLHJDOAI KAPNGEJAODI;

	public const int OJNGFGHCFHC = 13;

	private uint NKDLKDEFKKK;

	public const int ELOLOKPEBKA = 14;

	private uint LCLMLLHFLJO;

	public const int MCCEJDMEAPC = 15;

	private bool KCMIIMKAOKP;

	public const int IIJMBGNPHII = 16;

	private uint BMMCIJCFBGK;

	public const int DAPEFGPHENL = 17;

	private uint CNHGDMPNHAH;

	public const int CFBLGCDABAI = 18;

	private uint CAEDJAPECKG;

	public const int EHNCAIJKPMH = 19;

	private static readonly MapField<uint, bool>.Codec JPFFIECGMOC = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForBool(16u), 154u);

	private readonly MapField<uint, bool> AHMFBGJJFJB = new MapField<uint, bool>();

	public const int HBGOFNHFGNK = 20;

	private string IJLNFFBALJC = "";

	public const int KNFJMOLBFFO = 21;

	private string IFHPLJFHLIK = "";

	public const int DEGALDKEEGE = 22;

	private bool IKAOOBOLFDN;

	public const int JNDHOMBAGLD = 23;

	private static readonly MapField<uint, uint>.Codec FOECEOAPIKC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 186u);

	private readonly MapField<uint, uint> AJIILLGGBDP = new MapField<uint, uint>();

	public const int BMPCFAFCIPP = 24;

	private JHCFGJPMEPJ PAJMLONJOMM;

	public const int LBDDLOCKFBK = 25;

	private uint GMBHCHDPMAA;

	public const int EJANKIAGLGK = 26;

	private bool HADFIOJKMBN;

	public const int CNPCBJIGCOO = 27;

	private bool DKFPBKIFJIJ;

	[DebuggerNonUserCode]
	public static MessageParser<CMEANPILAEG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsItemReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string EIJHCFIFEOE
	{
		get
		{
			return POPDACDONAC;
		}
		set
		{
			POPDACDONAC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> HONOMMFKEIP => PEAMCNEMEDL;

	[DebuggerNonUserCode]
	public uint GFEMJCHPHMD
	{
		get
		{
			return FPPOLIOJBFH;
		}
		set
		{
			FPPOLIOJBFH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IEHIOEDNFAH
	{
		get
		{
			return NONADLJIBJH;
		}
		set
		{
			NONADLJIBJH = value;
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
	public uint PAINNKKNMLC
	{
		get
		{
			return LHGILCPKGPN;
		}
		set
		{
			LHGILCPKGPN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CHHIFEHHAJM
	{
		get
		{
			return BABMLMDCHCI;
		}
		set
		{
			BABMLMDCHCI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EJCFNCOGHOE
	{
		get
		{
			return KPGEDAKENPM;
		}
		set
		{
			KPGEDAKENPM = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OBMPCABEPHF => EJANLFAKBLK;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI ECKHLPHGMAA
	{
		get
		{
			return KAPNGEJAODI;
		}
		set
		{
			KAPNGEJAODI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GFEEDLACBNG
	{
		get
		{
			return NKDLKDEFKKK;
		}
		set
		{
			NKDLKDEFKKK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NGMKDKFFFFL
	{
		get
		{
			return LCLMLLHFLJO;
		}
		set
		{
			LCLMLLHFLJO = value;
		}
	}

	[DebuggerNonUserCode]
	public bool GAFOOCCLNFN
	{
		get
		{
			return KCMIIMKAOKP;
		}
		set
		{
			KCMIIMKAOKP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KEPEHMDCEGK
	{
		get
		{
			return BMMCIJCFBGK;
		}
		set
		{
			BMMCIJCFBGK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GJFCJGGJDFM
	{
		get
		{
			return CNHGDMPNHAH;
		}
		set
		{
			CNHGDMPNHAH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JACFADPMKKI
	{
		get
		{
			return CAEDJAPECKG;
		}
		set
		{
			CAEDJAPECKG = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, bool> CJBCNJBNFDK => AHMFBGJJFJB;

	[DebuggerNonUserCode]
	public string GPCAEFFCAME
	{
		get
		{
			return IJLNFFBALJC;
		}
		set
		{
			IJLNFFBALJC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BNOGOKGIOHE
	{
		get
		{
			return IFHPLJFHLIK;
		}
		set
		{
			IFHPLJFHLIK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool JJCIMPDFNFE
	{
		get
		{
			return IKAOOBOLFDN;
		}
		set
		{
			IKAOOBOLFDN = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> LAJHHKPGHPA => AJIILLGGBDP;

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ KPBJICKPPDG
	{
		get
		{
			return PAJMLONJOMM;
		}
		set
		{
			PAJMLONJOMM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HCBFCOPEHMO
	{
		get
		{
			return GMBHCHDPMAA;
		}
		set
		{
			GMBHCHDPMAA = value;
		}
	}

	[DebuggerNonUserCode]
	public bool CMPJIIJEFNO
	{
		get
		{
			return HADFIOJKMBN;
		}
		set
		{
			HADFIOJKMBN = value;
		}
	}

	[DebuggerNonUserCode]
	public bool PMPANFMHDDL
	{
		get
		{
			return DKFPBKIFJIJ;
		}
		set
		{
			DKFPBKIFJIJ = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public string BGHNGDJOPPC => EIJHCFIFEOE;

	public RepeatedField<uint> EFNJADEDNBJ => HONOMMFKEIP;

	public uint EMEGDAPLNAB => GFEMJCHPHMD;

	public uint HDLBLNMJEIF => IEHIOEDNFAH;

	public uint HKBKMKOIBMD => OIHOGHDOJED;

	public uint PCAKHJKCGCO => PAINNKKNMLC;

	public uint NBCBPAOLOCN => CHHIFEHHAJM;

	public uint PLALBEBNGFE => EJCFNCOGHOE;

	public RepeatedField<uint> LCHEENAAGGA => OBMPCABEPHF;

	public JPKBLHJDOAI HOJMLABDBDM => ECKHLPHGMAA;

	public uint HAOMBHFKDHJ => GFEEDLACBNG;

	public uint FMPMLNBDDHF => NGMKDKFFFFL;

	public bool CKMCNGOPMJK => GAFOOCCLNFN;

	public uint KKEHAMGEPHN => KEPEHMDCEGK;

	public uint GKAOIJPACNM => GJFCJGGJDFM;

	public uint JFICBJBHEIC => JACFADPMKKI;

	public MapField<uint, bool> IDPIHDPFGMB => CJBCNJBNFDK;

	public string HJANMMINPGN => GPCAEFFCAME;

	public string GGKCAEGLMLJ => BNOGOKGIOHE;

	public bool MMFIMBBNDAA => JJCIMPDFNFE;

	public MapField<uint, uint> ENNOHNJOANH => LAJHHKPGHPA;

	public JHCFGJPMEPJ CODDAFDAKIJ => KPBJICKPPDG;

	public uint DPDFPPMKGNP => HCBFCOPEHMO;

	public bool PDNENBEEDAC => CMPJIIJEFNO;

	public bool HAGLEMFLOIA => PMPANFMHDDL;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (EIJHCFIFEOE.Length != 0)
		{
			num ^= EIJHCFIFEOE.GetHashCode();
		}
		num ^= PEAMCNEMEDL.GetHashCode();
		if (GFEMJCHPHMD != 0)
		{
			num ^= GFEMJCHPHMD.GetHashCode();
		}
		if (IEHIOEDNFAH != 0)
		{
			num ^= IEHIOEDNFAH.GetHashCode();
		}
		if (OIHOGHDOJED != 0)
		{
			num ^= OIHOGHDOJED.GetHashCode();
		}
		if (PAINNKKNMLC != 0)
		{
			num ^= PAINNKKNMLC.GetHashCode();
		}
		if (CHHIFEHHAJM != 0)
		{
			num ^= CHHIFEHHAJM.GetHashCode();
		}
		if (EJCFNCOGHOE != 0)
		{
			num ^= EJCFNCOGHOE.GetHashCode();
		}
		num ^= EJANLFAKBLK.GetHashCode();
		if (KAPNGEJAODI != null)
		{
			num ^= ECKHLPHGMAA.GetHashCode();
		}
		if (GFEEDLACBNG != 0)
		{
			num ^= GFEEDLACBNG.GetHashCode();
		}
		if (NGMKDKFFFFL != 0)
		{
			num ^= NGMKDKFFFFL.GetHashCode();
		}
		if (GAFOOCCLNFN)
		{
			num ^= GAFOOCCLNFN.GetHashCode();
		}
		if (KEPEHMDCEGK != 0)
		{
			num ^= KEPEHMDCEGK.GetHashCode();
		}
		if (GJFCJGGJDFM != 0)
		{
			num ^= GJFCJGGJDFM.GetHashCode();
		}
		if (JACFADPMKKI != 0)
		{
			num ^= JACFADPMKKI.GetHashCode();
		}
		num ^= CJBCNJBNFDK.GetHashCode();
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (BNOGOKGIOHE.Length != 0)
		{
			num ^= BNOGOKGIOHE.GetHashCode();
		}
		if (JJCIMPDFNFE)
		{
			num ^= JJCIMPDFNFE.GetHashCode();
		}
		num ^= LAJHHKPGHPA.GetHashCode();
		if (PAJMLONJOMM != null)
		{
			num ^= KPBJICKPPDG.GetHashCode();
		}
		if (HCBFCOPEHMO != 0)
		{
			num ^= HCBFCOPEHMO.GetHashCode();
		}
		if (CMPJIIJEFNO)
		{
			num ^= CMPJIIJEFNO.GetHashCode();
		}
		if (PMPANFMHDDL)
		{
			num ^= PMPANFMHDDL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CMEANPILAEG);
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
			case 16u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				EIJHCFIFEOE = NJLELAOLJLP.ReadString();
				break;
			case 32u:
			case 34u:
				PEAMCNEMEDL.AddEntriesFrom(NJLELAOLJLP, LGAPIOFDPCP);
				break;
			case 40u:
				GFEMJCHPHMD = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				IEHIOEDNFAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				OIHOGHDOJED = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				PAINNKKNMLC = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				CHHIFEHHAJM = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				EJCFNCOGHOE = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
			case 90u:
				EJANLFAKBLK.AddEntriesFrom(NJLELAOLJLP, OEMABPHKMMH);
				break;
			case 98u:
				if (KAPNGEJAODI == null)
				{
					KAPNGEJAODI = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KAPNGEJAODI);
				break;
			case 104u:
				GFEEDLACBNG = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				NGMKDKFFFFL = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				GAFOOCCLNFN = NJLELAOLJLP.ReadBool();
				break;
			case 128u:
				KEPEHMDCEGK = NJLELAOLJLP.ReadUInt32();
				break;
			case 136u:
				GJFCJGGJDFM = NJLELAOLJLP.ReadUInt32();
				break;
			case 144u:
				JACFADPMKKI = NJLELAOLJLP.ReadUInt32();
				break;
			case 154u:
				AHMFBGJJFJB.AddEntriesFrom(NJLELAOLJLP, JPFFIECGMOC);
				break;
			case 162u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 170u:
				BNOGOKGIOHE = NJLELAOLJLP.ReadString();
				break;
			case 176u:
				JJCIMPDFNFE = NJLELAOLJLP.ReadBool();
				break;
			case 186u:
				AJIILLGGBDP.AddEntriesFrom(NJLELAOLJLP, FOECEOAPIKC);
				break;
			case 194u:
				if (PAJMLONJOMM == null)
				{
					PAJMLONJOMM = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(PAJMLONJOMM);
				break;
			case 200u:
				HCBFCOPEHMO = NJLELAOLJLP.ReadUInt32();
				break;
			case 208u:
				CMPJIIJEFNO = NJLELAOLJLP.ReadBool();
				break;
			case 216u:
				PMPANFMHDDL = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (EIJHCFIFEOE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EIJHCFIFEOE);
		}
		num += PEAMCNEMEDL.CalculateSize(LGAPIOFDPCP);
		if (GFEMJCHPHMD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GFEMJCHPHMD);
		}
		if (IEHIOEDNFAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEHIOEDNFAH);
		}
		if (OIHOGHDOJED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIHOGHDOJED);
		}
		if (PAINNKKNMLC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PAINNKKNMLC);
		}
		if (CHHIFEHHAJM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CHHIFEHHAJM);
		}
		if (EJCFNCOGHOE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EJCFNCOGHOE);
		}
		num += EJANLFAKBLK.CalculateSize(OEMABPHKMMH);
		if (KAPNGEJAODI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ECKHLPHGMAA);
		}
		if (GFEEDLACBNG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GFEEDLACBNG);
		}
		if (NGMKDKFFFFL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NGMKDKFFFFL);
		}
		if (GAFOOCCLNFN)
		{
			num += 2;
		}
		if (KEPEHMDCEGK != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(KEPEHMDCEGK);
		}
		if (GJFCJGGJDFM != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(GJFCJGGJDFM);
		}
		if (JACFADPMKKI != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(JACFADPMKKI);
		}
		num += AHMFBGJJFJB.CalculateSize(JPFFIECGMOC);
		if (GPCAEFFCAME.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (BNOGOKGIOHE.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BNOGOKGIOHE);
		}
		if (JJCIMPDFNFE)
		{
			num += 3;
		}
		num += AJIILLGGBDP.CalculateSize(FOECEOAPIKC);
		if (PAJMLONJOMM != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KPBJICKPPDG);
		}
		if (HCBFCOPEHMO != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(HCBFCOPEHMO);
		}
		if (CMPJIIJEFNO)
		{
			num += 3;
		}
		if (PMPANFMHDDL)
		{
			num += 3;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (EIJHCFIFEOE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(EIJHCFIFEOE);
		}
		PEAMCNEMEDL.WriteTo(PIDKCNDGKEF, LGAPIOFDPCP);
		if (GFEMJCHPHMD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(GFEMJCHPHMD);
		}
		if (IEHIOEDNFAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(IEHIOEDNFAH);
		}
		if (OIHOGHDOJED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(OIHOGHDOJED);
		}
		if (PAINNKKNMLC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(PAINNKKNMLC);
		}
		if (CHHIFEHHAJM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(CHHIFEHHAJM);
		}
		if (EJCFNCOGHOE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(EJCFNCOGHOE);
		}
		EJANLFAKBLK.WriteTo(PIDKCNDGKEF, OEMABPHKMMH);
		if (KAPNGEJAODI != null)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(ECKHLPHGMAA);
		}
		if (GFEEDLACBNG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(GFEEDLACBNG);
		}
		if (NGMKDKFFFFL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(NGMKDKFFFFL);
		}
		if (GAFOOCCLNFN)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteBool(GAFOOCCLNFN);
		}
		if (KEPEHMDCEGK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(KEPEHMDCEGK);
		}
		if (GJFCJGGJDFM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt32(GJFCJGGJDFM);
		}
		if (JACFADPMKKI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteUInt32(JACFADPMKKI);
		}
		AHMFBGJJFJB.WriteTo(PIDKCNDGKEF, JPFFIECGMOC);
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(162, 1);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (BNOGOKGIOHE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(170, 1);
			PIDKCNDGKEF.WriteString(BNOGOKGIOHE);
		}
		if (JJCIMPDFNFE)
		{
			PIDKCNDGKEF.WriteRawTag(176, 1);
			PIDKCNDGKEF.WriteBool(JJCIMPDFNFE);
		}
		AJIILLGGBDP.WriteTo(PIDKCNDGKEF, FOECEOAPIKC);
		if (PAJMLONJOMM != null)
		{
			PIDKCNDGKEF.WriteRawTag(194, 1);
			PIDKCNDGKEF.WriteMessage(KPBJICKPPDG);
		}
		if (HCBFCOPEHMO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(200, 1);
			PIDKCNDGKEF.WriteUInt32(HCBFCOPEHMO);
		}
		if (CMPJIIJEFNO)
		{
			PIDKCNDGKEF.WriteRawTag(208, 1);
			PIDKCNDGKEF.WriteBool(CMPJIIJEFNO);
		}
		if (PMPANFMHDDL)
		{
			PIDKCNDGKEF.WriteRawTag(216, 1);
			PIDKCNDGKEF.WriteBool(PMPANFMHDDL);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public CMEANPILAEG(CMEANPILAEG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		POPDACDONAC = FAGMGGJEEDO.POPDACDONAC;
		PEAMCNEMEDL = FAGMGGJEEDO.PEAMCNEMEDL.Clone();
		FPPOLIOJBFH = FAGMGGJEEDO.FPPOLIOJBFH;
		NONADLJIBJH = FAGMGGJEEDO.NONADLJIBJH;
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
		LHGILCPKGPN = FAGMGGJEEDO.LHGILCPKGPN;
		BABMLMDCHCI = FAGMGGJEEDO.BABMLMDCHCI;
		KPGEDAKENPM = FAGMGGJEEDO.KPGEDAKENPM;
		EJANLFAKBLK = FAGMGGJEEDO.EJANLFAKBLK.Clone();
		ECKHLPHGMAA = ((FAGMGGJEEDO.KAPNGEJAODI != null) ? FAGMGGJEEDO.ECKHLPHGMAA.Clone() : null);
		NKDLKDEFKKK = FAGMGGJEEDO.NKDLKDEFKKK;
		LCLMLLHFLJO = FAGMGGJEEDO.LCLMLLHFLJO;
		KCMIIMKAOKP = FAGMGGJEEDO.KCMIIMKAOKP;
		BMMCIJCFBGK = FAGMGGJEEDO.BMMCIJCFBGK;
		CNHGDMPNHAH = FAGMGGJEEDO.CNHGDMPNHAH;
		CAEDJAPECKG = FAGMGGJEEDO.CAEDJAPECKG;
		AHMFBGJJFJB = FAGMGGJEEDO.AHMFBGJJFJB.Clone();
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		IFHPLJFHLIK = FAGMGGJEEDO.IFHPLJFHLIK;
		IKAOOBOLFDN = FAGMGGJEEDO.IKAOOBOLFDN;
		AJIILLGGBDP = FAGMGGJEEDO.AJIILLGGBDP.Clone();
		KPBJICKPPDG = ((FAGMGGJEEDO.PAJMLONJOMM != null) ? FAGMGGJEEDO.KPBJICKPPDG.Clone() : null);
		GMBHCHDPMAA = FAGMGGJEEDO.GMBHCHDPMAA;
		HADFIOJKMBN = FAGMGGJEEDO.HADFIOJKMBN;
		DKFPBKIFJIJ = FAGMGGJEEDO.DKFPBKIFJIJ;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CMEANPILAEG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.EIJHCFIFEOE.Length != 0)
		{
			EIJHCFIFEOE = FAGMGGJEEDO.EIJHCFIFEOE;
		}
		PEAMCNEMEDL.Add(FAGMGGJEEDO.PEAMCNEMEDL);
		if (FAGMGGJEEDO.GFEMJCHPHMD != 0)
		{
			GFEMJCHPHMD = FAGMGGJEEDO.GFEMJCHPHMD;
		}
		if (FAGMGGJEEDO.IEHIOEDNFAH != 0)
		{
			IEHIOEDNFAH = FAGMGGJEEDO.IEHIOEDNFAH;
		}
		if (FAGMGGJEEDO.OIHOGHDOJED != 0)
		{
			OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
		}
		if (FAGMGGJEEDO.PAINNKKNMLC != 0)
		{
			PAINNKKNMLC = FAGMGGJEEDO.PAINNKKNMLC;
		}
		if (FAGMGGJEEDO.CHHIFEHHAJM != 0)
		{
			CHHIFEHHAJM = FAGMGGJEEDO.CHHIFEHHAJM;
		}
		if (FAGMGGJEEDO.EJCFNCOGHOE != 0)
		{
			EJCFNCOGHOE = FAGMGGJEEDO.EJCFNCOGHOE;
		}
		EJANLFAKBLK.Add(FAGMGGJEEDO.EJANLFAKBLK);
		if (FAGMGGJEEDO.KAPNGEJAODI != null)
		{
			if (KAPNGEJAODI == null)
			{
				KAPNGEJAODI = new JPKBLHJDOAI();
			}
			ECKHLPHGMAA.MergeFrom(FAGMGGJEEDO.ECKHLPHGMAA);
		}
		if (FAGMGGJEEDO.GFEEDLACBNG != 0)
		{
			GFEEDLACBNG = FAGMGGJEEDO.GFEEDLACBNG;
		}
		if (FAGMGGJEEDO.NGMKDKFFFFL != 0)
		{
			NGMKDKFFFFL = FAGMGGJEEDO.NGMKDKFFFFL;
		}
		if (FAGMGGJEEDO.GAFOOCCLNFN)
		{
			GAFOOCCLNFN = FAGMGGJEEDO.GAFOOCCLNFN;
		}
		if (FAGMGGJEEDO.KEPEHMDCEGK != 0)
		{
			KEPEHMDCEGK = FAGMGGJEEDO.KEPEHMDCEGK;
		}
		if (FAGMGGJEEDO.GJFCJGGJDFM != 0)
		{
			GJFCJGGJDFM = FAGMGGJEEDO.GJFCJGGJDFM;
		}
		if (FAGMGGJEEDO.JACFADPMKKI != 0)
		{
			JACFADPMKKI = FAGMGGJEEDO.JACFADPMKKI;
		}
		AHMFBGJJFJB.Add(FAGMGGJEEDO.AHMFBGJJFJB);
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.BNOGOKGIOHE.Length != 0)
		{
			BNOGOKGIOHE = FAGMGGJEEDO.BNOGOKGIOHE;
		}
		if (FAGMGGJEEDO.JJCIMPDFNFE)
		{
			JJCIMPDFNFE = FAGMGGJEEDO.JJCIMPDFNFE;
		}
		AJIILLGGBDP.Add(FAGMGGJEEDO.AJIILLGGBDP);
		if (FAGMGGJEEDO.PAJMLONJOMM != null)
		{
			if (PAJMLONJOMM == null)
			{
				PAJMLONJOMM = new JHCFGJPMEPJ();
			}
			KPBJICKPPDG.MergeFrom(FAGMGGJEEDO.KPBJICKPPDG);
		}
		if (FAGMGGJEEDO.HCBFCOPEHMO != 0)
		{
			HCBFCOPEHMO = FAGMGGJEEDO.HCBFCOPEHMO;
		}
		if (FAGMGGJEEDO.CMPJIIJEFNO)
		{
			CMPJIIJEFNO = FAGMGGJEEDO.CMPJIIJEFNO;
		}
		if (FAGMGGJEEDO.PMPANFMHDDL)
		{
			PMPANFMHDDL = FAGMGGJEEDO.PMPANFMHDDL;
		}
	}

	[DebuggerNonUserCode]
	public CMEANPILAEG()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(CMEANPILAEG FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (EIJHCFIFEOE != FAGMGGJEEDO.EIJHCFIFEOE)
		{
			return false;
		}
		if (!PEAMCNEMEDL.Equals(FAGMGGJEEDO.PEAMCNEMEDL))
		{
			return false;
		}
		if (GFEMJCHPHMD != FAGMGGJEEDO.GFEMJCHPHMD)
		{
			return false;
		}
		if (IEHIOEDNFAH != FAGMGGJEEDO.IEHIOEDNFAH)
		{
			return false;
		}
		if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
		{
			return false;
		}
		if (PAINNKKNMLC != FAGMGGJEEDO.PAINNKKNMLC)
		{
			return false;
		}
		if (CHHIFEHHAJM != FAGMGGJEEDO.CHHIFEHHAJM)
		{
			return false;
		}
		if (EJCFNCOGHOE != FAGMGGJEEDO.EJCFNCOGHOE)
		{
			return false;
		}
		if (!EJANLFAKBLK.Equals(FAGMGGJEEDO.EJANLFAKBLK))
		{
			return false;
		}
		if (!object.Equals(ECKHLPHGMAA, FAGMGGJEEDO.ECKHLPHGMAA))
		{
			return false;
		}
		if (GFEEDLACBNG != FAGMGGJEEDO.GFEEDLACBNG)
		{
			return false;
		}
		if (NGMKDKFFFFL != FAGMGGJEEDO.NGMKDKFFFFL)
		{
			return false;
		}
		if (GAFOOCCLNFN != FAGMGGJEEDO.GAFOOCCLNFN)
		{
			return false;
		}
		if (KEPEHMDCEGK != FAGMGGJEEDO.KEPEHMDCEGK)
		{
			return false;
		}
		if (GJFCJGGJDFM != FAGMGGJEEDO.GJFCJGGJDFM)
		{
			return false;
		}
		if (JACFADPMKKI != FAGMGGJEEDO.JACFADPMKKI)
		{
			return false;
		}
		if (!CJBCNJBNFDK.Equals(FAGMGGJEEDO.CJBCNJBNFDK))
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (BNOGOKGIOHE != FAGMGGJEEDO.BNOGOKGIOHE)
		{
			return false;
		}
		if (JJCIMPDFNFE != FAGMGGJEEDO.JJCIMPDFNFE)
		{
			return false;
		}
		if (!LAJHHKPGHPA.Equals(FAGMGGJEEDO.LAJHHKPGHPA))
		{
			return false;
		}
		if (!object.Equals(KPBJICKPPDG, FAGMGGJEEDO.KPBJICKPPDG))
		{
			return false;
		}
		if (HCBFCOPEHMO != FAGMGGJEEDO.HCBFCOPEHMO)
		{
			return false;
		}
		if (CMPJIIJEFNO != FAGMGGJEEDO.CMPJIIJEFNO)
		{
			return false;
		}
		if (PMPANFMHDDL != FAGMGGJEEDO.PMPANFMHDDL)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public CMEANPILAEG Clone()
	{
		return new CMEANPILAEG(this);
	}
}
