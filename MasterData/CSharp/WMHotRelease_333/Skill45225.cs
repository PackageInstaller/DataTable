using System.Collections.Generic;
using UnityEngine;

public class Skill45225 : PassiveSkillCtrl
{
	private int _percent;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_percent = int.Parse(_skill.skBase.SkillParameter[0]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 85);
	}

	private void OnAfterActedAddBuff(int eventId, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker == null || battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId != _dynamicId)
		{
			return;
		}
		int num = Mathf.FloorToInt((float)((int)battleUnitActEndAddBuff.ProcessAttacker.model.MaxHp * _percent) * 0.01f);
		if ((int)battleUnitActEndAddBuff.ProcessAttacker.model.Hp > num)
		{
			List<BaseUnitCtrl> allAliveEnemy = UnitManager.Inst.GetAllAliveEnemy(battleUnitActEndAddBuff.ProcessAttacker.model.unitForce);
			for (int i = 0; i < allAliveEnemy.Count; i++)
			{
				RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, allAliveEnemy.get_Item(i), _skill.skBase.BuffData.get_Item(0));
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
		_skillEventListener.RawRemoveListener(performData, 85);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
