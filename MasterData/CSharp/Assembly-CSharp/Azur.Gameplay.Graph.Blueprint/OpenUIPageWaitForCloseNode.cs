using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("打开指定UI界面（挂起）", 0)]
[Category("世界/玩法流程/通用UI")]
[Description("打开指定UI界面，并挂起等待关闭后通过Out输出")]
public class OpenUIPageWaitForCloseNode : WorldFlowNode
{
	private ValueInput<string> m_PageName;

	private FlowOutput m_Out;

	private Flow m_Flow;

	private bool m_Registered;

	private bool m_IsFullReconnectClosing;

	protected override void RegisterPorts()
	{
		m_PageName = AddValueInput<string>("界面名");
		m_Out = AddFlowOutput("Out");
		AddFlowInput("In", (Flow f) =>
		{
			status = Status.Running;
			m_Flow = f;
			UIManager.RegisterEvent(EUIStatus.Closed, OnPageClosed);
			NetManager.RegisterGameConnectEvent(EGameConnectStatus.StartFullReconnect, OnStartFullReconnect);
			m_Registered = true;
			m_IsFullReconnectClosing = false;
			UIManager.Open(m_PageName.value);
		});
	}

	protected override void OnStop()
	{
		if (m_Registered)
		{
			m_Registered = false;
			UIManager.UnregisterEvent(EUIStatus.Closed, OnPageClosed);
			NetManager.UnregisterGameConnectEvent(EGameConnectStatus.StartFullReconnect, OnStartFullReconnect);
		}
	}

	private void OnStartFullReconnect(EGameConnectStatus status, VarList args)
	{
		m_IsFullReconnectClosing = true;
	}

	private void OnPageClosed(EUIStatus eType, VarList args)
	{
		if (!m_IsFullReconnectClosing && !(args.GetString(0) != m_PageName.value))
		{
			UIManager.UnregisterEvent(EUIStatus.Closed, OnPageClosed);
			NetManager.UnregisterGameConnectEvent(EGameConnectStatus.StartFullReconnect, OnStartFullReconnect);
			m_Registered = false;
			status = Status.Success;
			m_Out.Call(m_Flow);
		}
	}
}
