namespace CustomGamePlay;

public struct ReactionState(uint entityId, bool isReloading, bool isProtectedByShield)
{
	public uint EntityId = entityId;

	public bool IsReloading = isReloading;

	public bool IsProtectedByShield = isProtectedByShield;

	public void Reset()
	{
		EntityId = 0u;
		IsReloading = false;
		IsProtectedByShield = false;
	}
}
