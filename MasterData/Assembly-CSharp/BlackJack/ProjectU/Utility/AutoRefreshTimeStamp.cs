using System;
using UnityEngine;

namespace BlackJack.ProjectU.Utility;

public class AutoRefreshTimeStamp
{
	public int mCurTimeStamp = -1;

	public float mRefreshDelayTime = -1f;

	public void UpdateNeedRefresh(int _1, bool _1 = true, float _1 = 0f)
	{
		if (mCurTimeStamp != _1)
		{
			if (_1)
			{
				mCurTimeStamp = _1;
			}
			mRefreshDelayTime = Math.Max(0f, _1);
		}
	}

	public void Reset(int _1)
	{
		mCurTimeStamp = _1;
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
