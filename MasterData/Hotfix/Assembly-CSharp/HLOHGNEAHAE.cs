using System;
using System.Collections.Generic;
using System.Linq;
using LogEngine;
using UnityEngine;

public class HLOHGNEAHAE : CEGHPMPHLCF
{
	public global::PGMOLKLFINC<NFFNPGPEHCI> EHCMMOLACNH;

	public global::PGMOLKLFINC<NFFNPGPEHCI> KEBPIHLGNJA;

	public Dictionary<NFFNPGPEHCI, ENADKNADMNK> DKHDGAGHIGG;

	public void BKLNOBHICGJ(NFFNPGPEHCI JJKNCOLEFOO)
	{
		CKLNNKOANJP(EHCMMOLACNH, JJKNCOLEFOO);
	}

	private void CKLNNKOANJP(global::PGMOLKLFINC<NFFNPGPEHCI> IAPMIPHKNOD, NFFNPGPEHCI JJKNCOLEFOO, MonoBehaviour KEILPHHKMLP = null, CLAAPKCHCDF GDOKHMHOCKH = CLAAPKCHCDF.TargetNoneDoNothing, string GMBEAFBHHHH = null, string LJOKKHADJFE = null, int HLMICCCFHDE = 0)
	{
		if (IAPMIPHKNOD.LDLOOKIHCMO(JJKNCOLEFOO) && GDOKHMHOCKH != CLAAPKCHCDF.TargetNoneDoNothing && IAPMIPHKNOD == EHCMMOLACNH)
		{
			if (DKHDGAGHIGG == null)
			{
				DKHDGAGHIGG = new Dictionary<NFFNPGPEHCI, ENADKNADMNK>();
			}
			DKHDGAGHIGG.set_Item(JJKNCOLEFOO, new ENADKNADMNK
			{
				NIFDFNMCGCF = KEILPHHKMLP,
				BFPDEPBEOAK = GDOKHMHOCKH
			});
		}
	}

	public HLOHGNEAHAE(int FAEEMNPAEKL = 8)
	{
		if (FAEEMNPAEKL <= 0)
		{
			FAEEMNPAEKL = 8;
		}
		EHCMMOLACNH = new global::PGMOLKLFINC<NFFNPGPEHCI>(FAEEMNPAEKL);
		KEBPIHLGNJA = new global::PGMOLKLFINC<NFFNPGPEHCI>(FAEEMNPAEKL);
	}

	private void NGIIBKFMDOP(NFFNPGPEHCI OIAPNLFMIFI)
	{
		try
		{
			ENADKNADMNK value;
			if (DKHDGAGHIGG == null)
			{
				OIAPNLFMIFI();
			}
			else if (DKHDGAGHIGG.TryGetValue(OIAPNLFMIFI, out value))
			{
				if (value.NIFDFNMCGCF == null)
				{
					if (value.BFPDEPBEOAK == CLAAPKCHCDF.TargetNoneDoNothing)
					{
						OIAPNLFMIFI();
						return;
					}
					_ = value.BFPDEPBEOAK;
					_ = 1;
					MODICEEOPPK(OIAPNLFMIFI);
				}
				else if (!value.NIFDFNMCGCF.enabled || !value.NIFDFNMCGCF.gameObject.activeSelf)
				{
					if (value.BFPDEPBEOAK == CLAAPKCHCDF.TargetDisActiveDoNothing)
					{
						OIAPNLFMIFI();
					}
					else if (value.BFPDEPBEOAK == CLAAPKCHCDF.TargetDisActiveDoStop)
					{
						MODICEEOPPK(OIAPNLFMIFI);
					}
					else if (value.BFPDEPBEOAK != CLAAPKCHCDF.TargetDisActiveDoJump)
					{
					}
				}
				else
				{
					OIAPNLFMIFI();
				}
			}
			else
			{
				OIAPNLFMIFI();
			}
		}
		catch (Exception ex)
		{
			LoggerHelper.Error(ex.Message + "\n" + ex.StackTrace);
		}
	}

	public void CLKGDNFMIEO()
	{
		EHCMMOLACNH.NIJCKENBIHJ(JEGNMDHHOPP: true);
		if (DKHDGAGHIGG != null)
		{
			DKHDGAGHIGG.Clear();
		}
		KEBPIHLGNJA.NIJCKENBIHJ(JEGNMDHHOPP: true);
	}

	private void PKMIEHGJHNO(global::PGMOLKLFINC<NFFNPGPEHCI> IAPMIPHKNOD, bool DBAFOIJIEJH = false)
	{
		try
		{
			IAPMIPHKNOD.LOCKCGNJKJN();
			if (DBAFOIJIEJH)
			{
				while (IAPMIPHKNOD.MDOEPDEILIN.Count > 0)
				{
					NFFNPGPEHCI nFFNPGPEHCI = IAPMIPHKNOD.MDOEPDEILIN.FirstOrDefault();
					if (nFFNPGPEHCI == null)
					{
						break;
					}
					IAPMIPHKNOD.MDOEPDEILIN.Remove(nFFNPGPEHCI);
					DGLECMDLDAK(IAPMIPHKNOD, nFFNPGPEHCI);
				}
			}
			else
			{
				foreach (NFFNPGPEHCI item in IAPMIPHKNOD.MDOEPDEILIN)
				{
					DGLECMDLDAK(IAPMIPHKNOD, item);
				}
			}
			IAPMIPHKNOD.INNHAOBEHPO();
		}
		catch (Exception ex)
		{
			LoggerHelper.Error(ex.Message + "\n" + ex.StackTrace);
		}
	}

	public void MODICEEOPPK(NFFNPGPEHCI JJKNCOLEFOO)
	{
		if (EHCMMOLACNH.BPHECINOEEH(JJKNCOLEFOO) && DKHDGAGHIGG != null)
		{
			DKHDGAGHIGG.Remove(JJKNCOLEFOO);
		}
		KEBPIHLGNJA.BPHECINOEEH(JJKNCOLEFOO);
	}

	public void NBGMEACMBDG(NFFNPGPEHCI JJKNCOLEFOO, MonoBehaviour KEILPHHKMLP, CLAAPKCHCDF GDOKHMHOCKH = CLAAPKCHCDF.TargetDisActiveDoStop)
	{
		CKLNNKOANJP(KEBPIHLGNJA, JJKNCOLEFOO, KEILPHHKMLP, GDOKHMHOCKH);
	}

	public void KPOBJBNKLJP()
	{
		PKMIEHGJHNO(EHCMMOLACNH);
		PKMIEHGJHNO(KEBPIHLGNJA, DBAFOIJIEJH: true);
	}

	private void DGLECMDLDAK(global::PGMOLKLFINC<NFFNPGPEHCI> IAPMIPHKNOD, NFFNPGPEHCI FGNENDIPBHM)
	{
		if (IAPMIPHKNOD.LKGABACBFJG == null || !IAPMIPHKNOD.LKGABACBFJG.TryGetValue(FGNENDIPBHM, out var value) || value)
		{
			if (IAPMIPHKNOD == EHCMMOLACNH)
			{
				NGIIBKFMDOP(FGNENDIPBHM);
			}
			else if (IAPMIPHKNOD == KEBPIHLGNJA)
			{
				FGNENDIPBHM();
			}
		}
	}

	public void NBGMEACMBDG(NFFNPGPEHCI JJKNCOLEFOO)
	{
		CKLNNKOANJP(KEBPIHLGNJA, JJKNCOLEFOO);
	}

	public void BKLNOBHICGJ(NFFNPGPEHCI JJKNCOLEFOO, MonoBehaviour KEILPHHKMLP, CLAAPKCHCDF GDOKHMHOCKH = CLAAPKCHCDF.TargetDisActiveDoStop)
	{
		CKLNNKOANJP(EHCMMOLACNH, JJKNCOLEFOO, KEILPHHKMLP, GDOKHMHOCKH);
	}
}
