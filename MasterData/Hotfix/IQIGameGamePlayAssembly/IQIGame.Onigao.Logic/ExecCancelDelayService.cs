using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecCancelDelayService : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamCancelDelayService obj = _config as ExecParamCancelDelayService;
		bool isByEntity = obj.isByEntity;
		int searchId = obj.searchId;
		if (isByEntity)
		{
			int tagOrMcid = ((searchId == 0) ? triggerEntity.entityConfig.id : searchId);
			region.level.delayServiceMgr.CancelDelayByEntityTagOrMcid(tagOrMcid);
		}
		else
		{
			region.level.delayServiceMgr.CancelDelayByServiceCid(searchId);
		}
	}
}
