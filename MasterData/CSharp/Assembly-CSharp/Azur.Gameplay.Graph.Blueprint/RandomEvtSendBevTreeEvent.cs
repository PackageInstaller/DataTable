using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.FlowNodes.EventNodes;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("随机事件-发送消息给行为树", 0)]
[Category("世界/随机事件")]
[Description("随机事件-发送消息给行为树")]
public class RandomEvtSendBevTreeEvent : WorldFlowNode
{
	[BlackboardOnly]
	public BBParameter<int> intValue;

	[BlackboardOnly]
	public BBParameter<string> strValue;

	[BlackboardOnly]
	public BBParameter<Vector3> v3Value;

	[BlackboardOnly]
	public BBParameter<int> intListValue;

	[HideInInspector]
	[GatherPortsCallback]
	[SerializeField]
	public List<SendParamEventComp> m_SendParamCompList = new List<SendParamEventComp>();

	private ValueInput<List<int>> m_InputEntityIdList;

	private List<int> m_EntityList = new List<int>();

	private bool m_ShowFoldout;

	protected override void RegisterPorts()
	{
		AddFlowInput(" ", OnInput);
		m_InputEntityIdList = AddValueInput<List<int>>("entity id列表");
		if (m_SendParamCompList != null)
		{
			for (int i = 0; i < m_SendParamCompList.Count; i++)
			{
				m_SendParamCompList.get_Item(i).Init(this);
			}
		}
	}

	private void OnInput(Flow f)
	{
		status = Status.Running;
		RandomEvtGraphArgs randomEvtGraphArgs = ClassManager.Get<RandomEvtGraphArgs>();
		int blackBoardValue = GraphHelper.GetBlackBoardValue<int>(graphBlackboard, "eventId");
		int blackBoardValue2 = GraphHelper.GetBlackBoardValue<int>(graphBlackboard, "entityGroupId");
		randomEvtGraphArgs.InitBevTree(blackBoardValue, blackBoardValue2);
		m_EntityList.Clear();
		for (int i = 0; i < m_SendParamCompList.Count; i++)
		{
			m_SendParamCompList.get_Item(i).GetEntityList(m_EntityList);
		}
		if (m_InputEntityIdList.value != null)
		{
			m_EntityList.AddRange(m_InputEntityIdList.value);
		}
		randomEvtGraphArgs.SetEntityList(m_EntityList);
		VarList varList = VarList.Get();
		varList.AddInt(0);
		varList.AddObject(null);
		varList.AddObject(randomEvtGraphArgs);
		for (int j = 3; j <= 10; j++)
		{
			varList.AddObject(null);
		}
		if (intValue != null && !string.IsNullOrEmpty(intValue.name))
		{
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			dictionary.set_Item(intValue.name, intValue.value);
			varList.SetVar(3, new Var(dictionary));
		}
		if (strValue != null && !string.IsNullOrEmpty(strValue.name))
		{
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
			dictionary2.set_Item(strValue.name, strValue.value);
			varList.SetVar(5, new Var(dictionary2));
		}
		if (v3Value != null && !string.IsNullOrEmpty(v3Value.name))
		{
			Dictionary<string, Vector3> dictionary3 = new Dictionary<string, Vector3>();
			dictionary3.set_Item(v3Value.name, v3Value.value);
			varList.SetVar(6, new Var(dictionary3));
		}
		for (int k = 0; k < m_SendParamCompList.Count; k++)
		{
			m_SendParamCompList.get_Item(k).FillParam(varList);
		}
		EventAdapter<EGraphEvent>.instance.Dispatch(EGraphEvent.OnRandomEvtSendToBevTreeEvt, varList);
		ClassManager.Free(randomEvtGraphArgs);
		status = Status.Success;
	}
}
