using System;
using GameLogic.Helper;
using UnityEngine;

public class UIComponent_RogueEvent : MonoBehaviour
{
	public UILabel label_title;

	public UILabel label_desc;

	public Transform trans_select;

	public Transform trans_unselect;

	private Action _clickAction;

	public void RefreshEvent(string title, string desc, Action action)
	{
		_clickAction = action;
		GLMisc.SetText(label_title, GLMisc.ReplaceSpace(title));
		GLMisc.SetText(label_desc, GLMisc.ReplaceSpace(desc));
		RefreshSelect(isSelect: false);
	}

	public void RefreshSelect(bool isSelect)
	{
		GLMisc.SetActive(trans_select, isSelect);
		GLMisc.SetActive(trans_unselect, !isSelect);
		if (isSelect)
		{
			label_title.color = CommonColor.C_FF8560;
		}
		else
		{
			label_title.color = CommonColor.C_FFFFFF;
		}
	}

	public void CallBack_ClickChoose()
	{
		_clickAction?.Invoke();
	}
}
