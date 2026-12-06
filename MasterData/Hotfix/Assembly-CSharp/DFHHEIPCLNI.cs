using System.Collections.Generic;

public class DFHHEIPCLNI<T> where T : MPHOFODGKPA, new()
{
	private Dictionary<ulong, FBBAFDMAOON> NBEMHKDCJFL = new Dictionary<ulong, FBBAFDMAOON>();

	private List<T> PEOPFOCCHJA = new List<T>();

	private FBBAFDMAOON GKINEIAHPAB;

	private T LPGAJFOGGHB;

	public void ALCHAHNNKFM(ulong FJLPDJOIEAI, bool BMLCEHJNMJD)
	{
		if (BMLCEHJNMJD)
		{
			if (LPGAJFOGGHB != null)
			{
				LPGAJFOGGHB.BGEOHDGJPOC();
				LPGAJFOGGHB = null;
				GKINEIAHPAB = null;
			}
			return;
		}
		FBBAFDMAOON value = null;
		if (!NBEMHKDCJFL.TryGetValue(FJLPDJOIEAI, out value))
		{
			return;
		}
		NBEMHKDCJFL.Remove(FJLPDJOIEAI);
		if (PEOPFOCCHJA.Contains(value.IAONNKEFGHI as T))
		{
			PEOPFOCCHJA.Remove(value.IAONNKEFGHI as T);
		}
		foreach (FBBAFDMAOON value2 in value.IAONNKEFGHI.JLBHOFBPFAC.Values)
		{
			if (value2.HCJPPENCLFB != FJLPDJOIEAI)
			{
				NIAFAKINJLE(value2);
			}
		}
	}

	public void NLKGGJJNMNM(FBBAFDMAOON OBJGCJLPLMF, bool BMLCEHJNMJD)
	{
		if (BMLCEHJNMJD)
		{
			if (LPGAJFOGGHB == null)
			{
				LPGAJFOGGHB = new T();
			}
			else
			{
				LPGAJFOGGHB.GGMBBFPLMHH();
			}
			LPGAJFOGGHB.LPGHBBNLIFA(OBJGCJLPLMF);
			LPGAJFOGGHB.ALMIJNGGIPC();
			LPGAJFOGGHB.ENFCNBDNALJ(DKGGFGBKJKE: true);
			GKINEIAHPAB = OBJGCJLPLMF;
		}
		else
		{
			NIAFAKINJLE(OBJGCJLPLMF);
			NBEMHKDCJFL.Add(OBJGCJLPLMF.HCJPPENCLFB, OBJGCJLPLMF);
		}
	}

	public void BGEOHDGJPOC()
	{
		foreach (T item in PEOPFOCCHJA)
		{
			item.BGEOHDGJPOC();
		}
		PEOPFOCCHJA.Clear();
		if (LPGAJFOGGHB != null)
		{
			LPGAJFOGGHB.BGEOHDGJPOC();
			LPGAJFOGGHB = null;
		}
	}

	private void NIAFAKINJLE(FBBAFDMAOON OBJGCJLPLMF)
	{
		List<FBBAFDMAOON> list = new List<FBBAFDMAOON>();
		foreach (FBBAFDMAOON value in NBEMHKDCJFL.Values)
		{
			if (value.HCJPPENCLFB != OBJGCJLPLMF.HCJPPENCLFB && value.IGANCIMPHNK.PFGEIIMKBKL(OBJGCJLPLMF.IGANCIMPHNK))
			{
				list.Add(value);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			list.get_Item(i).IAONNKEFGHI.BGEOHDGJPOC();
			if (PEOPFOCCHJA.Contains(list.get_Item(i).IAONNKEFGHI as T))
			{
				PEOPFOCCHJA.Remove(list.get_Item(i).IAONNKEFGHI as T);
			}
			list.get_Item(i).IAONNKEFGHI = null;
		}
		list.Add(OBJGCJLPLMF);
		T val = new T();
		val.LPGHBBNLIFA(list);
		val.ALMIJNGGIPC();
		val.ENFCNBDNALJ(!DMAIBPDOCDD.CNEGNMJOJDI.KBJEEOMGKAI);
		PEOPFOCCHJA.Add(val);
	}

	public void NLKGGJJNMNM(int KHBJPMGNHOC, int LGDGJGJDDOA, int AIJEGINEDJP, int FFEENLBCEIF, ulong FJLPDJOIEAI, bool BMLCEHJNMJD)
	{
		DFPPOJADPOJ iGANCIMPHNK = new DFPPOJADPOJ(new NILHJCGNPPL(KHBJPMGNHOC, LGDGJGJDDOA), new NILHJCGNPPL(KHBJPMGNHOC + AIJEGINEDJP, LGDGJGJDDOA + FFEENLBCEIF));
		FBBAFDMAOON oBJGCJLPLMF = new FBBAFDMAOON(FJLPDJOIEAI, iGANCIMPHNK);
		NLKGGJJNMNM(oBJGCJLPLMF, BMLCEHJNMJD);
	}

	public void KBJEEOMGKAI(bool PIEJCMLCBBL)
	{
		foreach (T item in PEOPFOCCHJA)
		{
			item.GIHFCMGBOGI(!PIEJCMLCBBL);
		}
	}
}
