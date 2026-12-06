using System;
using System.Text;
using DarKov.UI;

internal sealed class OIAIBIKPDDB
{
	private static readonly object APIGBENENOH = new object();

	private static readonly object ABKFDKGKKLL = new object();

	private static readonly object MBJIONPLLMO = new object();

	private PMGFNCDEIDC DKCFMMIPAMI;

	private bool PBBIEAFJNJN;

	private float NIPPMBBENDK;

	private float LLKFHHNMPJB;

	private bool FKIHIFEJNAP;

	private readonly StringBuilder FIMGJFKPPOO = new StringBuilder(96);

	public bool CPHCKPEJOIO => PBBIEAFJNJN;

	public float IIIFKOINCEF => NIPPMBBENDK;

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

	public bool DOCBLJPFFLF()
	{
		if (!PBBIEAFJNJN)
		{
			bool result = false;
			if (GKOADLMBFME.KDCLKAEOKOF(ABKFDKGKKLL))
			{
				ICGIBJMKKJL.HCACLDKOOCC("[StoryRange] LEAK cursor token residue -> force release");
				DarKovCursor.DPFEIGDGFFM(ABKFDKGKKLL);
				result = true;
			}
			if (KKEOKEBKONI.FPPFLEFPNEL(MBJIONPLLMO))
			{
				ICGIBJMKKJL.HCACLDKOOCC("[StoryRange] LEAK move-constraint bypass residue -> force release");
				KKEOKEBKONI.JCOJEOOFMAO(MBJIONPLLMO);
				result = true;
			}
			return result;
		}
		if (NIPPMBBENDK > 50f)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[StoryRange] LEAK takeover held {NIPPMBBENDK:F1}s over ceiling -> ForceRelease");
			CLGIGBJFFBF();
			return true;
		}
		if (LLKFHHNMPJB > 0.5f && NIPPMBBENDK > 4f)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[StoryRange] LEAK takeover applied=false held={NIPPMBBENDK:F1}s -> ForceRelease");
			CLGIGBJFFBF();
			return true;
		}
		PMGFNCDEIDC pMGFNCDEIDC = EPCBHMENBJA();
		if (DKCFMMIPAMI != null && pMGFNCDEIDC != null && pMGFNCDEIDC != DKCFMMIPAMI)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[StoryRange] LEAK main panel instance changed -> ForceRelease");
			CLGIGBJFFBF();
			return true;
		}
		return false;
	}

	public void OKLKJLAPMGP(float MDIJHOFAPFM)
	{
		if (!PBBIEAFJNJN)
		{
			return;
		}
		NIPPMBBENDK += MDIJHOFAPFM;
		PMGFNCDEIDC pMGFNCDEIDC = EPCBHMENBJA();
		if (!HNGMLHILMMJ)
		{
			LLKFHHNMPJB += MDIJHOFAPFM;
		}
		else
		{
			LLKFHHNMPJB = 0f;
		}
		if ((pMGFNCDEIDC != null && pMGFNCDEIDC.KGCFOODLHMC) || (DMAIBPDOCDD.LCCKJLDEKND != null && DMAIBPDOCDD.LCCKJLDEKND.HPCDKOOPMHD))
		{
			pMGFNCDEIDC?.HPJINMPKBEM(NMBFAHLNFFF: false);
			if (!FKIHIFEJNAP)
			{
				FKIHIFEJNAP = true;
				ICGIBJMKKJL.HCACLDKOOCC("[StoryRange] BREACH input re-enabled during takeover -> re-assert");
			}
		}
	}

	public void KGMHJINBNED()
	{
		CLGIGBJFFBF();
		DKCFMMIPAMI = null;
	}

	private PMGFNCDEIDC EPCBHMENBJA()
	{
		DHGFHPBEKHN dHGFHPBEKHN = DMAIBPDOCDD.FGBACJJCFIB;
		if (dHGFHPBEKHN == null)
		{
			return null;
		}
		PMGFNCDEIDC pMGFNCDEIDC = dHGFHPBEKHN.AODCMHPPFDK(DCILKJOMDEC.ESMainMobilePanel) ?? dHGFHPBEKHN.AODCMHPPFDK(DCILKJOMDEC.ESMainPCPanel);
		if (PBBIEAFJNJN && DKCFMMIPAMI == null)
		{
			DKCFMMIPAMI = pMGFNCDEIDC;
		}
		return pMGFNCDEIDC;
	}

	public void GCOIBHGFMOC(NOIBENINIII IIPBFMBCHIO)
	{
		if (!PBBIEAFJNJN)
		{
			return;
		}
		bool flag = HNGMLHILMMJ;
		PBBIEAFJNJN = false;
		NIPPMBBENDK = 0f;
		LLKFHHNMPJB = 0f;
		try
		{
			DarKovCursor.DPFEIGDGFFM(ABKFDKGKKLL);
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[StoryRange] takeover release cursor failed: " + ex.Message);
		}
		try
		{
			DMAIBPDOCDD.FGBACJJCFIB?.EHALHBPKGIN(APIGBENENOH);
		}
		catch (Exception ex2)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[StoryRange] takeover release hud failed: " + ex2.Message);
		}
		try
		{
			KKEOKEBKONI.JCOJEOOFMAO(MBJIONPLLMO);
			PMGFNCDEIDC pMGFNCDEIDC = EPCBHMENBJA();
			if (!flag && pMGFNCDEIDC != null && pMGFNCDEIDC.FDIOCHKGNKC)
			{
				pMGFNCDEIDC.HPJINMPKBEM(pMGFNCDEIDC.NHINJBKIHMN);
			}
		}
		catch (Exception ex3)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[StoryRange] takeover release input failed: " + ex3.Message);
		}
	}

	public void CLGIGBJFFBF()
	{
		GCOIBHGFMOC(null);
	}

	public void KIOMHMGBHLJ(NOIBENINIII IIPBFMBCHIO)
	{
		if (!PBBIEAFJNJN)
		{
			PBBIEAFJNJN = true;
			NIPPMBBENDK = 0f;
			LLKFHHNMPJB = 0f;
			FKIHIFEJNAP = false;
			DKCFMMIPAMI = EPCBHMENBJA();
			DHGFHPBEKHN dHGFHPBEKHN = DMAIBPDOCDD.FGBACJJCFIB;
			dHGFHPBEKHN?.COIPBFIJLHF(APIGBENENOH);
			if (dHGFHPBEKHN != null && !dHGFHPBEKHN.JHBPDKOJIFF(null))
			{
				ICGIBJMKKJL.HCACLDKOOCC("[StoryRange] takeover hide request swallowed (uiMgr disabled)");
			}
			DKCFMMIPAMI?.HPJINMPKBEM(NMBFAHLNFFF: false);
			DarKovCursor.OCFCFLOIGBC(ABKFDKGKKLL, HKELMGOHKCH.Cinematic);
			KKEOKEBKONI.LPIICKOJHBH(MBJIONPLLMO);
			if (IIPBFMBCHIO != null)
			{
				DMAIBPDOCDD.NCNAIGCOEIB?.GGNLMODKLHN(IIPBFMBCHIO);
				IIPBFMBCHIO.CAOAEDFGECI?.DFDGLBKDCCA();
				IIPBFMBCHIO.KGEIICEKNJL?.PPHHBCPODOK();
			}
		}
	}

	public string KBDOGMLBANG()
	{
		FIMGJFKPPOO.Clear();
		PMGFNCDEIDC pMGFNCDEIDC = EPCBHMENBJA();
		FIMGJFKPPOO.Append("taking=").Append(PBBIEAFJNJN);
		FIMGJFKPPOO.Append(" applied=").Append(HNGMLHILMMJ);
		FIMGJFKPPOO.Append(" held=").Append(NIPPMBBENDK.ToString("F1"));
		FIMGJFKPPOO.Append(" inputAvailable=").Append(pMGFNCDEIDC?.KGCFOODLHMC ?? false);
		FIMGJFKPPOO.Append(" mainInputEnabled=").Append(DMAIBPDOCDD.LCCKJLDEKND?.HPCDKOOPMHD ?? false);
		FIMGJFKPPOO.Append(" cursorHeld=").Append(GKOADLMBFME.KDCLKAEOKOF(ABKFDKGKKLL));
		return FIMGJFKPPOO.ToString();
	}
}
