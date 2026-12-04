namespace CustomGamePlay;

public struct FireToken
{
	public uint PlayerEntityID;

	public int FireIndex;

	public uint WeaponEntityId;

	public int HashCodeCache;

	public override int GetHashCode()
	{
		if (FireIndex == 0)
		{
			return 0;
		}
		if (HashCodeCache != 0)
		{
			return HashCodeCache;
		}
		int num = 17;
		num = num * 23 + FireIndex.GetHashCode();
		return HashCodeCache = num * 23 + WeaponEntityId.GetHashCode();
	}

	public override bool Equals(object obj)
	{
		if (!(obj is FireToken fireToken))
		{
			return false;
		}
		if (fireToken.PlayerEntityID == 0 || PlayerEntityID == 0)
		{
			if (FireIndex == fireToken.FireIndex)
			{
				return WeaponEntityId == fireToken.WeaponEntityId;
			}
			return false;
		}
		if (PlayerEntityID == fireToken.PlayerEntityID && FireIndex == fireToken.FireIndex)
		{
			return WeaponEntityId == fireToken.WeaponEntityId;
		}
		return false;
	}
}
