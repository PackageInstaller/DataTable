using UnityEngine;

namespace Lens.Framework.UI;

[Binder(typeof(LRoundedImage))]
public class LRoundedImageBinder : LImageBinder
{
	public new enum AttributeType
	{
		cornerRadius = 600006,
		cornerSegments = 610004,
		cornerFeather = 620006,
		uniformCorners = 630003,
		cornerRadiusTL = 640006,
		cornerRadiusTR = 650006,
		cornerRadiusBR = 660006,
		cornerRadiusBL = 670006
	}

	public override void SetSingle(Object mono, int linkerType, float value)
	{
		base.SetSingle(mono, linkerType, value);
		if (!(mono == null))
		{
			LRoundedImage lRoundedImage = mono as LRoundedImage;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.cornerRadius:
				lRoundedImage.cornerRadius = value;
				break;
			case AttributeType.cornerFeather:
				lRoundedImage.cornerFeather = value;
				break;
			case AttributeType.cornerRadiusTL:
				lRoundedImage.cornerRadiusTL = value;
				break;
			case AttributeType.cornerRadiusTR:
				lRoundedImage.cornerRadiusTR = value;
				break;
			case AttributeType.cornerRadiusBR:
				lRoundedImage.cornerRadiusBR = value;
				break;
			case AttributeType.cornerRadiusBL:
				lRoundedImage.cornerRadiusBL = value;
				break;
			}
		}
	}

	public override void SetInt32(Object mono, int linkerType, int value)
	{
		base.SetInt32(mono, linkerType, value);
		if (!(mono == null))
		{
			LRoundedImage lRoundedImage = mono as LRoundedImage;
			if (linkerType == 610004)
			{
				lRoundedImage.cornerSegments = value;
			}
		}
	}

	public override void SetBoolean(Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (!(mono == null))
		{
			LRoundedImage lRoundedImage = mono as LRoundedImage;
			if (linkerType == 630003)
			{
				lRoundedImage.uniformCorners = value;
			}
		}
	}
}
