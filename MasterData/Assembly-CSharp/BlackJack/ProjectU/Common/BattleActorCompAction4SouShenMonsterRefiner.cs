namespace BlackJack.ProjectU.Common;

public class BattleActorCompAction4SouShenMonsterRefiner : BattleActorCompAction
{
	public BattleActorCompAction4SouShenMonsterRefiner(IBattleActorCharCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024mjC()
	{
		return true;
	}

	public override bool _0024MjC()
	{
		return false;
	}

	public override bool _0024zGC(bool _1 = true)
	{
		return false;
	}

	public override void _0024drC()
	{
	}

	public override void _0024DrC(bool _1)
	{
		m_env._0024jfd(null);
		m_env._0024kfd(null);
		m_env._0024Udd()._0024oyA();
		if (m_activeSkillId.HasValue)
		{
			m_env._0024Udd().ActiveSkill = m_compSkill._0024thC(m_activeSkillId.Value);
			m_env._0024Udd().ActionInitiatorActiveSkill = m_compSkill._0024thC(m_activeSkillId.Value);
		}
		m_env._0024Udd().ActionInitiator = m_owner as BattleActorChar;
		m_env._0024Udd().CurStage = BattleActionStage.PreActionExec;
	}

	public override void _0024YQC(int _1)
	{
	}

	public override void _0024ZQC(bool _1)
	{
		m_env._0024Udd().CurStage = BattleActionStage.ActionEnd;
		m_env._0024ODd((BattleActorChar)m_owner);
	}

	public void _0024jz()
	{
		m_env._0024Udd()._0024oyA();
		m_env._0024jfd(null);
		m_env._0024kfd(null);
	}
}
