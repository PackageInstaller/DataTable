using System.Runtime.CompilerServices;
using CommonFrameWork;

public sealed class DNKJAAMJPIM
{
	[CompilerGenerated]
	private uint KBJKMABMGCE__BackingField;

	[CompilerGenerated]
	private uint GJEBKDCFHKN__BackingField;

	[CompilerGenerated]
	private uint AEDGMBJEGON__BackingField;

	[CompilerGenerated]
	private uint KGCPCHDBEKK__BackingField;

	[CompilerGenerated]
	private HGMCBKNLAEM JOEAHPKNLIK__BackingField;

	[CompilerGenerated]
	private uint OPDCGLJGCIN__BackingField;

	[CompilerGenerated]
	private uint KMFDFGCLFKL__BackingField;

	[CompilerGenerated]
	private IJBPHFMEBMH BFHJOHOOHPL__BackingField;

	[CompilerGenerated]
	private bool GNKJPEHECBI__BackingField;

	[CompilerGenerated]
	private uint LLBGJIOFMHJ__BackingField;

	public uint OMPKIALFHKL
	{
		[CompilerGenerated]
		get
		{
			return KBJKMABMGCE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KBJKMABMGCE__BackingField = value;
		}
	}

	public uint HOHEFNPLCLH
	{
		[CompilerGenerated]
		get
		{
			return GJEBKDCFHKN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GJEBKDCFHKN__BackingField = value;
		}
	}

	public uint HPHLNJKNOOL
	{
		[CompilerGenerated]
		get
		{
			return AEDGMBJEGON__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AEDGMBJEGON__BackingField = value;
		}
	}

	public uint BJBBGOFLBJE
	{
		[CompilerGenerated]
		get
		{
			return KGCPCHDBEKK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KGCPCHDBEKK__BackingField = value;
		}
	}

	public HGMCBKNLAEM HGMCBKNLAEM
	{
		[CompilerGenerated]
		get
		{
			return JOEAHPKNLIK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JOEAHPKNLIK__BackingField = value;
		}
	}

	public uint OKKOOLHAJIJ
	{
		[CompilerGenerated]
		get
		{
			return OPDCGLJGCIN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OPDCGLJGCIN__BackingField = value;
		}
	}

	public uint HJAMBANEMFE
	{
		[CompilerGenerated]
		get
		{
			return KMFDFGCLFKL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KMFDFGCLFKL__BackingField = value;
		}
	}

	public IJBPHFMEBMH FKFNMLMJDPM
	{
		[CompilerGenerated]
		get
		{
			return BFHJOHOOHPL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BFHJOHOOHPL__BackingField = value;
		}
	}

	public bool PDGPAEAIEKP
	{
		[CompilerGenerated]
		get
		{
			return GNKJPEHECBI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GNKJPEHECBI__BackingField = value;
		}
	}

	public uint IKFEJIEOGIP
	{
		[CompilerGenerated]
		get
		{
			return LLBGJIOFMHJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LLBGJIOFMHJ__BackingField = value;
		}
	}

	public static DNKJAAMJPIM DKENHNNPACL(uint GLMHFKJLMDP, GDHAKPPDOJN IBIPAFIJHCC)
	{
		if (IBIPAFIJHCC != null && IBIPAFIJHCC.OMPKIALFHKL != 0)
		{
			GLMHFKJLMDP = IBIPAFIJHCC.OMPKIALFHKL;
		}
		uint num = 0u;
		NJEDNGHNLKB nJEDNGHNLKB = Singleton<MHJIIPMGNOD>.Instance.EBHGMHPHHAE(GLMHFKJLMDP, out var _);
		if (nJEDNGHNLKB != null)
		{
			num = nJEDNGHNLKB.LPPNHNIELOA;
		}
		if (num == 0)
		{
			num = CIILIOOKDNI(GLMHFKJLMDP);
		}
		uint num2 = IBIPAFIJHCC?.LMDNLBCMGBO ?? 0;
		if (num2 == 0)
		{
			num2 = HJEFDFIAPFI(GLMHFKJLMDP);
		}
		uint num3 = IBIPAFIJHCC?.HJAMBANEMFE ?? 0;
		if (num3 == 0)
		{
			num3 = EBKAJJHOAJN(GLMHFKJLMDP, num2);
		}
		ILPIGFJILNI(GLMHFKJLMDP, out var AGMMNCLNAHG, out var FPCNONMLGJO);
		uint num4 = MHJIIPMGNOD.EPINDELAGBF(num);
		HGMCBKNLAEM iMBDBDFDNLH = null;
		uint num5 = IBIPAFIJHCC?.CMNLKANEFNO ?? 0;
		if (num5 == 0)
		{
			CKDBDGAELKE dataById = LKPKEOCIFAI.LJMPJECCEHB.GetDataById(num, ignoreEmpty: true);
			if (dataById != null)
			{
				num5 = dataById.HPCACJFFBEO;
			}
		}
		if (num5 != 0 && num4 != 0)
		{
			iMBDBDFDNLH = new HGMCBKNLAEM(num4, null, null, HOLJOACHMPG: true, num5);
		}
		return new DNKJAAMJPIM
		{
			OMPKIALFHKL = GLMHFKJLMDP,
			HOHEFNPLCLH = num,
			HPHLNJKNOOL = num4,
			BJBBGOFLBJE = num5,
			HGMCBKNLAEM = iMBDBDFDNLH,
			OKKOOLHAJIJ = num2,
			HJAMBANEMFE = num3,
			FKFNMLMJDPM = IJBPHFMEBMH.Fight,
			PDGPAEAIEKP = AGMMNCLNAHG,
			IKFEJIEOGIP = FPCNONMLGJO
		};
	}

	private static uint HJEFDFIAPFI(uint GLMHFKJLMDP)
	{
		return LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP)?.LOOJIMMPAKK ?? 0;
	}

	private static void ILPIGFJILNI(uint GLMHFKJLMDP, out bool AGMMNCLNAHG, out uint FPCNONMLGJO)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP) ?? Singleton<JPNCPBHPNLA>.Instance.DLHPIHMPJFI(GLMHFKJLMDP);
		if (eOICOPLMKAL == null)
		{
			AGMMNCLNAHG = false;
			FPCNONMLGJO = 0u;
		}
		else
		{
			AGMMNCLNAHG = eOICOPLMKAL.JMHBABDFIPA() != EOICOPLMKAL.PJKOHEKBGBE.None;
			FPCNONMLGJO = eOICOPLMKAL.OCKHIGMCDLE;
		}
	}

	private static uint EBKAJJHOAJN(uint GLMHFKJLMDP, uint NLCJHAFHLMG)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public DNKJAAMJPIM()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private static uint CIILIOOKDNI(uint GLMHFKJLMDP)
	{
		LKMMKJBBGOL dataById = LKPKEOCIFAI.GEMJPDLAIME.GetDataById(GLMHFKJLMDP);
		if (dataById != null && dataById.LAPDNOAAILM != 0)
		{
			return dataById.LAPDNOAAILM;
		}
		return LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP)?.FBCJAAKEGHB ?? 0;
	}

	public bool PKDGCLHIGJO(DNKJAAMJPIM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null && OMPKIALFHKL == FAGMGGJEEDO.OMPKIALFHKL && HOHEFNPLCLH == FAGMGGJEEDO.HOHEFNPLCLH && HPHLNJKNOOL == FAGMGGJEEDO.HPHLNJKNOOL && BJBBGOFLBJE == FAGMGGJEEDO.BJBBGOFLBJE && object.Equals(HGMCBKNLAEM, FAGMGGJEEDO.HGMCBKNLAEM) && OKKOOLHAJIJ == FAGMGGJEEDO.OKKOOLHAJIJ && HJAMBANEMFE == FAGMGGJEEDO.HJAMBANEMFE && FKFNMLMJDPM == FAGMGGJEEDO.FKFNMLMJDPM && PDGPAEAIEKP == FAGMGGJEEDO.PDGPAEAIEKP)
		{
			return IKFEJIEOGIP == FAGMGGJEEDO.IKFEJIEOGIP;
		}
		return false;
	}
}
