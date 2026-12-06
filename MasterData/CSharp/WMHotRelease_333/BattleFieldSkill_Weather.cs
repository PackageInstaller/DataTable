public class BattleFieldSkill_Weather : BaseBattleFieldSkill
{
	private int _buffCount;

	public override void Start(SkillInfo skillInfo)
	{
		base.Start(skillInfo);
		_buffCount = _skillInfo.skBase.BuffData.Count;
		AddTargetFilter(new AllUnitTargetsFilter(), SetStatus, ClearStatus);
	}

	private void SetStatus(PerformData performData, BaseUnitCtrl target)
	{
		for (int i = 0; i < _buffCount; i++)
		{
			StatusData statusData = _skillInfo.skBase.BuffData.get_Item(i);
			BaseSkillStatus status = target.BuffContainer.GetStatus(statusData.Id);
			if (status == null)
			{
				RawAddBuffCommand.CreateAndExcute(performData, null, target, statusData);
			}
		}
	}

	private void ClearStatus(PerformData performData, BaseUnitCtrl target, bool dead)
	{
		for (int i = 0; i < _buffCount; i++)
		{
			StatusData statusData = _skillInfo.skBase.BuffData.get_Item(i);
			if (target.BuffContainer.CheckHadBuff(statusData.Id))
			{
				RawRemoveBuffCommand.CreateAndExcute(performData, target, null, statusData.Id);
			}
		}
	}
}
