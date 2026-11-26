using UnityEngine;

namespace Lens.Framework.UI;

[Binder(typeof(LRating))]
public class LRatingBinder : BinderBase
{
	public enum AttributeType
	{
		backgroundImage = 10008,
		highlightImage = 20008,
		spacing = 30006,
		total = 40004,
		current = 50006,
		enabled = 60003
	}

	public override void SetSprite(Object mono, int linkerType, Sprite value)
	{
		base.SetSprite(mono, linkerType, value);
		if (!(mono == null))
		{
			LRating lRating = mono as LRating;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.backgroundImage:
				lRating.backgroundImage = value;
				break;
			case AttributeType.highlightImage:
				lRating.highlightImage = value;
				break;
			}
		}
	}

	public override void SetSingle(Object mono, int linkerType, float value)
	{
		base.SetSingle(mono, linkerType, value);
		if (!(mono == null))
		{
			LRating lRating = mono as LRating;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.spacing:
				lRating.spacing = value;
				break;
			case AttributeType.current:
				lRating.current = value;
				break;
			}
		}
	}

	public override void SetInt32(Object mono, int linkerType, int value)
	{
		base.SetInt32(mono, linkerType, value);
		if (!(mono == null))
		{
			LRating lRating = mono as LRating;
			if (linkerType == 40004)
			{
				lRating.total = value;
			}
		}
	}

	public override void SetBoolean(Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (!(mono == null))
		{
			LRating lRating = mono as LRating;
			if (linkerType == 60003)
			{
				lRating.enabled = value;
			}
		}
	}
}
