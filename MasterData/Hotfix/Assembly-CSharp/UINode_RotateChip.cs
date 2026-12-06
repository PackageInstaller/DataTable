using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

public class UINode_RotateChip : MonoBehaviour
{
	public GameObject uiObj_empty;

	public GameObject uiObj_noLoad;

	public UIWidget uiWidget_noLoad;

	public GameObject uiObj_loaded;

	public UIWidget uiWidget_loaded;

	public UI2DSprite sprite_icon;

	public GameObject uiObj_select;

	private Action _clickAction;

	public void RefreshData(int id, Action action)
	{
		_clickAction = action;
		GameData_RotationChip data = Singleton<DataHub>.Get().GetData<GameData_RotationChip>(id);
		if (data == null)
		{
			uiWidget_noLoad.alpha = 1f;
			uiWidget_loaded.alpha = 0f;
			GLMisc.SetActive(uiObj_noLoad, in_enable: true);
			GLMisc.SetActive(uiObj_loaded, in_enable: false);
			GLMisc.SetActive(uiObj_empty, in_enable: false);
			GLMisc.SetActive(sprite_icon, in_enable: false);
			return;
		}
		if (uiWidget_loaded.alpha == 0f)
		{
			GLMisc.PlayAnimations(transform, new List<string> { "UI_RotateActivityChip_RecordItem_Interact", "UI_RotateActivityChip_RecordItem_Loop" });
		}
		else
		{
			GLMisc.PlayAnimation(transform, "UI_RotateActivityChip_RecordItem_Loop");
		}
		uiWidget_loaded.alpha = 1f;
		GLMisc.SetActive(uiObj_noLoad, in_enable: false);
		GLMisc.SetActive(uiObj_loaded, in_enable: true);
		GLMisc.SetActive(uiObj_empty, in_enable: false);
		GLMisc.SetActive(sprite_icon, in_enable: true);
		GLMisc.SetUI2DSprite_RotateChip(sprite_icon, data.ChipPic);
	}

	public void RefreshEmpty()
	{
		_clickAction = null;
		GLMisc.SetActive(uiObj_noLoad, in_enable: false);
		GLMisc.SetActive(uiObj_loaded, in_enable: false);
		GLMisc.SetActive(uiObj_empty, in_enable: true);
	}

	public void RefreshSelect(bool select)
	{
		if (!(uiObj_select == null))
		{
			GLMisc.SetActive(uiObj_select, select);
			if (select)
			{
				GLMisc.PlayAnimation(transform, "UI_RotateActivityChip_RecordItem_Loop");
			}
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
