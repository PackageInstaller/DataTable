#define LOG_WARNING
#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class AOI_ReplicationGraph : AOI_ReplicationGraphBase
{
	private SortedSet<uint> _globalEntitySet = new SortedSet<uint>();

	private Dictionary<uint, SortedSet<uint>> _groupedEntitySet = new Dictionary<uint, SortedSet<uint>>();

	private Dictionary<uint, SortedSet<uint>> _relevantForPlayerEntitys = new Dictionary<uint, SortedSet<uint>>();

	private Dictionary<uint, SortedSet<uint>> _entityDependentSet = new Dictionary<uint, SortedSet<uint>>();

	private AOI_GridManager _gridManager = new AOI_GridManager();

	private Dictionary<uint, SortedSet<uint>> _entityRelevantInfo = new Dictionary<uint, SortedSet<uint>>();

	private Dictionary<uint, uint> _dependentEntityOwnerDict = new Dictionary<uint, uint>();

	private Dictionary<uint, byte> _gatherRelevantEntityDict = new Dictionary<uint, byte>();

	private Dictionary<uint, byte> _gatherDependentEntityDict = new Dictionary<uint, byte>();

	public override void AddReplicationEntity(World world, Entity entity)
	{
		EntityReplicationDataComponent component = entity.GetComponent<EntityReplicationDataComponent>();
		if (component == null || component.ReplicationTypeMask == 0)
		{
			return;
		}
		uint replicationTypeMask = component.ReplicationTypeMask;
		uint dependEntityId = component.DependEntityId;
		uint groupId = component.GroupId;
		byte gridLevel = component.GridLevel;
		if ((replicationTypeMask & 1) != 0)
		{
			if (!_globalEntitySet.Contains(entity.ID))
			{
				_globalEntitySet.Add(entity.ID);
			}
			if (replicationTypeMask != 1)
			{
				Log.Warning($"[ReplicationGraph]AddReplicationEntity ReplicationTypeFlag.Global flag should not with other flag entity {entity.ID} replicationTypeMask {replicationTypeMask}");
			}
		}
		if ((replicationTypeMask & 2) != 0)
		{
			if (_entityDependentSet.TryGetValue(dependEntityId, out SortedSet<uint> value))
			{
				if (!value.Contains(entity.ID))
				{
					value.Add(entity.ID);
				}
				else
				{
					Log.Error($"[ReplicationGraph]AddReplicationEntity {entity.ID} Dependent repeat add to dependEntityId {dependEntityId}");
				}
			}
			else
			{
				SortedSet<uint> sortedSet = new SortedSet<uint>();
				sortedSet.Add(entity.ID);
				_entityDependentSet[dependEntityId] = sortedSet;
			}
			if (dependEntityId == 0)
			{
				Log.Warning($"[ReplicationGraph]AddReplicationEntity ReplicationTypeFlag.Dependent ownerEntityId == 0 entity {entity.ID} replicationTypeMask {replicationTypeMask}");
			}
			if (replicationTypeMask != 2)
			{
				Log.Warning($"[ReplicationGraph]AddReplicationEntity ReplicationTypeFlag.Dependent flag should not with other flag entity {entity.ID} replicationTypeMask {replicationTypeMask}");
			}
			_dependentEntityOwnerDict[entity.ID] = dependEntityId;
		}
		if ((replicationTypeMask & 4) != 0)
		{
			if (_groupedEntitySet.TryGetValue(groupId, out SortedSet<uint> value2))
			{
				if (!value2.Contains(entity.ID))
				{
					value2.Add(entity.ID);
				}
				else
				{
					Log.Error($"[ReplicationGraph]AddReplicationEntity {entity.ID} repeat add to group {groupId}");
				}
			}
			else
			{
				SortedSet<uint> sortedSet2 = new SortedSet<uint>();
				sortedSet2.Add(entity.ID);
				_groupedEntitySet[groupId] = sortedSet2;
			}
		}
		if ((replicationTypeMask & 8) != 0)
		{
			float3 pos = float3.zero;
			TransformPositionComponent component2 = entity.GetComponent<TransformPositionComponent, Game>();
			if (component2 != null)
			{
				pos = component2.LogicPosition;
			}
			_gridManager.AddEntity(entity.ID, pos, gridLevel);
		}
	}

	public override void RemoveReplicationEntity(World world, Entity entity)
	{
		uint iD = entity.ID;
		EntityReplicationDataComponent component = entity.GetComponent<EntityReplicationDataComponent>();
		if (component != null)
		{
			uint dependEntityId = component.DependEntityId;
			uint groupId = component.GroupId;
			uint replicationTypeMask = component.ReplicationTypeMask;
			byte gridLevel = component.GridLevel;
			if ((replicationTypeMask & 1) != 0)
			{
				_globalEntitySet.Remove(iD);
			}
			if ((replicationTypeMask & 2) != 0)
			{
				if (_entityDependentSet.TryGetValue(dependEntityId, out SortedSet<uint> value))
				{
					value.Remove(iD);
				}
				else
				{
					Log.Warning($"[ReplicationGraph]RemoveReplicationEntity Dependent entity {iD} dependEntityId {dependEntityId} not find in _entityDependentSet");
				}
			}
			if ((replicationTypeMask & 4) != 0)
			{
				if (_groupedEntitySet.TryGetValue(groupId, out SortedSet<uint> value2))
				{
					value2.Remove(iD);
				}
				else
				{
					Log.Warning($"[ReplicationGraph]RemoveReplicationEntity Group entity {iD} groupId {groupId} not find in _groupedEntitySet");
				}
			}
			if ((replicationTypeMask & 8) != 0)
			{
				_gridManager.RemoveEntity(iD, gridLevel);
			}
		}
		if (_entityDependentSet.ContainsKey(iD))
		{
			_entityDependentSet.Remove(iD);
		}
		if (!_entityRelevantInfo.TryGetValue(iD, out SortedSet<uint> value3))
		{
			return;
		}
		foreach (uint item in value3)
		{
			if (_relevantForPlayerEntitys.TryGetValue(item, out SortedSet<uint> value4))
			{
				value4.Remove(iD);
			}
		}
		_entityRelevantInfo.Remove(iD);
	}

	public new void GatherRelevantEntities(World world, Entity sessionEntity)
	{
		ReplicatedSessionComponent component = sessionEntity.GetComponent<ReplicatedSessionComponent, Meta>();
		if (component != null && !component.IsAIPlayer)
		{
			uint playerEntityIdByPlayerId = PawnUtil.GetPlayerEntityIdByPlayerId(world, component.PlayerId);
			component.GatheredRelevantEntityDict.Clear();
			Entity entity = world.GetEntity(playerEntityIdByPlayerId);
			if (entity != null)
			{
				GatherPlayerRelevantEntities(world, entity, ref component.GatheredRelevantEntityDict);
			}
		}
	}

	private void GatherPlayerRelevantEntities(World world, Entity entity, ref Dictionary<uint, SnapshotOpCode> relevantEntityDict)
	{
		uint key = 0u;
		EntityReplicationDataComponent component = entity.GetComponent<EntityReplicationDataComponent, Game>();
		if (component != null)
		{
			key = component.GroupId;
		}
		_gatherRelevantEntityDict.Clear();
		_gatherDependentEntityDict.Clear();
		foreach (uint item in _globalEntitySet)
		{
			_gatherRelevantEntityDict[item] = 0;
		}
		if (_groupedEntitySet.TryGetValue(key, out SortedSet<uint> value))
		{
			foreach (uint item2 in value)
			{
				_gatherRelevantEntityDict[item2] = 0;
			}
		}
		if (_relevantForPlayerEntitys.TryGetValue(entity.ID, out SortedSet<uint> value2))
		{
			foreach (uint item3 in value2)
			{
				_gatherRelevantEntityDict[item3] = 0;
			}
		}
		TransformPositionComponent component2 = entity.GetComponent<TransformPositionComponent, Game>();
		if (component2 != null)
		{
			float3 logicPosition = component2.LogicPosition;
			int viewRange = 1;
			entity.GetComponent<PlayerCurrentWeaponComponent, Game>();
			uint getEntityFlag = uint.MaxValue;
			_gridManager.GatherRelevantEntities(entity.ID, logicPosition, viewRange, getEntityFlag, ref _gatherRelevantEntityDict);
		}
		else
		{
			uint getEntityFlag2 = 1u;
			_gatherRelevantEntityDict[entity.ID] = 0;
			_gridManager.GatherAllEntities(getEntityFlag2, ref _gatherRelevantEntityDict);
		}
		foreach (KeyValuePair<uint, byte> item4 in _gatherRelevantEntityDict)
		{
			if (!_entityDependentSet.TryGetValue(item4.Key, out SortedSet<uint> value3))
			{
				continue;
			}
			foreach (uint item5 in value3)
			{
				_gatherDependentEntityDict[item5] = 0;
			}
		}
		foreach (KeyValuePair<uint, byte> item6 in _gatherDependentEntityDict)
		{
			_gatherRelevantEntityDict[item6.Key] = 0;
		}
		foreach (KeyValuePair<uint, byte> item7 in _gatherRelevantEntityDict)
		{
			relevantEntityDict[item7.Key] = SnapshotOpCode.Relevant;
		}
	}

	public override void CheckDependentEntityOwner(World world, Entity entity)
	{
		EntityReplicationDataComponent component = entity.GetComponent<EntityReplicationDataComponent>();
		if (component == null || (component.ReplicationTypeMask & 2) == 0)
		{
			return;
		}
		uint dependEntityId = component.DependEntityId;
		if (!_dependentEntityOwnerDict.TryGetValue(entity.ID, out var value) || value == dependEntityId)
		{
			return;
		}
		if (_entityDependentSet.TryGetValue(value, out SortedSet<uint> value2))
		{
			value2.Remove(entity.ID);
		}
		if (_entityDependentSet.TryGetValue(dependEntityId, out SortedSet<uint> value3))
		{
			if (!value3.Contains(entity.ID))
			{
				value3.Add(entity.ID);
			}
			else
			{
				Log.Error($"[ReplicationGraph]AddReplicationEntity {entity.ID} Dependent repeat add to ownerEntityId {dependEntityId}");
			}
		}
		else
		{
			SortedSet<uint> sortedSet = new SortedSet<uint>();
			sortedSet.Add(entity.ID);
			_entityDependentSet[dependEntityId] = sortedSet;
		}
		_dependentEntityOwnerDict[entity.ID] = dependEntityId;
	}

	public override void AddRelevantForPlayerEntity(World world, uint entityId, uint playerEntityId)
	{
		if (!_relevantForPlayerEntitys.TryGetValue(playerEntityId, out SortedSet<uint> value))
		{
			value = new SortedSet<uint>();
			_relevantForPlayerEntitys[playerEntityId] = value;
		}
		if (!value.Contains(entityId))
		{
			value.Add(entityId);
			if (_entityRelevantInfo.TryGetValue(entityId, out SortedSet<uint> value2))
			{
				if (!value2.Contains(playerEntityId))
				{
					value2.Add(playerEntityId);
				}
				else
				{
					Log.Error($"[ReplicationGraph]AddRelevantForPlayerEntity {entityId} repeat add to playerSet {playerEntityId}");
				}
			}
			else
			{
				SortedSet<uint> sortedSet = new SortedSet<uint>();
				sortedSet.Add(playerEntityId);
				_entityRelevantInfo[entityId] = sortedSet;
			}
		}
		else
		{
			Log.Error($"[ReplicationGraph]AddRelevantForPlayerEntity {entityId} repeat add to relevantSet {playerEntityId}");
		}
	}

	public override void RomoveRelevantForPlayerEntity(World world, uint entityId, uint playerEntityId)
	{
		if (_relevantForPlayerEntitys.TryGetValue(playerEntityId, out SortedSet<uint> value))
		{
			value.Remove(entityId);
		}
		if (_entityRelevantInfo.TryGetValue(entityId, out SortedSet<uint> value2))
		{
			value2.Remove(playerEntityId);
		}
	}

	public AOI_GridManager GetGridManager()
	{
		return _gridManager;
	}
}
