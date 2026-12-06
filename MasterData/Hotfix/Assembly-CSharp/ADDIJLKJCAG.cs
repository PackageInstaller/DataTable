using System.Collections.Generic;
using UnityEngine;

public class ADDIJLKJCAG
{
	private readonly Dictionary<Object, uint> LOIKDPGEJIM = new Dictionary<Object, uint>();

	private ADDIJLKJCAG()
	{
	}

	public static ADDIJLKJCAG CPHAJOBJLKL()
	{
		return new ADDIJLKJCAG();
	}

	public T EOOJPPCBNLE<T>(string LJOKKHADJFE) where T : Object
	{
		T val = DKHODDEONKL.EOOJPPCBNLE<T>(LJOKKHADJFE);
		KAJKCHHPIJM(val);
		return val;
	}

	public void KAJKCHHPIJM(Object BPNAMLNEDMJ)
	{
		if ((bool)BPNAMLNEDMJ)
		{
			if (!LOIKDPGEJIM.ContainsKey(BPNAMLNEDMJ))
			{
				LOIKDPGEJIM.Add(BPNAMLNEDMJ, 0u);
			}
			LOIKDPGEJIM.get_Item(BPNAMLNEDMJ)++;
		}
	}

	public void AGCPPIPFKNE()
	{
		foreach (KeyValuePair<Object, uint> item in LOIKDPGEJIM)
		{
			Object key = item.Key;
			uint value = item.Value;
			for (int i = 0; i < value; i++)
			{
				DKHODDEONKL.DEAGFOOGAHP(key);
			}
		}
		LOIKDPGEJIM.Clear();
	}
}
