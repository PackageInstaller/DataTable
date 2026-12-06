using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class UnitSignCtrl
{
	private List<BaseUnitCtrl> _cannotBeAttackedUnits = new List<BaseUnitCtrl>();

	private List<BaseUnitCtrl> _canBeAttackedUnits = new List<BaseUnitCtrl>();

	private List<BaseUnitCtrl> _canBeAttackedRightNowUnits = new List<BaseUnitCtrl>();

	private List<BaseUnitCtrl> _canBeSkillSelectedUnits = new List<BaseUnitCtrl>();

	private List<BaseUnitCtrl> _canBeSkillSelectedUnitsCopy = new List<BaseUnitCtrl>();

	public static UnitSignCtrl inst
	{
		[CompilerGenerated]
		get
		{
			return BaseBattleScene.inst.unitSignCtrl;
		}
	}

	public List<BaseUnitCtrl> canBeSkillSelectedUnits
	{
		[CompilerGenerated]
		get
		{
			return _canBeSkillSelectedUnits;
		}
	}

	public bool CanbeAttackRightNow(BaseUnitCtrl target)
	{
		return _canBeAttackedRightNowUnits.Contains(target);
	}

	public void AddCannotBeAttackedUnit(BaseUnitCtrl unit)
	{
		_cannotBeAttackedUnits.Add(unit);
	}

	public void ResetCannotBeAttackedState()
	{
		while (_cannotBeAttackedUnits.Count > 0)
		{
			_cannotBeAttackedUnits.get_Item(0).ResetCannotBeAttackedSign();
			_cannotBeAttackedUnits.RemoveAt(0);
		}
	}

	public void AddCanBeAttackedUnit(BaseUnitCtrl unit)
	{
		if (!_canBeAttackedUnits.Contains(unit))
		{
			_canBeAttackedUnits.Add(unit);
			if (unit.model.isSupBigUnit)
			{
				unit.view.ShowWeaknessEff();
			}
		}
	}

	public void ResetCanBeAttakedState()
	{
		while (_canBeAttackedUnits.Count > 0)
		{
			_canBeAttackedUnits.get_Item(0).ResetAllBeAttackedSign();
			_canBeAttackedUnits.RemoveAt(0);
		}
	}

	public void ResetCanBeAttakedRightNowState()
	{
		while (_canBeAttackedRightNowUnits.Count > 0)
		{
			BaseUnitCtrl baseUnitCtrl = _canBeAttackedRightNowUnits.get_Item(0);
			_canBeAttackedRightNowUnits.RemoveAt(0);
			baseUnitCtrl.ResetCanbeAttackedRightNowSign();
			baseUnitCtrl.SetAttackSelectState(select: false, null, attackBack: false, GridVector.ZERO);
		}
	}

	public void AddCanBeSkillSelectedUnit(BaseUnitCtrl unit)
	{
		_canBeSkillSelectedUnits.Add(unit);
	}

	public void ResetCanBeSkillSelectedUnit()
	{
		while (_canBeSkillSelectedUnits.Count > 0)
		{
			_canBeSkillSelectedUnits.get_Item(0).ResetCanbeSkillSelected();
			_canBeSkillSelectedUnits.RemoveAt(0);
		}
	}

	public void AddCanBeSkillSelectedUnitCopy(BaseUnitCtrl unit)
	{
		_canBeSkillSelectedUnitsCopy.Add(unit);
	}

	public void ResetCanBeSkillSelectedUnitCopy()
	{
		while (_canBeSkillSelectedUnitsCopy.Count > 0)
		{
			_canBeSkillSelectedUnitsCopy.get_Item(0).ResetCanBeSkillSelectedCopy();
			_canBeSkillSelectedUnitsCopy.RemoveAt(0);
		}
	}

	public void SetCanBeAttackUnitsHPBarState(bool show)
	{
		for (int i = 0; i < _canBeAttackedUnits.Count; i++)
		{
			_canBeAttackedUnits.get_Item(i).view.SetBottomBarState(show);
		}
	}

	public void SetCanBeSkillSelectedUnitsHPBarState(bool show)
	{
		for (int i = 0; i < canBeSkillSelectedUnits.Count; i++)
		{
			canBeSkillSelectedUnits.get_Item(i).view.SetBottomBarState(show);
		}
	}

	public void AddCanBeAttackedUnitRightNow(BaseUnitCtrl unit)
	{
		_canBeAttackedRightNowUnits.Add(unit);
	}
}
