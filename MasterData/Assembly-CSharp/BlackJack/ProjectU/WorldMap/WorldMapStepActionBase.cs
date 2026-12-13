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

	public void SetParam(string _1, object _1)
	{
		m_param.SetParam(_1, _1);
	}

	public T GetClassParam<T>(string _1) where T : class
	{
		return m_param.GetClassParam<T>(_1);
	}

	public T GetStructParam<T>(string _1) where T : struct
	{
		return m_param.GetStructParam<T>(_1);
	}

	public void ClearParam()
	{
		m_param.Clear();
	}

	public void Start(HappeningManager _1, Action<WorldMapStepActionBase> _1)
	{
		m_happeningManager = _1;
		m_actionOnEnd = _1;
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
