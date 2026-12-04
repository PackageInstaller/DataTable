using CSnap.Core;

namespace CustomGamePlay;

public class MonsterFluxSkillEvent : GameEvent
{
	public uint MonsterEntityId;

	public override void ProcessEvent(World world, GameStaticsDetailComponent gameStaticsDetailComp)
	{
		gameStaticsDetailComp.TryGetMonsterStatisDetail(world, MonsterEntityId).StatisList[2]++;
	}

	public override void Reset()
	{
		MonsterEntityId = 0u;
	}
}
