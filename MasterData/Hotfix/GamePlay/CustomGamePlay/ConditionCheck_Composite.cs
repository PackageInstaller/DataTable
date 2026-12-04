#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[ConditionCheck(EConditionCheckType.CheckComposite)]
public class ConditionCheck_Composite : ConditionCheckBase
{
	private List<IConditionCheckBase> _conditionCheckList;

	private int condition_CheckLogic;

	private int configId;

	protected override void OnInit(World world, ConditionCheckInitParam initParam)
	{
		if (initParam.ConfigType != EConditionCheckConfigType.ConditionCheck)
		{
			Log.Error($"[ConditionCheck_Composite] only ConditionCheck support {initParam.ConfigType} {initParam.Id}");
		}
		_conditionCheckList = CollectionPool<List<IConditionCheckBase>, IConditionCheckBase>.Get();
		condition_CheckLogic = initParam.CheckLogic;
		configId = initParam.Id;
		Dictionary<int, IConditionCheckBase> conditionCheckPrototypeDict = world.GetSingletonComponent<ConditionPrototypeComponent>().ConditionCheckPrototypeDict;
		foreach (int item in initParam.ParamA)
		{
			if (!conditionCheckPrototypeDict.TryGetValue(item, out var value))
			{
				Log.Error($"[ConditionGroupSimple] cannot find condition atom {item} for config id: {initParam.ConfigType} {initParam.Id}");
			}
			else
			{
				_conditionCheckList.Add(value);
			}
		}
	}

	protected override bool OnCheckCondition(World world, uint targetId, ConditionCheckContext context, int depth)
	{
		if (depth >= 6)
		{
			return false;
		}
		if (condition_CheckLogic == 0)
		{
			foreach (IConditionCheckBase conditionCheck in _conditionCheckList)
			{
				if (conditionCheck.CheckCondition(world, context, depth + 1))
				{
					return true;
				}
			}
			return false;
		}
		foreach (IConditionCheckBase conditionCheck2 in _conditionCheckList)
		{
			if (!conditionCheck2.CheckCondition(world, context, depth + 1))
			{
				return false;
			}
		}
		return true;
	}

	protected override void OnReset()
	{
		condition_CheckLogic = 0;
		configId = 0;
		_conditionCheckList.Clear();
		CollectionPool<List<IConditionCheckBase>, IConditionCheckBase>.Release(_conditionCheckList);
	}
}
