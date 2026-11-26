using UnityEngine;
using UnityEngine.Events;

namespace Lens.Framework.UI;

[Binder(typeof(LDropDown))]
public class LDropDownBinder : BinderBase
{
	public enum AttributeType
	{
		onValueChanged = 10103,
		alphaFadeSpeed = 20006,
		value = 30004,
		interactable = 40003,
		enabled = 50003
	}

	public override void SetActionInt32(Object mono, int linkerType, UnityAction<int> action)
	{
		base.SetActionInt32(mono, linkerType, action);
		if (!(mono == null))
		{
			LDropDown lDropDown = mono as LDropDown;
			if (linkerType == 10103)
			{
				lDropDown.onValueChanged.AddListener(action);
			}
		}
	}

	public override void RemoveActionInt32(Object mono, int linkerType, UnityAction<int> action)
	{
		if (!(mono == null))
		{
			LDropDown lDropDown = mono as LDropDown;
			if (linkerType == 10103)
			{
				lDropDown.onValueChanged.RemoveListener(action);
			}
		}
	}

	public override void SetSingle(Object mono, int linkerType, float value)
	{
		base.SetSingle(mono, linkerType, value);
		if (!(mono == null))
		{
			LDropDown lDropDown = mono as LDropDown;
			if (linkerType == 20006)
			{
				lDropDown.alphaFadeSpeed = value;
			}
		}
	}

	public override void SetInt32(Object mono, int linkerType, int value)
	{
		base.SetInt32(mono, linkerType, value);
		if (!(mono == null))
		{
			LDropDown lDropDown = mono as LDropDown;
			if (linkerType == 30004)
			{
				lDropDown.value = value;
			}
		}
	}

	public override void SetBoolean(Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (!(mono == null))
		{
			LDropDown lDropDown = mono as LDropDown;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.interactable:
				lDropDown.interactable = value;
				break;
			case AttributeType.enabled:
				lDropDown.enabled = value;
				break;
			}
		}
	}

	public override void RemoveAllAction(Object mono)
	{
		if (!(mono == null))
		{
			(mono as LDropDown).onValueChanged.RemoveAllListeners();
		}
	}
}
