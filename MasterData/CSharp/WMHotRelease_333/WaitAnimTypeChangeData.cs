public class WaitAnimTypeChangeData : BattlePerformData
{
	private BaseUnitView view;

	private AnimCtrollerType type = AnimCtrollerType.None;

	public WaitAnimTypeChangeData()
	{
		HadDuration = true;
	}

	public override void OnPerform()
	{
		if (type != AnimCtrollerType.None)
		{
			view.SwitchAnimCtrl(type, immediately: false, () =>
			{
				HadDuration = false;
			});
		}
		else
		{
			view.SwitchAnimCtrl(AnimCtrollerType.Normal, immediately: false, () =>
			{
				HadDuration = false;
			});
		}
	}

	public static void Create(PerformData performData, BaseUnitView view, AnimCtrollerType type)
	{
		WaitAnimTypeChangeData battleData = BattleDataPool.Inst.GetBattleData<WaitAnimTypeChangeData>();
		battleData.type = type;
		battleData.view = view;
		performData.AppendPerform(battleData);
	}

	public override void Clear()
	{
		base.Clear();
		HadDuration = true;
	}
}
