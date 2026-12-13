using System;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationMainType4HouShanUITask : GDTribulationMainType4UITaskBase
{
	private const string HouShanPrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ShenMoJieQiPrefab_ABS/S5/S5HouShanUIPrefab.prefab";

	public GDTribulationMainType4HouShanUITask(string _1)
		: base(typeof(GDTribulationMainType4HouShanUITask).Name, GDTribulationMainType4SceneType.HouShan, "GDTribulationMainType4HouShanUILayer", "GDTribulationMainType4HouShanSceneLayer", "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ShenMoJieQiPrefab_ABS/S5/S5HouShanUIPrefab.prefab")
	{
	}

	public static GDTribulationMainType4HouShanUITask StartUITask(UIIntent _1, int _1, int _1 = 0, Action<bool> _1 = null, Action _1 = null)
	{
		return GDTribulationMainType4UITaskBase.StartSceneUITask<GDTribulationMainType4HouShanUITask>(_1, _1, _1, _1, _1);
	}
}
