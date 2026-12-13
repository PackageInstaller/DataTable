using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using DG.Tweening;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class BackwardProcessClip : ProcessClip
{
	public int actorId;

	public int attackerId;

	protected override void OnStartClip()
	{
		SceneActorBase actor = BattleSceneActorManager.Instance.GetSceneActor(actorId);
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(attackerId);
		if (actor == null || sceneActor == null)
		{
			End();
			return;
		}
		Grid2D grid2D = Grid2D._0024dfb(actor.BattleActorInfo.RawLocation, sceneActor.BattleActorInfo.RawLocation);
		Vector3 normalized = new Vector3(grid2D.m_x, 0f, grid2D.m_y).normalized;
		Grid2D posFollowGrid = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid(actor.BattleActorInfo.RawLocation, normalized, Mathf.Sqrt(2f));
		Vector3 posFollowGrid2D = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(actor.BattleActorInfo.RawLocation);
		actor.BattleActorInfo.RawLocation = posFollowGrid;
		if (isInstant)
		{
			actor.transform.position = posFollowGrid2D;
			End();
			return;
		}
		actor.UpdateActorPhysicalDir(-normalized, 0, _1: true);
		actor.SetHorizontalMotionRootRatio(0f);
		actor.SetVerticalMotionRootRatio(0f);
		actor.PlayDummyAnimation(ConstDefine.m_returnBackClipName);
		actor.ShowOrHideActor(false, false);
		DOTween.To(() => actor.transform.position, (Vector3 position) =>
		{
			actor.transform.position = position;
		}, posFollowGrid2D, BattlePipelineTimeSetting.Instance.m_protectedBackTime).OnUpdate(() =>
		{
			actor.AdjustActorPhysicsHeight();
		}).OnComplete(() =>
		{
			actor.SetAnimatorTrigger(actor.AnimCtrl.cutIdleImmTriggerName);
			End();
		});
	}
}
