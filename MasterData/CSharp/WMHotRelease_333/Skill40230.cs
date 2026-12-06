using UnityEngine;

public class Skill40230 : PassiveSkillCtrl
{
	private int _checkPercent = 15;

	private int _forcePercent = 100;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_checkPercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_forcePercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(50, OnAfterPerformCheck, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 50);
	}

	private void OnAfterPerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.ProcessAttacker.model.dynamicId != _dynamicId || (performCheckParam.Type != PerformProcessType.Attack && performCheckParam.Type != PerformProcessType.Skill))
		{
			return;
		}
		BaseUnitCtrl baseUnitCtrl;
		if (performCheckParam.Type == PerformProcessType.Skill)
		{
			SkillCheckParam skillCheckParam = performCheckParam.CheckParm as SkillCheckParam;
			if (skillCheckParam.SkillInfo.ID != 10161)
			{
				return;
			}
			baseUnitCtrl = skillCheckParam.SkillTargets.get_Item(0);
		}
		else
		{
			AttackCheckParam attackCheckParam = performCheckParam.CheckParm as AttackCheckParam;
			baseUnitCtrl = attackCheckParam.Target;
		}
		if (baseUnitCtrl.model.IsDead || (int)baseUnitCtrl.model.Hp <= 0)
		{
			return;
		}
		PreviewUnit previewUnit = performCheckParam.PerformData.PreviewUnits.get_Item(_dynamicId);
		if (!DamageHelper.IsDodge(previewUnit) && !previewUnit.IsImmune)
		{
			int num = Mathf.FloorToInt((float)(((int)baseUnitCtrl.model.MaxArmor + (int)baseUnitCtrl.model.MaxHp) * _checkPercent) * 0.01f);
			if ((int)baseUnitCtrl.model.Armor + (int)baseUnitCtrl.model.Hp < num)
			{
				RawAttackCommand.CreateAndExcute(performCheckParam.PerformData, _unit, baseUnitCtrl, _forcePercent, DamageType.AttackDamage, string.Empty, needCheckTargetDead: true);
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
		_skillEventListener.RawRemoveListener(performData, 50);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
