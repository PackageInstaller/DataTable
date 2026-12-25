using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class GuildBattleLevelBaseUITask(string p1) : UITask(p1)
{
	protected int m_battleSceneId;

	protected List<ItemInfo> m_rewardList = new List<ItemInfo>();

	protected GuildBattleLevelBaseUIController m_baseCtrl;

	protected GuildBattleTeamSelectUIController m_teamSelectCtrl;

	private int m_curSelectTeamIndex;

	public static string TaskName = "GuildBattleLevelBaseUITask";

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_baseCtrl != null)
		{
			m_baseCtrl.SetButtonClickListener("m_backButton", null);
			m_baseCtrl.SetButtonClickListener("m_backBGButton", null);
		}
		if (m_teamSelectCtrl != null)
		{
			m_teamSelectCtrl.EventOnEditButtonClick -= OnTeamEditButtonClick;
			m_teamSelectCtrl.EventOnSelectItemClick -= OnTeamSelectButtonClick;
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_baseCtrl = m_uiCtrlArray[0] as GuildBattleLevelBaseUIController;
		}
		if (m_uiCtrlArray.Length > 1)
		{
			m_teamSelectCtrl = m_uiCtrlArray[1] as GuildBattleTeamSelectUIController;
		}
		if (m_baseCtrl != null)
		{
			m_baseCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_baseCtrl.SetButtonClickListener("m_backBGButton", OnBackButtonClick);
		}
		if (m_teamSelectCtrl != null)
		{
			m_teamSelectCtrl.EventOnEditButtonClick += OnTeamEditButtonClick;
			m_teamSelectCtrl.EventOnSelectItemClick += OnTeamSelectButtonClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_rewardList.Clear();
	}

	protected override void UpdateView()
	{
		m_baseCtrl.UpdatePanel(m_battleSceneId, m_rewardList);
		m_teamSelectCtrl.UpdatePanel();
	}

	protected void OnBackButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_baseCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			ReturnPrevUITask();
		});
	}

	protected void OnTeamEditButtonClick()
	{
		Debug.Log("GuildBattleLevelBaseUITask.OnTeamEditButtonClick");
		GuildExpeditionTeamInfo selectTeamInfo = m_teamSelectCtrl.GetSelectTeamInfo();
		if (selectTeamInfo != null && selectTeamInfo.ColdState)
		{
			CommonUtility.ShowErrorCodeStringInfo(8104);
			return;
		}
		PlayUIProcess(m_baseCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess p1, bool p2) =>
		{
			GuildBuildTeamUITask.StartTask(m_currIntent, m_teamSelectCtrl.SelectedIndex);
			Pause();
		});
	}

	private void OnTeamSelectButtonClick(int p1)
	{
		Debug.Log("GuildBattleLevelBaseUITask.OnTeamSelectButtonClick");
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (!m_currPipeLineCtx.m_isRuning && !GuildBattleMainUIUtil.IsInGuild())
		{
			OnBackButtonClick(null);
		}
	}

	protected virtual void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}
}
