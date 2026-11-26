using UnityEngine;
using UnityEngine.Events;

namespace Lens.Framework.UI;

[Binder(typeof(LEffectContainer))]
public class LEffectContainerBinder : BinderBase
{
	public enum AttributeType
	{
		effectTime = 10006,
		offset = 20001,
		euler = 30001,
		scale = 40001,
		isAsync = 50003,
		layer = 60005,
		onEnd = 70005,
		parentName = 80005,
		prefabName = 90005,
		enabled = 100003
	}

	public override void SetSingle(Object mono, int linkerType, float value)
	{
		base.SetSingle(mono, linkerType, value);
		if (!(mono == null))
		{
			LEffectContainer lEffectContainer = mono as LEffectContainer;
			if (linkerType == 10006)
			{
				lEffectContainer.effectTime = value;
			}
		}
	}

	public override void SetVector3(Object mono, int linkerType, Vector3 value)
	{
		base.SetVector3(mono, linkerType, value);
		if (!(mono == null))
		{
			LEffectContainer lEffectContainer = mono as LEffectContainer;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.offset:
				lEffectContainer.offset = value;
				break;
			case AttributeType.euler:
				lEffectContainer.euler = value;
				break;
			case AttributeType.scale:
				lEffectContainer.scale = value;
				break;
			}
		}
	}

	public override void SetBoolean(Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (!(mono == null))
		{
			LEffectContainer lEffectContainer = mono as LEffectContainer;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.isAsync:
				lEffectContainer.isAsync = value;
				break;
			case AttributeType.enabled:
				lEffectContainer.enabled = value;
				break;
			}
		}
	}

	public override void SetString(Object mono, int linkerType, string value)
	{
		base.SetString(mono, linkerType, value);
		if (!(mono == null))
		{
			LEffectContainer lEffectContainer = mono as LEffectContainer;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.layer:
				lEffectContainer.layer = value;
				break;
			case AttributeType.parentName:
				lEffectContainer.parentName = value;
				break;
			case AttributeType.prefabName:
				lEffectContainer.prefabName = value;
				break;
			}
		}
	}

	public override void SetAction(Object mono, int linkerType, UnityAction action)
	{
		base.SetAction(mono, linkerType, action);
		if (!(mono == null))
		{
			LEffectContainer lEffectContainer = mono as LEffectContainer;
			if (linkerType == 70005)
			{
				lEffectContainer.onEnd.AddListener(action);
			}
		}
	}

	public override void RemoveAction(Object mono, int linkerType, UnityAction action)
	{
		if (!(mono == null))
		{
			LEffectContainer lEffectContainer = mono as LEffectContainer;
			if (linkerType == 70005)
			{
				lEffectContainer.onEnd.RemoveListener(action);
			}
		}
	}

	public override void RemoveAllAction(Object mono)
	{
		if (!(mono == null))
		{
			(mono as LEffectContainer).onEnd.RemoveAllListeners();
		}
	}
}
