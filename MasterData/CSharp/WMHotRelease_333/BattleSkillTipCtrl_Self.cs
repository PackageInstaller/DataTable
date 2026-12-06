using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class BattleSkillTipCtrl_Self : BattleSkillTipCtrl
{
	public static BattleSkillTipCtrl_Self inst
	{
		[CompilerGenerated]
		get
		{
			return BattleUI.inst.battleSkillTipCtrl_Self;
		}
	}

	public static BattleSkillTipCtrl_Self Create(Transform ts)
	{
		BattleSkillTipCtrl_Self battleSkillTipCtrl_Self = LogicUtils.AddChild<BattleSkillTipCtrl_Self>(ts, "UIPrefabsInMap/InMap/BattleSkillTip_Self.prefab", -1, string.Empty);
		battleSkillTipCtrl_Self.Init();
		return battleSkillTipCtrl_Self;
	}

	protected override string GetFacePath(BaseUnitCtrl unit)
	{
		return unit.model.selectHeadPath;
	}

	protected override void SetFacePosAndScale(BaseUnitCtrl unit)
	{
		string key = unit.model.cardId + "_" + unit.model.skinId;
		if (LogicCache.DicCardSkinConfig.ContainsKey(key))
		{
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardSkinConfig.get_Item(key);
			Vector2 vector = LogicUtils.StringToVector2(readOnlyDictionary.get_Item("painting_battle_pos_jl"), ",");
			Vector2 vector2 = LogicUtils.StringToVector2(readOnlyDictionary.get_Item("painting_battle_scale_jl"), ",");
			face.rectTransform.anchoredPosition3D = vector;
			face.rectTransform.localScale = new Vector3(vector2.x, vector2.y, 1f);
		}
	}

	protected override void Show()
	{
		gameObject.SetActive(value: false);
		gameObject.SetActive(value: true);
	}

	protected override void Hide()
	{
	}
}
