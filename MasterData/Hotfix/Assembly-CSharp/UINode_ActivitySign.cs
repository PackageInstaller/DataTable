using System;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

public class UINode_ActivitySign : MonoBehaviour
{
	public UI2DSprite sprite_icon;

	public UILabel label_num;

	public GameObject uiObj_getted;

	public GameObject uiObj_canGet;

	private Action _clickAction;

	public void RefreshData(GameData_Item data, int cItemNum, Action click)
	{
		_clickAction = click;
		if (data != null)
		{
			GLMisc.SetUI2DSprite_Item(sprite_icon, data.icon);
			GLMisc.SetText(label_num, cItemNum.ToString());
		}
	}

	public void RefreshState(bool getted, bool canGet)
	{
		if (getted)
		{
			GLMisc.SetActive(uiObj_canGet, in_enable: false);
			GLMisc.SetActive(uiObj_getted, in_enable: true);
		}
		else
		{
			GLMisc.SetActive(uiObj_canGet, canGet);
			GLMisc.SetActive(uiObj_getted, in_enable: false);
		}
	}

	public void CB_ClickItem()
	{
		_clickAction?.Invoke();
	}
}
