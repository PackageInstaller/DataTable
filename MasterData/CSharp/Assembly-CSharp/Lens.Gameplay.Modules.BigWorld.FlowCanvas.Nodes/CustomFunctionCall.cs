using System;
using System.Collections.Generic;
using System.Linq;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[DoNotList]
[Name("Function Call", 0)]
[Description("Calls an existing Custom Function")]
[Category("Functions/Custom")]
[DeserializeFrom("FlowCanvas.Nodes.RelayFlowInput")]
[HasRefreshButton]
public class CustomFunctionCall : FlowControlNode
{
	[SerializeField]
	private string _sourceOutputUID;

	private ValueInput[] portArgs;

	private object[] objectArgs;

	private object returnValue;

	private FlowOutput fOut;

	private WeakReference<CustomFunctionEvent> _sourceFunctionRef;

	private string sourceFunctionUID
	{
		get
		{
			return _sourceOutputUID;
		}
		set
		{
			_sourceOutputUID = value;
		}
	}

	public CustomFunctionEvent sourceFunction
	{
		get
		{
			CustomFunctionEvent target;
			if (_sourceFunctionRef == null)
			{
				target = graph.GetAllNodesOfType<CustomFunctionEvent>().FirstOrDefault((CustomFunctionEvent i) => i.UID == sourceFunctionUID);
				_sourceFunctionRef = new WeakReference<CustomFunctionEvent>(target);
			}
			_sourceFunctionRef.TryGetTarget(out target);
			return target;
		}
	}

	public override string name => string.Format("Call {0} ()", (sourceFunction != null) ? sourceFunction.identifier : "NONE");

	public override string description
	{
		get
		{
			if (sourceFunction == null || string.IsNullOrEmpty(sourceFunction.comments))
			{
				return base.description;
			}
			return sourceFunction.comments;
		}
	}

	public void SetFunction(CustomFunctionEvent func)
	{
		_sourceOutputUID = func?.UID;
		_sourceFunctionRef = new WeakReference<CustomFunctionEvent>(func);
		GatherPorts();
	}

	protected override void RegisterPorts()
	{
		AddFlowInput(SPACE, Invoke);
		if (sourceFunction == null)
		{
			return;
		}
		List<DynamicParameterDefinition> parameters = sourceFunction.parameters;
		portArgs = new ValueInput[parameters.Count];
		for (int i = 0; i < parameters.Count; i++)
		{
			int num = i;
			DynamicParameterDefinition dynamicParameterDefinition = parameters.get_Item(num);
			portArgs[num] = AddValueInput(dynamicParameterDefinition.name, dynamicParameterDefinition.type, dynamicParameterDefinition.ID);
		}
		if (sourceFunction.returns.type != null)
		{
			AddValueOutput(sourceFunction.returns.name, sourceFunction.returns.ID, sourceFunction.returns.type, () => returnValue);
		}
		fOut = AddFlowOutput(SPACE);
	}

	private void Invoke(Flow f)
	{
		if (sourceFunction != null)
		{
			if (objectArgs == null)
			{
				objectArgs = new object[portArgs.Length];
			}
			for (int i = 0; i < portArgs.Length; i++)
			{
				objectArgs[i] = portArgs[i].value;
			}
			sourceFunction.InvokeAsync(f, (Flow fx) =>
			{
				returnValue = sourceFunction.GetReturnValue();
				fOut.Call(fx);
			}, objectArgs);
		}
	}
}
