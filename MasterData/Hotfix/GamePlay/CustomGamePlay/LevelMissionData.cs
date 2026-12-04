#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay.MessageService;
using cfg.common;

namespace CustomGamePlay;

public class LevelMissionData
{
	private World mWorld;

	private uint mIndex;

	private long mId;

	private int mDepth;

	private int mPriority;

	private float mCreateTime;

	private ELevelMissionState mState;

	private List<LevelMissionConditionBaseGroup> mSuccessConditionList;

	private List<LevelMissionConditionBaseGroup> mFailureConditionList;

	private List<int> mNeedNotifyProgressList;

	private int mGroupId;

	private LevelMission mLevelMissionXls;

	private bool mIsInsertMission;

	private bool HangingUpClearData;

	public uint NotifyFrame;

	public World World => mWorld;

	public uint Index => mIndex;

	public long Id => mId;

	public int Depth => mDepth;

	public int Priority => mPriority;

	public float CreateTime => mCreateTime;

	public int GroupId => mGroupId;

	public bool IsInsertMission => mIsInsertMission;

	public LevelMission LevelMissionXls => mLevelMissionXls;

	public ELevelMissionState State => mState;

	public List<LevelMissionConditionBaseGroup> SuccessConditionList => mSuccessConditionList;

	public List<LevelMissionConditionBaseGroup> FailureConditionList => mFailureConditionList;

	public List<int> NeedNotifyProgressList
	{
		get
		{
			return mNeedNotifyProgressList;
		}
		set
		{
			mNeedNotifyProgressList = value;
		}
	}

	public bool Init(World _world, long _instanceId, uint _index, bool _isInsertMission, float _createTime)
	{
		mWorld = _world;
		mIndex = _index;
		mId = _instanceId;
		mIsInsertMission = _isInsertMission;
		mCreateTime = _createTime;
		mSuccessConditionList = CollectionPool<List<LevelMissionConditionBaseGroup>, LevelMissionConditionBaseGroup>.Get();
		mFailureConditionList = CollectionPool<List<LevelMissionConditionBaseGroup>, LevelMissionConditionBaseGroup>.Get();
		mNeedNotifyProgressList = CollectionPool<List<int>, int>.Get();
		if (!InitConfig())
		{
			return false;
		}
		mState = ELevelMissionState.Create;
		return true;
	}

	public bool Init(World _world, LevelMissionNotifyData _levelMissionNotifyData)
	{
		mWorld = _world;
		mSuccessConditionList = CollectionPool<List<LevelMissionConditionBaseGroup>, LevelMissionConditionBaseGroup>.Get();
		mFailureConditionList = CollectionPool<List<LevelMissionConditionBaseGroup>, LevelMissionConditionBaseGroup>.Get();
		Modify(_levelMissionNotifyData);
		for (int i = 0; i < mLevelMissionXls.SuccessCondition.Count; i++)
		{
			LevelMissionConditionBaseGroup item = LevelMissionUtils.PopLevelMissionConditionGroup();
			mSuccessConditionList.Add(item);
		}
		for (int j = 0; j < mLevelMissionXls.FailureCondition.Count; j++)
		{
			LevelMissionConditionBaseGroup item2 = LevelMissionUtils.PopLevelMissionConditionGroup();
			mFailureConditionList.Add(item2);
		}
		return true;
	}

	public void Clear()
	{
		foreach (LevelMissionConditionBaseGroup mSuccessCondition in mSuccessConditionList)
		{
			LevelMissionUtils.PushLeveLMissionConditionGroup(mSuccessCondition);
		}
		foreach (LevelMissionConditionBaseGroup mFailureCondition in mFailureConditionList)
		{
			LevelMissionUtils.PushLeveLMissionConditionGroup(mFailureCondition);
		}
		mSuccessConditionList.Clear();
		mFailureConditionList.Clear();
		if (mSuccessConditionList != null)
		{
			CollectionPool<List<LevelMissionConditionBaseGroup>, LevelMissionConditionBaseGroup>.Release(mSuccessConditionList);
			mSuccessConditionList = null;
		}
		if (mFailureConditionList != null)
		{
			CollectionPool<List<LevelMissionConditionBaseGroup>, LevelMissionConditionBaseGroup>.Release(mFailureConditionList);
			mFailureConditionList = null;
		}
		if (mNeedNotifyProgressList != null)
		{
			CollectionPool<List<int>, int>.Release(mNeedNotifyProgressList);
			mNeedNotifyProgressList = null;
		}
		RemoveFlow();
		mLevelMissionXls = null;
		mState = ELevelMissionState.Create;
		mCreateTime = 0f;
		mId = -1L;
		mIndex = 0u;
		mDepth = -1;
		mWorld = null;
		mGroupId = 0;
		mPriority = 0;
		mIsInsertMission = false;
	}

	private bool InitConfig()
	{
		mLevelMissionXls = mWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbLevelMission.Get(mId);
		if (mLevelMissionXls == null)
		{
			Log.Error($"[LevelMission]Create Mission Error!!! Mission Id Not Exit In LevelMission Xls !!! MissionId : [{mId}]");
			return false;
		}
		if (mLevelMissionXls.SuccessCondition.Count == 0)
		{
			Log.Error($"[LevelMission]Create Mission Error!!! Mission Does Not Has Success Condition !!! MissionId : [{mId}]");
			return false;
		}
		mDepth = mLevelMissionXls.Depth;
		mGroupId = mLevelMissionXls.GroupId;
		mPriority = mLevelMissionXls.Priority;
		for (int i = 0; i < mLevelMissionXls.SuccessCondition.Count; i++)
		{
			LevelMissionConditionBaseGroup levelMissionConditionBaseGroup = LevelMissionUtils.PopLevelMissionConditionGroup();
			if (!levelMissionConditionBaseGroup.Init(this, i + 1, mLevelMissionXls.SuccessCondition[i]))
			{
				return false;
			}
			mSuccessConditionList.Add(levelMissionConditionBaseGroup);
		}
		for (int j = 0; j < mLevelMissionXls.FailureCondition.Count; j++)
		{
			LevelMissionConditionBaseGroup levelMissionConditionBaseGroup2 = LevelMissionUtils.PopLevelMissionConditionGroup();
			if (!levelMissionConditionBaseGroup2.Init(this, (j + 1) * -1, mLevelMissionXls.FailureCondition[j]))
			{
				return false;
			}
			mFailureConditionList.Add(levelMissionConditionBaseGroup2);
		}
		return true;
	}

	public void Modify(LevelMissionNotifyData _levelMissionNotifyData)
	{
		mId = _levelMissionNotifyData.Id;
		mIndex = _levelMissionNotifyData.Index;
		mDepth = _levelMissionNotifyData.Depth;
		mCreateTime = _levelMissionNotifyData.CreateTime;
		mState = _levelMissionNotifyData.State;
		mPriority = _levelMissionNotifyData.Priority;
		mIsInsertMission = _levelMissionNotifyData.IsInsertMission;
		mLevelMissionXls = mWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbLevelMission.Get(mId);
	}

	public void DoCreate()
	{
		if (mState != ELevelMissionState.Create)
		{
			mState = ELevelMissionState.Create;
		}
	}

	public void DoActive()
	{
		if (ELevelMissionState.Active != mState)
		{
			if (ELevelMissionState.HangingUp == mState)
			{
				DoHangingUpEnd();
				mState = ELevelMissionState.Active;
			}
			else
			{
				mState = ELevelMissionState.Active;
				CreateFlow();
				ChangeCreateTime(mWorld.CommandFrameTime);
			}
		}
	}

	public void DoSuccess()
	{
		if (ELevelMissionState.Success == mState)
		{
			return;
		}
		Log.Publish($"[LevelMission]MissionId [{mId}] Change State : 【{mState}】 ===> 【Success】 ！！！ MissionIndex : {mIndex}");
		mState = ELevelMissionState.Success;
		for (int i = 0; i < mLevelMissionXls.MissionDropType.Count; i++)
		{
			int num = mLevelMissionXls.MissionDropType[i];
			if (-1 == num)
			{
				continue;
			}
			if (i >= mLevelMissionXls.MissionDropNum.Count)
			{
				Log.Error($"[LevelMission]Mission Drop Error!!! MissionDropNum Has Different Number With MissionDropType !!! MissionId: [{mId}]");
				return;
			}
			switch (num)
			{
			case 1:
			{
				int score = mLevelMissionXls.MissionDropNum[i][0];
				LevelUtils.LevelAddTeamScore(mWorld, null, score, _allTeam: true);
				break;
			}
			case 2:
			{
				LevelModuleDataImpl_DropItem moduleDataImpl = LevelUtils.GetModuleDataImpl<LevelModuleDataImpl_DropItem>(World, EModuleCfgType.Drop);
				if (moduleDataImpl != null)
				{
					List<int> drop = mLevelMissionXls.MissionDropNum[i];
					for (int j = 0; j < mSuccessConditionList.Count && !mSuccessConditionList[j].TryDropItem(World, moduleDataImpl, drop); j++)
					{
					}
				}
				break;
			}
			case 3:
			{
				int num2 = mLevelMissionXls.MissionDropNum[i][0];
				LevelUtils.LevelAddBossProgress(World, num2);
				break;
			}
			}
		}
		if (mLevelMissionXls.PlayerCoinScoreBase > 0)
		{
			mWorld.GetService<IMessageSystem>("MessageService").DoBroadCast(3204u, mLevelMissionXls.PlayerCoinScoreBase);
		}
		if (mLevelMissionXls.FinishGroup)
		{
			mWorld.GetSingletonComponent<LevelMissionGroupComponent>(createNew: false)?.ChangeLevelMissionGroupState(mLevelMissionXls.GroupId, ELevelMissionGroupState.Finished);
		}
	}

	public void DoFailure()
	{
		if (ELevelMissionState.Failure != mState)
		{
			mState = ELevelMissionState.Failure;
		}
	}

	public void DoHangingUp(bool _clearData)
	{
		if (ELevelMissionState.HangingUp == mState)
		{
			return;
		}
		mState = ELevelMissionState.HangingUp;
		foreach (LevelMissionConditionBaseGroup mSuccessCondition in mSuccessConditionList)
		{
			mSuccessCondition.DoHangingUp(_clearData);
		}
		foreach (LevelMissionConditionBaseGroup mFailureCondition in mFailureConditionList)
		{
			mFailureCondition.DoHangingUp(_clearData);
		}
		HangingUpClearData = _clearData;
		if (HangingUpClearData)
		{
			RemoveFlow();
		}
		else
		{
			PauseFlow();
		}
	}

	public void DoHangingUpEnd()
	{
		float commandFrameTime;
		if (HangingUpClearData)
		{
			for (int i = 0; i < NeedNotifyProgressList.Count; i++)
			{
				NeedNotifyProgressList[i] = System.Math.Abs(NeedNotifyProgressList[i]);
			}
			CheckBroadCastProgress();
			CreateFlow();
			commandFrameTime = mWorld.CommandFrameTime;
		}
		else
		{
			ResumeFlow();
			commandFrameTime = mCreateTime;
		}
		foreach (LevelMissionConditionBaseGroup mSuccessCondition in mSuccessConditionList)
		{
			mSuccessCondition.DoHangingUpEnd(HangingUpClearData);
		}
		foreach (LevelMissionConditionBaseGroup mFailureCondition in mFailureConditionList)
		{
			mFailureCondition.DoHangingUpEnd(HangingUpClearData);
		}
		ChangeCreateTime(commandFrameTime);
	}

	public void DoClear()
	{
		if (ELevelMissionState.Clear != mState)
		{
			mState = ELevelMissionState.Clear;
		}
	}

	private void CreateFlow()
	{
		string flowPath = mLevelMissionXls.FlowPath;
		if (!string.IsNullOrEmpty(flowPath))
		{
			IFlowService service = mWorld.GetService<IFlowService>("FlowService");
			FlowCreateParamStruct flowCreateParamStruct = new FlowCreateParamStruct
			{
				Path = flowPath,
				FlowType = EFlowControllerType.Mission,
				IntParam = (int)mIndex,
				LongParam = mId,
				ForceChange = false
			};
			service?.AddFlow(_createParam: flowCreateParamStruct, _world: mWorld);
			service?.ActiveFlow(mWorld, EFlowControllerType.Mission, (int)mIndex);
		}
	}

	public void RemoveFlow()
	{
		if (!string.IsNullOrEmpty(mLevelMissionXls.FlowPath))
		{
			mWorld.GetService<IFlowService>("FlowService")?.RemoveFlow(mWorld, EFlowControllerType.Mission, (int)mIndex);
		}
	}

	private void PauseFlow()
	{
		if (!string.IsNullOrEmpty(mLevelMissionXls.FlowPath))
		{
			mWorld.GetService<IFlowService>("FlowService")?.PauseFlow(mWorld, EFlowControllerType.Mission, (int)mIndex);
		}
	}

	private void ResumeFlow()
	{
		if (!string.IsNullOrEmpty(mLevelMissionXls.FlowPath))
		{
			mWorld.GetService<IFlowService>("FlowService")?.ResumeFlow(mWorld, EFlowControllerType.Mission, (int)mIndex);
		}
	}

	public LevelMissionConditionBaseGroup GetLevelMissionConditionGroup(int _groupIndex)
	{
		LevelMissionConditionBaseGroup levelMissionConditionBaseGroup = ((_groupIndex > 0) ? mSuccessConditionList : mFailureConditionList)[math.abs(_groupIndex) - 1];
		if (!levelMissionConditionBaseGroup.Inited)
		{
			levelMissionConditionBaseGroup.Init(this, _groupIndex);
		}
		return levelMissionConditionBaseGroup;
	}

	public LevelMissionConditionBase GetLeveLMissionCondition(int _groupIndex, uint _conditionIndex)
	{
		return GetLevelMissionConditionGroup(_groupIndex).GetLevelMissionCondition(_conditionIndex);
	}

	public void ChangeCreateTime(float _time)
	{
		mCreateTime = _time;
		foreach (LevelMissionConditionBaseGroup mSuccessCondition in mSuccessConditionList)
		{
			mSuccessCondition.ChangeCreateTime(_time);
		}
		foreach (LevelMissionConditionBaseGroup mFailureCondition in mFailureConditionList)
		{
			mFailureCondition.ChangeCreateTime(_time);
		}
	}

	public int GetAllTargetNum()
	{
		int num = 0;
		foreach (LevelMissionConditionBaseGroup mSuccessCondition in mSuccessConditionList)
		{
			num += mSuccessCondition.GetAllTargetNum();
		}
		return num;
	}

	public int GetAllCurNum()
	{
		int num = 0;
		foreach (LevelMissionConditionBaseGroup mSuccessCondition in mSuccessConditionList)
		{
			num += mSuccessCondition.GetAllCurNum();
		}
		return num;
	}

	public void CheckBroadCastProgress()
	{
		if (GetAllTargetNum() <= 0)
		{
			return;
		}
		IMessageSystem service = World.GetService<IMessageSystem>("MessageService");
		float progress = GetProgress();
		if (NeedNotifyProgressList.Count <= 0)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < NeedNotifyProgressList.Count; i++)
		{
			num = NeedNotifyProgressList[i];
			if (num >= 0 && progress * 1000f > (float)num)
			{
				NeedNotifyProgressList[i] *= -1;
				service.DoBroadCast(6804u, Index, Id, progress);
			}
		}
	}

	public float GetProgress()
	{
		float num = 0f;
		float num2 = 0f;
		foreach (LevelMissionConditionBaseGroup mSuccessCondition in mSuccessConditionList)
		{
			num2 = mSuccessCondition.GetProgress();
			num = ((num2 > num) ? num2 : num);
		}
		return num;
	}
}
