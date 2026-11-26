using Azur.Gameplay.Core;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("副本接收改变事件", 0)]
[Category("世界/副本")]
[Description("接收副本改变事件")]
public class DungeonGraphChangeEvent : OnAzurGraphEvent
{
	private int m_WorldMapId;

	private int m_CityId;

	protected override void OnRegisterPorts()
	{
		AddValueOutput("WorldMapId", () => m_WorldMapId);
		AddValueOutput("WorldId", () => m_CityId);
	}

	protected override void OnSendCallback(VarList varList)
	{
		if (varList != null)
		{
			m_WorldMapId = varList.GetInt(0);
			m_CityId = varList.GetInt(1);
		}
	}
}
