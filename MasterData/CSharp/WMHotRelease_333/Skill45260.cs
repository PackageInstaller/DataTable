using System.Collections.Generic;

public class Skill45260 : PassiveSkillCtrl
{
	protected List<MapGridItemCtrl> _tempGrid = new List<MapGridItemCtrl>();

	private SkillSearchUnitAroundPos _searchComponent;

	private SkillEventListener _skillEventListener;

	private int _distance = 1;

	private int _summonBossId;

	private int[] _monsterArr = new int[2] { 10061, 10067 };

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_searchComponent = new SkillSearchUnitAroundPos(_distance, isManhattan: true);
		_summonBossId = int.Parse(_skill.skBase.SkillParameter[0]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(119, OnBeforeDeadUnitDestroy, this);
	}

	private void OnBeforeDeadUnitDestroy(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		if (battleUnitDeadEvtParam.victimDynamicId != _dynamicId || battleUnitDeadEvtParam.PerformData == null)
		{
			return;
		}
		List<BaseUnitCtrl> allAliveUnitByType = UnitManager.Inst.GetAllAliveUnitByType(UnitForcesManager.Inst.playerUnitForces, exceptBlock: true);
		foreach (BaseUnitCtrl item in allAliveUnitByType)
		{
			List<MapGridItemCtrl> list = _searchComponent.OnSearchGrid(item.model.pos);
			for (int i = 0; i < list.Count; i++)
			{
				if (!list.get_Item(i).hasUnit && !list.get_Item(i).hasDeadUnit && list.get_Item(i).data.isAttackRange && list.get_Item(i).data.HasEffect(GridEffect.DX01))
				{
					_tempGrid.Add(list.get_Item(i));
				}
			}
			if (_tempGrid.Count > 0)
			{
				SummonUnit(battleUnitDeadEvtParam.PerformData, item.model.ArmyTypes.Contains(ArmyType.Air));
			}
		}
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.victimDynamicId);
		if (unitCtrl.model.isBoss && unitCtrl.model.cardId == 80004)
		{
			int recommendElite = GameCtrl.inst.MapInfo.recommendElite;
			int recommendLevel = GameCtrl.inst.MapInfo.recommendLevel;
			GridVector pos = new GridVector(unitCtrl.model.pos.x - 1, unitCtrl.model.pos.y + 1);
			RawSummonCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, unitCtrl, pos, _skill.ID, _summonBossId, isMonster: true, recommendElite, recommendLevel);
		}
	}

	protected void SummonUnit(PerformData data, bool haveAirType)
	{
		ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(data);
		int randomInt = probabilityTriggerData.GetRandomInt(0, _tempGrid.Count);
		int recommendElite = GameCtrl.inst.MapInfo.recommendElite;
		int recommendLevel = GameCtrl.inst.MapInfo.recommendLevel;
		int summonUnitId = GetSummonUnitId(haveAirType, probabilityTriggerData.GetRandomInt(0, _monsterArr.Length));
		RawSummonCommand.CreateAndExcute(data, _unit, _tempGrid.get_Item(randomInt).gridPos, _skill.ID, summonUnitId, isMonster: true, recommendElite, recommendLevel);
		_tempGrid.Clear();
	}

	private int GetSummonUnitId(bool haveAirType, int randomIndex)
	{
		if (haveAirType)
		{
			return 10067;
		}
		return _monsterArr[randomIndex];
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 119);
	}

	public override void OnPause(PerformData performData)
	{
	}

	public override void OnContinue(PerformData performData)
	{
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 119);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
