using UnityEngine;

namespace CSnap.Client;

public struct FUICDData
{
	public const int KCDTYPE_NONE = 0;

	public const int KCDTYPE_PUBLIC = 1;

	public const int KCDTYPE_CD = 2;

	public uint entityId;

	public int cdType;

	public float curCDTime;

	public float maxCDTime;

	public float curPublicCDTime;

	public int curCount;

	public int maxCount;

	public bool isFreeze;

	public float cdFill
	{
		get
		{
			if (maxCDTime != 0f)
			{
				return curCDTime / maxCDTime;
			}
			return 0f;
		}
	}

	public float GetPublicCDFill(float maxCDTime)
	{
		if (maxCDTime != 0f)
		{
			return curPublicCDTime / maxCDTime;
		}
		return 0f;
	}

	public void DoUpdate(float deltaTime)
	{
		if (!isFreeze)
		{
			curCDTime -= deltaTime;
			curPublicCDTime -= deltaTime;
		}
		if (curCDTime <= 0f)
		{
			curCDTime = maxCDTime;
			curCount = Mathf.Min(curCount + 1, maxCount);
		}
		if (curPublicCDTime <= 0f)
		{
			curPublicCDTime = 0f;
		}
		if (curCount <= 0 && maxCount <= 0)
		{
			cdType = 0;
		}
		else if (curCount <= 0)
		{
			cdType = 2;
		}
		else if (curCount < maxCount)
		{
			cdType = 1;
		}
		else
		{
			cdType = 0;
		}
	}
}
