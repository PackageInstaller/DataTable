using System.Collections.Generic;
using UnityEngine;

public class Skill15002 : PreWarningSkillCtrl
{
	private int _randomCount = 3;

	private int _searchRange = 1;

	private bool _isManhattan;

	private List<BaseUnitCtrl> _randomTargets = new List<BaseUnitCtrl>();

	private List<int> _indexList = new List<int>();

	protected List<GameObject> _chargeEffs = new List<GameObject>();

	private List<GridVector> _warningGrids = new List<GridVector>();

	private List<GridVector> _warningCenterPos = new List<GridVector>();

	private List<GridVector> _warningSurroundPos = new List<GridVector>();

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_randomCount = int.Parse(skill.skBase.SkillParameter[0]);
		_searchRange = int.Parse(skill.skBase.SkillParameter[1]);
		_isManhattan = skill.skBase.SkillParameter[2] == "1";
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		GetRandomTarget(data, targets);
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, null, SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
		RawAddBuffCommand.CreateAndExcute(data, _unit, _unit, SkillInfo.skBase.BuffData.get_Item(0));
		SkillStatus382 skillStatus = _unit.BuffContainer.GetStatus(SkillInfo.skBase.BuffData.get_Item(0).Id) as SkillStatus382;
		for (int i = 0; i < _randomTargets.Count; i++)
		{
			skillStatus.SetTargetGrids(_randomTargets.get_Item(i).model.pos);
		}
		ShowChargeEffect(skillStatus);
		if (_randomTargets.Count > 0)
		{
			BaseUnitCtrl target = _randomTargets.get_Item(0);
			_unit.ChangeFaceToByTarget(target);
		}
		CalcWarningGrids();
		skillStatus.SetWarningRange(_warningGrids);
		_randomTargets.Clear();
		_warningGrids.Clear();
	}

	private void GetRandomTarget(PerformData data, List<BaseUnitCtrl> targets)
	{
		_randomTargets.Clear();
		if (targets.Count == 0)
		{
			return;
		}
		if (targets.Count <= _randomCount)
		{
			for (int i = 0; i < targets.Count; i++)
			{
				_randomTargets.Add(targets.get_Item(i));
			}
			return;
		}
		for (int j = 0; j < targets.Count; j++)
		{
			_indexList.Add(j);
		}
		for (int k = 0; k < _randomCount; k++)
		{
			ProbabilityTriggerData battleData = BattleDataPool.Inst.GetBattleData<ProbabilityTriggerData>();
			battleData.PreExcute();
			int randomInt = battleData.GetRandomInt(0, _indexList.Count);
			data.AppendPerform(battleData);
			int index = _indexList.get_Item(randomInt);
			_indexList.RemoveAt(randomInt);
			_randomTargets.Add(targets.get_Item(index));
		}
		_indexList.Clear();
	}

	public override void Clear()
	{
		base.Clear();
	}

	protected virtual void ShowChargeEffect(SkillStatus382 buff)
	{
		if (_chargeEffs.Count == 0)
		{
			GameObject gameObject = CreateChargeEff("VFX_ju7", "bone8");
			gameObject.SetActive(value: false);
			_chargeEffs.Add(gameObject);
		}
		for (int i = 0; i < _chargeEffs.Count; i++)
		{
			buff.SetChargeEffects(_chargeEffs.get_Item(i));
		}
	}

	public override List<GridVector> CalcWarningGrids()
	{
		_warningGrids.Clear();
		_warningCenterPos.Clear();
		_warningSurroundPos.Clear();
		for (int i = 0; i < _randomTargets.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = _randomTargets.get_Item(i);
			GridVector pos = baseUnitCtrl.model.pos;
			List<GridVector> collection = ((!_isManhattan) ? GridVectorHelper.GetSudokuGrids(_searchRange, pos) : GridVectorHelper.GetRangeGrids(_searchRange, pos));
			_warningSurroundPos.AddRange(collection);
			_warningCenterPos.Add(pos);
		}
		_warningGrids.AddRange(_warningSurroundPos);
		_warningGrids.AddRange(_warningCenterPos);
		return _warningGrids;
	}
}
