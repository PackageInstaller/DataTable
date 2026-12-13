using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using BlackJack.Utils;

namespace BlackJack.ProjectU.UI;

public class MapBaseState : EasyState
{
	protected MapStateMachine m_stateMachine;

	public readonly TinyCorutineHelper m_corutineHelper = new TinyCorutineHelper();

	protected WorldMapOrEnterBattleState m_state;

	protected ParamContent m_param = new ParamContent();

	protected ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public WorldMapOrEnterBattleState state => m_state;

	public void Init(MapStateMachine _1, Action _1, Action _1, Action _1)
	{
		m_stateMachine = _1;
		onEnterEvent = _1;
		onUpdateEvent = _1;
		onExitEvent = _1;
	}

	public void Init(MapStateMachine _1)
	{
		m_stateMachine = _1;
	}

	public override void OnUpdate()
	{
		m_corutineHelper.Tick();
		base.OnUpdate();
	}

	public override void OnExit()
	{
		if (m_corutineHelper.GetCount() > 0)
		{
			m_corutineHelper.CancelAll();
			m_corutineHelper.Tick();
		}
		m_param.Clear();
		base.OnExit();
	}

	public void SetParam(string _1, object _1)
	{
		m_param.SetParam(_1, _1);
	}
}
