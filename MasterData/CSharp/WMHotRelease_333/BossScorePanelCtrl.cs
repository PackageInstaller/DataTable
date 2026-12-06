using UnityEngine;
using UnityEngine.UI;

public class BossScorePanelCtrl : HotBehaviour
{
	public RawImage ThisScoreLevel;

	public RawImage HisScoreLevel;

	public Text ThisScoreNum;

	public Text HisScoreNum;

	public static BossScorePanelCtrl Show(Transform parentTran, MapData mapData)
	{
		BossScorePanelCtrl hotComponent = LogicUtils.AddGameObjectChild(parentTran, "ScenePrefabs/BossChallenge/BossScorePanel", -1, string.Empty).GetHotComponent<BossScorePanelCtrl>();
		hotComponent.Init(mapData);
		return hotComponent;
	}

	public void Init(MapData mapData)
	{
		int thisTimeScore = MapData.thisTimeScore;
		MapData.thisTimeScore = 0;
		ThisScoreNum.text = thisTimeScore.ToString();
		int bossLevel = int.Parse(LogicCache.DicBossMapsConfig.get_Item(mapData.id).get_Item("boss_level"));
		int bossId = int.Parse(LogicCache.DicBossMapsConfig.get_Item(mapData.id).get_Item("boss_id"));
		WMResourcesHelper.LoadTextureToRawImage(ThisScoreLevel, BossMapInfoPanelCtrl.FindBossScoreLevelPath(bossId, bossLevel, thisTimeScore), (Texture tex) =>
		{
			ThisScoreLevel.SetNativeSize();
		});
		int bossScore = ((thisTimeScore <= mapData.bossHighestScore) ? mapData.bossHighestScore : thisTimeScore);
		HisScoreNum.text = bossScore.ToString();
		WMResourcesHelper.LoadTextureToRawImage(HisScoreLevel, BossMapInfoPanelCtrl.FindBossScoreLevelPath(bossId, bossLevel, bossScore), (Texture tex) =>
		{
			HisScoreLevel.SetNativeSize();
		});
	}
}
