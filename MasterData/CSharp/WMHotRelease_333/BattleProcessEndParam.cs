using System.Collections.Generic;

public class BattleProcessEndParam : IParam
{
	public PerformProcessType Type;

	public BaseUnitCtrl Actor;

	public List<BaseUnitCtrl> ProcessTargets = new List<BaseUnitCtrl>();

	public int SkillId = -1;

	public List<BattleStateTypeData> InsertState = new List<BattleStateTypeData>();

	public PerformData PerformData;

	public override void Clear()
	{
		Type = PerformProcessType.None;
		SkillId = -1;
		Actor = null;
		ProcessTargets.Clear();
		InsertState.Clear();
		if (PerformData != null)
		{
			PerformData.Clear();
		}
		PerformData = null;
	}
}
