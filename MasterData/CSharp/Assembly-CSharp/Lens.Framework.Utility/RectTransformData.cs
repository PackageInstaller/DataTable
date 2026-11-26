using System;
using UnityEngine;

namespace Lens.Framework.Utility;

[Serializable]
public sealed class RectTransformData : CaptureData<RectTransform>, IEquatable<RectTransformData>
{
	public Vector2 anchorMin;

	public Vector2 anchorMax;

	public Vector2 anchoredPosition;

	public Vector2 sizeDelta;

	public Vector2 pivot;

	public Vector3 localScale;

	public Quaternion localRotation;

	public bool localRotationIsValid;

	public override void Capture(RectTransform c)
	{
		anchorMin = c.anchorMin;
		anchorMax = c.anchorMax;
		anchoredPosition = c.anchoredPosition;
		sizeDelta = c.sizeDelta;
		pivot = c.pivot;
		localScale = c.localScale;
		localRotation = c.localRotation;
		localRotationIsValid = true;
	}

	public override void ApplyTo(RectTransform c)
	{
		c.anchorMin = anchorMin;
		c.anchorMax = anchorMax;
		c.anchoredPosition = anchoredPosition;
		c.sizeDelta = sizeDelta;
		c.pivot = pivot;
		c.localScale = localScale;
		if (localRotationIsValid)
		{
			c.localRotation = localRotation;
		}
	}

	public bool Equals(RectTransformData o)
	{
		if (o == null)
		{
			return false;
		}
		if (anchorMin == o.anchorMin && anchorMax == o.anchorMax && anchoredPosition == o.anchoredPosition && sizeDelta == o.sizeDelta && pivot == o.pivot && localScale == o.localScale && localRotationIsValid == o.localRotationIsValid)
		{
			if (localRotationIsValid)
			{
				return localRotation.eulerAngles.Equals(o.localRotation.eulerAngles);
			}
			return true;
		}
		return false;
	}

	public override bool Equals(object o)
	{
		return Equals(o as RectTransformData);
	}
}
