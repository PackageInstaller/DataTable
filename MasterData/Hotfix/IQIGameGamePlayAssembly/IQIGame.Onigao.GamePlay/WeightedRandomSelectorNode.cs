using System.Collections.Generic;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class WeightedRandomSelectorNode : CompositeNode
{
	private readonly List<BehaviorTreeNode> _children = new List<BehaviorTreeNode>();

	private readonly List<float> _childWeights;

	private int _selectedIndex = -1;

	private bool _selectedChildEntered;

	public override IReadOnlyList<BehaviorTreeNode> Children => _children;

	public WeightedRandomSelectorNode(IReadOnlyList<float> childWeights)
	{
		_childWeights = ((childWeights == null) ? new List<float>() : new List<float>(childWeights));
		nodeName = "WeightedRandomSelector";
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

	public override NodeState Execute()
	{
		if (_selectedIndex == -1 && !TrySelectChild())
		{
			return NodeState.Failure;
		}
		NodeState nodeState = _children.get_Item(_selectedIndex).Execute();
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

	private bool TrySelectChild()
	{
		float num = 0f;
		for (int i = 0; i < _children.Count; i++)
		{
			num += GetChildWeight(i);
		}
		if (num <= 0f)
		{
			return false;
		}
		float num2 = Random.Range(0f, num);
		float num3 = 0f;
		int num4 = -1;
		for (int j = 0; j < _children.Count; j++)
		{
			float childWeight = GetChildWeight(j);
			if (!(childWeight <= 0f))
			{
				num4 = j;
				num3 += childWeight;
				if (num2 <= num3)
				{
					EnterSelectedChild(j);
					return true;
				}
			}
		}
		if (num4 >= 0)
		{
			EnterSelectedChild(num4);
			return true;
		}
		return false;
	}

	private float GetChildWeight(int childIndex)
	{
		if (childIndex >= _childWeights.Count)
		{
			return 1f;
		}
		float num = _childWeights.get_Item(childIndex);
		if (!float.IsNaN(num) && !float.IsInfinity(num))
		{
			return Mathf.Max(0f, num);
		}
		return 0f;
	}

	private bool HasValidSelectedChild()
	{
		if (_selectedIndex >= 0)
		{
			return _selectedIndex < _children.Count;
		}
		return false;
	}

	private void EnterSelectedChild(int childIndex)
	{
		_selectedIndex = childIndex;
		_children.get_Item(_selectedIndex).OnEnter();
		_selectedChildEntered = true;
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
		_selectedChildEntered = false;
	}
}
