using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Runtime;

public class PropertyValue
{
	public PropertyType propertyType = PropertyType.NULL;

	public int intValue;

	public float floatValue;

	public Vector4 vector4Value;

	public Color colorValue;

	public bool IsEqual(PropertyValue other)
	{
		if (propertyType == other.propertyType && intValue == other.intValue && floatValue == other.floatValue && vector4Value == other.vector4Value && colorValue == other.colorValue)
		{
			return true;
		}
		return false;
	}
}
