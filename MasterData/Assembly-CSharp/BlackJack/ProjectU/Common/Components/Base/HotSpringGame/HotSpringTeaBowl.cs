using System.Runtime.CompilerServices;
using FixMath.NET;

namespace BlackJack.ProjectU.Common.Components.Base.HotSpringGame;

public class HotSpringTeaBowl
{
	public enum State
	{
		Idle,
		Burning
	}

	[CompilerGenerated]
	private GameInstance _0024Tub;

	public State m_state;

	public Fix64 m_burningFrames;

	public Fix64 m_maxBurningFrames;

	public TeaCup m_burningTeaCup;

	public TeaCup m_finishTeaCup;

	public GameInstance m_gameInstance
	{
		[CompilerGenerated]
		get
		{
			return _0024Tub;
		}
		[CompilerGenerated]
		private set
		{
			_0024Tub = value;
		}
	}

	public Fix64 m_teaBurnProgress => m_burningFrames / m_maxBurningFrames;

	public void _0024SXc(GameInstance p1)
	{
		m_gameInstance = p1;
		m_burningFrames = new Fix64(0);
		Fix64 fix = new Fix64(p1.m_gameContext.m_gameConfig.TeaInfusionMillSeconds) / new Fix64(1000);
		m_maxBurningFrames = fix * new Fix64(p1.m_gameContext.m_frameCountOneSecond);
		m_state = State.Idle;
	}

	public void _0024tXc()
	{
		if (m_state == State.Burning)
		{
			m_burningFrames += new Fix64(1);
			if (m_burningFrames >= m_maxBurningFrames)
			{
				m_state = State.Idle;
				m_finishTeaCup = m_burningTeaCup;
				m_burningTeaCup = null;
				m_finishTeaCup.m_state = TeaCup.State.Finished;
				TeaBurnFinishEvent teaBurnFinishEvent = m_gameInstance._0024Vxc<TeaBurnFinishEvent>();
				teaBurnFinishEvent.m_finishTeaCup = m_finishTeaCup;
				m_gameInstance._0024xxc(teaBurnFinishEvent);
			}
		}
	}

	public TeaCup _0024TXc()
	{
		if (m_finishTeaCup == null || m_finishTeaCup.m_state != TeaCup.State.Finished)
		{
			return null;
		}
		TeaCup finishTeaCup = m_finishTeaCup;
		m_finishTeaCup = null;
		return finishTeaCup;
	}

	public void _0024uXc(TeaCup p1)
	{
		if (p1 != null && p1.m_state == TeaCup.State.Init)
		{
			m_burningTeaCup = p1;
			m_state = State.Burning;
			p1.m_state = TeaCup.State.Burning;
			m_burningFrames = new Fix64(0);
		}
	}
}
