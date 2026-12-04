namespace IQIGame.Onigao.GamePlay;

public class DynParamProcessLedge : DynParamProcessBase
{
	public override EntityDynamicParamType paramType => EntityDynamicParamType.Ledge;

	public override bool isContainTriggerRect => true;

	public DynParamProcessLedge(LevelPlayRegionController regionCtrl)
		: base(regionCtrl)
	{
	}

	public override void OnOneParamEffectiveAdded(BaseEntityDynamicParam paramValue, LevelPlayBaseEntity entity)
	{
		EntityParamLedgeData arg = paramValue as EntityParamLedgeData;
		MsgDispatcher.Broadcast(MsgEventType.Level_AddJumpLedge, arg, entity);
	}

	public override void OnOneParamEffectiveRemoved(BaseEntityDynamicParam paramValue, LevelPlayBaseEntity entity)
	{
		EntityParamLedgeData arg = paramValue as EntityParamLedgeData;
		MsgDispatcher.Broadcast(MsgEventType.Level_RemoveJumpLedge, arg, entity);
	}
}
