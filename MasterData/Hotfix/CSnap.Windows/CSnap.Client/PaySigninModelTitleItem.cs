using CSnap.Core;
using cfg.common;

namespace CSnap.Client;

public class PaySigninModelTitleItem : ActivityMouldBase
{
	private MonoPaySigninModelTitleItem monoData;

	private uint _timerId;

	protected override void OnMouldInit()
	{
		base.OnMouldInit();
		if (monoData == null)
		{
			monoData = GetComponent<MonoPaySigninModelTitleItem>();
		}
		monoData.btnCheck.onClick.AddListener(OnBtnHintClick);
		RefreshUI();
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnRefreshTime, 0f, -1, 1f);
	}

	protected override void OnMouldDispose()
	{
		base.OnMouldDispose();
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		monoData.btnCheck.onClick.RemoveListener(OnBtnHintClick);
	}

	private void RefreshUI()
	{
		_modelActivity.GetActTableInfo(_actId);
	}

	private void OnRefreshTime()
	{
		monoData.txtEndTime.SetText(_modelActivity.GetActRemainingTimeStr(_actId));
	}

	private void OnBtnHintClick()
	{
		_modelActivity.ShowActivityHintWindow(_actId);
	}

	public override void __RefreshUI()
	{
		Activity activity = PbConfigManager.GetTables().TbActivity.Get(_actId);
		if (activity != null)
		{
			monoData.txtRechargeHint.SetTBText(activity.Subtitle);
		}
	}
}
