using System;
using UnityEngine;

namespace GF.DarKov.FogOfWar;

[Serializable]
public struct AABB2
{
	public Vector2 Min;

	public Vector2 Max;

	public Vector2 Center => 0.5f * (Min + Max);

	public Vector2 Extents => 0.5f * (Max - Min);

	public float Area
	{
		get
		{
			Vector2 vector = Max - Min;
			return Mathf.Max(0f, vector.x) * Mathf.Max(0f, vector.y);
		}
	}

	public static AABB2 ENANKOOJJEP(in AABB2 ACCGGGPIHAM, in AABB2 FMDHHEJLPML)
	{
		return new AABB2(Vector2.Min(ACCGGGPIHAM.Min, FMDHHEJLPML.Min), Vector2.Max(ACCGGGPIHAM.Max, FMDHHEJLPML.Max));
	}

	public static AABB2 KJGKNNEDDOD(in Vector2 OEKBDIEELED, float KKLLNAOJDIL)
	{
		Vector2 vector = new Vector2(KKLLNAOJDIL, KKLLNAOJDIL);
		return new AABB2(OEKBDIEELED - vector, OEKBDIEELED + vector);
	}

	public bool IGGEBPGCEDO(in AABB2 FAGMGGJEEDO)
	{
		if (Max.x < FAGMGGJEEDO.Min.x || Min.x > FAGMGGJEEDO.Max.x)
		{
			return false;
		}
		if (Max.y < FAGMGGJEEDO.Min.y || Min.y > FAGMGGJEEDO.Max.y)
		{
			return false;
		}
		return true;
	}

	public AABB2(Vector2 AHODKMPDNEP, Vector2 HIDMHKCBMGC)
	{
		Min = AHODKMPDNEP;
		Max = HIDMHKCBMGC;
	}
}
