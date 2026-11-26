using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Framework.UI.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 向玩法IDs发送消息", 0)]
[Category("世界/玩法")]
[Description("通用玩法，向玩法IDs发送消息")]
public class PlayableSendOtherUnitCustomEvent : WorldFlowNode
{
	private FlowOutput m_Out;

	private ValueInput<int> m_ValueToUnitId;

	private ValueInput<List<int>> m_ValueToUnitIds;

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
		m_ValueToUnitId = AddValueInput<int>("To UnitId");
		m_ValueToUnitIds = AddValueInput<List<int>>("To UnitId List");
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
		List<int> list = ListPool2<int>.Get();
		if (m_ValueToUnitIds.value != null)
		{
			list.AddRange(m_ValueToUnitIds.value);
		}
		if (!list.Contains(m_ValueToUnitId.value))
		{
			list.Add(m_ValueToUnitId.value);
		}
		foreach (int item in list)
		{
			if (item <= 0)
			{
				continue;
			}
			PlayableUnit unit = AzurWorld.PlayableUnitMgr.GetUnit(item);
			if (unit != null)
			{
				if (autoSetCustomData)
				{
					unit.CustomDataInt = m_DataInt.value;
				}
				if (unit.node != null)
				{
					PlayableObjectData playableObjectData = ClassManager.Get<PlayableObjectData>();
					playableObjectData.fromId = playableUnit.id;
					playableObjectData.dataInt = m_DataInt.value;
					playableObjectData.dataFloat = m_DataFloat.value;
					playableObjectData.dataStr = m_DataStr.value;
					unit.node.DoOtherUnitCustomEvent(m_ValueEventId.value, playableObjectData);
					ClassManager.Free(playableObjectData);
				}
			}
		}
		ListPool2<int>.Release(list);
		m_Out.Call(flow);
	}
}
