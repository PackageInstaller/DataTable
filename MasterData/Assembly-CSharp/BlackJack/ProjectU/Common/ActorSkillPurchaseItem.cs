using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class ActorSkillPurchaseItem : ActorSkillBase
{
	public ActorSkillPurchaseItem(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	public override bool _0024FoC(out int _1, List<int> _1 = null)
	{
		if (!base._0024FoC(out _1, _1))
		{
			return false;
		}
		if (_1 != null && _1.Count > 0 && !m_env._0024JmC()._0024rAd(m_owner, _1, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	protected override void _0024UoC()
	{
	}

	protected override void _0024IoC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		if (!m_env._0024JmC()._0024RAd(m_owner, _1, out var _2))
		{
			DebugUtility._0024Pdb("DoPurchaseItemsInBattle failed, actor:{0}, skill:{1}, errCode:{2}, param:{3}", m_owner._0024EbC(), _0024AoC(), _2, _1.ToString(','));
		}
	}
}
