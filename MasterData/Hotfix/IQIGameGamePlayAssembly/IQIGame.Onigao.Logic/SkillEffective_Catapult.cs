using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_Catapult : SkillEffective
{
	protected override bool effectiveOne => false;

	protected override ISerializeCustomPOD OnExecute(SkillEffectiveData data, Unit target, SkillEffectiveContext context, int effectiveIndex, out SkillEffectiveResponse startResp)
	{
		startResp = null;
		if (data.effectiveConfig.customConfig is SkillEffective_Catapult_ConfigData skillEffective_Catapult_ConfigData)
		{
			BattleUpdateResultContrller resultCtrl = target.battle.playCtrl.resultCtrl;
			CatapultResponse catapultResponse = ClassPool<CatapultResponse>.Get();
			int i = 0;
			Unit unit = target;
			catapultResponse.respGuid = SkillEffective.GetRespGuid();
			List<IUnit> list = ListPool<IUnit>.Get();
			TargetSelectUtil.GetAllTargetsByRelation(context.skill.executor, skillEffective_Catapult_ConfigData.targetRelation, list);
			LFloat lFloat = new LFloat(isUseRawVal: true, skillEffective_Catapult_ConfigData.range);
			LFloat lFloat2 = lFloat * lFloat;
			for (; i < skillEffective_Catapult_ConfigData.maxCount; i++)
			{
				if (unit == null)
				{
					break;
				}
				BattleUpdatePOD rPOD = BattleUpdateFactory.CreateCatapult(context.skill.executor, catapultResponse.respGuid, i, isStart: true, unit);
				resultCtrl.Add(rPOD);
				SkillEffectivePackageResponse skillEffectivePackageResponse = SkillEffective_Package.PackageOnExecute(skillEffective_Catapult_ConfigData.actions, unit, ref context, effectiveIndex) as SkillEffectivePackageResponse;
				catapultResponse.Add(unit.guid, skillEffectivePackageResponse);
				BattleUpdatePOD rPOD2 = BattleUpdateFactory.CreateCatapult(context.skill.executor, catapultResponse.respGuid, i, isStart: false, unit, skillEffectivePackageResponse);
				resultCtrl.Add(rPOD2);
				if (!skillEffective_Catapult_ConfigData.reSelected)
				{
					list.Remove(unit);
				}
				LFloat lFloat3 = LFloat.zero;
				Unit unit2 = null;
				for (int j = 0; j < list.Count; j++)
				{
					Unit unit3 = (Unit)list.get_Item(j);
					if (unit3 != unit && !unit3.IsDead(waitDead: true))
					{
						LFloat sqrMagnitude = (unit3.pos - unit.pos).sqrMagnitude;
						if (lFloat2 >= sqrMagnitude && (lFloat3 <= LFloat.zero || sqrMagnitude < lFloat3))
						{
							lFloat3 = sqrMagnitude;
							unit2 = unit3;
						}
					}
				}
				unit = unit2;
			}
			ListPool<IUnit>.Put(list);
			SkillEffectiveResponse skillEffectiveResponse = ClassPool.Get<SkillEffectiveResponse>();
			skillEffectiveResponse.effectiveType = data.effectiveConfig.type;
			skillEffectiveResponse.pod = catapultResponse;
			startResp = skillEffectiveResponse;
			return null;
		}
		return null;
	}
}
