public class SkillDX27 : GridBaseSkillCtrl
{
	public override void Start(PerformData performData, GridVector pos, string effectId)
	{
		base.Start(performData, pos, effectId);
		SkillDX27_TeleportBuff skillDX27_TeleportBuff = new SkillDX27_TeleportBuff(_effectParam, _gridCtrl);
		_gridCtrl.BuffContainer.OnlyAddBuff(skillDX27_TeleportBuff);
		skillDX27_TeleportBuff.Execute(performData);
	}
}
