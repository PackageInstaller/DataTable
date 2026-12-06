using System.Collections.Generic;

public class Skill40211 : PassiveSkillCtrl
{
	public override void Start(PerformData performData)
	{
		base.Start(performData);
		List<BaseUnitCtrl> allAliveUnitByType = UnitManager.Inst.GetAllAliveUnitByType(UnitForcesManager.Inst.playerUnitForces, exceptBlock: true);
		allAliveUnitByType = SkillTargetsHelper.FilterOutArmiesInConfigWithOutUnit(allAliveUnitByType, _skill.skBase.SkillTargets);
		foreach (BaseUnitCtrl item in allAliveUnitByType)
		{
			for (int i = 0; i < _skill.skBase.BuffData.Count; i++)
			{
				RawAddBuffCommand.CreateAndExcute(performData, null, item, _skill.skBase.BuffData.get_Item(i));
			}
		}
	}
}
