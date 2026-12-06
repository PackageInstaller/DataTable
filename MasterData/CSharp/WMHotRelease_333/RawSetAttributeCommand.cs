public class RawSetAttributeCommand : RawPerformCommand
{
	private AttributeType _attributeType;

	private int _setValue;

	private BaseUnitCtrl _target;

	private int _casterId = -1;

	public static void CreateAndExcute(PerformData performData, int casterId, BaseUnitCtrl target, AttributeType attributeType, int setValue)
	{
		RawSetAttributeCommand battleData = BattleDataPool.Inst.GetBattleData<RawSetAttributeCommand>();
		battleData.Init(casterId, target, attributeType, setValue);
		battleData.PreExcute(performData);
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	private void Init(int casterId, BaseUnitCtrl target, AttributeType attributeType, int setValue)
	{
		_attributeType = attributeType;
		_setValue = setValue;
		_casterId = casterId;
		_target = target;
	}

	public override void Clear()
	{
		base.Clear();
		_attributeType = AttributeType.None;
		_setValue = 0;
		_target = null;
		_casterId = -1;
	}

	public override void PreExcute(PerformData performData)
	{
		int dynamic = _target.model.GetDynamic(_attributeType);
		if (_attributeType != AttributeType.None)
		{
			ChangeAttributeData battleData = BattleDataPool.Inst.GetBattleData<ChangeAttributeData>();
			battleData.AttributeType = _attributeType;
			battleData.OldValue = dynamic;
			battleData.NewValue = _setValue;
			battleData.Target = _target;
			battleData.CasterId = _casterId;
			battleData.PreExcute();
			performData.AppendPerform(battleData);
			if ((_attributeType == AttributeType.Hp || _attributeType == AttributeType.Armor) && performData.PreviewUnits.ContainsKey(_target.model.dynamicId))
			{
				performData.PreviewUnits.get_Item(_target.model.dynamicId).SetAttribute(_attributeType, _setValue);
				float num = performData.PreviewUnits.get_Item(_target.model.dynamicId).AttributeDic.get_Item(AttributeType.Hp);
				float num2 = performData.PreviewUnits.get_Item(_target.model.dynamicId).AttributeDic.get_Item(AttributeType.Armor);
				performData.PreviewUnits.get_Item(_target.model.dynamicId).UpdateCurrentArmorAndHp((int)num, (int)num2);
			}
		}
	}
}
