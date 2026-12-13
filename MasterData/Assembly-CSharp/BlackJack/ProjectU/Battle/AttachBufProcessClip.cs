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
		int num = actionProcessAttachBuf.m_owner._0024EbC();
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
		int num2 = actionProcessAttachBuf.m_srcActor?._0024EbC() ?? 0;
		Singleton<EventManager>.Instance._0024tNb(EventID.SceneAttachActorBuf, num, actionProcessAttachBuf.m_bufInstanceId, num2);
		Singleton<EventManager>.Instance._0024SNb(EventID.SceneActorBufDisableByNoSensation, num, actionProcessAttachBuf.m_disabledByNoSensationBufInstanceIdList);
		Singleton<EventManager>.Instance._0024sNb(EventID.UIAttachActorBuf, num);
		BattleSceneActor battleSceneActor = sceneActorBase as BattleSceneActor;
		if (battleSceneActor != null)
		{
			ActorBufBase actorBufBase = battleSceneActor.BattleActorInfo.BattleActor._0024TBC(actionProcessAttachBuf.m_bufInstanceId);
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
		Singleton<EventManager>.Instance._0024SNb<ActionProcess, Action>(EventID.CombatUIShowDetail, m_actionProcess, null);
		if (actionProcessAttachBuf.m_processImm)
		{
			End();
			return;
		}
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(actionProcessAttachBuf.m_bufId);
		float num3 = 0f;
		if (configDataActorBufInfo.AddEffect > 0 && !skipWaitEffect)
		{
			num3 = BattlePipelineTimeSetting.Instance.m_waitTimeAfterAttachBuff;
		}
		DelayEnd(num3);
	}

	public override void OnRelease()
	{
		base.OnRelease();
		skillId = -1;
		attackAdapter = null;
		skipWaitEffect = false;
	}
}
