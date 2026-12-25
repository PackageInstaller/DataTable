using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleRecordSixXuanXuExtraInfo : BattleRecordExtraInfo
{
	public int m_entryId;

	public int m_levelId;

	public List<int> m_talismanIds = new List<int>();

	public override int _0024Gid()
	{
		return 8;
	}
}
