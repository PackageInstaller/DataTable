using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Azur.Gameplay.WorldElapse;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleDungeonCountdown : UIModule
{
	private const string GO_CONTENT = "go_content";

	private const string TXT_COUNTDOWN = "txt_countdown";

	private GameObjectBinderWrapBool m_goContent;

	private LTextBinderWrap<string> m_txtCountdown;

	private bool _isWin;

	private TimerComponent m_timer;

	private double _endTime;

	private bool _isRunning;

	public override void BindComponent()
	{
		base.BindComponent();
		m_goContent = new GameObjectBinderWrapBool("go_content", bind);
		m_txtCountdown = new LTextBinderWrap<string>("txt_countdown", bind);
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EPauseWorld, OnPauseWorld);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EResumeWorld, OnResumeWorld);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.ChallengeEnterSettlement, OnChallengeEnterSettlement);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		_isRunning = !AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.AzurWorld);
		DealWithDungeonStatus();
	}

	public override void OnClose()
	{
		base.OnClose();
		RemoveTimer();
		CloseCountdown();
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EPauseWorld, OnPauseWorld);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EResumeWorld, OnResumeWorld);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.ChallengeEnterSettlement, OnChallengeEnterSettlement);
	}

	public override void OnShow()
	{
		base.OnShow();
	}

	public override void OnHide()
	{
		base.OnHide();
	}

	private void DealWithDungeonStatus()
	{
		CampaignStatusType state = AzurWorld.DungeonMgr.GetServerDungeonInfo().state;
		_isWin = LuaShitManager.L_WorldManager.DoFunc<EWorldType>("getCurModule") == EWorldType.Dungeon && state == CampaignStatusType.CstWin;
		m_goContent.Value = _isWin;
		if (_isWin)
		{
			OpenDungeonWinCountdown();
		}
		else
		{
			_ = 4;
		}
	}

	private void OpenDungeonWinCountdown()
	{
		int leftTime;
		if (_isWin && _isRunning)
		{
			leftTime = TDGameClientTable.GetData("DUNGEON_STAY_TIME").intVal;
			RemoveTimer();
			m_timer.AddTimer("dungeonCountdown", (float _) =>
			{
				CountdownFunc();
			}, 1f);
			CountdownFunc();
		}
		void CountdownFunc()
		{
			if (_isRunning)
			{
				m_txtCountdown.Value = string.Format(TDWordsTable.GetData("notice_pageMultiDungeonSettle").words.ToString(), leftTime);
				if (leftTime <= 0)
				{
					RemoveTimer();
					AzurWorld.DungeonMgr.ExitDungeon(isProactive: false);
				}
				else
				{
					leftTime--;
				}
			}
		}
	}

	private void OpenMultiDungeonWinCountdown()
	{
		if (_isWin)
		{
			double num = LuaShitManager.L_MultiDungeonStore.DoFunc<double>("getCurMultiEndTime");
			_endTime = num + 30.0;
			m_timer.AddTimerOnce("win_countdown", (float _) =>
			{
				CountdownFunc();
			}, 0.5f, -1);
			CountdownFunc();
		}
		void CountdownFunc()
		{
			double num2 = _endTime - TimeUtility.NowServer;
			m_txtCountdown.Value = string.Format(TDWordsTable.GetData("notice_moduleDungeonCountdown").words.ToString(), Mathf.CeilToInt((float)num2));
			if (num2 <= 0.0)
			{
				m_timer.RemoveTimer("win_countdown");
				UIManager.BackToRoot((bool flag) =>
				{
					UIManager.Open("pageMultiDungeonSettle");
				});
			}
		}
	}

	private void OnResumeWorld(EWorldEvent id, VarList args)
	{
		_isRunning = true;
	}

	private void OnPauseWorld(EWorldEvent id, VarList args)
	{
		_isRunning = false;
	}

	private void OnChallengeEnterSettlement(EWorldEvent id, VarList args)
	{
		CloseCountdown();
	}

	private void RemoveTimer()
	{
		if (m_timer != null)
		{
			m_timer.RemoveTimer("dungeonCountdown");
			m_timer.RemoveTimer("win_countdown");
		}
	}

	public void CloseCountdown()
	{
		m_timer.ClearTimer();
		m_goContent.Value = false;
	}
}
