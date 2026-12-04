using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class BattleUnitController : TController
{
	public readonly List<Unit> units = new List<Unit>();

	private readonly Dictionary<long, Unit> _unitsMap = new Dictionary<long, Unit>();

	private BattlePlayController _playCtrl;

	private readonly List<Unit> _removedUnit = new List<Unit>();

	public void Initialize(BattlePlayController playCtrl)
	{
		_playCtrl = playCtrl;
	}

	public void Enable()
	{
		for (int i = 0; i < units.Count; i++)
		{
			units.get_Item(i).OnEnable();
		}
	}

	public void AddUnit(Unit unit)
	{
		if (unit == null)
		{
			return;
		}
		units.Add(unit);
		_unitsMap.TryAdd(unit.guid, unit);
		unit.battle.playCtrl.teamCtrl.teams.get_Item(unit.teamIndex).units.Add(unit);
		unit.OnEnable();
		_playCtrl.haloCtrl.SetDirty();
		switch (unit.unitType)
		{
		case EUnitType.Hero:
		{
			int num = unit.skinID;
			if (num <= 0)
			{
				num = TableCenter.hero.Get(unit.configID).DefaultSkin;
			}
			CfgSkin cfgSkin = TableCenter.skin.Get(num);
			if (cfgSkin != null)
			{
				for (int k = 0; k < cfgSkin.BattleBubbleGroup.Count; k++)
				{
					_playCtrl.condCtrl.AddBubbleCondition(unit, cfgSkin.BattleBubbleGroup.get_Item(k));
				}
			}
			break;
		}
		case EUnitType.Monster:
		{
			CfgMonster cfgMonster = TableCenter.monster.Get(unit.configID);
			if (cfgMonster == null)
			{
				break;
			}
			for (int i = 0; i < cfgMonster.BattleBubbleGroup.Count; i++)
			{
				_playCtrl.condCtrl.AddBubbleCondition(unit, cfgMonster.BattleBubbleGroup.get_Item(i));
			}
			for (int j = 0; j < cfgMonster.SkillOrder.Count; j++)
			{
				IReadOnlyList<int> readOnlyList = cfgMonster.SkillOrder.get_Item(j);
				if (readOnlyList != null && readOnlyList.Count > 0)
				{
					if (cfgMonster.SkillCondition.Count <= j || cfgMonster.SkillCondition.get_Item(j) <= 0)
					{
						unit.GetComponent<SkillComponent>(ETComponentType.SkillComponent).SetSkillOrder(cfgMonster.SkillOrder.get_Item(j));
					}
					else
					{
						_playCtrl.condCtrl.AddCheckOrderCondition(unit, cfgMonster.SkillCondition.get_Item(j), cfgMonster.SkillOrder.get_Item(j));
					}
				}
			}
			break;
		}
		}
	}

	public void RemoveUnit(Unit unit, bool notify = true)
	{
		if (unit != null && !unit.removed)
		{
			units.Remove(unit);
			if (notify)
			{
				_playCtrl.resultCtrl.Add(BattleUpdateFactory.CreateRemoveUnit(unit));
			}
			unit.OnRemoved();
			_removedUnit.Add(unit);
		}
	}

	public bool TryGetUnit(long uid, out Unit rUnit)
	{
		return _unitsMap.TryGetValue(uid, out rUnit);
	}

	public Unit GetUnit(long uid)
	{
		if (TryGetUnit(uid, out var rUnit))
		{
			return rUnit;
		}
		return null;
	}

	protected override void OnDispose()
	{
		for (int i = 0; i < units.Count; i++)
		{
			units.get_Item(i).Dispose();
		}
		for (int j = 0; j < _removedUnit.Count; j++)
		{
			_removedUnit.get_Item(j).Dispose();
		}
		units.Clear();
		_removedUnit.Clear();
		_unitsMap.Clear();
	}
}
