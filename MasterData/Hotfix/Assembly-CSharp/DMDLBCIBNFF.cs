using CommonFrameWork;
using UnityEngine;

public class DMDLBCIBNFF : Singleton<DMDLBCIBNFF>
{
	private global::KNKMJFCBJNF<DMDLBCIBNFF> GOPAPKMFLNG;

	private int PPHPBLJOJPD;

	public void Update()
	{
		float aANEOANGHGB = ((PPHPBLJOJPD == Time.frameCount) ? 0f : Time.unscaledDeltaTime);
		if (GOPAPKMFLNG != null)
		{
			GOPAPKMFLNG.Update(Time.deltaTime, aANEOANGHGB);
		}
		if (PPHPBLJOJPD != Time.frameCount)
		{
			PPHPBLJOJPD = Time.frameCount;
		}
	}

	public global::LKIEDBJHDOG<DMDLBCIBNFF> ABANDHNPMCN()
	{
		return GOPAPKMFLNG.LNIBOOHEIAD;
	}

	private void FAGMBBLGAGD<T>(object LCHDHKPOFMB = null) where T : global::LKIEDBJHDOG<DMDLBCIBNFF>
	{
		if (GOPAPKMFLNG == null)
		{
			global::LKIEDBJHDOG<DMDLBCIBNFF>[] bJFADKFHDDO = new global::LKIEDBJHDOG<DMDLBCIBNFF>[6]
			{
				new EKPPMLKDBEF(),
				new JEAJEMFICKP(),
				new EOIDIGOHMNL(),
				new DLEGKMCFJBB(),
				new DFPDLEICCNG(),
				new LPHNHDHMMBO()
			};
			GOPAPKMFLNG = global::KNKMJFCBJNF<DMDLBCIBNFF>.CPHAJOBJLKL("CandyCatchFSM", this, new KCLPNHPOOHO(), bJFADKFHDDO);
			GOPAPKMFLNG.Start<T>(LCHDHKPOFMB);
		}
	}

	public void EPBEHHGDLNI<T>(object LCHDHKPOFMB = null) where T : global::LKIEDBJHDOG<DMDLBCIBNFF>
	{
		if (GOPAPKMFLNG != null)
		{
			GOPAPKMFLNG.OBOONDNMPED<T>(LCHDHKPOFMB);
		}
	}

	public void DDDJDACDHKI()
	{
		FAGMBBLGAGD<EKPPMLKDBEF>();
	}

	public void GCOIBHGFMOC()
	{
		if (GOPAPKMFLNG != null)
		{
			GOPAPKMFLNG.KDJGOAOGOLM();
			GOPAPKMFLNG = null;
		}
		HHDHEEPJKHB();
	}

	public bool NOCLJFDKOHK<T>()
	{
		if (GOPAPKMFLNG == null)
		{
			return false;
		}
		return GOPAPKMFLNG.LNIBOOHEIAD is T;
	}
}
