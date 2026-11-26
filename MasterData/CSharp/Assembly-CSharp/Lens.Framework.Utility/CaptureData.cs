using System;
using UnityEngine;

namespace Lens.Framework.Utility;

[Serializable]
public abstract class CaptureData<TC> : ICaptureData, IEquatable<ICaptureData> where TC : Component
{
	public void TryApplyTo(Transform transform)
	{
		TC component = transform.GetComponent<TC>();
		if (component != null)
		{
			ApplyTo(component);
		}
	}

	public abstract void ApplyTo(TC component);

	public abstract void Capture(TC component);

	public bool Equals(ICaptureData other)
	{
		return Equals((object)other);
	}
}
