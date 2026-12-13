using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillCooperateAttackHitAndAttachBufBefore : ActorSkillCooperateAttackBase
{
	public ActorSkillCooperateAttackHitAndAttachBufBefore(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override void _0024FSC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		bool flag = false;
		if (_1 != null && _1.Count > 0)
		{
			flag = _1.get_Item(0) > 0;
		}
		if (flag)
		{
			_0024RDA();
			_0024uEA(_1, _1, _1, _1: true, _0024vEA(), _0024VEA());
		}
		else
		{
			_0024UEA(_1, _1, _1, _1: true, _1: true, _0024wEA());
		}
	}

	protected bool _0024vEA()
	{
		if (m_conf.FuncParams.Count > 5)
		{
			return m_conf.FuncParams.get_Item(5) > 0;
		}
		return true;
	}

	protected int _0024VEA()
	{
		if (m_conf.FuncParams.Count > 6)
		{
			return m_conf.FuncParams.get_Item(6);
		}
		return 0;
	}

	protected int _0024wEA()
	{
		if (m_conf.FuncParams.Count > 7)
		{
			return m_conf.FuncParams.get_Item(7);
		}
		return 0;
	}
}
