#define LOG_WARNING
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay.MessageService;
using cfg.AI;
using cfg.common;

namespace CustomGamePlay;

public sealed class LevelMissionCondition_KillTargetRaceObject : LevelMissionConditionBase
{
	private int mMonsterRace;

	public override void Clear()
	{
		mMonsterRace = -1;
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
		mMonsterRace = ((mCnt >= initParamA.Count) ? (-1) : initParamA[mCnt]);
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
		if (!mHangingUp)
		{
			if (!_race.HasValue)
			{
				Log.Warning($"[LevelMission]【KillTargetRaceObject】OnAiDead But Race Is Null!!! MissionId : [{mMission.Id}] ConditionId : [{mId}] _eventName : {_eventName} _monsterXlsId : {_monsterXlsId}");
			}
			else if ((-1 == mMonsterRace || _race.Value == (Race)mMonsterRace) && CheckEventName(_eventName))
			{
				lastPos = pos;
				mCurNum++;
				mRet = mCurNum >= mTargetNum;
				mDirty = true;
				_ = mRet;
			}
		}
	}

	public override bool Check()
	{
		return mRet;
	}
}
