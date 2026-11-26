using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("等待元素添加")]
[Name("等待元素添加", 0)]
public class WaitElementAdd : WaitTriggerBase
{
	public List<EEntityType> EntityTypes = new List<EEntityType>();

	public int ElementID;

	protected override void OnRegister()
	{
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.OnElementInjected, OnElementInjected);
	}

	protected override void OnUnregister()
	{
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.OnElementInjected, OnElementInjected);
	}

	private void OnElementInjected(BaseTriggerParams obj)
	{
		if (obj is OnElementInjectedTriggerParams onElementInjectedTriggerParams && onElementInjectedTriggerParams.element.elementId == ElementID && EntityTypes.Contains(onElementInjectedTriggerParams.element.executor.entity.data.entityType))
		{
			Trigger();
		}
	}
}
