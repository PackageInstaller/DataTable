using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("移动", 0)]
[Category("WorldNodes/Functions/Entity/移动&旋转")]
[Description("将单位向目标方向移动")]
[ContextDefinedOutputs(new Type[] { typeof(Vector3) })]
public class TranslateEntity : FlowNode
{
	private FlowInput _input;

	private FlowOutput _output;

	private EntityInput<EntityHandle> _entity;

	private ValueInput<Vector3> direction;

	protected override void RegisterPorts()
	{
		_input = AddFlowInput(" ", (Flow f) =>
		{
			if (_entity.value.entity.deltaTimeFrame > 0f)
			{
				_entity.value.GetEntity<AliveEntity>().Translate(direction.value / _entity.value.entity.deltaTimeFrame);
			}
			_output.Call(f);
		});
		_output = AddFlowOutput(" ");
		_entity = AddEntityInput<EntityHandle>("Entity");
		direction = AddValueInput<Vector3>("Translation");
	}

	[ContextMenu("关联文档")]
	public void URL()
	{
		Application.OpenURL("https://ooia5293gn.feishu.cn/wiki/OJeYwnRkziwWZqktDEBcFj2EnQc");
	}
}
