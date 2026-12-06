using System.Collections.Generic;
using UnityEngine;

public class Skill45036 : PassiveSkillCtrl
{
	private int _range1;

	private int _range2;

	private int _addPercent;

	private AttributeType[] _attrTypes = new AttributeType[2]
	{
		AttributeType.Destroy,
		AttributeType.FireCtrl
	};

	private SkillFlag _hasAddAttrFlag;

	private List<int> _changeValueList = new List<int>();

	private BuffHalo _buffHalo;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_range1 = int.Parse(_skill.skBase.SkillParameter[0]);
		_addPercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_range2 = int.Parse(_skill.skBase.SkillParameter[2]);
		for (int i = 0; i < _attrTypes.Length; i++)
		{
			int item = Mathf.FloorToInt((float)(_unit.model.GetOrigin(_attrTypes[i]) * _addPercent) * 0.01f);
			_changeValueList.Add(item);
		}
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
		_buffHalo = SkillComponentManager.Inst.GetComponent<BuffHalo>();
		_buffHalo.Init(unit, CheckEnterUnit, Enter, Leave);
		_hasAddAttrFlag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		_hasAddAttrFlag.SetFlag(flag: false);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 85);
		_buffHalo.Excute(performData);
	}

	private bool CheckEnterUnit(BaseUnitCtrl target, GridVector targetPos)
	{
		return _unit.model.pos.ManhattanDistanceTo(targetPos) <= _range1 && BlockDefine.IsSandpile(target.model.cardId);
	}

	private void Enter(PerformData performData, BaseUnitCtrl target)
	{
		if (!_hasAddAttrFlag.GetFlag())
		{
			for (int i = 0; i < _attrTypes.Length; i++)
			{
				RawChangeAttributeCommand.CreateAndExcute(performData, _dynamicId, _unit, _attrTypes[i], _changeValueList.get_Item(i));
			}
			_hasAddAttrFlag.RawSetFlag(performData, value: true);
		}
	}

	private void Leave(PerformData performData, BaseUnitCtrl target)
	{
		if (_buffHalo.GetUnitCountInHalo() <= 0 && _hasAddAttrFlag.GetFlag())
		{
			for (int i = 0; i < _attrTypes.Length; i++)
			{
				RawChangeAttributeCommand.CreateAndExcute(performData, _dynamicId, _unit, _attrTypes[i], -_changeValueList.get_Item(i));
			}
			_hasAddAttrFlag.RawSetFlag(performData, value: false);
		}
	}

	private bool IsSandPileAround()
	{
		List<GridVector> rangeGrids = GridVectorHelper.GetRangeGrids(_range2, _unit.model.pos);
		for (int i = 0; i < rangeGrids.Count; i++)
		{
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(rangeGrids.get_Item(i));
			if (byPos != null && byPos.hasUnit && !byPos.curUnit.IsDead && BlockDefine.IsSandpile(byPos.curUnit.cardId))
			{
				return true;
			}
		}
		return false;
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId == _dynamicId && IsSandPileAround())
		{
			RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		_buffHalo.Disable(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		_buffHalo.Excute(performData);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 85);
		_buffHalo.Disable(performData);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_buffHalo.Clear();
		_changeValueList.Clear();
		_hasAddAttrFlag.Clear();
	}
}
