using System;
using UnityEngine;

namespace Lens.Framework.Utility;

[Serializable]
public sealed class TransformData : CaptureData<Transform>, IEquatable<TransformData>
{
	public Vector3 localPosition;

	public Vector3 localScale;

	public Quaternion localRotation;

	public bool localRotationIsValid;

	public override void Capture(Transform c)
	{
		localPosition = c.localPosition;
		localScale = c.localScale;
		localRotation = c.localRotation;
		localRotationIsValid = true;
	}

	public override void ApplyTo(Transform c)
	{
		c.localPosition = localPosition;
		c.localScale = localScale;
		if (localRotationIsValid)
		{
			c.localRotation = localRotation;
		}
	}

	public bool Equals(TransformData o)
	{
		if (o == null)
		{
			return false;
		}
		if (localPosition == o.localPosition && localScale == o.localScale && localRotationIsValid == o.localRotationIsValid)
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
		return Equals(o as TransformData);
	}
}
