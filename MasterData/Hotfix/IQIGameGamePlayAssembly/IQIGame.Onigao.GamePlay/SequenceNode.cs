using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

public class SequenceNode : CompositeNode
{
	private readonly List<BehaviorTreeNode> _children = new List<BehaviorTreeNode>();

	private readonly List<int> _childPriorities;

	private readonly List<int> _executionOrder = new List<int>();

	private int _currentIndex;

	private NodeState _currentState = NodeState.Running;

	private bool _activeChildEntered;

	private bool _executionOrderDirty = true;

	public override IReadOnlyList<BehaviorTreeNode> Children => _children;

	public SequenceNode(IReadOnlyList<int> childPriorities)
	{
		_childPriorities = ((childPriorities == null) ? new List<int>() : new List<int>(childPriorities));
		nodeName = "Sequence";
	}

	public SequenceNode()
		: this(null)
	{
	}

	public override void AddChild(BehaviorTreeNode child)
	{
		_children.Add(child);
		_executionOrderDirty = true;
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
		EnsureExecutionOrder();
		if (_currentIndex >= 0)
		{
			return _currentIndex < _executionOrder.Count;
		}
		return false;
	}

	private BehaviorTreeNode GetCurrentChild()
	{
		return _children.get_Item(_executionOrder.get_Item(_currentIndex));
	}

	private void EnterCurrentChild()
	{
		if (!_activeChildEntered && HasValidCurrentChild())
		{
			GetCurrentChild().OnEnter();
			_activeChildEntered = true;
		}
	}

	private void ExitCurrentChild()
	{
		if (_activeChildEntered && HasValidCurrentChild())
		{
			GetCurrentChild().OnExit();
			_activeChildEntered = false;
		}
	}

	private void ResetState()
	{
		_currentIndex = 0;
		_currentState = NodeState.Running;
		_activeChildEntered = false;
	}

	public override NodeState Execute()
	{
		EnsureExecutionOrder();
		while (_currentIndex < _executionOrder.Count)
		{
			EnterCurrentChild();
			NodeState nodeState = (_currentState = GetCurrentChild().Execute());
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
		}
		ResetState();
		return NodeState.Success;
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
			GetCurrentChild().OnUpdate(deltaTime);
		}
		base.OnUpdate(deltaTime);
	}

	private void EnsureExecutionOrder()
	{
		if (_executionOrderDirty)
		{
			_executionOrder.Clear();
			for (int i = 0; i < _children.Count; i++)
			{
				_executionOrder.Add(i);
			}
			if (_childPriorities.Count > 0)
			{
				_executionOrder.Sort(CompareChildPriority);
			}
			_executionOrderDirty = false;
		}
	}

	private int CompareChildPriority(int leftIndex, int rightIndex)
	{
		bool flag = leftIndex < _childPriorities.Count;
		bool flag2 = rightIndex < _childPriorities.Count;
		if (flag & flag2)
		{
			int num = _childPriorities.get_Item(leftIndex).CompareTo(_childPriorities.get_Item(rightIndex));
			if (num != 0)
			{
				return num;
			}
		}
		else if (flag != flag2)
		{
			if (!flag)
			{
				return 1;
			}
			return -1;
		}
		return leftIndex.CompareTo(rightIndex);
	}
}
