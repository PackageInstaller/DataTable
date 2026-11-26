using System;
using System.Collections.Generic;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;

namespace Lens.Gameplay.PriorityQueue;

public class PagePlayProvider : IDequeueCheckProvider, IPlayProvider, IEnqueueCheckProvider
{
	public bool lockState;

	public HashSet<string> WhiteListHashSet = new HashSet<string>();

	public Action onLoadingBlocked;

	public string curPageName { get; set; }

	public bool CheckEnqueueable(PriorityQueue queue, string name)
	{
		if (TDBaseTable<TDUiViewTable, TDUiView, int>.GetInstance().TryGetByName(name, out var uiView))
		{
			if (uiView.queueType == 1)
			{
				if (CheckCurPageValid() && curPageName == name)
				{
					return false;
				}
				return !queue.Contains(name);
			}
			return true;
		}
		return false;
	}

	public void SetLockState(bool lockState)
	{
		this.lockState = lockState;
	}

	public void SetWhiteList(List<string> whiteList, bool clearOldList = true)
	{
		if (clearOldList)
		{
			WhiteListHashSet.Clear();
		}
		foreach (string white in whiteList)
		{
			WhiteListHashSet.Add(white);
		}
	}

	public void ClearWhiteList()
	{
		WhiteListHashSet.Clear();
	}

	public bool CheckDequeueable(PriorityQueue queue, PriorityItem item)
	{
		if (CheckCurPageValid())
		{
			return false;
		}
		if (lockState && !WhiteListHashSet.Contains(item.name))
		{
			return false;
		}
		if (TDBaseTable<TDUiViewTable, TDUiView, int>.GetInstance().TryGetByName(item.name, out var uiView))
		{
			if ((GameFlow.inLoading || GameFlow.HasDeferredFlow() || UIManager.IsPageShowed("loading")) && !uiView.blockIgnore.Contains(1))
			{
				onLoadingBlocked?.Invoke();
				return false;
			}
			if (!UIStateCheckUtilty.CheckFunction(uiView.checkshowfun))
			{
				return false;
			}
		}
		return true;
	}

	public void Play(PriorityItem item)
	{
		curPageName = item.name;
		if (item.args == null)
		{
			UIManager.Open(item.name, null, _OnOpenPageComplete, ignoreQueue: true);
		}
		else if (item.args is UIOptions options)
		{
			UIManager.Open(item.name, options, _OnOpenPageComplete, ignoreQueue: true);
		}
		else
		{
			(UIOptions, Action<bool>) boxOptionCall = ((UIOptions, Action<bool>))item.args;
			UIManager.Open(item.name, boxOptionCall.Item1, (bool success) =>
			{
				boxOptionCall.Item2?.Invoke(success);
				_OnOpenPageComplete(success);
			}, ignoreQueue: true);
		}
		ClassManager.Free(item);
	}

	private void _OnOpenPageComplete(bool success)
	{
		if (!success)
		{
			curPageName = null;
		}
	}

	public bool CheckCurPageValid()
	{
		if (!string.IsNullOrEmpty(curPageName))
		{
			Page page = UIManager.GetPage(curPageName);
			if (page == null)
			{
				curPageName = null;
			}
			return page != null;
		}
		return false;
	}
}
