using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint.Input;

[Name("禁用输入分组", 0)]
[Category("世界/副本")]
[Description("禁用输入分组，通过dungeon_input_limit_set内的group字段设置输入限制")]
public class ForbidInputGroupNode : WorldFlowNode
{
	[Name("是否禁用(连接优先采纳)", 0)]
	private ValueInput<bool> m_isForbidInput;

	[Name("是否禁用", 0)]
	public BBParameter<bool> isForbid;

	[Name("分组ID(GroupID)", 0)]
	public BBParameter<int> groupID;

	[Name("蓝图结束时还原", 0)]
	public BBParameter<bool> revertOnStop;

	[Name("是否禁用", 0)]
	private ValueOutput<bool> m_IsForbidOut;

	[Name("分组ID(GroupID)", 0)]
	private ValueOutput<int> m_groupIDOut;

	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		m_isForbidInput = AddValueInput<bool>("是否禁用(连接优先采纳)");
		AddFlowInput("In", OnFlowInput);
		m_Out = AddFlowOutput("Out");
		m_IsForbidOut = AddValueOutput("是否禁用", () => isForbid.value);
		m_groupIDOut = AddValueOutput("分组ID(GroupID)", () => groupID.value);
	}

	private void OnFlowInput(Flow flow)
	{
		InputManager.ForbidInputActionsByGroup(IsForbid(), groupID.value);
		m_Out.Call(flow);
	}

	private bool IsForbid()
	{
		if (!m_isForbidInput.isConnected)
		{
			return isForbid.value;
		}
		return m_isForbidInput.value;
	}

	protected override void OnStop()
	{
		base.OnStop();
		if ((revertOnStop == null || revertOnStop.value) && IsForbid())
		{
			InputManager.ForbidInputActionsByGroup(forbid: false, groupID.value);
		}
	}
}
