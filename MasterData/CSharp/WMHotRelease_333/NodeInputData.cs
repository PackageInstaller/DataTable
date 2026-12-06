using System.Collections.Generic;

public class NodeInputData : IBattleDataClear
{
	public BaseUnitCtrl Attacker;

	public MapGridItemCtrl GridAttacker;

	public BaseUnitCtrl Target;

	public MapGridItemCtrl GridTarget;

	public List<BaseUnitCtrl> Targets = new List<BaseUnitCtrl>();

	public List<MapGridItemCtrl> GridTargets = new List<MapGridItemCtrl>();

	public List<string> TimelinePhases = new List<string>();

	public IParam EventParam;

	public GridVector HitPos;

	public void Clear()
	{
		Attacker = null;
		GridAttacker = null;
		Target = null;
		GridTarget = null;
		EventParam = null;
		Targets.Clear();
		GridTargets.Clear();
		TimelinePhases.Clear();
		HitPos = null;
	}

	public NodeInputData Clone()
	{
		NodeInputData battleData = BattleDataPool.Inst.GetBattleData<NodeInputData>();
		battleData.Attacker = Attacker;
		battleData.GridAttacker = GridAttacker;
		battleData.Target = Target;
		battleData.GridTarget = GridTarget;
		battleData.EventParam = EventParam;
		battleData.Targets.AddRange(Targets);
		battleData.GridTargets.AddRange(GridTargets);
		battleData.TimelinePhases.AddRange(TimelinePhases);
		battleData.HitPos = HitPos;
		return battleData;
	}
}
