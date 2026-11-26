using System;
using Azur.Gameplay.Core;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Name("【检查点】开启/关闭检查点", 0)]
[Category("世界/玩法")]
[Description("向服务端发送开启或关闭检查点请求，通过勾选开启/关闭来控制行为")]
public class CheckpointOpenNode : WorldFlowNode
{
	[Name("开启检查点", 0)]
	[GatherPortsCallback]
	public bool openCheckPoint;

	[Name("关闭检查点", 0)]
	[GatherPortsCallback]
	public bool closeCheckPoint;

	[Name("检查点类型", 0)]
	[ShowIf("m_EditorOpen", 1, false)]
	public CheckPointType openType;

	[Name("关闭检查点类型", 0)]
	[ShowIf("m_EditorClose", 1, false)]
	public CheckPointType closeType;

	private ValueInput<int> m_CheckpointId;

	private ValueInput<int> m_OpenParam;

	private ValueInput<int> m_CloseParam;

	private FlowOutput m_OpenSuccess;

	private FlowOutput m_OpenFailed;

	private FlowOutput m_CloseSuccess;

	private FlowOutput m_CloseFailed;

	protected override void RegisterPorts()
	{
		m_CheckpointId = AddValueInput<int>("CheckpointId");
		if (openCheckPoint)
		{
			m_OpenParam = AddValueInput<int>("开启参数(玩法/任务Id)");
			m_OpenSuccess = AddFlowOutput("OpenSuccess");
			m_OpenFailed = AddFlowOutput("OpenFailed");
		}
		if (closeCheckPoint)
		{
			m_CloseParam = AddValueInput<int>("关闭参数(玩法/任务Id)");
			m_CloseSuccess = AddFlowOutput("CloseSuccess");
			m_CloseFailed = AddFlowOutput("CloseFailed");
		}
		AddFlowInput("In", OnExecute);
	}

	private void OnExecute(Flow flow)
	{
		int value = m_CheckpointId.value;
		if (openCheckPoint)
		{
			int num = ((m_OpenParam != null) ? m_OpenParam.value : 0);
			StoreManager.GetStore<PlayableStore>().RequestOpenCheckpoint(value, VarList.Get() < (int)openType < num, (int errorCode, bool success) =>
			{
				if (success)
				{
					m_OpenSuccess?.Call(Flow.New);
				}
				else
				{
					m_OpenFailed?.Call(Flow.New);
				}
			});
		}
		if (!closeCheckPoint)
		{
			return;
		}
		int num2 = ((m_CloseParam != null) ? m_CloseParam.value : 0);
		StoreManager.GetStore<PlayableStore>().RequestCloseCheckpoint(value, VarList.Get() < (int)closeType < num2, (int errorCode, bool success) =>
		{
			if (success)
			{
				m_CloseSuccess?.Call(Flow.New);
			}
			else
			{
				m_CloseFailed?.Call(Flow.New);
			}
		});
	}
}
