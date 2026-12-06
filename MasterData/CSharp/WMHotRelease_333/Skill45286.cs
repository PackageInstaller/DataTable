using System.Collections.Generic;
using UnityEngine;

public class Skill45286 : PassiveSkillCtrl
{
	private int _forbidStatusId = 504;

	private List<int> _targetCardIdList = new List<int>();

	private int _repairHpPercent = 10;

	private int _subDamagePercent = 50;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
		_skillEventListener.AddEventInfo(119, OnBeforeDeadUnitDestroy, this);
		_forbidStatusId = int.Parse(_skill.skBase.SkillParameter[0]);
		List<string> list = new List<string>(_skill.skBase.SkillParameter[1].Split(','));
		foreach (string item in list)
		{
			_targetCardIdList.Add(int.Parse(item));
		}
		_repairHpPercent = int.Parse(_skill.skBase.SkillParameter[2]);
		_subDamagePercent = int.Parse(_skill.skBase.SkillParameter[3]);
		_unit.BuffContainer.AddPassiveTag(BuffTag.PreventControlTag);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 43);
		_skillEventListener.RawAddListener(performData, 119);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.Target.model.dynamicId == _dynamicId && beforeDamageParam.AttackerId != -1)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(beforeDamageParam.AttackerId);
			if (!(unitCtrl == null) && unitCtrl.model.ArmyTypes.Contains(ArmyType.Air))
			{
				PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
				previewUnit.DamageChangePercent -= _subDamagePercent;
			}
		}
	}

	private void OnBeforeDeadUnitDestroy(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		if (battleUnitDeadEvtParam.victimDynamicId != _dynamicId || _unit.BuffContainer.CheckHadBuff(_forbidStatusId) || battleUnitDeadEvtParam.PerformData == null)
		{
			return;
		}
		foreach (int targetCardId in _targetCardIdList)
		{
			BaseUnitCtrl unitCtrlByCardId = UnitManager.Inst.GetUnitCtrlByCardId(targetCardId);
			if (!(unitCtrlByCardId == null))
			{
				int a = Mathf.FloorToInt((float)((int)unitCtrlByCardId.model.MaxHp * _repairHpPercent) * 0.01f);
				int value = Mathf.Min(a, (int)unitCtrlByCardId.model.MaxHp - (int)unitCtrlByCardId.model.Hp);
				RawPassiveRepairCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, _unit, unitCtrlByCardId, value, onlyArmor: false);
			}
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		_unit.BuffContainer.RemovePassiveTag(BuffTag.PreventControlTag);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		_unit.BuffContainer.AddPassiveTag(BuffTag.PreventControlTag);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 43);
		_skillEventListener.RawRemoveListener(performData, 119);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
