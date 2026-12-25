using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BanPickInfo
{
	public string m_playerCtxKey;

	public int m_banPickType;

	public int m_round;

	public List<int> m_targetIds = new List<int>();
}
