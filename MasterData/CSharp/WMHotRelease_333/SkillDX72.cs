public class SkillDX72 : GridBaseSkillCtrl
{
	public override void Start(PerformData performData, GridVector pos, string effectId)
	{
		base.Start(performData, pos, effectId);
		SkillDX72_BlockBombBuff skillDX72_BlockBombBuff = new SkillDX72_BlockBombBuff(_effectParam, _gridCtrl);
		_gridCtrl.BuffContainer.OnlyAddBuff(skillDX72_BlockBombBuff);
		skillDX72_BlockBombBuff.Execute(performData);
	}
}
