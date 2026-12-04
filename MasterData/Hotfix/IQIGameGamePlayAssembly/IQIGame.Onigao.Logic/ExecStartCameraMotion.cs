using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecStartCameraMotion : BaseServiceExecution
{
	private const int WhileSafeEnsureCount = 100;

	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		if (player != null && player.entity.isOccupied)
		{
			LogicLog.LogError("玩家正被其他动作占用。" + player.entity.DebugOccupationLog());
			return;
		}
		if (player == null)
		{
			if (region.level.players.Count != 1)
			{
				LogicLog.LogError("当前模式下（如多人模式），镜头动画只能由玩家主动触发。");
				return;
			}
			player = region.level.players.get_Item(0);
		}
		player.level.CheckSaveInstantly();
		int screenSwitchCid = (_config as ExecParamCameraMotion).screenSwitchCid;
		player.entity.OccupiedBy(EntityOccupationStatus.CameraMotion, screenSwitchCid, triggerEntity);
		triggerEntity?.OccupiedBy(EntityOccupationStatus.CameraMotion, screenSwitchCid);
		int num = 0;
		int num2 = 0;
		int num3 = screenSwitchCid;
		do
		{
			CfgLevelScreenSwitch cfgLevelScreenSwitch = TableCenter.levelScreenSwitch.Get(num3);
			int num4 = LgLevelConvertUtil.MillisecToFrame(cfgLevelScreenSwitch.MoveTime + cfgLevelScreenSwitch.PreDelay);
			num += num4;
			for (int i = 0; i < cfgLevelScreenSwitch.EndService.Count; i++)
			{
				region.level.delayServiceMgr.AddBackendService(player, triggerEntity, cfgLevelScreenSwitch.EndService.get_Item(i), DelayServiceCondition.Realtime, num);
			}
			num2++;
			if (num2 > 100)
			{
				LogicLog.LogFatal($"镜头移动步骤超过{100}步，请检查是否配置出现循环。");
				break;
			}
			num3 = cfgLevelScreenSwitch.JumpId;
		}
		while (num3 > 0);
		LevelReleaseOccupationDelayAction levelReleaseOccupationDelayAction = ClassPool.Get<LevelReleaseOccupationDelayAction>();
		List<LevelEntity> list = ListPool<LevelEntity>.Get();
		list.Add(triggerEntity);
		levelReleaseOccupationDelayAction.Initialize(player, list, num - 1, EntityOccupationStatus.CameraMotion);
		ListPool<LevelEntity>.Put(list);
		region.level.delayActionMgr.AddDelayAction(levelReleaseOccupationDelayAction);
		region.NotifyStartCameraMotion(player, screenSwitchCid);
	}
}
