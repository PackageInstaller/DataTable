using System.Collections.Generic;

public class Skill45255 : PassiveSkillCtrl, IPassiveSkillCD
{
	private int _percent;

	private int _statusId;

	private SkillEventListener _skillEventListener;

	private SkillCDCtrl _cdCtrl;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_percent = int.Parse(_skill.skBase.SkillParameter[0]);
		_statusId = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(15, OnUnitActEnd, this);
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
		_cdCtrl = new SkillCDCtrl();
		_cdCtrl.Init(_dynamicId, skill);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 15);
		_skillEventListener.RawAddListener(performData, 43);
	}

	private void OnUnitActEnd(int id, IParam param)
	{
		if (_cdCtrl.CooldownRound > 0)
		{
			return;
		}
		BattleUnitActEndEvtParam battleUnitActEndEvtParam = param as BattleUnitActEndEvtParam;
		if (battleUnitActEndEvtParam.dynamicId != _unit.model.dynamicId)
		{
			return;
		}
		List<GridVector> rangeGrids = GridVectorHelper.GetRangeGrids(1, _unit.model.pos);
		if (checkGrid(rangeGrids))
		{
			for (int i = 0; i < _skill.skBase.BuffData.Count; i++)
			{
				RawAddBuffCommand.CreateAndExcute(battleUnitActEndEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(i));
			}
			RawTriggerCommand.CreateAndExcute(battleUnitActEndEvtParam.PerformData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, null, finishOnTrigger: false);
		}
	}

	private bool checkGrid(List<GridVector> gridVectors)
	{
		for (int i = 0; i < gridVectors.Count; i++)
		{
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(gridVectors.get_Item(i));
			if (byPos != null && byPos.data.isBlockDirectShot)
			{
				return true;
			}
		}
		return false;
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == _unit.model.dynamicId && _unit.BuffContainer.CheckHadBuff(_statusId))
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			previewUnit.DamageChangePercent += _percent;
		}
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
		_cdCtrl.AfterSkillTrigger();
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
		_cdCtrl.SetSkillReady();
	}

	public SkillCDCtrl GetCDCtrl()
	{
		return _cdCtrl;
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
		_skillEventListener.RawRemoveListener(performData, 15);
		_skillEventListener.RawRemoveListener(performData, 43);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
