using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class UMABlendFrame
{
	public float frameWeight = 100f;

	public Vector3[] deltaVertices;

	public Vector3[] deltaNormals;

	public Vector3[] deltaTangents;

	public UMABlendFrame()
	{
	}

	public UMABlendFrame(int vertexCount, bool hasNormals = true, bool hasTangents = true)
	{
		frameWeight = 100f;
		deltaVertices = new Vector3[vertexCount];
		if (hasNormals)
		{
			deltaNormals = new Vector3[vertexCount];
		}
		else
		{
			deltaNormals = new Vector3[0];
		}
		if (hasTangents)
		{
			deltaTangents = new Vector3[vertexCount];
		}
		else
		{
			deltaTangents = new Vector3[0];
		}
	}

	public bool HasNormals()
	{
		if (deltaNormals != null && deltaNormals.Length != 0)
		{
			return true;
		}
		return false;
	}

	public bool HasTangents()
	{
		if (deltaTangents != null && deltaTangents.Length != 0)
		{
			return true;
		}
		return false;
	}

	public static bool isAllZero(Vector3[] deltas)
	{
		if (deltas == null)
		{
			return true;
		}
		for (int i = 0; i < deltas.Length; i++)
		{
			if (deltas[i].sqrMagnitude > 0.0001f)
			{
				return false;
			}
		}
		return true;
	}
}
