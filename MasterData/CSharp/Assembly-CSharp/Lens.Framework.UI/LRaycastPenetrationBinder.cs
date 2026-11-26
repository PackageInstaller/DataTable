using Lens.Framework.Extension;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Framework.UI;

[Binder(typeof(LRaycastPenetration))]
public class LRaycastPenetrationBinder : BinderBase
{
	public enum AttributeType
	{
		onDown = 10100,
		setRectTransform = 20012,
		setOtherAreaResist = 30003
	}

	public override void SetAction(Object mono, int linkerType, UnityAction action)
	{
		base.SetAction(mono, linkerType, action);
		if (!(mono == null))
		{
			LRaycastPenetration lRaycastPenetration = mono as LRaycastPenetration;
			if (linkerType == 10100)
			{
				lRaycastPenetration.onDown.AddListener(action);
			}
		}
	}

	public override void SetSystemObject(Object mono, int linkerType, object value, bool ignoreRefresh = false)
	{
		base.SetSystemObject(mono, linkerType, value, ignoreRefresh);
		if (!(mono == null))
		{
			LRaycastPenetration lRaycastPenetration = mono as LRaycastPenetration;
			if (linkerType == 20012)
			{
				lRaycastPenetration.filtration = (value.IsNull() ? null : ((RectTransform)value));
			}
		}
	}

	public override void SetBoolean(Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (!(mono == null))
		{
			LRaycastPenetration lRaycastPenetration = mono as LRaycastPenetration;
			if (linkerType == 30003)
			{
				lRaycastPenetration.isOtherAreaResist = value;
			}
		}
	}

	public override void RemoveAction(Object mono, int linkerType, UnityAction action)
	{
		if (!(mono == null))
		{
			LRaycastPenetration lRaycastPenetration = mono as LRaycastPenetration;
			if (linkerType == 10100)
			{
				lRaycastPenetration.onDown.RemoveListener(action);
			}
		}
	}

	public override void RemoveAllAction(Object mono)
	{
		if (!(mono == null))
		{
			(mono as LRaycastPenetration).onDown.RemoveAllListeners();
		}
	}
}
