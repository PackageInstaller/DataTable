using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecStartItemSubmit : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamStartItemSubmit execParamStartItemSubmit = _config as ExecParamStartItemSubmit;
		if (execParamStartItemSubmit.cid <= 0)
		{
			LogicLog.LogError($"掉落执行id的cid参数不合法：{execParamStartItemSubmit.cid}");
			return;
		}
		player.level.CheckSaveInstantly();
		player.entity.OccupiedBy(EntityOccupationStatus.ItemSubmit, execParamStartItemSubmit.cid, triggerEntity);
		triggerEntity.OccupiedBy(EntityOccupationStatus.ItemSubmit, execParamStartItemSubmit.cid, player.entity);
		region.NotifyStartItemSubmit(player, execParamStartItemSubmit.cid);
	}
}
