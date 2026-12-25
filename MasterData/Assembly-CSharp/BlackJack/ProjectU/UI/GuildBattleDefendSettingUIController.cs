using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleDefendSettingUIController : GuildBattleDefendSettingBaseUIController
{
	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/DefenseManagementGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_manageButton;

	[AutoBind("./Detail/LeftTopTitleGroup/FormationGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_defendCountText;

	[AutoBind("./Detail/LeftTopTitleGroup/IconGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreText;

	protected override Text DefendCountText => m_defendCountText;

	public event Action<int> EventOnEditButtonClick;

	public event Action<int> EventOnCancelButtonClick;

	public event Action<int> EventOnDeployButtonClick;

	public event Action<int> EventOnSimulationButtonClick;

	public event Action<int> EventOnReplayButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	protected override void OnPoolObjectCreated(string p1, GameObject p2)
	{
		if (!("GuildBattleDefendSettingItem" != p1))
		{
			GuildBattleDefendSettingItemUIController component = p2.GetComponent<GuildBattleDefendSettingItemUIController>();
			component.Init();
			component.RegisterItemNeedFillEvent(OnRewardItemFill);
			component.EventOnEditButtonClick += OnEditButtonClick;
			component.EventOnCancelButtonClick += OnCancelButtonClick;
			component.EventOnDeployButtonClick += OnDeployButtonClick;
			component.EventOnSimulationButtonClick += OnSimulationButtonClick;
			component.EventOnSelectButtonClick += OnSelectButtonClick;
			component.EventOnReplayButtonClick += OnReplayButtonClick;
		}
	}

	protected override void OnRewardItemFill(UIControllerBase p1)
	{
		GuildBattleDefendSettingItemUIController guildBattleDefendSettingItemUIController = p1 as GuildBattleDefendSettingItemUIController;
		if (!(guildBattleDefendSettingItemUIController == null) && m_formationInfoList.Count > guildBattleDefendSettingItemUIController.Index && m_formationInfoList.Count > 0)
		{
			guildBattleDefendSettingItemUIController.UpdateItem(m_formationInfoList.get_Item(guildBattleDefendSettingItemUIController.Index), GuildBattleUtil.CanEditDefFormation(), m_selectIndex == guildBattleDefendSettingItemUIController.Index, p4: false);
		}
	}

	public override void UpdatePanel(List<GuildBattleDefFormationSimpleInfo> p1, bool p2)
	{
		base.UpdatePanel(p1, p2);
		GuildBattleAttackIndexInfo guildBattleAttackIndexInfo = GuildBattleUtil.GetGuildBattleAttackIndexInfo(0uL);
		int num = 0;
		foreach (GuildBattleDefFormationSimpleInfo item in p1)
		{
			if (item != null && (guildBattleAttackIndexInfo == null || guildBattleAttackIndexInfo.AttackIdx <= item.Index))
			{
				ConfigDataGuildBattleDefFormationIndexInfo configDataGuildBattleDefFormationIndexInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattleDefFormationIndexInfo(item.Index);
				if (configDataGuildBattleDefFormationIndexInfo != null)
				{
					num += configDataGuildBattleDefFormationIndexInfo.Distance;
				}
			}
		}
		m_scoreText.text = num.ToString();
		m_manageButton.SetActiveSafely(GuildBattleUtil.CanManageDefendSetting());
	}

	protected override int GetStartIndex()
	{
		if (GuildBattleUtil.CanEditDefFormation())
		{
			return base.GetStartIndex();
		}
		int attackIdx = GuildBattleUtil.GetGuildBattleAttackIndexInfo(0uL).AttackIdx;
		return m_selectIndex = ((attackIdx >= m_formationInfoList.Count) ? (m_formationInfoList.Count - 1) : attackIdx);
	}

	private void OnEditButtonClick(int p1)
	{
		if (EventOnEditButtonClick != null)
		{
			EventOnEditButtonClick(p1);
		}
	}

	private void OnCancelButtonClick(int p1)
	{
		if (EventOnCancelButtonClick != null)
		{
			EventOnCancelButtonClick(p1);
		}
	}

	private void OnDeployButtonClick(int p1)
	{
		if (EventOnDeployButtonClick != null)
		{
			EventOnDeployButtonClick(p1);
		}
	}

	private void OnSimulationButtonClick(int p1)
	{
		if (EventOnSimulationButtonClick != null)
		{
			EventOnSimulationButtonClick(p1);
		}
	}

	private void OnReplayButtonClick(int p1)
	{
		if (EventOnReplayButtonClick != null)
		{
			EventOnReplayButtonClick(p1);
		}
	}
}
