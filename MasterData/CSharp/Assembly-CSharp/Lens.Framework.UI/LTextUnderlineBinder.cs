using UnityEngine;

namespace Lens.Framework.UI;

[Binder(typeof(LTextUnderline))]
public class LTextUnderlineBinder : BinderBase
{
	public enum AttributeType
	{
		enabled = 10003,
		taggedText = 20005
	}

	public override void SetBoolean(Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (!(mono == null))
		{
			LTextUnderline lTextUnderline = mono as LTextUnderline;
			if (linkerType == 10003)
			{
				lTextUnderline.enabled = value;
			}
		}
	}

	public override void SetString(Object mono, int linkerType, string value)
	{
		base.SetString(mono, linkerType, value);
		if (!(mono == null))
		{
			LTextUnderline lTextUnderline = mono as LTextUnderline;
			if (linkerType == 20005)
			{
				lTextUnderline.taggedText = value;
			}
		}
	}
}
