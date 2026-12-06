using System;
using System.Collections.Generic;
using UnityEngine;

namespace GPUGrass;

[Serializable]
public class GrassSphere
{
	public Vector3 position;

	public uint guid;

	public List<GrassData> grassDataList = new List<GrassData>();
}
