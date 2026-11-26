using UnityEngine;
using UnityEngine.Events;

namespace Lens.Framework.UI;

[Binder(typeof(LTableViewSwipeableCell))]
public class LTableViewSwipeableCellBinder : LTableViewCellBinder
{
	public enum AttributeType
	{
		swipeGesture = 500003,
		onDragBegin = 510105,
		onDrag = 520105,
		onDragEnd = 530105
	}

	public override void SetBoolean(Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (!(mono == null))
		{
			LTableViewSwipeableCell lTableViewSwipeableCell = mono as LTableViewSwipeableCell;
			if (linkerType == 500003)
			{
				lTableViewSwipeableCell.swipeGesture = value;
			}
		}
	}

	public override void SetActionVector2(Object mono, int linkerType, UnityAction<Vector2> action)
	{
		base.SetActionVector2(mono, linkerType, action);
		if (!(mono == null))
		{
			LTableViewSwipeableCell lTableViewSwipeableCell = mono as LTableViewSwipeableCell;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.onDragBegin:
				lTableViewSwipeableCell.onDragBegin.AddListener(action);
				break;
			case AttributeType.onDrag:
				lTableViewSwipeableCell.onDrag.AddListener(action);
				break;
			case AttributeType.onDragEnd:
				lTableViewSwipeableCell.onDragEnd.AddListener(action);
				break;
			}
		}
	}

	public override void RemoveActionVector2(Object mono, int linkerType, UnityAction<Vector2> action)
	{
		base.RemoveActionVector2(mono, linkerType, action);
		if (!(mono == null))
		{
			LTableViewSwipeableCell lTableViewSwipeableCell = mono as LTableViewSwipeableCell;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.onDragBegin:
				lTableViewSwipeableCell.onDragBegin.RemoveListener(action);
				break;
			case AttributeType.onDrag:
				lTableViewSwipeableCell.onDrag.RemoveListener(action);
				break;
			case AttributeType.onDragEnd:
				lTableViewSwipeableCell.onDragEnd.RemoveListener(action);
				break;
			}
		}
	}

	public override void RemoveAllAction(Object mono)
	{
		base.RemoveAllAction(mono);
		if (!(mono == null))
		{
			LTableViewSwipeableCell obj = mono as LTableViewSwipeableCell;
			obj.onDragBegin.RemoveAllListeners();
			obj.onDrag.RemoveAllListeners();
			obj.onDragEnd.RemoveAllListeners();
		}
	}
}
