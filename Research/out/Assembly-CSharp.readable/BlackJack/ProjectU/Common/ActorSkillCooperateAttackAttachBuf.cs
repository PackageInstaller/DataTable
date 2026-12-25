using System.Collections.Generic;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common;

public class ActorSkillCooperateAttackAttachBuf : ActorSkillCooperateAttackBase
{
	public ActorSkillCooperateAttackAttachBuf(ConfigDataSkillInfo p1, ISkillEnv p2)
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
		bool p4 = !flag;
		_0024zEA(p1, p2, p3, p4);
		_0024YEA();
	}

	protected void _0024YEA()
	{
		RepeatedField<int> funcParams = m_conf.FuncParams;
		if (funcParams.Count <= 5 || funcParams.Count % 2 != 1)
		{
			return;
		}
		BattleActorChar battleActorChar = (BattleActorChar)m_env._0024ERC()._0024kEd();
		for (int i = 5; i < funcParams.Count; i += 2)
		{
			int p = funcParams.get_Item(i);
			int p2 = funcParams.get_Item(i + 1);
			if (ActorBufTargetFilter._0024vx(m_charOwner, battleActorChar, p, null))
			{
				battleActorChar._0024AHC(p2, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
			}
		}
	}
}
