public class BeforeRoundEndTrigger : BaseTrigger
{
	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		InitEventListenerInfo(88, OnBeforeChangeRound, this);
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		base.Excute(data, inputData);
		AddEventListener(data, 88);
		return PerformData.NextPerform[0];
	}

	private void OnBeforeChangeRound(int id, IParam param)
	{
		BeforeChangeRoundParam beforeChangeRoundParam = param as BeforeChangeRoundParam;
		if (_skillDriver != null)
		{
			NodeInputData battleData = BattleDataPool.Inst.GetBattleData<NodeInputData>();
			battleData.Target = _unit;
			_skillDriver.DriverExcute(beforeChangeRoundParam.PerformData, battleData);
			BattleDataPool.Inst.ClearBattleData(battleData);
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		RemoveEventListener(performData, 88);
	}

	public override void Clear()
	{
		base.Clear();
	}
}
