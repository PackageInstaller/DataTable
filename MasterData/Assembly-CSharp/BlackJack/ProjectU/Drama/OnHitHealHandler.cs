using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Drama;

public class OnHitHealHandler : OnHitBaseHandler
{
	public BloodChangeWrap bloodChangeWrap;

	public HitBehaviourInfo hitBehaviourInfo;

	public bool isScenePerformance;

	public new int targetId;

	public OnHitHealHandler(DramaBase _1)
		: base(_1)
	{
	}

	public override void OnStart()
	{
		bool flag = false;
		if (bloodChangeWrap.ShowBloodChange + bloodChangeWrap.ShowShieldChange == 0 && disableDamageZero)
		{
			flag = true;
		}
		if (!flag)
		{
			HandleBloodChange(bloodChangeWrap);
		}
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(targetId);
		if (sceneActor == null)
		{
			Debug.LogError("角色不存在： " + targetId);
			IsEnd = true;
			return;
		}
		DramaSequenceAnimationWrap dramaSequenceAnimationWrap = sceneActor.DramaContainer._0024oub(ConstDefine.m_hitAnimationClipName);
		if (dramaSequenceAnimationWrap == null)
		{
			IsEnd = true;
			Debug.LogError($"{sceneActor.name} Drama Dont Exist");
			return;
		}
		DramaTimeline dramaTimeline = dramaSequenceAnimationWrap.Register(sceneActor);
		dramaTimeline.FindDramas<DramaCallFunction>().ForEach((DramaCallFunction dramaCallFunction) =>
		{
			dramaCallFunction.Set("mute", _1: true);
			dramaCallFunction.ParseData();
		});
		dramaTimeline.FindDramas<DramaScaleTime>().ForEach((DramaScaleTime dramaScaleTime) =>
		{
			dramaScaleTime.Set("mute", _1: true);
			dramaScaleTime.ParseData();
		});
		dramaTimeline.FindDramas<DramaPlayAnimation>().ForEach((DramaPlayAnimation dramaPlayAnimation) =>
		{
			dramaPlayAnimation.Set("mute", _1: true);
			dramaPlayAnimation.ParseData();
		});
		dramaTimeline.FindDramas<DramaPlaySound>().ForEach((DramaPlaySound dramaPlaySound) =>
		{
			dramaPlaySound.Set("mute", _1: true);
			dramaPlaySound.ParseData();
		});
		DramaPlayEfx dramaPlayEfx = dramaTimeline.FindDrama<DramaPlayEfx>();
		if (dramaPlayEfx != null)
		{
			if (disableEffect)
			{
				dramaPlayEfx.isMute = true;
				dramaPlayEfx.ParseData();
			}
			else
			{
				dramaPlayEfx.isScenePerformance = isScenePerformance;
				dramaPlayEfx.Set("efxId", hitBehaviourInfo.hitEffect);
				dramaPlayEfx.Set("addActorContainer", _1: false);
				dramaPlayEfx.AddActorId(targetId);
				dramaPlayEfx.ParseData();
			}
		}
		dramaTimeline.Start(() =>
		{
			IsEnd = true;
		});
		IsEnd = true;
	}
}
