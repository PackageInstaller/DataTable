using System.Collections.Generic;
using UnityEngine;

public class ILBDMBKPNMG
{
	private List<Rect> PCGLAGKGIDP = new List<Rect>();

	public void NIJCKENBIHJ()
	{
		PCGLAGKGIDP.Clear();
	}

	public void LDLOOKIHCMO(Rect ODKMBEEDKME)
	{
		PCGLAGKGIDP.Add(ODKMBEEDKME);
	}

	public bool LELAAMKKANP(Rect ODKMBEEDKME, out float LEDKBCLFLEL)
	{
		if (PCGLAGKGIDP.Count == 0)
		{
			LEDKBCLFLEL = 0f;
			return true;
		}
		return LELAAMKKANP(ODKMBEEDKME.x, ODKMBEEDKME.y, ODKMBEEDKME.width, ODKMBEEDKME.height, out LEDKBCLFLEL);
	}

	public bool LELAAMKKANP(float MDLJCPCEJCM, float JNMGEKPDOCF, float IEPEBCKJHKF, float PMLLAOBEDGB, out float LEDKBCLFLEL)
	{
		if (PCGLAGKGIDP.Count == 0)
		{
			LEDKBCLFLEL = 0f;
			return true;
		}
		Rect other = new Rect(MDLJCPCEJCM, JNMGEKPDOCF, IEPEBCKJHKF, PMLLAOBEDGB);
		for (int i = 0; i < PCGLAGKGIDP.Count; i++)
		{
			if (PCGLAGKGIDP.get_Item(i).Overlaps(other))
			{
				LEDKBCLFLEL = PCGLAGKGIDP.get_Item(i).xMax + 5f;
				return false;
			}
		}
		LEDKBCLFLEL = 0f;
		return true;
	}
}
