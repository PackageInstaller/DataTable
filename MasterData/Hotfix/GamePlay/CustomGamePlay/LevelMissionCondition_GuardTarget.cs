#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public sealed class LevelMissionCondition_GuardTarget : LevelMissionConditionBase
{
	private float mHangingUpStartTime = -1f;

	private float mStartTime = float.MinValue;

	public override void Clear()
	{
		mHangingUpStartTime = -1f;
		mStartTime = float.MinValue;
		base.Clear();
	}

	public override void DoHangingUp(bool _clear)
	{
		base.DoHangingUp(_clear);
		if (!_clear)
		{
			mHangingUpStartTime = mWorld.CommandFrameTime;
		}
	}

	public override void DoHangingUpEnd(bool _preClear)
	{
		base.DoHangingUpEnd(_preClear);
		if (_preClear)
		{
			mStartTime = mWorld.CommandFrameTime;
			mMission.ChangeCreateTime(mCreateTime);
		}
		else if (!(mHangingUpStartTime < 0f))
		{
			mTotalTime += mWorld.CommandFrameTime - mHangingUpStartTime;
			mTargetNum = (int)mTotalTime;
		}
	}

	protected override bool InitConfig(LevelMissionConditionParams _conditionParamsXls)
	{
		base.InitConfig(_conditionParamsXls);
		List<int> initParamA = _conditionParamsXls.InitParamA;
		if (initParamA.Count == 0)
		{
			Log.Error($"[LevelMission]Create Mission Error!!!【GuardTarget】 Condition InitParamA Count is 0 !!! MissionId : [{mMission.Id}] ConditionId : [{mId}]");
			return false;
		}
		Entity entity = mWorld.GetEntity(mTargetEntityId);
		lastPos = ((entity == null) ? ((float3?)null) : entity.GetComponent<TransformPositionComponent>()?.LogicPosition);
		lastRot = ((entity == null) ? ((quaternion?)null) : entity.GetComponent<TransformRotationComponent>()?.LogicRotation.ToQuaternion().ToQuaternion());
		mTotalTime = initParamA[0];
		mStartTime = mMission.CreateTime;
		return true;
	}

	public override bool Check()
	{
		if (mRet)
		{
			return true;
		}
		if (mHangingUp)
		{
			return false;
		}
		mRet = mStartTime + mTotalTime < mWorld.CommandFrameTime;
		if (mRet)
		{
			mDirty = true;
		}
		return mRet;
	}
}
