using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay.MessageService;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public sealed class LevelMissionCondition_InteractStateChange : LevelMissionConditionBase
{
	private int mInteractId;

	private int mTargetStateId;

	public override void Clear()
	{
		mInteractId = -1;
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
		mInteractId = ((mCnt >= initParamA.Count) ? (-1) : initParamA[mCnt]);
		mTargetStateId = initParamB[mCnt];
		mTargetNum = ((mCnt >= initParamC.Count) ? 1 : initParamC[mCnt]);
		mCurNum = 0;
		return true;
	}

	protected override void AddListeners()
	{
		base.AddListeners();
		mWorld.GetService<IMessageSystem>("MessageService").AddListenerCB<uint, int>(30001u, CallBack);
	}

	protected override void RemoveListeners()
	{
		mWorld.GetService<IMessageSystem>("MessageService").RemoveListenerCB<uint, int>(30001u, CallBack);
		base.RemoveListeners();
	}

	private void CallBack(uint _interactId, int _stateId)
	{
		if (mHangingUp || _stateId != mTargetStateId)
		{
			return;
		}
		Entity entity = mWorld.GetEntity(_interactId);
		if (entity == null)
		{
			return;
		}
		InteractNetDataComponent component = entity.GetComponent<InteractNetDataComponent>();
		if (component != null && (-1 == mInteractId || component.InstanceId == mInteractId) && CheckEventName(component.EventName))
		{
			if (entity.GetComponent<BaseCombatActorComponent>().BaseCombatActor is CombatActorInteract combatActorInteract)
			{
				lastPos = combatActorInteract.GetLogicPos();
				lastRot = combatActorInteract.GetLogicRotation();
			}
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
