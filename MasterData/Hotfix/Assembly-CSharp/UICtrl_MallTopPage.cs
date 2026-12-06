using GameLogic.UI;
using UnityEngine;

public class UICtrl_MallTopPage : MonoBehaviour
{
	private static readonly int ITEM_LENGTH = 1080;

	public UIScrollView scrollView;

	public DEffect_Toggle dEffect_Toggle;

	public CommonLoopScrollList commonLoopScroll;

	private int _pageCount = 2;

	public void InitTopPage()
	{
		commonLoopScroll.refreshFunc = RefreshItem;
		commonLoopScroll.RefreshList(_pageCount);
	}

	private void RefreshItem(int dataIndex, Transform itemTrans)
	{
		Component_TopItem component = itemTrans.GetComponent<Component_TopItem>();
		if (!(component == null))
		{
			if (dataIndex == 0)
			{
				component.RefreshMonthCard();
			}
			else
			{
				component.RefreshNewPlayer();
			}
		}
	}

	public void CallBack_SweepLeftPage()
	{
		int curIndex = GetCurIndex();
		SpringToIndex(curIndex - 1);
		SwitchPoint(curIndex - 1);
	}

	public void CallBack_SweepRightPage()
	{
		int curIndex = GetCurIndex();
		SpringToIndex(curIndex + 1);
		SwitchPoint(curIndex + 1);
	}

	public void CallBack_DragFinished()
	{
		int curIndex = GetCurIndex();
		SpringToIndex(curIndex);
		SwitchPoint(curIndex);
	}

	private int GetCurIndex()
	{
		return Mathf.RoundToInt(commonLoopScroll.uiPanel.clipOffset.x / (float)ITEM_LENGTH);
	}

	private void SpringToIndex(int index)
	{
		SpringPanel.Begin(scrollView.gameObject, new Vector3(-index * ITEM_LENGTH, 0f), 16f);
	}

	private void SwitchPoint(int index)
	{
		int num = index % _pageCount;
		if (num < 0)
		{
			num += _pageCount;
		}
		dEffect_Toggle.SwitchTo(num);
	}
}
