using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("修改Entity 行为树参数", 0)]
[Category("世界/通用")]
[Description("通用玩法，修改Entity 行为树参数")]
public class SetBehaviourTreeParameter : WorldFlowNode
{
	private FlowOutput m_Out;

	public EntityInput<EntityHandle> m_EntityInput;

	private ValueInput<int> m_GraphParameter;

	private ValueInput<string> m_TargetBBParameterName;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_EntityInput = AddEntityInput<EntityHandle>("目标Entity");
		m_GraphParameter = AddValueInput<int>("蓝图字段");
		m_TargetBBParameterName = AddValueInput<string>("目标行为树字段");
		m_Out = AddFlowOutput("Out");
	}

	private void OnFlowInput(Flow flow)
	{
		if (m_EntityInput == null)
		{
			return;
		}
		BehaviourTreeOwner[] components = m_EntityInput.value.entity.data.transform.gameObject.GetComponents<BehaviourTreeOwner>();
		if (components == null || components.Length == 0)
		{
			return;
		}
		BehaviourTreeOwner[] array = components;
		foreach (BehaviourTreeOwner behaviourTreeOwner in array)
		{
			if (!(behaviourTreeOwner == null) && !(behaviourTreeOwner.graph == null))
			{
				IBlackboard blackboard = behaviourTreeOwner.graph.blackboard;
				if (blackboard != null)
				{
					blackboard.SetVariableValue(m_TargetBBParameterName.value, m_GraphParameter.value);
					break;
				}
			}
		}
		m_Out.Call(flow);
	}
}
