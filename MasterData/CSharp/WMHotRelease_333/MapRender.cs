using UnityEngine.Rendering.PostProcessing;

public class MapRender
{
	public static void LoadRender(string artId, string sceneName, bool useIndependentScene)
	{
		SceneHelper.ActiveScene(sceneName);
		QualityLevel curQualityLevel = HotQualitySetting.CurQualityLevel;
		ProcessQuality(curQualityLevel);
	}

	public static void ProcessQuality(QualityLevel ql)
	{
		if (BaseBattleScene.inst != null)
		{
			if (MapCtrl.inst.effectGO != null)
			{
				MapCtrl.inst.effectGO.SetActive(ql != QualityLevel.Low);
			}
			if (ql == QualityLevel.Low && !MapCtrl.inst.OpenFOW)
			{
				GameCamera.inst.DisableDepth();
			}
			else
			{
				GameCamera.inst.EnableDepth();
			}
			if (MapCtrl.inst.oceanQualitySetting != null)
			{
				for (int i = 0; i < MapCtrl.inst.oceanQualitySetting.Length; i++)
				{
					MapCtrl.inst.oceanQualitySetting[i].SetUpQualityMode(ql);
				}
			}
			if (BaseBattleScene.inst.qualityChecks != null)
			{
				for (int j = 0; j < BaseBattleScene.inst.qualityChecks.Length; j++)
				{
					BaseBattleScene.inst.qualityChecks[j].Check(ql);
				}
			}
			BaseBattleScene.inst.BlurUI.SetActive(ql == QualityLevel.High);
		}
		UIRootCtrl.inst.unitCamera.GetComponent<PostProcessLayer>().enabled = ql == QualityLevel.High;
	}
}
