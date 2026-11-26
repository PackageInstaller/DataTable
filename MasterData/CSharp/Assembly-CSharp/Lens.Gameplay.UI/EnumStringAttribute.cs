using System;
using UnityEngine;

namespace Lens.Gameplay.UI;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
public class EnumStringAttribute : PropertyAttribute
{
	public Type EnumType { get; private set; }

	public EnumStringAttribute(Type enumType)
	{
		EnumType = enumType;
	}
}
