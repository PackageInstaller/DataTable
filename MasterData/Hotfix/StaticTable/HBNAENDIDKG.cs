using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using UnityEngine;

public sealed class HBNAENDIDKG : FNJFJGIKAEC, IMessage<HBNAENDIDKG>, IMessage, IEquatable<HBNAENDIDKG>, IDeepCloneable<HBNAENDIDKG>, OCKHJIPBLAO, HGDAPNHKOBM
{
	public enum KBFDHNPGHAB
	{
		eNone = 1,
		eForward,
		eBack,
		eLeft,
		eRight
	}

	private static readonly MessageParser<HBNAENDIDKG> MMNJJHHIGGP = new MessageParser<HBNAENDIDKG>(() => new HBNAENDIDKG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PHNCBOKILEF = 2;

	private string ICEJGMCDNAD = "";

	public const int IMLCOIOFENJ = 3;

	private int EKGGEGMBLIL;

	public const int HGPKKHGFDGN = 4;

	private string LDMLFOCOBOO = "";

	public const int MCADJLAHCEB = 5;

	private string NBIDOJGIHLL = "";

	public const int KMMJPJLJJEJ = 6;

	private uint MNLGHBILLGP;

	public const int AMOLCNIOEEN = 7;

	private int CPJOEMAJMIA;

	public const int FDDOPCHFJKM = 8;

	private int HELEKDPCIAD;

	public const int FEEKCFCHHAD = 9;

	private int BIFDNHJFAKA;

	public const int OHLDKHEOLCB = 10;

	private uint BNNEAOPPBPE;

	public const int JEFMOHINGNG = 11;

	private uint LHEOIENIFNH;

	public const int GNKBFDBKOBP = 12;

	private uint GGEHBHAODEP;

	public const int OADFFAELACK = 13;

	private string ODLLDBCGIDJ = "";

	public const int GOJPLNCPPAL = 14;

	private bool EFDKFCGGFLN;

	public const int BIKJNJJBNJK = 15;

	private bool IEEFOIBLJCE;

	public const int KHKOPLNDFLL = 16;

	private bool ILBAJKDENEJ;

	public const int DHMADOPEFAK = 17;

	private int CAIMJDGNLOK;

	public const int FJKIDFOHEOK = 18;

	private static readonly FieldCodec<double> DOCHJDFJDKL = FieldCodec.ForDouble(146u);

	private readonly RepeatedField<double> LNEGFOIEABE = new RepeatedField<double>();

	public const int BLONCLMLLJA = 19;

	private string PJMBPAIOABD = "";

	public const int MDEEHLOJHFF = 20;

	private uint LILIBGNFIKF;

	public const int PJICJNLKIOF = 21;

	private bool LBJOGKNMFEB;

	public const int EIDAJIEOLKP = 22;

	private string KEMPIJNBPMH = "";

	public const int OALIGLEOAHG = 23;

	private string LLBEGGKKCBE = "";

	public const int JDCIMFFLKKB = 24;

	private uint KHGICFPBLJP;

	public const int GDKFDDCMCGA = 25;

	private int FJMIEOOOMEC;

	public const int CIKCONNKFHJ = 26;

	private string EGFJCJMAMJE = "";

	public const int PGEBIDDMLBP = 27;

	private uint FJNIOCBBOJI;

	public const int DJJGDPODOJC = 28;

	private string KIHCBBPBNOB = "";

	public const int NPCHOHIOOKG = 29;

	private bool NBDOHJBKNLL;

	public const int JPNJNCIMCMJ = 30;

	private double MCMODHIHIOA;

	public const int NCPIHJGAPEB = 31;

	private uint PNKGOEOMNOJ;

	public const int NDPJAKIEGIM = 32;

	private static readonly FieldCodec<string> CELMLHONDJK = FieldCodec.ForString(258u);

	private readonly RepeatedField<string> EINEGMNCJCN = new RepeatedField<string>();

	public const int NELDPGHMDKM = 33;

	private string LMONKKFNDID = "";

	public const int DKEGACGGLPC = 34;

	private uint LIHOHFDHKKK;

	[CompilerGenerated]
	private KBFDHNPGHAB HHDCOMKJKJA__BackingField;

	[CompilerGenerated]
	private KBFDHNPGHAB OIGJEDKEHEP__BackingField;

	[CompilerGenerated]
	private Vector3 IKFMAPDFBHB__BackingField;

	[CompilerGenerated]
	private Vector3 DHHLGLCMDME__BackingField;

	[CompilerGenerated]
	private CODGBPCDCNP JFABJMDOBDN__BackingField;

	[CompilerGenerated]
	private string NEFIOJEGBBJ__BackingField = string.Empty;

	[CompilerGenerated]
	private LPOEDEGNELO CBMHHDIOHND__BackingField;

	[DebuggerNonUserCode]
	public static MessageParser<HBNAENDIDKG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ModelConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string AEMIODFJKKJ
	{
		get
		{
			return ICEJGMCDNAD;
		}
		set
		{
			ICEJGMCDNAD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int IOFEFLCDKNN
	{
		get
		{
			return EKGGEGMBLIL;
		}
		set
		{
			EKGGEGMBLIL = value;
		}
	}

	[DebuggerNonUserCode]
	public string GMLPFFILDFK
	{
		get
		{
			return LDMLFOCOBOO;
		}
		set
		{
			LDMLFOCOBOO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MPJEJAKBPIH
	{
		get
		{
			return NBIDOJGIHLL;
		}
		set
		{
			NBIDOJGIHLL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint JLDINKFOIDK
	{
		get
		{
			return MNLGHBILLGP;
		}
		set
		{
			MNLGHBILLGP = value;
		}
	}

	[DebuggerNonUserCode]
	public int FMBAAGGNHHN
	{
		get
		{
			return CPJOEMAJMIA;
		}
		set
		{
			CPJOEMAJMIA = value;
		}
	}

	[DebuggerNonUserCode]
	public int GCKGPEPOGKG
	{
		get
		{
			return HELEKDPCIAD;
		}
		set
		{
			HELEKDPCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	public int OKBONKCEHPE
	{
		get
		{
			return BIFDNHJFAKA;
		}
		set
		{
			BIFDNHJFAKA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AJDNAGJKMMN
	{
		get
		{
			return BNNEAOPPBPE;
		}
		set
		{
			BNNEAOPPBPE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GCAPPLMMMCK
	{
		get
		{
			return LHEOIENIFNH;
		}
		set
		{
			LHEOIENIFNH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OPEILMDEOON
	{
		get
		{
			return GGEHBHAODEP;
		}
		set
		{
			GGEHBHAODEP = value;
		}
	}

	[DebuggerNonUserCode]
	public string EEDIIGNGPEA
	{
		get
		{
			return ODLLDBCGIDJ;
		}
		set
		{
			ODLLDBCGIDJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool BHGIFGCCKJL
	{
		get
		{
			return EFDKFCGGFLN;
		}
		set
		{
			EFDKFCGGFLN = value;
		}
	}

	[DebuggerNonUserCode]
	public bool DPIJHHMFFFL
	{
		get
		{
			return IEEFOIBLJCE;
		}
		set
		{
			IEEFOIBLJCE = value;
		}
	}

	[DebuggerNonUserCode]
	public bool MNFGLBBFAJJ
	{
		get
		{
			return ILBAJKDENEJ;
		}
		set
		{
			ILBAJKDENEJ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EAGIMKMJEDN
	{
		get
		{
			return CAIMJDGNLOK;
		}
		set
		{
			CAIMJDGNLOK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<double> IPMEKCCEODF => LNEGFOIEABE;

	[DebuggerNonUserCode]
	public string EIGPALCHFJA
	{
		get
		{
			return PJMBPAIOABD;
		}
		set
		{
			PJMBPAIOABD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint FFLKFPLDFGF
	{
		get
		{
			return LILIBGNFIKF;
		}
		set
		{
			LILIBGNFIKF = value;
		}
	}

	[DebuggerNonUserCode]
	public bool LNJFPFIEJKP
	{
		get
		{
			return LBJOGKNMFEB;
		}
		set
		{
			LBJOGKNMFEB = value;
		}
	}

	[DebuggerNonUserCode]
	public string HAGLAPOMMFG
	{
		get
		{
			return KEMPIJNBPMH;
		}
		set
		{
			KEMPIJNBPMH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string INEDJLGBPHF
	{
		get
		{
			return LLBEGGKKCBE;
		}
		set
		{
			LLBEGGKKCBE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint IPCLIGOGABJ
	{
		get
		{
			return KHGICFPBLJP;
		}
		set
		{
			KHGICFPBLJP = value;
		}
	}

	[DebuggerNonUserCode]
	public int DDBCMADFLGA
	{
		get
		{
			return FJMIEOOOMEC;
		}
		set
		{
			FJMIEOOOMEC = value;
		}
	}

	[DebuggerNonUserCode]
	public string BIBECHCPKID
	{
		get
		{
			return EGFJCJMAMJE;
		}
		set
		{
			EGFJCJMAMJE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint HGNEHDNOFMH
	{
		get
		{
			return FJNIOCBBOJI;
		}
		set
		{
			FJNIOCBBOJI = value;
		}
	}

	[DebuggerNonUserCode]
	public string CJIMEEDNNDB
	{
		get
		{
			return KIHCBBPBNOB;
		}
		set
		{
			KIHCBBPBNOB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool GCPANNOOBDF
	{
		get
		{
			return NBDOHJBKNLL;
		}
		set
		{
			NBDOHJBKNLL = value;
		}
	}

	[DebuggerNonUserCode]
	public double OFIAJLNMJLD
	{
		get
		{
			return MCMODHIHIOA;
		}
		set
		{
			MCMODHIHIOA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NFHHFDKJPOF
	{
		get
		{
			return PNKGOEOMNOJ;
		}
		set
		{
			PNKGOEOMNOJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> NODAFCJHBBO => EINEGMNCJCN;

	[DebuggerNonUserCode]
	public string MJMAEBPOMEE
	{
		get
		{
			return LMONKKFNDID;
		}
		set
		{
			LMONKKFNDID = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint ALAGKAGKKDN
	{
		get
		{
			return LIHOHFDHKKK;
		}
		set
		{
			LIHOHFDHKKK = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string FPGEFLMBLHH => AEMIODFJKKJ;

	public int JDHLEBIGJJJ => IOFEFLCDKNN;

	public string BEEEBCFONMP => GMLPFFILDFK;

	public string KGBHAIGECNO => MPJEJAKBPIH;

	public uint EMOMGKPLECH => JLDINKFOIDK;

	public int IJKPECMDNHB => FMBAAGGNHHN;

	public int HAJKNIJBLBE => GCKGPEPOGKG;

	public int GCCADNKOPCI => OKBONKCEHPE;

	public uint JKMMDHIIAMO => AJDNAGJKMMN;

	public uint DMIGDKLKFAE => GCAPPLMMMCK;

	public uint EHEMNOHPNOM => OPEILMDEOON;

	public string PMGABCIKCDC => EEDIIGNGPEA;

	public bool LMGCKDPMIHC => BHGIFGCCKJL;

	public bool FCNALHDECKJ => DPIJHHMFFFL;

	public bool AGPKHKCENEC => MNFGLBBFAJJ;

	public int CBJJEGICMGN => EAGIMKMJEDN;

	public RepeatedField<double> KNACOIECKPI => IPMEKCCEODF;

	public string MFOFBFGKMFO => EIGPALCHFJA;

	public uint NOFDIOHPICG => FFLKFPLDFGF;

	public bool NAGHDCFLFLJ => LNJFPFIEJKP;

	public string CCBHNBCDEEE => HAGLAPOMMFG;

	public string BGBBEOAFHIB => INEDJLGBPHF;

	public uint BOIKEFMMAON => IPCLIGOGABJ;

	public int IPFPBFAPPCF => DDBCMADFLGA;

	public string OAEIICFFKOE => BIBECHCPKID;

	public uint MFECNBGKIPE => HGNEHDNOFMH;

	public string NEDOLGGDBED => CJIMEEDNNDB;

	public bool GFGPIBBIIJJ => GCPANNOOBDF;

	public double NIBILLEFLCA => OFIAJLNMJLD;

	public uint NIKEOIENBOC => NFHHFDKJPOF;

	public RepeatedField<string> LEPFNOBMMAA => NODAFCJHBBO;

	public string KHDDFFLJHLP
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0003: ldloc 0 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}
	}

	public uint JPDPPELEEBB => ALAGKAGKKDN;

	public KBFDHNPGHAB FGOGBPGBEAM
	{
		[CompilerGenerated]
		get
		{
			return HHDCOMKJKJA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HHDCOMKJKJA__BackingField = value;
		}
	}

	public KBFDHNPGHAB CECOKMODCMF
	{
		[CompilerGenerated]
		get
		{
			return OIGJEDKEHEP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OIGJEDKEHEP__BackingField = value;
		}
	}

	public Vector3 IMLIPDGHFHP
	{
		[CompilerGenerated]
		get
		{
			return IKFMAPDFBHB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IKFMAPDFBHB__BackingField = value;
		}
	}

	public Vector3 DHIKLJGOBKN
	{
		[CompilerGenerated]
		get
		{
			return DHHLGLCMDME__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DHHLGLCMDME__BackingField = value;
		}
	}

	public string OIHEGFCFBPG => FPGEFLMBLHH;

	public bool OEFBBEPHALG => MFECNBGKIPE == 2;

	public CODGBPCDCNP DACFKFIJNDG
	{
		[CompilerGenerated]
		get
		{
			return JFABJMDOBDN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JFABJMDOBDN__BackingField = value;
		}
	}

	public string FOBBAJEKPEC
	{
		[CompilerGenerated]
		get
		{
			return NEFIOJEGBBJ__BackingField;
		}
		[CompilerGenerated]
		set
		{
			NEFIOJEGBBJ__BackingField = value;
		}
	}

	public string ADDPPNCPGBH
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0003: ldloc 0 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}
	}

	public LPOEDEGNELO KDDDNBBJCIF
	{
		[CompilerGenerated]
		get
		{
			return CBMHHDIOHND__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CBMHHDIOHND__BackingField = value;
		}
	}

	public HBNAENDIDKG HBEGGIDJPLC
	{
		get
		{
			if (NIKEOIENBOC != 0)
			{
				return LKPKEOCIFAI.BFDPMJGGGML.GetDataById(NIKEOIENBOC);
			}
			return this;
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HBNAENDIDKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.AEMIODFJKKJ.Length != 0)
			{
				AEMIODFJKKJ = FAGMGGJEEDO.AEMIODFJKKJ;
			}
			if (FAGMGGJEEDO.IOFEFLCDKNN != 0)
			{
				IOFEFLCDKNN = FAGMGGJEEDO.IOFEFLCDKNN;
			}
			if (FAGMGGJEEDO.GMLPFFILDFK.Length != 0)
			{
				GMLPFFILDFK = FAGMGGJEEDO.GMLPFFILDFK;
			}
			if (FAGMGGJEEDO.MPJEJAKBPIH.Length != 0)
			{
				MPJEJAKBPIH = FAGMGGJEEDO.MPJEJAKBPIH;
			}
			if (FAGMGGJEEDO.JLDINKFOIDK != 0)
			{
				JLDINKFOIDK = FAGMGGJEEDO.JLDINKFOIDK;
			}
			if (FAGMGGJEEDO.FMBAAGGNHHN != 0)
			{
				FMBAAGGNHHN = FAGMGGJEEDO.FMBAAGGNHHN;
			}
			if (FAGMGGJEEDO.GCKGPEPOGKG != 0)
			{
				GCKGPEPOGKG = FAGMGGJEEDO.GCKGPEPOGKG;
			}
			if (FAGMGGJEEDO.OKBONKCEHPE != 0)
			{
				OKBONKCEHPE = FAGMGGJEEDO.OKBONKCEHPE;
			}
			if (FAGMGGJEEDO.AJDNAGJKMMN != 0)
			{
				AJDNAGJKMMN = FAGMGGJEEDO.AJDNAGJKMMN;
			}
			if (FAGMGGJEEDO.GCAPPLMMMCK != 0)
			{
				GCAPPLMMMCK = FAGMGGJEEDO.GCAPPLMMMCK;
			}
			if (FAGMGGJEEDO.OPEILMDEOON != 0)
			{
				OPEILMDEOON = FAGMGGJEEDO.OPEILMDEOON;
			}
			if (FAGMGGJEEDO.EEDIIGNGPEA.Length != 0)
			{
				EEDIIGNGPEA = FAGMGGJEEDO.EEDIIGNGPEA;
			}
			if (FAGMGGJEEDO.BHGIFGCCKJL)
			{
				BHGIFGCCKJL = FAGMGGJEEDO.BHGIFGCCKJL;
			}
			if (FAGMGGJEEDO.DPIJHHMFFFL)
			{
				DPIJHHMFFFL = FAGMGGJEEDO.DPIJHHMFFFL;
			}
			if (FAGMGGJEEDO.MNFGLBBFAJJ)
			{
				MNFGLBBFAJJ = FAGMGGJEEDO.MNFGLBBFAJJ;
			}
			if (FAGMGGJEEDO.EAGIMKMJEDN != 0)
			{
				EAGIMKMJEDN = FAGMGGJEEDO.EAGIMKMJEDN;
			}
			LNEGFOIEABE.Add(FAGMGGJEEDO.LNEGFOIEABE);
			if (FAGMGGJEEDO.EIGPALCHFJA.Length != 0)
			{
				EIGPALCHFJA = FAGMGGJEEDO.EIGPALCHFJA;
			}
			if (FAGMGGJEEDO.FFLKFPLDFGF != 0)
			{
				FFLKFPLDFGF = FAGMGGJEEDO.FFLKFPLDFGF;
			}
			if (FAGMGGJEEDO.LNJFPFIEJKP)
			{
				LNJFPFIEJKP = FAGMGGJEEDO.LNJFPFIEJKP;
			}
			if (FAGMGGJEEDO.HAGLAPOMMFG.Length != 0)
			{
				HAGLAPOMMFG = FAGMGGJEEDO.HAGLAPOMMFG;
			}
			if (FAGMGGJEEDO.INEDJLGBPHF.Length != 0)
			{
				INEDJLGBPHF = FAGMGGJEEDO.INEDJLGBPHF;
			}
			if (FAGMGGJEEDO.IPCLIGOGABJ != 0)
			{
				IPCLIGOGABJ = FAGMGGJEEDO.IPCLIGOGABJ;
			}
			if (FAGMGGJEEDO.DDBCMADFLGA != 0)
			{
				DDBCMADFLGA = FAGMGGJEEDO.DDBCMADFLGA;
			}
			if (FAGMGGJEEDO.BIBECHCPKID.Length != 0)
			{
				BIBECHCPKID = FAGMGGJEEDO.BIBECHCPKID;
			}
			if (FAGMGGJEEDO.HGNEHDNOFMH != 0)
			{
				HGNEHDNOFMH = FAGMGGJEEDO.HGNEHDNOFMH;
			}
			if (FAGMGGJEEDO.CJIMEEDNNDB.Length != 0)
			{
				CJIMEEDNNDB = FAGMGGJEEDO.CJIMEEDNNDB;
			}
			if (FAGMGGJEEDO.GCPANNOOBDF)
			{
				GCPANNOOBDF = FAGMGGJEEDO.GCPANNOOBDF;
			}
			if (FAGMGGJEEDO.OFIAJLNMJLD != 0.0)
			{
				OFIAJLNMJLD = FAGMGGJEEDO.OFIAJLNMJLD;
			}
			if (FAGMGGJEEDO.NFHHFDKJPOF != 0)
			{
				NFHHFDKJPOF = FAGMGGJEEDO.NFHHFDKJPOF;
			}
			EINEGMNCJCN.Add(FAGMGGJEEDO.EINEGMNCJCN);
			if (FAGMGGJEEDO.MJMAEBPOMEE.Length != 0)
			{
				MJMAEBPOMEE = FAGMGGJEEDO.MJMAEBPOMEE;
			}
			if (FAGMGGJEEDO.ALAGKAGKKDN != 0)
			{
				ALAGKAGKKDN = FAGMGGJEEDO.ALAGKAGKKDN;
			}
		}
	}

	public string IHOPFHFDILB(uint MFEDIPDEJIO)
	{
		if (LEPFNOBMMAA.Length >= MFEDIPDEJIO && MFEDIPDEJIO != 0)
		{
			return FPGEFLMBLHH + LEPFNOBMMAA[(int)(MFEDIPDEJIO - 1)];
		}
		return FPGEFLMBLHH;
	}

	[DebuggerNonUserCode]
	public HBNAENDIDKG()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HBNAENDIDKG);
	}

	public HGDAPNHKOBM DJLBNPHAHOE()
	{
		HBNAENDIDKG hBNAENDIDKG = Clone();
		hBNAENDIDKG.Init();
		return hBNAENDIDKG;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			num ^= AEMIODFJKKJ.GetHashCode();
		}
		if (IOFEFLCDKNN != 0)
		{
			num ^= IOFEFLCDKNN.GetHashCode();
		}
		if (GMLPFFILDFK.Length != 0)
		{
			num ^= GMLPFFILDFK.GetHashCode();
		}
		if (MPJEJAKBPIH.Length != 0)
		{
			num ^= MPJEJAKBPIH.GetHashCode();
		}
		if (JLDINKFOIDK != 0)
		{
			num ^= JLDINKFOIDK.GetHashCode();
		}
		if (FMBAAGGNHHN != 0)
		{
			num ^= FMBAAGGNHHN.GetHashCode();
		}
		if (GCKGPEPOGKG != 0)
		{
			num ^= GCKGPEPOGKG.GetHashCode();
		}
		if (OKBONKCEHPE != 0)
		{
			num ^= OKBONKCEHPE.GetHashCode();
		}
		if (AJDNAGJKMMN != 0)
		{
			num ^= AJDNAGJKMMN.GetHashCode();
		}
		if (GCAPPLMMMCK != 0)
		{
			num ^= GCAPPLMMMCK.GetHashCode();
		}
		if (OPEILMDEOON != 0)
		{
			num ^= OPEILMDEOON.GetHashCode();
		}
		if (EEDIIGNGPEA.Length != 0)
		{
			num ^= EEDIIGNGPEA.GetHashCode();
		}
		if (BHGIFGCCKJL)
		{
			num ^= BHGIFGCCKJL.GetHashCode();
		}
		if (DPIJHHMFFFL)
		{
			num ^= DPIJHHMFFFL.GetHashCode();
		}
		if (MNFGLBBFAJJ)
		{
			num ^= MNFGLBBFAJJ.GetHashCode();
		}
		if (EAGIMKMJEDN != 0)
		{
			num ^= EAGIMKMJEDN.GetHashCode();
		}
		num ^= LNEGFOIEABE.GetHashCode();
		if (EIGPALCHFJA.Length != 0)
		{
			num ^= EIGPALCHFJA.GetHashCode();
		}
		if (FFLKFPLDFGF != 0)
		{
			num ^= FFLKFPLDFGF.GetHashCode();
		}
		if (LNJFPFIEJKP)
		{
			num ^= LNJFPFIEJKP.GetHashCode();
		}
		if (HAGLAPOMMFG.Length != 0)
		{
			num ^= HAGLAPOMMFG.GetHashCode();
		}
		if (INEDJLGBPHF.Length != 0)
		{
			num ^= INEDJLGBPHF.GetHashCode();
		}
		if (IPCLIGOGABJ != 0)
		{
			num ^= IPCLIGOGABJ.GetHashCode();
		}
		if (DDBCMADFLGA != 0)
		{
			num ^= DDBCMADFLGA.GetHashCode();
		}
		if (BIBECHCPKID.Length != 0)
		{
			num ^= BIBECHCPKID.GetHashCode();
		}
		if (HGNEHDNOFMH != 0)
		{
			num ^= HGNEHDNOFMH.GetHashCode();
		}
		if (CJIMEEDNNDB.Length != 0)
		{
			num ^= CJIMEEDNNDB.GetHashCode();
		}
		if (GCPANNOOBDF)
		{
			num ^= GCPANNOOBDF.GetHashCode();
		}
		if (OFIAJLNMJLD != 0.0)
		{
			num ^= OFIAJLNMJLD.GetHashCode();
		}
		if (NFHHFDKJPOF != 0)
		{
			num ^= NFHHFDKJPOF.GetHashCode();
		}
		num ^= EINEGMNCJCN.GetHashCode();
		if (MJMAEBPOMEE.Length != 0)
		{
			num ^= MJMAEBPOMEE.GetHashCode();
		}
		if (ALAGKAGKKDN != 0)
		{
			num ^= ALAGKAGKKDN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AEMIODFJKKJ);
		}
		if (IOFEFLCDKNN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IOFEFLCDKNN);
		}
		if (GMLPFFILDFK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GMLPFFILDFK);
		}
		if (MPJEJAKBPIH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MPJEJAKBPIH);
		}
		if (JLDINKFOIDK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JLDINKFOIDK);
		}
		if (FMBAAGGNHHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FMBAAGGNHHN);
		}
		if (GCKGPEPOGKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GCKGPEPOGKG);
		}
		if (OKBONKCEHPE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OKBONKCEHPE);
		}
		if (AJDNAGJKMMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AJDNAGJKMMN);
		}
		if (GCAPPLMMMCK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GCAPPLMMMCK);
		}
		if (OPEILMDEOON != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OPEILMDEOON);
		}
		if (EEDIIGNGPEA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EEDIIGNGPEA);
		}
		if (BHGIFGCCKJL)
		{
			num += 2;
		}
		if (DPIJHHMFFFL)
		{
			num += 2;
		}
		if (MNFGLBBFAJJ)
		{
			num += 3;
		}
		if (EAGIMKMJEDN != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(EAGIMKMJEDN);
		}
		num += LNEGFOIEABE.CalculateSize(DOCHJDFJDKL);
		if (EIGPALCHFJA.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(EIGPALCHFJA);
		}
		if (FFLKFPLDFGF != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(FFLKFPLDFGF);
		}
		if (LNJFPFIEJKP)
		{
			num += 3;
		}
		if (HAGLAPOMMFG.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(HAGLAPOMMFG);
		}
		if (INEDJLGBPHF.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(INEDJLGBPHF);
		}
		if (IPCLIGOGABJ != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(IPCLIGOGABJ);
		}
		if (DDBCMADFLGA != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DDBCMADFLGA);
		}
		if (BIBECHCPKID.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BIBECHCPKID);
		}
		if (HGNEHDNOFMH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(HGNEHDNOFMH);
		}
		if (CJIMEEDNNDB.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(CJIMEEDNNDB);
		}
		if (GCPANNOOBDF)
		{
			num += 3;
		}
		if (OFIAJLNMJLD != 0.0)
		{
			num += 10;
		}
		if (NFHHFDKJPOF != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NFHHFDKJPOF);
		}
		num += EINEGMNCJCN.CalculateSize(CELMLHONDJK);
		if (MJMAEBPOMEE.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(MJMAEBPOMEE);
		}
		if (ALAGKAGKKDN != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(ALAGKAGKKDN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(HBNAENDIDKG FAGMGGJEEDO)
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
		if (AEMIODFJKKJ != FAGMGGJEEDO.AEMIODFJKKJ)
		{
			return false;
		}
		if (IOFEFLCDKNN != FAGMGGJEEDO.IOFEFLCDKNN)
		{
			return false;
		}
		if (GMLPFFILDFK != FAGMGGJEEDO.GMLPFFILDFK)
		{
			return false;
		}
		if (MPJEJAKBPIH != FAGMGGJEEDO.MPJEJAKBPIH)
		{
			return false;
		}
		if (JLDINKFOIDK != FAGMGGJEEDO.JLDINKFOIDK)
		{
			return false;
		}
		if (FMBAAGGNHHN != FAGMGGJEEDO.FMBAAGGNHHN)
		{
			return false;
		}
		if (GCKGPEPOGKG != FAGMGGJEEDO.GCKGPEPOGKG)
		{
			return false;
		}
		if (OKBONKCEHPE != FAGMGGJEEDO.OKBONKCEHPE)
		{
			return false;
		}
		if (AJDNAGJKMMN != FAGMGGJEEDO.AJDNAGJKMMN)
		{
			return false;
		}
		if (GCAPPLMMMCK != FAGMGGJEEDO.GCAPPLMMMCK)
		{
			return false;
		}
		if (OPEILMDEOON != FAGMGGJEEDO.OPEILMDEOON)
		{
			return false;
		}
		if (EEDIIGNGPEA != FAGMGGJEEDO.EEDIIGNGPEA)
		{
			return false;
		}
		if (BHGIFGCCKJL != FAGMGGJEEDO.BHGIFGCCKJL)
		{
			return false;
		}
		if (DPIJHHMFFFL != FAGMGGJEEDO.DPIJHHMFFFL)
		{
			return false;
		}
		if (MNFGLBBFAJJ != FAGMGGJEEDO.MNFGLBBFAJJ)
		{
			return false;
		}
		if (EAGIMKMJEDN != FAGMGGJEEDO.EAGIMKMJEDN)
		{
			return false;
		}
		if (!LNEGFOIEABE.Equals(FAGMGGJEEDO.LNEGFOIEABE))
		{
			return false;
		}
		if (EIGPALCHFJA != FAGMGGJEEDO.EIGPALCHFJA)
		{
			return false;
		}
		if (FFLKFPLDFGF != FAGMGGJEEDO.FFLKFPLDFGF)
		{
			return false;
		}
		if (LNJFPFIEJKP != FAGMGGJEEDO.LNJFPFIEJKP)
		{
			return false;
		}
		if (HAGLAPOMMFG != FAGMGGJEEDO.HAGLAPOMMFG)
		{
			return false;
		}
		if (INEDJLGBPHF != FAGMGGJEEDO.INEDJLGBPHF)
		{
			return false;
		}
		if (IPCLIGOGABJ != FAGMGGJEEDO.IPCLIGOGABJ)
		{
			return false;
		}
		if (DDBCMADFLGA != FAGMGGJEEDO.DDBCMADFLGA)
		{
			return false;
		}
		if (BIBECHCPKID != FAGMGGJEEDO.BIBECHCPKID)
		{
			return false;
		}
		if (HGNEHDNOFMH != FAGMGGJEEDO.HGNEHDNOFMH)
		{
			return false;
		}
		if (CJIMEEDNNDB != FAGMGGJEEDO.CJIMEEDNNDB)
		{
			return false;
		}
		if (GCPANNOOBDF != FAGMGGJEEDO.GCPANNOOBDF)
		{
			return false;
		}
		if (OFIAJLNMJLD != FAGMGGJEEDO.OFIAJLNMJLD)
		{
			return false;
		}
		if (NFHHFDKJPOF != FAGMGGJEEDO.NFHHFDKJPOF)
		{
			return false;
		}
		if (!EINEGMNCJCN.Equals(FAGMGGJEEDO.EINEGMNCJCN))
		{
			return false;
		}
		if (MJMAEBPOMEE != FAGMGGJEEDO.MJMAEBPOMEE)
		{
			return false;
		}
		if (ALAGKAGKKDN != FAGMGGJEEDO.ALAGKAGKKDN)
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

	public void Init()
	{
		FGOGBPGBEAM = (KBFDHNPGHAB)HAJKNIJBLBE;
		CECOKMODCMF = (KBFDHNPGHAB)GCCADNKOPCI;
		DACFKFIJNDG = (CODGBPCDCNP)JLDINKFOIDK;
		if (!string.IsNullOrEmpty(BEEEBCFONMP))
		{
			IMLIPDGHFHP = CICBDNJLIBA.OKJAINPAFEM(BEEEBCFONMP) * 0.001f;
		}
		else
		{
			IMLIPDGHFHP = Vector3.one;
		}
		if (!string.IsNullOrEmpty(KGBHAIGECNO))
		{
			DHIKLJGOBKN = CICBDNJLIBA.OKJAINPAFEM(KGBHAIGECNO) * 0.001f;
		}
		else
		{
			DHIKLJGOBKN = Vector3.one;
		}
		if (!string.IsNullOrEmpty(BIBECHCPKID))
		{
			string[] array = BIBECHCPKID.Split(FOLNGIKNDAM.DLOCGCPIOLD);
			if (array.Length != 0 && int.TryParse(array[0], out var result) && result == 1)
			{
				KDDDNBBJCIF = new MJFNCGPAOPM();
				KDDDNBBJCIF.LPGHBBNLIFA(result, array);
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public HBNAENDIDKG(HBNAENDIDKG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ICEJGMCDNAD = FAGMGGJEEDO.ICEJGMCDNAD;
		EKGGEGMBLIL = FAGMGGJEEDO.EKGGEGMBLIL;
		LDMLFOCOBOO = FAGMGGJEEDO.LDMLFOCOBOO;
		NBIDOJGIHLL = FAGMGGJEEDO.NBIDOJGIHLL;
		MNLGHBILLGP = FAGMGGJEEDO.MNLGHBILLGP;
		CPJOEMAJMIA = FAGMGGJEEDO.CPJOEMAJMIA;
		HELEKDPCIAD = FAGMGGJEEDO.HELEKDPCIAD;
		BIFDNHJFAKA = FAGMGGJEEDO.BIFDNHJFAKA;
		BNNEAOPPBPE = FAGMGGJEEDO.BNNEAOPPBPE;
		LHEOIENIFNH = FAGMGGJEEDO.LHEOIENIFNH;
		GGEHBHAODEP = FAGMGGJEEDO.GGEHBHAODEP;
		ODLLDBCGIDJ = FAGMGGJEEDO.ODLLDBCGIDJ;
		EFDKFCGGFLN = FAGMGGJEEDO.EFDKFCGGFLN;
		IEEFOIBLJCE = FAGMGGJEEDO.IEEFOIBLJCE;
		ILBAJKDENEJ = FAGMGGJEEDO.ILBAJKDENEJ;
		CAIMJDGNLOK = FAGMGGJEEDO.CAIMJDGNLOK;
		LNEGFOIEABE = FAGMGGJEEDO.LNEGFOIEABE.Clone();
		PJMBPAIOABD = FAGMGGJEEDO.PJMBPAIOABD;
		LILIBGNFIKF = FAGMGGJEEDO.LILIBGNFIKF;
		LBJOGKNMFEB = FAGMGGJEEDO.LBJOGKNMFEB;
		KEMPIJNBPMH = FAGMGGJEEDO.KEMPIJNBPMH;
		LLBEGGKKCBE = FAGMGGJEEDO.LLBEGGKKCBE;
		KHGICFPBLJP = FAGMGGJEEDO.KHGICFPBLJP;
		FJMIEOOOMEC = FAGMGGJEEDO.FJMIEOOOMEC;
		EGFJCJMAMJE = FAGMGGJEEDO.EGFJCJMAMJE;
		FJNIOCBBOJI = FAGMGGJEEDO.FJNIOCBBOJI;
		KIHCBBPBNOB = FAGMGGJEEDO.KIHCBBPBNOB;
		NBDOHJBKNLL = FAGMGGJEEDO.NBDOHJBKNLL;
		MCMODHIHIOA = FAGMGGJEEDO.MCMODHIHIOA;
		PNKGOEOMNOJ = FAGMGGJEEDO.PNKGOEOMNOJ;
		EINEGMNCJCN = FAGMGGJEEDO.EINEGMNCJCN.Clone();
		LMONKKFNDID = FAGMGGJEEDO.LMONKKFNDID;
		LIHOHFDHKKK = FAGMGGJEEDO.LIHOHFDHKKK;
	}

	[DebuggerNonUserCode]
	public HBNAENDIDKG Clone()
	{
		return new HBNAENDIDKG(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(AEMIODFJKKJ);
		}
		if (IOFEFLCDKNN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(IOFEFLCDKNN);
		}
		if (GMLPFFILDFK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(GMLPFFILDFK);
		}
		if (MPJEJAKBPIH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(MPJEJAKBPIH);
		}
		if (JLDINKFOIDK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JLDINKFOIDK);
		}
		if (FMBAAGGNHHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(FMBAAGGNHHN);
		}
		if (GCKGPEPOGKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt32(GCKGPEPOGKG);
		}
		if (OKBONKCEHPE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteInt32(OKBONKCEHPE);
		}
		if (AJDNAGJKMMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(AJDNAGJKMMN);
		}
		if (GCAPPLMMMCK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(GCAPPLMMMCK);
		}
		if (OPEILMDEOON != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(OPEILMDEOON);
		}
		if (EEDIIGNGPEA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteString(EEDIIGNGPEA);
		}
		if (BHGIFGCCKJL)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteBool(BHGIFGCCKJL);
		}
		if (DPIJHHMFFFL)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteBool(DPIJHHMFFFL);
		}
		if (MNFGLBBFAJJ)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteBool(MNFGLBBFAJJ);
		}
		if (EAGIMKMJEDN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteInt32(EAGIMKMJEDN);
		}
		LNEGFOIEABE.WriteTo(PIDKCNDGKEF, DOCHJDFJDKL);
		if (EIGPALCHFJA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(154, 1);
			PIDKCNDGKEF.WriteString(EIGPALCHFJA);
		}
		if (FFLKFPLDFGF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteUInt32(FFLKFPLDFGF);
		}
		if (LNJFPFIEJKP)
		{
			PIDKCNDGKEF.WriteRawTag(168, 1);
			PIDKCNDGKEF.WriteBool(LNJFPFIEJKP);
		}
		if (HAGLAPOMMFG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(178, 1);
			PIDKCNDGKEF.WriteString(HAGLAPOMMFG);
		}
		if (INEDJLGBPHF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(186, 1);
			PIDKCNDGKEF.WriteString(INEDJLGBPHF);
		}
		if (IPCLIGOGABJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 1);
			PIDKCNDGKEF.WriteUInt32(IPCLIGOGABJ);
		}
		if (DDBCMADFLGA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(200, 1);
			PIDKCNDGKEF.WriteInt32(DDBCMADFLGA);
		}
		if (BIBECHCPKID.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(210, 1);
			PIDKCNDGKEF.WriteString(BIBECHCPKID);
		}
		if (HGNEHDNOFMH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(216, 1);
			PIDKCNDGKEF.WriteUInt32(HGNEHDNOFMH);
		}
		if (CJIMEEDNNDB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(226, 1);
			PIDKCNDGKEF.WriteString(CJIMEEDNNDB);
		}
		if (GCPANNOOBDF)
		{
			PIDKCNDGKEF.WriteRawTag(232, 1);
			PIDKCNDGKEF.WriteBool(GCPANNOOBDF);
		}
		if (OFIAJLNMJLD != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(241, 1);
			PIDKCNDGKEF.WriteDouble(OFIAJLNMJLD);
		}
		if (NFHHFDKJPOF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(248, 1);
			PIDKCNDGKEF.WriteUInt32(NFHHFDKJPOF);
		}
		EINEGMNCJCN.WriteTo(PIDKCNDGKEF, CELMLHONDJK);
		if (MJMAEBPOMEE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(138, 2);
			PIDKCNDGKEF.WriteString(MJMAEBPOMEE);
		}
		if (ALAGKAGKKDN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 2);
			PIDKCNDGKEF.WriteUInt32(ALAGKAGKKDN);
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
				AEMIODFJKKJ = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				IOFEFLCDKNN = NJLELAOLJLP.ReadInt32();
				break;
			case 34u:
				GMLPFFILDFK = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				MPJEJAKBPIH = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				JLDINKFOIDK = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				FMBAAGGNHHN = NJLELAOLJLP.ReadInt32();
				break;
			case 64u:
				GCKGPEPOGKG = NJLELAOLJLP.ReadInt32();
				break;
			case 72u:
				OKBONKCEHPE = NJLELAOLJLP.ReadInt32();
				break;
			case 80u:
				AJDNAGJKMMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				GCAPPLMMMCK = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				OPEILMDEOON = NJLELAOLJLP.ReadUInt32();
				break;
			case 106u:
				EEDIIGNGPEA = NJLELAOLJLP.ReadString();
				break;
			case 112u:
				BHGIFGCCKJL = NJLELAOLJLP.ReadBool();
				break;
			case 120u:
				DPIJHHMFFFL = NJLELAOLJLP.ReadBool();
				break;
			case 128u:
				MNFGLBBFAJJ = NJLELAOLJLP.ReadBool();
				break;
			case 136u:
				EAGIMKMJEDN = NJLELAOLJLP.ReadInt32();
				break;
			case 145u:
			case 146u:
				LNEGFOIEABE.AddEntriesFrom(NJLELAOLJLP, DOCHJDFJDKL);
				break;
			case 154u:
				EIGPALCHFJA = NJLELAOLJLP.ReadString();
				break;
			case 160u:
				FFLKFPLDFGF = NJLELAOLJLP.ReadUInt32();
				break;
			case 168u:
				LNJFPFIEJKP = NJLELAOLJLP.ReadBool();
				break;
			case 178u:
				HAGLAPOMMFG = NJLELAOLJLP.ReadString();
				break;
			case 186u:
				INEDJLGBPHF = NJLELAOLJLP.ReadString();
				break;
			case 192u:
				IPCLIGOGABJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 200u:
				DDBCMADFLGA = NJLELAOLJLP.ReadInt32();
				break;
			case 210u:
				BIBECHCPKID = NJLELAOLJLP.ReadString();
				break;
			case 216u:
				HGNEHDNOFMH = NJLELAOLJLP.ReadUInt32();
				break;
			case 226u:
				CJIMEEDNNDB = NJLELAOLJLP.ReadString();
				break;
			case 232u:
				GCPANNOOBDF = NJLELAOLJLP.ReadBool();
				break;
			case 241u:
				OFIAJLNMJLD = NJLELAOLJLP.ReadDouble();
				break;
			case 248u:
				NFHHFDKJPOF = NJLELAOLJLP.ReadUInt32();
				break;
			case 258u:
				EINEGMNCJCN.AddEntriesFrom(NJLELAOLJLP, CELMLHONDJK);
				break;
			case 266u:
				MJMAEBPOMEE = NJLELAOLJLP.ReadString();
				break;
			case 272u:
				ALAGKAGKKDN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
