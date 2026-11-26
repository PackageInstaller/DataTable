namespace Azur.Gameplay.Units.World;

public readonly struct UpdateHandle
{
	public readonly int bucketId;

	public readonly ulong registrationId;

	public bool isValid
	{
		get
		{
			if (bucketId > 0)
			{
				return registrationId != 0;
			}
			return false;
		}
	}

	internal UpdateHandle(int bucketId, ulong registrationId)
	{
		this.bucketId = bucketId;
		this.registrationId = registrationId;
	}
}
