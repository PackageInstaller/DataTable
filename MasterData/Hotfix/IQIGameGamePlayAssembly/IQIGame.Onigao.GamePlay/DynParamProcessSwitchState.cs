using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

public class DynParamProcessSwitchState : DynParamProcessBase
{
	public override EntityDynamicParamType paramType => EntityDynamicParamType.EntitySwitchState;

	public override bool isContainTriggerRect => true;

	public DynParamProcessSwitchState(LevelPlayRegionController regionCtrl)
		: base(regionCtrl)
	{
	}

	public override void OnEntityAddProcess(LevelPlayBaseEntity entity, BaseEntityDynamicParam currentParam, in IReadOnlyDictionary<EntityDynamicParamType, BaseEntityDynamicParam> paramMap)
	{
		if (currentParam is EntityParamSwitchState switchState)
		{
			LevelSimpleStateComponent levelSimpleStateComponent = entity.AddComponentWithPool<LevelSimpleStateComponent>(ETComponentType.LevelSimpleState, out var isCreate);
			if (isCreate)
			{
				levelSimpleStateComponent.InitSimpleStateEntity(switchState);
			}
			base.OnEntityAddProcess(entity, currentParam, in paramMap);
		}
	}

	public override void OnOneParamEffectiveAdded(BaseEntityDynamicParam paramValue, LevelPlayBaseEntity entity)
	{
		LevelSimpleStateComponent levelSimpleStateComponent = entity.GetLevelSimpleStateComponent();
		MsgDispatcher.Broadcast(MsgEventType.Level_EntityStateChanged, entity, levelSimpleStateComponent.switchState, levelSimpleStateComponent.currentStateIndex);
	}
}
