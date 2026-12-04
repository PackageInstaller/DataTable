using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay.MessageService;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public sealed class LevelMissionCondition_CheckAreaEnemyNumLess : LevelMissionConditionBase
{
	private int mTargetInstance = -1;

	private bool mActive;

	public override void Clear()
	{
		base.Clear();
		mTargetInstance = -1;
		mActive = false;
	}

	public override void DoHangingUp(bool _clear)
	{
		base.DoHangingUp(_clear);
		if (_clear)
		{
			mActive = false;
		}
	}

	protected override bool InitConfig(LevelMissionConditionParams _conditionParamsXls)
	{
		base.InitConfig(_conditionParamsXls);
		List<int> initParamA = _conditionParamsXls.InitParamA;
		List<int> initParamB = _conditionParamsXls.InitParamB;
		mTargetInstance = ((mCnt >= initParamA.Count) ? (-1) : initParamA[mCnt]);
		mTargetNum = initParamB[mCnt];
		mCurNum = 0;
		return true;
	}

	protected override void AddListeners()
	{
		base.AddListeners();
		mWorld.GetService<IMessageSystem>("MessageService")?.AddListenerCB<string, int, uint>(31001u, OnBoundaryNumChange);
	}

	protected override void RemoveListeners()
	{
		base.RemoveListeners();
		mWorld.GetService<IMessageSystem>("MessageService")?.RemoveListenerCB<string, int, uint>(31001u, OnBoundaryNumChange);
	}

	private void OnBoundaryNumChange(string _eventName, int _instanceId, uint _interactId)
	{
		if (mRet || mHangingUp || !CheckEventName(_eventName))
		{
			return;
		}
		Entity entity = mWorld.GetEntity(_interactId);
		if (entity == null)
		{
			return;
		}
		BoundaryListenerComponent component = entity.GetComponent<BoundaryListenerComponent, Game>();
		if (component == null)
		{
			return;
		}
		int num = 0;
		if (component.CurMonsterTeamNum > 0)
		{
			foreach (uint stayEntity in component.StayEntityList)
			{
				Entity entity2 = mWorld.GetEntity(stayEntity);
				if (entity2 == null || !PawnUtil.CheckEntityType(entity2, GameTagEnumExtend.MonsterTag))
				{
					continue;
				}
				MonsterInfoComponent component2 = entity2.GetComponent<MonsterInfoComponent, Game>();
				if (component2 != null)
				{
					if (-1 != mTargetInstance && component2.InstanceInfo.Id != mTargetInstance)
					{
						return;
					}
					num++;
				}
			}
		}
		if (!mActive)
		{
			OnPrepareCallBack(num);
		}
		else
		{
			OnActiveCallBack(num);
		}
		_ = mRet;
	}

	private void OnPrepareCallBack(int _num)
	{
		if (_num > mTargetNum)
		{
			mCurNum = _num;
			mActive = true;
			mRet = false;
			mDirty = true;
		}
	}

	private void OnActiveCallBack(int _num)
	{
		if (_num != mCurNum)
		{
			mCurNum = _num;
			mDirty = true;
			mRet = mCurNum <= mTargetNum;
		}
	}

	public override bool Check()
	{
		return mRet;
	}
}
