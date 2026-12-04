using UnityEngine;
using UnityEngine.AI;

namespace Koenigz.PerfectCulling.SamplingProviders;

[RequireComponent(typeof(PerfectCullingBakingBehaviour))]
[DisallowMultipleComponent]
[ExecuteAlways]
public class ExcludeTooFarFromNavMeshSamplingProvider : SamplingProviderBase
{
	[SerializeField]
	private float distance = 2.5f;

	[Header("Maximum allowance on XZ plane (makes sure only straight up hits are allowed)")]
	[SerializeField]
	[Range(0f, 1f)]
	private float maxDistanceX = 0.25f;

	[SerializeField]
	[Range(0f, 1f)]
	private float maxDistanceZ = 0.25f;

	[Header("Allows to exclude cells below NavMesh (assumes Y is up)")]
	[SerializeField]
	private bool excludeBelowNavMesh = true;

	public override string Name => "ExcludeTooFarFromNavMeshSamplingProvider";

	public override void InitializeSamplingProvider()
	{
	}

	public override bool IsSamplingPositionActive(PerfectCullingBakingBehaviour bakingBehaviour, Vector3 pos)
	{
		if (!NavMesh.SamplePosition(pos, out var hit, distance, -1))
		{
			return false;
		}
		Vector3 normalized = (pos - hit.position).normalized;
		if (excludeBelowNavMesh && normalized.y < float.Epsilon)
		{
			return false;
		}
		if (Mathf.Abs(hit.position.x - pos.x) > maxDistanceX)
		{
			return false;
		}
		if (Mathf.Abs(hit.position.z - pos.z) > maxDistanceZ)
		{
			return false;
		}
		return true;
	}
}
