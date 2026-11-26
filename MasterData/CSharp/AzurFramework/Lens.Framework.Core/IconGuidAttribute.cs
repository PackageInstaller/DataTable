using System;
using UnityEngine;

namespace Lens.Framework.Core;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
public class IconGuidAttribute : PropertyAttribute
{
	public readonly string IconGuid;

	public IconGuidAttribute(string iconGuid)
	{
		IconGuid = iconGuid;
	}
}
