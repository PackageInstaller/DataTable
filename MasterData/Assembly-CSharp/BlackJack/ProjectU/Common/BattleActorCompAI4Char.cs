using BlackJack.ConfigData;
using ProjectU.BT;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompAI4Char : BattleActorCompAI, IBattleActorCompAI4Char, IBattleActorCompAI, IBattleActorComp, ICommonActorComp, IBattleActorAI, IAIAgent, ICastSkillAIAgent, IPredictSkillAIAgent, IBattleActorAI4Char
{
	private IBattleActorCompSkill4Char _0024ZN;

	public BattleActorCompAI4Char(IBattleActorCompOwner p1, string p2)
		: base(p1, p2)
	{
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		m_compAction = ((IBattleActorCharCompOwner)m_owner)._0024ntC();
		m_compCharCtx = ((IBattleActorCharCompOwner)m_owner)._0024JtC();
		m_compCmdExec = ((IBattleActorCharCompOwner)m_owner)._0024mtC();
		m_compMoveable = ((IBattleActorCharCompOwner)m_owner)._0024KtC();
		_0024ZN = ((IBattleActorCharCompOwner)m_owner)._0024ltC();
		return true;
	}

	protected override void _0024JsC()
	{
		if (string.IsNullOrEmpty(m_initBtName))
		{
			m_initBtName = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(m_compBasicCommon._0024IJC()).DefaultBtName;
			if (string.IsNullOrEmpty(m_initBtName))
			{
				base._0024JsC();
			}
		}
	}

	protected override void _0024ksC()
	{
		base._0024ksC();
		_0024BAA(_0024ZN._0024MJC());
	}
}
