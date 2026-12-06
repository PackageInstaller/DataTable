using System.Collections.Generic;

public class Skill45269 : PassiveSkillCtrl
{
	private int _statusId = 479;

	private int _addPercent = 50;

	private int _subPercent = 50;

	private SkillEventListener _skillEventListener;

	private List<MapGridItemCtrl> _canStayGrid = new List<MapGridItemCtrl>();

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_statusId = int.Parse(_skill.skBase.SkillParameter[0]);
		_addPercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_subPercent = int.Parse(_skill.skBase.SkillParameter[2]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
		_skillEventListener.AddEventInfo(39, OnBeforeDead, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 43);
		_skillEventListener.RawAddListener(performData, 39);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 43);
		_skillEventListener.RawRemoveListener(performData, 39);
	}

	private void OnBeforeDamage(int eventId, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.Target.model.dynamicId == _dynamicId && beforeDamageParam.Type != DamageType.DotDamage)
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(beforeDamageParam.AttackerId);
			if (unitCtrl.BuffContainer.CheckHadBuff(_statusId))
			{
				previewUnit.DamageChangePercent += _addPercent;
			}
			else
			{
				previewUnit.DamageChangePercent -= _subPercent;
			}
		}
	}

	private void OnBeforeDead(int id, IParam param)
	{
		BeforeUnitDeadEvtParam beforeUnitDeadEvtParam = param as BeforeUnitDeadEvtParam;
		if (beforeUnitDeadEvtParam.dynamicId != _unit.model.dynamicId)
		{
			return;
		}
		List<GridVector> rangeGrids = GridVectorHelper.GetRangeGrids(3, _unit.model.pos);
		for (int i = 0; i < rangeGrids.Count; i++)
		{
			MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(rangeGrids.get_Item(i));
			if (byPos != null && !byPos.hasUnit && !byPos.hasDeadUnit && byPos.data.HasEffect(GridEffect.DX01))
			{
				_canStayGrid.Add(byPos);
			}
		}
		if (_canStayGrid.Count != 0)
		{
			if (_canStayGrid.Count == 1)
			{
				RawAddBuffCommand.CreateAndExcute(beforeUnitDeadEvtParam.PerformData, _unit, _canStayGrid.get_Item(0), _skill.skBase.BuffData.get_Item(0));
			}
			else
			{
				ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(beforeUnitDeadEvtParam.PerformData);
				int randomInt = probabilityTriggerData.GetRandomInt(0, _canStayGrid.Count);
				RawAddBuffCommand.CreateAndExcute(beforeUnitDeadEvtParam.PerformData, _unit, _canStayGrid.get_Item(randomInt), _skill.skBase.BuffData.get_Item(0));
			}
			_canStayGrid.Clear();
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

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
