using System;
using System.Collections.Generic;

public abstract class AGIDMJMDBGA : JFKCECHCMMP
{
	protected List<JFKCECHCMMP> OGFJCNGPCEO = new List<JFKCECHCMMP>();

	public void LMFDIBCAOKH(Action<List<JFKCECHCMMP>, int, JFKCECHCMMP> EKKHGACDHMG)
	{
		if (OGFJCNGPCEO == null)
		{
			return;
		}
		for (int i = 0; i < OGFJCNGPCEO.Count; i++)
		{
			JFKCECHCMMP jFKCECHCMMP = OGFJCNGPCEO.get_Item(i);
			if (jFKCECHCMMP is AGIDMJMDBGA aGIDMJMDBGA)
			{
				aGIDMJMDBGA.LMFDIBCAOKH(EKKHGACDHMG);
			}
			else
			{
				EKKHGACDHMG?.Invoke(OGFJCNGPCEO, i, jFKCECHCMMP);
			}
		}
	}

	public bool JFBHFONJBPJ<T>(ref List<T> PLDNADKNAIA) where T : JFKCECHCMMP
	{
		if (OGFJCNGPCEO == null)
		{
			return false;
		}
		foreach (JFKCECHCMMP item2 in OGFJCNGPCEO)
		{
			if (item2 is T item)
			{
				if (PLDNADKNAIA == null)
				{
					PLDNADKNAIA = new List<T>();
				}
				PLDNADKNAIA.Add(item);
			}
			else if (item2 is AGIDMJMDBGA aGIDMJMDBGA)
			{
				aGIDMJMDBGA.JFBHFONJBPJ(ref PLDNADKNAIA);
			}
		}
		return PLDNADKNAIA != null;
	}

	public bool GMKIAOMPEAK<T>(out T PLDNADKNAIA) where T : JFKCECHCMMP
	{
		if (OGFJCNGPCEO == null)
		{
			PLDNADKNAIA = default;
			return false;
		}
		foreach (JFKCECHCMMP item in OGFJCNGPCEO)
		{
			if (item is T val)
			{
				PLDNADKNAIA = val;
				return true;
			}
			if (item is AGIDMJMDBGA aGIDMJMDBGA)
			{
				return aGIDMJMDBGA.GMKIAOMPEAK<T>(out PLDNADKNAIA);
			}
		}
		PLDNADKNAIA = default;
		return false;
	}

	public void LMFDIBCAOKH(Action<JFKCECHCMMP> EKKHGACDHMG)
	{
		if (OGFJCNGPCEO == null)
		{
			return;
		}
		for (int i = 0; i < OGFJCNGPCEO.Count; i++)
		{
			JFKCECHCMMP jFKCECHCMMP = OGFJCNGPCEO.get_Item(i);
			if (jFKCECHCMMP is AGIDMJMDBGA aGIDMJMDBGA)
			{
				aGIDMJMDBGA.LMFDIBCAOKH(EKKHGACDHMG);
			}
			else
			{
				EKKHGACDHMG?.Invoke(jFKCECHCMMP);
			}
		}
	}

	public void KEEGOIHEOEA(JFKCECHCMMP FJPEDDJOIPP)
	{
		if (OGFJCNGPCEO == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("当前集合为空，会有条件遗漏添加");
		}
		else
		{
			OGFJCNGPCEO.Add(FJPEDDJOIPP);
		}
	}

	public abstract MKOACACMMOJ BKOOEELFODE(NOIBENINIII OLIOHPIGCIM, NOIBENINIII DKCCIKDMMLJ, CABOLFFPIPE JJKLPBJIONI, NBMOLDKLMIA EFJNAGEOFLA);
}
