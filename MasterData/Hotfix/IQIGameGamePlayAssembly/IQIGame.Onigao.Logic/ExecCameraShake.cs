using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecCameraShake : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamCameraShake execParamCameraShake = _config as ExecParamCameraShake;
		region.NotifyCameraShake(player, execParamCameraShake.index, execParamCameraShake.duration);
	}
}
