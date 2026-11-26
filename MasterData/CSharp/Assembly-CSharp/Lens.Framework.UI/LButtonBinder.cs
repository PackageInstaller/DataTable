using UnityEngine;
using UnityEngine.Events;

namespace Lens.Framework.UI;

[Binder(typeof(LButton))]
public class LButtonBinder : LSelectableBinder
{
	public new enum AttributeType
	{
		onClick = 10100,
		onDoubleClick = 20100,
		onLongClick = 30100,
		onLongPress = 40100,
		onDown = 50100,
		onUp = 60100,
		interactable = 70003,
		enabled = 80003,
		onPointEnter = 90100,
		onPointExit = 100100
	}

	public override void SetAction(Object mono, int linkerType, UnityAction action)
	{
		base.SetAction(mono, linkerType, action);
		if (!(mono == null))
		{
			LButton lButton = mono as LButton;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.onClick:
				lButton.onClick.AddListener(action);
				break;
			case AttributeType.onDoubleClick:
				lButton.onDoubleClick.AddListener(action);
				break;
			case AttributeType.onLongClick:
				lButton.onLongClick.AddListener(action);
				break;
			case AttributeType.onLongPress:
				lButton.onLongPress.AddListener(action);
				break;
			case AttributeType.onDown:
				lButton.onDown.AddListener(action);
				break;
			case AttributeType.onUp:
				lButton.onUp.AddListener(action);
				break;
			case AttributeType.onPointEnter:
				lButton.onPointerEnter.AddListener(action);
				break;
			case AttributeType.onPointExit:
				lButton.onPointerExit.AddListener(action);
				break;
			}
		}
	}

	public override void RemoveAction(Object mono, int linkerType, UnityAction action)
	{
		base.RemoveAction(mono, linkerType, action);
		if (!(mono == null))
		{
			LButton lButton = mono as LButton;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.onClick:
				lButton.onClick.RemoveListener(action);
				break;
			case AttributeType.onDoubleClick:
				lButton.onDoubleClick.RemoveListener(action);
				break;
			case AttributeType.onLongClick:
				lButton.onLongClick.RemoveListener(action);
				break;
			case AttributeType.onLongPress:
				lButton.onLongPress.RemoveListener(action);
				break;
			case AttributeType.onDown:
				lButton.onDown.RemoveListener(action);
				break;
			case AttributeType.onUp:
				lButton.onUp.RemoveListener(action);
				break;
			case AttributeType.onPointEnter:
				lButton.onPointerEnter.RemoveListener(action);
				break;
			case AttributeType.onPointExit:
				lButton.onPointerExit.RemoveListener(action);
				break;
			}
		}
	}

	public override void SetBoolean(Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (!(mono == null))
		{
			LButton lButton = mono as LButton;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.interactable:
				lButton.interactable = value;
				break;
			case AttributeType.enabled:
				lButton.enabled = value;
				break;
			}
		}
	}

	public override void RemoveAllAction(Object mono)
	{
		if (!(mono == null))
		{
			LButton obj = mono as LButton;
			obj.onClick.RemoveAllListeners();
			obj.onDoubleClick.RemoveAllListeners();
			obj.onLongClick.RemoveAllListeners();
			obj.onLongPress.RemoveAllListeners();
			obj.onDown.RemoveAllListeners();
			obj.onUp.RemoveAllListeners();
			obj.onPointerEnter.RemoveAllListeners();
			obj.onPointerExit.RemoveAllListeners();
			base.RemoveAllAction(mono);
		}
	}
}
