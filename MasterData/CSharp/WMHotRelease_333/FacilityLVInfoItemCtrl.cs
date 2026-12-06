using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FacilityLVInfoItemCtrl : HotBehaviour
{
	public Text Lv;

	public Text Effect1;

	public Text EffectValue1;

	public Text Effect2;

	public Text EffectValue2;

	public static FacilityLVInfoItemCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Infrastructure/FacilityLVInfoItem.prefab", -1, string.Empty).GetHotComponent<FacilityLVInfoItemCtrl>();
	}

	public void Show(IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> config, int lv, PlatformType type)
	{
		if (lv == config.Count)
		{
			Lv.text = HotBehaviour.LANG("1648");
		}
		else
		{
			Lv.text = string.Format(HotBehaviour.LANG("1639"), lv.ToString("00"));
		}
		string key = (int)type + "_" + lv;
		IReadOnlyDictionary<string, string> readOnlyDictionary = config.get_Item(key);
		Effect1.text = InfrastructController.Inst.platformEffect1.get_Item(type);
		Effect2.text = InfrastructController.Inst.platformEffect2.get_Item(type);
		switch (type)
		{
		case PlatformType.Mining:
			EffectValue1.text = string.Format(HotBehaviour.LANG("1090"), readOnlyDictionary.get_Item("production"), readOnlyDictionary.get_Item("product_time"));
			EffectValue2.text = string.Format(HotBehaviour.LANG("1091"), readOnlyDictionary.get_Item("cost_power"));
			break;
		case PlatformType.Power:
			EffectValue1.text = readOnlyDictionary.get_Item("max_power");
			EffectValue2.text = string.Format(HotBehaviour.LANG("1086"), readOnlyDictionary.get_Item("add_power"), 1);
			break;
		case PlatformType.Dormitory:
			EffectValue1.text = string.Format(HotBehaviour.LANG("1098"), readOnlyDictionary.get_Item("recover_time"));
			EffectValue2.text = string.Format(HotBehaviour.LANG("1099"), readOnlyDictionary.get_Item("card_postion"));
			break;
		case PlatformType.Refinery:
			EffectValue1.text = string.Format(HotBehaviour.LANG("1103"), readOnlyDictionary.get_Item("max_refinery_count"));
			EffectValue2.text = string.Empty;
			break;
		case PlatformType.Transport:
			EffectValue1.text = string.Format(HotBehaviour.LANG("1103"), readOnlyDictionary.get_Item("max_oil_count"));
			EffectValue2.text = string.Format(HotBehaviour.LANG("1103"), readOnlyDictionary.get_Item("max_route"));
			break;
		}
		EffectValue2.rectTransform.sizeDelta = new Vector2(EffectValue2.preferredWidth + 1f, EffectValue2.rectTransform.sizeDelta.y);
		EffectValue2.transform.GetChild(0).gameObject.SetActive(type == PlatformType.Power);
	}
}
