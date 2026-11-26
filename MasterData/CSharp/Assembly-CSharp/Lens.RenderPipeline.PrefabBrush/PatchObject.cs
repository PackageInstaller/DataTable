using System;
using UnityEngine;

namespace Lens.RenderPipeline.PrefabBrush;

[Serializable]
public struct PatchObject
{
	public float a;

	public float b;

	public float c;

	public float d;

	public float e;

	public float f;

	public float g;

	public float h;

	public float i;

	public float j;

	public float k;

	public Vector3 Position
	{
		get
		{
			return new Vector3(a, b, c);
		}
		set
		{
			a = value.x;
			b = value.y;
			c = value.z;
		}
	}

	public Vector3 Scale
	{
		get
		{
			return new Vector3(d, e, d);
		}
		set
		{
			d = value.x;
			e = value.y;
		}
	}

	public Quaternion Rotation
	{
		get
		{
			return Quaternion.Euler(f, g, h);
		}
		set
		{
			Vector3 eulerAngles = value.eulerAngles;
			f = eulerAngles.x;
			g = eulerAngles.y;
			h = eulerAngles.z;
		}
	}

	public Vector3 TerrainNormal
	{
		get
		{
			return new Vector3(i, j, k);
		}
		set
		{
			i = value.x;
			j = value.y;
			k = value.z;
		}
	}
}
