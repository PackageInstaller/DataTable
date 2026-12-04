#define LOG_PUBLISH
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay.MessageService;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public sealed class LevelMissionCondition_CheckAreaPlayerNumLess : LevelMissionConditionBase
{
	private bool mActive;

	private bool mFitConnectedPlayerNum;

	public override void Clear()
	{
		mActive = false;
		base.Clear();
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
		mTargetNum = _conditionParamsXls.InitParamA[mCnt];
		mFitConnectedPlayerNum = _conditionParamsXls.InitParamB.Count > 0 && _conditionParamsXls.InitParamB[0] == 1;
		if (mTargetNum == 0)
		{
			Log.Error($"[LevelMission]Create Mission Error!!!【CheckAreaPlayerNumLess】 Condition InitParamA Count is 0 !!! MissionId : [{mMission.Id}] ConditionId : [{mId}]");
			return false;
		}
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
		if (component != null)
		{
			int curPlayerTeamNum = component.CurPlayerTeamNum;
			if (!mActive)
			{
				OnPrepareCallBack(curPlayerTeamNum);
			}
			else
			{
				OnActiveCallBack(curPlayerTeamNum);
			}
			_ = mRet;
		}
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

	private void CheckRealTargetNum()
	{
		if (mFitConnectedPlayerNum && !mHangingUp)
		{
			IMatcher allRealPawnMatcher = CommonMatcher.AllRealPawnMatcher;
			Entity[] entities = mWorld.GetContexts().GetContext<Game>().GetGroup(allRealPawnMatcher)
				.GetEntities();
			int num = math.min(mTargetNum, entities.Length);
			mRet = mCurNum >= num;
		}
	}

	public override bool Check()
	{
		CheckRealTargetNum();
		return mRet;
	}
}
