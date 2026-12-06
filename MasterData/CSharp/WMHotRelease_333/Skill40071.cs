using System.Collections.Generic;

public class Skill40071 : PassiveSkillCtrl
{
	private int _addPercent;

	private int _statusID;

	private int _skillID;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_addPercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_statusID = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillID = int.Parse(_skill.skBase.SkillParameter[2]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(103, OnCheckAddAttack, this);
		_skillEventListener.AddEventInfo(50, OnAfterPerformCheck, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 103);
		_skillEventListener.RawAddListener(performData, 50);
	}

	private void OnAfterPerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.Type == PerformProcessType.Skill && performCheckParam.ProcessAttacker.model.dynamicId == _unit.model.dynamicId && performCheckParam.CheckParm is SkillCheckParam skillCheckParam && skillCheckParam.Attacker.model.dynamicId == _unit.model.dynamicId && skillCheckParam.SkillInfo.ID == _skillID && _unit.BuffContainer.CheckHadBuff(_statusID))
		{
			RawAddBuffCommand.CreateAndExcute(performCheckParam.PerformData, _unit, MapGridLayout.inst.GetByPos(_unit.model.pos), _skill.skBase.BuffData.get_Item(0));
		}
	}

	private void OnCheckAddAttack(int id, IParam param)
	{
		CheckAddAttackParam checkAddAttackParam = param as CheckAddAttackParam;
		if (checkAddAttackParam.Attacker.model.dynamicId != _dynamicId || !DamageHelper.CheckIsActiveDamage(checkAddAttackParam.DamageType) || checkAddAttackParam.Attacker.model.pos.ManhattanDistanceTo(checkAddAttackParam.Target.model.pos) != 1)
		{
			return;
		}
		IReadOnlyList<BattlePerformData> performList = checkAddAttackParam.PerformData.GetPerformList();
		PlayTimeLineData playTimeLineData = null;
		for (int num = performList.Count - 1; num >= 0; num--)
		{
			if (performList.get_Item(num).DataType == PerformDataType.Timeline)
			{
				playTimeLineData = performList.get_Item(num) as PlayTimeLineData;
				break;
			}
		}
		if (playTimeLineData == null)
		{
			return;
		}
		PreviewUnit previewUnit = checkAddAttackParam.PerformData.TryAddPreviewUnit(_unit);
		previewUnit.RefreshAttribute(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _addPercent);
		DamageCheck.GetSkillDamageData(checkAddAttackParam.PerformData, _unit, checkAddAttackParam.Target, 1, isAoe: false, _skill.ID, "damage", needCheckAddAttack: false, GridVector.INVALID);
		if (playTimeLineData.PhaseList.Count == 0)
		{
			if (checkAddAttackParam.DamageType == DamageType.SkillDamage)
			{
				playTimeLineData.AddPhase("Phase_ready");
			}
			playTimeLineData.AddPhase("Phase_1");
			playTimeLineData.AddPhase("Phase_add");
			playTimeLineData.AddPhase("Phase_end");
		}
		else
		{
			int num2 = playTimeLineData.IndexOfPhase("Phase_end");
			if (num2 >= 0)
			{
				playTimeLineData.InsertPhase(num2, "Phase_add");
			}
			else
			{
				playTimeLineData.AddPhase("Phase_add");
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
		_skillEventListener.RawRemoveListener(performData, 103);
		_skillEventListener.RawRemoveListener(performData, 50);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
