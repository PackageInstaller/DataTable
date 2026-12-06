public class SkillDX60 : GridBaseSkillCtrl
{
	public override void Start(PerformData performData, GridVector pos, string effectId)
	{
		base.Start(performData, pos, effectId);
		SkillDX60_AmbushPointBuff skillDX60_AmbushPointBuff = new SkillDX60_AmbushPointBuff(_effectParam, _gridCtrl);
		_gridCtrl.BuffContainer.OnlyAddBuff(skillDX60_AmbushPointBuff);
		skillDX60_AmbushPointBuff.Execute(performData);
	}
}
