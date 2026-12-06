using System;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_portrait : MonoBehaviour
{
	public Transform trans_empty;

	public Transform trans_lock;

	public Transform trans_select;

	public Transform trans_unselect;

	public Transform trans_portrait;

	public UI2DSprite sprite_portrait;

	public Transform trans_box;

	public UI2DSprite sprite_box;

	public BoxCollider boxCollider;

	public GameObject uiObj_timeLimit;

	public GameObject uiObj_expire;

	private Action _clickAction;

	public void RefreshData(GameData_Portrait portrait, bool isHave, Action action)
	{
		if (portrait != null)
		{
			_clickAction = action;
			if (portrait.type == 0)
			{
				GLMisc.SetActive(trans_portrait, in_enable: true);
				GLMisc.SetActive(trans_box, in_enable: false);
				GLMisc.SetUI2DSprite(sprite_portrait, MonoSingleton<UIAtlasMgr>.Get().PortraitPlayer.GetSprite(portrait.res));
			}
			else
			{
				GLMisc.SetActive(trans_portrait, in_enable: false);
				GLMisc.SetActive(trans_box, in_enable: true);
				GLMisc.SetUI2DSprite(sprite_box, MonoSingleton<UIAtlasMgr>.Get().PortraitPlayer.GetSprite(portrait.res));
			}
			GLMisc.SetActive(trans_lock, !isHave);
			boxCollider.enabled = true;
		}
	}

	public void RefreshSelect(bool isSelect)
	{
		GLMisc.SetActive(trans_select, isSelect);
	}

	public void RefreshTimeLimit(bool isLimit)
	{
		GLMisc.SetActive(uiObj_timeLimit, isLimit);
	}

	public void RefreshExpire(bool isExpire)
	{
		GLMisc.SetActive(uiObj_expire, isExpire);
	}

	public void RefreshEmpty()
	{
		GLMisc.SetActive(trans_empty, in_enable: true);
		GLMisc.SetActive(trans_lock, in_enable: false);
		GLMisc.SetActive(trans_select, in_enable: false);
		GLMisc.SetActive(trans_unselect, in_enable: false);
		GLMisc.SetActive(trans_portrait, in_enable: false);
		GLMisc.SetActive(trans_box, in_enable: false);
		GLMisc.SetActive(uiObj_timeLimit, in_enable: false);
		GLMisc.SetActive(uiObj_expire, in_enable: false);
		boxCollider.enabled = false;
	}

	public void CB_Click()
	{
		_clickAction?.Invoke();
	}
}
