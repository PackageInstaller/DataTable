using BlackJack.ConfigData;
using ProjectU.BT;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompAI4Char : BattleActorCompAI, IBattleActorCompAI4Char, IBattleActorCompAI, IBattleActorComp, ICommonActorComp, IBattleActorAI, IAIAgent, ICastSkillAIAgent, IPredictSkillAIAgent, IBattleActorAI4Char
{
	private IBattleActorCompSkill4Char _0024uN;

	public BattleActorCompAI4Char(IBattleActorCompOwner _1, string _1)
		: base(_1, _1)
	{
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		m_compAction = ((IBattleActorCharCompOwner)m_owner)._0024OsC();
		m_compCharCtx = ((IBattleActorCharCompOwner)m_owner)._0024lsC();
		m_compCmdExec = ((IBattleActorCharCompOwner)m_owner)._0024NsC();
		m_compMoveable = ((IBattleActorCharCompOwner)m_owner)._0024msC();
		_0024uN = ((IBattleActorCharCompOwner)m_owner)._0024MsC();
		return true;
	}

	protected override void _0024lrC()
	{
		if (string.IsNullOrEmpty(m_initBtName))
		{
			m_initBtName = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(m_compBasicCommon._0024MIC()).DefaultBtName;
			if (string.IsNullOrEmpty(m_initBtName))
			{
				base._0024lrC();
			}
		}
	}

	protected override void _0024LrC()
	{
		base._0024LrC();
		_0024XaA(_0024uN._0024QIC());
	}
}
