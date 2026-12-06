using System.Collections.Generic;

public class Skill45003Buff : PassiveSkillCtrl
{
	private int _distance;

	private int _percent;

	private List<BaseUnitCtrl> _result = new List<BaseUnitCtrl>();

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_distance = int.Parse(_skill.skBase.SkillParameter[0]);
		_percent = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(59, OnAfterDamage, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 59);
	}

	private void OnAfterDamage(int id, IParam param)
	{
		OnAfterDamageEventParam onAfterDamageEventParam = param as OnAfterDamageEventParam;
		if (onAfterDamageEventParam.attacker == null || onAfterDamageEventParam.attacker.model.dynamicId != _unit.model.dynamicId)
		{
			return;
		}
		List<BaseUnitCtrl> allAliveEnemy = UnitManager.Inst.GetAllAliveEnemy(UnitForcesManager.Inst.playerUnitForces);
		_result.Clear();
		for (int i = 0; i < allAliveEnemy.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = allAliveEnemy.get_Item(i);
			if (baseUnitCtrl.model.ArmyTypes.Contains(ArmyType.Land) && _unit.model.pos.ManhattanDistanceTo(baseUnitCtrl.model.pos) <= _distance)
			{
				_result.Add(baseUnitCtrl);
			}
		}
		if (_result.Count != 0)
		{
			for (int j = 0; j < _result.Count; j++)
			{
				RawSplashAttackCommand.CreateAndExcute(onAfterDamageEventParam.PerformData, onAfterDamageEventParam.attacker, _result.get_Item(j), _percent, needTimelineEvent: false, string.Empty);
			}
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
		_skillEventListener.RawRemoveListener(performData, 59);
	}

	public override void Clear()
	{
		base.Clear();
		_result.Clear();
		_skillEventListener.Clear();
	}
}
