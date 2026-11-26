using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity/移动")]
[Description("沿类型化样条路径移动并执行显式跳跃段，失败时单次寻路兜底")]
[Name("英雄类型化路径移动", 0)]
public class MoveByAITypedRoute : ActionTask
{
	public enum ERouteType
	{
		LinearLoop = 0,
		LinearOnce = 3
	}

	public enum ERouteGraph
	{
		Auto,
		RecastGraph,
		ChasingRoofGraph
	}

	private const string RecastGraphName = "Recast Graph";

	private const string ChasingRoofGraphName = "Chasing Roof Graph";

	[BlackboardOnly]
	[Name("类型化路径", 0)]
	public BBParameter<List<WorldPathWaypoint>> Route;

	[Name("寻路类型", 0)]
	[Tooltip("0: 线性循环 3: 线性单次")]
	public BBParameter<int> RouteType;

	[Name("寻路图", 0)]
	[Tooltip("Auto: 按每段起点自动选择；RecastGraph: Recast Graph；ChasingRoofGraph: Chasing Roof Graph")]
	public BBParameter<ERouteGraph> RouteGraph = ERouteGraph.Auto;

	[BlackboardOnly]
	[Name("寻路是否结束", 0)]
	public BBParameter<bool> IsRouteEnd;

	[Name("移动速度类型", 0)]
	public BBParameter<EWorldMoveSpeedType> MoveSpeedType = EWorldMoveSpeedType.Run;

	[Name("移动速度", 0)]
	[Tooltip("仅移动速度类型为 Custom 时生效，单位：米/秒；Run 和 Walk 使用角色配置速度")]
	public BBParameter<float> MoveSpeed;

	[Name("临时忽略Y（仅测试）", 0)]
	public BBParameter<bool> IgnoreY = false;

	[Name("样条采样间距（米）", 0)]
	public BBParameter<float> PathSampleSpacing = 0.5f;

	[Name("曲线最大偏移（米）", 0)]
	public BBParameter<float> MaxCurveDeviation = 1f;

	private int m_requestId;

	private bool m_active;

	protected override void OnExecute()
	{
		if (RouteType.value == 3 && IsRouteEnd.value)
		{
			EndAction(success: false);
			return;
		}
		if (entity == null || !entity.IsValid())
		{
			EndAction(success: false);
			return;
		}
		m_active = true;
		m_requestId = 0;
		using SetAITypedRouteArgs setAITypedRouteArgs = ClassManager.Get<SetAITypedRouteArgs>();
		setAITypedRouteArgs.Route = Route?.value;
		setAITypedRouteArgs.MoveSpeedType = MoveSpeedType.value;
		setAITypedRouteArgs.MoveSpeed = MoveSpeed.value;
		setAITypedRouteArgs.IgnoreY = IgnoreY.value;
		setAITypedRouteArgs.PathSampleSpacing = PathSampleSpacing?.value ?? 0.5f;
		setAITypedRouteArgs.MaxCurveDeviation = MaxCurveDeviation?.value ?? 1f;
		setAITypedRouteArgs.GraphName = ResolveGraphName(RouteGraph.value);
		setAITypedRouteArgs.ArriveCallback = OnArrived;
		setAITypedRouteArgs.FailCallback = OnFailed;
		entity.entity.Transmit(ETransmitType.SetAITypedRoute, setAITypedRouteArgs);
		m_requestId = setAITypedRouteArgs.AcceptedRequestId;
		if (m_requestId == 0)
		{
			m_active = false;
			EndAction(success: false);
		}
	}

	protected override void OnUpdate()
	{
		if (m_active && (entity == null || !entity.IsValid()))
		{
			m_active = false;
			m_requestId = 0;
			EndAction(success: false);
		}
	}

	protected override void OnStop()
	{
		m_active = false;
		int requestId = m_requestId;
		m_requestId = 0;
		if (requestId == 0 || entity == null || !entity.IsValid())
		{
			return;
		}
		using CancelAITypedRouteArgs cancelAITypedRouteArgs = ClassManager.Get<CancelAITypedRouteArgs>();
		cancelAITypedRouteArgs.RequestId = requestId;
		entity.entity.Transmit(ETransmitType.CancelAITypedRoute, cancelAITypedRouteArgs);
	}

	private void OnArrived()
	{
		if (m_active)
		{
			m_active = false;
			m_requestId = 0;
			if (RouteType.value == 3)
			{
				IsRouteEnd.value = true;
			}
			EndAction(success: true);
		}
	}

	private void OnFailed(EAITypedRouteFailReason reason)
	{
		if (m_active)
		{
			m_active = false;
			m_requestId = 0;
			EndAction(success: false);
		}
	}

	private static string ResolveGraphName(ERouteGraph graph)
	{
		return graph switch
		{
			ERouteGraph.RecastGraph => "Recast Graph", 
			ERouteGraph.ChasingRoofGraph => "Chasing Roof Graph", 
			_ => null, 
		};
	}
}
