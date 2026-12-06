public class SkillDX76 : GridBaseSkillCtrl
{
	public override void Start(PerformData performData, GridVector pos, string effectId)
	{
		base.Start(performData, pos, effectId);
		SkillDX76_ShowAndHideRoundBuff skillDX76_ShowAndHideRoundBuff = new SkillDX76_ShowAndHideRoundBuff(_effectParam, _gridCtrl);
		_gridCtrl.BuffContainer.OnlyAddBuff(skillDX76_ShowAndHideRoundBuff);
		skillDX76_ShowAndHideRoundBuff.Execute(performData);
	}
}
