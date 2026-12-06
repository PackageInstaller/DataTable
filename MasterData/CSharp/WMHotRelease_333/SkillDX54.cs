using UnityEngine;

public class SkillDX54 : GridBaseSkillCtrl
{
	public override void Start(PerformData performData, GridVector pos, string effectId)
	{
		base.Start(performData, pos, effectId);
		GameObject box = MapGridLayout.inst.FindElementGO(_gridCtrl);
		SkillDX54_ResPointBuff skillDX54_ResPointBuff = new SkillDX54_ResPointBuff(_effectParam, box, _gridCtrl);
		_gridCtrl.BuffContainer.OnlyAddBuff(skillDX54_ResPointBuff);
		skillDX54_ResPointBuff.Execute(performData);
	}
}
