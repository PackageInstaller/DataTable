using UnityEngine;

namespace CSnap.Core;

[CreateAssetMenu(menuName = "Level/Cover", fileName = "CoverSystemConfig")]
public class NavMeshCoverConfig : ScriptableObject
{
	public bool EnableDynamicNavMesh;
}
