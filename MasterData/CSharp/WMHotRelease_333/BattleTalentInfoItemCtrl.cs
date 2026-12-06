using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BattleTalentInfoItemCtrl : HotBehaviour
{
	public Text Lv;

	public Text Name;

	public Text Desc;

	public static BattleTalentInfoItemCtrl Show(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Battle/BattleCardInfo/BattleTalentInfoItem", -1, string.Empty).GetHotComponent<BattleTalentInfoItemCtrl>();
	}

	public void Init(SkillInfo skillInfo)
	{
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicCardSkillLevelName = LogicCache.DicCardSkillLevelName;
		Lv.text = dicCardSkillLevelName.get_Item(skillInfo.Lv).get_Item("new_name");
		Name.text = skillInfo.skBase.Name;
		Desc.text = skillInfo.skBase.Desc;
		FontAreaChanges(Desc);
	}

	private void FontAreaChanges(Text text)
	{
		RectTransform component = text.GetComponent<RectTransform>();
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, component.rect.size.x);
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, text.preferredHeight);
		FatherAreaChanges(text);
	}

	private void FatherAreaChanges(Text text)
	{
		RectTransform component = gameObject.GetComponent<RectTransform>();
		Vector2 size = component.rect.size;
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size.x);
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, text.preferredHeight + size.y * 0.5f);
	}

	public float GetHight()
	{
		RectTransform component = gameObject.GetComponent<RectTransform>();
		return component.sizeDelta.y;
	}
}
