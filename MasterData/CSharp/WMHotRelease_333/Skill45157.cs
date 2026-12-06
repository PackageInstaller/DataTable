using System.Collections.Generic;
using UnityEngine;

public class Skill45157 : PassiveSkillCtrl
{
	protected SkillEventListener _skillEventListener;

	private List<int> _summonCardIdList = new List<int> { 10092, 10093, 10094 };

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(10, OnBattleTurnBegin, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 10);
	}

	private void OnBattleTurnBegin(int id, IParam param)
	{
		BattleTurnEvtParam battleTurnEvtParam = param as BattleTurnEvtParam;
		if (battleTurnEvtParam.turn != _unit.model.unitForce)
		{
			return;
		}
		List<BaseUnitCtrl> allAliveUnitByTypeWithoutSelf = UnitManager.Inst.GetAllAliveUnitByTypeWithoutSelf(_unit.model.unitForce, _unit.model.dynamicId);
		bool flag = false;
		foreach (BaseUnitCtrl item in allAliveUnitByTypeWithoutSelf)
		{
			if (item.model.BattleGroup == BattleGroup.Qishi)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			SummonQiShi(battleTurnEvtParam.PerformData);
		}
	}

	protected void SummonQiShi(PerformData performData)
	{
		List<MapGridItemCtrl> skillGridTargets = SkillTargetsHelper.GetSkillGridTargets(_unit.model, _unit.model.pos, _skill.skBase);
		foreach (MapGridItemCtrl item in skillGridTargets)
		{
			if (item.gridPos == _unit.model.pos)
			{
				skillGridTargets.Remove(item);
				break;
			}
		}
		for (int i = 0; i < _summonCardIdList.Count; i++)
		{
			if (skillGridTargets.Count == 0)
			{
				break;
			}
			int index = 0;
			if (skillGridTargets.Count > 1)
			{
				index = Random.Range(0, skillGridTargets.Count);
			}
			RawSummonCommand.CreateAndExcute(performData, _unit, skillGridTargets.get_Item(index).gridPos, _skill.ID, _summonCardIdList.get_Item(i), isMonster: true, _unit.model.Info.Elite, _unit.model.Info.level);
			skillGridTargets.RemoveAt(index);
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
		_skillEventListener.RawRemoveListener(performData, 10);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
