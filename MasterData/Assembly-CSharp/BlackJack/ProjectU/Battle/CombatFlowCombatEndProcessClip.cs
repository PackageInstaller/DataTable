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

	public static CombatFlowCombatEndProcessClip Create(List<int> _1, bool _1, bool _1)
	{
		CombatFlowCombatEndProcessClip combatFlowCombatEndProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<CombatFlowCombatEndProcessClip>();
		combatFlowCombatEndProcessClip.actorList = _1;
		combatFlowCombatEndProcessClip.isScenePerform = _1;
		combatFlowCombatEndProcessClip.isLastSkillInPipeLine = _1;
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
		Singleton<EventManager>.Instance._0024wNb(EventID.CombatFlow_OnCombatEnd, actorList, isLastSkillInPipeLine);
		End();
	}
}
