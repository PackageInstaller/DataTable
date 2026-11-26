using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Test.BrgDebug;

[Serializable]
public class BrgDebugGatherSettings
{
	[Header("当前所有加载的Tile")]
	public bool LoadedTiles;

	[HideInInspector]
	public bool ActiveObjects;

	[Header("范围内的Obj")]
	public bool ObjectsInRange;

	public float Range = 200f;

	public Vector3 OverridePosition = Vector3.zero;

	[Header("AOI")]
	public bool Aoi;

	public bool RefreshAoiGpu;
}
