using CSnap.Core;
using Model;
using ProtoObject;

namespace CSnap.Client;

public class ActivityLimitedDropMsgTemplatePanelController : ActivityMouldBase
{
	private MonoActivityLimitedDropMsgTemplatePanelController monoData;

	private uint _timerId;

	protected override void OnMouldInit()
	{
		base.OnMouldInit();
		if (monoData == null)
		{
			monoData = GetComponent<MonoActivityLimitedDropMsgTemplatePanelController>();
		}
		ModelFacade4Lobby.GetModel<ModelActivity>();
		monoData.btnHint.onClick.AddListener(OnBtnHintClick);
		RefreshUI();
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

	protected override void OnOpen()
	{
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnRefreshTime, 0f, -1, 1f);
	}

	protected override void OnClose()
	{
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

	private void RefreshUI()
	{
		ActivityTable actTableInfo = _modelActivity.GetActTableInfo(_actId);
		if (actTableInfo != null)
		{
			monoData.txtTitle.SetTBText(actTableInfo.TitleId);
			monoData.txtDesc.SetTBText(actTableInfo.SubTitleId);
		}
	}

	private void OnRefreshTime()
	{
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
