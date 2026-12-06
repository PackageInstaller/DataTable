using System;
using System.Collections.Generic;
using System.Linq;
using LogEngine;
using UnityEngine;

public class OCKAAAOJGID<T> : CEGHPMPHLCF
{
	public global::PGMOLKLFINC<global::LCLLGHKCLLJ<T>> EHCMMOLACNH;

	public global::PGMOLKLFINC<global::LCLLGHKCLLJ<T>> KEBPIHLGNJA;

	public Dictionary<global::LCLLGHKCLLJ<T>, ENADKNADMNK> DKHDGAGHIGG;

	public bool KBLNMALGMPN
	{
		get
		{
			if (EHCMMOLACNH.PLOJGEPEHHL <= 0)
			{
				return KEBPIHLGNJA.PLOJGEPEHHL > 0;
			}
			return true;
		}
	}

	public void MODICEEOPPK(global::LCLLGHKCLLJ<T> JJKNCOLEFOO)
	{
		if (EHCMMOLACNH.BPHECINOEEH(JJKNCOLEFOO) && DKHDGAGHIGG != null)
		{
			DKHDGAGHIGG.Remove(JJKNCOLEFOO);
		}
		KEBPIHLGNJA.BPHECINOEEH(JJKNCOLEFOO);
	}

	private void DGLECMDLDAK(global::PGMOLKLFINC<global::LCLLGHKCLLJ<T>> IAPMIPHKNOD, global::LCLLGHKCLLJ<T> FGNENDIPBHM, T DMLAAAJAFLL)
	{
		if (IAPMIPHKNOD.LKGABACBFJG == null || !IAPMIPHKNOD.LKGABACBFJG.TryGetValue(FGNENDIPBHM, out var value) || value)
		{
			if (IAPMIPHKNOD == EHCMMOLACNH)
			{
				NGIIBKFMDOP(FGNENDIPBHM, DMLAAAJAFLL);
			}
			else if (IAPMIPHKNOD == KEBPIHLGNJA)
			{
				FGNENDIPBHM(DMLAAAJAFLL);
			}
		}
	}

	private void NGIIBKFMDOP(global::LCLLGHKCLLJ<T> OIAPNLFMIFI, T DMLAAAJAFLL)
	{
		try
		{
			ENADKNADMNK value;
			if (DKHDGAGHIGG == null)
			{
				OIAPNLFMIFI(DMLAAAJAFLL);
			}
			else if (DKHDGAGHIGG.TryGetValue(OIAPNLFMIFI, out value))
			{
				if (value.NIFDFNMCGCF == null)
				{
					if (value.BFPDEPBEOAK == CLAAPKCHCDF.TargetNoneDoNothing)
					{
						OIAPNLFMIFI(DMLAAAJAFLL);
					}
					else
					{
						MODICEEOPPK(OIAPNLFMIFI);
					}
				}
				else if (!value.NIFDFNMCGCF.enabled || !value.NIFDFNMCGCF.gameObject.activeSelf)
				{
					if (value.BFPDEPBEOAK == CLAAPKCHCDF.TargetDisActiveDoNothing)
					{
						OIAPNLFMIFI(DMLAAAJAFLL);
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
					OIAPNLFMIFI(DMLAAAJAFLL);
				}
			}
			else
			{
				OIAPNLFMIFI(DMLAAAJAFLL);
			}
		}
		catch (Exception ex)
		{
			LoggerHelper.Error(ex.Message + "\n" + ex.StackTrace);
		}
	}

	public void NBGMEACMBDG(global::LCLLGHKCLLJ<T> JJKNCOLEFOO)
	{
		CKLNNKOANJP(KEBPIHLGNJA, JJKNCOLEFOO);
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

	public OCKAAAOJGID(int FAEEMNPAEKL = 4)
	{
		if (FAEEMNPAEKL <= 0)
		{
			FAEEMNPAEKL = 8;
		}
		EHCMMOLACNH = new global::PGMOLKLFINC<global::LCLLGHKCLLJ<T>>(FAEEMNPAEKL);
		KEBPIHLGNJA = new global::PGMOLKLFINC<global::LCLLGHKCLLJ<T>>(FAEEMNPAEKL);
	}

	public void BKLNOBHICGJ(global::LCLLGHKCLLJ<T> JJKNCOLEFOO, MonoBehaviour KEILPHHKMLP = null, CLAAPKCHCDF GDOKHMHOCKH = CLAAPKCHCDF.TargetNoneDoStop)
	{
		if (null == KEILPHHKMLP)
		{
			GDOKHMHOCKH = CLAAPKCHCDF.TargetNoneDoNothing;
		}
		CKLNNKOANJP(EHCMMOLACNH, JJKNCOLEFOO, KEILPHHKMLP, GDOKHMHOCKH);
	}

	public void KPOBJBNKLJP(T DMLAAAJAFLL)
	{
		PKMIEHGJHNO(EHCMMOLACNH, DMLAAAJAFLL);
		PKMIEHGJHNO(KEBPIHLGNJA, DMLAAAJAFLL, DBAFOIJIEJH: true);
	}

	private void CKLNNKOANJP(global::PGMOLKLFINC<global::LCLLGHKCLLJ<T>> IAPMIPHKNOD, global::LCLLGHKCLLJ<T> JJKNCOLEFOO, MonoBehaviour KEILPHHKMLP = null, CLAAPKCHCDF GDOKHMHOCKH = CLAAPKCHCDF.TargetNoneDoNothing, string GMBEAFBHHHH = null, string LJOKKHADJFE = null, int HLMICCCFHDE = 0)
	{
		if (IAPMIPHKNOD.LDLOOKIHCMO(JJKNCOLEFOO) && GDOKHMHOCKH != CLAAPKCHCDF.TargetNoneDoNothing && IAPMIPHKNOD == EHCMMOLACNH)
		{
			if (DKHDGAGHIGG == null)
			{
				DKHDGAGHIGG = new Dictionary<global::LCLLGHKCLLJ<T>, ENADKNADMNK>();
			}
			DKHDGAGHIGG.set_Item(JJKNCOLEFOO, new ENADKNADMNK
			{
				NIFDFNMCGCF = KEILPHHKMLP,
				BFPDEPBEOAK = GDOKHMHOCKH
			});
		}
	}

	private void PKMIEHGJHNO(global::PGMOLKLFINC<global::LCLLGHKCLLJ<T>> IAPMIPHKNOD, T DMLAAAJAFLL, bool DBAFOIJIEJH = false)
	{
		try
		{
			IAPMIPHKNOD.LOCKCGNJKJN();
			if (DBAFOIJIEJH)
			{
				while (IAPMIPHKNOD.MDOEPDEILIN.Count > 0)
				{
					global::LCLLGHKCLLJ<T> lCLLGHKCLLJ = IAPMIPHKNOD.MDOEPDEILIN.FirstOrDefault();
					if (lCLLGHKCLLJ == null)
					{
						break;
					}
					IAPMIPHKNOD.MDOEPDEILIN.Remove(lCLLGHKCLLJ);
					DGLECMDLDAK(IAPMIPHKNOD, lCLLGHKCLLJ, DMLAAAJAFLL);
				}
			}
			else
			{
				foreach (global::LCLLGHKCLLJ<T> item in IAPMIPHKNOD.MDOEPDEILIN)
				{
					DGLECMDLDAK(IAPMIPHKNOD, item, DMLAAAJAFLL);
				}
			}
			IAPMIPHKNOD.INNHAOBEHPO();
		}
		catch (Exception ex)
		{
			LoggerHelper.Error(ex.Message + "\n" + ex.StackTrace);
		}
	}
}
