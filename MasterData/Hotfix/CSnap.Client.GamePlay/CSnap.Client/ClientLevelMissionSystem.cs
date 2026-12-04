using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class ClientLevelMissionSystem : MonoUpdateSystemBase<Game>
{
	public ClientLevelMissionSystem()
		: base((IMatcher)null)
	{
	}

	public override void MonoUpdate(float deltaTime)
	{
		World world = GetWorld();
		if (world == null)
		{
			return;
		}
		LevelMissionComponent singletonComponent = world.GetSingletonComponent<LevelMissionComponent>(createNew: false);
		if (singletonComponent != null && singletonComponent.ClientDirty)
		{
			Entity entity = PawnUtil.LocalRoleEntity(world);
			if (entity != null && MonoSingleton<UIViewManager>.Instance.IsAllPanelOpen)
			{
				RefreshLevelMissionComponentData(world, singletonComponent, entity);
				NotifyUI(world, singletonComponent, entity);
				singletonComponent.ClientDirty = false;
			}
		}
	}

	private void RefreshLevelMissionComponentData(World _world, LevelMissionComponent _levelMissionComponent, Entity _localRoleEntity)
	{
		uint commandFrame = _world.CommandFrame;
		Dictionary<uint, LevelMissionData> allLevelMissionDataDic = _levelMissionComponent.GetAllLevelMissionDataDic();
		if (allLevelMissionDataDic == null)
		{
			return;
		}
		List<LevelMissionData> list = CollectionPool<List<LevelMissionData>, LevelMissionData>.Get();
		foreach (LevelMissionNotifyData levelMissionNotifyData in _levelMissionComponent.LevelMissionNotifyDataList)
		{
			if (allLevelMissionDataDic.TryGetValue(levelMissionNotifyData.Index, out var value))
			{
				value.Clear();
				value.Init(_world, levelMissionNotifyData);
			}
			else
			{
				value = LevelMissionUtils.PopLeveLMissionData();
				value.Init(_world, levelMissionNotifyData);
				allLevelMissionDataDic.Add(value.Index, value);
				list.Add(value);
			}
			value.NotifyFrame = commandFrame;
		}
		RemoveOldFrameMissions(allLevelMissionDataDic, commandFrame, _levelMissionComponent);
		Dictionary<uint, LevelMissionConditionBase> allLeveLMissionConditionDataDic = _levelMissionComponent.GetAllLeveLMissionConditionDataDic();
		allLeveLMissionConditionDataDic.Clear();
		foreach (LevelMissionConditionNotifyData levelMissionConditionNotifyData in _levelMissionComponent.LevelMissionConditionNotifyDataList)
		{
			LevelMissionData levelMissionData = _levelMissionComponent.GetLevelMissionData(levelMissionConditionNotifyData.LevelMissionIndex);
			if (levelMissionData != null)
			{
				LevelMissionCondition_Default levelMissionCondition_Default = LevelMissionUtils.CreateDefaultLevelMissionCondition(_world, levelMissionData, levelMissionConditionNotifyData);
				allLeveLMissionConditionDataDic.Add(levelMissionCondition_Default.Index, levelMissionCondition_Default);
			}
		}
		foreach (LevelMissionData item in list)
		{
			CombatActor combatActor = PawnUtil.GetCombatActor(_localRoleEntity);
			_levelMissionComponent.InsertQueuedLevelMissionData(item, combatActor.GetLogicPos());
		}
		CollectionPool<List<LevelMissionData>, LevelMissionData>.Release(list);
	}

	private void RemoveOldFrameMissions(Dictionary<uint, LevelMissionData> _allLevelMissionDataDic, uint _frame, LevelMissionComponent _levelMissionComponent)
	{
		List<uint> list = CollectionPool<List<uint>, uint>.Get();
		foreach (KeyValuePair<uint, LevelMissionData> item in _allLevelMissionDataDic)
		{
			if (item.Value.NotifyFrame < _frame)
			{
				list.Add(item.Key);
			}
		}
		foreach (uint item2 in list)
		{
			if (_allLevelMissionDataDic.TryGetValue(item2, out var value))
			{
				_allLevelMissionDataDic.Remove(item2);
				_levelMissionComponent.RemoveQueuedLevelMissionData(value);
				LevelMissionUtils.PushLevelMissionData(value);
			}
		}
		CollectionPool<List<uint>, uint>.Release(list);
	}

	private void NotifyUI(World _world, LevelMissionComponent _levelMissionComponent, Entity _localRoleEntity)
	{
		LevelMissionData levelMissionData = _levelMissionComponent.PopQueuedLevelMissionData(_world, _localRoleEntity);
		LevelMissionData levelMissionData2 = _levelMissionComponent.PopQueuedInsertLevelMissionData(_world, _localRoleEntity);
		if (levelMissionData == null && levelMissionData2 == null)
		{
			if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("MissionDescribePanelController"))
			{
				MonoSingleton<UIViewManager>.Instance.CloseScreen("MissionDescribePanelController");
			}
		}
		else if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("MissionDescribePanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("MissionDescribePanelController");
		}
		else
		{
			Signals.Get<FirstLevelMissionDataChangeSignal>().Dispatch(levelMissionData, levelMissionData2, arg3: true);
		}
	}
}
