using System;
using UnityEngine;

namespace Lens.RenderPipeline.Splines;

[Serializable]
public struct Node
{
	public Vector3 point;

	public Vector3 rotate;

	public Vector3 tanIn;

	public Vector3 tanOut;

	public float scale;

	private Quaternion rot;

	public int tanType;

	public Quaternion Rot
	{
		get
		{
			rot = Quaternion.Euler(rotate);
			return rot;
		}
		set
		{
			rot = value;
			rotate = rot.eulerAngles;
		}
	}

	public float TanMul
	{
		get
		{
			int num = ((tanType != 0) ? 1 : 0);
			return num;
		}
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public override bool Equals(object obj)
	{
		return base.Equals(obj);
	}

	public static bool operator ==(Node a, Node b)
	{
		return a.Equals(b);
	}

	public static bool operator !=(Node a, Node b)
	{
		return !a.Equals(b);
	}
}
