using CSnap.Core;

namespace CustomGamePlay;

public class OBPlayerSpawnParameters : BasePlayerPawnSpawnParameters
{
	public string PlayerName;

	public uint InitialTargetEntityId;

	protected override void OnReset()
	{
		base.OnReset();
		InitialTargetEntityId = 0u;
		IsOBPlayer = true;
		PlayerName = "OB";
		PlayerType = 3u;
	}
}
