using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Drama;

public class OnHitOtherHandler : OnHitBaseHandler
{
	public ActionProcess process;

	public bool isScenePerformance;

	public int overrideSummonEffect;

	public int hitEffect;

	public OnHitOtherHandler(DramaBase p1)
		: base(p1)
	{
	}

	public override void OnStart()
	{
		base.OnStart();
		switch (process.Type)
		{
		case ProcessType.ProcessType_AttachBuf:
			HandleAttackBuff(process as ActionProcessAttachBuf);
			break;
		case ProcessType.ProcessType_Teleport:
			HandleTeleport(process as ActionProcessTeleport);
			break;
		case ProcessType.ProcessType_Summon:
			HandleSummon(process as ActionProcessSummon);
			break;
		case ProcessType.ProcessType_ChangeTeam:
			HandleChangeTeam(process as ActionProcessChangeTeam);
			break;
		case ProcessType.ProcessType_ExchangePosition:
			HandleExchangePosition(process as ActionProcessExchangePosition);
			break;
		case ProcessType.ProcessType_Metamorphosis:
			HandleMetamorphosis(process as ActionProcessMetamorphosis);
			break;
		}
	}

	private void HandleChangeTeam(ActionProcessChangeTeam p1)
	{
		if (p1 != null && p1.m_owner != null)
		{
			int num = p1.m_owner._0024wgC();
			BattleActorInfoManager.Instance.GetActor(num)?._0024RTb(p1: false);
			Singleton<EventManager>.Instance._0024BOb(EventID.BattleEvent_TeamChanged, num);
		}
		IsEnd = true;
	}

	private void HandleSummon(ActionProcessSummon p1)
	{
		BattleHelper._0024Jvb(p1, overrideSummonEffect, p3: false, () =>
		{
			SummonHelper.OnSummonEnd(p1);
			IsEnd = true;
		});
	}

	private void HandleTeleport(ActionProcessTeleport p1)
	{
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(p1.m_owner._0024wgC());
		if (sceneActor != null)
		{
			sceneActor.BattleActorInfo.RawLocation = p1.m_destLocation;
			sceneActor.BattleActorInfo._0024vTb(sceneActor.BattleActorInfo.RawLocation);
			sceneActor.SetActorPosition(p1.m_destLocation, p2: true);
			Singleton<BattleSceneEffectManager>.Instance.UpdateChainEffectById(sceneActor.ActorId);
			if (p1.m_cameraFocus)
			{
				MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(p1.m_destLocation, p2: false, p3: false, () =>
				{
					IsEnd = true;
				});
			}
			else
			{
				IsEnd = true;
			}
		}
		else
		{
			Debug.LogError("角色不存在： " + targetId);
			IsEnd = true;
		}
	}

	private void HandleAttackBuff(ActionProcessAttachBuf p1)
	{
		SceneActorBase target = BattleSceneActorManager.Instance.GetSceneActor(targetId);
		if (target == null)
		{
			Debug.LogError("角色不存在： " + targetId);
			IsEnd = true;
			return;
		}
		DramaSequenceAnimationWrap dramaSequenceAnimationWrap = target.DramaContainer._0024VUb(ConstDefine.m_hitAnimationClipName);
		if (dramaSequenceAnimationWrap == null)
		{
			Debug.LogError($"{target.name} Drama Dont Exist");
			IsEnd = true;
			return;
		}
		DramaTimeline dramaTimeline = dramaSequenceAnimationWrap.Register(target);
		dramaTimeline.Through((DramaBase dramaBase) =>
		{
			if (dramaBase is DramaPlayEfx dramaPlayEfx)
			{
				dramaPlayEfx.isScenePerformance = isScenePerformance;
				dramaPlayEfx.Set("efxId", hitEffect);
				dramaPlayEfx.Set("isCleanInEnd", p2: false);
				dramaPlayEfx.AddActorId(target.ActorId);
				dramaPlayEfx.ParseData();
			}
			else
			{
				dramaBase.Set("mute", p2: true);
				dramaBase.ParseData();
			}
		});
		dramaTimeline.Start(() =>
		{
			IsEnd = true;
		});
	}

	private void HandleExchangePosition(ActionProcessExchangePosition p1)
	{
		Grid2D location = p1.Location;
		Grid2D targetActorLocation = p1.TargetActorLocation;
		bool canInteraction = p1.CanInteraction1;
		BattleActorInfo actorWithRawLocation = BattleActorInfoManager.Instance.GetActorWithRawLocation(location, canInteraction);
		BattleActorInfo actorWithRawLocation2 = BattleActorInfoManager.Instance.GetActorWithRawLocation(targetActorLocation, p2: true);
		if (actorWithRawLocation != null)
		{
			BattleHelper._0024nvb(actorWithRawLocation.ActorId, targetActorLocation, p3: false);
		}
		if (actorWithRawLocation2 != null)
		{
			BattleHelper._0024nvb(actorWithRawLocation2.ActorId, location, p3: false);
		}
		IsEnd = true;
	}

	private void HandleMetamorphosis(ActionProcessMetamorphosis p1)
	{
		BattleSceneActorMultiForm battleSceneActorMultiForm = BattleSceneActorManager.Instance.GetSceneActor(p1.m_owner._0024wgC()) as BattleSceneActorMultiForm;
		if (battleSceneActorMultiForm != null)
		{
			battleSceneActorMultiForm.ChangeForm(p1.Morph);
		}
		IsEnd = true;
	}
}
