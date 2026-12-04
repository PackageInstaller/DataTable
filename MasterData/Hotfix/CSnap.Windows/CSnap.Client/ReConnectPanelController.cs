#define LOG_WARNING
#define LOG_PUBLISH
using CSnap.Core;
using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class ReConnectPanelController : APanelController
{
	private MonoReConnectPanelController monoData;

	private int _leftTime;

	private int _curLeftTime;

	private uint _timerId;

	private string str = string.Empty;

	private string langueStr = string.Empty;

	private string txtStr = string.Empty;

	private bool _tcpReconnecting;

	private bool _dsReconnecting;

	protected override void OnInit()
	{
		langueStr = LocalizationManager.Instance.GetLanguage(110200uL);
	}

	protected override void OnOpen()
	{
		_tcpReconnecting = false;
		_dsReconnecting = false;
		_leftTime = 30;
		if (Data != null && Data is WaitPanelParamData waitPanelParamData)
		{
			if (waitPanelParamData.CountdownTime != 0)
			{
				_leftTime = waitPanelParamData.CountdownTime;
			}
			_tcpReconnecting = waitPanelParamData.triggerType == WaitTriggerTypes.Tcp;
			_dsReconnecting = waitPanelParamData.triggerType == WaitTriggerTypes.Ds;
		}
		_curLeftTime = _leftTime;
		UpdateCountdownText();
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnRefreshTime, 1f, -1, 1f);
		Signals.Get<ReConnectPanelSignal>().AddListener(OnReConnect);
	}

	protected override void OnClose()
	{
		Signals.Get<ReConnectPanelSignal>().RemoveListener(OnReConnect);
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnReset()
	{
	}

	private void OnRefreshTime()
	{
		_curLeftTime--;
		UpdateCountdownText();
		if (_curLeftTime <= 0)
		{
			Log.Warning("[ReConnectPanel] Countdown finished. Closing panel.");
			MonoSingleton<UIViewManager>.Instance.CloseScreen("ReConnectPanelController");
		}
	}

	private void UpdateCountdownText()
	{
		int num = Mathf.Max(0, _curLeftTime);
		str = $" {num}/{_leftTime}";
		txtStr = string.Format(langueStr, str);
		monoData.txtWait.SetText(txtStr);
	}

	private void OnReConnect(int type, bool isClose)
	{
		if (isClose)
		{
			switch (type)
			{
			case 0:
				_tcpReconnecting = false;
				break;
			case 1:
				_dsReconnecting = false;
				break;
			default:
				CSnapLogInstance.Error($"[Reconnect] Error Trigger Type:{type} for ReConnectPanel close!");
				return;
			}
			if (!_tcpReconnecting && !_dsReconnecting)
			{
				CloseUI();
			}
		}
		else
		{
			switch (type)
			{
			case 0:
				_tcpReconnecting = true;
				break;
			case 1:
				_dsReconnecting = true;
				break;
			default:
				CSnapLogInstance.Error($"[Reconnect] Error Trigger Type:{type} for ReConnectPanel open!");
				break;
			}
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoReConnectPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
