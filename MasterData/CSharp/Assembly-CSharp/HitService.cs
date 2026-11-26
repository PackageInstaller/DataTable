using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using Protocal.ProtoID;

public class HitService : BaseService, IServiceUpdate, IService
{
	private Dictionary<ulong, CSDamageDoge> m_waitSyncDodgeInfos = new Dictionary<ulong, CSDamageDoge>();

	private const float PreHitDelayTime = 0.14f;

	private HashSet<ulong> m_preHitDamage = new HashSet<ulong>();

	private List<DamageElement> m_preHitDamages = new List<DamageElement>(8);

	public float updateFrequency => 15f;

	public override void InitService()
	{
		base.InitService();
		AddNetListener(CSProtoIDType.SCProtoDamageDogeSync, OnDamageDogeSync);
		AddNetListener(CSProtoIDType.SCProtoDamageInfoSync, OnServerDamageInfoSync);
	}

	private void OnServerDamageInfoSync(int errorcode, object msgdata)
	{
		SCDamageInfo sCDamageInfo = msgdata as SCDamageInfo;
		AliveEntity aliveEntityByUUID = BaseService.GetAliveEntityByUUID(sCDamageInfo.tarId);
		if (aliveEntityByUUID == null || (aliveEntityByUUID.IsValid() && !aliveEntityByUUID.data.isMainControl))
		{
			AzurWorld.service.entity.SyncHp(sCDamageInfo.tarId, (int)sCDamageInfo.tarHp);
		}
		if (aliveEntityByUUID != null && aliveEntityByUUID.IsValid())
		{
			aliveEntityByUUID.hitNetwork?.OnServerDamageInfoSync(sCDamageInfo);
		}
	}

	public override void Dispose()
	{
		base.Dispose();
		m_waitSyncDodgeInfos.Clear();
		foreach (DamageElement preHitDamage in m_preHitDamages)
		{
			ClassManager.Free(preHitDamage);
		}
		m_preHitDamages.Clear();
		m_preHitDamage.Clear();
	}

	public void AddDodge(AliveData source, AliveData target)
	{
		if (AzurWorld.Instance.IsMulitPlayerOnlineMode && !m_waitSyncDodgeInfos.TryGetValue(source.UUID, out var value))
		{
			value = ProtoFactory.Get<CSDamageDoge>();
			value.attackUid = source.UUID;
			value.unitId = target.UUID;
			m_waitSyncDodgeInfos.Add(source.UUID, value);
		}
	}

	private void OnDamageDogeSync(int errorcode, object msgdata)
	{
		SyncDamageDoge syncDamageDoge = msgdata as SyncDamageDoge;
		using (new ProfilerScopeName("HitService.OnDamageDogeSync"))
		{
			BaseService.GetAliveEntityByUUID(syncDamageDoge.unitId)?.hitNetwork?.OnImmue();
		}
	}

	public void OnUpdate(float deltaTime)
	{
		using (new ProfilerScopeName("HitService.OnUpdate"))
		{
			if (m_waitSyncDodgeInfos.Count > 0)
			{
				foreach (CSDamageDoge value in m_waitSyncDodgeInfos.Values)
				{
					NetManager.SendMessage(CSProtoIDType.CSProtoDamageDoge, value, null, isMask: false);
				}
				m_waitSyncDodgeInfos.Clear();
			}
			UpdatePreHitDamages(deltaTime);
		}
	}

	public void ClearPauseData()
	{
	}

	private void UpdatePreHitDamages(float deltaTime)
	{
		for (int i = 0; i < m_preHitDamages.Count; i++)
		{
			DamageElement damageElement = m_preHitDamages.get_Item(i);
			if (damageElement.preHitDelayTime > 0f)
			{
				damageElement.preHitDelayTime -= deltaTime;
				continue;
			}
			if (HasPreHit(damageElement.uniqueId))
			{
				RemovePreHit(damageElement.uniqueId);
			}
			else
			{
				damageElement.PreRemoteExecute();
				AddPreHit(damageElement.uniqueId);
			}
			ClassManager.Free(damageElement);
			m_preHitDamages.RemoveAt(i);
			i--;
		}
	}

	public bool HasPreHit(ulong uniqueId)
	{
		return m_preHitDamage.Contains(uniqueId);
	}

	public void RemovePreHit(ulong uniqueId)
	{
		m_preHitDamage.Remove(uniqueId);
	}

	public void AddPreHit(ulong uniqueId)
	{
		m_preHitDamage.Add(uniqueId);
	}

	private bool AttackerCanPreHit(EntityHandle attacker)
	{
		AliveEntity entity = attacker.GetEntity<AliveEntity>();
		if (entity.IsValid())
		{
			if (entity.data.entityType != EEntityType.Hero && entity.data.entityType != EEntityType.Pet && entity.data.entityType != EEntityType.Mount && entity.data.entityType != EEntityType.KiBo)
			{
				return entity.data.entityType == EEntityType.KiBoMonster;
			}
			return true;
		}
		return false;
	}

	public void PreHit(IElement element)
	{
		if (!(element is DamageElement damageElement))
		{
			return;
		}
		if (AttackerCanPreHit(element.attacker))
		{
			damageElement.PlayHitEffect();
			if (damageElement.CanHit() && damageElement.CanKnockBack())
			{
				damageElement.preHitDelayTime = 0.14f;
				m_preHitDamages.Add(damageElement);
			}
		}
		else
		{
			ClassManager.Free(damageElement);
		}
	}
}
