public class ChangeTargetComboTimesLogic : BaseSkillLogic
{
	private int _changeCount;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_changeCount = int.Parse(data.SkillParamDic.get_Item("change_count").ToString());
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		if (_changeCount != 0)
		{
			RawCounterCommand.CreateAndExcute(data, inputData.Target, _changeCount, TriggerFrom.Buff, 88, finishOnCount0: false);
		}
		return PerformData.NextPerform[0];
	}

	public override void Clear()
	{
		base.Clear();
		_changeCount = 0;
	}
}
