using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecChangeSceneAsset : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamChangeSceneAsset execParamChangeSceneAsset = _config as ExecParamChangeSceneAsset;
		LevelRegion levelRegion = ((execParamChangeSceneAsset.targetRegion == 0) ? region : region.level.GetRegion(execParamChangeSceneAsset.targetRegion));
		levelRegion.customSceneId = execParamChangeSceneAsset.sceneId;
		levelRegion.NotifyChangeSceneAsset(player);
	}
}
