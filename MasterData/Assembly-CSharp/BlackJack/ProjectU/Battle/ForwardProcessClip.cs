using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using DG.Tweening;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class ForwardProcessClip : ActionProcessClip
{
	public int actorId;

	public Grid2D location;

	protected override void OnStartClip()
	{
		BattleSceneActor actor = BattleSceneActorManager.Instance.GetSceneActor(actorId) as BattleSceneActor;
		if (actor == null || actor.IsDead)
		{
			End();
			return;
		}
		Grid2D grid2D = Grid2D._0024dfb(location, actor.BattleActorInfo.RawLocation);
		actor.BattleActorInfo.RawLocation = location;
		Vector3 posFollowGrid2D = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(location);
		if (isInstant)
		{
			actor.transform.position = posFollowGrid2D;
			End();
			return;
		}
		actor.UpdateActorPhysicalDir(new Vector3(grid2D.m_x, 0f, grid2D.m_y));
		actor.SetHorizontalMotionRootRatio(0f);
		actor.SetVerticalMotionRootRatio(0f);
		actor.PlayDummyAnimation(ConstDefine.m_returnForwardClipName);
		actor.ShowOrHideActor(true, false);
		DOTween.To(() => actor.transform.position, (Vector3 position) =>
		{
			actor.transform.position = position;
		}, posFollowGrid2D, BattlePipelineTimeSetting.Instance.m_protectedForwardTime).OnUpdate(() =>
		{
			actor.AdjustActorPhysicsHeight();
		}).OnComplete(() =>
		{
			actor.SetAnimatorTrigger(actor.AnimCtrl.cutIdleImmTriggerName);
			End();
		});
	}
}
