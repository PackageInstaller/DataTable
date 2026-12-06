public class CounterData : BattlePerformData
{
	private int _number = -1;

	private int _id = -1;

	private BaseUnitCtrl _unit;

	private TriggerFrom _from;

	public void Init(BaseUnitCtrl unit, int number, TriggerFrom from, int id)
	{
		_unit = unit;
		_number = number;
		_from = from;
		_id = id;
	}

	public override void PreExcute()
	{
		ICounter counter = GetCounter();
		counter.ChangeCount(_number);
	}

	public override void Undo()
	{
		ICounter counter = GetCounter();
		counter.RevertCount(_number);
	}

	public override void Clear()
	{
		base.Clear();
		_unit = null;
		_number = -1;
		_from = TriggerFrom.None;
		_id = -1;
	}

	public ICounter GetCounter()
	{
		return _from switch
		{
			TriggerFrom.Buff => _unit.BuffContainer.GetStatus(_id) as ICounter, 
			TriggerFrom.ActiveSkill => _unit.skillCtrl.GetActiveSkill(_id) as ICounter, 
			TriggerFrom.PassiveSkill => _unit.skillCtrl.GetPassiveSkill(_id) as ICounter, 
			_ => null, 
		};
	}
}
