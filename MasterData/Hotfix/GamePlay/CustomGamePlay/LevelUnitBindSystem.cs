using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class LevelUnitBindSystem : SystemBase, IExecuteSystem, ISystem
{
	private const uint LOGICDELAYTELEPORTINTERVAL = 10u;

	public void Execute()
	{
		LevelUnitBindComponent singletonComponent = GetSingletonComponent<LevelUnitBindComponent>();
		if (singletonComponent == null)
		{
			return;
		}
		World world = GetWorld();
		TbLevelUnitBindInstance tbLevelUnitBindInstance = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbLevelUnitBindInstance;
		List<LevelUnitBranchNodeData> list = CollectionPool<List<LevelUnitBranchNodeData>, LevelUnitBranchNodeData>.Get();
		foreach (KeyValuePair<int, Dictionary<int, List<LevelUnitBranchNodeData>>> item in singletonComponent.LogicDic)
		{
			LevelUnitBindInstance levelUnitBindInstance = tbLevelUnitBindInstance.Get(item.Key);
			if (levelUnitBindInstance != null)
			{
				switch ((ELevelUnitBindLogicType)levelUnitBindInstance.LogicBindType)
				{
				case ELevelUnitBindLogicType.AliveUntilAllDead:
					DoAliveUtilAllDead(world, levelUnitBindInstance, item.Value, list);
					break;
				case ELevelUnitBindLogicType.AliveUntilAnyDead:
					DoAliveUtilAnyDead(world, levelUnitBindInstance, item.Value, list);
					break;
				case ELevelUnitBindLogicType.TransferUnit:
					DoTransferUnit(world, levelUnitBindInstance, item.Value, list);
					break;
				}
			}
		}
		CollectionPool<List<LevelUnitBranchNodeData>, LevelUnitBranchNodeData>.Release(list);
	}

	private void DoAliveUtilAllDead(World _world, LevelUnitBindInstance _levelUnitBindInstance, Dictionary<int, List<LevelUnitBranchNodeData>> _allGroupDic, List<LevelUnitBranchNodeData> _removeList)
	{
		_removeList.Clear();
		foreach (KeyValuePair<int, List<LevelUnitBranchNodeData>> item in _allGroupDic)
		{
			bool flag = true;
			foreach (LevelUnitBranchNodeData item2 in item.Value)
			{
				if (_world.GetEntity(item2.EntityId) != null && GamePlayStaticUtils.GetFinalPropertyValue(_world, item2.EntityId, EPropertyEnum.Health) > (float)_levelUnitBindInstance.EventParam[0])
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				_removeList.AddRange(item.Value);
			}
		}
		foreach (LevelUnitBranchNodeData _remove in _removeList)
		{
			Entity entity = _world.GetEntity(_remove.EntityId);
			if (entity != null)
			{
				BaseCombatActorComponent component = entity.GetComponent<BaseCombatActorComponent, Game>();
				if (component != null && component.BaseCombatActor != null)
				{
					component.BaseCombatActor.KillActorImmediately(EntityDeathType.NormalKill);
				}
			}
		}
	}

	private void DoAliveUtilAnyDead(World _world, LevelUnitBindInstance _levelUnitBindInstance, Dictionary<int, List<LevelUnitBranchNodeData>> _allGroupDic, List<LevelUnitBranchNodeData> _removeList)
	{
		_removeList.Clear();
		foreach (KeyValuePair<int, List<LevelUnitBranchNodeData>> item in _allGroupDic)
		{
			bool flag = false;
			foreach (LevelUnitBranchNodeData item2 in item.Value)
			{
				if (_world.GetEntity(item2.EntityId) != null && GamePlayStaticUtils.GetFinalPropertyValue(_world, item2.EntityId, EPropertyEnum.Health) <= (float)_levelUnitBindInstance.EventParam[0])
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				_removeList.AddRange(item.Value);
			}
		}
		foreach (LevelUnitBranchNodeData _remove in _removeList)
		{
			Entity entity = _world.GetEntity(_remove.EntityId);
			if (entity != null)
			{
				BaseCombatActorComponent component = entity.GetComponent<BaseCombatActorComponent, Game>();
				if (component != null && component.BaseCombatActor != null)
				{
					component.BaseCombatActor.KillActorImmediately(EntityDeathType.NormalKill);
				}
			}
		}
	}

	private void DoTransferUnit(World _world, LevelUnitBindInstance _levelUnitBindInstance, Dictionary<int, List<LevelUnitBranchNodeData>> _allGroupDic, List<LevelUnitBranchNodeData> _tmpList)
	{
		List<int> list = CollectionPool<List<int>, int>.Get();
		List<Entity> list2 = CollectionPool<List<Entity>, Entity>.Get();
		foreach (KeyValuePair<int, List<LevelUnitBranchNodeData>> item in _allGroupDic)
		{
			CombatActor combatActor = null;
			int id = _levelUnitBindInstance.Id;
			int key = item.Key;
			foreach (LevelUnitBranchNodeData item2 in item.Value)
			{
				Entity entity = _world.GetEntity(item2.EntityId);
				if (entity != null)
				{
					if (item2.Index == 0 && combatActor == null)
					{
						combatActor = PawnUtil.GetCombatActor(entity);
					}
					else if (item2.Index != 0)
					{
						list2.Add(entity);
					}
				}
			}
			if (combatActor != null)
			{
				foreach (Entity item3 in list2)
				{
					if (item3.GetComponent<PendingTeleportComponent, Game>() != null)
					{
						item3.GetComponent<PendingTeleportComponent, Game>().TeleportEndCommandFrame = GetWorld().CommandFrame;
						continue;
					}
					float3 euler = math.degrees(combatActor.GetLogicRotation().ToEular());
					PawnUtil.TransferToPosition(_world, item3, combatActor.GetLogicPos(), euler, 10u);
					list.Add(id);
					list.Add(key);
					list.Add((int)item3.ID);
				}
			}
			list2.Clear();
		}
		for (int i = 0; i < list.Count; i += 3)
		{
			LevelUtils.RemoveLogicLevelUnitBindInfo(_world, list[i], list[i + 1], (uint)list[i + 2]);
		}
		CollectionPool<List<int>, int>.Release(list);
		CollectionPool<List<Entity>, Entity>.Release(list2);
	}
}
