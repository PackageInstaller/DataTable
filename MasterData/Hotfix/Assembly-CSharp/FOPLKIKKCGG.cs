using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public static class FOPLKIKKCGG
{
	public static string[] AJALCBLIEAE;

	public static Color KIDEBJAEFNN(int KKGHFGOJGPJ)
	{
		if (KKGHFGOJGPJ == 0)
		{
			return Color.white;
		}
		if (AJALCBLIEAE == null)
		{
			AJALCBLIEAE = LKPKEOCIFAI.CJBBBNEDPJE.EPEPLMEGFPP.Split(FOLNGIKNDAM.DLOCGCPIOLD);
		}
		if (AJALCBLIEAE.Length >= KKGHFGOJGPJ)
		{
			string text = AJALCBLIEAE[KKGHFGOJGPJ - 1];
			if (!text.StartsWith("#"))
			{
				text = "#" + text;
			}
			ColorUtility.TryParseHtmlString(text, out var color);
			return color;
		}
		return Color.white;
	}

	public static FCJFCGHAPFB FJCAOMIMENH(int KKGHFGOJGPJ)
	{
		HNOIJIAPLAD hNOIJIAPLAD = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB;
		int num = ((hNOIJIAPLAD.FEFGJIJLBMB.Count >= KKGHFGOJGPJ) ? hNOIJIAPLAD.FEFGJIJLBMB[KKGHFGOJGPJ - 1] : 0);
		return LKPKEOCIFAI.NOOIBMODHPA.GetDataById(num, ignoreEmpty: true);
	}

	public static List<HHJMIOFNAOC> FECHKNEADCD(uint PAPNJOHELJJ)
	{
		List<HHJMIOFNAOC> list = new List<HHJMIOFNAOC>();
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(PAPNJOHELJJ);
		if (dataById != null)
		{
			foreach (int item in dataById.FEFGJIJLBMB)
			{
				FCJFCGHAPFB dataById2 = LKPKEOCIFAI.NOOIBMODHPA.GetDataById(item);
				if (dataById2 != null && dataById2.OPHCNFHPCBI != null)
				{
					list.Add(dataById2.OPHCNFHPCBI);
				}
			}
		}
		return list;
	}

	public static int MCGDCHDFKCB(uint LKJJDDCIOML, List<int> DMNNJOHAJNA)
	{
		if (DMNNJOHAJNA == null)
		{
			return 0;
		}
		for (int i = 0; i < DMNNJOHAJNA.Count; i++)
		{
			FCJFCGHAPFB dataById = LKPKEOCIFAI.NOOIBMODHPA.GetDataById(DMNNJOHAJNA.get_Item(i));
			if (dataById == null)
			{
				continue;
			}
			string[] array = dataById.NALIIOEGOEI.Split(FOLNGIKNDAM.DLOCGCPIOLD);
			for (int j = 0; j < array.Length; j++)
			{
				if (uint.TryParse(array[j], out var result) && LKJJDDCIOML == result)
				{
					return 1;
				}
			}
			array = dataById.IELLMCKELLK.Split(FOLNGIKNDAM.DLOCGCPIOLD);
			for (int j = 0; j < array.Length; j++)
			{
				if (uint.TryParse(array[j], out var result2) && LKJJDDCIOML == result2)
				{
					return 2;
				}
			}
		}
		return 0;
	}

	public static float BFGOCOCOBBP(int OHGNCLJIIIE, int JFDBEBMJNEE, float MEEPBPJJGMN = 0.4f)
	{
		int num = OHGNCLJIIIE / 2;
		if (OHGNCLJIIIE % 2 == 1)
		{
			return MEEPBPJJGMN * (float)(JFDBEBMJNEE - num);
		}
		return MEEPBPJJGMN * ((float)(JFDBEBMJNEE - num) + 0.5f);
	}
}
