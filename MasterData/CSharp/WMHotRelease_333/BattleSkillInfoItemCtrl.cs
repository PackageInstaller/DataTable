using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BattleSkillInfoItemCtrl : HotBehaviour
{
	public RawImage SkillIcon;

	public Text Lv;

	public Text Name;

	public Text Type;

	public Text CD;

	public Text Range;

	public Text Grids;

	public Text Desc;

	public TextLink LinkSet;

	private float length = 110f;

	private SkillInfo _skillInfo;

	public static BattleSkillInfoItemCtrl Show(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Battle/BattleCardInfo/BattleSkillInfoItem", -1, string.Empty).GetHotComponent<BattleSkillInfoItemCtrl>();
	}

	public void Init(SkillMode skillMode, SkillInfo skillInfo, string iconName)
	{
		WMResourcesHelper.LoadTextureToRawImage(SkillIcon, "Textures/SkillIcons/" + iconName, (Texture tex) =>
		{
			SkillIcon.SetNativeSize();
		});
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicCardSkillLevelName = LogicCache.DicCardSkillLevelName;
		if (skillMode == SkillMode.Command)
		{
			Lv.text = HotBehaviour.LANG("1648");
		}
		else
		{
			Lv.text = dicCardSkillLevelName.get_Item(skillInfo.Lv).get_Item("new_name");
		}
		_skillInfo = skillInfo;
		Name.text = skillInfo.skBase.Name;
		Type.text = EnumToStr.GetSkillTypeStr(skillInfo.skBase.SkillType);
		if ((skillInfo.skBase.CDType == SkillCDType.Charge || skillInfo.skBase.CDType == SkillCDType.Charge2) && skillInfo.skBase.MaxPower > 0)
		{
			CD.text = skillInfo.skBase.MaxPower + HotBehaviour.LANG("787");
		}
		else if (skillInfo.skBase.CDType == SkillCDType.CD && skillInfo.skBase.MaxCD > 0)
		{
			CD.text = skillInfo.skBase.MaxCD + HotBehaviour.LANG("3");
		}
		else
		{
			CD.text = "--";
		}
		Range.text = skillInfo.skBase.SkillRangeDesc;
		Grids.text = skillInfo.skBase.SkillFieldDesc;
		Type.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(Type.text));
		CD.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(CD.text));
		Range.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(Range.text));
		Grids.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(Grids.text));
		Desc.text = skillInfo.skBase.Desc;
		FontAreaChanges(Desc);
		LinkSet.Set_TextLinkFuncCB((string buffIndex) =>
		{
		});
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
		if (text.preferredHeight + length < size.y)
		{
			component.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size.y);
		}
		else
		{
			component.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, text.preferredHeight + length);
		}
	}

	public float GetHight()
	{
		RectTransform component = gameObject.GetComponent<RectTransform>();
		return component.sizeDelta.y;
	}
}
