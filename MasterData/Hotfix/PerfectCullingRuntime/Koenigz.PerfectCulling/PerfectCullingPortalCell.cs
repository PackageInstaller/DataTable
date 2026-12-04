using UnityEngine;
using UnityEngine.Serialization;

namespace Koenigz.PerfectCulling;

public class PerfectCullingPortalCell : MonoBehaviour
{
	[FormerlySerializedAs("CullingVolume")]
	public PerfectCullingVolume cullingVolume;

	private void OnEnable()
	{
		cullingVolume.AddPortalCell(this);
	}

	private void OnDisable()
	{
		cullingVolume.RemovePortalCell(this);
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireCube(transform.position, 0.25f * Vector3.one);
	}
}
