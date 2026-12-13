using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufExclusiveCooperateDefend : ActorBufCooperateDefend
{
	public ActorBufExclusiveCooperateDefend(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024LFC()
	{
		int num = _0024MO();
		if (num > 0)
		{
			ActorBufTriggerHelper._0024yu(m_owner, num, 1, -1, BufSrcType.BuffApply, m_owner, null, this);
		}
		ActorSkillBase activeSkill = m_owner._0024OBC().ActiveSkill;
		if (activeSkill == null)
		{
			return;
		}
		BattleActorChar battleActorChar = activeSkill._0024oDA();
		if (battleActorChar != null)
		{
			num = _0024mO();
			if (num > 0)
			{
				ActorBufTriggerHelper._0024yu(battleActorChar, num, 1, -1, BufSrcType.BuffApply, m_owner, null, this);
			}
		}
	}

	protected int _0024mO()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected int _0024MO()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected override BattleActorChar _0024zgC()
	{
		return m_srcActorChar;
	}
}
