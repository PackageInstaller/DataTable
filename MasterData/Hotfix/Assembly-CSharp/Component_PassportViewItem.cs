using System;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class Component_PassportViewItem : MonoBehaviour
{
	public UI2DSprite sprite_core;

	public GameObject uiObj_select;

	private Action _clickAction;

	private int _id;

	public int ID => _id;

	public void RefreshData(GameData_Item data, Action action)
	{
		if (data != null)
		{
			_id = data.ID;
			_clickAction = action;
			sprite_core.sprite2D = MonoSingleton<UIAtlasMgr>.Get().WeaponIcon.GetSprite(data.icon);
			RefreshSelect(isSelect: false);
		}
	}

	public void RefreshSelect(bool isSelect)
	{
		GLMisc.SetActive(uiObj_select, isSelect);
	}

	public void CB_ClickItem()
	{
		_clickAction?.Invoke();
	}
}
