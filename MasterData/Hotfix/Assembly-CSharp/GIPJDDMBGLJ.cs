using System;
using System.Diagnostics;
using BehaviorDesigner.Runtime;

public class GIPJDDMBGLJ : KBBBPPJHKBI, FLLFKOEHIMD
{
	private DDAGPFOHOGC HBMBNGEBHGB;

	private ODIIHJFHOJD PHMLJIKHIPP;

	private bool OBOEOBJOKNE;

	private string GPJAPDBHIOO;

	private readonly DNGICGIPFCF EEAIBJJONNL;

	public string HEAKDELLBPK
	{
		get
		{
			return GPJAPDBHIOO ?? string.Empty;
		}
		set
		{
			GPJAPDBHIOO = value;
		}
	}

	public bool PKDGPAJBEAC
	{
		get
		{
			if (PHMLJIKHIPP != null)
			{
				return !OBOEOBJOKNE;
			}
			return false;
		}
	}

	public void DFJNKEOFMBJ()
	{
		if (PHMLJIKHIPP != null && !OBOEOBJOKNE)
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.AI);
		}
	}

	public void Update()
	{
		if (PHMLJIKHIPP == null || OBOEOBJOKNE)
		{
			return;
		}
		try
		{
			ENDHLKKDEPG eNDHLKKDEPG = PHMLJIKHIPP.GOFOFPIGLJI();
			eNDHLKKDEPG.AADHMKGDKGA(EEAIBJJONNL);
			PHMLJIKHIPP.LNKGGAMBIDN(eNDHLKKDEPG);
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.HCACLDKOOCC("AiBtAdapter Update failed: {0}", ex.StackTrace);
		}
	}

	public GIPJDDMBGLJ(ODIIHJFHOJD OBAAKJGKDAE, DNGICGIPFCF GLDIAFPJHAJ)
	{
		PHMLJIKHIPP = OBAAKJGKDAE;
		EEAIBJJONNL = GLDIAFPJHAJ;
	}

	public ODIIHJFHOJD NAIEIHGHFDE()
	{
		return PHMLJIKHIPP;
	}

	private bool DMNEENJGBJK(out uint GGMPCHAPOFM)
	{
		GGMPCHAPOFM = 0u;
		if (EEAIBJJONNL == null || !EEAIBJJONNL.EJFKOLNJNDA(typeof(NCKPFMJOBJH), out var IMBDBDFDNLH) || !(IMBDBDFDNLH is NCKPFMJOBJH nCKPFMJOBJH) || nCKPFMJOBJH.IPDNKGEFHAN() == null)
		{
			return false;
		}
		GGMPCHAPOFM = nCKPFMJOBJH.IPDNKGEFHAN().DECAHODEMEC;
		return GGMPCHAPOFM != 0;
	}

	public SharedVariable PECMIOKOFMN(string LOFOELMBDBM)
	{
		ICGIBJMKKJL.JDBICMFCDPD("AiBtAdapter GetVariable not compatible with SharedVariable: {0}", LOFOELMBDBM);
		return null;
	}

	public void NPDMGKJOMDO()
	{
		if (PHMLJIKHIPP != null && !OBOEOBJOKNE)
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.AI);
		}
	}

	public void COIKJIIBBMK()
	{
		if (PHMLJIKHIPP != null && !OBOEOBJOKNE)
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.AI);
		}
	}

	public NOBKLELMNGC EDMKADCEENG()
	{
		DMNEENJGBJK(out var GGMPCHAPOFM);
		return new NOBKLELMNGC
		{
			KMLJHCBMOMO = "AiBtAdapter",
			HEAKDELLBPK = HEAKDELLBPK,
			PKCCANECNDN = ((PHMLJIKHIPP != null) ? PHMLJIKHIPP.GetType().Name : string.Empty),
			NHGPMDCOOOF = MNKLOOAGPPK.AiBt.ToString(),
			OKNPJEMAEGG = GGMPCHAPOFM,
			PKDGPAJBEAC = PKDGPAJBEAC,
			HAKOBIMMNMC = OBOEOBJOKNE,
			EJHIEFHFBMA = (PHMLJIKHIPP != null),
			BKJIIAEEOIO = ((EEAIBJJONNL != null) ? EEAIBJJONNL.GetType().Name : string.Empty)
		};
	}

	public void ENFEBBKHNAK(string JJHIEGJDPCP, object IMBDBDFDNLH)
	{
		if (PHMLJIKHIPP != null && !OBOEOBJOKNE)
		{
			ICGIBJMKKJL.JDBICMFCDPD("AiBtAdapter SetVariableValue not implemented for key: {0}", JJHIEGJDPCP);
		}
	}

	public GIPJDDMBGLJ(ODIIHJFHOJD OBAAKJGKDAE)
	{
		PHMLJIKHIPP = OBAAKJGKDAE;
	}

	internal DDAGPFOHOGC OEDEHEDKMNC()
	{
		return HBMBNGEBHGB ?? EEAIBJJONNL;
	}

	public void OHEBMCOGPMD()
	{
		if (PHMLJIKHIPP != null && !OBOEOBJOKNE)
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.AI);
		}
	}

	[Conditional("UNITY_EDITOR")]
	private void BMKOICHKNOK(ENDHLKKDEPG JDNMKPCKAOB)
	{
		if (FPAHNOOMODG.AHNHFENEPBG && JDNMKPCKAOB != null)
		{
			if (DMNEENJGBJK(out var GGMPCHAPOFM))
			{
				JDNMKPCKAOB.OKNPJEMAEGG = GGMPCHAPOFM;
			}
			HBMBNGEBHGB = JDNMKPCKAOB.KMINPCPMAPL;
		}
	}

	public void FKBEHNIDJED()
	{
		if (OBOEOBJOKNE)
		{
			return;
		}
		try
		{
			PHMLJIKHIPP = null;
			OBOEOBJOKNE = true;
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.AI);
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.HCACLDKOOCC("AiBtAdapter Dispose failed: {0}", ex.Message);
		}
	}

	public void COIOMOCBBIF()
	{
		if (PHMLJIKHIPP != null && !OBOEOBJOKNE)
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.AI);
		}
	}

	public void IOPJNKHJBHE(bool DOPNDNCHIAB)
	{
	}
}
