using System.Collections.Generic;

public class NPCEscapeSearchState : AISearchState
{
	public override void Begin(AIStateParam param)
	{
		base.Begin(param);
		_unit.model.RefreshAllWalkAndAttackPos();
		List<GridVector> npcEscapeGrids = MapGridLayout.inst.npcEscapeGrids;
		if (npcEscapeGrids.Count == 0)
		{
			AIEventParam.SetAIToActedAndOptinEnd(_unit);
			return;
		}
		GridVector gridVector = npcEscapeGrids.FindNearestPos(_unit.model.pos);
		if (_unit.model.curWalkablePos.ContainsGridVector(gridVector))
		{
			AIEventParam.SetMoveToCertainGridParam(_unit, gridVector);
			return;
		}
		GridVector target = _unit.AutoFindWalkablePosToTarget(gridVector);
		AIEventParam.SetMoveToCertainGridParam(_unit, target);
	}
}
