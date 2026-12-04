using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public static class MainCityEntityExtension
{
	public static bool CheckMeetShowCondition(this MainCityEntityConfig entityConfig)
	{
		if (entityConfig.paramMap.TryGetValue(MainCityEntityDynParamType.ShowCondition, out var value))
		{
			bool flag = true;
			int generalShowCondition = (value as MainCityDynParamShowCondition).generalShowCondition;
			if (generalShowCondition > 0)
			{
				bool item = ConditionSystemUtil.Check(generalShowCondition).Item1;
				flag = item;
			}
			return (byte)(1u & (flag ? 1u : 0u)) != 0;
		}
		return true;
	}

	public static void GetPhasingLayerData(this MainCityEntityConfig config, List<PhasingLayerData> result)
	{
		if (!config.paramMap.TryGetValue(MainCityEntityDynParamType.PhasingLayer, out var value))
		{
			result.Add(PhasingLayerData.Default);
			return;
		}
		MainCityDynParamPhasingLayer mainCityDynParamPhasingLayer = value as MainCityDynParamPhasingLayer;
		if (mainCityDynParamPhasingLayer.customLayer != 0)
		{
			result.Add(PhasingLayerData.Default);
			return;
		}
		CfgQuest cfgQuest = TableCenter.quest.Get(mainCityDynParamPhasingLayer.followQuestCid);
		if (cfgQuest != null)
		{
			for (int i = 0; i < cfgQuest.PrivateEntityLayer.Count; i++)
			{
				result.Add(new PhasingLayerData(cfgQuest.PrivateEntityLayer.get_Item(i), cfgQuest.EntityLayerPriority.get_Item(i)));
			}
		}
		else
		{
			LogGame.LogError($"实体[{config.id}] 配置的跟随任务显示错误，任务id非法：{mainCityDynParamPhasingLayer.followQuestCid}");
			result.Add(PhasingLayerData.Default);
		}
	}

	public static PhasingLayerData GetLayerData4YieldRule(this MainCityEntityConfig config)
	{
		if (config.paramMap.TryGetValue(MainCityEntityDynParamType.PhasingLayer, out var value))
		{
			MainCityDynParamPhasingLayer mainCityDynParamPhasingLayer = value as MainCityDynParamPhasingLayer;
			return new PhasingLayerData(mainCityDynParamPhasingLayer.customLayer, mainCityDynParamPhasingLayer.customLayerPriority);
		}
		return PhasingLayerData.Default;
	}
}
