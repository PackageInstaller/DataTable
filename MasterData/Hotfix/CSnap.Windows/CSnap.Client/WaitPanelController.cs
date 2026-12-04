using CSnap.Core;
using CSnap.UIFramework;
using ProtoCsmsg;

namespace CSnap.Client;

public class WaitPanelController : APanelController
{
	private MonoWaitPanelController monoData;

	private WaitPanelParamData _waitData;

	private uint _timerId;

	private float _delayDuration = 1f;

	private uint _delayTimerId;

	protected override void OnOpen()
	{
		ClearTimer();
		if (Data != null)
		{
			_waitData = (WaitPanelParamData)Data;
		}
		switch (_waitData.type)
		{
		case WaitPanelType.Immediate:
			UIUtils.SetActive(monoData.content.gameObject, flag: true);
			break;
		case WaitPanelType.Delayed:
			UIUtils.SetActive(monoData.content.gameObject, flag: false);
			_delayTimerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnDelayTimeOut, _delayDuration);
			break;
		default:
			UIUtils.SetActive(monoData.content.gameObject, flag: false);
			break;
		}
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnTimeOut, 5f);
		Signals.Get<GMWaitPanelServerMsgSignal>().AddListener(RefreshGMServerMsg);
		RefreshGMServerMsg();
	}

	protected override void OnClose()
	{
		ClearTimer();
		Signals.Get<GMWaitPanelServerMsgSignal>().RemoveListener(RefreshGMServerMsg);
	}

	private void ClearTimer()
	{
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		if (_delayTimerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_delayTimerId);
			_delayTimerId = 0u;
		}
	}

	private void OnDelayTimeOut()
	{
		UIUtils.SetActive(monoData.content.gameObject, flag: true);
	}

	private void OnTimeOut()
	{
		MonoSingleton<UIViewManager>.Instance.HideScreenMask();
	}

	private void RefreshGMServerMsg()
	{
		monoData.groupGmServermsg.gameObject.SetActive(GMPanelController.s_showServerMsgKey);
		if (!GMPanelController.s_showServerMsgKey)
		{
			return;
		}
		monoData.txtServerkey.SetText("当前发送: " + NetMsgLockView.Instance.serverKey);
		int[] serverMsg = NetMsgLock.GetServerMsg((int)NetMsgLockView.Instance.serverKey);
		if (serverMsg == null)
		{
			monoData.txtServervalue.SetText(NetMsgLockView.Instance.serverKey.ToString() + "没有注册");
			return;
		}
		string text = "当前等待: ";
		int i = 0;
		for (int num = serverMsg.Length; i < num; i++)
		{
			string text2 = text;
			MSG_ID mSG_ID = (MSG_ID)serverMsg[i];
			text = text2 + mSG_ID.ToString() + ", ";
		}
		monoData.txtServervalue.SetText(text);
	}

	private void OnButtonServerMsgClick()
	{
		RefreshGMServerMsg();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = gameObject.GetComponent<MonoWaitPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnServermsg.onClick.AddListener(OnButtonServerMsgClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnServermsg.onClick.RemoveListener(OnButtonServerMsgClick);
	}
}
