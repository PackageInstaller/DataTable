using System.Collections.Generic;
using UnityEngine;

public class Skill45239 : PassiveSkillCtrl
{
	private int _layer;

	private int _maxLayer = 2;

	private int _attributePercent = 5;

	private int _addRange = 1;

	private int _addDestroyPerLayer;

	private int _addFireCtrlPerLayer;

	private SkillEventListener _skillEventListener;

	private SkillFlag _moved;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_attributePercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_addRange = int.Parse(_skill.skBase.SkillParameter[1]);
		_maxLayer = int.Parse(_skill.skBase.SkillParameter[2]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(0, OnBattleRound, this);
		_skillEventListener.AddEventInfo(3, OnUnitReachGrid, this);
		_skillEventListener.AddEventInfo(21, OnRoundEnd, this);
		int origin = _unit.model.GetOrigin(AttributeType.Destroy);
		int origin2 = _unit.model.GetOrigin(AttributeType.FireCtrl);
		_addDestroyPerLayer = Mathf.FloorToInt((float)(origin * _attributePercent) * 0.01f);
		_addFireCtrlPerLayer = Mathf.FloorToInt((float)(origin2 * _attributePercent) * 0.01f);
		_moved = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		_moved.SetFlag(flag: false);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 0);
		_skillEventListener.RawAddListener(performData, 3);
		_skillEventListener.RawAddListener(performData, 21);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
	}

	private void OnBattleRound(int id, IParam param)
	{
		BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
		if (battleRoundEvtParam.currentRound != 1)
		{
			if (_moved.GetFlag())
			{
				_moved.SetFlag(flag: false);
			}
			else if (_layer < _maxLayer)
			{
				_layer++;
				ChangeAttr();
			}
		}
	}

	private void OnUnitReachGrid(int id, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		if (battleReachGridEvtParam.dynamicId == _unit.model.dynamicId && battleReachGridEvtParam.isChangePos && !battleReachGridEvtParam.isForceChangePos)
		{
			_moved.RawSetFlag(battleReachGridEvtParam.PerformData, value: true);
		}
	}

	private void OnRoundEnd(int id, IParam param)
	{
		if (_moved.GetFlag())
		{
			ChangeAttr(isRevert: true, _layer);
			_layer = 0;
		}
	}

	private void ChangeAttr(bool isRevert = false, int layer = 1)
	{
		if (!isRevert)
		{
			SetUnitAttribute.ChangeAttribute(_unit, AttributeType.Destroy, _addDestroyPerLayer * layer, _unit.model.dynamicId);
			SetUnitAttribute.ChangeAttribute(_unit, AttributeType.FireCtrl, _addFireCtrlPerLayer * layer, _unit.model.dynamicId);
		}
		else
		{
			SetUnitAttribute.RevertAttributeChange(_unit, AttributeType.Destroy, _addDestroyPerLayer * layer, _unit.model.dynamicId);
			SetUnitAttribute.RevertAttributeChange(_unit, AttributeType.FireCtrl, _addFireCtrlPerLayer * layer, _unit.model.dynamicId);
		}
		int num = ((!isRevert) ? _addRange : (-_addRange)) * layer;
		_unit.model.AttackRangeChange(num);
		List<SkillInfo> activeSkill = _unit.model.ActiveSkill;
		for (int i = 0; i < activeSkill.Count; i++)
		{
			ActiveSkillCtrl activeSkill2 = _unit.skillCtrl.GetActiveSkill(activeSkill.get_Item(i).ID);
			activeSkill2.ChangeSkillRange(num);
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		if (_moved.GetFlag())
		{
			_moved.RawSetFlag(performData, value: false);
		}
		RawRemoveBuffCommand.CreateAndExcute(performData, _unit, null, _skill.skBase.BuffData.get_Item(0).Id);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 0);
		_skillEventListener.RawRemoveListener(performData, 3);
		_skillEventListener.RawRemoveListener(performData, 21);
		if (_layer > 0)
		{
			int changeValue = -_addRange * _layer;
			List<SkillInfo> activeSkill = _unit.model.ActiveSkill;
			for (int i = 0; i < activeSkill.Count; i++)
			{
				ChangeShotRangeData.RawChangeShootRange(performData, _unit, changeValue, activeSkill.get_Item(i).ID);
			}
		}
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_moved.Clear();
	}
}
