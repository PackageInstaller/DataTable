public class SkillDX61 : GridBaseSkillCtrl
{
	public override void Start(PerformData performData, GridVector pos, string effectId)
	{
		base.Start(performData, pos, effectId);
		SkillDX61_UnlockRoomBuff skillDX61_UnlockRoomBuff = new SkillDX61_UnlockRoomBuff(_effectParam, _gridCtrl);
		_gridCtrl.BuffContainer.OnlyAddBuff(skillDX61_UnlockRoomBuff);
		skillDX61_UnlockRoomBuff.Execute(performData);
	}
}
