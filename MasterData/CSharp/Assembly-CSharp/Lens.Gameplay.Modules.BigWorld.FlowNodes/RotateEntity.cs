using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("旋转", 0)]
[Category("WorldNodes/Functions/Entity/移动&旋转")]
[Description("将单位以一定角度旋转")]
[ContextDefinedOutputs(new Type[] { typeof(EntityHandle) })]
public class RotateEntity : FlowNode
{
	private FlowInput _input;

	private FlowOutput _output;

	private EntityInput<EntityHandle> _entity;

	private ValueInput<Vector3> eulers;

	protected override void RegisterPorts()
	{
		_input = AddFlowInput(" ", (Flow f) =>
		{
			if (!(_entity.value.entity is AliveEntity aliveEntity))
			{
				_output.Call(f);
			}
			else
			{
				aliveEntity.Rotate(eulers.value);
				_output.Call(f);
			}
		});
		_output = AddFlowOutput(" ");
		_entity = AddEntityInput<EntityHandle>("Entity");
		eulers = AddValueInput<Vector3>("Eulers");
	}

	[ContextMenu("关联文档")]
	public void URL()
	{
		Application.OpenURL("https://ooia5293gn.feishu.cn/wiki/OJeYwnRkziwWZqktDEBcFj2EnQc");
	}
}
