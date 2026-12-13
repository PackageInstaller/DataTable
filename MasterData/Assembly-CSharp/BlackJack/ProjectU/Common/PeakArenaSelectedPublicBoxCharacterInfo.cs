namespace BlackJack.ProjectU.Common;

public class PeakArenaSelectedPublicBoxCharacterInfo
{
	public string UserId;

	public CharInstanceInfo CharInstance;

	public PeakArenaSelectedPublicBoxCharacterInfo _0024AJb()
	{
		return new PeakArenaSelectedPublicBoxCharacterInfo
		{
			UserId = UserId,
			CharInstance = CharInstance._0024nFb()
		};
	}

	public bool _0024bJb(PeakArenaSelectedPublicBoxCharacterInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (UserId != _1.UserId || CharInstance.m_charId != _1.CharInstance.m_charId)
		{
			return true;
		}
		return false;
	}
}
