namespace CustomGamePlay;

public struct PasswordCollection(uint playerEntityId, int passwordItemId)
{
	public uint PlayerEntityId = playerEntityId;

	public int PasswordItemId = passwordItemId;
}
