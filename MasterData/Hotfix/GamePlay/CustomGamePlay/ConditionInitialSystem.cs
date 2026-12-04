#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class ConditionInitialSystem : SystemBase, IInitializeSystem, ISystem
{
	public ConditionInitialSystem()
		: base(null)
	{
	}

	public void Initialize()
	{
		InitializeCondition();
	}

	private void InitializeCondition()
	{
		ConditionPrototypeComponent singletonComponent = GetWorld().GetSingletonComponent<ConditionPrototypeComponent>();
		InitConditionTypeDict(singletonComponent);
		InitConditionCheck(singletonComponent);
		InitPassiveSkillConditionCheck(singletonComponent);
	}

	private void InitConditionTypeDict(ConditionPrototypeComponent comp)
	{
		Dictionary<EConditionCheckType, Type> conditionCheckTypeToClass = comp.ConditionCheckTypeToClass;
		conditionCheckTypeToClass.Clear();
		Type conditionAtomBaseType = typeof(ConditionCheckBase);
		foreach (Type item in from p in AppDomain.CurrentDomain.GetAssemblies().SelectMany((Assembly s) => s.GetTypes())
			where p.IsClass && p.IsPublic && !p.IsAbstract && conditionAtomBaseType.IsAssignableFrom(p)
			select p)
		{
			if (item.GetCustomAttribute(typeof(ConditionCheckAttribute)) is ConditionCheckAttribute { ConditionCheckType: var conditionCheckType })
			{
				conditionCheckTypeToClass[conditionCheckType] = item;
			}
		}
	}

	private void InitConditionCheck(ConditionPrototypeComponent comp)
	{
		Dictionary<int, IConditionCheckBase> conditionCheckPrototypeDict = comp.ConditionCheckPrototypeDict;
		conditionCheckPrototypeDict.Clear();
		Dictionary<EConditionCheckType, Type> conditionCheckTypeToClass = comp.ConditionCheckTypeToClass;
		TbConditionCheck tbConditionCheck = GetWorld().GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbConditionCheck;
		foreach (ConditionCheck data in tbConditionCheck.DataList)
		{
			if (!conditionCheckTypeToClass.TryGetValue((EConditionCheckType)data.Type, out var value))
			{
				Log.Error($"[ConditionInitialSystem] Cannot find ConditionAtomType: {data.Type} for config.id: {data.Id}");
			}
			else if (!(CommonObjectPool.Instance().GetOneObject(value) is ConditionCheckBase value2))
			{
				Log.Error($"[ConditionInitialSystem] Cannot convert type {value} to ConditionAtomBase for config.id: {data.Id}");
			}
			else
			{
				conditionCheckPrototypeDict.Add(data.Id, value2);
			}
		}
		foreach (var (key, conditionCheckBase2) in conditionCheckPrototypeDict)
		{
			if (tbConditionCheck.DataMap.TryGetValue(key, out var value3))
			{
				(conditionCheckBase2 as ConditionCheckBase).Init(GetWorld(), value3);
			}
		}
	}

	private void InitPassiveSkillConditionCheck(ConditionPrototypeComponent comp)
	{
		Dictionary<int, IConditionCheckBase> passiveSkillConditionCheckPrototypeDict_A = comp.PassiveSkillConditionCheckPrototypeDict_A;
		passiveSkillConditionCheckPrototypeDict_A.Clear();
		Dictionary<int, IConditionCheckBase> passiveSkillConditionCheckPrototypeDict_B = comp.PassiveSkillConditionCheckPrototypeDict_B;
		passiveSkillConditionCheckPrototypeDict_B.Clear();
		Dictionary<EConditionCheckType, Type> conditionCheckTypeToClass = comp.ConditionCheckTypeToClass;
		foreach (PassiveSkill data in GetWorld().GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPassiveSkill.DataList)
		{
			if (data.ConditionalAType != 0)
			{
				ConditionCheckBase.ConditionCheckInitParam initParam = new ConditionCheckBase.ConditionCheckInitParam
				{
					Id = data.Id,
					Source = data.ConditionalASource,
					Type = data.ConditionalAType,
					CheckLogic = data.ConditionalACheckLogic,
					ParamA = data.ConditionalAParamA,
					ParamB = data.ConditionalAParamB,
					ConfigType = ConditionCheckBase.EConditionCheckConfigType.PassiveSkill
				};
				ConditionCheckBase conditionCheckBase = PassiveSkillConditionCheckFactory(initParam, conditionCheckTypeToClass);
				if (conditionCheckBase != null)
				{
					conditionCheckBase.InitFromPassiveSkill(GetWorld(), initParam);
					passiveSkillConditionCheckPrototypeDict_A.Add(data.Id, conditionCheckBase);
				}
			}
			if (data.ConditionalBType != 0)
			{
				ConditionCheckBase.ConditionCheckInitParam initParam2 = new ConditionCheckBase.ConditionCheckInitParam
				{
					Id = data.Id,
					Source = data.ConditionalBSource,
					Type = data.ConditionalBType,
					CheckLogic = data.ConditionalBCheckLogic,
					ParamA = data.ConditionalBParamA,
					ParamB = data.ConditionalBParamB,
					ConfigType = ConditionCheckBase.EConditionCheckConfigType.PassiveSkill
				};
				ConditionCheckBase conditionCheckBase2 = PassiveSkillConditionCheckFactory(initParam2, conditionCheckTypeToClass);
				if (conditionCheckBase2 != null)
				{
					conditionCheckBase2.InitFromPassiveSkill(GetWorld(), initParam2);
					passiveSkillConditionCheckPrototypeDict_B.Add(data.Id, conditionCheckBase2);
				}
			}
		}
	}

	private ConditionCheckBase PassiveSkillConditionCheckFactory(ConditionCheckBase.ConditionCheckInitParam initParam, Dictionary<EConditionCheckType, Type> ConditionAtomTypeToClass)
	{
		if (!ConditionAtomTypeToClass.TryGetValue((EConditionCheckType)initParam.Type, out Type value))
		{
			Log.Error($"[PassiveSkillConditionCheckFactory] Cannot find ConditionAtomType: {initParam.Type} for passiveSkill config.id: {initParam.Id}");
			return null;
		}
		if (initParam.Type == 23)
		{
			Log.Error($"[PassiveSkillConditionCheckFactory] {EConditionCheckType.CheckComposite} for passiveSkill config.id: {initParam.Id} B not Support!!!");
			return null;
		}
		if (!(CommonObjectPool.Instance().GetOneObject(value) is ConditionCheckBase result))
		{
			Log.Error($"[PassiveSkillConditionCheckFactory] Cannot convert type {value} to ConditionCheckBase for config.id: {initParam.Id}");
			return null;
		}
		return result;
	}
}
