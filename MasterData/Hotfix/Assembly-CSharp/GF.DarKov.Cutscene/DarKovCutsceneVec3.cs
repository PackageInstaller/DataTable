using System;
using UnityEngine;

namespace GF.DarKov.Cutscene;

[Serializable]
public struct DarKovCutsceneVec3
{
	public float x;

	public float y;

	public float z;

	public Vector3 ToVector3()
	{
		return new Vector3(x, y, z);
	}

	public static DarKovCutsceneVec3 From(Vector3 v)
	{
		DarKovCutsceneVec3 result = default;
		result.x = v.x;
		result.y = v.y;
		result.z = v.z;
		return result;
	}
}
