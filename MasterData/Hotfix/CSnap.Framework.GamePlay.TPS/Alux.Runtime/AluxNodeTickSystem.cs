using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace Alux.Runtime;

public class AluxNodeTickSystem : SystemBase, IExecuteSystem, ISystem, IInitializeSystem, ICleanupSystem
{
	private List<BaseEventNode> _eventNodes;

	private List<DurationEventNode> _durationEventNodes;

	public AluxNodeTickSystem()
		: base(null)
	{
		_eventNodes = new List<BaseEventNode>();
	}

	public void Initialize()
	{
	}

	public void AddNode(BaseEventNode node)
	{
		if (!_eventNodes.Contains(node))
		{
			_eventNodes.Add(node);
			if (node is DurationEventNode)
			{
				_durationEventNodes.Add((DurationEventNode)node);
			}
		}
	}

	public void RemoveNode(BaseEventNode node)
	{
		if (_eventNodes.Contains(node))
		{
			if (node is DurationEventNode)
			{
				_durationEventNodes.Remove((DurationEventNode)node);
			}
			_eventNodes.Remove(node);
		}
	}

	public void Cleanup()
	{
		_eventNodes?.Clear();
		_durationEventNodes?.Clear();
	}

	public void Execute()
	{
	}
}
