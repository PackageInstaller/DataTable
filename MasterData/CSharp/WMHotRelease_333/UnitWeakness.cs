using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class UnitWeakness
{
	private BaseUnitModel _model;

	private int _dynamicId;

	private List<GridVector> _weaknessOffset;

	private List<List<GridVector>> _weaknessPoints;

	private int _weaknessIndex;

	private float _losePercent = 0.1f;

	public List<GridVector> curWeaknessOffset
	{
		[CompilerGenerated]
		get
		{
			return _weaknessOffset;
		}
	}

	public UnitWeakness(BaseUnitModel model, List<List<GridVector>> weaknessPoints)
	{
		_model = model;
		_dynamicId = model.dynamicId;
		_weaknessPoints = weaknessPoints;
		if (_model.isSupBigUnit)
		{
			BattleEventSystem.Inst.AddEventListener(1, OnUnitHPAndArmorChange, this);
		}
	}

	public void RefreshWeaknessPoints()
	{
		if (_weaknessPoints == null)
		{
			_weaknessOffset = null;
		}
		else if (_weaknessIndex < _weaknessPoints.Count)
		{
			_weaknessOffset = _weaknessPoints.get_Item(_weaknessIndex++);
		}
	}

	public bool IsWeaknessPoint(GridVector pos)
	{
		if (pos == null)
		{
			return false;
		}
		if (_weaknessOffset == null)
		{
			return true;
		}
		bool flag = _model.faceTo == FaceTo.Right;
		for (int i = 0; i < _weaknessOffset.Count; i++)
		{
			GridVector gridVector = _weaknessOffset.get_Item(i);
			if (flag)
			{
				if (pos.x == gridVector.x * -1 + _model.pos.x && pos.y == gridVector.y + _model.pos.y)
				{
					return true;
				}
			}
			else if (pos.x == gridVector.x + _model.pos.x && pos.y == gridVector.y + _model.pos.y)
			{
				return true;
			}
		}
		return false;
	}

	private void OnUnitHPAndArmorChange(int eventId, IParam param)
	{
		UnitHpAndArmorChangeEvtParam unitHpAndArmorChangeEvtParam = param as UnitHpAndArmorChangeEvtParam;
		if (unitHpAndArmorChangeEvtParam.DynamicId == _dynamicId)
		{
			float num = (float)(int)_model.MaxHp * (1f - _losePercent);
			if ((float)unitHpAndArmorChangeEvtParam.OldHp > num && (float)unitHpAndArmorChangeEvtParam.NewHp <= num)
			{
				WeaknessRefreshData battleData = BattleDataPool.Inst.GetBattleData<WeaknessRefreshData>();
				battleData.Init(_model);
				battleData.PreExcute();
				unitHpAndArmorChangeEvtParam.PerformData.AppendPerform(battleData);
			}
		}
	}

	public void DestorySelf()
	{
		if (_model.isSupBigUnit)
		{
			BattleEventSystem.Inst.RemoveEventListener(1, OnUnitHPAndArmorChange, this);
		}
	}
}
