using System;
using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.FillingCube;

[Serializable]
public class FillingCubePieceData
{
	public int pieceId;

	public CubeFace assignedFace;

	public List<Vector3Int> voxelIndices = new List<Vector3Int>();

	public Vector3Int pivotIndex = Vector3Int.zero;

	public Quaternion targetRotation = Quaternion.identity;
}
