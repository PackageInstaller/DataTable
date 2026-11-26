using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("根据ID等待地图对象完成", 0)]
[Category("世界/通用/大世界")]
[Description("根据ID等待地图对象完成")]
public class WaitWorldMapObjectCompleteById : WorldFlowNode
{
	public ValueInput<int> m_ObjectID;

	private FlowInput m_FlowInput;

	private FlowOutput m_FlowOutput;

	private FlowOutput m_FlowComplete;

	private Flow m_Flow;

	private bool m_HaveListen;

	private bool m_IsOnce;

	protected override void RegisterPorts()
	{
		m_ObjectID = AddValueInput<int>("地图对象ID");
		m_FlowInput = AddFlowInput("In", OnFlowInput);
		m_FlowOutput = AddFlowOutput("Out");
		m_FlowComplete = AddFlowOutput("Complete");
		AddValueOutput("IsOnce", () => m_IsOnce);
	}

	protected override void OnStop()
	{
		base.OnStop();
		RemoveListener();
	}

	private void OnFlowInput(Flow f)
	{
		m_IsOnce = false;
		m_FlowOutput.Call(f);
		if (CheckWorldMapObjectComplete())
		{
			m_IsOnce = true;
			m_FlowComplete.Call(f);
		}
		else
		{
			m_Flow = f;
			AddListener();
		}
	}

	private bool CheckWorldMapObjectComplete()
	{
		return AzurWorld.service.map.IsObjectComplete(m_ObjectID.value);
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
			m_IsOnce = false;
			RemoveListener();
			m_FlowComplete.Call(m_Flow);
		}
	}
}
