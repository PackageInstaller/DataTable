using UnityEngine;

namespace Koenigz.PerfectCulling.SamplingProviders;

[RequireComponent(typeof(PerfectCullingBakingBehaviour))]
[ExecuteAlways]
public class ExcludeInsideCollidersSamplingProvider : SamplingProviderBase
{
	private static readonly Collider[] OverlapCollidersNonAllocBuffer = new Collider[128];

	[Header("Notice: Concave MeshColliders are unsupported by PhysX and thus ignored")]
	public LayerMask layerMask = -1;

	public override string Name => "ExcludeInsideCollidersSamplingProvider";

	public override void InitializeSamplingProvider()
	{
	}

	public override bool IsSamplingPositionActive(PerfectCullingBakingBehaviour bakingBehaviour, Vector3 pos)
	{
		return Physics.OverlapSphereNonAlloc(pos, 0.01f, OverlapCollidersNonAllocBuffer, layerMask.value) <= 0;
	}
}
