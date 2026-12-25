using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGameBuildingUpgradeItemUIController : UIControllerBase
{
	public Action<int> EventOnUpgradeClick;

	private int m_techId;

	private Color m_normalCostColor = Color.white;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemState;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_iconImage;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./LevelText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_levelText;

	[AutoBind("./DescText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_descText;

	[AutoBind("./RightGroup/ValueGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_costText;

	[AutoBind("./RightGroup/UpGradeButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_upgradeButton;

	[AutoBind("./RightGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_rightGroupState;

	public void UpdateItem(ConfigDataSimulationGameHallTechInfo p1, ConfigDataSimulationGameHallTechInfo p2, int p3, bool p4, bool p5, bool p6)
	{
		m_techId = p1.TechId;
		m_iconImage.SetSpriteSafely(AssetUtility.GetSprite(p1.Icon));
		m_nameText.SetTextSafely(p1.Name);
		int level = p1.Level;
		ConfigDataSimulationGameHallTechInfo configDataSimulationGameHallTechInfo = p2;
		int num = 0;
		while (configDataSimulationGameHallTechInfo != null && num < 30)
		{
			level = configDataSimulationGameHallTechInfo.Level;
			configDataSimulationGameHallTechInfo = ConfigDataSimulationGameHallTechInfo.GetNextLevel(configDataSimulationGameHallTechInfo.TechId, configDataSimulationGameHallTechInfo.Level);
			num++;
		}
		m_levelText.SetTextSafely($"<color=#EF6139>{p3}</color>/{level}");
		m_descText.SetTextSafely(p1.Desc);
		if (p2 == null)
		{
			ShowCompleteState();
			m_costText.SetTextSafely("");
		}
		else
		{
			int consumeInCome = p2.ConsumeInCome;
			m_costText.SetTextSafely(consumeInCome);
			if (m_costText != null)
			{
				m_costText.color = (p4 ? m_normalCostColor : Color.red);
			}
			if (p4 & p5)
			{
				ShowNormalState();
			}
			else
			{
				ShowGrayState();
			}
		}
		m_itemState?.SetToUIStateExtra(p6 ? "Upgrade" : "Normal");
	}

	private void ShowNormalState()
	{
		m_rightGroupState?.SetToUIStateExtra("Normal");
		if (m_upgradeButton != null)
		{
			m_upgradeButton.interactable = true;
		}
	}

	private void ShowGrayState()
	{
		m_rightGroupState?.SetToUIStateExtra("Gray");
		if (m_upgradeButton != null)
		{
			m_upgradeButton.interactable = true;
		}
	}

	private void ShowCompleteState()
	{
		m_rightGroupState?.SetToUIStateExtra("Complete");
		if (m_upgradeButton != null)
		{
			m_upgradeButton.interactable = false;
		}
	}

	private void OnUpgradeButtonClick()
	{
		if (m_techId > 0)
		{
			EventOnUpgradeClick?.Invoke(m_techId);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_upgradeButton != null)
		{
			m_upgradeButton.onClick.AddListener(OnUpgradeButtonClick);
		}
		m_normalCostColor = ((m_costText != null) ? m_costText.color : Color.white);
	}
}
