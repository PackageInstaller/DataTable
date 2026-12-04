using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class UTCAAimShapeOperator : IUTCAMonoOperator<UTCAAimCenterColorParam>, IUTCAMonoOperatorBase, IResetable, IUTCATickable
{
	public UTCAAimShapeConfig config;

	public void Init()
	{
		if (!(config != null))
		{
			return;
		}
		foreach (AimShapeInfo aimShapeInfo in config.AimShapeInfos)
		{
			if (aimShapeInfo != null)
			{
				aimShapeInfo.OriginSize = aimShapeInfo.TargetRectTransform.sizeDelta;
				aimShapeInfo.AimSize = aimShapeInfo.OriginSize * aimShapeInfo.SizeChangeScale;
			}
		}
	}

	public void OperateMono(UTCAAimCenterColorParam param)
	{
		SetTargetSize(param.crosshairHitEnemyEtc);
	}

	private void SetTargetSize(bool enemy)
	{
		if (!(config != null))
		{
			return;
		}
		foreach (AimShapeInfo aimShapeInfo in config.AimShapeInfos)
		{
			if (aimShapeInfo != null)
			{
				if (enemy)
				{
					aimShapeInfo.cachetargetAimShape = true;
					aimShapeInfo.cachediffSpeed = 1f / aimShapeInfo.SizeChangeTime;
				}
				else
				{
					aimShapeInfo.cachetargetAimShape = false;
					aimShapeInfo.cachediffSpeed = 1f / aimShapeInfo.SizeChangeTime;
				}
			}
		}
	}

	private void ResetTargetSize()
	{
		if (!(config != null))
		{
			return;
		}
		foreach (AimShapeInfo aimShapeInfo in config.AimShapeInfos)
		{
			if (aimShapeInfo != null)
			{
				aimShapeInfo.TargetRectTransform.sizeDelta = aimShapeInfo.OriginSize;
				aimShapeInfo.cacheCurrentLerp = 0f;
				aimShapeInfo.cachetargetAimShape = false;
				aimShapeInfo.cachediffSpeed = 0f;
			}
		}
	}

	public void Dispose()
	{
		ResetTargetSize();
	}

	public void TickProgress()
	{
		if (!(config != null))
		{
			return;
		}
		foreach (AimShapeInfo aimShapeInfo in config.AimShapeInfos)
		{
			if (aimShapeInfo != null && !CheckArrive(aimShapeInfo))
			{
				float num = aimShapeInfo.cachediffSpeed * Time.deltaTime;
				if (aimShapeInfo.cachetargetAimShape)
				{
					aimShapeInfo.cacheCurrentLerp = Mathf.Clamp01(aimShapeInfo.cacheCurrentLerp + num);
				}
				else
				{
					aimShapeInfo.cacheCurrentLerp = Mathf.Clamp01(aimShapeInfo.cacheCurrentLerp - num);
				}
				aimShapeInfo.TargetRectTransform.sizeDelta = Vector2.Lerp(aimShapeInfo.OriginSize, aimShapeInfo.AimSize, aimShapeInfo.cacheCurrentLerp);
			}
		}
	}

	private bool CheckArrive(AimShapeInfo shapeInfo)
	{
		if (shapeInfo.cachetargetAimShape)
		{
			return shapeInfo.cacheCurrentLerp >= 1f;
		}
		return shapeInfo.cacheCurrentLerp <= 0f;
	}

	public void Reset()
	{
	}
}
