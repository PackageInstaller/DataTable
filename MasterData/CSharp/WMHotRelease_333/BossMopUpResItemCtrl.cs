using UnityEngine;
using UnityEngine.UI;

public class BossMopUpResItemCtrl : HotBehaviour
{
	public RawImage ScoreLevelImg;

	public Text ScoreNum;

	public static BossMopUpResItemCtrl Show(Transform parentTran)
	{
		return LogicUtils.AddGameObjectChild(parentTran, "ScenePrefabs/BossChallenge/BossMopUpResItem", -1, string.Empty).GetHotComponent<BossMopUpResItemCtrl>();
	}

	public void Init(MapRecord mapRecored)
	{
		ScoreNum.text = mapRecored.bossHighestScore.ToString();
		int bossLevel = int.Parse(LogicCache.DicBossMapsConfig.get_Item(mapRecored.MapId).get_Item("boss_level"));
		int bossId = int.Parse(LogicCache.DicBossMapsConfig.get_Item(mapRecored.MapId).get_Item("boss_id"));
		WMResourcesHelper.LoadTextureToRawImage(ScoreLevelImg, BossMapInfoPanelCtrl.FindBossScoreLevelPath(bossId, bossLevel, mapRecored.bossHighestScore), (Texture tex) =>
		{
			ScoreLevelImg.SetNativeSize();
		});
	}
}
