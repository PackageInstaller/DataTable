using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecCustomTrigger : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		if (region == null)
		{
			LogicLog.LogError("region is null.");
		}
		else
		{
			region.BroadcastCustomTrigger(player, (_config as ExecParamCustomTrigger).triggerKey);
		}
	}
}
