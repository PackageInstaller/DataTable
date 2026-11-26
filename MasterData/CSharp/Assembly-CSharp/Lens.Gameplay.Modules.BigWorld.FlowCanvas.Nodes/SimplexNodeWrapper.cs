using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[DoNotList]
public abstract class SimplexNodeWrapper : FlowNode
{
}
public class SimplexNodeWrapper<T> : SimplexNodeWrapper where T : SimplexNode
{
	[SerializeField]
	private T _simplexNode;

	public T simplexNode
	{
		get
		{
			if (_simplexNode == null)
			{
				_simplexNode = (T)Activator.CreateInstance(typeof(T));
				if (_simplexNode != null)
				{
					GatherPorts();
				}
			}
			return _simplexNode;
		}
	}

	public override string name
	{
		get
		{
			if (simplexNode == null)
			{
				return "NULL";
			}
			return simplexNode.name;
		}
	}

	public override string description
	{
		get
		{
			if (simplexNode == null)
			{
				return "NULL";
			}
			return simplexNode.description;
		}
	}

	public override Type GetNodeWildDefinitionType()
	{
		return typeof(T).GetFirstGenericParameterConstraintType();
	}

	public override void OnCreate(Graph assignedGraph)
	{
		if (simplexNode != null)
		{
			simplexNode.SetDefaultParameters(this);
		}
	}

	public override void OnGraphStarted()
	{
		if (simplexNode != null)
		{
			simplexNode.OnGraphStarted();
		}
	}

	public override void OnGraphPaused()
	{
		if (simplexNode != null)
		{
			simplexNode.OnGraphPaused();
		}
	}

	public override void OnGraphUnpaused()
	{
		if (simplexNode != null)
		{
			simplexNode.OnGraphUnpaused();
		}
	}

	public override void OnGraphStoped()
	{
		if (simplexNode != null)
		{
			simplexNode.OnGraphStoped();
		}
	}

	protected override void RegisterPorts()
	{
		if (simplexNode != null)
		{
			simplexNode.RegisterPorts(this);
		}
	}
}
