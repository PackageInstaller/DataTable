using UnityEngine;

namespace Lens.Framework.UI;

[Binder(typeof(LUIGradient))]
public class LUIGradientBinder : BinderBase
{
	public enum AttributeType
	{
		color = 10007
	}

	public override void SetColors(Object mono, int linkerType, Color[] value)
	{
		base.SetColors(mono, linkerType, value);
		if (mono == null)
		{
			return;
		}
		LUIGradient lUIGradient = mono as LUIGradient;
		if (linkerType == 10007 && value != null)
		{
			if (value.Length != 0)
			{
				lUIGradient.CornerColorUpperLeft = value[0];
			}
			if (value.Length > 1)
			{
				lUIGradient.CornerColorUpperRight = value[1];
			}
			if (value.Length > 2)
			{
				lUIGradient.CornerColorLowerLeft = value[2];
			}
			if (value.Length > 3)
			{
				lUIGradient.CornerColorLowerRight = value[3];
			}
		}
	}
}
