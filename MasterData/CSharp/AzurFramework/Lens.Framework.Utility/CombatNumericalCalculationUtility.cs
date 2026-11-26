using System;
using System.Collections.Generic;
using System.Text;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Framework.Utility;

public static class CombatNumericalCalculationUtility
{
	public enum SourceDataType
	{
		Self,
		Target,
		Source,
		SourcePlayer
	}

	public enum DamageType
	{
		Damage,
		Heal,
		Rebound,
		LeechHp
	}

	public struct OutputDamageData
	{
		public float outputDamage;

		public float realDamage;

		public float texFreeDamage;

		public bool isCritical;

		public bool isShield;

		public bool changeHp;

		public static OutputDamageData s_null = new OutputDamageData
		{
			outputDamage = 0f,
			realDamage = 0f,
			texFreeDamage = 0f,
			isCritical = false,
			isShield = false,
			changeHp = false
		};
	}

	public enum ItemType
	{
		function,
		entityVariable,
		logicOperator,
		elementVariable,
		constVariable
	}

	public enum TargetType
	{
		none,
		self,
		target,
		source,
		sourceplayer
	}

	public static int SkillVerifyType_SkillVerifyTypeElem = 2;

	private static readonly HashSet<int> s_blockFormulaIdArr = new HashSet<int>();

	private static int s_formulaID;

	private static readonly Stack<float> s_result = new Stack<float>();

	private static bool s_dmgFormulaOut;

	private static readonly List<string> s_formulaOut = new List<string>(16);

	private static readonly StringBuilder s_sb = new StringBuilder(256);

	public static ISnapshotPropertyManager SnapshotPropertyManager { get; set; }

	public static IBattleConfigManager BattleConfigManager { get; set; }

	public static IElementFormulaConfig ElementFormulaConfig { get; set; }

	public static IDPSRecordManager DPSRecordManager { get; set; }

	public static IWorldModeProvider WorldModeProvider { get; set; }

	public static IGlobalParamProvider GlobalParamProvider { get; set; }

	public static ITableDataProvider TableDataProvider { get; set; }

	public static IExternalServices ExternalServices { get; set; }

	public static int CampType_Player { get; set; }

	public static int CampType_Monster { get; set; }

	public static int DamageType_Real { get; set; }

	public static int DamageType_Dummy { get; set; }

	public static int DamageType_Heal { get; set; }

	public static int DamageType_Weakness { get; set; }

	public static int DamageType_Shield { get; set; }

	public static int DamageType_StackOverLimit { get; set; }

	public static int DamageType_RangePhysical { get; set; }

	public static int ATK { get; set; }

	public static int DEF { get; set; }

	public static int MDEF { get; set; }

	public static int PIERCING { get; set; }

	public static int MPIERCING { get; set; }

	public static int PERPIERCING { get; set; }

	public static int PERMPIERCING { get; set; }

	public static int CRI { get; set; }

	public static int CRI_DMG { get; set; }

	public static int CRI_DEFENSE { get; set; }

	public static int CRI_SUFFERDMGDOWN { get; set; }

	public static int SHOOT_DMGUP { get; set; }

	public static int SUFFER_DMGDOWN { get; set; }

	public static int SHOOT_HEALUP { get; set; }

	public static int SUFFER_HEALUP { get; set; }

	public static int PHYSICAL_SHOOTDMGUP { get; set; }

	public static int PHYSICAL_SUFFERDMGDOWN { get; set; }

	public static int MAGIC_SHOOTDMGDUP { get; set; }

	public static int MAGIC_SUFFERDMGDOWN { get; set; }

	public static int NORMAL_SHOOTDMGUP { get; set; }

	public static int NORMAL_DEFENSE { get; set; }

	public static int WP_BREAK_DMGUP { get; set; }

	public static int WP_BREAK_DIRECT_DMGUP { get; set; }

	public static int WDM_MIN { get; set; }

	public static int WDM_MAX { get; set; }

	public static int WDM_NORMAL { get; set; }

	public static int WDM_PHYSICAL { get; set; }

	public static int WDM_MAGIC { get; set; }

	public static int WDM_TAG_HEAVYATTACK { get; set; }

	public static int SHIELD { get; set; }

	public static int REBOUND { get; set; }

	public static int LEECH { get; set; }

	public static int MASTERY { get; set; }

	public static int ATTACK_SHOOTDMGUP { get; set; }

	public static int ATTACK_SUFFERDMGDOWN { get; set; }

	public static int CHARGEDATTACK_SHOOTDMGUP { get; set; }

	public static int CHARGEDATTACK_SUFFERDMGDOWN { get; set; }

	public static int SKILL_SHOOTDMGUP { get; set; }

	public static int SKILL_SUFFERDMGDOWN { get; set; }

	public static int AERIALATTACK_SHOOTDMGUP { get; set; }

	public static int AERIALATTACK_SUFFERDMGDOWN { get; set; }

	public static int ULTRAATTACK_SHOOTDMGUP { get; set; }

	public static int ULTRAATTACK_SUFFERDMGDOWN { get; set; }

	public static int BREAK_VALUE { get; set; }

	public static int MASTERY_INC { get; set; }

	public static int INTERRUPTION_LEVEL { get; set; }

	public static int RESTRAINT_DAMAGE_RATE { get; set; }

	public static int BE_RESTRAINT_DAMAGE_RATE { get; set; }

	public static int ETrigger_BeforeCriticalDamage { get; set; }

	public static int ETrigger_AttackHpIndexChange { get; set; }

	public static int ETrigger_MonsterHpIndexChange { get; set; }

	public static int SKT_NormalAttack { get; set; }

	public static int SKT_WhackAttack { get; set; }

	public static int SKT_NormalSkill { get; set; }

	public static int SKT_PetNormalSkill { get; set; }

	public static int SKT_PetUltraSkill { get; set; }

	public static int SKT_AerialAttack { get; set; }

	public static int SKT_UltraSkill { get; set; }

	public static int SEV_ROGUE_CURRENCY { get; set; }

	public static int SEV_STACKELEMENT_CONSUME { get; set; }

	public static int SEV_HERO_GRADE { get; set; }

	public static int SEV_BLOOD_DECAY { get; set; }

	public static int SEV_OVER_HEAL { get; set; }

	public static int SEV_CURRENT_TOTAL_HEALTH { get; set; }

	public static int SEV_TOTAL_MAX_HEALTH { get; set; }

	public static int SEV_LINK_SKILL_DMG { get; set; }

	public static int PET_COMBOBREAK_THRESHOLD_FORMULA { get; set; }

	public static float MASTERY_CONSTANT { get; set; } = 1f;

	public static float MASTERY_CONSTANT_1 { get; set; } = 1f;

	public static int DamageMinimun_SpecialMinimunValue { get; set; }

	public static int ETag_TriggerAccumulatedHit { get; set; }

	public static int ETag_System { get; set; }

	public static void AddBlockFormulaId(int formulaId)
	{
		s_blockFormulaIdArr.Add(formulaId);
	}

	public static void ClearBlockFormulaId()
	{
		s_blockFormulaIdArr.Clear();
	}

	private static bool _CheckBlockFormulaId(int id)
	{
		return s_blockFormulaIdArr.Contains(id);
	}

	public static float Calculate(IFormulaTable formulaData, IFormulaElement element, List<int> functionParams, ICombatNumericalUnit self, ICombatNumericalUnit target, ICombatNumericalUnit source)
	{
		s_formulaID = formulaData.id;
		return InnerCalculate(formulaData.formula, element, functionParams, self, target, source);
	}

	private static float InnerCalculate(IFormulaItem[] items, IFormulaElement element, List<int> functionParams, ICombatNumericalUnit self, ICombatNumericalUnit target, ICombatNumericalUnit source)
	{
		s_result.Clear();
		if (s_dmgFormulaOut)
		{
			s_formulaOut.Clear();
		}
		foreach (IFormulaItem formulaItem in items)
		{
			SourceDataType sType = SourceDataType.Self;
			ICombatNumericalUnit combatNumericalUnit;
			switch (formulaItem.targetType)
			{
			case 1:
				combatNumericalUnit = self;
				sType = SourceDataType.Self;
				break;
			case 2:
				combatNumericalUnit = target;
				sType = SourceDataType.Target;
				break;
			case 3:
				combatNumericalUnit = source;
				sType = SourceDataType.Source;
				break;
			case 4:
				combatNumericalUnit = ExternalServices?.GetEntity(source.playerId);
				sType = SourceDataType.SourcePlayer;
				if (combatNumericalUnit == null)
				{
					return -1f;
				}
				break;
			default:
				combatNumericalUnit = null;
				break;
			}
			switch (formulaItem.elementType)
			{
			case 1:
				CalcAttributeInEntity(formulaItem, functionParams, combatNumericalUnit, element, sType, source, self);
				break;
			case 3:
				s_result.Push((float)GetFunctionParams(formulaItem.typeInt, element, functionParams) * formulaItem.prefix);
				if (s_dmgFormulaOut)
				{
					s_formulaOut.Add($"({GetFunctionParams(formulaItem.typeInt, element, functionParams)} * {formulaItem.prefix}) ");
				}
				break;
			case 2:
			{
				float b = s_result.Pop();
				float num = s_result.Pop();
				s_result.Push(CalcByOperator(num, b, formulaItem.typeInt));
				if (s_dmgFormulaOut)
				{
					s_formulaOut.Insert(s_formulaOut.Count - 1, DPSRecordManager?.operators?.get_Item(formulaItem.typeInt) + " ");
				}
				break;
			}
			case 4:
				if (formulaItem.isFilter)
				{
					s_result.Push((float)(1L << (int)formulaItem.customMyFloat));
					if (s_dmgFormulaOut)
					{
						s_formulaOut.Add($"{1L << (int)formulaItem.customMyFloat} ");
					}
				}
				else
				{
					s_result.Push(formulaItem.customMyFloat);
					if (s_dmgFormulaOut)
					{
						s_formulaOut.Add($"{formulaItem.customMyFloat} ");
					}
				}
				break;
			case 0:
				if (s_dmgFormulaOut)
				{
					s_formulaOut.Insert(s_formulaOut.Count - 1, DPSRecordManager?.functions?.get_Item(formulaItem.typeInt) + " ");
				}
				switch (formulaItem.typeInt)
				{
				case 0:
				{
					float num2 = s_result.Pop();
					float num3 = s_result.Pop();
					float num4 = s_result.Pop();
					s_result.Push((num4 > 0f) ? num3 : num2);
					break;
				}
				case 1:
				{
					float b = s_result.Pop();
					float num = s_result.Pop();
					s_result.Push(Mathf.Max(num, b));
					break;
				}
				case 2:
				{
					float b = s_result.Pop();
					float num = s_result.Pop();
					s_result.Push(Mathf.Min(num, b));
					break;
				}
				case 3:
				{
					float b = s_result.Pop();
					float num = s_result.Pop();
					s_result.Push((num > 0f && b > 0f) ? 1f : 0f);
					break;
				}
				case 4:
				{
					float b = s_result.Pop();
					float num = s_result.Pop();
					s_result.Push((num > 0f || b > 0f) ? 1f : 0f);
					break;
				}
				case 5:
					if (element != null && ExternalServices != null)
					{
						s_result.Push((float)ExternalServices.RandomRange(element, 0, 10000));
					}
					else
					{
						s_result.Push((float)UnityEngine.Random.Range(0, 10000));
					}
					break;
				case 6:
					s_result.Push((float)(GlobalParamProvider?.GetWorldLevel() ?? 0));
					break;
				case 7:
				{
					float num = s_result.Pop();
					s_result.Push((float)Mathf.FloorToInt(num));
					break;
				}
				case 8:
				{
					float num = s_result.Pop() + 0.5f;
					s_result.Push((float)Mathf.RoundToInt(num));
					break;
				}
				case 9:
				{
					float num = s_result.Pop();
					s_result.Push((float)Mathf.RoundToInt(num));
					break;
				}
				case 10:
				{
					float num = s_result.Pop();
					s_result.Push((float)(GlobalParamProvider?.GetActivityAttr((int)Math.Round(num)) ?? 0));
					break;
				}
				default:
					throw new Exception($"公式 : {s_formulaID} - 不支持的函数: {formulaItem.typeInt}");
				}
				break;
			}
		}
		if (s_result.Count != 1)
		{
			throw new Exception($"公式 : {s_formulaID} - 解析错误");
		}
		return s_result.Pop();
	}

	private static int GetFunctionParams(int index, IFormulaElement element, List<int> functionParams)
	{
		return element?.FunctionParams(index) ?? functionParams.get_Item(index);
	}

	private static void CalcAttributeInEntity(IFormulaItem item, List<int> functionParams, ICombatNumericalUnit data, IFormulaElement element, SourceDataType sType, ICombatNumericalUnit sourceData = null, ICombatNumericalUnit attackData = null)
	{
		if (item.typeInt == SHIELD)
		{
			CalcShieldValue(item, data, element, sType);
		}
		else if (item.typeInt >= 0)
		{
			CalcSpecificAttributeValue(item, data, element, sType);
		}
		else if (data != null)
		{
			CalcAttributeValue(item, functionParams, data, element, sType, sourceData, attackData);
		}
	}

	private static void CalcShieldValue(IFormulaItem item, ICombatNumericalUnit data, IFormulaElement element, SourceDataType sType)
	{
		float num = 0f;
		if ((element != null && element.snapshot) || data.isDead)
		{
			ulong key = (data.isDead ? ((ulong)data.entityId) : element.snapshotKey);
			int entityId = (data.isDead ? data.entityId : GetSnapshotEntityId(element, sType));
			num = SnapshotPropertyManager.GetShieldOutputValue(entityId, key);
		}
		else
		{
			num = data.ShieldOutputValue();
		}
		s_result.Push(num * item.prefix);
		if (s_dmgFormulaOut)
		{
			s_formulaOut.Add($"({num} * {item.prefix}) ");
		}
	}

	private static void CalcSpecificAttributeValue(IFormulaItem item, ICombatNumericalUnit data, IFormulaElement element, SourceDataType sType)
	{
		float num = 0f;
		bool num2 = element?.snapshot ?? false;
		bool isDead = data.isDead;
		if (num2 | isDead)
		{
			ulong key = (isDead ? ((ulong)data.entityId) : element.snapshotKey);
			int entityId = (isDead ? data.entityId : GetSnapshotEntityId(element, sType));
			switch (item.customInt)
			{
			case 0:
				num = SnapshotPropertyManager?.GetBattlePropertyCurrentValue(entityId, key, item.typeInt) ?? num;
				break;
			case 1:
				num = SnapshotPropertyManager?.GetExternalBaseValue(entityId, key, item.typeInt) ?? num;
				break;
			case 2:
				num = SnapshotPropertyManager?.GetExternalExtraValue(entityId, key, item.typeInt) ?? num;
				break;
			case 3:
				num = SnapshotPropertyManager?.GetExternalPercentValue(entityId, key, item.typeInt) ?? num;
				break;
			case 4:
				num = SnapshotPropertyManager?.GetBaseValue(entityId, key, item.typeInt) ?? num;
				break;
			case 5:
				num = SnapshotPropertyManager?.GetDynamicExtraChangeValue(entityId, key, item.typeInt) ?? num;
				break;
			case 6:
				num = SnapshotPropertyManager?.GetDynamicChangePercentValue(entityId, key, item.typeInt) ?? num;
				break;
			}
		}
		else
		{
			IBattlePropertyData battlePropertyData = data.GetBattlePropertyData(item.typeInt);
			switch (item.customInt)
			{
			case 0:
				num = GetAliveValue(item.typeInt, data, element);
				break;
			case 1:
				num = battlePropertyData?.externalBaseProperty ?? num;
				break;
			case 2:
				num = battlePropertyData?.externalExtraValue ?? num;
				break;
			case 3:
				num = battlePropertyData?.externalPercentValue ?? num;
				break;
			case 4:
				num = battlePropertyData?.baseValue ?? num;
				break;
			case 5:
				num = battlePropertyData?.GetDynamicExtraChangeValue() ?? num;
				break;
			case 6:
				num = battlePropertyData?.GetDynamicChangePercentValue() ?? num;
				break;
			}
		}
		s_result.Push(num * item.prefix);
		if (s_dmgFormulaOut)
		{
			s_formulaOut.Add($"({num} * {item.prefix}) ");
		}
	}

	private static void CalcAttributeValue(IFormulaItem item, List<int> functionParams, ICombatNumericalUnit data, IFormulaElement element, SourceDataType sType, ICombatNumericalUnit sourceData = null, ICombatNumericalUnit attackData = null)
	{
		float num = 0f;
		bool flag = element?.snapshot ?? false;
		bool isDead = data.isDead;
		ulong key = 0uL;
		int entityId = 0;
		if (flag | isDead)
		{
			key = (isDead ? ((ulong)data.entityId) : element.snapshotKey);
			entityId = (isDead ? data.entityId : GetSnapshotEntityId(element, sType));
		}
		switch (item.typeInt)
		{
		case -1:
		{
			int elementId = ((item.customInt >= 0) ? item.customInt : GetFunctionParams(-item.customInt, element, functionParams));
			num = (float)data.GetElementTotalLayer(elementId) * item.prefix;
			break;
		}
		case -2:
			num = ((!(flag | isDead)) ? data.LocalHp : (SnapshotPropertyManager?.GetHp(entityId, key) ?? 0f));
			num *= item.prefix;
			break;
		case -3:
			num = ((!(flag | isDead)) ? data.sp : (SnapshotPropertyManager?.GetSp(entityId, key) ?? 0f));
			num *= item.prefix;
			break;
		case -6:
		{
			int curSkillId2 = data.curSkillId;
			ISkillTargetRecord skillTargetRecord = data.GetSkillTargetRecord(curSkillId2);
			num = (float)(skillTargetRecord.hitEnemyTargetTotalCount + skillTargetRecord.hitFriendTargetsTotalCount) * item.prefix;
			break;
		}
		case -7:
		{
			int curSkillId3 = data.curSkillId;
			num = (float)data.GetSkillTargetRecord(curSkillId3).hitEnemyTargetTotalCount * item.prefix;
			break;
		}
		case -8:
		{
			int curSkillId = data.curSkillId;
			num = (float)data.GetSkillTargetRecord(curSkillId).hitFriendTargetsTotalCount * item.prefix;
			break;
		}
		case -9:
		{
			int curSkillId4 = data.curSkillId;
			num = (float)data.GetSkillTargetRecord(curSkillId4).currentFrameHitTargetCount * item.prefix;
			break;
		}
		case -11:
			num = (float)data.configId * item.prefix;
			break;
		case -12:
			num = data.chargingTime * 1000f * item.prefix;
			break;
		case -13:
			num = (float)(ExternalServices?.GetHeroOfPet(data)?.configId ?? (-1)) * item.prefix;
			break;
		case -14:
			if (sourceData != null && attackData != null)
			{
				num = ((item.customInt == 0) ? data.GetHitValue(sourceData, attackData) : data.GetHitValue(sourceData));
			}
			else
			{
				num = 0f;
			}
			break;
		case -15:
		{
			int num3 = ((item.customInt >= 0) ? item.customInt : GetFunctionParams(-item.customInt, element, functionParams));
			num = ((!(flag | isDead)) ? ((float)(data.consumePackElementCount.TryGetValue(num3, out var value) ? value : 0)) : (SnapshotPropertyManager?.GetConsumeElementPackCount(entityId, key, num3) ?? 0f));
			break;
		}
		case -16:
			num += data.ShieldOutputValue();
			break;
		default:
			if (item.typeInt == SEV_ROGUE_CURRENCY)
			{
				num = (ExternalServices.IsRogueWorld() ? ExternalServices.GetRogueCurrencyNum() : 0f);
			}
			else if (item.typeInt == SEV_STACKELEMENT_CONSUME)
			{
				ICombatNumericalUnit combatNumericalUnit = null;
				ICombatNumericalUnit combatNumericalUnit2 = ExternalServices?.GetPlayer(data.playerId);
				combatNumericalUnit = data.GetConsumeRecordOwner(combatNumericalUnit2);
				int functionParams2 = GetFunctionParams(-item.customInt, element, functionParams);
				IFormulaElement existElement = data.GetExistElement(functionParams2);
				if (existElement == null && combatNumericalUnit2 != null)
				{
					existElement = combatNumericalUnit2.GetExistElement(functionParams2);
				}
				ulong? num2 = existElement?.uniqueId;
				num = ((combatNumericalUnit == null || !num2.HasValue) ? 0f : combatNumericalUnit.GetTotalConsumeByElementConfig(num2.Value));
			}
			else if (item.typeInt == SEV_HERO_GRADE)
			{
				num = data.star;
			}
			else if (item.typeInt == SEV_BLOOD_DECAY)
			{
				num = data.GetBloodDecayCount(GetFunctionParams(-item.customInt, element, functionParams));
			}
			else if (item.typeInt == SEV_OVER_HEAL)
			{
				num = data.OverHeal;
			}
			else if (item.typeInt == SEV_CURRENT_TOTAL_HEALTH)
			{
				num = data.GetTotalHp();
			}
			else if (item.typeInt == SEV_TOTAL_MAX_HEALTH)
			{
				num = data.GetTotalMaxHp();
			}
			else if (item.typeInt == SEV_LINK_SKILL_DMG)
			{
				num = data.GetLinkDmg();
			}
			break;
		case -10:
		case -5:
		case -4:
			break;
		}
		s_result.Push(num);
		if (s_dmgFormulaOut)
		{
			s_formulaOut.Add($"{num} ");
		}
	}

	private static float CalcByOperator(float v1, float v2, int logicOperator)
	{
		switch (logicOperator)
		{
		case 0:
			return (v1 > v2) ? 1 : 0;
		case 1:
			return (v1 < v2) ? 1 : 0;
		case 2:
			return (v1 == v2) ? 1 : 0;
		case 3:
			return (v1 >= v2) ? 1 : 0;
		case 4:
			return (v1 <= v2) ? 1 : 0;
		case 5:
			return (v1 != v2) ? 1 : 0;
		case 6:
			return v1 + v2;
		case 7:
			return v1 - v2;
		case 8:
			return v1 * v2;
		case 9:
			if (v2 == 0f)
			{
				ExternalServices?.LogDebug($"公式 {s_formulaID} - 分母为0");
				return 0f;
			}
			return v1 / v2;
		case 10:
			return (int)v1 & (int)v2;
		case 11:
			return (int)v1 | (int)v2;
		default:
			throw new Exception($"公式 {s_formulaID} - 不支持的运算符：{logicOperator}");
		}
	}

	public static OutputDamageData GetOutput(IDamageElementBase damageElementBase, ICombatNumericalUnit attacker, ICombatNumericalUnit executor, ICombatNumericalUnit source, int skillGroupId, int criticalRandom, int functionId)
	{
		if (attacker == null || source == null || executor == null || !attacker.IsValid() || !source.IsValid() || !executor.IsValid())
		{
			return default;
		}
		IDamageElementParams config = damageElementBase.config;
		if (config.damageType == DamageType_Real || config.damageType == DamageType_Dummy)
		{
			return GetOutputRealDamage(damageElementBase, attacker, executor, source, skillGroupId);
		}
		if (config.damageType == DamageType_Heal)
		{
			return GetOutputHeal(damageElementBase, attacker, executor, source, functionId);
		}
		if (config.damageType == DamageType_Weakness)
		{
			float num = WorldModeProvider?.GetWorldEventConflictPer(attacker) ?? 1f;
			if (num < 1f)
			{
				LogLocalBreakSkip(damageElementBase, executor, attacker, config.damageType, $"WorldEventConflict({num})");
				return default;
			}
			return GetOutputWeaknessDamage(damageElementBase, attacker, executor, source, skillGroupId, functionId);
		}
		if (config.damageType == DamageType_Shield)
		{
			return GetOutputShieldDamage(damageElementBase, attacker, executor, source, skillGroupId, functionId);
		}
		return GetOutputDamage(damageElementBase, attacker, executor, source, skillGroupId, criticalRandom, functionId);
	}

	private static OutputDamageData GetOutputDamage(IDamageElementBase element, ICombatNumericalUnit attacker, ICombatNumericalUnit executor, ICombatNumericalUnit source, int skillGroupId, int criticalRandom, int functionId)
	{
		IDamageElementParams config = element.config;
		bool flag = false;
		float num = 10000f;
		bool flag2 = false;
		bool isCritical = false;
		float num2 = 0f;
		float num3 = (float)config.armerPenetration / num;
		float num4 = (float)config.magicPenetration / num;
		int damageType = config.damageType;
		int damageElementalType = config.damageElementalType;
		_ = config.physicalRatio;
		_ = config.magicRatio;
		int hitLocationType = 0;
		if (element.collisionIsValid)
		{
			hitLocationType = element.GetCollisionType;
		}
		if (num3 < 0f)
		{
			num3 = GetValue(PERPIERCING, element, attacker, SourceDataType.Self, isRatio: true);
		}
		if (num4 < 0f)
		{
			GetValue(PERMPIERCING, element, attacker, SourceDataType.Self, isRatio: true);
		}
		float num5 = 0f;
		s_dmgFormulaOut = DPSRecordManager?.DpsConsole(executor) ?? false;
		float a = Calculate(ElementFormulaConfig.GetId(functionId), element, element.functionParams, attacker, executor, source);
		if (element.tags != null && element.tags.Contains(ETag_TriggerAccumulatedHit))
		{
			executor.RemoveHitRecord(source, 0);
		}
		float num6 = WorldModeProvider?.GetWorldEventConflictPer(attacker) ?? 1f;
		a = Mathf.Max(a, 1f) * num6;
		if (s_dmgFormulaOut)
		{
			s_formulaOut.Add($"* {num6}");
		}
		List<string> list = null;
		if (s_dmgFormulaOut)
		{
			list = new List<string>(s_formulaOut);
			s_formulaOut.Clear();
			s_dmgFormulaOut = false;
		}
		num5 = a;
		float value = GetValue(CRI_DMG, element, attacker, SourceDataType.Self, isRatio: true);
		float aliveValue = GetAliveValue(CRI_SUFFERDMGDOWN, executor, element, isRatio: true);
		float value2 = GetValue(CRI, element, attacker, SourceDataType.Self);
		float aliveValue2 = GetAliveValue(CRI_DEFENSE, executor, element);
		float num7;
		if ((float)criticalRandom < value2 - aliveValue2 && config.damageType != DamageType_StackOverLimit)
		{
			isCritical = true;
			aliveValue = GetAliveValue(CRI_SUFFERDMGDOWN, executor, element, isRatio: true);
			value = GetValue(CRI_DMG, element, attacker, SourceDataType.Self, isRatio: true);
			num7 = Mathf.Max(1f, value - aliveValue);
		}
		else
		{
			num7 = 1f;
		}
		float num8 = SkillDmgUp(executor, attacker, skillGroupId, element, out var weaknessSkillDmgUp);
		float value3 = GetValue(PIERCING, element, attacker, SourceDataType.Self);
		float num9 = math.max((GetAliveValue(DEF, executor, element) - value3) * (1f - num3), 0f);
		float num10 = 0f;
		float value4 = GetValue(NORMAL_SHOOTDMGUP + damageElementalType, element, attacker, SourceDataType.Self, isRatio: true);
		num10 += (float)config.elementCalFactor / num * value4;
		float num11 = 0f;
		num11 += GetAliveValue(NORMAL_DEFENSE + damageElementalType, executor, element, isRatio: true) * ((float)config.elementCalFactor / num);
		float value5 = GetValue(SHOOT_DMGUP, element, attacker, SourceDataType.Self, isRatio: true);
		float aliveValue3 = GetAliveValue(SUFFER_DMGDOWN, executor, element, isRatio: true);
		float num12 = 1f;
		if (executor.unitId > 0)
		{
			num12 = BattleConfigManager?.GetWeaknessRatio(hitLocationType, GetUnitConfigId(executor)) ?? 1f;
		}
		float num13 = 1f;
		bool flag3 = !ExternalServices.ignoreLevelPressure();
		if ((attacker.campType == CampType_Player && executor.campType == CampType_Monster) & flag3)
		{
			int num14 = TableDataProvider.GetlevelpressureType(executor.configId);
			if (executor.level > attacker.level && num14 == 1)
			{
				int levelPressureID = 1000 + executor.level - attacker.level;
				if (TableDataProvider.GetLevelpressure(levelPressureID, out var levelpressure))
				{
					num13 = levelpressure;
				}
			}
		}
		int level = attacker.level;
		bool isMasteryCrit = false;
		float num15 = a * ((float)(level * 5 + 500) / ((float)(level * 5 + 500) + num9));
		float value6 = GetValue(MASTERY, element, attacker, SourceDataType.Self);
		float num16 = ((config.damageType == DamageType_StackOverLimit) ? MASTERY_CONSTANT : MASTERY_CONSTANT_1);
		if (config.damageType == DamageType_StackOverLimit)
		{
			isCritical = false;
			int num17 = 1;
			num2 = GetValue(MASTERY_INC, element, attacker, SourceDataType.Self);
			if ((float)criticalRandom < num2)
			{
				num17 = 2;
				isMasteryCrit = true;
				isCritical = true;
			}
			a = num15 * (float)num17 * Mathf.Max(1f + num10 - num11, 0f) * Mathf.Max(1f + value5 - aliveValue3, 0f) * Mathf.Max(1f + value6 / num16, 1f) * num13;
		}
		else
		{
			a = num15 * Mathf.Max(1f + num10 - num11, 0f) * Mathf.Max(1f + value5 - aliveValue3, 0f) * (1f + value6 / num16) * num12 * num7 * num13;
		}
		float num18 = RestraintInternal(config, executor);
		num18 = ((attacker.campType == CampType_Monster && executor.campType == CampType_Player) ? 0f : num18);
		float num19 = 0f;
		float num20 = 0f;
		float num21 = 0f;
		if (num18 > 0f)
		{
			num19 = GetValue(RESTRAINT_DAMAGE_RATE, element, attacker, SourceDataType.Self, isRatio: true);
			num20 = GetAliveValue(BE_RESTRAINT_DAMAGE_RATE, executor, element, isRatio: true);
			num21 = num19 + num20;
		}
		a = Mathf.Max(a * (1f + num18 + num21), 1f);
		float num22 = a;
		float num23 = (_CheckBlockFormulaId(s_formulaID) ? 1f : (BattleConfigManager?.GetMiscellaneous() ?? 1f));
		num22 *= num23;
		bool inWeakState = executor.inWeakState;
		float num24 = 0f;
		float num25 = 0f;
		if (inWeakState)
		{
			num24 = GetAliveValue(WP_BREAK_DMGUP, executor, element, isRatio: true);
			num22 *= 1f + num24;
			if (config.damageType != DamageType_StackOverLimit)
			{
				num25 = GetAliveValue(WP_BREAK_DIRECT_DMGUP, executor, element, isRatio: true);
				num22 *= 1f + num25;
			}
		}
		if (WeaknessPointChange(element, executor, attacker, damageType, damageElementalType, weaknessSkillDmgUp, out var wk, out var levelPressure, out var minWk, out var maxWk, out var weaknessTypeDmgUp, out var weaknessDmgUp, out var breakAbility))
		{
			flag = true;
			ExternalServices?.SyncBreakData(executor);
		}
		if (IsFluentSwitchExit(executor))
		{
			num22 = 0f;
		}
		int outputDamage = Mathf.RoundToInt(num22);
		bool flag4 = false;
		if (ShieldHitValue(executor, source, damageType, damageElementalType, ref outputDamage, skillGroupId, isCritical, element))
		{
			outputDamage = 0;
			flag2 = true;
			flag4 = true;
		}
		if (!flag2)
		{
			flag4 = ShieldOutputValue(executor, source, damageType, damageElementalType, ref outputDamage, skillGroupId, isCritical, element, num18);
		}
		if (config.damageMinimunValueType == DamageMinimun_SpecialMinimunValue)
		{
			int minimunHpValue = config.minimunHpValue;
			int num26 = (int)executor.LocalHp - minimunHpValue;
			outputDamage = ((num26 >= 0) ? Math.Min(outputDamage, num26) : 0);
		}
		if (outputDamage == 0 && !element.useOneBreak)
		{
			if (flag)
			{
				executor.InvokeOnWeakPointChangeHandler(attacker);
			}
			IExternalServices externalServices = ExternalServices;
			if (externalServices == null || !externalServices.IsBattleSimulator())
			{
				IDPSRecordManager dPSRecordManager = DPSRecordManager;
				if (dPSRecordManager != null && dPSRecordManager.DpsConsole(executor))
				{
					IDPSRecordContext iDPSRecordContext = ExternalServices.CreateDPSRecordContext();
					iDPSRecordContext.skillId = skillGroupId;
					iDPSRecordContext.elementId = element.elementId;
					iDPSRecordContext.elementUniqueId = element.uniqueId;
					iDPSRecordContext.appendixCategory = "零伤害跳";
					iDPSRecordContext.damageType = config.damageType;
					iDPSRecordContext.isBreakState = inWeakState;
					iDPSRecordContext.breakDmgUp = num24;
					iDPSRecordContext.breakDirectDmgUp = num25;
					iDPSRecordContext.appendixDetails = $"盾前理论 = {num22}, 按次盾 = {flag2}, 按值盾吸收 = {num22 - (float)outputDamage}, 受击者hp = {executor.LocalHp}";
					iDPSRecordContext.OutputAppendixContext(attacker.entityId, executor.entityId);
				}
			}
			return new OutputDamageData
			{
				outputDamage = 0f,
				isCritical = isCritical
			};
		}
		IExternalServices externalServices2 = ExternalServices;
		float num27 = ((externalServices2 != null && externalServices2.useDebugCMD && ExternalServices.IsDaddy(executor.entityId)) ? 0f : ((float)outputDamage));
		if (config.mercy)
		{
			num27 = Mathf.Min(num27, Mathf.Abs((int)executor.LocalHp - 1));
		}
		int lockResult = (int)(0f - num27);
		float localHp = executor.LocalHp;
		bool flag5 = ChangeHP(attacker, executor, executor, 0f - num27, ref lockResult, out var changeHpIndex, out var expectedHpChange);
		int num28 = ((!flag5) ? (-lockResult) : 0);
		string hpLockDesc = (flag5 ? DescribeHpLock(executor) : null);
		string text = null;
		IDPSRecordManager dPSRecordManager2 = DPSRecordManager;
		if (dPSRecordManager2 != null && dPSRecordManager2.GetIsRecording())
		{
			int entityId = _GetRecordEntityId(element, source);
			DPSRecordManager.Record(entityId, num28, skillGroupId);
		}
		if (DPSRecordManager.DpsConsole(executor))
		{
			IDPSRecordContext iDPSRecordContext2 = null;
			DPSRecordManager.DpsConsole(executor);
			string text2 = BuildFormulaString(list);
			text = text2;
			_ = WDM_PHYSICAL;
			_ = WDM_NORMAL;
			iDPSRecordContext2 = ExternalServices.CreateDPSRecordContext();
			iDPSRecordContext2.skillId = skillGroupId;
			iDPSRecordContext2.elementId = element.elementId;
			iDPSRecordContext2.elementUniqueId = element.uniqueId;
			iDPSRecordContext2.rDamage = a;
			iDPSRecordContext2.atk = GetAliveValue(ATK, attacker, element);
			iDPSRecordContext2.pDef = num9;
			iDPSRecordContext2.pDmgUp = num10;
			iDPSRecordContext2.pDefUp = num11;
			iDPSRecordContext2.dmgUp = value5;
			iDPSRecordContext2.sDmgUp = aliveValue3;
			iDPSRecordContext2.critDmg = value;
			iDPSRecordContext2.critDef = aliveValue;
			iDPSRecordContext2.isCritical = isCritical;
			iDPSRecordContext2.criticalRandom = criticalRandom;
			iDPSRecordContext2.criticalRateDef = aliveValue2;
			iDPSRecordContext2.masteryCriValue = num2;
			iDPSRecordContext2.criticalValue = num7;
			iDPSRecordContext2.realCriValue = value2;
			iDPSRecordContext2.skillDmgUp = num8;
			iDPSRecordContext2.weaknessRatioUp = num12;
			iDPSRecordContext2.restraintValue = num18;
			iDPSRecordContext2.attackerRestraintDamageRate = num19;
			iDPSRecordContext2.executorBeRestraintDamageRate = num20;
			iDPSRecordContext2.restraintDamageRate = num21;
			iDPSRecordContext2.formula = text2;
			iDPSRecordContext2.baseAtk = num5;
			iDPSRecordContext2.isBreakState = inWeakState;
			iDPSRecordContext2.breakDmgUp = num24;
			iDPSRecordContext2.breakDirectDmgUp = num25;
			iDPSRecordContext2.mastery = value6;
			iDPSRecordContext2.masteryConstant = num16;
			iDPSRecordContext2.damageType = config.damageType;
			iDPSRecordContext2.damageElementalType = config.damageElementalType;
			iDPSRecordContext2.weaknessDamageRate = config.weakBreakDamageRate;
			iDPSRecordContext2.weaknessSkillDmgUp = weaknessSkillDmgUp;
			iDPSRecordContext2.weaknessTypeDmgUp = weaknessTypeDmgUp;
			iDPSRecordContext2.weaknessDmgUp = weaknessDmgUp;
			iDPSRecordContext2.breakValue = wk;
			iDPSRecordContext2.minBreakValue = minWk;
			iDPSRecordContext2.maxBreakValue = maxWk;
			iDPSRecordContext2.levelpressure = num13;
			iDPSRecordContext2.isMasteryCrit = isMasteryCrit;
			iDPSRecordContext2.breakAbility = breakAbility;
			iDPSRecordContext2.breakLevelPressure = levelPressure;
			iDPSRecordContext2.hitInterruptionLevel = element.interruptionLevel;
			iDPSRecordContext2.interruptionLevel = (int)GetValue(INTERRUPTION_LEVEL, element, executor, SourceDataType.Self);
			iDPSRecordContext2.isShielded = flag4;
			iDPSRecordContext2.shieldedValue = num22 - (float)outputDamage;
			iDPSRecordContext2.isLockBlood = flag5;
			iDPSRecordContext2.hpLockDesc = hpLockDesc;
			iDPSRecordContext2.hpRequested = 0f - num27;
			iDPSRecordContext2.hpBefore = localHp;
			iDPSRecordContext2.miscellaneous = num23;
			s_formulaOut.Clear();
			s_dmgFormulaOut = false;
			if (iDPSRecordContext2 != null)
			{
				iDPSRecordContext2.damage = num28;
				iDPSRecordContext2.OutputRecordContext(attacker.level, executor.level, attacker.entityId, executor.entityId, source.entityId);
			}
		}
		ExternalServices?.RecordDamage(source, executor, num28);
		IDamageRecord damageRecord = executor.DealDamage(source, outputDamage, element, damageType, damageElementalType, skillGroupId, isCritical);
		damageRecord.restraintValue = num18;
		damageRecord.isBreak = executor.inWeakState;
		damageRecord.IsLockBlood = flag5;
		damageRecord.RealDamage = num28;
		damageRecord.ExpectedHpChange = expectedHpChange;
		damageRecord.damageType = damageType;
		damageRecord.damageElementalType = damageElementalType;
		damageRecord.isCritical = isCritical;
		damageRecord.criticalRandom = criticalRandom;
		damageRecord.hpBefore = localHp;
		damageRecord.hpAfter = executor.LocalHp;
		damageRecord.preShieldDamage = num22;
		damageRecord.shieldedValue = num22 - (float)outputDamage;
		damageRecord.hpLockDesc = hpLockDesc;
		if (text != null)
		{
			damageRecord.formula = text;
		}
		if (element.tags != null)
		{
			damageRecord.AddTags(element.tags);
		}
		damageRecord.TargetEntity = executor;
		damageRecord.forceSync = changeHpIndex;
		damageRecord.BreakItemDmgRate = GetBreakItemDamageRate(element, executor);
		executor.InvokeOnCommonDamageRecordHandler(damageRecord);
		LeechHp(config, source, attacker, executor, element, outputDamage);
		Rebound(config, source, attacker, executor, element, outputDamage);
		if (flag)
		{
			executor.InvokeOnWeakPointChangeHandler(attacker);
		}
		num22 = outputDamage;
		float texFreeDamage = num5 * num7 * num8;
		return new OutputDamageData
		{
			outputDamage = num22,
			isCritical = isCritical,
			isShield = flag4,
			realDamage = num28,
			texFreeDamage = texFreeDamage,
			changeHp = changeHpIndex
		};
	}

	private static OutputDamageData GetOutputHeal(IDamageElementBase elementConfig, ICombatNumericalUnit attacker, ICombatNumericalUnit executor, ICombatNumericalUnit source, int functionId)
	{
		bool flag = elementConfig.tags != null && elementConfig.tags.Contains(ETag_System);
		s_dmgFormulaOut = DPSRecordManager?.DpsConsole(executor) ?? false;
		float a = Calculate(ElementFormulaConfig.GetId(functionId), elementConfig, elementConfig.functionParams, attacker, executor, source);
		a = Mathf.Max(a, 1f);
		float num = a;
		List<string> list = null;
		if (s_dmgFormulaOut)
		{
			list = new List<string>(s_formulaOut);
			s_formulaOut.Clear();
			s_dmgFormulaOut = false;
		}
		if (!flag)
		{
			float value = GetValue(SHOOT_HEALUP, elementConfig, attacker, SourceDataType.Self, isRatio: true);
			float value2 = GetValue(SUFFER_HEALUP, elementConfig, executor, SourceDataType.Target, isRatio: true);
			a *= 1f + value + value2;
		}
		float num2 = a;
		if (!_CheckBlockFormulaId(s_formulaID))
		{
			num2 *= BattleConfigManager?.GetMiscellaneous() ?? 1f;
		}
		num2 = Mathf.RoundToInt(num2);
		int expectedHealHpChange = GetExpectedHealHpChange(executor, (int)num2);
		float num3 = executor.LocalHp + num2;
		float num4 = 0f;
		float num5 = 0f;
		if (num3 >= executor.maxHp && executor.LocalHp < executor.maxHp)
		{
			num5 = num3 - executor.maxHp;
			num3 = executor.maxHp;
			num4 = Mathf.Max(1f, num3 - executor.LocalHp);
		}
		else if (num3 >= executor.maxHp)
		{
			num5 = num3 - executor.maxHp;
			num4 = executor.maxHp - executor.LocalHp;
		}
		else
		{
			num4 = num3 - executor.LocalHp;
			num5 = 0f;
		}
		bool changeHpIndex = false;
		int lockResult = (int)num4;
		bool flag2 = false;
		if (num4 > 0f)
		{
			flag2 = ChangeHP(attacker, executor, executor, num4, ref lockResult, out changeHpIndex);
			if (!flag2)
			{
				executor.HealDamage(lockResult, source);
				int hurt = lockResult;
				int expectedHpChange = expectedHealHpChange;
				CreatDamageRecord(DamageType.Heal, hurt, source, executor, elementConfig, _isLock: false, null, expectedHpChange);
				ExternalServices?.RecordHeal(source, executor, lockResult);
			}
			num5 += num4 - (float)lockResult;
		}
		else if (expectedHealHpChange > 0)
		{
			int expectedHpChange = expectedHealHpChange;
			CreatDamageRecord(DamageType.Heal, 0, source, executor, elementConfig, _isLock: false, null, expectedHpChange);
		}
		if (num5 >= 0f)
		{
			executor.SetOverHeal(num5);
		}
		IDPSRecordManager dPSRecordManager = DPSRecordManager;
		if (dPSRecordManager != null && dPSRecordManager.DpsConsole(executor))
		{
			string text = BuildFormulaString(list);
			float value3 = GetValue(SHOOT_HEALUP, elementConfig, attacker, SourceDataType.Self, isRatio: true);
			float value4 = GetValue(SUFFER_HEALUP, elementConfig, executor, SourceDataType.Target, isRatio: true);
			s_sb.Clear();
			s_sb.AppendLine("<color=#F88AD8>恢复生命</color>");
			s_sb.AppendLine($"<color=#F88AD8>[技能ID] = {elementConfig.skillId}, [元素ID] = {elementConfig.elementId},</color>");
			s_sb.AppendLine($"<color=#F88AD8>[基础治疗值] = {num},</color>");
			s_sb.Append("<color=#F88AD8>");
			s_sb.AppendLine("[基础治疗值计算过程] = " + text);
			s_sb.AppendLine($"[治疗量] = {num2}");
			if (!flag)
			{
				s_sb.AppendLine($" [计算过程] = {num} * (1 + {value3} + {value4})");
			}
			s_sb.AppendLine($"[治疗增幅属性] = {value3},");
			s_sb.AppendLine($"[被治疗增幅属性] = {value4},");
			s_sb.AppendLine($"[过量治疗量] = {num5}");
			if (flag2)
			{
				s_sb.AppendLine($"[治疗锁血] 满血锁 = {executor.lockHpFullPercent}/10000 (锁血线 = {Mathf.CeilToInt((float)executor.lockHpFullPercent / 10000f * executor.maxHp)}, 欲治疗 = {num4}, 实际 = {lockResult})");
			}
			s_sb.AppendLine($"[最终治疗值] = {lockResult}, [元素ID] = {elementConfig.elementId},");
			s_sb.Append($" [治疗方] = [{attacker.entityId}-{attacker.configId}-{attacker.configName}],");
			s_sb.Append($" [来源] = [{source.entityId}-{executor.configId}-{source.configName}],");
			s_sb.AppendLine($"[接受治疗方] = [{executor.entityId}-{executor.configId}-{executor.configName}],");
			s_sb.Append("</color>");
			ExternalServices?.LogInfo(s_sb.ToString());
		}
		return new OutputDamageData
		{
			outputDamage = num2,
			isCritical = false,
			changeHp = changeHpIndex
		};
	}

	private static OutputDamageData GetOutputRealDamage(IDamageElementBase element, ICombatNumericalUnit attacker, ICombatNumericalUnit executor, ICombatNumericalUnit source, int skillGroupId)
	{
		IDamageElementParams config = element.config;
		bool flag = false;
		int damageType = config.damageType;
		int damageElementalType = config.damageElementalType;
		int hitLocationType = (element.collisionIsValid ? element.GetCollisionType : 0);
		s_dmgFormulaOut = DPSRecordManager?.DpsConsole(executor) ?? false;
		float num = Calculate(ElementFormulaConfig.GetId(element.config.GetRealFunctionId()), element, element.functionParams, attacker, executor, source);
		float baseAtk = num;
		float num2 = WorldModeProvider?.GetWorldEventConflictPer(attacker) ?? 1f;
		num = Mathf.Max(num, 1f) * num2;
		List<string> list = null;
		if (s_dmgFormulaOut)
		{
			list = new List<string>(s_formulaOut);
			s_formulaOut.Clear();
			s_dmgFormulaOut = false;
		}
		SkillDmgUp(executor, attacker, skillGroupId, element, out var weaknessSkillDmgUp);
		float num3 = ((executor.unitId <= 0) ? 1f : (BattleConfigManager?.GetWeaknessRatio(hitLocationType, GetUnitConfigId(executor)) ?? 1f));
		int level = attacker.level;
		float value = GetValue(MASTERY, element, attacker, SourceDataType.Self);
		float mASTERY_CONSTANT_ = MASTERY_CONSTANT_1;
		num = num * ((float)(level * 5 + 500) / (float)(level * 5 + 500)) * num3 * (1f + value / mASTERY_CONSTANT_);
		float num4 = num;
		if (!_CheckBlockFormulaId(s_formulaID))
		{
			num4 *= BattleConfigManager?.GetMiscellaneous() ?? 1f;
		}
		bool inWeakState = executor.inWeakState;
		float num5 = 0f;
		float num6 = 0f;
		if (inWeakState)
		{
			num5 = GetValue(WP_BREAK_DMGUP, element, executor, SourceDataType.Target, isRatio: true);
			num4 *= 1f + num5;
			if (config.damageType != DamageType_StackOverLimit)
			{
				num6 = GetAliveValue(WP_BREAK_DIRECT_DMGUP, executor, element, isRatio: true);
				num4 *= 1f + num6;
			}
		}
		if (WeaknessPointChange(element, attacker, attacker, damageType, damageElementalType, weaknessSkillDmgUp, out var wk, out var levelPressure, out var _, out var _, out var _, out var _, out var _))
		{
			flag = true;
			ExternalServices?.SyncBreakData(executor);
		}
		if (IsFluentSwitchExit(executor))
		{
			num4 = 0f;
		}
		float num7 = num4;
		int num8 = 0;
		bool flag2 = false;
		bool flag3 = false;
		if (config.damageType == DamageType_Real)
		{
			int outputDamage;
			int num9 = (outputDamage = Mathf.RoundToInt(num7));
			if (outputDamage > 0)
			{
				flag3 = ShieldHitValue(executor, source, damageType, damageElementalType, ref outputDamage, skillGroupId, isCritical: false, element);
				if (flag3)
				{
					outputDamage = 0;
					flag2 = true;
				}
				else
				{
					flag2 = ShieldOutputValue(executor, source, damageType, damageElementalType, ref outputDamage, skillGroupId, isCritical: false, element, 0f);
				}
			}
			num8 = num9 - outputDamage;
			num4 = outputDamage;
		}
		if (num4 == 0f && !element.useOneBreak)
		{
			if (flag)
			{
				executor.InvokeOnWeakPointChangeHandler(attacker);
			}
			IExternalServices externalServices = ExternalServices;
			if (externalServices == null || !externalServices.IsBattleSimulator())
			{
				IDPSRecordManager dPSRecordManager = DPSRecordManager;
				if (dPSRecordManager != null && dPSRecordManager.DpsConsole(executor))
				{
					IDPSRecordContext iDPSRecordContext = ExternalServices.CreateDPSRecordContext();
					iDPSRecordContext.skillId = skillGroupId;
					iDPSRecordContext.elementId = element.elementId;
					iDPSRecordContext.elementUniqueId = element.uniqueId;
					iDPSRecordContext.appendixCategory = "零伤害跳";
					iDPSRecordContext.damageType = config.damageType;
					iDPSRecordContext.isBreakState = inWeakState;
					iDPSRecordContext.breakDmgUp = num5;
					iDPSRecordContext.breakDirectDmgUp = num6;
					if (config.damageType == DamageType_Real)
					{
						iDPSRecordContext.appendixDetails = $"盾前理论 = {num7}, 按次盾 = {flag3}, 护盾吸收 = {num8}, 受击者hp = {executor.LocalHp}, 离场免伤 = {IsFluentSwitchExit(executor)}, 怜悯 = {config.mercy}, 保底截断 = {config.damageMinimunValueType == DamageMinimun_SpecialMinimunValue}";
					}
					else
					{
						iDPSRecordContext.appendixDetails = $"理论值 = {num4}, 离场免伤 = {IsFluentSwitchExit(executor)}, 怜悯 = {config.mercy}, 保底截断 = {config.damageMinimunValueType == DamageMinimun_SpecialMinimunValue}";
					}
					iDPSRecordContext.OutputAppendixContext(attacker.entityId, executor.entityId);
				}
			}
			return new OutputDamageData
			{
				outputDamage = 0f,
				isCritical = false,
				isShield = flag2
			};
		}
		if (config.damageMinimunValueType == DamageMinimun_SpecialMinimunValue)
		{
			float num10 = executor.LocalHp - (float)config.minimunHpValue;
			num4 = ((num10 < 0f) ? 0f : Mathf.Min(num4, num10));
		}
		num4 = Mathf.RoundToInt(num4);
		IExternalServices externalServices2 = ExternalServices;
		float num11 = ((externalServices2 != null && externalServices2.useDebugCMD && ExternalServices.IsDaddy(executor.entityId)) ? 0f : num4);
		if (config.mercy)
		{
			num11 = Mathf.Min(num11, Mathf.Abs(executor.LocalHp - 1f));
		}
		int lockResult = (int)(0f - num11);
		bool flag4 = false;
		bool changeHpIndex = false;
		int expectedHpChange = lockResult;
		float localHp = executor.LocalHp;
		if (config.damageType != DamageType_Dummy)
		{
			flag4 = ChangeHP(attacker, executor, executor, 0f - num11, ref lockResult, out changeHpIndex, out expectedHpChange);
		}
		int num12 = ((!flag4) ? (-lockResult) : 0);
		string hpLockDesc = (flag4 ? DescribeHpLock(executor) : null);
		string text = null;
		IDPSRecordManager dPSRecordManager2 = DPSRecordManager;
		if (dPSRecordManager2 != null && dPSRecordManager2.GetIsRecording())
		{
			int entityId = _GetRecordEntityId(element, source);
			DPSRecordManager.Record(entityId, num12, skillGroupId);
		}
		if (DPSRecordManager.DpsRecord(executor))
		{
			IDPSRecordContext iDPSRecordContext2 = null;
			string text2 = BuildFormulaString(list);
			text = text2;
			int propertyId = ((damageType <= DamageType_RangePhysical) ? WDM_PHYSICAL : WDM_MAGIC);
			iDPSRecordContext2 = ExternalServices.CreateDPSRecordContext();
			iDPSRecordContext2.skillId = skillGroupId;
			iDPSRecordContext2.elementId = element.elementId;
			iDPSRecordContext2.damageElementalType = config.damageElementalType;
			iDPSRecordContext2.rDamage = num;
			iDPSRecordContext2.elementUniqueId = element.uniqueId;
			iDPSRecordContext2.isShielded = flag2;
			iDPSRecordContext2.shieldedValue = num8;
			iDPSRecordContext2.atk = GetAliveValue(ATK, attacker, element);
			iDPSRecordContext2.baseAtk = baseAtk;
			iDPSRecordContext2.weaknessRatioUp = num3;
			iDPSRecordContext2.mastery = value;
			iDPSRecordContext2.masteryConstant = mASTERY_CONSTANT_;
			iDPSRecordContext2.formula = text2;
			iDPSRecordContext2.isBreakState = inWeakState;
			iDPSRecordContext2.breakDmgUp = num5;
			iDPSRecordContext2.breakDirectDmgUp = num6;
			iDPSRecordContext2.damageType = config.damageType;
			iDPSRecordContext2.weaknessDamageRate = config.weakBreakDamageRate;
			iDPSRecordContext2.weaknessSkillDmgUp = weaknessSkillDmgUp;
			iDPSRecordContext2.weaknessTypeDmgUp = GetAliveValue(propertyId, executor, element, isRatio: true);
			iDPSRecordContext2.weaknessDmgUp = GetAliveValue(damageElementalType + WDM_NORMAL, executor, element, isRatio: true);
			iDPSRecordContext2.breakValue = wk;
			iDPSRecordContext2.minBreakValue = GetAliveValue(WDM_MIN, executor, element);
			iDPSRecordContext2.maxBreakValue = GetAliveValue(WDM_MAX, executor, element);
			iDPSRecordContext2.breakLevelPressure = levelPressure;
			iDPSRecordContext2.isLockBlood = flag4;
			iDPSRecordContext2.hpLockDesc = hpLockDesc;
			iDPSRecordContext2.hpRequested = 0f - num11;
			iDPSRecordContext2.hpBefore = localHp;
			if (iDPSRecordContext2 != null)
			{
				iDPSRecordContext2.damage = num12;
				iDPSRecordContext2.OutputRealRecordContext(attacker.level);
			}
		}
		ExternalServices?.RecordDamage(source, executor, num12);
		int num13 = Mathf.RoundToInt(num4);
		IDamageRecord damageRecord = executor.DealDamage(source, num13, element, damageType, damageElementalType, skillGroupId, isCritical: false);
		damageRecord.restraintValue = 0f;
		damageRecord.IsLockBlood = flag4;
		damageRecord.RealDamage = num12;
		damageRecord.isBreak = executor.inWeakState;
		damageRecord.ExpectedHpChange = expectedHpChange;
		damageRecord.damageType = damageType;
		damageRecord.damageElementalType = damageElementalType;
		damageRecord.isCritical = false;
		damageRecord.criticalRandom = 0;
		damageRecord.hpBefore = localHp;
		damageRecord.hpAfter = executor.LocalHp;
		damageRecord.preShieldDamage = ((config.damageType == DamageType_Real) ? num7 : num4);
		damageRecord.shieldedValue = num8;
		damageRecord.hpLockDesc = hpLockDesc;
		if (text != null)
		{
			damageRecord.formula = text;
		}
		if (element.tags != null)
		{
			damageRecord.AddTags(element.tags);
		}
		damageRecord.TargetEntity = executor;
		damageRecord.BreakItemDmgRate = GetBreakItemDamageRate(element, executor);
		executor.InvokeOnCommonDamageRecordHandler(damageRecord);
		if (config.damageType == DamageType_Dummy)
		{
			return new OutputDamageData
			{
				outputDamage = num4,
				isCritical = false,
				realDamage = num12
			};
		}
		LeechHp(config, source, attacker, executor, element, num4);
		Rebound(config, source, attacker, executor, element, num4);
		if (flag)
		{
			executor.InvokeOnWeakPointChangeHandler(attacker);
		}
		return new OutputDamageData
		{
			outputDamage = num4,
			isCritical = false,
			isShield = flag2,
			realDamage = num12,
			changeHp = changeHpIndex
		};
	}

	private static OutputDamageData GetOutputWeaknessDamage(IDamageElementBase element, ICombatNumericalUnit attacker, ICombatNumericalUnit executor, ICombatNumericalUnit source, int skillGroupId, int functionId)
	{
		IDamageElementParams config = element.config;
		bool flag = false;
		float num = 10000f;
		int damageType = config.damageType;
		int damageElementalType = config.damageElementalType;
		float a = Calculate(ElementFormulaConfig.GetId(functionId), element, element.functionParams, attacker, executor, source);
		a = Mathf.Max(a, 1f);
		float aliveValue = GetAliveValue(WDM_MIN, executor, element);
		float aliveValue2 = GetAliveValue(WDM_MAX, executor, element);
		float aliveValue3 = GetAliveValue(WDM_NORMAL, executor, element, isRatio: true);
		if (!executor.inWeakState)
		{
			float aliveValue4 = GetAliveValue(WDM_PHYSICAL, executor, element, isRatio: true);
			float num2 = config.weakBreakDamageRate / num;
			float num3 = aliveValue4 * aliveValue3 * a * num2;
			if (aliveValue2 > 0f)
			{
				num3 = Mathf.Min(num3, aliveValue2);
			}
			if (aliveValue > 0f)
			{
				num3 = Mathf.Max(num3, aliveValue);
			}
			bool flag2 = true;
			bool force = false;
			string branch = "Normal";
			float num4 = executor.weaknessPoint - (float)Mathf.RoundToInt(num3);
			if (element.useOneBreak)
			{
				flag2 = false;
				num4 = executor.weaknessPoint;
				branch = "OneBreakThresholdNotMet";
				float preBreakThreshold = executor.preBreakThreshold;
				if (executor.forceBreak || executor.weaknessPoint < preBreakThreshold)
				{
					flag2 = true;
					force = true;
					num4 = 0f;
					branch = "OneBreakForce";
				}
			}
			LogLocalBreakCalculation(element, executor, attacker, damageType, num3, 1f, aliveValue, aliveValue2, aliveValue4, aliveValue3, a, 1f, num4, branch);
			if ((ExternalServices?.IsBattleSimulator() ?? false) & flag2)
			{
				flag = executor.SetWeaknessPoint(num4, force);
			}
		}
		else
		{
			LogLocalBreakSkip(element, executor, attacker, damageType, "AlreadyInWeakState");
		}
		if (flag)
		{
			executor.InvokeOnWeakPointChangeHandler(attacker);
			ExternalServices?.SyncBreakData(executor);
		}
		int num5 = 0;
		float num6 = RestraintInternal(config, executor);
		num6 = ((attacker.campType == CampType_Monster && executor.campType == CampType_Player) ? 0f : num6);
		int lockResult = -num5;
		bool isLockBlood = ChangeHP(attacker, executor, executor, -num5, ref lockResult, out var changeHpIndex);
		ExternalServices?.RecordDamage(source, executor, num5);
		IDamageRecord damageRecord = executor.DealDamage(source, num5, element, damageType, damageElementalType, skillGroupId, isCritical: false);
		damageRecord.restraintValue = num6;
		damageRecord.IsLockBlood = isLockBlood;
		damageRecord.RealDamage = -lockResult;
		damageRecord.isBreak = executor.inWeakState;
		damageRecord.damageType = damageType;
		damageRecord.damageElementalType = damageElementalType;
		damageRecord.isCritical = false;
		damageRecord.criticalRandom = 0;
		damageRecord.hpBefore = executor.LocalHp;
		damageRecord.hpAfter = executor.LocalHp;
		if (element.tags != null)
		{
			damageRecord.AddTags(element.tags);
		}
		damageRecord.TargetEntity = executor;
		damageRecord.BreakItemDmgRate = GetBreakItemDamageRate(element, executor);
		executor.InvokeOnCommonDamageRecordHandler(damageRecord);
		return new OutputDamageData
		{
			outputDamage = 0f,
			isCritical = false,
			realDamage = 0f,
			changeHp = changeHpIndex
		};
	}

	private static OutputDamageData GetOutputShieldDamage(IDamageElementBase element, ICombatNumericalUnit attacker, ICombatNumericalUnit executor, ICombatNumericalUnit source, int skillGroupId, int functionId)
	{
		IDamageElementParams config = element.config;
		int damageType = config.damageType;
		int damageElementalType = config.damageElementalType;
		int outputDamage = (int)Calculate(ElementFormulaConfig.GetId(functionId), element, element.functionParams, attacker, executor, source);
		if (ShieldHitValue(executor, source, damageType, damageElementalType, ref outputDamage, skillGroupId, isCritical: false, element))
		{
			outputDamage = 0;
		}
		if (outputDamage != 0)
		{
			ShieldOutputValue(executor, source, damageType, damageElementalType, ref outputDamage, skillGroupId, isCritical: false, element, 0f);
		}
		return new OutputDamageData
		{
			outputDamage = 0f,
			isCritical = false,
			realDamage = 0f
		};
	}

	private static bool ShieldHitValue(ICombatNumericalUnit executor, ICombatNumericalUnit source, int outputType1, int outputType2, ref int outputDamage, int skillGroupId, bool isCritical, IFormulaElement element)
	{
		return executor.ShieldHitValue(executor, source, outputType1, outputType2, ref outputDamage, skillGroupId, isCritical, element);
	}

	private static bool ShieldOutputValue(ICombatNumericalUnit executor, ICombatNumericalUnit source, int outputType1, int outputType2, ref int outputDamage, int skillGroupId, bool isCritical, IFormulaElement element, float restraintValue)
	{
		return executor.ShieldOutputValue(executor, source, outputType1, outputType2, ref outputDamage, skillGroupId, isCritical, element, restraintValue);
	}

	private static void LeechHp(IDamageElementParams config, ICombatNumericalUnit source, ICombatNumericalUnit attacker, ICombatNumericalUnit executor, IFormulaElement element, float outputDamage)
	{
		float num = 10000f;
		float num2 = (float)config.leech / num;
		if (num2 < 0f)
		{
			num2 = GetValue(LEECH, element, attacker, SourceDataType.Self, isRatio: true);
		}
		if (num2 == 0f)
		{
			executor.SetOverHeal(0f);
			return;
		}
		float num3 = Mathf.Max(1f, outputDamage * num2);
		float num4 = attacker.LocalHp + num3;
		if (num3 > 0f && num4 > attacker.maxHp)
		{
			attacker.SetOverHeal(num4 - attacker.maxHp);
			int expectedHealHpChange = GetExpectedHealHpChange(attacker, (int)num3);
			if (expectedHealHpChange > 0)
			{
				int expectedHpChange = expectedHealHpChange;
				CreatDamageRecord(DamageType.LeechHp, 0, attacker, attacker, element, _isLock: false, null, expectedHpChange);
			}
			return;
		}
		int lockResult = (int)num3;
		bool flag = ChangeHP(attacker, executor, attacker, num3, ref lockResult, out var _, out var expectedHpChange2);
		if (!flag)
		{
			if (lockResult > 0)
			{
				attacker.HealDamage(lockResult, attacker);
				ExternalServices?.RecordHeal(attacker, executor, num3);
				attacker.SetOverHeal(num3 - (float)lockResult);
			}
			else
			{
				ExternalServices?.RecordDamage(attacker, executor, num3);
				attacker.SetOverHeal(0f);
			}
			int hurt = lockResult;
			int expectedHpChange = expectedHpChange2;
			CreatDamageRecord(DamageType.LeechHp, hurt, attacker, attacker, element, _isLock: false, null, expectedHpChange);
		}
		IExternalServices externalServices = ExternalServices;
		if (externalServices == null || !externalServices.IsBattleSimulator())
		{
			IDPSRecordManager dPSRecordManager = DPSRecordManager;
			if (dPSRecordManager != null && dPSRecordManager.DpsConsole(attacker))
			{
				IDPSRecordContext iDPSRecordContext = ExternalServices.CreateDPSRecordContext();
				iDPSRecordContext.elementId = element.elementId;
				iDPSRecordContext.elementUniqueId = element.uniqueId;
				iDPSRecordContext.appendixCategory = "吸血";
				iDPSRecordContext.appendixDetails = $"吸血率 = {num2}, 计算值 = {num3}, 实际治疗 = {((!flag) ? lockResult : 0)}, 满血转过量 = {((num3 > 0f && attacker.LocalHp + num3 > attacker.maxHp) ? num3 : 0f)}, 目标hp = {attacker.LocalHp}/{attacker.maxHp}";
				iDPSRecordContext.OutputAppendixContext(attacker.entityId, executor.entityId);
			}
		}
	}

	private static void Rebound(IDamageElementParams config, ICombatNumericalUnit source, ICombatNumericalUnit attacker, ICombatNumericalUnit executor, IFormulaElement element, float outputDamage)
	{
		float num = 10000f;
		float num2 = (float)config.rebound / num;
		if (num2 < 0f)
		{
			num2 = GetValue(REBOUND, element, executor, SourceDataType.Target, isRatio: true);
		}
		if (num2 == 0f)
		{
			return;
		}
		float num3 = outputDamage * num2;
		float value = GetValue(SUFFER_DMGDOWN, element, attacker, SourceDataType.Self);
		num3 *= 0.002f * (1f - value);
		num3 = Mathf.Max(1f, num3);
		int lockResult = (int)(0f - num3);
		bool flag = ChangeHP(executor, attacker, attacker, 0f - num3, ref lockResult, out var _, out var expectedHpChange);
		int num4 = ((!flag) ? (-lockResult) : 0);
		CreatDamageRecord(DamageType.Rebound, (int)num3, executor, attacker, element, flag, num4, expectedHpChange);
		ExternalServices?.RecordDamage(executor, attacker, num4);
		IExternalServices externalServices = ExternalServices;
		if (externalServices == null || !externalServices.IsBattleSimulator())
		{
			IDPSRecordManager dPSRecordManager = DPSRecordManager;
			if (dPSRecordManager != null && dPSRecordManager.DpsConsole(executor))
			{
				IDPSRecordContext iDPSRecordContext = ExternalServices.CreateDPSRecordContext();
				iDPSRecordContext.elementId = element.elementId;
				iDPSRecordContext.elementUniqueId = element.uniqueId;
				iDPSRecordContext.appendixCategory = "反弹";
				iDPSRecordContext.appendixDetails = $"反弹率 = {num2}, 伤害基数 = {outputDamage}, 衰减 = 1/500*(1-{value}), 反弹值 = {num3}, 实际扣血 = {num4}, 锁血 = {flag}";
				iDPSRecordContext.OutputAppendixContext(executor.entityId, attacker.entityId);
			}
		}
	}

	private static void CreatDamageRecord(DamageType emDamageType, int _hurt, ICombatNumericalUnit source, ICombatNumericalUnit executor, IFormulaElement element, bool _isLock = false, int? _realDamage = null, int expectedHpChange = 0)
	{
		if (ExternalServices == null)
		{
			return;
		}
		using IDamageRecord damageRecord = ExternalServices.CreateDamageRecord();
		damageRecord.damage = _hurt * -1;
		damageRecord.attacker = source;
		damageRecord.dmgSkillId = source.curSkillId;
		damageRecord.IsLockBlood = _isLock;
		damageRecord.RealDamage = (int)(((float?)_realDamage) ?? damageRecord.damage);
		damageRecord.ExpectedHpChange = expectedHpChange;
		damageRecord.isBreak = executor.inWeakState;
		damageRecord.elementId = element.elementId;
		damageRecord.uniqueId = element.uniqueId;
		damageRecord.damageCategory = (int)emDamageType;
		damageRecord.damageType = 0;
		damageRecord.damageElementalType = 0;
		damageRecord.isCritical = false;
		damageRecord.criticalRandom = 0;
		damageRecord.hpAfter = executor.LocalHp;
		int num = Math.Abs((int)(((float?)_realDamage) ?? damageRecord.damage));
		damageRecord.hpBefore = ((emDamageType == DamageType.Heal || emDamageType == DamageType.LeechHp) ? (damageRecord.hpAfter - (float)num) : (damageRecord.hpAfter + (float)num));
		executor.InvokeOnUncommonDamageRecordHandler(damageRecord);
	}

	private static float SkillDmgUp(ICombatNumericalUnit executorData, ICombatNumericalUnit attackerData, int skillGroupId, IFormulaElement element, out float weaknessSkillDmgUp)
	{
		float num = 1f;
		weaknessSkillDmgUp = 1f;
		if (skillGroupId <= 0)
		{
			return num;
		}
		List<int> list = null;
		list = TableDataProvider?.GetSkillTags(skillGroupId);
		if (attackerData.IsSummon && attackerData.ownSkillId > 0)
		{
			list = TableDataProvider?.GetSkillTags(attackerData.ownSkillId);
		}
		if (list == null)
		{
			return num;
		}
		if (list.Contains(SKT_NormalAttack))
		{
			num *= 1f + GetValue(ATTACK_SHOOTDMGUP, element, attackerData, SourceDataType.Self, isRatio: true) + GetAliveValue(ATTACK_SUFFERDMGDOWN, executorData, element, isRatio: true);
		}
		if (list.Contains(SKT_WhackAttack))
		{
			num *= 1f + GetValue(CHARGEDATTACK_SHOOTDMGUP, element, attackerData, SourceDataType.Self, isRatio: true) + GetAliveValue(CHARGEDATTACK_SUFFERDMGDOWN, executorData, element, isRatio: true);
		}
		if (list.Contains(SKT_NormalSkill) || list.Contains(SKT_PetNormalSkill) || list.Contains(SKT_PetUltraSkill))
		{
			num *= 1f + GetValue(SKILL_SHOOTDMGUP, element, attackerData, SourceDataType.Self, isRatio: true) + GetAliveValue(SKILL_SUFFERDMGDOWN, executorData, element, isRatio: true);
		}
		if (list.Contains(SKT_AerialAttack))
		{
			num *= 1f + GetValue(AERIALATTACK_SHOOTDMGUP, element, attackerData, SourceDataType.Self, isRatio: true) + GetAliveValue(AERIALATTACK_SUFFERDMGDOWN, executorData, element, isRatio: true);
		}
		if (list.Contains(SKT_UltraSkill))
		{
			num *= 1f + GetValue(ULTRAATTACK_SHOOTDMGUP, element, attackerData, SourceDataType.Self, isRatio: true) + GetAliveValue(ULTRAATTACK_SUFFERDMGDOWN, executorData, element, isRatio: true);
		}
		weaknessSkillDmgUp *= GetValue(WDM_TAG_HEAVYATTACK, element, attackerData, SourceDataType.Self, isRatio: true);
		return num;
	}

	private static bool WeaknessPointChange(IDamageElementBase damageElement, ICombatNumericalUnit executor, ICombatNumericalUnit attacker, int outputType1, int outputType2, float weaknessSkillDmgUp, out float wk, out float levelPressure, out float minWk, out float maxWk, out float weaknessTypeDmgUp, out float weaknessDmgUp, out float breakAbility)
	{
		wk = 0f;
		levelPressure = 1f;
		minWk = 0f;
		maxWk = 0f;
		weaknessTypeDmgUp = 0f;
		weaknessDmgUp = 0f;
		breakAbility = 0f;
		float num = WorldModeProvider?.GetWorldEventConflictPer(attacker) ?? 1f;
		if (num < 1f)
		{
			LogLocalBreakSkip(damageElement, executor, attacker, outputType1, $"WorldEventConflict({num})");
			return false;
		}
		IDamageElementParams config = damageElement.config;
		float num2 = 10000f;
		minWk = GetAliveValue(WDM_MIN, executor, damageElement);
		maxWk = GetAliveValue(WDM_MAX, executor, damageElement);
		weaknessDmgUp = GetAliveValue(outputType2 + WDM_NORMAL, executor, damageElement, isRatio: true);
		breakAbility = GetAliveValue(BREAK_VALUE, attacker, damageElement);
		if (outputType1 == DamageType_Weakness)
		{
			LogLocalBreakSkip(damageElement, executor, attacker, outputType1, "HandledByWeaknessDamagePath");
			return false;
		}
		if (executor.inWeakState)
		{
			LogLocalBreakSkip(damageElement, executor, attacker, outputType1, "AlreadyInWeakState");
			return false;
		}
		weaknessTypeDmgUp = GetAliveValue(WDM_PHYSICAL, executor, damageElement, isRatio: true);
		float num3 = config.weakBreakDamageRate / num2;
		bool flag = !ExternalServices.ignoreLevelPressure();
		if ((attacker.campType == CampType_Player && executor.campType == CampType_Monster) & flag)
		{
			int num4 = TableDataProvider.GetlevelpressureType(executor.configId);
			if (executor.level > attacker.level && num4 == 1)
			{
				int levelPressureID = 1000 + executor.level - attacker.level;
				if (TableDataProvider.GetBreakLevelPressure(levelPressureID, out var levelpressure))
				{
					levelPressure = levelpressure;
				}
			}
		}
		wk = breakAbility * num3 * weaknessSkillDmgUp * weaknessTypeDmgUp * weaknessDmgUp * levelPressure;
		if (maxWk > 0f)
		{
			wk = Mathf.Min(wk, maxWk);
		}
		if (minWk > 0f)
		{
			wk = Mathf.Max(wk, minWk);
		}
		bool flag2 = false;
		bool force = false;
		float num5 = executor.weaknessPoint;
		string branch = "Locked";
		if (executor.canBreak && damageElement.useOneBreak)
		{
			flag2 = true;
			branch = "OneBreakDamage";
			float preBreakThreshold = executor.preBreakThreshold;
			if (executor.forceBreak || executor.weaknessPoint < preBreakThreshold)
			{
				force = true;
				num5 = 0f;
				branch = "OneBreakForce";
			}
			else
			{
				num5 = executor.weaknessPoint - (float)Mathf.RoundToInt(wk);
			}
		}
		else if (!executor.lockBreakWeakPoint)
		{
			flag2 = true;
			num5 = executor.weaknessPoint - (float)Mathf.RoundToInt(wk);
			branch = "Normal";
		}
		LogLocalBreakCalculation(damageElement, executor, attacker, outputType1, wk, levelPressure, minWk, maxWk, weaknessTypeDmgUp, weaknessDmgUp, breakAbility, weaknessSkillDmgUp, num5, branch);
		IExternalServices externalServices = ExternalServices;
		if (externalServices == null || !externalServices.IsBattleSimulator())
		{
			return false;
		}
		if (flag2)
		{
			return executor.SetWeaknessPoint(num5, force);
		}
		return false;
	}

	private static void LogLocalBreakCalculation(IDamageElementBase damageElement, ICombatNumericalUnit executor, ICombatNumericalUnit attacker, int damageType, float wk, float levelPressure, float minWk, float maxWk, float weaknessTypeDmgUp, float weaknessDmgUp, float breakAbility, float weaknessSkillDmgUp, float setterInput, string branch)
	{
		IExternalServices externalServices = ExternalServices;
		if (externalServices == null || !externalServices.IsBattleSimulator())
		{
			IDPSRecordManager dPSRecordManager = DPSRecordManager;
			if (dPSRecordManager != null && dPSRecordManager.DpsConsole(executor))
			{
				s_sb.Clear();
				s_sb.Append("[BreakLocalCalc] ");
				s_sb.Append($"attacker={attacker?.entityId ?? 0}, target={executor.entityId}, ");
				s_sb.Append($"skillId={damageElement.skillId}, elementId={damageElement.elementId}, ");
				s_sb.Append($"damageType={damageType}, currentBreak={executor.weaknessPoint}, ");
				s_sb.Append($"calculatedWk={wk}, roundedDeduction={Mathf.RoundToInt(wk)}, ");
				s_sb.Append($"setterInput={setterInput}, breakAbility={breakAbility}, ");
				s_sb.Append($"weakBreakDamageRate={damageElement.config.weakBreakDamageRate}, ");
				s_sb.Append($"skillEfficiency={weaknessSkillDmgUp}, typeAbsorb={weaknessTypeDmgUp}, ");
				s_sb.Append($"restraintRate={weaknessDmgUp}, levelPressure={levelPressure}, ");
				s_sb.Append($"minBreak={minWk}, maxBreak={maxWk}, ");
				s_sb.Append($"useOneBreak={damageElement.useOneBreak}, forceBreak={executor.forceBreak}, ");
				s_sb.Append($"lockBreak={executor.lockBreakWeakPoint}, branch={branch}, ");
				s_sb.Append("applied=false, reason=ServerAuthority");
				ExternalServices?.LogInfo(s_sb.ToString());
			}
		}
	}

	private static void LogLocalBreakSkip(IDamageElementBase damageElement, ICombatNumericalUnit executor, ICombatNumericalUnit attacker, int damageType, string skipReason)
	{
		IExternalServices externalServices = ExternalServices;
		if (externalServices == null || !externalServices.IsBattleSimulator())
		{
			IDPSRecordManager dPSRecordManager = DPSRecordManager;
			if (dPSRecordManager != null && dPSRecordManager.DpsConsole(executor))
			{
				s_sb.Clear();
				s_sb.Append("[BreakLocalCalc] ");
				s_sb.Append($"attacker={attacker?.entityId ?? 0}, target={executor.entityId}, ");
				s_sb.Append($"skillId={damageElement.skillId}, elementId={damageElement.elementId}, ");
				s_sb.Append($"damageType={damageType}, currentBreak={executor.weaknessPoint}, ");
				s_sb.Append("skipReason=" + skipReason + ", applied=false, reason=ServerAuthority");
				ExternalServices?.LogInfo(s_sb.ToString());
			}
		}
	}

	private static int GetExpectedHealHpChange(ICombatNumericalUnit executorData, int value)
	{
		if (value <= 0)
		{
			return 0;
		}
		int lockHpFullPercent = executorData.lockHpFullPercent;
		if (lockHpFullPercent > 0)
		{
			int num = Mathf.CeilToInt((float)lockHpFullPercent / 10000f * executorData.maxHp);
			if (executorData.LocalHp >= (float)num)
			{
				return 0;
			}
			value = Math.Min(value, (int)((float)num - executorData.LocalHp));
		}
		return value;
	}

	private static bool ChangeHP(ICombatNumericalUnit attacker, ICombatNumericalUnit executor, ICombatNumericalUnit executorData, float value, ref int lockResult, out bool changeHpIndex)
	{
		int expectedHpChange;
		return ChangeHP(attacker, executor, executorData, value, ref lockResult, out changeHpIndex, out expectedHpChange);
	}

	private static bool ChangeHP(ICombatNumericalUnit attacker, ICombatNumericalUnit executor, ICombatNumericalUnit executorData, float value, ref int lockResult, out bool changeHpIndex, out int expectedHpChange)
	{
		bool result = false;
		changeHpIndex = false;
		expectedHpChange = 0;
		value = (int)value;
		float num = Mathf.Max(executorData.LocalHp, 0f);
		bool flag = false;
		if (value < 0f)
		{
			int lockHpPercent = executorData.lockHpPercent;
			if (lockHpPercent > 0)
			{
				flag = true;
				int num2 = Mathf.CeilToInt((float)lockHpPercent / 10000f * executorData.maxHp);
				if (executorData.LocalHp <= (float)num2)
				{
					value = 0f;
					lockResult = 0;
					result = true;
				}
				else if (executorData.LocalHp + value < (float)num2)
				{
					value = (float)num2 - executorData.LocalHp;
					lockResult = (int)value;
				}
			}
			int lockTotalHpPercent = executorData.lockTotalHpPercent;
			if (lockTotalHpPercent > 0)
			{
				int num3 = Mathf.CeilToInt((float)lockTotalHpPercent / 10000f * executorData.GetTotalMaxHp());
				float totalHp = executorData.GetTotalHp();
				if (totalHp <= (float)num3)
				{
					value = 0f;
					lockResult = 0;
					result = true;
				}
				else if (totalHp + value < (float)num3)
				{
					value = (float)num3 - totalHp;
					lockResult = (int)value;
				}
			}
			expectedHpChange = (int)value;
			if (value < 0f - num)
			{
				value = 0f - num;
				lockResult = (int)value;
			}
		}
		if (value > 0f)
		{
			int lockHpFullPercent = executorData.lockHpFullPercent;
			if (lockHpFullPercent > 0)
			{
				int num4 = Mathf.CeilToInt((float)lockHpFullPercent / 10000f * executorData.maxHp);
				if (executorData.LocalHp >= (float)num4)
				{
					value = 0f;
					lockResult = 0;
					result = true;
				}
				else if (executorData.LocalHp + value > (float)num4)
				{
					value = (float)num4 - executorData.LocalHp;
					lockResult = (int)value;
				}
			}
			expectedHpChange = (int)value;
		}
		ExternalServices?.TransmitAttackHpChange(attacker, executor, value);
		if (executorData.hpCount > 0)
		{
			if (executorData.hpIndex + 1 < executorData.hpCount && executorData.LocalHp + value <= 0f && !flag)
			{
				changeHpIndex = true;
			}
			else
			{
				executorData.SetHp(executorData.LocalHp + value);
			}
			return result;
		}
		executorData.SetHp(executorData.LocalHp + value);
		return result;
	}

	public static float GetAliveValue(int propertyId, ICombatNumericalUnit data, IFormulaElement element, bool isRatio = false)
	{
		return data.GetBattlePropertyCurrentValue(propertyId, isRatio, element?.tags);
	}

	public static float GetValue(int customInt, IFormulaElement element, ICombatNumericalUnit data, SourceDataType sType, bool isRatio = false)
	{
		bool num = element?.snapshot ?? false;
		bool isDead = data.isDead;
		if (num | isDead)
		{
			ulong key = (isDead ? ((ulong)data.entityId) : element.snapshotKey);
			int entityId = (isDead ? data.entityId : GetSnapshotEntityId(element, sType));
			return SnapshotPropertyManager?.GetBattlePropertyCurrentValue(entityId, key, customInt, isRatio, element?.tags) ?? float.MinValue;
		}
		return data.GetBattlePropertyCurrentValue(customInt, isRatio, element?.tags);
	}

	private static int GetSnapshotEntityId(IFormulaElement element, SourceDataType sType)
	{
		return sType switch
		{
			SourceDataType.Self => element.GetAttackerEntityID(), 
			SourceDataType.Target => element.GetExecutorEntityID(), 
			SourceDataType.Source => element.GetSourceEntityID(), 
			SourceDataType.SourcePlayer => element.GetSourcePlayerEntityID(), 
			_ => 0, 
		};
	}

	private static float RestraintInternal(IDamageElementParams config, ICombatNumericalUnit executorData)
	{
		return TableDataProvider.RestraintInternal(config, executorData);
	}

	private static int _GetRecordEntityId(IFormulaElement elementConfig, ICombatNumericalUnit source)
	{
		if (source == null || !source.IsValid())
		{
			return 0;
		}
		if (elementConfig.isFromStackElement)
		{
			if (source.campType != CampType_Player)
			{
				return DPSRecordManager?.ENEMY_OTHER_DAMAGE ?? 0;
			}
			return DPSRecordManager?.PLAYER_OTHER_DAMAGE ?? 0;
		}
		if (source.IsSummon)
		{
			return source.owner?.entityId ?? 0;
		}
		return source.entityId;
	}

	private static int GetBreakItemDamageRate(IDamageElementBase element, ICombatNumericalUnit unit)
	{
		return TableDataProvider.GetBreakItemDamageRate(element, unit);
	}

	private static bool IsFluentSwitchExit(ICombatNumericalUnit entity)
	{
		return false;
	}

	private static int GetUnitConfigId(ICombatNumericalUnit data)
	{
		return data.unitId;
	}

	private static string DescribeHpLock(ICombatNumericalUnit executorData)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int lockHpPercent = executorData.lockHpPercent;
		int lockTotalHpPercent = executorData.lockTotalHpPercent;
		if (lockHpPercent > 0)
		{
			stringBuilder.Append($"单体锁血 = {lockHpPercent}/10000 (锁血线 = {Mathf.CeilToInt((float)lockHpPercent / 10000f * executorData.maxHp)}, 当前hp = {executorData.LocalHp}/{executorData.maxHp})");
		}
		if (lockTotalHpPercent > 0)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append("; ");
			}
			stringBuilder.Append($"总血锁 = {lockTotalHpPercent}/10000 (锁血线 = {Mathf.CeilToInt((float)lockTotalHpPercent / 10000f * executorData.GetTotalMaxHp())}, 当前总血 = {executorData.GetTotalHp()})");
		}
		if (stringBuilder.Length <= 0)
		{
			return "(锁血属性不存在?)";
		}
		return stringBuilder.ToString();
	}

	private static string BuildFormulaString(List<string> list)
	{
		if (list == null || list.Count == 0)
		{
			return "";
		}
		s_sb.Clear();
		foreach (string item in list)
		{
			s_sb.Append(item);
		}
		return s_sb.ToString();
	}
}
