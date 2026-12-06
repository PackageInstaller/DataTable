using UnityEngine;

public class Skill40022Buff : PassiveSkillCtrl
{
	private int _reducePercent;

	private int _addPercent;

	private int _cuPercent;

	private int _hpCheckPercent = 50;

	private AttributeType[] attributes = new AttributeType[2]
	{
		AttributeType.WeaponForce,
		AttributeType.Defense
	};

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_reducePercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_addPercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_hpCheckPercent = int.Parse(_skill.skBase.SkillParameter[2]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(1, OnUnitHPAndArmorChange, this);
		_skillEventListener.AddEventInfo(46, OnFirstStrikeCheck, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 1);
		_skillEventListener.RawAddListener(performData, 46);
	}

	private void OnUnitHPAndArmorChange(int id, IParam param)
	{
		UnitHpAndArmorChangeEvtParam unitHpAndArmorChangeEvtParam = param as UnitHpAndArmorChangeEvtParam;
		if (unitHpAndArmorChangeEvtParam.DynamicId == _dynamicId && unitHpAndArmorChangeEvtParam.NewHp != unitHpAndArmorChangeEvtParam.OldHp)
		{
			int num = Mathf.FloorToInt((1f - (float)(int)_unit.model.Hp * 1f / (float)(int)_unit.model.MaxHp) * 100f / (float)_reducePercent * 1f);
			int num2 = num * _addPercent;
			if (num2 != _cuPercent)
			{
				RevertAttributeChange(unitHpAndArmorChangeEvtParam.PerformData);
				ChangeAttribute(unitHpAndArmorChangeEvtParam.PerformData, num2);
			}
		}
	}

	private void RevertAttributeChange(PerformData performData)
	{
		if (_cuPercent != 0)
		{
			int cuPercent = _cuPercent;
			for (int i = 0; i < attributes.Length; i++)
			{
				int changeValue = Mathf.RoundToInt((float)_unit.model.GetOrigin(attributes[i]) * 0.01f * (float)cuPercent);
				RawRevertAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, _unit, attributes[i], changeValue);
			}
		}
	}

	private void ChangeAttribute(PerformData performData, int percent)
	{
		if (percent > 0)
		{
			for (int i = 0; i < attributes.Length; i++)
			{
				int changeValue = Mathf.RoundToInt((float)_unit.model.GetOrigin(attributes[i]) * 0.01f * (float)percent);
				RawChangeAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, _unit, attributes[i], changeValue);
			}
		}
		TriggerParam battleData = BattleDataPool.Inst.GetBattleData<TriggerParam>();
		battleData.IntValue = percent;
		RawTriggerCommand.CreateAndExcute(performData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, battleData, finishOnTrigger: false);
	}

	private void OnFirstStrikeCheck(int id, IParam param)
	{
		FirstStrikeCheckParam firstStrikeCheckParam = param as FirstStrikeCheckParam;
		if (firstStrikeCheckParam.Target.model.dynamicId == _unit.model.dynamicId)
		{
			int num = Mathf.RoundToInt((float)(int)_unit.model.MaxHp * 0.01f * (float)_hpCheckPercent);
			if ((int)_unit.model.Hp < num && WeaponSelectAndAttackHelper.CheckTargetIsValid(_unit, firstStrikeCheckParam.Attacker, firstStrikeCheckParam.Attacker.model.pos, attackBack: true))
			{
				firstStrikeCheckParam.PerformData.IsFirstStrike = true;
			}
		}
	}

	public override void ExcuteTrigger(int index, TriggerParam param)
	{
		_cuPercent = param.IntValue;
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 1);
		_skillEventListener.RawRemoveListener(performData, 46);
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		RevertAttributeChange(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		int num = Mathf.FloorToInt((1f - (float)(int)_unit.model.Hp * 1f / (float)(int)_unit.model.MaxHp) * 100f / (float)_reducePercent * 1f);
		int percent = num * _addPercent;
		ChangeAttribute(performData, percent);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
