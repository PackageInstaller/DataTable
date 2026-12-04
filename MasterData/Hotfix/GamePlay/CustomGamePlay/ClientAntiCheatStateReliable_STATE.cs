namespace CustomGamePlay;

public class ClientAntiCheatStateReliable_STATE : ClientBaseAntiCheatStateReliable
{
	public STATECheatData CheatData;

	public ClientAntiCheatStateReliable_STATE()
	{
		CheatData = default;
		ANTICHEATEVENTTYPE = 2u;
	}

	public override void OnReset()
	{
		base.OnReset();
		CheatData = default;
		ANTICHEATEVENTTYPE = 2u;
	}
}
