using System.Collections.Generic;
using UnityEngine;

public class Skill45035Buff : PassiveSkillCtrl
{
	private int _range;

	private int _addPercent;

	private AttributeType[] _attrTypes = new AttributeType[2]
	{
		AttributeType.Destroy,
		AttributeType.FireCtrl
	};

	private SkillFlag _hasAddAttrFlag;

	private List<int> _changeValueList = new List<int>();

	private BuffHalo _buffHalo;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_range = int.Parse(_skill.skBase.SkillParameter[0]);
		_addPercent = int.Parse(_skill.skBase.SkillParameter[1]);
		for (int i = 0; i < _attrTypes.Length; i++)
		{
			int item = Mathf.FloorToInt((float)(_unit.model.GetOrigin(_attrTypes[i]) * _addPercent) * 0.01f);
			_changeValueList.Add(item);
		}
		_buffHalo = SkillComponentManager.Inst.GetComponent<BuffHalo>();
		_buffHalo.Init(unit, CheckEnterUnit, Enter, Leave);
		_hasAddAttrFlag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		_hasAddAttrFlag.SetFlag(flag: false);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_buffHalo.Excute(performData);
	}

	private bool CheckEnterUnit(BaseUnitCtrl target, GridVector targetPos)
	{
		return _unit.model.pos.ManhattanDistanceTo(targetPos) <= _range && BlockDefine.IsSandpile(target.model.cardId);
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

	public override void OnPause(PerformData performData)
	{
		_buffHalo.Disable(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_buffHalo.Excute(performData);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_buffHalo.Disable(performData);
	}

	public override void Clear()
	{
		base.Clear();
		_buffHalo.Clear();
		_changeValueList.Clear();
		_hasAddAttrFlag.Clear();
	}
}
