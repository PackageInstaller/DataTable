using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class ExecuteDeadActorProcessClip : ProcessClip
{
	private bool m_needClear;

	private bool m_hasDeadActor;

	public static ExecuteDeadActorProcessClip Create(bool _1 = false)
	{
		ExecuteDeadActorProcessClip executeDeadActorProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ExecuteDeadActorProcessClip>();
		executeDeadActorProcessClip.m_needClear = _1;
		return executeDeadActorProcessClip;
	}

	protected override void OnStartClip()
	{
		if (BattleSceneActorManager.Instance == null)
		{
			End();
			return;
		}
		m_hasDeadActor = BattleSceneActorManager.Instance.ExecuteDeadList(isInstant, out var _);
		if (m_needClear)
		{
			BattleSceneActorManager.Instance.ClearDeadList(_1: false);
		}
		CheckAndEnd();
	}

	protected override void OnUpdate(float _1)
	{
		base.OnUpdate(_1);
		CheckAndEnd();
	}

	private void CheckAndEnd()
	{
		if (BattleSceneActorManager.Instance == null)
		{
			End();
		}
		else if (BattleSceneActorManager.Instance.CheckAllDeadExecuteOver())
		{
			End();
		}
	}
}
