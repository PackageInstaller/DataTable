using System;
using System.Collections;
using CSnap.Core;
using Model;

namespace CSnap.Client;

public class BPTaskTabItem : AUISelectLoopCell
{
	private MonoBPTaskTabItem _monoData;

	private ModelActivity _modelActivity;

	private BPTaskTabData _tabData;

	private UIButton _btn;

	private uint _timerId;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoBPTaskTabItem>();
		}
		if (_modelActivity == null)
		{
			_modelActivity = ModelFacade4Lobby.GetModel<ModelActivity>();
		}
		if (_btn == null)
		{
			_btn = GetComponent<UIButton>();
		}
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnRefreshTime, 0f, -1, 1f);
	}

	public override void OnReleaseCell()
	{
		base.OnReleaseCell();
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		_tabData = (BPTaskTabData)dataList.get_Item(index);
		_monoData.txtTabName.SetText(_tabData.titleTxt);
		if (string.IsNullOrEmpty(_tabData.redDot))
		{
			RefreshRedDot();
		}
		else
		{
			_monoData.reddotItem.BindRedDot(_tabData.redDot, _tabData.redParam);
		}
		OnSelected(IsSelect);
		UIUtils.SetActive(_monoData.txtTime.gameObject, _tabData.index != 2);
		OnRefreshTime();
	}

	public override void OnRecycleCell()
	{
		base.OnRecycleCell();
		_monoData.reddotItem?.UnbindRedDot();
	}

	public override bool ClickCheck()
	{
		if (_tabData.checkClickFunc != null)
		{
			return _tabData.checkClickFunc();
		}
		return true;
	}

	public override void OnSelected(bool isSelect)
	{
		base.OnSelected(isSelect);
		RefreshTabSelectStatus();
		if (_tabData.clickCbFunc != null)
		{
			_tabData.clickCbFunc(_tabData.index, IsSelect);
		}
		if (string.IsNullOrEmpty(_tabData.redDot))
		{
			RefreshRedDot();
		}
	}

	private void RefreshTabSelectStatus()
	{
		_btn.interactable = !IsSelect;
	}

	private void OnRefreshTime()
	{
		switch ((TaskRefreshType)_tabData.index)
		{
		case TaskRefreshType.None:
		{
			long actRemainingTime2 = _modelActivity.GetActRemainingTime(_tabData.actId);
			_monoData.txtTime.SetText(UIUtils.TimeSpan2String(TimeSpan.FromMilliseconds(actRemainingTime2)));
			break;
		}
		case TaskRefreshType.Weekly:
		{
			long actRemainingTime = _modelActivity.GetActRemainingTime(_tabData.actId);
			long nextMondayRefreshUtc = Util.GetNextMondayRefreshUtc(-1L);
			long serverTimeStampMs = Util.GetServerTimeStampMs();
			nextMondayRefreshUtc -= serverTimeStampMs;
			long num = ((nextMondayRefreshUtc > actRemainingTime) ? actRemainingTime : nextMondayRefreshUtc);
			_monoData.txtTime.SetText(UIUtils.TimeSpan2String(TimeSpan.FromMilliseconds(num)));
			break;
		}
		}
	}

	public void RefreshRedDot()
	{
		bool active = false;
		if (!IsSelect && _tabData.refreshRedDotFunc != null)
		{
			active = _tabData.refreshRedDotFunc();
		}
		_monoData.reddotItem.gameObject.SetActive(active);
	}
}
