using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("等待失序超限")]
[Name("等待失序超限", 0)]
public class WaitStackElementOverLimit : WaitTriggerBase
{
	[Name("Tag", 0)]
	public EElementTag elementTag;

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
		if (obj is OnElementInjectedTriggerParams { element: DamageElement element } && element.tags.Contains(44) && (elementTag == EElementTag.All || element.tags.Contains((int)elementTag)))
		{
			Trigger();
		}
	}
}
