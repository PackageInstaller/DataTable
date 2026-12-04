using CSnap.Core;
using ProtoObject;
using cfg.common;

namespace CSnap.Client;

public class ActivityMouldTitleItem : ActivityMouldBase
{
	private MonoActivityMouldTitleItem _monoData;

	private uint _timerId;

	protected override void OnMouldInit()
	{
		base.OnMouldInit();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoActivityMouldTitleItem>();
		}
		_monoData.btnHint.onClick.AddListener(OnBtnHintClick);
	}

	protected override void OnMouldDispose()
	{
		base.OnMouldDispose();
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		_monoData.btnHint.onClick.RemoveListener(OnBtnHintClick);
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
			ActivityMould activityMould = PbConfigManager.GetTables().TbActivityMould.Get(_actId);
			if (activityMould != null && !string.IsNullOrEmpty(activityMould.TitleColor))
			{
				UIUtils.SetColor(_monoData.imgIcon, activityMould.TitleColor);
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
		if (!(_monoData == null))
		{
			_monoData.txtTime.SetText(_modelActivity.GetActRemainingTimeStr(_actId));
		}
	}
}
