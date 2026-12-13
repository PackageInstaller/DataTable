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

	public OnHitOtherHandler(DramaBase _1)
		: base(_1)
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

	private void HandleChangeTeam(ActionProcessChangeTeam _1)
	{
		if (_1 != null && _1.m_owner != null)
		{
			int num = _1.m_owner._0024AFC();
			BattleActorInfoManager.Instance.GetActor(num)?._0024ktb(_1: false);
			Singleton<EventManager>.Instance._0024VNb(EventID.BattleEvent_TeamChanged, num);
		}
		IsEnd = true;
	}

	private void HandleSummon(ActionProcessSummon _1)
	{
		BattleHelper._0024cUb(_1, overrideSummonEffect, _1: false, () =>
		{
			SummonHelper.OnSummonEnd(_1);
			IsEnd = true;
		});
	}

	private void HandleTeleport(ActionProcessTeleport _1)
	{
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(_1.m_owner._0024AFC());
		if (sceneActor != null)
		{
			sceneActor.BattleActorInfo.RawLocation = _1.m_destLocation;
			sceneActor.BattleActorInfo._0024Ntb(sceneActor.BattleActorInfo.RawLocation);
			sceneActor.SetActorPosition(_1.m_destLocation, _1: true);
			Singleton<BattleSceneEffectManager>.Instance.UpdateChainEffectById(sceneActor.ActorId);
			if (_1.m_cameraFocus)
			{
				MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(_1.m_destLocation, _1: false, _1: false, () =>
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

	private void HandleAttackBuff(ActionProcessAttachBuf _1)
	{
		SceneActorBase target = BattleSceneActorManager.Instance.GetSceneActor(targetId);
		if (target == null)
		{
			Debug.LogError("角色不存在： " + targetId);
			IsEnd = true;
			return;
		}
		DramaSequenceAnimationWrap dramaSequenceAnimationWrap = target.DramaContainer._0024oub(ConstDefine.m_hitAnimationClipName);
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
				dramaPlayEfx.Set("isCleanInEnd", _1: false);
				dramaPlayEfx.AddActorId(target.ActorId);
				dramaPlayEfx.ParseData();
			}
			else
			{
				dramaBase.Set("mute", _1: true);
				dramaBase.ParseData();
			}
		});
		dramaTimeline.Start(() =>
		{
			IsEnd = true;
		});
	}

	private void HandleExchangePosition(ActionProcessExchangePosition _1)
	{
		Grid2D location = _1.Location;
		Grid2D targetActorLocation = _1.TargetActorLocation;
		bool canInteraction = _1.CanInteraction1;
		BattleActorInfo actorWithRawLocation = BattleActorInfoManager.Instance.GetActorWithRawLocation(location, canInteraction);
		BattleActorInfo actorWithRawLocation2 = BattleActorInfoManager.Instance.GetActorWithRawLocation(targetActorLocation, _1: true);
		if (actorWithRawLocation != null)
		{
			BattleHelper._0024FUb(actorWithRawLocation.ActorId, targetActorLocation, _1: false);
		}
		if (actorWithRawLocation2 != null)
		{
			BattleHelper._0024FUb(actorWithRawLocation2.ActorId, location, _1: false);
		}
		IsEnd = true;
	}

	private void HandleMetamorphosis(ActionProcessMetamorphosis _1)
	{
		BattleSceneActorMultiForm battleSceneActorMultiForm = BattleSceneActorManager.Instance.GetSceneActor(_1.m_owner._0024AFC()) as BattleSceneActorMultiForm;
		if (battleSceneActorMultiForm != null)
		{
			battleSceneActorMultiForm.ChangeForm(_1.Morph);
		}
		IsEnd = true;
	}
}
