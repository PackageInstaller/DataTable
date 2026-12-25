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

	public void Init(MapStateMachine p1, Action p2, Action p3, Action p4)
	{
		m_stateMachine = p1;
		onEnterEvent = p2;
		onUpdateEvent = p3;
		onExitEvent = p4;
	}

	public void Init(MapStateMachine p1)
	{
		m_stateMachine = p1;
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

	public void SetParam(string p1, object p2)
	{
		m_param.SetParam(p1, p2);
	}
}
