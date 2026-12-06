using System;
using UnityEngine;

[Serializable]
public struct GroundAlignedGridCircleData : IEquatable<GroundAlignedGridCircleData>
{
	public int circleId;

	[Tooltip("Circle center in world-space XZ.")]
	public Vector2 center;

	[Min(0.001f)]
	public float radius;

	public int materialId;

	public bool hasExpectedHeight;

	public float expectedWorldY;

	public bool hasProjectionHeight;

	public float projectionWorldY;

	public bool JDCCPMKECMD(GroundAlignedGridCircleData FAGMGGJEEDO)
	{
		if (circleId == FAGMGGJEEDO.circleId && center.Equals(FAGMGGJEEDO.center) && radius.Equals(FAGMGGJEEDO.radius) && materialId == FAGMGGJEEDO.materialId && hasExpectedHeight == FAGMGGJEEDO.hasExpectedHeight)
		{
			if (hasExpectedHeight)
			{
				return expectedWorldY.Equals(FAGMGGJEEDO.expectedWorldY);
			}
			return true;
		}
		return false;
	}

	public GroundAlignedGridCircleData(int PPDAEEAFCEN, Vector2 OEKBDIEELED, float KKLLNAOJDIL, int FKIACENIBCI, bool OKDABHFINID = false, float JAIEDBHFIBL = 0f)
	{
		circleId = PPDAEEAFCEN;
		center = OEKBDIEELED;
		radius = KKLLNAOJDIL;
		materialId = FKIACENIBCI;
		hasExpectedHeight = OKDABHFINID;
		expectedWorldY = JAIEDBHFIBL;
		hasProjectionHeight = false;
		projectionWorldY = 0f;
	}

	public override bool Equals(object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ is GroundAlignedGridCircleData)
		{
			return Equals((GroundAlignedGridCircleData)BPNAMLNEDMJ);
		}
		return false;
	}

	public override int GetHashCode()
	{
		int num = circleId;
		num = (num * 397) ^ center.GetHashCode();
		num = (num * 397) ^ radius.GetHashCode();
		num = (num * 397) ^ materialId;
		num = (num * 397) ^ hasExpectedHeight.GetHashCode();
		if (hasExpectedHeight)
		{
			num = (num * 397) ^ expectedWorldY.GetHashCode();
		}
		num = (num * 397) ^ hasProjectionHeight.GetHashCode();
		if (hasProjectionHeight)
		{
			num = (num * 397) ^ projectionWorldY.GetHashCode();
		}
		return num;
	}

	public bool Equals(GroundAlignedGridCircleData FAGMGGJEEDO)
	{
		if (JDCCPMKECMD(FAGMGGJEEDO) && hasProjectionHeight == FAGMGGJEEDO.hasProjectionHeight)
		{
			if (hasProjectionHeight)
			{
				return projectionWorldY.Equals(FAGMGGJEEDO.projectionWorldY);
			}
			return true;
		}
		return false;
	}
}
