using System;
using System.Collections.Generic;
using UnityEngine;

public static class EOHGDGHPAMA
{
	private static readonly List<ScrollListChild> NMEOLGJEOIG = new List<ScrollListChild>();

	public static event Action KBELCNEMDOF;

	internal static Transform KIOMHMGBHLJ(out ScrollListChild AGFOOEIJDHF)
	{
		AGFOOEIJDHF = IHAKNJBNBLI();
		if (!(AGFOOEIJDHF != null))
		{
			return null;
		}
		return AGFOOEIJDHF.JBJILGPFMHJ();
	}

	public static void HBADCEFODGB(ScrollListChild EIPIMJNNHOG)
	{
		if (!(EIPIMJNNHOG == null))
		{
			if (!NMEOLGJEOIG.Contains(EIPIMJNNHOG))
			{
				NMEOLGJEOIG.Add(EIPIMJNNHOG);
			}
			KBELCNEMDOF?.Invoke();
		}
	}

	public static void GNCHLMIOCBK(ScrollListChild EIPIMJNNHOG)
	{
		if (NMEOLGJEOIG.Remove(EIPIMJNNHOG))
		{
			KBELCNEMDOF?.Invoke();
		}
	}

	internal static ScrollListChild IHAKNJBNBLI()
	{
		for (int num = NMEOLGJEOIG.Count - 1; num >= 0; num--)
		{
			ScrollListChild scrollListChild = NMEOLGJEOIG.get_Item(num);
			if (scrollListChild == null)
			{
				NMEOLGJEOIG.RemoveAt(num);
			}
			else if (scrollListChild.gameObject.activeInHierarchy)
			{
				return scrollListChild;
			}
		}
		return null;
	}
}
