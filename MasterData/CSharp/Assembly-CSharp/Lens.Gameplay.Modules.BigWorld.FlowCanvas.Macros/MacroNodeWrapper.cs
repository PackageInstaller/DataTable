using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Internal;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Macros;

[DoNotList]
[Color("ffe4e1")]
[HasRefreshButton]
[DropReferenceType(typeof(Macro))]
public class MacroNodeWrapper : FlowNode, IGraphAssignable, IGraphElement, IUpdatable
{
	[SerializeField]
	private Macro _macro;

	private Macro _currentInstance;

	public override string name
	{
		get
		{
			if (!(macro != null))
			{
				return "No Macro";
			}
			return macro.name;
		}
	}

	public override string description
	{
		get
		{
			if (!(_macro != null) || string.IsNullOrEmpty(_macro.comments))
			{
				return base.description;
			}
			return _macro.comments;
		}
	}

	public Macro macro
	{
		get
		{
			return _macro;
		}
		set
		{
			if (_macro != value)
			{
				_macro = value;
				if (value != null)
				{
					GatherPorts();
				}
			}
		}
	}

	Graph IGraphAssignable.subGraph
	{
		get
		{
			return macro;
		}
		set
		{
			macro = (Macro)value;
		}
	}

	Graph IGraphAssignable.currentInstance
	{
		get
		{
			return _currentInstance;
		}
		set
		{
			_currentInstance = (Macro)value;
		}
	}

	List<BBMappingParameter> IGraphAssignable.variablesMap
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	BBParameter IGraphAssignable.subGraphParameter => null;

	Dictionary<Graph, Graph> IGraphAssignable.instances
	{
		get
		{
			return new Dictionary<Graph, Graph> { [_currentInstance] = _currentInstance };
		}
		set
		{
			throw new Exception("Should have not been called");
		}
	}

	public void MakeInstance()
	{
		if (_currentInstance == null && macro != null)
		{
			_currentInstance = Graph.Clone(macro, graph);
			_macro = _currentInstance;
			GatherPorts();
		}
	}

	void IUpdatable.Update()
	{
		if (_currentInstance != null)
		{
			_currentInstance.UpdateGraph(graph.deltaTime);
		}
	}

	protected override void RegisterPorts()
	{
		Macro target = ((_currentInstance != null) ? _currentInstance : macro);
		if (target == null || target.entry == null || target.exit == null)
		{
			return;
		}
		for (int i = 0; i < target.inputDefinitions.Count; i++)
		{
			DynamicParameterDefinition defIn = target.inputDefinitions.get_Item(i);
			if (defIn.type == typeof(Flow))
			{
				AddFlowInput(defIn.name, (Flow f) =>
				{
					target.entryActionMap.get_Item(defIn.ID)(f);
				}, defIn.ID);
			}
			else
			{
				target.entryFunctionMap.set_Item(defIn.ID, (ValueHandlerObject)AddValueInput(defIn.name, defIn.type, defIn.ID).GetObjectValue);
			}
		}
		for (int num = 0; num < target.outputDefinitions.Count; num++)
		{
			DynamicParameterDefinition defOut = target.outputDefinitions.get_Item(num);
			if (defOut.type == typeof(Flow))
			{
				target.exitActionMap.set_Item(defOut.ID, (FlowHandler)AddFlowOutput(defOut.name, defOut.ID).Call);
				continue;
			}
			AddValueOutput(defOut.name, defOut.type, () => target.exitFunctionMap.get_Item(defOut.ID)(), defOut.ID);
		}
	}
}
