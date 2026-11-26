using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.FillingCube;

[CreateAssetMenu(fileName = "FillingCubeConfig", menuName = "Gameplay/FillingCubeConfig")]
public class FillingCubeConfig : ScriptableObject
{
	[Range(2f, 9f)]
	public int cubeSize = 3;

	public List<FillingCubePieceData> pieces = new List<FillingCubePieceData>();

	public List<Vector3Int> removedVoxels = new List<Vector3Int>();
}
