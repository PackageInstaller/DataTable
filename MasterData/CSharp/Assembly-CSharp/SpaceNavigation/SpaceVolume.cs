using System;
using UnityEngine;

namespace SpaceNavigation;

[ExecuteInEditMode]
public sealed class SpaceVolume : MonoBehaviour
{
	public Vector3 actualSize = new Vector3(100f, 100f, 100f);

	[Min(0.5f)]
	public float maxAgentRadius = 4f;

	[Tooltip("Refined cell size in meters (power of 2, 0.5..8); coarse = 4x. Re-bake after changing.")]
	public float fineResolution = 1f;

	public Collider[] heightLimiterColliders = Array.Empty<Collider>();

	public Collider[] terrainLimiterColliders = Array.Empty<Collider>();

	public bool useAllSceneTerrains;

	public Bounds MainBounds => new Bounds(transform.position, actualSize);

	public Collider[] EffectiveTerrainLimiterColliders
	{
		get
		{
			if (!useAllSceneTerrains)
			{
				return terrainLimiterColliders;
			}
			return SpaceVolumeData.AllSceneTerrainColliders();
		}
	}

	public void OnValidate()
	{
		SpaceVolumeData.Validate(ref actualSize, ref maxAgentRadius, ref fineResolution);
	}

	public void ValidateConfig()
	{
		OnValidate();
	}

	public SpaceVolumeData ToData()
	{
		return new SpaceVolumeData
		{
			name = gameObject.name,
			worldCenter = transform.position,
			actualSize = actualSize,
			maxAgentRadius = maxAgentRadius,
			fineResolution = fineResolution,
			heightLimiterColliders = (((Collider[])heightLimiterColliders?.Clone()) ?? Array.Empty<Collider>()),
			terrainLimiterColliders = (((Collider[])terrainLimiterColliders?.Clone()) ?? Array.Empty<Collider>()),
			useAllSceneTerrains = useAllSceneTerrains
		};
	}
}
