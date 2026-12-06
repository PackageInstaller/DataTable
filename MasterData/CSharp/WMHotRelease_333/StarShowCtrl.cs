using UnityEngine;

public class StarShowCtrl : HotBehaviour
{
	public GameObject[] Star;

	private int _starNumber;

	public static StarShowCtrl Show(int starNumber)
	{
		StarShowCtrl starShowCtrl = LogicUtils.AddChild<StarShowCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/CardFile/StarShowCtrl", -1, string.Empty);
		starShowCtrl.Init(starNumber);
		return starShowCtrl;
	}

	public void Init(int starNumber)
	{
		_starNumber = starNumber;
		for (int num = 4; num >= 0; num--)
		{
			if (num >= 5 - starNumber)
			{
				Star[num].SetActive(value: true);
			}
			else
			{
				Star[num].SetActive(value: false);
			}
		}
	}
}
