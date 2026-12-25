using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleRecordMajorBattleFieldExtraInfo : BattleRecordExtraInfo
{
	public int m_entryId;

	public int m_initialSupply;

	public int m_deputyCount;

	public int m_battleTurnSupplyCostDelta;

	public List<BattleNpcInitInfo> m_defendNpcInfos = new List<BattleNpcInitInfo>();

	public override int _0024Gid()
	{
		return 9;
	}
}
