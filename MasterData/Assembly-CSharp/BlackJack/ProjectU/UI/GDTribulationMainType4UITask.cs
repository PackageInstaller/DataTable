using System;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationMainType4UITask : GDTribulationMainType4UITaskBase
{
	private const string QianShanPrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ShenMoJieQiPrefab_ABS/S5/S5QianShanUIPrefab.prefab";

	public GDTribulationMainType4UITask(string p1)
		: base(typeof(GDTribulationMainType4UITask).Name, GDTribulationMainType4SceneType.QianShan, "GDTribulationMainType4QianShanUILayer", "GDTribulationMainType4QianShanSceneLayer", "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ShenMoJieQiPrefab_ABS/S5/S5QianShanUIPrefab.prefab")
	{
	}

	public static UITaskBase StartUITask(UIIntent p1, int p2, int p3 = 0, Action<bool> p4 = null)
	{
		GDTribulationMainType4SceneType gDTribulationMainType4SceneType = ((p3 > 0) ? GDTribulationMainType4Util.GetOpenSceneType(p3) : GDTribulationMainType4Util.GetDefaultOpenGroundSceneType(p2));
		Debug.Log($"[GDTribulationMainType4UITask] Start route entryId={p2}, levelFromBattle={p3}, sceneType={gDTribulationMainType4SceneType}");
		switch (gDTribulationMainType4SceneType)
		{
		case GDTribulationMainType4SceneType.Boss:
			Debug.Log($"[GDTribulationMainType4UITask] Start boss challenge entryId={p2}, openLevelId={p3}");
			return GDTribulationBossChallengeMainUITask.StartUITask(p1, p2, p3, null, p4);
		case GDTribulationMainType4SceneType.HouShan:
			return GDTribulationMainType4HouShanUITask.StartUITask(p1, p2, p3, p4);
		default:
			return StartQianShanUITask(p1, p2, p3, p4);
		}
	}

	internal static GDTribulationMainType4UITask StartQianShanUITask(UIIntent p1, int p2, int p3 = 0, Action<bool> p4 = null, Action p5 = null)
	{
		return GDTribulationMainType4UITaskBase.StartSceneUITask<GDTribulationMainType4UITask>(p1, p2, p3, p4, p5);
	}
}
