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

	public SoulStonePackViewInfo(string p1, int p2, SoulItemInfo[] p3, int[] p4, bool p5, bool p6)
	{
		m_soulStonePackName = p1;
		m_soulStonePackInsId = p2;
		m_soulStones = p3;
		m_hostCharIds = p4;
		m_isInFormation = p5;
		m_isInUse = p6;
	}
}
