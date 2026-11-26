using System;
using UnityEngine;

namespace Wonderm.VegetationNs;

[Serializable]
public struct UnitData
{
	public int unitHash;

	public static float UNIT_GRID_SCALE = 10f;

	public float intensity;

	public Vector3 pos;

	public float scale;

	public Vector3 angle;

	public float yOffset;

	public Quaternion rot => Quaternion.Euler(angle);

	public static int Stride => 40;

	public static int UnitHashScale => 128;
}
