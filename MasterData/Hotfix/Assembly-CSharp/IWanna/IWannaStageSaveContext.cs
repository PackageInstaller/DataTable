using System;
using System.Collections.Generic;
using UnityEngine.Rendering;

namespace IWanna;

[Serializable]
public class IWannaStageSaveContext
{
	public SerializedDictionary<int, bool> GoldStatus = new SerializedDictionary<int, bool>();

	public HHFOGDNHMEF StageStatus = HHFOGDNHMEF.NotEnter;

	private bool CoinDirty = true;

	private int totalCoin;

	public bool IsEntered => StageStatus == HHFOGDNHMEF.Entered;

	public int CollectCoin
	{
		get
		{
			if (CoinDirty)
			{
				int num = 0;
				foreach (KeyValuePair<int, bool> item in GoldStatus)
				{
					if (item.Value)
					{
						num++;
					}
				}
				CoinDirty = false;
				totalCoin = num;
			}
			return totalCoin;
		}
	}

	public void JGLPIIAEPEA(int MGHIEECMJPG)
	{
		((Dictionary<int, bool>)GoldStatus).set_Item(MGHIEECMJPG, true);
		CoinDirty = true;
	}

	public void GDFIIIIBNKO()
	{
		StageStatus = HHFOGDNHMEF.Entered;
	}

	public void NHLLGNICDAD(int MGHIEECMJPG)
	{
		if (!GoldStatus.ContainsKey(MGHIEECMJPG))
		{
			GoldStatus.Add(MGHIEECMJPG, value: false);
		}
	}

	public bool DPCOKIELILJ(int MGHIEECMJPG)
	{
		if (GoldStatus.ContainsKey(MGHIEECMJPG))
		{
			return false;
		}
		return ((Dictionary<int, bool>)GoldStatus).get_Item(MGHIEECMJPG);
	}

	public bool OHMKHEEMAGD(int MGHIEECMJPG)
	{
		if (StageStatus == HHFOGDNHMEF.NotEnter)
		{
			return true;
		}
		if (GoldStatus.TryGetValue(MGHIEECMJPG, out var value))
		{
			return !value;
		}
		return true;
	}
}
