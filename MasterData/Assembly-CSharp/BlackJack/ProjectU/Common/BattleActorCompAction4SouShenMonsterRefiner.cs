namespace BlackJack.ProjectU.Common;

public class BattleActorCompAction4SouShenMonsterRefiner : BattleActorCompAction
{
	public BattleActorCompAction4SouShenMonsterRefiner(IBattleActorCharCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024qEC()
	{
		return true;
	}

	public override bool _0024QEC()
	{
		return false;
	}

	public override bool _0024DCC(bool _1 = true)
	{
		return false;
	}

	public override void _0024GMC()
	{
	}

	public override void _0024hMC(bool _1)
	{
		m_env._0024hAd(null);
		m_env._0024iAd(null);
		m_env._0024SYC()._0024MyA();
		if (m_activeSkillId.HasValue)
		{
			m_env._0024SYC().ActiveSkill = m_compSkill._0024XCC(m_activeSkillId.Value);
			m_env._0024SYC().ActionInitiatorActiveSkill = m_compSkill._0024XCC(m_activeSkillId.Value);
		}
		m_env._0024SYC().ActionInitiator = m_owner as BattleActorChar;
		m_env._0024SYC().CurStage = BattleActionStage.PreActionExec;
	}

	public override void _0024cMC(int _1)
	{
	}

	public override void _0024dMC(bool _1)
	{
		m_env._0024SYC().CurStage = BattleActionStage.ActionEnd;
		m_env._0024MzC((BattleActorChar)m_owner);
	}

	public void _0024Kz()
	{
		m_env._0024SYC()._0024MyA();
		m_env._0024hAd(null);
		m_env._0024iAd(null);
	}
}
