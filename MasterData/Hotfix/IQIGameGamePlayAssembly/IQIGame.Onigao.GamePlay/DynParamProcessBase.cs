using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

public abstract class DynParamProcessBase
{
	public abstract EntityDynamicParamType paramType { get; }

	public LevelPlayRegionController regionCtrl { get; }

	public virtual bool ignoreTriggerHeight => false;

	public virtual bool isContainTriggerRect => false;

	public DynParamProcessBase(LevelPlayRegionController regionCtrl)
	{
		this.regionCtrl = regionCtrl;
	}

	public virtual void OnEntityAddProcess(LevelPlayBaseEntity entity, BaseEntityDynamicParam currentParam, in IReadOnlyDictionary<EntityDynamicParamType, BaseEntityDynamicParam> paramMap)
	{
		if (isContainTriggerRect && paramMap.TryGetValue(EntityDynamicParamType.TriggerRect, out var value) && value is EntityParamTriggerRect triggerRect)
		{
			regionCtrl.entityCtrl.AddEntityTriggerRange(entity, triggerRect);
		}
	}

	public virtual void OnOneParamEffectiveAdded(BaseEntityDynamicParam paramValue, LevelPlayBaseEntity entity)
	{
	}

	public virtual void OnOneParamEffectiveRemoved(BaseEntityDynamicParam paramValue, LevelPlayBaseEntity entity)
	{
	}

	public virtual void OnListParamEffectiveChanged(EntityDynamicParamType paramType, IReadOnlyList<BaseEntityDynamicParam> paramValueList, IReadOnlyList<LevelPlayBaseEntity> entityList)
	{
	}
}
