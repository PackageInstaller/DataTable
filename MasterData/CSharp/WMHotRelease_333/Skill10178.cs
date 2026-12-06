using System.Collections.Generic;

public class Skill10178 : ActiveSkillCtrl
{
	private int _removeNegativeStatusCount = 2;

	private int _targetStatusId = 522;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_removeNegativeStatusCount = int.Parse(skill.skBase.SkillParameter[1]);
		_targetStatusId = int.Parse(skill.skBase.SkillParameter[2]);
		BattleEventSystem.Inst.AddEventListener(50, OnAfterPerformCheck, this);
	}

	private void OnAfterPerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.ProcessAttacker.model.dynamicId != _unit.model.dynamicId || performCheckParam.Type != PerformProcessType.Skill)
		{
			return;
		}
		SkillCheckParam skillCheckParam = performCheckParam.CheckParm as SkillCheckParam;
		if (skillCheckParam.SkillInfo.ID != SkillInfo.ID)
		{
			return;
		}
		List<BaseUnitCtrl> skillTargets = skillCheckParam.SkillTargets;
		foreach (BaseUnitCtrl item in skillTargets)
		{
			List<BaseSkillStatus> canDisperseStatus = item.BuffContainer.GetCanDisperseStatus(isPositive: false);
			if (canDisperseStatus.Count == 0)
			{
				continue;
			}
			if (canDisperseStatus.Count <= _removeNegativeStatusCount)
			{
				foreach (BaseSkillStatus item2 in canDisperseStatus)
				{
					RawRemoveBuffCommand.CreateAndExcute(performCheckParam.PerformData, item, null, item2.StatusId);
				}
				continue;
			}
			for (int i = 0; i < _removeNegativeStatusCount; i++)
			{
				ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(performCheckParam.PerformData);
				int randomInt = probabilityTriggerData.GetRandomInt(0, canDisperseStatus.Count);
				RawRemoveBuffCommand.CreateAndExcute(performCheckParam.PerformData, item, null, canDisperseStatus.get_Item(randomInt).StatusId);
				canDisperseStatus.RemoveAt(randomInt);
			}
		}
		if (_unit.BuffContainer.CheckHadBuff(_targetStatusId))
		{
			EnterExtraActionParam enterExtraActionParam = new EnterExtraActionParam();
			enterExtraActionParam.Attacker = _unit;
			enterExtraActionParam.TeleportState = AIState.RepairVehicleExtraActionTeleportState;
			performCheckParam.PerformData.AddExtraAction(BattleStateType.ExtraActionPerformState, enterExtraActionParam);
		}
	}

	public override void Clear()
	{
		base.Clear();
		BattleEventSystem.Inst.RemoveEventListener(50, OnAfterPerformCheck, this);
	}
}
