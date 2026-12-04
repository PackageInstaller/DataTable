using CSnap.Core;
using ProtoObject;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class ActivityMouldTitleIItem : ActivityMouldBase
{
	private MonoActivityMouldTitleIItem _monoData;

	private uint _timerId;

	protected override void OnMouldInit()
	{
		base.OnMouldInit();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoActivityMouldTitleIItem>();
		}
		_monoData.btnHint?.onClick.AddListener(OnBtnHintClick);
	}

	protected override void OnMouldDispose()
	{
		base.OnMouldDispose();
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		_monoData.btnHint?.onClick.RemoveListener(OnBtnHintClick);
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
			_monoData.txtTitle.SetTBText(actTableInfo.TitleId);
			_monoData.txtDesc.SetTBText(actTableInfo.SubTitleId);
			ActivityMould activityMould = PbConfigManager.GetTables().TbActivityMould.Get(_actId);
			if (activityMould != null && !string.IsNullOrEmpty(activityMould.TitleColor))
			{
				ColorUtility.TryParseHtmlString(activityMould.TitleColor, out var color);
				_monoData.txtTitle.color = color;
			}
			else
			{
				_monoData.txtTitle.color = Color.white;
			}
			if (activityMould != null && !string.IsNullOrEmpty(activityMould.TitleColor2))
			{
				ColorUtility.TryParseHtmlString(activityMould.TitleColor2, out var color2);
				_monoData.txtDesc.color = color2;
			}
			else
			{
				_monoData.txtDesc.color = Color.white;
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
		_monoData.txtTime.SetText(_modelActivity.GetActRemainingTimeStr(_actId));
	}
}
