public class ChangeAttackIgnoreDefenseLogic : BaseSkillLogic
{
	private int _changePercent;

	private bool _attackerIsSelf = true;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_changePercent = int.Parse(data.SkillParamDic.get_Item("change_percent").ToString());
		if (data.SkillParamDic.ContainsKey("attacker_is_self"))
		{
			_attackerIsSelf = data.SkillParamDic.get_Item("attacker_is_self").ToString() == "1";
		}
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		BaseUnitCtrl baseUnitCtrl = ((!_attackerIsSelf) ? inputData.Target : _unit);
		PreviewUnit previewUnit = data.PreviewUnits.get_Item(baseUnitCtrl.model.dynamicId);
		previewUnit.IgnoreDefensePercent += _changePercent;
		return PerformData.NextPerform[0];
	}

	public override void Clear()
	{
		base.Clear();
		_changePercent = 0;
		_attackerIsSelf = true;
	}
}
