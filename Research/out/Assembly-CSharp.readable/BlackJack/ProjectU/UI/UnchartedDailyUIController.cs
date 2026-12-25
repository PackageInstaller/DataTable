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

	private void OnInitItem(GameObjectPool.PoolObjHolder p1)
	{
		UnchartedDailyTrainItemUIController p2 = InitItem(p1.obj);
		p1.AddComponent(p2);
	}

	protected UnchartedDailyTrainItemUIController InitItem(GameObject p1)
	{
		UnchartedDailyTrainItemUIController unchartedDailyTrainItemUIController = AddItemComponent(p1);
		if (unchartedDailyTrainItemUIController != null)
		{
			unchartedDailyTrainItemUIController.actionOnStartBtnClicked = OnStartBtnClicked;
			unchartedDailyTrainItemUIController.actionOnSweepBtnClicked = OnSweepBtnClicked;
			unchartedDailyTrainItemUIController.actionOnStartOrSweepError = OnStartOrSweepError;
		}
		return unchartedDailyTrainItemUIController;
	}

	protected void RefreshItemList(UnchartedGroupInfo p1, bool p2)
	{
		if (p2)
		{
			if (itemPool == null)
			{
				return;
			}
			itemPool.ReleaseAll();
			m_itemCtrlList.Clear();
		}
		if (p1 == null)
		{
			return;
		}
		int b = -1;
		int a = -1;
		int num = 0;
		p1.UpdateState();
		for (int i = 0; i < p1.itemInfoList.Count; i++)
		{
			if (!(p1.itemInfoList.get_Item(i) is UnchartedDailyGroupItemInfo { isOpened: not false } unchartedDailyGroupItemInfo))
			{
				continue;
			}
			UnchartedDailyTrainItemUIController unchartedDailyTrainItemUIController;
			if (p2)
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
				unchartedDailyTrainItemUIController.SetActiveSafely(p2: true);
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
		if (!p2)
		{
			for (int j = p1.itemInfoList.Count; j < m_itemCtrlList.Count; j++)
			{
				m_itemCtrlList.get_Item(j).SetActiveSafely(p2: false);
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

	private void OnSweepBtnClicked(UnchartedDailyGroupItemInfo p1)
	{
		if (actionOnSweepBtnClicked != null)
		{
			actionOnSweepBtnClicked(p1);
		}
	}

	private void OnStartBtnClicked(UnchartedDailyGroupItemInfo p1)
	{
		if (actionOnStartBtnClicked != null)
		{
			actionOnStartBtnClicked(p1);
		}
	}

	private void OnStartOrSweepError(int p1)
	{
		if (actionOnStartOrSweepError != null)
		{
			actionOnStartOrSweepError(p1);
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

	public virtual void PlayClose(Action p1)
	{
		p1?.Invoke();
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

	protected abstract UnchartedDailyTrainItemUIController AddItemComponent(GameObject p1);
}
