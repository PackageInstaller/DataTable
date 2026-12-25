using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class GuildBattleEntityAttackInfo : GuildBattleEntityInfoBase
{
	public GuildBattleAttackIndexInfo AttackIndexInfo = new GuildBattleAttackIndexInfo();

	public void _0024vjb(DateTime p1, ulong p2, string p3, string p4)
	{
		AttackIndexInfo._0024Wjb(p2, p3, p4);
	}

	public void _0024Vjb(bool p1, ulong p2 = 0uL, List<int> p3 = null, HashSet<int> p4 = null)
	{
		AttackIndexInfo._0024xjb(p1, p2, p3, p4);
	}
}
