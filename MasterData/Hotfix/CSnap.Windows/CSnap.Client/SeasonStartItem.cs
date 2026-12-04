using CSnap.Core;
using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class SeasonStartItem : AUIItemView
{
	private MonoSeasonStartItem _monoData;

	[SerializeField]
	private string _animName_close;

	[SerializeField]
	private string _audioKey_close = "play_ui_grading_firstclose";

	private uint _timer;

	private const int CONST_REPEAT_TIME = 3;

	private int _curRepeatTime;

	private MonoSeasonStartItem monoData
	{
		get
		{
			if (_monoData == null)
			{
				_monoData = GetComponent<MonoSeasonStartItem>();
			}
			return _monoData;
		}
	}

	protected override void OnOpen()
	{
		ClearTimer();
		monoData.btnClose.onClick.AddListener(OnClickBtn);
		monoData.btnClose.interactable = true;
	}

	protected override void OnClose()
	{
		monoData.btnClose.onClick.RemoveListener(OnClickBtn);
	}

	public void Init(string timeStr)
	{
		monoData.txtTime.SetText(timeStr);
	}

	private void OnClickBtn()
	{
		monoData.btnClose.interactable = false;
		Anim.Play(_animName_close);
		AudioManager.Instance.PostVFXEvent(_audioKey_close);
		float num = Anim.get_Item(_animName_close).length / 3f;
		_timer = MonoSingleton<TimerManager>.Instance.AddTimer(OnTimeEnd, num, 3, num);
	}

	private void OnTimeEnd()
	{
		_curRepeatTime++;
		if (_curRepeatTime >= 3)
		{
			ClearTimer();
			_window?.CloseUI();
		}
		else if (_curRepeatTime >= 2)
		{
			SeasonLoadingPanelController seasonLoadingPanelController = _window as SeasonLoadingPanelController;
			if (seasonLoadingPanelController != null)
			{
				seasonLoadingPanelController.SetReadyToClose(ready: true);
			}
		}
	}

	private void ClearTimer()
	{
		if (_timer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timer);
			_timer = 0u;
		}
		_curRepeatTime = 0;
	}
}
