using System.Collections.Generic;
using UnityEngine;

public class Skill45294 : PassiveSkillCtrl
{
	private List<int> _targetCardIdList = new List<int> { 20011 };

	private int _reduceHpPercent = 25;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_targetCardIdList.Clear();
		string[] array = _skill.skBase.SkillParameter[0].Split(',');
		string[] array2 = array;
		foreach (string s in array2)
		{
			_targetCardIdList.Add(int.Parse(s));
		}
		_reduceHpPercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(15, OnUnitActEnd, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 15);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
	}

	private void OnUnitActEnd(int id, IParam param)
	{
		BattleUnitActEndEvtParam battleUnitActEndEvtParam = param as BattleUnitActEndEvtParam;
		if (battleUnitActEndEvtParam.dynamicId != _dynamicId || _unit.BuffContainer.CheckHadBuff(_skill.skBase.BuffData.get_Item(0).Id))
		{
			return;
		}
		BaseUnitCtrl baseUnitCtrl = null;
		foreach (int targetCardId in _targetCardIdList)
		{
			BaseUnitCtrl unitCtrlByCardId = UnitManager.Inst.GetUnitCtrlByCardId(targetCardId);
			if (unitCtrlByCardId != null)
			{
				baseUnitCtrl = unitCtrlByCardId;
				break;
			}
		}
		if (!(baseUnitCtrl == null))
		{
			int num = Mathf.FloorToInt((float)((int)baseUnitCtrl.model.Hp * _reduceHpPercent) * 0.01f);
			RawChangeAttributeCommand.CreateAndExcute(battleUnitActEndEvtParam.PerformData, _dynamicId, baseUnitCtrl, AttributeType.Hp, -num);
			RefreshHpBarData.RawRefreshHpBar(battleUnitActEndEvtParam.PerformData, baseUnitCtrl);
			RawAddBuffCommand.CreateAndExcute(battleUnitActEndEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(1));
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
