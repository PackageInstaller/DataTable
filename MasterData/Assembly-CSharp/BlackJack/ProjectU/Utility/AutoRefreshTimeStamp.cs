using System;
using UnityEngine;

namespace BlackJack.ProjectU.Utility;

public class AutoRefreshTimeStamp
{
	public int mCurTimeStamp = -1;

	public float mRefreshDelayTime = -1f;

	public void UpdateNeedRefresh(int p1, bool p2 = true, float p3 = 0f)
	{
		if (mCurTimeStamp != p1)
		{
			if (p2)
			{
				mCurTimeStamp = p1;
			}
			mRefreshDelayTime = Math.Max(0f, p3);
		}
	}

	public void Reset(int p1)
	{
		mCurTimeStamp = p1;
		mRefreshDelayTime = -1f;
	}

	public bool NeedUpdate()
	{
		if (mRefreshDelayTime >= 0f)
		{
			mRefreshDelayTime -= Time.deltaTime;
			if (mRefreshDelayTime < 0f)
			{
				return true;
			}
		}
		return false;
	}
}
