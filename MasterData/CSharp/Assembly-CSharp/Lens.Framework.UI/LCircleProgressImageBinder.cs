using UnityEngine;

namespace Lens.Framework.UI;

[Binder(typeof(LCircleProgressImage))]
public class LCircleProgressImageBinder : LCircleImageBinder
{
	public new enum AttributeType
	{
		semiSegments = 600004
	}

	public override void SetInt32(Object mono, int linkerType, int value)
	{
		base.SetInt32(mono, linkerType, value);
		if (!(mono == null))
		{
			LCircleProgressImage lCircleProgressImage = mono as LCircleProgressImage;
			if (linkerType == 600004)
			{
				lCircleProgressImage.SemiSegments = value;
			}
		}
	}
}
