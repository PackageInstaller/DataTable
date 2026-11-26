using UnityEngine;

namespace Lens.Framework.UI;

[Binder(typeof(LCanvasScaler))]
public class LCanvasScalerBinder : BinderBase
{
	public enum AttributeType
	{
		referenceResolution = 10000
	}

	public override void SetVector2(Object mono, int linkerType, Vector2 value)
	{
		base.SetVector2(mono, linkerType, value);
		if (!(mono == null))
		{
			LCanvasScaler lCanvasScaler = mono as LCanvasScaler;
			if (linkerType == 10000)
			{
				lCanvasScaler.referenceResolution = value;
			}
		}
	}
}
