using System.Collections.Generic;
using System.Reflection;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

public class PureReflectedExtractorNode : BaseReflectedExtractorNode
{
	private static readonly object[] EmptyParams = new object[0];

	private ValueInput instanceInput;

	protected override bool InitInternal()
	{
		instanceInput = null;
		return true;
	}

	private ValueHandlerObject GetPortHandler(FieldInfo info)
	{
		if (info != null)
		{
			return () =>
			{
				object obj = ((instanceInput != null) ? instanceInput.value : null);
				return info.GetValue(obj);
			};
		}
		return null;
	}

	private ValueHandlerObject GetPortHandler(MethodInfo info)
	{
		if (info != null)
		{
			return () =>
			{
				object obj = ((instanceInput != null) ? instanceInput.value : null);
				return info.Invoke(obj, EmptyParams);
			};
		}
		return null;
	}

	public override void RegisterPorts(FlowNode node)
	{
		instanceInput = null;
		ParamDef instanceDef = Params.instanceDef;
		if (instanceDef.paramMode != ParamMode.Undefined)
		{
			instanceInput = node.AddValueInput(instanceDef.portName, instanceDef.paramType, instanceDef.portId);
		}
		List<ParamDef> paramDefinitions = Params.paramDefinitions;
		if (paramDefinitions == null)
		{
			return;
		}
		for (int i = 0; i <= paramDefinitions.Count - 1; i++)
		{
			ParamDef paramDef = paramDefinitions.get_Item(i);
			if (paramDef.paramMode == ParamMode.Out)
			{
				ValueHandlerObject valueHandlerObject = null;
				FieldInfo fieldInfo = paramDef.presentedInfo as FieldInfo;
				if (fieldInfo != null)
				{
					valueHandlerObject = GetPortHandler(fieldInfo);
				}
				MethodInfo methodInfo = paramDef.presentedInfo as MethodInfo;
				if (methodInfo != null)
				{
					valueHandlerObject = GetPortHandler(methodInfo);
				}
				if (valueHandlerObject != null)
				{
					node.AddValueOutput(paramDef.portName, paramDef.paramType, valueHandlerObject, paramDef.portId);
				}
			}
		}
	}
}
