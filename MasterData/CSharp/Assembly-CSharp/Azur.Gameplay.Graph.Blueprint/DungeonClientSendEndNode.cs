using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("设置副本状态", 0)]
[Category("世界/副本")]
[Description("副本内由客户端设置副本状态给服务器")]
public class DungeonClientSendEndNode : WorldFlowNode
{
	public CampaignStatusType dungeonStatus;

	private Flow m_Flow;

	private FlowOutput m_Output;

	private List<CommonItem> m_Rewards = new List<CommonItem>();

	protected override void RegisterPorts()
	{
		m_Output = AddFlowOutput("Out");
		AddValueOutput("Rewards", () => m_Rewards);
		AddFlowInput("In", OnInput);
	}

	private void OnInput(Flow f)
	{
		m_Flow = f;
		ChangeDungeonStatus changeDungeonStatus = ProtoFactory.Get<ChangeDungeonStatus>();
		changeDungeonStatus.result = (uint)dungeonStatus;
		NetManager.SendMessage(CSProtoIDType.CSProtoEndDungeonScene, changeDungeonStatus, OnNetCallback);
	}

	private void OnNetCallback(int result, object data)
	{
		if (result == 0)
		{
			m_Flow.Call(m_Output);
		}
	}
}
