namespace IQIGame.Onigao.Logic;

public class ExecRefreshPushEntityGrid : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		region.NotifyRefreshPushEntityGrid(player);
	}
}
