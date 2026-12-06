public class RawChangeAttributeCommand : RawPerformCommand
{
	private AttributeType _attributeType;

	private int _changeValue;

	private BaseUnitCtrl _target;

	private int _casterId = -1;

	public static void CreateAndExcute(PerformData performData, int casterId, BaseUnitCtrl target, AttributeType attributeType, int changeValue)
	{
		RawChangeAttributeCommand battleData = BattleDataPool.Inst.GetBattleData<RawChangeAttributeCommand>();
		battleData.Init(casterId, target, attributeType, changeValue);
		battleData.PreExcute(performData);
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	private void Init(int casterId, BaseUnitCtrl target, AttributeType attributeType, int changeValue)
	{
		_attributeType = attributeType;
		_changeValue = changeValue;
		_casterId = casterId;
		_target = target;
	}

	public override void Clear()
	{
		base.Clear();
		_attributeType = AttributeType.None;
		_changeValue = 0;
		_target = null;
		_casterId = -1;
	}

	public override void PreExcute(PerformData performData)
	{
		int dynamic = _target.model.GetDynamic(_attributeType);
		int newValue = dynamic + _changeValue;
		if (_attributeType != AttributeType.None && _changeValue != 0)
		{
			ChangeAttributeData battleData = BattleDataPool.Inst.GetBattleData<ChangeAttributeData>();
			battleData.AttributeType = _attributeType;
			battleData.OldValue = dynamic;
			battleData.NewValue = newValue;
			battleData.Target = _target;
			battleData.CasterId = _casterId;
			battleData.PreExcute();
			performData.AppendPerform(battleData);
		}
	}
}
