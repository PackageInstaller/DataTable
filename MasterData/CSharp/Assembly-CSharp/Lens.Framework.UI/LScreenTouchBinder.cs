using UnityEngine;
using UnityEngine.Events;

namespace Lens.Framework.UI;

[Binder(typeof(LScreenTouch))]
public class LScreenTouchBinder : BinderBase
{
	public enum AttributeType
	{
		enabled = 10003,
		onTouchCount = 20103
	}

	public override void SetBoolean(Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (!(mono == null))
		{
			LScreenTouch lScreenTouch = mono as LScreenTouch;
			if (linkerType == 10003)
			{
				lScreenTouch.enabled = value;
			}
		}
	}

	public override void SetActionInt32(Object mono, int linkerType, UnityAction<int> action)
	{
		base.SetActionInt32(mono, linkerType, action);
		if (!(mono == null))
		{
			LScreenTouch lScreenTouch = mono as LScreenTouch;
			if (linkerType == 20103)
			{
				lScreenTouch.onTouchCount.AddListener(action);
			}
		}
	}

	public override void RemoveActionInt32(Object mono, int linkerType, UnityAction<int> action)
	{
		if (!(mono == null))
		{
			LScreenTouch lScreenTouch = mono as LScreenTouch;
			if (linkerType == 20103)
			{
				lScreenTouch.onTouchCount.RemoveListener(action);
			}
		}
	}

	public override void RemoveAllAction(Object mono)
	{
		if (!(mono == null))
		{
			(mono as LScreenTouch).onTouchCount.RemoveAllListeners();
		}
	}
}
