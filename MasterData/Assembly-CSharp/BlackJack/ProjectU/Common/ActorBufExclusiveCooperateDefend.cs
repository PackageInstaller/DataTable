using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufExclusiveCooperateDefend : ActorBufCooperateDefend
{
	public ActorBufExclusiveCooperateDefend(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024ikC()
	{
		int num = _0024MO();
		if (num > 0)
		{
			ActorBufTriggerHelper._0024Xu(m_owner, num, 1, -1, BufSrcType.BuffApply, m_owner, null, this);
		}
		ActorSkillBase activeSkill = m_owner._0024kgC().ActiveSkill;
		if (activeSkill == null)
		{
			return;
		}
		BattleActorChar battleActorChar = activeSkill._0024mDA();
		if (battleActorChar != null)
		{
			num = _0024mO();
			if (num > 0)
			{
				ActorBufTriggerHelper._0024Xu(battleActorChar, num, 1, -1, BufSrcType.BuffApply, m_owner, null, this);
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

	protected override BattleActorChar _0024VKC()
	{
		return m_srcActorChar;
	}
}
