using System;
using UnityEngine;

namespace Lens.Framework.Core;

[AttributeUsage(AttributeTargets.Field)]
public class ItemMenuAttribute : PropertyAttribute
{
	public readonly string BuilderName;

	public ItemMenuAttribute(string builderName)
	{
		BuilderName = builderName;
	}
}
