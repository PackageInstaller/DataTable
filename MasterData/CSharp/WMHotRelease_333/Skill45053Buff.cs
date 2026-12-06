using System.Collections.Generic;

public class Skill45053Buff : Skill45054Buff
{
	private int _statusId = 220;

	protected override void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (_triggeredFlag.GetFlag() || battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId == _dynamicId || !battleUnitActEndAddBuff.ProcessAttacker.model.IsEnemyForce(_unit.model))
		{
			return;
		}
		if (battleUnitActEndAddBuff.Type == PerformProcessType.Attack)
		{
			AttackCheckParam attackCheckParam = battleUnitActEndAddBuff.CheckParm as AttackCheckParam;
			if (attackCheckParam.Target.model.dynamicId != _dynamicId)
			{
				return;
			}
		}
		else
		{
			if (battleUnitActEndAddBuff.Type != PerformProcessType.Skill)
			{
				return;
			}
			SkillCheckParam skillCheckParam = battleUnitActEndAddBuff.CheckParm as SkillCheckParam;
			if (skillCheckParam.SkillTargets == null || skillCheckParam.SkillTargets.Count == 0 || !skillCheckParam.SkillTargets.Contains(_unit))
			{
				return;
			}
		}
		_triggeredFlag.RawSetFlag(battleUnitActEndAddBuff.PerformData, value: true);
		RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, battleUnitActEndAddBuff.ProcessAttacker, _skill.skBase.BuffData.get_Item(0));
		BaseSkillStatus status = _unit.BuffContainer.GetStatus(_statusId);
		if (status == null)
		{
			return;
		}
		List<MapGridItemCtrl> list = _searchComponent.OnSearchGrid(battleUnitActEndAddBuff.ProcessAttacker.model.pos);
		for (int i = 0; i < list.Count; i++)
		{
			if (!list.get_Item(i).hasUnit && list.get_Item(i).data.isAttackRange && list.get_Item(i).data.HasEffect(GridEffect.DX01))
			{
				_tempGrid.Add(list.get_Item(i));
			}
		}
		if (_tempGrid.Count > 0)
		{
			RawReduceBuffLayerCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, _statusId, 1);
			SummonUnit(battleUnitActEndAddBuff.PerformData);
		}
	}
}
