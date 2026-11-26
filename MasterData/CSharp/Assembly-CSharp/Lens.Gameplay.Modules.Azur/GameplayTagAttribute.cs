using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[AttributeUsage(AttributeTargets.Field)]
public class GameplayTagAttribute : PropertyAttribute
{
	public string Category;

	public GameplayTagAttribute(string category)
	{
		Category = category;
	}
}
