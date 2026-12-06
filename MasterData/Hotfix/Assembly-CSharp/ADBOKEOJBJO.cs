using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class ADBOKEOJBJO : Singleton<ADBOKEOJBJO>
{
	private static Dictionary<Type, Type> BKCOPBDLCPE;

	private Dictionary<int, List<JAGBMBGBLGN>> OCDFAEPLECC = new Dictionary<int, List<JAGBMBGBLGN>>();

	private JAGBMBGBLGN AAHOLFEIFNK<T>(Transform NMMILDIJDLE)
	{
		JAGBMBGBLGN jAGBMBGBLGN = (JAGBMBGBLGN)Activator.CreateInstance(BKCOPBDLCPE.get_Item(typeof(T)));
		jAGBMBGBLGN.CPHAJOBJLKL(NMMILDIJDLE);
		return jAGBMBGBLGN;
	}

	public void GCOIBHGFMOC()
	{
		foreach (KeyValuePair<int, List<JAGBMBGBLGN>> item in OCDFAEPLECC)
		{
			foreach (JAGBMBGBLGN item2 in item.Value)
			{
				item2.BGEOHDGJPOC();
			}
		}
		OCDFAEPLECC.Clear();
	}

	static ADBOKEOJBJO()
	{
		BKCOPBDLCPE = new Dictionary<Type, Type>();
		BKCOPBDLCPE.Add(typeof(HOOKCBGHHLC), typeof(IIOHEANGFEO));
		BKCOPBDLCPE.Add(typeof(AMOLJFDNBBA), typeof(DNHGPBOPGIK));
		BKCOPBDLCPE.Add(typeof(PIGELAPMIHL), typeof(BEPMKNPHEMM));
	}

	public void AJEODGCDBDF<T>(Transform NMMILDIJDLE, int IHCHOJFOAAJ, T FCMKJABEDAA, bool KHGFLENCFJF = true, uint EICKOKPLAJM = 0u, uint KJIHJJBIAOP = 0u)
	{
		if (OCDFAEPLECC.ContainsKey(IHCHOJFOAAJ))
		{
			List<JAGBMBGBLGN> list = OCDFAEPLECC.get_Item(IHCHOJFOAAJ);
			JAGBMBGBLGN jAGBMBGBLGN = null;
			int num = 0;
			for (int num2 = list.Count - 1; num2 >= 0; num2--)
			{
				if (list.get_Item(num2).CHBHOPHEGHL())
				{
					if (jAGBMBGBLGN == null && list.get_Item(num2).GetType() == BKCOPBDLCPE.get_Item(typeof(T)))
					{
						jAGBMBGBLGN = list.get_Item(num2);
					}
				}
				else
				{
					num++;
				}
			}
			if (jAGBMBGBLGN == null)
			{
				jAGBMBGBLGN = AAHOLFEIFNK<T>(NMMILDIJDLE);
				jAGBMBGBLGN.KBDLFCFEFNB(KHGFLENCFJF, IHCHOJFOAAJ);
				jAGBMBGBLGN.FJCKNDEFDKB(FCMKJABEDAA, num, EICKOKPLAJM, KJIHJJBIAOP);
				OCDFAEPLECC.get_Item(IHCHOJFOAAJ).Add(jAGBMBGBLGN);
			}
			else
			{
				jAGBMBGBLGN.KBDLFCFEFNB(KHGFLENCFJF, IHCHOJFOAAJ);
				jAGBMBGBLGN.CDHKMPEHKPC(FCMKJABEDAA, num, EICKOKPLAJM, KJIHJJBIAOP);
			}
		}
		else
		{
			JAGBMBGBLGN jAGBMBGBLGN2 = AAHOLFEIFNK<T>(NMMILDIJDLE);
			jAGBMBGBLGN2.KBDLFCFEFNB(KHGFLENCFJF, IHCHOJFOAAJ);
			jAGBMBGBLGN2.FJCKNDEFDKB(FCMKJABEDAA, 0, EICKOKPLAJM, KJIHJJBIAOP);
			List<JAGBMBGBLGN> value = new List<JAGBMBGBLGN> { jAGBMBGBLGN2 };
			OCDFAEPLECC.Add(IHCHOJFOAAJ, value);
		}
	}

	public void IKMDDOILJOO(int IHCHOJFOAAJ)
	{
		if (OCDFAEPLECC.ContainsKey(IHCHOJFOAAJ))
		{
			for (int i = 0; i < OCDFAEPLECC.get_Item(IHCHOJFOAAJ).Count; i++)
			{
				OCDFAEPLECC.get_Item(IHCHOJFOAAJ).get_Item(i).BGEOHDGJPOC();
			}
			OCDFAEPLECC.get_Item(IHCHOJFOAAJ).Clear();
		}
		OCDFAEPLECC.Remove(IHCHOJFOAAJ);
	}
}
