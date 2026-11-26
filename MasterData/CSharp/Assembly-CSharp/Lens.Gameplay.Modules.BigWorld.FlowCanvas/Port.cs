using System;
using System.Collections.Generic;
using System.Linq;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas;

[SpoofAOT]
public abstract class Port
{
	public enum BindStatus
	{
		Valid,
		Missing,
		InvalidCast
	}

	public FlowNode parent { get; private set; }

	public string ID { get; private set; }

	public string name { get; private set; }

	public int connections { get; internal set; }

	public bool isConnected => connections > 0;

	internal BindStatus bindStatus { get; private set; }

	internal GUIContent displayContent { get; private set; }

	public abstract Type type { get; }

	public Port()
	{
	}

	public Port(FlowNode parent, string name, string ID)
	{
		this.parent = parent;
		this.name = name;
		this.ID = ID;
	}

	internal Port FlagMissing()
	{
		displayContent = null;
		bindStatus = BindStatus.Missing;
		return this;
	}

	internal Port FlagInvalidCast()
	{
		displayContent = null;
		bindStatus = BindStatus.InvalidCast;
		return this;
	}

	internal Port FlagValid()
	{
		displayContent = null;
		bindStatus = BindStatus.Valid;
		return this;
	}

	public bool CanAcceptConnections()
	{
		if (this is ValueOutput || (this is FlowOutput && !isConnected))
		{
			return true;
		}
		if (this is FlowInput || (this is ValueInput && !isConnected))
		{
			return true;
		}
		return false;
	}

	public IEnumerable<BinderConnection> GetPortConnections()
	{
		if (IsInputPort())
		{
			return from c in parent.inConnections.OfType<BinderConnection>()
				where c.targetPort == this
				select c;
		}
		return from c in parent.outConnections.OfType<BinderConnection>()
			where c.sourcePort == this
			select c;
	}

	public BinderConnection GetFirstInputConnection()
	{
		return parent.inConnections.OfType<BinderConnection>().FirstOrDefault((BinderConnection c) => c.targetPort == this);
	}

	public BinderConnection GetFirstOutputConnection()
	{
		return parent.outConnections.OfType<BinderConnection>().FirstOrDefault((BinderConnection c) => c.sourcePort == this);
	}

	public bool IsFlowPort()
	{
		if (!(this is FlowInput))
		{
			return this is FlowOutput;
		}
		return true;
	}

	public bool IsValuePort()
	{
		if (!(this is ValueInput))
		{
			return this is ValueOutput;
		}
		return true;
	}

	public bool IsInputPort()
	{
		if (!(this is FlowInput))
		{
			return this is ValueInput;
		}
		return true;
	}

	public bool IsOutputPort()
	{
		if (!(this is FlowOutput))
		{
			return this is ValueOutput;
		}
		return true;
	}

	public bool IsUnityObject()
	{
		return typeof(UnityEngine.Object).RTIsAssignableFrom(type);
	}

	public bool IsUnitySceneObject()
	{
		if (!typeof(Component).RTIsAssignableFrom(type))
		{
			return type == typeof(GameObject);
		}
		return true;
	}

	public bool IsDelegate()
	{
		return typeof(Delegate).RTIsAssignableFrom(type);
	}

	public bool IsEnumerableCollection()
	{
		return type.IsEnumerableCollection();
	}

	public bool IsWild()
	{
		return type == typeof(Wild);
	}

	public override string ToString()
	{
		return name.SplitCamelCase();
	}
}
