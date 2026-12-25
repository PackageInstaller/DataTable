using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufExclusiveCooperateDefend : ActorBufCooperateDefend
{
	public ActorBufExclusiveCooperateDefend(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		int num = _0024MO();
		if (num > 0)
		{
			ActorBufTriggerHelper._0024zu(m_owner, num, 1, -1, BufSrcType.BuffApply, m_owner, null, this);
		}
		ActorSkillBase activeSkill = m_owner._0024ghC().ActiveSkill;
		if (activeSkill == null)
		{
			return;
		}
		BattleActorChar battleActorChar = activeSkill._0024QDA();
		if (battleActorChar != null)
		{
			num = _0024mO();
			if (num > 0)
			{
				ActorBufTriggerHelper._0024zu(battleActorChar, num, 1, -1, BufSrcType.BuffApply, m_owner, null, this);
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

	protected override BattleActorChar _0024tLC()
	{
		return m_srcActorChar;
	}
}
