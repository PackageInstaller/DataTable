using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Filter;

public class FilterLogic : IClass
{
	public const float DEFAULT_CHECK_RADIUS = 0.3f;

	private List<int> m_filteredEntityIds = new List<int>();

	uint IClass.objIndex { get; set; }

	int IClass.version { get; set; }

	public FilterRegionLogic regionLogic { private get; set; }

	public BaseFilterTargetLogic targetLogic { private get; set; }

	public BaseFilterCollectionLogic collectionLogic { private get; set; }

	void IClass.OnReset()
	{
		if (regionLogic != null)
		{
			ClassManager.Free(regionLogic);
			regionLogic = null;
		}
		if (targetLogic != null)
		{
			ClassManager.Free(targetLogic);
			targetLogic = null;
		}
		if (collectionLogic != null)
		{
			ClassManager.Free(collectionLogic);
			collectionLogic = null;
		}
		m_filteredEntityIds.Clear();
	}

	public bool ExecuteFilter(List<EntityHandle> checkEntityHandles, HashSet<int> globalExcludedEntityIds)
	{
		m_filteredEntityIds.Clear();
		return collectionLogic.CollectTargets(checkEntityHandles, globalExcludedEntityIds, ref m_filteredEntityIds);
	}

	public void QueryTargets(ref List<int> entityIds)
	{
		if (entityIds == null)
		{
			entityIds = new List<int>();
		}
		entityIds.Clear();
		entityIds.AddRange(m_filteredEntityIds);
	}

	public bool CheckTarget(EntityHandle entityHandle)
	{
		if (!targetLogic.CheckTarget(entityHandle))
		{
			return false;
		}
		float checkRadiusFromUnitCollider = GetCheckRadiusFromUnitCollider(entityHandle);
		Vector3 checkPosition = GetCheckPosition(entityHandle, checkRadiusFromUnitCollider);
		if (!regionLogic.CheckInRegion(checkPosition, checkRadiusFromUnitCollider))
		{
			return false;
		}
		return true;
	}

	private float GetCheckRadiusFromUnitCollider(EntityHandle entityHandle)
	{
		if (entityHandle == null || !entityHandle.IsValid())
		{
			return 0f;
		}
		AliveEntity entity = entityHandle.GetEntity<AliveEntity>();
		if (entity.data.unitConfig == null)
		{
			return 0f;
		}
		List<float> colliderList = TDBaseTable<TDUnitColliderRuntimeTable, TDUnitColliderRuntime, int>.GetData(entity.data.unitConfig.id).colliderList;
		if (colliderList != null && colliderList.Count == 4)
		{
			return Mathf.Min(colliderList.get_Item(2), colliderList.get_Item(3));
		}
		return 0.3f;
	}

	private Vector3 GetCheckPosition(EntityHandle entityHandle, float checkRadius)
	{
		return entityHandle.entity.transform.worldPosition + new Vector3(0f, checkRadius, 0f);
	}
}
