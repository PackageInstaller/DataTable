public class SkillDX40 : GridBaseSkillCtrl
{
	public override void Start(PerformData performData, GridVector pos, string effectId)
	{
		base.Start(performData, pos, effectId);
		NPCRescue_NPCStartPointBuff nPCRescue_NPCStartPointBuff = new NPCRescue_NPCStartPointBuff(_gridCtrl);
		_gridCtrl.BuffContainer.OnlyAddBuff(nPCRescue_NPCStartPointBuff);
		nPCRescue_NPCStartPointBuff.Execute(performData);
	}
}
