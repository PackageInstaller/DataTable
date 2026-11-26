using System;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;

namespace Lens.Framework.Manager;

[Serializable]
public class InstanceProperties : IInstanceProperties, IClone<InstanceProperties>, IEquatable<InstanceProperties>
{
	[NotNull]
	public CommonProperty[] propertyArray = Array.Empty<CommonProperty>();

	private CommonProperty[] m_sortedArray;

	[Header("Render")]
	public int renderQueue;

	public Material ApplyProperties(Material instance)
	{
		CommonProperty[] array = propertyArray;
		for (int i = 0; i < array.Length; i++)
		{
			CommonProperty commonProperty = array[i];
			if (!string.IsNullOrEmpty(commonProperty.name) && instance.HasProperty(commonProperty.name))
			{
				switch (commonProperty.type)
				{
				case EMatPropertyType.Int:
					instance.SetInt(commonProperty.name, (int)commonProperty.scalar);
					break;
				case EMatPropertyType.Float:
					instance.SetFloat(commonProperty.name, commonProperty.scalar);
					break;
				case EMatPropertyType.Color:
					instance.SetColor(commonProperty.name, commonProperty.color);
					break;
				case EMatPropertyType.Vector:
					instance.SetVector(commonProperty.name, commonProperty.vector);
					break;
				case EMatPropertyType.Texture:
					instance.SetTexture(commonProperty.name, commonProperty.texture);
					break;
				}
			}
		}
		if (renderQueue > 0)
		{
			instance.renderQueue = renderQueue;
		}
		return instance;
	}

	public void Sort()
	{
		if (propertyArray.Length > 1)
		{
			Array.Sort(propertyArray);
		}
		m_sortedArray = propertyArray;
	}

	public bool Equals(InstanceProperties other)
	{
		if (renderQueue != other.renderQueue)
		{
			return false;
		}
		int num = m_sortedArray?.Length ?? 0;
		int num2 = other.m_sortedArray?.Length ?? 0;
		if (num + num2 == 0)
		{
			return true;
		}
		if (num != num2)
		{
			return false;
		}
		for (int i = 0; i < m_sortedArray.Length; i++)
		{
			if (!m_sortedArray[i].Equals(other.m_sortedArray[i]))
			{
				return false;
			}
		}
		return true;
	}

	public override int GetHashCode()
	{
		int num = renderQueue.GetHashCode();
		if (propertyArray == null)
		{
			return num;
		}
		CommonProperty[] array = propertyArray;
		for (int i = 0; i < array.Length; i++)
		{
			CommonProperty commonProperty = array[i];
			num ^= commonProperty.GetHashCode();
		}
		return num;
	}

	public InstanceProperties Clone()
	{
		InstanceProperties instanceProperties = new InstanceProperties();
		instanceProperties.propertyArray = propertyArray?.Clone() as CommonProperty[];
		instanceProperties.renderQueue = renderQueue;
		instanceProperties.Sort();
		return instanceProperties;
	}
}
