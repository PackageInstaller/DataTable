using System;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_likeLevel : UIComponentBase
{
	public UILabel uiLabel_levelActive;

	public UILabel uiLabel_levelInactive;

	public GameObject uiObj_select;

	public GameObject uiObj_active;

	public GameObject uiObj_inactive;

	private Action<int> _click;

	private int _id;

	public override void Reset()
	{
		_click = null;
		_id = 0;
	}

	public override void DoClick()
	{
		base.DoClick();
		_click?.Invoke(_id);
	}

	public void RefreshData(int id, int level, Action<int> click = null)
	{
		_id = id;
		RefreshLevel(id);
		if (id > level)
		{
			GLMisc.SetActive(uiObj_active, in_enable: false);
			GLMisc.SetActive(uiObj_inactive, in_enable: true);
		}
		else
		{
			GLMisc.SetActive(uiObj_active, in_enable: true);
			GLMisc.SetActive(uiObj_inactive, in_enable: false);
		}
		_click = click;
	}

	public void RefreshLevel(int id)
	{
		uiLabel_levelActive.text = id.ToString();
		uiLabel_levelInactive.text = id.ToString();
	}

	public void RefreshSelect(int select)
	{
		GLMisc.SetActive(uiObj_select, select > 0 && select == _id);
	}
}
