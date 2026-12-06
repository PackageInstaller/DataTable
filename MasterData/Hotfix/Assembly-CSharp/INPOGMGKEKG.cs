using System.Runtime.CompilerServices;
using Google.Protobuf.Collections;

public sealed class INPOGMGKEKG
{
	[CompilerGenerated]
	private ADMOHHHBPKL CCHELNGHJFD__BackingField;

	[CompilerGenerated]
	private uint LCEDFAGFGBK__BackingField;

	[CompilerGenerated]
	private uint GCLDJBJNIFP__BackingField;

	[CompilerGenerated]
	private bool BJBHKADGNFG__BackingField;

	[CompilerGenerated]
	private bool DOPDKPKCMFF__BackingField;

	[CompilerGenerated]
	private uint HEGBCGJCBHO__BackingField;

	[CompilerGenerated]
	private NODFEJPDEFA LGFOEOGBKMK__BackingField;

	[CompilerGenerated]
	private uint NBAMNMGICLF__BackingField;

	[CompilerGenerated]
	private uint FDNBOAECCKP__BackingField;

	public ADMOHHHBPKL IADFPNDOMEK
	{
		[CompilerGenerated]
		get
		{
			return CCHELNGHJFD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CCHELNGHJFD__BackingField = value;
		}
	}

	public uint NIGNAOPNOIE
	{
		[CompilerGenerated]
		get
		{
			return LCEDFAGFGBK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LCEDFAGFGBK__BackingField = value;
		}
	}

	public uint JIHMJKMMILL
	{
		[CompilerGenerated]
		get
		{
			return GCLDJBJNIFP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GCLDJBJNIFP__BackingField = value;
		}
	}

	public bool IGBHOCONEEK
	{
		[CompilerGenerated]
		get
		{
			return BJBHKADGNFG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BJBHKADGNFG__BackingField = value;
		}
	}

	public bool HEKNKKLAOLI
	{
		[CompilerGenerated]
		get
		{
			return DOPDKPKCMFF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DOPDKPKCMFF__BackingField = value;
		}
	}

	public uint OFCHBADIANN
	{
		[CompilerGenerated]
		get
		{
			return HEGBCGJCBHO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HEGBCGJCBHO__BackingField = value;
		}
	}

	public NODFEJPDEFA BIJHFJJLPGK
	{
		[CompilerGenerated]
		get
		{
			return LGFOEOGBKMK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LGFOEOGBKMK__BackingField = value;
		}
	}

	public uint PHCJHHIGEBE
	{
		[CompilerGenerated]
		get
		{
			return NBAMNMGICLF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NBAMNMGICLF__BackingField = value;
		}
	}

	public uint CKDGFNDIMMN
	{
		[CompilerGenerated]
		get
		{
			return FDNBOAECCKP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FDNBOAECCKP__BackingField = value;
		}
	}

	public void PKBKGFGNFBL(GNJFJGLFFEK MBAECJPKLLA, bool IGFDKGHPMNP, bool OEGCNIKIGCE, uint PKLHLHFFCLD, uint OBMKCAOMOMH, NODFEJPDEFA HOEMBIBGEPF)
	{
		PKBKGFGNFBL(ADMOHHHBPKL.DarkZone, MBAECJPKLLA.NIGNAOPNOIE, MBAECJPKLLA.JIHMJKMMILL, IGFDKGHPMNP, OEGCNIKIGCE, PKLHLHFFCLD, OBMKCAOMOMH, HOEMBIBGEPF);
	}

	public void PKBKGFGNFBL(ADMOHHHBPKL INDEKEJGNPI, uint DONIJOKCEHD, uint DDDBJCFCICI, bool IGFDKGHPMNP, bool OEGCNIKIGCE, uint PKLHLHFFCLD, uint OBMKCAOMOMH = 0u, NODFEJPDEFA HOEMBIBGEPF = NODFEJPDEFA.DzDefault)
	{
		IADFPNDOMEK = INDEKEJGNPI;
		NIGNAOPNOIE = DONIJOKCEHD;
		JIHMJKMMILL = DDDBJCFCICI;
		IGBHOCONEEK = IGFDKGHPMNP;
		HEKNKKLAOLI = OEGCNIKIGCE;
		OFCHBADIANN = PKLHLHFFCLD;
		PHCJHHIGEBE = OBMKCAOMOMH;
		BIJHFJJLPGK = HOEMBIBGEPF;
		CKDGFNDIMMN = 0u;
	}

	public void HIEEPMPIBJD()
	{
		NIGNAOPNOIE = 0u;
		JIHMJKMMILL = 0u;
		IGBHOCONEEK = false;
		HEKNKKLAOLI = false;
		PHCJHHIGEBE = 0u;
		BIJHFJJLPGK = NODFEJPDEFA.DzDefault;
	}

	public MapField<uint, uint> BCLMHEALAJJ()
	{
		switch (IADFPNDOMEK)
		{
		case ADMOHHHBPKL.System:
		{
			NGMJHIMHDBK dataById4 = LKPKEOCIFAI.HGLGBJNGGHP.GetDataById(JIHMJKMMILL);
			if (dataById4 != null)
			{
				return dataById4.DLJJIPNKNOD;
			}
			break;
		}
		case ADMOHHHBPKL.Battle:
		{
			MJFKAMLINCE dataById2 = LKPKEOCIFAI.OAOGOPAEODE.GetDataById(JIHMJKMMILL);
			if (dataById2 != null)
			{
				return dataById2.DLJJIPNKNOD;
			}
			break;
		}
		case ADMOHHHBPKL.DarkZone:
		{
			AJIBGCKPDAN dataById3 = LKPKEOCIFAI.DPCJDFICLPI.GetDataById(JIHMJKMMILL);
			if (dataById3 != null)
			{
				return dataById3.DLJJIPNKNOD;
			}
			break;
		}
		case ADMOHHHBPKL.Lobby:
		{
			HNPDBOFHFHA dataById = LKPKEOCIFAI.DKELLAFCEJP.GetDataById(JIHMJKMMILL);
			if (dataById != null)
			{
				return dataById.NLDIEBOKMDP;
			}
			break;
		}
		default:
			return null;
		}
		return null;
	}

	public void NPEJJBGHLMD(uint DONIJOKCEHD, uint DDDBJCFCICI, uint PKLHLHFFCLD, uint CBHPJJAPKCC = 0u)
	{
		IADFPNDOMEK = ADMOHHHBPKL.Lobby;
		NIGNAOPNOIE = DONIJOKCEHD;
		JIHMJKMMILL = DDDBJCFCICI;
		IGBHOCONEEK = false;
		HEKNKKLAOLI = false;
		OFCHBADIANN = PKLHLHFFCLD;
		PHCJHHIGEBE = 0u;
		BIJHFJJLPGK = NODFEJPDEFA.DzDefault;
		CKDGFNDIMMN = CBHPJJAPKCC;
	}

	public void PKBKGFGNFBL(IGFFDCCPLPI BCBGBNNBOLM, bool IGFDKGHPMNP, bool OEGCNIKIGCE, uint PKLHLHFFCLD)
	{
		PKBKGFGNFBL(ADMOHHHBPKL.Battle, BCBGBNNBOLM.NIGNAOPNOIE, BCBGBNNBOLM.JIHMJKMMILL, IGFDKGHPMNP, OEGCNIKIGCE, PKLHLHFFCLD);
	}

	public INPOGMGKEKG()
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

	public void PKBKGFGNFBL(NKLPIPAEHCL PEALIMKGOEH, bool IGFDKGHPMNP, bool OEGCNIKIGCE, uint PKLHLHFFCLD)
	{
		PKBKGFGNFBL(ADMOHHHBPKL.System, PEALIMKGOEH.NIGNAOPNOIE, PEALIMKGOEH.JIHMJKMMILL, IGFDKGHPMNP, OEGCNIKIGCE, PKLHLHFFCLD);
	}
}
