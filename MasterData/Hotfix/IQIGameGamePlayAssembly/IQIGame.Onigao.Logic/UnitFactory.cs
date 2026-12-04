using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public static class UnitFactory
{
	private static Dictionary<int, LFloat> tempDict = new Dictionary<int, LFloat>();

	public static BattleUnitPOD CreateHeroPOD(int heroID, int skinID, int[] attr, Dictionary<int, int> skills, int level, Dictionary<int, long> equips, List<int> accessory, int pet)
	{
		CfgHero cfgHero = TableCenter.hero.Get(heroID);
		BattleUnitPOD battleUnitPOD = new BattleUnitPOD();
		battleUnitPOD.configID = heroID;
		battleUnitPOD.skinID = skinID;
		battleUnitPOD.attrs = ArrayExtension.Clone(attr);
		battleUnitPOD.unsafe_initBuff = new List<int>();
		battleUnitPOD.unsafe_skills = new Dictionary<int, int>(skills);
		battleUnitPOD.level = level;
		battleUnitPOD.unitType = 0;
		battleUnitPOD.radius = cfgHero.Radius;
		battleUnitPOD.ai = cfgHero.AI;
		battleUnitPOD.unsafe_equip = new Dictionary<int, long>(equips);
		battleUnitPOD.pet = pet;
		battleUnitPOD.accessory.AddRange(accessory);
		return battleUnitPOD;
	}

	public static BattleTeamPOD CreateMonsterTeamPOD(int monsterTeamID, float powerCoefficient = 1f)
	{
		List<BattleUnitPOD> list = new List<BattleUnitPOD>();
		BattleTeamPOD result = new BattleTeamPOD
		{
			teamIndex = 1,
			monsterTeamID = monsterTeamID,
			unsafe_units = list
		};
		CfgMonsterTeam cfgMonsterTeam = TableCenter.monsterTeam.Get(monsterTeamID);
		for (int i = 0; i < cfgMonsterTeam.MonsterId.Count; i++)
		{
			if (cfgMonsterTeam.MonsterId.get_Item(i) != 0)
			{
				BattleUnitPOD battleUnitPOD = CreateMonsterPOD(cfgMonsterTeam.MonsterId.get_Item(i), cfgMonsterTeam.MonsterLv.get_Item(i), (int)((float)cfgMonsterTeam.MonsterPower.get_Item(i) * powerCoefficient), cfgMonsterTeam.MonsterPowerType.get_Item(i), cfgMonsterTeam.MonsterAttrCorr.get_Item(i));
				battleUnitPOD.formationIndex = cfgMonsterTeam.BornPoint.get_Item(i) - 1;
				list.Add(battleUnitPOD);
			}
		}
		return result;
	}

	private static BattleUnitPOD CreateMonsterPOD(int monsterID, int level, int power, int powerType, IReadOnlyList<int> attrCorr)
	{
		CfgMonster cfgMonster = TableCenter.monster.Get(monsterID);
		List<int> list = ListPool<int>.Get();
		List<int> list2 = ListPool<int>.Get();
		GetMonsterPanelAttr(power, powerType, attrCorr, list, list2, out var nWeakNum);
		int[] array = new int[TableCenter.attribute.DataList.Count + 1];
		for (int i = 0; i < list.Count; i++)
		{
			array[list.get_Item(i)] = list2.get_Item(i);
		}
		ListPool<int>.Put(list);
		ListPool<int>.Put(list2);
		array[1] = array[2];
		array[7] = array[8];
		Dictionary<int, int> dictionary = new Dictionary<int, int>(cfgMonster.Skill.Count);
		for (int j = 0; j < cfgMonster.Skill.Count; j++)
		{
			dictionary.Add(cfgMonster.Skill.get_Item(j), 1);
		}
		int num = 0;
		for (int k = 0; k < cfgMonster.WeakType.Count; k++)
		{
			num |= 1 << cfgMonster.WeakType.get_Item(k);
		}
		return new BattleUnitPOD
		{
			configID = monsterID,
			pid = 0L,
			attrs = array,
			unsafe_skills = dictionary,
			unsafe_initBuff = new List<int>(),
			level = level,
			weaknessPoint = nWeakNum,
			unitType = 1,
			radius = cfgMonster.Radius,
			ai = cfgMonster.AI,
			weaknessType = num,
			unsafe_flankAngle = new List<int>(cfgMonster.SideAngle),
			unsafe_backAngle = new List<int>(cfgMonster.BackAngle)
		};
	}

	public static Unit CreateBattleUnit(Battle battle, int nTeamIndex, BattleUnitPOD rPOD, bool bDefaultAI, bool removePetSkill)
	{
		BattleSceneConfig sceneConfig = BattleSceneGlobal.GetSceneConfig(TableCenter.battleScene.Get(battle.playCtrl.battleSceneID).BattleSceneFile);
		LVector2 bornPos = ((nTeamIndex == 0) ? sceneConfig.redPos.get_Item(rPOD.formationIndex).ToLVector2() : sceneConfig.bluePos.get_Item(rPOD.formationIndex).ToLVector2());
		LVector2 forward = ((nTeamIndex == 0) ? sceneConfig.redForward.ToLVector2() : sceneConfig.blueForward.ToLVector2());
		Unit unit = CreateBattleUnit(battle, rPOD.configID, nTeamIndex, (EUnitType)rPOD.unitType, rPOD.radius.ToLFloat() / LFloat.hundred, bornPos, forward, rPOD.attrs, rPOD.skills, bDefaultAI, rPOD.ai, rPOD.weaknessPoint, (EDamageType)rPOD.weaknessType, rPOD.flankAngle, rPOD.backAngle, rPOD.skinID, rPOD.pet, removePetSkill);
		unit.unitPOD = rPOD;
		return unit;
	}

	public static Unit CreateBattleUnit(Battle battle, int configID, int teamIndex, EUnitType unitType, LFloat radius, LVector2 bornPos, LVector2 forward, IReadOnlyList<int> attrType, IReadOnlyList<int> attrValue, IReadOnlyList<int> skills, bool bDefaultAI, string aiPath, int nMaxWeaknessPoint, EDamageType rWeaknessType, List<int> flankAngle, List<int> backAngle, int nSkinID = 0, int petID = 0, bool removePetSkill = false)
	{
		int[] array = new int[46];
		int num = Math.Min(attrType.Count, attrValue.Count);
		for (int i = 0; i < num; i++)
		{
			array[attrType.get_Item(i)] = attrValue.get_Item(i);
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int j = 0; j < skills.Count; j++)
		{
			dictionary.TryAdd(skills.get_Item(j), 1);
		}
		return CreateBattleUnit(battle, configID, teamIndex, unitType, radius, bornPos, forward, array, dictionary, bDefaultAI, aiPath, nMaxWeaknessPoint, rWeaknessType, flankAngle, backAngle, nSkinID, petID, removePetSkill);
	}

	public static Unit CreateBattleUnit(Battle battle, int configID, int teamIndex, EUnitType unitType, LFloat radius, LVector2 bornPos, LVector2 forward, int[] attrValue, Dictionary<int, int> skills, bool defaultAI, string aiPath, int maxWeaknessPoint, EDamageType weaknessType, List<int> flankAngle = null, List<int> backAngle = null, int nSkinID = 0, int petID = 0, bool removePetSkill = false)
	{
		Unit unit = new Unit
		{
			guid = battle.GenerateUnitID,
			battle = battle,
			teamIndex = teamIndex,
			configID = configID,
			unitType = unitType,
			skinID = nSkinID,
			bornPos = bornPos,
			bornForward = forward
		};
		unit.radius = radius;
		unit.AddComponent<BuffComponent>(ETComponentType.BuffComponent);
		AttributeComponent attributeComponent = unit.AddComponent<AttributeComponent>(ETComponentType.AttributeComponent);
		unit.AddComponent<CustomPropertyComponent>(ETComponentType.CustomPropertyComponent);
		AIComponent aIComponent = unit.AddComponent<AIComponent>(ETComponentType.AIComponet);
		SkillComponent skillComponent = unit.AddComponent<SkillComponent>(ETComponentType.SkillComponent);
		CollisionComponent collisionComponent = unit.AddComponent<CollisionComponent>(ETComponentType.CollisionComponent);
		unit.AddComponent<ChargeComponent>(ETComponentType.ChargeComponent);
		PetComponent petComponent = unit.AddComponent<PetComponent>(ETComponentType.PetComponent);
		unit.AddComponent<WorldDirectionComponent>(ETComponentType.WorldDirectionComponent);
		attributeComponent.Initialize(attrValue);
		skillComponent.Initialize(skills, removePetSkill);
		collisionComponent.Initialize(ECollisionType.Circle, unit.radius, LFloat.zero);
		aIComponent.Initialize(defaultAI, aiPath);
		petComponent.Initialize(petID);
		unit.SetPosWithoutCheck(bornPos, forward);
		unit.maxWeaknessPoint = maxWeaknessPoint;
		unit.weaknessType = weaknessType;
		BattleUtil.InitializeBackstabRange(unit.backstabRange, flankAngle, backAngle);
		return unit;
	}

	public static Totem CreateBattleTotem(Battle battle, Unit summoner, LVector2 bornPos, int duration)
	{
		Totem totem = new Totem();
		totem.guid = battle.GenerateUnitID;
		totem.battle = battle;
		totem.summoner = summoner;
		totem.teamIndex = summoner.teamIndex;
		totem.unitType = EUnitType.Totem;
		totem.bornPos = bornPos;
		totem.duration = duration;
		totem.radius = 0;
		totem.SetPosWithoutCheck(bornPos, LVector2.zero);
		totem.AddComponent<BuffComponent>(ETComponentType.BuffComponent);
		totem.AddComponent<TotemComponent>(ETComponentType.TotemComponent);
		return totem;
	}

	public static void GetMonsterPanelAttr(int power, int powerID, IReadOnlyList<int> monsterCorr, List<int> attrType, List<int> attrValue, out int nWeakNum)
	{
		tempDict.Clear();
		CfgMonsterPowerType cfgMonsterPowerType = TableCenter.monsterPowerType.Get(powerID);
		nWeakNum = cfgMonsterPowerType.WeakNum;
		int count = cfgMonsterPowerType.AttType.Count;
		for (int i = 0; i < count; i++)
		{
			tempDict.TryAdd(cfgMonsterPowerType.AttType.get_Item(i), (int)(power * new LFloat(isUseRawVal: true, cfgMonsterPowerType.AttValue.get_Item(i))).Round());
		}
		for (int j = 0; j < monsterCorr.Count; j++)
		{
			CfgMonsterAttrCorrect cfgMonsterAttrCorrect = TableCenter.monsterAttrCorrect.Get(monsterCorr.get_Item(j));
			for (int k = 0; k < cfgMonsterAttrCorrect.AttType.Count; k++)
			{
				if (cfgMonsterAttrCorrect.AttType.get_Item(k) != 0 && tempDict.TryGetValue(cfgMonsterAttrCorrect.AttType.get_Item(k), out var value))
				{
					tempDict.set_Item(cfgMonsterAttrCorrect.AttType.get_Item(k), value * new LFloat(isUseRawVal: true, cfgMonsterAttrCorrect.AttValue.get_Item(k)));
				}
			}
			for (int l = 0; l < cfgMonsterAttrCorrect.NonFixAttType.Count; l++)
			{
				if (cfgMonsterAttrCorrect.NonFixAttType.get_Item(l) != 0)
				{
					if (tempDict.ContainsKey(cfgMonsterAttrCorrect.NonFixAttType.get_Item(l)))
					{
						LogicLog.LogError($"不受power影响的属性不可叠加,{cfgMonsterAttrCorrect.Id}:{cfgMonsterAttrCorrect.NonFixAttType.get_Item(l)}");
					}
					else
					{
						tempDict.set_Item(cfgMonsterAttrCorrect.NonFixAttType.get_Item(l), cfgMonsterAttrCorrect.NonFixAttValue.get_Item(l).ToLFloat());
					}
				}
			}
		}
		foreach (KeyValuePair<int, LFloat> item in tempDict)
		{
			attrType.Add(item.Key);
			attrValue.Add((int)item.Value.Round());
		}
	}
}
