using Azur.Gameplay.Core;
using Azur.Gameplay.WorldGraph;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("肉鸽接收改变事件", 0)]
[Category("世界/肉鸽")]
[Description("接收肉鸽改变事件")]
public class RogueGraphChangeEvent : OnAzurGraphEvent
{
	private int m_WorldMapId;

	private int m_CityId;

	private int m_CondType;

	private long m_PreValue;

	private long m_CurValue;

	protected override void OnRegisterPorts()
	{
		AddValueOutput("WorldMapId", () => m_WorldMapId);
		AddValueOutput("WorldId", () => m_CityId);
		if (eventType == EGraphSendEventType.RogueChallengeProgressUpdated)
		{
			AddValueOutput("挑战类型", () => m_CondType);
			AddValueOutput("旧进度数值", () => m_PreValue);
			AddValueOutput("新进度数值", () => m_CurValue);
		}
	}

	protected override void OnSendCallback(VarList varList)
	{
		if (varList != null)
		{
			m_WorldMapId = varList.GetInt(0);
			m_CityId = varList.GetInt(1);
			if (eventType == EGraphSendEventType.RogueChallengeProgressUpdated)
			{
				m_CondType = varList.GetInt(0);
				m_CurValue = varList.GetLong(1);
				m_PreValue = varList.GetLong(2);
			}
		}
	}
}
