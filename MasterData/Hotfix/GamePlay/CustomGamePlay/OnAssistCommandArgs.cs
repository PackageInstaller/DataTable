namespace CustomGamePlay;

public class OnAssistCommandArgs : PassiveCommandArgs
{
	public uint CasualtyEntityId;

	public OnAssistCommandArgs()
	{
		OwnerCommandID = CommandID.EOnAssist;
	}

	public void Init(uint casualtyEntityId)
	{
		CasualtyEntityId = casualtyEntityId;
	}

	public override void OnReset()
	{
		base.OnReset();
		CasualtyEntityId = 0u;
	}
}
