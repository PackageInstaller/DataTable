using System;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public class ImageItem
{
	[SerializeField]
	protected Sprite _icon;

	public Sprite icon
	{
		get
		{
			return _icon;
		}
		set
		{
			_icon = value;
		}
	}

	private ImageItem(Sprite Icon)
	{
		_icon = Icon;
	}

	private ImageItem()
		: this(null)
	{
	}
}
