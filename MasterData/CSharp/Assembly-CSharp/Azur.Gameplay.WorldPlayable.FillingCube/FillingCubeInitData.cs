using System;
using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.FillingCube;

public struct FillingCubeInitData
{
	public int cubeSize;

	public List<FillingCubePieceData> pieces;

	public List<Vector3Int> removedVoxels;

	public Action onSuccess;

	public Action onStop;
}
