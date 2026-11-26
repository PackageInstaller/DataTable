using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Text;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class PhotoPlayManager : BasePlay
{
	public struct PhotoViewJudgeConfig
	{
		public float judgeAspect;

		public float horizontalRatio;

		public float verticalRatio;

		public float minDistance;

		public float maxDistance;

		public bool checkOcclusion;

		public static PhotoViewJudgeConfig Default => new PhotoViewJudgeConfig
		{
			judgeAspect = 2.3333333f,
			horizontalRatio = ((DefaultHorizontalRatio > 0f) ? DefaultHorizontalRatio : 0.95f),
			verticalRatio = 1f,
			minDistance = ((DefaultMinDistance > 0) ? ((float)DefaultMinDistance) : 5f),
			maxDistance = ((DefaultMaxDistance > 0) ? ((float)DefaultMaxDistance) : 20f),
			checkOcclusion = true
		};
	}

	public enum EInViewResult
	{
		Pass,
		InvalidModel,
		OutOfDistance,
		BehindCamera,
		OutOfFrame,
		Occluded
	}

	public WorldMapPlayerMountStatusType mountStatus;

	public ulong mainControlHeroGuid;

	private PhotoPlayerUnitAdapter m_UnitAdapter;

	public SandTableComponent sandTableComponent;

	public Dictionary<ulong, EntityHandle> heroDict = new Dictionary<ulong, EntityHandle>();

	public Dictionary<ulong, EntityHandle> heroCache = new Dictionary<ulong, EntityHandle>();

	private const int HERO_CACHE_MAX = 1;

	private readonly List<ulong> m_HeroCacheOrder = new List<ulong>(1);

	public HashSet<ulong> loadingList = new HashSet<ulong>();

	public bool isPhotoTask;

	public ulong mainControlId;

	public int mainControlEntityId;

	public bool isSwitching;

	public bool isInMount;

	public bool pagePhotoOpened;

	private Action m_CallBack;

	private bool m_HasPlatformRecord;

	private Transform m_RecordedPlatform;

	private Vector3 m_RecordedPlatformRelPos;

	private Quaternion m_RecordedPlatformRelRot;

	private bool m_HasSpawnPlatformRecord;

	private Transform m_SpawnPlatform;

	private Vector3 m_SpawnPlatformRelPos;

	private Quaternion m_SpawnPlatformRelRot;

	private bool m_PlatformSpawnPending;

	private bool resetCameraDirty;

	private const string HeadBindName = "Head";

	private static int s_occlusionMask = -1;

	private static readonly RaycastHit[] s_occlusionHits = new RaycastHit[16];

	protected PlayerManager m_PlayerMgr => AzurWorld.playerMgr;

	private HeroManager m_HeroMgr => AzurWorld.heroMgr;

	public PhotoPlayerUnitAdapter unitAdapter => m_UnitAdapter;

	public bool isBattleRelation => BattleRelationUtil.IsInMyBusinessBattle();

	private static float DefaultHorizontalRatio => (float)TDGameTable.GetData("Photograph_Camera_Horizontal_Angle_Condi").intVal / 100f;

	private static int DefaultMinDistance => TDGameTable.GetData("Photograph_Camera_Distance1_Condi").intVal;

	private static int DefaultMaxDistance => TDGameTable.GetData("Photograph_Camera_Distance2_Condi").intVal;

	private static int OcclusionMask
	{
		get
		{
			if (s_occlusionMask == -1)
			{
				s_occlusionMask = LayerMask.GetMask("Default", "Character", "Terrain", "WorldUnit");
			}
			return s_occlusionMask;
		}
	}

	public bool IsTakingPhoto()
	{
		return m_UnitAdapter != null;
	}

	protected override void OnCreate()
	{
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.MyBattleRelationChanged, OnBattleRelationChanged);
		EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.MyBattleRelationChanged, OnBattleRelationChanged);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.EPlayerMountStateChangeEvent, OnPlayerMountStateChange);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.EPlayerMountStateChangeEvent, OnPlayerMountStateChange);
	}

	protected override void OnDispose()
	{
		isSwitching = false;
		resetCameraDirty = false;
		isInMount = false;
		DisposePlayerUnitAdapter();
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.MyBattleRelationChanged, OnBattleRelationChanged);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.EPlayerMountStateChangeEvent, OnPlayerMountStateChange);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnPageClosed);
	}

	public void CreatePlayerUnitAdapter(Action callBack)
	{
		m_CallBack = callBack;
		if (m_UnitAdapter == null)
		{
			m_UnitAdapter = new PhotoPlayerUnitAdapter();
			m_UnitAdapter.Create(m_PlayerMgr.myPlayerUnitAdapter.playerId);
		}
		mountStatus = AzurWorld.mountMgr.GetRideMountStatus();
		sandTableComponent = m_PlayerMgr.myPlayerUnit.GetComponent<SandTableComponent>();
		if (sandTableComponent == null)
		{
			sandTableComponent = m_PlayerMgr.myPlayerUnit.AddComponent<SandTableComponent>();
		}
		isInMount = false;
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		m_HasPlatformRecord = false;
		m_RecordedPlatform = null;
		m_HasSpawnPlatformRecord = false;
		m_SpawnPlatform = null;
		m_PlatformSpawnPending = false;
		if (controllingEntity != null && controllingEntity.entity.data.entityType != EEntityType.Mount)
		{
			if (AzurWorld.positionMgr.TryGetLiveControlling(out var position, out var rotation))
			{
				AzurWorld.positionMgr.Set(EPosLedgerSource.Photo, position, rotation);
				AzurWorld.positionMgr.Set(EPosLedgerSource.SwitchControl, position, rotation);
			}
			m_HasPlatformRecord = !isPhotoTask && AzurWorld.WorldUnitGroupManager.TryGetControllingEntityRelativeTR2Platform(out m_RecordedPlatformRelPos, out m_RecordedPlatformRelRot, out m_RecordedPlatform);
			m_HasSpawnPlatformRecord = m_HasPlatformRecord;
			m_SpawnPlatform = m_RecordedPlatform;
			m_SpawnPlatformRelPos = m_RecordedPlatformRelPos;
			m_SpawnPlatformRelRot = m_RecordedPlatformRelRot;
			m_PlatformSpawnPending = m_HasPlatformRecord;
			long playerId = AzurWorld.playerMgr.myPlayerId;
			m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.OnFormationVisible, VarList.Get() < value: false);
		}
		else if (isPhotoTask)
		{
			int entityId = m_PlayerMgr.myPlayerData.mainControlEntityId;
			AzurWorld.visbleMgr.SetEntityVisible(show: false, entityId, EEntityHideSource.PlayerUnit);
		}
		loadingList.Clear();
		m_CallBack?.Invoke();
	}

	public void DisposePlayerUnitAdapter()
	{
		isInMount = false;
		if (m_UnitAdapter != null)
		{
			m_UnitAdapter.Dispose();
			m_UnitAdapter = null;
		}
		m_PlatformSpawnPending = false;
		m_HasSpawnPlatformRecord = false;
		m_SpawnPlatform = null;
		isSwitching = false;
		long playerId = AzurWorld.playerMgr.myPlayerId;
		m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.OnFormationVisible, VarList.Get() < value: true < value: true);
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity != null && controllingEntity.entity.data.entityType == EEntityType.Mount && isPhotoTask)
		{
			int entityId = m_PlayerMgr.myPlayerData.mainControlEntityId;
			AzurWorld.visbleMgr.SetEntityVisible(show: true, entityId, EEntityHideSource.PlayerUnit);
		}
		ClearAllHero();
		m_PlayerMgr?.myPlayerUnit?.RemoveComponent<SandTableComponent>();
	}

	public void ExitPhotoAndResumeMainControl(Action callback = null)
	{
		Vector3 worldPos = default;
		Quaternion worldRot = default;
		bool flag = false;
		if (!isPhotoTask)
		{
			PositionSnapshot snapshot;
			if (TryConsumePlatformRestorePose(out worldPos, out worldRot))
			{
				flag = true;
			}
			else if (AzurWorld.positionMgr.TryGet(EPosLedgerSource.Photo | EPosLedgerSource.LiveControlling, EPosLedgerUsage.PlayerApply, out snapshot))
			{
				worldPos = snapshot.position;
				worldRot = snapshot.rotation;
				flag = true;
			}
		}
		DisposePlayerUnitAdapter();
		PlayerUnitAdapter playerUnitAdapter = m_PlayerMgr?.myPlayerUnitAdapter;
		if (playerUnitAdapter == null)
		{
			callback?.Invoke();
		}
		else if (flag)
		{
			playerUnitAdapter.ResumePlayerUnit(callback, isForce: true, isSyncLoad: false, worldPos, worldRot);
		}
		else
		{
			playerUnitAdapter.ResumePlayerUnit(callback);
		}
	}

	public bool TryGetPlatformRestorePose(out Vector3 worldPos, out Quaternion worldRot)
	{
		worldPos = Vector3.zero;
		worldRot = Quaternion.identity;
		if (!m_HasPlatformRecord)
		{
			return false;
		}
		if (m_RecordedPlatform != null)
		{
			return AzurWorld.WorldUnitGroupManager.TryGetWorldTR2RelativeTR(m_RecordedPlatform, m_RecordedPlatformRelPos, m_RecordedPlatformRelRot, out worldPos, out worldRot);
		}
		return false;
	}

	public bool TryConsumePlatformRestorePose(out Vector3 worldPos, out Quaternion worldRot)
	{
		bool result = TryGetPlatformRestorePose(out worldPos, out worldRot);
		m_HasPlatformRecord = false;
		m_RecordedPlatform = null;
		return result;
	}

	private bool TryGetSpawnPlatformPose(out Vector3 worldPos, out Quaternion worldRot)
	{
		worldPos = Vector3.zero;
		worldRot = Quaternion.identity;
		if (!m_HasSpawnPlatformRecord)
		{
			return false;
		}
		if (m_SpawnPlatform != null)
		{
			return AzurWorld.WorldUnitGroupManager.TryGetWorldTR2RelativeTR(m_SpawnPlatform, m_SpawnPlatformRelPos, m_SpawnPlatformRelRot, out worldPos, out worldRot);
		}
		return false;
	}

	public bool RefreshPlatformRecordByControlling()
	{
		if (isPhotoTask)
		{
			return false;
		}
		if (!AzurWorld.WorldUnitGroupManager.TryGetControllingEntityRelativeTR2Platform(out var relativePos, out var relativeRot, out var platformTransform))
		{
			return false;
		}
		m_HasSpawnPlatformRecord = true;
		m_SpawnPlatformRelPos = relativePos;
		m_SpawnPlatformRelRot = relativeRot;
		m_SpawnPlatform = platformTransform;
		return true;
	}

	public void SwitchHero(ulong guid, Action<EntityHandle> callback = null)
	{
		if (isSwitching)
		{
			string value = TDWordsTable.GetValue("notice_photo_waitforloading");
			AzurWorld.FlymsgManager.ShowNormalMsg(value);
			return;
		}
		EntityHandle entity = EntityManager.GetEntity(m_PlayerMgr.myPlayerData.mainControlEntityId);
		if (entity == null || !entity.IsValid())
		{
			return;
		}
		HeroEntity entity2 = entity.GetEntity<HeroEntity>();
		if (entity2 != null)
		{
			AzurWorld.positionMgr.Set(EPosLedgerSource.SwitchControl, entity2.data.GetPosition(), entity2.data.GetRotation());
		}
		m_PlatformSpawnPending = RefreshPlatformRecordByControlling();
		mainControlId = guid;
		if (heroDict.ContainsValue(entity))
		{
			RecycleHero(entity.GetEntity<HeroEntity>().data.UUID);
		}
		isSwitching = true;
		CreateHero(guid, (EntityHandle newHeroEntityHandle) =>
		{
			isSwitching = false;
			if (newHeroEntityHandle != null && newHeroEntityHandle.IsValid())
			{
				HeroEntity entity3 = newHeroEntityHandle.GetEntity<HeroEntity>();
				entity3.data.animator.lockState = false;
				WriteSwitchControlFromEntity(entity3);
				int entityId = entity3.data.entityId;
				sandTableComponent.SetEntityMainControl(entityId);
				mainControlEntityId = entityId;
				newHeroEntityHandle.GetEntity<HeroEntity>().GetSystem<HeroVoiceSystem>()?.PlayVoice(AliveVoiceManager.VoiceType.EVoiceHeroSwitch);
			}
			callback?.Invoke(newHeroEntityHandle);
		});
	}

	public void TakeOver(int entityId)
	{
		EntityHandle entity = EntityManager.GetEntity(entityId);
		if (entity != null && entity.entity != null)
		{
			if (entity.entity is HeroEntity hero)
			{
				WriteSwitchControlFromEntity(hero);
			}
			sandTableComponent.SetEntityMainControl(entityId);
			mainControlEntityId = entityId;
			entity.entity.state.ChangeState(EFsmStateType.Idle);
		}
	}

	private static void WriteSwitchControlFromEntity(HeroEntity hero)
	{
		if (hero != null)
		{
			AzurWorld.positionMgr.Set(EPosLedgerSource.SwitchControl, hero.data.GetPosition(), hero.data.GetRotation());
		}
	}

	public void AddToHeroDict(ulong guid, EntityHandle entity)
	{
		heroDict.set_Item(guid, entity);
	}

	public void CreateHero(ulong guid, Action<EntityHandle> callback = null)
	{
		if (loadingList.Contains(guid))
		{
			callback?.Invoke(null);
			return;
		}
		bool usePlatformSpawn = m_PlatformSpawnPending;
		m_PlatformSpawnPending = false;
		if (!usePlatformSpawn)
		{
			usePlatformSpawn = RefreshPlatformRecordByControlling();
		}
		if (!usePlatformSpawn || !TryGetSpawnPlatformPose(out var position, out var rotation))
		{
			if (AzurWorld.positionMgr.TryGet(EPosLedgerSource.SwitchControl | EPosLedgerSource.LiveControlling, EPosLedgerUsage.PlayerApply, out var snapshot))
			{
				position = snapshot.position;
				rotation = snapshot.rotation;
			}
			else if (!AzurWorld.positionMgr.TryGetLiveControlling(out position, out rotation))
			{
				position = m_PlayerMgr.myPlayerData.mainControlPosition;
				rotation = m_PlayerMgr.myPlayerData.mainControlRotation;
			}
		}
		if (heroDict.TryGetValue(guid, out var _))
		{
			callback?.Invoke(null);
			return;
		}
		if (heroCache.TryGetValue(guid, out var value2))
		{
			heroCache.Remove(guid);
			m_HeroCacheOrder.Remove(guid);
			HeroEntity entity = value2.GetEntity<HeroEntity>();
			if (entity != null)
			{
				GameUtil.SetEntityEyeBlink(value2, isEyeBlink: true);
				entity.SetActive(active: true, EntityVisibleData.EEntityVisibleSourceType.PhotoPlayManager);
				entity.SetColliderActive(active: true, EntityVisibleData.EEntityVisibleSourceType.PhotoPlayManager);
				heroDict.set_Item(guid, value2);
				entity.SetPosition(position);
				entity.SetRotation(rotation);
				callback?.Invoke(value2);
				return;
			}
		}
		loadingList.Add(guid);
		HeroCreateData createData = ClassManager.Get<HeroCreateData>();
		MyPlayerHelper.GetHeroCreateDataByGuid(guid, ref createData, ignorePet: true);
		createData.position = position;
		createData.rotation = rotation;
		createData.isPhotoHero = true;
		int entityId = 0;
		entityId = sandTableComponent.CreateHeroEntity(createData, (EntityHandle entityHandle) =>
		{
			ClassManager.Free(createData);
			HeroEntity heroEntity = entityHandle?.GetEntity<HeroEntity>();
			if (!loadingList.Contains(guid))
			{
				if (heroEntity != null)
				{
					AzurWorld.positionMgr.CleanupTrackedEntity(heroEntity.data.entityId);
					sandTableComponent?.RemoveHeroEntity(heroEntity.data.entityId);
				}
				callback?.Invoke(null);
			}
			else
			{
				loadingList.Remove(guid);
				if (heroEntity == null)
				{
					AzurWorld.positionMgr.CleanupTrackedEntity(entityId);
					callback?.Invoke(null);
				}
				else
				{
					heroEntity.data.isPhotoHero = true;
					if (!usePlatformSpawn || !TryGetSpawnPlatformPose(out var worldPos, out var worldRot))
					{
						if (AzurWorld.positionMgr.TryGet(EPosLedgerSource.SwitchControl | EPosLedgerSource.LiveControlling, EPosLedgerUsage.PlayerApply, out var snapshot2))
						{
							worldPos = snapshot2.position;
							worldRot = snapshot2.rotation;
						}
						else
						{
							worldPos = m_PlayerMgr.myPlayerData.mainControlPosition;
							worldRot = m_PlayerMgr.myPlayerData.mainControlRotation;
						}
					}
					heroEntity.SetPosition(worldPos);
					heroEntity.SetRotation(worldRot);
					AzurWorld.positionMgr.OnEntityReady(heroEntity.data.entityId, EPosLedgerSource.SwitchControl | EPosLedgerSource.LiveControlling, (PositionSnapshot positionSnapshot) =>
					{
						heroEntity.SetPosition(positionSnapshot.position);
						heroEntity.SetRotation(positionSnapshot.rotation);
					});
					heroDict.set_Item(guid, entityHandle);
					DelayInitEyeBlink(entityHandle.GetEntity<HeroEntity>());
					callback?.Invoke(entityHandle);
				}
			}
		});
		if (entityId != 0)
		{
			AzurWorld.positionMgr.OnEntityCreateSeed(entityId, position, rotation);
		}
	}

	public void RecycleHero(ulong guid)
	{
		if (heroDict.TryGetValue(guid, out var value))
		{
			heroDict.Remove(guid);
			if (!TryCacheHero(guid, value))
			{
				ClearHero(value);
			}
		}
	}

	private bool TryCacheHero(ulong guid, EntityHandle entityHandle)
	{
		HeroEntity heroEntity = entityHandle?.GetEntity<HeroEntity>();
		if (heroEntity == null)
		{
			return false;
		}
		if (heroCache.TryGetValue(guid, out var value))
		{
			heroCache.Remove(guid);
			m_HeroCacheOrder.Remove(guid);
			if (value != entityHandle)
			{
				ClearHero(value);
			}
		}
		while (m_HeroCacheOrder.Count >= 1 && EvictOldestCachedHero())
		{
		}
		GameUtil.SetEntityEyeBlink(entityHandle, isEyeBlink: false);
		heroEntity.SetColliderActive(active: false, EntityVisibleData.EEntityVisibleSourceType.PhotoPlayManager);
		heroEntity.SetActive(active: false, EntityVisibleData.EEntityVisibleSourceType.PhotoPlayManager);
		heroCache.set_Item(guid, entityHandle);
		m_HeroCacheOrder.Add(guid);
		return true;
	}

	private bool EvictOldestCachedHero()
	{
		for (int i = 0; i < m_HeroCacheOrder.Count; i++)
		{
			ulong num = m_HeroCacheOrder.get_Item(i);
			if (num != mainControlId)
			{
				m_HeroCacheOrder.RemoveAt(i);
				if (heroCache.TryGetValue(num, out var value))
				{
					heroCache.Remove(num);
					ClearHero(value);
				}
				return true;
			}
		}
		return false;
	}

	public void ClearHero(EntityHandle entityHandle)
	{
		HeroEntity heroEntity = entityHandle?.GetEntity<HeroEntity>();
		if (heroEntity != null)
		{
			ulong uUID = heroEntity.data.UUID;
			heroDict.Remove(uUID);
			if (heroCache.Remove(uUID))
			{
				m_HeroCacheOrder.Remove(uUID);
			}
			DisposeLuaEntity(heroEntity.data.entityId);
			AzurWorld.positionMgr.CleanupTrackedEntity(heroEntity.data.entityId);
			heroEntity.data.UUID = 0uL;
			EntityManager.RemoveEntityWithEntityId(heroEntity.data.entityId);
		}
	}

	public void ClearAllHero()
	{
		loadingList.Clear();
		foreach (EntityHandle value in heroDict.Values)
		{
			if (value != null && value.IsValid())
			{
				HeroEntity entity = value.GetEntity<HeroEntity>();
				DisposeLuaEntity(entity.data.entityId);
				AzurWorld.positionMgr.CleanupTrackedEntity(entity.data.entityId);
				entity.data.UUID = 0uL;
				EntityManager.RemoveEntityWithEntityId(entity.data.entityId);
			}
		}
		foreach (EntityHandle value2 in heroCache.Values)
		{
			if (value2 != null && value2.IsValid())
			{
				HeroEntity entity2 = value2.GetEntity<HeroEntity>();
				DisposeLuaEntity(entity2.data.entityId);
				AzurWorld.positionMgr.CleanupTrackedEntity(entity2.data.entityId);
				entity2.data.UUID = 0uL;
				EntityManager.RemoveEntityWithEntityId(entity2.data.entityId);
			}
		}
		heroDict.Clear();
		heroCache.Clear();
		m_HeroCacheOrder.Clear();
		AzurWorld.positionMgr.Invalidate(EPosLedgerSource.Photo);
	}

	private void DisposeLuaEntity(int entityId)
	{
		LuaShitManager.GetTable("L_PlayerManager").DoAction("disposeCsEntityEnd", entityId);
	}

	private async UniTask DelayInitEyeBlink(HeroEntity entity)
	{
		await UniTask.Delay(1000);
		if (entity != null && entity.state != null && entity.state.GetCurrentStateType() == EFsmStateType.Idle)
		{
			using (HeroSetEyeBlinkTransmitArgs heroSetEyeBlinkTransmitArgs = ClassManager.Get<HeroSetEyeBlinkTransmitArgs>())
			{
				heroSetEyeBlinkTransmitArgs.enable = true;
				entity.Transmit(ETransmitType.SetEyeBlink, heroSetEyeBlinkTransmitArgs);
				heroSetEyeBlinkTransmitArgs.Free();
			}
		}
	}

	public void OnBattleRelationChanged(EBattleEvents e, VarList v)
	{
		if (v.GetBool(0) && pagePhotoOpened)
		{
			int t = 1009;
			WorldAdapter.ShowFlyMsg(LuaShitManager.BattleDataManager.DoFunc<int, string>("getBattleBlockTips", t));
			UIManager.Close("pagePhoto");
		}
	}

	private void OnPlayerMountStateChange(EPlayerEvent id, VarList args)
	{
		if (args != null && !args.GetBool(0) && pagePhotoOpened)
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("notice_pagePhoto_04"));
			UIManager.Close("pagePhoto");
		}
	}

	public void EnterPagePhoto()
	{
		if (isInMount = AzurWorld.playerMgr.myPlayerData.GetPlayerIsRidingMount())
		{
			resetCameraDirty = true;
			UIManager.UnregisterEvent(EUIStatus.Closed, OnPageClosed);
			UIManager.RegisterEvent(EUIStatus.Closed, OnPageClosed);
			if (AppConfigManager.IsMobilePlatformForUI)
			{
				(EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>())?.biologyAvatar.UsePreviewLevel(PartAsset.LodLv.lod0);
			}
			EventManager.RemoveEvent(EEventType.SwitchControlEntity, OnSwitchControlEntity);
			EventManager.AddEvent(EEventType.SwitchControlEntity, OnSwitchControlEntity);
		}
	}

	public void ExitPagePhoto()
	{
		if (AzurWorld.playerMgr.myPlayerData.GetPlayerIsRidingMount() && AppConfigManager.IsMobilePlatformForUI)
		{
			(EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>())?.biologyAvatar.CancelPreviewLevel();
		}
		EventManager.RemoveEvent(EEventType.SwitchControlEntity, OnSwitchControlEntity);
		isInMount = false;
	}

	private void OnPageClosed(EUIStatus status, VarList args)
	{
		if (args.GetString(0) == "pageMainMenu" && resetCameraDirty)
		{
			resetCameraDirty = false;
			UIManager.UnregisterEvent(EUIStatus.Closed, OnPageClosed);
			if (AzurWorld.playerMgr.myPlayerData.GetPlayerIsRidingMount())
			{
				CameraManager.GetFixedFollow()?.SwitchControllingEntity(EEventType.SwitchControlEntity, null, force: true);
			}
		}
	}

	protected void OnSwitchControlEntity(EEventType e, BaseEventArgs args)
	{
		if (pagePhotoOpened && AzurWorld.playerMgr.myPlayerData.GetPlayerIsRidingMount() && CameraManager.GetTactics(ECameraType.Photo) is PhotoCameraTacticsManager photoCameraTacticsManager)
		{
			CameraManager.PlayBindTarget(AzurWorld.playerMgr.myPlayerData.GetPlayerMainControl().entity.transform.GetRawTransform(), immediate: true);
			photoCameraTacticsManager?.RefreshFixedFollow();
		}
	}

	public void SetAnimatorParamRunning(EntityHandle handle, bool isOn)
	{
		handle.GetEntity<AliveEntity>()?.data.animator.SetBool(AnimParamHash.Running, isOn);
	}

	public static void CalcAllowHalfSize(Camera camera, PhotoViewJudgeConfig cfg, out float allowHalfW, out float allowHalfH)
	{
		float aspect = camera.aspect;
		float num = 0.5f;
		float num2 = 0.5f;
		if (aspect > cfg.judgeAspect)
		{
			num = 0.5f * (cfg.judgeAspect / aspect);
		}
		else
		{
			num2 = 0.5f * (aspect / cfg.judgeAspect);
		}
		allowHalfW = num * cfg.horizontalRatio;
		allowHalfH = num2 * cfg.verticalRatio;
	}

	private bool IsHeroHeadInView(AliveEntity hero, PhotoViewJudgeConfig cfg)
	{
		Vector3 headPos;
		return EvaluateHeroHeadInView(hero, cfg, out headPos) == EInViewResult.Pass;
	}

	public EInViewResult EvaluateHeroHeadInView(AliveEntity hero, PhotoViewJudgeConfig cfg, out Vector3 headPos)
	{
		headPos = Vector3.zero;
		Camera mainCamera = CameraManager.mainCamera;
		if (mainCamera == null)
		{
			return EInViewResult.InvalidModel;
		}
		if (hero == null || !hero.IsValid())
		{
			return EInViewResult.InvalidModel;
		}
		if (hero.model == null || !hero.model.IsValid())
		{
			return EInViewResult.InvalidModel;
		}
		Transform transform = hero.model.GetTransform("Head");
		if (transform == null || !transform.gameObject.activeInHierarchy)
		{
			return EInViewResult.InvalidModel;
		}
		headPos = transform.position;
		float sqrMagnitude = (headPos - mainCamera.transform.position).sqrMagnitude;
		if (sqrMagnitude < cfg.minDistance * cfg.minDistance || sqrMagnitude > cfg.maxDistance * cfg.maxDistance)
		{
			return EInViewResult.OutOfDistance;
		}
		Vector3 vector = mainCamera.WorldToViewportPoint(headPos);
		if (vector.z <= 0f)
		{
			return EInViewResult.BehindCamera;
		}
		CalcAllowHalfSize(mainCamera, cfg, out var allowHalfW, out var allowHalfH);
		float f = vector.x - 0.5f;
		float f2 = vector.y - 0.5f;
		if (Mathf.Abs(f) > allowHalfW || Mathf.Abs(f2) > allowHalfH)
		{
			return EInViewResult.OutOfFrame;
		}
		if (cfg.checkOcclusion && IsHeadOccluded(hero, headPos, mainCamera))
		{
			return EInViewResult.Occluded;
		}
		return EInViewResult.Pass;
	}

	private bool IsHeadOccluded(AliveEntity hero, Vector3 headPos, Camera camera)
	{
		Vector3 position = camera.transform.position;
		Vector3 direction = headPos - position;
		float magnitude = direction.magnitude;
		if (magnitude <= 0.0001f)
		{
			return false;
		}
		direction /= magnitude;
		Transform rawTransform = hero.transform.GetRawTransform();
		Transform transform = null;
		MyPlayerData myPlayerData = AzurWorld.playerMgr?.myPlayerData;
		if (myPlayerData != null && myPlayerData.GetPlayerIsRidingMount())
		{
			EntityHandle controllingEntity = EntityManager.ControllingEntity;
			if (controllingEntity != null && controllingEntity.IsValid())
			{
				MountEntity entity = controllingEntity.GetEntity<MountEntity>();
				if (entity != null && entity.IsValid())
				{
					transform = entity.transform?.GetRawTransform();
				}
			}
		}
		int num = Physics.RaycastNonAlloc(position, direction, s_occlusionHits, magnitude, OcclusionMask);
		for (int i = 0; i < num; i++)
		{
			Transform transform2 = s_occlusionHits[i].collider.transform;
			if ((!(rawTransform != null) || !transform2.IsChildOf(rawTransform)) && (!(transform != null) || !transform2.IsChildOf(transform)))
			{
				return true;
			}
		}
		return false;
	}

	private void GetHeroesHeadInView(List<AliveEntity> result, PhotoViewJudgeConfig cfg)
	{
		if (result == null)
		{
			return;
		}
		result.Clear();
		if (CameraManager.mainCamera == null)
		{
			return;
		}
		foreach (KeyValuePair<ulong, EntityHandle> item in heroDict)
		{
			EntityHandle value = item.Value;
			if (value != null && value.IsValid())
			{
				HeroEntity entity = value.GetEntity<HeroEntity>();
				if (entity != null && IsHeroHeadInView(entity, cfg))
				{
					result.Add(entity);
				}
			}
		}
		bool playerIsRidingMount = AzurWorld.playerMgr.myPlayerData.GetPlayerIsRidingMount();
		if ((heroDict.Count == 0) & playerIsRidingMount)
		{
			HeroEntity entity2 = EntityManager.ControllingHeroEntity.GetEntity<HeroEntity>();
			if (IsHeroHeadInView(entity2, cfg))
			{
				result.Add(entity2);
			}
		}
	}

	public void GetSituationHeadInView(List<AliveEntity> result, PhotoViewJudgeConfig cfg)
	{
		if (result == null)
		{
			return;
		}
		result.Clear();
		if (CameraManager.mainCamera == null)
		{
			return;
		}
		foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
		{
			if (allEntity.GetEntity<UIHeroEntity>() != null)
			{
				AliveEntity entity = allEntity.GetEntity<AliveEntity>();
				if (entity != null && IsHeroHeadInView(entity, cfg))
				{
					result.Add(entity);
				}
			}
		}
	}

	public void RecordInShotSituationHeros()
	{
		List<AliveEntity> list = new List<AliveEntity>();
		GetSituationHeadInView(list, PhotoViewJudgeConfig.Default);
		RecordHeros(list);
	}

	public void RecordInShotHeros()
	{
		List<AliveEntity> list = new List<AliveEntity>();
		GetHeroesHeadInView(list, PhotoViewJudgeConfig.Default);
		RecordHeros(list);
	}

	public void RecordHeros(List<AliveEntity> heroes)
	{
		List<int> list = new List<int>();
		foreach (AliveEntity hero in heroes)
		{
			int num = 0;
			if (hero is HeroEntity heroEntity)
			{
				num = heroEntity.data.heroConfig.id;
			}
			else if (hero is UIHeroEntity uIHeroEntity)
			{
				num = uIHeroEntity.uiHeroEntityData.heroConfigId;
			}
			if (num != 0)
			{
				list.Add(num);
				CSClientBehaviourRecord cSClientBehaviourRecord = ProtoFactory.Get<CSClientBehaviourRecord>();
				cSClientBehaviourRecord.key = 16073u;
				cSClientBehaviourRecord.args = new uint[2]
				{
					(uint)num,
					1u
				};
				NetManager.SendMessage(CSProtoIDType.CSProtoClientBehaviourRecord, cSClientBehaviourRecord);
			}
		}
		Vector3 mainControlPosition = AzurWorld.playerMgr.myPlayerData.mainControlPosition;
		AzurWorld.AnniversaryManager.Req_AnnivReportPhotoTake(AzurWorld.Instance.CurWorldId, ZString.Format("{0}|{1}|{2}", mainControlPosition.x, mainControlPosition.y, mainControlPosition.z), list);
	}
}
