using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay.MessageService;
using cfg.Level;
using cfg.common;

namespace CustomGamePlay;

public class LevelMissionUtils
{
	private static int LevelMissionPoolCapacity = 8;

	private static int LeveLMissionConditionGroupPoolCapacity = LevelMissionPoolCapacity * 2;

	private static int LevelMissionConditionPoolCapacity = LeveLMissionConditionGroupPoolCapacity;

	public static Stack<LevelMissionData> LevelMissionDataPool = new Stack<LevelMissionData>(LevelMissionPoolCapacity);

	public static Stack<LevelMissionConditionBaseGroup> LevelMissionConditionBaseGroupPool = new Stack<LevelMissionConditionBaseGroup>(LeveLMissionConditionGroupPoolCapacity);

	public static Dictionary<Type, Stack<LevelMissionConditionBase>> LevelMissionConditionPool = new Dictionary<Type, Stack<LevelMissionConditionBase>>(LevelMissionConditionPoolCapacity);

	private static uint mLevelMissionIndexCnt = 0u;

	private static uint mLevelMissionConditionIndexCnt = 0u;

	public static LevelMissionCondition_Default CreateDefaultLevelMissionCondition(World _world, LevelMissionData _levelMission, LevelMissionConditionNotifyData _conditionNotifyData)
	{
		LevelMissionCondition_Default levelMissionCondition_Default = PopLevelMissionConditionData<LevelMissionCondition_Default>();
		levelMissionCondition_Default.Init(_world, _levelMission, _conditionNotifyData);
		_levelMission.GetLevelMissionConditionGroup(_conditionNotifyData.GroupIndex).ConditionBaseList.Add(levelMissionCondition_Default);
		return levelMissionCondition_Default;
	}

	public static bool CreateLevelMissionCondition(World _world, LevelMissionConditionBaseGroup _conditionGroup, long _conditionId)
	{
		LevelMissionConditionParams levelMissionConditionParams = _world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbLevelMissionConditionParams.Get(_conditionId);
		if (levelMissionConditionParams == null)
		{
			return false;
		}
		return levelMissionConditionParams.ConditionType switch
		{
			EventCondition.AllKill => CreateCondition_AllKill(_world, _conditionGroup, levelMissionConditionParams), 
			EventCondition.KillTargetObject => CreateCondition_KillTargetIdObject(_world, _conditionGroup, levelMissionConditionParams), 
			EventCondition.KillTargetTypeObject => CreateCondition_KillTargetRaceObject(_world, _conditionGroup, levelMissionConditionParams), 
			EventCondition.MoveToTarget => CreateCondition_MoveToTarget(_world, _conditionGroup, levelMissionConditionParams), 
			EventCondition.GuardTarget => CreateCondition_GuardTarget(_world, _conditionGroup, levelMissionConditionParams), 
			EventCondition.TimeCount => CreateCondition_TimeCount(_world, _conditionGroup, levelMissionConditionParams), 
			EventCondition.OccupationArea => CreateCondition_OccupationAarea(_world, _conditionGroup, levelMissionConditionParams), 
			EventCondition.InteractStateChange => CreateCondition_InteractStateChange(_world, _conditionGroup, levelMissionConditionParams), 
			EventCondition.CheckAreaEnemyNumGreater => CreateCondition_CheckAreaEnemyNumGreater(_world, _conditionGroup, levelMissionConditionParams), 
			EventCondition.CheckAreaEnemyNumLess => CreateCondition_CheckAreaEnemyNumLess(_world, _conditionGroup, levelMissionConditionParams), 
			EventCondition.CheckAreaPlayerNumGreater => CreateCondition_CheckAreaPlayerNumGreater(_world, _conditionGroup, levelMissionConditionParams), 
			EventCondition.CheckAreaPlayerNumLess => CreateCondition_CheckAreaPlayerNumLess(_world, _conditionGroup, levelMissionConditionParams), 
			EventCondition.StrongHoldStateChange => CreateCondition_StrongHoldStateChange(_world, _conditionGroup, levelMissionConditionParams), 
			_ => false, 
		};
	}

	private static bool CreateCondition_AllKill(World _world, LevelMissionConditionBaseGroup _conditionGroup, LevelMissionConditionParams _conditionParamsXls)
	{
		LevelMissionCondition_AllKill levelMissionCondition_AllKill = PopLevelMissionConditionData<LevelMissionCondition_AllKill>();
		if (!levelMissionCondition_AllKill.Init(_world, GenerateLevelMissionConditionIndex(), _conditionGroup.Index, _conditionGroup.ParentMission, _conditionParamsXls, 0, _conditionGroup.CheckIsSuccessGroup()))
		{
			PushLevelMissionConditionData(typeof(LevelMissionCondition_AllKill), levelMissionCondition_AllKill);
			return false;
		}
		_conditionGroup.ConditionBaseList.Add(levelMissionCondition_AllKill);
		return true;
	}

	private static bool CreateCondition_KillTargetIdObject(World _world, LevelMissionConditionBaseGroup _conditionGroup, LevelMissionConditionParams _conditionParamsXls)
	{
		int count = _conditionParamsXls.InitParamB.Count;
		if (count == 0)
		{
			return false;
		}
		for (int i = 0; i < count; i++)
		{
			LevelMissionCondition_KillTargetIdObject levelMissionCondition_KillTargetIdObject = PopLevelMissionConditionData<LevelMissionCondition_KillTargetIdObject>();
			if (!levelMissionCondition_KillTargetIdObject.Init(_world, GenerateLevelMissionConditionIndex(), _conditionGroup.Index, _conditionGroup.ParentMission, _conditionParamsXls, i, _conditionGroup.CheckIsSuccessGroup()))
			{
				PushLevelMissionConditionData(typeof(LevelMissionCondition_KillTargetIdObject), levelMissionCondition_KillTargetIdObject);
				return false;
			}
			_conditionGroup.ConditionBaseList.Add(levelMissionCondition_KillTargetIdObject);
		}
		return true;
	}

	private static bool CreateCondition_KillTargetRaceObject(World _world, LevelMissionConditionBaseGroup _conditionGroup, LevelMissionConditionParams _conditionParamsXls)
	{
		int count = _conditionParamsXls.InitParamB.Count;
		if (count == 0)
		{
			return false;
		}
		for (int i = 0; i < count; i++)
		{
			LevelMissionCondition_KillTargetRaceObject levelMissionCondition_KillTargetRaceObject = PopLevelMissionConditionData<LevelMissionCondition_KillTargetRaceObject>();
			if (!levelMissionCondition_KillTargetRaceObject.Init(_world, GenerateLevelMissionConditionIndex(), _conditionGroup.Index, _conditionGroup.ParentMission, _conditionParamsXls, i, _conditionGroup.CheckIsSuccessGroup()))
			{
				PushLevelMissionConditionData(typeof(LevelMissionCondition_KillTargetRaceObject), levelMissionCondition_KillTargetRaceObject);
				return false;
			}
			_conditionGroup.ConditionBaseList.Add(levelMissionCondition_KillTargetRaceObject);
		}
		return true;
	}

	private static bool CreateCondition_MoveToTarget(World _world, LevelMissionConditionBaseGroup _conditionGroup, LevelMissionConditionParams _conditionParamsXls)
	{
		LevelMissionCondition_MoveToTarget levelMissionCondition_MoveToTarget = PopLevelMissionConditionData<LevelMissionCondition_MoveToTarget>();
		if (!levelMissionCondition_MoveToTarget.Init(_world, GenerateLevelMissionConditionIndex(), _conditionGroup.Index, _conditionGroup.ParentMission, _conditionParamsXls, 0, _conditionGroup.CheckIsSuccessGroup()))
		{
			PushLevelMissionConditionData(typeof(LevelMissionCondition_MoveToTarget), levelMissionCondition_MoveToTarget);
			return false;
		}
		_conditionGroup.ConditionBaseList.Add(levelMissionCondition_MoveToTarget);
		return true;
	}

	private static bool CreateCondition_GuardTarget(World _world, LevelMissionConditionBaseGroup _conditionGroup, LevelMissionConditionParams _conditionParamsXls)
	{
		LevelMissionCondition_GuardTarget levelMissionCondition_GuardTarget = PopLevelMissionConditionData<LevelMissionCondition_GuardTarget>();
		if (!levelMissionCondition_GuardTarget.Init(_world, GenerateLevelMissionConditionIndex(), _conditionGroup.Index, _conditionGroup.ParentMission, _conditionParamsXls, 0, _conditionGroup.CheckIsSuccessGroup()))
		{
			PushLevelMissionConditionData(typeof(LevelMissionCondition_GuardTarget), levelMissionCondition_GuardTarget);
			return false;
		}
		_conditionGroup.ConditionBaseList.Add(levelMissionCondition_GuardTarget);
		return true;
	}

	private static bool CreateCondition_TimeCount(World _world, LevelMissionConditionBaseGroup _conditionGroup, LevelMissionConditionParams _conditionParamsXls)
	{
		LevelMissionCondition_TimeCount levelMissionCondition_TimeCount = PopLevelMissionConditionData<LevelMissionCondition_TimeCount>();
		if (!levelMissionCondition_TimeCount.Init(_world, GenerateLevelMissionConditionIndex(), _conditionGroup.Index, _conditionGroup.ParentMission, _conditionParamsXls, 0, _conditionGroup.CheckIsSuccessGroup()))
		{
			PushLevelMissionConditionData(typeof(LevelMissionCondition_TimeCount), levelMissionCondition_TimeCount);
			return false;
		}
		_conditionGroup.ConditionBaseList.Add(levelMissionCondition_TimeCount);
		return true;
	}

	private static bool CreateCondition_OccupationAarea(World _world, LevelMissionConditionBaseGroup _conditionGroup, LevelMissionConditionParams _conditionParamsXls)
	{
		int count = _conditionParamsXls.InitParamB.Count;
		if (count == 0)
		{
			return false;
		}
		for (int i = 0; i < count; i++)
		{
			LevelMissionCondition_OccupationArea levelMissionCondition_OccupationArea = PopLevelMissionConditionData<LevelMissionCondition_OccupationArea>();
			if (!levelMissionCondition_OccupationArea.Init(_world, GenerateLevelMissionConditionIndex(), _conditionGroup.Index, _conditionGroup.ParentMission, _conditionParamsXls, i, _conditionGroup.CheckIsSuccessGroup()))
			{
				PushLevelMissionConditionData(typeof(LevelMissionCondition_OccupationArea), levelMissionCondition_OccupationArea);
				return false;
			}
			_conditionGroup.ConditionBaseList.Add(levelMissionCondition_OccupationArea);
		}
		return true;
	}

	private static bool CreateCondition_InteractStateChange(World _world, LevelMissionConditionBaseGroup _conditionGroup, LevelMissionConditionParams _conditionParamsXls)
	{
		int count = _conditionParamsXls.InitParamB.Count;
		if (count == 0)
		{
			return false;
		}
		for (int i = 0; i < count; i++)
		{
			LevelMissionCondition_InteractStateChange levelMissionCondition_InteractStateChange = PopLevelMissionConditionData<LevelMissionCondition_InteractStateChange>();
			if (!levelMissionCondition_InteractStateChange.Init(_world, GenerateLevelMissionConditionIndex(), _conditionGroup.Index, _conditionGroup.ParentMission, _conditionParamsXls, i, _conditionGroup.CheckIsSuccessGroup()))
			{
				PushLevelMissionConditionData(typeof(LevelMissionCondition_InteractStateChange), levelMissionCondition_InteractStateChange);
				return false;
			}
			_conditionGroup.ConditionBaseList.Add(levelMissionCondition_InteractStateChange);
		}
		return true;
	}

	private static bool CreateCondition_StrongHoldStateChange(World _world, LevelMissionConditionBaseGroup _conditionGroup, LevelMissionConditionParams _conditionParamsXls)
	{
		int count = _conditionParamsXls.InitParamB.Count;
		if (count == 0)
		{
			return false;
		}
		for (int i = 0; i < count; i++)
		{
			LevelMissionCondition_StrongHoldState levelMissionCondition_StrongHoldState = PopLevelMissionConditionData<LevelMissionCondition_StrongHoldState>();
			if (!levelMissionCondition_StrongHoldState.Init(_world, GenerateLevelMissionConditionIndex(), _conditionGroup.Index, _conditionGroup.ParentMission, _conditionParamsXls, i, _conditionGroup.CheckIsSuccessGroup()))
			{
				PushLevelMissionConditionData(typeof(LevelMissionCondition_StrongHoldState), levelMissionCondition_StrongHoldState);
				return false;
			}
			_conditionGroup.ConditionBaseList.Add(levelMissionCondition_StrongHoldState);
		}
		return true;
	}

	private static bool CreateCondition_CheckAreaEnemyNumGreater(World _world, LevelMissionConditionBaseGroup _conditionGroup, LevelMissionConditionParams _conditionParamsXls)
	{
		int count = _conditionParamsXls.InitParamB.Count;
		if (count == 0)
		{
			return false;
		}
		for (int i = 0; i < count; i++)
		{
			LevelMissionCondition_CheckAreaEnemyNumGreater levelMissionCondition_CheckAreaEnemyNumGreater = PopLevelMissionConditionData<LevelMissionCondition_CheckAreaEnemyNumGreater>();
			if (!levelMissionCondition_CheckAreaEnemyNumGreater.Init(_world, GenerateLevelMissionConditionIndex(), _conditionGroup.Index, _conditionGroup.ParentMission, _conditionParamsXls, i, _conditionGroup.CheckIsSuccessGroup()))
			{
				PushLevelMissionConditionData(typeof(LevelMissionCondition_CheckAreaEnemyNumGreater), levelMissionCondition_CheckAreaEnemyNumGreater);
				return false;
			}
			_conditionGroup.ConditionBaseList.Add(levelMissionCondition_CheckAreaEnemyNumGreater);
		}
		return true;
	}

	private static bool CreateCondition_CheckAreaEnemyNumLess(World _world, LevelMissionConditionBaseGroup _conditionGroup, LevelMissionConditionParams _conditionParamsXls)
	{
		int count = _conditionParamsXls.InitParamB.Count;
		if (count == 0)
		{
			return false;
		}
		for (int i = 0; i < count; i++)
		{
			LevelMissionCondition_CheckAreaEnemyNumLess levelMissionCondition_CheckAreaEnemyNumLess = PopLevelMissionConditionData<LevelMissionCondition_CheckAreaEnemyNumLess>();
			if (!levelMissionCondition_CheckAreaEnemyNumLess.Init(_world, GenerateLevelMissionConditionIndex(), _conditionGroup.Index, _conditionGroup.ParentMission, _conditionParamsXls, i, _conditionGroup.CheckIsSuccessGroup()))
			{
				PushLevelMissionConditionData(typeof(LevelMissionCondition_CheckAreaEnemyNumLess), levelMissionCondition_CheckAreaEnemyNumLess);
				return false;
			}
			_conditionGroup.ConditionBaseList.Add(levelMissionCondition_CheckAreaEnemyNumLess);
		}
		return true;
	}

	private static bool CreateCondition_CheckAreaPlayerNumGreater(World _world, LevelMissionConditionBaseGroup _conditionGroup, LevelMissionConditionParams _conditionParamsXls)
	{
		LevelMissionCondition_CheckAreaPlayerNumGreater levelMissionCondition_CheckAreaPlayerNumGreater = new LevelMissionCondition_CheckAreaPlayerNumGreater();
		if (!levelMissionCondition_CheckAreaPlayerNumGreater.Init(_world, GenerateLevelMissionConditionIndex(), _conditionGroup.Index, _conditionGroup.ParentMission, _conditionParamsXls, 0, _conditionGroup.CheckIsSuccessGroup()))
		{
			return false;
		}
		_conditionGroup.ConditionBaseList.Add(levelMissionCondition_CheckAreaPlayerNumGreater);
		return true;
	}

	private static bool CreateCondition_CheckAreaPlayerNumLess(World _world, LevelMissionConditionBaseGroup _conditionGroup, LevelMissionConditionParams _conditionParamsXls)
	{
		LevelMissionCondition_CheckAreaPlayerNumLess levelMissionCondition_CheckAreaPlayerNumLess = new LevelMissionCondition_CheckAreaPlayerNumLess();
		if (!levelMissionCondition_CheckAreaPlayerNumLess.Init(_world, GenerateLevelMissionConditionIndex(), _conditionGroup.Index, _conditionGroup.ParentMission, _conditionParamsXls, 0, _conditionGroup.CheckIsSuccessGroup()))
		{
			return false;
		}
		_conditionGroup.ConditionBaseList.Add(levelMissionCondition_CheckAreaPlayerNumLess);
		return true;
	}

	public static void CreateLevelMissionData(World _world, long _instanceId, bool _isInsertMission)
	{
		if (!_world.IsRunningClient() || _world.IsStandalone)
		{
			LevelMissionComponent singletonComponent = _world.GetSingletonComponent<LevelMissionComponent>(createNew: false);
			if (singletonComponent != null)
			{
				LevelMissionSpawnData item = new LevelMissionSpawnData(_instanceId, _isInsertMission);
				singletonComponent.GetWaitSpawnList().Add(item);
			}
		}
	}

	public static void CloseLevelMissionGroup(World _world, int _groupId, bool _clearData)
	{
		if (_world.IsRunningDedicatedServer() || _world.IsRunningSimlateDedicatedServer() || _world.IsStandalone)
		{
			_world.GetSingletonComponent<LevelMissionGroupComponent>().ChangeLevelMissionGroupState(_groupId, _clearData ? ELevelMissionGroupState.CloseAndClear : ELevelMissionGroupState.CloseNotClear);
		}
	}

	public static void OpenLevelMissionGroup(World _world, int _groupId)
	{
		if (_world.IsRunningDedicatedServer() || _world.IsRunningSimlateDedicatedServer() || _world.IsStandalone)
		{
			_world.GetSingletonComponent<LevelMissionGroupComponent>().ChangeLevelMissionGroupState(_groupId, ELevelMissionGroupState.Open);
		}
	}

	public static void FinishLevelMissionGroup(World _world, int _groupId)
	{
		if (_world.IsRunningDedicatedServer() || _world.IsRunningSimlateDedicatedServer() || _world.IsStandalone)
		{
			_world.GetSingletonComponent<LevelMissionGroupComponent>().ChangeLevelMissionGroupState(_groupId, ELevelMissionGroupState.Finished);
		}
	}

	public static void AddProgressListenedId(World _world, long _missionId, int _missionProgress)
	{
		if (_world.IsRunningDedicatedServer() || _world.IsRunningSimlateDedicatedServer() || _world.IsStandalone)
		{
			_world.GetSingletonComponent<LevelMissionComponent>().AddProgressListenedId(_missionId, _missionProgress);
		}
	}

	public static void ForceChangeLevelMissionState(World _world, long _missionId, ELevelMissionState _state, int _intParam)
	{
		if (!_world.IsRunningDedicatedServer() && !_world.IsRunningSimlateDedicatedServer() && !_world.IsStandalone)
		{
			return;
		}
		LevelMissionComponent singletonComponent = _world.GetSingletonComponent<LevelMissionComponent>();
		LevelMissionData levelMissionDataByMissionId = singletonComponent.GetLevelMissionDataByMissionId(_missionId);
		if (levelMissionDataByMissionId == null)
		{
			return;
		}
		bool flag = false;
		switch (_state)
		{
		case ELevelMissionState.Active:
			if (levelMissionDataByMissionId.State != ELevelMissionState.HangingUp)
			{
				return;
			}
			levelMissionDataByMissionId.DoActive();
			flag = true;
			break;
		case ELevelMissionState.Success:
			levelMissionDataByMissionId.DoSuccess();
			flag = true;
			break;
		case ELevelMissionState.Failure:
			levelMissionDataByMissionId.DoFailure();
			flag = true;
			break;
		case ELevelMissionState.HangingUp:
			levelMissionDataByMissionId.DoHangingUp(_intParam > 0);
			flag = true;
			break;
		case ELevelMissionState.Clear:
			levelMissionDataByMissionId.DoClear();
			flag = true;
			break;
		}
		if (flag)
		{
			_world.GetService<IMessageSystem>("MessageService")?.DoBroadCast(6801u, levelMissionDataByMissionId.Index, levelMissionDataByMissionId.Id, levelMissionDataByMissionId.State);
			singletonComponent.ModifyLevelMission(levelMissionDataByMissionId);
			_world.GetSingletonEntity().ModifyComponent<LevelMissionComponent>(1);
		}
	}

	public static LevelMissionData PopLeveLMissionData()
	{
		if (LevelMissionDataPool.Count == 0)
		{
			return new LevelMissionData();
		}
		LevelMissionData levelMissionData = LevelMissionDataPool.Pop();
		if (levelMissionData == null)
		{
			return new LevelMissionData();
		}
		return levelMissionData;
	}

	public static void PushLevelMissionData(LevelMissionData _levelMissionData)
	{
		if (_levelMissionData != null)
		{
			_levelMissionData.Clear();
			LevelMissionDataPool.Push(_levelMissionData);
		}
	}

	public static LevelMissionConditionBaseGroup PopLevelMissionConditionGroup()
	{
		if (LevelMissionConditionBaseGroupPool.Count == 0)
		{
			return new LevelMissionConditionBaseGroup();
		}
		LevelMissionConditionBaseGroup levelMissionConditionBaseGroup = LevelMissionConditionBaseGroupPool.Pop();
		if (levelMissionConditionBaseGroup == null)
		{
			return new LevelMissionConditionBaseGroup();
		}
		return levelMissionConditionBaseGroup;
	}

	public static void PushLeveLMissionConditionGroup(LevelMissionConditionBaseGroup _levelMissionConditionGroup)
	{
		if (_levelMissionConditionGroup != null)
		{
			_levelMissionConditionGroup.Clear();
			LevelMissionConditionBaseGroupPool.Push(_levelMissionConditionGroup);
		}
	}

	public static T PopLevelMissionConditionData<T>() where T : LevelMissionConditionBase
	{
		Type typeFromHandle = typeof(T);
		if (!LevelMissionConditionPool.TryGetValue(typeFromHandle, out Stack<LevelMissionConditionBase> value))
		{
			return Activator.CreateInstance<T>();
		}
		if (value.Count == 0)
		{
			return Activator.CreateInstance<T>();
		}
		if (!(value.Pop() is T result))
		{
			return Activator.CreateInstance<T>();
		}
		return result;
	}

	public static void PushLevelMissionConditionData(Type _type, LevelMissionConditionBase _conditionBase)
	{
		if (_conditionBase != null)
		{
			if (!LevelMissionConditionPool.TryGetValue(_type, out Stack<LevelMissionConditionBase> value))
			{
				value = new Stack<LevelMissionConditionBase>();
				LevelMissionConditionPool.Add(_type, value);
			}
			_conditionBase.Clear();
			value.Push(_conditionBase);
		}
	}

	public static uint GenerateLevelMissionIndex()
	{
		return ++mLevelMissionIndexCnt;
	}

	public static uint GenerateLevelMissionConditionIndex()
	{
		return ++mLevelMissionConditionIndexCnt;
	}

	public static EDirectionGuideTargetType GetDirectionGuideTargetType(LevelMissionConditionBase _conditionBase)
	{
		if (_conditionBase.NavigationXls == null)
		{
			return EDirectionGuideTargetType.None;
		}
		return _conditionBase.ConditionType switch
		{
			EventCondition.AllKill => EDirectionGuideTargetType.TargetEntity, 
			EventCondition.GuardTarget => EDirectionGuideTargetType.TargetEntity, 
			EventCondition.OccupationArea => EDirectionGuideTargetType.TargetEntity, 
			EventCondition.KillTargetObject => EDirectionGuideTargetType.TargetEntity, 
			EventCondition.KillTargetTypeObject => EDirectionGuideTargetType.TargetEntity, 
			EventCondition.InteractStateChange => EDirectionGuideTargetType.TargetEntity, 
			EventCondition.StrongHoldStateChange => EDirectionGuideTargetType.TargetEntity, 
			EventCondition.MoveToTarget => EDirectionGuideTargetType.InteractBoundary, 
			EventCondition.CheckAreaEnemyNumLess => EDirectionGuideTargetType.InteractBoundary, 
			EventCondition.CheckAreaEnemyNumGreater => EDirectionGuideTargetType.InteractBoundary, 
			EventCondition.CheckAreaPlayerNumGreater => EDirectionGuideTargetType.InteractBoundary, 
			EventCondition.CheckAreaPlayerNumLess => EDirectionGuideTargetType.InteractBoundary, 
			_ => EDirectionGuideTargetType.None, 
		};
	}

	public static GameTagEnumExtend GetDirectionGuideTargetTagType(LevelMissionConditionBase _conditionBase)
	{
		if (_conditionBase.NavigationXls == null)
		{
			return GameTagEnumExtend.EntityTagEnd;
		}
		return _conditionBase.ConditionType switch
		{
			EventCondition.AllKill => GameTagEnumExtend.MonsterTag, 
			EventCondition.GuardTarget => GameTagEnumExtend.MonsterTag, 
			EventCondition.OccupationArea => GameTagEnumExtend.InteractTag, 
			EventCondition.KillTargetObject => GameTagEnumExtend.MonsterTag, 
			EventCondition.KillTargetTypeObject => GameTagEnumExtend.MonsterTag, 
			EventCondition.InteractStateChange => GameTagEnumExtend.InteractTag, 
			EventCondition.StrongHoldStateChange => GameTagEnumExtend.InteractTag, 
			EventCondition.MoveToTarget => GameTagEnumExtend.InteractTag, 
			EventCondition.CheckAreaEnemyNumLess => GameTagEnumExtend.InteractTag, 
			EventCondition.CheckAreaEnemyNumGreater => GameTagEnumExtend.InteractTag, 
			EventCondition.CheckAreaPlayerNumGreater => GameTagEnumExtend.InteractTag, 
			EventCondition.CheckAreaPlayerNumLess => GameTagEnumExtend.InteractTag, 
			_ => GameTagEnumExtend.EntityTagEnd, 
		};
	}

	public static float GetMissionSqrDis(LevelMissionData _levelMissionData, float3 _fromPos)
	{
		float num = float.MaxValue;
		if (_levelMissionData == null)
		{
			return num;
		}
		World world = _levelMissionData.World;
		foreach (LevelMissionConditionBaseGroup successCondition in _levelMissionData.SuccessConditionList)
		{
			num = math.min(num, successCondition.GetSqrDis(world, _fromPos));
		}
		return num;
	}
}
