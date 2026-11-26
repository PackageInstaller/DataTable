using Azur.Gameplay.Core;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("只含有一个int值事件", 0)]
[Category("世界/通用/事件")]
[Description("接收AzurGraphOwner的什么周期")]
public class OnAzurOneIntGraphEvent : OnAzurGraphEvent
{
	private int m_IntValue;

	protected override void OnRegisterPorts()
	{
		AddValueOutput("IntValue", () => m_IntValue);
	}

	protected override void OnSendCallback(VarList varList)
	{
		if (varList != null)
		{
			m_IntValue = varList.GetInt(0);
		}
	}
}
