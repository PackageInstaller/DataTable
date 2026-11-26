using UnityEngine;

namespace Lens.Framework.UI;

[Binder(typeof(LRawRating))]
public class LRawRatingBinder : BinderBase
{
	public enum AttributeType
	{
		total = 10004,
		current = 20004,
		enabled = 30003
	}

	public override void SetInt32(Object mono, int linkerType, int value)
	{
		base.SetInt32(mono, linkerType, value);
		if (!(mono == null))
		{
			LRawRating lRawRating = mono as LRawRating;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.total:
				lRawRating.total = value;
				break;
			case AttributeType.current:
				lRawRating.current = value;
				break;
			}
		}
	}

	public override void SetBoolean(Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (!(mono == null))
		{
			LRawRating lRawRating = mono as LRawRating;
			if (linkerType == 30003)
			{
				lRawRating.enabled = value;
			}
		}
	}
}
