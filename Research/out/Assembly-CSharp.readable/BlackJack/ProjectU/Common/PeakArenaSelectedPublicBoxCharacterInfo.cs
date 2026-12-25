namespace BlackJack.ProjectU.Common;

public class PeakArenaSelectedPublicBoxCharacterInfo
{
	public string UserId;

	public CharInstanceInfo CharInstance;

	public PeakArenaSelectedPublicBoxCharacterInfo _0024Gkb()
	{
		return new PeakArenaSelectedPublicBoxCharacterInfo
		{
			UserId = UserId,
			CharInstance = CharInstance._0024tgb()
		};
	}

	public bool _0024hkb(PeakArenaSelectedPublicBoxCharacterInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (UserId != p1.UserId || CharInstance.m_charId != p1.CharInstance.m_charId)
		{
			return true;
		}
		return false;
	}
}
