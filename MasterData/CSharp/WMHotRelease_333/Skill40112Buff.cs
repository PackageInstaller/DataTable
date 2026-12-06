using System.Collections.Generic;

public class Skill40112Buff : PassiveSkillCtrl
{
	private int _statusID;

	private int _range;

	private int _count;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_statusID = int.Parse(_skill.skBase.SkillParameter[0]);
		_range = int.Parse(_skill.skBase.SkillParameter[1]);
		_count = int.Parse(_skill.skBase.SkillParameter[2]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(67, OnStatusAdd, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 67);
	}

	private void OnStatusAdd(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (onStatusAddParam.StatusId != _statusID || onStatusAddParam.Target == null || onStatusAddParam.Target.model.dynamicId != _unit.model.dynamicId || onStatusAddParam.PerformData.ExtraAction != BattleStateType.NoneState)
		{
			return;
		}
		List<BaseUnitCtrl> surroundingUnits = FindTargetHelper.GetSurroundingUnits(_unit, _range);
		int num = 0;
		for (int i = 0; i < surroundingUnits.Count; i++)
		{
			BaseUnitModel model = surroundingUnits.get_Item(i).model;
			if (model.ArmyTypes.Contains(ArmyType.Land) && _unit.model.IsEnemyForce(model))
			{
				num++;
			}
		}
		if (num >= _count)
		{
			EnterExtraActionParam enterExtraActionParam = new EnterExtraActionParam();
			enterExtraActionParam.Attacker = _unit;
			enterExtraActionParam.TeleportState = AIState.AIExtraActionTeleportState;
			onStatusAddParam.PerformData.AddExtraAction(BattleStateType.ExtraActionPerformState, enterExtraActionParam);
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 67);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
