using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("(通用)监听WorldUnit创建", 0)]
[Category("世界/通用/副本")]
[Description("(通用)监听EWorldObjectEvent.WorldUnitCreate事件，并输出worldMapId和CityId")]
public class CommonListenWorldUnitCreateNode : WorldEventNode
{
	private FlowOutput m_FlowOutput;

	private int m_WorldMapId;

	private bool m_HaveListen;

	protected override void RegisterPorts()
	{
		m_FlowOutput = AddFlowOutput("Out");
		AddValueOutput("worldMapId", () => m_WorldMapId);
		AddValueOutput("CityId", GetCityId);
	}

	protected override void OnStart()
	{
		base.OnStart();
		AddListener();
	}

	protected override void OnStop()
	{
		base.OnStop();
		RemoveListener();
	}

	private int GetCityId()
	{
		return AzurWorld.Instance.CurWorldId;
	}

	private void AddListener()
	{
		if (!m_HaveListen)
		{
			m_HaveListen = true;
			EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.ServerWorldUnitAppear, OnServerWorldUnitAppear);
		}
	}

	private void RemoveListener()
	{
		if (m_HaveListen)
		{
			m_HaveListen = false;
			EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.ServerWorldUnitAppear, OnServerWorldUnitAppear);
		}
	}

	private void OnServerWorldUnitAppear(EWorldObjectEvent id, VarList args)
	{
		if (args != null && args.count >= 3)
		{
			m_WorldMapId = args.GetInt(1);
			m_FlowOutput.Call(default);
		}
	}
}
