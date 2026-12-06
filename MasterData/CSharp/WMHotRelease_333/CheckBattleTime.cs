using System.Collections.Generic;

public class CheckBattleTime : SkillPerformLogic
{
	private List<BattleTime> _time = new List<BattleTime>();

	public override void Init(SkillPerformData performData, BaseUnitCtrl unit)
	{
		base.Init(performData, unit);
		for (int i = 0; i < performData.StaticParam.Length; i++)
		{
			_time.Add((BattleTime)int.Parse(performData.StaticParam[i]));
		}
	}

	public override string CreatePerform(PerformData data, List<BaseUnitCtrl> targets, GridVector hitPos)
	{
		if (_time.Contains(GameCtrl.inst.MapInfo.battleTime))
		{
			return PerformData.NextPerform[1];
		}
		return PerformData.NextPerform[0];
	}
}
