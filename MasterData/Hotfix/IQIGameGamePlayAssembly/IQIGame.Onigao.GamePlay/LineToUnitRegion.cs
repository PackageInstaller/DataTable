using DTT.AreaOfEffectRegions;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;
using LFloatMath.Math;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class LineToUnitRegion : LineRegionBase
{
	[SerializeField]
	private Transform mLockTrans;

	[SerializeField]
	private Transform mLockBodyTrans;

	[SerializeField]
	private Transform mLinePointTrans;

	[SerializeField]
	private CircleRegion mRangeRegion;

	[SerializeField]
	public int targetRange = 2;

	private Transform mFrom;

	private Transform mTarget;

	private Vector3 mLineTarget;

	public float MaxLength;

	private void LateUpdate()
	{
		if (!(mLockBodyTrans == null) && !(mLockTrans == null))
		{
			if ((bool)mTarget)
			{
				Vector3 position = mTarget.position;
				mLockTrans.position = position;
				mLockTrans.LookAt(ManagerCenter.UI.MainCamera.transform.position);
			}
			Vector3 position2 = mFrom.position;
			Vector3 vector = mLineTarget - position2;
			if (vector != Vector3.zero)
			{
				mLockBodyTrans.rotation = Quaternion.LookRotation(vector);
			}
			mLockBodyTrans.position = (position2 + mLineTarget) / 2f;
			mLockBodyTrans.localScale = new Vector3(1f, mLockBodyTrans.localScale.y, Mathf.Max(Length, 0f));
			mLinePointTrans.position = mLineTarget;
			mLinePointTrans.LookAt(ManagerCenter.UI.MainCamera.transform.position);
		}
	}

	public void Initialize(Transform rFrom, TargetSelect_InputUnit_ConfigData config)
	{
		mFrom = rFrom;
		MaxLength = new LFloat(isUseRawVal: true, config.range).ToFloat();
		if ((bool)mRangeRegion)
		{
			mRangeRegion.Radius = MaxLength;
		}
	}

	public void LineTarget(Vector3 dir)
	{
		Vector3 position = mFrom.position;
		mLineTarget = position + dir * MaxLength;
		Length = Vector3.Distance(mLineTarget, position);
	}

	public void LockTarget(Transform rTo)
	{
		mTarget = rTo;
		if ((bool)mLockTrans)
		{
			mLockTrans.gameObject.SetActive(mTarget);
			if ((bool)mTarget)
			{
				Vector3 position = mTarget.position;
				Length = Vector3.Distance(position, mFrom.position);
			}
		}
	}
}
