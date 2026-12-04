namespace CustomGamePlay;

public class ClientAntiCheatStateReliable_VELOCITY : ClientBaseAntiCheatStateReliable
{
	public VELOCITYCheatData CheatData;

	public ClientAntiCheatStateReliable_VELOCITY()
	{
		CheatData = default;
		ANTICHEATEVENTTYPE = 1u;
	}

	public override void OnReset()
	{
		base.OnReset();
		CheatData = default;
		ANTICHEATEVENTTYPE = 1u;
	}
}
