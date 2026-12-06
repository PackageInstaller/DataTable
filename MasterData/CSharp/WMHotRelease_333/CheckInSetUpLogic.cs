public class CheckInSetUpLogic : BaseSkillLogic
{
	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		if (!(inputData.Target.UnitAI is ISPGMode iSPGMode) || iSPGMode.GetSPGMode() == SelfPropelledArtilleryMode.Move)
		{
			return PerformData.NextPerform[0];
		}
		return PerformData.NextPerform[1];
	}

	public override void Clear()
	{
		base.Clear();
	}
}
