using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class PlayAnimationNode : BehaviorTreeNode
{
	private string _animationName;

	private float _duration;

	private float _elapsedTime;

	private NodeState _currentState = NodeState.Running;

	public PlayAnimationNode(string animationName, float duration = 0f)
	{
		_animationName = animationName;
		_duration = duration;
		nodeName = "PlayAnimation";
	}

	public override void Init(BehaviorTreeBlackboard blackboard)
	{
		base.Init(blackboard);
	}

	public override NodeState Execute()
	{
		if (blackboard == null)
		{
			return NodeState.Failure;
		}
		HomeLandNpcEntity npcEntity = blackboard.npcEntity;
		if (npcEntity == null || !npcEntity.isSuccessfullyLoaded)
		{
			return NodeState.Failure;
		}
		AnimatorAgent animator = npcEntity.GetAnimator();
		if (animator == null)
		{
			return NodeState.Failure;
		}
		animator.CrossFade(Animator.StringToHash(_animationName), 0f);
		if (_duration > 0f)
		{
			if (_elapsedTime >= _duration)
			{
				_currentState = NodeState.Success;
			}
			else
			{
				_currentState = NodeState.Running;
			}
		}
		else
		{
			_currentState = NodeState.Success;
		}
		return _currentState;
	}

	public override void OnUpdate(float deltaTime)
	{
		_elapsedTime += deltaTime;
		base.OnUpdate(deltaTime);
	}

	public override void OnEnter()
	{
		_elapsedTime = 0f;
		_currentState = NodeState.Running;
		base.OnEnter();
	}

	public override void OnExit()
	{
		base.OnExit();
		_elapsedTime = 0f;
	}
}
