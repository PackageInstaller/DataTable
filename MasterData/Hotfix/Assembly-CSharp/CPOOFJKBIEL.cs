using System;
using LogEngine;
using UnityEngine;

public class CPOOFJKBIEL : FMABEJIKOKB, PLMCIBMJPLP, IAOOPEPOJDO
{
	private BDMBBEEBBJP ILHKGGALOCH;

	private uint MJEKOOFHOHO;

	private uint OLGNLHJMHPM;

	private uint CPNOJAICHPK;

	public void CLPMIGGPBPD()
	{
		BDMBBEEBBJP iLHKGGALOCH = ILHKGGALOCH;
		uint? num;
		if (iLHKGGALOCH == null)
		{
			num = null;
		}
		else
		{
			OGINDCIFGLO mFGHMFBENGP = iLHKGGALOCH.MFGHMFBENGP;
			num = ((mFGHMFBENGP != null) ? new uint?(mFGHMFBENGP.AEBPGIHNDFO(201u)) : ((uint?)null));
		}
		MJEKOOFHOHO = num ?? 0;
	}

	public void AOEMLHGABBE(NILBJKGAEKC DCNCKLOKFJM)
	{
		try
		{
			switch (DCNCKLOKFJM)
			{
			case NILBJKGAEKC.Stare:
				if (OLGNLHJMHPM == 0)
				{
					OANIHDEJCNP oANIHDEJCNP2 = GIHKAGKCKEL.DIMLPEDMIBI.LEOCFCLLOOO(202u);
					if (oANIHDEJCNP2.AFFJPPPMDLD())
					{
						OLGNLHJMHPM = oANIHDEJCNP2.CGGKBCLLMFM;
					}
					else
					{
						LoggerHelper.Error("PlayDzAniEffect Failed path =  " + GIHKAGKCKEL.DIMLPEDMIBI?.BEDLNMOFOIA);
					}
				}
				break;
			case NILBJKGAEKC.Follow:
			case NILBJKGAEKC.Trigger:
				if (CPNOJAICHPK == 0)
				{
					OANIHDEJCNP oANIHDEJCNP = GIHKAGKCKEL.DIMLPEDMIBI.LEOCFCLLOOO(203u);
					if (oANIHDEJCNP.AFFJPPPMDLD())
					{
						CPNOJAICHPK = oANIHDEJCNP.CGGKBCLLMFM;
					}
					else
					{
						LoggerHelper.Error("PlayDzAniEffect Failed path =  " + GIHKAGKCKEL.DIMLPEDMIBI?.BEDLNMOFOIA);
					}
				}
				break;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError($"state:{DCNCKLOKFJM}=>{ex.Message}");
		}
	}

	public void JIFJCJHEIFG()
	{
		if (GIHKAGKCKEL != null)
		{
			if (MJEKOOFHOHO != 0)
			{
				ILHKGGALOCH?.MFGHMFBENGP?.BEBHDFJHILB(MJEKOOFHOHO);
				MJEKOOFHOHO = 0u;
			}
			if (OLGNLHJMHPM != 0)
			{
				DMAIBPDOCDD.NBAOPNIFJJL.DBNCPILBMEF(OLGNLHJMHPM);
				OLGNLHJMHPM = 0u;
			}
			if (CPNOJAICHPK != 0)
			{
				DMAIBPDOCDD.NBAOPNIFJJL.DBNCPILBMEF(CPNOJAICHPK);
				CPNOJAICHPK = 0u;
			}
		}
	}

	public void EEDKHGPBHPJ(ulong IKINDMLGBGA)
	{
		DMAIBPDOCDD.BPPADJBBEHI.OPIMDFJHOPG(IKINDMLGBGA, out var DDFADAHHMOJ);
		ILHKGGALOCH = DDFADAHHMOJ;
	}

	public override void Init()
	{
	}

	public void PMJGEMOPFGI(ref JHBBJCFBLBE IPGDKGJKDNO)
	{
		GNGCBBDALLC fJLCJIEGCKC = IPGDKGJKDNO.FJLCJIEGCKC;
		if (fJLCJIEGCKC == GNGCBBDALLC.Visible)
		{
			FCHGPGONDMM(KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC));
		}
	}

	public void JIFJCJHEIFG(NILBJKGAEKC DCNCKLOKFJM)
	{
		switch (DCNCKLOKFJM)
		{
		case NILBJKGAEKC.Stare:
			if (OLGNLHJMHPM != 0)
			{
				DMAIBPDOCDD.NBAOPNIFJJL.DBNCPILBMEF(OLGNLHJMHPM);
				OLGNLHJMHPM = 0u;
			}
			break;
		case NILBJKGAEKC.Follow:
			if (MJEKOOFHOHO != 0)
			{
				ILHKGGALOCH?.MFGHMFBENGP?.BEBHDFJHILB(MJEKOOFHOHO);
				MJEKOOFHOHO = 0u;
			}
			if (CPNOJAICHPK != 0)
			{
				DMAIBPDOCDD.NBAOPNIFJJL.DBNCPILBMEF(CPNOJAICHPK);
				CPNOJAICHPK = 0u;
			}
			break;
		case NILBJKGAEKC.Trigger:
			if (CPNOJAICHPK != 0)
			{
				DMAIBPDOCDD.NBAOPNIFJJL.DBNCPILBMEF(CPNOJAICHPK);
				CPNOJAICHPK = 0u;
			}
			break;
		}
	}

	private void FCHGPGONDMM(bool JLDANEKNAAH)
	{
		if (JLDANEKNAAH)
		{
			ANKPFNPGEMI((int)GIHKAGKCKEL.EFNIKCHMADF.BFNMHCFDELN.DNKINNAGKKE, HFKKHNBNJFJ: false);
		}
		else
		{
			JIFJCJHEIFG();
		}
	}

	public CPOOFJKBIEL(BDMBBEEBBJP AGFOOEIJDHF)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((/*Error near IL_0005: Stack underflow*/ ^ 0x1A) == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	public void ANKPFNPGEMI(int DCNCKLOKFJM, bool HFKKHNBNJFJ)
	{
		switch ((NILBJKGAEKC)DCNCKLOKFJM)
		{
		case NILBJKGAEKC.Stare:
		{
			PJGGCCFPOBJ pJGGCCFPOBJ3 = new PJGGCCFPOBJ();
			pJGGCCFPOBJ3.NFPHOMHFOBN(this, NILBJKGAEKC.Stare);
			GIHKAGKCKEL.CJDCPJCELBJ.CGAJFFNDHCA(pJGGCCFPOBJ3, HEEEMAGJPGK.IOKCAFBBMDC.StareEffect);
			break;
		}
		case NILBJKGAEKC.Follow:
		{
			PJGGCCFPOBJ pJGGCCFPOBJ2 = new PJGGCCFPOBJ();
			pJGGCCFPOBJ2.NFPHOMHFOBN(this, NILBJKGAEKC.Follow);
			GIHKAGKCKEL.CJDCPJCELBJ.CGAJFFNDHCA(pJGGCCFPOBJ2, HEEEMAGJPGK.IOKCAFBBMDC.FollowEffect);
			break;
		}
		case NILBJKGAEKC.Trigger:
		{
			PJGGCCFPOBJ pJGGCCFPOBJ = new PJGGCCFPOBJ();
			pJGGCCFPOBJ.NFPHOMHFOBN(this, NILBJKGAEKC.Trigger);
			GIHKAGKCKEL.CJDCPJCELBJ.CGAJFFNDHCA(pJGGCCFPOBJ, HEEEMAGJPGK.IOKCAFBBMDC.TriggerEffect);
			GIHKAGKCKEL.CJDCPJCELBJ.GGNKCFLDMHI(HEEEMAGJPGK.IOKCAFBBMDC.SoundFieldUI);
			break;
		}
		}
	}

	public override void Destroy()
	{
		JIFJCJHEIFG();
	}

	public void DFOLBMNGCKI(int DCNCKLOKFJM, bool HFKKHNBNJFJ)
	{
		switch ((NILBJKGAEKC)DCNCKLOKFJM)
		{
		case NILBJKGAEKC.Stare:
			GIHKAGKCKEL.CJDCPJCELBJ.GGNKCFLDMHI(HEEEMAGJPGK.IOKCAFBBMDC.StareEffect);
			break;
		case NILBJKGAEKC.Follow:
			GIHKAGKCKEL.CJDCPJCELBJ.GGNKCFLDMHI(HEEEMAGJPGK.IOKCAFBBMDC.FollowEffect);
			break;
		case NILBJKGAEKC.Trigger:
			GIHKAGKCKEL.CJDCPJCELBJ.GGNKCFLDMHI(HEEEMAGJPGK.IOKCAFBBMDC.TriggerEffect);
			break;
		}
	}
}
