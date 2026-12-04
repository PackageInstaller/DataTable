using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public sealed class DirectionGuideData_ForcePos : DirectionGuideDataBase
{
	protected override bool InitConfig()
	{
		if (!base.InitConfig())
		{
			return false;
		}
		mRealTargetPos = mForceTargetPos + mTargetShift;
		return true;
	}

	public override void CheckFinished(Vector3 _cameraPos)
	{
		base.CheckFinished(_cameraPos);
		float num = Vector3.SqrMagnitude(mRealTargetPos - _cameraPos);
		mFinished = mTargetRange > 0f && num < mTargetRange;
		mDistance = ((!mFinished) ? ((int)Mathf.Sqrt(num)) : 0);
	}
}
