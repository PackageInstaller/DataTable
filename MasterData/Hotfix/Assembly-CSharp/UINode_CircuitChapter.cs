using System;
using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

public class UINode_CircuitChapter : MonoBehaviour
{
	public UILabel label_name;

	public GameObject uiObj_locked;

	public UILabel label_lockedDesc;

	private Action _clickAction;

	public void RefreshData(GameData_Circuit circuitData, Action action)
	{
		_clickAction = action;
		if (circuitData != null)
		{
			GLMisc.SetText(label_name, circuitData.Name);
			RefreshLockDesc(circuitData.OpenCondition);
		}
	}

	public void RefreshLock(int state)
	{
		GLMisc.SetActive(uiObj_locked, state == 1);
	}

	private void RefreshLockDesc(string condition)
	{
		if (!condition.IsNullOrEmpty())
		{
			List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(condition);
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i).x == 1)
				{
					GLMisc.SetText(label_lockedDesc, GLMisc.StringText("通关CHAPTER.{0}所有关卡后开放", list.get_Item(i).y.ToString()));
				}
			}
		}
		else
		{
			GLMisc.SetText(label_lockedDesc, "");
		}
	}

	public void CB_Click()
	{
		if (_clickAction != null)
		{
			_clickAction();
		}
	}
}
