using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("等待奇波擂台选牌及timeline表现结束")]
[Name("等待奇波擂台选牌及timeline表现结束", 0)]
public class WaitKiBoArenaInitPickEnd : WaitTriggerBase
{
	protected override void OnRegister()
	{
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.KiBoArenaInitPickEnd, OnInitPickEnd);
	}

	protected override void OnUnregister()
	{
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.KiBoArenaInitPickEnd, OnInitPickEnd);
	}

	private void OnInitPickEnd(BaseTriggerParams obj)
	{
		Trigger();
	}
}
