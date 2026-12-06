using UnityEngine;
using UnityEngine.UI;

public class BossChanllengeScorePanelCtrl : HotBehaviour
{
	public RawImage ScoreLevelImg;

	public Text ScoreNum;

	public static BossChanllengeScorePanelCtrl Show(Transform parentTran)
	{
		return LogicUtils.AddGameObjectChild(parentTran, "ScenePrefabs/BossChallenge/BossChanllengeScorePanel", -1, string.Empty).GetHotComponent<BossChanllengeScorePanelCtrl>();
	}

	public void RefreshPanel(int scoreNum)
	{
		ScoreNum.text = scoreNum.ToString();
		int bossLevel = int.Parse(LogicCache.DicBossMapsConfig.get_Item(MapCtrl.inst.mapData.id).get_Item("boss_level"));
		int bossId = int.Parse(LogicCache.DicBossMapsConfig.get_Item(MapCtrl.inst.mapData.id).get_Item("boss_id"));
		WMResourcesHelper.LoadTextureToRawImage(ScoreLevelImg, BossMapInfoPanelCtrl.FindBossScoreLevelPath(bossId, bossLevel, scoreNum), (Texture tex) =>
		{
			ScoreLevelImg.SetNativeSize();
		});
	}
}
