public class TriggerData : BattlePerformData
{
	private int _id = -1;

	private int _index = -1;

	private BaseUnitCtrl _unit;

	private MapGridItemCtrl _grid;

	private TriggerFrom _from;

	private TriggerParam _param;

	public void Init(BaseUnitCtrl unit, MapGridItemCtrl grid, TriggerFrom from, int id, int index, TriggerParam param)
	{
		_unit = unit;
		_grid = grid;
		_from = from;
		_id = id;
		_index = index;
		_param = param;
	}

	public override void PreExcute()
	{
		ITrigger trigger = GetTrigger();
		trigger.PreExcuteTrigger(_index, _param);
	}

	public override void OnPerform()
	{
		GetTrigger()?.ExcuteTrigger(_index, _param);
	}

	public override void Undo()
	{
		ITrigger trigger = GetTrigger();
		trigger.RevertTrigger(_index, _param);
	}

	public override void Clear()
	{
		base.Clear();
		_unit = null;
		_grid = null;
		_from = TriggerFrom.None;
		_id = -1;
		_index = -1;
		if (_param != null)
		{
			BattleDataPool.Inst.ClearBattleData(_param);
			_param = null;
		}
	}

	private ITrigger GetTrigger()
	{
		switch (_from)
		{
		case TriggerFrom.Buff:
			if (_unit != null)
			{
				return _unit.BuffContainer.GetStatus(_id) as ITrigger;
			}
			if (_grid != null)
			{
				return _grid.BuffContainer.GetStatus(_id) as ITrigger;
			}
			return null;
		case TriggerFrom.ActiveSkill:
			return _unit.skillCtrl.GetActiveSkill(_id) as ITrigger;
		case TriggerFrom.PassiveSkill:
			return _unit.skillCtrl.GetPassiveSkill(_id);
		case TriggerFrom.BattleStatistics:
			return BaseBattleScene.inst.BattleStatistics;
		case TriggerFrom.BattleUnitIcon:
			return BattleUI.inst.battleUnitIconManager;
		case TriggerFrom.GameCtrl:
			return GameCtrl.inst;
		case TriggerFrom.BuffDuration:
			if (_unit != null)
			{
				return _unit.BuffContainer.GetStatus(_id)?.GetDurationCtrl();
			}
			return _grid.BuffContainer.GetStatus(_id)?.GetDurationCtrl();
		case TriggerFrom.ActiveSkillCD:
			return _unit.skillCtrl.GetActiveSkill(_id).CDCtrl as SkillCDCtrl;
		case TriggerFrom.PassiveSkillCD:
		{
			IPassiveSkillCD passiveSkillCD = _unit.skillCtrl.GetPassiveSkill(_id) as IPassiveSkillCD;
			return passiveSkillCD.GetCDCtrl();
		}
		case TriggerFrom.BattleUI:
			return BattleUI.inst;
		case TriggerFrom.BattleModel:
			return BaseBattleScene.inst.BattleModeCtrl;
		case TriggerFrom.MapStar:
			return BaseBattleScene.inst.BattleStarManager.GetMapStarCondition(_id);
		case TriggerFrom.UnitAnimGroup:
			return BaseBattleScene.inst.unitAnimGroup;
		default:
			return null;
		}
	}
}
