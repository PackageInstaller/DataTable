using System;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

public class UIComponent_GuideBookItem : MonoBehaviour
{
	public Transform trans_select;

	public Transform trans_unselect;

	public UILabel label_selectName;

	public UILabel label_unselectName;

	public Transform trans_redPoint;

	private Action _click;

	public void RefreshData(GameData_GuideBook bookData, Action click = null)
	{
		if (bookData != null)
		{
			GLMisc.SetText(label_selectName, bookData.Name);
			GLMisc.SetText(label_unselectName, bookData.Name);
			_click = click;
		}
	}

	public void RefreshSelect(bool select)
	{
		GLMisc.SetActive(trans_select, select);
		GLMisc.SetActive(trans_unselect, !select);
	}

	public void RefreshRedPoint(bool isRed)
	{
		GLMisc.SetRedPoint(trans_redPoint, isRed, 420, 54);
	}

	public void CallBack_ClickItem()
	{
		_click?.Invoke();
	}
}
