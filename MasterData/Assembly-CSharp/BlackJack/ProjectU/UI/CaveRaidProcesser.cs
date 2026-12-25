using System;

namespace BlackJack.ProjectU.UI;

public abstract class CaveRaidProcesser
{
	protected CaveRaidProcesserContext m_context;

	protected Action m_actionOnEnd;

	public CaveRaidSceneTask sceneTask => m_context.sceneTask;

	public CaveRaidScrollUITask uiTask => m_context.uiTask;

	public bool isSkipping => m_context.isSkipping;

	public void Start(CaveRaidProcesserContext p1, Action p2)
	{
		m_context = p1;
		m_actionOnEnd = p2;
		OnStart();
	}

	public void End()
	{
		if (m_actionOnEnd != null)
		{
			Action actionOnEnd = m_actionOnEnd;
			m_actionOnEnd = null;
			actionOnEnd();
		}
	}

	public void Continue(object p1)
	{
		OnContinue(p1);
	}

	protected virtual void OnStart()
	{
	}

	protected virtual void OnContinue(object p1)
	{
	}

	protected void StopSkip(bool p1 = false)
	{
		if (m_context.isSkipping && (!m_context.needShowBattleReward | p1))
		{
			m_context.needShowBattleReward = false;
			m_context.collection = null;
			m_context.isSkipping = false;
			LoadingUITask.StopLoadingUITask();
		}
	}
}
