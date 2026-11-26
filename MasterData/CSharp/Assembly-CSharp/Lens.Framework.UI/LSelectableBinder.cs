using UnityEngine;
using UnityEngine.Events;

namespace Lens.Framework.UI;

[Binder(typeof(LSelectable))]
public class LSelectableBinder : BinderBase
{
	public enum AttributeType
	{
		onSelected = 1000100,
		onDeselected = 1010100
	}

	public override void SetAction(Object mono, int linkerType, UnityAction action)
	{
		base.SetAction(mono, linkerType, action);
		if (!(mono == null) && mono is LSelectable lSelectable)
		{
			switch ((AttributeType)linkerType)
			{
			case AttributeType.onSelected:
				lSelectable.onSelected.AddListener(action);
				break;
			case AttributeType.onDeselected:
				lSelectable.onDeselected.AddListener(action);
				break;
			}
		}
	}

	public override void RemoveAction(Object mono, int linkerType, UnityAction action)
	{
		base.RemoveAction(mono, linkerType, action);
		if (!(mono == null) && mono is LSelectable lSelectable)
		{
			switch ((AttributeType)linkerType)
			{
			case AttributeType.onSelected:
				lSelectable.onSelected.RemoveListener(action);
				break;
			case AttributeType.onDeselected:
				lSelectable.onDeselected.RemoveListener(action);
				break;
			}
		}
	}

	public override void RemoveAllAction(Object mono)
	{
		base.RemoveAllAction(mono);
		if (!(mono == null))
		{
			_ = mono is LSelectable;
		}
	}
}
