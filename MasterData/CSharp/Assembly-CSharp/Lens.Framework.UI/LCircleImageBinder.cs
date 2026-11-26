using UnityEngine;

namespace Lens.Framework.UI;

[Binder(typeof(LCircleImage))]
public class LCircleImageBinder : LImageBinder
{
	public new enum AttributeType
	{
		fillPercent = 500006,
		fill = 510003,
		thickness = 520006,
		segments = 530004,
		startAngle = 540006,
		clockwise = 550003,
		brushMode = 560003
	}

	public override void SetSingle(Object mono, int linkerType, float value)
	{
		base.SetSingle(mono, linkerType, value);
		if (!(mono == null))
		{
			LCircleImage lCircleImage = mono as LCircleImage;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.fillPercent:
				lCircleImage.FillPercent = value;
				break;
			case AttributeType.thickness:
				lCircleImage.Thickness = value;
				break;
			case AttributeType.startAngle:
				lCircleImage.StartAngle = value;
				break;
			}
		}
	}

	public override void SetInt32(Object mono, int linkerType, int value)
	{
		base.SetInt32(mono, linkerType, value);
		if (!(mono == null))
		{
			LCircleImage lCircleImage = mono as LCircleImage;
			if (linkerType == 530004)
			{
				lCircleImage.Segments = value;
			}
		}
	}

	public override void SetBoolean(Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (!(mono == null))
		{
			LCircleImage lCircleImage = mono as LCircleImage;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.fill:
				lCircleImage.Fill = value;
				break;
			case AttributeType.clockwise:
				lCircleImage.Clockwise = value;
				break;
			case AttributeType.brushMode:
				lCircleImage.BrushMode = value;
				break;
			}
		}
	}
}
