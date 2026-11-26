using System;
using System.Collections.Generic;
using System.Linq;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Name("New Custom Function", 10)]
[Description("A custom function, defined by any number of parameters and an optional return value. It can be called using the 'Call Custom Function' node. To end the function and optionally return a value, the 'Return' node should be used.")]
[Category("Functions/Custom")]
[DeserializeFrom("FlowCanvas.Nodes.RelayFlowOutput")]
public class CustomFunctionEvent : EventNode, IInvokable, IGraphElement, IEditorMenuCallbackReceiver
{
	[DelayedField]
	[Tooltip("The identifier name of the function")]
	public string identifier = "MyFunction";

	[SerializeField]
	private List<DynamicParameterDefinition> _parameters = new List<DynamicParameterDefinition>();

	[SerializeField]
	private DynamicParameterDefinition _returns = new DynamicParameterDefinition("Value", null);

	private object[] args;

	private object returnValue;

	private FlowOutput onInvoke;

	public List<DynamicParameterDefinition> parameters
	{
		get
		{
			return _parameters;
		}
		private set
		{
			_parameters = value;
		}
	}

	public DynamicParameterDefinition returns
	{
		get
		{
			return _returns;
		}
		private set
		{
			_returns = value;
		}
	}

	private Type returnType => returns.type;

	private Type[] parameterTypes => parameters.Select((DynamicParameterDefinition p) => p.type).ToArray();

	public override string name => "➥ " + identifier;

	public override void OnGraphStoped()
	{
		returnValue = null;
		args = null;
	}

	protected override void RegisterPorts()
	{
		onInvoke = AddFlowOutput(" ");
		for (int i = 0; i < parameters.Count; i++)
		{
			int i2 = i;
			DynamicParameterDefinition dynamicParameterDefinition = parameters.get_Item(i2);
			AddValueOutput(dynamicParameterDefinition.name, dynamicParameterDefinition.ID, dynamicParameterDefinition.type, () => args[i2]);
		}
	}

	string IInvokable.GetInvocationID()
	{
		return identifier;
	}

	object IInvokable.Invoke(params object[] args)
	{
		return Invoke(default, args);
	}

	void IInvokable.InvokeAsync(Action<object> callback, params object[] args)
	{
		InvokeAsync(default, (Flow f) =>
		{
			callback(returnValue);
		}, args);
	}

	public object Invoke(Flow f, params object[] args)
	{
		this.args = args;
		FlowReturn call = (object o) =>
		{
			returnValue = o;
		};
		Flow f2 = default;
		f2.BeginAwaitReturn(call, returns.type);
		onInvoke.Call(f2);
		return returnValue;
	}

	public void InvokeAsync(Flow f, FlowHandler flowCallback, params object[] args)
	{
		this.args = args;
		FlowReturn call = (object o) =>
		{
			returnValue = o;
			flowCallback(f);
		};
		Flow f2 = default;
		f2.BeginAwaitReturn(call, returns.type);
		onInvoke.Call(f2);
	}

	public object GetReturnValue()
	{
		return returnValue;
	}

	private void AddParameter(Type type)
	{
		parameters.Add(new DynamicParameterDefinition(type.FriendlyName(), type));
		GatherPortsUpdateRefs();
	}

	private void GatherPortsUpdateRefs()
	{
		GatherPorts();
		foreach (CustomFunctionCall item in from n in flowGraph.GetAllNodesOfType<CustomFunctionCall>()
			where n.sourceFunction == this
			select n)
		{
			item.GatherPorts();
		}
	}
}
