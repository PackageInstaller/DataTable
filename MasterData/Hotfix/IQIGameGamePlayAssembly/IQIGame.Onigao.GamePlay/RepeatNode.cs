using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

public class RepeatNode : CompositeNode
{
	private List<BehaviorTreeNode> _children = new List<BehaviorTreeNode>();

	private int _currentIndex;

	private int _repeatCount;

	private int _maxRepeats = -1;

	private NodeState _currentState = NodeState.Running;

	private bool _activeChildEntered;

	public override IReadOnlyList<BehaviorTreeNode> Children => _children;

	public RepeatNode(int maxRepeats = -1)
	{
		_maxRepeats = maxRepeats;
		nodeName = ((maxRepeats == -1) ? "Repeat(∞)" : $"Repeat({_maxRepeats})");
	}

	public override void AddChild(BehaviorTreeNode child)
	{
		_children.Add(child);
		if (blackboard != null)
		{
			child.Init(blackboard);
		}
	}

	public override void Init(BehaviorTreeBlackboard blackboard)
	{
		base.Init(blackboard);
		foreach (BehaviorTreeNode child in _children)
		{
			child.Init(blackboard);
		}
	}

	private bool HasValidCurrentChild()
	{
		if (_currentIndex >= 0)
		{
			return _currentIndex < _children.Count;
		}
		return false;
	}

	private void EnterCurrentChild()
	{
		if (!_activeChildEntered && HasValidCurrentChild())
		{
			_children.get_Item(_currentIndex).OnEnter();
			_activeChildEntered = true;
		}
	}

	private void ExitCurrentChild()
	{
		if (_activeChildEntered && HasValidCurrentChild())
		{
			_children.get_Item(_currentIndex).OnExit();
			_activeChildEntered = false;
		}
	}

	private void ResetState()
	{
		_repeatCount = 0;
		_currentIndex = 0;
		_currentState = NodeState.Running;
		_activeChildEntered = false;
	}

	public override NodeState Execute()
	{
		if (_children.Count == 0)
		{
			return NodeState.Failure;
		}
		if (_maxRepeats != -1 && _repeatCount >= _maxRepeats)
		{
			ResetState();
			return NodeState.Success;
		}
		EnterCurrentChild();
		NodeState nodeState = (_currentState = _children.get_Item(_currentIndex).Execute());
		if (nodeState == NodeState.Running)
		{
			return NodeState.Running;
		}
		ExitCurrentChild();
		if (nodeState == NodeState.Failure)
		{
			ResetState();
			return NodeState.Failure;
		}
		_currentIndex++;
		if (_currentIndex >= _children.Count)
		{
			_currentIndex = 0;
			_repeatCount++;
			if (_maxRepeats != -1 && _repeatCount >= _maxRepeats)
			{
				ResetState();
				return NodeState.Success;
			}
		}
		EnterCurrentChild();
		return NodeState.Running;
	}

	public override void OnEnter()
	{
		ResetState();
		EnterCurrentChild();
		base.OnEnter();
	}

	public override void OnExit()
	{
		ExitCurrentChild();
		ResetState();
		base.OnExit();
	}

	public override void OnUpdate(float deltaTime)
	{
		if (_activeChildEntered && HasValidCurrentChild())
		{
			_children.get_Item(_currentIndex).OnUpdate(deltaTime);
		}
		base.OnUpdate(deltaTime);
	}

	public int GetCurrentRepeatCount()
	{
		return _repeatCount;
	}

	public int GetMaxRepeats()
	{
		return _maxRepeats;
	}

	public bool IsInfiniteRepeat()
	{
		return _maxRepeats == -1;
	}
}
