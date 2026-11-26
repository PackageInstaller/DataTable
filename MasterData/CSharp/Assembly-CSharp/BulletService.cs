using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.RenderEffect;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

public class BulletService : BaseService, IServiceUpdate, IService
{
	private struct CachedBulletActions
	{
		public List<BulletActionInfo> actions;

		public double cacheTime;
	}

	public struct ReboundSkillInfo
	{
		public Vector3 reboundBulletPosition;

		public int bulletEntityId;

		public int bulletId;

		public ulong bulletUid;

		public int bulletOwnerEntityId;

		public ulong bulletOwnerUid;

		public int reboundSkillId;

		public int reboundSubSkillId;

		public int reboundBulletSkillId;

		public int reboundBulletSubSkillId;

		public int castEntityId;

		public ulong castUid;
	}

	private Dictionary<ulong, List<BulletInfo>> m_waitSyncCreate = new Dictionary<ulong, List<BulletInfo>>(16);

	private List<BulletActionInfo> m_waitSyncActions = new List<BulletActionInfo>(16);

	private Dictionary<ulong, List<AddBulletBattleLinkNode>> m_waitAddLinkNodes = new Dictionary<ulong, List<AddBulletBattleLinkNode>>(16);

	private const double BulletReplayMaxAgeSeconds = 2.0;

	private Dictionary<ulong, CachedBulletActions> m_cacheSyncBulletInfo = new Dictionary<ulong, CachedBulletActions>(16);

	private HashSet<ulong> m_reboudBullets = new HashSet<ulong>();

	private ReboundSkillInfo m_reboundSkillInfo;

	public float updateFrequency => 15f;

	public override void InitService()
	{
		base.InitService();
		NetManager.AddListener(CSProtoIDType.CSProtoCreateBullet, OnCreateBullet);
		NetManager.AddListener(CSProtoIDType.CSProtoCreateBulletSync, OnCreateBulletSync);
		NetManager.AddListener(CSProtoIDType.CSProtoBulletActionChangeSync, OnBulletActionChangeSync);
		NetManager.AddListener(CSProtoIDType.SCReboundBulletNtfRsp, OnReboundBulletNtfRsp);
		NetManager.AddListener(CSProtoIDType.SCReboundBulletRsp, OnReboundBulletRsp);
		NetManager.AddListener(CSProtoIDType.SCProtoAddBulletBattleLinkNodeSync, OnAddBulletBattleLinkNodeSync);
		NetManager.AddListener(CSProtoIDType.SCProtoDelBulletBattleLinkNodeSync, OnDelBulletBattleLinkNodeSync);
		NetManager.AddListener(CSProtoIDType.SCProtoUpdateBulletBattleLinkNodeSync, OnUpdateBulletBattleLinkNode);
		EntityManager.entityBirthHandler.Add(OnEntityBirthHandler);
		EntityManager.entityOnBornHandler.Add(OnEntityBorn);
		EntityManager.entityOnRemoveHandler.Add(OnEntityRemoved);
	}

	private void OnDelBulletBattleLinkNodeSync(int errorcode, object msgdata)
	{
	}

	private void OnAddBulletBattleLinkNodeSync(int errorcode, object msgdata)
	{
		AddBulletBattleLinkNode addBulletBattleLinkNode = msgdata as AddBulletBattleLinkNode;
		EntityHandle aliveEntityByUUID = EntityManager.GetAliveEntityByUUID(addBulletBattleLinkNode.bulletUid);
		if (aliveEntityByUUID != null && aliveEntityByUUID.GetData<BulletData>().isMainControl)
		{
			return;
		}
		if (aliveEntityByUUID == null)
		{
			CacheWaitAddLinkNode(addBulletBattleLinkNode);
			return;
		}
		EntityHandle aliveEntityByUUID2 = EntityManager.GetAliveEntityByUUID(addBulletBattleLinkNode.node.data.targetUid);
		if (aliveEntityByUUID2 != null)
		{
			AddLinkNodeToBullet(aliveEntityByUUID, aliveEntityByUUID2);
		}
		else
		{
			CacheWaitAddLinkNode(addBulletBattleLinkNode);
		}
	}

	private void CacheWaitAddLinkNode(AddBulletBattleLinkNode msg)
	{
		msg.Retain();
		if (!m_waitAddLinkNodes.TryGetValue(msg.bulletUid, out var value))
		{
			value = AzurCollectionPool<List<AddBulletBattleLinkNode>, AddBulletBattleLinkNode>.Get();
			m_waitAddLinkNodes.Add(msg.bulletUid, value);
		}
		value.Add(msg);
	}

	private void AddLinkNodeToBullet(EntityHandle linkBullet, EntityHandle target)
	{
		AddLinkBulletTargetArgs addLinkBulletTargetArgs = ClassManager.Get<AddLinkBulletTargetArgs>();
		addLinkBulletTargetArgs.bullet = target;
		linkBullet.GetEntity<LinkBulletEntity>().Transmit(ETransmitType.AddBulletLinkTarget, addLinkBulletTargetArgs);
		ClassManager.Free(addLinkBulletTargetArgs);
	}

	private void ProcessWaitAddLinkNodes(EntityHandle bornEntity)
	{
		if (m_waitAddLinkNodes.Count == 0 || !(bornEntity.entity is AliveEntity))
		{
			return;
		}
		List<ulong> list = AzurCollectionPool<List<ulong>, ulong>.Get();
		foreach (KeyValuePair<ulong, List<AddBulletBattleLinkNode>> waitAddLinkNode in m_waitAddLinkNodes)
		{
			list.Add(waitAddLinkNode.Key);
		}
		for (int i = 0; i < list.Count; i++)
		{
			ulong num = list.get_Item(i);
			if (m_waitAddLinkNodes.TryGetValue(num, out var value))
			{
				EntityHandle aliveEntityByUUID = EntityManager.GetAliveEntityByUUID(num);
				if (aliveEntityByUUID != null)
				{
					TryConsumePendingNodes(num, value, aliveEntityByUUID);
				}
			}
		}
		list.Clear();
		AzurCollectionPool<List<ulong>, ulong>.Release(list);
	}

	private bool TryConsumePendingNodes(ulong bulletUid, List<AddBulletBattleLinkNode> pendingNodes, EntityHandle linkBullet)
	{
		while (pendingNodes.Count > 0)
		{
			AddBulletBattleLinkNode addBulletBattleLinkNode = pendingNodes.get_Item(0);
			EntityHandle aliveEntityByUUID = EntityManager.GetAliveEntityByUUID(addBulletBattleLinkNode.node.data.targetUid);
			if (aliveEntityByUUID == null)
			{
				break;
			}
			AddLinkNodeToBullet(linkBullet, aliveEntityByUUID);
			addBulletBattleLinkNode.Release();
			pendingNodes.RemoveAt(0);
		}
		if (pendingNodes.Count == 0)
		{
			pendingNodes.Clear();
			AzurCollectionPool<List<AddBulletBattleLinkNode>, AddBulletBattleLinkNode>.Release(pendingNodes);
			m_waitAddLinkNodes.Remove(bulletUid);
			return true;
		}
		return false;
	}

	private void OnUpdateBulletBattleLinkNode(int errorcode, object msgdata)
	{
	}

	private void OnEntityBirthHandler(EntityHandle obj)
	{
		if (obj?.entity != null)
		{
			ProcessWaitAddLinkNodes(obj);
		}
	}

	private void OnEntityBorn(EntityHandle handle)
	{
		if (handle != null && handle.IsValid() && handle.entity is BulletEntity)
		{
			ReplayBulletActionsNextFrame(handle);
		}
	}

	private async UniTaskVoid ReplayBulletActionsNextFrame(EntityHandle handle)
	{
		await UniTask.NextFrame();
		try
		{
			if (handle == null || !handle.IsValid())
			{
				return;
			}
			BulletEntity entity = handle.GetEntity<BulletEntity>();
			if (entity == null || !entity.isReady)
			{
				return;
			}
			ulong uUID = entity.data.UUID;
			if (!m_cacheSyncBulletInfo.TryGetValue(uUID, out var value))
			{
				return;
			}
			if (TimeUtility.MonotonicNowSeconds - value.cacheTime > 2.0)
			{
				DropCachedBulletActions(uUID, "expired_before_replay");
				return;
			}
			m_cacheSyncBulletInfo.Remove(uUID);
			for (int i = 0; i < value.actions.Count; i++)
			{
				entity.bulletNetWork?.OnBulletActionChangeSync(value.actions.get_Item(i));
				value.actions.get_Item(i).Release();
			}
			value.actions.Clear();
			AzurCollectionPool<List<BulletActionInfo>, BulletActionInfo>.Release(value.actions);
		}
		catch (Exception ex)
		{
			MJLog.LogError("[BulletReplay] 缓存子弹动作回放异常\n{0}", ex.ToString(), ELogModule.BattleLogic);
		}
	}

	private void OnEntityRemoved(EntityHandle handle)
	{
		if (handle != null && handle.IsValid() && handle.entity is BulletEntity bulletEntity)
		{
			DropCachedBulletActions(bulletEntity.data.UUID, "entity_removed");
		}
	}

	private void DropCachedBulletActions(ulong bulletUid, string reason)
	{
		if (m_cacheSyncBulletInfo.Remove(bulletUid, out var value))
		{
			_ = TimeUtility.MonotonicNowSeconds;
			int count = value.actions.Count;
			for (int i = 0; i < count; i++)
			{
				value.actions.get_Item(i)?.Release();
			}
			value.actions.Clear();
			AzurCollectionPool<List<BulletActionInfo>, BulletActionInfo>.Release(value.actions);
		}
	}

	private void ClearCachedBulletActions()
	{
		foreach (KeyValuePair<ulong, CachedBulletActions> item in m_cacheSyncBulletInfo)
		{
			List<BulletActionInfo> actions = item.Value.actions;
			for (int i = 0; i < actions.Count; i++)
			{
				actions.get_Item(i)?.Release();
			}
			actions.Clear();
			AzurCollectionPool<List<BulletActionInfo>, BulletActionInfo>.Release(actions);
		}
		m_cacheSyncBulletInfo.Clear();
	}

	public override void Dispose()
	{
		base.Dispose();
		NetManager.RemoveListener(CSProtoIDType.CSProtoCreateBullet, OnCreateBullet);
		NetManager.RemoveListener(CSProtoIDType.CSProtoCreateBulletSync, OnCreateBulletSync);
		NetManager.RemoveListener(CSProtoIDType.CSProtoBulletActionChangeSync, OnBulletActionChangeSync);
		NetManager.RemoveListener(CSProtoIDType.SCReboundBulletNtfRsp, OnReboundBulletNtfRsp);
		NetManager.RemoveListener(CSProtoIDType.SCReboundBulletRsp, OnReboundBulletRsp);
		NetManager.RemoveListener(CSProtoIDType.SCProtoAddBulletBattleLinkNodeSync, OnAddBulletBattleLinkNodeSync);
		NetManager.RemoveListener(CSProtoIDType.SCProtoUpdateBulletBattleLinkNodeSync, OnUpdateBulletBattleLinkNode);
		NetManager.RemoveListener(CSProtoIDType.SCProtoDelBulletBattleLinkNodeSync, OnDelBulletBattleLinkNodeSync);
		EntityManager.entityBirthHandler.Remove(OnEntityBirthHandler);
		EntityManager.entityOnBornHandler.Remove(OnEntityBorn);
		EntityManager.entityOnRemoveHandler.Remove(OnEntityRemoved);
		foreach (KeyValuePair<ulong, List<AddBulletBattleLinkNode>> waitAddLinkNode in m_waitAddLinkNodes)
		{
			foreach (AddBulletBattleLinkNode item in waitAddLinkNode.Value)
			{
				item.Release();
			}
			waitAddLinkNode.Value.Clear();
			AzurCollectionPool<List<AddBulletBattleLinkNode>, AddBulletBattleLinkNode>.Release(waitAddLinkNode.Value);
		}
		m_waitAddLinkNodes.Clear();
		ClearCachedBulletActions();
		m_reboudBullets.Clear();
	}

	public void SendAddBulletBattleLinkNode(ulong ownerUid, ulong bulletUid, int nodeId, ulong targetUid)
	{
		AddBulletBattleLinkNode addBulletBattleLinkNode = ProtoFactory.Get<AddBulletBattleLinkNode>();
		addBulletBattleLinkNode.uid = ownerUid;
		addBulletBattleLinkNode.bulletUid = bulletUid;
		addBulletBattleLinkNode.node = ProtoFactory.Get<BattleLinkNode>();
		addBulletBattleLinkNode.node.nodeId = (uint)nodeId;
		addBulletBattleLinkNode.node.data = ProtoFactory.Get<BattleLinkNodeData>();
		addBulletBattleLinkNode.node.data.targetUid = targetUid;
		addBulletBattleLinkNode.node.data.type = 0u;
		NetManager.SendMessage(CSProtoIDType.CSProtoAddBulletBattleLinkNode, addBulletBattleLinkNode, null, isMask: false);
	}

	public void SendDeleteBulletLinkNode(ulong bulletUid, int nodeId, ulong deleteUid)
	{
		DelBulletBattleLinkNode delBulletBattleLinkNode = ProtoFactory.Get<DelBulletBattleLinkNode>();
		delBulletBattleLinkNode.bulletUid = bulletUid;
		delBulletBattleLinkNode.nodeId = (uint)nodeId;
		delBulletBattleLinkNode.uid = deleteUid;
		NetManager.SendMessage(CSProtoIDType.CSProtoDelBulletBattleLinkNode, delBulletBattleLinkNode, null, isMask: false);
	}

	public void SendUpdateBulletBattleLinkNode(ulong bulletUid, int nodeId, ulong targetUid, LinkNode.ENodePosType linkType, Vector3 pos)
	{
		UpdateBulletBattleLinkNode updateBulletBattleLinkNode = ProtoFactory.Get<UpdateBulletBattleLinkNode>();
		updateBulletBattleLinkNode.bulletUid = bulletUid;
		updateBulletBattleLinkNode.nodeId = (uint)nodeId;
		updateBulletBattleLinkNode.data = ProtoFactory.Get<BattleLinkNodeData>();
		updateBulletBattleLinkNode.data.targetUid = targetUid;
		updateBulletBattleLinkNode.data.type = (uint)linkType;
		updateBulletBattleLinkNode.data.pos = pos.ToServerPos();
		NetManager.SendMessage(CSProtoIDType.CSProtoUpdateBulletBattleLinkNode, updateBulletBattleLinkNode, null, isMask: false);
	}

	private void OnReboundBulletRsp(int errorcode, object msgdata)
	{
		CSReboundBullet cSReboundBullet = msgdata as CSReboundBullet;
		EntityHandle aliveEntityByUUID = EntityManager.GetAliveEntityByUUID(cSReboundBullet.targetId);
		BulletEntity bulletEntity = aliveEntityByUUID?.GetEntity<BulletEntity>();
		SCReboundBulletNtf sCReboundBulletNtf = ProtoFactory.Get<SCReboundBulletNtf>();
		sCReboundBulletNtf.targetId = cSReboundBullet.targetId;
		sCReboundBulletNtf.castId = cSReboundBullet.castId;
		sCReboundBulletNtf.skillId = cSReboundBullet.skillId;
		sCReboundBulletNtf.opTime = (ulong)TimeUtility.NowMillisecond;
		if (!m_reboudBullets.Contains(cSReboundBullet.targetId))
		{
			if (bulletEntity != null && bulletEntity.data.IsRunning())
			{
				bulletEntity.data.StopRunning();
				SendRemoveBullet(aliveEntityByUUID);
			}
			sCReboundBulletNtf.result = 1u;
			m_reboudBullets.Add(cSReboundBullet.targetId);
		}
		else
		{
			sCReboundBulletNtf.result = 0u;
		}
		NetManager.SendMessage(CSProtoIDType.CSReboundBulletNtfReq, sCReboundBulletNtf, null, isMask: false);
	}

	private void OnReboundBulletNtfRsp(int errorcode, object msgdata)
	{
		if ((msgdata as SCReboundBulletNtf).result == 1)
		{
			CastReboundBulletSkill();
		}
	}

	private void OnBulletActionChangeSync(int errorcode, object msgdata)
	{
		if (!(msgdata is SyncCBulletActionChange { actionInfoes: not null } syncCBulletActionChange))
		{
			return;
		}
		using (new ProfilerScopeName("BulletService.OnBulletActionChangeSync"))
		{
			foreach (BulletActionInfo actionInfo in syncCBulletActionChange.actionInfoes)
			{
				AliveEntity aliveEntityByUUID = BaseService.GetAliveEntityByUUID(actionInfo.bulletId);
				CachedBulletActions value;
				if (aliveEntityByUUID != null && aliveEntityByUUID.isReady)
				{
					FlushCachedBulletActions(actionInfo.bulletId, aliveEntityByUUID);
					aliveEntityByUUID.bulletNetWork?.OnBulletActionChangeSync(actionInfo);
				}
				else if (m_cacheSyncBulletInfo.TryGetValue(actionInfo.bulletId, out value))
				{
					actionInfo.Retain();
					value.actions.Add(actionInfo);
				}
			}
		}
	}

	private void FlushCachedBulletActions(ulong bulletUid, AliveEntity bullet)
	{
		if (!m_cacheSyncBulletInfo.Remove(bulletUid, out var value))
		{
			return;
		}
		List<BulletActionInfo> actions = value.actions;
		int count = actions.Count;
		try
		{
			for (int i = 0; i < count; i++)
			{
				bullet.bulletNetWork?.OnBulletActionChangeSync(actions.get_Item(i));
			}
		}
		catch (Exception ex)
		{
			MJLog.LogError("[BulletReplay] 待回放动作补播异常 bulletUid:{0}\n{1}", bulletUid, ex.ToString(), ELogModule.BattleLogic);
		}
		finally
		{
			for (int j = 0; j < count; j++)
			{
				actions.get_Item(j)?.Release();
			}
			actions.Clear();
			AzurCollectionPool<List<BulletActionInfo>, BulletActionInfo>.Release(actions);
		}
	}

	public void SendReboundBulletSkill(ReboundSkillInfo reboundSkillInfo)
	{
		m_reboundSkillInfo = reboundSkillInfo;
		EntityHandle entity = EntityManager.GetEntity(reboundSkillInfo.bulletEntityId);
		BulletEntity bulletEntity = entity?.GetEntity<BulletEntity>();
		if (bulletEntity == null || !bulletEntity.IsValid())
		{
			return;
		}
		if (!AzurWorld.Instance.IsMulitPlayerOnlineMode || bulletEntity.data.isMainControl)
		{
			if (!bulletEntity.data.IsDead())
			{
				bulletEntity.data.StopRunning();
				ServiceProxy.Instance.Get<BulletService>().SendRemoveBullet(entity);
				CastReboundBulletSkill();
			}
		}
		else
		{
			SendReboundBulletReq();
		}
	}

	public void SendReboundBulletReq()
	{
		CSReboundBullet cSReboundBullet = ProtoFactory.Get<CSReboundBullet>();
		cSReboundBullet.targetId = m_reboundSkillInfo.bulletUid;
		cSReboundBullet.castId = m_reboundSkillInfo.castUid;
		cSReboundBullet.skillId = (uint)m_reboundSkillInfo.reboundSkillId;
		cSReboundBullet.opTime = (ulong)TimeUtility.NowMillisecond;
		NetManager.SendMessage(CSProtoIDType.CSReboundBulletReq, cSReboundBullet, null, isMask: false);
	}

	public void CastReboundBulletSkill()
	{
		EntityHandle entity = EntityManager.GetEntity(m_reboundSkillInfo.castEntityId);
		if (entity == null || !entity.IsValid())
		{
			return;
		}
		EntityHandle entity2 = EntityManager.GetEntity(m_reboundSkillInfo.bulletOwnerEntityId);
		if (entity2 == null || !entity2.IsValid())
		{
			return;
		}
		AliveEntity entity3 = entity.GetEntity<AliveEntity>();
		entity3.data.skillSyncInfo.SetReboundConfigId(m_reboundSkillInfo.bulletId);
		entity3.data.skillSyncInfo.SetReboundBulletPosition(m_reboundSkillInfo.reboundBulletPosition);
		SkillProperty.Skill skill = entity3.data.skillProperty.GetSkill(m_reboundSkillInfo.reboundBulletSkillId);
		if (skill == null)
		{
			using SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
			skillTransmitArgs.skillId = m_reboundSkillInfo.reboundBulletSkillId;
			skillTransmitArgs.slot = 0;
			skillTransmitArgs.level = 1;
			entity3.Transmit(ETransmitType.LoadSkill, skillTransmitArgs);
			skill = entity3.data.skillProperty.GetSkill(m_reboundSkillInfo.reboundBulletSkillId);
		}
		if (skill == null || !(skill is SkillProperty.PassiveSkill passiveSkill))
		{
			return;
		}
		using PassiveSkillStartTransmitArgs passiveSkillStartTransmitArgs = ClassManager.Get<PassiveSkillStartTransmitArgs>();
		passiveSkillStartTransmitArgs.skillId = passiveSkill.id;
		passiveSkillStartTransmitArgs.skillIndex = m_reboundSkillInfo.reboundBulletSubSkillId;
		passiveSkillStartTransmitArgs.switchSkillIndex = true;
		passiveSkillStartTransmitArgs.verifyInfo = CustomBattleVerifyInfo.s_null;
		entity3.Transmit(ETransmitType.PassiveSkillStart, passiveSkillStartTransmitArgs);
	}

	private void OnCreateBulletSync(int errorcode, object msgdata)
	{
		if (!(msgdata is SyncBulletCreate syncBulletCreate))
		{
			return;
		}
		using (new ProfilerScopeName("BulletService.OnCreateBulletSync"))
		{
			if (!CanReceiveBullet(syncBulletCreate.unitId))
			{
				return;
			}
			foreach (BulletInfo bulletInfo in syncBulletCreate.bulletInfoes)
			{
				if (!m_cacheSyncBulletInfo.ContainsKey(bulletInfo.bulletId))
				{
					m_cacheSyncBulletInfo.Add(bulletInfo.bulletId, new CachedBulletActions
					{
						actions = AzurCollectionPool<List<BulletActionInfo>, BulletActionInfo>.Get(),
						cacheTime = TimeUtility.MonotonicNowSeconds
					});
				}
			}
			EntityManager.CreateRemoteBullet(syncBulletCreate);
		}
	}

	private void OnCreateBullet(int errorcode, object msgdata)
	{
	}

	public void SendBulletChange(ulong ownerId, ulong bulletId, int actionType, Vector3 pos, Vector3 dir, CustomBattleVerifyInfo customBattleVerifyInfo, int actionId = 0, ulong targetId = 0uL)
	{
		if (!Macro.IsBattleSimulator && !Macro.IsKiboDuelSimulator && (AzurWorld.Instance.IsMulitPlayerOnlineMode || actionType == 3))
		{
			BulletActionInfo bulletActionInfo = ProtoFactory.Get<BulletActionInfo>();
			bulletActionInfo.actionType = (uint)actionType;
			bulletActionInfo.unitId = ownerId;
			bulletActionInfo.bulletId = bulletId;
			bulletActionInfo.actionId = (uint)actionId;
			bulletActionInfo.targetId = targetId;
			bulletActionInfo.pos = pos.ToServerPos();
			bulletActionInfo.dir = dir.ToServerDir();
			BattleVerifyInfo battleVerifyInfo = ProtoFactory.Get<BattleVerifyInfo>();
			battleVerifyInfo.battleIndex = 0uL;
			battleVerifyInfo.relatedIndex = customBattleVerifyInfo.battleIndex;
			battleVerifyInfo.sourceType = customBattleVerifyInfo.skillVerifyType;
			battleVerifyInfo.opTime = (ulong)TimeUtility.NowMillisecond;
			battleVerifyInfo.sourceId = customBattleVerifyInfo.source_id;
			bulletActionInfo.verifyInfo = battleVerifyInfo;
			m_waitSyncActions.Add(bulletActionInfo);
		}
	}

	private void SendBulletChange()
	{
		if (Macro.IsBattleSimulator || Macro.IsKiboDuelSimulator || m_waitSyncActions.Count <= 0)
		{
			return;
		}
		using (new ProfilerScopeName("BulletService.SendBulletChange"))
		{
			CSBulletActionChange cSBulletActionChange = ProtoFactory.Get<CSBulletActionChange>();
			cSBulletActionChange.opTime = (ulong)TimeUtility.NowMillisecond;
			foreach (BulletActionInfo waitSyncAction in m_waitSyncActions)
			{
				cSBulletActionChange.actionInfoes.Add(waitSyncAction);
				ServiceProxy.Instance.Get<BattleVerifyService>().LogSendBulletChange(waitSyncAction.verifyInfo);
			}
			NetManager.SendMessage(CSProtoIDType.CSProtoBulletActionChange, cSBulletActionChange, null, isMask: false);
			m_waitSyncActions.Clear();
		}
	}

	public void SendRemoveBullets(List<EntityHandle> bulletEntities)
	{
		if (Macro.IsBattleSimulator || Macro.IsKiboDuelSimulator)
		{
			return;
		}
		using (new ProfilerScopeName("BulletService.SendRemoveBullets"))
		{
			CSBulletActionChange cSBulletActionChange = ProtoFactory.Get<CSBulletActionChange>();
			cSBulletActionChange.opTime = (ulong)TimeUtility.NowMillisecond;
			foreach (EntityHandle bulletEntity in bulletEntities)
			{
				BulletEntity entity = bulletEntity.GetEntity<BulletEntity>();
				BulletActionInfo bulletActionInfo = ProtoFactory.Get<BulletActionInfo>();
				bulletActionInfo.actionType = 3u;
				bulletActionInfo.unitId = entity.data.ownerUid;
				bulletActionInfo.bulletId = entity.data.UUID;
				cSBulletActionChange.actionInfoes.Add(bulletActionInfo);
			}
			NetManager.SendMessage(CSProtoIDType.CSProtoBulletActionChange, cSBulletActionChange, null, isMask: false);
		}
	}

	private bool CanReceiveBullet(ulong ownerUid)
	{
		EntityHandle aliveEntityByUUID = EntityManager.GetAliveEntityByUUID(ownerUid);
		if (aliveEntityByUUID == null || !aliveEntityByUUID.IsValid())
		{
			return false;
		}
		if (AzurWorld.Instance.IsMulitPlayerOnlineMode && Macro.MULIT_BATTLE_DISIBLE_OTHER_PLAYER_EFFECT)
		{
			AliveData data = aliveEntityByUUID.GetEntity<AliveEntity>().data;
			if (!data.isMainControl)
			{
				if (data.summonProperty.IsSummon())
				{
					AliveData aliveData = data.owner?.GetEntity<AliveEntity>()?.data;
					if (aliveData != null && (aliveData.entityType == EEntityType.Hero || aliveData.entityType == EEntityType.Independent || aliveData.entityType == EEntityType.Pet))
					{
						return false;
					}
				}
				if (data.entityType == EEntityType.Hero || data.entityType == EEntityType.Independent || data.entityType == EEntityType.Pet)
				{
					return false;
				}
			}
		}
		return true;
	}

	public void SendRemoveBullet(EntityHandle bullet)
	{
		if (!Macro.IsBattleSimulator)
		{
			bullet.GetData<BulletData>().StopRunning();
			CSBulletActionChange cSBulletActionChange = ProtoFactory.Get<CSBulletActionChange>();
			cSBulletActionChange.opTime = (ulong)TimeUtility.NowMillisecond;
			BulletEntity entity = bullet.GetEntity<BulletEntity>();
			BulletActionInfo bulletActionInfo = ProtoFactory.Get<BulletActionInfo>();
			bulletActionInfo.actionType = 3u;
			bulletActionInfo.unitId = entity.data.ownerUid;
			bulletActionInfo.bulletId = entity.data.UUID;
			cSBulletActionChange.actionInfoes.Add(bulletActionInfo);
			NetManager.SendMessage(CSProtoIDType.CSProtoBulletActionChange, cSBulletActionChange, null, isMask: false);
		}
	}

	public void AddCreateBullet(ulong ownerUid, ulong creator, ulong bulletUid, ulong targetUid, int ownSkillId, int configId, Vector3 bornPos, Vector3 bornDir, Vector3 bornRotation, Vector3 shootPos, Vector3 shootDir, Vector3 ownerPos, Vector3 ownerDir, Vector3 skillTargetPos, Vector3 skillTargetDir, CustomBattleVerifyInfo verifyService, int reboundBulletConfigId, int linkTargetCount, int damageEffectId)
	{
		if (Macro.IsBattleSimulator || Macro.IsKiboDuelSimulator)
		{
			return;
		}
		using (new ProfilerScopeName("BulletService.AddCreateBullet"))
		{
			BulletInfo bulletInfo = ProtoFactory.Get<BulletInfo>();
			bulletInfo.SetDamageEffectId(damageEffectId);
			bulletInfo.skillId = (uint)ownSkillId;
			bulletInfo.bulletId = bulletUid;
			bulletInfo.configId = (uint)configId;
			bulletInfo.posX = (int)(bornPos.x * 100f);
			bulletInfo.posY = (int)(bornPos.y * 100f);
			bulletInfo.posZ = (int)(bornPos.z * 100f);
			bulletInfo.SetDirX((int)(bornDir.x * 100f));
			bulletInfo.SetDirY((int)(bornDir.y * 100f));
			bulletInfo.SetDirZ((int)(bornDir.z * 100f));
			bulletInfo.targetId = targetUid;
			bulletInfo.shootPos = shootPos.ToServerPos();
			bulletInfo.shootDir = shootDir.ToServerPos();
			bulletInfo.ownerPos = ownerPos.ToServerPos();
			bulletInfo.ownerDir = ownerDir.ToServerPos();
			bulletInfo.reboundBulletConfigId = reboundBulletConfigId;
			bulletInfo.skillTargetPos = skillTargetPos.ToServerPos();
			bulletInfo.skillTargetDir = skillTargetDir.ToServerPos();
			bulletInfo.rotation = bornRotation.ToServerPos();
			bulletInfo.creatorId = creator;
			bulletInfo.linkTargetCount = (uint)linkTargetCount;
			BattleVerifyInfo battleVerifyInfo = ProtoFactory.Get<BattleVerifyInfo>();
			battleVerifyInfo.battleIndex = verifyService.battleIndex;
			battleVerifyInfo.relatedIndex = verifyService.relatedIndex;
			battleVerifyInfo.sourceType = verifyService.skillVerifyType;
			battleVerifyInfo.opTime = (ulong)TimeUtility.NowMillisecond;
			battleVerifyInfo.sourceId = verifyService.source_id;
			bulletInfo.verifyInfo = battleVerifyInfo;
			if (!m_waitSyncCreate.TryGetValue(ownerUid, out var value))
			{
				value = AzurCollectionPool<List<BulletInfo>, BulletInfo>.Get();
				m_waitSyncCreate.Add(ownerUid, value);
			}
			value.Add(bulletInfo);
		}
	}

	public void TriggerSendCreate()
	{
		SendCreate();
	}

	private void SendCreate()
	{
		if (Macro.IsBattleSimulator || Macro.IsKiboDuelSimulator)
		{
			return;
		}
		BattleService.SendBattleInfoDatas();
		if (m_waitSyncCreate.Count <= 0)
		{
			return;
		}
		using (new ProfilerScopeName("BulletService.SendCreate"))
		{
			foreach (KeyValuePair<ulong, List<BulletInfo>> item in m_waitSyncCreate)
			{
				CSBulletCreate cSBulletCreate = ProtoFactory.Get<CSBulletCreate>();
				cSBulletCreate.opTime = (ulong)TimeUtility.NowMillisecond;
				cSBulletCreate.unitId = item.Key;
				List<BulletInfo> value = item.Value;
				cSBulletCreate.bulletInfoes.AddRange(value);
				foreach (BulletInfo item2 in value)
				{
					ServiceProxy.Instance.Get<BattleVerifyService>().LogSendCreateBulletSummonInfo((uint)item2.bulletId, item2.verifyInfo);
				}
				value.Clear();
				AzurCollectionPool<List<BulletInfo>, BulletInfo>.Release(value);
				NetManager.SendMessage(CSProtoIDType.CSProtoCreateBullet, cSBulletCreate, OnBulletCreate, isMask: false);
			}
			m_waitSyncCreate.Clear();
		}
	}

	private void OnBulletCreate(int errorcode, object msgdata)
	{
	}

	public void OnUpdate(float deltaTime)
	{
		SendBulletChange();
	}

	public void ClearPauseData()
	{
	}
}
