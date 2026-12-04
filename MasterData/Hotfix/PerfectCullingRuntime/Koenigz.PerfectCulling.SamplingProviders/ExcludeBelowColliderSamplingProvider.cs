using UnityEngine;

namespace Koenigz.PerfectCulling.SamplingProviders;

[RequireComponent(typeof(PerfectCullingBakingBehaviour))]
[ExecuteAlways]
public class ExcludeBelowColliderSamplingProvider : SamplingProviderBase
{
	[Header("Exclude cells below this collider")]
	[SerializeField]
	private Collider excludeBelow;

	[Header("Offset")]
	[SerializeField]
	[Range(-10f, 10f)]
	private float offsetY = 1f;

	public override string Name => "ExcludeBelowColliderSamplingProvider: " + ((excludeBelow != null) ? excludeBelow.name : "(null)");

	public override void InitializeSamplingProvider()
	{
	}

	public override bool IsSamplingPositionActive(PerfectCullingBakingBehaviour bakingBehaviour, Vector3 pos)
	{
		if (excludeBelow == null)
		{
			return true;
		}
		bool queriesHitBackfaces = Physics.queriesHitBackfaces;
		try
		{
			Physics.queriesHitBackfaces = true;
			Vector3 vector = new Vector3(0f, offsetY, 0f);
			if (excludeBelow.Raycast(new Ray(pos - vector, Vector3.up), out var _, float.MaxValue))
			{
				return false;
			}
		}
		finally
		{
			Physics.queriesHitBackfaces = queriesHitBackfaces;
		}
		return true;
	}

	public float GetOffsetY()
	{
		return offsetY;
	}

	public Collider GetCollider()
	{
		return excludeBelow;
	}
}
