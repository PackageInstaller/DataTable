using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas;

public abstract class FlowNode : Node, ISerializationCallbackReceiver
{
	[AttributeUsage(AttributeTargets.Class)]
	public class ContextDefinedInputsAttribute : Attribute
	{
		public readonly Type[] types;

		public ContextDefinedInputsAttribute(params Type[] types)
		{
			this.types = types;
		}
	}

	[AttributeUsage(AttributeTargets.Class)]
	public class ContextDefinedOutputsAttribute : Attribute
	{
		public readonly Type[] types;

		public ContextDefinedOutputsAttribute(params Type[] types)
		{
			this.types = types;
		}
	}

	[AttributeUsage(AttributeTargets.Class)]
	public class HasRefreshButtonAttribute : Attribute
	{
	}

	[AttributeUsage(AttributeTargets.Field)]
	public class GatherPortsCallbackAttribute : CallbackAttribute
	{
		public GatherPortsCallbackAttribute()
			: base("GatherPorts")
		{
		}
	}

	[SerializeField]
	private Dictionary<string, object> _inputPortValues;

	[NonSerialized]
	private Dictionary<string, Port> inputPorts;

	[NonSerialized]
	private Dictionary<string, Port> outputPorts;

	public sealed override int maxInConnections => -1;

	public sealed override int maxOutConnections => -1;

	public sealed override bool allowAsPrime => false;

	public sealed override bool canSelfConnect => false;

	public sealed override Type outConnectionType => typeof(BinderConnection);

	public sealed override Alignment2x2 commentsAlignment => Alignment2x2.Bottom;

	public override Alignment2x2 iconAlignment => Alignment2x2.Left;

	public FlowGraph flowGraph => (FlowGraph)graph;

	protected string SPACE => " ";

	public virtual bool ignoreSelfInstancePortAssignment => false;

	void ISerializationCallbackReceiver.OnBeforeSerialize()
	{
		if ((this.Is<IReflectedWrapper>(out var result) && result.GetSerializedInfo()?.AsMemberInfo() == null) || inputPorts == null)
		{
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.Ordinal);
		bool flag = false;
		foreach (ValueInput item in inputPorts.Values.OfType<ValueInput>())
		{
			if (!item.isConnected && !item.isDefaultValue)
			{
				flag = true;
				dictionary.set_Item(item.ID, item.serializedValue);
			}
		}
		_inputPortValues = (flag ? dictionary : null);
	}

	void ISerializationCallbackReceiver.OnAfterDeserialize()
	{
	}

	public sealed override void OnValidate(Graph flowGraph)
	{
		GatherPorts();
	}

	public sealed override void OnParentConnected(int i)
	{
	}

	public sealed override void OnChildConnected(int i)
	{
	}

	public sealed override void OnParentDisconnected(int i)
	{
	}

	public sealed override void OnChildDisconnected(int i)
	{
	}

	public virtual void OnPortConnected(Port port, Port otherPort)
	{
		TryHandleWildPortConnection(port.type, otherPort.type);
	}

	public virtual void OnPortDisconnected(Port port, Port otherPort)
	{
		TryRemovePortIfMissingAndClean(port);
	}

	public void BindPorts()
	{
		for (int i = 0; i < outConnections.Count; i++)
		{
			(outConnections.get_Item(i) as BinderConnection).Bind();
		}
	}

	public void UnBindPorts()
	{
		for (int i = 0; i < outConnections.Count; i++)
		{
			(outConnections.get_Item(i) as BinderConnection).UnBind();
		}
	}

	public Port GetInputPort(string ID)
	{
		Port value = null;
		if (inputPorts != null && !inputPorts.TryGetValue(ID, out value))
		{
			value = inputPorts.Values.FirstOrDefault((Port p) => CheckReverseIDEquality(p, ID));
		}
		return value;
	}

	public Port GetOutputPort(string ID)
	{
		Port value = null;
		if (outputPorts != null && !outputPorts.TryGetValue(ID, out value))
		{
			value = outputPorts.Values.FirstOrDefault((Port p) => CheckReverseIDEquality(p, ID));
		}
		return value;
	}

	public IEnumerable<Port> GetAllPorts()
	{
		return inputPorts.Values.Concat(outputPorts.Values);
	}

	public IEnumerable<FlowOutput> GetOutputFlowPorts()
	{
		return outputPorts.Values.OfType<FlowOutput>();
	}

	public IEnumerable<ValueOutput> GetOutputValuePorts()
	{
		return outputPorts.Values.OfType<ValueOutput>();
	}

	public IEnumerable<FlowInput> GetInputFlowPorts()
	{
		return inputPorts.Values.OfType<FlowInput>();
	}

	public IEnumerable<ValueInput> GetInputValuePorts()
	{
		return inputPorts.Values.OfType<ValueInput>();
	}

	public Port GetFirstInputOfType(Type type)
	{
		return inputPorts.Values.OrderBy((Port p) => (!(p is FlowInput)) ? 1 : 0).FirstOrDefault((Port p) => p.type.RTIsAssignableFrom(type));
	}

	public Port GetFirstOutputOfType(Type type)
	{
		return outputPorts.Values.OrderBy((Port p) => (!(p is FlowInput)) ? 1 : 0).FirstOrDefault((Port p) => type.RTIsAssignableFrom(p.type));
	}

	public void AssignSelfInstancePort()
	{
		if (ignoreSelfInstancePortAssignment)
		{
			return;
		}
		ValueInput valueInput = inputPorts.Values.OfType<ValueInput>().FirstOrDefault((ValueInput p) => p.IsUnitySceneObject() && !p.skipSelfInstanceAssignment);
		if (valueInput == null || valueInput.isConnected || !valueInput.isDefaultValue)
		{
			return;
		}
		if (valueInput.type == typeof(AliveEntity))
		{
			valueInput.serializedValue = graph.entity;
			return;
		}
		UnityEngine.Object agentComponent = flowGraph.GetAgentComponent(valueInput.type);
		if (agentComponent != null)
		{
			valueInput.serializedValue = agentComponent;
		}
	}

	public void GatherPorts()
	{
		inputPorts = new Dictionary<string, Port>(StringComparer.Ordinal);
		outputPorts = new Dictionary<string, Port>(StringComparer.Ordinal);
		try
		{
			RegisterPorts();
		}
		finally
		{
			DeserializeInputPortValues();
		}
	}

	protected abstract void RegisterPorts();

	[Conditional("UNITY_EDITOR")]
	private void ValidateConnections()
	{
	}

	private void DeserializeInputPortValues()
	{
		if (_inputPortValues == null)
		{
			return;
		}
		foreach (KeyValuePair<string, object> pair in _inputPortValues)
		{
			Port value = null;
			if (!inputPorts.TryGetValue(pair.Key, out value))
			{
				value = inputPorts.Values.FirstOrDefault((Port p) => CheckReverseIDEquality(p, pair.Key));
			}
			if (value is ValueInput && pair.Value != null && value.type.RTIsAssignableFrom(pair.Value.GetType()))
			{
				(value as ValueInput).serializedValue = pair.Value;
			}
		}
	}

	[Conditional("UNITY_EDITOR")]
	private void RefreshEditorPorts()
	{
	}

	public FlowInput AddFlowInput(string name, string ID, FlowHandler pointer)
	{
		return AddFlowInput(name, pointer, ID);
	}

	public FlowInput AddFlowInput(string name, FlowHandler pointer, string ID = "")
	{
		QualifyPortNameAndID(ref name, ref ID, inputPorts);
		Port port;
		inputPorts.set_Item(ID, port = new FlowInput(this, name, ID, pointer));
		return (FlowInput)port;
	}

	public FlowOutput AddFlowOutput(string name, string ID = "")
	{
		QualifyPortNameAndID(ref name, ref ID, outputPorts);
		Port port;
		outputPorts.set_Item(ID, port = new FlowOutput(this, name, ID));
		return (FlowOutput)port;
	}

	public ValueInput<T> AddValueInput<T>(string name, string ID = "")
	{
		QualifyPortNameAndID(ref name, ref ID, inputPorts);
		Port port;
		inputPorts.set_Item(ID, port = new ValueInput<T>(this, name, ID));
		return (ValueInput<T>)port;
	}

	public EntityInput<T> AddEntityInput<T>(string name, string ID = "")
	{
		QualifyPortNameAndID(ref name, ref ID, inputPorts);
		Port port;
		inputPorts.set_Item(ID, port = new EntityInput<T>(this, name, ID));
		return (EntityInput<T>)port;
	}

	public ValueOutput<T> AddValueOutput<T>(string name, string ID, ValueHandler<T> getter)
	{
		return AddValueOutput(name, getter, ID);
	}

	public ValueOutput<T> AddValueOutput<T>(string name, ValueHandler<T> getter, string ID = "")
	{
		QualifyPortNameAndID(ref name, ref ID, outputPorts);
		Port port;
		outputPorts.set_Item(ID, port = new ValueOutput<T>(this, name, ID, getter));
		return (ValueOutput<T>)port;
	}

	public ValueInput AddValueInput(string name, string ID, Type type)
	{
		return AddValueInput(name, type, ID);
	}

	public ValueInput AddValueInput(string name, Type type, string ID = "")
	{
		QualifyPortNameAndID(ref name, ref ID, inputPorts);
		Port port;
		inputPorts.set_Item(ID, port = ValueInput.CreateInstance(type, this, name, ID));
		return (ValueInput)port;
	}

	public ValueOutput AddValueOutput(string name, string ID, Type type, ValueHandlerObject getter)
	{
		return AddValueOutput(name, type, getter, ID);
	}

	public ValueOutput AddValueOutput(string name, Type type, ValueHandlerObject getter, string ID = "")
	{
		QualifyPortNameAndID(ref name, ref ID, outputPorts);
		Port port;
		outputPorts.set_Item(ID, port = ValueOutput.CreateInstance(type, this, name, ID, getter));
		return (ValueOutput)port;
	}

	private void QualifyPortNameAndID(ref string name, ref string ID, IDictionary dict)
	{
		if (string.IsNullOrEmpty(ID))
		{
			ID = name;
		}
		if (string.IsNullOrEmpty(ID))
		{
			ID = SPACE;
			while (dict.Contains(ID))
			{
				ID += SPACE;
			}
		}
	}

	private bool CheckReverseIDEquality(Port port, string requestedID)
	{
		if (port.ID.Trim() == requestedID.Trim())
		{
			return true;
		}
		if (port.name.Trim() == requestedID.Trim())
		{
			return true;
		}
		if (port.name.SplitCamelCase().Trim() == requestedID.Trim())
		{
			return true;
		}
		return false;
	}

	public void TryAddReflectionBasedRegistrationForObject(object instance)
	{
		MethodInfo[] array = instance.GetType().RTGetMethods();
		foreach (MethodInfo methodInfo in array)
		{
			if (methodInfo.IsPublic)
			{
				TryAddMethodFlowInput(methodInfo, instance);
			}
		}
		PropertyInfo[] array2 = instance.GetType().RTGetProperties();
		foreach (PropertyInfo propertyInfo in array2)
		{
			if (propertyInfo.GetGetMethod().IsPublic)
			{
				TryAddPropertyValueOutput(propertyInfo, instance);
			}
		}
		FieldInfo[] array3 = instance.GetType().RTGetFields();
		foreach (FieldInfo fieldInfo in array3)
		{
			if (fieldInfo.IsPublic)
			{
				TryAddFieldDelegateFlowOutput(fieldInfo, instance);
				TryAddFieldDelegateValueInput(fieldInfo, instance);
			}
		}
	}

	public FlowInput TryAddMethodFlowInput(MethodInfo method, object instance)
	{
		ParameterInfo[] parameters = method.GetParameters();
		if (method.ReturnType == typeof(void) && parameters.Length == 1 && parameters[0].ParameterType == typeof(Flow))
		{
			NameAttribute nameAttribute = method.RTGetAttribute<NameAttribute>(inherited: true);
			string text = ((nameAttribute != null) ? nameAttribute.name : method.Name);
			FlowHandler pointer = method.RTCreateDelegate<FlowHandler>(instance);
			return AddFlowInput(text, pointer);
		}
		return null;
	}

	public FlowOutput TryAddFieldDelegateFlowOutput(FieldInfo field, object instance)
	{
		if (field.FieldType == typeof(FlowHandler))
		{
			NameAttribute nameAttribute = field.RTGetAttribute<NameAttribute>(inherited: true);
			string text = ((nameAttribute != null) ? nameAttribute.name : field.Name);
			FlowOutput flowOutput = AddFlowOutput(text);
			field.SetValue(instance, new FlowHandler(flowOutput.Call));
			return flowOutput;
		}
		return null;
	}

	public ValueInput TryAddFieldDelegateValueInput(FieldInfo field, object instance)
	{
		if (typeof(Delegate).RTIsAssignableFrom(field.FieldType))
		{
			MethodInfo methodInfo = field.FieldType.RTGetMethod("Invoke");
			ParameterInfo[] parameters = methodInfo.GetParameters();
			if (methodInfo.ReturnType != typeof(void) && parameters.Length == 0)
			{
				NameAttribute nameAttribute = field.RTGetAttribute<NameAttribute>(inherited: true);
				string text = ((nameAttribute != null) ? nameAttribute.name : field.Name);
				Type returnType = methodInfo.ReturnType;
				ValueInput valueInput = (ValueInput)Activator.CreateInstance(typeof(ValueInput<>).RTMakeGenericType(returnType), instance, text, text);
				Type type = typeof(ValueHandler<>).RTMakeGenericType(returnType);
				Delegate value = valueInput.GetType().RTGetMethod("get_value").RTCreateDelegate(type, valueInput);
				field.SetValue(instance, value);
				inputPorts.set_Item(text, (Port)valueInput);
				return valueInput;
			}
		}
		return null;
	}

	public ValueOutput TryAddPropertyValueOutput(PropertyInfo prop, object instance)
	{
		if (prop.CanRead)
		{
			NameAttribute nameAttribute = prop.RTGetAttribute<NameAttribute>(inherited: true);
			string text = ((nameAttribute != null) ? nameAttribute.name : prop.Name);
			Type type = typeof(ValueHandler<>).RTMakeGenericType(prop.PropertyType);
			Delegate obj = prop.RTGetGetMethod().RTCreateDelegate(type, instance);
			ValueOutput valueOutput = (ValueOutput)Activator.CreateInstance(typeof(ValueOutput<>).RTMakeGenericType(prop.PropertyType), this, text, text, obj);
			Port port;
			outputPorts.set_Item(text, port = valueOutput);
			return (ValueOutput)port;
		}
		return null;
	}

	public FlowNode ReplaceWith(Type t)
	{
		if (!(graph.AddNode(t, position) is FlowNode flowNode))
		{
			return null;
		}
		Connection[] array = inConnections.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetTargetNode(flowNode);
		}
		array = outConnections.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetSourceNode(flowNode);
		}
		if (_inputPortValues != null)
		{
			flowNode._inputPortValues = _inputPortValues.ToDictionary((KeyValuePair<string, object> k) => k.Key, (KeyValuePair<string, object> v) => v.Value);
		}
		graph.RemoveNode(this);
		flowNode.GatherPorts();
		return flowNode;
	}

	private void TryRemovePortIfMissingAndClean(Port port)
	{
		if (port.connections != 0)
		{
			return;
		}
		if (port.bindStatus == Port.BindStatus.Missing)
		{
			if (port.IsInputPort())
			{
				inputPorts.Remove(port.ID);
			}
			if (port.IsOutputPort())
			{
				outputPorts.Remove(port.ID);
			}
		}
		if (port.bindStatus == Port.BindStatus.InvalidCast)
		{
			port.FlagValid();
		}
	}

	public virtual Type GetNodeWildDefinitionType()
	{
		return GetType().GetFirstGenericParameterConstraintType();
	}

	private void TryHandleWildPortConnection(Type currentType, Type targetType)
	{
		Type nodeWildDefinitionType = GetNodeWildDefinitionType();
		Type type = GetType();
		Type type2 = TryGetNewGenericTypeForWild(nodeWildDefinitionType, currentType, targetType, type, null);
		if (type2 != null)
		{
			ReplaceWith(type2);
		}
	}

	public static Type TryGetNewGenericTypeForWild(Type wildType, Type currentType, Type targetType, Type content, Type context)
	{
		if (wildType == null || !content.IsGenericType)
		{
			return null;
		}
		Type[] array = content.RTGetGenericArguments();
		Type type = array.FirstOrDefault();
		if (type != wildType && type.IsGenericType)
		{
			return TryGetNewGenericTypeForWild(wildType, currentType, targetType, type, content);
		}
		Type enumerableElementType;
		int num;
		Type type2;
		if (array.Length == 1 && type == wildType)
		{
			enumerableElementType = targetType.GetEnumerableElementType();
			Type enumerableElementType2 = currentType.GetEnumerableElementType();
			if (enumerableElementType != null)
			{
				num = ((enumerableElementType2 != null) ? 1 : 0);
				if (num != 0)
				{
					type2 = enumerableElementType2;
					goto IL_0074;
				}
			}
			else
			{
				num = 0;
			}
			type2 = currentType;
			goto IL_0074;
		}
		goto IL_00b2;
		IL_0074:
		currentType = type2;
		targetType = ((num != 0) ? enumerableElementType : targetType);
		if (currentType == wildType && targetType != currentType)
		{
			Type result = null;
			if (content.TryMakeGeneric(targetType, out result))
			{
				if (context.TryMakeGeneric(result, out var result2))
				{
					result = result2;
				}
				return result;
			}
		}
		goto IL_00b2;
		IL_00b2:
		return null;
	}

	public static MethodInfo TryGetNewGenericMethodForWild(Type wildType, Type currentType, Type targetType, MethodInfo content)
	{
		if (wildType == null || !content.IsGenericMethod)
		{
			return null;
		}
		Type[] array = content.RTGetGenericArguments();
		Type type = array.FirstOrDefault();
		Type enumerableElementType;
		int num;
		Type type2;
		if (array.Length == 1 && type == wildType)
		{
			enumerableElementType = targetType.GetEnumerableElementType();
			Type enumerableElementType2 = currentType.GetEnumerableElementType();
			if (enumerableElementType != null)
			{
				num = ((enumerableElementType2 != null) ? 1 : 0);
				if (num != 0)
				{
					type2 = enumerableElementType2;
					goto IL_0056;
				}
			}
			else
			{
				num = 0;
			}
			type2 = currentType;
			goto IL_0056;
		}
		goto IL_007f;
		IL_007f:
		return null;
		IL_0056:
		currentType = type2;
		targetType = ((num != 0) ? enumerableElementType : targetType);
		if (currentType == wildType && targetType != currentType && content.TryMakeGeneric(targetType, out var result))
		{
			return result;
		}
		goto IL_007f;
	}
}
