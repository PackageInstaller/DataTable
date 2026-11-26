using UnityEngine;
using UnityEngine.Events;

namespace Lens.Framework.UI;

[Binder(typeof(LToggle))]
public class LToggleBinder : BinderBase
{
	public enum AttributeType
	{
		onValueChanged = 10101,
		on = 20100,
		off = 30100,
		isOn = 40003,
		interactable = 50003,
		enabled = 60003
	}

	public override void SetActionBoolean(Object mono, int linkerType, UnityAction<bool> action)
	{
		base.SetActionBoolean(mono, linkerType, action);
		if (!(mono == null))
		{
			LToggle lToggle = mono as LToggle;
			if (linkerType == 10101)
			{
				lToggle.onValueChanged.AddListener(action);
			}
		}
	}

	public override void RemoveActionBoolean(Object mono, int linkerType, UnityAction<bool> action)
	{
		if (!(mono == null))
		{
			LToggle lToggle = mono as LToggle;
			if (linkerType == 10101)
			{
				lToggle.onValueChanged.RemoveListener(action);
			}
		}
	}

	public override void SetAction(Object mono, int linkerType, UnityAction action)
	{
		base.SetAction(mono, linkerType, action);
		if (!(mono == null))
		{
			LToggle lToggle = mono as LToggle;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.on:
				lToggle.on.AddListener(action);
				break;
			case AttributeType.off:
				lToggle.off.AddListener(action);
				break;
			}
		}
	}

	public override void RemoveAction(Object mono, int linkerType, UnityAction action)
	{
		if (!(mono == null))
		{
			LToggle lToggle = mono as LToggle;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.on:
				lToggle.on.RemoveListener(action);
				break;
			case AttributeType.off:
				lToggle.off.RemoveListener(action);
				break;
			}
		}
	}

	public override void SetBoolean(Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (!(mono == null))
		{
			LToggle lToggle = mono as LToggle;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.isOn:
				lToggle.isOn = value;
				break;
			case AttributeType.interactable:
				lToggle.interactable = value;
				break;
			case AttributeType.enabled:
				lToggle.enabled = value;
				break;
			}
		}
	}

	public override void RemoveAllAction(Object mono)
	{
		if (!(mono == null))
		{
			LToggle obj = mono as LToggle;
			obj.onValueChanged.RemoveAllListeners();
			obj.on.RemoveAllListeners();
			obj.off.RemoveAllListeners();
		}
	}
}
