using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class TrigEntityState : BaseServiceTrigger
{
	public override bool OnTrigger(LevelPlayer player, object dynamicParam, TrigValueTypeParam dynamicValueTypePram)
	{
		if (!(_paramConfig is TrigParamEntityState trigParamEntityState))
		{
			LogicLog.LogError("触发器[TrigEntityState]参数错误。");
			return false;
		}
		if (dynamicValueTypePram.param1 == trigParamEntityState.requireState)
		{
			return base.OnTrigger(player, dynamicParam, dynamicValueTypePram);
		}
		return false;
	}
}
