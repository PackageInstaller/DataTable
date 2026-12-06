using System.Collections.Generic;
using UnityEngine;

public class BattleEditLogicEffectSelectCtrl : HotBehaviour
{
	public Transform itemsAnchor;

	public static BattleEditLogicEffectSelectCtrl Create(Transform parent, WMCallBackobject cb)
	{
		BattleEditLogicEffectSelectCtrl battleEditLogicEffectSelectCtrl = LogicUtils.AddChild<BattleEditLogicEffectSelectCtrl>(parent, "UIPrefabsScenes/BattleEditScene/BattleEditLogicEffectSelect", -1, string.Empty);
		battleEditLogicEffectSelectCtrl.Init(cb);
		return battleEditLogicEffectSelectCtrl;
	}

	private void Init(WMCallBackobject cb)
	{
		foreach (KeyValuePair<string, IReadOnlyDictionary<string, string>> item in LogicCache.DicMapGridEffectConfig)
		{
			IReadOnlyDictionary<string, string> value = item.Value;
			if (!NeedHide(value.get_Item("id")))
			{
				BattleEditLogicEffectData itemData = new BattleEditLogicEffectData();
				itemData.id = value.get_Item("id");
				itemData.name = value.get_Item("name");
				itemData.desc = value.get_Item("desc");
				itemData.param = value.get_Item("params_default");
				itemData.comments = value.get_Item("comments");
				BattleEditLogicEffectSelectItemCtrl.Create(itemsAnchor, itemData, (object data) =>
				{
					cb(itemData);
					Hide();
				});
			}
		}
	}

	public static bool NeedHide(string id)
	{
		return id == GridEffect.DX05 || id == GridEffect.DX06 || id == GridEffect.DX07 || id == GridEffect.DX08 || id == GridEffect.DX09 || id == GridEffect.DX10 || id == GridEffect.DX11 || id == GridEffect.DX12 || id == GridEffect.DX13 || id == GridEffect.DX14 || id == GridEffect.DX15 || id == GridEffect.DX16 || id == GridEffect.DX17 || id == GridEffect.DX18 || id == GridEffect.DX19 || id == GridEffect.DX20 || id == GridEffect.DX21 || id == GridEffect.DX22 || id == GridEffect.DX23 || id == "DX24" || id == "DX25" || id == GridEffect.DX28 || id == "DX29" || id == GridEffect.DX31 || id == GridEffect.DX32 || id == GridEffect.DX33 || id == GridEffect.DX39 || id == GridEffect.DX48;
	}

	public void Show()
	{
		gameObject.SetActive(value: true);
	}

	public void Hide()
	{
		gameObject.SetActive(value: false);
	}

	public void OnClickMask()
	{
		Hide();
	}
}
