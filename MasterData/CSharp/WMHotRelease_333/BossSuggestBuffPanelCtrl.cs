using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BossSuggestBuffPanelCtrl : HotBehaviour
{
	public static BossSuggestBuffPanelCtrl Show(Transform parentTran, MapData mapData)
	{
		BossSuggestBuffPanelCtrl hotComponent = LogicUtils.AddGameObjectChild(parentTran, "ScenePrefabs/BossChallenge/BossSuggestBuffPanel", -1, string.Empty).GetHotComponent<BossSuggestBuffPanelCtrl>();
		hotComponent.Init(mapData);
		return hotComponent;
	}

	public void Init(MapData mapData)
	{
		Text component = base.gameObject.FindChild("BossSuggestType/TypeBase/TypeText").GetComponent<Text>();
		component.text = ((mapData.battleMode != BattleMode.BossChanllgen) ? HotBehaviour.LANG("2034") : HotBehaviour.LANG("1942"));
		Transform parent = base.gameObject.FindChild("BossSuggestType/TypeGroup").transform;
		Text component2 = base.gameObject.FindChild("BuffDesc/Desc").GetComponent<Text>();
		string[] thisWeekSuggestSoldierType = BossMapItemCtrl.GetThisWeekSuggestSoldierType(mapData.bossId, mapData.bossShowCount);
		string[] array = thisWeekSuggestSoldierType;
		foreach (string text in array)
		{
			GameObject gameObject = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/BossChallenge/SoldierTypeItem.prefab", -1, string.Empty);
			WMResourcesHelper.LoadSpriteToImage(gameObject.GetComponent<Image>(), "SoldierType", "soldier_type_v5_" + text);
			gameObject.FindChild("TypeName").SetActive(value: false);
		}
		IReadOnlyDictionary<string, string> thisWeekBossAddBuff = BossMapItemCtrl.GetThisWeekBossAddBuff(mapData.id, mapData.bossShowCount);
		if (thisWeekBossAddBuff.Count != 0)
		{
			base.gameObject.FindChild("BuffDesc/TitleBase").SetActive(value: true);
			component2.text = thisWeekBossAddBuff.get_Item("desc");
		}
		else
		{
			base.gameObject.FindChild("BuffDesc/TitleBase").SetActive(value: false);
		}
	}
}
