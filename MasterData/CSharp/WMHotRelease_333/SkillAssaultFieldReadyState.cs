using System.Collections.Generic;
using UnityEngine;

public class SkillAssaultFieldReadyState : SkillAssaultGridReadyState
{
	private GridVector _moveToPos;

	private GridVector _desPos;

	protected override void ReadyAttack()
	{
		_targets.Clear();
		_gridTarget.Clear();
		List<BaseUnitCtrl> skillTargets = SkillTargetsHelper.GetSkillTargets(_unit.model, _skill.skBase, _unit.model.pos);
		if (skillTargets.Count == 0)
		{
			return;
		}
		_moveToPos = null;
		_desPos = null;
		int num = 0;
		for (int num2 = _skillRange.Count - 1; num2 >= 0; num2--)
		{
			MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(_skillRange.get_Item(num2));
			if (_moveToPos == null)
			{
				if ((_currentDir == IndicatorDir.Top || _currentDir == IndicatorDir.Bottom) && _skillRange.get_Item(num2).x == _unit.model.pos.x)
				{
					GridVector gridVector = new GridVector(_skillRange.get_Item(num2));
					if (_currentDir == IndicatorDir.Top && MapCtrl.inst.gridCtrl.GetByPos(new GridVector(gridVector.x, gridVector.y + 1)) != null)
					{
						gridVector.y++;
					}
					if (_currentDir == IndicatorDir.Bottom && MapCtrl.inst.gridCtrl.GetByPos(new GridVector(gridVector.x, gridVector.y - 1)) != null)
					{
						gridVector.y--;
					}
					_moveToPos = gridVector;
				}
				if ((_currentDir == IndicatorDir.Left || _currentDir == IndicatorDir.Right) && _skillRange.get_Item(num2).y == _unit.model.pos.y)
				{
					GridVector gridVector = new GridVector(_skillRange.get_Item(num2));
					if (_currentDir == IndicatorDir.Left && MapCtrl.inst.gridCtrl.GetByPos(new GridVector(gridVector.x - 1, gridVector.y)) != null)
					{
						gridVector.x--;
					}
					if (_currentDir == IndicatorDir.Right && MapCtrl.inst.gridCtrl.GetByPos(new GridVector(gridVector.x + 1, gridVector.y)) != null)
					{
						gridVector.x++;
					}
					_moveToPos = gridVector;
				}
			}
			if (!(_desPos == null) || !byPos.data.IsCannotStay(_unit.model))
			{
				if (!byPos.hasUnit)
				{
					if (_desPos == null)
					{
						if ((_currentDir == IndicatorDir.Top || _currentDir == IndicatorDir.Bottom) && _skillRange.get_Item(num2).x == _unit.model.pos.x)
						{
							_desPos = _skillRange.get_Item(num2);
						}
						if ((_currentDir == IndicatorDir.Left || _currentDir == IndicatorDir.Right) && _skillRange.get_Item(num2).y == _unit.model.pos.y)
						{
							_desPos = _skillRange.get_Item(num2);
						}
					}
				}
				else
				{
					num++;
					BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(byPos.curUnit.dynamicId);
					for (int i = 0; i < skillTargets.Count; i++)
					{
						if (!_targets.Contains(skillTargets.get_Item(i)) && skillTargets.get_Item(i).model.dynamicId == unitCtrl.model.dynamicId)
						{
							_targets.Add(unitCtrl);
						}
					}
				}
			}
		}
		if (!(_desPos != null) || _targets.Count <= 0)
		{
			return;
		}
		(_unit.skillCtrl.GetActiveSkill(_skill.ID) as AssaultSkillCtrl).SetMoveToPos(_moveToPos);
		(_unit.skillCtrl.GetActiveSkill(_skill.ID) as AssaultSkillCtrl).SetDesPos(_desPos);
		_performData = ReadyCharacterMoveComponent.PrepareMove(_unit, _unit.model.pos, setActed: false);
		if (_unit.model.IsDead || (int)_unit.model.Hp <= 0)
		{
			if (HotApp.inst.IsEditor)
			{
				Debug.LogError("移动期间可能会被警戒击败");
			}
		}
		else if (_performData == null)
		{
			_performData = ReadyIssueComponent.PrepareIssue(_unit, _targets, _skill, null, null);
		}
		else
		{
			ReadyIssueComponent.PrepareIssue(_performData, _unit, _targets, _skill, null, null);
		}
	}

	protected override void ConfirmIssue()
	{
		if (_targets.Count == 0)
		{
			AlertManager.ShowMini(WMClientLanguage.GetString("Key865"));
		}
		else if (_desPos == null)
		{
			AlertManager.ShowMini(WMClientLanguage.GetString("Key866"));
		}
		else
		{
			ToIssuePerform();
		}
	}
}
