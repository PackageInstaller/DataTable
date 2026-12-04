using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_Summon : SkillEffective
{
	protected override ISerializeCustomPOD OnExecute(SkillEffectiveData data, Unit target, SkillEffectiveContext context, int effectiveIndex, out SkillEffectiveResponse startResp)
	{
		startResp = null;
		if (data.effectiveConfig.customConfig is SkillEffective_Summon_ConfigData skillEffective_Summon_ConfigData)
		{
			Unit executor = context.skill.executor;
			if (executor.summon.Count >= skillEffective_Summon_ConfigData.maxCount)
			{
				return null;
			}
			BattlePlayController playCtrl = executor.battle.playCtrl;
			BattleMapController mapCtrl = playCtrl.mapCtrl;
			LVector2 pos = target.pos;
			LVector2 forward = target.forward;
			LFloat radius = target.radius;
			int teamIndex = executor.teamIndex;
			LVector2 lVector = new LVector2(new LFloat(isUseRawVal: true, skillEffective_Summon_ConfigData.posX), new LFloat(isUseRawVal: true, skillEffective_Summon_ConfigData.posY));
			if (lVector != LVector2.zero)
			{
				LFloat lFloat = LMath.AngleInt(forward.ToLVector3XZ(LFloat.zero), LVector3.forward);
				if (forward.x > 0)
				{
					lFloat = 2 * LFloat.PI - lFloat;
				}
				LFloat lFloat2 = LMath.Cos(lFloat);
				LFloat lFloat3 = LMath.Sin(lFloat);
				lVector = new LVector2(lVector.x * lFloat2 - lVector.y * lFloat3, lVector.x * lFloat3 + lVector.y * lFloat2);
			}
			LVector2 pos2 = pos + lVector;
			if (!skillEffective_Summon_ConfigData.isTotem && !mapCtrl.MapCanUse(0, pos2, radius) && !mapCtrl.GetMapCanUse(0, pos2, radius, out pos2))
			{
				return null;
			}
			AttributeComponent component = executor.GetComponent<AttributeComponent>(ETComponentType.AttributeComponent);
			List<int> list = ListPool<int>.Get();
			List<int> list2 = ListPool<int>.Get();
			int nWeakNum = 0;
			if (skillEffective_Summon_ConfigData.power > 0)
			{
				UnitFactory.GetMonsterPanelAttr(skillEffective_Summon_ConfigData.power, skillEffective_Summon_ConfigData.powerType, skillEffective_Summon_ConfigData.attrCorr, list, list2, out nWeakNum);
			}
			else
			{
				for (int i = 0; i < BattleConst.SummonAttrType.Length; i++)
				{
					EAttributeType eAttributeType = BattleConst.SummonAttrType[i];
					list.Add((int)eAttributeType);
					int panel = component.GetPanel(eAttributeType);
					list2.Add(panel);
				}
			}
			CfgMonster cfgMonster = TableCenter.monster.Get(skillEffective_Summon_ConfigData.monsterID);
			EDamageType eDamageType = EDamageType.None;
			for (int j = 0; j < cfgMonster.WeakType.Count; j++)
			{
				eDamageType = (EDamageType)((int)eDamageType | (1 << cfgMonster.WeakType.get_Item(j)));
			}
			Unit unit = UnitFactory.CreateBattleUnit(playCtrl.battle, skillEffective_Summon_ConfigData.monsterID, teamIndex, EUnitType.Monster, cfgMonster.Radius.ToLFloat() / LFloat.hundred, pos2, forward, list, list2, cfgMonster.Skill, bDefaultAI: true, cfgMonster.AI, nWeakNum, eDamageType, new List<int>(cfgMonster.SideAngle), new List<int>(cfgMonster.BackAngle));
			unit.deadWithSummoner = skillEffective_Summon_ConfigData.deadWithSummoner;
			playCtrl.unitCtrl.AddUnit(unit);
			executor.summon.Add(unit);
			unit.summoner = executor;
			ListPool<int>.Put(list);
			ListPool<int>.Put(list2);
			AttributeComponent component2 = unit.GetComponent<AttributeComponent>(ETComponentType.AttributeComponent);
			for (int k = 0; k < skillEffective_Summon_ConfigData.specialAttr.Count; k++)
			{
				SkillEffective_Summon_ConfigData.SummonAttrData summonAttrData = skillEffective_Summon_ConfigData.specialAttr.get_Item(k);
				EAttributeType attrType = summonAttrData.attrType;
				LFloat attrRate = summonAttrData.attrRate;
				int formula = summonAttrData.formula;
				LFloat val = ((formula != 0) ? Formula.Calculate<LFloat>(formula, executor, unit) : (attrRate * component.Get(attrType)));
				component2.Set(attrType, LMath.Round(val).ToInt());
			}
			SummonResponse summonResponse = ClassPool.Get<SummonResponse>();
			summonResponse.SetUnit(unit, executor);
			unit.OnEnable();
			summonResponse.isTotem = skillEffective_Summon_ConfigData.isTotem;
			if (skillEffective_Summon_ConfigData.isTotem)
			{
				unit.SetObstructEnabled(enabled: false);
				unit.unitType = EUnitType.Totem;
			}
			SkillEffectiveResponse skillEffectiveResponse = ClassPool.Get<SkillEffectiveResponse>();
			skillEffectiveResponse.effectiveType = 20;
			skillEffectiveResponse.pod = summonResponse;
			startResp = skillEffectiveResponse;
			return summonResponse;
		}
		return null;
	}
}
