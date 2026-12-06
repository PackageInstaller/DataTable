using System;
using GameLogic.Model;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_gmEntry : UIComponentBase
{
	[Header("图标")]
	public UI2DSprite uiSprite_icon;

	[Header("描述")]
	public UILabel uiLabel_desc;

	private Action _callback;

	public override void Reset()
	{
		uiSprite_icon.sprite2D = null;
		uiLabel_desc.text = string.Empty;
		_callback = null;
	}

	public override void DoClick()
	{
		base.DoClick();
		_callback?.Invoke();
	}

	public void RefreshData(GMEntry entry)
	{
	}
}
