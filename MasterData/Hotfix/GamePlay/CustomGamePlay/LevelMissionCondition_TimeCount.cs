#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using cfg.common;

namespace CustomGamePlay;

public sealed class LevelMissionCondition_TimeCount : LevelMissionConditionBase
{
	private float mHangingUpStartTime = -1f;

	public override void Clear()
	{
		if (mConditionXls != null && mConditionXls.InitParamB.Count > 1 && mConditionXls.InitParamB[0] > 0)
		{
			LevelUtils.RemoveTimeCountTips(mWorld, (uint)mConditionXls.InitParamB[1]);
		}
		mHangingUpStartTime = -1f;
		mCreateTime = float.MinValue;
		base.Clear();
	}

	public override void DoHangingUp(bool _clear)
	{
		base.DoHangingUp(_clear);
		if (!_clear)
		{
			mHangingUpStartTime = mWorld.CommandFrameTime;
		}
		if (mConditionXls != null && mConditionXls.InitParamB.Count > 1 && mConditionXls.InitParamB[0] > 0)
		{
			LevelUtils.RemoveTimeCountTips(mWorld, (uint)mConditionXls.InitParamB[1]);
		}
	}

	public override void DoHangingUpEnd(bool _preClear)
	{
		base.DoHangingUpEnd(_preClear);
		if (!_preClear && !(mHangingUpStartTime < 0f))
		{
			mTotalTime += mWorld.CommandFrameTime - mHangingUpStartTime;
			mTargetNum = (int)mTotalTime;
		}
	}

	protected override void OnChangeCreateTime()
	{
		base.OnChangeCreateTime();
		if (mConditionXls != null && mConditionXls.InitParamB.Count > 1 && mConditionXls.InitParamB[0] > 0)
		{
			LevelUtils.RemoveTimeCountTips(mWorld, (uint)mConditionXls.InitParamB[1]);
			uint startFrame = (uint)(mCreateTime * 1000f);
			LevelUtils.AddTimeCountTips(mWorld, (uint)mConditionXls.InitParamB[1], startFrame, (uint)(mTargetNum * 1000));
		}
	}

	protected override bool InitConfig(LevelMissionConditionParams _conditionParamsXls)
	{
		base.InitConfig(_conditionParamsXls);
		List<int> initParamA = _conditionParamsXls.InitParamA;
		if (initParamA.Count == 0)
		{
			Log.Error($"[LevelMission]Create Mission Error!!!【TimeCount】 Condition InitParamA Count is 0 !!! MissionId : [{mMission.Id}] ConditionId : [{mId}]");
			return false;
		}
		mTotalTime = initParamA[0];
		mTargetNum = (int)mTotalTime;
		mCreateTime = mMission.CreateTime;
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
		mCurNum = (int)(mWorld.CommandFrameTime - mCreateTime);
		mListen = true;
		mRet = mCreateTime + mTotalTime < mWorld.CommandFrameTime;
		if (mRet)
		{
			mDirty = true;
		}
		return mRet;
	}

	public override bool NeedCheckListen()
	{
		return Listen;
	}
}
