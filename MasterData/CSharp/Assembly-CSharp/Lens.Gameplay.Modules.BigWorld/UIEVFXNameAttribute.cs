using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[AttributeUsage(AttributeTargets.Field)]
public class UIEVFXNameAttribute : PropertyAttribute
{
	public readonly string PathFieldName;

	public UIEVFXNameAttribute(string pathFieldName = null)
	{
		PathFieldName = pathFieldName;
	}
}
