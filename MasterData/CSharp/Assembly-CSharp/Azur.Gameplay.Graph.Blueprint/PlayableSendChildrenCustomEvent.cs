using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Framework.UI.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Obsolete]
[Name("通用玩法 向子玩法发送消息", 0)]
[Category("世界/玩法")]
[Description("通用玩法，向子玩法发送消息，直接子玩法主对象和子对象都会收到")]
public class PlayableSendChildrenCustomEvent : WorldFlowNode
{
	private FlowOutput m_Out;

	private ValueInput<int> m_ValueEventId;

	[Name("自动设置为自定义数据", 0)]
	public bool autoSetCustomData = true;

	private ValueInput<int> m_DataInt;

	private ValueInput<float> m_DataFloat;

	private ValueInput<string> m_DataStr;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_ValueEventId = AddValueInput<int>("EventId");
		m_DataInt = AddValueInput<int>("DataInt");
		m_DataFloat = AddValueInput<float>("DataFloat");
		m_DataStr = AddValueInput<string>("DataStr");
		m_Out = AddFlowOutput("Out");
	}

	private void OnFlowInput(Flow flow)
	{
		if (graphTarget == null)
		{
			return;
		}
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null)
		{
			MJLog.LogError("PlayableUnit is null");
			return;
		}
		List<PlayableUnit> list = ListPool2<PlayableUnit>.Get();
		foreach (PlayableUnit item in list)
		{
			if (autoSetCustomData)
			{
				item.CustomDataInt = m_DataInt.value;
			}
			if (item.node != null)
			{
				PlayableObjectData playableObjectData = ClassManager.Get<PlayableObjectData>();
				playableObjectData.fromId = playableUnit.id;
				playableObjectData.dataInt = m_DataInt.value;
				playableObjectData.dataFloat = m_DataFloat.value;
				playableObjectData.dataStr = m_DataStr.value;
				ClassManager.Free(playableObjectData);
			}
		}
		ListPool2<PlayableUnit>.Release(list);
		m_Out.Call(flow);
	}
}
