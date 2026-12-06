using System.Collections.Generic;
using UnityEngine;

public class Skill10075 : ActiveSkillCtrl
{
	private float _attriPercent = 0.9f;

	private int _cardId = 1995;

	private Dictionary<AttributeType, int> _setAttribute = new Dictionary<AttributeType, int>();

	private SkillSearchUnitAroundPos _searchComponent;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_attriPercent = int.Parse(skill.skBase.SkillParameter[0]);
		_searchComponent = new SkillSearchUnitAroundPos(3, isManhattan: true);
		BattleEventSystem.Inst.AddEventListener(8, OnRoleEnter, this);
	}

	protected override void CheckAddGridBuff(PerformData data, List<MapGridItemCtrl> targets)
	{
	}

	public override void GetSkillPerform(PerformData data, List<MapGridItemCtrl> targets, SkillDynamicParam dynamicParam = null)
	{
		GetPhases(data, targets);
		PlayTimeLineData playTimeLineData = RawPlayTimeLineCommand.CreateAndExcute(data, _unit, null, SkillInfo.skBase.skillPerform, DamageType.SkillDamage, _phaseList);
		_phaseList.Clear();
		int value = Mathf.FloorToInt((float)(int)_unit.model.MaxHp * _attriPercent * 0.01f);
		_setAttribute.Add(AttributeType.Hp, value);
		int elite = _unit.model.Info.Elite;
		int level = _unit.model.Info.level;
		MapGridItemCtrl mapGridItemCtrl = targets.get_Item(0);
		RawSummonCommand.CreateAndExcute(data, _unit, mapGridItemCtrl.gridPos, SkillInfo.ID, _cardId, isMonster: false, elite, level, 1, _setAttribute, "damage");
		_setAttribute.Clear();
		if (_skillLogicDic.Count > 0)
		{
			string text = "0";
			do
			{
				text = _skillLogicDic.get_Item(text).CreatePerform(data, targets);
			}
			while (!(text == "-1") && CheckNextPerformId(text));
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	private void OnRoleEnter(int id, IParam param)
	{
		BattleRoleEnterEvtParam battleRoleEnterEvtParam = param as BattleRoleEnterEvtParam;
		if (battleRoleEnterEvtParam.CasterDynamicId != _unit.model.dynamicId)
		{
			return;
		}
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleRoleEnterEvtParam.DynamicId);
		RawAddBuffCommand.CreateAndExcute(battleRoleEnterEvtParam.PerformData, _unit, unitCtrl, SkillInfo.skBase.BuffData.get_Item(0));
		List<int> list = _searchComponent.OnSearch(unitCtrl.model.pos);
		for (int i = 0; i < list.Count; i++)
		{
			BaseUnitCtrl unitCtrl2 = UnitManager.Inst.GetUnitCtrl(list.get_Item(i));
			if (unitCtrl2.model.IsEnemyForce(unitCtrl.model))
			{
				RawAddBuffCommand.CreateAndExcute(battleRoleEnterEvtParam.PerformData, unitCtrl, unitCtrl2, SkillInfo.skBase.BuffData.get_Item(1));
			}
		}
	}

	public override void Clear()
	{
		base.Clear();
		BattleEventSystem.Inst.RemoveEventListener(8, OnRoleEnter, this);
	}
}
