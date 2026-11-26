using System;
using System.Collections.Generic;
using UnityEngine;

namespace Wonderm.VegetationNs;

[Serializable]
public class PatchData : ScriptableObject
{
	public int patchHash;

	public Vector3Int patchPos;

	public bool debugHide;

	[NonReorderable]
	public List<UnitData> units;

	private static List<UnitData> tempList;

	public static float PATCH_SIZE => 64f;

	public static float PATCH_LOAD_DIS => 1.5f;

	public static Vector3Int PATCH_GRID_SIZE => new Vector3Int((int)PATCH_SIZE, (int)PATCH_SIZE, (int)PATCH_SIZE);

	public bool culled { get; set; }

	public string fileName => $"{patchHash}.asset";

	public Vector3 GetPos(Vector3 shift)
	{
		float x = (float)patchPos.x * PATCH_SIZE;
		float y = (float)patchPos.y * PATCH_SIZE;
		float z = (float)patchPos.z * PATCH_SIZE;
		return new Vector3(x, y, z) + shift;
	}
}
