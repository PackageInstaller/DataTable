using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Koenigz.PerfectCulling.SamplingProviders;

[RequireComponent(typeof(PerfectCullingBakingBehaviour))]
[ExecuteAlways]
public class ExcludeBelowColliderArraySamplingProvider : SamplingProviderBase
{
	private static readonly Collider[] OverlapCollidersNonAllocBuffer = new Collider[128];

	[Header("Exclude cells below colliders")]
	[SerializeField]
	private Collider[] excludeBelow;

	[Header("Offset")]
	[SerializeField]
	[Range(-10f, 10f)]
	private float offsetY = 1f;

	[Header("Exclude cells inside colliders")]
	[SerializeField]
	private bool excludeInsideColliders = true;

	public override string Name => "ExcludeBelowColliderArraySamplingProvider: " + ((excludeBelow != null) ? excludeBelow.Length.ToString() : "(null)");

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
			Collider[] array = excludeBelow;
			foreach (Collider collider in array)
			{
				if (collider == null)
				{
					continue;
				}
				if (collider.Raycast(new Ray(pos - vector, Vector3.up), out var _, float.MaxValue))
				{
					return false;
				}
				if (!excludeInsideColliders)
				{
					continue;
				}
				int num = Physics.OverlapSphereNonAlloc(pos, 0.01f, OverlapCollidersNonAllocBuffer);
				if (num <= 0)
				{
					continue;
				}
				for (int j = 0; j < num; j++)
				{
					if (OverlapCollidersNonAllocBuffer[j] == collider)
					{
						return false;
					}
				}
			}
		}
		finally
		{
			Physics.queriesHitBackfaces = queriesHitBackfaces;
		}
		return true;
	}

	public void Migrate(float kvKey, HashSet<Collider> kvValue)
	{
		offsetY = kvKey;
		excludeBelow = kvValue.ToArray();
	}
}
