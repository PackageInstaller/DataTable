using System;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_suitGroup : UIComponentBase
{
	public GameObject uiObj_all;

	public GameObject uiObj_group;

	public UILabel uiLabel_name;

	public UILabel uiLabel_count;

	public UI2DSprite uiSprite_icon;

	private Action<GameObject> _callback;

	public override void Reset()
	{
	}

	public override void DoClick()
	{
		base.DoClick();
		_callback?.Invoke(gameObject);
	}

	public void RefreshData(CompSuitGroupData comData, Action<GameObject> callback = null)
	{
		if (comData.Valid())
		{
			if (comData.all)
			{
				GLMisc.SetActive(uiObj_all, in_enable: true);
				GLMisc.SetActive(uiObj_group, in_enable: false);
				RefreshCount(comData.ownCount);
			}
			else
			{
				GLMisc.SetActive(uiObj_all, in_enable: false);
				GLMisc.SetActive(uiObj_group, in_enable: true);
				RefreshName(comData.Group.name);
				RefreshCount(comData.ownCount);
				RefreshIcon(comData.Group.icon);
			}
		}
		_callback = callback;
	}

	public void RefreshDataIcon(CompSuitGroupData comData, Action<GameObject> callback = null)
	{
		if (comData.Valid())
		{
			RefreshName(string.Empty);
			RefreshCount(-1);
			RefreshIcon(comData.Group.icon);
		}
		_callback = callback;
	}

	public void RefreshName(string name)
	{
		uiLabel_name.text = name;
	}

	public void RefreshCount(int count)
	{
		if (count >= 0)
		{
			uiLabel_count.text = count.ToString();
		}
		else
		{
			uiLabel_count.text = string.Empty;
		}
	}

	public void RefreshIcon(string icon)
	{
	}
}
