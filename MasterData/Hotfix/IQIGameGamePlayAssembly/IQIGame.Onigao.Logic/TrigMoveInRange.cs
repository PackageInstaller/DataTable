using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class TrigMoveInRange : BaseServiceTrigger
{
	private int range;

	private ServiceTriggerMoveRangeType rangeTriggerType;

	public override uint MaxStore => 128u;

	public override void Init(BaseServiceTriggerConfig paramConfig)
	{
		base.Init(paramConfig);
		TrigParamMoveInRange trigParamMoveInRange = _paramConfig as TrigParamMoveInRange;
		if (trigParamMoveInRange == null || trigParamMoveInRange.range <= 0)
		{
			LogicLog.LogError(string.Format("触发器[{0}]参数错误。range: {1}，service：{2}", "TrigMoveInRange", trigParamMoveInRange.range, _service.config.id));
			return;
		}
		range = trigParamMoveInRange.range;
		rangeTriggerType = (ServiceTriggerMoveRangeType)trigParamMoveInRange.rangeTriggerType;
		if (range > 600)
		{
			LogicLog.LogError($"初始化触发器(Type {ServiceTriggerType.MoveInRange})错误：参数0（距离）不能大于{600}，否则将不能正确触发。实体mcid：{(_host as LevelEntity)?.entityConfig?.id}，服务：{_service.config.id}。");
		}
	}

	public override bool OnTrigger(LevelPlayer player, object dynamicParam, TrigValueTypeParam dynamicValueTypePram)
	{
		if (range > 600)
		{
			return false;
		}
		if (!(_host is LevelEntity levelEntity))
		{
			LogicLog.LogError("范围移动触发器entity为空，该触发器只对实体生效。");
			return false;
		}
		bool flag = false;
		bool flag2 = false;
		float sqrMagnitude = (levelEntity.position - player.entity.position).sqrMagnitude;
		float prevEntityDisFromMe = player.entity.GetPrevEntityDisFromMe(levelEntity.id);
		int num = range * range;
		if ((prevEntityDisFromMe == -1f || prevEntityDisFromMe > (float)num) && sqrMagnitude <= (float)num)
		{
			flag = true;
			LogicLog.Log($"进入实体范围 实体mcid：{levelEntity.entityConfig?.id}, range {range}cm.");
		}
		else if (prevEntityDisFromMe != -1f && prevEntityDisFromMe <= (float)num && sqrMagnitude > (float)num)
		{
			flag2 = true;
			LogicLog.Log($"离开实体范围 实体mcid：{levelEntity.entityConfig?.id}, range {range}cm.");
		}
		if (((flag | flag2) && rangeTriggerType == ServiceTriggerMoveRangeType.AnyWay) || (flag && rangeTriggerType == ServiceTriggerMoveRangeType.Approach) || (flag2 && rangeTriggerType == ServiceTriggerMoveRangeType.FarAway))
		{
			return base.OnTrigger(player, dynamicParam, dynamicValueTypePram);
		}
		return false;
	}

	public override void OnReset()
	{
		base.OnReset();
		range = 0;
		rangeTriggerType = ServiceTriggerMoveRangeType.Approach;
	}
}
