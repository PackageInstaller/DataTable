using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class IMPDNPHCNMH : Singleton<IMPDNPHCNMH>
{
	private Dictionary<uint, BAHDIBOHMNH> LHNMIFHJMIK = new Dictionary<uint, BAHDIBOHMNH>();

	private List<BAHDIBOHMNH> AFKNJGMAKAL = new List<BAHDIBOHMNH>();

	private List<uint> BEHIACFADJO = new List<uint>();

	private List<BAHDIBOHMNH> LLHKAGINBLP = new List<BAHDIBOHMNH>();

	private List<BAHDIBOHMNH> LBNLEOMGIEK = new List<BAHDIBOHMNH>();

	private uint NEOGNDBKPPD;

	private Dictionary<KEOOFMNKAFO, Dictionary<uint, List<BAHDIBOHMNH>>> JADLGDFJAMG = new Dictionary<KEOOFMNKAFO, Dictionary<uint, List<BAHDIBOHMNH>>>();

	public bool PPDOJGIIFDO(BAHDIBOHMNH FPGEFLMBLHH)
	{
		if (LHNMIFHJMIK.ContainsKey(FPGEFLMBLHH.GPNEDNDNELJ))
		{
			return false;
		}
		LLHKAGINBLP.Add(FPGEFLMBLHH);
		return true;
	}

	public void Update()
	{
		for (int i = 0; i < AFKNJGMAKAL.Count; i++)
		{
			BAHDIBOHMNH bAHDIBOHMNH = AFKNJGMAKAL.get_Item(i);
			if (bAHDIBOHMNH == null)
			{
				LoggerHelper.Error("空的模型！");
			}
			else if (bAHDIBOHMNH.JFJGMMKALLB)
			{
				BEHIACFADJO.Add(bAHDIBOHMNH.GPNEDNDNELJ);
			}
			else
			{
				bAHDIBOHMNH.MNJCDHPHIBP();
			}
		}
		for (int j = 0; j < BEHIACFADJO.Count; j++)
		{
			uint key = BEHIACFADJO.get_Item(j);
			if (LHNMIFHJMIK.ContainsKey(key))
			{
				BAHDIBOHMNH item = LHNMIFHJMIK.get_Item(key);
				IJOKAFJJAFM(LHNMIFHJMIK.get_Item(key));
				LHNMIFHJMIK.Remove(key);
				AFKNJGMAKAL.Remove(item);
			}
		}
		BEHIACFADJO.Clear();
		for (int k = 0; k < LLHKAGINBLP.Count; k++)
		{
			LHNMIFHJMIK.set_Item(LLHKAGINBLP.get_Item(k).GPNEDNDNELJ, LLHKAGINBLP.get_Item(k));
			AFKNJGMAKAL.Add(LLHKAGINBLP.get_Item(k));
		}
		LLHKAGINBLP.Clear();
	}

	public static void ADKADLAICMD(Transform OFMMBJAKPIN, string LOFOELMBDBM)
	{
		foreach (Transform item in OFMMBJAKPIN)
		{
			item.gameObject.layer = LayerMask.NameToLayer(LOFOELMBDBM);
			ADKADLAICMD(item, LOFOELMBDBM);
		}
	}

	public void BCFPBHNMAOC()
	{
		NEOGNDBKPPD = 0u;
		MHOOGHOKEJF();
	}

	public BAHDIBOHMNH KANGBKKPBOB(int PAPJDGEPNMB, uint GHOANJEJADK, GNFAEHCLNDI GLGMNKLPFIB = GNFAEHCLNDI.eFacility, uint CAPNJJLGAAK = 0u, bool INNKBEIFIOH = true)
	{
		BAHDIBOHMNH bAHDIBOHMNH = null;
		switch (PAPJDGEPNMB)
		{
		case 1:
			bAHDIBOHMNH = EMBOHLCEEJK<BEKOAPLJOFP>((KEOOFMNKAFO)PAPJDGEPNMB, GHOANJEJADK, GLGMNKLPFIB, CAPNJJLGAAK, INNKBEIFIOH);
			break;
		case 2:
			bAHDIBOHMNH = EMBOHLCEEJK<AOJKGKHLKGO>((KEOOFMNKAFO)PAPJDGEPNMB, CAPNJJLGAAK, GLGMNKLPFIB);
			break;
		}
		if (bAHDIBOHMNH == null)
		{
			return null;
		}
		if (PPDOJGIIFDO(bAHDIBOHMNH))
		{
			return bAHDIBOHMNH;
		}
		return null;
	}

	public void MHOOGHOKEJF()
	{
		foreach (KeyValuePair<uint, BAHDIBOHMNH> item in LHNMIFHJMIK)
		{
			BAHDIBOHMNH value = item.Value;
			if (value != null)
			{
				value.OFCHJEBIIKP();
				value.BGEOHDGJPOC();
			}
		}
		LHNMIFHJMIK.Clear();
		AFKNJGMAKAL.Clear();
		for (int i = 0; i < LLHKAGINBLP.Count; i++)
		{
			if (LLHKAGINBLP.get_Item(i) != null)
			{
				LLHKAGINBLP.get_Item(i).OFCHJEBIIKP();
				LLHKAGINBLP.get_Item(i).BGEOHDGJPOC();
			}
		}
		LLHKAGINBLP.Clear();
		foreach (KeyValuePair<KEOOFMNKAFO, Dictionary<uint, List<BAHDIBOHMNH>>> item2 in JADLGDFJAMG)
		{
			foreach (KeyValuePair<uint, List<BAHDIBOHMNH>> item3 in item2.Value)
			{
				List<BAHDIBOHMNH> value2 = item3.Value;
				if (value2 != null)
				{
					for (int j = 0; j < value2.Count; j++)
					{
						value2.get_Item(j).OFCHJEBIIKP();
						value2.get_Item(j).BGEOHDGJPOC();
					}
					value2.Clear();
				}
			}
		}
		JADLGDFJAMG.Clear();
	}

	public void LPGHBBNLIFA()
	{
		if (NEOGNDBKPPD != 0)
		{
			BCFPBHNMAOC();
		}
		NEOGNDBKPPD = 0u;
	}

	private uint KOJPLKBMOMJ()
	{
		do
		{
			NEOGNDBKPPD++;
			if (NEOGNDBKPPD == uint.MaxValue)
			{
				NEOGNDBKPPD = 0u;
				break;
			}
		}
		while (LHNMIFHJMIK.ContainsKey(NEOGNDBKPPD));
		if ((uint)LHNMIFHJMIK.Count >= uint.MaxValue)
		{
			LHNMIFHJMIK.Clear();
		}
		return NEOGNDBKPPD;
	}

	public void PLNDGPBBFBG(BAHDIBOHMNH FPGEFLMBLHH)
	{
		if (JADLGDFJAMG.ContainsKey(FPGEFLMBLHH.NLCEOGLCJCH) && JADLGDFJAMG.get_Item(FPGEFLMBLHH.NLCEOGLCJCH).ContainsKey(FPGEFLMBLHH.ILPBKBJOJJO))
		{
			JADLGDFJAMG.get_Item(FPGEFLMBLHH.NLCEOGLCJCH).get_Item(FPGEFLMBLHH.ILPBKBJOJJO).Remove(FPGEFLMBLHH);
		}
	}

	private void IJOKAFJJAFM(BAHDIBOHMNH FPGEFLMBLHH)
	{
		if (!JADLGDFJAMG.ContainsKey(FPGEFLMBLHH.NLCEOGLCJCH))
		{
			JADLGDFJAMG.Add(FPGEFLMBLHH.NLCEOGLCJCH, new Dictionary<uint, List<BAHDIBOHMNH>>());
		}
		if (!JADLGDFJAMG.get_Item(FPGEFLMBLHH.NLCEOGLCJCH).ContainsKey(FPGEFLMBLHH.ILPBKBJOJJO))
		{
			JADLGDFJAMG.get_Item(FPGEFLMBLHH.NLCEOGLCJCH).Add(FPGEFLMBLHH.ILPBKBJOJJO, new List<BAHDIBOHMNH>());
		}
		JADLGDFJAMG.get_Item(FPGEFLMBLHH.NLCEOGLCJCH).get_Item(FPGEFLMBLHH.ILPBKBJOJJO).Add(FPGEFLMBLHH);
	}

	private T EMBOHLCEEJK<T>(KEOOFMNKAFO PAPJDGEPNMB, uint GHOANJEJADK, GNFAEHCLNDI GLGMNKLPFIB, uint CAPNJJLGAAK = 0u, bool INNKBEIFIOH = true) where T : BAHDIBOHMNH, new()
	{
		if (JADLGDFJAMG.ContainsKey(PAPJDGEPNMB) && JADLGDFJAMG.get_Item(PAPJDGEPNMB).ContainsKey(GHOANJEJADK))
		{
			List<BAHDIBOHMNH> list = JADLGDFJAMG.get_Item(PAPJDGEPNMB).get_Item(GHOANJEJADK);
			if (list.Count > 0)
			{
				for (int num = list.Count - 1; num >= 0; num--)
				{
					BAHDIBOHMNH bAHDIBOHMNH = list.get_Item(num);
					if (bAHDIBOHMNH is T)
					{
						bAHDIBOHMNH.GGMBBFPLMHH(KOJPLKBMOMJ(), GLGMNKLPFIB);
						list.RemoveAt(list.Count - 1);
						return bAHDIBOHMNH as T;
					}
				}
			}
		}
		T val = new T();
		val.NLCEOGLCJCH = PAPJDGEPNMB;
		val.ILPBKBJOJJO = GHOANJEJADK;
		val.CDKBAECEPIN = CAPNJJLGAAK;
		val.GGMBBFPLMHH(KOJPLKBMOMJ(), GLGMNKLPFIB);
		if (INNKBEIFIOH)
		{
			IJOKAFJJAFM(val);
		}
		return val;
	}
}
