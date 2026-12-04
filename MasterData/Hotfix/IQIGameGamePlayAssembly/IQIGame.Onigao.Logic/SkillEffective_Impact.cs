using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Collision2D;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_Impact : SkillEffective
{
	protected override bool effectiveOne => true;

	protected override ISerializeCustomPOD OnExecute(SkillEffectiveData data, Unit target, SkillEffectiveContext context, int effectiveIndex, out SkillEffectiveResponse startResp)
	{
		startResp = null;
		if (data.effectiveConfig.customConfig is SkillEffective_Impact_ConfigData skillEffective_Impact_ConfigData)
		{
			ImpactResponse impactResponse = ClassPool<ImpactResponse>.Get();
			Unit executor = context.skill.executor;
			BattleCollisionController collisionCtrl = executor.battle.playCtrl.collisionCtrl;
			BattleMapController mapCtrl = executor.battle.playCtrl.mapCtrl;
			LVector2 pos = executor.pos;
			LVector2 lVector = ((context.selectParam.aspect == LVector2.zero) ? executor.forward : context.selectParam.aspect.normalized);
			LFloat maxDistance = new LFloat(isUseRawVal: true, skillEffective_Impact_ConfigData.maxLength);
			maxDistance = GetImpactByMapDistance(mapCtrl, executor, pos, lVector, maxDistance);
			maxDistance = GetImpactByCollision(collisionCtrl, skillEffective_Impact_ConfigData, executor, pos, lVector, maxDistance, out var hitUnit);
			maxDistance = GetImpactByMapNode(mapCtrl, executor, pos, lVector, maxDistance, out var hitOutside);
			if (hitOutside)
			{
				hitUnit = 0;
			}
			LVector2 lVector2 = pos + lVector * maxDistance;
			impactResponse.speed = new LFloat(isUseRawVal: true, skillEffective_Impact_ConfigData.speed);
			impactResponse.aspect = lVector;
			impactResponse.targetPos = lVector2;
			SkillEffectiveResponse skillEffectiveResponse = ClassPool.Get<SkillEffectiveResponse>();
			skillEffectiveResponse.effectiveType = data.effectiveConfig.type;
			skillEffectiveResponse.pod = impactResponse;
			startResp = skillEffectiveResponse;
			executor.SetPosWithoutCheck(lVector2, LVector2.zero);
			if (hitUnit > 0)
			{
				Unit unit = executor.battle.playCtrl.unitCtrl.GetUnit(hitUnit);
				ETargetRelation targetRelation = (ETargetRelation)skillEffective_Impact_ConfigData.targetRelation;
				if ((BattleUtil.CheckRelation(executor, unit) & targetRelation) > ETargetRelation.None)
				{
					impactResponse.packageResp = SkillEffective_Package.PackageOnExecute(skillEffective_Impact_ConfigData.actions, unit, ref context, effectiveIndex) as SkillEffectivePackageResponse;
				}
			}
			return impactResponse;
		}
		return null;
	}

	private LFloat GetImpactByMapDistance(BattleMapController mapCtrl, Unit unit, LVector2 startPos, LVector2 dir, LFloat maxDistance)
	{
		Utils.TestRayCircle(LVector2.zero, mapCtrl.radius - unit.radius, startPos, dir, out var t);
		if (!(t > LFloat.zero))
		{
			return maxDistance;
		}
		return LMath.Min(t, maxDistance);
	}

	private LFloat GetImpactByCollision(BattleCollisionController collisionCtrl, SkillEffective_Impact_ConfigData config, Unit unit, LVector2 startPos, LVector2 dir, LFloat maxDistance, out int hitUnit)
	{
		hitUnit = 0;
		List<LVector2> list = ListPool<LVector2>.Get();
		list.Add(startPos + dir * unit.radius);
		for (int i = 0; i < config.checkNum; i++)
		{
			LFloat lFloat = unit.radius * (i + 1) / config.checkNum;
			list.Add(startPos + new LVector2(-dir.y, dir.x) * lFloat);
			list.Add(startPos + new LVector2(dir.y, -dir.x) * lFloat);
		}
		int selfCollisionId = unit.GetComponent<CollisionComponent>(ETComponentType.CollisionComponent)?.collisionId ?? 0;
		for (int j = 0; j < list.Count; j++)
		{
			LVector2 origin = list.get_Item(j);
			if (collisionCtrl.RayCast(new Ray2D(origin, dir), out var ret, out var hitUnitGuid, maxDistance, selfCollisionId))
			{
				maxDistance = ret.distance;
				hitUnit = hitUnitGuid;
			}
		}
		ListPool<LVector2>.Put(list);
		return maxDistance;
	}

	private LFloat GetImpactByMapNode(BattleMapController mapCtrl, Unit unit, LVector2 startPos, LVector2 dir, LFloat maxDistance, out bool hitOutside)
	{
		hitOutside = false;
		LVector2 worldPos = startPos + dir * maxDistance;
		if (mapCtrl.MapCanUse(unit.guid, worldPos, unit.radius, EBattleMapObstructType.OutSide))
		{
			return maxDistance;
		}
		hitOutside = true;
		LFloat lFloat = BattleMapHelper.CellWidth / 2.ToLFloat();
		LFloat lFloat2 = maxDistance;
		LFloat lFloat3 = LFloat.zero;
		for (LFloat lFloat4 = maxDistance - lFloat; lFloat4 > LFloat.zero; lFloat4 -= lFloat)
		{
			LVector2 worldPos2 = startPos + dir * lFloat4;
			if (mapCtrl.MapCanUse(unit.guid, worldPos2, unit.radius, EBattleMapObstructType.OutSide))
			{
				lFloat3 = lFloat4;
				break;
			}
			lFloat2 = lFloat4;
		}
		if (lFloat3 <= LFloat.zero)
		{
			return LFloat.zero;
		}
		for (int i = 0; i < 8; i++)
		{
			LFloat lFloat5 = (lFloat3 + lFloat2) / 2.ToLFloat();
			LVector2 worldPos3 = startPos + dir * lFloat5;
			if (mapCtrl.MapCanUse(unit.guid, worldPos3, unit.radius, EBattleMapObstructType.OutSide))
			{
				lFloat3 = lFloat5;
			}
			else
			{
				lFloat2 = lFloat5;
			}
		}
		return lFloat3;
	}
}
