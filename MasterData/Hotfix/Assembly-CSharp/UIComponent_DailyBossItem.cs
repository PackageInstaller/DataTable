using System;
using GameLogic.Helper;
using UnityEngine;

public class UIComponent_DailyBossItem : MonoBehaviour
{
	public Transform trans_select;

	public Transform trans_unselect;

	public UILabel label_selectNum;

	public UILabel label_lockNum;

	public UILabel label_unlockNum;

	public Transform trans_newRed;

	private Action _clickAction;

	public void RefreshData(bool isLock, int index, bool isSelect, Action action)
	{
		_clickAction = action;
		string intString = GetIntString(index + 1);
		GLMisc.SetText(label_selectNum, intString);
		GLMisc.SetText(label_lockNum, intString);
		GLMisc.SetText(label_unlockNum, intString);
		RefreshLock(isLock);
		RefreshSelect(isSelect);
	}

	public void RefreshLock(bool isLock)
	{
		GLMisc.SetActive(label_lockNum, isLock);
		GLMisc.SetActive(label_unlockNum, !isLock);
	}

	public void RefreshSelect(bool isSelect)
	{
		GLMisc.SetActive(trans_select, isSelect);
		GLMisc.SetActive(trans_unselect, !isSelect);
	}

	public void RefreshNewRed(bool isNew)
	{
		GLMisc.SetNewRedPoint(trans_newRed, isNew, 110, 95);
	}

	public void CallBack_ClickDailyBoosItem()
	{
		_clickAction?.Invoke();
	}

	private string GetIntString(int index)
	{
		if (index < 10)
		{
			return "0" + index;
		}
		return index.ToString();
	}
}
