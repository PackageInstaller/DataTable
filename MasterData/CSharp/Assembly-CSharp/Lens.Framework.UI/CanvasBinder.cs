using UnityEngine;

namespace Lens.Framework.UI;

[Binder(typeof(Canvas))]
public class CanvasBinder : BinderBase
{
	public enum AttributeType
	{
		scaleFactor = 10006,
		referencePixelsPerUnit = 20006,
		overridePixelPerfect = 30003,
		pixelPerfect = 40003,
		planeDistance = 50006,
		overrideSorting = 60003,
		sortingOrder = 70004,
		targetDisplay = 80004,
		sortingLayerID = 90004,
		sortingLayerName = 100005,
		normalizedSortingGridSize = 110006,
		enabled = 120003
	}

	public override void SetSingle(Object mono, int linkerType, float value)
	{
		base.SetSingle(mono, linkerType, value);
		if (!(mono == null))
		{
			Canvas canvas = mono as Canvas;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.scaleFactor:
				canvas.scaleFactor = value;
				break;
			case AttributeType.referencePixelsPerUnit:
				canvas.referencePixelsPerUnit = value;
				break;
			case AttributeType.planeDistance:
				canvas.planeDistance = value;
				break;
			case AttributeType.normalizedSortingGridSize:
				canvas.normalizedSortingGridSize = value;
				break;
			}
		}
	}

	public override void SetBoolean(Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (!(mono == null))
		{
			Canvas canvas = mono as Canvas;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.overridePixelPerfect:
				canvas.overridePixelPerfect = value;
				break;
			case AttributeType.pixelPerfect:
				canvas.pixelPerfect = value;
				break;
			case AttributeType.overrideSorting:
				canvas.overrideSorting = value;
				break;
			case AttributeType.enabled:
				canvas.enabled = value;
				break;
			}
		}
	}

	public override void SetInt32(Object mono, int linkerType, int value)
	{
		base.SetInt32(mono, linkerType, value);
		if (!(mono == null))
		{
			Canvas canvas = mono as Canvas;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.sortingOrder:
				canvas.sortingOrder = value;
				break;
			case AttributeType.targetDisplay:
				canvas.targetDisplay = value;
				break;
			case AttributeType.sortingLayerID:
				canvas.sortingLayerID = value;
				break;
			}
		}
	}

	public override void SetString(Object mono, int linkerType, string value)
	{
		base.SetString(mono, linkerType, value);
		if (!(mono == null))
		{
			Canvas canvas = mono as Canvas;
			if (linkerType == 100005)
			{
				canvas.sortingLayerName = value;
			}
		}
	}
}
