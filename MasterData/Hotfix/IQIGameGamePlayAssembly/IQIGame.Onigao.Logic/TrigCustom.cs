using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class TrigCustom : BaseServiceTrigger
{
	public override bool OnTrigger(LevelPlayer player, object dynamicObjParam, TrigValueTypeParam dynamicValueTypePram)
	{
		TrigParamCustom trigParamCustom = _paramConfig as TrigParamCustom;
		LogicLog.Log($"尝试自定义触发，触发内建Key：{trigParamCustom?.triggerKey}, 入参Key：{dynamicValueTypePram.param1}");
		if (dynamicValueTypePram.param1 == trigParamCustom.triggerKey)
		{
			return base.OnTrigger(player, dynamicObjParam, dynamicValueTypePram);
		}
		return false;
	}
}
