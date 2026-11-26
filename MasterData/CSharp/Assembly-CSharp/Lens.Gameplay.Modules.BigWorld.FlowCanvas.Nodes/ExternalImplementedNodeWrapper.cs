using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[DoNotList]
[Icon("", false, "GetRuntimeIconType")]
public class ExternalImplementedNodeWrapper : FlowNode
{
	[SerializeField]
	private UnityEngine.Object _target;

	public IExternalImplementedNode target
	{
		get
		{
			return _target as IExternalImplementedNode;
		}
		set
		{
			if (_target != value)
			{
				_target = value as UnityEngine.Object;
				GatherPorts();
			}
		}
	}

	public override string name
	{
		get
		{
			if (!(_target != null))
			{
				return base.name;
			}
			return _target.name;
		}
	}

	protected Type GetRuntimeIconType()
	{
		return _target?.GetType();
	}

	protected override void RegisterPorts()
	{
		if (_target != null)
		{
			target.RegisterPorts(this);
		}
	}

	public void SetTarget(IExternalImplementedNode target)
	{
		this.target = target;
	}
}
