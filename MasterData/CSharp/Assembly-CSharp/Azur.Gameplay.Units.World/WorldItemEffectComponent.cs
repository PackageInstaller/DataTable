using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Units.World;

public class WorldItemEffectComponent : AzurUnitComponent, IWorldUnitInstanceLifeCycle, IUnitComponentUpdate, IUnitBaseUpdate<IUnitComponentUpdate>, IWorldUnitUpdateOwner
{
	private bool m_HasInstance;

	private bool m_PendingInitialCullingCheck;

	private bool m_WaitingForInitialMeshes;

	private bool m_DistanceCullingEnabled = true;

	private ItemModelControl m_ItemModelControl;

	private bool m_PreloadingEffects;

	public static bool AllEffectNotCulled = false;

	private static float m_MaxEffectVisibleDistance = 60f;

	public static float MaxEffectVisibleAOIDistance => m_MaxEffectVisibleDistance;

	bool IUnitComponentUpdate.FollowOwnerUpdateLod => true;

	private static event Action s_OnMaxEffectVisibleDistanceChange;

	protected override void OnCreate()
	{
		m_DistanceCullingEnabled = true;
		s_OnMaxEffectVisibleDistanceChange += CheckAllEffectShouldBeCulled;
	}

	protected override void OnDispose()
	{
		DisposeItemEffects();
		s_OnMaxEffectVisibleDistanceChange -= CheckAllEffectShouldBeCulled;
		m_HasInstance = false;
		m_PendingInitialCullingCheck = false;
		m_WaitingForInitialMeshes = false;
		m_DistanceCullingEnabled = true;
		m_ItemModelControl = null;
	}

	protected override void OnUpdate(float dt)
	{
		if (!m_HasInstance)
		{
			return;
		}
		OnUpdateEveryFrame(dt);
		if (m_WaitingForInitialMeshes && AreInitialMeshesReady())
		{
			m_WaitingForInitialMeshes = false;
		}
		if (m_PendingInitialCullingCheck)
		{
			if (TryCheckAllEffectShouldBeCulled())
			{
				m_PendingInitialCullingCheck = false;
			}
		}
		else
		{
			CheckAllEffectShouldBeCulled();
		}
		UpdateEffectPreloading();
		CheckAnyEffectNeedToBeReleased(dt);
	}

	public void OnInstanceCreated(IWorldInstance instance)
	{
		DisposeItemEffects();
		m_HasInstance = false;
		m_PendingInitialCullingCheck = false;
		m_WaitingForInitialMeshes = false;
		m_ItemModelControl = null;
		if (TryGetItemModelControl(instance, out m_ItemModelControl, out var spawnerId))
		{
			m_WaitingForInitialMeshes = m_Target is WorldUnit;
			m_HasInstance = true;
			InitItemEffectControls(m_ItemModelControl, spawnerId);
			m_PendingInitialCullingCheck = m_DistanceCullingEnabled;
		}
	}

	public void OnInstanceDestroy()
	{
		DisposeItemEffects();
		m_HasInstance = false;
		m_PendingInitialCullingCheck = false;
		m_WaitingForInitialMeshes = false;
		m_ItemModelControl = null;
	}

	public static bool IsRequired(IWorldInstance instance)
	{
		if (TryGetItemModelControl(instance, out var itemModelControl, out var _))
		{
			return itemModelControl.Get<ItemEffectControl>() != null;
		}
		return false;
	}

	private static bool TryGetItemModelControl(IWorldInstance instance, out ItemModelControl itemModelControl, out int spawnerId)
	{
		if (instance is WorldItemEntity { model: ItemModelControl model } worldItemEntity)
		{
			itemModelControl = model;
			spawnerId = worldItemEntity.data.spawnerId;
			return true;
		}
		if (instance is WorldInstance worldInstance)
		{
			itemModelControl = worldInstance.GetComponent<ItemModelControl>();
			spawnerId = worldInstance.spawnerId;
			return itemModelControl != null;
		}
		itemModelControl = null;
		spawnerId = 0;
		return false;
	}

	private void DisposeItemEffects()
	{
		m_PreloadingEffects = false;
		if (m_ItemModelControl == null)
		{
			return;
		}
		foreach (ItemEffectControl itemEffectControl in m_ItemModelControl.itemEffectControls)
		{
			if ((bool)itemEffectControl)
			{
				itemEffectControl.DisposeRuntimeEffect();
			}
		}
	}

	private void UpdateEffectPreloading()
	{
		if (!m_DistanceCullingEnabled || m_Target is IBreakableItem)
		{
			SetEffectPreloading(preload: false);
			return;
		}
		WorldItemEffectLoadPolicy.Config current = WorldItemEffectLoadPolicy.Current;
		if (current.IsAsync && !(m_ItemModelControl == null) && TryGetAOIDist2D(out var aoiDistance, out var _))
		{
			bool effectPreloading = current.ShouldHoldPreload(aoiDistance, m_PreloadingEffects);
			SetEffectPreloading(effectPreloading);
		}
	}

	private void SetEffectPreloading(bool preload)
	{
		if (preload == m_PreloadingEffects)
		{
			return;
		}
		m_PreloadingEffects = preload;
		if (m_ItemModelControl == null)
		{
			return;
		}
		foreach (ItemEffectControl itemEffectControl in m_ItemModelControl.itemEffectControls)
		{
			if ((bool)itemEffectControl)
			{
				itemEffectControl.SetPreloadRequested(preload);
			}
		}
	}

	private bool AreInitialMeshesReady()
	{
		if (m_ItemModelControl == null)
		{
			return false;
		}
		List<ItemRenderControl> renderControls = m_ItemModelControl.renderControls;
		for (int i = 0; i < renderControls.Count; i++)
		{
			ItemRenderControl itemRenderControl = renderControls.get_Item(i);
			if (itemRenderControl != null && !itemRenderControl.IsInitialMeshLoadReady)
			{
				return false;
			}
		}
		return true;
	}

	private void InitItemEffectControls(ItemModelControl itemModelControl, int spawnerId)
	{
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(spawnerId);
		if (!(data == null))
		{
			int resourceId = data.resourceId;
			for (int i = 0; i < itemModelControl.itemEffectControls.Count; i++)
			{
				itemModelControl.itemEffectControls.get_Item(i).Init(resourceId);
			}
		}
	}

	private void OnUpdateEveryFrame(float dt)
	{
		if (!(m_ItemModelControl == null))
		{
			for (int i = 0; i < m_ItemModelControl.itemEffectControls.Count; i++)
			{
				m_ItemModelControl.itemEffectControls.get_Item(i).OnUpdateEveryFrame(dt);
			}
		}
	}

	private void CheckAnyEffectNeedToBeReleased(float unpreciseDeltaTime)
	{
		if (!(m_ItemModelControl == null))
		{
			for (int i = 0; i < m_ItemModelControl.itemEffectControls.Count; i++)
			{
				m_ItemModelControl.itemEffectControls.get_Item(i).UpdateForItemEffectControl(unpreciseDeltaTime);
			}
		}
	}

	public void SetDistanceCullingEnabled(bool enabled)
	{
		if (m_DistanceCullingEnabled != enabled)
		{
			m_DistanceCullingEnabled = enabled;
			m_PendingInitialCullingCheck = enabled;
			if (!enabled)
			{
				SetEffectPreloading(preload: false);
			}
		}
	}

	public static void GMSetMaxEffectVisibleDistance(float distance)
	{
		bool flag = !Mathf.Approximately(m_MaxEffectVisibleDistance, distance);
		m_MaxEffectVisibleDistance = distance;
		if (flag)
		{
			s_OnMaxEffectVisibleDistanceChange?.Invoke();
		}
	}

	private void CheckAllEffectShouldBeCulled()
	{
		TryCheckAllEffectShouldBeCulled();
	}

	private bool TryCheckAllEffectShouldBeCulled()
	{
		if (!m_HasInstance || !m_DistanceCullingEnabled)
		{
			return false;
		}
		if (m_WaitingForInitialMeshes)
		{
			return false;
		}
		if (!TryGetAOIDist2D(out var aoiDistance, out var effectDistance))
		{
			return false;
		}
		float num = ((effectDistance > 0f) ? effectDistance : MaxEffectVisibleAOIDistance);
		bool shouldBeCulled = !AllEffectNotCulled && aoiDistance > num;
		for (int i = 0; i < m_ItemModelControl.itemEffectControls.Count; i++)
		{
			m_ItemModelControl.itemEffectControls.get_Item(i).SetShouldBeCulled(shouldBeCulled);
		}
		return true;
	}

	private bool TryGetAOIDist2D(out float aoiDistance, out float effectDistance)
	{
		bool flag = false;
		aoiDistance = float.MinValue;
		effectDistance = 0f;
		if (m_Target is WorldUnit worldUnit)
		{
			if (worldUnit.WorldInstance is WorldEntity worldEntity)
			{
				aoiDistance = worldEntity.AOIDist2D;
				effectDistance = worldEntity.AOIEffectDist2D;
				flag = true;
			}
			else if (worldUnit.WorldInstance is WorldInstance worldInstance)
			{
				if (!worldInstance.HasAOIDistance)
				{
					return false;
				}
				aoiDistance = worldInstance.AOIDist2D;
				flag = true;
			}
		}
		else if (m_Target is PlayableObject { entity: var entity })
		{
			aoiDistance = entity.AOIDist2D;
			effectDistance = entity.AOIEffectDist2D;
			flag = true;
		}
		if (flag)
		{
			return aoiDistance >= 0f;
		}
		return false;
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
