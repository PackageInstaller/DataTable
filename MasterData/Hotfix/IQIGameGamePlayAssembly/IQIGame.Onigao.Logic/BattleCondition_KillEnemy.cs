using System.Collections.Generic;

namespace IQIGame.Onigao.Logic;

public class BattleCondition_KillEnemy : BattleCondition
{
	private int _killCount;

	private int _killTargetCid;

	private readonly HashSet<int> _killTargetGuids = new HashSet<int>();

	public override EBattleCheckType checkType => EBattleCheckType.UnitDead;

	protected override void OnInitialize(IReadOnlyList<int> param)
	{
		base.OnInitialize(param);
		_killTargetCid = param.get_Item(0);
		if (param.Count > 1)
		{
			_killCount = param.get_Item(1);
		}
	}

	protected override bool OnCheck(Battle battle, Unit unit, object param1, object param2)
	{
		BattleTeam battleTeam = battle.playCtrl.teamCtrl.teams.get_Item(1);
		int num = 0;
		foreach (Unit unit2 in battleTeam.units)
		{
			if (unit2.configID == _killTargetCid || _killTargetCid == 0)
			{
				if (unit2.IsDead())
				{
					_killTargetGuids.Add(unit2.guid);
				}
				else
				{
					num++;
				}
			}
		}
		if (_killCount > 0)
		{
			return _killTargetGuids.Count >= _killCount;
		}
		return num <= 0;
	}
}
