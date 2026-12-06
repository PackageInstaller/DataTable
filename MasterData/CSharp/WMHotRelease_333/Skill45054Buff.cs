using System.Collections.Generic;

public class Skill45054Buff : PassiveSkillCtrl
{
	protected int _callUnitCardId;

	protected int _distance = 1;

	protected SkillFlag _triggeredFlag;

	protected List<MapGridItemCtrl> _tempGrid = new List<MapGridItemCtrl>();

	protected SkillSearchUnitAroundPos _searchComponent;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_callUnitCardId = int.Parse(_skill.skBase.SkillParameter[0]);
		_searchComponent = new SkillSearchUnitAroundPos(_distance, isManhattan: true);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
		_skillEventListener.AddEventInfo(0, OnBattleRound, this);
		_triggeredFlag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		_triggeredFlag.SetFlag(flag: false);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 85);
		_skillEventListener.RawAddListener(performData, 0);
	}

	protected virtual void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (_triggeredFlag.GetFlag() || battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId == _dynamicId || !battleUnitActEndAddBuff.ProcessAttacker.model.IsEnemyForce(_unit.model))
		{
			return;
		}
		if (battleUnitActEndAddBuff.Type == PerformProcessType.Attack)
		{
			AttackCheckParam attackCheckParam = battleUnitActEndAddBuff.CheckParm as AttackCheckParam;
			if (attackCheckParam.Target.model.dynamicId != _dynamicId)
			{
				return;
			}
		}
		else
		{
			if (battleUnitActEndAddBuff.Type != PerformProcessType.Skill)
			{
				return;
			}
			SkillCheckParam skillCheckParam = battleUnitActEndAddBuff.CheckParm as SkillCheckParam;
			if (skillCheckParam.SkillTargets == null || skillCheckParam.SkillTargets.Count == 0 || !skillCheckParam.SkillTargets.Contains(_unit))
			{
				return;
			}
		}
		_triggeredFlag.RawSetFlag(battleUnitActEndAddBuff.PerformData, value: true);
		RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, battleUnitActEndAddBuff.ProcessAttacker, _skill.skBase.BuffData.get_Item(0));
		List<MapGridItemCtrl> list = _searchComponent.OnSearchGrid(battleUnitActEndAddBuff.ProcessAttacker.model.pos);
		for (int i = 0; i < list.Count; i++)
		{
			if (!list.get_Item(i).hasUnit && list.get_Item(i).data.isAttackRange && list.get_Item(i).data.HasEffect(GridEffect.DX01))
			{
				_tempGrid.Add(list.get_Item(i));
			}
		}
		if (_tempGrid.Count > 0)
		{
			SummonUnit(battleUnitActEndAddBuff.PerformData);
		}
	}

	private void OnBattleRound(int id, IParam param)
	{
		_triggeredFlag.SetFlag(flag: false);
	}

	protected void SummonUnit(PerformData data)
	{
		ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(data);
		int randomInt = probabilityTriggerData.GetRandomInt(0, _tempGrid.Count);
		int recommendElite = GameCtrl.inst.MapInfo.recommendElite;
		int recommendLevel = GameCtrl.inst.MapInfo.recommendLevel;
		RawSummonCommand.CreateAndExcute(data, _unit, _tempGrid.get_Item(randomInt).gridPos, _skill.ID, _callUnitCardId, isMonster: true, recommendElite, recommendLevel);
		_tempGrid.Clear();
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
		_skillEventListener.RawRemoveListener(performData, 85);
		_skillEventListener.RawRemoveListener(performData, 0);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_tempGrid.Clear();
		_searchComponent.OnClear();
		_triggeredFlag.Clear();
	}
}
