using System.Collections.Generic;

public class Skill45252 : PassiveSkillCtrl
{
	private List<MapGridItemCtrl> _canStayGrid = new List<MapGridItemCtrl>();

	private SkillSearchUnitAroundPos _searchComponent;

	private SkillEventListener _skillEventListener;

	private int[] _cardId = new int[2] { 60022, 60004 };

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_searchComponent = new SkillSearchUnitAroundPos(2, isManhattan: true);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(81, OnBeforeAddStatus, this);
		_skillEventListener.AddEventInfo(10, OnBattleTurnBegin, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 81);
		_skillEventListener.RawAddListener(performData, 10);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 81);
		_skillEventListener.RawRemoveListener(performData, 10);
	}

	private void OnBeforeAddStatus(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (onStatusAddParam.Target.model.dynamicId == _unit.model.dynamicId)
		{
			int statusId = onStatusAddParam.StatusId;
			SkillStatusInfo skillStatusInfo = SkillStatusInfoCache.inst.Get(statusId);
			if (skillStatusInfo.Tags.Contains(BuffTag.ControlTag))
			{
				onStatusAddParam.IsImmune = true;
			}
		}
	}

	private void OnBattleTurnBegin(int id, IParam param)
	{
		BattleTurnEvtParam battleTurnEvtParam = param as BattleTurnEvtParam;
		if (battleTurnEvtParam.turn != _unit.model.unitForce)
		{
			return;
		}
		List<MapGridItemCtrl> list = _searchComponent.OnSearchGrid(_unit.model.pos);
		for (int i = 0; i < list.Count; i++)
		{
			MapGridItemCtrl mapGridItemCtrl = list.get_Item(i);
			if (mapGridItemCtrl.hasUnit)
			{
				if (mapGridItemCtrl.curUnit.ArmyTypes.Contains(ArmyType.Land) && !mapGridItemCtrl.curUnit.IsEnemyForce(_unit.model))
				{
					_canStayGrid.Clear();
					return;
				}
			}
			else if (mapGridItemCtrl.data.HasEffect(GridEffect.DX01))
			{
				_canStayGrid.Add(mapGridItemCtrl);
			}
		}
		if (_canStayGrid.Count == 0)
		{
			return;
		}
		int elite = _unit.model.Info.Elite;
		int level = _unit.model.Info.level;
		if (_canStayGrid.Count <= _cardId.Length)
		{
			for (int j = 0; j < _canStayGrid.Count; j++)
			{
				RawSummonCommand.CreateAndExcute(battleTurnEvtParam.PerformData, _unit, _canStayGrid.get_Item(j).gridPos, _skill.ID, _cardId[j], isMonster: true, elite, level);
			}
		}
		else
		{
			for (int k = 0; k < _cardId.Length; k++)
			{
				ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(battleTurnEvtParam.PerformData);
				int randomInt = probabilityTriggerData.GetRandomInt(0, _canStayGrid.Count);
				MapGridItemCtrl mapGridItemCtrl2 = _canStayGrid.get_Item(randomInt);
				RawSummonCommand.CreateAndExcute(battleTurnEvtParam.PerformData, _unit, mapGridItemCtrl2.gridPos, _skill.ID, _cardId[k], isMonster: true, elite, level);
				_canStayGrid.RemoveAt(randomInt);
			}
		}
		_canStayGrid.Clear();
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
