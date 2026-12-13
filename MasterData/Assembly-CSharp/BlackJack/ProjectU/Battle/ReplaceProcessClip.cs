using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Drama;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class ReplaceProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		int num = m_actionProcess.m_owner._0024AFC();
		BattleSceneActorManager.Instance.RemoveSceneActor(num);
		BattleActorInfoManager.Instance.RemoveBattleActorInfo(num);
		if (!(m_actionProcess is ActionProcessReplace actionProcessReplace))
		{
			End();
			return;
		}
		BattleActorChar battleActorChar = (BattleActorChar)actionProcessReplace.m_replaceactor;
		int num2 = 0;
		BattleActorChar battleActorChar2 = (BattleActorChar)m_actionProcess.m_owner;
		if (battleActorChar2 != null)
		{
			num2 = battleActorChar2._0024NIC();
		}
		int num3 = BattleHelper._0024OUb(battleActorChar._0024QFC(), num2);
		BattleActorInfo actorInfo = BattleActorInfoManager.Instance.UpdateBattleActorInfo(battleActorChar, num3);
		if (actorInfo == null)
		{
			Debug.LogError("初始化ActorInfo失败， ActorId: " + actionProcessReplace.m_replaceactor._0024AFC());
			End();
			return;
		}
		actorInfo._0024ktb();
		actorInfo._0024Ntb(actionProcessReplace.m_replaceActorLocation);
		if (actionProcessReplace.m_actorSnapshot != null)
		{
			actorInfo.Hp = actionProcessReplace.m_actorSnapshot.m_hp;
		}
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(num);
		if (actor != null)
		{
			actorInfo.Dir = actor.Dir;
		}
		if (actionProcessReplace.m_replaceactor is BattleActorFacilitie || actionProcessReplace.m_replaceactor is BattleActorGroundBuf)
		{
			BattleSceneActorManager.Instance.AddSceneActor(actorInfo, _1: false);
			End();
			End();
			return;
		}
		bool isNeedAttachBufs = actionProcessReplace.m_isNeedAttachBuffsInClient;
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.AddSceneActor(actorInfo, _1: false);
		sceneActor.SetActorPosition(actionProcessReplace.m_replaceActorLocation);
		if (isInstant || actionProcessReplace.m_skipReplacePerformance)
		{
			if (!isInstant)
			{
				SetSceneActorActionEnd(sceneActor);
			}
			Singleton<EventManager>.Instance._0024VNb(EventID.ShowSceneActorBlood, actorInfo.ActorId);
			AttachBuff(sceneActor, isNeedAttachBufs);
			End();
			return;
		}
		DramaTimeline dramaTimeline = null;
		DramaSequenceAnimationWrap dramaSequenceAnimationWrap = sceneActor.DramaContainer._0024oub("Replace");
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
			dramaCallFunction.SetAction(delegate
			{
				sceneActor.SceneActorMaterialHandle.Transparent = SceneActorMaterialHandle.TransparentStruct.ImmediatelyHide;
				sceneActor.SceneActorMaterialHandle.Transparent = SceneActorMaterialHandle.TransparentStruct.GraduallyShow;
				SetSceneActorActionEnd(sceneActor);
			});
		}
		else if (actionProcessReplace.m_fadeInEffectId == 2)
		{
			DramaPlayEfx dramaPlayEfx = (DramaPlayEfx)dramaSequence.CreateDrama(DramaBase.E_DramaType.E_PlayEfx);
			int num4 = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_CommonSummonEffectId);
			dramaPlayEfx.Set("efxId", num4);
			dramaPlayEfx.AddActorId(actorInfo.ActorId);
			dramaPlayEfx.ParseData();
			dramaCallFunction.SetAction(delegate
			{
				sceneActor.SceneActorMaterialHandle.IsSummon = true;
				SetSceneActorActionEnd(sceneActor);
			});
		}
		else
		{
			DramaPlayEfx dramaPlayEfx2 = (DramaPlayEfx)dramaSequence.CreateDrama(DramaBase.E_DramaType.E_PlayEfx);
			int valueOrDefault = actionProcessReplace.m_fadeInEffectId.GetValueOrDefault(ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_CommonSummonEffectId));
			dramaPlayEfx2.Set("efxId", valueOrDefault);
			dramaPlayEfx2.AddActorId(actorInfo.ActorId);
			dramaPlayEfx2.ParseData();
			dramaCallFunction.SetAction(delegate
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
			Singleton<EventManager>.Instance._0024VNb(EventID.ShowSceneActorBlood, actorInfo.ActorId);
			AttachBuff(sceneActor, isNeedAttachBufs);
			End();
		});
	}

	private void SetSceneActorActionEnd(SceneActorBase _1)
	{
		if (!_1.BattleActorInfo.BattleActor._0024HFC())
		{
			_1.SceneActorMaterialHandle.IsActionEnd = true;
		}
	}

	private void AttachBuff(SceneActorBase _1, bool _1)
	{
		if (!_1)
		{
			UpdateBuffLoopEffect(_1 as BattleSceneActor);
			return;
		}
		foreach (Buf buf in _1.BattleActorInfo.Bufs)
		{
			_1.AttachBuf(buf.BufInstanceId);
		}
		UpdateBuffLoopEffect(_1 as BattleSceneActor);
		_1.BattleActorInfo._0024Ktb();
		_1.BattleActorInfo._0024ltb();
	}

	private void UpdateBuffLoopEffect(BattleSceneActor _1)
	{
		if (!(_1 == null))
		{
			ActionProcessReplace actionProcessReplace = m_actionProcess as ActionProcessReplace;
			_1.TryUpdateBuffLoopEffect(actionProcessReplace.m_disabledByNoSensationBufInstanceIdList);
		}
	}
}
