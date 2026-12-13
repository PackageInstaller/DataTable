using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class GuildBattleEntityAttackInfo : GuildBattleEntityInfoBase
{
	public GuildBattleAttackIndexInfo AttackIndexInfo = new GuildBattleAttackIndexInfo();

	public void _0024MIb(DateTime _1, ulong _1, string _1, string _1)
	{
		AttackIndexInfo._0024oIb(_1, _1, _1);
	}

	public void _0024nIb(bool _1, ulong _1 = 0uL, List<int> _1 = null, HashSet<int> _1 = null)
	{
		AttackIndexInfo._0024OIb(_1, _1, _1, _1);
	}
}
