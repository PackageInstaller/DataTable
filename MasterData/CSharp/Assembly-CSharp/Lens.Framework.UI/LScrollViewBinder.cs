using UnityEngine;
using UnityEngine.Events;

namespace Lens.Framework.UI;

[Binder(typeof(LScrollView))]
public class LScrollViewBinder : BinderBase
{
	public enum AttributeType
	{
		elasticity = 10006,
		inertia = 20003,
		decelerationRate = 30006,
		scrollSensitivity = 40006,
		velocity = 50000,
		normalizedPosition = 60000,
		horizontalNormalizedPosition = 70006,
		verticalNormalizedPosition = 80006,
		enabled = 90003,
		onValueChanged = 100105
	}

	public override void SetBoolean(Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (!(mono == null))
		{
			LScrollView lScrollView = mono as LScrollView;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.inertia:
				lScrollView.inertia = value;
				break;
			case AttributeType.enabled:
				lScrollView.enabled = value;
				break;
			}
		}
	}

	public override void SetSingle(Object mono, int linkerType, float value)
	{
		base.SetSingle(mono, linkerType, value);
		if (!(mono == null))
		{
			LScrollView lScrollView = mono as LScrollView;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.elasticity:
				lScrollView.elasticity = value;
				break;
			case AttributeType.decelerationRate:
				lScrollView.decelerationRate = value;
				break;
			case AttributeType.scrollSensitivity:
				lScrollView.scrollSensitivity = value;
				break;
			case AttributeType.horizontalNormalizedPosition:
				lScrollView.horizontalNormalizedPosition = value;
				break;
			case AttributeType.verticalNormalizedPosition:
				lScrollView.verticalNormalizedPosition = value;
				break;
			}
		}
	}

	public override void SetActionVector2(Object mono, int linkerType, UnityAction<Vector2> action)
	{
		base.SetActionVector2(mono, linkerType, action);
		if (!(mono == null))
		{
			LScrollView lScrollView = mono as LScrollView;
			if (linkerType == 100105)
			{
				lScrollView.onValueChanged.AddListener(action);
			}
		}
	}

	public override void RemoveActionVector2(Object mono, int linkerType, UnityAction<Vector2> action)
	{
		if (!(mono == null))
		{
			LScrollView lScrollView = mono as LScrollView;
			if (linkerType == 100105)
			{
				lScrollView.onValueChanged.RemoveListener(action);
			}
		}
	}

	public override void SetVector2(Object mono, int linkerType, Vector2 value)
	{
		base.SetVector2(mono, linkerType, value);
		if (!(mono == null))
		{
			LScrollView lScrollView = mono as LScrollView;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.velocity:
				lScrollView.velocity = value;
				break;
			case AttributeType.normalizedPosition:
				lScrollView.normalizedPosition = value;
				break;
			}
		}
	}

	public override void RemoveAllAction(Object mono)
	{
		if (!(mono == null))
		{
			(mono as LScrollView).onValueChanged.RemoveAllListeners();
		}
	}
}
