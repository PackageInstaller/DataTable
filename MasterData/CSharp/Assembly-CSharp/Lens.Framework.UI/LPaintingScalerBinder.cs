using UnityEngine;
using UnityEngine.Events;

namespace Lens.Framework.UI;

[Binder(typeof(LPaintingScaler))]
public class LPaintingScalerBinder : BinderBase
{
	public enum AttributeType
	{
		paintingPath = 10005,
		faceName = 20005,
		color = 30007,
		onTouch = 40104,
		hideBg = 50003,
		hideRole = 60003,
		onLoad = 70100,
		materialIndex = 80004,
		playAnimation = 90005,
		startingAnimation = 100005
	}

	public override void SetBoolean(Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (!(mono == null))
		{
			LPaintingScaler lPaintingScaler = mono as LPaintingScaler;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.hideBg:
				lPaintingScaler.hideBg = value;
				break;
			case AttributeType.hideRole:
				lPaintingScaler.hideRole = value;
				break;
			}
		}
	}

	public override void SetInt32(Object mono, int linkerType, int value)
	{
		base.SetInt32(mono, linkerType, value);
		if (!(mono == null))
		{
			LPaintingScaler lPaintingScaler = mono as LPaintingScaler;
			if (linkerType == 80004)
			{
				lPaintingScaler.materialIndex = value;
			}
		}
	}

	public override void SetString(Object mono, int linkerType, string value)
	{
		base.SetString(mono, linkerType, value);
		if (!(mono == null))
		{
			LPaintingScaler lPaintingScaler = mono as LPaintingScaler;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.paintingPath:
				lPaintingScaler.LoadPainting(value);
				break;
			case AttributeType.faceName:
				lPaintingScaler.faceName = value;
				break;
			case AttributeType.playAnimation:
				lPaintingScaler.setPlayAnimation(value);
				break;
			case AttributeType.startingAnimation:
				lPaintingScaler.startingAnimation = value;
				break;
			}
		}
	}

	public override void SetColor(Object mono, int linkerType, Color value)
	{
		base.SetColor(mono, linkerType, value);
		if (!(mono == null))
		{
			LPaintingScaler lPaintingScaler = mono as LPaintingScaler;
			if (linkerType == 30007)
			{
				lPaintingScaler.color = value;
			}
		}
	}

	public override void SetAction(Object mono, int linkerType, UnityAction action)
	{
		base.SetAction(mono, linkerType, action);
		if (!(mono == null))
		{
			LPaintingScaler lPaintingScaler = mono as LPaintingScaler;
			if (linkerType == 70100)
			{
				lPaintingScaler.onLoad.AddListener(action);
			}
		}
	}

	public override void RemoveAction(Object mono, int linkerType, UnityAction action)
	{
		if (!(mono == null))
		{
			LPaintingScaler lPaintingScaler = mono as LPaintingScaler;
			if (linkerType == 70100)
			{
				lPaintingScaler.onLoad.RemoveListener(action);
			}
		}
	}

	public override void SetActionString(Object mono, int linkerType, UnityAction<string> action)
	{
		base.SetActionString(mono, linkerType, action);
		if (!(mono == null))
		{
			LPaintingScaler lPaintingScaler = mono as LPaintingScaler;
			if (linkerType == 40104)
			{
				lPaintingScaler.onTouch.AddListener(action);
			}
		}
	}

	public override void RemoveActionString(Object mono, int linkerType, UnityAction<string> action)
	{
		if (!(mono == null))
		{
			LPaintingScaler lPaintingScaler = mono as LPaintingScaler;
			if (linkerType == 40104)
			{
				lPaintingScaler.onTouch.RemoveListener(action);
			}
		}
	}

	public override void RemoveAllAction(Object mono)
	{
		if (!(mono == null))
		{
			LPaintingScaler obj = mono as LPaintingScaler;
			obj.onLoad.RemoveAllListeners();
			obj.onTouch.RemoveAllListeners();
		}
	}
}
