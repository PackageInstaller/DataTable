using UnityEngine;
using UnityEngine.Events;

namespace Lens.Framework.UI;

[Binder(typeof(LDragButton))]
public class LDragButtonBinder : LButtonBinder
{
	public new enum AttributeType
	{
		onDragBegin = 500105,
		onDrag = 510105,
		onDragEnd = 520105,
		moveOnDrag = 530003,
		blockRayCastsWhenDrag = 540003,
		moveSelf = 550003,
		dropIndex = 560004
	}

	public override void SetInt32(Object mono, int linkerType, int val)
	{
		base.SetInt32(mono, linkerType, val);
		if (!(mono == null))
		{
			LDragButton lDragButton = mono as LDragButton;
			if (linkerType == 560004)
			{
				lDragButton.DropIndex = val;
			}
		}
	}

	public override void SetAction(Object mono, int linkerType, UnityAction action)
	{
		base.SetAction(mono, linkerType, action);
	}

	public override void RemoveAction(Object mono, int linkerType, UnityAction action)
	{
		base.RemoveAction(mono, linkerType, action);
	}

	public override void SetActionVector2(Object mono, int linkerType, UnityAction<Vector2> action)
	{
		base.SetActionVector2(mono, linkerType, action);
		if (!(mono == null))
		{
			LDragButton lDragButton = mono as LDragButton;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.onDragBegin:
				lDragButton.onDragBegin.AddListener(action);
				break;
			case AttributeType.onDrag:
				lDragButton.onDrag.AddListener(action);
				break;
			case AttributeType.onDragEnd:
				lDragButton.onDragEnd.AddListener(action);
				break;
			}
		}
	}

	public override void RemoveActionVector2(Object mono, int linkerType, UnityAction<Vector2> action)
	{
		base.RemoveActionVector2(mono, linkerType, action);
		if (!(mono == null))
		{
			LDragButton lDragButton = mono as LDragButton;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.onDragBegin:
				lDragButton.onDragBegin.RemoveListener(action);
				break;
			case AttributeType.onDrag:
				lDragButton.onDrag.RemoveListener(action);
				break;
			case AttributeType.onDragEnd:
				lDragButton.onDragEnd.RemoveListener(action);
				break;
			}
		}
	}

	public override void SetBoolean(Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (!(mono == null))
		{
			LDragButton lDragButton = mono as LDragButton;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.moveOnDrag:
				lDragButton.moveWithDrag = value;
				break;
			case AttributeType.blockRayCastsWhenDrag:
				lDragButton.blockRayCastWhenDrag = value;
				break;
			case AttributeType.moveSelf:
				lDragButton.moveSelf = value;
				break;
			}
		}
	}

	public override void RemoveAllAction(Object mono)
	{
		base.RemoveAllAction(mono);
		if (!(mono == null))
		{
			LDragButton obj = mono as LDragButton;
			obj.onDrag.RemoveAllListeners();
			obj.onDragEnd.RemoveAllListeners();
			obj.onDragBegin.RemoveAllListeners();
		}
	}
}
