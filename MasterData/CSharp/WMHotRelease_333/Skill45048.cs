using System.Collections.Generic;

public class Skill45048 : PassiveSkillCtrl, IUndo
{
	private bool _finish;

	private SkillEventListener _skillEventListener;

	private List<Dictionary<string, object>> _selfRecords = new List<Dictionary<string, object>>();

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		UndoCtrl.inst.Add(this);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(57, OnBeforeSearchTarget, this);
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
		_skillEventListener.AddEventInfo(15, OnUnitActEnd, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		AddListener(performData);
		List<BaseUnitCtrl> skillTargets = SkillTargetsHelper.GetSkillTargets(_unit.model, _skill.skBase, _unit.model.pos);
		if (skillTargets.Count > 0)
		{
			_finish = true;
			return;
		}
		RawOnlyPerformCommand.CreateAndExcute(performData, _unit, _skill.skBase.skillPerform, needInterceptPerform: false);
		_unit.view.SwitchAnimCtrl(AnimCtrollerType.Submarine);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
	}

	private void OnBeforeSearchTarget(int eventId, IParam param)
	{
		if (!_finish)
		{
			BeforeSearchPararm beforeSearchPararm = param as BeforeSearchPararm;
			if (beforeSearchPararm.Attacker.dynamicId != _unit.model.dynamicId)
			{
				beforeSearchPararm.IgnoreTarget.Add(_unit.model.dynamicId, 1);
			}
		}
	}

	private void OnBeforeDamage(int eventId, IParam param)
	{
		if (!_finish)
		{
			BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
			if (beforeDamageParam.Target.model.dynamicId == _unit.model.dynamicId)
			{
				PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
				previewUnit.IsImmune = true;
			}
		}
	}

	private void OnUnitActEnd(int eventId, IParam param)
	{
		if (_finish)
		{
			return;
		}
		BattleUnitActEndEvtParam battleUnitActEndEvtParam = param as BattleUnitActEndEvtParam;
		if (battleUnitActEndEvtParam.dynamicId == _dynamicId)
		{
			List<BaseUnitCtrl> skillTargets = SkillTargetsHelper.GetSkillTargets(_unit.model, _skill.skBase, _unit.model.pos);
			if (skillTargets.Count > 0)
			{
				RawOnlyPerformCommand.CreateAndExcute(battleUnitActEndEvtParam.PerformData, _unit, "SkillAppend_1c", needInterceptPerform: false);
				RawTriggerCommand.CreateAndExcute(battleUnitActEndEvtParam.PerformData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, null, finishOnTrigger: false);
				RawRemoveBuffCommand.CreateAndExcute(battleUnitActEndEvtParam.PerformData, _unit, null, _skill.skBase.BuffData.get_Item(0).Id);
			}
		}
	}

	private void AddListener(PerformData performData)
	{
		_skillEventListener.RawAddListener(performData, 57);
		_skillEventListener.RawAddListener(performData, 43);
		_skillEventListener.RawAddListener(performData, 15);
	}

	private void ClearListener(PerformData performData)
	{
		_skillEventListener.RawRemoveListener(performData, 57);
		_skillEventListener.RawRemoveListener(performData, 43);
		_skillEventListener.RawRemoveListener(performData, 15);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		ClearListener(performData);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}

	public bool GetIsFinish()
	{
		return _finish;
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
		_unit.view.SwitchAnimCtrl(AnimCtrollerType.Normal);
		_finish = true;
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
		_finish = false;
		_unit.view.SwitchAnimCtrl(AnimCtrollerType.Submarine);
	}

	public void Undo(PerformData performData)
	{
		Dictionary<string, object> dictionary = _selfRecords.Undo();
		if (dictionary == null)
		{
			this.RemoveUndo();
			return;
		}
		_finish = dictionary.get_Item("finish").ToString() == "1";
		_unit.view.SwitchAnimCtrl((AnimCtrollerType)int.Parse(dictionary.get_Item("curAnimCtrlType").ToString()));
		if (!_finish && !_unit.BuffContainer.CheckHadBuff(_skill.skBase.BuffData.get_Item(0).Id))
		{
			RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		}
	}

	public void Record()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("finish", _finish ? 1 : 0);
		dictionary.Add("curAnimCtrlType", (int)_unit.view.curAnimCtrlType);
		Dictionary<string, object> data = dictionary;
		_selfRecords.Record(data);
	}
}
