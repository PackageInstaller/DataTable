using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillCooperateAttackHitAndAttachBufBefore : ActorSkillCooperateAttackBase
{
	public ActorSkillCooperateAttackHitAndAttachBufBefore(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override void _0024IoC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		bool flag = false;
		if (_1 != null && _1.Count > 0)
		{
			flag = _1.get_Item(0) > 0;
		}
		if (flag)
		{
			_0024TDA();
			_0024wEA(_1, _1, _1, _1: true, _0024xEA(), _0024XEA());
		}
		else
		{
			_0024WEA(_1, _1, _1, _1: true, _1: true, _0024yEA());
		}
	}

	protected bool _0024xEA()
	{
		if (m_conf.FuncParams.Count > 5)
		{
			return m_conf.FuncParams.get_Item(5) > 0;
		}
		return true;
	}

	protected int _0024XEA()
	{
		if (m_conf.FuncParams.Count > 6)
		{
			return m_conf.FuncParams.get_Item(6);
		}
		return 0;
	}

	protected int _0024yEA()
	{
		if (m_conf.FuncParams.Count > 7)
		{
			return m_conf.FuncParams.get_Item(7);
		}
		return 0;
	}
}
