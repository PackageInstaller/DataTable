using System.Collections.Generic;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common;

public class ActorSkillCooperateAttackAttachBuf : ActorSkillCooperateAttackBase
{
	public ActorSkillCooperateAttackAttachBuf(ConfigDataSkillInfo _1, ISkillEnv _1)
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
		bool flag2 = !flag;
		_0024uEA(_1, _1, _1, flag2);
		_0024TEA();
	}

	protected void _0024TEA()
	{
		RepeatedField<int> funcParams = m_conf.FuncParams;
		if (funcParams.Count <= 5 || funcParams.Count % 2 != 1)
		{
			return;
		}
		BattleActorChar battleActorChar = (BattleActorChar)m_env._0024gQC()._0024iDd();
		for (int i = 5; i < funcParams.Count; i += 2)
		{
			int num = funcParams.get_Item(i);
			int num2 = funcParams.get_Item(i + 1);
			if (ActorBufTargetFilter._0024vT(m_charOwner, battleActorChar, num, null))
			{
				battleActorChar._0024EGC(num2, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
			}
		}
	}
}
