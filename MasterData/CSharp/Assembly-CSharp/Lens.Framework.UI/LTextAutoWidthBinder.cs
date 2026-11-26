using UnityEngine;

namespace Lens.Framework.UI;

[Binder(typeof(TextAutoWidth))]
public class LTextAutoWidthBinder : BinderBase
{
	public enum AttributeType
	{
		setMaxText = 10005
	}

	public override void SetString(Object mono, int linkerType, string value)
	{
		base.SetString(mono, linkerType, value);
		if (!(mono == null))
		{
			TextAutoWidth textAutoWidth = mono as TextAutoWidth;
			if (linkerType == 10005)
			{
				textAutoWidth.UpdateTextWidth(value);
			}
		}
	}
}
