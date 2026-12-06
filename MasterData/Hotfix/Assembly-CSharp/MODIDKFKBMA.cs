using System.Collections.Generic;

public class MODIDKFKBMA : NNMDFGDHBIO
{
	private Dictionary<uint, Dictionary<GKLICMGGPHN, HashSet<uint>>> EEMJOIEMNMK = new Dictionary<uint, Dictionary<GKLICMGGPHN, HashSet<uint>>>(8);

	public GKLICMGGPHN KJEDELDAEMA(uint EOIDFOCBBEJ, uint KPBDHGCCCKP)
	{
		if (EOIDFOCBBEJ == KPBDHGCCCKP)
		{
			return GKLICMGGPHN.Friendly;
		}
		if (EEMJOIEMNMK.TryGetValue(EOIDFOCBBEJ, out var value))
		{
			if (value.get_Item(GKLICMGGPHN.Neutral).Contains(KPBDHGCCCKP))
			{
				return GKLICMGGPHN.Neutral;
			}
			if (value.get_Item(GKLICMGGPHN.Friendly).Contains(KPBDHGCCCKP))
			{
				return GKLICMGGPHN.Friendly;
			}
		}
		return GKLICMGGPHN.Hostile;
	}

	public override void DMACILDKJIL()
	{
	}

	public override void BIAFEHHDHEF()
	{
		LKPKEOCIFAI.EJAELOELOBJ.ForcePreLoadAll();
		foreach (NEGNOPPNOHG item in LKPKEOCIFAI.EJAELOELOBJ.GetList())
		{
			if (!EEMJOIEMNMK.TryGetValue(item.IHCHOJFOAAJ, out var value))
			{
				value = new Dictionary<GKLICMGGPHN, HashSet<uint>>(2);
				value.Add(GKLICMGGPHN.Neutral, new HashSet<uint>());
				value.Add(GKLICMGGPHN.Friendly, new HashSet<uint>());
				EEMJOIEMNMK.Add(item.IHCHOJFOAAJ, value);
			}
			foreach (uint item2 in item.NHIMNDINMDL)
			{
				value.get_Item(GKLICMGGPHN.Neutral).Add(item2);
			}
			foreach (uint item3 in item.CLNHCGNIOJO)
			{
				value.get_Item(GKLICMGGPHN.Friendly).Add(item3);
			}
		}
	}

	public override void HFDIIEGCJFF()
	{
		EEMJOIEMNMK.Clear();
	}
}
