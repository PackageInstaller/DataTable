using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay.MessageService;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class LevelMissionCondition_StrongHoldState : LevelMissionConditionBase
{
	private int mStrongHoldId;

	private int mTargetStateId;

	public override void Clear()
	{
		mStrongHoldId = -1;
		mTargetStateId = -1;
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
		List<int> initParamC = _conditionParamsXls.InitParamC;
		mStrongHoldId = ((mCnt >= initParamA.Count) ? (-1) : initParamA[mCnt]);
		mTargetStateId = initParamB[mCnt];
		mTargetNum = ((mCnt >= initParamC.Count) ? 1 : initParamC[mCnt]);
		mCurNum = 0;
		return true;
	}

	protected override void AddListeners()
	{
		base.AddListeners();
		mWorld.GetService<IMessageSystem>("MessageService").AddListenerCB<uint, EStrongHoldStateEnum>(31007u, OnStrongHoldStateChange);
	}

	protected override void RemoveListeners()
	{
		mWorld.GetService<IMessageSystem>("MessageService").RemoveListenerCB<uint, EStrongHoldStateEnum>(31007u, OnStrongHoldStateChange);
		base.RemoveListeners();
	}

	private void OnStrongHoldStateChange(uint _strongHoldEntityId, EStrongHoldStateEnum _curStateEnum)
	{
		if (mRet || mHangingUp || ELevelMissionState.Active != mMission.State || _curStateEnum != (EStrongHoldStateEnum)mTargetStateId)
		{
			return;
		}
		Entity entity = mWorld.GetEntity(_strongHoldEntityId);
		if (entity == null)
		{
			return;
		}
		CombatActorInteract combatActor = PawnUtil.GetCombatActor<CombatActorInteract>(entity);
		if (combatActor == null || !combatActor.CheckSubLogicType(EInteractTypeEnum.StrongHold))
		{
			return;
		}
		StrongHoldInstance strongHoldInstance = combatActor.GetStrongHoldInstance();
		if (strongHoldInstance != null && (-1 == mStrongHoldId || strongHoldInstance.Id == mStrongHoldId))
		{
			InteractNetDataComponent component = entity.GetComponent<InteractNetDataComponent, Game>();
			if (component != null && CheckEventName(component.EventName))
			{
				lastPos = combatActor.GetLogicPos();
				lastRot = combatActor.GetLogicRotation();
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
