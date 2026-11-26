using System.Collections.Generic;
using Azur.Gameplay.Units.World;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Modules.Azur;

public class AOIItemNPC : AOIItemBase, IAOICreateEntity, IAOIPosChangeItem, ILoadPriorityAccessor, IExcludeDataAccessor, IWorldInstanceCreatedCallback
{
	private IWorldInstanceCreatedCallback m_DefaultCallback;

	private EntityHandle m_EntityHandle;

	private bool m_WorldEntityCreated;

	private Vector3 m_CachePosition;

	private bool m_HasSpawnRotationOverride;

	private int m_WorldMapId;

	private bool m_IsFadeOut;

	private const float C_FADE_OUT_DELAY = 1f;

	private int m_HostEntityId;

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

	public int HostEntityId => m_HostEntityId;

	public override void OnReset()
	{
		TryRemoveWorldInteractComponent(m_EntityHandle);
		AOIHelper.RemoveEntityWithEntityId(m_EntityID);
		WorldAOIMgr.ChangeCount(add: false, this);
		m_EntityID = 0;
		m_DefaultCallback = null;
		m_WorldMapId = 0;
		m_UserData = default;
		m_EntityHandle = null;
		m_CachePosition = WorldHelper.GetNaNVector3();
		m_HasSpawnRotationOverride = false;
		loadPriority = LoadPriority.Low;
		dynamicLoadPriorityProvider = null;
		m_IsFadeOut = false;
		base.OnReset();
	}

	protected override void OnInit()
	{
		base.OnInit();
		m_DefaultCallback = m_UserData.callback;
		m_UserData.callback = this;
		m_UserData.aoiId = m_sID;
		m_WorldMapId = m_UserData.guid;
		m_CachePosition = m_UserData.pos;
		loadPriority = m_UserData.loadPriority;
		dynamicLoadPriorityProvider = m_UserData.dynamicLoadPriorityProvider;
	}

	protected override float DestroyDelayTime()
	{
		return AzurWorld.AOI.RangeGetter.GetEnemyInvisibleDist();
	}

	protected override bool NeedAppearCond()
	{
		return false;
	}

	public override void RefreshPos()
	{
		if (m_EntityHandle != null && m_EntityHandle.IsValid() && m_EntityHandle.entity.data.entityId == m_EntityID)
		{
			Vector3 position = m_EntityHandle.entity.transform.position;
			if (position != m_CachePosition)
			{
				SetPos(position, internalUpdate: true);
			}
			m_CachePosition = position;
		}
	}

	protected override void OnDistChange()
	{
		RefreshEffectDist();
	}

	public override void RefreshOnDataChange()
	{
		ResetFailedCreateStateForRetry();
		base.RefreshOnDataChange();
	}

	protected override void OnItemInRange()
	{
		if (IsEntityCreated())
		{
			RefreshCullingMode();
			ResetAlpha();
		}
		else
		{
			TryCreate();
			TrySetWorldInteractComponentActive(m_EntityHandle, active: true);
		}
	}

	private void ResetAlpha()
	{
		if (m_EntityHandle == null || !m_EntityHandle.IsValid() || !m_IsFadeOut)
		{
			return;
		}
		using GraduallyFadeArgs graduallyFadeArgs = ClassManager.Get<GraduallyFadeArgs>();
		graduallyFadeArgs.visible = true;
		graduallyFadeArgs.duration = 0.5f;
		m_EntityHandle.entity.Transmit(ETransmitType.GraduallyFade, graduallyFadeArgs);
		m_IsFadeOut = false;
	}

	protected override void OnVisibleAOILevelChange(EAOILevel level)
	{
		base.OnVisibleAOILevelChange(level);
		RefreshCullingMode();
	}

	protected override void OnDistUpdateChange()
	{
		EntityHandle entityHandle = GetEntityHandle();
		if (entityHandle != null)
		{
			entityHandle.entity.AOIDist3D = m_Dist3D;
			entityHandle.entity.AOIDist2D = m_Dist2D;
		}
	}

	private void RefreshCullingMode()
	{
		if (m_EntityHandle != null && m_EntityHandle.IsValid())
		{
			PlayableAnimator playableAnimator = m_EntityHandle.GetEntity<WorldEntity>()?.model?.Get<PlayableAnimator>();
			if (playableAnimator != null)
			{
				playableAnimator.cullingMode = ((!AOIHelper.IsNearByPlayer(m_AOILevel)) ? AnimatorCullingMode.CullCompletely : AnimatorCullingMode.AlwaysAnimate);
			}
		}
	}

	public void SetSpawnRotation(Quaternion rotation)
	{
		m_UserData.rot = rotation;
		m_HasSpawnRotationOverride = true;
	}

	private void OnWorldNPCEntityCreated(IWorldInstance worldInstance)
	{
		if (!(worldInstance is WorldEntity worldEntity))
		{
			ResetCreateFailedEntity("callback null");
			m_DefaultCallback?.OnWorldInstanceCreated(null);
			return;
		}
		if (!m_CachePosition.IsNaN())
		{
			worldEntity.SetPosition(m_CachePosition);
		}
		if (m_HasSpawnRotationOverride)
		{
			worldEntity.SetRotation(m_UserData.rot);
		}
		m_EntityID = worldEntity.data.entityId;
		m_EntityHandle = worldEntity.BindHandle;
		if (!m_UserData.isTaskCreate && !m_UserData.noFadeIn)
		{
			GraduallyFadeArgs graduallyFadeArgs = ClassManager.Get<GraduallyFadeArgs>();
			graduallyFadeArgs.visible = true;
			graduallyFadeArgs.duration = 0.5f;
			worldEntity.Transmit(ETransmitType.GraduallyFade, graduallyFadeArgs);
			graduallyFadeArgs.Free();
		}
		else if (m_UserData.isTaskCreateAndFadeIn)
		{
			WorldHelper.FadeInEntity(worldEntity.BindHandle);
		}
		RefreshCullingMode();
		m_DefaultCallback?.OnWorldInstanceCreated(worldEntity);
		RefreshEffectDist();
	}

	void IWorldInstanceCreatedCallback.OnWorldInstanceCreated(IWorldInstance worldInstance)
	{
		OnWorldNPCEntityCreated(worldInstance);
	}

	protected override void OnItemOutOfRange(EAOIOutOfRangeReason destroyType)
	{
		RemoveEntity(m_EntityID);
		TrySetWorldInteractComponentActive(m_EntityHandle, active: false);
	}

	private void TryCreate()
	{
		if (!IsEntityCreated())
		{
			m_CachePosition = GetPos();
			LoadPriority finalLoadPriority = ((ILoadPriorityAccessor)this).GetFinalLoadPriority(m_UserData.dynamic ? m_Dist2D : (-1f));
			m_EntityID = AOIHelper.CreateWorldEntity(m_UserData, finalLoadPriority);
			WorldAOIMgr.ChangeCount(add: true, this);
		}
	}

	private void ResetFailedCreateStateForRetry()
	{
		if (m_OutOfRangeReason == EAOIOutOfRangeReason.Quality || m_OutOfRangeReason == EAOIOutOfRangeReason.Exclude || m_EntityID <= 0 || (m_EntityHandle != null && m_EntityHandle.IsValid()))
		{
			return;
		}
		EntityHandle entity = AOIHelper.GetEntity(m_EntityID);
		if (entity == null || !entity.IsValid())
		{
			PreloadComponent preloadComponent = EntityManager.GetPreloadComponent(m_EntityID);
			if (preloadComponent == null || preloadComponent.cancelPreload)
			{
				ResetCreateFailedEntity("entity missing");
			}
		}
	}

	private void ResetCreateFailedEntity(string reason)
	{
		if (m_EntityID <= 0)
		{
			ResetInRangeStateForRecreate();
			return;
		}
		int entityID = m_EntityID;
		TryRemoveWorldInteractComponent(m_EntityHandle);
		AOIHelper.RemoveEntityWithEntityId(entityID);
		WorldAOIMgr.ChangeCount(add: false, this);
		m_EntityID = 0;
		m_EntityHandle = null;
		m_IsFadeOut = false;
		ResetInRangeStateForRecreate();
	}

	protected override void OnFadeOutUpdate(float leftTimeToDestroy, bool isFirst)
	{
		if (m_IgnoreRangeCheck)
		{
			return;
		}
		int entityID = m_EntityID;
		if (entityID > 0 && !AzurWorld.visbleMgr.IsEntityVisible(entityID))
		{
			InternalGoOutOfRange(m_OutOfRangeReason);
			return;
		}
		NpcEntity npcEntity = m_EntityHandle?.GetEntity<NpcEntity>();
		if (npcEntity != null)
		{
			float num = Mathf.Min(1f, DestroyDelayTime());
			if (!m_IsFadeOut && leftTimeToDestroy <= DestroyDelayTime() - num)
			{
				float num2 = 0.5f;
				GraduallyFadeArgs graduallyFadeArgs = ClassManager.Get<GraduallyFadeArgs>();
				graduallyFadeArgs.visible = false;
				graduallyFadeArgs.duration = ((leftTimeToDestroy > num2) ? num2 : leftTimeToDestroy);
				npcEntity.Transmit(ETransmitType.GraduallyFade, graduallyFadeArgs);
				graduallyFadeArgs.Free();
				m_IsFadeOut = true;
			}
			if (leftTimeToDestroy <= 0f)
			{
				InternalGoOutOfRange(m_OutOfRangeReason);
			}
		}
	}

	private void RemoveEntity(int entityId)
	{
		m_IsFadeOut = false;
		TryRemoveWorldInteractComponent(m_EntityHandle);
		AOIHelper.RemoveEntityWithEntityId(entityId);
		WorldAOIMgr.ChangeCount(add: false, this);
		m_EntityID = 0;
	}

	public EntityHandle GetEntityHandle()
	{
		if (!IsEntityCreated())
		{
			return null;
		}
		return AOIHelper.GetEntity(m_EntityID);
	}

	public override bool IsEntityCreated()
	{
		return m_EntityID > 0;
	}

	public override bool NeedLoadedInLoading(List<int> worldMapWhiteList)
	{
		ulong worldUnitId = m_UserData.worldUnitId;
		if (AzurWorld.worldUnitMgr.GetWorldUnit(worldUnitId) is HomeDormRole)
		{
			return true;
		}
		return false;
	}
}
