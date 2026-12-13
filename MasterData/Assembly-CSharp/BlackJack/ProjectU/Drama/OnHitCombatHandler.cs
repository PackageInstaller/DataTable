using System;

namespace BlackJack.ProjectU.Drama;

public abstract class OnHitCombatHandler : OnHitBaseHandler
{
	protected bool m_isFirstHit;

	protected bool m_isLastHit;

	protected int m_curHit;

	public Func<int, bool> funcOnCheckFirstHit;

	public Func<int, bool> funcOnCheckLastHit;

	public Func<int, int> funcOnGetCurrentHit;

	public OnHitCombatHandler(DramaBase _1)
		: base(_1)
	{
	}

	public override void OnStart()
	{
		base.OnStart();
		m_isFirstHit = funcOnCheckFirstHit(targetId);
		m_isLastHit = funcOnCheckLastHit(targetId);
		m_curHit = funcOnGetCurrentHit(targetId);
	}

	protected bool CheckCurrentHit()
	{
		return m_curHit == funcOnGetCurrentHit(targetId) - 1;
	}
}
