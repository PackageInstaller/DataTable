using System;
using CSnap.Core;
using CSnap.UIFramework;

namespace CSnap.Client;

public class MotionBlurPanelController : APanelController
{
	private MonoMotionBlurPanelController monoData;

	private UIBlurStatic _blurStatic;

	private float _duration;

	private uint _timer;

	private Action _endCallBack;

	private bool _autoClose;

	protected override void OnInit()
	{
		_blurStatic = monoData.rawImgBk.GetComponent<UIBlurStatic>();
		_duration = _blurStatic.FadeOnTime;
	}

	protected override void OnOpen()
	{
		_autoClose = true;
		Signals.Get<ShowMontionBlurSignal>().AddListener(OnShowMontionBlur);
	}

	protected override void OnClose()
	{
		ClearTimer();
		Signals.Get<ShowMontionBlurSignal>().RemoveListener(OnShowMontionBlur);
		_endCallBack = null;
		_autoClose = true;
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void ClearTimer()
	{
		if (_timer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timer);
			_timer = 0u;
		}
	}

	private void OnTimeEnd()
	{
		ClearTimer();
		_endCallBack?.Invoke();
		_endCallBack = null;
		if (this != null && _autoClose)
		{
			CloseUI();
		}
	}

	private void OnShowMontionBlur(Action callBack, bool autoClose)
	{
		ClearTimer();
		_endCallBack = callBack;
		_autoClose = autoClose;
		_timer = MonoSingleton<TimerManager>.Instance.AddTimer(OnTimeEnd, _duration);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoMotionBlurPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
