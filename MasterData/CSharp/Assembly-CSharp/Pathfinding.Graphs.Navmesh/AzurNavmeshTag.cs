using AzurEngine.Streaming.Utils;
using UnityEngine;

namespace Pathfinding.Graphs.Navmesh;

[DisallowMultipleComponent]
public class AzurNavmeshTag : MonoBehaviour
{
	public EAzurNavmeshTag m_Tag;

	public static EAzurNavmeshTag FromBakingFlag(SceneBakingFlag.BakingFlag flag)
	{
		switch (flag)
		{
		case SceneBakingFlag.BakingFlag.Props:
		case SceneBakingFlag.BakingFlag.Rock:
			return EAzurNavmeshTag.Solid;
		case SceneBakingFlag.BakingFlag.Building:
		case SceneBakingFlag.BakingFlag.Stable:
			return EAzurNavmeshTag.Hollow;
		case SceneBakingFlag.BakingFlag.Water:
			return EAzurNavmeshTag.Water;
		case SceneBakingFlag.BakingFlag.Tree:
		case SceneBakingFlag.BakingFlag.LowTree:
		case SceneBakingFlag.BakingFlag.HighTree:
			return EAzurNavmeshTag.Obstacle;
		default:
			return EAzurNavmeshTag.Ignore;
		}
	}

	public static RecastMeshGatherer.GatheredMesh ApplyNavMeshTag(RecastMeshGatherer.GatheredMesh gatheredMesh, EAzurNavmeshTag tag)
	{
		gatheredMesh.flatten = false;
		gatheredMesh.solid = tag == EAzurNavmeshTag.Solid || tag == EAzurNavmeshTag.Obstacle || tag == EAzurNavmeshTag.Water;
		gatheredMesh.terrain = tag == EAzurNavmeshTag.Terrain;
		switch (tag)
		{
		case EAzurNavmeshTag.Obstacle:
			gatheredMesh.area = -1;
			break;
		case EAzurNavmeshTag.Water:
			gatheredMesh.area = 1;
			gatheredMesh.areaIsTag = true;
			break;
		}
		return gatheredMesh;
	}
}
