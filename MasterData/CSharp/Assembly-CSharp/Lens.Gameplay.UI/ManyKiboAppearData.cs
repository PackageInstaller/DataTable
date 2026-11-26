using Azur.Gameplay.Core.Misc;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ManyKiboAppearData
{
	public int instanceId;

	public int sceneId;

	public int ruleId;

	public int petConfigId;

	public int mainKiboProbKey;

	public Vector3 worldPos;

	public float rangeRadius;

	public float expireAtRealtime;

	public double startTime;

	public double endTime;

	public int duration;

	public int starCatchCount;

	public ManyKiboAppearData(int instanceId, int sceneId, int ruleId, int petConfigId, int mainKiboProbKey, Vector3 worldPos, float rangeRadius, float expireAtRealtime, double startTime, double endTime, int duration)
	{
		this.instanceId = instanceId;
		this.sceneId = sceneId;
		this.ruleId = ruleId;
		this.petConfigId = petConfigId;
		this.mainKiboProbKey = mainKiboProbKey;
		this.worldPos = worldPos;
		this.rangeRadius = rangeRadius;
		this.expireAtRealtime = expireAtRealtime;
		this.startTime = startTime;
		this.endTime = endTime;
		this.duration = duration;
		starCatchCount = 0;
	}

	public bool IsExpired()
	{
		if (IsPermanent())
		{
			return false;
		}
		return TimeUtility.NowServer >= endTime;
	}

	public bool IsBeforeStart()
	{
		return TimeUtility.NowServer < startTime;
	}

	public bool IsPermanent()
	{
		return duration <= 0;
	}

	public float GetRemainSeconds()
	{
		if (expireAtRealtime <= 0f)
		{
			return 0f;
		}
		return Mathf.Max(0f, expireAtRealtime - Time.realtimeSinceStartup);
	}

	public bool IsInRange(Vector3 worldPosition)
	{
		if (rangeRadius <= 0f)
		{
			return false;
		}
		float num = worldPosition.x - worldPos.x;
		float num2 = worldPosition.y - worldPos.y;
		float num3 = worldPosition.z - worldPos.z;
		return num * num + num2 * num2 + num3 * num3 <= rangeRadius * rangeRadius;
	}
}
