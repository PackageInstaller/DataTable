using CSnap.Core;
using CustomGamePlay.MessageService;

namespace CustomGamePlay;

public class RescuePlayerEvent : GameEvent
{
	public uint AtkerId;

	public uint AtkedId;

	public ERescueType RescueType;

	public override void ProcessEvent(World world, GameStaticsDetailComponent gameStaticsDetailComp)
	{
		if (RescueType != ERescueType.None)
		{
			world.GetService<IMessageSystem>("MessageService")?.DoBroadCast(3255u, AtkerId, AtkedId, RescueType);
		}
	}

	public override void Reset()
	{
		AtkerId = 0u;
		AtkedId = 0u;
		RescueType = ERescueType.None;
	}
}
