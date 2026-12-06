using UnityEngine;

public class ExchangeUnitPosData : BattlePerformData
{
	private BaseUnitCtrl _originUnit;

	private BaseUnitCtrl _replaceUnit;

	private GridVector _originUnitOldPos;

	private GridVector _replaceUnitOldPos;

	private bool _changePosOnPerform;

	public ExchangeUnitPosData()
	{
		HadDuration = true;
	}

	public void Init(BaseUnitCtrl originUnit, BaseUnitCtrl replaceUnit, bool changePosOnPerform = false)
	{
		_originUnit = originUnit;
		_replaceUnit = replaceUnit;
		_originUnitOldPos = originUnit.model.pos;
		_replaceUnitOldPos = replaceUnit.model.pos;
		_changePosOnPerform = changePosOnPerform;
	}

	public override void OnPerform()
	{
		if (_changePosOnPerform)
		{
			GridVector pos = _originUnit.model.pos;
			GridVector pos2 = _replaceUnit.model.pos;
			GridVector pos3 = _replaceUnit.model.pos;
			GridVector pos4 = _originUnit.model.pos;
			BaseUnitCtrl originUnit = _originUnit;
			BaseUnitCtrl replaceUnit = _replaceUnit;
			_replaceUnit.model.UpdatePosition(GridVector.INVALID);
			_originUnit.model.UpdatePosition(GridVector.INVALID);
			if (originUnit.model.IsDead || replaceUnit.model.IsDead)
			{
				ChangeUnitPos(originUnit, pos, pos3, 1f);
				ChangeUnitPos(replaceUnit, pos2, pos4, 1f);
				HadDuration = false;
			}
			else
			{
				ChangeUnitPos(originUnit, pos, pos3);
				ChangeUnitPos(replaceUnit, pos2, pos4);
				HadDuration = false;
			}
		}
		else
		{
			HadDuration = false;
		}
	}

	public override void Undo()
	{
		_originUnit.model.UpdatePosition(GridVector.INVALID);
		_replaceUnit.model.UpdatePosition(GridVector.INVALID);
		_originUnit.model.UpdatePosition(_originUnitOldPos);
		Vector3 position = MapCtrl.ToWorldPosWithHeight(_originUnitOldPos);
		_originUnit.transform.position = position;
		_replaceUnit.model.UpdatePosition(_replaceUnitOldPos);
		position = MapCtrl.ToWorldPosWithHeight(_replaceUnitOldPos);
		_replaceUnit.transform.position = position;
	}

	private void ChangeUnitPos(BaseUnitCtrl unit, GridVector oldPos, GridVector newPos, float delay = 0f)
	{
		MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(oldPos);
		byPos.CreateEffect("VFX_warp01", 1f);
		if (unit.model.IsDead || (int)unit.model.Hp <= 0)
		{
			return;
		}
		unit.model.UpdatePosition(newPos);
		unit.model.UpdateOriginPosition();
		Vector3 pos = MapCtrl.ToWorldPosWithHeight(newPos);
		if (delay > 0f)
		{
			WMTimer.Delay(delay, () =>
			{
				unit.transform.position = pos;
			});
		}
		else
		{
			unit.transform.position = pos;
		}
	}

	public override void Clear()
	{
		base.Clear();
		_originUnit = null;
		_replaceUnit = null;
		_originUnitOldPos = null;
		_replaceUnitOldPos = null;
		_changePosOnPerform = false;
		HadDuration = true;
	}
}
