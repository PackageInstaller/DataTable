using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("副本内复活怪", 0)]
[Category("世界/副本")]
[Description("副本没完成的时候，复活怪物组")]
public class DungeonRemoveEnemyWorldIdNode : WorldFlowNode
{
	private ValueInput<List<int>> m_WorldMapId;

	private FlowOutput m_Output;

	private Flow m_Flow;

	protected override void RegisterPorts()
	{
		m_WorldMapId = AddValueInput<List<int>>("WorldMapIds");
		m_Output = AddFlowOutput("Out");
		AddFlowInput("In", OnInput);
	}

	private void OnInput(Flow f)
	{
		m_Flow = f;
		if (m_WorldMapId == null || m_WorldMapId.value.Count == 0)
		{
			m_Output.Call(f);
			return;
		}
		ChangeDungeonStatus changeDungeonStatus = ProtoFactory.Get<ChangeDungeonStatus>();
		changeDungeonStatus.objIds = new uint[m_WorldMapId.value.Count];
		for (int i = 0; i < m_WorldMapId.value.Count; i++)
		{
			changeDungeonStatus.objIds[i] = (uint)m_WorldMapId.value.get_Item(i);
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoEndDungeonScene, changeDungeonStatus, OnNetCallback);
	}

	private void OnNetCallback(int code, object data)
	{
		if (code == 0)
		{
			m_Output.Call(m_Flow);
		}
	}
}
