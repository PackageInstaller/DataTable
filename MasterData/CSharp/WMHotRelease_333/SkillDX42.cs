public class SkillDX42 : GridBaseSkillCtrl
{
	public override void Start(PerformData performData, GridVector pos, string effectId)
	{
		base.Start(performData, pos, effectId);
		NPCRescue_NPCRetreatPointBuff nPCRescue_NPCRetreatPointBuff = new NPCRescue_NPCRetreatPointBuff(_effectParam, _gridCtrl);
		_gridCtrl.BuffContainer.OnlyAddBuff(nPCRescue_NPCRetreatPointBuff);
		nPCRescue_NPCRetreatPointBuff.Execute(performData);
	}
}
