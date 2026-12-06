using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class IHPOELOKAIG : Singleton<IHPOELOKAIG>
{
	private Dictionary<long, GameObject> CPEBPFKGNOK = new Dictionary<long, GameObject>();

	public GameObject OJECLDLAGMB(long IHCHOJFOAAJ)
	{
		if (!CPEBPFKGNOK.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return null;
		}
		return value;
	}

	public void AGAHGNCMFJF(long IHCHOJFOAAJ, GameObject LJIILFNMDJA)
	{
		CPEBPFKGNOK.set_Item(IHCHOJFOAAJ, LJIILFNMDJA);
	}
}
