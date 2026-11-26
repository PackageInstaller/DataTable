using UnityEngine;

namespace Lens.Framework.UI;

[Binder(typeof(LLangImage))]
public class LLangImageBinder : LImageBinder
{
	public new enum AttributeType
	{
		langSpriteName = 500005
	}

	public override void SetString(Object mono, int linkerType, string value)
	{
		base.SetString(mono, linkerType, value);
		if (!(mono == null))
		{
			LLangImage lLangImage = mono as LLangImage;
			if (linkerType == 500005)
			{
				lLangImage.langSpritePath = value;
			}
		}
	}
}
