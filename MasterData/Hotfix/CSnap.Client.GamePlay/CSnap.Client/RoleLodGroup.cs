using UnityEngine;

namespace CSnap.Client;

public class RoleLodGroup : MonoBehaviour
{
	[Header("LODGroup")]
	[SerializeField]
	private LODGroup LODGroup;

	[Header("LodBreak")]
	[SerializeField]
	private SkinnedMeshRenderer lodBreak;

	[Header("LOD1")]
	[SerializeField]
	private SkinnedMeshRenderer lodBreak1;

	[Header("LOD2")]
	[SerializeField]
	private SkinnedMeshRenderer lodBreak2;

	[Header("LOD3")]
	[SerializeField]
	private SkinnedMeshRenderer lodBreak3;
}
