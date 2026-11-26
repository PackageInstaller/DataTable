using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using AzurEngine.Streaming.Utils;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.BigWorld;
using ProximaWebSocketSharp;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Modules.Azur;

public class AOIItemEntityItem : AOIItemBase, IAOICreateEntity, ILoadPriorityAccessor, IExcludeDataAccessor, IWorldInstanceCreatedCallback
{
	private const float FADE_TIME = 0.25f;

	private IWorldInstanceCreatedCallback m_DefaultCallback;

	private IWorldInstanceAOICallbacks m_AOICallbacks;

	private WorldItemServerInstanceComponent m_ServerInstance;

	private bool m_EntityCreated;

	private bool m_WorldEntityCreated;

	private FadeClipComponent m_FadeClip;

	private bool m_Fading;

	private int m_TimerId;

	private bool m_IsAlways;

	private float m_BeCulledRenderDistance = -1f;

	private bool m_IsLACollectItem;

	private bool m_IsFlyingShow;

	private bool m_AlreadyFadeIn;

	private bool m_FadeInStarted;

	private Vector3 m_CachePosition;

	protected int m_FlyShowRange;

	public EAOIExcludeType excludeType
	{
		get
		{
			if (m_AOIBaseInfo.createSource != EAOIItemCreateSource.Playable)
			{
				return EAOIExcludeType.None;
			}
			return EAOIExcludeType.Playable;
		}
	}

	public int excludeId
	{
		get
		{
			if (m_AOIBaseInfo.createSource != EAOIItemCreateSource.Playable)
			{
				return 0;
			}
			return m_AOIBaseInfo.createSourceExpandData;
		}
	}

	public LoadPriority loadPriority { get; private set; }

	public IDynamicLoadPriorityProvider dynamicLoadPriorityProvider { get; private set; }

	public bool IsLACollectiItem()
	{
		return m_IsLACollectItem;
	}

	public bool IsFlyingShow()
	{
		return m_IsFlyingShow;
	}

	public int GetFlyShowRange()
	{
		return m_FlyShowRange;
	}

	public override bool IsAlwaysShow()
	{
		if (!base.IsAlwaysShow())
		{
			return m_IsAlways;
		}
		return true;
	}

	public EWorldObjectType GetObjType()
	{
		return m_UserData.objectType;
	}

	public override void OnReset()
	{
		if (m_ServerInstance != null)
		{
			m_ServerInstance.InstanceStateChanged -= OnServerInstanceChanged;
			m_ServerInstance.ReleaseServerInstance();
			m_ServerInstance = null;
			DestroyWorldEntity();
		}
		base.OnReset();
		m_UserData = default;
		m_EntityID = 0;
		m_DefaultCallback = null;
		RemoveFadeUpdate();
		m_EntityCreated = false;
		m_AlreadyFadeIn = false;
		m_FadeInStarted = false;
		m_AOICallbacks = null;
		loadPriority = LoadPriority.Low;
		dynamicLoadPriorityProvider = null;
		m_IsAlways = false;
		m_BeCulledRenderDistance = -1f;
		m_IsFlyingShow = false;
		m_IsLACollectItem = false;
		m_FlyShowRange = 0;
	}

	protected override void OnInit()
	{
		base.OnInit();
		m_DefaultCallback = m_UserData.callback;
		m_UserData.callback = this;
		m_AOICallbacks = m_UserData.aoiCallbacks;
		WorldItemServerInstanceComponent worldItemServerInstanceComponent = (m_AOICallbacks as global::Azur.Gameplay.Units.World.WorldItem)?.ServerInstance;
		if (worldItemServerInstanceComponent != null && worldItemServerInstanceComponent.RequiresServerConfirmation)
		{
			m_ServerInstance = worldItemServerInstanceComponent;
			m_ServerInstance.InstanceStateChanged += OnServerInstanceChanged;
		}
		loadPriority = m_UserData.loadPriority;
		dynamicLoadPriorityProvider = m_UserData.dynamicLoadPriorityProvider;
		m_IsAlways = TDWorldmapTable.GetData(m_UserData.guid, AzurWorld.Instance.CurWorldId).AlwaysShow;
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(m_UserData.spawnerId);
		if (!(null != data))
		{
			return;
		}
		if (data.objectType == 80 || m_UserData.spawnerId == 27103)
		{
			SetIgnoreRangeCheck(ignore: true, immediateCreate: false);
		}
		if (data.expandParams.TryGetValue("isFollowrBrgAoiDistance", out var value) && !value.IsNullOrEmpty())
		{
			m_BeCulledRenderDistance = LoaderConfigs.AoiFadeDist;
		}
		if (data.expandParams.TryGetValue("IsPcFlyVisible", out var value2))
		{
			if (!string.IsNullOrEmpty(value2) && int.TryParse(value2, out var result))
			{
				m_IsFlyingShow = true;
				m_FlyShowRange = result;
			}
			else
			{
				m_IsFlyingShow = false;
				m_FlyShowRange = 0;
			}
		}
		TDWorldItem data2 = TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetData(data.resourceId);
		if (null != data2)
		{
			m_IsLACollectItem = TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetData(data2.overwriteId).aoiType == 1f;
		}
	}

	protected override void OnItemInRange()
	{
		m_ServerInstance?.RequestServerInstance();
		bool flag = m_EntityID > 0;
		if (!TryCreateWorldEntity())
		{
			return;
		}
		if (flag && m_WorldEntityCreated)
		{
			if (m_AOIBaseInfo.isAlways)
			{
				OnFadeComplete(EFadeMode.FadeIn);
			}
			else
			{
				StartFadeIn();
			}
		}
		TrySetWorldInteractComponentActive(GetEntityHandle(), active: true);
	}

	private bool TryCreateWorldEntity()
	{
		if (m_EntityID > 0)
		{
			return true;
		}
		if (m_ServerInstance != null)
		{
			if (!m_ServerInstance.EnsureServerInstance(out var entityUuid))
			{
				return false;
			}
			m_UserData.entityUUID = entityUuid;
			m_UserData.serverConfirmedEntity = true;
			if (m_EntityID > 0)
			{
				return true;
			}
		}
		m_UserData.aoiId = m_sID;
		m_EntityCreated = true;
		LoadPriority finalLoadPriority = ((ILoadPriorityAccessor)this).GetFinalLoadPriority(-1f);
		m_EntityID = AOIHelper.CreateWorldEntity(m_UserData, finalLoadPriority);
		WorldAOIMgr.ChangeCount(add: true, this);
		return true;
	}

	protected override void OnDistUpdateChange()
	{
		RefreshEntityDist();
	}

	public override void RefreshPos()
	{
		EntityHandle entityHandle = GetEntityHandle();
		if (entityHandle != null && entityHandle.IsValid() && entityHandle.entity.data.entityId == m_EntityID)
		{
			Vector3 position = entityHandle.entity.transform.position;
			if (position != m_CachePosition)
			{
				SetPos(position, internalUpdate: true);
				m_CachePosition = position;
			}
		}
	}

	private void RefreshEntityDist()
	{
		Entity entity = GetEntityHandle()?.entity;
		if (entity != null)
		{
			entity.AOIDist2D = m_Dist2D;
			entity.AOIDist3D = m_Dist3D;
			entity.AOICamDist2D = m_CamDist2D;
			entity.AOICamDist3D = m_CamDist3D;
			entity.AOIEffectDist2D = m_EffectDist2D;
		}
	}

	protected override void OnDistChange()
	{
		(GetEntityHandle()?.entity as WorldItemEntity)?.UpdateWorldItemEntityDis();
		if (m_BeCulledRenderDistance > 0f && m_CamDist3D > m_BeCulledRenderDistance)
		{
			m_FadeClip?.FastSetFadeEnable(enable: false);
		}
		else if (m_BeCulledRenderDistance > 0f && m_CamDist3D <= m_BeCulledRenderDistance)
		{
			m_FadeClip?.FastSetFadeEnable(enable: true);
		}
	}

	public override bool NeedUpdateInMainThread()
	{
		return true;
	}

	private void OnWorldItemEntityCreated(IWorldInstance worldInstance)
	{
		WorldEntity worldEntity = worldInstance as WorldEntity;
		_ = m_EntityCreated;
		m_EntityID = worldEntity.data.entityId;
		m_WorldEntityCreated = true;
		AzurWorld.InteractMgr.TryAddModelTipsAction(GetEntityHandle());
		worldEntity.RefreshAOILevel(m_AOILevel);
		if (worldEntity is WorldItemEntity worldItemEntity)
		{
			worldItemEntity.CloseWorldItemEntityUpdate();
		}
		if (m_AOIBaseInfo.isAlways)
		{
			worldEntity.SetVisible(visible: true);
			OnFadeComplete(EFadeMode.FadeIn);
		}
		else
		{
			m_FadeClip = worldEntity.transform.gameObject.GetOrAddComponent<FadeClipComponent>();
			m_FadeClip.InitFadeComponent(OnFadeComplete, 0.25f, worldEntity.model);
			StartFadeIn();
			worldEntity.SetVisible(visible: true);
		}
		RefreshEffectDist();
		m_DefaultCallback?.OnWorldInstanceCreated(worldEntity);
	}

	protected override void OnVisibleAOILevelChange(EAOILevel level)
	{
		base.OnVisibleAOILevelChange(level);
		EntityHandle entity = AOIHelper.GetEntity(m_EntityID);
		if (m_WorldEntityCreated && entity != null && entity.IsValid())
		{
			entity.GetEntity<WorldEntity>().RefreshAOILevel(level);
		}
		m_AOICallbacks?.OnAOILevelChange(level);
	}

	void IWorldInstanceCreatedCallback.OnWorldInstanceCreated(IWorldInstance worldInstance)
	{
		OnWorldItemEntityCreated(worldInstance);
	}

	private void FadeUpdate(float f)
	{
		if (m_Fading)
		{
			m_FadeClip.OnUpdate(0.05f);
		}
	}

	private void StartFadeIn()
	{
		if (!m_AlreadyFadeIn && !m_FadeInStarted)
		{
			m_FadeInStarted = true;
			m_FadeClip.StartFade(EFadeMode.FadeIn);
			AddFadeUpdate();
		}
	}

	private void FadeOut()
	{
		m_FadeInStarted = false;
		if (m_FadeClip == null)
		{
			InternalGoOutOfRange(m_OutOfRangeReason);
			return;
		}
		m_AlreadyFadeIn = false;
		m_FadeClip.StartFade(EFadeMode.FadeOut);
		AddFadeUpdate();
	}

	protected override void OnFadeOutUpdate(float leftTimeToDestroy, bool isFirst)
	{
		if (m_ServerInstance == null && !m_IgnoreRangeCheck && isFirst)
		{
			FadeOut();
		}
	}

	protected override float DestroyDelayTime()
	{
		return 1.25f;
	}

	private void OnFadeComplete(EFadeMode fadeMode)
	{
		RemoveFadeUpdate();
		m_FadeInStarted = false;
		EntityHandle entity = AOIHelper.GetEntity(m_EntityID);
		if (entity.entity == null)
		{
			return;
		}
		_ = (WorldEntity)entity.entity;
		switch (fadeMode)
		{
		case EFadeMode.FadeIn:
			m_AlreadyFadeIn = true;
			break;
		case EFadeMode.FadeOut:
			if (m_OutOfRangeReason != EAOIOutOfRangeReason.None)
			{
				InternalGoOutOfRange(m_OutOfRangeReason);
			}
			break;
		}
	}

	protected override void OnItemOutOfRange(EAOIOutOfRangeReason destroyType)
	{
		if (m_ServerInstance != null)
		{
			m_ServerInstance.ReleaseServerInstance();
			return;
		}
		if (!m_WorldEntityCreated)
		{
			DestroyWorldEntity();
			return;
		}
		if ((uint)destroyType <= 3u)
		{
			DestroyWorldEntity();
		}
		EntityHandle entityHandle = GetEntityHandle();
		if (entityHandle != null)
		{
			TrySetWorldInteractComponentActive(entityHandle, active: false);
		}
	}

	private void DestroyWorldEntity()
	{
		RemoveFadeUpdate();
		m_AlreadyFadeIn = false;
		m_FadeInStarted = false;
		m_FadeClip = null;
		m_WorldEntityCreated = false;
		if (m_EntityID > 0)
		{
			TryRemoveWorldInteractComponent(GetEntityHandle());
			AOIHelper.RemoveEntityWithEntityId(m_EntityID);
			WorldAOIMgr.ChangeCount(add: false, this);
		}
		m_EntityCreated = false;
		m_EntityID = 0;
	}

	private void OnServerInstanceChanged()
	{
		if (m_ServerInstance != null)
		{
			if (!m_ServerInstance.HasServerInstance)
			{
				DestroyWorldEntity();
			}
			else if (IsInAOIRange())
			{
				TryCreateWorldEntity();
			}
		}
	}

	private void AddFadeUpdate()
	{
		m_Fading = true;
		TimerMgr.instance.Stop(m_TimerId);
		m_TimerId = TimerMgr.instance.Repeat(FadeUpdate, 0.05f);
	}

	private void RemoveFadeUpdate()
	{
		m_Fading = false;
		TimerMgr.instance.Stop(m_TimerId);
		m_TimerId = 0;
	}

	public EntityHandle GetEntityHandle()
	{
		return AOIHelper.GetEntity(m_EntityID);
	}
}
