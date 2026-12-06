using System.Collections.Generic;

public class MDMFKPKEGDA
{
	public Dictionary<uint, int> LAMPAGCCGMK = new Dictionary<uint, int>();

	public Dictionary<uint, HashSet<uint>> LDALJJHMALN = new Dictionary<uint, HashSet<uint>>();

	public Dictionary<uint, HashSet<MLNEPHKNBIG>> AFLGNOBHBMA = new Dictionary<uint, HashSet<MLNEPHKNBIG>>();

	public bool AHIKBHGHAMB(PJOLOJOBHBJ NMMILDIJDLE, PJOLOJOBHBJ IIFNEBFEMAN)
	{
		if (IIFNEBFEMAN.IBABPPPKDJB != MLNEPHKNBIG.None)
		{
			return IDNNMOKBEAG(NMMILDIJDLE.LCFFDOIJLOM, IIFNEBFEMAN.IBABPPPKDJB);
		}
		return GABIHPFLPMM(NMMILDIJDLE.LCFFDOIJLOM, IIFNEBFEMAN.LCFFDOIJLOM);
	}

	public MDMFKPKEGDA()
	{
		LKPKEOCIFAI.MIFGFBHKOBM.ForcePreLoadAll();
		foreach (BNJBENDKAPP item2 in LKPKEOCIFAI.MIFGFBHKOBM.GetList())
		{
			uint num = item2.IADJDJMMGHA;
			foreach (uint item3 in item2.CDCOMLMNDMK)
			{
				if (item3 != 0)
				{
					uint key = item3;
					if (!LDALJJHMALN.TryGetValue(key, out var value))
					{
						value = new HashSet<uint>();
						LDALJJHMALN.set_Item(key, value);
					}
					value.Add(num);
				}
			}
			foreach (uint item4 in item2.CIPAJDGOEFF)
			{
				if (item4 != 0)
				{
					MLNEPHKNBIG item = (MLNEPHKNBIG)item4;
					if (!AFLGNOBHBMA.TryGetValue(num, out var value2))
					{
						value2 = new HashSet<MLNEPHKNBIG>();
						AFLGNOBHBMA.set_Item(num, value2);
					}
					value2.Add(item);
				}
			}
		}
	}

	public bool GABIHPFLPMM(uint OPAEAJLBMCJ, uint NHHJEHOJPGK)
	{
		if (LDALJJHMALN.TryGetValue(OPAEAJLBMCJ, out var value))
		{
			return value.Contains(NHHJEHOJPGK);
		}
		return false;
	}

	public bool IDNNMOKBEAG(uint OPAEAJLBMCJ, MLNEPHKNBIG IBABPPPKDJB)
	{
		if (AFLGNOBHBMA.TryGetValue(OPAEAJLBMCJ, out var value))
		{
			return value.Contains(IBABPPPKDJB);
		}
		return false;
	}

	public void IIHOPEBECLA(uint FGGOFDJBDKM)
	{
		LAMPAGCCGMK.Clear();
		NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(FGGOFDJBDKM);
		if (dataById == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, uint> item in dataById.MIKKICOBCNJ)
		{
			LAMPAGCCGMK.set_Item(item.Key, (int)item.Value);
		}
	}
}
