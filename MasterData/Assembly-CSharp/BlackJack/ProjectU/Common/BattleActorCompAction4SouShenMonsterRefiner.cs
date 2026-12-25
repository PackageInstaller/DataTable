namespace BlackJack.ProjectU.Common;

public class BattleActorCompAction4SouShenMonsterRefiner : BattleActorCompAction
{
	public BattleActorCompAction4SouShenMonsterRefiner(IBattleActorCharCompOwner p1)
		: base(p1)
	{
	}

	public override bool _0024ikC()
	{
		return true;
	}

	public override bool _0024IkC()
	{
		return false;
	}

	public override bool _0024vHC(bool p1 = true)
	{
		return false;
	}

	public override void _0024BsC()
	{
	}

	public override void _0024csC(bool p1)
	{
		m_env._0024lgd(null);
		m_env._0024mgd(null);
		m_env._0024Wed()._0024iYA();
		if (m_activeSkillId.HasValue)
		{
			m_env._0024Wed().ActiveSkill = m_compSkill._0024piC(m_activeSkillId.Value);
			m_env._0024Wed().ActionInitiatorActiveSkill = m_compSkill._0024piC(m_activeSkillId.Value);
		}
		m_env._0024Wed().ActionInitiator = m_owner as BattleActorChar;
		m_env._0024Wed().CurStage = BattleActionStage.PreActionExec;
	}

	public override void _0024xRC(int p1)
	{
	}

	public override void _0024yRC(bool p1)
	{
		m_env._0024Wed().CurStage = BattleActionStage.ActionEnd;
		m_env._0024QEd((BattleActorChar)m_owner);
	}

	public void _0024nz()
	{
		m_env._0024Wed()._0024iYA();
		m_env._0024lgd(null);
		m_env._0024mgd(null);
	}
}
