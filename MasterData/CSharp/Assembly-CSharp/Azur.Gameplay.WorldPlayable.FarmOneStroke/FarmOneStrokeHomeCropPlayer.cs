using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using GPUSkinInstancing;
using Lens.Framework.Extension;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.BigWorld;
using Unity.Mathematics;
using UnityEngine;
using YooAsset;

namespace Azur.Gameplay.WorldPlayable.FarmOneStroke;

public sealed class FarmOneStrokeHomeCropPlayer
{
	private sealed class GridCropState
	{
		public int homeObjectId = -1;

		public int entityId = -1;

		public int oldEntityId = -1;

		public int growCompleteTimerId = -1;

		public GameObject ripeEffectInstance;

		public int ripeEffectTimerId = -1;

		public int ripeEffectRequestVersion;

		public int requestVersion;
	}

	private const string GrowAnimName = "Grow";

	private const string RipeEffectPath = "Effect/Home/Plant/pre_home_crop_growup_01.prefab";

	private const float RipeEffectDurationSeconds = 2f;

	private readonly Dictionary<int2, GridCropState> m_GridStates = new Dictionary<int2, GridCropState>();

	private uint m_SeedId;

	private float m_SeedToGrowFallbackSeconds;

	private float m_GrowToMatureFallbackSeconds;

	private int m_RequestVersion;

	public void Configure(uint seedId, float seedToGrowFallbackSeconds, float growToMatureFallbackSeconds = 0f)
	{
		m_SeedId = seedId;
		m_SeedToGrowFallbackSeconds = ((seedToGrowFallbackSeconds > 0f) ? seedToGrowFallbackSeconds : 1.5f);
		m_GrowToMatureFallbackSeconds = ((growToMatureFallbackSeconds > 0f) ? growToMatureFallbackSeconds : m_SeedToGrowFallbackSeconds);
	}

	public void ClearAll()
	{
		m_RequestVersion++;
		foreach (KeyValuePair<int2, GridCropState> gridState in m_GridStates)
		{
			StopGrowTimer(gridState.Value);
			StopRipeEffect(gridState.Value);
			RemoveEntity(gridState.Value);
		}
		m_GridStates.Clear();
	}

	public void ClearGrid(int2 grid)
	{
		if (m_GridStates.TryGetValue(grid, out var value))
		{
			m_GridStates.Remove(grid);
			StopGrowTimer(value);
			StopRipeEffect(value);
			RemoveEntity(value);
		}
	}

	public void ShowSeed(int2 grid, Transform cropRoot)
	{
		if (m_SeedId == 0 || cropRoot == null)
		{
			return;
		}
		TDHomeSeeds data = TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetData((int)m_SeedId);
		if (data == null)
		{
			MJLog.LogError("[播种一笔画] 家园作物 seedId={0} 表不存在", m_SeedId, ELogModule.Playable);
			return;
		}
		int seedParam = data.seedParam;
		if (seedParam > 0)
		{
			RefreshEntity(grid, cropRoot, seedParam, playGrow: false, 0f);
		}
	}

	public void PlaySeedToGrow(int2 grid, Transform cropRoot, Action<bool> onComplete)
	{
		if (m_SeedId == 0 || cropRoot == null)
		{
			onComplete?.Invoke(obj: true);
			return;
		}
		TDHomeSeeds data = TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetData((int)m_SeedId);
		if (data == null)
		{
			MJLog.LogError("[播种一笔画] 家园作物 seedId={0} 表不存在", m_SeedId, ELogModule.Playable);
			onComplete?.Invoke(obj: true);
			return;
		}
		int grow1ObjId = GetGrow1ObjId(data);
		if (grow1ObjId <= 0)
		{
			MJLog.LogError("[播种一笔画] 家园作物 seedId={0} 无幼苗 objId", m_SeedId, ELogModule.Playable);
			onComplete?.Invoke(obj: true);
			return;
		}
		if (!m_GridStates.TryGetValue(grid, out var state))
		{
			state = GetOrCreateState(grid);
		}
		StopGrowTimer(state);
		RefreshEntity(grid, cropRoot, grow1ObjId, playGrow: true, 0.092f, (EntityHandle handle) =>
		{
			if (IsCurrentGridState(grid, state))
			{
				if (handle == null || !handle.IsValid())
				{
					onComplete?.Invoke(obj: true);
				}
				else
				{
					float interval = ResolveGrowAnimDuration(handle, m_SeedToGrowFallbackSeconds);
					state.growCompleteTimerId = TimerMgr.instance.Once((float _) =>
					{
						if (IsCurrentGridState(grid, state))
						{
							state.growCompleteTimerId = -1;
							onComplete?.Invoke(obj: true);
						}
					}, interval);
				}
			}
		});
	}

	public void EnsureGrowState(int2 grid, Transform cropRoot)
	{
		if (m_SeedId == 0 || cropRoot == null)
		{
			return;
		}
		TDHomeSeeds data = TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetData((int)m_SeedId);
		if (!(data == null))
		{
			int grow1ObjId = GetGrow1ObjId(data);
			if (grow1ObjId > 0 && (!m_GridStates.TryGetValue(grid, out var value) || value.homeObjectId != grow1ObjId || value.entityId <= 0))
			{
				RefreshEntity(grid, cropRoot, grow1ObjId, playGrow: false, 0.092f);
			}
		}
	}

	public void PlayGrowToHarvestable(int2 grid, Transform cropRoot, Action<bool> onComplete = null)
	{
		if (m_SeedId == 0 || cropRoot == null)
		{
			onComplete?.Invoke(obj: true);
			return;
		}
		TDHomeSeeds data = TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetData((int)m_SeedId);
		if (data == null)
		{
			MJLog.LogError("[播种一笔画] 家园作物 seedId={0} 表不存在", m_SeedId, ELogModule.Playable);
			onComplete?.Invoke(obj: true);
			return;
		}
		int harvestableObjId = GetHarvestableObjId(data);
		if (harvestableObjId <= 0)
		{
			MJLog.LogError("[播种一笔画] 家园作物 seedId={0} 无可收获 objId", m_SeedId, ELogModule.Playable);
			onComplete?.Invoke(obj: true);
			return;
		}
		if (!m_GridStates.TryGetValue(grid, out var state))
		{
			state = GetOrCreateState(grid);
		}
		StopGrowTimer(state);
		PlayRipeEffect(grid, state, cropRoot);
		RefreshEntity(grid, cropRoot, harvestableObjId, playGrow: true, 0.092f, (EntityHandle handle) =>
		{
			if (IsCurrentGridState(grid, state))
			{
				if (handle == null || !handle.IsValid())
				{
					onComplete?.Invoke(obj: true);
				}
				else
				{
					float interval = ResolveGrowAnimDuration(handle, m_GrowToMatureFallbackSeconds);
					state.growCompleteTimerId = TimerMgr.instance.Once((float _) =>
					{
						if (IsCurrentGridState(grid, state))
						{
							state.growCompleteTimerId = -1;
							onComplete?.Invoke(obj: true);
						}
					}, interval);
				}
			}
		});
	}

	public void EnsureHarvestableState(int2 grid, Transform cropRoot)
	{
		if (m_SeedId == 0 || cropRoot == null)
		{
			return;
		}
		TDHomeSeeds data = TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetData((int)m_SeedId);
		if (!(data == null))
		{
			int harvestableObjId = GetHarvestableObjId(data);
			if (harvestableObjId > 0 && (!m_GridStates.TryGetValue(grid, out var value) || value.homeObjectId != harvestableObjId || value.entityId <= 0))
			{
				RefreshEntity(grid, cropRoot, harvestableObjId, playGrow: false, 0.092f);
			}
		}
	}

	private static int GetHarvestableObjId(TDHomeSeeds seedTable)
	{
		return seedTable.harvestParam;
	}

	private void PlayRipeEffect(int2 grid, GridCropState state, Transform cropRoot)
	{
		StopRipeEffect(state);
		int requestVersion = state.ripeEffectRequestVersion;
		LoadPriority priority = AssetLoadPriority.GetPriority("Home_Crops_Harvest_Close");
		PrefabManager.Instance.InstantiateAsync("Effect/Home/Plant/pre_home_crop_growup_01.prefab", EAssetOperationModule.Effect, (uint _, GameObject effectObj) =>
		{
			if (!(effectObj == null))
			{
				if (cropRoot == null || !IsCurrentGridState(grid, state) || state.ripeEffectRequestVersion != requestVersion)
				{
					RemoveRipeEffect(effectObj);
				}
				else
				{
					effectObj.transform.Reset();
					effectObj.SetActive(value: true);
					state.ripeEffectInstance = effectObj;
					state.ripeEffectTimerId = TimerMgr.instance.Once((float num) =>
					{
						if (IsCurrentGridState(grid, state) && state.ripeEffectRequestVersion == requestVersion)
						{
							state.ripeEffectTimerId = -1;
							if (state.ripeEffectInstance != null)
							{
								RemoveRipeEffect(state.ripeEffectInstance);
								state.ripeEffectInstance = null;
							}
						}
					}, 2f);
				}
			}
		}, cropRoot, priority);
	}

	private static void StopRipeEffect(GridCropState state)
	{
		if (state != null)
		{
			state.ripeEffectRequestVersion++;
			if (state.ripeEffectTimerId > 0)
			{
				TimerMgr.instance.Stop(state.ripeEffectTimerId);
				state.ripeEffectTimerId = -1;
			}
			if (state.ripeEffectInstance != null)
			{
				RemoveRipeEffect(state.ripeEffectInstance);
				state.ripeEffectInstance = null;
			}
		}
	}

	private static void RemoveRipeEffect(GameObject effectObj)
	{
		effectObj.SetActive(value: false);
		effectObj.transform.SetParent(null, worldPositionStays: true);
		UnityEngine.Object.Destroy(effectObj);
	}

	private bool IsCurrentGridState(int2 grid, GridCropState state)
	{
		if (m_GridStates.TryGetValue(grid, out var value))
		{
			return value == state;
		}
		return false;
	}

	private GridCropState GetOrCreateState(int2 grid)
	{
		if (!m_GridStates.TryGetValue(grid, out var value))
		{
			value = new GridCropState();
			m_GridStates.Add(grid, value);
		}
		return value;
	}

	private void RefreshEntity(int2 grid, Transform cropRoot, int homeObjectId, bool playGrow, float yOffset, Action<EntityHandle> onLoaded = null)
	{
		GridCropState state = GetOrCreateState(grid);
		if (state.homeObjectId == homeObjectId && state.entityId > 0)
		{
			if (playGrow && state.entityId > 0)
			{
				TryPlayGrowOnEntity(state.entityId, onLoaded);
			}
			else
			{
				onLoaded?.Invoke(EntityManager.GetEntity(state.entityId));
			}
			return;
		}
		state.homeObjectId = homeObjectId;
		state.oldEntityId = state.entityId;
		state.entityId = -1;
		state.requestVersion = m_RequestVersion;
		EntityManager.CreateHomeObjectEntity(homeObjectId, (int entityId) =>
		{
			state.entityId = entityId;
		}, (EntityHandle handle) =>
		{
			OnEntityCreated(grid, state, cropRoot, homeObjectId, playGrow, yOffset, handle, onLoaded);
		});
	}

	private void OnEntityCreated(int2 grid, GridCropState state, Transform cropRoot, int homeObjectId, bool playGrow, float yOffset, EntityHandle handle, Action<EntityHandle> onLoaded)
	{
		if (state.requestVersion != m_RequestVersion || !m_GridStates.TryGetValue(grid, out var value) || value != state || state.homeObjectId != homeObjectId || cropRoot == null || (handle != null && handle.IsValid() && handle.entity.data.entityId != state.entityId))
		{
			if (handle != null && handle.IsValid())
			{
				RemoveCropEntity(handle.entity.data.entityId);
			}
			return;
		}
		if (state.oldEntityId > 0)
		{
			RemoveCropEntity(state.oldEntityId);
			state.oldEntityId = -1;
		}
		if (handle == null || !handle.IsValid())
		{
			MJLog.LogError("[播种一笔画] 家园作物实体创建失败 grid=({0},{1}) objId={2}", grid.x, grid.y, homeObjectId, ELogModule.Playable);
			onLoaded?.Invoke(null);
			return;
		}
		Transform rawTransform = handle.entity.transform.GetRawTransform();
		handle.entity.Transmit(ETransmitType.HideAllHud, null);
		rawTransform.SetParent(cropRoot);
		rawTransform.Reset();
		rawTransform.SetLocalPosition(0f, yOffset, 0f);
		ApplyRandomRotation(rawTransform, homeObjectId);
		if (playGrow)
		{
			handle.GetEntity<HomeObjectEntity>()?.GetAddComponent<HomeObjectEntityGpuSkinPlayerComponent>(handle)?.PlayGpuSkinAnimation("Grow");
		}
		onLoaded?.Invoke(handle);
	}

	private static void TryPlayGrowOnEntity(int entityId, Action<EntityHandle> onLoaded)
	{
		EntityHandle entity = EntityManager.GetEntity(entityId);
		if (entity == null || !entity.IsValid())
		{
			onLoaded?.Invoke(null);
			return;
		}
		entity.GetEntity<HomeObjectEntity>()?.GetAddComponent<HomeObjectEntityGpuSkinPlayerComponent>(entity)?.PlayGpuSkinAnimation("Grow");
		onLoaded?.Invoke(entity);
	}

	private static float ResolveGrowAnimDuration(EntityHandle handle, float fallbackSeconds)
	{
		if (handle == null || !handle.IsValid())
		{
			return fallbackSeconds;
		}
		GPUSkinInstancingPreview[] componentsInChildren = handle.entity.transform.GetRawTransform().GetComponentsInChildren<GPUSkinInstancingPreview>();
		if (componentsInChildren == null || componentsInChildren.Length == 0)
		{
			return fallbackSeconds;
		}
		foreach (GPUSkinInstancingPreview gPUSkinInstancingPreview in componentsInChildren)
		{
			if (gPUSkinInstancingPreview == null || !gPUSkinInstancingPreview.HasAnimation("Grow"))
			{
				continue;
			}
			for (int j = 0; j < gPUSkinInstancingPreview.AnimCount; j++)
			{
				gPUSkinInstancingPreview.GetAnimInfo(j, out var animName, out var _, out var animTimeLength);
				if (animName == "Grow")
				{
					if (!(animTimeLength > 0f))
					{
						return fallbackSeconds;
					}
					return animTimeLength;
				}
			}
		}
		return fallbackSeconds;
	}

	private static int GetGrow1ObjId(TDHomeSeeds seedTable)
	{
		List<int> growObjId = new List<int>();
		List<int> growTime = new List<int>();
		seedTable.OnGetGrowData(ref growObjId, ref growTime);
		if (growObjId.Count > 0)
		{
			return growObjId.get_Item(0);
		}
		return seedTable.OnGetGrow2ObjId();
	}

	private void ApplyRandomRotation(Transform cropTran, int homeObjectId)
	{
		TDHomeSeeds data = TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetData((int)m_SeedId);
		if (data == null || data.cropType == 3)
		{
			return;
		}
		GPUSkinInstancingPreview[] componentsInChildren = cropTran.GetComponentsInChildren<GPUSkinInstancingPreview>();
		if (componentsInChildren == null)
		{
			return;
		}
		GPUSkinInstancingPreview[] array = componentsInChildren;
		foreach (GPUSkinInstancingPreview gPUSkinInstancingPreview in array)
		{
			if (gPUSkinInstancingPreview == null)
			{
				continue;
			}
			Transform transform = gPUSkinInstancingPreview.transform;
			int num = RandomUtility.Range(0, 4);
			Vector3 euler = new Vector3(0f, (float)num * 90f, 0f);
			transform.localRotation = Quaternion.Euler(euler);
			if (transform.parent != null && transform.parent.childCount > 1)
			{
				Transform child = transform.parent.GetChild(1);
				if ((bool)child)
				{
					child.localRotation = Quaternion.Euler(euler);
				}
			}
		}
	}

	private static void StopGrowTimer(GridCropState state)
	{
		if (state != null && state.growCompleteTimerId > 0)
		{
			TimerMgr.instance.Stop(state.growCompleteTimerId);
			state.growCompleteTimerId = -1;
		}
	}

	private static void RemoveEntity(GridCropState state)
	{
		if (state != null)
		{
			if (state.entityId > 0)
			{
				RemoveCropEntity(state.entityId);
				state.entityId = -1;
			}
			if (state.oldEntityId > 0)
			{
				RemoveCropEntity(state.oldEntityId);
				state.oldEntityId = -1;
			}
			state.homeObjectId = -1;
		}
	}

	private static void RemoveCropEntity(int entityId)
	{
		EntityHandle entity = EntityManager.GetEntity(entityId);
		if (entity != null && entity.IsValid())
		{
			Transform rawTransform = entity.entity.transform.GetRawTransform();
			if (rawTransform != null)
			{
				rawTransform.gameObject.SetActive(value: false);
				rawTransform.SetParent(null, worldPositionStays: true);
			}
		}
		EntityManager.RemoveEntityWithEntityId(entityId);
	}
}
