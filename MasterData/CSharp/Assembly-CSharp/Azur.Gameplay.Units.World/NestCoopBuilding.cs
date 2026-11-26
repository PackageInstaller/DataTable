using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.CommonUnitState;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.Units.World;

public class NestCoopBuilding : WorldUnit
{
	private EntityHandle m_EntityHandle;

	private NestCoopSiteInfo m_CurNestCoopSiteInfo;

	private uint m_CurSiteId;

	private uint m_CurSiteLevelId;

	private NestCoopSiteStatus m_CurSiteStatus;

	private bool m_CurIsFirstLoad;

	private uint m_CurNestCoopBuildingInstanceId;

	private TDNestcoopSite m_CurSiteCfgData;

	private WorldItemController m_WorldItemController;

	private List<AudioSourceWrap> m_CurNestCoopBuildingAudioList = new List<AudioSourceWrap>();

	public uint CurSiteId => m_CurSiteId;

	private Vector3 CurNestCoopBuildingPos
	{
		get
		{
			if (m_EntityHandle == null || !m_EntityHandle.IsValid())
			{
				return Vector3.zero;
			}
			WorldItemEntity worldItemEntity = m_EntityHandle?.GetEntity<WorldItemEntity>();
			if (worldItemEntity == null || !worldItemEntity.IsValid())
			{
				return Vector3.zero;
			}
			return worldItemEntity.data.transform.position;
		}
	}

	public EntityHandle GetWorldEntity()
	{
		return m_EntityHandle;
	}

	protected override void OnWorldInstanceCreated(IWorldInstance worldInstance)
	{
		base.OnWorldInstanceCreated(worldInstance);
		if (worldInstance is WorldEntity worldEntity)
		{
			InitNestCoopBuildingInfo(worldEntity);
		}
	}

	private void InitNestCoopBuildingInfo(WorldEntity worldEntity)
	{
		ResetNestCoopBuildingData();
		m_EntityHandle = EntityManager.GetEntity(worldEntity.data.entityId);
		BindWorldItemUpdate(isReset: false);
		LoadNestCoopBuilding();
	}

	private void LoadNestCoopBuilding()
	{
		if (TDNestcoopSiteTable.TryGetDataByMapAreaID(WorldMapId, out m_CurSiteCfgData))
		{
			EventAdapter<ENestStoreEvent>.instance.Listen(ENestStoreEvent.RefreshNestCoopSiteData, OnRefreshNestCoopSiteData);
			NestCoopStore store = StoreManager.GetStore<NestCoopStore>();
			m_CurSiteId = (uint)m_CurSiteCfgData.id;
			if (!store.TryGetSiteDataById(m_CurSiteId, out m_CurNestCoopSiteInfo) || m_CurNestCoopSiteInfo == null)
			{
				m_CurSiteLevelId = 1u;
				m_CurSiteStatus = NestCoopSiteStatus.None;
				SetNestCoopSiteStatusNone(isFirstLoad: true);
			}
			else
			{
				RefreshNestCoopSiteDataState(isFirstLoad: true);
			}
		}
	}

	private void OnRefreshNestCoopSiteData(ENestStoreEvent id, VarList args)
	{
		StoreManager.GetStore<NestCoopStore>().TryGetSiteDataById(m_CurSiteId, out m_CurNestCoopSiteInfo);
		if ((m_CurNestCoopSiteInfo != null || m_CurSiteStatus != NestCoopSiteStatus.None) && (m_CurNestCoopSiteInfo == null || m_CurNestCoopSiteInfo.siteLevel != m_CurSiteLevelId || m_CurNestCoopSiteInfo.status != m_CurSiteStatus))
		{
			RefreshNestCoopSiteDataState(isFirstLoad: false);
		}
	}

	private void RefreshNestCoopSiteDataState(bool isFirstLoad)
	{
		if (m_CurNestCoopSiteInfo == null)
		{
			m_CurSiteStatus = NestCoopSiteStatus.None;
		}
		else
		{
			m_CurSiteLevelId = m_CurNestCoopSiteInfo.siteLevel;
			m_CurSiteStatus = m_CurNestCoopSiteInfo.status;
		}
		switch (m_CurSiteStatus)
		{
		case NestCoopSiteStatus.None:
			SetNestCoopSiteStatusNone(isFirstLoad);
			break;
		case NestCoopSiteStatus.Active:
			SetNestCoopSiteStatusActive(isFirstLoad);
			break;
		case NestCoopSiteStatus.Finished:
		case NestCoopSiteStatus.Runing:
			SetNestCoopSiteStatusFinished(isFirstLoad);
			break;
		}
	}

	private void SetNestCoopSiteStatusNone(bool isFirstLoad)
	{
		AzurWorld.InteractMgr.TrySetWorldInteractComponentActive(m_EntityHandle, active: false);
		if (m_CurSiteCfgData.isVisible == 0)
		{
			AzurWorld.visbleMgr.SetEntityVisible(show: false, m_EntityHandle.entity.data.entityId, EEntityHideSource.NestCoopBuilding);
		}
		RefreshNestCoopBuildingEffect(isFirstLoad);
	}

	private void SetNestCoopSiteStatusActive(bool isFirstLoad)
	{
		if (!AzurWorld.visbleMgr.IsEntityVisible(m_EntityHandle))
		{
			AzurWorld.visbleMgr.SetEntityVisible(show: true, m_EntityHandle.entity.data.entityId, EEntityHideSource.NestCoopBuilding);
		}
		AzurWorld.InteractMgr.TrySetWorldInteractComponentActive(m_EntityHandle, active: true);
		RefreshNestCoopBuildingEffect(isFirstLoad);
	}

	private void SetNestCoopSiteStatusFinished(bool isFirstLoad)
	{
		AzurWorld.InteractMgr.TrySetWorldInteractComponentActive(m_EntityHandle, active: false);
		RefreshNestCoopBuildingEffect(isFirstLoad);
	}

	private void RefreshNestCoopBuildingEffect(bool isFirstLoad)
	{
		if (!TDWorldmapTable.GetData(WorldMapId, AzurWorld.Instance.CurWorldId).expandParams.TryGetValue("NestCoopBuildingLevelToWorldItemIds", out var value))
		{
			return;
		}
		string[] array = value.Split(",");
		if (array.Length == 0)
		{
			return;
		}
		int curWorldItemId = int.Parse(array[0]);
		if (m_CurSiteStatus > NestCoopSiteStatus.None)
		{
			int starTier = TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetData((int)m_CurSiteLevelId).starTier;
			if (starTier > array.Length || starTier <= 0)
			{
				return;
			}
			curWorldItemId = int.Parse(array[starTier - 1]);
		}
		m_CurIsFirstLoad = isFirstLoad;
		RefreshNestCoopBuildingObj(curWorldItemId);
	}

	private void RefreshNestCoopBuildingObj(int curWorldItemId)
	{
		RemoveCurNestCoopBuildingObj();
		TDWorldItem data = TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetData(curWorldItemId);
		m_CurNestCoopBuildingInstanceId = PrefabManager.Instance.InstantiateAsync(data.resPath[0], EAssetOperationModule.NestCoop, OnInstantiateComplete, m_EntityHandle.entity.transform.GetRawTransform());
	}

	private void OnInstantiateComplete(uint instanceId, GameObject obj)
	{
		m_WorldItemController = obj.GetComponent<WorldItemController>();
		m_WorldItemController.Init();
		SetNestcoopBuildingTimelineState(m_CurSiteStatus);
	}

	private bool SetNestcoopBuildingTimelineState(NestCoopSiteStatus state)
	{
		if (m_WorldItemController == null)
		{
			return false;
		}
		GameObject gameObject = m_WorldItemController.gameObject;
		AddNestCoopBuildingAudio("Play_SFX_World_GPO_Nest_Entrance", gameObject);
		switch (state)
		{
		case NestCoopSiteStatus.None:
			AddNestCoopBuildingAudio("Set_Switch_GPO_Nest_Entrance_Close", gameObject);
			m_WorldItemController.SwitchState(ECommonUnitStateType.Init, immediately: true);
			break;
		case NestCoopSiteStatus.Active:
			AddNestCoopBuildingAudio("Set_Switch_GPO_Nest_Entrance_Open", gameObject);
			m_WorldItemController.SwitchState(ECommonUnitStateType.Init, immediately: true);
			m_WorldItemController.SwitchState(ECommonUnitStateType.Complete, immediately: false);
			break;
		case NestCoopSiteStatus.Finished:
		case NestCoopSiteStatus.Runing:
			AddNestCoopBuildingAudio("Set_Switch_GPO_Nest_Entrance_Close", gameObject);
			if (!m_CurIsFirstLoad)
			{
				m_WorldItemController.SwitchState(ECommonUnitStateType.Complete, immediately: true);
			}
			m_WorldItemController.SwitchState(ECommonUnitStateType.Init, immediately: false);
			break;
		}
		return true;
	}

	private void AddNestCoopBuildingAudio(string audioEventName, GameObject obj)
	{
		AudioSourceWrap item = AudioManager.Play(audioEventName, obj);
		m_CurNestCoopBuildingAudioList.Add(item);
	}

	protected override void OnDispose(VarList varlist = null)
	{
		base.OnDispose(varlist);
		ResetNestCoopBuildingData();
		EventAdapter<ENestStoreEvent>.instance.Cancel(ENestStoreEvent.RefreshNestCoopSiteData, OnRefreshNestCoopSiteData);
	}

	private void ResetNestCoopBuildingData()
	{
		AzurWorld.InteractMgr.TrySetWorldInteractComponentActive(m_EntityHandle, active: false);
		BindWorldItemUpdate(isReset: true);
		m_EntityHandle = null;
		m_CurNestCoopSiteInfo = null;
		m_CurSiteId = 0u;
		m_CurSiteLevelId = 0u;
		m_CurSiteStatus = NestCoopSiteStatus.None;
		m_CurIsFirstLoad = true;
		RemoveCurNestCoopBuildingObj();
		EventAdapter<ENestStoreEvent>.instance.Cancel(ENestStoreEvent.RefreshNestCoopSiteData, OnRefreshNestCoopSiteData);
	}

	private void ClearNestCoopBuildingAudio()
	{
		if (m_CurNestCoopBuildingAudioList.Count == 0)
		{
			return;
		}
		foreach (AudioSourceWrap curNestCoopBuildingAudio in m_CurNestCoopBuildingAudioList)
		{
			if (curNestCoopBuildingAudio.IsValid())
			{
				curNestCoopBuildingAudio.Stop();
			}
		}
		m_CurNestCoopBuildingAudioList.Clear();
	}

	private void RemoveCurNestCoopBuildingObj()
	{
		if (m_CurNestCoopBuildingInstanceId != 0)
		{
			ClearNestCoopBuildingAudio();
			m_WorldItemController?.Reset();
			m_WorldItemController = null;
			PrefabManager.Instance.RecycleByLoader(m_CurNestCoopBuildingInstanceId, destroyImmediate: true);
			m_CurNestCoopBuildingInstanceId = 0u;
		}
	}

	protected override void OnLogicActive()
	{
		base.OnLogicActive();
		if (!(m_WorldItemController == null))
		{
			SetNestcoopBuildingTimelineState(LogicActive ? m_CurSiteStatus : NestCoopSiteStatus.None);
		}
	}

	private void BindWorldItemUpdate(bool isReset)
	{
		WorldItemEntity worldItemEntity = m_EntityHandle?.GetEntity<WorldItemEntity>();
		worldItemEntity?.SetForceFilterUpdate(!isReset);
		worldItemEntity?.SetUpdatePriority(!isReset);
		worldItemEntity?.SetOnUpdateFrame(isReset ? null : new Action<float>(OnWorldItemEntityUpdate));
	}

	private void OnWorldItemEntityUpdate(float deltaTime)
	{
		if ((bool)m_WorldItemController)
		{
			m_WorldItemController.Tick(deltaTime);
		}
	}

	protected override void OnAOIItemGoOutOfRange(IAOIItem aoiItem)
	{
		base.OnAOIItemGoOutOfRange(aoiItem);
		ResetNestCoopBuildingData();
	}
}
