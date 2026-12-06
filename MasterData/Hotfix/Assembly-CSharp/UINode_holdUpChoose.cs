using System;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

public class UINode_holdUpChoose : MonoBehaviour
{
	public UILabel label_desc;

	public UILabel label_desc2;

	public Transform trans_select;

	public Transform trans_unselect;

	public GameObject uiObj_mask;

	public BoxCollider boxCollider;

	private Action _clickAction;

	public void RefreshData(GameData_HoldUpDialog data, Action action)
	{
		if (data != null)
		{
			_clickAction = action;
			GLMisc.SetText(label_desc, GLMisc.ReplaceSpace(data.DialogOptionText));
			GLMisc.SetText(label_desc2, GLMisc.ReplaceSpace(data.DialogOptionText));
			RefreshSelect(isSelect: false);
		}
	}

	public void RefreshSelect(bool isSelect)
	{
		GLMisc.SetActive(trans_select, isSelect);
		GLMisc.SetActive(trans_unselect, !isSelect);
	}

	public void RefreshMask(bool isMask)
	{
		boxCollider.enabled = !isMask;
		GLMisc.SetActive(uiObj_mask, isMask);
	}

	public void CallBack_ClickChoose()
	{
		_clickAction?.Invoke();
	}
}
