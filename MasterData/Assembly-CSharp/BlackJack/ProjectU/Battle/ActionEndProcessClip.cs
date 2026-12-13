using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class ActionEndProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		int num = m_actionProcess.m_owner._0024AFC();
		Singleton<EventManager>.Instance._0024vNb(EventID.CombatFlow_OnActionEnd);
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(num);
		if (sceneActor != null && sceneActor.SceneActorMaterialHandle != null)
		{
			if (m_actionProcess.m_owner is BattleActorChar battleActorChar)
			{
				BattleBase mainBattle = BattleStaticVar.mainBattle;
				BattleActorBase battleActorBase = null;
				if (mainBattle != null)
				{
					battleActorBase = mainBattle._0024Tdd(battleActorChar._0024AFC());
				}
				if (battleActorChar._0024MIC() == sceneActor.CharacterId && battleActorBase == battleActorChar)
				{
					sceneActor.SceneActorMaterialHandle.IsActionEnd = true;
				}
			}
			else
			{
				sceneActor.SceneActorMaterialHandle.IsActionEnd = true;
			}
		}
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(num);
		if (actor != null)
		{
			actor._0024ktb();
			actor._0024QTb();
			Singleton<EventManager>.Instance._0024VNb(EventID.UIAttachActorBuf, num);
		}
		if (!BattleLocalManager.Instance.IsReplaying && !BattleStaticVar.isOnlineBattle)
		{
			BattleLocalManager.Instance.Save2Local();
		}
		Singleton<EventManager>.Instance._0024VNb(EventID.CombatFlow_OnActorActionEnd, num);
		End();
	}
}
