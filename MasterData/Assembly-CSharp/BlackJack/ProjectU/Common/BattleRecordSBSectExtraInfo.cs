using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleRecordSBSectExtraInfo : BattleRecordExtraInfo
{
	public List<SBSectDefenceOrganInfo> m_defenceOrgans = new List<SBSectDefenceOrganInfo>();

	public override int _0024Ehd()
	{
		return 2;
	}
}
