using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

public class ImpactDecalUtil
{
	private static readonly Dictionary<QualityForDevice, float> SpawnHitEffectMaxDistance = new Dictionary<QualityForDevice, float>
	{
		{
			QualityForDevice.Ultra_Low,
			2f
		},
		{
			QualityForDevice.Low,
			5f
		},
		{
			QualityForDevice.Middle,
			35f
		},
		{
			QualityForDevice.High,
			50f
		}
	};

	private static readonly Dictionary<QualityForDevice, float> SpawnDecalEffectMaxDistance = new Dictionary<QualityForDevice, float>
	{
		{
			QualityForDevice.Ultra_Low,
			2f
		},
		{
			QualityForDevice.Low,
			5f
		},
		{
			QualityForDevice.Middle,
			35f
		},
		{
			QualityForDevice.High,
			50f
		}
	};

	public static readonly Dictionary<QualityForDevice, int> VfxRandomCount = new Dictionary<QualityForDevice, int>
	{
		{
			QualityForDevice.Ultra_Low,
			1
		},
		{
			QualityForDevice.Low,
			1
		},
		{
			QualityForDevice.Middle,
			2
		},
		{
			QualityForDevice.High,
			3
		}
	};

	public static bool CanSpawnHitEffect(World world, float3 position)
	{
		float3 worldCameraPosition = CameraUtil.GetWorldCameraPosition(world);
		float3 worldCameraForward = CameraUtil.GetWorldCameraForward(world);
		float num = SpawnHitEffectMaxDistance[GameExportDefine.CurrentQuality];
		float num2 = math.distance(position, worldCameraPosition);
		float3 y = math.normalize(position - worldCameraPosition);
		if (math.dot(worldCameraForward, y) <= 0f)
		{
			return false;
		}
		return num2 <= num;
	}

	public static bool CanSpawnDecalEffect(World world, float3 position)
	{
		float3 worldCameraPosition = CameraUtil.GetWorldCameraPosition(world);
		float3 worldCameraForward = CameraUtil.GetWorldCameraForward(world);
		float num = SpawnDecalEffectMaxDistance[GameExportDefine.CurrentQuality];
		float num2 = math.distance(position, worldCameraPosition);
		float3 y = math.normalize(position - worldCameraPosition);
		if (math.dot(worldCameraForward, y) <= 0f)
		{
			return false;
		}
		return num2 <= num;
	}
}
