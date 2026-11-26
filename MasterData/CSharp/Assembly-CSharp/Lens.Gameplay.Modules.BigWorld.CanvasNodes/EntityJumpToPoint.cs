using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Args;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity/点对点跳跃")]
[Description("Entity点对点跳跃，依赖3C层FSM及动画配置")]
[Name("Entity点对点跳跃", 0)]
public class EntityJumpToPoint : ActionTask
{
	[Name("目标点", 0)]
	public BBParameter<Vector3> targetPos;

	[Name("跳跃高度", 0)]
	[Tooltip("跳跃轨迹最高点比起点与终点之间较高的高出多少")]
	public BBParameter<float> jumpHeight = 0.5f;

	[Name("重力参数", 0)]
	public BBParameter<float> gravity = 0.5f;

	[Name("完成时是否用瞬移修正位置", 0)]
	public bool correctPositionOnFinish;

	[Name("容忍误差", 0)]
	[ShowIf("m_CorrectPositionOnFinishEditor", 1, false)]
	public float arrivalAccuracy = 0.1f;

	private bool m_JumpFinished;

	private const int JUMP_ELEMENT_ID = 50025;

	protected override void OnExecute()
	{
		if (entity != null && entity.IsValid())
		{
			m_JumpFinished = false;
			AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
			if (aliveEntity != null)
			{
				GuideJumpStateArgs guideJumpStateArgs = ClassManager.Get<GuideJumpStateArgs>();
				guideJumpStateArgs.startPos = aliveEntity.transform.position;
				guideJumpStateArgs.endPos = targetPos.value;
				guideJumpStateArgs.landHeight = jumpHeight.value;
				guideJumpStateArgs.gravity = gravity.value;
				guideJumpStateArgs.callback = OnJumpFinish;
				aliveEntity.state.globalData.SetGuideJumpStateArgs(guideJumpStateArgs);
				ClassManager.Free(guideJumpStateArgs);
				aliveEntity.state.ForceChangeState(EFsmStateType.GuideJump);
			}
		}
		else
		{
			m_JumpFinished = true;
			EndAction(success: false);
		}
	}

	protected override void OnStop()
	{
		AliveEntity aliveEntity = entity?.GetEntity<AliveEntity>();
		if (aliveEntity != null && aliveEntity.state != null)
		{
			if (!m_JumpFinished)
			{
				aliveEntity.state.ForceChangeState(EFsmStateType.Idle);
				AliveElementSystem.FreeElement(50025uL, aliveEntity.data.entityId);
			}
			if (correctPositionOnFinish && Vector3.SqrMagnitude(aliveEntity.transform.position - targetPos.value) > arrivalAccuracy * arrivalAccuracy)
			{
				aliveEntity.SetWorldPosition(targetPos.value);
			}
		}
	}

	private void OnJumpFinish()
	{
		m_JumpFinished = true;
		if (isRunning)
		{
			EndAction(success: true);
		}
	}
}
