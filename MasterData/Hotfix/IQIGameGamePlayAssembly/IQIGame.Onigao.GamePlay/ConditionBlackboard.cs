using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class ConditionBlackboard : IReusableClass
{
	public IConditionEnviromentPropFetcher enviroment;

	public IConditionPlayerPropFetcher curPlayer;

	public IConditionEntityPropTypeFetcher curEntity;

	public uint MaxStore => 1u;

	public IConditionEntityPropTypeFetcher GetEntity(CfgCondition cfgCondition)
	{
		int num;
		if (!string.IsNullOrEmpty(cfgCondition.DynamicKey))
		{
			if (curEntity == null)
			{
				LogGame.LogError($"条件[{cfgCondition.Id}]错误：没有正在交互的实体，无法应用动态id。");
				return null;
			}
			if (!(curEntity is IConditionDynCfgKeyEntityPropFetcher conditionDynCfgKeyEntityPropFetcher))
			{
				LogGame.LogError($"条件[{cfgCondition.Id}]错误：当前实体类型[{curEntity.GetType()}]不支持动态id。");
				return null;
			}
			num = conditionDynCfgKeyEntityPropFetcher.GetValueFromDynCfgKey(cfgCondition.DynamicKey);
		}
		else
		{
			if (cfgCondition.CurValueParams == null || cfgCondition.CurValueParams.Count == 0)
			{
				LogGame.LogError($"条件[{cfgCondition.Id}]错误：使用了实体类型，动态参数未指定，实体id也未指定。");
				return null;
			}
			num = cfgCondition.CurValueParams.get_Item(0);
		}
		IConditionEntityPropTypeFetcher conditionEntityPropTypeFetcher = ((num != 0) ? enviroment.GetPropFetcherById(num) : curEntity);
		if (conditionEntityPropTypeFetcher == null)
		{
			LogGame.LogError($"条件[{cfgCondition.Id}]错误：实体未找到。entityId: {num}, curEntity: {curEntity}");
		}
		return conditionEntityPropTypeFetcher;
	}

	public void OnReset()
	{
		enviroment = null;
		curPlayer = null;
		curEntity = null;
	}
}
