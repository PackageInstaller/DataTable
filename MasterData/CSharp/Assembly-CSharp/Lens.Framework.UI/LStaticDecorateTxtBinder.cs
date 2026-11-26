using UnityEngine;

namespace Lens.Framework.UI;

[Binder(typeof(LStaticDecorateTxt))]
public class LStaticDecorateTxtBinder : BinderBase
{
	public enum AttributeType
	{
		staticTextKey = 10005
	}

	public override void SetString(Object mono, int linkerType, string value)
	{
		base.SetString(mono, linkerType, value);
		if (!(mono == null))
		{
			LStaticDecorateTxt lStaticDecorateTxt = mono as LStaticDecorateTxt;
			if (linkerType == 10005)
			{
				lStaticDecorateTxt.OnSetTxtKey(value);
			}
		}
	}
}
