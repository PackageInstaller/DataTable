using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleFaBaoItemDetailUIController : UIControllerBase
{
	private BattleFaBaoItemBuffUIController m_battleFaBaoItemBuffUIController;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainUIState;

	[AutoBind("./BackButtonImage", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_backButton;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_detail;

	[AutoBind("./Detail/SkillInfo/NameText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_nameText;

	[AutoBind("./Detail/SkillInfo/InfoGroup/Type/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_typeInfoText;

	[AutoBind("./Detail/SkillInfo/InfoGroup/Range/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_rangeInfoText;

	[AutoBind("./Detail/SkillInfo/InfoGroup/CoolDown/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_cdInfoText;

	[AutoBind("./Detail/SkillInfo/DescScrollView/Viewport/DescGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	protected UnderscoreLinkText m_descText;

	[AutoBind("./Detail/SkillInfo/NumGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_powerCastText;

	[AutoBind("./Detail/SkillInfo/PropertyGroup/Hp/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_hpValueText;

	[AutoBind("./Detail/SkillInfo/PropertyGroup/AT/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_atValueText;

	[AutoBind("./Detail/SkillInfo/PropertyGroup/DF/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_dfValueText;

	[AutoBind("./Detail/SkillInfo/PropertyGroup/MG/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_mgValueText;

	[AutoBind("./Detail/SkillInfo/PropertyGroup/MD/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_mdValueText;

	[AutoBind("./Detail/SkillInfo/TakeonButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_equipButton;

	[AutoBind("./Detail/SkillInfo/TakeoffButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_unloadButton;

	[AutoBind("./BuffDescPanel", AutoBindAttribute.InitState.Inactive, false)]
	protected GameObject m_buffDescPanel;

	public IFaBaoActor FaBaoActor { get; private set; }

	public event Action EventOnClose;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_backButton.enabled = false;
		PointDescComponent pointDescComponent = GameObjectUtility.AddControllerToGameObject<PointDescComponent>(gameObject);
		pointDescComponent.SetGameObject(gameObject, p2: true, null, m_detail);
		pointDescComponent.EventOnClose += () =>
		{
			if (EventOnClose != null)
			{
				EventOnClose();
			}
		};
		m_descText.OnLinkClick.AddListener(OnContentLinkTextClick);
		m_battleFaBaoItemBuffUIController = GameObjectUtility.AddControllerToGameObject<BattleFaBaoItemBuffUIController>(m_buffDescPanel);
	}

	public override void Clear()
	{
		base.Clear();
		FaBaoActor = null;
		EventOnClose = null;
		if (m_battleFaBaoItemBuffUIController != null)
		{
			m_battleFaBaoItemBuffUIController.Clear();
			m_battleFaBaoItemBuffUIController = null;
		}
	}

	public void ShowAndUpdateInfo(IFaBaoActor p1)
	{
		FaBaoActor = p1;
		if (FaBaoActor == null)
		{
			HidePanel();
			return;
		}
		ConfigDataFaBaoInfo configDataFaBaoInfo = FaBaoActor._0024Fqd();
		if (configDataFaBaoInfo != null)
		{
			m_nameText.text = ConfigDataUtils._0024Shb(configDataFaBaoInfo.NameStrKey);
			p1._0024SOC(out var p2, out var p3);
			if (p3 != null)
			{
				m_powerCastText.text = p3.SkillEnergyCost.ToString();
			}
			if (p2 != null)
			{
				m_typeInfoText.text = ConfigDataUtils._0024Shb(p2.SkillTypeDescStrKey);
				UpdateSkillRangeInfo(p2.CastAreaFormType, p2: false);
				m_cdInfoText.text = $"{p2.SkillCD}{ConfigDataUtils._0024thb(StringTableId.StringTableId_TurnTip)}";
				m_descText.text = BattleFaBaoHelper.GetFaBaoDescription(FaBaoActor);
			}
			m_hpValueText.text = FaBaoActor._0024LGC(PropertiesId.PropertiesId_HpMax_F).ToString();
			m_atValueText.text = FaBaoActor._0024LGC(PropertiesId.PropertiesId_Attack_F).ToString();
			m_dfValueText.text = FaBaoActor._0024LGC(PropertiesId.PropertiesId_PhysicDefend_F).ToString();
			m_mgValueText.text = FaBaoActor._0024LGC(PropertiesId.PropertiesId_Spirit_F).ToString();
			m_mdValueText.text = FaBaoActor._0024LGC(PropertiesId.PropertiesId_MagicDefend_F).ToString();
		}
		bool flag = BattleFaBaoHelper.IsFaBaoEquipped(FaBaoActor);
		m_equipButton.SetActiveSafely(!flag);
		m_unloadButton.SetActiveSafely(flag);
		m_mainUIState.SetActiveSafely(p2: true);
		m_mainUIState.SetToUIStateExtra("Show");
		if (m_battleFaBaoItemBuffUIController != null)
		{
			m_battleFaBaoItemBuffUIController.ShowOrHidePanel(p1: false);
		}
	}

	private void UpdateSkillRangeInfo(SkillFormType p1, bool p2)
	{
		m_rangeInfoText.text = "-";
		foreach (KeyValuePair<int, ConfigDataSkillRangeInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSkillRangeInfo())
		{
			if (item.Value.SrcSkillFromType == p1)
			{
				string p3 = (p2 ? item.Value.BossSkillEffectRangeStrKey : item.Value.SkillEffectRangeStrKey);
				m_rangeInfoText.text = ConfigDataUtils._0024Shb(p3);
			}
		}
	}

	public void HidePanel()
	{
		FaBaoActor = null;
		m_mainUIState.SetToUIStateExtra("Close", p2: false, p3: false, (bool p1) =>
		{
			m_mainUIState.SetActiveSafely(p2: false);
			if (m_battleFaBaoItemBuffUIController != null)
			{
				m_battleFaBaoItemBuffUIController.ShowOrHidePanel(p1: false);
			}
		});
	}

	private void OnContentLinkTextClick(string p1, string p2)
	{
		if (p1.Equals("buff") && !string.IsNullOrEmpty(p2))
		{
			if (int.TryParse(p2, out var result))
			{
				m_battleFaBaoItemBuffUIController.UpdateInfo(result);
			}
			else
			{
				Debug.LogErrorFormat("buff format is error. value: " + p2);
			}
		}
	}
}
