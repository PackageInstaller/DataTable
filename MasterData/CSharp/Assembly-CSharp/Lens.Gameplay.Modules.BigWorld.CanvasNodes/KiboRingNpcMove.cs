using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("KiBo")]
[Description("奇波擂台NPC寻路移动")]
[Name("擂台NPC移动", 0)]
public class KiboRingNpcMove : ActionTask
{
	[Name("目标点", 0)]
	[BlackboardOnly]
	public BBParameter<Vector3> m_targetPos;

	[Name("朝向转向角速度(度每秒)", 0)]
	public BBParameter<float> angularVelocity = 0f;

	[Name("移动方向插值变化率", 0)]
	public BBParameter<float> dirChangeSlerpTime = 0f;

	[Name("是否画出寻路路径", 0)]
	public bool isDrawPath;

	[Name("是否开启寻路", 0)]
	public bool isFindPath = true;

	public float precision = 1.5f;

	private DoMoveHandler m_moveHandler;

	private readonly Action onKillMoveHandler;

	private PathMoveBehavior m_moveBehavior;

	protected override void OnExecute()
	{
		m_moveHandler = entity.GetEntity<AliveEntity>().DoMoveToPoint(m_targetPos.value, isHeatMapAvoid: false, null);
		m_moveHandler.WithAutoFinish(autoFinish: true);
		m_moveHandler.WithAngularVelocity(angularVelocity.value);
		m_moveHandler.WithDirChangeSlerpTime(dirChangeSlerpTime.value);
		m_moveHandler.onKillCB.Add(onKillMoveHandler);
		m_moveBehavior = m_moveHandler.GetSteeringBehavior<PathMoveBehavior>() as PathMoveBehavior;
		if (m_moveBehavior != null)
		{
			m_moveBehavior.NearWaypointThresh = precision;
			m_moveBehavior.Offest = 0f;
			m_moveBehavior.OffsetAngle = 0f;
			m_moveBehavior.FindPathInternalTime = 2000f;
			m_moveBehavior.IsDrawPath = isDrawPath;
			m_moveBehavior.IsFindPath = isFindPath;
		}
	}

	public KiboRingNpcMove()
	{
		onKillMoveHandler = OnKillMoveHandler;
	}

	private void OnKillMoveHandler()
	{
		m_moveHandler = null;
		m_moveBehavior = null;
	}

	protected override void OnUpdate()
	{
		if (m_moveHandler == null || !m_moveHandler.IsValid)
		{
			EndAction();
		}
	}

	protected override void OnStop()
	{
		m_moveHandler?.Kill();
	}
}
