using System;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

public class UINode_NewPlayerStageReward : MonoBehaviour
{
	public GameObject uiObj_got;

	public GameObject uiObj_canGet;

	public UILabel label_num;

	public UI2DSprite sprite_icon;

	public UI2DSprite sprite_line;

	private Action _clickAction;

	public void RefreshData(GameData_Item gameData_Item, int itemNum, float porgress, bool canGet, bool got, bool showName, Action action)
	{
		if (gameData_Item != null)
		{
			GLMisc.SetUI2DSprite_Item(sprite_icon, gameData_Item.icon);
			if (showName)
			{
				GLMisc.SetText(label_num, gameData_Item.name);
			}
			else
			{
				GLMisc.SetText(label_num, itemNum.ToString());
			}
			if (canGet)
			{
				GLMisc.SetActive(uiObj_got, in_enable: false);
				GLMisc.SetActive(uiObj_canGet, in_enable: true);
				GLMisc.SetActive(label_num, in_enable: true);
				GLMisc.SetActive(sprite_line, in_enable: true);
				GLMisc.PlayAnimationQueued(transform, "UI_Task_reward_Open");
				GLMisc.PlayAnimationQueued(transform, "UI_Task_reward_Loop");
			}
			else if (got)
			{
				GLMisc.SetActive(uiObj_got, in_enable: true);
				GLMisc.SetActive(uiObj_canGet, in_enable: false);
				GLMisc.SetActive(label_num, in_enable: false);
				GLMisc.SetActive(sprite_line, in_enable: true);
			}
			else
			{
				GLMisc.SetActive(uiObj_got, in_enable: false);
				GLMisc.SetActive(uiObj_canGet, in_enable: false);
				GLMisc.SetActive(label_num, in_enable: true);
				GLMisc.SetActive(sprite_line, in_enable: false);
			}
			_clickAction = action;
		}
	}

	public void CB_Click()
	{
		_clickAction?.Invoke();
	}
}
