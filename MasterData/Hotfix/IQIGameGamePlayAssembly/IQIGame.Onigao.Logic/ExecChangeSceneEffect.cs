using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecChangeSceneEffect : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamChangeSceneEffect execParamChangeSceneEffect = _config as ExecParamChangeSceneEffect;
		if (!execParamChangeSceneEffect.tagOrMcid.TryGetValue(triggerEntity, out var actualValue))
		{
			LogicLog.LogError("无法获取到tagOrMcid.");
			return;
		}
		int effectCid = execParamChangeSceneEffect.effectCid;
		bool isAdd = execParamChangeSceneEffect.isAdd;
		LevelEntity levelEntity = null;
		if (actualValue == 0)
		{
			levelEntity = triggerEntity;
		}
		else if (actualValue > 0)
		{
			levelEntity = region.GetEntityByTagOrMcid(actualValue);
		}
		if (actualValue >= 0 && levelEntity == null)
		{
			LogicLog.LogError($"改变场景特效执行错误。找不到实体，tagOrMcid:{actualValue}");
			return;
		}
		if (effectCid <= 0 || TableCenter.levelSceneEffect.Get(effectCid) == null)
		{
			LogicLog.LogError($"改变场景特效执行错误。特效id无效，effectCid:{effectCid}");
			return;
		}
		if (actualValue >= 0)
		{
			levelEntity.ChangeSceneEffect(effectCid, isAdd);
		}
		else
		{
			region.ChangeSceneEffect(effectCid, isAdd);
		}
		region.NotifyChangeSceneEffect(player, levelEntity, effectCid, isAdd);
	}
}
