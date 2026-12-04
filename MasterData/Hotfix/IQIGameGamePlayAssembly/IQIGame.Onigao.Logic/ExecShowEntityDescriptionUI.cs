using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecShowEntityDescriptionUI : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamShowEntityDescriptionUI execParamShowEntityDescriptionUI = _config as ExecParamShowEntityDescriptionUI;
		region.NotifyShowEntityDescriptionUI(player, execParamShowEntityDescriptionUI.cid);
	}
}
