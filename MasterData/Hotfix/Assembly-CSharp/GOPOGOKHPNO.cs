using System;
using System.Text;
using DarKov.UI;

internal sealed class GOPOGOKHPNO
{
	private readonly object APIGBENENOH = new object();

	private readonly object ABKFDKGKKLL = new object();

	private readonly object MBJIONPLLMO = new object();

	private PMGFNCDEIDC DKCFMMIPAMI;

	private bool PBHLINEDHND;

	private HKELMGOHKCH IDNJEINBIEF = HKELMGOHKCH.Cinematic;

	private FMKJNONMHDE GCNDMMGJBHC;

	private float NIPPMBBENDK;

	private float LLKFHHNMPJB;

	private bool FKIHIFEJNAP;

	private readonly StringBuilder FIMGJFKPPOO = new StringBuilder(128);

	private bool KFOGNGGKFDL;

	public bool CPHCKPEJOIO => GCNDMMGJBHC != FMKJNONMHDE.None;

	public FMKJNONMHDE IAHCIGPLCGI => GCNDMMGJBHC;

	public float IIIFKOINCEF => NIPPMBBENDK;

	public bool GMHLKHGHIKF => GKOADLMBFME.KDCLKAEOKOF(ABKFDKGKKLL);

	public bool CPFNPBKAOMP => KKEOKEBKONI.FPPFLEFPNEL(MBJIONPLLMO);

	public bool HNGMLHILMMJ
	{
		get
		{
			PMGFNCDEIDC pMGFNCDEIDC = EPCBHMENBJA();
			if (pMGFNCDEIDC != null && pMGFNCDEIDC.FDIOCHKGNKC)
			{
				return !pMGFNCDEIDC.NHINJBKIHMN;
			}
			return false;
		}
	}

	public void IGFLGMJLGBD(FMKJNONMHDE BIHOOBHOMMJ)
	{
		FMKJNONMHDE fMKJNONMHDE = BIHOOBHOMMJ & ~GCNDMMGJBHC;
		if (fMKJNONMHDE == FMKJNONMHDE.None)
		{
			return;
		}
		GCNDMMGJBHC |= fMKJNONMHDE;
		if ((fMKJNONMHDE & FMKJNONMHDE.Hud) != 0)
		{
			DHGFHPBEKHN dHGFHPBEKHN = DMAIBPDOCDD.FGBACJJCFIB;
			if (dHGFHPBEKHN != null)
			{
				dHGFHPBEKHN.IJGLLOFBMID(APIGBENENOH);
				PBHLINEDHND = true;
			}
			if (dHGFHPBEKHN != null && !dHGFHPBEKHN.JHBPDKOJIFF(null))
			{
				ICGIBJMKKJL.HCACLDKOOCC("[Cutscene] takeover hide request swallowed (uiMgr disabled)");
			}
		}
		if ((fMKJNONMHDE & FMKJNONMHDE.PlayerInput) != 0)
		{
			EPCBHMENBJA()?.HPJINMPKBEM(NMBFAHLNFFF: false);
		}
		if ((fMKJNONMHDE & FMKJNONMHDE.Crosshair) != 0)
		{
			DarKovCursor.OCFCFLOIGBC(ABKFDKGKKLL, IDNJEINBIEF);
		}
		if ((fMKJNONMHDE & FMKJNONMHDE.MoveBypass) != 0)
		{
			KKEOKEBKONI.LPIICKOJHBH(MBJIONPLLMO);
		}
	}

	public void APFLKGPIMOB()
	{
		if ((GCNDMMGJBHC & FMKJNONMHDE.Crosshair) != FMKJNONMHDE.None)
		{
			DarKovCursor.OCFCFLOIGBC(ABKFDKGKKLL, HKELMGOHKCH.UI);
		}
	}

	public void CLGIGBJFFBF()
	{
		GCOIBHGFMOC();
	}

	public FBEDOLCPBAC ICLMDPFBHJI(bool BLABJCPABPH, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		if (BLABJCPABPH)
		{
			if (!KFOGNGGKFDL)
			{
				ANONFFFAHIH.KNENHEMPCIB(CBDAOOCJGCJ.Cutscene);
				KFOGNGGKFDL = ANONFFFAHIH.PIGFPGOIMDG(CBDAOOCJGCJ.Cutscene);
				if (!KFOGNGGKFDL)
				{
					PGJKIKKCAPJ = "TimeStop is unavailable";
					return FBEDOLCPBAC.Failed;
				}
				GCNDMMGJBHC |= FMKJNONMHDE.WorldFreeze;
			}
			if (!ANONFFFAHIH.CEAMMALAAJH(CBDAOOCJGCJ.Cutscene))
			{
				return FBEDOLCPBAC.Pending;
			}
			return FBEDOLCPBAC.Succeeded;
		}
		if (KFOGNGGKFDL)
		{
			ANONFFFAHIH.GCOIBHGFMOC(CBDAOOCJGCJ.Cutscene);
			KFOGNGGKFDL = false;
			GCNDMMGJBHC &= ~FMKJNONMHDE.WorldFreeze;
		}
		if (!ANONFFFAHIH.CEAMMALAAJH(CBDAOOCJGCJ.Cutscene))
		{
			return FBEDOLCPBAC.Succeeded;
		}
		return FBEDOLCPBAC.Pending;
	}

	public void IOKPMFPGKGB(HKELMGOHKCH DCNCKLOKFJM)
	{
		IDNJEINBIEF = DCNCKLOKFJM;
	}

	public void GAHMCNPJAPG()
	{
		if ((GCNDMMGJBHC & FMKJNONMHDE.Crosshair) != FMKJNONMHDE.None)
		{
			DarKovCursor.OCFCFLOIGBC(ABKFDKGKKLL, IDNJEINBIEF);
		}
	}

	public void KIOMHMGBHLJ(FMKJNONMHDE BIHOOBHOMMJ)
	{
		if (BIHOOBHOMMJ != FMKJNONMHDE.None)
		{
			if (!CPHCKPEJOIO)
			{
				NIPPMBBENDK = 0f;
				LLKFHHNMPJB = 0f;
				FKIHIFEJNAP = false;
				DKCFMMIPAMI = EPCBHMENBJA();
			}
			IGFLGMJLGBD(BIHOOBHOMMJ);
		}
	}

	private PMGFNCDEIDC EPCBHMENBJA()
	{
		DHGFHPBEKHN dHGFHPBEKHN = DMAIBPDOCDD.FGBACJJCFIB;
		if (dHGFHPBEKHN == null)
		{
			return null;
		}
		PMGFNCDEIDC pMGFNCDEIDC = dHGFHPBEKHN.AODCMHPPFDK(DCILKJOMDEC.ESMainMobilePanel) ?? dHGFHPBEKHN.AODCMHPPFDK(DCILKJOMDEC.ESMainPCPanel);
		if (CPHCKPEJOIO && DKCFMMIPAMI == null)
		{
			DKCFMMIPAMI = pMGFNCDEIDC;
		}
		return pMGFNCDEIDC;
	}

	public bool DOCBLJPFFLF(bool JDFEABGIANH = true)
	{
		if (!CPHCKPEJOIO)
		{
			bool result = false;
			if (PBHLINEDHND)
			{
				ICGIBJMKKJL.HCACLDKOOCC("[Cutscene] LEAK hud hide token residue -> force release");
				DMAIBPDOCDD.FGBACJJCFIB?.EHALHBPKGIN(APIGBENENOH);
				PBHLINEDHND = false;
				result = true;
			}
			if (GKOADLMBFME.KDCLKAEOKOF(ABKFDKGKKLL))
			{
				ICGIBJMKKJL.HCACLDKOOCC("[Cutscene] LEAK cursor token residue -> force release");
				DarKovCursor.DPFEIGDGFFM(ABKFDKGKKLL);
				result = true;
			}
			if (KKEOKEBKONI.FPPFLEFPNEL(MBJIONPLLMO))
			{
				ICGIBJMKKJL.HCACLDKOOCC("[Cutscene] LEAK move-constraint bypass residue -> force release");
				KKEOKEBKONI.JCOJEOOFMAO(MBJIONPLLMO);
				result = true;
			}
			return result;
		}
		if (NIPPMBBENDK > 330f)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[Cutscene] LEAK takeover held {NIPPMBBENDK:F1}s over ceiling -> ForceRelease");
			if (JDFEABGIANH)
			{
				CLGIGBJFFBF();
			}
			return true;
		}
		if (LLKFHHNMPJB > 5f)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[Cutscene] LEAK takeover applied=false held={NIPPMBBENDK:F1}s -> ForceRelease");
			if (JDFEABGIANH)
			{
				CLGIGBJFFBF();
			}
			return true;
		}
		PMGFNCDEIDC pMGFNCDEIDC = EPCBHMENBJA();
		if (DKCFMMIPAMI != null && pMGFNCDEIDC != null && pMGFNCDEIDC != DKCFMMIPAMI)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[Cutscene] LEAK main panel instance changed -> ForceRelease");
			if (JDFEABGIANH)
			{
				CLGIGBJFFBF();
			}
			return true;
		}
		return false;
	}

	public void KGMHJINBNED()
	{
		CLGIGBJFFBF();
		DKCFMMIPAMI = null;
		PBHLINEDHND = false;
		IDNJEINBIEF = HKELMGOHKCH.Cinematic;
	}

	public void OKLKJLAPMGP(float MDIJHOFAPFM, bool CJMCEMLEGAH)
	{
		if (!CPHCKPEJOIO)
		{
			return;
		}
		if (!CJMCEMLEGAH)
		{
			NIPPMBBENDK += MDIJHOFAPFM;
		}
		if ((GCNDMMGJBHC & FMKJNONMHDE.Hud) != 0 && !HNGMLHILMMJ)
		{
			LLKFHHNMPJB += MDIJHOFAPFM;
		}
		else
		{
			LLKFHHNMPJB = 0f;
		}
		if ((GCNDMMGJBHC & FMKJNONMHDE.PlayerInput) == 0)
		{
			return;
		}
		PMGFNCDEIDC pMGFNCDEIDC = EPCBHMENBJA();
		if ((pMGFNCDEIDC != null && pMGFNCDEIDC.KGCFOODLHMC) || (DMAIBPDOCDD.LCCKJLDEKND != null && DMAIBPDOCDD.LCCKJLDEKND.HPCDKOOPMHD))
		{
			pMGFNCDEIDC?.HPJINMPKBEM(NMBFAHLNFFF: false);
			if (!FKIHIFEJNAP)
			{
				FKIHIFEJNAP = true;
				ICGIBJMKKJL.HCACLDKOOCC("[Cutscene] BREACH input re-enabled during takeover -> re-assert");
			}
		}
	}

	public string KBDOGMLBANG()
	{
		FIMGJFKPPOO.Clear();
		PMGFNCDEIDC pMGFNCDEIDC = EPCBHMENBJA();
		FIMGJFKPPOO.Append("held=").Append(GCNDMMGJBHC);
		FIMGJFKPPOO.Append(" applied=").Append(HNGMLHILMMJ);
		FIMGJFKPPOO.Append(" sec=").Append(NIPPMBBENDK.ToString("F1"));
		FIMGJFKPPOO.Append(" inputAvailable=").Append(pMGFNCDEIDC?.KGCFOODLHMC ?? false);
		FIMGJFKPPOO.Append(" mainInputEnabled=").Append(DMAIBPDOCDD.LCCKJLDEKND?.HPCDKOOPMHD ?? false);
		FIMGJFKPPOO.Append(" hudHeld=").Append(PBHLINEDHND);
		FIMGJFKPPOO.Append(" cursorHeld=").Append(GKOADLMBFME.KDCLKAEOKOF(ABKFDKGKKLL));
		FIMGJFKPPOO.Append(" bypassHeld=").Append(KKEOKEBKONI.FPPFLEFPNEL(MBJIONPLLMO));
		return FIMGJFKPPOO.ToString();
	}

	public void NEJFBBBFDCM(FMKJNONMHDE BIHOOBHOMMJ)
	{
		FMKJNONMHDE fMKJNONMHDE = BIHOOBHOMMJ & GCNDMMGJBHC;
		if (fMKJNONMHDE == FMKJNONMHDE.None)
		{
			return;
		}
		bool flag = HNGMLHILMMJ;
		if ((fMKJNONMHDE & FMKJNONMHDE.Crosshair) != 0)
		{
			try
			{
				DarKovCursor.DPFEIGDGFFM(ABKFDKGKKLL);
				GCNDMMGJBHC &= ~FMKJNONMHDE.Crosshair;
			}
			catch (Exception ex)
			{
				ICGIBJMKKJL.HCACLDKOOCC("[Cutscene] takeover release cursor failed: " + ex.Message);
			}
		}
		if ((fMKJNONMHDE & FMKJNONMHDE.Hud) != 0)
		{
			try
			{
				DMAIBPDOCDD.FGBACJJCFIB?.EHALHBPKGIN(APIGBENENOH);
				PBHLINEDHND = false;
				GCNDMMGJBHC &= ~FMKJNONMHDE.Hud;
			}
			catch (Exception ex2)
			{
				ICGIBJMKKJL.HCACLDKOOCC("[Cutscene] takeover release hud failed: " + ex2.Message);
			}
		}
		if ((fMKJNONMHDE & FMKJNONMHDE.MoveBypass) != 0)
		{
			try
			{
				KKEOKEBKONI.JCOJEOOFMAO(MBJIONPLLMO);
				GCNDMMGJBHC &= ~FMKJNONMHDE.MoveBypass;
			}
			catch (Exception ex3)
			{
				ICGIBJMKKJL.HCACLDKOOCC("[Cutscene] takeover release bypass failed: " + ex3.Message);
			}
		}
		if ((fMKJNONMHDE & FMKJNONMHDE.PlayerInput) != 0)
		{
			try
			{
				PMGFNCDEIDC pMGFNCDEIDC = EPCBHMENBJA();
				if (!flag && pMGFNCDEIDC != null && pMGFNCDEIDC.FDIOCHKGNKC)
				{
					pMGFNCDEIDC.HPJINMPKBEM(pMGFNCDEIDC.NHINJBKIHMN);
				}
				GCNDMMGJBHC &= ~FMKJNONMHDE.PlayerInput;
			}
			catch (Exception ex4)
			{
				ICGIBJMKKJL.HCACLDKOOCC("[Cutscene] takeover release input failed: " + ex4.Message);
			}
		}
		if (!CPHCKPEJOIO)
		{
			NIPPMBBENDK = 0f;
			LLKFHHNMPJB = 0f;
		}
	}

	public void GCOIBHGFMOC()
	{
		ICLMDPFBHJI(BLABJCPABPH: false, out var _);
		NEJFBBBFDCM((FMKJNONMHDE)(-1));
	}
}
