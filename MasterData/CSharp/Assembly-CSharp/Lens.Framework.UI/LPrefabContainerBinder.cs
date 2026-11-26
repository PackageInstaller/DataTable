using UnityEngine;
using UnityEngine.Events;

namespace Lens.Framework.UI;

[Binder(typeof(LPrefabContainer))]
public class LPrefabContainerBinder : BinderBase
{
	public enum AttributeType
	{
		offset = 10001,
		euler = 20001,
		scale = 30001,
		isAsync = 40003,
		layer = 50005,
		parentName = 60005,
		prefabName = 70005,
		enabled = 80003,
		prefabActive = 90003,
		onLoaded = 100100
	}

	public override void SetVector3(Object mono, int linkerType, Vector3 value)
	{
		base.SetVector3(mono, linkerType, value);
		if (!(mono == null))
		{
			LPrefabContainer lPrefabContainer = mono as LPrefabContainer;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.offset:
				lPrefabContainer.offset = value;
				lPrefabContainer.UpdatePrefabTransform();
				break;
			case AttributeType.euler:
				lPrefabContainer.euler = value;
				lPrefabContainer.UpdatePrefabTransform();
				break;
			case AttributeType.scale:
				lPrefabContainer.scale = value;
				lPrefabContainer.UpdatePrefabTransform();
				break;
			}
		}
	}

	public override void SetBoolean(Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (!(mono == null))
		{
			LPrefabContainer lPrefabContainer = mono as LPrefabContainer;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.isAsync:
				lPrefabContainer.isAsync = value;
				break;
			case AttributeType.enabled:
				lPrefabContainer.enabled = value;
				break;
			case AttributeType.prefabActive:
				lPrefabContainer.prefabActive = value;
				lPrefabContainer.UpdatePrefabActive();
				break;
			}
		}
	}

	public override void SetString(Object mono, int linkerType, string value)
	{
		base.SetString(mono, linkerType, value);
		if (!(mono == null))
		{
			LPrefabContainer lPrefabContainer = mono as LPrefabContainer;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.layer:
				lPrefabContainer.layer = value;
				break;
			case AttributeType.parentName:
				lPrefabContainer.parentName = value;
				break;
			case AttributeType.prefabName:
				lPrefabContainer.prefabName = value;
				break;
			}
		}
	}

	public override void SetAction(Object mono, int linkerType, UnityAction action)
	{
		base.SetAction(mono, linkerType, action);
		if (!(mono == null))
		{
			LPrefabContainer lPrefabContainer = mono as LPrefabContainer;
			if (linkerType == 100100)
			{
				lPrefabContainer.onLoaded.AddListener(action);
			}
		}
	}

	public override void RemoveAction(Object mono, int linkerType, UnityAction action)
	{
		if (!(mono == null))
		{
			LPrefabContainer lPrefabContainer = mono as LPrefabContainer;
			if (linkerType == 100100)
			{
				lPrefabContainer.onLoaded.RemoveListener(action);
			}
		}
	}

	public override void RemoveAllAction(Object mono)
	{
		if (!(mono == null))
		{
			(mono as LPrefabContainer).onLoaded.RemoveAllListeners();
		}
	}
}
