public static class GridEffectCheck
{
	public static void TriggerGridEffect(BaseUnitCtrl target, PerformData performParam, bool beforePerform = true, GridVector movePos = null)
	{
		GridVector gridVector = ((!(movePos == null)) ? movePos : target.model.pos);
		if (gridVector != target.model.lastPos)
		{
			GridEffectTriggerParam eventParamData = BattleDataPool.Inst.GetEventParamData<GridEffectTriggerParam>();
			eventParamData.unit = target;
			eventParamData.PerformData = performParam;
			eventParamData.beforePerform = beforePerform;
			BattleEventSystem.Inst.DispatchEvent(116, eventParamData);
		}
	}
}
