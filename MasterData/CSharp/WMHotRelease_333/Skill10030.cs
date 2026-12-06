using System.Collections.Generic;

public class Skill10030 : ActiveSkillCtrl
{
	private int _addForcePercent = 10;

	private SkillFlag _needAddForcePercentFlag;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_addForcePercent = int.Parse(SkillInfo.skBase.SkillParameter[0]);
		BattleEventSystem.Inst.AddEventListener(43, OnBeforeDamage, this);
		BattleEventSystem.Inst.AddEventListener(50, OnAfterPerformCheck, this);
		_needAddForcePercentFlag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		_needAddForcePercentFlag.SetFlag(flag: false);
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
		StatusData buff = SkillInfo.skBase.BuffData.get_Item(0);
		AddBuffCommand(data, _unit, _unit, buff);
	}

	public void OnBeforeDamage(int id, IParam param)
	{
		if (!_needAddForcePercentFlag.GetFlag())
		{
			return;
		}
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == _unit.model.dynamicId && DamageHelper.CheckIsActiveDamage(beforeDamageParam.Type))
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			previewUnit.DamageChangePercent += _addForcePercent;
			_needAddForcePercentFlag.RawSetFlag(beforeDamageParam.PerformData, value: false);
			if (SkillInfo.Lv == 4)
			{
				previewUnit.DamageAppendBuff.Add(SkillInfo.skBase.BuffData.get_Item(1));
			}
		}
	}

	public void OnAfterPerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.ProcessAttacker.model.dynamicId == _unit.model.dynamicId && performCheckParam.Type == PerformProcessType.Skill)
		{
			SkillCheckParam skillCheckParam = performCheckParam.CheckParm as SkillCheckParam;
			if (skillCheckParam.SkillInfo.ID == 10030)
			{
				_needAddForcePercentFlag.RawSetFlag(performCheckParam.PerformData, value: true);
			}
		}
	}

	public override void Clear()
	{
		base.Clear();
		BattleEventSystem.Inst.RemoveEventListener(43, OnBeforeDamage, this);
		BattleEventSystem.Inst.RemoveEventListener(50, OnAfterPerformCheck, this);
		_needAddForcePercentFlag.Clear();
	}
}
