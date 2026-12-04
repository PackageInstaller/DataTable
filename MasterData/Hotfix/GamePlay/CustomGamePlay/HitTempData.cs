using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class HitTempData
{
	private static HitTempData _hitTempData = new HitTempData();

	public float3 forPos;

	public float forDistance;

	public float3 dir;

	public int nDamage;

	public int TotalWallCount;

	public int TotalPlayerCount;

	public int traceFlag;

	public ImpactInfo pForHit;

	public float3 lastPenePos;

	public uint ownerEntityID;

	public uint weaponEntityId;

	public uint weaponId;

	public List<uint> IgnoreEntityIds;

	public static HitTempData Instance => _hitTempData;

	private HitTempData()
	{
		Reset();
	}

	public void Reset()
	{
		pForHit = new ImpactInfo();
		lastPenePos = (forPos = float3.zero);
		ownerEntityID = 0u;
		dir = float3.zero;
		forDistance = 0f;
		nDamage = 0;
		TotalWallCount = 0;
		TotalPlayerCount = 0;
		traceFlag = 0;
		weaponId = 0u;
		weaponEntityId = 0u;
		if (IgnoreEntityIds != null)
		{
			IgnoreEntityIds.Clear();
			IgnoreEntityIds = null;
		}
	}

	public bool IsNeedCollierCheck(World world, uint hitRoleEntityId, List<ImpactInfo> impactList)
	{
		Entity entity = world.GetEntity(hitRoleEntityId);
		bool flag = true;
		if (hitRoleEntityId == ownerEntityID)
		{
			flag = false;
		}
		if (entity == null)
		{
			flag = false;
		}
		if (!IsHitNewTarget(impactList, hitRoleEntityId))
		{
			flag = false;
		}
		if (!flag)
		{
			Step();
		}
		return flag;
	}

	private bool IsHitNewTarget(List<ImpactInfo> impactList, uint roleEntityID)
	{
		for (int i = 0; i < impactList.Count; i++)
		{
			if (impactList[i].HitRoleEntityId == roleEntityID)
			{
				return false;
			}
		}
		return true;
	}

	public bool JudgeInstanceId()
	{
		return pForHit.InstanceId != 0;
	}

	public void Step(float delta = 0.01f)
	{
		forDistance -= pForHit.Distance + delta;
	}

	public bool PeneCheck(World world, IPhysicsService physic, ref ImpactInfo pRevHit)
	{
		bool result = false;
		ImpactInfo impactInfo = new ImpactInfo();
		int staticActorFlag = GetStaticActorFlag();
		if (physic.SingleLineCheck(world, pForHit.HitLocation + dir * 0.01f, dir, forDistance - (pForHit.Distance + 0.01f), staticActorFlag, ref impactInfo))
		{
			if (physic.SingleLineCheck(world, impactInfo.HitLocation + dir * 0.01f, -dir, impactInfo.Distance + 0.02f, staticActorFlag, ref pRevHit) && pRevHit.InstanceId == pForHit.InstanceId)
			{
				result = true;
			}
		}
		else if (physic.SingleLineCheck(world, forPos + dir * forDistance, -dir, forDistance + 0.01f, staticActorFlag, ref pRevHit) && pRevHit.InstanceId == pForHit.InstanceId)
		{
			result = true;
		}
		return result;
	}

	private static int GetStaticActorFlag()
	{
		int result = 0;
		PhysicsLayerDefine.AddTraceFlagTypeValue(ref result, PhysicTraceType.StaticActor);
		PhysicsLayerDefine.AddTraceFlagTypeValue(ref result, PhysicTraceType.Projectile);
		PhysicsLayerDefine.AddTraceFlagTypeValue(ref result, PhysicTraceType.Monster);
		return result;
	}

	public static bool IsNeedCheckDetailCollider(Entity entity)
	{
		if (entity == null || entity.ID == 0)
		{
			return false;
		}
		return entity.HasTag(37);
	}
}
