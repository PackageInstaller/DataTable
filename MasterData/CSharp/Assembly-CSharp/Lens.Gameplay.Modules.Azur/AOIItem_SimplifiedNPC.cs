using System;
using Azur.Gameplay.Log;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World;
using Cysharp.Text;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Modules.Azur;

public class AOIItem_SimplifiedNPC : AOIItemBase, IAOIPosChangeItem, ILoadPriorityAccessor, IWorldInstanceCreatedCallback
{
	private struct SimplifiedNPC2VATParam
	{
		public AOIItem_SimplifiedNPC AOIItem;
	}

	private struct NpcEntityReadyParam
	{
		public AOIItem_SimplifiedNPC AOIItem;

		public int EntityId;

		public void OnEntityReady()
		{
			if (AOIItem.m_NPCEntityHandle?.GetEntity<NpcEntity>()?.data.entityId == EntityId)
			{
				AOIItem.OnNpcEntityReady2Show();
			}
		}
	}

	private int m_WorldMapId;

	private bool m_IsInstanceCreated;

	private bool m_IsFadingOut;

	private const float C_FADE_OUT_DELAY = 1f;

	private ESimplifiedNpcState m_InstanceState;

	private EntityHandle m_NPCEntityHandle;

	private int m_VATInstanceId;

	private VATInstance m_VATInstance;

	private bool m_IsFirstCreating;

	private bool m_Switch2VATAfterEntityCreated;

	private bool m_IsSwitchingInstance;

	private ESimplifiedNpcState m_NextInstanceState;

	private IWorldInstanceCreatedCallback m_WorldNpcCallback;

	private IWorldInstanceAOICallbacks m_AOICallbacks;

	private Action m_OnEntityReady;

	private bool m_IsInstanceSwitchBlocked;

	private uint m_CountdownTimerId;

	private Action<SimplifiedNPC2VATParam> m_Countdown2VATCallback;

	private Vector3 m_CachePosition;

	private Quaternion m_CacheRotation;

	private int m_EntityDelayShownTimer;

	private bool m_WhenSwitching2VATOnSTPStateChangeListent;

	private Action<int> m_WhenSwitching2VATOnSTPStateChange;

	private const float C_VAT_READY_TIMEOUT = 5f;

	private Action m_OnVATVisualReady;

	private int m_VATReadyDelayTimer;

	private int m_VATAnimGroupCheckTimer;

	private int m_VATHandoffVersion;

	private bool m_WaitingVATAnimGroup;

	private bool m_VATAnimGroupLoadFailed;

	private bool m_VATHiddenForHandoff;

	public LoadPriority loadPriority { get; private set; }

	public IDynamicLoadPriorityProvider dynamicLoadPriorityProvider { get; private set; }

	void IWorldInstanceCreatedCallback.OnWorldInstanceCreated(IWorldInstance worldInstance)
	{
		OnWorldInstanceCreated(worldInstance);
	}

	protected override void OnInit()
	{
		m_WorldNpcCallback = m_UserData.callback;
		m_UserData.callback = this;
		m_UserData.aoiId = m_sID;
		m_WorldMapId = m_UserData.guid;
		loadPriority = m_UserData.loadPriority;
		dynamicLoadPriorityProvider = m_UserData.dynamicLoadPriorityProvider;
		m_AOICallbacks = m_UserData.aoiCallbacks;
		m_Countdown2VATCallback = ActuallySwitch2VATInstance;
		WorldNpcMgr.VATNpcLog(ZString.Format("新的简化NPC AOIItem初始化, 地图Id: {0}, WorldMapId: {1}", AzurWorld.Instance.CurWorldId, m_WorldMapId));
		m_CachePosition = m_UserData.pos;
		m_CacheRotation = m_UserData.rot;
	}

	public override void OnReset()
	{
		OnResetForNpcEntity();
		OnResetForVATInstance();
		RemoveWhenSwitching2VATOnSTPStateChangeListener();
		if (m_IsInstanceCreated)
		{
			TryRemoveInstance();
		}
		SetAOIPendingDestroyBlock(isBlocked: false);
		m_IsInstanceCreated = false;
		m_InstanceState = ESimplifiedNpcState.None;
		m_NPCEntityHandle = null;
		m_WorldNpcCallback = null;
		m_AOICallbacks = null;
		m_WorldMapId = 0;
		m_IsFadingOut = false;
		m_IsFirstCreating = false;
		m_Switch2VATAfterEntityCreated = false;
		m_IsSwitchingInstance = false;
		m_NextInstanceState = ESimplifiedNpcState.None;
		m_CachePosition = Vector3.negativeInfinity;
		m_CacheRotation = Quaternion.identity;
		m_WhenSwitching2VATOnSTPStateChange = null;
		m_WhenSwitching2VATOnSTPStateChangeListent = false;
		m_VATReadyDelayTimer = 0;
		loadPriority = LoadPriority.Low;
		dynamicLoadPriorityProvider = null;
		base.OnReset();
		m_IsInstanceSwitchBlocked = false;
	}

	protected override void OnFadeOutUpdate(float leftTimeToDestroy, bool isFirst)
	{
		if (!m_IsInstanceCreated || m_IgnoreRangeCheck)
		{
			return;
		}
		SetAOIPendingDestroyBlock(isBlocked: true);
		if (!AzurWorld.visbleMgr.IsWorldUnitVisible(m_UserData.worldUnitId))
		{
			InternalGoOutOfRange(m_OutOfRangeReason);
			return;
		}
		float num = Mathf.Min(1f, DestroyDelayTime());
		if (!m_IsFadingOut && leftTimeToDestroy <= DestroyDelayTime() - num)
		{
			float num2 = 0.5f;
			float duration = ((leftTimeToDestroy > num2) ? num2 : leftTimeToDestroy);
			StartFade(isShow: false, duration);
			m_IsFadingOut = true;
		}
		if (leftTimeToDestroy <= 0f)
		{
			InternalGoOutOfRange(m_OutOfRangeReason);
		}
	}

	protected override float DestroyDelayTime()
	{
		return AzurWorld.AOI.RangeGetter.GetEnemyInvisibleDist();
	}

	protected override bool NeedAppearCond()
	{
		return false;
	}

	protected override void OnItemInRange()
	{
		if (m_IsInstanceCreated)
		{
			RefreshCullingMode();
			ResetAlpha();
			SetAOIPendingDestroyBlock(isBlocked: false);
		}
		else
		{
			SetAOIPendingDestroyBlock(isBlocked: false);
			TryCreateInstance();
		}
	}

	protected override void OnItemOutOfRange(EAOIOutOfRangeReason destroyType)
	{
		TryRemoveInstance();
	}

	protected override void OnVisibleAOILevelChange(EAOILevel level)
	{
		if (m_InstanceState == ESimplifiedNpcState.Entity)
		{
			RefreshCullingMode();
		}
	}

	protected override void OnDistChange()
	{
		if (m_IsInstanceSwitchBlocked || m_InstanceState == ESimplifiedNpcState.None)
		{
			return;
		}
		if (IsInEntityDistance())
		{
			if (m_InstanceState != ESimplifiedNpcState.Entity)
			{
				Switch2Entity();
				return;
			}
			TryInterruptSwitching2VATInstance();
			if (m_IsSwitchingInstance && m_NextInstanceState == ESimplifiedNpcState.VAT && TryRemoveVATInstance())
			{
				InterruptNextState(ESimplifiedNpcState.Entity);
			}
		}
		else if (m_InstanceState != ESimplifiedNpcState.VAT)
		{
			Switch2VATInstance();
		}
	}

	private bool IsInEntityDistance()
	{
		float changeVATDis = AzurWorld.worldNpcMgr.ChangeVATDis;
		return m_Dist3D < changeVATDis;
	}

	protected override void OnDistUpdateChange()
	{
		if (m_VATInstanceId > 0 && AzurWorld.WorldInstanceMgr.TryGetWorldInstance<VATInstance>(m_VATInstanceId, out var instanceComp))
		{
			instanceComp.SetAOIDist(m_Dist3D, m_Dist2D);
		}
	}

	private void OnWorldInstanceCreated(IWorldInstance worldInstance)
	{
		if (worldInstance is NpcEntity npcEntity)
		{
			if (m_IsFirstCreating || (!m_IsInstanceSwitchBlocked && m_IsSwitchingInstance && m_NextInstanceState == ESimplifiedNpcState.Entity && (m_EntityID == 0 || npcEntity.data.entityId == m_EntityID)))
			{
				if (m_IsFirstCreating)
				{
					OnNpcEntityCreated(npcEntity);
				}
				else
				{
					OnSwitch2NpcEntity(npcEntity);
				}
			}
		}
		else if (worldInstance is VATInstance vATInstance)
		{
			if (vATInstance.worldInstanceId == m_VATInstanceId && (m_IsFirstCreating || (!m_IsInstanceSwitchBlocked && m_IsSwitchingInstance && m_NextInstanceState == ESimplifiedNpcState.VAT)))
			{
				if (m_IsFirstCreating)
				{
					OnVATInstanceCreated(vATInstance);
				}
				else
				{
					OnSwitch2VATInstance(vATInstance);
				}
			}
		}
		else
		{
			MJLog.LogError("简化NPC AOIItem, 创建出了怪东西, 不支持的Instance类型");
		}
	}

	private void TryCreateInstance()
	{
		m_IsFirstCreating = true;
		m_AOICallbacks?.OnPreWorldInstanceCreate();
		m_CachePosition = GetPos();
		if (IsInEntityDistance())
		{
			TryCreateEntity();
		}
		else
		{
			TryCreateVATInstance(isFirstCreation: true);
		}
		WorldAOIMgr.ChangeCount(add: true, this);
		m_IsInstanceCreated = true;
	}

	private void Switch2Entity()
	{
		if (m_IsSwitchingInstance)
		{
			if (m_NextInstanceState == ESimplifiedNpcState.VAT && TryRemoveVATInstance())
			{
				InterruptNextState(ESimplifiedNpcState.Entity);
			}
			if (!m_IsFirstCreating)
			{
				return;
			}
			if (m_Switch2VATAfterEntityCreated)
			{
				SetSwitch2VATAfterEntityCreated(value: false);
			}
		}
		WorldNpcMgr.VATNpcLog(ZString.Format("SimplifiedNPC: Switch2Entity: WorldMapId: {0}", m_WorldMapId));
		TryInterruptSwitching2VATInstance();
		TryCreateEntity();
	}

	private void Switch2VATInstance()
	{
		if (m_IsInstanceSwitchBlocked || m_VATInstanceId > 0)
		{
			return;
		}
		if (m_IsSwitchingInstance)
		{
			if (m_IsFirstCreating)
			{
				SetSwitch2VATAfterEntityCreated(value: true);
			}
		}
		else if (m_CountdownTimerId == 0)
		{
			SimplifiedNPC2VATParam param = new SimplifiedNPC2VATParam
			{
				AOIItem = this
			};
			m_CountdownTimerId = InvokeManager.Call(m_Countdown2VATCallback, param, 3000);
			WorldNpcMgr.VATNpcLog(ZString.Format("SimplifiedNPC: Switch2VATInstance: WorldMapId: {0}", m_WorldMapId));
		}
	}

	private void ActuallySwitch2VATInstance(SimplifiedNPC2VATParam param)
	{
		AOIItem_SimplifiedNPC aOIItem = param.AOIItem;
		if (aOIItem.m_IsInstanceSwitchBlocked || aOIItem.m_CountdownTimerId == 0)
		{
			return;
		}
		if (aOIItem.m_IsSwitchingInstance)
		{
			if (aOIItem.m_NextInstanceState == ESimplifiedNpcState.Entity)
			{
				TryRemoveEntity();
			}
		}
		else
		{
			AddWhenSwitching2VATOnSTPStateChangeListener();
			aOIItem.TryCreateVATInstance();
			m_CountdownTimerId = 0u;
		}
	}

	private void SetSwitch2VATAfterEntityCreated(bool value)
	{
		m_Switch2VATAfterEntityCreated = value;
	}

	private void CheckNeed2Switch2VATInstance()
	{
		if (m_Switch2VATAfterEntityCreated)
		{
			m_Switch2VATAfterEntityCreated = false;
			Switch2VATInstance();
		}
	}

	private void TryInterruptSwitching2VATInstance()
	{
		if (m_CountdownTimerId != 0)
		{
			InvokeManager.Cancel(m_CountdownTimerId);
			m_CountdownTimerId = 0u;
		}
	}

	private void TryRemoveInstance()
	{
		if (m_EntityID != 0)
		{
			TryRemoveEntity();
		}
		if (m_VATInstanceId != 0)
		{
			TryRemoveVATInstance();
		}
		if (m_CountdownTimerId != 0)
		{
			InvokeManager.Cancel(m_CountdownTimerId);
			m_CountdownTimerId = 0u;
		}
		m_IsFadingOut = false;
		SetAOIPendingDestroyBlock(isBlocked: false);
		m_WorldNpcCallback?.OnWorldInstanceCreated(null);
		m_IsInstanceCreated = false;
		m_InstanceState = ESimplifiedNpcState.None;
		WorldAOIMgr.ChangeCount(add: false, this);
	}

	private void SetNewState(ESimplifiedNpcState newState)
	{
		m_InstanceState = newState;
		m_NextInstanceState = ESimplifiedNpcState.None;
		m_IsSwitchingInstance = false;
	}

	private void SetNextState(ESimplifiedNpcState newState)
	{
		m_NextInstanceState = newState;
		m_IsSwitchingInstance = true;
	}

	private void InterruptNextState(ESimplifiedNpcState newState)
	{
		m_NextInstanceState = newState;
		m_IsSwitchingInstance = false;
	}

	private void OnNpcEntityCreated(NpcEntity npcEntity)
	{
		m_NPCEntityHandle = npcEntity.BindHandle;
		npcEntity.SetPosition(m_CachePosition);
		npcEntity.SetRotation(m_CacheRotation);
		RefreshCullingMode();
		m_WorldNpcCallback?.OnWorldInstanceCreated(npcEntity);
		m_IsFirstCreating = false;
		SetNewState(ESimplifiedNpcState.Entity);
		if (!m_UserData.noFadeIn)
		{
			StartFade(isShow: true);
		}
		WorldNpcMgr.VATNpcLog(ZString.Format("SimplifiedNPC: OnNpcEntityCreated: WorldMapId: {0}, EntityId: {1}", m_WorldMapId, m_EntityID));
		CheckNeed2Switch2VATInstance();
	}

	private void OnSwitch2NpcEntity(NpcEntity npcEntity)
	{
		m_NPCEntityHandle = npcEntity.BindHandle;
		BiologyAvatar biologyAvatar = npcEntity.model.Get<BiologyAvatar>();
		if (!biologyAvatar)
		{
			OnNpcEntityReady2Show();
			return;
		}
		AzurWorld.visbleMgr.SetEntityVisible(show: false, npcEntity.data.entityId, EEntityHideSource.NpcNotReady);
		NpcEntityReadyParam npcEntityReadyParam = new NpcEntityReadyParam
		{
			AOIItem = this,
			EntityId = npcEntity.data.entityId
		};
		m_OnEntityReady = ((NpcEntityReadyParam)npcEntityReadyParam).OnEntityReady;
		m_EntityDelayShownTimer = AzurWorld.Instance.worldTimer.Once(OnNpcEntityReady2ShowTemp, 5f);
		biologyAvatar.AddAllPartUpdateListener(m_OnEntityReady);
	}

	private void OnNpcEntityReady2ShowTemp(float dt)
	{
		m_EntityDelayShownTimer = 0;
		OnNpcEntityReady2Show();
	}

	private void OnNpcEntityReady2Show()
	{
		if (!m_IsInstanceSwitchBlocked && m_IsSwitchingInstance && m_NextInstanceState == ESimplifiedNpcState.Entity)
		{
			if (m_EntityDelayShownTimer != 0)
			{
				AzurWorld.Instance.worldTimer.Stop(m_EntityDelayShownTimer);
			}
			m_EntityDelayShownTimer = 0;
			NpcEntity npcEntity = m_NPCEntityHandle?.GetEntity<NpcEntity>();
			if (npcEntity != null)
			{
				npcEntity.model.Get<BiologyAvatar>()?.RemoveAllPartUpdateListener(m_OnEntityReady);
				AzurWorld.visbleMgr.SetEntityVisible(show: true, npcEntity.data.entityId, EEntityHideSource.NpcNotReady);
				CacheVATInstanceTransformInfo();
				npcEntity.SetPosition(m_CachePosition);
				npcEntity.SetRotation(m_CacheRotation);
				RefreshCullingMode();
				SetNewState(ESimplifiedNpcState.Entity);
				m_AOICallbacks?.OnVAT2Entity(m_NPCEntityHandle, m_VATInstance);
				TryRemoveVATInstance();
				WorldNpcMgr.VATNpcLog(ZString.Format("SimplifiedNPC: OnSwitch2NpcEntity: WorldMapId: {0}, EntityId: {1}", m_WorldMapId, m_EntityID));
			}
		}
	}

	private void CacheVATInstanceTransformInfo()
	{
		if ((bool)m_VATInstance)
		{
			m_CachePosition = m_VATInstance.transform.position;
			m_CacheRotation = m_VATInstance.transform.rotation;
		}
	}

	private void OnResetForNpcEntity()
	{
	}

	private void TryCreateEntity()
	{
		if (m_EntityID <= 0)
		{
			WorldNpcMgr.VATNpcLog(ZString.Format("SimplifiedNPC: TryCreateEntity: WorldMapId: {0}, EntityId: {1}", m_WorldMapId, m_EntityID));
			SetNextState(ESimplifiedNpcState.Entity);
			LoadPriority finalLoadPriority = ((ILoadPriorityAccessor)this).GetFinalLoadPriority(m_UserData.dynamic ? m_Dist2D : (-1f));
			int num = AOIHelper.CreateWorldEntity(m_UserData, finalLoadPriority);
			if (!m_IsSwitchingInstance && m_InstanceState != ESimplifiedNpcState.Entity)
			{
				EntityManager.RemoveEntityWithEntityId(num);
			}
			else
			{
				m_EntityID = num;
			}
		}
	}

	private void TryRemoveEntity()
	{
		if (m_EntityID != 0)
		{
			WorldNpcMgr.VATNpcLog(ZString.Format("SimplifiedNPC: TryRemoveEntity: WorldMapId: {0}, EntityId: {1}", m_WorldMapId, m_EntityID));
			if (m_EntityDelayShownTimer != 0)
			{
				AzurWorld.Instance.worldTimer.Stop(m_EntityDelayShownTimer);
			}
			m_EntityDelayShownTimer = 0;
			(m_NPCEntityHandle?.GetEntity<NpcEntity>()?.model.Get<BiologyAvatar>())?.RemoveAllPartUpdateListener(m_OnEntityReady);
			m_OnEntityReady = null;
			if (m_InstanceState == ESimplifiedNpcState.Entity)
			{
				m_IsFadingOut = false;
			}
			TryRemoveWorldInteractComponent(m_NPCEntityHandle);
			EntityManager.RemoveEntityWithEntityId(m_EntityID);
			m_EntityID = 0;
			m_NPCEntityHandle = null;
		}
	}

	private void RefreshCullingMode()
	{
		if (m_NPCEntityHandle != null)
		{
			PlayableAnimator playableAnimator = m_NPCEntityHandle.GetEntity<AliveEntity>()?.model?.Get<PlayableAnimator>();
			if ((bool)playableAnimator)
			{
				playableAnimator.cullingMode = ((!AOIHelper.IsNearByPlayer(m_AOILevel)) ? AnimatorCullingMode.CullCompletely : AnimatorCullingMode.AlwaysAnimate);
			}
		}
	}

	private void ResetAlpha()
	{
		if (m_IsFadingOut)
		{
			StartFade(isShow: true);
			m_IsFadingOut = false;
		}
	}

	private void StartFade(bool isShow, float duration = 0.5f)
	{
		if (TryGetWorldNpcUnit(out var npcUnit))
		{
			npcUnit.StartFade(duration, isShow, null);
		}
	}

	private void OnVATInstanceCreated(VATInstance vatInstance)
	{
		m_VATInstance = vatInstance;
		m_VATInstance.SetPosition(m_CachePosition);
		m_VATInstance.SetRotation(m_CacheRotation);
		m_WorldNpcCallback?.OnWorldInstanceCreated(m_VATInstance);
		m_IsFirstCreating = false;
		SetNewState(ESimplifiedNpcState.VAT);
		if (!m_UserData.noFadeIn)
		{
			StartFade(isShow: true);
		}
		WorldNpcMgr.VATNpcLog(ZString.Format("SimplifiedNPC: OnVATInstanceCreated: WorldMapId: {0}, VATInstanceId: {1}, atFrame: {2}", m_WorldMapId, m_VATInstanceId, Time.frameCount));
	}

	private void OnSwitch2VATInstance(VATInstance vatInstance)
	{
		m_VATInstance = vatInstance;
		m_VATHiddenForHandoff = true;
		AzurWorld.visbleMgr.SetWorldInstanceVisible(isVisible: false, m_VATInstanceId, EEntityHideSource.NpcHandoffPending);
		CacheEntityTransformInfo();
		m_VATInstance.SetPosition(m_CachePosition);
		m_VATInstance.SetRotation(m_CacheRotation);
		if (m_OnVATVisualReady == null)
		{
			m_OnVATVisualReady = OnVATVisualReady;
		}
		vatInstance.VisualReady += m_OnVATVisualReady;
		m_VATReadyDelayTimer = AzurWorld.Instance.worldTimer.Once(OnVATVisualReadyTimeout, 5f);
		QueueVATAnimGroupCheck();
	}

	private void OnVATVisualReady()
	{
		QueueVATAnimGroupCheck();
	}

	private void OnVATVisualReadyTimeout(float dt)
	{
		m_VATReadyDelayTimer = 0;
		AbortSwitch2VATInstance("等待VAT视觉或动画组超时");
	}

	private void QueueVATAnimGroupCheck()
	{
		if (m_VATAnimGroupCheckTimer == 0)
		{
			m_VATAnimGroupCheckTimer = AzurWorld.Instance.worldTimer.Once(OnVATAnimGroupCheck, 0f);
		}
	}

	private void OnVATAnimGroupCheck(float dt)
	{
		m_VATAnimGroupCheckTimer = 0;
		CompleteSwitch2VATInstance();
	}

	private void AbortSwitch2VATInstance(string reason)
	{
		TryRemoveVATInstance();
		InterruptNextState(ESimplifiedNpcState.Entity);
	}

	private void CompleteSwitch2VATInstance()
	{
		if (m_IsInstanceSwitchBlocked || m_InstanceState != ESimplifiedNpcState.Entity || !m_IsSwitchingInstance || m_NextInstanceState != ESimplifiedNpcState.VAT || m_VATInstanceId == 0 || !m_VATInstance || m_VATInstance.worldInstanceId != m_VATInstanceId)
		{
			ClearVATVisualReadyWait();
		}
		else if (m_VATAnimGroupLoadFailed)
		{
			AbortSwitch2VATInstance("动画组加载失败");
		}
		else
		{
			if (m_WaitingVATAnimGroup)
			{
				return;
			}
			if (!AzurWorld.worldNpcMgr.TryGetNPCCurrentSTPId(m_WorldMapId, out var stpId))
			{
				AbortSwitch2VATInstance("无法取得当前STP状态");
			}
			else if (!m_VATInstance.IsAnimGroupAssetLoaded(stpId))
			{
				m_WaitingVATAnimGroup = true;
				int handoffVersion = m_VATHandoffVersion;
				int instanceId = m_VATInstanceId;
				m_VATInstance.EnsureAnimGroupAsset(stpId, (bool success) =>
				{
					if (handoffVersion == m_VATHandoffVersion && instanceId == m_VATInstanceId)
					{
						m_WaitingVATAnimGroup = false;
						m_VATAnimGroupLoadFailed = !success;
						QueueVATAnimGroupCheck();
					}
				});
			}
			else if (m_VATInstance.IsVisualReady)
			{
				ClearVATVisualReadyWait();
				CacheEntityTransformInfo();
				m_VATInstance.SetPosition(m_CachePosition);
				m_VATInstance.SetRotation(m_CacheRotation);
				SetNewState(ESimplifiedNpcState.VAT);
				m_AOICallbacks?.OnEntity2VAT(m_NPCEntityHandle, m_VATInstance);
				RemoveWhenSwitching2VATOnSTPStateChangeListener();
				TryRemoveEntity();
				ShowVATAfterHandoff();
				WorldNpcMgr.VATNpcLog(ZString.Format("SimplifiedNPC: OnSwitch2VATInstance: WorldMapId: {0}, VATInstanceId: {1}", m_WorldMapId, m_VATInstanceId));
			}
		}
	}

	private void ClearVATVisualReadyWait()
	{
		m_VATHandoffVersion++;
		m_WaitingVATAnimGroup = false;
		m_VATAnimGroupLoadFailed = false;
		if (m_VATAnimGroupCheckTimer != 0)
		{
			AzurWorld.Instance.worldTimer.Stop(m_VATAnimGroupCheckTimer);
			m_VATAnimGroupCheckTimer = 0;
		}
		if (m_VATReadyDelayTimer != 0)
		{
			AzurWorld.Instance.worldTimer.Stop(m_VATReadyDelayTimer);
			m_VATReadyDelayTimer = 0;
		}
		if (m_OnVATVisualReady != null && (bool)m_VATInstance)
		{
			m_VATInstance.VisualReady -= m_OnVATVisualReady;
		}
	}

	private void CacheEntityTransformInfo()
	{
		if (m_NPCEntityHandle != null && m_NPCEntityHandle.IsValid())
		{
			m_CachePosition = m_NPCEntityHandle.entity.transform.position;
			m_CacheRotation = m_NPCEntityHandle.entity.transform.rotation;
		}
	}

	private void OnResetForVATInstance()
	{
		ClearVATVisualReadyWait();
	}

	private void ShowVATAfterHandoff()
	{
		if (m_VATHiddenForHandoff)
		{
			m_VATHiddenForHandoff = false;
			AzurWorld.visbleMgr.SetWorldInstanceVisible(isVisible: true, m_VATInstanceId, EEntityHideSource.NpcHandoffPending);
		}
	}

	private void TryCreateVATInstance(bool isFirstCreation = false)
	{
		if (m_VATInstanceId > 0)
		{
			return;
		}
		SetNextState(ESimplifiedNpcState.VAT);
		LoadPriority finalLoadPriority = ((ILoadPriorityAccessor)this).GetFinalLoadPriority(m_UserData.dynamic ? m_Dist2D : (-1f));
		if (AzurWorld.WorldInstanceMgr.TryCreateInstance<VATInstance>(m_UserData, out m_VATInstanceId, finalLoadPriority))
		{
			WorldNpcMgr.VATNpcLog(ZString.Format("SimplifiedNPC: TryCreateVATInstance: WorldMapId: {0}, VATInstanceId: {1}", m_WorldMapId, m_VATInstanceId));
			int stpId = 0;
			if (isFirstCreation && AzurWorld.worldNpcMgr.TryPreCheckNPCFirstSpecialIdleSTP(m_WorldMapId, m_CachePosition, out stpId) && stpId != 0)
			{
				AzurWorld.WorldInstanceMgr.AddVATNPCPostProcessing(m_VATInstanceId, stpId);
			}
			if (!isFirstCreation && AzurWorld.worldNpcMgr.TryGetNPCCurrentSTPId(m_WorldMapId, out stpId) && stpId != 0)
			{
				AzurWorld.WorldInstanceMgr.AddVATNPCPostProcessing(m_VATInstanceId, stpId);
			}
		}
		else
		{
			MJLog.LogError("TryCreateVATInstance Failed");
		}
	}

	private bool TryRemoveVATInstance()
	{
		if (m_VATInstanceId == 0)
		{
			return false;
		}
		WorldNpcMgr.VATNpcLog(ZString.Format("SimplifiedNPC: TryRemoveVATInstance: WorldMapId: {0}, VATInstanceId: {1}", m_WorldMapId, m_VATInstanceId));
		ClearVATVisualReadyWait();
		RemoveWhenSwitching2VATOnSTPStateChangeListener();
		ShowVATAfterHandoff();
		AzurWorld.WorldInstanceMgr.DestroyInstance(m_VATInstanceId);
		m_VATInstanceId = 0;
		m_VATInstance = null;
		return true;
	}

	private void WhenSwitching2VATOnSTPStateChange(int stpId)
	{
		AzurWorld.WorldInstanceMgr.AddVATNPCPostProcessing(m_VATInstanceId, stpId);
	}

	private void AddWhenSwitching2VATOnSTPStateChangeListener()
	{
		if (!m_WhenSwitching2VATOnSTPStateChangeListent && TryGetWorldNpcUnit(out var npcUnit))
		{
			if (m_WhenSwitching2VATOnSTPStateChange == null)
			{
				m_WhenSwitching2VATOnSTPStateChange = WhenSwitching2VATOnSTPStateChange;
			}
			npcUnit.AddOnSTPStateStartListener(m_WhenSwitching2VATOnSTPStateChange);
			m_WhenSwitching2VATOnSTPStateChangeListent = true;
		}
	}

	private void RemoveWhenSwitching2VATOnSTPStateChangeListener()
	{
		if (m_WhenSwitching2VATOnSTPStateChangeListent && TryGetWorldNpcUnit(out var npcUnit))
		{
			if (m_WhenSwitching2VATOnSTPStateChange == null)
			{
				m_WhenSwitching2VATOnSTPStateChange = WhenSwitching2VATOnSTPStateChange;
			}
			npcUnit.RemoveOnSTPStateStartListener(m_WhenSwitching2VATOnSTPStateChange);
			m_WhenSwitching2VATOnSTPStateChangeListent = false;
		}
	}

	public void SetSpawnRotation(Quaternion rotation)
	{
		m_UserData.rot = rotation;
		m_CacheRotation = rotation;
	}

	public override void RefreshPos()
	{
		switch (m_InstanceState)
		{
		case ESimplifiedNpcState.Entity:
			if (m_NPCEntityHandle != null && m_NPCEntityHandle.IsValid())
			{
				Vector3 position2 = m_NPCEntityHandle.entity.transform.position;
				Quaternion rotation2 = m_NPCEntityHandle.entity.transform.rotation;
				if (position2 != m_CachePosition)
				{
					SetPos(position2, internalUpdate: true);
					m_CachePosition = position2;
				}
				m_CacheRotation = rotation2;
			}
			break;
		case ESimplifiedNpcState.VAT:
			if ((bool)m_VATInstance)
			{
				Vector3 position = m_VATInstance.transform.position;
				Quaternion rotation = m_VATInstance.transform.rotation;
				if (position != m_CachePosition)
				{
					SetPos(position, internalUpdate: true);
					m_CachePosition = position;
				}
				m_CacheRotation = rotation;
			}
			break;
		default:
			MJLog.LogError("SimplifiedNpc Invalid InstanceState", ELogModule.WorldNpc);
			break;
		case ESimplifiedNpcState.None:
			break;
		}
	}

	public void SetInstanceSwitchBlock(bool isBlocked)
	{
		m_IsInstanceSwitchBlocked = isBlocked;
		if (!isBlocked)
		{
			return;
		}
		TryInterruptSwitching2VATInstance();
		if (m_IsSwitchingInstance && !m_IsFirstCreating)
		{
			ESimplifiedNpcState nextInstanceState = m_NextInstanceState;
			InterruptNextState(m_InstanceState);
			switch (nextInstanceState)
			{
			case ESimplifiedNpcState.Entity:
				TryRemoveEntity();
				break;
			case ESimplifiedNpcState.VAT:
				TryRemoveVATInstance();
				break;
			}
		}
	}

	private void SetAOIPendingDestroyBlock(bool isBlocked)
	{
		if (TryGetWorldNpcUnit(out var npcUnit))
		{
			if (isBlocked)
			{
				npcUnit.AddBlockSource(EVATNPCSwitchBlockSource.AOIPendingDestroy);
			}
			else
			{
				npcUnit.RemoveBlockSource(EVATNPCSwitchBlockSource.AOIPendingDestroy);
			}
		}
	}

	private bool TryGetWorldNpcUnit(out WorldNpc npcUnit)
	{
		npcUnit = AzurWorld.worldUnitMgr?.GetWorldUnit(m_UserData.worldUnitId) as WorldNpc;
		return npcUnit != null;
	}
}
