using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("查找范围内实体", 0)]
[Category("世界/通用/entity")]
[Description("查找范围内的实体，如果没有找到会一直找下去")]
public class FindEntityToRange : WorldFlowNode
{
	[Name("查找点中心点", 0)]
	public BBParameter<Vector3> pos;

	[Name("查找范围", 0)]
	public BBParameter<float> range;

	[Name("查找返回entity列表", 0)]
	public BBParameter<List<int>> entityList;

	[Name("查找间隔时间", 0)]
	public BBParameter<float> intervalTime;

	[Name("过滤战斗状态", 0)]
	public BBParameter<bool> excludeFight;

	[Name("筛选怪物组的index", 0)]
	public BBParameter<Dictionary<int, List<int>>> enemyGroupIndex;

	[Name("筛选怪物组的mapId一样的", 0)]
	public BBParameter<Dictionary<int, List<int>>> enemyGrpupWorldMapId;

	[Name("筛选mapId一样的", 0)]
	public BBParameter<List<int>> worldMapIds;

	[Name("最少个数", 0)]
	public BBParameter<int> minCount;

	[Name("最大个数", 0)]
	public BBParameter<int> maxCount;

	private bool isUpdate;

	private Flow m_f;

	private FlowOutput m_success;

	private FlowOutput m_fail;

	private float currentTime;

	public int GetNeedCount()
	{
		if (minCount == null)
		{
			return 0;
		}
		return minCount.value;
	}

	protected override void RegisterPorts()
	{
		m_success = AddFlowOutput("成功");
		m_fail = AddFlowOutput("失败");
		AddFlowInput("In", (Flow f) =>
		{
			isUpdate = true;
			m_f = f;
		});
	}

	protected override void OnStart()
	{
		UpdateSource.AddUpdateEventHandler(OnUpdate, "FindEntityToRange");
	}

	protected override void OnStop()
	{
		UpdateSource.RemoveUpdateEventHandler(OnUpdate);
	}

	private void OnUpdate()
	{
		if (isUpdate && !(Time.time - currentTime < intervalTime.value))
		{
			currentTime = Time.time;
			List<int> entityRids = AzurCollectionPool<List<int>, int>.Get();
			FindEntity(ref entityRids);
			List<int> result = AzurCollectionPool<List<int>, int>.Get();
			if (!FilterWorldMapId(entityRids, ref result) && !FilterGroupIndex(entityRids, ref result))
			{
				FilterGroupWorldMapId(entityRids, ref result);
			}
			FilterCount(ref result);
			FilterOneGroup(ref result);
			FilterFightState(ref result);
			if (result.Count > 0)
			{
				entityList.value.AddRange(result);
				m_success.Call(m_f);
				isUpdate = false;
				currentTime = 0f;
			}
			else
			{
				m_fail.Call(m_f);
			}
			entityRids.Clear();
			result.Clear();
			AzurCollectionPool<List<int>, int>.Release(entityRids);
			AzurCollectionPool<List<int>, int>.Release(result);
		}
	}

	private void FindEntity(ref List<int> entityRids)
	{
		List<EntityHandle> allEntities = EntityManager.GetAllEntities();
		for (int i = 0; i < allEntities.Count; i++)
		{
			if (allEntities.get_Item(i) != null && allEntities.get_Item(i).entity != null && allEntities.get_Item(i).entity.IsValid() && (!(allEntities.get_Item(i).entity is MonsterEntity monsterEntity) || monsterEntity.data.BelongGroup == null || monsterEntity.data.BelongGroup.IsAllEnemyEntityCreated()))
			{
				Vector3 b = allEntities.get_Item(i).entity.transform.position;
				if (Vector3.Distance(pos.value, b) < range.value)
				{
					entityRids.Add(allEntities.get_Item(i).entity.data.entityId);
				}
			}
		}
	}

	private bool FilterGroupIndex(List<int> enemyList, ref List<int> result)
	{
		if (enemyGroupIndex == null || enemyGroupIndex.value == null || enemyGroupIndex.value.Count == 0)
		{
			return false;
		}
		Dictionary<int, List<int>> value = enemyGroupIndex.value;
		for (int i = 0; i < enemyList.Count; i++)
		{
			if (result.Contains(enemyList.get_Item(i)))
			{
				continue;
			}
			EntityHandle entityHandle = EntityManager.GetEntity(enemyList.get_Item(i));
			if (entityHandle == null || entityHandle.entity == null || !(entityHandle.entity is MonsterEntity monsterEntity) || monsterEntity.data.BelongGroup == null)
			{
				continue;
			}
			foreach (KeyValuePair<int, List<int>> item in value)
			{
				if (monsterEntity.data.BelongGroup.GroupID != item.Key)
				{
					continue;
				}
				if (item.Value == null || item.Value.Count == 0)
				{
					for (int j = 0; j < monsterEntity.data.BelongGroup.MaxEnemyCount; j++)
					{
						int entityIDByEnemyIndex = monsterEntity.data.BelongGroup.GetEntityIDByEnemyIndex(j);
						if (entityIDByEnemyIndex > 0)
						{
							result.Add(entityIDByEnemyIndex);
						}
					}
					continue;
				}
				for (int k = 0; k < item.Value.Count; k++)
				{
					int num = item.Value.get_Item(k);
					if (num > 0)
					{
						int entityIDByEnemyIndex2 = monsterEntity.data.BelongGroup.GetEntityIDByEnemyIndex(num);
						if (entityIDByEnemyIndex2 > 0)
						{
							result.Add(entityIDByEnemyIndex2);
						}
					}
				}
			}
		}
		return true;
	}

	private bool FilterGroupWorldMapId(List<int> enemyList, ref List<int> result)
	{
		if (enemyGrpupWorldMapId == null || enemyGrpupWorldMapId.value == null || enemyGrpupWorldMapId.value.Count == 0)
		{
			return false;
		}
		Dictionary<int, List<int>> value = enemyGrpupWorldMapId.value;
		for (int i = 0; i < enemyList.Count; i++)
		{
			if (result.Contains(enemyList.get_Item(i)))
			{
				continue;
			}
			EntityHandle entityHandle = EntityManager.GetEntity(enemyList.get_Item(i));
			if (entityHandle == null || entityHandle.entity == null || !(entityHandle.entity is MonsterEntity monsterEntity) || monsterEntity.data.BelongGroup == null)
			{
				continue;
			}
			foreach (KeyValuePair<int, List<int>> item in value)
			{
				if (monsterEntity.data.BelongGroup.GroupID != item.Key)
				{
					continue;
				}
				if (item.Value == null || item.Value.Count == 0)
				{
					for (int j = 0; j < monsterEntity.data.BelongGroup.MaxEnemyCount; j++)
					{
						int entityIDByEnemyIndex = monsterEntity.data.BelongGroup.GetEntityIDByEnemyIndex(j);
						if (entityIDByEnemyIndex > 0 && !result.Contains(entityIDByEnemyIndex))
						{
							result.Add(entityIDByEnemyIndex);
						}
					}
					continue;
				}
				for (int k = 0; k < item.Value.Count; k++)
				{
					if (item.Value.get_Item(k) <= 0)
					{
						continue;
					}
					List<int> enemyId = AzurCollectionPool<List<int>, int>.Get();
					monsterEntity.data.BelongGroup.GetAllEnemyEntityId(ref enemyId);
					for (int l = 0; l < enemyId.Count; l++)
					{
						int num = enemyId.get_Item(l);
						if (num > 0)
						{
							result.Add(num);
						}
					}
					enemyId.Clear();
					AzurCollectionPool<List<int>, int>.Release(enemyId);
				}
			}
		}
		return true;
	}

	private bool FilterWorldMapId(List<int> enemyList, ref List<int> result)
	{
		if (worldMapIds == null || worldMapIds.value == null || worldMapIds.value.Count == 0)
		{
			return false;
		}
		List<int> value = worldMapIds.value;
		for (int i = 0; i < enemyList.Count; i++)
		{
			if (!result.Contains(enemyList.get_Item(i)) && value.Contains(enemyList.get_Item(i)))
			{
				result.Add(enemyList.get_Item(i));
			}
		}
		return true;
	}

	private bool FilterCount(ref List<int> result)
	{
		if (maxCount == null || minCount == null || (maxCount.value == 0 && minCount.value == 0))
		{
			return false;
		}
		if (result.Count <= maxCount.value && result.Count >= minCount.value)
		{
			return false;
		}
		if (result.Count < minCount.value)
		{
			result.Clear();
			return false;
		}
		if (result.Count >= maxCount.value)
		{
			result.RemoveRange(maxCount.value, result.Count - maxCount.value);
		}
		return true;
	}

	private void FilterOneGroup(ref List<int> result)
	{
		if (result.Count == 0)
		{
			return;
		}
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		list.Clear();
		list.AddRange(result);
		result.Clear();
		EntityHandle entityHandle = EntityManager.GetEntity(list.get_Item(Random.Range(0, list.Count)));
		if (entityHandle == null || entityHandle.entity == null)
		{
			return;
		}
		if (entityHandle.entity is MonsterEntity monsterEntity)
		{
			for (int i = 0; i < list.Count; i++)
			{
				EntityHandle entityHandle2 = EntityManager.GetEntity(list.get_Item(i));
				if (entityHandle2 != null && entityHandle2.entity != null && entityHandle2.entity is MonsterEntity monsterEntity2 && monsterEntity2.data.BelongGroup == monsterEntity.data.BelongGroup)
				{
					result.Add(list.get_Item(i));
				}
			}
		}
		list.Clear();
		AzurCollectionPool<List<int>, int>.Release(list);
	}

	private void FilterFightState(ref List<int> result)
	{
		if (excludeFight == null || !excludeFight.value)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (int item in result)
		{
			EntityHandle entityHandle = EntityManager.GetEntity(item);
			if (entityHandle == null || entityHandle.entity == null || !(entityHandle.entity is MonsterEntity) || (entityHandle.GetEntity<MonsterEntity>().GetMonsterScene() == EEntityScene.World && entityHandle.GetEntity<MonsterEntity>().data.BelongGroup != null && entityHandle.GetEntity<MonsterEntity>().data.BelongGroup.CurrentEnemyState == EWorldEnemyState.World))
			{
				continue;
			}
			foreach (EnemyUnit enemyUnit in entityHandle.GetEntity<MonsterEntity>().data.BelongGroup.GetEnemyUnitList())
			{
				if (!list.Contains(enemyUnit.EntityID))
				{
					list.Add(enemyUnit.EntityID);
				}
			}
		}
		foreach (int item2 in list)
		{
			result.Remove(item2);
		}
		list.Clear();
	}
}
