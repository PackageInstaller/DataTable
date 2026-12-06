using System.Collections.Generic;

public class Skill40105Buff : PassiveSkillCtrl, IUndo
{
	private int _clearCount;

	private bool _used;

	private SkillEventListener _skillEventListener;

	private List<int> _selfRecords = new List<int>();

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		UndoCtrl.inst.Add(this);
		_clearCount = int.Parse(_skill.skBase.SkillParameter[0]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(1, OnUnitHPAndArmorChange, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 1);
	}

	private void OnUnitHPAndArmorChange(int eventId, IParam param)
	{
		if (!_used)
		{
			UnitHpAndArmorChangeEvtParam unitHpAndArmorChangeEvtParam = param as UnitHpAndArmorChangeEvtParam;
			if (unitHpAndArmorChangeEvtParam.DynamicId == _dynamicId && unitHpAndArmorChangeEvtParam.NewArmor != unitHpAndArmorChangeEvtParam.OldArmor && unitHpAndArmorChangeEvtParam.NewArmor <= 0)
			{
				RandomStatus(unitHpAndArmorChangeEvtParam.PerformData, _unit);
				RawAddBuffCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
				RawTriggerCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, null, finishOnTrigger: false);
			}
		}
	}

	private void RandomStatus(PerformData data, BaseUnitCtrl target)
	{
		List<BaseSkillStatus> canDisperseStatus = target.BuffContainer.GetCanDisperseStatus(isPositive: false);
		if (canDisperseStatus == null || canDisperseStatus.Count == 0)
		{
			return;
		}
		int count = canDisperseStatus.Count;
		if (count <= _clearCount)
		{
			for (int i = 0; i < count; i++)
			{
				RawRemoveBuffCommand.CreateAndExcute(data, target, null, canDisperseStatus.get_Item(i).StatusId);
			}
			return;
		}
		for (int j = 0; j < _clearCount; j++)
		{
			ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(data);
			int randomInt = probabilityTriggerData.GetRandomInt(0, canDisperseStatus.Count);
			RawRemoveBuffCommand.CreateAndExcute(data, target, null, canDisperseStatus.get_Item(randomInt).StatusId);
			canDisperseStatus.RemoveAt(randomInt);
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
		_skillEventListener.RawRemoveListener(performData, 1);
	}

	public override void Clear()
	{
		base.Clear();
		_used = false;
		_skillEventListener.Clear();
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
		_used = true;
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
		_used = false;
	}

	public void Undo(PerformData performData)
	{
		int num = _selfRecords.Undo();
		if (num != -1)
		{
			_used = num == 1;
		}
	}

	public void Record()
	{
		int data = (_used ? 1 : 0);
		_selfRecords.Record(data);
	}
}
