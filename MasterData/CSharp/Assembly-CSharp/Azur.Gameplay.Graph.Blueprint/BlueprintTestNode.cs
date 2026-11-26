using System;
using System.Collections.Generic;
using System.Reflection;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("蓝图测试节点", 0)]
[Category("世界/通用")]
[Description("测试用：配置参数，点击按钮填充黑板并触发Output")]
public class BlueprintTestNode : FlowNode
{
	public enum EParamType
	{
		Bool,
		Int,
		Float,
		String,
		Vector2,
		Vector3,
		Enum
	}

	[Serializable]
	public class VarParam
	{
		public string name;

		public EParamType paramType = EParamType.Int;

		public bool boolValue;

		public int intValue;

		public float floatValue;

		public string stringValue;

		public Vector2 v2Value;

		public Vector3 v3Value;

		public string enumTypeName;

		public int enumValue;
	}

	[HideInInspector]
	public List<VarParam> parameters = new List<VarParam>();

	private FlowOutput m_Out;

	private static readonly Dictionary<EParamType, Type> ParamTypeMap = new Dictionary<EParamType, Type>
	{
		{
			EParamType.Bool,
			typeof(bool)
		},
		{
			EParamType.Int,
			typeof(int)
		},
		{
			EParamType.Float,
			typeof(float)
		},
		{
			EParamType.String,
			typeof(string)
		},
		{
			EParamType.Vector2,
			typeof(Vector2)
		},
		{
			EParamType.Vector3,
			typeof(Vector3)
		}
	};

	protected override void RegisterPorts()
	{
		m_Out = AddFlowOutput("Out");
		AddFlowInput("In", Execute);
	}

	private void Execute(Flow f)
	{
		ApplyParameters();
		m_Out.Call(f);
	}

	private void ApplyParameters()
	{
		if (graph?.blackboard == null)
		{
			return;
		}
		foreach (VarParam parameter in parameters)
		{
			if (string.IsNullOrEmpty(parameter.name))
			{
				continue;
			}
			switch (parameter.paramType)
			{
			case EParamType.Bool:
				graph.blackboard.SetVariableValue(parameter.name, parameter.boolValue);
				break;
			case EParamType.Int:
				graph.blackboard.SetVariableValue(parameter.name, parameter.intValue);
				break;
			case EParamType.Float:
				graph.blackboard.SetVariableValue(parameter.name, parameter.floatValue);
				break;
			case EParamType.String:
				graph.blackboard.SetVariableValue(parameter.name, parameter.stringValue);
				break;
			case EParamType.Vector2:
				graph.blackboard.SetVariableValue(parameter.name, parameter.v2Value);
				break;
			case EParamType.Vector3:
				graph.blackboard.SetVariableValue(parameter.name, parameter.v3Value);
				break;
			case EParamType.Enum:
			{
				Type type = ResolveEnumType(parameter.enumTypeName);
				if (type != null)
				{
					graph.blackboard.SetVariableValue(parameter.name, Enum.ToObject(type, parameter.enumValue));
				}
				break;
			}
			}
		}
	}

	private static Type ResolveEnumType(string typeName)
	{
		if (string.IsNullOrEmpty(typeName))
		{
			return null;
		}
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		for (int i = 0; i < assemblies.Length; i++)
		{
			Type type = assemblies[i].GetType(typeName);
			if (type != null && type.IsEnum)
			{
				return type;
			}
		}
		return null;
	}
}
