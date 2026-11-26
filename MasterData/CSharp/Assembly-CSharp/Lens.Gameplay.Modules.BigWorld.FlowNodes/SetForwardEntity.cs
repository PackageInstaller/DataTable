using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("修改朝向", 0)]
[Category("WorldNodes/Functions/Entity/移动&旋转")]
[Description("改变实体朝向")]
[ContextDefinedOutputs(new Type[] { typeof(EntityHandle) })]
public class SetForwardEntity : FlowNode
{
	private FlowInput _input;

	private FlowOutput _output;

	private EntityInput<EntityHandle> _entity;

	private ValueInput<Vector3> foward;

	private ValueInput<float> lerpSpeed;

	protected override void RegisterPorts()
	{
		_input = AddFlowInput(" ", (Flow f) =>
		{
			Quaternion b = Quaternion.LookRotation(foward.value);
			Quaternion rotation = Quaternion.Slerp(_entity.value.entity.transform.rotation, b, flowGraph.deltaTime * lerpSpeed.value);
			_entity.value.entity.transform.rotation = rotation;
			_output.Call(f);
		});
		_output = AddFlowOutput(" ");
		_entity = AddEntityInput<EntityHandle>("Entity");
		foward = AddValueInput<Vector3>("foward");
		lerpSpeed = AddValueInput<float>("lerpSpeed");
	}

	[ContextMenu("关联文档")]
	public void URL()
	{
		Application.OpenURL("https://ooia5293gn.feishu.cn/wiki/OJeYwnRkziwWZqktDEBcFj2EnQc");
	}
}
