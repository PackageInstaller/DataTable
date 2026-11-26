using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.World.Proxy;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("团队按位传送", 0)]
[Category("世界/通用")]
[Description("基准位置/旋转由上游连线传入；按 1P/2P/3P 序号从相对传送点位列表取偏移合成世界坐标后传送，缺位时使用第一个点")]
public class TeamTransferBySeatNode : WorldFlowNode
{
	private FlowOutput m_Out;

	private FlowOutput m_OnFinished;

	private FlowOutput m_OnFailed;

	private ValueInput<Vector3> m_BasePosition;

	private ValueInput<Vector3> m_BaseRotation;

	private bool m_TransferPending;

	[Name("相对传送点位列表", 0)]
	public BBParameter<List<TeamTransferSeatPoint>> transferSeats;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_Out = AddFlowOutput("Out");
		m_OnFinished = AddFlowOutput("传送结束");
		m_OnFailed = AddFlowOutput("传送失败");
		m_BasePosition = AddValueInput<Vector3>("基准位置");
		m_BaseRotation = AddValueInput<Vector3>("基准旋转").SetDefaultAndSerializedValue(Vector3.zero);
	}

	private void OnFlowInput(Flow flow)
	{
		if (m_TransferPending)
		{
			return;
		}
		List<TeamTransferSeatPoint> list = transferSeats?.value;
		if (list == null || list.Count == 0)
		{
			m_Out.Call(flow);
			m_OnFailed.Call(default);
			return;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null || !controllingEntity.IsValid())
		{
			m_Out.Call(flow);
			m_OnFailed.Call(default);
			return;
		}
		int index = ResolveTargetIndex(PlayerUnitHelper.GetPlayerTeamIndex(), list.Count);
		TeamTransferSeatPoint seat = list.get_Item(index);
		Vector3 value = m_BasePosition.value;
		Vector3 value2 = m_BaseRotation.value;
		ResolveWorldSeat(seat, value, value2, out var worldPos, out var worldRot);
		m_TransferPending = true;
		TransferByTransferFlow(worldPos, worldRot);
		m_Out.Call(flow);
	}

	private static void ResolveWorldSeat(TeamTransferSeatPoint seat, Vector3 basePos, Vector3 baseRot, out Vector3 worldPos, out Vector3 worldRot)
	{
		Quaternion quaternion = Quaternion.Euler(baseRot);
		worldPos = basePos + quaternion * seat.position;
		worldRot = (quaternion * Quaternion.Euler(seat.rotation)).eulerAngles;
	}

	private void TransferByTransferFlow(Vector3 worldPos, Vector3 worldRot)
	{
		AzurWorld.positionMgr.ClientTransferStartFlow(worldPos, worldRot, ETranslateLoadingType.NearNoBlack, OnTransferFlowFinished);
	}

	private static int ResolveTargetIndex(int seatIndex, int seatCount)
	{
		if (seatIndex < 0 || seatIndex >= seatCount)
		{
			return 0;
		}
		return seatIndex;
	}

	private void OnTransferFlowFinished()
	{
		if (m_TransferPending)
		{
			m_TransferPending = false;
			m_OnFinished.Call(default);
		}
	}
}
