using UnityEngine;
using UnityEngine.UI;

public class DrawCardSkillItemCtrl : HotBehaviour
{
	public RawImage SkillIcon;

	public Text SkillName;

	public Image SkilTypeImg;

	public Text SkillType;

	public Text SkillDesc;

	public Text Type;

	public Text Cd;

	public Text Rang;

	public Text Aim;

	public RectTransform ItemRect;

	public static DrawCardSkillItemCtrl Show(GameObject parent, SkillInfo skillInfo, SkillMode skillMode, int index = 0)
	{
		DrawCardSkillItemCtrl hotComponent = LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/DrawCard/DrawCardSkillItem", -1, string.Empty).GetHotComponent<DrawCardSkillItemCtrl>();
		hotComponent.Init(skillInfo, skillMode, index);
		return hotComponent;
	}

	private void Init(SkillInfo skillInfo, SkillMode skillMode, int index = 0)
	{
		if (!string.IsNullOrEmpty(skillInfo.skBase.sIcon))
		{
			WMResourcesHelper.LoadTextureToRawImage(SkillIcon, "Textures/SkillIcons/" + skillInfo.skBase.sIcon, (Texture tex) =>
			{
				SkillIcon.SetNativeSize();
			});
		}
		SkillName.text = skillInfo.skBase.Name;
		RefreshSkillInfo(skillInfo);
		SkillDesc.text = skillInfo.skBase.Desc;
		if (skillMode == SkillMode.Active && index == 1)
		{
			WMResourcesHelper.LoadSpriteToImage(SkilTypeImg, "ProbabilityExplainDialog", "ui-ckzt-xx-bs-1");
			SkilTypeImg.SetNativeSize();
			SkillType.text = HotBehaviour.LANG("1066");
		}
		else if (skillMode == SkillMode.Active && index == 2)
		{
			WMResourcesHelper.LoadSpriteToImage(SkilTypeImg, "ProbabilityExplainDialog", "ui-ckzt-xx-bs-2");
			SkilTypeImg.SetNativeSize();
			SkillType.text = HotBehaviour.LANG("1067");
		}
		else if (skillMode == SkillMode.Command)
		{
			WMResourcesHelper.LoadSpriteToImage(SkilTypeImg, "ProbabilityExplainDialog", "ui-ckzt-xx-bs-3");
			SkilTypeImg.SetNativeSize();
			SkillType.text = HotBehaviour.LANG("1068");
		}
		SetContentSize();
	}

	private void RefreshSkillInfo(SkillInfo skillInfo)
	{
		Type.text = EnumToStr.GetSkillTypeStr(skillInfo.skBase.SkillType);
		if ((skillInfo.skBase.CDType == SkillCDType.Charge || skillInfo.skBase.CDType == SkillCDType.Charge2) && skillInfo.skBase.MaxPower > 0)
		{
			Cd.text = skillInfo.skBase.MaxPower + HotBehaviour.LANG("787");
		}
		else if (skillInfo.skBase.CDType == SkillCDType.CD && skillInfo.skBase.MaxCD > 0)
		{
			Cd.text = skillInfo.skBase.MaxCD + HotBehaviour.LANG("3");
		}
		else
		{
			Cd.text = "--";
		}
		Rang.text = skillInfo.skBase.SkillRangeDesc;
		Aim.text = EnumToStr.GetSkillRangeTypeStr(skillInfo.skBase.SkillRangeType);
		Type.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(Type.text));
		Cd.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(Cd.text));
		Rang.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(Rang.text));
		Aim.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(Aim.text));
	}

	private void SetContentSize()
	{
		SkillDesc.rectTransform.sizeDelta = new Vector2(SkillDesc.rectTransform.sizeDelta.x, SkillDesc.preferredHeight + 1f);
		ItemRect.sizeDelta = new Vector2(ItemRect.sizeDelta.x, 180f + SkillDesc.rectTransform.sizeDelta.y);
	}
}
