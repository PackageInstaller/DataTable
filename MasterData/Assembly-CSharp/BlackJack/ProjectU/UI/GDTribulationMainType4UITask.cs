using System;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationMainType4UITask : GDTribulationMainType4UITaskBase
{
	private const string QianShanPrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ShenMoJieQiPrefab_ABS/S5/S5QianShanUIPrefab.prefab";

	public GDTribulationMainType4UITask(string _1)
		: base(typeof(GDTribulationMainType4UITask).Name, GDTribulationMainType4SceneType.QianShan, "GDTribulationMainType4QianShanUILayer", "GDTribulationMainType4QianShanSceneLayer", "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ShenMoJieQiPrefab_ABS/S5/S5QianShanUIPrefab.prefab")
	{
	}

	public static UITaskBase StartUITask(UIIntent _1, int _1, int _1 = 0, Action<bool> _1 = null)
	{
		GDTribulationMainType4SceneType gDTribulationMainType4SceneType = ((_1 > 0) ? GDTribulationMainType4Util.GetOpenSceneType(_1) : GDTribulationMainType4Util.GetDefaultOpenGroundSceneType(_1));
		Debug.Log($"[GDTribulationMainType4UITask] Start route entryId={_1}, levelFromBattle={_1}, sceneType={gDTribulationMainType4SceneType}");
		switch (gDTribulationMainType4SceneType)
		{
		case GDTribulationMainType4SceneType.Boss:
			Debug.Log($"[GDTribulationMainType4UITask] Start boss challenge entryId={_1}, openLevelId={_1}");
			return GDTribulationBossChallengeMainUITask.StartUITask(_1, _1, _1, null, _1);
		case GDTribulationMainType4SceneType.HouShan:
			return GDTribulationMainType4HouShanUITask.StartUITask(_1, _1, _1, _1);
		default:
			return StartQianShanUITask(_1, _1, _1, _1);
		}
	}

	internal static GDTribulationMainType4UITask StartQianShanUITask(UIIntent _1, int _1, int _1 = 0, Action<bool> _1 = null, Action _1 = null)
	{
		return GDTribulationMainType4UITaskBase.StartSceneUITask<GDTribulationMainType4UITask>(_1, _1, _1, _1, _1);
	}
}
