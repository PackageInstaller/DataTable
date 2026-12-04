using System;
using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class ConditionModule : Singleton<ConditionModule>
{
	private ConditionModule()
	{
	}

	public (bool, int) Check(int conditionCid, ConditionBlackboard blackboard)
	{
		try
		{
			return Check(conditionCid, blackboard, 0);
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
			return (false, 0);
		}
	}

	private (bool, int) Check(int conditionCid, ConditionBlackboard blackboard, int recursionCount)
	{
		if (recursionCount > 100)
		{
			throw new StackOverflowException($"条件判断嵌套堆栈溢出，请检查是否存在无限循环嵌套。Example Condition：{conditionCid}");
		}
		recursionCount++;
		if (conditionCid <= 0)
		{
			return (true, 0);
		}
		CfgCondition cfgCondition = TableCenter.condition.Get(conditionCid);
		if (cfgCondition == null)
		{
			return (false, 0);
		}
		if (cfgCondition.Type == 0)
		{
			if (cfgCondition.Condition.Count == 0 || cfgCondition.Condition.get_Item(0) == 0)
			{
				LogGame.LogError($"条件[{conditionCid}]检查错误：条件[{cfgCondition.Id}]既没有配置Type，也没有配置Condition。");
				return (false, 0);
			}
			(bool, int) tuple = Check(cfgCondition.Condition.get_Item(0), blackboard);
			bool flag = tuple.Item1;
			int item = tuple.Item2;
			for (int i = 1; i < cfgCondition.Condition.Count; i++)
			{
				int num = cfgCondition.Condition.get_Item(i);
				if (num == 0)
				{
					break;
				}
				LogicalOPType logicalOPType = cfgCondition.LogicalOP.get_Item(i - 1);
				switch (logicalOPType)
				{
				case LogicalOPType.None:
					LogGame.LogError($"条件[{conditionCid}]判断错误：不支持逻辑运算符：{logicalOPType}，Condition.Id：{cfgCondition.Id}");
					return (false, num);
				case LogicalOPType.AND:
					if (!flag)
					{
						continue;
					}
					break;
				}
				if (logicalOPType == LogicalOPType.OR && flag)
				{
					item = 0;
					continue;
				}
				var (flag2, num2) = Check(num, blackboard);
				if (flag)
				{
					item = num2;
				}
				flag = flag2;
			}
			return (flag, item);
		}
		bool flag3 = CheckInner(blackboard, cfgCondition);
		int item2 = ((!flag3) ? cfgCondition.Id : 0);
		return (flag3, item2);
	}

	private bool CheckInner(ConditionBlackboard blackboard, CfgCondition cfgData)
	{
		ConditionPropFetcherType type = (ConditionPropFetcherType)cfgData.Type;
		int currentValue;
		try
		{
			switch (type)
			{
			case ConditionPropFetcherType.Environment:
			{
				IConditionEnviromentPropFetcher enviroment = blackboard.enviroment;
				if (enviroment == null)
				{
					LogGame.LogError($"条件[{cfgData.Id}]判断错误：根据类型[{type}]找不到host。");
					return false;
				}
				currentValue = enviroment.FetchConditionProp(blackboard, (ConditionEnviromentPropType)cfgData.SubType, cfgData.CurValueParams);
				break;
			}
			case ConditionPropFetcherType.CurPlayer:
			{
				IConditionPlayerPropFetcher curPlayer = blackboard.curPlayer;
				if (curPlayer == null)
				{
					LogGame.LogError($"条件[{cfgData.Id}]判断错误：根据类型[{type}]找不到host。");
					return false;
				}
				currentValue = curPlayer.FetchConditionProp(blackboard, (ConditionCurPlayerPropType)cfgData.SubType, cfgData.CurValueParams);
				break;
			}
			case ConditionPropFetcherType.SpecificEntity:
			{
				IConditionEntityPropTypeFetcher entity = blackboard.GetEntity(cfgData);
				if (entity == null)
				{
					LogGame.LogError($"条件[{cfgData.Id}]判断错误：根据类型[{type}]找不到host。blackboard.curEntity: {blackboard.curEntity}");
					return false;
				}
				currentValue = entity.FetchConditionProp(blackboard, (ConditionEntityPropType)cfgData.SubType, cfgData.CurValueParams);
				break;
			}
			default:
				LogGame.LogError($"条件类型{type}没有实现.");
				return false;
			}
		}
		catch (Exception arg)
		{
			LogGame.LogError($"条件{cfgData.Id}检测失败。\n{arg}");
			return false;
		}
		return CompareValue(currentValue, cfgData.SpecifiedValue, cfgData.Comparison);
	}

	private bool CompareValue(int currentValue, int specifiedValue, ComparisonType comparison)
	{
		switch (comparison)
		{
		case ComparisonType.GreaterEqual:
			return currentValue >= specifiedValue;
		case ComparisonType.LessEqual:
			return currentValue <= specifiedValue;
		case ComparisonType.NotEqual:
			return currentValue != specifiedValue;
		case ComparisonType.Equal:
			return currentValue == specifiedValue;
		case ComparisonType.GreaterThan:
			return currentValue > specifiedValue;
		case ComparisonType.LessThan:
			return currentValue < specifiedValue;
		default:
			LogGame.LogError($"条件判断错误：不支持比较运算符[{comparison}]");
			return false;
		}
	}
}
