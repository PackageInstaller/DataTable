using CSnap.Core;
using Model;
using ProtoObject;

namespace CSnap.Client;

public class ActivityOnlineRewardTemplateMsgItem : ActivityMouldBase
{
	private MonoActivityOnlineRewardTemplateMsgItem monoData;

	private uint _timerId;

	protected override void OnMouldInit()
	{
		base.OnMouldInit();
		if (monoData == null)
		{
			monoData = GetComponent<MonoActivityOnlineRewardTemplateMsgItem>();
		}
		ModelFacade4Lobby.GetModel<ModelActivity>();
		monoData.btnHint.onClick.AddListener(OnBtnHintClick);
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
		monoData.btnHint.onClick.RemoveListener(OnBtnHintClick);
	}

	private void RefreshUI()
	{
		ActivityTable actTableInfo = _modelActivity.GetActTableInfo(_actId);
		if (actTableInfo != null)
		{
			monoData.txtTitle.SetTBText(actTableInfo.TitleId);
			monoData.txtSubTitle.SetTBText(actTableInfo.SubTitleId);
		}
	}

	private void OnRefreshTime()
	{
		string actRemainingTimeStr = _modelActivity.GetActRemainingTimeStr(_actId);
		monoData.txtTime.SetText(actRemainingTimeStr);
	}

	private void OnBtnHintClick()
	{
		_modelActivity.ShowActivityHintWindow(_actId);
	}

	public override void __RefreshUI()
	{
		RefreshUI();
	}
}
