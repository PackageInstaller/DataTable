using System;
using System.Reflection;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization.FullSerializer;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[DoNotList]
[Icon("", false, "GetRuntimeIconType")]
[fsMigrateVersions(new Type[] { typeof(ReflectedFieldNodeWrapper_0) })]
public class ReflectedFieldNodeWrapper : FlowNode, IReflectedWrapper, IMigratable<ReflectedFieldNodeWrapper_0>, IMigratable
{
	public enum AccessMode
	{
		GetField,
		SetField
	}

	[SerializeField]
	private SerializedFieldInfo _field;

	[SerializeField]
	private AccessMode accessMode;

	private BaseReflectedFieldNode reflectedFieldNode { get; set; }

	private FieldInfo field => _field;

	public override string name
	{
		get
		{
			if (field != null)
			{
				bool flag = accessMode == AccessMode.GetField;
				bool isStatic = field.IsStatic;
				if (field.IsConstant())
				{
					return $"{field.DeclaringType.FriendlyName()}.{field.Name}";
				}
				if (isStatic)
				{
					return string.Format("{0} {1}.{2}", flag ? "Get" : "Set", field.DeclaringType.FriendlyName(), field.Name);
				}
				return string.Format("{0} {1}", flag ? "Get" : "Set", field.Name);
			}
			if (_field != null)
			{
				return _field.AsString().FormatError();
			}
			return "NOT SET";
		}
	}

	void IMigratable<ReflectedFieldNodeWrapper_0>.Migrate(ReflectedFieldNodeWrapper_0 model)
	{
		_field = new SerializedFieldInfo(model.targetType?.RTGetField(model.fieldName));
	}

	ISerializedReflectedInfo IReflectedWrapper.GetSerializedInfo()
	{
		return _field;
	}

	private Type GetRuntimeIconType()
	{
		if (!(field != null))
		{
			return null;
		}
		return field.DeclaringType;
	}

	public void SetField(FieldInfo newField, AccessMode mode, object instance = null)
	{
		if (newField == null)
		{
			return;
		}
		newField = newField.GetBaseDefinition();
		_field = new SerializedFieldInfo(newField);
		accessMode = mode;
		GatherPorts();
		if (instance != null && !newField.IsStatic)
		{
			ValueInput valueInput = (ValueInput)GetFirstInputOfType(instance.GetType());
			if (valueInput != null)
			{
				valueInput.serializedValue = instance;
			}
		}
	}

	protected override void RegisterPorts()
	{
		if (!(field == null))
		{
			reflectedFieldNode = BaseReflectedFieldNode.GetFieldNode(field);
			if (reflectedFieldNode != null)
			{
				reflectedFieldNode.RegisterPorts(this, accessMode);
			}
		}
	}
}
