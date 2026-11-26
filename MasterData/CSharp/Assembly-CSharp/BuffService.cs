using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.World.Service;
using Gameplay.Modules.BigWorld.Core.Enum;
using Gameplay.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using Protocal.ProtoID;
using Unity.Profiling;
using UnityEngine;

public class BuffService : BaseService, IServiceUpdate, IService
{
	private enum EElementSyncInfoOp
	{
		None,
		Add,
		Del
	}

	private struct ElementSyncInfo
	{
		public SCElementInfo info;

		public ulong opTime;

		public EElementSyncInfoOp opType;
	}

	private const int MaxIndex = 65535;

	private bool m_HasTime;

	private static readonly ProfilerMarker Total = new ProfilerMarker("BuffService.MultipleSyncElement");

	private static int m_RandomSeed;

	private static MyRandom m_Random = MyRandom.New(0);

	private static int m_TimeIndex;

	private static int m_ElementIndex;

	public static EntityCacheElements EntityCacheElements = new EntityCacheElements();

	public static Dictionary<ulong, IElement> ElementMap = new Dictionary<ulong, IElement>();

	private static Dictionary<ulong, List<ElementSyncInfo>> ElementSyncCaches = new Dictionary<ulong, List<ElementSyncInfo>>();

	public float updateFrequency => 30f;

	private static long m_playerId => AzurWorld.playerMgr.myPlayerId;

	public override void InitService()
	{
		AddNetListener(CSProtoIDType.CSProtoRandomSeedSync, RandomSeedSync);
		AddNetListener(CSProtoIDType.CSProtoServerElementSync, ServerElementSync);
		AddNetListener(CSProtoIDType.CSProtoElementSync, OnServerElementSync);
		AddNetListener(CSProtoIDType.CSProtoWorldMapSync, OnWorldMapSync);
		EntityManager.entityOnBornHandler.Add(OnEntityBorn);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnServerTimeSync, OnServerTimeSync);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.HeroAddPlayer, OnHeroAddPlayer);
		ProtoFactory.SetTypeCap<BufChgInfo>(3000);
		ProtoFactory.SetTypeCap<BuffInfo>(3000);
		ProtoFactory.SetTypeCap<BattleVerifyInfo>(3000);
	}

	public override void Dispose()
	{
		base.Dispose();
		EntityManager.entityOnBornHandler.Remove(OnEntityBorn);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnServerTimeSync, OnServerTimeSync);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.HeroAddPlayer, OnHeroAddPlayer);
	}

	public void OnUpdate(float deltaTme)
	{
	}

	public void ClearPauseData()
	{
	}

	private void OnServerTimeSync(EWorldEvent et, VarList data)
	{
		if (!m_HasTime)
		{
			m_HasTime = true;
			m_TimeIndex = (int)(TimeUtility.Now / 2.0 % 65535.0);
		}
	}

	private void OnWorldMapSync(int errorCode, object msgData)
	{
		if (msgData is WorldMapNotify { mapInfo: { mapEle: { } mapEle } })
		{
			WorldBuffManager.UpdateMapElements(mapEle.monsterEle, mapEle.heroEle, mapEle.petEle);
		}
	}

	public static ulong CovertUidToFightUid(ulong uid)
	{
		using (new ProfilerScopeName("BuffService.CovertUidToFightUid"))
		{
			if (uid == (ulong)m_playerId)
			{
				return EntityManager.GetUUID(0, (int)uid, 0, FightObjType.FOPlayer);
			}
			return uid;
		}
	}

	public static ulong CoveFightUidToUid(ulong uid)
	{
		if (EntityManager.GetFightObjType(uid) == FightObjType.FOPlayer)
		{
			return uid & 0xFFFFFFFFu;
		}
		return uid;
	}

	public static ulong BuildSourceParam(ElemSourceBehaviorType sourceType, int value)
	{
		return ((ulong)(uint)sourceType << 32) | (uint)value;
	}

	public void AddCachedElementInfo(BufChgInfo bufChgInfo)
	{
		EntityHandle aliveEntityByUUIDFast = EntityManager.GetAliveEntityByUUIDFast(bufChgInfo.buff.attackerId);
		EntityHandle aliveEntityByUUIDFast2 = EntityManager.GetAliveEntityByUUIDFast(bufChgInfo.buff.executorId);
		if (aliveEntityByUUIDFast != null && aliveEntityByUUIDFast2 != null)
		{
			MultipleSyncElementNtf(bufChgInfo);
		}
		else
		{
			EntityCacheElements.AddElementInfo(bufChgInfo);
		}
	}

	public void ReqHeroGradeElement(ulong uuid)
	{
		CSRepeatedUint64 cSRepeatedUint = ProtoFactory.Get<CSRepeatedUint64>();
		cSRepeatedUint.u64s = new ulong[1] { uuid };
		NetManager.SendMessage(CSProtoIDType.CSProtoRequestHeroElement, cSRepeatedUint);
	}

	private void OnEntityBorn(EntityHandle handle)
	{
		if (handle == null || !handle.IsValid() || !(handle.entity is AliveEntity))
		{
			return;
		}
		try
		{
			EntityCacheElements.TryExecute(handle);
		}
		catch (Exception ex)
		{
			MJLog.LogError("[ElementReplay] 缓存元素注入异常\n{0}", ex.ToString(), ELogModule.ServiceProxy);
		}
	}

	private void OnHeroAddPlayer(EWorldEvent et, VarList data)
	{
		EntityHandle aliveEntity = EntityManager.GetAliveEntity(data.GetInt(0));
		if (!(aliveEntity?.entity is AliveEntity aliveEntity2) || !ElementSyncCaches.TryGetValue(aliveEntity2.data.UUID, out var value) || value.Count <= 0)
		{
			return;
		}
		value.Sort((ElementSyncInfo a, ElementSyncInfo b) => a.opTime.CompareTo(b.opTime));
		for (int num = 0; num < value.Count; num++)
		{
			SCElementInfo info = value.get_Item(num).info;
			switch (value.get_Item(num).opType)
			{
			case EElementSyncInfoOp.Add:
			{
				ConfigObject element = SkillConfigManager.GetElement((int)info.elementConfId);
				if (!(element == null))
				{
					EntityHandle aliveEntityByUUIDFast = EntityManager.GetAliveEntityByUUIDFast(info.attackerId);
					EntityHandle aliveEntityByUUIDFast2 = EntityManager.GetAliveEntityByUUIDFast(info.creatorId);
					IElement element2 = ElementRuntimeTypeMap.ParseToElement(element);
					CustomBattleVerifyInfo verifyInfo = new CustomBattleVerifyInfo
					{
						skillVerifyType = info.verifySourceType,
						source_id = (long)info.sourceId
					};
					element2.uniqueId = info.elementGuid;
					element2?.SetExecutor(aliveEntityByUUIDFast, aliveEntity, aliveEntityByUUIDFast2);
					element2?.Parse(element, SkillSourceStruct.s_default, verifyInfo);
					aliveEntity2.Execute(element2);
				}
				break;
			}
			case EElementSyncInfoOp.Del:
				AliveElementSystem.FreeElementByUniqueID(info.elementGuid, aliveEntity2.data.entityId, (int)info.numberLayers);
				break;
			}
		}
		ElementSyncCaches.get_Item(aliveEntity2.data.UUID).Clear();
		ElementSyncCaches.Remove(aliveEntity2.data.UUID);
	}

	private void RandomSeedSync(int arg1, object arg2)
	{
		if (arg2 is SCRandomSeedSync sCRandomSeedSync)
		{
			m_RandomSeed = (int)sCRandomSeedSync.seed;
			m_Random = MyRandom.New(m_RandomSeed);
		}
	}

	public void OnAddBuffInfoSync(BufChgInfo data)
	{
		data.buff.attackerId = CoveFightUidToUid(data.buff.attackerId);
		data.buff.executorId = CoveFightUidToUid(data.buff.executorId);
		data.buff.sourceId = CoveFightUidToUid(data.buff.sourceId);
		data.buff.creatorId = CoveFightUidToUid(data.buff.creatorId);
		AliveEntity aliveEntityByUUID = BaseService.GetAliveEntityByUUID(data.buff.attackerId);
		AliveEntity aliveEntityByUUID2 = BaseService.GetAliveEntityByUUID(data.buff.executorId);
		AliveEntity aliveEntityByUUID3 = BaseService.GetAliveEntityByUUID(data.buff.creatorId);
		if (aliveEntityByUUID2 == null || aliveEntityByUUID == null)
		{
			EntityCacheElements.AddElementInfo(data);
		}
		else if (aliveEntityByUUID2.data.playerNetworkState == EPlayerNetworkState.LocalControlled)
		{
			CollisionInfo collisionInfo = new CollisionInfo
			{
				entity = aliveEntityByUUID2.BindHandle,
				collider = CollisionManager.GetColliderByIndex(aliveEntityByUUID2.BindHandle, (int)data.buff.colliderIndex),
				point = data.buff.colliderPoint.ToClientPos(),
				collisionType = (PreciseCollisionType)data.buff.collisionType
			};
			AttackPointInfo attackPointInfo = new AttackPointInfo
			{
				attackPoint = (data.buff.attackPoint?.ToClientPos() ?? Vector3.zero),
				attackDir = (data.buff.attackDir?.ToClientDir() ?? Vector3.zero)
			};
			ulong customReboundId = data.buff.customReboundId;
			uint customReboundType = data.buff.customReboundType;
			AliveElementSystem.InjectElement((int)data.buff.cfgId, (int)data.buff.fromParams, aliveEntityByUUID?.data.entityId ?? 0, aliveEntityByUUID2.data.entityId, new AddElementStruct((int)data.buff.layer, isRemote: false, data.buff.removeWhenSwitchClient, data.uniqueId, data.parentUniqueId, collisionInfo, attackPointInfo, 0f, customReboundId, customReboundType), new CustomBattleVerifyInfo
			{
				battleIndex = data.verifyInfo.battleIndex,
				relatedIndex = data.verifyInfo.relatedIndex,
				skillVerifyType = data.verifyInfo.sourceType,
				source_id = data.verifyInfo.sourceId,
				opTime = data.verifyInfo.opTime
			}, data.buff.entrys, (aliveEntityByUUID3?.data?.entityId).GetValueOrDefault(), data.buff.linkNodes, (int)data.buff.currentLinkId, data.buff.sourceBehaviorId, (int)data.buff.skillIndex);
		}
	}

	private void ServerElementSync(int _code, object _obj)
	{
		using (new ProfilerScopeName("BuffService.ServerElementSync"))
		{
			if (!(_obj is SCServerElementSync sCServerElementSync))
			{
				return;
			}
			if (sCServerElementSync.forceSync)
			{
				WorldBuffManager.ClearPlayerElementData();
				if (EntityManager.MainPlayer != null)
				{
					EntityManager.MainPlayer.GetEntity<AliveEntity>()?.Transmit(ETransmitType.FreeAllElement, null);
				}
			}
			foreach (ServerElementInfo delElement in sCServerElementSync.delElements)
			{
				AliveEntity aliveEntityByUUID = BaseService.GetAliveEntityByUUID(delElement.executorId);
				if (aliveEntityByUUID is PlayerEntity)
				{
					WorldBuffManager.RemovePlayerElementData((int)delElement.elementConfId);
					AliveElementSystem.FreeElementByConfigID((int)delElement.elementConfId, aliveEntityByUUID.data.entityId);
				}
			}
			foreach (ServerElementInfo element in sCServerElementSync.elements)
			{
				AliveEntity aliveEntityByUUID2 = BaseService.GetAliveEntityByUUID(element.executorId);
				if (aliveEntityByUUID2 is PlayerEntity)
				{
					WorldBuffManager.AddPlayerElementData((int)element.elementConfId, (int)element.numberLayers);
					AliveElementSystem.InjectElement((int)element.elementConfId, 0, aliveEntityByUUID2.data.entityId, aliveEntityByUUID2.data.entityId, new AddElementStruct((int)element.numberLayers, isRemote: false, removeOnSwitchClient: false, 0uL, 0uL, default, default, -1f, 0uL), new CustomBattleVerifyInfo
					{
						relatedIndex = 0uL,
						skillVerifyType = SkillVerifyType.SkillVerifyTypeSystem,
						source_id = 8L,
						opTime = (ulong)TimeUtility.NowMillisecond
					}, null, 0, null, 0, 0uL);
				}
			}
		}
	}

	public static int RandomRange(IElement element, int min, int max)
	{
		if (!Macro.IsBattleSimulator && element.executor.entity.data is AliveData { UUID: not 0uL })
		{
			return m_Random.Next(min, max);
		}
		return RandomUtility.Range(min, max);
	}

	public static void ClearHitRecord(ulong targetId, ulong sourceId)
	{
		BufChgInfo bufChgInfo = ProtoFactory.Get<BufChgInfo>();
		bufChgInfo.tarId = targetId;
		bufChgInfo.op = BuffOperator.BuffOpeCleanData;
		bufChgInfo.opParams = new ulong[1] { sourceId };
		BattleService.AddBuffInfo(bufChgInfo);
	}

	private static void BuffMask(BuffInfo buffInfo, BuffInfoMask buffInfoMask)
	{
		buffInfo.SetBuffMask(buffInfo.buffMask |= (uint)(1 << (int)buffInfoMask));
	}

	public static void MultipleSyncElement(int _op, IElement element)
	{
		using (new ProfilerScopeName("BuffService.MultipleSyncElementFull"))
		{
			using (new ProfilerScope(Total))
			{
				if (element.isRemote || element.executor == null || !element.executor.IsValid() || !(element.executor.entity.data is AliveData { UUID: not 0uL } aliveData) || (_op == 1 && element.elementVerifyInfo.skillVerifyType == SkillVerifyType.SkillVerifyTypeSAdd) || (_op == 1 && (element.attacker == null || !element.attacker.IsValid())) || !aliveData.isMainControl)
				{
					return;
				}
				using (new ProfilerScopeName("BuffService.MultipleSyncElement.log"))
				{
				}
				using (new ProfilerScopeName("BuffService.MultipleSyncElement"))
				{
					BufChgInfo bufChgInfo;
					using (new ProfilerScopeName("BS.MSE.getBufChg"))
					{
						bufChgInfo = ProtoFactory.Get<BufChgInfo>();
					}
					bufChgInfo.tarId = CovertUidToFightUid(aliveData.UUID);
					bufChgInfo.op = (BuffOperator)_op;
					bufChgInfo.uniqueId = element.uniqueId;
					using (new ProfilerScopeName("BS.MSE.setIds"))
					{
						bufChgInfo.SetParentUniqueId(element.parentUniqueId);
						bufChgInfo.buff = ProtoFactory.Get<BuffInfo>();
						bufChgInfo.buff.removeWhenSwitchClient = element.RemoveWhenSwitchClient;
						bufChgInfo.buff.SetExecutorId(CovertUidToFightUid(aliveData.UUID));
						bufChgInfo.buff.SetAttackerId(CovertUidToFightUid((element.attacker?.entity?.data as AliveData)?.UUID ?? 0));
						bufChgInfo.buff.SetSourceId(CovertUidToFightUid((element.source?.entity?.data as AliveData)?.UUID ?? 0));
						bufChgInfo.buff.SetCreatorId(CovertUidToFightUid((element.creator?.entity?.data as AliveData)?.UUID ?? 0));
						bufChgInfo.buff.SetSourceBehaviorId(element.sourceParam);
						if (element.creator != null && element.creator.IsValid() && element.creator?.entity?.data as AliveData is BulletData bulletData)
						{
							bufChgInfo.buff.SetBulletConfigId(bulletData.bulletConfig.bulletId);
						}
					}
					ulong num = (ulong)TimeUtility.NowMillisecond;
					using (new ProfilerScopeName("BS.MSE.opSwitch"))
					{
						switch (bufChgInfo.op)
						{
						case BuffOperator.BuffOpeAdd:
						{
							bufChgInfo.buff.cfgId = (uint)element.elementConfigId;
							bufChgInfo.buff.beginTime = num;
							if (element.totalTime > 0f)
							{
								bufChgInfo.buff.totalTime = (ulong)(element.totalTime * 1000f);
							}
							bufChgInfo.buff.layer = (uint)element.numberLayers;
							bufChgInfo.buff.fromType = 1u;
							bufChgInfo.buff.fromParams = (uint)element.skillId;
							bufChgInfo.buff.skillIndex = (uint)element.skillIndex;
							bufChgInfo.verifyInfo = ProtoFactory.Get<BattleVerifyInfo>();
							bufChgInfo.verifyInfo.battleIndex = element.elementVerifyInfo.battleIndex;
							bufChgInfo.verifyInfo.SetRelatedIndex(element.elementVerifyInfo.relatedIndex);
							bufChgInfo.verifyInfo.sourceType = element.elementVerifyInfo.skillVerifyType;
							bufChgInfo.verifyInfo.sourceId = element.elementVerifyInfo.source_id;
							bufChgInfo.verifyInfo.opTime = num;
							ServiceProxy.Instance.Get<BattleVerifyService>().LogAddElementVerifyInfo(bufChgInfo.buff.cfgId, element.elementVerifyInfo);
							if (AzurWorld.Instance.IsMulitPlayerOnlineMode)
							{
								element.CollectAttributeEntries(bufChgInfo.buff.entrys);
							}
							CollisionInfo currentCollisionInfo = element.GetCurrentCollisionInfo();
							if (currentCollisionInfo.IsValid())
							{
								bufChgInfo.buff.collisionType = (uint)currentCollisionInfo.collisionType;
								bufChgInfo.buff.colliderIndex = (uint)currentCollisionInfo.GetColliderIndex();
								bufChgInfo.buff.colliderPoint = currentCollisionInfo.point.ToServerPos();
							}
							if (element is DamageElementBase damageElementBase2)
							{
								bufChgInfo.buff.damageCriPct = (uint)damageElementBase2.criticalRandom;
								if (aliveData is MonsterData monsterData4 && monsterData4.controlProperty.inWeakState)
								{
									BuffMask(bufChgInfo.buff, BuffInfoMask.BuffInfoMaskIsBreak);
								}
							}
							break;
						}
						case BuffOperator.BuffOpeDotDoExecute:
							if (element is DotDamageElement dotDamageElement)
							{
								bufChgInfo.buff.damageCriPct = (uint)dotDamageElement.criticalRandom;
								bufChgInfo.opParams = new ulong[1] { dotDamageElement.executeCount };
								if (aliveData is MonsterData monsterData2 && monsterData2.controlProperty.inWeakState)
								{
									BuffMask(bufChgInfo.buff, BuffInfoMask.BuffInfoMaskIsBreak);
								}
							}
							break;
						case BuffOperator.BuffOpeDotDoEnd:
							if (element is DotDamageElement dotDamageElement2)
							{
								bufChgInfo.buff.damageCriPct = (uint)dotDamageElement2.criticalRandom;
								if (aliveData is MonsterData monsterData3 && monsterData3.controlProperty.inWeakState)
								{
									BuffMask(bufChgInfo.buff, BuffInfoMask.BuffInfoMaskIsBreak);
								}
							}
							break;
						case BuffOperator.BuffOpeDel:
							bufChgInfo.verifyInfo = ProtoFactory.Get<BattleVerifyInfo>();
							bufChgInfo.verifyInfo.SetRelatedIndex(element.elementVerifyInfo.battleIndex);
							bufChgInfo.verifyInfo.opTime = num;
							break;
						case BuffOperator.BuffOpeChg:
							bufChgInfo.buff.layer = (uint)element.numberLayers;
							if (AzurWorld.Instance.IsMulitPlayerOnlineMode)
							{
								element.CollectAttributeEntries(bufChgInfo.buff.entrys);
							}
							break;
						case BuffOperator.BuffOpeCombine:
							bufChgInfo.buff.cfgId = (uint)element.elementConfigId;
							bufChgInfo.buff.beginTime = num;
							if (element.totalTime > 0f)
							{
								bufChgInfo.buff.totalTime = (ulong)(element.totalTime * 1000f);
							}
							bufChgInfo.buff.layer = (uint)element.numberLayers;
							bufChgInfo.buff.fromType = 1u;
							bufChgInfo.buff.fromParams = (uint)element.skillId;
							bufChgInfo.buff.skillIndex = (uint)element.skillIndex;
							bufChgInfo.verifyInfo = ProtoFactory.Get<BattleVerifyInfo>();
							bufChgInfo.verifyInfo.battleIndex = element.elementVerifyInfo.battleIndex;
							bufChgInfo.verifyInfo.SetRelatedIndex(element.elementVerifyInfo.relatedIndex);
							bufChgInfo.verifyInfo.sourceType = element.elementVerifyInfo.skillVerifyType;
							bufChgInfo.verifyInfo.sourceId = element.elementVerifyInfo.source_id;
							bufChgInfo.verifyInfo.opTime = num;
							if (element is DamageElementBase damageElementBase)
							{
								bufChgInfo.buff.damageCriPct = (uint)damageElementBase.criticalRandom;
								if (aliveData is MonsterData monsterData && monsterData.controlProperty.inWeakState)
								{
									BuffMask(bufChgInfo.buff, BuffInfoMask.BuffInfoMaskIsBreak);
								}
							}
							break;
						case BuffOperator.BuffOpeRND:
							bufChgInfo.verifyInfo = ProtoFactory.Get<BattleVerifyInfo>();
							bufChgInfo.verifyInfo.SetRelatedIndex(element.elementVerifyInfo.battleIndex);
							bufChgInfo.verifyInfo.opTime = num;
							break;
						case BuffOperator.BuffOpeLOG:
						case BuffOperator.BuffOpeCleanData:
							break;
						}
					}
					BattleService.AddBuffInfo(bufChgInfo);
				}
			}
		}
	}

	public void MultipleSyncElementNtf(BufChgInfo bufChgInfo)
	{
		bufChgInfo.buff.attackerId = CoveFightUidToUid(bufChgInfo.buff.attackerId);
		bufChgInfo.buff.executorId = CoveFightUidToUid(bufChgInfo.buff.executorId);
		bufChgInfo.buff.sourceId = CoveFightUidToUid(bufChgInfo.buff.sourceId);
		bufChgInfo.buff.creatorId = CoveFightUidToUid(bufChgInfo.buff.creatorId);
		AliveEntity aliveEntityByUUID = BaseService.GetAliveEntityByUUID(bufChgInfo.buff.executorId);
		if (aliveEntityByUUID == null)
		{
			EntityCacheElements.AddElementInfo(bufChgInfo);
			return;
		}
		AliveEntity aliveEntityByUUID2 = BaseService.GetAliveEntityByUUID(bufChgInfo.buff.attackerId);
		if (bufChgInfo.op == BuffOperator.BuffOpeAdd && aliveEntityByUUID2 == null)
		{
			EntityCacheElements.AddElementInfo(bufChgInfo);
		}
		else
		{
			MultipleSyncElementNtf(aliveEntityByUUID, aliveEntityByUUID2, bufChgInfo);
		}
	}

	public static void MultipleSyncElementNtf(AliveEntity executor, AliveEntity attacker, BufChgInfo bufChgInfo)
	{
		switch (bufChgInfo.op)
		{
		case BuffOperator.BuffOpeAdd:
			using (new ProfilerScopeName("BuffService.BuffOpeAdd"))
			{
				CollisionInfo collisionInfo = new CollisionInfo
				{
					entity = executor.BindHandle,
					collider = CollisionManager.GetColliderByIndex(executor.BindHandle, (int)bufChgInfo.buff.colliderIndex),
					point = bufChgInfo.buff.colliderPoint.ToClientPos(),
					collisionType = (PreciseCollisionType)bufChgInfo.buff.collisionType
				};
				AttackPointInfo attackPointInfo = new AttackPointInfo
				{
					attackPoint = (bufChgInfo.buff.attackPoint?.ToClientPos() ?? Vector3.zero),
					attackDir = (bufChgInfo.buff.attackDir?.ToClientDir() ?? Vector3.zero)
				};
				double nowMillisecond = TimeUtility.NowMillisecond;
				float num = (float)((nowMillisecond > (double)bufChgInfo.buff.beginTime) ? (nowMillisecond - (double)bufChgInfo.buff.beginTime) : 0.0) / 1000f;
				if (bufChgInfo.buff.pauseTime != 0)
				{
					float num2 = (float)bufChgInfo.buff.pauseTime / 1000f;
					num = Mathf.Abs(num - num2);
				}
				AliveElementSystem.InjectElement((int)bufChgInfo.buff.cfgId, (int)bufChgInfo.buff.fromParams, attacker?.data.entityId ?? 0, executor.data.entityId, new AddElementStruct((int)bufChgInfo.buff.layer, isRemote: true, bufChgInfo.buff.removeWhenSwitchClient, bufChgInfo.uniqueId, bufChgInfo.parentUniqueId, collisionInfo, attackPointInfo, num, bufChgInfo.buff.customReboundId, bufChgInfo.buff.customReboundType), CustomBattleVerifyInfo.s_null, bufChgInfo.buff.entrys, 0, bufChgInfo.buff.linkNodes, (int)bufChgInfo.buff.currentLinkId, bufChgInfo.buff.sourceBehaviorId, (int)bufChgInfo.buff.skillIndex);
				break;
			}
		case BuffOperator.BuffOpeDel:
			using (new ProfilerScopeName("BuffService.BuffOpeDel"))
			{
				AliveElementSystem.FreeElementByUniqueID(bufChgInfo.uniqueId, executor.data.entityId);
				break;
			}
		case BuffOperator.BuffOpeChg:
			using (new ProfilerScopeName("BuffService.BuffOpeChg"))
			{
				AliveElementSystem.ChangeElementNumberLayers(executor.BindHandle, bufChgInfo.uniqueId, (int)bufChgInfo.buff.layer, bufChgInfo.buff.entrys);
				break;
			}
		case BuffOperator.BuffOpeDotDoExecute:
		{
			ulong[] opParams = bufChgInfo.opParams;
			if (opParams != null && opParams.Length != 0)
			{
				AliveElementSystem.ExecuteRemoteDotDamage(executor.BindHandle, bufChgInfo.uniqueId, opParams[0]);
			}
			break;
		}
		case BuffOperator.BuffOpeDotDoEnd:
			AliveElementSystem.ExecuteRemoteDotDamage(executor.BindHandle, bufChgInfo.uniqueId);
			break;
		case BuffOperator.BuffOpeCombine:
			AliveElementSystem.ChangeElementTotalTime(executor.BindHandle, bufChgInfo.uniqueId, bufChgInfo.buff.totalTime);
			break;
		case BuffOperator.BuffOpeRND:
		case BuffOperator.BuffOpeLOG:
		case BuffOperator.BuffOpeCleanData:
			break;
		}
	}

	public static void AddRemoteElement(IElement element)
	{
		BufChgInfo bufChgInfo = ProtoFactory.Get<BufChgInfo>();
		bufChgInfo.buff = ProtoFactory.Get<BuffInfo>();
		bufChgInfo.buff.cfgId = (uint)element.elementConfigId;
		bufChgInfo.buff.SetAttackerId(CovertUidToFightUid((element.attacker?.entity?.data as AliveData)?.UUID ?? 0));
		bufChgInfo.buff.SetExecutorId(CovertUidToFightUid((element.executor?.entity?.data as AliveData)?.UUID ?? 0));
		bufChgInfo.buff.SetSourceId(CovertUidToFightUid((element.source?.entity?.data as AliveData)?.UUID ?? 0));
		bufChgInfo.buff.SetCreatorId(CovertUidToFightUid((element.creator?.entity?.data as AliveData)?.UUID ?? 0));
		bufChgInfo.SetTarId(CovertUidToFightUid((element.executor?.entity?.data as AliveData)?.UUID ?? 0));
		bufChgInfo.buff.fromType = 1u;
		bufChgInfo.buff.fromParams = (uint)element.skillId;
		bufChgInfo.buff.skillIndex = (uint)element.skillIndex;
		bufChgInfo.buff.layer = (uint)element.numberLayers;
		element.CollectAttributeEntries(bufChgInfo.buff.entrys);
		if (element.customReboundId != 0)
		{
			bufChgInfo.buff.SetCustomReboundId(element.customReboundId);
			bufChgInfo.buff.SetCustomReboundType(element.customReboundType);
		}
		if (element is DamageElement damageElement)
		{
			bufChgInfo.buff.damageCriPct = (uint)damageElement.criticalRandom;
		}
		CollisionInfo currentCollisionInfo = element.GetCurrentCollisionInfo();
		bufChgInfo.buff.collisionType = (uint)currentCollisionInfo.collisionType;
		bufChgInfo.buff.colliderIndex = (uint)currentCollisionInfo.GetColliderIndex();
		bufChgInfo.uniqueId = element.uniqueId;
		bufChgInfo.SetParentUniqueId(element.parentUniqueId);
		AttackPointInfo currentAttackPointInfo = element.GetCurrentAttackPointInfo();
		if (currentAttackPointInfo.attackPoint != Vector3.zero)
		{
			bufChgInfo.buff.attackPoint = currentAttackPointInfo.attackPoint.ToServerPos();
			bufChgInfo.buff.attackDir = currentAttackPointInfo.attackDir.ToServerDir();
		}
		bufChgInfo.buff.colliderPoint = currentCollisionInfo.point.ToServerPos();
		bufChgInfo.verifyInfo = ProtoFactory.Get<BattleVerifyInfo>();
		bufChgInfo.verifyInfo.battleIndex = element.elementVerifyInfo.battleIndex;
		bufChgInfo.verifyInfo.SetRelatedIndex(element.elementVerifyInfo.relatedIndex);
		bufChgInfo.verifyInfo.sourceType = element.elementVerifyInfo.skillVerifyType;
		bufChgInfo.verifyInfo.sourceId = element.elementVerifyInfo.source_id;
		bufChgInfo.verifyInfo.opTime = element.elementVerifyInfo.opTime;
		bufChgInfo.op = BuffOperator.BuffOpeRemoteAdd;
		BattleService.AddBuffInfo(bufChgInfo);
	}

	public static void BroadcastBuffOpeDel(ulong uniqueId, ulong executorUUID)
	{
		if (uniqueId != 0L && executorUUID != 0L)
		{
			BufChgInfo bufChgInfo = ProtoFactory.Get<BufChgInfo>();
			bufChgInfo.buff = ProtoFactory.Get<BuffInfo>();
			bufChgInfo.SetTarId(CovertUidToFightUid(executorUUID));
			bufChgInfo.buff.SetExecutorId(CovertUidToFightUid(executorUUID));
			bufChgInfo.uniqueId = uniqueId;
			bufChgInfo.op = BuffOperator.BuffOpeDel;
			BattleService.AddBuffInfo(bufChgInfo);
		}
	}

	public ulong GetElementIndex()
	{
		if (m_ElementIndex == 65535)
		{
			m_ElementIndex = 0;
			m_TimeIndex++;
			if (m_TimeIndex == 65535)
			{
				m_TimeIndex = 0;
			}
		}
		m_ElementIndex++;
		return ((ulong)AzurWorld.playerMgr.myPlayerId << 32) | (ulong)((long)m_TimeIndex << 16) | (ulong)m_ElementIndex;
	}

	private void OnServerElementSync(int code, object obj)
	{
		if (!(obj is SCElementSync sCElementSync))
		{
			return;
		}
		bool flag = sCElementSync.reason == ElementSyncReason.ESREnterMap;
		foreach (SCElementInfo delElement in sCElementSync.delElements)
		{
			EntityHandle aliveEntityByUUIDFast = EntityManager.GetAliveEntityByUUIDFast(delElement.executorId);
			if (flag || aliveEntityByUUIDFast == null)
			{
				if (!ElementSyncCaches.ContainsKey(delElement.executorId))
				{
					ElementSyncCaches.Add(delElement.executorId, new List<ElementSyncInfo>());
				}
				ElementSyncInfo item = new ElementSyncInfo
				{
					info = delElement,
					opTime = (ulong)TimeUtility.NowMillisecond,
					opType = EElementSyncInfoOp.Del
				};
				ElementSyncCaches.get_Item(delElement.executorId).Add(item);
			}
			else
			{
				AliveElementSystem.FreeElementByUniqueID(delElement.elementGuid, aliveEntityByUUIDFast.entity.data.entityId, (int)delElement.numberLayers);
			}
		}
		foreach (SCElementInfo addElement in sCElementSync.addElements)
		{
			EntityHandle aliveEntityByUUIDFast2 = EntityManager.GetAliveEntityByUUIDFast(addElement.executorId);
			if (flag || aliveEntityByUUIDFast2 == null)
			{
				if (!ElementSyncCaches.ContainsKey(addElement.executorId))
				{
					ElementSyncCaches.Add(addElement.executorId, new List<ElementSyncInfo>());
				}
				ElementSyncInfo item2 = new ElementSyncInfo
				{
					info = addElement,
					opTime = (ulong)TimeUtility.NowMillisecond,
					opType = EElementSyncInfoOp.Add
				};
				ElementSyncCaches.get_Item(addElement.executorId).Add(item2);
				continue;
			}
			ConfigObject element = SkillConfigManager.GetElement((int)addElement.elementConfId);
			if (!(element == null))
			{
				EntityHandle aliveEntityByUUIDFast3 = EntityManager.GetAliveEntityByUUIDFast(addElement.attackerId);
				EntityHandle aliveEntityByUUIDFast4 = EntityManager.GetAliveEntityByUUIDFast(addElement.creatorId);
				IElement element2 = ElementRuntimeTypeMap.ParseToElement(element);
				CustomBattleVerifyInfo verifyInfo = new CustomBattleVerifyInfo
				{
					skillVerifyType = addElement.verifySourceType,
					source_id = (long)addElement.sourceId
				};
				element2.uniqueId = addElement.elementGuid;
				element2?.SetExecutor(aliveEntityByUUIDFast3, aliveEntityByUUIDFast2, aliveEntityByUUIDFast4);
				element2?.Parse(element, SkillSourceStruct.s_default, verifyInfo);
				aliveEntityByUUIDFast2.entity.Execute(element2);
			}
		}
	}
}
