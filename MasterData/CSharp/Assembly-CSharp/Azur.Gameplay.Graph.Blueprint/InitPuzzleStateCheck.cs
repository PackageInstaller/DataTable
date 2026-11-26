using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("—————初始化玩法状态检查—————", 0)]
[Category("世界/玩法")]
[Description("初始化玩法的时候，检查当前玩法的状态，并执行初始化功能\n【如果要用,不要设置超过60的自定义状态数据,不要设置超过玩法最大步数之后的状态】")]
[HasRefreshButton]
public class InitPuzzleStateCheck : WorldFlowNode
{
	private EntityInput<EntityHandle> m_entityInput;

	private ValueInput<int> m_valueInput;

	private FlowInput m_flowInput;

	private FlowOutput m_flowOutput;

	private FlowOutput m_flowError;

	private List<FlowOutput> m_Outputs = new List<FlowOutput>();

	private FlowOutput m_CompleteOutput;

	private FlowOutput m_FinishOutput;

	[Name("是否有自定义数据", 0)]
	[GatherPortsCallback]
	public bool isHaveCustom;

	public List<EWorldObjectStateType> stateTypes = new List<EWorldObjectStateType>();

	protected override void RegisterPorts()
	{
		m_flowInput = AddFlowInput("In", OnFlowInput);
		if (isHaveCustom)
		{
			m_flowOutput = AddFlowOutput("Custom True");
			m_flowError = AddFlowOutput("Custom False");
		}
		m_entityInput = AddEntityInput<EntityHandle>("目标Entity");
		if (isHaveCustom)
		{
			m_valueInput = AddValueInput<int>("Check Custom State");
		}
		for (int i = 0; i < stateTypes.Count; i++)
		{
			m_Outputs.Add(AddFlowOutput($"State {stateTypes.get_Item(i)}"));
		}
		m_CompleteOutput = AddFlowOutput("State Complete");
		m_FinishOutput = AddFlowOutput("已经领最终奖");
	}

	private void OnFlowInput(Flow flow)
	{
		if (GetIsFinish())
		{
			m_FinishOutput.Call(flow);
		}
		else if (GetIsComplete())
		{
			m_CompleteOutput.Call(flow);
		}
		else if (!CheckAllEvent(flow) && isHaveCustom)
		{
			int state = GetState();
			if (state != int.MinValue && m_valueInput.value == state)
			{
				m_flowOutput.Call(flow);
			}
			else if (isHaveCustom)
			{
				m_flowError.Call(flow);
			}
		}
	}

	private bool CheckAllEvent(Flow flow)
	{
		int state = GetState();
		if (stateTypes.Contains((EWorldObjectStateType)state))
		{
			int index = stateTypes.IndexOf((EWorldObjectStateType)state);
			m_Outputs.get_Item(index).Call(flow);
			return true;
		}
		return false;
	}

	private bool GetIsComplete()
	{
		PlayableObject playableObject;
		return PlayableGraphHelper.GetPlayableUnit(graphTarget, out playableObject)?.stateComplete ?? GraphHelper.GetGraphContinerComplate(m_entityInput.value, graphTarget);
	}

	private bool GetIsFinish()
	{
		PlayableObject playableObject;
		return PlayableGraphHelper.GetPlayableUnit(graphTarget, out playableObject)?.IsFinish() ?? GraphHelper.GetGraphContinerComplate(m_entityInput.value, graphTarget);
	}

	private int GetState()
	{
		PlayableObject playableObject;
		return PlayableGraphHelper.GetPlayableUnit(graphTarget, out playableObject)?.stateStep ?? GraphHelper.GetGraphContinerState(m_entityInput.value, graphTarget);
	}
}
