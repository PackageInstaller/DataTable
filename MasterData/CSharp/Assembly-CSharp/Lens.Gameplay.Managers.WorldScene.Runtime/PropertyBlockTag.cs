using System.Collections.Generic;
using Lens.Framework.Extension;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Runtime;

public abstract class PropertyBlockTag : MonoBehaviour
{
	public Dictionary<Renderer, Dictionary<string, PropertyValue>> rendererPropertys = new Dictionary<Renderer, Dictionary<string, PropertyValue>>();

	public Dictionary<Renderer, MaterialPropertyBlock> rendererBlocks = new Dictionary<Renderer, MaterialPropertyBlock>();

	private PropertyValue GetPropertyValue(Renderer renderer, string key)
	{
		Dictionary<string, PropertyValue> value = null;
		if (!rendererPropertys.TryGetValue(renderer, out value))
		{
			value = new Dictionary<string, PropertyValue>();
			rendererPropertys.Add(renderer, value);
		}
		PropertyValue value2 = null;
		if (!value.TryGetValue(key, out value2))
		{
			value2 = new PropertyValue();
			value.Add(key, value2);
		}
		return value2;
	}

	private MaterialPropertyBlock GetMaterialPropertyBlock(Renderer renderer)
	{
		if (!rendererBlocks.TryGetValue(renderer, out var value))
		{
			value = new MaterialPropertyBlock();
			rendererBlocks.Add(renderer, value);
		}
		return value;
	}

	public void SetInt(Renderer renderer, string key, int value)
	{
		PropertyValue propertyValue = GetPropertyValue(renderer, key);
		propertyValue.propertyType = PropertyType.INT;
		propertyValue.intValue = value;
		MaterialPropertyBlock materialPropertyBlock = GetMaterialPropertyBlock(renderer);
		materialPropertyBlock.SetInt(key, value);
		renderer.AZSetPropertyBlock("PropertyBlockTag", materialPropertyBlock);
	}

	public void SetFloat(Renderer renderer, string key, float value)
	{
		PropertyValue propertyValue = GetPropertyValue(renderer, key);
		propertyValue.propertyType = PropertyType.FLOAT;
		propertyValue.floatValue = value;
		MaterialPropertyBlock materialPropertyBlock = GetMaterialPropertyBlock(renderer);
		materialPropertyBlock.SetFloat(key, value);
		renderer.AZSetPropertyBlock("PropertyBlockTag", materialPropertyBlock);
	}

	public void SetVector4(Renderer renderer, string key, Vector4 value)
	{
		PropertyValue propertyValue = GetPropertyValue(renderer, key);
		propertyValue.propertyType = PropertyType.VECTOR4;
		propertyValue.vector4Value = value;
		MaterialPropertyBlock materialPropertyBlock = GetMaterialPropertyBlock(renderer);
		materialPropertyBlock.SetVector(key, value);
		renderer.AZSetPropertyBlock("PropertyBlockTag", materialPropertyBlock);
	}

	public void SetColor(Renderer renderer, string key, Color value)
	{
		PropertyValue propertyValue = GetPropertyValue(renderer, key);
		propertyValue.propertyType = PropertyType.COLOR;
		propertyValue.colorValue = value;
		MaterialPropertyBlock materialPropertyBlock = GetMaterialPropertyBlock(renderer);
		materialPropertyBlock.SetColor(key, value);
		renderer.AZSetPropertyBlock("PropertyBlockTag", materialPropertyBlock);
	}

	public void RemoveRenderer(Renderer renderer)
	{
		if (rendererPropertys.TryGetValue(renderer, out var _))
		{
			renderer.AZSetPropertyBlock("PropertyBlockTag", null);
			rendererPropertys.Remove(renderer);
			rendererBlocks.Remove(renderer);
		}
	}

	public void RemoveAll()
	{
		foreach (KeyValuePair<Renderer, Dictionary<string, PropertyValue>> rendererProperty in rendererPropertys)
		{
			if (!rendererProperty.Key.IsNull())
			{
				rendererProperty.Key.AZSetPropertyBlock("PropertyBlockTag", null);
			}
		}
		rendererPropertys.Clear();
		rendererBlocks.Clear();
	}

	public void RemoveUnusedRenderer(List<Renderer> renderers)
	{
		if (renderers == null)
		{
			return;
		}
		List<Renderer> list = new List<Renderer>();
		foreach (KeyValuePair<Renderer, Dictionary<string, PropertyValue>> rendererProperty in rendererPropertys)
		{
			if (!renderers.Contains(rendererProperty.Key))
			{
				list.Add(rendererProperty.Key);
			}
		}
		foreach (Renderer item in list)
		{
			RemoveRenderer(item);
		}
	}

	public abstract void Init();
}
