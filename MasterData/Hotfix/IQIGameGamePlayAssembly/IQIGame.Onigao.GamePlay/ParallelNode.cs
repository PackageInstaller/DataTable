using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

public class ParallelNode : CompositeNode
{
	private List<BehaviorTreeNode> _children = new List<BehaviorTreeNode>();

	private NodeState[] _childStates;

	private bool _allDone;

	private bool[] _childEntered;

	public override IReadOnlyList<BehaviorTreeNode> Children => _children;

	public ParallelNode()
	{
		nodeName = "Parallel";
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
		_childStates = new NodeState[_children.Count];
		_childEntered = new bool[_children.Count];
		ResetState();
	}

	private void ResetState()
	{
		if (_childStates != null)
		{
			for (int i = 0; i < _childStates.Length; i++)
			{
				_childStates[i] = NodeState.Running;
				_childEntered[i] = false;
			}
		}
	}

	private void EnterAllChildren()
	{
		for (int i = 0; i < _children.Count; i++)
		{
			if (!_childEntered[i])
			{
				_children.get_Item(i).OnEnter();
				_childEntered[i] = true;
			}
		}
	}

	private void ExitChild(int index)
	{
		if (index >= 0 && index < _children.Count && _childEntered[index])
		{
			_children.get_Item(index).OnExit();
			_childEntered[index] = false;
		}
	}

	private void ExitAllRunningChildren()
	{
		for (int i = 0; i < _children.Count; i++)
		{
			ExitChild(i);
		}
	}

	public override NodeState Execute()
	{
		if (_children.Count == 0)
		{
			return NodeState.Success;
		}
		bool flag = true;
		for (int i = 0; i < _children.Count; i++)
		{
			if (_childStates[i] == NodeState.Running)
			{
				NodeState nodeState = _children.get_Item(i).Execute();
				_childStates[i] = nodeState;
				if (nodeState != NodeState.Running)
				{
					ExitChild(i);
				}
				if (nodeState == NodeState.Failure)
				{
					ExitAllRunningChildren();
					ResetState();
					return NodeState.Failure;
				}
			}
		}
		for (int j = 0; j < _childStates.Length; j++)
		{
			if (_childStates[j] != NodeState.Success)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			ResetState();
			return NodeState.Success;
		}
		return NodeState.Running;
	}

	public override void OnEnter()
	{
		ResetState();
		EnterAllChildren();
		base.OnEnter();
	}

	public override void OnExit()
	{
		ExitAllRunningChildren();
		ResetState();
		base.OnExit();
	}

	public override void OnUpdate(float deltaTime)
	{
		for (int i = 0; i < _children.Count; i++)
		{
			if (_childEntered[i] && _childStates[i] == NodeState.Running)
			{
				_children.get_Item(i).OnUpdate(deltaTime);
			}
		}
		base.OnUpdate(deltaTime);
	}
}
