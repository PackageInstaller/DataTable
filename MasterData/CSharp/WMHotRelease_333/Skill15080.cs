using System.Collections.Generic;

public class Skill15080 : ActiveSkillCtrl
{
	private List<string> _cardId = new List<string> { "10105", "10107" };

	private List<GridVector> _surroundGrids;

	private List<MapGridItemCtrl> _canStayGrid = new List<MapGridItemCtrl>();

	private SkillCounter _skillCounter;

	private StatusData _statusData;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_skillCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_skillCounter.SetTimes(1);
		_statusData = new StatusData(SkillInfo.skBase.BuffData.get_Item(0));
		_statusData.ParamFromSkill = new string[1];
		_statusData.ParamFromSkill[0] = string.Empty;
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_surroundGrids = MapGridRange.CalcRange("1;3", 0, _unit.model);
		for (int i = 0; i < _surroundGrids.Count; i++)
		{
			_surroundGrids.get_Item(i).x += _unit.model.pos.x;
			_surroundGrids.get_Item(i).y += _unit.model.pos.y;
		}
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, null, GetTimelineName(SkillInfo), DamageType.SkillDamage);
		BaseUnitModel model = _unit.model;
		int elite = model.Info.Elite;
		int level = model.Info.level;
		BaseUnitModel baseUnitModel = null;
		int num = int.MaxValue;
		for (int i = 0; i < _surroundGrids.Count; i++)
		{
			MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(_surroundGrids.get_Item(i));
			if (byPos == null)
			{
				continue;
			}
			if (byPos.hasUnit)
			{
				if (_unit.model.IsEnemyForce(byPos.curUnit) && byPos.curUnit.ArmyTypes.Contains(ArmyType.Land))
				{
					int unitDis = GetUnitDis(byPos.curUnit);
					if (num > unitDis)
					{
						num = unitDis;
						baseUnitModel = byPos.curUnit;
					}
					if (num == unitDis && byPos.curUnit.pos.y > baseUnitModel.pos.y)
					{
						baseUnitModel = byPos.curUnit;
					}
				}
			}
			else if (byPos.data.HasEffect(GridEffect.DX01))
			{
				_canStayGrid.Add(byPos);
			}
		}
		if (_canStayGrid.Count == 0)
		{
			RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
			return;
		}
		MapGridItemCtrl mapGridItemCtrl = null;
		if (_canStayGrid.Count == 1)
		{
			mapGridItemCtrl = _canStayGrid.get_Item(0);
		}
		else if (baseUnitModel != null)
		{
			MapGridItemCtrl enemySurroundGrid = GetEnemySurroundGrid(baseUnitModel);
			if (enemySurroundGrid == null)
			{
				ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(data);
				int randomInt = probabilityTriggerData.GetRandomInt(0, _canStayGrid.Count);
				mapGridItemCtrl = _canStayGrid.get_Item(randomInt);
			}
			else
			{
				mapGridItemCtrl = enemySurroundGrid;
			}
		}
		else
		{
			ProbabilityTriggerData probabilityTriggerData2 = ProbabilityTriggerData.CreateAndExcute(data);
			int randomInt2 = probabilityTriggerData2.GetRandomInt(0, _canStayGrid.Count);
			mapGridItemCtrl = _canStayGrid.get_Item(randomInt2);
		}
		if (mapGridItemCtrl != null)
		{
			int index = _skillCounter.GetCounterTimes() % 2;
			_statusData.ParamFromSkill[0] = _cardId.get_Item(index);
			RawAddBuffCommand.CreateAndExcute(data, _unit, mapGridItemCtrl, _statusData);
			_skillCounter.RawChangeCount(data, isSet: false, 1);
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}

	protected override void CheckAddGridBuff(PerformData data, List<MapGridItemCtrl> targets)
	{
	}

	public override void Clear()
	{
		base.Clear();
	}

	private int GetUnitDis(BaseUnitModel unit)
	{
		int num = int.MaxValue;
		List<GridVector> curOccupyGrids = _unit.model.curOccupyGrids;
		for (int i = 0; i < curOccupyGrids.Count; i++)
		{
			int num2 = curOccupyGrids.get_Item(i).ManhattanDistanceTo(unit.pos);
			if (num > num2)
			{
				num = num2;
			}
		}
		return num;
	}

	private MapGridItemCtrl GetEnemySurroundGrid(BaseUnitModel enemy)
	{
		GridVector zero = GridVector.zero;
		zero.x = enemy.pos.x + 1;
		zero.y = enemy.pos.y;
		MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(zero);
		if (_canStayGrid.Contains(byPos))
		{
			return byPos;
		}
		zero.x = enemy.pos.x - 1;
		zero.y = enemy.pos.y;
		byPos = MapCtrl.inst.gridCtrl.GetByPos(zero);
		if (_canStayGrid.Contains(byPos))
		{
			return byPos;
		}
		zero.x = enemy.pos.x;
		zero.y = enemy.pos.y + 1;
		byPos = MapCtrl.inst.gridCtrl.GetByPos(zero);
		if (_canStayGrid.Contains(byPos))
		{
			return byPos;
		}
		zero.x = enemy.pos.x;
		zero.y = enemy.pos.y - 1;
		byPos = MapCtrl.inst.gridCtrl.GetByPos(zero);
		if (_canStayGrid.Contains(byPos))
		{
			return byPos;
		}
		return null;
	}
}
