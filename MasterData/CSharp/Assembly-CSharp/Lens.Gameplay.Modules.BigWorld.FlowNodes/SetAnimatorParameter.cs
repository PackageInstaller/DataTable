using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("设置animator参数", 0)]
[Category("WorldNodes/Functions/Entity/动画")]
[Description("设置animator参数")]
[ContextDefinedInputs(new Type[] { typeof(EntityHandle) })]
[ContextDefinedOutputs(new Type[] { typeof(Vector3) })]
public class SetAnimatorParameter : FlowNode
{
	private FlowInput _in;

	private FlowOutput _out;

	[RequiredField]
	private EntityInput<EntityHandle> targetEntity;

	private ValueInput<string> boolParameterName;

	private ValueInput<bool> boolValue;

	private Flow flow;

	private Animator _animator;

	protected override void RegisterPorts()
	{
		_in = AddFlowInput("", OnInput);
		_out = AddFlowOutput("");
		targetEntity = AddEntityInput<EntityHandle>("TargetEntity");
		boolParameterName = AddValueInput<string>("boolParameterName");
		boolValue = AddValueInput<bool>("boolValue");
	}

	private void OnInput(Flow f)
	{
		flow = f;
		_animator = GetObjectAnimator();
		_animator.SetBool(boolParameterName.value, boolValue.value);
		_out.Call(f);
	}

	private Animator GetObjectAnimator()
	{
		if (!(targetEntity.value.entity is AliveEntity aliveEntity))
		{
			return null;
		}
		GameObject gameObject = aliveEntity.model.gameObject;
		Animator animator = gameObject.GetComponent<Animator>();
		if (animator == null)
		{
			animator = gameObject.GetComponentInChildren<Animator>(includeInactive: true);
		}
		return animator;
	}
}
