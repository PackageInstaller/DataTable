using UnityEngine;
using UnityEngine.Events;

namespace Lens.Framework.UI;

[Binder(typeof(LSlider))]
public class LSliderBinder : BinderBase
{
	public enum AttributeType
	{
		tween = 10003,
		tweenDuration = 20006,
		onTweenComplete = 30100,
		minValue = 40006,
		maxValue = 50006,
		wholeNumbers = 60003,
		value = 70006,
		normalizedValue = 80006,
		onValueChanged = 90102,
		interactable = 100003,
		enabled = 110003,
		minViewValue = 120006,
		onDown = 130100,
		onUp = 140100,
		onDragBegin = 150100,
		onDragEnd = 160100
	}

	public override void SetBoolean(Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (!(mono == null))
		{
			LSlider lSlider = mono as LSlider;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.tween:
				lSlider.tween = value;
				break;
			case AttributeType.wholeNumbers:
				lSlider.wholeNumbers = value;
				break;
			case AttributeType.interactable:
				lSlider.interactable = value;
				break;
			case AttributeType.enabled:
				lSlider.enabled = value;
				break;
			}
		}
	}

	public override void SetSingle(Object mono, int linkerType, float value)
	{
		base.SetSingle(mono, linkerType, value);
		if (!(mono == null))
		{
			LSlider lSlider = mono as LSlider;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.tweenDuration:
				lSlider.tweenDuration = value;
				break;
			case AttributeType.minValue:
				lSlider.minValue = value;
				break;
			case AttributeType.maxValue:
				lSlider.maxValue = value;
				break;
			case AttributeType.minViewValue:
				lSlider.minViewValue = value;
				break;
			case AttributeType.value:
				lSlider.value = value;
				break;
			case AttributeType.normalizedValue:
				lSlider.normalizedValue = value;
				break;
			}
		}
	}

	public override void SetAction(Object mono, int linkerType, UnityAction action)
	{
		base.SetAction(mono, linkerType, action);
		if (!(mono == null))
		{
			LSlider lSlider = mono as LSlider;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.onTweenComplete:
				lSlider.onTweenComplete.AddListener(action);
				break;
			case AttributeType.onDown:
				lSlider.onDown.AddListener(action);
				break;
			case AttributeType.onUp:
				lSlider.onUp.AddListener(action);
				break;
			case AttributeType.onDragBegin:
				lSlider.onDragBegin.AddListener(action);
				break;
			case AttributeType.onDragEnd:
				lSlider.onDragEnd.AddListener(action);
				break;
			}
		}
	}

	public override void RemoveAction(Object mono, int linkerType, UnityAction action)
	{
		if (!(mono == null))
		{
			LSlider lSlider = mono as LSlider;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.onTweenComplete:
				lSlider.onTweenComplete.RemoveListener(action);
				break;
			case AttributeType.onDragBegin:
				lSlider.onDragBegin.RemoveListener(action);
				break;
			case AttributeType.onDragEnd:
				lSlider.onDragEnd.RemoveListener(action);
				break;
			}
		}
	}

	public override void SetActionSingle(Object mono, int linkerType, UnityAction<float> action)
	{
		base.SetActionSingle(mono, linkerType, action);
		if (!(mono == null))
		{
			LSlider lSlider = mono as LSlider;
			if (linkerType == 90102)
			{
				lSlider.onValueChanged.AddListener(action);
			}
		}
	}

	public override void RemoveActionSingle(Object mono, int linkerType, UnityAction<float> action)
	{
		if (!(mono == null))
		{
			LSlider lSlider = mono as LSlider;
			if (linkerType == 90102)
			{
				lSlider.onValueChanged.RemoveListener(action);
			}
		}
	}

	public override void RemoveAllAction(Object mono)
	{
		if (!(mono == null))
		{
			LSlider obj = mono as LSlider;
			obj.onTweenComplete.RemoveAllListeners();
			obj.onDown.RemoveAllListeners();
			obj.onUp.RemoveAllListeners();
			obj.onValueChanged.RemoveAllListeners();
			obj.onDragBegin.RemoveAllListeners();
			obj.onDragEnd.RemoveAllListeners();
		}
	}
}
