using System;
using System.Reflection;

namespace Lens.Gameplay.Managers;

public static class RenderLayerExtension
{
	private static readonly int[] s_priorityArray;

	static RenderLayerExtension()
	{
		Array values = Enum.GetValues(typeof(ERenderLayer));
		int num = 0;
		foreach (ERenderLayer item in values)
		{
			if ((int)item > num)
			{
				num = (int)item;
			}
		}
		s_priorityArray = new int[num + 1];
		foreach (ERenderLayer item2 in values)
		{
			FieldInfo field = typeof(ERenderLayer).GetField(item2.ToString());
			PriorityAttribute obj = (((object)field != null) ? field.GetCustomAttribute<PriorityAttribute>() : null);
			s_priorityArray[(int)item2] = obj?.value ?? 0;
		}
	}

	public static int GetPriority(this ERenderLayer layer)
	{
		return s_priorityArray[(int)layer];
	}
}
