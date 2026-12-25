using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class ActorSkillPurchaseItem : ActorSkillBase
{
	public ActorSkillPurchaseItem(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
	}

	public override bool _0024bTC(out int p1, List<int> p2 = null)
	{
		if (!base._0024bTC(out p1, p2))
		{
			return false;
		}
		if (p2 != null && p2.Count > 0 && !m_env._0024ERC()._0024vgd(m_owner, p2, out p1))
		{
			return false;
		}
		p1 = 0;
		return true;
	}

	protected override void _0024rTC()
	{
	}

	protected override void _0024eTC(BattleGrid p1, bool p2 = false, List<int> p3 = null)
	{
		if (!m_env._0024ERC()._0024Vgd(m_owner, p3, out var p4))
		{
			DebugUtility._0024WDb("DoPurchaseItemsInBattle failed, actor:{0}, skill:{1}, errCode:{2}, param:{3}", m_owner._0024wgC(), _0024wtC(), p4, p3.ToString(','));
		}
	}
}
