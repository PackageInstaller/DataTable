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

	protected override void OnPoolObjectCreated(string _1, GameObject _1)
	{
		if (!("GuildBattleDefendSettingItem" != _1))
		{
			GuildBattleDefendSettingItemUIController component = _1.GetComponent<GuildBattleDefendSettingItemUIController>();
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

	protected override void OnRewardItemFill(UIControllerBase _1)
	{
		GuildBattleDefendSettingItemUIController guildBattleDefendSettingItemUIController = _1 as GuildBattleDefendSettingItemUIController;
		if (!(guildBattleDefendSettingItemUIController == null) && m_formationInfoList.Count > guildBattleDefendSettingItemUIController.Index && m_formationInfoList.Count > 0)
		{
			guildBattleDefendSettingItemUIController.UpdateItem(m_formationInfoList.get_Item(guildBattleDefendSettingItemUIController.Index), GuildBattleUtil.CanEditDefFormation(), m_selectIndex == guildBattleDefendSettingItemUIController.Index, false, true);
		}
	}

	public override void UpdatePanel(List<GuildBattleDefFormationSimpleInfo> _1, bool _1)
	{
		base.UpdatePanel(_1, _1);
		GuildBattleAttackIndexInfo guildBattleAttackIndexInfo = GuildBattleUtil.GetGuildBattleAttackIndexInfo(0uL);
		int num = 0;
		foreach (GuildBattleDefFormationSimpleInfo item in _1)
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

	private void OnEditButtonClick(int _1)
	{
		if (EventOnEditButtonClick != null)
		{
			EventOnEditButtonClick(_1);
		}
	}

	private void OnCancelButtonClick(int _1)
	{
		if (EventOnCancelButtonClick != null)
		{
			EventOnCancelButtonClick(_1);
		}
	}

	private void OnDeployButtonClick(int _1)
	{
		if (EventOnDeployButtonClick != null)
		{
			EventOnDeployButtonClick(_1);
		}
	}

	private void OnSimulationButtonClick(int _1)
	{
		if (EventOnSimulationButtonClick != null)
		{
			EventOnSimulationButtonClick(_1);
		}
	}

	private void OnReplayButtonClick(int _1)
	{
		if (EventOnReplayButtonClick != null)
		{
			EventOnReplayButtonClick(_1);
		}
	}
}
