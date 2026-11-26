using System.Collections.Generic;
using Azur.Gameplay.GeometricPathFramework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("沿固定几何路线移动", 0)]
[Description("按三维几何路线移动，共享累计进度；切速、中断和暂停恢复时继续原路线。")]
public class PatrolGeometricMove : EntityUpdateBaseAction
{
	[Name("路径ID", 0)]
	public BBParameter<int> pathId;

	[BlackboardOnly]
	[Name("路径点列表", 0)]
	public BBParameter<List<Vector3>> pathPosList;

	[BlackboardOnly]
	[Name("路径朝向列表", 0)]
	public BBParameter<List<Vector3>> pathForwardList;

	[BlackboardOnly]
	[Name("进入段类型列表", 0)]
	public BBParameter<List<PathSegmentType>> pathSegmentTypeList;

	[BlackboardOnly]
	[Name("路径累计进度", 0)]
	public BBParameter<float> pathCoverage;

	[BlackboardOnly]
	[Name("巡逻是否结束", 0)]
	public BBParameter<bool> isPatrolEnd;

	[Name("移动速度类型", 0)]
	public BBParameter<EWorldMoveSpeedType> moveSpeedType = EWorldMoveSpeedType.Custom;

	[Name("移动速度", 0)]
	public BBParameter<float> moveSpeed;

	private DoMoveHandler m_Handler;

	private ConfiguredGeometricPathMoveBehavior m_Behavior;

	private AliveEntity m_Alive;

	private EWorldMoveSpeedType m_LastSpeedType;

	private float m_LastSpeed;

	protected override EStartStatus OnStart()
	{
		if (!StartMovement())
		{
			return EStartStatus.Failure;
		}
		return EStartStatus.Running;
	}

	private bool StartMovement()
	{
		if (isPatrolEnd.value || entity == null || !entity.IsValid())
		{
			return false;
		}
		m_Alive = entity.GetEntity<AliveEntity>();
		if (m_Alive == null || !ConfiguredGeometricPathBuilder.IsFinite(pathCoverage.value) || pathCoverage.value < 0f || !ConfiguredGeometricPathBuilder.TryValidateRoute(pathPosList.value, pathForwardList.value, pathSegmentTypeList.value, out var _))
		{
			return false;
		}
		if (!ConfiguredGeometricPathBuilder.IsFinite(moveSpeed.value) || moveSpeed.value <= 0f)
		{
			return false;
		}
		m_Handler = m_Alive.DoConfiguredGeometricPathMove(pathPosList.value, pathForwardList.value, pathSegmentTypeList.value, pathCoverage.value);
		if (m_Handler == null)
		{
			return false;
		}
		m_Handler.WithHandlerAutoFinish(autoFinish: false).WithAutoFinish(autoFinish: false);
		m_Behavior = m_Handler.GetSteeringBehavior<ConfiguredGeometricPathMoveBehavior>() as ConfiguredGeometricPathMoveBehavior;
		m_Alive.MarkManualSystemDirty<DoMoveSystem>(resetTime: true);
		SetSpeed();
		return true;
	}

	private void SetSpeed()
	{
		m_LastSpeedType = moveSpeedType.value;
		m_LastSpeed = moveSpeed.value;
		m_Behavior.SetWorldMoveSpeed(m_LastSpeedType, m_LastSpeed);
	}

	protected override bool OnPlay()
	{
		if (m_Handler == null || !m_Handler.IsValid || m_Behavior == null)
		{
			return false;
		}
		if (!ConfiguredGeometricPathBuilder.IsFinite(moveSpeed.value) || moveSpeed.value <= 0f)
		{
			return false;
		}
		if (m_LastSpeedType != moveSpeedType.value || m_LastSpeed != moveSpeed.value)
		{
			SetSpeed();
		}
		pathCoverage.value = m_Behavior.Coverage;
		if (m_Behavior.IsPathFinished())
		{
			Vector3 position = m_Alive.transform.position;
			List<Vector3> value = pathPosList.value;
			if ((position - value.get_Item(value.Count - 1)).sqrMagnitude <= 0.0001f)
			{
				isPatrolEnd.value = true;
				OnEndPlay();
			}
		}
		return true;
	}

	private void StopMovement()
	{
		if (m_Handler != null && m_Handler.IsValid)
		{
			if (m_Behavior != null)
			{
				pathCoverage.value = m_Behavior.Coverage;
			}
			m_Handler.Kill();
			m_Alive?.Transmit(ETransmitType.ResetVelocity, null);
		}
		m_Handler = null;
		m_Behavior = null;
		m_Alive?.MarkManualSystemDirty<DoMoveSystem>();
		m_Alive = null;
	}

	protected override void OnEnd(bool interrupted)
	{
		StopMovement();
	}

	protected override void OnPause()
	{
		if (m_Handler != null && m_Handler.IsValid && m_Behavior != null)
		{
			pathCoverage.value = m_Behavior.Coverage;
			m_Behavior.Pause();
			m_Alive?.Transmit(ETransmitType.ResetVelocity, null);
			m_Alive?.MarkManualSystemDirty<DoMoveSystem>();
		}
	}

	protected override void OnResume()
	{
		if (m_Handler != null && m_Handler.IsValid && m_Behavior != null)
		{
			m_Behavior.Resume();
			m_Alive?.MarkManualSystemDirty<DoMoveSystem>(resetTime: true);
		}
		else if (!StartMovement())
		{
			OnEndPlay(success: false);
		}
	}

	protected override void OnReset()
	{
		StopMovement();
	}
}
