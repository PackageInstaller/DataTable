using Framework.Helper;
using GameLogic.WorldModule;
using UnityEngine;

public class TutorialDisable : MonoBehaviour
{
	private void Awake()
	{
		if (MonoSingleton<DungeonSwitchMgr>.Valid())
		{
			DungeonContext dungeonContext = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext();
			if (dungeonContext != null && dungeonContext.DungeonGameData != null && dungeonContext.DungeonGameData.subType == 10)
			{
				gameObject.SetActive(value: false);
			}
		}
	}
}
