using System;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.Utility;

[Serializable]
public sealed class ImageData : CaptureData<Image>, IEquatable<ImageData>
{
	public Color color;

	public bool raycastTarget;

	public bool preserveAspect;

	public bool fillCenter;

	public Image.Type type;

	public Image.FillMethod fillMethod;

	public float fillAmount;

	public bool fillClockwise;

	public int fillOrigin;

	public bool useSpriteMesh;

	public Sprite sprite;

	public bool spriteIsValid;

	public Material material;

	public bool materialIsValid;

	public bool enabled;

	public bool enabledIsValid;

	[CaptureSubType(typeof(LImage))]
	public bool desaturate;

	public bool desaturateIsValid;

	public int captureSubTypeTag;

	public override void Capture(Image c)
	{
		captureSubTypeTag = ((c is LImage) ? 1 : 0);
		color = c.color;
		raycastTarget = c.raycastTarget;
		preserveAspect = c.preserveAspect;
		fillCenter = c.fillCenter;
		type = c.type;
		fillMethod = c.fillMethod;
		fillAmount = c.fillAmount;
		fillClockwise = c.fillClockwise;
		fillOrigin = c.fillOrigin;
		useSpriteMesh = c.useSpriteMesh;
		sprite = c.sprite;
		spriteIsValid = true;
		material = c.material;
		materialIsValid = true;
		enabled = c.enabled;
		enabledIsValid = true;
		if (c is LImage lImage)
		{
			desaturate = lImage.desaturate;
			desaturateIsValid = true;
		}
		else
		{
			desaturateIsValid = false;
		}
	}

	public override void ApplyTo(Image c)
	{
		c.color = color;
		c.raycastTarget = raycastTarget;
		c.preserveAspect = preserveAspect;
		c.fillCenter = fillCenter;
		c.type = type;
		c.fillMethod = fillMethod;
		c.fillAmount = fillAmount;
		c.fillClockwise = fillClockwise;
		c.fillOrigin = fillOrigin;
		c.useSpriteMesh = useSpriteMesh;
		if (spriteIsValid)
		{
			c.sprite = sprite;
		}
		if (materialIsValid)
		{
			c.material = material;
		}
		if (enabledIsValid)
		{
			c.enabled = enabled;
		}
		if (desaturateIsValid && c is LImage lImage)
		{
			lImage.desaturate = desaturate;
		}
	}

	public bool Equals(ImageData o)
	{
		if (o == null)
		{
			return false;
		}
		if (captureSubTypeTag == o.captureSubTypeTag && color == o.color && raycastTarget == o.raycastTarget && preserveAspect == o.preserveAspect && fillCenter == o.fillCenter && type == o.type && fillMethod == o.fillMethod && fillAmount == o.fillAmount && fillClockwise == o.fillClockwise && fillOrigin == o.fillOrigin && useSpriteMesh == o.useSpriteMesh && sprite == o.sprite && material == o.material && enabled == o.enabled)
		{
			return desaturate == o.desaturate;
		}
		return false;
	}

	public override bool Equals(object o)
	{
		return Equals(o as ImageData);
	}
}
