using CSnap.Core;
using CustomGamePlay;
using FlowCanvas;
using FlowCanvas.Nodes;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Client;

public class EventNode_Custom : EventNode
{
	protected FlowOutput OnChangedTips;

	[ParadoxNotion.Design.Header("节点激活类型")]
	public EFlowEventNodeType NodeType;

	[ParadoxNotion.Design.Header("响应次数,响应次数为负数表示持续监听,不可配置为0")]
	public int InvokeNum = -1;

	[HideInInspector]
	public bool bInvokeState;

	public World mWorld { get; set; }

	protected override void RegisterPorts()
	{
		OnChangedTips = AddFlowOutput("触发提示", "Tips");
	}
}
public class EventNode_Custom<T> : EventNode<T> where T : Component
{
	protected override void RegisterPorts()
	{
	}
}
