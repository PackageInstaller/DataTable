using UnityEngine;

namespace Koenigz.PerfectCulling;

public static class DefaultSamplingProvider
{
	public enum Result
	{
		None,
		IncludeCell,
		ExcludeCell
	}

	private static PerfectCullingExcludeVolume[] m_excludeVolumes;

	private static PerfectCullingAlwaysIncludeVolume[] m_alwaysIncludeVolumes;

	public static void InitializeSamplingProvider()
	{
		m_excludeVolumes = Object.FindObjectsOfType<PerfectCullingExcludeVolume>();
		m_alwaysIncludeVolumes = Object.FindObjectsOfType<PerfectCullingAlwaysIncludeVolume>();
	}

	public static Result IsSamplingPositionActive(PerfectCullingBakingBehaviour bakingBehaviour, Vector3 pos)
	{
		PerfectCullingAlwaysIncludeVolume[] alwaysIncludeVolumes = m_alwaysIncludeVolumes;
		for (int i = 0; i < alwaysIncludeVolumes.Length; i++)
		{
			if (alwaysIncludeVolumes[i].IsPositionActive(bakingBehaviour, pos))
			{
				return Result.IncludeCell;
			}
		}
		PerfectCullingExcludeVolume[] excludeVolumes = m_excludeVolumes;
		for (int i = 0; i < excludeVolumes.Length; i++)
		{
			if (excludeVolumes[i].IsPositionActive(bakingBehaviour, pos))
			{
				return Result.ExcludeCell;
			}
		}
		return Result.None;
	}
}
