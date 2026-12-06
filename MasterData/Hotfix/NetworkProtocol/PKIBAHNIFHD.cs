using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PKIBAHNIFHD : IMessage<PKIBAHNIFHD>, IMessage, IEquatable<PKIBAHNIFHD>, IDeepCloneable<PKIBAHNIFHD>, IBufferMessage
{
	private static readonly MessageParser<PKIBAHNIFHD> MMNJJHHIGGP = new MessageParser<PKIBAHNIFHD>(() => new PKIBAHNIFHD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LMOGNOIOMMJ = 1;

	private static readonly FieldCodec<ANPEJKABBJA> EPLJDLOMLIM = FieldCodec.ForMessage(10u, ANPEJKABBJA.IDHIIDONIOL);

	private readonly RepeatedField<ANPEJKABBJA> KBIMOMECEOM = new RepeatedField<ANPEJKABBJA>();

	public const int GCILPODIPHL = 2;

	private uint KLKDMOPDMKC;

	public const int KCJLGEEDCED = 3;

	private LHDEOGFAJEI HLCLJNNGJAA;

	public const int AOJGIIIKFCN = 4;

	private LHGPCHCCJPG LPILDIKIHHA;

	public const int HPANBKOCPOA = 5;

	private BBDLKMLNKJF GEANFKODINL;

	public const int DLKFICEJCAK = 6;

	private LLIDCBLPGHJ PMMIHDHHMHC;

	public const int NEIDEKEPHLI = 7;

	private NMNLNDLJIFA NNGLJPCOECP;

	public const int EFLBGBCHOFK = 8;

	private JLJGJIDJPEG LBCGLLEPPNC;

	public const int FGMAABLGOPI = 9;

	private MCMJHLEJPHA JGKEJKBDHDA;

	public const int AGGOGJIPAPB = 10;

	private KKHINFCANAB NAECHMPLFEH;

	public const int GLIGMLLAPPF = 11;

	private JOAEJMHMMND BEKMJCMBLPE;

	public const int PLAHAMPNMFO = 12;

	private OLLICEPFOON DOFHMENNMDO;

	public const int AEEJOEOOFIF = 13;

	private LDLJIFNEGJG DAIEFNNEKEH;

	public const int HFPCMCCCDLC = 14;

	private BHDNDHNBADI GPFLFNHLIAJ;

	public const int BFNJBBIFEDF = 15;

	private DLIKFMMHGPA HOGHBDEELLD;

	public const int OGJOPLDNHLL = 16;

	private JCKGKFNBJMB HADMLBCNEEB;

	public const int HCLLGKNKKKA = 17;

	private PAKKOLNOGEK HFGFDMAFAKP;

	public const int GJKKBGHHEPF = 18;

	private PIKFLANABIM CLHOADEELFM;

	public const int NPLPKCGPJGP = 19;

	private LKIHNAKJBAM LGEIBGBNDHO;

	public const int ICOAPOAJILK = 20;

	private OJEOPONGOOC ONEPACGAEOJ;

	public const int NILOFAMLOII = 21;

	private IHODNKDHKLD GFGPDOEAMEI;

	public const int DBJHHEDPDAA = 22;

	private LMCOFEFOLFH KJICICOEMMO;

	public const int NLOOFGIMAAH = 23;

	private BJDIAEPAPMC CDEIMFHKNCP;

	public const int FOKMAFCBOPM = 24;

	private FKJEKFHMLGG JBGMIGCHNPK;

	public const int EKEMEFEFMJB = 25;

	private CNBHDHJFNKP COIBOBLKHAI;

	public const int IKOBOPAMDHD = 26;

	private BACCPIIBJEG NLLGCONMJIN;

	public const int IPBCHIFNIJC = 28;

	private JPFGAJALHJF LDFLOIHAPCB;

	public const int EAILAOJKEJG = 29;

	private FHOFDPHFBOD EEGJAAAEEJM;

	public const int KGHPHJFKKHP = 30;

	private CKIKLBBPHKA KHOGLFEDNEM;

	public const int HFADNEKCLLP = 31;

	private EKGHDILOPBO CEDMDFMHPLH;

	public const int NINNAEDGFHJ = 32;

	private JOFOLCBIJCJ BOHPAPLFGNP;

	public const int NIKLNDEBKIE = 33;

	private PFDPKLILMEM LGBMNKHOAAM;

	public const int OAAKGLKFDFL = 34;

	private ILNNGPOCBDD MPKFJODMPNP;

	public const int DPBONOKOLFG = 35;

	private DGBBKFOBINP EONEJOICGOJ;

	public const int BKGGPENPMHP = 36;

	private IJPBLJJHGPC OFIMPIBKMDH;

	public const int OBOELBMKPJP = 38;

	private LJBHBIOKLCB CHPEHBBOOJD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PKIBAHNIFHD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ANPEJKABBJA> IJHBMDMMFHG => KBIMOMECEOM;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ELIJACFFMDM
	{
		get
		{
			return KLKDMOPDMKC;
		}
		set
		{
			KLKDMOPDMKC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LHDEOGFAJEI GLPPAIFLFNO
	{
		get
		{
			return HLCLJNNGJAA;
		}
		set
		{
			HLCLJNNGJAA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LHGPCHCCJPG FKKHPEOILBE
	{
		get
		{
			return LPILDIKIHHA;
		}
		set
		{
			LPILDIKIHHA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BBDLKMLNKJF OPELCHBGELJ
	{
		get
		{
			return GEANFKODINL;
		}
		set
		{
			GEANFKODINL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LLIDCBLPGHJ NOPONOHJKIL
	{
		get
		{
			return PMMIHDHHMHC;
		}
		set
		{
			PMMIHDHHMHC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NMNLNDLJIFA POBKAOLIMGH
	{
		get
		{
			return NNGLJPCOECP;
		}
		set
		{
			NNGLJPCOECP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JLJGJIDJPEG CJFEMAFMENC
	{
		get
		{
			return LBCGLLEPPNC;
		}
		set
		{
			LBCGLLEPPNC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[Obsolete]
	public MCMJHLEJPHA JDPMCNLHBAJ
	{
		get
		{
			return JGKEJKBDHDA;
		}
		set
		{
			JGKEJKBDHDA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KKHINFCANAB EMFPGELDLGI
	{
		get
		{
			return NAECHMPLFEH;
		}
		set
		{
			NAECHMPLFEH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JOAEJMHMMND OMBILLJCPEJ
	{
		get
		{
			return BEKMJCMBLPE;
		}
		set
		{
			BEKMJCMBLPE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OLLICEPFOON PIBABBAIPNE
	{
		get
		{
			return DOFHMENNMDO;
		}
		set
		{
			DOFHMENNMDO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LDLJIFNEGJG INHOLCGGNJJ
	{
		get
		{
			return DAIEFNNEKEH;
		}
		set
		{
			DAIEFNNEKEH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BHDNDHNBADI NKEGNBAOFGE
	{
		get
		{
			return GPFLFNHLIAJ;
		}
		set
		{
			GPFLFNHLIAJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DLIKFMMHGPA ODIOMGCMBHK
	{
		get
		{
			return HOGHBDEELLD;
		}
		set
		{
			HOGHBDEELLD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JCKGKFNBJMB HKADHGHGJNK
	{
		get
		{
			return HADMLBCNEEB;
		}
		set
		{
			HADMLBCNEEB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PAKKOLNOGEK NPHDBBOJGNH
	{
		get
		{
			return HFGFDMAFAKP;
		}
		set
		{
			HFGFDMAFAKP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PIKFLANABIM BFNJOMGFPGB
	{
		get
		{
			return CLHOADEELFM;
		}
		set
		{
			CLHOADEELFM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LKIHNAKJBAM ELBMMBGAEAN
	{
		get
		{
			return LGEIBGBNDHO;
		}
		set
		{
			LGEIBGBNDHO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OJEOPONGOOC FOAKGAMDIDF
	{
		get
		{
			return ONEPACGAEOJ;
		}
		set
		{
			ONEPACGAEOJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IHODNKDHKLD OPHFOLKKHCE
	{
		get
		{
			return GFGPDOEAMEI;
		}
		set
		{
			GFGPDOEAMEI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LMCOFEFOLFH PPMIKKAJJEI
	{
		get
		{
			return KJICICOEMMO;
		}
		set
		{
			KJICICOEMMO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BJDIAEPAPMC NPNLEJBOABP
	{
		get
		{
			return CDEIMFHKNCP;
		}
		set
		{
			CDEIMFHKNCP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FKJEKFHMLGG AHEBNLJDBMI
	{
		get
		{
			return JBGMIGCHNPK;
		}
		set
		{
			JBGMIGCHNPK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CNBHDHJFNKP CNBANILBEAB
	{
		get
		{
			return COIBOBLKHAI;
		}
		set
		{
			COIBOBLKHAI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BACCPIIBJEG BNKLMFHDFIM
	{
		get
		{
			return NLLGCONMJIN;
		}
		set
		{
			NLLGCONMJIN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JPFGAJALHJF LLJPGGGOMGJ
	{
		get
		{
			return LDFLOIHAPCB;
		}
		set
		{
			LDFLOIHAPCB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FHOFDPHFBOD JACJPOFDLJI
	{
		get
		{
			return EEGJAAAEEJM;
		}
		set
		{
			EEGJAAAEEJM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CKIKLBBPHKA BHLPKLJDJBA
	{
		get
		{
			return KHOGLFEDNEM;
		}
		set
		{
			KHOGLFEDNEM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EKGHDILOPBO FDGEFGMBABG
	{
		get
		{
			return CEDMDFMHPLH;
		}
		set
		{
			CEDMDFMHPLH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JOFOLCBIJCJ DIBDOMNBING
	{
		get
		{
			return BOHPAPLFGNP;
		}
		set
		{
			BOHPAPLFGNP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PFDPKLILMEM CPDFBOPIMJN
	{
		get
		{
			return LGBMNKHOAAM;
		}
		set
		{
			LGBMNKHOAAM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ILNNGPOCBDD MIIDKEOKACF
	{
		get
		{
			return MPKFJODMPNP;
		}
		set
		{
			MPKFJODMPNP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DGBBKFOBINP GFJKHCCKKCP
	{
		get
		{
			return EONEJOICGOJ;
		}
		set
		{
			EONEJOICGOJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IJPBLJJHGPC OIPKGCJPNGC
	{
		get
		{
			return OFIMPIBKMDH;
		}
		set
		{
			OFIMPIBKMDH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LJBHBIOKLCB OKIPCPNCCDE
	{
		get
		{
			return CHPEHBBOOJD;
		}
		set
		{
			CHPEHBBOOJD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PKIBAHNIFHD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		KBIMOMECEOM.Add(FAGMGGJEEDO.KBIMOMECEOM);
		if (FAGMGGJEEDO.ELIJACFFMDM != 0)
		{
			ELIJACFFMDM = FAGMGGJEEDO.ELIJACFFMDM;
		}
		if (FAGMGGJEEDO.HLCLJNNGJAA != null)
		{
			if (HLCLJNNGJAA == null)
			{
				GLPPAIFLFNO = new LHDEOGFAJEI();
			}
			GLPPAIFLFNO.MergeFrom(FAGMGGJEEDO.GLPPAIFLFNO);
		}
		if (FAGMGGJEEDO.LPILDIKIHHA != null)
		{
			if (LPILDIKIHHA == null)
			{
				FKKHPEOILBE = new LHGPCHCCJPG();
			}
			FKKHPEOILBE.MergeFrom(FAGMGGJEEDO.FKKHPEOILBE);
		}
		if (FAGMGGJEEDO.GEANFKODINL != null)
		{
			if (GEANFKODINL == null)
			{
				OPELCHBGELJ = new BBDLKMLNKJF();
			}
			OPELCHBGELJ.MergeFrom(FAGMGGJEEDO.OPELCHBGELJ);
		}
		if (FAGMGGJEEDO.PMMIHDHHMHC != null)
		{
			if (PMMIHDHHMHC == null)
			{
				NOPONOHJKIL = new LLIDCBLPGHJ();
			}
			NOPONOHJKIL.MergeFrom(FAGMGGJEEDO.NOPONOHJKIL);
		}
		if (FAGMGGJEEDO.NNGLJPCOECP != null)
		{
			if (NNGLJPCOECP == null)
			{
				POBKAOLIMGH = new NMNLNDLJIFA();
			}
			POBKAOLIMGH.MergeFrom(FAGMGGJEEDO.POBKAOLIMGH);
		}
		if (FAGMGGJEEDO.LBCGLLEPPNC != null)
		{
			if (LBCGLLEPPNC == null)
			{
				CJFEMAFMENC = new JLJGJIDJPEG();
			}
			CJFEMAFMENC.MergeFrom(FAGMGGJEEDO.CJFEMAFMENC);
		}
		if (FAGMGGJEEDO.JGKEJKBDHDA != null)
		{
			if (JGKEJKBDHDA == null)
			{
				JDPMCNLHBAJ = new MCMJHLEJPHA();
			}
			JDPMCNLHBAJ.MergeFrom(FAGMGGJEEDO.JDPMCNLHBAJ);
		}
		if (FAGMGGJEEDO.NAECHMPLFEH != null)
		{
			if (NAECHMPLFEH == null)
			{
				EMFPGELDLGI = new KKHINFCANAB();
			}
			EMFPGELDLGI.MergeFrom(FAGMGGJEEDO.EMFPGELDLGI);
		}
		if (FAGMGGJEEDO.BEKMJCMBLPE != null)
		{
			if (BEKMJCMBLPE == null)
			{
				OMBILLJCPEJ = new JOAEJMHMMND();
			}
			OMBILLJCPEJ.MergeFrom(FAGMGGJEEDO.OMBILLJCPEJ);
		}
		if (FAGMGGJEEDO.DOFHMENNMDO != null)
		{
			if (DOFHMENNMDO == null)
			{
				PIBABBAIPNE = new OLLICEPFOON();
			}
			PIBABBAIPNE.MergeFrom(FAGMGGJEEDO.PIBABBAIPNE);
		}
		if (FAGMGGJEEDO.DAIEFNNEKEH != null)
		{
			if (DAIEFNNEKEH == null)
			{
				INHOLCGGNJJ = new LDLJIFNEGJG();
			}
			INHOLCGGNJJ.MergeFrom(FAGMGGJEEDO.INHOLCGGNJJ);
		}
		if (FAGMGGJEEDO.GPFLFNHLIAJ != null)
		{
			if (GPFLFNHLIAJ == null)
			{
				NKEGNBAOFGE = new BHDNDHNBADI();
			}
			NKEGNBAOFGE.MergeFrom(FAGMGGJEEDO.NKEGNBAOFGE);
		}
		if (FAGMGGJEEDO.HOGHBDEELLD != null)
		{
			if (HOGHBDEELLD == null)
			{
				ODIOMGCMBHK = new DLIKFMMHGPA();
			}
			ODIOMGCMBHK.MergeFrom(FAGMGGJEEDO.ODIOMGCMBHK);
		}
		if (FAGMGGJEEDO.HADMLBCNEEB != null)
		{
			if (HADMLBCNEEB == null)
			{
				HKADHGHGJNK = new JCKGKFNBJMB();
			}
			HKADHGHGJNK.MergeFrom(FAGMGGJEEDO.HKADHGHGJNK);
		}
		if (FAGMGGJEEDO.HFGFDMAFAKP != null)
		{
			if (HFGFDMAFAKP == null)
			{
				NPHDBBOJGNH = new PAKKOLNOGEK();
			}
			NPHDBBOJGNH.MergeFrom(FAGMGGJEEDO.NPHDBBOJGNH);
		}
		if (FAGMGGJEEDO.CLHOADEELFM != null)
		{
			if (CLHOADEELFM == null)
			{
				BFNJOMGFPGB = new PIKFLANABIM();
			}
			BFNJOMGFPGB.MergeFrom(FAGMGGJEEDO.BFNJOMGFPGB);
		}
		if (FAGMGGJEEDO.LGEIBGBNDHO != null)
		{
			if (LGEIBGBNDHO == null)
			{
				ELBMMBGAEAN = new LKIHNAKJBAM();
			}
			ELBMMBGAEAN.MergeFrom(FAGMGGJEEDO.ELBMMBGAEAN);
		}
		if (FAGMGGJEEDO.ONEPACGAEOJ != null)
		{
			if (ONEPACGAEOJ == null)
			{
				FOAKGAMDIDF = new OJEOPONGOOC();
			}
			FOAKGAMDIDF.MergeFrom(FAGMGGJEEDO.FOAKGAMDIDF);
		}
		if (FAGMGGJEEDO.GFGPDOEAMEI != null)
		{
			if (GFGPDOEAMEI == null)
			{
				OPHFOLKKHCE = new IHODNKDHKLD();
			}
			OPHFOLKKHCE.MergeFrom(FAGMGGJEEDO.OPHFOLKKHCE);
		}
		if (FAGMGGJEEDO.KJICICOEMMO != null)
		{
			if (KJICICOEMMO == null)
			{
				PPMIKKAJJEI = new LMCOFEFOLFH();
			}
			PPMIKKAJJEI.MergeFrom(FAGMGGJEEDO.PPMIKKAJJEI);
		}
		if (FAGMGGJEEDO.CDEIMFHKNCP != null)
		{
			if (CDEIMFHKNCP == null)
			{
				NPNLEJBOABP = new BJDIAEPAPMC();
			}
			NPNLEJBOABP.MergeFrom(FAGMGGJEEDO.NPNLEJBOABP);
		}
		if (FAGMGGJEEDO.JBGMIGCHNPK != null)
		{
			if (JBGMIGCHNPK == null)
			{
				AHEBNLJDBMI = new FKJEKFHMLGG();
			}
			AHEBNLJDBMI.MergeFrom(FAGMGGJEEDO.AHEBNLJDBMI);
		}
		if (FAGMGGJEEDO.COIBOBLKHAI != null)
		{
			if (COIBOBLKHAI == null)
			{
				CNBANILBEAB = new CNBHDHJFNKP();
			}
			CNBANILBEAB.MergeFrom(FAGMGGJEEDO.CNBANILBEAB);
		}
		if (FAGMGGJEEDO.NLLGCONMJIN != null)
		{
			if (NLLGCONMJIN == null)
			{
				BNKLMFHDFIM = new BACCPIIBJEG();
			}
			BNKLMFHDFIM.MergeFrom(FAGMGGJEEDO.BNKLMFHDFIM);
		}
		if (FAGMGGJEEDO.LDFLOIHAPCB != null)
		{
			if (LDFLOIHAPCB == null)
			{
				LLJPGGGOMGJ = new JPFGAJALHJF();
			}
			LLJPGGGOMGJ.MergeFrom(FAGMGGJEEDO.LLJPGGGOMGJ);
		}
		if (FAGMGGJEEDO.EEGJAAAEEJM != null)
		{
			if (EEGJAAAEEJM == null)
			{
				JACJPOFDLJI = new FHOFDPHFBOD();
			}
			JACJPOFDLJI.MergeFrom(FAGMGGJEEDO.JACJPOFDLJI);
		}
		if (FAGMGGJEEDO.KHOGLFEDNEM != null)
		{
			if (KHOGLFEDNEM == null)
			{
				BHLPKLJDJBA = new CKIKLBBPHKA();
			}
			BHLPKLJDJBA.MergeFrom(FAGMGGJEEDO.BHLPKLJDJBA);
		}
		if (FAGMGGJEEDO.CEDMDFMHPLH != null)
		{
			if (CEDMDFMHPLH == null)
			{
				FDGEFGMBABG = new EKGHDILOPBO();
			}
			FDGEFGMBABG.MergeFrom(FAGMGGJEEDO.FDGEFGMBABG);
		}
		if (FAGMGGJEEDO.BOHPAPLFGNP != null)
		{
			if (BOHPAPLFGNP == null)
			{
				DIBDOMNBING = new JOFOLCBIJCJ();
			}
			DIBDOMNBING.MergeFrom(FAGMGGJEEDO.DIBDOMNBING);
		}
		if (FAGMGGJEEDO.LGBMNKHOAAM != null)
		{
			if (LGBMNKHOAAM == null)
			{
				CPDFBOPIMJN = new PFDPKLILMEM();
			}
			CPDFBOPIMJN.MergeFrom(FAGMGGJEEDO.CPDFBOPIMJN);
		}
		if (FAGMGGJEEDO.MPKFJODMPNP != null)
		{
			if (MPKFJODMPNP == null)
			{
				MIIDKEOKACF = new ILNNGPOCBDD();
			}
			MIIDKEOKACF.MergeFrom(FAGMGGJEEDO.MIIDKEOKACF);
		}
		if (FAGMGGJEEDO.EONEJOICGOJ != null)
		{
			if (EONEJOICGOJ == null)
			{
				GFJKHCCKKCP = new DGBBKFOBINP();
			}
			GFJKHCCKKCP.MergeFrom(FAGMGGJEEDO.GFJKHCCKKCP);
		}
		if (FAGMGGJEEDO.OFIMPIBKMDH != null)
		{
			if (OFIMPIBKMDH == null)
			{
				OIPKGCJPNGC = new IJPBLJJHGPC();
			}
			OIPKGCJPNGC.MergeFrom(FAGMGGJEEDO.OIPKGCJPNGC);
		}
		if (FAGMGGJEEDO.CHPEHBBOOJD != null)
		{
			if (CHPEHBBOOJD == null)
			{
				OKIPCPNCCDE = new LJBHBIOKLCB();
			}
			OKIPCPNCCDE.MergeFrom(FAGMGGJEEDO.OKIPCPNCCDE);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= KBIMOMECEOM.GetHashCode();
		if (ELIJACFFMDM != 0)
		{
			num ^= ELIJACFFMDM.GetHashCode();
		}
		if (HLCLJNNGJAA != null)
		{
			num ^= GLPPAIFLFNO.GetHashCode();
		}
		if (LPILDIKIHHA != null)
		{
			num ^= FKKHPEOILBE.GetHashCode();
		}
		if (GEANFKODINL != null)
		{
			num ^= OPELCHBGELJ.GetHashCode();
		}
		if (PMMIHDHHMHC != null)
		{
			num ^= NOPONOHJKIL.GetHashCode();
		}
		if (NNGLJPCOECP != null)
		{
			num ^= POBKAOLIMGH.GetHashCode();
		}
		if (LBCGLLEPPNC != null)
		{
			num ^= CJFEMAFMENC.GetHashCode();
		}
		if (JGKEJKBDHDA != null)
		{
			num ^= JDPMCNLHBAJ.GetHashCode();
		}
		if (NAECHMPLFEH != null)
		{
			num ^= EMFPGELDLGI.GetHashCode();
		}
		if (BEKMJCMBLPE != null)
		{
			num ^= OMBILLJCPEJ.GetHashCode();
		}
		if (DOFHMENNMDO != null)
		{
			num ^= PIBABBAIPNE.GetHashCode();
		}
		if (DAIEFNNEKEH != null)
		{
			num ^= INHOLCGGNJJ.GetHashCode();
		}
		if (GPFLFNHLIAJ != null)
		{
			num ^= NKEGNBAOFGE.GetHashCode();
		}
		if (HOGHBDEELLD != null)
		{
			num ^= ODIOMGCMBHK.GetHashCode();
		}
		if (HADMLBCNEEB != null)
		{
			num ^= HKADHGHGJNK.GetHashCode();
		}
		if (HFGFDMAFAKP != null)
		{
			num ^= NPHDBBOJGNH.GetHashCode();
		}
		if (CLHOADEELFM != null)
		{
			num ^= BFNJOMGFPGB.GetHashCode();
		}
		if (LGEIBGBNDHO != null)
		{
			num ^= ELBMMBGAEAN.GetHashCode();
		}
		if (ONEPACGAEOJ != null)
		{
			num ^= FOAKGAMDIDF.GetHashCode();
		}
		if (GFGPDOEAMEI != null)
		{
			num ^= OPHFOLKKHCE.GetHashCode();
		}
		if (KJICICOEMMO != null)
		{
			num ^= PPMIKKAJJEI.GetHashCode();
		}
		if (CDEIMFHKNCP != null)
		{
			num ^= NPNLEJBOABP.GetHashCode();
		}
		if (JBGMIGCHNPK != null)
		{
			num ^= AHEBNLJDBMI.GetHashCode();
		}
		if (COIBOBLKHAI != null)
		{
			num ^= CNBANILBEAB.GetHashCode();
		}
		if (NLLGCONMJIN != null)
		{
			num ^= BNKLMFHDFIM.GetHashCode();
		}
		if (LDFLOIHAPCB != null)
		{
			num ^= LLJPGGGOMGJ.GetHashCode();
		}
		if (EEGJAAAEEJM != null)
		{
			num ^= JACJPOFDLJI.GetHashCode();
		}
		if (KHOGLFEDNEM != null)
		{
			num ^= BHLPKLJDJBA.GetHashCode();
		}
		if (CEDMDFMHPLH != null)
		{
			num ^= FDGEFGMBABG.GetHashCode();
		}
		if (BOHPAPLFGNP != null)
		{
			num ^= DIBDOMNBING.GetHashCode();
		}
		if (LGBMNKHOAAM != null)
		{
			num ^= CPDFBOPIMJN.GetHashCode();
		}
		if (MPKFJODMPNP != null)
		{
			num ^= MIIDKEOKACF.GetHashCode();
		}
		if (EONEJOICGOJ != null)
		{
			num ^= GFJKHCCKKCP.GetHashCode();
		}
		if (OFIMPIBKMDH != null)
		{
			num ^= OIPKGCJPNGC.GetHashCode();
		}
		if (CHPEHBBOOJD != null)
		{
			num ^= OKIPCPNCCDE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PKIBAHNIFHD()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PKIBAHNIFHD Clone()
	{
		return new PKIBAHNIFHD(this);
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
			case 10u:
				KBIMOMECEOM.AddEntriesFrom(ref NJLELAOLJLP, EPLJDLOMLIM);
				break;
			case 16u:
				ELIJACFFMDM = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (HLCLJNNGJAA == null)
				{
					GLPPAIFLFNO = new LHDEOGFAJEI();
				}
				NJLELAOLJLP.ReadMessage(GLPPAIFLFNO);
				break;
			case 34u:
				if (LPILDIKIHHA == null)
				{
					FKKHPEOILBE = new LHGPCHCCJPG();
				}
				NJLELAOLJLP.ReadMessage(FKKHPEOILBE);
				break;
			case 42u:
				if (GEANFKODINL == null)
				{
					OPELCHBGELJ = new BBDLKMLNKJF();
				}
				NJLELAOLJLP.ReadMessage(OPELCHBGELJ);
				break;
			case 50u:
				if (PMMIHDHHMHC == null)
				{
					NOPONOHJKIL = new LLIDCBLPGHJ();
				}
				NJLELAOLJLP.ReadMessage(NOPONOHJKIL);
				break;
			case 58u:
				if (NNGLJPCOECP == null)
				{
					POBKAOLIMGH = new NMNLNDLJIFA();
				}
				NJLELAOLJLP.ReadMessage(POBKAOLIMGH);
				break;
			case 66u:
				if (LBCGLLEPPNC == null)
				{
					CJFEMAFMENC = new JLJGJIDJPEG();
				}
				NJLELAOLJLP.ReadMessage(CJFEMAFMENC);
				break;
			case 74u:
				if (JGKEJKBDHDA == null)
				{
					JDPMCNLHBAJ = new MCMJHLEJPHA();
				}
				NJLELAOLJLP.ReadMessage(JDPMCNLHBAJ);
				break;
			case 82u:
				if (NAECHMPLFEH == null)
				{
					EMFPGELDLGI = new KKHINFCANAB();
				}
				NJLELAOLJLP.ReadMessage(EMFPGELDLGI);
				break;
			case 90u:
				if (BEKMJCMBLPE == null)
				{
					OMBILLJCPEJ = new JOAEJMHMMND();
				}
				NJLELAOLJLP.ReadMessage(OMBILLJCPEJ);
				break;
			case 98u:
				if (DOFHMENNMDO == null)
				{
					PIBABBAIPNE = new OLLICEPFOON();
				}
				NJLELAOLJLP.ReadMessage(PIBABBAIPNE);
				break;
			case 106u:
				if (DAIEFNNEKEH == null)
				{
					INHOLCGGNJJ = new LDLJIFNEGJG();
				}
				NJLELAOLJLP.ReadMessage(INHOLCGGNJJ);
				break;
			case 114u:
				if (GPFLFNHLIAJ == null)
				{
					NKEGNBAOFGE = new BHDNDHNBADI();
				}
				NJLELAOLJLP.ReadMessage(NKEGNBAOFGE);
				break;
			case 122u:
				if (HOGHBDEELLD == null)
				{
					ODIOMGCMBHK = new DLIKFMMHGPA();
				}
				NJLELAOLJLP.ReadMessage(ODIOMGCMBHK);
				break;
			case 130u:
				if (HADMLBCNEEB == null)
				{
					HKADHGHGJNK = new JCKGKFNBJMB();
				}
				NJLELAOLJLP.ReadMessage(HKADHGHGJNK);
				break;
			case 138u:
				if (HFGFDMAFAKP == null)
				{
					NPHDBBOJGNH = new PAKKOLNOGEK();
				}
				NJLELAOLJLP.ReadMessage(NPHDBBOJGNH);
				break;
			case 146u:
				if (CLHOADEELFM == null)
				{
					BFNJOMGFPGB = new PIKFLANABIM();
				}
				NJLELAOLJLP.ReadMessage(BFNJOMGFPGB);
				break;
			case 154u:
				if (LGEIBGBNDHO == null)
				{
					ELBMMBGAEAN = new LKIHNAKJBAM();
				}
				NJLELAOLJLP.ReadMessage(ELBMMBGAEAN);
				break;
			case 162u:
				if (ONEPACGAEOJ == null)
				{
					FOAKGAMDIDF = new OJEOPONGOOC();
				}
				NJLELAOLJLP.ReadMessage(FOAKGAMDIDF);
				break;
			case 170u:
				if (GFGPDOEAMEI == null)
				{
					OPHFOLKKHCE = new IHODNKDHKLD();
				}
				NJLELAOLJLP.ReadMessage(OPHFOLKKHCE);
				break;
			case 178u:
				if (KJICICOEMMO == null)
				{
					PPMIKKAJJEI = new LMCOFEFOLFH();
				}
				NJLELAOLJLP.ReadMessage(PPMIKKAJJEI);
				break;
			case 186u:
				if (CDEIMFHKNCP == null)
				{
					NPNLEJBOABP = new BJDIAEPAPMC();
				}
				NJLELAOLJLP.ReadMessage(NPNLEJBOABP);
				break;
			case 194u:
				if (JBGMIGCHNPK == null)
				{
					AHEBNLJDBMI = new FKJEKFHMLGG();
				}
				NJLELAOLJLP.ReadMessage(AHEBNLJDBMI);
				break;
			case 202u:
				if (COIBOBLKHAI == null)
				{
					CNBANILBEAB = new CNBHDHJFNKP();
				}
				NJLELAOLJLP.ReadMessage(CNBANILBEAB);
				break;
			case 210u:
				if (NLLGCONMJIN == null)
				{
					BNKLMFHDFIM = new BACCPIIBJEG();
				}
				NJLELAOLJLP.ReadMessage(BNKLMFHDFIM);
				break;
			case 226u:
				if (LDFLOIHAPCB == null)
				{
					LLJPGGGOMGJ = new JPFGAJALHJF();
				}
				NJLELAOLJLP.ReadMessage(LLJPGGGOMGJ);
				break;
			case 234u:
				if (EEGJAAAEEJM == null)
				{
					JACJPOFDLJI = new FHOFDPHFBOD();
				}
				NJLELAOLJLP.ReadMessage(JACJPOFDLJI);
				break;
			case 242u:
				if (KHOGLFEDNEM == null)
				{
					BHLPKLJDJBA = new CKIKLBBPHKA();
				}
				NJLELAOLJLP.ReadMessage(BHLPKLJDJBA);
				break;
			case 250u:
				if (CEDMDFMHPLH == null)
				{
					FDGEFGMBABG = new EKGHDILOPBO();
				}
				NJLELAOLJLP.ReadMessage(FDGEFGMBABG);
				break;
			case 258u:
				if (BOHPAPLFGNP == null)
				{
					DIBDOMNBING = new JOFOLCBIJCJ();
				}
				NJLELAOLJLP.ReadMessage(DIBDOMNBING);
				break;
			case 266u:
				if (LGBMNKHOAAM == null)
				{
					CPDFBOPIMJN = new PFDPKLILMEM();
				}
				NJLELAOLJLP.ReadMessage(CPDFBOPIMJN);
				break;
			case 274u:
				if (MPKFJODMPNP == null)
				{
					MIIDKEOKACF = new ILNNGPOCBDD();
				}
				NJLELAOLJLP.ReadMessage(MIIDKEOKACF);
				break;
			case 282u:
				if (EONEJOICGOJ == null)
				{
					GFJKHCCKKCP = new DGBBKFOBINP();
				}
				NJLELAOLJLP.ReadMessage(GFJKHCCKKCP);
				break;
			case 290u:
				if (OFIMPIBKMDH == null)
				{
					OIPKGCJPNGC = new IJPBLJJHGPC();
				}
				NJLELAOLJLP.ReadMessage(OIPKGCJPNGC);
				break;
			case 306u:
				if (CHPEHBBOOJD == null)
				{
					OKIPCPNCCDE = new LJBHBIOKLCB();
				}
				NJLELAOLJLP.ReadMessage(OKIPCPNCCDE);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PKIBAHNIFHD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PKIBAHNIFHD(PKIBAHNIFHD FAGMGGJEEDO)
		: this()
	{
		KBIMOMECEOM = FAGMGGJEEDO.KBIMOMECEOM.Clone();
		KLKDMOPDMKC = FAGMGGJEEDO.KLKDMOPDMKC;
		HLCLJNNGJAA = ((FAGMGGJEEDO.HLCLJNNGJAA != null) ? FAGMGGJEEDO.HLCLJNNGJAA.Clone() : null);
		LPILDIKIHHA = ((FAGMGGJEEDO.LPILDIKIHHA != null) ? FAGMGGJEEDO.LPILDIKIHHA.Clone() : null);
		GEANFKODINL = ((FAGMGGJEEDO.GEANFKODINL != null) ? FAGMGGJEEDO.GEANFKODINL.Clone() : null);
		PMMIHDHHMHC = ((FAGMGGJEEDO.PMMIHDHHMHC != null) ? FAGMGGJEEDO.PMMIHDHHMHC.Clone() : null);
		NNGLJPCOECP = ((FAGMGGJEEDO.NNGLJPCOECP != null) ? FAGMGGJEEDO.NNGLJPCOECP.Clone() : null);
		LBCGLLEPPNC = ((FAGMGGJEEDO.LBCGLLEPPNC != null) ? FAGMGGJEEDO.LBCGLLEPPNC.Clone() : null);
		JGKEJKBDHDA = ((FAGMGGJEEDO.JGKEJKBDHDA != null) ? FAGMGGJEEDO.JGKEJKBDHDA.Clone() : null);
		NAECHMPLFEH = ((FAGMGGJEEDO.NAECHMPLFEH != null) ? FAGMGGJEEDO.NAECHMPLFEH.Clone() : null);
		BEKMJCMBLPE = ((FAGMGGJEEDO.BEKMJCMBLPE != null) ? FAGMGGJEEDO.BEKMJCMBLPE.Clone() : null);
		DOFHMENNMDO = ((FAGMGGJEEDO.DOFHMENNMDO != null) ? FAGMGGJEEDO.DOFHMENNMDO.Clone() : null);
		DAIEFNNEKEH = ((FAGMGGJEEDO.DAIEFNNEKEH != null) ? FAGMGGJEEDO.DAIEFNNEKEH.Clone() : null);
		GPFLFNHLIAJ = ((FAGMGGJEEDO.GPFLFNHLIAJ != null) ? FAGMGGJEEDO.GPFLFNHLIAJ.Clone() : null);
		HOGHBDEELLD = ((FAGMGGJEEDO.HOGHBDEELLD != null) ? FAGMGGJEEDO.HOGHBDEELLD.Clone() : null);
		HADMLBCNEEB = ((FAGMGGJEEDO.HADMLBCNEEB != null) ? FAGMGGJEEDO.HADMLBCNEEB.Clone() : null);
		HFGFDMAFAKP = ((FAGMGGJEEDO.HFGFDMAFAKP != null) ? FAGMGGJEEDO.HFGFDMAFAKP.Clone() : null);
		CLHOADEELFM = ((FAGMGGJEEDO.CLHOADEELFM != null) ? FAGMGGJEEDO.CLHOADEELFM.Clone() : null);
		LGEIBGBNDHO = ((FAGMGGJEEDO.LGEIBGBNDHO != null) ? FAGMGGJEEDO.LGEIBGBNDHO.Clone() : null);
		ONEPACGAEOJ = ((FAGMGGJEEDO.ONEPACGAEOJ != null) ? FAGMGGJEEDO.ONEPACGAEOJ.Clone() : null);
		GFGPDOEAMEI = ((FAGMGGJEEDO.GFGPDOEAMEI != null) ? FAGMGGJEEDO.GFGPDOEAMEI.Clone() : null);
		KJICICOEMMO = ((FAGMGGJEEDO.KJICICOEMMO != null) ? FAGMGGJEEDO.KJICICOEMMO.Clone() : null);
		CDEIMFHKNCP = ((FAGMGGJEEDO.CDEIMFHKNCP != null) ? FAGMGGJEEDO.CDEIMFHKNCP.Clone() : null);
		JBGMIGCHNPK = ((FAGMGGJEEDO.JBGMIGCHNPK != null) ? FAGMGGJEEDO.JBGMIGCHNPK.Clone() : null);
		COIBOBLKHAI = ((FAGMGGJEEDO.COIBOBLKHAI != null) ? FAGMGGJEEDO.COIBOBLKHAI.Clone() : null);
		NLLGCONMJIN = ((FAGMGGJEEDO.NLLGCONMJIN != null) ? FAGMGGJEEDO.NLLGCONMJIN.Clone() : null);
		LDFLOIHAPCB = ((FAGMGGJEEDO.LDFLOIHAPCB != null) ? FAGMGGJEEDO.LDFLOIHAPCB.Clone() : null);
		EEGJAAAEEJM = ((FAGMGGJEEDO.EEGJAAAEEJM != null) ? FAGMGGJEEDO.EEGJAAAEEJM.Clone() : null);
		KHOGLFEDNEM = ((FAGMGGJEEDO.KHOGLFEDNEM != null) ? FAGMGGJEEDO.KHOGLFEDNEM.Clone() : null);
		CEDMDFMHPLH = ((FAGMGGJEEDO.CEDMDFMHPLH != null) ? FAGMGGJEEDO.CEDMDFMHPLH.Clone() : null);
		BOHPAPLFGNP = ((FAGMGGJEEDO.BOHPAPLFGNP != null) ? FAGMGGJEEDO.BOHPAPLFGNP.Clone() : null);
		LGBMNKHOAAM = ((FAGMGGJEEDO.LGBMNKHOAAM != null) ? FAGMGGJEEDO.LGBMNKHOAAM.Clone() : null);
		MPKFJODMPNP = ((FAGMGGJEEDO.MPKFJODMPNP != null) ? FAGMGGJEEDO.MPKFJODMPNP.Clone() : null);
		EONEJOICGOJ = ((FAGMGGJEEDO.EONEJOICGOJ != null) ? FAGMGGJEEDO.EONEJOICGOJ.Clone() : null);
		OFIMPIBKMDH = ((FAGMGGJEEDO.OFIMPIBKMDH != null) ? FAGMGGJEEDO.OFIMPIBKMDH.Clone() : null);
		CHPEHBBOOJD = ((FAGMGGJEEDO.CHPEHBBOOJD != null) ? FAGMGGJEEDO.CHPEHBBOOJD.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		KBIMOMECEOM.WriteTo(ref PIDKCNDGKEF, EPLJDLOMLIM);
		if (ELIJACFFMDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ELIJACFFMDM);
		}
		if (HLCLJNNGJAA != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(GLPPAIFLFNO);
		}
		if (LPILDIKIHHA != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(FKKHPEOILBE);
		}
		if (GEANFKODINL != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(OPELCHBGELJ);
		}
		if (PMMIHDHHMHC != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(NOPONOHJKIL);
		}
		if (NNGLJPCOECP != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(POBKAOLIMGH);
		}
		if (LBCGLLEPPNC != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(CJFEMAFMENC);
		}
		if (JGKEJKBDHDA != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(JDPMCNLHBAJ);
		}
		if (NAECHMPLFEH != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(EMFPGELDLGI);
		}
		if (BEKMJCMBLPE != null)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(OMBILLJCPEJ);
		}
		if (DOFHMENNMDO != null)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(PIBABBAIPNE);
		}
		if (DAIEFNNEKEH != null)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteMessage(INHOLCGGNJJ);
		}
		if (GPFLFNHLIAJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteMessage(NKEGNBAOFGE);
		}
		if (HOGHBDEELLD != null)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteMessage(ODIOMGCMBHK);
		}
		if (HADMLBCNEEB != null)
		{
			PIDKCNDGKEF.WriteRawTag(130, 1);
			PIDKCNDGKEF.WriteMessage(HKADHGHGJNK);
		}
		if (HFGFDMAFAKP != null)
		{
			PIDKCNDGKEF.WriteRawTag(138, 1);
			PIDKCNDGKEF.WriteMessage(NPHDBBOJGNH);
		}
		if (CLHOADEELFM != null)
		{
			PIDKCNDGKEF.WriteRawTag(146, 1);
			PIDKCNDGKEF.WriteMessage(BFNJOMGFPGB);
		}
		if (LGEIBGBNDHO != null)
		{
			PIDKCNDGKEF.WriteRawTag(154, 1);
			PIDKCNDGKEF.WriteMessage(ELBMMBGAEAN);
		}
		if (ONEPACGAEOJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(162, 1);
			PIDKCNDGKEF.WriteMessage(FOAKGAMDIDF);
		}
		if (GFGPDOEAMEI != null)
		{
			PIDKCNDGKEF.WriteRawTag(170, 1);
			PIDKCNDGKEF.WriteMessage(OPHFOLKKHCE);
		}
		if (KJICICOEMMO != null)
		{
			PIDKCNDGKEF.WriteRawTag(178, 1);
			PIDKCNDGKEF.WriteMessage(PPMIKKAJJEI);
		}
		if (CDEIMFHKNCP != null)
		{
			PIDKCNDGKEF.WriteRawTag(186, 1);
			PIDKCNDGKEF.WriteMessage(NPNLEJBOABP);
		}
		if (JBGMIGCHNPK != null)
		{
			PIDKCNDGKEF.WriteRawTag(194, 1);
			PIDKCNDGKEF.WriteMessage(AHEBNLJDBMI);
		}
		if (COIBOBLKHAI != null)
		{
			PIDKCNDGKEF.WriteRawTag(202, 1);
			PIDKCNDGKEF.WriteMessage(CNBANILBEAB);
		}
		if (NLLGCONMJIN != null)
		{
			PIDKCNDGKEF.WriteRawTag(210, 1);
			PIDKCNDGKEF.WriteMessage(BNKLMFHDFIM);
		}
		if (LDFLOIHAPCB != null)
		{
			PIDKCNDGKEF.WriteRawTag(226, 1);
			PIDKCNDGKEF.WriteMessage(LLJPGGGOMGJ);
		}
		if (EEGJAAAEEJM != null)
		{
			PIDKCNDGKEF.WriteRawTag(234, 1);
			PIDKCNDGKEF.WriteMessage(JACJPOFDLJI);
		}
		if (KHOGLFEDNEM != null)
		{
			PIDKCNDGKEF.WriteRawTag(242, 1);
			PIDKCNDGKEF.WriteMessage(BHLPKLJDJBA);
		}
		if (CEDMDFMHPLH != null)
		{
			PIDKCNDGKEF.WriteRawTag(250, 1);
			PIDKCNDGKEF.WriteMessage(FDGEFGMBABG);
		}
		if (BOHPAPLFGNP != null)
		{
			PIDKCNDGKEF.WriteRawTag(130, 2);
			PIDKCNDGKEF.WriteMessage(DIBDOMNBING);
		}
		if (LGBMNKHOAAM != null)
		{
			PIDKCNDGKEF.WriteRawTag(138, 2);
			PIDKCNDGKEF.WriteMessage(CPDFBOPIMJN);
		}
		if (MPKFJODMPNP != null)
		{
			PIDKCNDGKEF.WriteRawTag(146, 2);
			PIDKCNDGKEF.WriteMessage(MIIDKEOKACF);
		}
		if (EONEJOICGOJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(154, 2);
			PIDKCNDGKEF.WriteMessage(GFJKHCCKKCP);
		}
		if (OFIMPIBKMDH != null)
		{
			PIDKCNDGKEF.WriteRawTag(162, 2);
			PIDKCNDGKEF.WriteMessage(OIPKGCJPNGC);
		}
		if (CHPEHBBOOJD != null)
		{
			PIDKCNDGKEF.WriteRawTag(178, 2);
			PIDKCNDGKEF.WriteMessage(OKIPCPNCCDE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += KBIMOMECEOM.CalculateSize(EPLJDLOMLIM);
		if (ELIJACFFMDM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ELIJACFFMDM);
		}
		if (HLCLJNNGJAA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GLPPAIFLFNO);
		}
		if (LPILDIKIHHA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FKKHPEOILBE);
		}
		if (GEANFKODINL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OPELCHBGELJ);
		}
		if (PMMIHDHHMHC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NOPONOHJKIL);
		}
		if (NNGLJPCOECP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(POBKAOLIMGH);
		}
		if (LBCGLLEPPNC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CJFEMAFMENC);
		}
		if (JGKEJKBDHDA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JDPMCNLHBAJ);
		}
		if (NAECHMPLFEH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EMFPGELDLGI);
		}
		if (BEKMJCMBLPE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMBILLJCPEJ);
		}
		if (DOFHMENNMDO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PIBABBAIPNE);
		}
		if (DAIEFNNEKEH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(INHOLCGGNJJ);
		}
		if (GPFLFNHLIAJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NKEGNBAOFGE);
		}
		if (HOGHBDEELLD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ODIOMGCMBHK);
		}
		if (HADMLBCNEEB != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(HKADHGHGJNK);
		}
		if (HFGFDMAFAKP != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NPHDBBOJGNH);
		}
		if (CLHOADEELFM != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BFNJOMGFPGB);
		}
		if (LGEIBGBNDHO != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(ELBMMBGAEAN);
		}
		if (ONEPACGAEOJ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FOAKGAMDIDF);
		}
		if (GFGPDOEAMEI != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(OPHFOLKKHCE);
		}
		if (KJICICOEMMO != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PPMIKKAJJEI);
		}
		if (CDEIMFHKNCP != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NPNLEJBOABP);
		}
		if (JBGMIGCHNPK != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(AHEBNLJDBMI);
		}
		if (COIBOBLKHAI != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CNBANILBEAB);
		}
		if (NLLGCONMJIN != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BNKLMFHDFIM);
		}
		if (LDFLOIHAPCB != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(LLJPGGGOMGJ);
		}
		if (EEGJAAAEEJM != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JACJPOFDLJI);
		}
		if (KHOGLFEDNEM != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BHLPKLJDJBA);
		}
		if (CEDMDFMHPLH != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FDGEFGMBABG);
		}
		if (BOHPAPLFGNP != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DIBDOMNBING);
		}
		if (LGBMNKHOAAM != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CPDFBOPIMJN);
		}
		if (MPKFJODMPNP != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MIIDKEOKACF);
		}
		if (EONEJOICGOJ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GFJKHCCKKCP);
		}
		if (OFIMPIBKMDH != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(OIPKGCJPNGC);
		}
		if (CHPEHBBOOJD != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(OKIPCPNCCDE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PKIBAHNIFHD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!KBIMOMECEOM.Equals(FAGMGGJEEDO.KBIMOMECEOM))
		{
			return false;
		}
		if (ELIJACFFMDM != FAGMGGJEEDO.ELIJACFFMDM)
		{
			return false;
		}
		if (!object.Equals(GLPPAIFLFNO, FAGMGGJEEDO.GLPPAIFLFNO))
		{
			return false;
		}
		if (!object.Equals(FKKHPEOILBE, FAGMGGJEEDO.FKKHPEOILBE))
		{
			return false;
		}
		if (!object.Equals(OPELCHBGELJ, FAGMGGJEEDO.OPELCHBGELJ))
		{
			return false;
		}
		if (!object.Equals(NOPONOHJKIL, FAGMGGJEEDO.NOPONOHJKIL))
		{
			return false;
		}
		if (!object.Equals(POBKAOLIMGH, FAGMGGJEEDO.POBKAOLIMGH))
		{
			return false;
		}
		if (!object.Equals(CJFEMAFMENC, FAGMGGJEEDO.CJFEMAFMENC))
		{
			return false;
		}
		if (!object.Equals(JDPMCNLHBAJ, FAGMGGJEEDO.JDPMCNLHBAJ))
		{
			return false;
		}
		if (!object.Equals(EMFPGELDLGI, FAGMGGJEEDO.EMFPGELDLGI))
		{
			return false;
		}
		if (!object.Equals(OMBILLJCPEJ, FAGMGGJEEDO.OMBILLJCPEJ))
		{
			return false;
		}
		if (!object.Equals(PIBABBAIPNE, FAGMGGJEEDO.PIBABBAIPNE))
		{
			return false;
		}
		if (!object.Equals(INHOLCGGNJJ, FAGMGGJEEDO.INHOLCGGNJJ))
		{
			return false;
		}
		if (!object.Equals(NKEGNBAOFGE, FAGMGGJEEDO.NKEGNBAOFGE))
		{
			return false;
		}
		if (!object.Equals(ODIOMGCMBHK, FAGMGGJEEDO.ODIOMGCMBHK))
		{
			return false;
		}
		if (!object.Equals(HKADHGHGJNK, FAGMGGJEEDO.HKADHGHGJNK))
		{
			return false;
		}
		if (!object.Equals(NPHDBBOJGNH, FAGMGGJEEDO.NPHDBBOJGNH))
		{
			return false;
		}
		if (!object.Equals(BFNJOMGFPGB, FAGMGGJEEDO.BFNJOMGFPGB))
		{
			return false;
		}
		if (!object.Equals(ELBMMBGAEAN, FAGMGGJEEDO.ELBMMBGAEAN))
		{
			return false;
		}
		if (!object.Equals(FOAKGAMDIDF, FAGMGGJEEDO.FOAKGAMDIDF))
		{
			return false;
		}
		if (!object.Equals(OPHFOLKKHCE, FAGMGGJEEDO.OPHFOLKKHCE))
		{
			return false;
		}
		if (!object.Equals(PPMIKKAJJEI, FAGMGGJEEDO.PPMIKKAJJEI))
		{
			return false;
		}
		if (!object.Equals(NPNLEJBOABP, FAGMGGJEEDO.NPNLEJBOABP))
		{
			return false;
		}
		if (!object.Equals(AHEBNLJDBMI, FAGMGGJEEDO.AHEBNLJDBMI))
		{
			return false;
		}
		if (!object.Equals(CNBANILBEAB, FAGMGGJEEDO.CNBANILBEAB))
		{
			return false;
		}
		if (!object.Equals(BNKLMFHDFIM, FAGMGGJEEDO.BNKLMFHDFIM))
		{
			return false;
		}
		if (!object.Equals(LLJPGGGOMGJ, FAGMGGJEEDO.LLJPGGGOMGJ))
		{
			return false;
		}
		if (!object.Equals(JACJPOFDLJI, FAGMGGJEEDO.JACJPOFDLJI))
		{
			return false;
		}
		if (!object.Equals(BHLPKLJDJBA, FAGMGGJEEDO.BHLPKLJDJBA))
		{
			return false;
		}
		if (!object.Equals(FDGEFGMBABG, FAGMGGJEEDO.FDGEFGMBABG))
		{
			return false;
		}
		if (!object.Equals(DIBDOMNBING, FAGMGGJEEDO.DIBDOMNBING))
		{
			return false;
		}
		if (!object.Equals(CPDFBOPIMJN, FAGMGGJEEDO.CPDFBOPIMJN))
		{
			return false;
		}
		if (!object.Equals(MIIDKEOKACF, FAGMGGJEEDO.MIIDKEOKACF))
		{
			return false;
		}
		if (!object.Equals(GFJKHCCKKCP, FAGMGGJEEDO.GFJKHCCKKCP))
		{
			return false;
		}
		if (!object.Equals(OIPKGCJPNGC, FAGMGGJEEDO.OIPKGCJPNGC))
		{
			return false;
		}
		if (!object.Equals(OKIPCPNCCDE, FAGMGGJEEDO.OKIPCPNCCDE))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
