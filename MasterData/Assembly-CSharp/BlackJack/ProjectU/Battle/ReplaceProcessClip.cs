using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Drama;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class ReplaceProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		int p = m_actionProcess.m_owner._0024wgC();
		BattleSceneActorManager.Instance.RemoveSceneActor(p);
		BattleActorInfoManager.Instance.RemoveBattleActorInfo(p);
		if (!(m_actionProcess is ActionProcessReplace actionProcessReplace))
		{
			End();
			return;
		}
		BattleActorChar battleActorChar = (BattleActorChar)actionProcessReplace.m_replaceactor;
		int p2 = 0;
		BattleActorChar battleActorChar2 = (BattleActorChar)m_actionProcess.m_owner;
		if (battleActorChar2 != null)
		{
			p2 = battleActorChar2._0024JJC();
		}
		int p3 = BattleHelper._0024wvb(battleActorChar._0024mGC(), p2);
		BattleActorInfo actorInfo = BattleActorInfoManager.Instance.UpdateBattleActorInfo(battleActorChar, p3);
		if (actorInfo == null)
		{
			Debug.LogError("初始化ActorInfo失败， ActorId: " + actionProcessReplace.m_replaceactor._0024wgC());
			End();
			return;
		}
		actorInfo._0024RTb();
		actorInfo._0024vTb(actionProcessReplace.m_replaceActorLocation);
		if (actionProcessReplace.m_actorSnapshot != null)
		{
			actorInfo.Hp = actionProcessReplace.m_actorSnapshot.m_hp;
		}
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(p);
		if (actor != null)
		{
			actorInfo.Dir = actor.Dir;
		}
		if (actionProcessReplace.m_replaceactor is BattleActorFacilitie || actionProcessReplace.m_replaceactor is BattleActorGroundBuf)
		{
			BattleSceneActorManager.Instance.AddSceneActor(actorInfo, p2: false);
			End();
			End();
			return;
		}
		bool isNeedAttachBufs = actionProcessReplace.m_isNeedAttachBuffsInClient;
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.AddSceneActor(actorInfo, p2: false);
		sceneActor.SetActorPosition(actionProcessReplace.m_replaceActorLocation);
		if (isInstant || actionProcessReplace.m_skipReplacePerformance)
		{
			if (!isInstant)
			{
				SetSceneActorActionEnd(sceneActor);
			}
			Singleton<EventManager>.Instance._0024BOb(EventID.ShowSceneActorBlood, actorInfo.ActorId);
			AttachBuff(sceneActor, isNeedAttachBufs);
			End();
			return;
		}
		DramaTimeline dramaTimeline = null;
		DramaSequenceAnimationWrap dramaSequenceAnimationWrap = sceneActor.DramaContainer._0024VUb("Replace");
		if (dramaSequenceAnimationWrap != null)
		{
			dramaTimeline = dramaSequenceAnimationWrap.Register(sceneActor);
			DramaPlayAnimation dramaPlayAnimation = dramaTimeline.FindDrama<DramaPlayAnimation>();
			if (dramaPlayAnimation != null)
			{
				dramaPlayAnimation.actor = sceneActor;
				dramaPlayAnimation.blendIdleTrigger = true;
			}
			dramaTimeline.FindDrama<DramaPlayEfx>()?.AddActorId(sceneActor.ActorId);
		}
		if (dramaTimeline == null)
		{
			dramaTimeline = MonoSingleton<DramaManager>.Instance.CreateDramaTimeline();
		}
		DramaSequence dramaSequence = new DramaSequence();
		dramaTimeline.AddDramaSequence(dramaSequence);
		DramaCallFunction dramaCallFunction = (DramaCallFunction)dramaSequence.CreateDrama(DramaBase.E_DramaType.E_CallFunction);
		if (actionProcessReplace.m_fadeInEffectId == 1)
		{
			dramaCallFunction.SetAction((Dictionary<string, object> dictionary) =>
			{
				sceneActor.SceneActorMaterialHandle.Transparent = SceneActorMaterialHandle.TransparentStruct.ImmediatelyHide;
				sceneActor.SceneActorMaterialHandle.Transparent = SceneActorMaterialHandle.TransparentStruct.GraduallyShow;
				SetSceneActorActionEnd(sceneActor);
			});
		}
		else if (actionProcessReplace.m_fadeInEffectId == 2)
		{
			DramaPlayEfx dramaPlayEfx = (DramaPlayEfx)dramaSequence.CreateDrama(DramaBase.E_DramaType.E_PlayEfx);
			int p4 = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_CommonSummonEffectId);
			dramaPlayEfx.Set("efxId", p4);
			dramaPlayEfx.AddActorId(actorInfo.ActorId);
			dramaPlayEfx.ParseData();
			dramaCallFunction.SetAction((Dictionary<string, object> dictionary) =>
			{
				sceneActor.SceneActorMaterialHandle.IsSummon = true;
				SetSceneActorActionEnd(sceneActor);
			});
		}
		else
		{
			DramaPlayEfx dramaPlayEfx2 = (DramaPlayEfx)dramaSequence.CreateDrama(DramaBase.E_DramaType.E_PlayEfx);
			int valueOrDefault = actionProcessReplace.m_fadeInEffectId.GetValueOrDefault(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_CommonSummonEffectId));
			dramaPlayEfx2.Set("efxId", valueOrDefault);
			dramaPlayEfx2.AddActorId(actorInfo.ActorId);
			dramaPlayEfx2.ParseData();
			dramaCallFunction.SetAction((Dictionary<string, object> dictionary) =>
			{
				sceneActor.SceneActorMaterialHandle.IsSummon = true;
				SetSceneActorActionEnd(sceneActor);
			});
		}
		DramaDelayTime dramaDelayTime = (DramaDelayTime)dramaSequence.CreateDrama(DramaBase.E_DramaType.E_TimeDelay);
		dramaDelayTime.Set("duration", 1f);
		dramaDelayTime.ParseData();
		dramaTimeline.Start(() =>
		{
			Singleton<EventManager>.Instance._0024BOb(EventID.ShowSceneActorBlood, actorInfo.ActorId);
			AttachBuff(sceneActor, isNeedAttachBufs);
			End();
		});
	}

	private void SetSceneActorActionEnd(SceneActorBase p1)
	{
		if (!p1.BattleActorInfo.BattleActor._0024dGC())
		{
			p1.SceneActorMaterialHandle.IsActionEnd = true;
		}
	}

	private void AttachBuff(SceneActorBase p1, bool p2)
	{
		if (!p2)
		{
			UpdateBuffLoopEffect(p1 as BattleSceneActor);
			return;
		}
		foreach (Buf buf in p1.BattleActorInfo.Bufs)
		{
			p1.AttachBuf(buf.BufInstanceId);
		}
		UpdateBuffLoopEffect(p1 as BattleSceneActor);
		p1.BattleActorInfo._0024sTb();
		p1.BattleActorInfo._0024STb();
	}

	private void UpdateBuffLoopEffect(BattleSceneActor p1)
	{
		if (!(p1 == null))
		{
			ActionProcessReplace actionProcessReplace = m_actionProcess as ActionProcessReplace;
			p1.TryUpdateBuffLoopEffect(actionProcessReplace.m_disabledByNoSensationBufInstanceIdList);
		}
	}
}
