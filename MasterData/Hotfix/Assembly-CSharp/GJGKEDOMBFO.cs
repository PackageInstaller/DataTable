using System.Collections.Generic;

public class GJGKEDOMBFO
{
	private Dictionary<PIMILFHPNJI, uint> KEDCEIMKFDH = new Dictionary<PIMILFHPNJI, uint>();

	private Dictionary<PIMILFHPNJI, List<uint>> IDFGCBBDHDK = new Dictionary<PIMILFHPNJI, List<uint>>();

	private Dictionary<uint, uint> LBHPKLDHNFC = new Dictionary<uint, uint>();

	private List<uint> CBPLDAHEOPI = new List<uint>();

	public void BDMLJHHMJKM(PIMILFHPNJI MNLEAGCOEAI, uint PAPJDGEPNMB, uint CGGKBCLLMFM, bool GKAGPDMMCAO, uint OFEAMDIDEMG, bool PHDMNBCBADP)
	{
		if (PAPJDGEPNMB != 1)
		{
			DMAIBPDOCDD.NBAOPNIFJJL.CAICMOOJMJJ(CGGKBCLLMFM, PHDMNBCBADP);
			return;
		}
		if (LBHPKLDHNFC.ContainsKey(CGGKBCLLMFM))
		{
			LBHPKLDHNFC.set_Item(CGGKBCLLMFM, OFEAMDIDEMG);
		}
		else
		{
			LBHPKLDHNFC.Add(CGGKBCLLMFM, OFEAMDIDEMG);
		}
		bool flag = false;
		uint num = 0u;
		uint num2 = 0u;
		if (GKAGPDMMCAO)
		{
			if (KEDCEIMKFDH.TryGetValue(MNLEAGCOEAI, out var value))
			{
				if (value != 0 && DMAIBPDOCDD.NBAOPNIFJJL.ACHDKOKGCJG(value))
				{
					flag = true;
					if (OFEAMDIDEMG >= LBHPKLDHNFC.get_Item(value))
					{
						num = CGGKBCLLMFM;
						num2 = value;
					}
					else
					{
						num = value;
						num2 = CGGKBCLLMFM;
					}
				}
				else
				{
					num = CGGKBCLLMFM;
					num2 = value;
				}
			}
			else
			{
				num = CGGKBCLLMFM;
			}
		}
		else
		{
			num = CGGKBCLLMFM;
		}
		if (GKAGPDMMCAO)
		{
			if (flag)
			{
				List<uint> value2 = null;
				if (!IDFGCBBDHDK.TryGetValue(MNLEAGCOEAI, out value2))
				{
					value2 = new List<uint>();
					IDFGCBBDHDK.set_Item(MNLEAGCOEAI, value2);
				}
				if (num2 != 0)
				{
					value2.Add(num2);
				}
				KEDCEIMKFDH.set_Item(MNLEAGCOEAI, num);
			}
			else
			{
				KEDCEIMKFDH.set_Item(MNLEAGCOEAI, num);
			}
		}
		else
		{
			CBPLDAHEOPI.Add(CGGKBCLLMFM);
		}
		if (num2 != 0)
		{
			DMAIBPDOCDD.NBAOPNIFJJL.CAICMOOJMJJ(num2, ECACABAAFDJ: false);
		}
		if (num != 0)
		{
			DMAIBPDOCDD.NBAOPNIFJJL.CAICMOOJMJJ(num, PHDMNBCBADP);
		}
	}

	public void FCHGPGONDMM(bool MDILLKKOJDO)
	{
		foreach (uint value in KEDCEIMKFDH.Values)
		{
			if (value != 0)
			{
				DMAIBPDOCDD.NBAOPNIFJJL.CAICMOOJMJJ(value, MDILLKKOJDO);
			}
		}
		foreach (uint item in CBPLDAHEOPI)
		{
			if (item != 0)
			{
				DMAIBPDOCDD.NBAOPNIFJJL.CAICMOOJMJJ(item, MDILLKKOJDO);
			}
		}
	}

	public void KCDONHEFHDP(PIMILFHPNJI MNLEAGCOEAI, uint CGGKBCLLMFM, bool PHDMNBCBADP)
	{
		List<uint> value3;
		if (KEDCEIMKFDH.TryGetValue(MNLEAGCOEAI, out var value) && value == CGGKBCLLMFM)
		{
			uint num = 0u;
			if (IDFGCBBDHDK.TryGetValue(MNLEAGCOEAI, out var value2) && value2.Count > 0)
			{
				num = MCBNDLDDAKF(value2);
				if (PHDMNBCBADP)
				{
					DMAIBPDOCDD.NBAOPNIFJJL.CAICMOOJMJJ(num, PHDMNBCBADP);
				}
				value2.Remove(num);
			}
			KEDCEIMKFDH.set_Item(MNLEAGCOEAI, num);
		}
		else if (IDFGCBBDHDK.TryGetValue(MNLEAGCOEAI, out value3) && value3.Contains(CGGKBCLLMFM))
		{
			value3.Remove(CGGKBCLLMFM);
		}
		else if (CBPLDAHEOPI.Contains(CGGKBCLLMFM))
		{
			CBPLDAHEOPI.Remove(CGGKBCLLMFM);
		}
		if (LBHPKLDHNFC.ContainsKey(CGGKBCLLMFM))
		{
			LBHPKLDHNFC.Remove(CGGKBCLLMFM);
		}
	}

	private uint MCBNDLDDAKF(List<uint> KODBOHLGAKK)
	{
		uint result = 0u;
		uint num = 0u;
		foreach (uint item in KODBOHLGAKK)
		{
			if (LBHPKLDHNFC.TryGetValue(item, out var value) && value >= num)
			{
				num = value;
				result = item;
			}
		}
		return result;
	}
}
