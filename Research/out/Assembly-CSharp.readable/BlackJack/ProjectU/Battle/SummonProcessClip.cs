using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.UI;
using DG.Tweening;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class SummonProcessClip : ActionProcessClip
{
	private ActionProcessSummon summon;

	public int overrideEfxId;

	public bool isHandledBefore;

	private BattleSceneFacilitie m_preparedFacility;

	private SceneActorBase m_rushActor;

	private Sequence m_rushTween;

	public void PrepareFacility()
	{
		if (m_actionProcess is ActionProcessSummon actionProcessSummon && actionProcessSummon.m_actor is BattleActorFacilitie && !(BattleSceneActorManager.Instance.GetSceneActor(actionProcessSummon.m_actor._0024wgC()) != null))
		{
			BattleHelper._0024Jvb(actionProcessSummon, 0, p3: true, () =>
			{
			}, p5: true);
			m_preparedFacility = BattleSceneActorManager.Instance.GetSceneActor(actionProcessSummon.m_actor._0024wgC()) as BattleSceneFacilitie;
		}
	}

	protected override void OnStartClip()
	{
		summon = m_actionProcess as ActionProcessSummon;
		if (summon == null || isHandledBefore)
		{
			End();
			return;
		}
		if (BattleCardGameHelper.IsCardGame() && summon.m_actor != null)
		{
			MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(summon.m_actor._0024GGC(), p2: true);
		}
		BattleHelper._0024Jvb(summon, overrideEfxId, isInstant, OnSummonEnd);
	}

	private void OnSummonEnd()
	{
		if (summon == null)
		{
			return;
		}
		if (!summon.m_rushStartLocation.HasValue || !summon.m_rushTargetLocation.HasValue || !summon.m_rushDestLocation.HasValue)
		{
			FinishSummon();
			return;
		}
		m_rushActor = BattleSceneActorManager.Instance.GetSceneActor(summon.m_actor._0024wgC());
		if (m_rushActor == null || isInstant || !m_rushActor.BattleActorInfo.IsVisible)
		{
			FinishSummon();
			return;
		}
		ConfigDataBattleMapInfo battleMapInfo = Singleton<BattleSceneManager>.Instance.BattleMapInfo;
		Vector3 posFollowGrid2D = battleMapInfo.GetPosFollowGrid2D(summon.m_rushTargetLocation.Value);
		Vector3 posFollowGrid2D2 = battleMapInfo.GetPosFollowGrid2D(summon.m_rushDestLocation.Value);
		m_rushActor.SetActorPosition(summon.m_rushStartLocation.Value);
		m_rushActor.SetHorizontalMotionRootRatio(0f);
		m_rushActor.SetVerticalMotionRootRatio(0f);
		m_rushActor.SetAnimatorParam("Move", p2: true);
		m_rushActor.PlayAnimation("Move");
		float protectedForwardTime = BattlePipelineTimeSetting.Instance.m_protectedForwardTime;
		m_rushTween = DOTween.Sequence();
		m_rushTween.Append(m_rushActor.transform.DOMove(posFollowGrid2D, protectedForwardTime).SetEase(Ease.Linear));
		if (Grid2D._0024HFb(summon.m_rushDestLocation.Value, summon.m_rushTargetLocation.Value))
		{
			m_rushTween.AppendCallback(() =>
			{
				m_rushActor.LookAtGrid2D(summon.m_rushDestLocation.Value, 0, p3: true);
			});
			m_rushTween.Append(m_rushActor.transform.DOMove(posFollowGrid2D2, protectedForwardTime).SetEase(Ease.Linear));
		}
		m_rushTween.OnUpdate(() =>
		{
			m_rushActor.AdjustActorPhysicsHeight();
		});
		m_rushTween.OnComplete(FinishSummon);
	}

	private void FinishSummon()
	{
		if (m_rushActor != null && summon.m_rushDestLocation.HasValue)
		{
			Grid2D value = summon.m_rushDestLocation.Value;
			m_rushActor.BattleActorInfo.RawLocation = value;
			m_rushActor.BattleActorInfo._0024vTb(value);
			m_rushActor.SetActorPosition(value);
			m_rushActor.SetAnimatorParam("Move", p2: false);
		}
		SummonHelper.OnSummonEnd(summon);
		End();
	}

	public override void OnRelease()
	{
		if (m_rushTween != null)
		{
			m_rushTween.Kill();
			m_rushTween = null;
		}
		if (m_rushActor != null)
		{
			m_rushActor.SetAnimatorParam("Move", p2: false);
		}
		m_rushActor = null;
		if (m_preparedFacility != null && m_preparedFacility.IsPendingSummon && BattleSceneActorManager.Instance != null && BattleSceneActorManager.Instance.GetSceneActor(m_preparedFacility.ActorId) == m_preparedFacility)
		{
			BattleSceneActorManager.Instance.RemoveSceneActor(m_preparedFacility.ActorId);
		}
		m_preparedFacility = null;
		base.OnRelease();
		overrideEfxId = 0;
		summon = null;
		isHandledBefore = false;
	}
}
