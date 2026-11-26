using System;
using System.Collections.Generic;
using System.Linq;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Macros;

[CreateAssetMenu(menuName = "CreateCustomAsset/Lens.Gameplay.Modules.BigWorld.CanvasCore/FlowCanvas/Macro Asset")]
public class Macro : FlowScriptBase
{
	[Serializable]
	private class DerivedSerializationData
	{
		public List<DynamicParameterDefinition> inputDefinitions;

		public List<DynamicParameterDefinition> outputDefinitions;
	}

	[SerializeField]
	public List<DynamicParameterDefinition> inputDefinitions = new List<DynamicParameterDefinition>();

	[SerializeField]
	public List<DynamicParameterDefinition> outputDefinitions = new List<DynamicParameterDefinition>();

	[NonSerialized]
	public Dictionary<string, FlowHandler> entryActionMap = new Dictionary<string, FlowHandler>(StringComparer.Ordinal);

	[NonSerialized]
	public Dictionary<string, FlowHandler> exitActionMap = new Dictionary<string, FlowHandler>(StringComparer.Ordinal);

	[NonSerialized]
	public Dictionary<string, ValueHandlerObject> entryFunctionMap = new Dictionary<string, ValueHandlerObject>(StringComparer.Ordinal);

	[NonSerialized]
	public Dictionary<string, ValueHandlerObject> exitFunctionMap = new Dictionary<string, ValueHandlerObject>(StringComparer.Ordinal);

	private MacroInputNode _entry;

	private MacroOutputNode _exit;

	public override bool allowBlackboardOverrides => false;

	public MacroInputNode entry
	{
		get
		{
			if (_entry == null)
			{
				_entry = allNodes.OfType<MacroInputNode>().FirstOrDefault();
				if (_entry == null)
				{
					_entry = AddNode<MacroInputNode>(new Vector2(0f - translation.x + 200f, 0f - translation.y + 200f));
				}
			}
			return _entry;
		}
	}

	public MacroOutputNode exit
	{
		get
		{
			if (_exit == null)
			{
				_exit = allNodes.OfType<MacroOutputNode>().FirstOrDefault();
				if (_exit == null)
				{
					_exit = AddNode<MacroOutputNode>(new Vector2(0f - translation.x + 600f, 0f - translation.y + 200f));
				}
			}
			return _exit;
		}
	}

	public override object OnDerivedDataSerialization()
	{
		return new DerivedSerializationData
		{
			inputDefinitions = inputDefinitions,
			outputDefinitions = outputDefinitions
		};
	}

	public override void OnDerivedDataDeserialization(object data)
	{
		if (data is DerivedSerializationData)
		{
			inputDefinitions = ((DerivedSerializationData)data).inputDefinitions;
			outputDefinitions = ((DerivedSerializationData)data).outputDefinitions;
		}
	}

	protected override void OnGraphValidate()
	{
		base.OnGraphValidate();
		_entry = null;
		_exit = null;
		_entry = entry;
		_exit = exit;
	}

	public Port AddInputDefinition(DynamicParameterDefinition def)
	{
		if (inputDefinitions.Find((DynamicParameterDefinition d) => d.ID == def.ID) == null)
		{
			inputDefinitions.Add(def);
			entry.GatherPorts();
			return entry.GetOutputPort(def.ID);
		}
		return null;
	}

	public Port AddOutputDefinition(DynamicParameterDefinition def)
	{
		if (outputDefinitions.Find((DynamicParameterDefinition d) => d.ID == def.ID) == null)
		{
			outputDefinitions.Add(def);
			exit.GatherPorts();
			return exit.GetInputPort(def.ID);
		}
		return null;
	}

	public void AddExamplePorts()
	{
		if (inputDefinitions.Count == 0 && outputDefinitions.Count == 0)
		{
			DynamicParameterDefinition def = new DynamicParameterDefinition("In", typeof(Flow));
			DynamicParameterDefinition def2 = new DynamicParameterDefinition("Out", typeof(Flow));
			Port source = AddInputDefinition(def);
			Port target = AddOutputDefinition(def2);
			BinderConnection.Create(source, target);
			Validate();
		}
	}

	public void SetValueInput<T>(string name, T value)
	{
		DynamicParameterDefinition dynamicParameterDefinition = inputDefinitions.FirstOrDefault((DynamicParameterDefinition d) => d.name == name && d.type == typeof(T));
		if (dynamicParameterDefinition != null)
		{
			entryFunctionMap.set_Item(dynamicParameterDefinition.ID, (ValueHandlerObject)(() => value));
		}
	}

	public void CallFlowInput(string name)
	{
		DynamicParameterDefinition dynamicParameterDefinition = inputDefinitions.FirstOrDefault((DynamicParameterDefinition d) => d.name == name && d.type == typeof(Flow));
		if (dynamicParameterDefinition != null)
		{
			entryActionMap.get_Item(dynamicParameterDefinition.ID)(default);
		}
	}

	public T GetValueOutput<T>(string name)
	{
		DynamicParameterDefinition dynamicParameterDefinition = outputDefinitions.FirstOrDefault((DynamicParameterDefinition d) => d.name == name && d.type == typeof(T));
		if (dynamicParameterDefinition == null)
		{
			return default;
		}
		return (T)exitFunctionMap.get_Item(dynamicParameterDefinition.ID)();
	}
}
