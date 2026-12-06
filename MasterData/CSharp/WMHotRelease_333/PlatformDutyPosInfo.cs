public class PlatformDutyPosInfo
{
	public int PosId { get; private set; }

	public bool IsUnlock { get; private set; }

	public int CardId { get; private set; }

	public PlatformDutyPosInfo(int posId, bool isUnlock, int cardId)
	{
		PosId = posId;
		IsUnlock = isUnlock;
		CardId = cardId;
	}

	public void SetIsUnlock(bool isUnlock)
	{
		IsUnlock = isUnlock;
	}

	public void SetCardData(int cardId)
	{
		CardId = cardId;
	}
}
