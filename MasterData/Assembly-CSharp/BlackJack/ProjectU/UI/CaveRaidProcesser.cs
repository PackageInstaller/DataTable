using System;

namespace BlackJack.ProjectU.UI;

public abstract class CaveRaidProcesser
{
	protected CaveRaidProcesserContext m_context;

	protected Action m_actionOnEnd;

	public CaveRaidSceneTask sceneTask => m_context.sceneTask;

	public CaveRaidScrollUITask uiTask => m_context.uiTask;

	public bool isSkipping => m_context.isSkipping;

	public void Start(CaveRaidProcesserContext _1, Action _1)
	{
		m_context = _1;
		m_actionOnEnd = _1;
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

	public void Continue(object _1)
	{
		OnContinue(_1);
	}

	protected virtual void OnStart()
	{
	}

	protected virtual void OnContinue(object _1)
	{
	}

	protected void StopSkip(bool _1 = false)
	{
		if (m_context.isSkipping && (!m_context.needShowBattleReward | _1))
		{
			m_context.needShowBattleReward = false;
			m_context.collection = null;
			m_context.isSkipping = false;
			LoadingUITask.StopLoadingUITask();
		}
	}
}
