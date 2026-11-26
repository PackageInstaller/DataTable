using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.Interface;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 移动Entity到目标玩法对象所在位置", 0)]
[Category("世界/玩法")]
[Description("移动Entity到目标玩法对象所在位置")]
public class PlayableMoveEntityToTargetLocal : WorldFlowNode
{
	private ValueInput<EntityHandle> m_Entity;

	private ValueInput<int> m_TargetIndex;

	private ValueInput<Vector3> m_LocalPosition;

	private ValueInput<Vector3> m_LocalRotation;

	private FlowOutput m_FlowOutput;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_FlowOutput = AddFlowOutput("Out");
		m_Entity = AddValueInput<EntityHandle>("Entity");
		m_TargetIndex = AddValueInput<int>("目标索引");
		m_LocalPosition = AddValueInput<Vector3>("本地坐标偏移");
		m_LocalRotation = AddValueInput<Vector3>("本地朝向偏移");
	}

	private void OnFlowInput(Flow flow)
	{
		Transform transform = GetEntity().entity.transform.gameObject.transform;
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null)
		{
			IPlayableObject playableObject2 = playableUnit.FindIPlayableObject(m_TargetIndex.value);
			if (playableObject2 != null && playableObject2.TryGetWorldEntity(out var entityHandle))
			{
				Transform transform2 = entityHandle.entity.transform.gameObject.transform;
				transform.position = transform2.TransformPoint(m_LocalPosition.value);
				transform.rotation = transform2.rotation * Quaternion.Euler(m_LocalRotation.value);
			}
		}
		m_FlowOutput.Call(flow);
	}

	private EntityHandle GetEntity()
	{
		return m_Entity?.value ?? entity;
	}
}
