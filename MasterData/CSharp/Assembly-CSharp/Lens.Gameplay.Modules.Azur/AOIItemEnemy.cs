using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.DungeonDebug;
using Azur.Gameplay.Log;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World.Proxy;
using Azur.Gameplay.World.Service;
using Azur.Gameplay.World.Service.Map;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Modules.Azur;

public class AOIItemEnemy : AOIItemBase, IAOICreateEntity, IAOIPosChangeItem, ILoadPriorityAccessor, IExcludeDataAccessor, INeedSvrConfirmCreate, IDynamicLoadPriorityProvider
{
	private EntityHandle m_MonsterEntityHandle;

	private int m_ExcludeRangeId;

	private float m_StartLoadTime;

	private int m_StartLoadFrame;

	private float m_StartLoadDistance;

	private ulong[] m_CreateMonsterUID = new ulong[1];

	private EEnemySpecialCreateType m_CreateType;

	private EnemyUnitKey m_EnemyUnitKey;

	private Action<int, int> m_AfterCreateEntityCallBack;

	private Action<int, int> m_BeforeDestoryEntityCallBack;

	private Vector3 m_CachePosition;

	private AOIEnemyCheckData m_CheckData;

	private bool m_IsFadeOut;

	private bool m_IsFromSvrSync;

	private bool m_IsLocalDirectCreate;

	private ESvrObjPresenceState m_RecvCreateSuc;

	private EEntryType m_EntryType;

	private bool m_NeedFromSvrSync;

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

	public LoadPriority loadPriority { get; protected set; }

	public Func<(bool hasDynamicPriority, LoadPriority value)> getDynamicLoadPriorityFunc { get; protected set; }

	public IDynamicLoadPriorityProvider dynamicLoadPriorityProvider => this;

	bool IDynamicLoadPriorityProvider.TryGetDynamicLoadPriority(out LoadPriority dynamicLoadPriority)
	{
		if (getDynamicLoadPriorityFunc != null)
		{
			(bool, LoadPriority) tuple = getDynamicLoadPriorityFunc();
			dynamicLoadPriority = tuple.Item2;
			return tuple.Item1;
		}
		dynamicLoadPriority = LoadPriority.Low;
		return false;
	}

	protected override float DestroyDelayTime()
	{
		return AzurWorld.AOI.RangeGetter.GetEnemyInvisibleDist();
	}

	public override bool IsAppearCondFit()
	{
		return true;
	}

	protected override void OnFadeOutUpdate(float leftTimeToDestroy, bool isFirst)
	{
		if (m_IgnoreRangeCheck)
		{
			return;
		}
		if (m_EntityID > 0 && !AOIHelper.IsEntityVisible(m_EntityID))
		{
			InternalGoOutOfRange(m_OutOfRangeReason);
		}
		else
		{
			if (m_MonsterEntityHandle == null || !m_MonsterEntityHandle.IsValid())
			{
				return;
			}
			MonsterEntity entity = m_MonsterEntityHandle.GetEntity<MonsterEntity>();
			if (entity != null)
			{
				if (isFirst)
				{
					float num = 0.5f;
					GraduallyFadeArgs graduallyFadeArgs = ClassManager.Get<GraduallyFadeArgs>();
					graduallyFadeArgs.visible = false;
					graduallyFadeArgs.duration = ((leftTimeToDestroy > num) ? num : leftTimeToDestroy);
					entity.Transmit(ETransmitType.GraduallyFade, graduallyFadeArgs);
					m_IsFadeOut = true;
					graduallyFadeArgs.Free();
				}
				if (leftTimeToDestroy <= 0f)
				{
					InternalGoOutOfRange(m_OutOfRangeReason);
				}
			}
		}
	}

	public EntityHandle GetEntityHandle()
	{
		return m_MonsterEntityHandle;
	}

	public AOIEnemyCheckData GetCheckData()
	{
		return m_CheckData;
	}

	public override void RefreshPos()
	{
		if (m_MonsterEntityHandle != null && m_MonsterEntityHandle.IsValid() && m_MonsterEntityHandle.entity.data.entityId == m_EntityID)
		{
			Vector3 position = m_MonsterEntityHandle.entity.transform.position;
			if (position != m_CachePosition)
			{
				SetPos(position, internalUpdate: true);
			}
			m_CachePosition = position;
		}
	}

	protected override void OnDistChange()
	{
	}

	protected override void OnItemInRange()
	{
		DungeonDebugLogMarker.LogIfDungeon("AOIState", "obj:{0} index:{1} sid:{2} entity:{3} state:in_range ok:true dist:{4:F2}", m_EnemyUnitKey.ObjID, m_EnemyUnitKey.ObjIndex, m_sID, m_EntityID, m_CheckData.dist2D);
		if (IsEntityCreated())
		{
			RefreshCullingMode();
		}
		ResetAlpha();
		CreateEnemy();
		TrySetWorldInteractComponentActive(m_MonsterEntityHandle, active: true);
	}

	protected override void OnVisibleAOILevelChange(EAOILevel level)
	{
		base.OnVisibleAOILevelChange(level);
		RefreshCullingMode();
		NotifyMonsterAOILevelChanged(level);
	}

	private void NotifyMonsterAOILevelChanged(EAOILevel level)
	{
		if (Macro.MONSTER_SKILL_DISTANCE_PRELOAD && m_MonsterEntityHandle != null && m_MonsterEntityHandle.IsValid())
		{
			m_MonsterEntityHandle.GetEntity<MonsterEntity>()?.OnAOILevelChanged(level);
		}
	}

	public override bool NeedLoadedInLoading(List<int> worldMapWhiteList)
	{
		return worldMapWhiteList?.Contains(m_EnemyUnitKey.ObjID) ?? false;
	}

	public override int GetLogicId()
	{
		return m_EnemyUnitKey.ObjID;
	}

	public override bool IsAddExcludeEnemy()
	{
		return m_ExcludeRangeId > 0;
	}

	public override void OnReset()
	{
		base.OnReset();
		WorldAOIMgr.ChangeCount(add: false, this);
		m_RecvCreateSuc = ESvrObjPresenceState.None;
		m_IsFromSvrSync = false;
		m_IsLocalDirectCreate = false;
		m_EnemyUnitKey = default;
		m_CheckData = default;
		m_AfterCreateEntityCallBack = null;
		m_BeforeDestoryEntityCallBack = null;
		m_EntityID = 0;
		m_MonsterEntityHandle = null;
		m_CachePosition = WorldHelper.GetNaNVector3();
		m_IsFadeOut = false;
		loadPriority = LoadPriority.Low;
		getDynamicLoadPriorityFunc = null;
		m_EntryType = EEntryType.Game;
		m_CreateType = EEnemySpecialCreateType.None;
		RemoveBossExcludeRange();
	}

	protected override void OnDistUpdateChange()
	{
		RefreshEntityDist();
	}

	protected override void OnItemOutOfRange(EAOIOutOfRangeReason destroyType)
	{
		ulong guid = 0uL;
		bool flag = false;
		if (!m_IsFromSvrSync && !m_IsLocalDirectCreate && m_CreateType == EEnemySpecialCreateType.None)
		{
			EnemyUnit enemyUnit = EnemyGroupUtil.GetEnemyUnit(m_EnemyUnitKey);
			if (enemyUnit != null && m_sID == enemyUnit.AOIItemSID && enemyUnit.ServerPresenceRequestState == EEnemyPresenceRequestState.Create)
			{
				guid = ((m_CreateMonsterUID[0] != 0L) ? m_CreateMonsterUID[0] : EntityManager.GetMonsterUUID(m_EnemyUnitKey.ObjID, m_EnemyUnitKey.ObjIndex, m_EnemyUnitKey.ObjType));
				enemyUnit.SetServerPresenceRequestState(EEnemyPresenceRequestState.Delete);
				flag = true;
			}
			else if (enemyUnit == null)
			{
			}
		}
		TrySetWorldInteractComponentActive(m_MonsterEntityHandle, active: false);
		DestroyEnemy(destroyType);
		if (!m_IsFromSvrSync && !m_IsLocalDirectCreate && flag)
		{
			WorldAOIMgr.EnqueueDeleteWorldObj(guid);
			m_CreateMonsterUID[0] = 0uL;
		}
	}

	public void Init(EnemyUnitKey key, int specialKiboType, Action<int, int> afterCreateCall, Action<int, int> beforeDestroyCall, ref Action clearCachePos, EAOIItemCreateSource createSource, LoadPriority loadPriority, Func<(bool hasDynamicPriority, LoadPriority value)> getDynamicLoadPriorityFunc)
	{
		m_EnemyUnitKey = key;
		m_CreateSource = createSource;
		m_CheckData.worldMapId = key.ObjID;
		m_CheckData.aoiId = m_sID;
		m_CheckData.specialKiboType = specialKiboType;
		m_CheckData.enemyGroupUUID = EntityManager.GetMonsterUUID(key.ObjID, 0, key.ObjType);
		this.loadPriority = loadPriority;
		this.getDynamicLoadPriorityFunc = getDynamicLoadPriorityFunc;
		EnemyUnit enemyUnit = EnemyGroupUtil.GetEnemyUnit(m_EnemyUnitKey);
		if (enemyUnit != null)
		{
			m_CheckData.configID = enemyUnit.GetConfigId();
			m_CheckData.battleFsmType = enemyUnit.BelongGroup.Config.battleFsmType;
			m_CheckData.spawnerId = enemyUnit.BelongGroup.SpawnerId;
			m_CheckData.defMoveTypeList = enemyUnit.BelongGroup.Config.GetDefaultMoveTypeList();
		}
		m_AfterCreateEntityCallBack = afterCreateCall;
		m_BeforeDestoryEntityCallBack = beforeDestroyCall;
		m_CachePosition = WorldHelper.GetNaNVector3();
		clearCachePos = ClearCachePos;
		DungeonDebugLogMarker.LogIfDungeon("AOIState", "obj:{0} index:{1} sid:{2} entity:{3} state:registered ok:{4} fromServer:{5}", m_EnemyUnitKey.ObjID, m_EnemyUnitKey.ObjIndex, m_sID, m_EntityID, enemyUnit != null, m_IsFromSvrSync);
	}

	public void TryAddBossExcludeRange()
	{
		EnemyUnit enemyUnit = EnemyGroupUtil.GetEnemyUnit(m_EnemyUnitKey);
		if (enemyUnit != null)
		{
			AddBossExcludeRange(enemyUnit.BelongGroup.Config.domainRange);
		}
	}

	public void SetFromSvrSync(bool isFromSvrSync)
	{
		m_IsFromSvrSync = isFromSvrSync;
	}

	public void SetLocalDirectCreate(bool isLocalDirectCreate)
	{
		m_IsLocalDirectCreate = !m_IsFromSvrSync & isLocalDirectCreate;
	}

	public void SetGameType(EEntryType entryType, bool needFromSvrSync)
	{
		m_EntryType = entryType;
		m_NeedFromSvrSync = needFromSvrSync;
	}

	public void SetRecvSvrSync(ESvrObjPresenceState state, bool refresh = false)
	{
		EnemyUnit enemyUnit = EnemyGroupUtil.GetEnemyUnit(m_EnemyUnitKey);
		if (refresh)
		{
			if (enemyUnit != null && m_IsFromSvrSync != enemyUnit.IsFromServerSync)
			{
				SetFromSvrSync(enemyUnit.IsFromServerSync);
			}
			if (enemyUnit != null && m_IsLocalDirectCreate != enemyUnit.IsLocalDirectCreate)
			{
				SetLocalDirectCreate(enemyUnit.IsLocalDirectCreate);
			}
		}
		ESvrObjPresenceState eSvrObjPresenceState = enemyUnit?.GetServerPresenceStateForSync() ?? ESvrObjPresenceState.None;
		DungeonDebugLogMarker.LogIfDungeon("ServerState", "obj:{0} index:{1} sid:{2} entity:{3} state:presence notify:{4} effective:{5} request:{6} agent:{7} ok:true", m_EnemyUnitKey.ObjID, m_EnemyUnitKey.ObjIndex, m_sID, m_EntityID, state, eSvrObjPresenceState, enemyUnit?.ServerPresenceRequestState ?? EEnemyPresenceRequestState.None, enemyUnit?.ServerAgentUid ?? 0);
		m_RecvCreateSuc = eSvrObjPresenceState;
		if (refresh)
		{
			if (eSvrObjPresenceState == ESvrObjPresenceState.Appear && (!m_IsFromSvrSync || IsInAOIRange()))
			{
				CreateEnemy();
			}
			else if (eSvrObjPresenceState == ESvrObjPresenceState.Appear && m_IsFromSvrSync)
			{
				DungeonDebugLogMarker.LogIfDungeon("AOIState", "obj:{0} index:{1} sid:{2} entity:{3} state:waiting ok:true reason:outside_range", m_EnemyUnitKey.ObjID, m_EnemyUnitKey.ObjIndex, m_sID, m_EntityID);
			}
			else if (eSvrObjPresenceState == ESvrObjPresenceState.Disappear && m_EntityID != 0)
			{
				DestroyEnemy(EAOIOutOfRangeReason.Disappear);
			}
		}
	}

	public void CreateMonsterEntity()
	{
		EnemyUnit enemyUnit = EnemyGroupUtil.GetEnemyUnit(m_EnemyUnitKey);
		ESvrObjPresenceState eSvrObjPresenceState = enemyUnit?.GetServerPresenceStateForSync() ?? ESvrObjPresenceState.None;
		if (m_CreateType == EEnemySpecialCreateType.Hero)
		{
			DungeonDebugLogMarker.LogIfDungeon("AOIState", "obj:{0} index:{1} sid:{2} entity:{3} state:create_skipped ok:true reason:hero_uses_info_request", m_EnemyUnitKey.ObjID, m_EnemyUnitKey.ObjIndex, m_sID, m_EntityID);
			return;
		}
		if (m_EntityID > 0)
		{
			DungeonDebugLogMarker.LogIfDungeon("EntityState", "obj:{0} index:{1} sid:{2} entity:{3} state:id_assigned ok:true result:already_exists", m_EnemyUnitKey.ObjID, m_EnemyUnitKey.ObjIndex, m_sID, m_EntityID);
			return;
		}
		if (m_RecvCreateSuc != ESvrObjPresenceState.Appear || eSvrObjPresenceState != ESvrObjPresenceState.Appear)
		{
			DungeonDebugLogMarker.LogIfDungeon("ServerState", "obj:{0} index:{1} sid:{2} entity:{3} state:waiting_presence ok:true notify:{4} effective:{5}", m_EnemyUnitKey.ObjID, m_EnemyUnitKey.ObjIndex, m_sID, m_EntityID, m_RecvCreateSuc, eSvrObjPresenceState);
			return;
		}
		m_RecvCreateSuc = ESvrObjPresenceState.None;
		if (enemyUnit == null)
		{
			DungeonDebugLogMarker.LogIfDungeon("AOIState", "obj:{0} index:{1} sid:{2} entity:{3} state:create_blocked ok:false reason:enemy_unit_missing", m_EnemyUnitKey.ObjID, m_EnemyUnitKey.ObjIndex, m_sID, m_EntityID);
			MJLog.LogError(StringTool.Format("[AOI_DEBUG][AOIItemEnemy]找不到对应EnemyUnit sid:{0} {1}-{2}-{3} {4}", m_sID, m_EnemyUnitKey.ObjType, m_EnemyUnitKey.ObjID, m_EnemyUnitKey.ObjIndex, GetHashCode()));
			return;
		}
		int num;
		if (enemyUnit.ObjType != FightObjType.FOTaskMonster)
		{
			EnemyGroupUnit belongGroup = enemyUnit.BelongGroup;
			num = ((belongGroup != null && belongGroup.belongTaskId > 0) ? 1 : 0);
		}
		else
		{
			num = 1;
		}
		bool flag = (byte)num != 0;
		LoadPriority finalLoadPriority = ((ILoadPriorityAccessor)this).GetFinalLoadPriority(flag ? m_Dist2D : (-1f));
		EntityManager.CreateMonsterData monsterCreateData = enemyUnit.GetMonsterCreateData();
		monsterCreateData.isAOIManaged = true;
		m_EntityID = AOIHelper.CreateMonsterEntity(monsterCreateData, OnMonsterEntityCreateEnd, finalLoadPriority);
		DungeonDebugLogMarker.LogIfDungeon("EntityState", "obj:{0} index:{1} sid:{2} entity:{3} state:id_assigned ok:{4} type:Monster", m_EnemyUnitKey.ObjID, m_EnemyUnitKey.ObjIndex, m_sID, m_EntityID, m_EntityID > 0);
	}

	public EnemyUnitKey GetEnemyUnitKey()
	{
		return m_EnemyUnitKey;
	}

	private void CreateEnemy()
	{
		if (m_EntityID != 0)
		{
			DungeonDebugLogMarker.LogIfDungeon("EntityState", "obj:{0} index:{1} sid:{2} entity:{3} state:id_assigned ok:true result:already_exists", m_EnemyUnitKey.ObjID, m_EnemyUnitKey.ObjIndex, m_sID, m_EntityID);
			return;
		}
		EnemyUnit enemyUnit = EnemyGroupUtil.GetEnemyUnit(m_EnemyUnitKey);
		if (enemyUnit == null)
		{
			DungeonDebugLogMarker.LogIfDungeon("AOIState", "obj:{0} index:{1} sid:{2} entity:{3} state:create_blocked ok:false reason:enemy_unit_missing", m_EnemyUnitKey.ObjID, m_EnemyUnitKey.ObjIndex, m_sID, m_EntityID);
			MJLog.LogError(StringTool.Format("[AOI_DEBUG][AOIItemEnemy]找不到对应EnemyUnit sid:{0} {1}-{2}-{3} {4}", m_sID, m_EnemyUnitKey.ObjType, m_EnemyUnitKey.ObjID, m_EnemyUnitKey.ObjIndex, GetHashCode()));
			return;
		}
		int num;
		if (enemyUnit.ObjType != FightObjType.FOTaskMonster)
		{
			EnemyGroupUnit belongGroup = enemyUnit.BelongGroup;
			num = ((belongGroup != null && belongGroup.belongTaskId > 0) ? 1 : 0);
		}
		else
		{
			num = 1;
		}
		bool flag = (byte)num != 0;
		LoadPriority finalLoadPriority = ((ILoadPriorityAccessor)this).GetFinalLoadPriority(flag ? m_Dist2D : (-1f));
		m_CreateType = enemyUnit.GetSpecialCreateType();
		DungeonDebugLogMarker.LogIfDungeon("AOIState", "obj:{0} index:{1} sid:{2} entity:{3} state:create_enter ok:true createType:{4} fromServer:{5} dist:{6:F2}", m_EnemyUnitKey.ObjID, m_EnemyUnitKey.ObjIndex, m_sID, m_EntityID, m_CreateType, m_IsFromSvrSync, m_CheckData.dist2D);
		if (AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.NestCoop)
		{
			EntityManager.CreateKiBoBossData kiboBossCreateData = enemyUnit.GetKiboBossCreateData();
			m_EntityID = AOIHelper.CreateKiboBossEntity(kiboBossCreateData, OnKiBoBossEntityCreateEnd);
			DungeonDebugLogMarker.LogIfDungeon("EntityState", "obj:{0} index:{1} sid:{2} entity:{3} state:id_assigned ok:{4} type:KiboBoss", m_EnemyUnitKey.ObjID, m_EnemyUnitKey.ObjIndex, m_sID, m_EntityID, m_EntityID > 0);
		}
		else if (m_CreateType == EEnemySpecialCreateType.Hero)
		{
			CSWorldObjAIHeroInfoReq cSWorldObjAIHeroInfoReq = ProtoFactory.Get<CSWorldObjAIHeroInfoReq>();
			cSWorldObjAIHeroInfoReq.enemyPackId = (uint)enemyUnit.EnemyPackId;
			_ = Time.time;
			uint reqEnemyPackId = (uint)enemyUnit.EnemyPackId;
			DungeonDebugLogMarker.LogIfDungeon("ServerState", "obj:{0} index:{1} sid:{2} entity:{3} state:hero_info_queued ok:true enemyPack:{4}", m_EnemyUnitKey.ObjID, m_EnemyUnitKey.ObjIndex, m_sID, m_EntityID, reqEnemyPackId);
			int sId = m_sID;
			AzurWorld.service.net.SendMessage(CSProtoIDType.CSWorldObjAIHeroInfo, cSWorldObjAIHeroInfoReq, (int arg1, object arg2) =>
			{
				if (sId != 0 && sId == m_sID)
				{
					if (!(arg2 is SCWorldObjAIHeroInfoRsp sCWorldObjAIHeroInfoRsp))
					{
						DungeonDebugLogMarker.LogIfDungeon("ServerState", "obj:{0} index:{1} sid:{2} entity:{3} state:hero_info_response ok:false reason:null_response enemyPack:{4}", m_EnemyUnitKey.ObjID, m_EnemyUnitKey.ObjIndex, m_sID, m_EntityID, reqEnemyPackId);
					}
					else if (sCWorldObjAIHeroInfoRsp.enemyPackId != reqEnemyPackId)
					{
						DungeonDebugLogMarker.LogIfDungeon("ServerState", "obj:{0} index:{1} sid:{2} entity:{3} state:hero_info_response ok:false reason:enemy_pack_mismatch requestPack:{4} responsePack:{5}", m_EnemyUnitKey.ObjID, m_EnemyUnitKey.ObjIndex, m_sID, m_EntityID, reqEnemyPackId, sCWorldObjAIHeroInfoRsp.enemyPackId);
					}
					else
					{
						int enemyPackId = (int)sCWorldObjAIHeroInfoRsp.enemyPackId;
						EnemyUnit.CreateHeroData heroCreateData = enemyUnit.GetHeroCreateData(enemyPackId, sCWorldObjAIHeroInfoRsp.uuid);
						m_EntityID = AOIHelper.CreateAvatarHero(0uL, heroCreateData.heroConfigId, heroCreateData.position, heroCreateData.rotation, heroCreateData.championFormationData, null, OnHeroEntityCreateEnd, null, isPhotoHero: false, heroCreateData.aiId, finalLoadPriority, heroCreateData.isAIControl, heroCreateData.objID);
						DungeonDebugLogMarker.LogIfDungeon("EntityState", "obj:{0} index:{1} sid:{2} entity:{3} state:id_assigned ok:{4} type:Hero enemyPack:{5}", m_EnemyUnitKey.ObjID, m_EnemyUnitKey.ObjIndex, m_sID, m_EntityID, m_EntityID > 0, sCWorldObjAIHeroInfoRsp.enemyPackId);
					}
				}
			}, isMask: false);
		}
		else if (m_IsFromSvrSync || m_IsLocalDirectCreate || m_EntryType != EEntryType.Game)
		{
			if (m_IsFromSvrSync)
			{
				ESvrObjPresenceState serverPresenceStateForSync = enemyUnit.GetServerPresenceStateForSync();
				if (serverPresenceStateForSync == ESvrObjPresenceState.Disappear || (!AzurWorld.service.map.IsPreloadObject(enemyUnit.ObjID) && serverPresenceStateForSync != ESvrObjPresenceState.Appear))
				{
					DungeonDebugLogMarker.LogIfDungeon("ServerState", "obj:{0} index:{1} sid:{2} entity:{3} state:presence_blocked ok:false presence:{4} preload:{5}", m_EnemyUnitKey.ObjID, m_EnemyUnitKey.ObjIndex, m_sID, m_EntityID, serverPresenceStateForSync, AzurWorld.service.map.IsPreloadObject(enemyUnit.ObjID));
					return;
				}
			}
			EntityManager.CreateMonsterData monsterCreateData = enemyUnit.GetMonsterCreateData();
			monsterCreateData.isAOIManaged = true;
			m_EntityID = AOIHelper.CreateMonsterEntity(monsterCreateData, OnMonsterEntityCreateEnd, finalLoadPriority);
			DungeonDebugLogMarker.LogIfDungeon("EntityState", "obj:{0} index:{1} sid:{2} entity:{3} state:id_assigned ok:{4} type:Monster source:direct", m_EnemyUnitKey.ObjID, m_EnemyUnitKey.ObjIndex, m_sID, m_EntityID, m_EntityID > 0);
		}
		else
		{
			if (enemyUnit.ServerPresenceRequestState == EEnemyPresenceRequestState.Create)
			{
				DungeonDebugLogMarker.LogIfDungeon("ServerState", "obj:{0} index:{1} sid:{2} entity:{3} requestGuid:{4} state:waiting_response ok:true", m_EnemyUnitKey.ObjID, m_EnemyUnitKey.ObjIndex, m_sID, m_EntityID, m_CreateMonsterUID[0]);
				CreateMonsterEntity();
				return;
			}
			if (m_NeedFromSvrSync)
			{
				DungeonDebugLogMarker.LogIfDungeon("ServerState", "obj:{0} index:{1} sid:{2} entity:{3} state:waiting_presence ok:true reason:need_server_sync", m_EnemyUnitKey.ObjID, m_EnemyUnitKey.ObjIndex, m_sID, m_EntityID);
				return;
			}
			enemyUnit.SetServerPresenceRequestState(EEnemyPresenceRequestState.Create);
			m_CreateMonsterUID[0] = EntityManager.GetMonsterUUID(m_EnemyUnitKey.ObjID, m_EnemyUnitKey.ObjIndex, m_EnemyUnitKey.ObjType);
			ulong num2 = m_CreateMonsterUID[0];
			WorldAOIMgr.AddCreateWorldObj(num2, this);
			DungeonDebugLogMarker.LogIfDungeon("ServerState", "obj:{0} index:{1} sid:{2} entity:{3} requestGuid:{4} state:request_queued ok:true", m_EnemyUnitKey.ObjID, m_EnemyUnitKey.ObjIndex, m_sID, m_EntityID, num2);
			WorldAOIMgr.ChangeCount(add: true, this);
		}
		DungeonDebugLogMarker.LogIfDungeon("Create", "obj:{0} reason:aoi entity:{1} index:{2}", m_EnemyUnitKey.ObjID, m_EntityID, m_EnemyUnitKey.ObjIndex);
		DungeonDebugLogMarker.LogIfDungeon("AOIState", "obj:{0} index:{1} sid:{2} entity:{3} state:create_dispatched ok:true createType:{4}", m_EnemyUnitKey.ObjID, m_EnemyUnitKey.ObjIndex, m_sID, m_EntityID, m_CreateType);
		m_StartLoadDistance = m_CheckData.dist2D;
		m_StartLoadTime = Time.time;
		m_StartLoadFrame = Time.frameCount;
		m_CheckData.entityID = m_EntityID;
	}

	public void SendResult(ulong requestGuid, int errorCode, object msgData)
	{
		EnemyUnitKey enemyUnitKey = m_EnemyUnitKey;
		if (errorCode != 0)
		{
			DungeonDebugLogMarker.LogIfDungeon("ServerState", "obj:{0} index:{1} sid:{2} entity:{3} requestGuid:{4} state:response ok:false reason:error_code errorCode:{5}", enemyUnitKey.ObjID, enemyUnitKey.ObjIndex, m_sID, m_EntityID, requestGuid, errorCode);
			return;
		}
		TryCreateWorldObjRsp tryCreateWorldObjRsp = msgData as TryCreateWorldObjRsp;
		if (tryCreateWorldObjRsp == null && msgData is SCTryCreateWorldObj { objs: not null } sCTryCreateWorldObj)
		{
			foreach (TryCreateWorldObjRsp obj in sCTryCreateWorldObj.objs)
			{
				if (obj.guid == requestGuid)
				{
					tryCreateWorldObjRsp = obj;
					break;
				}
			}
		}
		if (tryCreateWorldObjRsp == null || tryCreateWorldObjRsp.agentUid == 0L || (tryCreateWorldObjRsp.guid != 0L && tryCreateWorldObjRsp.guid != requestGuid))
		{
			DungeonDebugLogMarker.LogIfDungeon("ServerState", "obj:{0} index:{1} sid:{2} entity:{3} requestGuid:{4} state:response ok:false reason:invalid_response responseGuid:{5} agent:{6}", enemyUnitKey.ObjID, enemyUnitKey.ObjIndex, m_sID, m_EntityID, requestGuid, tryCreateWorldObjRsp?.guid ?? 0, tryCreateWorldObjRsp?.agentUid ?? 0);
			return;
		}
		EnemyUnit enemyUnit = EnemyGroupUtil.GetEnemyUnit(enemyUnitKey);
		if (enemyUnit == null)
		{
			DungeonDebugLogMarker.LogIfDungeon("ServerState", "obj:{0} index:{1} sid:{2} entity:{3} requestGuid:{4} state:response ok:false reason:enemy_unit_missing agent:{5}", enemyUnitKey.ObjID, enemyUnitKey.ObjIndex, m_sID, m_EntityID, requestGuid, tryCreateWorldObjRsp.agentUid);
			return;
		}
		if (enemyUnit.IsFromServerSync || enemyUnit.IsLocalDirectCreate || enemyUnit.ServerPresenceRequestState != EEnemyPresenceRequestState.Create)
		{
			DungeonDebugLogMarker.LogIfDungeon("ServerState", "obj:{0} index:{1} sid:{2} entity:{3} requestGuid:{4} state:response_ignored ok:true request:{5} fromServer:{6} localDirect:{7} agent:{8}", enemyUnitKey.ObjID, enemyUnitKey.ObjIndex, m_sID, m_EntityID, requestGuid, enemyUnit.ServerPresenceRequestState, enemyUnit.IsFromServerSync, enemyUnit.IsLocalDirectCreate, tryCreateWorldObjRsp.agentUid);
			return;
		}
		MultipleAoiRecord dt;
		if (enemyUnit.ServerAgentUid != 0L && enemyUnit.ServerAgentUid != tryCreateWorldObjRsp.agentUid)
		{
			DungeonDebugLogMarker.LogIfDungeon("ServerState", "obj:{0} index:{1} sid:{2} entity:{3} state:ack_agent_mismatch ok:false boundAgent:{4} responseAgent:{5}", enemyUnitKey.ObjID, enemyUnitKey.ObjIndex, m_sID, m_EntityID, enemyUnit.ServerAgentUid, tryCreateWorldObjRsp.agentUid);
		}
		else if (enemyUnit.ServerAgentUid == 0L && AzurWorld.service.TryGetMultipleAoiRecord(tryCreateWorldObjRsp.agentUid, out dt))
		{
			enemyUnit.TryApplyServerAppear(tryCreateWorldObjRsp.agentUid);
		}
		DungeonDebugLogMarker.LogIfDungeon("ServerState", "obj:{0} index:{1} sid:{2} entity:{3} requestGuid:{4} state:response_applied ok:true agent:{5} request:{6} note:wait_server_appear", enemyUnitKey.ObjID, enemyUnitKey.ObjIndex, m_sID, m_EntityID, requestGuid, tryCreateWorldObjRsp.agentUid, enemyUnit.ServerPresenceRequestState);
	}

	private void ClearCachePos()
	{
		m_CachePosition = WorldHelper.GetNaNVector3();
	}

	private void ResetAlpha()
	{
		if (m_MonsterEntityHandle != null && m_MonsterEntityHandle.IsValid() && m_IsFadeOut)
		{
			GraduallyFadeArgs graduallyFadeArgs = ClassManager.Get<GraduallyFadeArgs>();
			graduallyFadeArgs.visible = true;
			graduallyFadeArgs.duration = 0.5f;
			m_MonsterEntityHandle.entity.Transmit(ETransmitType.GraduallyFade, graduallyFadeArgs);
			m_IsFadeOut = false;
			graduallyFadeArgs.Free();
		}
	}

	private void DestroyEnemy(EAOIOutOfRangeReason destroyType)
	{
		DungeonDebugLogMarker.LogIfDungeon("Destroy", "obj:{0} reason:aoi type:{1} entity:{2}", m_EnemyUnitKey.ObjID, destroyType, m_EntityID);
		EnemyUnit enemyUnit = EnemyGroupUtil.GetEnemyUnit(m_EnemyUnitKey);
		if (enemyUnit != null && m_sID == enemyUnit.AOIItemSID)
		{
			enemyUnit.SetServerPresenceRequestState(EEnemyPresenceRequestState.Delete);
		}
		WorldAOIMgr.ChangeCount(add: false, this);
		if (Macro.OPEN_ENTITY_REMOVE_LOGERROR)
		{
			MJLog.LogError("[Debug] AOIItemEnemy 删除MonsterEntity [{0}][{1}]", m_EntityID, m_EnemyUnitKey, ELogModule.AOI);
		}
		EntityHandle entity = AOIHelper.GetEntity(m_EntityID);
		if (entity != null && entity.IsValid())
		{
			m_CachePosition = entity.entity.transform.position;
			m_BeforeDestoryEntityCallBack?.Invoke(GetSID(), m_EntityID);
		}
		m_IsFadeOut = false;
		TryRemoveWorldInteractComponent(m_MonsterEntityHandle);
		AOIHelper.RemoveEntityWithEntityId(m_EntityID);
		m_MonsterEntityHandle = null;
		m_EntityID = 0;
		m_CheckData.entityID = m_EntityID;
		m_RecvCreateSuc = ESvrObjPresenceState.None;
	}

	private void RefreshEntityDist()
	{
		Entity entity = m_MonsterEntityHandle?.entity;
		if (entity != null)
		{
			entity.AOIDist2D = m_Dist2D;
			entity.AOIDist3D = m_Dist3D;
			entity.AOIEffectDist2D = m_EffectDist2D;
		}
	}

	private void RefreshCullingMode()
	{
		if (m_MonsterEntityHandle != null && m_MonsterEntityHandle.IsValid())
		{
			PlayableAnimator playableAnimator = m_MonsterEntityHandle.GetEntity<WorldEntity>()?.model?.Get<PlayableAnimator>();
			if (playableAnimator != null)
			{
				playableAnimator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
			}
		}
	}

	private void AddBossExcludeRange(int range)
	{
		if (m_CheckData.battleFsmType == 10 && AzurWorld.proxyCenter.curWorldType == EWorldType.World)
		{
			if (m_ExcludeRangeId > 0)
			{
				AzurWorld.AOI.RemoveExcludeRange(m_ExcludeRangeId);
			}
			m_ExcludeRangeId = AzurWorld.AOI.AddExcludeRange(EAOIExcludeType.Boss, -1, m_Bounds.Pos, range);
		}
	}

	private void RemoveBossExcludeRange()
	{
		if (m_ExcludeRangeId > 0)
		{
			AzurWorld.AOI.RemoveExcludeRange(m_ExcludeRangeId);
			m_ExcludeRangeId = 0;
		}
	}

	private void OnHeroEntityCreateEnd(EntityHandle heroEntityHandle)
	{
		EnemyUnit enemyUnit = EnemyGroupUtil.GetEnemyUnit(m_EnemyUnitKey);
		HeroEntity entity = heroEntityHandle.GetEntity<HeroEntity>();
		int a = enemyUnit?.EnemyPackId ?? 0;
		int valueOrDefault = (entity?.data?.configId).GetValueOrDefault();
		ulong a2 = ((m_CreateMonsterUID != null && m_CreateMonsterUID.Length != 0) ? m_CreateMonsterUID[0] : 0);
		ulong a3 = enemyUnit?.ServerAgentUid ?? 0;
		DungeonDebugLogMarker.LogIfDungeon("EntityState", "obj:{0} index:{1} sid:{2} entity:{3} state:ready ok:true type:Hero loadCost:{4:F3} enemyPack:{5} cfg:{6} requestGuid:{7} agent:{8}", m_EnemyUnitKey.ObjID, m_EnemyUnitKey.ObjIndex, m_sID, entity.data.entityId, Time.time - m_StartLoadTime, a, valueOrDefault, a2, a3);
		entity.model.gameObject.name = $"EnemyGroup{enemyUnit.BelongGroup.GroupID}-index{enemyUnit.ObjIndex}-cfg{entity.data.configId}-entity{entity.data.entityId}-worldmap{enemyUnit.ObjID}-{m_sID}";
		AzurWorld.Instance.SetEntityAttachToNode(heroEntityHandle, "[Node-Enemy]");
		if (!m_CachePosition.IsNaN())
		{
			entity.SetPosition(m_CachePosition);
		}
		m_MonsterEntityHandle = heroEntityHandle;
		m_AfterCreateEntityCallBack?.Invoke(GetSID(), entity.data.entityId);
		RefreshCullingMode();
		RefreshEffectDist();
		WorldAOIMgr.OnEntityCreate(this);
	}

	private void OnMonsterEntityCreateEnd(EntityHandle monsterHandle)
	{
		EnemyUnit enemyUnit = EnemyGroupUtil.GetEnemyUnit(m_EnemyUnitKey);
		MonsterEntity entity = monsterHandle.GetEntity<MonsterEntity>();
		int a = enemyUnit?.EnemyPackId ?? 0;
		int a2 = 0;
		try
		{
			a2 = enemyUnit?.GetConfigId() ?? 0;
		}
		catch
		{
		}
		ulong a3 = ((m_CreateMonsterUID != null && m_CreateMonsterUID.Length != 0) ? m_CreateMonsterUID[0] : 0);
		ulong a4 = enemyUnit?.ServerAgentUid ?? 0;
		DungeonDebugLogMarker.LogIfDungeon("EntityState", "obj:{0} index:{1} sid:{2} entity:{3} state:ready ok:true type:Monster loadCost:{4:F3} enemyPack:{5} cfg:{6} requestGuid:{7} agent:{8}", m_EnemyUnitKey.ObjID, m_EnemyUnitKey.ObjIndex, m_sID, entity.data.entityId, Time.time - m_StartLoadTime, a, a2, a3, a4);
		entity.model.gameObject.name = entity.data.GetWorldName(m_sID);
		AzurWorld.Instance.SetEntityAttachToNode(monsterHandle, "[Node-Enemy]");
		if (!m_CachePosition.IsNaN())
		{
			entity.SetPosition(m_CachePosition);
		}
		m_MonsterEntityHandle = monsterHandle;
		m_AfterCreateEntityCallBack?.Invoke(GetSID(), monsterHandle.entity.data.entityId);
		RefreshCullingMode();
		WorldAOIMgr.ChangeCount(add: true, this);
		WorldAOIMgr.OnEntityCreate(this);
		RefreshEffectDist();
		NotifyMonsterAOILevelChanged(m_AOILevel);
	}

	private void OnKiBoBossEntityCreateEnd(EntityHandle kiBoEntityHandle)
	{
		KiBoBossEntity entity = kiBoEntityHandle.GetEntity<KiBoBossEntity>();
		EnemyUnit enemyUnit = EnemyGroupUtil.GetEnemyUnit(m_EnemyUnitKey);
		int a = enemyUnit?.EnemyPackId ?? 0;
		int valueOrDefault = (entity?.data?.configId).GetValueOrDefault();
		ulong a2 = ((m_CreateMonsterUID != null && m_CreateMonsterUID.Length != 0) ? m_CreateMonsterUID[0] : 0);
		ulong a3 = enemyUnit?.ServerAgentUid ?? 0;
		DungeonDebugLogMarker.LogIfDungeon("EntityState", "obj:{0} index:{1} sid:{2} entity:{3} state:ready ok:true type:KiboBoss loadCost:{4:F3} enemyPack:{5} cfg:{6} requestGuid:{7} agent:{8}", m_EnemyUnitKey.ObjID, m_EnemyUnitKey.ObjIndex, m_sID, entity.data.entityId, Time.time - m_StartLoadTime, a, valueOrDefault, a2, a3);
		entity.model.gameObject.name = $"EnemyGroup{enemyUnit.BelongGroup.GroupID}-index{enemyUnit.ObjIndex}-cfg{entity.data.configId}-entity{entity.data.entityId}-worldmap{enemyUnit.ObjID}-{m_sID}";
		AzurWorld.Instance.SetEntityAttachToNode(kiBoEntityHandle, "[Node-Enemy]");
		if (!m_CachePosition.IsNaN())
		{
			entity.SetPosition(m_CachePosition);
		}
		m_MonsterEntityHandle = kiBoEntityHandle;
		m_AfterCreateEntityCallBack?.Invoke(GetSID(), kiBoEntityHandle.entity.data.entityId);
		RefreshCullingMode();
		WorldAOIMgr.ChangeCount(add: true, this);
		WorldAOIMgr.OnEntityCreate(this);
		RefreshEffectDist();
	}
}
