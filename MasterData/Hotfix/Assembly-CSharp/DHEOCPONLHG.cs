using System.Collections.Generic;
using UnityEngine;

public static class DHEOCPONLHG
{
	public static Dictionary<string, int> NMFACFJGJIF;

	static DHEOCPONLHG()
	{
		NMFACFJGJIF = new Dictionary<string, int>();
		for (int i = 0; i < 32; i++)
		{
			string text = LayerMask.LayerToName(i);
			if (!string.IsNullOrEmpty(text) && !NMFACFJGJIF.ContainsKey(text))
			{
				NMFACFJGJIF.Add(text, i);
			}
		}
	}

	public static int PPOMFPJJPFJ(string LOFOELMBDBM)
	{
		if (NMFACFJGJIF.TryGetValue(LOFOELMBDBM, out var value))
		{
			return value;
		}
		return -1;
	}
}
