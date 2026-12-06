public class CheckTargetDodgeOrImmuneLogic : BaseSkillLogic
{
	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		if (inputData.Attacker == null)
		{
			return PerformData.NextPerform[0];
		}
		PreviewUnit previewUnit = data.PreviewUnits.get_Item(inputData.Attacker.model.dynamicId);
		if (DamageHelper.IsDodge(previewUnit) || previewUnit.IsImmune)
		{
			return PerformData.NextPerform[1];
		}
		return PerformData.NextPerform[0];
	}

	public override void Clear()
	{
		base.Clear();
	}
}
