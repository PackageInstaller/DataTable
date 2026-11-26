using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("根据CommonTag等待地图对象完成", 0)]
[Category("世界/通用/大世界")]
[Description("根据CommonTag等待地图对象完成")]
public class WaitWorldMapObjectCompleteByTag : WorldFlowNode
{
	public ValueInput<int> m_CommonTag;

	private FlowInput m_FlowInput;

	private FlowOutput m_FlowOutput;

	private FlowOutput m_FlowComplete;

	private Flow m_Flow;

	private bool m_HaveListen;

	protected override void RegisterPorts()
	{
		m_CommonTag = AddValueInput<int>("地图对象CommonTag");
		m_FlowInput = AddFlowInput("In", OnFlowInput);
		m_FlowOutput = AddFlowOutput("Out");
		m_FlowComplete = AddFlowOutput("Complete");
	}

	protected override void OnStop()
	{
		base.OnStop();
		RemoveListener();
	}

	private void OnFlowInput(Flow f)
	{
		m_FlowOutput.Call(f);
		if (CheckWorldMapObjectComplete())
		{
			m_FlowComplete.Call(f);
			return;
		}
		m_Flow = f;
		AddListener();
	}

	private bool CheckWorldMapObjectComplete()
	{
		IReadOnlyList<int> worldMapsByCityId = TDWorldmapTable.GetWorldMapsByCityId(AzurWorld.Instance.CurWorldId);
		if (worldMapsByCityId == null)
		{
			return true;
		}
		foreach (int item in worldMapsByCityId)
		{
			if (TDWorldmapTable.GetData(item, AzurWorld.Instance.CurWorldId).GetCommonTagList.Contains(m_CommonTag.value) && !AzurWorld.service.map.IsObjectComplete(item))
			{
				return false;
			}
		}
		return true;
	}

	private void AddListener()
	{
		if (!m_HaveListen)
		{
			m_HaveListen = true;
			EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.ServerDataSync, OnServerDataSync);
		}
	}

	private void RemoveListener()
	{
		if (m_HaveListen)
		{
			m_HaveListen = false;
			EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.ServerDataSync, OnServerDataSync);
		}
	}

	private void OnServerDataSync(EWorldObjectEvent id, VarList args)
	{
		if (CheckWorldMapObjectComplete())
		{
			RemoveListener();
			m_FlowComplete.Call(m_Flow);
		}
	}
}
