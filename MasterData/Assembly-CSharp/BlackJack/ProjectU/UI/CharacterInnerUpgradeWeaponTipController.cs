using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CharacterInnerUpgradeWeaponTipController : UIControllerBase
{
	private ENInnerPipeLineMaskType m_TipType;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController StateCtrl;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController FunCtrl;

	[AutoBind("./Detail/ClaimText1", AutoBindAttribute.InitState.NotInit, false)]
	private Text ClaimText1;

	[AutoBind("./Detail/ClaimText1/ClaimText2", AutoBindAttribute.InitState.NotInit, false)]
	private Text ClaimText2;

	[AutoBind("./Detail/SkillInfoSimple/DescScrollView/Viewport/DescGroup", AutoBindAttribute.InitState.NotInit, false)]
	private RectTransform BuffInfoTextParent;

	[AutoBind("./Detail/SkillInfoSimple/DescScrollView/Viewport/DescGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	private Text BuffInfoDescText;

	[AutoBind("./Detail/PassiveInfo", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject PassiveInfo;

	[AutoBind("./Detail/PassiveInfo/InfoText1", AutoBindAttribute.InitState.NotInit, false)]
	private Text PassiveInfoText;

	[AutoBind("./Detail/PropertyInfo/PropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject PropertyGroup;

	[AutoBind("./Detail/SkillInfo/CostGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject CostGroup;

	[AutoBind("./Detail/SkillInfo/DescScrollView/Viewport/DescGroup", AutoBindAttribute.InitState.NotInit, false)]
	private RectTransform SkillDescParent;

	[AutoBind("./Detail/SkillInfo/DescScrollView/Viewport/DescGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	private Text SkillDesc;

	[AutoBind("./Detail/NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text NameText;

	[AutoBind("./Detail/SkillInfo/InfoGroup/ClamDown/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	private Text CDText;

	[AutoBind("./Detail/SkillInfo/InfoGroup/Type/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	private Text TypeText;

	[AutoBind("./Detail/SkillInfo/InfoGroup/Range/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	private Text SelectRangeText;

	[AutoBind("./Detail/SkillInfo/InfoGroup/Scope/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	private Text RangeText;

	private event Action OnTipPanelClose;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		transform.Find("BackButtonImage").GetComponent<Button>().onClick.AddListener(() =>
		{
			StateCtrl.SetToUIStateExtra("Close");
			if (OnTipPanelClose != null)
			{
				OnTipPanelClose();
			}
		});
		UnderscoreLinkText component = SkillDesc.GetComponent<UnderscoreLinkText>();
		if (null != component)
		{
			component.OnLinkClick.AddListener(OnContentLinkTextClick);
		}
	}

	public void UpdateView(ENInnerPipeLineMaskType p1, object p2, int p3, Action p4 = null)
	{
		OnTipPanelClose = p4;
		m_TipType = p1;
		if (p2 != null)
		{
			string p5 = string.Empty;
			ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo = ((p1 == ENInnerPipeLineMaskType.ShowTipInnerInfo) ? (p2 as ConfigDataInnerPowerUnitInfo) : null);
			InnerPowerSkillInfo innerPowerSkillInfo = ((p1 == ENInnerPipeLineMaskType.ShowTipDSkill) ? (p2 as InnerPowerSkillInfo) : null);
			InnerPowerUnitTypeWrap innerPowerUnitTypeWrap = ((p1 == ENInnerPipeLineMaskType.ShowTipDSkill) ? InnerPowerUnitTypeWrap.DSKILL : CharacterInnerUIUtil.GetInnerTypeWrap(p3, configDataInnerPowerUnitInfo));
			switch (innerPowerUnitTypeWrap)
			{
			case InnerPowerUnitTypeWrap.Buff:
				p5 = "AbilitySimple";
				CharacterUtil.ShowPropertyGroup(PropertyGroup, configDataInnerPowerUnitInfo.Properties);
				BuffInfoTextParent.anchoredPosition = new Vector2(BuffInfoTextParent.anchoredPosition.x, 0f);
				CharacterInnerUIUtil.UpdateBuffTool(configDataInnerPowerUnitInfo.BuffId, BuffInfoDescText, NameText);
				break;
			case InnerPowerUnitTypeWrap.BattleAssit:
				p5 = "AbilitySimple";
				CharacterUtil.ShowPropertyGroup(PropertyGroup, configDataInnerPowerUnitInfo.Properties);
				BuffInfoTextParent.anchoredPosition = new Vector2(BuffInfoTextParent.anchoredPosition.x, 0f);
				CharacterInnerUIUtil.UpdateBattleAssitTool(configDataInnerPowerUnitInfo.BattleAssistId, BuffInfoDescText, NameText);
				break;
			case InnerPowerUnitTypeWrap.SSKILL:
			{
				p5 = "Ability";
				CharacterUtil.ShowPropertyGroup(PropertyGroup, configDataInnerPowerUnitInfo.Properties);
				InnerPowerSkillInfo innerSkill = CharacterInnerUIUtil.GetInnerSkill(p3, configDataInnerPowerUnitInfo);
				UpdateSkillTip(innerSkill.Id, innerSkill.IsActive ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
				break;
			}
			case InnerPowerUnitTypeWrap.DSKILL:
				p5 = "Skill";
				UpdateSkillTip(innerPowerSkillInfo.Id, innerPowerSkillInfo.IsActive ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
				break;
			case InnerPowerUnitTypeWrap.PropertyExt:
			case InnerPowerUnitTypeWrap.WeaponLevel:
			{
				p5 = "AllAttributes";
				CharacterUtil.ShowPropertyGroup(PropertyGroup, configDataInnerPowerUnitInfo.Properties);
				string text = ((innerPowerUnitTypeWrap == InnerPowerUnitTypeWrap.PropertyExt) ? ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerPropertyExt) : string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_VarstrInfo_3), configDataInnerPowerUnitInfo.WeaponLevel));
				PassiveInfoText.text = text;
				break;
			}
			case InnerPowerUnitTypeWrap.Property:
				p5 = "Attributes";
				CharacterUtil.ShowPropertyGroup(PropertyGroup, configDataInnerPowerUnitInfo.Properties);
				break;
			}
			FunCtrl.SetToUIStateExtra(p5);
			InnerPowerBranch innerPowerBranch = CharacterInnerUIUtil.GetInnerPowerBranch(p3, configDataInnerPowerUnitInfo);
			ClaimText1.SetTextSafely(string.Empty);
			ClaimText2.SetTextSafely(CharacterInnerUIUtil.InnerLevel2Str(p3, configDataInnerPowerUnitInfo));
			ClaimText2.SetColorSafely((CharacterInnerUIUtil.GetCurInnerLevel(p3, innerPowerBranch) >= CharacterInnerUIUtil.GetInnerLevel(p3, configDataInnerPowerUnitInfo)) ? CharacterInnerUIUtil.TextActiveColor : CharacterInnerUIUtil.TextNoActiveColor);
			List<InnerDSkillInfo> innerDSkillInfos = CharacterInnerUIUtil.GetInnerDSkillInfos(p3, innerPowerSkillInfo);
			if (innerDSkillInfos.Count > 1)
			{
				InnerPowerBranch innerPowerBranch2 = CharacterInnerUIUtil.GetInnerPowerBranch(p3, innerDSkillInfos.get_Item(0).InnerInfo);
				InnerPowerBranch innerPowerBranch3 = CharacterInnerUIUtil.GetInnerPowerBranch(p3, innerDSkillInfos.get_Item(1).InnerInfo);
				ClaimText1.SetTextSafely(CharacterInnerUIUtil.InnerLevel2Str(p3, innerDSkillInfos.get_Item(0).InnerInfo));
				ClaimText2.SetTextSafely(CharacterInnerUIUtil.InnerLevel2Str(p3, innerDSkillInfos.get_Item(1).InnerInfo));
				ClaimText1.SetColorSafely((CharacterInnerUIUtil.GetCurInnerLevel(p3, innerPowerBranch2) >= CharacterInnerUIUtil.GetInnerLevel(p3, innerDSkillInfos.get_Item(0).InnerInfo)) ? CharacterInnerUIUtil.TextActiveColor : CharacterInnerUIUtil.TextNoActiveColor);
				ClaimText2.SetColorSafely((CharacterInnerUIUtil.GetCurInnerLevel(p3, innerPowerBranch3) >= CharacterInnerUIUtil.GetInnerLevel(p3, innerDSkillInfos.get_Item(1).InnerInfo)) ? CharacterInnerUIUtil.TextActiveColor : CharacterInnerUIUtil.TextNoActiveColor);
			}
		}
	}

	private void UpdateSkillTip(int p1, SkillTypeEnum p2)
	{
		SkillUIInfo p3 = new SkillUIInfo(p1, p2);
		SkillDescParent.anchoredPosition = new Vector2(SkillDescParent.anchoredPosition.x, 0f);
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(p3, CostGroup, NameText, SkillDesc);
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(p3, CDText, TypeText, RangeText, SelectRangeText);
	}

	private void OnContentLinkTextClick(string p1, string p2)
	{
		if (p1.Equals("skill"))
		{
			float width = transform.GetComponent<RectTransform>().rect.width;
			CommonSkillSimpleDescUIController.ShowSkillDesc(p2, transform.parent, new Vector2((0f - width) / 2f, 0f));
		}
		else if (p1.Equals("buff"))
		{
			float width2 = transform.GetComponent<RectTransform>().rect.width;
			CommonSkillSimpleDescUIController.ShowBuffDesc(p2, transform.parent, new Vector2((0f - width2) / 2f, 0f));
		}
	}
}
