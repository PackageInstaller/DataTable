using System;
using Cysharp.Threading.Tasks;
using Lens.Gameplay.UI.Util;

namespace Azur.Gameplay.UI;

public sealed class UIStackGroup : UIGroupBase
{
	private const int SORTINGORDERSPACE = 10;

	private bool m_backToPageBelowFirstExclusiveAboveRootInProgress;

	private Action<bool> m_backToPageBelowFirstExclusiveAboveRootCallback;

	public override GroupConfig config { get; } = new GroupConfig
	{
		openMask = true
	};

	public int memoryWeight => GetMemoryWeight();

	protected override UniTask InternalCloseAsync(ScriptablePageMode mode, bool isTop, bool isTransition, bool isBackTo = false)
	{
		bool flag = mode.config.mode == EUIMode.Exclusive && IsPageOnTop(mode.page);
		UniTask result = base.InternalCloseAsync(mode, isTop, isTransition, isBackTo);
		if (!isInBackAllFlag && (isTop | flag) && top != null && ((top.status != EUIStatus.Showed) | flag) && !LoginResCheckSession.ShouldSuppressStackAutoShowHiddenTop(top.config.name, top.status))
		{
			TransitionShowOrHideAll(showOrHide: true, null, 1);
		}
		return result;
	}

	public override void RefreshSortingOrder()
	{
		int num = 0;
		for (int i = 0; i < dataList.Count; i++)
		{
			num += 10;
			dataList.get_Item(i).SetOrder(num);
		}
		UIManager.RefreshLSortingOrder();
	}

	public int GetMemoryWeight()
	{
		int num = 0;
		for (int i = 1; i < dataList.Count; i++)
		{
			ScriptablePageMode scriptablePageMode = dataList.get_Item(i);
			if (scriptablePageMode.config.mode == EUIMode.Coexist)
			{
				continue;
			}
			if (scriptablePageMode.status == EUIStatus.None)
			{
				num += UIManager.recorder.GetPageDefaultMemoryWeight();
				continue;
			}
			int num2 = dataList.get_Item(i).config.memoryWeight;
			if (num2 > 0)
			{
				if (scriptablePageMode.config.displayMode == EUIDisplay.SceneUI && (scriptablePageMode.status == EUIStatus.Hide || scriptablePageMode.status == EUIStatus.Closed))
				{
					num2 = UIManager.recorder.GetSceneUIDefaultMemoryWeight();
				}
			}
			else
			{
				num2 = UIManager.recorder.GetPageDefaultMemoryWeight();
			}
			num += num2;
		}
		return num;
	}

	public bool IsMemoryWeightOverLimit(int maxWeight = 0)
	{
		if (maxWeight < 0)
		{
			return false;
		}
		return GetMemoryWeight() > maxWeight;
	}

	public void BackToMemoryWeight(int maxWeight = 0)
	{
		if (dataList.Count > 1)
		{
			isInBackAllFlag = true;
			while (memoryWeight > maxWeight && rootNext != null)
			{
				CloseAsync(rootNext.config, null, isTransition: false, isBackTo: true).Forget();
			}
			isInBackAllFlag = false;
		}
	}

	public void BackToPageBelowFirstExclusiveAboveRoot(Action<bool> callback = null)
	{
		m_backToPageBelowFirstExclusiveAboveRootCallback = (Action<bool>)Delegate.Combine(m_backToPageBelowFirstExclusiveAboveRootCallback, callback);
		if (!m_backToPageBelowFirstExclusiveAboveRootInProgress)
		{
			BackToPageBelowFirstExclusiveAboveRootInternal();
		}
	}

	private void BackToPageBelowFirstExclusiveAboveRootInternal()
	{
		m_backToPageBelowFirstExclusiveAboveRootInProgress = true;
		bool obj = false;
		try
		{
			ScriptablePageMode scriptablePageMode = null;
			for (int i = 1; i < dataList.Count; i++)
			{
				if (dataList.get_Item(i).config.mode == EUIMode.Exclusive)
				{
					scriptablePageMode = dataList.get_Item(i);
					break;
				}
			}
			if (scriptablePageMode == null)
			{
				obj = true;
				return;
			}
			BackToPage(scriptablePageMode.name, closeSelf: true);
			OnTopUIChange();
			if (top != null)
			{
				TransitionShowOrHideAll(showOrHide: true, null, 1);
			}
			obj = true;
		}
		finally
		{
			m_backToPageBelowFirstExclusiveAboveRootInProgress = false;
			Action<bool> backToPageBelowFirstExclusiveAboveRootCallback = m_backToPageBelowFirstExclusiveAboveRootCallback;
			m_backToPageBelowFirstExclusiveAboveRootCallback = null;
			backToPageBelowFirstExclusiveAboveRootCallback?.Invoke(obj);
		}
	}

	public void CloseMidStackPages(string topName = "")
	{
		if (dataList.Count <= 2)
		{
			return;
		}
		isInBackAllFlag = true;
		bool flag = false;
		int num = ((topName != string.Empty) ? 1 : 2);
		for (int num2 = dataList.Count - num; num2 > 0; num2--)
		{
			PageConfig pageConfig = dataList.get_Item(num2).config;
			if (!flag && topName != string.Empty)
			{
				if (!(pageConfig.name != topName))
				{
					flag = true;
				}
			}
			else
			{
				CloseAsync(pageConfig, null, isTransition: false, isBackTo: true).Forget();
			}
		}
		isInBackAllFlag = false;
	}
}
