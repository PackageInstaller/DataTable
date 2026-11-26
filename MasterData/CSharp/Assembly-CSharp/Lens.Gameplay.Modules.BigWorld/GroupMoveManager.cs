using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class GroupMoveManager : Singleton<GroupMoveManager>
{
	public class GroupMoveData : IClass
	{
		public List<EntityHandle> monsters = new List<EntityHandle>();

		public List<EntityHandle> waitMonsters = new List<EntityHandle>();

		public Action<Vector3> onGroupOtherMonsterReady;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void OnReset()
		{
			monsters.Clear();
			waitMonsters.Clear();
			onGroupOtherMonsterReady = null;
		}
	}

	private Dictionary<int, GroupMoveData> m_groupMoveMonsters;

	public override void Ctor()
	{
		base.Ctor();
		m_groupMoveMonsters = new Dictionary<int, GroupMoveData>();
	}

	public override void ExitGame()
	{
		base.ExitGame();
		foreach (KeyValuePair<int, GroupMoveData> groupMoveMonster in m_groupMoveMonsters)
		{
			ClassManager.Free(groupMoveMonster.Value);
		}
		m_groupMoveMonsters.Clear();
	}

	public override void Dispose()
	{
		base.Dispose();
	}

	public static void StartGroupMove(int groupId, int pathId, int patrolType = 3)
	{
		StopGroupMove(groupId);
		GroupMoveData groupMoveData = ClassManager.Get<GroupMoveData>();
		OverrideParamsData overrideParamsData = ClassManager.Get<OverrideParamsData>();
		overrideParamsData.intOverrideParamDict.Add("pathId", pathId);
		overrideParamsData.intOverrideParamDict.Add("patrolType", patrolType);
		List<EntityHandle> allMonsters = EntityManager.GetAllMonsters();
		for (int i = 0; i < allMonsters.Count; i++)
		{
			EntityHandle entityHandle = allMonsters.get_Item(i);
			MonsterEntity monsterEntity = entityHandle?.GetEntity<MonsterEntity>();
			EnemyGroupUnit belongGroup = monsterEntity.data.BelongGroup;
			if (belongGroup != null && belongGroup.GroupID == groupId)
			{
				monsterEntity.data.gameplayTagContainer.AddTag("GroupMove.Start");
				monsterEntity.data.gameplayTagContainer.RemoveTag("GroupMove.WaitOther");
				monsterEntity.Transmit(ETransmitType.OverrideBevTreeParams, overrideParamsData);
				groupMoveData.monsters.Add(entityHandle);
			}
		}
		ClassManager.Free(overrideParamsData);
		Singleton<GroupMoveManager>.p_instance.m_groupMoveMonsters.Add(groupId, groupMoveData);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnEnterBattle, Singleton<GroupMoveManager>.p_instance.OnEnterBattle);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnEnterBattle, Singleton<GroupMoveManager>.p_instance.OnEnterBattle);
	}

	public static void StopGroupMove(int groupId)
	{
		if (!Singleton<GroupMoveManager>.p_instance.m_groupMoveMonsters.TryGetValue(groupId, out var value))
		{
			return;
		}
		for (int i = 0; i < value.monsters.Count; i++)
		{
			Entity entity = value.monsters.get_Item(i).entity;
			if (entity != null)
			{
				entity.data.gameplayTagContainer.RemoveTag("GroupMove.Start");
				entity.data.gameplayTagContainer.RemoveTag("GroupMove.WaitOther");
			}
		}
		Singleton<GroupMoveManager>.p_instance.m_groupMoveMonsters.Remove(groupId);
		ClassManager.Free(value);
		if (Singleton<GroupMoveManager>.p_instance.m_groupMoveMonsters.Count == 0)
		{
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnEnterBattle, Singleton<GroupMoveManager>.p_instance.OnEnterBattle);
		}
	}

	public static void RegisterOnGroupOtherMonsterReady(MonsterEntity monster, Action<Vector3> action)
	{
		if (monster?.data.BelongGroup != null && Singleton<GroupMoveManager>.p_instance.m_groupMoveMonsters.TryGetValue(monster.data.BelongGroup.GroupID, out var value))
		{
			GroupMoveData groupMoveData = value;
			groupMoveData.onGroupOtherMonsterReady = (Action<Vector3>)System.Delegate.Combine(groupMoveData.onGroupOtherMonsterReady, action);
		}
	}

	public static void UnRegisterOnGroupOtherMonsterReady(MonsterEntity monster, Action<Vector3> action)
	{
		if (monster?.data.BelongGroup != null && Singleton<GroupMoveManager>.p_instance.m_groupMoveMonsters.TryGetValue(monster.data.BelongGroup.GroupID, out var value))
		{
			GroupMoveData groupMoveData = value;
			groupMoveData.onGroupOtherMonsterReady = (Action<Vector3>)System.Delegate.Remove(groupMoveData.onGroupOtherMonsterReady, action);
		}
	}

	public static void OnGroupMoveReady(EntityHandle entityHandle)
	{
		if (entityHandle == null)
		{
			return;
		}
		MonsterEntity entity = entityHandle.GetEntity<MonsterEntity>();
		if (entity?.data.BelongGroup == null || !Singleton<GroupMoveManager>.p_instance.m_groupMoveMonsters.TryGetValue(entity.data.BelongGroup.GroupID, out var value) || value.waitMonsters.Contains(entityHandle))
		{
			return;
		}
		value.waitMonsters.Add(entityHandle);
		entity.data.gameplayTagContainer.AddTag("GroupMove.WaitOther");
		value.onGroupOtherMonsterReady?.Invoke(entity.transform.position);
		if (value.waitMonsters.Count != value.monsters.Count)
		{
			return;
		}
		foreach (EntityHandle monster in value.monsters)
		{
			monster.GetEntity<MonsterEntity>().data.gameplayTagContainer.RemoveTag("GroupMove.WaitOther");
		}
	}

	public static int GetGroupMonsterWaitCount(MonsterEntity monster)
	{
		if (monster?.data.BelongGroup == null)
		{
			return 0;
		}
		if (!Singleton<GroupMoveManager>.p_instance.m_groupMoveMonsters.TryGetValue(monster.data.BelongGroup.GroupID, out var value))
		{
			return 0;
		}
		return value.waitMonsters.Count;
	}

	public static void GetPosListToStart(EntityHandle entityHandle, List<Vector3> posList)
	{
		posList.Clear();
		MonsterEntity entity = entityHandle.GetEntity<MonsterEntity>();
		if (entity?.data.BelongGroup == null || !Singleton<GroupMoveManager>.p_instance.m_groupMoveMonsters.TryGetValue(entity.data.BelongGroup.GroupID, out var value))
		{
			return;
		}
		int num = value.waitMonsters.IndexOf(entityHandle);
		if (num > 0)
		{
			for (int i = 0; i < num; i++)
			{
				posList.Add(value.waitMonsters.get_Item(i).entity.transform.position);
			}
		}
	}

	private void OnEnterBattle(EWorldEvent id, VarList args)
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, GroupMoveData> groupMoveMonster in m_groupMoveMonsters)
		{
			foreach (EntityHandle monster in groupMoveMonster.Value.monsters)
			{
				if (monster.GetEntity<MonsterEntity>().GetMonsterScene() == EEntityScene.Battle)
				{
					list.Add(groupMoveMonster.Key);
					break;
				}
			}
		}
		foreach (int item in list)
		{
			StopGroupMove(item);
		}
		list.Clear();
	}
}
