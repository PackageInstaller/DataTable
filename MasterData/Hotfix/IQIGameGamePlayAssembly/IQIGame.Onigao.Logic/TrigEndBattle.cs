using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class TrigEndBattle : BaseServiceTrigger
{
	public override bool OnTrigger(LevelPlayer player, object dynamicParam, TrigValueTypeParam dynamicValueTypePram)
	{
		TrigParamEndBattle trigParamEndBattle = _paramConfig as TrigParamEndBattle;
		if (dynamicValueTypePram.param1 == 0 == (trigParamEndBattle.successTeam == 0))
		{
			return base.OnTrigger(player, dynamicParam, dynamicValueTypePram);
		}
		return false;
	}
}
