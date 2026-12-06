using System.Collections.Generic;
using UnityEngine;

namespace GF2.UI;

public class IdToIndexMapper : MonoBehaviour, GAJDDNJEECG
{
	private readonly Dictionary<uint, (int, GameObject)> JLLDKGBOABK = new Dictionary<uint, (int, GameObject)>();

	public GameObject PCCLKMAPDHD(uint IHCHOJFOAAJ)
	{
		foreach (KeyValuePair<uint, (int, GameObject)> item in JLLDKGBOABK)
		{
			if (item.Key == IHCHOJFOAAJ)
			{
				return item.Value.Item2;
			}
		}
		return null;
	}

	public void FKFAJOLPNKL(uint IHCHOJFOAAJ, int AFMCOOBGFCL, GameObject DCCDFAPMDGF)
	{
		JLLDKGBOABK.set_Item(IHCHOJFOAAJ, (AFMCOOBGFCL, DCCDFAPMDGF));
	}

	public int KJKOMEADLKD(uint IHCHOJFOAAJ)
	{
		if (!JLLDKGBOABK.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return -1;
		}
		return value.Item1;
	}
}
