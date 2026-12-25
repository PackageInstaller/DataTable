using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillCooperateAttackHitAndAttachBufBefore : ActorSkillCooperateAttackBase
{
	public ActorSkillCooperateAttackHitAndAttachBufBefore(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
	}

	protected override void _0024eTC(BattleGrid p1, bool p2 = false, List<int> p3 = null)
	{
		bool flag = false;
		if (p3 != null && p3.Count > 0)
		{
			flag = p3.get_Item(0) > 0;
		}
		if (flag)
		{
			_0024wDA();
			_0024zEA(p1, p2, p3, p4: true, _0024afA(), _0024AfA());
		}
		else
		{
			_0024ZEA(p1, p2, p3, p4: true, p5: true, _0024bfA());
		}
	}

	protected bool _0024afA()
	{
		if (m_conf.FuncParams.Count > 5)
		{
			return m_conf.FuncParams.get_Item(5) > 0;
		}
		return true;
	}

	protected int _0024AfA()
	{
		if (m_conf.FuncParams.Count > 6)
		{
			return m_conf.FuncParams.get_Item(6);
		}
		return 0;
	}

	protected int _0024bfA()
	{
		if (m_conf.FuncParams.Count > 7)
		{
			return m_conf.FuncParams.get_Item(7);
		}
		return 0;
	}
}
