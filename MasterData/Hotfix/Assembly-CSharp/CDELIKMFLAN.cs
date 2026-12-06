using System;
using System.Collections.Generic;

public class CDELIKMFLAN
{
	private Dictionary<MNKGAKIAFBH, int> EBMDOGAHGMG = new Dictionary<MNKGAKIAFBH, int>();

	public void ICNNIMOGHKF(MNKGAKIAFBH DCNCKLOKFJM)
	{
		if (EBMDOGAHGMG.ContainsKey(DCNCKLOKFJM))
		{
			EBMDOGAHGMG.get_Item(DCNCKLOKFJM)--;
			if (EBMDOGAHGMG.get_Item(DCNCKLOKFJM) <= 0)
			{
				EBMDOGAHGMG.Remove(DCNCKLOKFJM);
			}
		}
	}

	public void LPFJMIANNDB(MNKGAKIAFBH DCNCKLOKFJM)
	{
		if (EBMDOGAHGMG.ContainsKey(DCNCKLOKFJM))
		{
			EBMDOGAHGMG.get_Item(DCNCKLOKFJM)++;
		}
		else
		{
			EBMDOGAHGMG.set_Item(DCNCKLOKFJM, 1);
		}
	}

	public bool IMOGPMEDCFM(MNKGAKIAFBH DCNCKLOKFJM)
	{
		if (EBMDOGAHGMG.ContainsKey(DCNCKLOKFJM))
		{
			return EBMDOGAHGMG.get_Item(DCNCKLOKFJM) > 0;
		}
		return false;
	}

	public MNKGAKIAFBH EGCJCKEEMHA()
	{
		for (int i = 0; i <= Enum.GetValues(typeof(MNKGAKIAFBH)).Length - 1; i++)
		{
			MNKGAKIAFBH mNKGAKIAFBH = (MNKGAKIAFBH)i;
			if (IMOGPMEDCFM(mNKGAKIAFBH))
			{
				return mNKGAKIAFBH;
			}
		}
		return MNKGAKIAFBH.None;
	}
}
