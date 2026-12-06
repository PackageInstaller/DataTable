public class Skill40236 : PassiveSkillCtrl
{
	private int _skillID = 20094;

	private int _needValue = 4;

	private int _addPercent = 20;

	private int _addValue = 3;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_needValue = int.Parse(_skill.skBase.SkillParameter[0]);
		_addPercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_addValue = int.Parse(_skill.skBase.SkillParameter[2]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(50, OnAfterPerformCheck, this);
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		_skillEventListener.RawAddListener(performData, 50);
		_skillEventListener.RawAddListener(performData, 43);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == _dynamicId && DamageHelper.CheckIsActiveDamage(beforeDamageParam.Type) && (int)_unit.model.MoveValue > _needValue)
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			previewUnit.DamageChangePercent += _addPercent;
			ExtraMoveEventParam extraMoveEventParam = new ExtraMoveEventParam();
			extraMoveEventParam.SkillId = _skill.ID;
			extraMoveEventParam.Attacker = _unit;
			extraMoveEventParam.MoveValue = _addValue;
			beforeDamageParam.PerformData.AddExtraAction(BattleStateType.ExtraMovePerformState, extraMoveEventParam);
		}
	}

	private void OnAfterPerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.ProcessAttacker.model.dynamicId == _dynamicId && performCheckParam.Type == PerformProcessType.Skill && performCheckParam.CheckParm is SkillCheckParam skillCheckParam && skillCheckParam.Attacker.model.dynamicId == _dynamicId && (_skillID == -1 || skillCheckParam.SkillInfo.ID == _skillID))
		{
			RawAddBuffCommand.CreateAndExcute(performCheckParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(1));
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 50);
		_skillEventListener.RawRemoveListener(performData, 43);
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
