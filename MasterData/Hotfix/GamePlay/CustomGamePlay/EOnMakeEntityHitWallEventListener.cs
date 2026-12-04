namespace CustomGamePlay;

[PassiveEvent(CommandID.EOnMakeEntityHitWall)]
public class EOnMakeEntityHitWallEventListener : PassiveEventListenerBase
{
	public override void OnEventInvoke(CommandID operationID, PassiveSkillBase skillInfo, uint selfID, uint senderID, PassiveCommandArgs? args)
	{
		skillInfo.TryTrigger(_world, new PassiveTriggerParams
		{
			senderId = senderID,
			args = args
		});
	}

	public override void OnRemoveEventInvoke(CommandID operationID, PassiveSkillBase skillInfo, uint selfID, uint senderID, PassiveCommandArgs? args)
	{
		skillInfo.TryRemove(selfID, senderID, args);
	}
}
