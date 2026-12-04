using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_UniAnimTimer : UIBaseNode
{
	protected class UIB_UIN_UniAnimTimer
	{
		public ExText timeTxt { get; protected set; }

		public ExButton button_Close { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("timeTxt", out var value);
			timeTxt = value;
			__binding.TryGetVariableValue<ExButton>("button_Close", out var value2);
			button_Close = value2;
		}
	}

	private int _curUniAnimGuid;

	private uint _refreshTimer;

	protected UIB_UIN_UniAnimTimer ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_UniAnimTimer();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
		RefreshTimer();
	}

	protected override void OnHide()
	{
		Singleton<UniAnimModule>.Instance.Get(_curUniAnimGuid)?.StopTimer();
		StopRefreshTimer();
	}

	protected override void AddUGUIListener()
	{
		ui.button_Close?.onClick.AddListener(OnClickClose);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void ShowTimer(int uniAnimGuid)
	{
		_curUniAnimGuid = uniAnimGuid;
		Show();
		RefreshTimer();
		StartRefreshTimer();
	}

	private void RefreshTimer()
	{
		UniAnim uniAnim = Singleton<UniAnimModule>.Instance.Get(_curUniAnimGuid);
		if (uniAnim == null)
		{
			Hide();
			return;
		}
		TimeSpan timeSpan = TimeSpan.FromSeconds(uniAnim.timerElapsedSec);
		if (ui.timeTxt != null)
		{
			ui.timeTxt.text = $"{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";
		}
		if (uniAnim.isTimerCompleted)
		{
			StopRefreshTimer();
		}
	}

	private void StartRefreshTimer()
	{
		StopRefreshTimer();
		_refreshTimer = ManagerCenter.Timer.StartTimer(RefreshTimer, 1f, -1);
	}

	private void StopRefreshTimer()
	{
		if (_refreshTimer != 0)
		{
			_refreshTimer.StopTimer();
			_refreshTimer = 0u;
		}
	}

	private void OnClickClose()
	{
		Hide();
	}
}
