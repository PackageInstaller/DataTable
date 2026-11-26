using System;
using SpaceNavigation.Chunked;
using UnityEngine;

namespace SpaceNavigation;

[Serializable]
public sealed class SpaceVolumeData
{
	public string name = "SpaceVolume";

	public Vector3 worldCenter;

	public Vector3 actualSize = new Vector3(100f, 100f, 100f);

	[Min(0.5f)]
	public float maxAgentRadius = 4f;

	public float fineResolution = 1f;

	public Collider[] heightLimiterColliders = Array.Empty<Collider>();

	public Collider[] terrainLimiterColliders = Array.Empty<Collider>();

	public bool useAllSceneTerrains = true;

	public Bounds MainBounds => new Bounds(worldCenter, actualSize);

	public Collider[] EffectiveTerrainLimiterColliders
	{
		get
		{
			if (!useAllSceneTerrains)
			{
				return terrainLimiterColliders;
			}
			return AllSceneTerrainColliders();
		}
	}

	public void ValidateConfig()
	{
		Validate(ref actualSize, ref maxAgentRadius, ref fineResolution);
	}

	internal static void Validate(ref Vector3 size, ref float radius, ref float resolution)
	{
		if (float.IsNaN(radius) || float.IsInfinity(radius))
		{
			radius = 4f;
		}
		else
		{
			radius = Mathf.Max(0.5f, radius);
		}
		if (!ChunkNavConfig.IsValidFineSize(resolution))
		{
			resolution = 1f;
		}
		size.x = Mathf.Max(0.01f, size.x);
		size.y = Mathf.Max(0.01f, size.y);
		size.z = Mathf.Max(0.01f, size.z);
	}

	public SpaceVolumeData DetachedSnapshot()
	{
		SpaceVolumeData spaceVolumeData = (SpaceVolumeData)MemberwiseClone();
		spaceVolumeData.heightLimiterColliders = ((Collider[])heightLimiterColliders?.Clone()) ?? Array.Empty<Collider>();
		spaceVolumeData.terrainLimiterColliders = ((Collider[])terrainLimiterColliders?.Clone()) ?? Array.Empty<Collider>();
		return spaceVolumeData;
	}

	internal static Collider[] AllSceneTerrainColliders()
	{
		Terrain[] array = UnityEngine.Object.FindObjectsOfType<Terrain>();
		if (array.Length == 0)
		{
			return Array.Empty<Collider>();
		}
		Collider[] array2 = new Collider[array.Length];
		int num = 0;
		for (int i = 0; i < array.Length; i++)
		{
			Collider component = array[i].GetComponent<Collider>();
			if (component != null)
			{
				array2[num++] = component;
			}
		}
		if (num == array2.Length)
		{
			return array2;
		}
		Array.Resize(ref array2, num);
		return array2;
	}
}
