using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.Common.Tools;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Field)]
public class LabelAttribute : PropertyAttribute
{
	private string name = "";

	public string Name => name;

	public LabelAttribute(string name)
	{
		this.name = name;
	}
}
