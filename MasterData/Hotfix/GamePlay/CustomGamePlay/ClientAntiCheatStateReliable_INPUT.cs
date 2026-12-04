namespace CustomGamePlay;

public class ClientAntiCheatStateReliable_INPUT : ClientBaseAntiCheatStateReliable
{
	public INPUTCheatData CheatData;

	public ClientAntiCheatStateReliable_INPUT()
	{
		CheatData = default;
		ANTICHEATEVENTTYPE = 3u;
	}

	public override void OnReset()
	{
		base.OnReset();
		CheatData = default;
		ANTICHEATEVENTTYPE = 3u;
	}
}
