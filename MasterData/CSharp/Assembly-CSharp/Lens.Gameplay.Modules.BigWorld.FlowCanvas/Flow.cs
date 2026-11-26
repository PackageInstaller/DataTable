using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas;

[SpoofAOT]
public struct Flow
{
	public struct ReturnData
	{
		public FlowReturn returnCall { get; private set; }

		public Type returnType { get; private set; }

		public ReturnData(FlowReturn call, Type type)
		{
			returnCall = call;
			returnType = type;
		}
	}

	private Dictionary<string, object> parameters;

	private ReturnData returnData;

	private FlowBreak breakCall;

	public int ticks { get; internal set; }

	public static Flow New => default;

	public void Call(FlowOutput port)
	{
		port.Call(this);
	}

	public T ReadParameter<T>(string name)
	{
		object value = default(T);
		if (parameters != null)
		{
			parameters.TryGetValue(name, out value);
		}
		if (!(value is T))
		{
			return default;
		}
		return (T)value;
	}

	public void WriteParameter<T>(string name, T value)
	{
		if (parameters == null)
		{
			parameters = new Dictionary<string, object>();
		}
		parameters.set_Item(name, (object)value);
	}

	public void BeginAwaitReturn(FlowReturn call, Type expectedType)
	{
		returnData = new ReturnData(call, expectedType);
	}

	public void Return(object value, FlowNode context)
	{
		if (returnData.returnCall == null)
		{
			context.Warn("Called Return without anything to return out from.");
			return;
		}
		if (returnData.returnType != null)
		{
			Type type = value?.GetType();
			if (type != null && !type.RTIsAssignableTo(returnData.returnType))
			{
				context.Fail($"Return Value is not of expected type '{returnData.returnType.FriendlyName()}'");
				return;
			}
		}
		if (returnData.returnType == null && value != null)
		{
			context.Warn("Returning a value when no value is required.");
		}
		returnData.returnCall(value);
	}

	public void BeginBreakBlock(FlowBreak callback)
	{
		breakCall = callback;
	}

	public void EndBreakBlock()
	{
		if (breakCall != null)
		{
			breakCall = null;
		}
	}

	public void Break(FlowNode context)
	{
		if (breakCall == null)
		{
			context.Warn("Called Break without anything to break out from.");
		}
		else
		{
			breakCall();
		}
	}
}
