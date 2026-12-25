using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.WorldMap;

public abstract class WorldMapStepActionBase
{
	protected HappeningStep m_setp;

	protected ParamContent m_param = new ParamContent();

	protected Action<WorldMapStepActionBase> m_actionOnEnd;

	protected HappeningManager m_happeningManager;

	public HappeningStep Step => m_setp;

	protected ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public WorldMapStepActionBase()
	{
		m_setp = HappeningStep.None;
	}

	public void SetParam(string p1, object p2)
	{
		m_param.SetParam(p1, p2);
	}

	public T GetClassParam<T>(string p1) where T : class
	{
		return m_param.GetClassParam<T>(p1);
	}

	public T GetStructParam<T>(string p1) where T : struct
	{
		return m_param.GetStructParam<T>(p1);
	}

	public void ClearParam()
	{
		m_param.Clear();
	}

	public void Start(HappeningManager p1, Action<WorldMapStepActionBase> p2)
	{
		m_happeningManager = p1;
		m_actionOnEnd = p2;
		OnStart();
	}

	protected abstract void OnStart();

	public void End()
	{
		if (m_actionOnEnd != null)
		{
			m_actionOnEnd(this);
		}
		OnEnd();
		ClearParam();
	}

	protected virtual void OnEnd()
	{
	}
}
