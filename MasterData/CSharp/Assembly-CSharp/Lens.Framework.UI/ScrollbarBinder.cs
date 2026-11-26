using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[Binder(typeof(Scrollbar))]
public class ScrollbarBinder : BinderBase
{
	public enum AttributeType
	{
		value = 10006,
		size = 20006,
		numberOfSteps = 30004,
		onValueChanged = 40102,
		interactable = 50003,
		enabled = 60006
	}

	public override void SetSingle(Object mono, int linkerType, float value)
	{
		base.SetSingle(mono, linkerType, value);
		if (!(mono == null))
		{
			Scrollbar scrollbar = mono as Scrollbar;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.value:
				scrollbar.value = value;
				break;
			case AttributeType.size:
				scrollbar.size = value;
				break;
			}
		}
	}

	public override void SetInt32(Object mono, int linkerType, int value)
	{
		base.SetInt32(mono, linkerType, value);
		if (!(mono == null))
		{
			Scrollbar scrollbar = mono as Scrollbar;
			if (linkerType == 30004)
			{
				scrollbar.numberOfSteps = value;
			}
		}
	}

	public override void SetActionSingle(Object mono, int linkerType, UnityAction<float> action)
	{
		base.SetActionSingle(mono, linkerType, action);
		if (!(mono == null))
		{
			Scrollbar scrollbar = mono as Scrollbar;
			if (linkerType == 40102)
			{
				scrollbar.onValueChanged.AddListener(action);
			}
		}
	}

	public override void RemoveActionSingle(Object mono, int linkerType, UnityAction<float> action)
	{
		if (!(mono == null))
		{
			Scrollbar scrollbar = mono as Scrollbar;
			if (linkerType == 40102)
			{
				scrollbar.onValueChanged.RemoveListener(action);
			}
		}
	}

	public override void SetBoolean(Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (!(mono == null))
		{
			Scrollbar scrollbar = mono as Scrollbar;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.interactable:
				scrollbar.interactable = value;
				break;
			case AttributeType.enabled:
				scrollbar.enabled = value;
				break;
			}
		}
	}

	public override void RemoveAllAction(Object mono)
	{
		if (!(mono == null))
		{
			(mono as Scrollbar).onValueChanged.RemoveAllListeners();
		}
	}
}
