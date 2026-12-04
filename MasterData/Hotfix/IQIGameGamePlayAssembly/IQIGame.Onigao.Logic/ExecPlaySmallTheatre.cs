using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecPlaySmallTheatre : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamPlaySmallTheatre execParamPlaySmallTheatre = _config as ExecParamPlaySmallTheatre;
		region.NotifyPlaySmallTheatre(player, execParamPlaySmallTheatre.smallTheatreCid);
	}
}
