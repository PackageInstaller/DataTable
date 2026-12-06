using System;
using UnityEngine;

namespace GF.Spline;

[Serializable]
public struct SplineKnot(Vector3 OPADFCOKLIM)
{
	public Vector3 position = OPADFCOKLIM;

	public Vector3 tangentIn = Vector3.left;

	public Vector3 tangentOut = Vector3.right;

	public bool brokenTangents = false;
}
