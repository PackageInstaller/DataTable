using System;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

public class UINode_RotateChipDetail : MonoBehaviour
{
	public UI2DSprite sprite_icon;

	public UI2DSprite sprite_iconBg;

	public UI2DSprite sprite_pointLeft;

	public UI2DSprite sprite_pointRight;

	public UILabel label_name;

	public UILabel label_desc;

	public UI2DSprite sprite_bg;

	public GameObject uiObj_selct;

	public GameObject uiObj_loaded;

	private Action _clickAction;

	public void RefreshData(GameData_RotationChip rotationChip, Action action)
	{
		_clickAction = action;
		if (rotationChip != null)
		{
			GLMisc.SetText(label_name, rotationChip.ChipName);
			GLMisc.SetText(label_desc, rotationChip.ChipDes);
			if (rotationChip.SlotId == 1)
			{
				GLMisc.SetUI2DSprite_RotateActivity(sprite_iconBg, "pic_唱片特殊载入方");
			}
			else
			{
				GLMisc.SetUI2DSprite_RotateActivity(sprite_iconBg, "pic_唱片普通载入方");
			}
			GLMisc.SetUI2DSprite_RotateChip(sprite_icon, rotationChip.ChipPic);
		}
	}

	public void RefreshState(bool select, bool loaded)
	{
		if (loaded)
		{
			GLMisc.SetColor(label_name, CommonColor.C_BLACK);
			GLMisc.SetColor(label_desc, CommonColor.C_BLACK);
			GLMisc.SetColor(sprite_bg, CommonColor.C_FFFFFF);
			GLMisc.SetActive(uiObj_loaded, in_enable: true);
		}
		else
		{
			GLMisc.SetColor(label_name, CommonColor.C_FFFFFF);
			GLMisc.SetColor(label_desc, CommonColor.C_FFFFFF);
			GLMisc.SetColor(sprite_bg, CommonColor.C_BLACK);
			GLMisc.SetActive(uiObj_loaded, in_enable: false);
		}
		GLMisc.SetActive(uiObj_selct, select);
		GLMisc.SetActive(sprite_pointLeft, select | loaded);
		GLMisc.SetActive(sprite_pointRight, select | loaded);
	}

	public void CB_Click()
	{
		if (_clickAction != null)
		{
			_clickAction();
		}
	}
}
