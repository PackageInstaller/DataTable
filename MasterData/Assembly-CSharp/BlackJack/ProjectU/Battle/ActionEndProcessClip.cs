using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class ActionEndProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		int num = m_actionProcess.m_owner._0024EbC();
		Singleton<EventManager>.Instance._0024RNb(EventID.CombatFlow_OnActionEnd);
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(num);
		if (sceneActor != null && sceneActor.SceneActorMaterialHandle != null)
		{
			if (m_actionProcess.m_owner is BattleActorChar battleActorChar)
			{
				BattleBase mainBattle = BattleStaticVar.mainBattle;
				BattleActorBase battleActorBase = null;
				if (mainBattle != null)
				{
					battleActorBase = mainBattle._0024RYC(battleActorChar._0024EbC());
				}
				if (battleActorChar._0024QeC() == sceneActor.CharacterId && battleActorBase == battleActorChar)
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
			actor._0024Ftb();
			actor._0024mTb();
			Singleton<EventManager>.Instance._0024sNb(EventID.UIAttachActorBuf, num);
		}
		if (!BattleLocalManager.Instance.IsReplaying && !BattleStaticVar.isOnlineBattle)
		{
			BattleLocalManager.Instance.Save2Local();
		}
		Singleton<EventManager>.Instance._0024sNb(EventID.CombatFlow_OnActorActionEnd, num);
		End();
	}
}
