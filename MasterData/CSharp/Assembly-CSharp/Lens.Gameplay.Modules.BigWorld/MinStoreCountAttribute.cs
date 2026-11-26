using System;
using Azur.Gameplay.Log;

namespace Lens.Gameplay.Modules.BigWorld;

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public class MinStoreCountAttribute : Attribute
{
	public int minCount { get; private set; }

	public MinStoreCountAttribute(int minCount)
	{
		if (minCount < 0)
		{
			MJLog.LogError("最小数量不能小于0");
		}
		this.minCount = minCount;
	}
}
