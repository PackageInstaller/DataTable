using System.Collections.Generic;
using CSnap.Math;
using CustomGamePlay.MessageService;
using cfg.AI;
using cfg.common;

namespace CustomGamePlay;

public sealed class LevelMissionCondition_KillTargetIdObject : LevelMissionConditionBase
{
	private int mMonsterId;

	public override void Clear()
	{
		mMonsterId = -1;
		base.Clear();
	}

	public override void DoHangingUp(bool _clear)
	{
		base.DoHangingUp(_clear);
		if (_clear)
		{
			mCurNum = 0;
		}
	}

	protected override bool InitConfig(LevelMissionConditionParams _conditionParamsXls)
	{
		base.InitConfig(_conditionParamsXls);
		List<int> initParamA = _conditionParamsXls.InitParamA;
		List<int> initParamB = _conditionParamsXls.InitParamB;
		mMonsterId = ((mCnt >= initParamA.Count) ? (-1) : initParamA[mCnt]);
		mTargetNum = initParamB[mCnt];
		mCurNum = 0;
		return true;
	}

	protected override void AddListeners()
	{
		base.AddListeners();
		mWorld.GetService<IMessageSystem>("MessageService").AddListenerCB<string, int, Race?, float3?>(6803u, OnAiDead);
	}

	protected override void RemoveListeners()
	{
		mWorld.GetService<IMessageSystem>("MessageService").RemoveListenerCB<string, int, Race?, float3?>(6803u, OnAiDead);
		base.RemoveListeners();
	}

	private void OnAiDead(string _eventName, int _monsterXlsId, Race? _race, float3? pos)
	{
		if (!mHangingUp && (-1 == mMonsterId || _monsterXlsId == mMonsterId) && CheckEventName(_eventName))
		{
			lastPos = pos;
			mCurNum++;
			mRet = mCurNum >= mTargetNum;
			mDirty = true;
			_ = mRet;
		}
	}

	public override bool Check()
	{
		return mRet;
	}
}
