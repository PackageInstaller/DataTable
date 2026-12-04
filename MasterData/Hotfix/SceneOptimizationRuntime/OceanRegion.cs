using System;
using UnityEngine;

[Serializable]
public class OceanRegion
{
	public Bounds mainBounds;

	public Bounds extendedBounds;

	public OceanRegion()
	{
		mainBounds = new Bounds(Vector3.zero, new Vector3(50f, 1f, 50f));
		extendedBounds = new Bounds(Vector3.zero, new Vector3(100f, 1f, 100f));
	}
}
