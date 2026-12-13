using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SoulStonePackViewInfo
{
	public string m_soulStonePackName;

	public int m_soulStonePackInsId;

	public SoulItemInfo[] m_soulStones;

	public int[] m_hostCharIds;

	public bool m_isInFormation;

	public bool m_isInUse;

	public SoulStonePackViewInfo(string _1, int _1, SoulItemInfo[] _1, int[] _1, bool _1, bool _1)
	{
		m_soulStonePackName = _1;
		m_soulStonePackInsId = _1;
		m_soulStones = _1;
		m_hostCharIds = _1;
		m_isInFormation = _1;
		m_isInUse = _1;
	}
}
