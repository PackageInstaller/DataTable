using UnityEngine;

namespace Lens.Framework.UI;

[Binder(typeof(LToggleGroup))]
public class LToggleGroupBinder : BinderBase
{
	public enum AttributeType
	{
		setToggleId = 10004
	}

	public override void SetInt32(Object mono, int linkerType, int value)
	{
		base.SetInt32(mono, linkerType, value);
		if (!(mono == null))
		{
			LToggleGroup lToggleGroup = mono as LToggleGroup;
			if (linkerType == 10004)
			{
				lToggleGroup.NotifyToggleOn(value);
			}
		}
	}
}
