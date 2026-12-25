using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class DetachBufProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		ActionProcessDetachBuf actionProcessDetachBuf = m_actionProcess as ActionProcessDetachBuf;
		int num = actionProcessDetachBuf.m_owner._0024wgC();
		SceneActorBase sceneActorBase = BattleSceneActorManager.Instance.GetSceneActor(num) as BattleSceneActor;
		if (sceneActorBase == null)
		{
			sceneActorBase = BattleSceneActorManager.Instance.GetSceneActor(num) as BattleSceneFacilitie;
		}
		if (sceneActorBase == null)
		{
			End();
			return;
		}
		if (ConfigDataLoader.Instance.GetConfigDataActorBufInfo(actionProcessDetachBuf.m_bufId) == null)
		{
			Debug.LogError("[ERROR] buffId在表里不存在 " + actionProcessDetachBuf.m_bufId);
			End();
			return;
		}
		BattleActorInfoManager.Instance.DetachBuf(num, actionProcessDetachBuf.m_bufInstanceId, actionProcessDetachBuf.m_bufId);
		Singleton<EventManager>.Instance._0024COb(EventID.SceneDetachActorBuf, num, actionProcessDetachBuf.m_bufInstanceId, actionProcessDetachBuf.m_bufId);
		Singleton<EventManager>.Instance._0024cOb(EventID.SceneActorBufDisableByNoSensation, num, actionProcessDetachBuf.m_disabledByNoSensationBufInstanceIdList);
		Singleton<EventManager>.Instance._0024BOb(EventID.UIDetachActorBuf, num);
		BattleSceneActor battleSceneActor = sceneActorBase as BattleSceneActor;
		if (battleSceneActor != null)
		{
			battleSceneActor.TryUpdateActorBuffState();
		}
		End();
	}
}
