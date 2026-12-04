using System.Collections.Generic;
using FlowCanvas;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("投放随机交互物", 0)]
[Category("关卡Action/交互物")]
public class Flow_Action_SpawnRandomInteract : Flow_Action_Base
{
	private FlowInput ResetInput;

	[Header("投放点随机列表")]
	public List<Flow_EventNameWeightData> EventNameList = new List<Flow_EventNameWeightData>();

	[Header("InstanceId随机列表")]
	public List<Flow_InstanceIdWeightData> InstanceIdList = new List<Flow_InstanceIdWeightData>();

	[Header("投放数量，必须小于投放点列表长度")]
	public int SpawnNum = 1;

	[Header("是否允许重复InstanceId")]
	public bool RepeatableInstance;

	[Header("指定阵营，默认中立")]
	public FlowEnum_SpawnInteractCampType Camp = FlowEnum_SpawnInteractCampType.Third;

	[Header("指定队伍ID，0为默认，负数哒咩")]
	public int TeamId;

	[Header("图销毁自动移除")]
	public bool AutoDespawn = true;

	public override string name => "投放随机交互物";

	protected override void OnRegisterExtraPorts(FlowNode node)
	{
		base.OnRegisterExtraPorts(node);
		ResetInput = node.AddFlowInput("RESET", OnResetInput, "RESET");
	}

	private void OnResetInput(Flow f)
	{
	}
}
