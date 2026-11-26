using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task;
using Azur.Gameplay.Units.World;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using XLua;

namespace Azur.Gameplay.World.WorldInteract;

internal sealed class WorldInteractEntityController
{
	private const string INTERACT_ENTITY_LIST = "WORLD_FIRST_DISCOVERED_ITEM";

	private const int TIPS_INTERACT_ID = 3002;

	private readonly List<int> m_HostInteractList = new List<int>();

	private List<List<string>> m_TempTableParseList = new List<List<string>>();

	public WorldInteractObject AddInteractByConfigId(EntityHandle handle, int configId, string param = null, bool checkConflict = true)
	{
		TDWorldInteract data = TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetData(configId);
		if (null == data)
		{
			return null;
		}
		WorldEntity worldEntity = handle?.GetEntity<WorldEntity>();
		if (worldEntity == null)
		{
			return null;
		}
		if (param == null)
		{
			param = string.Empty;
		}
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(worldEntity.worldData.worldUnitId);
		if (worldUnit == null || worldEntity.worldData.worldUnitId == 0L)
		{
			if (!handle.entity.IsValid())
			{
				return null;
			}
			if (worldEntity.transform.gameObject != null)
			{
				return AddMonoInteractByConfigId(worldEntity.transform.gameObject, configId, handle, param, checkConflict);
			}
			return null;
		}
		WorldInteractComponent worldInteractComponent = worldUnit.GetComponent<WorldInteractComponent>();
		if (worldInteractComponent == null)
		{
			worldInteractComponent = worldUnit.AddComponent<WorldInteractComponent>();
		}
		return worldInteractComponent.RegisterWorldInteract(data, handle, param, checkConflict);
	}

	[BlackList]
	public WorldInteractObject AddMonoInteractByConfigId(GameObject go, int configId, EntityHandle handle = null, string param = null, bool checkConflict = true)
	{
		TDWorldInteract data = TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetData(configId);
		if (null == data)
		{
			return null;
		}
		if (param == null)
		{
			param = string.Empty;
		}
		return go.GetOrAddComponent<WorldInteractMonoComponent>().RegisterWorldInteract(data, handle, param, checkConflict);
	}

	public void RemoveInteractBySId(EntityHandle handle, int sId)
	{
		WorldEntity worldEntity = handle?.GetEntity<WorldEntity>();
		if (worldEntity == null)
		{
			return;
		}
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(worldEntity.worldData.worldUnitId);
		if (worldUnit == null || worldEntity.worldData.worldUnitId == 0L)
		{
			if (worldEntity.IsValid() && worldEntity.transform.gameObject != null)
			{
				RemoveMonoInteractBySId(worldEntity.transform.gameObject, sId);
			}
		}
		else
		{
			worldUnit.GetComponent<WorldInteractComponent>()?.RemoveInteractBySId(sId);
		}
	}

	public void RemoveInteractByConfigId(EntityHandle handle, int configId)
	{
		WorldEntity worldEntity = handle?.GetEntity<WorldEntity>();
		if (worldEntity == null)
		{
			return;
		}
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(worldEntity.worldData.worldUnitId);
		if (worldUnit == null || worldEntity.worldData.worldUnitId == 0L)
		{
			if (worldEntity.IsValid() && worldEntity.transform.gameObject != null)
			{
				RemoveMonoInteractByConfigId(worldEntity.transform.gameObject, configId);
			}
		}
		else
		{
			worldUnit.GetComponent<WorldInteractComponent>()?.RemoveInteractByConfigId(configId);
		}
	}

	private static void RemoveMonoInteractBySId(GameObject go, int sId)
	{
		go.GetComponent<WorldInteractMonoComponent>()?.RemoveInteractBySId(sId);
	}

	private static void RemoveMonoInteractByConfigId(GameObject go, int configId)
	{
		go.GetComponent<WorldInteractMonoComponent>()?.RemoveInteractByConfigId(configId);
	}

	public int GetInteractSidWithConfigId(EntityHandle handle, int configId)
	{
		WorldEntity worldEntity = handle?.GetEntity<WorldEntity>();
		if (worldEntity == null)
		{
			return 0;
		}
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(worldEntity.worldData.worldUnitId);
		if (worldUnit == null || worldEntity.worldData.worldUnitId == 0L)
		{
			GameObject gameObject = worldEntity.transform?.gameObject;
			if (!(gameObject != null))
			{
				return 0;
			}
			return (gameObject.GetComponent<WorldInteractMonoComponent>()?.Logic?.GetInteractSidWithConfigId(configId)).GetValueOrDefault();
		}
		return worldUnit.GetComponent<WorldInteractComponent>()?.GetInteractSidWithConfigId(configId) ?? 0;
	}

	public void TryRemoveWorldInteractComponent(EntityHandle handle)
	{
		WorldEntity worldEntity = handle?.GetEntity<WorldEntity>();
		if (worldEntity == null)
		{
			return;
		}
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(worldEntity.worldData.worldUnitId);
		if (worldUnit == null || worldEntity.worldData.worldUnitId == 0L)
		{
			if (worldEntity.IsValid() && worldEntity.transform.gameObject != null)
			{
				WorldInteractMonoComponent component = worldEntity.transform.gameObject.GetComponent<WorldInteractMonoComponent>();
				if (component != null)
				{
					component.UnregisterWorldInteracts();
				}
			}
		}
		else if (worldUnit.GetComponent<WorldInteractComponent>() != null)
		{
			worldUnit.RemoveComponent<WorldInteractComponent>();
		}
	}

	public void TryAddWorldInteractComponent(EntityHandle handle)
	{
		WorldEntity worldEntity = handle?.GetEntity<WorldEntity>();
		if (worldEntity == null)
		{
			return;
		}
		int worldId = worldEntity.worldData.worldId;
		int worldMapId = worldEntity.worldData.worldMapId;
		bool dynamic = worldEntity.worldData.dynamic;
		m_HostInteractList.Clear();
		List<List<string>> list = null;
		if (!dynamic && worldMapId != 0 && !TDWorldmapTable.IsDynamicObject(worldMapId))
		{
			TDWorldmap data = TDWorldmapTable.GetData(worldMapId, worldId);
			if (data == null)
			{
				return;
			}
			data.interactOverrideParams.ToListList(ref m_TempTableParseList);
			list = m_TempTableParseList;
			m_HostInteractList.AddRange(data.GetInteractList);
		}
		if (m_HostInteractList.Count == 0)
		{
			TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(worldEntity.worldData.spawnerId);
			if (null == data2)
			{
				return;
			}
			list = data2.GetIneractParams();
			m_HostInteractList.AddRange(data2.GetIneractOps());
		}
		if (ShouldInjectTaskCoverTalk(worldEntity) && !HasTalkInteract(m_HostInteractList))
		{
			m_HostInteractList.Insert(0, 1);
		}
		if (m_HostInteractList == null || m_HostInteractList.Count == 0)
		{
			return;
		}
		WorldInteractComponent worldInteractComponent = null;
		WorldInteractComponentLogic worldInteractComponentLogic = null;
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(worldEntity.worldData.worldUnitId);
		if (worldUnit == null || worldEntity.worldData.worldUnitId == 0L)
		{
			worldInteractComponentLogic = worldEntity.transform.gameObject.GetOrAddComponent<WorldInteractMonoComponent>().Logic;
		}
		else
		{
			worldInteractComponent = worldUnit.GetComponent<WorldInteractComponent>();
			if (worldInteractComponent == null)
			{
				worldInteractComponent = worldUnit.AddComponent<WorldInteractComponent>();
			}
			worldInteractComponentLogic = worldInteractComponent.Logic;
		}
		worldInteractComponentLogic?.ClearInteract();
		for (int i = 0; i < m_HostInteractList.Count; i++)
		{
			TDWorldInteract data3 = TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetData(m_HostInteractList.get_Item(i));
			if (!(null == data3))
			{
				List<string> list2 = list?.ElementAtOrDefault(i);
				int num = 0;
				if (data3.interactAction < 10000 && list2 != null && list2.Count > 1)
				{
					num = 1;
				}
				string param = ((list2 != null && list2.Count > num) ? list2.get_Item(num) : string.Empty);
				if (worldInteractComponent != null)
				{
					worldInteractComponent.RegisterWorldInteract(data3, handle, param);
				}
				else
				{
					worldInteractComponentLogic?.RegisterWorldInteract(data3, handle, param);
				}
			}
		}
	}

	private static bool ShouldInjectTaskCoverTalk(WorldEntity entity)
	{
		if (entity == null)
		{
			return false;
		}
		if (entity.BindHandle?.GetEntity<NpcEntity>() == null)
		{
			return false;
		}
		int num = ResolveTaskCoverStoryKey(entity);
		if (num == 0)
		{
			return false;
		}
		return AzurWorld.TaskMgr.GetStaticCoverStoryId(num) != 0;
	}

	private static int ResolveTaskCoverStoryKey(WorldEntity entity)
	{
		int worldMapId = entity.worldData.worldMapId;
		if (worldMapId != 0)
		{
			return worldMapId;
		}
		return TaskDerivedIdUtility.ToLegacyIntId(AzurWorld.TaskMgr.GetTaskObjectByEntityId(entity.data.entityId)?.createNpcId ?? 0);
	}

	private static bool HasTalkInteract(List<int> interactList)
	{
		if (interactList == null || interactList.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < interactList.Count; i++)
		{
			TDWorldInteract data = TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetData(interactList.get_Item(i));
			if (data != null && data.interactAction == 1)
			{
				return true;
			}
		}
		return false;
	}

	public void TryAddModelTipsAction(EntityHandle handle)
	{
		WorldEntity worldEntity = handle?.GetEntity<WorldEntity>();
		if (worldEntity == null)
		{
			return;
		}
		IReadOnlyList<int> readOnlyList = TDGameExtend.listVal(TDGameTable.GetData("WORLD_FIRST_DISCOVERED_ITEM"));
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			if (readOnlyList.get_Item(i) == (int)worldEntity.worldData.worldType)
			{
				AddInteractByConfigId(handle, 3002);
				break;
			}
		}
	}

	public void TrySetWorldInteractComponentActive(EntityHandle handle, bool active)
	{
		WorldEntity worldEntity = handle?.GetEntity<WorldEntity>();
		if (worldEntity == null)
		{
			return;
		}
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(worldEntity.worldData.worldUnitId);
		if (worldUnit == null || worldEntity.worldData.worldUnitId == 0L)
		{
			if (worldEntity.IsValid() && worldEntity.transform.gameObject != null)
			{
				WorldInteractMonoComponent component = worldEntity.transform.gameObject.GetComponent<WorldInteractMonoComponent>();
				if (component != null)
				{
					component.SetWorldInteractsActive(active);
				}
			}
		}
		else
		{
			worldUnit.GetComponent<WorldInteractComponent>()?.SetWorldInteractsActive(active);
		}
	}

	public void TrySetWorldInteractComponentVisible(EntityHandle handle, bool visible, bool createIfNull = false)
	{
		WorldEntity worldEntity = handle?.GetEntity<WorldEntity>();
		if (worldEntity == null)
		{
			return;
		}
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(worldEntity.worldData.worldUnitId);
		if (worldEntity.IsValid())
		{
			GameObject gameObject = worldEntity.transform.gameObject;
			if (gameObject != null)
			{
				WorldInteractMonoComponent worldInteractMonoComponent = null;
				worldInteractMonoComponent = ((!createIfNull) ? gameObject.GetComponent<WorldInteractMonoComponent>() : gameObject.GetOrAddComponent<WorldInteractMonoComponent>());
				if (worldInteractMonoComponent != null)
				{
					worldInteractMonoComponent.SetWorldInteractsVisible(visible);
				}
			}
		}
		if (worldUnit != null && worldEntity.worldData.worldUnitId != 0L)
		{
			WorldInteractComponent worldInteractComponent = null;
			((!createIfNull) ? worldUnit.GetComponent<WorldInteractComponent>() : worldUnit.GetOrAddComponent<WorldInteractComponent>())?.SetWorldInteractsVisible(visible);
		}
	}
}
