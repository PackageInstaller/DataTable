using System.Collections.Generic;

public class Skill15102Condition : SkillUseCondition
{
	public override SkillUseData CheckUse(BaseUnitCtrl unit, SkillInfo skill, GridVector usePos, bool canMove = false)
	{
		SkillUseData battleData = BattleDataPool.Inst.GetBattleData<SkillUseData>();
		List<BaseUnitCtrl> skillTargets = SkillTargetsHelper.GetSkillTargets(unit.model, skill.skBase, usePos);
		if (skillTargets.Count == 0)
		{
			return battleData;
		}
		IndicatorDir skillDir;
		if (skillTargets.Count == 1)
		{
			skillDir = ((unit.model.pos.x <= skillTargets.get_Item(0).model.pos.x) ? IndicatorDir.Right : IndicatorDir.Left);
			battleData.CanUse = true;
			battleData.Targets.AddRange(skillTargets);
			battleData.SkillDir = skillDir;
			return battleData;
		}
		BaseUnitCtrl targetFriend = null;
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		List<BaseUnitCtrl> list2 = new List<BaseUnitCtrl>();
		foreach (BaseUnitCtrl item in skillTargets)
		{
			if (item.UnitAI.AlreadyActed)
			{
				list.Add(item);
			}
			else
			{
				list2.Add(item);
			}
		}
		if (list.Count > 0)
		{
			FindTargetFriend(ref targetFriend, unit, list);
		}
		else
		{
			FindTargetFriend(ref targetFriend, unit, list2);
		}
		battleData.Targets.Add(targetFriend);
		skillDir = ((unit.model.pos.x <= targetFriend.model.pos.x) ? IndicatorDir.Right : IndicatorDir.Left);
		unit.model.ChangeIndicatorDir(skillDir);
		battleData.CanUse = true;
		battleData.SkillDir = skillDir;
		return battleData;
	}

	private void FindTargetFriend(ref BaseUnitCtrl targetFriend, BaseUnitCtrl self, List<BaseUnitCtrl> friends)
	{
		foreach (BaseUnitCtrl friend in friends)
		{
			if (targetFriend == null)
			{
				targetFriend = friend;
			}
			else if (self.model.pos.ManhattanDistanceTo(friend.model.pos) < self.model.pos.ManhattanDistanceTo(targetFriend.model.pos))
			{
				targetFriend = friend;
			}
			else if (self.model.pos.ManhattanDistanceTo(friend.model.pos) == self.model.pos.ManhattanDistanceTo(targetFriend.model.pos) && friend.model.pos.x < targetFriend.model.pos.x)
			{
				targetFriend = friend;
			}
		}
	}
}
