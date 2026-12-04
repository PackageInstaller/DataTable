using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class TrigElevatorArrive : BaseServiceTrigger
{
	public override bool OnTrigger(LevelPlayer player, object dynamicParam, TrigValueTypeParam dynamicValueTypePram)
	{
		int floor = (_paramConfig as TrigParamElevatorArrive).floor;
		int param = dynamicValueTypePram.param1;
		if (floor == -1 || param == floor)
		{
			return base.OnTrigger(player, dynamicParam, dynamicValueTypePram);
		}
		return false;
	}
}
