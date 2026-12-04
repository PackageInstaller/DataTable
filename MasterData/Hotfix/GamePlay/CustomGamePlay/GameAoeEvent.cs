using CSnap.Core;

namespace CustomGamePlay;

public class GameAoeEvent : GameEvent
{
	public int AoeConfigId;

	public override void Initialize()
	{
		EventType = GAME_EVENT_TYPE.Aoe;
	}

	public override void ProcessEvent(World world, GameStaticsDetailComponent gameStaticsDetailComp)
	{
		if (gameStaticsDetailComp.AoeStatisDetails.TryGetValue(AoeConfigId, out AoeStatisDetail value))
		{
			value.CreateNum++;
			return;
		}
		AoeStatisDetail aoeStatisDetail = new AoeStatisDetail();
		aoeStatisDetail.AoeConfigId = AoeConfigId;
		aoeStatisDetail.CreateNum = 1;
		gameStaticsDetailComp.AoeStatisDetails.Add(AoeConfigId, aoeStatisDetail);
	}

	public override void Reset()
	{
		AoeConfigId = 0;
	}
}
