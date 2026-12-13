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

	public void UpdateView(ENInnerPipeLineMaskType _1, object _1, int _1, Action _1 = null)
	{
		OnTipPanelClose = _1;
		m_TipType = _1;
		if (_1 != null)
		{
			string text = string.Empty;
			ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo = ((_1 == ENInnerPipeLineMaskType.ShowTipInnerInfo) ? (_1 as ConfigDataInnerPowerUnitInfo) : null);
			InnerPowerSkillInfo innerPowerSkillInfo = ((_1 == ENInnerPipeLineMaskType.ShowTipDSkill) ? (_1 as InnerPowerSkillInfo) : null);
			InnerPowerUnitTypeWrap innerPowerUnitTypeWrap = ((_1 == ENInnerPipeLineMaskType.ShowTipDSkill) ? InnerPowerUnitTypeWrap.DSKILL : CharacterInnerUIUtil.GetInnerTypeWrap(_1, configDataInnerPowerUnitInfo));
			switch (innerPowerUnitTypeWrap)
			{
			case InnerPowerUnitTypeWrap.Buff:
				text = "AbilitySimple";
				CharacterUtil.ShowPropertyGroup(PropertyGroup, configDataInnerPowerUnitInfo.Properties);
				BuffInfoTextParent.anchoredPosition = new Vector2(BuffInfoTextParent.anchoredPosition.x, 0f);
				CharacterInnerUIUtil.UpdateBuffTool(configDataInnerPowerUnitInfo.BuffId, BuffInfoDescText, NameText);
				break;
			case InnerPowerUnitTypeWrap.BattleAssit:
				text = "AbilitySimple";
				CharacterUtil.ShowPropertyGroup(PropertyGroup, configDataInnerPowerUnitInfo.Properties);
				BuffInfoTextParent.anchoredPosition = new Vector2(BuffInfoTextParent.anchoredPosition.x, 0f);
				CharacterInnerUIUtil.UpdateBattleAssitTool(configDataInnerPowerUnitInfo.BattleAssistId, BuffInfoDescText, NameText);
				break;
			case InnerPowerUnitTypeWrap.SSKILL:
			{
				text = "Ability";
				CharacterUtil.ShowPropertyGroup(PropertyGroup, configDataInnerPowerUnitInfo.Properties);
				InnerPowerSkillInfo innerSkill = CharacterInnerUIUtil.GetInnerSkill(_1, configDataInnerPowerUnitInfo);
				UpdateSkillTip(innerSkill.Id, innerSkill.IsActive ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
				break;
			}
			case InnerPowerUnitTypeWrap.DSKILL:
				text = "Skill";
				UpdateSkillTip(innerPowerSkillInfo.Id, innerPowerSkillInfo.IsActive ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
				break;
			case InnerPowerUnitTypeWrap.PropertyExt:
			case InnerPowerUnitTypeWrap.WeaponLevel:
			{
				text = "AllAttributes";
				CharacterUtil.ShowPropertyGroup(PropertyGroup, configDataInnerPowerUnitInfo.Properties);
				string text2 = ((innerPowerUnitTypeWrap == InnerPowerUnitTypeWrap.PropertyExt) ? ConfigDataUtils._0024nGb(StringTableId.StringTableId_InnerPropertyExt) : string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_VarstrInfo_3), configDataInnerPowerUnitInfo.WeaponLevel));
				PassiveInfoText.text = text2;
				break;
			}
			case InnerPowerUnitTypeWrap.Property:
				text = "Attributes";
				CharacterUtil.ShowPropertyGroup(PropertyGroup, configDataInnerPowerUnitInfo.Properties);
				break;
			}
			FunCtrl.SetToUIStateExtra(text);
			InnerPowerBranch innerPowerBranch = CharacterInnerUIUtil.GetInnerPowerBranch(_1, configDataInnerPowerUnitInfo);
			ClaimText1.SetTextSafely(string.Empty);
			ClaimText2.SetTextSafely(CharacterInnerUIUtil.InnerLevel2Str(_1, configDataInnerPowerUnitInfo));
			ClaimText2.SetColorSafely((CharacterInnerUIUtil.GetCurInnerLevel(_1, innerPowerBranch) >= CharacterInnerUIUtil.GetInnerLevel(_1, configDataInnerPowerUnitInfo)) ? CharacterInnerUIUtil.TextActiveColor : CharacterInnerUIUtil.TextNoActiveColor);
			List<InnerDSkillInfo> innerDSkillInfos = CharacterInnerUIUtil.GetInnerDSkillInfos(_1, innerPowerSkillInfo);
			if (innerDSkillInfos.Count > 1)
			{
				InnerPowerBranch innerPowerBranch2 = CharacterInnerUIUtil.GetInnerPowerBranch(_1, innerDSkillInfos.get_Item(0).InnerInfo);
				InnerPowerBranch innerPowerBranch3 = CharacterInnerUIUtil.GetInnerPowerBranch(_1, innerDSkillInfos.get_Item(1).InnerInfo);
				ClaimText1.SetTextSafely(CharacterInnerUIUtil.InnerLevel2Str(_1, innerDSkillInfos.get_Item(0).InnerInfo));
				ClaimText2.SetTextSafely(CharacterInnerUIUtil.InnerLevel2Str(_1, innerDSkillInfos.get_Item(1).InnerInfo));
				ClaimText1.SetColorSafely((CharacterInnerUIUtil.GetCurInnerLevel(_1, innerPowerBranch2) >= CharacterInnerUIUtil.GetInnerLevel(_1, innerDSkillInfos.get_Item(0).InnerInfo)) ? CharacterInnerUIUtil.TextActiveColor : CharacterInnerUIUtil.TextNoActiveColor);
				ClaimText2.SetColorSafely((CharacterInnerUIUtil.GetCurInnerLevel(_1, innerPowerBranch3) >= CharacterInnerUIUtil.GetInnerLevel(_1, innerDSkillInfos.get_Item(1).InnerInfo)) ? CharacterInnerUIUtil.TextActiveColor : CharacterInnerUIUtil.TextNoActiveColor);
			}
		}
	}

	private void UpdateSkillTip(int _1, SkillTypeEnum _1)
	{
		SkillUIInfo skillUIInfo = new SkillUIInfo(_1, _1);
		SkillDescParent.anchoredPosition = new Vector2(SkillDescParent.anchoredPosition.x, 0f);
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(skillUIInfo, CostGroup, NameText, SkillDesc);
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(skillUIInfo, CDText, TypeText, RangeText, SelectRangeText);
	}

	private void OnContentLinkTextClick(string _1, string _1)
	{
		if (_1.Equals("skill"))
		{
			float width = transform.GetComponent<RectTransform>().rect.width;
			CommonSkillSimpleDescUIController.ShowSkillDesc(_1, transform.parent, new Vector2((0f - width) / 2f, 0f));
		}
		else if (_1.Equals("buff"))
		{
			float width2 = transform.GetComponent<RectTransform>().rect.width;
			CommonSkillSimpleDescUIController.ShowBuffDesc(_1, transform.parent, new Vector2((0f - width2) / 2f, 0f));
		}
	}
}
