public class SkillDX74 : GridBaseSkillCtrl
{
	public override void Start(PerformData performData, GridVector pos, string effectId)
	{
		base.Start(performData, pos, effectId);
		SkillDX74_ActionAgainBuff skillDX74_ActionAgainBuff = new SkillDX74_ActionAgainBuff(_effectParam, _gridCtrl);
		_gridCtrl.BuffContainer.OnlyAddBuff(skillDX74_ActionAgainBuff);
		skillDX74_ActionAgainBuff.Execute(performData);
	}
}
