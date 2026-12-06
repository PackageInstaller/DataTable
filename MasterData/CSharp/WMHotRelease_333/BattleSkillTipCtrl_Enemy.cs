using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class BattleSkillTipCtrl_Enemy : BattleSkillTipCtrl
{
	public static BattleSkillTipCtrl_Enemy inst
	{
		[CompilerGenerated]
		get
		{
			return BattleUI.inst.battleSkillTipCtrl_Enemy;
		}
	}

	public static BattleSkillTipCtrl_Enemy Create(Transform ts)
	{
		BattleSkillTipCtrl_Enemy battleSkillTipCtrl_Enemy = LogicUtils.AddChild<BattleSkillTipCtrl_Enemy>(ts, "UIPrefabsInMap/InMap/BattleSkillTip_Enemy.prefab", -1, string.Empty);
		battleSkillTipCtrl_Enemy.Init();
		return battleSkillTipCtrl_Enemy;
	}

	protected override string GetFacePath(BaseUnitCtrl unit)
	{
		return unit.model.selectHeadPath;
	}

	protected override void SetFacePosAndScale(BaseUnitCtrl unit)
	{
		string key = unit.model.cardId + "_" + unit.model.skinId;
		if (LogicCache.DicMonsterCardSkinConfig.ContainsKey(key))
		{
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicMonsterCardSkinConfig.get_Item(key);
			Vector2 vector = LogicUtils.StringToVector2(readOnlyDictionary.get_Item("painting_battle_pos_jl"), ",");
			vector.x *= -1f;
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
