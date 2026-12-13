namespace BlackJack.ProjectU.Common;

public class BanPickSimpleCharInfo
{
	public CharInstanceInfoType m_charType;

	public int m_charId;

	public int m_star;

	public int m_level;

	public int m_currentSkin;

	public static BanPickSimpleCharInfo _0024UDb(CharInstanceInfo _1, CharInstanceInfoType _1)
	{
		return new BanPickSimpleCharInfo
		{
			m_charType = _1,
			m_charId = _1.m_charId,
			m_star = _1.m_star,
			m_level = _1.m_level,
			m_currentSkin = _1.m_currentSkin
		};
	}
}
