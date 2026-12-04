using System.Collections.Generic;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class RandomSelectorNode : CompositeNode
{
	private List<BehaviorTreeNode> _children = new List<BehaviorTreeNode>();

	private int _selectedIndex = -1;

	private NodeState _currentState = NodeState.Running;

	private bool _selectedChildEntered;

	public override IReadOnlyList<BehaviorTreeNode> Children => _children;

	public RandomSelectorNode()
	{
		nodeName = "RandomSelector";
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

	private bool HasValidSelectedChild()
	{
		if (_selectedIndex >= 0)
		{
			return _selectedIndex < _children.Count;
		}
		return false;
	}

	private bool TrySelectChild()
	{
		if (_children.Count == 0)
		{
			return false;
		}
		_selectedIndex = Random.Range(0, _children.Count);
		_children.get_Item(_selectedIndex).OnEnter();
		_selectedChildEntered = true;
		return true;
	}

	private void ExitSelectedChild()
	{
		if (_selectedChildEntered && HasValidSelectedChild())
		{
			_children.get_Item(_selectedIndex).OnExit();
			_selectedChildEntered = false;
		}
	}

	private void ResetState()
	{
		_selectedIndex = -1;
		_currentState = NodeState.Running;
		_selectedChildEntered = false;
	}

	public override NodeState Execute()
	{
		if (_selectedIndex == -1 && !TrySelectChild())
		{
			return NodeState.Failure;
		}
		NodeState nodeState = (_currentState = _children.get_Item(_selectedIndex).Execute());
		if (nodeState == NodeState.Running)
		{
			return NodeState.Running;
		}
		ExitSelectedChild();
		ResetState();
		return nodeState;
	}

	public override void OnEnter()
	{
		ResetState();
		TrySelectChild();
		base.OnEnter();
	}

	public override void OnExit()
	{
		ExitSelectedChild();
		ResetState();
		base.OnExit();
	}

	public override void OnUpdate(float deltaTime)
	{
		if (_selectedChildEntered && HasValidSelectedChild())
		{
			_children.get_Item(_selectedIndex).OnUpdate(deltaTime);
		}
		base.OnUpdate(deltaTime);
	}
}
