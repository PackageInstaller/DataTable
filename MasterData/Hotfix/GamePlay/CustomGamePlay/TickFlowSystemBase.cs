#define LOG_PUBLISH
using System;
using CSnap.Core;
using CustomGamePlay.MessageService;
using Entitas;

namespace CustomGamePlay;

public class TickFlowSystemBase : ExecuteSystemBase<Game>, ICleanupSystem, ISystem, IInitializeSystem
{
	protected EFlowControllerType[] mFlowTypeEnumArray;

	public TickFlowSystemBase()
		: base((IMatcher)null)
	{
	}

	public void Initialize()
	{
		mFlowTypeEnumArray = (EFlowControllerType[])Enum.GetValues(typeof(EFlowControllerType));
		(GetWorld()?.GetService<IMessageSystem>("MessageService"))?.AddListenerCB<EFlowControllerType, bool>(3006u, OnFlowActiveEvent);
	}

	public void Cleanup()
	{
		(GetWorld()?.GetService<IMessageSystem>("MessageService"))?.RemoveListenerCB<EFlowControllerType, bool>(3006u, OnFlowActiveEvent);
		mFlowTypeEnumArray = null;
	}

	private void OnFlowActiveEvent(EFlowControllerType _flowType, bool _active)
	{
		Log.Publish($"[FlowLog][TickFlowSystemBase]OnFlowActiveEvent _flowType : {_flowType} _active : {_active}");
		if (_active)
		{
			ActiveFlowType(_flowType);
		}
		else
		{
			DeActiveFlowType(_flowType);
		}
	}

	protected void ActiveFlowType(EFlowControllerType _flowType)
	{
		GetWorld()?.GetService<IFlowService>("FlowService")?.ActiveFlowType(_flowType);
		OnActiveFlowType(_flowType);
	}

	protected virtual void OnActiveFlowType(EFlowControllerType _flowType)
	{
	}

	protected void DeActiveFlowType(EFlowControllerType _flowType)
	{
		GetWorld()?.GetService<IFlowService>("FlowService")?.DeActiveFlowType(_flowType);
		OnDeActiveFlowType(_flowType);
	}

	protected virtual void OnDeActiveFlowType(EFlowControllerType _flowType)
	{
	}

	protected bool CheckFlowTypeActive(EFlowControllerType _checkType)
	{
		World world = GetWorld();
		if (world == null)
		{
			return false;
		}
		return world.GetService<IFlowService>("FlowService")?.CheckFlowTypeActive(_checkType) ?? false;
	}

	public override void Execute()
	{
	}
}
