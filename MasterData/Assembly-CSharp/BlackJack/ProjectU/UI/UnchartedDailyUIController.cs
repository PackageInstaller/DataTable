using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public abstract class UnchartedDailyUIController : UIControllerBase
{
	public Action<UnchartedDailyGroupItemInfo> actionOnStartBtnClicked;

	public Action<UnchartedDailyGroupItemInfo> actionOnSweepBtnClicked;

	public Action actionOnReturnBtnClicked;

	public Action actionOnExplainBtnClicked;

	public Action actionOnTeamButtonClick;

	public Action actionOnQuickButtonClick;

	public Action<int> actionOnStartOrSweepError;

	protected List<UnchartedDailyTrainItemUIController> m_itemCtrlList = new List<UnchartedDailyTrainItemUIController>();

	protected abstract GameObjectPool itemPool { get; }

	protected abstract ScrollRect scroll { get; }

	protected abstract CommonResourceGroupUIController resourceGroupCtrl { get; }

	protected abstract Button returnBtn { get; }

	protected abstract Button explainBtn { get; }

	protected abstract Button teamBtn { get; }

	protected abstract Button quickBtn { get; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		returnBtn.AddClickListener(OnReturnBtnClicked);
		explainBtn.AddClickListener(OnExplainBtnClicked);
		if ((bool)teamBtn)
		{
			teamBtn.AddClickListener(OnTeamButtonClick);
		}
		if ((bool)quickBtn)
		{
			quickBtn.AddClickListener(OnQuickBtnClick);
		}
		if (itemPool != null)
		{
			itemPool.Init(OnInitItem);
		}
	}

	private void OnInitItem(GameObjectPool.PoolObjHolder _1)
	{
		UnchartedDailyTrainItemUIController unchartedDailyTrainItemUIController = InitItem(_1.obj);
		_1.AddComponent(unchartedDailyTrainItemUIController);
	}

	protected UnchartedDailyTrainItemUIController InitItem(GameObject _1)
	{
		UnchartedDailyTrainItemUIController unchartedDailyTrainItemUIController = AddItemComponent(_1);
		if (unchartedDailyTrainItemUIController != null)
		{
			unchartedDailyTrainItemUIController.actionOnStartBtnClicked = OnStartBtnClicked;
			unchartedDailyTrainItemUIController.actionOnSweepBtnClicked = OnSweepBtnClicked;
			unchartedDailyTrainItemUIController.actionOnStartOrSweepError = OnStartOrSweepError;
		}
		return unchartedDailyTrainItemUIController;
	}

	protected void RefreshItemList(UnchartedGroupInfo _1, bool _1)
	{
		if (_1)
		{
			if (itemPool == null)
			{
				return;
			}
			itemPool.ReleaseAll();
			m_itemCtrlList.Clear();
		}
		if (_1 == null)
		{
			return;
		}
		int b = -1;
		int a = -1;
		int num = 0;
		_1.UpdateState();
		for (int i = 0; i < _1.itemInfoList.Count; i++)
		{
			if (!(_1.itemInfoList.get_Item(i) is UnchartedDailyGroupItemInfo { isOpened: not false } unchartedDailyGroupItemInfo))
			{
				continue;
			}
			UnchartedDailyTrainItemUIController unchartedDailyTrainItemUIController;
			if (_1)
			{
				unchartedDailyTrainItemUIController = itemPool.FetchComponent<UnchartedDailyTrainItemUIController>();
				m_itemCtrlList.Add(unchartedDailyTrainItemUIController);
			}
			else
			{
				if (i >= m_itemCtrlList.Count)
				{
					continue;
				}
				unchartedDailyTrainItemUIController = m_itemCtrlList.get_Item(i);
				unchartedDailyTrainItemUIController.SetActiveSafely(_1: true);
			}
			unchartedDailyTrainItemUIController.UpdateView(unchartedDailyGroupItemInfo);
			if (unchartedDailyGroupItemInfo.isUnlocked)
			{
				b = i;
			}
			if (unchartedDailyGroupItemInfo.isCompleted)
			{
				a = i;
			}
			num++;
		}
		if (!_1)
		{
			for (int j = _1.itemInfoList.Count; j < m_itemCtrlList.Count; j++)
			{
				m_itemCtrlList.get_Item(j).SetActiveSafely(_1: false);
			}
		}
		int num2 = Mathf.Min(a, b);
		if (num2 < 0)
		{
			num2 = Mathf.Max(a, b);
		}
		if (num2 >= 0)
		{
			UIUtility.SetNormalizeOfScrollIndex(scroll, num2, num);
		}
		else if (scroll != null)
		{
			scroll.verticalNormalizedPosition = 1f;
		}
	}

	private void OnSweepBtnClicked(UnchartedDailyGroupItemInfo _1)
	{
		if (actionOnSweepBtnClicked != null)
		{
			actionOnSweepBtnClicked(_1);
		}
	}

	private void OnStartBtnClicked(UnchartedDailyGroupItemInfo _1)
	{
		if (actionOnStartBtnClicked != null)
		{
			actionOnStartBtnClicked(_1);
		}
	}

	private void OnStartOrSweepError(int _1)
	{
		if (actionOnStartOrSweepError != null)
		{
			actionOnStartOrSweepError(_1);
		}
	}

	private void OnReturnBtnClicked()
	{
		if (actionOnReturnBtnClicked != null)
		{
			actionOnReturnBtnClicked();
		}
	}

	private void OnExplainBtnClicked()
	{
		if (actionOnExplainBtnClicked != null)
		{
			actionOnExplainBtnClicked();
		}
	}

	private void OnTeamButtonClick()
	{
		if (actionOnTeamButtonClick != null)
		{
			actionOnTeamButtonClick();
		}
	}

	private void OnQuickBtnClick()
	{
		if (actionOnQuickButtonClick != null)
		{
			actionOnQuickButtonClick();
		}
	}

	public virtual void PlayClose(Action _1)
	{
		_1?.Invoke();
	}

	public void RefreshTipState()
	{
		foreach (UnchartedDailyTrainItemUIController itemCtrl in m_itemCtrlList)
		{
			itemCtrl.RefreshByState();
		}
	}

	public void RefreshResourceGroup()
	{
		if (resourceGroupCtrl != null)
		{
			resourceGroupCtrl.UpdateAllCountText();
		}
	}

	protected abstract UnchartedDailyTrainItemUIController AddItemComponent(GameObject _1);
}
