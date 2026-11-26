using System;
using UnityEngine;

namespace Lens.Framework.Utility;

public class CaptureDataFactory<TC, TD> : ICaptureDataFactory where TC : Component where TD : CaptureData<TC>, new()
{
	public Type DataType => typeof(TD);

	public Type ComponentType => typeof(TC);

	public ICaptureData TryCapture(Transform transform)
	{
		TC component = transform.GetComponent<TC>();
		if (component != null)
		{
			TD val = new TD();
			val.Capture(component);
			return val;
		}
		return null;
	}
}
