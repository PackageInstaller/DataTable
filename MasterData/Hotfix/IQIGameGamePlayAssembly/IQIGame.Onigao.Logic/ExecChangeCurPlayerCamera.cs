using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecChangeCurPlayerCamera : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamChangeCurPlayerCamera execParamChangeCurPlayerCamera = _config as ExecParamChangeCurPlayerCamera;
		region.NotifyChangeCamera(player, execParamChangeCurPlayerCamera.cameraCid);
	}
}
