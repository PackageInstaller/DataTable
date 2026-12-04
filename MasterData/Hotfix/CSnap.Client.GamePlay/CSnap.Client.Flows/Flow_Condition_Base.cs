using FlowCanvas;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Client.Flows;

public class Flow_Condition_Base : EventNode_Custom, ISerializationCallbackReceiver
{
	[ParadoxNotion.Design.Header("EventName")]
	public string CheckEventName;

	[ParadoxNotion.Design.Header("是否打印输出(只在编辑器模式下)")]
	public bool PrintLog;

	protected FlowInput mInput;

	protected FlowInput mUnRegister;

	protected FlowOutput mOutput;

	protected override void RegisterPorts()
	{
		mInput = AddFlowInput("INPUT", PointerIn, "In");
		mUnRegister = AddFlowInput("UNREGISTER", UnRegister, "UnRegister");
		mOutput = AddFlowOutput("触发", "Out");
	}

	protected void PointerIn(Flow f)
	{
	}

	protected void UnRegister(Flow f)
	{
	}
}
