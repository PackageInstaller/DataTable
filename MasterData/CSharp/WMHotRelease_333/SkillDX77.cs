public class SkillDX77 : GridBaseSkillCtrl
{
	public override void Start(PerformData performData, GridVector pos, string effectId)
	{
		base.Start(performData, pos, effectId);
		SkillDX77_FOWLitBuff skillDX77_FOWLitBuff = new SkillDX77_FOWLitBuff(_effectParam, _gridCtrl);
		_gridCtrl.BuffContainer.OnlyAddBuff(skillDX77_FOWLitBuff);
		skillDX77_FOWLitBuff.Execute(performData);
	}
}
