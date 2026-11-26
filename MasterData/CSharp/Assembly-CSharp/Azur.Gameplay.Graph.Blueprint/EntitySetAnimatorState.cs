using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("设置 Entity Animator 动画状态机", 0)]
[Category("世界/通用/战斗")]
[Description("设置 Entity Animator 动画状态机")]
public class EntitySetAnimatorState : WorldFlowNode
{
	[Name("目标EntityId列表", 0)]
	public ValueInput<List<int>> m_EntityIdList;

	[Name("动画状态", 0)]
	public ValueInput<string> m_AnimatorState;

	[Name("开关", 0)]
	public ValueInput<bool> m_AnimatorToggle;

	private FlowOutput m_SuccessOutput;

	protected override void RegisterPorts()
	{
		AddFlowInput("设置", OnInput);
		m_EntityIdList = AddValueInput<List<int>>("目标EntityID列表");
		m_AnimatorState = AddValueInput<string>("动画状态名");
		m_AnimatorToggle = AddValueInput<bool>("开关");
		m_SuccessOutput = AddFlowOutput("成功");
	}

	protected void OnInput(Flow flow)
	{
		for (int i = 0; i < m_EntityIdList.value.Count; i++)
		{
			EntityHandle entityHandle = EntityManager.GetEntity(m_EntityIdList.value.get_Item(i));
			if (entityHandle != null && entityHandle.entity != null && entityHandle.entity is MonsterEntity monsterEntity && m_AnimatorState.value != null)
			{
				monsterEntity.data.animator.SetBool(AnimParamHash.ToHash(m_AnimatorState.value), m_AnimatorToggle.value);
			}
		}
		m_SuccessOutput.Call(flow);
	}
}
