using System;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationMainType4HouShanUITask : GDTribulationMainType4UITaskBase
{
	private const string HouShanPrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ShenMoJieQiPrefab_ABS/S5/S5HouShanUIPrefab.prefab";

	public GDTribulationMainType4HouShanUITask(string p1)
		: base(typeof(GDTribulationMainType4HouShanUITask).Name, GDTribulationMainType4SceneType.HouShan, "GDTribulationMainType4HouShanUILayer", "GDTribulationMainType4HouShanSceneLayer", "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ShenMoJieQiPrefab_ABS/S5/S5HouShanUIPrefab.prefab")
	{
	}

	public static GDTribulationMainType4HouShanUITask StartUITask(UIIntent p1, int p2, int p3 = 0, Action<bool> p4 = null, Action p5 = null)
	{
		return GDTribulationMainType4UITaskBase.StartSceneUITask<GDTribulationMainType4HouShanUITask>(p1, p2, p3, p4, p5);
	}
}
