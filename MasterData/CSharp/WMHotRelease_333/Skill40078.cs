using System.Collections.Generic;
using UnityEngine;

public class Skill40078 : PassiveSkillCtrl
{
	private int _range = 2;

	private int _count = 1;

	private int _percent = 75;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_range = int.Parse(_skill.skBase.SkillParameter[0]);
		_count = int.Parse(_skill.skBase.SkillParameter[1]);
		_percent = int.Parse(_skill.skBase.SkillParameter[2]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(15, OnUnitActEnd, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 15);
	}

	private void OnUnitActEnd(int id, IParam param)
	{
		BattleUnitActEndEvtParam battleUnitActEndEvtParam = param as BattleUnitActEndEvtParam;
		if (battleUnitActEndEvtParam.dynamicId == _unit.model.dynamicId)
		{
			SetRepairData(battleUnitActEndEvtParam.PerformData);
		}
	}

	private void SetRepairData(PerformData performData)
	{
		List<BaseUnitCtrl> allAliveUnitByType = UnitManager.Inst.GetAllAliveUnitByType(_unit.model.unitForce, exceptBlock: true);
		if (allAliveUnitByType.Count == 0)
		{
			return;
		}
		BaseUnitCtrl baseUnitCtrl = null;
		for (int i = 0; i < allAliveUnitByType.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl2 = allAliveUnitByType.get_Item(i);
			if (baseUnitCtrl2.model.dynamicId != _unit.model.dynamicId && !baseUnitCtrl2.model.IsSummoned && baseUnitCtrl2.model.ArmyTypes.Contains(ArmyType.Land) && ((int)baseUnitCtrl2.model.Hp != (int)baseUnitCtrl2.model.MaxHp || (int)baseUnitCtrl2.model.Armor != (int)baseUnitCtrl2.model.MaxArmor) && baseUnitCtrl2.model.pos.ManhattanDistanceTo(_unit.model.pos) <= _range)
			{
				if (baseUnitCtrl == null)
				{
					baseUnitCtrl = baseUnitCtrl2;
				}
				else if ((float)(int)baseUnitCtrl.model.Hp / (float)(int)baseUnitCtrl.model.MaxHp > (float)(int)baseUnitCtrl2.model.Hp / (float)(int)baseUnitCtrl2.model.MaxHp)
				{
					baseUnitCtrl = baseUnitCtrl2;
				}
			}
		}
		if (!(baseUnitCtrl == null))
		{
			int value = Mathf.FloorToInt((float)(int)_unit.model.MaxHp * 0.01f * (float)_percent);
			RawPassiveRepairCommand.CreateAndExcute(performData, _unit, baseUnitCtrl, value, onlyArmor: false);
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
		_skillEventListener.RawRemoveListener(performData, 15);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
