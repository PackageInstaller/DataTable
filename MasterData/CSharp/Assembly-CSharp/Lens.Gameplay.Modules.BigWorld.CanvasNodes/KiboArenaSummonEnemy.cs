using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("奇波擂台召唤敌人")]
[Name("奇波擂台召唤敌人", 0)]
public class KiboArenaSummonEnemy : ActionTask
{
	[Name("奇波ConfigID", 0)]
	public int kiboConfigId;

	[Name("召唤位置", 0)]
	public Vector2 summonPos;

	[Name("召唤出的奇波", 0)]
	public BBParameter<EntityHandle> summonKibo;

	private readonly List<EntityHandle> m_entityCache = new List<EntityHandle>();

	private readonly List<Vector3> m_summonLineCache = new List<Vector3>();

	private ulong m_waitSummonUuid;

	private bool m_isWaitingSummon;

	protected override void OnExecute()
	{
		if (summonKibo.isDefined)
		{
			summonKibo.value = null;
		}
		KiBoEntity kiBoEntity = null;
		EntityManager.GetKiBoList(ECampTypeFilter.Red, m_entityCache);
		foreach (EntityHandle item in m_entityCache)
		{
			KiBoEntity kiBoEntity2 = item.GetEntity<KiBoEntity>();
			if (kiBoEntity2 != null && kiBoEntity2.data.configId == kiboConfigId)
			{
				kiBoEntity = kiBoEntity2;
				break;
			}
		}
		if (kiBoEntity == null)
		{
			EndAction(success: false);
			return;
		}
		if (!TryGetSummonWorldPos(out var worldPos))
		{
			EndAction(success: false);
			return;
		}
		ulong uUID = kiBoEntity.data.UUID;
		Vector3 endPos = KiboDuelAPI.GetMapData().GetEndPos(ECampType.Blue);
		Vector3 endPos2 = KiboDuelAPI.GetMapData().GetEndPos(ECampType.Red);
		Quaternion quaternion = Quaternion.LookRotation(endPos - endPos2);
		m_waitSummonUuid = uUID;
		m_isWaitingSummon = true;
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.KiboArenaSummon, OnKiboArenaSummon);
		CSKiboDuelArenaSummonReq cSKiboDuelArenaSummonReq = ProtoFactory.Get<CSKiboDuelArenaSummonReq>();
		cSKiboDuelArenaSummonReq.petGuid = uUID;
		cSKiboDuelArenaSummonReq.pos = worldPos.ToServerPos();
		cSKiboDuelArenaSummonReq.angle = (int)quaternion.eulerAngles.y;
		NetManager.SendMessage(CSProtoIDType.CSProtoPVEEnemySummonReq, cSKiboDuelArenaSummonReq, null, isMask: false);
	}

	protected override void OnStop()
	{
		UnregisterSummonEvent();
	}

	private void OnKiboArenaSummon(EWorldEvent evt, VarList args)
	{
		if (!m_isWaitingSummon || evt != EWorldEvent.KiboArenaSummon)
		{
			return;
		}
		bool flag = args.GetBool(0);
		ulong num = args.GetUlong(1);
		ulong num2 = args.GetUlong(2);
		bool flag2 = args.GetBool(4);
		if (!flag || !flag2 || num != m_waitSummonUuid)
		{
			return;
		}
		EntityHandle aliveEntityByUUIDFast = EntityManager.GetAliveEntityByUUIDFast(num);
		if (aliveEntityByUUIDFast != null && aliveEntityByUUIDFast.IsValid())
		{
			KiBoEntity kiBoEntity = aliveEntityByUUIDFast.GetEntity<KiBoEntity>();
			if (kiBoEntity != null && kiBoEntity.data.UUID == num2 && kiBoEntity.data.source_pet_guid == m_waitSummonUuid)
			{
				summonKibo.value = aliveEntityByUUIDFast;
				UnregisterSummonEvent();
				EndAction(success: true);
			}
		}
	}

	private bool TryGetSummonWorldPos(out Vector3 worldPos)
	{
		worldPos = default;
		KiboDuelAPI.GetSummonAreaLinePosList(ECampType.Red, m_summonLineCache);
		if (m_summonLineCache.Count < 2)
		{
			return false;
		}
		Vector3 vector = m_summonLineCache.get_Item(0);
		Vector3 vector2 = m_summonLineCache.get_Item(1);
		Vector3 vector3 = (vector + vector2) * 0.5f;
		Vector3 vector4 = vector2 - vector;
		vector4.y = 0f;
		if (vector4.sqrMagnitude <= Mathf.Epsilon)
		{
			return false;
		}
		vector4.Normalize();
		Vector3 vector5 = KiboDuelAPI.GetMapData().GetEndPos(ECampType.Red) - KiboDuelAPI.GetMapData().GetEndPos(ECampType.Blue);
		vector5.y = 0f;
		if (vector5.sqrMagnitude <= Mathf.Epsilon)
		{
			return false;
		}
		vector5.Normalize();
		worldPos = vector3 + vector4 * summonPos.x + vector5 * summonPos.y;
		if (KiboDuelAPI.GetSimpleTerrainHeight(worldPos, out var height))
		{
			worldPos.y = height;
		}
		return true;
	}

	private void UnregisterSummonEvent()
	{
		if (m_isWaitingSummon)
		{
			m_isWaitingSummon = false;
			m_waitSummonUuid = 0uL;
			EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.KiboArenaSummon, OnKiboArenaSummon);
		}
	}
}
