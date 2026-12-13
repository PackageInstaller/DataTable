using BlackJack.ConfigData;
using ProjectU.BT;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompAI4Char : BattleActorCompAI, IBattleActorCompAI4Char, IBattleActorCompAI, IBattleActorComp, ICommonActorComp, IBattleActorAI, IAIAgent, ICastSkillAIAgent, IPredictSkillAIAgent, IBattleActorAI4Char
{
	private IBattleActorCompSkill4Char _0024YN;

	public BattleActorCompAI4Char(IBattleActorCompOwner _1, string _1)
		: base(_1, _1)
	{
	}

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		m_compAction = ((IBattleActorCharCompOwner)m_owner)._0024RNC();
		m_compCharCtx = ((IBattleActorCharCompOwner)m_owner)._0024oNC();
		m_compCmdExec = ((IBattleActorCharCompOwner)m_owner)._0024QNC();
		m_compMoveable = ((IBattleActorCharCompOwner)m_owner)._0024pNC();
		_0024YN = ((IBattleActorCharCompOwner)m_owner)._0024PNC();
		return true;
	}

	protected override void _0024OMC()
	{
		if (string.IsNullOrEmpty(m_initBtName))
		{
			m_initBtName = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(m_compBasicCommon._0024QeC()).DefaultBtName;
			if (string.IsNullOrEmpty(m_initBtName))
			{
				base._0024OMC();
			}
		}
	}

	protected override void _0024pMC()
	{
		base._0024pMC();
		_0024zaA(_0024YN._0024UeC());
	}
}
