using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.FunctionModuleForbid;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using UnityEngine.Pool;
using XLua;

namespace Azur.Gameplay.PlayerModule;

public class MountManager : BasePlay<EMountEvent>
{
	private int m_DelayDispatchTimerId;

	private int m_DelaySyncVehicleTimerId;

	private int m_LocalMountConfigId;

	private Action m_PendingRideCallback;

	private Action m_PendingLeaveCallback;

	private PlayableUnitAdapter m_LocalMountAdapter;

	private bool m_OwnsLocalMountAdapter;

	private const string MOUNT_RECOVER_MEDIA_PACK_01 = "pre_kibo_mount_recover_01";

	private const string MOUNT_RECOVER_MEDIA_PACK_02 = "pre_kibo_mount_recover_02";

	private const int MOUNT_SNACK_RECOVER_PENDING_MAX = 8;

	private readonly Queue<ulong> m_pendingSnackRecoverUids = new Queue<ulong>();

	private bool m_snackRecoverListenerRegistered;

	private bool m_IsReconnectToMountForbidScene;

	private LuaTable m_luaMountStore;

	private LuaFunction m_luaFunc_SyncVehicleData;

	private const int PetPropertyIdSpeed = 35;

	private const int MountSpeedHomeBuffId = 5026;

	private const int SatietyStatusLESS = 1;

	public int longPressFlyTimer;

	private MountStore m_MountStore => StoreManager.GetStore<MountStore>();

	private PlayerManager m_PlayerMgr => AzurWorld.playerMgr;

	internal bool IsLocalMount
	{
		get
		{
			if (m_LocalMountConfigId != 0)
			{
				return curRideState == EMountRideState.Riding;
			}
			return false;
		}
	}

	private EMountRideState curRideState => m_PlayerMgr.myPlayerData.mountData.rideState;

	protected override void OnCreate()
	{
		base.OnCreate();
		RegisterNetListener();
		RegisterMountSnackRecoverListener();
		RegistExtraStuff();
	}

	protected override void OnDispose()
	{
		ClearLocalMountStateOnDispose();
		UnregisterMountSnackRecoverListener();
		TimerMgr.instance.Stop(m_DelayDispatchTimerId);
		m_DelayDispatchTimerId = 0;
		TimerMgr.instance.Stop(m_DelaySyncVehicleTimerId);
		m_DelaySyncVehicleTimerId = 0;
		UnregistExtraStuff();
		base.OnDispose();
	}

	public void RideLocalMount(int mountConfigId, bool isForce = true, Action callback = null, WorldMapPlayerMountStatusType? mountState = null, EPetCreateType createType = EPetCreateType.None, PlayableUnitAdapter adapter = null)
	{
		if (mountConfigId != 0 && m_LocalMountConfigId == 0)
		{
			if (GetRideMountId() != 0L)
			{
				ForceLeaveMount();
			}
			m_OwnsLocalMountAdapter = adapter == null;
			if (m_OwnsLocalMountAdapter)
			{
				adapter = new PlayableUnitAdapter();
				adapter.Create(m_PlayerMgr.myPlayerId);
			}
			m_LocalMountAdapter = adapter;
			WorldMapPlayerMountStatusType mountState2 = mountState ?? ResolveLocalMountState(mountConfigId);
			m_PlayerMgr.myPlayerUnitAdapter.pause = true;
			adapter.SetOverrideMountData(mountConfigId, mountState2, createType);
			m_LocalMountConfigId = mountConfigId;
			m_PendingRideCallback = callback;
			if (curRideState == EMountRideState.Idle)
			{
				m_PlayerMgr.TriggerEvent(m_PlayerMgr.myPlayerId, EPlayerInternalEvent.ChangeRideState, VarList.Get() < 1);
			}
			adapter.SwitchToMountMainControl(OnLocalMountRidden, isForce);
		}
	}

	private static WorldMapPlayerMountStatusType ResolveLocalMountState(int mountConfigId)
	{
		MountUtil.MountConfig? mountConfigByConfigId = MountUtil.GetMountConfigByConfigId(mountConfigId);
		if (!mountConfigByConfigId.HasValue)
		{
			return WorldMapPlayerMountStatusType.WmpmstGround;
		}
		if (!MountUtil.IsMoveTypeInAir(mountConfigByConfigId.Value.defaultMoveTypeInAir))
		{
			return WorldMapPlayerMountStatusType.WmpmstGround;
		}
		return MountUtil.GetMoveTypeByMountStatus(mountConfigByConfigId.Value.defaultMoveTypeInAir);
	}

	public void LeaveLocalMount(Action callback = null, bool isForce = false)
	{
		if (m_LocalMountConfigId == 0)
		{
			callback?.Invoke();
			return;
		}
		m_PendingLeaveCallback = (Action)Delegate.Combine(m_PendingLeaveCallback, callback);
		if (curRideState != EMountRideState.WaitingLeave && curRideState != EMountRideState.LeaveAnim)
		{
			if (m_LocalMountAdapter == null || curRideState != EMountRideState.Riding)
			{
				ForceLeaveLocalMount();
				return;
			}
			m_PlayerMgr.TriggerEvent(m_PlayerMgr.myPlayerId, EPlayerInternalEvent.ChangeRideState, VarList.Get() < 4);
			m_LocalMountAdapter.SwitchOutMountMainControl(OnLocalMountSwitchedOut, isForce);
		}
	}

	private void ForceLeaveLocalMount()
	{
		if (m_LocalMountConfigId != 0)
		{
			if (m_PendingRideCallback != null)
			{
				m_PendingRideCallback = null;
			}
			if (curRideState == EMountRideState.Riding)
			{
				m_PlayerMgr.TriggerEvent(m_PlayerMgr.myPlayerId, EPlayerInternalEvent.LeaveMount, VarList.Get() < value: true);
			}
			m_LocalMountConfigId = 0;
			ResumeMyPlayerAdapter(isForce: true);
			m_PlayerMgr.Dispatch(EPlayerEvent.EPlayerMountStateChangeEvent, VarList.Get() < value: false);
			DispatchLocalMountChange(isRide: false);
			m_PendingLeaveCallback?.Invoke();
			m_PendingLeaveCallback = null;
			ReleaseLocalMountAdapter();
		}
	}

	private void OnLocalMountRidden()
	{
		if (m_LocalMountConfigId != 0)
		{
			if (curRideState != EMountRideState.Riding)
			{
				m_LocalMountConfigId = 0;
				ResumeMyPlayerAdapter(isForce: true);
				m_PendingRideCallback?.Invoke();
				m_PendingRideCallback = null;
				ReleaseLocalMountAdapter();
			}
			else
			{
				m_PlayerMgr.Dispatch(EPlayerEvent.EPlayerMountStateChangeEvent, VarList.Get() < value: true);
				DispatchLocalMountChange(isRide: true);
				m_PendingRideCallback?.Invoke();
				m_PendingRideCallback = null;
			}
		}
	}

	private void OnLocalMountSwitchedOut()
	{
		if (m_LocalMountConfigId != 0 && curRideState != EMountRideState.WaitingRide && curRideState != EMountRideState.RideAnim)
		{
			m_LocalMountConfigId = 0;
			ResumeMyPlayerAdapter(isForce: true);
			m_PlayerMgr.Dispatch(EPlayerEvent.EPlayerMountStateChangeEvent, VarList.Get() < value: false);
			DispatchLocalMountChange(isRide: false);
			m_PendingLeaveCallback?.Invoke();
			m_PendingLeaveCallback = null;
			ReleaseLocalMountAdapter();
		}
	}

	private void DispatchLocalMountChange(bool isRide)
	{
		VarList varList = VarList.Get();
		varList.AddBool(value: true);
		varList.AddULong((ulong)(isRide ? 1 : 0));
		varList.AddBool(value: true);
		varList.AddInt((int)(isRide ? m_PlayerMgr.myPlayerData.mountData.mountStatus : WorldMapPlayerMountStatusType.WmpmstDefault));
		Dispatch(EMountEvent.EMountChangeMount, varList);
	}

	private void ResumeMyPlayerAdapter(bool isForce)
	{
		PlayerUnitAdapter myPlayerUnitAdapter = m_PlayerMgr.myPlayerUnitAdapter;
		if (myPlayerUnitAdapter != null)
		{
			myPlayerUnitAdapter.pause = false;
			myPlayerUnitAdapter.ResumePlayerUnit(null, isForce);
		}
	}

	private void ReleaseLocalMountAdapter()
	{
		if (m_LocalMountAdapter != null)
		{
			if (m_OwnsLocalMountAdapter)
			{
				m_LocalMountAdapter.Dispose();
			}
			m_LocalMountAdapter = null;
			m_OwnsLocalMountAdapter = false;
		}
	}

	private void ClearLocalMountStateOnDispose()
	{
		m_LocalMountConfigId = 0;
		m_PendingRideCallback = null;
		m_PendingLeaveCallback = null;
		ReleaseLocalMountAdapter();
	}

	public bool CheckCanRideMount(long playerId, ulong mountId, bool inAir = false)
	{
		bool flag = LuaShitManager.GetTable("L_BattleDataManager").DoFunc<bool>("getIsCanMount");
		if (BattleManager.IsInBattle(m_PlayerMgr.myPlayerData.playerEntity) && !flag)
		{
			return false;
		}
		if (AzurWorld.FunctionModuleForbidMgr.CheckIsFunctionModuleForbid(EForbidModuleType.Mount, isRefuseReq: true))
		{
			return false;
		}
		if (!AzurWorld.PlayableUnitMgr.IsPlayableAllowMount())
		{
			return false;
		}
		if (MountUtil.CheckCanMountSwitchToStatus(mountId, WorldMapPlayerMountStatusType.WmpmstFly) || MountUtil.CheckCanMountSwitchToStatus(mountId, WorldMapPlayerMountStatusType.WmpmstHookfly))
		{
			if (AzurWorld.FunctionModuleForbidMgr.CheckIsFunctionModuleForbid(EForbidModuleType.MountFly, isRefuseReq: true))
			{
				return false;
			}
			if (!AzurWorld.PlayableUnitMgr.IsPlayableAllowFly())
			{
				return false;
			}
		}
		if (AzurWorld.playerMgr.myPlayerData.mainControlType == EPlayerMainControlType.KiBoTransform)
		{
			WorldAdapter.ShowFlyMsg("notice_transform_07", isWordsKey: true);
			return false;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null || !controllingEntity.IsValid())
		{
			return false;
		}
		AliveEntity entity = controllingEntity.GetEntity<AliveEntity>();
		if (!CheckSwimmingCanRide(mountId, controllingEntity, entity))
		{
			return false;
		}
		if (entity.state.IsObstacleCrossing())
		{
			return false;
		}
		if (entity is HeroEntity heroEntity && heroEntity.data.petEntity != null && heroEntity.data.petEntity.IsValid())
		{
			PetEntity entity2 = heroEntity.data.petEntity.GetEntity<PetEntity>();
			if (entity2.data.UUID == mountId && entity2.data.fluentBehaviorType == EFluentBehaviorType.PetUltimate)
			{
				WorldAdapter.ShowFlyMsg("notice_mount_notAvailable", isWordsKey: true);
				return false;
			}
		}
		if (!EntityManager.CheckCreateMount(mountId) || !m_PlayerMgr.myPlayerUnit.GetComponent<MountComponent>().CheckCanMount())
		{
			WorldAdapter.ShowFlyMsg("notice_mount_sprint_switch", isWordsKey: true);
			return false;
		}
		if (AzurWorld.playerMgr.myPlayerData.CheckMyPlayerIsMountCD())
		{
			WorldAdapter.ShowFlyMsg("notice_mount_touch_too_fast", isWordsKey: true);
			return false;
		}
		if (!entity.data.characterControlProperty.IsOnGround() && !entity.state.IsSwimming() && AzurWorld.mountMgr.GetRideMountId() == 0 && !entity.state.CanChangeMountInAir())
		{
			return false;
		}
		if (!MountUtil.CheckSpaceAreaCanMount(mountId, controllingEntity, inAir))
		{
			return false;
		}
		return true;
	}

	private bool CheckSwimmingCanRide(ulong mountId, EntityHandle mainControlEntity, AliveEntity mainControlAliveEntity)
	{
		if (mainControlAliveEntity.state.IsSwimming() || mainControlAliveEntity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.WaterSurface)
		{
			bool num = MountUtil.CheckCanMountSwitchToStatus(mountId, WorldMapPlayerMountStatusType.WmpmstWaterSurface) || MountUtil.CheckCanMountSwitchToStatus(mountId, WorldMapPlayerMountStatusType.WmpmstGlide);
			bool flag = MountUtil.CheckCanMountSwitchToStatus(mountId, WorldMapPlayerMountStatusType.WmpmstFly) || MountUtil.CheckCanMountSwitchToStatus(mountId, WorldMapPlayerMountStatusType.WmpmstHookfly);
			if (!num && (!flag || WorldHelper.IsInFlyForbidArea()))
			{
				WorldAdapter.ShowFlyMsg("notice_mount_in_water", isWordsKey: true);
				return false;
			}
		}
		else if (!MountUtil.IsMoveTypeInAir(mainControlAliveEntity.data.controlProperty.currentMoveType) && mainControlAliveEntity.data.characterControlProperty.IsOnGround() && !MountUtil.CheckWaterAreaCanMount(mountId, mainControlEntity))
		{
			WorldAdapter.ShowFlyMsg("notice_mount_notAvailable_inWater", isWordsKey: true);
			return false;
		}
		return true;
	}

	public bool CheckCanLeaveMount(long playerId)
	{
		bool flag = LuaShitManager.GetTable("L_BattleDataManager").DoFunc<bool>("getIsCanMount");
		if (BattleManager.IsInBattle(m_PlayerMgr.myPlayerData.playerEntity) && !flag)
		{
			return false;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null)
		{
			return false;
		}
		Fsm state = controllingEntity.GetEntity<AliveEntity>().state;
		if (state != null && state.GetCurrentStateType() == EFsmStateType.Swim)
		{
			WorldAdapter.ShowFlyMsg("notice_mount_in_water", isWordsKey: true);
			return false;
		}
		if (!EntityManager.CheckOutMount())
		{
			WorldAdapter.ShowFlyMsg("notice_mount_unable_dismount", isWordsKey: true);
			return false;
		}
		if (AzurWorld.playerMgr.myPlayerData.CheckMyPlayerIsMountCD())
		{
			WorldAdapter.ShowFlyMsg("notice_mount_touch_too_fast", isWordsKey: true);
			return false;
		}
		return true;
	}

	public bool CheckCanChangeMountStatus(WorldMapPlayerMountStatusType mountStatus)
	{
		if (AzurWorld.playerMgr.myPlayerData.mainControlType != EPlayerMainControlType.Mount)
		{
			return false;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null || !controllingEntity.IsValid())
		{
			return false;
		}
		if (mountStatus == WorldMapPlayerMountStatusType.WmpmstFly && !EntityManager.CheckCanOperateFly())
		{
			return false;
		}
		return true;
	}

	public void ForceLeaveMount()
	{
		if (m_LocalMountConfigId != 0)
		{
			ForceLeaveLocalMount();
			return;
		}
		ReqLeaveMount(isForce: true);
		(m_PlayerMgr?.myPlayerUnitAdapter)?.SwitchOutMountMainControl(null, isForce: true);
	}

	public void SkillLeaveMount()
	{
		ReqLeaveMount(isForce: true);
		m_PlayerMgr.myPlayerUnitAdapter.SwitchOutMountMainControl(null, isForce: true, castSkill: true);
	}

	public void HandleMountAfterSkillLeave()
	{
		m_PlayerMgr.myPlayerUnitAdapter.HandleMountAfterSkillLeave();
	}

	public float GetMountCurrentStamina(ulong rid)
	{
		if (rid == 0L)
		{
			return 0f;
		}
		return LuaShitManager.L_SatietyStore.DoFunc<ulong, float>("getPetSatiety", rid);
	}

	public float GetMountMaxSatiety(ulong rid)
	{
		if (rid == 0L)
		{
			return 0f;
		}
		return LuaShitManager.L_SatietyStore.DoFunc<ulong, float>("getPetMaxSatiety", rid);
	}

	public float GetCurrentMountCurrentSatiety()
	{
		ulong rideMountId = GetRideMountId();
		return GetMountCurrentStamina(rideMountId);
	}

	public float GetCurrentMountMaxSatiety()
	{
		ulong rideMountId = GetRideMountId();
		return GetMountMaxSatiety(rideMountId);
	}

	public EMountStaminaType GetCurrentMountStaminaType(float CurrerntStamina, float MaxStamina)
	{
		EMountStaminaType result = EMountStaminaType.Low;
		if (MaxStamina == 0f)
		{
			return result;
		}
		List<int> list = CollectionPool<List<int>, int>.Get();
		list.Clear();
		for (int i = 1; i <= 2; i++)
		{
			list.Add(i + 1);
		}
		List<int> list2 = CollectionPool<List<int>, int>.Get();
		list2.Clear();
		foreach (int item in list)
		{
			TDCommonPetSatiety data = TDBaseTable<TDCommonPetSatietyTable, TDCommonPetSatiety, int>.GetData(item);
			int num = 0;
			using (Dictionary<int, int>.Enumerator enumerator2 = data.satiety.GetEnumerator())
			{
				if (enumerator2.MoveNext())
				{
					num = enumerator2.Current.Key;
				}
			}
			list2.Add(num * (int)MaxStamina / 10000);
		}
		bool flag = false;
		for (int j = 0; j < list2.Count; j++)
		{
			if (CurrerntStamina <= (float)list2.get_Item(j))
			{
				result = (EMountStaminaType)j;
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			result = (EMountStaminaType)list.Count;
		}
		CollectionPool<List<int>, int>.Release(list);
		CollectionPool<List<int>, int>.Release(list2);
		return result;
	}

	public void TempDispatchRideMount(bool isForce = false)
	{
		Dispatch(EMountEvent.ECallPlayerUnitRideMount, VarList.Get() < isForce);
	}

	public void TempDispatchLeaveMount(bool isForce = false)
	{
		Dispatch(EMountEvent.ECallPlayerUnitLeaveMount, VarList.Get() < isForce);
	}

	public bool CheckLongPressSwitchFly()
	{
		if (longPressFlyTimer != 0)
		{
			return false;
		}
		if (!CheckCanSwitchFlyableMount(MountStore.EMountFastTakeType.LongPress))
		{
			return false;
		}
		return true;
	}

	public void SetLongPressFlyTimer()
	{
		if (longPressFlyTimer != 0)
		{
			return;
		}
		float interval = (float)BattleConfigManager.Data.LongPressInTheAirTriggerTimer / 1000f;
		longPressFlyTimer = TimerMgr.instance.Once((float deltaTime) =>
		{
			if (CheckCanSwitchFlyableMount(MountStore.EMountFastTakeType.LongPress))
			{
				SwitchNextFlyableMount();
			}
			longPressFlyTimer = 0;
		}, interval);
	}

	public void StopLongPressSwitchFlyTimer()
	{
		if (longPressFlyTimer != 0)
		{
			TimerMgr.instance.Stop(longPressFlyTimer);
			longPressFlyTimer = 0;
		}
	}

	public bool CheckCanSwitchFlyableMount(MountStore.EMountFastTakeType switchType)
	{
		if (StoreManager.GetStore<MountStore>().MountFastTakeType != switchType)
		{
			return false;
		}
		if (!(EntityManager.MainPlayer?.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity is AliveEntity aliveEntity) || aliveEntity.GetPlayer() == null)
		{
			return false;
		}
		if (aliveEntity.data.entityType == EEntityType.Mount && MountUtil.CheckMountCanFlyByConfigId(AzurWorld.mountMgr.GetRideMountConfigId()))
		{
			return false;
		}
		if (!NeedShowMount())
		{
			return false;
		}
		if (aliveEntity.data.characterControlProperty.IsGrounded())
		{
			return false;
		}
		if (!aliveEntity.state.CanChangeMountInAir())
		{
			return false;
		}
		return true;
	}

	public void SwitchNextFlyableMount()
	{
		if (!MountUtil.CheckSceneCanMount())
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_mount_unable_scene"));
		}
		else if (!AzurWorld.PlayableUnitMgr.IsAnyPlayableSpeedNodeRunning())
		{
			ulong nextFlyableMountID = GetNextFlyableMountID();
			if (nextFlyableMountID != 0)
			{
				AzurWorld.mountMgr.ReqRideMount(nextFlyableMountID, null, null, doRecord: false, inAir: true, EMountPreloadSlot.Fly);
			}
		}
	}

	public void RegisterMountSnackRecoverListener()
	{
		if (!m_snackRecoverListenerRegistered)
		{
			m_snackRecoverListenerRegistered = true;
			RegisterEvent(EMountEvent.EMountChangeMount, OnMountSyncedFlushSnackRecover);
			RegisterEvent(EMountEvent.EMountRideAniEnd, OnMountSyncedFlushSnackRecover);
		}
	}

	public void UnregisterMountSnackRecoverListener()
	{
		if (m_snackRecoverListenerRegistered)
		{
			m_snackRecoverListenerRegistered = false;
			UnregisterEvent(EMountEvent.EMountChangeMount, OnMountSyncedFlushSnackRecover);
			UnregisterEvent(EMountEvent.EMountRideAniEnd, OnMountSyncedFlushSnackRecover);
			m_pendingSnackRecoverUids.Clear();
		}
	}

	public void PlayMountSnackRecoverEffect(ulong mountUid)
	{
		if (mountUid != 0L)
		{
			if (IsMountSyncedForSnackRecover(mountUid))
			{
				DoPlayMountSnackRecoverEffect(mountUid);
			}
			else
			{
				EnqueuePendingSnackRecover(mountUid);
			}
		}
	}

	private bool IsMountSyncedForSnackRecover(ulong mountUid)
	{
		if (mountUid == 0L)
		{
			return false;
		}
		PlayerUnitMount mountData = AzurWorld.playerMgr.myPlayerData.mountData;
		if (mountData.mountGuid == 0L || mountData.mountGuid != mountUid)
		{
			return false;
		}
		EntityHandle mountEntity = mountData.GetMountEntity();
		if (mountEntity == null || !mountEntity.IsValid())
		{
			return false;
		}
		return true;
	}

	private void EnqueuePendingSnackRecover(ulong mountUid)
	{
		if (mountUid != 0L && !m_pendingSnackRecoverUids.Contains(mountUid))
		{
			while (m_pendingSnackRecoverUids.Count >= 8)
			{
				m_pendingSnackRecoverUids.Dequeue();
			}
			m_pendingSnackRecoverUids.Enqueue(mountUid);
		}
	}

	private void OnMountSyncedFlushSnackRecover(EMountEvent id, VarList args)
	{
		if (m_pendingSnackRecoverUids.Count == 0)
		{
			return;
		}
		int count = m_pendingSnackRecoverUids.Count;
		for (int i = 0; i < count; i++)
		{
			ulong num = m_pendingSnackRecoverUids.Dequeue();
			if (IsMountSyncedForSnackRecover(num))
			{
				DoPlayMountSnackRecoverEffect(num);
			}
			else
			{
				m_pendingSnackRecoverUids.Enqueue(num);
			}
		}
	}

	private void DoPlayMountSnackRecoverEffect(ulong mountUid)
	{
		if (mountUid == 0L)
		{
			return;
		}
		Lens.Gameplay.UI.PetData pet = StoreManager.GetStore<PetStore>().GetPet(mountUid);
		if (pet == null)
		{
			return;
		}
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(pet.configId);
		if (data == null || data.id == 0)
		{
			return;
		}
		string text = null;
		int bodyType = data.bodyType;
		if (bodyType >= 1 && bodyType <= 4)
		{
			text = "pre_kibo_mount_recover_01";
		}
		else if (bodyType == 5 || bodyType == 6)
		{
			text = "pre_kibo_mount_recover_02";
		}
		if (!string.IsNullOrEmpty(text))
		{
			EntityHandle mountEntity = AzurWorld.playerMgr.myPlayerData.mountData.GetMountEntity();
			if (mountEntity != null && mountEntity.IsValid())
			{
				MediaPackUtility.MediaPackPlay(text, mountEntity, 2f, EEffectBindType.Local, "HitPoint");
			}
		}
	}

	public void SetReconnectToMountForbidScene(bool value)
	{
		m_IsReconnectToMountForbidScene = value;
	}

	public void SetReconnectToMountForbidScene(int targetSceneId)
	{
		TDWorldCity data = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(targetSceneId);
		bool reconnectToMountForbidScene = data == null || data.mountAvailable == 0;
		SetReconnectToMountForbidScene(reconnectToMountForbidScene);
	}

	public void ReqSetMountRoulettePosData(ulong petId, uint pos, OnNetMsgCallback callback)
	{
		CSSetRoulettePos cSSetRoulettePos = ProtoFactory.Get<CSSetRoulettePos>();
		cSSetRoulettePos.guid = petId;
		cSSetRoulettePos.pos = pos;
		NetManager.SendMessage(CSProtoIDType.CSProtoPetSetRoulettePos, cSSetRoulettePos, callback);
	}

	public void ReqRemoveMountRoulettePosData(uint pos, OnNetMsgCallback callback)
	{
		CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
		cSUint.u32 = pos;
		NetManager.SendMessage(CSProtoIDType.CSProtoPetRemoveRoulettePos, cSUint, callback);
	}

	public void ReqSetVehicleRoulettePos(ulong guid, uint pos, OnNetMsgCallback callback)
	{
		CSSetVehicleRoulettePos cSSetVehicleRoulettePos = ProtoFactory.Get<CSSetVehicleRoulettePos>();
		cSSetVehicleRoulettePos.guid = guid;
		cSSetVehicleRoulettePos.pos = pos;
		NetManager.SendMessage(CSProtoIDType.CSProtoSetVehicleRoulettePos, cSSetVehicleRoulettePos, callback);
	}

	public void ReqRemoveVehicleRoulettePos(uint pos, OnNetMsgCallback callback)
	{
		CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
		cSUint.u32 = pos;
		NetManager.SendMessage(CSProtoIDType.CSProtoRemoveVehicleRoulettePos, cSUint, callback);
	}

	public void ReqChangeMountStatus(WorldMapPlayerMountStatusType status, OnNetMsgCallback callback = null)
	{
		SendMountStatus(status, isReport: false, callback);
	}

	public void ReqReportMountStatus(WorldMapPlayerMountStatusType status, OnNetMsgCallback callback = null)
	{
		SendMountStatus(status, isReport: true, callback);
	}

	private void SendMountStatus(WorldMapPlayerMountStatusType status, bool isReport, OnNetMsgCallback callback)
	{
		if (m_LocalMountConfigId != 0)
		{
			return;
		}
		EMountRideState rideState = m_PlayerMgr.myPlayerData.mountData.rideState;
		if (rideState != EMountRideState.WaitingLeave && rideState != EMountRideState.LeaveAnim && !m_IsReconnectToMountForbidScene)
		{
			ulong rideMountId = GetRideMountId();
			if (rideMountId != 0L && MountUtil.CheckCanMountSwitchToStatus(rideMountId, status) && (isReport || CheckCanChangeMountStatus(status)))
			{
				CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
				cSUint.u32 = (uint)status;
				NetManager.SendMessage(CSProtoIDType.CSProtoWorldMapPlayerMountStatus, cSUint, callback, !isReport);
			}
		}
	}

	public void ReqRideMount(ulong mountId, Action<int, object> failCallback = null, Action successCallback = null, bool doRecord = true, bool inAir = false, EMountPreloadSlot slot = EMountPreloadSlot.Default)
	{
		if (AzurWorld.MultiPlayerCityMgr.IsInMultiPlayerCity())
		{
			WorldAdapter.ShowFlyMsgChangeClear(TDWordsTable.GetValue("ui_multimaincity_ridetip"));
		}
		else if (mountId == 0L || GetIsRouletteEmpty())
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("ui_notice_mount_ride"));
		}
		else
		{
			if (mountId == m_PlayerMgr.myPlayerData.mapData.GetMountId() || !MountUtil.CheckMountSystemOpen() || !MountUtil.CheckSceneCanMount())
			{
				return;
			}
			m_PlayerMgr.myPlayerUnitAdapter.PreloadMount(mountId, (bool loaded) =>
			{
				if (loaded && !AzurWorld.MultiPlayerCityMgr.IsInMultiPlayerCity() && !AzurWorld.PetCatchManagerMgr.IsRealTimePetCatchActive && CheckCanRideMount(m_PlayerMgr.myPlayerId, mountId, inAir))
				{
					uint playerId = m_PlayerMgr.myPlayerId;
					m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.ChangeRideState, VarList.Get() < 1);
					m_PlayerMgr.ReqChangePlayerStatus(WorldMapPlayerStatusType.WmpstMount, mountId, (int errCode, object obj) =>
					{
						if (errCode == 0)
						{
							if (AzurWorld.MultiPlayerCityMgr.IsInMultiPlayerCity())
							{
								ForceLeaveMount();
							}
							else
							{
								successCallback?.Invoke();
								AzurWorld.playerMgr.Dispatch(EPlayerEvent.EPlayerMountStateChangeEvent, VarList.Get() < value: true);
							}
						}
						else
						{
							m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.ResetRideState);
							failCallback?.Invoke(errCode, obj);
						}
					}, doRecord);
				}
			}, slot);
		}
	}

	public void ReqRideMountFromUI(ulong mountId, Action<int, object> failCallback = null, Action successCallback = null, bool doRecord = true, bool inAir = false)
	{
		AliveEntity entity = EntityManager.ControllingEntity.GetEntity<AliveEntity>();
		bool flag = entity.state.IsSwimming() || entity.state.IsMountSwimming();
		bool flag2 = entity.data.characterControlProperty.IsOnGround();
		if (AzurWorld.mountMgr.GetRideMountId() == 0 && !flag2)
		{
			if (flag)
			{
				if (!MountUtil.CheckMountCanFly(mountId) && !MountUtil.CheckWaterAreaCanMount(mountId, EntityManager.ControllingEntity))
				{
					WorldAdapter.ShowFlyMsg("notice_mount_in_water", isWordsKey: true);
					return;
				}
			}
			else if (!MountUtil.CheckMountCanFly(mountId) || !MountUtil.CheckFlightInNoFlyState(mountId))
			{
				return;
			}
		}
		if (!flag && !flag2)
		{
			inAir = true;
		}
		ReqRideMount(mountId, failCallback, successCallback, doRecord, inAir);
	}

	public void ReqLeaveMount(bool isForce = false, OnNetMsgCallback callback = null)
	{
		if (!isForce && (!MountUtil.CheckSceneCanMount() || !CheckCanLeaveMount(m_PlayerMgr.myPlayerId)))
		{
			return;
		}
		uint playerId = m_PlayerMgr.myPlayerId;
		m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.ChangeRideState, VarList.Get() < 4);
		m_PlayerMgr.ReqChangePlayerStatus(WorldMapPlayerStatusType.WmpstNormal, 0uL, (int errCode, object obj) =>
		{
			if (errCode != 0)
			{
				m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.RollbackLeaveRideState);
			}
			callback?.Invoke(errCode, obj);
			if (errCode == 0)
			{
				AzurWorld.playerMgr.Dispatch(EPlayerEvent.EPlayerMountStateChangeEvent, VarList.Get() < value: false);
			}
		});
	}

	public void ReqMountAction(EMountSatietyType type)
	{
		CSWorldMapPlayerPlayerAction cSWorldMapPlayerPlayerAction = ProtoFactory.Get<CSWorldMapPlayerPlayerAction>();
		cSWorldMapPlayerPlayerAction.action = (uint)type;
		NetManager.SendMessage(CSProtoIDType.CSProtoWorldMapPlayerPlayerAction, cSWorldMapPlayerPlayerAction, null, isMask: false);
	}

	public void RegisterNetListener()
	{
		ListenNetMsg(CSProtoIDType.CSProtoRideMountInfo, OnSocket_CSProtoRideMountInfo);
		ListenNetMsg(CSProtoIDType.SCProtoVehicleDataSync, OnSocket_SyncVehicleData);
	}

	public void RegistExtraStuff()
	{
	}

	public void UnregistExtraStuff()
	{
		m_luaFunc_SyncVehicleData?.Dispose();
		m_luaFunc_SyncVehicleData = null;
	}

	public void OnSocket_CSProtoRideMountInfo(int protoId, object netInfo)
	{
		if (!(netInfo is PlayerMountInfo playerMountInfo))
		{
			return;
		}
		bool flag = playerMountInfo.rideId != m_MountStore.equipMountId;
		m_MountStore.equipMountId = playerMountInfo.rideId;
		if (flag)
		{
			Dispatch(EMountEvent.ESyncEquipMountId);
		}
		m_MountStore.SyncLastFlyableMountID(playerMountInfo.lastFlyRideId);
		m_MountStore.SyncRealMountID(playerMountInfo.lastRideId);
		EMountType mountTypeByGuid = AzurWorld.mountMgr.GetMountTypeByGuid(playerMountInfo.lastRideId);
		m_MountStore.SyncLastGroundMountType(mountTypeByGuid);
		EMountType mountTypeByGuid2 = AzurWorld.mountMgr.GetMountTypeByGuid(playerMountInfo.lastFlyRideId);
		m_MountStore.SyncLastFlyMountType(mountTypeByGuid2);
		if (playerMountInfo.mountSaddlerys != null)
		{
			uint[] mountSaddlerys = playerMountInfo.mountSaddlerys;
			foreach (uint id in mountSaddlerys)
			{
				m_MountStore.SyncMountSaddleData(id);
			}
			if (playerMountInfo.mountSaddlerys.Length != 0)
			{
				LuaShitManager.GetTable("L_MountStore").DoAction("call", "mountStore_syncMountSaddleData");
			}
		}
		if (playerMountInfo.pet2Ids == null || playerMountInfo.pet2Ids.Count <= 0)
		{
			return;
		}
		LuaTable table = LuaShitManager.GetTable("L_ReddotManager");
		bool flag2 = !AzurWorld.TaskMgr.IsFinishTask(106002);
		bool systemIsOpen = StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(101);
		foreach (Pet2Guids pet2Id in playerMountInfo.pet2Ids)
		{
			if (!flag2)
			{
				if (!systemIsOpen)
				{
					AzurWorld.FlymsgManager.EnqueueNoPlay("mountRidingUnlock_flyMsg", pet2Id.petGuids[0]);
				}
				else
				{
					AzurWorld.FlymsgManager.Enqueue("mountRidingUnlock_flyMsg", pet2Id.petGuids[0]);
				}
			}
			table.DoAction("markNew", "MountNew_%s", pet2Id.petId);
		}
		if (flag2)
		{
			m_MountStore.SetMountSaddleFlyPetGuid(playerMountInfo.pet2Ids);
		}
		DispatchEvent(EMountEvent.EUnlockMountRide);
		LuaShitManager.GetTable("L_MountStore").DoAction("call", "mountStore_mountReq");
	}

	public void SyncMountRouletteData(PetBagInfo data)
	{
		if (data == null)
		{
			return;
		}
		List<PetbaseInfo> pets = data.pets;
		bool flag = false;
		EMountType eMountType = EMountType.Kibo;
		Dictionary<uint, ulong> mountRouletteData = GetMountRouletteData(eMountType);
		if (pets != null)
		{
			foreach (PetbaseInfo item in pets)
			{
				ulong guid = item.guid;
				foreach (KeyValuePair<uint, ulong> item2 in mountRouletteData.ToList())
				{
					if (item2.Value == guid)
					{
						m_MountStore.SyncMountRouletteData(item2.Key, 0uL, eMountType);
						flag = true;
					}
				}
				if (item.roulettePos != 0)
				{
					m_MountStore.SyncMountRouletteData(item.roulettePos, guid, eMountType);
					flag = true;
				}
			}
		}
		if (data.guids != null)
		{
			ulong[] guids = data.guids;
			foreach (ulong num in guids)
			{
				foreach (KeyValuePair<uint, ulong> item3 in mountRouletteData.ToList())
				{
					if (item3.Value == num)
					{
						m_MountStore.SyncMountRouletteData(item3.Key, 0uL, eMountType);
						flag = true;
					}
				}
			}
		}
		if (flag)
		{
			m_MountStore.JudgeSyncMountPreload();
			TimerMgr.instance.Stop(m_DelayDispatchTimerId);
			m_DelayDispatchTimerId = TimerMgr.instance.Once((float d) =>
			{
				Dispatch(EMountEvent.ESyncMountRouletteServerData);
			}, 0f);
		}
	}

	public void OnSocket_SyncVehicleData(int protoId, object netInfo)
	{
		if (netInfo is SCVehicleDataSync { ownedVehicles: var ownedVehicles } sCVehicleDataSync)
		{
			m_MountStore.SyncVehicleData(ownedVehicles);
			SyncVehicleRouletteData(sCVehicleDataSync);
			m_luaMountStore = LuaShitManager.GetTable("L_MountStore");
			m_luaFunc_SyncVehicleData = m_luaMountStore.Get<LuaFunction>("syncVehicleDataList");
			if (m_luaFunc_SyncVehicleData != null)
			{
				m_luaFunc_SyncVehicleData.Action(m_luaMountStore);
			}
		}
	}

	public void SyncVehicleRouletteData(SCVehicleDataSync data)
	{
		List<VehicleInfo> ownedVehicles = data.ownedVehicles;
		EMountType eMountType = EMountType.Vehicle;
		bool flag = false;
		Dictionary<uint, ulong> mountRouletteData = GetMountRouletteData(eMountType);
		if (ownedVehicles != null)
		{
			for (int i = 0; i < ownedVehicles.Count; i++)
			{
				VehicleInfo vehicleInfo = ownedVehicles.get_Item(i);
				ulong guid = vehicleInfo.guid;
				foreach (KeyValuePair<uint, ulong> item in mountRouletteData.ToList())
				{
					if (item.Value == guid)
					{
						m_MountStore.SyncMountRouletteData(item.Key, 0uL, eMountType);
						flag = true;
					}
				}
				if (vehicleInfo.roulettePos != 0)
				{
					m_MountStore.SyncMountRouletteData(vehicleInfo.roulettePos, guid, eMountType);
					flag = true;
				}
			}
		}
		if (flag)
		{
			m_MountStore.JudgeSyncMountPreload();
			TimerMgr.instance.Stop(m_DelaySyncVehicleTimerId);
			m_DelaySyncVehicleTimerId = TimerMgr.instance.Once((float d) =>
			{
				Dispatch(EMountEvent.ESyncMountRouletteServerData);
			}, 0f);
		}
	}

	public ulong GetMountRouletteDataByPos(uint pos, EMountType type)
	{
		ulong value = 0uL;
		switch (type)
		{
		case EMountType.Kibo:
			m_MountStore.mountRouletteDic.TryGetValue(pos, out value);
			break;
		case EMountType.Vehicle:
			m_MountStore.VehicleRouletteDic.TryGetValue(pos, out value);
			break;
		}
		return value;
	}

	public Dictionary<uint, ulong> GetMountRouletteData(EMountType type)
	{
		Dictionary<uint, ulong> result = m_MountStore.mountRouletteDic;
		switch (type)
		{
		case EMountType.Kibo:
			result = m_MountStore.mountRouletteDic;
			break;
		case EMountType.Vehicle:
			result = m_MountStore.VehicleRouletteDic;
			break;
		}
		return result;
	}

	public float GetRecordMountSatietyPercent()
	{
		return m_MountStore.mountSatietyPercent;
	}

	public void RecordMountSatietyPercent(float percent)
	{
		m_MountStore.SetMountSatietyPercent(percent);
	}

	public ulong GetEquipMountId()
	{
		return m_MountStore.equipMountId;
	}

	public EMountType GetEquipMountType()
	{
		return GetMountTypeByGuid(m_MountStore.equipMountId);
	}

	public ulong GetRideMountId()
	{
		return AzurWorld.playerMgr.myPlayerData.mapData.GetMountId();
	}

	public bool IsRidingAnyMount()
	{
		if (GetRideMountId() == 0L)
		{
			return MountUtil.IsRidingLocalMount();
		}
		return true;
	}

	public int GetRideMountConfigId()
	{
		ulong rideMountId = GetRideMountId();
		if (MountUtil.IsServerMountGuid(rideMountId))
		{
			return MountUtil.GetMountConfigId(rideMountId);
		}
		if (!MountUtil.IsRidingLocalMount())
		{
			return 0;
		}
		return AzurWorld.playerMgr.myPlayerData.mountData.mountConfigId;
	}

	public EMountType GetRideMountType()
	{
		int rideMountConfigId = GetRideMountConfigId();
		if (rideMountConfigId != 0 && MountUtil.TryGetMountType(rideMountConfigId, out var mountType))
		{
			return mountType;
		}
		return EMountType.Kibo;
	}

	public bool CheckMountCanSkill()
	{
		ulong rideMountId = GetRideMountId();
		if (rideMountId == 0L)
		{
			return true;
		}
		switch (GetMountTypeByGuid(rideMountId))
		{
		case EMountType.Kibo:
		{
			Lens.Gameplay.UI.PetData pet = StoreManager.GetStore<PetStore>().GetPet(rideMountId);
			if (pet == null)
			{
				MJLog.LogError("找不到对应坐骑对应的数据mount guid :{0}", rideMountId);
				return true;
			}
			TDMount data = TDBaseTable<TDMountTable, TDMount, int>.GetData(pet.configId);
			if (data == null)
			{
				MJLog.LogError("Mount表中找不到对应坐骑对应的数据 id: {0}", pet.configId);
				return true;
			}
			return data.skillAbility == 1;
		}
		case EMountType.Vehicle:
			GetVehicleData(rideMountId);
			return false;
		default:
			return false;
		}
	}

	public float GetMountSatietyCostByType(ulong mountId, EMountSatietyType type)
	{
		ulong rideMountId = GetRideMountId();
		EMountType mountTypeByGuid = GetMountTypeByGuid(mountId);
		float result = 0f;
		if (mountTypeByGuid == EMountType.Kibo)
		{
			Lens.Gameplay.UI.PetData pet = StoreManager.GetStore<PetStore>().GetPet(rideMountId);
			if (pet == null)
			{
				MJLog.LogError("找不到对应坐骑对应的数据mount guid :{0}", rideMountId);
				return 0f;
			}
			TDMount data = TDBaseTable<TDMountTable, TDMount, int>.GetData(pet.configId);
			if (data == null)
			{
				MJLog.LogError("Mount表中找不到对应坐骑对应的数据 id: {0}", pet.configId);
				return 0f;
			}
			switch (type)
			{
			case EMountSatietyType.Skill:
				result = data.skillCost;
				break;
			case EMountSatietyType.Dash:
				result = data.dashCost;
				break;
			case EMountSatietyType.Jump:
				result = data.jumpCost;
				break;
			}
			return result;
		}
		_ = 1;
		return result;
	}

	public WorldMapPlayerMountStatusType GetRideMountStatus()
	{
		return AzurWorld.playerMgr.myPlayerData.mapData.GetMountStatus();
	}

	public (bool, int) GetIsMountUnlock(ulong mountGuid)
	{
		switch (GetMountTypeByGuid(mountGuid))
		{
		case EMountType.Kibo:
		{
			Lens.Gameplay.UI.PetData pet = StoreManager.GetStore<PetStore>().GetPet(mountGuid);
			if (pet == null)
			{
				return (false, 0);
			}
			TDMount data = TDBaseTable<TDMountTable, TDMount, int>.GetData(pet.configId, showErrorTips: false);
			if (data.id == 0)
			{
				return (false, 0);
			}
			int unlock = data.unlock;
			return (GetIdMountSaddleUnlock((uint)unlock), unlock);
		}
		case EMountType.Vehicle:
			return (true, 0);
		default:
			return (false, 0);
		}
	}

	public bool GetIdMountSaddleUnlock(uint saddleId)
	{
		return m_MountStore.mountSaddleBag.Contains(saddleId);
	}

	public bool GetIsRouletteEmpty()
	{
		foreach (KeyValuePair<uint, ulong> mountRouletteDatum in GetMountRouletteData(EMountType.Kibo))
		{
			if (mountRouletteDatum.Value != 0L)
			{
				return false;
			}
		}
		foreach (KeyValuePair<uint, ulong> mountRouletteDatum2 in GetMountRouletteData(EMountType.Vehicle))
		{
			if (mountRouletteDatum2.Value != 0L)
			{
				return false;
			}
		}
		return true;
	}

	public float GetMountSpeed(ulong guid, float satietyPer)
	{
		if (GetMountTypeByGuid(guid) != EMountType.Kibo)
		{
			return 0f;
		}
		Lens.Gameplay.UI.PetData petItem = AzurWorld.petMgr.GetPetItem(guid);
		if (petItem == null)
		{
			return 0f;
		}
		Dictionary<int, float> baseAttribute = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(petItem.configId).GetBaseAttribute();
		Dictionary<int, float> baseAttribute2 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(5001000 + petItem.lv).GetBaseAttribute();
		float num = 0f;
		if (baseAttribute.ContainsKey(35))
		{
			num = baseAttribute.get_Item(35) + num;
		}
		if (baseAttribute2.ContainsKey(35))
		{
			num = baseAttribute2.get_Item(35) * num;
		}
		int num2 = TDGameExtend.intVal(TDGameTable.GetData("PET_RIDERSPEEDMULT"));
		num = num / 10000f * ((float)petItem.speed / 10000f);
		if (!Macro.IgnoreMountSatiety)
		{
			num *= (float)TDBaseTable<TDCommonPetSatietyTable, TDCommonPetSatiety, int>.GetData(LuaShitManager.L_SatietyStore.DoFunc<ulong, float, int>("getPetSatietyStatus", guid, satietyPer)).move_speed_sp / 10000f;
		}
		float buffValue = HomeStore.GetStore().HomeBuffModule.GetBuffValue(5026, null, default(HomeGetBuffParam));
		num *= 1f + buffValue;
		return Mathf.Floor(num * (float)num2);
	}

	public int GetStatusBySpeed(ulong guid, float speed)
	{
		if (GetMountTypeByGuid(guid) != EMountType.Kibo)
		{
			return 0;
		}
		Lens.Gameplay.UI.PetData petItem = AzurWorld.petMgr.GetPetItem(guid);
		if (petItem == null)
		{
			return 0;
		}
		Dictionary<int, float> baseAttribute = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(petItem.configId).GetBaseAttribute();
		Dictionary<int, float> baseAttribute2 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(5001000 + petItem.lv).GetBaseAttribute();
		float num = 0f;
		if (baseAttribute.ContainsKey(35))
		{
			num = baseAttribute.get_Item(35) + num;
		}
		if (baseAttribute2.ContainsKey(35))
		{
			num = baseAttribute2.get_Item(35) * num;
		}
		int num2 = TDGameExtend.intVal(TDGameTable.GetData("PET_RIDERSPEEDMULT"));
		num = num / 10000f * ((float)petItem.speed / 10000f);
		float buffValue = HomeStore.GetStore().HomeBuffModule.GetBuffValue(5026, null, default(HomeGetBuffParam));
		num *= 1f + buffValue;
		int num3 = 1;
		foreach (KeyValuePair<int, TDCommonPetSatiety> item in TDBaseTable<TDCommonPetSatietyTable, TDCommonPetSatiety, int>.GetInstance())
		{
			if (Mathf.Floor(num * (float)num2 * (float)item.Value.move_speed_sp / 10000f) < speed)
			{
				num3++;
			}
		}
		return num3;
	}

	public ulong GetOwnedMountGuidByConfigId(int configId)
	{
		foreach (KeyValuePair<ulong, Lens.Gameplay.UI.PetData> item in StoreManager.GetStore<PetStore>().GetOwnPetDic())
		{
			if (item.Value.configId == configId)
			{
				return item.Key;
			}
		}
		return 0uL;
	}

	public ulong GetNextFlyableMountID()
	{
		MountStore store = StoreManager.GetStore<MountStore>();
		ulong lastFlyableMountId = store.LastFlyableMountId;
		if (lastFlyableMountId == 0L)
		{
			return GetRouletteFlyableMountID();
		}
		Dictionary<uint, ulong> dictionary = store.mountRouletteDic;
		if (store.LastFlyMountType == EMountType.Vehicle)
		{
			dictionary = store.VehicleRouletteDic;
		}
		foreach (KeyValuePair<uint, ulong> item in dictionary)
		{
			if (item.Value != lastFlyableMountId)
			{
				continue;
			}
			if (WorldHelper.IsInFlyForbidArea())
			{
				if (MountUtil.CheckMountContainMoveType(lastFlyableMountId, WorldMapPlayerMountStatusType.WmpmstGlide))
				{
					return lastFlyableMountId;
				}
			}
			else if (MountUtil.CheckMountCanFly(lastFlyableMountId))
			{
				return lastFlyableMountId;
			}
		}
		return GetRouletteFlyableMountID();
	}

	public ulong GetRouletteFlyableMountID()
	{
		MountStore store = StoreManager.GetStore<MountStore>();
		Dictionary<uint, ulong> rouletteDic = store.mountRouletteDic;
		Dictionary<uint, ulong> rouletteDic2 = store.VehicleRouletteDic;
		if (store.LastFlyMountType == EMountType.Vehicle)
		{
			rouletteDic = store.VehicleRouletteDic;
			rouletteDic2 = store.mountRouletteDic;
		}
		ulong num = TryGetFlyableMountIDFromRoulette(rouletteDic);
		if (num == 0L)
		{
			num = TryGetFlyableMountIDFromRoulette(rouletteDic2);
		}
		return num;
	}

	private ulong TryGetFlyableMountIDFromRoulette(Dictionary<uint, ulong> rouletteDic)
	{
		List<KeyValuePair<uint, ulong>> list = new List<KeyValuePair<uint, ulong>>(rouletteDic);
		list.Sort((KeyValuePair<uint, ulong> a, KeyValuePair<uint, ulong> b) => a.Key.CompareTo(b.Key));
		for (int num = 0; num < list.Count; num++)
		{
			ulong value = list.get_Item(num).Value;
			if (value == 0)
			{
				continue;
			}
			if (WorldHelper.IsInFlyForbidArea())
			{
				if (MountUtil.CheckMountContainMoveType(value, WorldMapPlayerMountStatusType.WmpmstGlide))
				{
					return value;
				}
			}
			else if (MountUtil.CheckMountCanFly(value))
			{
				return value;
			}
		}
		return 0uL;
	}

	public void ShowFlyMountSaddle()
	{
		m_MountStore?.ShowMountSaddleFly();
	}

	public void ShowFlyMountSaddleEnqueueNoPlay()
	{
		m_MountStore?.ShowMountSaddleFly(isEnqueueNoPlay: true);
	}

	public static bool NeedShowMount()
	{
		bool systemIsOpen = StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(10);
		StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(101);
		bool flag = MountUtil.CheckSceneCanMount();
		bool flag2 = LuaShitManager.L_BattleStore.DoFunc<bool>("getIsInBattle") && BattleManager.IsBossFight();
		bool result = LuaShitManager.BattleDataManager.DoFunc<bool>("getIsCanMount");
		if (systemIsOpen & flag)
		{
			if (flag2)
			{
				return result;
			}
			return true;
		}
		return false;
	}

	public EMountType GetMountTypeByGuid(ulong mountGuid)
	{
		if (MountUtil.TryGetMountType(mountGuid, out var mountType))
		{
			return mountType;
		}
		return EMountType.Kibo;
	}

	public int GetMountTypeNumberByGuid(ulong mountGuid)
	{
		if (MountUtil.TryGetMountType(mountGuid, out var mountType))
		{
			return (int)mountType;
		}
		return 0;
	}

	public float GetVehicleShowSpeed(ulong guid)
	{
		VehicleData vehicleData = GetVehicleData(guid);
		if (vehicleData == null)
		{
			return 0f;
		}
		Dictionary<int, float> baseAttribute = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(vehicleData.CfgId).GetBaseAttribute();
		float num = 0f;
		if (baseAttribute.ContainsKey(35))
		{
			num = baseAttribute.get_Item(35) + num;
		}
		int num2 = TDGameExtend.intVal(TDGameTable.GetData("PET_RIDERSPEEDMULT"));
		num /= 10000f;
		return Mathf.Floor(num * (float)num2);
	}

	public bool CheckContainsVehicle(ulong vehicleGuid)
	{
		return m_MountStore.VehicleDataDic.ContainsKey(vehicleGuid);
	}

	public bool CheckContainsVehicleByCfgId(int configId)
	{
		bool result = false;
		foreach (KeyValuePair<ulong, VehicleData> item in m_MountStore.VehicleDataDic)
		{
			if (item.Value.CfgId == configId)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public VehicleData GetVehicleData(ulong vehicleGuid)
	{
		if (m_MountStore.VehicleDataDic.TryGetValue(vehicleGuid, out var value))
		{
			return value;
		}
		return null;
	}

	public Dictionary<ulong, VehicleData> GetAllVehicleData()
	{
		return m_MountStore.VehicleDataDic;
	}
}
