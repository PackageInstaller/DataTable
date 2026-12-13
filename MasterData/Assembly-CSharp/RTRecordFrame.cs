using System;
using UnityEngine;

[Serializable]
public class RTRecordFrame
{
	public Vector3[] m_displacementMatrix = new Vector3[PointCount * PointCount];

	public Vector2[] m_foamMatrix = new Vector2[PointCount * PointCount];

	public static int PointCount = 32;
}
