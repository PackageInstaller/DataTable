using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.WorldAbility;

[AttributeUsage(AttributeTargets.Field)]
public class TagAbilityCanvasAttribute : DrawerAttribute
{
	public string Category;

	public TagAbilityCanvasAttribute(string category = "")
	{
		Category = category;
	}
}
