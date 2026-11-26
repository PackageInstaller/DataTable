using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Units.World;

public class WorldItemRenderComponent : AzurUnitComponent, IWorldUnitInstanceLifeCycle, IUnitComponentUpdate, IUnitBaseUpdate<IUnitComponentUpdate>, IWorldUnitUpdateOwner
{
	private const float CHECK_INTERVAL = 1f;

	private const float CHECK_INTERVAL_RANDOM = 0.25f;

	private float m_Timer;

	private float m_CheckInterval;

	private ItemModelControl m_ItemModelControl;

	private bool m_HasInstance;

	private Action m_CheckLODChange;

	bool IUnitComponentUpdate.FollowOwnerUpdateLod => true;

	protected override void OnCreate()
	{
		m_CheckInterval = 1f + UnityEngine.Random.Range(-0.25f, 0.25f);
		m_CheckLODChange = CheckLODChange;
	}

	protected override void OnDispose()
	{
		m_ItemModelControl = null;
		m_HasInstance = false;
		m_CheckLODChange = null;
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_HasInstance)
		{
			m_Timer += deltaTime;
			if (!(m_Timer < m_CheckInterval))
			{
				CheckLODChange();
			}
		}
	}

	public void OnInstanceCreated(IWorldInstance instance)
	{
		if (TryGetItemModelControl(instance, out m_ItemModelControl))
		{
			m_HasInstance = true;
			InitItemRenderControls();
		}
	}

	public static bool IsRequired(IWorldInstance instance)
	{
		if (TryGetItemModelControl(instance, out var itemModelControl))
		{
			return itemModelControl.Get<ItemRenderControl>() != null;
		}
		return false;
	}

	private static bool TryGetItemModelControl(IWorldInstance instance, out ItemModelControl itemModelControl)
	{
		if (instance is WorldItemEntity { model: ItemModelControl model })
		{
			itemModelControl = model;
			return true;
		}
		if (instance is WorldInstance worldInstance)
		{
			itemModelControl = worldInstance.GetComponent<ItemModelControl>();
			return itemModelControl != null;
		}
		itemModelControl = null;
		return false;
	}

	public void OnInstanceDestroy()
	{
		if (m_HasInstance)
		{
			DisposeItemRenderControls();
		}
		m_ItemModelControl = null;
		m_HasInstance = false;
	}

	private void CheckLODChange()
	{
		m_Timer = 0f;
		if (TryGetAOIDist3DAndSpawnerId(out var aoiDistance, out var _))
		{
			List<ItemRenderControl> renderControls = m_ItemModelControl.renderControls;
			for (int i = 0; i < renderControls.Count; i++)
			{
				renderControls.get_Item(i).CheckLODChange(aoiDistance);
			}
		}
	}

	private void InitItemRenderControls()
	{
		m_Timer = 0f;
		if (!TryGetAOIDist3DAndSpawnerId(out var aoiDistance, out var spawnerId))
		{
			return;
		}
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(spawnerId);
		if (data == null)
		{
			return;
		}
		List<ItemRenderControl> renderControls = m_ItemModelControl.renderControls;
		for (int i = 0; i < renderControls.Count; i++)
		{
			ItemRenderControl itemRenderControl = renderControls.get_Item(i);
			if (!itemRenderControl.SkipMeshLoad || !AppConfigManager.IsMobilePlatformForUI)
			{
				itemRenderControl.Init(data.resourceId, aoiDistance);
			}
		}
		ItemRenderControl.RegisterOnMaxLODLevelChanged(m_CheckLODChange);
	}

	private void DisposeItemRenderControls()
	{
		ItemRenderControl.DeregisterOnMaxLODLevelChanged(m_CheckLODChange);
		if (!m_ItemModelControl)
		{
			return;
		}
		List<ItemRenderControl> renderControls = m_ItemModelControl.renderControls;
		for (int i = 0; i < renderControls.Count; i++)
		{
			ItemRenderControl itemRenderControl = renderControls.get_Item(i);
			if ((bool)itemRenderControl)
			{
				itemRenderControl.Dispose();
			}
		}
	}

	private bool TryGetAOIDist3DAndSpawnerId(out float aoiDistance, out int spawnerId)
	{
		bool result = false;
		aoiDistance = float.MinValue;
		spawnerId = 0;
		if (m_Target is WorldUnit worldUnit)
		{
			if (worldUnit.WorldInstance is WorldEntity worldEntity)
			{
				aoiDistance = worldEntity.AOIDist3D;
				spawnerId = worldEntity.worldData.spawnerId;
				result = true;
			}
			else if (worldUnit.WorldInstance is WorldInstance worldInstance)
			{
				aoiDistance = worldInstance.AOIDist3D;
				spawnerId = worldInstance.spawnerId;
				result = true;
			}
		}
		else if (m_Target is PlayableObject { entity: { } entity } && entity.IsValid())
		{
			aoiDistance = entity.AOIDist3D;
			spawnerId = entity.worldData.spawnerId;
			result = true;
		}
		return result;
	}

	UnitUpdateBucketConfig IUnitBaseUpdate<IUnitComponentUpdate>.GetUpdateBucketConfig()
	{
		return UnitUpdateBucketConfig.CreateRoundRobin(4, accumulateDeltaTimePerElement: true, shouldCheckDirty: false, accumulateDeltaTimeWhenLodSkipped: true);
	}

	void IUnitBaseUpdate<IUnitComponentUpdate>.Update(in UpdateContext context)
	{
		OnUpdate(context.deltaTime);
	}
}
