#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay.MessageService;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class LevelMissionSystem : ExecuteSystemBase<Game>
{
	private List<LevelMissionData> mFrameRemoveMissionDataList;

	private List<LevelMissionData> mFrameStateChangeMissionList;

	private HashSet<uint> mFrameProgressDirtySet;

	private bool mFrameDirty;

	private LevelMissionComponent mLevelMissionComponent;

	private LevelMissionGroupComponent mLevelMissionGroupComponent;

	public LevelMissionSystem()
		: base((IMatcher)null)
	{
		mFrameProgressDirtySet = new HashSet<uint>();
		mFrameRemoveMissionDataList = new List<LevelMissionData>();
		mFrameStateChangeMissionList = new List<LevelMissionData>();
	}

	private bool FrameReset(out World _world)
	{
		_world = GetWorld();
		if (_world == null)
		{
			return false;
		}
		mLevelMissionComponent = _world.GetSingletonComponent<LevelMissionComponent>();
		if (mLevelMissionComponent == null)
		{
			return false;
		}
		mLevelMissionGroupComponent = _world.GetSingletonComponent<LevelMissionGroupComponent>();
		if (mLevelMissionGroupComponent == null)
		{
			return false;
		}
		mFrameRemoveMissionDataList.Clear();
		mFrameStateChangeMissionList.Clear();
		mFrameProgressDirtySet.Clear();
		mFrameDirty = false;
		return true;
	}

	public override void Execute()
	{
		if (!FrameReset(out World _world))
		{
			return;
		}
		CreateLevelMissions();
		foreach (LevelMissionData value in mLevelMissionComponent.GetAllLevelMissionDataDic().Values)
		{
			TickSingleLevelMission(value);
		}
		int num = 0;
		foreach (LevelMissionData mFrameStateChangeMission in mFrameStateChangeMissionList)
		{
			if (mFrameStateChangeMission.State == ELevelMissionState.Success)
			{
				num++;
			}
			_world.GetService<IMessageSystem>("MessageService")?.DoBroadCast(6801u, mFrameStateChangeMission.Index, mFrameStateChangeMission.Id, mFrameStateChangeMission.State);
		}
		if (num > 0 && _world.IsRunningDedicatedServer())
		{
			GameTaskEvent oneObject = CommonObjectPool.Instance().GetOneObject<GameTaskEvent>();
			oneObject.count = num;
			GameStatisEventUtil.AddEvent(_world, oneObject);
		}
		if (mFrameRemoveMissionDataList.Count > 0)
		{
			foreach (LevelMissionData mFrameRemoveMissionData in mFrameRemoveMissionDataList)
			{
				mLevelMissionComponent.RemoveLevelMission(mFrameRemoveMissionData.Index);
				mLevelMissionGroupComponent.RemoveLeveLMission(mFrameRemoveMissionData);
				LevelMissionUtils.PushLevelMissionData(mFrameRemoveMissionData);
			}
			mFrameDirty = true;
		}
		if (mFrameProgressDirtySet.Count > 0)
		{
			foreach (uint item in mFrameProgressDirtySet)
			{
				LevelMissionData levelMissionData = mLevelMissionComponent.GetLevelMissionData(item);
				if (levelMissionData != null && levelMissionData.GetAllTargetNum() > 0)
				{
					levelMissionData.CheckBroadCastProgress();
				}
			}
		}
		if (mFrameDirty)
		{
			_world.GetSingletonEntity().ModifyComponent<LevelMissionComponent>(1);
		}
	}

	private void CreateLevelMissions()
	{
		List<LevelMissionSpawnData> waitSpawnList = mLevelMissionComponent.GetWaitSpawnList();
		if (waitSpawnList.Count != 0)
		{
			for (int i = 0; i < waitSpawnList.Count; i++)
			{
				SpawnLevelMission(waitSpawnList[i]);
			}
			waitSpawnList.Clear();
			mFrameDirty = true;
		}
	}

	private void SpawnLevelMission(in LevelMissionSpawnData _data)
	{
		long instanceId = _data.InstanceId;
		LevelMission levelMission = GetWorld().GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbLevelMission.Get(instanceId);
		if (levelMission == null)
		{
			Log.Error($"[LevelMission][LevelMissionUtils]CreateLevelMissionData Error!!! Cannot Find MissionId [{instanceId}] in LevelMission Xls!!!");
			return;
		}
		if (mLevelMissionGroupComponent.CheckLevelMissionGroupState(levelMission.GroupId, ELevelMissionGroupState.Finished))
		{
			Log.Error($"[LevelMission][LevelMissionUtils]CreateLevelMissionData Error!!! LevelMission Group Has Finished!!! GroupId : [{levelMission.GroupId}] MissionId [{instanceId}]");
			return;
		}
		LevelMissionData levelMissionData = LevelMissionUtils.PopLeveLMissionData();
		if (!levelMissionData.Init(GetWorld(), instanceId, LevelMissionUtils.GenerateLevelMissionIndex(), _data.IsInsertMission, GetWorld().CommandFrameTime))
		{
			LevelMissionUtils.PushLevelMissionData(levelMissionData);
			return;
		}
		long conflictType = levelMission.ConflictType;
		if (conflictType != 0L)
		{
			LevelMissionData conflictLevelMission = mLevelMissionComponent.GetConflictLevelMission(conflictType);
			if (conflictLevelMission != null)
			{
				if (conflictType < 0)
				{
					LevelMissionUtils.PushLevelMissionData(levelMissionData);
					return;
				}
				conflictLevelMission.DoClear();
			}
		}
		if (mLevelMissionGroupComponent.CheckLevelMissionGroupState(levelMission.GroupId, ELevelMissionGroupState.CloseAndClear))
		{
			levelMissionData.DoHangingUp(_clearData: true);
		}
		else if (mLevelMissionGroupComponent.CheckLevelMissionGroupState(levelMission.GroupId, ELevelMissionGroupState.CloseNotClear))
		{
			levelMissionData.DoHangingUp(_clearData: false);
		}
		else
		{
			levelMissionData.DoActive();
		}
		if (!mLevelMissionComponent.AddLevelMission(levelMissionData))
		{
			LevelMissionUtils.PushLevelMissionData(levelMissionData);
			return;
		}
		mLevelMissionGroupComponent.AddLevelMission(levelMissionData);
		GetWorld().GetService<IMessageSystem>("MessageService")?.DoBroadCast(6801u, levelMissionData.Index, levelMissionData.Id, levelMissionData.State);
	}

	private void TickSingleLevelMission(LevelMissionData _levelMissionData)
	{
		ELevelMissionState state = _levelMissionData.State;
		if (state != ELevelMissionState.Create && ELevelMissionState.HangingUp != state)
		{
			if (ELevelMissionState.Success == state || ELevelMissionState.Failure == state || ELevelMissionState.Clear == state)
			{
				mFrameRemoveMissionDataList.Add(_levelMissionData);
			}
			else if (TickLeveLMissionConditionGroupList(_levelMissionData.FailureConditionList))
			{
				_levelMissionData.DoFailure();
				mLevelMissionComponent.ModifyLevelMission(_levelMissionData);
				mFrameStateChangeMissionList.Add(_levelMissionData);
			}
			else if (TickLeveLMissionConditionGroupList(_levelMissionData.SuccessConditionList))
			{
				_levelMissionData.DoSuccess();
				mLevelMissionComponent.ModifyLevelMission(_levelMissionData);
				mFrameStateChangeMissionList.Add(_levelMissionData);
			}
		}
	}

	private bool TickLeveLMissionConditionGroupList(List<LevelMissionConditionBaseGroup> _levelMissionConditionBaseGroupList)
	{
		foreach (LevelMissionConditionBaseGroup _levelMissionConditionBaseGroup in _levelMissionConditionBaseGroupList)
		{
			if (TickLevelSingleMissionConditionGroup(_levelMissionConditionBaseGroup))
			{
				return true;
			}
		}
		return false;
	}

	private bool TickLevelSingleMissionConditionGroup(LevelMissionConditionBaseGroup _conditionBaseGroup)
	{
		bool flag = true;
		LevelMissionData parentMission = _conditionBaseGroup.ParentMission;
		foreach (LevelMissionConditionBase conditionBase in _conditionBaseGroup.ConditionBaseList)
		{
			TickSingleLevelMissionConditionListen(conditionBase, parentMission);
			if (!TickSingleLevelMissionCondition(conditionBase, parentMission))
			{
				flag = false;
			}
		}
		if (flag)
		{
			_conditionBaseGroup.SetFinished();
		}
		return flag;
	}

	private bool TickSingleLevelMissionCondition(LevelMissionConditionBase _conditionBase, LevelMissionData _levelMissionData)
	{
		bool result = _conditionBase.Check();
		if (!_conditionBase.Dirty)
		{
			return result;
		}
		mLevelMissionComponent.ModifyLevelMissionCondition(_conditionBase);
		mLevelMissionComponent.ModifyLevelMission(_levelMissionData);
		_conditionBase.ResetDirty();
		mFrameDirty = true;
		return result;
	}

	private void TickSingleLevelMissionConditionListen(LevelMissionConditionBase _conditionBase, LevelMissionData _levelMissionData)
	{
		_conditionBase.Check();
		if (_conditionBase.NeedCheckListen() && mLevelMissionComponent.CheckProgressListened(_levelMissionData.Id))
		{
			mFrameProgressDirtySet.Add(_levelMissionData.Index);
		}
	}
}
