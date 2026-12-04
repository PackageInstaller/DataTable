using CSnap.Core;
using ProtoObject;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class ActivityMouldComTitleItem : ActivityMouldBase
{
	public UIButton _btnHint;

	public UITextMeshPro _txtTitle;

	public UITextMeshPro _txtTime;

	public UITextMeshPro _txtSubTitle;

	public Image _imageColor1;

	private uint _timerId;

	protected override void OnMouldInit()
	{
		base.OnMouldInit();
		_btnHint?.onClick.AddListener(OnBtnHintClick);
	}

	protected override void OnMouldDispose()
	{
		base.OnMouldDispose();
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		_btnHint?.onClick.RemoveListener(OnBtnHintClick);
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnRefreshTime, 0f, -1, 1f);
	}

	protected override void OnClose()
	{
		base.OnClose();
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
	}

	public override void __RefreshUI()
	{
		ActivityTable actTableInfo = _modelActivity.GetActTableInfo(_actId);
		if (actTableInfo != null)
		{
			if (_txtTitle != null)
			{
				_txtTitle.SetTBText(actTableInfo.TitleId);
			}
			if (_txtSubTitle != null)
			{
				_txtSubTitle.SetTBText(actTableInfo.SubTitleId);
			}
			ActivityMould activityMould = PbConfigManager.GetTables().TbActivityMould.Get(_actId);
			if (activityMould != null && !string.IsNullOrEmpty(activityMould.TitleColor) && _imageColor1 != null)
			{
				ColorUtility.TryParseHtmlString(activityMould.TitleColor, out var color);
				_imageColor1.color = color;
			}
			OnRefreshTime();
		}
	}

	private void OnBtnHintClick()
	{
		_modelActivity?.ShowActivityHintWindow(_actId);
	}

	private void OnRefreshTime()
	{
		if (!(_txtTime == null))
		{
			_txtTime.SetText(_modelActivity.GetActRemainingTimeStr(_actId));
		}
	}
}
