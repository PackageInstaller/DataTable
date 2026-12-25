using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class CombatFlowCombatEndProcessClip : ProcessClip
{
	public List<int> actorList;

	public bool isScenePerform;

	public bool isLastSkillInPipeLine;

	public static CombatFlowCombatEndProcessClip Create(List<int> p1, bool p2, bool p3)
	{
		CombatFlowCombatEndProcessClip combatFlowCombatEndProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<CombatFlowCombatEndProcessClip>();
		combatFlowCombatEndProcessClip.actorList = p1;
		combatFlowCombatEndProcessClip.isScenePerform = p2;
		combatFlowCombatEndProcessClip.isLastSkillInPipeLine = p3;
		return combatFlowCombatEndProcessClip;
	}

	protected override void OnStartClip()
	{
		if (!isScenePerform)
		{
			foreach (int actor in actorList)
			{
				SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(actor);
				if (!(sceneActor == null))
				{
					sceneActor.SetAnimatorTrigger("NormalIdleTrigger");
				}
			}
		}
		Singleton<EventManager>.Instance._0024cOb(EventID.CombatFlow_OnCombatEnd, actorList, isLastSkillInPipeLine);
		End();
	}
}
