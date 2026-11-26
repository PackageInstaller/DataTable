using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("播放动画", 0)]
[Category("WorldNodes/Functions/Entity/动画")]
[Description("使用animator")]
[ContextDefinedInputs(new Type[] { typeof(EntityHandle) })]
[ContextDefinedOutputs(new Type[] { typeof(Vector3) })]
public class PlayAnimation : FlowNode, IRunning, IGraphElement
{
	private FlowInput _in;

	private FlowInput _play;

	private FlowOutput _out;

	private FlowOutput _update;

	private FlowOutput _finish;

	[RequiredField]
	private EntityInput<EntityHandle> targetEntity;

	private ValueInput<string> animationName;

	private ValueInput<float> crossFadeTime;

	private ValueInput<float> endProgress;

	private Flow flow;

	private Animator _animator;

	public bool isRunning { get; set; }

	protected override void RegisterPorts()
	{
		_in = AddFlowInput("", OnInput);
		_play = AddFlowInput("Play", OnInput);
		_out = AddFlowOutput("Start");
		_update = AddFlowOutput("Update");
		_finish = AddFlowOutput("Completed");
		targetEntity = AddEntityInput<EntityHandle>("TargetEntity");
		animationName = AddValueInput<string>("动画名称", "animationName");
		crossFadeTime = AddValueInput<float>("过渡时间", "crossFadeTime");
		endProgress = AddValueInput<float>("完结进度", "endProgress");
	}

	private void OnInput(Flow f)
	{
		flow = f;
		_animator = GetObjectAnimator();
		_animator?.CrossFade(animationName.value, crossFadeTime.value);
		flowGraph.StartRunning(this);
		_out.Call(f);
	}

	public void Running()
	{
		AnimatorStateInfo currentAnimatorStateInfo = _animator.GetCurrentAnimatorStateInfo(0);
		if (currentAnimatorStateInfo.IsName(animationName.value))
		{
			if (currentAnimatorStateInfo.normalizedTime >= endProgress.value)
			{
				flowGraph.StopRunning(this);
				_finish.Call(flow);
			}
			_update.Call(flow);
		}
	}

	private Animator GetObjectAnimator()
	{
		if (!(targetEntity?.value.entity is AliveEntity aliveEntity))
		{
			return null;
		}
		if (aliveEntity.model.Get<Animator>() != null)
		{
			return aliveEntity.model.Get<Animator>();
		}
		GameObject gameObject = aliveEntity.model?.gameObject;
		Animator animator = gameObject?.GetComponent<Animator>();
		if (animator == null)
		{
			animator = gameObject?.GetComponentInChildren<Animator>(includeInactive: true);
		}
		return animator;
	}
}
