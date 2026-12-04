using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecAutoNavigation : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamAutoNavigation execParamAutoNavigation = _config as ExecParamAutoNavigation;
		if (!execParamAutoNavigation.tagOrMcid.TryGetValue(triggerEntity, out var actualValue))
		{
			LogicLog.LogError("无法获取到tagOrMcid.");
			return;
		}
		bool needWaitHero = execParamAutoNavigation.needWaitHero;
		LevelEntity levelEntity = ((actualValue == 0) ? triggerEntity : region.GetEntityByTagOrMcid(actualValue));
		if (levelEntity == null)
		{
			LogicLog.LogError($"region={region.CfgRegionInstance.Id}, 根据TagOrMcid[{actualValue}]找不到任何实体。");
			return;
		}
		LogicLevelMoveParam[] array = new LogicLevelMoveParam[execParamAutoNavigation.pos.Count];
		for (int i = 0; i < execParamAutoNavigation.pos.Count; i++)
		{
			Vector3Int destination = execParamAutoNavigation.pos.get_Item(i);
			array[i] = new LogicLevelMoveParam
			{
				destination = destination,
				speedRatio = 1f
			};
		}
		if (levelEntity.GetComponent<LgNpcNavAssistantComponent>() != null)
		{
			LogicLog.LogError($"region={region.CfgRegionInstance.Id}, 寻路失败，当前有寻路还未完成。");
			return;
		}
		region.level.CheckSaveInstantly();
		levelEntity.AddComponent<LgNpcNavAssistantComponent>().TryStartNav(array, needWaitHero, manageSelf: true);
	}
}
