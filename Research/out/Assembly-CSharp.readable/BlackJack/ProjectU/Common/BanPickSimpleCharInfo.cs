namespace BlackJack.ProjectU.Common;

public class BanPickSimpleCharInfo
{
	public CharInstanceInfoType m_charType;

	public int m_charId;

	public int m_star;

	public int m_level;

	public int m_currentSkin;

	public static BanPickSimpleCharInfo _0024BEb(CharInstanceInfo p1, CharInstanceInfoType p2)
	{
		return new BanPickSimpleCharInfo
		{
			m_charType = p2,
			m_charId = p1.m_charId,
			m_star = p1.m_star,
			m_level = p1.m_level,
			m_currentSkin = p1.m_currentSkin
		};
	}
}
