using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using DG.Tweening;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class ProtectEndProcessClip : ActionProcessClip
{
	public int actorId;

	public override bool canStart => !isInstant;

	protected override void OnStartClip()
	{
		SceneActorBase protecter = BattleSceneActorManager.Instance.GetSceneActor(actorId);
		if (protecter == null || protecter.IsDead)
		{
			End();
			return;
		}
		protecter.BattleActorInfo.RawLocation = protecter.BattleActorInfo.Location;
		Vector3 posFollowGrid2D = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(protecter.BattleActorInfo.Location);
		protecter.SetHorizontalMotionRootRatio(0f);
		protecter.SetVerticalMotionRootRatio(0f);
		protecter.PlayDummyAnimation(ConstDefine.m_guardClipName);
		DOTween.To(() => protecter.transform.position, (Vector3 position) =>
		{
			protecter.transform.position = position;
		}, posFollowGrid2D, BattlePipelineTimeSetting.Instance.m_protectOutTime).OnUpdate(() =>
		{
			protecter.AdjustActorPhysicsHeight();
		}).OnComplete(() =>
		{
			if (!protecter.IsDying)
			{
				protecter.SetAnimatorTrigger(protecter.AnimCtrl.cutIdleImmTriggerName);
			}
			End();
		});
	}
}
