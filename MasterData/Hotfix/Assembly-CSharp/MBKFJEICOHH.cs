using System.Collections.Generic;
using LogEngine;

public class MBKFJEICOHH<T> : global::IOJJCKLMGLH<T>
{
	protected List<global::PBICOGFMMKG<T>> BPDBNNGEGMA = new List<global::PBICOGFMMKG<T>>();

	protected List<int> LPHCPHCIOAJ = new List<int>();

	public int PLOJGEPEHHL => BPDBNNGEGMA.Count;

	public void HMPMAJCDNJF(global::PBICOGFMMKG<T> AHPOEELGFKG)
	{
		BPDBNNGEGMA.Add(AHPOEELGFKG);
	}

	public void PACHJMGDFBE(List<int> GLKDMCJBHII)
	{
		LPHCPHCIOAJ.Clear();
		LPHCPHCIOAJ.AddRange(GLKDMCJBHII);
	}

	public void GMFJBJADNIP(List<T> OKMJIJMCBGF, List<T> HHMLDMAPCHM)
	{
		HHMLDMAPCHM.Clear();
		for (int i = 0; i < OKMJIJMCBGF.Count; i++)
		{
			T val = OKMJIJMCBGF.get_Item(i);
			if (EEEDDKBOKLB(val))
			{
				HHMLDMAPCHM.Add(val);
			}
		}
	}

	public void PACHJMGDFBE(int JFDBEBMJNEE, int GLKDMCJBHII)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= BPDBNNGEGMA.Count)
		{
			LoggerHelper.Error($"设置的filter位置不在已有的规则内容内。index:{JFDBEBMJNEE}");
			return;
		}
		while (JFDBEBMJNEE >= LPHCPHCIOAJ.Count)
		{
			LPHCPHCIOAJ.Add(0);
		}
		LPHCPHCIOAJ.set_Item(JFDBEBMJNEE, GLKDMCJBHII);
	}

	public int BKMNPBABOOM(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= BPDBNNGEGMA.Count)
		{
			LoggerHelper.Error($"获取的filter位置不在已有的规则内容内。index:{JFDBEBMJNEE}");
			return 0;
		}
		if (JFDBEBMJNEE >= LPHCPHCIOAJ.Count)
		{
			return 0;
		}
		return LPHCPHCIOAJ.get_Item(JFDBEBMJNEE);
	}

	private bool EEEDDKBOKLB(T IMBDBDFDNLH)
	{
		bool result = true;
		for (int i = 0; i < BPDBNNGEGMA.Count && i < LPHCPHCIOAJ.Count; i++)
		{
			int num = LPHCPHCIOAJ.get_Item(i);
			if (num <= 0)
			{
				continue;
			}
			bool flag = false;
			global::PBICOGFMMKG<T> pBICOGFMMKG = BPDBNNGEGMA.get_Item(i);
			for (int j = 0; j < pBICOGFMMKG.KDNAHLLNEFB.Count; j++)
			{
				if ((num & (1 << j)) > 0 && pBICOGFMMKG.KDNAHLLNEFB.get_Item(j).NHJEPJPHBEB(IMBDBDFDNLH))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public List<int> BKMNPBABOOM()
	{
		return LPHCPHCIOAJ;
	}

	public List<global::PBICOGFMMKG<T>> OANJOCKGOHH()
	{
		return BPDBNNGEGMA;
	}

	public void KEBILAJFAKG()
	{
		LPHCPHCIOAJ.Clear();
	}
}
