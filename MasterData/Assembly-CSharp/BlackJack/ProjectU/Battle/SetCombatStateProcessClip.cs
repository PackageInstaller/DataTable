using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class SetCombatStateProcessClip : ProcessClip
{
	public List<int> m_actors = new List<int>();

	public bool m_switch2Combat;

	public SceneActorMaterialHandle.Switch2CombatState m_switch2CombatState;

	public override bool canStart => !isInstant;

	public override void OnRelease()
	{
		base.OnRelease();
		m_actors.Clear();
	}

	public static SetCombatStateProcessClip Create(SceneActorMaterialHandle.Switch2CombatState _1, params int[] _1)
	{
		SetCombatStateProcessClip setCombatStateProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<SetCombatStateProcessClip>();
		setCombatStateProcessClip.m_switch2CombatState = _1;
		setCombatStateProcessClip.m_actors.AddRange(_1);
		return setCombatStateProcessClip;
	}

	public static SetCombatStateProcessClip Create(SceneActorMaterialHandle.Switch2CombatState _1, List<int> _1)
	{
		SetCombatStateProcessClip setCombatStateProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<SetCombatStateProcessClip>();
		setCombatStateProcessClip.m_switch2CombatState = _1;
		setCombatStateProcessClip.m_actors.AddRange(_1);
		return setCombatStateProcessClip;
	}

	protected override void OnStartClip()
	{
		foreach (int actor in m_actors)
		{
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(actor);
			if (sceneActor != null)
			{
				sceneActor.SceneActorMaterialHandle.IsSwitch2Combat = m_switch2CombatState;
			}
		}
		Singleton<EventManager>.Instance._0024sNb<BattleActorInfo>(EventID.BattleFocusActor, null);
		End();
	}
}
