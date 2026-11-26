using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("等待失序添加")]
[Name("等待失序添加", 0)]
public class WaitStackElementAdd : WaitTriggerBase
{
	[Name("Tag", 0)]
	public EElementTag elementTag;

	[Name("层数", 0)]
	public int layerCount;

	protected override void OnRegister()
	{
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.OnStackElementLayerAdd, OnStackElementLayerAdd);
	}

	protected override void OnUnregister()
	{
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.OnStackElementLayerAdd, OnStackElementLayerAdd);
	}

	private void OnStackElementLayerAdd(BaseTriggerParams obj)
	{
		if (obj is ElementTriggerParams { element: StackElement element } && (elementTag == EElementTag.All || element.tags.Contains((int)elementTag)) && element.numberLayers >= layerCount)
		{
			Trigger();
		}
	}
}
