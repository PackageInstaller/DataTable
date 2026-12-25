using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class AttachBufProcessClip : ActionProcessClip
{
	public int skillId = -1;

	public bool skipWaitEffect;

	public AttackBaseProcessAdapter attackAdapter;

	protected override void OnStartClip()
	{
		if (!(m_actionProcess is ActionProcessAttachBuf actionProcessAttachBuf))
		{
			End();
			return;
		}
		int num = actionProcessAttachBuf.m_owner._0024wgC();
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
		BattleActorInfoManager.Instance.AttachActorBuf(num, actionProcessAttachBuf.m_bufInstanceId, actionProcessAttachBuf.m_bufId, actionProcessAttachBuf.m_bufLevel, actionProcessAttachBuf.m_lifeTime);
		int p = actionProcessAttachBuf.m_srcActor?._0024wgC() ?? 0;
		Singleton<EventManager>.Instance._0024COb(EventID.SceneAttachActorBuf, num, actionProcessAttachBuf.m_bufInstanceId, p);
		Singleton<EventManager>.Instance._0024cOb(EventID.SceneActorBufDisableByNoSensation, num, actionProcessAttachBuf.m_disabledByNoSensationBufInstanceIdList);
		Singleton<EventManager>.Instance._0024BOb(EventID.UIAttachActorBuf, num);
		BattleSceneActor battleSceneActor = sceneActorBase as BattleSceneActor;
		if (battleSceneActor != null)
		{
			ActorBufBase actorBufBase = battleSceneActor.BattleActorInfo.BattleActor._0024lhC(actionProcessAttachBuf.m_bufInstanceId);
			if (actorBufBase != null)
			{
				battleSceneActor.TryUpdateActorBuffState(actorBufBase);
			}
		}
		if (isInstant)
		{
			End();
			return;
		}
		Singleton<EventManager>.Instance._0024cOb<ActionProcess, Action>(EventID.CombatUIShowDetail, m_actionProcess, null);
		if (actionProcessAttachBuf.m_processImm)
		{
			End();
			return;
		}
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(actionProcessAttachBuf.m_bufId);
		float p2 = 0f;
		if (configDataActorBufInfo.AddEffect > 0 && !skipWaitEffect)
		{
			p2 = BattlePipelineTimeSetting.Instance.m_waitTimeAfterAttachBuff;
		}
		DelayEnd(p2);
	}

	public override void OnRelease()
	{
		base.OnRelease();
		skillId = -1;
		attackAdapter = null;
		skipWaitEffect = false;
	}
}
